using System;

public interface IName
{
    public string Getname();
}
public interface INumber
{ 
    public string Getnumber();
}

    public class Person:IName,INumber
{
    public string Getname()
    {
        return "Person";
    }
    public string Getnumber() 
    {
        return "09**4112";
    }
}
