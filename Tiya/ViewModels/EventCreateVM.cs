using Microsoft.AspNetCore.Mvc.Rendering;

namespace Tiya.ViewModels
{
    public class EventCreateVM
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime EventDate { get; set; }
        public string Location { get; set; }
        public decimal TicketPrice { get; set; }
        public string ImagePath { get; set; }

        public int CategoryId { get; set; }

        public SelectList? Categories { get; set; }
        
        public IFormFile ImageFile { get; set; }


    }
}
