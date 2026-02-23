namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("The writeline writes to the screen");
            Console.WriteLine("Writeline - Write text with a new line");
            Console.Write("Write - Write test without a new line");

            //Write a blank line
            Console.WriteLine();

            //Declare a String variable
            string name = "Moses";
            string surname = "Olaifa";

            //String formatting
            Console.WriteLine("My name is: " + name);
            Console.WriteLine($"My name is {name}");
            Console.WriteLine("My name is {0} and surname {1}",name,surname);

            //write name, age and department
            string newName = "Dumi";
            int age = 24;
            string department = "BCAD";

            Console.WriteLine("My name is: " + newName + ", my age is: " + age + ", my department is: " + department);
            Console.WriteLine($"My name is {name}, my age is: {age}, my depatment is {department}");
            Console.WriteLine("My name is: {0}, my age is {1}, my department is {2}",name,age,department);

        }
    }
}
