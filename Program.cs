using System;

class Program
{
    static void Main(string[] args)
    {
        int[] sorteNumeros = new int[5]; // array para os números
        PreencherArray(sorteNumeros, "Números");

        BubbleSort(sorteNumeros); // Ordena os números

        Random random = new Random(); // única de Random

        int estrela1 = GerarNumeroAleatorio(random, 1, 13); // primeira estrela
        int estrela2 = GerarNumeroAleatorio(random, 1, 13); // segunda estrela

        Console.WriteLine($"********** Números Ordenados **********");
        ExibirArray(sorteNumeros);

        Console.WriteLine($"********** Estrelas Ordenadas **********");
        Console.WriteLine($" {estrela1} {estrela2} ");
        Console.ReadLine();
    }

    static void PreencherArray(int[] sorte, string titulo)
    {
        Random random = new Random();
        Console.WriteLine($"********** {titulo} **********");

        for (int i = 0; i < sorte.Length; i++)
        {
            int numeroAleatorio = random.Next(1, 50);
            sorte[i] = numeroAleatorio;
            Console.Write($" {numeroAleatorio} ");
        }
        Console.WriteLine(); // Adiciona uma nova linha após exibir os números.
    }

    static void BubbleSort(int[] array)
    {
        int n = array.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (array[j] > array[j + 1])
                {
                    // troca array[j] e array[j + 1]
                    int temp = array[j];
                    array[j] = array[j + 1];
                    array[j + 1] = temp;
                }
            }
        }
    }

    static void ExibirArray(int[] array)
    {
        foreach (int numero in array)
        {
            Console.Write($" {numero} ");
        }
        Console.WriteLine();
    }

    static int GerarNumeroAleatorio(Random random, int min, int max)
    {
        return random.Next(min, max);
    }

}