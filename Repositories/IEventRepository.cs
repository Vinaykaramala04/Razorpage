using Razorpageexample.Models;

namespace Razorpageexample.Repositories
{
    public interface IEventRepository
    {
        Task<IEnumerable<Event>> GetAllAsync();
        Task<Event> GetByIdAsync(int id);
    }
}
