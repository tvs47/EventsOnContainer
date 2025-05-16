using MassTransit;

namespace Common.Messaging
{
    public class OrderCompletedEvent
    {
        public string buyerid { get; set; }
        public OrderCompletedEvent(string buyerid)
        {
            buyerid = buyerid;
        }
    }
}
