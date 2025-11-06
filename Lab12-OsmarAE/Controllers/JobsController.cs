using Hangfire;
using Lab12_OsmarAE.Notifications;
using Microsoft.AspNetCore.Mvc;

namespace Lab12_OsmarAE.Controllers;

[ApiController]
[Route("[controller]")]
public class JobsController : ControllerBase
{
    [HttpPost("fire-and-forget")]
    public IActionResult FireAndForget()
    {
        var jobId = BackgroundJob.Enqueue(() => new NotificationService().SendNotification("usuario1"));
        return Ok($"Job Fire-and-Forget creado con ID: {jobId}");
    }

    [HttpPost("delayed")]
    public IActionResult Delayed()
    {
        var jobId = BackgroundJob.Schedule(() => new NotificationService().SendNotification("usuario2"), TimeSpan.FromMinutes(1));
        return Ok($"Job Delayed creado con ID: {jobId}. Se ejecutará en 1 minuto.");
    }

    [HttpPost("recurring")]
    public IActionResult Recurring()
    {
        RecurringJob.AddOrUpdate("job-notificacion-minute",
            () => new NotificationService().SendNotification("usuario_x_min"),
            Cron.Minutely);
        return Ok("Job Recurrente 'job-notificacion-minute' configurado para ejecutarse cada minuto.");
    }
}