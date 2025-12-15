Imports FworkHgi
Imports System.IO
''' <summary>
''' Clase controladora del formulario Reportes 
''' </summary>
''' <remarks></remarks>

Public Class Ctrl_IPtoVenta
	Public Structure Relaciones
		Dim StrRelacion As String
		Dim BolRelacion As Boolean
		Dim BolMuestra As Boolean
	End Structure
	Private Forma As FrmIPtoVenta
	Dim StrCondicion As String = ""
	Dim IntExpresado As Long = 1
	Dim PintAlto As Integer
	Dim PintArr As Integer
	Dim RelCaja As Relaciones
	Dim RelTurno As Relaciones
	Dim RelUsuario1 As Relaciones
	Dim RelDenominacion As Relaciones
	Dim RelTipo As Relaciones
	Dim RelDocumento As Relaciones
	Dim RelDocumentoW As Relaciones
	Dim RelDocumentoDetalle1 As Relaciones
	Dim RelDocumentoDetalleW As Relaciones
	Dim RelProducto As Relaciones
	Dim RelProductoW As Relaciones


	Sub New(ByVal _forma As FrmIPtoVenta)
		Forma = _forma
	End Sub



	''' <summary>
	''' Generar el respectivo informe
	''' </summary>
	''' <remarks></remarks>
	''' 

	Public Sub GenerarInforme()
		Dim sql As String = ""
		Dim UltSecc As Byte = 0
		Dim PstrCaracteristicas As String = ""
		Dim cmd As New Cl_EjecutarSQL(1)
		Dim Fuente As String = Cl_FuncionesBD.GetEmpresaCampoString("StrFuenteNombre")
		Dim Tamano As Double = Cl_FuncionesBD.GetEmpresaCampoDouble("StrFuenteTamano")
		Forma.GrupoReporte.GetParametros()



		Try
			PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual

			Select Case Forma.Informe.CboInforme.Text
				Case "Caja"
					ImprimirCaja(Forma.GrupoReporte, Fuente, Tamano)
				Case "Denominacion"
					ImprimirDenominacion(Forma.GrupoReporte, Fuente, Tamano)
				Case "Detalle Caja"
					ImprimirDetalleCaja(Forma.GrupoReporte, Fuente, Tamano)
				Case "Cuadre Caja"
					ImprimirCuadreCaja(Forma.GrupoReporte, Fuente, Tamano)
				Case Else
					Cl_FuncionesForms.NoInforme()




			End Select






		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub





	Public Sub CargarComboLista(ByVal Pinforme As String)

		Select Case Pinforme

			Case "Caja"
				ReDim Forma.GrupoReporte.ALista(6)
				Forma.GrupoReporte.ALista(0) = "Caja"
				Forma.GrupoReporte.ALista(1) = "Detalle"
				Forma.GrupoReporte.ALista(2) = "Turno"
				Forma.GrupoReporte.ALista(3) = "Total"
				'Forma.GrupoReporte.ALista(4) = "Usuario"
				'Forma.GrupoReporte.ALista(4) = "Documento"
				Forma.GrupoReporte.ALista(4) = "Producto"

			Case "Denominacion"
				ReDim Forma.GrupoReporte.ALista(6)
				Forma.GrupoReporte.ALista(0) = "Caja"
				Forma.GrupoReporte.ALista(1) = "Detalle"
				Forma.GrupoReporte.ALista(2) = "Turno"
				Forma.GrupoReporte.ALista(3) = "Total"
				Forma.GrupoReporte.ALista(4) = "Denominacion"
				Forma.GrupoReporte.ALista(5) = "Tipo"
			Case "Detalle Caja"
				ReDim Forma.GrupoReporte.ALista(6)
				Forma.GrupoReporte.ALista(0) = "Caja"
				Forma.GrupoReporte.ALista(1) = "Detalle"
				Forma.GrupoReporte.ALista(2) = "Turno"
				Forma.GrupoReporte.ALista(3) = "Total"
			Case "Cuadre Caja"
				ReDim Forma.GrupoReporte.ALista(3)
				Forma.GrupoReporte.ALista(0) = "Caja"
				Forma.GrupoReporte.ALista(1) = "Usuario"
				Forma.GrupoReporte.ALista(2) = "FormaPago"

			Case Else
				Cl_FuncionesForms.NoInforme()






		End Select
	End Sub
	Private Sub QuitaRelaciones()

		RelCaja.BolRelacion = False
		RelTurno.BolRelacion = False
		RelUsuario1.BolRelacion = False
		RelDenominacion.BolRelacion = False
		RelTipo.BolRelacion = False
		RelDocumento.BolRelacion = False
		RelDocumentoW.BolRelacion = False
		RelDocumentoDetalle1.BolRelacion = False
		RelDocumentoDetalleW.BolRelacion = False
		RelProducto.BolRelacion = False
		RelProductoW.BolRelacion = False




	End Sub
	Private Sub SetRelaciones()

		Select Case Forma.Informe.CboInforme.Text
			Case "Caja", "Detalle Caja"
				RelCaja.StrRelacion = "INNER JOIN TblCajas ON TblMovimientosCaja.StrIdCaja = TblCajas.StrIdCaja" & vbCrLf
				RelCaja.StrRelacion = RelCaja.StrRelacion
				RelUsuario1.StrRelacion = "INNER JOIN TblUsuarios ON TblMovimientosCaja.StrIdUsuarioA = TblUsuarios.StrIdUsuario" & vbCrLf
				RelDocumento.StrRelacion = "INNER JOIN TblDocumentos ON TblMovimientosCaja.IntIdRegistroCaja = TblDocumentos.IntTurno" & vbCrLf
				RelDocumentoDetalle1.StrRelacion = "INNER JOIN TblDetalleDocumentos On TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa And TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion And TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento" & vbCrLf
				RelProducto.StrRelacion = "INNER JOIN TblProductos On TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
				'RelDetalle.StrRelacion = "INNER JOIN TblCajas ON TblMovimientosCaja.StrIdCaja = TblCajas.StrIdCaja" & vbCrLf

			Case "Denominacion"
				RelCaja.StrRelacion = "INNER JOIN TblCajas ON TblMovimientosCaja.StrIdCaja = TblCajas.StrIdCaja" & vbCrLf
				RelUsuario1.StrRelacion = "INNER JOIN TblUsuarios ON TblMovimientosCaja.StrIdUsuarioA = TblUsuarios.StrIdUsuario" & vbCrLf
				RelDenominacion.StrRelacion = "INNER JOIN TblDenominaciones ON TblDetalleMovCaja1.IntDenominacion = TblDenominaciones.StrIdDenominacion" & vbCrLf
				RelTipo.StrRelacion = "LEFT JOIN QryEstadosCaja ON TblDetalleMovCaja.IntTipo = QryEstadosCaja.Codigo" & vbCrLf
				RelDocumento.StrRelacion = "INNER JOIN TblDocumentos ON TblMovimientosCaja.IntIdRegistroCaja = TblDocumentos.IntTurno" & vbCrLf
				RelDocumentoDetalle1.StrRelacion = "INNER JOIN TblDetalleDocumentos On TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa And TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion And TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento" & vbCrLf
				RelProducto.StrRelacion = "INNER JOIN TblProductos On TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
			Case "Cuadre Caja"

			Case Else
				Cl_FuncionesForms.NoInforme()
		End Select

	End Sub
	Public Sub EvaluarListas(ByVal PGrupoNivel As GruposReporte)
		IntExpresado = 1
		Select Case Forma.ExpresadoEn.Text
			Case "Miles"
				IntExpresado = 1000
			Case "Millones"
				IntExpresado = 1000000
		End Select
		EvaluarlosCampos(PGrupoNivel)

	End Sub
	Private Function EvaluarRelaciones() As String
		Dim Strsql As String = ""
		If RelCaja.BolRelacion Then
			Strsql += RelCaja.StrRelacion & vbCrLf
		End If
		If RelUsuario1.BolRelacion Then
			Strsql += RelUsuario1.StrRelacion & vbCrLf
		End If
		If RelDenominacion.BolRelacion Then
			Strsql += RelDenominacion.StrRelacion & vbCrLf
		End If
		If RelTipo.BolRelacion Then
			Strsql += RelTipo.StrRelacion & vbCrLf
		End If
		If RelTurno.BolRelacion Then
			Strsql += RelTurno.StrRelacion & vbCrLf
		End If
		If RelDocumento.BolRelacion Then
			Strsql += RelDocumento.StrRelacion & vbCrLf
		End If

		If RelDocumentoDetalle1.BolRelacion Then
			Strsql += RelDocumentoDetalle1.StrRelacion & vbCrLf
		End If
		If RelProducto.BolRelacion Then
			Strsql += RelProducto.StrRelacion & vbCrLf
		End If




		Return Strsql

	End Function
	Private Sub EvaluarlosCampos(ByRef PGrupoReporte As GruposReporte)
		Dim j As Integer
		'PGrupoReporte.VaciarCampos()
		For j = 1 To PGrupoReporte.VItems
			PGrupoReporte.LimpiarCampos(j)
			If PGrupoReporte.AGrupoRep(j).Campo <> "" Then


				With PGrupoReporte.ACampos(j)


					Select Case Forma.Informe.CboInforme.Text

						Case "Caja", "Detalle Caja"
							Select Case PGrupoReporte.AGrupoRep(j).Campo

								Case "Caja"
									.StrCampoC = "TblCajas.StrIdCaja"
									.StrCampoD = "TblCajas.StrDescripcion"
									.StrCampoDCA = .StrCampoC
									.StrCampoDD = .StrCampoD
									RelCaja.BolRelacion = True
								Case "Documento"
									.StrCampoC = "TblDocumentos.IntTransaccion"
									.StrCampoD = "TblDocumentos.IntDocumento"
									.StrCampoDCA = "''"
									.StrCampoDD = "''"
									RelDocumento.BolRelacion = True
								Case "Turno"
									.StrCampoC = "TblDetalleMovCaja.IntIdRegCaja"
									.StrCampoD = "TblDetalleMovCaja.IntIdRegCaja"

									.StrCampoC = "TblMovimientosCaja.DatFechaA"
									.StrCampoD = "TblDetalleMovCaja.IntIdRegCaja"
									.StrCampoDCA = .StrCampoC
									.StrCampoDD = .StrCampoD
									RelTurno.BolRelacion = True
								Case "Producto"
									'.StrCampoDD = "TblDetalleMovCaja.StrObs"
									.StrCampoDCA = "cast(TblDetalleMovCaja.inttipo as Varchar)"
									.StrCampoDD = "cast(TblDetalleMovCaja.DatFecha as varchar)"
									.StrCampoDD = "cast(TblDetalleMovCaja.IdDetReg as varchar)"
									.StrCampoC = "TblProductos.StrIdProducto"
									.StrCampoC = "cast(TblDetalleMovCaja.inttipo as Varchar)"
									'.StrCampoC = "TblDocumentos.DatFechaGra"
									.StrCampoD = "TblProductos.StrDescripcion"
									'.StrCampoD = "TblProductos.StrIdProducto"










									.StrCampoDCA = "cast(TblDetalleMovCaja.inttipo as Varchar)"
									.StrCampoDD = "cast(TblDetalleMovCaja.IdDetReg as varchar)"
									.StrCampoD = "TblProductos.StrDescripcion"
									.StrCampoC = "TblProductos.StrIdProducto"


									RelProducto.BolRelacion = True
								Case "Detalle"
									.StrCampoC = "TblDetalleMovCaja.DatFecha"
									.StrCampoD = "TblDetalleMovCaja.IdDetReg"

									.StrCampoDCA = .StrCampoC
									.StrCampoDD = .StrCampoD
									'.StrCampoDCA = "TblProductos.StrIdProducto"
									'.StrCampoDD = "TblProductos.StrDescripcion"
									RelTurno.BolRelacion = True

								Case "Denominacion"
									.StrCampoC = "TblDetalleMovCaja1.Iddetreg1"
									.StrCampoD = "TblDetalleMovCaja1.intdenominacion"
									.StrCampoDCA = .StrCampoC
									.StrCampoDD = .StrCampoD
									'.StrCampoDCA = "TblProductos.StrIdProducto"
									'.StrCampoDD = "TblProductos.StrDescripcion"
									RelDocumento.BolRelacion = True

								Case "Usuario"
									.StrCampoC = "TblUsuarios.StrIdUsuario"
									.StrCampoD = "TblUsuarios.StrNombre"
									.StrCampoDCA = .StrCampoC
									.StrCampoDD = .StrCampoD
									RelUsuario1.BolRelacion = True
								Case "Total"
									.StrCampoC = "1"
									.StrCampoD = "'Total'"
									.StrCampoC = ""
									.StrCampoD = ""
									.StrCampoDCA = .StrCampoC
									.StrCampoDD = .StrCampoD

								Case ""


								Case Else
									Cl_FuncionesForms.NoCampo()

							End Select


						Case "Denominacion"
							Select Case PGrupoReporte.AGrupoRep(j).Campo

								Case "Caja"
									.StrCampoC = "TblCajas.StrIdCaja"
									.StrCampoD = "TblCajas.StrDescripcion"
									RelCaja.BolRelacion = True
								Case "Documento"
									.StrCampoC = "TblDocumentos.IntTransaccion"
									.StrCampoD = "TblDocumentos.IntDocumento"
									.StrCampoDCA = "''"
									.StrCampoDD = "''"
									RelDocumento.BolRelacion = True
								Case "Turno"
									.StrCampoC = "TblDetalleMovCaja.IntIdRegCaja"
									.StrCampoD = "TblDetalleMovCaja.IntIdRegCaja"

									.StrCampoC = "TblMovimientosCaja.DatFechaA"
									.StrCampoD = "TblDetalleMovCaja.IntIdRegCaja"
									.StrCampoDCA = .StrCampoC
									.StrCampoDD = .StrCampoD
									RelTurno.BolRelacion = True
								Case "Detalle"
									.StrCampoC = "TblDetalleMovCaja.IdDetReg"
									.StrCampoD = "TblDetalleMovCaja.DatFecha"
									RelTurno.BolRelacion = True

								Case "Denominacion"
									.StrCampoC = "TblDenominaciones.StridDenominacion"
									.StrCampoD = "TblDenominaciones.StrDescripcion"
									RelDenominacion.BolRelacion = True

								Case "Tipo"
									.StrCampoC = "QryEstadosCaja.Codigo"
									.StrCampoD = "QryEstadosCaja.Descripcion"
									RelTipo.BolRelacion = True

								Case "Usuario"
									.StrCampoC = "TblUsuarios.StrIdUsuario"
									.StrCampoD = "TblUsuarios.StrNombre"
									.StrCampoDCA = .StrCampoC
									.StrCampoDD = .StrCampoD
									RelUsuario1.BolRelacion = True
								Case "Total"
									.StrCampoC = "1"
									.StrCampoD = "'Total'"
									.StrCampoC = ""
									.StrCampoD = ""
									.StrCampoDCA = .StrCampoC
									.StrCampoDD = .StrCampoD

								Case ""


								Case Else
									Cl_FuncionesForms.NoCampo()

							End Select

						Case "Cuadre Caja"
							Select Case PGrupoReporte.AGrupoRep(j).Campo

								Case "Caja"
									.StrCampoC = "TblCajas.StrIdCaja"
									.StrCampoD = "TblCajas.StrDescripcion"
									.StrCampoDCA = .StrCampoC
									.StrCampoDD = .StrCampoD
									RelCaja.BolRelacion = True

								Case "Usuario"
									.StrCampoC = "TblUsuarios.StrIdUsuario"
									.StrCampoD = "TblUsuarios.StrNombre"
									.StrCampoDCA = .StrCampoC
									.StrCampoDD = .StrCampoD
									RelUsuario1.BolRelacion = True
								Case "FormaPago"
									.StrCampoC = "TblFormasdePago.IntIdFormaPago"
									.StrCampoD = "TblFormasdepago.StrDescripcion"
									.StrCampoDCA = .StrCampoC
									.StrCampoDD = .StrCampoD

								Case Else
									Cl_FuncionesForms.NoInforme()
							End Select
					End Select

				End With
				PGrupoReporte.ValidaCamposSel(j, Forma.Informe)
			End If

		Next

	End Sub


	Private Sub ImprimirCaja(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Dim AnchoDes As Integer
		Forma.GrupoReporte.ValidaGrupos()
		Dim VCampos(10) As Cl_VariablesGlobales.CamposInf
		AnchoDes = 220

		Informe.SetAnchoCampo(VCampos, 1, 100)
		Informe.SetAnchoCampo(VCampos, 2, AnchoDes)
		Informe.SetAnchoCampo(VCampos, 3, 80)
		Informe.SetAnchoCampo(VCampos, 4, 80)
		Informe.SetAnchoCampo(VCampos, 5, 80)
		Informe.SetAnchoCampo(VCampos, 6, 80)
		Informe.SetAnchoCampo(VCampos, 7, 80)
		Informe.SetAnchoCampo(VCampos, 8, 80)





		StrSql = SqlCaja(Forma.GrupoReporte)



		PstrInforme = Forma.Informe.Titulo.Text
		PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)
		Informe.Horizontal(False)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		'If PGrupoReporte.MuestraDetalle("Documento") Then

		Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "base", "base", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "VENTAS", "VENTAS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "RECAUDOS", "RECAUDOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "RETIROS", "RETIROS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(7), "CIERRE", "CIERRE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(8), "SALDO", "SALDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)







		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
		Informe.StrScript += "Private Base As Double = 0" & vbCrLf
		Informe.StrScript += "Private Ventas As Double = 0" & vbCrLf
		Informe.StrScript += "Private Recaudos As Double = 0" & vbCrLf
		Informe.StrScript += "Private Retiros As Double = 0" & vbCrLf
		Informe.StrScript += "Private Cierre As Double = 0" & vbCrLf


		Dim i As Integer
		Dim J As Integer
		For J = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - J + 1
			LlenarCamposGrupoCaja(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next J
		Array.Resize(Informe.ACampos, 0)
		Dim PBolNegrilla As Boolean = True
		Dim Pborde As Integer = 0
		PintArr = 10
		PintAlto = 15

		Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)









		'Informe.CrearTotal("Total", 5, Informe.ACampos)


		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlCaja(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = " Where IntIdRegistroCaja > 0" & vbCrLf
		If Forma.ChkFiltro1.Checked Then
			StrCondicion += "And TblMovimientosCaja.IntEstado =1" & vbCrLf
		Else




			If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
				StrCondicion += " And year(TblMovimientosCaja.DatFechaA) = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And Month(TblMovimientosCaja.DatFechaA) = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

			Else
				StrCondicion += " And cast(left(TblMovimientosCaja.DatFechaA,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
			End If
		End If
		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf


		Strsql = "Select 1 as Total" & vbCrLf
		Strsql += ",TblMovimientosCaja.IntIdRegistroCaja" & vbCrLf

		Strsql += ",Sum(TblDetalleMovCaja.IntValor) as Valor" & vbCrLf
		Strsql += ",Sum(CASE TblDetalleMovCaja.IntTipo When 0 THEN TblDetalleMovCaja.IntValor ELSE 0 END) AS Base" & vbCrLf
		Strsql += ",Sum(CASE TblDetalleMovCaja.IntTipo When 1 THEN TblDetalleMovCaja.IntValor ELSE 0 END) AS Retiros" & vbCrLf
		Strsql += ",Sum(CASE TblDetalleMovCaja.IntTipo When 2 THEN TblDetalleMovCaja.IntValor ELSE 0 END) AS Cierre" & vbCrLf
		If RelProducto.BolRelacion Then
			Strsql += ",Sum(CASE TblDetalleMovCaja.IntTipo When 4 THEN 0 ELSE 0 END) AS Recaudos" & vbCrLf
			Strsql += ",Sum(CASE TblDetalleMovCaja.IntTipo When 3 THEN 0 ELSE 0 END) AS Ventas" & vbCrLf
		Else
			Strsql += ",Sum(CASE TblDetalleMovCaja.IntTipo When 4 THEN TblDetalleMovCaja.IntValor ELSE 0 END) AS Recaudos" & vbCrLf
			Strsql += ",Sum(CASE TblDetalleMovCaja.IntTipo When 3 THEN TblDetalleMovCaja.IntValor ELSE 0 END) AS Ventas" & vbCrLf
		End If






		RelDocumento.BolRelacion = True
		RelDocumentoDetalle1.BolRelacion = True
		'RelProducto.BolRelacion = True

		RelDocumentoW.BolRelacion = RelDocumento.BolRelacion
		RelDocumentoDetalleW.BolRelacion = RelDocumentoDetalle1.BolRelacion
		RelProductoW.BolRelacion = RelProducto.BolRelacion

		RelDocumento.BolRelacion = False
		RelDocumentoDetalle1.BolRelacion = False
		RelProducto.BolRelacion = False


		Strsql += Cl_Informes.SelectGNivelesDoble(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "FROM QryDocumentosTurno as TblDetalleMovCaja" & vbCrLf
		Strsql += "Inner Join TblMovimientosCaja On TblDetalleMovCaja.IntIdRegCaja = TblMovimientosCaja.IntIdRegistroCaja" & vbCrLf
		'Strsql += "Inner Join TblDetalleMovCaja1 On TblDetalleMovCaja.IddetReg = TblDetalleMovCaja.IdDetReg" & vbCrLf

		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		If RelProducto.BolRelacion Then
			Strsql += "And TblDetalleMovCaja.IntTipo < 3"
		End If
		Strsql += "GROUP BY TblMovimientosCaja.IntIdRegistroCaja" & vbCrLf
		Strsql += Cl_Informes.SelectGNivelesDoble(Forma.GrupoReporte, 2) & vbCrLf

		RelDocumento.BolRelacion = RelDocumentoW.BolRelacion
		RelDocumentoDetalle1.BolRelacion = RelDocumentoDetalleW.BolRelacion
		RelProducto.BolRelacion = RelProductoW.BolRelacion
		'RelDocumento.BolRelacion = False

		If RelProducto.BolRelacion Then


			Strsql += "Union All" & vbCrLf


			Strsql += "Select 1 as Total" & vbCrLf
			Strsql += ",TblMovimientosCaja.IntIdRegistroCaja" & vbCrLf

			Strsql += ",Sum(TblDetalleMovCaja.IntValor) as Valor" & vbCrLf
			Strsql += ",Sum(CASE TblDetalleMovCaja.IntTipo When 0 THEN 0 ELSE 0 END) AS Base" & vbCrLf
			Strsql += ",Sum(CASE TblDetalleMovCaja.IntTipo When 1 THEN 0 ELSE 0 END) AS Retiros" & vbCrLf
			Strsql += ",Sum(CASE TblDetalleMovCaja.IntTipo When 2 THEN 0 ELSE 0 END) AS Cierre" & vbCrLf
			Strsql += ",0 AS Recaudos" & vbCrLf
			Strsql += ",Sum(CASE TblDetalleMovCaja.IntTipo When 3 THEN (TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento + TblDetalleDocumentos.IntValorIva) ELSE 0 END) AS Ventas" & vbCrLf
			'Strsql += ",Sum(CASE TblDetalleMovCaja.IntTipo When 3 THEN TblDocumentos.IntTotal ELSE 0 END) AS Ventas" & vbCrLf





			Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
			Strsql += "FROM QryDocumentosTurno as TblDetalleMovCaja" & vbCrLf
			Strsql += "Inner Join TblMovimientosCaja On TblDetalleMovCaja.IntIdRegCaja = TblMovimientosCaja.IntIdRegistroCaja" & vbCrLf

			Strsql += EvaluarRelaciones() & vbCrLf
			Strsql += StrCondicion & vbCrLf
			Strsql += "And TblDetalleMovCaja.IntTipo = 3"
			Strsql += "GROUP BY TblMovimientosCaja.IntIdRegistroCaja" & vbCrLf
			Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
		End If




		Return Strsql

	End Function
	Private Sub LlenarCamposGrupoCaja(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)

		Dim Pnivel As NivelReporte = Nothing
		Dim StrCampo As String = ""
		Dim StrCodigo As String = ""
		Dim StrDescripcion As String = ""
		Dim pBolNegrilla As Boolean
		Dim PBorde As Integer = 0
		Dim Campo(9) As String

		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 0
		Forma.GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo)



		StrCampo = Pnivel.CboNivel.Text
		If Len(StrCampo) = 0 Then
			Exit Sub
		End If

		PBorde = Pnivel.CboBorde.EditValue
		PintAlto = Pnivel.TxtAlto.EditValue
		Select Case StrCampo

			Case Else
				Select Case StrCampo
					Case "Producto"
						' Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
					Case "Detalle"
						Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
					Case Else
						Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

				End Select



				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

				If StrCampo = "Caja" Then
					Informe.LlenarArr(VCampos(8), "Saldo", "Saldo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "SaldoImp" & PintNivel)
					Informe.StrScript += "Private Sub SaldoImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
					Informe.StrScript += "  Try" & vbCrLf
					Informe.StrScript += "    Valor = base + Ventas +  Recaudos - Retiros - Cierre" & vbCrLf
					Informe.StrScript += "  Catch ex As Exception" & vbCrLf
					Informe.StrScript += "    Valor = 0" & vbCrLf
					Informe.StrScript += "  End Try" & vbCrLf
					Informe.StrScript += "  Sender.Text = Valor.ToString(""" & Cl_VariablesGlobales.FormatoIValor & """)" & vbCrLf
					Informe.StrScript += "End Sub" & vbCrLf


				End If



				Informe.LlenarArr(VCampos(3), "Base", "Base" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "BaseImp" & PintNivel)
				Informe.StrScript += "Private Sub BaseImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    Base = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(4), "Ventas", "Ventas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "VentasImp" & PintNivel)
				Informe.StrScript += "Private Sub VentasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    Ventas = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(5), "Recaudos", "Recaudos" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "RecaudosImp" & PintNivel)
				Informe.StrScript += "Private Sub RecaudosImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    Recaudos = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(6), "Retiros", "Retiros" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "RetirosImp" & PintNivel)
				Informe.StrScript += "Private Sub RetirosImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    Retiros = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(7), "Cierre", "Cierre" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "CierreImp" & PintNivel)
				Informe.StrScript += "Private Sub CierreImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    Cierre = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf







		End Select

		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
	End Sub


	Private Sub ImprimirDenominacion(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Dim AnchoDes As Integer
		Forma.GrupoReporte.ValidaGrupos()
		Dim VCampos(10) As Cl_VariablesGlobales.CamposInf
		AnchoDes = 360

		Informe.SetAnchoCampo(VCampos, 1, 100)
		Informe.SetAnchoCampo(VCampos, 2, AnchoDes)
		Informe.SetAnchoCampo(VCampos, 3, 100)
		Informe.SetAnchoCampo(VCampos, 4, 80)
		Informe.SetAnchoCampo(VCampos, 5, 80)
		Informe.SetAnchoCampo(VCampos, 6, 80)





		StrSql = SqlDenominacion(Forma.GrupoReporte)



		PstrInforme = Forma.Informe.Titulo.Text
		PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)
		Informe.Horizontal(False)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		'If PGrupoReporte.MuestraDetalle("Documento") Then

		Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "DETALLE", "DETALLE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "CANTIDAD", "CANTIDAD", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "VRUN", "VRUN", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "TOTAL", "TOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)







		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf


		Dim i As Integer
		Dim J As Integer
		For J = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - J + 1
			LlenarCamposGrupoDenominacion(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next J
		Array.Resize(Informe.ACampos, 0)
		Dim PBolNegrilla As Boolean = True
		Dim Pborde As Integer = 0
		PintArr = 10
		PintAlto = 15

		Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)









		'Informe.CrearTotal("Total", 5, Informe.ACampos)


		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlDenominacion(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = " Where IntIdRegistroCaja > 0" & vbCrLf
		If Forma.ChkFiltro1.Checked Then
			StrCondicion += "And TblMovimientosCaja.IntEstado =1" & vbCrLf
		Else




			If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
				StrCondicion += " And year(TblMovimientosCaja.DatFechaA) = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And Month(TblMovimientosCaja.DatFechaA) = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

			Else
				StrCondicion += " And cast(left(TblMovimientosCaja.DatFechaA,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
			End If
		End If
		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf


		Strsql = "Select 1 as Total" & vbCrLf
		Strsql += ",TblMovimientosCaja.IntIdRegistroCaja" & vbCrLf
		Strsql += ",Sum(TblDetalleMovCaja1.IntCant) as Cantidad" & vbCrLf
		Strsql += ",Sum(TblDetalleMovCaja1.IntValorUni) as ValorUni" & vbCrLf
		Strsql += ",Sum(TblDetalleMovCaja1.IntValor) as Valor" & vbCrLf



		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

		Strsql += "FROM TblDetalleMovCaja1" & vbCrLf
		Strsql += "Inner Join TblDetalleMovCaja On TblDetalleMovCaja1.IddetReg = TblDetalleMovCaja.IdDetReg" & vbCrLf
		Strsql += "Inner Join TblMovimientosCaja On TblDetalleMovCaja.IntIdRegCaja = TblMovimientosCaja.IntIdRegistroCaja" & vbCrLf



		'Strsql += "FROM TblDetalleMovCaja" & vbCrLf
		'Strsql += "Inner Join TblMovimientosCaja On TblDetalleMovCaja.IntIdRegCaja = TblMovimientosCaja.IntIdRegistroCaja" & vbCrLf
		'Strsql += "Inner Join TblDetalleMovCaja1 On TblDetalleMovCaja.IddetReg = TblDetalleMovCaja.IdDetReg" & vbCrLf
		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY TblMovimientosCaja.IntIdRegistroCaja" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf



		Return Strsql

	End Function
	Private Sub LlenarCamposGrupoDenominacion(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)

		Dim Pnivel As NivelReporte = Nothing
		Dim StrCampo As String = ""
		Dim StrCodigo As String = ""
		Dim StrDescripcion As String = ""
		Dim pBolNegrilla As Boolean
		Dim PBorde As Integer = 0
		Dim Campo(9) As String

		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 0
		Forma.GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo)



		StrCampo = Pnivel.CboNivel.Text
		If Len(StrCampo) = 0 Then
			Exit Sub
		End If

		PBorde = Pnivel.CboBorde.EditValue
		PintAlto = Pnivel.TxtAlto.EditValue
		Select Case StrCampo

			Case Else
				Select Case StrCampo
					Case "Detalle1"
						Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
					Case Else
						Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

				End Select

				Select Case StrCampo
					Case "Denominacion"
						Informe.LlenarArr(VCampos(5), "ValorUni", "ValorUni" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


				End Select


				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(4), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(6), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


		End Select

		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
	End Sub
	Private Sub ImprimirDetalleCaja(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Dim AnchoDes As Integer
		Forma.GrupoReporte.ValidaGrupos()
		Dim VCampos(10) As Cl_VariablesGlobales.CamposInf
		AnchoDes = 130

		Informe.SetAnchoCampo(VCampos, 1, 100)
		Informe.SetAnchoCampo(VCampos, 2, AnchoDes)
		Informe.SetAnchoCampo(VCampos, 3, 170)
		Informe.SetAnchoCampo(VCampos, 4, 80)
		Informe.SetAnchoCampo(VCampos, 5, 80)
		Informe.SetAnchoCampo(VCampos, 6, 80)
		Informe.SetAnchoCampo(VCampos, 7, 80)
		Informe.SetAnchoCampo(VCampos, 8, 80)
		Informe.SetAnchoCampo(VCampos, 9, 80)





		StrSql = SqlDetalleCaja(Forma.GrupoReporte)



		PstrInforme = Forma.Informe.Titulo.Text
		PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)
		Informe.Horizontal(False)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "OBSERVACION", "OBSERVACION", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "base", "base", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "VENTAS", "VENTAS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "RECAUDOS", "RECAUDOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(7), "RETIROS", "RETIROS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(8), "CIERRE", "CIERRE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
		Informe.StrScript += "Private Base As Double = 0" & vbCrLf
		Informe.StrScript += "Private Ventas As Double = 0" & vbCrLf
		Informe.StrScript += "Private Recaudos As Double = 0" & vbCrLf
		Informe.StrScript += "Private Retiros As Double = 0" & vbCrLf
		Informe.StrScript += "Private Cierre As Double = 0" & vbCrLf


		Dim i As Integer
		Dim J As Integer
		For J = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - J + 1
			LlenarCamposGrupoDetalleCaja(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next J
		Array.Resize(Informe.ACampos, 0)
		Dim PBolNegrilla As Boolean = True
		Dim Pborde As Integer = 0
		PintArr = 10
		PintAlto = 15

		Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlDetalleCaja(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = " Where IntIdRegistroCaja > 0" & vbCrLf
		If Forma.ChkFiltro1.Checked Then
			StrCondicion += "And TblMovimientosCaja.IntEstado =1" & vbCrLf
		Else




			If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
				StrCondicion += " And year(TblDetalleMovCaja.DatFecha) = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And Month(TblDetalleMovCaja.DatFecha) = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

			Else
				StrCondicion += " And cast(left(TblDetalleMovCaja.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
			End If
		End If
		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf


		Strsql = "Select 1 as Total" & vbCrLf
		Strsql += ",TblMovimientosCaja.IntIdRegistroCaja" & vbCrLf

		Strsql += ",TblDetalleMovCaja.IntValor as Valor" & vbCrLf
		Strsql += ",CASE TblDetalleMovCaja.IntTipo When 0 THEN TblDetalleMovCaja.IntValor ELSE 0 END AS Base" & vbCrLf
		Strsql += ",CASE TblDetalleMovCaja.IntTipo When 1 THEN TblDetalleMovCaja.IntValor ELSE 0 END AS Retiros" & vbCrLf
		Strsql += ",CASE TblDetalleMovCaja.IntTipo When 2 THEN TblDetalleMovCaja.IntValor ELSE 0 END AS Cierre" & vbCrLf
		Strsql += ",CASE TblDetalleMovCaja.IntTipo When 4 THEN TblDetalleMovCaja.IntValor ELSE 0 END AS Recaudos" & vbCrLf
		Strsql += ",CASE TblDetalleMovCaja.IntTipo When 3 THEN TblDetalleMovCaja.IntValor ELSE 0 END AS Ventas" & vbCrLf
		Strsql += ",TblDetalleMovCaja.StrObs AS Observacion" & vbCrLf

		RelDocumento.BolRelacion = True
		RelDocumentoDetalle1.BolRelacion = True

		RelDocumentoW.BolRelacion = RelDocumento.BolRelacion
		RelDocumentoDetalleW.BolRelacion = RelDocumentoDetalle1.BolRelacion

		RelDocumento.BolRelacion = False
		RelDocumentoDetalle1.BolRelacion = False
		RelProducto.BolRelacion = False


		Strsql += Cl_Informes.SelectGNivelesDoble(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "FROM QryDocumentosTurno as TblDetalleMovCaja" & vbCrLf
		Strsql += "Inner Join TblMovimientosCaja On TblDetalleMovCaja.IntIdRegCaja = TblMovimientosCaja.IntIdRegistroCaja" & vbCrLf

		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf

		RelDocumento.BolRelacion = RelDocumentoW.BolRelacion
		RelDocumentoDetalle1.BolRelacion = RelDocumentoDetalleW.BolRelacion

		Return Strsql

	End Function
	Private Sub LlenarCamposGrupoDetalleCaja(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)

		Dim Pnivel As NivelReporte = Nothing
		Dim StrCampo As String = ""
		Dim StrCodigo As String = ""
		Dim StrDescripcion As String = ""
		Dim pBolNegrilla As Boolean
		Dim PBorde As Integer = 0
		Dim Campo(9) As String

		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 0
		Forma.GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo)



		StrCampo = Pnivel.CboNivel.Text
		If Len(StrCampo) = 0 Then
			Exit Sub
		End If

		PBorde = Pnivel.CboBorde.EditValue
		PintAlto = Pnivel.TxtAlto.EditValue
		Select Case StrCampo

			Case Else
				Select Case StrCampo
					Case "Detalle"
						Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
					Case Else
						Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

				End Select



				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(3), "Observacion", "Observacion" & PintNivel, PintArr, PintAlto, 1, 0, 3, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)





				Informe.LlenarArr(VCampos(4), "Base", "Base" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "BaseImp" & PintNivel)
				Informe.StrScript += "Private Sub BaseImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    Base = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(5), "Ventas", "Ventas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "VentasImp" & PintNivel)
				Informe.StrScript += "Private Sub VentasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    Ventas = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(6), "Recaudos", "Recaudos" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "RecaudosImp" & PintNivel)
				Informe.StrScript += "Private Sub RecaudosImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    Recaudos = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(7), "Retiros", "Retiros" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "RetirosImp" & PintNivel)
				Informe.StrScript += "Private Sub RetirosImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    Retiros = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(8), "Cierre", "Cierre" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "CierreImp" & PintNivel)
				Informe.StrScript += "Private Sub CierreImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    Cierre = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf







		End Select

		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
	End Sub
	Private Sub ImprimirCuadreCaja(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Dim AnchoDes As Integer
		Forma.GrupoReporte.ValidaGrupos()

		If Forma.GrupoReporte.ValidaCampos(Forma.Informe.CboInforme.Text, "FormaPago") = False Then
			Cl_FuncionesForms.MensajeAdvierte("Este informe debe tener el filtro FormaPago.")
			Exit Sub
		End If

		Dim VCampos(10) As Cl_VariablesGlobales.CamposInf
		AnchoDes = 130

		Informe.SetAnchoCampo(VCampos, 1, 100)
		Informe.SetAnchoCampo(VCampos, 2, AnchoDes)
		Informe.SetAnchoCampo(VCampos, 3, 90)
		Informe.SetAnchoCampo(VCampos, 4, 80)
		Informe.SetAnchoCampo(VCampos, 5, 80)
		Informe.SetAnchoCampo(VCampos, 6, 80)
		Informe.SetAnchoCampo(VCampos, 7, 80)
		Informe.SetAnchoCampo(VCampos, 8, 80)
		Informe.SetAnchoCampo(VCampos, 9, 80)





		StrSql = SqlCuadreCaja(Forma.GrupoReporte)



		PstrInforme = Forma.Informe.Titulo.Text
		PstrCaracteristicas = "Fecha Consulta " & Forma.Intervalo.FechaI.Text
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)
		Informe.Horizontal(False)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "BASE", "BASE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "VENTAS", "VENTAS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "CAMBIO", "CAMBIO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "RECAUDOS", "RECAUDOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(7), "EGRESOS", "EGRESOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(8), "RETIROS", "RETIROS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(9), "SALDO", "SALDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(9), "CAMBIO", "CAMBIO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

		Dim i As Integer
		Dim J As Integer
		For J = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - J + 1
			LlenarCamposGrupoCuadreCaja(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next J
		Array.Resize(Informe.ACampos, 0)
		Dim PBolNegrilla As Boolean = True
		Dim Pborde As Integer = 0
		PintArr = 10
		PintAlto = 15

		Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "BASE", "BASE", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "VENTAS", "VENTAS", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "CAMBIO", "CAMBIO", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "RECAUDOS", "RECAUDOS", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(7), "EGRESOS", "EGRESOS", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(8), "RETIROS", "RETIROS", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(9), "SaldoEnCaja", "SaldoEnCaja", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Informe.CrearTotal("Total", 5, Informe.ACampos)
		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlCuadreCaja(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrSubQry As String = SqlSubQryCuadreCaja(PGruponivel)

		Strsql = "Select SUM(Base) AS Base," & vbCrLf
		Strsql += "SUM(Ventas) AS Ventas," & vbCrLf
		Strsql += "SUM(Cambio) AS Cambio," & vbCrLf
		Strsql += "SUM(Recaudos) AS Recaudos," & vbCrLf
		Strsql += "SUM(Egresos) AS Egresos," & vbCrLf
		Strsql += "SUM(Retiros) AS Retiros," & vbCrLf
		Strsql += "SUM((Base + Ventas + Recaudos) - (Egresos + Retiros + Cambio)) AS SaldoEnCaja," & vbCrLf
		Strsql += "Codigo," & vbCrLf
		Strsql += "Descripcion" & vbCrLf

		Strsql += Cl_Informes.SelectGNivelesDoble(Forma.GrupoReporte, 3) & vbCrLf
		Strsql += "FROM (" & vbCrLf
		Strsql += StrSubQry & vbCrLf
		Strsql += ") AS Subquery" & vbCrLf
		Strsql += "GROUP BY" & vbCrLf
		Strsql += "Codigo, Descripcion" & vbCrLf
		Strsql += Cl_Informes.SelectGNivelesDoble(Forma.GrupoReporte, 3) & vbCrLf

		Return Strsql

	End Function
	Private Function SqlSubQryCuadreCaja(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim Caja As String


		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)

		'Base y Retiros

		Strsql = "Select Case When TblDetalleMovCaja.IntTipo = 0 Then TblDetalleMovCaja.IntValor Else 0 End As Base," & vbCrLf
		Strsql += "0 As Ventas," & vbCrLf
		Strsql += "0 As Cambio," & vbCrLf
		Strsql += "0 As Recaudos," & vbCrLf
		Strsql += " 0 As Egresos," & vbCrLf
		Strsql += "CASE When TblDetalleMovCaja.IntTipo = 1 Then TblDetalleMovCaja.IntValor Else 0 End As Retiros," & vbCrLf
		Strsql += "TblFormasdePago.IntIdFormaPago As Codigo," & vbCrLf
		Strsql += "TblFormasdepago.StrDescripcion As Descripcion" & vbCrLf

		Strsql += Cl_Informes.SelectGNivelesDoble(Forma.GrupoReporte, 1) & vbCrLf

		Strsql += "FROM TblMovimientosCaja" & vbCrLf
		Strsql += "INNER JOIN TblDetalleMovCaja On TblMovimientosCaja.IntIdRegistroCaja = TblDetalleMovCaja.IntIdRegCaja" & vbCrLf
		Strsql += "INNER JOIN TblDetalleMovCaja1 On TblDetalleMovCaja.IdDetReg = TblDetalleMovCaja1.IdDetReg" & vbCrLf
		Strsql += "INNER JOIN TblFormasdepago On TblDetalleMovCaja1.IntFormaPago = TblFormasdepago.IntidFormaPago" & vbCrLf
		Strsql += "INNER JOIN TblCajas On TblMovimientosCaja.StrIdCaja = TblCajas.StrIdCaja " & vbCrLf
		Strsql += "INNER JOIN TblUsuarios On TblDetalleMovCaja.StridUsuario = TblUsuarios.StrIdUsuario" & vbCrLf
		Strsql += "WHERE CAST(TblDetalleMovCaja.DatFecha As Date) = '" & Forma.Intervalo.FechaI.Text & "'" & vbCrLf

		StrCondicion = Forma.GrupoReporte.GetCondicion & vbCrLf

		Strsql += StrCondicion

		' Ventas

		Strsql += "UNION" & vbCrLf
		Strsql += "SELECT 0 AS Base," & vbCrLf
		Strsql += "--CASE WHEN TblFormasdePago.IntFpGrupo = 1" & vbCrLf
		Strsql += "--THEN TblDocumentosPago.IntValor - TblDocumentos.IntCambio" & vbCrLf
		Strsql += "(TblDocumentosPago.IntValor * TblTransacciones.IntOperacionDoc) AS Ventas," & vbCrLf
		'Strsql += "TblDocumentosPago.IntValor AS Ventas," & vbCrLf
		Strsql += "CASE WHEN ROW_NUMBER() OVER (PARTITION BY TblDocumentos.IntDocumento ORDER BY TblFormasdePago.IntFpGrupo) = 1 THEN" & vbCrLf
		Strsql += "CASE WHEN MAX(CASE WHEN TblFormasdePago.IntFpGrupo = 1 THEN 1 ELSE 0 END) OVER (PARTITION BY TblDocumentos.IntDocumento) = 1 THEN TblDocumentos.IntCambio" & vbCrLf
		Strsql += "ELSE TblDocumentos.IntCambio END " & vbCrLf
		Strsql += "ELSE 0 END AS Cambio," & vbCrLf
		Strsql += "0 AS Recaudos," & vbCrLf
		Strsql += "0 AS Egresos," & vbCrLf
		Strsql += "0 AS Retiros," & vbCrLf
		Strsql += "TblFormasdePago.IntIdFormaPago AS Codigo," & vbCrLf
		Strsql += "TblFormasdepago.StrDescripcion AS Descripcion" & vbCrLf

		Strsql += Cl_Informes.SelectGNivelesDoble(Forma.GrupoReporte, 1) & vbCrLf

		Strsql += "FROM TblDocumentosPago" & vbCrLf
		Strsql += "INNER JOIN TblDocumentos ON TblDocumentosPago.IntDocumento = TblDocumentos.IntDocumento AND TblDocumentosPago.IntTransaccion = TblDocumentos.IntTransaccion AND TblDocumentosPago.IntEmpresa = TblDocumentos.IntEmpresa " & vbCrLf
		Strsql += "INNER JOIN TblFormasdepago ON TblDocumentosPago.IntForPago = TblFormasdepago.IntidFormaPago" & vbCrLf
		Strsql += "INNER JOIN TblCajas ON	TblDocumentos.IntCaja = TblCajas.StrIdCaja" & vbCrLf
		Strsql += "INNER JOIN TblUsuarios ON TblDocumentos.StrUsuarioGra = TblUsuarios.StrIdUsuario" & vbCrLf
		Strsql += "INNER JOIN TblTransacciones ON TblDocumentosPago.IntTransaccion = TblTransacciones.IntIdTransaccion AND TblDocumentosPago.IntEmpresa = TblTransacciones.IntEmpresa" & vbCrLf
		Strsql += " WHERE DatFecha = '" & Forma.Intervalo.FechaI.Text & "'" & vbCrLf

		Strsql += StrCondicion

		'Recaudos y Egresos
		Strsql += "UNION" & vbCrLf
		Strsql += "SELECT 0 AS Base," & vbCrLf
		Strsql += "0 AS Ventas," & vbCrLf
		Strsql += "0 AS Cambio," & vbCrLf
		Strsql += "CASE WHEN TblTransacciones.IntCuadre = 1 THEN TblForPagos.IntValor ELSE 0 END AS Recaudos," & vbCrLf
		Strsql += "CASE WHEN TblTransacciones.IntCuadre = -1 THEN TblForPagos.IntValor ELSE 0 END AS Egresos," & vbCrLf
		Strsql += "0 AS Retiros," & vbCrLf
		Strsql += "TblFormasdePago.IntIdFormaPago AS Codigo," & vbCrLf
		Strsql += "TblFormasdepago.StrDescripcion AS Descripcion" & vbCrLf


		Strsql += Cl_Informes.SelectGNivelesDoble(Forma.GrupoReporte, 1) & vbCrLf

		Strsql += "FROM TblForPagos	" & vbCrLf
		Strsql += "INNER JOIN TblDocPagos ON TblForPagos.IntEmpresa = TblDocPagos.IntEmpresa AND TblForPagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo AND TblForPagos.IntRecibo = TblDocPagos.IntRecibo" & vbCrLf
		Strsql += "INNER JOIN TblTransacciones ON TblDocPagos.IntEmpresa = TblTransacciones.IntEmpresa AND TblDocPagos.IntTipoRecibo = TblTransacciones.IntIdTransaccion" & vbCrLf
		Strsql += "INNER JOIN TblMovimientosCaja ON TblForPagos.IntTurno = TblMovimientosCaja.IntIdRegistroCaja" & vbCrLf
		Strsql += "INNER JOIN TblFormasdePago ON TblForPagos.IntForPago = TblFormasdePago.IntIdFormaPago" & vbCrLf
		Strsql += "INNER JOIN TblCajas On TblMovimientosCaja.StrIdCaja = TblCajas.StrIdCaja" & vbCrLf
		Strsql += "INNER JOIN TblUsuarios On  TblDocPagos.StrUsuarioGra = TblUsuarios.StrIdUsuario" & vbCrLf

		Strsql += "WHERE TblDocPagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

		If StrCondicion.Contains("Caja") = False Then
			'	Strsql += "AND TblForPagos.IntTurno = " & Cl_FuncionesBD.GetCampoInteger("Select IntIdRegistroCaja from TblMovimientosCaja Where StrIdCaja = '" & Forma.GrupoReporte.GetValorCampo("Caja") & "' AND IntEstado = 1")
			Strsql += "AND TblForPagos.IntTurno > 0 " & vbCrLf
		End If
		Strsql += "AND DatFechaPago = '" & Forma.Intervalo.FechaI.Text & "'" & vbCrLf

		Strsql += StrCondicion & vbCrLf

		Return Strsql

	End Function
	Private Sub LlenarCamposGrupoCuadreCaja(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)

		Dim Pnivel As NivelReporte = Nothing
		Dim StrCampo As String = ""
		Dim StrCodigo As String = ""
		Dim StrDescripcion As String = ""
		Dim pBolNegrilla As Boolean
		Dim PBorde As Integer = 0
		Dim Campo(9) As String

		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 0
		Forma.GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo)



		StrCampo = Pnivel.CboNivel.Text
		If Len(StrCampo) = 0 Then
			Exit Sub
		End If

		PBorde = Pnivel.CboBorde.EditValue
		PintAlto = Pnivel.TxtAlto.EditValue
		Select Case StrCampo

			Case Else
				Select Case StrCampo
					Case "Caja"
						Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
						Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Case "Usuario"
						Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
						Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Case "FormaPago"
						Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
						Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Case Else
						Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

				End Select


				Informe.LlenarArr(VCampos(3), "Base", "Base" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "BaseImp" & PintNivel)
				Informe.LlenarArr(VCampos(4), "Ventas", "Ventas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "VentasImp" & PintNivel)
				Informe.LlenarArr(VCampos(5), "Cambio", "Cambio" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "VentasImp" & PintNivel)
				Informe.LlenarArr(VCampos(6), "Recaudos", "Recaudos" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "RecaudosImp" & PintNivel)


				Informe.LlenarArr(VCampos(7), "Egresos", "Egresos" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "RetirosImp" & PintNivel)
				Informe.LlenarArr(VCampos(8), "Retiros", "Retiros" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "RetirosImp" & PintNivel)
				Informe.LlenarArr(VCampos(9), "SaldoEnCaja", "SaldoEnCaja" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "RetirosImp" & PintNivel)


		End Select

		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
	End Sub
End Class
