using StravaSDK.Clients;
using StravaSDK.Clients.Exceptions;
using StravaSDK.Common;
using StravaSDK.Uploads.Models;

namespace StravaSDK.Uploads;

/// <summary>
/// Service for managing file uploads to Strava.
/// </summary>
public sealed class UploadService : IUploadService
{
    private static readonly TimeSpan DefaultPollInterval = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(60);

    private readonly IStravaHttpClient _httpClient;
    private readonly TimeProvider _timeProvider;

    /// <summary>
    /// Initializes a new instance of the <see cref="UploadService"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client for making requests to the Strava API.</param>
    public UploadService(IStravaHttpClient httpClient)
        : this(httpClient, TimeProvider.System)
    {
    }

    internal UploadService(IStravaHttpClient httpClient, TimeProvider timeProvider)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    /// <inheritdoc />
    public async Task<Upload> CreateAsync(CreateUploadRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.File);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.FileName);

        using var content = new MultipartFormDataContent();

        var fileContent = new StreamContent(request.File);
        content.Add(fileContent, "file", request.FileName);

        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            content.Add(new StringContent(request.Name), "name");
        }

        if (!string.IsNullOrWhiteSpace(request.Description))
        {
            content.Add(new StringContent(request.Description), "description");
        }

        if (request.Trainer.HasValue)
        {
            content.Add(new StringContent(request.Trainer.Value ? "1" : "0"), "trainer");
        }

        if (request.Commute.HasValue)
        {
            content.Add(new StringContent(request.Commute.Value ? "1" : "0"), "commute");
        }

        if (!string.IsNullOrWhiteSpace(request.Visibility))
        {
            content.Add(new StringContent(request.Visibility), "visibility");
        }

        if (request.Tags is not null)
        {
            foreach (var tag in request.Tags.EnumerateSet())
            {
                content.Add(new StringContent(tag.Value ? "true" : "false"), $"tags[{tag.Key}]");
            }
        }

        if (request.DataType.HasValue)
        {
            var dataType = request.DataType.Value switch
            {
                DataType.Fit => "fit",
                DataType.FitGz => "fit.gz",
                DataType.Tcx => "tcx",
                DataType.TcxGz => "tcx.gz",
                DataType.Gpx => "gpx",
                DataType.GpxGz => "gpx.gz",
                DataType.Json => "json",
                _ => throw new ArgumentOutOfRangeException(nameof(request.DataType))
            };
            content.Add(new StringContent(dataType), "data_type");
        }

        if (!string.IsNullOrWhiteSpace(request.SportType))
        {
            content.Add(new StringContent(request.SportType), "sport_type");
        }
        else if (!string.IsNullOrWhiteSpace(request.ActivityType))
        {
            content.Add(new StringContent(request.ActivityType), "activity_type");
        }

        if (!string.IsNullOrWhiteSpace(request.ExternalId))
        {
            content.Add(new StringContent(request.ExternalId), "external_id");
        }

        var upload = await _httpClient.PostAsync<Upload>("uploads", content, cancellationToken).ConfigureAwait(false);
        return StravaResponseGuard.Require(upload, nameof(CreateAsync));
    }

    /// <inheritdoc />
    public async Task<Upload> GetAsync(long uploadId, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(uploadId, nameof(uploadId));
        var upload = await _httpClient.GetAsync<Upload>($"uploads/{uploadId}", cancellationToken).ConfigureAwait(false);
        return StravaResponseGuard.Require(upload, nameof(GetAsync));
    }

    /// <inheritdoc />
    public Task<Upload> WaitForCompletionAsync(
        long uploadId,
        TimeSpan? pollInterval = null,
        TimeSpan? timeout = null,
        CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(uploadId, nameof(uploadId));
        var (effectiveInterval, effectiveTimeout) = ValidatePollingWindow(pollInterval, timeout);
        return PollUntilCompleteAsync(uploadId, initialUpload: null, effectiveInterval, effectiveTimeout, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Upload> CreateAndWaitAsync(
        CreateUploadRequest request,
        TimeSpan? pollInterval = null,
        TimeSpan? timeout = null,
        CancellationToken cancellationToken = default)
    {
        var (effectiveInterval, effectiveTimeout) = ValidatePollingWindow(pollInterval, timeout);
        var upload = await CreateAsync(request, cancellationToken).ConfigureAwait(false);
        return await PollUntilCompleteAsync(upload.Id, upload, effectiveInterval, effectiveTimeout, cancellationToken)
            .ConfigureAwait(false);
    }

    private async Task<Upload> PollUntilCompleteAsync(
        long uploadId,
        Upload? initialUpload,
        TimeSpan pollInterval,
        TimeSpan timeout,
        CancellationToken cancellationToken)
    {
        var deadline = _timeProvider.GetUtcNow() + timeout;
        var current = initialUpload;

        while (true)
        {
            current ??= await GetAsync(uploadId, cancellationToken).ConfigureAwait(false);

            if (!string.IsNullOrWhiteSpace(current.Error))
            {
                throw new StravaException($"Strava failed to process upload {uploadId}: {current.Error}");
            }

            if (current.ActivityId.HasValue)
            {
                return current;
            }

            var remaining = deadline - _timeProvider.GetUtcNow();
            if (remaining <= TimeSpan.Zero)
            {
                throw new TimeoutException($"Upload {uploadId} did not finish processing within {timeout}.");
            }

            var delay = pollInterval < remaining ? pollInterval : remaining;
            await Task.Delay(delay, _timeProvider, cancellationToken).ConfigureAwait(false);
            current = null;
        }
    }

    private static (TimeSpan PollInterval, TimeSpan Timeout) ValidatePollingWindow(TimeSpan? pollInterval, TimeSpan? timeout)
    {
        var effectiveInterval = pollInterval ?? DefaultPollInterval;
        var effectiveTimeout = timeout ?? DefaultTimeout;

        if (effectiveInterval <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(pollInterval), pollInterval, "Poll interval must be positive.");
        }

        if (effectiveTimeout <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(timeout), timeout, "Timeout must be positive.");
        }

        return (effectiveInterval, effectiveTimeout);
    }
}
