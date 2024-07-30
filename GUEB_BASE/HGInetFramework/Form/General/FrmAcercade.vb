Imports HgiLibrerias
Public NotInheritable Class FrmAcercade
    Private Sub FrmAcercade_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Establezca el título del formulario.
        'Me.LblVersion1.Text = frmClave.Version
        'Me.LblNombre.Text = frmClave.Aplicacion
        Me.LblNombre.Text = Cl_VariablesGlobales.NombreAplicacion & " " & Cl_VariablesGlobales.NombreVersion
        Me.LblVersion.Text = Cl_Funciones.VersionApl(My.Application.Info, 2)
        LblConectado.Text = String.Format("Conectado a:   {0}  ", Cl_VariablesGlobales.ServidorSQL & "/" & Cl_VariablesGlobales.BaseDatosSql)
        LblVersionSql.Text = String.Format("Version Sql:   {0}  ", Cl_VariablesGlobales.InformacionSistema.VersionSql & " - " & Cl_VariablesGlobales.InformacionSistema.EdicionSql)
        Cl_FuncionesBD.FuncionGenerarQR()
        Cl_Impresoras.GetImpresoras()
        Cl_FuncionesBD.TrCreaQryBd(True)

        Cl_FuncionesForms.CentrarForma(Me)
    End Sub
    Private Sub OKButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub
End Class
