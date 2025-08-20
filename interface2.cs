using System;

interface IAnimal
{
    void Speak();
    void Eat(string food);
}
class Dog : IAnimal
{
    public void Speak()
    {
        Console.WriteLine("Dog says:Bow!! Bow!!");
    }
    public void Eat(string food)
    {
        Console.WriteLine($"Dog eats {food}");
    }
}
class Cat : IAnimal
{
    public void Speak()
    {
        Console.WriteLine("Cat says:Meow!! Meow!!");
    }
    public void Eat(string food)
    {
        Console.WriteLine($"Cat eats {food}");
    }
}
class Mainn
{
    static void Main(string[] args)
    {
        IAnimal dog = new Dog();
        IAnimal cat = new Cat();

        dog.Speak();
        dog.Eat("bone");

        cat.Speak();
        cat.Eat("fish");
    }
}
