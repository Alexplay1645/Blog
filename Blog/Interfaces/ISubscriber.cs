using Classwork15_Blog.Models;

namespace Classwork15_Blog.Interfaces
{
    public interface ISubscriber
    {
        Task Subscribe(Subscriber subscriber);
        Task<bool> IsSubscribe(string email);
    }

}
