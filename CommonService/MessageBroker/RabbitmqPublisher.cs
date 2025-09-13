using CommonService.MessageBroker;
using MassTransit;

namespace Common.MessageBroker
{
    public class RabbitmqPublisher
    {
        public RabbitmqPublisher(IBusControl bus)
        {
            _bus = bus;
        }

        public IBusControl _bus { get; }

        public async void PublishData(string queueName, string data)
        {
            RabbitmqMessageTransferModel model = new RabbitmqMessageTransferModel();
            model.Id = Guid.NewGuid().ToString();
            model.Message = data;
            model.RoutingKey = "test";
            Uri uri = new Uri("rabbitmq://localhost/" + queueName);

            var endPoint = await _bus.GetSendEndpoint(uri);
            await endPoint.Send(model);
        }        
    }
}
