using MassTransit;

namespace catalog_api.Events;

[EntityName("product.created")]
public record ProductCreatedEvent(
    int Id,
    string Name,
    string? Description,
    decimal Price
);
