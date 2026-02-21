using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PartialClassExample
{
    internal class Program
    {
        static void Main(string[] args)
        {//Whenever if you create object for partial class,c#compiler combine all partial classes  as single class .
            //this is happen at compiletime only.due to that if you write any duplicate method it will throw compiletime error.
            //don't write duplicate methods inside partial class.
            Sample samObj = new Sample();
            samObj.DisplayEmployeeData();//line by line exceution FN+f10.
            samObj.FirstPartialMethod();//going to method inside use FN+F11.
            samObj.SecondPartialMethod();
            samObj.ThirdPartialMethod();
            samObj.FourthPartialMethod();
            samObj.FiFthPartialMethod();
            samObj.SixthPartialMethod();
            samObj.SeventhPartialMethod();
            samObj.EighthPartialMethod();
            samObj.NinthPartialMethod();
            samObj.TenthPartialMethod();
            samObj.TwentyPartialMethod();

            //Inside class we can create another class also.if you want to accss those class methods we need to fallow below steps
            //parentclassname.childclassname obj=new parentclassname.childclassname()
            SipDashBoard.Sample sipobj = new SipDashBoard.Sample();
            sipobj.ELevengthPartialMethod();

            Console.ReadLine();
        }
    }
}
/*
 * OUTPUT: 
 I am DisplayEmployeeddata
FirstPartialMethod
SecondPartialMethod
ThirdPartialMethod
FourthPartialMethod
FiFthPartialMethod
SixthPartialMethod
SeventhPartialMethod
EighthPartialMethod
NinthPartialMethod
TenthPartialMethod
TwentyPartialMethod
ELevngthPartialMethod
*/