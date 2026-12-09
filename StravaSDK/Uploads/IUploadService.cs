using StravaSDK.Clients.Exceptions;
using StravaSDK.Uploads.Models;

namespace StravaSDK.Uploads;

/// <summary>
/// Service for managing file uploads to Strava.
/// </summary>
public interface IUploadService
{
    /// <summary>
    /// Uploads a data file and creates an activity from it. Requires the <c>activity:write</c> scope.
    /// </summary>
    /// <param name="request">The upload request containing the file and metadata.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A representation of the accepted upload.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="request"/> or its <see cref="CreateUploadRequest.File"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when <see cref="CreateUploadRequest.FileName"/> is <see langword="null"/>, empty, or whitespace.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <see cref="CreateUploadRequest.DataType"/> holds a value that is not defined by <see cref="DataType"/>.</exception>
    Task<Upload> CreateAsync(CreateUploadRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns an upload for a given identifier. Requires the <c>activity:write</c> scope.
    /// </summary>
    /// <param name="uploadId">The identifier of the upload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The upload, including its processing status and the identifier of the activity it created once processing succeeds.</returns>
    /// <remarks>Use this endpoint to check whether an upload has finished processing: the upload carries the status and either an activity identifier or an error message.</remarks>
    Task<Upload> GetAsync(long uploadId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Polls an upload until Strava finishes processing it and assigns an activity ID.
    /// </summary>
    /// <param name="uploadId">The identifier of the upload.</param>
    /// <param name="pollInterval">The delay between status checks. Defaults to 2 seconds.</param>
    /// <param name="timeout">The maximum duration to wait before timing out. Defaults to 60 seconds.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The completed upload with <see cref="Upload.ActivityId"/> populated.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="uploadId"/>, <paramref name="pollInterval"/>, or <paramref name="timeout"/> is not positive.</exception>
    /// <exception cref="StravaException">Thrown when Strava reports an upload processing error.</exception>
    /// <exception cref="TimeoutException">Thrown when processing does not finish within <paramref name="timeout"/>.</exception>
    Task<Upload> WaitForCompletionAsync(
        long uploadId,
        TimeSpan? pollInterval = null,
        TimeSpan? timeout = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Uploads an activity file and polls until Strava finishes processing it.
    /// </summary>
    /// <param name="request">The upload request containing the file and metadata.</param>
    /// <param name="pollInterval">The delay between status checks. Defaults to 2 seconds.</param>
    /// <param name="timeout">The maximum duration to wait after upload creation before timing out. Defaults to 60 seconds.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The completed upload with <see cref="Upload.ActivityId"/> populated.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="request"/> or its <see cref="CreateUploadRequest.File"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when <see cref="CreateUploadRequest.FileName"/> is <see langword="null"/>, empty, or whitespace.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <see cref="CreateUploadRequest.DataType"/> is invalid or <paramref name="pollInterval"/>/<paramref name="timeout"/> is not positive.</exception>
    /// <exception cref="StravaException">Thrown when Strava reports an upload processing error.</exception>
    /// <exception cref="TimeoutException">Thrown when processing does not finish within <paramref name="timeout"/>.</exception>
    Task<Upload> CreateAndWaitAsync(
        CreateUploadRequest request,
        TimeSpan? pollInterval = null,
        TimeSpan? timeout = null,
        CancellationToken cancellationToken = default);
}
