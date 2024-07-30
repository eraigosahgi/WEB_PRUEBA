Option Explicit On

Public Class Cl_FuncionesValores


    ''' <summary>
    ''' !!! Redonde un numero a una base (1 , 10 , 1000 etc)
    ''' </summary>
    ''' <param name="Pintvalor">Numero a Redondear</param>
    ''' <param name="PIntBase">Base de redondeo</param>
	''' <param name="PbytPorDeb">Aproximacion 0 Aproxima si >= .5 , 1 Aproxima si > .5, 2 Siempre Aproxima, 3 Aproxima a la uniidad superior,4 No Aproxima</param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function RedondearABase(ByVal Pintvalor As Decimal, ByRef PIntBase As Short, Optional ByRef PbytPorDeb As Byte = 0) As Double
        Dim IntValor As Decimal
        Dim IntValor1 As Decimal
        Dim IntDiferencia As Single
        If PIntBase > 0 Then
            IntValor = Pintvalor / PIntBase
        Else
            IntValor = Pintvalor

        End If

        IntValor1 = Int(IntValor)
        IntDiferencia = IntValor - IntValor1

        Select Case PbytPorDeb
            Case 0
				If IntDiferencia >= 0.5 Then
					IntValor1 = IntValor1 + 1
				End If
			Case 1
				If IntDiferencia > 0.5 Then
					IntValor1 = IntValor1 + 1
				End If
			Case 2
				If IntDiferencia > 0 Then
					IntValor1 = IntValor1 + 1
				End If
			Case 3
				IntValor1 = IntValor1 + 1


		End Select
        If PIntBase > 0 Then
            RedondearABase = IntValor1 * PIntBase
        Else
            RedondearABase = IntValor1
        End If


    End Function

    ''' <summary>
    ''' !!! Redonde un numero
    ''' </summary>
    ''' <param name="Pintvalor">Numero a Redondear</param>
    ''' <param name="PDecimales">Base de redondeo</param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function Redondear(ByVal Pintvalor As Double, ByRef Pdecimales As Short) As Double
        Redondear = Math.Round(Pintvalor, Pdecimales, MidpointRounding.AwayFromZero)
    End Function
End Class
