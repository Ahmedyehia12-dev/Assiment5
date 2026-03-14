using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assiment_4
{
        public class VIPTicket : Ticket
        {
            public bool LoungeAccess { get; set; }
            public decimal ServiceFee { get; set; }

            public VIPTicket(int id, string movie, bool lounge, decimal fee)
                : base(id, movie)
            {
                LoungeAccess = lounge;
                ServiceFee = fee;
            }

            public override void Print()
            {
                Console.Write("[Ticket #" + TicketId + "] ");
                Console.Write(MovieName + " | VIP | ");
                Console.Write("Lounge: " + (LoungeAccess ? "Yes" : "No") + " | ");
                Console.Write("Fee: " + ServiceFee + " | ");
                Console.Write("Price: " + Price + " | ");
                Console.Write("After Tax: " + PriceAfterTax + " | ");
                Console.WriteLine("Booked: " + (IsBooked ? "Yes" : "No"));
            }

            public override object Clone()
            {
                return new VIPTicket(TicketId + 2, MovieName, LoungeAccess, ServiceFee);
            }
        }
    }
}
}
