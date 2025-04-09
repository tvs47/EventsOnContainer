using Microsoft.AspNetCore.Mvc.Rendering;
using WebMVC.Models.EventModels;

namespace WebMVC.Services
{
    public interface IEventService
    {
            Task<IEnumerable<SelectListItem>> GetLocationsAsync();
            Task<IEnumerable<SelectListItem>> GetTypesAsync();
            Task<PaginatedEventViewModel> GetEventItemsAsync(int page, int size, int? brand, int? type);

    }
}
