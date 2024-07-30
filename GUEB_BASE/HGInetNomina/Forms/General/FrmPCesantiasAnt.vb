Option Strict On
Option Explicit On
Imports FworkHgi
Imports HGInetFormularios
Imports System.Threading
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs
Imports System.IO
Imports HGIFe


Public Class FrmPCesantiasAnt
	Inherits DevExpress.XtraEditors.XtraForm
	Dim FuncionesForms As New Cl_FuncionesForms(Me)
	Public DatFechaAI As DateTime
	Public DatFechaAF As DateTime
	Public Reporte As DevExpress.XtraReports.UI.XtraReport
	Public ReporteW As DevExpress.XtraReports.UI.XtraReport
	Public XDestino As Integer
	Public SeparaDoc As Boolean
	Public IntFormato As Integer
	Public FormatoCargado As Boolean = False
	Public trd As Thread

	Public Sub New()
		InitializeComponent()
	End Sub
	Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		Cl_FuncionesForms.CentrarForma(Me)
		EstablecerFormato()
	End Sub
	Private Sub DatFechaCorte_TeclaEnter(Sender As Object) Handles DatFechaCorte.TeclaEnter
		DatFechaAF = CType(DatFechaCorte.EditValue, DateTime)
	End Sub

	Private Sub DatFechaCorte_EditValueChanged(sender As Object, e As EventArgs) Handles DatFechaCorte.EditValueChanged
		DatFechaAF = CType(DatFechaCorte.EditValue, DateTime)
	End Sub
	Private Sub CmdLiquidar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdLiquidar.Click

		If DatFechaCorte.Text <> "" Then

			DatFechaAI = Ctrl_FrmCesantiasAnt.fechaInicial(TblEmpleado, DatFechaAF)
			If DatFechaAI < DatFechaAF Then
				Cl_Funciones.IniciarBarrarProgreso("Calculando Cesantias", True, True)
                Ctrl_GeneralNomina.LeerAcumulados(TblEmpleado, 0, False, 0, 1, DatFechaAI, DatFechaAF, True, 1)
                Ctrl_GeneralNomina.Salario3Meses(Cl_VariablesGlobales.AgnoActual, Month(CDate(DatFechaCorte.EditValue)))
                Ctrl_FrmCesantiasAnt.liquidacionCesantias(TblEmpleado, DatFechaAF)
				Cl_Funciones.PararBarraProgreso()
				TxtCesantias.Text = Ctrl_FrmCesantiasAnt.Cesantias
				TxtInteresesC.Text = Ctrl_FrmCesantiasAnt.Intereses
			Else
				MessageBox.Show("La fecha a liquidar es menor a la fecha de ingreso del empleado", "HGInet", MessageBoxButtons.OK, MessageBoxIcon.Error)
			End If
		Else
			MessageBox.Show("Debe seleccionar la fecha a liquidar", "HGInet", MessageBoxButtons.OK, MessageBoxIcon.Error)
		End If
		Cl_Funciones.PararBarraProgreso()
	End Sub

	Private Sub CmdGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar.Click
		If CType(TxtAnticipo.Text, Integer) > CType(TxtCesantias.Text, Integer) Then
			MessageBox.Show("Valor de anticipo mayor a las cesantías calculadas", "HGInet", MessageBoxButtons.OK, MessageBoxIcon.Error)
		Else
			If Ctrl_FrmCesantiasAnt.Grabar(TblEmpleado, DatFechaAF, CType(TxtAnticipo.Text, Integer)) = True Then
				DgrDetalle.DataSource = Ctrl_FrmCesantiasAnt.LlenarGrid(TblEmpleado)
				With DgrDetalle.GridView1
					.Columns("Empresa").Visible = False
					.Columns("Ano").Visible = False
					.Columns("Contrato").Visible = False
					.Columns("Empleado").Visible = False
					DgrDetalle.Formatogrid(False)
					DgrDetalle.AltoAnchoGrid(1000, 1000, 8)
				End With
				Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
			End If
		End If
	End Sub

	Private Sub TblEmpleado_TeclaEnter(Sender As Object) Handles TblEmpleado.TeclaEnter
		DgrDetalle.DataSource = Ctrl_FrmCesantiasAnt.LlenarGrid(TblEmpleado)
		With DgrDetalle.GridView1
			.Columns("Empresa").Visible = False
			.Columns("Ano").Visible = False
			.Columns("Contrato").Visible = False
			.Columns("Empleado").Visible = False
			DgrDetalle.Formatogrid(False)
			DgrDetalle.AltoAnchoGrid(1000, 1000, 8)
		End With
	End Sub

	Private Sub DgrDetalle_TeclaFuncion(sender As Object, e As KeyEventArgs) Handles DgrDetalle.TeclaFuncion
		If e.KeyCode = Keys.Delete Then
			Ctrl_FrmCesantiasAnt.Eliminar()
		End If
	End Sub

	Private Sub CmdCargar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCargar.Click
		If Cargar(TblEmpleado) = True Then
			Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
		End If


	End Sub
	Private Function Cargar(ByVal CboEmpleado As HgiComboTabla) As Boolean
		Dim Msg As String
		Dim Strsql As String
		Dim ConceptoCes As String
		Dim StrCondicion As String
		Dim DatFecha As Date
		ConceptoCes = Cl_FuncionesBD.GetEmpresaCampoString("StrConceptoIntCesantias")
		Cargar = False
		With DgrDetalle.GridView1
			Try
				DatFecha = CType(.GetRowCellValue(.FocusedRowHandle, "Fecha"), Date)
			Catch ex As Exception
				DatFecha = Nothing
			End Try
		End With
		If Cl_FuncionesBD.ValidaConceptoNom(ConceptoCes) = False Then
			Cl_FuncionesForms.MensajeCritico("Concepto de Intereces a las Cesantias Invalido")
			Exit Function
		End If

		StrCondicion = Cl_FuncionesBD.GetCondCombo(CboEmpleado, "TblEmpleados.StrIdEmpleado")


		Msg = "Se Eliminaran las Novedades de Intereses de Cesantias ya Cargadas en el Periodo" & vbCrLf
		Msg += "Esta seguro de Realizar el Proceso?"
		'If MessageBox.Show(a, "HgiNet", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = Windows.Forms.DialogResult.No Then
		' Exit Function
		'End If

		If MsgBox(Msg, vbYesNo) = vbYes Then
			Strsql = "Delete TblNovedadesp" & vbCrLf
			Strsql += "FRom TblNovedadesp" & vbCrLf
			Strsql += "Inner Join TblEmpleados On TblNovedadesP.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
			Strsql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And IntAno =" & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "and IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Strsql += "And StrConcepto = '" & ConceptoCes & "'" & vbCrLf
			Strsql += StrCondicion
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)


			Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Strsql += ",StrEmpleado" & vbCrLf
			Strsql += ",IntContratoActual" & vbCrLf
			Strsql += ",'" & ConceptoCes & "'" & vbCrLf

			Strsql += ",0" & vbCrLf
            'Strsql += "," & Now.Date & vbCrLf
            Strsql += ",0" & vbCrLf
            Strsql += ",1" & vbCrLf
            Strsql += ",TblEmpleados.StrSucursal" & vbCrLf
			Strsql += ",TblEmpleados.StrCCosto" & vbCrLf
			Strsql += ",TblEmpleados.StrSubCCosto" & vbCrLf
			Strsql += ",intDias" & vbCrLf
			Strsql += ",intDias" & vbCrLf
			Strsql += ",(IntIntereses) as Intereses " & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += ",0" & vbCrLf
			Strsql += "FROM TblCesantiasAnt " & vbCrLf
			Strsql += "Inner Join TblEmpleados On TblCesantiasAnt.StrEmpleado = tblEmpleados.StrIdEmpleado" & vbCrLf
			Strsql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And IntAno =" & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And DatFecha = '" & DatFecha & "'" & vbCrLf
			Strsql += StrCondicion
            If Cl_FuncionesBD.TblNovedadesPInsertar(Strsql, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0) = "OK" Then
                Cargar = True
            End If

        End If



	End Function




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
				IntFormato = Cl_FuncionesBD.GetEmpresaCampoInteger("IntFormatoCesantiasAnt")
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
		Dim DatFecha As Date
		With DgrDetalle.GridView1
			Try
				DatFecha = CType(.GetRowCellValue(.FocusedRowHandle, "Fecha"), Date)
			Catch ex As Exception
				DatFecha = Nothing
			End Try
		End With

		Try

			Return Cl_FuncionesFormatos.GetSqlCesantiasAnt(PEmpleado, TblEmpleado, DatFecha)

		Catch ex As Exception
			Return ""
		End Try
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
End Class