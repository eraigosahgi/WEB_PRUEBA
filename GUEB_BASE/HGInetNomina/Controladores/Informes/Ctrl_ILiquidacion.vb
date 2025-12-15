Imports FworkHgi
Imports System.IO
Imports DevExpress.XtraReports.UI
Imports System.Threading

''' <summary>
''' Clase controladora del formulario Reportes Mantenimiento
''' </summary>
''' <remarks></remarks>

Public Class Ctrl_ILiquidacion
	Public Structure Relaciones
		Dim StrRelacion As String
		Dim BolRelacion As Boolean
	End Structure
	Private Forma As FrmILiquidacion
	Dim PintAlto As Integer
	Dim PintArr As Integer
	Dim StrCondicion As String = ""
	Dim IntExpresado As Long = 1
	Dim j As Integer
	Dim RelEmpleado As Relaciones
	Dim RelTipoAusentismo As Relaciones
	Dim PCargo As Relaciones
	Dim PBanco As Relaciones
	Dim PSucursal As Relaciones
	Dim PCCosto As Relaciones
	Dim PSubCCosto As Relaciones
	Dim PEntidad As Relaciones
	Dim PFormadePago As Relaciones
	Dim RelConcepto1 As Relaciones
	Dim RelGrupoConcepto As Relaciones
	Dim RelTurno As Relaciones
	Dim RelPuesto As Relaciones
	Dim Fecha, FechaInicial, FechaFinal As Date
	Dim Dias As Integer

	Sub New(ByVal _forma As FrmILiquidacion)
		Forma = _forma
	End Sub



	''' <summary>
	''' Generar el respectivo informe
	''' </summary>
	''' <remarks></remarks>
	Public Sub GenerarInforme()
		Dim sql As String = ""
		'Dim UltSecc As Byte = 0
		Dim PstrCaracteristicas As String = ""
		Dim cmd As New Cl_EjecutarSQL(1)
		Dim Fuente As String = Cl_FuncionesBD.GetEmpresaCampoString("StrFuenteNombre")
		Dim Tamano As Double = Cl_FuncionesBD.GetEmpresaCampoDouble("StrFuenteTamano")

		Forma.GrupoReporte.GetParametros()

		Try
			'CL_FuncionesFastReport.VisualizarInformeGen(cmd.SelectSqlDataSet(sql, "TB1"), "TB1", InformesNomina.Rinforme("Planilla"), "Planilla de nomina")
			'sql = "select * from TblEmpleados"
			PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			Select Case Forma.Informe.CboInforme.Text
				Case "Liquidacion", "Ausentismo"
					ImprimirLiquidacion(Forma.GrupoReporte, Fuente, Tamano)
				Case "Novedades"
					ImprimirNovedades(Forma.GrupoReporte, Fuente, Tamano)
				Case "Novedades Turno"
					ImprimirNovedadesTurno(Forma.GrupoReporte, Fuente, Tamano)
				Case "Prenómina"
					ImprimirPlanillaPago(Forma.GrupoReporte, Fuente, Tamano)
				Case "Relacion de Pagos"
					ImprimirRelaciondePagos(Forma.GrupoReporte, Fuente, Tamano)
				Case "Saldos"
					ImprimirSaldos(Forma.GrupoReporte, Fuente, Tamano)
				Case "Empleados Turno"
					ImprimirEmpleadoTurno(Forma.GrupoReporte, Fuente, Tamano)
				Case Else
					Cl_FuncionesForms.NoCampo()


			End Select







		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub





	Private Sub QuitaRelaciones()
		RelEmpleado.BolRelacion = False

		PCargo.BolRelacion = False
		PBanco.BolRelacion = False
		PSucursal.BolRelacion = False
		PCCosto.BolRelacion = False
		PSubCCosto.BolRelacion = False
		PEntidad.BolRelacion = False
		PFormadePago.BolRelacion = False
		RelConcepto1.BolRelacion = False
		RelGrupoConcepto.BolRelacion = False
		RelTipoAusentismo.BolRelacion = False
		RelTurno.BolRelacion = False
		RelPuesto.BolRelacion = False

	End Sub
	Private Function EvaluarRelaciones() As String
		Dim Strsql As String = ""
		If RelEmpleado.BolRelacion Then
			Strsql += RelEmpleado.StrRelacion
		End If
		If PCargo.BolRelacion Then
			Strsql += PCargo.StrRelacion
		End If
		If PSucursal.BolRelacion Then
			Strsql += PSucursal.StrRelacion
		End If
		If PCCosto.BolRelacion Then
			Strsql += PCCosto.StrRelacion
		End If
		If PSubCCosto.BolRelacion Then
			Strsql += PSubCCosto.StrRelacion
		End If
		If PEntidad.BolRelacion Then
			Strsql += PEntidad.StrRelacion
		End If
		If PFormadePago.BolRelacion Then
			Strsql += PFormadePago.StrRelacion
		End If
		If PBanco.BolRelacion Then
			Strsql += PBanco.StrRelacion
		End If
		If RelConcepto1.BolRelacion Then
			Strsql += RelConcepto1.StrRelacion
		End If
		If RelGrupoConcepto.BolRelacion Then
			Strsql += RelGrupoConcepto.StrRelacion
		End If
		If RelTipoAusentismo.BolRelacion Then
			Strsql += RelTipoAusentismo.StrRelacion
		End If
		If RelTurno.BolRelacion Then
			Strsql += RelTurno.StrRelacion
		End If
		If RelPuesto.BolRelacion Then
			Strsql += RelPuesto.StrRelacion
		End If


		Return Strsql

	End Function
	Private Sub SetRelaciones()

		PCargo.StrRelacion = "INNER JOIN TblCargos ON TblEmpleados.StrCargo = TblCargos.StrIdCargo" & vbCrLf
		PSucursal.StrRelacion = "INNER JOIN TblSucursales ON TblEmpleados.IntEmpresaE  =  TblSucursales.IntEmpresa and  TblEmpleados.StrSucursal = TblSucursales.StrIdSucursal" & vbCrLf
		PCCosto.StrRelacion = "INNER JOIN TblCCosto ON TblEmpleados.IntEmpresaE = TblCCosto.IntEmpresa and TblEmpleados.StrCCosto = TblCCosto.StrIdCCosto" & vbCrLf
		PSubCCosto.StrRelacion = "INNER JOIN TblSubCCosto ON TblEmpleados.IntEmpresaE = TblSubCCosto.IntEmpresa and  TblEmpleados.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" & vbCrLf
		Select Case Forma.Informe.CboInforme.Text
			Case "Liquidacion", "Ausentismo"
				RelEmpleado.StrRelacion = "INNER JOIN TblEmpleados ON TblLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
				RelConcepto1.StrRelacion = "INNER JOIN TblConceptosNom ON TblLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
				RelGrupoConcepto.StrRelacion = "LEFT JOIN TblGruposConcepto ON TblConceptosNom.IntGrupo = TblGruposConcepto.IntIdGrupo" & vbCrLf
				RelTipoAusentismo.StrRelacion = "INNER JOIN QryTipoAusentismo ON TblConceptosNom.IntTipoAusentismo = QryTipoAusentismo.Codigo" & vbCrLf
				RelPuesto.StrRelacion = "INNER JOIN TblPuesto ON TblEmpleados.StrPuesto = TblPuesto.StrIdPuesto" & vbCrLf
			Case "Novedades"
				RelEmpleado.StrRelacion = "INNER JOIN TblEmpleados ON TblNovedadesP.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
				RelConcepto1.StrRelacion = "INNER JOIN TblConceptosNom ON TblNovedadesP.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
			Case "Prenómina"


				RelEmpleado.StrRelacion = "INNER JOIN TblEmpleados ON QryLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
				RelEmpleado.StrRelacion += "INNER JOIN tblNetos ON QryLiquidacion.StrEmpleado = TblNetos.StrEmpleado " & vbCrLf
				RelEmpleado.StrRelacion += "And QryLiquidacion.IntContrato = TblNetos.IntContrato  And QryLiquidacion.IntEmpresa = TblNetos.IntEmpresa" & vbCrLf
				RelEmpleado.StrRelacion += "And QryLiquidacion.IntAno= TblNetos.IntAno And QryLiquidacion.IntPeriodo= TblNetos.IntPeriodo and QryLiquidacion.IntNomina= TblNetos.IntNomina" & vbCrLf
				RelConcepto1.StrRelacion = "INNER JOIN TblConceptosNom ON QryLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf

			Case "Relacion de Pagos"
				RelEmpleado.StrRelacion = "INNER JOIN TblEmpleados ON TblNetos.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
				PBanco.StrRelacion = "INNER JOIN TblBancos ON TblNetos.StrBancoOr = TblBancos.StrIdBanco" & vbCrLf

				PFormadePago.StrRelacion = "INNER JOIN TblFormasdePAgo ON TblNetos.IntFormaPago = TblFormasdePago.IntIdFormaPago" & vbCrLf
				PEntidad.StrRelacion = "INNER JOIN TblEntidades ON TblNetos.StrEntidadF = TblEntidades.StrIdEntidad" & vbCrLf

			Case "Saldos"
				RelEmpleado.StrRelacion = "INNER JOIN TblEmpleados ON TblSaldosNom.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
				RelConcepto1.StrRelacion = "INNER JOIN TblConceptosNom ON TblSaldosNom.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
			Case "Novedades Turno"
				RelTurno.StrRelacion = "INNER JOIN TblTurnos ON TblNovedadesTurnoP.IntTurno = TblTurnos.IntIdTurno" & vbCrLf
				RelConcepto1.StrRelacion = "INNER JOIN TblConceptosNom ON TblNovedadesTurnoP.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
				PSucursal.StrRelacion = "INNER JOIN TblSucursales ON TblNovedadesTurnoP.IntEmpresa = TblSucursales.IntEmpresa and TblNovedadesTurnoP.StrSucursal = TblSucursales.StrIdSucursal" & vbCrLf
				PCCosto.StrRelacion = "INNER JOIN TblCCosto ON TblNovedadesTurnoP.IntEmpresa = TblCCosto.IntEmpresa and TblNovedadesTurnoP.StrCCosto = TblCCosto.StrIdCCosto" & vbCrLf
				PSubCCosto.StrRelacion = "INNER JOIN TblSubCCosto ON TblNovedadesTurnoP.IntEmpresa = TblSubCCosto.IntEmpresa and TblNovedadesTurnoP.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" & vbCrLf
			Case "Empleados Turno"
				RelEmpleado.StrRelacion = "INNER JOIN TblEmpleados ON TblTurnoLaboradoPeriodo.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
				RelPuesto.StrRelacion = "INNER JOIN TblPuesto ON TblTurnoLaboradoPeriodo.StrPuesto = TblPuesto.StrIdPuesto" & vbCrLf
			Case Else
				Cl_FuncionesForms.NoCampo()
		End Select
		If Cl_VariablesGlobales.CCCostoLiquidacion = 1 Then
			Select Case Forma.Informe.CboInforme.Text
				Case "Liquidacion", "Ausentismo"
					PSucursal.StrRelacion = " INNER JOIN TblSucursales ON TblLiquidacion.IntEmpresa = TblSucursales.Intempresa and TblLiquidacion.StrSucursal = TblSucursales.StrIdSucursal " & vbCrLf
					PCCosto.StrRelacion = " INNER JOIN TblCCosto ON  TblLiquidacion.IntEmpresa = TblCCosto.IntEmpresa and TblLiquidacion.StrCCosto = TblCCosto.StrIdCCosto " & vbCrLf
					PSubCCosto.StrRelacion = " INNER JOIN TblSubCCosto ON TblLiquidacion.IntEmpresa = TblSubCCosto.IntEmpresa And TblLiquidacion.StrSubCCosto = TblSubCCosto.StrIdSubCCosto " & vbCrLf
				Case "Prenómina"

					PSucursal.StrRelacion = " INNER JOIN TblSucursales ON QryLiquidacion.IntEmpresa = TblSucursales.IntEmpresa and  QryLiquidacion.StrSucursal = TblSucursales.StrIdSucursal " & vbCrLf
					PCCosto.StrRelacion = " INNER JOIN TblCCosto ON QryLiquidacion.IntEmpresa = TblCCosto.IntEmpresa and QryLiquidacion.StrCCosto = TblCCosto.StrIdCCosto " & vbCrLf
					PSubCCosto.StrRelacion = " INNER JOIN TblSubCCosto ON QryLiquidacion.IntEmpresa = TblSubCCosto.IntEmpresa and  QryLiquidacion.StrSubCCosto = TblSubCCosto.StrIdSubCCosto " & vbCrLf
			End Select

		End If



	End Sub
	Public Sub EvaluarListas(ByVal PGruponivel As GruposReporte)
		'IntExpresado = 1
		'Select Case Forma.ExpresadoEn.Text
		'    Case "Miles"
		'        IntExpresado = 1000
		'    Case "Millones"
		'        IntExpresado = 1000000
		'End Select
		EvaluarCampos(PGruponivel)

	End Sub
	Private Sub EvaluarCampos(ByRef PGrupoReporte As GruposReporte)

		Dim j As Integer
		For j = 1 To PGrupoReporte.VItems
			PGrupoReporte.LimpiarCampos(j)
			If PGrupoReporte.AGrupoRep(j).Campo <> "" Then


				With PGrupoReporte.ACampos(j)


					Select Case Forma.Informe.CboInforme.Text

						Case "Novedades", "Liquidacion", "Ausentismo", "Novedades Turno", "Empleados Turno"
							Select Case PGrupoReporte.AGrupoRep(j).Campo
								Case "Año"
									.StrCampoC = " TblCalendarioNom.IntAno "
									.StrCampoD = " TblCalendarioNom.IntAno "
								Case "CCosto"
									.StrCampoC = " TblCCosto.StrIdCCosto "
									.StrCampoD = " TblCCosto.StrDescripcion "
									PCCosto.BolRelacion = True
								Case "Concepto"
									.StrCampoC = " TblConceptosNom.StrIdConcepto "
									.StrCampoD = " TblConceptosNom.StrDescripcion "
									RelConcepto1.BolRelacion = True
								Case "Contrato"
									.StrCampoC = "TblLiquidacion.IntContrato" & vbCrLf
									.StrCampoD = "TblLiquidacion.IntContrato" & vbCrLf
								Case "Documento"
									.StrCampoC = "TblLiquidacion.IntDocumento" & vbCrLf
									.StrCampoD = "TblLiquidacion.IntDocumento" & vbCrLf

								Case "Empleado"
									.StrCampoC = " TblEmpleados.StrIdEmpleado "
									.StrCampoD = " TblEmpleados.StrNombre "
									RelEmpleado.BolRelacion = True

								Case "Grupo"
									.StrCampoC = " TblGruposConcepto.IntIdGrupo"
									.StrCampoD = " TblGruposConcepto.StrDescripcion "
									RelConcepto1.BolRelacion = True
									RelGrupoConcepto.BolRelacion = True
								Case "Periodo"
									.StrCampoC = " TblCalendarioNom.IntAno "
									.StrCampoD = " TblCalendarioNom.IntPeriodo "
								Case "Sucursal"
									.StrCampoC = " TblSucursales.StrIdSucursal "
									.StrCampoD = " TblSucursales.StrDescripcion "
									PSucursal.BolRelacion = True
								Case "SubCCosto"
									.StrCampoC = " TblSubCCosto.StrIdSubCCosto "
									.StrCampoD = " TblSubCCosto.StrDescripcion "
									PSubCCosto.BolRelacion = True
								Case "TipoAusentismo"
									.StrCampoC = " QryTipoAusentismo.Codigo "
									.StrCampoD = " QryTipoAusentismo.Descripcion "
									RelConcepto1.BolRelacion = True
									RelTipoAusentismo.BolRelacion = True
								Case "Turno"
									.StrCampoC = " Tblturnos.IntIdTurno "
									.StrCampoD = " Tblturnos.StrDescripcion "
									RelTurno.BolRelacion = True
								Case "Puesto"
									.StrCampoC = " TblPuesto.StrIdPuesto "
									.StrCampoD = " TblPuesto.StrDescripcion "
									RelPuesto.BolRelacion = True
								Case "Cargo"
									.StrCampoC = " TblCargos.StrIdCargo "
									.StrCampoD = " TblCargos.StrNombre "
									PCargo.BolRelacion = True
									RelEmpleado.BolRelacion = True

								Case ""


								Case Else
									Cl_FuncionesForms.NoCampo()

							End Select
						Case "Prenómina"
							Select Case PGrupoReporte.AGrupoRep(j).Campo
								Case "Empleado"
									.StrCampoC = " cast(TblEmpleados.StrIdEmpleado as varchar) + '  ' + cast(QryLiquidacion.IntContrato as varchar)  "
									.StrCampoC = "TblEmpleados.StrIdEmpleado"
									'.StrCampoD = " QryLiquidacion.IntContrato "
									.StrCampoD = "TblEmpleados.StrNombre"

									.StrCampo1 = "TblNetos.IntSalario"
									'.StrCampo3 = " QryLiquidacion.IntContrato "

									RelEmpleado.BolRelacion = True
								Case "Concepto"
									.StrCampoC = " TblConceptosnom.StrIdConcepto "
									.StrCampoD = " TblConceptosNom.StrDescripcion "

								Case "Documento"
									.StrCampoC = "QryLiquidacion.IntDocumento" & vbCrLf
									.StrCampoD = "QryLiquidacion.IntDocumento" & vbCrLf

								Case "Sucursal"
									.StrCampoC = " TblSucursales.StrIdSucursal "
									.StrCampoD = " TblSucursales.StrDescripcion "
									RelEmpleado.BolRelacion = True
									PSucursal.BolRelacion = True
								Case "CCosto"
									.StrCampoC = " TblCCosto.StrIdCCosto "
									.StrCampoD = " TblCCosto.StrDescripcion "
									RelEmpleado.BolRelacion = True
									PCCosto.BolRelacion = True
								Case "SubCCosto"
									.StrCampoC = " TblSubCCosto.StrIdSubCCosto "
									.StrCampoD = " TblSubCCosto.StrDescripcion "
									RelEmpleado.BolRelacion = True
									PSubCCosto.BolRelacion = True
								Case "Cargo"
									.StrCampoC = " TblCargos.StrIdCargo "
									.StrCampoD = " TblCargos.StrNombre "
									PCargo.BolRelacion = True
									RelEmpleado.BolRelacion = True
								Case ""
								Case Else
									Cl_FuncionesForms.NoCampo()

							End Select
						Case "Relacion de Pagos"
							Select Case PGrupoReporte.AGrupoRep(j).Campo
								Case "Empleado"
									.StrCampoC = " TblEmpleados.StrIdEmpleado "
									.StrCampoD = " TblEmpleados.StrNombre "
									.StrCampo1 = " TblNetos.IntContrato "
									.StrCampo2 = " TblNetos.StrEntidadF "
									.StrCampo3 = " TblNetos.StrDocumento "
									RelEmpleado.BolRelacion = True
								Case "Banco"
									.StrCampoC = " TblBancos.StrIdBanco "
									.StrCampoD = " TblBancos.StrDescripcion "
									PBanco.BolRelacion = True
								Case "Sucursal"
									.StrCampoC = " TblSucursales.StrIdSucursal "
									.StrCampoD = " TblSucursales.StrDescripcion "
									RelEmpleado.BolRelacion = True
									PSucursal.BolRelacion = True
								Case "CCosto"
									.StrCampoC = " TblCCosto.StrIdCCosto "
									.StrCampoD = " TblCCosto.StrDescripcion "
									RelEmpleado.BolRelacion = True
									PCCosto.BolRelacion = True
								Case "SubCCosto"
									.StrCampoC = " TblSubCCosto.StrIdSubCCosto "
									.StrCampoD = " TblSubCCosto.StrDescripcion "
									RelEmpleado.BolRelacion = True
									PSubCCosto.BolRelacion = True
								Case "Cargo"
									.StrCampoC = " TblCargos.StrIdCargo "
									.StrCampoD = " TblCargos.StrNombre "
									PCargo.BolRelacion = True
									RelEmpleado.BolRelacion = True

								Case "Entidad"
									.StrCampoC = " TblEntidades.StrIdEntidad"
									.StrCampoD = " TblEntidades.StrDescripcion"
									PEntidad.BolRelacion = True

								Case "FormaPago"
									.StrCampoC = " TblFormasdePago.IntIdFormaPago"
									.StrCampoD = " TblFormasDePago.StrDescripcion"
									PFormadePago.BolRelacion = True
								Case ""

								Case Else
									Cl_FuncionesForms.NoCampo()
							End Select


						Case "Saldos"
							Select Case PGrupoReporte.AGrupoRep(j).Campo
								Case "Concepto"
									.StrCampoC = " TblConceptosNom.StrIdConcepto "
									.StrCampoD = " TblConceptosNom.StrDescripcion "
									RelConcepto1.BolRelacion = True


								Case "Empleado"
									.StrCampoC = " TblEmpleados.StrIdEmpleado "
									.StrCampoD = " TblEmpleados.StrNombre "
									RelEmpleado.BolRelacion = True
								Case "Sucursal"
									.StrCampoC = " TblSucursales.StrIdSucursal "
									.StrCampoD = " TblSucursales.StrDescripcion "
									PSucursal.BolRelacion = True
								Case "CCosto"
									.StrCampoC = " TblCCosto.StrIdCCosto "
									.StrCampoD = " TblCCosto.StrDescripcion "

									PCCosto.BolRelacion = True
								Case "SubCCosto"
									.StrCampoC = " TblSubCCosto.StrIdSubCCosto "
									.StrCampoD = " TblSubCCosto.StrDescripcion "
									PSubCCosto.BolRelacion = True
								Case "Documento"
									.StrCampoC = " TblSaldosNom.IntDocumento "
									.StrCampoD = " TblSaldosNom.IntDocumento "
								Case "Periodo"
									.StrCampoC = " TblSaldosNom.IntAno "
									.StrCampoD = " TblSaldosNom.IntPeriodo "

								Case ""
								Case Else
									Cl_FuncionesForms.NoCampo()
							End Select
						Case Else
							Cl_FuncionesForms.NoCampo()
					End Select
				End With
				PGrupoReporte.ValidaCamposSel(j, Forma.Informe)
			End If

		Next
	End Sub
	Public Sub CargarComboLista(ByVal Pinforme As String)
		Select Case Pinforme

			Case "Liquidacion", "Ausentismo"
				ReDim Forma.GrupoReporte.ALista(11)
				Forma.GrupoReporte.ALista(0) = "Año"
				Forma.GrupoReporte.ALista(1) = "Cargo"
				Forma.GrupoReporte.ALista(2) = "CCosto"
				Forma.GrupoReporte.ALista(3) = "Concepto"
				Forma.GrupoReporte.ALista(4) = "Contrato"
				Forma.GrupoReporte.ALista(5) = "Documento"
				Forma.GrupoReporte.ALista(6) = "Grupo"
				Forma.GrupoReporte.ALista(7) = "Empleado"
				Forma.GrupoReporte.ALista(8) = "Periodo"
				Forma.GrupoReporte.ALista(9) = "Sucursal"
				Forma.GrupoReporte.ALista(10) = "SubCCosto"
				Forma.GrupoReporte.ALista(11) = "TipoAusentismo"



			Case "Novedades"
				ReDim Forma.GrupoReporte.ALista(5)
				Forma.GrupoReporte.ALista(0) = "Empleado"
				Forma.GrupoReporte.ALista(1) = "Sucursal"
				Forma.GrupoReporte.ALista(2) = "CCosto"
				Forma.GrupoReporte.ALista(3) = "SubCCosto"
				Forma.GrupoReporte.ALista(4) = "Concepto"
				Forma.GrupoReporte.ALista(5) = "Documento"
			Case "Prenómina"
				ReDim Forma.GrupoReporte.ALista(6)
				Forma.GrupoReporte.ALista(0) = "Empleado"
				Forma.GrupoReporte.ALista(1) = "Sucursal"
				Forma.GrupoReporte.ALista(2) = "CCosto"
				Forma.GrupoReporte.ALista(3) = "SubCCosto"
				Forma.GrupoReporte.ALista(4) = "Cargo"
				Forma.GrupoReporte.ALista(5) = "Concepto"
				Forma.GrupoReporte.ALista(6) = "Documento"
			Case "Relacion de Pagos"
				ReDim Forma.GrupoReporte.ALista(7)
				Forma.GrupoReporte.ALista(0) = "Empleado"
				Forma.GrupoReporte.ALista(1) = "Sucursal"
				Forma.GrupoReporte.ALista(2) = "CCosto"
				Forma.GrupoReporte.ALista(3) = "SubCCosto"
				Forma.GrupoReporte.ALista(4) = "Cargo"
				Forma.GrupoReporte.ALista(5) = "Banco"
				Forma.GrupoReporte.ALista(6) = "Entidad"
				Forma.GrupoReporte.ALista(7) = "FormaPago"

			Case "Saldos"
				ReDim Forma.GrupoReporte.ALista(6)
				Forma.GrupoReporte.ALista(0) = "Empleado"
				Forma.GrupoReporte.ALista(1) = "Sucursal"
				Forma.GrupoReporte.ALista(2) = "CCosto"
				Forma.GrupoReporte.ALista(3) = "SubCCosto"
				Forma.GrupoReporte.ALista(4) = "Concepto"
				Forma.GrupoReporte.ALista(5) = "Documento"
				Forma.GrupoReporte.ALista(6) = "Periodo"

			Case "Novedades Turno"
				ReDim Forma.GrupoReporte.ALista(5)
				Forma.GrupoReporte.ALista(0) = "Turno"
				Forma.GrupoReporte.ALista(1) = "Sucursal"
				Forma.GrupoReporte.ALista(2) = "CCosto"
				Forma.GrupoReporte.ALista(3) = "SubCCosto"
				Forma.GrupoReporte.ALista(4) = "Concepto"
				Forma.GrupoReporte.ALista(5) = "Documento"

			Case "Empleados Turno"
				ReDim Forma.GrupoReporte.ALista(1)
				Forma.GrupoReporte.ALista(0) = "Empleado"
				Forma.GrupoReporte.ALista(1) = "Puesto"

			Case Else
				Cl_FuncionesForms.NoCampo()


		End Select
	End Sub

	Private Sub ImprimirLiquidacion(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Dim VCampos(5) As Cl_VariablesGlobales.CamposInf

		Forma.GrupoReporte.ValidaGrupos()
		Informe.SetAnchoCampo(VCampos, 1, 100)
		Informe.SetAnchoCampo(VCampos, 2, 400)
		Informe.SetAnchoCampo(VCampos, 3, 100)
		Informe.SetAnchoCampo(VCampos, 4, 100)
		Informe.SetAnchoCampo(VCampos, 5, 100)


		StrSql = SqlLiquidacion(Forma.GrupoReporte)

		PstrInforme = Forma.Informe.Titulo.Text '& "   " & Forma.HgiReadioGrupo1.EditValue
		PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
		PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82
		'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento" Or PGruponivel.Nivel4.CboNivel.Text = "Tipo") Then
		Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.LlenarArr(VCampos(3), "DOCUMENTO", "DOCUMENTO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "CANTIDAD", "CANTIDAD", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "VALOR", "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

		Dim i As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoLiquidacion(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j



		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(2), "TOTALES", "TTOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "StrCodigo1", "TCodigo", PintArr, PintAlto, 1, 1, 1, 15, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "Cantidad", "TCantidad", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
		Informe.LlenarArr(VCampos(5), "Valor", "TValor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


		Informe.CrearTotal("Total", 5, Informe.ACampos)

		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlLiquidacion(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)

		StrCondicion = "Where TblLiquidacion.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		'StrCondicion += "And TblLiquidacion.IntValor <> 0" & vbCrLf
		If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
			StrCondicion += "And TblLiquidacion.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			StrCondicion += "And TblLiquidacion.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

			'Solo contratos activos.
			If Forma.ChkFiltro1.Checked Then
				StrCondicion += "AND TblEmpleadosContratos.datFecIngreso <= '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
			End If

		Else
			StrCondicion += " And cast(Left(TblCalendarioNom.datfechaInicial, 11) As datetime) BETWEEN '" & Forma.Intervalo.FechaI.DateTime.Date & "' AND '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf

			'Solo contratos activos.
			If Forma.ChkFiltro1.Checked Then
				StrCondicion += "AND TblEmpleadosContratos.datFecIngreso <= '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf
			End If
		End If
		'StrCondicion += "And TblLiquidacion.IntContrato = TblEmpleados.IntContratoActual "

		'StrCondicion += "And (TblEmpleados.intEstado = 9" & vbCrLf
		'If Forma.ChkFiltro1.Checked Then
		'    StrCondicion += "or (TblEmpleados.IntVacaciones = 0" & vbCrLf
		'    StrCondicion += "And TblEmpleados.intEstado = 1)" & vbCrLf
		'End If
		'If Forma.ChkFiltro2.Checked Then
		'    StrCondicion += "or (TblEmpleados.IntVacaciones = 1" & vbCrLf
		'    StrCondicion += "And TblEmpleados.intEstado = 1)" & vbCrLf
		'End If


		'If Forma.ChkFiltro3.Checked Then
		'    StrCondicion += "or TblEmpleados.intEstado = 0" & vbCrLf
		'End If
		'StrCondicion += ")"
		StrCondicion += Forma.GrupoReporte.GetCondicion
		Select Case Forma.Informe.CboInforme.Text
			Case "Ausentismo"
				StrCondicion += "And TblConceptosNom.IntTipoAusentismo <> '0'"

		End Select

		'Solo contratos activos.
		If Forma.ChkFiltro1.Checked Then
			StrCondicion += "AND TblEmpleadosContratos.IntEstado = 1" & vbCrLf
		End If

		RelEmpleado.BolRelacion = True
		RelTipoAusentismo.BolRelacion = True
		RelConcepto1.BolRelacion = True
		Strsql = "SELECT  TblLiquidacion.IntAno" & vbCrLf
		Strsql += ",Min(TblLiquidacion.IntDocumento) as Documento" & vbCrLf
		Strsql += ",Sum(TblLiquidacion.IntHoras) as Cantidad" & vbCrLf
		'Valida si el tipo de concepto es pago(1) o si es deducción(2) y le asigna un guion cuando es deducción
		Strsql += ",case when TblConceptosNom.IntTipoConcepto=1 then Sum(TblLiquidacion.IntValor) else Sum(TblLiquidacion.IntValor)*-1 end as valor" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

		Strsql += " FROM TblLiquidacion "
		Strsql += " Inner Join TblCalendarioNom On TblLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa and TblLiquidacion.IntAno = TblCalendarioNom.IntAno and TblLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo " & vbCrLf

		'Solo contratos activos.
		If Forma.ChkFiltro1.Checked Then
			Strsql += " INNER JOIN TblEmpleadosContratos ON TblLiquidacion.IntContrato = TblEmpleadosContratos.IntContrato AND TblLiquidacion.StrEmpleado = TblEmpleadosContratos.StrEmpleado" & vbCrLf
		End If

		Strsql += EvaluarRelaciones()
		Strsql += StrCondicion
		Strsql += "GROUP BY TblLiquidacion.IntAno,TblConceptosNom.IntTipoConcepto" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf



		Return Strsql

	End Function
	Private Sub LlenarCamposGrupoLiquidacion(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
		Dim Pnivel As NivelReporte = Nothing
		Dim StrCampo As String = ""
		Dim StrCodigo As String = ""
		Dim StrDescripcion As String = ""

		Dim pBolNegrilla As Boolean
		Dim PBorde As Integer = 0
		Dim Campo(9) As String

		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 0
		Forma.GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo)

		If Len(Pnivel.CboNivel.Text) = 0 Then
			Exit Sub
		End If


		StrCampo = Pnivel.CboNivel.Text
		PBorde = Pnivel.CboBorde.EditValue
		PintAlto = Pnivel.TxtAlto.EditValue
		Select Case StrCampo
			Case "Documento"

			Case Else


		End Select
		Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "Documento", "Documento" & PintNivel, PintArr, PintAlto, 1, 1, 1, 4, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
		Informe.LlenarArr(VCampos(5), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)




	End Sub


	Private Sub ImprimirNovedades(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Dim VCampos(5) As Cl_VariablesGlobales.CamposInf

		Forma.GrupoReporte.ValidaGrupos()
		Informe.SetAnchoCampo(VCampos, 1, 100)
		Informe.SetAnchoCampo(VCampos, 2, 400)
		Informe.SetAnchoCampo(VCampos, 3, 100)
		Informe.SetAnchoCampo(VCampos, 4, 100)
		Informe.SetAnchoCampo(VCampos, 5, 100)

		StrSql = SqlNovedades(Forma.GrupoReporte)

		PstrInforme = Forma.Informe.Titulo.Text '& "   " & Forma.HgiReadioGrupo1.EditValue
		PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
		PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82
		'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento" Or PGruponivel.Nivel4.CboNivel.Text = "Tipo") Then
		Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.LlenarArr(VCampos(3), "DOCUMENTO", "DOCUMENTO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "CANTIDAD", "CANTIDAD", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "VALOR", "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

		Dim i As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoNovedades(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j



		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(2), "TOTALES", "TTOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "Devengados", "TDevengados", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(4), "Deducciones", "TDeducciones", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(5), "Neto", "TNeto", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Informe.CrearTotal("Total", 5, Informe.ACampos)

		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlNovedades(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim Lista As String = ""

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)

		StrCondicion = "Where TblNovedadesP.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		'If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
		'    StrCondicion += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		'    StrCondicion += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		'Else
		'    StrCondicion += "And cast(left(TblCalendarioNom.datfechaInicial,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.DateTime.Date & "' AND '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf
		'End If

		Lista = "(0"
		If Forma.ChkFiltro1.Checked Then
			Lista += ",1" & vbCrLf
		End If
		If Forma.ChkFiltro2.Checked Then
			Lista += ",2" & vbCrLf
		End If
		Lista += ")" & vbCrLf
		StrCondicion += "And Tipo In " & Lista & vbCrLf
		StrCondicion += "And ((IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		StrCondicion += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		StrCondicion += ")or intPeriodo = 0)"
		If Forma.ChkFiltro3.Checked Then
			Dim IntQuincena As Integer = 0
			Dim StrSql1 As String = ""
			StrSql1 = "Select IntEvento  From TblCalendarioNom " & vbCrLf
			StrSql1 += " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql1 += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			StrSql1 += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Try
				IntQuincena = Cl_VariablesGlobales.RetornaSql(StrSql1)
			Catch ex As Exception

			End Try

			StrCondicion += "And TblConceptosNom.IntPeriodicidad In (0, " & IntQuincena & ")" & vbCrLf
		End If

		StrCondicion += Forma.GrupoReporte.GetCondicion

		Strsql = "Select  0" & vbCrLf
		Strsql += ",Min(TblNovedadesP.IntDocumento) As Documento" & vbCrLf
		Strsql += ",Sum(TblNovedadesP.IntHoras) As Cantidad" & vbCrLf
		'Valida si el tipo de concepto es pago(1) o si es deducción(2) y le asigna un guion cuando es deducción
		Strsql += ",Case When TblConceptosNom.IntTipoConcepto=1 Then Sum(TblNovedadesP.IntValor) Else '-' + Convert(varchar(20),Sum(TblNovedadesP.IntValor)) end as valor" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "FROM QryNovedades as TblNovedadesP" & vbCrLf
		'        Strsql += "Inner Join TblCalendarioNom On TblNovedadesP.IntAno = TblCalendarioNom.IntAno and TblNovedadesP.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf
		Strsql += EvaluarRelaciones()
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY TblNovedadesP.IntEmpresa,TblConceptosNom.IntTipoConcepto" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf

		Return Strsql
	End Function
	Private Sub ImprimirNovedadesTurno(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Dim VCampos(5) As Cl_VariablesGlobales.CamposInf

		Forma.GrupoReporte.ValidaGrupos()
		Informe.SetAnchoCampo(VCampos, 1, 100)
		Informe.SetAnchoCampo(VCampos, 2, 400)
		Informe.SetAnchoCampo(VCampos, 3, 100)
		Informe.SetAnchoCampo(VCampos, 4, 100)
		Informe.SetAnchoCampo(VCampos, 5, 100)


		StrSql = SqlNovedadesTurno(Forma.GrupoReporte)

		PstrInforme = Forma.Informe.Titulo.Text '& "   " & Forma.HgiReadioGrupo1.EditValue
		PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
		PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82
		'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento" Or PGruponivel.Nivel4.CboNivel.Text = "Tipo") Then
		Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.LlenarArr(VCampos(3), "DOCUMENTO", "DOCUMENTO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "CANTIDAD", "CANTIDAD", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "VALOR", "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

		Dim i As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoNovedades(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j



		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(2), "TOTALES", "TTOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "Devengados", "TDevengados", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(4), "Deducciones", "TDeducciones", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(5), "Neto", "TNeto", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Informe.CrearTotal("Total", 5, Informe.ACampos)

		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlNovedadesTurno(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim Lista As String = ""

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)

		StrCondicion = "Where TblNovedadesTurnoP.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Lista = "(0"
		If Forma.ChkFiltro1.Checked Then
			Lista += ",1" & vbCrLf
		End If
		If Forma.ChkFiltro2.Checked Then
			Lista += ",2" & vbCrLf
		End If
		Lista += ")" & vbCrLf
		StrCondicion += "And Tipo In " & Lista & vbCrLf
		StrCondicion += "And ((IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		StrCondicion += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		StrCondicion += ")or intPeriodo = 0)"

		StrCondicion += Forma.GrupoReporte.GetCondicion

		Strsql = "SELECT  0" & vbCrLf
		Strsql += ",Min(TblNovedadesTurnoP.IntDocumento) as Documento" & vbCrLf
		Strsql += ",Sum(TblNovedadesTurnoP.IntHoras) as Cantidad" & vbCrLf
		'Valida si el tipo de concepto es pago(1) o si es deducción(2) y le asigna un guion cuando es deducción
		Strsql += ",case when TblConceptosNom.IntTipoConcepto=1 then Sum(TblNovedadesTurnoP.IntValor) else '-' + Convert(varchar(20),Sum(TblNovedadesTurnoP.IntValor)) end as valor" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "FROM QryNovedadesTurno as TblNovedadesTurnoP" & vbCrLf
		'       
		Strsql += EvaluarRelaciones()
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY TblNovedadesTurnoP.IntEmpresa,TblConceptosNom.IntTipoConcepto" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf

		Return Strsql
	End Function
	Private Sub LlenarCamposGrupoNovedades(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
		Dim Pnivel As NivelReporte = Nothing
		Dim StrCampo As String = ""
		Dim StrCodigo As String = ""
		Dim StrDescripcion As String = ""

		Dim pBolNegrilla As Boolean
		Dim PBorde As Integer = 0
		Dim Campo(9) As String

		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 0
		Forma.GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo)

		If Len(Pnivel.CboNivel.Text) = 0 Then
			Exit Sub
		End If

		StrCampo = Pnivel.CboNivel.Text
		PBorde = Pnivel.CboBorde.EditValue
		PintAlto = Pnivel.TxtAlto.EditValue
		Select Case StrCampo
			Case "Documento"

			Case Else


		End Select
		Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "Documento", "Documento" & PintNivel, PintArr, PintAlto, 1, 1, 1, 4, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
		Informe.LlenarArr(VCampos(5), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)




	End Sub


	Private Sub ImprimirPlanillaPago(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrCaracteristicas As String
		Dim StrSql As String
		Dim PstrInforme As String = ""
		Dim Informe As New Cl_Informes(Forma)
		Dim PintAlto As Integer
		Dim PintArr As Integer
		Dim PBolNegrilla As Integer = True

		Dim VCampos(36) As Cl_VariablesGlobales.CamposInf
		Forma.GrupoReporte.ValidaGrupos()


		Informe.SetAnchoCampo(VCampos, 1, 70)
		Informe.SetAnchoCampo(VCampos, 2, 180)
		Informe.SetAnchoCampo(VCampos, 3, 50)
		Informe.SetAnchoCampo(VCampos, 4, 70)
		Informe.SetAnchoCampo(VCampos, 5, 70)
		Informe.SetAnchoCampo(VCampos, 6, 90)
		Informe.SetAnchoCampo(VCampos, 7, 90)
		Informe.SetAnchoCampo(VCampos, 8, 90)
		Informe.SetAnchoCampo(VCampos, 9, 90)


		Informe.SetAnchoCampo(VCampos, 11, 70)
		Informe.SetAnchoCampo(VCampos, 12, 250)
		Informe.SetAnchoCampo(VCampos, 13, 250)

		StrSql = SqlPlanilladePago(Forma.GrupoReporte)

		PstrInforme = Forma.Informe.Titulo.Text
		Informe.CrearInforme(StrSql, PstrInforme)
		PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
		PstrCaracteristicas += " Entre " & Cl_VariablesGlobales.FechaInicial & " y " & Cl_VariablesGlobales.FechaFinal


		Array.Resize(Informe.ACampos, 0)
		If Forma.ChkObservacion.Checked Then
			Informe.SetAnchoCampo(VCampos, 10, 5)
			Informe.SetAnchoCampo(VCampos, 11, 255)
			Informe.Horizontal(True)
		End If
		PintAlto = 15
		PintArr = 82

		Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "DOC", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "CANTIDAD", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.LlenarArr(VCampos(6), "DEVENGADOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(7), "DEDUCCIONES", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(8), "BASE", "Col1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(9), "NETO/SALDO", "Col2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		If Forma.ChkObservacion.Checked Then
			Informe.LlenarArr(VCampos(10), "", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(11), "OBSERVACIONES", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End If

		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

		Dim i As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoPlanilladePago(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j




		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		'Dim PbolNegrilla As Boolean = True
		Dim PBorde As Byte = 0
		Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "StrCodigo1", "TCantidad", PintArr, PintAlto, 1, 1, 1, 15, PFuente, PTamano, PBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "Dev", "Dev", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(7), "Ded", "Ded", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(9), "Neto", "Neto", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)




		Informe.CrearTotal("Total", 5, Informe.ACampos)

		Informe.MostrarInformeScript()

	End Sub
	Public Function SqlPlanilladePago(ByVal PGrupoReporte As GruposReporte) As String
		Dim sql As String = ""
		Dim StrSql As String = ""
		Dim StrCondicion As String = ""




		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGrupoReporte)

		StrCondicion = " Where QryLiquidacion.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicion += "And QryLiquidacion.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		StrCondicion += "And QryLiquidacion.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		Select Case Forma.CboCombo1A.Text
			Case "Nomina"
				StrCondicion += " And QryLiquidacion.Intnomina = 1" & vbCrLf
			Case "Vacaciones"
				StrCondicion += " And QryLiquidacion.Intnomina = 0" & vbCrLf
		End Select
		'Select Case Forma.CboVacaciones.Text
		'    Case "General"
		'        StrCondicion += "And TblEmpleados.IntVacaciones = 0" & vbCrLf
		'    Case "Vacaciones"
		'        StrCondicion += "And TblEmpleados.IntVacaciones = 1" & vbCrLf
		'End Select
		StrCondicion += "And (TblEmpleados.intEstado = 9" & vbCrLf
		If Forma.ChkFiltro1.Checked Then
			StrCondicion += "or (TblEmpleados.IntVacaciones = 0" & vbCrLf
			StrCondicion += "And TblEmpleados.intEstado = 1)" & vbCrLf
		End If
		If Forma.ChkFiltro2.Checked Then
			'StrCondicion += "or TblEmpleados.IntVacaciones = 1" & vbCrLf
			StrCondicion += "or (TblEmpleados.IntVacaciones = 1" & vbCrLf
			StrCondicion += "And TblEmpleados.intEstado = 1)" & vbCrLf
		End If


		If Forma.ChkFiltro3.Checked Then
			StrCondicion += "or TblEmpleados.intEstado = 0" & vbCrLf
		End If
		StrCondicion += ")"
		StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion

		RelConcepto1.BolRelacion = True

		'StrSql = "SELECT TblConceptosNom.IntTipoConcepto"
		StrSql = "SELECT QryLiquidacion.IntEmpresa" & vbCrLf
		StrSql += ",Max(TblConceptosNom.IntValor) as Valor" & vbCrLf
		StrSql += ",Sum(QryLiquidacion.IntBase) as Base" & vbCrLf
		StrSql += ",Sum(QryLiquidacion.intHoras) as Cantidad" & vbCrLf
		StrSql += ",Sum(QryLiquidacion.IntSaldo) as Saldo" & vbCrLf
		StrSql += ",Min(QryLiquidacion.IntDocumento) as Documento" & vbCrLf
		'StrSql += ",(CASE TblConceptosNom.IntTipoConcepto WHEN 1 THEN SUM(QryLiquidacion.IntValor) ELSE 0 END) AS 'Dev'"
		'StrSql += ",(CASE TblConceptosNom.IntTipoConcepto WHEN 2 THEN SUM(QryLiquidacion.IntValor) ELSE 0 END) AS 'Ded'"

		StrSql += ",Sum(CASE TblConceptosNom.IntTipoConcepto WHEN 1 THEN (QryLiquidacion.IntValor) ELSE 0 END) AS 'Dev'"
		StrSql += ",Sum(CASE TblConceptosNom.IntTipoConcepto WHEN 2 THEN (QryLiquidacion.IntValor) ELSE 0 END) AS 'Ded'"
		StrSql += ",Sum(CASE TblConceptosNom.IntTipoConcepto WHEN 1 THEN (QryLiquidacion.IntValor) ELSE (QryLiquidacion.IntValor * -1) END) AS 'Neto'"
		If Forma.ChkObservacion.Checked Then
			StrSql += ",QryLiquidacion.StrObservaciones as Observacion"
		End If

		'StrSql = StrSql & ",TblEmpleados.IntSalarioActual as Salario"
		'StrSql = StrSql & ",TblCargos.StrNombre as Cargo"

		StrSql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

		StrSql = StrSql & " FROM QryLiquidacion "
		'StrSql = StrSql & " INNER JOIN TblEmpleados ON QryLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado "

		'StrSql = StrSql & " INNER JOIN TblConceptosNom ON QryLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto "

		'StrSql = StrSql & " INNER JOIN TblCargos ON TblEmpleados.StrCargo = TblCargos.StrIdCargo "
		StrSql = StrSql & EvaluarRelaciones()
		StrSql = StrSql & StrCondicion

		'StrSql = StrSql & " GROUP BY TblConceptosNom.IntTipoConcepto"
		StrSql = StrSql & " GROUP BY QryLiquidacion.IntEmpresa" & vbCrLf
		StrSql += " ,   QryLiquidacion.Intnomina" & vbCrLf
		'StrSql = StrSql & ",TblConceptosNom.IntTipoConcepto"
		'StrSql = StrSql & ",TblEmpleados.IntSalarioActual"
		'StrSql = StrSql & ",TblCargos.StrNombre"
		StrSql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
		If Forma.ChkObservacion.Checked Then
			StrSql += ",QryLiquidacion.StrObservaciones"
		End If
		Return StrSql

	End Function
	Private Sub LlenarCamposGrupoPlanilladePago(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
		Dim Pnivel As NivelReporte = Nothing
		Dim StrCampo As String = ""
		Dim StrCodigo As String = ""
		Dim StrDescripcion As String = ""

		Dim pBolNegrilla As Boolean
		Dim PBorde As Integer = 0
		Dim Campo(9) As String

		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 0
		Forma.GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo)


		If Len(Pnivel.CboNivel.Text) = 0 Then
			Exit Sub
		End If

		StrCampo = Pnivel.CboNivel.Text
		PBorde = Pnivel.CboBorde.EditValue
		PintAlto = Pnivel.TxtAlto.EditValue

		Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(3), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Select Case StrCampo
			Case "Empleado"
				Informe.LlenarArr(VCampos(3), "Básico", "Basico" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				' esta linea imprime el valor del salario basico
				Informe.LlenarArr(VCampos(4), Campo(1), PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

		End Select


		Select Case StrCampo
			Case "Concepto"
				Informe.LlenarArr(VCampos(3), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(4), "Documento", "Documento" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(5), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
				Informe.LlenarArr(VCampos(8), "Base", "Base" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(9), "Saldo", "Saldo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				'Informe.LlenarArr(VCampos(8), "Neto", "Neto" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				If Forma.ChkObservacion.Checked Then
					Informe.LlenarArr(VCampos(11), "Observacion", "Observacion" & PintNivel, PintArr, PintAlto, 1, 0, 3, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
				End If


			Case Else
				'Informe.LlenarArr(VCampos(3), "Valor1", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				'Informe.LlenarArr(VCampos(4), "Documento1", "Documento" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				'Informe.LlenarArr(VCampos(5), "Cantidad1", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				'Informe.LlenarArr(VCampos(5), StrCodigo, "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 15, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(9), "Neto", "Neto" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

		End Select
		Informe.LlenarArr(VCampos(6), "Dev", "Dev" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(7), "Ded", "Ded" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)



		'Select Case StrCampo
		'    Case "Empleado"
		'        PintArr = PintArr + 15
		'        Informe.LlenarArr(VCampos(7), "NETO A PAGAR", "VrNETO" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'        Informe.LlenarArr(VCampos(8), "Neto", "Neto" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		'End Select

		'Select Case StrCampo
		'    Case "Empleado"
		'        PintArr += 15
		'        Informe.LlenarArr(VCampos(12), "Salario Basico", "Basico" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'        Informe.LlenarArr(VCampos(13), StrDescripcion1, "SalBasico" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		'End Select



		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)




	End Sub



	Private Sub ImprimirRelaciondePagos(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Dim VCampos(8) As Cl_VariablesGlobales.CamposInf

		Forma.GrupoReporte.ValidaGrupos()
		Informe.SetAnchoCampo(VCampos, 1, 100)
		If Forma.ChkFiltro4.Checked Then
			Informe.SetAnchoCampo(VCampos, 2, 300)
			Informe.SetAnchoCampo(VCampos, 3, 50)
			Informe.SetAnchoCampo(VCampos, 4, 100)
		Else
			Informe.SetAnchoCampo(VCampos, 2, 350)
			Informe.SetAnchoCampo(VCampos, 3, 50)
			Informe.SetAnchoCampo(VCampos, 4, 0)
		End If


		Informe.SetAnchoCampo(VCampos, 5, 100)
		Informe.SetAnchoCampo(VCampos, 6, 100)
		Informe.SetAnchoCampo(VCampos, 7, 100)
		If Forma.ChkFiltro4.Checked Then
			Informe.SetAnchoCampo(VCampos, 8, 200)
			Informe.Horizontal(True)
		Else
			Informe.SetAnchoCampo(VCampos, 8, 0)
		End If




		StrSql = SqlRelacionDePagos(Forma.GrupoReporte)







		PstrInforme = Forma.Informe.Titulo.Text '& "   " & Forma.HgiReadioGrupo1.EditValue
		PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
		PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)

		If Forma.ChkFiltro4.Checked Then
			Informe.Horizontal(True)
		End If



		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82
		'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento" Or PGruponivel.Nivel4.CboNivel.Text = "Tipo") Then
		Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "BANCO", "BANCO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "CUENTA", "CUENTA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.LlenarArr(VCampos(5), "DEVENGADOS", "DEVENGADOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "DEDUCCIONES", "DEDUCCIONES", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(7), "NETO", "NETO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(8), "FIRMA", "FIRMA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

		Dim i As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoRelacionDePAgos(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j



		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(2), "TOTALES", "TTOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "StrCodigo", "TCod", PintArr, PintAlto, 1, 1, 0, 5, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(5), "Devengados", "TDevengados", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(6), "Deducciones", "TDeducciones", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(7), "Neto", "TNeto", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


		Informe.CrearTotal("Total", 5, Informe.ACampos)

		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlRelacionDePagos(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)

		'StrCondicion = " Where TblNetos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		StrCondicion = " Where TblCalendarioNom.IntEmpresa= " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		'Select Case Forma.CboVacaciones.Text
		'    Case "General"
		'        StrCondicion += "And TblEmpleados.IntVacaciones = 0" & vbCrLf
		'    Case "Vacaciones"
		'        StrCondicion += "And TblEmpleados.IntVacaciones = 1" & vbCrLf
		'End Select
		StrCondicion += "And (TblEmpleados.intEstado = 9" & vbCrLf
		If Forma.ChkFiltro1.Checked Then
			StrCondicion += "or (TblEmpleados.IntVacaciones = 0" & vbCrLf
			StrCondicion += "And TblEmpleados.intEstado = 1)" & vbCrLf
		End If
		If Forma.ChkFiltro2.Checked Then
			'StrCondicion += "or TblEmpleados.IntVacaciones = 1" & vbCrLf
			StrCondicion += "or (TblEmpleados.IntVacaciones = 1" & vbCrLf
			StrCondicion += "And TblEmpleados.intEstado = 1)" & vbCrLf
		End If


		If Forma.ChkFiltro3.Checked Then
			StrCondicion += "or TblEmpleados.intEstado = 0" & vbCrLf
		End If
		StrCondicion += ")"

		If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
			StrCondicion += "And TblCalendarioNom.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			StrCondicion += "And TblCalendarioNom.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		Else
			StrCondicion += "And cast(left(TblCalendarioNom.datfechaInicial,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.DateTime.Date & "' AND '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf
		End If



		StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion
		Strsql = "SELECT  TblNetos.IntAno"
		Strsql = Strsql & ",Sum(TblNetos.IntValorPagos) as Devengados"
		Strsql = Strsql & ",Sum(TblNetos.IntValorDeducciones) as Deducciones"
		Strsql = Strsql & ",Sum(TblNetos.IntValorNetos) as Neto"

		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf


		Strsql = Strsql & " FROM TblNetos "
		Strsql += " Inner Join TblCalendarioNom On TblNetos.IntEmpresa = TblCalendarioNom.IntEmpresa and  TblNetos.IntAno = TblCalendarioNom.IntAno and TblNetos.IntPeriodo = TblCalendarioNom.IntPeriodo "

		Strsql = Strsql & EvaluarRelaciones()
		Strsql = Strsql & StrCondicion
		Strsql = Strsql & " GROUP BY TblNetos.IntAno"
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf



		Return Strsql

	End Function
	Private Sub LlenarCamposGrupoRelacionDePAgos(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
		Dim Pnivel As NivelReporte = Nothing
		Dim StrCampo As String = ""
		Dim StrCodigo As String = ""
		Dim StrDescripcion As String = ""

		Dim pBolNegrilla As Boolean
		Dim PBorde As Integer = 0
		Dim Campo(9) As String

		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 0
		Forma.GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo)


		If Len(Pnivel.CboNivel.Text) = 0 Then
			Exit Sub
		End If


		StrCampo = Pnivel.CboNivel.Text
		PBorde = Pnivel.CboBorde.EditValue
		PintAlto = Pnivel.TxtAlto.EditValue

		Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Informe.LlenarArr(VCampos(4), Campo(3), "Cuenta" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(5), "Devengados", "Devengados" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(6), "Deducciones", "Deducciones" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(7), "Neto", "Neto" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Select Case StrCampo
			Case "Empleado"
				Informe.LlenarArr(VCampos(3), Campo(2), "Banco" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(8), "  ", "Firma" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, 8, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Case Else
				Informe.LlenarArr(VCampos(3), StrCodigo, "Cod" & PintNivel, PintArr, PintAlto, 1, 1, 0, 5, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(8), "  ", "Firma" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		End Select


		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)




	End Sub


	Private Sub ImprimirSaldos(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Dim VCampos(6) As Cl_VariablesGlobales.CamposInf

		Forma.GrupoReporte.ValidaGrupos()
		Informe.SetAnchoCampo(VCampos, 1, 100)
		Informe.SetAnchoCampo(VCampos, 2, 300)
		Informe.SetAnchoCampo(VCampos, 3, 100)
		Informe.SetAnchoCampo(VCampos, 4, 100)
		Informe.SetAnchoCampo(VCampos, 5, 100)
		Informe.SetAnchoCampo(VCampos, 6, 100)


		StrSql = SqlSaldos(Forma.GrupoReporte)







		PstrInforme = Forma.Informe.Titulo.Text '& "   " & Forma.HgiReadioGrupo1.EditValue
		PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
		PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82
		'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento" Or PGruponivel.Nivel4.CboNivel.Text = "Tipo") Then
		Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.LlenarArr(VCampos(3), "SALDO ANT", "SALDOaNT", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "PRESTAMOS", "PRESTAMOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "PAGOS", "PAGOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "SALDO", "SALDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

		Dim i As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoSaldos(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j



		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(2), "TOTALES", "TTOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "Devengados", "TDevengados", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(4), "Deducciones", "TDeducciones", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(5), "Neto", "TNeto", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


		Informe.CrearTotal("Total", 5, Informe.ACampos)

		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlSaldos(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)

		StrCondicion = " Where TblCalendarioNom.IntEmpresa= " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
			StrCondicion = StrCondicion & " And TblCalendarioNom.IntAno = " & Cl_VariablesGlobales.AgnoActual
			StrCondicion = StrCondicion & " And TblCalendarioNom.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual
		Else
			StrCondicion += "And cast(left(TblCalendarioNom.datfechaInicial,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.DateTime.Date & "' AND '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf
		End If

		StrCondicion += Forma.GrupoReporte.GetCondicion
		Strsql = "SELECT  TblSaldosNom.IntAno" & vbCrLf
		'Strsql += ",TblSaldosNom.IntDocumento as Documento" & vbCrLf
		Strsql += ",Sum(TblSaldosNom.IntSaldoAnterior) as SaldoI" & vbCrLf
		Strsql += ",Sum(TblSaldosNom.IntIngresos) as Ingresos" & vbCrLf
		Strsql += ",Sum(TblSaldosNom.IntSalidas) as Salidas" & vbCrLf
		Strsql += ",Sum(TblSaldosNom.IntSaldoActual) as SaldoF" & vbCrLf





		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf


		Strsql += " FROM TblSaldosNom "
		Strsql += " Inner Join TblCalendarioNom On TblSaldosNom.IntEmpresa = TblCalendarioNom.IntEmpresa and TblSaldosNom.IntAno = TblCalendarioNom.IntAno and TblSaldosNom.IntPeriodo = TblCalendarioNom.IntPeriodo "
		Strsql += EvaluarRelaciones()
		Strsql += StrCondicion
		Strsql += "GROUP BY TblSaldosNom.IntAno" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf



		Return Strsql

	End Function
	Private Sub LlenarCamposGrupoSaldos(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
		Dim Pnivel As NivelReporte = Nothing
		Dim StrCampo As String = ""
		Dim StrCodigo As String = ""
		Dim StrDescripcion As String = ""

		Dim pBolNegrilla As Boolean
		Dim PBorde As Integer = 0
		Dim Campo(9) As String

		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 0
		Forma.GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo)
		If Len(Pnivel.CboNivel.Text) = 0 Then
			Exit Sub
		End If

		StrCampo = Pnivel.CboNivel.Text
		PBorde = Pnivel.CboBorde.EditValue
		PintAlto = Pnivel.TxtAlto.EditValue
		Select Case StrCampo
			Case "Documento"

			Case Else


		End Select
		Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "SaldoI", "SaldoI" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(4), "Ingresos", "Ingresos" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(5), "Salidas", "Salidas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(6), "SaldoF", "SaldoF" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)




	End Sub
	Public Function SqlEmpleadosTurno(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)

		StrCondicion = "Where TblTurnoLaboradoPeriodo.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
			Fecha = Cl_VariablesGlobales.FechaInicial
			FechaInicial = Cl_VariablesGlobales.FechaInicial
			FechaFinal = Cl_VariablesGlobales.FechaFinal

			StrCondicion += "And TblTurnoLaboradoPeriodo.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			StrCondicion += "And TblTurnoLaboradoPeriodo.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		Else
			Fecha = Forma.Intervalo.FechaI.DateTime.Date
			FechaInicial = Forma.Intervalo.FechaI.DateTime.Date
			FechaFinal = Forma.Intervalo.FechaF.DateTime.Date

			StrCondicion += "And cast(left(TblCalendarioNom.datfechaInicial,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.DateTime.Date & "' AND '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf
		End If

		Dias = Cl_FuncionesFecha.DiasEntreFechas(FechaInicial, FechaFinal, 1)

		StrCondicion += Forma.GrupoReporte.GetCondicion

		RelEmpleado.BolRelacion = True
		Strsql = "SELECT  TblTurnoLaboradoPeriodo.IntAno" & vbCrLf

		For j = 1 To Dias
			'StrSql += ",IntDia" & j & " as D" & j & vbCrLf
			Strsql += ",IntDia" & j & " as D" & Cl_FuncionesFecha.Dia(Fecha) & vbCrLf
			Fecha = Cl_FuncionesFecha.SumaFecha(Fecha, DateInterval.Day, 1)
		Next
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

		Strsql += " FROM TblTurnoLaboradoPeriodo " & vbCrLf
		Strsql += " Inner Join TblCalendarioNom On TblTurnoLaboradoPeriodo.IntEmpresa = TblCalendarioNom.IntEmpresa and TblTurnoLaboradoPeriodo.IntAno = TblCalendarioNom.IntAno and TblTurnoLaboradoPeriodo.IntPeriodo = TblCalendarioNom.IntPeriodo " & vbCrLf
		Strsql += EvaluarRelaciones()
		Strsql += StrCondicion



		Return Strsql

	End Function
	Private Sub ImprimirEmpleadoTurno(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String


		StrSql = SqlEmpleadosTurno(Forma.GrupoReporte)


		Dim VCampos(32) As Cl_VariablesGlobales.CamposInf

		Forma.GrupoReporte.ValidaGrupos()
		Informe.SetAnchoCampo(VCampos, 1, 70)
		Informe.SetAnchoCampo(VCampos, 2, 140)
		Informe.SetAnchoCampo(VCampos, 3, 40)
		Informe.SetAnchoCampo(VCampos, 4, 40)
		Informe.SetAnchoCampo(VCampos, 5, 40)
		Informe.SetAnchoCampo(VCampos, 6, 40)
		Informe.SetAnchoCampo(VCampos, 7, 40)
		Informe.SetAnchoCampo(VCampos, 8, 40)
		Informe.SetAnchoCampo(VCampos, 9, 40)
		Informe.SetAnchoCampo(VCampos, 10, 40)
		Informe.SetAnchoCampo(VCampos, 11, 40)
		Informe.SetAnchoCampo(VCampos, 12, 40)
		Informe.SetAnchoCampo(VCampos, 13, 40)
		Informe.SetAnchoCampo(VCampos, 14, 40)
		Informe.SetAnchoCampo(VCampos, 15, 40)
		Informe.SetAnchoCampo(VCampos, 16, 40)
		Informe.SetAnchoCampo(VCampos, 17, 40)

		If Forma.Intervalo.OptIntervalo.SelectedIndex = 1 Then

			If Dias > 15 Then
				Informe.SetAnchoCampo(VCampos, 3, 25)
				Informe.SetAnchoCampo(VCampos, 4, 25)
				Informe.SetAnchoCampo(VCampos, 5, 25)
				Informe.SetAnchoCampo(VCampos, 6, 25)
				Informe.SetAnchoCampo(VCampos, 7, 25)
				Informe.SetAnchoCampo(VCampos, 8, 25)
				Informe.SetAnchoCampo(VCampos, 9, 25)
				Informe.SetAnchoCampo(VCampos, 10, 25)
				Informe.SetAnchoCampo(VCampos, 11, 25)
				Informe.SetAnchoCampo(VCampos, 12, 25)
				Informe.SetAnchoCampo(VCampos, 13, 30)
				Informe.SetAnchoCampo(VCampos, 14, 30)
				Informe.SetAnchoCampo(VCampos, 15, 30)
				Informe.SetAnchoCampo(VCampos, 16, 30)
				Informe.SetAnchoCampo(VCampos, 17, 30)
				Informe.SetAnchoCampo(VCampos, 18, 30)
				Informe.SetAnchoCampo(VCampos, 19, 30)
				Informe.SetAnchoCampo(VCampos, 20, 30)
				Informe.SetAnchoCampo(VCampos, 21, 30)
				Informe.SetAnchoCampo(VCampos, 22, 30)
				Informe.SetAnchoCampo(VCampos, 23, 30)
				Informe.SetAnchoCampo(VCampos, 24, 30)
				Informe.SetAnchoCampo(VCampos, 25, 30)
				Informe.SetAnchoCampo(VCampos, 26, 30)
				Informe.SetAnchoCampo(VCampos, 27, 30)
				Informe.SetAnchoCampo(VCampos, 28, 30)
				Informe.SetAnchoCampo(VCampos, 29, 30)
				Informe.SetAnchoCampo(VCampos, 30, 30)
				Informe.SetAnchoCampo(VCampos, 31, 30)
				Informe.SetAnchoCampo(VCampos, 32, 30)

				Informe.Horizontal(True)
			End If
		End If


		PstrInforme = Forma.Informe.Titulo.Text
		PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
		PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)

		If Forma.Intervalo.OptIntervalo.SelectedIndex = 1 And Dias > 15 Then
			Informe.Horizontal(True)
		End If


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82

		Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
			Fecha = Cl_VariablesGlobales.FechaInicial
		Else
			Fecha = Forma.Intervalo.FechaI.DateTime.Date
		End If
		For j = 1 To Dias
			Dim NomCampo As String = "D" & Cl_FuncionesFecha.Dia(Fecha)
			Informe.LlenarArr(VCampos(2 + j), NomCampo, NomCampo, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Fecha = Cl_FuncionesFecha.SumaFecha(Fecha, DateInterval.Day, 1)
		Next

		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

		Dim i As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoEmpleadoTurno(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j



		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(2), "TOTALES", "TTOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
			Fecha = Cl_VariablesGlobales.FechaInicial
		Else
			Fecha = Forma.Intervalo.FechaI.DateTime.Date
		End If
		For j = 1 To Dias
			Dim NomCampo As String = "D" & Cl_FuncionesFecha.Dia(Fecha)
			Informe.LlenarArr(VCampos(2 + j), NomCampo, "T" & NomCampo, PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
			Fecha = Cl_FuncionesFecha.SumaFecha(Fecha, DateInterval.Day, 1)
		Next

		Informe.CrearTotal("Total", 5, Informe.ACampos)

		Informe.MostrarInformeScript()
	End Sub
	Private Sub LlenarCamposGrupoEmpleadoTurno(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
		Dim Pnivel As NivelReporte = Nothing
		Dim StrCampo As String = ""
		Dim StrCodigo As String = ""
		Dim StrDescripcion As String = ""

		Dim pBolNegrilla As Boolean
		Dim PBorde As Integer = 0
		Dim Campo(9) As String

		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 0
		Forma.GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo)
		If Len(Pnivel.CboNivel.Text) = 0 Then
			Exit Sub
		End If

		StrCampo = Pnivel.CboNivel.Text
		PBorde = Pnivel.CboBorde.EditValue
		PintAlto = Pnivel.TxtAlto.EditValue
		Select Case StrCampo
			Case "Documento"

			Case Else


		End Select
		Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
			Fecha = Cl_VariablesGlobales.FechaInicial
		Else
			Fecha = Forma.Intervalo.FechaI.DateTime.Date
		End If
		Dim i As Integer
		For i = 1 To Dias
			Dim NomCampo As String = "D" & Cl_FuncionesFecha.Dia(Fecha)
			Informe.LlenarArr(VCampos(2 + i), NomCampo, NomCampo & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
			Fecha = Cl_FuncionesFecha.SumaFecha(Fecha, DateInterval.Day, 1)
		Next
		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)




	End Sub
End Class
