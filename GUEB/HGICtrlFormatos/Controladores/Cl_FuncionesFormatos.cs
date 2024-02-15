using HGICtrlFormatos.Informes;
using HGICtrlNomina.Configuracion;
using HGICtrlUtilidades.Funciones;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGICtrlFormatos.Informes.NivelReporte;

namespace HGICtrlFormatos.Controladores
{
	public class Cl_FuncionesFormatos
	{
		public static string GetSqlPlanilla(string PEmpleado, ComboClass PTblEmpleado, ComboClass PTblSucursal, ComboClass PTblCCosto, ComboClass PTblSubCcosto, string PVacaciones1, bool PFiltro1, bool PFiltro2, bool PFiltro3, string CboCombo1A, ModeloAutenticacion auth)
		{
			string Strsql = "";
			string StrCondicion;
			try
			{
				StrCondicion = "Where QryLiquidacion.IntEmpresa = " + auth.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
				StrCondicion += "And QryLiquidacion.IntAno = " + auth.App_Parametros.UsuarioAnyo + Environment.NewLine;
				StrCondicion += "And QryLiquidacion.IntPeriodo = " + auth.App_Parametros.UsuarioPeriodo + Environment.NewLine;

				switch (CboCombo1A)
				{
					case "Nomina":
						{
							StrCondicion += " And QryLiquidacion.Intnomina = 1" + Environment.NewLine;
							break;
						}
					case "Vacaciones":
						{
							StrCondicion += " And QryLiquidacion.Intnomina = 0" + Environment.NewLine;
							break;
						}
				}
				// StrCondicion += "And QryLiquidacion.IntValor <> 0" & vbCrLf
				// StrCondicion += "And (QryLiquidacion.IntValor <> 0 or  QryLiquidacion.IntHoras <> 0)" & vbCrLf
				if (PEmpleado.Length > 0)
					StrCondicion += "And QryLiquidacion.StrEmpleado = '" + PEmpleado + "'" + Environment.NewLine;

				// Select Case PVacaciones
				// Case "General"
				// StrCondicion += "And TblEmpleados.IntVacaciones = 0" & vbCrLf
				// Case "Vacaciones"
				// StrCondicion += "And TblEmpleados.IntVacaciones = 1" & vbCrLf
				// End Select

				StrCondicion += "And (TblEmpleados.intEstado = 9" + Environment.NewLine;
				if (PFiltro1)
				{
					StrCondicion += "or (TblEmpleados.IntVacaciones = 0" + Environment.NewLine;
					StrCondicion += "And TblEmpleados.intEstado = 1)" + Environment.NewLine;
				}
				if (PFiltro2)
				{
					// StrCondicion += "or TblEmpleados.IntVacaciones = 1" & vbCrLf
					StrCondicion += "or (TblEmpleados.IntVacaciones = 1" + Environment.NewLine;
					StrCondicion += "And TblEmpleados.intEstado = 1)" + Environment.NewLine;
				}

				if (PFiltro3)
					StrCondicion += "or TblEmpleados.intEstado = 0" + Environment.NewLine;
				StrCondicion += ")";

				StrCondicion += "And QryLiquidacion.IntContrato = TblEmpleados.IntContratoActual" + Environment.NewLine;

				StrCondicion += Cl_Informes.GetCondCombo(PTblEmpleado, "QryLiquidacion.StrEmpleado");
				// StrCondicion += Cl_Informes.GetCondCombo(PTblSucursal, "QryLiquidacion.StrSucursal")
				// StrCondicion += Cl_Informes.GetCondCombo(PTblCCosto, "QryLiquidacion.StrCCosto")
				// StrCondicion += Cl_Informes.GetCondCombo(PTblSubCcosto, "QryLiquidacion.StrSubCCosto")
				StrCondicion += Cl_Informes.GetCondCombo(PTblSucursal, "TblEmpleados.StrSucursal");
				StrCondicion += Cl_Informes.GetCondCombo(PTblCCosto, "TblEmpleados.StrCCosto");
				StrCondicion += Cl_Informes.GetCondCombo(PTblSubCcosto, "TblEmpleados.StrSubCCosto");

				Strsql = "SELECT QryLiquidacion.IntEmpresa as Empresa" + Environment.NewLine;
				Strsql += ",QryLiquidacion.intAno as Año" + Environment.NewLine;
				Strsql += ",QryLiquidacion.intPeriodo as Periodo" + Environment.NewLine;
				Strsql += ",QryLiquidacion.IntDocumento as Documento" + Environment.NewLine;
				Strsql += ",QryLiquidacion.DatFecha as Fecha" + Environment.NewLine;

				Strsql += ",QryLiquidacion.intHoras as Cantidad" + Environment.NewLine;
				Strsql += ",QryLiquidacion.intHorasW as Horas" + Environment.NewLine;
				Strsql += ",QryLiquidacion.IntValor AS Valor" + Environment.NewLine;
				Strsql += ",QryLiquidacion.IntSaldo as Saldo" + Environment.NewLine;
				Strsql += ",QryLiquidacion.StrObservaciones as Observacion" + Environment.NewLine;

				Strsql += ",CASE TblConceptosNom.IntTipoConcepto WHEN 1 THEN (QryLiquidacion.IntValor) ELSE 0 END AS 'Dev'" + Environment.NewLine;
				Strsql += ",CASE TblConceptosNom.IntTipoConcepto WHEN 2 THEN (QryLiquidacion.IntValor) ELSE 0 END AS 'Ded'" + Environment.NewLine;

				Strsql += ",TblEmpresas.StrEmpresa as EmpresaNombre" + Environment.NewLine;
				Strsql += ",TblEmpresas.StrNit + '-' + cast(TblEmpresas.StrDV as nvarchar) as EmpresaNit" + Environment.NewLine;
				Strsql += ",TblEmpresas.StrDireccion as EmpresaDireccion" + Environment.NewLine;
				Strsql += ",TblEmpresas.StrEAN as EAN" + Environment.NewLine;
				Strsql += ",TblEmpresas.StrTelefono as EmpresaTelefono" + Environment.NewLine;
				//Strsql += ",TblEmpresas.Logo as EmpresaLogo" + Environment.NewLine;
				//Se quita el logo de la consulta ya que presenta system.outmemory segun caso 645726,
				//y se coloca codigo aparte para mostrar el logo en el formato
				Strsql += ",'' as EmpresaLogo" + Environment.NewLine;
				Strsql += ",TblConceptosNom.StrIdConcepto as Concepto" + Environment.NewLine;
				Strsql += ",TblConceptosNom.StrDescripcion as ConceptoDes" + Environment.NewLine;
				Strsql += ",TblConceptosNom.IntTipoConcepto as TipoConcepto" + Environment.NewLine;
				Strsql += ",TblConceptosNom.IntValor as ConceptoValor" + Environment.NewLine;
				Strsql += ",TblConceptosNom.IntFormaLiquida as TipoLiquida" + Environment.NewLine;
				Strsql += ",TblConceptosNom.StrUnidad as Unidad" + Environment.NewLine;
				Strsql += ",TblEmpleados.StrIdEmpleado as Empleado" + Environment.NewLine;
				Strsql += ",TblEmpleados.StrIdentificacion as EmpleadoIdentificacionAlt" + Environment.NewLine;
				Strsql += ",TblEmpleadosContratos.IntContrato as EmpleadoContrato" + Environment.NewLine;
				Strsql += ",TblEmpleados.StrNombre as EmpleadoNombre" + Environment.NewLine;
				Strsql += ",TblEmpleados.StrDireccion as EmpleadoDir" + Environment.NewLine;
				Strsql += ",TblEmpleadosContratos.IntSalarioActual as EmpleadoSalario" + Environment.NewLine;
				Strsql += ",TblNetos.StrDocumento as EmpleadoCuenta" + Environment.NewLine;
				Strsql += ",TblEntidades.StrIdEntidad as Entidad" + Environment.NewLine;
				Strsql += ",TblEntidades.StrDescripcion as EntidadDes" + Environment.NewLine;
				Strsql += ",TblCargos.StrIdCargo as Cargo" + Environment.NewLine;
				Strsql += ",TblCargos.StrNombre as CargoDes" + Environment.NewLine;
				Strsql += ",TblCCosto.StrIdCCosto as CCosto" + Environment.NewLine;
				Strsql += ",TblCCosto.StrDescripcion as CCostoDes" + Environment.NewLine;
				Strsql += ",TblCCostoEmpl.StrIdCCosto as CCostoEmpl" + Environment.NewLine;
				Strsql += ",TblCCostoEmpl.StrDescripcion as CCostoDesEmpl" + Environment.NewLine;
				Strsql += ",TblFondosP.StrIdFondo as FondoPension" + Environment.NewLine;
				Strsql += ",TblFondosP.StrDescripcion as FondoPensionDes" + Environment.NewLine;
				Strsql += ",TblFondosS.StrIdFondo as FondoSalud" + Environment.NewLine;
				Strsql += ",TblFondosS.StrDescripcion as FondoSaludDes" + Environment.NewLine;
				Strsql += ",TblCalendarioNom.StrTexto1 as PeriodoDescripcion" + Environment.NewLine;
				Strsql += ",TblNetos.IntSalario as SalarioPeriodo" + Environment.NewLine;
				Strsql += ",TblNetos.IntNomina as Nomina" + Environment.NewLine;
				Strsql += ",'" + auth.App_Usuario + "' as Usuario" + Environment.NewLine;
				Strsql += ",'" + auth.App_Parametros.UsuarioNombre + "' as UsuarioNom" + Environment.NewLine;

				Ctrl_CalendarioNom ctrl_calendario_nom = new Ctrl_CalendarioNom(auth);
				TblCalendarioNom datos_calendario = ctrl_calendario_nom.Consultar(auth.App_Parametros.UsuarioAnyo, auth.App_Parametros.UsuarioPeriodo);

				if (datos_calendario != null)
				{
					Strsql += ",'" + datos_calendario.DatFechaInicial + "' as PeriodoFechaI" + Environment.NewLine;
					Strsql += ",'" + datos_calendario.DatFechaFinal + "' as PeriodoFechaF" + Environment.NewLine;
				}

				Strsql += "FROM QryLiquidacion" + Environment.NewLine;
				Strsql += "Left JOIN TblEmpresas ON QryLiquidacion.IntEmpresa = TblEmpresas.IntIdEmpresa" + Environment.NewLine;
				Strsql += "INNER JOIN TblConceptosNom ON QryLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" + Environment.NewLine;
				Strsql += "INNER JOIN TblEmpleados ON QryLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" + Environment.NewLine;
				Strsql += "INNER JOIN TblEmpleadosContratos ON QryLiquidacion.StrEmpleado = TblEmpleadosContratos.StrEmpleado And QryLiquidacion.IntContrato = TblEmpleadosContratos.IntContrato" + Environment.NewLine;
				Strsql += "INNER JOIN TblCCosto as TblCCostoEmpl ON  TblEmpleados.StrCCosto = tblCCostoEmpl.StrIdCCosto and TblCCostoEmpl.IntEmpresa = TblEmpleados.IntEmpresaE" + Environment.NewLine;
				Strsql += "INNER JOIN TblCargos ON TblEmpleados.StrCargo = TblCargos.StrIdCargo" + Environment.NewLine;
				// Strsql += "INNER JOIN TblNetos ON  TblNetos.StrEmpleado = tblEmpleados.StrIdEmpleado" & vbCrLf
				Strsql += "INNER JOIN TblNetos ON QryLiquidacion.StrEmpleado = TblNetos.StrEmpleado And QryLiquidacion.IntContrato = TblNetos.IntContrato And QryLiquidacion.IntNomina = TblNetos.IntNomina " + Environment.NewLine;
				Strsql += "and  TblNetos.IntEmpresa = QryLiquidacion.intEmpresa" + Environment.NewLine;
				Strsql += "and  TblNetos.IntAno = QryLiquidacion.intano" + Environment.NewLine;
				Strsql += "and  TblNetos.IntPeriodo = QryLiquidacion.intPeriodo" + Environment.NewLine;
				Strsql += "LEFT JOIN TblCalendarioNom ON QryLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa And QryLiquidacion.IntAno = TblCalendarioNom.IntAno And QryLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" + Environment.NewLine;

				Strsql += "Left JOIN TblCCosto ON QryLiquidacion.IntEmpresa = tblCCosto.IntEmpresa and  QryLiquidacion.StrCCosto = tblCCosto.StrIdCCosto" + Environment.NewLine;
				Strsql += "Left JOIN TblEntidades ON  TblNetos.StrEntidadF = TblEntidades.StrIdEntidad" + Environment.NewLine;
				Strsql += "LEFT JOIN TblFondos as TblFondosP ON TblEmpleados.StrFondoPensiones = TblFondosP.StrIdFondo" + Environment.NewLine;
				Strsql += "LEFT JOIN TblFondos as TblFondosS ON TblEmpleados.StrFondoSalud = TblFondosS.StrIdFondo" + Environment.NewLine;

				Strsql += StrCondicion;
				return Strsql;
			}
			catch (Exception ex)
			{
				throw new ApplicationException(ex.Message, ex.InnerException);
			}
		}

		public static string GetSqlPlanillaRes(ComboClass PTblEmpleado, ComboClass PTblSucursal, ComboClass PTblCCosto, ComboClass PTblSubCcosto, string PVacaciones1, bool PValidaMail, bool PFiltro1, bool PFiltro2, bool PFiltro3, ModeloAutenticacion auth)
		{
			string Strsql = "";
			string StrCondicion;
			try
			{
				StrCondicion = "Where QryLiquidacion.IntEmpresa = " + auth.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
				StrCondicion += "And QryLiquidacion.IntAno = " + auth.App_Parametros.UsuarioAnyo + Environment.NewLine;
				StrCondicion += "And QryLiquidacion.IntPeriodo = " + auth.App_Parametros.UsuarioPeriodo + Environment.NewLine;

				// Select Case PVacaciones
				// Case "General"
				// StrCondicion += "And TblEmpleados.IntVacaciones = 0" & vbCrLf
				// Case "Vacaciones"
				// StrCondicion += "And TblEmpleados.IntVacaciones = 1" & vbCrLf
				// End Select

				StrCondicion += "And (TblEmpleados.intEstado = 9" + Environment.NewLine;
				if (PFiltro1)
				{
					StrCondicion += "or (TblEmpleados.IntVacaciones = 0" + Environment.NewLine;
					StrCondicion += "And TblEmpleados.intEstado = 1)" + Environment.NewLine;
				}
				if (PFiltro2)
				{
					// StrCondicion += "or TblEmpleados.IntVacaciones = 1" & vbCrLf
					StrCondicion += "or (TblEmpleados.IntVacaciones = 1" + Environment.NewLine;
					StrCondicion += "And TblEmpleados.intEstado = 1)" + Environment.NewLine;
				}

				if (PFiltro3)
					StrCondicion += "or TblEmpleados.intEstado = 0" + Environment.NewLine;
				StrCondicion += ")";

				StrCondicion += "And QryLiquidacion.IntContrato = TblEmpleados.IntContratoActual" + Environment.NewLine;

				StrCondicion += Cl_Informes.GetCondCombo(PTblEmpleado, "QryLiquidacion.StrEmpleado");
				StrCondicion += Cl_Informes.GetCondCombo(PTblSucursal, "TblEmpleados.StrSucursal");
				StrCondicion += Cl_Informes.GetCondCombo(PTblCCosto, "TblEmpleados.StrCCosto");
				StrCondicion += Cl_Informes.GetCondCombo(PTblSubCcosto, "TblEmpleados.StrSubCCosto");

				if (PValidaMail)
				{
					StrCondicion += "And (TblEmpleados.StrMail  not like '%@%'" + Environment.NewLine;
					StrCondicion += "or TblEmpleados.StrMail  is null)" + Environment.NewLine;
				}

				Strsql = "SELECT ";
				Strsql += "TblEmpleados.StrIdEmpleado as Empleado" + Environment.NewLine;
				if (PValidaMail)
				{
					Strsql += ",TblEmpleados.StrNombre as Nombre" + Environment.NewLine;
					Strsql += ",TblEmpleados.StrMail as Mail" + Environment.NewLine;
				}

				Strsql += "FROM QryLiquidacion" + Environment.NewLine;
				Strsql += "Left JOIN TblEmpresas ON QryLiquidacion.IntEmpresa = TblEmpresas.IntIdEmpresa" + Environment.NewLine;
				Strsql += "INNER JOIN TblConceptosNom ON QryLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" + Environment.NewLine;
				Strsql += "INNER JOIN TblEmpleados ON QryLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" + Environment.NewLine;
				Strsql += "INNER JOIN TblEmpleadosContratos ON QryLiquidacion.StrEmpleado = TblEmpleadosContratos.StrEmpleado And QryLiquidacion.IntContrato = TblEmpleadosContratos.IntContrato" + Environment.NewLine;
				Strsql += "INNER JOIN TblCCosto as TblCCostoEmpl ON  TblEmpleados.StrCCosto = tblCCostoEmpl.StrIdCCosto" + Environment.NewLine;
				Strsql += "INNER JOIN TblCargos ON TblEmpleados.StrCargo = TblCargos.StrIdCargo" + Environment.NewLine;
				// Strsql += "INNER JOIN TblNetos ON  TblNetos.StrEmpleado = tblEmpleados.StrIdEmpleado" & vbCrLf
				Strsql += "INNER JOIN TblNetos ON QryLiquidacion.StrEmpleado = TblNetos.StrEmpleado And QryLiquidacion.IntContrato = TblNetos.IntContrato" + Environment.NewLine;
				Strsql += "INNER JOIN TblCCosto ON QryLiquidacion.IntEmpresa = tblCCosto.IntEmpresa and  QryLiquidacion.StrCCosto = tblCCosto.StrIdCCosto" + Environment.NewLine;
				Strsql += "and  TblNetos.IntAno = QryLiquidacion.intano" + Environment.NewLine;
				Strsql += "and  TblNetos.IntPeriodo = QryLiquidacion.intPeriodo" + Environment.NewLine;
				Strsql += "INNER JOIN TblEntidades ON  TblNetos.StrEntidadF = TblEntidades.StrIdEntidad" + Environment.NewLine;

				Strsql += StrCondicion;
				Strsql += "Group by TblEmpleados.StrIdEmpleado" + Environment.NewLine;
				if (PValidaMail)
				{
					Strsql += ",TblEmpleados.StrNombre " + Environment.NewLine;
					Strsql += ",TblEmpleados.StrMail " + Environment.NewLine;
				}
				return Strsql;
			}
			catch (Exception ex)
			{
				throw new ApplicationException(ex.Message, ex.InnerException);
			}
		}

        public static string GetSqlRecaudos(int PReg, ModeloAutenticacion auth)
        {
            string Strsql = "";
            string StrCondicion;
            try
            {
                StrCondicion = "Where TblDetalleMovCaja1.IdDetReg=" + PReg + Environment.NewLine;
                Strsql = "SELECT TblDetalleMovCaja1.IdDetReg as DetReg" + Environment.NewLine;
                Strsql += ",TblDetalleMovCaja.IntIdRegCaja as IdRegCaja" + Environment.NewLine;
                Strsql += ",StrIdUsuario as Usuario" + Environment.NewLine;
                Strsql += ",DatFecha as Fecha" + Environment.NewLine;
                Strsql += ",IntDocumento as Documento" + Environment.NewLine;
                Strsql += ",IntTipo as Tipo" + Environment.NewLine;
                Strsql += ",TblDetalleMovCaja1.IntFormaPago as FormaPagoCod" + Environment.NewLine;
                Strsql += ",TblDetalleMovCaja1.IntDenominacion as DenominacionCod" + Environment.NewLine;
                Strsql += ",TblDetalleMovCaja1.IntCant as Cantidad" + Environment.NewLine;
                Strsql += ",TblDetalleMovCaja1.IntValorUni as ValorUnitario" + Environment.NewLine;
                Strsql += ",TblDetalleMovCaja1.IntValor as Valor" + Environment.NewLine;
                Strsql += ",StrObs as Observaciones" + Environment.NewLine;
                Strsql += ",TblFormasdePago.StrDescripcion as FormaPagoDes" + Environment.NewLine;
                Strsql += ",'" + auth.App_Parametros.UsuarioNombre + "' as UsuarioNombre" + Environment.NewLine;
                Strsql += "FROM TblDetalleMovCaja1" + Environment.NewLine;
                Strsql += "Inner Join TblDetalleMovCaja On TblDetalleMovCaja1.IdDetReg = TblDetalleMovCaja.IdDetReg" + Environment.NewLine;
                Strsql += "Left Join TblFormasdePago On TblDetalleMovCaja1.IntFormaPago = TblFormasdePago.IntIdFormapago" + Environment.NewLine;

                Strsql += StrCondicion;
                return Strsql;
            }
            catch (Exception ex)
            {
                return "";
            }
        }

    }
}
