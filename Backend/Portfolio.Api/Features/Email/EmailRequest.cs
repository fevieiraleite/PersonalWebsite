namespace Portfolio.Api.Features.Email;

/// <summary>
/// Represents the data received from the portfolio contact form.
/// </summary>
public record EmailRequest(string Name, string Email, string Subject, string Message);
