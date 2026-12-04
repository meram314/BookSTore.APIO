using BookSTore.APIO.Models;

namespace BookSTore.APIO.Services.IServices
{
    public interface IBookService
    {
        Task<IEnumerable<Book>> GetAllBooksAsync();

        Task<Book?> GetBookByIdAsync(int id);

        Task<IEnumerable<Book>> GetBooksByAuthorAsync(int authorId);

        Task<IEnumerable<Book>> GetBooksByCategoryAsync(int categoryId);

        Task<IEnumerable<Book>> SearchBooksAsync(string searchTerm);

        Task<IEnumerable<Book>> GetFeaturedBooksAsync();

        Task<IEnumerable<Book>> GetBestSellingBooksAsync();

        Task AddBookAsync(Book book);

        Task UpdateBookAsync(Book book);

        Task DeleteBookAsync(int id);
        
    }
}