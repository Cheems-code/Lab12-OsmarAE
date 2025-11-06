namespace Lab12_OsmarAE.Notifications 
{
    public class NotificationService
    {
        public void SendNotification(string user)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[{DateTime.Now:G}] INTENTANDO enviar notificación a '{user}'... Esto fallará.");
            Console.ResetColor();

            throw new ApplicationException("Error simulado: No se pudo conectar al servidor de correo.");
        }
    }
}