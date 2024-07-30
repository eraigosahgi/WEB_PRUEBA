Imports FworkHgi
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports System.Windows.Forms
Imports HGInetControladores
Imports System.Drawing

Public Class FrmConsultaProducto
	Inherits DevExpress.XtraEditors.XtraForm
	Dim e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs
	Dim CmdImgEncabezado As Cl_EjecutarSQL = New Cl_EjecutarSQL()
	Dim dtImagen As DataTable = New DataTable()
	Dim Fuente As String = Cl_FuncionesBD.GetEmpresaCampoString("StrFuenteNombrePOS")
	Dim Tamano As Double = Cl_FuncionesBD.GetEmpresaCampoDouble("StrFuenteTamanoPOS")

	Public Sub New()

		InitializeComponent()

	End Sub


#Region "Eventos Encabezado del Documento"

#End Region

#Region "Eventos GridView-Detalle Documento"

#End Region

#Region "Eventos Botones"
	Private Sub CmdSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdSalir.Click
		Me.Close()

	End Sub
#End Region


	Private Sub CmdSalir_Click_1(sender As Object, e As EventArgs) Handles CmdSalir.Click
		Me.Close()
	End Sub

	Private Sub FrmConsultaProducto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
		TxtProductoCodigio.Focus()
		DatFecha.EditValue = Date.Now
		LblEmpresa.Text = "Empresa: " & Cl_Funciones.ConsultarDescripcion("TblEmpresas", Cl_VariablesGlobales.EmpresaActual, "", "")
		HgiLabel1.Text = "Empresa: " & Cl_Funciones.ConsultarDescripcion("TblEmpresas", Cl_VariablesGlobales.EmpresaActual, "", "")
		HgiImagen.CmdCargarImagen.Visible = False
		HgiImagen.CmdEliminarImagen.Visible = False
		HgiImagen.CmdVisualizarImagen.Visible = False
		txtDesProducto.Font = New Font(Fuente, Tamano, FontStyle.Regular, GraphicsUnit.Pixel)
		LblPrecio.Font = New Font(Fuente, Tamano, FontStyle.Regular, GraphicsUnit.Pixel)
		LblExistencia.Font = New Font(Fuente, Tamano, FontStyle.Regular, GraphicsUnit.Pixel)
	End Sub

	''' <summary>
	''' Carga la imagen principal asociadas al producto
	''' </summary>
	''' <remarks></remarks>
	Private Sub GetImagen(ByVal PProducto As String)
		Dim Sql As String = ""
		Try

			If PProducto <> "" Then
				Sql = Cl_FuncionesBD.GetSqlTblImagenes(PProducto, 0, "TblProductos")

				dtImagen = CmdImgEncabezado.SelectSqlDataSet(Sql, "TB1").Tables("TB1")
				If dtImagen.Rows.Count > 0 Then
					If dtImagen.Rows(0)("Imagen").ToString() <> Nothing Then
						HgiImagen.PicFoto.Image = Cl_FuncionesBD.Bytes_Imagen(CType(dtImagen.Rows(0)("Imagen"), Byte()))
					Else
						HgiImagen.PicFoto.Image = Nothing
					End If
				Else
					HgiImagen.PicFoto.Image = Nothing
				End If


			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Me.Close()
		End Try
	End Sub

	Private Sub TxtProductoCodigio_TeclaEnter(Sender As Object) Handles TxtProductoCodigio.TeclaEnter
		Dim CodProducto As String
        CodProducto = Cl_FuncionesBD.GetProductoItem(TxtProductoCodigio.Text)
        txtDesProducto.Text = Cl_FuncionesBD.GetProductoCampoString(CodProducto, "StrDescripcion")
		LblPrecio.Text = Cl_FuncionesBD.GetProductoCampoDouble(CodProducto, "IntPrecio1").ToString(Cl_VariablesGlobales.FormatoIValor)
        LblExistencia.Text = Cl_FuncionesBD.GetInventarioSaldo(CodProducto, "0", "0", "0", "0", "0", False, False, False, False)
        GetImagen(CodProducto)
		TxtProductoCodigio.Focus()
	End Sub


End Class