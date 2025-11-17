using System.Security.Cryptography.X509Certificates;
using System;

struct Person2
{
    public string name;
    public int age;
    /*
    public Person2(string name = "Tom", int age = 1)
    {
        this.name = name;
        this.age = age;
    }
    public void Print()
    {
        Console.WriteLine($"Name^ {name} Age: {age}");
    }*/

    public Person2()
    {
        name = "Underfined";
        age = 18;
    }
    public void Print() => Console.WriteLine($"Name: {name} Age: {age}");
}