class Parent
{
    public void method()
    {
        Console.WriteLine("Hi i am Parent");
    }
    public void pmethod()
    {
        Console.WriteLine("Hi i am another method from Parent");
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
        obj.pmethod();
    }
}