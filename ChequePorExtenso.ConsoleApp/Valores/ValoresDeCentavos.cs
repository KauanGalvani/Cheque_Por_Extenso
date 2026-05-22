namespace ChequePorExtenso.ConsoleApp.Valores;

public static class ValoresDeCentavos
{
    public static string CentavosPorExtenso(double valorDeEntrada)
    {
        Dictionary<double, string> valorPorExtensoDeCentavos = new Dictionary<double, string>()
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
            valor = valorPorExtensoDeCentavos[valorDeEntrada] + " Centavo";
        }
        else
        {
            valor = valorPorExtensoDeCentavos[valorDeEntrada] + " Centavos";
        }

        return valor;
    }
}
