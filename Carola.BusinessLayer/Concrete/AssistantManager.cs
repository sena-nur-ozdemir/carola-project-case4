using Carola.BusinessLayer.Abstract;
using Carola.EntityLayer.Entities;
using Carola.EntityLayer.Models;

namespace Carola.BusinessLayer.Concrete;

public class AssistantManager : IAssistantService
{
    private readonly IRentalAdvisor _advisor;
    private readonly ICarService _cars;
    private readonly IReservationService _reservations;

    public AssistantManager(IRentalAdvisor advisor, ICarService cars, IReservationService reservations)
    {
        _advisor = advisor;
        _cars = cars;
        _reservations = reservations;
    }

    public async Task<AssistantReply> TAskAsync(string message, AssistantPreferences filters, CancellationToken token)
    {
        var text = AssistantRequest.Normalize(message);
        var safeRequest = AssistantRequest.SafeRequest(text);
        var tags = await _advisor.InterpretAsync(safeRequest.Length == 0 ? "car options" : safeRequest, token);
        var advice = tags.FirstOrDefault() switch
        {
            "booking" => "Choose a car, check pickup and return dates, then open Booking. Enter your email, upload the required documents and review the scanned details. Submit the request for admin approval. I can help you choose, but I cannot place or change a booking.",
            "documents" => "On Booking, upload a clear PNG or JPEG of your driving licence, or an ID card with the matching licence. Your name, birth date, licence issue date and class are read automatically. Check the preview before submitting. Never share documents in chat.",
            "coupon" => "Approval creates a single-use 30% coupon for your next rental, valid for 30 days. Enter it on Booking with the same email and driver details. A pending booking reserves it. Rejection or cancellation releases it if still valid. Cancelling the original booking deactivates its coupon. Do not paste codes here.",
            _ => null
        };
        if (advice != null) return new AssistantReply(advice, []);

        // Look up names before date filtering so an unavailable brand is never silently ignored.
        var fleet = await SearchAsync(new CarSearchQuery(), token);
        AssistantRequest.ReadNumbers(text, filters);
        AssistantRequest.ReadFleet(text, filters, fleet);
        if (tags.FirstOrDefault() == "clarify" && filters.Brand == null && filters.Category == null &&
            filters.City == null && filters.Model == null && filters.Budget == null && filters.Seats == null &&
            filters.Days == null && filters.Fuel == null && filters.Transmission == null)
            return new AssistantReply("What kind of car, budget or pickup location do you have in mind?", []);
        var priorities = tags.Where(t => t is "economy" or "comfort" or "family" or "luggage").ToArray();
        if (priorities.Length > 0) filters.Priorities = priorities;

        if (filters.TotalBudget && filters.Days == null)
            return new AssistantReply("How many days will you rent for? Choose dates or type a duration such as 3 days.", []);

        bool dated = filters.Pickup.HasValue;
        var available = dated ? await SearchAsync(new CarSearchQuery
        {
            PickupDate = filters.Pickup, ReturnDate = filters.Return, Seats = filters.Seats,
            MaxPrice = filters.TotalBudget ? null : filters.Budget
        }, token) : fleet;
        var candidates = available.Where(c => Matches(c, filters)).OrderBy(c => c.DailyPrice).ThenBy(c => c.CarId).ToList();
        if (candidates.Count == 0)
        {
            if (dated && fleet.Any(c => Matches(c, filters)))
                return new AssistantReply("No matching cars are available for those dates. Try different rental dates.", []);
            return new AssistantReply("No cars match those filters. Try changing the budget, location or dates, or start a new chat.", []);
        }

        bool economy = filters.Priorities.FirstOrDefault() == "economy";
        if (filters.Priorities.Contains("family") && filters.Category == null)
        {
            var passengerCars = candidates.Where(c => c.Category.CategoryName is not ("Truck" or "Sport")).ToList();
            if (passengerCars.Count > 0) candidates = passengerCars;
        }
        if (!economy && filters.Priorities.Any(p => p is "family" or "luggage" or "comfort"))
            candidates = candidates.OrderByDescending(c => filters.Priorities.Contains("comfort") && c.TransmissionType == "Otomatik")
                .ThenByDescending(c => c.LuggageCapacity).ToList();

        if (candidates.Count > 1)
        {
            var options = candidates.Take(10).Select(c => new RentalOption(c.DailyPrice, c.SeatCount,
                c.LuggageCapacity, c.TransmissionType == "Otomatik", c.ModelYear)).ToList();
            int pick = await _advisor.PickAsync(filters.Priorities, options, token);
            if (!economy || candidates[pick].DailyPrice == candidates[0].DailyPrice)
            {
                var best = candidates[pick];
                candidates.RemoveAt(pick);
                candidates.Insert(0, best);
            }
        }

        var cards = new List<Car>();
        foreach (var car in candidates)
        {
            token.ThrowIfCancellationRequested();
            if (dated)
            {
                // An overlapping booking can arrive while the model is ranking the shortlist.
                try
                {
                    var quote = await _reservations.TGetQuoteAsync(car.CarId, filters.Pickup!.Value, filters.Return!.Value);
                    if (quote.DailyPrice != car.DailyPrice || quote.BranchId != car.BranchId) continue;
                    filters.Days = quote.Days;
                }
                catch (InvalidOperationException)
                {
                    // No verified quote means the car must not be recommended.
                    continue;
                }
            }
            cards.Add(car);
            if (cards.Count == 3) break;
        }
        if (cards.Count == 0) return new AssistantReply("Availability changed. Please try another search.", []);

        var bestCar = cards[0];
        var reason = economy ? "Lowest daily rate among your matches" :
            filters.Priorities.Contains("comfort") ? $"For comfort, consider this {bestCar.ModelYear} model" :
            filters.Priorities.Any(p => p is "family" or "luggage") ?
            $"For your group, this option has {bestCar.SeatCount} seats and {bestCar.LuggageCapacity} L of luggage space" :
            "My first pick for your search";
        var budget = filters.Budget is decimal limit
            ? $" Budget up to {limit:0.##} TRY {(filters.TotalBudget ? "total" : "per day")}." : "";
        var availability = dated
            ? $"Checked for {filters.Pickup:yyyy-MM-dd} to {filters.Return:yyyy-MM-dd}. Availability can change."
            : "Availability is unconfirmed. Select pickup and return dates to check.";
        return new AssistantReply($"{reason} — {bestCar.Brand.BrandName} {bestCar.Model}.{budget} {availability}", cards);
    }

    private static bool Matches(Car c, AssistantPreferences f)
    {
        var price = f.TotalBudget ? ReservationQuote.CalculateTotal(c.DailyPrice, f.Days!.Value) : c.DailyPrice;
        return (f.Brand == null || c.Brand.BrandName == f.Brand)
            && (f.Model == null || c.Model == f.Model)
            && (f.Category == null || c.Category.CategoryName == f.Category)
            && (f.City == null || c.Branch.Location.City == f.City)
            && (f.Branch == null || c.Branch.BranchName == f.Branch)
            && (!f.Airport || c.Branch.IsAirportBranch)
            && (f.Fuel == null || c.FuelType == f.Fuel)
            && (f.Transmission == null || c.TransmissionType == f.Transmission)
            && (f.Seats == null || c.SeatCount >= f.Seats)
            && (f.Budget == null || price <= f.Budget);
    }

    private async Task<List<Car>> SearchAsync(CarSearchQuery query, CancellationToken token)
    {
        var cars = new List<Car>();
        while (true)
        {
            token.ThrowIfCancellationRequested();
            var result = await _cars.TSearchAsync(query);
            cars.AddRange(result.Cars);
            if (result.Page >= result.TotalPages) return cars;
            query.Page++;
        }
    }
}
