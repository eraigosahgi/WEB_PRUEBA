Imports FworkHgi
Public Class Fondo
    Private Sub Fondo_MouseMove(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MyBase.MouseMove
        FrmPpalGan.tiempoinactivo = 0
    End Sub
    Private Sub OpcHgiAdministrativo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpcHgiAdministrativo.Click
        Cl_FuncionesArchivos.AbrirArchivo("Administrativo.EXE")
    End Sub
    Private Sub OpcHgiContable_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpcHgiContable.Click
        Cl_FuncionesArchivos.AbrirArchivo("Contable.exe")
    End Sub
    Private Sub OpcHgiPos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpcHgiPos.Click
        Cl_FuncionesArchivos.AbrirArchivo("Administrativo.EXE")
    End Sub
    Private Sub OpcHgiNomina_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpcHgiNomina.Click
        Cl_FuncionesArchivos.AbrirArchivo("Nomina.exe")
    End Sub

End Class