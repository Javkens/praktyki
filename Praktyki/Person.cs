namespace Praktyki;

public class Person
{
    public string Name { get; set; }
    public string Surname { get; set; }

    public Person(string name, string surname)
    {
        Name = name;
        Surname = surname;
    }

    public string ResolveGender()
    {
        if (Name.EndsWith("a"))
        {
            return "Pani";
        } else
        {
            return "Pan";
        }
    }

    public string GetNameWithPrefix(string prefix, string name)
    {
        return $"{prefix} {name}";
    }

    public string GetNameWithPrefix()
    {
        return $"{ResolveGender()} {Name}";
    }

    public void ShowNameWithPrefix(string prefix, string name)
    {
        Console.WriteLine($"{prefix} {name}");
    }
}