using BookSTore.APIO.Models;

namespace BookSTore.APIO.Repositories.IGenericRepositories
{
    public interface ICategoryRepository : IGenericRepositories<Category>
    {
        Task<Category?> GetCategoryWithBooksAsync(int categoryId);
        Task<IEnumerable<Category>> SearchCategoriesAsync(string searchTerm);
    }
}
