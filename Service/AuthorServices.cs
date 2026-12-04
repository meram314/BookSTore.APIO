using BookSTore.APIO.Models;
using BookSTore.APIO.Repositories.IGenericRepositories;
using BookSTore.APIO.Service.IServices;
using BookSTore.APIO.Services.IServices;

namespace BookSTore.APIO.Services
{
    public class AuthorServices : IAuthorService
    {
        private readonly IAuthorRepositories _authorRepository;

        public AuthorServices(IAuthorRepositories authorRepository)
        {
            _authorRepository = authorRepository;
        }

        public async Task<IEnumerable<Author>> GetAllAuthorsAsync()
        {
            return await _authorRepository.GetAllAsync();
        }

        public async Task<Author?> GetAuthorByIdAsync(int id)
        {
            return await _authorRepository.GetByIdAsync(id);
        }

        public async Task AddAuthorAsync(Author author)
        {
            await _authorRepository.AddAsync(author);
            await _authorRepository.SaveChangesAsync();
        }

        public async Task UpdateAuthorAsync(Author author)
        {
            _authorRepository.UpdateAsync(author);
            await _authorRepository.SaveChangesAsync();
        }

        public async Task DeleteAuthorAsync(int id)
        {
            var author = await _authorRepository.GetByIdAsync(id);

            if (author == null)
                throw new Exception("Author not found.");

            _authorRepository.DeleteAsync(author);
            await _authorRepository.SaveChangesAsync();
        }
    }
}