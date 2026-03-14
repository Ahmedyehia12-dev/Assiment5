using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assiment_4
{    
        public class Cinema
        {
            Ticket[] tickets = new Ticket[10];
            int count = 0;

            public void OpenCinema()
            {
                Console.WriteLine("=== Cinema Opened ===");
            }

            public void CloseCinema()
            {
                Console.WriteLine("=== Cinema Closed ===");
            }

            public void AddTicket(Ticket t)
            {
                tickets[count] = t;
                count++;
            }

            public void PrintAllTickets()
            {
                Console.WriteLine("--- All Tickets ---");

                for (int i = 0; i < count; i++)
                {
                    tickets[i].Print();
                }
            }

            public Ticket[] GetTickets()
            {
                Ticket[] result = new Ticket[count];

                for (int i = 0; i < count; i++)
                {
                    result[i] = tickets[i];
                }

                return result;
            }
        }
    }

}
}
