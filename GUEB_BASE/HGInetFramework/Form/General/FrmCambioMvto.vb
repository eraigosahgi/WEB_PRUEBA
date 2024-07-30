Public Class FrmCambioMvto
    Dim StrMsg As String

    Private Sub Frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)
        TblTabla.Properties.Items.Clear()

        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1, 4
                TblTabla.Properties.Items.Add("Productos")
                TblTabla.Properties.Items.Add("Terceros")
                TblTabla.Properties.Items.Add("Transacciones Doc")
            Case 2
                TblTabla.Properties.Items.Add("Terceros")
                TblTabla.Properties.Items.Add("PlanContable")
                TblTabla.Properties.Items.Add("Comprobantes")
            Case 3
                TblTabla.Properties.Items.Add("Empleados")
            Case Else



        End Select
    End Sub


    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click

        Select Case TblTabla.EditValue
            Case "Comprobantes"
                ActualizaComprobantes()
            Case "Empleados"
                ActualizaEmpleados()
            Case "PlanContable"
                ActualizaCuentas()
            Case "Productos"
                ActualizaProductos()
            Case "Terceros"
                ActualizaTerceros()
            Case "Transacciones Doc"
                ActualizaTransaccionesDoc()

            Case Else

        End Select
    End Sub
    Private Sub ActualizaEmpleados()

        Dim Strsql As String
        Dim StrCondicion As String
        Dim StrCondicion1 As String

        Dim Cmd As New Cl_EjecutarSQL



        Try

            If Cl_FuncionesBD.GetEstadoAplicacion(True, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 1) = 1 Then
                Call Cl_Funciones.MensajePeriodoGuardado(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 1)
                Exit Sub
            End If

            If Cl_FuncionesBD.GetEstadoAplicacion(True, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 2) = 1 Then
                Call Cl_Funciones.MensajePeriodoGuardado(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 2)
                Exit Sub
            End If



            Cmd.ComenzarTransaccion()

            StrCondicion = "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Select Case RgHistorico.EditValue
                Case 0
                    StrCondicion += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    StrCondicion += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Case 1
                    StrCondicion += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Case 2
            End Select
            StrCondicion1 = "And StrEmpleado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf



            Strsql = "Select * From TblNovedadesP" & vbCrLf
            Strsql += StrCondicion
            Strsql += StrCondicion1
            'Cl_FuncionesForms.MensajedeInconsistencia(Strsql, "Empleado con datos, favor validar")


            StrCondicion1 = "And StrEmpleado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Strsql = "UPDATE TblNovedadesP" & vbCrLf
            Strsql += "SET StrEmpleado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += StrCondicion
            Strsql += StrCondicion1
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblNovedadesG" & vbCrLf
            Strsql += "SET StrEmpleado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrEmpleado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Strsql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Select Case RgHistorico.EditValue
                Case 0
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Case 1
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Case 2
            End Select
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblLiquidacion" & vbCrLf
            Strsql += "SET StrEmpleado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrEmpleado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Strsql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Select Case RgHistorico.EditValue
                Case 0
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Case 1
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Case 2

            End Select
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblPagosEmpleado" & vbCrLf
            Strsql += "SET StrEmpleado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrEmpleado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Strsql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Select Case RgHistorico.EditValue
                Case 0
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Case 1
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Case 2

            End Select
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblDeducciones" & vbCrLf
            Strsql += "SET StrEmpleado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrEmpleado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Strsql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Select Case RgHistorico.EditValue
                Case 0
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Case 1
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Case 2
            End Select
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblNetos" & vbCrLf
            Strsql += "SET StrEmpleado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrEmpleado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Strsql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Select Case RgHistorico.EditValue
                Case 0
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Case 1
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Case 2

            End Select
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblPrestamos" & vbCrLf
            Strsql += "SET StrEmpleado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrEmpleado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            'Strsql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Select Case RgHistorico.EditValue
                Case 0
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Case 1
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Case 2

            End Select
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblSaldosNom" & vbCrLf
            Strsql += "SET StrEmpleado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrEmpleado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Strsql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Select Case RgHistorico.EditValue
                Case 0
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Case 1
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Case 2

            End Select
            Cmd.EjecutarSqlTran(Strsql, True)



            Strsql = "UPDATE TblCesantiasAno" & vbCrLf
            Strsql += "SET StrEmpleado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrEmpleado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Select Case RgHistorico.EditValue
                Case 0
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf

                Case 1
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Case 2

            End Select
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblPrimaSem" & vbCrLf
            Strsql += "SET StrEmpleado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrEmpleado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Select Case RgHistorico.EditValue
                Case 0
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf

                Case 1
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Case 2

            End Select
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblVacaciones" & vbCrLf
            Strsql += "SET StrEmpleado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrEmpleado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            'Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)


            Strsql = "UPDATE TblVacacionesDet" & vbCrLf
            Strsql += "SET StrEmpleado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrEmpleado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            'Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblEmpleadosContratos" & vbCrLf
            Strsql += "SET StrEmpleado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrEmpleado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblEmpleadoProfesion" & vbCrLf
            Strsql += "SET StrEmpleado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrEmpleado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblEmpleadoEvaluacion" & vbCrLf
            Strsql += "SET StrEmpleado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrEmpleado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblTiempoLaborado" & vbCrLf
            Strsql += "SET StrEmpleado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrEmpleado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblTiempoLaboradoD" & vbCrLf
            Strsql += "SET StrEmpleado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrEmpleado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblTiempoLaboradoP" & vbCrLf
            Strsql += "SET StrEmpleado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrEmpleado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblTiempoLaboradoR" & vbCrLf
            Strsql += "SET StrEmpleado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrEmpleado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblSalarios" & vbCrLf
            Strsql += "SET StrEmpleado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrEmpleado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE  TblDotacionEmpleados" & vbCrLf
            Strsql += "SET StrEmpleado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrEmpleado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)


            If ChkEliminar.Checked Then
                Strsql = "Delete  From TblEmpleados " & vbCrLf
                Strsql += "WHERE StrIdEmpleado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
                Cmd.EjecutarSqlTran(Strsql, True)
            End If
            Cmd.FinalizarTransaccion()
            If Cmd.Fallo = False Then
                Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
            Else
                Cl_FuncionesForms.MensajeAdvertencia("Proceso no Realizado")
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try



    End Sub
    Private Sub ActualizaTerceros()

        Dim Strsql As String

        Dim Cmd As New Cl_EjecutarSQL



        Try

            Strsql = "select count(*) from TblDocumentos " & vbCrLf
            Strsql += "inner join TblFacturaE  FE" & vbCrLf
            Strsql += " on TblDocumentos.IntEmpresa = FE.IntEmpresa and TblDocumentos.IntTransaccion = FE.IntTransaccion and TblDocumentos.IntDocumento = FE.IntDocumento" & vbCrLf
            Strsql += "where TblDocumentos.StrTercero = '" & TblActual.TxtClave.Text & "'" & vbCrLf

            If Cl_VariablesGlobales.RetornaSql(Strsql) > 0 Then
                Cl_FuncionesForms.MensajeCritico("El tercero " & TblActual.TxtClave.Text & " tiene movimiento relacionado en facturación electrónica, no se puede realizar el cambio. ")
                Exit Sub
            End If

            If Cl_FuncionesBD.GetEstadoAplicacion(True, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 1) = 1 Then
                Call Cl_Funciones.MensajePeriodoGuardado(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 1)
                Exit Sub
            End If

            If Cl_FuncionesBD.GetEstadoAplicacion(True, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 2) = 1 Then
                Call Cl_Funciones.MensajePeriodoGuardado(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 2)
                Exit Sub
            End If
            Cmd.ComenzarTransaccion()


            Strsql = "UPDATE TblDocumentos " & vbCrLf
            Strsql += "SET Strtercero = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE Strtercero = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Strsql += "And TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Select Case RgHistorico.EditValue
                Case 0
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Case 1
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Case 2
            End Select

            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblDetalleDocumentos " & vbCrLf
            Strsql += "SET TblDetalleDocumentos.Strtercero = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "From TblDetalleDocumentos " & vbCrLf
            Strsql += "Inner Join TblDocumentos On TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa And TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion And TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
            Strsql += "WHERE TblDetalleDocumentos.Strtercero = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Strsql += "And TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Select Case RgHistorico.EditValue
                Case 0
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Case 1
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Case 2
            End Select
            Cmd.EjecutarSqlTran(Strsql, True)



            Strsql = "UPDATE TblDocPagos " & vbCrLf
            Strsql += "SET Strtercero = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE Strtercero = '" & TblActual.TxtClave.Text & "'" & vbCrLf

            Strsql += "And TblDocPagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Select Case RgHistorico.EditValue
                Case 0
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Case 1
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Case 2
            End Select
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblDetallePagos " & vbCrLf
            Strsql += "SET TblDetallePagos.Strtercero = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "From  TblDetallePagos " & vbCrLf
            Strsql += "Inner Join TblDocPagos On TblDetallePagos.IntEmpresa = TblDocPagos.IntEmpresa And TblDetallePagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo  And TblDetallePagos.IntRecibo = TblDocPagos.IntRecibo" & vbCrLf
            Strsql += "WHERE TblDetallePagos.Strtercero = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Strsql += "And TblDocPagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Select Case RgHistorico.EditValue
                Case 0
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Case 1
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Case 2
            End Select
            Cmd.EjecutarSqlTran(Strsql, True)




            Strsql = "UPDATE TblConDetalleDocumentos " & vbCrLf
            Strsql += "SET Strtercero = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "From TblConDetalleDocumentos " & vbCrLf
            Strsql += "Inner Join TblConDocumentos On TblConDetalleDocumentos.IntEmpresa = TblConDocumentos.IntEmpresa And TblConDetalleDocumentos.StrComprobante = TblConDocumentos.StrComprobante And TblConDetalleDocumentos.IntDocumento = TblConDocumentos.IntDocumento" & vbCrLf
            Strsql += "WHERE Strtercero = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Strsql += "And TblConDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Select Case RgHistorico.EditValue
                Case 0
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Case 1
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Case 2
            End Select
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblDetalleDocumentosGastos " & vbCrLf
            Strsql += "SET TblDetalleDocumentosGastos.Strtercero = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "From TblDetalleDocumentosGastos " & vbCrLf
            Strsql += "Inner Join TblDocumentos On TblDetalleDocumentosGastos.IntEmpresa = TblDocumentos.IntEmpresa And TblDetalleDocumentosGastos.IntTransaccion = TblDocumentos.IntTransaccion And TblDetalleDocumentosGastos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
            Strsql += "WHERE TblDetalleDocumentosGastos.Strtercero = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Strsql += "And TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Select Case RgHistorico.EditValue
                Case 0
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Case 1
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Case 2
            End Select
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblFacturaSerie " & vbCrLf
            Strsql += "SET Strtercero = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE Strtercero = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblProductos " & vbCrLf
            Strsql += "SET StrProveedor = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrProveedor = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE Tblterceros " & vbCrLf
            Strsql += "SET StrRepresentante = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrRepresentante = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblProductosTercero" & vbCrLf
            Strsql += "SET StrTercero = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrTercero = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblReferencias" & vbCrLf
            Strsql += "SET StrProveedor = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrProveedor = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblEventos" & vbCrLf
            Strsql += "SET StrTercero = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrTercero = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblCitas" & vbCrLf
            Strsql += "SET StrTercero = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrTercero = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblGestionDocumentos" & vbCrLf
            Strsql += "SET StrTercero = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrTercero = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblPromocion" & vbCrLf
            Strsql += "SET StrTercero = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrTercero = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblCorreosBloqueados" & vbCrLf
            Strsql += "SET StrTercero = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrTercero = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblCorreosEnviados" & vbCrLf
            Strsql += "SET StrTercero = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrTercero = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblCorreosEnvio" & vbCrLf
            Strsql += "SET StrTercero = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrTercero = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblSMSEnviados" & vbCrLf
            Strsql += "SET StrTercero = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrTercero = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblSmsEnvio" & vbCrLf
            Strsql += "SET StrTercero = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrTercero = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblLocales" & vbCrLf
            Strsql += "SET StrPropietario = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrPropietario = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblLocales" & vbCrLf
            Strsql += "SET StrArrendatario = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrArrendatario = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblLocales" & vbCrLf
            Strsql += "SET StrAdministrador = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrAdministrador = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblLocales" & vbCrLf
            Strsql += "SET StrRepresentante = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrRepresentante = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblLocales" & vbCrLf
            Strsql += "SET StrDelegado = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrDelegado = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            If ChkEliminar.Checked Then
                Strsql = "Delete  From TblTerceros " & vbCrLf
                Strsql += "WHERE StrIdtercero = '" & TblActual.TxtClave.Text & "'" & vbCrLf
                Cmd.EjecutarSqlTran(Strsql, True)
            End If
            Cmd.FinalizarTransaccion()
            If Cmd.Fallo = False Then
                Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
            Else
                Cl_FuncionesForms.MensajeAdvertencia("Proceso no Realizado")
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try



    End Sub
    Private Sub ActualizaProductos()

        Dim Strsql As String
        Dim StrMsg As String
        Dim Cmd As New Cl_EjecutarSQL
        Try

            Strsql = "select IntTransaccion,IntDocumento" & vbCrLf
            Strsql += "from tblDetalledocumentos" & vbCrLf
            Strsql += "where strproducto = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "And IntTransaccion <> '0'" & vbCrLf
            Strsql += "or strproducto = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Strsql += "Group by IntTransaccion,IntDocumento" & vbCrLf
            Strsql += "having COUNT(StrProducto) > 1" & vbCrLf

            StrMsg = "Las Siguientes Documentos Contienen los dos productos y Causaria productos duplicados" & vbCrLf
            StrMsg += "Por Favor Hacer los cambios necesarios y Repetir el proceso" & vbCrLf
            'If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, StrMsg) = False Then
            '    'Exit Sub
            'End If
            Strsql = "select count(*) from TblDetalleDocumentos detalle" & vbCrLf
            Strsql += "inner join TblFacturaE  FE" & vbCrLf
            Strsql += " On detalle.IntEmpresa = FE.IntEmpresa And detalle.IntTransaccion = FE.IntTransaccion And detalle.IntDocumento = FE.IntDocumento" & vbCrLf
            Strsql += "where strproducto = '" & TblActual.TxtClave.Text & "'" & vbCrLf

            If Cl_VariablesGlobales.RetornaSql(Strsql) > 0 Then
                Cl_FuncionesForms.MensajeCritico("El produto " & TblActual.TxtClave.Text & " tiene movimiento relacionado en facturación electrónica, no se puede realizar el cambio. ")
                Exit Sub
            End If

            If Cl_FuncionesBD.GetEstadoAplicacion(True, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 1) = 1 Then
                Call Cl_Funciones.MensajePeriodoGuardado(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 1)
                Exit Sub
            End If

            Cmd.ComenzarTransaccion()




            Strsql = "UPDATE TblDetalleDocumentos " & vbCrLf
			Strsql += "SET StrProducto = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf

			If TblLoteActual.Visible Then
				Strsql += ",StrLote = '" & TblCambiaLotePor.TxtClave.Text & "'" & vbCrLf
			End If

            Strsql += "From TblDetalleDocumentos " & vbCrLf
            Strsql += "Inner Join TblDocumentos On TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa And TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion And TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
			Strsql += "Where StrProducto = '" & TblActual.TxtClave.Text & "'" & vbCrLf

			If TblLoteActual.Visible Then
				Strsql += "And StrLote = '" & TblLoteActual.TxtClave.Text & "'" & vbCrLf
			End If

            Strsql += "And TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Select Case RgHistorico.EditValue
                Case 0
                    Strsql += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strsql += "And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Case 1
                    Strsql += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Case 2

            End Select


            Cmd.EjecutarSqlTran(Strsql, True)



            Strsql = "UPDATE TblFacturaSerie " & vbCrLf
            Strsql += "SET StrProducto = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE StrProducto = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)
            If ChkEliminar.Checked Then
                Strsql = "Delete  From TblProductos " & vbCrLf
                Strsql += "WHERE StrIdProducto = '" & TblActual.TxtClave.Text & "'" & vbCrLf
                Cmd.EjecutarSqlTran(Strsql, True)
            End If

            Cmd.FinalizarTransaccion()
            If Cmd.Fallo = False Then
                Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
            Else
                Cl_FuncionesForms.MensajeAdvertencia("Proceso no Realizado")
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub ActualizaProductosDet()

        Dim Strsql1 As String
        Dim Cmd1 As New Cl_EjecutarSQL(1)
        Dim Lector1 As New DataTable
        Dim StrActual As String
        Dim StrCambiarPor As String

        Try


            Strsql1 = "select TblProductos.StrIdProducto as Producto" & vbCrLf
            Strsql1 += ",TblProductos.StrAuxiliar as Producto1" & vbCrLf
            Strsql1 += "from TblProductos" & vbCrLf
            Strsql1 += "inner join TblProductos as tblprodB on TblProductos.Strauxiliar = TblProdb.StrIdProducto" & vbCrLf
            Strsql1 += "Where TblProductos.StrIdProducto <> tblproductos.Strauxiliar" & vbCrLf

            Cmd1 = New Cl_EjecutarSQL(1)
            Lector1 = New DataTable
            Lector1 = Cmd1.SelectSqlDataSet(Strsql1, "TB1").Tables(0)
            Dim J As Integer
            J = 0
            For J = 0 To Lector1.Rows.Count - 1
                StrActual = Lector1.Rows(J)("Producto1")
                StrCambiarPor = Lector1.Rows(J)("Producto")

                Dim Strsql As String
                Dim StrMsg As String
                Dim Cmd As New Cl_EjecutarSQL

                Strsql = "select IntTransaccion,IntDocumento" & vbCrLf
                Strsql += ",'" & StrActual & "' as Actual " & vbCrLf
                Strsql += ",'" & StrCambiarPor & "' as Cambiarpor " & vbCrLf
                Strsql += "from tblDetalledocumentos" & vbCrLf
                Strsql += "where strproducto = '" & StrCambiarPor & "'" & vbCrLf
                Strsql += "And IntTransaccion <> '0'" & vbCrLf
                Strsql += "or strproducto = '" & StrActual & "'" & vbCrLf
                Strsql += "Group by IntTransaccion,IntDocumento" & vbCrLf
                Strsql += "having COUNT(StrProducto) > 1" & vbCrLf

                StrMsg = "Las Siguientes Documentos Contienen los dos productos y Causaria productos duplicados" & vbCrLf
                StrMsg += "Por Favor Hacer los cambios necesarios y Repetir el proceso" & vbCrLf
                'If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, StrMsg) = False Then
                'Strsql = Strsql
                'Else


                If Cl_FuncionesBD.GetEstadoAplicacion(True, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 1) = 1 Then
                    Call Cl_Funciones.MensajePeriodoGuardado(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 1)
                    Exit Sub
                End If

                Cmd.ComenzarTransaccion()




                Strsql = "UPDATE TblDetalleDocumentos " & vbCrLf
                Strsql += "SET StrProducto = '" & StrCambiarPor & "'" & vbCrLf
                Strsql += "From TblDetalleDocumentos " & vbCrLf
                Strsql += "Inner Join TblDocumentos On TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa And TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion And TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
                Strsql += "Where StrProducto = '" & StrActual & "'" & vbCrLf
                Strsql += "And TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Select Case RgHistorico.EditValue
                    Case 0
                        Strsql += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                        Strsql += "And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                    Case 1
                        Strsql += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Case 2


                End Select

                Cmd.EjecutarSqlTran(Strsql, True)



                Strsql = "UPDATE TblFacturaSerie " & vbCrLf
                Strsql += "SET StrProducto = '" & StrCambiarPor & "'" & vbCrLf
                Strsql += "WHERE StrProducto = '" & StrActual & "'" & vbCrLf
                Cmd.EjecutarSqlTran(Strsql, True)
                'Cmd.FinalizarTransaccion()
                If ChkEliminar.Checked Then
                    Strsql = "Delete  From TblProductos " & vbCrLf
                    Strsql += "WHERE StrIdProducto = '" & StrActual & "'" & vbCrLf
                    Cmd.EjecutarSqlTran(Strsql, True)
                End If

                Cmd.FinalizarTransaccion()
                If Cmd.Fallo = False Then
                    'Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
                Else
                    Cl_FuncionesForms.MensajeAdvertencia("Proceso no Realizado")
                End If

                'End If


            Next J
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")

        Catch ex As Exception

        End Try









    End Sub

    Private Sub ActualizaCuentas()
        Dim Strsql As String
        Dim Cmd As New Cl_EjecutarSQL
        Dim Mensaje As String = ""

        Try
            If Cl_FuncionesBD.ValidaCuentaNivel(TblCambiaPor.TxtClave.Text, True, Mensaje, False, False) = False Then
                Exit Sub
            End If

            If Cl_FuncionesBD.GetEstadoAplicacion(True, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 1) = 1 Then
                Call Cl_Funciones.MensajePeriodoGuardado(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 1)
                Exit Sub
            End If

            If Cl_FuncionesBD.GetEstadoAplicacion(True, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 2) = 1 Then
                Call Cl_Funciones.MensajePeriodoGuardado(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 2)
                Exit Sub
            End If
            Cmd.ComenzarTransaccion()


            Strsql = "UPDATE TblConDetalleDocumentos " & vbCrLf
            If Cl_VariablesGlobales.ModoActual = 1 Then
                Strsql += "SET StrCuentaNIIF = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Else
                Strsql += "SET StrCuentaPCGA = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            End If

            Strsql += "From TblConDetalleDocumentos " & vbCrLf
            Strsql += "Inner Join TblConDocumentos On TblConDetalleDocumentos.IntEmpresa = TblConDocumentos.IntEmpresa And TblConDetalleDocumentos.StrComprobante = TblConDocumentos.StrComprobante And TblConDetalleDocumentos.IntDocumento = TblConDocumentos.IntDocumento" & vbCrLf


            Strsql += "Where TblConDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Select Case RgHistorico.EditValue
                Case 0
                    Strsql += "And TblConDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strsql += "And TblConDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Case 1
                    Strsql += "And TblConDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Case 2

            End Select
            If Cl_VariablesGlobales.ModoActual = 1 Then
                Strsql += "And StrCuentaNIIF = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Else
                Strsql += "And StrCuentaPCGA = '" & TblActual.TxtClave.Text & "'" & vbCrLf

            End If
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblDetalleDocumentosGastos " & vbCrLf
            If Cl_VariablesGlobales.ModoActual = 1 Then
                Strsql += "SET StrCuentaNIIF = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Else
                Strsql += "SET StrCuentaPCGA = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            End If

            Strsql += "From TblDetalleDocumentosGastos " & vbCrLf
            Strsql += "Inner Join TblDocumentos On TblDetalleDocumentosGastos.IntEmpresa = TblDocumentos.IntEmpresa And TblDetalleDocumentosGastos.IntTransaccion = TblDocumentos.IntTransaccion And TblDetalleDocumentosGastos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
            Strsql += "Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Select Case RgHistorico.EditValue
                Case 0
                    Strsql += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strsql += "And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Case 1
                    Strsql += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Case 2

            End Select
            If Cl_VariablesGlobales.ModoActual = 1 Then
                Strsql += "And StrCuentaNIIF = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Else
                Strsql += "And StrCuentaPCGA = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            End If
            Cmd.EjecutarSqlTran(Strsql, True)


            Strsql = "UPDATE TblDetallePagos" & vbCrLf
            If Cl_VariablesGlobales.ModoActual = 1 Then
                Strsql += "SET StrCuentaNIIF = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Else
                Strsql += "SET StrCuentaPCGA = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            End If

            Strsql += "From TblDetallePagos" & vbCrLf
            Strsql += "Inner Join TblDocPagos On TblDetallePagos.IntEmpresa = TblDocPagos.IntEmpresa And TblDetallePagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo And TblDetallePagos.IntRecibo = TblDocPagos.IntRecibo" & vbCrLf
            Strsql += "Where TblDocPagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Select Case RgHistorico.EditValue
                Case 0
                    Strsql += "And TblDocPagos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strsql += "And TblDocPagos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Case 1
                    Strsql += "And TblDocPagos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Case 2

            End Select
            If Cl_VariablesGlobales.ModoActual = 1 Then
                Strsql += "And StrCuentaNIIF = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Else
                Strsql += "And StrCuentaPCGA = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            End If
            Cmd.EjecutarSqlTran(Strsql, True)



            If ChkEliminar.Checked Then
                Strsql = "Delete  From " & Cl_VariablesGlobales.PlanContable & vbCrLf
                Strsql += "WHERE StrIdCuenta = '" & TblActual.TxtClave.Text & "'" & vbCrLf
                Cmd.EjecutarSqlTran(Strsql, True)
            End If

            Cmd.FinalizarTransaccion()
            If Cmd.Fallo = False Then
                Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
            Else
                Cl_FuncionesForms.MensajeAdvertencia("Proceso no Realizado")
            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try



    End Sub
    Private Sub ActualizaComprobantes()
        Dim Strsql As String
        Dim Cmd As New Cl_EjecutarSQL
        Try



            If Cl_FuncionesBD.GetEstadoAplicacion(True, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 2) = 1 Then
                Call Cl_Funciones.MensajePeriodoGuardado(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 2)
                Exit Sub
            End If
            Cmd.ComenzarTransaccion()


            Strsql = "UPDATE TblConDocumentos " & vbCrLf
            Strsql += "SET StrComprobante = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "From TblConDocumentos " & vbCrLf
            Strsql += "WHERE StrComprobante = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Strsql += "And TblConDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Select Case RgHistorico.EditValue
                Case 0
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Case 1
                    Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Case 2
            End Select
            Cmd.EjecutarSqlTran(Strsql, True)


            If ChkEliminar.Checked Then
                Strsql = "Delete  From TblComprobantes " & vbCrLf
                Strsql += "WHERE StrIdComprobante = '" & TblActual.TxtClave.Text & "'" & vbCrLf
                Strsql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Cmd.EjecutarSqlTran(Strsql, True)
            End If

            Cmd.FinalizarTransaccion()
            If Cmd.Fallo = False Then
                Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
            Else
                Cl_FuncionesForms.MensajeAdvertencia("Proceso no Realizado")
            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try



    End Sub
    Private Sub ActualizaTransaccionesDoc()
        Dim Strsql As String
        Dim Cmd As New Cl_EjecutarSQL


        Try

            If Cl_FuncionesBD.GetEstadoAplicacion(True, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 2) = 1 Then
                Call Cl_Funciones.MensajePeriodoGuardado(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 2)
                Exit Sub
            End If
            Cmd.ComenzarTransaccion()


            Strsql = "UPDATE TblDocumentos " & vbCrLf
            Strsql += "SET IntTransaccion = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "From TblDocumentos " & vbCrLf
            Strsql += "WHERE IntTransaccion = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Strsql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblDocumentos " & vbCrLf
            Strsql += "SET IntTranAux = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "From TblDocumentos " & vbCrLf
            Strsql += "WHERE IntTranAux = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Strsql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            Strsql = "UPDATE TblDocumentosGestion " & vbCrLf
            Strsql += "SET IntTransaccion = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE IntTransaccion = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Strsql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

			Strsql = "UPDATE TblFacturaE " & vbCrLf
            Strsql += "SET IntTransaccion = '" & TblCambiaPor.TxtClave.Text & "'" & vbCrLf
            Strsql += "WHERE IntTransaccion = '" & TblActual.TxtClave.Text & "'" & vbCrLf
            Strsql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Cmd.EjecutarSqlTran(Strsql, True)

            If ChkEliminar.Checked Then
                Strsql = "Delete  From TblTransacciones " & vbCrLf
                Strsql += "WHERE StrIdTransaccion = '" & TblActual.TxtClave.Text & "'" & vbCrLf
                Strsql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Cmd.EjecutarSqlTran(Strsql, True)
            End If
            Cmd.FinalizarTransaccion()
            If Cmd.Fallo = False Then
                Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")
            Else
                Cl_FuncionesForms.MensajeAdvertencia("Proceso no Realizado")
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub TblTabla1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblTabla.SelectedIndexChanged
		RgHistorico.Enabled = True
		LblLote.Visible = False
		TblLoteActual.Visible = False
		TblCambiaLotePor.Visible = False

        Select Case TblTabla.EditValue
            Case "Comprobantes"
                TblCambiaPor.Tabla = "TblComprobantes"
            Case "Empleados"
                TblCambiaPor.Tabla = "TblEmpleados"
            Case "PlanContable"
                TblCambiaPor.Tabla = "TblPlanContable"
            Case "Productos"
				TblCambiaPor.Tabla = "TblProductos"
				If Cl_FuncionesBD.GetEmpresaCampoByte("IntInventarioLote") Then
					LblLote.Visible = True
					TblLoteActual.Visible = True
					TblCambiaLotePor.Visible = True
				End If

            Case "Terceros"
                TblCambiaPor.Tabla = "TblTerceros"
            Case "Transacciones Doc"
                RgHistorico.Enabled = False
                RgHistorico.EditValue = 2
                TblCambiaPor.Tabla = "TblTransaccionesDoc"
            Case Else

        End Select
        TblActual.TxtClave.Text = ""
        TblCambiaPor.TxtClave.Text = ""

        TblActual.Tabla = TblCambiaPor.Tabla
        TblActual.Focus()
    End Sub

    Private Sub PanelPpal_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles PanelPpal.Paint

    End Sub
End Class