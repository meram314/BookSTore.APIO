using BookSTore.APIO.Data;
using BookSTore.APIO.Models;
using BookSTore.APIO.Repositories.GenericRepositories;
using BookSTore.APIO.Repositories.IGenericRepositories;
using Microsoft.EntityFrameworkCore;

namespace BookSTore.APIO.Repositories.GenericReositories
{
    public class BookRepositories : GenericRepositories<Book>, IBookRepositories
    {
        private readonly ApplicationDbContext _context;

        public BookRepositories(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> GetBooksByAuthorAsync(int authorId)
        {
            return await _context.Books
                .Where(b => b.AuthorId == authorId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Book>> GetBooksByCategoryAsync(int categoryId)
        {
            return await _context.Books  
                .Where(b => b.CategoryId == categoryId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Book>> SearchBooksAsync(string searchTerm)
        {
            return await _context.Books
                .Where(b => b.BookName.Contains(searchTerm))
                .ToListAsync();
        }

        public async Task<IEnumerable<Book>> GetFeaturedBooksAsync()
        {
            return await _context.Books
                .Where(b => b.IsRecommended)
                .ToListAsync();
        }

        public async Task<IEnumerable<Book>> GetBestSellingBooksAsync()
        {
            return await _context.Books
                .Where(b => b.IsBestSeller)
                .ToListAsync();
        }
    }
}