namespace Api.Repository.Querys;

public class CustomerOrder
{
    public int CodigoCliente { get; set; }
    public int CodigoPedido { get; set; }
    public virtual List<Item> Itens { get; set; } = [];
}
public class Item
{
    public int Id { get; set; }
    public string Produto { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal Preco { get; set; }
    public virtual int CustomerOrderCodigoPedido { get; set; }
}