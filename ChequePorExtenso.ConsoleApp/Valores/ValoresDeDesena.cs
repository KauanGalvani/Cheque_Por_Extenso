namespace ChequePorExtenso.ConsoleApp.Valores;

public static class ValoresDeDesena
{

    public static string DesenaPorExtenso(decimal valorDeEntrada)
    {
        Dictionary<int, string> valorPorExtensoDeDesena = new Dictionary<int, string>()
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

        string valorDesena = valorPorExtensoDeDesena[Convert.ToInt32(valorDeEntrada)];
        return valorDesena;
    }

}
