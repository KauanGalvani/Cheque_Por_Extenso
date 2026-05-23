namespace ChequePorExtenso.ConsoleApp.MultiValoresDeCentavos;

public static class TeenEmCentavos
{
    public static string NumbersTeenEmCentavosPorExtenso(decimal valorDeEntrada)
    {
        Dictionary<int, string> valorPorExtensoTeenEmCentavos = new Dictionary<int, string>()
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

        string valor = string.Empty;

        if (valorDeEntrada >= 11 && valorDeEntrada <= 19)
        {
            return valor = valorPorExtensoTeenEmCentavos[Convert.ToInt32(valorDeEntrada)] + " centavos";
        }

        return valor;
    }
}