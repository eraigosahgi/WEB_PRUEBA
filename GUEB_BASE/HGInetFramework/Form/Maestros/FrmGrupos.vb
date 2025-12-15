Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmGrupos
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
    Private Sub FrmInicio(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		EnlazarDatos()
        'Activar opciones de barra
        Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)

        If Cl_FuncionesBD.GetEmpresaCampoBoolean("IntSepararIntereses") Then
            TblProducto2.Enabled = True
        End If
    End Sub

    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()
        Me.Text = "Maestro de Grupos de Productos"
        SQL = "SELECT StrIdGrupo as Codigo"
        SQL += ",StrDescripcion as Descripcion " & vbCrLf
        SQL += ",IntDescuento as Descuento" & vbCrLf
        SQL += ",IntDescuentoMax as DescuentoMax" & vbCrLf
        SQL += ",Producto as Producto" & vbCrLf
        SQL += ",StrProducto2 as Producto2" & vbCrLf
        SQL += ",TipoGrupo as TipoGrupo" & vbCrLf
        SQL += ",StrConcepto as Concepto" & vbCrLf
		SQL += ",IntPrioridad as Prioridad" & vbCrLf
		SQL += ",Imagen as Imagen" & vbCrLf
        SQL += "FROM TblGrupos"
        CMD = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
        LECTOR.MoveFirst()

        'Enlace de datos
        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
        HgiTextDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
        TxtDescuento.DataBindings.Add(New Binding("EditValue", LECTOR, "Descuento", True))
        TxtDescuentoMax.DataBindings.Add(New Binding("EditValue", LECTOR, "DescuentoMax", True))
        TblProducto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Producto", True))
        TblProducto2.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Producto2", True))
        TxtTipoGrupo.DataBindings.Add(New Binding("Text", LECTOR, "TipoGrupo", True))
        TblConcepto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Concepto", True))
		TxtPrioridad.DataBindings.Add(New Binding("Text", LECTOR, "Prioridad", True))
		HgiImagen.PicFoto.DataBindings.Add(New Binding("Image", LECTOR, "Imagen", True))
        LookAndFeel.UseDefaultLookAndFeel = True

        'Filtro por defecto del buscar
        Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

        'Enlazar grid
        HgiGrid1.DataSource = LECTOR

        HgiNavegar1.frm = Me
        HgiNavegar1.AsignarForma()
        Cl_FuncionesForms.CentrarForma(Me)

		FormatoGrid()
	End Sub

    
    ''' <summary>
    ''' Función que da formato al grid
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FormatoGrid()
        HgiGrid1.Formatogrid(true)
         HgiGrid1.AltoAnchoGrid(Me.XtraTabControl1.Width - HgiGrid1.Left - 30, Me.XtraTabControl1.Width - HgiGrid1.Left - 30, 8)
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

#Region "Eventos Propios de la forma"


    Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating
        Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
    End Sub
    Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiTextDescripcion.Validating
        Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, Cl_VariablesGlobales.ValidaCampos)
    End Sub
#End Region


	Public Sub Guardar()
		HgiNavegar1.Guardar()
	End Sub


End Class