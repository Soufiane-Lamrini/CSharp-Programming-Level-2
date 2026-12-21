using System;

public class Resource : IDisposable
{
    private string _name;

    public Resource(string name)
    {
        _name = name;
        Console.WriteLine("Resource " + _name + " créée");
    }

    public void Dispose()
    {
        Console.WriteLine("Resource " + _name + " libérée");
    }
}