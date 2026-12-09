
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CalculadoraEstadistica.Clases
{
    public class GraficaComparacion : Panel
    {
        private double mediaNormal;
        private double desviacionNormal;
        private double gradosChi;
        private double gradosF1;
        private double gradosF2;
        private double lambda;
        private double poblacion;
        private double exitos;
        private double muestra;

        private double inferior;
        private double superior;

        private bool configurada;

        public GraficaComparacion()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            ResizeRedraw = true;
        }

        public void Configurar(
            double media,
            double desviacion,
            double chi,
            double f1,
            double f2,
            double a,
            double b)
        {
            mediaNormal = media;
            desviacionNormal = desviacion;
            gradosChi = chi;
            gradosF1 = f1;
            gradosF2 = f2;

            lambda = 4;
            poblacion = 50;
            exitos = 20;
            muestra = 10;

            inferior = a;
            superior = b;

            configurada = true;
            Invalidate();
        }

        public void Configurar(
            double media,
            double desviacion,
            double chi,
            double f1,
            double f2,
            double poisson,
            double n,
            double k,
            double muestraHiper,
            double a,
            double b)
        {
            mediaNormal = media;
            desviacionNormal = desviacion;
            gradosChi = chi;
            gradosF1 = f1;
            gradosF2 = f2;
            lambda = poisson;
            poblacion = n;
            exitos = k;
            muestra = muestraHiper;

            inferior = a;
            superior = b;

            configurada = true;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            using Font titulo = new Font("Segoe UI", 13, FontStyle.Bold);
            using Brush pincel = new SolidBrush(Color.FromArgb(40, 55, 75));

            g.DrawString("Comparación de distribuciones",
                titulo, pincel, 15, 12);

            if (!configurada || Width < 350 || Height < 260)
                return;

            int espacioSuperior = 48;
            int separacion = 12;

            int ancho = (Width - 45) / 2;
            int alto = (Height - espacioSuperior - 45) / 3;

            DibujarGrafica(g, TipoDistribucion.Normal,
                15, espacioSuperior, ancho, alto);

            DibujarGrafica(g, TipoDistribucion.ChiCuadrada,
                30 + ancho, espacioSuperior, ancho, alto);

            DibujarGrafica(g, TipoDistribucion.Fisher,
                15, espacioSuperior + alto + separacion, ancho, alto);

            DibujarGrafica(g, TipoDistribucion.Poisson,
                30 + ancho, espacioSuperior + alto + separacion, ancho, alto);

            DibujarGrafica(g, TipoDistribucion.Hipergeometrica,
                15, espacioSuperior + (alto + separacion) * 2,
                Width - 30, alto);
        }

        private void DibujarGrafica(
            Graphics g,
            TipoDistribucion tipo,
            int x,
            int y,
            int ancho,
            int alto)
        {
            if (ancho < 100 || alto < 65)
                return;

            Rectangle area = new Rectangle(x, y, ancho, alto);

            using Brush fondo = new SolidBrush(Color.FromArgb(248, 250, 253));
            using Pen borde = new Pen(Color.FromArgb(225, 230, 238));
            using Font nombre = new Font("Segoe UI", 9, FontStyle.Bold);
            using Font texto = new Font("Segoe UI", 7);
            using Brush pincelTexto = new SolidBrush(Color.FromArgb(55, 65, 81));

            g.FillRectangle(fondo, area);
            g.DrawRectangle(borde, area);

            g.DrawString(Calculadora.Nombre(tipo),
                nombre, pincelTexto, x + 9, y + 7);

            float izquierda = x + 30;
            float derecha = x + ancho - 12;
            float arriba = y + 30;
            float abajo = y + alto - 20;

            if (derecha <= izquierda || abajo <= arriba)
                return;

            double minimo;
            double maximo;

            ObtenerRango(tipo, out minimo, out maximo);

            if (!double.IsFinite(minimo) ||
                !double.IsFinite(maximo) ||
                maximo <= minimo)
                return;

            int cantidad = 160;
            double maxY = 0;

            if (EsDiscreta(tipo))
            {
                int inicio = (int)Math.Ceiling(minimo);
                int fin = (int)Math.Floor(maximo);

                for (int i = inicio; i <= fin; i++)
                {
                    double valor = ObtenerValor(tipo, i);

                    if (double.IsFinite(valor) && valor > maxY)
                        maxY = valor;
                }
            }
            else
            {
                for (int i = 0; i <= cantidad; i++)
                {
                    double valorX = minimo +
                        (maximo - minimo) * i / cantidad;

                    double valorY = ObtenerValor(tipo, valorX);

                    if (double.IsFinite(valorY) && valorY > maxY)
                        maxY = valorY;
                }
            }

            if (maxY <= 0)
                return;

            maxY *= 1.15;

            using Pen rejilla = new Pen(Color.FromArgb(230, 235, 242));
            using Pen ejes = new Pen(Color.Gray);

            for (int i = 0; i <= 2; i++)
            {
                float lineaY = arriba +
                    (abajo - arriba) * i / 2;

                g.DrawLine(rejilla, izquierda, lineaY, derecha, lineaY);
            }

            g.DrawLine(ejes, izquierda, arriba, izquierda, abajo);
            g.DrawLine(ejes, izquierda, abajo, derecha, abajo);

            if (EsDiscreta(tipo))
            {
                DibujarBarras(g, tipo, minimo, maximo,
                    maxY, izquierda, derecha, arriba, abajo);
            }
            else
            {
                DibujarCurva(g, tipo, minimo, maximo,
                    maxY, izquierda, derecha, arriba, abajo);
            }

            g.DrawString(minimo.ToString("0.##"),
                texto, pincelTexto, izquierda, abajo + 3);

            g.DrawString(maximo.ToString("0.##"),
                texto, pincelTexto, derecha - 25, abajo + 3);
        }

        private void DibujarCurva(
            Graphics g,
            TipoDistribucion tipo,
            double minimo,
            double maximo,
            double maxY,
            float izquierda,
            float derecha,
            float arriba,
            float abajo)
        {
            int cantidad = 160;
            PointF[] puntos = new PointF[cantidad + 1];

            for (int i = 0; i <= cantidad; i++)
            {
                double valorX = minimo +
                    (maximo - minimo) * i / cantidad;

                double valorY = ObtenerValor(tipo, valorX);

                float px = izquierda +
                    (float)((valorX - minimo) / (maximo - minimo)) *
                    (derecha - izquierda);

                float py = ObtenerY(valorY, maxY, arriba, abajo);

                puntos[i] = new PointF(px, py);
            }

            using Pen curva = new Pen(
                Color.FromArgb(37, 99, 190), 2);

            g.DrawLines(curva, puntos);
        }

        private void DibujarBarras(
            Graphics g,
            TipoDistribucion tipo,
            double minimo,
            double maximo,
            double maxY,
            float izquierda,
            float derecha,
            float arriba,
            float abajo)
        {
            int inicio = (int)Math.Ceiling(minimo);
            int fin = (int)Math.Floor(maximo);
            int cantidad = fin - inicio + 1;

            if (cantidad <= 0)
                return;

            float anchoTotal = (derecha - izquierda) / cantidad;
            float anchoBarra = Math.Max(1, anchoTotal * 0.72f);

            using Brush barra = new SolidBrush(
                Color.FromArgb(37, 99, 190));

            using Brush seleccionada = new SolidBrush(
                Color.FromArgb(20, 145, 105));

            for (int i = inicio; i <= fin; i++)
            {
                double valor = ObtenerValor(tipo, i);

                float altura = (float)(valor / maxY) *
                    (abajo - arriba);

                float px = izquierda +
                    (i - inicio) * anchoTotal +
                    (anchoTotal - anchoBarra) / 2;

                float py = abajo - altura;

                bool dentro = i >= inferior && i <= superior;

                g.FillRectangle(
                    dentro ? seleccionada : barra,
                    px, py, anchoBarra, altura);
            }
        }

        private void ObtenerRango(
            TipoDistribucion tipo,
            out double minimo,
            out double maximo)
        {
            minimo = 0;
            maximo = 10;

            switch (tipo)
            {
                case TipoDistribucion.Normal:
                    minimo = mediaNormal - 4 * desviacionNormal;
                    maximo = mediaNormal + 4 * desviacionNormal;
                    break;

                case TipoDistribucion.ChiCuadrada:
                    maximo = Math.Max(10,
                        gradosChi + 4 * Math.Sqrt(2 * gradosChi));
                    break;

                case TipoDistribucion.Fisher:
                    maximo = 10;

                    if (gradosF2 > 2)
                        maximo = Math.Max(maximo,
                            gradosF2 / (gradosF2 - 2) * 4);

                    break;

                case TipoDistribucion.Poisson:
                    maximo = Math.Max(10,
                        Math.Ceiling(lambda + 4 * Math.Sqrt(lambda) + 2));
                    break;

                case TipoDistribucion.Hipergeometrica:
                    minimo = Math.Max(0,
                        muestra - (poblacion - exitos));

                    maximo = Math.Min(muestra, exitos);
                    break;
            }
        }

        private double ObtenerValor(
            TipoDistribucion tipo,
            double x)
        {
            try
            {
                switch (tipo)
                {
                    case TipoDistribucion.Normal:
                        return Calculadora.Pdf(tipo, x,
                            mediaNormal, desviacionNormal);

                    case TipoDistribucion.ChiCuadrada:
                        return Calculadora.Pdf(tipo, x, gradosChi, 0);

                    case TipoDistribucion.Fisher:
                        return Calculadora.Pdf(tipo, x,
                            gradosF1, gradosF2);

                    case TipoDistribucion.Poisson:
                        return Calculadora.Pdf(tipo, x, lambda, 0);

                    case TipoDistribucion.Hipergeometrica:
                        return Calculadora.Pdf(tipo, x,
                            poblacion, exitos, muestra);

                    default:
                        return 0;
                }
            }
            catch
            {
                return 0;
            }
        }

        private static bool EsDiscreta(TipoDistribucion tipo)
        {
            return tipo == TipoDistribucion.Poisson ||
                   tipo == TipoDistribucion.Hipergeometrica;
        }

        private static float ObtenerY(
            double valor,
            double maximo,
            float arriba,
            float abajo)
        {
            if (!double.IsFinite(valor) || valor < 0)
                valor = 0;

            double proporcion = Math.Clamp(valor / maximo, 0, 1);

            return abajo -
                (float)proporcion * (abajo - arriba);
        }
    }
}
