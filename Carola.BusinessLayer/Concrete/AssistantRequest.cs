using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Carola.BusinessLayer.Abstract;
using Carola.EntityLayer.Entities;
using Carola.EntityLayer.Models;

namespace Carola.BusinessLayer.Concrete;

public static class AssistantRequest
{

    // Yalnızca bu seyahat sözcükleri yerel modele ulaşabilir. Sayılar ve rastgele isimler dışarıda tutulur.
    private static readonly HashSet<string> TravelWords = new("""
        i we our my me us you a an as and are at after before can could do does for from get have
        how in is it like need of on or should the to use want what when where which who why will
        with without would please find looking recommend suggest show change instead only more less
        one two three four five six seven eight nine ten people person passenger passengers seats seat
        adults adult wife husband child children kids kid family parents baby toddler friends group
        car cars fleet vehicle vehicles trip holiday vacation travel driving rent rental ride road space
        cheap cheaper cheapest affordable budget economy economic economical cost low save saving money
        comfort comfortable luxury premium spacious roomy room large small luggage bags bag suitcases boot
        automatic manual hybrid electric petrol diesel sedan suv hatchback sport truck airport city branch
        daily total price prices day days week weekend per entire date dates available availability options
        book booking reserve reservation request submit process approval approved confirm cancel pending
        document documents upload image photo scan read ocr driving driver drivers licence license id card identity
        apply voucher discount coupon code offer next valid expire expires email
        year years old daughter son mother father mom dad couple partner teenagers plus their
        carry lots plenty long distance drive getaway business work trips
        bigger smallest nice easy relaxed relaxing reliable best value inexpensive fuel efficient
        option ideal fits fit suitable recommendations preference prefer type transmission gear
        between below under around than over up max maximum overall whole each currency
        pickup return dropoff previous same another also all other new those these
        near pick drop station center centre seater gas gasoline auto semi first travelling traveling
        there here something help about much any tell give carola thanks hello hi
        just that this but now then by has bring front required using matching match class
        works again pay policy steps jpg jpeg png side off carhire rentals many
        enough capacity least minimum needs travellers travelers everyone friendly
        range limit nearby downtown specific brand category pricing advisable
        """.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    public static string Normalize(string value)
    {
        var text = value.Replace('İ', 'i').Replace('ı', 'i').ToLowerInvariant().Normalize(NormalizationForm.FormD);
        return new string(text.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());
    }

    public static string SafeRequest(string text)
    {
        var withoutDates = Regex.Replace(text, @"\b\d{4}-\d{2}-\d{2}\b", "");
        if (Regex.IsMatch(withoutDates, @"@|https?:|www\.|carola-[a-z0-9]{6,}|\d{7}|(?:\d[\s().+-]*){10,}|password|secret|smtp|api.key|my name|born|birth|passport|(?:id|licen[cs]e) (number|no\b)|\bphone\b"))
            throw new AssistantInputException("Please remove personal details, codes or credentials. Only share your rental preferences.");

        return string.Join(' ', Regex.Matches(text, "[a-z]+").Select(x => x.Value).Where(TravelWords.Contains));
    }

    private static readonly Dictionary<string, int> Numbers = new()
    {
        ["one"] = 1, ["two"] = 2, ["three"] = 3, ["four"] = 4, ["five"] = 5,
        ["six"] = 6, ["seven"] = 7, ["eight"] = 8, ["nine"] = 9, ["ten"] = 10
    };

    public static void ReadNumbers(string text, AssistantPreferences filters)
    {
        text = Regex.Replace(text, @"\ba week\b", "7 days");
        foreach (var entry in Numbers)
            text = Regex.Replace(text, $@"\b{entry.Key}\b", entry.Value.ToString());

        var dates = Regex.Matches(text, @"\b\d{4}-\d{2}-\d{2}\b");
        if (dates.Count > 0)
        {
            if (dates.Count != 2 || !DateTime.TryParseExact(dates[0].Value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var pickup)
                || !DateTime.TryParseExact(dates[1].Value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dropoff))
                throw new AssistantInputException("Use the date picker or enter two dates in YYYY-MM-DD format.");
            filters.Pickup = pickup;
            filters.Return = dropoff;
            filters.Days = (dropoff - pickup).Days;
            foreach (Match date in dates) text = text.Replace(date.Value, "");
        }
        if (Regex.IsMatch(text, @"\b(today|tomorrow|next week|weekend|jan(?:uary)?|feb(?:ruary)?|mar(?:ch)?|apr(?:il)?|may|june?|july?|aug(?:ust)?|sep(?:tember)?|oct(?:ober)?|nov(?:ember)?|dec(?:ember)?)\b|\d[./-]\d{1,2}[./-]\d"))
            throw new AssistantInputException("Please choose exact pickup and return dates using the date picker.");

        var duration = Regex.Match(text, @"\b(\d+)[ -]days?\b");
        if (duration.Success && dates.Count == 0)
        {
            filters.Days = int.Parse(duration.Groups[1].Value);
            filters.Pickup = filters.Return = null;
        }

        var seats = Regex.Match(text, @"\b(\d+)[ -](?:seat(?:er|s)?|people|persons?|passengers?)\b|\b(?:seats?|family of|group of|party of|for)\s+(\d{1,2})\b(?![ -]*(?:days?|tl|try|₺|adults?|kids?|children|years?)\b)");
        if (seats.Success)
            filters.Seats = int.Parse(seats.Groups[1].Success ? seats.Groups[1].Value : seats.Groups[2].Value);
        else
        {
            text = Regex.Replace(text, @"\b\d+[ -]years?[ -]old\s+", "");
            var passengers = Regex.Matches(text, @"\b(\d+|a|an|my|our) (?:adults?|kids?|children|child|bab(?:y|ies)|parents?|daughter|son)\b");
            int count = passengers.Sum(x => int.TryParse(x.Groups[1].Value, out int n) ? n : 1);
            if (Regex.IsMatch(text, @"\b(?:wife|husband|partner) and i\b|\bme and my (?:wife|husband|partner)\b")) count += 2;
            if (count > 0) filters.Seats = count;
        }

        if (Regex.IsMatch(text, @"[$€£]|\b(?:usd|eur|gbp|dollars?|euros?)\b"))
            throw new AssistantInputException("Please enter a budget in Turkish lira (TRY).");
        var budget = Regex.Match(text.Replace(",", ""), @"(?:₺|under|below|up to|maximum|max|at most|budget(?: is| of)?|less than|no more than|try|tl)\s*:?\s*(\d+(?:\.\d+)?)\b|\b(\d+(?:\.\d+)?)\s*(?:tl\b|try\b|₺|per day|a day|daily|total|budget)");
        if (budget.Success)
        {
            if (!decimal.TryParse(budget.Groups[1].Success ? budget.Groups[1].Value : budget.Groups[2].Value, CultureInfo.InvariantCulture, out decimal limit))
                throw new AssistantInputException("Enter a valid budget in Turkish lira.");
            filters.Budget = limit;
            filters.TotalBudget = Regex.IsMatch(text, @"\b(?:total|overall|entire|whole|all days)\b")
                || (filters.Days.HasValue && !Regex.IsMatch(text, @"\b(?:daily|per day|a day|each day|day rate)\b"));
        }
        if (filters.Days is <= 0 || filters.Seats is <= 0 || filters.Budget is <= 0)
            throw new AssistantInputException("Check your dates, number of seats and budget. Use positive values.");
    }

    public static void ReadFleet(string text, AssistantPreferences filters, List<Car> fleet)
    {
        string? Find(IEnumerable<string> values) => values.Distinct().OrderByDescending(x => x.Length)
            .FirstOrDefault(value => value.Length > 0 && Regex.IsMatch(text, $@"\b{Regex.Escape(Normalize(value))}\b"));

        string? brand = Find(fleet.Select(x => x.Brand.BrandName));
        string? model = Find(fleet.Where(x => !int.TryParse(x.Model, out _) ||
            text.Contains(Normalize($"{x.Brand.BrandName} {x.Model}"))).Select(x => x.Model));
        if (brand != null || model != null)
        {
            filters.Brand = brand;
            filters.Model = model;
        }
        filters.Category = Find(fleet.Select(x => x.Category.CategoryName)) ?? filters.Category;
        var city = Find(fleet.Select(x => x.Branch.Location.City));
        var branches = fleet.Select(x => x.Branch).DistinctBy(x => (x.Location.City, x.BranchName)).ToList();
        var branch = branches.OrderByDescending(b => b.BranchName.Length).FirstOrDefault(b =>
        {
            var name = Normalize(b.BranchName).Replace(" havalimani", " airport").Replace(" merkez", " city centre");
            var shortName = name.Replace(" airport", "").Replace(" city centre", "");
            return Find([name, b.BranchName]) != null ||
                (shortName != Normalize(b.Location.City) && Find([shortName]) != null);
        });
        if (city != null || branch != null || text.Contains("airport"))
        {
            filters.City = city ?? branch?.Location.City ?? filters.City;
            filters.Branch = branch?.BranchName;
            filters.Airport = text.Contains("airport");
        }
        filters.Fuel = Find(["petrol","diesel","electric","hybrid","gasoline","gas"]) switch
        {
            "petrol" or "gas" or "gasoline" => "Benzin", "diesel" => "Dizel",
            "electric" => "Elektrik", "hybrid" => "Hibrit", _ => filters.Fuel
        };
        filters.Transmission = Find(["semi-automatic","automatic","manual","auto"]) switch
        {
            "automatic" or "auto" => "Otomatik", "manual" => "Manuel",
            "semi-automatic" => "Yarı Otomatik", _ => filters.Transmission
        };

        var known = fleet.SelectMany(c => new[] { c.Brand.BrandName, c.Model, c.Category.CategoryName,
            c.Branch.BranchName, c.Branch.Location.City }).SelectMany(x => Regex.Matches(Normalize(x), "[a-z]+").Select(m => m.Value)).ToHashSet();
        known.UnionWith(["s", "m", "d", "ve", "re", "tl", "try", "most", "party", "switch", "recommended", "check", "rate"]);
        // Date qualifiers are not fleet names. ReadNumbers handles the actual dates.
        known.UnionWith(["selected", "chosen", "requested", "specified"]);
        var unknown = Regex.Matches(text, "[a-z]+").Any(x => !TravelWords.Contains(x.Value) && !known.Contains(x.Value));
        if (unknown)
            throw new AssistantInputException("I couldn't recognise part of your request. Check the brand, model, city or branch name.");
    }
}
