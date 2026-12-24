using Carola.EntityLayer.Enums;

namespace Carola.EntityLayer.Models;

public sealed record OfferDeliveryResult(OfferEmailStatus Status, string? Error = null);
