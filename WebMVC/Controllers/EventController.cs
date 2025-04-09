using Microsoft.AspNetCore.Mvc;
using WebMVC.Services;
using WebMVC.ViewModels;
using WebMVC.Models.EventModels;

namespace WebMVC.Controllers
{
    public class EventController : Controller
    {  

        private readonly IEventService _service;

        public EventController(IEventService service)
        {
            _service = service;
        }
        public async Task<IActionResult> Index(
            int? page, int? locationFilterApplied, int? typesFilterApplied)
        {
            var itemsOnPage = 5;

            var events = await _service.GetEventItemsAsync(page ?? 0, itemsOnPage, locationFilterApplied, typesFilterApplied);

            var vm = new EventIndexViewModel
            {
                Locations = await _service.GetLocationsAsync(),
                Types = await _service.GetTypesAsync(),

                // Check if events is null before accessing its properties
                Items = events?.EventItems ?? new List<EventItem>(),  // If events is null, assign an empty list to Items

                PaginationInfo = events != null ? new PaginationInfo
                {
                    ActualPage = events.PageIndex,
                    TotalItems = events.Count,
                    ItemsPerPage = events.PageSize,
                    TotalPages = (int)Math.Ceiling((decimal)events.Count / itemsOnPage)
                } : null,  // If events is null, set PaginationInfo to null (or handle as needed)

                LocationFilterApplied = locationFilterApplied,
                TypesFilterApplied = typesFilterApplied
            };

            return View(vm);
        }
    }
}

