using System;
using System.Collections.Generic;

var contactos = new List<string>();

while (true)
{
    Console.WriteLine("\n1. Agregar  2. Listar  3. Buscar  4. Eliminar 5. Salir");
    Console.Write("Opción: ");
    var opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            Console.Write("Nombre: ");
            var nombre = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nombre))
                contactos.Add(nombre.Trim());
            break;

        case "2":
            if (contactos.Count == 0)
                Console.WriteLine("Sin contactos aún.");
            else
                contactos.ForEach(c => Console.WriteLine($" • {c}"));
            break;

        case "3":
            Console.Write("Buscar: ");
            var q = Console.ReadLine()?.ToLower() ?? "";
            var encontrados = contactos.FindAll(c => c.ToLower().Contains(q));
            Console.WriteLine($"{encontrados.Count} resultado(s)");
            break;

        case "4":
            Console.Write("Ingresa el nombre del contacto a eliminar: ");
            var eliminar = Console.ReadLine()?.Trim() ?? "";

            if (contactos.Remove(eliminar))
                Console.WriteLine("Eliminado");
            else
            {
                Console.WriteLine("No se encontro el contacto");
            }
            break;
        
        case "5":
            return;
    }
}