using CommonService.MessageBroker;
using MassTransit;

namespace Common.MessageBroker
{
    public class RabbitmqConsumer : IConsumer<RabbitmqMessageTransferModel>
    {
        public async Task Consume(ConsumeContext<RabbitmqMessageTransferModel> context)
        {
            //RabbitmqPublisher rabbitmqPublisher = new RabbitmqPublisher();            
            //rabbitmqPublisher.PublishData("userInfo", )
            var data = context.Message;
            // message received.
        }
    }
}
