using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace delegent_events
{
    internal class Program
    {
        public delegate void Rresult(string name, double average);
        static void Main(string[] args)
        {
            double[] marks = new double[10];
            
            for (int i = 0;i<marks.Length; i++)
            {
                Console.WriteLine("enter 10 numbers");
               marks[i] = Convert.ToDouble(Console.ReadLine());
            }
            Rresult r =  (DisplayResult);
            double average = final(marks);
               r("the average is ", average);





        }
        static double final(double[] marks)
        {
            double sum = 0;
            for (int i = 0; i < marks.Length; i++)
            {
                sum += marks[i];
            }
            return sum / marks.Length;
        }
        static void DisplayResult(string name, double average)
        {
            Console.WriteLine(name + average);
        }




    }
}
