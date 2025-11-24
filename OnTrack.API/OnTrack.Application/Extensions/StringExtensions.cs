using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace OnTrack.Application.Extensions;

public static class StringExtensions
{
    [SuppressMessage("Style", "IDE0046:Converter em expressão condicional", Justification = "Não encher o saco")]
    public static string? Truncate(this string? value, int limit)
    {
        if (value == null) return null;

        if (value.Length <= limit) return value;

        return value[..limit];
    }


    [SuppressMessage("Performance", "SYSLIB1045:Converter em 'GeneratedRegexAttribute'.", Justification = "<Pendente>")]
    public static string SafeTrimAndTruncateOrEmpty(this string? value, int limit)
    {
        value ??= string.Empty;
        value = value.Trim();
        value = Regex.Replace(value, @"\s+\r\r*", Environment.NewLine, RegexOptions.Multiline);
        value = value.Truncate(limit)!;
        return value.Trim();
    }
}