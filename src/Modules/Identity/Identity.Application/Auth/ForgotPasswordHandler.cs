using ERP.SharedKernel.Primitives;
using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Domain.Users;

namespace Identity.Application.Auth;

public sealed class ForgotPasswordHandler(
    IUserRepository users,
    IClock clock,
    IUnitOfWork uow
)
{
    // The response is always the same, so this returns nothing and never throws for an unknown email.
    public async Task HandleAsync(ForgotPasswordRequest input, CancellationToken ct)
    {
        Email email;
        try
        {
            email = Email.Create(input.Email);
        }
        catch (DomainException)
        {
            return;
        }

        var user = await users.GetByEmailAsync(email, ct);
        if (user is null)
            return;

        // Raises PasswordResetRequested only for Active users.
        // The email, with a fresh link, is sent after the commit by the email notifier.
        user.RequestPasswordReset(clock.UtcNow);

        await uow.SaveChangesAsync(ct);
    }
}