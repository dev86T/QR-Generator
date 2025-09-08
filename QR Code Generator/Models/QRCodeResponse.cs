namespace QR_Code_Generator.Models
{
    public class QRCodeResponse
    {
        public byte[] Result { get; set; }
        public bool Success { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;

    }
}
