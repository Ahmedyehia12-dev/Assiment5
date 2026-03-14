using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assiment_4
{
    public class IBook
    {
       public interface IBookable
       {
            void Book();
            void Cancel();
            bool IsBooked { get; }
        }
    }
}
}
