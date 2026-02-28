using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using WebProfile.Models;

namespace WebProfile.Endpoints;

public static class ContactEndpoint
{
    private static readonly ConcurrentDictionary<string, (int Count, DateTime Window)> RateLimitStore = new();

    public static WebApplication MapContactEndpoint(this WebApplication app)
    {
        app.MapPost("/api/contact", HandleAsync).DisableAntiforgery();
        return app;
    }

    private static async Task<IResult> HandleAsync(
        ContactRequest request,
        IConfiguration config,
        HttpContext context,
        ILogger<Program> logger)
    {
        var form = config.GetSection("ContactForm");
        var messages = config.GetSection("ContactForm:Messages");

        if (!string.IsNullOrEmpty(request.Website))
        {
            return Results.Ok(new { message = messages["Success"] });
        }

        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var now = DateTime.UtcNow;
        var windowMinutes = form.GetValue("RateLimitWindowMinutes", 15);
        var maxRequests = form.GetValue("RateLimitMaxRequests", 5);
        var entry = RateLimitStore.GetOrAdd(ip, _ => (0, now));
        if (now - entry.Window > TimeSpan.FromMinutes(windowMinutes))
            entry = (0, now);
        entry.Count++;
        RateLimitStore[ip] = entry;

        if (entry.Count > maxRequests)
        {
            return Results.Json(new { error = messages["RateLimited"] }, statusCode: 429);
        }

        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Email)
            || string.IsNullOrWhiteSpace(request.Subject) || string.IsNullOrWhiteSpace(request.Message))
        {
            return Results.BadRequest(new { error = messages["FieldsRequired"] });
        }

        if (request.Name.Length > form.GetValue("MaxNameLength", 100)
            || request.Email.Length > form.GetValue("MaxEmailLength", 254)
            || request.Subject.Length > form.GetValue("MaxSubjectLength", 200)
            || request.Message.Length > form.GetValue("MaxMessageLength", 5000))
        {
            return Results.BadRequest(new { error = messages["FieldsTooLong"] });
        }

        if (!new EmailAddressAttribute().IsValid(request.Email))
        {
            return Results.BadRequest(new { error = messages["InvalidEmail"] });
        }

        try
        {
            var smtp = config.GetSection("Smtp");
            var smtpUsername = smtp["Username"] ?? throw new InvalidOperationException("SMTP Username is not configured.");
            var smtpTo = smtp["To"] ?? throw new InvalidOperationException("SMTP To address is not configured.");
            var recipientName = smtp["RecipientName"] ?? "Portfolio Contact";
            var subjectPrefix = smtp["SubjectPrefix"] ?? "[Portfolio]";

            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(request.Name, smtpUsername));
            email.To.Add(new MailboxAddress(recipientName, smtpTo));
            email.ReplyTo.Add(new MailboxAddress(request.Name, request.Email));
            email.Subject = $"{subjectPrefix} {request.Subject}";
            email.Body = new TextPart("plain")
            {
                Text = $"From: {request.Name}\nEmail: {request.Email}\n\n{request.Message}"
            };

            using var client = new SmtpClient();
            await client.ConnectAsync(smtp["Host"], int.Parse(smtp["Port"]!), SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(smtp["Username"], smtp["Password"]);
            await client.SendAsync(email);
            await client.DisconnectAsync(true);

            return Results.Ok(new { message = messages["Success"] });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send contact email from {Email}", request.Email);
            return Results.Json(new { error = messages["SendFailed"] }, statusCode: 500);
        }
    }
}
