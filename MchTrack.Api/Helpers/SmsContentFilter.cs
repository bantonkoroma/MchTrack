namespace MchTrack.Api.Helpers;

public static class SmsContentFilter
{
    private static readonly string[] BlockedTerms =
    {
        "hiv", "aids", "positive", "syphilis", "cancer", "tumour", "tumor",
        "miscarriage", "stillbirth", "abortion", "high risk", "high-risk"
    };

    public static bool ContainsBlockedContent(string message)
    {
        var lower = message.ToLowerInvariant();
        return BlockedTerms.Any(term => lower.Contains(term));
    }
}