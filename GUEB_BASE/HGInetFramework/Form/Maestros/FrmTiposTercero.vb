Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmTiposTercero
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
    Dim StrSql As String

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
    Private Sub Inicio(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        EnlazarDatos()
        'Activar opciones de barra
        Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)
    End Sub

    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub EnlazarDatos()
        Me.Text = "Maestro de Tipos de Tercero"
        StrSql = "SELECT IntIdTipoTercero as Codigo" & vbCrLf
        StrSql += ",StrDescripcion as Descripcion" & vbCrLf
        StrSql += ",IntPrecio as ListaPrecio" & vbCrLf
		StrSql += ",IntDiasBloqueoCartera as DiasBloqueoCartera" & vbCrLf
		StrSql += ",IntListaValor as ListaValor" & vbCrLf
        StrSql += ",IntAgrupa as Agrupa" & vbCrLf
        StrSql += ",IntCantidadMinima as CantidadMinima" & vbCrLf
        StrSql += ",IntValorMinimo as ValorMinimo" & vbCrLf
        StrSql += "FROM TblTiposTercero" & vbCrLf
        CMD = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
        LECTOR.MoveFirst()

        'Enlace de datos
        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
        HgiTextDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
        With CboListaPrecios
            .DataBindings.Add("EditValue", LECTOR, "ListaPrecio")
            .Properties.DisplayMember = "Descripcion"
            .Properties.ValueMember = "Codigo"
            .Properties.DataSource = Cl_Funciones.GetDatosFijos("ListaPrecios")
            .Inicializa1()
            
        End With
        TxtDiasBloqueoCartera.DataBindings.Add(New Binding("Text", LECTOR, "DiasBloqueoCartera", True))
		RGModoValor.DataBindings.Add(New Binding("EditValue", LECTOR, "ListaValor", True))
        ChkAgrupa.DataBindings.Add(New Binding("Checked", LECTOR, "Agrupa", True))
        TxtCantidadMinima.DataBindings.Add(New Binding("Text", LECTOR, "CantidadMinima", True))
        TxtValorMinimo.DataBindings.Add(New Binding("Text", LECTOR, "ValorMinimo", True))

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

    Private Sub XtraTabControl1_Click(sender As Object, e As EventArgs) Handles XtraTabControl1.Click

    End Sub

	Private Sub RGModoValor_SelectedIndexChanged(sender As Object, e As EventArgs) Handles RGModoValor.SelectedIndexChanged
		If RGModoValor.EditValue.ToString = "0" Then
			ChkAgrupa.Enabled = False
            ChkAgrupa.Checked = False
            TxtCantidadMinima.Visible = False
            TxtValorMinimo.Visible = False
            HgiLabel1.Enabled = False
            HgiLabel2.Enabled = False
        Else
            ChkAgrupa.Enabled = True
            TxtCantidadMinima.Visible = True
            TxtValorMinimo.Visible = True
            HgiLabel1.Enabled = True
            HgiLabel2.Enabled = True
        End If

	End Sub
End Class