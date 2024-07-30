Imports FworkHgi
Public Class Ctrl_FrmCesantiasAnt
    Public Shared Dias As Integer = 0
    Public Shared Cesantias As String = ""
    Public Shared Intereses As String = ""
    Public Shared DiasVariables As Boolean = False
    Public Shared Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
    Public Shared DiasInteres As Integer


    ''' <summary>
    ''' Graba los valores de las cesantias e intereses anticipados
    ''' </summary>
    ''' <param name="Empleado">Cedula Empleado</param>
    ''' <param name="Fecha">fecha Corte</param>
    ''' <returns>guardado exitoso</returns>
    ''' <remarks></remarks>
    Public Shared Function Grabar(ByVal Empleado As HgiComboTabla, Fecha As DateTime, Anticipo As Integer) As Boolean

        Dim Strsql As String = ""
        Dim Strsql1 As String = ""
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable

        Try
            Strsql1 += "SELECT  SUM(IntValor) as valorcesantias" & vbCrLf
            Strsql1 += ",Sum(IntIntereses)as valorIntereses" & vbCrLf
            Strsql1 += ",Sum(IntDias)as valorDias" & vbCrLf
            Strsql1 += "FROM TblCesantiasAnt" & vbCrLf
            Strsql1 += "Where StrEmpleado = '" & Empleado.TxtClave.Text & " '" & vbCrLf
            Strsql1 += "AND IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql1 += "AND IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Lector = Cmd.SelectSql(Strsql1)

            Strsql = "INSERT INTO TblCesantiasAnt (IntEmpresa,IntAno,StrEmpleado, IntContrato, DatFecha,IntDias,IntValor)" & vbCrLf
            Strsql += "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "," & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += ",TblEmpleados.StrIdEmpleado" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntContrato" & vbCrLf
            Strsql += ",'" & Fecha & "'" & vbCrLf
            Strsql += ",'" & Dias & "'" & vbCrLf
            Strsql += ",'" & Anticipo & "'" & vbCrLf
            Strsql += "From TblEmpleados" & vbCrLf
            Strsql += "INNER JOIN TblEmpleadosContratos  ON TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato " & vbCrLf
            Strsql += "WHERE TblEmpleados.IntEstado = 1" & vbCrLf
            Strsql += "and StrEmpleado = '" & Empleado.TxtClave.Text & " '" & vbCrLf
            Strsql += "And TblEmpleadosContratos.StrTipoCotizante not in ('12','19')" & vbCrLf
            Strsql += "And TblEmpleados.IntRegimen in (Select IntIdRegimen From TblRegimenLab" & vbCrLf
            Strsql += "Where IntCesantias = 1)" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)


            Strsql = "UPDATE TblCesantiasAnt" & vbCrLf
            If Lector.Rows.Count > 0 And Lector.Rows.Item(0).IsNull("valorcesantias") = False Then
                Strsql += "SET IntIntereses = round(TblCesantiasAnt.IntValor * " & DiasInteres & " * 0.12 / 360,0)" & vbCrLf
            Else
                Strsql += "Set IntIntereses = round(TblCesantiasAnt.IntValor * TblAcumulado.IntDiasF * 0.12 / 360,0)" & vbCrLf

            End If
            Strsql += "FROM TblCesantiasAnt" & vbCrLf
            Strsql += "INNER JOIN TblAcumulado On TblCesantiasAnt.StrEmpleado = TblAcumulado.StrEmpleado" & vbCrLf
            Strsql += "INNER JOIN TblEmpleados On TblCesantiasAnt.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
            Strsql += "Where TblCesantiasAnt.StrEmpleado = '" & Empleado.TxtClave.Text & " '" & vbCrLf
            Strsql += "AND DatFecha='" & Fecha & "'" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Grabar = True
        Catch ex As Exception
            Grabar = False
        End Try
    End Function


    Public Shared Sub liquidacionCesantias(ByVal CboEmpleado As HgiComboTabla, fecha As DateTime)
        Dim Strsql As String = ""
        Dim Strsql1 As String = ""
        Dim Strsql2 As String = ""
        Dim Strsql3 As String = ""
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim Lector1 As New DataTable
        Dim cesantiasAnt As Integer
        Dim BytCesantiasAuxTte As Byte
        Dim SubTransporte As Double
        Dim SalarioMinimo As Double
        Dim DatFechaUltimaLiq As Date


        Try

            SalarioMinimo = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntSalarioMinimo")
            SubTransporte = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntSubTransporte")
            BytCesantiasAuxTte = Cl_FuncionesBD.GetEmpresaCampoByte("IntCesantiasAuxTte")

            Strsql = "UPDATE TblAcumulado SET IntDiasLaborados = intdiasF" & vbCrLf
            Strsql += "Where StrEmpleado = '" & CboEmpleado.TxtClave.Text & " '" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "UPDATE TblAcumulado SET IntDiasF = 360" & vbCrLf
            Strsql = Strsql & " Where intDiasF > 360" & vbCrLf
            Strsql += "and StrEmpleado = '" & CboEmpleado.TxtClave.Text & " '" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "UPDATE TblAcumulado SET IntDiasLaborados = (cast(IntDiasF as Real) / 360) * tblregimenLab.intdiascesantias" & vbCrLf
            Strsql += "From TblAcumulado" & vbCrLf
            Strsql += "INNER JOIN TblEmpleados ON TblAcumulado.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
            Strsql += "INNER JOIN TblRegimenLab ON TblEmpleados.IntRegimen = TblRegimenLab.IntIdRegimen" & vbCrLf
            Strsql += "Where StrEmpleado = '" & CboEmpleado.TxtClave.Text & " '" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            If BytCesantiasAuxTte = 1 Then
                Strsql = "UPDATE TblAcumulado" & vbCrLf
                Strsql += "Set IntValor1 = IntValor1 + " & SubTransporte & vbCrLf
                Strsql += "From TblAcumulado" & vbCrLf
                Strsql += "INNER JOIN TblEmpleados ON TblAcumulado.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
                Strsql += "INNER JOIN TblEmpleadosContratos ON TblEmpleados.StridEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato" & vbCrLf
                Strsql += "Where IntEmpresaE = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Strsql += "And TblEmpleados.intpagatransporte = 1" & vbCrLf
                Strsql += "And intsalarioActual  < " & SalarioMinimo * 2 & vbCrLf
                Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            End If


            Strsql1 += "SELECT  SUM(IntValor) as valorcesantias" & vbCrLf
            Strsql1 += ",Sum(IntIntereses)as valorIntereses" & vbCrLf
            Strsql1 += ",Sum(IntDias) as valorDias" & vbCrLf
            Strsql1 += ",MAX(DatFecha) as Fecha " & vbCrLf
            Strsql1 += "FROM TblCesantiasAnt" & vbCrLf
            Strsql1 += "Where StrEmpleado = '" & CboEmpleado.TxtClave.Text & " '" & vbCrLf
            Strsql1 += "AND IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql1 += "AND IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Lector = Cmd.SelectSql(Strsql1)

            If Lector.Rows.Count > 0 And Lector.Rows.Item(0).IsNull("valorcesantias") = False Then
                'Strsql3 += "Select round(TblAcumulado.IntValor1 * (TblAcumulado.IntDiasF -" & Lector.Rows.Item(0).Item("valorDias") & ") * 0.12 / 360,0) As Intereses" & vbCrLf
                cesantiasAnt = Lector.Rows.Item(0).Item("valorcesantias")
                DatFechaUltimaLiq = Lector.Rows.Item(0).Item("Fecha")
                DiasInteres = (Cl_FuncionesFecha.MesesEntreFechas(DatFechaUltimaLiq, fecha, 0) * 30)
            End If

            Strsql2 += "Select Round((TblAcumulado.IntValor1 /30) * IntDiasLaborados ,0) As Cesantias" & vbCrLf
            Strsql2 += "FROM TblAcumulado" & vbCrLf
            Strsql2 += "Where StrEmpleado = '" & CboEmpleado.TxtClave.Text & " '" & vbCrLf
            Lector1 = Cmd.SelectSql(Strsql2)

            If Lector1.Rows.Count > 0 Then
                Cesantias = Lector1.Rows.Item(0).Item("Cesantias") - cesantiasAnt
                If DiasInteres > 0 Then
                    Strsql3 += "Select round(" & Cesantias & " * " & DiasInteres & " * 0.12 / 360,0) As Intereses" & vbCrLf
                Else
                    Strsql3 += "Select round(" & Cesantias & " * TblAcumulado.IntDiasF * 0.12 / 360,0) As Intereses" & vbCrLf
                End If

                Strsql3 += "FROM TblAcumulado" & vbCrLf
                Strsql3 += "Where StrEmpleado = '" & CboEmpleado.TxtClave.Text & " '" & vbCrLf
                Lector1 = Cmd.SelectSql(Strsql3)

                Intereses = Lector1.Rows.Item(0).Item("Intereses").ToString()
            Else
                Cesantias = 0
                Intereses = 0
            End If

        Catch ex As Exception
            Cl_FuncionesForms.MensajeAdvertencia(ex.Message)
        End Try


    End Sub
	''' <summary>
	''' calcula la fecha de ingreso del empleado
	''' </summary>
	''' <param name="CboEmpleado">empleados</param>
	''' <param name="Fechafin">fecha ingresada en el sistema</param>
	''' <returns>fecha inicial para realizar la liquidacion</returns>
	''' <remarks></remarks>
	Public Shared Function fechaInicial(ByVal CboEmpleado As HgiComboTabla, Fechafin As DateTime) As DateTime
		Dim Strsql As String
		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Strsql = "SELECT datFecIngreso" & vbCrLf
		Strsql += "FROM tblempleadoscontratos" & vbCrLf
		If CboEmpleado.TxtClave.Text <> "*" Then
			Strsql += "Where StrEmpleado = '" & CboEmpleado.TxtClave.Text & " '" & vbCrLf
		End If
		Lector = Cmd.SelectSql(Strsql)
		If Lector.Rows.Count > 0 Then
			Dim J As Integer
			J = 0
			For J = 0 To Lector.Rows.Count - 1
				Dim Fecha As DateTime = CType(Lector.Rows(J)("datFecIngreso"), DateTime)
				If Fecha < CType(Cl_VariablesGlobales.AgnoActual & "-01-01", DateTime) Then
					fechaInicial = CType(Cl_VariablesGlobales.AgnoActual & "-01-01", DateTime)
				Else
					fechaInicial = Fecha
				End If
			Next J
			Dias = Cl_FuncionesFecha.DiasEntreFechasMes(fechaInicial, Fechafin, 1)
		End If
	End Function
    Public Shared Function LlenarGrid(ByVal CboEmpleado As HgiComboTabla) As DataTable

        Dim StrSql As String

        StrSql = " select IntEmpresa as Empresa" & vbCrLf
        StrSql += ",IntAno as Ano" & vbCrLf
        StrSql += ",StrEmpleado as Empleado" & vbCrLf
        StrSql += ",IntContrato as Contrato" & vbCrLf
        StrSql += ",DatFecha as Fecha" & vbCrLf
        StrSql += ",IntValor as Cesantias" & vbCrLf
        StrSql += ",IntIntereses as Intereses" & vbCrLf
        StrSql += "From TblCesantiasAnt " & vbCrLf
        StrSql += "Where StrEmpleado= '" & CboEmpleado.TxtClave.Text & "'" & vbCrLf
        StrSql += "AND IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
        StrSql += " AND intContrato= " & Cl_FuncionesBD.GetEmpleadoCampoInteger(CboEmpleado.TxtClave.Text, "IntContratoActual") & vbCrLf

        LlenarGrid = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)

    End Function

    Public Shared Sub Eliminar()
        Cmd.GrabarGrid(True)
    End Sub

End Class
