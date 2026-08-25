Console.WriteLine("Ingresa las calificaciones una por una, escribe 'end' para terminar");

List<double> calificaciones = new List<double>();

while (true)
{
    Console.Write("Calificacion (o 'end'): ");
    string entrada = Console.ReadLine()?.ToLower() ?? "";

    if (entrada == "end")
    {
        break;
    }
    if (double.TryParse(entrada, out double calificacion)) //convertir texto a decimal
    {
        calificaciones.Add(calificacion);
    }
    else
    {
        Console.WriteLine("Ingresa un numero valido");
    }
}

if (calificaciones.Count > 0)
{
    double promedio = calificaciones.Average();

    Console.WriteLine($"El promedio es: {promedio:F2}"); //:F2 para mostrar solo 2 decimales
}
else
{
    Console.WriteLine("No se ingreso ninguna calificacion");
}