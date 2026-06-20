namespace AtividadePraticaIV.Pagamentos;

public class Boleto : Pagamento
{
    public override bool Processar(
        decimal valor
    )
    {
        Console.WriteLine(
            "\nGerando boleto..."
        );

        Thread.Sleep(2000);

        Pago = true;

        Console.WriteLine(
            "Boleto compensado!"
        );

        return true;
    }
}
