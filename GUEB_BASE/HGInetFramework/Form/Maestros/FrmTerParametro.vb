Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmTerParametro
    Inherits DevExpress.XtraEditors.XtraForm
    Public CMD As Cl_EjecutarSQL
    Dim SQL As String
    Public LECTOR As BindingSource
    Public BolValidar As Boolean
    Dim Origen As Byte
    Public Sub New(ByVal POrigen As Byte)
        Origen = POrigen
        InitializeComponent()
        

    End Sub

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

        SQL = "SELECT StrIdParametro as Codigo" & vbCrLf
        SQL += ",StrDescripcion as Descripcion" & vbCrLf
        Select Case Origen
            Case 1
                Me.HgiText1.P_Tabla = "TblTerParametro1"
                Me.Text = "Maestro de " & Cl_VariablesGlobales.TerParametro1
                SQL += "FROM TblTerParametro1" & vbCrLf
            Case 2
                Me.HgiText1.P_Tabla = "TblTerParametro2"
                Me.Text = "Maestro de " & Cl_VariablesGlobales.TerParametro2
                SQL += "FROM TblTerParametro2" & vbCrLf
            Case 3
                Me.HgiText1.P_Tabla = "TblTerParametro3"
                Me.Text = "Maestro de " & Cl_VariablesGlobales.TerParametro3
                SQL += "FROM TblTerParametro3" & vbCrLf
            Case 4
                Me.HgiText1.P_Tabla = "TblTerParametro4"
                Me.Text = "Maestro de " & Cl_VariablesGlobales.TerParametro4
                SQL += "FROM TblTerParametro4" & vbCrLf
            Case 5
                Me.HgiText1.P_Tabla = "TblTerParametro5"
                Me.Text = "Maestro de " & Cl_VariablesGlobales.TerParametro5
                SQL += "FROM TblTerParametro5" & vbCrLf
        End Select

        CMD = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
        LECTOR.MoveFirst()

        'Enlace de datos
        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
        TxtDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))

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

#End Region

End Class