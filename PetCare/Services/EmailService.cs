using System.IO;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text.Json;
using MailKit.Security;
using MimeKit;

namespace PetCare.Services;

public sealed class EmailService
{
    private const string SmtpHost = "smtp.gmail.com";
    private const int SmtpPort = 587;
    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "PetCare",
        "email.json");

    public async Task SendAsync(
        string recipient,
        string subject,
        string body,
        CancellationToken cancellationToken = default)
    {
        EmailSettings settings = await LoadSettingsAsync(cancellationToken);

        using var client = new MailKit.Net.Smtp.SmtpClient { Timeout = 15000 };
        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("PetCare", settings.Address));
            message.To.Add(MailboxAddress.Parse(recipient));
            message.Subject = subject;
            message.Body = new TextPart("plain") { Text = body };

            await client.ConnectAsync(
                SmtpHost, SmtpPort, SecureSocketOptions.StartTls, cancellationToken);
            await client.AuthenticateAsync(
                settings.Address, settings.AppPassword, cancellationToken);
            await MailKit.IMailTransportExtensions.SendAsync(
                client, message, cancellationToken, null);
            await client.DisconnectAsync(true, cancellationToken);
        }
        catch (Exception exception) when (
            exception is MailKit.CommandException
            or MailKit.ProtocolException
            or MailKit.ServiceNotConnectedException
            or MailKit.ServiceNotAuthenticatedException
            or SocketException
            or IOException
            or System.Security.Authentication.AuthenticationException
            or TimeoutException
            or OperationCanceledException
            or ParseException)
        {
            throw new EmailDeliveryException(
                "L’e-mail n’a pas pu être envoyé. Vérifiez votre connexion Internet et la configuration Gmail, puis réessayez.",
                exception);
        }
    }

    private static async Task<EmailSettings> LoadSettingsAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(SettingsPath))
            throw new EmailConfigurationException(
                $"La configuration e-mail est absente. Créez le fichier « {SettingsPath} » avec les champs Address et AppPassword.");

        string json;
        try
        {
            json = await File.ReadAllTextAsync(SettingsPath, cancellationToken);
        }
        catch (IOException exception)
        {
            throw new EmailConfigurationException(
                "Le fichier de configuration e-mail ne peut pas être lu.", exception);
        }
        catch (UnauthorizedAccessException exception)
        {
            throw new EmailConfigurationException(
                "L’accès au fichier de configuration e-mail est refusé.", exception);
        }

        EmailSettings? settings;
        try
        {
            settings = JsonSerializer.Deserialize<EmailSettings>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (JsonException exception)
        {
            throw new EmailConfigurationException(
                "Le fichier email.json est invalide. Vérifiez son format JSON.", exception);
        }

        if (settings is null
            || !MailAddress.TryCreate(settings.Address, out _)
            || string.IsNullOrWhiteSpace(settings.AppPassword))
        {
            throw new EmailConfigurationException(
                "Le fichier email.json doit contenir une adresse e-mail valide et un mot de passe d’application Gmail.");
        }

        return settings with { AppPassword = settings.AppPassword.Replace(" ", "").Trim() };
    }

    private sealed record EmailSettings(string Address, string AppPassword);
}

public sealed class EmailConfigurationException(string message, Exception? innerException = null)
    : Exception(message, innerException);

public sealed class EmailDeliveryException(string message, Exception innerException)
    : Exception(message, innerException);
