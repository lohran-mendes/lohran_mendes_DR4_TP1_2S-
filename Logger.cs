namespace lohran_mendes_DR4_TP1;

public class Logger
{
    // Crie uma classe Logger com três métodos: LogToConsole, LogToFile, LogToDatabase.

    public static void Log(string message)
    {
        Action<string> logs = LogToConsole;
        logs += LogToFile;
        logs += LogToDatabase;
        logs(message);
    }
    
    private static void LogToConsole(string message)
    {
        Console.WriteLine("Mensagem de Log no Console: " + message);
    }
    private static void LogToFile(string message)
    {
        Console.WriteLine("Mensagem de Log no Arquivo: " + message);
    }

    private static void LogToDatabase(string message)
    {
        Console.WriteLine("Mensagem de Log no Database: " + message);
    }
    
}