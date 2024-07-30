Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmCategorias
	Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
	''' <summary>
	''' Comando con dataset
	''' </summary>
	''' <remarks></remarks>
	Public CMD As Cl_EjecutarSQL
	Public CmdSaldos As Cl_EjecutarSQL

	''' <summary>
	''' Sql de la Maestra
	''' </summary>
	''' <remarks></remarks>
	Dim SQL As String

	''' <summary>
	''' Binding Source
	''' </summary>
	''' <remarks></remarks>
	Public LECTOR As BindingSource

#End Region

#Region "Eventos Básicos que se deben implementar"

	''' <summary>
	''' Enlaza los datos a los diferentes Campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub FrmAMarcasReferencia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		EnlazarDatos()
		'Activar opciones de barra
		Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)
	End Sub

	''' <summary>
	''' Método general para cargar campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub EnlazarDatos()
		CMD = New Cl_EjecutarSQL(1)
		LECTOR = New BindingSource

		Me.Text = "Maestro de Categorías "
		SQL = "SELECT StrIdCategoria as Codigo" & vbCrLf
		SQL += ",StrDescripcion as Descipcion" & vbCrLf
		SQL += ",StrIdCategoriaPadre as CategoriaPadre" & vbCrLf
		SQL += ",IntEstado as Estado" & vbCrLf
		SQL += ",IntMenu as Menu" & vbCrLf
		SQL += "FROM TblCategoriasProd"
		Try

			LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
			LECTOR.MoveFirst()

			'Default
			CMD.ds.Tables("TB1").Columns("CategoriaPadre").DefaultValue = "0"
			CMD.ds.Tables("TB1").Columns("Estado").DefaultValue = "0"
			CMD.ds.Tables("TB1").Columns("Menu").DefaultValue = "0"


			'Enlace de datos

			txtCodCategoria.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
			txtDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descipcion", True))
			TblPadre.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CategoriaPadre", True))
			ChkEstado.DataBindings.Add(New Binding("Checked", LECTOR, "Estado", True))
			ChkMenu.DataBindings.Add(New Binding("Checked", LECTOR, "Menu", True))


			'Enlazar grid
			HgiGrid1.DataSource = LECTOR

			'Enlazar el HgiNavegar
			HgiNavegar1.frm = Me
			HgiNavegar1.AsignarForma()
			Cl_FuncionesForms.CentrarForma(Me)

			FormatoGrid()
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
			Me.Close()
		End Try
	End Sub

	''' <summary>
	''' Función que da formato al grid
	''' </summary>
	''' <remarks></remarks>
	Public Sub FormatoGrid()
		With HgiGrid1.GridView1
			.OptionsView.ShowFooter = False
			.OptionsView.GroupFooterShowMode = DevExpress.XtraGrid.Views.Grid.GroupFooterShowMode.Hidden
			HgiGrid1.Formatogrid(True)
			HgiGrid1.AltoAnchoGrid(Me.XtraTabControl1.Width - HgiGrid1.Left - 30, Me.XtraTabControl1.Width - HgiGrid1.Left - 30, 8)
		End With
	End Sub
#End Region


	Public Sub Guardar()

		Cl_FuncionesForms.RecorreControlesTab(Registro, False, 3, Me.HgiNavegar1)

		If Cl_VariablesGlobales.ValidaCampos Then
			HgiNavegar1.Guardar()
			GuardarCategoria()
		End If
	End Sub
	''' <summary>
	''' Graba la nueva categoría en la tabla de TblProductosXCategoria
	''' </summary>
	''' <remarks></remarks>
	Public Sub GuardarCategoria()
		CMD = New Cl_EjecutarSQL(1)
		Dim sql As String = ""

		Try
			sql = "INSERT INTO TblProductosXCategoria (StrProducto, StrCategoria, IntValor)" & vbCrLf
			sql += "SELECT TblProductos.StrIdProducto," & " '" & txtCodCategoria.Text & "', 0 FROM TblProductos" & vbCrLf
			CMD.EjecutarSql(sql)
		Catch ex As Exception

		End Try
	End Sub
End Class