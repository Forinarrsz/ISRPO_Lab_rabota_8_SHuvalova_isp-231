using System.Threading.Channels;
using System;
namespace Base;
class Company
{
    string title;
    public Company(string title) => this.title = title;
    public void Print() => Console.WriteLine($"Compane {title}");
}