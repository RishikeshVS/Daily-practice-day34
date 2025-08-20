class Demo
{
    public virtual void method()
    {
        Console.WriteLine("Hi i am virtual method");
    }
}
class Animal:Demo
{
    public override void method()
    {
        Console.WriteLine("Animal lives in forest");
    }
}
class Bird:Demo
{
    public override void method()
    {
        Console.WriteLine("Birds can fly");
    }
}
class Human:Demo
{
    public void hummethod()
    {
        Console.WriteLine("Humans are the worst creature");
    }
}
class Mainn
{
    static void Main(string[] args)
    {
        Demo obj = new Demo();
        obj.method();

        Demo animal = new Animal();
        animal.method();

        Demo bird = new Bird();
        bird.method();

        Human human = new Human();
        human.hummethod();
    }
}