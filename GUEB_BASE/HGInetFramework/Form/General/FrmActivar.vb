Imports FworkHgi
Public Class FrmActivar
	Private Sub Iniciar(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

		Cl_FuncionesForms.CentrarForma(Me)

		TblFormato.TxtClave.Focus()

	End Sub


    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
        Dim Strsql As String = ""
        Try
            If Panel.TabPages(0).CanFocus = True Then
                Strsql = "Update TblConDocumentos" & vbCrLf
                Strsql += "set Impresiones = 0" & vbCrLf
                Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Strsql += "And StrComprobante = '" & TblComprobantes.TxtClave.Text & "'" & vbCrLf
                Strsql += "And IntDocumento >= " & TxtDocumentoI.Text & vbCrLf
                Strsql += "And IntDocumento <= " & TxtDocumentoF.Text & vbCrLf
            Else

                Strsql += "Update TblMMDatosEnca" & vbCrLf
                Strsql += "Set IntEstado=0" & vbCrLf
                Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Strsql += "And StrFormato = '" & TblFormato.TxtClave.Text & "'" & vbCrLf
            End If

            If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then
                If Panel.TabPages(0).CanFocus = True Then
                    Cl_FuncionesForms.MensajeSatisfactorio("Documento Activado")
                Else
                    Cl_FuncionesForms.MensajeSatisfactorio("Formato Activado")
                End If

            End If
        Catch ex As Exception

        End Try

    End Sub


End Class