Imports FworkHgi
Imports System.IO
''' <summary>
''' Clase controladora del formulario Reportes 
''' </summary>
''' <remarks></remarks>

Public Class Ctrl_IContables
	Public Structure Relaciones
		Dim StrRelacion As String
		Dim BolRelacion As Boolean
	End Structure

	Private Forma As FrmIContables
	'Dim StrCondicion As String = ""
	Dim IntExpresado As Long = 1
	Dim PintAlto As Integer
	Dim PintArr As Integer
	Dim PComprobante As Relaciones
	Dim RelPlanContable As Relaciones
	Dim RelCNivel1 As Relaciones
	Dim RelCNivel2 As Relaciones
	Dim RelCNivel3 As Relaciones
	Dim RelCNivel4 As Relaciones
	Dim RelCNivel5 As Relaciones
	Dim RelCNivel6 As Relaciones
	Dim PTercero1 As Relaciones
	Dim PTercero2 As Relaciones
	Dim PSucursal As Relaciones
	Dim PCCosto As Relaciones
	Dim PSubCCosto As Relaciones
	Dim PActivo As Relaciones
	Dim PDocumento As Relaciones
	Dim RelReferencia As Relaciones




	Sub New(ByVal _forma As FrmIContables)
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
				Case "Balance de Prueba", "Libro Mayor"
					ImprimirBalanceDePrueba(Forma.GrupoReporte, Fuente, Tamano, 1)
				Case "Auxiliar"
					ImprimirAuxiliar(Forma.GrupoReporte, Fuente, Tamano)
				Case "Comprobante Diario", "Caja Diario"
					ImprimirComprobanteDiario(Forma.GrupoReporte, Fuente, Tamano)
				Case "Cuenta y Razon"
					ImprimirComprobanteDiario(Forma.GrupoReporte, Fuente, Tamano)
				Case "Inventario y Balance"
					ImprimirBalanceDePrueba(Forma.GrupoReporte, Fuente, Tamano, 2)
				Case Else

			End Select






		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Private Sub QuitaRelaciones()
		PComprobante.BolRelacion = False
		RelPlanContable.BolRelacion = False
		RelCNivel1.BolRelacion = False
		RelCNivel2.BolRelacion = False
		RelCNivel3.BolRelacion = False
		RelCNivel4.BolRelacion = False
		RelCNivel5.BolRelacion = False
		RelCNivel6.BolRelacion = False
		PTercero1.BolRelacion = False
		PTercero2.BolRelacion = False
		PSucursal.BolRelacion = False
		PCCosto.BolRelacion = False
		PSubCCosto.BolRelacion = False
		PActivo.BolRelacion = False
		PDocumento.BolRelacion = False
		RelReferencia.BolRelacion = False




	End Sub
	Private Sub SetRelaciones()
		Select Case Forma.Informe.CboInforme.Text
			Case "Balance de Prueba", "Inventario y Balance", "Libro Mayor"
				If Cl_VariablesGlobales.ModoActual = 1 Then
					RelPlanContable.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable ON Tblconsaldos.Intempresa = TblPlancontable.Intempresa and TblConsaldos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
					RelCNivel1.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_1 ON  Tblconsaldos.Intempresa = TblPlanContable_1.Intempresa and Left(TblConsaldos.StrCuenta,1) = TblPlanContable_1.StrIdCuenta" & vbCrLf
					RelCNivel2.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_2 ON Tblconsaldos.Intempresa = TblPlanContable_2.Intempresa and Left(TblConsaldos.StrCuenta,2) = TblPlanContable_2.StrIdCuenta" & vbCrLf
					RelCNivel3.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_4 ON Tblconsaldos.Intempresa = TblPlanContable_4.Intempresa and Left(TblConsaldos.StrCuenta,4) = TblPlanContable_4.StrIdCuenta" & vbCrLf
					RelCNivel4.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_6 ON Tblconsaldos.Intempresa = TblPlanContable_6.Intempresa and Left(TblConsaldos.StrCuenta,6) = TblPlanContable_6.StrIdCuenta" & vbCrLf
					RelCNivel5.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_8 ON Tblconsaldos.Intempresa = TblPlanContable_8.Intempresa and Left(TblConsaldos.StrCuenta,8) = TblPlanContable_8.StrIdCuenta" & vbCrLf
					RelCNivel6.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_10 ON Tblconsaldos.Intempresa = TblPlanContable_10.Intempresa and Left(TblConsaldos.StrCuenta,10) = TblPlanContable_10.StrIdCuenta" & vbCrLf
				Else
					RelPlanContable.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable ON Tblconsaldos.Intempresa = TblPlancontable.Intempresa and TblConsaldos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
					RelCNivel1.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_1 ON Tblconsaldos.Intempresa = TblPlanContable_1.Intempresa and Left(TblConsaldos.StrCuenta,1) = TblPlanContable_1.StrIdCuenta" & vbCrLf
					RelCNivel2.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_2 ON Tblconsaldos.Intempresa = TblPlanContable_2.Intempresa and Left(TblConsaldos.StrCuenta,2) = TblPlanContable_2.StrIdCuenta" & vbCrLf
					RelCNivel3.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_4 ON Tblconsaldos.Intempresa = TblPlanContable_4.Intempresa and  Left(TblConsaldos.StrCuenta,4) = TblPlanContable_4.StrIdCuenta" & vbCrLf
					RelCNivel4.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_6 ON Tblconsaldos.Intempresa = TblPlanContable_6.Intempresa and Left(TblConsaldos.StrCuenta,6) = TblPlanContable_6.StrIdCuenta" & vbCrLf
					RelCNivel5.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_8 ON Tblconsaldos.Intempresa = TblPlanContable_8.Intempresa and Left(TblConsaldos.StrCuenta,8) = TblPlanContable_8.StrIdCuenta" & vbCrLf
					RelCNivel6.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_10 ON Tblconsaldos.Intempresa = TblPlanContable_10.Intempresa and Left(TblConsaldos.StrCuenta,10) = TblPlanContable_10.StrIdCuenta" & vbCrLf
				End If


				PTercero1.StrRelacion = "LEFT JOIN TblTerceros ON TblConsaldos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
				PTercero2.StrRelacion = "LEFT JOIN TblTerceros as TblTerceros2 ON TblConsaldos.StrTercero2 = TblTerceros2.StrIdTercero" & vbCrLf
				PSucursal.StrRelacion = "LEFT JOIN TblSucursales ON TblConsaldos.IntEmpresa = TblSucursales.IntEmpresa and TblConsaldos.StrSucursal = TblSucursales.StrIdSucursal" & vbCrLf
				PCCosto.StrRelacion = "LEFT JOIN TblCCosto ON TblConsaldos.IntEmpresa = TblCCosto.IntEmpresa And TblConsaldos.StrCCosto = TblCCosto.StrIdCcosto" & vbCrLf
				PSubCCosto.StrRelacion = "LEFT JOIN TblSubCCosto ON  TblConsaldos.IntEmpresa = TblSubCCosto.IntEmpresa and TblConsaldos.StrSubCCosto = TblSubCCosto.StrIdSubCcosto" & vbCrLf
				PActivo.StrRelacion = "LEFT JOIN TblConActivos ON TblConsaldos.StrActivo = TblConActivos.StrIdActivo and TblConsaldos.IntEmpresa = TblConActivos.IntEmpresa" & vbCrLf
			Case "Auxiliar"
				If Cl_VariablesGlobales.ModoActual = 1 Then
					RelPlanContable.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable ON QryConDetalleDocumentos.Intempresa = TblPlancontable.Intempresa and QryConDetalleDocumentos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
					RelCNivel1.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_1 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_1.Intempresa and Left(QryConDetalleDocumentos.StrCuenta,1) = TblPlanContable_1.StrIdCuenta" & vbCrLf
					RelCNivel2.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_2 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_2.Intempresa and Left(QryConDetalleDocumentos.StrCuenta,2) = TblPlanContable_2.StrIdCuenta" & vbCrLf
					RelCNivel3.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_4 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_4.Intempresa and Left(QryConDetalleDocumentos.StrCuenta,4) = TblPlanContable_4.StrIdCuenta" & vbCrLf
					RelCNivel4.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_6 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_6.Intempresa and  Left(QryConDetalleDocumentos.StrCuenta,6) = TblPlanContable_6.StrIdCuenta" & vbCrLf
					RelCNivel5.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_8 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_8.Intempresa and  Left(QryConDetalleDocumentos.StrCuenta,8) = TblPlanContable_8.StrIdCuenta" & vbCrLf
					RelCNivel6.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_10 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_10.Intempresa and  Left(QryConDetalleDocumentos.StrCuenta,10) = TblPlanContable_10.StrIdCuenta" & vbCrLf
				Else
					RelPlanContable.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable ON QryConDetalleDocumentos.Intempresa = TblPlancontable.Intempresa and  QryConDetalleDocumentos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
					RelCNivel1.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_1 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_1.Intempresa and  Left(QryConDetalleDocumentos.StrCuenta,1) = TblPlanContable_1.StrIdCuenta" & vbCrLf
					RelCNivel2.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_2 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_2.Intempresa and Left(QryConDetalleDocumentos.StrCuenta,2) = TblPlanContable_2.StrIdCuenta" & vbCrLf
					RelCNivel3.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_4 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_4.Intempresa and Left(QryConDetalleDocumentos.StrCuenta,4) = TblPlanContable_4.StrIdCuenta" & vbCrLf
					RelCNivel4.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_6 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_6.Intempresa and Left(QryConDetalleDocumentos.StrCuenta,6) = TblPlanContable_6.StrIdCuenta" & vbCrLf
					RelCNivel5.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_8 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_8.Intempresa and Left(QryConDetalleDocumentos.StrCuenta,8) = TblPlanContable_8.StrIdCuenta" & vbCrLf
					RelCNivel6.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_10 ON QryConDetalleDocumentos.Intempresa = TblPlanContable_10.Intempresa and Left(QryConDetalleDocumentos.StrCuenta,10) = TblPlanContable_10.StrIdCuenta" & vbCrLf

				End If

				PTercero1.StrRelacion = "LEFT JOIN TblTerceros ON QryConDetalleDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
				PTercero2.StrRelacion = "LEFT JOIN TblTerceros  as TblTerceros2 ON QryConDetalleDocumentos.StrTercero2 = TblTerceros2.StrIdTercero" & vbCrLf
				PSucursal.StrRelacion = "LEFT JOIN TblSucursales ON QryConDetalleDocumentos.IntEmpresa = TblSucursales.IntEmpresa And QryConDetalleDocumentos.StrSucursal = TblSucursales.StrIdSucursal" & vbCrLf
				PCCosto.StrRelacion = "LEFT JOIN TblCCosto ON QryConDetalleDocumentos.IntEmpresa = TblCCosto.IntEmpresa and QryConDetalleDocumentos.StrCCosto = TblCCosto.StrIdCcosto" & vbCrLf
				PSubCCosto.StrRelacion = "LEFT JOIN TblSubCCosto ON QryConDetalleDocumentos.IntEmpresa = TblSubCCosto.IntEmpresa and QryConDetalleDocumentos.StrSubCCosto = TblSubCCosto.StrIdSubCcosto" & vbCrLf
				PActivo.StrRelacion = "LEFT JOIN TblConActivos ON QryConDetalleDocumentos.StrActivo = TblConActivos.StrIdActivo and QryConDetalleDocumentos.IntEmpresa = TblConActivos.IntEmpresa" & vbCrLf
				PComprobante.StrRelacion = "LEFT JOIN TblComprobantes ON QryConDetalleDocumentos.IntEmpresa = TblComprobantes.IntEmpresa and QryConDetalleDocumentos.StrComprobante = TblComprobantes.StrIdComprobante" & vbCrLf

			Case "Comprobante Diario", "Caja Diario", "Cuenta y Razon"
				If Cl_VariablesGlobales.ModoActual = 1 Then
					RelPlanContable.StrRelacion = "LEFT JOIN TblPlanContableNIIF as  TblPlanContable ON TblConDetalleDocumentos.Intempresa = TblPlancontable.Intempresa and TblConDetalleDocumentos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
					RelCNivel1.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_1 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_1.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,1) = TblPlanContable_1.StrIdCuenta" & vbCrLf
					RelCNivel2.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_2 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_2.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,2) = TblPlanContable_2.StrIdCuenta" & vbCrLf
					RelCNivel3.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_4 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_4.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,4) = TblPlanContable_4.StrIdCuenta" & vbCrLf
					RelCNivel4.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_6 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_6.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,6) = TblPlanContable_6.StrIdCuenta" & vbCrLf
					RelCNivel5.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_8 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_8.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,8) = TblPlanContable_8.StrIdCuenta" & vbCrLf
					RelCNivel6.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable_10 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_10.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,10) = TblPlanContable_10.StrIdCuenta" & vbCrLf
				Else
					RelPlanContable.StrRelacion = "LEFT JOIN TblPlanContablePCGA as  TblPlanContable ON TblConDetalleDocumentos.Intempresa = TblPlancontable.Intempresa and TblConDetalleDocumentos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
					RelCNivel1.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_1 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_1.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,1) = TblPlanContable_1.StrIdCuenta" & vbCrLf
					RelCNivel2.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_2 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_2.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,2) = TblPlanContable_2.StrIdCuenta" & vbCrLf
					RelCNivel3.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_4 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_4.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,4) = TblPlanContable_4.StrIdCuenta" & vbCrLf
					RelCNivel4.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_6 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_6.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,6) = TblPlanContable_6.StrIdCuenta" & vbCrLf
					RelCNivel5.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_8 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_8.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,8) = TblPlanContable_8.StrIdCuenta" & vbCrLf
					RelCNivel6.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable_10 ON TblConDetalleDocumentos.Intempresa = TblPlanContable_10.Intempresa and Left(TblConDetalleDocumentos.StrCuenta,10) = TblPlanContable_10.StrIdCuenta" & vbCrLf
				End If

				PComprobante.StrRelacion = "LEFT JOIN TblComprobantes ON TblConDetalleDocumentos.IntEmpresa = TblComprobantes.IntEmpresa and TblConDetalleDocumentos.StrComprobante = TblComprobantes.StrIdComprobante" & vbCrLf
			Case Else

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
		EvaluarCampos(PGrupoNivel)

	End Sub
	Private Sub EvaluarCampos(ByRef PGrupoReporte As GruposReporte)
		Dim j As Integer
		Try
			For j = 1 To PGrupoReporte.VItems
				PGrupoReporte.LimpiarCampos(j)
				If PGrupoReporte.AGrupoRep(j).Campo <> "" Then


					With PGrupoReporte.ACampos(j)
						Select Case Forma.Informe.CboInforme.Text

							Case "Balance de Prueba", "Inventario y Balance", "Libro Mayor"
								Select Case PGrupoReporte.AGrupoRep(j).Campo
									Case "Nivel1"
										.StrCampoC = " Left(TblConsaldos.StrCuenta,1) "
										.StrCampoD = " TblPlanContable_1.StrDescripcion "
										RelCNivel1.BolRelacion = True
									Case "Nivel2"
										.StrCampoC = " Left(TblConsaldos.StrCuenta,2) "
										.StrCampoD = " TblPlanContable_2.StrDescripcion "
										RelCNivel2.BolRelacion = True
									Case "Nivel3"
										.StrCampoC = " Left(TblConsaldos.StrCuenta,4) "
										.StrCampoD = " TblPlanContable_4.StrDescripcion "
										RelCNivel3.BolRelacion = True
									Case "Nivel4"
										.StrCampoC = " Left(TblConsaldos.StrCuenta,6) "
										.StrCampoD = " TblPlanContable_6.StrDescripcion "
										RelCNivel4.BolRelacion = True
									Case "Nivel5"
										.StrCampoC = "Left(TblConsaldos.StrCuenta,8)"
										.StrCampoD = "TblPlanContable_8.StrDescripcion"
										RelCNivel5.BolRelacion = True
									Case "Nivel6"

										.StrCampoC = "Left(TblConsaldos.StrCuenta,10)"
										.StrCampoD = "TblPlanContable_10.StrDescripcion"
										RelCNivel6.BolRelacion = True
									Case "Cuenta"
										.StrCampoC = " TblPlanContable.StrIdCuenta "
										.StrCampoD = " TblPlanContable.StrDescripcion "
										RelPlanContable.BolRelacion = True
									Case "Tercero"
										.StrCampoC = " TblTerceros.StrIdTercero "
										.StrCampoD = " TblTerceros.StrNombre "
										PTercero1.BolRelacion = True
									Case "Tercero2"
										.StrCampoC = " TblTerceros2.StrIdTercero "
										.StrCampoD = " TblTerceros2.StrNombre "
										PTercero2.BolRelacion = True
									Case "Sucursal"
										.StrCampoC = " TblSucursales.StrIdSucursal "
										.StrCampoD = " TblSucursales.StrDescripcion "
										PSucursal.BolRelacion = True
									Case "CCosto"
										.StrCampoC = " TblCCosto.StrIdCCosto "
										.StrCampoD = " TblCCosto.StrDescripcion "
										PCCosto.BolRelacion = True
									Case "SubCCosto"
										.StrCampoC = " TblSubCCosto.StrIdSubCCosto "
										.StrCampoD = " TblSubCCosto.StrDescripcion "
										PSubCCosto.BolRelacion = True
									Case "Activo"
										.StrCampoC = " TblConActivos.StrIdActivo "
										.StrCampoD = " TblConActivos.StrDescripcion "
										PActivo.BolRelacion = True
									Case "Referencia"
										.StrCampoC = " TblConSaldos.StrReferencia "
									Case "Detalle"
										.StrCampoC = "TblPlanContable.StrIdCuenta"
										.StrCampoD = "TblPlanContable.StrDescripcion"

										.StrCampo1 = "TblTerceros.StrIdTercero"
										.StrCampo2 = "TblTerceros.StrNombre"

										.StrCampo3 = "TblCCosto.StrIdCCosto"
										.StrCampo4 = "TblCCosto.StrDescripcion"


										PTercero1.BolRelacion = True


										RelPlanContable.BolRelacion = True
										PCCosto.BolRelacion = True
									Case ""
									Case Else
										Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)

								End Select
							Case "Auxiliar"
								Select Case PGrupoReporte.AGrupoRep(j).Campo
									Case "Nivel1"
										.StrCampoC = " Left(QryConDetalleDocumentos.StrCuenta,1) "
										.StrCampoD = " TblPlanContable_1.StrDescripcion "
										RelCNivel1.BolRelacion = True
									Case "Nivel2"
										.StrCampoC = " Left(QryConDetalleDocumentos.StrCuenta,2) "
										.StrCampoD = " TblPlanContable_2.StrDescripcion "
										RelCNivel2.BolRelacion = True
									Case "Nivel3"
										.StrCampoC = " Left(QryConDetalleDocumentos.StrCuenta,4) "
										.StrCampoD = " TblPlanContable_4.StrDescripcion "
										RelCNivel3.BolRelacion = True
									Case "Nivel4"
										.StrCampoC = " Left(QryConDetalleDocumentos.StrCuenta,6) "
										.StrCampoD = " TblPlanContable_6.StrDescripcion "
										RelCNivel4.BolRelacion = True
									Case "Nivel5"
										.StrCampoC = "Left(QryConDetalleDocumentos.StrCuenta,8)"
										.StrCampoD = "TblPlanContable_8.StrDescripcion"
										RelCNivel5.BolRelacion = True
									Case "Nivel6"
										.StrCampoC = "Left(QryConDetalleDocumentos.StrCuenta,10)"
										.StrCampoD = "TblPlanContable_10.StrDescripcion"
										RelCNivel6.BolRelacion = True
									Case "Cuenta"
										.StrCampoC = " TblPlanContable.StrIdCuenta "
										.StrCampoD = " TblPlanContable.StrDescripcion "
										RelPlanContable.BolRelacion = True
									Case "Tercero"
										.StrCampoC = " TblTerceros.StrIdTercero "
										.StrCampoD = " TblTerceros.StrNombre "
										PTercero1.BolRelacion = True
									Case "Tercero2"
										.StrCampoC = " TblTerceros2.StrIdTercero "
										.StrCampoD = " TblTerceros2.StrNombre "
										PTercero2.BolRelacion = True
									Case "Sucursal"
										.StrCampoC = " TblSucursales.StrIdSucursal "
										.StrCampoD = " TblSucursales.StrDescripcion "
										PSucursal.BolRelacion = True
									Case "CCosto"
										.StrCampoC = " TblCCosto.StrIdCCosto "
										.StrCampoD = " TblCCosto.StrDescripcion "
										PCCosto.BolRelacion = True
									Case "SubCCosto"
										.StrCampoC = " TblSubCCosto.StrIdSubCCosto "
										.StrCampoD = " TblSubCCosto.StrDescripcion "
										PSubCCosto.BolRelacion = True
									Case "Activo"
										.StrCampoC = " TblConActivos.StrIdActivo "
										.StrCampoD = " TblConActivos.StrDescripcion "
										PActivo.BolRelacion = True

									Case "Comprobante"
										.StrCampoC = " TblComprobantes.StrIdComprobante "
										.StrCampoD = " TblComprobantes.StrDescripcion "
										PComprobante.BolRelacion = True

									Case "Documento"
										.StrCampoC = "QryConDetalleDocumentos.StrComprobante"
										.StrCampoD = "QryConDetalleDocumentos.IntDocumento"
										.StrCampo1 = "QryConDetalleDocumentos.DatFecha"
										.StrCampo2 = "QryConDetalleDocumentos.StrReferencia"
										.StrCampo3 = "QryConDetalleDocumentos.StrDetalle"
										.StrCampo4 = " QryConDetalleDocumentos.IntId "

									Case "Referencia"
										.StrCampoC = " QryConDetalleDocumentos.StrReferencia "
										If j = PGrupoReporte.BuscaUltimoNivel(False) Then
											.StrCampoD = "Min(QryConDetalleDocumentos.DatFecha)"
										End If

										'.StrCampoD = " TblConDetalleDocumentos.StrReferencia "
										'.StrCampo1 = " TblConDocumentos.DatFecha "

										'.StrCampo2 = " TblConDetalleDocumentos.StrReferencia "
										'.StrCampo3 = " TblConDetalleDocumentos.StrDetalle "
										RelReferencia.BolRelacion = True


									Case "Detalle"


										.StrCampoC = "QryConDetalleDocumentos.StrComprobante"
										.StrCampoD = "QryConDetalleDocumentos.IntDocumento"
										.StrCampo1 = "QryConDetalleDocumentos.DatFecha"
										.StrCampo2 = "QryConDetalleDocumentos.StrReferencia"
										.StrCampo3 = "QryConDetalleDocumentos.StrDetalle"
										.StrCampo4 = "TblPlanContable.StrIdCuenta"
										.StrCampo5 = "TblPlanContable.StrDescripcion"


										.StrCampo6 = "TblTerceros.StrIdTercero"
										.StrCampo7 = "TblTerceros.StrNombre"

										.StrCampo8 = "TblCCosto.StrIdCCosto"
										.StrCampo9 = "TblSubCCosto.StrIdSubCCosto"
										.StrCampo10 = " QryConDetalleDocumentos.IntId "
										'.StrCampo9 = " QryConDetalleDocumentos.IntId "
										PDocumento.BolRelacion = True
										RelPlanContable.BolRelacion = True
										PTercero1.BolRelacion = True
										PCCosto.BolRelacion = True
										PSubCCosto.BolRelacion = True

									Case ""
									Case Else
										Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)

								End Select
							Case "Comprobante Diario", "Caja Diario", "Cuenta y Razon"
								Select Case PGrupoReporte.AGrupoRep(j).Campo
									Case "Nivel1"
										.StrCampoC = " Left(TblConDetalleDocumentos.StrCuenta,1) "
										.StrCampoD = " TblPlanContable_1.StrDescripcion "
										RelCNivel1.BolRelacion = True
									Case "Nivel2"
										.StrCampoC = " Left(TblConDetalleDocumentos.StrCuenta,2) "
										.StrCampoD = " TblPlanContable_2.StrDescripcion "
										RelCNivel2.BolRelacion = True
									Case "Nivel3"
										.StrCampoC = " Left(TblConDetalleDocumentos.StrCuenta,4) "
										.StrCampoD = " TblPlanContable_4.StrDescripcion "
										RelCNivel3.BolRelacion = True
									Case "Nivel4"
										.StrCampoC = " Left(TblConDetalleDocumentos.StrCuenta,6) "
										.StrCampoD = " TblPlanContable_6.StrDescripcion "
										RelCNivel4.BolRelacion = True
									Case "Nivel5"
										.StrCampoC = "Left(TblConDetalleDocumentos.StrCuenta,8)"
										.StrCampoD = "TblPlanContable_8.StrDescripcion"
										RelCNivel5.BolRelacion = True
									Case "Nivel6"
										.StrCampoC = "Left(TblConDetalleDocumentos.StrCuenta,10)"
										.StrCampoD = "TblPlanContable_10.StrDescripcion"
										RelCNivel6.BolRelacion = True
									Case "Cuenta"
										.StrCampoC = "TblPlanContable.StrIdCuenta"
										.StrCampoD = "TblPlanContable.StrDescripcion"
										RelPlanContable.BolRelacion = True
									Case "Comprobante"
										.StrCampoC = " TblComprobantes.StrIdComprobante "
										.StrCampoD = " TblComprobantes.StrDescripcion "
										PComprobante.BolRelacion = True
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
		Catch ex As Exception

		End Try

	End Sub
	Private Function EvaluarRelaciones() As String
		Dim Strsql As String = ""
		If PComprobante.BolRelacion Then
			Strsql += PComprobante.StrRelacion
		End If
		If RelPlanContable.BolRelacion Then
			Strsql += RelPlanContable.StrRelacion
		End If
		If RelCNivel1.BolRelacion Then
			Strsql += RelCNivel1.StrRelacion
		End If
		If RelCNivel2.BolRelacion Then
			Strsql += RelCNivel2.StrRelacion
		End If
		If RelCNivel3.BolRelacion Then
			Strsql += RelCNivel3.StrRelacion
		End If
		If RelCNivel4.BolRelacion Then
			Strsql += RelCNivel4.StrRelacion
		End If
		If RelCNivel5.BolRelacion Then
			Strsql += RelCNivel5.StrRelacion
		End If
		If RelCNivel6.BolRelacion Then
			Strsql += RelCNivel6.StrRelacion
		End If
		If PTercero1.BolRelacion Then
			Strsql += PTercero1.StrRelacion
		End If
		If PTercero2.BolRelacion Then
			Strsql += PTercero2.StrRelacion
		End If

		If PSucursal.BolRelacion Then
			Strsql += PSucursal.StrRelacion
		End If
		If PCCosto.BolRelacion Then
			Strsql += PCCosto.StrRelacion
		End If
		If PSubCCosto.BolRelacion Then
			Strsql += PSubCCosto.StrRelacion
		End If
		If PActivo.BolRelacion Then
			Strsql += PActivo.StrRelacion
		End If
		If PDocumento.BolRelacion Then
			Strsql += PDocumento.StrRelacion
		End If
		If RelReferencia.BolRelacion Then
			Strsql += RelReferencia.StrRelacion
		End If

		Return Strsql

	End Function
	Public Sub CargarComboLista(ByVal Pinforme As String)
		'ReDim Forma.GrupoReporte.AOrden1(1)
		'Forma.GrupoReporte.AOrden1(0) = "Codigo"
		'Forma.GrupoReporte.AOrden1(1) = "Descripcion"
		Select Case Pinforme
			Case "Balance de Prueba", "Inventario y Balance", "Libro Mayor"
				ReDim Forma.GrupoReporte.ALista(13)
				Forma.GrupoReporte.ALista(0) = "Cuenta"
				Forma.GrupoReporte.ALista(1) = "Nivel1"
				Forma.GrupoReporte.ALista(2) = "Nivel2"
				Forma.GrupoReporte.ALista(3) = "Nivel3"
				Forma.GrupoReporte.ALista(4) = "Nivel4"
				Forma.GrupoReporte.ALista(5) = "Nivel5"
				Forma.GrupoReporte.ALista(6) = "Nivel6"
				Forma.GrupoReporte.ALista(7) = "Tercero"
				Forma.GrupoReporte.ALista(8) = "Tercero2"
				Forma.GrupoReporte.ALista(9) = "Sucursal"
				Forma.GrupoReporte.ALista(10) = "CCosto"
				Forma.GrupoReporte.ALista(11) = "SubCCosto"
				Forma.GrupoReporte.ALista(12) = "Activo"
				Forma.GrupoReporte.ALista(13) = "Referencia"
				'Forma.GrupoReporte.ALista(13) = "Detalle"
			Case "Auxiliar"
				ReDim Forma.GrupoReporte.ALista(16)
				Forma.GrupoReporte.ALista(0) = "Cuenta"
				Forma.GrupoReporte.ALista(1) = "Nivel1"
				Forma.GrupoReporte.ALista(2) = "Nivel2"
				Forma.GrupoReporte.ALista(3) = "Nivel3"
				Forma.GrupoReporte.ALista(4) = "Nivel4"
				Forma.GrupoReporte.ALista(5) = "Nivel5"
				Forma.GrupoReporte.ALista(6) = "Nivel6"
				Forma.GrupoReporte.ALista(7) = "Tercero"
				Forma.GrupoReporte.ALista(8) = "Tercero2"
				Forma.GrupoReporte.ALista(9) = "Sucursal"
				Forma.GrupoReporte.ALista(10) = "CCosto"
				Forma.GrupoReporte.ALista(11) = "SubCCosto"
				Forma.GrupoReporte.ALista(12) = "Activo"
				Forma.GrupoReporte.ALista(13) = "Documento"
				Forma.GrupoReporte.ALista(14) = "Referencia"
				Forma.GrupoReporte.ALista(15) = "Detalle"
				Forma.GrupoReporte.ALista(16) = "Comprobante"

			Case "Comprobante Diario", "Caja Diario", "Cuenta y Razon"
				ReDim Forma.GrupoReporte.ALista(7)
				Forma.GrupoReporte.ALista(0) = "Comprobante"
				Forma.GrupoReporte.ALista(1) = "Nivel1"
				Forma.GrupoReporte.ALista(2) = "Nivel2"
				Forma.GrupoReporte.ALista(3) = "Nivel3"
				Forma.GrupoReporte.ALista(4) = "Nivel4"
				Forma.GrupoReporte.ALista(5) = "Nivel5"
				Forma.GrupoReporte.ALista(6) = "Nivel6"
				Forma.GrupoReporte.ALista(7) = "Cuenta"
			Case Else
				'Cl_FuncionesForms.NoInforme()
		End Select

	End Sub


	Private Sub ImprimirBalanceDePrueba(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double, ByVal POpcion As Byte)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()
		Dim VCampos(10) As Cl_VariablesGlobales.CamposInf
		StrSql = SqlBalanceDePrueba(Forma.GrupoReporte, POpcion)


		'VCampos(1).Izquierda = 420
		'VCampos(1).Ancho = 80
		Informe.SetAnchoCampo(VCampos, 1, 100)
		'Informe.SetAnchoCampo(VCampos, 2, 800)
		Informe.SetAnchoCampo(VCampos, 2, 300)
		Informe.SetAnchoCampo(VCampos, 3, 100)
		Informe.SetAnchoCampo(VCampos, 4, 100)
		Informe.SetAnchoCampo(VCampos, 5, 100)
		Informe.SetAnchoCampo(VCampos, 6, 100)
		Informe.SetAnchoCampo(VCampos, 7, 100)
		Informe.SetAnchoCampo(VCampos, 8, 200)
		Informe.SetAnchoCampo(VCampos, 9, 50)
		Informe.SetAnchoCampo(VCampos, 10, 100)








		PstrInforme = Forma.Informe.Titulo.Text
		PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82
		Dim Col1 As String = "S.INICIAL"
		Dim Col2 As String = "DEBITOS"
		Dim Col3 As String = "CREDITOS"
		Dim Col4 As String = "S.FINAL"
		Select Case POpcion
			Case 2
				Col1 = ""
				Col2 = ""
				Col3 = ""
		End Select
		Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.LlenarArr(VCampos(3), Col1, "Col1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), Col2, "Col2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), Col3, "Col3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), Col4, "Col4", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
		Dim i As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoBalanceDePrueba(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos, POpcion)
		Next j
		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Col1 = "SaldoAnt"
		Col2 = "Debitos"
		Col3 = "Creditos"
		Col4 = "Saldo"
		Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Select Case POpcion
			Case 2
				Col1 = ""
				Col2 = ""
				Col3 = ""
		End Select

		Informe.LlenarArr(VCampos(3), Col1, "Col1", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(4), Col2, "Col2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(5), Col3, "Col3", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(6), Col4, "Col4", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Select Case POpcion
			Case 2
			Case Else
				Informe.CrearTotal("Total", 5, Informe.ACampos)
		End Select



		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlBalanceDePrueba(ByVal PGruponivel As GruposReporte, ByVal POpcion As Byte) As String
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = " Where TblConSaldos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
		If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
			StrCondicion = StrCondicion & " And TblConSaldos.IntAno = " & Cl_VariablesGlobales.AgnoActual
			StrCondicion = StrCondicion & " And TblConSaldos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual
		Else
			StrCondicion = StrCondicion & " And cast(left(TblConSaldos.datfecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.DateTime.Date & "' AND '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf
		End If

		Select Case POpcion
			Case 2
				StrCondicion = StrCondicion & " AND TblPlanContable.StrIdCuenta < '4' "
		End Select

		StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion





		RelPlanContable.BolRelacion = True
		Strsql = "SELECT TblConSaldos.intEmpresa" & vbCrLf
        Strsql += ",Sum(TblConSaldos.IntSaldoAnt) / " & IntExpresado & " AS SaldoAnt" & vbCrLf
        Strsql += ",Sum(TblConSaldos.IntDebito) / " & IntExpresado & " AS Debitos" & vbCrLf
        Strsql += ",Sum(TblConSaldos.IntCredito) / " & IntExpresado & " AS Creditos" & vbCrLf
        Strsql += ",Sum(TblConSaldos.IntSaldo) / " & IntExpresado & " AS Saldo" & vbCrLf
        Strsql += ",Sum(TblConSaldos.IntValor) / " & IntExpresado & " AS Valor" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		If Cl_VariablesGlobales.ModoActual = 1 Then
			Strsql += "From QryConsaldosNIIF as TblConsaldos" & vbCrLf
		Else
			Strsql += "From QryConsaldosPCGA as TblConsaldos" & vbCrLf
		End If

		Strsql += EvaluarRelaciones()
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY TblConsaldos.IntEmpresa" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf

		Return Strsql
	End Function
	Private Sub LlenarCamposGrupoBalanceDePrueba(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf, ByVal Popcion As Byte)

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
		Dim Col1, Col2, Col3, Col4 As String
		Col1 = "SaldoAnt"
		Col2 = "Debitos"
		Col3 = "Creditos"
		Col4 = "Saldo"
		Select Case Popcion
			Case 2
				Col1 = "Col1"
				Col2 = "Col2"
				Col3 = "Col3"
		End Select

		Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), Col1, Col1 & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(4), Col2, Col2 & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(5), Col3, Col3 & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(6), Col4, Col4 & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Select Case StrCampo
			Case "Detalle"
				Informe.LlenarArr(VCampos(7), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(8), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(9), Campo(3), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(10), Campo(4), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		End Select

		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)






	End Sub



	Private Sub ImprimirAuxiliar(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()
		StrSql = SqlAuxiliar(Forma.GrupoReporte)
		Dim VCampos(30) As Cl_VariablesGlobales.CamposInf
		'VCampos(1).Izquierda = 420
		'VCampos(1).Ancho = 80
		Informe.SetAnchoCampo(VCampos, 1, 100)
		If Forma.ChkFiltro1.Checked Then
			Informe.SetAnchoCampo(VCampos, 2, 200)
		Else
			Informe.SetAnchoCampo(VCampos, 2, 300)
		End If

		Informe.SetAnchoCampo(VCampos, 3, 100)
		Informe.SetAnchoCampo(VCampos, 4, 100)
		Informe.SetAnchoCampo(VCampos, 5, 100)
		Informe.SetAnchoCampo(VCampos, 6, 100)
		Informe.SetAnchoCampo(VCampos, 7, 100)

		Informe.SetAnchoCampo(VCampos, 11, 30)
		Informe.SetAnchoCampo(VCampos, 12, 70)
		Informe.SetAnchoCampo(VCampos, 13, 50)
		Informe.SetAnchoCampo(VCampos, 14, 50)
		If Forma.ChkFiltro1.Checked Then
			Informe.SetAnchoCampo(VCampos, 15, 100)
			Informe.SetAnchoCampo(VCampos, 16, 500)
		Else
			Informe.SetAnchoCampo(VCampos, 15, 200)
			Informe.SetAnchoCampo(VCampos, 16, 400)
		End If


		Informe.SetAnchoCampo(VCampos, 17, 70)
		Informe.SetAnchoCampo(VCampos, 18, 140)
		Informe.SetAnchoCampo(VCampos, 19, 70)
		Informe.SetAnchoCampo(VCampos, 20, 140)
		Informe.SetAnchoCampo(VCampos, 21, 50)
		'Informe.SetAnchoCampo(VCampos, 22, 140)
		Informe.SetAnchoCampo(VCampos, 22, 50)
		Informe.SetAnchoCampo(VCampos, 23, 90)
		PstrInforme = Forma.Informe.Titulo.Text
		If Forma.Intervalo.OptIntervalo.SelectedIndex = 0 Then
			PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
		Else
			PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
		End If

		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)



		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82

		If PGrupoReporte.MuestraDetalle("Documento") Or PGrupoReporte.MuestraDetalle("Detalle") Then

			Informe.LlenarArr(VCampos(11), "CP", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(12), "DOCTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(13), "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(14), "D.REF", "DocRef", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(15), "DETALLE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Else
			Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		End If

		If PGrupoReporte.MuestraDetalle("Detalle") Then
			'Informe.Orientacion(True)
			Informe.LlenarArr(VCampos(17), "CUENTA", "Col5", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(18), "DESCRIPCION", "Col6", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(19), "TERCERO", "Col7", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(20), "NOMBRE", "Col8", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(21), "C.COSTO", "Col9", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(22), "SUBC.COSTO", "Col10", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		End If

		Informe.LlenarArr(VCampos(3), "S.INICIAL", "Col1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "DEBITOS", "Col2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "CREDITOS", "Col3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "S.FINAL", "Col4", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		If Forma.ChkFiltro1.Checked Then
			Informe.LlenarArr(VCampos(7), "BASE", "Col5", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End If
		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
		Informe.StrScript += "Private VSaldoAnt As Double = 0" & vbCrLf
		Informe.StrScript += "Private VSaldoAntW As Double = 0" & vbCrLf
		Informe.StrScript += "Private VDebitos As Double = 0" & vbCrLf
		Informe.StrScript += "Private VCreditos As Double = 0" & vbCrLf
		Informe.StrScript += "Private VSaldo As Double = 0" & vbCrLf

		'Informe.CrearDetalle("Detalle", "", 1, 5, False, False, False, Informe.ACampos, False)


		Dim i As Integer

		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoAuxiliar(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j




		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "SaldoAnt", "Col1", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(4), "Debitos", "Col2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(5), "Creditos", "Col3", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(6), "Saldo", "Col4", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.CrearTotal("Total", 5, Informe.ACampos)

		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlAuxiliar(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrSelectMov As String
		Dim StrCondicion As String
		Dim StrCondicionMov As String
		Dim StrCondicionSI As String
		'Dim StrCondicionSF1 As String
		'Dim StrCondicionSF2 As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)
		StrCondicionMov = " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicionSI = ""
		'StrCondicionSF1 = ""
		'StrCondicionSF2 = ""
		If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
			Forma.Intervalo.FechaI.DateTime = Cl_VariablesGlobales.FechaInicial
			Forma.Intervalo.FechaF.DateTime = Cl_VariablesGlobales.FechaFinal
		End If
		If Forma.Intervalo.OptIntervalo.EditValue = "Periodo1" Then
			StrCondicionMov += " And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			StrCondicionMov += " And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		Else
			StrCondicionMov += " And cast(left(DatFechaDoc,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.DateTime.Date & "' AND '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf
			If Cl_VariablesGlobales.PeriodoActual <= 12 Then
				StrCondicionMov += " AND IntPeriodo <= 12" & vbCrLf
			Else
				StrCondicionMov += " And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicionMov += " And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			End If

			StrCondicionSI = StrCondicionMov
			StrCondicionMov += "AND StrComprobante <> '0'" & vbCrLf
			If Cl_VariablesGlobales.PeriodoActual <= 12 Then
				StrCondicionSI += "AND IntAno = " & Cl_FuncionesFecha.Ano4(Forma.Intervalo.FechaI.EditValue) & vbCrLf
				StrCondicionSI += "AND IntPeriodo = " & Cl_FuncionesFecha.Mes(Forma.Intervalo.FechaI.EditValue) & vbCrLf
			End If
			StrCondicionSI += "AND StrComprobante = '0'" & vbCrLf
			StrCondicionSI += "AND IntSaldoAnt <> 0" & vbCrLf

		End If
		StrSelectMov = "SELECT  IntEmpresa" & vbCrLf
		StrSelectMov += ",StrComprobante" & vbCrLf
		StrSelectMov += ",IntDocumento" & vbCrLf
		StrSelectMov += ",StrCuenta" & vbCrLf
		StrSelectMov += ",StrTercero" & vbCrLf
		StrSelectMov += ",StrTercero2" & vbCrLf
		StrSelectMov += ",StrSucursal" & vbCrLf
		StrSelectMov += ",StrCCosto" & vbCrLf
		StrSelectMov += ",StrSubCCosto" & vbCrLf
		StrSelectMov += ",StrActivo" & vbCrLf
		StrSelectMov += ",StrDetalle" & vbCrLf
		StrSelectMov += ",IntBase" & vbCrLf
		StrSelectMov += ",IntBase2" & vbCrLf
		StrSelectMov += ",IntValor" & vbCrLf


		Strsql = StrSelectMov & vbCrLf

		If RelReferencia.BolRelacion = True Then
			Strsql += ",DatFecha" & vbCrLf
			Strsql += ",StrReferencia" & vbCrLf
		Else
			Strsql += ",DatFechaDoc as DatFecha" & vbCrLf
			Strsql += ",'' as StrReferencia" & vbCrLf


		End If
		Strsql += ",0 as IntId" & vbCrLf
		Strsql += ",IntSaldoAnt,0 as IntDebito, 0 as IntCredito, 0 as IntSaldo " & vbCrLf
		'Strsql += "From QryConDetalleDocumentos" & vbCrLf
		If Cl_VariablesGlobales.ModoActual = 1 Then
			Strsql += "From QryConDetalleDocumentosNIIF as QryConDetalleDocumentos" & vbCrLf
		Else
			Strsql += "From QryConDetalleDocumentosPCGA as QryConDetalleDocumentos" & vbCrLf
		End If
		Strsql += StrCondicionSI & vbCrLf

		Strsql += "Union All" & vbCrLf
		Strsql += StrSelectMov & vbCrLf
		Strsql += ",DatFechaDoc as DatFecha" & vbCrLf
		Strsql += ",StrReferencia" & vbCrLf
		Strsql += ",IntId" & vbCrLf
		Strsql += ",0 as IntSaldoAnt,IntDebito, IntCredito, 0 as IntSaldo " & vbCrLf
		'Strsql += "From QryConDetalleDocumentos" & vbCrLf
		If Cl_VariablesGlobales.ModoActual = 1 Then
			Strsql += "From QryConDetalleDocumentosNIIF as QryConDetalleDocumentos" & vbCrLf
		Else
			Strsql += "From QryConDetalleDocumentosPCGA as QryConDetalleDocumentos" & vbCrLf
		End If
		Strsql += StrCondicionMov & vbCrLf



		Call Cl_FuncionesBD.ActualizaConsulta("QryConDetalleDocumentosAux" & Cl_VariablesGlobales.Usuario.Usuario, Strsql)
		StrCondicion = " Where QryConDetalleDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicion += Forma.GrupoReporte.GetCondicion
		RelPlanContable.BolRelacion = True
		PTercero1.BolRelacion = True
		Strsql = "SELECT QryConDetalleDocumentos.intEmpresa " & vbCrLf
		Strsql += ",Sum(QryConDetalleDocumentos.IntSaldoAnt) / " & IntExpresado & " AS SaldoAnt " & vbCrLf
		Strsql += ",Sum(QryConDetalleDocumentos.IntDebito) / " & IntExpresado & " AS Debitos " & vbCrLf
		Strsql += ",Sum(QryConDetalleDocumentos.IntCredito) / " & IntExpresado & " AS Creditos " & vbCrLf
		Strsql += ",Min(QryConDetalleDocumentos.DatFecha) AS Fecha " & vbCrLf
		Strsql += ",Sum(QryConDetalleDocumentos.IntSaldoAnt + QryConDetalleDocumentos.IntDebito - QryConDetalleDocumentos.IntCredito) / " & IntExpresado & " AS Saldo " & vbCrLf
        Strsql += ",Sum(QryConDetalleDocumentos.IntBase) / " & IntExpresado & "  AS Base " & vbCrLf

        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

		Strsql += "From QryConDetalleDocumentosAux" & Cl_VariablesGlobales.Usuario.Usuario & " As QryConDetalleDocumentos" & vbCrLf

		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY QryConDetalleDocumentos.IntEmpresa" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf
		'Strsql += ",TblTerceros.StrIdTercero"



		Return Strsql
	End Function



	Private Sub LlenarCamposGrupoAuxiliar(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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


		If Len(Pnivel.CboNivel.Text) = 0 Then
			Exit Sub
		End If



		PBorde = Pnivel.CboBorde.EditValue
		PintAlto = Pnivel.TxtAlto.EditValue
		Select Case StrCampo
			Case "Documento", "Detalle"
				Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(13), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd", False)
				Informe.LlenarArr(VCampos(14), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(15), Campo(3), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


			Case "Referencia"
				Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd", False)
			Case Else
				Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End Select

		Select Case StrCampo
			Case "Documento", "Detalle"

				Informe.LlenarArr(VCampos(6), "Saldo", "Col4" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "SaldoImp" & PintNivel)
				Informe.StrScript += "Private Sub SaldoImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    VSaldo = VsaldoAnt + VDebitos - VCreditos" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "    VSaldo = 0" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				'Informe.StrScript += "  Sender.text = VSaldo.ToString(""n0"")" & vbCrLf
				Informe.StrScript += "  Sender.Text = VSaldo.ToString(""" & Cl_VariablesGlobales.FormatoIValor & """)" & vbCrLf


				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(4), "Debitos", "Col2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "DebitosImp" & PintNivel)
				Informe.StrScript += "Private Sub DebitosImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    VDebitos = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "    VDebitos = 0" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(5), "Creditos", "Col3" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "CreditosImp" & PintNivel)
				Informe.StrScript += "Private Sub CreditosImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    VCreditos = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "    VCreditos = 0" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf


				Informe.LlenarArr(VCampos(3), "SaldoAnt", "Col1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "SaldoAntImp" & PintNivel)
				Informe.StrScript += "Private Sub SaldoAntImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    Try" & vbCrLf
				Informe.StrScript += "      VSaldoAntW = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "    Catch ex As Exception" & vbCrLf
				Informe.StrScript += "      VSaldoAntW = 0" & vbCrLf
				Informe.StrScript += "    End Try" & vbCrLf
				Informe.StrScript += "    If VSaldoAntW = 0 then" & vbCrLf
				Informe.StrScript += "       VSaldoAnt = Vsaldo " & vbCrLf
				Informe.StrScript += "    Else " & vbCrLf
				Informe.StrScript += "       VSaldoAnt = VsaldoAntW " & vbCrLf
				Informe.StrScript += "    End if" & vbCrLf
				'Informe.StrScript += "    Sender.text = VSaldoAnt.ToString(""n0"")" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf



			Case Else

				'Informe.LlenarArr(VCampos(3), "SaldoAnt", "Col1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoValorC, False)
				Informe.LlenarArr(VCampos(3), "SaldoAnt", "Col1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "SaldoAntGImp" & PintNivel)
				Informe.StrScript += "Private Sub SaldoAntGImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    VSaldoAntW = 0" & vbCrLf
				Informe.StrScript += "    VSaldoAnt = 0" & vbCrLf
				Informe.StrScript += "    VDebitos = 0" & vbCrLf
				Informe.StrScript += "    VCreditos = 0" & vbCrLf
				Informe.StrScript += "    VSaldo = 0" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf


				Informe.LlenarArr(VCampos(4), "Debitos", "Col2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(5), "Creditos", "Col3" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(6), "Saldo", "Col4" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)





		End Select

		If Forma.ChkFiltro1.Checked Then
			Informe.LlenarArr(VCampos(7), "Base", "Col5" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		End If

		Select Case StrCampo
			Case "Detalle"
				Informe.LlenarArr(VCampos(17), Campo(4), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(18), Campo(5), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

				Informe.LlenarArr(VCampos(19), Campo(6), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(20), Campo(7), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(21), Campo(8), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(22), Campo(9), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		End Select

		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)






	End Sub



	Private Sub ImprimirComprobanteDiario(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()
		Dim VCampos(10) As Cl_VariablesGlobales.CamposInf
		StrSql = SqlComprobanteDiario(Forma.GrupoReporte)


		'VCampos(1).Izquierda = 420
		'VCampos(1).Ancho = 80
		Informe.SetAnchoCampo(VCampos, 1, 100)
		Informe.SetAnchoCampo(VCampos, 2, 300)
		Informe.SetAnchoCampo(VCampos, 3, 100)
		Informe.SetAnchoCampo(VCampos, 4, 100)
		Informe.SetAnchoCampo(VCampos, 5, 100)
		Informe.SetAnchoCampo(VCampos, 6, 100)







		PstrInforme = Forma.Informe.Titulo.Text
		PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82
		Dim Col1 As String = "S.INICIAL"
		Dim Col2 As String = "DEBITOS"
		Dim Col3 As String = "CREDITOS"
		Dim Col4 As String = "S.FINAL"
		If Forma.ChkFiltro1.Checked = False Then
			Col1 = ""
			Col4 = ""
		End If


		Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Informe.LlenarArr(VCampos(3), Col1, "Col1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), Col2, "Col2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), Col3, "Col3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), Col4, "Col4", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf


		Dim i As Integer

		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoComprobanteDiario(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j



		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15


		Col1 = "SaldoAnt"
		Col2 = "Debitos"
		Col3 = "Creditos"
		Col4 = "Saldo"
		If Forma.ChkFiltro1.Checked = False Then
			Col1 = ""
			Col4 = ""
		End If

		Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), Col1, "Col1", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), Col2, "Col2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), Col3, "Col3", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), Col4, "Col4", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearTotal("Total", 5, Informe.ACampos)

		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlComprobanteDiario(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = "Where TblConDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
			StrCondicion += "And TblConDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			StrCondicion += "And TblConDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		Else
			StrCondicion += "And cast(left(TblConDocumentos.datfecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.DateTime.Date & "' AND '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf
		End If
		If Forma.ChkFiltro1.Checked = False Then
			StrCondicion += "AND TblConDocumentos.StrComprobante <> '0' " & vbCrLf
		End If

		StrCondicion += Forma.GrupoReporte.GetCondicion





		RelPlanContable.BolRelacion = True
		Strsql = "SELECT TblConDetalleDocumentos.intEmpresa " & vbCrLf
		Strsql += ",Sum(TblConDetalleDocumentos.IntSaldoAnt) / " & IntExpresado & " AS SaldoAnt " & vbCrLf
        Strsql += ",Sum(TblConDetalleDocumentos.IntDebito) / " & IntExpresado & " AS Debitos " & vbCrLf
        Strsql += ",Sum(TblConDetalleDocumentos.IntCredito) / " & IntExpresado & " AS Creditos " & vbCrLf
        Strsql += ",Sum(TblConDetalleDocumentos.IntSaldo) / " & IntExpresado & " AS Saldo " & vbCrLf
        Strsql += ",Sum(TblConDetalleDocumentos.IntValor) / " & IntExpresado & " AS Valor " & vbCrLf

        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

		'Strsql += "From QryConDetalleDocumentos as TblConDetalleDocumentos" & vbCrLf
		If Cl_VariablesGlobales.ModoActual = 1 Then
			Strsql += "From QryConDetalleDocumentosNIIF as TblConDetalleDocumentos" & vbCrLf
		Else
			Strsql += "From QryConDetalleDocumentosPCGA as TblConDetalleDocumentos" & vbCrLf
		End If
		Strsql += "INNER JOIN TblConDocumentos ON TblConDetalleDocumentos.IntEmpresa = TblConDocumentos.intEmpresa and TblConDetalleDocumentos.StrComprobante = TblConDocumentos.StrComprobante and TblConDetalleDocumentos.IntDocumento = TblConDocumentos.intDocumento" & vbCrLf

		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY TblConDetalleDocumentos.IntEmpresa" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf

		Return Strsql
	End Function
	Private Sub LlenarCamposGrupoComprobanteDiario(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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

		Dim Col1, Col2, Col3, Col4 As String
		Col1 = "SaldoAnt"
		Col2 = "Debitos"
		Col3 = "Creditos"
		Col4 = "Saldo"
		If Forma.ChkFiltro1.Checked = False Then
			Col1 = ""
			Col4 = ""
		End If




		Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), Col1, "Col1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(4), Col2, "Col2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(5), Col3, "Col3" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(6), Col4, "Col4" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
	End Sub


End Class
