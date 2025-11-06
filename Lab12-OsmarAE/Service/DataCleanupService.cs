namespace Lab12_OsmarAE.Notifications;

public class DataCleanupService
{
    public void PerformCleanup()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[{DateTime.Now:G}] TAREA RECURRENTE: Realizando limpieza de datos... Registros antiguos eliminados.");
        Console.ResetColor();
    }
}
