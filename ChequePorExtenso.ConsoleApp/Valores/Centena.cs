namespace ChequePorExtenso.ConsoleApp.Valores;

public static class Centena
{
    public static string CentenaPorExtenso(decimal valorDeEntrada)
    {
        Dictionary<int, string> valorPorExtensoDeCentena = new Dictionary<int, string>()
        {
            { 100, "cento" },
            { 200, "duzentos" },
            { 300, "trezentos" },
            { 400, "quatrocentos" },
            { 500, "quinhentos" },
            { 600, "seiscentos" },
            { 700, "setecentos" },
            { 800, "oitocentos" },
            { 900, "novecentos" }
        };
        string valorCentena = valorPorExtensoDeCentena[Convert.ToInt32(valorDeEntrada)];
        return valorCentena;
    }
}