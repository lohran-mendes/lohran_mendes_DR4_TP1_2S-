namespace lohran_mendes_DR4_TP1;

public class LoggerWithInvoke
{
    
    // Crie uma classe Logger com três métodos: LogToConsole, LogToFile, LogToDatabase.

    public static void Log(string message)
    {
        Action<string> logs = null;
        logs?.Invoke(message);
    }
    
    private static void LogToConsole(string message)
    {
        Console.WriteLine("Mensagem de Log no Console usando o Invoke: " + message);
    }
    private static void LogToFile(string message)
    {
        Console.WriteLine("Mensagem de Log no Arquivo usando o Invoke: " + message);
    }

    private static void LogToDatabase(string message)
    {
        Console.WriteLine("Mensagem de Log no Database usando o Invoke: " + message);
    }

}