Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmRegimenLab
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
        Me.Text = "Maestro de Regímenes"
        SQL = "SELECT IntIdRegimen as Regimen" & vbCrLf
        SQL += ",StrDescripcion as Descripcion" & vbCrLf
        SQL += ",IntCesantias as Cesantias" & vbCrLf
        SQL += ",IntDiasCesantias as DiasCesantias" & vbCrLf
        SQL += ",IntPrimaServicios as Prima" & vbCrLf
        SQL += ",IntDiasPrimaServicios as DiasPrima" & vbCrLf
        SQL += ",IntVacaciones as Vacaciones" & vbCrLf
        SQL += ",IntDiasVacaciones as DiasVacaciones" & vbCrLf
        SQL += ",IntPrimaVacaciones as PrimaVacaciones" & vbCrLf
        SQL += ",IntDiasPrimaVacaciones as DiasPrimaVacaciones" & vbCrLf
		SQL += ",BitSabadosFestivos as SabadosFestivos" & vbCrLf
		SQL += ",IntLiquidaSalario as LiquidaSalario" & vbCrLf
        SQL += " FROM TblRegimenLab"
        CMD = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
        LECTOR.MoveFirst()

        'Enlace de datos
        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, CMD.datos(1).nombre, True))
        HgiText2.DataBindings.Add(New Binding("Text", LECTOR, CMD.datos(2).nombre, True))
        CheckEdit1.DataBindings.Add(New Binding("Checked", LECTOR, CMD.datos(3).nombre, True))
        HgiText3.DataBindings.Add(New Binding("Text", LECTOR, CMD.datos(4).nombre, True))
        CheckEdit2.DataBindings.Add(New Binding("Checked", LECTOR, CMD.datos(5).nombre, True))
        HgiText4.DataBindings.Add(New Binding("Text", LECTOR, CMD.datos(6).nombre, True))
        CheckEdit3.DataBindings.Add(New Binding("Checked", LECTOR, CMD.datos(7).nombre, True))
        HgiText5.DataBindings.Add(New Binding("Text", LECTOR, CMD.datos(8).nombre, True))
        ChkPrimaVacaciones.DataBindings.Add(New Binding("Checked", LECTOR, "PrimaVacaciones", True))

        HgiText6.DataBindings.Add(New Binding("Text", LECTOR, CMD.datos(10).nombre, True))
        ChkSabadosFestivos.DataBindings.Add(New Binding("Checked", LECTOR, "SabadosFestivos", True))
		ChkLiquidaSalario.DataBindings.Add(New Binding("Checked", LECTOR, "LiquidaSalario", True))

        'Filtro por defecto del buscar
        Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

        'Enlazar grid
        HgiGrid1.DataSource = LECTOR

        HgiNavegar1.frm = Me
        HgiNavegar1.AsignarForma()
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
    Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText2.Validating
        Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, BolValidar)
    End Sub
#End Region

End Class