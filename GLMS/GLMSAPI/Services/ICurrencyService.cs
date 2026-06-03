namespace GLMS.MVC.Services.Interfaces
{
    public interface ICurrencyService
    {
        Task<decimal> ConvertUsdToZar(decimal usdAmount);
    }
}
