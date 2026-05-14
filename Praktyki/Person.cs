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
    public static void Konrad01(string[] args)
    {
        Console.WriteLine("Hello World!\nTest");
        
        
        Person person1 = new Person("Artur", "Nowak");
        Person person2 = new Person("Kasia", "Kowalczyk");
        Person person3 = new Person("Marek", "Kowalski");
        List<Person> people = new List<Person> { person1, person2, person3 };
        
        
        foreach (var person in people)
        {
            string formattedName = GetNameWithPrefix(person.Name);
    
            Console.WriteLine(formattedName);
        }
    }
    
    public static string ResolveGender(string name)
    {
        if (name.EndsWith("a"))
        {
            return "Pani";
        } else
        {
            return "Pan";
        }
    }

 

    public static string GetNameWithPrefix(string name)
    {
        return $"{ResolveGender(name)} {name}";
    }

    
}