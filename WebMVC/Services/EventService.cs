using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using WebMVC.Infrastructure;
using WebMVC.Models.EventModels;

namespace WebMVC.Services
{
    public class EventService : IEventService
    {
        private readonly string _baseUrl;
        private readonly IHttpClient _httpClient;

        public EventService(IConfiguration config, IHttpClient client)
        {
            _baseUrl = $"{config["CatalogUrl"]}/api/Events";
            _httpClient = client;
        }
        public async Task<IEnumerable<SelectListItem>> GetLocationsAsync()
        {
            var brandUri = APIPaths.EventPaths.GetLocations(_baseUrl);
            var dataString = await _httpClient.GetAsync(brandUri);
            var items = new List<SelectListItem>
            {
                new SelectListItem
                {
                    Value = null,
                    Text = "All",
                    Selected = true
                }
            };

            var locations = JArray.Parse(dataString);
            foreach (var item in locations)
            {
                items.Add(new SelectListItem
                {
                    Value = item.Value<string>("id"),
                    Text = item.Value<string>("city")
                });
            }
            return items;
        }

        public async Task<PaginatedEventViewModel> GetEventItemsAsync(int page, int size, int? brand, int? type)
        {
            var eventItemsUri = APIPaths.EventPaths.GetAllEventItems(_baseUrl,
                page, size, brand, type);
            var dataString = await _httpClient.GetAsync(eventItemsUri);
            var events = JsonConvert.DeserializeObject<PaginatedEventViewModel>(dataString);
            return events;
        }

        public async Task<IEnumerable<SelectListItem>> GetTypesAsync()
        {
            var typeUri = APIPaths.EventPaths.GetEventTypes(_baseUrl);
            var dataString = await _httpClient.GetAsync(typeUri);
            var items = new List<SelectListItem>
            {
                new SelectListItem
                {
                    Value = null,
                    Text = "All",
                    Selected = true
                }
            };

            var types = JArray.Parse(dataString);
            foreach (var item in types)
            {
                items.Add(new SelectListItem
                {
                    Value = item.Value<string>("id"),
                    Text = item.Value<string>("category")
                });
            }
            return items;
        }
    
    }
}
