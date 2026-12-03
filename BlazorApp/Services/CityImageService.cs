namespace BlazorApp.Services;

public static class CityImageService
{
    private static readonly Dictionary<string, string> Images =
        new(StringComparer.OrdinalIgnoreCase)
        {
            // Denmark
            ["solrod strand"] = "/images/solrod.webp",
            ["solrød strand"] = "/images/solrod.webp",
            ["roskilde"] = "/images/roskilde.webp",
            ["copenhagen"] = "/images/copenhagen.webp",
            ["københavn"] = "/images/copenhagen.webp",
            ["kobenhavn"] = "/images/copenhagen.webp",
            ["odense"] = "/images/odense.webp",
            ["rørvig"] = "/images/roevig.webp",
            ["rorvig"] = "/images/roevig.webp",
            ["kongens lyngby"] = "/images/dtu-lyngby.webp",
            ["dtu lyngby"] = "/images/dtu-lyngby.webp",
            ["dtu ballerup"] = "/images/dtu-ballerup.webp",

            // Asia
            ["bangkok"] = "/images/bangkok.webp",
            ["tokyo"] = "/images/tokyo.webp",
            ["seoul"] = "/images/soul.webp",
            ["soul"] = "/images/soul.webp",
            ["hai phong"] = "/images/haiphong.png",
            ["haiphong"] = "/images/haiphong.png",
            ["phetchaburi"] = "/images/phetchaburi.webp",
            ["istanbul"] = "/images/istanbul.webp",

            // Europe
            ["london"] = "/images/london.webp",
            ["rome"] = "/images/rome.webp",
            ["rom"] = "/images/rome.webp",
            ["germany"] = "/images/germany.webp",

            // North America
            ["new york"] = "/images/newyork.webp",
            ["new york city"] = "/images/newyork.webp",
            ["newyork"] = "/images/newyork.webp",

            // Australia
            ["sydney"] = "/images/sydny.webp"
        };

    private static readonly string[] Defaults =
    {
        "/images/default1.webp",
        "/images/danmark-skov.webp",
        "/images/danmark-lilleby.webp",
        "/images/danmark-lilleby2.webp",
        "/images/danmark-strand.webp",
        "/images/danmark-landby.webp"
    };

    public static string GetImage(string cityName)
    {
        var normalized = cityName.Trim().ToLowerInvariant()
            .Replace("ø", "o")
            .Replace("æ", "ae")
            .Replace("å", "a");

        foreach (var entry in Images)
        {
            var key = entry.Key.ToLowerInvariant()
                .Replace("ø", "o")
                .Replace("æ", "ae")
                .Replace("å", "a");

            if (key == normalized)
                return entry.Value;
        }

        // Stable image for each city, rather than changing on every render
        var hash = 0u;
        foreach (var character in normalized)
            hash = unchecked(hash * 31 + character);

        return Defaults[(int)(hash % (uint)Defaults.Length)];
    }
}