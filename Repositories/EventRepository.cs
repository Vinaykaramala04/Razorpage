using System.Data.SqlClient;
using Razorpageexample.Models;

namespace Razorpageexample.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly string _connectionString;

        public EventRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // Fetch all events
        public async Task<IEnumerable<Event>> GetAllAsync()
        {
            var events = new List<Event>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT EventId, Name, Location, EventDateTime, Image, CategoryId FROM Events";
                SqlCommand cmd = new SqlCommand(query, conn);

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        events.Add(new Event
                        {
                            EventId = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Location = reader.GetString(2),
                            EventDateTime = reader.GetDateTime(3),
                            Image = reader.IsDBNull(4) ? null : reader.GetString(4),
                            CategoryId = reader.IsDBNull(5) ? null : reader.GetInt32(5)
                        });
                    }
                }
            }
            return events;
        }

        // Fetch event by ID
        public async Task<Event> GetByIdAsync(int id)
        {
            Event? evt = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT EventId, Name, Location, EventDateTime, Image, CategoryId FROM Events WHERE EventId = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        evt = new Event
                        {
                            EventId = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Location = reader.GetString(2),
                            EventDateTime = reader.GetDateTime(3),
                            Image = reader.IsDBNull(4) ? null : reader.GetString(4),
                            CategoryId = reader.IsDBNull(5) ? null : reader.GetInt32(5)
                        };
                    }
                }
            }
            return evt!;
        }
    }
}
