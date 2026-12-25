using Carola.EntityLayer.Models;

namespace Carola.BusinessLayer.Abstract;

public interface IDriverLicenseOcrService
{
    Task<DriverLicenseReadResult> ReadAsync(byte[] image, CancellationToken cancellationToken = default);
    Task<DriverLicenseReadResult> ReadWithIdentityAsync(byte[] identityImage, byte[] licenceImage,
        CancellationToken cancellationToken = default);
}
