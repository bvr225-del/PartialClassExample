using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PartialClassExample
{
    
    
        public partial class Sample
        {
            public void EighthPartialMethod()
            {
                Console.WriteLine("EighthPartialMethod");
            }

        }
        public partial class Sample
        {
            public void NinthPartialMethod()
            {
                Console.WriteLine("NinthPartialMethod");
            }
        }

        public partial class Sample
        {
            public void TenthPartialMethod()
            {
                Console.WriteLine("TenthPartialMethod");
            }
        }

    
}
