Imports FworkHgi
Imports HGInetControladores
Imports ConexionDatosHGInet
Imports HGIFe


Public Class CtrlUGenDocumentos
	Private Forma As FrmUGenDocumentos
	Sub New(ByVal _forma As FrmUGenDocumentos)
		Forma = _forma
	End Sub
	Dim DocumentoG As TblDocumentos = New TblDocumentos
	Public TransaccionG As TblTransacciones = New TblTransacciones


	Public Sub GeneraFacturacionPH(ByVal GintEmpresa As Integer, ByVal GintAno As Integer, ByVal GintPeriodo As Integer, ByVal PItems As Boolean, ByVal PNovedades As Integer, ByVal PTransaccionFacturaE As Boolean, ByVal Dt As DataTable)
		Dim FPorLocal As Byte
		Dim MintDocumentoI As Long
		Dim MintDocumentoF As Long
		Dim MintDocumento As Long
		Dim Tercero As String
		Dim PrStrLocal As String
		Dim Sucursal As String
		Dim CCosto As String
		Dim SubCCosto As String
		Dim Strsql0 As String
		Dim strsql1 As String
		Dim Strsql2 As String
		Dim Strsql As String

		Dim StrOrden0 As String
		Dim StrOrden1 As String
		Dim StrOrden2 As String
		Dim StrOrden As String
		Dim PBytTipo As Byte
		Dim PFormaDePagoDian As String
		Dim PStrConceptoDocAdicional As String



		Try
			PFormaDePagoDian = Cl_FuncionesBD.GetTransaccionCampoString(Forma.Transaccion.TxtClave.Text, "StrFormaDePagoDef")
			PStrConceptoDocAdicional = Cl_FuncionesBD.GetTransaccionCampoString(Forma.Transaccion.TxtClave.Text, "StrConceptoDocAdicionalDef")

			If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, True) = False Then
				Exit Sub
			End If
			GeneraIncentivos()

			FPorLocal = Cl_FuncionesBD.GetEmpresaCampoByte("PhFacturaxInmueble")


			If PItems = False And PNovedades = False Then
				Cl_FuncionesForms.MensajeCritico("No ha seleccionado que facturar")
				Exit Sub
			End If
			If Len(Forma.TblVendedor.TxtClave.Text) = 0 Then
				Cl_FuncionesForms.MensajeCritico("Vendedor invalido")
				Exit Sub
			End If
			If Val(Forma.TxtTipo.Text) > 255 Then
				Cl_FuncionesForms.MensajeCritico("Tipo Factura No Válido")
				Exit Sub
			End If
			If Cl_FuncionesBD.ValidaFechaPeriodo(Forma, Forma.DatFecha.EditValue, True) = False Then
				'If DatFecha.EditValue < Cl_FuncionesBD.GetCalendarioFechaInicial(GintAno, GintPeriodo) Or DatFecha.EditValue > Cl_FuncionesBD.GetCalendarioFechaFinal(GintAno, GintPeriodo) Then
				'Cl_FuncionesForms.MensajeCritico( "Fecha no pertenece al periodo, Proceso no generado")
				Exit Sub
			End If
			MintDocumentoI = Val(Forma.TxtDocumentoI.Text)

			'Call Cl_FuncionesBD.SetTransaccionConsecutivo(Transaccion.TxtClave.Text, Val(TxtDocumentoI.Text))
			Cl_Funciones.IniciarBarrarProgreso("... Generando Documentos ...", True, False)

			PBytTipo = Val(Forma.TxtTipo.Text)
			strsql1 = "SELECT TblTerceros.StrIdTercero as Tercero" & vbCrLf
			If FPorLocal = 1 Then
				strsql1 += ", TblFacturaSerie.StrLocal as Local" & vbCrLf
			Else
				strsql1 += ",'0' as Local" & vbCrLf
			End If
			strsql1 += ",TblFacturaSerie.StrSucursal as Sucursal" & vbCrLf
			strsql1 += ",TblFacturaSerie.StrCCosto as CCosto" & vbCrLf
			strsql1 += ",TblFacturaSerie.StrSubCCosto as SubCCosto" & vbCrLf

			strsql1 += "FROM TblTerceros " & vbCrLf
			strsql1 += "INNER JOIN TblFacturaSerie ON TblTerceros.StrIdTercero = TblFacturaSerie.StrTercero" & vbCrLf

			strsql1 += "Where TblTerceros.intTestado = 1" & vbCrLf
			strsql1 += "And  TblFacturaSerie.Tipo = " & PBytTipo & vbCrLf
			strsql1 += "And  TblFacturaSerie.Grupo = 0" & vbCrLf
			strsql1 += Cl_FuncionesBD.GetCondCombo(Forma.TblSucursal, "TblFacturaSerie.StrSucursal") & vbCrLf
			strsql1 += Cl_FuncionesBD.GetCondCombo(Forma.TblCCosto, "TblFacturaSerie.StrCCosto") & vbCrLf
			strsql1 += Cl_FuncionesBD.GetCondCombo(Forma.TblSubCCosto, "TblFacturaSerie.StrSubCCosto") & vbCrLf
			strsql1 += "And  TblFacturaSerie.DatFechaInicial <= '" & Forma.DatFecha.EditValue & "'"
			strsql1 += "And  TblFacturaSerie.DatFechafinal >= '" & Forma.DatFecha.EditValue & "'"


			strsql1 += "GROUP BY TblTerceros.StrIdTercero" & vbCrLf
			strsql1 += ",TblFacturaSerie.StrSucursal" & vbCrLf
			strsql1 += ",TblFacturaSerie.StrCCosto" & vbCrLf
			strsql1 += ",TblFacturaSerie.StrSubCCosto" & vbCrLf
			If FPorLocal = 1 Then
				strsql1 += ", TblFacturaSerie.StrLocal" & vbCrLf
			End If

			Strsql2 = "SELECT TblNovedadesDocumentos.StrTercero as Tercero "
			If FPorLocal = 1 Then
				Strsql2 += ",TblNovedadesDocumentos.StrDoc as Local" & vbCrLf
			Else
				Strsql2 += ",'0' as Local" & vbCrLf
			End If
			'Strsql2 += ",'" & TblSucursal.TxtClave.Text & "' as Sucursal" & vbCrLf
			'Strsql2 += ",'" & TblCCosto.TxtClave.Text & "' as CCosto" & vbCrLf
			'Strsql2 += ",'" & TblSubCCosto.TxtClave.Text & "' as SubCCosto" & vbCrLf

			Strsql2 += ",'0' as Sucursal" & vbCrLf
			Strsql2 += ",'0' as CCosto" & vbCrLf
			Strsql2 += ",'0' as SubCCosto" & vbCrLf



			'Strsql2 += ",TblFacturaSerie.StrSucursal as Sucursal" & vbCrLf

			Strsql2 += "From TblNovedadesDocumentos" & vbCrLf
			Strsql2 += "Where Tipo =" & CInt(Forma.TxtTipo.Text) & vbCrLf
			If Forma.CboOrigen.EditValue <> 0 Then
				Strsql2 += "And IntOrigen =" & Forma.CboOrigen.EditValue & vbCrLf
			End If
			Strsql2 += "GROUP BY TblNovedadesDocumentos.StrTercero"
			If FPorLocal = 1 Then
				Strsql2 += ", TblNovedadesDocumentos.StrDoc" & vbCrLf
			End If
			If FPorLocal = 1 Then
				If Forma.CboOrden.EditValue = 0 Then
					StrOrden = "Order by Local,Tercero " & vbCrLf
					StrOrden1 = "Order BY TblFacturaSerie.StrLocal,TblFacturaSerie.StrTercero" & vbCrLf
					StrOrden2 = "ORDER BY TblNovedadesDocumentos.StrDoc,TblNovedadesDocumentos.StrTercero" & vbCrLf
				Else
					StrOrden = "Order By tercero,Local " & vbCrLf
					StrOrden1 = "Order BY TblFacturaSerie.StrTercero,TblFacturaSerie.StrLocal" & vbCrLf
					StrOrden2 = "ORDER BY TblNovedadesDocumentos.StrTercero,TblNovedadesDocumentos.StrDoc" & vbCrLf
				End If


			Else
				StrOrden = "Order by tercero,Local " & vbCrLf
				StrOrden1 = "Order BY TblFacturaSerie.StrTercero" & vbCrLf
				StrOrden2 = "Order BY TblNovedadesDocumentos.StrTercero" & vbCrLf



			End If
			Strsql0 = ""
			StrOrden0 = ""
			If PItems = True Then
				StrOrden0 = StrOrden1
				Strsql0 = strsql1
				'Strsql = strsql1 & StrOrden1


			End If
			If PNovedades <> 0 Then
				StrOrden0 = StrOrden2
				Strsql0 = Strsql2
				'Strsql = Strsql2 & StrOrden2
			End If
			If PItems = True And PNovedades <> 0 Then
				'Strsql = strsql1 & " UNION " & Strsql2 & StrOrden1
				Strsql0 = strsql1 & " UNION " & Strsql2
				StrOrden0 = StrOrden1

			End If




			Dim Msg As String
			Dim StrInc As String
			StrInc = "select local" & vbCrLf
			StrInc += "From" & vbCrLf
			StrInc += "(" & vbCrLf
			StrInc += Strsql0 & vbCrLf
			StrInc += ") qry" & vbCrLf
			StrInc += "Where Local not in(Select stridlocal from tbllocales)" & vbCrLf

			Msg = "Los Siguientes Registros Poseen inconsistencias para generar la facturación" & vbCrLf
			Msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
			If Cl_FuncionesForms.MensajedeInconsistencia(StrInc, Msg) = False Then
				Exit Sub
			End If
			'Strsql0 += vbCrLf & StrOrden

			Strsql = "select Tercero" & vbCrLf
			Strsql += ",local" & vbCrLf
			Strsql += ",max(Sucursal) as Sucursal" & vbCrLf
			Strsql += ",max(CCosto) as CCosto" & vbCrLf
			Strsql += ",max(SubCCosto) as SubCCosto" & vbCrLf
			Strsql += "from (" & Strsql0 & vbCrLf
			Strsql += ")" & vbCrLf
			Strsql += "A" & vbCrLf
			Strsql += "group by tercero,Local " & vbCrLf
			Strsql += StrOrden


			MintDocumento = Forma.TxtDocumentoI.Text
			Dim Cmd As Cl_EjecutarSQL
			Dim Lector As DataTable
			Cmd = New Cl_EjecutarSQL(1)
			Lector = New DataTable
			Lector = Cmd.SelectSql(Strsql)

			Dim J As Integer
			J = 0

			For J = 0 To Lector.Rows.Count - 1
				Try


					Tercero = Lector.Rows(J)("Tercero")
					PrStrLocal = Lector.Rows(J)("Local")
					Sucursal = Lector.Rows(J)("Sucursal")
					CCosto = Lector.Rows(J)("CCosto")
					SubCCosto = Lector.Rows(J)("SubCCosto")

					'
					'If PrStrLocal = "1084" Then


					'If Tercero = "830057144" Then
					Call GeneraFacturaSerie(GintEmpresa, GintAno, GintPeriodo, True, PItems, PNovedades, Forma.Transaccion.TxtClave.Text, MintDocumento, Tercero, "0", Forma.TblVendedor.TxtClave.Text, Sucursal, CCosto, SubCCosto, PrStrLocal, PBytTipo, Forma.TblBodega.TxtClave.Text, Forma.DatFecha.EditValue, Forma.DatVence.EditValue, 0, 0, Forma.TxtObservaciones.Text, 0, PTransaccionFacturaE, PStrConceptoDocAdicional, PFormaDePagoDian, Dt, "0", "0")
					'End If
					'End If
				Catch ex As Exception
					Cl_Funciones.DesplegarError(ex)
				End Try


			Next J
			Strsql = "delete From TblDetalleDocumentos " & vbCrLf
			Strsql += "Where StrProducto = '99'"
			'Call Cl_Funciones.EjecutaInstruccion(StrSql, 1)
			MintDocumentoF = Val(Forma.TxtDocumentoF.Text)

			'For j = MintDocumentoI To MintDocumentoF
			'Call GeneraCuotasDocumento(Val(XmTransaccion.TxtClave.Text), Val(XmTransaccion.TxtClave.Text), J, 0)
			'Next J
			If Cl_VariablesGlobales.InterfazEnlinea Then

				Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Forma.Transaccion, 0, "0", Nothing, Nothing, Nothing, Nothing, 1, 1, 1, Forma.DatFecha.Text, 1, 0, 0, 0, 0, Nothing)
			End If

			If Cl_VariablesGlobales.IntKardexAutomatico <> 0 Then
				Dim procesoInv As New CL_FuncionesInv()
				Call procesoInv.GeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "0", 0, 0, 0, 0, Date.Now.Date, "0", 0, 0, True)
			End If

			'Call GenerarCartera(XFechaDoc.fecha, XFechaDoc.fecha, 0, GintAno, GintPeriodo, 0, 0, 1)
			Cl_Funciones.PararBarraProgreso()
			Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
		Catch ex As Exception
			Cl_Funciones.PararBarraProgreso()
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Public Sub GeneraFacturacionNovedades(ByVal GintEmpresa As Integer, ByVal GintAno As Integer, ByVal GintPeriodo As Integer, ByVal PTransaccionFacturaE As Boolean, ByVal Dt As DataTable)
		Dim MintDocumentoI As Long
		Dim MintDocumentoF As Long
		Dim MintDocumento As Long
		Dim PrstrTercero1 As String
		Dim PrstrVendedor As String
		Dim PrstrVendedorExterno As String
		Dim PrstrDependencia As String
		Dim PrStrLocal As String
		Dim PrStrMoneda As String
		Dim PrIntDocRef As String
		Dim Strsql As String
		Dim PBytTipo As Byte
		Dim Observaciones As String = ""
		Dim PFormaDePagoDian As String
		Dim PStrConceptoDocAdicional As String

		Try
			PFormaDePagoDian = Cl_FuncionesBD.GetTransaccionCampoString(Forma.Transaccion.TxtClave.Text, "StrFormaDePagoDef")
			PStrConceptoDocAdicional = Cl_FuncionesBD.GetTransaccionCampoString(Forma.Transaccion.TxtClave.Text, "StrConceptoDocAdicionalDef")


			If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, True) = False Then
				Exit Sub
			End If






			If Len(Forma.TblVendedor.TxtClave.Text) = 0 Then
				Cl_FuncionesForms.MensajeCritico("Vendedor invalido")
				Exit Sub
			End If
			If Cl_FuncionesBD.ValidaFechaPeriodo(Forma, Forma.DatFecha.EditValue, True) = False Then
				'If DatFecha.EditValue < Cl_FuncionesBD.GetCalendarioFechaInicial(GintAno, GintPeriodo) Or DatFecha.EditValue > Cl_FuncionesBD.GetCalendarioFechaFinal(GintAno, GintPeriodo) Then
				'Cl_FuncionesForms.MensajeCritico( "Fecha no pertenece al periodo, Proceso no generado")
				Exit Sub
			End If
			MintDocumentoI = Val(Forma.TxtDocumentoI.Text)


			If Cl_FuncionesDoc.ValidaRangoFactura1(Forma.Transaccion.TxtClave.Text, MintDocumentoI) = False Then
				Exit Sub
			End If



			'Call Cl_FuncionesBD.SetTransaccionConsecutivo(Transaccion.TxtClave.Text, Val(TxtDocumentoI.Text))
			Cl_Funciones.IniciarBarrarProgreso("... Generando Documentos ...", True, False)

			PBytTipo = Val(Forma.TxtTipo.Text)


			Strsql = "SELECT TblNovedadesDocumentos.StrTercero as Tercero" & vbCrLf
			Strsql += ",TblNovedadesDocumentos.StrVinculado as Dependencia" & vbCrLf
			Strsql += ",TblNovedadesDocumentos.StrMoneda as Moneda" & vbCrLf
			Strsql += ",TblNovedadesDocumentos.StrObservaciones as Observaciones" & vbCrLf
			Strsql += ",TblNovedadesDocumentos.StrVendedor as Vendedor" & vbCrLf
			Strsql += ",TblNovedadesDocumentos.StrVendedorExterno as VendedorExterno" & vbCrLf
			If Forma.FPorLocal = 1 Then
				Strsql += ",TblNovedadesDocumentos.StrDoc as Local" & vbCrLf
			Else
				Strsql += ",'0' as Local" & vbCrLf
			End If
			'se valida si los documentos son de los intereses desdepagos no tenga en cuenta o agrupe por la fecha y el doc ref y genere de esta forma solo un documento
			If Forma.PInteresPago = False Then
				If Cl_VariablesGlobales.IntPersonalizacion = Cl_VariablesGlobales._IntPersonalizacion.PH Then
					Strsql += ",TblNovedadesDocumentos.DatFechaF as Fecha" & vbCrLf
					Strsql += ",TblNovedadesDocumentos.StrDocumentoRef as DocRef" & vbCrLf
				End If
			End If



			Strsql += "From TblNovedadesDocumentos" & vbCrLf
			Strsql += "LEFT JOIN  TblTerceros On TblNovedadesDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
			Strsql += "LEFT JOIN  TblVinculados On TblNovedadesDocumentos.StrVinculado = TblVinculados.IntIdVinculado And TblNovedadesDocumentos.StrTercero = TblVinculados.StrTercero" & vbCrLf
			Strsql += "Where Tipo =" & CInt(Forma.TxtTipo.Text) & vbCrLf
			If Forma.CboOrigen.EditValue <> 0 Then
				Strsql += "And IntOrigen =" & Forma.CboOrigen.EditValue & vbCrLf
			End If
			Strsql += "GROUP BY TblNovedadesDocumentos.StrTercero"
			Strsql += ",TblNovedadesDocumentos.StrVinculado"
			Strsql += ",TblNovedadesDocumentos.StrMoneda"
			Strsql += ",TblNovedadesDocumentos.StrObservaciones "
			Strsql += ",TblNovedadesDocumentos.StrVendedor " & vbCrLf
			Strsql += ",TblNovedadesDocumentos.StrVendedorExterno" & vbCrLf
			If Forma.FPorLocal = 1 Then
				Strsql += ",TblNovedadesDocumentos.StrDoc " & vbCrLf
			End If
			If Forma.CboOrden.EditValue = 5 Then
				Strsql += " ,TblTerceros.StrParametro2 " & vbCrLf
			End If
			'se valida si los documentos son de los intereses desdepagos no tenga en cuenta o agrupe por la fecha y el doc ref y genere de esta forma solo un documento
			If Forma.PInteresPago = False Then
				' ojo caso 252919
				If Cl_VariablesGlobales.IntPersonalizacion = Cl_VariablesGlobales._IntPersonalizacion.PH Then
					Strsql += ",TblNovedadesDocumentos.DatFechaF" & vbCrLf
					Strsql += ",TblNovedadesDocumentos.StrDocumentoRef" & vbCrLf
				End If

			End If

			'se valida si los documentos son de los intereses desdepagos no tenga en cuenta el orden ya que solo se genera un documento.
			If Forma.PInteresPago Then
				Strsql += ",TblTerceros.StrIdTercero" & vbCrLf
				Strsql += "Order BY TblTerceros.StrIdTercero" & vbCrLf
			Else
				Select Case Forma.CboOrden.EditValue
					Case 0
						Strsql += ",TblTerceros.StrIdTercero" & vbCrLf
						Strsql += "Order BY TblTerceros.StrIdTercero" & vbCrLf
					Case 1
						Strsql += ",TblVinculados.IntIdVinculado" & vbCrLf
						Strsql += "Order BY TblVinculados.IntIdVinculado" & vbCrLf

					Case 2
						Strsql += ",TblTerceros.StrSector" & vbCrLf
						Strsql += "Order BY TblTerceros.StrSector" & vbCrLf

					Case 3
						Strsql += ",TblVinculados.StrSector" & vbCrLf
						Strsql += " Order BY TblVinculados.StrSector" & vbCrLf
					Case 4
						Strsql += ",TblNovedadesDocumentos.DatFecha" & vbCrLf
						Strsql += " Order BY TblNovedadesDocumentos.DatFecha" & vbCrLf
					Case 5
						Strsql += " Order BY TblTerceros.StrParametro2" & vbCrLf
					Case 6
						Strsql += ",TblNovedadesDocumentos.StrVendedor" & vbCrLf
						Strsql += "Order BY TblNovedadesDocumentos.StrVendedor" & vbCrLf

				End Select
			End If







			MintDocumento = Forma.TxtDocumentoI.Text
			Dim Cmd As Cl_EjecutarSQL
			Dim Lector As DataTable
			Cmd = New Cl_EjecutarSQL(1)
			Lector = New DataTable
			Lector = Cmd.SelectSql(Strsql)

			Dim J As Integer
			J = 0

			For J = 0 To Lector.Rows.Count - 1
				Try


					PrstrTercero1 = Lector.Rows(J)("Tercero")
					PrstrDependencia = Lector.Rows(J)("Dependencia")
					PrstrVendedor = Lector.Rows(J)("Vendedor")
					PrstrVendedorExterno = Lector.Rows(J)("VendedorExterno")
					PrStrLocal = Lector.Rows(J)("Local")
					PrStrMoneda = Lector.Rows(J)("Moneda")
					'se valida si esta seleccionada la obserbacion general o de la novedad
					If Forma.CboObservaciones.EditValue = 0 Then
						Observaciones = Forma.TxtObservaciones.Text
					Else
						Try
							Observaciones = Lector.Rows(J)("Observaciones")
						Catch ex As Exception

						End Try
					End If
					Try
						PrIntDocRef = Lector.Rows(J)("DocRef")
					Catch ex As Exception
						PrIntDocRef = 0
					End Try

					Call GeneraFacturaSerie(GintEmpresa, GintAno, GintPeriodo, False, False, Forma.CboOrigen.EditValue, Forma.Transaccion.TxtClave.Text, MintDocumento, PrstrTercero1, PrstrDependencia, Forma.TblVendedor.TxtClave.Text, Forma.TblSucursal.TxtClave.Text, Forma.TblCCosto.TxtClave.Text, Forma.TblSubCCosto.TxtClave.Text, PrStrLocal, PBytTipo, Forma.TblBodega.TxtClave.Text, Forma.DatFecha.EditValue, Forma.DatVence.EditValue, PrIntDocRef, CLng(PrStrLocal), Observaciones, PrStrMoneda, PTransaccionFacturaE, PStrConceptoDocAdicional, PFormaDePagoDian, Dt, PrstrVendedor, PrstrVendedorExterno)

				Catch ex As Exception

				End Try


			Next J
			Strsql = "delete From TblDetalleDocumentos "
			Strsql = Strsql & " Where StrProducto = '99'"
			'Call Cl_Funciones.EjecutaInstruccion(StrSql, 1)
			MintDocumentoF = Val(Forma.TxtDocumentoI.Text)


			'For j = MintDocumentoI To MintDocumentoF
			'Call GeneraCuotasDocumento(Val(XmTransaccion.TxtClave.Text), Val(XmTransaccion.TxtClave.Text), J, 0)
			'Next J
			If Cl_VariablesGlobales.InterfazEnlinea Then

				Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Forma.Transaccion, 0, "0", Nothing, Nothing, Nothing, Nothing, 1, 1, 1, Forma.DatFecha.Text, 1, 0, 0, 0, 0, Nothing)
			End If

			'Call GenerarCartera(XFechaDoc.fecha, XFechaDoc.fecha, 0, GintAno, GintPeriodo, 0, 0, 1)
			Cl_Funciones.PararBarraProgreso()
			Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Private Sub GeneraIncentivos()
		Dim StrSql As String
		Dim Cmd As Cl_EjecutarSQL
		Dim Lector As DataTable
		Dim Vlocal As String
		Dim VlocalAnt As String = ""
		Dim VFecha As Date
		Dim VDiasSem1 As Integer
		Dim VDiasFest1 As Integer
		Dim VDias1 As String = ""
		Dim VDiasSem2 As Integer
		Dim VDiasFest2 As Integer
		Dim VDias2 As String = ""
		Dim VDiasSem3 As Integer
		Dim VDiasFest3 As Integer
		Dim VDias3 As String = ""
		Dim PintAnoAnt As Integer
		Dim PintPeriodoAnt As Integer
		PintAnoAnt = Cl_VariablesGlobales.AgnoActual
		PintPeriodoAnt = Cl_VariablesGlobales.PeriodoActual - 1
		If PintPeriodoAnt = 0 Then
			PintAnoAnt = Cl_VariablesGlobales.AgnoActual - 1
			PintPeriodoAnt = Cl_VariablesGlobales.PeriodosAno1
		End If

		StrSql = "update TblLocales" & vbCrLf
		StrSql += "Set DiasSem1 = 0 " & vbCrLf
		StrSql += ",DiasFest1 = 0 " & vbCrLf
		StrSql += ",Incentivo1 = 0 " & vbCrLf
		StrSql += ",Dias1 = ''" & vbCrLf

		StrSql += ",DiasSem2 = 0 " & vbCrLf
		StrSql += ",DiasFest2 = 0 " & vbCrLf
		StrSql += ",Incentivo2 = 0 " & vbCrLf
		StrSql += ",Dias2 = ''" & vbCrLf

		StrSql += ",DiasSem3 = 0 " & vbCrLf
		StrSql += ",DiasFest3 = 0 " & vbCrLf
		StrSql += ",Incentivo3 = 0 " & vbCrLf
		StrSql += ",Dias3 = ''" & vbCrLf

		Cl_Funciones.EjecutaInstruccion(StrSql, 1)



		StrSql = "select Local" & vbCrLf
		StrSql += ",Fecha" & vbCrLf
		StrSql += ",noabrio" & vbCrLf
		StrSql += ",NoCApertura" & vbCrLf
		StrSql += ",NoCCierre" & vbCrLf
		StrSql += "from tbllocalesapertura" & vbCrLf
		StrSql += "where (noabrio = 1" & vbCrLf
		StrSql += "or NoCApertura = 1" & vbCrLf
		StrSql += "or NoCCierre = 1)" & vbCrLf
		StrSql += "And cast(left(Fecha,11) as datetime) BETWEEN '" & Cl_FuncionesBD.GetCalendarioAdmCampoDate(PintAnoAnt, PintPeriodoAnt, "DatFechaInicial") & "'" & vbCrLf
		StrSql += "And '" & Cl_FuncionesBD.GetCalendarioAdmCampoDate(PintAnoAnt, PintPeriodoAnt, "DatFechaFinal") & "'" & vbCrLf
		StrSql += "order by Local,fecha" & vbCrLf
		Cmd = New Cl_EjecutarSQL(1)
		Lector = New DataTable
		Lector = Cmd.SelectSql(StrSql)

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			Vlocal = Lector.Rows(J)("Local")
			VFecha = Lector.Rows(J)("Fecha")
			If Vlocal <> VlocalAnt Then
				TotalizaLocal(VlocalAnt, VDiasSem1, VDiasFest1, VDias1, VDiasSem2, VDiasFest2, VDias2, VDiasSem3, VDiasFest3, VDias3)
				VlocalAnt = Vlocal
				VDiasSem1 = 0
				VDiasFest1 = 0
				VDias1 = ""

				VDiasSem2 = 0
				VDiasFest2 = 0
				VDias2 = ""

				VDiasSem3 = 0
				VDiasFest3 = 0
				VDias3 = ""
			End If
			If Cl_FuncionesBD.GetDiaFestivo(VFecha) Then
				If Lector.Rows(J)("NoAbrio") = True Then
					VDiasFest1 += 1
				End If
				If Lector.Rows(J)("NoCApertura") = True Then
					VDiasFest2 += 1
				End If
				If Lector.Rows(J)("NoCCierre") = True Then
					VDiasFest3 += 1
				End If

			Else
				If Lector.Rows(J)("NoAbrio") = True Then
					VDiasSem1 += 1
				End If
				If Lector.Rows(J)("NoCApertura") = True Then
					VDiasSem2 += 1
				End If
				If Lector.Rows(J)("NoCCierre") = True Then
					VDiasSem3 += 1
				End If

			End If
			If Lector.Rows(J)("NoAbrio") = True Then
				If VDias1.Length = 0 Then
					VDias1 += Cl_FuncionesFecha.Dia2(VFecha)
				Else
					VDias1 += "," & Cl_FuncionesFecha.Dia2(VFecha)
				End If

			End If
			If Lector.Rows(J)("NoCApertura") = True Then
				If VDias2.Length = 0 Then
					VDias2 += Cl_FuncionesFecha.Dia2(VFecha)
				Else
					VDias2 += "," & Cl_FuncionesFecha.Dia2(VFecha)
				End If

			End If
			If Lector.Rows(J)("NoCCierre") = True Then
				If VDias3.Length = 0 Then
					VDias3 += Cl_FuncionesFecha.Dia2(VFecha)
				Else
					VDias3 += "," & Cl_FuncionesFecha.Dia2(VFecha)
				End If

			End If



		Next J
		TotalizaLocal(VlocalAnt, VDiasSem1, VDiasFest1, VDias1, VDiasSem2, VDiasFest2, VDias2, VDiasSem3, VDiasFest3, VDias3)
	End Sub
	Private Sub TotalizaLocal(ByVal PLocal As String, ByVal PdiasSem1 As Integer, ByVal PdiasFest1 As Integer, ByVal Pdias1 As String, ByVal PdiasSem2 As Integer, ByVal PdiasFest2 As Integer, ByVal Pdias2 As String, ByVal PdiasSem3 As Integer, ByVal PdiasFest3 As Integer, ByVal Pdias3 As String)
		Dim Strsql As String
		If PLocal <> "" Then
			Strsql = "update TblLocales" & vbCrLf
			Strsql += "Set DiasSem1 = " & PdiasSem1 & vbCrLf
			Strsql += ",DiasFest1 = " & PdiasFest1 & vbCrLf
			Strsql += ",Dias1 = '" & Pdias1 & "'" & vbCrLf

			Strsql += ",DiasSem2 = " & PdiasSem2 & vbCrLf
			Strsql += ",DiasFest2 = " & PdiasFest2 & vbCrLf
			Strsql += ",Dias2 = '" & Pdias2 & "'" & vbCrLf

			Strsql += ",DiasSem3 = " & PdiasSem3 & vbCrLf
			Strsql += ",DiasFest3 = " & PdiasFest3 & vbCrLf
			Strsql += ",Dias3 = '" & Pdias3 & "'" & vbCrLf

			Strsql += "Where StrIdLocal = '" & PLocal & "'" & vbCrLf

			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

		End If
	End Sub

	Private Sub GeneraFacturaSerie(ByVal PintEmpresa As Integer, ByVal PintAno As Integer, ByVal PintPeriodo As Integer, ByVal PPh As Boolean, ByVal Pitems As Boolean, ByVal PNovedades As Integer, ByVal PStrTransaccion1 As String, ByRef MintDocumento As Long, ByVal PStrTercero As String, ByVal PStrDependencia As String, ByVal PVendedor As String, ByVal PSucursal As String, ByVal PCCosto As String, ByVal PSubCCosto As String, ByVal PLocal As String, ByVal PBytTipo As Byte, ByVal PstrBodega As String, ByVal PDatFecha As Date, ByVal PDatFechaVence As Date, ByVal PIntDocRef As Long, ByVal PintPedido As Long, ByVal PstrObservaciones As String, ByVal PstrMoneda As String, ByVal PTransaccionFacturaE As Boolean, ByVal PStrConceptoDocAdicional As String, ByVal StrFormaDePagoDian As String, ByVal Dt As DataTable, ByVal PVendedorNovedad As String, ByVal PVendedorExterno As String)
		Dim Strsql As String
		Dim Producto, Cpto As String
		Dim Lote As String
		Dim Local As String
		Dim Sucursal As String
		Dim CCosto As String
		Dim SubCCosto As String
		Dim DocRefD, i As Integer
		Dim Serie As String
		Dim Serie1 As String
		Dim Descripcion1 As String
		Dim Cantidad, PorDescuentoFin As Double
		Dim Factor As Double
		Dim Precio As Double
		Dim PintEdad As Integer
		Dim PDatFechaI As Date
		Dim PDatFechaF As Date
		Dim Detalle As String
		Dim MDatVencimiento, FechaDesFin As Date
		Dim DescuentoTercero As Boolean = Forma.ChkDescuentoTercero.Checked
		Dim PIntPorDescuentoUnitario As Double


		Dim StrTerceroAux As String
		Dim Cmd As Cl_EjecutarSQL
		Dim Lector As DataTable
		Dim Msg As String = ""

		Try

			If PDatFecha = PDatFechaVence Then
				MDatVencimiento = Cl_FuncionesFecha.SumaFecha(PDatFecha, DateInterval.Day, Cl_FuncionesBD.GetTerceroCampoInteger(PStrTercero, "IntPlazo"))
			Else
				MDatVencimiento = PDatFechaVence

			End If

			'720813 - Optimizacion
			Dim Trn As DataTable = Cl_FuncionesBD.GetTabla("tblTerceros", PStrTercero)
			'convierte el DataTable al objeto
			Dim TerceroG As TblTerceros = Trn.DataTableToList(Of TblTerceros)().FirstOrDefault()

			'se valida si las novedades son de contratos para dejar el vendedor de la novedad
			If Forma.CboOrigen.EditValue = 4 Then
				PVendedor = PVendedorNovedad
			Else
				'[723084]
				'Si envian * selecciona el vendedor del tercero, si envian 0 selecciona el vendedor de la novedad
				If PVendedor = "*" Then
					PVendedor = TerceroG.StrVendedor 'Cl_FuncionesBD.GetTerceroVendedor(PStrTercero)
				ElseIf PVendedor = "0" And Not String.IsNullOrWhiteSpace(PVendedorNovedad) Then '[730791]
					PVendedor = PVendedorNovedad
				End If
			End If

			If PSucursal = "*" Then
				PSucursal = TerceroG.StrSucursal 'Cl_FuncionesBD.GetTerceroCampoString(PStrTercero, "StrSucursal")
			End If
			If PCCosto = "*" Then
				PCCosto = "0"
			End If
			If PSubCCosto = "*" Then
				PSubCCosto = "0"
			End If

			StrTerceroAux = PVendedorExterno

			Select Case Cl_FuncionesBD.GetEmpresaCampoByte("IntPhTerceroAux")
				Case 0
					StrTerceroAux = Cl_FuncionesBD.GetInmuebleCampoString(PLocal, "StrPropietario")
				Case 1
					StrTerceroAux = Cl_FuncionesBD.GetInmuebleCampoString(PLocal, "StrArrendatario")
				Case 2
					StrTerceroAux = Cl_FuncionesBD.GetInmuebleCampoString(PLocal, "StrAdministrador")
				Case 3
					StrTerceroAux = Cl_FuncionesBD.GetInmuebleCampoString(PLocal, "StrRepresentante")
				Case 4
					StrTerceroAux = Cl_FuncionesBD.GetInmuebleCampoString(PLocal, "StrDelegado")

				Case Else
					StrTerceroAux = Cl_FuncionesBD.GetInmuebleCampoString(PLocal, "StrPropietario")
			End Select

			'Se valida si las novedades son de contrato para llevar el vendedor externo al Tercero Aux
			If Forma.CboOrigen.EditValue = 4 Then
				StrTerceroAux = PVendedorExterno
			End If

			If Len(StrTerceroAux) = 0 Then
				StrTerceroAux = "0"

			End If

			'[765725] Se valida si en personalización tiene PH y se estan generando novedades de pedido para poner el local en 0
			If Cl_VariablesGlobales.IntPersonalizacion = Cl_VariablesGlobales._IntPersonalizacion.PH And Forma.CboOrigen.EditValue = 2 Then
				PLocal = 0
			End If

			If Cl_FuncionesBD.CreaDocumento(1, Msg, PStrTransaccion1, MintDocumento, PDatFecha, MDatVencimiento, StrFormaDePagoDian, "0", PIntDocRef, PintPedido, PStrTercero, PStrDependencia, PVendedor, 0, "0", "0", "0", "0", PStrConceptoDocAdicional, PSucursal, PCCosto, PSubCCosto, StrTerceroAux, "0", "0", PstrBodega, "0", 0, 1, 1, 1, PstrObservaciones, PLocal, Forma.DatFechaPh.EditValue, MDatVencimiento, Forma.TblClase.TxtClave.Text, PstrMoneda, "0", "0", 0, Date.Now, CInt(Forma.TxtTipo.Text), "0", 0, 0, 0, 0, 0, 0, Cl_VariablesGlobales.NroEstacion, 0, 0, 0, 0, Forma.TxtAnoCartera.Text, Forma.TxtPeriodoCartera.Text, False, "0", Date.Now) Then

				For i = 0 To Dt.Rows.Count - 1
					FechaDesFin = Dt.Rows(i)("Fecha")
					PorDescuentoFin = Dt.Rows(i)("DescFin")
					Cpto = Dt.Rows(i)("Cpto")

					If Dt.Rows(i)("Dias") = 0 Then
						Dt.Rows(i)("Dias") = Cl_FuncionesFecha.DiasEntreFechas(PDatFecha, FechaDesFin, 0)
					Else
						Dt.Rows(i)("Fecha") = Cl_FuncionesFecha.SumaFecha(PDatFecha, DateInterval.Day, Dt.Rows(i)("Dias"))
						FechaDesFin = Dt.Rows(i)("Fecha")
					End If

					Cl_FuncionesBD.CreaDescuentoFin(PStrTransaccion1, MintDocumento, FechaDesFin, PorDescuentoFin, Cpto, Dt.Rows(i)("Dias"))
				Next

				' Cl_FuncionesBD.CreaDescuentoFin(PStrTransaccion1, MintDocumento, Forma.DatDescFin.EditValue, Forma.TxtDescFinanciero.EditValue, "0")

				'se valida si el formulario tiene activo la ruta de archivos
				If Forma.HgiArchivo.Enabled Then
					'se valida si la ruta no esta basia
					If Forma.HgiArchivo.TxtArchivo.Text <> "" Then
						CrearAnexos(PStrTransaccion1, MintDocumento)
					End If

				End If
				If Pitems = True Then
					Strsql = "SELECT StrTercero as Tercero" & vbCrLf
					Strsql += ",StrProducto as Producto" & vbCrLf
					Strsql += ",StrLocal as Local" & vbCrLf
					Strsql += ",IntCantidad as Cantidad" & vbCrLf
					Strsql += ",IntValor as Precio" & vbCrLf
					Strsql += ",IntDescuento as Descuento " & vbCrLf
					Strsql += ",IntFactor as Factor" & vbCrLf
					Strsql += ",Tipo as Tipo" & vbCrLf
					Strsql += ",DatFechaInicial as FechaI" & vbCrLf
					Strsql += ",DatFechaFinal as FechaF" & vbCrLf
					Strsql += ",StrSucursal as Sucursal" & vbCrLf
					Strsql += ",StrCCosto as CCosto" & vbCrLf
					Strsql += ",StrSubCCosto as SubCCosto" & vbCrLf
					Strsql += ",StrDetalle as Detalle" & vbCrLf
					Strsql += "From TblFacturaSerie" & vbCrLf
					Strsql += "Where TblFacturaSerie.Strtercero  = '" & PStrTercero & "'" & vbCrLf
					'Strsql += "And TblFacturaSerie.StrVinculado  = '" & PStrDependencia & "'" & vbCrLf

					' ojo caso 233548
					If Forma.FPorLocal = 1 Then
						'If PLocal <> "0" Then
						Strsql += "And TblFacturaSerie.Strlocal  = '" & PLocal & "'" & vbCrLf
						'End If
					End If

					Strsql += "And TblFacturaSerie.Tipo  = " & PBytTipo & vbCrLf
					Strsql += "And TblFacturaSerie.Grupo  = 0" & vbCrLf
					Strsql += "And TblFacturaSerie.DatFechaFinal  >= '" & Forma.DatFecha.EditValue & "'" & vbCrLf

					Cmd = New Cl_EjecutarSQL(1)
					Lector = New DataTable
					Lector = Cmd.SelectSql(Strsql)

					Dim J As Integer
					J = 0

					For J = 0 To Lector.Rows.Count - 1
						Try

							Producto = Lector.Rows(J)("Producto")
							Local = Lector.Rows(J)("Local")
							Cantidad = Lector.Rows(J)("Cantidad")
							Try
								Detalle = Lector.Rows(J)("Detalle")
							Catch ex As Exception
								Detalle = ""
							End Try
							'Caso # 291380
							If Forma.CboListaPrecios.EditValue = 0 Then
								Precio = Lector.Rows(J)("Precio")
								'proceso de Coheficiente - Caso # 438035
								If Precio = 0 Then
									If Cl_VariablesGlobales.IntPersonalizacion = Cl_VariablesGlobales._IntPersonalizacion.PH Then
										Precio = Cl_FuncionesBD.GetProductoPrecio(PstrBodega, PStrTercero, Producto, 0, Date.Now, "0")
									End If
								End If
							Else
								Precio = Cl_FuncionesBD.GetProductoPrecio(PstrBodega, PStrTercero, Producto, Forma.CboListaPrecios.EditValue, PDatFecha, "0")
							End If
							PIntPorDescuentoUnitario = Lector.Rows(J)("Descuento")
							Sucursal = Lector.Rows(J)("Sucursal")
							CCosto = Lector.Rows(J)("CCosto")
							SubCCosto = Lector.Rows(J)("SubCCosto")

							'Cl_FuncionesBD.CreaDetalleDocumento(PStrTransaccion, MintDocumento, Producto, "0", "0", PStrTercero, Cantidad, Precio, Local, J, 1, Date.Now, Date.Now, PstrBodega, DescuentoTercero, 0, 0, PStrDependencia, "0", Sucursal, CCosto, SubCCosto, 0, 0, "", True, 1)
							' se cambia para el tesoro


							Dim PstrUnidad As String
							Dim PIntCantidadInv As Double
							PstrUnidad = Cl_FuncionesBD.GetProductoCampoString(Producto, "strUnidad")
							PIntCantidadInv = Cantidad

							Cl_FuncionesDoc.CreaDetalleDocumentos(PStrTransaccion1, MintDocumento, Producto, PstrUnidad, "0", "0", "0", "0", PStrTercero, Cantidad, PIntCantidadInv, Precio, J, Local, "0", "0", 1, Date.Now, Date.Now, PstrBodega, DescuentoTercero, 0, PIntPorDescuentoUnitario, PStrDependencia, "0", Sucursal, CCosto, SubCCosto, 0, 0, Detalle, True, 1, Msg)


						Catch ex As Exception
							Cl_Funciones.DesplegarError(ex)

						End Try

					Next J

				End If
				If PNovedades <> 0 Then
					'735039 - Se agrega consulta para que agrupe en una linea cuando separa intereses
					Dim SeparaIntereses As Boolean = Cl_FuncionesBD.GetEmpresaCampoBoolean("IntSepararIntereses")


					Strsql = "SELECT  StrProducto as Producto" & vbCrLf
					Strsql += ",StrDoc as Local" & vbCrLf
					Strsql += ",StrVinculado as Dependencia" & vbCrLf
					Strsql += ",StrLote as Lote" & vbCrLf
					If SeparaIntereses = False Then
						Strsql += ",StrSerie as Serie" & vbCrLf
					Else
						Strsql += ",Min(StrSerie) as Serie" & vbCrLf
					End If
					Strsql += ",StrSerie1 as Serie1" & vbCrLf
					Strsql += ",StrDescripcion as Descripcion" & vbCrLf
					Strsql += ",StrDocumentoRef as DocumentoRef" & vbCrLf
					Strsql += ",max(IntCantidad) as Cantidad" & vbCrLf
					Strsql += ",max(IntFactor) as Factor" & vbCrLf
					Strsql += ",Sum(IntValorUnitario) as Precio" & vbCrLf
					If SeparaIntereses = False Then
						Strsql += ",Sum(IntEdad) as Edad" & vbCrLf
					Else
						Strsql += ",max(IntEdad) as Edad" & vbCrLf
					End If
					Strsql += ",Max(DatFecha) as Fecha" & vbCrLf
					Strsql += ",Max(DatFechaI) as FechaI" & vbCrLf
					Strsql += ",Max(DatFechaF) as FechaF" & vbCrLf
					Strsql += ",Max(IntDescuento) as Descuento" & vbCrLf
					Strsql += "From TblNovedadesDocumentos" & vbCrLf
					Strsql += "Where TblNovedadesDocumentos.IntEmpresa  = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					Strsql += "And TblNovedadesDocumentos.StrTercero  = '" & PStrTercero & "'" & vbCrLf
					Strsql += "And TblNovedadesDocumentos.StrVinculado  = '" & PStrDependencia & "'" & vbCrLf
					'se valida si la novedad es de contratos
					If PNovedades = 4 Then
						Strsql += "And TblNovedadesDocumentos.StrVendedor  = '" & PVendedorNovedad & "'" & vbCrLf
					End If

					'[765725] Se agrega para que al generar las novedades de pedidos el Local sea igual al numero del pedido y genere bien el detalle.
					If Cl_VariablesGlobales.IntPersonalizacion = Cl_VariablesGlobales._IntPersonalizacion.PH And Forma.CboOrigen.EditValue = 2 Then
						PLocal = PintPedido
					End If

					'If PLocal <> "0" Then
					If Forma.FPorLocal = 1 Then
						'If PPh = True Then
						Strsql += "And TblNovedadesDocumentos.StrDoc  = '" & PLocal & "'" & vbCrLf
					End If

					If Forma.CboOrigen.EditValue <> 0 Then
						Strsql += "And IntOrigen =" & Forma.CboOrigen.EditValue & vbCrLf
					End If

					Strsql += "And TblNovedadesDocumentos.Tipo  = " & CInt(Forma.TxtTipo.Text) & vbCrLf
					Strsql += "Group By IntEmpresa"
					Strsql += ",StrTercero" & vbCrLf
					Strsql += ",StrVinculado" & vbCrLf
					If SeparaIntereses = False Then
						Strsql += ",StrSerie" & vbCrLf
					End If
					Strsql += ",StrProducto" & vbCrLf
					Strsql += ",StrLote" & vbCrLf
					Strsql += ",StrDoc" & vbCrLf
					Strsql += ",StrDocumentoRef" & vbCrLf
					Strsql += ",StrDescripcion" & vbCrLf
					Strsql += ",StrSerie1" & vbCrLf
					Strsql += "order by StrDocumentoRef " & vbCrLf
					Cmd = New Cl_EjecutarSQL(1)
					Lector = New DataTable
					Lector = Cmd.SelectSql(Strsql)

					Dim J As Integer
					J = 0

					For J = 0 To Lector.Rows.Count - 1

						Try

							'Application.DoEvents()
							Producto = Lector.Rows(J)("Producto")
							Lote = Lector.Rows(J)("Lote")
							Serie = Lector.Rows(J)("Serie")
							Serie1 = Lector.Rows(J)("Serie1")
							Local = Val(Lector.Rows(J)("Local"))
							If Forma.CboOrigen.EditValue = 4 Then
								DocRefD = 0
							Else
								If PPh = False Then

									DocRefD = Lector.Rows(J)("Local")
									Serie1 = Lector.Rows(J)("DocumentoRef")

								Else
									'se valida si ingresa las serie es de la novedad
									If Forma.ChkSerieNovedad.Checked = False Then

										Serie = Serie & Serie1 & Lector.Rows(J)("DocumentoRef")
										Serie1 = Lector.Rows(J)("Local")
									End If

									Try
										DocRefD = CInt(Lector.Rows(J)("DocumentoRef"))
									Catch ex As Exception
										DocRefD = 0
									End Try


								End If
							End If


							Try
								Descripcion1 = Lector.Rows(J)("Descripcion")
							Catch ex As Exception
								Descripcion1 = ""
							End Try

							Cantidad = Val(Lector.Rows(J)("Cantidad"))
							Factor = Val(Lector.Rows(J)("Factor"))
							'Caso # 291380
							If Forma.CboListaPrecios.EditValue = 0 Then
								Try
									Precio = Lector.Rows(J)("Precio")
								Catch ex As Exception
									Precio = 0
								End Try
							Else
								Precio = Cl_FuncionesBD.GetProductoPrecio(PstrBodega, PStrTercero, Producto, Forma.CboListaPrecios.EditValue, PDatFecha, PStrDependencia)
							End If


							If Forma.CboOrigen.EditValue = 4 Then
								Try
									PDatFechaI = Lector.Rows(J)("FechaI")
								Catch ex As Exception
									PDatFechaI = Nothing
								End Try

								PintEdad = 1

							Else
								Try
									PDatFechaI = Lector.Rows(J)("FechaI")
									PDatFechaI = Lector.Rows(J)("Fecha")
								Catch ex As Exception
									PDatFechaI = Nothing
								End Try

								Try
									PintEdad = Lector.Rows(J)("Edad")
								Catch ex As Exception
									PintEdad = 0
								End Try

							End If



							PDatFechaF = Lector.Rows(J)("FechaF")
							PIntPorDescuentoUnitario = Lector.Rows(J)("Descuento")

							Dim PstrUnidad As String
							Dim PIntCantidadInv As Double
							PstrUnidad = Cl_FuncionesBD.GetProductoCampoString(Producto, "strUnidad")
							PIntCantidadInv = Cantidad

							Call Cl_FuncionesDoc.CreaDetalleDocumentos(Forma.Transaccion.TxtClave.Text, MintDocumento, Producto, PstrUnidad, Lote, "0", "0", DocRefD, PStrTercero, Cantidad, PIntCantidadInv, Precio, Serie, Serie1, "0", PintEdad, Factor, PDatFechaI, PDatFechaF, PstrBodega, DescuentoTercero, 0, PIntPorDescuentoUnitario, PStrDependencia, "0", "0", "0", "0", 0, 0, Descripcion1, True, 1, Msg)

						Catch ex As Exception
							Cl_Funciones.DesplegarError(ex)

						End Try

					Next J


				End If


			End If
			' ojo factura del grupo para unicentro
			If Pitems Then
				Call GeneraFacturaGrupo(PStrTransaccion1, MintDocumento, PBytTipo, PLocal, PStrTercero)
			End If
			Cl_FuncionesBD.ActualizaDetalleDocumento(PStrTransaccion1, MintDocumento, True, Cl_FuncionesBD.GetTransaccionCampoByte(PStrTransaccion1, "IntIvaIncluido"))
			Cl_FuncionesDoc.TotalizaDocumento(PStrTransaccion1, MintDocumento, 0, 0, 0, Forma.TxtAnoCartera.Text, Forma.TxtPeriodoCartera.Text)
			' ActualizaValorDescFin(PStrTransaccion1, MintDocumento)
			'FuncionesBD.re()
			'Dim procesoInv As New CL_FuncionesInv
			'procesoInv.KardexDocumento(Transaccion.TxtClave.Text, MintDocumento)

			Forma.TxtDocumentoF.Text = MintDocumento
			Cl_VariablesGlobales.BarraProgresoMensaje1 = " Generando Documento " & MintDocumento


			'If GintRegistrosFormato > 0 Then
			'If RegistrosDocumento(PTblDetalleDocumentos, Val(XmTransaccion.Transaccion), MintDocumento) > GintRegistrosFormato Then
			'MensajeCritico("El documento " & MintDocumento & " Esta sobrepasando las lineas del formato")
			'End If
			'End If



			If Cl_FuncionesBD.GetDocumentoCampoDouble(Forma.Transaccion.TxtClave.Text, MintDocumento, "IntTotal") > 0 Then
				'MintDocumento = Cl_FuncionesBD.IncrementaConsecutivoTransaccion(Transaccion.TxtClave.Text)
				Dim FuncionesBD As Cl_FuncionesBD = New Cl_FuncionesBD(Forma)
				Cl_FuncionesGenerales.CalculaIncentivos(PStrTransaccion1, MintDocumento)
				Cl_FuncionesDoc.TotalizaDocumento(PStrTransaccion1, MintDocumento, 0, 0, 0, Forma.TxtAnoCartera.Text, Forma.TxtPeriodoCartera.Text)
				ActualizaValorDescFin(PStrTransaccion1, MintDocumento)


				''realiza el proceso para facturacion electrónica
				LoadObjetos(DocumentoG, TransaccionG, PStrTransaccion1, MintDocumento)
				Cl_FuncionesGenerales.GrabarProcesosDocumento(DocumentoG, TransaccionG, 0, False, False, True, True, 0, TransaccionG.IntFormatoFactura, 0, PTransaccionFacturaE)
				MintDocumento = MintDocumento + 1
				If Cl_FuncionesDoc.ValidaRangoFactura1(Forma.Transaccion.TxtClave.Text, MintDocumento) Then
					Exit Sub
				End If
			Else
				Forma.FuncionesBD.EliminaDocumento(Forma.Transaccion.TxtClave.Text, MintDocumento, False)
			End If


		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	Private Sub GeneraFacturaGrupo(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PbytTipo As Byte, ByVal PLocal As String, ByVal PTercero As String)
		Dim StrSql As String
		Dim Cmd As Cl_EjecutarSQL
		Dim Lector As DataTable
		Dim MStrGrupo As String
		Dim MIntValor As Double

		StrSql = "Select TblGrupos.TipoGrupo As Grupo" & vbCrLf
		StrSql += ", Sum(TblDetalleDocumentos.IntValorTotal) As Valor" & vbCrLf
		StrSql += "FROM TblProductos INNER JOIN (TblDetalleDocumentos INNER JOIN TblDocumentos On (TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento) And (TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion) And (TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa)) On TblProductos.StrIdProducto = TblDetalleDocumentos.StrProducto" & vbCrLf
		StrSql += "INNER JOIN  TblGrupos On TblProductos.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
		StrSql += "Where TblDetalleDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrSql += "And TblDetalleDocumentos.IntTransaccion = '" & PTransaccion & "'" & vbCrLf
		StrSql += "And TblDetalleDocumentos.IntDocumento = " & PDocumento & vbCrLf
		StrSql += "And TblProductos.StrTipo = 1" & vbCrLf
		StrSql += "And TblGrupos.tipogrupo<> '0'" & vbCrLf
		StrSql += "GROUP BY TblGrupos.TipoGrupo" & vbCrLf



		Cmd = New Cl_EjecutarSQL(1)
		Lector = New DataTable
		Lector = Cmd.SelectSql(StrSql)

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			MStrGrupo = Lector.Rows(J)("Grupo")
			MIntValor = Lector.Rows(J)("Valor")
			GeneraFacturaGrupoDetalle(PTransaccion, PDocumento, PbytTipo, MStrGrupo, MIntValor, PLocal, PTercero)

		Next J

	End Sub
	Private Sub GeneraFacturaGrupoDetalle(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PBytTipo As Byte, ByVal PGrupo As String, ByVal PValorGrupo As Double, ByVal PLocal As String, ByVal PTercero As String)
		Dim StrSql As String
		Dim Cmd As Cl_EjecutarSQL
		Dim Lector As DataTable
		Dim VProducto As String
		Dim VCantidad As Double
		Dim VValor As Double
		Dim Msg As String = ""

		StrSql = "SELECT StrProducto as Producto" & vbCrLf
		StrSql += ",TblFacturaSerie.IntCantidad as Cantidad" & vbCrLf
		StrSql += "FROM TblFacturaSerie" & vbCrLf
		StrSql += "INNER JOIN  TblProductos on TblFacturaSerie.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		StrSql += "Where TblFacturaSerie.Grupo = '" & PGrupo & "'" & vbCrLf
		StrSql += "And TblFacturaSerie.Tipo = " & PBytTipo & vbCrLf
		StrSql += "And TblFacturaSerie.StrLocal = '" & PLocal & "'" & vbCrLf
		StrSql += "And TblFacturaSerie.StrTercero = '" & PTercero & "'" & vbCrLf



		Cmd = New Cl_EjecutarSQL(1)
		Lector = New DataTable
		Lector = Cmd.SelectSql(StrSql)

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			VProducto = Lector.Rows(J)("Producto")
			VCantidad = Lector.Rows(J)("Cantidad")
			VValor = Math.Round(VCantidad * PValorGrupo, 0)
			VCantidad = 1
			If VValor < 0 Then
				'VCantidad = -1
				VValor = ValorIncentivo(PLocal, VValor)

			End If

			Dim PstrUnidad As String
			Dim PIntCantidadInv As Double
			PstrUnidad = Cl_FuncionesBD.GetProductoCampoString(VProducto, "strUnidad")
			PIntCantidadInv = VCantidad


			Cl_FuncionesDoc.CreaDetalleDocumentos(PTransaccion, PDocumento, VProducto, PstrUnidad, "0", "0", "0", PLocal, "0", VCantidad, PIntCantidadInv, VValor, 0, 0, "0", "0", 1, Date.Now, Date.Now, 0, False, 0, 0, "0", "0", "0", "0", "0", 0, 0, "", True, 1, Msg)

		Next J

	End Sub
	Private Function ValorIncentivo(ByVal PLocal As String, ByVal Pvalor As Double) As Double
		Dim DiasFest1 As Integer
		Dim DiasSem1 As Integer
		Dim VIncentivo1 As Double
		Dim VDiferencia1 As Double

		Dim DiasFest2 As Integer
		Dim DiasSem2 As Integer
		Dim VIncentivo2 As Double
		Dim VDiferencia2 As Double

		Dim DiasFest3 As Integer
		Dim DiasSem3 As Integer
		Dim VIncentivo3 As Double
		Dim VDiferencia3 As Double

		Dim VvalorT As Double
		Dim VIncentivoT As Double
		Dim VDiferenciaT As Double
		Dim VDOMes As Integer = 26
		Dim VDFMes As Integer = 4


		Dim VFactorF As Double
		Dim VFactorS As Double
		Try

			Dim PintAnoAnt As Integer
			Dim PintPeriodoAnt As Integer
			PintAnoAnt = Cl_VariablesGlobales.AgnoActual
			PintPeriodoAnt = Cl_VariablesGlobales.PeriodoActual - 1
			If PintPeriodoAnt = 0 Then
				PintAnoAnt = Cl_VariablesGlobales.AgnoActual - 1
				PintPeriodoAnt = Cl_VariablesGlobales.PeriodosAno1
			End If

			VDOMes = Cl_FuncionesBD.GetCalendarioAdmCampoInteger(PintAnoAnt, PintPeriodoAnt, "IntDias")
			VDFMes = Cl_FuncionesBD.GetCalendarioAdmCampoInteger(PintAnoAnt, PintPeriodoAnt, "IntFestivos")
			VvalorT = Pvalor





			DiasFest1 = Cl_FuncionesBD.GetLocalCampoInteger(PLocal, "DiasFest1")
			DiasSem1 = Cl_FuncionesBD.GetLocalCampoInteger(PLocal, "DiasSem1")
			If VDOMes > 0 Then
				VFactorS = (VDOMes - DiasSem1) / VDOMes * 0.3
			Else
				VFactorS = 0
			End If
			If VDFMes > 0 Then
				VFactorF = (VDFMes - DiasFest1) / VDFMes * 0.7
			Else
				VFactorF = 0
			End If
			VIncentivo1 = (Pvalor * VFactorS) + (Pvalor * VFactorF)
			VIncentivo1 = Math.Round(VIncentivo1, 0)
			VDiferencia1 = Math.Abs(Math.Round(VvalorT - VIncentivo1))
			If VDiferencia1 <> 0 Then
				Cl_FuncionesBD.SetLocalCampoDouble(PLocal, "Incentivo1", VDiferencia1)

			End If


			DiasFest2 = Cl_FuncionesBD.GetLocalCampoInteger(PLocal, "DiasFest2")
			DiasSem2 = Cl_FuncionesBD.GetLocalCampoInteger(PLocal, "DiasSem2")
			If VDOMes > 0 Then
				VFactorS = (VDOMes - DiasSem2) / VDOMes * 0.3
			Else
				VFactorS = 0
			End If
			If VDFMes > 0 Then
				VFactorF = (VDFMes - DiasFest2) / VDFMes * 0.7
			Else
				VFactorF = 0
			End If
			VIncentivo2 = (Pvalor * VFactorS) + (Pvalor * VFactorF)
			VIncentivo2 = Math.Round(VIncentivo2, 0)
			VDiferencia2 = Math.Abs(Math.Round(VvalorT - VIncentivo2))
			If VDiferencia2 <> 0 Then
				Cl_FuncionesBD.SetLocalCampoDouble(PLocal, "Incentivo2", VDiferencia2)

			End If



			DiasFest3 = Cl_FuncionesBD.GetLocalCampoInteger(PLocal, "DiasFest3")
			DiasSem3 = Cl_FuncionesBD.GetLocalCampoInteger(PLocal, "DiasSem3")
			If VDOMes > 0 Then
				VFactorS = (VDOMes - DiasSem3) / VDOMes * 0.3
			Else
				VFactorS = 0
			End If
			If VDFMes > 0 Then
				VFactorF = (VDFMes - DiasFest3) / VDFMes * 0.7
			Else
				VFactorF = 0
			End If
			VIncentivo3 = (Pvalor * VFactorS) + (Pvalor * VFactorF)
			VIncentivo3 = Math.Round(VIncentivo3, 0)
			VDiferencia3 = Math.Abs(Math.Round(VvalorT - VIncentivo3))
			If VDiferencia3 <> 0 Then
				Cl_FuncionesBD.SetLocalCampoDouble(PLocal, "Incentivo3", VDiferencia3)

			End If

			VDiferenciaT = VDiferencia1 + VDiferencia2 + VDiferencia3

			VIncentivoT = Math.Round(VvalorT + VDiferenciaT)
			'VIncentivoT = VIncentivo1 + VIncentivo2 + VIncentivo3





			Return VIncentivoT
		Catch ex As Exception

		End Try

	End Function
	Private Sub GeneraFacturaManejoDetalle(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PBytTipo As Byte, ByVal PGrupo As String, ByVal PValorGrupo As Double, ByVal PLocal As String)
		Dim StrSql As String
		Dim Cmd As Cl_EjecutarSQL
		Dim Lector As DataTable
		Dim VProducto As String
		Dim VCantidad As Double
		Dim VValor As Double
		Dim Msg As String = ""


		StrSql = "SELECT StrProducto as Producto" & vbCrLf
		StrSql += ",TblFacturaSerie.IntCantidad as Cantidad" & vbCrLf
		StrSql += "FROM TblFacturaSerie" & vbCrLf
		StrSql += "INNER JOIN  TblProductos on TblFacturaSerie.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		StrSql += "Where TblFacturaSerie.Grupo = '" & PGrupo & "'" & vbCrLf
		StrSql += "And TblFacturaSerie.Tipo = " & PBytTipo & vbCrLf
		StrSql += "And TblFacturaSerie.StrLocal = '" & PLocal & "'" & vbCrLf
		StrSql += "And TblProductos.StrTipo = 3" & vbCrLf




		Cmd = New Cl_EjecutarSQL(1)
		Lector = New DataTable
		Lector = Cmd.SelectSql(StrSql)

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			VProducto = Lector.Rows(J)("Producto")
			VCantidad = Lector.Rows(J)("Cantidad")
			VValor = Math.Round(VCantidad * PValorGrupo, 0)
			VCantidad = 1
			If VValor < 0 Then
				'VCantidad = -1
				VValor = ValorIncentivo(PLocal, VValor)

			End If

			Dim PstrUnidad As String
			Dim PIntCantidadInv As Double
			PstrUnidad = Cl_FuncionesBD.GetProductoCampoString(VProducto, "strUnidad")
			PIntCantidadInv = VCantidad

			Cl_FuncionesDoc.CreaDetalleDocumentos(PTransaccion, PDocumento, VProducto, PstrUnidad, "0", "0", "0", 0, 0, VCantidad, PIntCantidadInv, VValor, 0, 0, "0", "0", 1, Date.Now, Date.Now, 0, False, 0, 0, "0", "0", "0", "0", "0", 0, 0, "", True, 1, Msg)

		Next J

	End Sub
	Public Sub GeneraFacturaManejo(ByVal PTransaccion As String, ByVal PbytTipo As Byte)
		Dim StrSql As String
		Dim Cmd As Cl_EjecutarSQL
		Dim Lector As DataTable
		Dim MStrGrupo As String
		Dim MIntValor As Double
		Dim Documento As Long
		Dim Local As String

		Try



			StrSql = "SELECT "
			StrSql += "TblDocumentos.IntDocumento as Documento" & vbCrLf
			StrSql += ",TblDocumentos.StrLocal as Local" & vbCrLf
			StrSql += ",TblGrupos.TipoGrupo as Grupo" & vbCrLf
			'StrSql += ",TblProductos.StrGrupo as Grupo" & vbCrLf
			StrSql += ",Sum(TblDetalleDocumentos.IntValorTotal) AS Valor" & vbCrLf
			'StrSql += "FROM TblProductos INNER JOIN (TblDetalleDocumentos INNER JOIN TblDocumentos ON (TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento) AND (TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion) AND (TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa)) ON TblProductos.StrIdProducto = TblDetalleDocumentos.StrProducto" & vbCrLf
			StrSql += "FROM TblDocumentos" & vbCrLf
			StrSql += "INNER JOIN TblDetalleDocumentos ON TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa and TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion and TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento" & vbCrLf
			StrSql += "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
			StrSql += "INNER JOIN TblGrupos ON TblProductos.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
			StrSql += "Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			StrSql += "And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			StrSql += "And TblDocumentos.IntTransaccion = '" & PTransaccion & "'" & vbCrLf
			'StrSql += "And TblDetalleDocumentos.IntDocumento = " & PDocumento & vbCrLf
			StrSql += "And TblProductos.StrTipo = 1" & vbCrLf
			StrSql += "And TblProductos.StrGrupo <> '0'" & vbCrLf
			StrSql += "GROUP BY TblDocumentos.IntDocumento,TblDocumentos.StrLocal,TblGrupos.TipoGrupo" & vbCrLf
			StrSql += "ORDER BY TblDocumentos.IntDocumento,TblDocumentos.StrLocal,TblGrupos.TipoGrupo" & vbCrLf
			'StrSql += "ORDER BY TblDocumentos.IntDocumento,TblDocumentos.IntDocRef,TblProductos.StrGrupo" & vbCrLf
			Cmd = New Cl_EjecutarSQL(1)
			Lector = New DataTable
			Lector = Cmd.SelectSql(StrSql)

			Dim J As Integer
			J = 0

			For J = 0 To Lector.Rows.Count - 1
				MStrGrupo = Lector.Rows(J)("Grupo")
				MIntValor = Lector.Rows(J)("Valor")

				Documento = Lector.Rows(J)("Documento")
				MIntValor = Cl_FuncionesBD.GetCarteraTipo(PTransaccion, Documento, MStrGrupo) * 0.1
				Local = Lector.Rows(J)("Local")
				'If DocRef = "281" Then
				' GeneraFacturaGrupoDetalle(PTransaccion, Documento, PbytTipo, MStrGrupo, MIntValor, DocRef)
				'End If

				If MIntValor <> 0 Then
					GeneraFacturaManejoDetalle(PTransaccion, Documento, PbytTipo, MStrGrupo, MIntValor, Local)
					Cl_FuncionesDoc.TotalizaDocumento(PTransaccion, Documento, 0, 0, 1, Forma.TxtAnoCartera.Text, Forma.TxtPeriodoCartera.Text)
					'Dim procesoInv As New CL_FuncionesInv()
					'procesoInv.KardexDocumento(PTransaccion, Documento, Date.Now.Date)
				End If


			Next J
		Catch ex As Exception

		End Try

	End Sub
	Public Sub Eliminar()
		Dim Strsql As String
		Dim StrTransaccion As String
		Dim IntDocumento As Long

		Strsql = "Select IntTransaccion as Transaccion" & vbCrLf
		Strsql += ",IntDocumento as Documento" & vbCrLf
		Strsql += "From TblDocumentos" & vbCrLf
		Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And IntTransaccion = '" & Forma.Transaccion.TxtClave.Text & "'" & vbCrLf
		Strsql += "And IntDocumento  >= " & Forma.TxtDocumentoI.Text & vbCrLf
		Strsql += "And IntDocumento  <= " & Forma.TxtDocumentoF.Text & vbCrLf


		Dim Cmd As Cl_EjecutarSQL
		Dim Lector As DataTable
		Cmd = New Cl_EjecutarSQL(1)
		Lector = New DataTable
		Lector = Cmd.SelectSql(Strsql)

		Dim J As Integer
		J = 0
		Try



			Cl_Funciones.IniciarBarrarProgreso("... Eliminando Documentos ...", True, False)

			For J = 0 To Lector.Rows.Count - 1
				Try


					Cl_VariablesGlobales.BarraProgresoMensaje1 = " Eliminando Documento " & IntDocumento

					StrTransaccion = Lector.Rows(J)("Transaccion")
					IntDocumento = Lector.Rows(J)("Documento")
					If Cl_FuncionesBD.ValidaModificarDocumento(StrTransaccion, IntDocumento) Then
						If Forma.FuncionesBD.EliminaDocumento(StrTransaccion, IntDocumento, False) Then

						End If
					Else
						Dim strmensaje As String
						Cl_Funciones.PararBarraProgreso()
						strmensaje = "No se pudo eliminar el documento " & IntDocumento & ", este se encuentra sincronizado en la plataforma de facturación electrónica. " & vbCrLf
						strmensaje += "Se suspenderá el proceso de eliminar los documentos"
						Cl_FuncionesForms.MensajeCritico(strmensaje)
						Exit Sub
					End If


				Catch ex As Exception

				End Try


			Next J
		Catch ex As Exception

		End Try
		Cl_Funciones.PararBarraProgreso()


	End Sub
	''' <summary>
	''' Calcula los Intereses de la Cartera
	''' </summary>
	''' <param name="PintAno">Año</param>
	''' <param name="PintPeriodo">Periodo</param>
	''' <param name="Pfecha1">Fecha</param>
	''' <param name="PintDiasGracia">Días de Gracia</param>
	''' <remarks></remarks>
	Public Sub CalculaInteresesCartera(ByVal PintAno As Integer, ByVal PintPeriodo As Integer, ByVal Pfecha1 As Date, ByVal PintDiasGracia As Integer, ByVal PSepararIntereses As Integer)
		Dim Strsql As String
		Dim producto As String
		Dim i = 0
		'Dim Proceso As New CL_FuncionesAdmin(Me)
		Try
			For i = 0 To PSepararIntereses
				If i = 0 Then
					producto = "TblGrupos.Producto"
				Else
					producto = "TblGrupos.StrProducto2"
				End If


				If Cl_FuncionesBD.RegistrosTabla("TblNovedadesDocumentos") > 0 Then
					If i = 0 Then
						If MsgBox("Existen Novedades Pendientes, desea Eliminarlas?", vbYesNo + vbQuestion + vbDefaultButton2) = vbYes Then
							Strsql = "delete From TblNovedadesDocumentos" & vbCrLf
							Strsql += "Where IntOrigen=1" & vbCrLf
							Strsql += "OR IntOrigen=11" & vbCrLf
							Cl_Funciones.EjecutaInstruccion(Strsql, 1)
						End If
					End If
				End If

				'Proceso.GenerarCartera(Cl_FuncionesBD.GetCalendarioFechaFinal(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual), Date.Now.Date, "0", Cl_VariablesGlobales.EmpresaActual, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 0, 0, 0)
				Cl_Funciones.IniciarBarrarProgreso("... Generando Intereses Cartera...", True, False)

				Strsql = "Select TblGrupos.StrIdGrupo As Grupo" & vbCrLf
				Strsql += ", " & producto & " as Producto" & vbCrLf
				Strsql += "FROM QryCartera as TBLCARTERA" & vbCrLf
				Strsql += "inner JOIN TBLGRUPOS ON tblcartera.strGrupo = tblGrupos.StrIdGrupo" & vbCrLf
				Strsql += "inner JOIN TblDocumentos ON tblcartera.IntEmpresa = TblDocumentos.IntEmpresa And tblcartera.Inttransaccion = TblDocumentos.Inttransaccion And tblcartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
				Strsql += "WHERE TblCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				Strsql += "And TblCartera.INTANO = " & PintAno & vbCrLf
				Strsql += "And TblCartera.INTPERIODO = " & PintPeriodo & vbCrLf
				Strsql += "And TblCartera.inttransaccion = '" & Forma.Transaccion.TxtClave.Text & "'" & vbCrLf
				Strsql += "and IntCuota in('1','3')" & vbCrLf
				Strsql += "and TblDocumentos.IntTipoDoc=" & CInt(Forma.TxtTipo.Text) & vbCrLf
				Strsql += "And TblDocumentos.StrLocal <> '0'" & vbCrLf
				Strsql += "And ( " & producto & " is null " & vbCrLf
				Strsql += "or " & producto & " not in (Select StrIdProducto From TblProductos))" & vbCrLf
				Strsql += "Group by TblGrupos.StrIdGrupo, " & producto & vbCrLf
				Dim Msg As String

				Msg = "Los Siguientes Grupos no Tienen Configurado el Producto para el manejo de los intereses" & vbCrLf
				Msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
				If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, Msg) = False Then
					Exit Sub
				End If


				Strsql = "insert into tblnovedadesDocumentos(Tipo,IntEmpresa,Strtercero,StrDoc,StrDocumentoRef,StrProducto,IntSubTotal,IntIva,StrSerie,IntBase,DatFecha,DatFechaI,DatFechaF,IntOrigen)" & vbCrLf
				Strsql += "select " & CInt(Forma.TxtTipo.Text) & vbCrLf
				Strsql += ",TblCartera.IntEmpresa" & vbCrLf
				Strsql += ",TblDocumentos.StrTercero" & vbCrLf
				Strsql += ",TblDocumentos.StrLocal" & vbCrLf
				Strsql += ",TblCartera.IntDocumento" & vbCrLf
				Strsql += "," & producto & vbCrLf
				If PSepararIntereses = 0 Then '735039 - Se agrega esto para cuando no tiene separa intereses genere correctamente
					Strsql += ",TblDocumentos.IntSubTotal" & vbCrLf
					Strsql += ",TblDocumentos.IntIva" & vbCrLf
				Else
					Strsql += ",case when TblCartera.IntSaldoI = 0 then 0 else TblCartera.IntSaldoI / (1 + (case when TblGrupos.StrProducto2 <> '0' then " & Cl_VariablesGlobales.TarIvaTarifa & " else 0 end)) End As IntSubTotal" & vbCrLf
					Strsql += ",case when TblCartera.IntSaldoI = 0 then 0 else TblCartera.IntSaldoI / (1 + (case when TblGrupos.StrProducto2 <> '0' then " & Cl_VariablesGlobales.TarIvaTarifa & " else 0 end)) * ((case when TblGrupos.StrProducto2 <> '0' then " & Cl_VariablesGlobales.TarIvaTarifa & " else 0 end)) End As IntValorIva" & vbCrLf
				End If

				If Forma.PInteresPago Then
					Strsql += ",TblCartera.IntCuota" & vbCrLf
				Else
					Strsql += ",ROW_NUMBER() OVER(PARTITION BY tblcartera.IntEmpresa,tblcartera.Inttransaccion,tblcartera.IntDocumento ORDER BY " & producto & " DESC) As Row" & vbCrLf
				End If
				If PSepararIntereses = 0 Then
					Strsql += ",SUM(TblCartera.IntSaldoI) As Valor" & vbCrLf
				Else
					'Se busca la tarifa del producto del documento original
					Dim tarifa_iva As String = "(select TblIvas.intValor FROM TblIvas INNER JOIN TblProductos ON TblIvas.IntIdIva = TblProductos.IntIva WHERE TblProductos.StrIdProducto = TblDetalleDocumentos.StrProducto)"
					Strsql += ",CASE " & vbCrLf
					Strsql += "WHEN SUM(TblCartera.IntSaldoI) = 0 THEN 0 " & vbCrLf
					If i = 0 Then
						Strsql += "ELSE (TblCartera.IntSaldoI) / (1 + (case when TblGrupos.StrProducto2 <> '0' then " & Cl_VariablesGlobales.TarIvaTarifa & " else 0 end))" & vbCrLf
					Else
						Strsql += "ELSE (TblCartera.IntSaldoI / (1 + (case when TblGrupos.StrProducto2 <> '0' then " & Cl_VariablesGlobales.TarIvaTarifa & " else 0 end)) * ((case when TblGrupos.StrProducto2 <> '0' then " & Cl_VariablesGlobales.TarIvaTarifa & " else 0 end)))" & vbCrLf
					End If
					Strsql += "End As valor " & vbCrLf

				End If
				Strsql += ",MIN(TblDocumentos.DatFecha)" & vbCrLf
				Strsql += ",MIN(TblCartera.DatVencimiento) + " & PintDiasGracia & vbCrLf
				Strsql += ",'" & Forma.DatFecha.Text & "'" & vbCrLf
				If i = 0 Then
					Strsql += ",1" & vbCrLf
				Else
					Strsql += ",11" & vbCrLf
				End If
				Strsql += "FROM QryCartera as TBLCARTERA" & vbCrLf
				Strsql += "inner JOIN TBLGRUPOS ON tblcartera.strGrupo = tblGrupos.StrIdGrupo" & vbCrLf
				Strsql += "inner JOIN TblDocumentos ON tblcartera.IntEmpresa = TblDocumentos.IntEmpresa and tblcartera.Inttransaccion = TblDocumentos.Inttransaccion and tblcartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf

				'730963 - Se ajusta para que haga la seperacion de intereses de productos que sean tipo capital
				If PSepararIntereses > 0 Then
					Strsql += "INNER JOIN TblDetalleDocumentos ON tblcartera.IntEmpresa = TblDetalleDocumentos.IntEmpresa And tblcartera.IntTransaccion = TblDetalleDocumentos.IntTransaccion  And tblcartera.IntDocumento = TblDetalleDocumentos.IntDocumento" & vbCrLf
					Strsql += "INNER JOIN TblProductos On TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
				End If

				Strsql += "WHERE TblCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				Strsql += "AND TblCartera.INTANO = " & PintAno & vbCrLf
				'se realiza el llamado del formulario desde pagos
				If Forma.PInteresPago Then
					Strsql += "AND TblDocumentos.StrTercero = '" & Forma.TblTercero.TxtClave.Text & "'" & vbCrLf
				End If
				Strsql += "AND TblCartera.INTPERIODO = " & PintPeriodo & vbCrLf
				Strsql += "and TblCartera.inttransaccion = '" & Forma.Transaccion.TxtClave.Text & "'" & vbCrLf
				'Strsql += "and IntCuota in('1','3')" & vbCrLf
				If Forma.PInteresPago = False Then
					Strsql += "and IntCuota not in('2')" & vbCrLf
				End If
				Strsql += "and TblDocumentos.IntTipoDoc=" & CInt(Forma.TxtTipo.Text) & vbCrLf

				'se quita el local caso 245459
				'Strsql += "And TblDocumentos.StrLocal <> '0'" & vbCrLf
				Strsql += "And " & producto & " <> '0'" & vbCrLf

				If PSepararIntereses > 0 Then
					Strsql += "and TblProductos.StrTipo = 1" & vbCrLf
				End If

				Strsql += "Group by TblCartera.IntEmpresa, TblDocumentos.StrTercero,TblCartera.IntTransaccion,TblDocumentos.StrLocal,TblCartera.IntDocumento" & vbCrLf
				If PSepararIntereses = 0 Then
					Strsql += ", TblDocumentos.IntSubTotal, TblDocumentos.IntIva" & vbCrLf
				Else
					Strsql += ",TblGrupos.StrProducto2, TblCartera.IntSaldoI" & vbCrLf
				End If
				'Strsql += ",TblGrupos.Producto" & vbCrLf
				Strsql += ",TblGrupos.TipoGrupo," & producto & vbCrLf
				If Forma.PInteresPago Then
					Strsql += ",TblCartera.IntCuota" & vbCrLf
				End If

				Cl_Funciones.EjecutaInstruccion(Strsql, 1)
			Next
			Cl_Funciones.PararBarraProgreso()

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try


	End Sub
	''' <summary>
	''' Calcula los Intereses de Cartera de Pagos
	''' </summary>
	''' <param name="PintAno">Año</param>
	''' <param name="PintPeriodo">Periodo</param>
	''' <param name="Pfecha">Fecha</param>
	''' <param name="PintDiasGracia">Días de Gracia</param>
	''' <remarks></remarks>
	Public Sub CalculaInteresesCarteraPagos(ByVal PintAno As Integer, ByVal PintPeriodo As Integer, ByVal Pfecha As Date, ByVal PintDiasGracia As Integer, ByVal SeperarIntereses As Integer)
		Dim Strsql As String
		Dim Fecha As Date

		Dim AnoAnt As Integer
		Dim PeriodoAnt As Integer
		AnoAnt = PintAno
		PeriodoAnt = PintPeriodo - 1
		If PeriodoAnt = 0 Then
			AnoAnt = PintAno - 1
			PeriodoAnt = Cl_VariablesGlobales.PeriodosAno1
		End If
		Fecha = Cl_VariablesGlobales.FechaInicial
		Fecha = Cl_FuncionesBD.GetCalendarioAdmCampoDate(AnoAnt, PeriodoAnt, "DatFechaInicial")

		Cl_Funciones.IniciarBarrarProgreso("... Generando Intereses Pagos...", True, False)

		'Consulta todos los pagos elaborados en el periodo anterior
		Strsql = "Select TblDetallePagos.IntEmpresa" & vbCrLf
		Strsql += ",TblDetallePagos.IntTransaccion" & vbCrLf
		Strsql += ",TblDetallePagos.IntDocumento" & vbCrLf
		Strsql += ",TblDetallePagos.IntCuota" & vbCrLf
		Strsql += ",TblDetallePagos.StrGrupo" & vbCrLf
		If SeperarIntereses = 0 Then '730963 - Se agrega validacion para tener los valores necesarios de la separacion de intereses.
			Strsql += ",(TblDetallePagos.intPago*TblTransacciones.IntAccion) As IntBase" & vbCrLf
		Else

			Strsql += ",(TblDetallePagos.intPago*TblTransacciones.IntAccion) / (1 + (case when TblGrupos.StrProducto2 <> '0' then " & Cl_VariablesGlobales.TarIvaTarifa & " else 0 end)) As IntBase" & vbCrLf
			Strsql += ",(TblDetallePagos.intPago*TblTransacciones.IntAccion) / (1 + (case when TblGrupos.StrProducto2 <> '0' then " & Cl_VariablesGlobales.TarIvaTarifa & " else 0 end)) * (case when TblGrupos.StrProducto2 <> '0' then " & Cl_VariablesGlobales.TarIvaTarifa & " else 0 end) As IntIva" & vbCrLf
		End If

		Strsql += ",TblDocumentos.StrTercero" & vbCrLf
		Strsql += ",TblDocumentos.DatFecha As DatFechaD" & vbCrLf
		Strsql += ",(TblDocPagos.DatFechaPago) As DatFecha" & vbCrLf
		Strsql += ",TblDocumentos.DatVencimiento + " & PintDiasGracia & " As DatVencimiento" & vbCrLf
		Strsql += ",(TblTransacciones.StrPrefijo) As StrPrefijo" & vbCrLf
		Strsql += ",TblDetallePagos.IntDocRef" & vbCrLf
		Strsql += "FROM TblDetallePagos " & vbCrLf
		Strsql += "INNER JOIN TblDocPagos On TblDocPagos.IntRecibo = TblDetallePagos.IntRecibo And TblDocPagos.IntTipoRecibo = TblDetallePagos.IntTipoRecibo And TblDocPagos.IntEmpresa = TblDetallePagos.IntEmpresa" & vbCrLf
		Strsql += "INNER JOIN TblTransacciones On TblTransacciones.IntidTransaccion = TblDocPagos.IntTipoRecibo And TblTransacciones.IntEmpresa = TblDocPagos.IntEmpresa" & vbCrLf
		Strsql += "INNER JOIN TblDocumentos On TblDocumentos.IntDocumento = TblDetallePagos.IntDocumento And TblDocumentos.IntTransaccion = TblDetallePagos.IntTransaccion And TblDocumentos.IntEmpresa = TblDetallePagos.IntEmpresa" & vbCrLf
		Strsql += "INNER JOIN TblConceptosPago On TblConceptosPago.StrIdConceptoPago = TblDetallePagos.StrConcepto" & vbCrLf
		If SeperarIntereses > 0 Then
			'Strsql += "INNER JOIN TblDetalleDocumentos ON TblDetallePagos.IntEmpresa = TblDetalleDocumentos.IntEmpresa And TblDetallePagos.IntTransaccion = TblDetalleDocumentos.IntTransaccion  And TblDetallePagos.IntDocumento = TblDetalleDocumentos.IntDocumento" & vbCrLf
			'Strsql += "INNER JOIN TblProductos On TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
			Strsql += "inner JOIN TBLGRUPOS ON TblDetallePagos.strGrupo = tblGrupos.StrIdGrupo" & vbCrLf
		End If
		Strsql += "WHERE TblDocPagos.IntAno = " & AnoAnt & vbCrLf
		Strsql += "And TblDocPagos.IntPeriodo = " & PeriodoAnt & vbCrLf
		Strsql += "And TblDocPagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		'Strsql += "And TblDocPagos.DatFecha <= '" & Pfecha & "'" & vbCrLf
		'Strsql += "AND TblDetallePagos.intEdadDoc > 0" & vbCrLf
		Strsql += "AND TblConceptosPago.intcartera =1" & vbCrLf
		Strsql += "AND TblDetallePagos.inttransaccion <> '0'" & vbCrLf
		'Strsql += "and TblDetallePagos.IntCuota in('1','3')" & vbCrLf
		Strsql += "and TblDetallePagos.IntCuota not in('2')" & vbCrLf
		'Solo para productos que son tipo Capital
		'If SeperarIntereses > 0
		'	Strsql += "And TblProductos.StrTipo = 1" & vbCrLf
		'End If


		Call Cl_FuncionesBD.ActualizaConsulta("QryPagosDocumento" & Cl_VariablesGlobales.Usuario.Usuario, Strsql)
		'Exit Sub

		Dim producto As String
		Dim i = 0

		For i = 0 To SeperarIntereses
			If i = 0 Then
				producto = ",TblGrupos.Producto"
			Else
				producto = ",TblGrupos.StrProducto2"
			End If

			'Inserta todos los pagos mayores a la fecha de vencimiento
			Strsql = "insert into TblNovedadesDocumentos(Tipo,IntEmpresa,Strtercero,StrDoc,StrDocumentoRef,StrProducto,StrSerie,StrSerie1,IntBase,DatFecha,DatFechaI,DatFechaF,IntOrigen)" & vbCrLf
			Strsql += "select " & CInt(Forma.TxtTipo.Text) & vbCrLf
			Strsql += ",QryPagosDocumento.IntEmpresa" & vbCrLf
			Strsql += ",QryPagosDocumento.StrTercero" & vbCrLf
			'Strsql += ",QryPagosDocumento.intdocref" & vbCrLf
			Strsql += ",TblDocumentos.StrLocal" & vbCrLf
			Strsql += ",QryPagosDocumento.IntDocumento" & vbCrLf
			Strsql += producto & vbCrLf
			'770457 - Se agrega validacion para que los pagos que generen intereses no se sumen si no que sea individualmente siempre y cuando tenga separar intereses
			If SeperarIntereses = 0	
				Strsql += ",1" & vbCrLf
			Else
				If i = 0
					Strsql += ",ROW_NUMBER() OVER(ORDER BY QryPagosDocumento.DatFecha ASC)" & vbCrLf
				Else
					Strsql += ",1" & vbCrLf
				End If
				
			End If
			
			Strsql += ",1" & vbCrLf
			If i = 0 Then
				If SeperarIntereses = 0
					 Strsql += ",Sum(QryPagosDocumento.IntBase)" & vbCrLf
				End If
			Else
				Strsql += ",Sum(QryPagosDocumento.IntIva)" & vbCrLf
			End If

			If SeperarIntereses = 1	And i = 0
				Strsql += ",QryPagosDocumento.IntBase" & vbCrLf
				Strsql += ",QryPagosDocumento.DatFechaD" & vbCrLf
				Strsql += ",QryPagosDocumento.DatVencimiento" & vbCrLf
				Strsql += ",QryPagosDocumento.DatFecha" & vbCrLf
			Else
				Strsql += ",Min(QryPagosDocumento.DatFechaD)" & vbCrLf
				Strsql += ",Min(QryPagosDocumento.DatVencimiento)" & vbCrLf
				Strsql += ",Min(QryPagosDocumento.DatFecha)" & vbCrLf
			End If

			
			Strsql += ",1" & vbCrLf
			Strsql += "FROM qryPAgosDocumento" & Cl_VariablesGlobales.Usuario.Usuario & " As QryPagosDocumento" & vbCrLf
			Strsql += "inner JOIN TBLGRUPOS ON QryPagosDocumento.strGrupo = tblGrupos.StrIdGrupo" & vbCrLf
			Strsql += "inner JOIN TblDocumentos ON QryPagosDocumento.IntEmpresa = TblDocumentos.IntEmpresa And QryPagosDocumento.IntTransaccion = TblDocumentos.IntTransaccion  And QryPagosDocumento.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
			Strsql += "WHERE QryPagosDocumento.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "and QryPagosDocumento.inttransaccion = '" & Forma.Transaccion.TxtClave.Text & "'" & vbCrLf
			Strsql += "and QryPagosDocumento.DatFecha > qryPAgosDocumento.DatVencimiento " & vbCrLf
			Strsql += "and QryPAgosDocumento.DatVencimiento > '" & Fecha & "'" & vbCrLf
			Strsql += "and TblDocumentos.IntTipoDoc=" & CInt(Forma.TxtTipo.Text) & vbCrLf
			If SeperarIntereses > 0 Then '735039 - Se agrega para que solo cargue intereses de grupos que tengan producto y producto2 diferente de 0
				Strsql += "And " & producto.Replace(",", "") & " <> '0'" & vbCrLf
			End If
			Strsql += "Group by QryPagosDocumento.IntEmpresa"
			Strsql += ",QryPagosDocumento.IntTransaccion"
			Strsql += ",QryPagosDocumento.StrTercero"
			'Strsql += ",QryPagosDocumento.intdocref"
			Strsql += ",TblDocumentos.StrLocal"
			Strsql += ",QryPagosDocumento.IntDocumento"
			If SeperarIntereses = 1	And i = 0
				Strsql += ",QryPagosDocumento.IntBase"
				Strsql += ",QryPagosDocumento.DatFechaD" 
				Strsql += ",QryPagosDocumento.DatVencimiento"
				Strsql += ",QryPagosDocumento.DatFecha"
			End If
			Strsql += producto & vbCrLf


			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			'Inserta todos los pagos menores a la fecha de vencimiento
			Strsql = "insert into TblNovedadesDocumentos(Tipo,IntEmpresa,Strtercero,StrDoc,StrDocumentoRef,StrProducto,StrSerie,StrSerie1,IntBase,DatFecha,DatFechaI,DatFechaF,IntOrigen)" & vbCrLf
			Strsql += "select " & CInt(Forma.TxtTipo.Text) & vbCrLf
			Strsql += ",QryPagosDocumento.IntEmpresa" & vbCrLf
			Strsql += ",QryPagosDocumento.StrTercero" & vbCrLf
			'Strsql += ",QryPagosDocumento.intdocref" & vbCrLf
			Strsql += ",TblDocumentos.StrLocal" & vbCrLf
			Strsql += ",QryPagosDocumento.IntDocumento" & vbCrLf
			Strsql += producto & vbCrLf
			Strsql += ",ROW_NUMBER() Over (partition by  QryPagosDocumento.IntEmpresa " & vbCrLf
			Strsql += ",QryPagosDocumento.StrTercero" & vbCrLf
			Strsql += ",TblDocumentos.StrLocal" & vbCrLf
			Strsql += ",QryPagosDocumento.IntDocumento" & vbCrLf
			Strsql += producto & vbCrLf
			Strsql += "Order by  QryPagosDocumento.IntEmpresa" & vbCrLf
			Strsql += ") reg" & vbCrLf
			Strsql += ",1" & vbCrLf
			If i = 0 Then
				Strsql += ",(QryPagosDocumento.IntBase)" & vbCrLf
			Else
				Strsql += ",(QryPagosDocumento.IntIva)" & vbCrLf
			End If
			Strsql += ",(QryPagosDocumento.DatFechaD)" & vbCrLf
			'Strsql += ",Min(DatVencimiento)" & vbCrLf
			Strsql += ",'" & Fecha & "'" & vbCrLf
			Strsql += ",QryPagosDocumento.DatFecha" & vbCrLf
			Strsql += ",1" & vbCrLf

			Strsql += "FROM qryPAgosDocumento" & Cl_VariablesGlobales.Usuario.Usuario & " As qryPAgosDocumento" & vbCrLf
			Strsql += "inner JOIN TBLGRUPOS ON QryPagosDocumento.strGrupo = tblGrupos.StrIdGrupo" & vbCrLf
			Strsql += "inner JOIN TblDocumentos ON QryPagosDocumento.IntEmpresa = TblDocumentos.IntEmpresa And QryPagosDocumento.IntTransaccion = TblDocumentos.IntTransaccion  And QryPagosDocumento.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
			Strsql += "WHERE QryPagosDocumento.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "and QryPagosDocumento.IntTransaccion = '" & Forma.Transaccion.TxtClave.Text & "'" & vbCrLf
			Strsql += "and QryPagosDocumento.DatFecha > qryPAgosDocumento.DatVencimiento " & vbCrLf
			Strsql += "and QryPAgosDocumento.DatVencimiento <= '" & Fecha & "'" & vbCrLf
			Strsql += "and TblDocumentos.IntTipoDoc=" & CInt(Forma.TxtTipo.Text) & vbCrLf
			If SeperarIntereses > 0 Then
				Strsql += "And " & producto.Replace(",", "") & " <> '0'" & vbCrLf
			End If

			Cl_Funciones.EjecutaInstruccion(Strsql, 1)


		Next



		Cl_Funciones.PararBarraProgreso()

	End Sub
	''' <summary>
	''' Finaliza la liquidación de los intereses
	''' </summary>
	''' <param name="PintAno">Año</param>
	''' <param name="PintPeriodo">Periodo</param>
	''' <remarks></remarks>
	Public Sub FinalizaLiquidacionIntereses(ByVal PintAno As Integer, ByVal PintPeriodo As Integer, ByVal PSepararIntereses As Integer)
		Dim StrSql As String
		Dim Tasa As Double
		Dim Origen As String = 0
		Dim i As Integer = 0
		Tasa = Cl_FuncionesBD.GetCalendarioTasa(PintAno, PintPeriodo)
		If Tasa = 0 Then
			Cl_FuncionesForms.MensajeAdvertencia("Tasa de interes no definida para el periodo")

		End If

		Cl_Funciones.IniciarBarrarProgreso("... Actualizando ...", True, False)

		For i = 0 To PSepararIntereses
			If i = 0 Then
				Origen = 1
			Else
				Origen = 11
			End If

			StrSql = " Delete From tblnovedadesDocumentos"
			StrSql = StrSql & " Where StrDoc in(Select StrIdLocal From TblLocales Where BloqueaIntereses = 1)"
			StrSql = StrSql & " And IntOrigen= " & Origen
			Cl_Funciones.EjecutaInstruccion(StrSql, 1)


			StrSql = "Update tblnovedadesDocumentos" & vbCrLf
			StrSql += "set IntEdad = cast(DatFechaF - DatFechaI as real)" & vbCrLf
			StrSql += ",IntCantidad = 1" & vbCrLf
			StrSql += "Where IntOrigen= " & Origen & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSql, 1)

			If Forma.PInteresPago = False Then
				StrSql = "Update tblnovedadesDocumentos" & vbCrLf
				StrSql += "set IntEdad = 30" & vbCrLf
				If Cl_FuncionesBD.GetEmpresaCampoByte("intInteresesXFraccion") = 1 Then
					StrSql = StrSql & " Where IntEdad > 30"
					StrSql += " And IntOrigen= " & Origen & vbCrLf
				Else
					StrSql += " Where IntEdad > 0 " & vbCrLf
					StrSql += " And IntOrigen= " & Origen & vbCrLf
				End If

				Cl_Funciones.EjecutaInstruccion(StrSql, 1)
			End If

			StrSql = " Update tblnovedadesDocumentos"
			StrSql = StrSql & " set IntValorUnitario = round((IntBase * " & Tasa & " / 30) * intedad,0) "
			StrSql += "Where IntOrigen= " & Origen & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSql, 1)
		Next

		If PSepararIntereses = 1 Then
			StrSql = " Update tblnovedadesDocumentos"
			StrSql += " set IntOrigen = 1"
			StrSql += "Where IntOrigen=11" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(StrSql, 1)
		End If

		StrSql = " Delete From tblnovedadesDocumentos" & vbCrLf
		StrSql += "Where IntValorUnitario <= 0" & vbCrLf
		StrSql += "Or IntEdad <= 0" & vbCrLf
		StrSql += " And IntOrigen= 1" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(StrSql, 1)
		Cl_Funciones.PararBarraProgreso()
	End Sub
	''' <summary>
	''' Actualiza el valor del descuento financiero.
	''' </summary>
	''' <param name="PStrTransaccion">Transacción</param>
	''' <param name="MintDocumento">Documento</param>
	''' <remarks></remarks>
	Private Sub ActualizaValorDescFin(ByVal PStrTransaccion As String, ByVal MintDocumento As Long)

		Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
		Dim Lector As DataTable = New DataTable

		'consulta la tabla del decuento financiero
		Lector = Cmd.SelectSql(Cl_FuncionesBD.GetTblDescuentoFin(PStrTransaccion, MintDocumento))

		'se valida si hay registros para enviar al proceso donde se calcula el descuento financiero
		If Lector.Rows.Count > 0 Then
			Cl_FuncionesDoc.ActualizaDescuentoFinanciero(PStrTransaccion, MintDocumento, Lector)

		End If
	End Sub
	''' <summary>
	''' Carga los objetos de documento y transaccion
	''' </summary>
	''' <param name="DocumentoG">objeto documento</param>
	''' <param name="TransaccionG">Objeto transaccion</param>
	''' <param name="PcodTransaccion">codigo transaccion</param>
	''' <param name="PDocumento">Numero de documento</param>
	Public Sub LoadObjetos(ByRef DocumentoG As TblDocumentos, ByRef TransaccionG As TblTransacciones, ByVal PcodTransaccion As String, PDocumento As Integer)
		Try
			LoadTransaccion(TransaccionG, PcodTransaccion)

			'obtiene la informaciónl documento
			Dim documento As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentos", PcodTransaccion, PDocumento)

			'convierte el DataTable al objeto
			DocumentoG = documento.DataTableToList(Of TblDocumentos)().FirstOrDefault()
		Catch ex As Exception

		End Try

	End Sub

	Public Sub LoadTransaccion(ByRef TransaccionG As TblTransacciones, ByVal PcodTransaccion As String)
		Try
			'obtiene la información de la transacción
			Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", PcodTransaccion)

			'convierte el DataTable al objeto
			TransaccionG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()
		Catch ex As Exception

		End Try
	End Sub
	''' <summary>
	''' inserta en el tabla documentos anexos el archivo que se tiene configurado en el formulario
	''' </summary>
	''' <param name="PTransaccion">codigo de la transaccion</param>
	''' <param name="PDocumento">numero del documento</param>
	Public Sub CrearAnexos(ByVal PTransaccion As String, ByVal PDocumento As Long)
		Dim StrSql As String
		StrSql = " Insert into TblDocumentosAnexos   ( IntEmpresa, IntTransaccion,  IntDocumento  ,StrArchivo ) " & vbCrLf
		StrSql += "select   " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrSql += ",'" & PTransaccion & "'" & vbCrLf
		StrSql += " , " & PDocumento & vbCrLf
		StrSql += " ,'" & Forma.HgiArchivo.TxtArchivo.Text & "'" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(StrSql, 1)
	End Sub

	Public Sub ReasignarInsentivo()
		Dim StrSql As String
		Dim i As Integer
		Dim DocIni As Integer
		Dim DocFin As Integer
		Try
			DocIni = Forma.TxtDocumentoI.Text
			DocFin = Forma.TxtDocumentoF.Text

			'se crea vista con el valor de los incentivos de cada documento segun el producto seleccionado
			StrSql = "select doc.IntEmpresa,doc.IntTransaccion,  doc.IntDocumento, Sum( det.IntValorTotal) as valor " & vbCrLf
			StrSql += " From tbldocumentos doc   " & vbCrLf
			StrSql += " Inner Join TblDetalleDocumentos det  " & vbCrLf
			StrSql += " On   doc.IntEmpresa = det.IntEmpresa   " & vbCrLf
			StrSql += "  And doc.IntTransaccion = det.IntTransaccion " & vbCrLf
			StrSql += " And  doc.IntDocumento = det.IntDocumento " & vbCrLf
			StrSql += "Where doc.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And doc.IntTransaccion='" & Forma.Transaccion.TxtClave.Text & "'" & vbCrLf
			If Forma.TransaccionFacturaE = False Then
				StrSql += "And doc.IntDocumento >=" & DocIni & vbCrLf
				StrSql += "And doc.IntDocumento <=" & DocFin & vbCrLf
			Else
				StrSql += "And (doc.IntDocumento >=" & DocIni & vbCrLf
				StrSql += "And doc.IntDocumento <=" & DocFin & vbCrLf
				StrSql += "And doc.IntDocumento In (Select IntDocumento from TblFacturaE Where IntTransaccion='" & Forma.Transaccion.TxtClave.Text & "'" & vbCrLf
				StrSql += "And IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "And (IntProceso < 3 Or IntProceso = 92 Or IntProceso = 93)))" & vbCrLf
			End If
			StrSql += "And det.StrProducto = '" & Forma.TblIncentivoProducto.TxtClave.Text & "'" & vbCrLf
			StrSql += "group by doc.IntEmpresa,doc.IntTransaccion,  doc.IntDocumento" & vbCrLf
			Cl_FuncionesBD.ActualizaConsulta("QryInsentivo", StrSql)

			'se crea proceso que actualiza el campo segun el incentivo anterior calculado
			StrSql = " Update doc  set Int" & Forma.CboDestino.Text
			StrSql += " = det.Valor " & vbCrLf
			StrSql += "  From tbldocumentos doc  " & vbCrLf
			StrSql += " Inner Join QryInsentivo det " & vbCrLf
			StrSql += " On   doc.IntEmpresa = det.IntEmpresa  " & vbCrLf
			StrSql += "  And doc.IntTransaccion = det.IntTransaccion " & vbCrLf
			StrSql += "  And  doc.IntDocumento = det.IntDocumento " & vbCrLf
			StrSql += "Where doc.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrSql += "And doc.IntTransaccion='" & Forma.Transaccion.TxtClave.Text & "'" & vbCrLf
			If Forma.TransaccionFacturaE = False Then
				StrSql += "And doc.IntDocumento >=" & DocIni & vbCrLf
				StrSql += "And doc.IntDocumento <=" & DocFin & vbCrLf
			Else
				StrSql += "And (doc.IntDocumento >=" & DocIni & vbCrLf
				StrSql += "And doc.IntDocumento <=" & DocFin & vbCrLf
				StrSql += "And doc.IntDocumento In (Select IntDocumento from TblFacturaE Where IntTransaccion='" & Forma.Transaccion.TxtClave.Text & "'" & vbCrLf
				StrSql += "And IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
				StrSql += "And (IntProceso < 3 Or IntProceso = 92 Or IntProceso = 93)))" & vbCrLf
			End If


			Cl_Funciones.EjecutaInstruccion(StrSql, 1)

			'Se regraba los documentos despues de actualizar el valor del parametro
			For i = DocIni To DocFin


				If Cl_FuncionesBD.ValidaDocumento(Forma.Transaccion.TxtClave.Text, i) Then

					LoadObjetos(DocumentoG, TransaccionG, Forma.Transaccion.TxtClave.Text, i)

					Dim grabar_validado As Boolean = False

					If Forma.TransaccionFacturaE = True Then

						If Cl_FuncionesBD.ValidaModificarDocumento(Forma.Transaccion.TxtClave.Text, i) Then
							Cl_FuncionesGenerales.GrabarProcesosDocumento(DocumentoG, TransaccionG, 0, False, False, True, True, 0, TransaccionG.IntFormatoFactura, 0, Forma.TransaccionFacturaE)
						Else
							Cl_FuncionesForms.MensajeCritico(String.Format("No se puede actualizar el documento {0} por que se encuentra sincronizado en la DIAN", i))
						End If
					Else
						Cl_FuncionesGenerales.GrabarProcesosDocumento(DocumentoG, TransaccionG, 0, False, False, True, True, 0, TransaccionG.IntFormatoFactura, 0, Forma.TransaccionFacturaE)
					End If

				End If

			Next i

		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try


	End Sub

	''' <summary>
	''' Obtiene los pagos segun la tranasacción y el documento
	''' </summary>
	''' <param name="PTransaccion">Código de la transacción</param>
	''' <param name="PDocumento">Número documento</param>
	''' 
	Public Sub LeerDescuento(ByVal PTransaccion As String, ByVal PDocumento As Long)
		Dim Strsql As String

		Forma.CmdDescuentoFin = New Cl_EjecutarSQL()

		Try
			'se elimina la informacion del documento 0 y transaccion 0 de descuentos financieros anteriores
			Strsql = "Delete TblDescuentoFin  Where Inttransaccion = 0 And Intdocumento = 0"
			Cl_Funciones.EjecutaInstruccion(Strsql, 0)
			'se ejecuta la consulta para borrar la grid
			Strsql = Cl_FuncionesBD.GetTblDescuentoFin(PTransaccion, PDocumento)


			With Forma.DgrDescuento
				.DataSource = Nothing
				.DataSource = Forma.CmdDescuentoFin.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
				Forma.CmdDescuentoFin.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
				Forma.CmdDescuentoFin.ds.Tables(0).Columns("Fecha").DefaultValue = System.DateTime.Now()
				Forma.CmdDescuentoFin.ds.Tables(0).Columns("Transaccion").DefaultValue = PTransaccion
				Forma.CmdDescuentoFin.ds.Tables(0).Columns("Documento").DefaultValue = PDocumento
				If TransaccionG.IntDescuentoFinProd = 0 Then
					.GridView1.Columns("Cpto").Visible = False
					Forma.CmdDescuentoFin.ds.Tables(0).Columns("Cpto").DefaultValue = Cl_FuncionesBD.GetEmpresaCampoString("TblConceptoPagoDFDef")
				End If
				.GridView1.Columns("Documento").Visible = False
				.GridView1.Columns("Empresa").Visible = False
				.GridView1.Columns("Transaccion").Visible = False
				.GridView1.Columns("ValorDescFin").Visible = False
				.GridView1.Columns("Base").Visible = False
				.GridView1.Columns("Cpto").Tag = "TblConceptosPago"
				Forma.DgrDescuento.PonerFormatoColumna("DescFin", Cl_VariablesGlobales.RepFormatoPorcentaje2)
				Forma.DgrDescuento.PonerFormatoColumna("ValorDescFin", Cl_VariablesGlobales.RePFormatoValorTot)
				Forma.DgrDescuento.AltoAnchoGrid(400, 400, 4)

			End With

		Catch ex As Exception
			Throw ex
		End Try

	End Sub
End Class
