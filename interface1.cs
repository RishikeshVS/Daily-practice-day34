interface Demo
{
    //interface methods are abstract and public
    void fun1();
    void fun2();
}
class Child : Demo
{
    public void fun1()
    {
        Console.WriteLine("This is fun1");
    }
    public void fun2()
    {
        Console.WriteLine("This is fun2");
    }
}
public class Mainn
{
    static void Main(string[] args)
    {
        Child obj = new Child();
        obj.fun1();
        obj.fun2();
    }
}