using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Upcasting_Params_Enum_Struct_Nullable.Models
{
    struct Person
    {
        public string Name;
        public int Age;
        public void Print()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}");
        }
    }
}
