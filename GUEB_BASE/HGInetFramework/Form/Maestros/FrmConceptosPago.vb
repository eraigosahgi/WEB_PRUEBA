Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmConceptosPago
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
        Me.Text = "Maestro de Conceptos de Pago"
        StrSql = "SELECT StrIdConceptoPago as Codigo" & vbCrLf
        StrSql += ",StrDescripcion as Descripcion" & vbCrLf
        StrSql += ",IntTipoConcepto as TipoConcepto" & vbCrLf
        StrSql += ",StrCuentaPCGA as CuentaPCGA" & vbCrLf
        StrSql += ",StrCuentaNIIF as CuentaNIIF" & vbCrLf
        StrSql += ",IntCartera as ActCartera" & vbCrLf
        StrSql += ",IntOperacion as Cuadre" & vbCrLf
        StrSql += ",IntComision as Comision" & vbCrLf
        StrSql += ",IntValor as Valor" & vbCrLf
        StrSql += ",IntActualizaValor as ActualizaValor" & vbCrLf
        StrSql += ",IntValidaSaldoCartera as ValidaSaldoCartera" & vbCrLf
        StrSql += "FROM TblConceptosPago" & vbCrLf

        CMD = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
        LECTOR.MoveFirst()

        CMD.ds.Tables("TB1").Columns("ActCartera").DefaultValue = 0
        CMD.ds.Tables("TB1").Columns("Cuadre").DefaultValue = 1
        CMD.ds.Tables("TB1").Columns("Comision").DefaultValue = 0
        CMD.ds.Tables("TB1").Columns("TipoConcepto").DefaultValue = 1
        'Enlace de datos
        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
        HgiTextDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
        '
        RgComisiones.DataBindings.Add(New Binding("EditValue", LECTOR, "Comision", True))
        RadioGCuadre.DataBindings.Add(New Binding("EditValue", LECTOR, "Cuadre", True))
        '
        ChkCartera.DataBindings.Add(New Binding("Checked", LECTOR, "ActCartera", True))
        '
        TblCuentaPCGA.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CuentaPCGA", True))
        TblCuentaNIIF.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CuentaNIIF", True))
        HgiTexTValor.DataBindings.Add(New Binding("Text", LECTOR, "Valor", True))
        ChkActualizaValor.DataBindings.Add(New Binding("Checked", LECTOR, "ActualizaValor", True))
        ChkValidaSaldoCartera.DataBindings.Add(New Binding("Checked", LECTOR, "ValidaSaldoCartera", True))
        '
        HgiCMTipo.DataBindings.Add("EditValue", LECTOR, "TipoConcepto")
        HgiCMTipo.Properties.DisplayMember = "Descripcion"
        HgiCMTipo.Properties.ValueMember = "Codigo"
        HgiCMTipo.Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoConceptoPago")
        HgiCMTipo.Inicializa1()
        
        'Filtro por defecto del buscar
        Cl_VariablesGlobales.CampoActual = "Codigo"

        'Enlazar grid
        HgiGrid1.DataSource = LECTOR
        HgiGrid1.GridView1.Columns("Comision").ColumnEdit = Me.RepositoryItemRadioGroup1
        HgiGrid1.GridView1.Columns("Cuadre").ColumnEdit = Me.RepositoryItemRadioGroup2

        Me.RepositoryItemLookUpEdit1.DisplayMember = "Descripcion"
        Me.RepositoryItemLookUpEdit1.ValueMember = "Codigo"
        Me.RepositoryItemLookUpEdit1.DataSource = Cl_Funciones.GetDatosFijos("TipoConceptoPago")
        Me.RepositoryItemLookUpEdit1.PopulateColumns()
        Me.RepositoryItemLookUpEdit1.Columns(0).Visible = False
        Me.RepositoryItemLookUpEdit1.Columns(2).Visible = False
        HgiGrid1.GridView1.Columns("TipoConcepto").ColumnEdit = Me.RepositoryItemLookUpEdit1


        HgiNavegar1.frm = Me
        HgiNavegar1.AsignarForma()
        Cl_FuncionesForms.CentrarForma(Me)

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

    Public Sub Nuevo()
        HgiNavegar1.Nuevo()
        TblCuentaPCGA.TxtClave.Text = "0"
        TblCuentaNIIF.TxtClave.Text = "0"
    End Sub

    Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating
        Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
    End Sub
    Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiTextDescripcion.Validating
        Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, Cl_VariablesGlobales.ValidaCampos)
    End Sub
#End Region

    Private Sub XtraTabControl1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles XtraTabControl1.Click

    End Sub

    Private Sub Label2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label2.Click

    End Sub
End Class