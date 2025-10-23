namespace Razorpageexample.Models
{
    public class Event
    {
        public int EventId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime EventDateTime { get; set; }
        public string? Image { get; set; }
        public int? CategoryId { get; set; }
    }
}
