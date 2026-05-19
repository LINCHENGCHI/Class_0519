using System;
using System.Configuration;
using System.Xml.Linq;

// 定義介面
public interface IName
{
    string SetName(string name);
}

public interface IGuile
{
    string SetGuile(string guile);
}

public interface ISchool
{
    string SetSchool(string school);
}

// 實作類別：繼承三個介面
public class Person : IName, ISchool, IGuile
{
    // 屬性欄位
    public string name;
    public string guile;
    public string school;

    // 建構子 (名稱必須與類別名稱 Person 一致)
    public Person(string name, string guile, string school)
    {
        this.name = name;
        this.guile = guile;
        this.school = school;
    }

    // 實作 IName 介面的方法
    public string SetName(string name)
    {
        this.name = name;
        return $"名字已更新為: {this.name}";
    }

    // 實作 IGuile 介面的方法
    public string SetGuile(string guile)
    {
        this.guile = guile;
        return $"特質/計謀已更新為: {this.guile}";
    }

    // 實作 ISchool 介面的方法
    public string SetSchool(string school)
    {
        this.school = school;
        return $"學校已更新為: {this.school}";
    }
}