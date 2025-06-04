using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class OportunidadesEntradas : OportunidadesEntradasBase
    {
        public string Marca { get; set; }
        public string Presupuesto { get; set; }
        public string Vendedor { get; set; }
        public string Fuentes { get; set; }
        public string Oportunidad { get; set; }
        public string Edad { get; set; }
        public string Interes { get; set; }
        public string Tercero { get; set; }
        public Error Error { get; set; }
        public string ArticuloParaDescripcion { get; set; }
        public string SexoDescripcion { get; set; }
        public string DescripcionLinea { get; set; }
        public string DescripcionMarca { get; set; }
        public string DescripcionPesupuesto { get; set; }
        public string DescripcionVendedor { get; set; }
        public string DescripcionFuente { get; set; }
        public string DescripcionEdad { get; set; }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="entradas" type="TblOportunidadesEntradas">objeto de base de datos</param>
        /// <returns type="OportunidadesEntradas">objeto de servicios</returns>
        public OportunidadesEntradas Convertir(TblOportunidadesEntradas objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd ", "TblOportunidadesEntradas"));

                OportunidadesEntradas retorno = new OportunidadesEntradas();
                retorno.Edad = objeto_bd.StrEdad;
                retorno.Interes = objeto_bd.StrReferenciaLinea;
                retorno.Marca = objeto_bd.StrReferenciaMarca;
                retorno.Presupuesto = objeto_bd.StrPresupuesto;
                retorno.Vendedor = objeto_bd.StrVendedor;
                retorno.Fuentes = objeto_bd.StrFuente;
                retorno.Oportunidad = objeto_bd.StrOportunidad;
                retorno.Tercero = objeto_bd.StrTercero;
                retorno.Codigo = objeto_bd.IdEntrada;
                retorno.Sexo = objeto_bd.BolSexo;
                retorno.ArticuloPara = objeto_bd.IntArticuloPara;
                retorno.Fecha = (objeto_bd.DatFecha.HasValue) ? objeto_bd.DatFecha.Value : new DateTime(1900, 1, 1);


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
        /// <param name="_objeto_serv" type="OportunidadesEntradas">objeto de servicios</param>
        /// <returns type="TblOportunidadesEntradas">objeto de base de datos</returns>
        public TblOportunidadesEntradas Convertir(OportunidadesEntradas objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "TblOportunidadesEntradas"));

                TblOportunidadesEntradas retorno = new TblOportunidadesEntradas();

                retorno.StrEdad = objeto_ws.Edad;
                retorno.StrReferenciaLinea = objeto_ws.Interes;
                retorno.StrReferenciaMarca = objeto_ws.Marca;
                retorno.StrPresupuesto = objeto_ws.Presupuesto;
                retorno.StrVendedor = objeto_ws.Vendedor;
                retorno.StrFuente = objeto_ws.Fuentes;
                retorno.StrOportunidad = objeto_ws.Oportunidad;
                retorno.StrTercero = objeto_ws.Tercero;
                retorno.IdEntrada = objeto_ws.Codigo;
                retorno.BolSexo = objeto_ws.Sexo;
                retorno.IntArticuloPara = objeto_ws.ArticuloPara;
                retorno.DatFecha = objeto_ws.Fecha;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
