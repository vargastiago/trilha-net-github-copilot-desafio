namespace CardValidator.Services;

public static class CardValidatorService
{
    private record CardRule(
        string Brand,
        int[] Lengths,
        string[]? Prefixes = null,
        (int Start, int End)[]? Ranges = null
    );

    private static readonly List<CardRule> Rules =
    [
        new CardRule(
            "EnRoute",
            [15],
            Prefixes: ["2014", "2149"]
        ),

        new CardRule(
            "HiperCard",
            [13, 14, 15, 16, 17, 18, 19],
            Prefixes:
            [
                "606282", "637095", "637599", "637568", "6062"
            ]
        ),

        new CardRule(
            "Discover",
            [16, 17, 18, 19],
            Prefixes:
            [
                "6011", "644", "645", "646", "647", "648", "649", "65"
            ],
            Ranges: [(622126, 622925)]
        ),

        new CardRule(
            "Diners Club",
            [14, 16, 17, 18, 19],
            Prefixes:
            [
                "300", "301", "302", "303", "304", "305",
                "36", "38", "39"
            ]
        ),

        new CardRule(
            "Aura",
            [16, 19],
            Prefixes: ["50"]
        ),

        new CardRule(
            "American Express",
            [15],
            Prefixes: ["34", "37"]
        ),

        new CardRule(
            "Voyager",
            [15],
            Prefixes: ["86"]
        ),

        new CardRule(
            "JCB",
            [15, 16, 17, 18, 19],
            Prefixes:
            [
                "3528", "3529", "353", "354", "355", "356", "357", "358",
                "2131", "1800",
                "35"
            ]
        ),

        new CardRule(
            "MasterCard",
            [16, 19],
            Prefixes: ["51", "52", "53", "54", "55"],
            Ranges: [(2221, 2720)]
        ),

        new CardRule(
            "Visa",
            [13, 16, 19],
            Prefixes: ["4"]
        )
    ];

    public static string IdentifyCardBrand(string cardNumber)
    {
        if (string.IsNullOrWhiteSpace(cardNumber))
        {
            return "Unknown";
        }

        string cleaned = new([.. cardNumber.Where(char.IsDigit)]);

        if (string.IsNullOrEmpty(cleaned) || !LuhnService.IsValid(cleaned))
        {
            return "Unknown";
        }

        foreach (var rule in Rules)
        {
            if (!rule.Lengths.Contains(cleaned.Length))
            {
                continue;
            }

            if (MatchesPrefixes(cleaned, rule.Prefixes))
            {
                return rule.Brand;
            }

            if (MatchesRanges(cleaned, rule.Ranges))
            {
                return rule.Brand;
            }
        }

        return "Unknown";
    }

    private static bool MatchesPrefixes(string number, string[]? prefixes)
    {
        if (prefixes == null || prefixes.Length == 0)
        {
            return false;
        }

        return prefixes.Any(number.StartsWith);
    }

    private static bool MatchesRanges(string number, (int Start, int End)[]? ranges)
    {
        if (ranges == null || ranges.Length == 0)
        {
            return false;
        }

        foreach (var (start, end) in ranges)
        {
            int digits = start.ToString().Length;

            if (number.Length < digits)
            {
                continue;
            }

            if (!int.TryParse(number[..digits], out int prefixValue))
            {
                continue;
            }

            if (prefixValue >= start && prefixValue <= end)
            {
                return true;
            }
        }

        return false;
    }
}
