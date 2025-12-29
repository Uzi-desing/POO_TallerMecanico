using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TallerMecanico
{
    public enum Transmision { Manual, Automatico, Semiautomatico}
    public class Auto : Vehiculo
    {
        //Propiedades Propias
        public int CantidadPuertas {  get; private set; }
        public Transmision TipoTransmision { get; private set; }
       
        //Constructor
        public Auto(string patente, string marca, string modelo, string motor, bool motorEncendido, int anioFabrica, int velocidadMaxima,int cantidadPuertas, Transmision transmision) 
            : base(patente, marca, modelo, motor, motorEncendido, anioFabrica, velocidadMaxima)
        {
            this.CantidadPuertas = (cantidadPuertas < 1 || cantidadPuertas > 5)
            ? throw new ArgumentException("La cantidad de puertas debe estar entre 1 y 5")
            : cantidadPuertas;
            this.TipoTransmision = transmision;
        }

        //Metodos
        public override string ObtenerDatos()
        {
            return $"{base.ObtenerDatos()} Cantidad Puertas: {CantidadPuertas} | Transmision: {TipoTransmision}";
        }

        public void ActualizarTransmision(Transmision nuevaTransmision)
        {
            TipoTransmision = nuevaTransmision;
        }
    }
}
