using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Assiment_4.IBook;
using static Assiment_4.Iprint;

namespace Assiment_4
{
        public class Ticket : IPrintable, IBookable, ICloneable
        {
            public int TicketId { get; set; }
            public string MovieName { get; set; }

            protected decimal Price;
            public decimal PriceAfterTax { get; set; }

            public bool IsBooked { get; private set; }

            public Ticket(int id, string movie)
            {
                TicketId = id;
                MovieName = movie;
            }

            public void SetPrice(decimal price)
            {
                Price = price;
            }

            public void SetPrice(decimal basePrice, decimal multiplier)
            {
                Price = basePrice * multiplier;
            }

            public void CalcTax()
            {
                PriceAfterTax = Price + (Price * 0.14m);
            }

            public void Book()
            {
                if (!IsBooked)
                    IsBooked = true;
            }

            public void Cancel()
            {
                if (IsBooked)
                    IsBooked = false;
            }

            public virtual void Print()
            {
                Console.Write("[Ticket #" + TicketId + "] ");
                Console.Write(MovieName + " | ");
                Console.Write("Price: " + Price + " | ");
                Console.Write("After Tax: " + PriceAfterTax + " | ");
                Console.WriteLine("Booked: " + (IsBooked ? "Yes" : "No"));
            }

            public virtual object Clone()
            {
                return MemberwiseClone();
            }
        }
    }
}
}
