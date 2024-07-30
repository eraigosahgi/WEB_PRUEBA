Imports FworkHgi
Public Class FrmNuevaCompania

    Private Sub FrmNuevaCompania_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
    End Sub
    
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAtras.Click
        Dim objfr As New FrmInicio
        objfr.Show()
        Me.Close()
    End Sub

    Private Sub BtnSiguiente_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnSiguiente.Click
        'Verificar que los campos obligatorios esten digitados
        If Cl_FuncionesTexto.EstallenoCampo(TxtCompania.Text) Then
            If Cl_FuncionesTexto.EstallenoCampo(HgiTextid.Text) Then
                'HgiTextRUC.Text = Cl_FuncionesTexto.Encripta(RTrim(HgiTextid.Text))
                'Cl_FuncionesForms.MensajeError(HgiTextRUC.Text)
                If Cl_FuncionesTexto.EstallenoCampo(TxtLicencia.Text) Then
                    If Cl_FuncionesTexto.EstallenoCampo(HgiTextRUC.Text) Then
                        'Verificar que el cÓdigo no exista
                        Dim cmd As New Cl_EjecutarSQL()
                        Dim sql As String = ""
                        sql += "Select StrIdCompania from Tblcompanias" & vbCrLf
                        sql += "Where StrIdCompania =" & TxtCompania.Text
                        If cmd.SelectSqlOLDBInt(sql) = 0 Then
                            sql = "Select StrNitCompania from Tblcompanias" & vbCrLf
                            sql += "Where StrNitCompania =" & HgiTextid.Text
                            If cmd.SelectSqlOLDBInt(sql) = 0 Then
                                sql = "Insert into TblCompanias" & vbCrLf
                                sql += "(StrIdCompania,IntCodLicencia,StrNit,StrCompania,StrDireccion,StrTelefono,IntActiva)" & vbCrLf
                                sql += "values(" & vbCrLf
                                sql += TxtCompania.Text & "," & vbCrLf
                                sql += TxtLicencia.Text & "," & vbCrLf
                                sql += "'" & HgiTextid.Text & "'," & vbCrLf
                                sql += "'" & HgiTextNombre.Text & "'," & vbCrLf
                                sql += "'" & HgiTextDireccion.Text & "'," & vbCrLf
                                sql += "'" & HgiTextTelefono.Text & "',1)" & vbCrLf
                                Dim result As String = ""
                                result = cmd.EjecutarSqlOldb(sql)
                                sql = "Update tblruc set strruc='" & HgiTextRUC.Text & "'"
                                cmd.EjecutarSqlOldb(sql)
                                If result = "OK" Then
                                    Dim objfr As New FrmRegistrarProgramas
                                    Dim frmprogramas As New FrmRegistrarProgramas
                                    Cl_VariablesGlobalesRegistro.IdCompania = CInt(TxtCompania.Text)
                                    FrmRegistrarProgramas.Show()
                                    Me.Close()
                                Else
                                    Cl_FuncionesForms.MensajeError(result)
                                End If
                            Else
                                Cl_FuncionesForms.MensajeCritico("El Nit/CC ya esta registrado en otra compañia, ingrese una nueva identificación")
                                HgiTextid.Focus()
                            End If
                        Else
                            Cl_FuncionesForms.MensajeCritico("Compañia ya existe")
                            TxtCompania.Focus()
                        End If
                    Else
                        Cl_FuncionesForms.MensajeCritico("El campo RUC es Obligatorio")
                        HgiTextRUC.Focus()
                    End If
                Else
                    Cl_FuncionesForms.MensajeCritico("El campo Licencia es Obligatorio")
                    HgiTextNombre.Focus()
                End If
            Else
                Cl_FuncionesForms.MensajeCritico("El campo Nit/CC es Obligatorio")
                HgiTextid.Focus()
            End If
        Else
            Cl_FuncionesForms.MensajeCritico("El Código de la Compañia es Obligatorio")
            TxtCompania.Focus()
        End If
    End Sub
    
    Private Sub BtnSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnSalir.Click
        Dim objfr As New FrmInicio
        objfr.Show()
        Me.Close()
    End Sub
End Class