using DevExpress.XtraReports.UI;
using HGICtrlGeneral;
using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGICtrlFormatos.Informes
{
	public partial class Ctrl_ITesoreria
	{

		private void ImprimirBanco(ref XtraReport Inf, CondicionReporte PGrupoReporte, string PFuente, float PTamano, ModeloAutenticacion auth)
		{

			Cl_VariablesGlobales.FormatoIValor = tblempresa.StrFormatoIValor;
			PTamano = Convert.ToInt16(tblempresa.StrFuenteTamano);
			PFuente = tblempresa.StrFuenteNombre;

			Cl_Informes Informe = new Cl_Informes(Inf, auth);
			string PstrCaracteristicas = string.Empty;
			string PstrInforme = "";
			int PintAlto;
			int PintArr;
			bool PBolNegrilla1 = true;
			// Dim pBolNegrilla As Boolean
			int PBorde = 0;
			bool PBolEstilo = false;
			string StrSql;

			var VCampos = new Cl_VariablesGlobales.CamposInf[31];

			Informe.SetAnchoCampo(ref VCampos, 1, 60);
			Informe.SetAnchoCampo(ref VCampos, 2, 20);
			Informe.SetAnchoCampo(ref VCampos, 3, 60);
			Informe.SetAnchoCampo(ref VCampos, 4, 60);
			Informe.SetAnchoCampo(ref VCampos, 5, 80);
			Informe.SetAnchoCampo(ref VCampos, 6, 220);
			Informe.SetAnchoCampo(ref VCampos, 7, 100);
			Informe.SetAnchoCampo(ref VCampos, 8, 100);
			Informe.SetAnchoCampo(ref VCampos, 9, 100);
			Informe.SetAnchoCampo(ref VCampos, 11, 80);
			Informe.SetAnchoCampo(ref VCampos, 12, 20);
			Informe.SetAnchoCampo(ref VCampos, 13, 700);
			Informe.SetAnchoCampo(ref VCampos, 14, 80);

			nombre_informe = "Bancos";

			//Agrega nombre de tabla y tambien tabla con Campo para hacer el where
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel1);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel2);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel3);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel4);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel5);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel6);
			LlenarCombo(PGrupoReporte.GruposReporte.Nivel7);

			StrSql = SqlBanco(PGrupoReporte);
			PstrInforme = PGrupoReporte.Titulo_Informe;

			PstrCaracteristicas = "Periodo " + autenticacion.App_Parametros.UsuarioPeriodo + " de " + autenticacion.App_Parametros.UsuarioAnyo;

			if (IntExpresado > 1)
				PstrCaracteristicas = PstrCaracteristicas + "  Expresado en  " + PGrupoReporte.ExpresadoEn;

			PstrInforme = PstrInforme.ToUpper();
			PstrCaracteristicas = PstrCaracteristicas.ToUpper();

			Informe.CrearInforme(ref Inf, StrSql, "INFORME", auth, tblempresa);

			Array.Resize(ref Informe.ACampos, 0);
			PintAlto = 15;
			PintArr = 82;
			Informe.LlenarArr(VCampos[1], "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[2], "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[3], "DCTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[4], "DOC REF", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[5], "TERCERO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[6], "NOMBRE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[7], "ABONO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[8], "CARGO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[9], "SALDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, true, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, true, true, PFuente, PTamano);

			Array.Resize(ref Informe.ACampos, 0);
			//AMTR PintAlto = Forma.GrupoReporte.Nivel1.TxtAlto.Text;			
			PintAlto = 30;
			PintArr = 0;
			PBolNegrilla1 = true;
			//AMTR PBorde = Forma.GrupoReporte.Nivel1.CboBorde.EditValue;
			PBorde = 0;
			string PSaldoI;
			string PSaldoF;

			// PSaldoI = Format(Cl_FuncionesBD.GetBancoSaldoCampoDouble(Banco.TxtClave.Text, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntSaldoI", False), "0,0")
			// PSaldoF = Format(Cl_FuncionesBD.GetBancoSaldoCampoDouble(Banco.TxtClave.Text, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntSaldoF", False), "0,0")

			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

			PSaldoI = Cl_FuncionesBD.GetBancoSaldoCampoDouble(GrupoReporte.Nivel1.Combo.TxtClave.Text, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, "IntSaldoI", false, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, conexion_sql).ToString(Cl_VariablesGlobales.FormatoIValor);

			PSaldoF = Cl_FuncionesBD.GetBancoSaldoCampoDouble(GrupoReporte.Nivel1.Combo.TxtClave.Text, autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, "IntSaldoF", false, autenticacion.App_Parametros.UsuarioCodigoEmpresa, autenticacion.App_Parametros.UsuarioAnyo, conexion_sql).ToString(Cl_VariablesGlobales.FormatoIValor);

			// PSaldoI = Cl_FuncionesBD.GetBancoSaldoCampoDouble(Forma.GrupoReporte.Nivel1.Combo.TxtClave.Text, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntSaldoI", False)
			// PSaldoF = Cl_FuncionesBD.GetBancoSaldoCampoDouble(Forma.GrupoReporte.Nivel1.Combo.TxtClave.Text, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntSaldoF", False)
			// 'PSaldoI = String.Format(PSaldoI, Cl_VariablesGlobales.FormatoIValor1)
			// PSaldoI = String.Format(PSaldoI, "#,###")
			// PSaldoF = Format(PSaldoF, Cl_VariablesGlobales.FormatoIValor1)

			Informe.LlenarArr(VCampos[11], "BANCO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[12], "Banco", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[13], "Desbanco", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[11], "SALDO INICIAL", 15, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PBolNegrilla1, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			// Informe.LlenarArr(VCampos(13), "SaldoI", 15, PintAlto, 1, 1, 1, 0, PFuente, Ptamano, PBolNegrilla, 0,Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos[13], PSaldoI, 15, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PBolNegrilla1, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[11], "SALDO FINAL", 30, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PBolNegrilla1, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			// Informe.LlenarArr(VCampos(13), "SaldoF", 30, PintAlto, 1, 1, 1, 0, PFuente, Ptamano, PBolNegrilla, 0,Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos[13], PSaldoF, 30, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PBolNegrilla1, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);

			Informe.CrearGrupoAnt("Grupo1", "Banco", "Banco", 1, 60, PBolNegrilla1, false, true, Informe.ACampos);

			Array.Resize(ref Informe.ACampos, 0);
			//PintAlto = PGrupoReporte.GruposReporte.Nivel2.TxtAlto.Text;
			PintAlto = 15;
			PintArr = 0;
			PBolNegrilla1 = false;
			//PBorde = PGrupoReporte.GruposReporte.Nivel2.CboBorde.EditValue;
			PBorde = 0;

			bool VisDet = false;
			// VisDet = PGrupoReporte.Nivel2.ChkAgrupa.Checked
			VisDet = PGrupoReporte.GruposReporte.Nivel2.ChkMuestra.Checked;

			Informe.LlenarArr(VCampos[1], "Fecha", PintArr, PintAlto, 1, 2, 0, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[2], "IntTipoRecibo", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[3], "IntRecibo", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[4], "Documento", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[5], "Tercero", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[6], "Nombre", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[7], "1", PintArr, PintAlto, 1, 1, 1, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[8], "2", PintArr, PintAlto, 1, 1, 1, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[9], "saldo", PintArr, PintAlto, 1, 1, 1, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			// Informe.CrearDetalle("Detalle", "StrCodigo", 1, 5, True, PBolEstilo, Informe.ACampos, False, 1)

			Informe.CrearDetalle("Detalle", "StrCodigo", true, 5, VisDet, PBolEstilo, false, 1);

			PBolNegrilla1 = true;
			Array.Resize(ref Informe.ACampos, 0);
			PintArr = 10;
			PintAlto = 15;

			Informe.LlenarArr(VCampos[6], "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PBolNegrilla1, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", false);
			Informe.LlenarArr(VCampos[7], "1", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla1, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);
			Informe.LlenarArr(VCampos[8], "2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla1, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, false);

			Informe.CrearTotal("Total", 5, Informe.ACampos);

			//AMTR Informe.MostrarInformeSimple();
		}

		public string SqlBanco(CondicionReporte PGruponivel)
		{
			string StrSql = "";

			string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, 1, autenticacion.App_Usuario);

			Cl_FuncionesBD.GeneraSaldosXBanco(autenticacion.App_Parametros.UsuarioAnyo, autenticacion.App_Parametros.UsuarioPeriodo, "0", autenticacion.BD_Servidor, autenticacion.BD_Nombre, 1, autenticacion.BD_Usuario, autenticacion.BD_Clave, autenticacion.App_Codigo, autenticacion.App_Usuario, autenticacion.App_Parametros.UsuarioCodigoEmpresa, conexion_sql);

			string StrCondicion;

			QuitaRelaciones();
			SetRelaciones();
			EvaluarListas(PGruponivel.GruposReporte, PGruponivel.ExpresadoEn);

			StrCondicion = " Where TblDocPagos.intempresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
			// StrCondicion = StrCondicion & " And  TblDocPagos.DatFecha >= '" & Cl_VariablesGlobales.FechaInicial & "'"
			// StrCondicion = StrCondicion & " And TblDocPagos.DatFecha <= '" & Cl_VariablesGlobales.FechaFinal & "'"
			// StrCondicion = StrCondicion & Forma.GrupoReporte.Nivel1.Combo.TxtClave.Text
			StrCondicion += PGruponivel.GruposReporte.GetCondicion() + Environment.NewLine;

			if (PGruponivel.OptIntervalo.Equals("Periodo"))
			{
				StrCondicion += " And TblDocPagos.IntAno = " + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
				StrCondicion += " And TblDocPagos.IntPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;
			}
			else
				StrCondicion += " And cast(left(TblDocPagos.DatFecha,11) as datetime) BETWEEN '" + PGruponivel.Fecha_Desde.ToString(Cl_Fecha.formato_fecha_hginet) + "' AND '" + PGruponivel.Fecha_Hasta.ToString(Cl_Fecha.formato_fecha_hginet) + "'" + Environment.NewLine;

			StrCondicion += PGruponivel.GruposReporte.GetCondicion() + Environment.NewLine;

			StrCondicion += " And TblTransacciones.intCuadre <> 0" + Environment.NewLine;
			// StrCondicion = StrCondicion & " And Tblforpagos.StrBanco = '" & Banco.TxtClave.Text & "'"
			StrCondicion += " And TblSaldosBancos.intEmpresa = " + autenticacion.App_Parametros.UsuarioCodigoEmpresa + Environment.NewLine;
			StrCondicion += " And TblSaldosBancos.intAno = " + autenticacion.App_Parametros.UsuarioAnyo + Environment.NewLine;
			StrCondicion += " And TblSaldosBancos.intPeriodo = " + autenticacion.App_Parametros.UsuarioPeriodo + Environment.NewLine;

			StrSql = " SELECT TblTerceros.StrIdTercero as Tercero, TblTerceros.StrNombre as Nombre,Tblforpagos.IntRegistro,Tblforpagos.StrBanco as Banco, TblDocPagos.DatFecha as Fecha, Tblforpagos.IntTipoRecibo, Tblforpagos.IntRecibo, Tblforpagos.StrDocumento as Documento,  TblFormasdePago.StrDescripcion, TblBancos.StrIdBanco" + Environment.NewLine;

			StrSql += ", Sum(TblSaldosBancos.IntSaldoI) / " + IntExpresado + " as SaldoI" + Environment.NewLine;
			StrSql += ", Sum(TblSaldosBancos.IntSaldoF) / " + IntExpresado + " as SaldoF" + Environment.NewLine;
			StrSql += ", TblBancos.StrDescripcion as DesBanco" + Environment.NewLine;
			StrSql += ", Sum(Tblforpagos.IntSaldo) / " + IntExpresado + " AS Saldo" + Environment.NewLine;
			// StrSql = StrSql & ", (CASE TblForpagos.IntNaturaleza When 1 THEN Sum(abs(Tblforpagos.IntValor*TblTransacciones.intCuadre))  ELSE 0 END) AS '1'"
			// StrSql = StrSql & ", (CASE TblForPagos.IntNaturaleza When 2 THEN Sum(abs(Tblforpagos.IntValor*TblTransacciones.intCuadre))  ELSE 0 END) AS '2' "
			StrSql += ", (CASE TblForpagos.IntNaturaleza When 1 THEN Sum(Tblforpagos.IntValor) / " + IntExpresado + "  ELSE 0 END) AS '1'" + Environment.NewLine;
			StrSql += ", (CASE TblForPagos.IntNaturaleza When 2 THEN Sum(Tblforpagos.IntValor) / " + IntExpresado + " ELSE 0 END) AS '2' " + Environment.NewLine;

			// StrSql = StrSql & ", (CASE TblForPagos.IntNaturaleza When 2 THEN Sum(abs(Tblforpagos.IntValor*TblTransacciones.intCuadre))  ELSE 0 END) AS '2' "
			StrSql += " FROM TblForpagos" + Environment.NewLine;
			StrSql += " INNER JOIN TblDocPagos ON  TblDocPagos.IntEmpresa = Tblforpagos.IntEmpresa and  TblDocPagos.IntTipoRecibo = Tblforpagos.IntTipoRecibo And TblDocPagos.IntRecibo = Tblforpagos.IntRecibo " + Environment.NewLine;
			StrSql += " INNER JOIN TblTransacciones ON TblTransacciones.IntidTransaccion = TblDocPagos.IntTipoRecibo AND TblTransacciones.IntEmpresa = TblDocPagos.IntEmpresa " + Environment.NewLine;
			StrSql += " INNER JOIN TblTerceros ON TblTerceros.StrIdTercero = TblDocPagos.StrTercero" + Environment.NewLine;
			StrSql += " INNER JOIN TblFormasdePago on TblFormasdePago.IntIdFormaPago = Tblforpagos.IntForPago" + Environment.NewLine;
			StrSql += " LEFT JOIN TblBancos ON TblBancos.StrIdBanco = Tblforpagos.StrBanco" + Environment.NewLine;
			StrSql += " LEFT JOIN TblSaldosBancos ON TblSaldosBancos.StrBanco = TblBancos.StrIdBanco" + Environment.NewLine;
			StrSql += StrCondicion + Environment.NewLine;
			StrSql += "GROUP BY Tblforpagos.IntRegistro,Tblforpagos.StrBanco, TblDocPagos.DatFecha, Tblforpagos.IntTipoRecibo, Tblforpagos.IntRecibo, Tblforpagos.StrDocumento, TblTerceros.StrIdTercero, TblTerceros.StrNombre, TblFormasdePago.StrDescripcion, TblBancos.StrIdBanco,TblForpagos.IntNaturaleza,TblBancos.StrDescripcion" + Environment.NewLine;
			// StrSql += "ORDER BY TblDocPagos.DatFecha, Tblforpagos.IntTipoRecibo, Tblforpagos.IntRecibo" & vbCrLf
			// StrSql += "ORDER BY TblDocPagos.DatFecha, TblDocPagos.InttipoRecibo, TblDocPagos.IntRecibo, TblforPAgos.StrDocumento" & vbCrLf
			StrSql += "ORDER BY TblDocPagos.DatFecha, TblForPagos.IntRegistro,TblForpagos.IntTipoRecibo,TblForpagos.IntRecibo,TblForpagos.StrDocumento" + Environment.NewLine;

			return StrSql;
		}

		public static List<ObjListaCampos> ListaCamposBancos()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Banco", ruta_servicio = "api/Bancos/Consultar" });
				Lista.Add(new ObjListaCampos() { Campo = "Detalle", ruta_servicio = "" });

				return Lista;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public static List<ObjListaCampos> ListaCamposDefectoBancos()
		{
			try
			{
				List<ObjListaCampos> Lista = new List<ObjListaCampos>();
				Lista.Add(new ObjListaCampos() { Campo = "Banco", ruta_servicio = "api/Bancos/Consultar", Muestra = true, Alto = "30" });
				Lista.Add(new ObjListaCampos() { Campo = "Detalle", ruta_servicio = "", Muestra = true, Alto = "15" });
				return Lista;
			}
			catch (Exception)
			{
				throw;
			}
		}


	}
}
