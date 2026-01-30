namespace Buss2.Components;

public class Passanger
{
    public string _gender { get; set; }
    public int _age { get; set; }

    public Passanger(string gender, int age)
    {
        _gender = gender;
        _age = age;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Passanger Info: Gender - {_gender}, Age - {_age}");
    }
}