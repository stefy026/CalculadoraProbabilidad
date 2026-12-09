
using CalculadoraEstadistica.Clases;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace CalculadoraEstadistica;

public class FrmPrincipal : Form
{
    private readonly Color azul = Color.FromArgb(23, 36, 58);
    private readonly Color fondo = Color.FromArgb(245, 247, 251);
    private readonly Panel zona = new();
    private readonly List<Resultado> historial = new();

    public FrmPrincipal()
    {
        Text = "Estadística Pro - Calculadora de probabilidad";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1100, 720);
        Size = new Size(1350, 850);
        Font = new Font("Segoe UI", 9.5f);
        BackColor = fondo;

        zona.Dock = DockStyle.Fill;
        zona.Padding = new Padding(28);
        zona.BackColor = fondo;
        zona.AutoScroll = true;

        Controls.Add(zona);

        CrearMenu();
        Inicio();
    }

    private void CrearMenu()
    {
        var menu = new Panel
        {
            Dock = DockStyle.Left,
            Width = 245,
            BackColor = azul
        };

        Controls.Add(menu);

        menu.Controls.Add(new Label
        {
            Text = "ESTADÍSTICA PRO",
            Dock = DockStyle.Top,
            Height = 65,
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 15, FontStyle.Bold)
        });

        menu.Controls.Add(new Label
        {
            Text = "CALCULADORA DE PROBABILIDAD",
            Dock = DockStyle.Top,
            Height = 32,
            ForeColor = Color.LightSteelBlue,
            TextAlign = ContentAlignment.TopCenter,
            Font = new Font("Segoe UI", 7.5f)
        });

        var lista = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 470,
            Padding = new Padding(12, 20, 12, 0),
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = azul
        };

        menu.Controls.Add(lista);

        BotonMenu(lista, "Inicio", Inicio);
        BotonMenu(lista, "Distribución normal",
            () => AbrirDistribucion(TipoDistribucion.Normal));
        BotonMenu(lista, "Chi-cuadrada",
            () => AbrirDistribucion(TipoDistribucion.ChiCuadrada));
        BotonMenu(lista, "Distribución F",
            () => AbrirDistribucion(TipoDistribucion.Fisher));
        BotonMenu(lista, "Poisson",
            () => AbrirDistribucion(TipoDistribucion.Poisson));
        BotonMenu(lista, "Hipergeométrica",
            () => AbrirDistribucion(TipoDistribucion.Hipergeometrica));
        BotonMenu(lista, "Comparar distribuciones", Comparar);
        BotonMenu(lista, "Historial", VerHistorial);
    }

    private void BotonMenu(Control padre, string texto, Action accion)
    {
        var b = new Button
        {
            Text = "   " + texto,
            Width = 215,
            Height = 45,
            TextAlign = ContentAlignment.MiddleLeft,
            FlatStyle = FlatStyle.Flat,
            BackColor = azul,
            ForeColor = Color.White,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 9.5f),
            Margin = new Padding(0, 3, 0, 3)
        };

        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor =
            Color.FromArgb(48, 68, 95);

        b.Click += (_, _) => accion();

        padre.Controls.Add(b);
    }

    private void Limpiar()
    {
        zona.Controls.Clear();
    }

    private void Titulo(string titulo, string detalle)
    {
        zona.Controls.Add(new Label
        {
            Text = titulo,
            Location = new Point(8, 8),
            AutoSize = true,
            ForeColor = azul,
            Font = new Font("Segoe UI", 22, FontStyle.Bold)
        });

        zona.Controls.Add(new Label
        {
            Text = detalle,
            Location = new Point(10, 62),
            AutoSize = true,
            ForeColor = Color.FromArgb(100, 112, 130),
            Font = new Font("Segoe UI", 10)
        });
    }

    private void Inicio()
    {
        Limpiar();

        Titulo(
            "Bienvenida",
            "Calcula, analiza y compara distribuciones de probabilidad."
        );

        TipoDistribucion[] tipos =
        {
            TipoDistribucion.Normal,
            TipoDistribucion.ChiCuadrada,
            TipoDistribucion.Fisher,
            TipoDistribucion.Poisson,
            TipoDistribucion.Hipergeometrica
        };

        for (int i = 0; i < tipos.Length; i++)
        {
            int indice = i;
            int columna = i % 2;
            int fila = i / 2;

            var b = new Button
            {
                Text = Calculadora.Nombre(tipos[i]) +
                    "\r\nAbrir calculadora",
                Location = new Point(
                    10 + columna * 410,
                    130 + fila * 105),
                Size = new Size(390, 82),
                BackColor = Color.White,
                ForeColor = azul,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            b.FlatAppearance.BorderColor =
                Color.FromArgb(225, 230, 238);

            b.Click += (_, _) => AbrirDistribucion(tipos[indice]);

            zona.Controls.Add(b);
        }

        var comparar = Boton(
            "Comparar las cinco distribuciones",
            new Point(10, 455),
            new Size(390, 65),
            Color.FromArgb(45, 105, 190),
            Color.White
        );

        comparar.Click += (_, _) => Comparar();
        zona.Controls.Add(comparar);

        zona.Controls.Add(new Label
        {
            Text = "Incluye cálculo de probabilidades, valor esperado, varianza, desviación estándar, gráficas, comparación y exportación a Excel.",
            Location = new Point(10, 555),
            Size = new Size(850, 55),
            ForeColor = Color.DimGray,
            Font = new Font("Segoe UI", 10)
        });
    }

    private void AbrirDistribucion(TipoDistribucion tipo)
    {
        Limpiar();

        Titulo(
            Calculadora.Nombre(tipo),
            "Ingresa los parámetros y los límites del intervalo."
        );

        var parametros = new Panel
        {
            Location = new Point(8, 125),
            Size = new Size(420, 340),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        zona.Controls.Add(parametros);

        var campos = new Dictionary<string, TextBox>();
        int y = 15;

        if (tipo == TipoDistribucion.Normal)
        {
            Campo(parametros, campos, "Media (μ)", "p1", "170", ref y);
            Campo(parametros, campos, "Desviación estándar (σ)",
                "p2", "30", ref y);
        }
        else if (tipo == TipoDistribucion.ChiCuadrada)
        {
            Campo(parametros, campos, "Grados de libertad (k)",
                "p1", "5", ref y);
        }
        else if (tipo == TipoDistribucion.Fisher)
        {
            Campo(parametros, campos, "Grados de libertad (d1)",
                "p1", "5", ref y);
            Campo(parametros, campos, "Grados de libertad (d2)",
                "p2", "10", ref y);
        }
        else if (tipo == TipoDistribucion.Poisson)
        {
            Campo(parametros, campos, "Lambda (λ)",
                "p1", "4", ref y);
        }
        else
        {
            Campo(parametros, campos, "Población total (N)",
                "p1", "50", ref y);
            Campo(parametros, campos, "Número de éxitos (K)",
                "p2", "20", ref y);
            Campo(parametros, campos, "Tamaño de muestra (n)",
                "p3", "10", ref y);
        }

        Campo(parametros, campos, "Límite inferior (a)",
            "a", tipo == TipoDistribucion.Normal ? "170" : "1", ref y);

        Campo(parametros, campos, "Límite superior (b)",
            "b", tipo == TipoDistribucion.Normal ? "200" : "5", ref y);

        parametros.Controls.Add(new Label
        {
            Text = "Ejemplos precargados:",
            Location = new Point(16, y + 4),
            AutoSize = true,
            ForeColor = azul
        });

        var ejemplos = new ComboBox
        {
            Location = new Point(190, y),
            Size = new Size(190, 27),
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        ejemplos.Items.AddRange(new object[]
        {
            "Selecciona un ejemplo",
            "Ejemplo 1",
            "Ejemplo 2",
            "Ejemplo 3"
        });

        ejemplos.SelectedIndex = 0;
        parametros.Controls.Add(ejemplos);

        ejemplos.SelectedIndexChanged += (_, _) =>
        {
            if (ejemplos.SelectedIndex > 0)
                CargarEjemplo(tipo, ejemplos.SelectedIndex, campos);
        };

        y += 43;

        var calcular = Boton(
            "Calcular intervalo",
            new Point(18, y + 3),
            new Size(165, 38),
            Color.FromArgb(45, 105, 190),
            Color.White
        );

        var limpiar = Boton(
            "Limpiar",
            new Point(195, y + 3),
            new Size(100, 38),
            Color.Gainsboro,
            azul
        );

        parametros.Controls.Add(calcular);
        parametros.Controls.Add(limpiar);

        var resultados = new Panel
        {
            Location = new Point(450, 125),
            Size = new Size(420, 270),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        zona.Controls.Add(resultados);

        var prob = ResultadoLabel(
            resultados, "Probabilidad del intervalo", 15);

        var media = ResultadoLabel(
            resultados, "Valor esperado / media", 78);

        var varianza = ResultadoLabel(
            resultados, "Varianza", 141);

        var desviacion = ResultadoLabel(
            resultados, "Desviación estándar", 204);

        var tabla = CrearTabla();

        tabla.Location = new Point(8, 490);
        tabla.Size = new Size(520, 190);

        tabla.Columns.Add("a", "Límite inferior");
        tabla.Columns.Add("b", "Límite superior");
        tabla.Columns.Add("p", "Probabilidad");

        zona.Controls.Add(tabla);

        var grafica = new GraficaDistribucion
        {
            Location = new Point(550, 415),
            Size = new Size(520, 265)
        };

        zona.Controls.Add(grafica);

        calcular.Click += (_, _) =>
        {
            try
            {
                double p1 = Leer(campos["p1"]);
                double p2 = campos.ContainsKey("p2")
                    ? Leer(campos["p2"]) : 0;
                double p3 = campos.ContainsKey("p3")
                    ? Leer(campos["p3"]) : 0;

                double a = Leer(campos["a"]);
                double b = Leer(campos["b"]);

                var r = Calculadora.Calcular(
                    tipo, p1, p2, a, b, p3);

                prob.Text = r.Probabilidad.ToString("P6");
                media.Text = Calculadora.Numero(r.Media);
                varianza.Text = Calculadora.Numero(r.Varianza);
                desviacion.Text = Calculadora.Numero(r.Desviacion);

                tabla.Rows.Add(
                    a,
                    b,
                    r.Probabilidad.ToString("P6")
                );

                historial.Add(r);

                double min = a - 5;
                double max = b + 5;

                grafica.Configurar(
                    x => Calculadora.Pdf(tipo, x, p1, p2, p3),
                    min,
                    max,
                    a,
                    b,
                    Calculadora.Nombre(tipo)
                );

                grafica.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Revisa los datos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        };

        limpiar.Click += (_, _) =>
        {
            foreach (var campo in campos.Values)
                campo.Clear();

            tabla.Rows.Clear();

            prob.Text = "—";
            media.Text = "—";
            varianza.Text = "—";
            desviacion.Text = "—";

            grafica.Visible = false;
        };

        var exportar = Boton(
            "Exportar a Excel",
            new Point(8, 700),
            new Size(190, 40),
            Color.FromArgb(20, 135, 95),
            Color.White
        );

        exportar.Click += (_, _) =>
            Exportar(tabla, Calculadora.Nombre(tipo), grafica);

        zona.Controls.Add(exportar);
    }

    private void CargarEjemplo(
        TipoDistribucion tipo,
        int numero,
        Dictionary<string, TextBox> campos)
    {
        string[,] datos;

        switch (tipo)
        {
            case TipoDistribucion.Normal:
                datos = new string[,]
                {
                    { "170", "30", "170", "200" },
                    { "100", "15", "90", "120" },
                    { "50", "8", "45", "60" }
                };
                break;

            case TipoDistribucion.ChiCuadrada:
                datos = new string[,]
                {
                    { "5", "0", "10" },
                    { "8", "2", "15" },
                    { "12", "4", "20" }
                };
                break;

            case TipoDistribucion.Fisher:
                datos = new string[,]
                {
                    { "5", "10", "0", "3" },
                    { "8", "15", "0", "4" },
                    { "10", "20", "1", "5" }
                };
                break;

            case TipoDistribucion.Poisson:
                datos = new string[,]
                {
                    { "4", "0", "6" },
                    { "2", "1", "4" },
                    { "8", "3", "12" }
                };
                break;

            default:
                datos = new string[,]
                {
                    { "50", "20", "10", "2", "6" },
                    { "100", "40", "15", "3", "8" },
                    { "30", "10", "8", "1", "5" }
                };
                break;
        }

        if (tipo == TipoDistribucion.Normal)
        {
            campos["p1"].Text = datos[numero - 1, 0];
            campos["p2"].Text = datos[numero - 1, 1];
            campos["a"].Text = datos[numero - 1, 2];
            campos["b"].Text = datos[numero - 1, 3];
        }
        else if (tipo == TipoDistribucion.ChiCuadrada)
        {
            campos["p1"].Text = datos[numero - 1, 0];
            campos["a"].Text = datos[numero - 1, 1];
            campos["b"].Text = datos[numero - 1, 2];
        }
        else if (tipo == TipoDistribucion.Fisher)
        {
            campos["p1"].Text = datos[numero - 1, 0];
            campos["p2"].Text = datos[numero - 1, 1];
            campos["a"].Text = datos[numero - 1, 2];
            campos["b"].Text = datos[numero - 1, 3];
        }
        else if (tipo == TipoDistribucion.Poisson)
        {
            campos["p1"].Text = datos[numero - 1, 0];
            campos["a"].Text = datos[numero - 1, 1];
            campos["b"].Text = datos[numero - 1, 2];
        }
        else
        {
            campos["p1"].Text = datos[numero - 1, 0];
            campos["p2"].Text = datos[numero - 1, 1];
            campos["p3"].Text = datos[numero - 1, 2];
            campos["a"].Text = datos[numero - 1, 3];
            campos["b"].Text = datos[numero - 1, 4];
        }
    }

    private void Comparar()
    {
        Limpiar();

        Titulo(
            "Comparar distribuciones",
            "Compara las cinco distribuciones utilizando un mismo intervalo."
        );

        var panel = new Panel
        {
            Location = new Point(8, 125),
            Size = new Size(500, 480),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        zona.Controls.Add(panel);

        var grafica = new GraficaComparacion
        {
            Location = new Point(530, 125),
            Size = new Size(520, 480)
        };

        zona.Controls.Add(grafica);

        var c = new Dictionary<string, TextBox>();
        int y = 10;

        Campo(panel, c, "Media normal (μ)", "mu", "170", ref y, 250);
        Campo(panel, c, "Desviación normal (σ)", "sigma", "30", ref y, 250);
        Campo(panel, c, "Grados de libertad chi", "chi", "5", ref y, 250);
        Campo(panel, c, "Grados F (d1)", "d1", "5", ref y, 250);
        Campo(panel, c, "Grados F (d2)", "d2", "10", ref y, 250);
        Campo(panel, c, "Lambda de Poisson", "lambda", "4", ref y, 250);
        Campo(panel, c, "Población hipergeométrica (N)", "N", "50", ref y, 250);
        Campo(panel, c, "Éxitos hipergeométricos (K)", "K", "20", ref y, 250);
        Campo(panel, c, "Muestra hipergeométrica (n)", "n", "10", ref y, 250);
        Campo(panel, c, "Límite inferior", "a", "1", ref y, 250);
        Campo(panel, c, "Límite superior", "b", "5", ref y, 250);

        var calcular = Boton(
            "Comparar",
            new Point(300, 445),
            new Size(150, 30),
            Color.FromArgb(45, 105, 190),
            Color.White
        );

        panel.Controls.Add(calcular);

        var grid = CrearTabla();

        grid.Location = new Point(8, 620);
        grid.Size = new Size(1040, 110);

        grid.Columns.Add("dist", "Distribución");
        grid.Columns.Add("prob", "Probabilidad");
        grid.Columns.Add("media", "Valor esperado");
        grid.Columns.Add("var", "Varianza");
        grid.Columns.Add("sd", "Desviación estándar");

        zona.Controls.Add(grid);

        calcular.Click += (_, _) =>
        {
            try
            {
                double mu = Leer(c["mu"]);
                double sigma = Leer(c["sigma"]);
                double chi = Leer(c["chi"]);
                double d1 = Leer(c["d1"]);
                double d2 = Leer(c["d2"]);
                double lambda = Leer(c["lambda"]);
                double n = Leer(c["N"]);
                double k = Leer(c["K"]);
                double muestra = Leer(c["n"]);
                double a = Leer(c["a"]);
                double b = Leer(c["b"]);

                var lista = new[]
                {
                    Calculadora.Calcular(
                        TipoDistribucion.Normal, mu, sigma, a, b),

                    Calculadora.Calcular(
                        TipoDistribucion.ChiCuadrada, chi, 0, a, b),

                    Calculadora.Calcular(
                        TipoDistribucion.Fisher, d1, d2, a, b),

                    Calculadora.Calcular(
                        TipoDistribucion.Poisson, lambda, 0, a, b),

                    Calculadora.Calcular(
                        TipoDistribucion.Hipergeometrica,
                        n, k, a, b, muestra)
                };

                grid.Rows.Clear();

                foreach (var r in lista)
                {
                    grid.Rows.Add(
                        r.Distribucion,
                        r.Probabilidad.ToString("P6"),
                        Calculadora.Numero(r.Media),
                        Calculadora.Numero(r.Varianza),
                        Calculadora.Numero(r.Desviacion)
                    );

                    historial.Add(r);
                }

                grafica.Configurar(
                    mu, sigma, chi, d1, d2,
                    lambda, n, k, muestra, a, b
                );

                grafica.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Revisa los datos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        };

        var exportar = Boton(
            "Exportar comparación a Excel",
            new Point(8, 745),
            new Size(240, 38),
            Color.FromArgb(20, 135, 95),
            Color.White
        );

        exportar.Click += (_, _) =>
            Exportar(grid, "Comparacion", grafica);

        zona.Controls.Add(exportar);
    }

    private void VerHistorial()
    {
        Limpiar();

        Titulo(
            "Historial de cálculos",
            "Los registros se conservan mientras la aplicación permanezca abierta."
        );

        var grid = CrearTabla();

        grid.Location = new Point(8, 125);
        grid.Size = new Size(1050, 470);

        grid.Columns.Add("dist", "Distribución");
        grid.Columns.Add("intervalo", "Intervalo");
        grid.Columns.Add("prob", "Probabilidad");
        grid.Columns.Add("media", "Valor esperado");
        grid.Columns.Add("var", "Varianza");
        grid.Columns.Add("sd", "Desviación estándar");

        foreach (var r in historial)
        {
            grid.Rows.Add(
                r.Distribucion,
                $"[{r.Inferior}; {r.Superior}]",
                r.Probabilidad.ToString("P6"),
                Calculadora.Numero(r.Media),
                Calculadora.Numero(r.Varianza),
                Calculadora.Numero(r.Desviacion)
            );
        }

        zona.Controls.Add(grid);

        var exportar = Boton(
            "Exportar historial a Excel",
            new Point(8, 620),
            new Size(230, 40),
            Color.FromArgb(20, 135, 95),
            Color.White
        );

        exportar.Click += (_, _) =>
            Exportar(grid, "Historial");

        zona.Controls.Add(exportar);
    }

    private static void Campo(
        Control p,
        Dictionary<string, TextBox> c,
        string etiqueta,
        string clave,
        string valor,
        ref int y,
        int ancho = 200)
    {
        p.Controls.Add(new Label
        {
            Text = etiqueta,
            Location = new Point(16, y + 4),
            Size = new Size(ancho, 25),
            ForeColor = Color.FromArgb(23, 36, 58)
        });

        var t = new TextBox
        {
            Name = "txt" + clave,
            Text = valor,
            Location = new Point(ancho + 25, y),
            Size = new Size(125, 27),
            BorderStyle = BorderStyle.FixedSingle
        };

        p.Controls.Add(t);
        c[clave] = t;

        y += 38;
    }

    private static Label ResultadoLabel(
        Control p, string titulo, int y)
    {
        p.Controls.Add(new Label
        {
            Text = titulo,
            Location = new Point(18, y),
            AutoSize = true,
            ForeColor = Color.Gray
        });

        var valor = new Label
        {
            Text = "—",
            Location = new Point(18, y + 22),
            AutoSize = true,
            ForeColor = Color.FromArgb(23, 36, 58),
            Font = new Font("Segoe UI", 14, FontStyle.Bold)
        };

        p.Controls.Add(valor);

        return valor;
    }

    private static Button Boton(
        string texto,
        Point lugar,
        Size tamano,
        Color color,
        Color letra)
    {
        var b = new Button
        {
            Text = texto,
            Location = lugar,
            Size = tamano,
            BackColor = color,
            ForeColor = letra,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };

        b.FlatAppearance.BorderSize = 0;

        return b;
    }

    private static DataGridView CrearTabla()
    {
        return new DataGridView
        {
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            AllowUserToAddRows = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            Font = new Font("Segoe UI", 9),
            ColumnHeadersHeight = 38
        };
    }

    private static double Leer(TextBox t)
    {
        if (double.TryParse(
            t.Text,
            NumberStyles.Float,
            CultureInfo.CurrentCulture,
            out double v))
            return v;

        if (double.TryParse(
            t.Text,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out v))
            return v;

        throw new ArgumentException(
            $"'{t.Text}' no es un número válido."
        );
    }

    private static void Exportar(
        DataGridView grid,
        string nombre,
        Control grafica = null)
    {
        if (grid.Rows.Count == 0)
        {
            MessageBox.Show("No hay resultados para exportar.");
            return;
        }

        using var dialogo = new SaveFileDialog
        {
            Filter = "Archivo de Excel (*.xlsx)|*.xlsx",
            FileName = "Resultados_" +
                nombre.Replace(" ", "_") + ".xlsx"
        };

        if (dialogo.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            using var libro = new XLWorkbook();

            // HOJA DE RESULTADOS
            var hoja = libro.Worksheets.Add("Resultados");

            hoja.Cell("A1").Value = "REPORTE ESTADÍSTICO";
            hoja.Range(1, 1, 1, grid.Columns.Count).Merge();

            hoja.Cell("A1").Style.Font.Bold = true;
            hoja.Cell("A1").Style.Font.FontSize = 16;
            hoja.Cell("A1").Style.Font.FontColor = XLColor.White;
            hoja.Cell("A1").Style.Fill.BackgroundColor =
                XLColor.FromHtml("#17243A");

            hoja.Cell("A2").Value = "Tipo de reporte:";
            hoja.Cell("B2").Value = nombre;

            hoja.Cell("A3").Value = "Fecha de generación:";
            hoja.Cell("B3").Value =
                DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            hoja.Cell("A5").Value = "RESULTADOS";
            hoja.Cell("A5").Style.Font.Bold = true;
            hoja.Cell("A5").Style.Font.FontSize = 12;

            for (int col = 0; col < grid.Columns.Count; col++)
            {
                var celda = hoja.Cell(6, col + 1);

                celda.Value = grid.Columns[col].HeaderText;
                celda.Style.Font.Bold = true;
                celda.Style.Font.FontColor = XLColor.White;
                celda.Style.Fill.BackgroundColor =
                    XLColor.FromHtml("#2D69BE");

                celda.Style.Alignment.Horizontal =
                    XLAlignmentHorizontalValues.Center;
            }

            for (int row = 0; row < grid.Rows.Count; row++)
            {
                for (int col = 0; col < grid.Columns.Count; col++)
                {
                    hoja.Cell(row + 7, col + 1).Value =
                        grid.Rows[row].Cells[col].Value?.ToString() ?? "";
                }
            }

            hoja.Columns().AdjustToContents();
            hoja.SheetView.FreezeRows(6);
            hoja.RangeUsed()?.SetAutoFilter();

            var rangoResultados = hoja.RangeUsed();

            if (rangoResultados != null)
            {
                rangoResultados.Style.Border.OutsideBorder =
                    XLBorderStyleValues.Thin;

                rangoResultados.Style.Border.InsideBorder =
                    XLBorderStyleValues.Thin;
            }

            // HOJA DE INFORMACIÓN
            var informacion = libro.Worksheets.Add("Información");

            informacion.Cell("A1").Value = "INFORMACIÓN DEL REPORTE";
            informacion.Range("A1:B1").Merge();

            informacion.Cell("A1").Style.Font.Bold = true;
            informacion.Cell("A1").Style.Font.FontSize = 16;
            informacion.Cell("A1").Style.Font.FontColor = XLColor.White;
            informacion.Cell("A1").Style.Fill.BackgroundColor =
                XLColor.FromHtml("#17243A");

            informacion.Cell("A3").Value = "Tipo de reporte";
            informacion.Cell("B3").Value = nombre;

            informacion.Cell("A4").Value = "Fecha de generación";
            informacion.Cell("B4").Value =
                DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            informacion.Cell("A5").Value = "Cantidad de registros";
            informacion.Cell("B5").Value = grid.Rows.Count;

            informacion.Cell("A6").Value = "Contenido";
            informacion.Cell("B6").Value =
                "Resultados de cálculos estadísticos y probabilísticos.";

            informacion.Cell("A7").Value = "Gráfica";
            informacion.Cell("B7").Value =
                grafica != null && grafica.Visible
                ? "Incluida en la hoja Grafica."
                : "No disponible para este reporte.";

            informacion.Range("A3:A7").Style.Font.Bold = true;
            informacion.Columns().AdjustToContents();
            informacion.Column("B").Width = 65;
            informacion.Column("B").Style.Alignment.WrapText = true;

            // HOJA DE GRÁFICA
            if (grafica != null &&
                grafica.Visible &&
                grafica.Width > 0 &&
                grafica.Height > 0)
            {
                using var imagen = new Bitmap(
                    grafica.Width,
                    grafica.Height
                );

                grafica.DrawToBitmap(
                    imagen,
                    new Rectangle(
                        0,
                        0,
                        imagen.Width,
                        imagen.Height
                    )
                );

                using var memoria = new MemoryStream();

                imagen.Save(
                    memoria,
                    System.Drawing.Imaging.ImageFormat.Png
                );

                memoria.Position = 0;

                var hojaGrafica = libro.Worksheets.Add("Grafica");

                hojaGrafica.Cell("A1").Value =
                    "GRÁFICA DE RESULTADOS";

                hojaGrafica.Cell("A1").Style.Font.Bold = true;
                hojaGrafica.Cell("A1").Style.Font.FontSize = 16;

                hojaGrafica.AddPicture(memoria)
                    .MoveTo(hojaGrafica.Cell("A3"));

                hojaGrafica.Column("A").Width = 25;
            }

            libro.SaveAs(dialogo.FileName);

            MessageBox.Show(
                "El reporte se exportó correctamente.",
                "Exportación completada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Error al exportar: " + ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
}
