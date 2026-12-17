using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace PALearn.Services;

public interface IEmailService
{
    Task SendAsync(string to, string subject, string html);
}

public class SmtpEmailService(IConfiguration config) : IEmailService
{
    public async Task SendAsync(string to, string subject, string html)
    {
        var smtp = config.GetSection("Smtp");

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("PALearn", smtp["User"]!));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;
        message.Body = new TextPart("html") { Text = html };

        using var client = new SmtpClient();
        await client.ConnectAsync(smtp["Host"], smtp.GetValue<int>("Port"), SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(smtp["User"], smtp["Password"]);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}