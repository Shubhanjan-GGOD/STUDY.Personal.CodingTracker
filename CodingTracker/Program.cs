// See https://aka.ms/new-console-template for more information
// learning generics
using CodingTracker;

var P1 = new Person
{

    Name = "Shubh",
    Description = "test"
};
//Console.WriteLine($"P1 name is {P1.Name}");
var P2 = new Person
{
    Name = "XYZ",
    Description = "test2"
};

static void Swap<T> (ref T first , ref T second)
 {
    T temp = first;
    first = second;
    second = temp;
 }


//Console.WriteLine($"person 1 is {P1.Name}");


//Swap<Person>(ref P1, ref P2);

//Console.WriteLine($"person 1 is {P1.Name}");

string jsonPerson = @"{""Id"":0, 
    ""Name"":""Matt"", 
   
    ""Description"":""Matt""}";

//calling a generic method
var pj = System.Text.Json.JsonSerializer.Deserialize<Person>(jsonPerson);
//Console.WriteLine($"JSON Person: {pj?.Name} is {pj?.Description}");


var c = new Customer
{
    Id = 0,
    Name = "john",
};

var mapper = new CustomerToPersonMapper();


Person p = c.Map<Person>(mapper);//mapper.Map(c);



Console.WriteLine(p.Name); ;








