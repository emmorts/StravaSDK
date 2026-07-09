using System.Net;
using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using StravaSDK.Clients;
using StravaSDK.Clients.Exceptions;

namespace StravaSDK.Tests.Clients;

[TestFixture]
public class StravaHttpResponseHandlerTests
{
    [Test]
    public async Task ThrowIfFaultAsync_WhenInvalidRefreshToken_ThrowsWithReauthorizationMessage()
    {
        const string faultJson = """
            {
              "message": "Bad Request",
              "errors": [
                {
                  "resource": "RefreshToken",
                  "field": "refresh_token",
                  "code": "invalid"
                }
              ]
            }
            """;

        var response = new HttpResponseMessage(HttpStatusCode.BadRequest)
        {
            Content = new StringContent(faultJson, Encoding.UTF8, "application/json")
        };

        var ex = Assert.ThrowsAsync<StravaBadRequestException>(async () =>
            await StravaHttpResponseHandler.ThrowIfFaultAsync(response, NullLogger.Instance, CancellationToken.None));

        Assert.That(ex!.Message, Does.Contain("re-authorize"));
        Assert.That(ex.Fault?.Errors, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task ThrowIfFaultAsync_WhenInvalidGrantOAuthError_ThrowsWithReauthorizationMessage()
    {
        const string faultJson = """{"message":"Bad Request","error":"invalid_grant"}""";

        var response = new HttpResponseMessage(HttpStatusCode.BadRequest)
        {
            Content = new StringContent(faultJson, Encoding.UTF8, "application/json")
        };

        var ex = Assert.ThrowsAsync<StravaBadRequestException>(async () =>
            await StravaHttpResponseHandler.ThrowIfFaultAsync(response, NullLogger.Instance, CancellationToken.None));

        Assert.That(ex!.Message, Does.Contain("re-authorize"));
    }

    [Test]
    public async Task ThrowIfFaultAsync_WhenInvalidClientCredentials_ThrowsWithCredentialMessage()
    {
        const string faultJson = """
            {
              "message": "Bad Request",
              "errors": [
                {
                  "resource": "Application",
                  "field": "client_secret",
                  "code": "invalid"
                }
              ]
            }
            """;

        var response = new HttpResponseMessage(HttpStatusCode.BadRequest)
        {
            Content = new StringContent(faultJson, Encoding.UTF8, "application/json")
        };

        var ex = Assert.ThrowsAsync<StravaBadRequestException>(async () =>
            await StravaHttpResponseHandler.ThrowIfFaultAsync(response, NullLogger.Instance, CancellationToken.None));

        Assert.That(ex!.Message, Does.Contain("client ID and client secret"));
    }
}
