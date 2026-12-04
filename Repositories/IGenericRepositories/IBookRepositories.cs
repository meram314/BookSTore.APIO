using BookSTore.APIO.Models;

namespace BookSTore.APIO.Repositories.IGenericRepositories
{
    public interface IBookRepositories : IGenericRepositories<Book> 
    {
        Task<IEnumerable<Book>> GetBooksByAuthorAsync(int authorId);
        Task<IEnumerable<Book>> GetBooksByCategoryAsync(int categoryId);

        Task<IEnumerable<Book>> SearchBooksAsync(string searchTerm);

        Task<IEnumerable<Book>> GetFeaturedBooksAsync();

        Task<IEnumerable<Book>> GetBestSellingBooksAsync();
    }
}
