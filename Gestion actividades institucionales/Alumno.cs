using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_actividades_institucionales
{
    public class Alumno
    {
        //Los estudiantes requieren inscripción con 1 mes de anticipación
        private string nombre;
        public string Nombre
        {
            get 
            {
                return nombre;
            }
            set
            {
                if (value == "")
                {
                    throw new ArgumentException("Nombre no puede estar vacio");
                }
                nombre = value;
            }
        }

        private int dni;
        public int Dni
        {
            get
            {
                return dni;
            }
            set
            {
                if (value < 0 || value == null)
                {
                    throw new ArgumentException("Dni incorrecto");
                }
                dni = value;
            }
        }
    }
}
