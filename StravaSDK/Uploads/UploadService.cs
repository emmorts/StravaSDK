using System.Text;
using StravaSDK.Clients;
using StravaSDK.Configuration;
using StravaSDK.Uploads.Models;

namespace StravaSDK.Uploads;

/// <summary>
/// Service for managing file uploads to Strava.
/// </summary>
public sealed class UploadService : StravaService<UploadService>, IUploadService
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UploadService"/> class.
    /// </summary>
    /// <param name="configuration">The Strava client configuration.</param>
    /// <param name="stravaHttpClient">The HTTP client for making requests to the Strava API.</param>
    public UploadService(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient) 
        : base(configuration, stravaHttpClient)
    {
    }

    /// <inheritdoc />
    public async Task<Upload?> CreateUploadAsync(CreateUploadRequest createUploadRequest, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(createUploadRequest);
        ArgumentNullException.ThrowIfNull(createUploadRequest.File);
        ArgumentException.ThrowIfNullOrWhiteSpace(createUploadRequest.FileName);

        using var content = new MultipartFormDataContent();
        
        // Add the file
        var fileContent = new StreamContent(createUploadRequest.File);
        content.Add(fileContent, "file", createUploadRequest.FileName);

        // Add optional parameters
        if (!string.IsNullOrWhiteSpace(createUploadRequest.Name))
        {
            content.Add(new StringContent(createUploadRequest.Name), "name");
        }

        if (!string.IsNullOrWhiteSpace(createUploadRequest.Description))
        {
            content.Add(new StringContent(createUploadRequest.Description), "description");
        }

        if (createUploadRequest.Trainer.HasValue)
        {
            content.Add(new StringContent(createUploadRequest.Trainer.Value ? "1" : "0"), "trainer");
        }

        if (createUploadRequest.Commute.HasValue)
        {
            content.Add(new StringContent(createUploadRequest.Commute.Value ? "1" : "0"), "commute");
        }

        if (!string.IsNullOrWhiteSpace(createUploadRequest.Visibility))
        {
            content.Add(new StringContent(createUploadRequest.Visibility), "visibility");
        }

        if (createUploadRequest.Tags is not null)
        {
            foreach (var tag in createUploadRequest.Tags.EnumerateSet())
            {
                content.Add(new StringContent(tag.Value ? "true" : "false"), $"tags[{tag.Key}]");
            }
        }

        if (createUploadRequest.DataType.HasValue)
        {
            var dataType = createUploadRequest.DataType.Value switch
            {
                DataType.Fit => "fit",
                DataType.FitGz => "fit.gz",
                DataType.Tcx => "tcx",
                DataType.TcxGz => "tcx.gz",
                DataType.Gpx => "gpx",
                DataType.GpxGz => "gpx.gz",
                DataType.Json => "json",
                _ => throw new ArgumentOutOfRangeException(nameof(createUploadRequest.DataType))
            };
            content.Add(new StringContent(dataType), "data_type");
        }

        if (!string.IsNullOrWhiteSpace(createUploadRequest.SportType))
        {
            content.Add(new StringContent(createUploadRequest.SportType), "sport_type");
        }
        else if (!string.IsNullOrWhiteSpace(createUploadRequest.ActivityType))
        {
            content.Add(new StringContent(createUploadRequest.ActivityType), "activity_type");
        }

        if (!string.IsNullOrWhiteSpace(createUploadRequest.ExternalId))
        {
            content.Add(new StringContent(createUploadRequest.ExternalId), "external_id");
        }

        return await HttpClient.PostAsync<Upload>("uploads", content, cancellationToken);
    }

    /// <inheritdoc />
    public Task<Upload?> GetUploadAsync(long uploadId, CancellationToken cancellationToken = default)
    {
        return HttpClient.GetAsync<Upload>($"uploads/{uploadId}", cancellationToken);
    }
}
