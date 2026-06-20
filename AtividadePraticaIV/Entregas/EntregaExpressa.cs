namespace AtividadePraticaIV.Entregas;

public class EntregaExpressa
: Entrega
{
    public override decimal Frete()
    {
        return 35;
    }

    public override int Prazo()
    {
        return 2;
    }
}