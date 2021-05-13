using DevExpress.XtraReports.UI;
using HGICtrlFormatos.Controladores;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
	public class Ctrl_IPlanillaPago
	{

		public Ctrl_IPlanillaPago(ModeloAutenticacion modelo_auth, TblEmpresas empresa)
		{
			autenticacion = modelo_auth;
			tblempresa = empresa;
		}

		public ModeloAutenticacion autenticacion;
		public TblEmpresas tblempresa;

		//AMTR private Cl_FuncionesForms FuncionesForms = new Cl_FuncionesForms(this);
		// Public Reporte1 As New XtraReport
		//AMTR public XtraReport Reporte;
		//AMTR public XtraReport ReporteW;
		public int XDestino;
		public bool SeparaDoc;
		public int IntFormato;
		public bool FormatoCargado = false;
		//AMTR public Thread trd;
		public int IntTipoFormato;
		public GruposReporte GrupoReporte;

		public XtraReport GenerarInforme(XtraReport Inf, ModeloAutenticacion auth, CondicionReporte PGrupoReporte)
		{
			try
			{
				GrupoReporte = new GruposReporte(PGrupoReporte);

				LlenarCombo(PGrupoReporte.GruposReporte.Nivel1);
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel2);
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel3);
				LlenarCombo(PGrupoReporte.GruposReporte.Nivel4);

				switch (PGrupoReporte.OperacionBoton)
				{
					case 0:
						{
							ImprimirPlanilla(ref Inf, auth, PGrupoReporte);
							break;
						}
					case 1:
						{
							// CtrlForma.Exportar(2, False, False)
							// AMTR ImprimirPlanillaLote(IntFormato, 2);
							break;
						}
					case 2:
						{
							// CtrlForma.Exportar(4, False, False)

							ImprimirPlanillaLote(ref Inf, auth, PGrupoReporte, tblempresa, tblempresa.IntFormatoDocumentoNom, 4);
							break;
						}
				}

				return Inf;
			}
			catch (Exception ex)
			{
				throw new ApplicationException(ex.Message, ex.InnerException);
			}
		}


		public void LlenarCombo(NivelReporte Pnivel)
		{
			//AMTR Pnivel.Combo.TxtClave.Text = "*";
			//AMTR Pnivel.Combo.CboDatos.Visible = true;
			Pnivel.Combo.Tabla = "";
			Pnivel.Combo.LblNombre.Text = "";

			var switchExpr2 = Pnivel.CboNivel.Text;
			switch (switchExpr2)
			{

				case "Sucursal":
					{
						Pnivel.Combo.Tabla = "TblSucursales";
						Pnivel.Combo.LblNombre.Text = "TblSucursales.StrIdSucursal";
						break;
					}

				case "CCosto":
					{
						Pnivel.Combo.Tabla = "TblCCosto";
						Pnivel.Combo.LblNombre.Text = "TblCCosto.StrIdCCosto";
						break;
					}
				case "SubCCosto":
					{
						Pnivel.Combo.Tabla = "TblSubCCosto";
						Pnivel.Combo.LblNombre.Text = "TblSubCCosto.StrIdSubCCosto";
						break;
					}
				case "Empleado":
					{
						Pnivel.Combo.Tabla = "TblEmpleados";
						Pnivel.Combo.LblNombre.Text = "TblEmpleados.StrIdEmpleado";
						break;
					}
				default:
					{
						break;
					}
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="Inf"></param>
		/// <param name="auth"></param>
		/// <param name="PGrupoReporte"></param>
		public void ImprimirPlanilla(ref XtraReport Inf, ModeloAutenticacion auth, CondicionReporte PGrupoReporte)
		{
			int Destino;

			//Obtiene el diseño del formato configurado en la empresa para la planilla de pago.
			Ctrl_Nomina ctrl_nomina = new Ctrl_Nomina(autenticacion);
			Inf = ctrl_nomina.Formato(HGICtrlUtilidades.TipoFormato.Planilla);

			Ctrl_FormatosNet ctrl_formatos = new Ctrl_FormatosNet(autenticacion);
			TblFormatosNet datos_formato = ctrl_formatos.Consultar(tblempresa.IntFormatoDocumentoNom);

			Destino = (datos_formato.IntDestino.HasValue) ? datos_formato.IntDestino.Value : 0;

			Cl_Informes Informe = new Cl_Informes(Inf, autenticacion);
			try
			{
				Informe.ImprimeDocumentoSinSubReporte(IntFormato, GetSqlImprimePlanilla("", false, false, auth, tblempresa, PGrupoReporte), ref Inf, false, 0, Destino, "", "3", auth);
			}
			catch (Exception ex)
			{
				//Cl_Funciones.DesplegarError(ex);
				throw new ApplicationException(ex.Message, ex.InnerException);
			}
		}

		private void ImprimirPlanillaLote(ref XtraReport Inf, ModeloAutenticacion auth, CondicionReporte PGrupoReporte, TblEmpresas tblempresa, int PFormato, int PDestino)
		{
			try
			{
				Cl_Informes Informe = new Cl_Informes(Inf, autenticacion);
				int i = 0;
				int Ndoc = 0;
				string[] SqlDoc = new string[2];
				string Empleado;
				string Strsql;
				int Envio;

				//Obtiene el diseño del formato configurado en la empresa para la planilla de pago.
				Ctrl_Nomina ctrl_nomina = new Ctrl_Nomina(autenticacion);
				Inf = ctrl_nomina.Formato(HGICtrlUtilidades.TipoFormato.Planilla);

				switch (PDestino)
				{
					/*AMTR case 2:
						{
							Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Documentos ... " + Environment.NewLine;
							break;
						}*/
					case 4:
						{
							// Strsql = GetSqlImprimePlanilla("", True, True)
							Strsql = "select Distinct Empleado,Nombre,Mail from (" + GetSqlImprimePlanilla("", true, true, autenticacion, tblempresa, PGrupoReporte) + ") T";
							Cl_FuncionesBD.ValidaEmail(Strsql, 1);
							//AMTR Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Mensajes ... " + Environment.NewLine;
							break;
						}
				}

				//AMTR Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, true, false);
				Strsql = GetSqlImprimePlanilla("", true, false, auth, tblempresa, PGrupoReporte);

				Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, auth.BD_Servidor, auth.BD_Nombre, 1, auth.BD_Usuario, auth.BD_Clave, auth.App_Codigo, auth.App_Usuario);
				DataTable Lector = new DataTable();

				Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables[0];

				string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.BD_Servidor, auth.BD_Nombre, 1, auth.BD_Usuario, auth.BD_Clave, 1, auth.App_Usuario);

				Envio = Cl_FuncionesBD.GetCorreoEnvio(conexion_sql);
				int J;
				J = 0;

				if (Lector.Rows.Count == 0)
					throw new ApplicationException("El Documento no tiene datos");

				Array.Resize(ref SqlDoc, Lector.Rows.Count);

				for (J = 0; J <= Lector.Rows.Count - 1; J++)
				{
					Empleado = System.Convert.ToString(Lector.Rows[J]["Empleado"]);
					// SqlDoc(J) = GetSqlImprimePlanilla(Empleado)
					Strsql = GetSqlImprimePlanilla(Empleado, false, false, auth, tblempresa, PGrupoReporte);
					Informe.ImprimeDocumentoSinSubReporte(PFormato, Strsql, ref Inf, true, Envio, PDestino, Empleado, "3", auth);
				}
				/*AMTR Cl_Funciones.PararBarraProgreso();*/

				DataTable dt = new DataTable();
				Informe.FinalizaImpresionLote(PDestino, Envio, auth, ref dt);
				Inf.DataSource = dt;
			}
			catch (Exception ex)
			{
				//AMTR Cl_Funciones.DesplegarError(ex);
				throw new ApplicationException(ex.Message, ex.InnerException);
			}
		}



		/// <summary>
		/// Nivel1: Sucursal
		/// Nivel2: Centro Costo
		/// Nivel3: SubCentro Costo
		/// Nivel4: Empleado
		/// Combo1: Novedades
		/// Combo2: Vacaciones
		/// Filtro1: General
		/// Filtro2: Vacaciones
		/// Filtro3: Retirados
		/// </summary>
		/// <param name="PEmpleado"></param>
		/// <param name="PbolResumen"></param>
		/// <param name="PBolValidaMail"></param>
		/// <param name="auth"></param>
		/// <param name="tblempresa"></param>
		/// <param name="PGrupoReporte"></param>
		/// <returns></returns>
		public string GetSqlImprimePlanilla(string PEmpleado, bool PbolResumen, bool PBolValidaMail, ModeloAutenticacion auth, TblEmpresas tblempresa, CondicionReporte PGrupoReporte)
		{
			try
			{
				if (PbolResumen)
					return Cl_FuncionesFormatos.GetSqlPlanillaRes(
						PGrupoReporte.GruposReporte.Nivel4.Combo,
						PGrupoReporte.GruposReporte.Nivel1.Combo,
						PGrupoReporte.GruposReporte.Nivel2.Combo,
						PGrupoReporte.GruposReporte.Nivel3.Combo,
						PGrupoReporte.Combo2, PBolValidaMail,
						PGrupoReporte.Filtro1,
						PGrupoReporte.Filtro2,
						PGrupoReporte.Filtro3, auth);

				return Cl_FuncionesFormatos.GetSqlPlanilla(PEmpleado,
						PGrupoReporte.GruposReporte.Nivel4.Combo,
						PGrupoReporte.GruposReporte.Nivel1.Combo,
						PGrupoReporte.GruposReporte.Nivel2.Combo,
						PGrupoReporte.GruposReporte.Nivel3.Combo,
						PGrupoReporte.Combo2, PGrupoReporte.Filtro1,
						PGrupoReporte.Filtro2, PGrupoReporte.Filtro3,
						PGrupoReporte.Combo1, auth
						);
			}
			catch (Exception ex)
			{
				throw new ApplicationException(ex.Message, ex.InnerException);
			}
		}



	}
}
