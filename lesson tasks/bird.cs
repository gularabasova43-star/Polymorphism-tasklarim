using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism_Abstraction_InterfaceNamespace_DLL
{
    public class Bird : Animal
    {
        public override void Eat()
        {
            Console.WriteLine("Bird eating");
        }

        public override void Sound()
        {
            Console.WriteLine("Cik cik");
        }
    }
}