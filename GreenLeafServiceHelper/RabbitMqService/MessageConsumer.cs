using MassTransit;

namespace GreenLeafServiceHelper.RabbitMqService
{
    public class OrderConsumer : IConsumer<Order>
    {
        public async Task Consume(ConsumeContext<Order> context)
        {
            var data = context.Message;
            // message received.
        }
    }
    public class Order
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public int Qty { get; set; }
    }
}

