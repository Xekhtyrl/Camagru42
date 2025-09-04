using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Net;
using System.Net.Mail;

namespace Camagru42.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly ILogger _logger;

        public EmailSender(IOptions<AuthMessageSenderOptions> optionsAccessor,
                           ILogger<EmailSender> logger)
        {
            Options = optionsAccessor.Value;
            _logger = logger;
            Console.WriteLine($"\n\nAPI Key: {Options.MailjetApiKey}, Secret Key: {Options.MailjetSecretKey}");
        }

        public AuthMessageSenderOptions Options { get; } //Set with Secret Manager.

        public async Task SendEmailAsync(string toEmail, string subject, string message)
        {
            Console.WriteLine($"\n\nAPI Key: {Options.MailjetApiKey}, Secret Key: {Options.MailjetSecretKey}");
            if (string.IsNullOrEmpty(Options.MailjetApiKey) || string.IsNullOrEmpty(Options.MailjetSecretKey))
            {
                throw new Exception("Mailjet API credentials are missing.");
            }
            await Execute(Options.MailjetApiKey, Options.MailjetSecretKey, subject, message, toEmail);
        }

        public async Task Execute(string apiKey, string sApiKey, string subject, string message, string toEmail)
        {
            var client = new SmtpClient("smtp.mailjet.com", 587)
            {
                Credentials = new NetworkCredential(apiKey, sApiKey),
                EnableSsl = true
            };
            var msg = new MailMessage("lvfa1993@hotmail.com", toEmail)
            {
                Subject = subject,
                Body = message,
                IsBodyHtml = true
            };
            try
            {
                await client.SendMailAsync(msg);
                _logger?.LogInformation($"Email envoyé avec succès à {toEmail}");
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Erreur lors de l'envoi à {toEmail} : {ex.Message}");
                _logger.LogError(ex, $"Erreur lors de l'envoi à {toEmail}");
            }
        }
    }
}
