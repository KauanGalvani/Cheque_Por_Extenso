using ChequePorExtenso.ConsoleApp.Valores;
using ChequePorExtenso.ConsoleApp.MultiValoresDeCentavos;
using ChequePorExtenso.ConsoleApp.CalculoDeSeparacaoValores;


public static class ApresentarPorExtenso
{
    public static void NumerosEscritosPorEstenso(decimal valorDeEntrada)
    {
        if (valorDeEntrada > 0 && valorDeEntrada < 1)
        {
            string valor = SeparandoValores.SeparandoValoresDeCentavo(valorDeEntrada);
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

        else if (valorDeEntrada % 10 == 0 && valorDeEntrada >= 10 && valorDeEntrada <= 90)
        {
            string valor = ValoresDeDesena.DesenaPorExtenso(valorDeEntrada);
            Console.WriteLine(valor);
        }

        else if (valorDeEntrada % 100 == 0 && valorDeEntrada >= 100 && valorDeEntrada <= 900)
        {
            if (valorDeEntrada == 100)
            {
                Console.WriteLine("cem");
            }
            else
            {
                string valor = Centena.CentenaPorExtenso(valorDeEntrada);
                Console.WriteLine(valor);
            }
        }

        else if (valorDeEntrada >= 1_000 && valorDeEntrada <= 9_000 && valorDeEntrada % 1_000 == 0)
        {
            string valor = SeparandoValores.MilharUnidadePorExtenso(valorDeEntrada);
            Console.WriteLine(valor);
        }

        else if (valorDeEntrada >= 10_000 && valorDeEntrada <= 90_000 && valorDeEntrada % 1_000 == 0)
        {
            string valor = SeparandoValores.MilharDesenaPorExtenso(valorDeEntrada);
            Console.WriteLine(valor);
        }

        else if (valorDeEntrada >= 100_000 && valorDeEntrada <= 900_000 && valorDeEntrada % 1_000 == 0)
        {
            string valor = SeparandoValores.milharCentenaPorExtenso(valorDeEntrada);
            Console.WriteLine(valor);
        }

        // Verifica numeros abaixo de 100 e junta seus valores
        else if (valorDeEntrada % 10 != 0 && valorDeEntrada < 100)
        {
            string valor = SeparandoValores.SeparandoValoresDecimais(valorDeEntrada);
            Console.WriteLine(valor);
        }

        // Verifica numeros abaixo de 1000 e junta os valores
        else if (valorDeEntrada % 100 != 0 && valorDeEntrada < 1000)
        {
            string valor = SeparandoValores.SeparandoValoresDeCentena(valorDeEntrada);
            Console.WriteLine(valor);
        }

        else if (valorDeEntrada % 1000 != 0 && valorDeEntrada < 100_000_000)
        {
            string valor = SeparandoValores.ValoresDeMil(valorDeEntrada);
            Console.WriteLine(valor);
        }
        Console.ReadLine();
    }
}