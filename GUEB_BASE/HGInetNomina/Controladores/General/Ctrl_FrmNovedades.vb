Imports FworkHgi
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.Data
Imports DevExpress.XtraGrid

Public Class Ctrl_FrmNovedades
    Private forma As FrmNovedades
	Private cmd As Cl_EjecutarSQL
	Private cmdTurno As Cl_EjecutarSQL

    Public Sub New(ByVal form As FrmNovedades)
        forma = form
		cmd = New Cl_EjecutarSQL()
		cmdTurno = New Cl_EjecutarSQL()
    End Sub

    Public Sub LeerDetalle(ByVal Foco As Boolean)
        forma.HgiGrid1.SoloLectura = False
        If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, False) = False Then
            forma.HgiGrid1.SoloLectura = True
        End If

        Try
            Dim StrSql As String
            Dim MuestraFecha As Byte
            StrSql = "Select IntEmpresa as Empresa" & vbCrLf
            StrSql += ",IntAno as Ano" & vbCrLf
            StrSql += ",IntPeriodo as Periodo" & vbCrLf
            StrSql += ",Strconcepto as Concepto" & vbCrLf
			StrSql += ",StrEmpleado Empleado" & vbCrLf
            StrSql += ",IntContrato Contrato" & vbCrLf
            StrSql += ",IntDocumento as Dcto" & vbCrLf
            StrSql += ",DatFecha as Fecha" & vbCrLf
            StrSql += ",StrSucursal as Sucursal" & vbCrLf
            StrSql += ",StrCCosto as CCosto" & vbCrLf
            StrSql += ",StrSubCCosto as SubCCosto" & vbCrLf
            StrSql += ",intHoras as Cantidad" & vbCrLf
            StrSql += ",intValor as Valor" & vbCrLf
            StrSql += ",DatFechaInicial as FechaInicial" & vbCrLf
            StrSql += ",DatFechaFinal as FechaFinal" & vbCrLf
            StrSql += ",StrObservaciones as Observacion" & vbCrLf
            StrSql += ",intHorasW as HorasW" & vbCrLf
            'StrSql = StrSql & ",IntCuota as Cuota"
            'StrSql = StrSql & ",IntBase as Base"
            StrSql += ",intAcu as Acu" & vbCrLf
            
            StrSql += ",IntOrigen  as Sistema" & vbCrLf
            StrSql += ",IntProceso as Proceso" & vbCrLf
            'se valida si esta activo las novedad del periodo para consultar la columna
            If forma.OptPeriodo.Checked = True Then
                StrSql += ",IntNomina as Nomina" & vbCrLf
            End If
            If forma.OptGeneral.Checked = True Then
                StrSql += "From TblNovedadesG" & vbCrLf
                StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                'StrSql += "Where IntAno = IntAno" & vbCrLf

            Else
                MuestraFecha = Cl_FuncionesBD.GetEmpresaCampoByte("IntLiqPorFecha")
                StrSql += "From TblNovedadesP " & vbCrLf
                StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrSql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                StrSql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                If forma.ChkSoloFecha.Checked Then
                    StrSql += "And DatFecha = '" & forma.DatFecha.EditValue & "'" & vbCrLf

                End If

            End If
            forma.LblFecha.Visible = MuestraFecha
            forma.DatFecha.Visible = MuestraFecha
            forma.ChkSoloFecha.Visible = MuestraFecha

            Select Case forma.PTipo
                Case 1
                    StrSql += "And StrEmpleado = '" & forma.TblPpal.TxtClave.Text & "'" & vbCrLf
                Case 2
                    StrSql += "And StrConcepto = '" & forma.TblPpal.TxtClave.Text & "'" & vbCrLf
                Case Else

            End Select



            forma.HgiGrid1.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            cmd.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            cmd.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
            cmd.ds.Tables("TB1").Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
			cmd.ds.Tables("TB1").Columns("Fecha").DefaultValue = forma.DatFecha.EditValue
			cmd.ds.Tables("TB1").Columns("Proceso").DefaultValue = 0
            Select Case forma.PTipo
                Case 1
                    cmd.ds.Tables("TB1").Columns("Empleado").DefaultValue = forma.TblPpal.TxtClave.Text
                Case 2
                    cmd.ds.Tables("TB1").Columns("Concepto").DefaultValue = forma.TblPpal.TxtClave.Text
                Case Else
            End Select

            Select Case forma.PTipo
                Case 1
                    cmd.ds.Tables("TB1").Columns("Contrato").DefaultValue = Cl_FuncionesBD.GetEmpleadoCampoInteger(forma.TblPpal.TxtClave.Text, "IntContratoActual")
                    cmd.ds.Tables("TB1").Columns("Sucursal").DefaultValue = Cl_FuncionesBD.GetEmpleadoCampoString(forma.TblPpal.TxtClave.Text, "StrSucursal")
                    cmd.ds.Tables("TB1").Columns("CCosto").DefaultValue = Cl_FuncionesBD.GetEmpleadoCampoString(forma.TblPpal.TxtClave.Text, "StrCCosto")
                    cmd.ds.Tables("TB1").Columns("SubCCosto").DefaultValue = Cl_FuncionesBD.GetEmpleadoCampoString(forma.TblPpal.TxtClave.Text, "StrSubCCosto")
                Case 2
                    cmd.ds.Tables("TB1").Columns("Sucursal").DefaultValue = 0
                    cmd.ds.Tables("TB1").Columns("CCosto").DefaultValue = 0
					cmd.ds.Tables("TB1").Columns("SubCCosto").DefaultValue = 0
            End Select

            cmd.ds.Tables("TB1").Columns("Dcto").DefaultValue = 0
            cmd.ds.Tables("TB1").Columns("Cantidad").DefaultValue = 0
            cmd.ds.Tables("TB1").Columns("Valor").DefaultValue = 0
            cmd.ds.Tables("TB1").Columns("Acu").DefaultValue = 0
            cmd.ds.Tables("TB1").Columns("Sistema").DefaultValue = 0
            cmd.ds.Tables("TB1").Columns("Nomina").DefaultValue = 1

            forma.HgiGrid1.GridView1.Columns("Empresa").Visible = False
            forma.HgiGrid1.GridView1.Columns("Ano").Visible = False
			forma.HgiGrid1.GridView1.Columns("Periodo").Visible = False
			forma.HgiGrid1.GridView1.Columns("Proceso").Visible = False
            forma.HgiGrid1.GridView1.Columns("Fecha").Visible = MuestraFecha
            Select Case forma.PTipo
                Case 1
                    forma.HgiGrid1.GridView1.Columns("Empleado").Visible = False
                    'se valida si vacaciones en nomina esta activo para inactivar el campo
                    If Cl_VariablesGlobales.VacacionesEnNomina = 1 Then
                        forma.HgiGrid1.GridView1.Columns("Nomina").Visible = False
                    End If
                Case 2
                    forma.HgiGrid1.GridView1.Columns("Concepto").Visible = False
                Case Else
            End Select

			forma.HgiGrid1.GridView1.Columns("Empleado").Tag = "TblEmpleados"
            forma.HgiGrid1.GridView1.Columns("Concepto").Tag = "TblConceptosNom"
            forma.HgiGrid1.GridView1.Columns("Sucursal").Tag = "TblSucursales"
            forma.HgiGrid1.GridView1.Columns("CCosto").Tag = "TblCCosto"
            forma.HgiGrid1.GridView1.Columns("SubCCosto").Tag = "TblSubCCosto"
            forma.HgiGrid1.Formatogrid(False)
            forma.HgiGrid1.PonerFormatoColumna("Cantidad", Cl_VariablesGlobales.RepFormatoCantidad)
            forma.HgiGrid1.PonerFormatoColumna("Valor", Cl_VariablesGlobales.RePFormatoValorTot)


			forma.HgiGrid1.AltoAnchoGrid(forma.PanelPPal.Width - 30, forma.PanelPPal.Width - 30, 9)
			forma.TabGeneral.Width = forma.PanelPPal.Width
            Select Case forma.PTipo
                Case 1
                    forma.HgiGrid1.GridView1.FocusedColumn = forma.HgiGrid1.GridView1.Columns("Concepto")
                Case 2, 3
                    forma.HgiGrid1.GridView1.FocusedColumn = forma.HgiGrid1.GridView1.Columns("Empleado")
                Case Else
            End Select


            If Foco = True Then
                forma.HgiGrid1.Focus()
            End If

            forma.CmdGenerar.Visible = False
            If forma.OptGeneral.Checked = True Then
                If forma.PTipo = 3 Then
                    forma.CmdGenerar.Visible = True

                End If


            End If



        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


	End Sub
	Public Sub LeerDetalleTurno(ByVal Foco As Boolean)
		forma.HgiGrid1.SoloLectura = False
        If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, False) = False Then
            forma.HgiGrid1.SoloLectura = True
        End If

		Try
			Dim StrSql As String
			Dim MuestraFecha As Byte

			StrSql = "Select IntEmpresa as Empresa" & vbCrLf
			StrSql += ",IntAno as Ano" & vbCrLf
			StrSql += ",IntPeriodo as Periodo" & vbCrLf
			StrSql += ",Strconcepto as Concepto" & vbCrLf
			StrSql += ",IntTurno Turno" & vbCrLf
			StrSql += ",IntDocumento as Dcto" & vbCrLf
			StrSql += ",DatFecha as Fecha" & vbCrLf
			StrSql += ",StrSucursal as Sucursal" & vbCrLf
			StrSql += ",StrCCosto as CCosto" & vbCrLf
			StrSql += ",StrSubCCosto as SubCCosto" & vbCrLf
			StrSql += ",intHoras as Cantidad" & vbCrLf
			StrSql += ",intValor as Valor" & vbCrLf
			StrSql += ",DatFechaInicial as FechaInicial" & vbCrLf
			StrSql += ",DatFechaFinal as FechaFinal" & vbCrLf
			StrSql += ",StrObservaciones as Observacion" & vbCrLf
			StrSql += ",intHorasW as HorasW" & vbCrLf
			StrSql += ",intAcu as Acu" & vbCrLf

			StrSql += ",IntOrigen  as Sistema" & vbCrLf
			If forma.OptGeneral.Checked = True Then
				StrSql += "From TblNovedadesTurnoG" & vbCrLf
				StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				'StrSql += "Where IntAno = IntAno" & vbCrLf

			Else
				MuestraFecha = Cl_FuncionesBD.GetEmpresaCampoByte("IntLiqPorFecha")
				StrSql += "From TblNovedadesTurnoP " & vbCrLf
				StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrSql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
				If forma.ChkSoloFecha.Checked Then
					StrSql += "And DatFecha = '" & forma.DatFecha.EditValue & "'" & vbCrLf

				End If

			End If
			forma.LblFecha.Visible = MuestraFecha
			forma.DatFecha.Visible = MuestraFecha
			forma.ChkSoloFecha.Visible = MuestraFecha


			Select Case forma.PTipo
				Case 1
					If forma.CboTurno.TxtClave.Text = "" Then
						forma.CboTurno.TxtClave.Text = 0
					End If
					StrSql += "And IntTurno = " & forma.CboTurno.TxtClave.Text & vbCrLf
				Case 2
					StrSql += "And StrConcepto = '" & forma.CboTurno.TxtClave.Text & "'" & vbCrLf
				Case Else

			End Select



			forma.DgrTurno.DataSource = cmdTurno.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
			cmdTurno.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
			cmdTurno.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
			cmdTurno.ds.Tables("TB1").Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
			cmdTurno.ds.Tables("TB1").Columns("Fecha").DefaultValue = forma.DatFecha.EditValue


			Select Case forma.PTipo
				Case 1
					cmdTurno.ds.Tables("TB1").Columns("Turno").DefaultValue = forma.CboTurno.TxtClave.Text
				Case 2
					cmdTurno.ds.Tables("TB1").Columns("Concepto").DefaultValue = forma.CboTurno.TxtClave.Text
				Case Else
			End Select

			cmdTurno.ds.Tables("TB1").Columns("Sucursal").DefaultValue = 0
			cmdTurno.ds.Tables("TB1").Columns("CCosto").DefaultValue = 0
			cmdTurno.ds.Tables("TB1").Columns("SubCCosto").DefaultValue = 0
			cmdTurno.ds.Tables("TB1").Columns("Dcto").DefaultValue = 0
			cmdTurno.ds.Tables("TB1").Columns("Cantidad").DefaultValue = 0
			cmdTurno.ds.Tables("TB1").Columns("Valor").DefaultValue = 0
			cmdTurno.ds.Tables("TB1").Columns("Acu").DefaultValue = 0
			cmdTurno.ds.Tables("TB1").Columns("Sistema").DefaultValue = 0

			forma.DgrTurno.GridView1.Columns("Empresa").Visible = False
			forma.DgrTurno.GridView1.Columns("Ano").Visible = False
			forma.DgrTurno.GridView1.Columns("Periodo").Visible = False
			forma.DgrTurno.GridView1.Columns("Fecha").Visible = MuestraFecha
			Select Case forma.PTipo
				Case 1
					forma.DgrTurno.GridView1.Columns("Turno").Visible = False
				Case 2
					forma.DgrTurno.GridView1.Columns("Concepto").Visible = False
				Case Else
			End Select

			forma.DgrTurno.GridView1.Columns("Turno").Tag = "TblTurnos"
			forma.DgrTurno.GridView1.Columns("Concepto").Tag = "TblConceptosNom"
			forma.DgrTurno.GridView1.Columns("Sucursal").Tag = "TblSucursales"
			forma.DgrTurno.GridView1.Columns("CCosto").Tag = "TblCCosto"
			forma.DgrTurno.GridView1.Columns("SubCCosto").Tag = "TblSubCCosto"
			forma.DgrTurno.Formatogrid(False)
			forma.DgrTurno.PonerFormatoColumna("Cantidad", Cl_VariablesGlobales.RepFormatoCantidad)
			forma.DgrTurno.PonerFormatoColumna("Valor", Cl_VariablesGlobales.RePFormatoValorTot)


			forma.DgrTurno.AltoAnchoGrid(forma.PanelPPal.Width - 30, forma.PanelPPal.Width - 30, 9)
			Select Case forma.PTipo
				Case 1
					forma.DgrTurno.GridView1.FocusedColumn = forma.DgrTurno.GridView1.Columns("Concepto")
				Case 2, 3
					forma.DgrTurno.GridView1.FocusedColumn = forma.DgrTurno.GridView1.Columns("Turno")
				Case Else
			End Select


			If Foco = True Then
				forma.DgrTurno.Focus()
			End If

			forma.CmdGenerar.Visible = False
			If forma.OptGeneral.Checked = True Then
				If forma.PTipo = 3 Then
					forma.CmdGenerar.Visible = True

				End If


			End If



		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub

    'Public Sub DatosFijosGrid()
    '    Try
    '        With forma.HgiGrid1.GridView1
    '            .SetRowCellValue(.FocusedRowHandle, "IntAno", Cl_VariablesGlobales.AgnoActual)
    '            .SetRowCellValue(.FocusedRowHandle, "IntPeriodo", Cl_VariablesGlobales.PeriodoActual)
    '            .SetRowCellValue(.FocusedRowHandle, "StrEmpleado", forma.XmEmpleado.TxtClave.Text)

    '        End With
    '    Catch ex As Exception
    '        Cl_Funciones.DesplegarError(ex)
    '    End Try
    'End Sub
    Public Sub Duplicar()
        Dim StrSql
        Dim StrEmpleado As String = ""
        Dim IntContrato As Integer
        Dim StrConcepto As String = ""
        Dim IntDocumento As Integer
        Dim IntHoras As Double
        Dim IntHorasW As Double
        Dim IntValor As Double
        Dim DatFecha As Date
        Dim IntAcu As Double
        Dim IntOrigen As Double

        'StrSql = "Insert Into TblNovedadesG(IntAno,IntPeriodo,StrEmpleado,IntContrato,StrConcepto,IntDocumento,DatFecha,StrSucursal,StrCCosto,"
        Try
            With forma.HgiGrid1.GridView1
                Try


                    StrEmpleado = .GetRowCellValue(.FocusedRowHandle, "Empleado")
                    StrConcepto = .GetRowCellValue(.FocusedRowHandle, "Concepto")
                    IntDocumento = .GetRowCellValue(.FocusedRowHandle, "Documento")
                    DatFecha = .GetRowCellValue(.FocusedRowHandle, "Fecha")
                    IntHoras = .GetRowCellValue(.FocusedRowHandle, "Cantidad")
                    Try
                        IntHorasW = .GetRowCellValue(.FocusedRowHandle, "HorasW")
                    Catch ex As Exception
                        IntHorasW = 0
                    End Try

                    IntValor = .GetRowCellValue(.FocusedRowHandle, "Valor")

                    IntAcu = .GetRowCellValue(.FocusedRowHandle, "Acu")
                    IntOrigen = .GetRowCellValue(.FocusedRowHandle, "Origen")
                Catch ex As Exception

                End Try


            End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try






        Dim Cmd As Cl_EjecutarSQL
        Dim Lector As DataTable

        StrSql = "SELECT StrIdEmpleado as  Empleado" & vbCrLf
        StrSql += ",IntContratoActual as Contrato" & vbCrLf
        StrSql += "FROM TblEmpleados" & vbCrLf
        StrSql += "WHERE IntEstado=1" & vbCrLf
        StrSql += "And StrCCosto='" & Cl_FuncionesBD.GetEmpleadoCampoString(StrEmpleado, "StrCCosto") & "'" & vbCrLf


        Cmd = New Cl_EjecutarSQL(1)
        Lector = New DataTable
        Lector = Cmd.SelectSql(StrSql)

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            StrEmpleado = Lector.Rows(J)("Empleado")
            IntContrato = Lector.Rows(J)("Contrato")
            StrSql = "SELECT " & vbCrLf
            StrSql += Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf

            StrSql += ",'" & StrEmpleado & "'" & vbCrLf
            StrSql += ",'" & IntContrato & "'" & vbCrLf
            StrSql += ",'" & StrConcepto & "'" & vbCrLf
            StrSql += ",'" & IntDocumento & "'" & vbCrLf
            StrSql += ",'" & DatFecha & "'" & vbCrLf
            StrSql += ",'" & Cl_FuncionesBD.GetEmpleadoCampoString(StrEmpleado, "StrSucursal") & "'" & vbCrLf
            StrSql += ",'" & Cl_FuncionesBD.GetEmpleadoCampoString(StrEmpleado, "StrCCosto") & "'" & vbCrLf
            StrSql += ",'" & Cl_FuncionesBD.GetEmpleadoCampoString(StrEmpleado, "StrSubCCosto") & "'" & vbCrLf
            StrSql += "," & IntHorasW & vbCrLf
            StrSql += "," & IntHoras & vbCrLf
            StrSql += "," & IntValor & vbCrLf
            StrSql += "," & IntAcu & vbCrLf
			StrSql += "," & IntOrigen & vbCrLf
			StrSql += ", 0" & vbCrLf

			Cl_FuncionesBD.TblNovedadesGInsertar(StrSql, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0)

        Next J

        LeerDetalle(True)




    End Sub

    Public Sub CambiaFila()
        Try
            With forma.HgiGrid1.GridView1
                Select Case forma.PTipo
                    Case 1
                        forma.TblSecu1.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Concepto")
                        forma.TblSecu2.Visible = False
                    Case 2
                        forma.TblSecu1.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Empleado")
                        forma.TblSecu2.Visible = False
                    Case 3
                        forma.TblSecu1.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Empleado")
                        forma.TblSecu2.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Concepto")

                    Case Else

                End Select

                forma.TblSucursal1.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Sucursal")
                forma.TblCCosto.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "CCosto")
                forma.TblSubCCosto.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "SubCCosto")
            End With
        Catch ex As Exception
            'Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
	Public Sub CambiaFilaTurno()
		Try
			With forma.DgrTurno.GridView1
				Select Case forma.PTipo
					Case 1
						forma.TblSecu1.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Concepto")
						forma.TblSecu2.Visible = False
					Case 2
						forma.TblSecu1.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Truno")
						forma.TblSecu2.Visible = False
					Case 3
						forma.TblSecu1.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Turno")
						forma.TblSecu2.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Concepto")

					Case Else

				End Select

				forma.TblSucursal1.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Sucursal")
				forma.TblCCosto.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "CCosto")
				forma.TblSubCCosto.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "SubCCosto")
			End With
		Catch ex As Exception
			'Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
    Public Sub Guardar()
        cmd.GrabarGrid()
	End Sub
	Public Sub GuardarTurno()
		cmdTurno.GrabarGrid()
	End Sub



End Class
