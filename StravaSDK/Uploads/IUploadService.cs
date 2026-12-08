using StravaSDK.Uploads.Models;

namespace StravaSDK.Uploads;

/// <summary>
/// Service for managing file uploads to Strava.
/// </summary>
public interface IUploadService : IStravaService<UploadService>
{
    /// <summary>
    /// Uploads a data file and creates an activity from it. Requires the <c>activity:write</c> scope.
    /// </summary>
    /// <param name="createUploadRequest">The upload request containing the file and metadata.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A representation of the accepted upload, or <c>null</c> when Strava returns no content.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="createUploadRequest"/> or its <see cref="CreateUploadRequest.File"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <see cref="CreateUploadRequest.FileName"/> is null, empty, or whitespace.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <see cref="CreateUploadRequest.DataType"/> holds a value that is not defined by <see cref="DataType"/>.</exception>
    Task<Upload?> CreateUploadAsync(CreateUploadRequest createUploadRequest, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns an upload for a given identifier. Requires the <c>activity:write</c> scope.
    /// </summary>
    /// <param name="uploadId">The identifier of the upload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The upload, including its processing status and the identifier of the activity it created once processing succeeds, or <c>null</c> when Strava returns no content.</returns>
    /// <remarks>Use this endpoint to check whether an upload has finished processing: the upload carries the status and either an activity identifier or an error message.</remarks>
    Task<Upload?> GetUploadAsync(long uploadId, CancellationToken cancellationToken = default);
}
