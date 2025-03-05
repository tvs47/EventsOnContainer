using EventCatalogApi.Domain;
using Microsoft.EntityFrameworkCore;

namespace EventCatalogApi.Data
{
    public static class EventSeed
    {
        public static void Seed(EventContext context)
        {
            context.Database.Migrate();

            if (!context.Locations.Any())
            {
                context.Locations.AddRange(GetLocations());
                context.SaveChanges();
            }
            if (!context.EventTypes.Any())
            {
                context.EventTypes.AddRange(GetEventTypes());
                context.SaveChanges();
            }
            if (!context.EventCatalog.Any())
            {
                context.EventCatalog.AddRange(GetEvents());
                context.SaveChanges();
            }
        }



        public static IEnumerable<EventType> GetEventTypes()
        {
            return new List<EventType>
            {
                new EventType { Category = "Theatre" },
                new EventType { Category = "Sport" },
                new EventType { Category = "Hobbies" },
                new EventType { Category = "Holidays" }
            };

        }

        public static IEnumerable<Location> GetLocations()
        {
            return new List<Location>
            {
                new Location { City = "Spokane", State = "Washington" },
                new Location { City = "Seattle", State = "Washington" },
                new Location { City = "Bellevue", State = "Washington"},
                new Location { City = "Tacoma", State = "Washington"}
            };
        }

        public static IEnumerable<Event> GetEvents()
        {
            return new List<Event>
            {
                new Event
                {
                    Name = "The Lion King",
                    Description = "A Broadway musical based on the Disney animated film.",
                    Venue = "Paramount Theatre",
                    Date = DateTime.Now.AddDays(30),
                    StartTime = DateTime.Now.AddDays(30).AddHours(19),
                    EndTime = DateTime.Now.AddDays(30).AddHours(22),
                    Price = 100.00M,
                    LocationId = 1,
                    TypeId = 1,
                    ImageUrl = "http://externalcatalogbaseurltobereplaced/api/pic/1"
                },
                 new Event
                {
                    Name = "Cirque De Soleil show, Kabooza",
                    Description = "Enjoy an evening of amazing acrobatic show",
                    Venue = "Marymoor Park",
                    Date = DateTime.Now.AddDays(30),
                    StartTime = DateTime.Now.AddDays(30).AddHours(19),
                    EndTime = DateTime.Now.AddDays(30).AddHours(22),
                    Price = 60.00M,
                    LocationId = 1,
                    TypeId = 1,
                     ImageUrl = "http://externalcatalogbaseurltobereplaced/api/pic/2"
                },


                new Event
                {
                    Name = "Seattle Sounders vs LA Galaxy",
                    Description = "Major League Soccer match.",
                    Venue = "Lumen Field",
                    Date = DateTime.Now.AddDays(60),
                    StartTime = DateTime.Now.AddDays(60).AddHours(19),
                    EndTime = DateTime.Now.AddDays(60).AddHours(21),
                    Price = 150.00M,
                    LocationId = 2,
                    TypeId = 2,
                     ImageUrl = "http://externalcatalogbaseurltobereplaced/api/pic/3"
                },

                 new Event
                {
                    Name = "Goals Fitness 5K Run",
                    Description = "Run through Sammamish River trail with other fitness enthusiasts",
                    Venue= "Lake Sammamish State Park",
                    Date = DateTime.Now.AddDays(60),
                    StartTime = DateTime.Now.AddDays(60).AddHours(19),
                    EndTime = DateTime.Now.AddDays(60).AddHours(21),
                    Price = 50.00M,
                    LocationId = 2,
                    TypeId = 2,
                     ImageUrl = "http://externalcatalogbaseurltobereplaced/api/pic/4"
                },


                 new Event
                {
                    Name = "Easter Egg Hunt",
                    Description = "Easter Egg hunt at Kelsey Creek farm",
                    Venue = "Kelsey Creek Farm",
                    Date = DateTime.Now.AddDays(30),
                    StartTime = DateTime.Now.AddDays(30).AddHours(19),
                    EndTime = DateTime.Now.AddDays(30).AddHours(22),
                    Price = 50.00M,
                    LocationId = 3,
                    TypeId = 4,
                    ImageUrl = "http://externalcatalogbaseurltobereplaced/api/pic/5"
                },


                 new Event
                {
                    Name = "LepreCon St.Patrick's Day celebration",
                    Description = "St.Patrick's day celbration at Pub Crawl Seattle",
                    Venue = "Pub Crawl Seattle",
                    Date = DateTime.Now.AddDays(30),
                    StartTime = DateTime.Now.AddDays(30).AddHours(19),
                    EndTime = DateTime.Now.AddDays(30).AddHours(22),
                    Price = 100.00M,
                    LocationId = 3,
                    TypeId = 4,
                    ImageUrl = "http://externalcatalogbaseurltobereplaced/api/pic/6"
                },


                new Event
                {
                    Name = "Quilting classes",
                    Description = "Come and enjoy a quilting class at Ben and Franklin",
                    Venue = "Ben and Franklin craft Store",
                    Date = DateTime.Now.AddDays(60),
                    StartTime = DateTime.Now.AddDays(60).AddHours(19),
                    EndTime = DateTime.Now.AddDays(60).AddHours(21),
                    Price = 100.00M,
                    LocationId = 4,
                    TypeId = 3,
                    ImageUrl = "http://externalcatalogbaseurltobereplaced/api/pic/7"
                },

                  new Event
                {
                    Name = "Epoxy Resin Art Class",
                    Description = "Create an Ocean Inspired Serving Tray",
                    Venue = "Creators Club",
                    Date = DateTime.Now.AddDays(60),
                    StartTime = DateTime.Now.AddDays(60).AddHours(19),
                    EndTime = DateTime.Now.AddDays(60).AddHours(21),
                    Price = 80.00M,
                    LocationId = 4,
                    TypeId = 3,
                    ImageUrl = "http://externalcatalogbaseurltobereplaced/api/pic/8"
                }

            };
        }
    }
}
