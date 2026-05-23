namespace ChequePorExtenso.ConsoleApp.MultiValoresDeCentavos;

public static class CentavosEmDesena
{
    public static string CentavosEmDesenaPorExtenso(decimal valorDeEntrada)
    {
        Dictionary<int, string> valorPorExtensoDeDesenaEmCentavos = new Dictionary<int, string>()
        {
            { 10, "dez" },
            { 20, "vinte" },
            { 30, "trinta" },
            { 40, "quarenta" },
            { 50, "cinquenta" },
            { 60, "sesenta" },
            { 70, "setenta" },
            { 80, "oitenta" },
            { 90, "noventa" }
        };
        string valor = string.Empty;

        if (valorDeEntrada <= 90)
        {
            return valor = valorPorExtensoDeDesenaEmCentavos[Convert.ToInt32(valorDeEntrada)];
        }

        return valor;
    }
}