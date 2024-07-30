Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmEstadosEvento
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
        'Cl_GeneralNomina.ActivarOperacionesBarra(Me.HgiNavegar1, "4")
    End Sub

    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()
        Me.Text = "Maestro de Estados"
        SQL = "SELECT IntIdEstado as Codigo"
        SQL += ",StrDescripcion as Descripcion "
		SQL += ",IntEditar as Editar "
		SQL += ",IntVisibilidad as Visible " & vbCrLf
        SQL += ",IntEstado as Estado " & vbCrLf
        SQL += ",IntFecha as Fecha " & vbCrLf
        SQL += ",IntColor as Color" & vbCrLf
        SQL += "FROM TblEstado"
        CMD = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
        LECTOR.MoveFirst()

        'Enlace de datos
        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
        TxtDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
		ChkEditar.DataBindings.Add(New Binding("Checked", LECTOR, "Editar", True))
		ChkEstado.DataBindings.Add(New Binding("Checked", LECTOR, "Estado", True))
		ChkVisible.DataBindings.Add(New Binding("Checked", LECTOR, "Visible", True))
        CboColorUsuario.DataBindings.Add(New Binding("EditValue", LECTOR, "Color", True))

        With CboFecha
            .DataBindings.Add("EditValue", LECTOR, "Fecha")
            .Properties.DisplayMember = "Descripcion"
            .Properties.ValueMember = "Codigo"
            .Properties.DataSource = Cl_Funciones.GetDatosFijos("Fechas")
            .Inicializa1()
        End With

        CMD.ds.Tables(0).Columns("Color").DefaultValue = -1
        'Filtro por defecto del buscar
        Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

        'Enlazar grid
        HgiGrid1.DataSource = LECTOR
        HgiNavegar1.frm = Me
        HgiNavegar1.asignarforma()
        Cl_FuncionesForms.CentrarForma(Me)
        '
        FormatoGrid()
    End Sub


    ''' <summary>
    ''' Función que da formato al grid
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub FormatoGrid()
        HgiGrid1.Formatogrid(True)
    End Sub

#End Region

#Region "Eventos Propios de la forma"
    Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating
        Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
    End Sub

#End Region

End Class