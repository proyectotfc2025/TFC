using TFC.Application.Abstractions.Email;
using TFC.Domain.Users;

namespace TFC.Infrastructure;

internal sealed class EmailService : IEmailService
{
    public Task SendAsync(Email recipient, string subject, string body)
    {
        return Task.CompletedTask;
    }
}