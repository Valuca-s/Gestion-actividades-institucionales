using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_actividades_institucionales
{

    public class Seminario : EventoAcademico
    {
        //El seminario dura máximo 8 horas, puede tener costo, permite inscripción hasta 1 semana antes y otorga certificado con horas académicas

        private int duracion;
        public int Duracion
        {
            get
            {
                return duracion;
            }
            set
            {
                if (value >= 8 && value < 0)
                {
                    throw new ArgumentException("Duracion no valida");
                }
                duracion = value;
            }


        }
    }
}
