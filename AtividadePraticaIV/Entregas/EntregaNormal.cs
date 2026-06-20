namespace AtividadePraticaIV.Entregas;

public class EntregaNormal
: Entrega
{
    public override decimal Frete()
    {
        return 15;
    }

    public override int Prazo()
    {
        return 7;
    }
}