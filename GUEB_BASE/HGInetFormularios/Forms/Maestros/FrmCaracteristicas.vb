Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmCaracteristicas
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
	Dim StrSql As String

	''' <summary>
	''' Binding Source
	''' </summary>
	''' <remarks></remarks>
	Public LECTOR As BindingSource
	''' <summary>
	''' Variable para validar todos los campos
	''' </summary>
	''' <remarks></remarks>
	Public BolValidar As Boolean

#End Region

#Region "Eventos Básicos que se deben implementar"

	''' <summary>
	''' Enlaza los datos a los diferentes Campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub FrmInicio(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		EnlazarDatos()
	End Sub

	''' <summary>
	''' Método general para cargar campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub EnlazarDatos()
		Me.Text = "Maestro de Características"
		StrSql = "SELECT StrIdCaracteristica as Codigo"
		StrSql += ",StrDescripcion as Descripcion "
		StrSql += ",IntCaracteristica as Caracteristica "
		StrSql += ",StrLinea as linea "
		StrSql += ",IntItem as item "
		StrSql += " FROM TblCaracteristicas"
		CMD = New Cl_EjecutarSQL(1)
		LECTOR = New BindingSource
		LECTOR.DataSource = CMD.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
		LECTOR.MoveFirst()

		'Enlace de datos
		HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
		TxtDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
		TblLinea.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "linea", True))
		txtItem.DataBindings.Add(New Binding("Text", LECTOR, "item", True))
		With CboCaracteristica
			.DataBindings.Add("EditValue", LECTOR, "Caracteristica")
			.Properties.DisplayMember = "Descripcion"
			.Properties.ValueMember = "Codigo"
			.Properties.DataSource = Cl_Funciones.GetDatosFijos("Listacaracteristicas")
			.Inicializa1()

		End With
		'Filtro por defecto del buscar
		Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

		'Enlazar grid
		HgiGrid1.DataSource = LECTOR
		HgiNavegar1.frm = Me
		HgiNavegar1.asignarforma()
		Cl_FuncionesForms.CentrarForma(Me)

		FormatoGrid()
	End Sub



	''' <summary>
	''' Función que da formato al grid
	''' </summary>
	''' <remarks></remarks>
	Public Sub FormatoGrid()
		HgiGrid1.Formatogrid(True)
	End Sub

	''' <summary>
	''' Ordenar
	''' </summary>
	''' <param name="Campo"></param>
	''' <param name="Asc"></param>
	''' <remarks></remarks>
	Private Sub HgiGrid1_Ordenar(ByVal Campo As String, ByVal Asc As Byte) Handles HgiGrid1.Ordenar
		Dim PAsc As String
		If Asc = 1 Then
			PAsc = " Asc"
		Else
			PAsc = " Desc"
		End If
		LECTOR.Sort = Campo & PAsc
	End Sub

#End Region


End Class