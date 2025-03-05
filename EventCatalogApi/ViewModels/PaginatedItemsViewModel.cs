using EventCatalogApi.Domain;

namespace EventCatalogApi.ViewModels
{
    public class PaginatedItemsViewModel
    {
        public int PageSize { get; set; }
        public int PageIndex { get; set; }
        public long Count { get; set; }
        public IEnumerable<Event> EventItems { get; set; }

    }
}
