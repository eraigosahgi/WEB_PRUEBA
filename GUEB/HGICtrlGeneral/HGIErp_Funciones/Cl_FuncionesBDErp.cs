using ClosedXML.Excel;
using HGICtrlGeneral.Administracion;
using HGICtrlGeneral.Configuracion;
using HGICtrlGeneral.Terceros;
using HGICtrlGeneral.Usuarios;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.ControllerSql;
using HGIData.Modelo;
using HGIData.Objetos;
using HGIDataMigraciones;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGIDataMigraciones.Migracion;


namespace HGICtrlGeneral.HGIErp_Funciones
{
    public class Cl_FuncionesBDErp : BaseObject<TblEmpresas>
    {
        #region Constructores 
        public Cl_FuncionesBDErp(ModeloAutenticacion autenticacion) : base(autenticacion) { }
        #endregion


        #region  Objetos

        public class ResumenCartera
        {
            public int Empresa { get; set; }
            public string Tr { get; set; }
            public string Des { get; set; }
            public int Doc { get; set; }
            public int Cuota { get; set; }
            public string Grupo { get; set; }
            public string Tc { get; set; }
            public string Inmueble { get; set; }
            public string DocRef { get; set; }
            public string Referencia { get; set; }
            public DateTime Fecha { get; set; }
            public int Edad { get; set; }
            public decimal Valor { get; set; }
            public decimal Aplicar { get; set; }
            public Guid Guid { get; set; }

        }

        public class DetallePago
        {
            public Guid IdSeguridad { get; set; }
            public string transaccion { get; set; }
            public string descripcion { get; set; }
            public int documento { get; set; }
            public DateTime fecha { get; set; }
            public string concepto { get; set; }
            public decimal valor { get; set; }
        }

        public class DetalleDoc
        {
            public Guid IdSeguridad { get; set; }
            public string producto { get; set; }
            public string descripcion { get; set; }
            public decimal cantidad { get; set; }
            public decimal valor { get; set; }
            public decimal costo { get; set; }

        }

        public class MovTercero
        {
            public Guid IdSeguridad { get; set; }
            public string Transaccion { get; set; }
            public string Descripcion { get; set; }
            public int Documento { get; set; }
            public string DocRef { get; set; }
            public DateTime Fecha { get; set; }
            public decimal Valor { get; set; }
            public decimal Iva { get; set; }
            public decimal Total { get; set; }

        }

        #endregion


        #region Valida

        public bool ValidaModificarDocumento(string PStrTransaccion, int PintDocumento)
        {
            try
            {
                DataTable FacturaE = GetTabla("TblFacturaE", PStrTransaccion, PintDocumento);

                if (FacturaE.Rows.Count != 0)
                {
                    if (Convert.ToInt32(FacturaE.Rows[0]["IntProceso"]) < 8 | Convert.ToInt32(FacturaE.Rows[0]["IntProceso"]) == 92 | Convert.ToInt32(FacturaE.Rows[0]["IntProceso"]) == 93)
                        return true;
                    else
                        return false;
                }
                else
                    return true;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public bool ValidaFechaPeriodo(DateTime PFecha, bool PbolMensaje)
        {
            try
            {
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
                int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;
                int IdAplicativo = autenticacion.App_Codigo;
                DateTime FechaInicial = DateTime.Now;
                DateTime FechaFinal = DateTime.Now;

                if (IdAplicativo == 25)
                {
                    DataTable datos_calendario = new DataTable();
                    datos_calendario = GetTabla("TblCalendarioNom", string.Empty);

                    if (datos_calendario.Rows.Count > 0)
                    {
                        FechaInicial = Convert.ToDateTime(datos_calendario.Rows[0]["DatFechaInicial"]).Date;
                        FechaFinal = Convert.ToDateTime(datos_calendario.Rows[0]["DatFechaFinal"]).Date;
                    }
                }
                else
                {
                    DataTable datos_calendario = new DataTable();
                    datos_calendario = GetTabla("TblCalendarioAdm", string.Empty);

                    if (datos_calendario.Rows.Count > 0)
                    {
                        FechaInicial = Convert.ToDateTime(datos_calendario.Rows[0]["DatFechaInicial"]).Date;
                        FechaFinal = Convert.ToDateTime(datos_calendario.Rows[0]["DatFechaFinal"]).Date;
                    }
                }

                PFecha = PFecha.Date;

                if (PFecha < FechaInicial || PFecha > FechaFinal)
                {
                    if (PbolMensaje)
                    {
                        throw new ApplicationException("Fecha no pertenece al Periodo");
                    }

                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public bool ValidaDocCon(string PComprobante, long PDocumento)
        {
            string Strsql;
            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int Registros;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Strsql = "select Count(IntDocumento) from TblConDocumentos" + Environment.NewLine;
            Strsql += "Where intempresa = " + EmpresaActual + Environment.NewLine;
            Strsql += "And StrComprobante = '" + PComprobante + "'" + Environment.NewLine;
            Strsql += "And intdocumento = " + PDocumento;

            try
            {
                Registros = Convert.ToInt32(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));
                if (Registros > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public long ValidaDocumentoReferencia(string PstrTransaccion, string PstrTercero, long PintDocumento, string PintDocumentoRef)
        {
            try
            {
                string Strsql;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                Strsql = "select IntDocumento  from TblDocumentos" + Environment.NewLine;
                Strsql += "Where inttransaccion = '" + PstrTransaccion + "'" + Environment.NewLine;
                Strsql += "And StrTercero = '" + PstrTercero + "'" + Environment.NewLine;
                Strsql += "And intdocRef = '" + PintDocumentoRef + "'" + Environment.NewLine;
                Strsql += "And intempresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                Strsql += "And intdocumento <> " + PintDocumento + Environment.NewLine;

                return Convert.ToInt64(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql));
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public int ValidaTerceroCarteraVencida(string PTercero, bool punto_venta = false)
        {
            try
            {
                string Strsql;
                int IntDias;
                int ControlDias = 0;
                int DiasGracia;
                int DiasBloqueo = 0;
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
                int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                DiasGracia = GetTerceroCampoInteger(PTercero, "IntDiasGracia");
                DataTable datos_empresa = new DataTable();
                datos_empresa = GetTabla("TblEmpresas", autenticacion.App_Parametros.UsuarioCodigoEmpresa.ToString());

                if (datos_empresa.Rows.Count > 0)
                {
                    ControlDias = Convert.ToInt32(datos_empresa.Rows[0]["IntControlDiasCartera"]);
                    DiasBloqueo = Convert.ToInt32(datos_empresa.Rows[0]["IntDiasBloqueoCartera"]);
                }

                if (ControlDias == 0 && !punto_venta)
                    return 0;

                ObjAutenticacion auth = new ObjAutenticacion();
                auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
                auth.bd_servidor = autenticacion.BD_Servidor;
                auth.bd_nombre = autenticacion.BD_Nombre;
                auth.bd_usuario = autenticacion.BD_Usuario;
                auth.bd_clave = autenticacion.BD_Clave;
                auth.app_codigo = autenticacion.App_Codigo;
                auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
                auth.app_usuario = autenticacion.App_Usuario;
                auth.modo_control_serial = 0;

                GestionVistas.QryCarteraVencida(auth, DiasBloqueo);

                Strsql = "select IntEdadDoc as Dias" + Environment.NewLine;
                Strsql += "from QryCarteravencida" + Environment.NewLine;
                Strsql += "where IntEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "And IntAno = " + AgnoActual + Environment.NewLine;
                Strsql += "And IntPeriodo = " + PeriodoActual + Environment.NewLine;
                Strsql += "And StrTercero = '" + PTercero + "'" + Environment.NewLine;

                try
                {
                    IntDias = Convert.ToInt32(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql));
                    IntDias = IntDias - DiasGracia - DiasBloqueo;
                }
                catch (Exception ex)
                {
                    IntDias = 0;
                }

                if (IntDias > 0)
                    return 1;
                else
                    return 0;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal ValidaTerceroCupoPuntoVenta(string PTercero, decimal Cupo)
        {
            try
            {
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
                int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

                string StrSql;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                StrSql = "select Sum(IntSaldoF) as Saldo" + Environment.NewLine;
                StrSql += "from QryCartera as TblCartera" + Environment.NewLine;
                StrSql += "INNER JOIN TblDocumentos ON TblCartera.IntEmpresa     = TblDocumentos.IntEmpresa " + Environment.NewLine;
                StrSql += "AND TblCartera.IntTransaccion = TblDocumentos.IntTransaccion " + Environment.NewLine;
                StrSql += "AND TblCartera.IntDocumento   = TblDocumentos.IntDocumento" + Environment.NewLine;
                StrSql += "INNER JOIN TblTransacciones ON TblCartera.IntEmpresa     = TblTransacciones.IntEmpresa " + Environment.NewLine;
                StrSql += "AND TblCartera.IntTransaccion = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
                StrSql += "WHERE TblCartera.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                StrSql += "AND TblCartera.IntAno     = " + AgnoActual + Environment.NewLine;
                StrSql += "AND TblCartera.IntPeriodo = " + PeriodoActual + Environment.NewLine;
                StrSql += "AND TblDocumentos.StrTercero = '" + PTercero + "'" + Environment.NewLine;
                StrSql += "AND TblTransacciones.IntCxC = 1" + Environment.NewLine;

                decimal saldo = 0;
                decimal cupoDisponible = 0;

                try
                {
                    saldo = Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(StrSql, conexion_sql));
                    cupoDisponible = Cupo - saldo;
                }
                catch (Exception ex)
                {
                    if (ex.Message.ToLower().Contains("dbnull"))
                    {
                        return Cupo;
                    }
                    cupoDisponible = 0;
                }

                return cupoDisponible;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        private bool ValidarCampoTabla(int nrocolorigen, string tabla_afectar, string Condicion)
        {
            string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
            DataTable dt = new DataTable();
            var CMD = new HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);

            string sql;
            int nroColDestino;
            sql = "Select top 1 * from " + tabla_afectar + Environment.NewLine;
            sql = sql + Condicion;

            dt = CMD.SelectSqlDataSet(sql, "TB1").Tables[0];

            nroColDestino = dt.Columns.Count;
            nroColDestino = nrocolorigen;
            if (nrocolorigen == nroColDestino)
                return true;
            else
                return false;
        }


        public object LoteProximoVencer(string Producto, string Bodega, int TipoConsulta)
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            ObjAutenticacion auth = new ObjAutenticacion();
            auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
            auth.bd_servidor = autenticacion.BD_Servidor;
            auth.bd_nombre = autenticacion.BD_Nombre;
            auth.bd_usuario = autenticacion.BD_Usuario;
            auth.bd_clave = autenticacion.BD_Clave;
            auth.app_codigo = autenticacion.App_Codigo;
            auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
            auth.app_usuario = autenticacion.App_Usuario;
            auth.modo_control_serial = 0;

            Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, auth.app_codigo, auth.app_usuario);

            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

            if (TipoConsulta == 0)
            {
                Strsql = "SELECT Top 1" + Environment.NewLine;
                Strsql += "QrySaldosInvCant.StrLote as Lote" + Environment.NewLine;
            }
            else
            {
                Strsql = "SELECT QrySaldosInvCant.StrLote as Lote" + Environment.NewLine;
                Strsql += ",QrySaldosInvCant.StrTalla as Talla" + Environment.NewLine;
                Strsql += ",QrySaldosInvCant.StrColor as Color" + Environment.NewLine;
                Strsql += ",QrySaldosInvCant.IntCantidadFinal as Saldo" + Environment.NewLine;
                Strsql += ",TblLotes.DatProduccion as FechaProduccion" + Environment.NewLine;
                Strsql += ",TblLotes.DatVencimiento As FechaVence" + Environment.NewLine;
            }

            Strsql += "From QrySaldosInvCant" + Environment.NewLine;
            Strsql += "inner join TblLotes on QrySaldosInvCant.StrProducto = TblLotes.StrProducto and QrySaldosInvCant.StrLote = TblLotes.StrLote and QrySaldosInvCant.StrTalla = TblLotes.StrTalla AND QrySaldosInvCant.StrColor = TblLotes.StrColor" + Environment.NewLine;
            Strsql += "WHERE QrySaldosInvCant.intempresa = '" + EmpresaActual + "'" + Environment.NewLine;
            Strsql += "AND QrySaldosInvCant.IntAno = " + AgnoActual + Environment.NewLine;
            Strsql += "AND QrySaldosInvCant.Intperiodo = " + PeriodoActual + Environment.NewLine;
            Strsql += "AND QrySaldosInvCant.StrProducto = '" + Producto + "'" + Environment.NewLine;
            Strsql += "AND QrySaldosInvCant.intbodega = '" + Bodega + "'" + Environment.NewLine;
            Strsql += "AND QrySaldosInvCant.IntCantidadFinal > 0" + Environment.NewLine;
            Strsql += "order by TblLotes.DatVencimiento" + Environment.NewLine;

            if (TipoConsulta == 0)
                return Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true);
            else
                return Cmd.SelectSqlDataSet(Strsql, "TB1").Tables[0];
        }

        public bool ValidaRegistroTabla(string PTabla, string[] PNCampoClave, string[] PCampoClave)
        {
            int Registros;
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            int J;
            Strsql = "Select Count(*)" + Environment.NewLine;
            Strsql += "From " + PTabla + Environment.NewLine;
            // Strsql += " where StrIdProducto = '" & PProducto & "'"
            Strsql += "Where " + PNCampoClave[0] + "=" + PCampoClave[0] + Environment.NewLine;
            for (J = 1; J <= PNCampoClave.Length - 1; J++)
                Strsql += "And " + PNCampoClave[J] + "=" + PCampoClave[J] + Environment.NewLine;
            try
            {
                Registros = Convert.ToInt32(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql));

                if (Registros > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                //return false;
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }


        #endregion


        #region Get

        public string TipoDato(string PTabla, string pcampo)
        {
            try
            {
                Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL();
                string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
                return Cmd.SelectSqlTipoDato("Select TOP 1 " + pcampo + " FROM " + PTabla, conexion_sql);
            }
            catch (Exception ex)
            {
                return "String";
            }
        }

        public decimal BaseCuenta(string PCuenta, decimal PValor)
        {
            decimal Vbase = 0;
            decimal VPbase = 0;
            decimal IntBase = 0;

            int ModoActual = autenticacion.App_Parametros.UsuarioModoContable;

            if (ModoActual == 1)
            {
                IntBase = context.TblPlanContableNIIF.Where(x => x.StrIdCuenta == PCuenta && x.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).FirstOrDefault().IntBase;

                if (IntBase == 1)
                {
                    VPbase = context.TblPlanContableNIIF.Where(x => x.StrIdCuenta == PCuenta && x.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).FirstOrDefault().IntPorcentaje;
                }
            }
            else
            {
                IntBase = context.TblPlanContablePCGA.Where(x => x.StrIdCuenta == PCuenta && x.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).FirstOrDefault().IntBase;

                if (IntBase == 1)
                {
                    VPbase = context.TblPlanContablePCGA.Where(x => x.StrIdCuenta == PCuenta && x.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).FirstOrDefault().IntPorcentaje;
                }
            }

            if (VPbase > 0)
                Vbase = Math.Round(PValor / (VPbase), 0);

            return Vbase;
        }

        public bool GetEstadoAplicacion(bool PSoloPeriodo, int PIntAno, int PintPeriodo, int PbytApl, int PEmpresa = 0)
        {
            try
            {
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                short UsuarioAnyo = autenticacion.App_Parametros.UsuarioAnyo;
                short UsuarioPeriodo = autenticacion.App_Parametros.UsuarioPeriodo;
                int App_Codigo = autenticacion.App_Codigo;

                short Estado = 1;

                if (PEmpresa == 0)
                {
                    PEmpresa = EmpresaActual;
                }

                TblCalendarioEstado CalendarioEstado = context.TblCalendarioEstado.Where(t => t.IntEmpresa == EmpresaActual && t.IntAno == UsuarioAnyo && t.IntPeriodo == UsuarioPeriodo && t.IntAplicativo == App_Codigo).FirstOrDefault();

                if (CalendarioEstado != null)
                {
                    Estado = (CalendarioEstado.IntCerrado.HasValue) ? CalendarioEstado.IntCerrado.Value : (short)0;
                }
                else
                {
                    TblCalendarioEstado datos_estado = new TblCalendarioEstado();
                    datos_estado.IntEmpresa = EmpresaActual;
                    datos_estado.IntAno = UsuarioAnyo;
                    datos_estado.IntPeriodo = UsuarioPeriodo;
                    datos_estado.IntAplicativo = Convert.ToInt16(App_Codigo);
                    datos_estado.IntCerrado = 0;

                    Ctrl_CalendarioEstado _parametros = new Ctrl_CalendarioEstado(autenticacion);

                    _parametros.CerrarCalendario(datos_estado);

                    short aplicativo_local = 1;

                    switch (datos_estado.IntAplicativo)
                    {
                        case 23:
                        case 27:
                        case 28:
                            aplicativo_local = 1;
                            break;
                        case 24:
                            aplicativo_local = 2;
                            break;
                        case 25:
                            aplicativo_local = 3;
                            break;
                        case 26:
                            aplicativo_local = 4;
                            break;
                        default:
                            break;
                    }

                    TblCalendarioEstado datos_local = new TblCalendarioEstado();
                    datos_local.IntEmpresa = EmpresaActual;
                    datos_local.IntAno = UsuarioAnyo;
                    datos_local.IntPeriodo = UsuarioPeriodo;
                    datos_local.IntAplicativo = aplicativo_local;
                    datos_local.IntCerrado = 0;

                    _parametros.CerrarCalendario(datos_local);

                    return true;
                }

                return (Estado == 0) ? true : false;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public object GetSaldosLoteF5(string codigo_producto, string codigo_bodega)
        {
            string StrSql = "";
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

            StrSql = "Select TblLotes.StrLote as StrLote" + Environment.NewLine;
            StrSql += ",TblLotes.DatVencimiento as DatVencimiento" + Environment.NewLine;
            StrSql += ",TblLotes.DatProduccion as DatProduccion" + Environment.NewLine;
            StrSql += ",IntBodega as IntBodega" + Environment.NewLine;
            StrSql += ",IntCantidadFinal as IntCantidadFinal" + Environment.NewLine;
            StrSql += ",IdSeguridad as IdSeguridad" + Environment.NewLine;
            StrSql += "from TblLotes" + Environment.NewLine;
            StrSql += "Left JOIN QrySaldosInv as TblSaldosInv on (TblLotes.StrProducto = TblSaldosInv.StrProducto" + Environment.NewLine;
            StrSql += "And TblLotes.StrLote = TblSaldosInv.StrLote  And TblLotes.StrTalla = TblSaldosInv.StrTalla And TblLotes.StrColor = TblSaldosInv.StrColor)" + Environment.NewLine;
            StrSql += "Where IntEmpresa=" + EmpresaActual + Environment.NewLine;
            StrSql += "And IntAno=" + AgnoActual + Environment.NewLine;
            StrSql += "And IntPeriodo=" + PeriodoActual + Environment.NewLine;
            StrSql += "And TblLotes.StrProducto='" + codigo_producto + "'" + Environment.NewLine;
            StrSql += "And IntBodega='" + codigo_bodega + "'" + Environment.NewLine;
            StrSql += "And IntCantidadFinal <> 0" + Environment.NewLine;

            try
            {
                DataTable dt = new DataTable();
                var CMD = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
                dt = CMD.SelectSqlDataSet(StrSql, "TB1").Tables["TB1"];

                return dt;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public long GetDocumentoConsecutivo(string PTransaccion)
        {
            try
            {
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

                var documentoConsecutivo = (from doc in context.TblDocumentos
                                            where doc.IntEmpresa == EmpresaActual && doc.IntTransaccion == PTransaccion
                                            orderby doc.IntDocumento descending
                                            select doc.IntDocumento).FirstOrDefault();

                return documentoConsecutivo != 0 ? documentoConsecutivo : 0;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }

        }

        public int GetAnoPeriodosAno(int PintAno, byte PbytApl)
        {
            try
            {
                int Periodo = 0;
                switch (PbytApl)
                {
                    case 1:
                    case 4:
                    case 23:
                    case 26:
                    case 27:
                        {
                            TblAnos Anyo = context.TblAnos.Where(t => t.IntIdAno == PintAno).FirstOrDefault();
                            Periodo = Anyo.IntPeriodosAdm;
                            break;
                        }

                    case 2:
                    case 24:
                        {
                            TblAnos Anyo = context.TblAnos.Where(t => t.IntIdAno == PintAno).FirstOrDefault();
                            Periodo = Anyo.IntPeriodosCon;
                            break;
                        }

                    case 3:
                    case 25:
                        {
                            TblEmpresas Empresa = context.TblEmpresas.Where(t => t.IntIdEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).FirstOrDefault();
                            Periodo = Empresa.IntPeriodosNom;
                            break;
                        }
                }

                return Periodo;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public void GeneraSaldosPedido(string PstrTercero, int PintAno, int PintPeriodo, long PintDocumento, byte PbytSinSaldoIni, bool PBarra)
        {
            string Strsql;
            string StrCond1;
            string StrCond2;
            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;
            int IdAplicativo = autenticacion.App_Codigo;
            try
            {
                int PeriodosAno1 = GetAnoPeriodosAno(AgnoActual, Convert.ToByte(IdAplicativo));

                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                if (GetPeriodoAbierto(AgnoActual, PeriodoActual, false, true) == false)
                    return;

                Strsql = "DELETE FROM  TblSaldoPedidos " + Environment.NewLine;
                Strsql += "WHERE IntEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "AND IntAno = " + PintAno + Environment.NewLine;
                Strsql += "AND IntPeriodo = " + PintPeriodo + Environment.NewLine;

                if (PstrTercero != "0")
                    Strsql += "AND StrTercero = '" + PstrTercero + "'" + Environment.NewLine;

                if (PintDocumento != 0)
                    Strsql += "AND IntDocumento = " + PintDocumento + Environment.NewLine;

                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                TblEmpresas Empresa = context.TblEmpresas.Where(t => t.IntIdEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).FirstOrDefault();

                if (Empresa.IntPedidoIniciaEnPeriodo == 0 & PbytSinSaldoIni == 0)
                {
                    Strsql = " INSERT INTO TblSaldoPedidos( IntEmpresa, IntAno, IntPeriodo, IntTransaccion, IntDocumento,StrTercero,IntBodega,StrVinculado,StrProducto,IntId,StrLote,StrTalla,StrColor,StrSerie1, IntDocumentoRef, IntValor, IntPedidoInicial, IntSaldoAnterior,IntPorDescuento)" + Environment.NewLine;
                    Strsql += "SELECT TblSaldoPedidos.IntEmpresa" + Environment.NewLine;
                    Strsql += "," + PintAno + Environment.NewLine;
                    Strsql += "," + PintPeriodo + Environment.NewLine;
                    Strsql += ",TblSaldoPedidos.IntTransaccion" + Environment.NewLine;
                    Strsql += ",TblSaldoPedidos.IntDocumento" + Environment.NewLine;
                    Strsql += ",'" + PstrTercero + "'" + Environment.NewLine;
                    Strsql += ",TblSaldoPedidos.IntBodega" + Environment.NewLine;
                    Strsql += ",StrVinculado" + Environment.NewLine;
                    Strsql += ",StrProducto" + Environment.NewLine;
                    Strsql += ",IntId" + Environment.NewLine;
                    Strsql += ",StrLote" + Environment.NewLine;
                    Strsql += ",StrTalla" + Environment.NewLine;
                    Strsql += ",StrColor" + Environment.NewLine;
                    Strsql += ",StrSerie" + Environment.NewLine;
                    Strsql += ",IntDocumentoRef" + Environment.NewLine;
                    Strsql += ",TblSaldoPedidos.IntValor" + Environment.NewLine;
                    Strsql += ",TblSaldoPedidos.IntPedidoInicial" + Environment.NewLine;
                    Strsql += ",TblSaldoPedidos.IntSaldoFinal" + Environment.NewLine;
                    Strsql += ",TblSaldoPedidos.IntPorDescuento" + Environment.NewLine;
                    Strsql += "From QrySaldoPedidos as TblSaldoPedidos" + Environment.NewLine;
                    Strsql += "inner join TblDocumentos on TblSaldoPedidos.IntEmpresa = TblDocumentos.IntEmpresa And TblSaldoPedidos.IntTransaccion = TblDocumentos.IntTransaccion And TblSaldoPedidos.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
                    Strsql += "inner join TblTransacciones On TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa And TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
                    Strsql += "Where TblSaldoPedidos.IntEmpresa = " + EmpresaActual + Environment.NewLine;

                    if (PintPeriodo == 1)
                    {
                        Strsql += "And TblSaldoPedidos.IntAno = " + (PintAno - 1) + Environment.NewLine;
                        Strsql += "AND TblSaldoPedidos.IntPeriodo = " + PeriodosAno1 + Environment.NewLine;
                    }
                    else
                    {
                        Strsql += "AND TblSaldoPedidos.IntAno = " + PintAno + Environment.NewLine;
                        Strsql += "AND TblSaldoPedidos.IntPeriodo = " + (PintPeriodo - 1) + Environment.NewLine;
                    }

                    Strsql += "AND TblSaldoPedidos.IntSaldoFinal <>0" + Environment.NewLine;

                    if (Empresa.IntPedidoIgnoraNegativos == 1)
                        Strsql += "AND TblSaldoPedidos.IntSaldoFinal >0" + Environment.NewLine;

                    if (!PstrTercero.Equals("0"))
                        Strsql += "AND TblSaldoPedidos.StrTercero = '" + PstrTercero + "'" + Environment.NewLine;

                    if (PintDocumento != 0)
                        Strsql += "AND TblSaldoPedidos.IntDocumento = " + PintDocumento + Environment.NewLine;

                    StrCond1 = "AND TblTransacciones.IntGestionPedidos = 0" + Environment.NewLine;
                    StrCond2 = "AND TblTransacciones.IntGestionPedidos = 1" + Environment.NewLine;
                    StrCond2 += "AND TblDocumentos.IntGestion >= 1" + Environment.NewLine;

                    Cl_Funciones.EjecutaInstruccion(Strsql + StrCond1, 1, conexion_sql);
                    Cl_Funciones.EjecutaInstruccion(Strsql + StrCond2, 1, conexion_sql);
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetInventarioSaldo(string PProducto, string PLote, string PTalla, string PColor, string PBodega, string PUbicacion, short PXLote, short PXTalla, short PXColor, bool PXBodega)
        {
            try
            {
                PLote = (PLote != null) ? PLote : "0";
                PTalla = (PTalla != null) ? PTalla : "0";
                PColor = (PColor != null) ? PColor : "0";

                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
                int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

                TblEmpresas datos_empresa = context.TblEmpresas.Where(t => t.IntIdEmpresa == EmpresaActual).FirstOrDefault();

                short SaldoXLote = datos_empresa.IntInventarioLote;
                short SaldoXTalla = datos_empresa.IntInvTalla;
                short SaldoXColor = datos_empresa.IntInvColor;
                short SaldoXUbicacion = datos_empresa.IntInvUbicacion;

                string Strsql;
                Strsql = "SELECT COALESCE(Sum(IntCantidadFinal),0) AS SumaDeIntCantidadFinal" + Environment.NewLine;
                Strsql += "From QrySaldosInvCant as TblsaldosInv" + Environment.NewLine;
                Strsql += "Where intempresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "AND intano = " + AgnoActual + Environment.NewLine;
                Strsql += "And intperiodo = " + PeriodoActual + Environment.NewLine;
                Strsql += "And StrProducto = '" + PProducto + "'" + Environment.NewLine;

                if (PXBodega)
                    Strsql += "And intbodega = '" + PBodega + "'" + Environment.NewLine;

                if (PXLote == 1)
                {
                    if (SaldoXLote == 1)
                        Strsql += "And StrLote = '" + PLote + "'" + Environment.NewLine;
                }

                if (PXTalla == 1)
                {
                    if (SaldoXTalla == 1)
                        Strsql += "And StrTalla = '" + PTalla + "'" + Environment.NewLine;
                }

                if (PXColor == 1)
                {
                    if (SaldoXColor == 1)
                        Strsql += "And StrColor = '" + PColor + "'" + Environment.NewLine;
                }

                if (SaldoXUbicacion == 1)
                    Strsql += "And StrUbicacion = '" + PUbicacion + "'" + Environment.NewLine;

                string conexion_sql = HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                DataTable dt = new DataTable();
                var CMD = new HGICtrlUtilidades.ManejoDatos.Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
                dt = CMD.SelectSqlDataSet(Strsql, "TB1").Tables["TB1"];

                return Convert.ToDecimal(dt.Rows[0]["SumaDeIntCantidadFinal"]);
            }
            catch (Exception exception)
            {
                return 0;
            }
        }

        public decimal GetInventarioCosto(string PStrProducto, string PStrLote, string PStrBodega, string PTransaccion, bool BolSubEnsamble)
        {
            try
            {
                decimal Vcosto;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                byte EnsambleRecalculaCosto = Cl_FuncionesBD.GetEmpresaCampoByte("IntEnsambleRecalculaCosto", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);
                short IntManEnsamble = Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntEnsambleRecalculaCosto", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);

                if (IntManEnsamble == 1)
                {
                    if (TieneEnsambleProducto(PStrProducto) && EnsambleRecalculaCosto == 1 & BolSubEnsamble == false)
                        Vcosto = GetInventarioCostoEnsamble(PStrProducto, PStrLote, PStrBodega, PTransaccion);
                    else
                        Vcosto = GetInventarioCostoProducto(PStrProducto, PStrLote, PStrBodega);
                }
                else
                    Vcosto = GetInventarioCostoProducto(PStrProducto, PStrLote, PStrBodega);

                return Vcosto;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetInventarioCostoEnsamble(string PstrProducto, string PstrLote, string PstrBodega, string PTransaccion)
        {
            string Strsql;
            string StrProducto;
            string StrBodega;
            decimal IntCostoTotal;
            decimal IntCantidad;
            decimal IntCosto;
            short IntEnsambleXBodega;
            decimal IntPorcentajeProduccion;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

            IntPorcentajeProduccion = 1 + GetProductoCampoDecimal(PstrProducto, "IntPorcentajeProduccion");

            IntEnsambleXBodega = Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntEnsamblexBodega", EmpresaActual, conexion_sql);
            Strsql = "SELECT StrProductoSecundario as Producto" + Environment.NewLine;
            Strsql += ",IntCantidad as Cantidad" + Environment.NewLine;
            Strsql += ",StrBodega as Bodega" + Environment.NewLine;
            Strsql += "FROM TblEnsamble " + Environment.NewLine;
            Strsql += "WHERE IntEmpresa=" + EmpresaActual + Environment.NewLine;
            Strsql += "And StrProductoPPal='" + PstrProducto + "'" + Environment.NewLine;
            Strsql += "Order by StrProductoSecundario" + Environment.NewLine;

            IntCostoTotal = 0;

            DataTable Lector = new DataTable();
            Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables["TB1"];

            int J;
            J = 0;

            for (J = 0; J <= Lector.Rows.Count - 1; J++)
            {
                try
                {
                    StrProducto = Lector.Rows[J]["Producto"].ToString();
                    StrBodega = Lector.Rows[J]["Bodega"].ToString();
                    IntCantidad = Convert.ToDecimal(Lector.Rows[J]["Cantidad"]);

                    if (IntEnsambleXBodega == 1)
                        PstrBodega = StrBodega;

                    if (StrProducto != PstrProducto)
                        // IntCosto = GetInventarioCosto(StrProducto, "", "")
                        IntCosto = GetInventarioCosto(StrProducto, PstrLote, PstrBodega, PTransaccion, true);
                    else
                        IntCosto = 0;

                    IntCosto = IntCosto * IntPorcentajeProduccion;

                    IntCostoTotal = IntCostoTotal + (IntCantidad * IntCosto);
                }
                catch (Exception ex)
                {
                }
            }
            return IntCostoTotal;
        }

        public decimal GetInventarioCostoProducto(string PStrProducto, string PStrLote, string PStrBodega)
        {
            try
            {
                string Strsql;
                short IntCostoxLote = 0;
                short IntCostoxBodega = 0;
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                string usuario_vista = autenticacion.App_Usuario;
                int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
                int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                ObjAutenticacion auth = new ObjAutenticacion();
                auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
                auth.bd_servidor = autenticacion.BD_Servidor;
                auth.bd_nombre = autenticacion.BD_Nombre;
                auth.bd_usuario = autenticacion.BD_Usuario;
                auth.bd_clave = autenticacion.BD_Clave;
                auth.app_codigo = autenticacion.App_Codigo;
                auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
                auth.app_usuario = autenticacion.App_Usuario;
                auth.modo_control_serial = 0;


                GestionVistas.QrySaldosInvP(auth);

                DataTable datos_empresa = new DataTable();
                datos_empresa = GetTabla("TblEmpresas", autenticacion.App_Parametros.UsuarioCodigoEmpresa.ToString());

                if (datos_empresa.Rows.Count > 0)
                {
                    IntCostoxLote = Convert.ToInt16(datos_empresa.Rows[0]["IntCostoLote"]);
                    IntCostoxBodega = Convert.ToInt16(datos_empresa.Rows[0]["IntCostoBodega"]);
                }

                try
                {
                    usuario_vista = usuario_vista.Replace(".", "");
                    usuario_vista = usuario_vista.Split('@').FirstOrDefault();
                }
                catch (Exception ex)
                {
                }

                Strsql = " SELECT IntValorFinal" + Environment.NewLine;
                Strsql += "From QrySaldosInvP" + usuario_vista + " as TblSaldosInv" + Environment.NewLine;
                Strsql += "Where intempresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "AND intano = " + AgnoActual + Environment.NewLine;
                Strsql += "And intperiodo = " + PeriodoActual + Environment.NewLine;
                Strsql += "And StrProducto = '" + PStrProducto + "'" + Environment.NewLine;

                if (PStrBodega != "" & IntCostoxBodega == 1)
                    Strsql += "And intbodega = '" + PStrBodega + "'" + Environment.NewLine;

                if (IntCostoxLote == 1)
                    Strsql += "And StrLote = '" + PStrLote + "'" + Environment.NewLine;


                try
                {
                    ///Se agrega manejo de error para cuando el costo es null
                    return Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));
                }
                catch (Exception ex)
                {
                    ///Si el error es por null retorna 0, de lo contrario lanza la excepcion
                    if (ex.Message.Contains("No se puede convertir un objeto DBNull en otros tipos"))
                    {
                        return 0;
                    }
                    else
                    {
                        ///Si es otro tipo de error lo lanza
                        throw ex;
                    }
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public bool GetPeriodoAbierto(int Pano, int Pperiodo, bool PSoloPeriodo, bool Pmensaje)
        {
            try
            {
                bool Estado;
                int IdAplicativo = autenticacion.App_Codigo;

                Estado = GetEstadoAplicacion(PSoloPeriodo, Pano, Pperiodo, IdAplicativo, 0);

                if (!Estado)
                {
                    if (Pmensaje)
                    {
                        Cl_FuncionesErp funciones_erp = new Cl_FuncionesErp(autenticacion);
                        funciones_erp.MensajePeriodoGuardado(Pano, Pperiodo, autenticacion.App_Codigo);
                    }
                    return false;
                }

                return true;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetProductoPrecio(string PStrBodega, string PstrTercero, string PstrProducto, int Lista, DateTime PdatFecha, string PVinculado)
        {
            try
            {
                decimal VPrecio, PListaPrecio;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                byte EnsambleRecalculaPrecio = Cl_FuncionesBD.GetEmpresaCampoByte("IntCapturaTotal", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);

                if (Lista == 0)
                    Lista = Convert.ToInt32(GetListaPrecioProducto(PStrBodega, PstrTercero, PstrProducto, PVinculado));

                PListaPrecio = Lista;

                // se valida si el producto tiene ensamble y recalcula el precio de venta
                if (TieneEnsambleProducto(PstrProducto) & EnsambleRecalculaPrecio == 1)
                    VPrecio = GetProductoEnsamblePrecio(PstrProducto, Lista);
                else
                {
                    VPrecio = GetTerceroProductoCampo(1, PstrTercero, PstrProducto, PVinculado);
                    // valida si el precio es cero para consukltar el precio por bodega
                    if (VPrecio == 0)
                        VPrecio = GetPrecioXBodega(1, PstrTercero, PstrProducto, PStrBodega, Lista);

                    // si el precio es cero trae la lista de precio del producto
                    if (VPrecio == 0)
                        VPrecio = GetProductoPrecioProducto(PstrProducto, (short)Lista);
                }
                return VPrecio;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetListaPrecioProducto(string PStrBodega, string PstrTercero, string PstrProducto, string PVinculado)
        {
            decimal Lista = 0;

            // consulta la lista de precios del tercero
            if (Lista == 0)
                Lista = GetTerceroProductoCampo(2, PstrTercero, PstrProducto, PVinculado);

            // consulta la lista de precios por bodega segun el tipo de tercero
            if (Lista == 0)
                Lista = GetPrecioXBodega(2, PstrTercero, PstrProducto, PStrBodega, 0);

            // consulta la lista de precios asociada a la bodega
            if (Lista == 0)
                Lista = GetBodegaListaPrecio(PStrBodega);

            // consulta la lista de precios asociada el tipo de tercero
            if (Lista == 0)
                Lista = GetTerceroListaPrecio(PstrTercero);

            // si no encuentra ninguna lista toma la lista de precios 1
            if (Lista == 0)
                Lista = 1;

            return Lista;
        }

        public decimal GetTerceroProductoCampo(byte PTipo, string PTercero, string PProducto, string PVinculado)
        {
            try
            {
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
                decimal ValorCampo = 0;
                string Linea = "";
                string Grupo = "";

                DataTable datos_producto = new DataTable();
                datos_producto = GetTabla("TblProductos", PProducto);

                if (datos_producto.Rows.Count > 0)
                {
                    Linea = datos_producto.Rows[0]["StrLinea"].ToString();
                    Grupo = datos_producto.Rows[0]["StrGrupo"].ToString();
                }

                string strsql = string.Empty;

                // Usando Environment.NewLine para saltos de línea
                switch (PTipo)
                {
                    case 1:
                        strsql += "select intprecio" + Environment.NewLine;
                        break;
                    case 2:
                        strsql += "select intLista" + Environment.NewLine;
                        break;
                    case 3:
                        strsql += "select intDescuento" + Environment.NewLine;
                        break;
                }

                strsql += "from TblProductosTercero" + Environment.NewLine;
                strsql += "where StrTercero = '" + PTercero + "'" + Environment.NewLine;
                strsql += "And (StrVinculado = '" + PVinculado + "'" + Environment.NewLine;
                strsql += "Or StrVinculado = '*')" + Environment.NewLine;
                strsql += "And (StrProducto = '" + PProducto + "'" + Environment.NewLine;
                strsql += "Or StrProducto = '*')" + Environment.NewLine;
                strsql += "And (StrGrupo = '" + Grupo + "'" + Environment.NewLine;
                strsql += "Or StrGrupo = '*')" + Environment.NewLine;
                strsql += "And (StrLinea = '" + Linea + "'" + Environment.NewLine;
                strsql += "Or StrLinea = '*')" + Environment.NewLine;
                strsql += "Order By StrProducto Desc" + Environment.NewLine;
                strsql += ",StrGrupo Desc" + Environment.NewLine;
                strsql += ",StrLinea Desc" + Environment.NewLine;

                try
                {
                    ValorCampo = Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(strsql, conexion_sql, true));
                }
                catch (Exception exception)
                {
                    ValorCampo = 0;
                }

                return ValorCampo;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetPrecioXBodega(byte PTipo, string PStrTercero, string PStrProducto, string PstrBodega, int Lista = 0)
        {
            string Strsql = "";
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            switch (PTipo)
            {
                case 1:
                    {
                        Strsql = "select IntValorUnitario" + Environment.NewLine;
                        break;
                    }
                case 2:
                    {
                        Strsql = "select IntListaPrecios " + Environment.NewLine;
                        break;
                    }
            }

            Strsql += "from TblPreciosXBodegas" + Environment.NewLine;
            Strsql += "INNER JOIN TblTiposTercero ON  TblPreciosXBodegas.IntTipoTercero = TblTiposTercero.IntIdTipoTercero  " + Environment.NewLine;
            Strsql += "INNER JOIN TblTerceros ON TblTiposTercero.IntIdTipoTercero = TblTerceros.IntTipoTercero  " + Environment.NewLine;
            Strsql += "where IntBodega = '" + PstrBodega + "'" + Environment.NewLine;
            Strsql += "And StrIdTercero = '" + PStrTercero + "'" + Environment.NewLine;

            if (Lista != 0)
                Strsql += "And IntListaPrecios = " + Lista + Environment.NewLine;

            Strsql += "And (StrProducto = '" + PStrProducto + "'" + Environment.NewLine;
            Strsql += "Or StrProducto = '*')" + Environment.NewLine;

            try
            {
                return Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetProductoEnsamblePrecio(string PstrProducto, int PbytListaPrecio)
        {
            try
            {
                string Strsql;
                DataTable Lector;
                decimal PrTotal = 0;
                decimal Cantidad = 0;
                decimal Precio = 0;

                Strsql = "SELECT TblProductos.StrIdProducto as Producto" + Environment.NewLine;
                Strsql += ",TblEnsamble.IntCantidad as Cantidad" + Environment.NewLine;
                Strsql += ",TblProductos.IntPrecio" + PbytListaPrecio + " as Precio " + Environment.NewLine;
                Strsql += "FROM TblProductos INNER JOIN TblEnsamble ON TblProductos.StrIdProducto = TblEnsamble.StrProductoSecundario" + Environment.NewLine;
                Strsql += "WHERE TblEnsamble.StrProductoPPal='" + PstrProducto + "'" + Environment.NewLine;

                DataTable dt = new DataTable();
                var Cmd = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
                dt = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables["TB1"];

                Lector = new DataTable();
                Lector = Cmd.SelectSql(Strsql);

                int J;
                J = 0;

                for (J = 0; J <= Lector.Rows.Count - 1; J++)
                {
                    Cantidad = Convert.ToDecimal(Lector.Rows[J]["Cantidad"]);
                    Precio = Convert.ToDecimal(Lector.Rows[J]["Precio"]);
                    PrTotal = PrTotal + (Cantidad * Precio);
                }
                return PrTotal;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetProductoPrecioXCantidad(string PProducto, decimal PintCantidad)
        {
            decimal Precio = 0;
            string Strsql;

            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

            try
            {
                Strsql = "Select IntCantidad As CantidadRango" + Environment.NewLine;
                Strsql += ",IntValorUnitario As ValorUnitario" + Environment.NewLine;
                Strsql += ",IntListaPrecios As Lista" + Environment.NewLine;
                Strsql += "From TblRangosPrecio" + Environment.NewLine;
                Strsql += "Where StrProducto = '" + PProducto + "'" + Environment.NewLine;
                Strsql += "ORDER BY IntCantidad" + Environment.NewLine;

                DataTable dt = new DataTable();
                var CMD = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
                dt = CMD.SelectSqlDataSet(Strsql, "TB1").Tables["TB1"];

                for (int i = 0; i <= dt.Rows.Count - 1; i++)
                {
                    // Se valida si la cantidad  es menor a la del rango , si es asi se busca el precio
                    if (PintCantidad <= Convert.ToDecimal(dt.Rows[i]["CantidadRango"]))
                    {
                        Precio = Convert.ToDecimal(dt.Rows[i]["ValorUnitario"]);

                        // si  no hay precio busca el precio segun la lista de precio
                        if (Precio == 0)
                        {
                            Precio = GetProductoPrecioProducto(PProducto, Convert.ToInt16(dt.Rows[i]["Lista"]));
                            if (Precio == 0)
                                Precio = GetProductoPrecioProducto(PProducto, 1);
                        }
                        break;
                    }
                }

                if (Precio == 0)
                    Precio = GetProductoPrecioProducto(PProducto, 1);

                return Precio;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public decimal GetProductoPrecioXLote(string PProducto, string PstrLote, string PstrTalla, string PstrColor)
        {
            decimal Precio;
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            try
            {
                Strsql = "Select IntPrecio" + Environment.NewLine;
                Strsql += "FROM TblLotes" + Environment.NewLine;
                Strsql += "Where StrProducto = '" + PProducto + "'" + Environment.NewLine;
                Strsql += "And StrLote = '" + PstrLote + "'" + Environment.NewLine;
                Strsql += "And StrTalla = '" + PstrTalla + "'" + Environment.NewLine;
                Strsql += "And StrColor = '" + PstrColor + "'" + Environment.NewLine;

                Precio = Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));

                if (Precio == 0)
                {
                    Precio = GetProductoPrecioProducto(PProducto, 1);
                }

                return Precio;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public decimal GetProductoPrecioProducto(string productoId, short listaPrecio)
        {
            decimal Precio;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            try
            {
                if (listaPrecio == 0)
                    listaPrecio = 1;

                string Strsql = $"SELECT intprecio{listaPrecio} FROM tblProductos WHERE StrIdProducto = '{productoId}'";

                Precio = Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));

                return Precio;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }


        public decimal GetProductoCostoDocumento(string PTransaccion, long PDocumento, string PProducto)
        {
            try
            {
                var resultado = context.TblDetalleDocumentos
                    .Join(context.TblDocumentos, detalle => new { detalle.IntEmpresa, detalle.IntTransaccion, detalle.IntDocumento },
                    documento => new { documento.IntEmpresa, documento.IntTransaccion, documento.IntDocumento }, (detalle, documento) =>
                    new { detalle, documento })
                    .Where(x => x.documento.IntEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa
                      && x.documento.IntTransaccion == PTransaccion
                      && x.documento.IntDocumento == PDocumento
                      && x.detalle.StrProducto == PProducto)
                      .Select(x => x.detalle.IntValorCosto / (decimal?)x.detalle.IntCantidadDoc).FirstOrDefault();

                return (resultado.HasValue) ? resultado.Value : 0;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal ProductoIva(string StrCodProducto, string StrTercero)
        {
            try
            {
                var query = from iva in context.TblIvas
                            join producto in context.TblProductos on iva.IntIdIva equals producto.IntIva
                            join tercero in context.TblTerceros on StrTercero equals tercero.StrIdTercero
                            where producto.StrIdProducto == StrCodProducto
                            select tercero.IntContratoEstabilidad == 0 ? (iva.intValor.HasValue ? iva.intValor.Value : 0) : (iva.intValor2.HasValue ? iva.intValor2.Value : 0);

                return query.FirstOrDefault();
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal ProductoImpuesto1(string StrCodProducto)
        {
            try
            {
                var query = from item in context.TblImpuesto1
                            join producto in context.TblProductos on item.IntIdCodigo equals producto.IntImpuesto1
                            where producto.StrIdProducto == StrCodProducto
                            select item.intValor;

                return query.FirstOrDefault();
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public List<ResumenCartera> GetCartera(string PTercero, string PDependencia, string PTransaccion, byte PAplicaA, byte Porigen)
        {
            try
            {
                string Strsql = string.Empty;
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
                int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

                Strsql = "Select TblCartera.IntEmpresa as Empresa" + Environment.NewLine;
                Strsql += ",TblCartera.IntTransaccion as Tr" + Environment.NewLine;
                Strsql += ",TblTransacciones.StrDescripcion as Des" + Environment.NewLine;
                Strsql += ",TblCartera.IntDocumento as Doc" + Environment.NewLine;
                Strsql += ",TblCartera.IntCuota as Cuota" + Environment.NewLine;
                Strsql += ",TblCartera.StrGrupo as Grupo" + Environment.NewLine;
                Strsql += ",TblCartera.StrTipoCartera as Tc" + Environment.NewLine;
                Strsql += ",TblDocumentos.StrLocal as Inmueble" + Environment.NewLine;
                Strsql += ",TblDocumentos.IntDocRef as DocRef" + Environment.NewLine;
                Strsql += ",TblDocumentos.StrReferencia as Referencia" + Environment.NewLine;
                Strsql += ",TblDocumentos.DatFecha as Fecha" + Environment.NewLine;
                Strsql += ",IntEdadDoc as Edad" + Environment.NewLine;
                Strsql += ",TblCartera.IntSaldoF as Valor" + Environment.NewLine;
                Strsql += ",NEWID() as Guid" + Environment.NewLine;

                if (Porigen == 2)
                    Strsql += ", CAST(0  AS decimal(6,2))  as Aplicar" + Environment.NewLine;

                Strsql += "From QryCartera as TblCartera" + Environment.NewLine;
                Strsql += "inner join TblTransacciones on TblCartera.IntEmpresa = TblTransacciones.IntEmpresa and TblCartera.IntTransaccion = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
                Strsql += "inner join TblDocumentos on TblCartera.IntEmpresa = TblDocumentos.IntEmpresa and TblCartera.IntTransaccion = TblDocumentos.IntTransaccion and TblCartera.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
                Strsql += "Where TblCartera.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "And TblCartera.IntAno =" + AgnoActual + Environment.NewLine;
                Strsql += "And TblCartera.IntPeriodo =" + PeriodoActual + Environment.NewLine;
                Strsql += "And TblDocumentos.StrTercero = '" + PTercero + "'" + Environment.NewLine;

                if (PDependencia != "0")
                    Strsql += "And TblDocumentos.IntVinculado = '" + PDependencia + "'" + Environment.NewLine;

                switch (Porigen)
                {
                    case 1:
                        {
                            Strsql += "And TblCartera.IntSaldoF <> 0" + Environment.NewLine;
                            break;
                        }

                    case 2:
                        {
                            Strsql += "And TblCartera.IntSaldoF < 0" + Environment.NewLine;
                            break;
                        }
                }

                TblTransacciones Transaccion = context.TblTransacciones.Where(x => x.IntEmpresa == EmpresaActual && x.IntIdTransaccion.Equals(PTransaccion)).FirstOrDefault();

                // ojo muestra cxc y cxp
                if (Transaccion.IntMuestraCxcYCxp == 0)
                {
                    // If 1 = 2 Then
                    switch (PAplicaA)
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
                    }
                }

                Strsql += "order by IntEdadDoc Desc" + Environment.NewLine;
                Strsql += ",TblCartera.IntTransaccion" + Environment.NewLine;
                Strsql += ",TblCartera.IntDocumento" + Environment.NewLine;

                DataTable dt = new DataTable();
                var CMD = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
                dt = CMD.SelectSqlDataSet(Strsql, "TB1").Tables["TB1"];

                Converter converter = new Converter();
                List<ResumenCartera> retorno = converter.ConvertDataTableToList<ResumenCartera>(dt);

                return retorno;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetCarteraSaldo(string PStrTransaccion, long PDocumento, string PCuota, string PTercero, string PLocal, byte PTipoCartera, byte PTipoValor)
        {
            string StrSql = "";
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

            switch (PTipoValor)
            {
                case 1:
                    {
                        StrSql = "SELECT  Sum(COALESCE(IntSaldoF, 0)) as Saldo" + Environment.NewLine;
                        break;
                    }

                case 2:
                    {
                        StrSql = "SELECT  Sum(COALESCE(IntSaldoI, 0)) as Saldo" + Environment.NewLine;
                        break;
                    }
            }

            StrSql += "FROM QryCartera as TblCartera" + Environment.NewLine;
            StrSql += "Inner Join TblDocumentos On TblCartera.intEmpresa = TblDocumentos.intEmpresa And TblCartera.IntTransaccion = TblDocumentos.IntTransaccion and TblCartera.intDocumento = TblDocumentos.intDocumento" + Environment.NewLine;
            StrSql += "Inner Join TblTransacciones On TblDocumentos.intEmpresa = TblTransacciones.intEmpresa And TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion " + Environment.NewLine;
            StrSql += "WHERE TblCartera.IntEmpresa = " + EmpresaActual + Environment.NewLine;
            StrSql += "AND TblCartera.IntAno = " + AgnoActual + Environment.NewLine;
            StrSql += "AND TblCartera.IntPeriodo = " + PeriodoActual + Environment.NewLine;

            if (PStrTransaccion != "*")
                StrSql += "AND TblCartera.IntTransaccion = '" + PStrTransaccion + "'" + Environment.NewLine;

            if (PDocumento > 0)
                StrSql += "AND TblCartera.IntDocumento = " + PDocumento + Environment.NewLine;

            if (PCuota != "0")
                StrSql += "AND TblCartera.IntCuota = '" + PCuota + "'" + Environment.NewLine;

            if (PTercero != "*" && PTercero != "0")
                StrSql += "AND StrTercero = '" + PTercero + "'" + Environment.NewLine;

            if (PLocal != "*" && PLocal != "0")
                StrSql += "AND StrLocal = '" + PLocal + "'" + Environment.NewLine;

            switch (PTipoCartera)
            {
                case 1:
                    {
                        StrSql += "And TblTransacciones.IntCxC = 1" + Environment.NewLine;
                        break;
                    }
                case 2:
                    {
                        StrSql += "And TblTransacciones.IntCxP = 1" + Environment.NewLine;
                        break;
                    }
            }

            try
            {
                return Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(StrSql, conexion_sql, true));
            }
            catch (Exception exception)
            {
                return 0;
            }
        }

        public decimal GetVentas(string PTransaccion, long PDocumento, string PTercero)
        {
            string StrSql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

            StrSql = "SELECT COALESCE(Sum(IntSubTotal *  TblTransacciones.IntOperacionDoc),0) as IntValor" + Environment.NewLine;
            StrSql += "FROM TblDocumentos" + Environment.NewLine;
            StrSql += "Inner Join TblTransacciones  On TblDocumentos.intEmpresa = TblTransacciones.intEmpresa And TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
            StrSql += "WHERE TblDocumentos.IntEmpresa = " + EmpresaActual + Environment.NewLine;
            StrSql += "AND TblDocumentos.IntAno = " + AgnoActual + Environment.NewLine;
            StrSql += "AND TblDocumentos.IntPeriodo = " + PeriodoActual + Environment.NewLine;
            StrSql += "AND TblTransacciones.IntFactura = 1" + Environment.NewLine;

            if (PTransaccion != "*")
                StrSql += "aND TblDocumentos.IntTransaccion = '" + PTransaccion + "'" + Environment.NewLine;

            if (PDocumento > 0)
                StrSql += "AND TblDocumentos.IntDocumento = " + PDocumento + Environment.NewLine;

            if (PTercero != "*")
                StrSql += "AND TblDocumentos.StrTercero = '" + PTercero + "'" + Environment.NewLine;

            try
            {
                return Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(StrSql, conexion_sql, true));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetPagos(string PTransaccion, long PDocumento, string PTercero)
        {
            string StrSql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;


            StrSql = "SELECT  COALESCE(Sum(IntValor),0)" + Environment.NewLine;
            StrSql += "FROM TblForPagos" + Environment.NewLine;
            StrSql += "Inner Join TblDocPagos On TblForPagos.intEmpresa = TblDocPagos.intEmpresa And TblForPagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo and TblForPagos.IntRecibo = TblDocPagos.IntRecibo" + Environment.NewLine;
            StrSql += "WHERE TblDocPagos.IntEmpresa = " + EmpresaActual + Environment.NewLine;
            StrSql += "AND TblDocPagos.IntAno = " + AgnoActual + Environment.NewLine;
            StrSql += "AND TblDocPagos.IntPeriodo = " + PeriodoActual + Environment.NewLine;
            if (PTransaccion != "*")
                StrSql += "aND TblDocPagos.IntTipoRecibo = '" + PTransaccion + "'" + Environment.NewLine;
            if (PDocumento > 0)
                StrSql += "AND TblDocPagos.IntRecibo = " + PDocumento + Environment.NewLine;

            if (PTercero != "*")
                StrSql += "AND TblDocPagos.StrTercero = '" + PTercero + "'" + Environment.NewLine;

            try
            {
                return Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(StrSql, conexion_sql, true));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public double GetPagosDias(byte PTipo, string PstrTercero, int PintAno, int PintPeriodo)
        {
            string StrSql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            switch (PTipo)
            {
                case 0:
                    {
                        StrSql = "Select COALESCE(Avg(valor), 0) " + Environment.NewLine;
                        break;
                    }

                case 1:
                    {
                        StrSql = "Select COALESCE(Max(valor), 0) " + Environment.NewLine;
                        break;
                    }

                default:
                    {
                        StrSql = "Select COALESCE(Avg(valor), 0) " + Environment.NewLine;
                        break;
                    }
            }

            StrSql += "FROM (" + Environment.NewLine;
            StrSql += "    SELECT MAX(DATEDIFF(day, TblDocumentosCuotas.DatVencimiento, TblDocPagos.datFecha)) AS Valor" + Environment.NewLine;
            StrSql += "    FROM TblDetallePagos " + Environment.NewLine;
            StrSql += "    INNER JOIN TblDocPagos ON TblDetallePagos.IntEmpresa = TblDocPagos.IntEmpresa AND TblDetallePagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo AND TblDetallePagos.IntRecibo = TblDocPagos.IntRecibo" + Environment.NewLine;
            StrSql += "    INNER JOIN TblDocumentosCuotas AS TblDocumentosCuotas ON TblDetallePagos.IntEmpresa = TblDocumentosCuotas.IntEmpresa AND TblDetallePagos.IntTransaccion = TblDocumentosCuotas.IntTransaccion AND TblDetallePagos.IntDocumento = TblDocumentosCuotas.IntDocumento" + Environment.NewLine;
            StrSql += "    AND TblDetallePagos.IntCuota = TblDocumentosCuotas.IntCuota" + Environment.NewLine;
            StrSql += "    WHERE TblDetallePagos.StrTercero = '" + PstrTercero + "'" + Environment.NewLine;
            StrSql += "    AND TblDocumentosCuotas.IntTransaccion <> '0'" + Environment.NewLine;

            if (PintAno > 0)
                StrSql = StrSql + " AND TblDocPagos.IntAno = " + PintAno + Environment.NewLine;
            if (PintPeriodo > 0)
                StrSql = StrSql + " AND TblDocPagos.IntPeriodo = " + PintPeriodo + Environment.NewLine;

            StrSql += "GROUP BY TblDetallePagos.IntTipoRecibo, TblDetallePagos.IntRecibo, TblDetallePagos.IntCuota" + Environment.NewLine;
            StrSql += ") AS T";


            try
            {
                return Convert.ToDouble(Cl_FuncionesBD.RetornaSql(StrSql, conexion_sql, true));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public double GetCarteraEdad(byte Ptipo, string PTercero)
        {
            string StrSql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            StrSql = "SELECT ";
            switch (Ptipo)
            {
                case 1:
                    {
                        StrSql += "Max";
                        break;
                    }
                case 2:
                    {
                        StrSql += "Avg";
                        break;
                    }
            }

            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

            StrSql += "(COALESCE((TblCartera.IntEdadDoc), 0)) AS Dias" + Environment.NewLine;
            StrSql += "From QryCartera as TblCartera" + Environment.NewLine;
            StrSql += "Inner Join TblDocumentos On TblCartera.intEmpresa = TblDocumentos.intEmpresa And TblCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblCartera.intDocumento = TblDocumentos.intDocumento" + Environment.NewLine;
            StrSql += "Where TblCartera.IntAno = " + AgnoActual + Environment.NewLine;
            StrSql += "and TblCartera.IntPeriodo = " + PeriodoActual + Environment.NewLine;
            StrSql += "and TblCartera.IntSaldoF > 0 " + Environment.NewLine;
            StrSql += "And TblDocumentos.StrTercero = '" + PTercero + "'" + Environment.NewLine;

            try
            {
                return Convert.ToDouble(Cl_FuncionesBD.RetornaSql(StrSql, conexion_sql, true));
            }
            catch (Exception exception)
            {
                return 0;
            }
        }

        public decimal GetCarteraDocumento(string PTransaccion, long PintDocumento)
        {
            string Strsql;
            decimal Saldo = 0;
            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            try
            {
                Strsql = "select Sum(IntSaldoF) as Saldo" + Environment.NewLine;
                Strsql += "from QryCartera as Tblcartera" + Environment.NewLine;
                Strsql += "where TblCartera.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "And IntAno = " + AgnoActual + Environment.NewLine;
                Strsql += "And IntPeriodo = " + PeriodoActual + Environment.NewLine;
                Strsql += "And inttransaccion = '" + PTransaccion + "'" + Environment.NewLine;
                Strsql += "And intdocumento = '" + PintDocumento + "'" + Environment.NewLine;

                try
                {
                    Saldo = Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));
                }
                catch (Exception ex)
                {
                    Saldo = 0;
                }
                return Saldo;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetRetencionCree(string PTransaccion, long PDocumento, byte PCausacion, string PCodigoRet, decimal PintSubtotal, byte PTotalesManual, string PStrTercero)
        {
            try
            {
                string Actividad1 = "";
                decimal CuantiaMin;
                decimal BaseRet;
                short HaceCree;
                int BasexTercero;
                int BasesRFte;

                short EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                TblEmpresas empresa_info = context.TblEmpresas.Where(x => x.IntIdEmpresa == EmpresaActual).FirstOrDefault();
                TblTransacciones transaccion_info = context.TblTransacciones.Where(x => x.IntEmpresa == EmpresaActual && x.IntIdTransaccion == PTransaccion).FirstOrDefault();
                short NoManejaBasesReteivaTercero = context.TblTerceros.Where(x => x.StrIdTercero == PStrTercero).Select(x => x.IntNoManejaBasesReteIva.Value).FirstOrDefault();

                int NoManejaBasesReteIvaEmp = empresa_info.IntNoManejaBasesReteIva;
                Actividad1 = empresa_info.StrActividad;
                HaceCree = empresa_info.IntResp35;
                decimal GetRetencionCree = 0;

                if (PCausacion == 0)
                    PCodigoRet = CodigoRetencionDocumento(PTransaccion, PDocumento, false);

                CuantiaMin = 0; // No aplica bases para ReteCree

                // Determina si usa el subtotal para el cálculo de la base
                if (transaccion_info.IntBaseReteCreeAIU == 1)
                    BaseRet = GetDocumentoSubTotalCalc(PTransaccion, PDocumento, 0, 0, 0, 1, 1, 0);
                else
                    BaseRet = PintSubtotal;

                // BasexTercero y BasesRFte
                BasexTercero = transaccion_info.IntBaseReteIvaXTercero;
                BasesRFte = (BasexTercero == 1)
                            ? NoManejaBasesReteivaTercero
                            : NoManejaBasesReteIvaEmp;

                // Condicional para el cálculo de ReteCree
                if ((BaseRet >= CuantiaMin) || PTotalesManual == 2 || BasesRFte == 1 || PCausacion == 1)
                {
                    // Si la transacción es de tipo factura y está habilitado el cálculo de ReteCree
                    if ((transaccion_info.IntFactura == 1 || transaccion_info.IntFactura == 2) && HaceCree == 1)
                    {
                        int IntTarifaCree = context.TblActividadEco.Where(x => x.StrIdActividadEco == Actividad1).FirstOrDefault().IntTarifaCree ?? 0;
                        decimal PorTar = context.TblTarifasCree.Where(x => x.IntIdTarifaCree == IntTarifaCree).FirstOrDefault().IntPorTar ?? 0;
                        GetRetencionCree = BaseRet * PorTar;
                    }
                }

                return GetRetencionCree;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetDocumentoSubTotalCalc(string PTransaccion, long PDocumento, byte PBytKardex, byte PInteresTotales, byte PMarcado, byte PAIU, byte PDescuento, int PIntIntKardex)
        {
            try
            {
                short EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

                var query = from detalle in context.TblDetalleDocumentos
                            join producto in context.TblProductos on detalle.StrProducto equals producto.StrIdProducto
                            where detalle.IntEmpresa == EmpresaActual
                                && detalle.IntTransaccion == PTransaccion
                                && detalle.IntDocumento == PDocumento
                            select new
                            {
                                detalle.IntValorTotal,
                                detalle.IntValorDescuento,
                                producto.IntKardex,
                                producto.StrTipo,
                                producto.IntMarcado,
                                producto.IntAIU,
                                producto.IntIncentivo
                            };

                // Filtrar según los parámetros proporcionados
                if (PIntIntKardex == 1)
                    query = query.Where(q => q.IntKardex == 1);

                if (PInteresTotales == 1)
                    query = query.Where(q => q.StrTipo != "2");

                if (PBytKardex == 1)
                    query = query.Where(q => q.IntKardex == 1);

                if (PMarcado == 1)
                    query = query.Where(q => q.IntMarcado == 1);

                if (PAIU == 1)
                    query = query.Where(q => q.IntAIU == 1);

                int IntPersonalizacion = context.TblEmpresas.Where(x => x.IntIdEmpresa == EmpresaActual).FirstOrDefault().IntPh;
                if (IntPersonalizacion == 1) //Se iguala a 1 mientras se mira el proceso de Cl_VariablesGlobales._IntPersonalizacion.PH
                    query = query.Where(q => q.IntIncentivo == 0);

                // Calcular el SubTotal dependiendo si hay descuento o no
                decimal subTotal = PDescuento == 1 ? query.Sum(q => q.IntValorTotal - q.IntValorDescuento) : query.Sum(q => q.IntValorTotal);

                return subTotal;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public List<DetallePago> GetTblDetallePagos(string PTransaccion, long PDocumento)
        {
            try
            {
                short EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

                List<DetallePago> resp = (from tblDetallePagos in context.TblDetallePagos
                                          join tblDocPagos in context.TblDocPagos
                                              on new { tblDetallePagos.IntEmpresa, tblDetallePagos.IntTipoRecibo, tblDetallePagos.IntRecibo }
                                              equals new { tblDocPagos.IntEmpresa, tblDocPagos.IntTipoRecibo, tblDocPagos.IntRecibo }
                                          join tblTransacciones in context.TblTransacciones
                                              on new { tblDocPagos.IntEmpresa, tblDocPagos.IntTipoRecibo }
                                              equals new { tblTransacciones.IntEmpresa, IntTipoRecibo = tblTransacciones.IntIdTransaccion }
                                          where tblDetallePagos.IntEmpresa == EmpresaActual
                                                && tblDetallePagos.IntTransaccion == PTransaccion
                                                && tblDetallePagos.IntDocumento == PDocumento
                                          orderby tblDocPagos.DatFecha
                                          select new DetallePago
                                          {
                                              IdSeguridad = Guid.NewGuid(),
                                              transaccion = tblDocPagos.IntTipoRecibo,
                                              descripcion = tblTransacciones.StrDescripcion,
                                              documento = tblDocPagos.IntRecibo,
                                              fecha = tblDocPagos.DatFecha,
                                              concepto = tblDetallePagos.StrConcepto,
                                              valor = tblDetallePagos.IntPago
                                          }).ToList();

                return resp;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public List<DetalleDoc> GetDetalleDocumentosXProductos(string PTransaccion, long PDocumento)
        {
            try
            {
                short EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

                List<DetalleDoc> resp = (from detalle in context.TblDetalleDocumentos
                                         join producto in context.TblProductos
                                         on detalle.StrProducto equals producto.StrIdProducto
                                         where detalle.IntEmpresa == EmpresaActual
                                            && detalle.IntTransaccion == PTransaccion
                                            && detalle.IntDocumento == PDocumento
                                            && detalle.IntCantidadDoc != 0
                                         orderby detalle.StrProducto
                                         select new DetalleDoc
                                         {
                                             IdSeguridad = Guid.NewGuid(),
                                             producto = detalle.StrProducto,
                                             descripcion = producto.StrDescripcion,
                                             cantidad = detalle.IntCantidadDoc,
                                             valor = detalle.IntValorUnitario,
                                             costo = detalle.IntValorCosto / detalle.IntCantidadDoc
                                         }).ToList();

                return resp;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public List<MovTercero> GetMovimiento(string tercero)
        {
            try
            {
                short EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

                List<MovTercero> resp = (from doc in context.TblDocumentos
                                         join trans in context.TblTransacciones
                                         on new { doc.IntEmpresa, doc.IntTransaccion } equals new { trans.IntEmpresa, IntTransaccion = trans.IntIdTransaccion }
                                         where doc.IntEmpresa == EmpresaActual
                                         && doc.StrTercero == tercero
                                         orderby doc.DatFecha descending
                                         select new MovTercero
                                         {
                                             IdSeguridad = Guid.NewGuid(),
                                             Transaccion = doc.IntTransaccion,
                                             Descripcion = trans.StrDescripcion,
                                             Documento = doc.IntDocumento,
                                             DocRef = doc.IntDocRef,
                                             Fecha = doc.DatFecha,
                                             Valor = doc.IntSubtotal,
                                             Iva = doc.IntIva,
                                             Total = doc.IntTotal
                                         }).ToList();

                return resp;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetSaldoPedidoTotalXProducto(string PstrTransaccion, string PProducto)
        {
            try
            {
                string Strsql;
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
                int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;
                decimal resultado = 0;

                Strsql = "SELECT SUM(COALESCE(IntSaldoFinal, 0)) AS Saldo" + Environment.NewLine;
                Strsql += "FROM QrySaldoPedidos " + Environment.NewLine;
                Strsql += "WHERE intEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "AND IntAno = " + AgnoActual + Environment.NewLine;
                Strsql += "AND IntPeriodo = " + PeriodoActual + Environment.NewLine;
                Strsql += "AND IntTransaccion = '" + PstrTransaccion + "'" + Environment.NewLine;
                Strsql += "AND StrProducto = '" + PProducto + "'" + Environment.NewLine;
                Strsql += "AND IntSaldoFinal > 0 " + Environment.NewLine;

                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                try
                {
                    resultado = Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));
                    return resultado;
                }
                catch (Exception ex)
                {
                    if (ex.ToString().ToLower().Contains("dbnull"))
                    {
                        return resultado;
                    }
                    throw new ApplicationException(ex.Message, ex.InnerException);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public decimal GetInventarioMaximo(string PProducto, string PLote, string PBodega)
        {
            try
            {
                string Strsql;
                Strsql = "SELECT COALESCE(IntMaximo, 0) AS IntMaximo" + Environment.NewLine;
                Strsql += "FROM TblMaximoMinimo" + Environment.NewLine;
                Strsql += "WHERE StrProducto = '" + PProducto + "'" + Environment.NewLine;

                if (PBodega != "")
                    Strsql += "And intbodega = '" + PBodega + "'" + Environment.NewLine;

                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                return Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public decimal GetInventarioMinimo(string PProducto, string PLote, string PBodega)
        {
            try
            {
                string Strsql;
                Strsql = "SELECT COALESCE(IntMinimo, 0) AS IntMinimo" + Environment.NewLine;
                Strsql += "FROM TblMaximoMinimo" + Environment.NewLine;
                Strsql += "WHERE StrProducto = '" + PProducto + "'" + Environment.NewLine;

                if (PBodega != "")
                    Strsql += "And intbodega = '" + PBodega + "'" + Environment.NewLine;

                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                return Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public string GetSqlTercero(string tercero, string PSql1 = "")
        {
            try
            {
                string Strsql = "";
                string StrCondicion;

                StrCondicion = "Where TblTerceros.StrIdTercero <> '0'" + Environment.NewLine;
                StrCondicion += "And StrIdTercero = '" + tercero + "'";

                Strsql = "SELECT StrIdTercero as Tercero" + Environment.NewLine;
                Strsql += ",StrNombre as Nombre" + Environment.NewLine;
                Strsql += ",isnull(StrDireccion,'') as Direccion" + Environment.NewLine;
                Strsql += ",isnull(StrTelefono,'') as Telefono" + Environment.NewLine;
                Strsql += ",isnull(StrMail,'') as Mail" + Environment.NewLine;
                Strsql += ",isnull(StrTarjetapuntos,'') as Tarjetapunto" + Environment.NewLine;
                Strsql += ",StrCategoriaPuntos as CategoriaPuntos" + Environment.NewLine;
                Strsql += ",TblCategoriaPuntos.StrDescripcion as CategoriaPuntosDes " + Environment.NewLine;
                Strsql += ",TblCiudades.StrDescripcion as Ciudad" + Environment.NewLine;
                Strsql += "FROM TblTerceros" + Environment.NewLine;
                Strsql += "Inner join TblCiudades on TblTerceros.StrCiudad = tblCiudades.StrIdCiudad" + Environment.NewLine;
                Strsql += "INNER JOIN TblCategoriaPuntos ON TblTerceros.StrCategoriaPuntos = TblCategoriaPuntos.StrIdCategoriaPuntos" + Environment.NewLine;
                Strsql += StrCondicion + Environment.NewLine;
                Strsql += PSql1 + Environment.NewLine;

                return Strsql;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public decimal GetDocumentoIvaCalc(string PTransaccion, long PDocumento, string PTercero)
        {
            try
            {
                string Strsql;

                Strsql = "SELECT Sum(IntValorIva) AS Valor" + Environment.NewLine;
                Strsql += "From TblDetalleDocumentos" + Environment.NewLine;
                Strsql += "Where IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                Strsql += "And IntTransaccion = '" + PTransaccion + "'" + Environment.NewLine;
                Strsql += "And IntDocumento = " + PDocumento + Environment.NewLine;

                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                return Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public string GetDocumentoCampoString(string PTransaccion, long PDocumento, string PCampo)
        {
            try
            {
                string Strsql;

                Strsql = "select LTRIM(RTRIM(" + PCampo + "))" + Environment.NewLine;
                Strsql += "From tblDocumentos" + Environment.NewLine;
                Strsql += "Where intempresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                Strsql += "And inttransaccion = '" + PTransaccion + "'" + Environment.NewLine;
                Strsql += "And intdocumento = " + PDocumento + Environment.NewLine;

                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                return Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true).ToString();
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public DataTable GetSqlDocumentos(string PTransaccion, long PDocumento, int PFormato1, bool PBolDesdeImprimir = false, int tipo_documento_fe = 0)
        {
            string Strsql;
            string StrMarcaAgua;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            StrMarcaAgua = Cl_FuncionesBD.GetFormatoCampoString(PFormato1, "StrMarcaAgua", conexion_sql);

            Strsql = "SELECT  TOP(1)" + Environment.NewLine;
            Strsql += "TblDocumentos.IntEmpresa as Empresa" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntTransaccion as Transaccion" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntDocumento as Numero" + Environment.NewLine;
            Strsql += ",TblDocumentos.DatFecha as Fecha" + Environment.NewLine;
            Strsql += ",TblDocumentos.DatVencimiento as Vence" + Environment.NewLine;
            Strsql += ",TblDocumentos.DatFeclDescuentoFin as FechaDesFin" + Environment.NewLine;
            Strsql += ",TblDocumentos.StrPlazo as Plazo" + Environment.NewLine;
            Strsql += ",TblDocumentos.StrTercero + '-' + cast(TblTerceros.IntDv as varchar) as Tercero" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntValor as Valor " + Environment.NewLine;
            Strsql += ",TblDocumentos.IntDDescuento as Descuento" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntValDescuentoFin as DescuentoFin" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntSubTotal as SubTotal" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntIva as Iva" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntVrImpuesto1 as Impuesto1" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntRetFte as RetFte" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntRetCree as RetCree" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntRetIva as RetIva" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntRetIca as RetIca" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntTotal as Total" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntNeto as Neto" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntPago as Pago" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntCambio as Cambio" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntCaja as Caja" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntIntereses as Intereses" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntCostoAgregado as CostoAgregado" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntFletes as Fletes" + Environment.NewLine;

            Strsql += ",TblDocumentos.IntPorDescuento as PorDescuento" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntPorDescuentoFin as PorDescuentoFin" + Environment.NewLine;
            Strsql += ",TblDocumentos.StrObservaciones as Observaciones" + Environment.NewLine;
            Strsql += ",TblDocumentos.StrCampo1 as Campo1" + Environment.NewLine;

            Strsql += ",TblDocumentos.IntDocRef as DocRef" + Environment.NewLine;
            Strsql += ",TblDocumentos.Impresiones as Impresiones" + Environment.NewLine;
            // Strsql += ",TblDocumentos.StrReferencia as Referencia" & vbCrLf
            Strsql += ",TblDocumentos.StrReferencia1 as Referencia1" + Environment.NewLine;
            Strsql += ",TblDocumentos.StrReferencia2 as Referencia2" + Environment.NewLine;
            Strsql += ",TblDocumentos.StrReferencia3 as Referencia3" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntPedido as NroPedido" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntValorPar1 as ValorPar1" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntValorPar2 as ValorPar2" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntValorPar3 as ValorPar3" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntValorPar4 as ValorPar4" + Environment.NewLine;
            Strsql += ",TblDocumentos.DatFechaGra as FechaGra" + Environment.NewLine;
            Strsql += ",TblDocumentos.StrUsuarioGra as UsuarioGra" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntValor1 as Valor1" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntValor2 as Valor2" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntValor3 as Valor3" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntValor4 as Valor4" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntCuotas as Cuotas" + Environment.NewLine;
            Strsql += ",TblDocumentos.DatFecha1 as Fecha1" + Environment.NewLine;
            Strsql += ",TblDocumentos.DatFecha2 as Fecha2" + Environment.NewLine;
            Strsql += ",TblDocumentos.DatFecha3 as Fecha3" + Environment.NewLine;
            Strsql += ",TblDocumentos.DatFecha4 as Fecha4" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntCartera as Cartera" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntEstado as Estado" + Environment.NewLine;
            Strsql += ",TblDocumentos.StrFacturaECufe as FacturaECufe" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntPuntos as PCPuntos" + Environment.NewLine;
            Strsql += ",TblDocumentos.DatVencimientoPuntos as PCFechavencPuntos" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntSaldoPuntos as PCSaldoPuntos" + Environment.NewLine;
            Strsql += ",TblDocumentos.IntPuntosPVenc as PCPuntosPVenc" + Environment.NewLine;
            Strsql += ",TblEmpresas.IntTipoPuntos as PCTipoPuntos" + Environment.NewLine;

            Strsql += ",CASE " + Environment.NewLine;
            Strsql += "When TblFacturaE.StrCodigoQR IS NOT NULL THEN TblFacturaE.StrCodigoQR" + Environment.NewLine;
            Strsql += "else " + Environment.NewLine;
            Strsql += "dbo.GenerarQR(TblDocumentos.intEmpresa,TblDocumentos.intTransaccion,TblDocumentos.intdocumento,TblTransacciones.intTipoDocumentoElectronico)" + Environment.NewLine;
            Strsql += "End as Codigo_QR" + Environment.NewLine;

            Strsql += ",CASE " + Environment.NewLine;
            // Strsql += "When 0 THEN ''" & vbCrLf
            if (PBolDesdeImprimir)
                Strsql += "When TblFacturaE.IntEstado <= 200 And TblFacturaE.IntProceso <> 95 THEN 'DOCUMENTO SIN VALIDAR POR LA DIAN'  " + Environment.NewLine;
            Strsql += "When TblDocumentos.IntEstado = 2 THEN 'ANULADO'  " + Environment.NewLine;
            // Strsql += "else  TblTransacciones.StrMarcaAgua" & vbCrLf
            Strsql += "else '" + StrMarcaAgua + "'" + Environment.NewLine;
            Strsql += "End as MarcaAgua" + Environment.NewLine;

            Strsql += ",QryPuntos.IntPuntos as PuntosAc" + Environment.NewLine;

            Strsql += ",CONVERT(NVARCHAR ,TblDocumentos.DatVencimiento,112) as VenceTexto";

            // Strsql += ",dbo.MontoEscrito(Round(TblDocumentos.IntTotal,0)) + ' " & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrMoneda") & "' as MontoEscrito" & vbCrLf
            // Strsql += ",dbo.MontoEscrito(Round(TblDocumentos.IntNeto,0)) + ' " & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrMoneda") & "' as MontoEscritoNeto" & vbCrLf

            Strsql += ",dbo.MontoEscrito(TblDocumentos.IntTotal,'" + autenticacion.App_Parametros.UsuarioMoneda + "')  as MontoEscrito" + Environment.NewLine;
            Strsql += ",dbo.MontoEscrito(TblDocumentos.IntNeto,'" + autenticacion.App_Parametros.UsuarioMoneda + "')  as MontoEscritoNeto" + Environment.NewLine;

            // Strsql += ",'(415)' + " & CampoEsp("TblEmpresas.StrEan", 13)

            // Strsql += ",'(415)' + TblEmpresas.StrEan + '(8020)' + CAST(TblDocumentos.IntDocumento as nvarchar) + '(3900)' + CAST(CAST(TblDocumentos.IntTotal as Decimal(18,0)) as nvarchar) + '(96)' + CONVERT(NVARCHAR ,TblDocumentos.DatVencimiento,112)as CodBarraRecaudoP" & vbCrLf
            // Strsql += ",'(415)' + " & CampoEsp("TblEmpresas.StrEan", 13) & " + '(8020)' + CAST(TblDocumentos.IntDocumento as nvarchar) + '(3900)' + CAST(CAST(TblDocumentos.IntTotal as Decimal(18,0)) as nvarchar) + '(96)' + CONVERT(NVARCHAR ,TblDocumentos.DatVencimiento,112)as CodBarraRecaudoP" & vbCrLf
            // Strsql += ",'415' + TblEmpresas.StrEan + '8020' + CAST(TblDocumentos.IntDocumento as nvarchar) + '3900' + CAST(CAST(TblDocumentos.IntTotal as Decimal(18,0)) as nvarchar) + '96' + CONVERT(NVARCHAR ,TblDocumentos.DatVencimiento,112)as CodBarraRecaudo" & vbCrLf
            // Strsql += ",'415' + " & CampoEsp("TblEmpresas.StrEan", 13) & " + '8020' + CAST(TblDocumentos.IntDocumento as nvarchar) + '3900' + CAST(CAST(TblDocumentos.IntTotal as Decimal(18,0)) as nvarchar) + '96' + CONVERT(NVARCHAR ,TblDocumentos.DatVencimiento,112)as CodBarraRecaudo" & vbCrLf
            Strsql += ",TblEmpresas.StrEmpresa as EmpresaNombre" + Environment.NewLine;
            Strsql += ",TblEmpresas.StrNit + '-' + cast(TblEmpresas.StrDV as nvarchar) as EmpresaNit" + Environment.NewLine;
            Strsql += ",TblEmpresas.StrNit as EmpresaNitSinDv" + Environment.NewLine;
            Strsql += ",TblEmpresas.StrDireccion as EmpresaDireccion" + Environment.NewLine;
            Strsql += ",TblEmpresas.StrEAN as EmpresaEAN" + Environment.NewLine;
            // Strsql += ",TblEmpresas.StrEAN as EAN" & vbCrLf

            Strsql += ",TblEmpresas.StrTelefono as EmpresaTelefono" + Environment.NewLine;
            Strsql += ",TblEmpresas.StrMail as EmpresaMail" + Environment.NewLine;
            Strsql += ",TblEmpresas.StrWeb as EmpresaWeb" + Environment.NewLine;
            Strsql += ",TblEmpresas.StrFax as EmpresaFax" + Environment.NewLine;
            Strsql += ",TblEmpresas.Logo as EmpresaLogo" + Environment.NewLine;
            Strsql += ",TblEmpresas.StrActividad as EmpresaActividad" + Environment.NewLine;
            Strsql += ",CiudadEmpresa.StrDescripcion as EmpresaCiudadDes" + Environment.NewLine;
            Strsql += ",TblTransacciones.StrDescripcion as TransaccionDes" + Environment.NewLine;
            Strsql += ",TblTransacciones.StrResolucion as TransaccionResDian" + Environment.NewLine;
            Strsql += ",TblTransacciones.StrPrefijo as TransaccionPrefijo" + Environment.NewLine;

            Strsql += ",TblTransacciones.IntTipoDocumentoElectronico as CodigoTipoDocumentoElectronico" + Environment.NewLine;

            string descripcion_tipo_doc_fe = Cl_Enumeracion.GetDescription(Cl_Enumeracion.GetEnumObjectByValue<TipoDocElectronicoFormato>(tipo_documento_fe));

            Strsql += ",'" + descripcion_tipo_doc_fe + "' as DesTipoDocumentoElectronico" + Environment.NewLine;

            Strsql += ",TblTransacciones.StrNombreComercialAdd as NombreComercialAdicional" + Environment.NewLine;
            Strsql += ",TblTransacciones.StrDireccionAdd as DireccionAdicional" + Environment.NewLine;
            Strsql += ",TblTransacciones.StrTelefonoAdd as TelefonoAdicional" + Environment.NewLine;
            Strsql += ",TblTransacciones.StrCorreoAdd as CorreoAdicional" + Environment.NewLine;
            Strsql += ",TblTransacciones.StrCiudadAdd as CiudadAdicional" + Environment.NewLine;

            Strsql += ",TblTransacciones.StrDetalleAddFE1 as DetalleAdicional1" + Environment.NewLine;
            Strsql += ",TblTransacciones.StrDetalleAddFE2 as DetalleAdicional2" + Environment.NewLine;
            Strsql += ",TblTransacciones.StrDetalleAddFE3 as DetalleAdicional3" + Environment.NewLine;
            Strsql += ",TblTransacciones.StrDetalleAddFE4 as DetalleAdicional4" + Environment.NewLine;
            Strsql += ",TblTransacciones.StrDetalleAddFE5 as DetalleAdicional5" + Environment.NewLine;

            Strsql += ",TblTerceros.StrNombre as TerceroNombre" + Environment.NewLine;
            Strsql += ",TblTerceros.StrNombreComercial as TerceroNombreComercial" + Environment.NewLine;
            Strsql += ",TblTerceros.StrDireccion as TerceroDireccion" + Environment.NewLine;
            Strsql += ",TblTerceros.StrDireccion2 as TerceroDireccionAlterna" + Environment.NewLine;
            Strsql += ",TblTerceros.StrTelefono as TerceroTelefono" + Environment.NewLine;
            Strsql += ",TblTerceros.StrCelular as TerceroCelular" + Environment.NewLine;
            Strsql += ",TblTerceros.StrFax as TerceroFax" + Environment.NewLine;
            Strsql += ",TblTerceros.StrDato0 as TerceroDato0" + Environment.NewLine;
            Strsql += ",TblTerceros.StrDato1 as TerceroDato1" + Environment.NewLine;
            Strsql += ",TblTerceros.StrDato2 as TerceroDato2" + Environment.NewLine;
            Strsql += ",TblTerceros.StrDato3 as TerceroDato3" + Environment.NewLine;
            Strsql += ",TblTerceros.StrDato4 as TerceroDato4" + Environment.NewLine;
            Strsql += ",TblTerceros.StrDato5 as TerceroDato5" + Environment.NewLine;
            Strsql += ",TblTerceros.StrDato6 as TerceroDato6" + Environment.NewLine;
            Strsql += ",TblTerceros.StrDato7 as TerceroDato7" + Environment.NewLine;
            Strsql += ",TblTerceros.IntIdentificacion as TerceroCodAux" + Environment.NewLine;
            Strsql += ",TblTerceros.StrMail as TerceroEMail" + Environment.NewLine;
            Strsql += ",TblTerceros.StrMailFE as TerceroEMailFE" + Environment.NewLine;
            Strsql += ",TblTerceros.StrContactoComercal as TerceroContactoComercial" + Environment.NewLine;
            Strsql += ",TblTerceros.StrCuenta as TerceroCuentaBanco" + Environment.NewLine;
            Strsql += ",TblTerceros.IntTipoCuenta as TerceroTipoCuentaBanco" + Environment.NewLine;
            Strsql += ",TblTerceros.StrEntidad as TerceroBanco" + Environment.NewLine;
            Strsql += ",TblTerceros.IntPlazo as TerceroPlazo" + Environment.NewLine;
            Strsql += ",TblTerceros.IntDescuento as TerceroDescuento" + Environment.NewLine;
            Strsql += ",TblTercerosAux.StrIdTercero as TerceroAux" + Environment.NewLine;
            Strsql += ",TblTercerosAux.StrNombre as TerceroAuxNombre" + Environment.NewLine;
            Strsql += ",TblTercerosAux.StrIdTercero + '-' + cast(TblTercerosAux.IntDv as nvarchar) as TerceroAuxNit" + Environment.NewLine;
            Strsql += ",TblTercerosAux.StrDireccion as TerceroAuxDireccion" + Environment.NewLine;
            Strsql += ",TblTercerosAux.StrTelefono as TerceroAuxTelefono" + Environment.NewLine;
            Strsql += ",TblTercerosAux.StrMail as TerceroAuxEMail" + Environment.NewLine;

            Strsql += ",TblTerParametro1.StrIdParametro as TerParametro1" + Environment.NewLine;
            Strsql += ",TblTerParametro1.StrDescripcion as TerParametro1Des" + Environment.NewLine;
            Strsql += ",TblTerParametro2.StrIdParametro as TerParametro2" + Environment.NewLine;
            Strsql += ",TblTerParametro2.StrDescripcion as TerParametro2Des" + Environment.NewLine;
            Strsql += ",TblTerParametro3.StrIdParametro as TerParametro3" + Environment.NewLine;
            Strsql += ",TblTerParametro3.StrDescripcion as TerParametro3Des" + Environment.NewLine;
            Strsql += ",TblTerParametro4.StrIdParametro as TerParametro4" + Environment.NewLine;
            Strsql += ",TblTerParametro4.StrDescripcion as TerParametro4Des" + Environment.NewLine;
            Strsql += ",TblTerParametro5.StrIdParametro as TerParametro5" + Environment.NewLine;
            Strsql += ",TblTerParametro5.StrDescripcion as TerParametro5Des" + Environment.NewLine;

            Strsql += ",TblVinculados.IntIdVinculado as DependenciaCodigo" + Environment.NewLine;
            Strsql += ",TblVinculados.StrNombre as DependenciaNombre" + Environment.NewLine;
            Strsql += ",TblVinculados.StrDireccion as DependenciaDireccion" + Environment.NewLine;
            Strsql += ",TblVinculados.StrTelefono as DependenciaTelefono" + Environment.NewLine;
            Strsql += ",TblVinculados.StrEan as DependenciaEan" + Environment.NewLine;
            Strsql += ",TblVinculados.StrContacto as DependenciaContacto" + Environment.NewLine;

            Strsql += ",TblCiudades.StrIdCiudad as TerceroCiudad" + Environment.NewLine;
            Strsql += ",TblCiudades.StrDescripcion as TerceroCiudadDes" + Environment.NewLine;
            Strsql += ",TblCiudadesTerceroAux.StrDescripcion as TerceroAuxCiudadDes" + Environment.NewLine;

            Strsql += ",TblCiudadesVin.StrIdCiudad as DependenciaCiudad" + Environment.NewLine;
            Strsql += ",TblCiudadesVin.StrDescripcion as DependenciaCiudadDes" + Environment.NewLine;

            Strsql += ",TblZonas.StrIdZona as TerceroZona" + Environment.NewLine;
            Strsql += ",TblZonas.StrDescripcion as TerceroZonaDes" + Environment.NewLine;
            Strsql += ",TblZonasVin.StrIdZona as DependenciaZona" + Environment.NewLine;
            Strsql += ",TblZonasVin.StrDescripcion as DependenciaZonaDes" + Environment.NewLine;

            Strsql += ",TblBarrios.StrIdBarrio as TerceroBarrio" + Environment.NewLine;
            Strsql += ",TblBarrios.StrDescripcion as TerceroBarrioDes" + Environment.NewLine;

            Strsql += ",TblBarriosVin.StrIdBarrio as DependenciaBarrio" + Environment.NewLine;
            Strsql += ",TblBarriosVin.StrDescripcion as DependenciaBarrioDes" + Environment.NewLine;

            Strsql += ",TblSectores.StrIdSector as TerceroSector" + Environment.NewLine;
            Strsql += ",TblSectores.StrDescripcion as TerceroSectorDes" + Environment.NewLine;

            Strsql += ",TblSectoresVin.StrIdSector as DependenciaSector" + Environment.NewLine;
            Strsql += ",TblSectoresVin.StrDescripcion as DependenciaSectorDes" + Environment.NewLine;

            Strsql += ",TblRegimenTrib.IntIdRegimen as TerceroRegimen" + Environment.NewLine;
            Strsql += ",TblRegimenTrib.StrDescripcion as TerceroRegimenDes" + Environment.NewLine;
            Strsql += ",TblEntidades.StrIdEntidad as Entidad" + Environment.NewLine;
            Strsql += ",TblEntidades.StrDescripcion as EntidadDes" + Environment.NewLine;

            Strsql += ",TblVendedores.StrIdVendedor as Vendedor" + Environment.NewLine;
            Strsql += ",TblVendedores.StrNombre as VendedorNom" + Environment.NewLine;
            Strsql += ",TblVendedoresVin.StrIdVendedor as DependenciaVendedor" + Environment.NewLine;
            Strsql += ",TblVendedoresVin.StrNombre as DependenciaVendedorNom" + Environment.NewLine;

            Strsql += ",TblSucursales.StrIdSucursal as Sucursal" + Environment.NewLine;
            Strsql += ",TblSucursales.StrDescripcion as SucursalDes" + Environment.NewLine;
            Strsql += ",TblCCosto.StrIdCcosto as CCosto" + Environment.NewLine;
            Strsql += ",TblCCosto.StrDescripcion as CCostoDes" + Environment.NewLine;
            Strsql += ",TblSubCCosto.StrIdSubCcosto as SubCCosto" + Environment.NewLine;
            Strsql += ",TblSubCCosto.StrDescripcion as SubCCostoDes" + Environment.NewLine;

            Strsql += ",TblClases.StrIdClase as Clase" + Environment.NewLine;
            Strsql += ",TblClases.StrDescripcion as ClaseDes" + Environment.NewLine;

            Strsql += ",TblBodegas.IntIdBodega as Bodegas" + Environment.NewLine;
            Strsql += ",TblBodegas.StrBodega as BodegaDess" + Environment.NewLine;

            Strsql += ",TblBodegasAux.IntIdBodega as BodegaAux" + Environment.NewLine;
            Strsql += ",TblBodegasAux.StrBodega as BodegaAuxDes" + Environment.NewLine;

            Strsql += ",TblReferencias.StrIdReferencia as Referencia" + Environment.NewLine;
            Strsql += ",TblReferencias.StrDescripcion as ReferenciaDes" + Environment.NewLine;
            Strsql += ",TblReferencias.StrModelo as ReferenciaModelo" + Environment.NewLine;
            Strsql += ",TblReferencias.StrMarca as ReferenciaMarca" + Environment.NewLine;
            Strsql += ",TblReferenciaMarca.StrDescripcion as ReferenciaMarcaDes" + Environment.NewLine;
            Strsql += ",TblReferencias.Strlinea as ReferenciaLinea" + Environment.NewLine;
            Strsql += ",TblReferenciaLinea.StrDescripcion as ReferenciaLineaDes" + Environment.NewLine;

            Strsql += ",TblLocales.StrIdLocal as Local" + Environment.NewLine;
            Strsql += ",TblLocales.StrDescripcion as LocalDes" + Environment.NewLine;
            Strsql += ",TblLocales.StrUbicacion as LocalDireccion" + Environment.NewLine;
            Strsql += ",TblLocales.StrCaracteristicas as LocalCaracteristicas" + Environment.NewLine;
            Strsql += ",TblLocales.Incentivo1 as LocalIncentivo1" + Environment.NewLine;
            Strsql += ",TblLocales.Dias1 as LocalDias1" + Environment.NewLine;

            Strsql += ",TblLocales.Incentivo2 as LocalIncentivo2" + Environment.NewLine;
            Strsql += ",TblLocales.Dias2 as LocalDias2" + Environment.NewLine;

            Strsql += ",TblLocales.Incentivo3 as LocalIncentivo3" + Environment.NewLine;
            Strsql += ",TblLocales.Dias3 as LocalDias3" + Environment.NewLine;

            Strsql += ",TblArrendatarios.StrIdTercero as Arrendatario" + Environment.NewLine;
            Strsql += ",TblArrendatarios.StrNombre as ArrendatarioNom" + Environment.NewLine;

            Strsql += ",TblMonedas.StrIdMoneda as Moneda" + Environment.NewLine;
            Strsql += ",TblMonedas.StrDescripcion as MonedaDes" + Environment.NewLine;

            Strsql += ",TblTiposEvento.StrIdTipo as TipoEvento" + Environment.NewLine;
            Strsql += ",TblTiposEvento.StrDescripcion as TipoEventoDes" + Environment.NewLine;

            Strsql += ",TblTransportadores.StrIdTransportador as Transportador" + Environment.NewLine;
            Strsql += ",TblTransportadores.StrDescripcion as TransportadorDes" + Environment.NewLine;

            Strsql += ",TblProductos.StrIdProducto as ProductoP" + Environment.NewLine;
            Strsql += ",TblProductos.StrDescripcion as ProductoPDes" + Environment.NewLine;

            Strsql += ",TblDocParametro1.StrIdCodigo as ParamDoc1" + Environment.NewLine;
            Strsql += ",TblDocParametro1.StrDescripcion as ParamDoc1Des" + Environment.NewLine;

            // Strsql += ",TblContactos.StrIdContacto as ContactoDependencia" & vbCrLf

            Strsql += ",'" + autenticacion.App_Usuario + "' as Usuario" + Environment.NewLine;
            Strsql += ",'" + autenticacion.App_Parametros.UsuarioNombre + "' as UsuarioNom" + Environment.NewLine;
            // 'optiene los puntos disponibles
            Strsql += ",QrySaldosPuntos.saldoFinal as PuntosDisponibles" + Environment.NewLine;
            Strsql += ",TblEventos.IntIdEvento as Caso" + Environment.NewLine;
            Strsql += ", TblFormasdePagoDIAN.StrIdCodigo as FpagoDian " + Environment.NewLine;
            Strsql += ", TblFormasdePagoDIAN.StrDescripcion as FpagoDianDes " + Environment.NewLine;
            Strsql += "  , TRFactura.StrPrefijo as TranAuxPrefijo " + Environment.NewLine;
            Strsql += ", DocFactura.StrFacturaECufe As DocAuxCufe " + Environment.NewLine;
            Strsql += ", DocFactura.DatFecha as DocAuxFecha " + Environment.NewLine;
            Strsql += ",TblConceptosNotasDIAN.IntIdCodigo as ConceptosNotasDIAN " + Environment.NewLine;
            Strsql += ",TblConceptosNotasDIAN.StrDescripcion as ConceptosNotasDIANDes " + Environment.NewLine;

            Strsql += "FROM TblDocumentos" + Environment.NewLine;
            Strsql += "LEFT JOIN TblEmpresas On TblDocumentos.IntEmpresa = TblEmpresas.IntIdEmpresa" + Environment.NewLine;
            Strsql += "LEFT JOIN TblTransacciones On TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa And TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
            Strsql += "LEFT JOIN TblTerceros On TblDocumentos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
            // Strsql += "LEFT JOIN TblContactos On TblContactos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
            Strsql += "LEFT JOIN TblTerceros As TblTercerosAux On TblDocumentos.StrTerceroAux = TblTercerosAux.StrIdTercero" + Environment.NewLine;
            Strsql += "LEFT JOIN TblTerParametro1 On TblTerParametro1.StrIdParametro = TblTerceros.StrParametro1" + Environment.NewLine;
            Strsql += "LEFT JOIN TblTerParametro2 On TblTerParametro2.StrIdParametro = TblTerceros.StrParametro2" + Environment.NewLine;
            Strsql += "LEFT JOIN TblTerParametro3 On TblTerParametro3.StrIdParametro = TblTerceros.StrParametro3" + Environment.NewLine;
            Strsql += "LEFT JOIN TblTerParametro4 On TblTerParametro4.StrIdParametro = TblTerceros.StrParametro4" + Environment.NewLine;
            Strsql += "LEFT JOIN TblTerParametro5 On TblTerParametro5.StrIdParametro = TblTerceros.StrParametro5" + Environment.NewLine;
            Strsql += "LEFT JOIN TblCiudades On TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" + Environment.NewLine;
            Strsql += "LEFT JOIN TblCiudades As CiudadEmpresa On TblEmpresas.StrCiudad = CiudadEmpresa.StrIdCiudad" + Environment.NewLine;
            Strsql += "LEFT JOIN TblZonas On TblCiudades.StrZona = TblZonas.StrIdZona" + Environment.NewLine;
            Strsql += "LEFT JOIN TblSectores On TblTerceros.StrSector = TblSectores.StrIdSector" + Environment.NewLine;
            Strsql += "LEFT JOIN TblBarrios On TblTerceros.StrBarrio = TblBarrios.StrIdBarrio" + Environment.NewLine;
            Strsql += "LEFT JOIN TblRegimenTrib On TblTerceros.IntRegimen = TblRegimenTrib.IntIdRegimen" + Environment.NewLine;
            Strsql += "LEFT JOIN TblEntidades On TblTerceros.StrEntidad = TblEntidades.StrIdEntidad" + Environment.NewLine;
            Strsql += "LEFT JOIN QryPuntos On TblTerceros.StrIdTercero = QryPuntos.StrTercero" + Environment.NewLine;

            Strsql += "LEFT JOIN TblVendedores On TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor" + Environment.NewLine;
            Strsql += "LEFT JOIN TblVinculados On TblDocumentos.IntVinculado = TblVinculados.IntIdVinculado And TblDocumentos.StrTercero = TblVinculados.StrTercero" + Environment.NewLine;
            Strsql += "LEFT JOIN TblCiudades As TblCiudadesVin On TblVinculados.StrZona = TblCiudadesVin.StrIdCiudad" + Environment.NewLine;
            Strsql += "LEFT JOIN TblZonas As TblZonasVin On TblCiudadesVin.StrZona = TblZonasVin.StrIdZona" + Environment.NewLine;
            Strsql += "LEFT JOIN TblBarrios As TblBarriosVin On  TblVinculados.StrBarrio = TblBarriosVin.StrIdBarrio" + Environment.NewLine;
            Strsql += "LEFT JOIN TblSectores As TblSectoresVin On  TblVinculados.StrSector = TblSectoresVin.StrIdSector" + Environment.NewLine;
            Strsql += "LEFT JOIN TblVendedores As TblVendedoresVin On  TblVinculados.StrVendedor = TblVendedoresVin.StrIdVendedor" + Environment.NewLine;

            Strsql += "LEFT JOIN TblCiudades As TblCiudadesTerceroAux On TblTercerosAux.StrCiudad = TblCiudadesTerceroAux.StrIdCiudad" + Environment.NewLine;
            Strsql += "LEFT JOIN TblSucursales On TblDocumentos.IntEmpresa = TblSucursales.IntEmpresa  And  TblDocumentos.StrSucursal = TblSucursales.StrIdSucursal" + Environment.NewLine;
            Strsql += "LEFT JOIN TblCCosto On TblDocumentos.IntEmpresa = TblCCosto.IntEmpresa And TblDocumentos.StrCCosto = TblCCosto.StrIdCCosto" + Environment.NewLine;
            Strsql += "LEFT JOIN TblSubCCosto On TblDocumentos.IntEmpresa = TblSubCCosto.IntEmpresa And TblDocumentos.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" + Environment.NewLine;
            Strsql += "LEFT JOIN TblReferencias On TblDocumentos.StrReferencia = TblReferencias.StrIdReferencia" + Environment.NewLine;
            Strsql += "LEFT JOIN TblReferenciaMarca On TblReferenciaMarca.StridReferenciamarca = TblReferencias.StrMarca" + Environment.NewLine;
            Strsql += "LEFT JOIN TblReferenciaLinea On TblReferenciaLinea.StridReferenciaLinea = TblReferencias.StrLinea" + Environment.NewLine;
            Strsql += "LEFT JOIN TblBodegas On TblDocumentos.IntBodega = TblBodegas.IntIdBodega" + Environment.NewLine;
            Strsql += "LEFT JOIN TblBodegas As TblBodegasAux On TblDocumentos.IntBodegaDes = TblBodegasAux.IntIdBodega" + Environment.NewLine;
            // Strsql += "LEFT JOIN TblLocales  On TblDocumentos.IntDocRef = TblLocales.StrIdLocal" & vbCrLf
            Strsql += "LEFT JOIN TblLocales  On TblDocumentos.StrLocal = TblLocales.StrIdLocal" + Environment.NewLine;
            Strsql += "LEFT JOIN TblTerceros As TblArrendatarios  On TblLocales.StrArrendatario = TblArrendatarios.StrIdTercero" + Environment.NewLine;
            Strsql += "LEFT JOIN TblMonedas   On TblDocumentos.StrMoneda = TblMonedas.StrIdMoneda" + Environment.NewLine;
            Strsql += "LEFT JOIN TblTiposEvento   On TblDocumentos.StrTipoEvento = TblTiposEvento.StrIdTipo" + Environment.NewLine;
            Strsql += "LEFT JOIN TblTransportadores   On TblDocumentos.StrTransportador = TblTransportadores.StrIdTransportador" + Environment.NewLine;
            Strsql += "LEFT JOIN TblProductos   On TblDocumentos.StrProductoP = TblProductos.StrIdProducto" + Environment.NewLine;
            Strsql += "LEFT JOIN TblDocParametro1 On TblDocParametro1.StrIdCodigo = TblDocumentos.StrParametroDoc" + Environment.NewLine;
            Strsql += "LEFT JOIN QrySaldosPuntos On TblDocumentos.IntEmpresa = QrySaldosPuntos.IntEmpresa And TblDocumentos.IntAno = QrySaldosPuntos.IntAno And TblDocumentos.IntPeriodo = QrySaldosPuntos.IntPeriodo And TblDocumentos.StrTercero = QrySaldosPuntos.StrTercero" + Environment.NewLine;
            Strsql += "LEFT JOIN TblEventos On TblEventos.IntEmpresa = TblDocumentos.IntEmpresa And TblEventos.IntTransaccion = TblDocumentos.IntTransaccion And  TblEventos.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
            Strsql += "LEFT JOIN TblClases   On TblDocumentos.StrClase = TblClases.StrIdClase" + Environment.NewLine;
            Strsql += "LEFT JOIN TblFacturaE On TblDocumentos.IntEmpresa = TblFacturaE.IntEmpresa And TblDocumentos.IntTransaccion = TblFacturaE.IntTransaccion And TblDocumentos.Intdocumento = tblFacturae.Intdocumento" + Environment.NewLine;
            Strsql += "LEFT JOIN  TblFormasdePagoDIAN On  TblDocumentos.StrFormaDePagoDian = TblFormasdePagoDIAN.StrIdCodigo " + Environment.NewLine;
            Strsql += " Left Join TblTransacciones TRFactura  On TblDocumentos.IntEmpresa =  TRFactura.IntEmpresa And  TblDocumentos.IntTranAux =  TRFactura.IntIdTransaccion " + Environment.NewLine;
            Strsql += "Left Join TblDocumentos DocFactura On TblDocumentos.IntEmpresa =  DocFactura.IntEmpresa And TblDocumentos.IntTranAux =  DocFactura.IntTransaccion And TblDocumentos.IntDocRef =  convert (nvarchar,DocFactura.IntDocumento) " + Environment.NewLine;
            Strsql += "Left Join TblConceptosNotasDIAN On TblDocumentos.IntConceptoNotasDian = TblConceptosNotasDIAN.IntIdCodigo And TblTransacciones.IntTipoDocumentoElectronico = TblConceptosNotasDIAN.IntTipo " + Environment.NewLine;

            Strsql += "WHERE" + Environment.NewLine;
            Strsql += "TblDocumentos.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
            Strsql += "And TblDocumentos.IntTransaccion = '" + PTransaccion + "'" + Environment.NewLine;
            Strsql += "AND TblDocumentos.IntDocumento = " + PDocumento + Environment.NewLine;

            DataTable dt = new DataTable();
            var CMD = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
            dt = CMD.SelectSqlDataSet(Strsql, "Documento").Tables["Documento"];

            return dt;
        }

        public DataTable GetSqlDetalleDocumento(string PTransaccion, long PDocumento, string PCondicion, int PFormato, bool PAgrupaDetalle)
        {
            string StrSql = "";
            byte ImprimeCantidad0;
            int GbytManejaInteres;
            int ImprimeImagnes;

            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            DataTable Lector = new DataTable();
            Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
            GbytManejaInteres = Cl_FuncionesBD.GetTransaccionCampoInteger(PTransaccion, "IntManInteres", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);
            ImprimeCantidad0 = Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntImprimeCant0", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);
            ImprimeImagnes = Cl_FuncionesBD.GetFormatoCampoInteger(PFormato, "IntImprimeImagenes", conexion_sql);

            if (PAgrupaDetalle == true)
            {
                StrSql = "SELECT ROW_NUMBER() OVER(ORDER BY TblProductos.StrProductoPpal DESC) AS Codigo, " + Environment.NewLine;
                StrSql += "TblProductos.StrProductoPpal AS Producto," + Environment.NewLine;
                StrSql += "(select a.Strauxiliar from TblProductos a  " + Environment.NewLine;
                StrSql += "where StrIdProducto = StrProductoPpal " + Environment.NewLine;
                StrSql += "and  StrProductoPpal = TblProductos.StrProductoPpal) AS ProductoEAN," + Environment.NewLine;
                StrSql += "(select a.StrUnidad from TblProductos a " + Environment.NewLine;
                StrSql += "where StrIdProducto = StrProductoPpal " + Environment.NewLine;
                StrSql += "and  StrProductoPpal = TblProductos.StrProductoPpal) as Unidad, " + Environment.NewLine;
                StrSql += "(select a.StrDescripcion from TblProductos a" + Environment.NewLine;
                StrSql += "where StrIdProducto = StrProductoPpal" + Environment.NewLine;
                StrSql += "And  StrProductoPpal = TblProductos.StrProductoPpal) ProductoDes," + Environment.NewLine;
                StrSql += "Case When min(TblDetalleDocumentos.StrProducto)<>min(TblProductos.StrProductoPpal) Then null Else min(TblDetalleDocumentos.StrDescripcion1)  End As Detalle," + Environment.NewLine;
                StrSql += "sum(TblDetalleDocumentos.IntCantidad) As Cantidad, " + Environment.NewLine;
                StrSql += "Case When sum(TblDetalleDocumentos.IntCantidad)=0 Then 0 Else sum(TblDetalleDocumentos.IntValorTotal) / sum(TblDetalleDocumentos.IntCantidad) End As ValorUnitario, " + Environment.NewLine;
                StrSql += "sum(TblDetalleDocumentos.IntValorTotal) - sum(TblDetalleDocumentos.IntValorDescuento) As ValorSubTotal," + Environment.NewLine;
                StrSql += "sum(TblDetalleDocumentos.IntVrImpuesto1) As ValorImpuestoConsumo," + Environment.NewLine;

                StrSql += ",Sum(QryDocumentosDetalle.IntVrImpuesto2) As Impuesto2" + System.Environment.NewLine;

                StrSql += "(Select TblIvas.intValor from TblProductos a inner join TblIvas On a.IntIva = TblIvas.IntIdIva  where StrIdProducto = StrProductoPpal And  StrProductoPpal = TblProductos.StrProductoPpal)As IvaPorcentaje," + Environment.NewLine;
                StrSql += "sum(TblDetalleDocumentos.IntValorIva) As IvaValor," + Environment.NewLine;
                StrSql += "Case When sum(TblDetalleDocumentos.IntReteFte)=0 Then 0 Else ROUND(sum(TblDetalleDocumentos.IntReteFte) / (sum(TblDetalleDocumentos.IntVlrBaseImpto) ), 4) * 100 End As ReteFuentePorcentaje," + Environment.NewLine;
                StrSql += "sum(TblDetalleDocumentos.IntReteFte) As ReteFuenteValor," + Environment.NewLine;
                StrSql += "sum(TblDetalleDocumentos.IntPorDescuento * 100) As DescuentoPorcentaje, " + Environment.NewLine;
                StrSql += "sum(TblDetalleDocumentos.IntValorDescuento) As DescuentoValor " + Environment.NewLine;
                StrSql += "FROM   TblDetalleDocumentos" + Environment.NewLine;
                StrSql += "INNER JOIN TblProductos On TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" + Environment.NewLine;
                StrSql += "INNER JOIN  TblIvas On TblProductos.IntIva = TblIvas.IntIdIva" + Environment.NewLine;

                StrSql += "Where TblDetalleDocumentos.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                StrSql += "And (TblDetalleDocumentos.IntTransaccion = '" + PTransaccion + "')" + Environment.NewLine;
                StrSql += " AND (TblDetalleDocumentos.IntDocumento = " + PDocumento + ")" + Environment.NewLine;
                StrSql += "Group by TblProductos.StrProductoPpal " + Environment.NewLine;
            }
            else
            {
                StrSql += "SELECT" + Environment.NewLine;

                StrSql += "TblDetalleDocumentos.IntEmpresa as Empresa" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntTransaccion as Transaccion" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntDocumento as Documento" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.StrProducto as Producto" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.StrDescripcion1 as Detalle" + Environment.NewLine;
                // StrSql += ",TblDetalleDocumentos.StrUnidad as Unidad" & vbCrLf
                StrSql += ",TblDetalleDocumentos.IntCantidadDoc as Cantidad" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntCantidad as CantidadK" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntFactor as Factor" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntValorUnitario as VrUnitario" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntValorTotal as VrTotal" + Environment.NewLine;


                // StrSql += ",(CASE TblProductos.StrTipo When '0' THEN TblDetalleDocumentos.IntValorTotal  ELSE 0 END) AS 'VrTipo0'" & vbCrLf
                // StrSql += ",(CASE TblProductos.StrTipo When '1' THEN TblDetalleDocumentos.IntValorTotal  ELSE 0 END) AS 'VrTipo1'" & vbCrLf
                // StrSql += ",(CASE TblProductos.StrTipo When '2' THEN TblDetalleDocumentos.IntValorTotal  ELSE 0 END) AS 'VrTipo2'" & vbCrLf

                StrSql += ",TblDetalleDocumentos.IntValorIva as VrIva" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntVrImpuesto1 as VrImpuesto1" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntVrImpuesto2 as VrImpuesto2" + Environment.NewLine;

                StrSql += ",TblDetalleDocumentos.IntValorDescuento as VrDescuento" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntPorDescuento as PorDescuento" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntCostoAgregado as VrCostoAgregado" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntValorCosto as VrCosto" + Environment.NewLine;
                // StrSql += ",Cast(TblDetalleDocumentos.StrSerie as Integer) as Serie" & vbCrLf
                StrSql += ",TblDetalleDocumentos.StrSerie as Serie" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.StrSerie1  as Serie1" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.StrSerie2  as Serie2" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntDocRefD  as DocRef" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntId  as Id" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntSaldoF   as Existencia" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.DatFecha1  as Fecha1" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.DatFecha2  as Fecha2" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntTipo  as Tipo" + Environment.NewLine;
                StrSql += ",(TblDetalleDocumentos.IntValorTotal + TblDetalleDocumentos.IntValorIva) as VrTotalMasIva" + Environment.NewLine;
                StrSql += ",(TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento + TblDetalleDocumentos.IntValorIva) as VrTotalMenDesMasIva" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntCantidadDoc * TblProductos.IntControl as Control" + Environment.NewLine;
                StrSql += ",TblDetalleDocumentos.IntCantidadDoc * TblProductos.IntPeso as Peso" + Environment.NewLine;
                StrSql += ",TblDocumentos.IntValorPar1  as DocumentoValorPar1" + Environment.NewLine;
                StrSql += ",TblDocumentos.IntValorPar2  as DocumentoValorPar2" + Environment.NewLine;
                StrSql += ",TblDocumentos.IntValorPar3  as DocumentoValorPar3" + Environment.NewLine;
                StrSql += ",TblDocumentos.IntValorPar4  as DocumentoValorPar4" + Environment.NewLine;
                StrSql += ",TblDocumentos.IntPorDescuento as DocumentoPorDescuento" + Environment.NewLine;
                StrSql += ",TblProductos.StrProductoPpal as ProductoPpal" + Environment.NewLine;
                StrSql += ",(select a.StrDescripcion from TblProductos a where StrIdProducto = StrProductoPpal and  StrProductoPpal = TblProductos.StrProductoPpal) ProductoPpalDesc" + Environment.NewLine;
                StrSql += ",TblProductos.StrDescripcion as ProductoDes" + Environment.NewLine;
                StrSql += ",TblProductos.StrAuxiliar as ProductoEAN" + Environment.NewLine;
                if (ImprimeImagnes == 1)
                    StrSql += ",TblImagenes.Imagen as ProductoFoto" + Environment.NewLine;

                StrSql += ",TblProductos.StrParam1 as ProductoParam1" + Environment.NewLine;
                StrSql += ",TblProductos.StrParam2 as ProductoParam2" + Environment.NewLine;
                StrSql += ",TblProductos.StrParam3 as ProductoParam3" + Environment.NewLine;
                StrSql += ",TblProductos.IntMarcado as ProductoMarcado" + Environment.NewLine;
                StrSql += ",TblProductos.StrCodAlterno as ProductoCodigoAlterno" + Environment.NewLine;
                StrSql += ",TblProductos.IntDescuento as ProductoDescuento" + Environment.NewLine;
                StrSql += ",TblProductos.IntPrecio1 as Precio1" + Environment.NewLine;
                StrSql += ",TblProductos.IntPrecio2 as Precio2" + Environment.NewLine;
                StrSql += ",TblProductos.IntPrecio3 as Precio3" + Environment.NewLine;
                StrSql += ",TblProductos.IntPrecio4 as Precio4" + Environment.NewLine;
                StrSql += ",TblProductos.IntPrecio5 as Precio5" + Environment.NewLine;
                StrSql += ",TblProductos.IntPrecio6 as Precio6" + Environment.NewLine;
                StrSql += ",TblProductos.IntPrecio7 as Precio7" + Environment.NewLine;
                StrSql += ",TblProductos.IntPrecio8 as Precio8" + Environment.NewLine;
                StrSql += ",TblProductos.IntPorDesc1 as PorDesc1" + Environment.NewLine;
                StrSql += ",TblProductos.IntPorDesc2 as PorDesc2" + Environment.NewLine;
                StrSql += ",TblProductos.IntPorDesc3 as PorDesc3" + Environment.NewLine;
                StrSql += ",TblProductos.IntPorDesc4 as PorDesc4" + Environment.NewLine;
                StrSql += ",TblProductos.IntPorDesc5 as PorDesc5" + Environment.NewLine;
                StrSql += ",TblProductos.IntPorDesc6 as PorDesc6" + Environment.NewLine;
                StrSql += ",TblProductos.IntPorDesc7 as PorDesc7" + Environment.NewLine;
                StrSql += ",TblProductos.IntPorDesc8 as PorDesc8" + Environment.NewLine;
                StrSql += ",TblBodegas.IntIdBodega  as Bodega" + Environment.NewLine;
                StrSql += ",TblBodegas.StrBodega  as BodegaDescripcion" + Environment.NewLine;


                StrSql += ",TblLineas.StrIdLinea as Linea" + Environment.NewLine;
                StrSql += ",TblLineas.StrDescripcion as LineaDescripcion" + Environment.NewLine;
                StrSql += ",TblLineas.IntDescuento as LineaDescuento" + Environment.NewLine;
                StrSql += ",TblGrupos.StrIdGrupo as Grupo" + Environment.NewLine;
                StrSql += ",TblGrupos.StrDescripcion as GrupoDescripcion" + Environment.NewLine;
                StrSql += ",TblGrupos.StrTexto as GrupoTexto" + Environment.NewLine;
                StrSql += ",TblGrupos.IntDescuento as GrupoDescuento" + Environment.NewLine;
                StrSql += ",TblClases.StrIdClase as Clase" + Environment.NewLine;
                StrSql += ",TblClases.StrDescripcion as ClaseDescripcion" + Environment.NewLine;
                StrSql += ",TblIvas.IntIdIva as TarifaIva" + Environment.NewLine;
                StrSql += ",TblIvas.StrDescripcion as TarifaIvaDes" + Environment.NewLine;
                StrSql += ",TblIvas.IntValor as TarifaIvaPorcentaje" + Environment.NewLine;
                StrSql += ",TblTipos.StrIdTipo as Tipo" + Environment.NewLine;
                StrSql += ",TblTipos.StrDescripcion as TipoDescripcion" + Environment.NewLine;
                StrSql += ",TblLotes.StrLote as Lote" + Environment.NewLine;
                StrSql += ",TblLotes.DatProduccion as LoteFecProd" + Environment.NewLine;
                StrSql += ",TblLotes.DatVencimiento as LoteFecVence" + Environment.NewLine;
                StrSql += ",TblLotes.StrEAN as EANLote" + Environment.NewLine;
                StrSql += ",TblLotes.StrSKU as LoteSKU" + Environment.NewLine;
                StrSql += ",TblTerceros.StrIdTercero as Tercero" + Environment.NewLine;
                StrSql += ",TblTerceros.StrNombre as TerceroNombre" + Environment.NewLine;
                StrSql += ",TblTerceros.IntDescuento as TerceroDescuento" + Environment.NewLine;
                StrSql += ",TblProveedor.StrIdTercero as Proveedor" + Environment.NewLine;
                StrSql += ",TblProveedor.StrNombre as ProveedorNombre" + Environment.NewLine;
                StrSql += ",TblVendedores.StrIdVendedor as Vendedor" + Environment.NewLine;
                StrSql += ",TblVendedores.StrNombre as VendedorNombre" + Environment.NewLine;
                StrSql += ",TblUnidades.StrIdUnidad as Unidad" + Environment.NewLine;
                StrSql += ",TblUnidades.StrDescripcion as UnidadDescripcion" + Environment.NewLine;

                StrSql += ",TblVinculados.IntIdVinculado as Dependencia" + Environment.NewLine;
                StrSql += ",TblVinculados.StrNombre as DependenciaDescripcion" + Environment.NewLine;

                StrSql += ",TblMAximoMinimo.StrUbicacion as Ubicacion" + Environment.NewLine;

                // StrSql += ",TblCiudadesVin.StrIdCiudad as DependenciaCiudad" & vbCrLf
                // StrSql += ",TblCiudadesVin.StrDescripcion as DependenciaCiudadDes" & vbCrLf
                // StrSql += ",TblBarriosVin.StrIdBarrio as DependenciaBarrio" & vbCrLf
                // StrSql += ",TblBarriosVin.StrDescripcion as DependenciaBarrioDes" & vbCrLf

                StrSql += ",TblSucursales.StrIdSucursal as Sucursal" + Environment.NewLine;
                StrSql += ",TblSucursales.StrDescripcion as SucursalDet" + Environment.NewLine;
                StrSql += ",TblCCosto.StrIdCCosto as CCosto" + Environment.NewLine;
                StrSql += ",TblCCosto.StrDescripcion as CCostoDet" + Environment.NewLine;
                StrSql += ",TblSubCCosto.StrIdSubCCosto as SubCCosto" + Environment.NewLine;
                StrSql += ",TblSubCCosto.StrDescripcion as SubCCostoDet" + Environment.NewLine;

                StrSql += ",TblColores.StrIdColor as Color" + Environment.NewLine;
                StrSql += ",TblColores.StrDescripcion as ColorDes" + Environment.NewLine;
                StrSql += ",TblTallas.StrIdTalla as Talla" + Environment.NewLine;
                StrSql += ",TblTallas.StrDescripcion as TallaDes" + Environment.NewLine;

                StrSql += ",TblRetencionFte.IntIdRetencion as RetencionFte" + Environment.NewLine;
                StrSql += ",TblRetencionFte.StrDescripcion as RetencionFteDes" + Environment.NewLine;


                StrSql += "FROM TblDetalleDocumentos" + Environment.NewLine;
                StrSql += "LEFT JOIN TblDocumentos ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa and TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion And TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
                StrSql += "LEFT JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" + Environment.NewLine;
                StrSql += "LEFT JOIN TblBodegas ON TblDetalleDocumentos.IntBodega = TblBodegas.IntIdBodega" + Environment.NewLine;
                StrSql += "LEFT JOIN TblUnidades ON TblDetalleDocumentos.StrUnidad = TblUnidades.StrIdUnidad" + Environment.NewLine;
                StrSql += "LEFT JOIN TblVendedores ON TblDetalleDocumentos.StrVendedor = TblVendedores.StrIdVendedor" + Environment.NewLine;
                StrSql += "LEFT JOIN TblTerceros ON TblDetalleDocumentos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
                StrSql += "LEFT JOIN TblLotes ON TblDetalleDocumentos.StrProducto = TblLotes.StrProducto And TblDetalleDocumentos.StrLote = TblLotes.StrLote And TblDetalleDocumentos.StrTalla = TblLotes.StrTalla And TblDetalleDocumentos.StrColor = TblLotes.StrColor" + Environment.NewLine;
                StrSql += "LEFT JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea" + Environment.NewLine;
                StrSql += "LEFT JOIN TblColores ON TblColores.StrIdColor = TblDetalleDocumentos.StrColor" + Environment.NewLine;
                StrSql += "LEFT JOIN TblTallas ON TblTallas.StrIdTalla = TblDetalleDocumentos.StrTalla" + Environment.NewLine;
                StrSql += "LEFT JOIN TblGrupos ON TblProductos.StrGrupo = TblGrupos.StrIdGrupo" + Environment.NewLine;
                StrSql += "LEFT JOIN TblClases ON TblProductos.StrClase = TblClases.StrIdClase" + Environment.NewLine;
                StrSql += "LEFT JOIN TblTipos ON TblProductos.StrTipo = TblTipos.StrIdTipo" + Environment.NewLine;
                StrSql += "LEFT JOIN TblIvas ON TblProductos.IntIva = TblIvas.IntIdIva" + Environment.NewLine;
                if (ImprimeImagnes == 1)
                    StrSql += "LEFT JOIN TblImagenes ON TblProductos.StrIdProducto = TblImagenes.StrIdCodigo AND TblImagenes.StrTabla = 'TblProductos' AND TblImagenes.IntOrden = 0 " + Environment.NewLine;

                StrSql += "LEFT JOIN TblMaximoMinimo ON TblDetalleDocumentos.StrProducto = TblMaximoMinimo.StrProducto and TblDetalleDocumentos.IntBodega = TblMaximoMinimo.IntBodega" + Environment.NewLine;
                StrSql += "LEFT JOIN TblVinculados ON TblDocumentos.StrTercero = TblVinculados.StrTercero And TblDetalleDocumentos.StrVinculado = TblVinculados.IntIdVinculado" + Environment.NewLine;
                // StrSql += "LEFT JOIN TblCiudades AS TblCiudadesVin ON TblCiudadesVin.StrIdCiudad = TblVinculados.StrZona" & vbCrLf
                // StrSql += "LEFT JOIN TblBarrios AS TblBarriosVin ON TblBarriosVin.StrIdBarrio = TblVinculados.StrBarrio" & vbCrLf
                StrSql += "LEFT JOIN TblSucursales ON TblDetalleDocumentos.IntEmpresa = TblSucursales.IntEmpresa and TblDetalleDocumentos.StrSucursal = TblSucursales.StrIdSucursal" + Environment.NewLine;
                StrSql += "LEFT JOIN TblCCosto ON TblDetalleDocumentos.IntEmpresa = TblCCosto.IntEmpresa and TblDetalleDocumentos.StrCCosto = TblCCosto.StrIdCCosto" + Environment.NewLine;
                StrSql += "LEFT JOIN TblSubCCosto ON TblDetalleDocumentos.IntEmpresa = TblSubCCosto.IntEmpresa And TblDetalleDocumentos.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" + Environment.NewLine;
                StrSql += "LEFT JOIN TblRetencionFte ON TblRetencionFte.IntIdRetencion = TblProductos.IntRetencion" + Environment.NewLine;
                StrSql += "LEFT JOIN TblTerceros AS TblProveedor ON TblProductos.StrProveedor = TblProveedor.StrIdTercero" + Environment.NewLine;
                StrSql += "WHERE TblDetalleDocumentos.IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                StrSql += "AND TblDetalleDocumentos.IntTransaccion = '" + PTransaccion + "'" + Environment.NewLine;
                StrSql += "AND TblDetalleDocumentos.IntDocumento  = " + PDocumento + Environment.NewLine;

                if (GbytManejaInteres == 1)
                    StrSql += "AND TblProductos.StrTipo <> '2'" + Environment.NewLine;
                if (ImprimeCantidad0 == 0)
                    StrSql += "AND TblDetalleDocumentos.IntCantidadDoc <> 0" + Environment.NewLine;

                /*if (Cl_VariablesGlobales.IntPersonalizacion == Cl_VariablesGlobales._IntPersonalizacion.PH)
                    StrSql += "And TblProductos.IntIncentivo =0" + Environment.NewLine;*/
            }

            StrSql += PCondicion + Environment.NewLine;
            // StrSql += " Order By cast(TblDetalleDocumentos.StrSerie as Integer)"
            // StrSql += " Order By TblDetalleDocumentos.IntId"

            DataTable dt = new DataTable();
            var CMD = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
            dt = CMD.SelectSqlDataSet(StrSql, "Detalles").Tables["Detalles"];

            return dt;
        }

        /// <summary>
        /// NumRep - 0
        /// IntFormatoFactura - PFormato
        /// </summary>
        /// <param name="NumRep"></param>
        /// <param name="PFormato"></param>
        /// <param name="Transaccion"></param>
        /// <param name="PDocumento"></param>
        /// <returns></returns>
        public DataTable GetSqlAnexoDoc(TblFormatosNet datos_formato, string Transaccion, long PDocumento)
        {
            string Tercero = "0", StrLocal = "0";
            int PAnexoSoloTr, Tipo;

            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Tipo = (datos_formato.IntTipo.HasValue) ? datos_formato.IntTipo.Value : 0;
            PAnexoSoloTr = datos_formato.IntAnexoSoloTr;

            switch (Tipo)
            {
                case 1:
                    {
                        Tercero = Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, PDocumento, "StrTercero", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);
                        StrLocal = Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, PDocumento, "StrLocal", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);
                        break;
                    }
                case 2:
                    {
                        Tercero = Cl_FuncionesBD.GetDocPagosCampoString(Transaccion, PDocumento, "StrTercero", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);
                        PAnexoSoloTr = 0;
                        break;
                    }
                case 18:
                    {
                        Tercero = Cl_FuncionesBD.GetDocPagosCampoString(Transaccion, PDocumento, "StrTercero", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);
                        StrLocal = Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, PDocumento, "StrLocal", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);
                        break;
                    }
            }

            // Formato = Cl_FuncionesBD.GetTransaccionCampoLong(Transaccion, "IntFormatoFactura")

            string StrSql = "";
            // TipoCartera = 0

            int TipoAnexo = datos_formato.IntTipoCartera;

            switch (TipoAnexo)
            {
                case 0:
                    {
                        switch (Tipo)
                        {
                            case 18:
                                {
                                    StrSql += "SELECT distinct( TblCartera.IntTransaccion)" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntDocumento" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntCuota" + Environment.NewLine;
                                    StrSql += ",TblCartera.StrGrupo" + Environment.NewLine;
                                    StrSql += ",TblCartera.DatFecha" + Environment.NewLine;
                                    StrSql += ",TblCartera.DatVencimiento" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntEdadDoc" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntVrDocumento as IntValorDocumento" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntSaldoI as IntValorInicial" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntIngresos as IntValorIngresos" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntPagos as IntValorPagos" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntSaldoF as IntValorSaldo" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntIntereses" + Environment.NewLine;

                                    StrSql += "FROM QryCartera as TblCartera" + Environment.NewLine;
                                    StrSql += "INNER JOIN TblDocumentos on TblCartera.IntEmpresa = TblDocumentos.IntEmpresa and TblCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblCartera.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
                                    // 'StrSql += "INNER JOIN TblDetallePagos on TblDetallePagos.IntEmpresa = TblCartera.IntEmpresa and TblDetallePagos.IntTransaccion = TblCartera.IntTransaccion And TblDetallePagos.IntDocumento = TblCartera.IntDocumento" & vbCrLf
                                    StrSql += "Where TblCartera.IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                                    StrSql += "and TblCartera.IntAno=" + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
                                    StrSql += "and TblCartera.IntPeriodo=" + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
                                    StrSql += "and TblDocumentos.StrTercero='" + Tercero + "'" + Environment.NewLine;
                                    // StrSql += "and TblDocumentos.StrLocal='" & StrLocal & "'" & vbCrLf
                                    StrSql += "Order by TblCartera.IntDocumento";
                                    break;
                                }
                            default:
                                {
                                    StrSql += "SELECT TblCartera.IntTransaccion" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntDocumento" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntCuota" + Environment.NewLine;
                                    StrSql += ",TblCartera.StrGrupo" + Environment.NewLine;
                                    StrSql += ",TblCartera.DatFecha" + Environment.NewLine;
                                    StrSql += ",TblCartera.DatVencimiento" + Environment.NewLine;
                                    StrSql += ",TblDocumentos.StrLocal as StrLocal" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntEdadDoc" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntVrDocumento as IntValorDocumento" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntSaldoI as IntValorInicial" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntIngresos as IntValorIngresos" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntPagos as IntValorPagos" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntSaldoF as IntValorSaldo" + Environment.NewLine;
                                    StrSql += ",TblCartera.IntIntereses" + Environment.NewLine;
                                    StrSql += ",TblDependencias.IntIdVinculado as DependenciaCod" + Environment.NewLine;
                                    StrSql += ",TblDependencias.StrNombre as DependenciaDes" + Environment.NewLine;

                                    StrSql += "FROM QryCartera as TblCartera" + Environment.NewLine;
                                    StrSql += "INNER JOIN TblDocumentos on TblCartera.IntEmpresa = TblDocumentos.IntEmpresa and TblCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblCartera.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
                                    StrSql += "LEFT JOIN TblVinculados as TblDependencias on TblDocumentos.StrTercero = TblDependencias.StrTercero and TblDocumentos.IntVinculado = TblDependencias.IntIdVinculado" + Environment.NewLine;
                                    StrSql += "Where TblCartera.IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                                    StrSql += "and TblCartera.IntAno=" + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
                                    StrSql += "and TblCartera.IntPeriodo=" + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;

                                    if (PAnexoSoloTr == 1)
                                        StrSql += "and TblDocumentos.IntTransaccion='" + Transaccion + "'" + Environment.NewLine;
                                    StrSql += "and TblDocumentos.StrTercero='" + Tercero + "'" + Environment.NewLine;
                                    StrSql += "and TblDocumentos.StrLocal='" + StrLocal + "'" + Environment.NewLine;
                                    StrSql += "Order by TblCartera.IntDocumento";
                                    break;
                                }
                        }
                        break;
                    }

                case 1:
                    {
                        switch (Tipo)
                        {
                            case 18:
                                {
                                    StrSql += "SELECT QryCarGrupo.IntTransaccion" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.IntDocumento" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.IntCuota" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.StrGrupo" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.DatFecha" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.DatVencimiento" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.StrLocal as StrLocal" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.IntEdadDoc" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.SaldoAnt as IntValorInicial" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Ingresos as IntValorIngresos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Pagos as IntValorPagos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Saldo as IntValorSaldo" + Environment.NewLine;

                                    StrSql += ",QryCarGrupo.SaldoAnt1 as IntCapitalInicial" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Ingresos1 as IntCapitalIngresos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Pagos1 as IntCapitalPagos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Saldo1 as IntCapitalSaldo" + Environment.NewLine;

                                    StrSql += ",QryCarGrupo.SaldoAnt2 as IntInteresesInicial" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Ingresos2 as IntInteresesIngresos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Pagos2 as IntInteresesPagos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Saldo2 as IntInteresesSaldo" + Environment.NewLine;

                                    StrSql += ",QryCarGrupo.SaldoAnt3 as IntManejoInicial" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Ingresos3 as IntManejoIngresos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Pagos3 as IntManejoPagos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Saldo3 as IntManejoSaldo" + Environment.NewLine;

                                    StrSql += ",TblGrupos.StrDescripcion as GrupoDes" + Environment.NewLine;

                                    StrSql += "From QryCarGrupo" + Environment.NewLine;
                                    StrSql += "Left Join TblGrupos on  QryCarGrupo.StrGrupo = TblGrupos.StrIdGrupo" + Environment.NewLine;
                                    StrSql += "INNER JOIN TblDetallePagos on TblDetallePagos.IntEmpresa = QryCarGrupo.IntEmpresa and TblDetallePagos.IntTransaccion = QryCarGrupo.IntTransaccion And TblDetallePagos.IntDocumento = QryCarGrupo.IntDocumento" + Environment.NewLine;
                                    StrSql += "Where QryCarGrupo.IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                                    StrSql += "and IntAno=" + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
                                    StrSql += "and IntPeriodo=" + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
                                    StrSql += "and QryCarGrupo.StrTercero='" + Tercero + "'" + Environment.NewLine;
                                    StrSql += "and TblDetallePagos.IntTipoRecibo='" + Transaccion + "'" + Environment.NewLine;
                                    StrSql += "and TblDetallePagos.IntRecibo=" + PDocumento + Environment.NewLine;
                                    if (PAnexoSoloTr == 1)
                                        StrSql += "and QryCarGrupo.IntTransaccion='" + Transaccion + "'" + Environment.NewLine;

                                    StrSql += "and StrLocal='" + StrLocal + "'" + Environment.NewLine;
                                    StrSql += "Order by QryCarGrupo.IntDocumento";
                                    break;
                                }
                            default:
                                {
                                    // SQL += "SELECT *" & vbCrLf
                                    StrSql += "SELECT QryCarGrupo.IntTransaccion" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.IntDocumento" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.IntCuota" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.StrGrupo" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.DatFecha" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.DatVencimiento" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.StrLocal as StrLocal" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.IntEdadDoc" + Environment.NewLine;
                                    // SQL += ",QryCarGrupo.IntVrDocumento as IntValorDocumento" & vbCrLf
                                    StrSql += ",QryCarGrupo.SaldoAnt as IntValorInicial" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Ingresos as IntValorIngresos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Pagos as IntValorPagos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Saldo as IntValorSaldo" + Environment.NewLine;

                                    StrSql += ",QryCarGrupo.SaldoAnt1 as IntCapitalInicial" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Ingresos1 as IntCapitalIngresos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Pagos1 as IntCapitalPagos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Saldo1 as IntCapitalSaldo" + Environment.NewLine;

                                    StrSql += ",QryCarGrupo.SaldoAnt2 as IntInteresesInicial" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Ingresos2 as IntInteresesIngresos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Pagos2 as IntInteresesPagos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Saldo2 as IntInteresesSaldo" + Environment.NewLine;

                                    StrSql += ",QryCarGrupo.SaldoAnt3 as IntManejoInicial" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Ingresos3 as IntManejoIngresos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Pagos3 as IntManejoPagos" + Environment.NewLine;
                                    StrSql += ",QryCarGrupo.Saldo3 as IntManejoSaldo" + Environment.NewLine;

                                    StrSql += ",TblGrupos.StrDescripcion as GrupoDes" + Environment.NewLine;

                                    StrSql += "From QryCarGrupo" + Environment.NewLine;
                                    StrSql += "Left Join TblGrupos on  QryCarGrupo.StrGrupo = TblGrupos.StrIdGrupo" + Environment.NewLine;
                                    // SQL += "INNER Join TblTransacciones on  QryCarGrupo.IntEmpresa = TblTransacciones.intEmpresa and QryCarGrupo.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
                                    StrSql += "Where QryCarGrupo.IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                                    StrSql += "and IntAno=" + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
                                    StrSql += "and IntPeriodo=" + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
                                    StrSql += "and StrTercero='" + Tercero + "'" + Environment.NewLine;
                                    if (PAnexoSoloTr == 1)
                                        StrSql += "and IntTransaccion='" + Transaccion + "'" + Environment.NewLine;

                                    StrSql += "and StrLocal='" + StrLocal + "'" + Environment.NewLine;
                                    StrSql += "Order by IntDocumento";
                                    break;
                                }
                        }
                        break;
                    }
                case 2:
                    {
                        StrSql += "SELECT IntForPago as ForPagoCod" + Environment.NewLine;
                        StrSql += ",StrDocRef as  DocRef" + Environment.NewLine;
                        StrSql += ",IntValor as  Valor" + Environment.NewLine;
                        StrSql += ",TblFormasdepago.StrDescripcion as ForPagoDes" + Environment.NewLine;
                        StrSql += ",StrObservaciones as Observaciones" + Environment.NewLine;
                        StrSql += "From TblDocumentosPago	" + Environment.NewLine;
                        StrSql += "inner join TblFormasdepago on tbldocumentospago.intforpago = tblformasdepago.intidformapago" + Environment.NewLine;
                        // SQL += "Left Join TblGrupos on  QryCarGrupo.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
                        // SQL += "INNER Join TblTransacciones on  QryCarGrupo.IntEmpresa = TblTransacciones.intEmpresa and QryCarGrupo.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
                        StrSql += "Where IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                        StrSql += "and IntTransaccion='" + Transaccion + "'" + Environment.NewLine;
                        StrSql += "and IntDocumento=" + PDocumento + Environment.NewLine;
                        break;
                    }
                case 3:
                    {
                        StrSql += "SELECT TblIvas.IntIdIva as Codigo" + Environment.NewLine;
                        StrSql += ",TblIvas.Strdescripcion as Descripcion" + Environment.NewLine;
                        StrSql += ",TblIvas.IntValor  as Porcentaje" + Environment.NewLine;
                        StrSql += ",Sum(TblDetalleDocumentos.IntValorTotal) as Valor" + Environment.NewLine;
                        StrSql += ",Sum(TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento) as SubTotal" + Environment.NewLine;

                        StrSql += ",Sum(TblDetalleDocumentos.IntValorIva) as Iva" + Environment.NewLine;
                        StrSql += "From TblDetalleDocumentos" + Environment.NewLine;
                        StrSql += "inner join TblProductos on TblDetalleDocumentos.StrProducto = TblProductos.Stridproducto" + Environment.NewLine;
                        StrSql += "inner join TblIvas on TblProductos.IntIva = TblIvas.intidiva" + Environment.NewLine;

                        StrSql += "Where IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                        StrSql += "and IntTransaccion='" + Transaccion + "'" + Environment.NewLine;
                        StrSql += "and IntDocumento=" + PDocumento + Environment.NewLine;

                        StrSql += "Group by TblIvas.IntIdIva" + Environment.NewLine;
                        StrSql += ",TblIvas.Strdescripcion" + Environment.NewLine;
                        StrSql += ",TblIvas.IntValor" + Environment.NewLine;
                        break;
                    }
                case 4:
                    {
                        // SQL += "SELECT *" & vbCrLf
                        StrSql += "SELECT TblCuotas.IntTransaccion as Transaccion" + Environment.NewLine;
                        StrSql += ",TblCuotas.IntDocumento as Documento" + Environment.NewLine;
                        StrSql += ",TblCuotas.IntCuota as Cuota" + Environment.NewLine;
                        StrSql += ",TblCuotas.DatVencimiento as Vencimiento" + Environment.NewLine;
                        StrSql += ",TblCuotas.IntPorcentaje as Porcentaje" + Environment.NewLine;
                        StrSql += ",TblCuotas.IntValor as Valor" + Environment.NewLine;
                        StrSql += ",TblDocumentos.DatFecha as Fecha" + Environment.NewLine;
                        StrSql += ",TblDocumentos.IntCuotas as Cuotas" + Environment.NewLine;
                        StrSql += ",TblTerceros.StrIdTercero as TerceroCodigo" + Environment.NewLine;
                        StrSql += ",TblTerceros.StrNombre as TerceroNombre" + Environment.NewLine;
                        StrSql += ",TblTerceros.IntIdentificacion as TerceroCodAuxiliar" + Environment.NewLine;
                        StrSql += ",TblTerceros.StrDireccion as TerceroDireccion" + Environment.NewLine;
                        StrSql += ",TblTerceros.StrTelefono as TerceroTelefono" + Environment.NewLine;
                        StrSql += ",TblCiudades.StrIdCiudad as TerceroCiudad" + Environment.NewLine;
                        StrSql += ",TblCiudades.StrDescripcion as TerceroCiudadDes" + Environment.NewLine;
                        StrSql += ",dbo.MontoEscrito(TblCuotas.IntValor,'" + autenticacion.App_Parametros.UsuarioMoneda + "')  as MontoEscrito" + Environment.NewLine;

                        StrSql += "FROM TblDocumentosCuotas as TblCuotas" + Environment.NewLine;
                        StrSql += "INNER JOIN TblDocumentos on TblCuotas.IntEmpresa = TblDocumentos.IntEmpresa and TblCuotas.IntTransaccion = TblDocumentos.IntTransaccion And TblCuotas.IntDocumento = TblDocumentos.IntDocumento" + Environment.NewLine;
                        StrSql += "INNER JOIN TblTerceros on TblDocumentos.StrTercero = TblTerceros.StrIdTercero" + Environment.NewLine;
                        StrSql += "LEFT JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" + Environment.NewLine;
                        StrSql += "Where TblCuotas.IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                        StrSql += "and TblCuotas.IntTransaccion='" + Transaccion + "'" + Environment.NewLine;
                        StrSql += "and TblCuotas.IntDocumento=" + PDocumento + Environment.NewLine;
                        StrSql += "Order by TblCuotas.IntCuota";
                        break;
                    }
                case 5:
                    {
                        StrSql = "Select TblDescuentoFin.IntEmpresa as Empresa " + Environment.NewLine;
                        StrSql += ",TblDescuentoFin.IntTransaccion as Transaccion " + Environment.NewLine;
                        StrSql += ",TblDescuentoFin.IntDocumento as Documento" + Environment.NewLine;
                        StrSql += ",TblDescuentoFin.DatFeclDescuentoFin as Fecha " + Environment.NewLine;
                        StrSql += ",TblDescuentoFin.IntPorDescuentoFin as DescFin" + Environment.NewLine;
                        StrSql += ",TblDescuentoFin.IntValDescuentoFin as ValorDescFin" + Environment.NewLine;
                        StrSql += ",TblDescuentoFin.StrConceptoPago as Cpto" + Environment.NewLine;
                        StrSql += ",(TblDocumentos.IntNeto-TblDescuentoFin.IntValDescuentoFin) as TotalDescFin" + Environment.NewLine;
                        StrSql += ",TblDocumentos.IntValor1 as Valor1" + Environment.NewLine;
                        StrSql += ",TblDocumentos.IntValor2 as Valor2" + Environment.NewLine;
                        StrSql += ",TblDocumentos.IntValor3 as Valor3" + Environment.NewLine;
                        StrSql += ",TblDocumentos.IntValor4 as Valor4" + Environment.NewLine;
                        StrSql += " From TblDescuentoFin" + Environment.NewLine;
                        StrSql += " Inner Join TblDocumentos on TblDocumentos.IntEmpresa=TblDescuentoFin.IntEmpresa and TblDocumentos.IntTransaccion=TblDescuentoFin.IntTransaccion and TblDocumentos.IntDocumento=TblDescuentoFin.IntDocumento" + Environment.NewLine;
                        StrSql += " Where TblDescuentoFin.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                        StrSql += " And TblDescuentoFin.IntTransaccion  = '" + Transaccion + "'" + Environment.NewLine;
                        StrSql += " And TblDescuentoFin.IntDocumento  = " + PDocumento + Environment.NewLine;
                        StrSql += " Order By TblDescuentoFin.DatFeclDescuentoFin" + Environment.NewLine;
                        break;
                    }
                case 6:
                    {
                        //try
                        //{
                        //	// Si esta entrando desde el diseñador de Formatos, entonces mostramos los campos basicos que debe tener el formato
                        //	/*if (PDocumento == 0)
                        //		return "SELECT 'UNIDAD' AS UNIDAD, 'MES 1' AS [MES 1],'MES 2' AS [MES 2],'MES 3' AS [MES 3],'MES 4' AS [MES 4]";*/

                        //	string SQLWHERE;
                        //	int PeriodosAtras;
                        //	int AnioAtras;
                        //	string strSQLMeses = "";

                        //	short AnioDocumento;
                        //	short PeriodoDocumento;
                        //	DateTime FechaDocumento;

                        //	// Ubico el año del documento que estan consultando
                        //	AnioDocumento = Convert.ToInt16(Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, PDocumento, "IntAno", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql));
                        //	// Ubico el periodo del documento que estan consultando
                        //	PeriodoDocumento = Convert.ToInt16(Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, PDocumento, "IntPeriodo", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql));

                        //	FechaDocumento = Cl_FuncionesBD.GetDocumentoCampoFecha(Transaccion, PDocumento, "DatFecha", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);

                        //	// Si el Documento consultado no tiene periodo, entonces ubico el periodo actual
                        //	if (AnioDocumento == 0)
                        //		AnioDocumento = autenticacion.App_Parametros.UsuarioAnyo;

                        //	if (PeriodoDocumento == 0)
                        //		PeriodoDocumento = autenticacion.App_Parametros.UsuarioPeriodo;

                        //	// 'Validar Periodo actual
                        //	switch (PeriodoDocumento)
                        //	{
                        //		case 1:
                        //			{
                        //				// 'Si es Enero, entonces debo restar un año y comienza desde OCTUBRE
                        //				PeriodosAtras = 10;
                        //				AnioAtras = AnioDocumento - 1;
                        //				break;
                        //			}
                        //		case 2:
                        //			{
                        //				// 'Si es Febrero, entonces debo restar un año y comienza desde NOVIEMBRE
                        //				PeriodosAtras = 11;
                        //				AnioAtras = AnioDocumento - 1;
                        //				break;
                        //			}
                        //		case 3:
                        //			{
                        //				// 'Si es MARZO, entonces debo restar un año y comienza desde DICIEMBRE
                        //				PeriodosAtras = 12;
                        //				AnioAtras = AnioDocumento - 1;
                        //				break;
                        //			}
                        //		default:
                        //			{
                        //				// 'Si es MAYOR A MARZO, entonces el año es el mismo y resto 3 meses
                        //				AnioAtras = AnioDocumento;
                        //				PeriodosAtras = PeriodoDocumento - 3;
                        //				break;
                        //			}
                        //	}

                        //	SQLWHERE = "WHERE       " + Environment.NewLine;
                        //	SQLWHERE += "((TblDocumentos.StrTercero = '" + Cl_VariablesGlobales.TerceroActual + "' ) And (TblDocumentos.IntTransaccion = '" + Transaccion + "'))" + Environment.NewLine;

                        //	SQLWHERE += "AND (((TblDocumentos.IntPeriodo >= " + PeriodosAtras + " ) And (TblDocumentos.IntAno = " + AnioAtras + ")" + Environment.NewLine;


                        //	if (AnioAtras == AnioDocumento)
                        //		SQLWHERE += "AND (TblDocumentos.IntPeriodo <= " + PeriodoDocumento + ")";

                        //	SQLWHERE += " OR (TblDocumentos.IntPeriodo <= " + PeriodoDocumento + ") And (TblDocumentos.IntAno = " + AnioDocumento + "))" + Environment.NewLine;

                        //	if (AnioAtras == AnioDocumento)
                        //		SQLWHERE += "AND (TblDocumentos.IntPeriodo >= " + PeriodosAtras + ")";

                        //	SQLWHERE += ")";


                        //	// 'Variable para la conversión de numero a meses
                        //	strSQLMeses = "When	TblDocumentos.IntPeriodo  = 1 Then 'ENERO'" + Environment.NewLine;
                        //	strSQLMeses += "WHEN	TblDocumentos.IntPeriodo  = 2 THEN 'FEBRERO'" + Environment.NewLine;
                        //	strSQLMeses += "When	TblDocumentos.IntPeriodo  = 3 Then 'MARZO'" + Environment.NewLine;
                        //	strSQLMeses += "WHEN	TblDocumentos.IntPeriodo  = 4 THEN 'ABRIL'" + Environment.NewLine;
                        //	strSQLMeses += "When	TblDocumentos.IntPeriodo  = 5 Then 'MAYO'" + Environment.NewLine;
                        //	strSQLMeses += "WHEN	TblDocumentos.IntPeriodo  = 6 THEN 'JUNIO'" + Environment.NewLine;
                        //	strSQLMeses += "When	TblDocumentos.IntPeriodo  = 7 Then 'JULIO'" + Environment.NewLine;
                        //	strSQLMeses += "WHEN	TblDocumentos.IntPeriodo  = 8 THEN 'AGOSTO'" + Environment.NewLine;
                        //	strSQLMeses += "When	TblDocumentos.IntPeriodo  = 9 Then 'SEPTIEMBRE'" + Environment.NewLine;
                        //	strSQLMeses += "WHEN	TblDocumentos.IntPeriodo  = 10 THEN 'OCTUBRE'" + Environment.NewLine;
                        //	strSQLMeses += "When	TblDocumentos.IntPeriodo  = 11 Then 'NOVIEMBRE'" + Environment.NewLine;
                        //	strSQLMeses += "WHEN	TblDocumentos.IntPeriodo  = 12 THEN 'DICIEMBRE'" + Environment.NewLine;

                        //	// Consulta Inicial para ubicar los meses donde se encuentra información
                        //	StrSql = "DECLARE @CAMPOS As VARCHAR(250)" + Environment.NewLine;
                        //	StrSql += "DECLARE @sql nvarchar(max)" + Environment.NewLine;
                        //	StrSql += "Set @CAMPOS = STUFF(" + Environment.NewLine;
                        //	StrSql += "(" + Environment.NewLine;
                        //	StrSql += "SELECT " + Environment.NewLine;
                        //	StrSql += "    ',' + QUOTENAME(LTRIM(Periodo))" + Environment.NewLine;
                        //	StrSql += "	FROM " + Environment.NewLine;
                        //	StrSql += "(Select DISTINCT TblDocumentos.IntAno,TblDocumentos.IntPeriodo," + Environment.NewLine;
                        //	StrSql += "CASE " + Environment.NewLine;
                        //	StrSql += strSQLMeses + Environment.NewLine;
                        //	StrSql += "End As Periodo" + Environment.NewLine;
                        //	StrSql += "FROM            TblDocumentos INNER JOIN" + Environment.NewLine;
                        //	StrSql += "TblDetalleDocumentos On TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa And TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion And " + Environment.NewLine;
                        //	StrSql += "TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento INNER JOIN" + Environment.NewLine;
                        //	StrSql += "TblProductos On TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto INNER JOIN" + Environment.NewLine;
                        //	StrSql += "TblUnidades On TblProductos.StrUnidad = TblUnidades.StrIdUnidad						" + Environment.NewLine;
                        //	StrSql += SQLWHERE;
                        //	StrSql += "GROUP BY TblDocumentos.IntAno,TblDocumentos.IntPeriodo,TblDocumentos.IntEmpresa, TblDetalleDocumentos.StrUnidad, TblUnidades.StrDescripcion" + Environment.NewLine;
                        //	StrSql += ") As T " + Environment.NewLine;
                        //	StrSql += "ORDER BY IntAno,IntPeriodo" + Environment.NewLine;
                        //	StrSql += "For XML PATH('')" + Environment.NewLine;
                        //	StrSql += "),1 , 1, '');" + Environment.NewLine;
                        //	StrSql += "Select @CAMPOS as Columnas" + Environment.NewLine;

                        //	string Campos;
                        //	DataSet ds1 = new DataSet();
                        //	ds1 = Cl_FuncionesFormatos.GetDataSetAnexo(StrSql);
                        //	// string con los meses donde se encuentra información
                        //	Campos = ds1.Tables(0).Rows(0).Item(0).ToString;

                        //	if (string.IsNullOrEmpty(Campos))
                        //		// Aqui se debe validar si no se generan las columnas dinamicas, entonces debememos retornar un error.
                        //		return "SELECT '' AS UNIDAD, '' AS [MES 1],'' AS [MES 2],'' AS [MES 3],'' AS [MES 4]";

                        //	string TituloRegistro = "";
                        //	string Registros = "";
                        //	// Convertimos a lista los campos donde tenemos información
                        //	var ListaCampos = Campos.Split(",");
                        //	int i = 1;
                        //	// Ubicamos los Meses que deben existir en la consulta sin importar si tenemos datos en ellos
                        //	TituloRegistro = ObtenerTituloReporte(PeriodoDocumento);

                        //	var ListaReal = TituloRegistro.Split(",");
                        //	TituloRegistro = "";
                        //	// 'Recorremos la lista de meses
                        //	foreach (string item in ListaReal)
                        //	{
                        //		TituloRegistro += item.Replace("[", "'").Replace("]", "' AS [MES " + i + "],");
                        //		// 'Si en la lista de meses que debemos mostrar no existe información debemos crear el titulo en la consulta final
                        //		if (ListaCampos.Contains(item))
                        //			Registros += item.Replace("[", "CAST([").Replace("]", "] As VARCHAR(20)),");
                        //		else
                        //			Registros += "'' AS " + item + " ,";


                        //		i = i + 1;
                        //	}

                        //	// Quitamos la ultima coma(,) de la lista de campos y lista de titulos
                        //	TituloRegistro = Strings.Left(TituloRegistro, TituloRegistro.Length - 1);
                        //	Registros = Strings.Left(Registros, Registros.Length - 1);



                        //	// Generamos la consulta definitiva ya con todos los cambios
                        //	StrSql = "SELECT 'Unidad de medida' UNIDAD,  " + TituloRegistro + Environment.NewLine;
                        //	StrSql += "UNION SELECT UPPER (StrDescripcion) StrUnidad,  " + Registros + Environment.NewLine;
                        //	StrSql += "FROM" + Environment.NewLine;
                        //	StrSql += "(" + Environment.NewLine;
                        //	StrSql += "SELECT TblDocumentos.IntEmpresa AS empresa,  " + Environment.NewLine;
                        //	StrSql += "CASE " + Environment.NewLine;
                        //	StrSql += strSQLMeses + Environment.NewLine;
                        //	StrSql += "End As Periodo" + Environment.NewLine;
                        //	StrSql += ",TblUnidades.StrDescripcion, SUM(CAST(TblDetalleDocumentos.IntCantidad AS  decimal(10," + IIf(Cl_VariablesGlobales.DecimalesCantidad > 6, 6, Cl_VariablesGlobales.DecimalesCantidad) + "))) as Total" + Environment.NewLine;
                        //	StrSql += "FROM            TblDocumentos INNER JOIN" + Environment.NewLine;
                        //	StrSql += "TblDetalleDocumentos ON TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa AND TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion AND " + Environment.NewLine;
                        //	StrSql += "TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento INNER JOIN" + Environment.NewLine;
                        //	StrSql += "TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto INNER JOIN" + Environment.NewLine;
                        //	StrSql += "TblUnidades On TblDetalleDocumentos.StrUnidad = TblUnidades.StrIdUnidad " + Environment.NewLine;
                        //	StrSql += SQLWHERE;
                        //	StrSql += "AND TblDocumentos.DatFecha <='" + FechaDocumento + "'" + Environment.NewLine;
                        //	StrSql += "GROUP BY TblDocumentos.IntAno,TblDocumentos.IntPeriodo,TblDocumentos.IntEmpresa, TblUnidades.StrDescripcion" + Environment.NewLine;
                        //	StrSql += ") As Datos" + Environment.NewLine;
                        //	StrSql += "PIVOT" + Environment.NewLine;
                        //	StrSql += "(SUM(Datos.Total) " + Environment.NewLine;
                        //	StrSql += "For Datos.Periodo IN (" + Environment.NewLine;
                        //	StrSql += Campos + Environment.NewLine;
                        //	StrSql += ")" + Environment.NewLine;
                        //	StrSql += ") As Consumo ORDER BY 2 DESC;" + Environment.NewLine;
                        //}
                        //catch (Exception ex)
                        //{
                        //	return "SELECT '' AS UNIDAD, '' AS [MES 1],'' AS [MES 2],'' AS [MES 3],'' AS [MES 4]";
                        //}

                        break;
                    }

                default:
                    {
                        //AMTR Cl_FuncionesForms.MensajeCritico("Anexo no Configurado");
                        break;
                    }
            }

            DataTable dt = new DataTable();
            var CMD = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
            dt = CMD.SelectSqlDataSet(StrSql, "AnexoPago").Tables["AnexoPago"];

            return dt;
        }

        public byte GetProductoCampoByte(string PProducto, string PCampo)
        {
            try
            {
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                string Strsql;
                Strsql = "select " + PCampo + "   from tblproductos ";
                Strsql += " where StrIdProducto = '" + PProducto + "'";

                return Convert.ToByte(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public string GetProductoCampoString(string PProducto, string PCampo)
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Strsql = "select isnull(" + PCampo + ",'') from tblproductos ";
            Strsql += " where StrIdProducto = '" + PProducto + "'";
            try
            {
                return Convert.ToString(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetProductoCampoDecimal(string PProducto, string PCampo)
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Strsql = "select " + PCampo + Environment.NewLine;
            Strsql += "from tblproductos" + Environment.NewLine;
            Strsql += "where StrIdProducto = '" + PProducto + "'" + Environment.NewLine;
            try
            {
                return Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public decimal GetTerceroCampoDecimal(string PTercero, string Pcampo)
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Strsql = "select Isnull(" + Pcampo + ",0)" + Environment.NewLine;
            Strsql += "From tblTerceros where stridTercero = '" + PTercero + "'" + Environment.NewLine;

            try
            {
                return Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public bool GetEmpresaCampoBoolean(string Pcampo, int EmpresaActual)
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Strsql = "SELECT Isnull(" + Pcampo + ",0)" + Environment.NewLine;
            Strsql += "FROM TblEmpresas" + Environment.NewLine;
            Strsql += "Where IntIdEmpresa = " + EmpresaActual + Environment.NewLine;

            try
            {
                return Convert.ToBoolean(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public decimal GetPorcentajeDescuentoAplicar(string PstrTercero, string PVinculado, string PstrProducto, string PstrTansaccion, decimal PPorDescuentoDoc, decimal PPorDescuentoDet, string PBodega = "")
        {
            decimal[] Descuento = new decimal[1];
            byte AplicacionDes;
            decimal IntPorDescuento = 0;
            decimal IntMayor = 0;
            decimal IntSuma = 0;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            try
            {
                AplicacionDes = Cl_FuncionesBD.GetTransaccionCampoByte(PstrTansaccion, "IntDescuentoAplicacion", autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);
                Descuento = HallaPorcentajeDescuentoAplicar(PstrTercero, PVinculado, PstrProducto, PstrTansaccion, PPorDescuentoDoc, PPorDescuentoDet, PBodega);

                int j;
                for (j = 0; j <= Descuento.Length - 1; j++)
                {
                    switch (AplicacionDes)
                    {
                        case 0:
                            {
                                IntPorDescuento = Descuento[j];
                                if (Descuento[j] != 0)
                                    j = Descuento.Length;
                                break;
                            }

                        case 1:
                            {
                                if (Descuento[j] > IntMayor)
                                    IntMayor = Descuento[j];
                                IntPorDescuento = IntMayor;
                                break;
                            }

                        case 2:
                            {
                                IntSuma = IntSuma + Descuento[j];
                                IntPorDescuento = IntSuma;
                                break;
                            }

                        default:
                            {
                                IntPorDescuento = 0;
                                break;
                            }
                    }
                }

                return IntPorDescuento;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal[] HallaPorcentajeDescuentoAplicar(string PstrTercero, string PVinculado, string PstrProducto, string PstrTansaccion, decimal PPorDescuentoDoc, decimal PPorDescuentoDet, string PBodega = "", decimal PListaPrecio = 0)
        {
            byte AplicacionDes = 0;
            byte Prioridad1 = 0;
            byte Prioridad2 = 0;
            byte Prioridad3 = 0;
            int[] Prioridad = new int[0];
            decimal[] Descuento = new decimal[0];
            int Elementos;
            int PlazoDsctoFin = 0;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            try
            {
                short codigo_empresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

                DataTable datos_transacciones = new DataTable();
                datos_transacciones = GetTabla("TblTransacciones", PstrTansaccion);

                if (datos_transacciones.Rows.Count > 0)
                {
                    AplicacionDes = Convert.ToByte(datos_transacciones.Rows[0]["IntDescuentoAplicacion"]);
                    Prioridad1 = Convert.ToByte(datos_transacciones.Rows[0]["IntDescuentoPrioridad1"]);
                    Prioridad2 = Convert.ToByte(datos_transacciones.Rows[0]["IntDescuentoPrioridad2"]);
                    Prioridad3 = Convert.ToByte(datos_transacciones.Rows[0]["IntDescuentoPrioridad3"]);
                    PlazoDsctoFin = Convert.ToByte(datos_transacciones.Rows[0]["IntPlazoDesFinanciero"]);
                }

                Elementos = -1;

                if (Prioridad1 > 0)
                {
                    Elementos = Elementos + 1;
                    var oldPrioridad = Prioridad;
                    Prioridad = new int[Elementos + 1];
                    if (oldPrioridad != null)
                        Array.Copy(oldPrioridad, Prioridad, Math.Min(Elementos + 1, oldPrioridad.Length));
                    Prioridad[Elementos] = Prioridad1;
                }

                if (Prioridad2 > 0)
                {
                    Elementos = Elementos + 1;
                    var oldPrioridad = Prioridad;
                    Prioridad = new int[Elementos + 1];
                    if (oldPrioridad != null)
                        Array.Copy(oldPrioridad, Prioridad, Math.Min(Elementos + 1, oldPrioridad.Length));
                    Prioridad[Elementos] = Prioridad2;
                }

                if (Prioridad3 > 0)
                {
                    Elementos = Elementos + 1;
                    var oldPrioridad = Prioridad;
                    Prioridad = new int[Elementos + 1];
                    if (oldPrioridad != null)
                        Array.Copy(oldPrioridad, Prioridad, Math.Min(Elementos + 1, oldPrioridad.Length));
                    Prioridad[Elementos] = Prioridad3;
                }

                Descuento = new decimal[Elementos + 1];

                int j;

                for (j = 0; j <= Prioridad.Length - 1; j++)
                {
                    switch (Prioridad[j])
                    {
                        case 1:
                            {
                                Descuento[j] = GetOfertaDescuento(PstrProducto, Cl_Fecha.GetFecha(), PstrTercero, PBodega);
                                break;
                            }

                        case 2:
                            {
                                Descuento[j] = GetTerceroProductoCampo(3, PstrTercero, PstrProducto, PVinculado);

                                if (Descuento[j] == 0)
                                {
                                    if ((PlazoDsctoFin == 1))
                                        Descuento[j] = 0;
                                    else
                                        Descuento[j] = GetTerceroCampoDecimal(PstrTercero, "IntDescuento");
                                }
                                break;
                            }

                        case 3:
                            {
                                if (GetEmpresaCampoBoolean("IntDescLista", codigo_empresa))
                                {
                                    if (PListaPrecio == 0)
                                        PListaPrecio = Convert.ToInt32(GetListaPrecioProducto(PBodega, PstrTercero, PstrProducto, PVinculado));

                                    Descuento[j] = Convert.ToDecimal(GetProductoCampoDecimal(PstrProducto, "IntPorDesc" + PListaPrecio));
                                }
                                else
                                    Descuento[j] = Convert.ToDecimal(GetProductoDescuento(PstrProducto, true, true));
                                break;
                            }

                        case 4:
                            {
                                Descuento[j] = PPorDescuentoDoc;
                                break;
                            }

                        case 5:
                            {
                                Descuento[j] = PPorDescuentoDet;
                                break;
                            }

                        default:
                            {
                                Descuento[j] = 0;
                                break;
                            }
                    }
                }

                return Descuento;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
                //return 0;
            }
        }

        public decimal GetOfertaDescuento(string PProducto, DateTime PFecha, string PTercero, string PBodega)
        {
            string Strsql;
            double Descuento;
            string Bodega;
            string Linea;
            string Grupo;
            string Clase;
            string Tipo;
            string Parametro1;
            string TipoTercero;
            Bodega = PBodega;

            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            try
            {
                Linea = GetProductoCampoString(PProducto, "StrLinea");
                Grupo = GetProductoCampoString(PProducto, "StrGrupo");
                Clase = GetProductoCampoString(PProducto, "StrClase");
                Tipo = GetProductoCampoString(PProducto, "StrTipo");
                Parametro1 = GetProductoCampoString(PProducto, "StrPParametro1");
                TipoTercero = Cl_FuncionesBD.GetTerceroCampoString(PTercero, "IntTipoTercero", conexion_sql);

                Strsql = "SELECT IntDescuento" + Environment.NewLine;
                Strsql += "FROM TblPromocion" + Environment.NewLine;
                Strsql += "WHERE '" + PFecha.ToString(Cl_Fecha.formato_fecha_hora_completa) + "' BETWEEN DatFechaI AND DatFechaF" + Environment.NewLine;
                Strsql += "AND (StrProducto = '" + PProducto + "' " + "OR StrProducto = '*')" + Environment.NewLine;
                Strsql += "AND (StrGrupo = '" + Grupo + "' " + "OR StrGrupo = '*')" + Environment.NewLine;
                Strsql += "AND (StrLinea = '" + Linea + "' " + "OR StrLinea = '*')" + Environment.NewLine;
                Strsql += "AND (StrClase = '" + Clase + "' " + "OR StrClase = '*')" + Environment.NewLine;
                Strsql += "AND (StrTipo = '" + Tipo + "' " + "OR StrTipo = '*')" + Environment.NewLine;
                Strsql += "AND (StrPParametro1 = '" + Parametro1 + "' " + "OR StrPParametro1 = '*')" + Environment.NewLine;
                Strsql += "AND (StrTercero = '" + PTercero + "' " + "OR StrTercero = '*')" + Environment.NewLine;
                Strsql += "AND (IntTipoTercero = '" + TipoTercero + "' " + "OR IntTipoTercero = '*')" + Environment.NewLine;
                Strsql += "AND (StrBodega = '" + Bodega + "' " + "OR StrBodega = '*')" + Environment.NewLine;
                Strsql += "Order By StrProducto Desc, StrGrupo Desc, StrLinea Desc" + Environment.NewLine;

                return Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
                //return 0;
            }
        }

        public decimal GetProductoDescuento(string PStrProducto, bool PBGru, bool PBLin)
        {
            string Strsql;
            decimal Descuento;
            string StrGrupo;
            string StrLinea;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Strsql = "select intDescuento" + Environment.NewLine;
            Strsql += "From tblProductos" + Environment.NewLine;
            Strsql += "Where StrIdProducto = '" + PStrProducto + "'" + Environment.NewLine;
            try
            {
                Descuento = Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql));
            }
            catch (Exception ex)
            {
                Descuento = 0;
            }

            if (Descuento == 0)
            {
                if (PBGru)
                {
                    StrGrupo = GetProductoCampoString(PStrProducto, "StrGrupo");
                    Descuento = GetGrupoCampoDecimal(StrGrupo, "IntDescuento");
                }
                if (Descuento == 0)
                {
                    if (PBLin)
                    {
                        StrLinea = GetProductoCampoString(PStrProducto, "StrLinea");
                        Descuento = GetLineaCampoDecimal(StrLinea, "IntDescuento");
                    }
                }
            }

            return Descuento;
        }

        public decimal GetGrupoCampoDecimal(string PCodigo, string PCampo)
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Strsql = "Select " + PCampo + Environment.NewLine;
            Strsql += "From TblGrupos" + Environment.NewLine;
            Strsql += "Where StrIdGrupo = '" + PCodigo + "'" + Environment.NewLine;
            try
            {
                return Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql));
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public decimal GetLineaCampoDecimal(string PStrLinea, string PstrCampo)
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Strsql = "Select " + PstrCampo + Environment.NewLine;
            Strsql += "From TblLineas" + Environment.NewLine;
            Strsql += "Where StrIdLinea = '" + PStrLinea + "'" + Environment.NewLine;

            try
            {
                return Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql));
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public decimal GetLoteCampoDecimal(string Plote, string PProducto, string PCampo)
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Strsql = "select " + PCampo + Environment.NewLine;
            Strsql += "From tblLotes" + Environment.NewLine;
            Strsql += "Where StrLote = '" + Plote + "'" + Environment.NewLine;
            Strsql += "And StrProducto = '" + PProducto + "'" + Environment.NewLine;

            try
            {
                return Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql));
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public decimal GetProductoDescuentoMaximo(string PstrTansaccion, string PStrProducto, string PStrLote)
        {
            decimal DescuentoMax = 0;
            string StrGrupo;
            string StrLinea;
            int i = 0;
            byte Prioridad1 = 0;
            byte Prioridad2 = 0;
            byte Prioridad3 = 0;
            byte Prioridad4 = 0;
            int[] Prioridad = new int[0];
            int Elementos;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
            short codigo_empresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

            try
            {
                DataTable datos_transacciones = new DataTable();
                datos_transacciones = GetTabla("TblTransacciones", PstrTansaccion);

                if (datos_transacciones.Rows.Count > 0)
                {
                    Prioridad1 = Convert.ToByte(datos_transacciones.Rows[0]["IntDescMaxPrioridad1"]);
                    Prioridad2 = Convert.ToByte(datos_transacciones.Rows[0]["IntDescMaxPrioridad2"]);
                    Prioridad3 = Convert.ToByte(datos_transacciones.Rows[0]["IntDescMaxPrioridad3"]);
                    Prioridad4 = Convert.ToByte(datos_transacciones.Rows[0]["IntDescMaxPrioridad4"]);
                }

                Elementos = -1;

                if (Prioridad1 > 0)
                {
                    Elementos = Elementos + 1;
                    var oldPrioridad = Prioridad;
                    Prioridad = new int[Elementos + 1];
                    if (oldPrioridad != null)
                        Array.Copy(oldPrioridad, Prioridad, Math.Min(Elementos + 1, oldPrioridad.Length));
                    Prioridad[Elementos] = Prioridad1;
                }

                if (Prioridad2 > 0)
                {
                    Elementos = Elementos + 1;
                    var oldPrioridad = Prioridad;
                    Prioridad = new int[Elementos + 1];
                    if (oldPrioridad != null)
                        Array.Copy(oldPrioridad, Prioridad, Math.Min(Elementos + 1, oldPrioridad.Length));
                    Prioridad[Elementos] = Prioridad2;
                }

                if (Prioridad3 > 0)
                {
                    Elementos = Elementos + 1;
                    var oldPrioridad = Prioridad;
                    Prioridad = new int[Elementos + 1];
                    if (oldPrioridad != null)
                        Array.Copy(oldPrioridad, Prioridad, Math.Min(Elementos + 1, oldPrioridad.Length));
                    Prioridad[Elementos] = Prioridad3;
                }

                if (Prioridad4 > 0)
                {
                    Elementos = Elementos + 1;
                    var oldPrioridad = Prioridad;
                    Prioridad = new int[Elementos + 1];
                    if (oldPrioridad != null)
                        Array.Copy(oldPrioridad, Prioridad, Math.Min(Elementos + 1, oldPrioridad.Length));
                    Prioridad[Elementos] = Prioridad4;
                }

                for (i = 0; i <= Prioridad.Length - 1; i++)
                {
                    switch (Prioridad[i])
                    {
                        case 1:
                            {
                                DescuentoMax = GetLoteCampoDecimal(PStrLote, PStrProducto, "intDescuentoMax");
                                if (DescuentoMax > 0)
                                    return DescuentoMax;
                                break;
                            }

                        case 2:
                            {
                                StrLinea = GetProductoCampoString(PStrProducto, "StrLinea");
                                DescuentoMax = GetLineaCampoDecimal(StrLinea, "intDescuentoMax");
                                if (DescuentoMax > 0)
                                    return DescuentoMax;
                                break;
                            }

                        case 3:
                            {
                                StrGrupo = GetProductoCampoString(PStrProducto, "StrGrupo");
                                DescuentoMax = GetGrupoCampoDecimal(StrGrupo, "IntDescuentoMax");
                                if (DescuentoMax > 0)
                                    return DescuentoMax;
                                break;
                            }

                        case 4:
                            {
                                DescuentoMax = GetProductoCampoDecimal(PStrProducto, "IntDescuentoMax");
                                if (DescuentoMax > 0)
                                    return DescuentoMax;
                                break;
                            }

                        default:
                            {
                                DescuentoMax = 0;
                                return DescuentoMax;
                            }
                    }
                }
                return DescuentoMax;

            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public DataTable GetTabla(string PTabla, string PCodigo, int PDocumento = 0)
        {
            DataTable Dt = new DataTable();
            string Strsql = "";
            string[] CClave = new string[1];
            string Val = "";

            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;
            int MesActual = autenticacion.App_Parametros.UsuarioPeriodo;

            switch (PTabla)
            {
                case "TblDocumentos":
                case "TblFacturaE":
                    {
                        Strsql = "Select * " + Environment.NewLine;
                        Strsql += " FROM " + PTabla + Environment.NewLine;
                        Strsql += "Where IntTransaccion= '" + PCodigo + "'" + Environment.NewLine;
                        Strsql += "And IntEmpresa =" + EmpresaActual + Environment.NewLine;
                        Strsql += "And IntDocumento =" + PDocumento + Environment.NewLine;
                        break;
                    }

                case "TblDocPagos":
                    {
                        Strsql = "Select * " + Environment.NewLine;
                        Strsql += " FROM " + PTabla + Environment.NewLine;
                        Strsql += "Where IntTipoRecibo= '" + PCodigo + "'" + Environment.NewLine;
                        Strsql += "And IntEmpresa =" + EmpresaActual + Environment.NewLine;
                        Strsql += "And IntRecibo =" + PDocumento + Environment.NewLine;
                        break;
                    }

                case "TblDocumentosAnexos":
                    {
                        Strsql = "Select * " + Environment.NewLine;
                        Strsql += " FROM " + PTabla + Environment.NewLine;
                        Strsql += "Where  IntEmpresa =" + EmpresaActual + Environment.NewLine;
                        Strsql += "And IntTransaccion = '" + PCodigo + "'" + Environment.NewLine;
                        Strsql += "And IntDocumento =" + PDocumento + Environment.NewLine;
                        break;
                    }

                case "TblParametrosContabilidadAdm":
                    {
                        Strsql = "Select * " + Environment.NewLine;
                        Strsql += " FROM " + PTabla + Environment.NewLine;
                        Strsql += "Where  IntEmpresa =" + EmpresaActual + Environment.NewLine;
                        Strsql += "And IntTransaccion = '" + PCodigo + "'" + Environment.NewLine;
                        break;
                    }

                case "TblNominaDian":
                    {
                        Strsql = "Select * " + Environment.NewLine;
                        Strsql += " FROM " + PTabla + Environment.NewLine;
                        Strsql += "Where  IntEmpresa =" + EmpresaActual + Environment.NewLine;
                        Strsql += "And IntAno = " + AgnoActual + Environment.NewLine;
                        Strsql += "And IntMes = " + MesActual + Environment.NewLine;
                        // se quita ya que cuando no hay saldo de documentos no se tiene este dato
                        // Strsql += "And IdSeguridad = '" & PCodigo & "'" & vbCrLf
                        Strsql += "And StrDocumento =" + PDocumento + Environment.NewLine;
                        break;
                    }

                case "TblNominaDianActuliza":
                    {
                        Strsql = "Select * " + Environment.NewLine;
                        Strsql += " FROM  TblNominaDian " + Environment.NewLine;
                        Strsql += "Where  IntEmpresa =" + EmpresaActual + Environment.NewLine;
                        Strsql += "And IntAno = " + AgnoActual + Environment.NewLine;
                        Strsql += "And IntMes = " + MesActual + Environment.NewLine;
                        // se quita ya que cuando no hay saldo de documentos no se tiene este dato
                        Strsql += "And IdSeguridad = '" + PCodigo + "'" + Environment.NewLine;
                        break;
                    }

                case "TblEmpleadosContratos":
                    {
                        Strsql = "Select * " + Environment.NewLine;
                        Strsql += " FROM " + PTabla + Environment.NewLine;
                        Strsql += "Where StrEmpleado = '" + PCodigo + "'" + Environment.NewLine;
                        Strsql += "And IntContrato =" + PDocumento + Environment.NewLine;
                        break;
                    }

                case "TblExtensionesDian":
                    {
                        Strsql = "Select " + Environment.NewLine;
                        Strsql += "IntId as Id" + Environment.NewLine;
                        Strsql += ",IntEmpresa as Empresa" + Environment.NewLine;
                        Strsql += ", IntTransaccion as Transaccion" + Environment.NewLine;
                        Strsql += ", IntDocumento as Documento" + Environment.NewLine;
                        Strsql += ", StrCampo1" + Environment.NewLine;
                        Strsql += ", StrCampo2" + Environment.NewLine;
                        Strsql += ", StrCampo3" + Environment.NewLine;
                        Strsql += ", StrCampo4" + Environment.NewLine;
                        Strsql += ", StrCampo5" + Environment.NewLine;
                        Strsql += ", StrCampo6" + Environment.NewLine;
                        Strsql += ", StrCampo7" + Environment.NewLine;
                        Strsql += ", StrCampo8" + Environment.NewLine;
                        Strsql += ", StrCampo9" + Environment.NewLine;
                        Strsql += ", StrCampo10" + Environment.NewLine;
                        Strsql += ", StrCampo11" + Environment.NewLine;
                        Strsql += ", StrCampo12" + Environment.NewLine;
                        Strsql += ", StrCampo13" + Environment.NewLine;
                        Strsql += ", StrCampo14" + Environment.NewLine;
                        Strsql += ", StrCampo15" + Environment.NewLine;
                        Strsql += ", StrCampo18" + Environment.NewLine;
                        Strsql += ", StrCampo19" + Environment.NewLine;
                        Strsql += ", StrCampo20" + Environment.NewLine;
                        Strsql += ", StrCampo21" + Environment.NewLine;
                        Strsql += ", StrCampo16" + Environment.NewLine;
                        Strsql += ", StrCampo17" + Environment.NewLine;
                        Strsql += "FROM  TblExtensionesDian" + Environment.NewLine;

                        Strsql += " Where IntEmpresa = " + EmpresaActual;
                        Strsql += " And IntTransaccion  = '" + PCodigo + "'";
                        Strsql += " And IntDocumento  = " + PDocumento;
                        Strsql += " Order By IntId " + Environment.NewLine;
                        break;
                    }

                case "TblParametrosContraseña":
                    {
                        Strsql = "Select * " + Environment.NewLine;
                        Strsql += "FROM TblParametrosContraseña" + Environment.NewLine;
                        break;
                    }

                case "TblPlanContable":
                    {
                        if (PCodigo == "1")
                        {
                            Strsql = "Select * " + Environment.NewLine;
                            Strsql += " FROM TblPlanContablePCGA" + Environment.NewLine;
                            Strsql += "Where  IntEmpresa =" + EmpresaActual + Environment.NewLine;
                        }
                        else
                        {
                            Strsql = "Select * " + Environment.NewLine;
                            Strsql += " FROM TblPlanContableNIIF" + Environment.NewLine;
                            Strsql += "Where  IntEmpresa =" + EmpresaActual + Environment.NewLine;
                        }

                        break;
                    }

                case "TblCalendarioAdm":
                    {
                        //Calendario actual del usuario autenticado
                        Strsql = "Select *" + Environment.NewLine;
                        Strsql += "FROM TblCalendarioAdm" + Environment.NewLine;
                        Strsql += "Where IntAno = " + AgnoActual + Environment.NewLine;
                        Strsql += "And IntPeriodo = " + PeriodoActual + Environment.NewLine;
                        break;
                    }

                case "TblCalendarioNom":
                    {
                        //Calendario actual del usuario autenticado
                        Strsql = "Select *" + Environment.NewLine;
                        Strsql += "FROM TblCalendarioNom" + Environment.NewLine;
                        Strsql += "Where IntEmpresa =" + EmpresaActual + Environment.NewLine;
                        Strsql += "And IntAno = " + AgnoActual + Environment.NewLine;
                        Strsql += "And IntPeriodo = " + PeriodoActual + Environment.NewLine;
                        break;
                    }

                default:
                    {
                        Cl_FuncionesErp ctrl_funciones = new Cl_FuncionesErp(autenticacion);

                        string vacio = "";
                        int cero = 0;
                        ctrl_funciones.TablaCampo(ref PTabla, ref CClave, ref Val, ref vacio, ref cero);

                        Strsql = "Select * " + Environment.NewLine;
                        Strsql += " FROM " + PTabla + Environment.NewLine;
                        Strsql += "Where " + CClave[0] + "= '" + PCodigo + "'" + Environment.NewLine;
                        break;
                    }
            }

            switch (PTabla)
            {
                case "TblTransacciones":
                    {
                        Strsql += "And IntEmpresa =" + EmpresaActual + Environment.NewLine;
                        break;
                    }
            }

            Cl_EjecutarSQL cmd = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
            Dt = cmd.SelectSqlDataSet(Strsql, "TB1", true).Tables["TB1"];

            return Dt;
        }

        public int GetTerceroCampoInteger(string PTercero, string Pcampo)
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Strsql = "select isnull(" + Pcampo + ",0) from tblTerceros where stridTercero = '" + PTercero + "'";
            try
            {
                return Convert.ToInt32(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
                //return 0;
            }
        }

        public int GetRetencionIcaSucursalCampoInteger(string PStrRetencion, string PStrSucursal, string PCampo)
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Strsql = "select " + PCampo + Environment.NewLine;
            Strsql += "From TblRetencionIca" + Environment.NewLine;
            Strsql += "Where StrActividadEco = '" + PStrRetencion + "'" + Environment.NewLine;
            Strsql += "And StrSucursal = '" + PStrSucursal + "'" + Environment.NewLine;
            try
            {
                return Convert.ToInt32(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
                //return 0;
            }
        }

        public decimal GetRetencionIcaSucursalCampoDouble(string PStrRetencion, string PStrSucursal, string PCampo)
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Strsql = "select " + PCampo + Environment.NewLine;
            Strsql += "From TblRetencionIca" + Environment.NewLine;
            Strsql += "Where StrActividadEco = '" + PStrRetencion + "'" + Environment.NewLine;
            Strsql += "And StrSucursal = '" + PStrSucursal + "'" + Environment.NewLine;
            try
            {
                return Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
                //return 0;
            }
        }

        /// <summary>
        /// Retorna el tipocartera del documento
        /// </summary>
        /// <param name="PTransaccion">codigo de la trasnccion</param>
        /// <param name="PDocumento">Numero de documento</param>
        /// <returns></returns>
        public string GetCarteraTipoCartera(string PTransaccion, long PDocumento)
        {
            string StrSql;
            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            StrSql = "SELECT COALESCE((SELECT TOP(1) StrTipoCartera\r\n";
            StrSql += "FROM QryCartera AS TBLCARTERA\r\n";
            StrSql += "WHERE IntEmpresa = " + EmpresaActual + "\r\n";
            StrSql += "AND IntAno = " + AgnoActual + "\r\n";
            StrSql += "AND IntPeriodo = " + PeriodoActual + "\r\n";
            StrSql += "aND IntTransaccion = '" + PTransaccion + "'\r\n";
            StrSql += "AND IntDocumento = " + PDocumento + "\r\n";
            StrSql += " And IntSaldoF <> 0), 0) AS StrTipoCartera\r\n";

            try
            {
                return Convert.ToString(Cl_FuncionesBD.RetornaSql(StrSql, conexion_sql));
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public string GetCajaTurno(string caja)
        {
            string StrSql;

            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            StrSql = "Select Intturno from TblCajas" + Environment.NewLine;
            StrSql += "WHERE StrIdCaja = '" + caja + "'" + Environment.NewLine;

            return Convert.ToString(Cl_FuncionesBD.RetornaSql(StrSql, conexion_sql));
        }
        #endregion

        #region Crear
        public void CreaPresentacion(string PstrProducto, string PstrUnidad, bool PModifica)
        {
            try
            {
                string Strsql;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(
                    autenticacion.BD_Servidor,
                    autenticacion.BD_Nombre,
                    1,
                    autenticacion.BD_Usuario,
                    autenticacion.BD_Clave,
                    1,
                    autenticacion.App_Usuario);

                Strsql = "INSERT INTO TblPresentacion ( StrProducto, StrUnidad, IntCantidad )" + Environment.NewLine;
                Strsql += "SELECT '" +
                    PstrProducto +
                    "' AS Expr1, '" +
                    PstrUnidad +
                    "' AS Expr2, 1 AS Expr3" +
                    Environment.NewLine;
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                if (PModifica)
                {
                    Strsql = "Update TblPresentacion set intcantidad = 1" + Environment.NewLine;
                    Strsql += "WHERE TblPresentacion.StrProducto = '" + PstrProducto + "'" + Environment.NewLine;
                    Strsql += "AND TblPresentacion.StrUnidad = '" + PstrUnidad + "'" + Environment.NewLine;
                    Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public void CreaCategorias(string PstrProducto)
        {
            try
            {
                string Strsql;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                Strsql = "INSERT INTO TblProductosXCategoria (StrProducto, StrCategoria, IntValor)" + Environment.NewLine;
                Strsql += "SELECT '" + PstrProducto + "', StrIdCategoria, 0 FROM TblCategoriasProd" + Environment.NewLine;
                Strsql += "WHERE StrIdCategoria NOT IN (SELECT StrCategoria FROM TblProductosXCategoria WHERE StrProducto = '" + PstrProducto + "')" + Environment.NewLine;

                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public void CreaImagenProducto(string PstrProducto)
        {
            try
            {
                string Strsql;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

                Strsql = "INSERT INTO TblImagenes(IntEmpresa, StrTabla, StrIdCodigo, StrDescripcion, IntOrden, Imagen, StrArchivo)";
                Strsql += " SELECT " + EmpresaActual + ", 'TblProductos', '" + PstrProducto + "', 'Encabezado', 0, NULL, ''";

                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public void CreaLote(string PstrProducto)
        {
            try
            {
                string Strsql;
                int IntCostoxLote = context.TblEmpresas.Where(x => x.IntIdEmpresa == autenticacion.App_Parametros.UsuarioCodigoEmpresa).Select(x => x.IntCostoLote).FirstOrDefault();

                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                Strsql = "Insert into TblLotes(StrProducto,StrLote,StrTalla,StrColor)";
                Strsql = Strsql + " Select '" + PstrProducto + "','0','0','0'";
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                if (IntCostoxLote == 1)
                {
                    Strsql = "Insert into TblLotes(StrProducto,StrLote,StrTalla,StrColor)" + Environment.NewLine;
                    Strsql += "Select StrProducto,StrLote,'0','0' " + Environment.NewLine;
                    Strsql += "From TblLotes " + Environment.NewLine;
                    Strsql += "Where   StrProducto+StrLote Not In (Select StrProducto+StrLote from TblLotes where  StrTalla = '0' and StrColor ='0' ) " + Environment.NewLine;
                    Strsql += "group by StrProducto,StrLote " + Environment.NewLine;
                    Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public void CrearQryBd(bool PTodos)
        {
            try
            {

                ObjAutenticacion auth = new ObjAutenticacion();
                auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
                auth.bd_servidor = autenticacion.BD_Servidor;
                auth.bd_nombre = autenticacion.BD_Nombre;
                auth.bd_usuario = autenticacion.BD_Usuario;
                auth.bd_clave = autenticacion.BD_Clave;
                auth.app_codigo = autenticacion.App_Codigo;
                auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
                auth.app_usuario = autenticacion.App_Usuario;
                auth.modo_control_serial = 0;

                Cl_Version.EstablecerConfiguracionRegional();

                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

                TblEmpresas info_empresa = context.TblEmpresas.Where(x => x.IntIdEmpresa == EmpresaActual).FirstOrDefault();
                bool BitEdadXFDoc = info_empresa.BitEdadXFDoc.Value;
                int DiasBloqueo = info_empresa.IntDiasBloqueoCartera;
                short BloqueoDiasXDependencia = info_empresa.IntDiasXDependencia ?? 0;
                int IntCalculaCartera = info_empresa.IntCalculaCartera;
                int IntTipoCartera = info_empresa.IntTipoCartera;
                int IntFormaCarteraCXP = info_empresa.IntFormaCarteraCXP;

                if (PTodos)
                {
                    //PENDIENTES OTROS QRYS
                }

                GestionVistas.QryCarteraIng(auth, IntCalculaCartera, IntFormaCarteraCXP, EmpresaActual, IntTipoCartera);
                GestionVistas.QryCarteraPag(auth, IntCalculaCartera);
                GestionVistas.QryCarteraDet(auth, EmpresaActual);
                GestionVistas.QryCarteraEdad(auth, DateTime.Now);
                GestionVistas.QryCartera(auth, BitEdadXFDoc, DiasBloqueo, BloqueoDiasXDependencia);
                GestionVistas.QryCarGrupo(auth);
                GestionVistas.QrySaldosInvCosto(auth);
                GestionVistas.QrySaldosInv(auth);
                
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);

            }
        }

        public void GrabaPagoxFormaPago(TblDocumentos obj_documento, string PstrTransaccion, long PintDocumento, string PstrTercero, DateTime datFecha, string Pstrvendedor, string caja, TblTransacciones obj_transaccion, string tr_auxiliar, string doc_ref, int ManejaTipoCartera, short grupo_Fpago, string tercero_aux, int operacion, TblDocumentosPago obj_pago, TblDocumentosPago objetoBD)
        {
            try
            {
                string Strsql;
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
                int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;
                int IntNaturaleza = 1;

                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                // Formas de pago que no mueven el banco
                List<int> FormasPagoSinBanco = new List<int> { 5, 10, 11 };

                if (FormasPagoSinBanco.Contains(grupo_Fpago))
                {
                    // Se elimina la forma de pago del documento de pago en caso de que existiera
                    if (objetoBD != null)
                    {
                        Strsql = "DELETE FROM TblForPagos" + Environment.NewLine;
                        Strsql += "WHERE IntEmpresa = " + EmpresaActual + Environment.NewLine;
                        Strsql += "AND IntTipoRecibo = '" + objetoBD.IntTransaccion + "'" + Environment.NewLine;
                        Strsql += "AND IntRecibo = " + objetoBD.IntDocumento + Environment.NewLine;
                        Strsql += "AND IntForPago = '" + objetoBD.IntForPago + "'" + Environment.NewLine;
                        Strsql += "AND StrDocumento = '" + objetoBD.StrDocref + "'" + Environment.NewLine;

                        Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
                    }

                    return;
                }

                //Qry para validar si existe un documento de pago para este documento
                Strsql = "SELECT IntPago FROM TblDocPagos" + Environment.NewLine;
                Strsql += "Where Intempresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "And inttiporecibo = '" + obj_documento.IntTransaccion + "'" + Environment.NewLine;
                Strsql += "And intrecibo = " + obj_documento.IntDocumento + Environment.NewLine;

                var DocPago = Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql);

                //Si se va a eliminar y el documento de pago no existe se sale del metodo
                if (operacion == 3 && DocPago == null)
                {
                    return;
                }

                //Si no existe el documento de pago se crea
                if (DocPago == null)
                {
                    Strsql = "INSERT INTO TblDocPagos ( IntEmpresa, intTipoRecibo, IntRecibo, DatFecha,Datfechapago, StrTercero, IntAno, IntPeriodo,StrVendedor ) ";
                    Strsql += "Select " + EmpresaActual;
                    Strsql += ",'" + obj_documento.IntTransaccion + "'";
                    Strsql += "," + obj_documento.IntDocumento;
                    Strsql += ",'" + datFecha.ToString("yyyy-MM-dd") + "'";
                    Strsql += ",'" + datFecha.ToString("yyyy-MM-dd") + "'";
                    Strsql += ",'" + obj_documento.StrTercero + "'";
                    Strsql += "," + AgnoActual;
                    Strsql += "," + PeriodoActual;
                    Strsql += ",'" + Pstrvendedor + "'";

                    Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
                }

                //Cuando la tr maneja este parametro se cambia la naturaleza para que quede como un credito.
                if (obj_transaccion.IntRevCartera == 1)
                {
                    IntNaturaleza = 2;
                }

                decimal cambio = 0;
                if (grupo_Fpago == 1)
                {
                    var valorPagado = Convert.ToDecimal(GetSqlTotalDetallePagoDocumentoPos(PstrTransaccion, Convert.ToInt32(PintDocumento), false, 0));

                    cambio = valorPagado - obj_documento.IntTotal;
                }

                //Cuando se va a actualizar se valida si existe el registro para esta forma de pago, si no, se cambia la operación para insertarlo
                if (operacion == 2)
                {
                    Strsql = "SELECT Count(IntForPago) FROM TblForPagos" + Environment.NewLine;
                    Strsql += "WHERE IntEmpresa = " + EmpresaActual + Environment.NewLine;
                    Strsql += "AND IntTipoRecibo = '" + objetoBD.IntTransaccion + "'" + Environment.NewLine;
                    Strsql += "AND IntRecibo = " + objetoBD.IntDocumento + Environment.NewLine;
                    Strsql += "AND IntForPago = '" + objetoBD.IntForPago + "'" + Environment.NewLine;
                    Strsql += "AND StrDocumento = '" + objetoBD.StrDocref + "'" + Environment.NewLine;

                    var Registro = 0;
                    try
                    {
                        Registro = Convert.ToInt32(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));
                    }
                    catch (Exception)
                    {
                    }

                    if (Registro == 0)
                    {
                        operacion = 1;
                    }
                }

                //Se valida la operación a realizar 
                switch (operacion)
                {
                    case 1:
                        //Inserta un registro en TblForPagos
                        Strsql = "SELECT MAX(IntRegistro) FROM TblForPagos" + Environment.NewLine;
                        Strsql += "WHERE IntEmpresa = " + EmpresaActual + Environment.NewLine;
                        Strsql += "AND IntTipoRecibo = '" + PstrTransaccion + "'" + Environment.NewLine;
                        Strsql += "AND IntRecibo = " + PintDocumento + Environment.NewLine;

                        var numRegistro = 0;
                        try
                        {
                            numRegistro = Convert.ToInt32(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));
                        }
                        catch (Exception)
                        {
                        }

                        numRegistro += 1;

                        string StrSql1 = "Insert Into TblForPagos(IntEmpresa,IntTipoRecibo,IntRecibo,IntRegistro,IntForPago,StrBanco,StrDocumento,IntValor,IntNaturaleza,Intturno,StrCaja)" + Environment.NewLine;
                        StrSql1 += "Select " + EmpresaActual + Environment.NewLine;
                        StrSql1 += ",'" + PstrTransaccion + "'" + Environment.NewLine;
                        StrSql1 += "," + PintDocumento + Environment.NewLine;
                        StrSql1 += "," + numRegistro + Environment.NewLine;
                        StrSql1 += "," + obj_pago.IntForPago + Environment.NewLine;
                        StrSql1 += ",'" + obj_pago.StrBanco + "'" + Environment.NewLine;
                        StrSql1 += ",'" + obj_pago.StrDocref + "'" + Environment.NewLine;

                        if (grupo_Fpago == 1 && cambio > 0)
                        {
                            decimal valor = obj_pago.IntValor;
                            StrSql1 += "," + (Convert.ToDouble((valor - cambio))).ToString(CultureInfo.InvariantCulture) + Environment.NewLine;
                        }
                        else
                        {
                            StrSql1 += "," + (obj_pago.IntValor).ToString(CultureInfo.InvariantCulture) + Environment.NewLine;
                        }

                        StrSql1 += ", " + IntNaturaleza + Environment.NewLine;
                        StrSql1 += ",'0'" + Environment.NewLine;
                        StrSql1 += ",'" + caja + "'" + Environment.NewLine;

                        Cl_Funciones.EjecutaInstruccion(StrSql1, 1, conexion_sql);
                        break;

                    case 2:
                        //Actualiza un registro en TblForPagos
                        Strsql = "UPDATE TblForPagos" + Environment.NewLine;
                        Strsql += "SET IntForPago = '" + obj_pago.IntForPago + "'" + Environment.NewLine;
                        Strsql += ", StrBanco = '" + obj_pago.StrBanco + "'" + Environment.NewLine;
                        Strsql += ", StrDocumento = '" + obj_pago.StrDocref + "'" + Environment.NewLine;

                        if (grupo_Fpago == 1 && cambio > 0)
                        {

                            decimal valor = obj_pago.IntValor;
                            Strsql += ", IntValor = " + (Convert.ToDouble((valor - cambio))).ToString(CultureInfo.InvariantCulture) + Environment.NewLine;
                        }
                        else
                        {
                            Strsql += ", IntValor = " + (obj_pago.IntValor).ToString(CultureInfo.InvariantCulture) + Environment.NewLine;
                        }
                        Strsql += "WHERE IntEmpresa = " + EmpresaActual + Environment.NewLine;
                        Strsql += "AND IntTipoRecibo = '" + objetoBD.IntTransaccion + "'" + Environment.NewLine;
                        Strsql += "AND IntRecibo = " + objetoBD.IntDocumento + Environment.NewLine;
                        Strsql += "AND IntForPago = '" + objetoBD.IntForPago + "'" + Environment.NewLine;
                        Strsql += "AND StrDocumento = '" + objetoBD.StrDocref + "'" + Environment.NewLine;

                        Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
                        break;

                    case 3:
                        //Elimina un registro en TblForPagos
                        Strsql = "DELETE FROM TblForPagos" + Environment.NewLine;
                        Strsql += "WHERE IntEmpresa = " + EmpresaActual + Environment.NewLine;
                        Strsql += "AND IntTipoRecibo = '" + obj_pago.IntTransaccion + "'" + Environment.NewLine;
                        Strsql += "AND IntRecibo = " + obj_pago.IntDocumento + Environment.NewLine;
                        Strsql += "AND IntForPago = '" + obj_pago.IntForPago + "'" + Environment.NewLine;
                        Strsql += "AND StrDocumento = '" + obj_pago.StrDocref + "'" + Environment.NewLine;

                        Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
                        break;

                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        #endregion


        #region Actualizar

        public string ActivarDocumento(int TipoTransaccion, string Transaccion, long DocumentoIni, long DocumentoFin)
        {
            string Strsql = string.Empty;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

            switch (TipoTransaccion)
            {
                case 1:
                case 3:
                    {
                        Strsql = "Update TblDocumentos" + Environment.NewLine;
                        Strsql += "set Impresiones = 0" + Environment.NewLine;
                        Strsql += ", IntActivacion = IntActivacion+1" + Environment.NewLine;
                        Strsql += "Where IntEmpresa = " + EmpresaActual + Environment.NewLine;
                        Strsql += "And IntTransaccion = '" + Transaccion + "'" + Environment.NewLine;
                        Strsql += "And IntDocumento >= " + DocumentoIni + Environment.NewLine;
                        Strsql += "And IntDocumento <= " + DocumentoFin + Environment.NewLine;
                        break;
                    }

                case 2:
                    {
                        Strsql = "Update TblDocPagos" + Environment.NewLine;
                        Strsql += "set Impresiones = 0" + Environment.NewLine;
                        Strsql += ", IntActivacion = IntActivacion+1" + Environment.NewLine;
                        Strsql += "Where IntEmpresa = " + EmpresaActual + Environment.NewLine;
                        Strsql += "And IntTipoRecibo = '" + Transaccion + "'" + Environment.NewLine;
                        Strsql += "And IntRecibo >= " + DocumentoIni + Environment.NewLine;
                        Strsql += "And IntRecibo <= " + DocumentoFin + Environment.NewLine;
                        break;
                    }
            }

            return Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
        }

        public void ActualizaDocumentoCampoString(string PstrTransaccion, long PintDocumento, string Campo, string PValor)
        {
            try
            {
                string Strsql;

                Strsql = "/*Se Inahiblitan todos los trigger de la tabla*/";
                Strsql += "ALTER TABLE TblDocumentos DISABLE TRIGGER ALL;";

                Strsql += "Update TblDocumentos" + Environment.NewLine;
                Strsql += "Set " + Campo + " = '" + PValor + "'" + Environment.NewLine;
                Strsql += "Where IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                Strsql += "And IntTransaccion = '" + PstrTransaccion + "'" + Environment.NewLine;
                Strsql += "And IntDocumento = " + PintDocumento + Environment.NewLine;

                Strsql += "/*Se Deshabilitan todos los trigger de la tabla*/";
                Strsql += "ALTER TABLE TblDocumentos ENABLE TRIGGER ALL;";

                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public void ActualizaFacturaECampo(string PstrTransaccion, long PintDocumento, string Campo, string PValor)
        {
            try
            {
                string Strsql;

                Strsql = "/*Se Inahiblitan todos los trigger de la tabla*/";
                Strsql += "ALTER TABLE TblFacturaE DISABLE TRIGGER ALL;";

                Strsql += "Update TblFacturaE" + Environment.NewLine;
                Strsql += "Set " + Campo + " = '" + PValor + "'" + Environment.NewLine;
                Strsql += "Where IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                Strsql += "And IntTransaccion = '" + PstrTransaccion + "'" + Environment.NewLine;
                Strsql += "And IntDocumento = " + PintDocumento + Environment.NewLine;

                Strsql += "/*Se Deshabilitan todos los trigger de la tabla*/";
                Strsql += "ALTER TABLE TblFacturaE ENABLE TRIGGER ALL;";

                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        #endregion


        #region Importar

        public void ImportarMovimientoHappgi(string ruta_archivo, int tipo_archivo, ref string Mensaje)
        {
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;
            int IdAplicativo = autenticacion.App_Codigo;

            try
            {
                if (GetEstadoAplicacion(true, AgnoActual, PeriodoActual, IdAplicativo))
                {
                    //ImportarDocumentos(); //SE DEBE CREAR METODO CUANDO SE IMPLEMENTE LA INTERFAZ EN EL ERP WEB
                }
                else
                {
                    Mensaje = "El Periodo esta guardado ";
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }

        }

        public void ImportarArchivosHappgi(bool PActualiza, string tabla_afectar, string ruta_archivo, ref string Mensaje)
        {
            DataTable dt = new DataTable();
            string PArchivo = "";
            string Linea = "";
            int CodErr = 0;
            int NumReg1 = 0;
            string Producto;
            string Unidad;
            StreamWriter VPlano;
            try
            {
                string Usuario = autenticacion.App_Usuario;
                short EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                string IdAplicativo = autenticacion.App_Nombre;

                ObjAutenticacion auth = new ObjAutenticacion();
                auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
                auth.bd_servidor = autenticacion.BD_Servidor;
                auth.bd_nombre = autenticacion.BD_Nombre;
                auth.bd_usuario = autenticacion.BD_Usuario;
                auth.bd_clave = autenticacion.BD_Clave;
                auth.app_codigo = autenticacion.App_Codigo;
                auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
                auth.app_usuario = autenticacion.App_Usuario;
                auth.modo_control_serial = 0;

                Cl_EjecutarSQL cmd = new Cl_EjecutarSQL(1, auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, auth.app_codigo, auth.app_usuario);


                Cl_Version.EstablecerConfiguracionRegional();
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
                Cl_FuncionesErp _ctrl_funerp = new Cl_FuncionesErp(autenticacion);

                string directorio = Path.GetDirectoryName(ruta_archivo);
                PArchivo = Path.Combine(directorio, Usuario + "Log.txt");

                EliminarArchivo(PArchivo);
                VPlano = new StreamWriter(PArchivo, true, System.Text.Encoding.Default);

                try
                {
                    var extension = Path.GetExtension(ruta_archivo).ToLower();

                    if (extension == ".xls")
                    {
                        System.Data.OleDb.OleDbConnection MyConnection;
                        System.Data.OleDb.OleDbDataAdapter MyCommand;
                        System.Data.DataSet DtSet;

                        MyConnection = new System.Data.OleDb.OleDbConnection
                        ("provider=Microsoft.ACE.OLEDB.12.0" + ";Data Source='" + ruta_archivo + "'" + ";Extended Properties='Excel 8.0" + ";HDR=yes" + ";IMEX=1'");
                        MyCommand = new System.Data.OleDb.OleDbDataAdapter
                            ("select * from [" + tabla_afectar + "$]", MyConnection);
                        MyCommand.TableMappings.Add("Table", "TestTable");

                        DtSet = new System.Data.DataSet();
                        MyCommand.Fill(DtSet);
                        MyConnection.Close();
                        dt = DtSet.Tables[0];
                    }
                    else if (extension == ".xlsx")
                    {

                        System.Data.OleDb.OleDbConnection MyConnection;
                        System.Data.OleDb.OleDbDataAdapter MyCommand;
                        System.Data.DataSet DtSet;

                        MyConnection = new System.Data.OleDb.OleDbConnection
                        ("provider=Microsoft.ACE.OLEDB.12.0" + ";Data Source='" + ruta_archivo + "'" + ";Extended Properties='Excel 12.0 Xml" + ";HDR=yes" + ";IMEX=1'");
                        MyCommand = new System.Data.OleDb.OleDbDataAdapter
                            ("select * from [" + tabla_afectar + "$]", MyConnection);
                        MyCommand.TableMappings.Add("Table", "TestTable");

                        DtSet = new System.Data.DataSet();
                        MyCommand.Fill(DtSet);
                        MyConnection.Close();
                        dt = DtSet.Tables[0];

                    }
                    else
                    {
                        throw new ApplicationException("Formato de archivo no compatible");
                    }

                }
                catch (Exception ex)
                {
                    VPlano.Close();
                    VPlano = null;
                    throw new ApplicationException(ex.Message, ex.InnerException);
                }



                // Importar los datos a la tabla
                try
                {
                    if (dt.Rows.Count > 0)
                    {
                        int NroReg = 0; // Nro de registros del archivo
                        int nroregingresados = 0; // Nro de registros ingresados
                        int nroregactualizados = 0; // Nro de registros actualizados
                        int NroRegnovalidos = 0; // Nro de registros actualizados
                        int NroRegIgnorados = 0; // Nro de registros Ignorados
                        int NroRegLeidos = 0; // Nro de registros del archivo
                        int nroColorigen = 0;
                        string sql = "";
                        string sql2 = "";
                        int i, j, k, z;
                        string campos = "";
                        string CamposUpd = "";
                        string valores = "";
                        string fi = "";

                        string[] NCampoClave = new string[1];
                        string[] Campoclave = new string[1];

                        // Nro de registros a procesar
                        NroReg = dt.Rows.Count;
                        nroColorigen = dt.Columns.Count;

                        // Validar si el nro de columnas de origen es el mismo del destino
                        if (ValidarCampoTabla(nroColorigen, tabla_afectar, ""))
                        {
                            string vacio = "";
                            int cero = 0;
                            _ctrl_funerp.TablaCampo(ref tabla_afectar, ref NCampoClave, ref vacio, ref vacio, ref cero);

                            // Armar el encabezado del sql insert con los campos
                            // se valida si son las tablas que tienen empresa en su estructura para agregarla
                            switch (tabla_afectar)
                            {
                                case "TblPlanContableNIIF":
                                case "TblPlanContablePCGA":
                                case "TblComprobantes":
                                case "TblTransacciones":
                                case "TblConActivos":
                                case "TblParametrosContabilidadAdm":
                                case "TblParametrosContabilidadNom":
                                case "TblDetalleInformes":
                                    {
                                        campos = "IntEmpresa ,";
                                        break;
                                    }
                            }

                            for (z = 0; z < dt.Columns.Count; z++)
                            {
                                string name = dt.Columns[z].ColumnName.ToString();
                                fi = Cl_FuncionesTexto.ReemplazaCaracter(name, " ", "");
                                if (fi != "Foto")
                                {
                                    if (fi.ToLower() != "intid")
                                    {
                                        campos += fi + ",";
                                    }
                                }
                            }


                            // Armar cada detalle del insert
                            i = 0;
                            j = 0;

                            Campoclave = new string[NCampoClave.Length];

                            for (i = 0; i < dt.Rows.Count; i++)
                            {
                                CamposUpd = "";
                                valores = "";
                                // se valida si son las tablas que tienen empresa en su estructura para agregar la empresa actual
                                switch (tabla_afectar)
                                {
                                    case "TblPlanContableNIIF":
                                    case "TblPlanContablePCGA":
                                    case "TblComprobantes":
                                    case "TblTransacciones":
                                    case "TblConActivos":
                                    case "TblParametrosContabilidadAdm":
                                    case "TblParametrosContabilidadNom":
                                    case "TblDetalleInformes":
                                        {
                                            valores = EmpresaActual + ",";
                                            break;
                                        }
                                }

                                for (j = 0; j < dt.Columns.Count; j++)
                                {
                                    string name = dt.Columns[j].ColumnName.ToString();
                                    fi = Cl_FuncionesTexto.ReemplazaCaracter(name, " ", "");
                                    if (fi != "Foto")
                                    {
                                        if (fi.ToLower() != "intid")
                                        {
                                            try
                                            {
                                                for (k = 0; k < NCampoClave.Length; k++)
                                                {
                                                    if ((NCampoClave[k].ToLower()) == "intempresa")
                                                    {
                                                        Campoclave[k] = EmpresaActual.ToString();
                                                    }
                                                    else if ((fi).ToLower() == NCampoClave[k].ToLower())
                                                    {
                                                        Campoclave[k] = dt.Rows[i][j].ToString().Trim();
                                                    }
                                                }

                                                switch (dt.Columns[j].ColumnName)
                                                {
                                                    case "Fecha":
                                                        {
                                                            try
                                                            {
                                                                dt.Rows[i][j] = Convert.ToDateTime(dt.Rows[i][j]);
                                                            }
                                                            catch (Exception ex)
                                                            {
                                                                dt.Rows[i][j] = DateTime.Now.Date;
                                                            }

                                                            break;
                                                        }

                                                    case "Str Id Producto":
                                                    case "StrIdProducto":
                                                        {
                                                            dt.Rows[i][j] = dt.Rows[i][j].ToString().Trim();
                                                            break;
                                                        }
                                                }


                                                if (dt.Columns[j].ColumnName.Substring(0, 3) == "Dat")
                                                {
                                                    try
                                                    {
                                                        dt.Rows[i][j] = Convert.ToDateTime(dt.Rows[i][j]);
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        dt.Rows[i][j] = DateTime.Now.Date;
                                                    }
                                                }

                                                if (fi != NCampoClave[0])
                                                {
                                                    CamposUpd += fi + "=";

                                                    switch (TipoDato(tabla_afectar, fi))
                                                    {
                                                        case "String":
                                                        case "DateTime":
                                                            {
                                                                if (DBNull.Value.Equals(dt.Rows[i][j]))
                                                                    CamposUpd += "'" + dt.Rows[i][j].ToString() + "'," + Environment.NewLine;
                                                                else
                                                                    CamposUpd += "'" + dt.Rows[i][j].ToString().Trim() + "'," + Environment.NewLine;
                                                                break;
                                                            }

                                                        default:
                                                            {
                                                                CamposUpd += dt.Rows[i][j].ToString() + "," + Environment.NewLine;
                                                                break;
                                                            }
                                                    }
                                                }


                                                if (tabla_afectar == "TblDetalleInformes" && j == 0)
                                                {
                                                    //valores += this.Tag + "," + Environment.NewLine;
                                                }
                                                else
                                                {
                                                    switch (TipoDato(tabla_afectar, fi))
                                                    {
                                                        case "String":
                                                        case "DateTime":
                                                            {
                                                                try
                                                                {
                                                                    dt.Rows[i][j] = Cl_FuncionesTexto.QuitarSaltosLinea((dt.Rows[i][j]).ToString(), "");
                                                                    if (dt.Rows[i][j] == DBNull.Value)
                                                                    {
                                                                        valores += "'" + dt.Rows[i][j] + "'," + Environment.NewLine;
                                                                    }
                                                                    else
                                                                    {
                                                                        valores += "'" + dt.Rows[i][j].ToString().Trim() + "'," + Environment.NewLine;
                                                                    }
                                                                }
                                                                catch (Exception)
                                                                {
                                                                    valores += "'" + dt.Rows[i][j] + "'," + Environment.NewLine;
                                                                }
                                                                break;
                                                            }

                                                        case "smallint":
                                                            {
                                                                try
                                                                {
                                                                    valores += dt.Rows[i][j] + "," + Environment.NewLine;
                                                                }
                                                                catch (Exception)
                                                                {
                                                                    valores += "0" + "," + Environment.NewLine;
                                                                }
                                                                break;
                                                            }

                                                        default:
                                                            {
                                                                valores += dt.Rows[i][j] + "," + Environment.NewLine;
                                                                break;
                                                            }
                                                    }
                                                }

                                            }
                                            catch (Exception)
                                            {
                                                break;
                                            }
                                        }
                                    }
                                }

                                try
                                {
                                    sql = "ALTER TABLE " + tabla_afectar + " DISABLE TRIGGER ALL" + Environment.NewLine;
                                    sql += "Insert into " + tabla_afectar + Environment.NewLine;
                                    sql += "(" + campos.Substring(0, campos.Length - 1) + ")" + Environment.NewLine;
                                    sql += "values(" + valores.Substring(0, valores.Length - 3) + ")" + Environment.NewLine;
                                    sql += "ALTER TABLE " + tabla_afectar + " ENABLE TRIGGER ALL; ";

                                    sql2 = "ALTER TABLE " + tabla_afectar + " DISABLE TRIGGER ALL" + Environment.NewLine;
                                    sql2 += "Update " + tabla_afectar + " set" + Environment.NewLine;
                                    sql2 += CamposUpd.Substring(0, CamposUpd.Length - 3) + Environment.NewLine;
                                    sql2 += "Where " + NCampoClave[0] + "='" + Campoclave[0] + "'" + Environment.NewLine;

                                    for (j = 1; j < NCampoClave.Length; j++)
                                    {
                                        sql2 += "And " + NCampoClave[j] + "='" + Campoclave[j] + "'" + Environment.NewLine;
                                    }

                                    sql2 += "ALTER TABLE " + tabla_afectar + " ENABLE TRIGGER ALL; ";

                                }
                                catch (Exception ex)
                                {
                                }

                                NroRegLeidos += 1;
                                NroRegLeidos = i + 1;
                                cmd.EjecutarSqlRegistros(sql, ref Linea, ref CodErr, ref NumReg1);

                                if (Linea == "OK")
                                {
                                    nroregingresados += 1;
                                    if (tabla_afectar == "TblProductos")
                                    {
                                        try
                                        {
                                            try
                                            {
                                                Producto = dt.Rows[i]["StrIdProducto"].ToString();
                                            }
                                            catch (Exception)
                                            {
                                                Producto = dt.Rows[i]["Str Id Producto"].ToString();
                                            }

                                            try
                                            {
                                                Unidad = dt.Rows[i]["StrUnidad"].ToString();
                                            }
                                            catch (Exception)
                                            {
                                                Unidad = dt.Rows[i]["Str Unidad"].ToString();
                                            }


                                            CreaPresentacion(Producto, Unidad, false);
                                            CreaLote(Producto);
                                            CreaCategorias(Producto);
                                            CreaImagenProducto(Producto);
                                        }
                                        catch (Exception)
                                        {
                                        }
                                    }
                                }
                                else if (PActualiza)
                                {
                                    cmd.EjecutarSqlRegistros(sql2, ref Linea, ref CodErr, ref NumReg1);
                                    if (Linea == "OK")
                                    {
                                        if (NumReg1 > 0)
                                        {
                                            nroregactualizados += 1;
                                        }
                                        else
                                        {
                                            NroRegIgnorados += 1;
                                            VPlano.WriteLine("Registro " + NroRegLeidos + " No Ingresado ni Actualizado");
                                            VPlano.Flush();
                                        }
                                    }
                                    else
                                    {
                                        NroRegnovalidos += 1;
                                        VPlano.WriteLine("Registro " + NroRegLeidos + ": " + CodErr + ": " + Linea);
                                        VPlano.Flush();
                                    }
                                }
                                else
                                {
                                    NroRegIgnorados += 1;
                                    if (Linea.Contains("PRIMARY KEY"))
                                    {
                                        Linea = "El Registro Ya Existe";
                                    }
                                    else
                                    {
                                        Linea.Contains("Sintaxis incorrecta cerca de");
                                        Linea += " Valores A Insertar: " + valores;
                                    }

                                    Linea = Cl_FuncionesTexto.QuitarSaltosLinea(Linea, "");
                                    VPlano.WriteLine("Registro " + NroRegLeidos + ": " + CodErr + ": " + Linea);
                                    VPlano.Flush();
                                }
                            }


                            VPlano.Close();
                            VPlano = null;
                            Mensaje = "Resultado de la importación" + Environment.NewLine;
                            Mensaje += "Nro de registros procesados: " + NroRegLeidos + Environment.NewLine;
                            Mensaje += "Nro de registros ingresados: " + nroregingresados + Environment.NewLine;
                            Mensaje += "Nro de registros actualizados: " + nroregactualizados + Environment.NewLine;
                            Mensaje += "Nro de registros Ignorados: " + NroRegIgnorados + Environment.NewLine;
                            Mensaje += "Nro de registros nó validos: " + NroRegnovalidos;
                        }

                    }
                }
                catch (Exception ex)
                {
                    if (VPlano != null)
                    {
                        VPlano.Close();
                        VPlano = null;
                    }
                    throw new ApplicationException(ex.Message, ex.InnerException);
                }
                finally
                {
                    if (VPlano != null)
                    {
                        VPlano.Close();
                        VPlano = null;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        #endregion

        #region Exportar
        public DataTable ExportarArchivosHappgi(string tabla_afectar)
        {
            Cl_EjecutarSQL cmd = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
            string sql = string.Empty;
            DataTable Dt = new DataTable();

            try
            {
                sql = "SELECT * FROM " + tabla_afectar + Environment.NewLine;

                switch (tabla_afectar)
                {
                    case "TblActividadEco":
                        sql = SqlActividadesEco(tabla_afectar);
                        break;
                    case "TblBarrios":
                        sql = SqlBarrios(tabla_afectar);
                        break;
                    case "TblCiudades":
                        sql = SqlCiudades(tabla_afectar);
                        break;
                    case "TblClases":
                        sql = SqlClases(tabla_afectar);
                        break;
                    case "TblComprobantes":
                        sql = SqlComprobantes(tabla_afectar);
                        break;
                    case "TblConActivos":
                        sql = SqlConActivos(tabla_afectar);
                        break;
                    case "TblConceptosNom":
                        sql = SqlConceptosNom(tabla_afectar);
                        break;
                    case "TblConceptosPago":
                        sql = SqlConceptosPago(tabla_afectar);
                        break;
                    case "TblContactos":
                        sql = SqlContactos(tabla_afectar);
                        break;
                    case "TblDetalleInformes":
                        sql = SqlDetalleInformes(tabla_afectar);
                        break;
                    case "TblEmpleados":
                        sql = SqlEmpleados(tabla_afectar);
                        break;
                    case "TblEmpleadosContratos":
                        sql = SqlEmpleadosContratos(tabla_afectar);
                        break;
                    case "TblEntidades":
                        sql = SqlEntidades(tabla_afectar);
                        break;
                    case "TblFacturaSerie":
                        sql = SqlFacturaSerie(tabla_afectar);
                        break;
                    case "TblLocales":
                        sql = SqlLocales(tabla_afectar);
                        break;
                    case "TblLotes":
                        sql = sqlLotes(tabla_afectar);
                        break;
                    case "TblMaximoMinimo":
                        sql = SqlMaximoMinimo(tabla_afectar);
                        break;
                    case "TblOportunidades":
                        sql = SqlOportunidades(tabla_afectar);
                        break;
                    case "TblParametrosContabilidadAdm":
                        sql = sqlParametrosContabilidadAdm(tabla_afectar);
                        break;
                    case "TblParametrosContabilidadNom":
                        sql = sqlParametrosContabilidadNom(tabla_afectar);
                        break;
                    case "TblPlanContablePCGA":
                    case "TblPlanContableNIIF":
                        sql = SqlPlanContablePCGA(tabla_afectar);
                        break;
                    case "TblPresentacion":
                        sql = SqlPresentacion(tabla_afectar);
                        break;
                    case "TblPresupuesto":
                        sql = SqlPresupuesto(tabla_afectar);
                        break;
                    case "TblPresupuestoVentas":
                        sql = SqlPresupuestoVentas(tabla_afectar);
                        break;
                    case "TblProdParametro1":
                        sql = SqlProdParametro1(tabla_afectar);
                        break;
                    case "TblProductosTercero":
                        sql = SqlProdTerceros(tabla_afectar);
                        break;
                    case "TblProductos":
                        sql = SqlProductos(tabla_afectar);
                        break;
                    case "TblReferencias":
                        sql = SqlReferencias(tabla_afectar);
                        break;
                    case "TblSectores":
                        sql = SqlSectores(tabla_afectar);
                        break;
                    case "TblTerceros":
                        sql = SqlTercero(tabla_afectar);
                        break;
                    case "TblTerParametro1":
                        sql = SqlTerParametro1(tabla_afectar);
                        break;
                    case "TblTerParametro2":
                        sql = SqlTerParametro2(tabla_afectar);
                        break;
                    case "TblTiposTercero":
                        sql = sqlTiposTercero(tabla_afectar);
                        break;
                    case "TblTransacciones":
                        sql = TblTransaccion(tabla_afectar);
                        break;
                    case "TblVendedores":
                        sql = sqlVendedores(tabla_afectar);
                        break;
                    case "TblZonas":
                        sql = sqlZonas(tabla_afectar);
                        break;
                }

                Dt = cmd.SelectSqlDataSet(sql, "TB1", true).Tables["TB1"];

                return Dt;

            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }

        }

        private string TblTransaccion(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT IntIdTransaccion, StrDescripcion, IntTipoTransaccion, IntOperacionDoc, IntFactura, IntPuntoVenta, IntIva, IntIvaIncluido, IntIvaMonofasico," + Environment.NewLine;
            sql += "IntManImpuesto1, IntBaseReteFteXTercero, IntBaseReteIvaXTercero, IntBaseReteCreeAIU, IntActividadCreetercero, IntPrecioUnitario, IntCxC, IntCxP, IntRevCartera," + Environment.NewLine;
            sql += "IntCarteraOtroPeriodo, IntSoloNeto, IntManCuotas, IntIntervaloCuotas, IntManInteres, IntCapPorIntereses, IntCapCartera, IntDefaultCartera, IntDctoRef," + Environment.NewLine;
            sql += "IntValidaDocRef, IntBodega, IntBodegaDestino, IntBodegaAux, IntVendedor, IntVendedorUsuario, IntPedido, IntGestionPedidos, IntVinculado, IntImagenes, IntCasos," + Environment.NewLine;
            sql += "IntResumen, IntImpresionLote, IntEmailAuto, IntParametro1, IntOpControlReferencia, IntControlReferencia, IntPagos, IntTalla, IntColor, IntLote, IntManReferencia," + Environment.NewLine;
            sql += "StrTextoReferencia, IntValReferencia, IntCapturaTotal, IntAjuste, IntDescuento, IntCampoProdDet, IntCapturaDescuento, IntCapPorDescuento, IntDescuentoPrioridad1," + Environment.NewLine;
            sql += "IntDescuentoPrioridad2, IntDescuentoPrioridad3, IntDescMaxPrioridad1, IntDescMaxPrioridad2, IntDescMaxPrioridad3, IntDescMaxPrioridad4," + Environment.NewLine;
            sql += "IntDescuentoAplicacion, IntValidaPorDescuento, IntDescuentoFin, IntDescuentoFinProd, IntTipoCosteo, IntMuestraCosto, IntMuestraExistencias, IntCapturaCosto," + Environment.NewLine;
            sql += "IntIvaenCosto, IntMuestra, StrPrefijo, StrResolucion, DatFechaAprob, DatFechaResol, DatFechaIniResol, IntDocI, IntDocF, IntControlRangos, IntAvisoRango, IntAvisoRangoDias, StrObservaciones," + Environment.NewLine;
            sql += "IntObservacionTercero, IntManConsecutivo, IntControlCambios, IntManLista, IntCantidadUno, IntMuestraCantidad, IntManFactor, IntCalculoFactor, StrFactorTexto," + Environment.NewLine;
            sql += "IntNoCantidadFactor, IntFactorFactor, IntTotalCantidadXFactor, IntValidaCantidadFactor, IntAsignaFactor, IntControlExistencias, IntManEvento, IntManSerie," + Environment.NewLine;
            sql += "IntIncrementaSerie, IntManSerie1, IntManSerie2, IntManSerie3, IntManDocRefD, IntManEnsamble, IntTrEnsamble, IntTipoEnsamble, IntEnsamblexBodega," + Environment.NewLine;
            sql += "IntManMenudeo, IntPermiteAjuste, IntTransaccionPedido, IntTipoComprobante, IntVisible, IntProductoProduccion, IntCantidadProduccion, IntPermitePago," + Environment.NewLine;
            sql += "IntTipoReciboPago, StrConceptoPago, IntBloqueaPagoNoTercero, IntIncluyeProductoEnsamble, IntActualizaIvaIncluido, IntActualizaConsecutivo, IntPlazoDoc," + Environment.NewLine;
            sql += "IntTotalesManual, IntTipoPedido, IntCausacion, IntTerceroRfcia, StrNombreTerceroRef, IntBasesTerceroReferencia, IntGenDocumento, IntGenDocumentoCar," + Environment.NewLine;
            sql += "IntTransaccionGenDocumento, IntPorcentajeGen, IntDocumentoAuxTerceroAux, StrMonedaDocAux, IntFecha1, IntFecha2, IntFormatoFecha, IntManReferencia2," + Environment.NewLine;
            sql += "StrTextoReferencia2, IntManReferencia3, StrTextoReferencia3, IntFletes, IntFleteNoBases, IntFleteXCiudad, IntManejaPuntos, DatVencePuntos, IntMuestraTexto1," + Environment.NewLine;
            sql += "IntAnchoRef1, IntUtilidad, IntCapturaEncabezado, IntManClase, IntLocalEnc, IntInicial, StrBodegaDef, StrBodegaDDef, StrTerceroDef, StrClaseDef, StrFPAnticiposDef," + Environment.NewLine;
            sql += "IntFinal, IntDiferencia, IntValidaPrecio1, IntManSucursal, IntManCCosto, IntManSubCCosto, IntContFecha, IntFechas, StrFecha1, StrFecha2, StrFecha3, StrFecha4," + Environment.NewLine;
            sql += "StrFechaDif, IntBloqueaPrecioMenorCosto, IntListaPreciosMinimo, IntCantidadHoras, IntTipoEvento, IntMoneda, IntCargarF8, IntCCostoDet, IntImportar," + Environment.NewLine;
            sql += "IntCostoAlImportar, IntManMoneda, IntSucursalDet, IntSubCCostoDet, IntVendedorDet, IntTerceroDet, IntVinculadoDet, IntAlfaRef2, IntAlfaRef3, IntCuadre," + Environment.NewLine;
            sql += "IntValParametro1, IntValParametro2, IntValParametro3, IntValParametro4, StrValParametro1, StrValParametro2, StrValParametro3, StrValParametro4," + Environment.NewLine;
            sql += "IntPorValParametro1, IntPorValParametro2, IntPorValParametro3, IntPorValParametro4, IntPorOrigen1, IntSumValaTotal, IntControlFechaLote, IntMensajeMAx," + Environment.NewLine;
            sql += "IntMensajeMin, IntBloqueoFecha, IntControlPeriodo, IntBodegaDet, IntFormaPagoCap, IntManReferencia1, StrTextoReferencia1, IntAlfaRef1, IntCargaDescripcion1," + Environment.NewLine;
            sql += "IntFormatoFactura, IntFormato1, IntFormato2, IntImprimeCant0, StrPagoAbr, IntTipoPago, IntNit, IntTercero2Detalle, IntDetalle, IntMuestraCxcYCxp, IntMonedaPago," + Environment.NewLine;
            sql += "IntManCartera, IntBase, IntCuenta, IntComision, IntTerceroDefecto, IntAccion, IntTipoReciboAux, IntCambiar, IntBeneficiario, IntOrigenConceptoPago, StrComprobante," + Environment.NewLine;
            sql += "IntCostoAgregado, IntValidaCantidad, IntValidaCosto, IntDecimalesDet, IntActPosVenta, IntManPresupuesto, IntEstado" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            sql += "WHERE IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + ";" + Environment.NewLine;
            return sql;
        }

        public string SqlTercero(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrIdTercero, StrNombre, StrTipoId, IntIdentificacion, IntDv, StrApellido1, StrApellido2, StrNombre1, StrNombre2, StrNombreComercial, StrDireccion, StrCodPostal,StrTelefono, StrCelular, IntTipoTercero, IntPlazo, StrVendedor," + Environment.NewLine;
            sql += "StrCiudad, StrBarrio, StrSector, StrActividadEco, IntTipoPersona, IntRegimen, IntResp05, IntResp07, IntResp09, IntResp35, IntAutoRetenedor, IntGranContribuyente, StrMail, StrMailFE, IntCupo, IntDescuento, IntTEstado, IntTipoCuenta," + Environment.NewLine;
            sql += "StrCuenta, StrEntidad, StrParametro1, StrParametro2" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlProductos(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrIdProducto, StrDescripcion, Strauxiliar, StrLinea, StrGrupo, StrClase, StrTipo, StrUnidad, StrUndCompra, StrMoneda, StrProveedor, IntPrecio1, IntPrecio2, IntPrecio3, IntPrecio4, IntPrecio5, IntPrecio6, IntPrecio7, IntPrecio8," + Environment.NewLine;
            sql += "IntImpConsumo, IntKardex, IntManLote, IntIva, IntRetencion, IntImpuesto1, IntIca, IntVigente, IntMarcado, IntAIU, StrParam1, StrPParametro1, DatFechaAct" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlMaximoMinimo(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrProducto, IntBodega, IntMaximo, IntMinimo" + Environment.NewLine;
            if (autenticacion.App_Edicion_Codigo == 3)
            {
                sql += ", StrUbicacion" + Environment.NewLine;
            }
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }
        public string SqlActividadesEco(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrIdActividadEco, StrDescripcion, IntTarifaCree" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlBarrios(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrIdBarrio, StrDescripcion" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlCiudades(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrIdCiudad, StrDescripcion, StrZona, StrDivipola, StrMunicipio, StrDepartamento, StrPais, StrCodigoPaisIso" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlClases(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrIdClase, StrDescripcion, StrConcepto, StrCuentaNIIF, StrCuentaPCGA, IntTipo, StrIdBanco, StrIdBancoTCredito" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlComprobantes(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrIdComprobante, StrDescripcion, IntManConsecutivo" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            sql += "WHERE IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
            return sql;
        }
        public string SqlConActivos(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrIdActivo, StrDescripcion, StrTercero, DatFecha, StrActivoPpal, StrGrupo, StrSucursal, StrSubCCosto, StrCCosto, StrSerie, StrResponsable, StrGarantia, StrPignoracion, StrObservaciones," + Environment.NewLine;
            sql += "IntEstado, DatFechaRetiro, StrCuentaActivo, StrCuentaDep, StrCuentaGasto, IntTiempo, StrCuentaActivoNiif, StrCuentaDepNiif, StrCuentaGastoNiif," + Environment.NewLine;
            sql += "StrCuentaDesmantelamientoNiif, StrCuentaDesmantelamientoGastoNiif, IntMetodoNiif, IntVariableNiif, IntVidaUtilNiif, IntVrResidualNiif," + Environment.NewLine;
            sql += "IntVrDesmantelamientoNiif, StrParametro1, StrUbicacion" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            sql += "WHERE IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
            return sql;
        }

        public string SqlConceptosNom(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrIdConcepto, StrDescripcion, IntRecargo, IntTipoConcepto, IntOperacion, IntFormaLiquida, IntValorBase, IntValor, IntRecargoFestivo, IntBase, IntCtaCte, IntControlSaldo, IntRestaHorasBase, StrConceptoDed," + Environment.NewLine;
            sql += "IntPrioridad, IntPeriodicidad, StrUnidad, StrGrupoUGPP, IntLiquidaPorEmpleado, IntGrupo, IntTipoAusentismo, IntOperacionHoras, IntEstado, IntHaceBase1, IntHaceBase2, IntHaceBase3, IntHaceBase4, IntHaceBase5," + Environment.NewLine;
            sql += "IntHaceBase6, IntHaceBase7, IntHaceBase8, IntHaceBase9, IntHaceBase10, IntHaceBase11, IntHaceBaseH1, IntHaceBaseH2, IntHaceBaseH3, IntHaceBaseH4, IntHaceBaseH5, IntHaceBaseH6, IntHaceBaseH7," + Environment.NewLine;
            sql += "IntHaceBaseH8, IntHaceBaseH9, IntHaceBaseH10, IntHaceBaseH11, IntHaceBaseFestivos, IntHaceBaseOtrosIBC, StrPeriodicidad, StrDescripcionPago, StrBeneficiarioPago, IntPorcentajeBase, IntPorBaseParaFiscales, StrCodigoDian" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlConceptosPago(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrIdConceptoPago, StrDescripcion, IntTipoConcepto, StrCuentaNIIF, StrCuentaPCGA, IntOperacion, IntCartera, IntComision, IntValor, IntActualizaValor, IntValidasaldocartera" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlContactos(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrIdContacto, StrTercero, StrApellidos, StrNombres, DatFechaNac, StrCargo, StrProfesion, StrParentesco, StrMail, StrTelefono, StrExtension, StrCelular, IntPerfil" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlDetalleInformes(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT IntInforme, StrLinea, StrCInicial, StrCFinal, StrCInicialNIIF, StrCFinalNIIF, IntNivel, StrDescripcion, IntSigno, IntVer, StrDetalle, IntCreDeb, BitDetalle, StrFormato, StrNotas" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlEmpleados(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrIdEmpleado, StrNombre, StrPApellido, StrSApellido, StrPNombre, StrSNombre, StrTipoId, StrIdentificacion, StrCiudadDoc, IntDv, Foto, StrDireccion, StrCiudadDir, StrTelefono1, StrTelefono2, StrTelefono3, StrFax," + Environment.NewLine;
            sql += "StrMail, StrBeeper, StrCelular, DatFecNac, StrCiudadNac, StrEstadoCivil, IntContratoActual, StrCategoria, IntRegimen, IntSalarioIntegral, StrTipoSalario, IntEstado, StrTipoSangre, BolSexo, StrConyugue, StrEscolaridad, IntHijos," + Environment.NewLine;
            sql += "IntVivienda, IntVehiculo, StrCargo, IntEmpresaE, StrSucursal, StrCCosto, StrSubCCosto, IntSubTipoCotizante, StrFondoPensiones, StrFondoCesantias, StrFondoSalud, StrCiudadLab, StrPuesto, StrASF, StrTarifaArp," + Environment.NewLine;
            sql += "StrCodTarEspAFP, InTUpcAdicional, StrBeneficiarioPacto, InTFormaPago, StrEntidadF, IntTipoCuenta, StrCuentaBancaria, StrCiudadBanco, StrCodigoBanco, IntPagaTransporte, IntPignoracion, IntHorasDia, IntValorHora," + Environment.NewLine;
            sql += "IntVacaciones, IntMarcado, IntTurno, IntProcRf, IntPorcentajeRfP2, IntAportePension, IntApoVolPension, IntMedPrepEdu, IntAporteAFC, IntEduViv, IntPersonasCargo, IntAporteSalud, IntPromedioRf, IntAuditaRf, IntDeclaraRenta," + Environment.NewLine;
            sql += "StrAnotaciones, StrTipoIdAnt, StrIdentificacionAnt, IntRiesgoAFP, IntExtranjeroNoCotizaPension, IntColombianoExterior, StrCondicionEspecial" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlEmpleadosContratos(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrEmpleado, IntContrato, IntTipoContrato, StrTipoCotizante, StrTipoVinculacion, StrCargo, DatFecIngreso, DatVenceContrato, DatInicioAno, IntSalarioActual, IntSalarioHora, DatFecRetiro, StrMotivoRetiro," + Environment.NewLine;
            sql += "DatLiqUltimaNomina, IntLiqAuxTransporte, IntLiqCesantias, IntLiqIntCesantias, IntLiqVacaciones, IntLiqPrima, IntLiqSalariosXPagar, IntLiqIndemnizacion, IntLiqOtrosPagos, IntLiqDeducciones, IntLiqPago, IntdiasLaborados," + Environment.NewLine;
            sql += "IntEstado, IntBaseLiquidacion, StrLiqCesantias, StrLiqIntCesantias, StrLiqVacaciones, StrLiqPrima, StrLiqIndemnizacion, IntLiqCesantiasAnt, IntLiqIntCesantiasAnt, StrLiqCesantiasAnt, StrLiqIntCesantiasAnt, StrOtrosPagos," + Environment.NewLine;
            sql += "StrDeducciones" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlEntidades(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrIdEntidad, StrDescripcion, StrCodigoAch, StrCodigoAch1" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlFacturaSerie(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrTercero, StrProducto, StrLocal, StrSerie, StrSucursal, StrCCosto, StrSubCCosto, DatFechaInicial, DatFechaFinal, IntCantidad, IntValor, IntFactor, Tipo, Grupo" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlLocales(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrIdLocal, StrDescripcion, IntTipoLocal, IntArea1, IntArea2, Matricula, StrPropietario, StrArrendatario, StrAdministrador, StrRepresentante, StrDelegado, StrUbicacion, StrCaracteristicas, IntCoef1, IntCoef2, IntCoef3," + Environment.NewLine;
            sql += "IntCoef4, IntCoef5, BloqueaIntereses, BloqueaDF, DiasSem1, DiasFest1, Dias1, Incentivo1, DiasSem2, DiasFest2, Dias2, Incentivo2, DiasSem3, DiasFest3, Dias3, Incentivo3, IntEstadoAsamblea, IntFactor1" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string sqlLotes(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrProducto, StrLote, StrTalla, StrColor, DatProduccion, DatVencimiento, StrUbicacion, StrEAN, IntPrecio" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlOportunidades(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT IdOportunidad, Empresa, Nombre, Direccion, Telefono, StrCelular, Email, Contacto, Cargo, Emailcontacto, StrTercero, Usuario, Interes, Fecha, CierreEst, PrActual, Satisfaccion, Fuente, Vendedor, Parametro1, Parametro2," + Environment.NewLine;
            sql += "PrCompetidor, Presupuesto, Estado, FechaCierre, Resultado, Causa, Observaciones, Contacto2, TelContacto2, StrCrmParametro1, StrCrmParametro2" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string sqlParametrosContabilidadAdm(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT IntTransaccion, IntCabeza, IntTipo, IntValor, StrFPago, IntTipoTercero, IntRegimenTercero, IntResp05, StrParametro1Tercero, StrTarActividad, StrCartera, StrVendedor, StrLinea, StrIva, StrImpuesto1, StrIRetFte," + Environment.NewLine;
            sql += "StrSucursalF, StrCCostoF, IntPorcentaje, StrNaturaleza, StrCuentaPCGA, StrCuentaNIIF, StrSucursal, IntOriCCosto, StrCCosto, StrSubCCosto, StrDocumento, StrDocRef, StrNit, StrTercero2, StrAgrupar, StrDetalle, IntBase," + Environment.NewLine;
            sql += "IntBase2, IntVigente" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            sql += "WHERE IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
            return sql;
        }

        public string sqlParametrosContabilidadNom(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT IntTipo, IntDestino, IntSeccion, StrConcepto, IntValor, StrSucursal, StrCcosto, StrSubCCosto, StrEPPF, IntPorcentaje, StrNaturaleza, StrCuentaPCGA, StrCuentaNIIF, StrComprobante, StrFecha," + Environment.NewLine;
            sql += "StrDocumento, StrDocRef, StrNit, StrTercero2, StrSucursalCon, StrCcostoCon, StrSubCCostoCon, IntBase, IntRegimen, StrDetalle, IntVigente, StrAgrupar" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            sql += "WHERE IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
            return sql;
        }

        public string SqlPlanContablePCGA(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrIdCuenta, StrDescripcion, IntTercero, IntSaldoTercero, IntTercero2, IntSaldoTercero2, IntReferencia, IntSaldoRef, IntSucursal, IntSubCCosto, IntCCosto, IntActivoFijo, IntBase, IntPorcentaje, IntBase2, IntEstado," + Environment.NewLine;
            sql += "StrCuentaEQ" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            sql += "WHERE IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
            return sql;
        }

        public string SqlPresentacion(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrProducto, StrUnidad, IntCantidad, IntPrecio1, IntPrecio2, IntPrecio3, IntPrecio4, IntPrecio5, IntPrecio6, IntPrecio7, IntPrecio8" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlPresupuesto(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT IntEmpresa, IntAno, StrCuenta, StrCuentaNiif, StrSucursal, StrCCosto, StrSubCCosto, IntTotal, IntValor1, IntValor2, IntValor3, IntValor4, IntValor5, IntValor6, IntValor7, IntValor8, IntValor9, IntValor10, IntValor11, IntValor12, IntValor13" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlPresupuestoVentas(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT IntEmpresa, IntAno, IntPeriodo, IntTransaccion, StrSucursal, StrCCosto, StrSubCCosto, StrVendedor, StrTercero, StrProducto, IntCantidad, IntValor, StrLote, StrTalla, StrColor" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlProdParametro1(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrIdPParametro1, StrDescripcion" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlProdTerceros(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrProducto, StrTercero, IntOrden, IntPrecio, StrMoneda, StrRefTercero" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlReferencias(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrIdReferencia, StrDescripcion, StrMarca, StrModelo, StrSerie, StrMotor, StrChasis, StrCapacidad, StrMastil, DatFecha, StrProveedor, IntValidacion, StrTipoCombustible, IntControl, IntControlActual, IntControlMes," + Environment.NewLine;
            sql += "DatFechaControl, StrLinea, StrAnoFab, DatFecha1, DatFecha2, DatFecha3, DatFecha4, IntMarcado" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlSectores(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrIdSector, StrDescripcion" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlTerParametro1(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrIdParametro, StrDescripcion" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string SqlTerParametro2(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrIdParametro, StrDescripcion" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string sqlTiposTercero(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT IntIdTipoTercero, StrDescripcion, IntPrecio, IntDiasBloqueoCartera, IntListaValor, IntAgrupa, IntCantidadMinima, IntValorMinimo" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string sqlVendedores(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrIdVendedor, StrNombre, StrCargo, StrSupervisor, IntListaPrecios, StrReferencia, StrPwd, IntEstado, StrVendDato1" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }

        public string sqlZonas(string tabla_afectar)
        {
            string sql = string.Empty;
            sql += "SELECT StrIdZona, StrDescripcion" + Environment.NewLine;
            sql += "FROM " + tabla_afectar + Environment.NewLine;
            return sql;
        }
        #endregion


        #region Eliminar

        public bool EliminarArchivo(string pvstrArchivo)
        {
            bool lreturn;
            lreturn = false;
            try
            {
                if (!string.IsNullOrEmpty(pvstrArchivo))
                {
                    if (System.IO.File.Exists(pvstrArchivo))
                    {
                        System.IO.File.Delete(pvstrArchivo);
                        lreturn = true;
                    }
                }
                return lreturn;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        #endregion


        #region Dispersion de fondos
        public long GetPagoDocI(string PTransaccion, DateTime PFecha)
        {
            long Documento = 0;
            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

            try
            {
                Documento = (from pago in context.TblDocPagos
                             where pago.IntEmpresa == EmpresaActual
                                   && pago.IntTipoRecibo == PTransaccion
                                   && pago.DatFecha == PFecha
                             select pago.IntRecibo).Min();
            }
            catch (Exception)
            {
                Documento = 0;
            }

            if (Documento == 0)
            {
                try
                {
                    Documento = (from pago in context.TblDocPagos
                                 where pago.IntEmpresa == EmpresaActual
                                       && pago.IntTipoRecibo == PTransaccion
                                       && pago.DatFecha < PFecha
                                 select pago.IntRecibo).Max();
                }
                catch (Exception)
                {
                    Documento = 0;
                }
            }

            return Documento;
        }


        public long GetPagoDocF(string PTransaccion, DateTime PFecha)
        {
            long Documento = 0;
            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

            try
            {
                Documento = (from pago in context.TblDocPagos
                             where pago.IntEmpresa == EmpresaActual
                                   && pago.IntTipoRecibo == PTransaccion
                                   && pago.DatFecha == PFecha
                             select pago.IntRecibo).Max();
            }
            catch (Exception)
            {
                Documento = 0;
            }

            if (Documento == 0)
            {
                try
                {
                    Documento = (from pago in context.TblDocPagos
                                 where pago.IntEmpresa == EmpresaActual
                                       && pago.IntTipoRecibo == PTransaccion
                                       && pago.DatFecha > PFecha
                                 select pago.IntRecibo).Min();
                }
                catch (Exception)
                {
                    Documento = 0;
                }
            }

            if (Documento == 0)
            {
                try
                {
                    Documento = (from pago in context.TblDocPagos
                                 where pago.IntEmpresa == EmpresaActual
                                       && pago.IntTipoRecibo == PTransaccion
                                       && pago.DatFecha < PFecha
                                 select pago.IntRecibo).Max();
                }
                catch (Exception)
                {
                    Documento = 0;
                }
            }

            return Documento;
        }


        #endregion


        #region Calculo Rete Ica
        public decimal GetRetenciondeIca(string PTransaccion, long PDocumento, decimal PIntBase, byte PTotalesManual, string PStrSucursal, string PStrTercero)
        {
            string StrCodigoRet;
            decimal RetenciondeIca = 0;

            RetenciondeIca = GetRetenciondeIcaSucursal(PTransaccion, PDocumento, PIntBase, PTotalesManual, PStrSucursal, PStrTercero);

            if (RetenciondeIca != 0)
                return RetenciondeIca;

            StrCodigoRet = CodigoRetencionDocumento(PTransaccion, PDocumento, false);
            RetenciondeIca = 0;

            if (PIntBase > GetRetencionFteCampoInteger(StrCodigoRet, "intbaseIca") | PTotalesManual == 2)
            {
                if ((GetRetRegimenCampoBoolean(PStrTercero, PTransaccion, "IntretIca") == true) | PTotalesManual == 1)
                {
                    if (HaceRetencionIcaTercero(PStrTercero) == true)
                        RetenciondeIca = PIntBase * GetRetencionFteCampoDouble(StrCodigoRet, "IntPorcentajeIca");
                }
            }
            return RetenciondeIca;
        }

        public decimal GetRetenciondeIcaSucursal1(string PTransaccion, long PDocumento, decimal PIntBase, byte PTotalesManual, string PStrSucursal, TblTerceros tercero)
        {
            // Obtener el valor de la actividad económica del tercero
            string StrActividadEco = tercero.StrActividadEco;
            bool haceRetencionIca = Convert.ToBoolean(tercero.IntRetenedorIca);

            TblRetRegimen ret_regimen = (from item in context.TblRetRegimen
                                         where item.IntEmpresa.Equals(autenticacion.App_Parametros.UsuarioCodigoEmpresa)
                                         && item.IntTransaccion == PTransaccion
                                         && item.IntTerceroReg == tercero.IntRegimen
                                         && item.IntTerceroResp07 == (tercero.IntResp07 == 1)
                                         && item.IntTerceroResp09 == (tercero.IntResp09 == 1)
                                         && item.IntTerceroGranC == (tercero.IntGranContribuyente == 1)
                                         && item.IntTerceroAutoR == (tercero.IntAutoRetenedor == 1)
                                         select item).FirstOrDefault();

            bool? intRetIca = (ret_regimen != null) ? ret_regimen.IntRetIca : false;

            var rete_ica = (from item in context.TblRetencionIca
                            where item.StrActividadEco == StrActividadEco
                            && item.StrSucursal == PStrSucursal
                            select item).FirstOrDefault();

            int intBaseIca = (rete_ica != null) ? rete_ica.IntBaseIca : 0;
            decimal porcentajeIca = (rete_ica != null) ? rete_ica.IntPorcentajeIca : 0;

            decimal RetenciondeIca = 0;

            if ((PIntBase > intBaseIca || PTotalesManual == 2) && (intRetIca == true || PTotalesManual == 1) && haceRetencionIca)
            {
                RetenciondeIca = PIntBase * porcentajeIca;
            }

            return RetenciondeIca;
        }

        public decimal GetRetenciondeIcaSucursal(string PTransaccion, long PDocumento, decimal PIntBase, byte PTotalesManual, string PStrSucursal, string PStrTercero)
        {
            decimal RetenciondeIca;
            string StrActividadEco;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            StrActividadEco = Cl_FuncionesBD.GetTerceroCampoString(PStrTercero, "StrActividadEco", conexion_sql);

            RetenciondeIca = 0;

            if (PIntBase > GetRetencionIcaSucursalCampoInteger(StrActividadEco, PStrSucursal, "intbaseIca") || PTotalesManual == 2)
            {
                if ((GetRetRegimenCampoBoolean(PStrTercero, PTransaccion, "IntretIca") == true) | PTotalesManual == 1)
                {
                    if (HaceRetencionIcaTercero(PStrTercero) == true)
                        RetenciondeIca = PIntBase * GetRetencionIcaSucursalCampoDouble(StrActividadEco, PStrSucursal, "IntPorcentajeIca");
                }
            }
            return RetenciondeIca;
        }

        public string CodigoRetencionDocumento(string PTransaccion, long PDocumento, bool PPorBase)
        {
            string Strsql = "";
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

            if (Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "intCausacion", autenticacion.App_Parametros.NumeroEmpresasApp, conexion_sql) == 3)
            {
                Strsql = "SELECT TblRetencionFte.IntIdRetencion" + Environment.NewLine;
                Strsql += "FROM TblRetencionFte" + Environment.NewLine;
                Strsql += "INNER JOIN TblDetalleDocumentosGastos  ON TblRetencionFte.IntIdRetencion = TblDetalleDocumentosGastos.IntTRet" + Environment.NewLine;
                Strsql += "Where TblDetalleDocumentosGastos.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "And TblDetalleDocumentosGastos.IntTransaccion = '" + PTransaccion + "'" + Environment.NewLine;
                Strsql += "And TblDetalleDocumentosGastos.IntDocumento = " + PDocumento + Environment.NewLine;
                Strsql += "GROUP BY TblRetencionFte.IntIdRetencion" + Environment.NewLine;
                if (PPorBase)
                    Strsql += "ORDER BY Max(TblRetencionFte.Intbase) " + Environment.NewLine;
                else
                    Strsql += "ORDER BY Max(TblRetencionFte.IntPorcentaje) DESC" + Environment.NewLine;
            }
            else
            {
                Strsql = "SELECT TblRetencionFte.IntIdRetencion" + Environment.NewLine;
                // Strsql += ", Max(TblRetencionFte.IntPorcentaje) AS MáxDeIntPorcentaje1" & vbCrLf
                Strsql += "FROM TblRetencionFte" + Environment.NewLine;
                // Strsql += "INNER JOIN (TblProductos INNER JOIN TblDetalleDocumentos  ON TblProductos.StrIdProducto = TblDetalleDocumentos.StrProducto) ON TblRetencionFte.IntIdRetencion = TblProductos.IntRetencion" & vbCrLf
                Strsql += "INNER JOIN TblProductos ON TblRetencionFte.IntIdRetencion = TblProductos.IntRetencion" + Environment.NewLine;
                Strsql += "INNER JOIN TblDetalleDocumentos  ON TblProductos.StrIdProducto = TblDetalleDocumentos.StrProducto" + Environment.NewLine;
                Strsql += "Where TblDetalleDocumentos.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "And TblDetalleDocumentos.IntTransaccion = '" + PTransaccion + "'" + Environment.NewLine;
                Strsql += "And TblDetalleDocumentos.IntDocumento = " + PDocumento + Environment.NewLine;
                Strsql += "GROUP BY TblRetencionFte.IntIdRetencion" + Environment.NewLine;
                if (PPorBase)
                    Strsql += "ORDER BY Max(TblRetencionFte.Intbase) " + Environment.NewLine;
                else
                    Strsql += "ORDER BY Max(TblRetencionFte.IntPorcentaje) DESC" + Environment.NewLine;
            }

            try
            {
                return Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql).ToString();
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
                //return 0;
            }
        }

        public int GetRetencionFteCampoInteger(string PRetencion, string PCampo)
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Strsql = "select " + PCampo + Environment.NewLine;
            Strsql += "from tblretencionfte" + Environment.NewLine;
            Strsql += "where intidretencion = '" + PRetencion + "'" + Environment.NewLine;
            try
            {
                return Convert.ToInt32(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
                //return 0;
            }
        }

        public bool GetRetRegimenCampoBoolean(string PTercero, string PTransaccion, string PCampo)
        {
            try
            {
                byte PIntTerceroReg;
                // Dim PIntTerceroRes05 As Byte
                byte PIntTerceroRes07;
                byte PIntTerceroRes09;
                byte PIntTerceroGC;
                byte PintTerceroAR;
                string Strsql;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;

                DataTable datos_tercero = new DataTable();
                datos_tercero = GetTabla("TblTerceros", PTercero);

                PIntTerceroReg = Convert.ToByte(datos_tercero.Rows[0]["IntRegimen"]);
                PIntTerceroRes07 = Convert.ToByte(datos_tercero.Rows[0]["IntResp07"]);
                PIntTerceroRes09 = Convert.ToByte(datos_tercero.Rows[0]["IntResp09"]);
                PIntTerceroGC = Convert.ToByte(datos_tercero.Rows[0]["IntGranContribuyente"]);
                PintTerceroAR = Convert.ToByte(datos_tercero.Rows[0]["IntAutoRetenedor"]);

                Strsql = "select " + PCampo + Environment.NewLine;
                Strsql += "From TblRetRegimen " + Environment.NewLine;
                Strsql += "Where intempresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "And IntTransaccion = '" + PTransaccion + "'" + Environment.NewLine;
                Strsql += "And IntTerceroReg = " + PIntTerceroReg + Environment.NewLine;
                // Strsql += "And IntPersonaReg = " & PIntTipoPersonaReg & vbCrLf
                // Strsql += "And IntTerceroResp05 = " & PIntTerceroRes05 & vbCrLf
                Strsql += "And IntTerceroResp07 = " + PIntTerceroRes07 + Environment.NewLine;
                Strsql += "And IntTerceroResp09 = " + PIntTerceroRes09 + Environment.NewLine;
                Strsql += "And IntTerceroGranc = " + PIntTerceroGC + Environment.NewLine;
                Strsql += "And IntTerceroAutoR = " + PintTerceroAR + Environment.NewLine;

                return Convert.ToBoolean(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public bool HaceRetencionIcaTercero(string PstrTercero)
        {
            try
            {
                string Strsql;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                Strsql = "select IntRetenedorIca  from tblTerceros" + Environment.NewLine;
                Strsql += "Where StrIdTercero = '" + PstrTercero + "'" + Environment.NewLine;

                return Convert.ToBoolean(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public decimal GetRetencionFteCampoDouble(string PStrRetencion, string PCampo)
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Strsql = "select " + PCampo + Environment.NewLine;
            Strsql += "from tblretencionfte" + Environment.NewLine;
            Strsql += "where intidretencion = '" + PStrRetencion + "'" + Environment.NewLine;
            try
            {
                return Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
                //return 0;
            }
        }

        public DataTable GetProductoData(string codigo_producto, bool soloProducto, int tipoConsulta = 0, string linea = "*", string grupo = "*")
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            ObjAutenticacion auth = new ObjAutenticacion();
            auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
            auth.bd_servidor = autenticacion.BD_Servidor;
            auth.bd_nombre = autenticacion.BD_Nombre;
            auth.bd_usuario = autenticacion.BD_Usuario;
            auth.bd_clave = autenticacion.BD_Clave;
            auth.app_codigo = autenticacion.App_Codigo;
            auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
            auth.app_usuario = autenticacion.App_Usuario;
            auth.modo_control_serial = 0;

            Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, auth.app_codigo, auth.app_usuario);

            Strsql = "SELECT StrIdProducto" + Environment.NewLine;
            Strsql += ",StrDescripcion" + Environment.NewLine;
            Strsql += ",Strauxiliar" + Environment.NewLine;
            Strsql += ",StrCodAlterno" + Environment.NewLine;
            Strsql += ",StrLinea" + Environment.NewLine;
            Strsql += ",Strgrupo" + Environment.NewLine;
            Strsql += ",StrClase" + Environment.NewLine;
            Strsql += ",IntPrecio1" + Environment.NewLine;
            Strsql += ",IntPrecio2" + Environment.NewLine;
            Strsql += ",IntPrecio3" + Environment.NewLine;
            Strsql += ",IntPrecio4" + Environment.NewLine;
            Strsql += ",IntPrecio5" + Environment.NewLine;
            Strsql += ",IntPrecio6" + Environment.NewLine;
            Strsql += ",IntPrecio7" + Environment.NewLine;
            Strsql += ",IntPrecio8" + Environment.NewLine;
            Strsql += "FROM TblProductos" + Environment.NewLine;

            if (codigo_producto == "Todos")
            {
                return Cmd.SelectSqlDataSet(Strsql, "TB1").Tables[0];
            }

            if (soloProducto == true)
            {
                if (tipoConsulta == 0)
                {
                    Strsql += "WHERE StrIdProducto = '" + codigo_producto + "'" + Environment.NewLine;
                }
                else
                {
                    Strsql += "WHERE Strauxiliar = '" + codigo_producto + "'" + Environment.NewLine;
                }

                if (tipoConsulta == 3)
                {
                    Strsql += "OR StrIdProducto = '" + codigo_producto + "'" + Environment.NewLine;
                    Strsql += "OR StrCodAlterno = '" + codigo_producto + "'" + Environment.NewLine;
                }
            }
            else
            {
                Strsql += "WHERE 1 = 1" + Environment.NewLine;

                if (linea != string.Empty)
                {
                    Strsql += "AND StrLinea In (" + linea.Replace("\"", "'") + ")" + Environment.NewLine;
                }

                if (grupo != string.Empty)
                {
                    Strsql += "AND StrGrupo In (" + grupo.Replace("\"", "'") + ")" + Environment.NewLine;
                }
            }


            return Cmd.SelectSqlDataSet(Strsql, "TB1").Tables[0];
        }

        public DataTable ConsultarProductosConCampos(TblEmpresas obj_empresa, string bodega)
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
            bool ConsultaCostoEnF6 = false;
            bool UtilidadPonderada = false;

            ObjAutenticacion auth = new ObjAutenticacion();
            auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
            auth.bd_servidor = autenticacion.BD_Servidor;
            auth.bd_nombre = autenticacion.BD_Nombre;
            auth.bd_usuario = autenticacion.BD_Usuario;
            auth.bd_clave = autenticacion.BD_Clave;
            auth.app_codigo = autenticacion.App_Codigo;
            auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
            auth.app_usuario = autenticacion.App_Usuario;
            auth.modo_control_serial = 0;

            Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, auth.app_codigo, auth.app_usuario);
            try
            {

                Strsql = "Select NEWID() as IdSeguridad" + Environment.NewLine;
                Strsql += ",max(TblProductos.StrIdProducto) as Producto" + Environment.NewLine;
                Strsql += ",MAX(TblProductos.StrDescripcion) as Descripcion" + Environment.NewLine;

                //if (obj_empresa.BitProductoConsultaCodAlt)
                //{
                Strsql += ",MAX(TblProductos.StrCodAlterno) as CodigoAlt" + Environment.NewLine;
                //}

                if (obj_empresa.IntInformacionXempresa == 0)
                {
                    Strsql += "  ,MAX(TblSaldosInv.IntEmpresa) as Empresa" + Environment.NewLine;

                }

                Strsql += ",TblSaldosInv.IntBodega as Bodega" + Environment.NewLine;
                Strsql += ",SUM(TblSaldosInv.IntCantidadFinal) as Cantidad" + Environment.NewLine;
                Strsql += ",MAX(TblProductos.IntPrecio1) as Precio1" + Environment.NewLine;
                Strsql += ",MAX(TblProductos.IntPrecio2) as Precio2" + Environment.NewLine;


                //if (obj_empresa.IntF6TodasListas == 1)
                //{
                Strsql += ",MAX(TblProductos.IntPrecio3) as Precio3" + Environment.NewLine;
                Strsql += ",MAX(TblProductos.IntPrecio4) as Precio4" + Environment.NewLine;
                Strsql += ",MAX(TblProductos.IntPrecio5) as Precio5" + Environment.NewLine;
                Strsql += ",MAX(TblProductos.IntPrecio6) as Precio6" + Environment.NewLine;
                Strsql += ",MAX(TblProductos.IntPrecio7) as Precio7" + Environment.NewLine;
                Strsql += ",MAX(TblProductos.IntPrecio8) as Precio8" + Environment.NewLine;
                //}

                switch (obj_empresa.StrF8Dato1)
                {
                    case "Parametro1":

                        Strsql += ",Max(TblProdParametro1.StrDescripcion) as 'Campo1'" + Environment.NewLine;
                        break;

                    case "Costo":
                        Strsql += ",AVG(TblSaldosInv.intValorFinal) as 'Campo1'" + Environment.NewLine;
                        ConsultaCostoEnF6 = true;
                        break;

                    case "Ubicacion":
                        Strsql += ",MAX(TblMaximoMinimo.StrUbicacion) as 'Campo1'" + Environment.NewLine;
                        break;

                    case "Dato1":
                        Strsql += ",MAX(TblProductos.StrParam1) as 'Campo1'" + Environment.NewLine;
                        break;

                    case "Dato2":
                        Strsql += ",Max(TblProductos.StrParam2) as 'Campo1'" + Environment.NewLine;

                        break;

                        //case "Utilidad Ponderada":
                        //	//Cl_FuncionesBD.QryTmpProductos(Bodega);

                        //	if (obj_empresa.IntFormaCosteo == 0)
                        //	{
                        //		Strsql += ",CASE WHEN (MAX(TmpProductos.IntValorFinal) = 0) THEN 0 " + Environment.NewLine;
                        //		Strsql += "ELSE MAX((TblProductos.IntPrecio1 / NULLIF(TmpProductos.IntValorFinal,0)) - 1) END AS UtilidadPonderada" + Environment.NewLine;
                        //	}
                        //	else
                        //	{
                        //		Strsql += ",CASE WHEN MAX(TblProductos.IntPrecio1) = 0 THEN 0 " + Environment.NewLine;
                        //		Strsql += "ELSE MAX((TblProductos.IntPrecio1 - TmpProductos.IntValorFinal) / NULLIF(TblProductos.IntPrecio1,0)) END AS UtilidadPonderada" + Environment.NewLine;
                        //	}

                        //	ConsultaCostoEnF6 = true;
                        //	UtilidadPonderada = true;
                        //	break;
                }

                switch (obj_empresa.StrF8Dato2)
                {
                    case "Dato1":
                        Strsql += ",MAX(TblProductos.StrParam1) as 'Campo2'" + Environment.NewLine;
                        break;

                    case "Dato2":
                        Strsql += ",MAX(TblProductos.StrParam2) as 'Campo2'" + Environment.NewLine;
                        break;

                    case "Dato3":
                        Strsql += ",MAX(TblProductos.StrParam3) as 'Campo2'" + Environment.NewLine;
                        break;

                    case "Dato4":
                        Strsql += ",MAX(TblProductos.StrParam4) as 'Campo2'" + Environment.NewLine;
                        break;

                    case "Utilidad":
                        Strsql += ",MAX(TblProductos.IntPorcentaje) as 'Campo2'" + Environment.NewLine;
                        break;

                    case "Ubicacion":
                        Strsql += ",MAX(TblMaximoMinimo.StrUbicacion) as 'Campo2'" + Environment.NewLine;
                        break;
                }


                if (ConsultaCostoEnF6)
                {
                    Strsql += "FROM QrySaldosInv AS TblSaldosInv" + Environment.NewLine;
                }
                else
                {
                    Strsql += "FROM QrySaldosInvCant AS TblSaldosInv" + Environment.NewLine;
                }

                Strsql += "INNER JOIN TblProductos ON TblSaldosInv.StrProducto = TblProductos.StrIdProducto" + Environment.NewLine;
                Strsql += "INNER JOIN TblProdParametro1 ON TblProductos.StrPParametro1 = TblProdParametro1.StrIdPParametro1" + Environment.NewLine;
                Strsql += "LEFT JOIN TblMaximoMinimo ON TblSaldosInv.StrProducto = TblMaximoMinimo.StrProducto " +
                          "AND TblSaldosInv.IntBodega = TblMaximoMinimo.IntBodega" + Environment.NewLine;

                if (UtilidadPonderada)
                {
                    Strsql += "INNER JOIN TmpProductos ON TblSaldosInv.StrProducto = TmpProductos.StrProducto" + Environment.NewLine;
                }

                if (obj_empresa.IntInformacionXempresa == 1)
                {
                    Strsql += "WHERE TblSaldosInv.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                }
                else
                {
                    Strsql += "WHERE TblSaldosInv.IntEmpresa = TblSaldosInv.IntEmpresa" + Environment.NewLine;

                }
                string PLineas = PermisosExtras(5, 0, 0);
                if (PLineas != "NO")
                {
                    Strsql += "AND TblProductos.StrLinea IN(" + PLineas + ")" + Environment.NewLine;
                }

                Strsql += "AND TblSaldosInv.IntAno = " + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
                Strsql += "AND TblSaldosInv.IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;

                Strsql += "AND TblProductos.IntVigente <> 0" + Environment.NewLine;

                if (obj_empresa.IntF8SoloBodega == 1)
                {
                    Strsql += "AND TblSaldosInv.IntBodega = '" + bodega + "'" + Environment.NewLine;
                }
                else
                {
                    string PBodegas = PermisosExtras(3, 0, 0);
                    if (PBodegas != "NO")
                    {
                        Strsql += "AND TblSaldosInv.IntBodega IN(" + PBodegas + ")" + Environment.NewLine;
                    }
                }

                Strsql += "GROUP BY TblSaldosInv.StrProducto, TblSaldosInv.IntBodega" + Environment.NewLine;

                if (obj_empresa.IntF6ProdutosSinSaldo == 0)
                {
                    Strsql += "HAVING SUM(TblSaldosInv.IntCantidadFinal) > 0" + Environment.NewLine;
                }

                Strsql += "ORDER BY TblSaldosInv.StrProducto, TblSaldosInv.IntBodega" + Environment.NewLine;

                return Cmd.SelectSqlDataSet(Strsql, "TB1").Tables[0];
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public string PermisosExtras(int PTipo, int PTipoCampo, int PPerfil)
        {
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario); ;

            ObjAutenticacion auth = new ObjAutenticacion();
            auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
            auth.bd_servidor = autenticacion.BD_Servidor;
            auth.bd_nombre = autenticacion.BD_Nombre;
            auth.bd_usuario = autenticacion.BD_Usuario;
            auth.bd_clave = autenticacion.BD_Clave;
            auth.app_codigo = autenticacion.App_Codigo;
            auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
            auth.app_usuario = autenticacion.App_Usuario;
            auth.modo_control_serial = 0;

            Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, auth.app_codigo, auth.app_usuario);

            DataTable dt;
            string sql = "";
            int i, n;
            string ncampo = "";
            string Valores = "";

            // Si es string
            if (PTipoCampo == 0)
            {
                ncampo = "StrValor as Valor";
            }
            else
            {
                ncampo = "IntValor as Valor";
            }

            // Opciones x Perfil
            sql = "SELECT" + Environment.NewLine;
            sql += "TblOpcExtrasXPerfil." + ncampo + Environment.NewLine;
            sql += "FROM TblOpcExtrasXPerfil" + Environment.NewLine;
            sql += "INNER JOIN TblUsuariosXPerfil ON TblOpcExtrasXPerfil.Perfil = TblUsuariosXPerfil.Perfil" + Environment.NewLine;
            sql += "WHERE TblUsuariosXPerfil.Usuario='" + autenticacion.App_Usuario + "'" + Environment.NewLine;
            sql += "And IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
            sql += "And IntTipo=" + PTipo + Environment.NewLine;

            switch (PPerfil)
            {
                case 0:
                    break;
                case 1:
                    sql += "And TblOpcExtrasXPerfil.Activado = 1" + Environment.NewLine;
                    break;
                case 2:
                    sql += "And TblOpcExtrasXPerfil.Editar = 1" + Environment.NewLine;
                    break;
                case 3:
                    sql += "And TblOpcExtrasXPerfil.Ingresar = 1" + Environment.NewLine;
                    break;
                case 4:
                    sql += "And TblOpcExtrasXPerfil.Eliminar = 1" + Environment.NewLine;
                    break;
                case 5:
                    sql += "And TblOpcExtrasXPerfil.Anular = 1" + Environment.NewLine;
                    break;
                case 6:
                    sql += "And TblOpcExtrasXPerfil.Imprimir = 1" + Environment.NewLine;
                    break;
                case 7:
                    sql += "And TblOpcExtrasXPerfil.Gestion = 1" + Environment.NewLine;
                    break;
                default:
                    break;
            }

            sql += "UNION" + Environment.NewLine;

            // Opciones por usuario
            sql += "SELECT" + Environment.NewLine;
            sql += "TblOpcExtrasXUsuario." + ncampo + Environment.NewLine;
            sql += "FROM TblOpcExtrasXUsuario" + Environment.NewLine;
            sql += "WHERE Usuario='" + autenticacion.App_Usuario + "'" + Environment.NewLine;
            sql += "And IntEmpresa=" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
            sql += "And IntTipo=" + PTipo + Environment.NewLine;

            switch (PPerfil)
            {
                case 0:
                    break;
                case 1:
                    sql += "And TblOpcExtrasXUsuario.Activado = 1" + Environment.NewLine;
                    break;
                case 2:
                    sql += "And TblOpcExtrasXUsuario.Editar = 1" + Environment.NewLine;
                    break;
                case 3:
                    sql += "And TblOpcExtrasXUsuario.Ingresar = 1" + Environment.NewLine;
                    break;
                case 4:
                    sql += "And TblOpcExtrasXUsuario.Eliminar = 1" + Environment.NewLine;
                    break;
                case 5:
                    sql += "And TblOpcExtrasXUsuario.Anular = 1" + Environment.NewLine;
                    break;
                case 6:
                    sql += "And TblOpcExtrasXUsuario.Imprimir = 1" + Environment.NewLine;
                    break;
                case 7:
                    sql += "And TblOpcExtrasXUsuario.Gestion = 1" + Environment.NewLine;
                    break;
                default:
                    break;
            }

            dt = Cmd.SelectSqlDataSet(sql, "TB1").Tables[0]; ;
            n = (dt != null) ? dt.Rows.Count : 0;

            if (n > 0)
            {
                for (i = 0; i < n; i++)
                {
                    try
                    {
                        if (PTipoCampo == 0)
                        {
                            // String
                            Valores += "'" + Convert.ToString(dt.Rows[i]["Valor"]) + "',";
                        }
                        else
                        {
                            // Numérico
                            Valores += Convert.ToString(dt.Rows[i]["Valor"]) + ",";
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                }

                // Quitar la última coma
                Valores = Valores.Substring(0, Valores.Length - 1);
            }
            else
            {
                Valores = "NO";
            }

            return Valores;
        }
        #endregion


        #region Puntos
        public void ActualizaPuntosPeriodo(int PIntAno, int Pintperiodo, string PStrtercero = "*")
        {
            string Strsql;
            string Strsql2;
            string Linea = "";
            int CodErr = 0;
            int NumReg1 = 0;

            DataTable Dt = new DataTable();

            int i = 0;
            try
            {
                ObjAutenticacion auth = new ObjAutenticacion();
                auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
                auth.bd_servidor = autenticacion.BD_Servidor;
                auth.bd_nombre = autenticacion.BD_Nombre;
                auth.bd_usuario = autenticacion.BD_Usuario;
                auth.bd_clave = autenticacion.BD_Clave;
                auth.app_codigo = autenticacion.App_Codigo;
                auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
                auth.app_usuario = autenticacion.App_Usuario;
                auth.modo_control_serial = 0;

                Cl_Version.EstablecerConfiguracionRegional();

                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
                Cl_EjecutarSQL cmd = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);

                Strsql = "select StrTercero, SUM(IntPuntos) AS IntPuntos, datvencimientopuntos" + Environment.NewLine;
                Strsql += "FROM  TblDocumentos" + Environment.NewLine;
                Strsql += "where IntEmpresa=" + EmpresaActual + Environment.NewLine;
                Strsql += "and IntAno=" + PIntAno + Environment.NewLine;
                Strsql += "and IntPeriodo=" + Pintperiodo + Environment.NewLine;
                Strsql += "AND  IntDocumento NOT IN ( SELECT IntDocumento FROM TblPendientes)" + Environment.NewLine;

                if (PStrtercero != "*")
                {
                    Strsql += "and StrTercero='" + PStrtercero + "'" + Environment.NewLine;
                }

                Strsql += "GROUP BY StrTercero, datvencimientopuntos" + Environment.NewLine;
                Strsql += "HAVING (SUM(IntPuntos)  <> 0)" + Environment.NewLine;

                Dt = cmd.SelectSqlDataSet(Strsql, "TB1", true).Tables["TB1"];

                if (Dt.Rows.Count > 0)
                {
                    for (i = 0; i < Dt.Rows.Count; i++)
                    {

                        Strsql = "DISABLE TRIGGER ALL ON TblPuntos;" + Environment.NewLine;
                        Strsql += "INSERT INTO Tblpuntos(IntEmpresa, IntAno, IntPeriodo, DatFecha, StrTercero, IntPuntosPeriodo)" + Environment.NewLine;
                        Strsql += "SELECT " + EmpresaActual + Environment.NewLine;
                        Strsql += "," + PIntAno + Environment.NewLine;
                        Strsql += "," + Pintperiodo + Environment.NewLine;
                        Strsql += ", '" + Dt.Rows[i]["datvencimientopuntos"] + "'" + Environment.NewLine;
                        Strsql += ", '" + Dt.Rows[i]["StrTercero"] + "'" + Environment.NewLine;
                        Strsql += ", " + Dt.Rows[i]["IntPuntos"] + ";" + Environment.NewLine;
                        Strsql += "ENABLE TRIGGER ALL ON TblPuntos;" + Environment.NewLine;

                        cmd.EjecutarSqlRegistros(Strsql, ref Linea, ref CodErr, ref NumReg1);

                        Strsql2 = "Update TblPuntos" + Environment.NewLine;
                        Strsql2 += "set IntPuntosPeriodo = " + Dt.Rows[i]["IntPuntos"] + Environment.NewLine;
                        Strsql2 += "WHERE intEmpresa = " + EmpresaActual + Environment.NewLine;
                        Strsql2 += "And DatFecha = '" + Dt.Rows[i]["datvencimientopuntos"] + "'" + Environment.NewLine;
                        Strsql2 += "AND IntAno = " + PIntAno + Environment.NewLine;
                        Strsql2 += "AND IntPeriodo = " + Pintperiodo + Environment.NewLine;
                        Strsql2 += "And Strtercero = '" + Dt.Rows[i]["StrTercero"] + "'" + Environment.NewLine;

                        Cl_Funciones.EjecutaInstruccion(Strsql2, 1, conexion_sql);
                    }
                }
                GestionVistas.QryPuntos(auth);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public void ActualizaPuntosRedimidos(int PIntAno, int Pintperiodo, string PStrtercero = "*")
        {
            string Strsql;
            string Strsql1;
            string Strsql2;
            DataTable Dt = new DataTable();
            DataTable Dt1 = new DataTable();

            int i = 0;
            int j = 0;
            double PuntosRedim;
            try
            {
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
                Cl_EjecutarSQL cmd = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
                Cl_EjecutarSQL cmd1 = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);

                ActualizaPuntosPeriodo(PIntAno, Pintperiodo, PStrtercero);

                Strsql = "Update TblPuntos" + Environment.NewLine;
                Strsql += "set IntSaldoFinal =  (IntsaldoInicial + IntPuntosPeriodo  - (IntPuntosvencidos)) " + Environment.NewLine;
                Strsql += "WHERE intEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "AND IntAno = " + PIntAno + Environment.NewLine;
                Strsql += "AND IntPeriodo = " + Pintperiodo + Environment.NewLine;

                if (PStrtercero != "*")
                {
                    Strsql += "and StrTercero='" + PStrtercero + "'" + Environment.NewLine;
                }

                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                Strsql = " SELECT TblDocumentos.StrTercero, SUM(TblDocumentosPago.IntPuntos) AS IntPuntos" + Environment.NewLine;
                Strsql += "FROM  TblDocumentos" + Environment.NewLine;
                Strsql += "INNER JOIN TblDocumentosPago ON TblDocumentos.IntEmpresa = TblDocumentosPago.IntEmpresa AND TblDocumentos.IntTransaccion = TblDocumentosPago.IntTransaccion And TblDocumentos.IntDocumento = TblDocumentosPago.IntDocumento" + Environment.NewLine;
                Strsql += "where TblDocumentos.IntEmpresa=" + EmpresaActual + Environment.NewLine;
                Strsql += "and TblDocumentos.IntAno=" + PIntAno + Environment.NewLine;
                Strsql += "and TblDocumentos.IntPeriodo=" + Pintperiodo + Environment.NewLine;

                if (PStrtercero != "*")
                {
                    Strsql += "and TblDocumentos.StrTercero='" + PStrtercero + "'" + Environment.NewLine;
                }

                Strsql += "GROUP BY TblDocumentos.StrTercero" + Environment.NewLine;
                Strsql += "HAVING (SUM(TblDocumentosPago.IntPuntos)  <> 0)" + Environment.NewLine;

                Dt = cmd.SelectSqlDataSet(Strsql, "TB1", true).Tables["TB1"];

                if (Dt.Rows.Count > 0)
                {
                    for (i = 0; i < Dt.Rows.Count; i++)
                    {
                        PuntosRedim = Convert.ToDouble(Dt.Rows[i]["IntPuntos"]);
                        Strsql1 = "select intsaldofinal as saldofinal,datfecha,StrTercero" + Environment.NewLine;
                        Strsql1 += "FROM  TblPuntos" + Environment.NewLine;
                        Strsql1 += "where IntEmpresa=" + EmpresaActual + Environment.NewLine;
                        Strsql1 += "and IntAno=" + PIntAno + Environment.NewLine;
                        Strsql1 += "and IntPeriodo=" + Pintperiodo + Environment.NewLine;
                        Strsql1 += "and StrTercero='" + Dt.Rows[i]["StrTercero"] + "'" + Environment.NewLine;

                        Dt1 = cmd1.SelectSqlDataSet(Strsql1, "TB1P", true).Tables["TB1P"];

                        for (j = 0; j < Dt1.Rows.Count; j++)
                        {
                            if (PuntosRedim > 0)
                            {
                                Strsql2 = "Update TblPuntos" + Environment.NewLine;
                                if (PuntosRedim < Convert.ToDouble(Dt1.Rows[j]["saldofinal"]))
                                {
                                    Strsql2 += "set IntPuntosRedimidos = " + PuntosRedim + Environment.NewLine;
                                    Strsql2 += ",IntSaldofinal = " + (Convert.ToDouble(Dt1.Rows[j]["saldofinal"]) - PuntosRedim) + Environment.NewLine;
                                    PuntosRedim = 0;
                                }
                                else
                                {
                                    Strsql2 += "set IntPuntosRedimidos = " + Dt1.Rows[j]["saldofinal"] + Environment.NewLine;
                                    Strsql2 += ",IntSaldofinal = 0";
                                    PuntosRedim -= Convert.ToDouble(Dt1.Rows[j]["Saldofinal"]);
                                }

                                Strsql2 += "WHERE intEmpresa = " + EmpresaActual + Environment.NewLine;
                                Strsql2 += "And DatFecha ='" + Dt1.Rows[j]["datfecha"] + "'" + Environment.NewLine;
                                Strsql2 += "AND IntAno = " + PIntAno + Environment.NewLine;
                                Strsql2 += "AND IntPeriodo = " + Pintperiodo + Environment.NewLine;
                                Strsql2 += "And Strtercero ='" + Dt1.Rows[j]["StrTercero"] + "'" + Environment.NewLine;
                                Cl_Funciones.EjecutaInstruccion(Strsql2, 1, conexion_sql);
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public void ActualizaPuntosVencidos(int PIntAno, int Pintperiodo, string PStrtercero = "*")
        {
            string Strsql;
            DateTime FechaFinal = DateTime.Now;

            try
            {
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                Strsql = "Update TblPuntos" + Environment.NewLine;
                Strsql += "set IntSaldoFinal =  (IntsaldoInicial + IntPuntosPeriodo  - (IntPuntosRedimidos)) " + Environment.NewLine;
                Strsql += "WHERE intEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "AND IntAno = " + PIntAno + Environment.NewLine;
                Strsql += "AND IntPeriodo = " + Pintperiodo + Environment.NewLine;

                if (PStrtercero != "*")
                {
                    Strsql += "and StrTercero='" + PStrtercero + "'" + Environment.NewLine;
                }

                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);


                TblCalendarioAdm calendario = context.TblCalendarioAdm.Where(x => x.IntAno == PIntAno && x.IntPeriodo == Pintperiodo).FirstOrDefault();
                if (calendario != null)
                {
                    FechaFinal = calendario.DatFechaFinal.Value;
                }

                Strsql = "Update TblPuntos" + Environment.NewLine;
                Strsql += "set IntPuntosvencidos = IntsaldoFinal " + Environment.NewLine;
                Strsql += "Where DatFecha < '" + FechaFinal + "'" + Environment.NewLine;
                Strsql += "AND IntAno = " + PIntAno + Environment.NewLine;
                Strsql += "AND IntPeriodo = " + Pintperiodo + Environment.NewLine;
                Strsql += "AND intEmpresa = " + EmpresaActual + Environment.NewLine;

                if (PStrtercero != "*")
                {
                    Strsql += "and StrTercero='" + PStrtercero + "'" + Environment.NewLine;
                }

                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }
        public void ActualizaSaldoFinalPuntos(int PIntAno, int Pintperiodo, string PStrtercero = "*")
        {
            string Strsql;

            try
            {
                int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                Strsql = "Update TblPuntos" + Environment.NewLine;
                Strsql += "set IntSaldoFinal =  (IntsaldoInicial + IntPuntosPeriodo - (IntPuntosRedimidos) - (IntPuntosvencidos)) " + Environment.NewLine;
                Strsql += "WHERE intEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "AND IntAno = " + PIntAno + Environment.NewLine;
                Strsql += "AND IntPeriodo = " + Pintperiodo + Environment.NewLine;

                if (PStrtercero != "*")
                {
                    Strsql += "and StrTercero='" + PStrtercero + "'" + Environment.NewLine;
                }

                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
            }
            catch (Exception ex)
            {

                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public void GeneraPuntos(int PIntEmpresa, int PintAno, int PintPeriodo, string PStrtercero = "*", bool ActualizaPeridoActual = true)
        {
            string Strsql;
            int periodo;
            int ano;

            try
            {
                int empresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
                int periodosAno1 = GetAnoPeriodosAno(PintAno, Convert.ToByte(autenticacion.App_Codigo));
                int agnoActual = autenticacion.App_Parametros.UsuarioAnyo;
                int periodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

                Strsql = "delete from TblPuntos" + Environment.NewLine;
                Strsql += "Where intano = " + PintAno + Environment.NewLine;
                Strsql += "And intperiodo = " + PintPeriodo + Environment.NewLine;
                Strsql += "And intEmpresa = " + empresaActual + Environment.NewLine;

                if (PStrtercero != "*")
                {
                    Strsql += "and StrTercero='" + PStrtercero + "'" + Environment.NewLine;
                }
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                if (PintPeriodo != 1)
                {
                    ano = PintAno;
                    periodo = PintPeriodo - 1;
                }
                else
                {
                    ano = PintAno - 1;
                    periodo = periodosAno1;
                }

                // Actualiza puntos redimidos del periodo anterior
                ActualizaPuntosRedimidos(ano, periodo, PStrtercero);

                // Actualiza puntos vencidos en el periodo anterior
                ActualizaPuntosVencidos(ano, periodo, PStrtercero);

                // Actualiza el saldo final de puntos en el periodo anterior
                ActualizaSaldoFinalPuntos(ano, periodo, PStrtercero);

                // Inserta los saldos en el nuevo periodo
                Strsql = "insert into Tblpuntos(IntEmpresa, IntAno, IntPeriodo, DatFecha, StrTercero, IntsaldoInicial)" + Environment.NewLine;
                Strsql += "Select IntEmpresa" + Environment.NewLine;
                Strsql += "," + PintAno + Environment.NewLine;
                Strsql += "," + PintPeriodo + Environment.NewLine;
                Strsql += ",DatFecha" + Environment.NewLine;
                Strsql += ",StrTercero" + Environment.NewLine;
                Strsql += ",IntSaldoFinal" + Environment.NewLine;
                Strsql += "From TblPuntos" + Environment.NewLine;
                Strsql += "WHERE intEmpresa = " + PIntEmpresa + Environment.NewLine;
                Strsql += "AND IntAno = " + ano + Environment.NewLine;
                Strsql += "AND IntPeriodo = " + periodo + Environment.NewLine;
                Strsql += "AND IntSaldoFinal <>0 " + Environment.NewLine;

                if (PStrtercero != "*")
                {
                    Strsql += "and StrTercero='" + PStrtercero + "'" + Environment.NewLine;
                }

                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                // Actualiza el periodo actual
                if (ActualizaPeridoActual)
                {
                    ActualizaPuntosRedimidos(agnoActual, periodoActual, PStrtercero);
                    ActualizaPuntosVencidos(agnoActual, periodoActual, PStrtercero);
                    ActualizaSaldoFinalPuntos(agnoActual, periodoActual, PStrtercero);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public DataTable GetPuntosXProducto(string PProducto, string PTransaccion)
        {
            string Strsql;
            string Linea = string.Empty;
            string Grupo = string.Empty;
            DataTable Dt = new DataTable();

            Cl_EjecutarSQL cmd = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);

            DataTable datos_producto = new DataTable();
            datos_producto = GetTabla("TblProductos", PProducto);

            if (datos_producto.Rows.Count > 0)
            {
                Linea = datos_producto.Rows[0]["StrLinea"].ToString();
                Grupo = datos_producto.Rows[0]["StrGrupo"].ToString();
            }

            Strsql = "select IntValorTotal as Valor,IntCantidad as Puntos" + Environment.NewLine;
            Strsql += "from TblPuntosXProductos " + Environment.NewLine;
            Strsql += " where (StrProducto = '" + PProducto + "'" + Environment.NewLine;
            Strsql += "Or StrProducto = '*')" + Environment.NewLine;
            Strsql += "And (StrTransaccion = '" + PTransaccion + "'" + Environment.NewLine;
            Strsql += "Or StrTransaccion = '*')" + Environment.NewLine;
            Strsql += "And (StrGrupo = '" + Grupo + "'" + Environment.NewLine;
            Strsql += "Or StrGrupo = '*')" + Environment.NewLine;
            Strsql += "And (StrLinea = '" + Linea + "'" + Environment.NewLine;
            Strsql += "Or StrLinea = '*')" + Environment.NewLine;
            Strsql += "Order By StrProducto Desc" + Environment.NewLine;
            Strsql += ",StrGrupo Desc" + Environment.NewLine;
            Strsql += ",StrLinea Desc" + Environment.NewLine;

            try
            {
                return cmd.SelectSqlDataSet(Strsql, "TB1", true).Tables["TB1"];
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public double GetPuntosProductoCampo(byte PTipo, double PValorTotal, double PCantidad, string PProducto)
        {
            string Strsql = "";
            double ValorCampo;
            string Linea = string.Empty;
            string Grupo = string.Empty;

            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            DataTable datos_producto = new DataTable();
            datos_producto = GetTabla("TblProductos", PProducto);

            if (datos_producto.Rows.Count > 0)
            {
                Linea = datos_producto.Rows[0]["StrLinea"].ToString();
                Grupo = datos_producto.Rows[0]["StrGrupo"].ToString();
            }

            switch (PTipo)
            {
                case 1:
                    Strsql = "select IntValorTotal" + Environment.NewLine;
                    break;
                case 2:
                    Strsql = "select IntCantidad" + Environment.NewLine;
                    break;
            }

            Strsql += "from TblPuntosXProductos" + Environment.NewLine;
            Strsql += "where (StrProducto = '" + PProducto + "'" + Environment.NewLine;
            Strsql += "Or StrProducto = '*')" + Environment.NewLine;
            Strsql += "And (StrGrupo = '" + Grupo + "'" + Environment.NewLine;
            Strsql += "Or StrGrupo = '*')" + Environment.NewLine;
            Strsql += "And (StrLinea = '" + Linea + "'" + Environment.NewLine;
            Strsql += "Or StrLinea = '*')" + Environment.NewLine;
            Strsql += "Order By StrProducto Desc" + Environment.NewLine;
            Strsql += ",StrGrupo Desc" + Environment.NewLine;
            Strsql += ",StrLinea Desc" + Environment.NewLine;

            ValorCampo = Convert.ToDouble(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));

            if (ValorCampo > 0)
            {
                Strsql = "select IntPuntos" + Environment.NewLine;
                Strsql += "from TblPuntosXProductos" + Environment.NewLine;
                switch (PTipo)
                {
                    case 1:
                        Strsql += "where IntValorTotal <= " + PValorTotal.ToString().Replace(",", ".") + Environment.NewLine;
                        break;
                    case 2:
                        Strsql += "where IntCantidad <= " + PCantidad.ToString().Replace(",", ".") + Environment.NewLine;
                        break;
                }

                Strsql += "And (StrProducto = '" + PProducto + "'" + Environment.NewLine;
                Strsql += "Or StrProducto = '*')" + Environment.NewLine;
                Strsql += "And (StrGrupo = '" + Grupo + "'" + Environment.NewLine;
                Strsql += "Or StrGrupo = '*')" + Environment.NewLine;
                Strsql += "And (StrLinea = '" + Linea + "'" + Environment.NewLine;
                Strsql += "Or StrLinea = '*')" + Environment.NewLine;
                Strsql += "Order By StrProducto Desc" + Environment.NewLine;
                Strsql += ",StrGrupo Desc" + Environment.NewLine;
                Strsql += ",StrLinea Desc" + Environment.NewLine;

                try
                {
                    ValorCampo = Convert.ToDouble(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));
                }
                catch (Exception ex)
                {
                    throw new ApplicationException(ex.Message, ex.InnerException);
                }
            }
            else
            {
                ValorCampo = 0;
            }

            return ValorCampo;
        }
        /// <summary>
        /// Obtiene los puntos de un tercero según el tipo de consulta especificado.
        /// </summary>
        /// <param name="Ptercero">Código del tercero del cual se desea obtener los puntos.</param>
        /// <param name="Ptipo_consulta">Tipo de consulta a realizar:
        /// <item><description>1: puntosDisponibles.</description></item>
        /// <item><description>2: puntosVencidos</description></item>
        /// <item><description>3: puntosRedimidos.</description></item>
        /// <item><description>4: puntosRedimidos.</description></item>
        /// </param>
        /// <param name="proceso_puntos">Indica si se debe ejecutar el proceso de generación de puntos antes de realizar la consulta.</param>
        /// <returns>El número de puntos obtenidos según el tipo de consulta.</returns>
        public int ObtenerPuntos(string Ptercero, byte Ptipo_consulta, bool proceso_puntos = true)
        {
            string Strsql = string.Empty;
            string condicion = string.Empty;

            try
            {
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                if (proceso_puntos)
                    GeneraPuntos(autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, Ptercero, true);

                switch (Ptipo_consulta)
                {
                    case 1:
                        Strsql = "SELECT saldoFinal " + Environment.NewLine;

                        condicion = "AND IntAno =" + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
                        condicion += "AND IntPeriodo =" + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
                        break;
                    case 2:
                        Strsql = "SELECT COALESCE(Sum(IntPuntosvencidos),0) AS Puntosvencidos" + Environment.NewLine;
                        break;
                    case 3:

                        Strsql = "SELECT COALESCE(Sum(IntPuntosRedimidos),0) AS PuntosRed" + Environment.NewLine;
                        condicion = "HAVING (SUM(IntPuntosRedimidos) <> 0)" + Environment.NewLine;
                        break;
                    case 4:
                        Strsql = "SELECT IntPuntos as Puntos" + Environment.NewLine;
                        break;
                }

                if (Ptipo_consulta == 4)
                {
                    Strsql += "FROM QryPuntos" + Environment.NewLine;
                    Strsql += "WHERE StrTercero = '" + Ptercero + "'" + Environment.NewLine;
                    Strsql += "AND IntPuntos  > 0" + Environment.NewLine;
                }
                else
                {
                    Strsql += "FROM QrySaldosPuntos" + Environment.NewLine;
                    Strsql += "WHERE IntEmpresa =" + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
                    Strsql += "AND StrTercero ='" + Ptercero + "'" + Environment.NewLine;
                }

                var resp = Cl_FuncionesBD.RetornaSql(Strsql + condicion, conexion_sql, true);

                return Convert.ToInt32(resp);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public decimal GetProductoUltimoCosto(string StrCodProducto)
        {
            try
            {
                string Strsql;
                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

                Strsql = "select IntUltimocosto  from tblProductos " + Environment.NewLine;
                Strsql += "where StridProducto = '" + StrCodProducto + "'" + Environment.NewLine;
                Strsql += "And intkardex = 1" + Environment.NewLine;

                return Convert.ToDecimal(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public int GetBodegaListaPrecio(string PBodega)
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Strsql = "SELECT IntListaPrecio" + Environment.NewLine;
            Strsql += "FROM TblBodegas " + Environment.NewLine;
            Strsql += "Where IntIdBodega = '" + PBodega + "'" + Environment.NewLine;
            try
            {
                return Convert.ToInt32(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public int GetTerceroListaPrecio(string PTercero)
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Strsql = "SELECT TblTiposTercero.IntPrecio " + Environment.NewLine;
            Strsql += "FROM TblTiposTercero " + Environment.NewLine;
            Strsql += "INNER JOIN TblTerceros ON TblTiposTercero.IntIdTipoTercero = TblTerceros.IntTipoTercero " + Environment.NewLine;
            Strsql += "Where TblTerceros.StrIdTercero = '" + PTercero + "'" + Environment.NewLine;
            try
            {
                return Convert.ToInt32(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
                //return 0;
            }
        }

        public bool TieneEnsambleProducto(string PstrProducto)
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Strsql = "SELECT TblEnsamble.StrProductoPPal";
            Strsql = Strsql + " From TblEnsamble";
            Strsql = Strsql + " WHERE TblEnsamble.StrProductoPPal = '" + PstrProducto + "'";
            try
            {
                object valor = Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true);

                if (valor != null)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public DataTable PerfilesxUsuarios(string usuario)
        {
            string Strsql;

            ObjAutenticacion auth = new ObjAutenticacion();
            auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
            auth.bd_servidor = autenticacion.BD_Servidor;
            auth.bd_nombre = autenticacion.BD_Nombre;
            auth.bd_usuario = autenticacion.BD_Usuario;
            auth.bd_clave = autenticacion.BD_Clave;
            auth.app_codigo = autenticacion.App_Codigo;
            auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
            auth.app_usuario = autenticacion.App_Usuario;
            auth.modo_control_serial = 0;

            Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, auth.app_codigo, auth.app_usuario);
            Strsql = "SELECT Perfil " + Environment.NewLine;
            Strsql += "FROM TblUsuariosXPerfil" + Environment.NewLine;
            Strsql += "WHERE Usuario = '" + usuario + "'" + Environment.NewLine;

            return Cmd.SelectSqlDataSet(Strsql, "TB1").Tables[0];
        }

        #endregion

        #region insertarFormasDePago

        public dynamic GetSqlTotalDetallePagoDocumentoPos(string PTransaccion, int PDoc, bool Diferentecredito = false, int FPago = 5, int TipoConsulta = 1)
        {
            string StrSql;
            string tipoOperacion;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);


            ObjAutenticacion auth = new ObjAutenticacion();
            auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
            auth.bd_servidor = autenticacion.BD_Servidor;
            auth.bd_nombre = autenticacion.BD_Nombre;
            auth.bd_usuario = autenticacion.BD_Usuario;
            auth.bd_clave = autenticacion.BD_Clave;
            auth.app_codigo = autenticacion.App_Codigo;
            auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
            auth.app_usuario = autenticacion.App_Usuario;
            auth.modo_control_serial = 0;

            Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, auth.app_codigo, auth.app_usuario);

            StrSql = "SELECT" + Environment.NewLine;

            if (TipoConsulta == 2)
            {
                StrSql += "CAST(fp.IntFpGrupo AS smallint) AS Grupo," + Environment.NewLine;

            }

            StrSql += " SUM(IntValor) as Valor" + Environment.NewLine;
            StrSql += "FROM TblDocumentosPago doc" + Environment.NewLine;
            StrSql += " INNER JOIN TblFormasdePago fp on doc.IntForPago = fp.IntIdFormaPago" + Environment.NewLine;
            StrSql += "WHERE IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
            StrSql += "AND IntTransaccion = '" + PTransaccion + "'" + Environment.NewLine;
            StrSql += "AND IntDocumento = " + PDoc + Environment.NewLine;

            if (Diferentecredito)
            {
                tipoOperacion = "<>";
            }
            else
            {
                tipoOperacion = "=";
            }

            // Se valida para que tome las formas de pago diferentes a crédito
            if (FPago != 0)
            {
                if (TipoConsulta == 2)
                {
                    StrSql += "AND (fp.IntFpGrupo " + tipoOperacion + " 10 or fp.IntFpGrupo " + tipoOperacion + " 5) " + Environment.NewLine;
                    StrSql += "Group by IntFpGrupo" + Environment.NewLine;
                }
                else
                {
                    StrSql += "AND fp.IntFpGrupo " + tipoOperacion + " " + FPago + Environment.NewLine;
                }
            }


            try
            {
                if (TipoConsulta == 2)
                {
                    return Cmd.SelectSqlDataSet(StrSql, "TB1").Tables[0];
                }
                else
                {
                    return Convert.ToInt32(Cl_FuncionesBD.RetornaSql(StrSql, conexion_sql, true));
                }

            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("DBNull"))
                {
                    return 0;
                }

                throw ex;
            }
        }
        #endregion

        #region EstadoDeCaja

        public DataTable GetVentasxGrupo(string caja, int grupo = 0)
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            ObjAutenticacion auth = new ObjAutenticacion();
            auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
            auth.bd_servidor = autenticacion.BD_Servidor;
            auth.bd_nombre = autenticacion.BD_Nombre;
            auth.bd_usuario = autenticacion.BD_Usuario;
            auth.bd_clave = autenticacion.BD_Clave;
            auth.app_codigo = autenticacion.App_Codigo;
            auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
            auth.app_usuario = autenticacion.App_Usuario;
            auth.modo_control_serial = 0;

            Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, auth.app_codigo, auth.app_usuario);

            //Strsql = ";WITH SumasPago AS (" + Environment.NewLine;
            //Strsql += "SELECT IntEmpresa, IntTransaccion, " + Environment.NewLine;
            //Strsql += "IntDocumento, SUM(IntValor) AS TotalPagos" + Environment.NewLine;
            //Strsql += "FROM TblDocumentosPago" + Environment.NewLine;
            //Strsql += "GROUP BY IntEmpresa, IntTransaccion, IntDocumento)" + Environment.NewLine;
            Strsql = "SELECT TblFormasdePago.IntFpGrupo As Grupo," + Environment.NewLine;
            Strsql += "TblDocumentos.inttransaccion As Transaccion," + Environment.NewLine;
            Strsql += "TblDocumentos.intdocumento As Documento," + Environment.NewLine;
            Strsql += "TblDocumentos.strtercero As Tercero," + Environment.NewLine;
            Strsql += "SUM((TblDocumentosPago.IntValor * TblTransacciones.IntOperacionDoc)) -" + Environment.NewLine;
            Strsql += "SUM(CASE WHEN TblFormasdePago.IntFpGrupo = 1 THEN TblDocumentos.IntCambio ELSE 0 END) AS Valor" + Environment.NewLine;
            Strsql += "FROM TblDocumentosPago INNER JOIN TblDocumentos ON TblDocumentosPago.IntDocumento = TblDocumentos.IntDocumento AND TblDocumentosPago.IntTransaccion = TblDocumentos.IntTransaccion AND TblDocumentosPago.IntEmpresa = TblDocumentos.IntEmpresa " + Environment.NewLine;
            // Strsql += "INNER JOIN SumasPago ON SumasPago.IntDocumento = TblDocumentosPago.IntDocumento AND SumasPago.TotalPagos = (TblDocumentos.IntTotal + TblDocumentos.IntCambio)" + Environment.NewLine;
            Strsql += "INNER JOIN TblFormasdePago ON TblDocumentosPago.IntForPago = TblFormasdePago.IntidFormaPago" + Environment.NewLine;
            Strsql += "INNER JOIN TblCajas ON TblDocumentos.IntCaja = TblCajas.StrIdCaja AND TblDocumentos.IntTurno = TblCajas.Intturno" + Environment.NewLine;
            Strsql += "INNER JOIN TblTransacciones ON TblDocumentosPago.IntTransaccion = TblTransacciones.IntIdTransaccion AND TblDocumentosPago.IntEmpresa = TblTransacciones.IntEmpresa" + Environment.NewLine;
            Strsql += "WHERE TblCajas.StrIdCaja = '" + caja + "'" + Environment.NewLine;
            Strsql += "AND TblDocumentos.IntDocumento NOT IN (SELECT IntDocumento FROM TblPendientes)" + Environment.NewLine;
            Strsql += "AND TblDocumentos.Impresiones > 0" + Environment.NewLine;
            Strsql += "AND TblDocumentos.IntCambio >= 0" + Environment.NewLine;
            Strsql += "AND TblTransacciones.IntRevCartera = 0" + Environment.NewLine;

            if (grupo == -1)
            {
                Strsql += "AND TblTransacciones.IntFactura = 1" + Environment.NewLine;
            }
            else
            {
                Strsql += "AND TblTransacciones.IntTipoPago = 0" + Environment.NewLine;
                Strsql += "AND TblTransacciones.IntOperacionDoc = 1" + Environment.NewLine;
            }


            if (grupo > 0)
            {
                Strsql += "AND TblFormasdePago.IntFpGrupo = " + grupo + Environment.NewLine;
            }
            Strsql += "GROUP BY TblFormasdePago.IntFpGrupo,TblDocumentos.inttransaccion,TblDocumentos.intdocumento, TblDocumentos.strtercero" + Environment.NewLine;

            return Cmd.SelectSqlDataSet(Strsql, "TB1").Tables[0];
        }

        public DataTable GetBasesxGrupo(string caja, int grupo = 0)
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
            string turno = GetCajaTurno(caja);

            ObjAutenticacion auth = new ObjAutenticacion();
            auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
            auth.bd_servidor = autenticacion.BD_Servidor;
            auth.bd_nombre = autenticacion.BD_Nombre;
            auth.bd_usuario = autenticacion.BD_Usuario;
            auth.bd_clave = autenticacion.BD_Clave;
            auth.app_codigo = autenticacion.App_Codigo;
            auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
            auth.app_usuario = autenticacion.App_Usuario;
            auth.modo_control_serial = 0;

            Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, auth.app_codigo, auth.app_usuario);

            Strsql = "SELECT TblDetalleMovCaja.IntidRegCaja, TblDetalleMovCaja.IntValor As Valor," + Environment.NewLine;
            Strsql += "1 As Grupo" + Environment.NewLine;
            Strsql += "FROM TblDetalleMovCaja" + Environment.NewLine;
            Strsql += "INNER JOIN TblMovimientosCaja ON TblDetalleMovCaja.IntIdRegCaja = TblMovimientosCaja.IntIdRegistroCaja" + Environment.NewLine;
            Strsql += "WHERE TblMovimientosCaja.StrIdCaja = '" + caja + "'" + Environment.NewLine;
            Strsql += "AND TblDetalleMovCaja.IntTipo = 0" + Environment.NewLine;
            Strsql += "AND TblDetalleMovCaja.IntidRegCaja = " + turno + Environment.NewLine;

            //Se comenta ya que el grupo siempre es 1
            //if (grupo != 0)
            //{
            //    Strsql += "AND TblFormasdePago.IntFpGrupo = " + grupo + Environment.NewLine;
            //}

            return Cmd.SelectSqlDataSet(Strsql, "TB1").Tables[0];
        }
        public DataTable GetRecaudosxGrupo(string caja, int tipo, int grupo = 0)
        {
            string Strsql;
            string turno = GetCajaTurno(caja);

            if (turno == "0")
            {
                turno = "-999";
            }

            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            ObjAutenticacion auth = new ObjAutenticacion();
            auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
            auth.bd_servidor = autenticacion.BD_Servidor;
            auth.bd_nombre = autenticacion.BD_Nombre;
            auth.bd_usuario = autenticacion.BD_Usuario;
            auth.bd_clave = autenticacion.BD_Clave;
            auth.app_codigo = autenticacion.App_Codigo;
            auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
            auth.app_usuario = autenticacion.App_Usuario;
            auth.modo_control_serial = 0;

            Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, auth.app_codigo, auth.app_usuario);

            Strsql = "SELECT TblFormasdePago.IntFpGrupo AS Grupo," + Environment.NewLine;
            Strsql += "CAST(TblDocPagos.IntTipoRecibo AS VARCHAR(20)) AS [TipoRecibo]," + Environment.NewLine;
            Strsql += "CAST(TblDocPagos.IntRecibo AS VARCHAR(20)) AS Recibo," + Environment.NewLine;
            Strsql += "TblDocPagos.StrTercero AS Tercero," + Environment.NewLine;
            Strsql += "(TblForPagos.IntValor) AS Valor" + Environment.NewLine;

            if (tipo == -1)
            {
                Strsql += ",'Egreso' AS [TipoMovimiento]" + Environment.NewLine;

            }

            Strsql += "FROM TblForPagos" + Environment.NewLine;
            Strsql += "INNER JOIN TblDocPagos ON TblForPagos.IntEmpresa = TblDocPagos.IntEmpresa AND TblForPagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo AND TblForPagos.IntRecibo = TblDocPagos.IntRecibo" + Environment.NewLine;
            Strsql += "INNER JOIN TblTransacciones ON TblDocPagos.IntEmpresa = TblTransacciones.IntEmpresa AND TblDocPagos.IntTipoRecibo = TblTransacciones.IntIdTransaccion" + Environment.NewLine;
            Strsql += "INNER JOIN TblFormasdePago ON TblForPagos.IntForPago = TblFormasdePago.IntIdFormaPago" + Environment.NewLine;
            Strsql += "WHERE TblDocPagos.IntEmpresa = 1" + Environment.NewLine;
            Strsql += "AND IntTurno = " + turno + Environment.NewLine;
            Strsql += "AND IntCuadre = " + tipo + Environment.NewLine;

            if (grupo != 0)
            {
                Strsql += "AND TblFormasdePago.IntFpGrupo = " + grupo + Environment.NewLine;
            }

            if (tipo == -1)
            {
                Strsql += "UNION ALL" + Environment.NewLine;
                Strsql += "SELECT TblFormasdePago.IntFpGrupo AS Grupo," + Environment.NewLine;
                Strsql += "CAST('-' AS VARCHAR(20)) AS [TipoRecibo]," + Environment.NewLine;
                Strsql += "CAST('-' AS VARCHAR(20)) AS Recibo," + Environment.NewLine;
                Strsql += "TblDetalleMovCaja.StrIdUsuario AS Tercero," + Environment.NewLine;
                Strsql += "TblDetalleMovCaja1.IntValor AS Valor," + Environment.NewLine;
                Strsql += "'Retiro' AS [TipoMovimiento]" + Environment.NewLine;
                Strsql += "FROM TblDetalleMovCaja1" + Environment.NewLine;
                Strsql += "INNER JOIN TblDetalleMovCaja ON TblDetalleMovCaja1.IdDetReg = TblDetalleMovCaja.IdDetReg" + Environment.NewLine;
                Strsql += "INNER JOIN TblMovimientosCaja ON TblDetalleMovCaja.IntIdRegCaja = TblMovimientosCaja.IntIdRegistroCaja" + Environment.NewLine;
                Strsql += "INNER JOIN TblFormasdePago ON TblDetalleMovCaja1.IntFormaPago = TblFormasdePago.IntIdFormaPago" + Environment.NewLine;
                Strsql += "WHERE TblMovimientosCaja.StrIdCaja = '" + caja + "'" + Environment.NewLine;
                Strsql += "AND (TblDetalleMovCaja.IntTipo = 1 OR TblDetalleMovCaja.IntTipo = 2)" + Environment.NewLine;
                Strsql += "AND TblDetalleMovCaja.IntidRegCaja = " + turno + Environment.NewLine;

                if (grupo != 0)
                {
                    Strsql += "AND TblFormasdePago.IntFpGrupo = " + grupo + Environment.NewLine;
                }
            }



            return Cmd.SelectSqlDataSet(Strsql, "TB1").Tables[0];
        }

        public DataTable GetDevolucionesxGrupo(string caja, int tipo, int grupo = 0)
        {
            string Strsql;
            string turno = GetCajaTurno(caja);
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            ObjAutenticacion auth = new ObjAutenticacion();
            auth.empresa_identificacion = autenticacion.Empresa_Identificacion;
            auth.bd_servidor = autenticacion.BD_Servidor;
            auth.bd_nombre = autenticacion.BD_Nombre;
            auth.bd_usuario = autenticacion.BD_Usuario;
            auth.bd_clave = autenticacion.BD_Clave;
            auth.app_codigo = autenticacion.App_Codigo;
            auth.app_edicion_codigo = autenticacion.App_Edicion_Codigo;
            auth.app_usuario = autenticacion.App_Usuario;
            auth.modo_control_serial = 0;

            Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, auth.app_codigo, auth.app_usuario);

            Strsql = "SELECT TblFormasdePago.IntFpGrupo As Grupo," + Environment.NewLine;
            Strsql += "TblDocumentos.inttransaccion As Transaccion," + Environment.NewLine;
            Strsql += "TblDocumentos.intdocumento As Documento," + Environment.NewLine;
            Strsql += "TblDocumentos.strTercero As Tercero," + Environment.NewLine;
            Strsql += "TblDocumentosPago.IntValor * TblTransacciones.IntOperacionDoc As Valor" + Environment.NewLine;
            Strsql += "From TblDocumentos" + Environment.NewLine;
            Strsql += "INNER JOIN TblTransacciones ON TblTransacciones.IntidTransaccion = TblDocumentos.IntTransaccion and TblTransacciones.IntEmpresa = TblDocumentos.IntEmpresa" + Environment.NewLine;
            Strsql += "INNER JOIN TblDocumentosPago ON TblDocumentos.IntEmpresa = TblDocumentosPago.IntEmpresa and TblDocumentos.IntTransaccion = TblDocumentosPago.IntTransaccion AND TblDocumentos.IntDocumento = TblDocumentosPago.IntDocumento" + Environment.NewLine;
            Strsql += "INNER JOIN TblFormasdePago ON TblDocumentosPago.IntForPago = TblFormasdePago.IntIdFormaPago" + Environment.NewLine;
            Strsql += "WHERE TblDocumentos.IntEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
            Strsql += "AND IntAno = " + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
            Strsql += "AND IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
            Strsql += "AND IntTurno= " + turno + Environment.NewLine;
            Strsql += "AND IntCaja='" + caja + "'" + Environment.NewLine;
            Strsql += "AND TblTransacciones.IntTipoPago = 1" + Environment.NewLine;
            Strsql += "AND TblTransacciones.IntRevCartera = 1" + Environment.NewLine;

            if (tipo != 0)
            {
                Strsql += "AND TblTransacciones.IntOperacionDoc = " + tipo + Environment.NewLine;
            }

            if (grupo != 0)
            {
                Strsql += "AND TblFormasdePago.IntFpGrupo = " + grupo + Environment.NewLine;
            }

            return Cmd.SelectSqlDataSet(Strsql, "TB1").Tables[0];
        }

        #endregion
    }
}
