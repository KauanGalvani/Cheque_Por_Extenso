namespace ChequePorExtenso.ConsoleApp.MultiValoresDeCentavos;

public static class ValoresDeCentavos
{
    public static string CentavosPorExtenso(decimal valorDeEntrada)
    {
        Dictionary<decimal, string> valorPorExtensoDeCentavos = new Dictionary<decimal, string>()
        {
            {1, "um" },
            {2, "dois" },
            {3, "três" },
            {4, "quatro" },
            {5, "cinco" },
            {6, "seis" },
            {7, "sete" },
            {8, "oito" },
            {9, "nove" }
        };

        string valor = string.Empty;

        if (valorDeEntrada == 1)
        {
            return valor = valorPorExtensoDeCentavos[Convert.ToInt32(valorDeEntrada)] + " centavo";
        }
        else if (valorDeEntrada >= 2)
        {
            return valor = valorPorExtensoDeCentavos[valorDeEntrada] + " centavos";
        }

        return valor;
    }
}
