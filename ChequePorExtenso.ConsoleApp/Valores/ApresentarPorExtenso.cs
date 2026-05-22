using ChequePorExtenso.ConsoleApp.Valores;

public static class ApresentarPorExtenso
{
    public static void NumerosEscritosPorEstenso(double valorDeEntrada)
    {
        // if (valorDeEntrada == 1)
        // {
        //     // string valor = ValoresDeCentavos.CentavosPorExtenso(valorDeEntrada);
        //     Console.WriteLine("valor centavos");
        // }

        if (valorDeEntrada >= 1 && valorDeEntrada <= 9)
        {
            string valor = ValoresInteiros.NumerosInteiros(Convert.ToInt32(valorDeEntrada));
            Console.WriteLine(valor);
        }

        if (valorDeEntrada % 10 == 0)
        {
            string valor = ValoresDeDesena.DesenaPorExtenso(valorDeEntrada);
            Console.WriteLine(valor);
        }

        if (valorDeEntrada % 10 != 0 && valorDeEntrada < 100)
        {
            int valorunidade = Convert.ToInt32(valorDeEntrada) / 10;

            int conersaoDecimalParaInteiro = (int)((valorunidade - (int)valorunidade) * 10);

            Console.WriteLine(conersaoDecimalParaInteiro);
            int valorDesena = Convert.ToInt32(valorDeEntrada) - conersaoDecimalParaInteiro;

            // if (conersaoDecimalParaInteiro >= 1 && conersaoDecimalParaInteiro <= 9 && valorDesena % 10 == 0)
            // {
            //     string valor = ValoresDeDesena.DesenaPorExtenso(valorDesena);
            //     string valor2 = ValoresInteiros.NumerosInteiros(conersaoDecimalParaInteiro);
            //     Console.Write($"{valor} {valor2}");
            // }
        }
        Console.ReadLine();
    }
}