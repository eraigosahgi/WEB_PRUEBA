using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ActivoFijo
    {
        public short Empresa { get; set; }
        public string IdActivo { get; set; }
        public string Descripcion { get; set; }
        public string Tercero { get; set; }
        public System.DateTime Fecha { get; set; }
        public int ValorAdquisicion { get; set; }
        public string ActivoPrincipal { get; set; }
        public string Grupo { get; set; }
        public string Sucursal { get; set; }
        public string SubcentroCosto { get; set; }
        public string CentroCosto { get; set; }
        public string Serie { get; set; }
        public string Responsable { get; set; }
        public string Garantia { get; set; }
        public string Pignoracion { get; set; }
        public string Observaciones { get; set; }
        public string CuentaActivo { get; set; }
        public string CuentaDepreciacion { get; set; }
        public decimal ValorDepreciacion { get; set; }
        public string CuentaGasto { get; set; }
        public int Tiempo { get; set; }
        public decimal Valor { get; set; }
        public decimal ValorDepreciacionPeriodo { get; set; }
        public decimal ValorPorDepreciar { get; set; }
        public string CuentaActivoNIIF { get; set; }
        public string CuentaDepreciacionNIIF { get; set; }
        public string CuentaGastoNIIF { get; set; }
        public string CuentaDesmantelamientoNIIF { get; set; }
        public string CuentaDesmantelamientoGastoNIIF { get; set; }
        public int MetodoNIIF { get; set; }
        public string VariableNIIF { get; set; }
        public int VidaUtilNIIF { get; set; }
        public decimal ValorNIIF { get; set; }
        public decimal ValorDepreciacionNIIF { get; set; }
        public decimal ValorDepreciacionPeriodoNIIF { get; set; }
        public decimal ValorPorDepreciarNIIF { get; set; }
        public decimal ValorResidualNIIF { get; set; }
        public decimal ValorDesmantelamientoNIIF { get; set; }

        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// /// <param name="_objeto" type="TblConActivos">objeto de base de datos</param>
        /// <returns type="objeto_bd">objeto de servicios</returns>
        public static ActivoFijo Convertir(TblConActivos objeto_bd)
        {
            try
            {
                ActivoFijo retorno = new ActivoFijo();
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblConActivos", "GrupoActivo"));

                retorno.Empresa = objeto_bd.IntEmpresa;
                //retorno.Idretorno = objeto_bd.StrIdretorno;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.Tercero = objeto_bd.StrTercero;
                retorno.Fecha = objeto_bd.DatFecha;
                retorno.ValorAdquisicion = objeto_bd.IntVrAdquisicion;
                //retorno.retornoPrincipal = objeto_bd.StrretornoPpal;
                retorno.Grupo = objeto_bd.StrGrupo;
                retorno.Sucursal = objeto_bd.StrSucursal;
                retorno.SubcentroCosto = objeto_bd.StrSubCCosto;
                retorno.CentroCosto = objeto_bd.StrCCosto;
                retorno.Serie = objeto_bd.StrSerie;
                retorno.Responsable = objeto_bd.StrResponsable;
                retorno.Garantia = objeto_bd.StrGarantia;
                retorno.Pignoracion = objeto_bd.StrPignoracion;
                retorno.Observaciones = objeto_bd.StrObservaciones;
                //retorno.Cuentaretorno = objeto_bd.StrCuentaretorno;
                retorno.CuentaDepreciacion = objeto_bd.StrCuentaDep;
                retorno.CuentaGasto = objeto_bd.StrCuentaGasto;
                retorno.Tiempo = objeto_bd.IntTiempo;
                retorno.Valor = objeto_bd.IntValor;
                retorno.ValorDepreciacion = objeto_bd.IntVrDepreciacion;
                retorno.ValorDepreciacionPeriodo = objeto_bd.IntVrDepPeriodo;
                retorno.ValorPorDepreciar = objeto_bd.IntVrPorDepreciar;
                //retorno.CuentaretornoNIIF = objeto_bd.StrCuentaretornoNiif;
                retorno.CuentaDepreciacionNIIF = objeto_bd.StrCuentaDepNiif;
                retorno.CuentaGastoNIIF = objeto_bd.StrCuentaGastoNiif;
                retorno.CuentaDesmantelamientoNIIF = objeto_bd.StrCuentaDesmantelamientoNiif;
                retorno.CuentaDesmantelamientoGastoNIIF = objeto_bd.StrCuentaDesmantelamientoGastoNiif;
                retorno.MetodoNIIF = objeto_bd.IntMetodoNiif;
                retorno.VariableNIIF = objeto_bd.IntVariableNiif;
                retorno.VidaUtilNIIF = objeto_bd.IntVidaUtilNiif;
                retorno.ValorNIIF = objeto_bd.IntValorNiif;
                retorno.ValorDepreciacionNIIF = objeto_bd.IntVrDepreciacionNiif;
                retorno.ValorDepreciacionPeriodoNIIF = objeto_bd.IntVrDepPeriodoNiif;
                retorno.ValorPorDepreciarNIIF = objeto_bd.IntVrPorDepreciarNiif;
                retorno.ValorResidualNIIF = objeto_bd.IntVrResidualNiif;
                retorno.ValorDesmantelamientoNIIF = objeto_bd.IntVrDesmantelamientoNiif;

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
        /// <param name="_objeto_serv" type="ActivoFijo">objeto de servicios</param>
        /// <returns type="TblConActivos">objeto de base de datos</returns>
        public TblConActivos Convertir(ActivoFijo objeto_ws)
        {
            try
            {
                TblConActivos retorno = new TblConActivos();
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "ActivoFijo", "TblConActivos"));

               // objeto_ws.Validar();
                retorno.IntEmpresa = objeto_ws.Empresa;
                retorno.StrIdActivo = objeto_ws.IdActivo;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.StrTercero = objeto_ws.Tercero;
                retorno.DatFecha = objeto_ws.Fecha;
                retorno.IntVrAdquisicion = objeto_ws.ValorAdquisicion;
                retorno.StrActivoPpal = objeto_ws.ActivoPrincipal;
                retorno.StrGrupo = objeto_ws.Grupo;
                retorno.StrSucursal = objeto_ws.Sucursal;
                retorno.StrSubCCosto = objeto_ws.SubcentroCosto;
                retorno.StrCCosto = objeto_ws.CentroCosto;
                retorno.StrSerie = objeto_ws.Serie;
                retorno.StrResponsable = objeto_ws.Responsable;
                retorno.StrGarantia = objeto_ws.Garantia;
                retorno.StrPignoracion = objeto_ws.Pignoracion;
                retorno.StrObservaciones = objeto_ws.Observaciones;
                retorno.StrCuentaActivo = objeto_ws.CuentaActivo;
                retorno.StrCuentaDep = objeto_ws.CuentaDepreciacion;
                retorno.StrCuentaGasto = objeto_ws.CuentaGasto;
                retorno.IntTiempo = objeto_ws.Tiempo;
                retorno.IntValor = objeto_ws.Valor;
                retorno.IntVrDepreciacion = objeto_ws.ValorDepreciacion;
                retorno.IntVrDepPeriodo = objeto_ws.ValorDepreciacionPeriodo;
                retorno.IntVrPorDepreciar = objeto_ws.ValorPorDepreciar;
                retorno.StrCuentaActivoNiif = objeto_ws.CuentaActivoNIIF;
                retorno.StrCuentaDepNiif = objeto_ws.CuentaDepreciacionNIIF;
                retorno.StrCuentaGastoNiif = objeto_ws.CuentaGastoNIIF;
                retorno.StrCuentaDesmantelamientoNiif = objeto_ws.CuentaDesmantelamientoNIIF;
                retorno.StrCuentaDesmantelamientoGastoNiif = objeto_ws.CuentaDesmantelamientoGastoNIIF;
                retorno.IntMetodoNiif = objeto_ws.MetodoNIIF;
                retorno.IntVariableNiif = objeto_ws.VariableNIIF;
                retorno.IntVidaUtilNiif = objeto_ws.VidaUtilNIIF;
                retorno.IntValorNiif = objeto_ws.ValorNIIF;
                retorno.IntVrDepreciacionNiif = objeto_ws.ValorDepreciacionNIIF;
                retorno.IntVrDepPeriodoNiif = objeto_ws.ValorDepreciacionPeriodoNIIF;
                retorno.IntVrPorDepreciarNiif = objeto_ws.ValorPorDepreciarNIIF;
                retorno.IntVrResidualNiif = objeto_ws.ValorResidualNIIF;
                retorno.IntVrDesmantelamientoNiif = objeto_ws.ValorDesmantelamientoNIIF;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
