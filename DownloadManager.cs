namespace lohran_mendes_DR4_TP1;

public class DownloadManager
{
    public static void Download()
    {
        // simula 3 segundos de download
        Thread.Sleep(5000);
        Action downloadCompleted = DownloadCompleted;
        downloadCompleted();
    }

    private static void DownloadCompleted()
    {
        Console.WriteLine("O Download foi concluído com sucesso!");
    }
}