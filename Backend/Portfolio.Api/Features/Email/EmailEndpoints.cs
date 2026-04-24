namespace Portfolio.Api.Features.Email;

public static class EmailEndpoints
{
    public static void MapEmailEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/email").WithTags("Email"); // Keeps your Swagger/Scalar UI organized

        group.MapPost("/send", SendEmail).WithName("Send Email");
    }

    // Keep the handler logic here or in a separate "Service" layer
    private static IResult SendEmail(EmailRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            return TypedResults.BadRequest("Invalid email.");

        // logic for MassTransit goes here later
        return TypedResults.Accepted("/api/email/status/123", new { Id = 123 });
    }
}
