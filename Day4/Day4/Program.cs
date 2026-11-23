using System;
using System.Security.Cryptography.X509Certificates;

namespace Company
{
    public class Program
    {

        public int isPrime(int n)
        {
            if(n <= 1)
            {
                return 0;
            }

            for(int i = 2; i * i <= 4; i++)
            {
                if (n % i == 0)
                    return 0;
            }
            return 1;
        }

        public static void Main(string[] args)
        {
            int n = 7;
            Program p1 = new Program();
            Console.WriteLine(p1.isPrime(n));
            
            
        }
    }
    
}