using GymManagement.Data;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Text.Encodings.Web;

namespace GymManagement.Services;

public class MailSettings
{
    public string Host { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;
    public string Sender { get; set; } = "";
    public string Password { get; set; } = "";
    public string BaseUrl { get; set; } = "http://localhost:5186";
    public bool UseSmtp { get; set; }
}

public interface IEmailService
{
    Task SendResetAsync(string email, string path);
}

public class EmailService : IEmailService
{
    private readonly MailSettings _settings;
    private readonly IWebHostEnvironment _environment;

    public EmailService(IOptions<MailSettings> settings, IWebHostEnvironment environment)
    {
        _settings = settings.Value;
        _environment = environment;
    }

    public async Task SendResetAsync(string email, string path)
    {
        // Build reset links from a configured address, never a request Host header.
        var link = new Uri(new Uri(_settings.BaseUrl), path);
        var html = $"<h2>Gym Management</h2><a href=\"{HtmlEncoder.Default.Encode(link.AbsoluteUri)}\">Reset password</a>"
            + "<p>This link works once and expires in two hours. Ignore it if you did not request it.</p>";

        if (_environment.IsDevelopment() && !_settings.UseSmtp)
        {
            Directory.CreateDirectory(IdentitySeeder.DemoFolder);
            await File.WriteAllTextAsync(Path.Combine(IdentitySeeder.DemoFolder, "Reset.html"), html);
            return;
        }

        if (!_settings.UseSmtp || link.Scheme != Uri.UriSchemeHttps ||
            string.IsNullOrWhiteSpace(_settings.Password) || email.EndsWith("@gym.com", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Use a real staff email, HTTPS and SMTP settings for live delivery.");

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("Gym Management", _settings.Sender));
        message.To.Add(MailboxAddress.Parse(email));
        message.Subject = "Reset your Gym Management password";
        message.Body = new TextPart("html") { Text = html };

        using var client = new SmtpClient();
        await client.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(_settings.Sender, _settings.Password);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}
