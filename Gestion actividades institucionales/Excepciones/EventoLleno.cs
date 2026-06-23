using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_actividades_institucionales.Excepciones
{
    internal class EventoLleno : Exception
    {
        public EventoLleno(string mensaje) : base(mensaje)
        {

        }
    }
}
