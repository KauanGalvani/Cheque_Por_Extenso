namespace ChequePorExtenso.ConsoleApp.Valores;

public static class ValoresInteiros
{
    public static string NumerosInteiros(int valorDeEntrada)
    {
        Dictionary<int, string> valorPorExtensoDeInteiro = new Dictionary<int, string>()
        {
            { 1, "um" },
            { 2, "dois" },
            { 3, "três" },
            { 4, "quatro" },
            { 5, "cinco" },
            { 6, "seis" },
            { 7, "sete" },
            { 8, "oito" },
            { 9, "nove" }
        };

        string valor = valorPorExtensoDeInteiro[Convert.ToInt32(valorDeEntrada)];

        return valor;
    }
}
