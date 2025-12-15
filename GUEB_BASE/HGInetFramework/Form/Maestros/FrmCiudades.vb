Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmCiudades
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
    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        EnlazarDatos()

    End Sub


    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()
        Me.Text = "Maestro de Ciudades"
        SQL = "SELECT StrIdCiudad as Codigo" & vbCrLf
        SQL += ",StrDescripcion as Nombre" & vbCrLf
        SQL += ",StrZona AS Zona" & vbCrLf
        SQL += ",StrDivipola AS Divipola" & vbCrLf
        SQL += ",StrMunicipio as Municipio" & vbCrLf
        SQL += ", StrDepartamento as Departamento" & vbCrLf
        SQL += ", StrPais as Pais " & vbCrLf
        SQL += ", StrCodigoPaisIso as CodigoISO " & vbCrLf
        SQL += "FROM TblCiudades" & vbCrLf
        CMD = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
        LECTOR.MoveFirst()

        CMD.ds.Tables("TB1").Columns("Pais").DefaultValue = "169"
        CMD.ds.Tables("TB1").Columns("CodigoISO").DefaultValue = "CO"
        CMD.ds.Tables("TB1").Columns("Zona").DefaultValue = 0
        'Enlace de datos
        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
        Descripcion.DataBindings.Add(New Binding("Text", LECTOR, "Nombre", True))
        Zona.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Zona", True))
        CiudadDane.DataBindings.Add(New Binding("Text", LECTOR, "Municipio", True))
        TblDepartamentos.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Departamento", True))
        TblDivipola.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Divipola", True))
        PaisDane.DataBindings.Add(New Binding("Text", LECTOR, "Pais", True))
        TxtCodigoISO.DataBindings.Add(New Binding("Text", LECTOR, "CodigoISO", True))




        'Filtro por Defecto del Buscar
        Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

        'Enlazar grid
        HgiGrid1.DataSource = LECTOR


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
        With HgiGrid1.GridView1
            .OptionsView.ShowFooter = False
            .OptionsView.GroupFooterShowMode = DevExpress.XtraGrid.Views.Grid.GroupFooterShowMode.Hidden
            HgiGrid1.Formatogrid(True)
            HgiGrid1.AltoAnchoGrid(Me.XtraTabControl1.Width - HgiGrid1.Left - 30, Me.XtraTabControl1.Width - HgiGrid1.Left - 30, 8)
        End With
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
    'Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText2.Validating, Descripcion.Validating
    '    Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, BolValidar)
    'End Sub
    Private Sub Cerrar()
        Me.Close()
    End Sub
#End Region



    Private Sub TblDivipola_TeclaEnter(Sender As Object) Handles TblDivipola.TeclaEnter
        Dim Codicion As String
        Codicion = "where StrIdCodigo = " & TblDivipola.TxtClave.Text
        TblDepartamentos.TxtClave.Text = Cl_FuncionesBD.GetCampoTablaString("TblDivipola", "StrDepartamento", Codicion)

        CiudadDane.Text = Cl_FuncionesBD.GetCampoTablaString("TblDivipola", "Strciudad", Codicion)
    End Sub

End Class