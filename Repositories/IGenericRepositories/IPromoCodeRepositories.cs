using BookSTore.APIO.Models;

namespace BookSTore.APIO.Repositories.IGenericRepositories
{
    public interface IPromoCodeRepositories : IGenericRepositories<PromoCode>
    {
        Task<PromoCode?> GetPromoCodeByCodeAsync(string code);

        Task<IEnumerable<PromoCode>> GetActivePromoCodesAsync();
    }
}