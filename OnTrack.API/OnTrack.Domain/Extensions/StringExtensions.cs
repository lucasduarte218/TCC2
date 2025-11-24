namespace OnTrack.Domain.Extensions
{
    static public class StringExtensions
    {
        public static string? FilterOnlyDigits(this string? s)
        {
            if (string.IsNullOrEmpty(s))
                return s!;

            return new string(s.Where(char.IsDigit).ToArray());
        }
    }
}
