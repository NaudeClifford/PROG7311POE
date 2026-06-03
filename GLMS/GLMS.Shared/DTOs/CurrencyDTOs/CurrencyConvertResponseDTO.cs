namespace GLMS.Shared.DTOs.CurrencyDTOs
{
    public class CurrencyConvertResponseDTO
    {
        public string ToCurrency { get; set; } = "ZAR";
        public decimal ConvertedAmount { get; set; }
        public decimal Rate { get; set; }
    }
}