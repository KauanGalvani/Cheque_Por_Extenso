public static class Centena
{
    public static string CentenaPorExtenso(decimal valorDeEntrada)
    {
        Dictionary<int, string> valorPorExtensoDeDesena = new Dictionary<int, string>()
        {
            { 100, "cem" },
            { 200, "duzentos" },
            { 300, "trezentos" },
            { 400, "quatrocentos" },
            { 500, "quinhentos" },
            { 600, "seiscentos" },
            { 700, "setecentos" },
            { 800, "oitocentos" },
            { 900, "novecentos" }
        };

        string valorDesena = valorPorExtensoDeDesena[Convert.ToInt32(valorDeEntrada)];
        return valorDesena;
    }
}