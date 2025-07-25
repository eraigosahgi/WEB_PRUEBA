using FworkHgi;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlAdministrativo.Informes
{
    public class Ctrl_TransaccionesPC : BaseObject<TblTransaccionesPuntosColombia>
    {
        #region Constructores 

        public Ctrl_TransaccionesPC(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        #endregion

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene las transacciones de Puntos Colombia
        /// </summary>
        /// <param name="Compania">Compania</param>
        /// <param name="EmpresaActual">EmpresaActual</param>
        /// <param name="NitEmpresa">NitEmpresa</param>
        /// <param name="RutaWS">RutaWS</param>
        /// <param name="fecha_inicio">fecha_inicio</param>
        /// <param name="fecha_fin">fecha_fin</param>
        /// <returns>Objeto anonimo con las transacciones de Puntos Colombia</returns>
        public object Obtener(string Compania, int EmpresaActual, string NitEmpresa, string RutaWS, DateTime fecha_inicio, DateTime fecha_fin)
        {
            try
            {

                fecha_inicio = fecha_inicio.Date;
                fecha_fin = new DateTime(fecha_fin.Year, fecha_fin.Month, fecha_fin.Day, 23, 59, 59, 999);

                    ObjVariablesGlobales obj_variables_globales = null;

                string Request = Cl_Dms.ObtenerCarpeta(FworkHgi.Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos", ref obj_variables_globales), NitEmpresa, Compania, EmpresaActual, Cl_Dms.DmsTipo.PuntosColombiaRequest);

                string Ruta_Base_Peticion = string.Format("{0}", Cl_Dms.ObtenerUrl(RutaWS, NitEmpresa, Compania, EmpresaActual, Cl_Dms.DmsTipo.PuntosColombiaRequest));
                string Ruta_Base_Respuesta = string.Format("{0}", Cl_Dms.ObtenerUrl(RutaWS, NitEmpresa, Compania, EmpresaActual, Cl_Dms.DmsTipo.PuntosColombiaResponse));

                var transaccionesBD = (from transaccionesPC in context.TblTransaccionesPuntosColombia
                                       join documento in context.TblDocumentos on
                                       new { transaccionesPC.IntTransaccion, transaccionesPC.IntDocumento }
                                       equals new { documento.IntTransaccion, documento.IntDocumento }
                                       join terceros in context.TblTerceros on documento.StrTercero equals terceros.StrIdTercero
                                       where transaccionesPC.IntIdEmpresa == EmpresaActual
                                       && transaccionesPC.DatFechaHora >= fecha_inicio
                                       && transaccionesPC.DatFechaHora <= fecha_fin
                                       select new
                                       {
                                           transaccionesPC.StrCodUnicoTransac,
                                           transaccionesPC.IntIdEmpresa,
                                           documento.IntEmpresa,
                                           transaccionesPC.IntTipoTransaccion,
                                           transaccionesPC.IntDocumento,
                                           transaccionesPC.DatFechaHora,
                                           transaccionesPC.StrdocumentNo,
                                           terceros.StrNombre,
                                           documento.StrTercero,
                                           transaccionesPC.IntExitoso,
                                           transaccionesPC.IntValorTotal,
                                           transaccionesPC.ResultCode,
                                           transaccionesPC.IntTotalPrice,
                                           transaccionesPC.InttotalCashRedeemed,
                                           transaccionesPC.IntPointRedeemed,
                                           transaccionesPC.IntpointsEarned,
                                           transaccionesPC.IdTransaccion
                                       }).AsEnumerable() // Aquí se ejecuta la consulta y todo lo siguiente ocurre en memoria
                                       .Select(t => new
                                       {
                                           Codigo = t.StrCodUnicoTransac,
                                           t.IntIdEmpresa,
                                           t.IntEmpresa,
                                           documento = (t.IntTipoTransaccion == 4 ? "C" : "") + t.IntDocumento.ToString(),
                                           FechaHora = t.DatFechaHora,
                                           TerceroNo = t.StrdocumentNo,
                                           Tercero = t.StrNombre,
                                           Tercero2 = t.StrTercero,
                                           TipoTransaccion = (t.IntTipoTransaccion == 2) ? "Redención" :
                                                             (t.IntTipoTransaccion == 3) ? "Acumulación" :
                                                             (t.IntTipoTransaccion == 4) ? "Anulación" : "Desconocido",
                                           Resultado = t.IntExitoso ? "Exitoso" : "Fallido",
                                           Valor = t.IntValorTotal,
                                           t.ResultCode,
                                           TotalPrice = t.IntTotalPrice,
                                           Redencion = t.InttotalCashRedeemed,
                                           PuntosRedimidos = t.IntPointRedeemed,
                                           PuntosAcumulados = t.IntpointsEarned,
                                           RutaPeticion = $"{Ruta_Base_Peticion}/{t.IdTransaccion}.json",
                                           RutaRespuesta = $"{Ruta_Base_Respuesta}/{t.IdTransaccion}.json"
                                       })
                                       .OrderBy(x => x.FechaHora)
                                       .ToList();

                //.Where(x => x.IntEmpresa == x.IntIdEmpresa))

                return transaccionesBD;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        #endregion

    }
}
