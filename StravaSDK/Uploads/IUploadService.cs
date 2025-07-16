using StravaSDK.Uploads.Models;

namespace StravaSDK.Uploads;

/// <summary>
/// Service for managing file uploads to Strava.
/// </summary>
public interface IUploadService : IStravaService<UploadService>
{
    /// <summary>
    /// Uploads a new data file to create an activity from. Requires activity:write scope.
    /// </summary>
    /// <param name="createUploadRequest">The upload request containing the file and metadata.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A representation of the created upload.</returns>
    Task<Upload?> CreateUploadAsync(CreateUploadRequest createUploadRequest, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns an upload for a given identifier. Requires activity:write scope.
    /// </summary>
    /// <param name="uploadId">The identifier of the upload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Representation of the upload.</returns>
    Task<Upload?> GetUploadAsync(long uploadId, CancellationToken cancellationToken = default);
}