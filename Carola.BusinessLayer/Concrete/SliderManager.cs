using Carola.BusinessLayer.Abstract;
using Carola.DataAccessLayer.Abstract;
using Carola.EntityLayer.Entities;

namespace Carola.BusinessLayer.Concrete
{
    public class SliderManager : ISliderService
    {
        private readonly ISliderDal _sliderDal;

        public SliderManager(ISliderDal sliderDal)
        {
            _sliderDal = sliderDal;
        }

        public async Task<List<Slider>> TGetAllAsync()
        {
            var sliders = await _sliderDal.GetAllAsync();

            return sliders
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.SliderId)
                .ToList();
        }

        public Task<Slider?> TGetByIdAsync(int id)
        {
            return _sliderDal.GetByIdAsync(id);
        }

        public async Task TInsertAsync(Slider entity)
        {
            ValidateSlider(entity);
            entity.CreatedDate = DateTime.UtcNow;

            await _sliderDal.InsertAsync(entity);
        }

        public async Task TUpdateAsync(Slider entity)
        {
            var slider = await _sliderDal.GetByIdAsync(entity.SliderId)
                ?? throw new InvalidOperationException("Slider bulunamadı.");

            ValidateSlider(entity);

            slider.Title = entity.Title;
            slider.Description = entity.Description;
            slider.ImageUrl = entity.ImageUrl;
            slider.ButtonText = entity.ButtonText;
            slider.ButtonUrl = entity.ButtonUrl;
            slider.DisplayOrder = entity.DisplayOrder;
            slider.IsActive = entity.IsActive;

            await _sliderDal.UpdateAsync(slider);
        }

        public async Task TDeleteAsync(int id)
        {
            var slider = await _sliderDal.GetByIdAsync(id)
                ?? throw new InvalidOperationException("Slider bulunamadı.");

            slider.IsActive = false;

            await _sliderDal.UpdateAsync(slider);
        }

        private static void ValidateSlider(Slider slider)
        {
            slider.Title = slider.Title.Trim();
            slider.ImageUrl = slider.ImageUrl.Trim();
            slider.Description = slider.Description?.Trim();
            slider.ButtonText = slider.ButtonText?.Trim();
            slider.ButtonUrl = slider.ButtonUrl?.Trim();

            if (slider.Title.Length == 0 || slider.Title.Length > 150)
                throw new InvalidOperationException(
                    "Başlık 1–150 karakter arasında olmalıdır.");

            if (slider.ImageUrl.Length > 500 || !IsSupportedUrl(slider.ImageUrl))
                throw new InvalidOperationException(
                    "Geçerli bir görsel adresi giriniz. Adres en fazla 500 karakter olabilir.");

            if (slider.DisplayOrder < 0)
                throw new InvalidOperationException(
                    "Gösterim sırası sıfır veya daha büyük olmalıdır.");

            bool hasButtonText = !string.IsNullOrWhiteSpace(slider.ButtonText);
            bool hasButtonUrl = !string.IsNullOrWhiteSpace(slider.ButtonUrl);

            if (hasButtonText != hasButtonUrl)
                throw new InvalidOperationException(
                    "Buton kullanacaksanız metni ve bağlantıyı birlikte giriniz.");

            if (hasButtonUrl && !IsSupportedUrl(slider.ButtonUrl!))
                throw new InvalidOperationException(
                    "Geçerli bir buton bağlantısı giriniz.");
        }

        private static bool IsSupportedUrl(string value)
        {
            if (string.IsNullOrWhiteSpace(value) ||
                value.Any(char.IsWhiteSpace) ||
                value.Contains('\\'))
                return false;

            if (value.StartsWith('/'))
                return !value.StartsWith("//", StringComparison.Ordinal);

            return Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
                   (uri.Scheme == Uri.UriSchemeHttp ||
                    uri.Scheme == Uri.UriSchemeHttps) &&
                   !string.IsNullOrEmpty(uri.Host);
        }
    }
}