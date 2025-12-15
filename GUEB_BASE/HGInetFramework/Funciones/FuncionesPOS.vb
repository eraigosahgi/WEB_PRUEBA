Imports FworkHgi
Public Class CL_FuncionesPOS
	Dim FuncionesForms As Cl_FuncionesForms
	Public Credito As Double = 0
    ''' <summary>
    ''' Funcion que devueve si tien cajas relacionadas
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function TieneCajasRelacionadas1() As Boolean
        Dim dato As DataTable
        Dim cmd As New Cl_EjecutarSQL
        Dim StrSql As String
        Try
            If Cl_Versiones.EsUsuarioAdmin(Cl_VariablesGlobales.Usuario.Usuario) Then
                Return True
            End If

            StrSql = "Select TblCajas.StrIdCaja" & vbCrLf
            StrSql += "From TblCajas" & vbCrLf
            StrSql += "Inner join TblUsuariosCaja on TblCajas.StrIdCaja=TblUsuariosCaja.StrIdCaja" & vbCrLf
            StrSql += "where TblUsuariosCaja.strIdUsuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'"
            dato = cmd.SelectSql(StrSql)
            If dato.Rows.Count > 0 Then
                Return True
            Else
                Cl_FuncionesForms.MensajeAdvertencia("El usuario actual no tiene cajas asociadas para realizar movimientos")
                Return False
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    ''' <summary>
    ''' retorna el data table con las cajas asociadas del usuario
    ''' </summary>
    ''' <returns>las cajas asociadas al usuario</returns>
    Public Function CajasUsuario() As DataTable
        Dim dato As DataTable
        Dim cmd As New Cl_EjecutarSQL
        Dim StrSql As String
        Try

            StrSql = "Select TblCajas.StrIdCaja as Caja" & vbCrLf
            StrSql += "From TblCajas" & vbCrLf
            StrSql += "Inner join TblUsuariosCaja on TblCajas.StrIdCaja=TblUsuariosCaja.StrIdCaja" & vbCrLf
            StrSql += "where TblUsuariosCaja.strIdUsuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'"
            dato = cmd.SelectSql(StrSql)
            If dato.Rows.Count > 0 Then
                Return dato
            Else
                Cl_FuncionesForms.MensajeAdvertencia("El usuario actual no tiene cajas asociadas para realizar movimientos")
                Return Nothing
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    ''' <summary>
    ''' Devuelve el siguiente consecutivo en los moviemientos de caja
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function ConsecutivoMovCaja() As Integer
		Dim cmd As New Cl_EjecutarSQL
		Dim dt As DataTable
		Dim sql As String
		Dim idReg As Integer
		'Consecutivo movimiento caja
		sql = "Select max(IntIdRegistroCaja) as idreg" & vbCrLf
		sql += "From TblMovimientosCaja" & vbCrLf
		dt = cmd.SelectSql(sql)
		If dt.Rows.Count > 0 Then
			If IsNumeric(dt.Rows(0)(0)) Then
				idReg = CInt((dt.Rows(0)(0))) + 1
			Else
				idReg = 1
			End If
		Else
			idReg = 1
		End If
		Return idReg
	End Function

	''' <summary>
	''' Devuelve el siguiente consecutivo en los moviemientos de caja
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function ConsecutivoDetalleMovCaja() As Integer
		Dim cmd As New Cl_EjecutarSQL
		Dim dt As DataTable
		Dim sql As String
		Dim idReg As Integer
		'Consecutivo movimiento caja
		sql = "Select max(IdDetReg) as idreg" & vbCrLf
		sql += "From TblDetalleMovCaja" & vbCrLf
		dt = cmd.SelectSql(sql)
		If dt.Rows.Count > 0 Then
			If IsNumeric(dt.Rows(0)(0)) Then
				idReg = CInt((dt.Rows(0)(0))) + 1
			Else
				idReg = 1
			End If
		Else
			idReg = 1
		End If
		Return idReg
	End Function

	''' <summary>
	''' Devuelve el siguiente consecutivo en los moviemientos de caja
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function IdMovCajaActivo(ByVal IdCaja As String) As Integer
		Dim cmd As New Cl_EjecutarSQL
		Dim dt As DataTable
		Dim Strsql As String
		Dim idReg As Integer
		'Consecutivo movimiento caja
		Strsql = "Select max(IntIdRegistroCaja) as idreg" & vbCrLf
		Strsql += "From TblMovimientosCaja" & vbCrLf
		Strsql += "Where StrIdCaja='" & IdCaja & "'" & vbCrLf
		Strsql += "And Intestado=1"

		dt = cmd.SelectSql(Strsql)
		If dt.Rows.Count > 0 Then
			If IsNumeric(dt.Rows(0)(0)) Then
				idReg = CInt((dt.Rows(0)(0)))
			Else
				idReg = 0
			End If
		Else
			idReg = 0
		End If
		Return idReg
	End Function

	''' <summary>
	''' Retorna un datatable con los datos de la caja 
	''' </summary>
	''' <param name="idcaja">id de la caja a consultar</param>
	''' <returns>datatable</returns>
	''' <remarks>juan cardona</remarks>
	Public Function GetEstadoCaja(ByVal idcaja As String) As DataTable
		Dim CMD As New Cl_EjecutarSQL(1)
		Dim StrSql As String = ""
		StrSql = "SELECT" & vbCrLf
		StrSql += "StrIdCaja as Caja" & vbCrLf
		StrSql += ",IntEstado as Estado" & vbCrLf
		StrSql += ",IntBase as Base" & vbCrLf
		StrSql += ",IntVentas as Ventas" & vbCrLf
		StrSql += "," & Credito.ToString & " as VentasCredito" & vbCrLf
		StrSql += ",IntRecaudos as Recaudos" & vbCrLf
		StrSql += ",IntRetiros as Retiros" & vbCrLf
		StrSql += ",IntSaldo as Saldo" & vbCrLf
		StrSql += ",DatFechaA as FechaA" & vbCrLf
		StrSql += ",StrIdUsuarioA as UsuarioA" & vbCrLf
		StrSql += ",DatFechaC as FechaC" & vbCrLf
		StrSql += ",StrIdUsuarioC as UsuarioC" & vbCrLf
		StrSql += ",IntEstado2 as Estado2" & vbCrLf
		StrSql += ",StrIdUsuarioO as UsuarioO" & vbCrLf
		StrSql += ",DatFechaO as FechaO" & vbCrLf
		StrSql += ",Intturno as Turno" & vbCrLf
		StrSql += "From TblCajas" & vbCrLf
		StrSql += "WHERE StrIdCaja ='" & idcaja & "'" & vbCrLf
		Return CMD.SelectSql(StrSql)
	End Function

	''' <summary>
	''' Actualizar el estado de la caja
	''' </summary>
	''' <param name="Pidcaja"></param>
	''' <remarks></remarks>
	Public Sub SetEstadoCaja(ByVal Pidcaja As String, ByVal POrigen As Byte)
		Dim CMD As New Cl_EjecutarSQL(1)
		Dim StrSql As String = ""
		Dim IdReg As String = ""
		Dim Dt As DataTable
		Dim Base As Double = 0
		Dim Ventas1 As Double = 0
		Dim Recaudos As Double = 0
		Dim Retiros As Double = 0
		Dim Saldo As Double = 0

		'Base de la Caja
		Dt = Nothing
		Dt = GetEstadoCaja(Pidcaja)
		If Dt.Rows.Count > 0 Then
			If IsNumeric(Dt.Rows(0)("Base")) Then
				Base = Dt.Rows(0)("Base")
			Else
				Base = 0
			End If
		Else
			Base = 0
		End If

		IdReg = IdMovCajaActivo(Pidcaja)
		If IdReg <> "0" Then
			'Buscar las Ventas
			StrSql += "Select SUM(Total)as Total" & vbCrLf
			StrSql += "from (" & vbCrLf

			StrSql += "Select InTTotal as Total" & vbCrLf
			StrSql += "From TblDocumentos" & vbCrLf
			StrSql += "Where" & vbCrLf
			StrSql += "IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And IntTurno=" & IdReg & vbCrLf
			StrSql += "And IntCaja='" & Pidcaja & "'" & vbCrLf
			'StrSql += "And IntCartera=0" & vbCrLf
			StrSql += "And Impresiones > 0" & vbCrLf

			StrSql += "Union all" & vbCrLf

			StrSql += "Select InTVrTotal as Total" & vbCrLf
			StrSql += "From TblCambioTurno" & vbCrLf
			StrSql += "Where" & vbCrLf
			StrSql += "IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And idTurno=" & IdReg & vbCrLf
			StrSql += "And StrCaja='" & Pidcaja & "'" & vbCrLf
			'StrSql += "And IntCartera=0" & vbCrLf
			StrSql += ")" & vbCrLf

			StrSql += "Total" & vbCrLf


			Dt = Nothing
			Dt = CMD.SelectSql(StrSql)
			If Dt.Rows.Count > 0 Then
				If IsNumeric(Dt.Rows(0)(0)) Then
					Ventas1 = Dt.Rows(0)(0)
				Else
					Ventas1 = 0
				End If
			Else
				Ventas1 = 0
			End If

		Else
			Ventas1 = 0
		End If

		If IdReg <> "0" Then
			'Buscar los Recaudos



			StrSql = "Select SUM(IntValor * TblTransacciones.IntCuadre)as Total" & vbCrLf
			StrSql += "From TblForPagos" & vbCrLf
			StrSql += "Inner Join TblDocPagos On TblForPagos.IntEmpresa = TblDocPagos.IntEmpresa and TblForPagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo and TblForPagos.IntRecibo = TblDocPagos.IntRecibo" & vbCrLf
			StrSql += "Inner Join TblTransacciones On TblDocPagos.IntEmpresa = TblTransacciones.IntEmpresa And  TblDocPagos.IntTipoRecibo = TblTransacciones.IntIdTransaccion" & vbCrLf
			StrSql += "Where" & vbCrLf
			StrSql += "TblDocPagos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And IntTurno=" & IdReg & vbCrLf
			Dt = Nothing
			Dt = CMD.SelectSql(StrSql)
			If Dt.Rows.Count > 0 Then
				If IsNumeric(Dt.Rows(0)(0)) Then
					Recaudos = Dt.Rows(0)(0)
				Else
					Recaudos = 0
				End If
			Else
				Recaudos = 0
			End If
		Else
			Recaudos = 0
		End If

		'Buscar los retiros de la caja

		StrSql = "Select SUM(IntValor)as Total" & vbCrLf
		StrSql += "From TblDetalleMovCaja" & vbCrLf
		StrSql += "Where IntIdRegCaja=" & IdReg
		StrSql += "And IntTipo=1"
		Dt = Nothing
		Dt = CMD.SelectSql(StrSql)
		If Dt.Rows.Count > 0 Then
			If IsNumeric(Dt.Rows(0)(0)) Then
				Retiros = Dt.Rows(0)(0)
			Else
				Retiros = 0
			End If
		Else
			Retiros = 0
		End If

		If IdReg <> "0" Then
			'Buscar las Ventas Credito
			Select Case POrigen
				Case 1
					StrSql = "Select SUM(TblDocumentosPago.InTValor)as Total" & vbCrLf
					StrSql += "From TblDocumentos" & vbCrLf
					StrSql += "Inner Join TblDocumentosPago on TblDocumentosPago.IntEmpresa=TblDocumentos.IntEmpresa and TblDocumentosPago.IntTransaccion=TblDocumentos.IntTransaccion and TblDocumentosPago.IntDocumento=TblDocumentos.IntDocumento" & vbCrLf
					StrSql += "Inner Join TblFormasdePago on TblFormasdePago.IntIdFormaPago=TblDocumentosPago.IntForPago" & vbCrLf
					StrSql += "Where TblDocumentos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					StrSql += "And IntTurno=" & IdReg & vbCrLf
					StrSql += "And IntCaja='" & Pidcaja & "'" & vbCrLf
					'StrSql += "And IntCartera=0" & vbCrLf
					StrSql += "And IntFpGrupo=5" & vbCrLf
				Case 2
					StrSql = ""
				Case Else
			End Select


			Dt = Nothing
			Dt = CMD.SelectSql(StrSql)
			If Dt.Rows.Count > 0 Then
				If IsNumeric(Dt.Rows(0)(0)) Then
					Credito = Dt.Rows(0)(0)
				Else
					Credito = 0
				End If
			Else
				Credito = 0
			End If

		Else
			Credito = 0
		End If

		Saldo = Math.Round(Base, 2) + Math.Round(Ventas1, 2) + Math.Round(Recaudos, 2) - Math.Round(Retiros, 2) - Math.Round(Credito, 2)

		'Actualizar Movimiento de Caja
		StrSql = "Update TblMovimientosCaja Set" & vbCrLf
		StrSql += "IntBase=" & Base & vbCrLf
		StrSql += ",IntVentas=" & Ventas1 & vbCrLf
		StrSql += ",IntRecaudos=" & Recaudos & vbCrLf
		StrSql += ",IntRetiros=" & Retiros & vbCrLf
		StrSql += ",IntSaldo=" & Saldo & vbCrLf
		StrSql += "Where IntIdRegistroCaja=" & IdReg & vbCrLf & vbCrLf

		StrSql += "Update TblCajas Set" & vbCrLf
		StrSql += "IntBase=" & Base & vbCrLf
		StrSql += ",IntVentas=" & Ventas1 & vbCrLf
		StrSql += ",IntRecaudos=" & Recaudos & vbCrLf
		StrSql += ",IntRetiros=" & Retiros & vbCrLf
		StrSql += ",IntSaldo=" & Saldo & vbCrLf
		StrSql += "Where Stridcaja='" & Pidcaja & "'" & vbCrLf
		CMD.EjecutarSql(StrSql)

	End Sub
	Public Sub RegistrarOperacionSalidaCaja(ByVal IdCaja As String, ByVal turno As Integer)
		Dim CmdGuardar As New Cl_EjecutarSQL
		Dim sql As String = ""


		'Actualizar el estado de la caja.  a cerrado
		sql = "Update TblCajas Set" & vbCrLf
		sql += "IntEstado2=0" & vbCrLf
		sql += "Where Stridcaja='" & IdCaja & "'" & vbCrLf

		'Ejecutar instrucción
		CmdGuardar.EjecutarSql(sql)

	End Sub

	''' <summary>
	''' Retorna un datatable con los datos de la caja 
	''' </summary>
	''' <param name="idcaja">id de la caja a consultar</param>
	''' <returns>datatable</returns>
	''' <remarks>Juan Cardona 12/10/2010</remarks>
	Public Shared Function GetSaldoCaja(ByVal idcaja As String) As Integer
		Dim CMD As New Cl_EjecutarSQL(1)
		Dim StrSql As String = ""
		Dim saldo As Integer = 0
		StrSql = "SELECT" & vbCrLf
		StrSql += "IntSaldo as Saldo" & vbCrLf
		StrSql += "From TblCajas" & vbCrLf
		StrSql += "WHERE StrIdCaja ='" & idcaja & "'"
		Try
			saldo = CInt(CMD.SelectSqlString(StrSql, True))
		Catch ex As Exception
			saldo = 0
			Return saldo
		End Try

		Return saldo
	End Function
	Public Shared Sub MostrarGauge(ByRef Pgauge As DevExpress.XtraGauges.Win.Gauges.Digital.DigitalGauge, PValor As Double, PDigitos As Boolean)
		Dim Texto As New HgiText
		Dim Digitos As Integer
		Dim Digitos1 As Integer
		Try


			Texto.TipoDato = HgiText.TipoDatos.Valor
			'Texto.Text = Math.Round(PValor, 0)
			Digitos = Len(PValor.ToString)
			Digitos1 = Int((Digitos - 1) / 3)
			Digitos = Digitos + Digitos1
			Select Case Texto.Properties.Mask.EditMask

				Case "n2"
					Digitos = Digitos + 3
				Case Else
			End Select
			Texto.Text = PValor
			Pgauge.Text = Texto.Text
			If Digitos < 4 Then
				Digitos = 4
			End If

			If PDigitos Then
				Pgauge.DigitCount = Digitos
			End If

			Pgauge.DisplayMode = DevExpress.XtraGauges.Core.Model.DigitalGaugeDisplayMode.FourteenSegment
			Pgauge.DisplayMode = DevExpress.XtraGauges.Core.Model.DigitalGaugeDisplayMode.Matrix8x14
			Pgauge.DisplayMode = DevExpress.XtraGauges.Core.Model.DigitalGaugeDisplayMode.SevenSegment



		Catch ex As Exception

		End Try

	End Sub
	''' <summary>
	''' Función para formatear un número sin decimales
	''' </summary>
	''' <param name="pnum"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function XformatoNumero(ByVal pnum As String) As String
		Dim result As String = ""
		Dim tamano As Integer

		result = Math.Abs(CDbl(pnum))
		tamano = result.Length

		Select Case tamano
			Case 4
				result = Left(result, 1) & "," & Right(result, 3)
			Case 5
				result = Left(result, 2) & "," & Right(result, 3)
			Case 6
				result = Left(result, 3) & "," & Right(result, 3)
			Case 7
				result = Left(result, 1) & "," & Mid(result, 2, 3) & "," & Right(result, 3)
			Case 8
				result = Left(result, 2) & "," & Mid(result, 3, 3) & "," & Right(result, 3)
			Case 9
				result = Left(result, 3) & "," & Mid(result, 4, 3) & "," & Right(result, 3)
			Case 10
				result = Left(result, 1) & "," & Mid(result, 2, 3) & "," & Mid(result, 5, 3) & "," & Right(result, 3)
			Case 11
				result = Left(result, 2) & "," & Mid(result, 3, 3) & "," & Mid(result, 6, 3) & "," & Right(result, 3)
			Case 12
				result = Left(result, 3) & "," & Mid(result, 4, 3) & "," & Mid(result, 7, 3) & "," & Right(result, 3)
		End Select

		If CDbl(pnum) < 0 Then
			result = "-" & result
		End If

		Return result

	End Function

	Public Sub New(PForma As Form)
		FuncionesForms = New Cl_FuncionesForms(PForma)

	End Sub
End Class
