namespace WebProfile.Models;

public record ContactRequest(string Name, string Email, string Subject, string Message, string? Website = null);
