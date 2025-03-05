using EventCatalogApi.Data;
using EventCatalogApi.Domain;
using EventCatalogApi.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventCatalogApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {

        private readonly EventContext _context;
        private readonly IConfiguration _config;

        public EventsController(EventContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

     


        [HttpGet("[action]")]
        public async Task<IActionResult> EventTypes()
        {
           var types = await _context.EventTypes.ToListAsync();
            return Ok(types);
        }


        [HttpGet("[action]")]
        public async Task<IActionResult> Locations()
        {
            var locations = await _context.Locations.ToListAsync();
            return Ok(locations);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> Items(
            [FromQuery] int pageIndex = 0,
            [FromQuery] int pageSize = 5)
        {
            var items = await _context.EventCatalog
                              .OrderByDescending(e => e.Date)
                              .Skip(pageSize * pageIndex)
                              .Take(pageSize)
                              .ToListAsync();
            
            var Count = _context.EventCatalog.Count();

            var events = ChangePictureExternalUrl(items);
 
            var paginatedItems = new PaginatedItemsViewModel
            {
                PageSize = pageSize,
                PageIndex = pageIndex,
                Count = Count,
                EventItems = events
            };
            return Ok(paginatedItems);

        }

        [HttpGet("[action]/filter")]
        public async Task<IActionResult> Items(
           [FromQuery] int? locationId,
           [FromQuery] int? typeId,
           [FromQuery] int pageIndex = 0,
           [FromQuery] int pageSize = 5
          )
        {
            var query = (IQueryable<Event>)_context.EventCatalog;

            if (typeId.HasValue)
            {
                query = query.Where(c =>
                c.TypeId == typeId.Value);  
            }

            if (locationId.HasValue)
            {
                query = query.Where(c =>
                c.LocationId == locationId.Value);
            }

            var itemsCount = query.LongCountAsync();

            var items = await query
                        .OrderBy(c => c.Name)
                        .Skip(pageIndex * pageSize)
                        .Take(pageSize)
                        .ToListAsync();
            
            var events = ChangePictureExternalUrl(items);

            var paginatedItems = new PaginatedItemsViewModel
            {
                PageIndex = pageIndex,
                PageSize = items.Count,
                Count = itemsCount.Result,
                EventItems = events
            };

            return Ok(paginatedItems);

        }

        private IEnumerable<Event> ChangePictureExternalUrl(List<Event> items)
        {
        
            items.ForEach(item => item.ImageUrl = item.ImageUrl.Replace(
                "http://externalcatalogbaseurltobereplaced",
                _config["ExternalBaseUrl"]));

            return items;
        }
    }
}
