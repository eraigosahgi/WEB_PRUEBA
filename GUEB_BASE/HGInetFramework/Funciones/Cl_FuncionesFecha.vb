''' <summary>
''' Clase con funciones para fechas
''' </summary>
''' <remarks></remarks>
Public Class Cl_FuncionesFecha
    Dim HoraIDia As String = " 06:00"
    Dim HoraFDia As String = " 23:59"

	''' <summary>
	''' Obtiene el día de una fecha
	''' </summary>
	''' <param name="PDatFecha">Fecha</param>
	''' <returns>Día de la fecha</returns>
	''' <relation>Utilidades</relation>
	''' <remarks></remarks>
	Public Shared Function Dia(ByVal PDatFecha As Date) As Integer
		Dim Pfecha As DateTime
		Pfecha = PDatFecha
		Dia = Pfecha.Day
	End Function

	''' <summary>
	''' Obtiene el año de una fecha
	''' </summary>
	''' <param name="PFecha">Fecha</param>
	''' <returns>Año</returns>
	''' <relation>Utilidades</relation>
	''' <remarks></remarks>
	Public Shared Function Ano4(ByVal PFecha As Date) As String
		Ano4 = PFecha.Year
	End Function

	''' <summary>
	''' Obtiene los dos últimos dígitos del año de una fecha
	''' </summary>
	''' <param name="PFecha">Fecha</param>
	''' <relation>Utilidades</relation>
	''' <returns>Dos últimos dígitos del año</returns>
	''' <remarks></remarks>
	Public Shared Function Ano2(ByVal PFecha As Date) As String
		Ano2 = Mid(PFecha.Year, 3, 2)
	End Function

	''' <summary>
    ''' obtiene el mes numerico de una fecha
	''' </summary>
	''' <param name="PFecha"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function Mes(ByVal PFecha As Date) As Integer
		Dim Preturn As String
		Preturn = Mid(PFecha.Month, 1, 2)

		Return Preturn

	End Function

	''' <summary>
    ''' Obtiene el mes en dos digitos de  una fecha
	''' </summary>
	''' <param name="PFecha">Fecha</param>
	''' <relation>Utilidades</relation>
	''' <returns>Mes</returns>
	''' <remarks></remarks>
	Public Shared Function Mes2(ByVal PFecha As Date) As String
		Dim Preturn As String
		Preturn = Mid(PFecha.Month, 1, 2)
		If Preturn.Length < 2 Then
			Preturn = "0" & Preturn
		End If
		Return Preturn

	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PMes"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function Mes2Periodo(ByVal PMes As Integer) As String
		Dim Preturn As String
		Preturn = PMes
		If Preturn.Length < 2 Then
			Preturn = "0" & Preturn
		End If
		Return Preturn

	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PMes"></param>
	''' <param name="PAbr"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function MesNombre(ByVal PMes As Integer, ByVal PAbr As Boolean) As String
		Return MonthName(PMes, PAbr)

	End Function

	''' <summary>
	''' !!! Obtiene el intervalo de una fecha
	''' </summary>
	''' <param name="PFecha">Fecha</param>
	''' <param name="PIntervalo">1 mes, 2 bimiestre, 3 trimestre , 4 cuatrimestre y 6 semestre</param>
	''' <relation></relation>
	''' <returns>Valor del intervalo</returns>
	''' <remarks></remarks>
	Public Shared Function Intervalo(ByVal PFecha As Date, ByVal PIntervalo As Byte) As Byte

		Dim mes As Integer
		Dim Decimales As Double
		Dim Valor As Double
		mes = PFecha.Month
		Valor = mes / PIntervalo
		Decimales = mes Mod PIntervalo
		If Decimales > 0 Then
			Intervalo = Int(Valor) + 1
		Else
			Intervalo = Valor
		End If


	End Function

	''' <summary>
	''' Obtiene el día del mes en número de una fecha
	''' </summary>
	''' <param name="PFecha">Fecha</param>
	''' <relation>Utilidades</relation>
	''' <returns>Día</returns>
	''' <remarks></remarks>
	Public Shared Function Dia2(ByVal PFecha As Date) As String
		Dim Preturn As String
		Preturn = Mid(PFecha.Day, 1, 2)
		If Preturn.Length < 2 Then
			Preturn = "0" & Preturn
		End If
		Return Preturn
	End Function

	''' <summary>
	''' Obtiene solo las horas de una fecha
	''' </summary>
	''' <param name="PFecha">Fecha</param>
	''' <relation>Utilidades</relation>
	''' <returns>Horas</returns>
	''' <remarks></remarks>
	Public Shared Function Hora2(ByVal PFecha As Date) As String
		Dim Preturn As String
		Preturn = Mid(PFecha.Hour, 1, 2)
		If Preturn.Length < 2 Then
			Preturn = "0" & Preturn
		End If
		Return Preturn
	End Function

	''' <summary>
	''' Obtiene solo los minutos de una fecha
	''' </summary>
	''' <param name="PFecha">Fecha</param>
	''' <relation>Utilidades</relation>
	''' <returns>Minutos</returns>
	''' <remarks></remarks>
	Public Shared Function minuto2(ByVal PFecha As Date) As String
		Dim Preturn As String
		Preturn = Mid(PFecha.Minute, 1, 2)
		If Preturn.Length < 2 Then
			Preturn = "0" & Preturn
		End If
		Return Preturn
	End Function

	''' <summary>
	''' Obtiene solo los segundos de una fecha
	''' </summary>
	''' <param name="PFecha">Fecha</param>
	''' <relation>Utilidades</relation>
	''' <returns>Segundos</returns>
	''' <remarks></remarks>
	Public Shared Function Segundo2(ByVal PFecha As Date) As String
		Dim Preturn As String
		Preturn = Mid(PFecha.Second, 1, 2)
		If Preturn.Length < 2 Then
			Preturn = "0" & Preturn
		End If
		Return Preturn
	End Function

	''' <summary>
	''' ???
	''' </summary>
	''' <param name="PdatFecha">Fecha</param>
	''' <relation>Utilidades</relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function Fecha(ByVal PdatFecha As Date) As Date
		Dim Pfecha As DateTime
		Pfecha = PdatFecha
		Fecha = Pfecha.Date

	End Function

	''' <summary>
	''' Obtiene la hora de una fecha en el formato HH:mm:ss
	''' </summary>
	''' <param name="PdatFecha">Fecha</param>
	''' <relation>Utilidades</relation>
	''' <returns>Hora en el formato HH:mm:ss</returns>
	''' <remarks><see>
	'''    Hora2
	'''    minuto2
	'''    Segundo2
	''' </see></remarks>
	Public Shared Function Hora(ByVal PdatFecha As Date) As String
		Hora = Hora2(PdatFecha) & ":" & minuto2(PdatFecha) & ":" & Segundo2(PdatFecha)
	End Function

	''' <summary>
	''' Obtiene una fecha
	''' </summary>
	''' <param name="PFecha">Fecha</param>
	''' <param name="Opcion">1, 2, 3, 4</param>
	''' <relation>Utilidades</relation>
	''' <returns>Fecha</returns>
	''' <remarks><see>
	'''    Cl_FuncionesTexto.ReemplazaCaracter
	'''    Cl_VariablesGlobales.AgnoActual
	''' </see></remarks>
	Public Shared Function FechaDeTexto(ByVal PFecha As String, ByVal Opcion As Byte) As Date
		Try

			PFecha = Cl_FuncionesTexto.ReemplazaCaracter(PFecha, " ", "")
			Dim Ano As String = ""
			Dim Mes As String = ""
			Dim Dia As String = ""
			Select Case Opcion
				Case 1
					Ano = Mid(PFecha, 1, 4)
					Mes = Mid(PFecha, 5, 2)
					Dia = Mid(PFecha, 7, 2)


				Case 2
					Ano = Cl_VariablesGlobales.AgnoActual
                    Mes = Mid(PFecha, 1, 3)
                    Mes = GetMesInteger(Mes.ToUpper()).ToString()
                    Dia = Mid(PFecha, 4, 2)
                Case 3
					Dia = Mid(PFecha, 1, 2)
					Mes = Mid(PFecha, 3, 2)
					Ano = Mid(PFecha, 5, 4)

				Case 4
					Ano = Mid(PFecha, 1, 2)
					Mes = Mid(PFecha, 3, 2)
					Dia = Mid(PFecha, 5, 2)



			End Select

			FechaDeTexto = Ano & "-" & Mes & "-" & Dia
		Catch ex As Exception
			FechaDeTexto = PFecha
		End Try
	End Function

	''' <summary>
	''' Obtiene una fecha
	''' </summary>
	''' <param name="PFecha">Fecha</param>
	''' <param name="Opcion">1: Fecha, 2: Fecha, Hora y Min., 3: Fecha, Hora, Min. y Seg.</param>
	''' <relation>Utilidades</relation>
	''' <returns>Fecha</returns>
	''' <remarks><see>
	'''    Ano4
	'''    Mes2
	'''    Dia2
	'''    Hora2
	'''    minuto2
	'''    Segundo2
	''' </see></remarks>
	Public Shared Function FechaDeTextoT(ByVal PFecha As Date, ByVal Opcion As Byte) As String
		Try


			Dim Ano As String = ""
			Dim Mes As String = ""
			Dim Dia As String = ""
			Dim Hora As String = ""
			Dim min As String = ""
			Dim Sec As String = ""
			Ano = Ano4(PFecha)
			Mes = Mes2(PFecha)
			Dia = Dia2(PFecha)
			Hora = Hora2(PFecha)
			min = minuto2(PFecha)
			Sec = Segundo2(PFecha)
			FechaDeTextoT = ""
			Select Case Opcion
				Case 1
					FechaDeTextoT = Ano & "-" & Mes & "-" & Dia
				Case 2
					FechaDeTextoT = Ano & "-" & Mes & "-" & Dia & " " & Hora & " " & min
				Case 3

					FechaDeTextoT = Ano & "-" & Mes & "-" & Dia & " " & Hora & " " & min & " " & Sec


			End Select


			'FechaDeTextoT = Ano & "-" & Mes & "-" & Dia & " " & Hora & " " & min & " " & Sec
		Catch ex As Exception
			FechaDeTextoT = PFecha
		End Try
	End Function

	''' <summary>
	''' Obtiene una fecha
	''' </summary>
	''' <param name="PFecha">Fecha</param>
	''' <relation>Utilidades</relation>
	''' <returns>Fecha (Ej. 20141229)</returns>
	''' <remarks><see>
	'''    Mes2
	'''    Dia2
	''' </see></remarks>
	Public Shared Function Fecha8(ByVal PFecha As Date) As String
		Fecha8 = Year(PFecha) & Mes2(PFecha) & Dia2(PFecha)
	End Function

    ''' <summary>
    ''' !!! Referencias: DiasEnAno(que no es usado)
    ''' </summary>
    ''' <param name="PDatFechaI"></param>
    ''' <param name="PDatFechaF"></param>
    ''' <param name="Paumenta"></param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function DiasEntreFechasMes(ByVal PDatFechaI As Date, ByRef PDatFechaF As Date, ByVal Paumenta As Integer) As Short
        Dim MintAnos As Short
        Dim MintMeses As Short
        Dim MintDias As Short
        Dim Dias As Short
        MintAnos = Year(PDatFechaF) - Year(PDatFechaI)
        MintMeses = Month(PDatFechaF) - Month(PDatFechaI)
        MintDias = Dia(PDatFechaF) - Dia(PDatFechaI)
        If MintDias > 30 Then
            MintDias = 30
        End If
        Dias = (MintAnos * 360) + (MintMeses * 30) + MintDias
        Dias = Dias + Paumenta
        Return Dias
    End Function

    ''' <summary>
    ''' Obtiene una cantidad de días equivalente a la suma de los días entre dos fechas y un valor de días a aumentar
    ''' </summary>
    ''' <param name="PDatFechaI">Fecha inicial</param>
    ''' <param name="PDatFechaF">Fecha final</param>
    ''' <param name="Paumenta">Días aumentar</param>
    ''' <relation>Utilidades</relation>
    ''' <returns>Suma de los días entre dos fechas y un valor de días a aumentar</returns>
    ''' <remarks></remarks>
    Public Shared Function DiasEntreFechas(ByVal PDatFechaI As Date, ByRef PDatFechaF As Date, ByVal Paumenta As Integer) As Short
		Dim Dias As Short
		Try


			Dias = DateAndTime.DateDiff(DateInterval.Day, PDatFechaI, PDatFechaF)
			'If Paumenta Then
			Dias = Dias + Paumenta
			'End If
		Catch ex As Exception
			Dias = 0

		End Try
		Return Dias
	End Function

    ''' <summary>
    ''' !!!
    ''' </summary>
    ''' <param name="PDatFechaI"></param>
    ''' <param name="PDatFechaF"></param>
    ''' <param name="Intervalo"></param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function DiferenciaEntreFechas(ByVal PDatFechaI As Date, ByRef PDatFechaF As Date, ByVal Intervalo As DateInterval) As Short

        Dim Dias As Short
        Try


            Dias = DateAndTime.DateDiff(Intervalo, PDatFechaI, PDatFechaF)


        Catch ex As Exception
            Dias = 0

        End Try
        Return Dias
    End Function
    ''' <summary>
    ''' Retorna la difernecia en horas entre dos fechas
    ''' </summary>
    ''' <param name="PDatFechaI">Fecha con hora inicial</param>
    ''' <param name="PDatFechaF">Fecha con hora final</param>
    ''' <returns></returns>
    Public Shared Function DiferenciaEntreHoras(ByVal PDatFechaI As Date, ByRef PDatFechaF As Date) As String
        Dim diferenciaHoras As Integer = 0
        Dim diferenciaMinuto As Integer = 0
        Dim diferenciasegundo As Integer = 0
        'se obtienen las diferncias en horas, minutos y segundos 
        diferenciaHoras = DateDiff(DateInterval.Hour, PDatFechaI, PDatFechaF)
        diferenciaMinuto = DateDiff(DateInterval.Minute, PDatFechaI, PDatFechaF) Mod 60
        diferenciasegundo = DateDiff(DateInterval.Second, PDatFechaI, PDatFechaF) Mod 60

        'se declara la variable tipo timespan y se le asignan los valores de horas, minutos y segundos
        Dim diferencia As TimeSpan = New TimeSpan(diferenciaHoras, diferenciaMinuto, diferenciasegundo)
        'se realiza conversion a string para ser retornada
        Dim msg = String.Format("{0:00}:{1:00}:{2:00}", diferencia.Hours, diferencia.Minutes, diferencia.Seconds)

        Return msg
       
    End Function


    Public Shared Function sTiempo(dInicio As Date, dFin As Date) As String

        sTiempo = Str((DateDiff("s", dInicio, dFin) \ 3600) Mod 24) & " :"
        sTiempo = sTiempo & Str((DateDiff("s", dInicio, dFin) \ 60) Mod 60) & " :"
        sTiempo = sTiempo & Str(DateDiff("s", dInicio, dFin) Mod 60)
    End Function

    ''' <summary>
    ''' !!!
    ''' </summary>
    ''' <param name="PAno"></param>
    ''' <param name="PDatFechaI"></param>
    ''' <param name="PDatFechaF"></param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function DiasEnAno(ByVal PAno As Integer, ByVal PDatFechaI As Date, ByVal PDatFechaF As Date) As Short
		Dim Dias As Short
		Dim FechaAnoI As Date
		Dim FechaAnoF As Date
		Try
			FechaAnoI = PAno & "-01-01"
			FechaAnoF = PAno & "-12-31"

			If Year(PDatFechaI) <> PAno And Year(PDatFechaF) <> PAno Then
				Dias = 0
			Else

				If PDatFechaI < FechaAnoI Then
					Dias = DiasEntreFechas(FechaAnoI, PDatFechaF, 0)
					Dias = DiasEntreFechasMes(FechaAnoI, PDatFechaF, 0)


				End If

			End If

		Catch ex As Exception
			Dias = 0

		End Try
		Return Dias
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PDatFechaI"></param>
	''' <param name="PDatFechaF"></param>
    ''' <param name="Paumenta"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
    Public Shared Function MesesEntreFechas(ByVal PDatFechaI As Date, ByVal PDatFechaF As Date, ByVal Paumenta As Boolean) As Double
        Dim Meses As Double
        Try


            Meses = DateAndTime.DateDiff(DateInterval.Month, PDatFechaI, PDatFechaF)
            If Paumenta Then
                Meses = Meses + 1
            End If
        Catch ex As Exception
            Meses = 0

        End Try
        Return Meses
    End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PintAno"></param>
	''' <param name="PintPeriodo"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function XGetFestivosPeriodoNom(ByVal PintAno As Integer, ByVal PintPeriodo As Integer) As Date()
		Dim DatFechaI As Date
		Dim DatFechaF As Date
		Dim Festivos(0) As Date
		Dim j As Integer
		Try
			DatFechaI = Cl_FuncionesBD.GetCalendarioNomCampoDate(PintAno, PintPeriodo, "DatFechaInicial")
			DatFechaF = Cl_FuncionesBD.GetCalendarioNomCampoDate(PintAno, PintPeriodo, "DatFechaFinal")

			j = 0

			Do Until DatFechaI > DatFechaF
				If DiaFestivo(DatFechaI, False, False) Then
					ReDim Preserve Festivos(j)
					Festivos(j) = DatFechaI
					j = j + 1


				End If
				DatFechaI = SumaFecha(DatFechaI, DateInterval.Day, 1)

			Loop

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
		Return Festivos
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PintAno"></param>
	''' <param name="PintPeriodo"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function GetFestivosPeriodoNom(ByVal PintAno As Integer, ByVal PintPeriodo As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Date()
		Dim DatFechaI As Date
		Dim DatFechaF As Date
		Dim Festivos(0) As Date
		Try
			DatFechaI = Cl_FuncionesBD.GetCalendarioNomCampoDate(PintAno, PintPeriodo, "DatFechaInicial", obj_variables_globales)
			DatFechaF = Cl_FuncionesBD.GetCalendarioNomCampoDate(PintAno, PintPeriodo, "DatFechaFinal", obj_variables_globales)
			Festivos = GetFestivosEntreFechasNom(DatFechaI, DatFechaF, False)


		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
		Return Festivos
	End Function

	''' <summary>
	''' !!! Referencias: GetFestivosPeriodoNom(que no es usado)
	''' </summary>
	''' <param name="PDatFechaI"></param>
	''' <param name="PDatFechaF"></param>
	''' <param name="PSoloCalendario"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function GetFestivosEntreFechasNom(ByVal PDatFechaI As Date, ByVal PDatFechaF As Date, PSoloCalendario As Boolean) As Date()
		Dim Festivos() As Date = Nothing
		Dim j As Integer
		Try
			j = 0

			Do Until PDatFechaI > PDatFechaF
				If DiaFestivo(PDatFechaI, False, PSoloCalendario) Then
					ReDim Preserve Festivos(j)
					Festivos(j) = PDatFechaI
					j = j + 1


				End If
				PDatFechaI = SumaFecha(PDatFechaI, DateInterval.Day, 1)

			Loop

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
		Return Festivos

	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PFecha"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function ProximoDomingo(ByVal PFecha) As Date
		Try


			Do Until Weekday(PFecha) = FirstDayOfWeek.Sunday
				PFecha = Cl_FuncionesFecha.SumaFecha(PFecha, DateInterval.Day, 1)
			Loop
			ProximoDomingo = PFecha
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Function

	''' <summary>
	''' !!! Referencias: XGetFestivosPeriodoNom(que no es usado) y GetFestivosEntreFechasNom(que lo referencia GetFestivosPeriodoNom(que no es usado))
	''' </summary>
	''' <param name="PrDatFecha"></param>
	''' <param name="PSabados"></param>
	''' <param name="PSoloCalendario"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function DiaFestivo(ByVal PrDatFecha As Date, ByVal PSabados As Boolean, PSoloCalendario As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim PdatFecha As Date
		Dim Strsql As String
		Dim cmd As New Cl_EjecutarSQL
		'Validacion Happgi	
		If Not IsNothing(obj_variables_globales) Then
			cmd.CerrarConexionSQL()
			cmd = New Cl_EjecutarSQL(obj_variables_globales)
		End If
		Dim Dt As New DataTable
		Dim j As Integer
		Try


			PdatFecha = CDate(Year(PrDatFecha) & "-" & Month(PrDatFecha) & "-" & Dia(PrDatFecha))
			DiaFestivo = False
			If PSoloCalendario = False Then



				If Weekday(PdatFecha) = FirstDayOfWeek.Sunday Then
					DiaFestivo = True
					Exit Function
				End If
				If PSabados Then
					If Weekday(PdatFecha) = FirstDayOfWeek.Saturday Then
						DiaFestivo = True
						Exit Function
					End If
				End If

			End If
			Strsql = "SELECT DatFecha" & vbCrLf
			Strsql += "From TblFestivos" & vbCrLf
			Strsql += "WHERE DatFecha = '" & PdatFecha & "'"
			Dt = cmd.SelectSql(Strsql, obj_variables_globales)
			For j = 0 To Dt.Rows.Count - 1
				DiaFestivo = True
			Next
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Function

	''' <summary>
	''' !!! Referencias: HorasNocturnas(que no es usado)
	''' </summary>
	''' <param name="PDatFechaI"></param>
	''' <param name="PDatFechaF"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Shared Function HorasNocturnasDet(ByVal PDatFechaI As Date, ByRef PDatFechaF As Date, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		HorasNocturnasDet = HorasNocturnasA(PDatFechaI, PDatFechaF, obj_variables_globales) + HorasNocturnasB(PDatFechaI, PDatFechaF, obj_variables_globales)
	End Function

	''' <summary>
	''' !!! Referencias: HorasNocturnasDet(que lo refencia HorasNocturnas(que no es usado))
	''' </summary>
	''' <param name="PDatFechaI"></param>
	''' <param name="PDatFechaF"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function HorasNocturnasA(ByVal PDatFechaI As Date, ByRef PDatFechaF As Date, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim IntHoraI As Double
		Dim IntHoraF As Double
		Dim DatFechaI As Date
		Dim DatFechaF As Date
		Dim StrHoraID As String
		Dim StrHoraFD As String
		Dim IntHoraID As Double
		Dim IntHoraFD As Double
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If
		StrHoraID = EmpresaHoraID(EmpresaActual)
		StrHoraFD = EmpresaHorafD(EmpresaActual)
		IntHoraID = Hour(CDate(Today & StrHoraID)) + (Minute(CDate(Today & StrHoraID)) / 60)
		IntHoraFD = Hour(CDate(Today & StrHoraFD)) + (Minute(CDate(Today & StrHoraFD)) / 60)
		DatFechaI = PDatFechaI
		DatFechaF = PDatFechaF
		IntHoraI = Hour(PDatFechaI)
		If Minute(PDatFechaI) > 0 Then
			IntHoraI = IntHoraI + (Minute(PDatFechaI) / 60)
		End If

		IntHoraF = Hour(PDatFechaF)
		If Minute(PDatFechaF) > 0 Then
			IntHoraF = IntHoraF + (Minute(PDatFechaF) / 60)
		End If

		If IntHoraI >= IntHoraID Then
			HorasNocturnasA = 0
			Exit Function
		End If


		If IntHoraF > IntHoraID Then
			DatFechaF = CDate(Year(PDatFechaI) & "-" & Month(PDatFechaI) & "-" & Dia(PDatFechaI) & StrHoraID)
		End If

		HorasNocturnasA = System.Math.Round(DateDiff(Microsoft.VisualBasic.DateInterval.Second, DatFechaI, DatFechaF) / 60 / 60, 2)
	End Function

	''' <summary>
	''' !!! Referencias: HorasNocturnasDet(que lo refencia HorasNocturnas(que no es usado))
	''' </summary>
	''' <param name="PDatFechaI"></param>
	''' <param name="PDatFechaF"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function HorasNocturnasB(ByVal PDatFechaI As Date, ByRef PDatFechaF As Date, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim IntHoraI As Double
		Dim IntHoraF As Double
		Dim DatFechaI As Date
		Dim DatFechaF As Date
		Dim StrHoraID As String
		Dim StrHoraFD As String
		Dim IntHoraID As Double
		Dim IntHoraFD As Double
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If
		StrHoraID = EmpresaHoraID(EmpresaActual)
		StrHoraFD = EmpresaHorafD(EmpresaActual)
		IntHoraID = Hour(CDate(Today & StrHoraID)) + (Minute(CDate(Today & StrHoraID)) / 60)
		IntHoraFD = Hour(CDate(Today & StrHoraFD)) + (Minute(CDate(Today & StrHoraFD)) / 60)

		DatFechaI = PDatFechaI
		DatFechaF = PDatFechaF
		IntHoraI = Hour(PDatFechaI)
		If Minute(PDatFechaI) > 0 Then
			IntHoraI = IntHoraI + (Minute(PDatFechaI) / 60)
		End If

		IntHoraF = Hour(PDatFechaF)
		If Minute(PDatFechaF) > 0 Then
			IntHoraF = IntHoraF + (Minute(PDatFechaF) / 60)
		End If

		If IntHoraF <= IntHoraFD And Cl_FuncionesFecha.Fecha(DatFechaI) = Cl_FuncionesFecha.Fecha(DatFechaF) Then
			HorasNocturnasB = 0
			Exit Function
		End If

		If IntHoraF > IntHoraID And Cl_FuncionesFecha.Fecha(DatFechaI) <> Cl_FuncionesFecha.Fecha(DatFechaF) Then
			DatFechaF = CDate(Year(PDatFechaF) & "-" & Month(PDatFechaF) & "-" & Dia(PDatFechaF) & StrHoraID)
		End If


		If IntHoraI < IntHoraFD Then
			DatFechaI = CDate(Year(PDatFechaI) & "-" & Month(PDatFechaI) & "-" & Dia(PDatFechaI) & StrHoraFD)
		End If

		HorasNocturnasB = System.Math.Round(DateDiff(Microsoft.VisualBasic.DateInterval.Second, DatFechaI, DatFechaF) / 60 / 60, 2)
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PDatFechaI"></param>
	''' <param name="PDatFechaF"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function HorasNocturnas(ByVal PDatFechaI As Date, ByRef PDatFechaF As Date, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double


		Dim PfechaI As Date
		Dim PfechaF As Date
		Dim IntHoras1 As Double
		Dim IntHoras2 As Double

		PfechaI = Cl_FuncionesFecha.Fecha(PDatFechaI)
		PfechaF = Cl_FuncionesFecha.Fecha(PDatFechaF)
		If PfechaI = PfechaF Then
			HorasNocturnas = HorasNocturnasDet(PDatFechaI, PDatFechaF, obj_variables_globales)
		Else
			PfechaI = PDatFechaI
			PfechaF = CDate(Cl_FuncionesFecha.Fecha(PDatFechaI) & " 23:59:59")
			IntHoras1 = HorasNocturnasDet(PfechaI, PfechaF, obj_variables_globales)

			PfechaI = CDate(Cl_FuncionesFecha.Fecha(PDatFechaF) & " 00:00")
			PfechaF = PDatFechaF
			IntHoras2 = HorasNocturnasDet(PfechaI, PfechaF, obj_variables_globales)
			HorasNocturnas = IntHoras1 + IntHoras2
		End If

	End Function

	''' <summary>
	''' !!! Refencias: HorasDiurnasDet(que lo refencia HorasDiurnas(que no es usado))
	''' </summary>
	''' <param name="PDatFechaI"></param>
	''' <param name="PDatFechaF"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Shared Function HorasDiurnasA(ByVal PDatFechaI As Date, ByRef PDatFechaF As Date, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim StrHoraID As String
		Dim StrHoraFD As String
		Dim IntHoraID As Double
		Dim IntHoraFD As Double
		Dim IntHoraI As Double
		Dim IntHoraF As Double
		Dim DatFechaI As Date
		Dim DatFechaF As Date

		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If

		StrHoraID = EmpresaHoraID(EmpresaActual)
		StrHoraFD = EmpresaHorafD(EmpresaActual)
		IntHoraID = Hour(CDate(Today & StrHoraID)) + (Minute(CDate(Today & StrHoraID)) / 60)
		IntHoraFD = Hour(CDate(Today & StrHoraFD)) + (Minute(CDate(Today & StrHoraFD)) / 60)
		DatFechaI = PDatFechaI
		DatFechaF = PDatFechaF
		IntHoraI = Hour(DatFechaI)
		If Minute(DatFechaI) > 0 Then
			IntHoraI = IntHoraI + (Minute(DatFechaI) / 60)
		End If
		IntHoraF = Hour(PDatFechaF)
		If Minute(PDatFechaF) > 0 Then
			IntHoraF = IntHoraF + (Minute(PDatFechaF) / 60)
		End If
		If IntHoraF <= IntHoraID And Cl_FuncionesFecha.Fecha(DatFechaI) = Cl_FuncionesFecha.Fecha(DatFechaF) Then
			HorasDiurnasA = 0
			Exit Function
		End If
		If IntHoraI <= IntHoraID Then
			DatFechaI = CDate(Year(PDatFechaI) & "-" & Month(PDatFechaI) & "-" & Cl_FuncionesFecha.Dia(PDatFechaI) & StrHoraID)
		End If
		IntHoraI = Hour(DatFechaI)
		If Minute(DatFechaI) > 0 Then
			IntHoraI = IntHoraI + (Minute(DatFechaI) / 60)
		End If
		If IntHoraI >= IntHoraFD Then
			HorasDiurnasA = 0
			Exit Function
		End If
		If IntHoraF > IntHoraFD Or Cl_FuncionesFecha.Fecha(DatFechaF) > Cl_FuncionesFecha.Fecha(DatFechaI) Then
			DatFechaF = CDate(Year(PDatFechaI) & "-" & Month(PDatFechaI) & "-" & Cl_FuncionesFecha.Dia(PDatFechaI) & StrHoraFD)
		End If



		HorasDiurnasA = System.Math.Round(DateDiff(Microsoft.VisualBasic.DateInterval.Second, DatFechaI, DatFechaF) / 60 / 60, 2)
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PDatFechaI"></param>
	''' <param name="PDatFechaF"></param>
	''' <param name="PbytFestivo"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function HorasJornadaDet(ByVal PDatFechaI As Date, ByRef PDatFechaF As Date, ByRef PbytFestivo As Byte) As Double
		If PDatFechaI >= PDatFechaF Then
			HorasJornadaDet = 0
			Exit Function
		End If
		HorasJornadaDet = System.Math.Round(DateDiff(Microsoft.VisualBasic.DateInterval.Second, PDatFechaI, PDatFechaF) / 60 / 60, 2)
	End Function

	''' <summary>
	''' !!! Referencias: HorasDiurnasDet(que lo referencia HorasDiurnas(que no es usado))
	''' </summary>
	''' <param name="PDatFechaI"></param>
	''' <param name="PDatFechaF"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Shared Function HorasDiurnasB(ByVal PDatFechaI As Date, ByRef PDatFechaF As Date, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		HorasDiurnasB = HorasDiurnasB2(PDatFechaI, PDatFechaF, obj_variables_globales)
	End Function

	''' <summary>
	''' !!! Referencias: HorasDiurnasB(que lo referencia HorasDiurnasDet(que lo referencia HorasDiurnas(que no es usado)))
	''' </summary>
	''' <param name="PDatFechaI"></param>
	''' <param name="PDatFechaF"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Shared Function HorasDiurnasB2(ByVal PDatFechaI As Date, ByVal PDatFechaF As Date, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim IntHoraI As Double
		Dim IntHoraF As Double
		Dim DatFechaI As Date
		Dim DatFechaF As Date

		Dim StrHoraID As String
		Dim StrHoraFD As String
		Dim IntHoraID As Double
		Dim IntHoraFD As Double

		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
		End If

		StrHoraID = EmpresaHoraID(EmpresaActual)
		StrHoraFD = EmpresaHorafD(EmpresaActual)

		IntHoraID = Hour(Date.Today & StrHoraID) + (Minute(Date.Today & StrHoraID) / 60)
		IntHoraFD = Hour(Date.Today & StrHoraFD) + (Minute(Date.Today & StrHoraFD) / 60)




		DatFechaI = PDatFechaI
		DatFechaF = PDatFechaF
		IntHoraI = Hour(PDatFechaI)
		If Minute(PDatFechaI) > 0 Then
			IntHoraI = IntHoraI + (Minute(PDatFechaI) / 60)
		End If

		IntHoraF = Hour(PDatFechaF)
		If Minute(PDatFechaF) > 0 Then
			IntHoraF = IntHoraF + (Minute(PDatFechaF) / 60)
		End If
		If Cl_FuncionesFecha.Fecha(PDatFechaI) = Cl_FuncionesFecha.Fecha(PDatFechaF) Then
			DatFechaI = Year(PDatFechaI) & "-" & Month(PDatFechaI) & "-" & Cl_FuncionesFecha.Dia(PDatFechaI) & StrHoraFD
		Else
			DatFechaI = Year(PDatFechaF) & "-" & Month(PDatFechaF) & "-" & Cl_FuncionesFecha.Dia(PDatFechaF) & StrHoraID
		End If

		If IntHoraF <= IntHoraFD And Cl_FuncionesFecha.Fecha(PDatFechaI) = Cl_FuncionesFecha.Fecha(PDatFechaF) Then
			HorasDiurnasB2 = 0
			Exit Function
		End If



		If IntHoraF > IntHoraFD Then

			DatFechaF = Year(PDatFechaF) & "-" & Month(PDatFechaF) & "-" & Cl_FuncionesFecha.Dia(PDatFechaF) & StrHoraFD
		End If


		'ojo
		'HorasDiurnasB2 = Round(DateDiff("s", DatFechaI, DatFechaF) / 60 / 60, 2)
		HorasDiurnasB2 = DateDiff("s", DatFechaI, DatFechaF) / 60 / 60
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PDatFechaI"></param>
	''' <param name="PDatFechaF"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function HorasDiurnas(ByVal PDatFechaI As Date, ByRef PDatFechaF As Date, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		Dim PfechaI As Date
		Dim PfechaF As Date
		Dim IntHoras1 As Double
		Dim IntHoras2 As Double

		PfechaI = Cl_FuncionesFecha.Fecha(PDatFechaI)
		PfechaF = Cl_FuncionesFecha.Fecha(PDatFechaF)
		If PfechaI = PfechaF Then
			HorasDiurnas = HorasDiurnasDet(PDatFechaI, PDatFechaF)
		Else
			PfechaI = PDatFechaI
			PfechaF = CDate(Cl_FuncionesFecha.Fecha(PDatFechaI) & " 23:59")
			IntHoras1 = HorasDiurnasDet(PfechaI, PfechaF, obj_variables_globales)

			PfechaI = CDate(Cl_FuncionesFecha.Fecha(PDatFechaF) & " 00:00")
			PfechaF = PDatFechaF
			IntHoras2 = HorasDiurnasDet(PfechaI, PfechaF, obj_variables_globales)
			HorasDiurnas = IntHoras1 + IntHoras2
		End If
	End Function

	''' <summary>
	''' !!! Referencias: HorasDiurnas(que no es usado)
	''' </summary>
	''' <param name="PDatFechaI"></param>
	''' <param name="PDatFechaF"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Shared Function HorasDiurnasDet(ByVal PDatFechaI As Date, ByRef PDatFechaF As Date, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Double
		HorasDiurnasDet = HorasDiurnasA(PDatFechaI, PDatFechaF, obj_variables_globales) + HorasDiurnasB(PDatFechaI, PDatFechaF, obj_variables_globales)
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PintMes"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function DiasMes(ByVal PintMes As Integer) As Short

		Select Case PintMes
			Case 1, 3, 5, 7, 8, 10, 12
				DiasMes = 31
			Case 2
				DiasMes = 28
			Case 4, 6, 9, 11
				DiasMes = 30
		End Select
		DiasMes = 30
		If PintMes = 2 Then
			DiasMes = 28
		End If


	End Function

	Public Shared Function UltimaFechaMes(ByVal Pmes As Integer, PValida31 As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Date
		Dim FechaW As Date
		Dim Paga31 As Boolean = False
		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
		Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			AgnoActual = obj_variables_globales.AgnoActual
			PeriodoActual = obj_variables_globales.PeriodoActual
			IdAplicativo = obj_variables_globales.IdAplicativo
		End If
		Try


			If Cl_FuncionesBD.GetEmpresaCampoByte("IntPagaDia31Vac", obj_variables_globales) = 1 Then
				Paga31 = True
			End If
			If PValida31 = True And Paga31 = False And Pmes <> 2 Then
				Select Case Pmes
					Case 0
						FechaW = AgnoActual - 1 & "-12" & "-30"
					Case 2
						FechaW = AgnoActual & "-" & Pmes & "-28"
					Case Else
						FechaW = AgnoActual & "-" & Pmes & "-30"
				End Select

				UltimaFechaMes = FechaW
			Else

				If Pmes = 0 Then
					FechaW = AgnoActual - 1 & "-12" & "-01"
				Else
					FechaW = AgnoActual & "-" & Pmes & "-01"
				End If
				UltimaFechaMes = FechaW.AddMonths(1).AddDays(-1)
			End If
		Catch ex As Exception


		End Try
	End Function


	''' <summary>
	''' !!! Referencias: HorasNocturnasA(que lo referencia HorasNocturnasDet(que lo refencia HorasNocturnas(que no es usado)))
	''' </summary>
	''' <param name="StrCodEmpresa"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function EmpresaHoraID(ByVal StrCodEmpresa As Integer) As String
		EmpresaHoraID = " 06:00"
	End Function

	''' <summary>
	''' !!! Referencias: 
	''' HorasNocturnasA(que lo referencia HorasNocturnasDet(que lo refencia HorasNocturnas(que no es usado))), 
	''' HorasNocturnasB(que lo referencia HorasNocturnasDet(que lo refencia HorasNocturnas(que no es usado))), 
	''' HorasDiurnasA(que lo referencia HorasDiurnasDet(que lo refencia HorasDiurnas(que no es usado))) y 
	''' HorasDiurnasB2(que lo referencia HorasDiurnasB(que lo referencia HorasDiurnasDet(que lo referencia HorasDiurnas(que no es usado))))
	''' </summary>
	''' <param name="StrCodEmpresa"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function EmpresaHorafD(ByVal StrCodEmpresa As Integer) As String
		EmpresaHorafD = " 21:00"
	End Function

	''' <summary>
	''' Obtiene la cantidad de horas exactas aplicando aproximación en el valor
	''' </summary>
	''' <param name="PrIntCantidad">Double con la cantidad de horas</param>
	''' <relation>Utilidades</relation>
	''' <returns>Horas</returns>
	''' <remarks><see>
	'''    Cl_FuncionesTexto.ReemplazaCaracter
	''' </see></remarks>
	Public Shared Function CantidadHoras(ByVal PrIntCantidad As Double) As String
		Dim PintCantidadHoras As Double
		PintCantidadHoras = PrIntCantidad - Int(PrIntCantidad)
		PintCantidadHoras = Math.Round(PintCantidadHoras * 60 / 100, 2)
		CantidadHoras = Int(PrIntCantidad) & "h "
		If PintCantidadHoras <> 0 Then
			CantidadHoras = CantidadHoras & Format(PintCantidadHoras, ".00") & " m"
		End If
		CantidadHoras = Cl_FuncionesTexto.ReemplazaCaracter(CantidadHoras, ".", "")
		'PintCantidadHoras = Int(PrIntCantidad) + PintCantidadHoras
		'PStrSerie1 = Format(PintCantidadHoras, "#,###,00")

	End Function


	''' <summary>
	''' Obtiene una fecha a la que se le aplica una suma o resta de intervalos de tiempo
	''' </summary>
	''' <param name="PFecha">Date con una fecha</param>
	''' <param name="Pintervalo">DateInterval con el tipo de intervalo (Semana, Mes, Año, etc.)</param>
	''' <param name="PCantidad">Integer con la cantidad de intervalos a agregar o quitar</param>
	''' <relation>Utilidades</relation>
	''' <returns>Retorna un Date con una fecha a la que se aplicó una suma o resta de intervalos de tiempo</returns>
	''' <remarks></remarks>
	Public Shared Function SumaFecha(ByVal PFecha As Date, ByVal Pintervalo As Microsoft.VisualBasic.DateInterval, ByVal PCantidad As Integer) As Date
		Dim Fecha As Date
		Try
			Fecha = DateAdd(Pintervalo, PCantidad, PFecha)
		Catch ex As Exception

		End Try

		Return Fecha

	End Function
	Public Shared Function Restames(ByVal PFecha As Date, ByVal PCantidad As Integer) As Date
		Dim Fecha As Date
		Fecha = DateAdd(DateInterval.Day, 1, PFecha)
		Fecha = DateAdd(DateInterval.Month, PCantidad * -1, Fecha)
		Return Fecha

	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PintTurno"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function TurnoHoras(ByVal PintTurno As Integer) As Double
		Dim PDatHoraI As Date
		Dim PdatHoraF As Date
		PDatHoraI = Cl_FuncionesBD.GetTurnoCampoDate(PintTurno, "IntHoraI")
		PdatHoraF = Cl_FuncionesBD.GetTurnoCampoDate(PintTurno, "IntHoraF")

		If PDatHoraI > PdatHoraF Then
			PDatHoraI = "1900-01-01 " & PDatHoraI
			PdatHoraF = "1900-01-02 " & PdatHoraF

		End If


		TurnoHoras = Math.Round(DateDiff("n", PDatHoraI, PdatHoraF) / 60, 4)

	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PAno"></param>
	''' <param name="PPeriodo"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub AumentaPeriodo(ByRef PAno As Integer, ByRef PPeriodo As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim PeriodosAno1 As Short = Cl_VariablesGlobales.PeriodosAno1
		If Not IsNothing(obj_variables_globales) Then
			PeriodosAno1 = obj_variables_globales.PeriodosAno1
		End If

		PPeriodo = PPeriodo + 1
		If PPeriodo > PeriodosAno1 Then
			PPeriodo = 1
			PAno = PAno + 1
		End If
	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PAno"></param>
	''' <param name="PMes"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub DisminuyeMes(ByRef PAno As Integer, ByRef PMes As Integer)
		PMes = PMes - 1
		If PMes = 0 Then
			PMes = 12
			PAno = PAno - 1
		End If
	End Sub

	''' <summary>
	''' Calculo de las fechas que caen en quincena, es decir los dias 15 y 30 de cada mes
	''' </summary>
	''' <param name="Qnas">Quincenas</param>
	''' <param name="Fecha">Fecha</param>
	''' <relation>Utilidades</relation>
	''' <returns>Fecha</returns>
	''' <remarks></remarks>
	Public Shared Function GetFechaQuincenal(ByVal Qnas As Integer, ByVal Fecha As Date) As Date
		'=======================================================
		'Calculo de las fechas que caen en quincena, es decir los dias 15 y 30 de cada mes con
		'dos parametros, Qnas como entero es el que nos dice cuantas fechas tenemos que buscar
		'apartir de la fecha indicada en el segundo parametro, en este caso es Fecha como Date.
		'========================================================

		Dim dia, mes, año As Integer
		Dim x As Integer
		Dim Fechas As Date
		Dim UltDia As Integer
		'Se aumento la cuota para que no duplique la fecha de la primera y segunda cuota.
		Qnas = Qnas + 1

		dia = (Fecha.Day) : mes = Month(Fecha) : año = Year(Fecha)

		For x = 1 To Qnas
			If dia <= 15 Then
				Fechas = DateSerial(año, mes, 15)
				dia = 16
			Else

				UltDia = (DateSerial(año, mes + 1, 0).Day)

				If UltDia = 31 Then
					Fechas = DateSerial(año, mes + 1, -1)
				Else
					Fechas = DateSerial(año, mes + 1, 0)
				End If

				mes = mes + 1
				dia = 15
			End If

		Next
		GetFechaQuincenal = Fechas

	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Qnas"></param>
	''' <param name="Fecha"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
    Public Shared Function CalcQuincenas(ByVal Qnas As Integer, ByVal Fecha As Date) As String
        '=======================================================
        'Calculo de las fechas que caen en quincena, es decir los dias 15 y 30 de cada mes con
        'dos parametros, Qnas como entero es el que nos dice cuantas fechas tenemos que buscar
        'apartir de la fecha indicada en el segundo parametro, en este caso es Fecha como Date.
        '========================================================

        Dim dia, mes, año As Integer
        Dim x As Integer
        Dim Fechas As String = ""
        Dim UltDia As Integer

        dia = (Fecha.Day) : mes = Month(Fecha) : año = Year(Fecha)

        For x = 1 To Qnas
            If dia <= 15 Then
                Fechas = Fechas & DateSerial(año, mes, 15) & " "
                dia = 16
            Else

                UltDia = (DateSerial(año, mes + 1, 0).Day)

                If UltDia = 31 Then
                    Fechas = Fechas & DateSerial(año, mes + 1, -1) & " "
                Else
                    Fechas = Fechas & DateSerial(año, mes + 1, 0) & " "
                End If

                mes = mes + 1
                dia = 15
            End If

        Next
        CalcQuincenas = Fechas

    End Function
    Public Shared Function Semestre(ByVal PFecha As Date) As Integer
        Semestre = Int((PFecha.Month - 1) / 6 + 1)
    End Function
    Public Shared Function Cuatrimestre(ByVal PFecha As Date) As Integer
        Cuatrimestre = Int((PFecha.Month - 1) / 4 + 1)
    End Function
    Public Shared Function Bimestre(ByVal PFecha As Date) As Integer
        Bimestre = Int((PFecha.Month - 1) / 2 + 1)
    End Function
	''' <summary>
	''' Obtiene los días reales que tiene el mes
	''' </summary>
	''' <param name="PAno">Año</param>
	''' <param name="PMes">Mes</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function DiasRealesMes(ByVal PAno As Integer, ByVal PMes As Integer) As Short

		DiasRealesMes = DateTime.DaysInMonth(PAno, PMes)
    End Function
    ''' <summary>
    ''' calcula la fecha inicial de la semana
    ''' </summary>
    ''' <param name="PFecha">Fecha </param>
    ''' <returns>Devuelve la fecha del lunes</returns>
    ''' <remarks></remarks>
    Public Shared Function GetPrimerDiaSemana(ByVal PFecha As Date) As Date
        Dim PrimerDiaSemana As Date
        Try
            Dim diaSemana As Integer = Convert.ToInt32(Weekday(PFecha, FirstDayOfWeek.Monday)) - 1
            PrimerDiaSemana = DateAdd(DateInterval.Day, -diaSemana, PFecha)
        Catch ex As Exception

        End Try

        Return PrimerDiaSemana
    End Function
    ''' <summary>
    ''' Calcula la Fecha Final de la semana
    ''' </summary>
    ''' <param name="Fecha">Fecha</param>
    ''' <returns>Devuelve la fecha del domingo </returns>
    ''' <remarks></remarks>
    Public Shared Function GetUltimoDiaSemana(ByVal Fecha As Date) As Date
        Dim UltimoDiaSemana As Date
        Try
            UltimoDiaSemana = GetPrimerDiaSemana(Fecha).AddDays(6)
        Catch ex As Exception

        End Try

        Return UltimoDiaSemana
    End Function

    ''' <summary>
    ''' calcula la cantidad de semanas de un mes
    ''' </summary>
    ''' <param name="Fecha">Fecha</param>
    ''' <returns>Número de semanas de un mes</returns>
    ''' <remarks></remarks>
    Public Shared Function GetSemanasEnMes(ByVal Fecha As Date)

        Dim SemanaInicial As Integer
        Dim SemanaFinal As Integer
        Dim NumeroSemanas As Integer

        'obtenemos la primera semana del mes 
        SemanaInicial = DatePart(DateInterval.WeekOfYear, _
        New Date(Year(Fecha), Mes(Fecha), 1), _
        FirstDayOfWeek.Monday, _
        FirstWeekOfYear.Jan1)

        'obtenemos la ultima semana del mes 
		If Mes(Fecha) = 12 Then
			SemanaFinal = DatePart(DateInterval.WeekOfYear, _
									New Date(Year(Fecha) + 1, 1, 1).AddDays(-1), _
									FirstDayOfWeek.Monday, _
									FirstWeekOfYear.Jan1)
		Else
			SemanaFinal = DatePart(DateInterval.WeekOfYear, _
									New Date(Year(Fecha), Mes(Fecha) + 1, 1).AddDays(-1), _
									FirstDayOfWeek.Monday, _
									FirstWeekOfYear.Jan1)
		End If

        'restamos 1 a la semana inicial porque el principio del mes esta contenido en la semana inicial 
        NumeroSemanas = (SemanaFinal - (SemanaInicial - 1))
        Return NumeroSemanas

    End Function
    ''' <summary>
    ''' Obtiene el equivante del mes en numero 
    ''' </summary>
    ''' <param name="Mes">Abreviatura del mes</param>
    ''' <returns></returns>
    Public Shared Function GetMesInteger(ByVal Mes As String) As Integer
        Dim NumMes As Integer = 0

        Select Case Mes
            Case "ENE"
                NumMes = 1
            Case "FER"
                NumMes = 2
            Case "MAR"
                NumMes = 3
            Case "ABR"
                NumMes = 4
            Case "MAY"
                NumMes = 5
            Case "JUN"
                NumMes = 6
            Case "JUL"
                NumMes = 7
            Case "AGO"
                NumMes = 8
            Case "SEP"
                NumMes = 9
            Case "OCT"
                NumMes = 10
            Case "NOV"
                NumMes = 11
            Case "DIC"
                NumMes = 12
            Case Else
                NumMes = Mes
        End Select

        Return NumMes
    End Function

End Class
