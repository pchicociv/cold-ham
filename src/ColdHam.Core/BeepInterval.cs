using System.Globalization;

namespace ColdHam.Core;

public static class BeepInterval
{
    public static bool TryParseMinutes(string text, out int minutes) =>
        int.TryParse(text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out minutes) && minutes > 0;
}
