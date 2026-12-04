using BookSTore.APIO.Data;
using BookSTore.APIO.Models;
using BookSTore.APIO.Repositories.IGenericRepositories;
using Microsoft.EntityFrameworkCore;

namespace BookSTore.APIO.Repositories.GenericRepositories
{
    public class CategoryRepositories : GenericRepositories<Category> , ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepositories(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

       public async Task<Category?> GetCategoryWithBooksAsync(int categoryId)
        {
            return await _context.Categories
                .Include(c => c.Bookks)
            .FirstOrDefaultAsync(c => c.CategoryId == categoryId);
        }
       public async Task<IEnumerable<Category>> SearchCategoriesAsync(string searchTerm)
        {
            return await _context.Categories
                .Where(c => c.CategoryId.ToString().Contains(searchTerm))
                .ToListAsync();
        }
    }
}
