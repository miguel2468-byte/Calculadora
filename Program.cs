internal class Program
{
    private static float CalcularSoma(float a, float b)
    {
        return a + b;
    }

    private static float CalcularSubtracao(float a, float b)
    {
        return a - b;
    }

    private static float CalcularMultiplicacao(float a, float b)
    {
        return a * b;
    }

    private static float CalcularDivisao(float a, float b)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Divisão por zero não é permitida.");
        }

        return (float)a / b;
    }

    private static void Calculadora()
    {
        bool sair = false;

        do
        {
            Console.WriteLine("Escolha uma operação:");
            Console.WriteLine("1 - Soma");
            Console.WriteLine("2 - Subtração");
            Console.WriteLine("3 - Multiplicação");
            Console.WriteLine("4 - Divisão");
            Console.WriteLine("0 - Sair");

            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    Console.WriteLine("Digite o primeiro número:");
                    float a = float.Parse(Console.ReadLine());
                    Console.WriteLine("Digite o segundo número:");
                    float b = float.Parse(Console.ReadLine());
                    Console.WriteLine($"Resultado da soma: {CalcularSoma(a, b)}");
                    break;

                case "2":
                    Console.WriteLine("Digite o primeiro número:");
                    a = float.Parse(Console.ReadLine());
                    Console.WriteLine("Digite o segundo número:");
                    b = float.Parse(Console.ReadLine());
                    Console.WriteLine($"Resultado da subtração: {CalcularSubtracao(a, b)}");
                    break;

                case "3":
                    Console.WriteLine("Digite o primeiro número:");
                    a = float.Parse(Console.ReadLine());
                    Console.WriteLine("Digite o segundo número:");
                    b = float.Parse(Console.ReadLine());
                    Console.WriteLine($"Resultado da multiplicação: {CalcularMultiplicacao(a, b)}");
                    break;

                case "4":
                    Console.WriteLine("Digite o primeiro número:");
                    a = float.Parse(Console.ReadLine());
                    Console.WriteLine("Digite o segundo número:");
                    b = float.Parse(Console.ReadLine());

                    try
                    {
                        float divisao = CalcularDivisao(a, b);
                        Console.WriteLine($"Resultado da divisão: {divisao}");
                    }
                    catch (DivideByZeroException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;

                case "0":
                    sair = true;
                    break;

                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;
            }
        } while (!sair);
    }

    private static void Main(string[] args)
    {
        Calculadora();
    }
}
