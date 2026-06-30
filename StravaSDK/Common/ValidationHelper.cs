using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace StravaSDK.Common;

/// <summary>
/// Helper class for common validation operations.
/// </summary>
public static class ValidationHelper
{
    /// <summary>
    /// Validates that a value is greater than zero.
    /// </summary>
    /// <param name="value">The value to validate.</param>
    /// <param name="paramName">The parameter name for error messages.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is not greater than zero.</exception>
    public static void ValidateGreaterThanZero(long value, string paramName)
    {
        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(paramName, value, $"{paramName} must be greater than zero.");
        }
    }

    /// <summary>
    /// Validates that a value is greater than zero.
    /// </summary>
    /// <param name="value">The value to validate.</param>
    /// <param name="paramName">The parameter name for error messages.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is not greater than zero.</exception>
    public static void ValidateGreaterThanZero(int value, string paramName)
    {
        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(paramName, value, $"{paramName} must be greater than zero.");
        }
    }

    /// <summary>
    /// Validates that a pagination parameter is within valid range.
    /// </summary>
    /// <param name="page">The page number.</param>
    /// <param name="perPage">The number of items per page.</param>
    /// <param name="maxPerPage">The maximum allowed items per page.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when parameters are out of valid range.</exception>
    public static void ValidatePaginationParameters(int page, int perPage, int maxPerPage = 200)
    {
        if (page < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(page), page, "Page must be greater than or equal to 1.");
        }

        if (perPage < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(perPage), perPage, "Items per page must be greater than or equal to 1.");
        }

        if (perPage > maxPerPage)
        {
            throw new ArgumentOutOfRangeException(nameof(perPage), perPage, $"Items per page must be less than or equal to {maxPerPage}.");
        }
    }

    /// <summary>
    /// Validates that a string is not null or empty.
    /// </summary>
    /// <param name="value">The value to validate.</param>
    /// <param name="paramName">The parameter name for error messages.</param>
    /// <exception cref="ArgumentException">Thrown when the value is null or empty.</exception>
    public static void ValidateNotNullOrEmpty(string? value, string paramName)
    {
        if (string.IsNullOrEmpty(value))
        {
            throw new ArgumentException("Value cannot be null or empty.", paramName);
        }
    }

    /// <summary>
    /// Validates that a string is not null, empty, or whitespace.
    /// </summary>
    /// <param name="value">The value to validate.</param>
    /// <param name="paramName">The parameter name for error messages.</param>
    /// <exception cref="ArgumentException">Thrown when the value is null, empty, or whitespace.</exception>
    public static void ValidateNotNullOrWhiteSpace(string? value, string paramName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value cannot be null, empty, or whitespace.", paramName);
        }
    }

    /// <summary>
    /// Validates that a collection is not null or empty.
    /// </summary>
    /// <param name="value">The value to validate.</param>
    /// <param name="paramName">The parameter name for error messages.</param>
    /// <exception cref="ArgumentException">Thrown when the value is null or empty.</exception>
    public static void ValidateNotNullOrEmpty<T>(IEnumerable<T>? value, string paramName)
    {
        if (value == null || !value.Any())
        {
            throw new ArgumentException("Collection cannot be null or empty.", paramName);
        }
    }

    /// <summary>
    /// Validates that a value is within a specified range.
    /// </summary>
    /// <param name="value">The value to validate.</param>
    /// <param name="min">The minimum allowed value.</param>
    /// <param name="max">The maximum allowed value.</param>
    /// <param name="paramName">The parameter name for error messages.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is out of range.</exception>
    public static void ValidateRange(int value, int min, int max, string paramName)
    {
        if (value < min || value > max)
        {
            throw new ArgumentOutOfRangeException(paramName, value, $"{paramName} must be between {min} and {max}.");
        }
    }

    /// <summary>
    /// Validates that a DateTime value is not in the future.
    /// </summary>
    /// <param name="value">The value to validate.</param>
    /// <param name="paramName">The parameter name for error messages.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is in the future.</exception>
    public static void ValidateNotInFuture(DateTime value, string paramName)
    {
        if (value > DateTime.UtcNow)
        {
            throw new ArgumentOutOfRangeException(paramName, value, $"{paramName} cannot be in the future.");
        }
    }

    /// <summary>
    /// Validates that a bounds string is in the correct format for segment exploration.
    /// </summary>
    /// <param name="bounds">The bounds string to validate.</param>
    /// <param name="paramName">The parameter name for error messages.</param>
    /// <exception cref="ArgumentException">Thrown when the bounds format is invalid.</exception>
    public static void ValidateBoundsFormat(string bounds, string paramName)
    {
        ValidateNotNullOrWhiteSpace(bounds, paramName);

        var parts = bounds.Split(',');
        if (parts.Length != 4)
        {
            throw new ArgumentException("Bounds must contain exactly 4 comma-separated values (SW lat, SW lng, NE lat, NE lng).", paramName);
        }

        foreach (var part in parts)
        {
            if (!decimal.TryParse(part.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out _))
            {
                throw new ArgumentException("All bounds values must be valid decimal numbers.", paramName);
            }
        }
    }
}