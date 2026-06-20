using AtividadePraticaIV.Pagamentos;
using AtividadePraticaIV.Entregas;

namespace AtividadePraticaIV.Models;

public class Pedido
{
    public Cliente Cliente
    {
        get;
    }

    public Carrinho Carrinho
    {
        get;
    }

    public Pagamento Pagamento
    {
        get;
    }

    public Entrega Entrega
    {
        get;
    }

    public StatusPedido Status
    {
        get;
        private set;
    }

    public Pedido(
        Cliente cliente,
        Carrinho carrinho,
        Pagamento pagamento,
        Entrega entrega
    )
    {
        Cliente = cliente;

        Carrinho = carrinho;

        Pagamento = pagamento;

        Entrega = entrega;

        Status =
            StatusPedido
            .AguardandoPagamento;
    }

    public void Finalizar()
    {
        Console.Clear();

        Console.WriteLine(
            "===== PEDIDO =====\n"
        );

        foreach (
            var item
            in Carrinho.Itens
        )
        {
            Console.WriteLine(
                $"{item.Produto.Nome}"
            );

            Console.WriteLine(
                $"Qtd: {item.Quantidade}"
            );

            Console.WriteLine(
                $"Subtotal: R${item.Total}"
            );

            Console.WriteLine();
        }

        decimal total =
            Carrinho.Total()
            +
            Entrega.Frete();

        Console.WriteLine(
            $"Frete: R${Entrega.Frete()}"
        );

        Console.WriteLine(
            $"Prazo: {Entrega.Prazo()} dias"
        );

        Console.WriteLine(
            $"TOTAL: R${total}"
        );

        Console.WriteLine();

        bool pago =
            Pagamento
            .Processar(
                total
            );

        if (!pago)
        {
            Console.WriteLine(
                "Pagamento recusado."
            );

            return;
        }

        Status =
            StatusPedido
            .PagamentoConcluido;

        Console.WriteLine();

        Console.WriteLine(
            "Pagamento concluído"
        );

        Status =
            StatusPedido
            .Finalizado;

        Console.WriteLine(
            "Pedido finalizado"
        );
    }
}
