namespace AtividadePraticaIV.Models;

public class Carrinho
{
    public List<ItemPedido> Itens =
        new();

    public void Adicionar(
        Produto produto,
        int qtd
    )
    {
        Itens.Add(
            new ItemPedido(
                produto,
                qtd
            )
        );
    }

    public decimal Total()
    {
        return Itens.Sum(
            x => x.Total
        );
    }
}