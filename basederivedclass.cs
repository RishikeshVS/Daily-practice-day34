class Parent
{
    public void pmethod1()
    {
        Console.WriteLine("Hi i am method1 from Parent");
    }
    public void pmethod2()
    {
        Console.WriteLine("Hi i am method2 from Parent");
    }
    public void pmethod3(int a)
    {
        Console.WriteLine("Hi i am method3 from Parent " +(a*a));
    }
}
class Child:Parent
{
    public void method()
    {
        Console.WriteLine("Hi i am Child");
    }
}
class Mainn
{
    static void Main(string[] args)
    {
        Child obj = new Child();
        obj.method();
        obj.pmethod1();
        obj.pmethod2();
        obj.pmethod3(20);
    }
}
