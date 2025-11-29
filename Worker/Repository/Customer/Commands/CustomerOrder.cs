using System.ComponentModel.DataAnnotations;
using Worker.Message;

namespace Worker.Repository.Customer.Commands;

public class CustomerOrder
{
    public static CustomerOrder CreateCommand(MessageModel message)
    {
        if (message is null)
        {
            return new();
        }

        return new()
        {
            CodigoCliente = message.CodigoCliente,
            CodigoPedido = message.CodigoPedido,
            Itens = CreateItens(message.Itens)
        };
    }

    private static List<Item> CreateItens(List<Message.Item> itens)
    {
        List<Item> result = [];
        foreach (var item in itens)
        {
            result.Add(new()
            {
                Produto = item.Produto,
                Preco = item.Preco,
                Quantidade = item.Quantidade
            });
        }

        return result;
    }

    [Key]
    public int CodigoPedido { get; set; }
    public int CodigoCliente { get; set; }
    public List<Item> Itens { get; set; } = [];
}

public class Item
{
    public int Id { get; set; }
    public string Produto { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal Preco { get; set; }
}