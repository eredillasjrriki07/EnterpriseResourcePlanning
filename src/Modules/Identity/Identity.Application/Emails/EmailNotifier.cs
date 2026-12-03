using ERP.Messaging;
using Identity.Application.Abstractions;
using Identity.Application.Options;
using Identity.Domain.Users;
using Microsoft.Extensions.Options;

namespace Identity.Application.Emails;

public sealed class EmailNotifier(
    IUserRepository users,
    IOneTimeTokenService links,
    IEmailSender emails,
    IUnitOfWork uow,
    IOptions<OneTimeLinkOptions> linkOptions
) : IIntegrationEventHandler<SendEmailRequested>
{
    public async Task HandleAsync(SendEmailRequested message, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(message.UserId, ct);
        if (user is null)
            return;

        switch (message.Kind)
        {
            // The state is checked again, because it may have changed since the message was queued
            case EmailKind.Invitation when user.Status == UserStatus.Invited:
                await SendInvitationAsync(user, ct);
                break;

            case EmailKind.PasswordReset when user.Status == UserStatus.Active:
                await SendPasswordResetAsync(user, ct);
                break;

            case EmailKind.PasswordChanged:
                await emails.SendPasswordChangedAsync(user.Email.Value, user.DisplayName, ct);
                break;

            case EmailKind.AccountLocked:
                await emails.SendAccountLockedAsync(user.Email.Value, user.DisplayName, ct);
                break;
        }
    }

    private async Task SendInvitationAsync(User user, CancellationToken ct)
    {
        // A new link invalidates the previous one
        var token = await links.CreateAsync(user.Id, LinkPurpose.Invitation, linkOptions.Value.InvitationLifetime, ct);

        await uow.SaveChangesAsync(ct);   // the link is stored before the email can reach the user

        await emails.SendInvitationAsync(user.Email.Value, user.DisplayName, token, ct);
    }

    private async Task SendPasswordResetAsync(User user, CancellationToken ct)
    {
        var token = await links.CreateAsync(
            user.Id, LinkPurpose.PasswordReset, linkOptions.Value.PasswordResetLifetime, ct);

        await uow.SaveChangesAsync(ct);

        await emails.SendPasswordResetAsync(user.Email.Value, user.DisplayName, token, ct);
    }
}