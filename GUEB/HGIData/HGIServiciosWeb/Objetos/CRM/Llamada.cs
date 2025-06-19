using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Llamada
    {
        public DateTime FechaLlamada { get; set; }
        public string Origen { get; set; }
        public string Destino { get; set; }
        public string ContextoDestino { get; set; }
        public string Canal { get; set; }
        public int Duracion { get; set; }
        public string Disposicion { get; set; }
        public string Identificador { get; set; }

        #region convertir
        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="llamada">objeto de base de datos</param>
        /// <returns type="cdr">objeto de servicios</returns>
        public Llamada Convertir(cdr llamadas)
        {
            try
            {
                if (llamadas == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "llamada", "cdr"));

                Llamada objeto = new Llamada();

                objeto.FechaLlamada = llamadas.calldate.Value;
                objeto.Canal = llamadas.channel;
                objeto.Identificador = llamadas.clid;
                objeto.ContextoDestino = llamadas.dcontext;
                objeto.Disposicion = llamadas.disposition;
                objeto.Destino = llamadas.dst;
                objeto.Duracion = llamadas.duration;
                objeto.Origen = llamadas.src;
                objeto.Identificador = llamadas.uniqueid;

                return objeto;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="_objeto_serv" type="cdr">objeto de servicios</param>
        /// <returns type="cdr">objeto de base de datos</returns>
        public cdr Convertir(Llamada _objeto_serv)
        {
            try
            {
                if (_objeto_serv == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "_objeto_serv", "llamada"));

                cdr llamadas = new cdr();

                llamadas.uniqueid = _objeto_serv.Identificador;
                llamadas.src = _objeto_serv.Origen;
                llamadas.duration = _objeto_serv.Duracion;
                llamadas.dst = _objeto_serv.Destino;
                llamadas.disposition = _objeto_serv.Disposicion;
                llamadas.dcontext = _objeto_serv.ContextoDestino;
                llamadas.clid = _objeto_serv.Identificador;
                llamadas.channel = _objeto_serv.Canal;
                llamadas.calldate = _objeto_serv.FechaLlamada;
                llamadas.accountcode = string.Empty;
                llamadas.userfield = string.Empty;

                return llamadas;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}
