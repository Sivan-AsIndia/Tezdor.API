using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using Tezdor.API.Models;

namespace Tezdor.API.Services;

public interface IEmailService
{
    Task SendWelcomeEmailAsync(string recipientEmail, string recipientName);
}

public sealed class EmailService(IOptions<EmailSettings> emailSettings, ILogger<EmailService> logger) : IEmailService
{
    private readonly EmailSettings _settings = emailSettings.Value;

    public async Task SendWelcomeEmailAsync(string recipientEmail, string recipientName)
    {
        try
        {
            using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
            {
                Credentials = new NetworkCredential(_settings.SmtpUsername, _settings.SmtpPassword),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_settings.SenderEmail, _settings.SenderName),
                Subject = "Welcome to Tezdor - Registration Successful!",
                IsBodyHtml = true,
                Body = BuildWelcomeEmailHtml(recipientName)
            };

            mailMessage.To.Add(new MailAddress(recipientEmail, recipientName));

            await client.SendMailAsync(mailMessage);
            logger.LogInformation("Welcome email sent successfully to {Email}", recipientEmail);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send welcome email to {Email}", recipientEmail);
        }
    }

    private static string BuildWelcomeEmailHtml(string name) =>
        $"""
        <!DOCTYPE html>
        <html>
        <head>
            <meta charset="UTF-8" />
            <meta name="viewport" content="width=device-width, initial-scale=1.0" />
        </head>
        <body style="margin:0;padding:0;background-color:#f4f4f4;font-family:'Segoe UI',Tahoma,Geneva,Verdana,sans-serif;">
            <table width="100%" cellpadding="0" cellspacing="0" style="max-width:600px;margin:30px auto;background-color:#ffffff;border-radius:12px;overflow:hidden;box-shadow:0 4px 20px rgba(0,0,0,0.08);">
                <tr>
                    <td style="background:linear-gradient(135deg,#f97316,#fb923c);padding:40px 30px;text-align:center;">
                        <h1 style="color:#ffffff;font-size:28px;margin:0;">
                            &#127881; Welcome to <span style="color:#1e3a5f;font-weight:700;">Tezdor</span>!
                        </h1>
                    </td>
                </tr>
                <tr>
                    <td style="padding:40px 30px;">
                        <p style="font-size:18px;font-weight:700;color:#1e293b;margin:0 0 16px;">
                            Hello {name},
                        </p>
                        <p style="font-size:15px;color:#475569;line-height:1.7;margin:0 0 12px;">
                            Congratulations! Your account has been successfully created.
                        </p>
                        <p style="font-size:15px;color:#475569;line-height:1.7;margin:0 0 12px;">
                            You can now log in to your account and start managing your dashboard with ease.
                        </p>
                        <p style="font-size:15px;color:#475569;line-height:1.7;margin:0 0 28px;">
                            Thank you for choosing us!
                        </p>
                        <table cellpadding="0" cellspacing="0">
                            <tr>
                                <td style="background-color:#f97316;border-radius:8px;padding:14px 32px;">
                                    <a href="http://localhost:7575/login" style="color:#ffffff;text-decoration:none;font-size:15px;font-weight:600;">
                                        Login to Your Account
                                    </a>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td style="padding:20px 30px;text-align:center;border-top:1px solid #e2e8f0;">
                        <p style="font-size:13px;color:#94a3b8;margin:0 0 6px;">
                            &copy; 2025 <a href="#" style="color:#f97316;text-decoration:none;font-weight:600;">Tezdor</a>. All rights reserved.
                        </p>
                        <p style="font-size:12px;color:#cbd5e1;margin:0;">
                            This is an automated message, please do not reply.
                        </p>
                    </td>
                </tr>
            </table>
        </body>
        </html>
        """;
}
