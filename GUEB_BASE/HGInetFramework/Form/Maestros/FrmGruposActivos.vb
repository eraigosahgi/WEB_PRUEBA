Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmGruposActivos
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


            Me.Text = "Maestro de Grupos de Activos"
            SQL = "SELECT IntEmpresa as Empresa " & vbCrLf
            SQL += ",StrIdGrupoActivo as Codigo" & vbCrLf
            SQL += ",StrDescripcion as Descripcion" & vbCrLf
            SQL += "FROM TblGrupoActivos" & vbCrLf
            SQL += "Where   IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            CMD = New Cl_EjecutarSQL(1)
            LECTOR = New BindingSource
            LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
            LECTOR.MoveFirst()

            CMD.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            'Enlace de datos
            HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
            HgiTextDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))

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


End Class