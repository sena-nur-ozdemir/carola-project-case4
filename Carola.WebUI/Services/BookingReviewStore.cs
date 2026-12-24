using System.Security.Cryptography;
using Carola.EntityLayer.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Carola.WebUI.Services;

public sealed record BookingReviewEntry(string Owner, ReservationRequest Request, decimal DailyPrice);

public sealed class BookingReviewStore : IDisposable
{
    private readonly MemoryCache _cache = new(new MemoryCacheOptions { SizeLimit = 256 });
    private readonly object _gate = new();

    public string Create(BookingReviewEntry entry)
    {
        string token = NewToken();
        _cache.Set(token, entry, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15),
            Size = 1
        });
        return token;
    }

    public BookingReviewEntry? Take(string token, string owner)
    {
        if (token.Length != 64 || owner.Length != 64) return null;
        lock (_gate)
        {
            if (!_cache.TryGetValue<BookingReviewEntry>(token, out var entry) ||
               entry == null || entry.Owner != owner) return null;
            _cache.Remove(token);
            return entry;
        }
    }

    public static string NewToken() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    public void Dispose() => _cache.Dispose();
}
