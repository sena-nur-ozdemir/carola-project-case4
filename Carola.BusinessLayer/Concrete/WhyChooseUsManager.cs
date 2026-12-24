using Carola.BusinessLayer.Abstract;
using Carola.DataAccessLayer.Abstract;
using Carola.EntityLayer.Entities;

namespace Carola.BusinessLayer.Concrete
{
    public class WhyChooseUsManager : IWhyChooseUsService
    {
        private readonly IWhyChooseUsDal _whyChooseUsDal;

        public WhyChooseUsManager(IWhyChooseUsDal whyChooseUsDal)
        {
            _whyChooseUsDal = whyChooseUsDal;
        }

        public async Task<List<WhyChooseUs>> TGetAllAsync()
        {
            var items = await _whyChooseUsDal.GetAllAsync();

            return items
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.WhyChooseUsId)
                .ToList();
        }

        public Task<WhyChooseUs?> TGetByIdAsync(int id)
        {
            return _whyChooseUsDal.GetByIdAsync(id);
        }

        public async Task TInsertAsync(WhyChooseUs entity)
        {
            ValidateWhyChooseUs(entity);

            await _whyChooseUsDal.InsertAsync(entity);
        }

        public async Task TUpdateAsync(WhyChooseUs entity)
        {
            var item = await _whyChooseUsDal
                .GetByIdAsync(entity.WhyChooseUsId)
                ?? throw new InvalidOperationException(
                    "Kayıt bulunamadı.");

            ValidateWhyChooseUs(entity);

            item.Title = entity.Title;
            item.Description = entity.Description;
            item.IconClass = entity.IconClass;
            item.ImageUrl = entity.ImageUrl;
            item.DisplayOrder = entity.DisplayOrder;
            item.IsActive = entity.IsActive;

            await _whyChooseUsDal.UpdateAsync(item);
        }

        public async Task TDeleteAsync(int id)
        {
            var item = await _whyChooseUsDal.GetByIdAsync(id)
                ?? throw new InvalidOperationException(
                    "Kayıt bulunamadı.");

            item.IsActive = false;

            await _whyChooseUsDal.UpdateAsync(item);
        }

        private static void ValidateWhyChooseUs(WhyChooseUs entity)
        {
            entity.Title = entity.Title.Trim();
            entity.Description = entity.Description.Trim();
            entity.IconClass = entity.IconClass?.Trim();
            entity.ImageUrl = entity.ImageUrl?.Trim();

            if (string.IsNullOrWhiteSpace(entity.Title) ||
                entity.Title.Length > 150)
            {
                throw new InvalidOperationException(
                    "Başlık 1-150 karakter arasında olmalıdır.");
            }

            if (string.IsNullOrWhiteSpace(entity.Description))
            {
                throw new InvalidOperationException(
                    "Açıklama boş bırakılamaz.");
            }

            if (entity.DisplayOrder < 0)
            {
                throw new InvalidOperationException(
                    "Gösterim sırası sıfır veya daha büyük olmalıdır.");
            }

            if (!string.IsNullOrWhiteSpace(entity.ImageUrl) &&
                !IsSupportedUrl(entity.ImageUrl))
            {
                throw new InvalidOperationException(
                    "Geçerli bir görsel adresi giriniz.");
            }
        }

        private static bool IsSupportedUrl(string value)
        {
            if (string.IsNullOrWhiteSpace(value) ||
                value.Any(char.IsWhiteSpace) ||
                value.Contains('\\'))
            {
                return false;
            }

            if (value.StartsWith('/'))
            {
                return !value.StartsWith("//",
                    StringComparison.Ordinal);
            }

            return Uri.TryCreate(value, UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttp ||
                    uri.Scheme == Uri.UriSchemeHttps)
                && !string.IsNullOrEmpty(uri.Host);
        }
    }
}