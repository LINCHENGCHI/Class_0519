
using System.ComponentModel.Design.Serialization;

namespace Class_0519_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IName p1 = new Person();
            Console.WriteLine(p1.GetData());
            Console.WriteLine(p1.GetName());
        }
    }
}
