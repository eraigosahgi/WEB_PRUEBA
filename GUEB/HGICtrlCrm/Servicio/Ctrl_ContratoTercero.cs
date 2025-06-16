using HGICtrlGeneral.Terceros;
using HGICtrlUtilidades;
using HGIData.ControllerSql;
using HGIData.HGIServiciosWeb;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlCrm.Servicio
{
    public class Ctrl_ContratoTercero : BaseObject<TblReferenciasTercero>
    {

        #region Constructores 

        public Ctrl_ContratoTercero(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene los contratos de los terceros
        /// </summary>
        /// <param name="nit_tercero">nit_tercero</param>
        /// <param name="aplicativo">aplicativo</param>
        /// <returns>Contratos de los terceros</returns>
        public List<TblReferenciasTercero> ConsultarLista(string nit_tercero, string aplicativo)
        {
            try
            {
                var contratos = (from contrato in context.TblReferenciasTercero
                                 join tercero in context.TblTerceros on contrato.StrTercero equals tercero.StrIdTercero
                                 where (tercero.StrIdTercero.Equals(nit_tercero) || nit_tercero.Equals("*"))
                                 && (contrato.StrReferencia.Equals(aplicativo) || aplicativo.Equals("*"))
                                 && (contrato.IntEmpresa == autenticacion.App_Parametros.UsuarioModoContable)
                                 orderby contrato.StrTercero
                                 select contrato).ToList();

                return contratos;
            }
            catch (Exception exec)
            {
                throw new ApplicationException(exec.Message);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de los contratos de los terceros por fechas
        /// </summary>
        /// <param name="nit_tercero">nit_tercero</param>
        /// <param name="aplicativo">aplicativo</param>
        /// <param name="fecha_inicial">fecha_inicial</param>
        /// <param name="fecha_final">fecha_final</param>
        /// <returns>Contratos de los terceros por fechas</returns>
        public List<TblReferenciasTercero> ObtenerPorFechas(string nit_tercero, string aplicativo, DateTime fecha_inicial, DateTime fecha_final)
        {
            try
            {
                var contratos = (from contrato in context.TblReferenciasTercero
                                 join tercero in context.TblTerceros on contrato.StrTercero equals tercero.StrIdTercero
                                 where (tercero.StrIdTercero.Equals(nit_tercero) || nit_tercero.Equals("*"))
                                 && (contrato.StrReferencia.Equals(aplicativo) || aplicativo.Equals("*"))
                                 && (contrato.IntEmpresa == autenticacion.App_Parametros.UsuarioModoContable)
                                 && (contrato.DatFechaI >= fecha_inicial && contrato.DatFechaI <= fecha_final)
                                 && (contrato.DatFechaF <= fecha_final && contrato.DatFechaF >= fecha_inicial)
                                 orderby contrato.StrTercero
                                 select contrato).ToList();

                return contratos;
            }
            catch (Exception exec)
            {
                throw new ApplicationException(exec.Message);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de los contratos vigentes
        /// </summary>
        /// <param name="nit_tercero">nit_tercero</param>
        /// <param name="aplicativo">aplicativo</param>
        /// <returns>Contratos vigentes</returns>
        public List<TblReferenciasTercero> ObtenerContratosVigentes(string nit_tercero, string aplicativo)
        {
            try
            {
                DateTime fecha_actual = Cl_Fecha.GetFecha().Date;

                var contratos = (from contrato in context.TblReferenciasTercero
                                 join tercero in context.TblTerceros on contrato.StrTercero equals tercero.StrIdTercero
                                 where (tercero.StrIdTercero.Equals(nit_tercero) || nit_tercero.Equals("*"))
                                 && (contrato.StrReferencia.Equals(aplicativo) || aplicativo.Equals("*"))
                                 && (contrato.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                 && (fecha_actual >= contrato.DatFechaI && fecha_actual <= contrato.DatFechaF)
                                 orderby contrato.StrTercero
                                 select contrato).ToList();

                return contratos;
            }
            catch (Exception exec)
            {
                throw new ApplicationException(exec.Message);
            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista del Contrato tercero detallado
        /// </summary>
        /// <param name="nit_tercero">nit_tercero</param>
        /// <param name="aplicativo">aplicativo</param>
        /// <returns>Lista del Contrato tercero detallado</returns>
        public List<ContratoTerceroDetallado> ObtenerDetallada(string nit_tercero, string aplicativo)
        {
            try
            {
                Ctrl_Terceros _terceros = new Ctrl_Terceros(autenticacion);
                Ctrl_Referencias _referencia = new Ctrl_Referencias(autenticacion);

                List<ContratoTerceroDetallado> _reporte = (from _contrato in context.TblReferenciasTercero
                                                           join _tercero in context.TblTerceros on _contrato.StrTercero equals _tercero.StrIdTercero
                                                           where (_tercero.StrIdTercero.Equals(nit_tercero) || nit_tercero.Equals("*"))
                                                           && (_contrato.StrReferencia.Equals(aplicativo) || aplicativo.Equals("*"))
                                                           && (_contrato.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                                           select new { _contrato, _tercero })
                                                   .AsEnumerable()
                                                   .Select(par => new ContratoTerceroDetallado
                                                   {
                                                       Tercero = _terceros.ObtenerTercero(par._tercero.StrIdTercero),
                                                       Empresa = par._contrato.IntEmpresa,
                                                       Cantidad = par._contrato.IntCantidad,
                                                       Comentario = par._contrato.StrComentario,
                                                       Documento = (par._contrato.IntDocumento != null) ? par._contrato.IntDocumento : 0,
                                                       FechaFinal = par._contrato.DatFechaF ?? DateTime.MinValue,
                                                       FechaInicial = par._contrato.DatFechaI,
                                                       Porcentaje = par._contrato.IntPorcentaje,
                                                       ReferenciaTercero = _referencia.ObtenerReferencia(par._contrato.StrReferencia),
                                                       Renovacion = par._contrato.IntRenovacion ?? false
                                                   })
                                                   .ToList();
                
                return _reporte;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}
