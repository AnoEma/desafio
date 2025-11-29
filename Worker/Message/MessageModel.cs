namespace Worker.Message;

public class MessageModel
{
    public int CodigoPedido { get; set; }
    public int CodigoCliente { get; set; }
    public List<Item> Itens { get; set; } = [];
}

public class Item
{
    public string Produto { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal Preco { get; set; }
}