namespace WebMVC.Infrastructure
{
    public class APIPaths
    {
        public static class EventPaths
        {
            public static string GetLocations(string baseUri)
            {
                return $"{baseUri}/Locations";
            }
            public static string GetEventTypes(string baseUri)
            {
                return $"{baseUri}/EventTypes";
            }
            public static string GetAllEventItems(string baseUri,
                int pageIndex, int pageSize, int? location, int? type)
            {
                var preUri = string.Empty;
                var filterQs = string.Empty;
                if (location.HasValue)
                {
                    filterQs = $"locationId={location.Value}";
                }
                if (type.HasValue)
                {
                    filterQs = (filterQs == string.Empty) ?
                        $"typeId={type.Value}" :
                        $"{filterQs}&typeId={type.Value}";
                }
                if (string.IsNullOrEmpty(filterQs))
                {
                    preUri = $"{baseUri}/items?pageIndex={pageIndex}&pageSize={pageSize}";
                }
                else
                {
                    preUri = $"{baseUri}/items/filter?pageIndex={pageIndex}&pageSize={pageSize}&{filterQs}";
                }
                return preUri;
            }
           
        }

        public static class Auth
        {
            public static string Register(string baseUri)
            {
                return $"{baseUri}/register";
            }
            public static string Login(string baseUri)
            {
                return $"{baseUri}/login";
            }
            public static string AssignRole(string baseUri)
            {
                return $"{baseUri}/AssignRole";
            }
        }

        public static class Basket
        {
            public static string GetBasket(string baseUri, string basketId)
            {
                return $"{baseUri}/{basketId}";
            }

            public static string UpdateBasket(string baseUri)
            {
                return baseUri;
            }

            public static string CleanBasket(string baseUri, string basketId)
            {
                return $"{baseUri}/{basketId}";
            }
        }

        public static class Order
        {
            public static string GetOrder(string baseUri, string orderId)
            {
                return $"{baseUri}/{orderId}";
            }

            public static string AddNewOrder(string baseUri)
            {
                return $"{baseUri}/new";
            }
        }
    }
}
