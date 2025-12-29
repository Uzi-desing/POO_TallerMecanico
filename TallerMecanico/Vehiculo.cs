using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TallerMecanico
{
    public abstract class Vehiculo
    {
        //Atributos
        public string Patente {  get; private set; }
        public string Marca { get; private set; }
        public string Modelo { get; private set; }
        public string Motor { get; protected set; }
        public bool MotorEncendido { get; private set; }
        public int AnioFabrica {  get; private set; }
        public int VelocidadMaxima { get; protected set; }

        //Constructor
        protected Vehiculo(string patente, string marca, string modelo, string motor, bool motorEncendido ,int anioFabrica, int velocidadMaxima)
        {
            this.Patente = patente;
            this.Marca = marca;
            this.Modelo = modelo;
            this.Motor = motor;
            this.MotorEncendido = motorEncendido;
            this.AnioFabrica = (anioFabrica < 1885) ? throw new ArgumentException("Fecha menor a 1885") : anioFabrica;
            this.VelocidadMaxima = (velocidadMaxima <= 0) ? throw new ArgumentException("velocidad maxima < 1") : velocidadMaxima;
        }

        //Metodos
        public virtual string ObtenerDatos()
        {
            return $"Patente: {Patente} | Marca: {Marca} | Modelo: {Modelo} | Motor: {Motor} | Año de Fabrica: {AnioFabrica} | Velocidad Maxima: {VelocidadMaxima} |";
        }

        public int CalcularAntiguedad()
        {
            int anioActual = DateTime.Now.Year; 
            return (anioActual < AnioFabrica) ? 0 : (anioActual - AnioFabrica);
        }

        public string ComprobarEstado()
        {
            string estadoMotor = MotorEncendido ? "Motor Encendido" : "Motor Apagado";

            return estadoMotor;
        } 

        public void EncenderMotor()
        {
            if (MotorEncendido == false)
            {
                MotorEncendido = true;
            }
            else
            {
                throw new Exception("Motor ya esta encendido");
            }
        }

        public void ApagarMotor()
        {
            if (MotorEncendido == true)
            {
                MotorEncendido = false;
            }
            else
            {
                throw new Exception("Motor ya esta apagado");
            }
        }
    }
}
