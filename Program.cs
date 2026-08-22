Console.Write("Escribe una palabra o frase para invertir: ");
string texto = Console.ReadLine() ?? ""; //?? "" rvita que sea nulo

char[] caracteres = texto.ToCharArray(); //Convertimos a un arreglo de caracteres

Array.Reverse(caracteres); //invertimos el arreglo

string textoInvertido = new string(caracteres); //creamos un nuevo string con los caracteres invertidos

Console.WriteLine($"Resultado: {textoInvertido}");