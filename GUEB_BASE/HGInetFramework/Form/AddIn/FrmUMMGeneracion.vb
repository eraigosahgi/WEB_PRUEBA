Option Explicit On
Imports FworkHgi
Imports System.IO


Public Class FrmUMMGeneracion
    'Dim Strsql As String
	Public cmd1 As New Cl_EjecutarSQL
	Private CtrlForma As Ctrl_UMMGeneracion
    Dim Pid As Integer
	Public Ruta As String
	'Dim PFormato As String
	Dim PstrDocRef As String
    Dim PIntBase1 As Double
    Dim PIntValor As Double
    Dim PintDebito As Double
    Dim PintCredito As Double
	Dim PBytTipoFormato As Byte
	Dim PBytTermina As Byte
    Dim PrIntDebito1 As Double
    Dim PrIntCredito1 As Double
	Dim PrIntBase1 As Double
    Dim StrMsg As String

    Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        CmdParticipacion.Visible = False
        Ruta = Cl_VariablesGlobales.RutaTempo
		Cl_FuncionesForms.CentrarForma(Me)
		CtrlForma = New Ctrl_UMMGeneracion(Me)
        TxtEnvio.Text = 1
        DatFechaI.EditValue = Cl_VariablesGlobales.AgnoActual & "-01-01"
        DatFechaF.EditValue = Cl_VariablesGlobales.AgnoActual & "-12-31"

        'UrlResolucion.Direccion = "http://www.dian.gov.co/__05256eda00823f25.nsf/0/cba8cba662cdd1d80525793c005da290?OpenDocument&Highlight=2,11429"
        'UrlResolucion.Direccion = "http://www.dian.gov.co/__05256eda00823f25.nsf/0/09d1f803d155eb1d05257aa90077c057?OpenDocument&Highlight=2,000117"
        'UrlResolucion.Direccion = "http://www.dian.gov.co/dian/13Normatividad.nsf/fa3eae82f6154e4a05256f88006679fd/6d956c3ef93d41bc05257c3e00763a8f?OpenDocument"
		'UrlResolucion.Direccion = "https://www.dian.gov.co/normatividad/Normatividad/Resoluci%c3%b3n%20000147%20de%2007-12-2021.pdf"
		'UrlResolucion.Direccion = "https://www.dian.gov.co/normatividad/Normatividad/Resoluci%C3%B3n%20000124%20de%2028-10-2021.pdf"
        
		UrlResolucion.Direccion = "https://www.dian.gov.co/normatividad/Normatividad/Resoluci%C3%B3n%20001255%20de%2026-10-2022.pdf"
        UrlResolucion.Text = "Actualizado según Resolución 001255 de 26-10-2022"
    End Sub
    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub
    Private Sub TblFormato_TeclaEnter(ByVal Sender As Object) Handles TblFormato.TeclaEnter
		Try
			Cl_VariablesGlobales.CampoActual = TblFormato.TxtClave.Text
			TxtVersion.Text = Cl_FuncionesBD.GetFormatoMMVersion(TblFormato.TxtClave.Text)
			CmdParticipacion.Visible = False
            If TblFormato.TxtClave.EditValue = "1010" Then
                CmdParticipacion.Visible = True
            End If
            If TblFormato.TxtClave.Text = "2276" Then
                ChkTercero2.Visible = True
            Else
                ChkTercero2.Visible = False
            End If
            CtrlForma.NombreArchivo()
			CtrlForma.LeerDetalle(True)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

    End Sub
	Private Sub CboConcepto_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboConcepto.SelectedIndexChanged
		CtrlForma.NombreArchivo()
	End Sub

    Private Sub TxtVersion_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtVersion.EditValueChanged
		CtrlForma.NombreArchivo()
    End Sub

    Private Sub TxtEnvio_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtEnvio.EditValueChanged
		CtrlForma.NombreArchivo()
    End Sub

    Private Sub RgSalida_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RgSalida.SelectedIndexChanged
		CtrlForma.NombreArchivo()
    End Sub

    Private Sub CmdArchivo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdArchivo.Click
        With FolderBrowserDialog1
            .Description = "Carpeta para Poner los archivos"

            .SelectedPath = Ruta
            .ShowDialog()
            Ruta = .SelectedPath

        End With
		CtrlForma.NombreArchivo()
    End Sub

    Private Sub CmdGenerar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmdGenerar.Click
        Dim Msg As String

        Msg = "HGINet Contable. Ofrece la opción de generación de Archivos como mera Herramienta para facilitar el proceso"
        Msg += " de elaboración y envio de información" & vbCrLf & vbCrLf

        Msg += "Los datos generados dependerán de la información contable y de la definicion y selección realizada en cada uno de los formatos y conceptos" & vbCrLf & vbCrLf

        Msg += "La Calidad y veracidad de la información Reportada es de TOTAL Responsabilidad del Usuario" & vbCrLf & vbCrLf

        Msg += "Nunca Envíe un Archivo Xml Sin Validarlo en el Prevalidador Dian Tributario" & vbCrLf & vbCrLf & vbCrLf

		Msg += "Si esta de Acuerdo Presione Aceptar, de lo contrario cancele el proceso"

        'If FuncionesForms.MensajeAdvertencia(Msg) = Windows.Forms.DialogResult.Cancel Then
        If Cl_FuncionesForms.MensajeOkCancelar(Msg) = DialogResult.Cancel Then
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Cancelado")
            Exit Sub
        End If
        Select Case RgSalida.EditValue
            Case 1
				CtrlForma.GenerarXml()
            Case 2

                Generarxls()
		End Select
    End Sub
    Private Sub Generarxls()
        'DgrDetalle.ExportToXlsx(TxtArchivo.Text)
        Dim opc As New DevExpress.XtraPrinting.XlsExportOptions()
        Try
            opc.ExportMode = DevExpress.XtraPrinting.XlsExportMode.SingleFile
            opc.SheetName = TblFormato.TxtClave.Text
			opc.TextExportMode = DevExpress.XtraPrinting.TextExportMode.Value
			opc.ShowGridLines = False
            DgrDetalle1.ExportToXls(TxtArchivo.Text, opc)
            Cl_FuncionesArchivos.AbrirArchivo(TxtArchivo.Text)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    

    Private Sub CmdConsulta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdConsulta.Click
        Dim IncTercero2 As Boolean = False
        Select Case TblFormato.TxtClave.Text
            Case "1016", "1017", "1018", "1027", "1054", "1055"
                IncTercero2 = True
            Case "1043", "1045", "1585", "1586", "1587", "1588"
                IncTercero2 = True
            Case "1647", "2276"
                IncTercero2 = True
        End Select

        CtrlForma.Consultar(IncTercero2)
    End Sub

    Private Sub CmdValidar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdValidar.Click
        Dim Valida As Boolean
		Valida = CtrlForma.ValidarDv()
        Valida = True
        If Valida Then
			Valida = CtrlForma.Validar()
        End If
        If Valida Then
            Cl_FuncionesForms.MensajeSatisfactorio("Datos Validados")
        Else

            Cl_FuncionesForms.MensajeCritico("Datos no Validados")
        End If

    End Sub
 
	Private Sub DgrDetalle_Guardar(ByVal sender As Object) Handles DgrDetalle1.Guardar
		cmd1.GrabarGrid()
	End Sub
    

    Private Sub CmdParticipacion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdParticipacion.Click
		CtrlForma.GeneraParticipacion()
    End Sub
	Private Sub TblFormato_Load(sender As Object, e As EventArgs) Handles TblFormato.Load

	End Sub

	Private Sub CmdFinalizar_Click(sender As Object, e As EventArgs) Handles CmdFinalizar.Click
		Dim Strsql As String = String.Empty

		Strsql += "Update TblMMDatosEnca" & vbCrLf
		Strsql += "Set IntEstado=1" & vbCrLf
		Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "And StrFormato = '" & TblFormato.TxtClave.Text & "'" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		CtrlForma.LeerDetalle(True)
	End Sub
	
End Class