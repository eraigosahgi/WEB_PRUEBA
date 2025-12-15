Imports FworkHgi
Imports DevExpress.XtraGrid.Views.Grid
'Imports DevExpress.Utils
Imports DevExpress.Data
Imports DevExpress.XtraGrid
'Imports DevExpress.XtraEditors

Public Class Ctrl_FrmNIncapacidades
    Private forma As FrmNIncapacidades
    Private cmd As Cl_EjecutarSQL

    Public Sub New(ByVal form As FrmNIncapacidades)
        forma = form
        cmd = New Cl_EjecutarSQL()
    End Sub

    Public Sub LeerDetalle()
        Try
            Dim StrSql As String
            
            StrSql = " select IntEmpresa as Empresa" & vbCrLf
            StrSql += ",StrEmpleado as Empleado" & vbCrLf
            StrSql += ",IntTipo as Tipo" & vbCrLf
			StrSql += ",StrFondo as Fondo" & vbCrLf
			StrSql += ",StrDiagnostico as Diagnostico" & vbCrLf
            StrSql += ",StrDocumento as Documento" & vbCrLf
            StrSql += ",IntProrroga as Prorroga" & vbCrLf
            StrSql += ",DatFechaInicial as FechaInicial" & vbCrLf
            StrSql += ",DatFechaFinal as FechaFinal" & vbCrLf
            StrSql += ",IntDias as Dias" & vbCrLf
            StrSql += ",IntDiasCobro as DiasCobro" & vbCrLf
            StrSql += ",IntBase as Base" & vbCrLf
            StrSql += ",IntValor as Valor" & vbCrLf
            StrSql += ",DatFechaPago as FechaPago" & vbCrLf
            StrSql += ",IntPago as Pago" & vbCrLf
            StrSql += ",IntSaldo as Saldo" & vbCrLf

            StrSql += "From TblIncapacidades "
            StrSql += "Where StrEmpleado = '" & forma.TblEmpleado.TxtClave.Text & "'"


            forma.DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            cmd.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            cmd.ds.Tables("TB1").Columns("Empleado").DefaultValue = forma.TblEmpleado.TxtClave.Text
            'cmd.ds.Tables("TB1").Columns("Fondo").DefaultValue = Cl_FuncionesBD.GetEmpleadoCampoString(forma.TblEmpleado.TxtClave.Text, "StrFondoSalud")
            cmd.ds.Tables("TB1").Columns("Fondo").DefaultValue = "0"
            cmd.ds.Tables("TB1").Columns("Prorroga").DefaultValue = 0
            cmd.ds.Tables("TB1").Columns("FechaPago").DefaultValue = Nothing
            cmd.ds.Tables("TB1").Columns("Valor").DefaultValue = 0
            cmd.ds.Tables("TB1").Columns("Pago").DefaultValue = 0
            cmd.ds.Tables("TB1").Columns("Saldo").DefaultValue = 0
            cmd.ds.Tables("TB1").Columns("Base").DefaultValue = Cl_FuncionesBD.GetAcumuladoCampoDouble(forma.TblEmpleado.TxtClave.Text, forma.Contrato, "IntValor4")
            With forma.DgrDetalle.GridView1
                .OptionsView.ShowFooter = True
                '.Columns("Tipo").ColumnEdit = Cl_Funciones.GetHgiLookup("TblFormasdePago", 2)
                .Columns("Tipo").ColumnEdit = Cl_Funciones.GetHgiLookup("TipoIncapacidad", 2)
                .Columns("Empleado").Tag = "TblEmpleados"
				.Columns("Fondo").Tag = "TblFondos"
				.Columns("Diagnostico").Tag = "TblDiagnosticosIncap"
                .Columns("Empresa").Visible = False
                .Columns("Empleado").Visible = False
                forma.DgrDetalle.Formatogrid(False)

                forma.DgrDetalle.AltoAnchoGrid(730, 730, 10)
                .FocusedColumn = .Columns("Empleado")
                .BestFitColumns()

            End With




        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

    
    

    Public Sub guardar()
        cmd.GrabarGrid()

    End Sub



End Class
