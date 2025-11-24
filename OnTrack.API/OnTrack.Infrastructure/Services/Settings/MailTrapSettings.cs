using System;

namespace OnTrack.Infrastructure.Services.Settings;

public class MailTrapSettings
{
    public required string ApiUrl { get; init; }
    public required string ApiToken { get; init; }
    public required string HomePageUrl { get; init; }
    public required string ActivationBaseUrl { get; init; }
    public required string PasswordResetBaseUrl { get; init; }
    public required string ActivationTemplateUuid { get; init; }
    public required string PasswordResetTemplateUuid { get; init; }
    public required string SenderEmail { get; init; }
    public required string SenderName { get; init; }
}