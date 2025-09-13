using MassTransit;

namespace HumanResource.MessageBroker
{
    public class HumanResourcePublisher
    {
        public HumanResourcePublisher(IBusControl bus)
        {
            _bus = bus;
        }

        public IBusControl _bus { get; }

        public async void PublishData(string queueName, string data)
        {
            Uri uri = new Uri("rabbitmq://localhost/" + queueName);

            var endPoint = await _bus.GetSendEndpoint(uri);
            await endPoint.Send(data);
        }        
    }
}
