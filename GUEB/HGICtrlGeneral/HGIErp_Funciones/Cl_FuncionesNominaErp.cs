using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.ControllerSql;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlGeneral.HGIErp_Funciones
{
    public class Cl_FuncionesNominaErp : BaseObject<TblEmpresas>
    {
        public Cl_FuncionesNominaErp(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        public void EliminarLiquidacion(string combo_sucursal, string combo_ccosto, string combo_subccosto, string combo_empleado, int PAno, int Pmes, string PstrBanco, byte PBytFormaPago)
        {

            // Validacion Happgi
            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;
            int IdAplicativo = autenticacion.App_Codigo;

            try
            {
                if (IdAplicativo < 23)
                    throw new ApplicationException(string.Format("Código {0} del Aplicativo es invalido", IdAplicativo));

                if (BorraLiquidacion(combo_sucursal, combo_ccosto, combo_subccosto, combo_empleado) == false)
                    throw new ApplicationException("Liquidación No Eliminada");
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public bool BorraLiquidacion(string CboSucursal, string CboCCosto, string CboSubCCosto1, string CboEmpleado)
        {
            string StrSql;
            string StrCondicion;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

            StrCondicion = "";

            if (CboSucursal != "*")
            {
                StrCondicion += "And TblLiquidacion.StrSucursal='" + CboSucursal + "'" + Environment.NewLine;
            }
            else if (CboCCosto != "*")
            {
                StrCondicion += "And TblLiquidacion.StrCCosto='" + CboCCosto + "'" + Environment.NewLine;
            }
            else if (CboSubCCosto1 != "*")
            {
                StrCondicion += "And TblLiquidacion.StrSubCCosto='" + CboSubCCosto1 + "'" + Environment.NewLine;
            }
            else if (CboEmpleado != "*")
            {
                StrCondicion += "And TblLiquidacion.StrEmpleado='" + CboEmpleado + "'" + Environment.NewLine;
            }


            // Borra la liquidacion ya generada
            try
            {
                StrSql = "DELETE TblLiquidacion" + Environment.NewLine;
                StrSql += "From TblLiquidacion" + Environment.NewLine;
                StrSql += "Inner Join TblEmpleados on TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" + Environment.NewLine;
                StrSql += "WHERE intEmpresa = " + EmpresaActual + Environment.NewLine;
                StrSql += "And intAno = " + AgnoActual + Environment.NewLine;
                StrSql += "And intPeriodo = " + PeriodoActual + Environment.NewLine;
                StrSql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" + Environment.NewLine;
                StrSql += StrCondicion;

                if (Cl_Funciones.EjecutaInstruccion(StrSql, 1, conexion_sql) == "OK")
                {
                    CreaNetos("0", false, 0, CboSucursal, CboCCosto, CboSubCCosto1, CboEmpleado, true);
                    return true;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }

        public void CreaNetos(string PstrBanco, bool PBolTodos, byte PBytFormaPAgo, string CboSucursal, string CboCCosto, string CboSubCCosto1, string CboEmpleado, bool PbolSoloContratoActual)
        {

            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

            string Strsql = string.Empty;
            string StrCondicion = string.Empty;

            try
            {
                StrCondicion = "(Select StrIdEmpleado from tblempleados" + Environment.NewLine;
                StrCondicion += "Where StrIdEmpleado = StrIdEmpleado" + Environment.NewLine;

                if (CboSucursal != "*")
                {
                    StrCondicion += "And StrSucursal='" + CboSucursal + "'" + Environment.NewLine;
                }
                else if (CboCCosto != "*")
                {
                    StrCondicion += "And StrCCosto='" + CboCCosto + "'" + Environment.NewLine;
                }
                else if (CboSubCCosto1 != "*")
                {
                    StrCondicion += "And StrSubCCosto='" + CboSubCCosto1 + "'" + Environment.NewLine;
                }
                else if (CboEmpleado != "*")
                {
                    StrCondicion += "And StrIdEmpleado='" + CboEmpleado + "'" + Environment.NewLine;
                }

                StrCondicion += ")" + Environment.NewLine;

                CrearDeduccionesYpagosEmpleado(PbolSoloContratoActual, StrCondicion);

                // Elimina Netos del Periodo
                Strsql = "Delete TblNetos" + Environment.NewLine;
                Strsql += "From TblNetos" + Environment.NewLine;
                Strsql += "INNER JOIN TblEmpleados  ON TblNetos.StrEmpleado = TblEmpleados.StrIdEmpleado " + Environment.NewLine;
                Strsql += "Where IntEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "And IntAno = " + AgnoActual + Environment.NewLine;
                Strsql += "And IntPeriodo = " + PeriodoActual + Environment.NewLine;
                if (PbolSoloContratoActual)
                    Strsql += "AND TblNetos.IntContrato = TblEmpleados.IntContratoActual" + Environment.NewLine;
                Strsql += "And StrEmpleado in " + StrCondicion + Environment.NewLine;

                // Validacion Happgi
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                // Crea Netos del Periodo
                Strsql = "INSERT INTO tblnetos (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,IntContrato,  IntNomina, StrBancoOr,StrEntidadF ) " + Environment.NewLine;
                Strsql += "SELECT TblLiquidacion.IntEmpresa" + Environment.NewLine;
                Strsql += ",TblLiquidacion.IntAno" + Environment.NewLine;
                Strsql += ",TblLiquidacion.IntPeriodo" + Environment.NewLine;
                Strsql += ",TblLiquidacion.StrEmpleado" + Environment.NewLine;
                Strsql += ",TblLiquidacion.IntContrato" + Environment.NewLine;
                Strsql += ",TblLiquidacion.IntNomina" + Environment.NewLine;
                Strsql += ",'" + PstrBanco + "'" + Environment.NewLine;
                Strsql += ",'0'" + Environment.NewLine;
                Strsql += "FROM TblConceptosNom INNER JOIN TblLiquidacion ON TblConceptosNom.StridConcepto = TblLiquidacion.StrConcepto " + Environment.NewLine;
                Strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " + Environment.NewLine;
                Strsql += "Where TblLiquidacion.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "And TblLiquidacion.IntAno = " + AgnoActual + Environment.NewLine;
                Strsql += "And TblLiquidacion.IntPeriodo = " + PeriodoActual + Environment.NewLine;
                if (PbolSoloContratoActual)
                    Strsql += "AND TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" + Environment.NewLine;
                Strsql += "And TblLiquidacion.StrEmpleado in " + StrCondicion + Environment.NewLine;
                Strsql += "GROUP BY TblLiquidacion.IntEmpresa" + Environment.NewLine;
                Strsql += ",TblLiquidacion.IntAno" + Environment.NewLine;
                Strsql += ",TblLiquidacion.IntPeriodo" + Environment.NewLine;
                Strsql += ",TblLiquidacion.StrEmpleado" + Environment.NewLine;
                Strsql += ",TblLiquidacion.IntContrato" + Environment.NewLine;
                Strsql += ",TblLiquidacion.IntNomina" + Environment.NewLine;

                // Validacion Happgi			
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);


                Strsql = " UPDATE TblNetos " + Environment.NewLine;
                Strsql += "SET TblNetos.intValorPagos = [TblPagosEmpleado].[intvalor]" + Environment.NewLine;
                Strsql += "From TblNetos ";
                Strsql += "INNER JOIN TblEmpleados  ON TblNetos.StrEmpleado = TblEmpleados.StrIdEmpleado " + Environment.NewLine;
                Strsql += "INNER JOIN TblPagosEmpleado ON TblNetos.StrEmpleado = TblPagosEmpleado.StrEmpleado  " + Environment.NewLine;
                Strsql += " And TblNetos.IntContrato = TblPagosEmpleado.IntContrato AND TblNetos.IntEmpresa = TblPagosEmpleado.IntEmpresa " + Environment.NewLine;
                Strsql += "And TblNetos.IntAno = TblPagosEmpleado.IntAno AND TblNetos.IntPeriodo = TblPagosEmpleado.IntPeriodo and TblNetos.IntNomina = TblPagosEmpleado.IntNomina" + Environment.NewLine;
                Strsql += "WHERE TblNetos.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "And TblNetos.IntAno = " + AgnoActual + Environment.NewLine;
                Strsql += "AND TblNetos.IntPeriodo = " + PeriodoActual + Environment.NewLine;
                if (PbolSoloContratoActual)
                    Strsql += "AND TblNetos.IntContrato = TblEmpleados.IntContratoActual" + Environment.NewLine;
                Strsql += "And TblNetos.StrEmpleado in " + StrCondicion + Environment.NewLine;

                // Validacion Happgi
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                Strsql = "UPDATE TblNetos " + Environment.NewLine;
                Strsql += "SET TblNetos.intValorDeducciones = [tblDeducciones].[intvalor]" + Environment.NewLine;
                Strsql += "From TblNetos INNER JOIN TblDeducciones ON TblNetos.StrEmpleado = TblDeducciones.StrEmpleado " + Environment.NewLine;
                Strsql += "And TblNetos.IntContrato = TblDeducciones.IntContrato And TblNetos.IntEmpresa = TblDeducciones.IntEmpresa  " + Environment.NewLine;
                Strsql += " And TblNetos.IntAno = TblDeducciones.IntAno AND TblNetos.IntPeriodo = TblDeducciones.IntPeriodo  and TblNetos.IntNomina = TblDeducciones.IntNomina" + Environment.NewLine;
                Strsql += "INNER JOIN TblEmpleados  ON TblNetos.StrEmpleado = TblEmpleados.StrIdEmpleado " + Environment.NewLine;
                Strsql += "WHERE TblNetos.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "And TblNetos.IntAno = " + AgnoActual + Environment.NewLine;
                Strsql += "AND TblNetos.IntPeriodo = " + PeriodoActual + Environment.NewLine;
                if (PbolSoloContratoActual)
                    Strsql += "AND TblNetos.IntContrato = TblEmpleados.IntContratoActual" + Environment.NewLine;
                Strsql += "And TblNetos.StrEmpleado in " + StrCondicion + Environment.NewLine;

                // Validacion Happgi
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);

                // Actualiza Netos del Periodo
                Strsql = "UPDATE TblNetos " + Environment.NewLine;
                Strsql += "SET TblNetos.intValorNetos = tblNetos.IntvalorPagos-TblNetos.intValorDeducciones" + Environment.NewLine;
                Strsql += ", TblNetos.IntFormaPago = [TblEmpleados].[IntFormaPago]" + Environment.NewLine;
                Strsql += ",TblNetos.StrEntidadF = [TblEmpleados].[StrEntidadF]" + Environment.NewLine;
                Strsql += ",TblNetos.StrBancoor = '" + PstrBanco + "'" + Environment.NewLine;
                Strsql += ",TblNetos.StrDocumento = [TblEmpleados].[StrCuentaBancaria]" + Environment.NewLine;
                Strsql += "From TblNetos" + Environment.NewLine;
                Strsql += "INNER JOIN TblEmpleados  On TblNetos.StrEmpleado = TblEmpleados.StrIdEmpleado " + Environment.NewLine;
                Strsql += "WHERE TblNetos.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "And TblNetos.IntAno = " + AgnoActual + Environment.NewLine;
                Strsql += "And TblNetos.IntPeriodo = " + PeriodoActual + Environment.NewLine;
                if (PbolSoloContratoActual)
                    Strsql += "And TblNetos.IntContrato = TblEmpleados.IntContratoActual" + Environment.NewLine;
                Strsql += "And TblNetos.StrEmpleado In " + StrCondicion + Environment.NewLine;

                // Validacion Happgi			
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);


                if (PBolTodos)
                {
                    Strsql = " UPDATE TblNetos " + Environment.NewLine;
                    Strsql += "Set TblNetos.IntFormaPago = " + PBytFormaPAgo + Environment.NewLine;
                    Strsql += "From TblNetos" + Environment.NewLine;
                    Strsql += "INNER JOIN TblEmpleados  On TblNetos.StrEmpleado = TblEmpleados.StrIdEmpleado " + Environment.NewLine;

                    Strsql += "WHERE TblNetos.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                    Strsql += "And TblNetos.IntAno = " + AgnoActual + Environment.NewLine;
                    Strsql += "And TblNetos.IntPeriodo = " + PeriodoActual + Environment.NewLine;
                    if (PbolSoloContratoActual)
                        Strsql += "And TblNetos.IntContrato = TblEmpleados.IntContratoActual" + Environment.NewLine;
                    Strsql += "And TblNetos.StrEmpleado In " + StrCondicion + Environment.NewLine;

                    // Validacion Happgi				
                    Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
                }

                Strsql = " UPDATE TblNetos " + Environment.NewLine;
                Strsql += "SEt TblNetos.StrBancoor = '01'" + Environment.NewLine;
                Strsql += ",TblNetos.StrEntidadF = '0'" + Environment.NewLine;
                Strsql += "From TblNetos" + Environment.NewLine;
                Strsql += "INNER JOIN TblEmpleados  ON TblNetos.StrEmpleado = TblEmpleados.StrIdEmpleado " + Environment.NewLine;

                Strsql += "WHERE TblNetos.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "And TblNetos.IntAno = " + AgnoActual + Environment.NewLine;
                Strsql += "AND TblNetos.IntPeriodo = " + PeriodoActual + Environment.NewLine;
                if (PbolSoloContratoActual)
                    Strsql += "AND TblNetos.IntContrato = TblEmpleados.IntContratoActual" + Environment.NewLine;
                Strsql += "AND TblNetos.IntFormaPago=1" + Environment.NewLine;
                Strsql += "And TblNetos.StrEmpleado in " + StrCondicion + Environment.NewLine;
                // Validacion Happgi			
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);


                // Actualiza el valor de salario basico para el periodo
                Strsql = " UPDATE TblNetos " + Environment.NewLine;
                Strsql += "SET TblNetos.IntSalario = [TblEmpleadosContratos].[IntSalarioActual]" + Environment.NewLine;
                Strsql += "From TblEmpleadosContratos " + Environment.NewLine;
                Strsql += "INNER JOIN TblNetos ON TblEmpleadosContratos.StrEmpleado = TblNetos.StrEmpleado " + Environment.NewLine;
                Strsql += "INNER JOIN TblEmpleados  ON TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado " + Environment.NewLine;
                Strsql += "And TblEmpleados.IntcontratoActual = TblEmpleadosContratos.IntContrato " + Environment.NewLine;
                Strsql += "WHERE TblNetos.IntEmpresa = " + EmpresaActual + Environment.NewLine;
                Strsql += "And TblNetos.IntAno = " + AgnoActual + Environment.NewLine;
                Strsql += "AND TblNetos.IntPeriodo = " + PeriodoActual + Environment.NewLine;
                if (PbolSoloContratoActual)
                    Strsql += "AND TblNetos.IntContrato = TblEmpleados.IntContratoActual" + Environment.NewLine;
                Strsql += "And TblNetos.StrEmpleado in " + StrCondicion + Environment.NewLine;

                // Validacion Happgi
                Cl_Funciones.EjecutaInstruccion(Strsql, 1, conexion_sql);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }


        public void CrearDeduccionesYpagosEmpleado(bool PbolSoloContratoActual, string StrCondicion)
        {
            string strsql;
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

            // Validacion Happgi
            int EmpresaActual = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
            int AgnoActual = autenticacion.App_Parametros.UsuarioAnyo;
            int PeriodoActual = autenticacion.App_Parametros.UsuarioPeriodo;

            //int IdAplicativo = autenticacion.App_Codigo;

            //short PeriodosAno1 = Cl_FuncionesBD.GetAnoPeriodosAno(AgnoActual, Convert.ToByte(IdAplicativo), EmpresaActual, conexion_sql);
            //TblCalendarioNom calendario_nom = context.TblCalendarioNom.Where(x => x.IntEmpresa == EmpresaActual && x.IntAno == AgnoActual && x.IntPeriodo == PeriodoActual).FirstOrDefault();
            //DateTime FechaInicial = calendario_nom.DatFechaInicial ?? DateTime.Now;
            //DateTime FechaFinal = calendario_nom.DatFechaFinal ?? DateTime.Now;
            //short GIntDiasCalendario = calendario_nom.IntDias ?? 0;

            try
            {
                // Elimina los pagos temporales
                strsql = "Delete TblLiquidacion" +  Environment.NewLine;
                strsql += "From TblLiquidacion" +  Environment.NewLine;
                strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " +  Environment.NewLine;
                strsql += "Where intEmpresa = " + EmpresaActual +  Environment.NewLine;
                strsql += "And intAno = " + AgnoActual +  Environment.NewLine;
                strsql += "And intPeriodo = " + PeriodoActual +  Environment.NewLine;

                if (PbolSoloContratoActual)
                    strsql += "And TblLiquidacion.intContrato = TblEmpleados.IntContratoActual" +  Environment.NewLine;

                strsql += "And intValor = 0" +  Environment.NewLine;
                strsql += "And intSaldo = 0" +  Environment.NewLine;
                strsql += "And intCuota = 0" +  Environment.NewLine;
                strsql += "And intAcu = 0" +  Environment.NewLine;
                strsql += "And intHoras = 0" +  Environment.NewLine;
                strsql += "And intDocumento = 0" +  Environment.NewLine;
                Cl_Funciones.EjecutaInstruccion(strsql, 1, conexion_sql);

                strsql = "delete from tblpagosEmpleado" +  Environment.NewLine;
                strsql += "Where StrEmpleado in " + StrCondicion +  Environment.NewLine;

                Cl_Funciones.EjecutaInstruccion(strsql, 1, conexion_sql);

                strsql = "INSERT INTO TblPagosEmpleado(IntEmpresa, IntAno, IntPeriodo, intValor, StrEmpleado, IntContrato, intNomina)" + Environment.NewLine;
                strsql += "SELECT TblLiquidacion.IntEmpresa" +  Environment.NewLine;
                strsql += ",TblLiquidacion.IntAno" +  Environment.NewLine;
                strsql += ",TblLiquidacion.IntPeriodo" +  Environment.NewLine;

                strsql += ",Sum(TblLiquidacion.intValor) AS SumaDeintValor" +  Environment.NewLine;

                strsql += ",TblLiquidacion.StrEmpleado" +  Environment.NewLine;
                strsql += ",TblLiquidacion.IntContrato" +  Environment.NewLine;
                strsql += ",TblLiquidacion.IntNomina" +  Environment.NewLine;
                strsql += "FROM TblConceptosNom INNER JOIN TblLiquidacion ON TblConceptosNom.StridConcepto = TblLiquidacion.StrConcepto " +  Environment.NewLine;
                strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " +  Environment.NewLine;
                strsql += "WHERE TblLiquidacion.IntEmpresa = " + EmpresaActual +  Environment.NewLine;
                strsql += "And TblLiquidacion.IntAno = " + AgnoActual +  Environment.NewLine;
                strsql += "And TblLiquidacion.IntPeriodo = " + PeriodoActual +  Environment.NewLine;

                if (PbolSoloContratoActual)
                    strsql += "AND TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" +  Environment.NewLine;

                strsql += "And TblLiquidacion.StrEmpleado in " + StrCondicion +  Environment.NewLine;
                strsql += "GROUP BY TblLiquidacion.IntEmpresa" +  Environment.NewLine;
                strsql += ",TblLiquidacion.IntAno" +  Environment.NewLine;
                strsql += ",TblLiquidacion.IntPeriodo" +  Environment.NewLine;
                strsql += ",TblLiquidacion.StrEmpleado" +  Environment.NewLine;
                strsql += ",TblLiquidacion.IntContrato" +  Environment.NewLine;
                strsql += ",TblConceptosNom.IntTipoConcepto " +  Environment.NewLine;
                strsql += ",TblLiquidacion.IntNomina" +  Environment.NewLine;
                strsql += "HAVING (((TblConceptosNom.IntTipoConcepto)=1));" +  Environment.NewLine;

                Cl_Funciones.EjecutaInstruccion(strsql, 1, conexion_sql);

                // Elimina las Deducciones temporales
                strsql = "delete from tbldeducciones" +  Environment.NewLine;
                strsql += "Where StrEmpleado in " + StrCondicion +  Environment.NewLine;
                Cl_Funciones.EjecutaInstruccion(strsql, 1, conexion_sql);

                // Crea las Deducciones temporales
                strsql = "INSERT INTO TblDeducciones (IntEmpresa, IntAno, IntPeriodo, intValor, StrEmpleado,IntContrato, IntNomina ) " +  Environment.NewLine;
                strsql += "SELECT TblLiquidacion.IntEmpresa" +  Environment.NewLine;
                strsql += ",TblLiquidacion.IntAno" +  Environment.NewLine;
                strsql += ",TblLiquidacion.IntPeriodo" +  Environment.NewLine;
                strsql += ",Sum(TblLiquidacion.intValor) AS SumaDeintValor" +  Environment.NewLine;
                strsql += ",TblLiquidacion.StrEmpleado" +  Environment.NewLine;
                strsql += ",TblLiquidacion.IntContrato" +  Environment.NewLine;
                strsql += ",TblLiquidacion.IntNomina" +  Environment.NewLine;
                strsql += "FROM TblConceptosNom ";
                strsql += "INNER JOIN TblLiquidacion ON TblConceptosNom.StridConcepto = TblLiquidacion.StrConcepto " +  Environment.NewLine;
                strsql += "INNER JOIN TblEmpleados  ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado " +  Environment.NewLine;
                strsql += "Where TblLiquidacion.IntEmpresa = " + EmpresaActual +  Environment.NewLine;
                strsql += "And TblLiquidacion.IntAno = " + AgnoActual +  Environment.NewLine;
                strsql += "And TblLiquidacion.IntPeriodo = " + PeriodoActual +  Environment.NewLine;
                if (PbolSoloContratoActual)
                    strsql += "AND TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual" +  Environment.NewLine;
                strsql += "And TblLiquidacion.StrEmpleado in " + StrCondicion +  Environment.NewLine;
                strsql += "GROUP BY TblLiquidacion.IntEmpresa";
                strsql += ",TblLiquidacion.IntAno";
                strsql += ",TblLiquidacion.IntPeriodo";
                strsql += ",TblLiquidacion.StrEmpleado";
                strsql += ",TblLiquidacion.IntContrato" +  Environment.NewLine;
                strsql += ",TblConceptosNom.IntTipoConcepto " +  Environment.NewLine;
                strsql += ",TblLiquidacion.IntNomina" +  Environment.NewLine;
                strsql += "HAVING TblConceptosNom.IntTipoConcepto=2" +  Environment.NewLine;

                Cl_Funciones.EjecutaInstruccion(strsql, 1, conexion_sql);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message, ex.InnerException);
            }
        }




    }
}
