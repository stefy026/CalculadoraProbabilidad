using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Text;

namespace CalculadoraEstadistica.Clases
{
        public class GraficaDistribucion : Panel
        {
            private TipoDistribucion tipo;
            private double p1, p2, p3;
            private double inferior, superior;
            private bool configurada;

            public GraficaDistribucion()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
                BackColor = Color.White;
                BorderStyle = BorderStyle.FixedSingle;
            }

            public void Configurar(
                TipoDistribucion distribucion,
                double parametro1,
                double parametro2,
                double parametro3,
                double a,
                double b)
            {
                tipo = distribucion;
                p1 = parametro1;
                p2 = parametro2;
                p3 = parametro3;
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

                using Font titulo = new Font("Segoe UI", 12, FontStyle.Bold);
                using Font texto = new Font("Segoe UI", 8);
                using Brush pincel = new SolidBrush(Color.FromArgb(40, 55, 75));

                g.DrawString(Calculadora.Nombre(tipo), titulo, pincel, 15, 12);

                if (!configurada || Width < 180 || Height < 150)
                    return;

                float izquierda = 55;
                float derecha = Width - 20;
                float arriba = 65;
                float abajo = Height - 45;

                if (derecha <= izquierda || abajo <= arriba)
                    return;

                if (tipo == TipoDistribucion.Poisson ||
                    tipo == TipoDistribucion.Hipergeometrica)
                {
                    DibujarBarras(g, texto, pincel,
                        izquierda, derecha, arriba, abajo);
                }
                else
                {
                    DibujarCurva(g, texto, pincel,
                        izquierda, derecha, arriba, abajo);
                }
            }

            private void DibujarCurva(
                Graphics g,
                Font texto,
                Brush pincel,
                float izquierda,
                float derecha,
                float arriba,
                float abajo)
            {
                double minimo;
                double maximo;

                if (tipo == TipoDistribucion.Normal)
                {
                    minimo = p1 - 4 * p2;
                    maximo = p1 + 4 * p2;
                }
                else
                {
                    minimo = 0;
                    maximo = Math.Max(superior * 1.25, 5);

                    if (tipo == TipoDistribucion.ChiCuadrada)
                        maximo = Math.Max(maximo, p1 + 4 * Math.Sqrt(2 * p1));

                    if (tipo == TipoDistribucion.Fisher && p2 > 2)
                        maximo = Math.Max(maximo, p2 / (p2 - 2) * 4);
                }

                if (maximo <= minimo || !double.IsFinite(maximo))
                    return;

                int cantidad = 300;
                PointF[] puntos = new PointF[cantidad + 1];
                double maxY = 0;

                for (int i = 0; i <= cantidad; i++)
                {
                    double x = minimo + (maximo - minimo) * i / cantidad;
                    double y = Calculadora.Pdf(tipo, x, p1, p2, p3);

                    if (double.IsFinite(y) && y > maxY)
                        maxY = y;
                }

                if (maxY <= 0)
                    return;

                maxY *= 1.15;

                for (int i = 0; i <= cantidad; i++)
                {
                    double x = minimo + (maximo - minimo) * i / cantidad;
                    double y = Calculadora.Pdf(tipo, x, p1, p2, p3);

                    float px = izquierda +
                        (float)((x - minimo) / (maximo - minimo)) *
                        (derecha - izquierda);

                    float py = ObtenerY(y, maxY, arriba, abajo);
                    puntos[i] = new PointF(px, py);
                }

                DibujarEjes(g, izquierda, derecha, arriba, abajo);

                using Pen curva = new Pen(Color.FromArgb(37, 99, 190), 2.5f);
                g.DrawLines(curva, puntos);

                DibujarEtiquetas(g, texto, pincel,
                    minimo, maximo, izquierda, derecha, abajo);
            }

            private void DibujarBarras(
                Graphics g,
                Font texto,
                Brush pincel,
                float izquierda,
                float derecha,
                float arriba,
                float abajo)
            {
                int minimo;
                int maximo;

                if (tipo == TipoDistribucion.Poisson)
                {
                    minimo = 0;
                    maximo = Math.Max(10,
                        (int)Math.Ceiling(p1 + 4 * Math.Sqrt(p1) + 2));
                }
                else
                {
                    int poblacion = (int)p1;
                    int exitos = (int)p2;
                    int muestra = (int)p3;

                    minimo = Math.Max(0, muestra - (poblacion - exitos));
                    maximo = Math.Min(muestra, exitos);
                }

                int cantidad = maximo - minimo + 1;

                if (cantidad <= 0 || cantidad > 1000)
                    return;

                double maxY = 0;

                for (int i = minimo; i <= maximo; i++)
                {
                    double valor = Calculadora.Pdf(tipo, i, p1, p2, p3);

                    if (double.IsFinite(valor) && valor > maxY)
                        maxY = valor;
                }

                if (maxY <= 0)
                    return;

                maxY *= 1.15;

                DibujarEjes(g, izquierda, derecha, arriba, abajo);

                float anchoTotal = (derecha - izquierda) / cantidad;
                float anchoBarra = Math.Max(1, anchoTotal * 0.72f);

                using Brush barra = new SolidBrush(
                    Color.FromArgb(37, 99, 190));

                using Brush seleccionada = new SolidBrush(
                    Color.FromArgb(20, 145, 105));

                for (int i = minimo; i <= maximo; i++)
                {
                    double valor = Calculadora.Pdf(tipo, i, p1, p2, p3);

                    float altura = (float)(valor / maxY) *
                        (abajo - arriba);

                    float x = izquierda + (i - minimo) * anchoTotal +
                        (anchoTotal - anchoBarra) / 2;

                    float y = abajo - altura;

                    bool dentro = i >= inferior && i <= superior;

                    g.FillRectangle(
                        dentro ? seleccionada : barra,
                        x, y, anchoBarra, altura);
                }

                g.DrawString(minimo.ToString(), texto, pincel,
                    izquierda, abajo + 8);

                g.DrawString(maximo.ToString(), texto, pincel,
                    derecha - 25, abajo + 8);
            }

            private static void DibujarEjes(
                Graphics g,
                float izquierda,
                float derecha,
                float arriba,
                float abajo)
            {
                using Pen rejilla = new Pen(Color.FromArgb(230, 235, 242));
                using Pen ejes = new Pen(Color.Gray);

                for (int i = 0; i <= 4; i++)
                {
                    float y = arriba + (abajo - arriba) * i / 4;
                    g.DrawLine(rejilla, izquierda, y, derecha, y);
                }

                g.DrawLine(ejes, izquierda, arriba, izquierda, abajo);
                g.DrawLine(ejes, izquierda, abajo, derecha, abajo);
            }

            private static void DibujarEtiquetas(
                Graphics g,
                Font texto,
                Brush pincel,
                double minimo,
                double maximo,
                float izquierda,
                float derecha,
                float abajo)
            {
                g.DrawString(minimo.ToString("0.##"), texto, pincel,
                    izquierda, abajo + 8);

                g.DrawString(maximo.ToString("0.##"), texto, pincel,
                    derecha - 30, abajo + 8);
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
