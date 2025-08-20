abstract class Class1
{
    public abstract void fun1();
    public abstract void fun1(int a);
    public void method()
    {
        Console.WriteLine("Hii I am normal method");
    }
}
class Man : Class1
{
    public override void fun1()
    {
        Console.WriteLine("Hi i am man");
    }
    public override void fun1(int man)
    {
        Console.WriteLine("Man added:" +(man + man));
    }
}
class Women : Class1
{
    public override void fun1()
    {
        Console.WriteLine("Hi i am women");
    }
    public override void fun1(int women)
    {
        Console.WriteLine("Women added:" + (women + women));
    }
}
class Mainn
{
    static void Main(string[] args)
    {
        Class1 obj1 = new Man();
        obj1.fun1();
        obj1.fun1(100);
        obj1.method();

        Class1 obj2 = new Women();
        obj2.fun1();
        obj2.fun1(200);
        obj2.method();
    }
}
