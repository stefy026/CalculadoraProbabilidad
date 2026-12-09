using System.Drawing.Drawing2D;

namespace CalculadoraEstadistica;

public class GraficaDistribucion : Panel
{
    private Func<double, double>? funcion;
    private double minimo, maximo, a, b;
    private string encabezado = "Gráfica de distribución";

    public GraficaDistribucion()
    {
        DoubleBuffered = true;
        BackColor = Color.White;
        BorderStyle = BorderStyle.FixedSingle;
    }

    public void Configurar(Func<double, double> pdf, double min, double max, double inferior, double superior, string titulo)
    {
        funcion = pdf;
        minimo = min;
        maximo = max;
        a = inferior;
        b = superior;
        encabezado = titulo;
        Invalidate();
    }

    public void Limpiar()
    {
        funcion = null;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(Color.White);
        using var fuente = new Font("Segoe UI", 9, FontStyle.Bold);
        using var texto = new SolidBrush(Color.FromArgb(55, 70, 90));
        e.Graphics.DrawString(encabezado, fuente, texto, 12, 10);
        if (funcion == null || maximo <= minimo) return;

        float izq = 45, der = Width - 18, arriba = 42, abajo = Height - 32;
        const int n = 200;
        var puntos = new PointF[n + 1];
        double maxY = 0;
        for (int i = 0; i <= n; i++)
        {
            double x = minimo + (maximo - minimo) * i / n;
            maxY = Math.Max(maxY, Densidad(x));
        }
        if (maxY <= 0) return;
        maxY *= 1.12;

        for (int i = 0; i <= n; i++)
        {
            double x = minimo + (maximo - minimo) * i / n;
            double y = Densidad(x);
            puntos[i] = new PointF(
                izq + (float)((x - minimo) / (maximo - minimo)) * (der - izq),
                abajo - (float)(Math.Clamp(y, 0, maxY) / maxY) * (abajo - arriba));
        }

        using var rejilla = new Pen(Color.FromArgb(230, 235, 242));
        using var ejes = new Pen(Color.Gray);
        for (int i = 0; i <= 4; i++)
        {
            float yy = arriba + (abajo - arriba) * i / 4;
            e.Graphics.DrawLine(rejilla, izq, yy, der, yy);
        }
        e.Graphics.DrawLine(ejes, izq, arriba, izq, abajo);
        e.Graphics.DrawLine(ejes, izq, abajo, der, abajo);

        var area = new List<PointF> { new(izq, abajo) };
        area.AddRange(puntos);
        area.Add(new PointF(der, abajo));
        using var path = new GraphicsPath();
        path.AddPolygon(area.ToArray());
        using var relleno = new SolidBrush(Color.FromArgb(35, 45, 105, 190));
        e.Graphics.FillPath(relleno, path);

        var zona = new List<PointF> { new(X(a, izq, der), abajo) };
        for (int i = 0; i <= n; i++)
        {
            double x = minimo + (maximo - minimo) * i / n;
            if (x >= a && x <= b) zona.Add(puntos[i]);
        }
        zona.Add(new PointF(X(b, izq, der), abajo));
        if (zona.Count > 2)
        {
            using var p = new GraphicsPath();
            p.AddPolygon(zona.ToArray());
            using var pincel = new SolidBrush(Color.FromArgb(110, 45, 105, 190));
            e.Graphics.FillPath(pincel, p);
        }
        using var curva = new Pen(Color.FromArgb(37, 99, 190), 2.5f);
        e.Graphics.DrawLines(curva, puntos);
        using var fuenteEje = new Font("Segoe UI", 8);
        e.Graphics.DrawString(minimo.ToString("0.##"), fuenteEje, texto, izq - 10, abajo + 6);
        e.Graphics.DrawString(maximo.ToString("0.##"), fuenteEje, texto, der - 22, abajo + 6);
    }

    private double Densidad(double x)
    {
        try
        {
            double y = funcion?.Invoke(x) ?? 0;
            return double.IsFinite(y) && y > 0 ? y : 0;
        }
        catch { return 0; }
    }

    private float X(double x, float izq, float der) =>
        izq + (float)((x - minimo) / (maximo - minimo)) * (der - izq);
}
