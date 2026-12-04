using BookSTore.APIO.Models;
using BookSTore.APIO.Repositories.IGenericRepositories;
using BookSTore.APIO.Services.IServices;

namespace BookSTore.APIO.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepositories _bookRepository;

        public BookService(IBookRepositories bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<IEnumerable<Book>> GetAllBooksAsync()
        {
            return await _bookRepository.GetAllAsync();
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await _bookRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Book>> GetBooksByAuthorAsync(int authorId)
        {
            return await _bookRepository.GetBooksByAuthorAsync(authorId);
        }

        public async Task<IEnumerable<Book>> GetBooksByCategoryAsync(int categoryId)
        {
            return await _bookRepository.GetBooksByCategoryAsync(categoryId);
        }

        public async Task<IEnumerable<Book>> SearchBooksAsync(string searchTerm)
        {
            return await _bookRepository.SearchBooksAsync(searchTerm);
        }

        public async Task<IEnumerable<Book>> GetFeaturedBooksAsync()
        {
            return await _bookRepository.GetFeaturedBooksAsync();
        }

        public async Task<IEnumerable<Book>> GetBestSellingBooksAsync()
        {
            return await _bookRepository.GetBestSellingBooksAsync();
        }

        public async Task AddBookAsync(Book book)
        {
            await _bookRepository.AddAsync(book);
            await _bookRepository.SaveChangesAsync();
        }

        public async Task UpdateBookAsync(Book book)
        {
            _bookRepository.UpdateAsync(book);
            await _bookRepository.SaveChangesAsync();
        }

        public async Task DeleteBookAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);

            if (book == null)
                throw new Exception("Book not found.");

            _bookRepository.DeleteAsync(book);
            await _bookRepository.SaveChangesAsync();
        }
    }
}