Imports FworkHgi
Imports System.IO
Imports Microsoft.Office.Interop
Imports System.Threading
Imports HGInetFormularios
Imports HGIFe


''' <summary>
''' Clase controladora del formulario Reportes Mantenimiento
''' </summary>
''' <remarks></remarks>

Public Class Ctrl_ICertificados
	Public Structure Relaciones
		Dim StrRelacion As String
		Dim BolRelacion As Boolean
	End Structure
	Private Forma As FrmICertificados
	Dim PintAlto As Integer
	Dim PintArr As Integer
	Dim StrCondicion As String = ""
	Dim IntExpresado As Long = 1
	Dim j As Integer
	Dim PCargo As Relaciones
	Public IntFormato As Integer
	Public FormatoCargado As Boolean = False
	Public trd As Thread
	Public Reporte As DevExpress.XtraReports.UI.XtraReport
	Public IntTipoFormato As Integer
	Public SeparaDoc As Boolean

	Sub New(ByVal _forma As FrmICertificados)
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
			PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			PstrCaracteristicas = ""
			Select Case Forma.Informe.CboInforme.Text
				Case "Carta Laboral"
					Dim Destino As Integer
					'Verificar que el formato este cargado si no esperar a que se carge
					Dim ReporteW As New DevExpress.XtraReports.UI.XtraReport
					ReporteW = Reporte
					EstablecerFormato()
					Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")
					Do While FormatoCargado = False
					Loop
					Dim Informe As New Cl_Informes(Forma)
					Try
						Informe.ImprimeDocumentoSinSubReporte(IntFormato, Cl_FuncionesFormatos.GetSqlCertificadoLab(Forma.GrupoReporte.GetCondicion), ReporteW, False, 0, Destino, "", "3")
					Catch ex As Exception
						Cl_Funciones.DesplegarError(ex)
					End Try
				Case "Certificado de Ingresos"
					ImprimirCertificados(Forma.GrupoReporte, Fuente, Tamano)
				Case Else
			End Select

		Catch ex As Exception
			Throw ex
		End Try
	End Sub





	Private Sub QuitaRelaciones()
		PCargo.BolRelacion = False



	End Sub
	Private Function EvaluarRelaciones() As String
		Dim Strsql As String = ""
		If PCargo.BolRelacion Then
			Strsql = Strsql & PCargo.StrRelacion
		End If



		Return Strsql

	End Function
	Private Sub SetRelaciones()
		PCargo.StrRelacion = " INNER JOIN TblCargos ON TblEmpleados.StrCargo = TblCargos.StrIdCargo "
		Select Case Forma.Informe.CboInforme.Text

			Case "Carta Laboral", "Certificado de Ingresos"

				PCargo.StrRelacion = " INNER JOIN TblCargos ON TblEmpleados.StrCargo = TblCargos.StrIdCargo "


			Case Else
		End Select

	End Sub
	Public Sub EvaluarListas(ByVal PGruponivel As GruposReporte)

		EvaluarCampos(PGruponivel)

	End Sub
	Private Sub EvaluarCampos(ByRef PGrupoReporte As GruposReporte)

		Dim j As Integer
		For j = 1 To PGrupoReporte.VItems
			PGrupoReporte.LimpiarCampos(j)
			If PGrupoReporte.AGrupoRep(j).Campo <> "" Then


				With PGrupoReporte.ACampos(j)

					Select Case Forma.Informe.CboInforme.Text

						Case "Carta Laboral", "Certificado de Ingresos"
							Select Case PGrupoReporte.AGrupoRep(j).Campo
								Case "Empleado"
									.StrCampoC = " TblEmpleados.StrIdEmpleado "
									.StrCampoD = " TblEmpleados.StrNombre "
									'PEmpleado.BolRelacion = True
								Case Else


							End Select


						Case Else

					End Select


				End With
				PGrupoReporte.ValidaCamposSel(j, Forma.Informe)
			End If
		Next


	End Sub
	Public Sub CargarComboLista(ByVal Pinforme As String)
		'ReDim Forma.GrupoReporte.AOrden1(1)
		'Forma.GrupoReporte.AOrden1(0) = "Codigo"
		'Forma.GrupoReporte.AOrden1(1) = "Descripcion"
		Select Case Pinforme
			Case "Carta Laboral"
				ReDim Forma.GrupoReporte.ALista(1)
				Forma.GrupoReporte.ALista(0) = "Empleado"
				Forma.GrupoReporte.ALista(1) = "Sucursal"

			Case "Certificado de Ingresos"
				ReDim Forma.GrupoReporte.ALista(1)
				Forma.GrupoReporte.ALista(0) = "Empleado"

			Case Else



		End Select
	End Sub

	Private Sub ImprimirCertificados(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim Strsql As String
		Dim PstrEmpleado As String

		Strsql = SqlCartaLaboral(Forma.GrupoReporte)

		Dim Cmd As Cl_EjecutarSQL
		Dim Lector As DataTable

		Cmd = New Cl_EjecutarSQL(1)
		Lector = New DataTable
		Lector = Cmd.SelectSql(Strsql)

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			PstrEmpleado = Lector.Rows(J)("Empleado")
			If Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 1) > 0 Then

				Call imprimir(PstrEmpleado, 1)
			Else

			End If
			'.Range("AD23").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 8)

		Next J





	End Sub
	Private Sub imprimir(ByVal PstrEmpleado As String, ByVal PbytSalida As Byte)
		Dim ArOrigen As String
		Dim Arexcel As String
		Arexcel = Cl_VariablesGlobales.RutaTempo & "\" & PstrEmpleado & ".Xls"
		ArOrigen = My.Application.Info.DirectoryPath & "\CertificadoIngresos" & Cl_VariablesGlobales.AgnoActual & ".xls"
		Dim PstrTexto As String
		Dim i As Long
		Dim j As Long

		Dim ExApp As Excel.Application

		Dim ExHoja As Excel.Worksheet
		Dim ExLibro As Excel.Workbook
		Dim Pfecha As Date

		Try



			'
			' Create an invisible Excel instance.
			'
			' Open a previously created worksheet that has most
			' of the desired formatting already. Save this template
			' as a new file so as not to destroy it.
			'
			ExApp = CreateObject("EXCEL.APPLICATION")
			Try
				If Dir(Arexcel) <> "" Then
					Kill(Arexcel)
				End If
			Catch ex As Exception
				Cl_FuncionesForms.MensajeCritico("Revisar Archivo    " & Arexcel)
				Exit Sub
			End Try

			ExApp.Visible = PbytSalida

			ExApp.Workbooks.Open(Filename:=ArOrigen, ReadOnly:=True, Password:="ds920321", IgnoreReadOnlyRecommended:=True)
			ExHoja = ExApp.ActiveSheet
			ExLibro = ExApp.ActiveWorkbook
			ExLibro.SaveAs(Filename:=Arexcel, Password:="")
			With ExHoja
				.Range("q11").Value = Cl_FuncionesBD.GetEmpresaCampoString("StrDv")
				PstrTexto = Cl_FuncionesBD.GetEmpresaCampoString("StrNit")
				i = Len(PstrTexto)
				For j = 1 To i
					.Cells(11, 16 - j).Value = Mid(PstrTexto, i + 1 - j, 1)
				Next j
				.Range("X8").Value = Cl_FuncionesBD.GetEmpleadoCampoString(PstrEmpleado, "StrIdEmpleado")
				.Range("C13").Value = Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa")

				Select Case Cl_FuncionesBD.GetEmpleadoCampoString(PstrEmpleado, "StrTipoId")
					Case "RC"
						.Range("E16").Value = "11"
					Case "TI"
						.Range("E16").Value = "12"
					Case "CC"
						.Range("E16").Value = "13"
					Case "TE"
						.Range("E16").Value = "21"
					Case "CE"
						.Range("E16").Value = "22"

					Case "NI"
						.Range("E16").Value = "31"

					Case "PA"
						.Range("E16").Value = "41"

					Case "DE", "PE"
						.Range("E16").Value = "42"
					Case "DI"
						.Range("E16").Value = "43"
					Case Else

				End Select

				.Range("H16").Value = Cl_FuncionesBD.GetEmpleadoCampoString(PstrEmpleado, "StrIdEmpleado")
				.Range("T16").Value = Cl_FuncionesBD.GetEmpleadoCampoString(PstrEmpleado, "StrPApellido")
				.Range("Y16").Value = Cl_FuncionesBD.GetEmpleadoCampoString(PstrEmpleado, "StrSApellido")
				.Range("AE16").Value = Cl_FuncionesBD.GetEmpleadoCampoString(PstrEmpleado, "StrPNombre")
				.Range("AJ16").Value = Cl_FuncionesBD.GetEmpleadoCampoString(PstrEmpleado, "StrSNombre")
				Pfecha = Cl_VariablesGlobales.AgnoActual & "-01-01"
				.Range("F19").Value = Year(Pfecha)
				.Range("h19").Value = Month(Pfecha)
				.Range("i19").Value = Cl_FuncionesFecha.Dia(Pfecha)

				Pfecha = Cl_VariablesGlobales.AgnoActual & "-12-31"
				.Range("M19").Value = Year(Pfecha)
				.Range("O19").Value = Month(Pfecha)
				.Range("P19").Value = Cl_FuncionesFecha.Dia(Pfecha)

				Pfecha = Date.Now
				.Range("S19").Value = Year(Pfecha)
				.Range("U19").Value = Month(Pfecha)
				.Range("V19").Value = Cl_FuncionesFecha.Dia(Pfecha)
				Dim CiudadEmp As String
				CiudadEmp = Cl_FuncionesBD.GetEmpresaCampoString("StrCiudad")


				.Range("Y19").Value = Cl_FuncionesBD.GetCiudadCampoString(CiudadEmp, "StrDescripcion")

				.Range("AI19").Value = Mid(Cl_FuncionesBD.GetCiudadCampoString(CiudadEmp, "StrDepartamento"), 1, 1)
				.Range("AJ19").Value = Mid(Cl_FuncionesBD.GetCiudadCampoString(CiudadEmp, "StrDepartamento"), 2, 1)
				.Range("AK19").Value = Mid(Cl_FuncionesBD.GetCiudadCampoString(CiudadEmp, "StrMunicipio"), 1, 1)
				.Range("AL19").Value = Mid(Cl_FuncionesBD.GetCiudadCampoString(CiudadEmp, "StrMunicipio"), 2, 1)
				.Range("AM19").Value = Mid(Cl_FuncionesBD.GetCiudadCampoString(CiudadEmp, "StrMunicipio"), 3, 1)
				'.Range("AD22").Value = Cl_FuncionesBD.GetEmpleadoAcumulados(PstrEmpleado, 0, Cl_VariablesGlobales.AgnoActual, 1, 12, 1)
				If Cl_VariablesGlobales.AgnoActual < 2017 Then
					.Range("AD22").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 1)
					.Range("AD23").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 8)
					.Range("AD26").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 9)
					.Range("AD29").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 11)
					.Range("AD30").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 12)
					.Range("AD31").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 13)
					.Range("AD32").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 14)
				Else
					'salario
					.Range("AD22").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 1)
					'Se valida si el año del certificado 
					Select Case Cl_VariablesGlobales.AgnoActual
						Case 2018, 2019
							'honorarios
							.Range("AD23").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 3)
							'servicios
							.Range("AD24").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 4)
							'comisiones
							.Range("AD25").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 5)
							'Pagos por prestaciones sociales
							.Range("AD26").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 6)
							'viaticos
							.Range("AD27").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 7)
							'Gastos de reprentacion
							.Range("AD28").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 10)
							'Pagos por compensaciones por el trabajo asociado cooperativo
							.Range("AD29").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 15)
							'otros pagos
							.Range("AD30").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 9)
							'Cesantías e intereses de cesantías
							.Range("AD31").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 8) + Cl_FuncionesBD.GetCesantiasEIntereses(Cl_VariablesGlobales.AgnoActual - 1, PstrEmpleado, "IntPago")
							'Pension de Jubilacion
							.Range("AD32").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 16)

							'Aportes de salud
							.Range("AD35").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 11)
							'Aportes obligatorios pension
							.Range("AD36").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 12)
							'Aportes voluntario Pension
							.Range("AD37").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 13)
							'Aportes a cuentas AFC
							.Range("AD38").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 20)
							'Retencion en la fuente
							.Range("AD39").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 14)

						Case 2020
							'honorarios
							.Range("AD24").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 3)
							'servicios
							.Range("AD25").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 4)
							'comisiones
							.Range("AD26").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 5)
							'Pagos por prestaciones sociales
							.Range("AD27").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 6)
							'viaticos
							.Range("AD28").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 7)
							'Gastos de reprentacion
							.Range("AD29").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 10)
							'Pagos por compensaciones por el trabajo asociado cooperativo
							.Range("AD30").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 15)
							'otros pagos
							.Range("AD31").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 9)
							'Cesantías e intereses de cesantías
							.Range("AD32").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 8) + Cl_FuncionesBD.GetCesantiasEIntereses(Cl_VariablesGlobales.AgnoActual - 1, PstrEmpleado, "IntPago")
							'Pension de Jubilacion
							.Range("AD33").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 16)

							'Aportes de salud
							.Range("AD36").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 11)
							'Aportes obligatorios pension
							.Range("AD37").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 12)
							'Aportes voluntario Pension
							.Range("AD40").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 13)
							'Aportes a cuentas AFC
							.Range("AD41").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 20)
							'Retencion en la fuente
							.Range("AD42").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 14)

						Case 2021, 2022
							'honorarios
							.Range("AD24").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 3)
							'servicios
							.Range("AD25").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 4)
							'comisiones
							.Range("AD26").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 5)
							'Pagos por prestaciones sociales
							.Range("AD27").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 6)
							'viaticos
							.Range("AD28").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 7)
							'Gastos de reprentacion
							.Range("AD29").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 10)
							'Pagos por compensaciones por el trabajo asociado cooperativo
							.Range("AD30").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 15)
							'otros pagos
							.Range("AD31").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 9)
							'Cesantías e intereses de cesantías
							.Range("AD32").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 8)
							'Cesantías consignadas al fondo de cesantias
							.Range("AD33").Value = Cl_FuncionesBD.GetCesantiasEIntereses((Cl_VariablesGlobales.AgnoActual - 1), PstrEmpleado, "IntPago")
							'Pension de Jubilacion
							.Range("AD34").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 16)

							'Aportes de salud
							.Range("AD37").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 11)
							'Aportes obligatorios pension
							.Range("AD38").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 12)
							'Aportes voluntario Pension
							.Range("AD40").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 13)
							'Aportes a cuentas AFC
							.Range("AD41").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 20)
							'Retencion en la fuente
							.Range("AD42").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 14)

						Case 2023
							'honorarios
							.Range("AD25").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 3)
							'servicios
							.Range("AD26").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 4)
							'comisiones
							.Range("AD27").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 5)
							'Pagos por prestaciones sociales
							.Range("AD28").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 6)
							'viaticos
							.Range("AD29").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 7)
							'Gastos de reprentacion
							.Range("AD30").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 10)
							'Pagos por compensaciones por el trabajo asociado cooperativo
							.Range("AD31").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 15)
							'otros pagos
							.Range("AD32").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 9)
							'Cesantías e intereses de cesantías
							.Range("AD33").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 8)
							'Cesantías consignadas al fondo de cesantias
							.Range("AD35").Value = Cl_FuncionesBD.GetCesantiasEIntereses((Cl_VariablesGlobales.AgnoActual - 1), PstrEmpleado, "IntPago")
							'Pension de Jubilacion
							.Range("AD36").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 16)

							'Aportes de salud
							.Range("AD40").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 11)
							'Aportes obligatorios pension
							.Range("AD41").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 12)
							'Aportes voluntario Pension
							.Range("AD43").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 13)
							'Aportes a cuentas AFC
							.Range("AD44").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 20)
							'Retencion en la fuente
							.Range("AD47").Value = Cl_FuncionesBD.GetEmpleadoAcumuladosLiquidacion(PstrEmpleado, Cl_VariablesGlobales.AgnoActual, 14)

					End Select
					If Cl_VariablesGlobales.AgnoActual < 2019 Then

					Else

					End If

				End If



			End With
			ExLibro.Save()
			ExLibro.Saved = True

			ExApp.SendKeys("^{HOME}", True)
			ExApp.WindowState = Excel.XlWindowState.xlMaximized

			If PbytSalida = 0 Then
				ExLibro.PrintOut()
				ExApp.Quit()
				ExHoja = Nothing
				ExLibro = Nothing
				ExApp = Nothing

				If Dir(Arexcel) <> "" Then
					Kill(Arexcel)
				End If
			End If

			Exit Sub

		Catch ex As Exception

			Cl_Funciones.DesplegarError(ex)
			'MensajeCritico(Err.Description & " (" & CStr(Err.Number) & ")")
			'ExApp.Quit()
			ExHoja = Nothing
			ExLibro = Nothing
			ExApp = Nothing
		End Try
	End Sub

	Private Sub ImprimirCartaLaboral(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Dim VCampos(5) As Cl_VariablesGlobales.CamposInf

		Forma.GrupoReporte.ValidaGrupos()
		VCampos(1).Izquierda = 0
		VCampos(1).Ancho = 800
		VCampos(2).Izquierda = 0
		VCampos(2).Ancho = 200
		VCampos(3).Izquierda = 200
		VCampos(3).Ancho = 400


		'Informe.SetAnchoCampo(VCampos, 1, 100)

		StrSql = SqlCartaLaboral(Forma.GrupoReporte)







		PstrInforme = Forma.Informe.Titulo.Text '& "   " & Forma.HgiReadioGrupo1.EditValue
		PstrInforme = Cl_FuncionesBD.GetEmpresaCampoString("StrDireccion")
		PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
		PstrCaracteristicas = Cl_FuncionesBD.GetEmpresaCampoString("StrTelefono")

		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82
		'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento" Or PGruponivel.Nivel4.CboNivel.Text = "Tipo") Then
		Informe.LlenarArr(VCampos(1), "", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, False, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf


		Dim i As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoCartaLaboral(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j




		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(2), "TOTALES", "TTOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "Devengados", "TDevengados", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(4), "Deducciones", "TDeducciones", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(5), "Neto", "TNeto", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


		'Informe.CrearTotal("Total", 5, Informe.ACampos)

		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlCartaLaboral(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)

		StrCondicion = "Where TblEmpleados.IntEstado >= 0" & vbCrLf
		StrCondicion = "And TblEmpleados.IntEmpresaE= " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicion += "And  TblLiquidacion.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf


		StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion

		PCargo.BolRelacion = True
		Strsql = "SELECT  TblEmpleados.StrIdEmpleado as Empleado" & vbCrLf
		Strsql += ",TblEmpleados.StrNombre as Nombre" & vbCrLf
		Strsql += ",TblEmpleadosContratos.IntSalarioActual as Salario" & vbCrLf
		Strsql += ",TblEmpleadosContratos.DatFecIngreso as FechaIngreso" & vbCrLf
		Strsql += ",TblEmpleadosContratos.DatVenceContrato as FechaVence" & vbCrLf
		Strsql += ",TblCargos.StrNombre as Cargo" & vbCrLf
		'Strsql += ",TblEmpleados.IntTipoContrato as TipoContrato"

		Strsql += ",CASE tblempleadoscontratos.IntTipoContrato When 1  THEN 'Termino Indefinido' When 2  THEN 'Termino Fijo' When 3  THEN 'Terminación/Obra'  ELSE '' END AS TipoContrato" & vbCrLf
		'Strsql += ",CASE tblempleadoscontratos.IntTipoContrato When 1  THEN 'Termino Indefinido' When 2  THEN 'Termino Fijo'  ELSE '' END AS TipoContrato" & vbCrLf

		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf


		Strsql += "FROM TblEmpleados " & vbCrLf
		Strsql += "INNER JOIN tblempleadoscontratos  ON TblEmpleados.StrIdEmpleado = tblempleadoscontratos.StrEmpleado and TblEmpleados.intContratoActual = tblempleadoscontratos.IntContrato" & vbCrLf
		Strsql += "INNER JOIN TblLiquidacion  ON TblEmpleados.StrIdEmpleado = TblLiquidacion.StrEmpleado" & vbCrLf
		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += " GROUP BY TblEmpleados.StrIdEmpleado"
		Strsql += ",TblEmpleados.StrNombre " & vbCrLf
		Strsql += ",TblEmpleadosContratos.IntSalarioActual" & vbCrLf
		Strsql += ",TblEmpleadosContratos.DatFecIngreso" & vbCrLf
		Strsql += ",TblEmpleadosContratos.DatVenceContrato" & vbCrLf
		Strsql += ",TblCargos.StrNombre" & vbCrLf
		Strsql += ",tblempleadoscontratos.IntTipoContrato" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf



		Return Strsql

	End Function
	Private Sub LlenarCamposGrupoCartaLaboral(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
		Dim Pnivel As NivelReporte = Nothing
		Dim Detalle As Boolean
		Dim StrCampo As String = ""
		Dim StrCodigo As String = ""
		Dim StrDescripcion As String = ""
		Dim pBolNegrilla As Boolean
		Dim PBorde As Integer = 0
		Dim Esp As Integer
		Dim Campo(9) As String

		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 0

		Forma.GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo)

		If Len(Pnivel.CboNivel.Text) = 0 Then
			Exit Sub
		End If

		If PintNivel = PGruposReporte.VUltimo Then
			Detalle = True
		Else
			Detalle = False
		End If
		StrCampo = Pnivel.CboNivel.Text
		PBorde = Pnivel.CboBorde.EditValue
		PintAlto = Pnivel.TxtAlto.EditValue
		Esp = PintAlto
		Select Case StrCampo
			Case "Documento"

			Case Else


		End Select
		PintArr += Esp
		PintArr += Esp
		Informe.LlenarArr(VCampos(1), Forma.Informe.Titulo.Text, "Titulo" & PintNivel, PintArr, PintAlto, 0, 0, 2, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		PintArr += Esp
		PintArr += Esp
		Informe.LlenarArr(VCampos(1), Forma.TxtTexto1.Text, "Texto1" & PintNivel, PintArr, PintAlto, 8, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
		PintArr += Esp
		PintArr += Esp
		PintArr += Esp
		Informe.LlenarArr(VCampos(2), "Nombre:", "NombreT" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "Nombre", "Nombre" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		PintArr += Esp
		Informe.LlenarArr(VCampos(2), "Cedula:", "CedulaT" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "Empleado", "Empleado" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		PintArr += Esp
		Informe.LlenarArr(VCampos(2), "Cargo:", "CargoT" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "Cargo", "Cargo" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		PintArr += Esp
		Informe.LlenarArr(VCampos(2), "Fecha de Ingreso:", "FechaIngresoT" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "FechaIngreso", "FechaIngreso" & PintNivel, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yyyy-MM-dd", False)
		PintArr += Esp
		Informe.LlenarArr(VCampos(2), "Salario:", "SalarioT" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "Salario", "Salario" & PintNivel, PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		PintArr += Esp
		Informe.LlenarArr(VCampos(2), "Tipo de Contrato:", "TipoContratoT" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "TipoContrato", "TipoContrato" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		PintArr += Esp
		Informe.LlenarArr(VCampos(2), "Fecha Vencimiento:", "FechaVenceT" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "FechaVence", "FechaVence" & PintNivel, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yyyy-MM-dd", False)


		PintArr += (Esp * 6)
		Informe.LlenarArr(VCampos(1), Forma.TxtTexto2.Text, "Texto2" & PintNivel, PintArr, PintAlto, 8, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)

		PintArr += (Esp * 6)
		Informe.LlenarArr(VCampos(1), Forma.TxtTexto3.Text, "Firma" & PintNivel, PintArr, PintAlto, 8, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
		PintArr += (Esp * 6)
		Informe.LlenarArr(VCampos(1), Forma.TxtCiudad.Text, "Ciudad" & PintNivel, PintArr, PintAlto, 8, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)



		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos, True)
	End Sub

	Public Sub EstablecerFormato(Optional ByVal FormatoDestinoRuta As Boolean = True)
		FormatoCargado = False
		trd = New Thread(AddressOf EstablecerFormatoImpresion)
		trd.CurrentCulture = CType(Application.CurrentCulture.Clone, Globalization.CultureInfo)
		trd.IsBackground = True
		trd.Start()
	End Sub
	Public Sub EstablecerFormatoImpresion(Optional ByVal FormatoDestinoRuta As Boolean = True)
		Dim Pformato As Byte()
		Reporte = New DevExpress.XtraReports.UI.XtraReport
		Try
			If FormatoDestinoRuta Then
				IntFormato = Cl_FuncionesBD.GetEmpresaCampoInteger("IntFormatoCertificadoLab")
			End If

			If FormatoDestinoRuta Then
				'Separa Doc
				SeparaDoc = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitSeparaDoc")
			End If

			'Informe Ppal
			Pformato = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato")

			IntTipoFormato = 2

			'Crar memory strem a partir de array de bytes
			Dim Pstrem1 As New MemoryStream(Pformato)
			Reporte.LoadLayout(Pstrem1)


			'Terminar hilo
			trd.Abort()
			FormatoCargado = True
		Catch ex As ArgumentNullException
			FormatoCargado = True
		Catch ex As ThreadAbortException
			FormatoCargado = True

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

End Class
