Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmActividadEco
    Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
    ''' <summary>
    ''' Comando con dataset
    ''' </summary>
    ''' <remarks></remarks>
    Public CMD As Cl_EjecutarSQL
    Public CmdRetIca As Cl_EjecutarSQL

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
    Private Sub FrmInicio(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        EnlazarDatos()
        'Activar opciones de barra
        'Cl_GeneralNomina.ActivarOperacionesBarra(Me.HgiNavegar1, "4")
    End Sub

    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()
        Me.Text = "Maestro de Actividades Economicas"
        SQL = "SELECT StrIdActividadEco as Codigo" & vbCrLf
        SQL += ",StrDescripcion as Descripcion" & vbCrLf
        SQL += ",IntTarifaCree as TarifaCree" & vbCrLf
        'SQL += ",DIntTarCree as TarCree" & vbCrLf
        SQL += " FROM TblActividadEco" & vbCrLf
        CMD = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
        LECTOR.MoveFirst()

        'Enlace de datos
        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
        TxtDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
        TblTarifaCree.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "TarifaCree", True))
        TxtTarCree.DataBindings.Add(New Binding("EditValue", LECTOR, "TarCree", True))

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
        HgiGrid1.PonerFormatoColumna("TarCree", Cl_VariablesGlobales.RepFormatoPorcentaje2)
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
    Public Sub GetReteIca()
        Dim StrSql As String
        Dim Dgr As HgiGrid
        Dgr = DgrRetencionIca
        CmdRetIca = New Cl_EjecutarSQL(1)
        Try
            StrSql = "Select StrActividadEco as ActividadEco" & vbCrLf
            StrSql += ",StrSucursal as Sucursal" & vbCrLf
            StrSql += ",IntBaseIca as Base" & vbCrLf
            StrSql += ",IntPorcentajeIca as Porcentaje" & vbCrLf
            StrSql += "From TblRetencionIca" & vbCrLf
            StrSql += "Where StrActividadEco = '" & HgiText1.Text & "'" & vbCrLf
            StrSql += "Order By StrSucursal Desc"
            Dgr.DataSource = CmdRetIca.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            With CmdRetIca
                .ds.Tables("TB1").Columns("ActividadEco").DefaultValue = HgiText1.Text
                .ds.Tables("TB1").Columns("Base").DefaultValue = 0
                .ds.Tables("TB1").Columns("Porcentaje").DefaultValue = 0
            End With


            Dgr.GridView1.Columns("ActividadEco").Visible = False
            Dgr.GridView1.Columns("Sucursal").Tag = "TblSucursales"



            Dgr.Formatogrid(False)
            Dgr.PonerFormatoColumna("Base", Cl_VariablesGlobales.RePFormatoValorTot)
            Dgr.PonerFormatoColumna("Porcentaje", Cl_VariablesGlobales.RepFormatoPorcentaje3)
            Dgr.AltoAnchoGrid(700, 700, 5)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

#End Region

#Region "Eventos Propios de la forma"
    Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating
        Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
    End Sub

#End Region

    Private Sub HgiText1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiText1.EditValueChanged
        GetReteIca()
    End Sub

    Private Sub DgrRetencionIca_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DgrRetencionIca.Click

    End Sub

    Private Sub DgrRetencionIca_Guardar(ByVal sender As Object) Handles DgrRetencionIca.Guardar
        CmdRetIca.GrabarGrid()
    End Sub

    
End Class