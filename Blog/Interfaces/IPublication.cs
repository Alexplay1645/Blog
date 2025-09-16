using Blog.Models;
using Classwork15_Blog.Models.Pages;

namespace Blog.Interfaces
{
    public interface IPublication
    {
        Task<IEnumerable<Publication>> GetAllPublicationsAsync();
        Task<IEnumerable<Publication>> GetAllPublicationsWithCategoriesAsync();
        Task<PagedList<Publication>> GetAllPublicationsByCategoryWithCategories(QueryOptions options, string id);
        Task<IEnumerable<Publication>> GetFourRandomPublicationsAsync(string id);
        Task<Publication> GetPublicationAsync(string id);
        Task<Publication> GetPublicationWithCategoriesAsync(string id);


        Task UpdateViewsAsync(string id);


        Task AddPublicationAsync(Publication publication);
        Task UpdatePublicationAsync(Publication publication);
        Task DeletePublicationAsync(Publication publication);
        PagedList<Publication> GetAllPublicationsWithCategories(QueryOptions? options);
    }
}
