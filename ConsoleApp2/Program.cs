// See https://aka.ms/new-console-template for more information

using System.Globalization;
using System.Net.Sockets;

Console.WriteLine("Hello,World!");

string myString;
string my_string;
string MyString;

myString = "Hello World!";
string coolString="Hello World!";
string firstName = "John";
string lastName = "Doe";
string fullName= firstName+" "+lastName;


Console.WriteLine(fullName);
myString=Console.ReadLine();
Console.WriteLine(fullName);
myString=Console.ReadLine();
Console.WriteLine(myString.Length);
Console.WriteLine(myString[0]);
char myChar='a';

int x = 10;
string result = x > 5
    ? "x is greater than 5"
    : "x is less than 5";
Console.WriteLine（result）;
result = x == 10
    ? "x is equal to 10"
    : "x is not equal to 10";
Console.WriteLine(result);
result = x < 20
    ? "x is less than 20"
    : "x is greater than 20";
Console.WriteLine(result);
switch (DayOfWeek)

int dayOfWeek = 1;
    switch(dayOfWeek)
    case 1:
         Console.WriteLine("Monday");
         case 2:
         Console.WriteLine("Tuesday");

string dayOfWeekName="Tuesday";
    string result=dayOfWeekName switch
    
    arrays are zero based 
    arrys are fixed in size 
    int[]NumberStyles = new int[3];

    List<string> words = new List<string>();
    words.Add("ONE");
    words.Add("TWO");
words.Add("THREE");
    words.Add("FOUR");
String firstWord = words[0];
String secondWord = words[1];
String thirdWord = words[2];
    
tenthWord = words[10];

Dictionary<string,int> wordsToNumber = new Dictionary<string, int>();
Dictionary<int, string> wordsToString = new Dictionary<int, string>();
Dictionary<string, int> shorthand = new();
wordsToNumber.Add("ONE", 1);
wordsToNumber.Add("TWO", 2);
wordsToNumber.Add("THREE", 3);
//["one"] = 1
//["two"] = 2
//["three"] = 3

int one = wordsToNumber["ONE"];
int two = wordsToNumber["TWO"];
int three = wordsToNumber["THREE"];
wordsToNumbers["one"] =111;
wordsToNumbers["two"] =222;

int count = numberToWords2.Count;//4

numberToWords2.Remove(1）;
numberToWords2.Remove(2);

numberToWords3.Clear();
numberToWords4.Clear();

wordsToNumber.Add(“one" ,1);
    numberToWords2.Add(1,"one");

wordsToNumber["one"] =1;
numbersToWords2[1] = "one";

count = 0;
int count = 0;
while(count <5)
        {
            Console.WriteLine(count);
            count++;
            }
Console.WriteLine($"The total number is {count}");

count =0;
do

    Console.WriteLine(count);
    count++;
    
} while  ( < 5 );
Console.WriteLine($"The total count is {count}!");

count = 0;
while (count < 5)
{
    if (count == 3)
    {
      count++;
      Console.WriteLine("I'm skipping 3!");
      continue;
    }
    
Console.WriteLine(count);
count++;
if ( (count == 4);
{
    Console.WriteLine("I'm out of here!");
    break;
}

for (int i = 0; i < 10; i++)
    {
    Console.WriteLine(i);
    }
for (int i = 0; i < 10; i++)
    {
        if (i = =5)
        {Console.WriteLine("Skipping 5!");
        continue;
            
        }
        Console.WriteLine(i);
    }
int[] numbers = new int[1,2,3,4,5];
    foreach (int number in numbers);
    {
        Console.WriteLine(numbers);
    }
    
    List<string>words = new List<string>
        {
            "red",
            "green",
            "blue",
};
    foreach (string word in words)
    {
        Console.WriteLine(word);
    }
    Dictionary<string, int> ages =new()
        {
            {"Alice",25},
            {"Bob",24},
            {"Charlie",26},
            };
    foreach (var person in ages)
    {
        Console.WriteLine($"{person.Key} is {person.Value}") years old");
    }


foreach (int number in numbers)
{
    if (number ==3)
    {
        break;
        
    }

    Console.WriteLine(number);
    
}
void ThisIsAMethod()
{
    //this is the body of the method
}
ThisIsAMethod();
Console.WriteLine("--------");
Console.WriteLine("New Example");
Console.WriteLine("--------");

void PrintSeparator()
{
    Console.WriteLine("--------");
}
 
 PrintSeparator();
 Console.WriteLine(“New Example”);
 PrintSeparator();
 void PrintHeader()
 {
    PrintSeparator();
    Console.WriteLine("New Example");
    PrintSeparator();
 }

 void MyMethod(string name, int age)
 {
     //the ethod body
 }
 MyMethod("Nike",35);

 void PrintSeparator()
 {
     Console.WriteLine("--------");
 }

 void PrintHeader("name")
 {
     PrintSeparator();
     Console.WriteLine(name);
     PrintHeader();
 }
 PrintSeparator("Example 1:");
 PrintHeader("Example 2:");
PrintHeader("Example 3:");

 int Add(int a, int b)
 {
    return a + b;
 }
 int sum = Add(5,3);
 
 int x = 5
 int y = 3
 int sum2 = Add(x,y);
 int sum3 = Add(Add(1,2), Add(3,4));
//int sum3 = Add(3, Add(3, 4);
//int sum3 = Add(3, 7);
//int sum3 = 10;
// string Add(int a, int b)
 //   {
 //       return (a + b).ToString();
  //  }
 
 int IntegerDivision(int x, int y)
 {
    return x / y;
 }
 
 int result = IntegerDivision(10,0); int IntegerDivision(int x, int y)
 {
    return x / y;
 }
 
 int result = IntegerDivision(10,0);

 try
 {
     IntegerDivision(10, 0);
 }
 catch (Exception e)
 {
     Console.WriteLine("An exception was thrown!");
     Console.WriteLine(e.Message);
 }

 finally
 {
     Console.WriteLine("This always runs!");
     
 }

 OurClass ourObject = new OurClass();
 
 OurClass ourObject2 = new();

public class OurSecondClass
{
    public void ExampleMethod()
    {
        Console.WriteLine("Hello from our method!");
    }

    public int ExampleFunction()
    {
        return 42;
    }
}

OurClass object1 = new OurClass(); // new reference
OurClass object2 = new OurClass(); // new reference
OurClass object3 = object1; // same reference as object1!

Console.WriteLine("object1 == object2");
 Console.WriteLine(object1.Equals(object2));// false
Console.WriteLine("object1.Equals(object3)");
Console.WriteLine(object1.Equals(object3));// true
List<int> myNumber1 = new List<int> { 1, 2, 3 };
List<int> myNumber1 = new List<int> { 1, 2, 3 };
 Console.WriteLine("myNumber1 == myNumber2:");
 
 void ChangeValue(int value)
 {
    value = 42;
 }
 
 int myValue = 1337;
 Console.WriteLine("myValue before ChangeValue:");
 Console.WriteLine(myValue);// 1337  
 ChangeValue(myValue);
 Console.WriteLine("myValue after ChangeValue:");
 Console.WriteLine(myValue)// 1337

 void ChangeReference(List<string> words)
 {
     words.Add("from");
     words.Add("Dev");
     words.Add("Leader");
 }
List<string>myWords = new List<string>{"Hello","World"};
Console.WriteLine("myWords before ChangeReference:");

class Person
{
    private string _name;

    public void SomeMe()

    {
        this._name = "John";
    }
}

class Person2
{
    private string _name 
}

static class MyStaticClass
{
    public static void MyStaticMethod()
    {
        Console.WriteLine("I am a static method");
    }
}
 
class MyNonStaticClass
{
    public static void MyNonStaticMethod()
    {
        public string MyIntanceProperty { get; set; }
        public static string MyStaticProperty { get; set; }

        public static void MyStaticMethod()
        {
            Console.WriteLine($"The static property value is: {MyStaticProperty}");
        }
}


}








