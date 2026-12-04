using BookSTore.APIO.Models;

namespace BookSTore.APIO.Service.IServices
{
    public interface IAuthorService 
    {
        Task<IEnumerable<Author>> GetAllAuthorsAsync();

        Task<Author?> GetAuthorByIdAsync(int id);

        Task AddAuthorAsync(Author author);

        Task UpdateAuthorAsync(Author author);

        Task DeleteAuthorAsync(int id);
      
    }
}
