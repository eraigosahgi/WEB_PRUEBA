Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs

Public Class FrmDesempeno
    Inherits DevExpress.XtraEditors.XtraForm
    Private CtrlForma As Ctrl_FrmDesempeno
    Public Sub New()
        InitializeComponent()
        CtrlForma = New Ctrl_FrmDesempeno(Me)
    End Sub
    Private Sub CmdGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        CtrlForma.guardar()
    End Sub
    Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Text = "Evaluación del Desempeño"
        DgrDetalle.GridView1.OptionsView.ShowFooter = False
        DgrDetalle.GridView1.OptionsView.GroupFooterShowMode = DevExpress.XtraGrid.Views.Grid.GroupFooterShowMode.Hidden
        Cl_FuncionesForms.CentrarForma(Me)
        'CtrlForma.LeerDetalle()
        TblEmpleados1.TxtClave.Focus()
    End Sub
    
    
    Private Sub HgiGrid1_TeclaFuncion(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = Keys.Delete Then
            CtrlForma.guardar()
        End If
    End Sub

    

    

    Private Sub DgrDetalle_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
        CtrlForma.guardar()
    End Sub

    Private Sub TblEmpleados_TeclaEnter(ByVal Sender As Object) Handles TblEmpleados1.TeclaEnter
        CtrlForma.LeerDetalle()
    End Sub

    Private Sub CmdGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGenerar.Click
        Dim Strsql As String
        Strsql = "DELETE  FROM TblEmpleadoEvaluacion" & vbCrLf
        Strsql += "WHERE StrEmpleado = '" & TblEmpleados1.TxtClave.Text & "'" & vbCrLf
        Strsql += "AND STRPERIODO = '" & TxtPeriodo.Text & "'" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(StrSql, 1)

        Strsql = "INSERT INTO TblEmpleadoEvaluacion ( intano,StrPeriodo, StrEmpleado, IntEvaluacion, IntCalificacion )" & vbCrLf
        Strsql += "SELECT " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += ",'" & TxtPeriodo.Text & "'" & vbCrLf
        Strsql += ", TblEmpleados.StrIdEmpleado" & vbCrLf
        Strsql += ", TblEvaluacion.IntIdEvaluacion" & vbCrLf
        Strsql += ", 0" & vbCrLf
        Strsql += "From TblEmpleados, TblEvaluacion" & vbCrLf
        Strsql += "WHERE TblEmpleados.StrIdEmpleado = '" & TblEmpleados1.TxtClave.Text & "'" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(StrSql, 1)

        CtrlForma.LeerDetalle()
    End Sub

    Private Sub TxtPeriodo_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtPeriodo.EditValueChanged

    End Sub

    Private Sub TxtPeriodo_TeclaEnter(ByVal Sender As Object) Handles TxtPeriodo.TeclaEnter
        CtrlForma.LeerDetalle()
    End Sub

    
End Class