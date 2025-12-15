Imports System.Threading
Imports System.Globalization

Public Class Cl_FuncionesTareasProgramadas

    Dim cmd As New Cl_EjecutarSQL

    ''' <summary>
    ''' Constructor de la clase
    ''' </summary>
    Public Sub New()

    End Sub



    ''' <summary>
    ''' Obtiene las tareas programadas activas para ejecución en la fecha actual
    ''' </summary>
    ''' <returns>tabla de datos</returns>
	Public Function ObtenerActivasEjecucion() As DataTable
		Dim StrSql As String = ""
		Dim Lector As New DataTable
		Dim dt As New DataTable
		Dim i As Integer = 0
		Try
			Cl_Versiones.EstablecerConfiguracionRegional()


			StrSql = "SELECT TblTareas.StrIdTarea as Codigo" & vbCrLf
			StrSql += ",TblTareas.StrIdTipoTarea as IdTipo" & vbCrLf
			StrSql += ",TblTareas.StrIdFrecuencia as IdFrecuencia" & vbCrLf
			StrSql += ",TblTareas.StrDescripcion as Descripcion" & vbCrLf
			StrSql += ",TblTareas.IntEstado as Estado" & vbCrLf
			StrSql += ",TblTareas.IntAplicacion as IdAplicativo" & vbCrLf
			StrSql += ",TblTareas.StrUsuario as Usuario" & vbCrLf
			StrSql += ",TblTareas.IntNotificaLog as NotificaLog" & vbCrLf
			StrSql += ",TblTareas.IntRegistrosPorUsuario as RegistrosPorUsuario" & vbCrLf
			StrSql += ",TblTareas.IntRegistrosPorTercero as RegistrosPorTercero" & vbCrLf
			StrSql += ",TblTareas.DatFecha as Fecha" & vbCrLf
			StrSql += ",TblTareas.DatFechaUltEjec as FechaUltEjec" & vbCrLf
			StrSql += ",TblTareas.DatFechaProxEjec as FechaProxEjec" & vbCrLf
			StrSql += "FROM TblTareas" & vbCrLf
			StrSql += "WHERE TblTareas.IntEstado = 1" & vbCrLf
			StrSql += "ORDER BY TblTareas.DatFechaProxEjec" & vbCrLf
			cmd = New Cl_EjecutarSQL(1)
			dt = cmd.SelectSqlDataSet(StrSql, "TblTareas").Tables("TblTareas")

			If dt.Rows.Count > 0 Then
				For i = 0 To dt.Rows.Count - 1
					ActualizarEjecucion(dt.Rows(i)("Codigo").ToString(), dt.Rows(i)("FechaUltEjec"), False)
				Next
			End If

			StrSql = "SELECT TblTareas.StrIdTarea as Codigo" & vbCrLf
			StrSql += ",TblTareas.StrIdTipoTarea as IdTipo" & vbCrLf
			StrSql += ",TblTareas.StrIdFrecuencia as IdFrecuencia" & vbCrLf
			StrSql += ",TblTareas.StrDescripcion as Descripcion" & vbCrLf
			StrSql += ",TblTareas.IntEstado as Estado" & vbCrLf
			StrSql += ",TblTareas.IntAplicacion as IdAplicativo" & vbCrLf
			StrSql += ",TblTareas.StrUsuario as Usuario" & vbCrLf
			StrSql += ",TblTareas.IntNotificaLog as NotificaLog" & vbCrLf
			StrSql += ",TblTareas.IntRegistrosPorUsuario as RegistrosPorUsuario" & vbCrLf
			StrSql += ",TblTareas.IntRegistrosPorTercero as RegistrosPorTercero" & vbCrLf
			StrSql += ",TblTareas.DatFecha as Fecha" & vbCrLf
			StrSql += ",TblTareas.DatFechaUltEjec as FechaUltEjec" & vbCrLf
			StrSql += ",TblTareas.DatFechaProxEjec as FechaProxEjec" & vbCrLf
			StrSql += "FROM TblTareas" & vbCrLf
			StrSql += "WHERE TblTareas.IntEstado = 1" & vbCrLf
			StrSql += "AND (TblTareas.DatFechaProxEjec BETWEEN '" & Date.Now.Date & " 00:00:00" & "' AND '" & Date.Now.Date & " 23:59:00')" & vbCrLf
			StrSql += "ORDER BY TblTareas.DatFechaProxEjec" & vbCrLf
			cmd = New Cl_EjecutarSQL(1)
			Lector = cmd.SelectSqlDataSet(StrSql, "TblTareas").Tables("TblTareas")


		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
		Return Lector
	End Function


    ''' <summary>
    ''' Obtiene los parámetros de las tareas programadas activas para ejecución en la fecha actual
    ''' </summary>
    ''' <returns>tabla de datos</returns>
    Public Function ObtenerParametrosEjecucion() As DataTable
        Dim StrSql As String = ""
        Dim Lector As New DataTable

        Try
            Cl_Versiones.EstablecerConfiguracionRegional()

            StrSql = "SELECT TblTareasParametros.StrIdTarea as Codigo" & vbCrLf
            StrSql += ",TblTareasParametros.IntIdParametro as IdParametro" & vbCrLf
            StrSql += ",TblTareasParametros.StrValor as Valor" & vbCrLf
            StrSql += ",TblTareasTiposParametros.StrParametro" & vbCrLf
            StrSql += ",TblTareasTiposParametros.StrTipoDato" & vbCrLf
            StrSql += "FROM TblTareas" & vbCrLf
            StrSql += "INNER JOIN TblTareasParametros ON TblTareas.StrIdTarea = TblTareasParametros.StrIdTarea" & vbCrLf
            StrSql += "INNER JOIN TblTareasTiposParametros ON TblTareasParametros.IntIdParametro = TblTareasTiposParametros.IntIdParametro" & vbCrLf
            StrSql += "WHERE TblTareas.IntEstado = 1" & vbCrLf
            StrSql += "AND (TblTareas.DatFechaProxEjec BETWEEN '" & Date.Now.Date & " 00:00:00" & "' AND '" & Date.Now.Date & " 23:59:00')" & vbCrLf
            StrSql += "ORDER BY TblTareas.DatFechaProxEjec" & vbCrLf

            cmd = New Cl_EjecutarSQL(1)
            Lector = cmd.SelectSqlDataSet(StrSql, "TblTareasParametros").Tables("TblTareasParametros")


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
        Return Lector

    End Function

    ''' <summary>
    ''' Obtiene los correos electrónicos de las tareas programadas activas para ejecución en la fecha actual
    ''' </summary>
    ''' <returns>tabla de datos</returns>
    Public Function ObtenerEmailsEjecucion() As DataTable
        Dim StrSql As String = ""

        Dim Lector As DataTable = New DataTable
        Dim LectorTerc As New DataTable
        Try
            Cl_Versiones.EstablecerConfiguracionRegional()

            ' obtiene los email de los usuarios
            StrSql = "SELECT TblTareas.StrIdTarea as CodigoTarea" & vbCrLf
            StrSql += ",TblTareasEmailUsuarios.StrIdUsuario as UsuarioTercero" & vbCrLf
            StrSql += ",TblUsuarios.StrMail as Email" & vbCrLf
            StrSql += ",1 as Tipo" & vbCrLf ' tipo usuario
            StrSql += "FROM TblTareas" & vbCrLf
            StrSql += "INNER JOIN TblTareasEmailUsuarios ON TblTareas.StrIdTarea = TblTareasEmailUsuarios.StrIdTarea" & vbCrLf
            StrSql += "INNER JOIN TblUsuarios ON TblTareasEmailUsuarios.StrIdUsuario = TblUsuarios.StrIdUsuario" & vbCrLf
            StrSql += "WHERE TblTareas.IntEstado = 1" & vbCrLf
            StrSql += "AND TblUsuarios.IntEstadoUsuario = 1" & vbCrLf
            StrSql += "AND (TblTareas.DatFechaProxEjec BETWEEN '" & Date.Now.Date & " 00:00:00" & "' AND '" & Date.Now.Date & " 23:59:00')" & vbCrLf
            StrSql += "ORDER BY TblTareas.DatFechaProxEjec" & vbCrLf

            cmd = New Cl_EjecutarSQL(1)
            Dim LectorUsr As DataTable = cmd.SelectSqlDataSet(StrSql, "TblTareasEmailUsuarios").Tables("TblTareasEmailUsuarios")

            ' obtiene los email de los terceros
            StrSql = "SELECT TblTareas.StrIdTarea as CodigoTarea" & vbCrLf
            StrSql += ",TblTareasEmailTerceros.StrIdTercero as UsuarioTercero" & vbCrLf
            StrSql += ",TblTerceros.StrMail as Email" & vbCrLf
            StrSql += ",2 as Tipo" & vbCrLf ' tipo tercero
            StrSql += "FROM TblTareas" & vbCrLf
            StrSql += "INNER JOIN TblTareasEmailTerceros ON TblTareas.StrIdTarea = TblTareasEmailTerceros.StrIdTarea" & vbCrLf
            StrSql += "INNER JOIN TblTerceros ON TblTareasEmailTerceros.StrIdTercero = TblTerceros.StrIdTercero" & vbCrLf
            StrSql += "WHERE TblTareas.IntEstado = 1" & vbCrLf
            StrSql += "AND TblTerceros.IntTEstado = 1" & vbCrLf
            StrSql += "AND (TblTareas.DatFechaProxEjec BETWEEN '" & Date.Now.Date & " 00:00:00" & "' AND '" & Date.Now.Date & " 23:59:00')" & vbCrLf
            StrSql += "ORDER BY TblTareas.DatFechaProxEjec" & vbCrLf

            cmd = New Cl_EjecutarSQL(1)
            LectorTerc = cmd.SelectSqlDataSet(StrSql, "TblTareasEmailTerceros").Tables("TblTareasEmailTerceros")

            ' genera la tabla consolidada
            Lector = LectorUsr.Clone()
            Lector.Merge(LectorUsr)
            Lector.Merge(LectorTerc)


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)

        End Try
        Return Lector

    End Function


    ''' <summary>
    ''' Actualiza las fechas de próxima y última ejecución de una tarea
    ''' </summary>
    ''' <param name="codigo_tarea">código de la tarea</param>
    ''' <param name="fecha_ultima_ejecucion">fecha de última ejecución</param>
    ''' <returns>fecha de próxima ejecución</returns>
    Public Function ActualizarEjecucion(codigo_tarea As String, fecha_ultima_ejecucion As DateTime?, Optional rango_fecha As Boolean = True) As DateTime
        Dim StrSqlSelect As String = String.Empty
        Dim StrSqlUpdate As String = String.Empty

        Try
            Cl_Versiones.EstablecerConfiguracionRegional()
            StrSqlSelect = "SELECT TblTareasProgramacion.StrIdTarea as Codigo" & vbCrLf
            StrSqlSelect += ",TblTareasProgramacion.IntPeriodicidad as Periodicidad" & vbCrLf
            StrSqlSelect += ",TblTareasProgramacion.DatHoraInicial as HoraInicial" & vbCrLf
            StrSqlSelect += ",TblTareasProgramacion.DatHoraFinal as HoraFinal" & vbCrLf
            StrSqlSelect += ",TblTareas.StrIdFrecuencia as IdFrecuencia" & vbCrLf
            StrSqlSelect += ",TblTareas.DatFecha as Fecha" & vbCrLf
            StrSqlSelect += ",TblTareas.DatFechaUltEjec as FechaUltEjec" & vbCrLf
            StrSqlSelect += "FROM TblTareas" & vbCrLf
            StrSqlSelect += "INNER JOIN TblTareasProgramacion ON TblTareas.StrIdTarea = TblTareasProgramacion.StrIdTarea" & vbCrLf
            StrSqlSelect += "WHERE TblTareas.IntEstado = 1" & vbCrLf

            If rango_fecha Then
                StrSqlSelect += "AND (TblTareas.DatFechaProxEjec BETWEEN '" & Date.Now.Date & " 00:00:00" & "' AND '" & Date.Now.Date & " 23:59:00')" & vbCrLf
            End If

            StrSqlSelect += "AND TblTareas.StrIdTarea = '" & codigo_tarea & "'" & vbCrLf
            StrSqlSelect += "ORDER BY TblTareasProgramacion.IntPeriodicidad" & vbCrLf

            cmd = New Cl_EjecutarSQL(1)
            Dim Programacion As DataTable = cmd.SelectSqlDataSet(StrSqlSelect, "TblTareasProgramacion").Tables("TblTareasProgramacion")

            If (Programacion.Rows.Count > 0) Then

                ' valida si la tarea ya tuvo ejecución
                If Not fecha_ultima_ejecucion.HasValue Then
                    fecha_ultima_ejecucion = Programacion.Rows(0)("Fecha")
                End If

                Dim fecha_proxima_ejecucion As DateTime = CalcularProxEjecucion(Programacion, fecha_ultima_ejecucion)

                'Actualiza la fecha de la próxima y última ejecución en la base de datos
                StrSqlUpdate = "UPDATE TblTareas" & vbCrLf
                StrSqlUpdate += "SET DatFechaProxEjec = '" + fecha_proxima_ejecucion & "'" & vbCrLf
                StrSqlUpdate += ", DatFechaUltEjec = '" + fecha_ultima_ejecucion & "'" & vbCrLf
                StrSqlUpdate += "WHERE StrIdTarea = '" + codigo_tarea & "'" & vbCrLf

                Cl_Funciones.EjecutaInstruccion(StrSqlUpdate, 0)

                Return fecha_proxima_ejecucion

            End If

            Return Nothing

        Catch ex As Exception

        End Try

    End Function

    ''' <summary>
    ''' Calcula la próxima ejecución de una tarea programada
    ''' </summary>
    ''' <param name="programacion">datos de programación de la tarea</param>
    ''' <param name="fecha_ult_ejecucion">fecha última ejecución de la tarea</param>
    ''' <returns>fecha próxima ejecución de la tarea</returns>
    Public Function CalcularProxEjecucion(programacion As DataTable, fecha_ult_ejecucion As DateTime?) As DateTime

        Try
            Cl_Versiones.EstablecerConfiguracionRegional()
            Dim fecha_proxima_ejecucion As New DateTime
            Dim mes As Integer = 0
            Dim anyo As Integer = 0

            If programacion.Rows.Count > 0 Then
                Dim fecha_ultima_ejecucion As New DateTime
                Dim fecha_actual As DateTime = DateTime.Now
                Dim fecha_ejecucion_inicial As DateTime = Convert.ToDateTime(programacion.Rows(0)("HoraInicial"))
                Dim fecha_ejecucion_final As DateTime? = Nothing

                If Not programacion.Rows(0)("HoraFinal").ToString().Equals(String.Empty) Then
                    fecha_ejecucion_final = Convert.ToDateTime(programacion.Rows(0)("HoraFinal"))
                End If

                Dim hora_inicial As New TimeSpan(fecha_ejecucion_inicial.Hour, fecha_ejecucion_inicial.Minute, 0)
                Dim hora_final As TimeSpan

                ' valida si aplica la fecha final para la tarea
                If fecha_ejecucion_final.HasValue Then
                    Dim fecha_final_ejecucion As DateTime = Convert.ToDateTime(programacion.Rows(0)("HoraFinal"))
                    hora_final = New TimeSpan(fecha_final_ejecucion.Hour, fecha_final_ejecucion.Minute, 0)
                End If

                Dim fecha_creacion As DateTime = Convert.ToDateTime(programacion.Rows(0)("Fecha"))

                ' valida si la tarea ya tuvo ejecución
                If Not fecha_ult_ejecucion.HasValue Then
                    fecha_ultima_ejecucion = fecha_creacion
                Else
                    fecha_ultima_ejecucion = fecha_ult_ejecucion
                End If

                Dim frecuencia As String = programacion.Rows(0)("IdFrecuencia").ToString()
                Dim periodicidad As Integer = 0

                ' Cálculo de fecha para el tipo de ejecución Cronómetro (cada # min)
                If String.Equals(frecuencia, "cron") Then
                    periodicidad = Convert.ToInt32(programacion.Rows(0)("Periodicidad"))
					'fecha_proxima_ejecucion = DateTime.Now.AddMinutes(periodicidad)
					'Se agrega el tiempo periodico a la fecha de la ultima ejecución
					fecha_proxima_ejecucion = fecha_ultima_ejecucion.AddMinutes(periodicidad)

					If fecha_ultima_ejecucion.AddMinutes(periodicidad) < DateTime.Now Then
						fecha_proxima_ejecucion = DateTime.Now
					End If

					'Se crea variable auxiliar para validar que una tarea no se ejecute antes de la hora de inicio de la tarea.
					Dim Fecha_Proxima_Ejecucion_Aux As DateTime = DateTime.Now.Date + hora_inicial
					If DateTime.Now < DateTime.Now.Date + hora_final Then

						If DateTime.Now > DateTime.Now.Date + hora_inicial Then
							fecha_proxima_ejecucion = fecha_proxima_ejecucion
						Else
							fecha_proxima_ejecucion = Fecha_Proxima_Ejecucion_Aux
						End If
					ElseIf DateTime.Now > DateTime.Now.Date + hora_final Then
						If DateTime.Now > DateTime.Now.Date + hora_inicial Then
							fecha_proxima_ejecucion = DateTime.Now.Date.AddDays(1) + hora_inicial
						End If
					End If

					' Cálculo de fecha para el tipo de ejecución por día en una hora específica
				ElseIf String.Equals(frecuencia, "dia") Then

                    Dim dia_programacion = DateTime.Now.Date.Day

                    fecha_proxima_ejecucion = DateTime.Now.Date + hora_inicial
                    If DateTime.Now > fecha_proxima_ejecucion Then
                        If DateTime.Now.Date.Month = 12 Then
                            anyo = DateTime.Now.Date.Year + 1
                            mes = 1
                        Else
                            anyo = DateTime.Now.Date.Year
                            mes = DateTime.Now.Date.Month
                        End If
                        fecha_proxima_ejecucion = New DateTime(anyo, mes, dia_programacion)
                        fecha_proxima_ejecucion = fecha_proxima_ejecucion.Date.AddDays(1) + hora_inicial
                    Else
                        If DateTime.Now.Date.Month = 12 Then
                            anyo = DateTime.Now.Date.Year + 1
                            mes = 1
                        Else
                            anyo = DateTime.Now.Date.Year
                            mes = DateTime.Now.Date.Month
                        End If
                        fecha_proxima_ejecucion = New DateTime(anyo, mes, dia_programacion)
                        fecha_proxima_ejecucion = fecha_proxima_ejecucion.Date + hora_inicial
                    End If


                    ' Cálculo de fecha para el tipo de ejecución por mes en una fecha y hora específica
                ElseIf String.Equals(frecuencia, "mes") Then
                    For i As Integer = 0 To programacion.Rows.Count - 1 Step 1
                        Dim dia_programacion As Integer = Convert.ToInt32(programacion.Rows(i)("Periodicidad"))

                        If dia_programacion < DateTime.Now.Date.Day Then
                            If DateTime.Now.Date.Month = 12 Then
                                anyo = DateTime.Now.Date.Year + 1
                                mes = 1
                            Else
                                anyo = DateTime.Now.Date.Year
                                mes = DateTime.Now.Date.Month + 1
                            End If
                            fecha_proxima_ejecucion = New DateTime(anyo, mes, dia_programacion)
                            fecha_proxima_ejecucion = fecha_proxima_ejecucion.Date + hora_inicial
                        ElseIf dia_programacion > DateTime.Now.Date.Day Then
                            If DateTime.Now.Date.Month = 12 Then
                                anyo = DateTime.Now.Date.Year + 1
                                mes = 1
                            Else
                                anyo = DateTime.Now.Date.Year
                                mes = DateTime.Now.Date.Month
                            End If
                            fecha_proxima_ejecucion = New DateTime(anyo, mes, dia_programacion)
                            fecha_proxima_ejecucion = fecha_proxima_ejecucion.Date + hora_inicial
                        ElseIf dia_programacion = DateTime.Now.Date.Day Then
                            fecha_proxima_ejecucion = DateTime.Now.Date + hora_inicial
                            If DateTime.Now > fecha_proxima_ejecucion Then
                                If DateTime.Now.Date.Month = 12 Then
                                    anyo = DateTime.Now.Date.Year + 1
                                    mes = 1
                                Else
                                    anyo = DateTime.Now.Date.Year
                                    mes = DateTime.Now.Date.Month + 1
                                End If
                                fecha_proxima_ejecucion = New DateTime(anyo, mes, dia_programacion)
                                fecha_proxima_ejecucion = fecha_proxima_ejecucion.Date + hora_inicial
                            Else
                                If DateTime.Now.Date.Month = 12 Then
                                    anyo = DateTime.Now.Date.Year + 1
                                    mes = 1
                                Else
                                    anyo = DateTime.Now.Date.Year
                                    mes = DateTime.Now.Date.Month
                                End If
                                fecha_proxima_ejecucion = New DateTime(anyo, mes, dia_programacion)
                                fecha_proxima_ejecucion = fecha_proxima_ejecucion.Date + hora_inicial
                            End If

                        End If
                    Next
                    ' Cálculo de fecha para el tipo de ejecución por semana en días y hora específica
                ElseIf String.Equals(frecuencia, "sem") Then

                    Dim dia_actual As Integer = Convert.ToInt32(DateTime.Now.DayOfWeek)

                    Dim fechas As List(Of DateTime) = New List(Of DateTime)

                    For i As Integer = 0 To programacion.Rows.Count - 1 Step 1
                        Dim dia_programacion As Integer = Convert.ToInt32(programacion.Rows(i)("Periodicidad"))


                        If dia_programacion < dia_actual Then
                            fecha_proxima_ejecucion = DateTime.Now.AddDays((dia_programacion - dia_actual) + 7)
                            fechas.Add(fecha_proxima_ejecucion.Date + hora_inicial)
                        ElseIf dia_programacion > dia_actual Then
                            fecha_proxima_ejecucion = DateTime.Now.AddDays((dia_programacion - dia_actual))
                            fechas.Add(fecha_proxima_ejecucion.Date + hora_inicial)
                        ElseIf dia_programacion = dia_actual Then
                            fecha_proxima_ejecucion = DateTime.Now.Date + hora_inicial
                            If DateTime.Now > fecha_proxima_ejecucion Then
                                fecha_proxima_ejecucion = DateTime.Now.AddDays((7))
                                fechas.Add(fecha_proxima_ejecucion.Date + hora_inicial)
                            Else
                                fechas.Add(fecha_proxima_ejecucion)
                            End If

                        End If
                    Next

                    fechas.Sort()

                    fecha_proxima_ejecucion = fechas(0)

                End If
            End If

            Return fecha_proxima_ejecucion

        Catch ex As Exception

        End Try

    End Function
    ''' <summary>
    ''' Inserta en la tabla TblTareasProgramacion
    ''' </summary>
    ''' <param name="IdTarea">Codigo Tarea</param>
    ''' <param name="Periodicidad">Periodicidad</param>
    ''' <param name="HoraI">Hora Inicial</param>
    ''' <param name="HoraF">Hora Final</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function TblTareasProgramacionInsertar(ByVal IdTarea As String, ByVal Periodicidad As String, ByVal HoraI As String, ByVal HoraF As String) As String
        Dim strSql As String = ""

        strSql = "Insert Into TblTareasProgramacion Values( "
        strSql += "'" & IdTarea & "'"
        strSql += "," & Periodicidad
        strSql += ",'" & HoraI & "'"
        strSql += ",'" & HoraF & "'"
        strSql += ")"

        Return strSql

    End Function
    ''' <summary>
    ''' Inserta el registro de la fecha en la que se realiza la copia de seguridad.
    ''' </summary>
    ''' <param name="PEmpresa">Empresa actual en la que esta el usuario</param>
    ''' <param name="PUsuario">usuario que realiza el proceso </param>
    ''' <param name="PRutaCopia">Ruta en la cual se realizo la copia</param>
    ''' <param name="PFecha">fecha y hora en la que se realiza el proceso</param>
    ''' <param name="PAplicativo">Nombre del aplicativo </param>
    ''' <remarks></remarks>
    Public Shared Sub TblLogCopiasInsertar(ByVal PEmpresa As Integer, ByVal PUsuario As String, ByVal PRutaCopia As String, ByVal PFecha As Date, ByVal PAplicativo As String)
        Dim strSql As String = ""

        strSql = "INSERT INTO TblLogCopias (IntEmpresa, StrUsuario, StrRutaCopias,DatFecha, StrAplicativo )" & vbCrLf
        strSql += " VALUES ( " & PEmpresa & vbCrLf
        strSql += ",'" & PUsuario & "'" & vbCrLf
        strSql += ",'" & PRutaCopia & "'" & vbCrLf
        strSql += ", '" & PFecha & "'" & vbCrLf
        strSql += ",'" & PAplicativo & "' )" & vbCrLf

        Cl_Funciones.EjecutaInstruccion(strSql, 0)
    End Sub



End Class
