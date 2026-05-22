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
            decimal valorDeEntrada = Convert.ToDecimal(Console.ReadLine());

            ApresentarPorExtenso.NumerosEscritosPorEstenso(valorDeEntrada);
        }
    }
}