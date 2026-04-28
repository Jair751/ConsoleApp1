using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class ListaEnlazaS
    {
        public NODO prim { get; set; }
        public NODO ult { get; set; }
        public void Agregar2carros(string marc1, int pue1, double ccmot1, string marc2, int pue2, double ccmot2)
        {
            CARRO nuevo1 = new CARRO(marc1, pue1, ccmot1);
            CARRO nuevo2 = new CARRO(marc2, pue2, ccmot2);
            NODO insert1 = new NODO(nuevo1);
            NODO insert2 = new NODO(nuevo2);

            if (this.prim == null)
            {
                this.prim = insert1;
            }
            else
            {
                this.prim = insert2;
                insert1.sig = insert2;
                insert2.ant = insert1;
                insert2 = ult;


            }


        }
        public void mostrar()
        {
            NODO actual = prim;
            while (actual != null)
            {
                Console.WriteLine(actual.dato);
                actual = actual.sig;
            }
        }
        public string Tostring()
        {
            string motrar = "";
            NODO actual = prim;
            while (actual != null)
            {
                motrar += actual.ToString();
            }
            return motrar;
        }
        public void LsitaSegunPuerta(int min, int max)
        {
            NODO actual = prim;
            while (actual != null)
            {
                if (actual.dato.puertas <= max && actual.dato.puertas >= min)
                {
                    Console.WriteLine(actual.dato);
                }
                actual = actual.sig;
            }

        }
        public void eliminarp()
        {

            NODO actual = prim;
            if (actual != null)
            {
                prim = ult = actual;
            }
            while (actual.sig != null)
            {
                
                actual = actual.sig;
            }
            if (actual.sig == null)
            {
                actual.ant = ult;
                ult.ant.sig = ult.sig;
                ult.sig.ant = ult.ant;
            }
            
        }
        
        public void mezclaPYI()
        {
            NODO actual = prim;


        }

    }
}
