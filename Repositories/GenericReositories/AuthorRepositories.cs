using BookSTore.APIO.Data;
using BookSTore.APIO.Models;
using BookSTore.APIO.Repositories.GenericRepositories;
using BookSTore.APIO.Repositories.IGenericRepositories;
using Microsoft.EntityFrameworkCore;

namespace BookSTore.APIO.Repositories.GenericReositories
{
    public class AuthorRepositories : GenericRepositories<Author>, IAuthorRepositories 
    {
        private readonly ApplicationDbContext _context;

        public AuthorRepositories(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }


       public async Task<Author?> GetAuthorWithBooksAsync(int authorId)
        {
            return await _context.Authors
                .Include(a => a.Books)
                .FirstOrDefaultAsync(a => a.AuthorId == authorId);
        }

       public async Task<IEnumerable<Author>> SearchAuthorsAsync(string searchTerm)
        {
            return await _context.Authors
            
                .Where(a => a.AuthorName.Contains(searchTerm))
                .ToListAsync();
        }
        
    }
}
