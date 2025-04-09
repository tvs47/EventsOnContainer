using Microsoft.AspNetCore.Mvc.Rendering;
using WebMVC.Models.EventModels;

namespace WebMVC.ViewModels
{
    public class EventIndexViewModel
    {
        public IEnumerable<SelectListItem> Locations { get; set; }
        public IEnumerable<SelectListItem> Types { get; set; }
        public IEnumerable<EventItem> Items { get; set; }
        public PaginationInfo PaginationInfo { get; set; }

        public int? LocationFilterApplied { get; set; }
        public int? TypesFilterApplied { get; set; }
    }
}
