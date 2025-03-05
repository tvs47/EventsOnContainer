namespace EventCatalogApi.Domain
{
    public class Event
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Venue { get; set; }        
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public DateTime Date { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int LocationId { get; set; }       
        public int TypeId { get; set; }
        public virtual Location Location { get; set; }
        public virtual EventType Type { get; set; }
    }
}
