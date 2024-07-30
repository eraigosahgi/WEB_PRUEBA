using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HgiCrmPuntos.PuntosColombia
{
    /// <summary>
    /// Objeto para almacenar las opciones permitidas de un usuario según Status en Puntos Colombia
    /// Puntos colombia retornara 2 Status, uno de la cuenta y otro del usuario y en base a esto, se podran ejecutar estas operaciones.
    /// </summary>
    public class OperacionesPC
    {
        public bool Redimir { get; set; }
        public bool Acumular { get; set; }
        public bool AnularRedencion { get; set; }
        public bool AnularAcumulacion { get; set; }
    }
}
