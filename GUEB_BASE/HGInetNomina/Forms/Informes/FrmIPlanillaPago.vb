Option Strict On
Option Explicit On

Imports FworkHgi
Imports HGInetFormularios
Imports System.Threading
Imports DevExpress.XtraReports.UI
Imports System.IO
Imports HGIFe

Public Class FrmIPlanillaPago
	Dim FuncionesForms As New Cl_FuncionesForms(Me)
	'Public Reporte1 As New XtraReport
	Public Reporte As DevExpress.XtraReports.UI.XtraReport
	Public ReporteW As DevExpress.XtraReports.UI.XtraReport
	Public XDestino As Integer
	Public SeparaDoc As Boolean
	Public IntFormato As Integer
	Public FormatoCargado As Boolean = False
	Public trd As Thread
    Public IntTipoFormato As Integer

    Sub New()
		InitializeComponent()


	End Sub


	Private Sub FrmPlanilla_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		Cl_FuncionesForms.CentrarForma(Me)
		MostrarFiltro1(True, 0)
		MostrarFiltro2(True, 0)
		MostrarFiltro3(True, 0)
		ChkFiltro1.Checked = True
		EstablecerFormato()
        If Cl_VariablesGlobales.VacacionesEnNomina = 0 Then
            MostrarCombo1(True, 0, LblCombo1A)
        End If


    End Sub




	Private Sub HgiComboRaza_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
		If e.KeyCode = Keys.F11 Then

		End If
	End Sub







	Private Sub BtnSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Me.Close()
	End Sub

	Private Sub ImprimirPlanilla()
		Dim Destino As Integer
		'Verificar que el formato este cargado si no esperar a que se carge

		Dim ReporteW As New DevExpress.XtraReports.UI.XtraReport
		ReporteW = Reporte
		EstablecerFormato()
		Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")
		Do While FormatoCargado = False
		Loop


		Dim Informe As New Cl_Informes(Me)
		Try
			Informe.ImprimeDocumentoSinSubReporte(IntFormato, GetSqlImprimePlanilla("", False, False), ReporteW, False, 0, Destino, "", "3")
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	Private Sub ImprimirPlanillaLote(PFormato As Integer, ByVal PDestino As Integer)

		'Verificar que el formato este cargado si no esperar a que se carge
		Do While FormatoCargado = False
		Loop
		Try


			Dim Informe As New Cl_Informes(Me)
			Dim i As Integer = 0
			Dim Ndoc As Integer = 0
			Dim SqlDoc(1) As String
			Dim Empleado As String
			Dim Strsql As String
			Dim Envio As Integer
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

            Select Case PDestino
                Case 2
                    Cl_FuncionesForms.MensajedeInconsistencia(Strsql, "Se generará el PDF de la Planilla de pago de los siguientes empleados.", False)
                Case 4
                    Cl_FuncionesForms.MensajedeInconsistencia(Strsql, "Se enviarán los correos a los siguientes empleados.", False)
            End Select

            If Cl_VariablesGlobales.IdAplicativo < 23 And PDestino = 4 Then
                If Cl_FuncionesForms.MensajeInterrogacion("¿Desea enviar por Email la Planilla de Pago?", False) = vbNo Then
                    Cl_Funciones.PararBarraProgreso()
                    Exit Sub
                End If
            End If

            Dim Cmd As New Cl_EjecutarSQL(1)
			Dim Lector As New DataTable
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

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
	Public Function GetSqlImprimePlanilla(ByVal PEmpleado As String, ByVal PbolResumen As Boolean, ByVal PBolValidaMail As Boolean) As String

		Try
			If PbolResumen Then
				Return Cl_FuncionesFormatos.GetSqlPlanillaRes(TblEmpleado, TblSucursal, TblCCosto, TblSubCCosto, CboVacaciones1.Text, PBolValidaMail, ChkFiltro1.Checked, ChkFiltro2.Checked, ChkFiltro3.Checked)

			End If
                Return Cl_FuncionesFormatos.GetSqlPlanilla(PEmpleado, TblEmpleado, TblSucursal, TblCCosto, TblSubCCosto, CboVacaciones1.Text, ChkFiltro1.Checked, ChkFiltro2.Checked, ChkFiltro3.Checked, CboCombo1A)

        Catch ex As Exception
			Return ""
		End Try
	End Function

	Public Sub EstablecerFormatoImpresion(Optional ByVal FormatoDestinoRuta As Boolean = True)
		'Dim IntFormato As Integer
		Dim Pformato As Byte()
		'Reporte = New XtraReport
		Reporte = New DevExpress.XtraReports.UI.XtraReport
		Try
			If FormatoDestinoRuta Then
				IntFormato = Cl_FuncionesBD.GetEmpresaCampoInteger("IntFormatoDocumentoNom")
			End If

			If FormatoDestinoRuta Then
				'Destino
				'Destino = Cl_FuncionesBD.GetFormatoCampoInteger(IntFormato, "IntDestino")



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
	Public Sub EstablecerFormato(Optional ByVal FormatoDestinoRuta As Boolean = True)
		FormatoCargado = False
		trd = New Thread(AddressOf EstablecerFormatoImpresion)
		trd.CurrentCulture = CType(Application.CurrentCulture.Clone, Globalization.CultureInfo)
		trd.IsBackground = True
		trd.Start()
	End Sub





	Private Sub MostrarFiltro1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
		Select Case PTipo
			Case 0
				ChkFiltro1.Text = "General"
		End Select
		ChkFiltro1.Visible = Pmostrar
	End Sub
	Private Sub MostrarFiltro2(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
		Select Case PTipo
			Case 0
				ChkFiltro2.Text = "Vacaciones"
		End Select
		ChkFiltro2.Visible = Pmostrar
	End Sub

	Private Sub MostrarFiltro3(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
		Select Case PTipo
			Case 0
				ChkFiltro3.Text = "Retirados"
		End Select
		ChkFiltro3.Visible = Pmostrar
	End Sub

    Private Sub MostrarCombo1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte, ByRef PLabeL As HgiLabel)
        With CboCombo1A
            Select Case PTipo
                Case 0
                    PLabeL.Text = "Novedad"
                    .Text = "Nomina"

            End Select
            PLabeL.Visible = Pmostrar
            .Visible = Pmostrar
        End With

    End Sub

    Private Sub HgiImprimir_SelOpcion(ByVal IdOpcion As Integer) Handles HgiImprimir.SelOpcion
        Select Case IdOpcion
            Case 0
                ImprimirPlanilla()
            Case 1
                'CtrlForma.Exportar(2, False, False)
                ImprimirPlanillaLote(IntFormato, 2)
            Case 2
                'CtrlForma.Exportar(4, False, False)
                ImprimirPlanillaLote(IntFormato, 4)
        End Select
    End Sub




End Class