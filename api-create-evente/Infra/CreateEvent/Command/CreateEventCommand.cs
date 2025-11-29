using api_create_evente.Application.Model;
using MassTransit;

namespace api_create_evente.Infra.CreateEvent.Command;

[EntityName("Worker.Message:MessageModel")]
public record CreateEventCommand
(
    int CodigoPedido,
    int CodigoCliente,
    List<Item> Itens
)
{
    internal static CreateEventCommand Create(CreateEventModel model)
    {
        if (model is null)
        {
            return null;
        }

        return new
        (
            model.CodigoPedido,
            model.CodigoCliente,
            [.. model.Itens.Select(item => new Item(item.Produto, item.Quantidade, item.Preco))]
        );
    }
};

public record Item
(
    string Produto,
    int Quantidade,
    decimal Preco
);
