Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmFondos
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
        Me.Text = "Maestro de Fondos"
        SQL = "SELECT StrIdFondo as Codigo,StrDescripcion as Nombre,StrNit AS Nit,StrDv as Dv,IntTipo as TipoFondo FROM TblFondos"
        CMD = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
        LECTOR.MoveFirst()


        'Enlace de datos
        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, CMD.datos(1).nombre, True))
        HgiText2.DataBindings.Add(New Binding("Text", LECTOR, CMD.datos(2).nombre, True))
        HgiText3.DataBindings.Add(New Binding("Text", LECTOR, CMD.datos(3).nombre, True))
        HgiText4.DataBindings.Add(New Binding("Text", LECTOR, CMD.datos(4).nombre, True))

        'Enlazar combo datos
        With HgiComboMultiple1
            .DataBindings.Add("EditValue", LECTOR, CMD.datos(5).nombre)
            .Properties.DisplayMember = "Descripcion"
            .Properties.ValueMember = "Codigo"
            .Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoFondo")
            .Inicializa1()

        End With
        


        'Filtro por Defecto del Buscar
        Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

        'Enlazar grid
        HgiGrid1.DataSource = LECTOR
        Me.RepositoryItemLookUpEdit1.DataSource = Cl_Funciones.GetDatosFijos("TipoFondo")
        Me.RepositoryItemLookUpEdit1.DisplayMember = "Descripcion"
        Me.RepositoryItemLookUpEdit1.ValueMember = "Codigo"
        Me.RepositoryItemLookUpEdit1.PopulateColumns()
        Me.RepositoryItemLookUpEdit1.Columns(0).Visible = False
        Me.RepositoryItemLookUpEdit1.Columns(2).Visible = False
        HgiGrid1.GridView1.Columns(4).ColumnEdit = Me.RepositoryItemLookUpEdit1
        FormatoGrid()

        'Enlazar el HgiNavegar
        HgiNavegar1.frm = Me
        HgiNavegar1.AsignarForma()
        Cl_FuncionesForms.CentrarForma(Me)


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
    Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating
        Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
    End Sub
    Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText2.Validating
        Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, BolValidar)
    End Sub
    Private Sub HgiText3_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText3.Validating
        Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, BolValidar)
    End Sub
    Private Sub LookUpEdit1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs)
        Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, BolValidar)
    End Sub
    Private Sub HgiText3_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiText3.EditValueChanged
        If HgiNavegar1.Operacion = HgiNavegar.Accion.Editar Or HgiNavegar1.Operacion = HgiNavegar.Accion.Nuevo Then
            HgiText4.Text = CStr(Cl_FuncionesTexto.Dv(HgiText3.Text))
        End If
    End Sub

#End Region

End Class