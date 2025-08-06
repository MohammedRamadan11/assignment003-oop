namespace oop_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator calc = new Calculator();
            Console.WriteLine(calc.add(2, 3));
            Console.WriteLine(calc.add(2, 3, 4));
            Console.WriteLine(calc.add(2.5, 3.5));

            Rectangle rect1 = new Rectangle();
            Rectangle rect2 = new Rectangle(4, 5);
            Rectangle rect3 = new Rectangle(7);

            ComplexNumber c1 = new ComplexNumber(2, 3);
            ComplexNumber c2 = new ComplexNumber(1, 4);
            Console.WriteLine(c1 + c2);
            Console.WriteLine(c1 - c2);

            Employee emp = new Employee();
            Manager mgr = new Manager();
            emp.Work();
            mgr.Work();

            BaseClass b = new BaseClass();
            DerivedClass1 d1 = new DerivedClass1();
            DerivedClass2 d2 = new DerivedClass2();
            b.DisplayMessage();
            d1.DisplayMessage();
            d2.DisplayMessage();
        }
    }
}
