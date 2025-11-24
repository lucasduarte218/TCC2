namespace OnTrack.API.Extensions;

public static class MappingExtensions
{
    public static List<T> ParseEnumToList<T>(this string? enumString, char separator) where T : struct, Enum
    {
        return string.IsNullOrWhiteSpace(enumString)
            ? []
            : [.. enumString.Split(separator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                            .Select(s => s.Trim())
                            .Where(s => Enum.TryParse<T>(s, true, out _))
                            .Select(s => Enum.Parse<T>(s, true))
                            .Distinct()];
    }
}
