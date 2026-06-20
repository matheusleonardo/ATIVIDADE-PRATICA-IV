namespace AtividadePraticaIV.Pagamentos;

public abstract class Pagamento
{
    public bool Pago
    {
        get;
        protected set;
    }

    public abstract bool Processar(
        decimal valor
    );
}
