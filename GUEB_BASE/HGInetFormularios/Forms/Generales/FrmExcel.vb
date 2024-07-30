Imports FworkHgi
Imports System.Array
Imports System.IO

Public Class FrmExcel
	Dim comando As New Cl_EjecutarSQL
	Dim LECTOR As BindingSource
	Dim Strsql As String
	Dim cmd As New Cl_EjecutarSQL
	Dim DatFecha As Date
	Dim StrTexto As String
	Dim IntDocumento As String
	Dim IntValor As Double
	Dim StrDetalle As String
	Dim IntTipo As Integer = 0
	Dim PosFecha As Byte = 0
	Dim PosDocumento As Byte = 0
	Dim PosValor As Byte = 0
	Dim PosDetalle As Byte = 0
	Dim PosTipo As Byte = 0
	Dim PosCD As Byte = 0
	Dim Campo As String = ""
	Public FuncionesForms As New Cl_FuncionesForms(Me)
	Dim ValidaOffice As Boolean = True
	
	Private Sub FrmCambioPeriodo_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

		Try
			Cl_FuncionesForms.CentrarForma(Me)

			'valida existencia de Office
            If Cl_FuncionesVba.ValidarOffice() = False Then
                ValidaOffice = False
                Cl_FuncionesForms.MensajeAdvertencia("Para hacer uso de esta funcionalidad se requiere tener instalado el aplicativo Microsoft Office Excel.")
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

	End Sub


	Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Me.Close()
	End Sub

	Private Sub CmdCrear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCrear.Click

        Cl_FuncionesVba.CrearArchivo()

		Cl_FuncionesVba.AbrirArchivo()
	End Sub
	Private Sub CmdAbrir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAbrir.Click
		Cl_FuncionesVba.SeleccionarArchivo()
		Cl_FuncionesVba.AbrirArchivo()
	End Sub

	''' <summary>
	''' Evento ejecutado después del Load
	''' </summary>
	Private Sub FrmExcel_VisibleChanged(sender As Object, e As EventArgs) Handles MyBase.VisibleChanged
		Try
			'valida existencia de Office
			If ValidaOffice = False Then
				Me.Close()
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
End Class