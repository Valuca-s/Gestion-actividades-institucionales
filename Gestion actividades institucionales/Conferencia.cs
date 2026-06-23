using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_actividades_institucionales
{
    public class Conferencia : EventoAcademico
    {
        //La conferencia dura máximo 3 horas, es gratuita, permite inscripción hasta 1 día antes y otorga certificado de asistencia

        private int duracion;
        public int Duracion
        {
            get
            {
                return duracion;
            }
            set
            {
                if (value >= 3 && value < 0)
                {
                    throw new ArgumentException("La duracion es invalida");
                }
                duracion = value;
            }
        }

        public int Costo = 0;

        private enum CertificadoAsistenciaSeminario
        {
            Asistio,
            NoAsistio
        }
    } 
}
