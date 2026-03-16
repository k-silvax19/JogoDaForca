using System.Security.Cryptography.X509Certificates;
namespace JogoDaForca.ConsoleApp1;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("============================");
            Console.WriteLine("Jogo da Forca");
            Console.WriteLine("============================");

            string palavraAleatoria = PalavraAleatoria();

            char[] letrasAcertadas = new char[palavraAleatoria.Length];

            for (int caractere = 0; caractere < letrasAcertadas.Length; caractere++)
            {
                letrasAcertadas[caractere] = '_';
            }

            Console.Write("Deseja continuar o jogo?");
            string? continuar = Console.ReadLine()?.ToUpper();

            if (continuar != "S")
            {
                break;
            }
        }
    }

    static string PalavraAleatoria()
    {
        string[] palavras = [
            "ABACATE",
            "ABACAXI",
            "ACEROLA",
            "AÇAÍ",
            "ARAÇÁ",
            "ABACATE",
            "BACABA",
            "BACURI",
            "BANANA",
            "CAJÁ",
            "CAJU",
            "CARAMBOLA",
            "CUPUAÇU",
            "GRAVIOLA",
            "GOIABA",
            "JABUTICABA",
            "JENIPAPO",
            "MAÇÃ",
            "MANGABA",
            "MANGA",
            "MARACUJÁ",
            "MURICI",
            "PEQUI",
            "PITANGA",
            "PITAYA",
            "SAPOTI",
            "TANGERINA",
            "UMBU",
            "UVA",
            "UVAIA"
        ];

        int palavraAleatoria =
    }
}
