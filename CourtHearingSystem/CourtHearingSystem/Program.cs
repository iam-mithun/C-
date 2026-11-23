using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace CourtHearingSystem
{
    internal class Program
    {

        // Change 'problem' to static so it can be called from Main without an instance
        public static int problem(int n)
        {
            if (n == 1)
            {
                return 1;
            }

            int[] array = new int[n];
            array[0] = 1;
            array[1] = 2;

            for (int i = 2; i < array.Length; i++)
            {
                array[i] = array[i - 1] + array[i - 2];
            }

            return array[n - 1];
        }

        static void Main(string[] args)
        {

            problem(5);
        }
    }
}
