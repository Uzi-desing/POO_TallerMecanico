using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TallerMecanico
{
    public class Moto : Vehiculo
    {
        //Propiedades Propias
        public int Cilindrada { get; private set; }

        //Constructor
        public Moto(string patente, string marca, string modelo, string motor, bool motorEncendido, int anioFabrica, int velocidadMaxima, int cilindrada)
            : base(patente, marca, modelo, motor, motorEncendido, anioFabrica, velocidadMaxima)
        {
            this.Cilindrada = (cilindrada < 50 || cilindrada > 2500) ? throw new ArgumentException("Cilindrada < 50 o Cilindrida > 2500") : cilindrada;
        }

        //Metodos
        public override string ObtenerDatos()
        {
            return $"{base.ObtenerDatos()} Cilindrada: {Cilindrada}cc";
        }

        public int AumentarCilindrada(int cantidadCC)
        {
            int sumaCilindrida = Cilindrada + cantidadCC;
            return Cilindrada = (sumaCilindrida > 2500) ? Cilindrada : sumaCilindrida;
        }

        public int DisminuirCilindrada(int cantidadCC)
        {
            int restaCilindrida = Cilindrada - cantidadCC;
            return Cilindrada = (restaCilindrida < 50) ? Cilindrada : restaCilindrida;
        }
    }
}
