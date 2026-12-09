using System.Runtime.CompilerServices;

namespace StravaSDK.Common;

/// <summary>
/// Internal argument-validation helpers backed by .NET runtime throw helpers.
/// </summary>
internal static class ValidationHelper
{
    public static void ValidateGreaterThanZero(
        long value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null) =>
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value, paramName);

    public static void ValidateGreaterThanZero(
        int value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null) =>
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value, paramName);

    public static void ValidatePaginationParameters(int page, int perPage, int maxPerPage = 200)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(page, 1, nameof(page));
        ArgumentOutOfRangeException.ThrowIfLessThan(perPage, 1, nameof(perPage));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(perPage, maxPerPage, nameof(perPage));
    }

    public static void ValidateNotNullOrWhiteSpace(
        string? value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null) =>
        ArgumentException.ThrowIfNullOrWhiteSpace(value, paramName);

    public static void ValidateRange(
        int value,
        int min,
        int max,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(value, min, paramName);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(value, max, paramName);
    }
}
