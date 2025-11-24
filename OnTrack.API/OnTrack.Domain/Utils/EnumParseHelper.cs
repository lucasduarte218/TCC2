namespace OnTrack.Domain.Utils;


public static class EnumParseHelper
{
    public static readonly char[] separators = [' ', ',', ';', '-', '|'];
    public static T[] ParseAsEnum<T>(this string? input) where T : struct, Enum
    {
        input ??= "";
        T[] result = [.. input.Split(separators, StringSplitOptions.RemoveEmptyEntries)
                          .Select(s => Enum.Parse<T>(s, true))
                          .Distinct()];

        return result;
    }

    public static bool TryParseAsEnum<T>(this string? input, out T[]? result) where T : struct, Enum
    {
        try
        {
            result = input.ParseAsEnum<T>();
            return true;
        }
        catch
        {
            result = default;
            return false;
        }
    }

    public static T ParseMultiEnum<T>(this string? input) where T : struct, Enum
    {
        input ??= "";
        int totalSum = 0;
        foreach (string word in input.Split(separators, StringSplitOptions.RemoveEmptyEntries)
                                     .Select(x => x.ToLower())
                                     .Distinct())
        {
            object value = Enum.Parse(typeof(T), word, true);
            totalSum += (int)value;
        }
        return Enum.Parse<T>(totalSum.ToString());
    }

    public static bool TryParseMultiEnum<T>(this string? input, out T result) where T : struct, Enum
    {
        try
        {
            result = input.ParseMultiEnum<T>();
            return true;
        }
        catch
        {
            result = default;
            return false;
        }
    }
}