using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
   public  class PagoDetallado
    {
        public Empresa Empresa { get; set; }
        public Tercero Tercero { get; set; }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicio
        /// </summary>
        /// <param name="objeto_bd">objeto de base de datos</param>
        /// <param name="objeto_completo">indica si convierte el objeto con detalles (true) o sólo el encabezado (false)</param>
        /// <returns>objeto de servicio</returns>
        public PagoDetallado Convertir(TblDocPagos objeto_bd)
        {
            try
            {

                PagoDetallado retorno = new PagoDetallado();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblDocPagos", "PagoDetallado"));

                // constructor de pago con los objs de ws

                //retorno.Transaccion = objeto_bd.IntTipoRecibo;
                //retorno.Documento = objeto_bd.IntRecibo;
                //retorno.Fecha = objeto_bd.DatFecha;
                //retorno.Vinculado = objeto_bd.IntVinculado;
                //retorno.Recibido = objeto_bd.IntPago.HasValue ? objeto_bd.IntRecibido.Value : 0;
                //retorno.Observaciones = objeto_bd.StrObservaciones;
                //retorno.Estado = objeto_bd.IntEstado.HasValue ? objeto_bd.IntEstado.Value : (short)0;
                //retorno.Ano = objeto_bd.IntAno;
                //retorno.Periodo = objeto_bd.IntPeriodo;
                //retorno.FechaPago = objeto_bd.DatFechaPago;
                //retorno.Beneficiario = objeto_bd.StrBeneficiario;
                //retorno.Pago = objeto_bd.IntPago.HasValue ? objeto_bd.IntPago.Value : 0;
                //retorno.Diferencia = objeto_bd.IntDiferencia.HasValue ? objeto_bd.IntDiferencia.Value : 0;
                //retorno.Exportado = objeto_bd.IntExportado.HasValue ? objeto_bd.IntExportado.Value : (short)0;
                //retorno.Copia = objeto_bd.StrCopia;
                //retorno.FechaGraba = objeto_bd.DatFechaGra.Value;
                //retorno.UsuarioGraba = objeto_bd.StrUsuarioGra;
                //retorno.Caja = objeto_bd.IntCaja;
                //retorno.Impresiones = objeto_bd.Impresiones.HasValue ? objeto_bd.Impresiones.Value : 0;
                //retorno.IdSeguridad = (objeto_bd.IdSeguridad != null) ? objeto_bd.IdSeguridad : Guid.Empty;


                //retorno.MontoEscrito = objeto_bd.IntPago.HasValue ? Numero.EnLetras((double)retorno.Pago.Value, "PESOS") : "";

                //if (objeto_bd.TblDetallePagos.Any() && objeto_completo)
                //    retorno.PagoDetalle = (from detalle_pago in objeto_bd.TblDetallePagos select PagoDetalleBD.Convertir(detalle_pago)).ToList();
                //if (objeto_bd.TblForPagos.Any() && objeto_completo)
                //    retorno.PagoForma = (from forma_pago in objeto_bd.TblForPagos select PagoFormaBD.Convertir(forma_pago)).ToList();
                //if (objeto_bd.TblTerceros != null && objeto_completo)
                //    retorno.Tercero = TerceroBD.Convertir(objeto_bd.TblTerceros);
                //if (objeto_bd.TblTerceros.TblVinculados != null && objeto_completo)
                //    retorno.DescripcionVinculado = VinculadoBD.Convertir(objeto_bd.TblTerceros.TblVinculados.Where(datos => datos.IntIdVinculado.Equals(objeto_bd.IntVinculado)).FirstOrDefault()).Nombre;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }


        }

    }
}
