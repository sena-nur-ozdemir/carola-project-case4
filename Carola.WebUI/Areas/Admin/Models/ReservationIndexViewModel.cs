using Carola.EntityLayer.Enums;
using Carola.EntityLayer.Models;

namespace Carola.WebUI.Areas.Admin.Models;

public sealed record ReservationIndexViewModel(ReservationPage Result, ReservationStatus? Status, bool DemoEnabled, bool LiveDeliveryEnabled);
