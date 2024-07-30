Imports FworkHgi
Public Class FrmActivarDocumentos
    Private Sub Iniciar(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Cl_FuncionesForms.CentrarForma(Me)
        TblTransaccion.TxtClave.Focus()

    End Sub


    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
        Dim Strsql As String = ""

        If Panel.TabPages(0).CanFocus = True Then
            'Select Case RgrTipoDoc.EditValue
            '    Case 1, 3
            '        Strsql = "Update TblDocumentos" & vbCrLf
            '        Strsql += "set Impresiones = 0" & vbCrLf
            '        Strsql += ", IntActivacion = IntActivacion+1" & vbCrLf
            '        Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            '        Strsql += "And IntTransaccion = '" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
            '        Strsql += "And IntDocumento >= " & TxtDocumentoI.Text & vbCrLf
            '        Strsql += "And IntDocumento <= " & TxtDocumentoF.Text & vbCrLf
            '    Case 2
            '        Strsql = "Update TblDocPagos" & vbCrLf
            '        Strsql += "set Impresiones = 0" & vbCrLf
            '        Strsql += ", IntActivacion = IntActivacion+1" & vbCrLf
            '        Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            '        Strsql += "And IntTipoRecibo = '" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
            '        Strsql += "And IntRecibo >= " & TxtDocumentoI.Text & vbCrLf
            '        Strsql += "And IntRecibo <= " & TxtDocumentoF.Text & vbCrLf


            'End Select

			'620848 - Se cambia para que sea usada la funcion desde otros aplicativos
            If Cl_FuncionesBD.ActivarDocumento(RgrTipoDoc.EditValue,TblTransaccion.TxtClave.Text, TxtDocumentoI.Text, TxtDocumentoF.Text) = "OK" Then
                Cl_FuncionesForms.MensajeSatisfactorio("Documento Activado")
            End If
        End If

        If Panel.TabPages(1).CanFocus = True Then
            Strsql = "Update TblCambioTurno" & vbCrLf
            Strsql += "Set IntCerrado=0 " & vbCrLf
            Strsql += "Where IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And DatFecha ='" & DatFecha.EditValue & "'" & vbCrLf
            Strsql += "And IntTurno =" & CInt(TblTurno.TxtClave.EditValue) & vbCrLf
            Strsql += "And StrCaja ='" & TblCaja.TxtClave.Text & "'" & vbCrLf

            If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then
                Cl_FuncionesForms.MensajeSatisfactorio("Turno Activado")
            End If
        End If


    End Sub

    Private Sub TxtDocumentoI_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtDocumentoI.EditValueChanged

    End Sub

    Private Sub TxtDocumentoI_TeclaEnter(ByVal Sender As Object) Handles TxtDocumentoI.TeclaEnter
        TxtDocumentoF.Text = TxtDocumentoI.Text
        TxtDocumentoF.SelectAll()
    End Sub
End Class