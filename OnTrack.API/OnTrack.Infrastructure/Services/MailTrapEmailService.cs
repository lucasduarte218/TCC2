using Microsoft.Extensions.Options;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Interfaces.Messaging;
using OnTrack.Application.Interfaces.Services;
using OnTrack.Application.Repository;
using OnTrack.Domain.Entities;
using OnTrack.Infrastructure.Services.Settings;
using System.Collections.Specialized;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Web;

namespace OnTrack.Infrastructure.Services;

public class MailTrapEmailService(IDataContext dataContext,
                                  IExternalRequestService externalRequestService,
                                  IRandomTokenGenerator randomTokenGenerator,
                                  IOptions<MailTrapSettings> mailTrapSettings) : IUserEmailService
{
    private readonly MailTrapSettings _mailTrapSettings = mailTrapSettings.Value;

    public async Task SendActivationEmailAsync(User user, string recipient, CancellationToken cancellationToken = default)
    {
        // 1. Generate random token and save to database with expiration date
        string token = randomTokenGenerator.GenerateToken();

        UserToken userToken = new()
        {
            User = user,
            Token = token,
            Type = Domain.Enums.TokenType.AccountActivation,
            ExpiresAt = DateTime.UtcNow.AddHours(24),
        };

        await dataContext.Get<UserToken>().AddAsync(userToken, cancellationToken);
        await dataContext.SaveChangesAsync(cancellationToken);

        // 2. Send email with token link
        await SendEmailAsync(token,
                             user.Username,
                             recipient,
                             user.Name,
                             userToken.ExpiresAt,
                             _mailTrapSettings.ApiUrl,
                             _mailTrapSettings.ApiToken,
                             _mailTrapSettings.HomePageUrl,
                             _mailTrapSettings.ActivationBaseUrl,
                             _mailTrapSettings.ActivationTemplateUuid,
                             cancellationToken);         
    }

    public async Task SendPasswordResetEmailAsync(User user, string recipient, CancellationToken cancellationToken = default)
    {
        // 1. Generate random token and save to database with expiration date
        string token = randomTokenGenerator.GenerateToken();

        UserToken userToken = new()
        {
            User = user,
            Token = token,
            Type = Domain.Enums.TokenType.PasswordReset,
            ExpiresAt = DateTime.UtcNow.AddHours(24),
        };

        await dataContext.Get<UserToken>().AddAsync(userToken, cancellationToken);
        await dataContext.SaveChangesAsync(cancellationToken);

        // 2. Send email with token link
        await SendEmailAsync(token,
                             user.Username,
                             recipient,
                             user.Name,
                             userToken.ExpiresAt,
                             _mailTrapSettings.ApiUrl,
                             _mailTrapSettings.ApiToken,
                             _mailTrapSettings.HomePageUrl,
                             _mailTrapSettings.PasswordResetBaseUrl,
                             _mailTrapSettings.PasswordResetTemplateUuid,
                             cancellationToken);
    }

    private async Task SendEmailAsync(string token,
                                      string username,
                                      string email,
                                      string name,
                                      DateTimeOffset expiresAt,
                                      string mailTrapApiUrl,
                                      string mailTrapToken,
                                      string homePageUrl,
                                      string baseUrl,
                                      string templateUuid,
                                      CancellationToken cancellationToken = default)
    {
        UriBuilder uriBuilder = new(baseUrl)
        {
#if !DEBUG
            Port = -1
#endif
        };

        NameValueCollection query = HttpUtility.ParseQueryString(uriBuilder.Query);
        query["token"] = token;
        query["username"] = username;
        uriBuilder.Query = query.ToString();
        string tokenUrl = uriBuilder.ToString();

        uriBuilder = new UriBuilder(homePageUrl);
        string homePage = uriBuilder.ToString();

        var payload = new
        {
            from = new
            {
                email = _mailTrapSettings.SenderEmail,
                name = _mailTrapSettings.SenderName,
            },
            to = new[]
            {
                new
                {
                    email = email,
                    name = name,
                }
            },
            template_uuid = templateUuid,
            template_variables = new
            {
                home_page_link = homePage,
                user_full_name = name,
                user_email = email,
                user_name = username,
                button_link = tokenUrl,
                link_expiration_date = $"{Math.Round((expiresAt - DateTime.UtcNow).TotalHours, 1)} hora(s)",
            }
        };

        string requestBody = JsonSerializer.Serialize(payload);

        HttpRequestMessage request = new(HttpMethod.Post, mailTrapApiUrl)
        {
            Content = new StringContent(requestBody, Encoding.UTF8, "application/json")
        };

        request.Headers.Add("Api-Token", mailTrapToken);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        _ = await externalRequestService.SendRequestAsync(request, cancellationToken);
    }
}