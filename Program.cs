namespace Class_0515_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IName p1 = new Person();
            INumber p2 = new Person();

            Console.WriteLine(p1.GetName());

            Console.WriteLine(p2.GetNumber());

            IName p3 = new Student();
            Console.WriteLine(p3.GetName());
        }
    }
}
