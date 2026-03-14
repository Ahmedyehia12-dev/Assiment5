using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Assiment_4.Iprint;

namespace Assiment_4
{
    public class BookingHelper
    {
    
            public static void PrintAll(IPrintable[] items)
            {
                for (int i = 0; i < items.Length; i++)
                {
                    items[i].Print();
                }
            }
        }
}


