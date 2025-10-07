using ACreator.Demo;
using DotNetThoughts.Results;
using static DotNetThoughts.Results.Parsing.Parsers;

var aResult = Extensions
    .OrResult(
        Value("John"),
        Value("Doe"),
        Parse("30", v => int.Parse(v).Return()))
    .Map((firstName, lastName, age) => new PersonA(firstName, lastName, age));

var bResult = Extensions
    .OrResult(
        Value("John"),
        Value("Doe"),
        Parse("30", v => int.Parse(v).Return()))
    .Map(PersonB.Create);

var cResult = Extensions
    .OrResult(
        Value("John"),
        Value("Doe"),
        Parse("30", v => int.Parse(v).Return()))
    .Map(PersonC.BetterCreate);

Console.WriteLine($"A result person: {aResult.Value}");

namespace ACreator.Demo
{ 
    public partial record PersonA(string FirstName, string LastName, int Age);

    [GenerateCreateMethod]
    public partial record PersonB(string FirstName, string LastName, int Age);

    [GenerateCreateMethod(methodName: "BetterCreate")]
    public partial record PersonC(string FirstName, string LastName, int Age);
}