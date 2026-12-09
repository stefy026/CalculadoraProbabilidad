
using System;
using MathNet.Numerics.Distributions;

namespace CalculadoraEstadistica.Clases
{
    public enum TipoDistribucion
    {
        Normal,
        ChiCuadrada,
        Fisher,
        Poisson,
        Hipergeometrica
    }

    public class Resultado
    {
        public string Distribucion { get; set; } = "";
        public double Inferior { get; set; }
        public double Superior { get; set; }
        public double Probabilidad { get; set; }
        public double Media { get; set; }
        public double Varianza { get; set; }
        public double Desviacion { get; set; }
    }

    public static class Calculadora
    {
        public static Resultado Calcular(
            TipoDistribucion tipo,
            double p1,
            double p2,
            double a,
            double b,
            double p3 = 0)
        {
            if (a > b)
                throw new ArgumentException(
                    "El límite inferior no puede ser mayor que el superior.");

            if (tipo == TipoDistribucion.Normal && p2 <= 0)
                throw new ArgumentException(
                    "La desviación estándar debe ser mayor que cero.");

            if (tipo == TipoDistribucion.ChiCuadrada && p1 <= 0)
                throw new ArgumentException(
                    "Los grados de libertad deben ser mayores que cero.");

            if (tipo == TipoDistribucion.Fisher &&
                (p1 <= 0 || p2 <= 0))
                throw new ArgumentException(
                    "Los grados de libertad deben ser mayores que cero.");

            if (tipo == TipoDistribucion.Poisson && p1 <= 0)
                throw new ArgumentException(
                    "Lambda debe ser mayor que cero.");

            if (tipo == TipoDistribucion.Hipergeometrica)
            {
                if (!EsEntero(p1) || !EsEntero(p2) || !EsEntero(p3))
                    throw new ArgumentException(
                        "Los parámetros de la distribución hipergeométrica deben ser enteros.");

                if (!Hypergeometric.IsValidParameterSet(
                    (int)p1, (int)p2, (int)p3))
                    throw new ArgumentException(
                        "Revisa la población, los éxitos y el tamaño de muestra.");
            }

            double probabilidad;

            if (tipo == TipoDistribucion.Poisson ||
                tipo == TipoDistribucion.Hipergeometrica)
            {
                int inferior = (int)Math.Ceiling(a);
                int superior = (int)Math.Floor(b);

                probabilidad = superior < inferior
                    ? 0
                    : Cdf(tipo, superior, p1, p2, p3) -
                      Cdf(tipo, inferior - 1, p1, p2, p3);
            }
            else
            {
                probabilidad =
                    Cdf(tipo, b, p1, p2, p3) -
                    Cdf(tipo, a, p1, p2, p3);
            }

            probabilidad = Math.Clamp(probabilidad, 0, 1);

            double media;
            double varianza;

            switch (tipo)
            {
                case TipoDistribucion.Normal:
                    media = p1;
                    varianza = p2 * p2;
                    break;

                case TipoDistribucion.ChiCuadrada:
                    media = p1;
                    varianza = 2 * p1;
                    break;

                case TipoDistribucion.Fisher:
                    media = p2 > 2
                        ? p2 / (p2 - 2)
                        : double.NaN;

                    varianza = p2 > 4
                        ? 2 * p2 * p2 * (p1 + p2 - 2) /
                          (p1 * Math.Pow(p2 - 2, 2) * (p2 - 4))
                        : double.NaN;
                    break;

                case TipoDistribucion.Poisson:
                    media = p1;
                    varianza = p1;
                    break;

                case TipoDistribucion.Hipergeometrica:
                    int poblacion = (int)p1;
                    int exitos = (int)p2;
                    int muestra = (int)p3;

                    media = muestra * (double)exitos / poblacion;

                    varianza = muestra *
                        (double)exitos / poblacion *
                        (1.0 - (double)exitos / poblacion) *
                        (poblacion - muestra) / (poblacion - 1);

                    break;

                default:
                    throw new ArgumentException(
                        "Distribución no válida.");
            }

            return new Resultado
            {
                Distribucion = Nombre(tipo),
                Inferior = a,
                Superior = b,
                Probabilidad = probabilidad,
                Media = media,
                Varianza = varianza,
                Desviacion = double.IsFinite(varianza) &&
                             varianza >= 0
                    ? Math.Sqrt(varianza)
                    : double.NaN
            };
        }

        public static double Cdf(
            TipoDistribucion tipo,
            double x,
            double p1,
            double p2,
            double p3 = 0)
        {
            switch (tipo)
            {
                case TipoDistribucion.Normal:
                    return new Normal(p1, p2)
                        .CumulativeDistribution(x);

                case TipoDistribucion.ChiCuadrada:
                    return new ChiSquared(p1)
                        .CumulativeDistribution(x);

                case TipoDistribucion.Fisher:
                    return new FisherSnedecor(p1, p2)
                        .CumulativeDistribution(x);

                case TipoDistribucion.Poisson:
                    if (x < 0) return 0;

                    return new Poisson(p1)
                        .CumulativeDistribution(Math.Floor(x));

                case TipoDistribucion.Hipergeometrica:
                    if (x < 0) return 0;

                    return new Hypergeometric(
                        (int)p1, (int)p2, (int)p3)
                        .CumulativeDistribution(Math.Floor(x));

                default:
                    return 0;
            }
        }

        public static double Pdf(
            TipoDistribucion tipo,
            double x,
            double p1,
            double p2,
            double p3 = 0)
        {
            switch (tipo)
            {
                case TipoDistribucion.Normal:
                    return Normal.PDF(p1, p2, x);

                case TipoDistribucion.ChiCuadrada:
                    return x < 0 ? 0 : ChiSquared.PDF(p1, x);

                case TipoDistribucion.Fisher:
                    return x < 0 ? 0 :
                        FisherSnedecor.PDF(p1, p2, x);

                case TipoDistribucion.Poisson:
                    if (x < 0 || !EsEntero(x)) return 0;

                    return new Poisson(p1)
                        .Probability((int)x);

                case TipoDistribucion.Hipergeometrica:
                    if (x < 0 || !EsEntero(x)) return 0;

                    return new Hypergeometric(
                        (int)p1, (int)p2, (int)p3)
                        .Probability((int)x);

                default:
                    return 0;
            }
        }

        private static bool EsEntero(double valor)
        {
            return double.IsFinite(valor) &&
                   valor == Math.Truncate(valor);
        }

        public static string Nombre(TipoDistribucion tipo)
        {
            switch (tipo)
            {
                case TipoDistribucion.Normal:
                    return "Distribución normal";

                case TipoDistribucion.ChiCuadrada:
                    return "Distribución chi-cuadrada";

                case TipoDistribucion.Fisher:
                    return "Distribución F (Fisher-Snedecor)";

                case TipoDistribucion.Poisson:
                    return "Distribución de Poisson";

                case TipoDistribucion.Hipergeometrica:
                    return "Distribución hipergeométrica";

                default:
                    return "Distribución desconocida";
            }
        }

        public static string Numero(double n)
        {
            return double.IsFinite(n)
                ? n.ToString("N6")
                : "No definida";
        }
    }
}
