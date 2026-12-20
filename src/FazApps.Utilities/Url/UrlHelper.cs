namespace FazApps.Utilities.Url;

public static class UrlHelper
{
    public static string Combine(params string[] parts)
    {
        if (parts.Length == 0)
        {
            return string.Empty;
        }

        var trimmed = parts.Where(p => !string.IsNullOrEmpty(p)).Select(p => p.Trim('/'));
        
        return string.Join("/", trimmed);
    }
}