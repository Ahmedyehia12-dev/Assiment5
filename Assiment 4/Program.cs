#region Q1
//An interface in C# is a contract that defines a set of methods or properties that a class must implement,
//but it does not contain the implementation itself. We use interfaces instead of concrete classes to make the code more flexible
//and easier to maintain.

//Benefits of using interfaces:
//1.They provide loose coupling between classes.
//2. They allow multiple inheritance
//3. They make the code easier to extend and maintain.
#endregion


#region Q2
//A
//problem is that both interfaces contain a method called Greet(). The class implements both
//    interfaces but provides only one implementation of the method.
//    Therefore, the same method is used for both interfaces.



//B
//We can fix this problem by using Explicit Interface Implementation.This allows each interface to have its own implementation of the method.

//B
//No, we cannot call Greet() directly on the Translator object because the methods are implemented explicitly.
//We must cast the object to the interface type to call each method.
#endregion


#region Q3
//A shallow copy copies the values of the fields, but if the field is a reference type it only copies the reference, not the actual object.

//A deep copy copies the object and also creates new copies of all referenced objects.

//We use shallow copy when the object contains only simple data types or when sharing the same referenced object is acceptable.

//We use deep copy when we want a completely independent copy of the object and its data.

//The risk of using a shallow copy with reference-type fields is that both objects will reference the same inner object. So if one object modifies it,
//the other object will also be affected.

#endregion


#region Q4
//Dev - Testing
//QA - Testing

#endregion





#region Q5

using Assiment_4;
using Assiment_4.Assimentt03;
using System;

namespace Assimentt03
{
    class Program
    {
        static void Main(string[] args)
        {

            Cinema c = new Cinema();
            c.OpenCinema();

            // Create Tickets
            StandardTicket t1 = new StandardTicket(1, "Inception", "A5");
            VIPTicket t2 = new VIPTicket(2, "Avengers", true, 50);
            IMAXTicket t3 = new IMAXTicket(3, "Dune", true);

            // Set Prices
            t1.SetPrice(80);
            t2.SetPrice(200);
            t3.SetPrice(130);

            // Calculate Tax
            t1.CalcTax();
            t2.CalcTax();
            t3.CalcTax();

            // Book Tickets
            t1.Book();
            t2.Book();
            t3.Book();

            // Add to Cinema
            c.AddTicket(t1);
            c.AddTicket(t2);
            c.AddTicket(t3);

            // Print All Tickets
            c.PrintAllTickets();

            Console.WriteLine();
            Console.WriteLine("--- Clone Test ---");

            VIPTicket clone = (VIPTicket)t2.Clone();
            clone.MovieName = "Interstellar";

            Console.Write("Original : ");
            t2.Print();

        }
    }
}
              
#endregion








