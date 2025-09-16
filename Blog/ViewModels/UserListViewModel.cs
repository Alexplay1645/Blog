using Classwork15_Blog.Models.Pages;
using Microsoft.AspNetCore.Identity;

namespace Blog.ViewModels
{
    public class UserListViewModel
    {
        public PagedList<IdentityUser> Users { get; set; }
        public QueryOptions Options { get; set; }
    }
}
