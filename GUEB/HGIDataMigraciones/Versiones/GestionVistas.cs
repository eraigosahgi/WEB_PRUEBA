using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGIDataMigraciones.Migracion;

namespace HGIDataMigraciones
{
    public class GestionVistas
    {
        /// <summary>
        /// Script para gestión QryCampos
        /// </summary>
        /// <param name="auth"></param>
        public static void QryCampos(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Cl_Version.EstablecerConfiguracionRegional();

                Strsql = "SELECT  o.name AS Tabla" + Environment.NewLine;
                Strsql += ", c.name AS Campo" + Environment.NewLine;
                Strsql += ", c.status AS Autonum" + Environment.NewLine;
                Strsql += "FROM sys.sysobjects AS o " + Environment.NewLine;
                Strsql += "INNER JOIN sys.syscolumns AS c ON o.id = c.id" + Environment.NewLine;

                Cl_FuncionesBD.ActualizaConsulta("QryCampos", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QryCampos: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }


        public static void QryCarteraWeb(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Cl_Version.EstablecerConfiguracionRegional();

                Strsql = "SELECT IntEmpresa" + Environment.NewLine;
                Strsql += ",IntAno" + Environment.NewLine;
                Strsql += ",IntPeriodo" + Environment.NewLine;
                Strsql += ",IntTransaccion" + Environment.NewLine;
                Strsql += ",IntDocumento" + Environment.NewLine;
                Strsql += ",StrClase" + Environment.NewLine;
                Strsql += ",IntCuota" + Environment.NewLine;
                Strsql += ",isnull(StrPrefijo,'') as StrPrefijo" + Environment.NewLine;
                Strsql += ",StrGrupo" + Environment.NewLine;
                Strsql += ",StrTipoCartera" + Environment.NewLine;
                Strsql += ",DatFecha" + Environment.NewLine;
                Strsql += ",DatVencimiento" + Environment.NewLine;
                Strsql += ",DatFechaActual" + Environment.NewLine;
                Strsql += ",CAST(Getdate() AS int) - CAST(DatVencimiento AS int) as IntEdadDoc" + Environment.NewLine;
                Strsql += ",DATEDIFF(day, DatVencimientoDoc, DatFechaActual) as IntEdadDocDoc" + Environment.NewLine;
                Strsql += ",CASE" + Environment.NewLine;
                Strsql += "When CAST(DatFechaActual AS int) - CAST(DatVencimiento AS int) < 0 THEN 1" + Environment.NewLine;
                Strsql += "When CAST(DatFechaActual AS int) - CAST(DatVencimiento AS int) >= 0 and CAST(DatFechaActual AS int) - CAST(DatVencimiento AS int) <= 30 THEN 2" + Environment.NewLine;
                Strsql += "When CAST(DatFechaActual AS int) - CAST(DatVencimiento AS int) > 30 and CAST(DatFechaActual AS int) - CAST(DatVencimiento AS int) <= 60 THEN 3" + Environment.NewLine;
                Strsql += "When CAST(DatFechaActual AS int) - CAST(DatVencimiento AS int) > 60 and CAST(DatFechaActual AS int) - CAST(DatVencimiento AS int) <= 90 THEN 4" + Environment.NewLine;
                Strsql += "When CAST(DatFechaActual AS int) - CAST(DatVencimiento AS int) > 90 and CAST(DatFechaActual AS int) - CAST(DatVencimiento AS int) <= 120 THEN 5" + Environment.NewLine;
                Strsql += "When CAST(DatFechaActual AS int) - CAST(DatVencimiento AS int) > 120  THEN 6" + Environment.NewLine;
                Strsql += "End as IntGrupo" + Environment.NewLine;
                Strsql += ",IntVrDocumento" + Environment.NewLine;
                Strsql += ",IntSaldoI" + Environment.NewLine;
                Strsql += ",IntIngresos" + Environment.NewLine;
                Strsql += ",IntPagos" + Environment.NewLine;
                Strsql += ",IntSaldoF" + Environment.NewLine;
                Strsql += ",IntIntereses" + Environment.NewLine;
                Strsql += "FROM QryCarteraEdad" + Environment.NewLine;

                Cl_FuncionesBD.ActualizaConsulta("QryCarteraWeb", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QryCarteraWeb: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        /// <summary>
        /// Script para gestión QryCdr
        /// </summary>
        /// <param name="auth"></param>
        public static void QryCdr(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Cl_Version.EstablecerConfiguracionRegional();

                Strsql = "Select Replace(Substring(left(Cdr.DstChannel,CHARINDEX('-',Cdr.DstChannel,1) ),5,100),'-', '') as canal" + Environment.NewLine;
                // Strsql += ",*" & vbCrLf
                Strsql += ",CallDate" + Environment.NewLine;
                Strsql += ",ltrim(Rtrim(Src)) as Src" + Environment.NewLine;
                Strsql += ",ltrim(Rtrim(Dst)) as Dst" + Environment.NewLine;
                Strsql += ",ltrim(Rtrim(DContext)) as Dcontext" + Environment.NewLine;
                Strsql += ",ltrim(Rtrim(DstChannel)) as DstChannel" + Environment.NewLine;
                Strsql += ",ltrim(Rtrim(LastApp)) as LastApp" + Environment.NewLine;
                Strsql += ",Duration" + Environment.NewLine;
                Strsql += ",BillSec" + Environment.NewLine;
                Strsql += ",ltrim(Rtrim(Disposition)) as Disposition" + Environment.NewLine;
                Strsql += ",ltrim(Rtrim(AmaFlags)) as Amaflags" + Environment.NewLine;
                Strsql += ",ltrim(Rtrim(UniqueId)) as UniqueId" + Environment.NewLine;
                Strsql += "From Cdr" + Environment.NewLine;

                Cl_FuncionesBD.ActualizaConsulta("QryCdr", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QryCdr: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        /// <summary>
        /// Script para gestión QryDetalleDocumentosCosto
        /// </summary>
        /// <param name="auth"></param>
        public static void QryDetalleDocumentosCosto(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Cl_Version.EstablecerConfiguracionRegional();

                Strsql = "select *   from TblDetalleDocumentos" + Environment.NewLine;
                Strsql += "where IntTransaccion <> '0'" + Environment.NewLine;
                Strsql += "or (inttransaccion = '0' and StrSerie in ('0','1'))" + Environment.NewLine;

                Cl_FuncionesBD.ActualizaConsulta("QryDetalleDocumentosCosto", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QryDetalleDocumentosCosto: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        /// <summary>
        /// Script para gestión QryDetalleDocumentosInv
        /// </summary>
        /// <param name="auth"></param>
        public static void QryDetalleDocumentosInv(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Cl_Version.EstablecerConfiguracionRegional();

                Strsql = "select *  from TblDetalleDocumentos" + Environment.NewLine;
                Strsql += "where IntTransaccion <> '0'" + Environment.NewLine;
                Strsql += "or (inttransaccion = '0' and StrSerie in ('0','2'))" + Environment.NewLine;

                Cl_FuncionesBD.ActualizaConsulta("QryDetalleDocumentosInv", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QryDetalleDocumentosInv: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        /// <summary>
        /// Script para gestión QryDocumentos
        /// </summary>
        /// <param name="auth"></param>
        public static void QryDocumentos(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Cl_Version.EstablecerConfiguracionRegional();

                Strsql = "select 1 as Tipo";
                Strsql += ",IntEmpresa" + Environment.NewLine;
                Strsql += ",IntTransaccion" + Environment.NewLine;
                Strsql += ",IntDocumento" + Environment.NewLine;
                Strsql += ",IntAno" + Environment.NewLine;
                Strsql += ",IntPeriodo" + Environment.NewLine;
                Strsql += ",StrTercero" + Environment.NewLine;
                Strsql += ",IntCaja" + Environment.NewLine;
                Strsql += ",DatFecha" + Environment.NewLine;
                Strsql += ",StrUsuarioGra as StrUsuario" + Environment.NewLine;
                Strsql += ",DatFechaGra as DatFechaGra" + Environment.NewLine;
                Strsql += ",IntTotal as IntValor" + Environment.NewLine;
                Strsql += ",IntNeto as IntNeto" + Environment.NewLine;

                Strsql += "from TblDocumentos" + Environment.NewLine;
                Strsql += "union all" + Environment.NewLine;

                Strsql += "Select 2 as Tipo" + Environment.NewLine;
                Strsql += ",TblForPagos.IntEmpresa" + Environment.NewLine;
                Strsql += ",TblForPagos.IntTipoRecibo as IntTransaccion" + Environment.NewLine;
                Strsql += ",TblForPagos.IntRecibo as IntDocumento" + Environment.NewLine;
                Strsql += ",TblDocPagos.IntAno" + Environment.NewLine;
                Strsql += ",TblDocPagos.IntPeriodo" + Environment.NewLine;
                Strsql += ",TblDocPagos.StrTercero" + Environment.NewLine;
                Strsql += ",IntCaja" + Environment.NewLine;
                Strsql += ",TblDocPagos.DatFecha" + Environment.NewLine;
                Strsql += ",StrUsuarioGra as StrUsuario" + Environment.NewLine;
                Strsql += ",DatFechaGra as DatFechaGra" + Environment.NewLine;

                // Strsql += "--,Sum(TblForPagos.IntValor) as IntTotal"
                // Strsql += "--,Sum(CASE TblForPagos.IntNaturaleza When 1 THEN (IntValor)  ELSE 0 END) AS 'Debito'"
                Strsql += ",Sum(CASE TblForPagos.IntNaturaleza When 1 THEN (IntValor)  ELSE (IntValor * -1) END) AS 'IntValor'" + Environment.NewLine;
                Strsql += ",Sum(CASE TblForPagos.IntNaturaleza When 1 THEN (IntValor)  ELSE (IntValor * -1) END) AS 'IntNeto'" + Environment.NewLine;
                Strsql += "from TblForPagos" + Environment.NewLine;
                Strsql += "Inner Join TblDocPagos on  TblForPagos.IntEmpresa = tblDocPagos.IntEmpresa and TblForPagos.IntTipoRecibo = tblDocPagos.IntTipoRecibo and TblForPagos.IntRecibo = tblDocPagos.IntRecibo" + Environment.NewLine;
                Strsql += "Inner Join TblTransacciones ON TblDocPagos.IntEmpresa = TblTransacciones.IntEmpresa AND TblDocPagos.IntTipoRecibo = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
                Strsql += "WHERE (TblTransacciones.IntCausacion = 2)" + Environment.NewLine;
                Strsql += "Group by" + Environment.NewLine;
                Strsql += "TblForPagos.IntEmpresa" + Environment.NewLine;
                Strsql += ",TblForPagos.IntTipoRecibo" + Environment.NewLine;
                Strsql += ",TblForPagos.IntRecibo" + Environment.NewLine;
                Strsql += ",TblDocPagos.IntAno" + Environment.NewLine;
                Strsql += ",TblDocPagos.IntPeriodo" + Environment.NewLine;
                Strsql += ",TblDocPagos.StrTercero" + Environment.NewLine;
                Strsql += ",IntCaja" + Environment.NewLine;
                Strsql += ",TblDocPagos.DatFecha" + Environment.NewLine;
                Strsql += ",StrUsuarioGra" + Environment.NewLine;
                Strsql += ",DatFechaGra" + Environment.NewLine;

                Cl_FuncionesBD.ActualizaConsulta("QryDocumentos", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QryDocumentos: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        /// <summary>
        /// Script para gestión QryDocumentosTurno
        /// </summary>
        /// <param name="auth"></param>
        public static void QryDocumentosTurno(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                int EmpresaActual = 1;
                try
                {
                    DataTable dt_empresa = GestionPermisos.ObtenerEmpresaUsuario(auth);
                    EmpresaActual = System.Convert.ToByte(dt_empresa.Rows[0]["IntIdEmpresa"]);
                }
                catch (Exception) { EmpresaActual = 1; }

                Strsql = "Select IdDetReg";
                Strsql += ",IntIdRegCaja";
                Strsql += ",StrIdUsuario";
                Strsql += ",DatFecha";
                Strsql += ",IntDocumento";
                Strsql += ",IntTipo";
                Strsql += ",IntValor";
                Strsql += ",StrObs" + Environment.NewLine;
                Strsql += "From TblDetalleMovCaja" + Environment.NewLine;

                Strsql += "union all " + Environment.NewLine;
                Strsql += "Select 1";
                Strsql += ",IntTurno ";
                Strsql += ",StrUsuarioGra";
                Strsql += ",DatFecha";
                Strsql += ",'0'";
                Strsql += ",3";
                Strsql += ",Sum(IntTotal)";
                Strsql += ",'0'" + Environment.NewLine;
                Strsql += "From TblDocumentos" + Environment.NewLine;
                Strsql += "Where IntEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "And IntCartera = 0" + Environment.NewLine;
                Strsql += "Group by intturno,StrUsuarioGra" + Environment.NewLine;
                Strsql += ",DatFecha" + Environment.NewLine;

                Strsql += "union all " + Environment.NewLine;
                Strsql += "Select 1";
                Strsql += ",IntTurno ";
                Strsql += ",StrUsuarioGra";
                Strsql += ",DatFecha";
                Strsql += ",'0'";
                Strsql += ",4";
                Strsql += ",Sum(IntValor * TblTransacciones.IntCuadre) ";
                Strsql += ",'0'" + Environment.NewLine;
                Strsql += "From TblForPagos" + Environment.NewLine;
                Strsql += "Inner Join TblDocPagos On TblForPagos.IntEmpresa = TblDocPagos.IntEmpresa and TblForPagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo and TblForPagos.IntRecibo = TblDocPagos.IntRecibo" + Environment.NewLine;
                Strsql += "Inner Join TblTransacciones On TblDocPagos.IntEmpresa = TblTransacciones.IntEmpresa And  TblDocPagos.IntTipoRecibo = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
                Strsql += "Where TblForPagos.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "Group by intturno,StrUsuarioGra";
                Strsql += ",DatFecha";

                Cl_FuncionesBD.ActualizaConsulta("QryDocumentosTurno", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QryDocumentosTurno: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        /// <summary>
        /// Script para gestión QryDocumentosSinDet
        /// </summary>
        /// <param name="auth"></param>
        public static void QryDocumentosSinDet(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                string StrCast;
                StrCast = "Cast(IntEmpresa as VarChar)+ '-' + Cast(IntTransaccion as VarChar) + '-' + Cast(IntDocumento as VarChar)" + Environment.NewLine;
                Strsql = "select  * " + Environment.NewLine;
                Strsql += "from tbldocumentos" + Environment.NewLine;
                Strsql += "where " + StrCast + Environment.NewLine;
                Strsql += "not in (Select " + StrCast + Environment.NewLine;
                Strsql += "From TblDetalleDocumentos)" + Environment.NewLine;

                // Strsql = "select  * " & vbCrLf
                // Strsql += "from tbldocumentos" & vbCrLf
                // Strsql += "where IntEmpresa + '-' + IntTransaccion + '-' + IntDocumento" & vbCrLf
                // Strsql += "not in (Select IntEmpresa + '-' + IntTransaccion + '-' + IntDocumento" & vbCrLf
                // Strsql += "From TblDetalleDocumentos)" & vbCrLf		
                Cl_FuncionesBD.ActualizaConsulta("QryDocumentosSinDet", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QryDocumentosSinDet: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        /// <summary>
        /// Script para gestión QryDocumentosPago
        /// </summary>
        /// <param name="auth"></param>
        public static void QryDocumentosPago(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Cl_Version.EstablecerConfiguracionRegional();

                Strsql = "Select IntEmpresa" + Environment.NewLine;
                Strsql += ",IntTransaccion" + Environment.NewLine;
                Strsql += ",IntDocumento" + Environment.NewLine;
                Strsql += ",StrDocRef" + Environment.NewLine;
                Strsql += ",IntAno" + Environment.NewLine;
                Strsql += ",IntPeriodo" + Environment.NewLine;
                Strsql += ",IntForPago" + Environment.NewLine;
                Strsql += ",DatFecha" + Environment.NewLine;

                Strsql += ",Sum(IntValor) As IntValor" + Environment.NewLine;
                Strsql += ",Sum(IntPago) As IntPago" + Environment.NewLine;
                Strsql += "From (";

                Strsql += "Select TblDocumentos.IntEmpresa" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntTransaccion" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntDocumento" + Environment.NewLine;
                Strsql += ",'0' as StrDocRef" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntAno" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntPeriodo" + Environment.NewLine;

                Strsql += ",0 as IntForPago" + Environment.NewLine;
                Strsql += ",TblDocumentos.DatFecha" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntTotal as IntValor" + Environment.NewLine;
                // Strsql += ",0 as IntPago" & vbCrLf
                Strsql += ",(TblDocumentos.IntCambio * -1) as IntPago" + Environment.NewLine;

                Strsql += "From TblDocumentos" + Environment.NewLine;

                Strsql += "Union all" + Environment.NewLine;
                Strsql += "Select TblDocumentosPago.IntEmpresa" + Environment.NewLine;
                Strsql += ",TblDocumentosPago.IntTransaccion" + Environment.NewLine;
                Strsql += ",TblDocumentosPago.IntDocumento" + Environment.NewLine;
                Strsql += ",TblDocumentosPago.StrDocRef" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntAno" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntPeriodo" + Environment.NewLine;
                Strsql += ",TblDocumentosPago.IntForPago" + Environment.NewLine;
                Strsql += ",TblDocumentos.DatFecha" + Environment.NewLine;
                Strsql += ",0 as IntValor" + Environment.NewLine;
                // Strsql += ",(TblDocumentosPago.IntValor - TblDocumentos.IntCambio) as IntPago" & vbCrLf
                Strsql += ",(TblDocumentosPago.IntValor ) as IntPago" + Environment.NewLine;
                Strsql += "from TblDocumentosPago" + Environment.NewLine;
                Strsql += "left join TblDocumentos on TblDocumentosPago.IntEmpresa = TblDocumentos.intEmpresa and TblDocumentosPago.IntTransaccion = TblDocumentos.intTransaccion And TblDocumentosPago.IntDocumento = TblDocumentos.intDocumento" + Environment.NewLine;
                Strsql += ") Tabla" + Environment.NewLine;
                Strsql += "Group by  IntEmpresa" + Environment.NewLine;
                Strsql += ",IntTransaccion" + Environment.NewLine;
                Strsql += ",IntDocumento" + Environment.NewLine;
                Strsql += ",IntAno" + Environment.NewLine;
                Strsql += ",IntPeriodo" + Environment.NewLine;
                Strsql += ",IntForPago" + Environment.NewLine;
                Strsql += ",DatFecha" + Environment.NewLine;
                Strsql += ",StrDocRef" + Environment.NewLine;

                Cl_FuncionesBD.ActualizaConsulta("QryDocumentosPago", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QryDocumentosPago: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        /// <summary>
        /// Script para gestión QryDocumentosDetalle
        /// </summary>
        /// <param name="auth"></param>
        public static void QryDocumentosDetalle(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Cl_Version.EstablecerConfiguracionRegional();

                Strsql = "SELECT TblDetalleDocumentos.IntEmpresa" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.IntTransaccion" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.IntDocumento" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntAno" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntPeriodo" + Environment.NewLine;
                Strsql += ",TblDocumentos.DatFecha" + Environment.NewLine;
                Strsql += ",Sum(TblDetalleDocumentos.IntValorCosto) AS IntCosto " + Environment.NewLine;
                Strsql += ",Sum(TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento) AS IntSubTotal " + Environment.NewLine;
                Strsql += ",Sum(TblDetalleDocumentos.IntVrImpuesto2) AS IntVrImpuesto2 " + Environment.NewLine;
                Strsql += "FROM TblDetalleDocumentos" + Environment.NewLine;
                Strsql += "INNER JOIN TblDocumentos ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa  AND TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion  And TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento " + Environment.NewLine;
                Strsql += "GROUP BY TblDetalleDocumentos.IntEmpresa" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.IntTransaccion" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.IntDocumento" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntAno" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntPeriodo" + Environment.NewLine;
                Strsql += ",TblDocumentos.DatFecha" + Environment.NewLine;

                Cl_FuncionesBD.ActualizaConsulta("QryDocumentosDetalle", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QryDocumentosDetalle: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        public static void QrySubtotalXPonceptoPago(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Cl_Version.EstablecerConfiguracionRegional();

                Strsql = "Select  det.Intempresa, det.IntTransaccion, Det.IntDocumento, sum (IntValorTotal - IntValorDescuento) as Subtotal , Prod.StrConceptoPago " + Environment.NewLine;
                Strsql += " From TblDetalleDocumentos det " + Environment.NewLine;
                Strsql += " Inner Join  TblProductos Prod On   det.StrProducto = prod.StrIdProducto " + Environment.NewLine;
                Strsql += " where  Prod.StrTipo <> '2' " + Environment.NewLine;
                Strsql += " Group by det.Intempresa, det.IntTransaccion, Det.IntDocumento, Prod.StrConceptoPago " + Environment.NewLine;

                Cl_FuncionesBD.ActualizaConsulta("QrySubtotalXPonceptoPago", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QrySubtotalXPonceptoPago: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        public static void QryPagos(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Cl_Version.EstablecerConfiguracionRegional();

                Strsql = "SELECT 0 AS Origen" + Environment.NewLine;
                Strsql += ",Tblforpagos.IntRegistro AS Id" + Environment.NewLine;
                Strsql += ",Tblforpagos.IntEmpresa AS Empresa" + Environment.NewLine;
                Strsql += ",Tblforpagos.IntTipoRecibo AS TrPago" + Environment.NewLine;
                Strsql += ",Tblforpagos.IntRecibo AS DocPago" + Environment.NewLine;
                Strsql += ",Tblforpagos.IntForPago AS ForPago" + Environment.NewLine;
                Strsql += ",Tblforpagos.StrBanco AS Banco" + Environment.NewLine;
                Strsql += ",'0' AS Transaccion" + Environment.NewLine;
                Strsql += ",0 AS Documento" + Environment.NewLine;
                Strsql += ",0 AS Cuota" + Environment.NewLine;

                Strsql += ",0 AS Cuotas" + Environment.NewLine;
                Strsql += ",'0' AS Concepto" + Environment.NewLine;
                Strsql += ",'0' AS Grupo" + Environment.NewLine;
                Strsql += ",Tblforpagos.IntNaturaleza AS Naturaleza" + Environment.NewLine;
                Strsql += ",Tblforpagos.IntValor AS Valor" + Environment.NewLine;
                Strsql += ",Tblforpagos.StrDocumento AS DocRef" + Environment.NewLine;
                Strsql += ",'0' as Local" + Environment.NewLine;
                Strsql += ",'0' as Referencia" + Environment.NewLine;
                Strsql += ",TblDocPagos.StrTercero  AS Tercero" + Environment.NewLine;
                // Strsql += ",CAST(TblDocPagos.StrTercero AS VarChar) AS Tercero" & vbCrLf
                Strsql += ",TblBancos.strCuentaNIIF as CuentaNIIF" + Environment.NewLine;
                Strsql += ",TblBancos.strCuentaPCGA as CuentaPCGA" + Environment.NewLine;
                Strsql += ", 0 as Base" + Environment.NewLine;
                Strsql += ",'0' as Sucursal" + Environment.NewLine;
                Strsql += ",'0' as CCosto" + Environment.NewLine;
                Strsql += ",'0' as SubCCosto" + Environment.NewLine;
                Strsql += ",'' as Detalle" + Environment.NewLine;
                Strsql += ",TblBancos.StrIdBanco as BancoCon" + Environment.NewLine;
                Strsql += ",TblBancos.StrDescripcion as BancoConDes" + Environment.NewLine;

                Strsql += "FROM Tblforpagos " + Environment.NewLine;
                Strsql += "INNER JOIN TblDocPagos ON Tblforpagos.IntEmpresa = TblDocPagos.IntEmpresa AND Tblforpagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo AND Tblforpagos.IntRecibo = TblDocPagos.IntRecibo " + Environment.NewLine;
                Strsql += "INNER JOIN TblBancos ON Tblforpagos.StrBanco = TblBancos.StrIdBanco" + Environment.NewLine;
                Strsql += "union" + Environment.NewLine;
                Strsql += "SELECT 1 as Origen";
                Strsql += ", TblDetallePagos.IntRegistro AS Id" + Environment.NewLine;
                Strsql += ",TblDetallePagos.IntEmpresa as Empresa" + Environment.NewLine;
                Strsql += ", TblDetallePagos.IntTipoRecibo as TrPago" + Environment.NewLine;
                Strsql += ", TblDetallePagos.IntRecibo as DocPago" + Environment.NewLine;
                Strsql += ", 0 as ForPago" + Environment.NewLine;
                Strsql += ", '0' as Banco" + Environment.NewLine;
                Strsql += ", TblDetallePagos.IntTransaccion as Transaccion" + Environment.NewLine;
                Strsql += ", TblDetallePagos.IntDocumento as Documento" + Environment.NewLine;
                Strsql += ", TblDetallePagos.IntCuota as Cuota" + Environment.NewLine;
                Strsql += ", TblDocumentos.IntCuotas as Cuotas" + Environment.NewLine;
                Strsql += ", TblDetallePagos.StrConcepto as Concepto" + Environment.NewLine;
                Strsql += ", TblDetallePagos.StrGrupo as Grupo" + Environment.NewLine;
                Strsql += ", TblDetallePagos.IntNaturaleza as Naturaleza" + Environment.NewLine;
                Strsql += ", TblDetallePagos.IntPago as Valor" + Environment.NewLine;
                Strsql += ", TblDetallePagos.IntDocRef as DocRef" + Environment.NewLine;
                Strsql += ", TblDocumentos.StrLocal as Local" + Environment.NewLine;
                Strsql += ", TblDocumentos.StrReferencia as Referencia" + Environment.NewLine;
                Strsql += ", TblDetallePagos.StrTercero as Tercero" + Environment.NewLine;

                Strsql += ", TblDetallePagos.StrCuentaNIIF as CuentaNIIF" + Environment.NewLine;
                Strsql += ", TblDetallePagos.StrCuentaPCGA as CuentaPCGA" + Environment.NewLine;
                Strsql += ", TblDetallePagos.IntBase as Base" + Environment.NewLine;
                Strsql += ", TblDetallePagos.StrSucursal as Sucursal" + Environment.NewLine;
                Strsql += ", TblDetallePagos.StrCCosto as StrCCosto" + Environment.NewLine;
                Strsql += ", TblDetallePagos.StrSubCCosto as StrSubCCosto" + Environment.NewLine;
                Strsql += ", TblDetallePagos.StrDetalle as Detalle" + Environment.NewLine;
                Strsql += ",TblConceptosPago.StrIdConceptoPago as BancoCon" + Environment.NewLine;
                Strsql += ",TblConceptosPago.StrDescripcion as BancoConDes" + Environment.NewLine;

                Strsql += "FROM TblDetallePagos " + Environment.NewLine;
                Strsql += "INNER JOIN TblDocPagos ON TblDetallePagos.IntEmpresa = TblDocPagos.IntEmpresa AND TblDetallePagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo AND  TblDetallePagos.IntRecibo = TblDocPagos.IntRecibo" + Environment.NewLine;
                Strsql += "Left JOIN TblDocumentos ON TblDetallePagos.IntEmpresa = TblDocumentos.IntEmpresa AND TblDetallePagos.IntTransaccion = TblDocumentos.IntTransaccion AND  TblDetallePagos.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
                Strsql += "INNER JOIN TblConceptosPago ON TblDetallePagos.StrConcepto = TblConceptosPago.StrIdConceptoPago" + Environment.NewLine;

                Cl_FuncionesBD.ActualizaConsulta("QryPagos", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QryPagos: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        public static void QryPagosDoc(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Cl_Version.EstablecerConfiguracionRegional();

                Strsql = "Select tblDetallePagos.IntEmpresa" + Environment.NewLine;
                Strsql += ",IntTransaccion" + Environment.NewLine;
                Strsql += ",IntDocumento" + Environment.NewLine;
                Strsql += ",Max(TblDocPagos.DatFecha) as DatFecha" + Environment.NewLine;
                // Strsql += ",TblDetallePagos.IntTipoRecibo" & vbCrLf
                // Strsql += ",TblDetallePagos.IntRecibo" & vbCrLf
                Strsql += ",sum(CASE TblDetallePagos.IntNaturaleza When TblTransacciones.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END) as IntPago" + Environment.NewLine;

                Strsql += "from TblDetallePagos" + Environment.NewLine;
                Strsql += "Inner Join TblTransacciones on TblDetallePagos.IntEmpresa = TblTransacciones.IntEmpresa and TblDetallePagos.IntTipoRecibo = TblTransacciones.IntidTransaccion" + Environment.NewLine;
                Strsql += "Inner Join TblDocPagos on TblDetallePagos.IntEmpresa = TblDocPagos.IntEmpresa and TblDetallePagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo and TblDetallePagos.IntRecibo = TblDocPagos.IntRecibo" + Environment.NewLine;
                Strsql += "Where TblTransacciones.IntComision = 1" + Environment.NewLine;
                Strsql += "Group by tblDetallePagos.IntEmpresa,tblDetallePagos.IntTransaccion,TblDetallePagos.IntDocumento" + Environment.NewLine;
                // Strsql += ",TblDetallePagos.IntTipoRecibo,TblDetallePagos.IntRecibo" & vbCrLf

                Cl_FuncionesBD.ActualizaConsulta("QryPagosDoc", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QryPagosDoc: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        public static void QryPagosDocPago(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Strsql = "Select tblDetallePagos.IntEmpresa" + Environment.NewLine;
                Strsql += ",IntTransaccion" + Environment.NewLine;
                Strsql += ",IntDocumento" + Environment.NewLine;
                Strsql += ",Max(TblDocPagos.DatFecha) as DatFecha" + Environment.NewLine;
                Strsql += ",TblDetallePagos.IntTipoRecibo" + Environment.NewLine;
                Strsql += ",TblDetallePagos.IntRecibo" + Environment.NewLine;
                Strsql += ",sum(CASE TblDetallePagos.IntNaturaleza When TblTransacciones.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END) as IntPago" + Environment.NewLine;

                Strsql += "from TblDetallePagos" + Environment.NewLine;
                Strsql += "Inner Join TblTransacciones on TblDetallePagos.IntEmpresa = TblTransacciones.IntEmpresa and TblDetallePagos.IntTipoRecibo = TblTransacciones.IntidTransaccion" + Environment.NewLine;
                Strsql += "Inner Join TblDocPagos on TblDetallePagos.IntEmpresa = TblDocPagos.IntEmpresa and TblDetallePagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo and TblDetallePagos.IntRecibo = TblDocPagos.IntRecibo" + Environment.NewLine;
                Strsql += "Where TblTransacciones.IntComision = 1" + Environment.NewLine;
                Strsql += "Group by tblDetallePagos.IntEmpresa,tblDetallePagos.IntTransaccion,TblDetallePagos.IntDocumento" + Environment.NewLine;
                Strsql += ",TblDetallePagos.IntTipoRecibo,TblDetallePagos.IntRecibo" + Environment.NewLine;

                Cl_FuncionesBD.ActualizaConsulta("QryPagosDocPago", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QryPagosDocPago: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        public static void QrySaldosInvCosto(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                DataTable dt_empresa = null;
                short CostoXBodega = 1;
                byte PCostoXLote = 0;
                try
                {
                    dt_empresa = GestionPermisos.ObtenerEmpresaUsuario(auth);
                    CostoXBodega = System.Convert.ToInt16(dt_empresa.Rows[0]["IntCostoBodega"]);
                    PCostoXLote = System.Convert.ToByte(dt_empresa.Rows[0]["IntCostoLote"]);
                }
                catch (Exception) { }

                Strsql = "Select * From (Select " + Environment.NewLine;
                Strsql += "TblDetalleDocumentos.IntEmpresa" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntAno" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntPeriodo" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.StrProducto" + Environment.NewLine;

                // Strsql += ",TblDetalleDocumentos.IntBodega" & vbCrLf
                // ****Cambiar por el parametro de Bodega
                if (CostoXBodega == 1)
                    Strsql += ",TblDetalleDocumentos.IntBodega" + Environment.NewLine;

                if (PCostoXLote == 1)
                    Strsql += ",TblDetalleDocumentos.StrLote" + Environment.NewLine;
                Strsql += ",0 as IntSaldoI" + Environment.NewLine;
                Strsql += ",0 AS IntEntradas" + Environment.NewLine;
                Strsql += ",0 AS IntSalidas" + Environment.NewLine;
                Strsql += ",0 AS IntSalidasT" + Environment.NewLine;
                Strsql += ",(TblDetalleDocumentos.IntSaldoF) as IntCantidadFinal" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.IntVUSaldoF  as IntValorFinal" + Environment.NewLine;
                Strsql += ",ROW_NUMBER() Over (partition by  TblDetalleDocumentos.IntEmpresa,TblDocumentos.IntAno ,TblDocumentos.IntPeriodo, TblDetalleDocumentos.StrProducto" + Environment.NewLine;

                // Strsql += ",TblDetalleDocumentos.IntBodega" & vbCrLf
                // ****Cambiar por el parametro de Bodega
                if (CostoXBodega == 1)
                    Strsql += ",TblDetalleDocumentos.IntBodega" + Environment.NewLine;

                if (PCostoXLote == 1)
                    Strsql += ",TblDetalleDocumentos.StrLote" + Environment.NewLine;
                Strsql += "ORDER BY TblDetalleDocumentos.IntEmpresa Desc" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntAno Desc" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntPeriodo Desc" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.StrProducto Desc" + Environment.NewLine;

                // Strsql += ",TblDetalleDocumentos.IntBodega Desc" & vbCrLf
                // ****Cambiar por el parametro de Bodega
                if (CostoXBodega == 1)
                    Strsql += ",TblDetalleDocumentos.IntBodega Desc" + Environment.NewLine;

                if (PCostoXLote == 1)
                    Strsql += ",TblDetalleDocumentos.StrLote Desc" + Environment.NewLine;

                Strsql += ",TblDocumentos.DatFecha Desc" + Environment.NewLine;

                if (Convert.ToInt16(dt_empresa.Rows[0]["IntProcesaPEntradas"]) == 0 || Convert.ToInt16(dt_empresa.Rows[0]["IntValuacionInventario"]) == 1)
                    Strsql += ",TblDocumentos.DatFechaGra Desc" + Environment.NewLine;

                Strsql += ",TblTransacciones.IntTipoTransaccion Desc" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntTransaccion Desc" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntDocumento  Desc" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.StrSerie Desc" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.StrSerie1 Desc" + Environment.NewLine;
                Strsql += ")  NroReg" + Environment.NewLine;
                Strsql += "FROM QryDetalleDocumentosCosto as TblDetalleDocumentos" + Environment.NewLine;
                Strsql += "inner join TblDocumentos on TblDetalleDocumentos.IntEmpresa = tblDocumentos.intEmpresa And TblDetalleDocumentos.IntTransaccion = tblDocumentos.intTransaccion And TblDetalleDocumentos.IntDocumento = tblDocumentos.intDocumento" + Environment.NewLine;
                Strsql += "INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion " + Environment.NewLine;
                Strsql += "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
                Strsql += "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" + Environment.NewLine;
                Strsql += "INNER JOIN TblBodegas ON TblDetalleDocumentos.IntBodega = TblBodegas.IntIdBodega" + Environment.NewLine;
                Strsql += "Where(TblProductos.intKardex = 1)" + Environment.NewLine;
                Strsql += "And TblTransacciones.IntTipoTransaccion in (0,1,4,20)" + Environment.NewLine;
                // Strsql += "And (TblDetalleDocumentos.IntTransaccion <> '0'" & vbCrLf
                // Strsql += "or (TblDetalleDocumentos.IntTransaccion = '0' and TblDetalleDocumentos.StrSerie in ('0','1')))" & vbCrLf

                Strsql += ") Q" + Environment.NewLine;
                Strsql += "Where nroreg = 1" + Environment.NewLine;

                Cl_FuncionesBD.ActualizaConsulta("QrySaldosInvCosto1", Strsql, conexion_sql);

                Strsql = "Select " + Environment.NewLine;
                Strsql += "TblDetalleDocumentos.IntEmpresa" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntAno" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntPeriodo" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.StrProducto" + Environment.NewLine;
                // Strsql += ",TblDetalleDocumentos.IntBodega" & vbCrLf
                // ****Cambiar por el parametro de Bodega

                if (CostoXBodega == 1)
                    Strsql += ",TblDetalleDocumentos.IntBodega" + Environment.NewLine;
                if (PCostoXLote == 1)
                    Strsql += ",TblDetalleDocumentos.StrLote" + Environment.NewLine;

                Strsql += ",sum(CASE TblTransacciones.IntTipoTransaccion When 0 THEN TblDetalleDocumentos.IntCantidad  ELSE 0 END) AS  IntSaldoI" + Environment.NewLine;
                Strsql += ",sum(CASE TblTransacciones.IntTipoTransaccion When 1 THEN TblDetalleDocumentos.IntCantidad  ELSE 0 END) AS  IntEntradas" + Environment.NewLine;
                Strsql += ",sum(CASE TblTransacciones.IntTipoTransaccion When 20 THEN TblDetalleDocumentos.IntCantidad  ELSE 0 END) AS  IntSalidas" + Environment.NewLine;
                Strsql += ",sum(CASE TblTransacciones.IntTipoTransaccion When 4 THEN TblDetalleDocumentos.IntCantidad  ELSE 0 END) AS  IntSalidasT" + Environment.NewLine;
                Strsql += ",0 as IntCantidadFinal" + Environment.NewLine;
                Strsql += ",0 as IntValorFinal" + Environment.NewLine;
                Strsql += ",0 as NroReg" + Environment.NewLine;

                Strsql += "FROM QryDetalleDocumentosCosto as TblDetalleDocumentos" + Environment.NewLine;
                Strsql += "inner join TblDocumentos on TblDetalleDocumentos.IntEmpresa = tblDocumentos.intEmpresa And TblDetalleDocumentos.IntTransaccion = tblDocumentos.intTransaccion And TblDetalleDocumentos.IntDocumento = tblDocumentos.intDocumento" + Environment.NewLine;
                Strsql += "INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion " + Environment.NewLine;
                Strsql += "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
                Strsql += "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" + Environment.NewLine;
                Strsql += "INNER JOIN TblBodegas ON TblDetalleDocumentos.IntBodega = TblBodegas.IntIdBodega" + Environment.NewLine;
                Strsql += "Where(TblProductos.intKardex = 1)" + Environment.NewLine;
                Strsql += "And TblTransacciones.IntTipoTransaccion in (0,1,4,20)" + Environment.NewLine;
                // Strsql += "And (TblDetalleDocumentos.IntTransaccion <> '0'" & vbCrLf
                // Strsql += "or (TblDetalleDocumentos.IntTransaccion = '0' and TblDetalleDocumentos.StrSerie in ('0','1')))" & vbCrLf
                Strsql += "Group by TblDetalleDocumentos.IntEmpresa" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntAno" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntPeriodo" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.StrProducto" + Environment.NewLine;
                // Strsql += ",TblDetalleDocumentos.IntBodega" & vbCrLf
                // ****Cambiar por el parametro de Bodega

                if (CostoXBodega == 1)
                    Strsql += ",TblDetalleDocumentos.IntBodega" + Environment.NewLine;
                if (PCostoXLote == 1)
                    Strsql += ",TblDetalleDocumentos.StrLote" + Environment.NewLine;

                Cl_FuncionesBD.ActualizaConsulta("QrySaldosInvCosto2", Strsql, conexion_sql);

                Strsql = "Select IntEmpresa" + Environment.NewLine;
                Strsql += ",intano" + Environment.NewLine;
                Strsql += ",intperiodo" + Environment.NewLine;
                Strsql += ",StrProducto" + Environment.NewLine;
                // Strsql += ",intBodega" & vbCrLf
                // ****Cambiar por el parametro de Bodega
                if (CostoXBodega == 1)
                    Strsql += ",intBodega" + Environment.NewLine;

                if (PCostoXLote == 1)
                    Strsql += ",StrLote" + Environment.NewLine;

                Strsql += ",0 as IntSaldoI" + Environment.NewLine;
                Strsql += ",0 as IntEntradas" + Environment.NewLine;
                Strsql += ",0 as IntSalidas" + Environment.NewLine;
                Strsql += ",0 as IntSaldoF" + Environment.NewLine;
                Strsql += ",IntValorFinal" + Environment.NewLine;
                Strsql += "from QrySaldosInvCosto1" + Environment.NewLine;

                Strsql += "Union all" + Environment.NewLine;

                Strsql += "Select IntEmpresa" + Environment.NewLine;
                Strsql += ",intano" + Environment.NewLine;
                Strsql += ",intperiodo" + Environment.NewLine;
                Strsql += ",StrProducto" + Environment.NewLine;
                // Strsql += ",intBodega" & vbCrLf
                // ****Cambiar por el parametro de Bodega

                if (CostoXBodega == 1)
                    Strsql += ",intBodega" + Environment.NewLine;

                if (PCostoXLote == 1)
                    Strsql += ",StrLote" + Environment.NewLine;

                Strsql += ",IntSaldoI" + Environment.NewLine;
                Strsql += ",IntEntradas" + Environment.NewLine;
                Strsql += ",IntSalidas + IntSalidasT as IntSalidas" + Environment.NewLine;
                Strsql += ",IntSaldoI + IntEntradas - IntSalidas - IntSalidasT as IntSaldoF" + Environment.NewLine;
                Strsql += ",0 as IntValorFinal" + Environment.NewLine;
                Strsql += "from QrySaldosInvCosto2" + Environment.NewLine;
                Cl_FuncionesBD.ActualizaConsulta("QrySaldosInvCosto3", Strsql, conexion_sql);

                Strsql = "Select IntEmpresa" + Environment.NewLine;
                Strsql += ",IntAno" + Environment.NewLine;
                Strsql += ",IntPeriodo" + Environment.NewLine;
                Strsql += ",StrProducto" + Environment.NewLine;
                // Strsql += ",IntBodega" & vbCrLf
                // ****Cambiar por el parametro de Bodega
                if (CostoXBodega == 1)
                    Strsql += ",intBodega" + Environment.NewLine;
                if (PCostoXLote == 1)
                    Strsql += ",StrLote" + Environment.NewLine;
                Strsql += ",SUM(IntSaldoI) as IntSaldoI" + Environment.NewLine;
                Strsql += ",SUM(IntEntradas) as IntEntradas" + Environment.NewLine;
                Strsql += ",SUM(IntSalidas) as IntSalidas" + Environment.NewLine;
                Strsql += ",SUM(IntSaldof) as IntCantidadFinal" + Environment.NewLine;
                Strsql += ",SUM(IntValorFinal) as IntValorFinal" + Environment.NewLine;
                Strsql += ",SUM(IntSaldof) * SUM(IntValorFinal) as IntValorTotalFinal" + Environment.NewLine;
                Strsql += "From QrySaldosInvCosto3" + Environment.NewLine;
                Strsql += "Group by IntEmpresa" + Environment.NewLine;
                Strsql += ",IntAno" + Environment.NewLine;
                Strsql += ",IntPeriodo" + Environment.NewLine;
                Strsql += ",StrProducto" + Environment.NewLine;
                // Strsql += ",IntBodega" & vbCrLf
                // ****Cambiar por el parametro de Bodega
                if (CostoXBodega == 1)
                    Strsql += ",IntBodega" + Environment.NewLine;
                if (PCostoXLote == 1)
                    Strsql += ",StrLote" + Environment.NewLine;
                Cl_FuncionesBD.ActualizaConsulta("QrySaldosInvCosto4", Strsql, conexion_sql);

                Strsql = "Select IntEmpresa" + Environment.NewLine;
                Strsql += ",IntAno" + Environment.NewLine;
                Strsql += ",IntPeriodo" + Environment.NewLine;
                Strsql += ",StrProducto" + Environment.NewLine;
                // Strsql += ",IntBodega" & vbCrLf
                // ****Cambiar por el parametro de Bodega
                if (CostoXBodega == 1)
                    Strsql += ",IntBodega" + Environment.NewLine;
                if (PCostoXLote == 1)
                    Strsql += ",StrLote" + Environment.NewLine;
                Strsql += ",IntSaldoI" + Environment.NewLine;
                Strsql += ",IntEntradas" + Environment.NewLine;
                Strsql += ",IntSalidas" + Environment.NewLine;
                Strsql += ",IntCantidadFinal" + Environment.NewLine;
                Strsql += ",IntValorFinal" + Environment.NewLine;
                Strsql += ",IntValorTotalFinal" + Environment.NewLine;
                Strsql += "From QrySaldosInvCosto4" + Environment.NewLine;
                Strsql += "Where IntCantidadFinal >= 0" + Environment.NewLine;

                Strsql += "Union all" + Environment.NewLine;

                Strsql += "Select IntEmpresa" + Environment.NewLine;
                Strsql += ",IntAno" + Environment.NewLine;
                Strsql += ",IntPeriodo" + Environment.NewLine;
                Strsql += ",StrProducto" + Environment.NewLine;
                // Strsql += ",IntBodega" & vbCrLf
                // ****Cambiar por el parametro de Bodega

                if (CostoXBodega == 1)
                    Strsql += ",IntBodega" + Environment.NewLine;

                if (PCostoXLote == 1)
                    Strsql += ",StrLote" + Environment.NewLine;

                Strsql += ",IntSaldoI" + Environment.NewLine;
                Strsql += ",IntEntradas" + Environment.NewLine;
                Strsql += ",IntSalidas" + Environment.NewLine;
                Strsql += ",IntCantidadFinal" + Environment.NewLine;

                if (Convert.ToByte(dt_empresa.Rows[0]["IntCostoSaldoNegativo"]) == 0)
                {
                    Strsql += ",0" + Environment.NewLine;
                    Strsql += ",0" + Environment.NewLine;
                }
                else
                {
                    Strsql += ",IntValorFinal" + Environment.NewLine;
                    Strsql += ",IntValorTotalFinal" + Environment.NewLine;
                }

                Strsql += "From QrySaldosInvCosto4" + Environment.NewLine;
                Strsql += "Where IntCantidadFinal < 0" + Environment.NewLine;
                Cl_FuncionesBD.ActualizaConsulta("QrySaldosInvCosto", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QrySaldosInvCosto: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        public static void QrySaldosInv(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                DataTable dt_empresa = null;
                short CostoXBodega = 1;
                byte PCostoXLote = 0;

                try
                {
                    dt_empresa = GestionPermisos.ObtenerEmpresaUsuario(auth);
                    CostoXBodega = System.Convert.ToInt16(dt_empresa.Rows[0]["IntCostoBodega"]);
                    PCostoXLote = System.Convert.ToByte(dt_empresa.Rows[0]["IntCostoLote"]);
                }
                catch (Exception) { }

                Strsql = "Select " + Environment.NewLine;
                Strsql += "TblDetalleDocumentos.IntEmpresa" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntAno" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntPeriodo" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.StrProducto" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.IntBodega" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.StrLote" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.StrTalla" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.StrColor" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.StrUbicacion" + Environment.NewLine;

                Strsql += ",sum(CASE TblTransacciones.IntTipoTransaccion When 0 THEN TblDetalleDocumentos.IntCantidad  ELSE 0 END) AS  IntSaldoI" + Environment.NewLine;
                Strsql += ",sum(CASE TblTransacciones.IntTipoTransaccion When 1 THEN TblDetalleDocumentos.IntCantidad  ELSE 0 END) AS  IntEntradas" + Environment.NewLine;
                Strsql += ",sum(CASE TblTransacciones.IntTipoTransaccion When 20 THEN TblDetalleDocumentos.IntCantidad  ELSE 0 END) AS  IntSalidas" + Environment.NewLine;
                Strsql += ",sum(CASE TblTransacciones.IntTipoTransaccion When 4 THEN TblDetalleDocumentos.IntCantidad  ELSE 0 END) AS  IntSalidasT" + Environment.NewLine;
                // Strsql += ",0 as IntCantidadFinal" & vbCrLf
                // Strsql += ",0 as IntValorFinal" & vbCrLf
                // Strsql += ",0 as NroReg" & vbCrLf


                Strsql += "FROM QryDetalleDocumentosInv as TblDetalleDocumentos" + Environment.NewLine;
                Strsql += "inner join TblDocumentos on TblDetalleDocumentos.IntEmpresa = tblDocumentos.intEmpresa And TblDetalleDocumentos.IntTransaccion = tblDocumentos.intTransaccion And TblDetalleDocumentos.IntDocumento = tblDocumentos.intDocumento" + Environment.NewLine;
                Strsql += "INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion " + Environment.NewLine;
                // Strsql += "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                Strsql += "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" + Environment.NewLine;
                // Strsql += "INNER JOIN TblBodegas ON TblDetalleDocumentos.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
                Strsql += "Where(TblProductos.intKardex = 1)" + Environment.NewLine;
                Strsql += "And TblTransacciones.IntTipoTransaccion in (0,1,4,20)" + Environment.NewLine;
                // Strsql += "And (TblDetalleDocumentos.IntTransaccion <> '0'" & vbCrLf
                // 'Strsql += "or (TblDetalleDocumentos.IntTransaccion = '0' and TblDetalleDocumentos.StrSerie = '0')" & vbCrLf
                // Strsql += "or (TblDetalleDocumentos.IntTransaccion = '0' and TblDetalleDocumentos.StrSerie in ('0','2')))" & vbCrLf

                Strsql += "Group by TblDetalleDocumentos.IntEmpresa" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntAno" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntPeriodo" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.StrProducto" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.IntBodega" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.StrLote" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.StrTalla" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.StrColor" + Environment.NewLine;
                Strsql += ",TblDetalleDocumentos.Strubicacion" + Environment.NewLine;
                Cl_FuncionesBD.ActualizaConsulta("QrySaldosInv1", Strsql, conexion_sql);

                Strsql = "Select IntEmpresa" + Environment.NewLine;
                Strsql += ",intano" + Environment.NewLine;
                Strsql += ",intperiodo" + Environment.NewLine;
                Strsql += ",StrProducto" + Environment.NewLine;
                Strsql += ",intBodega" + Environment.NewLine;
                Strsql += ",StrLote" + Environment.NewLine;
                Strsql += ",StrTalla" + Environment.NewLine;
                Strsql += ",StrColor" + Environment.NewLine;
                Strsql += ",StrUbicacion" + Environment.NewLine;
                Strsql += ",IntSaldoI" + Environment.NewLine;
                Strsql += ",IntEntradas" + Environment.NewLine;
                Strsql += ",IntSalidas + IntSalidasT as IntSalidas" + Environment.NewLine;
                // Strsql += ",IntSaldoI + IntEntradas - IntSalidas - IntSalidasT as IntSaldoF" & vbCrLf
                Strsql += ",IntSaldoI + IntEntradas - IntSalidas - IntSalidasT as IntCantidadFinal" + Environment.NewLine;
                // Strsql += ",0 as IntValorFinal" & vbCrLf
                Strsql += "from QrySaldosInv1" + Environment.NewLine;
                Cl_FuncionesBD.ActualizaConsulta("QrySaldosInvCant", Strsql, conexion_sql);

                Strsql = "Select Cant.IntEmpresa" + Environment.NewLine;
                Strsql += ",Cant.IntAno" + Environment.NewLine;
                Strsql += ",Cant.IntPeriodo" + Environment.NewLine;
                Strsql += ",Cant.StrProducto" + Environment.NewLine;
                Strsql += ",Cant.IntBodega" + Environment.NewLine;
                Strsql += ",Cant.StrLote" + Environment.NewLine;
                Strsql += ",Cant.StrTalla" + Environment.NewLine;
                Strsql += ",Cant.StrColor" + Environment.NewLine;
                Strsql += ",Cant.StrUbicacion" + Environment.NewLine;
                Strsql += ",SUM(Cant.IntSaldoI) as IntSaldoI" + Environment.NewLine;
                Strsql += ",SUM(Cant.IntEntradas) as IntEntradas" + Environment.NewLine;
                Strsql += ",SUM(Cant.IntSalidas) as IntSalidas" + Environment.NewLine;
                Strsql += ",SUM(Cant.IntCantidadFinal) as IntCantidadFinal" + Environment.NewLine;
                Strsql += ",SUM(Costo.IntValorFinal) as IntValorFinal" + Environment.NewLine;
                Strsql += ",SUM(Cant.IntCantidadFinal) * SUM(Costo.IntValorFinal) as IntValorTotalFinal" + Environment.NewLine;
                Strsql += "From QrySaldosInvCant as cant" + Environment.NewLine;
                // Strsql += "Inner join QrySaldosInvCosto as Costo" & vbCrLf
                Strsql += "Left join QrySaldosInvCosto as Costo" + Environment.NewLine;
                Strsql += "On Cant.IntEmpresa = Costo.IntEmpresa" + Environment.NewLine;
                Strsql += "And Cant.IntAno = Costo.IntAno" + Environment.NewLine;
                Strsql += "And Cant.IntPeriodo = Costo.IntPeriodo" + Environment.NewLine;
                Strsql += "And Cant.StrProducto = Costo.StrProducto" + Environment.NewLine;
                // Strsql += "And Cant.IntBodega = Costo.IntBodega" & vbCrLf

                if (CostoXBodega == 1)
                    Strsql += "And Cant.IntBodega = Costo.IntBodega" + Environment.NewLine;

                if (PCostoXLote == 1)
                    Strsql += "And Cant.StrLote = Costo.StrLote" + Environment.NewLine;

                Strsql += "Group by Cant.IntEmpresa" + Environment.NewLine;
                Strsql += ",Cant.IntAno" + Environment.NewLine;
                Strsql += ",Cant.IntPeriodo" + Environment.NewLine;
                Strsql += ",Cant.StrProducto" + Environment.NewLine;
                Strsql += ",Cant.IntBodega" + Environment.NewLine;
                Strsql += ",Cant.StrLote" + Environment.NewLine;
                Strsql += ",Cant.StrTalla" + Environment.NewLine;
                Strsql += ",Cant.StrColor" + Environment.NewLine;
                Strsql += ",Cant.StrUbicacion" + Environment.NewLine;
                Cl_FuncionesBD.ActualizaConsulta("QrySaldosInv", Strsql, conexion_sql);

                Strsql = "select IntEmpresa,Intano,IntPeriodo,StrProducto" + Environment.NewLine;
                Strsql += ",sum(IntSaldoI) as IntSaldoI" + Environment.NewLine;
                Strsql += ",sum(IntEntradas) as IntEntradas" + Environment.NewLine;
                Strsql += ",sum(IntSalidas) as IntSalidas" + Environment.NewLine;
                Strsql += ",sum(IntCantidadFinal) as IntCantidadFinal" + Environment.NewLine;
                Strsql += "from QrySaldosInvCant" + Environment.NewLine;
                Strsql += "Group by  IntEmpresa,Intano,IntPeriodo,StrProducto" + Environment.NewLine;
                Cl_FuncionesBD.ActualizaConsulta("QrySaldosInvCantGeneral", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QrySaldosInv: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        /// <summary>
        /// crea una vista con la informacion deel qryinventario pero por el año y el periodo en el que esta el usuario
        /// </summary>
        /// <param name="auth"></param>
        public static void QrySaldosInvP(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, auth.app_codigo, auth.app_usuario);

                string script = "SELECT * FROM TblUsuarios Where StrIdUsuario='" + auth.app_usuario + "'";

                DataTable dt_usuario = Cmd.SelectSql(script);

                int EmpresaActual = 1;
                int AgnoActual = DateTime.Now.Month;
                int PeriodoActual = DateTime.Now.Month;
                string usuario_vista = auth.app_usuario;
                byte InformacionXEmpresa = 0;

                if (auth.app_codigo == CodigosAplicativo.HGInetAdministrativ.GetHashCode() || auth.app_codigo == CodigosAplicativo.Happgi.GetHashCode() || auth.app_codigo == CodigosAplicativo.HappgiCRM.GetHashCode() || auth.app_codigo == CodigosAplicativo.HappgiWMS.GetHashCode())
                {
                    EmpresaActual = Convert.ToByte(dt_usuario.Rows[0]["IntEmpresaAd"]);
                    AgnoActual = Convert.ToInt32(dt_usuario.Rows[0]["IntAnoAd"]);
                    PeriodoActual = Convert.ToInt32(dt_usuario.Rows[0]["IntPeriodoAd"]);
                }
                else if (auth.app_codigo == CodigosAplicativo.HGInetContable.GetHashCode() || auth.app_codigo == CodigosAplicativo.HappgiContable.GetHashCode())
                {
                    EmpresaActual = Convert.ToByte(dt_usuario.Rows[0]["IntEmpresaCo"]);
                    AgnoActual = Convert.ToInt32(dt_usuario.Rows[0]["IntAnoCo"]);
                    PeriodoActual = Convert.ToInt32(dt_usuario.Rows[0]["IntPeriodoCo"]);
                }
                else if (auth.app_codigo == CodigosAplicativo.HGInetNomina.GetHashCode() || auth.app_codigo == CodigosAplicativo.HappgiNomina.GetHashCode())
                {
                    EmpresaActual = Convert.ToByte(dt_usuario.Rows[0]["IntEmpresaNo"]);
                    AgnoActual = Convert.ToInt32(dt_usuario.Rows[0]["IntAnoNo"]);
                    PeriodoActual = Convert.ToInt32(dt_usuario.Rows[0]["IntPeriodoNo"]);
                }
                else if (auth.app_codigo == CodigosAplicativo.HGInetPOS.GetHashCode() || auth.app_codigo == CodigosAplicativo.HappgiPos.GetHashCode())
                {
                    EmpresaActual = Convert.ToByte(dt_usuario.Rows[0]["IntEmpresaPo"]);
                    AgnoActual = Convert.ToInt32(dt_usuario.Rows[0]["IntAnoPo"]);
                    PeriodoActual = Convert.ToInt32(dt_usuario.Rows[0]["IntPeriodoPo"]);
                }

                script = "SELECT * FROM TblEmpresas Where IntIdEmpresa=" + EmpresaActual;
                DataTable dt_empresa = new DataTable();
                dt_empresa = Cmd.SelectSqlDataSet(script, "TB1").Tables[0];

                InformacionXEmpresa = Convert.ToByte(dt_empresa.Rows[0]["IntInformacionXempresa"]);

                Strsql = "Select * From QrySaldosInv" + Environment.NewLine;
                if (InformacionXEmpresa == 1)
                {
                    Strsql += "Where IntEmpresa = " + EmpresaActual + Environment.NewLine;
                    Strsql += "And IntAno = " + AgnoActual + Environment.NewLine;
                }
                else
                    Strsql += "Where IntAno = " + AgnoActual + Environment.NewLine;
                Strsql += "And IntPeriodo = " + PeriodoActual + Environment.NewLine;

                try
                {
                    usuario_vista = usuario_vista.Replace(".", "");
                    usuario_vista = usuario_vista.Split('@').FirstOrDefault();
                }
                catch (Exception ex) { }

                Cl_FuncionesBD.ActualizaConsulta("QrySaldosInvP" + usuario_vista, Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QrySaldosInvP: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        /// <summary>
        /// crea una vista con la informacion de los productos y el saldo inicial del periodo
        /// </summary>
        /// <param name="auth"></param>
        public static void QrySaldosInvSaldoInicial(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Strsql = @"Select * From (Select TblDetalleDocumentos.IntEmpresa
                    , TblDocumentos.IntAno 
                    , TblDocumentos.IntPeriodo 
                    ,TblDetalleDocumentos.StrProducto 
                    ,TblDetalleDocumentos.IntBodega
                    ,TblDetalleDocumentos.StrSerie
                    ,TblDetalleDocumentos.StrSerie1
                    ,(TblDetalleDocumentos.IntSaldoI) as SaldoI
                    ,(TblDetalleDocumentos.IntVUSaldoI) as VUSaldoI
                    ,(TblDetalleDocumentos.IntSaldoI * TblDetalleDocumentos.IntVUSaldoI) as VTSaldoI

                    ,ROW_NUMBER() Over (partition by TblDocumentos.IntAno  
                    , TblDocumentos.IntPeriodo, TblDetalleDocumentos.StrProducto
                    ,TblDetalleDocumentos.IntBodega
                     ORDER BY TblProductos.StrIdProducto Asc 
                    ,TblDetalleDocumentos.IntBodega Asc 
                    ,cast(left(TblDocumentos.DatFecha,11) as datetime) Asc 
                    ,TblTransacciones.IntTipoTransaccion Asc 
                    ,TblDocumentos.IntTransaccion Asc 
                    ,TblDocumentos.IntDocumento  Asc 
                    ,TblDetalleDocumentos.StrSerie Asc 
                    ,TblDetalleDocumentos.StrSerie1 Asc 

                    )  NroReg
                    FROM QryDetalleDocumentosCosto as TblDetalleDocumentos
                    inner join TblDocumentos on TblDetalleDocumentos.IntEmpresa = tblDocumentos.intEmpresa And TblDetalleDocumentos.IntTransaccion = tblDocumentos.intTransaccion And TblDetalleDocumentos.IntDocumento = tblDocumentos.intDocumento
                    INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion
                    INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto
                    INNER JOIN TblBodegas ON TblDetalleDocumentos.IntBodega = TblBodegas.IntIdBodega
                    WHERE  TblProductos.intKardex = 1
                    And TblTransacciones.IntTipoTransaccion in (0,1,4,20)
                    ) Q
                    Where nroreg = 1  ";

                Cl_FuncionesBD.ActualizaConsulta("QrySaldosInvSaldoInicial", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QrySaldosInvSaldoInicial: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        public static void QryComVentasVendedorTipo(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Strsql = "Select strVendedor" + Environment.NewLine;
                Strsql += ",StrTipo " + Environment.NewLine;
                Strsql += ",Sum(IntValorVentas) as IntVentas " + Environment.NewLine;
                Strsql += "from tblcomisiones" + Environment.NewLine;
                Strsql += "Group by strVendedor,StrTipo    " + Environment.NewLine;

                Cl_FuncionesBD.ActualizaConsulta("QryComVentasVendedorTipo", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QryComVentasVendedorTipo: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        public static void QryPuntos(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Strsql = "Select IntTransaccion" + Environment.NewLine;
                Strsql += ",intdocumento" + Environment.NewLine;
                Strsql += ",StrTercero" + Environment.NewLine;
                Strsql += ",IntPuntos" + Environment.NewLine;
                Strsql += "From TblDocumentos" + Environment.NewLine;
                Strsql += "Where IntPuntos <> 0" + Environment.NewLine;

                Strsql = "Select StrTercero" + Environment.NewLine;
                Strsql += ",Sum(IntPuntos) as IntPuntos" + Environment.NewLine;
                Strsql += "From TblDocumentos" + Environment.NewLine;
                Strsql += "Group by StrTercero" + Environment.NewLine;
                Strsql += "Having Sum(IntPuntos) <> 0" + Environment.NewLine;

                Cl_FuncionesBD.ActualizaConsulta("QryPuntos", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QryPuntos: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        public static void QrySaldosPuntos(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Strsql = "Select IntEmpresa" + Environment.NewLine;
                Strsql += ",IntAno" + Environment.NewLine;
                Strsql += ",IntPeriodo" + Environment.NewLine;
                Strsql += ",StrTercero" + Environment.NewLine;
                Strsql += ",sum(IntsaldoInicial) as IntsaldoInicial" + Environment.NewLine;
                Strsql += ",sum(IntPuntosPeriodo) as IntPuntosPeriodo" + Environment.NewLine;
                Strsql += ",sum(IntPuntosRedimidos) as IntPuntosRedimidos" + Environment.NewLine;
                Strsql += ",sum(IntPuntosvencidos) as IntPuntosvencidos" + Environment.NewLine;
                Strsql += ",(sum(IntsaldoInicial)+sum(IntPuntosPeriodo)-sum (IntPuntosRedimidos)-sum (IntPuntosvencidos))as saldoFinal" + Environment.NewLine;
                Strsql += "from TblPuntos" + Environment.NewLine;
                Strsql += "group by IntEmpresa" + Environment.NewLine;
                Strsql += ",IntAno" + Environment.NewLine;
                Strsql += ",IntPeriodo" + Environment.NewLine;
                Strsql += ",StrTercero" + Environment.NewLine;

                Cl_FuncionesBD.ActualizaConsulta("QrySaldosPuntos", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QrySaldosPuntos: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        public static void QryTerceros(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Strsql = " SELECT TblDocumentos.StrTercero, TblDocumentos.DatFecha";
                Strsql += "From TblDocumentos";
                Strsql += "GROUP BY TblDocumentos.StrTercero, TblDocumentos.DatFecha";
                Strsql += "ORDER BY TblDocumentos.StrTercero, TblDocumentos.DatFecha";

                Strsql = " INSERT INTO QryTercerosFecha ( StrTercero, DatFecha )";
                Strsql = Strsql + " SELECT QryTercerosFech.StrTercero, Max(QryTercerosFech.DatFecha) AS ÚltimoDeDatFecha";
                Strsql = Strsql + " From QryTercerosFech";
                Strsql = Strsql + " GROUP BY QryTercerosFech.StrTercero";


                Strsql = "SELECT TblDocumentos.StrTercero as StrTercero, Max(TblDocumentos.DatFecha) as DatFechaUn" + Environment.NewLine;
                Strsql += "From TblDocumentos" + Environment.NewLine;
                Strsql += "GROUP BY TblDocumentos.StrTercero" + Environment.NewLine;
                Cl_FuncionesBD.ActualizaConsulta("QryTerceros" + auth.app_usuario, Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QryTerceros: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        public static void QryConDetalleDocumentos(byte PModo, ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Strsql = "SELECT TblConDocumentos.IntEmpresa";

                if (auth.app_codigo == 7)
                    Strsql += ",TblConDetalleDocumentos.Id as IntId";
                else
                    Strsql += ",TblConDetalleDocumentos.IntId";

                Strsql += ",TblConDocumentos.IntAno";
                Strsql += ",TblConDocumentos.IntPeriodo" + Environment.NewLine;
                Strsql += ",TblConDetalleDocumentos.StrComprobante" + Environment.NewLine;
                Strsql += ",TblConDetalleDocumentos.IntDocumento" + Environment.NewLine;
                if (PModo == 1)
                    Strsql += ",TblConDetalleDocumentos.StrCuentaNIIF as StrCuenta" + Environment.NewLine;
                else
                    Strsql += ",TblConDetalleDocumentos.StrCuentaPCGA as StrCuenta" + Environment.NewLine;
                Strsql += ",TblConDetalleDocumentos.StrCuentaNIIF as StrCuentaNIIF" + Environment.NewLine;
                Strsql += ",TblConDetalleDocumentos.StrCuentaPCGA as StrCuentaPCGA" + Environment.NewLine;
                Strsql += ",TblConDocumentos.DatFecha AS DatFechaDoc" + Environment.NewLine;
                Strsql += ",TblConDetalleDocumentos.DatFecha AS DatFecha" + Environment.NewLine;
                Strsql += ",TblConDetalleDocumentos.StrTercero" + Environment.NewLine;
                Strsql += ",TblConDetalleDocumentos.StrTercero2" + Environment.NewLine;
                Strsql += ",TblConDetalleDocumentos.StrReferencia" + Environment.NewLine;
                Strsql += ",TblConDetalleDocumentos.StrSucursal" + Environment.NewLine;
                Strsql += ",TblConDetalleDocumentos.StrCCosto" + Environment.NewLine;
                Strsql += ",TblConDetalleDocumentos.StrSubCCosto" + Environment.NewLine;
                Strsql += ",TblConDetalleDocumentos.StrActivo " + Environment.NewLine;
                Strsql += ",(TblConDetalleDocumentos.StrDetalle) AS StrDetalle" + Environment.NewLine;
                Strsql += ",(TblConDetalleDocumentos.IntSaldoAnt) AS IntSaldoAnt" + Environment.NewLine;
                Strsql += ",(TblConDetalleDocumentos.IntDebito) AS IntDebito" + Environment.NewLine;
                Strsql += ",(TblConDetalleDocumentos.IntCredito) AS IntCredito" + Environment.NewLine;
                Strsql += ",(TblConDetalleDocumentos.IntSaldoAnt + TblConDetalleDocumentos.IntDebito - TblConDetalleDocumentos.IntCredito) AS IntSaldo" + Environment.NewLine;
                Strsql += ",(TblConDetalleDocumentos.IntDebito - TblConDetalleDocumentos.IntCredito) AS IntValor" + Environment.NewLine;
                // Strsql += ",TblConDetalleDocumentos.IntBase  AS IntBase" & vbCrLf
                // Strsql += ",TblConDetalleDocumentos.IntBase2  AS IntBase2" & vbCrLf
                Strsql += ",CASE IntDebito When  0 THEN (TblConDetalleDocumentos.IntBase)  ELSE TblConDetalleDocumentos.IntBase * -1  END AS 'IntBase'" + Environment.NewLine;
                Strsql += ",CASE IntDebito When  0 THEN (TblConDetalleDocumentos.IntBase2)  ELSE TblConDetalleDocumentos.IntBase2 * -1  END AS 'IntBase2'" + Environment.NewLine;
                Strsql += "FROM TblConDetalleDocumentos" + Environment.NewLine;
                Strsql += "INNER JOIN TblConDocumentos ON  TblConDocumentos.IntEmpresa = TblConDetalleDocumentos.IntEmpresa AND TblConDocumentos.StrComprobante = TblConDetalleDocumentos.StrComprobante AND TblConDocumentos.IntDocumento = TblConDetalleDocumentos.IntDocumento" + Environment.NewLine;
                if (PModo == 1)
                {
                    Strsql += "INNER JOIN TblPlanContableNIIF as TblPlanContable ON TblConDetalleDocumentos.Intempresa = TblPlancontable.Intempresa and TblPlanContable.StrIdCuenta = TblConDetalleDocumentos.StrCuentaNIIF" + Environment.NewLine;
                    Strsql += "Where TblConDetalleDocumentos.StrCuentaNIIF <> '0'" + Environment.NewLine;
                    Cl_FuncionesBD.ActualizaConsulta("QryConDetalleDocumentosNIIF", Strsql, conexion_sql);
                }
                else
                {
                    Strsql += "INNER JOIN TblPlanContablePCGA as TblPlanContable ON TblConDetalleDocumentos.Intempresa = TblPlancontable.Intempresa and TblPlanContable.StrIdCuenta = TblConDetalleDocumentos.StrCuentaPCGA" + Environment.NewLine;
                    Strsql += "Where TblConDetalleDocumentos.StrCuentaPCGA <> '0'" + Environment.NewLine;
                    Cl_FuncionesBD.ActualizaConsulta("QryConDetalleDocumentosPCGA", Strsql, conexion_sql);
                }
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QryConDetalleDocumentos: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        public static void QryConSaldos(byte PModo, ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Strsql = "SELECT TblConDocumentos.IntEmpresa" + Environment.NewLine;
                Strsql += ",TblConDocumentos.IntAno" + Environment.NewLine;
                Strsql += ",TblConDocumentos.IntPeriodo" + Environment.NewLine;
                Strsql += ",TblConDetalleDocumentos.StrComprobante" + Environment.NewLine;
                Strsql += ",TblConDetalleDocumentos.IntDocumento" + Environment.NewLine;
                if (PModo == 1)
                    Strsql += ",TblConDetalleDocumentos.StrCuentaNIIF as StrCuenta" + Environment.NewLine;
                else
                    Strsql += ",TblConDetalleDocumentos.StrCuentaPCGA as StrCuenta" + Environment.NewLine;

                Strsql += ",(TblConDocumentos.DatFecha) AS DatFechaDoc" + Environment.NewLine;
                Strsql += ",(TblConDetalleDocumentos.DatFecha) AS DatFecha" + Environment.NewLine;
                Strsql += ",(CASE TblPlancontable.IntSaldoTercero When 0 THEN '0' ELSE TblConDetalleDocumentos.StrTercero END) AS StrTercero" + Environment.NewLine;
                Strsql += ",(CASE TblPlancontable.IntSaldoTercero2 When 0 THEN '0' ELSE TblConDetalleDocumentos.StrTercero2 END) AS StrTercero2" + Environment.NewLine;
                Strsql += ",(CASE TblPlancontable.IntSaldoRef When 0 THEN '0' ELSE TblConDetalleDocumentos.strReferencia END) AS StrReferencia" + Environment.NewLine;
                Strsql += ",(CASE TblPlancontable.IntSucursal When 0 THEN '0' ELSE TblConDetalleDocumentos.StrSucursal END) AS StrSucursal" + Environment.NewLine;
                Strsql += ",(CASE TblPlancontable.IntCCosto When 0 THEN '0' ELSE TblConDetalleDocumentos.StrCCosto END) AS StrCCosto" + Environment.NewLine;
                Strsql += ",(CASE TblPlancontable.IntSubCCosto When 0 THEN '0' ELSE TblConDetalleDocumentos.StrSubCCosto END) AS StrSubCCosto" + Environment.NewLine;
                Strsql += ",(CASE TblPlancontable.IntActivoFijo When 0 THEN '0' ELSE TblConDetalleDocumentos.StrActivo END) AS StrActivo" + Environment.NewLine;
                Strsql += ",(TblConDetalleDocumentos.StrDetalle) AS StrDetalle" + Environment.NewLine;
                Strsql += ",(TblConDetalleDocumentos.IntSaldoAnt) AS IntSaldoAnt" + Environment.NewLine;
                Strsql += ",(TblConDetalleDocumentos.IntDebito) AS IntDebito" + Environment.NewLine;
                Strsql += ",(TblConDetalleDocumentos.IntCredito) AS IntCredito" + Environment.NewLine;
                Strsql += ",(TblConDetalleDocumentos.IntSaldoAnt + TblConDetalleDocumentos.IntDebito - TblConDetalleDocumentos.IntCredito) AS IntSaldo" + Environment.NewLine;
                Strsql += ",(TblConDetalleDocumentos.IntDebito - TblConDetalleDocumentos.IntCredito) AS IntValor" + Environment.NewLine;
                Strsql += ",TblConDetalleDocumentos.IntBase  AS IntBase" + Environment.NewLine;
                Strsql += ",TblConDetalleDocumentos.IntBase2  AS IntBase2" + Environment.NewLine;

                Strsql += "FROM TblConDetalleDocumentos" + Environment.NewLine;
                Strsql += "INNER JOIN TblConDocumentos ON  TblConDocumentos.IntEmpresa = TblConDetalleDocumentos.IntEmpresa AND TblConDocumentos.StrComprobante = TblConDetalleDocumentos.StrComprobante AND TblConDocumentos.IntDocumento = TblConDetalleDocumentos.IntDocumento" + Environment.NewLine;

                if (PModo == 1)
                {
                    Strsql += "INNER JOIN TblPlanContableNIIF as TblPlanContable ON  TblConDetalleDocumentos.Intempresa = TblPlancontable.Intempresa and TblPlanContable.StrIdCuenta = TblConDetalleDocumentos.StrCuentaNIIF" + Environment.NewLine;
                    Cl_FuncionesBD.ActualizaConsulta("QryConDetalleDocumentosSalNIIF", Strsql, conexion_sql);
                }
                else
                {
                    Strsql += "INNER JOIN TblPlanContablePCGA as TblPlanContable ON TblConDetalleDocumentos.Intempresa = TblPlancontable.Intempresa and TblPlanContable.StrIdCuenta = TblConDetalleDocumentos.StrCuentaPCGA" + Environment.NewLine;
                    Cl_FuncionesBD.ActualizaConsulta("QryConDetalleDocumentosSalPCGA", Strsql, conexion_sql);
                }

                Strsql = "SELECT IntEmpresa, IntAno, IntPeriodo, Strcuenta,StrTercero,StrTercero2,strReferencia,strSucursal,strCCosto,strSubCCosto,strActivo, min(DatFecha) AS DatFecha";
                Strsql += ",Sum(IntSaldoAnt) AS IntSaldoAnt";
                Strsql += ", Sum(IntDebito) AS IntDebito";
                Strsql += ", Sum(IntCredito) AS IntCredito";
                // Strsql += ", Sum(IntSaldo) AS IntSaldo"
                Strsql += ", Sum(IntSaldoAnt) + Sum(IntDebito) - Sum(IntCredito) AS IntSaldo";
                Strsql += ", Sum(IntValor) AS IntValor" + Environment.NewLine;
                Strsql += ", Sum(IntBase) AS IntBase" + Environment.NewLine;
                Strsql += ", Sum(IntBase2) AS IntBase2" + Environment.NewLine;
                if (PModo == 1)
                    Strsql += "FROM QryConDetalleDocumentosSalNIIF" + Environment.NewLine;
                else
                    Strsql += "FROM QryConDetalleDocumentosSalPCGA" + Environment.NewLine;
                Strsql += "Where StrCuenta <> '0'" + Environment.NewLine;
                Strsql += "GROUP BY IntEmpresa, IntAno, IntPeriodo, strcuenta,StrTercero,StrTercero2,strSucursal,strCCosto,strSubCCosto,strReferencia,strActivo" + Environment.NewLine;

                if (PModo == 1)
                    Cl_FuncionesBD.ActualizaConsulta("QryConSaldosNIIF", Strsql, conexion_sql);
                else
                    Cl_FuncionesBD.ActualizaConsulta("QryConSaldosPCGA", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QryConSaldos: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        public static void QryPlanContableND(byte PModo, ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {

                int EmpresaActual = 1;
                try
                {
                    DataTable dt_empresa = GestionPermisos.ObtenerEmpresaUsuario(auth);
                    EmpresaActual = System.Convert.ToByte(dt_empresa.Rows[0]["IntIdEmpresa"]);
                }
                catch (Exception) { EmpresaActual = 1; }

                Strsql = "Select left(StrIdCuenta,len(stridcuenta) - 2) as Cuenta" + Environment.NewLine;
                if (PModo == 1)
                    Strsql += "From TblPlanContableNIIF" + Environment.NewLine;
                else
                    Strsql += "From TblPlanContablePCGA" + Environment.NewLine;

                Strsql += "Where Len(stridcuenta) > 2" + Environment.NewLine;
                Strsql += "and  IntEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "Group by  left(StrIdCuenta,len(stridcuenta) - 2)" + Environment.NewLine;
                if (PModo == 1)
                    Cl_FuncionesBD.ActualizaConsulta("QryPlanContableNDNIIF", Strsql, conexion_sql);
                else
                    Cl_FuncionesBD.ActualizaConsulta("QryPlanContableNDPCGA", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QryPlanContableND: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        public static void QryCartera(ObjAutenticacion auth, bool BitEdadXFDoc, int DiasBloqueo, short BloqueoDiasXDependencia)
        {
            string Strsql = string.Empty;
            string StrFecha = string.Empty;
            string StrFechaDoc = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);

            try
            {
                Cl_Version.EstablecerConfiguracionRegional();

                if (BitEdadXFDoc)
                {
                    StrFecha = "DatFecha";
                    StrFecha = "CAST(DatFechaActual AS int) - CAST(DatFecha AS int)";
                }
                else
                {
                    StrFecha = "DatVencimiento";
                    StrFecha = "CAST(DatFechaActual AS int) - CAST(DatVencimiento AS int)";
                }

                StrFechaDoc = "CAST(DatFechaActual AS int) - CAST(DatVencimientoDoc AS int) -1";
                StrFechaDoc = "DATEDIFF(day, DatVencimientoDoc,DatFechaActual)";

                Strsql = "Select IntEmpresa" + Environment.NewLine;
                Strsql += ",IntAno" + Environment.NewLine;
                Strsql += ",IntPeriodo" + Environment.NewLine;
                Strsql += ",IntTransaccion" + Environment.NewLine;
                Strsql += ",IntDocumento" + Environment.NewLine;
                Strsql += ",StrClase" + Environment.NewLine;
                Strsql += ",IntCuota" + Environment.NewLine;

                // Strsql += ",isnull(StrPrefijo,'0') as StrPrefijo" + Environment.NewLine;
                Strsql += ",isnull(StrPrefijo,'') as StrPrefijo" + Environment.NewLine;
                // Strsql += ",'0' as StrPrefijo" + Environment.NewLine;
                Strsql += ",StrGrupo" + Environment.NewLine;
                Strsql += ",StrTipoCartera" + Environment.NewLine;
                Strsql += ",DatFecha" + Environment.NewLine;
                Strsql += ",DatVencimiento" + Environment.NewLine;
                Strsql += ",DatFechaActual" + Environment.NewLine;
                Strsql += "," + StrFecha + " as IntEdadDoc" + Environment.NewLine;
                Strsql += "," + StrFechaDoc + " as IntEdadDocDoc" + Environment.NewLine;
                Strsql += ",CASE" + Environment.NewLine;
                Strsql += "When " + StrFecha + " < 0 THEN 1" + Environment.NewLine;
                Strsql += "When " + StrFecha + " >= 0 and  " + StrFecha + " <= 30 THEN 2" + Environment.NewLine;
                Strsql += "When " + StrFecha + " > 30 and " + StrFecha + " <= 60 THEN 3" + Environment.NewLine;
                Strsql += "When " + StrFecha + " > 60 and " + StrFecha + " <= 90 THEN 4" + Environment.NewLine;
                Strsql += "When " + StrFecha + " > 90 and " + StrFecha + " <= 120 THEN 5" + Environment.NewLine;
                Strsql += "When " + StrFecha + " > 120  THEN 6" + Environment.NewLine;
                Strsql += "End as IntGrupo" + Environment.NewLine;
                Strsql += ",IntVrDocumento" + Environment.NewLine;
                Strsql += ",IntSaldoI" + Environment.NewLine;
                Strsql += ",IntIngresos" + Environment.NewLine;
                Strsql += ",IntPagos" + Environment.NewLine;
                Strsql += ",IntSaldoF" + Environment.NewLine;
                Strsql += ",IntIntereses" + Environment.NewLine;
                Strsql += "From QryCarteraEdad" + Environment.NewLine;

                Cl_FuncionesBD.ActualizaConsulta("QryCartera", Strsql, conexion_sql);

                Strsql = "select " + Environment.NewLine;
                Strsql += "QryCartera.IntEmpresa" + Environment.NewLine;
                Strsql += ",QryCartera.IntAno" + Environment.NewLine;
                Strsql += ",QryCartera.IntPeriodo" + Environment.NewLine;
                Strsql += ",TblTerceros.StridTercero as StrTercero" + Environment.NewLine;
                if (BloqueoDiasXDependencia == 1)
                    Strsql += ",TblDocumentos.IntVinculado as IntVinculado" + Environment.NewLine;
                Strsql += ",Sum(qrycartera.IntSaldoF) as IntSaldoF" + Environment.NewLine;
                Strsql += ",Max(qrycartera.IntEdadDoc) as IntEdadDoc" + Environment.NewLine;
                Strsql += ",TblTerceros.IntCupo" + Environment.NewLine;
                Strsql += "from QryCartera" + Environment.NewLine;
                Strsql += "inner join tblTransacciones on QryCartera.IntEmpresa = tblTransacciones.IntEmpresa and QryCartera.IntTransaccion = tblTransacciones.IntidTransaccion" + Environment.NewLine;
                Strsql += "inner join tblDocumentos on QryCartera.IntEmpresa = tblDocumentos.IntEmpresa and QryCartera.IntTransaccion = tblDocumentos.IntTransaccion And QryCartera.IntDocumento = tblDocumentos.IntDocumento" + Environment.NewLine;
                Strsql += "inner join tblTerceros on TblDocumentos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
                Strsql += "Where TblTransacciones.IntCxc = 1" + Environment.NewLine;

                Strsql += "And QryCartera.IntSaldoF > 0" + Environment.NewLine;
                Strsql += "And QryCartera.StrTipoCartera <> '9'" + Environment.NewLine;
                Strsql += "Group by QryCartera.IntEmpresa,QryCartera.IntAno,QryCartera.IntPeriodo,TblTerceros.StridTercero,TblTerceros.intCupo" + Environment.NewLine;
                if (BloqueoDiasXDependencia == 1)
                    Strsql += ",TblDocumentos.IntVinculado ";

                Cl_FuncionesBD.ActualizaConsulta("QryCarteraTercero", Strsql, conexion_sql);

                QryCarteraVencida(auth, DiasBloqueo);
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public static void QryCarteraVencida(ObjAutenticacion auth, int DiasBloqueo)
        {
            string StrSql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);

            try
            {
                StrSql = "select QryCarteraTercero.* from QryCarteraTercero" + Environment.NewLine;
                if (DiasBloqueo > 0)
                    StrSql += "Where intedaddoc > " + DiasBloqueo + Environment.NewLine;
                else
                {
                    StrSql += "INNER JOIN TblTerceros on QryCarteraTercero.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
                    StrSql += "INNER JOIN TblTiposTercero on TblTerceros.IntTipoTercero = TblTiposTercero.IntIdTipoTercero" + Environment.NewLine;
                    StrSql += "Where intedaddoc > TblTiposTercero.IntDiasBloqueoCartera" + Environment.NewLine;
                }

                Cl_FuncionesBD.ActualizaConsulta("QryCarteraVencida", StrSql, conexion_sql);
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public static void QryCarteraEdad(ObjAutenticacion auth, DateTime PFecha)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Cl_Version.EstablecerConfiguracionRegional();

                Strsql = "Select IntEmpresa" + Environment.NewLine;
                Strsql += ",IntAno" + Environment.NewLine;
                Strsql += ",IntPeriodo" + Environment.NewLine;
                Strsql += ",IntTransaccion" + Environment.NewLine;
                Strsql += ",IntDocumento" + Environment.NewLine;
                Strsql += ",StrClase" + Environment.NewLine;
                Strsql += ",IntCuota" + Environment.NewLine;
                Strsql += ",max(StrPrefijo) as StrPrefijo" + Environment.NewLine;
                Strsql += ",StrGrupo" + Environment.NewLine;
                Strsql += ",StrTipoCartera" + Environment.NewLine;
                Strsql += ",max(DatFecha) as DatFecha" + Environment.NewLine;
                Strsql += ",max(DatVencimiento) as DatVencimiento" + Environment.NewLine;
                Strsql += ",max(DatVencimientoDoc) as DatVencimientoDoc" + Environment.NewLine;
                Strsql += ",cast('" + PFecha.ToString(Cl_Fecha.formato_fecha_hginet) + "' as DateTime)  as DatFechaActual" + Environment.NewLine;
                Strsql += ",Sum(IntVrDocumento) as IntVrDocumento" + Environment.NewLine;
                Strsql += ",Sum(IntSaldoI) as IntSaldoI" + Environment.NewLine;
                Strsql += ",Sum(IntIngresos) as IntIngresos" + Environment.NewLine;
                Strsql += ",Sum(IntPagos) as IntPagos" + Environment.NewLine;
                Strsql += ",Sum(IntSaldoI + IntIngresos - IntPagos) as IntSaldoF" + Environment.NewLine;
                Strsql += ",Sum(IntIntereses) as IntIntereses" + Environment.NewLine;
                Strsql += "from qrycarteradet" + Environment.NewLine;
                Strsql += "Group by IntEmpresa" + Environment.NewLine;
                Strsql += ",IntAno" + Environment.NewLine;
                Strsql += ",IntPeriodo" + Environment.NewLine;
                Strsql += ",IntTransaccion" + Environment.NewLine;
                Strsql += ",IntDocumento" + Environment.NewLine;
                Strsql += ",StrClase" + Environment.NewLine;
                Strsql += ",IntCuota" + Environment.NewLine;
                Strsql += ",StrGrupo" + Environment.NewLine;
                Strsql += ",StrTipoCartera" + Environment.NewLine;

                Cl_FuncionesBD.ActualizaConsulta("QryCarteraEdad", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QryCarteraEdad: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        public static void QryCarGrupo(ObjAutenticacion auth)
        {
            string StrSql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);

            StrSql = "SELECT  TblCartera.IntEmpresa" + Environment.NewLine;
            StrSql += ",TblCartera.IntAno" + Environment.NewLine;
            StrSql += ",TblCartera.IntPeriodo" + Environment.NewLine;
            StrSql += ",TblCartera.IntTransaccion" + Environment.NewLine;
            StrSql += ",TblCartera.IntDocumento" + Environment.NewLine;
            StrSql += ",TblCartera.IntCuota" + Environment.NewLine;
            StrSql += ",TblCartera.StrGrupo" + Environment.NewLine;
            StrSql += ",TblCartera.StrTipoCartera" + Environment.NewLine;
            StrSql += ",TblCartera.DatFecha" + Environment.NewLine;
            StrSql += ",TblCartera.DatVencimiento" + Environment.NewLine;
            StrSql += ",TblCartera.IntEdadDoc" + Environment.NewLine;
            StrSql += ",TblCartera.IntSaldoF" + Environment.NewLine;

            StrSql += ",TblDocumentos.IntDocRef" + Environment.NewLine;
            StrSql += ",TblDocumentos.StrLocal" + Environment.NewLine;
            StrSql += ",TblDocumentos.StrTercero" + Environment.NewLine;
            StrSql += ",TblDocumentos.StrDVendedor" + Environment.NewLine;

            int J;
            for (J = 1; J <= 3; J++)
            {
                StrSql += ",(CASE TblCartera.intCuota When '" + J + "' THEN (TblCartera.IntSaldoI)   ELSE 0 END) AS 'SaldoAnt" + J + "'" + Environment.NewLine;
                StrSql += ",(CASE TblCartera.intCuota When '" + J + "' THEN (TblCartera.IntIngresos)  ELSE 0 END) AS 'Ingresos" + J + "'" + Environment.NewLine;
                StrSql += ",(CASE TblCartera.intCuota When '" + J + "' THEN (TblCartera.IntPagos)  ELSE 0 END) AS 'Pagos" + J + "'" + Environment.NewLine;
                StrSql += ",(CASE TblCartera.intCuota When '" + J + "' THEN (TblCartera.IntSaldoF)   ELSE 0 END) AS 'Saldo" + J + "'" + Environment.NewLine;
            }
            StrSql += ",(TblCartera.IntSaldoI)    AS SaldoAnt" + Environment.NewLine;
            StrSql += ",(TblCartera.IntIngresos)  AS Ingresos" + Environment.NewLine;
            StrSql += ",(TblCartera.IntPagos)  AS Pagos" + Environment.NewLine;
            StrSql += ",(TblCartera.IntSaldoF)  AS Saldo" + Environment.NewLine;

            StrSql += "FROM QryCartera as TblCartera " + Environment.NewLine;
            StrSql += "INNER JOIN  TblDocumentos on TblCartera.IntEmpresa = TblDocumentos.IntEmpresa And TblCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblCartera.IntDocumento = TblDocumentos.IntDocumento " + Environment.NewLine;
            StrSql += "left join TblGrupos on TblCartera.StrGrupo = TblGrupos.StrIdGrupo " + Environment.NewLine;

            Cl_FuncionesBD.ActualizaConsulta("QryCarGrupo", StrSql, conexion_sql);
        }

        public static void QryCarteraDet(ObjAutenticacion auth, int EmpresaActual)
        {
            string StrSql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);

            StrSql = "Select TblCartera.intEmpresa" + Environment.NewLine;
            StrSql += ",TblCartera.intAno" + Environment.NewLine;
            StrSql += ",TblCartera.intPeriodo" + Environment.NewLine;
            StrSql += ",TblCartera.intTransaccion" + Environment.NewLine;
            StrSql += ",TblCartera.intDocumento" + Environment.NewLine;
            StrSql += ",TblCartera.DatFecha" + Environment.NewLine;
            StrSql += ",TblCartera.DatVencimiento" + Environment.NewLine;
            StrSql += ",TblDocumentos.DatVencimiento as DatVencimientoDoc" + Environment.NewLine;
            StrSql += ",TblDocumentos.StrClase as StrClase" + Environment.NewLine;
            StrSql += ",TblCartera.intCuota" + Environment.NewLine;
            StrSql += ",TblCartera.StrGrupo" + Environment.NewLine;
            StrSql += ",TblCartera.StrTipoCartera" + Environment.NewLine;
            StrSql += ",TblCartera.StrPrefijo" + Environment.NewLine;
            StrSql += ",IntValorDocumento as IntVrDocumento" + Environment.NewLine;
            StrSql += ",IntValorInicial as IntSaldoI" + Environment.NewLine;
            StrSql += ",0 as IntIngresos" + Environment.NewLine;
            StrSql += ",0 as IntPagos" + Environment.NewLine;
            StrSql += ",0 as IntIntereses" + Environment.NewLine;
            StrSql += "From TblCartera" + Environment.NewLine;
            StrSql += "Inner Join TblDocumentos On TblCartera.IntEmpresa = TblDocumentos.IntEmpresa And TblCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblCartera.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;

            StrSql += "Union all" + Environment.NewLine;
            StrSql += "Select intEmpresa" + Environment.NewLine;
            StrSql += ",intAnoCartera" + Environment.NewLine;
            StrSql += ",intPeriodoCartera" + Environment.NewLine;
            StrSql += ",intTransaccion" + Environment.NewLine;
            StrSql += ",intDocumento" + Environment.NewLine;
            StrSql += ",DatFecha" + Environment.NewLine;
            StrSql += ",DatVencimiento" + Environment.NewLine;
            StrSql += ",DatVencimientoDoc" + Environment.NewLine;
            StrSql += ",StrClase" + Environment.NewLine;
            StrSql += ",intCuota" + Environment.NewLine;
            StrSql += ",StrGrupo" + Environment.NewLine;
            StrSql += ", StrTipoCartera" + Environment.NewLine;
            StrSql += ",Null as StrPrefijo" + Environment.NewLine;
            StrSql += ",IntVrDocumento" + Environment.NewLine;
            StrSql += ",0 as IntSaldoI" + Environment.NewLine;
            StrSql += ",IntValor as IntIngresos" + Environment.NewLine;
            // StrSql += ",round(IntValor,0) as IntIngresos" + Environment.NewLine;
            StrSql += ",0 as IntPagos" + Environment.NewLine;
            StrSql += ",IntIntereses" + Environment.NewLine;

            StrSql += "from QryCarteraIng" + EmpresaActual + Environment.NewLine;
            StrSql += "Union all" + Environment.NewLine;

            StrSql += "Select intEmpresa" + Environment.NewLine;
            StrSql += ",intAno" + Environment.NewLine;
            StrSql += ",intPeriodo" + Environment.NewLine;
            StrSql += ",intTransaccion" + Environment.NewLine;
            StrSql += ",intDocumento" + Environment.NewLine;
            // StrSql += ",Null as DatFecha" + Environment.NewLine;
            // StrSql += ",null as DatVencimiento" + Environment.NewLine;
            StrSql += ",DatFecha" + Environment.NewLine;
            StrSql += ",DatVencimiento" + Environment.NewLine;
            StrSql += ",DatVencimientoDoc" + Environment.NewLine;
            StrSql += ",StrClase" + Environment.NewLine;
            StrSql += ",intCuota" + Environment.NewLine;
            StrSql += ",StrGrupo" + Environment.NewLine;
            StrSql += ",StrTipoCartera" + Environment.NewLine;
            StrSql += ",StrPrefijo" + Environment.NewLine;
            StrSql += ",0 as IntVrDocumento" + Environment.NewLine;
            StrSql += ",0 as IntSaldoI" + Environment.NewLine;
            StrSql += ",0 as IntIngresos" + Environment.NewLine;
            StrSql += ",IntPagos as IntPagos" + Environment.NewLine;
            StrSql += ",0 as IntIntereses" + Environment.NewLine;
            StrSql += "from QryCarteraPag" + Environment.NewLine;

            Cl_FuncionesBD.ActualizaConsulta("QryCarteraDet", StrSql, conexion_sql);
        }

        public static void QryCarteraPag(ObjAutenticacion auth, int CalculaCartera)
        {
            string StrSql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);

            StrSql = "SELECT TblDocPagos.IntEmpresa" + Environment.NewLine;
            StrSql += ",TblDocPagos.IntAno" + Environment.NewLine;
            StrSql += ",TblDocPagos.IntPeriodo" + Environment.NewLine;
            StrSql += ",TblDetallePagos.IntTransaccion" + Environment.NewLine;
            StrSql += ",TblDetallePagos.IntDocumento" + Environment.NewLine;
            StrSql += ",TblDocumentos.StrClase" + Environment.NewLine;
            StrSql += ",TblDetallePagos.IntCuota" + Environment.NewLine;
            StrSql += ",TblDetallePagos.StrGrupo" + Environment.NewLine;
            StrSql += ",TblDetallePagos.StrTipoCartera" + Environment.NewLine;
            StrSql += ",TblDetallePagos.intPago*TblTrPago.IntAccion as IntPagos" + Environment.NewLine;
            StrSql += ",TblDocumentos.DatFecha" + Environment.NewLine;

            switch (CalculaCartera)
            {
                case 1: // Cuotas
                    {
                        StrSql += ",isnull(TblDocumentosCuotas.DatVencimiento,TblDocumentos.DatFecha)as DatVencimiento" + Environment.NewLine;
                        break;
                    }

                default:
                    {
                        StrSql += ",isnull(TblDocumentos.DatVencimiento,TblDocumentos.DatFecha)as DatVencimiento" + Environment.NewLine;
                        break;
                    }
            }

            StrSql += ",isnull(TblDocumentos.DatVencimiento,TblDocumentos.DatFecha)as DatVencimientoDoc" + Environment.NewLine;
            // StrSql += ",TblDocumentosCuotas.DatVencimiento" + Environment.NewLine;
            StrSql += ",CASE When TblDocPagos.IntEstado = 0 THEN  TblTrPago.StrPagoAbr else '' end  as StrPrefijo" + Environment.NewLine;
            StrSql += ",TblDetallePagos.IntDocRef" + Environment.NewLine;
            StrSql += "FROM TblDetallePagos" + Environment.NewLine;
            StrSql += "inner join TblDocPagos ON TblDetallePagos.IntEmpresa = TblDocPagos.IntEmpresa AND TblDetallePagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo And TblDetallePagos.IntRecibo = TblDocPagos.IntRecibo" + Environment.NewLine;
            StrSql += "inner join TblConceptosPago ON  TblDetallePagos.StrConcepto = TblConceptosPago.StrIdConceptoPago" + Environment.NewLine;
            StrSql += "inner Join TblTransacciones  On TblDetallePagos.IntEmpresa = TblTransacciones.IntEmpresa And TblDetallePagos.IntTipoRecibo = TblTransacciones.IntidTransaccion" + Environment.NewLine;
            StrSql += "inner Join TblTransacciones AS TblTRPago On TblDocPagos.IntEmpresa = TblTRPago.IntEmpresa And TblDocPagos.IntTipoRecibo = TblTRPago.IntidTransaccion" + Environment.NewLine;
            StrSql += "Left Join TblDocumentos On TblDetallePagos.IntEmpresa = TblDocumentos.IntEmpresa And TblDetallePagos.IntTransaccion = TblDocumentos.IntTransaccion And TblDetallePagos.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
            // ojo caso 302867
            StrSql += "Left Join TblDocumentosCuotas On TblDetallePagos.IntEmpresa = TblDocumentosCuotas.IntEmpresa And TblDetallePagos.IntTransaccion = TblDocumentosCuotas.IntTransaccion And TblDetallePagos.IntDocumento = TblDocumentosCuotas.IntDocumento  And TblDetallePagos.IntCuota = TblDocumentosCuotas.IntCuota" + Environment.NewLine;
            StrSql += "WHERE TblConceptosPago.intcartera = 1" + Environment.NewLine;
            StrSql += "And TblDetallePagos.intTransaccion <> '0'" + Environment.NewLine;

            Cl_FuncionesBD.ActualizaConsulta("QryCarteraPag", StrSql, conexion_sql);
        }

        public static void QryCarteraIng(ObjAutenticacion auth, int CalculaCartera, int FormaCartera, int EmpresaActual, int TipoCartera)
        {
            string StrSql = "";
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);

            StrSql = GetSqlCartera(CalculaCartera, 1, TipoCartera);
            StrSql += "UNION all" + Environment.NewLine;
            StrSql += GetSqlCartera(FormaCartera, 2, TipoCartera);

            Cl_FuncionesBD.ActualizaConsulta("QryCarteraIng" + EmpresaActual, StrSql, conexion_sql);
        }

        public static string GetSqlCartera(int PTipoCartera, byte PVCxCP, int ManejaTipoCartera)
        {
            string Strsql = "";
            // If PVCxCP = 2 Then
            // PTipoCartera = 2
            // End If
            switch (PTipoCartera)
            {
                case 0: // General
                    {
                        Strsql = "Select TblDocumentos.IntEmpresa" + Environment.NewLine;
                        Strsql += ",TblDocumentos.IntTransaccion" + Environment.NewLine;
                        Strsql += ",TblDocumentos.IntDocumento" + Environment.NewLine;
                        Strsql += ",TblDocumentos.StrClase" + Environment.NewLine;
                        Strsql += ",'1' as IntCuota" + Environment.NewLine;
                        Strsql += ",'0' as StrGrupo" + Environment.NewLine;
                        if (ManejaTipoCartera == 1)
                            Strsql += ",TblDocumentos.StrTipoCartera As StrTipoCartera" + Environment.NewLine;
                        else
                            Strsql += ",'0' as StrTipoCartera" + Environment.NewLine;

                        Strsql += ",TblDocumentos.intAnoCartera" + Environment.NewLine;
                        Strsql += ",TblDocumentos.intPeriodoCartera" + Environment.NewLine;
                        Strsql += ",TblDocumentos.DatFecha" + Environment.NewLine;
                        Strsql += ",isnull(TblDocumentos.DatVencimiento,TblDocumentos.DatFecha) as DatVencimiento" + Environment.NewLine;
                        Strsql += ",isnull(TblDocumentos.DatVencimiento,TblDocumentos.DatFecha) as DatVencimientoDoc" + Environment.NewLine;
                        Strsql += ",CASE IntSoloNeto When  1 THEN ROUND(TblDocumentos.IntNeto,IntDecimalesCartera)  ELSE ROUND(TblDocumentos.IntTotal,IntDecimalesCartera)  END AS IntVrDocumento" + Environment.NewLine;
                        Strsql += ",CASE IntSoloNeto When  1 THEN ROUND(TblDocumentos.IntNeto,IntDecimalesCartera)  ELSE ROUND(TblDocumentos.IntTotal,IntDecimalesCartera)  END AS IntValor" + Environment.NewLine;
                        Strsql += ",TblDocumentos.IntIntereses" + Environment.NewLine;
                        Strsql += "FROM TblDocumentos" + Environment.NewLine;
                        Strsql += "INNER JOIN TblTransacciones ON TblTransacciones.IntEmpresa = TblDocumentos.IntEmpresa AND TblTransacciones.IntIdTransaccion = TblDocumentos.IntTransaccion" + Environment.NewLine;
                        Strsql += "Where TblDocumentos.IntCartera = 1" + Environment.NewLine;
                        switch (PVCxCP)
                        {
                            case 1:
                                {
                                    Strsql += "And TblTransacciones.IntCxC = 1" + Environment.NewLine;
                                    break;
                                }

                            case 2:
                                {
                                    Strsql += "And TblTransacciones.IntCxP = 1" + Environment.NewLine;
                                    break;
                                }

                            default:
                                {
                                    break;
                                }
                        }

                        break;
                    }

                case 1: // Cuotas
                    {
                        Strsql = "Select TblDocumentos.IntEmpresa" + Environment.NewLine;
                        Strsql += ",TblDocumentos.IntTransaccion" + Environment.NewLine;
                        Strsql += ",TblDocumentos.IntDocumento" + Environment.NewLine;
                        Strsql += ",TblDocumentos.StrClase" + Environment.NewLine;
                        Strsql += ",cast(TblDocumentosCuotas.IntCuota as varchar) as IntCuota" + Environment.NewLine;
                        Strsql += ",'0' as StrGrupo" + Environment.NewLine;
                        if (ManejaTipoCartera == 1)
                            Strsql += ",TblDocumentos.StrTipoCartera As StrTipoCartera" + Environment.NewLine;
                        else
                            Strsql += ",'0' as StrTipoCartera" + Environment.NewLine;
                        Strsql += ",TblDocumentos.intAnoCartera" + Environment.NewLine;
                        Strsql += ",TblDocumentos.intPeriodoCartera" + Environment.NewLine;
                        Strsql += ",TblDocumentos.DatFecha" + Environment.NewLine;
                        Strsql += ",isnull(TblDocumentosCuotas.DatVencimiento,TblDocumentos.DatFecha)as DatVencimiento" + Environment.NewLine;
                        Strsql += ",isnull(TblDocumentos.DatVencimiento,TblDocumentos.DatFecha)as DatVencimientoDoc" + Environment.NewLine;
                        Strsql += ",TblDocumentosCuotas.IntValor as IntVrDocumento" + Environment.NewLine;
                        Strsql += ",ROUND(TblDocumentosCuotas.IntValor, IntDecimalesCartera) IntValor " + Environment.NewLine;
                        Strsql += ",ROUND(TblDocumentos.IntIntereses,IntDecimalesCartera) IntIntereses " + Environment.NewLine;
                        Strsql += "FROM TblDocumentos" + Environment.NewLine;
                        Strsql += "INNER JOIN TblDocumentosCuotas ON TblDocumentos.IntEmpresa = TblDocumentosCuotas.IntEmpresa and   TblDocumentos.IntTransaccion = TblDocumentosCuotas.IntTransaccion and TblDocumentos.IntDocumento = TblDocumentosCuotas.IntDocumento" + Environment.NewLine;
                        Strsql += "INNER JOIN TblTransacciones ON TblTransacciones.IntEmpresa = TblDocumentos.IntEmpresa AND TblTransacciones.IntIdTransaccion = TblDocumentos.IntTransaccion" + Environment.NewLine;
                        Strsql += "Where TblDocumentos.IntCartera = 1" + Environment.NewLine;
                        switch (PVCxCP)
                        {
                            case 1:
                                {
                                    Strsql += "And TblTransacciones.IntCxC = 1" + Environment.NewLine;
                                    break;
                                }

                            case 2:
                                {
                                    Strsql += "And TblTransacciones.IntCxP = 1" + Environment.NewLine;
                                    break;
                                }

                            default:
                                {
                                    break;
                                }
                        }


                        Strsql += "UNION" + Environment.NewLine;
                        Strsql += "Select TblDocumentos.IntEmpresa" + Environment.NewLine;
                        Strsql += ",TblDocumentos.IntTransaccion" + Environment.NewLine;
                        Strsql += ",TblDocumentos.IntDocumento" + Environment.NewLine;
                        Strsql += ",TblDocumentos.StrClase" + Environment.NewLine;
                        Strsql += ",'1' as IntCuota" + Environment.NewLine;
                        Strsql += ",'0' as StrGrupo" + Environment.NewLine;
                        if (ManejaTipoCartera == 1)
                            Strsql += ",TblDocumentos.StrTipoCartera As StrTipoCartera" + Environment.NewLine;
                        else
                            Strsql += ",'0' as StrTipoCartera" + Environment.NewLine;
                        Strsql += ",TblDocumentos.intAnoCartera" + Environment.NewLine;
                        Strsql += ",TblDocumentos.intPeriodoCartera" + Environment.NewLine;
                        Strsql += ",TblDocumentos.DatFecha" + Environment.NewLine;
                        Strsql += ",isnull(TblDocumentos.DatVencimiento,TblDocumentos.DatFecha)as DatVencimiento" + Environment.NewLine;
                        Strsql += ",isnull(TblDocumentos.DatVencimiento,TblDocumentos.DatFecha)as DatVencimientoDoc" + Environment.NewLine;
                        Strsql += ",CASE IntSoloNeto When  1 THEN ROUND (TblDocumentos.IntNeto, IntDecimalesCartera)  ELSE ROUND(TblDocumentos.IntTotal, IntDecimalesCartera)  END AS IntVrDocumento" + Environment.NewLine;
                        Strsql += ",CASE IntSoloNeto When  1 THEN ROUND (TblDocumentos.IntNeto, IntDecimalesCartera)  ELSE ROUND(TblDocumentos.IntTotal, IntDecimalesCartera)  END AS IntValor" + Environment.NewLine;
                        Strsql += ",TblDocumentos.IntIntereses" + Environment.NewLine;
                        Strsql += "FROM TblDocumentos" + Environment.NewLine;
                        Strsql += "INNER JOIN TblTransacciones ON TblTransacciones.IntEmpresa = TblDocumentos.IntEmpresa AND TblTransacciones.IntIdTransaccion = TblDocumentos.IntTransaccion" + Environment.NewLine;
                        Strsql += "Where TblDocumentos.IntCartera = 1" + Environment.NewLine;
                        switch (PVCxCP)
                        {
                            case 1:
                                {
                                    Strsql += "And TblTransacciones.IntCxC = 1" + Environment.NewLine;
                                    break;
                                }

                            case 2:
                                {
                                    Strsql += "And TblTransacciones.IntCxP = 1" + Environment.NewLine;
                                    break;
                                }

                            default:
                                {
                                    break;
                                }
                        }
                        Strsql += "And TblTransacciones.IntCausacion = 3" + Environment.NewLine;
                        break;
                    }

                case 2:
                case 3: // Grupo tipo
                    {
                        Strsql = "Select TblDocumentos.IntEmpresa" + Environment.NewLine;
                        Strsql += ",TblDocumentos.IntTransaccion" + Environment.NewLine;
                        Strsql += ",TblDocumentos.IntDocumento" + Environment.NewLine;
                        Strsql += ",TblDocumentos.StrClase" + Environment.NewLine;
                        Strsql += ",TblProductos.StrTipo as IntCuota" + Environment.NewLine;
                        switch (PTipoCartera)
                        {
                            case 2:
                                {
                                    Strsql += ",TblProductos.StrGrupo" + Environment.NewLine;
                                    break;
                                }

                            case 3:
                                {
                                    Strsql += ",'0' as StrGrupo" + Environment.NewLine;
                                    break;
                                }
                        }
                        if (ManejaTipoCartera == 1)
                            Strsql += ",TblDocumentos.StrTipoCartera As StrTipoCartera" + Environment.NewLine;
                        else
                            Strsql += ",'0' as StrTipoCartera" + Environment.NewLine;
                        Strsql += ",TblDocumentos.intAnoCartera" + Environment.NewLine;
                        Strsql += ",TblDocumentos.intPeriodoCartera" + Environment.NewLine;
                        Strsql += ",TblDocumentos.DatFecha" + Environment.NewLine;
                        Strsql += ",isnull(TblDocumentos.DatVencimiento,TblDocumentos.DatFecha)as DatVencimiento" + Environment.NewLine;
                        Strsql += ",isnull(TblDocumentos.DatVencimiento,TblDocumentos.DatFecha)as DatVencimientoDoc" + Environment.NewLine;
                        Strsql += ",round(Sum(TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento + TblDetalleDocumentos.IntValorIva),IntDecimalesCartera) as IntVrDocumento" + Environment.NewLine;
                        Strsql += ",round(Sum(TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento + TblDetalleDocumentos.IntValorIva),IntDecimalesCartera) as IntValor" + Environment.NewLine;
                        Strsql += ",round(Sum(TblDocumentos.IntIntereses), IntDecimalesCartera ) as IntIntereses" + Environment.NewLine;

                        Strsql += "FROM TblDocumentos" + Environment.NewLine;
                        Strsql += "INNER JOIN TblDetalleDocumentos ON TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa AND TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion AND TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento" + Environment.NewLine;
                        Strsql += "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" + Environment.NewLine;
                        Strsql += "INNER JOIN TblTransacciones ON TblTransacciones.IntEmpresa = TblDocumentos.IntEmpresa AND TblTransacciones.IntIdTransaccion = TblDocumentos.IntTransaccion" + Environment.NewLine;
                        Strsql += "Where TblDocumentos.IntCartera = 1" + Environment.NewLine;
                        Strsql += "And TblTransacciones.IntCausacion <> 3" + Environment.NewLine;

                        switch (PVCxCP)
                        {
                            case 1:
                                Strsql += "And TblTransacciones.IntCxC = 1" + Environment.NewLine;
                                break;
                            case 2:
                                Strsql += "And TblTransacciones.IntCxP = 1" + Environment.NewLine;
                                break;
                            default:
                                break;
                        }

                        Strsql += "Group by  TblDocumentos.IntEmpresa, TblDocumentos.IntTransaccion, TblDocumentos.IntDocumento,  TblDocumentos.IntAnoCartera, TblDocumentos.IntPeriodoCartera,TblDocumentos.StrClase, IntDecimalesCartera" + Environment.NewLine;
                        Strsql += ",TblProductos.StrTipo, TblDocumentos.IntDocRef, TblDocumentos.DatFecha, TblDocumentos.DatVencimiento, TblDocumentos.StrTercero, TblDocumentos.StrDVendedor, TblDocumentos.StrReferencia" + Environment.NewLine;

                        switch (PTipoCartera)
                        {
                            case 2:
                                Strsql += ",TblProductos.StrGrupo" + Environment.NewLine;
                                break;
                            case 3:
                                break;
                        }

                        if (ManejaTipoCartera == 1)
                            Strsql += ",TblDocumentos.StrTipoCartera " + Environment.NewLine;

                        Strsql += "UNION" + Environment.NewLine;
                        Strsql += "Select TblDocumentos.IntEmpresa" + Environment.NewLine;
                        Strsql += ",TblDocumentos.IntTransaccion" + Environment.NewLine;
                        Strsql += ",TblDocumentos.IntDocumento" + Environment.NewLine;
                        Strsql += ",TblDocumentos.StrClase" + Environment.NewLine;
                        Strsql += ",'1' as IntCuota" + Environment.NewLine;
                        Strsql += ",'0' as StrGrupo" + Environment.NewLine;

                        if (ManejaTipoCartera == 1)
                            Strsql += ",TblDocumentos.StrTipoCartera As StrTipoCartera" + Environment.NewLine;
                        else
                            Strsql += ",'0' as StrTipoCartera" + Environment.NewLine;

                        Strsql += ",TblDocumentos.intAnoCartera" + Environment.NewLine;
                        Strsql += ",TblDocumentos.intPeriodoCartera" + Environment.NewLine;
                        Strsql += ",TblDocumentos.DatFecha" + Environment.NewLine;
                        Strsql += ",isnull(TblDocumentos.DatVencimiento,TblDocumentos.DatFecha)as DatVencimiento" + Environment.NewLine;
                        Strsql += ",isnull(TblDocumentos.DatVencimiento,TblDocumentos.DatFecha)as DatVencimientoDoc" + Environment.NewLine;
                        Strsql += ",CASE IntSoloNeto When  1 THEN ROUND (TblDocumentos.IntNeto, IntDecimalesCartera)  ELSE ROUND(TblDocumentos.IntTotal, IntDecimalesCartera)  END AS IntVrDocumento" + Environment.NewLine;
                        Strsql += ",CASE IntSoloNeto When  1 THEN ROUND (TblDocumentos.IntNeto, IntDecimalesCartera)  ELSE ROUND(TblDocumentos.IntTotal, IntDecimalesCartera)  END AS IntValor" + Environment.NewLine;

                        Strsql += ",TblDocumentos.IntIntereses" + Environment.NewLine;
                        Strsql += "FROM TblDocumentos" + Environment.NewLine;
                        Strsql += "INNER JOIN TblTransacciones ON TblTransacciones.IntEmpresa = TblDocumentos.IntEmpresa AND TblTransacciones.IntIdTransaccion = TblDocumentos.IntTransaccion" + Environment.NewLine;
                        Strsql += "Where TblDocumentos.IntCartera = 1" + Environment.NewLine;

                        switch (PVCxCP)
                        {
                            case 1:
                                Strsql += "And TblTransacciones.IntCxC = 1" + Environment.NewLine;
                                break;
                            case 2:
                                Strsql += "And TblTransacciones.IntCxP = 1" + Environment.NewLine;
                                break;
                            default:
                                break;
                        }

                        Strsql += "And TblTransacciones.IntCausacion = 3" + Environment.NewLine;
                        break;
                    }
            }

            return Strsql;
        }



        /// <summary>
        /// Script para gestión QryAcumulados
        /// </summary>
        /// <param name="auth"></param>
        public static void QryAcumulados(ObjAutenticacion auth)
        {
            try
            {
                string Strsql = string.Empty;
                int j;
                // Dim PstrTabla As String
                // PstrTabla = "QryAcumulados"

                Strsql = "SELECT QryAcu.IntAno" + Environment.NewLine;
                Strsql += ",QryAcu.IntMes" + Environment.NewLine;
                Strsql += ",QryAcu.StrEmpleado" + Environment.NewLine;
                Strsql += ",QryAcu.intContrato" + Environment.NewLine;
                Strsql += ",sum(QryAcu.intHoras) AS IntHoras" + Environment.NewLine;
                // Strsql += ",sum(QryAcu.intHoras) / Max(TblEmpleados.IntHorasDia) AS IntDias" & vbCrLf

                Strsql += @", ROUND (Round(sum(QryAcu.intHoras),0) / (Select top 1 (Case when TblCalendarioNom.IntHoras > 0 then Round(max(TblCalendarioNom.IntHoras),0) else 1 End * max(TblCalendarioNom.IntEvento))/(Case when TblCalendarioNom.IntDias > 0 then TblCalendarioNom.IntDias else 1 End * max(TblCalendarioNom.IntEvento)) - Case when TblCalendarioNom.IntDias = 0 then 1 else 0 End AS IntDias
					from TblCalendarioNom
					inner join QryAcu acu on TblCalendarioNom.IntAno = acu.intano And TblCalendarioNom.IntMes = acu.intmes
					where ( acu.StrEmpleado = QryAcu.StrEmpleado) and acu.intano = QryAcu.IntAno and acu.intmes = QryAcu.IntMes
					GROUP BY TblCalendarioNom.IntDias,TblCalendarioNom.IntHoras,TblCalendarioNom.IntMes, TblCalendarioNom.IntAno having IntDias > 0 order by IntDias desc), 0) AS IntDias" + Environment.NewLine;

                // Strsql += ",sum(QryAcu.intHoras10) / Max(TblEmpleados.IntHorasDia) AS IntDiasPrima" & vbCrLf
                Strsql += @", ROUND (Round(sum(QryAcu.intHoras10),0) / (Select top 1 (Case when TblCalendarioNom.IntHoras > 0 then Round(max(TblCalendarioNom.IntHoras),0) else 1 End * max(TblCalendarioNom.IntEvento))/(Case when TblCalendarioNom.IntDias > 0 then TblCalendarioNom.IntDias else 1 End * max(TblCalendarioNom.IntEvento)) - Case when TblCalendarioNom.IntDias = 0 then 1 else 0 End AS IntDias
					from TblCalendarioNom
					inner join QryAcu acu on TblCalendarioNom.IntAno = acu.intano And TblCalendarioNom.IntMes = acu.intmes
					where ( acu.StrEmpleado = QryAcu.StrEmpleado) and acu.intano = QryAcu.IntAno and acu.intmes = QryAcu.IntMes
					GROUP BY TblCalendarioNom.IntDias,TblCalendarioNom.IntHoras,TblCalendarioNom.IntMes, TblCalendarioNom.IntAno having IntDias > 0 order by IntDias desc), 0) AS IntDiasPrima" + Environment.NewLine;

                for (j = 1; j <= 11; j++)
                {
                    switch (j)
                    {
                        case 4:
                            {
                                Strsql += ", case When Sum(QryAcu.intValor11 )- ((Sum(QryAcu.intValor11) + Sum(QryAcu.intValor4))* .40  ) > 0 THEN Sum(QryAcu.Intvalor4) +(Sum(QryAcu.Intvalor11) - ((Sum(QryAcu.IntValor11)+ Sum(QryAcu.intValor4))* .40))  ELSE  Sum(QryAcu.intValor4) end  as Intvalor4  " + Environment.NewLine;
                                break;
                            }

                        case 7:
                            {
                                Strsql += ", case When Sum(QryAcu.intValor11 )- ((Sum(QryAcu.intValor11) + Sum(QryAcu.intValor7))* .40  ) > 0 THEN Sum(QryAcu.Intvalor7) +(Sum(QryAcu.Intvalor11) - ((Sum(QryAcu.IntValor11)+ Sum(QryAcu.intValor7))* .40))  ELSE  Sum(QryAcu.intValor7) end  as Intvalor7  " + Environment.NewLine;
                                break;
                            }

                        case 8:
                            {
                                Strsql += ", case When Sum(QryAcu.intValor11 )- ((Sum(QryAcu.intValor11) + Sum(QryAcu.intValor8))* .40  ) > 0 THEN Sum(QryAcu.Intvalor8) +(Sum(QryAcu.Intvalor11) - ((Sum(QryAcu.IntValor11)+ Sum(QryAcu.intValor8))* .40))  ELSE  Sum(QryAcu.intValor8) end  as Intvalor8  " + Environment.NewLine;
                                break;
                            }

                        default:
                            {
                                Strsql += ",Sum(QryAcu.intValor" + j + ") AS IntValor" + j + Environment.NewLine;
                                break;
                            }
                    }
                }

                for (j = 1; j <= 11; j++)
                    Strsql += ",Sum(QryAcu.intHoras" + j + ") AS IntHoras" + j + Environment.NewLine;

                Strsql += "FROM TblEmpleados INNER JOIN QryAcu ON TblEmpleados.StrIdEmpleado = QryAcu.StrEmpleado" + Environment.NewLine;
                Strsql += "Where TblEmpleados.IntSalarioIntegral = 0" + Environment.NewLine;
                Strsql += "GROUP BY QryAcu.IntAno, QryAcu.IntMes,QryAcu.StrEmpleado, QryAcu.intContrato" + Environment.NewLine;

                Strsql += "Union All" + Environment.NewLine;
                Strsql += "SELECT QryAcu.IntAno" + Environment.NewLine;
                Strsql += ",QryAcu.IntMes" + Environment.NewLine;
                Strsql += ",QryAcu.StrEmpleado" + Environment.NewLine;
                Strsql += ",QryAcu.intContrato" + Environment.NewLine;
                Strsql += ",Max(QryAcu.intHoras) AS IntHoras" + Environment.NewLine;
                Strsql += ",Max(QryAcu.intHoras) / Max(TblEmpleados.IntHorasDia) AS IntDias" + Environment.NewLine;
                Strsql += ",Max(QryAcu.intHoras10) / Max(TblEmpleados.IntHorasDia) AS IntDiasPrima" + Environment.NewLine;
                Strsql += ",Sum(QryAcu.intValor1) AS IntValor1" + Environment.NewLine;
                Strsql += ",Sum(QryAcu.intvalor2) AS Intvalor2" + Environment.NewLine;
                Strsql += ",Sum(QryAcu.intvalor3) AS Intvalor3" + Environment.NewLine;
                // 'Aplicacion de la ley 1393 de 2010
                Strsql += ", case When Sum(QryAcu.intValor11 )- ((Sum(QryAcu.intValor11) + Sum(QryAcu.intValor4) * .7 )* .40 ) > 0 THEN Sum(QryAcu.Intvalor4) * .7 +(Sum(QryAcu.Intvalor11) - ((Sum(QryAcu.IntValor11)+ Sum(QryAcu.intValor4) * .7)* .40))  ELSE  Sum(QryAcu.intValor4)* .7 end  as Intvalor4  " + Environment.NewLine;
                Strsql += ",Sum(QryAcu.intvalor5) AS Intvalor5" + Environment.NewLine;
                Strsql += ",Sum(QryAcu.intvalor6) AS Intvalor6" + Environment.NewLine;
                // 'Aplicacion de la ley 1393 de 2010
                Strsql += ", case When Sum(QryAcu.intValor11 )- ((Sum(QryAcu.intValor11) + Sum(QryAcu.intValor7) * .7)* .40  ) > 0 THEN Sum(QryAcu.Intvalor7) * .7 +(Sum(QryAcu.Intvalor11) - ((Sum(QryAcu.IntValor11)+ Sum(QryAcu.intValor7)* .7)* .40))  ELSE  Sum(QryAcu.intValor7)* .7 end  as Intvalor7  " + Environment.NewLine;
                Strsql += ", case When Sum(QryAcu.intValor11 )- ((Sum(QryAcu.intValor11) + Sum(QryAcu.intValor8) * .7)* .40  ) > 0 THEN Sum(QryAcu.Intvalor8) * .7 +(Sum(QryAcu.Intvalor11) - ((Sum(QryAcu.IntValor11)+ Sum(QryAcu.intValor8)* .7)* .40))  ELSE  Sum(QryAcu.intValor8)* .7 end  as Intvalor8 " + Environment.NewLine;
                Strsql += ",Sum(QryAcu.intvalor9) * .7 AS Intvalor9" + Environment.NewLine;
                Strsql += ",Sum(QryAcu.intvalor10) * .7 AS Intvalor10" + Environment.NewLine;
                Strsql += ",Sum(QryAcu.intvalor11)  AS Intvalor11" + Environment.NewLine;

                Strsql += ",Sum(QryAcu.intHoras1) AS IntHoras1" + Environment.NewLine;
                Strsql += ",Sum(QryAcu.intHoras2) AS IntHoras2" + Environment.NewLine;
                Strsql += ",Sum(QryAcu.intHoras3) AS IntHoras3" + Environment.NewLine;
                Strsql += ",Sum(QryAcu.intHoras4) AS IntHoras4" + Environment.NewLine;
                Strsql += ",Sum(QryAcu.intHoras5) AS IntHoras5" + Environment.NewLine;
                Strsql += ",Sum(QryAcu.intHoras6) AS IntHoras6" + Environment.NewLine;
                Strsql += ",Sum(QryAcu.intHoras7) AS IntHoras7" + Environment.NewLine;
                Strsql += ",Sum(QryAcu.intHoras8) AS IntHoras8" + Environment.NewLine;
                Strsql += ",Sum(QryAcu.intHoras9) AS IntHoras9" + Environment.NewLine;
                Strsql += ",Sum(QryAcu.intHoras10) AS IntHoras10" + Environment.NewLine;
                Strsql += ",Sum(QryAcu.intHoras11) AS IntHoras11" + Environment.NewLine;

                Strsql += "FROM TblEmpleados INNER JOIN QryAcu ON TblEmpleados.StrIdEmpleado = QryAcu.StrEmpleado" + Environment.NewLine;
                Strsql += "Where TblEmpleados.IntSalarioIntegral = 1" + Environment.NewLine;
                Strsql += "GROUP BY QryAcu.IntAno, QryAcu.IntMes,QryAcu.StrEmpleado, QryAcu.intContrato" + Environment.NewLine;

                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
                Cl_FuncionesBD.ActualizaConsulta("QryAcumulados", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// Script para gestión QrySaldoPedidos
        /// </summary>
        /// <param name="auth"></param>
        public static void QrySaldoPedidos(ObjAutenticacion auth)
        {
            string StrSql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            bool PedidoXBodega = false, PedidoXLote = false, PedidoXTalla = false, PedidoXColor = false, PedidoXSerie = false, PedidoXDocRef = false,
                PedidoXVinculado = false;

            try
            {
                Cl_Version.EstablecerConfiguracionRegional();

                DataTable dt_empresa = null;
                try
                {
                    dt_empresa = GestionPermisos.ObtenerEmpresaUsuario(auth);
                    PedidoXBodega = System.Convert.ToBoolean(dt_empresa.Rows[0]["IntPedidosXBodega"]);
                    PedidoXLote = System.Convert.ToBoolean(dt_empresa.Rows[0]["IntPedidosXLote"]);
                    PedidoXTalla = System.Convert.ToBoolean(dt_empresa.Rows[0]["IntPedidosXTalla"]);
                    PedidoXColor = System.Convert.ToBoolean(dt_empresa.Rows[0]["IntPedidosXColor"]);
                    PedidoXSerie = System.Convert.ToBoolean(dt_empresa.Rows[0]["IntPedidosXserie"]);
                    PedidoXDocRef = System.Convert.ToBoolean(dt_empresa.Rows[0]["IntPedidosXDctoRef"]);
                    PedidoXVinculado = System.Convert.ToBoolean(dt_empresa.Rows[0]["IntPedidosXVinculado"]);
                }
                catch (Exception) { }

                StrSql = "select QrySaldoPedidosDet.intEmpresa" + Environment.NewLine;
                StrSql += ",QrySaldoPedidosDet.IntAno" + Environment.NewLine;
                StrSql += ",QrySaldoPedidosDet.IntPeriodo" + Environment.NewLine;
                StrSql += ",QrySaldoPedidosDet.IntTransaccion" + Environment.NewLine;
                StrSql += ",QrySaldoPedidosDet.IntDocumento" + Environment.NewLine;
                StrSql += ",QrySaldoPedidosDet.StrProducto" + Environment.NewLine;
                // 822383 - Debe guardar o tomar siempre el ID del pedido original
                StrSql += ",Min(QrySaldoPedidosDet.IntId) as IntId" + Environment.NewLine;
                StrSql += ",TblDocumentos.StrTercero" + Environment.NewLine;
                StrSql += ",TblDocumentos.StrDVendedor" + Environment.NewLine;
                StrSql += ",TblDocumentos.DatFecha" + Environment.NewLine;
                StrSql += ",TblDocumentos.DatVencimiento as DatVence" + Environment.NewLine;
                StrSql += ",TblDocumentos.IntGestion" + Environment.NewLine;

                if (PedidoXBodega == true)
                    StrSql += ",QrySaldoPedidosDet.IntBodega" + Environment.NewLine;
                else
                    StrSql += ",'0' as IntBodega" + Environment.NewLine;

                if (PedidoXLote == true)
                    StrSql += ",QrySaldoPedidosDet.StrLote" + Environment.NewLine;
                else
                    StrSql += ",0 as StrLote" + Environment.NewLine;

                if (PedidoXTalla == true)
                    StrSql += ",QrySaldoPedidosDet.StrTalla" + Environment.NewLine;
                else
                    StrSql += ",0 as StrTalla" + Environment.NewLine;

                if (PedidoXColor == true)
                    StrSql += ",QrySaldoPedidosDet.StrColor" + Environment.NewLine;
                else
                    StrSql += ",0 as StrColor" + Environment.NewLine;

                if (PedidoXSerie == true)
                    StrSql += ",QrySaldoPedidosDet.StrSerie" + Environment.NewLine;
                else
                    StrSql += ",0 as StrSerie" + Environment.NewLine;

                if (PedidoXDocRef == true)
                    StrSql += ",IntDocumentoRef" + Environment.NewLine;
                else
                    StrSql += ",0 as IntDocumentoRef" + Environment.NewLine;

                if (PedidoXVinculado == true)
                    StrSql += ",QrySaldoPedidosDet.StrVinculado" + Environment.NewLine;
                else
                    StrSql += ",0 as StrVinculado" + Environment.NewLine;
                // StrSql += ",StrVendedor" & vbCrLf
                // StrSql += ",TblDetalleDocumentos.StrVendedor as StrVendedor" & vbCrLf

                StrSql += ",Max(QrySaldoPedidosDet.IntValor) as IntValor" + Environment.NewLine;
                StrSql += ",Max(QrySaldoPedidosDet.IntPorDescuento) as IntPorDescuento" + Environment.NewLine;
                StrSql += ",0 as IntPedidoInicial" + Environment.NewLine;
                StrSql += ",Sum(QrySaldoPedidosDet.IntSaldoAnterior) as IntSaldoAnterior" + Environment.NewLine;
                StrSql += ",Sum(QrySaldoPedidosDet.IntPedido) as IntPedido" + Environment.NewLine;
                StrSql += ",Sum(QrySaldoPedidosDet.IntDespachado) as IntDespachado" + Environment.NewLine;
                StrSql += ",Sum(QrySaldoPedidosDet.IntCancelado) as IntCancelado" + Environment.NewLine;
                StrSql += ",Sum(QrySaldoPedidosDet.IntSaldoAnterior) + Sum(QrySaldoPedidosDet.IntPedido) - Sum(QrySaldoPedidosDet.IntDespachado) - Sum(QrySaldoPedidosDet.IntCancelado) as IntSaldoFinal" + Environment.NewLine;
                StrSql += "From QrySaldoPedidosDet" + Environment.NewLine;
                StrSql += "INNER JOIN TblDocumentos on QrySaldoPedidosDet.IntEmpresa = TblDocumentos.IntEmpresa and QrySaldoPedidosDet.IntTransaccion = TblDocumentos.IntTransaccion and QrySaldoPedidosDet.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
                // StrSql += "INNER JOIN TblDetalleDocumentos on QrySaldoPedidosDet.IntEmpresa = TblDetalleDocumentos.IntEmpresa and QrySaldoPedidosDet.IntTransaccion = TblDetalleDocumentos.IntTransaccion and QrySaldoPedidosDet.IntDocumento = TblDetalleDocumentos.IntDocumento and QrySaldoPedidosDet.StrProducto = TblDetalleDocumentos.StrProducto" & vbCrLf
                StrSql += "Group By QrySaldoPedidosDet.intEmpresa" + Environment.NewLine;
                StrSql += ",QrySaldoPedidosDet.IntAno" + Environment.NewLine;
                StrSql += ",QrySaldoPedidosDet.IntPeriodo" + Environment.NewLine;
                StrSql += ",QrySaldoPedidosDet.IntTransaccion" + Environment.NewLine;
                StrSql += ",QrySaldoPedidosDet.IntDocumento" + Environment.NewLine;
                StrSql += ",QrySaldoPedidosDet.StrProducto" + Environment.NewLine;

                if (PedidoXBodega == true)
                    StrSql += ",QrySaldoPedidosDet.IntBodega" + Environment.NewLine;

                if (PedidoXLote == true)
                    StrSql += ",QrySaldoPedidosDet.StrLote" + Environment.NewLine;

                if (PedidoXTalla == true)
                    StrSql += ",QrySaldoPedidosDet.StrTalla" + Environment.NewLine;

                if (PedidoXColor == true)
                    StrSql += ",QrySaldoPedidosDet.StrColor" + Environment.NewLine;

                if (PedidoXSerie == true)
                    StrSql += ",QrySaldoPedidosDet.StrSerie" + Environment.NewLine;

                if (PedidoXDocRef == true)
                    StrSql += ",IntDocumentoRef" + Environment.NewLine;

                if (PedidoXVinculado == true)
                    StrSql += ",QrySaldoPedidosDet.StrVinculado" + Environment.NewLine;

                StrSql += ",TblDocumentos.StrTercero" + Environment.NewLine;
                StrSql += ",TblDocumentos.StrDVendedor" + Environment.NewLine;
                StrSql += ",TblDocumentos.DatFecha" + Environment.NewLine;
                StrSql += ",TblDocumentos.DatVencimiento" + Environment.NewLine;
                StrSql += ",TblDocumentos.IntGestion" + Environment.NewLine;

                Cl_FuncionesBD.ActualizaConsulta("QrySaldoPedidos", StrSql, conexion_sql);
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// Script para gestión QryMovimientosCaja
        /// </summary>
        /// <param name="auth"></param>
        public static void QryMovimientosCaja(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Cl_Version.EstablecerConfiguracionRegional();

                Strsql = @"SELECT        1 AS Reg, Sum(TblDetalleMovCaja.IntValor) AS Valor, Sum(CASE TblDetalleMovCaja.IntTipo WHEN 0 THEN TblDetalleMovCaja.IntValor ELSE 0 END) AS Base, 
                         Sum(CASE TblDetalleMovCaja.IntTipo WHEN 1 THEN TblDetalleMovCaja.IntValor ELSE 0 END) AS Retiros, Sum(CASE TblDetalleMovCaja.IntTipo WHEN 2 THEN TblDetalleMovCaja.IntValor ELSE 0 END) AS Cierre, 
                         Sum(CASE TblDetalleMovCaja.IntTipo WHEN 4 THEN 0 ELSE 0 END) AS Recaudos, Sum(CASE TblDetalleMovCaja.IntTipo WHEN 3 THEN 0 ELSE 0 END) AS Ventas, TblDetalleMovCaja.IdDetReg AS IdDetReg, 
                         TblDetalleMovCaja.IntIdRegCaja AS IntIdRegCaja, TblDetalleMovCaja.DatFecha AS DatFecha, TblMovimientosCaja.StrIdCaja AS StrCaja, TblMovimientosCaja.DatFechaA AS DatFechaA, '0' AS StrProducto, 
                         TblMovimientosCaja.IntEstado
                         FROM            QryDocumentosTurno AS TblDetalleMovCaja INNER JOIN
                                                 TblMovimientosCaja ON TblDetalleMovCaja.IntIdRegCaja = TblMovimientosCaja.IntIdRegistroCaja
                         WHERE        IntIdRegistroCaja > 0
                         GROUP BY TblDetalleMovCaja.IdDetReg, TblDetalleMovCaja.IntIdRegCaja, TblDetalleMovCaja.DatFecha, TblMovimientosCaja.StrIdCaja, TblMovimientosCaja.DatFechaA, TblMovimientosCaja.IntEstado
                         UNION ALL
                         SELECT        2 AS Reg, Sum(TblDetalleMovCaja.IntValor) AS Valor, 0 AS Base, 0 AS Retiros, 0 AS Cierre, 0 AS Recaudos, 
                                                 Sum(CASE TblDetalleMovCaja.IntTipo WHEN 3 THEN (TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento + TblDetalleDocumentos.IntValorIva) ELSE 0 END) AS Ventas, 
                                                 TblDetalleMovCaja.IdDetReg AS IdDetReg, TblDetalleMovCaja.IntIdRegCaja AS IntIdRegCaja, TblDetalleMovCaja.DatFecha AS DatFecha, TblMovimientosCaja.StrIdCaja AS StrCaja, TblMovimientosCaja.DatFechaA AS DatFechaA, 
                                                 TblDetalleDocumentos.StrProducto AS StrProducto, TblMovimientosCaja.IntEstado
                         FROM            QryDocumentosTurno AS TblDetalleMovCaja INNER JOIN
                                                 TblMovimientosCaja ON TblDetalleMovCaja.IntIdRegCaja = TblMovimientosCaja.IntIdRegistroCaja INNER JOIN
                                                 TblDocumentos ON TblMovimientosCaja.IntIdRegistroCaja = TblDocumentos.IntTurno INNER JOIN
                                                 TblDetalleDocumentos ON TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa AND TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion AND 
                                                 TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento
                         WHERE        TblDetalleMovCaja.IntTipo = 3 AND IntIdRegistroCaja > 0
                         GROUP BY TblDetalleMovCaja.IdDetReg, TblDetalleMovCaja.IntIdRegCaja, TblDetalleMovCaja.DatFecha, TblMovimientosCaja.StrIdCaja, TblMovimientosCaja.DatFechaA, TblDetalleDocumentos.StrProducto, TblMovimientosCaja.IntEstado";

                Cl_FuncionesBD.ActualizaConsulta("QryMovimientosCaja", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QryMovimientosCaja: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        /// <summary>
        /// Script para gestión QryCuadreCaja
        /// </summary>
        /// <param name="auth"></param>
        public static void QryCuadreCaja(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Cl_Version.EstablecerConfiguracionRegional();

                Strsql = @"SELECT   1 as Reg,     TblDetalleMovCaja1.IntFormaPago, TblMovimientosCaja.StrIdCaja AS StrCaja, TblDetalleMovCaja.StridUsuario AS StrUsuario, TblDetalleMovCaja.DatFecha, '0' AS IntTransaccion, 0 AS IntDocumento, 
                         CASE WHEN TblDetalleMovCaja.IntTipo = 0 THEN Sum(TblDetalleMovCaja.IntValor) ELSE 0 END AS Base, 0 AS Ventas, 0 AS Pagos, 0 AS Cambio, 0 AS Recaudos, 0 AS Egresos, 
                         CASE WHEN TblDetalleMovCaja.IntTipo = 1 THEN sum(TblDetalleMovCaja.IntValor) ELSE 0 END AS Retiros
                         FROM            TblMovimientosCaja INNER JOIN
                                                 TblDetalleMovCaja ON TblMovimientosCaja.IntIdRegistroCaja = TblDetalleMovCaja.IntIdRegCaja INNER JOIN
                                                 TblDetalleMovCaja1 ON TblDetalleMovCaja.IdDetReg = TblDetalleMovCaja1.IdDetReg
                         GROUP BY TblDetalleMovCaja.IntTipo, TblDetalleMovCaja1.IntFormaPago, TblMovimientosCaja.StrIdCaja, TblDetalleMovCaja.StridUsuario, TblDetalleMovCaja.DatFecha, TblDetalleMovCaja.IntDocumento
                         UNION ALL
                         SELECT   2 as Reg,     TblDocumentosPago.IntForPago AS IntFormaPago, TblDocumentos.IntCaja AS StrCaja, TblDocumentos.StrUsuarioGra AS StrUsuario, TblDocumentos.DatFecha, TblDocumentos.IntTransaccion, TblDocumentos.IntDocumento, 
                                                 0 AS Base, (TblDocumentos.IntTotal * TblTransacciones.IntOperacionDoc) AS Ventas, (TblDocumentosPago.IntValor * TblTransacciones.IntOperacionDoc) AS Pagos, 
                                                 (TblDocumentos.IntCambio * TblTransacciones.IntOperacionDoc) AS Cambio, 0 AS Recaudos, 0 AS Egresos, 0 AS Retiros
                         FROM            TblDocumentosPago INNER JOIN
                                                 TblDocumentos ON TblDocumentosPago.IntDocumento = TblDocumentos.IntDocumento AND TblDocumentosPago.IntTransaccion = TblDocumentos.IntTransaccion AND 
                                                 TblDocumentosPago.IntEmpresa = TblDocumentos.IntEmpresa INNER JOIN
                                                 TblFormasdepago ON TblDocumentosPago.IntForPago = TblFormasdepago.IntidFormaPago INNER JOIN
                                                 TblTransacciones ON TblDocumentosPago.IntTransaccion = TblTransacciones.IntIdTransaccion AND TblDocumentosPago.IntEmpresa = TblTransacciones.IntEmpresa
                         UNION ALL
                         SELECT   3 as Reg,     TblForPagos.IntForPago AS IntFormaPago, TblMovimientosCaja.StrIdCaja AS StrCaja, TblDocPagos.StrUsuarioGra AS StrUsuario, TblDocPagos.DatFechaPago AS DatFecha, TblDocPagos.IntTipoRecibo, 
                                                 TblDocPagos.IntRecibo AS IntDocumento, 0 AS Base, 0 AS Ventas, 0 AS Pagos, 0 AS Cambio, SUM(CASE WHEN TblTransacciones.IntCuadre = 1 THEN TblForPagos.IntValor ELSE 0 END) AS Recaudos, 
                                                 SUM(CASE WHEN TblTransacciones.IntCuadre = - 1 THEN TblForPagos.IntValor ELSE 0 END) AS Egresos, 0 AS Retiros
                         FROM            TblForPagos INNER JOIN
                                                 TblDocPagos ON TblForPagos.IntEmpresa = TblDocPagos.IntEmpresa AND TblForPagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo AND TblForPagos.IntRecibo = TblDocPagos.IntRecibo INNER JOIN
                                                 TblTransacciones ON TblDocPagos.IntEmpresa = TblTransacciones.IntEmpresa AND TblDocPagos.IntTipoRecibo = TblTransacciones.IntIdTransaccion INNER JOIN
                                                 TblMovimientosCaja ON TblForPagos.IntTurno = TblMovimientosCaja.IntIdRegistroCaja
                         WHERE        TblForPagos.IntTurno > 0
                         GROUP BY TblForPagos.IntForPago, TblMovimientosCaja.StrIdCaja, TblDocPagos.StrUsuarioGra, TblDocPagos.DatFechaPago, TblDocPagos.IntTipoRecibo, TblDocPagos.IntRecibo";

                Cl_FuncionesBD.ActualizaConsulta("QryCuadreCaja", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QryCuadreCaja: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

        /// <summary>
        /// Script para gestión QrySaldoPedidosIng
        /// </summary>
        /// <param name="auth"></param>
        public static void QrySaldoPedidosIng(ObjAutenticacion auth)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
            try
            {
                Cl_Version.EstablecerConfiguracionRegional();

                DataTable dt_empresa = GestionPermisos.ObtenerEmpresaUsuario(auth);

                Strsql = @"SELECT TblDetalleDocumentos.IntEmpresa
                        ,TblDocumentos.IntAno
                        ,TblDocumentos.IntPeriodo
                        ,TblDetalleDocumentos.IntTransaccion
                        ,TblDetalleDocumentos.IntDocumento
                        ,TblDetalleDocumentos.IntBodega
                        ,TblDetalleDocumentos.StrVinculado";

                //,TblDetalleDocumentos.StrVendedor
                Strsql += @",TblDetalleDocumentos.StrProducto
                        ,TblDetalleDocumentos.Intid
                        ,TblDetalleDocumentos.StrLote
                        ,TblDetalleDocumentos.StrTalla
                        ,TblDetalleDocumentos.StrColor
                        ,TblDetalleDocumentos.StrSerie";

                //820451 - Se tenía IntCantidadDoc, se cambia para que muestre el valor cuando se tenga Menudeo
                Strsql += @",TblDetalleDocumentos.IntCantidad as IntPedido";

                //,TblDetalleDocumentos.IntValorUnitario
                Strsql += @",TblDetalleDocumentos.IntValorUnitario
                        ,TblDetalleDocumentos.IntPorDescuento";

                bool IntPedidosXDctoRef = Convert.ToBoolean(dt_empresa.Rows[0]["IntPedidosXDctoRef"]);

                if (IntPedidosXDctoRef)
                    Strsql += @",TblDocumentos.intdocRef as IntDocumentoRef";
                else
                    Strsql += @",0 as IntDocumentoRef";

                Strsql += @"FROM TblTransacciones INNER JOIN (TblDocumentos INNER JOIN TblDetalleDocumentos ON (TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento) AND (TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion) AND (TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa)) ON (TblTransacciones.IntEmpresa = TblDocumentos.IntEmpresa) AND (TblTransacciones.IntIdTransaccion = TblDocumentos.IntTransaccion)
                        Where TblTransacciones.IntTipoPedido= 1 or TblTransacciones.IntTipoPedido= 4";

                Cl_FuncionesBD.ActualizaConsulta("QrySaldoPedidosIng", Strsql, conexion_sql);
            }
            catch (Exception exception)
            {
                string datos_validacion = string.Format("Mensaje QrySaldoPedidosIng: {0} - ConexionBD: {1} - Script {2}", exception.Message, conexion_sql, Strsql);
                Almacenar(datos_validacion, auth.empresa_identificacion);
            }
        }

    }
}
