using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Contrato
    {
        public string Empleado { get; set; }
        public short ContratoEmpleado { get; set; }
        public short TipoContrato { get; set; }
        public string TipoCotizante { get; set; }
        public DateTime FechaIngreso { get; set; }
        public System.Nullable<System.DateTime> VenceContrato { get; set; }
        public decimal SalarioActual { get; set; }
        public System.Nullable<System.DateTime> FechaRetiro { get; set; }
        public string MotivoRetiro { get; set; }
        public short Estado { get; set; }
        public string TipoContratoTexto
        {
            get
            {
                switch (TipoContrato)
                {
                    case 1: return "Indefinido";
                    case 2: return "Fijo";
                    case 3: return "Terminación/Obra";
                    default: return "";
                }
            }
        }


        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="objeto_bd" type="TblEmpleadosContratos">objeto de base de datos</param>
		/// <returns type="Contrato">objeto de servicios</returns>
		public Contrato Convertir(TblEmpleadosContratos objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblEmpleadosContratos", "Contrato"));

                Contrato retorno = new Contrato()
                {
                    Empleado = objeto_bd.StrEmpleado,
                    ContratoEmpleado = objeto_bd.IntContrato,
                    Estado = objeto_bd.IntEstado,
                    FechaIngreso = objeto_bd.datFecIngreso,
                    FechaRetiro = objeto_bd.DatFecRetiro,
                    MotivoRetiro = objeto_bd.StrMotivoRetiro,
                    SalarioActual = objeto_bd.IntSalarioActual,
                    TipoContrato = objeto_bd.IntTipoContrato,
                    TipoCotizante = objeto_bd.StrTipoCotizante,
                    VenceContrato = objeto_bd.DatVenceContrato
                };

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a un objeto de base de datos
        /// </summary>
        /// <param name="objeto_ws" type="Contrato">objeto de servicio</param>
        /// <returns type="TblEmpleadosContratos">objeto de base de datos</returns>
        public TblEmpleadosContratos Convertir(Contrato objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Contrato", "Contrato"));

                TblEmpleadosContratos retorno = new TblEmpleadosContratos();

                objeto_ws.Empleado = retorno.StrEmpleado;
                objeto_ws.ContratoEmpleado = retorno.IntContrato;
                objeto_ws.Estado = retorno.IntEstado;
                objeto_ws.FechaIngreso = retorno.datFecIngreso;
                objeto_ws.FechaRetiro = retorno.DatFecRetiro;
                objeto_ws.MotivoRetiro = retorno.StrMotivoRetiro;
                objeto_ws.SalarioActual = retorno.IntSalarioActual;
                objeto_ws.TipoContrato = retorno.IntTipoContrato;
                objeto_ws.TipoCotizante = retorno.StrTipoCotizante;
                objeto_ws.VenceContrato = retorno.DatVenceContrato;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
