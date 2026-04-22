namespace WebApplication2.Models;

public class EmailSenderViewModel
{
    public emstring EmailData { get; set; } = new emstring();
    public string? SenderEmail { get; set; }
    public string? SenderPassword { get; set; }
    public string SmtpHost { get; set; } = "smtp.gmail.com";
    public int SmtpPort { get; set; } = 587;
    public string? Subject { get; set; }
    public string? Body { get; set; }
}