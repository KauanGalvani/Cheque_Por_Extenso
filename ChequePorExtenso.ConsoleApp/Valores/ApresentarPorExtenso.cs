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

        else if (valorDeEntrada % 10 != 0 && valorDeEntrada < 100)
        {
            decimal divisaoValorDesena = Convert.ToInt32(valorDeEntrada) / 10m; // dividi o valor recebido EX: 95 / 10 == 9,5
            decimal valorUnidadeExtraido = (decimal)((divisaoValorDesena * 10) % 10); //pega o valor decimal da divisão e torna ele um int == 5

            int reccebendoValorDesena = Convert.ToInt32(valorDeEntrada) - Convert.ToInt32(valorUnidadeExtraido); //diminui o valor recebido pelo int por exemplo no eu caso 95 - 5 = 90 (valor desena)

            if (valorUnidadeExtraido >= 1 && valorUnidadeExtraido <= 9 && reccebendoValorDesena % 10 == 0)
            {
                string valor = ValoresDeDesena.DesenaPorExtenso(reccebendoValorDesena);
                string valor2 = ValoresInteiros.NumerosInteiros(Convert.ToInt32(valorUnidadeExtraido));
                Console.WriteLine($"{valor} e {valor2}");
            }
        }

        else if (valorDeEntrada % 100 != 0 && valorDeEntrada < 1000)
        {
            decimal divisaoValorCentena = valorDeEntrada / 100m;
            decimal valorDesenaExtraido = (decimal)((divisaoValorCentena * 100) % 100);

            int recebendoValorCentena = Convert.ToInt32(valorDeEntrada) - Convert.ToInt32(valorDesenaExtraido); // valor final centena

            //checando desena
            decimal divisaoValorDesena = Convert.ToInt32(valorDesenaExtraido) / 10m;
            decimal valorUnidadeExtraido = (decimal)((divisaoValorDesena * 10) % 10);  //valor unidade

            int recebendoValorDesena = Convert.ToInt32(valorDesenaExtraido) - Convert.ToInt32(valorUnidadeExtraido); // valor final desena

            if (recebendoValorDesena == 0)
            {
                string valor1 = Centena.CentenaPorExtenso(recebendoValorCentena);
                string valor3 = ValoresInteiros.NumerosInteiros(Convert.ToInt32(valorUnidadeExtraido));
                Console.WriteLine($"{valor1} e {valor3}");
            }

            else if (valorUnidadeExtraido >= 1 || valorUnidadeExtraido <= 9 || recebendoValorDesena % 10 == 0 || recebendoValorCentena % 100 == 0)
            {
                string valor1 = Centena.CentenaPorExtenso(recebendoValorCentena);
                string valor2 = ValoresDeDesena.DesenaPorExtenso(recebendoValorDesena);
                string valor3 = ValoresInteiros.NumerosInteiros(Convert.ToInt32(valorUnidadeExtraido));
                Console.WriteLine($"{valor1} e {valor2} e {valor3}");
            }
        }
        Console.ReadLine();
    }
}