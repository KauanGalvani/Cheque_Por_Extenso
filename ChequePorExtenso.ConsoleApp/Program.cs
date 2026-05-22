namespace ChequePorExtenso.ConsoleApp;

using ChequePorExtenso.ConsoleApp.Valores;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("Digite o valor:");
            double valorDeEntrada = Convert.ToDouble(Console.ReadLine());

            ApresentarPorExtenso.NumerosEscritosPorEstenso(valorDeEntrada);
        }
    }
}