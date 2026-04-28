using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class CARRO
    {
        public string marca { get; set; }
        public int puertas { get; set; }
        public double ccmotor { get; set; }


        public CARRO(string marca, int puertas, double ccmotor)
        {
            this.marca = marca;
            this.puertas = puertas;
            this.ccmotor = ccmotor;
        }
    }
}
