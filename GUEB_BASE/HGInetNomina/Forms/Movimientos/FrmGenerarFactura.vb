Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs

Public Class FrmGenerarFactura
    Inherits DevExpress.XtraEditors.XtraForm
    Public FuncionesForms As New Cl_FuncionesForms(Me)
    Dim FuncionesBd As New Cl_FuncionesBD(Me)
    Private CtrlForma As Ctrl_FrmGenerarFactura
    Dim GintProcesos As Integer
    Dim GintProceso As Integer
    Public ControlesActivar(1) As Cl_Versiones.ControlesHgi
    Public Sub New()
        InitializeComponent()
        CtrlForma = New Ctrl_FrmGenerarFactura(Me)

    End Sub



    Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)

        TblProductoSeguridadSocial.TxtClave.Text = Cl_FuncionesBD.GetEmpresaCampoString("StrProductoSeguridadSocial")
        TblProdutoPrestacionesSociales.TxtClave.Text = Cl_FuncionesBD.GetEmpresaCampoString("StrProdutoPrestacionesSociales")
        TblProductoAdministracion.TxtClave.Text = Cl_FuncionesBD.GetEmpresaCampoString("StrNovedadProducto")
        TxtValor.Text = CStr(0)
        TxtPorcentaje.Text = CStr(0)
    End Sub

    Private Sub CmdCargarEmpleadosTurnoPeriodo_Click(sender As Object, e As EventArgs) Handles CmdCargarEmpleadosTurnoPeriodo.Click
        Try
            Cl_Funciones.IniciarBarrarProgreso("Cargando Información", True, True)
            CtrlForma.LeerDetalle()
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Terminado")
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Sub

    Private Sub CmdGenerarNovedades_Click(sender As Object, e As EventArgs) Handles CmdGenerarNovedades.Click
        Try
            Cl_FuncionesBD.ValidaNovedades(4)
            Cl_Funciones.IniciarBarrarProgreso("Generando Novedades Para Facturacion", True, True)
            CtrlForma.GenerarNovedadesFactura()
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Terminado")
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub
End Class