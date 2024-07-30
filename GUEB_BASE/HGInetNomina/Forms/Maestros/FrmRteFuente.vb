Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Friend Class FrmRteFuente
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
        Me.Text = "Maestro de Retención en la Fuente"
        SQL = "SELECT StrIdCodigo as Codigo,StrDescripcion as Descripcion" & vbCrLf
        SQL += ",IntValor1 as DesdeUvt,IntValor2 as HastaUvt" & vbCrLf
        SQL += ",IntPorcentaje as Porcentaje,IntUvtSuma as UvtSumados,IntUvtResta as UvtRestados" & vbCrLf

        SQL += "FROM TblRetFuente" & vbCrLf
        SQL += "Order by StrIdCodigo" & vbCrLf
        CMD = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
        LECTOR.MoveFirst()

        'Enlace de datos
        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, CMD.datos(1).nombre, True))
        HgiText2.DataBindings.Add(New Binding("Text", LECTOR, CMD.datos(2).nombre, True))
        HgiText3.DataBindings.Add(New Binding("Text", LECTOR, CMD.datos(3).nombre, True))
        HgiText4.DataBindings.Add(New Binding("Text", LECTOR, CMD.datos(4).nombre, True))
        TxtPorcentaje.DataBindings.Add(New Binding("EditValue", LECTOR, CMD.datos(5).nombre, True))
        HgiText6.DataBindings.Add(New Binding("Text", LECTOR, CMD.datos(6).nombre, True))
        HgiText7.DataBindings.Add(New Binding("Text", LECTOR, CMD.datos(7).nombre, True))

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
    Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText2.Validating
        Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, BolValidar)
    End Sub
#End Region
End Class