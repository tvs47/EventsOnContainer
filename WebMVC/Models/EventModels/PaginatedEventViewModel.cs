namespace WebMVC.Models.EventModels
{
    public class PaginatedEventViewModel
    {
            public int PageIndex { get; set; }
            public int PageSize { get; set; }
            public long Count { get; set; }

            public required IEnumerable<EventItem> EventItems { get; set; }
    }
}
