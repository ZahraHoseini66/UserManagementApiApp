using System.Net.Mail;
using Microsoft.Extensions.Options;
using MimeKit;
using UserManagementApi.Models.DTOs;
using UserManagementApi.Models.Entities;
using UserManagementApi.Services.Interfaces;
using MailKit.Security;
using MailKitSmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace UserManagementApi.Services;

public class EmailService : IEmailService
{
    private readonly EmailSettings _setting;
    private readonly ILogger<EmailService> _logger;
    public EmailService()
    { }

	public EmailService(IOptions<EmailSettings> setting , ILogger<EmailService> logger)
    {
        _setting = setting.Value;
        _logger = logger;

        
    }
    public async Task SendResetPasswordEmail(string email, ResetPasswordToken resetToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentNullException.ThrowIfNull(resetToken);

        var resetLink = $"https://UserManagementApi.com/reset-password?token={resetToken.Token}";

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_setting.SenderName, _setting.SenderEmail));
        message.To.Add(MailboxAddress.Parse(email));
        message.Subject = "Reset Your Password";
        message.Body = new TextPart("html")
        {
            Text = $"""
            <h2>Password Reset Request</h2>
            <p>Click the link below to reset your password: </p>
            <a href="{resetLink}">Reset Password</a>
            <p>This link will expire at {resetToken.ExpireAt:g}.<p>
            <p>If you did not request this, please ignore this email.</p>
            """
        };
        try {
            using var client = new MailKitSmtpClient();
            await client.ConnectAsync(_setting.SmtpServer, _setting.Port, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(_setting.Username, _setting.Password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
            _logger.LogInformation("Reset Password email sent to {Email}", email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send reset password email.");
            throw;
        }

    }
}
