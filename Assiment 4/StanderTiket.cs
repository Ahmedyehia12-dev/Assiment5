using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assiment_4
{
        public class StandardTicket : Ticket
        {
            public string SeatNumber { get; set; }

            public StandardTicket(int id, string movie, string seat)
                : base(id, movie)
            {
                SeatNumber = seat;
            }

            public override void Print()
            {
                Console.Write("[Ticket #" + TicketId + "] ");
                Console.Write(MovieName + " | Standard | ");
                Console.Write("Seat: " + SeatNumber + " | ");
                Console.Write("Price: " + Price + " | ");
                Console.Write("After Tax: " + PriceAfterTax + " | ");
                Console.WriteLine("Booked: " + (IsBooked ? "Yes" : "No"));
            }
        }
    }
}
}
