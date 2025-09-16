using Blog.Models;

namespace Classwork15_Blog.ViewModels
{
    public class IndexViewModel
    {
        public IEnumerable<Publication> Publications { get; set; }
        public List<Category> Categories { get; set; }
    }
}