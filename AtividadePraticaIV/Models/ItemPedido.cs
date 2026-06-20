namespace AtividadePraticaIV.Models;

public class ItemPedido
{
    public Produto Produto { get; set; }

    public int Quantidade { get; set; }

    public decimal Total =>
        Produto.Preco * Quantidade;

    public ItemPedido(
        Produto produto,
        int quantidade
    )
    {
        Produto = produto;
        Quantidade = quantidade;
    }
}