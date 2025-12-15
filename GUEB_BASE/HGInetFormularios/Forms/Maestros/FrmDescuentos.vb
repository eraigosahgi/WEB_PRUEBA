Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmDescuentos
	Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
	''' <summary>
	''' Comando con dataset
	''' </summary>
	''' <remarks></remarks>
	Public CMD As Cl_EjecutarSQL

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

	Dim dtImagen As DataTable = New DataTable()
	Dim CmdImgEncabezado As Cl_EjecutarSQL = New Cl_EjecutarSQL()
#End Region

#Region "Eventos Básicos que se deben implementar"

	''' <summary>
	''' Enlaza los datos a los diferentes Campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		Try
			EnlazarDatos()
			'Activar opciones de barra
			Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)
			HgiText1.Focus()
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	''' <summary>
	''' Método general para cargar campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub EnlazarDatos()
		Try

			Me.Text = "Maestro de Descuentos"
			SQL = "SELECT StrIdDescuento as Codigo"
			SQL += ",StrDescripcion as Descripcion "
			SQL += ",IntPorDescuento as Descuento "
			SQL += " FROM TblDescuentos"
			CMD = New Cl_EjecutarSQL(1)
			LECTOR = New BindingSource
			LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
			LECTOR.MoveFirst()

			'Enlace de datos
			HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
			HgiTextDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
			TxtDescuento.DataBindings.Add(New Binding("EditValue", LECTOR, "Descuento", True))

			'Filtro por defecto del buscar
			Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

			'Enlazar grid
			HgiGrid1.DataSource = LECTOR


			HgiNavegar1.frm = Me
			HgiNavegar1.AsignarForma()
			Cl_FuncionesForms.CentrarForma(Me)
			'
			FormatoGrid()
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub


	''' <summary>
	''' Función que da formato al grid
	''' </summary>
	''' <remarks></remarks>
	Public Sub FormatoGrid()
		HgiGrid1.Formatogrid(True)
		HgiGrid1.AltoAnchoGrid(Me.HgiTab1.Width - HgiGrid1.Left - 30, Me.HgiTab1.Width - HgiGrid1.Left - 30, 8)
	End Sub

	''' <summary>
	''' Ordenar
	''' </summary>
	''' <param name="Campo"></param>
	''' <param name="Asc"></param>
	''' <remarks></remarks>
	Private Sub HgiGrid1_Ordenar(ByVal Campo As String, ByVal Asc As Byte)
		Dim PAsc As String
		If Asc = 1 Then
			PAsc = " Asc"
		Else
			PAsc = " Desc"
		End If
		LECTOR.Sort = Campo & PAsc
	End Sub

#End Region

#Region "Eventos Propios de la forma"
	Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs)
		Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
	End Sub
	Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs)
		Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, Cl_VariablesGlobales.ValidaCampos)
	End Sub
#End Region


	Private Sub HgiText1_EditValueChanged(sender As Object, e As EventArgs) Handles HgiText1.EditValueChanged

	End Sub

	Private Sub HgiText1_Validating1(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating
		Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
	End Sub

	Public Sub Guardar()
		HgiNavegar1.Guardar()
	End Sub



End Class