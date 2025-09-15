using System.Reflection.Emit;

namespace ConsoleApp1;

public class Animal
{
  private string name;
  private int age;
  private string breed;
  
  public string GetName()
  {
    return name;
    
  }

  public int GetAge()
  {
    return age;
  }

  public string GetBreed()
  {
    return breed;
  }

  public void SetName(string name)
  {
    this.name = name;
  }

  public void SetAge(int age)
  {
    this.age = age;
  }

  public void SetBreed(string breed)
  {
    this.breed = breed;
  }

  public Animal(string name, int age, string breed)
  {
    this.name = name;
    this.age = age;
    this.breed = breed;
  }

  public void PrintInfo()
  {
    Console.WriteLine($"Name: {name}, Age: {age}, Breed: {breed}");
  }

  public void Main(string[] args)
  {
    PrintInfo();
  }
}
    