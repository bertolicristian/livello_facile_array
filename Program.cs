namespace livello_facile_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int media = 0, somma = 0, min = 10000, max = -10000, indiceMin=10000, indiceMax=-10000;

            int[] V = { 2, 5, 4, 7, 4, 8 };

            for (int i = 0; i < V.Length; i++)
            {
                somma = somma + V[i];
            }

            Console.WriteLine("la somma è " + somma);

            media = somma / V.Length;

            Console.WriteLine("la media è " + media);

            for (int i = 0;i < V.Length;i++)
            {
                if (V[i]>max)
                {
                    
                    max = V[i];
                }

                if (V[i]<min)
                {
                    
                    min = V[i];

                }
            }

            Console.WriteLine("il minimo è " + min);
            Console.WriteLine("il massimo è " + max);

            for (int i = 0; i<V.Length;i++)
            {
                if (i>indiceMax)
                {
                    indiceMax = i;
                }

                if (i<indiceMin)
                {
                    indiceMin = i;
                }
            }

            Console.WriteLine("l' indice massimo è " + indiceMax);
            Console.WriteLine("l' indice minimo è " + indiceMin);
           
        }
    }
}
