using System.Net;
using System.Net.Mail;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendAsync(string to, string subject, string body)
    {
        var address = _config["Email:Address"];
        var password = _config["Email:Password"];

        var client = new SmtpClient("smtp.gmail.com")
        {
            Port = 587,
            Credentials = new NetworkCredential(address, password),
            EnableSsl = true
        };

        var mail = new MailMessage
        {
            From = new MailAddress(address!),
            Subject = subject,
            Body = body
        };

        mail.To.Add(to);

        await client.SendMailAsync(mail);
    }
}
