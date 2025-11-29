namespace api_create_evente.Application.Model;

public record CreateEventModel
(
int CodigoPedido,
int CodigoCliente,
 List<ItemModel> Itens
);


public record ItemModel
(
    string Produto,
    int Quantidade,
    decimal Preco
);