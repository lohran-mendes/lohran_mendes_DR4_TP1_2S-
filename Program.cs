namespace lohran_mendes_DR4_TP1;

internal static class Program
{
    private delegate decimal CalculateDiscount(decimal productValue);

    private static void Main()
    {
        // Todos os 7 Exercícios estão aqui, execute com o Ctrl + F5!
        // O código da sua implementação pode ser visto mais abaixo!
        Question1();
        Question2();
        Question3();
        Question4();
        Question5();
        Question6();
        Question7();
    }

    private static void Question1()
    {
        Console.WriteLine("Exercício 1:");
        Console.WriteLine("informe o preço original de um produto");
        decimal productValue;
        while (!decimal.TryParse(Console.ReadLine(), out productValue))
        {
            Console.WriteLine("Formato inválido, tente novamente apenas com números.");
        }

        CalculateDiscount discount = ImplementsDiscount;
        Console.WriteLine($"O valor do produto com desconto é {discount(productValue):C}");
    }

    private static void Question2()
    {
        Console.WriteLine("\nExercício 2:");
        Console.WriteLine("Escolha uma opção de idioma:");
        Console.WriteLine("1 - Português");
        Console.WriteLine("2 - Inglês");
        Console.WriteLine("3 - Espanhol");
        int option;
        while (!int.TryParse(Console.ReadLine(), out option) || option < 1 || option > 3)
        {
            Console.WriteLine("Formato inválido, tente novamente apenas com números inteiros de 1 a 3.");
        }
        Action<int> msgWelcome = MsgWelcome;
        msgWelcome(option);
    }

    private static void Question3()
    {
        Console.WriteLine("\nExercício 3:");
        double baseValue, heightValue;
        Console.WriteLine("Insira o tamanho da base do retângulo:");
        while (!double.TryParse(Console.ReadLine(), out baseValue))
        {
            Console.WriteLine("Formato inválido, tente novamente apenas com números.");
        }

        Console.WriteLine("Agora insira o tamanho da altura do retângulo:");
        while (!double.TryParse(Console.ReadLine(), out heightValue))
        {
            Console.WriteLine("Formato inválido, tente novamente apenas com números.");
        }
        Func<double, double, double> area = CalculateArea;
        Console.WriteLine($"A área do retângulo é {area(baseValue, heightValue):F2}m²");
    }

    private static void Question4()
    {
        Console.WriteLine("\nExercício 4:");
        float t;
        Console.WriteLine("Informe a temperatura:");
        while (!float.TryParse(Console.ReadLine(), out t))
            Console.WriteLine("Formato inválido, tente novamente apenas com números.");
        
        TemperatureExceeded temperature = new(t);
        temperature.CheckTemperature();
    }
    
    private static void Question5()
    {
        Console.WriteLine("\nExercício 5:");
        Console.WriteLine("O Download está sendo realizado, aguarde um momento...");
        DownloadManager.Download();
    }

    private static void Question6()
    {
        Console.WriteLine("\nExercício 6:");
        Console.WriteLine("Informe a mensagem que deseja registrar no log:");
        var message = Console.ReadLine();
        while (string.IsNullOrWhiteSpace(message))
        {
            Console.WriteLine("Você precisa informar uma mensagem para o log!");
            message = Console.ReadLine();
        }
        Logger.Log(message);
    }
    
    private static void Question7()
    {
        Console.WriteLine("\nExercício 7:");
        Console.WriteLine("Informe a mensagem que deseja registrar no log com invoke:");
        var message = Console.ReadLine();
        while (string.IsNullOrWhiteSpace(message))
        {
            Console.WriteLine("Você precisa informar uma mensagem para o log!");
            message = Console.ReadLine();
        }
        LoggerWithInvoke.Log(message);
        Console.WriteLine("Nenhum erro foi  conforme pedido!");
    }

    private static decimal ImplementsDiscount(decimal productValue)
    {
        return productValue * 0.9m;
    }

    private static void MsgWelcome(int option)
    {
        switch (option)
        {
            case 1:
                Console.WriteLine("Bem vindo!");
                break;
            case 2:
                Console.WriteLine("Welcome!");
                break;
            case 3:
                Console.WriteLine("Bienvenido!");
                break;
            default:
                Console.WriteLine("Opção inválida!");
                break;
        }
    }
    
    private static double CalculateArea(double baseValue, double heightValue)
    {
        return baseValue * heightValue;
    }
}