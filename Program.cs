Console.Write("Ingresa una palabra o frase para saber si es palindromo: ");

string entrada = Console.ReadLine() ?? "";

string textoLimpio = entrada.Replace(" ", "").ToLower();

char[] caracteres = textoLimpio.ToCharArray();

Array.Reverse(caracteres);

string textoInvertido = new string(caracteres);

if(textoInvertido == textoLimpio)
{
    Console.WriteLine("Si es palindromo");
}
else
{
    Console.WriteLine("No es palindromo");
}