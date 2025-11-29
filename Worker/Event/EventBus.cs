using MassTransit;
using Worker.Message;
using Worker.Repository.Customer;
using Worker.Repository.Customer.Commands;

namespace Worker.Event;

public class EventBus(ILogger<EventBus> _logger, ICustomerOrderRepository repository) : IConsumer<MessageModel>
{
    public async Task Consume(ConsumeContext<MessageModel> context)
    {
        CancellationToken cancellation = new();

        MessageModel message = context.Message;

        if (message is null)
        {
            _logger.LogWarning("Received a null message in the queue.");
            return;
        }

        CustomerOrder command = CustomerOrder.CreateCommand(message);

         await repository.CreateOrder(command, cancellation);
    }
}
