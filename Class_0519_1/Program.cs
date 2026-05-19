namespace Class_0519_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IName p1 = new Person();
            INumber p2 = new Person();
            Console.WriteLine(p1.Getname());
            Console.WriteLine(p2.Getnumber());
        }
    }
}
