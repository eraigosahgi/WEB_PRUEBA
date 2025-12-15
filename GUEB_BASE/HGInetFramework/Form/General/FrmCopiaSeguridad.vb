Public Class FrmCopiaSeguridad
    Dim FuncionesBd As New Cl_FuncionesBD(Me)
    Dim cmd1 As Cl_EjecutarSQL

    Private Sub FrmCambioClave_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        HgiArchivo.TxtArchivo.Text = Cl_FuncionesBD.GetEmpresaCampoString("StrRutaCopias")

        'HgiArchivo.TxtArchivo.Text += "\Copia_" & Cl_VariablesGlobales.BaseDatosSql & "_" & Now.Year & Now.Month & Now.Day & Now.Hour & Now.Minute & ".bak"
        'HgiArchivo.TxtArchivo.Text += "\Copia_" & Cl_VariablesGlobales.BaseDatosSql & "_" & Date.Now.Date & ".bak"
        'HgiArchivo.TxtArchivo.Text += "\Copia_" & Cl_VariablesGlobales.BaseDatosSql & "_" & Date.Now & ".bak"
        HgiArchivo.TxtArchivo.Text += "\Copia_" & Cl_VariablesGlobales.BaseDatosSql & "_" & Date.Now.Date & "_" & Cl_FuncionesFecha.Hora2(Date.Now) & Cl_FuncionesFecha.minuto2(Date.Now) & ".bak"

        'TxtRuta.Text = Cl_FuncionesBD.GetEmpresaCampoString("StrRutaCopias")
        'TxtRuta.Text += "\Copia_" & Cl_VariablesGlobales.BaseDatosSql & "_" & Now.Year & Now.Month & Now.Day & Now.Hour & Now.Minute & ".bak"
        Cl_FuncionesForms.CentrarForma(Me)
    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click


        FuncionesBd.HacerCopia(Me, Cl_VariablesGlobales.BaseDatosSql, HgiArchivo.TxtArchivo.Text, ChkReducirLog1.Checked, True)
        If ChkAuditoria.Checked Then
            FuncionesBd.HacerCopia(Me, Cl_VariablesGlobales.BaseDatosSql & "AU", HgiArchivo.TxtArchivo.Text & "AU", ChkReducirLog1.Checked, True)
        End If
        'If ChkReducirLog1.Checked Then
        '    FuncionesBd.ReducirLog1(Cl_VariablesGlobales.BaseDatosSql & "AU", 100, False)
        '    FuncionesBd.ReducirLog1(Cl_VariablesGlobales.BaseDatosSql, 100, True)
        'End If

    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCancelar.Click
        Me.Close()
    End Sub


End Class