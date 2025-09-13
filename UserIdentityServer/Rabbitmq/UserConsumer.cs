using MassTransit;
using UserIdentityServer.Models;

namespace HumanResource.Rabbitmq
{
    public class UserConsumer : IConsumer<List<User>>
    {
        public async Task Consume(ConsumeContext<List<User>> context)
        {
            var data = context.Message;
        }
    }
}
