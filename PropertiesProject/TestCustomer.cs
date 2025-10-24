using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PropertiesProject
{
    public class TestCustomer
    {
        static void Main()
        {
            Customer obj = new Customer(101, false, "John", 5000.00, Cities.Bengaluru, "Karnataka");
            Console.WriteLine("Customer Id: " + obj.Custid);
            //obj.Custid = 102; //Can't be assigned as the property is read-only.
            if (obj.Status == true)
            {
                Console.WriteLine("Customer Status: Active");
            }
            else
            {
                Console.WriteLine("Customer Status: In-Active");
            }
            
            Console.WriteLine("Customer Name: " + obj.Cname);
            obj.Cname += " Smith"; //Assignment failed, se below statement prints old name only
            Console.WriteLine("Modified Name: " + obj.Cname);

            Console.WriteLine("Customer Balance: " + obj.Balance);
            obj.Balance -= 3000;
            Console.WriteLine("Modified Balance: " + obj.Balance); //Assignment failed, se below statement prints old balance only
            obj.Status = true;
            if (obj.Status == true)
            {
                Console.WriteLine("Customer Status: Active");
            }
            else
            {
                Console.WriteLine("Customer Status: In-Active");
            }

            obj.Cname += " Smith"; //Assignment succeeds, so below statement prints new name
            Console.WriteLine("Modified Name: " + obj.Cname);

            obj.Balance -= 3000;
            Console.WriteLine("Modified Balance: " + obj.Balance); //Assignment succeeds, so below statement prints new balance

            obj.Balance = obj.Balance - 1600; //Assignment fails, so prints old balance only.
            Console.WriteLine("Balance when assignment failed: " + obj.Balance);

            obj.Balance = obj.Balance - 1400; //Assignment succeed, so prints new balance.
            Console.WriteLine("Balance when assignment succeed: " + obj.Balance);

            Console.WriteLine("Current City: " + obj.City);
            obj.City = Cities.Hyderabad;
            Console.WriteLine("Modified City: " + obj.City);

            Console.WriteLine("Current State: " + obj.State);
            //obj.State = "Telangana"; //Invalid, because current class is not a child class of Customer.
            Console.WriteLine("Modified State: " + obj.State);

            Console.WriteLine("Country: " + obj.Country);

        }
    }
}
