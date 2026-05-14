using Praktyki;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Hello World!\nTest");
        
        //int a = 1;
        Person person1 = new Person("Artur", "Nowak");
        Person person2 = new Person("Kasia", "Kowalczyk");
        Person person3 = new Person("Marek", "Kowalski");
        List<Person> people = new List<Person> { person1, person2, person3 };
        
        foreach (var person in people)
        {
            string formattedName = person.GetNameWithPrefix();
    
            Console.WriteLine(formattedName);
        }
    }
}