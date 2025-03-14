using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Oportunidades : OportunidadesBase
    {
        public string Cargo { get; set; }
        public string Usuario { get; set; }
        public string ProveedorActual { get; set; }
        public string CodigoFuente { get; set; }
        public string CodigoVendedor { get; set; }
        public string Parametro1 { get; set; }
        public string Parametro2 { get; set; }
        public string ProveedorCompetidor { get; set; }
        public string CodigoEstado { get; set; }
        public string CodigoCausa { get; set; }
        public string Resultado { get; set; }
        public List<Agenda> Actividades { get; set; }
        public string CodigoTercero { get; set; }

        /// <summary>
		/// convierte un objeto de base de datos a un objeto de servicios.
		/// </summary>
		/// <param name="objeto_bd">objeto de base de datos</param>
		/// <returns></returns>
		public Oportunidades Convertir(TblOportunidades objeto_bd)
        {
            try
            {
                Oportunidades retorno = new Oportunidades();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "TblOportunidades"));

                //retorno.CodigoOportunidad = objeto_bd.IdOportunidad;
                retorno.Cargo = objeto_bd.Cargo;
                retorno.CodigoCausa = objeto_bd.Causa;
                //retorno.FechaCierreEst = (objeto_bd.CierreEst.HasValue) ? objeto_bd.CierreEst.Value : new DateTime(1900, 1, 1);
                //retorno.Contacto = objeto_bd.Contacto;
                //retorno.Contacto2 = objeto_bd.Contacto2;
                //retorno.Direccion = objeto_bd.Direccion;
                //retorno.Email = objeto_bd.Email;
                retorno.CodigoEstado = (!string.IsNullOrWhiteSpace(objeto_bd.Estado)) ? objeto_bd.Estado : string.Empty;
                //retorno.Fecha = (objeto_bd.Fecha.HasValue) ? objeto_bd.Fecha.Value : new DateTime(1900, 1, 1);
                //retorno.FechaCierre = (objeto_bd.FechaCierre.HasValue) ? objeto_bd.FechaCierre.Value : new DateTime(1900, 1, 1);
                retorno.CodigoFuente = objeto_bd.Fuente;
                //retorno.Interes = objeto_bd.Interes;
                //retorno.Nombre = objeto_bd.Nombre;
                retorno.Parametro1 = objeto_bd.Parametro1;
                retorno.Parametro2 = objeto_bd.Parametro2;
                retorno.ProveedorActual = objeto_bd.PrActual;
                retorno.ProveedorCompetidor = objeto_bd.PrCompetidor;
                //retorno.Presupuesto = (objeto_bd.Presupuesto.HasValue) ? objeto_bd.Presupuesto.Value : 0;
                retorno.Resultado = objeto_bd.Resultado;
                //retorno.Satisfaccion = (objeto_bd.Satisfaccion.HasValue) ? objeto_bd.Satisfaccion.Value : 0;
                //retorno.TelefonolContacto2 = objeto_bd.TelContacto2;
                //retorno.Telefono = objeto_bd.Telefono;
                retorno.CodigoVendedor = objeto_bd.Vendedor;
                retorno.Usuario = objeto_bd.Usuario;
                //retorno.Empresa = (objeto_bd.Empresa.HasValue) ? objeto_bd.Empresa.Value : 0;
                //retorno.Observaciones = objeto_bd.Observaciones;
                retorno.CodigoTercero = objeto_bd.StrTercero;
                //retorno.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;

                return retorno;

            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <returns type="TblOportunidades">objeto de base de datos</returns>
        public TblOportunidades Convertir(Oportunidades _objeto_serv)
        {
            try
            {
                if (_objeto_serv == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "_objeto_serv", "Oportunidades"));

                TblOportunidades retorno = new TblOportunidades();

                //retorno.IdOportunidad = _objeto_serv.CodigoOportunidad;
                retorno.Cargo = _objeto_serv.Cargo;
                retorno.Causa = _objeto_serv.CodigoCausa;
                //retorno.CierreEst = _objeto_serv.FechaCierreEst;
                //retorno.Contacto = _objeto_serv.Contacto;
                //retorno.Contacto2 = _objeto_serv.Contacto2;
                //retorno.Direccion = _objeto_serv.Direccion;
                //retorno.Email = _objeto_serv.Email;
                retorno.Estado = _objeto_serv.CodigoEstado;
                //retorno.Fecha = _objeto_serv.Fecha;
                //retorno.FechaCierre = _objeto_serv.FechaCierre;
                retorno.Fuente = _objeto_serv.CodigoFuente;
                //retorno.Interes = _objeto_serv.Interes;
                //retorno.Nombre = _objeto_serv.Nombre;
                retorno.Parametro1 = _objeto_serv.Parametro1;
                retorno.Parametro2 = _objeto_serv.Parametro2;
                retorno.PrActual = _objeto_serv.ProveedorActual;
                retorno.PrCompetidor = _objeto_serv.ProveedorCompetidor;
                //retorno.Presupuesto = _objeto_serv.Presupuesto;
                retorno.Resultado = _objeto_serv.Resultado;
                //retorno.Satisfaccion = _objeto_serv.Satisfaccion;
                //retorno.TelContacto2 = _objeto_serv.TelefonolContacto2;
                //retorno.Telefono = _objeto_serv.Telefono;
                retorno.Vendedor = _objeto_serv.CodigoVendedor;
                retorno.Usuario = _objeto_serv.Usuario;
                //retorno.Empresa = _objeto_serv.Empresa;
                //retorno.Observaciones = _objeto_serv.Observaciones;
                retorno.StrTercero = _objeto_serv.CodigoTercero;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
