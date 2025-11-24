namespace OnTrack.API.Validators
{
    public static class CorsValidator
    {
        private static readonly Uri portalUrl = new("https://vaivuado.com.br");
        public static bool AllowOrigin(string origin)
        {
            return IsURLWithinDomain(origin, portalUrl);
        }
        private static bool IsURLWithinDomain(string url, Uri domain) => Uri.TryCreate(url, UriKind.Absolute, out Uri? result) && IsURLWithinDomain(result.Host, domain.Host);
        private static bool IsURLWithinDomain(string url, string domain)
        {
            string urlWithDot = $".{url}";

            return urlWithDot.EndsWith($".{domain}");
        }
    }
}
