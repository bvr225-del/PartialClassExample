using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PartialClassExample
{

    //Inside class we can write another class also.it is possible in c# programmming.
    public partial class Sample
    {
        public void SecondPartialMethod()
        {
            Console.WriteLine("SecondPartialMethod");
        }
    }
    public partial class Sample
    {
        public void ThirdPartialMethod()
        {
            Console.WriteLine("ThirdPartialMethod");
        }
    }
    public partial class Sample
    {
        public void FourthPartialMethod()
        {
            Console.WriteLine("FourthPartialMethod");
        }
        //in partaila class you can't write a duplicate methods.if you write duplicate methods it will throw compiletime error.
        //public void ThirdPartalMethod()
        //{
        //    Console.WriteLine("ThirdPartalMethod");
        //}
    }
    public partial class Sample
    {
        public void FiFthPartialMethod()
        {
            Console.WriteLine("FiFthPartialMethod");
        }
    }
    public partial class Sample
    {
        //Instane variables or non static variables.
        public int employeeId;
        public string employeeName;
        public int employeeAge;
        public string companyName;


        //default constructor assign the data to userdefined default data to instance variables.
        public Sample()
        {
            employeeId = 1;
            employeeAge = 20;
            employeeName = "sachin";
            companyName = "Jntu";
        }
        public void SixthPartialMethod()
        {
            Console.WriteLine("SixthPartialMethod");
        }
    }
    public partial class Sample
    {
        public void SeventhPartialMethod()
        {
            Console.WriteLine("SeventhPartialMethod");
        }
        //we can't write abstract methods in partial class.if you write it will throw compiletime error
        // public abstract void getdata();
    }
    public partial class Sample
    {
        public void TwentyPartialMethod()
        {
            Console.WriteLine("TwentyPartialMethod");
        }
    }
}

