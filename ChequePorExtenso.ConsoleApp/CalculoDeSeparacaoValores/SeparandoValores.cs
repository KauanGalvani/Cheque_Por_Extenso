
using ChequePorExtenso.ConsoleApp.Valores;
using ChequePorExtenso.ConsoleApp.MultiValoresDeCentavos;

namespace ChequePorExtenso.ConsoleApp.CalculoDeSeparacaoValores;

public static class SeparandoValores
{
    public static string SeparandoValoresDeCentavo(decimal valorDeEntrada)
    {
        string apresentarValores = string.Empty;

        int ValorDeCentavos = (int)((valorDeEntrada * 100));

        if (ValorDeCentavos < 10)
        {
            string valor = ValoresDeCentavos.CentavosPorExtenso(ValorDeCentavos);
            return apresentarValores = ($"{valor}");
        }

        else if (ValorDeCentavos % 10 == 0 && ValorDeCentavos >= 10 && ValorDeCentavos <= 90)
        {
            string valor = CentavosEmDesena.CentavosEmDesenaPorExtenso(ValorDeCentavos);
            return apresentarValores = ($"{valor} centavos");
        }

        else if (ValorDeCentavos >= 11 && ValorDeCentavos <= 19)
        {
            string valor = TeenEmCentavos.NumbersTeenEmCentavosPorExtenso(ValorDeCentavos);
            return apresentarValores = ($"{valor}");
        }

        else if (ValorDeCentavos % 10 != 0 && ValorDeCentavos >= 10 && ValorDeCentavos <= 99)
        {
            decimal divisaoValorDesena = Convert.ToInt32(ValorDeCentavos) / 10m;
            decimal valorUnidadeExtraido = (decimal)((divisaoValorDesena * 10) % 10);

            int recebendoValorDesena = Convert.ToInt32(ValorDeCentavos) - Convert.ToInt32(valorUnidadeExtraido);

            if (valorUnidadeExtraido >= 1 && valorUnidadeExtraido <= 9 && recebendoValorDesena % 10 == 0)
            {
                string valor = CentavosEmDesena.CentavosEmDesenaPorExtenso(recebendoValorDesena);
                string valor2 = ValoresDeCentavos.CentavosPorExtenso(valorUnidadeExtraido);
                return apresentarValores = ($"{valor} e {valor2}");
            }
        }

        return apresentarValores;
    }
    public static string SeparandoValoresDecimais(decimal valorDeEntrada)
    {
        decimal divisaoValorDesena = Convert.ToInt32(valorDeEntrada) / 10m; // dividi o valor recebido EX: 95 / 10 == 9,5
        decimal valorUnidadeExtraido = (decimal)((divisaoValorDesena * 10) % 10); //pega o valor decimal da divisão e torna ele um int == 5

        int recebendoValorDesena = Convert.ToInt32(valorDeEntrada) - Convert.ToInt32(valorUnidadeExtraido); //diminui o valor recebido pelo int por exemplo no eu caso 95 - 5 = 90 (valor desena)
        string valoresUniudos = string.Empty;
        if (valorUnidadeExtraido >= 1 && valorUnidadeExtraido <= 9 && recebendoValorDesena % 10 == 0)
        {
            string valor = ValoresDeDesena.DesenaPorExtenso(recebendoValorDesena);
            string valor2 = ValoresInteiros.NumerosInteiros(Convert.ToInt32(valorUnidadeExtraido));
            return valoresUniudos = ($"{valor} e {valor2}");
        }
        return valoresUniudos;
    }

    public static string SeparandoValoresDeCentena(decimal valorDeEntrada)
    {
        decimal divisaoValorCentena = valorDeEntrada / 100m;
        decimal valorDesenaExtraido = (decimal)((divisaoValorCentena * 100) % 100);

        int recebendoValorCentena = Convert.ToInt32(valorDeEntrada) - Convert.ToInt32(valorDesenaExtraido); // valor final centena

        //checando desena
        decimal divisaoValorDesena = Convert.ToInt32(valorDesenaExtraido) / 10m;
        decimal valorUnidadeExtraido = (decimal)((divisaoValorDesena * 10) % 10);  //valor unidade

        int recebendoValorDesena = Convert.ToInt32(valorDesenaExtraido) - Convert.ToInt32(valorUnidadeExtraido); // valor final desena

        string valoresUniudos = string.Empty;
        if (recebendoValorDesena == 0)
        {
            string valor1 = Centena.CentenaPorExtenso(recebendoValorCentena);
            string valor3 = ValoresInteiros.NumerosInteiros(Convert.ToInt32(valorUnidadeExtraido));
            return valoresUniudos = ($"{valor1} e {valor3}");
        }

        else if (valorUnidadeExtraido >= 1 || valorUnidadeExtraido <= 9 || recebendoValorDesena % 10 == 0 || recebendoValorCentena % 100 == 0)
        {
            string valor1 = Centena.CentenaPorExtenso(recebendoValorCentena);
            string valor2 = ValoresDeDesena.DesenaPorExtenso(recebendoValorDesena);
            string valor3 = ValoresInteiros.NumerosInteiros(Convert.ToInt32(valorUnidadeExtraido));
            return valoresUniudos = ($"{valor1} e {valor2} e {valor3}");
        }

        return valoresUniudos;
    }

    //valores acima de 1000
    public static string MilharUnidadePorExtenso(decimal valorDeEntrada)
    {
        string apresentarValores = string.Empty;

        if (valorDeEntrada == 1_000)
        {
            Console.WriteLine("Mil");
        }
        else
        {
            decimal numeroMilharParaUnidade = valorDeEntrada / 1000;

            string valor = ValoresInteiros.NumerosInteiros(Convert.ToInt32(numeroMilharParaUnidade));
            return apresentarValores = ($"{valor} mil");
        }
        return apresentarValores;
    }

    public static string MilharDesenaPorExtenso(decimal valorDeEntrada)
    {
        string apresentarValores = string.Empty;

        decimal numeroMilharParaDesena = valorDeEntrada / 1000;

        string valor = ValoresDeDesena.DesenaPorExtenso(numeroMilharParaDesena);
        return apresentarValores = ($"{valor} mil");
    }

    public static string milharCentenaPorExtenso(decimal valorDeEntrada)
    {
        string apresentarValores = string.Empty;

        decimal numeroMilharParaDesena = valorDeEntrada / 1000;

        if (numeroMilharParaDesena == 100)
        {
            return apresentarValores = ("cem mil");
        }
        else
        {
            string valor = Centena.CentenaPorExtenso(numeroMilharParaDesena);
            return apresentarValores = ($"{valor} mil");
        }
    }

    public static string ValoresDeMil(decimal valorDeEntrada)
    {
        string apresentarValores = string.Empty;

        if (valorDeEntrada % 1000 != 0 && valorDeEntrada <= 9_999)
        {
            decimal valorRecebido = valorDeEntrada / 1000m;
            decimal valorExtraidoCentena = (decimal)((valorRecebido * 1000) % 1000);

            string valorDeUnidadePorExtenso = ValoresInteiros.NumerosInteiros(Convert.ToInt32(valorRecebido)); // Aqui temos uma unidade assim podemos indentificar se é 1 mil 2 mil e assi por diante


            decimal valorDecimalDesena = valorExtraidoCentena / 100m;
            decimal valorextraidoDesena = (decimal)((valorDecimalDesena * 100) % 100);

            int valorcentena = Convert.ToInt32(valorExtraidoCentena) - Convert.ToInt32(valorextraidoDesena);

            string valorCentenaPorExtenso = Centena.CentenaPorExtenso(valorcentena); // aqui recebo o valor de centena


            decimal valorDecimalInteiro = valorextraidoDesena / 10m;
            decimal valorExtraidoInteiro = (decimal)((valorDecimalInteiro * 10) % 10);

            int valorDesena = Convert.ToInt32(valorextraidoDesena) - Convert.ToInt32(valorExtraidoInteiro);


            string valorDeDesena = ValoresDeDesena.DesenaPorExtenso(valorDesena);
            string valorUnidade = ValoresInteiros.NumerosInteiros(Convert.ToInt32(valorExtraidoInteiro));

            if (Convert.ToInt32(valorRecebido) == 1)
            {
                return apresentarValores = ($"mil {valorCentenaPorExtenso} e {valorDeDesena} e {valorUnidade}");
            }
            else
            {
                return apresentarValores = ($"{valorDeUnidadePorExtenso} mil {valorCentenaPorExtenso} e {valorDeDesena} e {valorUnidade}");
            }
        }
        return apresentarValores;
        // return apresentarValores = ($"{valor} mil");
    }
}

//adicionar validadores de numeros 0 e tbmm adicionar do 11 ao 19