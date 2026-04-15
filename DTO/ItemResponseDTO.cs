using WebAPIProjectWithSecurity.Models;

namespace WebAPIProjectWithSecurity.DTO
{
    public class ItemResponseDTO
    {
        public string Name { get; set; }
        public int Id { get; set; }
        public DateTime WhenAdded { get; set;} 
    }
}
