Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs

Public Class FrmNsaldos
    Inherits DevExpress.XtraEditors.XtraForm
    Private CtrlForma As Ctrl_FrmNSaldos
    Public Sub New()
        InitializeComponent()
        CtrlForma = New Ctrl_FrmNsaldos(Me)
    End Sub
    Private Sub CmdGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        CtrlForma.guardar()
    End Sub


    Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        CtrlForma.LeerDetalle()
    End Sub
    
    Private Sub XmEmpleado_TeclaEnter1(ByVal Sender As Object) Handles XmEmpleado.TeclaEnter
        Try
            CtrlForma.LeerDetalle()
        Catch
        End Try
    End Sub


    Private Sub GridControl1_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles HgiGrid1.CambiaColumna
        CtrlForma.DatosFijosGrid()
        CtrlForma.CambiaFila()
    End Sub

    Private Sub GridControl1_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles HgiGrid1.CambiaFila
            CtrlForma.CambiaFila()
        CtrlForma.guardar()
    End Sub

    Private Sub HgiGrid1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub HgiGrid1_TeclaFuncion(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = Keys.Delete Then
            CtrlForma.guardar()
        End If
    End Sub

    
End Class