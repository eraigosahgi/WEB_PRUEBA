Option Strict On
Option Explicit On
Imports FworkHgi
Imports HGInetFormularios
Imports System.Threading
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs
Imports System.IO
Imports HGIFe

Public Class FrmPPrima
	Inherits DevExpress.XtraEditors.XtraForm
	Dim FuncionesForms As New Cl_FuncionesForms(Me)
	Public Semestre As Byte
	Dim bytPrimaAuxTte As Byte

	Public Documento As Integer = 1

	Public Reporte As DevExpress.XtraReports.UI.XtraReport
	Public ReporteW As DevExpress.XtraReports.UI.XtraReport
	Public XDestino As Integer
	Public SeparaDoc As Boolean
	Public IntFormato As Integer
	Public FormatoCargado As Boolean = False
	Public PrestacionesNominaE As Boolean = False
	Public trd As Thread



	Public Sub New()
		InitializeComponent()
	End Sub


	Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		Cl_FuncionesForms.CentrarForma(Me)
		Semestre = Cl_FuncionesFecha.Intervalo(Cl_VariablesGlobales.FechaInicial, 6)
        EstablecerFormato()

		If Semestre = 1 Then
			DatFechaPI.EditValue = Cl_VariablesGlobales.AgnoActual & "-01-01"
			DatFechaPF.EditValue = Cl_VariablesGlobales.AgnoActual & "-06-30"

		Else
			DatFechaPI.EditValue = Cl_VariablesGlobales.AgnoActual & "-07-01"
			DatFechaPF.EditValue = Cl_VariablesGlobales.AgnoActual & "-12-30"

		End If
		DatFechaAI.EditValue = DatFechaPI.EditValue
		DatFechaAF.EditValue = DatFechaPF.EditValue



	End Sub




	Public Sub Liquidar(Optional ByVal Mensaje As Boolean = True, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		'Cl_Funciones.IniciarBarrarProgreso("Liquidando Prima de Servicios", True, False)
		Cl_FuncionesBD.EmpleadosConPignoracion(TblEmpleado, TblSucursal, TblCCosto, TblSubCCosto, obj_variables_globales)
		liquidacion(RgTipoLiq.SelectedIndex, DatFechaPI.DateTime, DatFechaPF.DateTime, TblSucursal, TblCCosto, TblSubCCosto, TblEmpleado, obj_variables_globales)
		'Cl_Funciones.PararBarraProgreso()
		'If Mensaje = True Then
		'	Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
		'End If

	End Sub
	Private Sub liquidacion(ByVal PintTipo As Integer, ByVal PFechaI As Date, ByVal PfechaF As Date, ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim SubTransporte As Double
		Dim SalarioMinimo As Double

		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
		End If

		Try

			PintTipo = 1
			SalarioMinimo = Cl_FuncionesBD.GetAnoCampoDouble(AgnoActual, "IntSalarioMinimo", obj_variables_globales)
			SubTransporte = Cl_FuncionesBD.GetAnoCampoDouble(AgnoActual, "IntSubTransporte", obj_variables_globales)
			bytPrimaAuxTte = Cl_FuncionesBD.GetEmpresaCampoByte("IntPrimaAuxTte", obj_variables_globales)

			Dim Strsql As String
			Dim StrCondicionA As String
			Dim StrCondicionB As String
			Dim StrCondicionX As String
			StrCondicionA = "Where IntEmpresa = " & EmpresaActual & vbCrLf
			StrCondicionA += "And IntAno = " & AgnoActual & vbCrLf
			StrCondicionA += "And IntSemestre = " & Semestre & vbCrLf
			StrCondicionB = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblEmpleados.StrSucursal", obj_variables_globales)
			StrCondicionB += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblEmpleados.StrCCosto", obj_variables_globales)
			StrCondicionB += Cl_FuncionesBD.GetCondCombo(CboSubCCosto, "TblEmpleados.StrSubCCosto", obj_variables_globales)
			StrCondicionB += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblEmpleados.StrIdEmpleado", obj_variables_globales)

			'StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblNovedadesG.StrEmpleado")
			StrCondicionX = StrCondicionA & StrCondicionB


			Strsql = "DELETE  TblPrimaSem " & vbCrLf
			Strsql += "FROM TblPrimaSem" & vbCrLf
			Strsql += "INNER JOIN TblEmpleados on TblPrimaSem.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf

			Strsql += StrCondicionX
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

			'Ctrl_GeneralNomina.DiasEmpleados("0", PFechaI, PfechaF, 0, PintTipo)
			If PrestacionesNominaE = False Then
				Ctrl_GeneralNomina.LeerAcumulados(CboEmpleado, 0, False, 0, 1, DatFechaAI.DateTime, DatFechaAF.DateTime, True, 1, obj_variables_globales)
			Else
				Ctrl_GeneralNomina.LeerAcumulados(CboEmpleado, 0, False, 0, 0, DatFechaAI.DateTime, DatFechaAF.DateTime, True, 1, obj_variables_globales)
			End If

			'Ctrl_GeneralNomina.DiasEmpleados(CboEmpleado, PFechaI, PfechaF, 0, 0)
			Ctrl_GeneralNomina.DiasEmpleados(CboEmpleado, DatFechaPI.DateTime, DatFechaPF.DateTime, 0, 0, 1, obj_variables_globales)



			Strsql = "UPDATE TblAcumulado "
			Strsql += "SET IntDiasLaborados = IntDiasF"
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

			Select Case PintTipo
				Case 0
					Strsql = "UPDATE TblAcumulado SET IntValorW = IntSalarioActual" & vbCrLf
					Strsql += "From TblAcumulado" & vbCrLf
					Strsql += "INNER JOIN TblEmpleados ON TblAcumulado.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
					Strsql += "INNER JOIN TblEmpleadosContratos ON TblEmpleados.StridEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato" & vbCrLf
					Strsql += "Where IntEmpresaE = " & EmpresaActual & vbCrLf
					Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

					Strsql = "UPDATE TblAcumulado" & vbCrLf
					Strsql += "Set IntValorW = IntValorW + " & SubTransporte & vbCrLf
					Strsql += "From TblAcumulado" & vbCrLf
					Strsql += "INNER JOIN TblEmpleados ON TblAcumulado.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
					Strsql += "INNER JOIN TblEmpleadosContratos ON TblEmpleados.StridEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato" & vbCrLf
					Strsql += "Where IntEmpresaE = " & EmpresaActual & vbCrLf
					Strsql += "And TblEmpleados.intpagatransporte = 1" & vbCrLf

					Strsql += "And intsalarioActual  < " & SalarioMinimo * 2 & vbCrLf
					If bytPrimaAuxTte = 1 Then
						Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
					End If

				Case 1
					Strsql = "UPDATE TblAcumulado SET IntValorW = IntValor2" & vbCrLf
					Cl_Funciones.EjecutaInstruccion(Strsql, 1)
					'valida si el parametro general auxtransporte en prima esta activa y suma auxilio de transporte
					If bytPrimaAuxTte = 1 Then
						Strsql = "UPDATE TblAcumulado" & vbCrLf
						Strsql += "Set IntValorW = IntValorW + " & SubTransporte & vbCrLf
						Strsql += "From TblAcumulado" & vbCrLf
						Strsql += "INNER JOIN TblEmpleados ON TblAcumulado.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
						Strsql += "INNER JOIN TblEmpleadosContratos ON TblEmpleados.StridEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato" & vbCrLf
						Strsql += "Where IntEmpresaE = " & EmpresaActual & vbCrLf
						Strsql += "And TblEmpleados.intpagatransporte = 1" & vbCrLf
						Strsql += "And intsalarioActual  < " & SalarioMinimo * 2 & vbCrLf

						Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
					End If

				Case 2
					Strsql = "UPDATE TblAcumulado SET IntValorW = IntValor2" & vbCrLf
					Strsql += "From TblAcumulado" & vbCrLf
					Strsql += "INNER JOIN TblEmpleados ON TblAcumulado.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
					Strsql += "Where IntEmpresaE = " & EmpresaActual & vbCrLf
					Strsql += "And TblEmpleados.StrTipoSalario <> 'F'" & vbCrLf
					Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

					Strsql = "UPDATE TblAcumulado SET IntValorW = IntSalarioActual" & vbCrLf
					Strsql += "From TblAcumulado" & vbCrLf
					Strsql += "INNER JOIN TblEmpleados ON TblAcumulado.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
					Strsql += "INNER JOIN TblEmpleadosContratos ON TblEmpleados.StridEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato" & vbCrLf
					Strsql += "Where IntEmpresaE = " & EmpresaActual & vbCrLf
					Strsql += "And TblEmpleados.StrTipoSalario = 'F'" & vbCrLf
					Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

					Strsql = "UPDATE TblAcumulado SET IntValorW = IntValorW + " & SubTransporte & vbCrLf
					Strsql += "From TblAcumulado" & vbCrLf
					Strsql += "INNER JOIN TblEmpleados ON TblAcumulado.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
					Strsql += "INNER JOIN TblEmpleadosContratos ON TblEmpleados.StridEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato" & vbCrLf
					Strsql += "Where IntEmpresaE = " & EmpresaActual & vbCrLf
					Strsql += "And TblEmpleados.StrTipoSalario = 'F'" & vbCrLf
					Strsql += "And TblEmpleados.intpagatransporte = 1" & vbCrLf
					Strsql += "And intsalarioActual  < " & SalarioMinimo * 2 & vbCrLf
					If bytPrimaAuxTte = 1 Then
						Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)
					End If
			End Select

			Strsql = "INSERT INTO TblPrimaSem (IntEmpresa,IntAno,IntSemestre, StrEmpleado, IntDocumento, IntSalario,IntDias )" & vbCrLf
			Strsql += "SELECT " & EmpresaActual & vbCrLf
			Strsql += ", " & AgnoActual & vbCrLf
			Strsql += "," & Semestre & vbCrLf
			Strsql += ",TblEmpleados.StrIdEmpleado" & vbCrLf
			If Documento = 1 Then
				Strsql += ",1 AS Expr1" & vbCrLf
			Else
				Strsql += "," & Documento & vbCrLf
			End If

			Strsql += ",TblAcumulado.IntValorW" & vbCrLf
			Strsql += ",TblAcumulado.IntDiasLaborados" & vbCrLf
			Strsql += "From TblAcumulado" & vbCrLf
			Strsql += "INNER JOIN TblEmpleados ON TblAcumulado.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "WHERE TblEmpleados.IntEstado = 1" & vbCrLf
			Strsql += "And TblAcumulado.IntDiasLaborados > 0" & vbCrLf
			Strsql += "And IntContrato = IntContratoActual" & vbCrLf
			Strsql += "And IntEmpresaE = " & EmpresaActual & vbCrLf
			Strsql += StrCondicionB
			Strsql += "And TblEmpleados.IntRegimen in (Select IntIdRegimen From TblRegimenLab" & vbCrLf
			Strsql += "Where IntPrimaServicios = 1)" & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)


			Strsql = "UPDATE TblPrimaSem " & vbCrLf
			Strsql += "SET IntDias = 180" & vbCrLf
			Strsql += "FROM TblPrimaSem" & vbCrLf
			Strsql += "INNER JOIN TblEmpleados on TblPrimaSem.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf

			Strsql += StrCondicionX & vbCrLf
			Strsql += "and intDias > 180" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

			Strsql = "UPDATE TblPrimaSem " & vbCrLf
			Strsql += "SET IntValor = IntSalario / 360 * IntDias" & vbCrLf
			Strsql += "FROM TblPrimaSem" & vbCrLf
			Strsql += "INNER JOIN TblEmpleados on TblPrimaSem.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += StrCondicionX & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1, obj_variables_globales)

			Strsql = "UPDATE TblPrimaSem " & vbCrLf
			Strsql += "SET TblPrima.IntValor = 0" & vbCrLf
			Strsql += "FROM TblPrimaSem" & vbCrLf
			Strsql += "INNER JOIN TblEmpleados on TblPrimaSem.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += StrCondicionX & vbCrLf
			Strsql += "And TblPrima.intDias < 90" & vbCrLf

			' call EjecutalaInstruccion (Strsql,1)

		Catch ex As Exception
			'Cl_Funciones.DesplegarError(ex)
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try
	End Sub


	Private Sub ChkMesActual_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

	End Sub

	Private Sub TxtMeses_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtMeses.EditValueChanged

	End Sub

	Private Sub TxtMeses_TeclaEnter(ByVal Sender As Object) Handles TxtMeses.TeclaEnter
		CambiaFechaF()
	End Sub


	Private Sub DatFechaAI_TeclaEnter(ByVal Sender As Object) Handles DatFechaAI.TeclaEnter
		CambiaFechaF()
	End Sub


	Private Sub DatFechaAF_TeclaEnter(ByVal Sender As Object) Handles DatFechaAF.TeclaEnter
		CambiaMeses()
	End Sub
	Private Sub CambiaFechaF()
		DatFechaAF.EditValue = DateAdd(DateInterval.Month, CDbl(TxtMeses.Text), DatFechaAI.DateTime.Date)
		DatFechaAF.EditValue = DateAdd(DateInterval.Day, -1, DatFechaAF.DateTime.Date)

	End Sub
	Private Sub CambiaMeses()
		TxtMeses.Text = CStr(DateDiff(DateInterval.Month, DatFechaAI.DateTime.Date, DatFechaAF.DateTime.Date) + 1)
	End Sub

	Private Sub PanelPpal_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles PanelPpal.Paint

	End Sub

	Private Sub CmdLiquidar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdLiquidar.Click
		Liquidar()
	End Sub

	Private Sub CmdCargar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCargar.Click
		If Cargar(TblSucursal, TblCCosto, TblSubCCosto, TblEmpleado) = True Then
			Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
		End If


	End Sub
	Private Function Cargar(ByVal CboSucursal As HgiComboTabla, ByVal CboCCosto As HgiComboTabla, ByVal CboSubCCosto As HgiComboTabla, ByVal CboEmpleado As HgiComboTabla) As Boolean
		Dim Msg As String
		Dim Strsql As String
		Dim ConceptoPrima As String
		Dim StrCondicion As String
		ConceptoPrima = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoPrima")
		Cargar = False
		Msg = "Se Eliminaran  las Novedades de Prima ya Cargadas en el Periodo" & vbCrLf
		Msg += "Esta seguro de Realizar el Proceso?"
		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboSucursal, "TblEmpleados.StrSucursal")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboCCosto, "TblEmpleados.StrCCosto")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboSubCCosto, "TblEmpleados.StrSubCCosto")
		StrCondicion += Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblEmpleados.StrIdEmpleado")


		If MsgBox(Msg, vbYesNo) = vbYes Then
			Strsql = "Delete TblNovedadesP" & vbCrLf
			Strsql += "From TblNovedadesP" & vbCrLf
			Strsql += "Inner Join TblEmpleados On TblNovedadesP.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
			Strsql += "Where TblNovedadesP.IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And IntAno =" & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "and IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Strsql += "And StrConcepto = '" & ConceptoPrima & "'" & vbCrLf
			Strsql += StrCondicion
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Strsql += ",TblPrimaSem.StrEmpleado" & vbCrLf
			Strsql += ",TblEmpleados.IntContratoActual" & vbCrLf
			Strsql += ",'" & ConceptoPrima & "'" & vbCrLf
			Strsql += ",TblPrimaSem.IntDocumento" & vbCrLf
            Strsql += ",0" & vbCrLf
            Strsql += ",1" & vbCrLf
            'Strsql += ",'" & Now.Date & "'" & vbCrLf
            Strsql += ",TblEmpleados.StrSucursal" & vbCrLf
			Strsql += ",TblEmpleados.StrCCosto" & vbCrLf
			Strsql += ",TblEmpleados.StrSubCCosto" & vbCrLf
			Strsql += ",TblPrimaSem.intDias" & vbCrLf
			Strsql += ",TblPrimaSem.intDias" & vbCrLf
			Strsql += ",TblPrimaSem.intValor" & vbCrLf
			Strsql += "," & 0 & vbCrLf
			Strsql += "," & 0 & vbCrLf
			Strsql += "," & 0 & vbCrLf
			Strsql += "," & 0 & vbCrLf
			Strsql += "," & 0 & vbCrLf
			Strsql += "FROM TblPrimaSem " & vbCrLf
			Strsql += "Inner Join TblEmpleados On TblPrimaSem.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
			Strsql += "Where IntAno =" & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And IntSemestre = " & Semestre
			Strsql += "And TblEmpleados.IntEmpresaE =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += StrCondicion
            If Cl_FuncionesBD.TblNovedadesPInsertar(Strsql, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0) = "OK" Then
                Cargar = True
            End If
        End If



	End Function

	Private Sub HgiImprimir_SelOpcion(IdOpcion As Integer) Handles HgiImprimir.SelOpcion
		Select Case IdOpcion
			Case 0
				ImprimirPlanilla()
			Case 1
				ImprimirPlanillaLote(IntFormato, 2)
			Case 2
				ImprimirPlanillaLote(IntFormato, 4)
		End Select
	End Sub

	Private Sub ImprimirPlanilla()
		Dim Destino As Integer
		'Verificar que el formato este cargado si no esperar a que se carge
		EstablecerFormato()
		Do While FormatoCargado = False
		Loop
		Dim ReporteW As New DevExpress.XtraReports.UI.XtraReport
		ReporteW = Reporte
		Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")
		Dim Informe As New Cl_Informes(Me)
		Try
			Informe.ImprimeDocumentoSinSubReporte(IntFormato, GetSqlImprimePlanilla("", False, False), ReporteW, False, 0, Destino, "", "3")
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Private Sub ImprimirPlanillaLote(PFormato As Integer, ByVal PDestino As Integer)

		'Verificar que el formato este cargado si no esperar a que se carge
		EstablecerFormato()
		Do While FormatoCargado = False
		Loop
		Try


			Dim Informe As New Cl_Informes(Me)
			Dim i As Integer = 0
			Dim Ndoc As Integer = 0
			Dim SqlDoc(1) As String
			Dim Empleado As String
			Dim Strsql As String

			Dim ReporteW As New DevExpress.XtraReports.UI.XtraReport
			ReporteW = Reporte

			Select Case PDestino
				Case 2

					Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Documentos ... " & vbCrLf
				Case 4

					'Strsql = GetSqlImprimePlanilla("", True, True)

					Strsql = "select Distinct Empleado,Nombre,Mail from (" & GetSqlImprimePlanilla("", True, True) & ") T"
					Cl_FuncionesBD.ValidaEmail(Strsql, 1)
					Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Mensajes ... " & vbCrLf

			End Select


			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)




			Strsql = GetSqlImprimePlanilla("", True, False)

			Dim Cmd As New Cl_EjecutarSQL(1)
			Dim Lector As New DataTable
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)
			Dim Envio As Integer
			Envio = Cl_FuncionesBD.GetCorreoEnvio
			Dim J As Integer
			J = 0
			Array.Resize(SqlDoc, Lector.Rows.Count)
			For J = 0 To Lector.Rows.Count - 1
				Empleado = CStr(Lector.Rows(J)("Empleado"))
				'SqlDoc(J) = GetSqlImprimePlanilla(Empleado)
				Strsql = GetSqlImprimePlanilla(Empleado, False, False)
				Informe.ImprimeDocumentoSinSubReporte(PFormato, Strsql, ReporteW, True, Envio, PDestino, Empleado, "3")
			Next J
			Cl_Funciones.PararBarraProgreso()

			Informe.FinalizaImpresionLote(PDestino, Envio)

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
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
				IntFormato = Cl_FuncionesBD.GetEmpresaCampoInteger("IntFormatoPrima")
			End If
			If FormatoDestinoRuta Then
				SeparaDoc = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitSeparaDoc")
			End If
			Pformato = Cl_FuncionesBD.GetFormatoCampoArrByte(IntFormato, "ByteFormato")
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
	Public Function GetSqlImprimePlanilla(ByVal PEmpleado As String, ByVal PbolResumen As Boolean, ByVal PBolValidaMail As Boolean) As String

		Try

            Return Cl_FuncionesFormatos.GetSqlPrima(PEmpleado, TblEmpleado, TblSucursal, TblCCosto, TblSubCCosto)

        Catch ex As Exception
			Return ""
		End Try
	End Function


End Class