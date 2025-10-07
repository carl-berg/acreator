//HintName: .Person.g.cs
namespace ;
public partial class Person
{
    public static Person Create(string firstName, string lastName)
    {
        return new Person(firstName, lastName);
    }
}