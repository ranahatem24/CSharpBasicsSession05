using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    internal class TypeB
    {
        public TypeB()
        {
            TypeA typeA = new TypeA();
            //typeA.X = 1;//Invalid=> X is private
            typeA.Y = 1;//Valid => Y is internal And in The same project
            typeA.Z = 1;//Valid => Z is public

        }
    }
}
