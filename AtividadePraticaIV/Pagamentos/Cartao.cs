namespace AtividadePraticaIV.Pagamentos;

public class Cartao : Pagamento
{
    public override bool Processar(
        decimal valor
    )
    {
        Console.WriteLine(
            "\nProcessando pagamento no cartão..."
        );

        Thread.Sleep(1500);

        Pago = true;

        Console.WriteLine(
            "Pagamento aprovado!"
        );

        return true;
    }
}

