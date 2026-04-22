using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;
using System.Net;
using System.Net.Mail;
namespace WebApplication2.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View(new EmailSenderViewModel());
    }
    [HttpPost]
    public async Task<IActionResult> Getfile(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            TempData["Error"] = "лераблять файл загрузи!";
            return View("Index", new EmailSenderViewModel());
        }

        var emails = new List<string>();
        using var stream = file.OpenReadStream();
        using var reader = new StreamReader(stream);

        while (await reader.ReadLineAsync() is { } line)
        {
            if (!string.IsNullOrWhiteSpace(line))
                emails.Add(line.Trim());
        }

        var model = new EmailSenderViewModel 
        { 
            EmailData = new emstring(emails) 
        };

        return View("Index", model);
    }
    [HttpPost]
    public async Task<IActionResult> SendEmails(EmailSenderViewModel model)
    {
        if (model.EmailData?.Emails == null || !model.EmailData.Emails.Any())
        {
            TempData["Error"] = "Список пуст, слать некому!";
            return View("Index", model);
        }

        using var client = new SmtpClient(model.SmtpHost, model.SmtpPort)
        {
            Credentials = new NetworkCredential(model.SenderEmail, model.SenderPassword),
            EnableSsl = true
        };

        int count = 0;
        foreach (var email in model.EmailData.Emails)
        {
            try
            {
                var msg = new MailMessage(model.SenderEmail, email, model.Subject, model.Body)
                {
                    IsBodyHtml = true
                };
                await client.SendMailAsync(msg);
                count++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Косяк с {email}: {ex.Message}");
            }
        }

        TempData["Message"] = $"Красава! Отправлено писем: {count}";
        return View("Index", model);
    }
}
