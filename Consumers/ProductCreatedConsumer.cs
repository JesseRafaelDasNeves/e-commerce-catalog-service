using catalog_api.Events;
using MassTransit;

namespace catalog_api.Consumers;

public class ProductCreatedConsumer(ILogger<ProductCreatedConsumer> logger) : IConsumer<ProductCreatedEvent>
{
    private readonly ILogger<ProductCreatedConsumer> _logger = logger;

    public Task Consume(ConsumeContext<ProductCreatedEvent> context)
    {
        var message = context.Message;
        _logger.LogInformation("Produto Recebido da Fila: [ID: {Id}, Nome: {Name}, Preço: {Price}]",
            message.Id, message.Name, message.Price);

        return Task.CompletedTask;
    }
}
