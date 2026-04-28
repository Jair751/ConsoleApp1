using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class NODO
    {
        public CARRO dato {  get; set; }
        public NODO sig { get; set; }
        public NODO ant {  get; set; }

        public NODO(CARRO dato)
        {
            this.dato = dato;
            this.sig = null;
            this.ant = null;
        }
    }
}
