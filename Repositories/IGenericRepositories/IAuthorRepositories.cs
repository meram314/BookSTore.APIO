using BookSTore.APIO.Models;


namespace BookSTore.APIO.Repositories.IGenericRepositories
{
    public interface IAuthorRepositories : IGenericRepositories<Author>
    {
        Task<Author?> GetAuthorWithBooksAsync(int authorId);
        Task<IEnumerable<Author>> SearchAuthorsAsync(string searchTerm);
    }
}