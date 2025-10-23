using Microsoft.AspNetCore.Mvc.RazorPages;
using Razorpageexample.Models;
using Razorpageexample.Repositories;

namespace Razorpageexample.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IEventRepository _eventRepository;

        public IndexModel(IEventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }

        public IEnumerable<Event> Events { get; set; } = new List<Event>();

        public async Task OnGetAsync()
        {
            Events = await _eventRepository.GetAllAsync();
        }
    }
}
