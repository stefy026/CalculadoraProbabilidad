CALCULADORA ESTADÍSTICA - .NET 10 WINDOWS FORMS

Incluye:
- Distribución normal, chi-cuadrada y F (Fisher-Snedecor).
- Probabilidad por intervalo P(a < X < b).
- Valor esperado, varianza y desviación estándar.
- Gráfica de densidad con sombreado aproximado del intervalo.
- Comparación de las tres distribuciones para un mismo intervalo.
- Historial durante la sesión.
- Exportación de tablas a Excel.

Para abrir:
1. Extrae el ZIP.
2. Abre CalculadoraEstadistica.csproj en Visual Studio.
3. Espera la restauración de paquetes NuGet.
4. Compila y ejecuta con F5.

Requisitos: SDK .NET 10 y Visual Studio con soporte para Windows Forms .NET 10.

Notas:
- La distribución F tiene media solo cuando d2 > 2.
- La varianza y desviación estándar de F solo existen cuando d2 > 4.
- Si no existen, la aplicación muestra "No definida".
- El historial se conserva mientras la aplicación está abierta.
- La gráfica representa visualmente la densidad y el intervalo seleccionado.
- El proyecto usa MathNet.Numerics para cálculos y ClosedXML para Excel.
- El código de interfaz se construye desde C# para que sea fácil de modificar sin depender de archivos Designer.
