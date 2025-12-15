Imports FworkHgi
Imports System.IO
Public Class Ctrl_IComisiones

	Private Forma As FrmIComisiones

	Dim StrCondicion As String = ""
	Dim IntExpresado As Long = 1
	Public Structure Relaciones
		Dim StrRelacion As String
		Dim BolRelacion As Boolean
	End Structure
	Dim RelTercero As Relaciones
	Dim RelTransaccion As Relaciones
	Dim RelTrPago As Relaciones
	Dim RelVendedor As Relaciones
    Dim RelZona As Relaciones
    Dim RelFpago As Relaciones
	Dim RelCiudad As Relaciones
	Dim RelDocumento As Relaciones
	Dim RelTipo As Relaciones

	Dim PintAlto As Integer
	Dim PintArr As Integer


	Sub New(ByVal _forma As FrmIComisiones)
		Forma = _forma
	End Sub



	''' <summary>
	''' Generar el respectivo informe
	''' </summary>
	''' <remarks></remarks>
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

				Case "Comisiones"
					ImprimirComisiones(Forma.GrupoReporte, Fuente, Tamano)
				Case "Comisiones FP"
					ImprimirComisionesFP(Forma.GrupoReporte, Fuente, Tamano)
				Case "Recaudo"
					ImprimirRecaudo(Forma.GrupoReporte, Fuente, Tamano)
				Case Else



			End Select


		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub



	Public Sub CargarComboLista(ByVal Pinforme As String)

		Select Case Pinforme

            Case "Comisiones", "Recaudo"
                ReDim Forma.GrupoReporte.ALista(7)
                Forma.GrupoReporte.ALista(0) = "Vendedor"
                Forma.GrupoReporte.ALista(1) = "Tercero"
                Forma.GrupoReporte.ALista(2) = "Documento"
                Forma.GrupoReporte.ALista(3) = "Tipo"
                Forma.GrupoReporte.ALista(4) = "Transaccion"
                Forma.GrupoReporte.ALista(5) = "Pago"
                Forma.GrupoReporte.ALista(6) = "Ciudad"
                Forma.GrupoReporte.ALista(7) = "Zona"
            Case "Comisiones FP"
                ReDim Forma.GrupoReporte.ALista(8)
                Forma.GrupoReporte.ALista(0) = "Ciudad"
                Forma.GrupoReporte.ALista(1) = "Documento"
                Forma.GrupoReporte.ALista(2) = "Fpago"
                Forma.GrupoReporte.ALista(3) = "Pago"
                Forma.GrupoReporte.ALista(4) = "Tercero"
                Forma.GrupoReporte.ALista(5) = "Tipo"
                Forma.GrupoReporte.ALista(6) = "Transaccion"
                Forma.GrupoReporte.ALista(7) = "Vendedor"
                Forma.GrupoReporte.ALista(8) = "Zona"




			Case Else
				Cl_FuncionesForms.NoInforme()
				ReDim Forma.GrupoReporte.ALista(0)

		End Select
	End Sub
	Private Sub SetRelaciones()
		Select Case Forma.Informe.CboInforme.Text
            Case "Comisiones", "Recaudo"

                RelTercero.StrRelacion = " INNER JOIN TblTerceros ON TblComisiones.StrTercero = TblTerceros.StrIdTercero "
                RelCiudad.StrRelacion = "LEFT JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad " & vbCrLf
                RelZona.StrRelacion = "LEFT JOIN TblZonas ON TblCiudades.StrZona = TblZonas.StrIdZona " & vbCrLf
                RelTransaccion.StrRelacion = " INNER JOIN TblTransacciones ON TblComisiones.IntEmpresa = TblTransacciones.IntEmpresa and TblComisiones.IntTransaccion = TblTransacciones.IntIdTransaccion "
                RelVendedor.StrRelacion = " INNER JOIN TblVendedores ON TblComisiones.StrVendedor = TblVendedores.StrIdVendedor "
                RelTipo.StrRelacion = " INNER JOIN TblTipos ON TblComisiones.StrTipo = TblTipos.StrIdTipo "

            Case "Comisiones FP"

                RelTercero.StrRelacion = " INNER JOIN TblTerceros ON TblComisiones.StrTercero = TblTerceros.StrIdTercero "
                RelCiudad.StrRelacion = "LEFT JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad " & vbCrLf
                RelZona.StrRelacion = "LEFT JOIN TblZonas ON TblCiudades.StrZona = TblZonas.StrIdZona " & vbCrLf
                RelTransaccion.StrRelacion = " INNER JOIN TblTransacciones ON TblComisiones.IntEmpresa = TblTransacciones.IntEmpresa and TblComisiones.IntTransaccion = TblTransacciones.IntIdTransaccion " & vbCrLf
                RelVendedor.StrRelacion = " INNER JOIN TblVendedores ON TblComisiones.StrVendedor = TblVendedores.StrIdVendedor " & vbCrLf
                RelTipo.StrRelacion = " INNER JOIN TblTipos ON TblComisiones.StrTipo = TblTipos.StrIdTipo " & vbCrLf
                RelFpago.StrRelacion = "INNER JOIN TblFormasdePago ON TblComisiones.IntFormaPago = TblFormasdePago.IntIdFormaPago " & vbCrLf

			Case Else


		End Select

	End Sub
	Public Sub EvaluarListas(ByVal PGruponivel As GruposReporte)
		IntExpresado = 1
		Select Case Forma.ExpresadoEn.Text
			Case "Miles"
				IntExpresado = 1000
			Case "Millones"
				IntExpresado = 1000000
		End Select

		EvaluarCampos(PGruponivel)

	End Sub
	Private Sub QuitaRelaciones()
		RelTransaccion.BolRelacion = False
		RelTrPago.BolRelacion = False
		RelTercero.BolRelacion = False
		RelDocumento.BolRelacion = False
		RelVendedor.BolRelacion = False
		RelTipo.BolRelacion = False
		RelCiudad.BolRelacion = False
		RelZona.BolRelacion = False
        RelFpago.BolRelacion = False

	End Sub
	Private Function EvaluarRelaciones() As String
		Dim Strsql As String = ""
		If RelTransaccion.BolRelacion Then
			Strsql = Strsql & RelTransaccion.StrRelacion
		End If
		If RelTrPago.BolRelacion Then
			Strsql = Strsql & RelTrPago.StrRelacion
		End If
		If RelTercero.BolRelacion Then
			Strsql = Strsql & RelTercero.StrRelacion
		End If
		If RelCiudad.BolRelacion Then
			Strsql = Strsql & RelCiudad.StrRelacion
		End If
		If RelZona.BolRelacion Then
			Strsql = Strsql & RelZona.StrRelacion
		End If
		If RelDocumento.BolRelacion Then
			Strsql = Strsql & RelDocumento.StrRelacion
		End If
		If RelVendedor.BolRelacion Then
			Strsql = Strsql & RelVendedor.StrRelacion
		End If
		If RelTipo.BolRelacion Then
			Strsql = Strsql & RelTipo.StrRelacion
		End If
        If RelFpago.BolRelacion Then
            Strsql = Strsql & RelFpago.StrRelacion
        End If
		Return Strsql

	End Function
	Private Sub EvaluarCampos(ByRef PGrupoReporte As GruposReporte)
		Dim j As Integer
		For j = 1 To PGrupoReporte.VItems
			PGrupoReporte.LimpiarCampos(j)
			If PGrupoReporte.AGrupoRep(j).Campo <> "" Then


				With PGrupoReporte.ACampos(j)
					Select Case Forma.Informe.CboInforme.Text
						Case "Comisiones", "Comisiones FP", "Recaudo"
							Select Case PGrupoReporte.AGrupoRep(j).Campo
								Case "Transaccion"
									.StrCampoC = " TblTransacciones.IntIdTransaccion "
									.StrCampoD = " TblTransacciones.StrDescripcion "
									'PDocumento1.BolRelacion = True
									RelTransaccion.BolRelacion = True
								Case "Documento"
									.StrCampoC = " TblComisiones.IntTransaccion "
									.StrCampoD = " TblComisiones.IntDocumento "
									.StrCampo1 = " TblDocumentos.IntPedido "
									.StrCampo2 = " TblComisiones.DatFechaDocumento "

									.StrCampo3 = " TblComisiones.DatFechaPago"
									.StrCampo4 = " TblComisiones.IntEdadDoc"
                                    RelDocumento.BolRelacion = True

                                Case "Fpago"
                                    .StrCampoC = " TblFormasdePago.IntIdFormaPago"
                                    .StrCampoD = " TblFormasdePago.StrDescripcion "
                                    RelFpago.BolRelacion = True

								Case "TrPago"
									.StrCampoC = " TblTransacciones_P.IntIdTransaccion "
									.StrCampoD = " TblTransacciones_P.StrDescripcion "
									'PDocumento.BolRelacion = True
									RelTrPago.BolRelacion = True
								Case "Pago1"
									.StrCampoC = " TblDetallePagos.IntTipoRecibo "
									.StrCampoD = " TblDetallePagos.IntRecibo "
									.StrCampoC = " TblDocPagos.IntTipoRecibo "
									.StrCampoD = " TblDocPagos.IntRecibo "
									.StrCampo1 = " TblDocPagos.DatFecha "
									.StrCampo2 = " TblDocPagos.DatFechaPago"

								Case "Pago"
									.StrCampoC = " TblComisiones.IntTipoRecibo "
									.StrCampoD = " TblComisiones.IntRecibo "
									.StrCampo1 = " TblComisiones.DatFechaDocumento "
									.StrCampo2 = " TblComisiones.DatFechaPago"
									.StrCampo3 = " TblComisiones.IntEdadDoc"
									RelDocumento.BolRelacion = True

								Case "Tercero"
									.StrCampoC = " TblTerceros.StrIdTercero "
									.StrCampoD = " TblTerceros.StrNombre "
									RelTercero.BolRelacion = True


								Case "Vendedor"
									.StrCampoC = " TblVendedores.StrIdVendedor "
									.StrCampoD = " TblVendedores.StrNombre "
									RelVendedor.BolRelacion = True
								Case "Tipo"
									.StrCampoC = " TblTipos.StrIdTipo "
									.StrCampoD = " TblTipos.StrDescripcion "
									RelTipo.BolRelacion = True

								Case "Ciudad"
									.StrCampoC = "TblCiudades.StrIdCiudad" & vbCrLf
									.StrCampoD = "TblCiudades.StrDescripcion" & vbCrLf
									RelTercero.BolRelacion = True
									RelCiudad.BolRelacion = True
								Case "Zona"
									.StrCampoC = "TblZonas.StrIdZona" & vbCrLf
									.StrCampoD = "TblZonas.StrDescripcion" & vbCrLf
									RelTercero.BolRelacion = True
									RelCiudad.BolRelacion = True
									RelZona.BolRelacion = True
								Case ""
								Case Else

									Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)



							End Select

						Case Else
					End Select

				End With
				PGrupoReporte.ValidaCamposSel(j, Forma.Informe)
			End If

		Next
	End Sub



	Private Sub ImprimirComisiones(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String = ""
		Dim PstrCaracteristicas As String = ""
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Dim VCampos(23) As Cl_VariablesGlobales.CamposInf

		Forma.GrupoReporte.ValidaGrupos()
		Informe.SetAnchoCampo(VCampos, 1, 20)
		Informe.SetAnchoCampo(VCampos, 2, 60)
		Informe.SetAnchoCampo(VCampos, 3, 60)
		Informe.SetAnchoCampo(VCampos, 4, 70)
		Informe.SetAnchoCampo(VCampos, 5, 70)
		Informe.SetAnchoCampo(VCampos, 6, 40)
		Informe.SetAnchoCampo(VCampos, 7, 80)
		Informe.SetAnchoCampo(VCampos, 8, 70)
		Informe.SetAnchoCampo(VCampos, 9, 60)
		Informe.SetAnchoCampo(VCampos, 10, 70)
		Informe.SetAnchoCampo(VCampos, 11, 70)
		Informe.SetAnchoCampo(VCampos, 12, 60)
		Informe.SetAnchoCampo(VCampos, 13, 70)

		Informe.SetAnchoCampo(VCampos, 21, 70)
		Informe.SetAnchoCampo(VCampos, 22, 360)
		Informe.SetAnchoCampo(VCampos, 23, 10)

		StrSql = SqlComisiones(Forma.GrupoReporte)


		PstrInforme = Forma.Informe.Titulo.Text

		PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
		PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82
		'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento" Or PGruponivel.Nivel4.CboNivel.Text = "Tipo") Then
		If PGrupoReporte.MuestraDetalle("Documento") Or PGrupoReporte.MuestraDetalle("Tipo") Then
			Informe.LlenarArr(VCampos(1), "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(2), "DOC", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(3), "PEDIDO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(4), "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(5), "PAGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(6), "EDAD", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Else
			Informe.LlenarArr(VCampos(21), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(22), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(6), "", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End If
		Informe.LlenarArr(VCampos(7), "RECAUDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(8), "BASE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(9), "PR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(10), "COMISION", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(11), "VENTAS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(12), "PV", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(13), "COMISION", "COMISION1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
		Informe.StrScript += "Private VGComPagos as Double = 0" & vbCrLf
		Informe.StrScript += "Private VGPagos as Double = 0" & vbCrLf
		Informe.StrScript += "Private VGComVentas as Double = 0" & vbCrLf
		Informe.StrScript += "Private VGVentas as Double = 0" & vbCrLf
		Dim i As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoComisiones(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j


		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(5), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(7), "ValRecaudos", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(8), "VrDocumento", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(9), "ReteFte", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(10), "ComRecaudos", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(11), "ValVentas", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(12), "Otro", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(13), "ComVentas", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Informe.CrearTotal("Total", 5, Informe.ACampos)

		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlComisiones(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim Tipo As Byte = 0
		Dim DatFechaI As Date
		Dim DatFechaF As Date

		Select Case Forma.Intervalo.OptIntervalo.EditValue
			Case "Periodo"
				DatFechaI = Cl_VariablesGlobales.FechaInicial
				DatFechaF = Cl_VariablesGlobales.FechaFinal
			Case "Rango"
				DatFechaI = Forma.Intervalo.FechaI.EditValue
				DatFechaF = Forma.Intervalo.FechaF.EditValue
			Case "Fecha"
				DatFechaI = Forma.Intervalo.FechaF.EditValue
				DatFechaF = Forma.Intervalo.FechaF.EditValue

		End Select


		Call Cl_FuncionesBD.CalculaComisiones(DatFechaI, DatFechaF, Tipo, Forma.ChkFiltro1.Checked, Forma.ChkFiltro2.Checked, Forma.Informe.CboInforme.Text)

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)

		StrCondicion = "Where TblComisiones.Inttransaccion  = TblComisiones.Inttransaccion" & vbCrLf
		StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion & vbCrLf
		Strsql = "SELECT  Sum(TblComisiones.IntCantRecaudos) as CanRecaudos" & vbCrLf
		Strsql += ",sum(TblComisiones.IntValorRecaudos) as ValRecaudos" & vbCrLf
		Strsql += ",Sum(TblComisiones.IntComisionRecaudos) as ComRecaudos" & vbCrLf
		Strsql += ",Sum(TblComisiones.IntDescuentos) as Descuentos" & vbCrLf
		Strsql += ",Sum(TblComisiones.IntVrDocumento) as VrDocumento" & vbCrLf
		Strsql += ",Case when TblComisiones.IntVrDocumento<= 0 then 0 else TblComisiones.IntComisionRecaudos/TblComisiones.IntVrDocumento end as PorRec" & vbCrLf
		Strsql += ",Sum(TblComisiones.IntCantVentas) as CanVentas" & vbCrLf
		Strsql += ",Sum(TblComisiones.IntValorVentas) as ValVentas" & vbCrLf
		Strsql += ",Sum(TblComisiones.IntComisionVentas) as ComVentas" & vbCrLf
		Strsql += ",Sum(Case when TblComisiones.IntValorVentas= 0 then 0 Else TblComisiones.IntComisionVentas/TblComisiones.IntValorVentas end) as PorVen" & vbCrLf
		Strsql += ",Min(TblComisiones.IntEdadDoc) as EdadDoc" & vbCrLf
		Strsql += ",Min(TblComisiones.DatFechaDocumento) as FechaDoc" & vbCrLf
		Strsql += ",Min(TblComisiones.DatFechaPago) as FechaPago" & vbCrLf
		Strsql += ",Min(TblComisiones.IntPorIva) as PorIva" & vbCrLf





		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "FROM TblComisiones" & vbCrLf
		Strsql += "LEFT  JOIN TblDocumentos ON TblComisiones.IntEmpresa = TblDocumentos.IntEmpresa  And TblComisiones.IntTransaccion = TblDocumentos.IntTransaccion And TblComisiones.IntDocumento = TblDocumentos.IntDocumento"
		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY TblComisiones.IntParticipa" & vbCrLf
		Strsql += ", TblComisiones.IntComisionRecaudos" & vbCrLf
		Strsql += ", TblComisiones.IntVrDocumento" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf



		Return Strsql

	End Function
	Private Sub LlenarCamposGrupoComisiones(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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


		If Len(Pnivel.CboNivel.Text) = 0 Then
			Exit Sub
		End If

		StrCampo = Pnivel.CboNivel.Text
		PBorde = Pnivel.CboBorde.EditValue
		PintAlto = Pnivel.TxtAlto.EditValue
		Select Case StrCampo
            Case "Documento", "Pago", "Tipo"

                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				If StrCampo = "Documento" Then
					Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				End If

				Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


				Informe.LlenarArr(VCampos(6), Campo(4), PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                If pBolNegrilla = False Then
                    Informe.LlenarArr(VCampos(9), "PorRec", "PorRec" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoPorcentaje, False, "PorRecImp" & PintNivel)
                    Informe.LlenarArr(VCampos(12), "PorVen", "PorVen" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoPorcentaje, False, "PorVenImp" & PintNivel)
                End If
            Case Else

                Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		End Select

		Informe.LlenarArr(VCampos(7), "ValRecaudos", "ValRecaudos" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(8), "VrDocumento", "VrDocumento" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "VrDocumentoImp" & PintNivel)
		Informe.StrScript += "Private Sub VrDocumentoImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		Informe.StrScript += "  Try" & vbCrLf
		Informe.StrScript += "    VGPagos = Convert.ToDouble(Sender.text)" & vbCrLf
		Informe.StrScript += "  Catch ex As Exception" & vbCrLf
		Informe.StrScript += "    VGPagos = 0" & vbCrLf
		Informe.StrScript += "  End Try" & vbCrLf
		Informe.StrScript += "End Sub" & vbCrLf


		Informe.LlenarArr(VCampos(10), "ComRecaudos", "ComRecaudos" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "ComRecaudosImp" & PintNivel)
		Informe.StrScript += "Private Sub ComRecaudosImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		Informe.StrScript += "  Try" & vbCrLf
		Informe.StrScript += "    VGComPagos = Convert.ToDouble(Sender.text)" & vbCrLf
		Informe.StrScript += "  Catch ex As Exception" & vbCrLf
		Informe.StrScript += "    VGComPagos = 0" & vbCrLf
		Informe.StrScript += "  End Try" & vbCrLf
		Informe.StrScript += "End Sub" & vbCrLf

		'Informe.LlenarArr(VCampos(10), "ValVentas", "ValVentas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(11), "ValVentas", "ValVentas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "ValVentasImp" & PintNivel)
		Informe.StrScript += "Private Sub ValVentasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		Informe.StrScript += "  Try" & vbCrLf
		Informe.StrScript += "    VGVentas = Convert.ToDouble(Sender.text)" & vbCrLf
		Informe.StrScript += "  Catch ex As Exception" & vbCrLf
		Informe.StrScript += "    VGVentas = 0" & vbCrLf
		Informe.StrScript += "  End Try" & vbCrLf
		Informe.StrScript += "End Sub" & vbCrLf



		'Informe.LlenarArr(VCampos(11), "PorVen", "PorVen" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(12), "ComVentas", "ComVentas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(13), "ComVentas", "ComVentas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "ComVentasImp" & PintNivel)
		Informe.StrScript += "Private Sub ComVentasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		Informe.StrScript += "  Try" & vbCrLf
		Informe.StrScript += "    VGComVentas = Convert.ToDouble(Sender.text)" & vbCrLf
		Informe.StrScript += "  Catch ex As Exception" & vbCrLf
		Informe.StrScript += "    VGComVentas = 0" & vbCrLf
		Informe.StrScript += "  End Try" & vbCrLf
		Informe.StrScript += "End Sub" & vbCrLf

		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)

	End Sub
	''' <summary>
	''' Llena el informe de comisiones por Forma de Pago
	''' </summary>
	''' <param name="Informe"></param>
	''' <param name="PGruposReporte"></param>
	''' <param name="PintNivel"></param>
	''' <param name="PintArr"></param>
	''' <param name="PintAlto"></param>
	''' <param name="Pfuente"></param>
	''' <param name="Ptamano"></param>
	''' <param name="VCampos"></param>
	''' <remarks></remarks>
	Private Sub LlenarCamposGrupoComisionesFP(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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


		If Len(Pnivel.CboNivel.Text) = 0 Then
			Exit Sub
		End If

		StrCampo = Pnivel.CboNivel.Text
		PBorde = Pnivel.CboBorde.EditValue
		PintAlto = Pnivel.TxtAlto.EditValue
		Select Case StrCampo
			Case "Documento", "Pago"

				Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				If StrCampo = "Documento" Then
					Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				End If

				Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


				Informe.LlenarArr(VCampos(6), Campo(4), PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

			Case Else

				Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End Select

		Informe.LlenarArr(VCampos(13), "TotalCom", "TotalCom" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "TotalComision" & PintNivel)
		Informe.StrScript += "Private Sub TotalComision" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		Informe.StrScript += "  Try" & vbCrLf
		Informe.StrScript += "   Valor = VGComPagos + VGComVentas" & vbCrLf
		Informe.StrScript += "  Catch ex As Exception" & vbCrLf
		Informe.StrScript += "    Valor = 0" & vbCrLf
		Informe.StrScript += "  End Try" & vbCrLf
		Informe.StrScript += "End Sub" & vbCrLf

		Informe.LlenarArr(VCampos(11), "VrPago", "VrPago" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "VrDocumentoImp" & PintNivel)
		Informe.StrScript += "Private Sub VrPagoImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		Informe.StrScript += "  Try" & vbCrLf
		Informe.StrScript += "    VGPagos = Convert.ToDouble(Sender.text)" & vbCrLf
		Informe.StrScript += "  Catch ex As Exception" & vbCrLf
		Informe.StrScript += "    VGPagos = 0" & vbCrLf
		Informe.StrScript += "  End Try" & vbCrLf
		Informe.StrScript += "End Sub" & vbCrLf


		Informe.LlenarArr(VCampos(7), "ValRecaudos", "ValRecaudos" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(8), "VrDocumento", "VrDocumento" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "VrDocumentoImp" & PintNivel)
		Informe.StrScript += "Private Sub VrDocumentoImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		Informe.StrScript += "  Try" & vbCrLf
		Informe.StrScript += "    VGPagos = Convert.ToDouble(Sender.text)" & vbCrLf
		Informe.StrScript += "  Catch ex As Exception" & vbCrLf
		Informe.StrScript += "    VGPagos = 0" & vbCrLf
		Informe.StrScript += "  End Try" & vbCrLf
		Informe.StrScript += "End Sub" & vbCrLf


		Informe.LlenarArr(VCampos(9), "ComRecaudos", "ComRecaudos" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "ComRecaudosImp" & PintNivel)
		Informe.StrScript += "Private Sub ComRecaudosImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		Informe.StrScript += "  Try" & vbCrLf
		Informe.StrScript += "    VGComPagos = Convert.ToDouble(Sender.text)" & vbCrLf
		Informe.StrScript += "  Catch ex As Exception" & vbCrLf
		Informe.StrScript += "    VGComPagos = 0" & vbCrLf
		Informe.StrScript += "  End Try" & vbCrLf
		Informe.StrScript += "End Sub" & vbCrLf

		Informe.LlenarArr(VCampos(10), "ValVentas", "ValVentas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "ValVentasImp" & PintNivel)
		Informe.StrScript += "Private Sub ValVentasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		Informe.StrScript += "  Try" & vbCrLf
		Informe.StrScript += "    VGVentas = Convert.ToDouble(Sender.text)" & vbCrLf
		Informe.StrScript += "  Catch ex As Exception" & vbCrLf
		Informe.StrScript += "    VGVentas = 0" & vbCrLf
		Informe.StrScript += "  End Try" & vbCrLf
		Informe.StrScript += "End Sub" & vbCrLf

		Informe.LlenarArr(VCampos(12), "ComVentas", "ComVentas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "ComVentasImp" & PintNivel)
		Informe.StrScript += "Private Sub ComVentasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		Informe.StrScript += "  Try" & vbCrLf
		Informe.StrScript += "    VGComVentas = Convert.ToDouble(Sender.text)" & vbCrLf
		Informe.StrScript += "  Catch ex As Exception" & vbCrLf
		Informe.StrScript += "    VGComVentas = 0" & vbCrLf
		Informe.StrScript += "  End Try" & vbCrLf
		Informe.StrScript += "End Sub" & vbCrLf

		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)

	End Sub

	''' <summary>
	''' Informe de comisiones por Forma de Pago
	''' </summary>
	''' <param name="PGrupoReporte"></param>
	''' <param name="PFuente"></param>
	''' <param name="PTamano"></param>
	''' <remarks></remarks>
	Private Sub ImprimirComisionesFP(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Dim VCampos(23) As Cl_VariablesGlobales.CamposInf

		Forma.GrupoReporte.ValidaGrupos()
		Informe.SetAnchoCampo(VCampos, 1, 30)
		Informe.SetAnchoCampo(VCampos, 2, 80)
		Informe.SetAnchoCampo(VCampos, 3, 50)
		Informe.SetAnchoCampo(VCampos, 4, 80)
		Informe.SetAnchoCampo(VCampos, 5, 60)
		Informe.SetAnchoCampo(VCampos, 6, 0)
		Informe.SetAnchoCampo(VCampos, 7, 70)
		Informe.SetAnchoCampo(VCampos, 8, 80)
		Informe.SetAnchoCampo(VCampos, 9, 80)
		Informe.SetAnchoCampo(VCampos, 10, 80)
		Informe.SetAnchoCampo(VCampos, 11, 60)
		Informe.SetAnchoCampo(VCampos, 12, 70)
		Informe.SetAnchoCampo(VCampos, 13, 60)

		Informe.SetAnchoCampo(VCampos, 21, 70)
		Informe.SetAnchoCampo(VCampos, 22, 140)
		Informe.SetAnchoCampo(VCampos, 23, 70)


		StrSql = SqlComisionesFP(Forma.GrupoReporte)


		PstrInforme = Forma.Informe.Titulo.Text

		PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
		PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82
		If PGrupoReporte.MuestraDetalle("Documento") Or PGrupoReporte.MuestraDetalle("Tipo") Then
			Informe.LlenarArr(VCampos(1), "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(2), "DOC", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(3), "", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(4), "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(5), "PAGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(6), "EDAD", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Else
			Informe.LlenarArr(VCampos(21), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(22), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(6), "", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End If
		Informe.LlenarArr(VCampos(7), "RECAUDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(8), "BASE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(9), "COMISION", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(10), "VENTAS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(11), "BASE", "BASE1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(12), "COMISION", "COMISION1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(13), "Total", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
		Informe.StrScript += "Private VGComPagos as Double = 0" & vbCrLf
		Informe.StrScript += "Private VGPagos as Double = 0" & vbCrLf
		Informe.StrScript += "Private VGComVentas as Double = 0" & vbCrLf
		Informe.StrScript += "Private VGVentas as Double = 0" & vbCrLf
		Dim i As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoComisionesFP(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j


		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(23), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(7), "ValRecaudos", "ValRecaudos", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(8), "VrDocumento", "VrDocumento", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(9), "ComRecaudos", "ComRecaudos", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(10), "ValVentas", "ValVentas", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(11), "VrPago", "VrPago", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(12), "ComVentas", "ComVentas", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(13), "TotalCom", "TotalCom", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.CrearTotal("Total", 5, Informe.ACampos)

		Informe.MostrarInformeScript()
	End Sub
	''' <summary>
	''' Calculo de comisiones por Forma de Pago
	''' </summary>
	''' <param name="PFechaI">Fecha inicial</param>
	''' <param name="PFechaF">Fecha final</param>
	''' <remarks></remarks>
	Public Sub CalculaComisionesVentasFP(ByVal PFechaI As Date, ByVal PFechaF As Date)
		Dim StrCondicion As String
		Dim Strsql As String
		Dim cmd As New Cl_EjecutarSQL
		Dim i As Integer
		Dim j As Integer
		Dim valor As Double
		Dim Base As Double
		Dim retencion As Double
		Dim Comision As Double
		Dim ForPago As Double
		Dim porcomision As Double
		Dim basecomision As Double
		Dim valorcomision As Double
		Dim dt As DataTable = New DataTable()

		Strsql = "Delete  from tblcomisiones"
		Cl_Funciones.EjecutaInstruccion(Strsql, 1)


		If Forma.ChkFiltro1.Checked Then

			StrCondicion = "Where tblDocumentos.intempresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrCondicion += "And TblDocumentos.DatFecha >= '" & PFechaI & "'" & vbCrLf
			StrCondicion += "And TblDocumentos.DatFecha <= '" & PFechaF & "'" & vbCrLf

			Strsql = "SELECT TblDocumentosPago.IntEmpresa, TblDocumentosPago.IntTransaccion, TblDocumentosPago.IntDocumento" & vbCrLf
			Strsql += " , TblDocumentosPago.IntForPago, TblFormasdePago.StrDescripcion, SUM (TblDocumentosPago.IntValor) AS IntValor, SUM (TblDocumentos.IntNeto) as Neto" & vbCrLf
			Strsql += ", TblFormasdePago.IntComision, TblFormasdePago.IntRetencion, TblFormasdePago.IntFpGrupo,TblDocumentos.StrTercero" & vbCrLf
			Strsql += " ,TblDocumentos.DatFecha, TblDocumentos.StrDVendedor, TblParametrosComisionFPago.IntComision AS porcomision" & vbCrLf
			Strsql += " ,SUM (TblDocumentos.IntCambio) as Cambio" & vbCrLf
			Strsql += "FROM TblDocumentosPago" & vbCrLf
			Strsql += "INNER JOIN TblFormasdePago ON TblDocumentosPago.IntForPago = TblFormasdePago.IntIdFormaPago " & vbCrLf
			Strsql += "INNER JOIN TblDocumentos ON TblDocumentosPago.IntEmpresa = TblDocumentos.IntEmpresa AND TblDocumentosPago.IntTransaccion = TblDocumentos.IntTransaccion AND TblDocumentosPago.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
			Strsql += "INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa AND TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
			Strsql += "INNER JOIN TblParametrosComisionFPago ON TblDocumentosPago.IntForPago = TblParametrosComisionFPago.IntFormaPago AND TblDocumentos.StrDVendedor=TblParametrosComisionFPago.StrVendedor" & vbCrLf
			Strsql += StrCondicion
			'tipo factura
			Strsql += "And IntCausacion=1" & vbCrLf
			Strsql += "And TblParametrosComisionFPago.StrTipo=1" & vbCrLf
			Strsql += " GROUP BY TblDocumentosPago.IntEmpresa, TblDocumentosPago.IntTransaccion, TblDocumentosPago.IntDocumento" & vbCrLf
			Strsql += " , TblDocumentosPago.IntForPago, TblFormasdePago.StrDescripcion " & vbCrLf
			Strsql += ", TblFormasdePago.IntComision, TblFormasdePago.IntRetencion, TblFormasdePago.IntFpGrupo,TblDocumentos.StrTercero" & vbCrLf
			Strsql += " ,TblDocumentos.DatFecha, TblDocumentos.StrDVendedor, TblParametrosComisionFPago.IntComision " & vbCrLf

			dt = cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			If dt.Rows.Count > 0 Then

				For i = 0 To dt.Rows.Count - 1
					If dt.Rows(i)("IntForPago") = "1" Then
						Dim Cambio As Double = dt.Rows(i)("Cambio")
						Base = dt.Rows(i)("IntValor") - Cambio
						valor = Base / (1 + Cl_VariablesGlobales.TarIvaTarifa)
					Else
						valor = dt.Rows(i)("IntValor") / (1 + Cl_VariablesGlobales.TarIvaTarifa)
					End If

					retencion = dt.Rows(i)("IntRetencion")
					Comision = dt.Rows(i)("IntComision")
					ForPago = dt.Rows(i)("IntForPago")
					porcomision = dt.Rows(i)("porcomision")

					basecomision = valor - (valor * retencion) - (valor * Comision)

					valorcomision = basecomision * porcomision

					Strsql = "INSERT INTO TblComisiones ( TblDetalleDocumentos.IntEmpresa,StrTercero, IntTipoRecibo, IntRecibo, IntTransaccion,IntDocumento, StrVendedor, IntConcepto, StrTipo, IntFormaPago, IntVrPago1, IntValorVentas,IntPorComisionVentas,IntComisionVentas,DatFechaDocumento )" & vbCrLf
					Strsql += "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					Strsql += ",'" & dt.Rows(i)("StrTercero") & "'" & vbCrLf
					Strsql += ",0" & vbCrLf
					Strsql += ",0" & vbCrLf
					Strsql += ",'" & dt.Rows(i)("IntTransaccion") & "'" & vbCrLf
					Strsql += "," & dt.Rows(i)("IntDocumento") & vbCrLf
					Strsql += ",'" & dt.Rows(i)("StrDVendedor") & "'" & vbCrLf
					Strsql += ",6" & vbCrLf
					Strsql += ",1" & vbCrLf
					Strsql += "," & dt.Rows(i)("IntForPago") & vbCrLf
					Strsql += "," & basecomision & vbCrLf
					If dt.Rows(i)("IntForPago") = "1" Then
						Strsql += "," & Base & vbCrLf
					Else
						Strsql += "," & dt.Rows(i)("IntValor") & vbCrLf
					End If
					Strsql += "," & porcomision & vbCrLf
					Strsql += "," & valorcomision & vbCrLf
					Strsql += ",'" & dt.Rows(i)("datFecha") & "'" & vbCrLf

					Cl_Funciones.EjecutaInstruccion(Strsql, 1)

				Next
			End If

			'Consulta de Notas Credito
			Dim cmdNota As New Cl_EjecutarSQL

			Strsql = "SELECT TblTerceros.StrIdTercero as StrTercero, TblDocumentos.IntTransaccion, TblDocumentos.IntDocumento" & vbCrLf
			Strsql += " , TblDocumentos.StrDVendedor, (Sum(TblDetalleDocumentos.IntValorTotal) - Sum(TblDetalleDocumentos.IntValorDescuento)) * -1 as IntValor" & vbCrLf
			Strsql += ", TblDocumentos.datFecha" & vbCrLf
			Strsql += "FROM TblDetalleDocumentos" & vbCrLf
			Strsql += "INNER JOIN TblDocumentos ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa And TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion And TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
			Strsql += "INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa AND TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
			Strsql += "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
			Strsql += "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
			Strsql += StrCondicion
			Strsql += "And TblTransacciones.IntRevCartera = 1" & vbCrLf
			Strsql += "And TblTransacciones.IntTipoPago = 1" & vbCrLf
			Strsql += "GROUP BY TblTerceros.StrIdTercero, TblDocumentos.IntTransaccion, TblDocumentos.IntDocumento, TblDocumentos.StrDVendedor,TblDocumentos.datFecha" & vbCrLf

			Dim dt1 As DataTable = cmdNota.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			If dt1.Rows.Count > 0 Then

				Dim cmdDato As New Cl_EjecutarSQL
				For j = 0 To dt1.Rows.Count - 1

					Strsql = "Select TblFormasdePago.IntComision, TblFormasdePago.IntRetencion, TblFormasdePago.IntFpGrupo,TblParametrosComisionFPago.IntComision AS porcomision" & vbCrLf
					Strsql += ",TblParametrosComisionFPago.IntFormaPago " & vbCrLf
					Strsql += "FROM TblDocumentos" & vbCrLf
					Strsql += "inner join TblParametrosComisionFPago on TblParametrosComisionFPago.StrVendedor=TblDocumentos.StrDVendedor" & vbCrLf
					Strsql += "inner join TblFormasdePago on TblFormasdePago.IntIdFormaPago=TblParametrosComisionFPago.IntFormaPago" & vbCrLf
					Strsql += "Where tblDocumentos.intempresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					Strsql += "and TblFormasdePago.IntFpGrupo=1" & vbCrLf
					Strsql += " and TblParametrosComisionFPago.StrTipo=1" & vbCrLf
					Strsql += "and IntTransaccion='" & dt1.Rows(j)("IntTransaccion") & "'" & vbCrLf
					Strsql += "and IntDocumento=" & dt1.Rows(j)("IntDocumento") & vbCrLf

					Dim dt2 As DataTable = cmdDato.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

					If dt2.Rows.Count > 0 Then

						For i = 0 To dt2.Rows.Count - 1
							valor = dt1.Rows(j)("IntValor") / (1 + Cl_VariablesGlobales.TarIvaTarifa)
							retencion = 0
							Comision = 0
							ForPago = 1
							porcomision = dt2.Rows(i)("porcomision")

							basecomision = valor - (valor * retencion) - (valor * Comision)

							valorcomision = (basecomision * porcomision)

							Strsql = "INSERT INTO TblComisiones ( TblDetalleDocumentos.IntEmpresa,StrTercero, IntTipoRecibo, IntRecibo, IntTransaccion,IntDocumento, StrVendedor, IntConcepto, StrTipo, IntFormaPago, IntVrPago1, IntValorVentas,IntPorComisionVentas,IntComisionVentas,DatFechaDocumento )" & vbCrLf
							Strsql += "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
							Strsql += ",'" & dt1.Rows(j)("StrTercero") & "'" & vbCrLf
							Strsql += ",0" & vbCrLf
							Strsql += ",0" & vbCrLf
							Strsql += ",'" & dt1.Rows(j)("IntTransaccion") & "'" & vbCrLf
							Strsql += "," & dt1.Rows(j)("IntDocumento") & vbCrLf
							Strsql += ",'" & dt1.Rows(j)("StrDVendedor") & "'" & vbCrLf
							Strsql += ",6" & vbCrLf
							Strsql += ",0" & vbCrLf
							Strsql += "," & dt2.Rows(i)("IntFormaPago") & vbCrLf
							Strsql += "," & basecomision & vbCrLf
							Strsql += "," & dt1.Rows(j)("IntValor") & vbCrLf
							Strsql += "," & porcomision & vbCrLf
							Strsql += "," & valorcomision & vbCrLf
							Strsql += ",'" & dt1.Rows(j)("datFecha") & "'" & vbCrLf

							Cl_Funciones.EjecutaInstruccion(Strsql, 1)

						Next
					End If
				Next
			End If
		End If

		If Forma.ChkFiltro2.Checked Then

            StrCondicion = "Where TblDocPagos.intempresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrCondicion += "And TblDocPagos.DatFechaPago >= '" & PFechaI & "'" & vbCrLf
			StrCondicion += "And TblDocPagos.DatFechaPago <= '" & PFechaF & "'" & vbCrLf

            Strsql = "SELECT TblForPagos.IntEmpresa,TblForPagos.IntTipoRecibo,TblForPagos.IntRecibo" & vbCrLf
			Strsql += " , TblForPagos.IntForPago, TblFormasdePago.StrDescripcion, " & vbCrLf
			Strsql += " sum (Case when TblForPagos.IntNaturaleza=2 then TblForPagos.IntValor * -1 else TblForPagos.IntValor end) as  'IntValor'" & vbCrLf
            Strsql += ",TblDocPagos.DatFechaPago" & vbCrLf
            Strsql += ",0 as IntTransaccion" & vbCrLf
            Strsql += ",0 as IntDocumento" & vbCrLf
            Strsql += ", TblFormasdePago.IntComision, TblFormasdePago.IntRetencion, TblFormasdePago.IntFpGrupo,TblDocPagos.StrTercero" & vbCrLf
            Strsql += " ,TblDocPagos.DatFecha, TblDocPagos.StrVendedor, TblParametrosComisionFPago.IntComision AS porcomision" & vbCrLf
			Strsql += "FROM TblForPagos" & vbCrLf
			Strsql += "INNER JOIN TblFormasdePago ON TblForPagos.IntForPago = TblFormasdePago.IntIdFormaPago " & vbCrLf
			Strsql += "INNER JOIN TblDocPagos ON TblForPagos.IntEmpresa = TblDocPagos.IntEmpresa AND TblForPagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo AND  TblForPagos.IntRecibo = TblDocPagos.IntRecibo " & vbCrLf
            'Strsql += "INNER JOIN TblDetallePagos ON TblDocPagos.IntEmpresa = TblDetallePagos.IntEmpresa AND TblDocPagos.IntTipoRecibo = TblDetallePagos.IntTipoRecibo AND TblDocPagos.IntRecibo = TblDetallePagos.IntRecibo " & vbCrLf
            'Strsql += "INNER JOIN TblDocumentos ON TblDetallePagos.IntEmpresa = TblDocumentos.IntEmpresa AND TblDetallePagos.IntTransaccion = TblDocumentos.IntTransaccion AND TblDetallePagos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
			Strsql += "INNER JOIN TblTransacciones ON TblDocPagos.IntEmpresa = TblTransacciones.IntEmpresa AND TblDocPagos.IntTipoRecibo = TblTransacciones.IntIdTransaccion" & vbCrLf
            Strsql += "INNER JOIN TblParametrosComisionFPago ON TblForPagos.IntForPago = TblParametrosComisionFPago.IntFormaPago  AND TblDocPagos.StrVendedor=TblParametrosComisionFPago.StrVendedor " & vbCrLf
			Strsql += StrCondicion
			'tipo Pagos
			Strsql += "And IntCausacion=2" & vbCrLf
            Strsql += "And TblTransacciones.IntComision = 1" & vbCrLf
            Strsql += "And TblParametrosComisionFPago.StrTipo=2" & vbCrLf
            Strsql += " GROUP BY  TblForPagos.IntEmpresa,TblForPagos.IntTipoRecibo,TblForPagos.IntRecibo" & vbCrLf
            Strsql += ", TblForPagos.IntForPago, TblFormasdePago.StrDescripcion ,TblDocPagos.DatFechaPago,  TblFormasdePago.IntComision, TblFormasdePago.IntRetencion, TblFormasdePago.IntFpGrupo,TblDocPagos.StrTercero" & vbCrLf
            Strsql += ",TblDocPagos.DatFecha, TblDocPagos.StrVendedor, TblParametrosComisionFPago.IntComision"

			dt = cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			If dt.Rows.Count > 0 Then

				For i = 0 To dt.Rows.Count - 1

					valor = dt.Rows(i)("IntValor") / (1 + Cl_VariablesGlobales.TarIvaTarifa)
					retencion = dt.Rows(i)("IntRetencion")
					Comision = dt.Rows(i)("IntComision")
					ForPago = dt.Rows(i)("IntForPago")
					porcomision = dt.Rows(i)("porcomision")

					basecomision = valor - (valor * retencion) - (valor * Comision)

					valorcomision = basecomision * porcomision

                    Strsql = "INSERT INTO TblComisiones (IntEmpresa,StrTercero, IntTipoRecibo, IntRecibo,IntTransaccion,IntDocumento,  StrVendedor, IntConcepto, StrTipo, IntFormaPago, IntVrDocumento, IntValorRecaudos,IntPorComisionRecaudos,IntComisionRecaudos,DatFechaPago,DatFechaDocumento )" & vbCrLf
					Strsql += "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
					Strsql += ",'" & dt.Rows(i)("StrTercero") & "'" & vbCrLf
					Strsql += ",'" & dt.Rows(i)("IntTipoRecibo") & "'" & vbCrLf
					Strsql += "," & dt.Rows(i)("IntRecibo") & vbCrLf
                    Strsql += ",'" & dt.Rows(i)("IntTipoRecibo") & "'" & vbCrLf
                    Strsql += "," & dt.Rows(i)("IntRecibo") & vbCrLf
                    Strsql += ",'" & dt.Rows(i)("StrVendedor") & "'" & vbCrLf
					Strsql += "," & i + 1 & vbCrLf
					Strsql += ",2" & vbCrLf
					Strsql += "," & ForPago & vbCrLf
					Strsql += "," & basecomision & vbCrLf
					Strsql += "," & dt.Rows(i)("IntValor") & vbCrLf
					Strsql += "," & porcomision & vbCrLf
					Strsql += "," & valorcomision & vbCrLf
					Strsql += ",'" & dt.Rows(i)("DatFechaPago") & "'" & vbCrLf
					Strsql += ",'" & dt.Rows(i)("datFecha") & "'" & vbCrLf

					Cl_Funciones.EjecutaInstruccion(Strsql, 1)

				Next

			End If

		End If
	End Sub
	''' <summary>
	''' Consula de comisiones por Forma de Pago
	''' </summary>
	''' <param name="PGruponivel"></param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function SqlComisionesFP(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim Tipo As Byte = 0
		Dim DatFechaI As Date
		Dim DatFechaF As Date

		Select Case Forma.Intervalo.OptIntervalo.EditValue
			Case "Periodo"
				DatFechaI = Cl_VariablesGlobales.FechaInicial
				DatFechaF = Cl_VariablesGlobales.FechaFinal
			Case "Rango"
				DatFechaI = Forma.Intervalo.FechaI.EditValue
				DatFechaF = Forma.Intervalo.FechaF.EditValue
			Case "Fecha"
				DatFechaI = Forma.Intervalo.FechaF.EditValue
				DatFechaF = Forma.Intervalo.FechaF.EditValue

		End Select

		CalculaComisionesVentasFP(DatFechaI, DatFechaF)

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)

		StrCondicion = "Where TblComisiones.Inttransaccion  = TblComisiones.Inttransaccion" & vbCrLf
		StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion & vbCrLf
		Strsql = "SELECT  Sum(TblComisiones.IntCantRecaudos) as CanRecaudos" & vbCrLf
		Strsql += ",sum(TblComisiones.IntValorRecaudos) as ValRecaudos" & vbCrLf
		Strsql += ",Sum(TblComisiones.IntComisionRecaudos) as ComRecaudos" & vbCrLf
		Strsql += ",Sum(TblComisiones.IntDescuentos) as Descuentos" & vbCrLf
		Strsql += ",Sum(TblComisiones.IntVrDocumento) as VrDocumento" & vbCrLf
		Strsql += ",Sum(TblComisiones.IntVrPago1) as VrPago"
		Strsql += ",Sum(TblComisiones.IntCantVentas) as CanVentas" & vbCrLf
		Strsql += ",Sum(TblComisiones.IntValorVentas) as ValVentas" & vbCrLf
		Strsql += ",Sum(TblComisiones.IntComisionVentas) as ComVentas" & vbCrLf
		Strsql += ",Min(TblComisiones.IntEdadDoc) as EdadDoc" & vbCrLf
		Strsql += ",Min(TblComisiones.DatFechaDocumento) as FechaDoc" & vbCrLf
		Strsql += ",Min(TblComisiones.DatFechaPago) as FechaPago" & vbCrLf
		Strsql += ",Min(TblComisiones.IntPorIva) as PorIva" & vbCrLf
		Strsql += ",Sum(TblComisiones.IntComisionRecaudos)+Sum(TblComisiones.IntComisionVentas) as TotalCom" & vbCrLf

		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "FROM TblComisiones" & vbCrLf
		Strsql += "LEFT  JOIN TblDocumentos ON TblComisiones.IntEmpresa = TblDocumentos.IntEmpresa  And TblComisiones.IntTransaccion = TblDocumentos.IntTransaccion And TblComisiones.IntDocumento = TblDocumentos.IntDocumento"
		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY TblComisiones.IntParticipa" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf



		Return Strsql

	End Function
	Private Sub ImprimirRecaudo(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String = ""
		Dim PstrCaracteristicas As String = ""
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Dim VCampos(23) As Cl_VariablesGlobales.CamposInf

		Forma.GrupoReporte.ValidaGrupos()
		Informe.SetAnchoCampo(VCampos, 1, 40)
		Informe.SetAnchoCampo(VCampos, 2, 100)
		Informe.SetAnchoCampo(VCampos, 3, 60)
		Informe.SetAnchoCampo(VCampos, 4, 80)
		Informe.SetAnchoCampo(VCampos, 5, 80)
		Informe.SetAnchoCampo(VCampos, 6, 40)
		Informe.SetAnchoCampo(VCampos, 7, 100)
		Informe.SetAnchoCampo(VCampos, 8, 100)
		Informe.SetAnchoCampo(VCampos, 9, 100)
		Informe.SetAnchoCampo(VCampos, 10, 100)

		Informe.SetAnchoCampo(VCampos, 21, 70)
		Informe.SetAnchoCampo(VCampos, 22, 360)
		Informe.SetAnchoCampo(VCampos, 23, 10)

		StrSql = SqlComisiones(Forma.GrupoReporte)


		PstrInforme = Forma.Informe.Titulo.Text

		PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
		PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82
		'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento" Or PGruponivel.Nivel4.CboNivel.Text = "Tipo") Then
		If PGrupoReporte.MuestraDetalle("Documento") Or PGrupoReporte.MuestraDetalle("Tipo") Then
			Informe.LlenarArr(VCampos(1), "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(2), "DOC", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(3), "PEDIDO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(4), "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(5), "PAGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(6), "EDAD", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Else
			Informe.LlenarArr(VCampos(21), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(22), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(6), "", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End If
		Informe.LlenarArr(VCampos(7), "RECAUDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(8), "BASE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(9), "PORCENTAJE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(10), "COMISION", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
		Informe.StrScript += "Private VGComPagos as Double = 0" & vbCrLf
		Informe.StrScript += "Private VGPagos as Double = 0" & vbCrLf
		Informe.StrScript += "Private VGComVentas as Double = 0" & vbCrLf
		Informe.StrScript += "Private VGVentas as Double = 0" & vbCrLf
		Dim i As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoRecaudo(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j


		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(5), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(7), "ValRecaudos", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(8), "VrDocumento", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(9), "ReteFte", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(10), "ComRecaudos", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Informe.CrearTotal("Total", 5, Informe.ACampos)

		Informe.MostrarInformeScript()
	End Sub
	Private Sub LlenarCamposGrupoRecaudo(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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


		If Len(Pnivel.CboNivel.Text) = 0 Then
			Exit Sub
		End If

		StrCampo = Pnivel.CboNivel.Text
		PBorde = Pnivel.CboBorde.EditValue
		PintAlto = Pnivel.TxtAlto.EditValue
		Select Case StrCampo
			Case "Documento", "Pago"

				Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				If StrCampo = "Documento" Then
					Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				End If

				Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(6), Campo(4), PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(9), "PorRec", "PorRec" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoPorcentaje, False, "PorRecImp" & PintNivel)

			Case Else

				Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		End Select

		Informe.LlenarArr(VCampos(7), "ValRecaudos", "ValRecaudos" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(8), "VrDocumento", "VrDocumento" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "VrDocumentoImp" & PintNivel)
		Informe.StrScript += "Private Sub VrDocumentoImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		Informe.StrScript += "  Try" & vbCrLf
		Informe.StrScript += "    VGPagos = Convert.ToDouble(Sender.text)" & vbCrLf
		Informe.StrScript += "  Catch ex As Exception" & vbCrLf
		Informe.StrScript += "    VGPagos = 0" & vbCrLf
		Informe.StrScript += "  End Try" & vbCrLf
		Informe.StrScript += "End Sub" & vbCrLf


		Informe.LlenarArr(VCampos(10), "ComRecaudos", "ComRecaudos" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "ComRecaudosImp" & PintNivel)
		Informe.StrScript += "Private Sub ComRecaudosImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		Informe.StrScript += "  Try" & vbCrLf
		Informe.StrScript += "    VGComPagos = Convert.ToDouble(Sender.text)" & vbCrLf
		Informe.StrScript += "  Catch ex As Exception" & vbCrLf
		Informe.StrScript += "    VGComPagos = 0" & vbCrLf
		Informe.StrScript += "  End Try" & vbCrLf
		Informe.StrScript += "End Sub" & vbCrLf

		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)

	End Sub



End Class
