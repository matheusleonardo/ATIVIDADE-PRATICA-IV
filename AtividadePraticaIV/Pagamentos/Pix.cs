namespace AtividadePraticaIV.Pagamentos;

public class Pix : Pagamento
{
    public override bool Processar(
        decimal valor
    )
    {
        Console.WriteLine(
            "\nGerando PIX..."
        );

        Thread.Sleep(1000);

        Pago = true;

        Console.WriteLine(
            "PIX recebido!"
        );

        return true;
    }
}
