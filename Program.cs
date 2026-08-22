using System.Collections;
using System.Threading.Tasks.Dataflow;

Console.Write("Escribe una palabra o frase para contar sus vocales: ");

string frase = Console.ReadLine()?.ToLower() ?? "";

int contador = 0;

foreach (char letra in frase) //es un for que recorre colecciones, string es una coleccion de caracteres
{
    switch(letra)
    {
        case 'a':
        case 'e':
        case 'i':
        case 'o':
        case 'u':
            contador++;
            break;
    }
}

Console.WriteLine($"La frase tiene {contador} vocales");
