using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assiment_4
{
    using System;

    namespace Assimentt03
    {
        public class IMAXTicket : Ticket
        {
            public bool Is3D { get; set; }

            public IMAXTicket(int id, string movie, bool is3D)
                : base(id, movie)
            {
                Is3D = is3D;
            }

            public override void Print()
            {
                Console.Write("[Ticket #" + TicketId + "] ");
                Console.Write(MovieName + " | IMAX | ");
                Console.Write("3D: " + (Is3D ? "Yes" : "No") + " | ");
                Console.Write("Price: " + Price + " | ");
                Console.Write("After Tax: " + PriceAfterTax + " | ");
                Console.WriteLine("Booked: " + (IsBooked ? "Yes" : "No"));
            }
        }
    }
}

