
using System.Globalization;
using System.Security.Cryptography;

namespace JogoDaForca.ConsoleApp;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        while (true)
        {
            string? dificuldadeSelecionada = ExibirCabecalho();

            string palavraAleatoria = "";

            switch (dificuldadeSelecionada)
            {
                case "1":
                    palavraAleatoria = EscolherAnimalAleatorio();
                    break;

                case "2":
                    palavraAleatoria = EscolherFrutaAleatoria();
                    break;

                case "3":
                    palavraAleatoria = EscolherPaisAleatorio();
                    break;

                default:
                    Console.WriteLine("Dificuldade inválida! Tente novamente.");
                    Console.ReadLine();
                    continue;

            }

            char[] letrasAcertadas = PreencherLetrasAcertadas(palavraAleatoria);

            ExecutarTentativas(letrasAcertadas, palavraAleatoria);

            if (!JogadorDesejaContinuar())
                break;
        }
    }

    static string ExibirCabecalho()
    {
        Console.Clear();
        Console.WriteLine("============================");
        Console.WriteLine("Jogo da Forca");
        Console.WriteLine("============================\n");

        Console.WriteLine("================================");
        Console.WriteLine("1- Animais");
        Console.WriteLine("2- Frutas");
        Console.WriteLine("3- Países");
        Console.WriteLine("================================\n");

        Console.Write("Digite uma difuldade: ");
        string? dificuldadeSelecionada = Console.ReadLine();

        return dificuldadeSelecionada!;
    }

    static string EscolherAnimalAleatorio()
    {
        string[] Animais = [
        "CACHORRO",
        "GATO",
        "ELEFANTE",
        "LEÃO",
        "TIGRE",
        "URSO",
        "GIRAFA",
        "ZEBRA",
        "CAVALO",
        "MACACO",
        "GORILA",
        "LOBO",
        "RAPOSA",
        "COELHO",
        "CANGURU",
        "PANDA",
        "TARTARUGA",
        "CROCODILO",
        "JACARÉ",
        "TUBARÃO",
        "BALEIA",
        "GOLFINHO",
        "ÁGUIA",
        "CORUJA",
        "PINGUIM",
        "GALINHA",
        "PATO",
        "PORCO",
        "VACA",
        "CABRA"
        ];

        int indiceAleatorio = RandomNumberGenerator.GetInt32(Animais.Length);

        string palavraAleatoria = Animais[indiceAleatorio];

        return palavraAleatoria;
    }
    static string EscolherFrutaAleatoria()
    {
        string[] Frutas = [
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

        int indiceAleatorio = RandomNumberGenerator.GetInt32(Frutas.Length);

        string palavraAleatoria = Frutas[indiceAleatorio];

        return palavraAleatoria;
    }
    static string EscolherPaisAleatorio()
    {
        string[] Paises = [
        "BRASIL",
        "CANADÁ",
        "JAPÃO",
        "ALEMANHA",
        "ARGENTINA",
        "FRANÇA",
        "ITÁLIA",
        "ESPANHA",
        "PORTUGAL",
        "MÉXICO",
        "ESTADOS UNIDOS",
        "CHINA",
        "ÍNDIA",
        "AUSTRÁLIA",
        "RÚSSIA",
        "ÁFRICA DO SUL",
        "COREIA DO SUL",
        "NORUEGA",
        "SUÉCIA",
        "FINLÂNDIA",
        "DINAMARCA",
        "HOLANDA",
        "BÉLGICA",
        "SUÍÇA",
        "POLÔNIA",
        "GRÉCIA",
        "TURQUIA",
        "EGITO",
        "NIGÉRIA",
        "CHILE"
       ];

        int indiceAleatorio = RandomNumberGenerator.GetInt32(Paises.Length);

        string palavraAleatoria = Paises[indiceAleatorio];

        return palavraAleatoria;
    }
    static char[] PreencherLetrasAcertadas(string palavraAleatoria)
    {
        char[] letrasAcertadas = new char[palavraAleatoria.Length];

        for (int caractere = 0; caractere < letrasAcertadas.Length; caractere++)
        {
            letrasAcertadas[caractere] = '_';
        }

        return letrasAcertadas;
    }
    static void ExecutarTentativas(char[] letrasAcertadas, string palavraAleatoria)
    {
        bool jogadorAcertouPalavra = false;
        bool jogadorPerdeu = false;

        int quantidadeErros = 0;

        char[] letrasDigitadas = new char[100];
        int quantidadeLetrasDigitadas = 0;


        while (!jogadorAcertouPalavra && !jogadorPerdeu)
        {
            DesenharForca(quantidadeErros);

            Console.WriteLine("Letras acertadas: " + string.Join("", letrasAcertadas));
            Console.WriteLine("Erros cometidos: " + quantidadeErros);

            Console.Write("\nDigite uma letra ou tente adivinhar a palavra inteira: ");
            string? chute = Console.ReadLine()?.ToUpper();

            if (string.IsNullOrWhiteSpace(chute))
            {
                Console.WriteLine("Digite um caractere válido.");
                Console.ReadLine();
                continue;
            }

            if (string.IsNullOrWhiteSpace(chute))
            {
                Console.WriteLine("Digite algo válido.");
                Console.ReadLine();
                continue;
            }

            if (chute.Length > 1)
            {
                CompareInfo comparadorChute = CultureInfo.CurrentCulture.CompareInfo;

                if (comparadorChute.Compare(chute, palavraAleatoria, CompareOptions.IgnoreNonSpace) == 0)
                {
                    jogadorAcertouPalavra = true;
                }
                else
                {
                    quantidadeErros++;
                    Console.WriteLine("Palavra incorreta!");
                    Console.ReadLine();
                }
            }
            else
            {
                char letraChute = char.ToUpper(Convert.ToChar(chute));

                bool letraRepetida = false;

                for (int i = 0; i < quantidadeLetrasDigitadas; i++)
                {
                    if (letrasDigitadas[i] == letraChute)
                    {
                        letraRepetida = true;
                        break;
                    }
                }

                if (letraRepetida)
                {
                    Console.WriteLine("-------------------------------");
                    Console.WriteLine("Você já digitou essa letra, tente novamente.");
                    Console.WriteLine("-------------------------------");
                    Console.ReadLine();
                    continue;
                }

                letrasDigitadas[quantidadeLetrasDigitadas] = letraChute;
                quantidadeLetrasDigitadas++;

                bool letraFoiEncontrada = false;

                CompareInfo comparador = CultureInfo.CurrentCulture.CompareInfo;

                for (int contador = 0; contador < palavraAleatoria.Length; contador++)
                {
                    char letraAtual = palavraAleatoria[contador];

                    if (comparador.Compare(
                        letraChute.ToString(),
                        letraAtual.ToString(),
                        CompareOptions.IgnoreNonSpace) == 0
                    )
                    {
                        letrasAcertadas[contador] = letraAtual;
                        letraFoiEncontrada = true;
                    }
                }

                if (letraFoiEncontrada == false)
                    quantidadeErros++;

            }

            if (!jogadorAcertouPalavra)
            {
                jogadorAcertouPalavra = palavraAleatoria == string.Join("", letrasAcertadas);
            }

            jogadorPerdeu = quantidadeErros > 5;

            if (jogadorAcertouPalavra)
            {
                Console.WriteLine("---------------------------------");
                Console.WriteLine($"Você acertou! A palavra secreta era {palavraAleatoria}.");
                Console.WriteLine("---------------------------------");
            }
            if (jogadorPerdeu)
            {
                Console.WriteLine("---------------------------------");
                Console.WriteLine($"Você errou! Tente novamente. A Palavra era {palavraAleatoria}!");
                Console.WriteLine("---------------------------------");
            }

            Console.ReadLine();
        }
    }

    static void DesenharForca(int quantidadeErros)
    {
        Console.Clear();
        Console.WriteLine("============================");
        Console.WriteLine("Jogo da Forca");
        Console.WriteLine("============================");

        if (quantidadeErros == 0)
        {
            Console.WriteLine(@" ___________        ");
            Console.WriteLine(@" |/        |        ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@"_|____              ");
        }

        else if (quantidadeErros == 1)
        {
            Console.WriteLine(@" ___________        ");
            Console.WriteLine(@" |/        |        ");
            Console.WriteLine(@" |         O        ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@"_|____              ");
        }

        else if (quantidadeErros == 2)
        {
            Console.WriteLine(@" ___________        ");
            Console.WriteLine(@" |/        |        ");
            Console.WriteLine(@" |         O       ");
            Console.WriteLine(@" |         |        ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@"_|____              ");
        }

        else if (quantidadeErros == 3)
        {
            Console.WriteLine(@" ___________        ");
            Console.WriteLine(@" |/        |        ");
            Console.WriteLine(@" |         O        ");
            Console.WriteLine(@" |        /|        ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@"_|____              ");
        }

        else if (quantidadeErros == 4)
        {
            Console.WriteLine(@" ___________        ");
            Console.WriteLine(@" |/        |        ");
            Console.WriteLine(@" |         O       ");
            Console.WriteLine(@" |        /|\       ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@"_|____              ");
        }

        else if (quantidadeErros == 5)
        {
            Console.WriteLine(@" ___________        ");
            Console.WriteLine(@" |/        |        ");
            Console.WriteLine(@" |         O       ");
            Console.WriteLine(@" |        /|\       ");
            Console.WriteLine(@" |        / \       ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@"_|____              ");
        }

        Console.WriteLine("=================================");
    }

    static bool JogadorDesejaContinuar()
    {
        Console.Write("Deseja continuar o jogo? (s/N): ");
        string? opcaoContinuar = Console.ReadLine()?.ToUpper();

        if (opcaoContinuar != "S")
            return false;

        return true;
    }
}
