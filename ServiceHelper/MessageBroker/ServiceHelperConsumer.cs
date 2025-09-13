using CommonService.MessageBroker;
using MassTransit;

namespace ServiceHelper.MessageBroker
{
    public class ServiceHelperConsumer : IConsumer<RabbitmqMessageTransferModel>
    {
        public async Task Consume(ConsumeContext<RabbitmqMessageTransferModel> context)
        {
            var data = context.Message;
            // message received.
        }
    }
}
