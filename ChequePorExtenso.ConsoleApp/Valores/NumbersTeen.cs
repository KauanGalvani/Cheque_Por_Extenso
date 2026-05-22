namespace ChequePorExtenso.ConsoleApp.Valores;

public static class NumbersTeen
{
    public static string NumbersTeenPorExtenso(decimal valorDeEntrada)
    {
        Dictionary<int, string> valorPorExtensoTeen = new Dictionary<int, string>()
        {
            { 11, "onze" },
            { 12, "doze" },
            { 13, "treze" },
            { 14, "quatorze" },
            { 15, "quinze" },
            { 16, "dezesseis" },
            { 17, "dezesete" },
            { 18, "dezoito" },
            { 19, "dezenove" }
        };

        string valor = valorPorExtensoTeen[Convert.ToInt32(valorDeEntrada)];
        return valor;
    }
}