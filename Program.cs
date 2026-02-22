using System;

namespace ex027
{
    class Program
    {
        static void Main(string[] args)
        {
            //Variáveis globais
            string[] listaCompras;
            byte quantidade;

            Console.Write("Informe a quantidade de itens que deseja incluir na lista: ");
            quantidade = Convert.ToByte(Console.ReadLine());

            listaCompras = new string[quantidade];

            for (int i = 0; i < listaCompras.Length; i++)
            {
                Console.Write($"Informe o {i + 1}º item: ");
                listaCompras[i] = Console.ReadLine();
            }

            foreach (var item in listaCompras)
            {
                Console.WriteLine(item);
            }
        }
    }
}
