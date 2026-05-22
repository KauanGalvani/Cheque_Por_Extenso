using ChequePorExtenso.ConsoleApp.Valores;

public static class ApresentarPorExtenso
{
    public static void NumerosEscritosPorEstenso(decimal valorDeEntrada)
    {
        if (valorDeEntrada < 1)
        {
            string valor = ValoresDeCentavos.CentavosPorExtenso(valorDeEntrada);
            Console.WriteLine(valor);
        }

        else if (valorDeEntrada >= 1 && valorDeEntrada <= 9)
        {
            string valor = ValoresInteiros.NumerosInteiros(Convert.ToInt32(valorDeEntrada));
            Console.WriteLine(valor);
        }

        else if (valorDeEntrada >= 11 && valorDeEntrada <= 19)
        {
            string valor = NumbersTeen.NumbersTeenPorExtenso(valorDeEntrada);
            Console.WriteLine(valor);
        }

        else if (valorDeEntrada % 10 == 0)
        {
            string valor = ValoresDeDesena.DesenaPorExtenso(valorDeEntrada);
            Console.WriteLine(valor);
        }

        else if (valorDeEntrada % 10 != 0 && valorDeEntrada < 100)
        {
            decimal valorunidade = Convert.ToInt32(valorDeEntrada) / 10m; // dividi o valor recebido EX: 95 / 10 == 9,5
            decimal primeiroDecimal = (decimal)((valorunidade * 10) % 10); //pega o valor decimal da divisão e torna ele um int == 5
            int valorDesena = Convert.ToInt32(valorDeEntrada) - Convert.ToInt32(primeiroDecimal); //diminui o valor recebido pelo int por exemplo no eu caso 95 - 5 = 90 (valor desena)

            if (primeiroDecimal >= 1 && primeiroDecimal <= 9 && valorDesena % 10 == 0)
            {
                string valor = ValoresDeDesena.DesenaPorExtenso(valorDesena);
                string valor2 = ValoresInteiros.NumerosInteiros(Convert.ToInt32(primeiroDecimal));
                Console.WriteLine($"{valor} e {valor2}");
            }
        }
        Console.ReadLine();
    }
}