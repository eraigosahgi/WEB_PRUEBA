Public Class InformacionBiometrico
	Public tmno As Integer
	Public smno, seno As Integer
	Public vmode As Integer
	Public yr, mon, day, hr, min, sec As Integer

	Public ReadOnly Property photo As String
		Get
			If tmno = -1 Then
				Return "No Photo"
			Else
				Return Convert.ToString(tmno)
			End If
		End Get
	End Property

	Public ReadOnly Property Empleado As String
		Get
			Return seno
		End Get
	End Property
	Public ReadOnly Property dispositivo As String
		Get
			Return smno
		End Get
	End Property
	Public ReadOnly Property fecha_Marcacion As String
		Get
			Return String.Format("{0:D4}-{1:D2}-{2:D2} {3:D2}:{4:D2}:{5:D2}", yr, mon, day, hr, min, sec)
		End Get
	End Property


	Public ReadOnly Property Modo_Marcacion() As Integer
		Get
			Dim EstadoMarcacion As Integer = 0
			Select Case (CByte((vmode >> 8) And &HFF))
				Case 0
					EstadoMarcacion = 0	'Laborando
					Exit Select
				Case 1
					EstadoMarcacion = 1	'Descansando
					Exit Select
				Case 2
					EstadoMarcacion = 0	'ExtraEntra
					Exit Select
				Case 3
					EstadoMarcacion = 1	'ExtraSale
					Exit Select
				Case 4
					EstadoMarcacion = 0	'Retornar
					Exit Select
				Case 5
					EstadoMarcacion = 1	'Salir
					Exit Select
			End Select

			Return EstadoMarcacion
		End Get
	End Property



End Class
