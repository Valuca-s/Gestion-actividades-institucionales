using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_actividades_institucionales
{
    public abstract class EventoAcademico
    {
        // código, título, fecha, organizador, lugar, capacidad máxima
        private int codigo;
        public int Codigo
        {
            get 
            {
                return codigo;
            }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("No puede estar vacio");
                }
                codigo = value;
            }
        }

        private string titulo;
        public string Titulo
        {
            get
            {
                return titulo;
            }
            set
            {
                if (value == "")
                {
                    throw new ArgumentNullException("Titulo no puede estar vacio");
                }
                titulo = value;
            }
        }

        private DateTime fecha; 
        public DateTime Fecha
        {
            get
            {
                return fecha;
            }
            set
            {
                if (value < DateTime.Now)
                {
                    throw new InvalidTimeZoneException("Fecha expirada");
                }
                fecha = value;
            }
        }

        private string organizador;
        public string Organizador
        {
            get
            {
                return organizador;
            }
            set
            {
                if (value == "")
                {
                    throw new ArgumentNullException("El organizador no va vacio");
                }
                organizador = value;
            }
        }

        private string lugar;
        public string Lugar
        {
            get
            {
                return lugar;
            }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("no puede estar vavio");
                }
                titulo = value;
            }

        }

        private int capacidadMaxima;
        public int CapacidadMaxima
        {
            get
            {
                return capacidadMaxima;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("La capacidad no puede ser negativa");
                }
                capacidadMaxima = value;
            }
        }

        private int costo;
        public int Costo
        {
            get
            {
                return costo;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("El costo no puede ser negativo");
                }
                costo = value;
            }
        }


        public override string ToString()
        {
            return $"el titulo es: {titulo}";
        }

    
    }
}
