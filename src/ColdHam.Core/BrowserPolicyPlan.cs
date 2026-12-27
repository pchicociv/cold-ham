namespace ColdHam.Core;

public static class BrowserPolicyPlan
{
    public const int MaximumEntries = 1000;

    public static string[] BuildAllowlist(IEnumerable<string> websites, bool forEdge = false)
    {
        var hosts = websites.Select(AllowedWebsiteRule.Parse)
            .SelectMany(rule => rule.BrowserHostFilters)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        // Keep four reserved slots even for previously saved lists at the limit.
        // Each browser needs only its own internal page scheme.
        List<string> patterns = [forEdge ? "edge://*" : "chrome://*", "chrome-untrusted://*", "devtools://*"];
        // Chromium checks the final blob URL separately when saving a fetched file.
        // This scheme has no host to match against the HTTP(S) exceptions.
        if (hosts.Length > 0) patterns.Add("blob://*");
        foreach (var host in hosts)
        {
            patterns.Add($"http://{host}");
            patterns.Add($"https://{host}");
        }
        if (patterns.Count > MaximumEntries)
            throw new InvalidDataException(LocalizedText.Get("TheListExceedsTheChromeAndEdge"));
        return patterns.ToArray();
    }
}
