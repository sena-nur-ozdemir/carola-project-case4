using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using Carola.BusinessLayer.Abstract;
using Carola.EntityLayer.Models;

namespace Carola.BusinessLayer.Concrete;

public class TesseractDriverLicenseOcrService : IDriverLicenseOcrService
{
    private readonly string _executable;
    private readonly string _languages;
    private readonly SemaphoreSlim _slots = new(2, 2);

    public TesseractDriverLicenseOcrService(string executable, string languages)
    {
        _executable = executable; _languages = languages;
    }

    public async Task<DriverLicenseReadResult> ReadAsync(byte[] image, CancellationToken cancellationToken = default) =>
        DriverLicenseTextParser.Parse(await ReadTextAsync(image, cancellationToken));

    public async Task<DriverLicenseReadResult> ReadWithIdentityAsync(byte[] identityImage, byte[] licenceImage,
        CancellationToken cancellationToken = default)
    {
        var identity = await ReadTextAsync(identityImage, cancellationToken);
        var licence = await ReadTextAsync(licenceImage, cancellationToken);
        return DriverLicenseTextParser.ParseWithIdentity(identity, licence);
    }

    private async Task<string> ReadTextAsync(byte[] image, CancellationToken cancellationToken)
    {
        DriverLicenseImageValidator.Validate(image);
        if (!await _slots.WaitAsync(0, cancellationToken))
            throw new InvalidOperationException("Document reading is busy. Please try again shortly.");
        try
        {
            using var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = _executable,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardInput = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    StandardInputEncoding = new UTF8Encoding(false),
                    StandardOutputEncoding = Encoding.UTF8,
                    StandardErrorEncoding = Encoding.UTF8
                }
            };
            foreach (string arg in new[] { "stdin", "stdout", "-l", _languages, "--oem", "1", "--psm", "6" })
                process.StartInfo.ArgumentList.Add(arg);
            process.StartInfo.Environment["OMP_THREAD_LIMIT"] = "2";
            try
            {
                if (!process.Start()) throw new InvalidOperationException("OCR could not start.");
            }
            catch (Win32Exception)
            {
                throw new InvalidOperationException("The local OCR engine is unavailable. Please contact the administrator.");
            }
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(25));
            Task<string> output = process.StandardOutput.ReadToEndAsync(timeout.Token);
            Task<string> error = process.StandardError.ReadToEndAsync(timeout.Token);
            try
            {
                await process.StandardInput.BaseStream.WriteAsync(image.AsMemory(), timeout.Token);
                process.StandardInput.Close();
                await process.WaitForExitAsync(timeout.Token);
                string raw = await output;
                // Kimlik bilgileri içerebileceği için OCR çıktısını loglamıyoruz.
                _ = await error;
                if (process.ExitCode != 0)
                    throw new InvalidOperationException("OCR could not read the image. Check the image and installed OCR languages.");
                return raw;
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                throw new InvalidOperationException("Document reading timed out. Please try a smaller, clear image.");
            }
            catch (IOException)
            {
                throw new InvalidOperationException("The OCR engine could not process the image.");
            }
            finally
            {
                try { if (!process.HasExited) process.Kill(entireProcessTree: true); }
                catch (InvalidOperationException) { }
                catch (Win32Exception) { }
            }
        }
        finally { _slots.Release(); }
    }
}
