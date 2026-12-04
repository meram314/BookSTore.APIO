using BookSTore.APIO.Data;
using BookSTore.APIO.Models;
using BookSTore.APIO.Repositories.GenericRepositories;
using BookSTore.APIO.Repositories.IGenericRepositories;
using Microsoft.EntityFrameworkCore;

namespace BookSTore.APIO.Repositories.GenericReositories
{
    public class PromoCodeRepositories : GenericRepositories<PromoCode>, IPromoCodeRepositories
    {
        private readonly ApplicationDbContext _context;

        public PromoCodeRepositories(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<PromoCode?> GetPromoCodeByCodeAsync(string code)
        {
            return await _context.PromoCodes
                .FirstOrDefaultAsync(p => p.Code == code);
        }

        public async Task<IEnumerable<PromoCode>> GetActivePromoCodesAsync()
        {
            var currentDate = DateTime.UtcNow;

            return await _context.PromoCodes
                .Where(p =>
                    p.IsActive &&
                    p.StartDate <= currentDate &&
                    p.ExpiryDate >= currentDate &&
                    (!p.UsageLimit.HasValue || p.UsedCount < p.UsageLimit.Value))
                .ToListAsync();
        }
    }
}