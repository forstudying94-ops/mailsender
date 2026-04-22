namespace WebApplication2.Models;

public class emstring
{
    public List<string> Emails { get; set; } = new();
    public emstring(List<string> emails) => Emails = emails;
    public emstring () {}
}