Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmCajas
    Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
    ''' <summary>
    ''' Comando con dataset
    ''' </summary>
    ''' <remarks></remarks>
    Public CMD As Cl_EjecutarSQL
    Public CMDTran As Cl_EjecutarSQL
    Public CMDUsuarios As Cl_EjecutarSQL
    Public CMDVendedores As Cl_EjecutarSQL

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
        Me.Text = "Maestro de Cajas" & vbCrLf
        StrSql = "SELECT StrIdCaja as Caja" & vbCrLf
        StrSql += ",StrDescripcion as Descripcion" & vbCrLf
        StrSql += ",IntActiva as Activa" & vbCrLf
        StrSql += ",IntEstado as Estado" & vbCrLf
        StrSql += ",IntEstado2" & vbCrLf
        StrSql += ",Intturno" & vbCrLf
        StrSql += ",IntActivaTope as ActivaTope" & vbCrLf
        StrSql += ",IntValorTope as ValorTope" & vbCrLf
        StrSql += ",IntTopeRetiro as TopeRetiro" & vbCrLf
        StrSql += ",IntPermiteCierreSaldo as PermiteCierreSaldo" & vbCrLf
		StrSql += ",StrPlacaCaja As PlacaCaja" & vbCrLf
		StrSql += ",StrTipoCaja As TipoCaja" & vbCrLf
		StrSql += ",StrUbicacionCaja As UbicacionCaja" & vbCrLf
        StrSql += "FROM TblCajas" & vbCrLf
        CMD = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = CMD.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
        LECTOR.MoveFirst()

        'Enlace de datos
        HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Caja", True))
        HgiTextDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "Descripcion", True))
        HgiChkActiva.DataBindings.Add(New Binding("Checked", LECTOR, "Activa", True))
        HgiChkEstado.DataBindings.Add(New Binding("Checked", LECTOR, "Estado", True))
        ChkTopeVenta.DataBindings.Add(New Binding("Checked", LECTOR, "ActivaTope", True))
        HgiTextTopeVenta.DataBindings.Add(New Binding("Text", LECTOR, "ValorTope", True))
        TxtTopeRetiro.DataBindings.Add(New Binding("Text", LECTOR, "TopeRetiro", True))
        ChkCierreCajaSaldo.DataBindings.Add(New Binding("Checked", LECTOR, "PermiteCierreSaldo", True))
		TxtPlacaCajaPosE.DataBindings.Add(New Binding("Text", LECTOR, "PlacaCaja", True))
		TxtTipoCajaPosE.DataBindings.Add(New Binding("Text", LECTOR, "TipoCaja", True))
		TxtUbicacionCajaPosE.DataBindings.Add(New Binding("Text", LECTOR, "UbicacionCaja", True))

        CMD.ds.Tables(0).Columns("Activa").DefaultValue = 1
        CMD.ds.Tables(0).Columns("Estado").DefaultValue = 0
        CMD.ds.Tables(0).Columns("ActivaTope").DefaultValue = 0
        CMD.ds.Tables(0).Columns("ValorTope").DefaultValue = 0
        CMD.ds.Tables(0).Columns("TopeRetiro").DefaultValue = 0
        CMD.ds.Tables(0).Columns("IntEstado2").DefaultValue = 0
        CMD.ds.Tables(0).Columns("Intturno").DefaultValue = 0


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
#End Region

#Region "Eventos Propios de la forma"

    Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating
        Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
    End Sub

    Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiTextDescripcion.Validating
        Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, Cl_VariablesGlobales.ValidaCampos)
    End Sub
#End Region

Private Sub HgiText1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiText1.EditValueChanged
        GetTransacciones1()
        GetUsuarios()
        GetVendedores()
    End Sub

''' <summary>
''' Transacciones x Caja
''' </summary>
''' <remarks></remarks>
    Private Sub GetTransacciones1()
        CMDTran = New Cl_EjecutarSQL(1)

        Try
            'If HgiText1.Text <> "" Then
            StrSql = "SELECT" & vbCrLf
            StrSql += "StrIdCaja as Caja" & vbCrLf
            StrSql += ",IntIdTransaccion as Transaccion" & vbCrLf
            StrSql += ",IntEmpresa as Empresa" & vbCrLf
            StrSql += "From TblTransaccionesCaja" & vbCrLf
            StrSql += "WHERE StrIdCaja ='" & HgiText1.Text & "'" & vbCrLf

            With HgiGridTransacciones
                .DataSource = Nothing
                .DataSource = CMDTran.SelectSqlDataSet(StrSql, "TB1").Tables(0)
                CMDTran.ds.Tables(0).Columns("Caja").DefaultValue = HgiText1.Text
                CMDTran.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
                .GridView1.Columns("Caja").Visible = False
                .GridView1.Columns("Empresa").Visible = False
                .GridView1.Columns("Transaccion").Tag = "TblTransacciones"
                .GridView1.Columns("Transaccion").Width = .Width - 40
                .GridView1.Columns("Transaccion").ColumnEdit = Cl_Funciones.GetHgiLookup("TblTransacciones", 2)
                '.GridView1.BestFitColumns()
            End With
            'End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub

    ''' <summary>
    ''' Usuarios X Caja
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GetUsuarios()
        CMDUsuarios = New Cl_EjecutarSQL(1)
        Try
            'If HgiText1.Text <> "" Then
            StrSql = "SELECT" & vbCrLf
            StrSql += "StrIdCaja as Caja" & vbCrLf
            StrSql += ",strIdUsuario as Usuario" & vbCrLf
            StrSql += "From TblUsuariosCaja" & vbCrLf
            StrSql += "WHERE StrIdCaja ='" & HgiText1.Text & "'" & vbCrLf

            With DgrUsuarios
                .DataSource = Nothing
                .DataSource = CMDUsuarios.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
                CMDUsuarios.ds.Tables("TB1").Columns("Caja").DefaultValue = HgiText1.Text
                '.GridView1.Columns("Caja").Visible = False
                .GridView1.Columns("Caja").OptionsColumn.AllowFocus = False
                .GridView1.Columns("Caja").Width = 10
                .GridView1.Columns("Usuario").Tag = "TblUsuarios"
                '.GridView1.Columns("Usuario").Width = .Width - 40
                .GridView1.Columns("Usuario").ColumnEdit = Cl_Funciones.GetHgiLookup("TblUsuarios", 2)
            End With
            'End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub
    Private Sub GetVendedores()
        CMDVendedores = New Cl_EjecutarSQL(1)
        Try
            'If HgiText1.Text <> "" Then
            StrSql = "SELECT" & vbCrLf
            StrSql += "StrIdCaja as Caja" & vbCrLf
            StrSql += ",strIdVendedor as Vendedor" & vbCrLf
            StrSql += "From TblVendedoresCaja" & vbCrLf
            StrSql += "WHERE StrIdCaja ='" & HgiText1.Text & "'" & vbCrLf

            With DgrVendedores
                .DataSource = Nothing
                .DataSource = CMDVendedores.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
                CMDVendedores.ds.Tables("TB1").Columns("Caja").DefaultValue = HgiText1.Text
                '.GridView1.Columns("Caja").Visible = False
                .GridView1.Columns("Caja").OptionsColumn.AllowFocus = False
                .GridView1.Columns("Caja").Visible = False
                .GridView1.Columns("Vendedor").Tag = "TblVendedores"
                .GridView1.Columns("Vendedor").Width = 140
                .GridView1.Columns("Vendedor").ColumnEdit = Cl_Funciones.GetHgiLookup("TblVendedores", 2)
            End With
            'End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub

    Private Sub HgiGridUsuarios_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrUsuarios.CambiaFila
        CMDUsuarios.GrabarGrid()
    End Sub


Private Sub HgiGridTransacciones_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles HgiGridTransacciones.CambiaFila
CMDTran.GrabarGrid()
    End Sub

    Private Sub DgrVendedores_CambiaFila(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrVendedores.CambiaFila
        CMDVendedores.GrabarGrid()
    End Sub
End Class