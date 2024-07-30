Imports FworkHgi
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.Data
Imports DevExpress.XtraGrid

Public Class Ctrl_FrmLiquidacion
    Private forma As FrmLiquidacion
    Private cmdLiq1 As Cl_EjecutarSQL
    Private cmdNet As Cl_EjecutarSQL


    Public Sub New(ByVal form As FrmLiquidacion)
        forma = form
        cmdLiq1 = New Cl_EjecutarSQL()
        cmdNet = New Cl_EjecutarSQL()
    End Sub
    Public Sub LeerDetalle1(ByVal Foco As Boolean)
        forma.DgrLiquidacion1.SoloLectura = True
        forma.DgrNetos.SoloLectura = True

        LeerDetalleNet(Foco)
        LeerDetalleLiq(Foco)
    End Sub



    Public Sub LeerDetalleLiq(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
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
            StrSql += ",intHoras as Horas" & vbCrLf
            StrSql += ",intValor as Valor" & vbCrLf
            StrSql += ",DatFechaInicial as FechaInicial" & vbCrLf
            StrSql += ",DatFechaFinal as DatFechaFinal" & vbCrLf
            StrSql += ",StrObservaciones as Observacion" & vbCrLf
            'StrSql = StrSql & ",IntCuota as Cuota"
            'StrSql = StrSql & ",IntBase as Base"
            StrSql += ",intAcu as Acu" & vbCrLf
            StrSql += ",IntOrigen  as Sistema" & vbCrLf
            'StrSql = StrSql & ",IntTasa as Tasa"

            StrSql += "from TblLiquidacion" & vbCrLf
            StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

            Select Case forma.PTipo
                Case 1
                    StrSql += "And StrEmpleado = '" & forma.TblPpal.TxtClave.Text & "'" & vbCrLf
                Case 2
                    StrSql += "And StrConcepto = '" & forma.TblPpal.TxtClave.Text & "'" & vbCrLf
                Case Else

            End Select



            forma.DgrLiquidacion1.DataSource = cmdLiq1.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            cmdLiq1.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
            cmdLiq1.ds.Tables("TB1").Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
            cmdLiq1.ds.Tables("TB1").Columns("Empleado").DefaultValue = forma.TblPpal.TxtClave.Text
                

            

            cmdLiq1.ds.Tables("TB1").Columns("Dcto").DefaultValue = 0
            cmdLiq1.ds.Tables("TB1").Columns("Horas").DefaultValue = 0
            cmdLiq1.ds.Tables("TB1").Columns("Valor").DefaultValue = 0
            cmdLiq1.ds.Tables("TB1").Columns("Acu").DefaultValue = 0
            cmdLiq1.ds.Tables("TB1").Columns("Sistema").DefaultValue = 0
            forma.DgrLiquidacion1.GridView1.Columns("Empresa").Visible = False
            forma.DgrLiquidacion1.GridView1.Columns("Ano").Visible = False
            forma.DgrLiquidacion1.GridView1.Columns("Periodo").Visible = False
            forma.DgrLiquidacion1.GridView1.Columns("Empleado").Visible = False
            
            With forma.DgrLiquidacion1
                .GridView1.Columns("Empleado").Tag = "TblEmpleados"
                .GridView1.Columns("Concepto").Tag = "TblConceptosNom"
                .GridView1.Columns("Sucursal").Tag = "TblSucursales"
                .GridView1.Columns("CCosto").Tag = "TblCCosto"
                .GridView1.Columns("SubCCosto").Tag = "TblSubCCosto"
                forma.DgrLiquidacion1.Formatogrid(False)
                .PonerFormatoColumna("Horas", Cl_VariablesGlobales.RepFormatoCantidad)
                .PonerFormatoColumna("Valor", Cl_VariablesGlobales.RePFormatoValorTot)


                forma.DgrLiquidacion1.AltoAnchoGrid(forma.PanelPPal.Width - 30, forma.PanelPPal.Width - 30, 10)
                Select Case forma.PTipo
                    Case 1
                        .GridView1.FocusedColumn = .GridView1.Columns("Concepto")
                    Case 2, 3
                        .GridView1.FocusedColumn = .GridView1.Columns("Empleado")
                    Case Else
                End Select


                If Foco = True Then
                    .Focus()
                End If

            End With




        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub
    Public Sub LeerDetalleNet(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            StrSql = "Select IntAno as Ano"
            StrSql = StrSql & ",IntPeriodo as Periodo"
            StrSql = StrSql & ",StrEmpleado Empleado"
            StrSql = StrSql & ",IntContrato Contrato"
            StrSql = StrSql & ",IntDocumento as Dcto"
            StrSql = StrSql & ",IntValorNetos as ValorNeto"


            StrSql = StrSql & " From TblNetos "
            StrSql = StrSql & " Where IntAno = " & Cl_VariablesGlobales.AgnoActual
            StrSql = StrSql & " And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual
            StrSql = StrSql & " And StrEmpleado = '" & forma.TblPpal.TxtClave.Text & "'"



            forma.DgrNetos.DataSource = cmdNet.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            cmdNet.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
            cmdNet.ds.Tables("TB1").Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
            cmdNet.ds.Tables("TB1").Columns("Empleado").DefaultValue = forma.TblPpal.TxtClave.Text





            'forma.DgrNetos.GridView1.Columns("Empresa").Visible = False
            forma.DgrNetos.GridView1.Columns("Ano").Visible = False
            forma.DgrNetos.GridView1.Columns("Periodo").Visible = False
            forma.DgrNetos.GridView1.Columns("Empleado").Visible = False

            With forma.DgrNetos
                .GridView1.Columns("Empleado").Tag = "TblEmpleados"
                forma.DgrNetos.Formatogrid(False)
                '.PonerFormatoColumna("Horas", Cl_VariablesGlobales.FormatoCantidad)
                '.PonerFormatoColumna("Valor", Cl_VariablesGlobales.FormatoValor)


                forma.DgrNetos.AltoAnchoGrid(forma.PanelPPal.Width - 30, forma.PanelPPal.Width - 30, 3)
                Select Case forma.PTipo
                    Case 1
                        '.GridView1.FocusedColumn = .GridView1.Columns("Concepto")
                    Case 2, 3
                        .GridView1.FocusedColumn = .GridView1.Columns("Empleado")
                    Case Else
                End Select


                If Foco = True Then
                    .Focus()
                End If

            End With




        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub
    

    Public Sub GuardarLiq()
        cmdLiq1.GrabarGrid()
    End Sub
    Public Sub GuardarNet()
        cmdNet.GrabarGrid()
    End Sub



End Class
