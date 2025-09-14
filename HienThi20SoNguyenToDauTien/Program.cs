using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HienThi20SoNguyenToDauTien
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Danh sach 20 so nguyen to dau tien:");
            Console.WriteLine("2");
            int count = 1;
            int number = 3;
            while (count < 20)
            {
                bool checkPrime = true;
                for (int i = 2; i <= Math.Sqrt(number); i++)
                {
                    if (number % i == 0) { checkPrime = false; break; }
                }
                if (checkPrime)
                {
                    Console.WriteLine(number);
                    count++;
                }
                number++;
            }
        }
    }
}
