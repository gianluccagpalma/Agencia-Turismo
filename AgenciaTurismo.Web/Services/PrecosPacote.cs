namespace AgenciaTurismo.Web.Services;

public delegate decimal CalculateDelegate(decimal diaria);

public static class PrecosPacote
{
    // O segundo número representa o valor da diária em centavos.
    public static Func<int, int, decimal> CalcularTotal =
        (dias, centavos) => dias * (centavos / 100m);

    public static decimal DescontarDezPorCento(decimal diaria)
    {
        return Math.Round(diaria * 0.90m, 2, MidpointRounding.AwayFromZero);
    }
}
