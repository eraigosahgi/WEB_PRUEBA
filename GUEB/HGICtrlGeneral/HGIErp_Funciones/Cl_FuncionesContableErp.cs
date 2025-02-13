using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.HGIErp_Funciones
{
    public class Cl_FuncionesContableErp : BaseObject<TblEmpresas>
    {
        public Cl_FuncionesContableErp(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        public void Cierre_Anual(string Grupo, string PComprobante, long PDocumento, DateTime Fecha_Proceso, bool Detalle, string Tercero, string Descripcion_Detalle)
        {
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;
            int ModoActual = autenticacion.App_Parametros.UsuarioModoContable;
            Cl_FuncionesBDErp _ctrl_funbderp = new Cl_FuncionesBDErp(autenticacion);

            try
            {
                if (_ctrl_funbderp.GetPeriodoAbierto(AgnoActual, PeriodoActual, false, true) == false)
                {
                    return;
                }

                if (_ctrl_funbderp.ValidaDocCon(PComprobante, PDocumento) == true)
                {
                    throw new ApplicationException("Documento ya existe");
                }

                if (_ctrl_funbderp.ValidaFechaPeriodo(Fecha_Proceso, true) == false)
                {
                    return;
                }

                Strsql = "INSERT INTO TblConDocumentos ( IntEmpresa, StrComprobante, IntDocumento, IntAno, IntPeriodo, DatFecha, IntTipo )" + Environment.NewLine;
                Strsql += "  SELECT " + EmpresaActual + " AS Expr1," + Environment.NewLine;
                Strsql += "'" + PComprobante + "' AS Expr2," + Environment.NewLine;
                Strsql += PDocumento + " AS Expr3," + Environment.NewLine;
                Strsql += AgnoActual + " AS Expr4," + Environment.NewLine;
                Strsql += PeriodoActual + " AS Expr5," + Environment.NewLine;
                Strsql += "'" + Fecha_Proceso + "' AS Expr6," + Environment.NewLine;
                Strsql += "0 AS Expr7" + Environment.NewLine;
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                Strsql = "Select IntId as Id" + Environment.NewLine;
                Strsql += ",IntEmpresa as Empresa" + Environment.NewLine;
                Strsql += ",StrCInicial as CuentaInicial" + Environment.NewLine;
                Strsql += ",StrCFinal as CuentaFinal" + Environment.NewLine;
                Strsql += ",IntTipo as N" + Environment.NewLine;
                Strsql += ",StrCDestino as CuentaDestino" + Environment.NewLine;
                Strsql += ",IntVisible as Visible" + Environment.NewLine;
                Strsql += ",IntGrupo as Grupo" + Environment.NewLine;
                Strsql += "From TblParCierreAnual " + Environment.NewLine;
                Strsql += "Where IntGrupo = '" + Grupo + "'" + Environment.NewLine;
                Strsql += "And IntvISIBLE = 1" + Environment.NewLine;
                Strsql += "And IntModo = " + ModoActual + Environment.NewLine;

                string MstrCuentaI, MstrCuentaF, MstrCuentaGenerar;
                Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
                DataTable Lector = new DataTable();
                Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables[0];

                int J;
                J = 0;
                for (J = 0; J < Lector.Rows.Count; J++)
                {
                    try
                    {
                        MstrCuentaI = Lector.Rows[J]["CuentaInicial"].ToString();
                        MstrCuentaF = Lector.Rows[J]["CuentaFinal"].ToString();
                        MstrCuentaGenerar = Lector.Rows[J]["CuentaDestino"].ToString();

                        //if (ChkCruzar.Checked)
                        //{
                        //    CuentasAplicar(MstrCuentaI, MstrCuentaF, MstrCuentaGenerar, 1, Tercero);
                        //}
                        //else
                        //{
                        CuentasAplicar(MstrCuentaI, MstrCuentaF, MstrCuentaGenerar, 0, "0", Detalle, Tercero, PComprobante, PDocumento, Descripcion_Detalle, Fecha_Proceso);
                        //}
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        private void CuentasAplicar(string PStrCuentaI, string PstrcuentaF, string PstrcuentaDestino, byte PbytTipo, string PrStrTercero1, bool Detalle, string Tercero, string PComprobante, long PDocumento, string Descripcion_Detalle, DateTime Fecha_Proceso)
        {
            string Strsql;
            string Pstrcuenta;
            string PstrTercero;
            string PstrSucursal;
            string PstrCCosto;
            string PstrSubCCosto;
            string PstrReferencia;
            string PstrActivo;
            double PIntValor;
            double IntValorI;
            byte PbytNaturaleza;
            byte PbytNaturalezaC;

            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;
            int ModoActual = autenticacion.App_Parametros.UsuarioModoContable;
            string PlanContable = (ModoActual == 1) ? "TblPlanContableNIIF" : "TblPlanContablePCGA";

            try
            {
                IntValorI = GetSaldoRangoCuentasPeriodo(AgnoActual, PeriodoActual, PStrCuentaI, PstrcuentaF);

                Strsql = "Select tblconsaldos.IntEmpresa as Empresa" + Environment.NewLine;
                Strsql += ",IntAno" + Environment.NewLine;
                Strsql += ",IntPeriodo" + Environment.NewLine;
                Strsql += ",StrCuenta as Cuenta" + Environment.NewLine;
                Strsql += ",StrTercero as Tercero" + Environment.NewLine;
                Strsql += ",StrSucursal as Sucursal" + Environment.NewLine;
                Strsql += ",StrCCosto as CCosto" + Environment.NewLine;
                Strsql += ",StrSubCCosto as SubCCosto" + Environment.NewLine;
                Strsql += ",StrReferencia as Referencia" + Environment.NewLine;
                Strsql += ",StrActivo as Activo" + Environment.NewLine;
                Strsql += ",DatFecha" + Environment.NewLine;
                Strsql += ",IntSaldoAnt" + Environment.NewLine;
                Strsql += ",IntDebito" + Environment.NewLine;
                Strsql += ",IntCredito" + Environment.NewLine;
                Strsql += ",IntSaldo as Saldo" + Environment.NewLine;
                Strsql += ",IntValor" + Environment.NewLine;

                if (ModoActual == 1)
                    Strsql += "FROM QryConSaldosNIIF as TblConSaldos" + Environment.NewLine;
                else
                    Strsql += "FROM QryConSaldosPCGA as TblConSaldos" + Environment.NewLine;

                Strsql += "INNER JOIN " + PlanContable + " as TblPlanContable ON Tblconsaldos.Intempresa = TblPlancontable.Intempresa and TblPlanContable.StrIdCuenta = tblConSaldos.StrCuenta" + Environment.NewLine;
                Strsql += "WHERE tblconsaldos.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "And tblconsaldos.IntAno = " + AgnoActual + Environment.NewLine;
                Strsql += "And tblconsaldos.IntPeriodo = " + PeriodoActual + Environment.NewLine;
                Strsql += "And tblconsaldos.StrCuenta >= '" + PStrCuentaI + "'" + Environment.NewLine;
                Strsql += "And tblconsaldos.StrCuenta <= '" + PstrcuentaF + "'" + Environment.NewLine;
                if (PbytTipo == 1)
                    Strsql += "And tblconsaldos.StrTercero = '" + PrStrTercero1 + "'" + Environment.NewLine;

                Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario);
                DataTable Lector = new DataTable();
                Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables[0];

                int J;
                for (J = 0; J < Lector.Rows.Count; J++)
                {
                    try
                    {
                        Pstrcuenta = Lector.Rows[J]["Cuenta"].ToString();
                        PstrTercero = Lector.Rows[J]["Tercero"].ToString();
                        PstrSucursal = Lector.Rows[J]["Sucursal"].ToString();
                        PstrCCosto = Lector.Rows[J]["CCosto"].ToString();
                        PstrSubCCosto = Lector.Rows[J]["SubCCosto"].ToString();
                        PstrReferencia = Lector.Rows[J]["Referencia"].ToString();
                        PstrActivo = Lector.Rows[J]["Activo"].ToString();

                        if (Convert.ToDouble(Lector.Rows[J]["Saldo"]) < 0)
                        {
                            PbytNaturaleza = 1;
                            PbytNaturalezaC = 2;
                        }
                        else
                        {
                            PbytNaturaleza = 2;
                            PbytNaturalezaC = 1;
                        }

                        try
                        {
                            PIntValor = Math.Abs(Convert.ToDouble(Lector.Rows[J]["Saldo"]));
                        }
                        catch (Exception ex)
                        {
                            PIntValor = 0;
                        }

                        GeneraValores(Pstrcuenta, PstrTercero, PstrSucursal, PstrCCosto, PstrSubCCosto, PstrReferencia, PIntValor, PstrcuentaDestino, PbytNaturaleza, PstrActivo, PComprobante, PDocumento, Descripcion_Detalle, Fecha_Proceso);

                        if (Detalle)
                        {
                            GeneraValores(PstrcuentaDestino, PstrTercero, PstrSucursal, PstrCCosto, PstrSubCCosto, PstrReferencia, PIntValor, PstrcuentaDestino, PbytNaturalezaC, PstrActivo, PComprobante, PDocumento, Descripcion_Detalle, Fecha_Proceso);
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }

                if (IntValorI > 0)
                    PbytNaturaleza = 1;
                else
                    PbytNaturaleza = 2;

                IntValorI = Math.Abs(IntValorI);

                if (PbytTipo == 0)
                {
                    if (!Detalle)
                    {
                        GeneraValores(PstrcuentaDestino, Tercero, "0", "0", "0", "0", IntValorI, PstrcuentaDestino, PbytNaturaleza, "0", PComprobante, PDocumento, Descripcion_Detalle, Fecha_Proceso);
                    }
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public double GetSaldoRangoCuentasPeriodo(int PintAno, int PintPeriodo, string PStrCuentaI, string PstrcuentaF)
        {
            string Strsql;
            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int ModoActual = autenticacion.App_Parametros.UsuarioModoContable;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            Strsql = "SELECT   COALESCE(Sum(tblConSaldos.IntSaldo),0) AS SumaDeIntSaldo" + Environment.NewLine;

            if (ModoActual == 1)
                Strsql += "From QryConsaldosNIIF as TblConsaldos" + Environment.NewLine;
            else
                Strsql += "From QryConsaldosPCGA as TblConsaldos" + Environment.NewLine;

            Strsql += "Where tblConSaldos.IntEmpresa = " + EmpresaActual + Environment.NewLine;
            Strsql += "AND tblConSaldos.IntAno = " + PintAno + Environment.NewLine;
            Strsql += "AND tblConSaldos.IntPeriodo = " + PintPeriodo + Environment.NewLine;
            Strsql += "AND tblConSaldos.StrCuenta >= '" + PStrCuentaI + "'" + Environment.NewLine;
            Strsql += "And tblConSaldos.StrCuenta <= '" + PstrcuentaF + "'" + Environment.NewLine;

            try
            {
                return Convert.ToDouble(Cl_FuncionesBD.RetornaSql(Strsql, conexion_sql, true));
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public void GeneraValores(string Pstrcuenta, string PstrTercero, string PstrSucursal, string PstrCCosto, string PstrSubCCosto, string PstrReferencia, double PIntValor, string PstrCuentaGenerar, byte PBytNaturaleza, string PstrActivo, string PComprobante, long PDocumento, string Descripcion_Detalle, DateTime Fecha_Proceso)
        {
            string PStrSql;
            string Strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
            string PstrTercero2 = "0";
            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int ModoActual = autenticacion.App_Parametros.UsuarioModoContable;

            try
            {
                Pstrcuenta = Cl_FuncionesTexto.ReemplazaCaracter(Pstrcuenta, " ", "");

                Strsql = "SELECT " + EmpresaActual;
                Strsql += "," + "'" + PComprobante + "'";
                Strsql += "," + PDocumento;

                if (ModoActual == 1)
                {
                    Strsql += ",'0'";
                    Strsql += ",'" + Pstrcuenta + "'";
                }
                else
                {
                    Strsql += ",'" + Pstrcuenta + "'";
                    Strsql += ",'0'";
                }

                Strsql += ",'" + PstrReferencia + "'";
                Strsql += ",'" + PstrTercero + "'";
                Strsql += ",'" + PstrTercero2 + "'";
                Strsql += ",'" + PstrSucursal + "'";
                Strsql += ",'" + PstrCCosto + "'";
                Strsql += ",'" + PstrSubCCosto + "'";
                Strsql += ",'" + PstrActivo + "'";
                Strsql += ",'" + Descripcion_Detalle + "'";
                Strsql += ",0";

                if (PBytNaturaleza == 1)
                {
                    Strsql += "," + PIntValor;
                    Strsql += ",0";
                }
                else
                {
                    Strsql += ",0";
                    Strsql += "," + PIntValor;
                }

                Strsql += ",0";
                Strsql += ",0";
                Strsql += ",'" + Fecha_Proceso + "'";

                PStrSql = "INSERT INTO TblConDetalleDocumentos(IntEmpresa, StrComprobante, IntDocumento, StrCuentaPCGA,StrCuentaNIIF,StrReferencia,StrTercero,StrTercero2,StrSucursal,StrCCosto,StrSubCCosto,StrActivo,StrDetalle,IntSaldoAnt,IntDebito,IntCredito,IntBase,IntBase2,DatFecha)" + Environment.NewLine;
                PStrSql += Strsql;
                Cl_Funciones.EjecutaInstruccion(PStrSql, 1, conexion_sql);
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public bool ActualizaMovimiento(int PintAno, int PintPeriodo, byte PbytSaldoAnterior)
        {
            Cl_FuncionesBDErp _ctrl_funbderp = new Cl_FuncionesBDErp(autenticacion);

            if (_ctrl_funbderp.GetPeriodoAbierto(PintAno, PintPeriodo, false, true) == false)
            {
                return false;
            }

            if (PbytSaldoAnterior == 1)
            {
                CargaSaldos(PintAno, PintPeriodo);
            }

            return true;

        }

        public void CargaSaldos(int PintAno, int PintPeriodo)
        {
            string Strsql;
            string MintDocumento;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);
            Cl_FuncionesBDErp _ctrl_funbderp = new Cl_FuncionesBDErp(autenticacion);
            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            byte IdAplicativo = Convert.ToByte(autenticacion.App_Codigo);

            MintDocumento = PintAno + string.Format("{0:D2}", PintPeriodo);

            try
            {
                Strsql = "ALTER TABLE TblConDocumentos DISABLE TRIGGER ALL" + Environment.NewLine;
                Strsql += "ALTER TABLE TblConDetalleDocumentos DISABLE TRIGGER ALL" + Environment.NewLine;
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                Strsql = "Delete FROM TblConDocumentos" + Environment.NewLine;
                Strsql += "WHERE TblConDocumentos.StrComprobante = '0'" + Environment.NewLine;
                Strsql += "AND TblConDocumentos.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "AND TblConDocumentos.IntAno = " + PintAno + Environment.NewLine;
                Strsql += "AND TblConDocumentos.IntPeriodo = " + PintPeriodo + Environment.NewLine;
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                Strsql = "INSERT INTO TblConDocumentos ( IntEmpresa, StrComprobante, IntDocumento, IntAno, IntPeriodo, DatFecha, IntTipo )" + Environment.NewLine;
                Strsql += "SELECT " + EmpresaActual + " AS Expr1" + Environment.NewLine;
                Strsql += ",'0' AS Expr2" + Environment.NewLine;
                Strsql += "," + MintDocumento + Environment.NewLine;
                Strsql += "," + PintAno + Environment.NewLine;
                Strsql += "," + PintPeriodo + Environment.NewLine;
                Strsql += ",'" + Cl_FuncionesBD.GetCalendarioAdmCampoDate(PintAno, PintPeriodo, "DatFechaInicial", conexion_sql) + "'" + Environment.NewLine;
                Strsql += ",0" + Environment.NewLine;
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                if (PintPeriodo == 1)
                {
                    Strsql = "INSERT INTO TblConDetalleDocumentos ( IntEmpresa, StrComprobante, IntDocumento, StrCuentaNIIF, StrTercero, StrTercero2, StrSucursal, StrCCosto, StrSubCCosto, StrReferencia, IntSaldoAnt, StrDetalle, StrActivo, DatFecha)" + Environment.NewLine;
                    Strsql += "SELECT TblConSaldos.IntEmpresa, 0 AS Expr1," + MintDocumento + Environment.NewLine;
                    Strsql += ", TblConSaldos.StrCuenta, TblConSaldos.StrTercero, TblConSaldos.StrTercero2, TblConSaldos.StrSucursal, TblConSaldos.StrCCosto, TblConSaldos.StrSubCCosto, TblConSaldos.StrReferencia, Sum(TblConSaldos.IntSaldo) AS SumaDeIntSaldo, 'Saldo Inicial '  AS Expr2, TblConSaldos.StrActivo, TblConSaldos.DatFecha" + Environment.NewLine;
                    Strsql += "FROM QryConsaldosNIIF  as TblConsaldos" + Environment.NewLine;
                    Strsql += "INNER JOIN TblPlanContableNIIF as TblPlanContable  ON Tblconsaldos.Intempresa = TblPlancontable.Intempresa and TblPlanContable.StrIdCuenta = TblConSaldos.StrCuenta" + Environment.NewLine;
                    Strsql += "INNER JOIN TblCalendarioAdm  ON TblCalendarioAdm.IntPeriodo + " + (_ctrl_funbderp.GetAnoPeriodosAno(PintAno, IdAplicativo) - 1) + " = TblConSaldos.IntPeriodo AND TblCalendarioAdm.IntAno - 1 = TblConSaldos.IntAno" + Environment.NewLine;
                    Strsql += "Where TblCalendarioAdm.IntAno = " + PintAno + Environment.NewLine;
                    Strsql += "And TblCalendarioAdm.IntPeriodo = " + PintPeriodo + Environment.NewLine;
                    Strsql += "And TblConSaldos.IntSaldo <> 0" + Environment.NewLine;
                    Strsql += "And TblConSaldos.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                    Strsql += "GROUP BY TblConSaldos.IntEmpresa, TblConSaldos.StrCuenta, TblConSaldos.StrTercero, TblConSaldos.StrTercero2, TblConSaldos.StrSucursal, TblConSaldos.StrCCosto, TblConSaldos.StrSubCCosto, TblConSaldos.StrReferencia, TblConSaldos.StrActivo, TblConSaldos.DatFecha" + Environment.NewLine;
                    Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                    Strsql = "INSERT INTO TblConDetalleDocumentos ( IntEmpresa, StrComprobante, IntDocumento, StrCuentaPCGA, StrTercero, StrTercero2, StrSucursal, StrCCosto, StrSubCCosto, StrReferencia, IntSaldoAnt, StrDetalle, StrActivo, DatFecha)" + Environment.NewLine;
                    Strsql += "SELECT TblConSaldos.IntEmpresa, 0 AS Expr1," + MintDocumento + Environment.NewLine;
                    Strsql += ", TblConSaldos.StrCuenta, TblConSaldos.StrTercero, TblConSaldos.StrTercero2, TblConSaldos.StrSucursal, TblConSaldos.StrCCosto, TblConSaldos.StrSubCCosto, TblConSaldos.StrReferencia, Sum(TblConSaldos.IntSaldo) AS SumaDeIntSaldo, 'Saldo Inicial '  AS Expr2, TblConSaldos.StrActivo, TblConSaldos.DatFecha" + Environment.NewLine;
                    Strsql += "FROM QryConsaldosPCGA  as TblConsaldos" + Environment.NewLine;
                    Strsql += "INNER JOIN TblPlanContablePCGA as TblPlanContable  ON Tblconsaldos.Intempresa = TblPlancontable.Intempresa and TblPlanContable.StrIdCuenta = TblConSaldos.StrCuenta" + Environment.NewLine;
                    Strsql += "INNER JOIN TblCalendarioAdm  ON TblCalendarioAdm.IntPeriodo + " + (_ctrl_funbderp.GetAnoPeriodosAno(PintAno, IdAplicativo) - 1) + " = TblConSaldos.IntPeriodo AND TblCalendarioAdm.IntAno - 1 = TblConSaldos.IntAno" + Environment.NewLine;
                    Strsql += "Where TblCalendarioAdm.IntAno = " + PintAno + Environment.NewLine;
                    Strsql += "And TblCalendarioAdm.IntPeriodo = " + PintPeriodo + Environment.NewLine;
                    Strsql += "And TblConSaldos.IntSaldo <> 0" + Environment.NewLine;
                    Strsql += "And TblConSaldos.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                    Strsql += "GROUP BY TblConSaldos.IntEmpresa, TblConSaldos.StrCuenta, TblConSaldos.StrTercero, TblConSaldos.StrTercero2, TblConSaldos.StrSucursal, TblConSaldos.StrCCosto, TblConSaldos.StrSubCCosto, TblConSaldos.StrReferencia, TblConSaldos.StrActivo, TblConSaldos.DatFecha" + Environment.NewLine;
                    Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
                }
                else
                {
                    Strsql = "INSERT INTO TblConDetalleDocumentos ( IntEmpresa, StrComprobante, IntDocumento, StrCuentaPCGA, StrTercero, StrTercero2, StrSucursal, StrCCosto, StrSubCCosto, StrReferencia, IntSaldoAnt, StrDetalle, StrActivo, DatFecha )" + Environment.NewLine;
                    Strsql += "SELECT TblConSaldos.IntEmpresa, 0 AS Expr1," + MintDocumento + Environment.NewLine;
                    Strsql += ",TblConSaldos.StrCuenta, TblConSaldos.StrTercero, TblConSaldos.StrTercero2, TblConSaldos.StrSucursal, TblConSaldos.StrCCosto, TblConSaldos.StrSubCCosto, TblConSaldos.StrReferencia, Sum(TblConSaldos.IntSaldo) AS SumaDeIntSaldo, 'Saldo Inicial' AS Expr2, TblConSaldos.StrActivo, TblConSaldos.DatFecha" + Environment.NewLine;
                    Strsql += "FROM QryConsaldosPCGA as TblConsaldos" + Environment.NewLine;
                    Strsql += "INNER JOIN TblPlanContablePCGA as  TblPlanContable ON Tblconsaldos.Intempresa = TblPlancontable.Intempresa and TblPlanContable.StrIdCuenta = TblConSaldos.StrCuenta" + Environment.NewLine;
                    Strsql += "INNER JOIN TblCalendarioAdm ON TblCalendarioAdm.IntAno = TblConSaldos.IntAno And TblConSaldos.IntPeriodo = TblCalendarioAdm.IntPeriodo -1" + Environment.NewLine;
                    Strsql += "Where TblCalendarioAdm.IntAno = " + PintAno + Environment.NewLine;
                    Strsql += "And TblCalendarioAdm.IntPeriodo = " + PintPeriodo + Environment.NewLine;
                    Strsql += "And TblConSaldos.IntSaldo <> 0" + Environment.NewLine;
                    Strsql += "And TblConSaldos.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                    Strsql += "GROUP BY TblConSaldos.IntEmpresa, TblConSaldos.StrCuenta, TblConSaldos.StrTercero, TblConSaldos.StrTercero2, TblConSaldos.StrSucursal, TblConSaldos.StrCCosto, TblConSaldos.StrSubCCosto, TblConSaldos.StrReferencia, TblConSaldos.StrActivo, TblConSaldos.DatFecha" + Environment.NewLine;
                    Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                    Strsql = "INSERT INTO TblConDetalleDocumentos ( IntEmpresa, StrComprobante, IntDocumento, StrCuentaNIIF, StrTercero, StrTercero2, StrSucursal, StrCCosto, StrSubCCosto, StrReferencia, IntSaldoAnt, StrDetalle, StrActivo, DatFecha )" + Environment.NewLine;
                    Strsql += "SELECT TblConSaldos.IntEmpresa, 0 AS Expr1," + MintDocumento + Environment.NewLine;
                    Strsql += ",TblConSaldos.StrCuenta, TblConSaldos.StrTercero, TblConSaldos.StrTercero2, TblConSaldos.StrSucursal, TblConSaldos.StrCCosto, TblConSaldos.StrSubCCosto, TblConSaldos.StrReferencia, Sum(TblConSaldos.IntSaldo) AS SumaDeIntSaldo, 'Saldo Inicial' AS Expr2, TblConSaldos.StrActivo, TblConSaldos.DatFecha" + Environment.NewLine;
                    Strsql += "FROM QryConsaldosNIIF as TblConsaldos" + Environment.NewLine;
                    Strsql += "INNER JOIN TblPlanContableNIIF as  TblPlanContable ON Tblconsaldos.Intempresa = TblPlancontable.Intempresa and TblPlanContable.StrIdCuenta = TblConSaldos.StrCuenta" + Environment.NewLine;
                    Strsql += "INNER JOIN TblCalendarioAdm ON TblCalendarioAdm.IntAno = TblConSaldos.IntAno And TblConSaldos.IntPeriodo = TblCalendarioAdm.IntPeriodo -1" + Environment.NewLine;
                    Strsql += "Where TblCalendarioAdm.IntAno = " + PintAno + Environment.NewLine;
                    Strsql += "And TblCalendarioAdm.IntPeriodo = " + PintPeriodo + Environment.NewLine;
                    Strsql += "And TblConSaldos.IntSaldo <> 0" + Environment.NewLine;
                    Strsql += "And TblConSaldos.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                    Strsql += "GROUP BY TblConSaldos.IntEmpresa, TblConSaldos.StrCuenta, TblConSaldos.StrTercero, TblConSaldos.StrTercero2, TblConSaldos.StrSucursal, TblConSaldos.StrCCosto, TblConSaldos.StrSubCCosto, TblConSaldos.StrReferencia, TblConSaldos.StrActivo, TblConSaldos.DatFecha" + Environment.NewLine;
                    Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
                }

                Strsql = "ALTER TABLE TblConDocumentos ENABLE TRIGGER ALL" + Environment.NewLine;
                Strsql += "ALTER TABLE TblConDetalleDocumentos ENABLE TRIGGER ALL" + Environment.NewLine;
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }



    }
}
