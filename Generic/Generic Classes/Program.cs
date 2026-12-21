using System;


public class GenericBox<T>
{
    private T content;
    private string content2;

    public GenericBox(T value, string content2)
    {
        content = value;
        this.content2 = content2;
    }

    public T GetContent()
    {
        return content;
    }
}


class Program
{
    static void Main()
    {
        // Usage:
        GenericBox<int> intBox = new GenericBox<int>(42, "aa");
        Console.WriteLine("Content of intBox: " + intBox.GetContent()); // Outputs: 42

        GenericBox<string> stringBox = new GenericBox<string>("Hello, World!", "jj");
        Console.WriteLine("Content of stringBox: " + stringBox.GetContent()); // Outputs: Hello, World!
    }
}