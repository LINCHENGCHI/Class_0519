using System;
using System.Numerics;

public interface IName
{
    public string Getname();
}

public class Person : IName
{
    public string Getname()
    {
        return "Person";
    }
}
