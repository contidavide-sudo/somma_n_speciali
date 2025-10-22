namespace somma_n_speciali
{
    internal class Program
    {
        static bool Speciale(int n)
        {
            if (n % 3 == 0 && n % 5 != 0)
            {
               return true;
            }
            else
            {
               return false;
            }

              
        }

        static int Somma(int n)
        {
            int cont = 0;

            for (int i = 1; i <= n; i++)
            {
                if (Speciale(i) == true)
                {
                    cont = cont + i;
                }
            }

            return cont;
        }

        static void Main(string[] args)
        { 
            int num = 50;
            
            Console.WriteLine(Somma(num));

        }
        
    }
}
