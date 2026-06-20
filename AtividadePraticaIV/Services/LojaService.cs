using AtividadePraticaIV.Models;
using AtividadePraticaIV.Pagamentos;
using AtividadePraticaIV.Entregas;

namespace AtividadePraticaIV.Services;

public class LojaService
{
    private Cliente? cliente;

    private Carrinho carrinho = new();

    private Pagamento? pagamento;

    private Entrega? entrega;

    private List<Produto> produtos =
    [
        new Produto("Mouse",120),
        new Produto("Teclado",250),
        new Produto("Monitor",900),
        new Produto("Headset",350)
    ];

    public void Iniciar()
    {
        bool rodando = true;

        while (rodando)
        {
            Console.Clear();

            Console.WriteLine("===== ECOMMERCE =====");
            Console.WriteLine("1 - Cadastrar Cliente");
            Console.WriteLine("2 - Ver Produtos");
            Console.WriteLine("3 - Adicionar ao Carrinho");
            Console.WriteLine("4 - Ver Carrinho");
            Console.WriteLine("5 - Escolher Pagamento");
            Console.WriteLine("6 - Escolher Entrega");
            Console.WriteLine("7 - Finalizar Pedido");
            Console.WriteLine("0 - Sair");

            Console.Write("\nEscolha: ");

            string op =
                Console.ReadLine()
                ??
                "";

            switch (op)
            {
                case "1":
                    Cadastro();
                    break;

                case "2":
                    Produtos();
                    break;

                case "3":
                    Comprar();
                    break;

                case "4":
                    MostrarCarrinho();
                    break;

                case "5":
                    SelecionarPagamento();
                    break;

                case "6":
                    SelecionarEntrega();
                    break;

                case "7":
                    Finalizar();
                    break;

                case "0":
                    rodando = false;
                    break;
            }
        }
    }

    private void Cadastro()
    {
        Console.Clear();

        if (cliente != null)
        {
            Console.WriteLine(
                "Cliente já cadastrado."
            );

            Console.WriteLine();

            Console.WriteLine(
                $"Cliente atual: {cliente.Nome}"
            );

            Console.WriteLine();

            Console.WriteLine(
                "Para trocar cliente reinicie o sistema."
            );

            Console.ReadKey();

            return;
        }

        Console.Write(
            "Digite o nome: "
        );

        string nome =
            Console.ReadLine()
            ??
            "";

        if (
            string.IsNullOrWhiteSpace(
                nome
            )
        )
        {
            Console.WriteLine(
                "Nome inválido."
            );

            Console.ReadKey();

            return;
        }

        cliente =
            new Cliente(
                nome
            );

        Console.WriteLine();

        Console.WriteLine(
            $"Cliente {nome} cadastrado!"
        );

        Console.WriteLine();

        Console.WriteLine(
            "Pressione qualquer tecla para voltar ao menu principal..."
        );

        Console.ReadKey();
    }



    private void Produtos(
        bool pausar = true
    )
    {
        Console.Clear();

        Console.WriteLine(
            "===== PRODUTOS =====\n"
        );

        for (
            int i = 0;
            i < produtos.Count;
            i++
        )
        {
            Console.WriteLine(
                $"{i + 1} - {produtos[i].Nome} - R${produtos[i].Preco}"
            );
        }

        if (pausar)
        {
            Console.WriteLine(
                "\nPressione qualquer tecla..."
            );

            Console.ReadKey();
        }
    }

    private void Comprar()
    {
        while (true)
        {
            Console.Clear();

            Produtos(false);

            Console.Write(
                "\nProduto: "
            );

            if (
                !int.TryParse(
                    Console.ReadLine(),
                    out int indice
                )
            )
            {
                return;
            }

            if (
                indice < 1
                ||
                indice > produtos.Count
            )
            {
                continue;
            }

            Console.Write(
                "Quantidade: "
            );

            if (
                !int.TryParse(
                    Console.ReadLine(),
                    out int qtd
                )
            )
            {
                continue;
            }

            carrinho.Adicionar(
                produtos[
                    indice - 1
                ],
                qtd
            );

            Console.WriteLine();

            Console.WriteLine(
                "Produto adicionado!"
            );

            Console.WriteLine(
                $"Itens no carrinho: {carrinho.Itens.Count}"
            );

            Console.WriteLine();

            Console.WriteLine(
                "1 - Adicionar mais"
            );

            Console.WriteLine(
                "2 - Ver carrinho"
            );

            Console.WriteLine(
                "0 - Menu principal"
            );

            string op =
                Console.ReadLine()
                ??
                "0";

            if (op == "2")
            {
                bool continuar =
                    MostrarCarrinho();

                if (!continuar)
                {
                    return;
                }

                continue;
            }

            if (
                op
                ==
                "0"
            )
            {
                return;
            }
        }
    }

    private bool MostrarCarrinho()
    {
        Console.Clear();

        Console.WriteLine(
            "===== CARRINHO =====\n"
        );

        if (
            !carrinho.Itens.Any()
        )
        {
            Console.WriteLine(
                "Carrinho vazio."
            );

            Console.WriteLine();

            Console.WriteLine(
                "Pressione qualquer tecla para voltar..."
            );

            Console.ReadKey();

            return false;
        }

        foreach (
            var item
            in carrinho.Itens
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

        Console.WriteLine(
            $"TOTAL: R${carrinho.Total()}"
        );

        Console.WriteLine();

        Console.WriteLine(
            "1 - Continuar comprando"
        );

        Console.WriteLine(
            "0 - Menu principal"
        );

        string op =
            Console.ReadLine()
            ??
            "0";

        return op == "1";
    }



    private void SelecionarPagamento()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine(
                "===== PAGAMENTO =====\n"
            );

            Console.WriteLine(
                "1 - Cartão"
            );

            Console.WriteLine(
                "2 - PIX"
            );

            Console.WriteLine(
                "3 - Boleto"
            );

            Console.WriteLine();

            Console.WriteLine(
                "0 - Retornar ao menu principal"
            );

            Console.Write(
                "\nEscolha: "
            );

            string op =
                Console.ReadLine()
                ??
                "";

            switch (op)
            {
                case "1":

                    pagamento =
                        new Cartao();

                    Console.WriteLine(
                        "\nPagamento Cartão selecionado."
                    );

                    break;

                case "2":

                    pagamento =
                        new Pix();

                    Console.WriteLine(
                        "\nPagamento PIX selecionado."
                    );

                    break;

                case "3":

                    pagamento =
                        new Boleto();

                    Console.WriteLine(
                        "\nPagamento Boleto selecionado."
                    );

                    break;

                case "0":

                    return;

                default:

                    continue;
            }

            Console.WriteLine();

            Console.WriteLine(
                "Pressione qualquer tecla para voltar ao menu principal..."
            );

            Console.ReadKey();

            return;
        }
    }

    private void SelecionarEntrega()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine(
                "===== ENTREGA =====\n"
            );

            Console.WriteLine(
                "1 - Normal"
            );

            Console.WriteLine(
                "2 - Expressa"
            );

            Console.WriteLine();

            Console.WriteLine(
                "0 - Retornar ao menu principal"
            );

            Console.Write(
                "\nEscolha: "
            );

            string op =
                Console.ReadLine()
                ??
                "";

            switch (op)
            {
                case "1":

                    entrega =
                        new EntregaNormal();

                    Console.WriteLine(
                        "\nEntrega Normal selecionada."
                    );

                    break;

                case "2":

                    entrega =
                        new EntregaExpressa();

                    Console.WriteLine(
                        "\nEntrega Expressa selecionada."
                    );

                    break;

                case "0":

                    return;

                default:

                    continue;
            }

            Console.WriteLine();

            Console.WriteLine(
                "Pressione qualquer tecla para voltar ao menu principal..."
            );

            Console.ReadKey();

            return;
        }
    }


    private void Finalizar()
    {
        while (true)
        {
            Console.Clear();

            if (cliente == null)
            {
                Console.WriteLine(
                    "Nenhum cliente cadastrado.\n"
                );

                Console.WriteLine(
                    "1 - Cadastrar cliente"
                );

                Console.WriteLine(
                    "0 - Retornar menu principal"
                );

                string op =
                    Console.ReadLine()
                    ??
                    "0";

                if (op == "1")
                {
                    Cadastro();
                }

                return;
            }

            if (!carrinho.Itens.Any())
            {
                Console.WriteLine(
                    "Carrinho vazio."
                );

                Console.WriteLine();

                Console.WriteLine(
                    "Pressione qualquer tecla para voltar..."
                );

                Console.ReadKey();

                return;
            }

            if (pagamento == null)
            {
                Console.WriteLine(
                    "Selecione um tipo de pagamento.\n"
                );

                Console.WriteLine(
                    "1 - Escolher pagamento"
                );

                Console.WriteLine(
                    "0 - Retornar menu principal"
                );

                string op =
                    Console.ReadLine()
                    ??
                    "0";

                if (op == "1")
                {
                    SelecionarPagamento();
                }

                return;
            }

            if (entrega == null)
            {
                Console.WriteLine(
                    "Selecione um tipo de entrega.\n"
                );

                Console.WriteLine(
                    "1 - Escolher entrega"
                );

                Console.WriteLine(
                    "0 - Retornar menu principal"
                );

                string op =
                    Console.ReadLine()
                    ??
                    "0";

                if (op == "1")
                {
                    SelecionarEntrega();
                }

                return;
            }

            Pedido pedido =
                new(
                    cliente,
                    carrinho,
                    pagamento!,
                    entrega!
                );

            pedido.Finalizar();

            Console.WriteLine();

            Console.WriteLine(
                "Pressione qualquer tecla para voltar ao menu principal..."
            );

            Console.ReadKey();

            return;
        }
    }


    private string MenuPosAcao()
    {
        Console.WriteLine();

        Console.WriteLine(
            "1 - Continuar"
        );

        Console.WriteLine(
            "0 - Menu Principal"
        );

        Console.Write(
            "\nEscolha: "
        );

        return
            Console.ReadLine()
            ??
            "0";
    }
}


