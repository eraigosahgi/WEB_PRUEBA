Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmTransportadores
    Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
    ''' <summary>
    ''' Comando con dataset
    ''' </summary>
    ''' <remarks></remarks>
    Public CMD As Cl_EjecutarSQL
    Public CMDParInterfaz As Cl_EjecutarSQL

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
        HgiNavegar1.Iniciar()
    End Sub

    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()
        Me.Text = "Maestro de Transportadores"
        SQL = "SELECT StrIdTransportador as Codigo"
        SQL += ",StrDescripcion as Descripcion "
        SQL += ",IntVrSeguro as VrSeguro "
        SQL += ",IntMinSeguro as MinSeguro "
        SQL += " FROM TblTransportadores"
        CMD = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
        LECTOR.MoveFirst()

        'Enlace de datos
        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
        TxtDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
        TxtVrSeguro.DataBindings.Add(New Binding("EditValue", LECTOR, "VrSeguro", True))
        TxtVrMinimo.DataBindings.Add(New Binding("EditValue", LECTOR, "MinSeguro", True))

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
        HgiGrid1.Formatogrid(true)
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
    Public Sub Guardar()
        HgiNavegar1.Guardar()
        CMDParInterfaz.GrabarGrid()
        
        MostrarDatos()
    End Sub
    Private Sub MostrarDatos()
        GetFleteCiudad()

    End Sub
    Private Sub GetFleteCiudad()
        CMDParInterfaz = New Cl_EjecutarSQL(1)






        Try
            If HgiText1.Text <> "" Then
                SQL = "SELECT " & vbCrLf
                SQL += "StrTransportador as Transportador" & vbCrLf
                SQL += ",StrCiudad as Ciudad" & vbCrLf
                SQL += ",IntValor as Valor" & vbCrLf
                


                SQL += " From TblFletes" & vbCrLf
                SQL += " Where StrTransportador ='" & HgiText1.Text & "'" & vbCrLf
                With DgrDetalle
                    .MDefecto()
                    .DataSource = Nothing
                    .DataSource = CMDParInterfaz.SelectSqlDataSet(SQL, "TB1").Tables(0)

                    CMDParInterfaz.ds.Tables(0).Columns("Transportador").DefaultValue = HgiText1.Text
                    




                    
                    .GridView1.Columns("Transportador").Visible = False
                    .GridView1.Columns("Ciudad").Tag = "TblCiudades"


                    DgrDetalle.Formatogrid(False)
                    DgrDetalle.AltoAnchoGrid(600, 600, 7)


                End With
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub
    Private Sub DgrParInterfaz1_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
        CMDParInterfaz.GrabarGrid()
    End Sub

    Private Sub HgiText1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiText1.EditValueChanged
        MostrarDatos()
    End Sub
End Class