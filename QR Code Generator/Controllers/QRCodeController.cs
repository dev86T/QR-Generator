using QR_Code_Generator.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using QRCoder;

namespace QR_Code_Generator.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QRCodeController : Controller
    {
        [HttpPost("Generate")]
        public IActionResult Generate([FromBody] QRCodeRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.QRString))
                {
                return BadRequest(new QRCodeResponse
                {
                    Success = false,
                    ErrorMessage = "Empty string"
                });
            }

            if (!Uri.TryCreate(request.QRString, UriKind.Absolute, out _))
            {
                return BadRequest(new QRCodeResponse
                {
                    Success = false,
                    ErrorMessage = "Invalid URL format"
                });
            }

            try
            {
                using var qrGenerator = new QRCodeGenerator();
                using var qrData = qrGenerator.CreateQrCode(request.QRString, QRCodeGenerator.ECCLevel.Q);
                var qrCode = new BitmapByteQRCode(qrData);
                byte[] qrCodeBytes = qrCode.GetGraphic(20);

                return File(qrCodeBytes, "image/png");
            }
            catch (Exception ex)
            {
                return BadRequest(new QRCodeResponse
                {
                    Success = false,
                    ErrorMessage = $"Ошибка сервера: {ex.Message}"
                });
            }
        }
    }
}
