Imports DevExpress.XtraPrinting.Preview
Imports System.Drawing.Printing
Imports DevExpress.XtraEditors
Imports System.Management
Imports HgiLibrerias
Imports DevExpress.XtraReports.UI

Public Class FrmInforme

	public Formato As String = String.Empty
	Public RutaExp As String = String.Empty
	public Reporte As XtraReport  = Nothing
	

	Public Sub New()

		' Llamada necesaria para el diseñador.
		InitializeComponent()
		'PrintDialogRunner.Instance = New MyRunner()
		' Agregue cualquier inicialización después de la llamada a InitializeComponent().

	End Sub

	Private Sub BtnHGIPrint_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BtnHGIPrint.ItemClick

		Try
			
			Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Archivo ... "
			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)
			Dim OpcionesPdf As New DevExpress.XtraPrinting.PdfExportOptions

			If RutaExp.Contains("\Exportar\") = True

				If Formato <> "Informe"
			
					RutaExp = RutaExp.Replace("\Exportar\",string.Format("\{0}\",Formato)).Replace(".xls",".pdf").Replace(".xlsx",".pdf")

				Else

					Dim ruta_usuario As String = String.Format("{0}\{1}\{2}", LibreriaGlobalHGInet.Dms.ObtenerCarpeta(Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos", Nothing), Cl_VariablesGlobales.IdNitEmpresa, Cl_VariablesGlobales.Compania, Cl_VariablesGlobales.EmpresaActual, LibreriaGlobalHGInet.Dms.DmsTipo.Documento, True),Cl_VariablesGlobales.Usuario.Usuario, "Informes")
			
					LibreriaGlobalHGInet.General.Directorio.CrearDirectorio(ruta_usuario)

					RutaExp = ruta_usuario & "\" &  "Informe-" & LibreriaGlobalHGInet.Funciones.Fecha.GetFecha.ToString("yyyy-MM-dd-ss-ff") & ".pdf"

				End If

			End If

			If Formato <> "Informe"
			
				OpcionesPdf.DocumentOptions.Application = Cl_VariablesGlobales.NombreAplicacion
				OpcionesPdf.DocumentOptions.Author = Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa")

			Else
				OpcionesPdf.DocumentOptions.Application = Cl_VariablesGlobales.NombreAplicacion
				OpcionesPdf.DocumentOptions.Author = Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa")
				OpcionesPdf.DocumentOptions.Title = "Informe"
				'OpcionesPdf.PasswordSecurityOptions.PermissionsOptions.ChangingPermissions = ChangingPermissions.None

			End If


			Reporte.ExportToPdf(RutaExp,OpcionesPdf)
		
			Cl_Funciones.PararBarraProgreso()

			If Formato <> "Informe"
				Cl_FuncionesForms.MensajeInforma("El documento se genero correctamente para ser impreso")
			Else
				Cl_FuncionesForms.MensajeInforma("El informe se genero correctamente para ser impreso")
			End If

			

		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			Cl_Funciones.DesplegarError(ex)
		End Try	

	End Sub

	Private Sub BtnExportarXls_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BtnExportarXls.ItemClick

		Try
			
			Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Archivo ... "
			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)


			' Specify export options.
            Dim xlsxExportOptions As New DevExpress.XtraPrinting.XlsExportOptions()

			xlsxExportOptions.ExportMode = DevExpress.XtraPrinting.XlsxExportMode.SingleFile
			xlsxExportOptions.ShowGridLines = True
			xlsxExportOptions.FitToPrintedPageHeight = True

			If ChkModoExport.Checked = True Then
				xlsxExportOptions.TextExportMode = DevExpress.XtraPrinting.TextExportMode.Value	
			Else						
				xlsxExportOptions.TextExportMode = DevExpress.XtraPrinting.TextExportMode.Text
			End If

			Dim ruta_usuario As String = String.Format("{0}\{1}\{2}", LibreriaGlobalHGInet.Dms.ObtenerCarpeta(Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos", Nothing), Cl_VariablesGlobales.IdNitEmpresa, Cl_VariablesGlobales.Compania, Cl_VariablesGlobales.EmpresaActual, LibreriaGlobalHGInet.Dms.DmsTipo.Documento, True),Cl_VariablesGlobales.Usuario.Usuario, "Exportar")
			
			LibreriaGlobalHGInet.General.Directorio.CrearDirectorio(ruta_usuario)

			If Formato <> "Informe"
			
				RutaExp = RutaExp.Replace(string.Format("\{0}\",Formato), "\Exportar\").Replace(".pdf",".xls")

			Else
				RutaExp = ruta_usuario & "\" &  "Informe-" & LibreriaGlobalHGInet.Funciones.Fecha.GetFecha.ToString("yyyy-MM-dd-ss-ff") & ".xls"

			End If

			

			Reporte.ExportToXls(RutaExp, xlsxExportOptions)
		
			Cl_Funciones.PararBarraProgreso()

			Cl_FuncionesForms.MensajeInforma("El archivo se genero correctamente")

		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			Cl_Funciones.DesplegarError(ex)
		End Try	

	End Sub

	Private Sub BtnExportarXlsx_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BtnExportarXlsx.ItemClick

		Try
			
			Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Archivo ... "
			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)


			' Specify export options.
            Dim xlsxExportOptions As New DevExpress.XtraPrinting.XlsxExportOptions()

			xlsxExportOptions.ExportMode = DevExpress.XtraPrinting.XlsxExportMode.SingleFile
			xlsxExportOptions.ShowGridLines = True
			xlsxExportOptions.FitToPrintedPageHeight = True

			If ChkModoExport.Checked = True Then
				xlsxExportOptions.TextExportMode = DevExpress.XtraPrinting.TextExportMode.Value	
			Else						
				xlsxExportOptions.TextExportMode = DevExpress.XtraPrinting.TextExportMode.Text
			End If
			
			Dim ruta_usuario As String = String.Format("{0}\{1}\{2}", LibreriaGlobalHGInet.Dms.ObtenerCarpeta(Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos", Nothing), Cl_VariablesGlobales.IdNitEmpresa, Cl_VariablesGlobales.Compania, Cl_VariablesGlobales.EmpresaActual, LibreriaGlobalHGInet.Dms.DmsTipo.Documento, True),Cl_VariablesGlobales.Usuario.Usuario, "Exportar")
			
			LibreriaGlobalHGInet.General.Directorio.CrearDirectorio(ruta_usuario)
		
			If Formato <> "Informe"
			
				RutaExp = RutaExp.Replace(string.Format("\{0}\",Formato), "\Exportar\").Replace(".pdf",".xls")

			Else
				RutaExp = ruta_usuario & "\" &  "Informe-" & LibreriaGlobalHGInet.Funciones.Fecha.GetFecha.ToString("yyyy-MM-dd-ss-ff") & ".xlsx"

			End If

			Reporte.ExportToXlsx(RutaExp, xlsxExportOptions)
		
			Cl_Funciones.PararBarraProgreso()

			Cl_FuncionesForms.MensajeInforma("El archivo se genero correctamente")

		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			Cl_Funciones.DesplegarError(ex)
		End Try	

	End Sub

	Private Sub BtnExportarPdf_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BtnExportarPdf.ItemClick

		Try
			
			Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Archivo ... "
			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)
			
			Dim ruta_usuario As String = String.Format("{0}\{1}\{2}", LibreriaGlobalHGInet.Dms.ObtenerCarpeta(Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos", Nothing), Cl_VariablesGlobales.IdNitEmpresa, Cl_VariablesGlobales.Compania, Cl_VariablesGlobales.EmpresaActual, LibreriaGlobalHGInet.Dms.DmsTipo.Documento, True),Cl_VariablesGlobales.Usuario.Usuario, "Exportar")
			
			LibreriaGlobalHGInet.General.Directorio.CrearDirectorio(ruta_usuario)

			Dim OpcionesPdf As New DevExpress.XtraPrinting.PdfExportOptions

			If Formato <> "Informe"
			
				OpcionesPdf.DocumentOptions.Application = Cl_VariablesGlobales.NombreAplicacion
				OpcionesPdf.DocumentOptions.Author = Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa")

				RutaExp = RutaExp.Replace(string.Format("\{0}\",Formato), "\Exportar\")

			Else
				OpcionesPdf.DocumentOptions.Application = Cl_VariablesGlobales.NombreAplicacion
				OpcionesPdf.DocumentOptions.Author = Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa")
				OpcionesPdf.DocumentOptions.Title = "Informe"
				'OpcionesPdf.PasswordSecurityOptions.PermissionsOptions.ChangingPermissions = ChangingPermissions.None

				RutaExp = ruta_usuario & "\" &  "Informe-" & LibreriaGlobalHGInet.Funciones.Fecha.GetFecha.ToString("yyyy-MM-dd-ss-ff") & ".pdf"

			End If

			Reporte.ExportToPdf(RutaExp,OpcionesPdf)
		
			Cl_Funciones.PararBarraProgreso()

			Cl_FuncionesForms.MensajeInforma("El archivo se genero correctamente")

		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			Cl_Funciones.DesplegarError(ex)
		End Try	

	End Sub






	'Public Class MyRunner
	'    Inherits DefaultPrintDialogRunner
	'    Public Sub New()
	'        MyBase.New()
	'    End Sub
	'    Private doc As PrintDocument = Nothing
	'    Public Overrides Function Run(ByVal document As PrintDocument, ByVal lookAndFeel As DevExpress.LookAndFeel.UserLookAndFeel, ByVal owner As IWin32Window, ByVal flags As PrintDialogAllowFlags) As DialogResult
	'        doc = document
	'        Using dialog As New MyPrintDialog()
	'            dialog.Document = document
	'            dialog.LookAndFeel.ParentLookAndFeel = lookAndFeel
	'            dialog.AllowPrintToFile = False
	'            Return DevExpress.XtraPrinting.Native.DialogRunner.ShowDialog(dialog, owner)
	'        End Using
	'    End Function
	'End Class


	'Partial Public Class MyPrintDialog
	'    Inherits PrintEditorForm
	'    Public Sub New()
	'        MyBase.New()
	'    End Sub
	'    Protected Overrides Sub OnLoad(ByVal e As EventArgs)
	'        MyBase.OnLoad(e)
	'        ' CheckPrinter()

	'        Dim comboBox As ImageComboBoxEdit = TryCast(GetType(PrintEditorForm).GetField("icbInstalledPrinters", System.Reflection.BindingFlags.NonPublic Or System.Reflection.BindingFlags.GetField Or System.Reflection.BindingFlags.Public Or System.Reflection.BindingFlags.Instance).GetValue(Me), ImageComboBoxEdit)

	'        Dim items As DevExpress.XtraEditors.Controls.ImageComboBoxItemCollection = comboBox.Properties.Items

	'        Dim j As Integer
	'        Dim ImpresorasValidas As List(Of String) = Cl_Impresoras.GetListaImpresoras
	'        For j = 0 To items.Count
	'            Dim eliminar As Boolean = True
	'            For Each printerValida As String In ImpresorasValidas

	'                If items(j).Description.Contains(printerValida) Then
	'                    eliminar = False
	'                    Exit For
	'                End If
	'            Next

	'            If eliminar Then
	'                items.RemoveAt(j)
	'                j = j - 1
	'            End If

	'        Next
	'        Dim btnPrint As SimpleButton = TryCast(GetType(PrintEditorForm).GetField("btnPrint", System.Reflection.BindingFlags.NonPublic Or System.Reflection.BindingFlags.GetField Or System.Reflection.BindingFlags.Public Or System.Reflection.BindingFlags.Instance).GetValue(Me), SimpleButton)
	'        AddHandler comboBox.SelectedIndexChanged, AddressOf comboBox_SelectedIndexChanged
	'    End Sub
	'    Private Sub comboBox_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs)
	'        CheckPrinter()
	'    End Sub
	'    Public Sub CheckPrinter()
	'        'MessageBox.Show("Printer selected: " + Me.Document.PrinterSettings.PrinterName)
	'    End Sub

	'End Class


End Class