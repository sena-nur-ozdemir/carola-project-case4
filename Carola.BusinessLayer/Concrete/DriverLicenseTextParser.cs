using System.Globalization;
using System.Text.RegularExpressions;
using Carola.EntityLayer.Models;

namespace Carola.BusinessLayer.Concrete;

// Rule-based extraction after OCR. Unclear or missing fields fail closed.
// Supports clearly labelled fields and the numbered front of a driving licence.
// OCR is not proof of document authenticity or eligibility to drive.
public static class DriverLicenseTextParser
{
    private const RegexOptions Options = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
    private static readonly TimeSpan RegexTimeout = TimeSpan.FromMilliseconds(100);
    private const string Surname = @"(?:soyad[ıiİI]?|surname|last\s+name)";
    private const string GivenName = @"(?:ad[ıiİI]?|first\s+name|given\s+names?)";
    private const string Birth = @"(?:do[ğg]um\s+tarihi|date\s+of\s+birth|birth\s+date)";
    private const string Issue = @"(?:verili[şs]\s+tarihi|d[üu]zenleme\s+tarihi|date\s+of\s+issue|issue\s+date)";
    private const string Category = @"(?:ehliyet\s+s[ıiİI]n[ıiİI]f[ıiİI]|s[ıiİI]n[ıiİI]f[ıiİI]|licen[cs]e\s+class|categories|category)";

    public static DriverLicenseReadResult Parse(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw) || raw.Length > 50000)
            throw Unreadable();
        var lines = raw.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim()).Where(x => x.Length > 0).ToArray();
        string last = Name(Field(lines, Surname, "1"));
        string first = Name(Field(lines, GivenName, "2"));
        DateTime birth = Date(Field(lines, Birth, "3"));
        DateTime issue = Date(Field(lines, Issue, "4a"));
        string category = Class(Field(lines, Category, "9"));

        if (birth >= DateTime.Today || issue < birth || issue > DateTime.Today)
            throw Unreadable();
        return new DriverLicenseReadResult(first, last, birth, issue, category);
    }

    private static string Field(string[] lines, string label, string number)
    {
        string prefix = $@"{Regex.Escape(number)}(?:\s*[.):\-]\s*|\s+)";
        string labels = $@"{label}(?:\s*[/|]\s*{label})?";
        string pattern = $@"^\s*(?:{prefix}(?:{labels}\s*[:\-]?\s*)?|{labels}\s*[:\-]\s*)(?<value>.*)$";
        for (int i = 0; i < lines.Length; i++)
        {
            var m = Regex.Match(lines[i], pattern, Options, RegexTimeout);
            if (!m.Success) continue;
            var value = m.Groups["value"].Value.Trim().TrimStart(':', '-').Trim();
            if (value.Length == 0 && i + 1 < lines.Length) value = lines[i + 1];
            if (value.Length > 0) return value;
        }
        throw Unreadable();
    }

    private static string Name(string value)
    {
        value = Regex.Replace(value.Trim(), @"\s+", " ", RegexOptions.None, RegexTimeout);
        if (value.Length is < 2 or > 100 ||
            !Regex.IsMatch(value, @"^\p{L}[\p{L}\p{M} '\-]*\p{L}$", Options, RegexTimeout))
            throw Unreadable();
        return value;
    }

    private static DateTime Date(string value)
    {
        var matches = Regex.Matches(value, @"(?<!\d)\d{1,2}[./\-]\d{1,2}[./\-]\d{4}(?!\d)", Options, RegexTimeout);
        if (matches.Count != 1) throw Unreadable();
        if (!DateTime.TryParseExact(matches[0].Value.Replace('/', '.').Replace('-', '.'),
            new[] { "d.M.yyyy", "dd.MM.yyyy", "d.MM.yyyy", "dd.M.yyyy" }, CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var result)) throw Unreadable();
        return result.Date;
    }

    private static string Class(string value)
    {
        var parts = Regex.Split(value.Trim().ToUpperInvariant(), @"[\s,;/]+", RegexOptions.None, RegexTimeout);
        var valid = new HashSet<string> { "M", "A1", "A2", "A", "B1", "B", "BE", "C1", "C1E", "C", "CE", "D1", "D1E", "D", "DE", "F", "G" };
        var unique = parts.Where(x => x.Length > 0).Distinct().ToArray();
        if (unique.Length == 0 || unique.Any(x => !valid.Contains(x))) throw Unreadable();
        return string.Join(", ", unique);
    }

    private static InvalidOperationException Unreadable() =>
        new("We could not read all required licence fields reliably. Please upload a clearer, well-lit front image.");
}
