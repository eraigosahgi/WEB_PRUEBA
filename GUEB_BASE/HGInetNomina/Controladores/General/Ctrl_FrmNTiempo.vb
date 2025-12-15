Imports FworkHgi
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.Data
Imports DevExpress.XtraGrid

Public Class Ctrl_FrmNTiempo
    Private forma As FrmNTiempo
    Private CmdTiempo1 As Cl_EjecutarSQL
    Private CmdTurno As Cl_EjecutarSQL
    Private CmdTurnoPeriodo As Cl_EjecutarSQL
    Private CmdPuestoTrabajo As Cl_EjecutarSQL
    Private CmdMarcaciones As Cl_EjecutarSQL
    Dim PBolPasoHoras As Boolean
    Dim IntHFestivo As Single
    Dim PTurno As Integer = 0
    Dim PHoraI As String = ""
    Dim PHoraF As String = ""
    Dim semanaAnt As Integer
    Private semana As Integer = 0
    Dim IntSemana As Integer = 0
    Dim BytFestivo As Byte = Cl_FuncionesBD.GetCalendarioNomCampoInteger(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntFestivosTL")

    Public Sub New(ByVal form As FrmNTiempo)
        forma = form
        CmdTiempo1 = New Cl_EjecutarSQL()
        CmdTurno = New Cl_EjecutarSQL()
        CmdTurnoPeriodo = New Cl_EjecutarSQL()
        CmdMarcaciones = New Cl_EjecutarSQL()
    End Sub
    ''' <summary>
    ''' caraga la información del tiempo laborado
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub LeerDetalleTiempo()
        Try

            Dim StrSql As String

            StrSql = " select IntId as Id"
            StrSql += ",IntEmpresa as Empresa" & vbCrLf
            StrSql += ",IntAno as Ano" & vbCrLf
            StrSql += ",IntPeriodo as Periodo" & vbCrLf
            StrSql += ",StrEmpleado as Empleado" & vbCrLf
            StrSql += ",DatHoraI as HoraI" & vbCrLf
            StrSql += ",DatHoraF as HoraF" & vbCrLf
            StrSql += "from TblTiempoLaborado " & vbCrLf
            'StrSql += "inner join TblEmpleados on TblTiempoLaborado.strEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
            StrSql += "Where IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            StrSql += Cl_FuncionesBD.GetCondCombo(forma.TblEmpleadoTurno, "StrEmpleado")
            'StrSql += Cl_FuncionesBD.GetCondCombo(forma.TblCCosto, "StrCCosto")
            StrSql += "order by StrEmpleado, DatHoraI,DatHoraF" & vbCrLf

            forma.DgrDetalleTiempo1.DataSource = CmdTiempo1.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            CmdTiempo1.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            CmdTiempo1.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
            CmdTiempo1.ds.Tables("TB1").Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
            CmdTiempo1.ds.Tables("TB1").Columns("Empleado").DefaultValue = forma.TblEmpleadoTurno.TxtClave.Text
            With forma.DgrDetalleTiempo1.GridView1
                .Columns("Empresa").Visible = False
                .Columns("Ano").Visible = False
                .Columns("Id").Visible = False
                .Columns("Periodo").Visible = False
                .Columns("Empleado").Tag = "TblEmpleados"

                forma.DgrDetalleTiempo1.Formatogrid(False)
                '.Columns("HoraI").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom
                '.Columns("HoraI").DisplayFormat.FormatString = "d"
                .Columns("HoraI").ColumnEdit = Cl_VariablesGlobales.RepFormatoFechaHora
                .Columns("HoraI").Width = "110"

                .Columns("HoraF").ColumnEdit = Cl_VariablesGlobales.RepFormatoFechaHora
                .Columns("HoraF").Width = "110"



                forma.DgrDetalleTiempo1.AltoAnchoGrid(500, 500, 10)
                .FocusedColumn = .Columns("Empleado")
                .Focus()


            End With


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)

        End Try


    End Sub

    ''' <summary>
    ''' caraga la información del tiempo laborado
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub LeerDetalleMarcaciones()
        Try

            Dim StrSql As String

            StrSql = "select IntEmpresa as Empresa" & vbCrLf
            StrSql += ",StrEmpleado as Empleado" & vbCrLf
            StrSql += ",DatFecha as Fecha" & vbCrLf
            StrSql += ",IntDispositivo as Biometrico" & vbCrLf
            StrSql += ",IntOperacion as Operacion" & vbCrLf

            StrSql += "from TblMarcaciones" & vbCrLf
            StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And DatFecha >= '" & Cl_VariablesGlobales.FechaInicial & "'" & vbCrLf
            StrSql += "And DatFecha <= '" & Cl_VariablesGlobales.FechaFinal & " 23:59:59'" & vbCrLf


            'StrSql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            'StrSql += Cl_FuncionesBD.GetCondCombo(forma.TblEmpleadoTurno, "StrEmpleado")
            StrSql += "order by StrEmpleado,DatFecha" & vbCrLf

            forma.DgrMarcaciones1.DataSource = CmdMarcaciones.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            CmdMarcaciones.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            CmdMarcaciones.ds.Tables("TB1").Columns("Empleado").DefaultValue = forma.TblEmpleadoTurno.TxtClave.Text
            With forma.DgrMarcaciones1.GridView1
                .Columns("Empresa").Visible = False
                .Columns("Empleado").Tag = "TblEmpleados"

                forma.DgrMarcaciones1.Formatogrid(False)
                '.Columns("HoraI").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom
                '.Columns("HoraI").DisplayFormat.FormatString = "d"
                .Columns("Fecha").ColumnEdit = Cl_VariablesGlobales.RepFormatoFechaHora
                .Columns("Fecha").Width = "110"



                forma.DgrMarcaciones1.AltoAnchoGrid(1000, 1000, 10)
                .FocusedColumn = .Columns("Empleado")
                .Focus()


            End With


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)

        End Try


    End Sub


    Public Sub GuardarTiempo()
        CmdTiempo1.GrabarGrid()

    End Sub
    Public Sub GuardarMacaciones()
        CmdMarcaciones.GrabarGrid()

    End Sub
    Public Sub GuardarTurno()
        CmdTurno.GrabarGrid()

    End Sub
    Public Sub GuardarTurnoPeriodo()
        CmdTurnoPeriodo.ActualizarDatosVariasTablas()
    End Sub
    Public Sub GuardarPuestoTrabajo()
        CmdPuestoTrabajo.ActualizarDatosVariasTablas()
    End Sub


    Public Sub Registrar(ByVal PEmpleado As String, ByVal Popcion As Byte)
        Dim cmd As New Cl_EjecutarSQL
        Dim Sql As String
        Try
            Sql = "Insert into TblTiempoLabBase(StrEmpleado,DatFechaHora,IntTipo)"
            Sql = Sql & " Select '" & PEmpleado & "','" & Now & "'," & Popcion
            If Cl_Funciones.EjecutaInstruccion(Sql, 0) <> "OK" Then
                Cl_FuncionesForms.MensajeCritico("Tiempo Invalido")
            End If
            'cmd.EjecutarSql(Sql)

            LeerDetalleTiempo()
        Catch
        End Try
    End Sub
    ''' <summary>
    ''' Carga la información de los turnos laborados.
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub LeerDetalleTurnos()
        Try

            Dim StrSql As String = ""
            CmdTurno = New Cl_EjecutarSQL(1)

            Dim repositoryItemDateEdit1 As New DevExpress.XtraEditors.Repository.RepositoryItemDateEdit()
            repositoryItemDateEdit1.Name = "repositoryItemDateEdit1"
            StrSql = "Select IntAno as Ano" & vbCrLf
            StrSql += ",IntPeriodo as Periodo" & vbCrLf
            StrSql += ",StrEmpleado as Empleado" & vbCrLf
            StrSql += ",DatFecha as Fecha" & vbCrLf
            StrSql += ",TblTurnoLaborado.IntTurno as Turno" & vbCrLf
            StrSql += ",TblTurnoLaborado.IntId as Id" & vbCrLf
            StrSql += "from TblTurnoLaborado " & vbCrLf
            StrSql += "inner join TblEmpleados on TblTurnoLaborado.strEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
            StrSql += "Where IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            StrSql += Cl_FuncionesBD.GetCondCombo(forma.TblEmpleadoTurno, "StrEmpleado")
            StrSql += Cl_FuncionesBD.GetCondCombo(forma.TblCCosto, "StrCCosto")
            StrSql += "order by StrEmpleado" & vbCrLf

            forma.DgrDetalleTurnos.DataSource = CmdTurno.SelectSqlDataSet(StrSql, "TB1").Tables(0)

            CmdTurno.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
            CmdTurno.ds.Tables("TB1").Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
            CmdTurno.ds.Tables("TB1").Columns("Empleado").DefaultValue = forma.TblEmpleadoTurno.TxtClave.Text
            With forma.DgrDetalleTurnos.GridView1
                .Columns("Ano").Visible = False
                .Columns("Periodo").Visible = False
                .Columns("Id").Visible = False
                .Columns("Empleado").Tag = "TblEmpleados"
                .Columns("Turno").Tag = "TblTurnos"

                forma.DgrDetalleTurnos.Formatogrid(False)
                .Columns("Fecha").ColumnEdit = repositoryItemDateEdit1
                .Columns("Fecha").Width = "110"
                forma.DgrDetalleTurnos.AltoAnchoGrid(1000, 1000, 10)
                .FocusedColumn = .Columns("Empleado")
                .Focus()
            End With


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)

        End Try
    End Sub

    ''' <summary>
    ''' Muestra los turnos por periodo
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub LeerDetalleTurnoPeriodo()
        Try

            Dim StrSql As String = ""
            Dim j As Integer
            Dim Fecha, FechaInicial, FechaFinal As Date
            Dim Dias As Integer
            FechaInicial = Cl_VariablesGlobales.FechaInicial
            FechaFinal = Cl_VariablesGlobales.FechaFinal

            Dias = Cl_FuncionesFecha.DiasEntreFechas(Cl_VariablesGlobales.FechaInicial, Cl_VariablesGlobales.FechaFinal, 1)

            CmdTurnoPeriodo = New Cl_EjecutarSQL(1)

            Dim repositoryItemDateEdit1 As New DevExpress.XtraEditors.Repository.RepositoryItemDateEdit()
            repositoryItemDateEdit1.Name = "repositoryItemDateEdit1"



            StrSql = "Select IntEmpresa as Empresa" & vbCrLf
            StrSql += ",IntAno as Ano" & vbCrLf
            StrSql += ",IntPeriodo as Periodo" & vbCrLf
            StrSql += ",StrEmpleado as Empleado" & vbCrLf
            StrSql += ",StrNombre as Nombre" & vbCrLf
            StrSql += ",TblEmpleados.StrPuesto as Puesto" & vbCrLf
            Fecha = Cl_VariablesGlobales.FechaInicial
            For j = 1 To Dias
                'StrSql += ",IntDia" & j & " as D" & j & vbCrLf
                StrSql += ",IntDia" & j & " as D" & Cl_FuncionesFecha.Dia(Fecha) & vbCrLf
                Fecha = Cl_FuncionesFecha.SumaFecha(Fecha, DateInterval.Day, 1)
            Next

            StrSql += "from TblTurnoLaboradoPeriodo " & vbCrLf
            StrSql += "inner join TblEmpleados on TblTurnoLaboradoPeriodo.strEmpleado = TblEmpleados.StrIdEmpleado and TblTurnoLaboradoPeriodo.strpuesto=TblEmpleados.StrPuesto" & vbCrLf
            StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            StrSql += Cl_FuncionesBD.GetCondCombo(forma.TblEmpleadoTurno, "StrEmpleado")
            StrSql += Cl_FuncionesBD.GetCondCombo(forma.TblCCosto, "StrCCosto")
            StrSql += Cl_FuncionesBD.GetCondCombo(forma.TblPuesto, "TblEmpleados.StrPuesto")

            StrSql += "order by StrNombre" & vbCrLf

            CmdTurnoPeriodo = New Cl_EjecutarSQL()
            LeerDetalleTurnosComando(CmdTurnoPeriodo, Cl_VariablesGlobales.FechaInicial, Cl_VariablesGlobales.FechaFinal)
            'forma.DgrDetalleTurnoPeriodo.DataSource = cmdTurnoPeriodo.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")



            forma.DgrDetalleTurnoPeriodo.DataSource = CmdTurnoPeriodo.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            CmdTurnoPeriodo.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            CmdTurnoPeriodo.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
            CmdTurnoPeriodo.ds.Tables("TB1").Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
            CmdTurnoPeriodo.ds.Tables("TB1").Columns("Empleado").DefaultValue = forma.TblEmpleadoTurno.TxtClave.Text
            CmdTurnoPeriodo.ds.Tables("TB1").Columns("Puesto").DefaultValue = forma.TblPuesto.TxtClave.Text
            With forma.DgrDetalleTurnoPeriodo.GridView1
                .Columns("Empresa").Visible = False
                .Columns("Ano").Visible = False
                .Columns("Periodo").Visible = False
                .Columns("Puesto").Visible = False
                .Columns("Empleado").Tag = "TblEmpleados"

                forma.DgrDetalleTurnoPeriodo.Formatogrid(False)
                forma.DgrDetalleTurnoPeriodo.AltoAnchoGrid(800, 800, 10)
                For j = 5 To .Columns.Count - 1
                    .Columns(j).Width = 30
                    .Columns(j).Tag = "TblTurnos"
                Next
                .FocusedColumn = .Columns("Empleado")
                .Focus()
            End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)

        End Try
    End Sub
    Public Sub LeerDetallePuestoTrabajo()
        Try

            Dim StrSql As String = ""
            Dim j As Integer
            Dim Fecha, FechaInicial, FechaFinal As Date
            Dim Dias As Integer
            FechaInicial = Cl_VariablesGlobales.FechaInicial
            FechaFinal = Cl_VariablesGlobales.FechaFinal
            If forma.TblPuesto.TxtClave.Text <> "*" And forma.TblPuesto.TxtClave.Text <> "" Then

                Dias = Cl_FuncionesFecha.DiasEntreFechas(Cl_VariablesGlobales.FechaInicial, Cl_VariablesGlobales.FechaFinal, 1)
                CmdTurnoPeriodo = New Cl_EjecutarSQL(1)

                Dim repositoryItemDateEdit1 As New DevExpress.XtraEditors.Repository.RepositoryItemDateEdit()
                repositoryItemDateEdit1.Name = "repositoryItemDateEdit1"


                StrSql = "Select IntEmpresa as Empresa" & vbCrLf
                StrSql += ",IntAno as Ano" & vbCrLf
                StrSql += ",IntPeriodo as Periodo" & vbCrLf
                StrSql += ",StrEmpleado as Empleado" & vbCrLf
                StrSql += ",StrNombre as Nombre" & vbCrLf
                StrSql += ",TblTurnoLaboradoPeriodo.StrPuesto as Puesto" & vbCrLf
                Fecha = Cl_VariablesGlobales.FechaInicial
                For j = 1 To Dias
                    'StrSql += ",IntDia" & j & " as D" & j & vbCrLf
                    StrSql += ",IntDia" & j & " as D" & Cl_FuncionesFecha.Dia(Fecha) & vbCrLf
                    Fecha = Cl_FuncionesFecha.SumaFecha(Fecha, DateInterval.Day, 1)
                Next

                StrSql += "from TblTurnoLaboradoPeriodo " & vbCrLf
                StrSql += "inner join TblEmpleados on TblTurnoLaboradoPeriodo.strEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
                StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrSql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                StrSql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                StrSql += Cl_FuncionesBD.GetCondCombo(forma.TblEmpleadoTurno, "StrEmpleado")
                StrSql += Cl_FuncionesBD.GetCondCombo(forma.TblCCosto, "StrCCosto")
                StrSql += Cl_FuncionesBD.GetCondCombo(forma.TblPuesto, "TblTurnoLaboradoPeriodo.StrPuesto")

                StrSql += "order by StrNombre" & vbCrLf

                CmdPuestoTrabajo = New Cl_EjecutarSQL()
                LeerDetalleTurnosComando(CmdPuestoTrabajo, Cl_VariablesGlobales.FechaInicial, Cl_VariablesGlobales.FechaFinal)
                'forma.DgrDetalleTurnoPeriodo.DataSource = cmdTurnoPeriodo.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")



                forma.DgrPuestoTrabajo.DataSource = CmdPuestoTrabajo.SelectSqlDataSet(StrSql, "TB1").Tables(0)
                CmdPuestoTrabajo.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
                CmdPuestoTrabajo.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
                CmdPuestoTrabajo.ds.Tables("TB1").Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
                CmdPuestoTrabajo.ds.Tables("TB1").Columns("Empleado").DefaultValue = forma.TblEmpleadoTurno.TxtClave.Text
                CmdPuestoTrabajo.ds.Tables("TB1").Columns("Puesto").DefaultValue = forma.TblPuesto.TxtClave.Text
                With forma.DgrPuestoTrabajo.GridView1
                    .Columns("Empresa").Visible = False
                    .Columns("Ano").Visible = False
                    .Columns("Periodo").Visible = False
                    .Columns("Puesto").Visible = False
                    .Columns("Empleado").Tag = "TblEmpleados"

                    forma.DgrPuestoTrabajo.Formatogrid(False)
                    forma.DgrPuestoTrabajo.AltoAnchoGrid(800, 800, 10)
                    For j = 5 To .Columns.Count - 1
                        .Columns(j).Width = 30
                        .Columns(j).Tag = "TblTurnos"
                    Next
                    .FocusedColumn = .Columns("Empleado")
                    .Focus()
                End With
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)

        End Try
    End Sub

    Public Sub XLeerDetalleTurnoPeriodo()
        Try

            Dim StrSql As String = ""

            CmdTurnoPeriodo = New Cl_EjecutarSQL(1)



            StrSql = "select TblTurnoLaborado.IntId,IntAno,IntPeriodo,Datfecha,[8005097]" & vbCrLf
            StrSql += "From (Select IntId,IntAno,IntPeriodo,DatFecha,StrEmpleado,intturno" & vbCrLf
            StrSql += "From TblTurnoLaborado) as fuente" & vbCrLf
            StrSql += "Pivot" & vbCrLf
            StrSql += "(AVG(intturno) " & vbCrLf
            StrSql += "FOR STREMPLEADO in ([8005097])) as pivote" & vbCrLf

            forma.DgrDetalleTurnoPeriodo.DataSource = CmdTurnoPeriodo.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            'cmdTurnoPeriodo.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            'cmdTurnoPeriodo.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
            'cmdTurnoPeriodo.ds.Tables("TB1").Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
            'cmdTurnoPeriodo.ds.Tables("TB1").Columns("Empleado").DefaultValue = forma.TblEmpleadoTurno.TxtClave.Text
            With forma.DgrDetalleTurnoPeriodo.GridView1
                '   .Columns("Empresa").Visible = False
                '   .Columns("Ano").Visible = False
                '  .Columns("Periodo").Visible = False
                ' .Columns("Empleado").Tag = "TblEmpleados"

                forma.DgrDetalleTurnoPeriodo.Formatogrid(False)
                forma.DgrDetalleTurnoPeriodo.AltoAnchoGrid(800, 800, 10)
                'For j = DiaInicial To DiaFinal
                '.Columns(j + 3).Width = 30
                'Next
                '.FocusedColumn = .Columns("Empleado")
                '.Focus()
            End With


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)

        End Try
    End Sub
    ''' <summary>
    ''' Obtiene el tiempo que va a laborar en el periodo.
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function TiempoPeriodo() As Integer
        Dim horas As Integer
        Dim StrSql As String = ""
        Dim cmd As Cl_EjecutarSQL
        cmd = New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim J As Integer = 0
        Try

            StrSql = "Select *" & vbCrLf
            StrSql += "from TblCalendarioNom " & vbCrLf
            StrSql += "Where IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

            Lector = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)

            For J = 0 To Lector.Rows.Count - 1
                horas = Lector.Rows(J)("IntHoras")
            Next

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

        Return horas

    End Function
    ''' <summary>
    ''' Distribuye las horas ingesadas.
    ''' </summary>
    ''' <param name="PbytEXtras">si maneja tiempo extra</param>
    ''' <param name="TblEmpleado">el empleado</param>
    ''' <remarks></remarks>
    Public Sub DistribuirHorasDia(ByVal PbytEXtras As Byte, ByRef TblEmpleado As HgiComboTabla)
        Dim Strsql As String
        Dim PstrEmpleado As String
        Dim PdatFecha As Date
        Dim PintHoras As Double
        Try





            Strsql = "SELECT StrEmpleado as Empleado" & vbCrLf
            Strsql += ",DatFecha as Fecha" & vbCrLf
            Strsql += ",Sum(IntHoras) AS Horas" & vbCrLf
            Strsql += "From TblTiempoLaboradoR" & vbCrLf
            Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "AND IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += Cl_FuncionesBD.GetCondCombo(TblEmpleado, "StrEmpleado")

            Strsql += "GROUP BY StrEmpleado, DatFecha, IntDescanso" & vbCrLf
            Strsql += "order by IntDescanso desc"


            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Dim J As Integer = 0
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            For J = 0 To Lector.Rows.Count - 1
                PstrEmpleado = CStr(Lector.Rows(J)("Empleado"))
                PdatFecha = Lector.Rows(J)("Fecha")
                PintHoras = Lector.Rows(J)("Horas")
                If PstrEmpleado = "1010" Then
                    PstrEmpleado = PstrEmpleado
                End If
                Call DistribuirHorasDiaDet(PstrEmpleado, PdatFecha, PintHoras, PbytEXtras)
            Next J
        Catch ex As Exception

        End Try
    End Sub
    ''' <summary>
    ''' Distribuye detalladamente las horas del dia 
    ''' </summary>
    ''' <param name="PstrEmpleado">codigo del empleado</param>
    ''' <param name="PdatFecha">fecha</param>
    ''' <param name="PintHorasTot">hora</param>
    ''' <param name="PbytEXtras">menaja extras</param>
    ''' <remarks></remarks>
    Private Sub DistribuirHorasDiaDet(ByVal PstrEmpleado As String, ByVal PdatFecha As Date, ByVal PintHorasTot As Double, ByVal PbytEXtras As Byte)
        Dim Strsql As String
        Dim IntHoras As Single
        Dim IntHorasOD As Single
        Dim IntHorasON As Single
        Dim IntHorasFD As Single
        Dim IntHorasFN As Single
        Dim IntHorasED As Single
        Dim IntHorasEN As Single
        Dim IntHorasEFD As Single
        Dim IntHorasEFN As Single
        Dim intHorasDia As Single
        Dim intHorasEx As Single
        Dim StrTipo As String
        Try

            Strsql = "Insert Into TblTiempoLaboradoD (IntAno,IntPeriodo,StrEmpleado,DatFecha)" & vbCrLf
            Strsql += "Select " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += ",'" & PstrEmpleado & "'" & vbCrLf
            Strsql += ",'" & PdatFecha & "'" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)



            Strsql = "SELECT StrEmpleado as Empleado" & vbCrLf
            Strsql += ",DatFecha as Fecha" & vbCrLf
            Strsql += ",IntHoras as Horas" & vbCrLf
            Strsql += ",StrTipo as Tipo" & vbCrLf
            Strsql += "From TblTiempoLaboradoR" & vbCrLf
            Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "AND IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "AND StrEmpleado = '" & PstrEmpleado & "'" & vbCrLf
            Strsql += "AND DatFecha = " & "'" & PdatFecha & "'" & vbCrLf
            Strsql += "order by IntPrioridad Desc" & vbCrLf




            intHorasDia = Cl_FuncionesFecha.TurnoHoras(Cl_FuncionesBD.GetEmpleadoCampoInteger(PstrEmpleado, "IntTurno"))


            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Dim J As Integer = 0
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            For J = 0 To Lector.Rows.Count - 1
                PstrEmpleado = CStr(Lector.Rows(J)("Empleado"))
                IntHoras = Lector.Rows(J)("Horas")
                StrTipo = Lector.Rows(J)("Tipo")
                Select Case StrTipo
                    Case "OD"
                        IntHorasOD = IntHorasOD + IntHoras
                    Case "ON"
                        IntHorasON = IntHorasON + IntHoras
                    Case "FD"
                        IntHorasFD = IntHorasFD + IntHoras
                    Case "FN"
                        IntHorasFN = IntHorasFN + IntHoras

                End Select

                If PbytEXtras = 1 Then


                    If PintHorasTot > intHorasDia Then
                        intHorasEx = PintHorasTot - intHorasDia
                        Select Case StrTipo
                            Case "OD"
                                If intHorasEx >= IntHoras Then
                                    IntHorasED = IntHorasED + IntHoras
                                    IntHorasOD = IntHorasOD - IntHoras
                                Else
                                    IntHorasED = IntHorasED + intHorasEx
                                    IntHorasOD = IntHorasOD - intHorasEx
                                End If
                            Case "ON"
                                If intHorasEx >= IntHoras Then
                                    IntHorasEN = IntHorasEN + IntHoras
                                    IntHorasON = IntHorasON - IntHoras
                                Else
                                    IntHorasEN = IntHorasEN + intHorasEx
                                    IntHorasON = IntHorasON - intHorasEx
                                End If
                            Case "FD"
                                If intHorasEx >= IntHoras Then
                                    IntHorasEFD = IntHorasEFD + IntHoras
                                    IntHorasFD = IntHorasFD - IntHoras
                                Else
                                    IntHorasEFD = IntHorasEFD + intHorasEx
                                    IntHorasFD = IntHorasFD - intHorasEx
                                End If
                            Case "FN"
                                If intHorasEx >= IntHoras Then
                                    IntHorasEFN = IntHorasEFN + IntHoras
                                    IntHorasFN = IntHorasFN - IntHoras
                                Else
                                    IntHorasEFN = IntHorasEFN + intHorasEx
                                    IntHorasFN = IntHorasFN - intHorasEx
                                End If
                        End Select
                        PintHorasTot = PintHorasTot - IntHoras



                    End If
                End If
                Strsql = "Update TblTiempolaboradoD " & vbCrLf
                Strsql += "Set IntHorasOD = " & IntHorasOD & vbCrLf
                Strsql += ",IntHorasON = " & IntHorasON & vbCrLf
                Strsql += ",IntHorasFD = " & IntHorasFD & vbCrLf
                Strsql += ",IntHorasFN = " & IntHorasFN & vbCrLf
                Strsql += ",IntHorasED = " & IntHorasED & vbCrLf
                Strsql += ",IntHorasEN = " & IntHorasEN & vbCrLf
                Strsql += ",IntHorasEFD = " & IntHorasEFD & vbCrLf
                Strsql += ",IntHorasEFN = " & IntHorasEFN & vbCrLf
                Strsql += "Where IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Strsql += "AND IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Strsql += "AND StrEmpleado = '" & PstrEmpleado & "'" & vbCrLf
                Strsql += "AND DatFecha = '" & PdatFecha & "'" & vbCrLf
                Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Next J
        Catch ex As Exception

        End Try
    End Sub
    ''' <summary>
    ''' Obtiene los días a reportar cuando el parametro de recargo esta activo.
    ''' </summary>
    ''' <param name="TblEmpleado">el empleado</param>
    ''' <remarks></remarks>
    Public Sub DistribuirHorasRecargo(ByRef TblEmpleado As HgiComboTabla)
        Dim Strsql As String
        Dim PstrEmpleado As String
        Dim PdatFecha As Date
        Dim PintHoras As Double
        Dim IntHoras As Single
        Dim IntHorasOD As Single
        Dim IntHorasON As Single
        Dim IntHorasFD As Single
        Dim IntHorasFN As Single
        Dim IntHorasED As Single
        Dim IntHorasEN As Single
        Dim IntHorasEFD As Single
        Dim IntHorasEFN As Single
        Dim StrTipo As String
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Cmd1 As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim Lector1 As New DataTable
        Dim J As Integer = 0
        Dim i As Integer = 0
        Dim k As Integer = 0
        Dim IntSemana As Integer = 0

        Try
            Strsql = "SELECT StrEmpleado as Empleado" & vbCrLf
            Strsql += ",DatFecha as Fecha" & vbCrLf
            Strsql += ",Sum(IntHoras) AS Horas" & vbCrLf
            Strsql += "From TblTiempoLaboradoR" & vbCrLf
            Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "AND IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += Cl_FuncionesBD.GetCondCombo(TblEmpleado, "StrEmpleado")
            Strsql += "GROUP BY StrEmpleado, IntDescanso, DatFecha" & vbCrLf

            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            For i = 0 To Lector.Rows.Count - 1
                IntHorasON = 0
                IntHorasFD = 0
                IntHorasFN = 0
                IntHorasOD = 0
                PstrEmpleado = CStr(Lector.Rows(i)("Empleado"))
                PdatFecha = Lector.Rows(i)("Fecha")
                PintHoras = Lector.Rows(i)("Horas")
                If PstrEmpleado = "80132524" Then
                    PstrEmpleado = PstrEmpleado
                End If

                Strsql = ""
                If Cl_FuncionesBD.GetEmpresaCampoByte("IntNovedadesPeriodo") = 1 And Cl_FuncionesBD.GetEmpresaCampoByte("IntRecargoNovedad") = 1 Then
                    'Valida el numero de semanas configuradas en el calendario
                    IntSemana = GetTiempoXPeriodo(Lector.Rows(i)("Fecha"))

                    Strsql = "Insert Into TblTiempoLaboradoD (IntAno,IntPeriodo,StrEmpleado,DatFecha,IntSemana)" & vbCrLf
                    Strsql += "Select " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strsql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                    Strsql += ",'" & PstrEmpleado & "'" & vbCrLf
                    Strsql += ",'" & PdatFecha & "'" & vbCrLf
                    Strsql += "," & IntSemana & vbCrLf
                    Cl_Funciones.EjecutaInstruccion(Strsql, 1)
                Else
                    Strsql = ""
                    Strsql = "Insert Into TblTiempoLaboradoD (IntAno,IntPeriodo,StrEmpleado,DatFecha,IntHorasOD)" & vbCrLf
                    Strsql += "Select " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strsql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                    Strsql += ",'" & PstrEmpleado & "'" & vbCrLf
                    Strsql += ",'" & PdatFecha & "'" & vbCrLf
                    Strsql += "," & PintHoras & vbCrLf
                    Cl_Funciones.EjecutaInstruccion(Strsql, 1)
                End If

                Strsql = ""
                Strsql = "SELECT StrEmpleado as Empleado" & vbCrLf
                Strsql += ",DatFecha as Fecha" & vbCrLf
                Strsql += ",IntHoras as Horas" & vbCrLf
                Strsql += ",StrTipo as Tipo" & vbCrLf
                Strsql += "From TblTiempoLaboradoR" & vbCrLf
                Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Strsql += "AND IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Strsql += "AND StrEmpleado = '" & PstrEmpleado & "'" & vbCrLf
                Strsql += "AND DatFecha = " & "'" & PdatFecha & "'" & vbCrLf
                Strsql += "order by IntPrioridad Desc" & vbCrLf

                Lector1 = Cmd1.SelectSqlDataSet(Strsql, "TB1").Tables(0)

                For J = 0 To Lector1.Rows.Count - 1
                    IntSemana = GetTiempoXPeriodo(Lector1.Rows(J)("Fecha"))
                    PstrEmpleado = CStr(Lector1.Rows(J)("Empleado"))
                    IntHoras = Lector1.Rows(J)("Horas")
                    StrTipo = Lector1.Rows(J)("Tipo")
                    Select Case StrTipo
                        Case "OD"
                            If Cl_FuncionesBD.GetEmpresaCampoByte("IntNovedadesPeriodo") = 1 And Cl_FuncionesBD.GetEmpresaCampoByte("IntRecargoNovedad") = 1 Then
                                IntHorasOD = IntHorasOD + IntHoras
                            End If
                        Case "ON"
                            IntHorasON = IntHorasON + IntHoras
                        Case "FD"
                            IntHorasFD = IntHorasFD + IntHoras
                        Case "FN"
                            IntHorasFN = IntHorasFN + IntHoras

                    End Select

                    Strsql = "Update TblTiempolaboradoD " & vbCrLf
                    If Cl_FuncionesBD.GetEmpresaCampoByte("IntNovedadesPeriodo") = 1 And Cl_FuncionesBD.GetEmpresaCampoByte("IntRecargoNovedad") = 1 Then
                        Strsql += "Set IntHorasOD = " & IntHorasOD & vbCrLf
                        Strsql += ",IntHorasON = " & IntHorasON & vbCrLf
                    Else
                        Strsql += "Set IntHorasON = " & IntHorasON & vbCrLf
                    End If
                    Strsql += ",IntHorasFD = " & IntHorasFD & vbCrLf
                    Strsql += ",IntHorasFN = " & IntHorasFN & vbCrLf
                    Strsql += ",IntHorasED = " & IntHorasED & vbCrLf
                    Strsql += ",IntHorasEN = " & IntHorasEN & vbCrLf
                    Strsql += ",IntHorasEFD = " & IntHorasEFD & vbCrLf
                    Strsql += ",IntHorasEFN = " & IntHorasEFN & vbCrLf
                    Strsql += "Where IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strsql += "AND IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                    Strsql += "AND StrEmpleado = '" & PstrEmpleado & "'" & vbCrLf
                    Strsql += "AND DatFecha = '" & PdatFecha & "'" & vbCrLf
                    Strsql += "AND IntSemana = " & IntSemana & vbCrLf
                    Cl_Funciones.EjecutaInstruccion(Strsql, 1)

                Next J

            Next i

        Catch ex As Exception

        End Try
    End Sub
    ''' <summary>
    ''' Crea las novedas con las difentes horas.
    ''' </summary>
    ''' <param name="PbytPorPeriodo">parametro por periodo</param>
    ''' <param name="PbytIncluyeOD">parametro incluye OD</param>
    ''' <param name="TblEmpleado">codigo empleado</param>
    ''' <remarks></remarks>
    Public Sub CreaNovedades(ByVal PbytPorPeriodo As Byte, ByVal PbytIncluyeOD As Byte, ByRef TblEmpleado As HgiComboTabla)
        Dim Strsql As String
        Dim PstrEmpleado As String
        Dim IntHorasOD As Single
        Dim IntHorasON As Single
        Dim IntHorasFD As Single
        Dim IntHorasFN As Single
        Dim IntHorasED As Single
        Dim IntHorasEN As Single
        Dim IntHorasEFD As Single
        Dim IntHorasEFN As Single
        'Dim IntHorasTra As Single
        'Dim intHorasDia As Single
        Try


            Strsql = "Delete From TblNovedadesP" & vbCrLf
            Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "And IntDocumento = 0" & vbCrLf
            Strsql += Cl_FuncionesBD.GetCondCombo(TblEmpleado, "StrEmpleado")
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)




            Strsql = "SELECT StrEmpleado as Empleado" & vbCrLf
            Strsql += ", Sum(IntHorasOD) AS HorasOD" & vbCrLf
            Strsql += ", Sum(IntHorasON) AS HorasON" & vbCrLf
            Strsql += ", Sum(IntHorasFD) AS HorasFD" & vbCrLf
            Strsql += ", Sum(IntHorasFN) AS HorasFN" & vbCrLf
            Strsql += ", Sum(IntHorasED) AS HorasED" & vbCrLf
            Strsql += ", Sum(IntHorasEN) AS HorasEN" & vbCrLf
            Strsql += ", Sum(IntHorasEFD) AS HorasEFD" & vbCrLf
            Strsql += ", Sum(IntHorasEFN) AS HorasEFN" & vbCrLf
            If PbytPorPeriodo = 1 Then
                Strsql += "From TblTiempoLaboradoP" & vbCrLf
            Else
                Strsql += "From TblTiempoLaboradoD" & vbCrLf
            End If
            Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "AND IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "GROUP BY StrEmpleado" & vbCrLf

            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Dim J As Integer = 0
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            For J = 0 To Lector.Rows.Count - 1
                PstrEmpleado = Lector.Rows(J)("Empleado")
                IntHorasOD = Lector.Rows(J)("HorasOD")
                IntHorasON = Lector.Rows(J)("HorasON")
                IntHorasFD = Lector.Rows(J)("HorasFD")
                IntHorasFN = Lector.Rows(J)("HorasFN")
                IntHorasED = Lector.Rows(J)("HorasED")
                IntHorasEN = Lector.Rows(J)("HorasEN")
                IntHorasEFD = Lector.Rows(J)("HorasEFD")
                IntHorasEFN = Lector.Rows(J)("HorasEFN")
                If PbytIncluyeOD = 1 Then
                    If IntHorasOD > 0 Then
                        If Cl_FuncionesBD.GetEmpresaCampoByte("IntRecargoNovedad") = 0 And Cl_FuncionesBD.GetEmpresaCampoByte("IntNovedadesPeriodo") = 0 Then
                            Cl_FuncionesBD.CrearNovedadP(PstrEmpleado, Cl_FuncionesBD.GetEmpresaConceptoNom("OD"), 0, 1, "0", "0", "0", TiempoPeriodo() - IntHorasON, 0, 2, New Date(), New Date(), New Date(), 0, 0)
                        ElseIf Cl_FuncionesBD.GetEmpresaCampoByte("IntRecargoNovedad") = 1 And Cl_FuncionesBD.GetEmpresaCampoByte("IntNovedadesPeriodo") = 1 Then
                            Cl_FuncionesBD.CrearNovedadP(PstrEmpleado, Cl_FuncionesBD.GetEmpresaConceptoNom("OD"), 0, 1, "0", "0", "0", IntHorasOD + IntHorasON, 0, 2, New Date(), New Date(), New Date(), 0, 0)
                        Else
                            Cl_FuncionesBD.CrearNovedadP(PstrEmpleado, Cl_FuncionesBD.GetEmpresaConceptoNom("OD"), 0, 1, "0", "0", "0", IntHorasOD, 0, 2, New Date(), New Date(), New Date(), 0, 0)
                        End If

                    End If
                End If

                If IntHorasON > 0 Then
                    Cl_FuncionesBD.CrearNovedadP(PstrEmpleado, Cl_FuncionesBD.GetEmpresaConceptoNom("ON"), 0, 1, "0", "0", "0", IntHorasON, 0, 0, New Date(), New Date(), New Date(), 0, 0)
                End If

                If IntHorasFD > 0 Then
                    Cl_FuncionesBD.CrearNovedadP(PstrEmpleado, Cl_FuncionesBD.GetEmpresaConceptoNom("FD"), 0, 1, "0", "0", "0", IntHorasFD, 0, 0, New Date(), New Date(), New Date(), 0, 0)
                End If

                If IntHorasFN > 0 Then
                    Cl_FuncionesBD.CrearNovedadP(PstrEmpleado, Cl_FuncionesBD.GetEmpresaConceptoNom("FN"), 0, 1, "0", "0", "0", IntHorasFN, 0, 0, New Date(), New Date(), New Date(), 0, 0)
                End If

                If IntHorasED > 0 Then
                    Cl_FuncionesBD.CrearNovedadP(PstrEmpleado, Cl_FuncionesBD.GetEmpresaConceptoNom("ED"), 0, 1, "0", "0", "0", IntHorasED, 0, 0, New Date(), New Date(), New Date(), 0, 0)
                End If

                If IntHorasEN > 0 Then
                    Cl_FuncionesBD.CrearNovedadP(PstrEmpleado, Cl_FuncionesBD.GetEmpresaConceptoNom("EN"), 0, 1, "0", "0", "0", IntHorasEN, 0, 0, New Date(), New Date(), New Date(), 0, 0)
                End If

                If IntHorasEFD > 0 Then
                    Cl_FuncionesBD.CrearNovedadP(PstrEmpleado, Cl_FuncionesBD.GetEmpresaConceptoNom("EFD"), 0, 1, "0", "0", "0", IntHorasEFD, 0, 0, New Date(), New Date(), New Date(), 0, 0)
                End If

                If IntHorasEFN > 0 Then
                    Cl_FuncionesBD.CrearNovedadP(PstrEmpleado, Cl_FuncionesBD.GetEmpresaConceptoNom("EFN"), 0, 1, "0", "0", "0", IntHorasEFN, 0, 0, New Date(), New Date(), New Date(), 0, 0)
                End If

            Next J
        Catch ex As Exception

        End Try
    End Sub
    ''' <summary>
    ''' Distribucion de horas por emplado en el periodo.
    ''' </summary>
    ''' <param name="BolTurno">Indica si el proceso se esta llamdo desde los turnos del empleado</param>
    Public Sub DistribuirhorasPeriodoEmpleado(ByVal BolTurno As Boolean)
        Dim Strsql As String
        Dim PstrEmpleado As String
        PBolPasoHoras = False

        Strsql = "Delete From TblTiempoLaboradoP" & vbCrLf
        Strsql += "Where IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        If Cl_FuncionesBD.GetEmpresaCampoByte("IntNovedadesPeriodo") = 1 And Cl_FuncionesBD.GetEmpresaCampoByte("IntRecargoNovedad") = 1 Then
            'consulta en el calendario  las semanas creadas, que serian el numero de registros 
            semana = GetSemanasXPeriodo()
            If semana = 0 Then
                semana = 1
            End If
            Dim i As Integer = 0

            For i = 0 To semana - 1
                Strsql = "INSERT INTO TblTiempoLaboradoP ( IntAno, IntPeriodo, StrEmpleado,IntSemana )" & vbCrLf
                Strsql += "SELECT TblTiempoLaboradoD.IntAno" & vbCrLf
                Strsql += ",TblTiempoLaboradoD.IntPeriodo" & vbCrLf
                Strsql += ",TblTiempoLaboradoD.StrEmpleado" & vbCrLf
                Strsql += "," & i & vbCrLf
                Strsql += "From TblTiempoLaboradoD" & vbCrLf
                Strsql += "Where IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Strsql += "GROUP BY TblTiempoLaboradoD.IntAno, TblTiempoLaboradoD.IntPeriodo, TblTiempoLaboradoD.StrEmpleado" & vbCrLf
                Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Next


        Else
            Strsql = "INSERT INTO TblTiempoLaboradoP ( IntAno, IntPeriodo, StrEmpleado )" & vbCrLf
            Strsql += "SELECT TblTiempoLaboradoD.IntAno" & vbCrLf
            Strsql += ",TblTiempoLaboradoD.IntPeriodo" & vbCrLf
            Strsql += ",TblTiempoLaboradoD.StrEmpleado" & vbCrLf
            Strsql += "From TblTiempoLaboradoD" & vbCrLf
            Strsql += "Where IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "GROUP BY TblTiempoLaboradoD.IntAno, TblTiempoLaboradoD.IntPeriodo, TblTiempoLaboradoD.StrEmpleado" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        End If


        Strsql = "SELECT StrEmpleado as Empleado" & vbCrLf
        Strsql += "From TblTiempoLaboradoP" & vbCrLf
        Strsql += "Where IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Strsql += "GROUP BY StrEmpleado" & vbCrLf


        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim J As Integer = 0
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

        For J = 0 To Lector.Rows.Count - 1
            PstrEmpleado = CStr(Lector.Rows(J)("Empleado"))
            If PstrEmpleado = "80132524" Then
                PstrEmpleado = PstrEmpleado
            End If
            If BolTurno Then
                DistribuirhorasPeriodoEmpFechaXturno(PstrEmpleado)
            Else
                DistribuirhorasPeriodoEmpFecha(PstrEmpleado)
            End If

            IntSemana = 0
            BytFestivo = Cl_FuncionesBD.GetCalendarioNomCampoInteger(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntFestivosTL")
        Next J
    End Sub
    ''' <summary>
    ''' Distrubucion de horas en el periodo por empelado
    ''' </summary>
    ''' <param name="PstrEmpleado">empleado</param>
    ''' <remarks></remarks>
    Private Sub DistribuirhorasPeriodoEmpFecha(ByVal PstrEmpleado As String)

        Dim PDatFechaI As Date
        Dim PDatFechaF As Date
        Try

            'PDatFechaI = FechaInicialPeriodo(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)
            'PDatFechaF = FechaFinalPeriodo(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)
            PDatFechaI = Cl_VariablesGlobales.FechaInicial
            PDatFechaF = Cl_VariablesGlobales.FechaFinal
            PBolPasoHoras = False

            Do Until PDatFechaI > PDatFechaF
                Call DistribuirHorasPeriodo(PstrEmpleado, PDatFechaI)
                'PDatFechaI = PDatFechaI + 1
                PDatFechaI = Cl_FuncionesFecha.SumaFecha(PDatFechaI, DateInterval.Day, 1)
            Loop
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)

        End Try
    End Sub
    ''' <summary>
    ''' Realiza la distribucion de las horas del empelado pero para el orden de las fechas consulta nuevamente los turnos para saber cual es descanso
    ''' </summary>
    ''' <param name="PstrEmpleado">identificacion del empleado</param>
    Private Sub DistribuirhorasPeriodoEmpFechaXturno(ByVal PstrEmpleado As String)
        Dim PDatFechaI As Date

        Dim Strsql As String
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim J As Integer = 0

        Strsql = ""
        Strsql += "Select " & vbCrLf
        Strsql += "DatFecha as Fecha" & vbCrLf
        Strsql += "from TblTurnoLaborado " & vbCrLf
        Strsql += " inner Join TblTurnos on TblTurnoLaborado.IntTurno = TblTurnos.IntIdTurno " & vbCrLf
        Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Strsql += "And StrEmpleado = '" & PstrEmpleado & "'" & vbCrLf
        Strsql += "Order by IntDescanso desc,StrEmpleado, DatFecha " & vbCrLf

        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

        For J = 0 To Lector.Rows.Count - 1
            PDatFechaI = CDate(Lector.Rows(J)("Fecha"))
            Call DistribuirHorasPeriodo(PstrEmpleado, PDatFechaI)
        Next

    End Sub
    ''' <summary>
    ''' Dsitribucion de horas en el periodo.
    ''' </summary>
    ''' <param name="PstrEmpleado">empleado</param>
    ''' <param name="PdatFecha">fecha</param>
    ''' <remarks></remarks>
    Private Sub DistribuirHorasPeriodo(ByVal PstrEmpleado As String, ByVal PdatFecha As Date)
        Dim Strsql As String
        Dim IntHorasOD As Single
        Dim IntHorasON As Single
        Dim IntHorasFD As Single
        Dim IntHorasFN As Single
        Dim IntHorasED As Single
        Dim IntHorasEN As Single
        Dim IntHorasEFD As Single
        Dim IntHorasEFN As Single
        Dim IntHorasTra As Single
        Dim IntHorasW As Single
        Dim IntHorasFal As Single
        Dim intHorasPeriodo As Single
        Dim IntHorasBase As Single
        Dim IntHorasTraAc As Single


        Dim Intparam As Integer = 1
        Dim CmdD As New Cl_EjecutarSQL(1)
        Dim LectorD As New DataTable
        Dim K As Integer = 0

        Try

            IntHFestivo = 0
            'intHorasPeriodo = CalendarioHorasTL(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)
            'BytFestivo = CalendarioFestivosTl(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)
            intHorasPeriodo = Cl_FuncionesBD.GetCalendarioNomCampoInteger(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "intHorasBaseTl")

            Strsql = "SELECT IntEmpresa as Empresa" & vbCrLf
            Strsql += ",IntAno as Ano" & vbCrLf
            Strsql += ",DatFecha as Fecha" & vbCrLf
            Strsql += ",StrEmpleado as Empleado" & vbCrLf
            Strsql += ",IntHorasOd as HorasOD" & vbCrLf
            Strsql += ",IntHorasOn as HorasON" & vbCrLf
            Strsql += ",IntHorasFd as HorasFD" & vbCrLf
            Strsql += ",IntHorasFn as HorasFN" & vbCrLf
            Strsql += ",IntHorasEd as HorasED" & vbCrLf
            Strsql += ",IntHorasEn as HorasEN" & vbCrLf
            Strsql += ",IntHorasEFD as HorasEFD" & vbCrLf
            Strsql += ",IntHorasEfn as HorasEFN" & vbCrLf
            Strsql += ",IntSemana as Semana" & vbCrLf
            Strsql += "From TblTiempoLaboradoD" & vbCrLf
            Strsql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "AND IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "AND IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "AND StrEmpleado = '" & PstrEmpleado & "'" & vbCrLf
            Strsql += "AND DatFecha  = '" & PdatFecha & "'" & vbCrLf

            LectorD = CmdD.SelectSqlDataSet(Strsql, "TB1").Tables(0)


            If LectorD.Rows.Count > 0 Then
                IntSemana = LectorD.Rows(K)("Semana")
                PstrEmpleado = LectorD.Rows(K)("Empleado")
                'LarrRegistro1(4) = LarrRegistro1(4) + IntHFestivo
                LectorD.Rows(K)("HorasOD") = LectorD.Rows(K)("HorasOD") + IntHFestivo
                IntHorasOD = LectorD.Rows(K)("HorasOD")
                IntHorasON = LectorD.Rows(K)("HorasON")
                IntHorasFD = LectorD.Rows(K)("HorasFD")
                IntHorasFN = LectorD.Rows(K)("HorasFN")
                IntHorasED = LectorD.Rows(K)("HorasED")
                IntHorasEN = LectorD.Rows(K)("HorasEN")
                IntHorasEFD = LectorD.Rows(K)("HorasEFD")
                IntHorasEFN = LectorD.Rows(K)("HorasEFN")
            Else
                IntHorasOD = IntHFestivo
                IntHorasON = 0
                IntHorasFD = 0
                IntHorasFN = 0
                IntHorasED = 0
                IntHorasEN = 0
                IntHorasEFD = 0
                IntHorasEFN = 0
            End If
            Strsql = "SELECT IntEmpresa as Empresa" & vbCrLf
            Strsql += ",IntAno as Ano" & vbCrLf
            Strsql += ",IntPeriodo as Periodo" & vbCrLf
            Strsql += ",StrEmpleado as Empleado" & vbCrLf
            Strsql += ",IntHorasOd as HorasOD" & vbCrLf
            Strsql += ",IntHorasOn as HorasON" & vbCrLf
            Strsql += ",IntHorasFd as HorasFD" & vbCrLf
            Strsql += ",IntHorasFn as HorasFN" & vbCrLf
            Strsql += ",IntHorasEd as HorasED" & vbCrLf
            Strsql += ",IntHorasEn as HorasEN" & vbCrLf
            Strsql += ",IntHorasEFD as HorasEFD" & vbCrLf
            Strsql += ",IntHorasEfn as HorasEFN" & vbCrLf
            Strsql += ",IntSemana as Semana" & vbCrLf
            Strsql += "From TblTiempoLaboradoP" & vbCrLf
            Strsql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "AND IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "AND StrEmpleado  = '" & PstrEmpleado & "'" & vbCrLf
            Strsql += "AND IntSemana  = " & IntSemana & vbCrLf


            Dim CmdP As New Cl_EjecutarSQL(1)
            Dim LectorP As New DataTable

            LectorP = New DataTable
            LectorP = CmdP.SelectSqlDataSet(Strsql, "TB1").Tables(0)


            Dim I As Integer = 0
            For I = 0 To LectorP.Rows.Count - 1
                'Validación de la semana
                If semanaAnt <> CInt(LectorP.Rows(I)("Semana")) Then
                    PBolPasoHoras = False
                    BytFestivo = Cl_FuncionesBD.GetCalendarioNomCampoInteger(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntFestivosTL")
                    semanaAnt = IntSemana
                End If

                'Validación de días festivos
                If BytFestivo = 1 Then
                    If semana <> 0 Then
                        If LectorD.Rows.Count > 0 Then
                            IntHFestivo = GetFestivosXPeriodo(IntSemana) * 8
                            BytFestivo = 0
                        End If
                    ElseIf Cl_FuncionesBD.GetDiaFestivo(PdatFecha) = True Then
                        IntHFestivo = 8
                    End If
                End If
                'asigna el valor del día festivo
                IntHorasOD += IntHFestivo

                PstrEmpleado = CStr(LectorP.Rows(I)("Empleado"))
                IntHorasTra = IntHorasOD + IntHorasON + IntHorasFD + IntHorasFN

                IntHorasTraAc = LectorP.Rows(I)("HorasOD") + LectorP.Rows(I)("HorasON") + LectorP.Rows(I)("HorasFD") + LectorP.Rows(I)("HorasFN")
                IntHorasBase = IntHorasTraAc + IntHorasTra
                If PBolPasoHoras = True Then
                    IntHorasED = IntHorasOD
                    IntHorasEN = IntHorasON
                    IntHorasEFD = IntHorasFD
                    IntHorasEFN = IntHorasFN
                    IntHorasOD = 0
                    IntHorasON = 0
                    IntHorasFD = 0
                    IntHorasFN = 0
                Else

                    If IntHorasBase >= intHorasPeriodo Then
                        IntHorasFal = intHorasPeriodo - IntHorasTraAc
                        If Cl_FuncionesBD.GetEmpresaCampoByte("IntNovedadesPeriodo") = 1 And Cl_FuncionesBD.GetEmpresaCampoByte("IntRecargoNovedad") = 1 Then
                            If IntHorasFal < 1 Then
                                IntHorasW = IntHorasOD
                                If IntHorasW > IntHorasFal Then
                                    IntHorasW = IntHorasFal - IntHorasOD
                                End If

                                IntHorasOD = IntHorasFal
                                IntHorasED = Math.Abs(IntHorasW)
                                IntHorasFal = 0

                                IntHorasW = IntHorasON
                                IntHorasON = IntHorasFal
                                IntHorasEN = Math.Abs(IntHorasW)
                            Else
                                If IntHorasFal > 0 Then
                                    IntHorasW = IntHorasOD
                                    If IntHorasW > IntHorasFal Then
                                        IntHorasW = IntHorasFal - IntHorasOD
                                    End If
                                    If IntHorasW >= 0 Then
                                        IntHorasFal = IntHorasFal - IntHorasW
                                    Else
                                        IntHorasOD = IntHorasFal
                                        IntHorasED = Math.Abs(IntHorasW)
                                        IntHorasFal = 0
                                    End If
                                End If


                                If IntHorasFal > 0 Then
                                    IntHorasW = IntHorasON
                                    If IntHorasW > IntHorasFal Then
                                        IntHorasW = IntHorasFal - IntHorasON
                                    End If
                                    If IntHorasW >= 0 Then
                                        IntHorasFal = IntHorasFal - IntHorasW
                                    Else
                                        IntHorasON = IntHorasFal
                                        IntHorasEN = Math.Abs(IntHorasW)
                                        IntHorasFal = 0
                                    End If
                                End If


                                If IntHorasFal > 0 Then
                                    IntHorasW = IntHorasFD
                                    If IntHorasW > IntHorasFal Then
                                        IntHorasW = IntHorasFal - IntHorasFD
                                    End If
                                    If IntHorasW >= 0 Then
                                        IntHorasFal = IntHorasFal - IntHorasW
                                    Else
                                        IntHorasFD = IntHorasFal
                                        IntHorasEFD = Math.Abs(IntHorasW)
                                        IntHorasFal = 0
                                    End If
                                End If

                                If IntHorasFal > 0 Then
                                    IntHorasW = IntHorasFN
                                    If IntHorasW > IntHorasFal Then
                                        IntHorasW = IntHorasFal - IntHorasFN
                                    End If
                                    If IntHorasW >= 0 Then
                                        IntHorasFal = IntHorasFal - IntHorasW
                                    Else
                                        IntHorasFN = IntHorasFal
                                        IntHorasEFN = Math.Abs(IntHorasW)
                                        IntHorasFal = 0
                                    End If
                                End If
                            End If
                        Else
                            If IntHorasFal > 0 Then
                                IntHorasW = IntHorasOD
                                If IntHorasW > IntHorasFal Then
                                    IntHorasW = IntHorasFal - IntHorasOD
                                End If
                                If IntHorasW >= 0 Then
                                    IntHorasFal = IntHorasFal - IntHorasW
                                Else
                                    IntHorasOD = IntHorasFal
                                    IntHorasED = Math.Abs(IntHorasW)
                                    IntHorasFal = 0
                                End If
                            End If


                            If IntHorasFal > 0 Then
                                IntHorasW = IntHorasON
                                If IntHorasW > IntHorasFal Then
                                    IntHorasW = IntHorasFal - IntHorasON
                                End If
                                If IntHorasW >= 0 Then
                                    IntHorasFal = IntHorasFal - IntHorasW
                                Else
                                    IntHorasON = IntHorasFal
                                    IntHorasEN = Math.Abs(IntHorasW)
                                    IntHorasFal = 0
                                End If
                            End If


                            If IntHorasFal > 0 Then
                                IntHorasW = IntHorasFD
                                If IntHorasW > IntHorasFal Then
                                    IntHorasW = IntHorasFal - IntHorasFD
                                End If
                                If IntHorasW >= 0 Then
                                    IntHorasFal = IntHorasFal - IntHorasW
                                Else
                                    IntHorasFD = IntHorasFal
                                    IntHorasEFD = Math.Abs(IntHorasW)
                                    IntHorasFal = 0
                                End If
                            End If

                            If IntHorasFal > 0 Then
                                IntHorasW = IntHorasFN
                                If IntHorasW > IntHorasFal Then
                                    IntHorasW = IntHorasFal - IntHorasFN
                                End If
                                If IntHorasW >= 0 Then
                                    IntHorasFal = IntHorasFal - IntHorasW
                                Else
                                    IntHorasFN = IntHorasFal
                                    IntHorasEFN = Math.Abs(IntHorasW)
                                    IntHorasFal = 0
                                End If
                            End If
                        End If


                        PBolPasoHoras = True
                        semanaAnt = IntSemana

                    End If
                End If


                LectorP.Rows(I)("HorasOD") = LectorP.Rows(I)("HorasOD") + IntHorasOD
                LectorP.Rows(I)("HorasON") = LectorP.Rows(I)("HorasON") + IntHorasON
                LectorP.Rows(I)("HorasFD") = LectorP.Rows(I)("HorasFD") + IntHorasFD
                LectorP.Rows(I)("HorasFN") = LectorP.Rows(I)("HorasFN") + IntHorasFN
                LectorP.Rows(I)("HorasED") = LectorP.Rows(I)("HorasED") + IntHorasED
                LectorP.Rows(I)("HorasEN") = LectorP.Rows(I)("HorasEN") + IntHorasEN
                LectorP.Rows(I)("HorasEFD") = LectorP.Rows(I)("HorasEFD") + IntHorasEFD
                LectorP.Rows(I)("HorasEFN") = LectorP.Rows(I)("HorasEFN") + IntHorasEFN
                CmdP.ActualizarDatosDataSet2("TB1", True)

            Next I
        Catch ex As Exception

        End Try
    End Sub
    ''' <summary>
    ''' obtiene las horas del turno por empleado
    ''' </summary>
    ''' <param name="TblEmpleado">empleado</param>
    ''' <remarks></remarks>
    Public Sub ResumirTurno(ByRef TblEmpleado As HgiComboTabla)
        Dim Strsql As String = ""
        Dim Msg As String
        Dim PstrEmpleado As String
        Dim PDatFechaI As Date
        Dim PDatFechaF As Date
        Dim IntConsecutivo As Long
        Dim MinutosAntesIn As Integer = 5
        Dim MinutosDespuesIn As Integer = 5
        Dim MinutosAntesOut As Integer = 5
        Dim MinutosDespuesOut As Integer = 5
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim J As Integer = 0

        Try

            Strsql = "Delete From TblTiempoLaboradoD"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "Delete From TblTiempoLaboradoR"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = ""
            Strsql += "Select StrEmpleado as Empleado" & vbCrLf
            Strsql += ",DatFecha as Fecha" & vbCrLf
            Strsql += ",IntTurno as Turno" & vbCrLf
            Strsql += ",TblTurnoLaborado.IntId as Id" & vbCrLf
            Strsql += ",IntDescanso as Descanso" & vbCrLf
            Strsql += "from TblTurnoLaborado " & vbCrLf
            Strsql += " inner Join TblTurnos on TblTurnoLaborado.IntTurno = TblTurnos.IntIdTurno " & vbCrLf
            Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += Cl_FuncionesBD.GetCondCombo(TblEmpleado, "StrEmpleado")
            Strsql += "Order by IntDescanso desc,StrEmpleado, DatFecha " & vbCrLf

            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            For J = 0 To Lector.Rows.Count - 1
                PstrEmpleado = CStr(Lector.Rows(J)("Empleado"))

                GetHorasTurno(Lector.Rows(J)("Turno"))

                'Valida que el formato de la hora sa correcta ejemplo 07:00 no 7:00
                If PHoraI.Length = 4 Then
                    PHoraI = "0" & PHoraI
                End If
                If PHoraF.Length = 4 Then
                    PHoraF = "0" & PHoraF
                End If

                PDatFechaI = CDate(Lector.Rows(J)("Fecha") & " " & PHoraI)
                'Valida la hora final para saber si cambia de día 
                If PHoraF <= PHoraI Then
                    PDatFechaF = Year(Lector.Rows(J)("Fecha")) & "-" & Month(Lector.Rows(J)("Fecha")) & "-" & Cl_FuncionesFecha.Dia2(Lector.Rows(J)("Fecha")) + 1 & " " & PHoraF
                Else
                    PDatFechaF = CDate(Lector.Rows(J)("Fecha") & " " & PHoraF)
                End If


                If DateDiff("d", PDatFechaI, PDatFechaF) > 1 Then
                    Msg = "Existe una Diferencia superior a dos dias entre fechas " & vbCrLf & vbCrLf
                    Msg += "Empleado " & PstrEmpleado & vbCrLf
                    Msg += "Fecha Inicial " & PDatFechaI & vbCrLf
                    Msg += "Fecha Final  " & PDatFechaF & vbCrLf
                    Cl_FuncionesForms.MensajeCritico(Msg)
                End If

                IntConsecutivo = CInt(Lector.Rows(J)("Id"))

                PDatFechaI = AjusterHoras(PDatFechaI, MinutosAntesIn, MinutosDespuesIn)
                PDatFechaF = AjusterHoras(PDatFechaF, MinutosAntesOut, MinutosDespuesOut)


                Call ResumirDetalle(PstrEmpleado, PDatFechaI, PDatFechaF, IntConsecutivo, CInt(Lector.Rows(J)("Descanso")))

            Next J
        Catch ex As Exception

        End Try
    End Sub
    Public Sub ResumirTurnoPeriodo(ByRef TblEmpleado As HgiComboTabla)
        Dim Strsql As String = ""
        Dim PstrEmpleado As String
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim J As Integer = 0
        Dim I As Integer = 0
        Dim Fecha As Date
        Dim FechaI As Date
        Dim FechaF As Date
        Dim Turno As Integer
        Dim Dias As Integer

        FechaI = Cl_VariablesGlobales.FechaInicial
        FechaF = Cl_VariablesGlobales.FechaFinal
        Dias = Cl_FuncionesFecha.DiasEntreFechas(FechaI, FechaF, 1)
        Try

            Strsql = ""
            Strsql += "Select StrEmpleado as Empleado" & vbCrLf
            For J = 1 To Dias
                Strsql += ",Sum(IntDia" & J & ") as Dia" & J & vbCrLf
            Next
            Strsql += "From TblTurnoLaboradoPeriodo " & vbCrLf
            Strsql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "AND IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += Cl_FuncionesBD.GetCondCombo(TblEmpleado, "StrEmpleado")
            Strsql += "group by StrEmpleado" & vbCrLf
            Strsql += "Order by StrEmpleado" & vbCrLf

            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            For J = 0 To Lector.Rows.Count - 1
                PstrEmpleado = CStr(Lector.Rows(J)("Empleado"))
                If PstrEmpleado = "1010" Then
                    PstrEmpleado = PstrEmpleado

                End If

                Strsql = "Delete From tblTurnoLaborado" & vbCrLf
                Strsql += "Where IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Strsql += "AND IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Strsql += "AND StrEmpleado  = '" & PstrEmpleado & "'" & vbCrLf

                Cl_Funciones.EjecutaInstruccion(Strsql, 1)

                Fecha = Cl_VariablesGlobales.FechaInicial
                For I = 1 To Dias
                    Try
                        Turno = 0
                        Try
                            Turno = CInt(Lector.Rows(J)("Dia" & I))
                        Catch ex As Exception

                        End Try
                        If Turno > 0 Then
                            Strsql = "Insert into TblTurnoLaborado(IntAno,IntPeriodo,StrEmpleado,DatFecha,IntTurno)" & vbCrLf
                            Strsql += "Select " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                            Strsql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                            Strsql += ",'" & PstrEmpleado & "'" & vbCrLf
                            Strsql += ",'" & Fecha & "'" & vbCrLf
                            Strsql += "," & Turno & vbCrLf

                            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
                        End If


                    Catch ex As Exception

                    End Try
                    Fecha = Cl_FuncionesFecha.SumaFecha(Fecha, DateInterval.Day, 1)
                Next


            Next J
            LeerDetalleTurnos()
        Catch ex As Exception

        End Try
    End Sub
    Public Sub CargarEmpleadosTurnoPeriodo(ByRef PTblCcosto As HgiComboTabla, ByRef PTblPuesto As HgiComboTabla)
        Dim Strsql As String = String.Empty
        Dim PstrEmpleado As String = String.Empty
        Dim PstrPuesto As String = String.Empty
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim J As Integer = 0

        Try

			Strsql = "Insert into TblTurnoLaboradoPeriodo(IntEmpresa,IntAno,IntPeriodo,StrEmpleado,StrPuesto)"
			Strsql += "Select " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Strsql += ",StrIdEmpleado as Empleado,StrPuesto as Puesto" & vbCrLf
			Strsql += "From TblEmpleados" & vbCrLf
			Strsql += "WHERE IntEmpresaE = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And IntEstado = 1" & vbCrLf
			Strsql += " and StrIdEmpleado not in (select strempleado from TblTurnoLaboradoPeriodo WHERE IntEmpresaE = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "  and IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += " and IntPeriodo = "& Cl_VariablesGlobales.PeriodoActual & " ) "  & vbCrLf
			Strsql += Cl_FuncionesBD.GetCondCombo(PTblCcosto, "StrCCosto")
			Strsql += Cl_FuncionesBD.GetCondCombo(PTblPuesto, "StrPuesto")
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            LeerDetalleTurnoPeriodo()
        Catch ex As Exception

        End Try

    End Sub
    ''' <summary>
    ''' Obtiene las horas de acuerdo al turno ingresado.
    ''' </summary>
    ''' <param name="Turno">Id Turno</param>
    ''' <remarks></remarks>
    Private Sub GetHorasTurno(ByRef Turno As Integer)
        Dim StrSql As String = ""
        Dim cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim Lector As DataTable = New DataTable
        Dim j As Integer = 0

        StrSql = "Select IntHoraI as HoraI" & vbCrLf
        StrSql += ",IntHoraF as HoraF" & vbCrLf
        StrSql += "from TblTurnos " & vbCrLf
        StrSql += "Where IntIdTurno = " & Turno & vbCrLf

        Lector = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
        If Lector.Rows.Count > 0 Then
            For j = 0 To Lector.Rows.Count - 1
                PHoraI = Lector.Rows(j)("HoraI")
                PHoraF = Lector.Rows(j)("HoraF")
            Next
        End If
    End Sub
    ''' <summary>
    ''' obtiene las horas laborados por empleado.
    ''' </summary>
    ''' <param name="TblEmpleado">empleado</param>
    ''' <remarks></remarks>
    Public Sub Resumir(ByRef TblEmpleado As HgiComboTabla)
        Dim Strsql As String
        Dim Msg As String
        Dim PstrEmpleado As String
        Dim PDatFechaI As Date
        Dim PDatFechaF As Date
        Dim IntConsecutivo As Long
        Dim MinutosAntesIn As Integer = 5
        Dim MinutosDespuesIn As Integer = 5
        Dim MinutosAntesOut As Integer = 5
        Dim MinutosDespuesOut As Integer = 5

        Try



            Strsql = "Delete From TblTiempoLaboradoD"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "Delete From TblTiempoLaboradoR"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "SELECT StrEmpleado as Empleado" & vbCrLf
            Strsql += ",DatHoraI as HoraI" & vbCrLf
            Strsql += ",DatHoraF as HoraF" & vbCrLf
            Strsql += ",IntId as Id" & vbCrLf
            Strsql += "From TblTiempoLaborado" & vbCrLf
            Strsql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "AND IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += Cl_FuncionesBD.GetCondCombo(TblEmpleado, "StrEmpleado")
            Strsql += "Order by StrEmpleado,DatHoraI" & vbCrLf




            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Dim J As Integer = 0
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            For J = 0 To Lector.Rows.Count - 1
                PstrEmpleado = CStr(Lector.Rows(J)("Empleado"))
                If PstrEmpleado = "80132524" Then
                    PstrEmpleado = PstrEmpleado

                End If

                PDatFechaI = CDate(Lector.Rows(J)("HoraI"))
                PDatFechaF = CDate(Lector.Rows(J)("HoraF"))
                'If Abs(fecha(PDatFechaI) - fecha(PDatFechaF)) > 1 Then
                If DateDiff("d", PDatFechaI, PDatFechaF) > 1 Then
                    Msg = "Existe una Diferencia superior a dos dias entre fechas " & vbCrLf & vbCrLf
                    Msg += "Empleado " & PstrEmpleado & vbCrLf
                    Msg += "Fecha Inicial " & PDatFechaI & vbCrLf
                    Msg += "Fecha Final  " & PDatFechaF & vbCrLf
                    Cl_FuncionesForms.MensajeCritico(Msg)
                End If
                IntConsecutivo = CInt(Lector.Rows(J)("Id"))



                PDatFechaI = AjusterHoras(PDatFechaI, MinutosAntesIn, MinutosDespuesIn)
                PDatFechaF = AjusterHoras(PDatFechaF, MinutosAntesOut, MinutosDespuesOut)

                'Valida el tiempo de descanso que tenga el turno.
                GetDescansoTurno(PDatFechaF, PstrEmpleado)

                Call ResumirDetalle(PstrEmpleado, PDatFechaI, PDatFechaF, IntConsecutivo, 0)
            Next J
        Catch ex As Exception

        End Try
    End Sub
    Public Sub GenerarTiempo(ByRef TblEmpleado As HgiComboTabla)
        Dim Strsql As String
        Dim Empleado As String
        Dim EmpleadoAnt As String
        Dim Fecha As Date
        Dim FechaAnt As Date

        Dim FechaI As Date
        Dim FechaF As Date
        Dim Operacion As Integer
        Dim OperacionAnt As Integer

        Try



            Strsql = "Delete From TblTiempoLaborado" & vbCrLf
            Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "SELECT StrEmpleado as Empleado" & vbCrLf
            Strsql += ",DatFecha as Fecha" & vbCrLf
            Strsql += ",IntDispositivo as Dispositivo" & vbCrLf
            Strsql += ",IntOperacion as Operacion" & vbCrLf
            Strsql += "From TblMarcaciones" & vbCrLf
            Strsql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += Cl_FuncionesBD.GetCondCombo(TblEmpleado, "StrEmpleado")
            Strsql += "And DatFecha >= '" & Cl_VariablesGlobales.FechaInicial & "'" & vbCrLf
            Strsql += "And DatFecha <= '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf

            Strsql += "Order by StrEmpleado,DatFecha" & vbCrLf




            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Dim J As Integer = 0
            Dim Sw As Boolean = False
            Dim MEnsaje As String
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)
            EmpleadoAnt = ""
            For J = 0 To Lector.Rows.Count - 1
                Empleado = Lector.Rows(J)("Empleado")
                Fecha = Lector.Rows(J)("Fecha")
                Operacion = Lector.Rows(J)("Operacion")
                If Empleado <> EmpleadoAnt Then
                    OperacionAnt = 1
                    FechaI = Nothing
                    FechaF = Nothing

                End If
                Select Case Operacion
                    Case 0
                        If OperacionAnt = 0 Then
                            OperacionAnt = OperacionAnt
                            MEnsaje = "No se ha reportado salida para la siguiente entrada" & vbCrLf & vbCrLf
                            MEnsaje += "Empleado:  " & EmpleadoAnt & vbCrLf
                            MEnsaje += "Entrada :  " & FechaAnt & vbCrLf & vbCrLf
                            MEnsaje += "Favor Revisar y corregir la inconsistencia" & vbCrLf & vbCrLf

                            Cl_FuncionesForms.MensajeCritico(MEnsaje)
                        End If
                        FechaI = Fecha
                        Sw = False

                    Case 1
                        If OperacionAnt = 1 Then
                            OperacionAnt = OperacionAnt
                            MEnsaje = "No se ha reportado entrada para la siguiente salida" & vbCrLf & vbCrLf
                            MEnsaje += "Empleado:  " & Empleado & vbCrLf
                            MEnsaje += "salida :  " & Fecha & vbCrLf & vbCrLf
                            MEnsaje += "Favor Revisar y corregir la inconsistencia" & vbCrLf & vbCrLf

                            Cl_FuncionesForms.MensajeCritico(MEnsaje)
                            Sw = False
                        Else
                            Sw = True
                        End If
                        FechaF = Fecha

                End Select
                If Sw = True Then

                    Call InsertarTiempoLab(EmpleadoAnt, FechaI, FechaF)
                    FechaI = Nothing
                    FechaF = Nothing
                End If
                EmpleadoAnt = Empleado
                FechaAnt = Fecha
                OperacionAnt = Operacion

            Next J
        Catch ex As Exception

        End Try
    End Sub
    ''' <summary>
    ''' Ajusta los tiempos ingresados.
    ''' </summary>
    ''' <param name="PDatFecha">fecha</param>
    ''' <param name="PMinutosAntes">minutos anteriores</param>
    ''' <param name="PMinutosDespues">minutos siguientes</param>
    ''' <returns>devuelve una hora.</returns>
    ''' <remarks></remarks>
    Private Function AjusterHoras(PDatFecha As Date, PMinutosAntes As Integer, PMinutosDespues As Integer) As Date
        Dim Minutos As Integer
        Dim MinutosDif As Integer

        Minutos = PDatFecha.Minute
        If Minutos > 0 Then
            If Minutos > 30 Then
                MinutosDif = Minutos - 60
            Else
                MinutosDif = Minutos
            End If


            If MinutosDif > 0 Then
                If PMinutosDespues >= Math.Abs(MinutosDif) Then
                    PDatFecha = Cl_FuncionesFecha.SumaFecha(PDatFecha, DateInterval.Minute, MinutosDif * -1)
                End If
            Else
                If PMinutosAntes >= Math.Abs(MinutosDif) Then
                    PDatFecha = Cl_FuncionesFecha.SumaFecha(PDatFecha, DateInterval.Minute, MinutosDif * -1)
                End If


            End If
        End If
        Return PDatFecha
    End Function
    ''' <summary>
    ''' Resumir detalle
    ''' </summary>
    ''' <param name="PstrEmpleado">empleado</param>
    ''' <param name="PDatFechaI">fecha inicial</param>
    ''' <param name="PDatFechaF">fecha final</param>
    ''' <param name="PConsecutivo">consecutivo</param>
    ''' <remarks></remarks>
    Public Sub ResumirDetalle(ByVal PstrEmpleado As String, ByVal PDatFechaI As Date, ByVal PDatFechaF As Date, ByVal PConsecutivo As Long, ByVal PBytDescando As Byte)
        Dim StrHoraID As String
        Dim StrHoraFD As String
        Dim IntHoraID As Double
        Dim IntHoraFD As Double
        Dim IntHoraI As Double
        Dim IntHoraF As Double
        Dim DatFechaI As Date
        Dim DatFechaF As Date
        Dim StrHoraI As String
        Dim StrHoraF As String
        Try

            StrHoraID = Cl_FuncionesBD.GetEmpresaHoraID
            StrHoraFD = Cl_FuncionesBD.GetEmpresaHoraFD
            IntHoraID = Hour(Date.Now.Date & StrHoraID) + (Minute(Date.Now.Date & StrHoraID) / 60)
            IntHoraFD = Hour(Date.Now.Date & StrHoraFD) + (Minute(Date.Now.Date & StrHoraFD) / 60)
            DatFechaI = Cl_FuncionesFecha.Fecha(PDatFechaI)
            DatFechaF = Cl_FuncionesFecha.Fecha(PDatFechaF)

            'DatFechaI = Year(PDatFechaI) & "-" & Month(PDatFechaI) & "-" & Cl_FuncionesFecha.Dia2(PDatFechaI)
            'DatFechaF = Year(PDatFechaF) & "-" & Month(PDatFechaF) & "-" & Cl_FuncionesFecha.Dia2(PDatFechaF)

            StrHoraI = Mid(PDatFechaI, 11, 6)
            IntHoraI = Hour(PDatFechaI)
            If Minute(PDatFechaI) > 0 Then
                IntHoraI = IntHoraI + (Minute(PDatFechaI) / 60)
            End If

            StrHoraF = Mid(PDatFechaF, 11, 6)
            IntHoraF = Hour(PDatFechaF)
            If Minute(PDatFechaF) > 0 Then
                IntHoraF = IntHoraF + (Minute(PDatFechaF) / 60)
            End If
            Call ResumirDetalleDet(PstrEmpleado, PDatFechaI, PDatFechaF, PConsecutivo, PBytDescando)
        Catch ex As Exception

        End Try

    End Sub
    Public Sub ResumirDetalleDet(ByVal PstrEmpleado As String, ByVal PDatFechaI As Date, ByVal PDatFechaF As Date, ByVal PConsecutivo As Long, ByVal PBytDescando As Byte)
        Dim PdatFecha As Date

        Dim PfechaI As Date
        Dim PfechaF As Date
        Try

            PdatFecha = Cl_FuncionesFecha.Fecha(PDatFechaI)
            PfechaI = Cl_FuncionesFecha.Fecha(PDatFechaI)
            PfechaF = Cl_FuncionesFecha.Fecha(PDatFechaF)

            If PfechaI = PfechaF Then
                Call ResumirDetalleDetGraba(PstrEmpleado, PdatFecha, PDatFechaI, PDatFechaF, 1, PConsecutivo, PBytDescando)

            Else
                PfechaI = PDatFechaI
                PfechaF = Cl_FuncionesFecha.Fecha(PDatFechaI) & " 23:59:59"
                Call ResumirDetalleDetGraba(PstrEmpleado, PdatFecha, PfechaI, PfechaF, 1, PConsecutivo, PBytDescando)

                PfechaI = Cl_FuncionesFecha.Fecha(PDatFechaF) & " 00:00"
                PfechaF = PDatFechaF
                Call ResumirDetalleDetGraba(PstrEmpleado, PdatFecha, PfechaI, PfechaF, 4, PConsecutivo, PBytDescando)

            End If

        Catch ex As Exception

        End Try
    End Sub
    Public Sub ResumirDetalleDetGraba(ByVal PstrEmpleado As String, ByVal PDatFecha2 As Date, ByVal PDatFechaI As Date, ByVal PDatFechaF As Date, ByVal PbytInicio As Integer, ByVal PConsecutivo As Long, ByVal PBytDescando As Byte)
        Dim PintHoras As Double
        Dim PstrDiurnas As String
        Dim PstrNocturnas As String
        Dim PDatFecha1 As Date
        Try


            PDatFecha1 = Cl_FuncionesFecha.Fecha(PDatFechaI)
            PstrDiurnas = "OD"
            PstrNocturnas = "ON"
            If PBytDescando = 0 Then
                If Cl_FuncionesBD.GetDiaFestivo(PDatFecha1) = True Then
                    PstrDiurnas = "FD"
                    PstrNocturnas = "FN"
                End If

            End If


            PintHoras = Cl_FuncionesFecha.HorasNocturnasA(PDatFechaI, PDatFechaF)
            Call InsertarTiempoLabR(PstrEmpleado, PDatFecha2, PintHoras, PstrNocturnas, PbytInicio, PConsecutivo, PBytDescando)


            PintHoras = Cl_FuncionesFecha.HorasDiurnas(PDatFechaI, PDatFechaF)
            PbytInicio = PbytInicio + 1
            Call InsertarTiempoLabR(PstrEmpleado, PDatFecha2, PintHoras, PstrDiurnas, PbytInicio, PConsecutivo, PBytDescando)

            PintHoras = Cl_FuncionesFecha.HorasNocturnasB(PDatFechaI, PDatFechaF)
            PbytInicio = PbytInicio + 1
            Call InsertarTiempoLabR(PstrEmpleado, PDatFecha2, PintHoras, PstrNocturnas, PbytInicio, PConsecutivo, PBytDescando)
        Catch ex As Exception

        End Try

    End Sub
    Private Sub InsertarTiempoLab(ByVal PstrEmpleado As String, ByVal PdatFechaI As Date, ByVal PdatFechaF As Date)
        Dim Strsql As String
        Strsql = "INSERT INTO TblTiempoLaborado (IntEmpresa, IntAno, IntPeriodo, StrEmpleado,DatHoraI,DatHoraF)" & vbCrLf
        Strsql += "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Strsql += ",'" & PstrEmpleado & "'" & vbCrLf
        Strsql += ",'" & PdatFechaI & "'" & vbCrLf
        Strsql += ",'" & PdatFechaF & "'" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

    End Sub
    Private Sub InsertarTiempoLabR(ByVal PstrEmpleado As String, ByVal PdatFecha As Date, ByVal PintHoras As Double, ByVal PstrTipo As String, ByVal PIntPrioridad As Integer, ByVal PConsecutivo As Long, ByVal PBytDescando As Byte)
        Dim Strsql As String
        If PintHoras <> 0 Then
            Strsql = "INSERT INTO TblTiempoLaboradoR ( IntAno, IntPeriodo, StrEmpleado,DatFecha,IntConsecutivo,IntHoras,StrTipo,IntPrioridad, IntDescanso)" & vbCrLf
            Strsql += "SELECT " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += ",'" & PstrEmpleado & "'" & vbCrLf
            Strsql += ",'" & PdatFecha & "'" & vbCrLf
            Strsql += "," & PConsecutivo & vbCrLf
            Strsql += "," & PintHoras & vbCrLf
            Strsql += ",'" & PstrTipo & "'" & vbCrLf
            Strsql += "," & PIntPrioridad & vbCrLf
            Strsql += "," & PBytDescando & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        End If
    End Sub
    Private Sub XResumir(ByRef TblEmpleado As HgiComboTabla)
        Dim Strsql As String
        Dim Msg As String
        Dim PstrEmpleado As String
        Dim PDatFechaI As Date
        Dim PDatFechaF As Date
        Dim IntConsecutivo As Long
        Try



            Strsql = "Delete From TblTiempoLaboradoD"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "Delete From TblTiempoLaboradoR"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "SELECT StrEmpleado as Empleado" & vbCrLf
            Strsql += ",DatHoraI as HoraI" & vbCrLf
            Strsql += ",DatHoraF as HoraF" & vbCrLf
            Strsql += ",IntId as Id" & vbCrLf
            Strsql += "From TblTiempoLaborado" & vbCrLf
            Strsql += "WHERE IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "AND IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += Cl_FuncionesBD.GetCondCombo(TblEmpleado, "StrEmpleado")
            Strsql += "Order by StrEmpleado,DatHoraI" & vbCrLf




            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Dim J As Integer = 0
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            For J = 0 To Lector.Rows.Count - 1
                PstrEmpleado = CStr(Lector.Rows(J)("Empleado"))

                PDatFechaI = CDate(Lector.Rows(J)("HoraI"))
                PDatFechaF = CDate(Lector.Rows(J)("HoraF"))
                'If Abs(fecha(PDatFechaI) - fecha(PDatFechaF)) > 1 Then
                If DateDiff("d", PDatFechaI, PDatFechaF) > 1 Then
                    Msg = "Existe una Diferencia superior a dos dias entre fechas " & vbCrLf & vbCrLf
                    Msg += "Empleado " & PstrEmpleado & vbCrLf
                    Msg += "Fecha Inicial " & PDatFechaI & vbCrLf
                    Msg += "Fecha Final  " & PDatFechaF & vbCrLf
                    Cl_FuncionesForms.MensajeCritico(Msg)
                End If
                IntConsecutivo = CInt(Lector.Rows(J)("Id"))
                If PstrEmpleado = "71781802" Then
                    PstrEmpleado = PstrEmpleado
                End If

                Call ResumirDetalle(PstrEmpleado, PDatFechaI, PDatFechaF, IntConsecutivo, 0)

            Next J

        Catch ex As Exception

        End Try
    End Sub
    Private Sub LeerDetalleTurnosComando(ByRef Cmd As Cl_EjecutarSQL, PFechaInicial As Date, PFechaFinal As Date)
        Dim j As Integer
        Dim SqlUpdate As String
        Dim SqlInsert As String
        Dim SqlDelete As String
        Dim StrCondicion As String
        Cmd.da.UpdateCommand = Cmd.SqlUpdate
        Cmd.da.DeleteCommand = Cmd.SqlDelete
        Cmd.da.InsertCommand = Cmd.SqlInsert
        Dim Dias As Integer
        Dim Fecha As Date
        'Dias = PFechaFinal - PFechaInicial + 1
        Dias = Cl_FuncionesFecha.DiasEntreFechas(PFechaInicial, PFechaFinal, 1)
        Try

            Dim Param(Dias + 5) As Cl_VariablesGlobales.Parametro

            Dim CmdTipoD As New Cl_EjecutarSQL(1)
            Param(1).Campo = "Empresa"
            Param(2).Campo = "Ano"
            Param(3).Campo = "Periodo"
            Param(4).Campo = "Empleado"
            Param(5).Campo = "Puesto"

            Fecha = PFechaInicial
            For j = 1 To Dias
                Param(j + 5).Campo = "D" & Cl_FuncionesFecha.Dia(Fecha)
                Fecha = Cl_FuncionesFecha.SumaFecha(Fecha, DateInterval.Day, 1)
            Next




            'For j = 1 To Dias
            ''Param(j + 4).Campo = "D" & PDiaInicial + j - 1
            'Param(j + 4).Campo = "D" & j - 1
            'Next





            For j = 1 To UBound(Param)
                Try
                    Cl_FuncionesBD.GetDatosParametro(Param(j))
                    Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@" & Param(j).Campo, Param(j).Tipo, Param(j).Tamamo, Param(j).Campo))
                    Cmd.SqlInsert.Parameters.Add(New SqlClient.SqlParameter("@" & Param(j).Campo, Param(j).Tipo, Param(j).Tamamo, Param(j).Campo))
                    Cmd.SqlDelete.Parameters.Add(New SqlClient.SqlParameter("@" & Param(j).Campo, Param(j).Tipo, Param(j).Tamamo, Param(j).Campo))
                Catch ex As Exception

                End Try

            Next

            'Condicion de los comandos
            StrCondicion = " Where IntEmpresa=@Empresa" & vbCrLf
            StrCondicion += "And IntAno=@Ano" & vbCrLf
            StrCondicion += "And IntPeriodo=@Periodo" & vbCrLf
            StrCondicion += "And StrEmpleado=@Empleado" & vbCrLf
            StrCondicion += "And StrPuesto=@Puesto" & vbCrLf


            'Comando Update
            SqlUpdate = "Update TblTurnoLaboradoPeriodo " & vbCrLf
            SqlUpdate += "Set StrEmpleado=@Empleado" & vbCrLf
            SqlUpdate += ", StrPuesto=@Puesto" & vbCrLf
            'For j = PDiaInicial To PdiaFinal
            'SqlUpdate += ",IntDia" & j & "=@D" & j & vbCrLf
            'Next




            Fecha = PFechaInicial
            For j = 1 To Dias
                SqlUpdate += ",IntDia" & j & "=@D" & Cl_FuncionesFecha.Dia(Fecha) & vbCrLf
                Fecha = Cl_FuncionesFecha.SumaFecha(Fecha, DateInterval.Day, 1)
            Next


            SqlUpdate = SqlUpdate & StrCondicion
            Cmd.SqlUpdate.CommandText = SqlUpdate

            'Comando Insert
            SqlInsert = "Insert  into TblTurnoLaboradoPeriodo(IntEmpresa,IntAno,intPeriodo,StrEmpleado,StrPuesto"
            'For j = PDiaInicial To PdiaFinal
            For j = 1 To Dias
                SqlInsert += ",IntDia" & j
            Next
            SqlInsert += ")"
            SqlInsert += " Select @Empresa" & vbCrLf
            SqlInsert += ",@Ano" & vbCrLf
            SqlInsert += ",@Periodo" & vbCrLf
            SqlInsert += ",@Empleado" & vbCrLf
            SqlInsert += ",@Puesto" & vbCrLf
            'For j = 1 To Dias
            'SqlInsert += ",@D" & j
            'Next
            Fecha = PFechaInicial
            For j = 1 To Dias
                SqlInsert += ",@D" & Cl_FuncionesFecha.Dia(Fecha) & vbCrLf
                Fecha = Cl_FuncionesFecha.SumaFecha(Fecha, DateInterval.Day, 1)
            Next
            Cmd.SqlInsert.CommandText = SqlInsert

            'Comando Delete
            SqlDelete = "Delete From TblTurnoLaboradoPeriodo " & vbCrLf
            SqlDelete += StrCondicion & vbCrLf
            Cmd.SqlDelete.CommandText = SqlDelete

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    ''' <summary>
    ''' Obtiene el tiempo que va a laborar en el periodo.
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetTiempoXPeriodo(ByVal fechaI As DateTime) As Integer
        Dim StrSql As String = ""
        Dim cmd As Cl_EjecutarSQL
        cmd = New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim J As Integer = 0
        Dim Semanas As Integer = 0
        Try

            StrSql = "Select *" & vbCrLf
            StrSql += "from TblTiempoXPeriodo " & vbCrLf
            StrSql += "Where IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

            Lector = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)

            For J = 0 To Lector.Rows.Count - 1
                Dim fecha As DateTime = CDate(Lector.Rows(J)("DatFechaInicial"))
                Dim fechaF As DateTime = CDate(Lector.Rows(J)("DatFechaFinal"))
                If CDate(Lector.Rows(J)("DatFechaFinal")) >= fechaI And CDate(Lector.Rows(J)("DatFechaInicial")) <= fechaI Then
                    Semanas = Semanas
                    Exit For
                End If
                Semanas += 1
            Next

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

        Return Semanas

    End Function
    ''' <summary>
    ''' Obtiene el número de semanas que tiene el calendario
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetSemanasXPeriodo() As Integer
        Dim StrSql As String = ""
        Dim cmd As Cl_EjecutarSQL
        cmd = New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim J As Integer = 0
        Dim Semanas As Integer = 0
        Try

            StrSql = "Select *" & vbCrLf
            StrSql += "from TblTiempoXPeriodo " & vbCrLf
            StrSql += "Where IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

            Lector = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            Semanas = Lector.Rows.Count
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

        Return Semanas

    End Function
    ''' <summary>
    ''' Obtiene el tiempo de descanso y se los resta a la hora final del turno.
    ''' </summary>
    ''' <param name="PDatFechaF">Fecha final del turno</param>
    ''' <param name="PstrEmpleado">Nit del empleado</param>
    ''' <remarks></remarks>
    Private Sub GetDescansoTurno(ByRef PDatFechaF As Date, ByVal PstrEmpleado As String)
        Dim StrSql As String = ""
        Dim cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim Lector As DataTable = New DataTable
        Dim j As Integer = 0
        Dim fecha As DateTime

        fecha = PDatFechaF

        StrSql = "Select IntTiempo as tiempo" & vbCrLf
        StrSql += "from TblTurnos " & vbCrLf
        StrSql += "left join TblEmpleados on TblTurnos.IntIdTurno=TblEmpleados.IntTurno" & vbCrLf
        StrSql += "Where TblEmpleados.StrIdEmpleado='" & PstrEmpleado & "'" & vbCrLf

        Lector = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
        If Lector.Rows.Count > 0 Then
            For j = 0 To Lector.Rows.Count - 1
                PDatFechaF = fecha.AddMinutes(-Lector.Rows(j)("tiempo"))
            Next
        End If
    End Sub
    ''' <summary>
    ''' Obtiene los festivos que tiene el periodo por semana
    ''' </summary>
    ''' <param name="semana">Número del registros de la semana</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetFestivosXPeriodo(ByVal semana As Integer) As Integer
        Dim StrSql As String = ""
        Dim cmd As Cl_EjecutarSQL
        cmd = New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim J As Integer = 0
        Dim festivos As Integer = 0
        Try

            StrSql = "Select IntFestivos as festivos" & vbCrLf
            StrSql += "from TblTiempoXPeriodo " & vbCrLf
            StrSql += "Where IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

            Lector = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)

            If Lector.Rows.Count > 0 Then
                For J = 0 To Lector.Rows.Count - 1
                    If semana = J Then
                        festivos = Lector.Rows(J)("festivos")
                    End If
                Next
            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

        Return festivos

    End Function
    Public Sub ActulizaHorasBaseTurno()
        Dim StrSql As String = ""
        Dim cmd As Cl_EjecutarSQL
        cmd = New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim J As Integer = 0
        Dim DatFechaI As Date
        Dim DatFechaF As Date

        Try

            StrSql = "Select IntIdTurno as IdTurno" & vbCrLf
            StrSql += ", IntHoraI as HoraI " & vbCrLf
            StrSql += ", IntHoraf as HoraF " & vbCrLf
            StrSql += "from TblTurnos " & vbCrLf


            Lector = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)

            If Lector.Rows.Count > 0 Then
                For J = 0 To Lector.Rows.Count - 1
                    StrSql = " update tblTurnos" & vbCrLf

                    DatFechaI = Date.Now.Date & " " & cmd.ds.Tables("TB1").Rows(J)("HoraI")
                    DatFechaF = Date.Now.Date & " " & cmd.ds.Tables("TB1").Rows(J)("HoraF")

                    If cmd.ds.Tables("TB1").Rows(J)("HoraI") > cmd.ds.Tables("TB1").Rows(J)("HoraF") Then
                        DatFechaF = Date.Now.Date.AddDays(1) & " " & cmd.ds.Tables("TB1").Rows(J)("HoraF")
                    End If

                    StrSql += " set IntTiempoTurno = " & (DateDiff(DateInterval.Minute, DatFechaI, DatFechaF)) / 60 & vbCrLf
                    StrSql += " Where IntIdTurno =" & cmd.ds.Tables("TB1").Rows(J)("IdTurno") & vbCrLf
                    Cl_Funciones.EjecutaInstruccion(StrSql, True)
                Next
            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Public Function GeneraNovedadesFactura() As Boolean

        Dim StrSql As String = ""
        Dim j As Integer
        Dim Fecha, FechaInicial, FechaFinal As Date
        Dim Dias As Integer
        Dim cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim i As Integer = 0
        Try

            FechaInicial = Cl_VariablesGlobales.FechaInicial
            FechaFinal = Cl_VariablesGlobales.FechaFinal

            Dias = Cl_FuncionesFecha.DiasEntreFechas(Cl_VariablesGlobales.FechaInicial, Cl_VariablesGlobales.FechaFinal, 1)


            StrSql = "Select Tercero,Ano,SUM(TiempoTurno) as TiempoTurno" & vbCrLf
            StrSql += " from (" & vbCrLf
            Fecha = Cl_VariablesGlobales.FechaInicial
            For j = 1 To Dias
                If j > 1 Then
                    StrSql += "Union All " & vbCrLf
                End If
                StrSql += "Select TblTerceros.StrIdTercero as Tercero " & vbCrLf
                StrSql += ",TblTurnoLaboradoPeriodo.IntAno as Ano" & vbCrLf
                StrSql += ",TblTurnos.IntTiempoTurno  as TiempoTurno" & vbCrLf
                StrSql += "from TblTurnoLaboradoPeriodo" & vbCrLf
                StrSql += "inner join TblCalendarioNom on TblTurnoLaboradoPeriodo.IntPeriodo=TblCalendarioNom.IntPeriodo and TblTurnoLaboradoPeriodo.IntAno=TblCalendarioNom.IntAno" & vbCrLf
                StrSql += "inner join TblTurnos on TblTurnos.IntIdTurno=TblTurnoLaboradoPeriodo.IntDia" & j & vbCrLf
                StrSql += "inner join TblEmpleados on TblTurnoLaboradoPeriodo.strEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
                StrSql += "inner join TblPuesto on TblPuesto.StrIdPuesto=TblEmpleados.StrPuesto" & vbCrLf
                StrSql += "inner join TblTerceros on TblTerceros.StrIdTercero=TblPuesto.StrTercero" & vbCrLf
                StrSql += "Where TblTurnoLaboradoPeriodo.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrSql += "and TblTurnoLaboradoPeriodo.IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
                StrSql += "and TblCalendarioNom.IntMes=" & Cl_VariablesGlobales.MesActual & vbCrLf
                StrSql += "and IntBaseFactura=1" & vbCrLf
                StrSql += Cl_FuncionesBD.GetCondCombo(forma.TblPuesto, "StrPuesto") & vbCrLf
            Next
            StrSql += ")" & vbCrLf
            StrSql += "Total " & vbCrLf
            StrSql += "group by Tercero,Ano" & vbCrLf

            Lector = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)

            If Lector.Rows.Count > 0 Then
                For i = 0 To Lector.Rows.Count - 1

                    StrSql = "delete From TblNovedadesDocumentos" & vbCrLf
                    StrSql += "Where Strtercero='" & Lector.Rows(i)("Tercero") & "'" & vbCrLf
                    StrSql += "and StrSerie=" & Cl_VariablesGlobales.MesActual & vbCrLf
                    StrSql += "and StrDoc='" & forma.TblPuesto.TxtClave.Text & "'" & vbCrLf
                    Cl_Funciones.EjecutaInstruccion(StrSql, 1)


                    StrSql = "insert into tblnovedadesDocumentos(Tipo,IntEmpresa,Strtercero,StrDoc,StrDocumentoRef,StrProducto,StrSerie,IntCantidad,DatFecha,DatFechaI,DatFechaF,IntOrigen)" & vbCrLf
                    StrSql += "select 1" & vbCrLf
                    StrSql += "," & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                    StrSql += ",'" & Lector.Rows(i)("Tercero") & "'" & vbCrLf
                    StrSql += ",'" & forma.TblPuesto.TxtClave.Text & "'" & vbCrLf
                    StrSql += ",0" & vbCrLf
                    StrSql += ",'" & Cl_FuncionesBD.GetEmpresaCampoString("StrNovedadProducto") & "'" & vbCrLf
                    StrSql += "," & Cl_VariablesGlobales.MesActual & vbCrLf
                    StrSql += "," & Lector.Rows(i)("TiempoTurno") & vbCrLf
                    StrSql += ",'" & Cl_VariablesGlobales.FechaInicial & "'" & vbCrLf
                    StrSql += ",'" & Cl_VariablesGlobales.AgnoActual & "-" & Cl_VariablesGlobales.MesActual & "-01'" & vbCrLf
                    StrSql += ",'" & Cl_FuncionesFecha.UltimaFechaMes(Cl_VariablesGlobales.MesActual, True) & "'" & vbCrLf
                    StrSql += ",1" & vbCrLf


                    Cl_Funciones.EjecutaInstruccion(StrSql, 1)
                Next
            End If

            Return True

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Return False
        End Try
    End Function

    Public Sub CargarTurnoLaboradoPeriodo(ByVal Year As Integer, ByVal Periodo As Integer)
        Dim Strsql As String
        Dim J As Integer
        Try
            Strsql = "Insert into TblTurnoLaboradoPeriodo ( IntEmpresa ,IntAno  ,IntPeriodo ,StrEmpleado ,StrPuesto  "
            For J = 1 To 31
                Strsql += " ,IntDia" & J & vbCrLf
            Next
            Strsql += "  )" & vbCrLf
            Strsql += "Select " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "," & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += ",StrEmpleado " & vbCrLf
            Strsql += ",StrPuesto " & vbCrLf
            For J = 1 To 31
                Strsql += " ,IntDia" & J & vbCrLf
            Next
            Strsql += "From TblTurnoLaboradoPeriodo" & vbCrLf
            Strsql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntAno = " & Year & vbCrLf
            Strsql += " and IntPeriodo = " & Periodo & vbCrLf

            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            LeerDetalleTurnoPeriodo()

        Catch ex As Exception

        End Try
    End Sub

End Class
