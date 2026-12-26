using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace university.ai.assistant.Services;

public class EmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendEmailAsync(string recipient, string subject, string body)
    {
        var settings = _configuration.GetSection("EmailSettings");

        var senderEmail = settings["SenderEmail"]
            ?? throw new InvalidOperationException("Sender email missing.");

        var password = settings["AppPassword"]
            ?? throw new InvalidOperationException("App password missing.");

        var host = settings["Host"] ?? "smtp.gmail.com";
        var port = settings.GetValue<int>("Port", 587);

        var message = new MimeMessage();

        message.From.Add(new MailboxAddress(settings["SenderName"] ?? "University AI Assistant", senderEmail));

        message.To.Add(MailboxAddress.Parse(recipient));

        message.Subject = subject;

        message.Body = new TextPart("html")
        {
            Text = body
        };

        using var client = new SmtpClient();

        client.Timeout = 15000;

        await client.ConnectAsync(
            host,
            port,
            SecureSocketOptions.StartTls);

        await client.AuthenticateAsync(senderEmail, password);

        await client.SendAsync(message);

        await client.DisconnectAsync(true);
    }
}