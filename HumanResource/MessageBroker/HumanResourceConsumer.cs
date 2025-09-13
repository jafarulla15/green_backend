using CommonService.MessageBroker;
using MassTransit;

namespace HumanResource.MessageBroker
{
    public class HumanResourceConsumer : IConsumer<RabbitmqMessageTransferModel>
    {
        public async Task Consume(ConsumeContext<RabbitmqMessageTransferModel> context)
        {
            var data = context.Message;
            // message received.
        }
    }
}
