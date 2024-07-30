Imports FworkHgi
Imports System.IO
''' <summary>
''' Clase controladora del formulario Reportes 
''' </summary>
''' <remarks></remarks>

Public Class Ctrl_IDocumentos
	Public Structure Relaciones
		Dim StrRelacion As String
		Dim BolRelacion As Boolean
	End Structure

	Private Forma As FrmIDocumentos
	Dim IntExpresado As Long = 1
	Dim PintAlto As Integer
	Dim PintArr As Integer
	Dim RelSucursal As Relaciones
	Dim RelCcosto As Relaciones
	Dim PSubCCosto As Relaciones
	Dim RelZona As Relaciones
	Dim RelCiudad As Relaciones
	Dim RelBarrio As Relaciones
	Dim RelRegimenTrib As Relaciones
	Dim RelSector As Relaciones
	Dim RelSectorDep As Relaciones
	Dim RelCiudadDepDet As Relaciones
	Dim RelTercero As Relaciones
	Dim RelTerceroDet As Relaciones
	Dim RelTerceroAux As Relaciones
	Dim RelTipoTercero As Relaciones
	Dim RelDependencia As Relaciones
	Dim RelDependenciaDet As Relaciones
	Dim RelDetalledocumentos As Relaciones
	Dim RelDocParametro1 As Relaciones
	Dim RelTransaccion As Relaciones
	Dim PTransaccionQ As Relaciones
	Dim RelVendedor As Relaciones
	Dim RelSupervisor As Relaciones
	Dim RelVendedorDet As Relaciones
	Dim RelUsuario As Relaciones
	Dim RelClase As Relaciones
	Dim RelTerParametro1 As Relaciones
	Dim RelTerParametro2 As Relaciones
	Dim RelTerParametro3 As Relaciones
	Dim RelTerParametro4 As Relaciones
	Dim RelTerParametro5 As Relaciones
	Dim RelInmueble As Relaciones
	Dim RelProducto As Relaciones
	Dim RelProductoP As Relaciones
	Dim RelLinea As Relaciones
	Dim RelLote As Relaciones
	Dim RelTipo As Relaciones
	Dim RelTipoEvento As Relaciones
	Dim RelGrupo As Relaciones
	Dim RelProdParametro1 As Relaciones
	Dim RelProdParametro2 As Relaciones
	Dim RelProdParametro3 As Relaciones
	Dim RelProdParametro4 As Relaciones
	Dim RelProdParametro5 As Relaciones
	Dim RelProdParametro6 As Relaciones
	Dim RelProveedor As Relaciones
	Dim PTipoPr As Relaciones
	Dim RelBodega As Relaciones
	Dim RelBodegaDet As Relaciones
	Dim RelBodegaAux As Relaciones
	Dim RelUnidad As Relaciones
	Dim RelIva As Relaciones
	Dim RelImpuesto1 As Relaciones
	Dim RelImpuesto2 As Relaciones
	Dim PReferencia As Relaciones
	Dim PDocumentosPago As Relaciones
	Dim PFormaPago As Relaciones
	Dim PUsuario As Relaciones
	Dim RelDiaSem As Relaciones
	Dim Hora As Integer
	Dim HoraI As Integer = 7
	Dim HoraF As Integer = 12
	Dim HoraDif As Integer = 0
	Dim RelCcostoDet As Relaciones
	Dim RelEstacion As Relaciones
	Dim RelTalla As Relaciones
	Dim RelColor As Relaciones
	Dim RelDocumento As Relaciones
	Dim RelDocPagos As Relaciones
	Dim RelTransDoc As Relaciones
	Dim RelCaja As Relaciones
	Dim RelTurno As Relaciones
	Public TEntrada As Double = 0
	Public TSalida As Double = 0
	Dim RelSucursalDet As Relaciones
	Dim RelSubCCostoDet As Relaciones
	Dim RelSerie3 As Relaciones
	Dim RelParametroDoc As Relaciones
	Sub New(ByVal _forma As FrmIDocumentos)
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
				Case "Documentos"
					ImprimirDocumentos(Forma.GrupoReporte, Fuente, Tamano)
				Case "Detalle"
					ImprimirDetalle(Forma.GrupoReporte, Fuente, Tamano)
				Case "DetalleT"
					ImprimirDetalleT(Forma.GrupoReporte, Fuente, Tamano)
				Case "Comparativo"
					ImprimirComparativo(Forma.GrupoReporte, Fuente, Tamano)
				Case "Comparativo Cantidad"
					ImprimirComparativoCantidad(Forma.GrupoReporte, Fuente, Tamano)
				Case "Consecutivos"
					ImprimirConsecutivos(Forma.GrupoReporte, Fuente, Tamano, Forma.ChkFiltro1.Checked)
				Case "Comprobante Informe Diario-T"
					ImprimirComprobanteDiarioT(Forma.GrupoReporte, Fuente, Tamano)
				Case "Comprobante Informe Diario"
					ImprimirComprobanteDiario(Forma.GrupoReporte, Fuente, Tamano)
				Case "DocumentosT"
					ImprimirDocumentosT(Forma.GrupoReporte, Fuente, Tamano)
				Case "Cuadre"
					ImprimirCuadre(Forma.GrupoReporte, Fuente, Tamano)
				Case "Documentos-Pago"
					ImprimirDocumentosPago(Forma.GrupoReporte, Fuente, Tamano)
				Case "Documentos-Detalle"
					ImprimirDocumentosDetalle(Forma.GrupoReporte, Fuente, Tamano)
				Case "Horas"
					ImprimirHoras(Forma.GrupoReporte, Fuente, Tamano)
				Case "Cierre Diario"
					ImprimirCierreDiario(Forma.GrupoReporte, Fuente, Tamano)
				Case "Documentos Activos"
					ImprimirDocActivados(Forma.GrupoReporte, Fuente, Tamano)
				Case "Admon Turno"
					ImprimirAdmonTurnos(Forma.GrupoReporte, Fuente, Tamano)
				Case "Puntos Colombia"
					ImprimirDocumentosPuntosColombia(Forma.GrupoReporte, Fuente, Tamano)
				Case "Compras Electronicas"
					ImprimirComprasElectronicas(Forma.GrupoReporte, Fuente, Tamano)
				Case "Formas De Pago"
					ImprimirFormasDePago(Forma.GrupoReporte, Fuente, Tamano)

				Case Else
					Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)
			End Select
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Private Sub QuitaRelaciones()
		RelSucursal.BolRelacion = False
		RelCcosto.BolRelacion = False
		PSubCCosto.BolRelacion = False
		RelCiudad.BolRelacion = False
		RelBarrio.BolRelacion = False
		RelSector.BolRelacion = False
		RelZona.BolRelacion = False
		RelTercero.BolRelacion = False
		RelRegimenTrib.BolRelacion = False
		RelTerceroDet.BolRelacion = False
		RelTerceroAux.BolRelacion = False
		RelTipoTercero.BolRelacion = False
		RelDependencia.BolRelacion = False
		RelDetalledocumentos.BolRelacion = False
		RelSectorDep.BolRelacion = False
		RelDependenciaDet.BolRelacion = False
		RelCiudadDepDet.BolRelacion = False
		RelTransaccion.BolRelacion = False
		PTransaccionQ.BolRelacion = False
		RelVendedor.BolRelacion = False
		RelSupervisor.BolRelacion = False
		RelVendedorDet.BolRelacion = False
		RelUsuario.BolRelacion = False
		RelClase.BolRelacion = False
		RelTerParametro1.BolRelacion = False
		RelTerParametro2.BolRelacion = False
		RelTerParametro3.BolRelacion = False
		RelTerParametro4.BolRelacion = False
		RelTerParametro5.BolRelacion = False
		RelDocParametro1.BolRelacion = False
		RelInmueble.BolRelacion = False
		RelProducto.BolRelacion = False
		RelLinea.BolRelacion = False
		RelLote.BolRelacion = False
		RelTipo.BolRelacion = False
		RelTipoEvento.BolRelacion = False
		RelGrupo.BolRelacion = False
		RelProdParametro1.BolRelacion = False
		RelProdParametro2.BolRelacion = False
		RelProdParametro3.BolRelacion = False
		RelProdParametro4.BolRelacion = False
		RelProdParametro5.BolRelacion = False
		RelProdParametro6.BolRelacion = False
		RelProveedor.BolRelacion = False
		PTipoPr.BolRelacion = False
		RelBodega.BolRelacion = False
		RelBodegaDet.BolRelacion = False
		RelBodegaAux.BolRelacion = False
		RelUnidad.BolRelacion = False
		RelIva.BolRelacion = False
		RelImpuesto1.BolRelacion = False
		RelImpuesto2.BolRelacion = False
		PReferencia.BolRelacion = False
		PDocumentosPago.BolRelacion = False
		PFormaPago.BolRelacion = False
		PUsuario.BolRelacion = False
		RelDiaSem.BolRelacion = False
		RelCcostoDet.BolRelacion = False
		RelEstacion.BolRelacion = False
		RelTalla.BolRelacion = False
		RelColor.BolRelacion = False
		RelDocumento.BolRelacion = False
		RelDocPagos.BolRelacion = False
		RelTransDoc.BolRelacion = False
		RelCaja.BolRelacion = False
		RelTurno.BolRelacion = False
		RelSucursalDet.BolRelacion = False
		RelSubCCostoDet.BolRelacion = False
		RelSerie3.BolRelacion = False
		RelParametroDoc.BolRelacion = False
	End Sub
	Private Sub SetRelaciones()
		RelTercero.StrRelacion = "LEFT JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
		RelTerceroAux.StrRelacion = "LEFT JOIN TblTerceros as TblTercerosAux ON TblDocumentos.StrTerceroAux = TblTercerosAux.StrIdTercero" & vbCrLf
		RelTipoTercero.StrRelacion = "LEFT JOIN TblTiposTercero ON TblTerceros.IntTipoTercero = TblTiposTercero.IntIdTipoTercero" & vbCrLf
		RelVendedor.StrRelacion = "LEFT JOIN TblVendedores ON TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor" & vbCrLf
		RelSupervisor.StrRelacion = "LEFT JOIN TblVendedores as TblSupervisores ON TblVendedores.StrSupervisor = TblSupervisores.StrIdVendedor" & vbCrLf
		RelTransaccion.StrRelacion = "INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
		RelSucursal.StrRelacion = "LEFT JOIN TblSucursales ON TblDocumentos.IntEmpresa = TblSucursales.IntEmpresa and TblDocumentos.StrSucursal = TblSucursales.StrIdSucursal" & vbCrLf
		RelCcosto.StrRelacion = "LEFT JOIN TblCCosto ON TblDocumentos.IntEmpresa = TblCCosto.IntEmpresa and TblDocumentos.StrCCosto = TblCCosto.StrIdCCosto" & vbCrLf
		RelCiudad.StrRelacion = "LEFT JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
		RelBarrio.StrRelacion = "LEFT JOIN TblBarrios ON TblTerceros.StrBarrio = TblBarrios.StrIdBarrio" & vbCrLf
		RelRegimenTrib.StrRelacion = "LEFT JOIN TblRegimenTrib ON TblTerceros.IntRegimen = TblRegimenTrib.IntIdRegimen" & vbCrLf
		RelSector.StrRelacion = "LEFT JOIN TblSectores ON TblTerceros.StrSector = TblSectores.StrIdSector" & vbCrLf
		RelZona.StrRelacion = "LEFT JOIN TblZonas ON TblCiudades.StrZona = TblZonas.StrIdZona" & vbCrLf
		PSubCCosto.StrRelacion = "LEFT JOIN TblSubCCosto ON  TblDocumentos.IntEmpresa = TblSubCCosto.IntEmpresa and TblDocumentos.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" & vbCrLf
		RelDependencia.StrRelacion = "LEFT JOIN TblVinculados ON TblDocumentos.IntVinculado = TblVinculados.IntIdVinculado and TblDocumentos.StrTercero = TblVinculados.StrTercero" & vbCrLf
		RelSectorDep.StrRelacion = "LEFT JOIN TblSectores as TblSectoresDep ON TblVinculados.StrSector = TblSectoresDep.StrIdSector" & vbCrLf
		RelUsuario.StrRelacion = "LEFT JOIN TblUsuarios ON TblDocumentos.StrUsuarioGra = TblUsuarios.StrIdUsuario" & vbCrLf
		RelDiaSem.StrRelacion = "lEFT JOIN QryDiasSem ON DatePart(weekday,TblDocumentos.DatFecha) = QryDiasSem.Codigo" & vbCrLf

		Select Case Forma.Informe.CboInforme.Text
			Case "Documentos", "DocumentosT", "Horas", "Cierre Diario"

				RelInmueble.StrRelacion = "LEFT JOIN TblLocales ON TblDocumentos.StrLocal = TblLocales.StrIdLocal" & vbCrLf
				PReferencia.StrRelacion = "LEFT JOIN TblReferencias ON TblDocumentos.StrReferencia = TblReferencias.StrIdReferencia" & vbCrLf
				PDocumentosPago.StrRelacion = "LEFT JOIN TblDocumentosPago ON TblDocumentos.IntEmpresa = TblDocumentosPago.IntEmpresa And TblDocumentos.IntTransaccion = TblDocumentosPago.IntTransaccion And TblDocumentos.IntDocumento = TblDocumentosPago.IntDocumento" & vbCrLf
				PFormaPago.StrRelacion = "LEFT JOIN TblFormasDePago ON TblDocumentosPago.IntForPago = TblFormasDePago.IntIdFormaPago" & vbCrLf
				RelBodega.StrRelacion = "LEFT JOIN TblBodegas ON TblDocumentos.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
				RelBodegaAux.StrRelacion = "LEFT JOIN TblBodegas AS TblBodegasAux ON TblDocumentos.IntBodegaDes = TblBodegasAux.IntIdBodega" & vbCrLf
				RelTerceroAux.StrRelacion = "LEFT JOIN TblTerceros as TblTercerosAux ON TblDocumentos.StrTerceroAux = TblTercerosAux.StrIdTercero" & vbCrLf
				RelTerParametro1.StrRelacion = "LEFT JOIN TblTerParametro1 ON TblTerceros.StrParametro1 = TblTerParametro1.StrIdParametro" & vbCrLf
				RelTerParametro2.StrRelacion = "LEFT JOIN TblTerParametro2 ON TblTerceros.StrParametro2 = TblTerParametro2.StrIdParametro" & vbCrLf
				RelTerParametro3.StrRelacion = "LEFT JOIN TblTerParametro3 ON TblTerceros.StrParametro3 = TblTerParametro3.StrIdParametro" & vbCrLf
				RelTerParametro4.StrRelacion = "LEFT JOIN TblTerParametro4 ON TblTerceros.StrParametro4 = TblTerParametro4.StrIdParametro" & vbCrLf
				RelTerParametro5.StrRelacion = "LEFT JOIN TblTerParametro5 ON TblTerceros.StrParametro5 = TblTerParametro5.StrIdParametro" & vbCrLf
				RelDocParametro1.StrRelacion = "LEFT JOIN TblDocParametro1 ON TblDocumentos.StrParametroDoc = TblDocParametro1.StrIdCodigo" & vbCrLf
				RelClase.StrRelacion = "LEFT JOIN TblClases ON TblDocumentos.StrClase = TblClases.StrIdClase" & vbCrLf
				RelTipoEvento.StrRelacion = "lEFT JOIN TblTiposEvento ON TblDocumentos.StrTipoEvento = TblTiposEvento.StrIdTipo" & vbCrLf
				RelEstacion.StrRelacion = "LEFT JOIN TblEstacionesPos on TblEstacionesPos.StrIdEstacion=TblDocumentos.IntCaja" & vbCrLf

			Case "Detalle", "DetalleT"
				RelInmueble.StrRelacion = "LEFT JOIN TblLocales ON TblDocumentos.StrLocal = TblLocales.StrIdLocal" & vbCrLf
				RelLinea.StrRelacion = "lEFT JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea" & vbCrLf
				RelLote.StrRelacion = "lEFT JOIN TblLotes ON TblDetalleDocumentos.StrProducto = TblLotes.StrProducto AND TblDetalleDocumentos.StrLote = TblLotes.StrLote AND TblDetalleDocumentos.StrTalla = TblLotes.StrTalla AND "
				RelLote.StrRelacion += " TblDetalleDocumentos.StrColor = TblLotes.StrColor" & vbCrLf
				RelTipo.StrRelacion = "lEFT JOIN TblTipos ON TblProductos.StrTipo = TblTipos.StrIdTipo" & vbCrLf
				RelGrupo.StrRelacion = "lEFT JOIN TblGrupos ON TblProductos.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
				RelProdParametro1.StrRelacion = "LEFT JOIN TblProdParametro1 ON TblProductos.StrPParametro1 = TblProdParametro1.StrIdPParametro1" & vbCrLf
				RelProdParametro2.StrRelacion = "LEFT JOIN TblProdParametro2 ON TblProductos.StrPParametro2 = TblProdParametro2.StrIdPParametro" & vbCrLf
				RelProdParametro3.StrRelacion = "LEFT JOIN TblProdParametro3 ON TblProductos.StrPParametro3 = TblProdParametro3.StrIdPParametro" & vbCrLf
				RelProdParametro4.StrRelacion = "LEFT JOIN TblProdParametro4 ON TblProductos.StrPParametro4 = TblProdParametro4.StrIdPParametro" & vbCrLf
				RelProdParametro5.StrRelacion = "LEFT JOIN TblProdParametro5 ON TblProductos.StrPParametro5 = TblProdParametro5.StrIdPParametro" & vbCrLf
				RelProdParametro6.StrRelacion = "LEFT JOIN TblProdParametro6 ON TblProductos.StrPParametro6 = TblProdParametro6.StrIdPParametro" & vbCrLf
				RelProveedor.StrRelacion = "INNER JOIN TblTerceros as TblProveedores ON TblProductos.StrProveedor = TblProveedores.StrIdTercero" & vbCrLf
				RelBodega.StrRelacion = "LEFT JOIN TblBodegas ON TblDocumentos.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
				RelBodegaDet.StrRelacion = "lEFT JOIN TblBodegas as TblBodegasDet ON TblDetalleDocumentos.IntBodega = TblBodegasDet.IntIdBodega" & vbCrLf

				RelBodegaAux.StrRelacion = "LEFT JOIN TblBodegas AS TblBodegasAux ON TblDocumentos.IntBodegaDes = TblBodegasAux.IntIdBodega" & vbCrLf
				RelUnidad.StrRelacion = "lEFT JOIN TblUnidades ON TblDetalleDocumentos.StrUnidad = TblUnidades.StrIdUnidad" & vbCrLf
				RelIva.StrRelacion = "lEFT JOIN TblIvas ON TblProductos.IntIva = TblIvas.IntIdIva" & vbCrLf
				RelImpuesto1.StrRelacion = "lEFT JOIN TblImpuesto1 ON TblProductos.IntImpuesto1 = TblImpuesto1.IntIdCodigo" & vbCrLf
				RelImpuesto2.StrRelacion = "lEFT JOIN TblImpuesto1 ON TblProductos.IntImpuesto2 = TblImpuesto1.IntIdCodigo" & vbCrLf
				'RelVinculado.StrRelacion = " Left JOIN TblVinculados ON TblDocumentos.IntVinculado = TblVinculados.IntIdVinculado and TblDocumentos.StrTercero = TblVinculados.StrTercero" & vbCrLf
				RelDependenciaDet.StrRelacion = "lEFT JOIN TblVinculados as TblVinculadosDet ON TblDetalleDocumentos.StrVinculado = TblVinculadosDet.IntIdVinculado and TblDocumentos.StrTercero = TblVinculadosDet.StrTercero" & vbCrLf
				RelCiudadDepDet.StrRelacion = "lEFT JOIN TblCiudades AS TblCiudadesDepDet ON TblVinculadosDet.StrZona = TblCiudadesDepDet.StrIdCiudad" & vbCrLf
				PReferencia.StrRelacion = "lEFT JOIN TblReferencias ON TblDocumentos.StrReferencia = TblReferencias.StrIdReferencia" & vbCrLf
				RelTerParametro1.StrRelacion = "LEFT JOIN TblTerParametro1 ON TblTerceros.StrParametro1 = TblTerParametro1.StrIdParametro" & vbCrLf
				RelVendedorDet.StrRelacion = " INNER JOIN TblVendedores as TblVendedoresDet ON TblDetalleDocumentos.StrVendedor = TblVendedoresDet.StrIdVendedor" & vbCrLf
				RelClase.StrRelacion = "LEFT JOIN TblClases ON TblDocumentos.StrClase = TblClases.StrIdClase" & vbCrLf
				RelTerceroDet.StrRelacion = "LEFT JOIN TblTerceros as TblTercerosDet ON TblDetalleDocumentos.StrTercero = TblTercerosDet.StrIdTercero" & vbCrLf
				RelCcostoDet.StrRelacion = "LEFT JOIN TblCCosto as TblCCostoDet ON TblDetalleDocumentos.IntEmpresa = TblCCostoDet.IntEmpresa and TblDetalleDocumentos.StrCCosto = TblCCostoDet.StrIdCCosto" & vbCrLf
				RelColor.StrRelacion = "lEFT JOIN TblColores ON TblDetalleDocumentos.StrColor = TblColores.StrIdColor" & vbCrLf
				RelTalla.StrRelacion = "lEFT JOIN TblTallas ON TblDetalleDocumentos.StrTalla = TblTallas.StrIdTalla" & vbCrLf
				RelSucursalDet.StrRelacion = "LEFT JOIN TblSucursales as SucursalD  ON TblDetalleDocumentos.IntEmpresa = SucursalD.IntEmpresa and TblDetalleDocumentos.StrSucursal = SucursalD.StrIdSucursal" & vbCrLf
				RelSubCCostoDet.StrRelacion = "LEFT JOIN TblSubCCosto as SubCCostoD ON TblDetalleDocumentos.IntEmpresa = SubCCostoD.IntEmpresa and TblDetalleDocumentos.StrSubCCosto = SubCCostoD.StrIdSubCCosto" & vbCrLf
				RelProductoP.StrRelacion = "INNER JOIN TblProductos TblProductosP ON TblDocumentos.StrProductoP  = TblProductosP.StrIdProducto " & vbCrLf
				RelParametroDoc.StrRelacion = "INNER JOIN TblDocParametro1 ON TblDocumentos.StrParametroDoc = TblDocParametro1.StrIdCodigo " & vbCrLf

			Case "Consecutivos"
				RelTransaccion.StrRelacion = "INNER JOIN TblTransacciones ON QryDocs.IntEmpresa = TblTransacciones.IntEmpresa and QryDocs.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
				PTransaccionQ.StrRelacion = "  INNER JOIN TblTransacciones ON QryConsecutivos.IntEmpresa = TblTransacciones.IntEmpresa and QryConsecutivos.StrComprobante = TblTransacciones.IntIdTransaccion" & vbCrLf

			Case "Comprobante Informe Diario", "Comprobante Informe Diario-T", "Formas De Pago"
				RelIva.StrRelacion = "INNER JOIN TblIvas ON TblProductos.IntIva = TblIvas.IntIdIva" & vbCrLf
				RelLinea.StrRelacion = "INNER JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea" & vbCrLf
				RelGrupo.StrRelacion = "INNER JOIN TblGrupos ON TblProductos.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
				PTipoPr.StrRelacion = "INNER JOIN TblTipos ON TblProductos.StrTipo = TblTipos.StrIdTipo" & vbCrLf
				RelProducto.StrRelacion = "INNER JOIN TblProductos  ON TblDetalleDocumentos.StrProducto  = TblProductos.StrIdProducto " & vbCrLf
				RelDetalledocumentos.StrRelacion = "INNER JOIN TblDocumentos ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa  and TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion  and  TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf

			Case "Cuadre"
				RelTransaccion.StrRelacion = "INNER JOIN TblTransacciones ON QryDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and QryDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
				PUsuario.StrRelacion = "Left JOIN TblUsuarios ON QryDocumentos.StrUsuario = TblUsuarios.StrIdUsuario" & vbCrLf
				RelTercero.StrRelacion = "LEFT JOIN TblTerceros ON QryDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
			Case "Documentos-Pago"
				RelTransaccion.StrRelacion = "INNER JOIN TblTransacciones ON QryDocumentosPago.IntEmpresa = TblTransacciones.IntEmpresa and QryDocumentosPago.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
				PFormaPago.StrRelacion = "LEFT JOIN TblFormasDePago ON QryDocumentosPago.IntForPago = TblFormasDePago.IntIdFormaPago" & vbCrLf
				'RelBodega.StrRelacion = "INNER JOIN TblDocumentos ON QryDocumentosPago.IntEmpresa = TblDocumentos.IntEmpresa and QryDocumentosPago.IntDocumento = TblDocumentos.IntDocumento and QryDocumentosPago.IntTransaccion = TblDocumentos.IntTransaccion" & vbCrLf
				RelBodega.StrRelacion = "INNER Join TblBodegas ON TblDocumentos.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
			Case "Documentos-Detalle"
				RelTransaccion.StrRelacion = "INNER JOIN TblTransacciones ON QryDocumentosDetalle.IntEmpresa = TblTransacciones.IntEmpresa and QryDocumentosDetalle.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
			Case "Documentos Activos"
				RelDocumento.StrRelacion = "LEFT JOIN QryDocumentos on QryDocumentos.inttransaccion = TblDocumentos.IntTransaccion and QryDocumentos.IntDocumento=TblDocumentos.IntDocumento" & vbCrLf
				RelDocPagos.StrRelacion = "INNER JOIN QryDocumentos ON QryDocumentos.IntEmpresa = TblDocPagos.IntEmpresa AND QryDocumentos.IntTransaccion = TblDocPagos.IntTipoRecibo AND QryDocumentos.IntDocumento = TblDocPagos.IntRecibo" & vbCrLf
				RelTransDoc.StrRelacion = "left JOIN TblTransacciones ON QryDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and QryDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
			Case "Admon Turno"
				RelProducto.StrRelacion = "INNER JOIN TblProductos ON TblCambioTurno.StrProducto = TblProductos.StrIdProducto" & vbCrLf
				RelCaja.StrRelacion = "INNER JOIN TblCajas ON TblCambioTurno.StrCaja = TblCajas.StrIdCaja" & vbCrLf
				RelTurno.StrRelacion = "INNER JOIN TblTurnos ON TblCambioTurno.IntTurno = TblTurnos.IntIdTurno" & vbCrLf
				RelVendedor.StrRelacion = "LEFT JOIN TblVendedores ON TblCambioTurno.StrVendedor = TblVendedores.StrIdVendedor" & vbCrLf
			Case "Puntos Colombia"
			Case "Compras Electronicas"
			Case "Comparativo Cantidad"

			Case Else
				Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)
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
		EvaluarCampos(PGrupoNivel, 0)

	End Sub

	Private Sub EvaluarCampos(ByRef PGrupoReporte As GruposReporte, ByVal Ptipo As Boolean)
		Dim j As Integer
		Try



			For j = 1 To PGrupoReporte.VItems
				PGrupoReporte.LimpiarCampos(j)
				If PGrupoReporte.AGrupoRep(j).Campo <> "" Then



					With PGrupoReporte.ACampos(j)




						Select Case Forma.Informe.CboInforme.Text
							Case "Documentos", "DocumentosT", "Horas"
								Select Case PGrupoReporte.AGrupoRep(j).Campo
									Case "Año"
										.StrCampoC = "datePart(year,TblDocumentos.DatFecha)"
										'.StrCampoC = "cast(left(TblDocumentos.DatFecha,11) as date)"
									Case "Mes"
										.StrCampoC = "datePart(Month,TblDocumentos.DatFecha)"
									Case "Dia"
										.StrCampoC = "datePart(Day,TblDocumentos.DatFecha)"

									Case "DiaSem"
										'.StrCampoC = "datePart(Weekday,TblDocumentos.DatFecha)"
										.StrCampoC = "QryDiasSem.Codigo"
										.StrCampoD = "QryDiasSem.Descripcion"
										RelDiaSem.BolRelacion = True
									Case "Bodega"
										.StrCampoC = "TblBodegas.IntIdBodega "
										.StrCampoD = "TblBodegas.StrBodega "
										RelBodega.BolRelacion = True
									Case "BodegaAux"
										.StrCampoC = "TblBodegasAux.IntIdBodega "
										.StrCampoD = "TblBodegasAux.StrBodega "
										RelBodegaAux.BolRelacion = True
									Case "Caja"
										.StrCampoC = "TblDocumentos.IntCaja "
										.StrCampoD = "TblDocumentos.IntCaja "

									Case "Cartera"
										.StrCampoC = "TblDocumentos.IntCartera "
										'.StrCampoD = " TblDocumentos.IntCartera "

									Case "CCosto"
										.StrCampoC = "TblCCosto.StrIdCCosto "
										.StrCampoD = "TblCCosto.StrDescripcion "
										RelCcosto.BolRelacion = True
									Case "Ciudad"
										.StrCampoC = "TblCiudades.StrIdCiudad "
										.StrCampoD = "TblCiudades.StrDescripcion "
										RelTercero.BolRelacion = True
										RelCiudad.BolRelacion = True
									Case "Clase"
										.StrCampoC = "TblClases.StrIdClase "
										.StrCampoD = "TblClases.StrDescripcion "
										RelClase.BolRelacion = True

									Case "Dependencia"
										.StrCampoC = "TblVinculados.IntIdVinculado "
										.StrCampoD = "TblVinculados.StrNombre "
										RelDependencia.BolRelacion = True
									Case "Documento"
										.StrCampoC = "TblDocumentos.IntTransaccion "
										.StrCampoD = "TblDocumentos.IntDocumento"
										.StrCampo1 = "TblDocumentos.DatFecha"
										Select Case Forma.CboColumna1.Text
											Case "Vence"
												.StrCampo2 = "TblDocumentos.DatVencimiento"
											Case "Doc Ref"
												.StrCampo2 = "TblDocumentos.IntDocRef"
											Case "Pedido"
												.StrCampo2 = "TblDocumentos.IntPedido"
											Case "Referencia"
												.StrCampo2 = "TblDocumentos.StrReferencia"
											Case "Referencia1"
												.StrCampo2 = "TblDocumentos.StrReferencia1"
											Case "Referencia2"
												.StrCampo2 = "TblDocumentos.StrReferencia2"
											Case "Referencia3"
												.StrCampo2 = "TblDocumentos.StrReferencia3"

										End Select
										.StrCampo3 = " TblTerceros.StrIdTercero "
										.StrCampo4 = " TblTerceros.StrNombre"


										RelTercero.BolRelacion = True
									Case "DocRef"
										.StrCampoC = "TblDocumentos.IntDocRef"
									Case "Fecha"
										.StrCampoC = "TblDocumentos.DatFecha"
										.StrCampoC = "cast(left(TblDocumentos.DatFecha,11) as date)"

									Case "Fecha1"
										.StrCampoC = "TblDocumentos.DatFecha1"
										.StrCampoC = "cast(left(TblDocumentos.DatFecha1,11) as date)"

									Case "Fecha2"
										.StrCampoC = "TblDocumentos.DatFecha2"
										.StrCampoC = "cast(left(TblDocumentos.DatFecha2,11) as date)"

									Case "Fecha3"
										.StrCampoC = "TblDocumentos.DatFecha3"
										.StrCampoC = "cast(left(TblDocumentos.DatFecha3,11) as date)"

									Case "Fecha4"
										.StrCampoC = "TblDocumentos.DatFecha4"
										.StrCampoC = "cast(left(TblDocumentos.DatFecha4,11) as date)"

									Case "FormaPago"
										.StrCampoC = " TblFormasDePago.IntIdFormaPago "
										.StrCampoD = " TblFormasDePago.StrDescripcion "
										.StrCampo1 = " Sum(TblDocumentosPago.IntValor) "
										.StrCampo1 = " TblDocumentosPago.IntValor "
										PDocumentosPago.BolRelacion = True
										PFormaPago.BolRelacion = True

									Case "Inmueble"
										.StrCampoC = "TblLocales.StrIdLocal"
										.StrCampoD = "TblLocales.StrDescripcion"
										RelInmueble.BolRelacion = True

									Case "Pedido"
										.StrCampoC = " TblDocumentos.IntPedido "
									Case "Regimen"
										.StrCampoC = "TblRegimenTrib.IntIdRegimen "
										.StrCampoD = "TblRegimenTrib.StrDescripcion "
										RelTercero.BolRelacion = True
										RelRegimenTrib.BolRelacion = True
									Case "Referencia"
										.StrCampoC = " TblReferencias.StrIdReferencia "
										.StrCampoD = " TblReferencias.StrDescripcion "
										PReferencia.BolRelacion = True
									Case "Referencia1"
										.StrCampoC = " TblDocumentos.StrReferencia1 "
										.StrCampoD = " TblDocumentos.StrReferencia1 "

									Case "Referencia2"
										.StrCampoC = " TblDocumentos.StrReferencia2 "
										.StrCampoD = " TblDocumentos.StrReferencia2 "

									Case "Referencia3"
										.StrCampoC = " TblDocumentos.StrReferencia3 "
										.StrCampoD = " TblDocumentos.StrReferencia3 "
									Case "Sector"
										.StrCampoC = "TblSectores.StrIdSector"
										.StrCampoD = "TblSectores.StrDescripcion"
										RelTercero.BolRelacion = True
										RelSector.BolRelacion = True
									Case "SectorDep"
										.StrCampoC = "TblSectoresDep.StrIdSector"
										.StrCampoD = "TblSectoresDep.StrDescripcion"
										RelTercero.BolRelacion = True
										RelDependencia.BolRelacion = True
										RelSectorDep.BolRelacion = True

									Case "SubCCosto"
										.StrCampoC = " TblSubCCosto.StrIdSubCCosto "
										.StrCampoD = " TblSubCCosto.StrDescripcion "
										PSubCCosto.BolRelacion = True
									Case "Sucursal"
										.StrCampoC = " TblSucursales.StrIdSucursal "
										.StrCampoD = " TblSucursales.StrDescripcion "
										RelSucursal.BolRelacion = True

									Case "Tercero"
										.StrCampoC = " TblTerceros.StrIdTercero "
										.StrCampoD = " TblTerceros.StrNombre "
										If Forma.ChkFiltro3.Checked Then
											.StrCampoD = "TblTerceros.StrNombreComercial" & vbCrLf
										End If
										RelTercero.BolRelacion = True
									Case "TerceroAux"
										.StrCampoC = " TblTercerosAux.StrIdTercero "
										.StrCampoD = " TblTercerosAux.StrNombre "
										RelTerceroAux.BolRelacion = True
									Case "TipoEvento"
										.StrCampoC = " TblTiposEvento.StrIdTipo "
										.StrCampoD = " TblTiposEvento.StrDescripcion "
										RelTipoEvento.BolRelacion = True

									Case "TipoTercero"
										.StrCampoC = " TblTiposTercero.IntIdTipoTercero "
										.StrCampoD = " TblTiposTercero.StrDescripcion "
										RelTipoTercero.BolRelacion = True
										RelTercero.BolRelacion = True

									Case "Transaccion"
										.StrCampoC = " TblTransacciones.IntIdTransaccion "
										.StrCampoD = " TblTransacciones.StrDescripcion "
										RelTransaccion.BolRelacion = True
									Case "Supervisor"
										.StrCampoC = " TblSupervisores.StrIdVendedor "
										.StrCampoD = " TblSupervisores.StrNombre "
										RelVendedor.BolRelacion = True
										RelSupervisor.BolRelacion = True
									Case "Usuario"
										.StrCampoC = "TblUsuarios.StrIdUsuario "
										.StrCampoD = "TblUsuarios.StrNombre "
										RelUsuario.BolRelacion = True
									Case "Vendedor"
										.StrCampoC = " TblVendedores.StrIdVendedor "
										.StrCampoD = " TblVendedores.StrNombre "
										RelVendedor.BolRelacion = True
									Case "Zona"
										.StrCampoC = " TblZonas.StrIdZona "
										.StrCampoD = " TblZonas.StrDescripcion "
										RelTercero.BolRelacion = True
										RelCiudad.BolRelacion = True
										RelZona.BolRelacion = True

									Case Cl_VariablesGlobales.DocParametro1
										.StrCampoC = " TblDocParametro1.StrIdCodigo"
										.StrCampoD = " TblDocParametro1.StrDescripcion "
										RelDocParametro1.BolRelacion = True

									Case Cl_VariablesGlobales.TerParametro1
										.StrCampoC = " TblTerParametro1.StrIdParametro "
										.StrCampoD = " TblTerParametro1.StrDescripcion "
										RelTerParametro1.BolRelacion = True
										RelTercero.BolRelacion = True

									Case Cl_VariablesGlobales.TerParametro2
										.StrCampoC = " TblTerParametro2.StrIdParametro "
										.StrCampoD = " TblTerParametro2.StrDescripcion "
										RelTercero.BolRelacion = True
										RelTerParametro2.BolRelacion = True

									Case Cl_VariablesGlobales.TerParametro3
										.StrCampoC = " TblTerParametro3.StrIdParametro "
										.StrCampoD = " TblTerParametro3.StrDescripcion "
										RelTercero.BolRelacion = True
										RelTerParametro3.BolRelacion = True

									Case Cl_VariablesGlobales.TerParametro4
										.StrCampoC = " TblTerParametro4.StrIdParametro "
										.StrCampoD = " TblTerParametro4.StrDescripcion "
										RelTercero.BolRelacion = True
										RelTerParametro4.BolRelacion = True

									Case Cl_VariablesGlobales.TerParametro5
										.StrCampoC = " TblTerParametro5.StrIdParametro "
										.StrCampoD = " TblTerParametro5.StrDescripcion "
										RelTercero.BolRelacion = True
										RelTerParametro5.BolRelacion = True
									Case "Imprimir"
										.StrCampoC = "TblDocumentos.Impresiones"
									Case "Gestionado"
										.StrCampoC = "TblDocumentos.IntGestion"


									Case ""
									Case Else

										.StrCampoC = " TblDocumentos.IntDocumento "
										Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)

								End Select
								RelTransaccion.BolRelacion = True
							Case "Detalle", "DetalleT"
								Select Case PGrupoReporte.AGrupoRep(j).Campo
									Case "Año"
										.StrCampoC = "datePart(year,TblDocumentos.DatFecha)"
										'.StrCampoC = "cast(left(TblDocumentos.DatFecha,11) as date)"
									Case "Mes"
										.StrCampoC = "datePart(Month,TblDocumentos.DatFecha)"
									Case "Dia"
										.StrCampoC = "datePart(Day,TblDocumentos.DatFecha)"


									Case "DiaSem"
										'.StrCampoC = "datePart(Weekday,TblDocumentos.DatFecha)"
										.StrCampoC = "QryDiasSem.Codigo"
										.StrCampoD = "QryDiasSem.Descripcion"
										RelDiaSem.BolRelacion = True

									Case "Barrio"
										.StrCampoC = "TblBarrios.StrIdBarrio"
										.StrCampoD = "TblBarrios.StrDescripcion"
										RelTercero.BolRelacion = True
										RelBarrio.BolRelacion = True

									Case "Bodega"
										.StrCampoC = "TblBodegas.IntIdBodega"
										.StrCampoD = "TblBodegas.StrBodega"
										RelBodega.BolRelacion = True
									Case "BodegaDet"
										.StrCampoC = "TblBodegasDet.IntIdBodega "
										.StrCampoD = "TblBodegasDet.StrBodega "
										RelBodegaDet.BolRelacion = True
									Case "BodegaAux"
										.StrCampoC = " TblBodegasAux.IntIdBodega "
										.StrCampoD = " TblBodegasAux.StrBodega "
										RelBodegaAux.BolRelacion = True
									Case "Caja"
										.StrCampoC = " TblDocumentos.IntCaja "
										.StrCampoD = " TblDocumentos.IntCaja "
									Case "CCosto"
										.StrCampoC = " TblCCosto.StrIdCCosto "
										.StrCampoD = " TblCCosto.StrDescripcion "
										RelCcosto.BolRelacion = True
									Case "CcostoDet"
										.StrCampoC = " TblCCostoDet.StrIdCCosto "
										.StrCampoD = " TblCCostoDet.StrDescripcion "
										RelCcostoDet.BolRelacion = True
									Case "Ciudad"
										.StrCampoC = "TblCiudades.StrIdCiudad"
										.StrCampoD = "TblCiudades.StrDescripcion"
										RelTercero.BolRelacion = True
										RelCiudad.BolRelacion = True
									Case "CiudadDepDet"
										.StrCampoC = "TblCiudadesDepDet.StrIdCiudad"
										.StrCampoD = "TblCiudadesDepDet.StrDescripcion"
										RelDependenciaDet.BolRelacion = True
										RelCiudadDepDet.BolRelacion = True
									Case "Clase"
										.StrCampoC = " TblClases.StrIdClase"
										.StrCampoD = " TblClases.StrDescripcion "
										RelClase.BolRelacion = True


									Case "Dependencia"
										.StrCampoC = " TblVinculados.IntIdVinculado "
										.StrCampoD = " TblVinculados.StrNombre "
										RelDependencia.BolRelacion = True
									Case "DependenciaDet"
										.StrCampoC = " TblVinculadosDet.IntIdVinculado "
										.StrCampoD = " TblVinculadosDet.StrNombre "
										RelDependenciaDet.BolRelacion = True
									Case "DocRef"
										.StrCampoC = " TblDocumentos.IntDocRef "

									Case "DocRefD"
										.StrCampoC = "TblDetalleDocumentos.IntDocRefD"
										'Case "Detalle"
										'    .StrCampoC = " TblDetalleDocumentos.IntId "
										'    .StrCampoD = " TblDetalleDocumentos.StrDescripcion1 "


									Case "Documento"
										.StrCampoC = "TblDocumentos.IntTransaccion "
										.StrCampoD = "TblDocumentos.IntDocumento "
										.StrCampo1 = "TblDocumentos.DatFecha "
										.StrCampo2 = "TblDocumentos.DatVencimiento"



										Select Case Forma.CboColumna1.Text
											Case "Tercero"
												.StrCampo3 = "TblTerceros.StrNombre"
											Case "Detalle"
												'    .StrCampo3 = "TblDetalleDocumentos.StrDescripcion1"
											Case "Observacion"
												.StrCampo3 = "TblDocumentos.StrObservaciones"
											Case ""
											Case Else


										End Select

										'.StrCampo4 = "TblTerceros.StrTelefono"
										'.StrCampo3 = "TblTerceros.StrNombre + '   ' + TblTerceros.StrTelefono"
										RelTercero.BolRelacion = True
									Case "Fecha1"
										'.StrCampoC = "Cast(TblDetalleDocumentos.DatFecha1,11 )"
										.StrCampoC = "cast(left(TblDetalleDocumentos.DatFecha1,11) as date)"
										.StrCampoD = ""
									Case "Gratis"
										.StrCampoC = "TblDetalleDocumentos.IntGratis"

									Case "Grupo"
										.StrCampoC = " TblGrupos.StrIdGrupo "
										.StrCampoD = " TblGrupos.StrDescripcion "
										RelGrupo.BolRelacion = True
									Case "Inmueble"
										.StrCampoC = "TblLocales.StrIdLocal "
										.StrCampoD = "TblLocales.StrDescripcion "
										RelInmueble.BolRelacion = True
									Case "Linea"
										.StrCampoC = "TblLineas.StrIdLinea "
										.StrCampoD = "TblLineas.StrDescripcion "
										RelLinea.BolRelacion = True
									Case Cl_VariablesGlobales.DesLote 'Lote
										.StrCampoC = " TblLotes.StrLote "
										If Cl_FuncionesBD.GetEmpresaCampoInteger("IntFechaLote") = 1 Then
											.StrCampoD = " TblLotes.DatVencimiento "
										End If

										RelLote.BolRelacion = True
									Case "Producto"
										.StrCampoC = "TblProductos.StrIdProducto "
										.StrCampoD = "TblProductos.StrDescripcion "
										.StrCampoO = "TblProductos.StrOrden "
										.StrCampo5 = Forma.CboColumna7.Tag
										.StrCampo6 = Forma.CboColumna8.Tag
										.StrCampo7 = Forma.CboColumna9.Tag
										'.StrCampo1 = "TblDetalleDocumentos.StrDescripcion1 "
										Select Case Forma.CboColumna1.Text
											Case "Tercero"
												'StrCampo3 = "TblTerceros.StrNombre"
											Case "Detalle"
												.StrCampo3 = "TblDetalleDocumentos.StrDescripcion1"
											Case ""
											Case Else


										End Select

									Case "ProductoP"
										.StrCampoC = "TblProductosP.StrIdProducto "
										.StrCampoD = "TblProductosP.StrDescripcion "
										RelProductoP.BolRelacion = True
									Case "Pedido"
										.StrCampoC = "TblDocumentos.IntPedido"
										'.StrCampoD = "TblDocumentos.IntPedido"
										RelTercero.BolRelacion = True

									Case "Proveedor"
										.StrCampoC = "TblProveedores.StrIdtercero"
										.StrCampoD = "TblProveedores.StrNombre"
										RelProveedor.BolRelacion = True

									Case "Regimen"
										.StrCampoC = "TblRegimenTrib.IntIdRegimen "
										.StrCampoD = "TblRegimenTrib.StrDescripcion "
										RelTercero.BolRelacion = True
										RelRegimenTrib.BolRelacion = True
									Case "Referencia"
										.StrCampoC = "TblReferencias.StrIdReferencia"
										.StrCampoD = "TblReferencias.StrDescripcion"
										PReferencia.BolRelacion = True
									Case "Sector"
										.StrCampoC = "TblSectores.StrIdSector"
										.StrCampoD = "TblSectores.StrDescripcion"
										RelTercero.BolRelacion = True
										RelSector.BolRelacion = True
									Case "SectorDep"
										.StrCampoC = "TblSectoresDep.StrIdSector"
										.StrCampoD = "TblSectoresDep.StrDescripcion"
										RelTercero.BolRelacion = True
										RelDependencia.BolRelacion = True
										RelSectorDep.BolRelacion = True

									Case "SubCCosto"
										.StrCampoC = "TblSubCCosto.StrIdSubCCosto  "
										.StrCampoD = "TblSubCCosto.StrDescripcion"
										PSubCCosto.BolRelacion = True
									Case "SubCCostoDet"
										.StrCampoC = "SubCCostoD.StrIdSubCCosto "
										.StrCampoD = "SubCCostoD.StrDescripcion "
										RelSubCCostoDet.BolRelacion = True

									Case "Sucursal"
										.StrCampoC = "TblSucursales.StrIdSucursal "
										.StrCampoD = "TblSucursales.StrDescripcion "
										RelSucursal.BolRelacion = True
									Case "SucursalDet"
										.StrCampoC = "SucursalD.StrIdSucursal "
										.StrCampoD = "SucursalD.StrDescripcion "
										RelSucursalDet.BolRelacion = True

									Case "Tarifa Impuesto1"
										.StrCampoC = "TblImpuesto1.IntIdCodigo "
										.StrCampoD = "TblImpuesto1.StrDescripcion "
										RelImpuesto1.BolRelacion = True

									Case "Tarifa Impuesto2"
										.StrCampoC = "TblImpuesto1.IntIdCodigo "
										.StrCampoD = "TblImpuesto1.StrDescripcion "
										RelImpuesto1.BolRelacion = True

									Case "Tarifa Iva"
										.StrCampoC = "TblIvas.IntIdIva "
										.StrCampoD = "TblIvas.StrDescripcion "
										RelIva.BolRelacion = True



									Case "Tercero"
										.StrCampoC = "TblTerceros.StrIdTercero "
										.StrCampoD = "TblTerceros.StrNombre "
										.StrCampo1 = Forma.CboColumna5.Tag
										.StrCampo2 = Forma.CboColumna6.Tag
										.StrCampo3 = Forma.CboColumna7.Tag
										.StrCampo4 = Forma.CboColumna8.Tag
										.StrCampo5 = Forma.CboColumna9.Tag
										RelTercero.BolRelacion = True
									Case "TerceroD"
										.StrCampoC = "TblTerceros.StrIdTercero "
										.StrCampoD = "TblTerceros.StrNombre "
										.StrCampo1 = "TblTerceros.StrTelefono "
										.StrCampo2 = "TblTerceros.StrDireccion"
										.StrCampo3 = "TblTerceros.IntCupo"
										.StrCampo4 = "TblTerceros.IntPlazo"
										RelTercero.BolRelacion = True
									Case "TerceroAux"
										.StrCampoC = "TblTercerosAux.StrIdTercero "
										.StrCampoD = "TblTercerosAux.StrNombre "
										RelTerceroAux.BolRelacion = True
									Case "TerceroDet"
										.StrCampoC = "TblTercerosDet.StrIdTercero "
										.StrCampoD = "TblTercerosDet.StrNombre "
										RelTerceroDet.BolRelacion = True
									Case "Tipo"
										.StrCampoC = "TblTipos.StrIdTipo "
										.StrCampoD = "TblTipos.StrDescripcion "
										RelTipo.BolRelacion = True
									Case "TipoTercero"
										.StrCampoC = " TblTiposTercero.IntIdTipoTercero "
										.StrCampoD = " TblTiposTercero.StrDescripcion "
										RelTipoTercero.BolRelacion = True
										RelTercero.BolRelacion = True
									Case "Transaccion"
										.StrCampoC = "TblTransacciones.IntIdTransaccion"
										.StrCampoD = "TblTransacciones.StrDescripcion"
									Case "Unidad"
										.StrCampoC = "TblUnidades.StrIdUnidad"
										.StrCampoD = "TblUnidades.StrDescripcion"
										RelUnidad.BolRelacion = True

									Case "Usuario"
										.StrCampoC = "TblUsuarios.StrIdUsuario"
										.StrCampoD = "TblUsuarios.StrNombre"
										RelUsuario.BolRelacion = True


									Case "Vendedor"
										.StrCampoC = "TblVendedores.StrIdVendedor "
										.StrCampoD = "TblVendedores.StrNombre "
										RelVendedor.BolRelacion = True
									Case "VendedorDet"
										.StrCampoC = "TblVendedoresDet.StrIdVendedor "
										.StrCampoD = "TblVendedoresDet.StrNombre "
										RelVendedorDet.BolRelacion = True
									Case "Zona"
										.StrCampoC = "TblZonas.StrIdZona"
										.StrCampoD = "TblZonas.StrDescripcion"
										RelCiudad.BolRelacion = True
										RelZona.BolRelacion = True

									Case "Imprimir"
										.StrCampoC = "TblDocumentos.Impresiones"
									Case "Gestionado"
										.StrCampoC = "TblDocumentos.IntGestion"
									Case ""
									Case Cl_VariablesGlobales.TerParametro1
										.StrCampoC = " TblTerParametro1.StrIdParametro "
										.StrCampoD = " TblTerParametro1.StrDescripcion "
										RelTercero.BolRelacion = True
										RelTerParametro1.BolRelacion = True
									Case Cl_VariablesGlobales.Serie
										.StrCampoC = "TblDetalleDocumentos.StrSerie"
										.StrCampoD = "TblDetalleDocumentos.StrDescripcion1"

									Case Cl_VariablesGlobales.Serie1
										.StrCampoC = "TblDetalleDocumentos.StrSerie1"
										.StrCampoD = ""
									Case Cl_VariablesGlobales.Serie2
										.StrCampoC = "TblDetalleDocumentos.StrSerie2"
										.StrCampoD = ""
									Case Cl_VariablesGlobales.Serie3
										.StrCampoC = "TblDetalleDocumentos.StrSerie3"
										.StrCampoD = ""
									Case Cl_VariablesGlobales.ProdParametro1
										.StrCampoC = " TblProdParametro1.StrIdPParametro1 "
										.StrCampoD = " TblProdParametro1.StrDescripcion "
										RelProdParametro1.BolRelacion = True

									Case Cl_VariablesGlobales.ProdParametro2
										.StrCampoC = "TblProdParametro2.StrIdPParametro"
										.StrCampoD = "TblProdParametro2.StrDescripcion"
										RelProdParametro2.BolRelacion = True

									Case Cl_VariablesGlobales.ProdParametro3
										.StrCampoC = "TblProdParametro3.StrIdPParametro"
										.StrCampoD = "TblProdParametro3.StrDescripcion"
										RelProdParametro3.BolRelacion = True

									Case Cl_VariablesGlobales.ProdParametro4
										.StrCampoC = "TblProdParametro4.StrIdPParametro"
										.StrCampoD = "TblProdParametro4.StrDescripcion"
										RelProdParametro4.BolRelacion = True

									Case Cl_VariablesGlobales.ProdParametro5
										.StrCampoC = "TblProdParametro5.StrIdPParametro"
										.StrCampoD = "TblProdParametro5.StrDescripcion"
										RelProdParametro5.BolRelacion = True

									Case Cl_VariablesGlobales.ProdParametro6
										.StrCampoC = "TblProdParametro6.StrIdPParametro"
										.StrCampoD = "TblProdParametro6.StrDescripcion"
										RelProdParametro6.BolRelacion = True
									Case Cl_VariablesGlobales.DocParametro1
										.StrCampoC = "TblDocParametro1.StrIdCodigo"
										.StrCampoD = "TblDocParametro1.StrDescripcion"
										RelParametroDoc.BolRelacion = True
									Case "Talla"
										.StrCampoC = "TblTallas.StrIdTalla"
										.StrCampoD = "TblTallas.StrDescripcion"
										RelTalla.BolRelacion = True
									Case "Color"
										.StrCampoC = "TblColores.StrIdColor"
										.StrCampoD = "TblColores.StrDescripcion"
										RelColor.BolRelacion = True
									Case Else
										.StrCampoC = " TblDocumentos.IntDocumento "
										Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)


								End Select

							Case "Comparativo Cantidad"
								Select Case PGrupoReporte.AGrupoRep(j).Campo
									Case "Transaccion"
										.StrCampoC = " TblTransacciones.IntIdTransaccion "
										.StrCampoD = " TblTransacciones.StrDescripcion "
										RelTransaccion.BolRelacion = True
									Case "Documento"
										.StrCampoC = " TblDocumentos.IntTransaccion "
										.StrCampoD = " TblDocumentos.IntDocumento "
										.StrCampo1 = " TblDocumentos.IntTranAux "
										.StrCampo2 = " TblDocumentos.IntDocRef"

								End Select

							Case "Consecutivos"
								Select Case PGrupoReporte.AGrupoRep(j).Campo
									Case "Transaccion"
										.StrCampoC = " TblTransacciones.IntIdTransaccion "
										.StrCampoD = " TblTransacciones.StrDescripcion "
										If Ptipo Then
											PTransaccionQ.BolRelacion = True
										Else
											RelTransaccion.BolRelacion = True
										End If





									Case "Documento"
										If Ptipo Then
											.StrCampoC = " QryConsecutivos.IntDocumento "

										Else
											.StrCampoC = " QryDocs.IntDocumento "
											.StrCampo1 = " QryDocs.DatFecha "



										End If

									Case ""


									Case Else

										Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)

								End Select
							Case "Comparativo"
							Case "Comprobante Informe Diario", "Comprobante Informe Diario-T"
								Select Case PGrupoReporte.AGrupoRep(j).Campo

									Case "Caja"
										.StrCampoC = " TblDocumentos.IntCaja "
										.StrCampoD = " TblDocumentos.IntCaja "

									Case "Documento"
										.StrCampoC = " TblDocumentos.IntTransaccion "
										.StrCampoD = " TblDocumentos.IntDocumento "
										.StrCampo1 = " TblDocumentos.DatFecha "
										.StrCampo2 = " TblDocumentos.DatVencimiento"
										.StrCampo3 = " TblTerceros.StrNombre"
										RelTercero.BolRelacion = True
									Case "Establecimiento"
										.StrCampoC = ""
										.StrCampoD = ""
									Case "Grupo"
										.StrCampoC = " TblGrupos.StrIdGrupo "
										.StrCampoD = " TblGrupos.StrDescripcion "
										RelGrupo.BolRelacion = True
										RelProducto.BolRelacion = True
										RelDetalledocumentos.BolRelacion = True
									Case "Linea"
										.StrCampoC = " TblLineas.StrIdLinea "
										.StrCampoD = " TblLineas.StrDescripcion "
										RelLinea.BolRelacion = True
										RelProducto.BolRelacion = True
										RelDetalledocumentos.BolRelacion = True

									Case "Producto"
										.StrCampoC = " TblProductos.StrIdProducto "
										.StrCampoD = " TblProductos.StrDescripcion "
										RelProducto.BolRelacion = True


									Case "Tarifa Iva"
										.StrCampoC = " TblIvas.IntIdIva "
										.StrCampoD = " TblIvas.StrDescripcion "
										RelIva.BolRelacion = True

									Case "Transaccion"
										.StrCampoC = " TblTransacciones.IntIdTransaccion "
										.StrCampoD = " TblTransacciones.StrDescripcion "
										.StrCampo1 = " TblTransacciones.StrResolucion "
										RelTransaccion.BolRelacion = True

									Case "Tipo"
										.StrCampoC = " TblTipos.StrIdTipo "
										.StrCampoD = " TblTipos.StrDescripcion "
										PTipoPr.BolRelacion = True
										RelProducto.BolRelacion = True
										RelDetalledocumentos.BolRelacion = True

									Case "Usuario"
										.StrCampoC = "TblUsuarios.StrIdUsuario"
										.StrCampoD = "TblUsuarios.StrNombre"
										RelUsuario.BolRelacion = True
									Case ""
									Case Else
										.StrCampoC = " TblDocumentos.IntDocumento "
										Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)

								End Select
							Case "Cuadre"
								Select Case PGrupoReporte.AGrupoRep(j).Campo
									Case "Transaccion"
										.StrCampoC = " TblTransacciones.IntIdTransaccion "
										.StrCampoD = " TblTransacciones.StrDescripcion "
										RelTransaccion.BolRelacion = True

									Case "Documento"
										.StrCampoC = " QryDocumentos.IntTransaccion "
										.StrCampoD = " QryDocumentos.IntDocumento "
										.StrCampo1 = " QryDocumentos.DatFecha "
										.StrCampo2 = " TblTerceros.StrIdTercero "
										.StrCampo3 = " TblTerceros.StrNombre "
										RelTercero.BolRelacion = True
									Case "Caja"
										.StrCampoC = " QryDocumentos.IntCaja"
										.StrCampoD = " QryDocumentos.IntCaja"
									Case "Usuario"
										.StrCampoC = " TblUsuarios.StrIdUsuario "
										.StrCampoD = " TblUsuarios.StrNombre "
										PUsuario.BolRelacion = True

									Case ""
									Case Else
										Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)


								End Select
							Case "Documentos-Pago"
								Select Case PGrupoReporte.AGrupoRep(j).Campo
									Case "Transaccion"
										.StrCampoC = " TblTransacciones.IntIdTransaccion "
										.StrCampoD = " TblTransacciones.StrDescripcion "
										RelTransaccion.BolRelacion = True
									Case "Documento"
										.StrCampoC = " QryDocumentosPago.IntTransaccion "
										.StrCampoD = " QryDocumentosPago.IntDocumento "
										.StrCampo1 = " QryDocumentosPago.DatFecha "
									Case "FormaPago"
										.StrCampoC = " TblFormasDePago.IntIdFormaPago "
										.StrCampoD = " TblFormasDePago.StrDescripcion "
										PFormaPago.BolRelacion = True
									Case "Bodega"
										.StrCampoC = "TblBodegas.IntIdBodega "
										.StrCampoD = "TblBodegas.StrBodega "
										RelBodega.BolRelacion = True
									Case "Tercero"
										.StrCampoC = "TblTerceros.StrIdTercero "
										.StrCampoD = "TblTerceros.StrNombre "
										RelTercero.BolRelacion = True
									Case "Vendedor"
										.StrCampoC = "TblVendedores.StrIdVendedor "
										.StrCampoD = "TblVendedores.StrNombre "
										RelVendedor.BolRelacion = True
									Case "Usuario"
										.StrCampoC = "TblUsuarios.StrIdUsuario "
										.StrCampoD = "TblUsuarios.StrNombre "
										RelUsuario.BolRelacion = True
									Case ""
									Case Else
										Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)

								End Select
							Case "Documentos-Detalle"
								Select Case PGrupoReporte.AGrupoRep(j).Campo
									Case "Transaccion"
										.StrCampoC = " TblTransacciones.IntIdTransaccion "
										.StrCampoD = " TblTransacciones.StrDescripcion "
										RelTransaccion.BolRelacion = True

									Case "Documento"
										.StrCampoC = " QryDocumentosDetalle.IntTransaccion "
										.StrCampoD = " QryDocumentosDetalle.IntDocumento "
										'.StrCampo1 = " QryDocumentosPago.DatFecha "
									Case ""
									Case Else
										Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)

								End Select
							Case "Cierre Diario"
								Select Case PGrupoReporte.AGrupoRep(j).Campo

									Case "Documento"
										.StrCampoC = " TblDocumentos.IntTransaccion "
										.StrCampoD = " TblDocumentos.IntDocumento "
										.StrCampo1 = " TblTerceros.StrIdTercero "
										RelTercero.BolRelacion = True
									Case "Producto"
										.StrCampoC = "TblProductos.StrIdProducto "
										.StrCampoD = "TblProductos.StrDescripcion "
										.StrCampoO = "TblProductos.StrOrden "
									Case "Caja"
										.StrCampoC = " TblEstacionesPos.StrIdestacion "
										.StrCampoD = " TblEstacionesPos.StrDescripcion "
										RelEstacion.BolRelacion = True
									Case "Transaccion"
										.StrCampoC = " TblTransacciones.IntIdTransaccion "
										.StrCampoD = " TblTransacciones.StrDescripcion "
										RelTransaccion.BolRelacion = True
									Case "FormaPago"
										.StrCampoC = " TblFormasDePago.IntIdFormaPago "
										.StrCampoD = " TblFormasDePago.StrDescripcion "
										PFormaPago.BolRelacion = True
									Case ""
									Case Else

										Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)

								End Select
								RelTransaccion.BolRelacion = True
							Case "Documentos Activos"
								Select Case PGrupoReporte.AGrupoRep(j).Campo

									Case "Documento"
										.StrCampoC = " QryDocumentos.IntTransaccion "
										.StrCampoD = " QryDocumentos.IntDocumento "
									Case "Transaccion"
										.StrCampoC = " TblTransacciones.IntIdTransaccion "
										.StrCampoD = " TblTransacciones.StrDescripcion "
										RelTransaccion.BolRelacion = True
									Case ""
									Case Else
										Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)

								End Select
							Case "Admon Turno"
								Select Case PGrupoReporte.AGrupoRep(j).Campo
									Case "Producto"
										.StrCampoC = " TblProductos.StrIdProducto "
										.StrCampoD = " TblProductos.StrDescripcion "
										RelProducto.BolRelacion = True
									Case "Caja"
										.StrCampoC = " TblCajas.StrIdCaja "
										.StrCampoD = " TblCajas.StrDescripcion "
										RelCaja.BolRelacion = True
									Case "Turno"
										.StrCampoC = " TblTurnos.IntIdTurno "
										.StrCampoD = " TblTurnos.StrDescripcion "
										RelTurno.BolRelacion = True
									Case "Vendedor"
										.StrCampoC = " TblVendedores.StrIdVendedor "
										.StrCampoD = " TblVendedores.StrNombre "
										RelVendedor.BolRelacion = True
									Case ""
									Case Else
										Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)

								End Select
							Case "Puntos Colombia"
								Select Case PGrupoReporte.AGrupoRep(j).Campo
									Case "CCosto"
										.StrCampoC = "TblCCosto.StrIdCCosto "
										.StrCampoD = "TblCCosto.StrDescripcion "
										RelCcosto.BolRelacion = True
									Case "Ciudad"
										.StrCampoC = "TblCiudades.StrIdCiudad "
										.StrCampoD = "TblCiudades.StrDescripcion "
										RelTercero.BolRelacion = True
										RelCiudad.BolRelacion = True
									Case "Documento"
										.StrCampoC = "TblDocumentos.IntTransaccion "
										.StrCampoD = "TblDocumentos.IntDocumento"
										.StrCampo1 = "TblTransaccionesPuntosColombia.DatFechaHora"
										.StrCampo2 = "TblDocumentos.IntDocRef"
										.StrCampo4 = " TblTerceros.StrNombre"
										RelTercero.BolRelacion = True
									Case "SubCCosto"
										.StrCampoC = " TblSubCCosto.StrIdSubCCosto "
										.StrCampoD = " TblSubCCosto.StrDescripcion "
										PSubCCosto.BolRelacion = True
									Case "Tercero"
										.StrCampoC = " TblTerceros.StrIdTercero "
										.StrCampoD = " TblTerceros.StrNombre "
										If Forma.ChkFiltro3.Checked Then
											.StrCampoD = "TblTerceros.StrNombreComercial" & vbCrLf
										End If
										RelTercero.BolRelacion = True
									Case "Transaccion"
										.StrCampoC = " TblTransacciones.IntIdTransaccion "
										.StrCampoD = " TblTransacciones.StrDescripcion "
										RelTransaccion.BolRelacion = True
									Case "Estatus"
										.StrCampoC = " tbltransaccionespuntoscolombia.IntExitoso "
										.StrCampoD = " Case When tbltransaccionespuntoscolombia.IntExitoso =1 Then  'Exitoso' else 'Fallido' end "
									Case "Tipo de Proceso"
										.StrCampoC = " TBLTRANSACCIONESPUNTOSCOLOMBIA.IntTipoTransaccion "
										.StrCampoD = " case when TBLTRANSACCIONESPUNTOSCOLOMBIA.IntTipoTransaccion = 2 then  'Redención' when TBLTRANSACCIONESPUNTOSCOLOMBIA.IntTipoTransaccion = 3 then  'Acumulación' when TBLTRANSACCIONESPUNTOSCOLOMBIA.IntTipoTransaccion = 4 then  'Anulación' end "

									Case ""
									Case Else
										.StrCampoC = " TblDocumentos.IntDocumento "
										Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)
								End Select
							Case "Compras Electronicas"
								Select Case PGrupoReporte.AGrupoRep(j).Campo
									Case "Transaccion"
										.StrCampoC = " TblTransacciones.IntIdTransaccion "
										.StrCampoD = " TblTransacciones.StrDescripcion "
										RelTransaccion.BolRelacion = True
									Case "Documento"
										.StrCampoC = " TblDocumentos.IntTransaccion "
										.StrCampoD = " TblDocumentos.IntDocumento "
										.StrCampo1 = " TblTerceros.StrIdTercero "
										RelTransaccion.BolRelacion = True
										RelTercero.BolRelacion = True
									Case Else
										Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)
								End Select

							Case "Formas De Pago"

								RelTransaccion.BolRelacion = True
							Case Else
								Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)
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

		If RelDetalledocumentos.BolRelacion Then
			Strsql += RelDetalledocumentos.StrRelacion
		End If
		If RelTransaccion.BolRelacion Then
			Strsql += RelTransaccion.StrRelacion
		End If
		If PTransaccionQ.BolRelacion Then
			Strsql += PTransaccionQ.StrRelacion
		End If
		If RelTercero.BolRelacion Then
			Strsql += RelTercero.StrRelacion
		End If
		If RelTerceroDet.BolRelacion Then
			Strsql += RelTerceroDet.StrRelacion
		End If
		If RelTerceroAux.BolRelacion Then
			Strsql += RelTerceroAux.StrRelacion
		End If
		If RelTipoTercero.BolRelacion Then
			Strsql += RelTipoTercero.StrRelacion
		End If
		If RelDependencia.BolRelacion Then
			Strsql += RelDependencia.StrRelacion
		End If

		If RelSectorDep.BolRelacion Then
			Strsql += RelSectorDep.StrRelacion
		End If
		If RelDependenciaDet.BolRelacion Then
			Strsql += RelDependenciaDet.StrRelacion
		End If
		If RelSucursal.BolRelacion Then
			Strsql += RelSucursal.StrRelacion
		End If
		If RelSucursalDet.BolRelacion Then
			Strsql += RelSucursalDet.StrRelacion
		End If
		If RelCcosto.BolRelacion Then
			Strsql += RelCcosto.StrRelacion
		End If
		If RelCcostoDet.BolRelacion Then
			Strsql += RelCcostoDet.StrRelacion
		End If
		If PSubCCosto.BolRelacion Then
			Strsql += PSubCCosto.StrRelacion
		End If
		If RelSubCCostoDet.BolRelacion Then
			Strsql += RelSubCCostoDet.StrRelacion
		End If
		If RelCiudad.BolRelacion Then
			Strsql += RelCiudad.StrRelacion
		End If
		If RelBarrio.BolRelacion Then
			Strsql += RelBarrio.StrRelacion
		End If

		If RelRegimenTrib.BolRelacion Then
			Strsql += RelRegimenTrib.StrRelacion
		End If

		If RelSector.BolRelacion Then
			Strsql += RelSector.StrRelacion
		End If

		If RelCiudadDepDet.BolRelacion Then
			Strsql += RelCiudadDepDet.StrRelacion
		End If
		If RelZona.BolRelacion Then
			Strsql += RelZona.StrRelacion
		End If
		If RelVendedor.BolRelacion Then
			Strsql += RelVendedor.StrRelacion
		End If
		If RelSupervisor.BolRelacion Then
			Strsql += RelSupervisor.StrRelacion
		End If
		If RelVendedorDet.BolRelacion Then
			Strsql += RelVendedorDet.StrRelacion
		End If
		If RelUsuario.BolRelacion Then
			Strsql += RelUsuario.StrRelacion
		End If
		If RelClase.BolRelacion Then
			Strsql += RelClase.StrRelacion
		End If
		If RelTerParametro1.BolRelacion Then
			Strsql += RelTerParametro1.StrRelacion
		End If
		If RelTerParametro2.BolRelacion Then
			Strsql += RelTerParametro2.StrRelacion
		End If
		If RelTerParametro3.BolRelacion Then
			Strsql += RelTerParametro3.StrRelacion
		End If
		If RelTerParametro4.BolRelacion Then
			Strsql += RelTerParametro4.StrRelacion
		End If
		If RelTerParametro5.BolRelacion Then
			Strsql += RelTerParametro5.StrRelacion
		End If
		If RelDocParametro1.BolRelacion Then
			Strsql += RelDocParametro1.StrRelacion
		End If
		If RelInmueble.BolRelacion Then
			Strsql += RelInmueble.StrRelacion
		End If
		If RelProducto.BolRelacion Then
			Strsql += RelProducto.StrRelacion
		End If
		If RelProductoP.BolRelacion Then
			Strsql += RelProductoP.StrRelacion
		End If
		If RelGrupo.BolRelacion Then
			Strsql += RelGrupo.StrRelacion
		End If
		If RelLinea.BolRelacion Then
			Strsql += RelLinea.StrRelacion
		End If
		If RelLote.BolRelacion Then
			Strsql += RelLote.StrRelacion
		End If
		If RelTipo.BolRelacion Then
			Strsql += RelTipo.StrRelacion
		End If
		If RelProdParametro1.BolRelacion Then
			Strsql += RelProdParametro1.StrRelacion
		End If
		If RelProdParametro2.BolRelacion Then
			Strsql += RelProdParametro2.StrRelacion & vbCrLf
		End If
		If RelProdParametro3.BolRelacion Then
			Strsql += RelProdParametro3.StrRelacion & vbCrLf
		End If
		If RelProdParametro4.BolRelacion Then
			Strsql += RelProdParametro4.StrRelacion & vbCrLf
		End If
		If RelProdParametro5.BolRelacion Then
			Strsql += RelProdParametro5.StrRelacion & vbCrLf
		End If
		If RelProdParametro6.BolRelacion Then
			Strsql += RelProdParametro6.StrRelacion & vbCrLf
		End If
		If RelParametroDoc.BolRelacion Then
			Strsql += RelParametroDoc.StrRelacion & vbCrLf
		End If
		If RelProveedor.BolRelacion Then
			Strsql += RelProveedor.StrRelacion & vbCrLf
		End If
		If RelTipoEvento.BolRelacion Then
			Strsql += RelTipoEvento.StrRelacion
		End If
		If PTipoPr.BolRelacion Then
			Strsql += PTipoPr.StrRelacion
		End If
		If RelBodega.BolRelacion Then
			Strsql += RelBodega.StrRelacion
		End If
		If RelBodegaDet.BolRelacion Then
			Strsql += RelBodegaDet.StrRelacion
		End If
		If RelBodegaAux.BolRelacion Then
			Strsql += RelBodegaAux.StrRelacion
		End If
		If RelUnidad.BolRelacion Then
			Strsql += RelUnidad.StrRelacion
		End If
		If RelIva.BolRelacion Then
			Strsql += RelIva.StrRelacion
		End If
		If RelImpuesto1.BolRelacion Then
			Strsql += RelImpuesto1.StrRelacion
		End If
		If RelImpuesto2.BolRelacion Then
			Strsql += RelImpuesto2.StrRelacion
		End If
		If PReferencia.BolRelacion Then
			Strsql += PReferencia.StrRelacion
		End If
		If PDocumentosPago.BolRelacion Then
			Strsql += PDocumentosPago.StrRelacion
		End If
		If PFormaPago.BolRelacion Then
			Strsql += PFormaPago.StrRelacion
		End If
		If PUsuario.BolRelacion Then
			Strsql += PUsuario.StrRelacion
		End If

		If RelDiaSem.BolRelacion Then
			Strsql += RelDiaSem.StrRelacion
		End If
		If RelEstacion.BolRelacion Then
			Strsql += RelEstacion.StrRelacion
		End If
		If RelColor.BolRelacion Then
			Strsql += RelColor.StrRelacion
		End If
		If RelTalla.BolRelacion Then
			Strsql += RelTalla.StrRelacion
		End If
		If RelDocumento.BolRelacion Then
			Strsql += RelDocumento.StrRelacion
		End If
		If RelDocPagos.BolRelacion Then
			Strsql += RelDocPagos.StrRelacion
		End If
		If RelTransDoc.BolRelacion Then
			Strsql += RelTransDoc.StrRelacion
		End If
		If RelCaja.BolRelacion Then
			Strsql += RelCaja.StrRelacion
		End If
		If RelTurno.BolRelacion Then
			Strsql += RelTurno.StrRelacion
		End If

		Return Strsql

	End Function
	Public Sub CargarComboLista(ByVal Pinforme As String)

		Try


			Select Case Pinforme
				Case "Documentos", "DocumentosT"
					ReDim Forma.GrupoReporte.ALista(46)
					Forma.GrupoReporte.ALista(0) = "Año"
					Forma.GrupoReporte.ALista(1) = "Bodega"
					Forma.GrupoReporte.ALista(2) = "BodegaAux"
					Forma.GrupoReporte.ALista(3) = "Caja"
					Forma.GrupoReporte.ALista(4) = "Cartera"
					Forma.GrupoReporte.ALista(5) = "CCosto"
					Forma.GrupoReporte.ALista(6) = "Ciudad"
					Forma.GrupoReporte.ALista(7) = "Clase"
					Forma.GrupoReporte.ALista(8) = "Dependencia"
					Forma.GrupoReporte.ALista(9) = "Dia"
					Forma.GrupoReporte.ALista(10) = "DiaSem"
					Forma.GrupoReporte.ALista(11) = "Documento"
					Forma.GrupoReporte.ALista(12) = "DocRef"
					Forma.GrupoReporte.ALista(13) = "Fecha"
					Forma.GrupoReporte.ALista(14) = "Gestionado"
					Forma.GrupoReporte.ALista(15) = "Imprimir"
					Forma.GrupoReporte.ALista(16) = "Inmueble"
					Forma.GrupoReporte.ALista(17) = "Mes"
					Forma.GrupoReporte.ALista(18) = "Pedido"
					Forma.GrupoReporte.ALista(19) = "Regimen"
					Forma.GrupoReporte.ALista(20) = "Referencia"
					Forma.GrupoReporte.ALista(21) = "Referencia1"
					Forma.GrupoReporte.ALista(22) = "Referencia2"
					Forma.GrupoReporte.ALista(23) = "Referencia3"
					Forma.GrupoReporte.ALista(24) = "Sector"
					Forma.GrupoReporte.ALista(25) = "SectorDep"
					Forma.GrupoReporte.ALista(26) = "Sucursal"
					Forma.GrupoReporte.ALista(27) = "SubCCosto"
					Forma.GrupoReporte.ALista(28) = "Supervisor"
					Forma.GrupoReporte.ALista(29) = "Tercero"
					Forma.GrupoReporte.ALista(30) = "TerceroAux"
					Forma.GrupoReporte.ALista(31) = "TipoEvento"
					Forma.GrupoReporte.ALista(32) = "TipoTercero"
					Forma.GrupoReporte.ALista(33) = "Transaccion"
					Forma.GrupoReporte.ALista(34) = "Usuario"
					Forma.GrupoReporte.ALista(35) = "Vendedor"
					Forma.GrupoReporte.ALista(36) = "Zona"
					Forma.GrupoReporte.ALista(37) = Cl_VariablesGlobales.DocParametro1
					Forma.GrupoReporte.ALista(38) = Cl_VariablesGlobales.TerParametro1
					Forma.GrupoReporte.ALista(39) = Cl_VariablesGlobales.TerParametro2
					Forma.GrupoReporte.ALista(40) = Cl_VariablesGlobales.TerParametro3
					Forma.GrupoReporte.ALista(41) = Cl_VariablesGlobales.TerParametro4
					Forma.GrupoReporte.ALista(42) = Cl_VariablesGlobales.TerParametro5
					Forma.GrupoReporte.ALista(43) = "Fecha1"
					Forma.GrupoReporte.ALista(44) = "Fecha2"
					Forma.GrupoReporte.ALista(45) = "Fecha3"
					Forma.GrupoReporte.ALista(46) = "Fecha4"

				Case "Detalle", "DetalleT"
					ReDim Forma.GrupoReporte.ALista(65)
					Forma.GrupoReporte.ALista(0) = "Año"
					Forma.GrupoReporte.ALista(1) = "Barrio"
					Forma.GrupoReporte.ALista(2) = "Bodega"
					Forma.GrupoReporte.ALista(3) = "BodegaDet"
					Forma.GrupoReporte.ALista(4) = "Caja"
					Forma.GrupoReporte.ALista(5) = "CCosto"
					Forma.GrupoReporte.ALista(6) = "CcostoDet"
					Forma.GrupoReporte.ALista(7) = "Ciudad"
					Forma.GrupoReporte.ALista(8) = "CiudadDepDet"
					Forma.GrupoReporte.ALista(9) = "Clase"
					Forma.GrupoReporte.ALista(10) = "Color"
					Forma.GrupoReporte.ALista(11) = "Dia"
					Forma.GrupoReporte.ALista(12) = "DiaSem"
					Forma.GrupoReporte.ALista(13) = "Dependencia"
					Forma.GrupoReporte.ALista(14) = "DependenciaDet"
					Forma.GrupoReporte.ALista(15) = "DocRef"
					Forma.GrupoReporte.ALista(16) = "DocRefD"
					Forma.GrupoReporte.ALista(17) = "Documento"
					Forma.GrupoReporte.ALista(18) = "Fecha1"
					Forma.GrupoReporte.ALista(19) = "Gratis"
					Forma.GrupoReporte.ALista(20) = "Gestionado"
					Forma.GrupoReporte.ALista(21) = "Grupo"
					Forma.GrupoReporte.ALista(22) = "Imprimir"
					Forma.GrupoReporte.ALista(23) = "Inmueble"
					Forma.GrupoReporte.ALista(24) = "Linea"
					Forma.GrupoReporte.ALista(25) = "Mes"
					Forma.GrupoReporte.ALista(26) = "Pedido"
					Forma.GrupoReporte.ALista(27) = "Producto"
					Forma.GrupoReporte.ALista(28) = "ProductoP"
					Forma.GrupoReporte.ALista(29) = "Proveedor"
					Forma.GrupoReporte.ALista(30) = "Referencia"
					Forma.GrupoReporte.ALista(31) = "Sector"
					Forma.GrupoReporte.ALista(32) = "SectorDep"
					Forma.GrupoReporte.ALista(33) = "Sucursal"
					Forma.GrupoReporte.ALista(34) = "SucursalDet"
					Forma.GrupoReporte.ALista(35) = "SubCCosto"
					Forma.GrupoReporte.ALista(36) = "SubCCostoDet"
					Forma.GrupoReporte.ALista(37) = "Talla"
					Forma.GrupoReporte.ALista(38) = "Tarifa Iva"
					Forma.GrupoReporte.ALista(39) = "Tercero"
					Forma.GrupoReporte.ALista(40) = "TerceroAux"
					Forma.GrupoReporte.ALista(41) = "TerceroD"
					Forma.GrupoReporte.ALista(42) = "TerceroDet"
					Forma.GrupoReporte.ALista(43) = "Tipo"
					Forma.GrupoReporte.ALista(44) = "TipoTercero"
					Forma.GrupoReporte.ALista(45) = "Transaccion"
					Forma.GrupoReporte.ALista(46) = "Unidad"
					Forma.GrupoReporte.ALista(47) = "Usuario"
					Forma.GrupoReporte.ALista(48) = "Vendedor"
					Forma.GrupoReporte.ALista(49) = "VendedorDet"
					Forma.GrupoReporte.ALista(50) = "Zona"
					Forma.GrupoReporte.ALista(51) = Cl_VariablesGlobales.TerParametro1
					Forma.GrupoReporte.ALista(52) = Cl_VariablesGlobales.DesLote
					Forma.GrupoReporte.ALista(53) = Cl_VariablesGlobales.Serie
					Forma.GrupoReporte.ALista(54) = Cl_VariablesGlobales.Serie1
					Forma.GrupoReporte.ALista(55) = Cl_VariablesGlobales.Serie2
					Forma.GrupoReporte.ALista(56) = Cl_VariablesGlobales.Serie3
					Forma.GrupoReporte.ALista(57) = Cl_VariablesGlobales.ProdParametro1
					Forma.GrupoReporte.ALista(58) = Cl_VariablesGlobales.ProdParametro2
					Forma.GrupoReporte.ALista(59) = Cl_VariablesGlobales.ProdParametro3
					Forma.GrupoReporte.ALista(60) = Cl_VariablesGlobales.ProdParametro4
					Forma.GrupoReporte.ALista(61) = Cl_VariablesGlobales.ProdParametro5
					Forma.GrupoReporte.ALista(62) = "Tarifa Impuesto1"
					Forma.GrupoReporte.ALista(63) = "Tarifa Impuesto2"
					Forma.GrupoReporte.ALista(64) = Cl_VariablesGlobales.ProdParametro6
					Forma.GrupoReporte.ALista(65) = Cl_VariablesGlobales.DocParametro1


				Case "Consecutivos"
					ReDim Forma.GrupoReporte.ALista(1)
					Forma.GrupoReporte.ALista(0) = "Transaccion"
					Forma.GrupoReporte.ALista(1) = "Documento"

				Case "Comparativo"
				Case "Comparativo Cantidad"
					ReDim Forma.GrupoReporte.ALista(1)
					Forma.GrupoReporte.ALista(0) = "Transaccion"
					Forma.GrupoReporte.ALista(1) = "Documento"

				Case "Comprobante Informe Diario", "Comprobante Informe Diario-T"
					ReDim Forma.GrupoReporte.ALista(9)
					Forma.GrupoReporte.ALista(0) = "Caja"
					Forma.GrupoReporte.ALista(1) = "Documento"
					Forma.GrupoReporte.ALista(2) = "Establecimiento"
					Forma.GrupoReporte.ALista(3) = "Grupo"
					Forma.GrupoReporte.ALista(4) = "Linea"
					Forma.GrupoReporte.ALista(5) = "Producto"
					Forma.GrupoReporte.ALista(6) = "Tarifa Iva"
					Forma.GrupoReporte.ALista(7) = "Tipo"
					Forma.GrupoReporte.ALista(8) = "Transaccion"
					Forma.GrupoReporte.ALista(9) = "Usuario"

				Case "Cuadre"
					ReDim Forma.GrupoReporte.ALista(3)
					Forma.GrupoReporte.ALista(0) = "Transaccion"
					Forma.GrupoReporte.ALista(1) = "Documento"
					Forma.GrupoReporte.ALista(2) = "Caja"
					Forma.GrupoReporte.ALista(3) = "Usuario"
				Case "Documentos-Pago"
					ReDim Forma.GrupoReporte.ALista(6)
					Forma.GrupoReporte.ALista(0) = "Transaccion"
					Forma.GrupoReporte.ALista(1) = "Documento"
					Forma.GrupoReporte.ALista(2) = "FormaPago"
					Forma.GrupoReporte.ALista(3) = "Bodega"
					Forma.GrupoReporte.ALista(4) = "Tercero"
					Forma.GrupoReporte.ALista(5) = "Vendedor"
					Forma.GrupoReporte.ALista(6) = "Usuario"

				Case "Documentos-Detalle"
					ReDim Forma.GrupoReporte.ALista(1)
					Forma.GrupoReporte.ALista(0) = "Transaccion"
					Forma.GrupoReporte.ALista(1) = "Documento"
				Case "Horas"
					ReDim Forma.GrupoReporte.ALista(3)
					Forma.GrupoReporte.ALista(0) = "Fecha"
					Forma.GrupoReporte.ALista(1) = "Transaccion"
					Forma.GrupoReporte.ALista(2) = "Año"
					Forma.GrupoReporte.ALista(3) = "Mes"
				Case "Cierre Diario"
					ReDim Forma.GrupoReporte.ALista(3)
					Forma.GrupoReporte.ALista(0) = "Documento"
					Forma.GrupoReporte.ALista(1) = "Transaccion"
					Forma.GrupoReporte.ALista(2) = "Caja"
					Forma.GrupoReporte.ALista(3) = "FormaPago"
				Case "Documentos Activos"
					ReDim Forma.GrupoReporte.ALista(1)
					Forma.GrupoReporte.ALista(0) = "Documento"
					Forma.GrupoReporte.ALista(1) = "Transaccion"
				Case "Admon Turno"
					ReDim Forma.GrupoReporte.ALista(3)
					Forma.GrupoReporte.ALista(0) = "Caja"
					Forma.GrupoReporte.ALista(1) = "Turno"
					Forma.GrupoReporte.ALista(2) = "Producto"
					Forma.GrupoReporte.ALista(3) = "Vendedor"
				Case "Puntos Colombia"
					ReDim Forma.GrupoReporte.ALista(7)
					Forma.GrupoReporte.ALista(0) = "Transaccion"
					Forma.GrupoReporte.ALista(1) = "Documento"
					Forma.GrupoReporte.ALista(2) = "Ciudad"
					Forma.GrupoReporte.ALista(3) = "CCosto"
					Forma.GrupoReporte.ALista(4) = "Tercero"
					Forma.GrupoReporte.ALista(5) = "Tipo de Proceso"
					Forma.GrupoReporte.ALista(6) = "Estatus"
				Case "Compras Electronicas"
					ReDim Forma.GrupoReporte.ALista(2)
					Forma.GrupoReporte.ALista(0) = "Transaccion"
					Forma.GrupoReporte.ALista(1) = "Documento"

				Case "Formas De Pago"
					ReDim Forma.GrupoReporte.ALista(1)
					Forma.GrupoReporte.ALista(0) = "Transaccion"
					Forma.GrupoReporte.ALista(1) = "FormaPago"
				Case Else
					Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)

			End Select
		Catch ex As Exception

		End Try

	End Sub


	Private Sub ImprimirDocumentos(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String = ""
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()


		Dim VCampos(30) As Cl_VariablesGlobales.CamposInf

		VCampos(1).Izquierda = 400
		VCampos(1).Ancho = 80
		Informe.SetAnchoCampo(VCampos, 2, 80)
		Informe.SetAnchoCampo(VCampos, 3, 80)
		Informe.SetAnchoCampo(VCampos, 4, 80)
		Informe.SetAnchoCampo(VCampos, 5, 80)
		Informe.SetAnchoCampo(VCampos, 6, 80)
		Informe.SetAnchoCampo(VCampos, 7, 80)
		Informe.SetAnchoCampo(VCampos, 8, 90)

		Informe.SetAnchoCampo(VCampos, 11, 20)
		Informe.SetAnchoCampo(VCampos, 12, 50)
		Informe.SetAnchoCampo(VCampos, 13, 50)
		Informe.SetAnchoCampo(VCampos, 14, 50)
		If Forma.ChkFiltro2A.Checked Then
			Informe.SetAnchoCampo(VCampos, 15, 60)
			Informe.SetAnchoCampo(VCampos, 16, 170)
		Else
			Informe.SetAnchoCampo(VCampos, 15, 0)
			Informe.SetAnchoCampo(VCampos, 16, 230)

		End If


		Informe.SetAnchoCampo(VCampos, 21, 70)
		Informe.SetAnchoCampo(VCampos, 22, 330)

		'If (VCampos(6).Izquierda + VCampos(6).Ancho) > 800 Then



		StrSql = SqlDocumentos(Forma.GrupoReporte)







		PstrInforme = Forma.Informe.Titulo.Text
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			Case 1
				PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
			Case 2
				PstrCaracteristicas = "Fecha " & Forma.Intervalo.FechaI.EditValue
		End Select

		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)
		If Len(Forma.CboColumna7.Text) > 0 Then
			Informe.Horizontal(True)
		End If
		If Len(Forma.CboColumna8.Text) > 0 Then
			Informe.Horizontal(True)
		End If
		If Len(Forma.CboColumna9.Text) > 0 Then
			Informe.Horizontal(True)
		End If

		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		If PGrupoReporte.MuestraDetalle("Documento") Then
			Informe.LlenarArr(VCampos(11), "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(12), "DOCUMENTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(13), "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(14), Forma.CboColumna1.Text, "Col1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(15), "", "Espacio1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(16), "", "Espacio2", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Else
			Informe.LlenarArr(VCampos(21), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(22), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		End If
		Informe.LlenarArr(VCampos(1), Forma.CboColumna2.Text, "Col2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), Forma.CboColumna3.Text, "Col3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), Forma.CboColumna4.Text, "Col4", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), Forma.CboColumna5.Text, "Col5", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), Forma.CboColumna6.Text, "Col6", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(5), "TOTAL", "TOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		If Len(Forma.CboColumna7.Text) > 0 Then
			Informe.LlenarArr(VCampos(6), Forma.CboColumna7.Text, "Col7", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End If
		If Len(Forma.CboColumna8.Text) > 0 Then
			Informe.LlenarArr(VCampos(7), Forma.CboColumna8.Text, "Col8", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End If

		If Len(Forma.CboColumna9.Text) > 0 Then
			Informe.LlenarArr(VCampos(8), Forma.CboColumna9.Text, "Col9", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End If


		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

		Dim i As Integer
		Dim j As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoDocumentos(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j



		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(22), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(1), Forma.CboColumna2.Text, "Col2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(2), Forma.CboColumna3.Text, "Col3", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(3), Forma.CboColumna4.Text, "Col4", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(4), Forma.CboColumna5.Text, "Col5", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(5), Forma.CboColumna6.Text, "Col6", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		'Informe.LlenarArr(VCampos(5), "Total", "Col6", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor1, False)
		If Len(Forma.CboColumna7.Text) > 0 Then
			Informe.LlenarArr(VCampos(6), Forma.CboColumna7.Text, "Col7", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		End If
		If Len(Forma.CboColumna8.Text) > 0 Then
			Informe.LlenarArr(VCampos(7), Forma.CboColumna8.Text, "Col8", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		End If
		If Len(Forma.CboColumna9.Text) > 0 Then
			Informe.LlenarArr(VCampos(8), Forma.CboColumna9.Text, "Col9", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		End If
		Informe.CrearTotal("Total", 5, Informe.ACampos)
		Informe.MostrarInformeScript()
	End Sub


	Private Sub ImprimirDocumentosPuntosColombia(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String = ""
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()


		Dim VCampos(30) As Cl_VariablesGlobales.CamposInf

		VCampos(1).Izquierda = 400
		VCampos(1).Ancho = 140
		Informe.SetAnchoCampo(VCampos, 2, 60)
		Informe.SetAnchoCampo(VCampos, 3, 60)
		Informe.SetAnchoCampo(VCampos, 4, 60)
		Informe.SetAnchoCampo(VCampos, 5, 80)
		Informe.SetAnchoCampo(VCampos, 6, 80)
		Informe.SetAnchoCampo(VCampos, 7, 80)
		Informe.SetAnchoCampo(VCampos, 8, 90)

		Informe.SetAnchoCampo(VCampos, 11, 20)
		Informe.SetAnchoCampo(VCampos, 12, 50)
		Informe.SetAnchoCampo(VCampos, 13, 90)
		Informe.SetAnchoCampo(VCampos, 14, 50)
		Informe.SetAnchoCampo(VCampos, 15, 0)
		Informe.SetAnchoCampo(VCampos, 16, 250)


		Informe.SetAnchoCampo(VCampos, 21, 70)
		Informe.SetAnchoCampo(VCampos, 22, 330)

		StrSql = SqlDocumentosPuntosColombia(Forma.GrupoReporte)

		PstrInforme = Forma.Informe.Titulo.Text
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			Case 1
				PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
			Case 2
				PstrCaracteristicas = "Fecha " & Forma.Intervalo.FechaI.EditValue
		End Select

		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)
		If Len(Forma.CboColumna7.Text) > 0 Then
			Informe.Horizontal(True)
		End If
		If Len(Forma.CboColumna8.Text) > 0 Then
			Informe.Horizontal(True)
		End If
		If Len(Forma.CboColumna9.Text) > 0 Then
			Informe.Horizontal(True)
		End If

		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82

		If PGrupoReporte.MuestraDetalle("Documento") Then
			Informe.LlenarArr(VCampos(11), "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(12), "DOCUMENTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(13), "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(14), "DOC REF", "Col1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(15), "", "Espacio1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(16), "", "Espacio2", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Else
			Informe.LlenarArr(VCampos(21), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(22), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		End If
		Informe.LlenarArr(VCampos(1), "Valor", "Col2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "Redimidos", "Col3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "Acumulados", "Col4", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "Estatus", "Col5", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "Tipo", "Col6", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

		Dim i As Integer
		Dim j As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoDocumentosPuntosColombia(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j

		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(22), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(1), Forma.CboColumna2.Text, "Col2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(2), Forma.CboColumna3.Text, "Col3", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(3), Forma.CboColumna4.Text, "Col4", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		'Informe.LlenarArr(VCampos(4), Forma.CboColumna5.Text, "Col5", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		'Informe.LlenarArr(VCampos(5), Forma.CboColumna6.Text, "Col6", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		If Len(Forma.CboColumna7.Text) > 0 Then
			Informe.LlenarArr(VCampos(6), Forma.CboColumna7.Text, "Col7", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		End If
		If Len(Forma.CboColumna8.Text) > 0 Then
			Informe.LlenarArr(VCampos(7), Forma.CboColumna8.Text, "Col8", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		End If
		If Len(Forma.CboColumna9.Text) > 0 Then
			Informe.LlenarArr(VCampos(8), Forma.CboColumna9.Text, "Col9", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		End If
		Informe.CrearTotal("Total", 5, Informe.ACampos)
		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlDocumentos(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select

		StrCondicion += " And TblDocumentos.IntTransaccion <> '0' " & vbCrLf
		If Forma.ChkFiltro1.Checked Then
			StrCondicion += " And TblDocumentos.IntEstado = 2" & vbCrLf

		End If

		If Forma.Permisos.Gestion.Tag = False Then
			If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") = 1 Then
				StrCondicion += "And TblDocumentos.StrDVendedor = '" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") & "'" & vbCrLf
			End If
		End If


		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf

		RelTransaccion.BolRelacion = True
		RelTercero.BolRelacion = True


		Strsql = "SELECT  TblDocumentos.IntEmpresa" & vbCrLf
		Strsql += ",sum(TblDocumentos.IntValor * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as Valor" & vbCrLf
		Strsql += ",sum(TblDocumentos.IntDDescuento * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as Dscto" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntSubTotal * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as SubTotal" & vbCrLf
		Strsql += ",Sum(QryDocumentosDetalle.IntCosto * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as Costo" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntCostoAgregado * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as CostoA" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntIntereses * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as Intereses" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntRetFte * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as RetFte" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntRetCree * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as RetCree" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntRetIva * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as RetIva" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntRetIca * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as RetIca" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntIva * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as Iva" & vbCrLf
		Strsql += ",(Sum(TblDocumentos.IntVrImpuesto1 * TblTransacciones.IntOperacionDoc) - Sum(QryDocumentosDetalle.IntVrImpuesto2 * TblTransacciones.IntOperacionDoc)) / " & IntExpresado & " as Impuesto1" & vbCrLf
		Strsql += ",Sum(QryDocumentosDetalle.IntVrImpuesto2 * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as Impuesto2" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntNeto * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as Neto" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntTotal * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as Total" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntValorPar1 * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as Valor1" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntValorPar2 * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as Valor2" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntValorPar3 * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as Valor3" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntValorPar4 * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as Valor4" & vbCrLf
		Strsql += ",Count(TblDocumentos.IntDocumento) as Documentos" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += ", TblFormasDePagoDian.StrIdCodigo as FPago" & vbCrLf
		Strsql += "FROM TblDocumentos " & vbCrLf
		Strsql += "lEFT JOIN QryDocumentosDetalle ON TblDocumentos.IntEmpresa = QryDocumentosDetalle.IntEmpresa   AND TblDocumentos.IntTransaccion = QryDocumentosDetalle.IntTransaccion  And TblDocumentos.IntDocumento  = QryDocumentosDetalle.IntDocumento "
		Strsql += "LEFT join TblFormasDePagoDian on tbldocumentos.StrFormaDePagoDian = TblFormasDePagoDian.StrIdCodigo" & vbCrLf
		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY TblDocumentos.IntEmpresa" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
		Strsql += ", TblFormasDePagoDian.StrIdCodigo" & vbCrLf

		'[762689] Se agrega para ordenar por numero de documento la información 
		If Strsql.Contains(",TblDocumentos.IntDocumento") Then
			Strsql += "order by TblDocumentos.IntDocumento" & vbCrLf
		End If

		Return Strsql
	End Function

	Public Function SqlDocumentosPuntosColombia(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(TblTransaccionesPuntosColombia.DatFechaHora,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select

		StrCondicion += " And TblDocumentos.IntTransaccion <> '0' " & vbCrLf
		If Forma.ChkFiltro1.Checked Then
			StrCondicion += " And TblDocumentos.IntEstado = 2" & vbCrLf

		End If

		If Forma.Permisos.Gestion.Tag = False Then
			If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") = 1 Then
				StrCondicion += "And TblDocumentos.StrDVendedor = '" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") & "'" & vbCrLf
			End If
		End If


		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf

		RelTransaccion.BolRelacion = True
		RelTercero.BolRelacion = True


		Strsql = "SELECT  TblDocumentos.IntEmpresa" & vbCrLf
		Strsql += " ,tbltransaccionespuntoscolombia.IntValorTotal  as Valor " & vbCrLf
		Strsql += ",ISNULL(IntPointRedeemed,'0') As redimidos" & vbCrLf
		Strsql += ",ISNULL(IntpointsEarned,'0') As acumulados" & vbCrLf
		Strsql += ",case when tbltransaccionespuntoscolombia.IntExitoso =1 then  'Exitoso' else 'Fallido' end as Estatus " & vbCrLf
		Strsql += ",Case when TBLTRANSACCIONESPUNTOSCOLOMBIA.IntTipoTransaccion = 2 then  'Redención' when TBLTRANSACCIONESPUNTOSCOLOMBIA.IntTipoTransaccion = 3 then  'Acumulación' when TBLTRANSACCIONESPUNTOSCOLOMBIA.IntTipoTransaccion = 4 then  'Anulación' end as Tipo" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "FROM TblDocumentos " & vbCrLf
		Strsql += "lEFT JOIN QryDocumentosDetalle ON TblDocumentos.IntEmpresa = QryDocumentosDetalle.IntEmpresa   AND TblDocumentos.IntTransaccion = QryDocumentosDetalle.IntTransaccion  And TblDocumentos.IntDocumento  = QryDocumentosDetalle.IntDocumento "
		Strsql += " INNER Join TBLTRANSACCIONESPUNTOSCOLOMBIA On TBLDOCUMENTOS.IntEmpresa = TblTransaccionesPuntosColombia.IntIdEmpresa And TBLDOCUMENTOS.IntDocumento = TblTransaccionesPuntosColombia.IntDocumento And  TblDocumentos.IntTransaccion = TblTransaccionesPuntosColombia.IntTransaccion "
		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY TblDocumentos.IntEmpresa,tbltransaccionespuntoscolombia.IntValorTotal,IntPointRedeemed,IntpointsEarned,tbltransaccionespuntoscolombia.IntExitoso,TBLTRANSACCIONESPUNTOSCOLOMBIA.IntTipoTransaccion" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
		Return Strsql
	End Function
	Private Sub LlenarCamposGrupoDocumentos(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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


		'Forma.GrupoReporte.EvaluaNivelGrupo(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, StrDescripcion1, StrDescripcion2, StrDescripcion3, StrDescripcion4, StrDescripcion5)
		If Len(Pnivel.CboNivel.Text) = 0 Then
			Exit Sub
		End If

		StrCampo = Pnivel.CboNivel.Text

		PBorde = Pnivel.CboBorde.EditValue
		PintAlto = Pnivel.TxtAlto.EditValue
		Select Case StrCampo
			Case "Documento", "Tipo"
				'Case "Documento", "DocRef", "Tipo"

				Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(13), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Select Case Forma.CboColumna1.Text
					Case "Vence"
						Informe.LlenarArr(VCampos(14), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Case Else
						Informe.LlenarArr(VCampos(14), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				End Select
				Informe.LlenarArr(VCampos(15), Campo(3), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(16), Campo(4), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

			Case "Fecha", "Fecha1", "Fecha2", "Fecha3", "Fecha4"
				Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

			Case Else

				Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End Select
		Select Case StrCampo
			Case "FormaPago"
				Informe.LlenarArr(VCampos(5), Campo(1), "Col6" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
			Case Else

				Informe.LlenarArr(VCampos(1), Forma.CboColumna2.Text, "Col2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(2), Forma.CboColumna3.Text, "Col3" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(3), Forma.CboColumna4.Text, "Col4" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(4), Forma.CboColumna5.Text, "Col5" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(5), Forma.CboColumna6.Text, "Col6" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

				'Informe.LlenarArr(VCampos(5), "Total", "Col6" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor1, False)
				If Len(Forma.CboColumna7.Text) > 0 Then
					Informe.LlenarArr(VCampos(6), Forma.CboColumna7.Text, "Col7" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				End If
				If Len(Forma.CboColumna8.Text) > 0 Then
					Informe.LlenarArr(VCampos(7), Forma.CboColumna8.Text, "Col8" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				End If
				If Len(Forma.CboColumna9.Text) > 0 Then
					Informe.LlenarArr(VCampos(8), Forma.CboColumna9.Text, "Col9" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				End If

		End Select
		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)






	End Sub


	Private Sub LlenarCamposGrupoDocumentosPuntosColombia(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
			Case "Documento"
				Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(13), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoFechaHora, False)
				Informe.LlenarArr(VCampos(14), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(15), Campo(3), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(16), Campo(4), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Case Else
				Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End Select

		Informe.LlenarArr(VCampos(1), "Valor", "Col2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(2), "redimidos", "Col3" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(3), "acumulados", "Col4" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(4), "Estatus", "Col5" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(5), "Tipo", "Col6" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
	End Sub

	Private Sub ImprimirHoras(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String = ""
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Dim Espacio As Integer
		Forma.GrupoReporte.ValidaGrupos()


		HoraI = 6
		HoraF = 23
		HoraDif = 0

		'Espacio = 700 / (HoraF - HoraI)
		Espacio = 43



		Dim VCampos(30) As Cl_VariablesGlobales.CamposInf

		Informe.SetAnchoCampo(VCampos, 1, 70)
		Informe.SetAnchoCampo(VCampos, 2, 125)
		Informe.SetAnchoCampo(VCampos, 3, 80)

		For Hora = 4 To HoraI - 1
			Informe.SetAnchoCampo(VCampos, Hora - HoraDif, 0)
		Next


		For Hora = HoraI To HoraF
			Informe.SetAnchoCampo(VCampos, Hora - HoraDif, Espacio)
		Next


		'If (VCampos(6).Izquierda + VCampos(6).Ancho) > 800 Then



		StrSql = SqlHoras(Forma.GrupoReporte)







		PstrInforme = Forma.Informe.Titulo.Text
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			Case 1
				PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
			Case 2
				PstrCaracteristicas = "Fecha " & Forma.Intervalo.FechaI.EditValue
		End Select

		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)

		Informe.Horizontal(True)

		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "TOTAL", "TOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		For Hora = HoraI To HoraF
			Informe.LlenarArr(VCampos(Hora - HoraDif), Hora, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Next





		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

		Dim i As Integer
		Dim j As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoHoras(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j



		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15

		Informe.LlenarArr(VCampos(2), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "Total", "Total", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		For Hora = HoraI To HoraF
			Informe.LlenarArr(VCampos(Hora - HoraDif), "H" & Hora, PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

		Next

		Informe.CrearTotal("Total", 5, Informe.ACampos)
		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlHoras(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(TblDocumentos.DatFecha, 11) As datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select

		StrCondicion += " And TblDocumentos.IntTransaccion <> '0' " & vbCrLf
		If Forma.ChkFiltro1.Checked Then
			StrCondicion += " And TblDocumentos.IntEstado = 2" & vbCrLf

		End If
		If Forma.Permisos.Gestion.Tag = False Then
			If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") = 1 Then
				StrCondicion += "And TblDocumentos.StrDVendedor = '" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") & "'" & vbCrLf
			End If
		End If


		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf

		RelTransaccion.BolRelacion = True
		RelTercero.BolRelacion = True







		Strsql = "SELECT  TblDocumentos.IntEmpresa" & vbCrLf
		For Hora = HoraI To HoraF
			Strsql += ",Sum(CASE datepart(hour,datfechagra)  When " & Hora & " THEN (TblDocumentos.IntTotal * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " ELSE  0 END) AS 'H" & Hora & "'" & vbCrLf
		Next


		Strsql += ",Sum(TblDocumentos.IntTotal * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as Total" & vbCrLf
		Strsql += ",Count(TblDocumentos.IntDocumento) as Documentos" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "FROM TblDocumentos " & vbCrLf
		Strsql += "lEFT JOIN QryDocumentosDetalle ON TblDocumentos.IntEmpresa = QryDocumentosDetalle.IntEmpresa   AND TblDocumentos.IntTransaccion = QryDocumentosDetalle.IntTransaccion  And TblDocumentos.IntDocumento  = QryDocumentosDetalle.IntDocumento "
		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY TblDocumentos.IntEmpresa" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
		Return Strsql
	End Function
	Private Sub LlenarCamposGrupoHoras(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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


		'Forma.GrupoReporte.EvaluaNivelGrupo(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, StrDescripcion1, StrDescripcion2, StrDescripcion3, StrDescripcion4, StrDescripcion5)
		If Len(Pnivel.CboNivel.Text) = 0 Then
			Exit Sub
		End If

		StrCampo = Pnivel.CboNivel.Text

		PBorde = Pnivel.CboBorde.EditValue
		PintAlto = Pnivel.TxtAlto.EditValue


		Select Case StrCampo
			Case "Fecha"
				Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Case Else
				Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End Select



		Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Select Case StrCampo
			Case "FormaPago"
			Case Else
				Informe.LlenarArr(VCampos(3), "Total", "Total" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				For Hora = HoraI To HoraF
					Informe.LlenarArr(VCampos(Hora - HoraDif), "H" & Hora, "H" & Hora & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

				Next



		End Select
		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)






	End Sub

	Private Sub ImprimirDocumentosT(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String = ""
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()


		Dim VCampos(3) As Cl_VariablesGlobales.CamposInf
		Informe.SetAnchoCampo(VCampos, 1, 60)
		Informe.SetAnchoCampo(VCampos, 2, 60)
		Informe.SetAnchoCampo(VCampos, 3, 60)
		StrSql = SqlDocumentos(Forma.GrupoReporte)







		PstrInforme = Forma.Informe.Titulo.Text
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			Case 1
				PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
			Case 2
				PstrCaracteristicas = "Fecha " & Forma.Intervalo.FechaI.EditValue
		End Select
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		If PGrupoReporte.MuestraDetalle("Documento") Then
		Else
		End If
		Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(3), Forma.CboColumna2.Text, "Col2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "TOTAL", "TOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, False, PFuente, PTamano, False)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
		Dim i As Integer
		Dim j As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoDocumentosT(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j



		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(1), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "Total", "Col6", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearTotal("Total", 5, Informe.ACampos)

		If Cl_VariablesGlobales.ModoHGIPrint = 1 Then
			Informe.Inf.RollPaper = True
			Informe.Inf.PageWidth = 250
		End If

		Informe.MostrarInformeScript()
	End Sub
	Private Sub LlenarCamposGrupoDocumentosT(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
			Case "Documento"
				Informe.LlenarArr(VCampos(1), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd", False)
			Case Else
				Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		End Select

		Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "Total", "Col6" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)






	End Sub



	Private Sub ImprimirDetalle(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String = ""
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()

		Dim VCampos(40) As Cl_VariablesGlobales.CamposInf

		Informe.SetAnchoCampo(VCampos, 1, 400)
		Informe.SetAnchoCampo(VCampos, 2, Forma.SpnAncho1.EditValue)
		Informe.SetAnchoCampo(VCampos, 3, Forma.SpnAncho2.EditValue)
		Informe.SetAnchoCampo(VCampos, 4, Forma.SpnAncho3.EditValue)
		Informe.SetAnchoCampo(VCampos, 5, Forma.SpnAncho4.EditValue)
		Informe.SetAnchoCampo(VCampos, 6, Forma.SpnAncho5.EditValue)
		Informe.SetAnchoCampo(VCampos, 7, Forma.SpnAncho6.EditValue)
		Informe.SetAnchoCampo(VCampos, 8, Forma.SpnAncho7.EditValue)
		Informe.SetAnchoCampo(VCampos, 9, Forma.SpnAncho8.EditValue)
		Informe.SetAnchoCampo(VCampos, 10, Forma.SpnAncho9.EditValue)
		Informe.SetAnchoCampo(VCampos, 11, 20)
		VCampos(11).Izquierda = 0
		VCampos(11).Ancho = 20
		Informe.SetAnchoCampo(VCampos, 12, 50)
		Informe.SetAnchoCampo(VCampos, 13, 50)
		Informe.SetAnchoCampo(VCampos, 14, 60)
		Informe.SetAnchoCampo(VCampos, 15, 220)
		'Informe.SetAnchoCampo(VCampos, 15, 300)
		Informe.SetAnchoCampo(VCampos, 16, 180)
		Informe.SetAnchoCampo(VCampos, 21, 70)
		Informe.SetAnchoCampo(VCampos, 22, 330)
		Informe.SetAnchoCampo(VCampos, 35, 30)
		Informe.SetAnchoCampo(VCampos, 36, 140)
		Informe.SetAnchoCampo(VCampos, 37, 30)
		Informe.SetAnchoCampo(VCampos, 38, 80)

		StrSql = SqlDetalle(Forma.GrupoReporte)
		PstrInforme = Forma.Informe.Titulo.Text
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			Case 1
				PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
			Case 2
				PstrCaracteristicas = "Fecha " & Forma.Intervalo.FechaI.EditValue
		End Select
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)

		Dim Ancho As Integer
		Ancho = VCampos(7).Izquierda
		Ancho = Ancho + VCampos(7).Ancho
		Ancho = Ancho + VCampos(8).Ancho
		Ancho = Ancho + VCampos(9).Ancho

		If Ancho > 800 Then
			Informe.Horizontal(True)
		End If

		'If (VCampos(7).Izquierda + VCampos(7).Ancho) > 800 Then
		'    Informe.Horizontal(True)
		'End If

		'If Len(Forma.CboColumna7.Text) > 0 Then
		'    Informe.Horizontal(True)
		'End If
		'If Len(Forma.CboColumna8.Text) > 0 Then
		'    Informe.Horizontal(True)
		'End If
		'If Len(Forma.CboColumna9.Text) > 0 Then
		'    Informe.Horizontal(True)
		'End If


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		If PGrupoReporte.MuestraDetalle("Documento") Then
			Informe.LlenarArr(VCampos(11), "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(12), "DOCUMEN", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(13), "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(14), "VENCE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(15), "", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Else
			Informe.LlenarArr(VCampos(21), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(22), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		End If
		'If Len(Forma.CboColumna1.Text) > 0 Then
		'Informe.LlenarArr(VCampos(15), Forma.CboColumna1.Text, "ECol1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Else
		'Informe.LlenarArr(VCampos(15), "", "ECol1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		'End If
		Informe.LlenarArr(VCampos(2), Forma.CboColumna1.Text, "ECol1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), Forma.CboColumna2.Text, "ECol2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), Forma.CboColumna3.Text, "ECol3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), Forma.CboColumna4.Text, "ECol4", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), Forma.CboColumna5.Text, "ECol5", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(7), Forma.CboColumna6.Text, "ECol6", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		If Len(Forma.CboColumna7.Text) > 0 Then
			Informe.LlenarArr(VCampos(8), Forma.CboColumna7.Text, "ECol7", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End If
		If Len(Forma.CboColumna8.Text) > 0 Then
			Informe.LlenarArr(VCampos(9), Forma.CboColumna8.Text, "ECol8", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End If
		If Len(Forma.CboColumna9.Text) > 0 Then
			Informe.LlenarArr(VCampos(10), Forma.CboColumna9.Text, "ECol9", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End If

		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
		Informe.StrScript += "Private VGCantidad As Double = 0" & vbCrLf
		Informe.StrScript += "Private VGSubTotal As Double = 0" & vbCrLf
		Dim i As Integer
		Dim j As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoDetalle(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j





		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(22), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), Forma.CboColumna2.Text, "TCol2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
		If Forma.ChkFiltro1.Checked Then
			Informe.LlenarArr(VCampos(4), "Terceros", "Terceros", PintArr, PintAlto, 1, 1, 1, 15, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End If
		Informe.LlenarArr(VCampos(5), Forma.CboColumna4.Text, "TCol4", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(6), Forma.CboColumna5.Text, "TCol5", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(7), Forma.CboColumna6.Text, "TCol6", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		If Forma.CboColumna7.Text = "ImptoPlastico" Then
			Informe.LlenarArr(VCampos(8), Forma.CboColumna7.Text, "TCol7", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		End If
		Informe.CrearTotal("Total", 5, Informe.ACampos)

		Informe.MostrarInformeScript()
	End Sub

	Private Sub LlenarCamposGrupoDetalle(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)

		Dim Pnivel As NivelReporte = Nothing
		Dim StrCampo As String = ""
		Dim StrCodigo As String = ""
		Dim StrDescripcion As String = ""

		Dim pBolNegrilla As Boolean
		Dim PBorde As Integer = 0
		Dim Campo(9) As String
		Dim TipoCol7 As Byte
		Dim TipoCol8 As Byte
		Dim TipoCol9 As Byte
		Dim TipoDato As Byte
		Select Case Forma.CboColumna7.Text
			Case "Ref1", "Ref2", "Ref3"
				TipoCol7 = 1
			Case Cl_VariablesGlobales.Serie, Cl_VariablesGlobales.Serie1, Cl_VariablesGlobales.Serie2, Cl_VariablesGlobales.Serie3, "Fecha1", "Fecha2", "Peso", "ImptoPlastico"
				TipoCol7 = 2
			Case "Celular", "Email", Cl_VariablesGlobales.ProdDato1, Cl_VariablesGlobales.ProdDato2, Cl_VariablesGlobales.ProdDato3
				TipoCol7 = 3
			Case Else
				TipoCol7 = 0
		End Select

		Select Case Forma.CboColumna8.Text
			Case "Ref1", "Ref2", "Ref3"
				TipoCol8 = 1
			Case Cl_VariablesGlobales.Serie, Cl_VariablesGlobales.Serie1, Cl_VariablesGlobales.Serie2, Cl_VariablesGlobales.Serie3, "Fecha1", "Fecha2", "Peso"
				TipoCol8 = 2
			Case "Celular", "Email", Cl_VariablesGlobales.ProdDato1, Cl_VariablesGlobales.ProdDato2, Cl_VariablesGlobales.ProdDato3
				TipoCol8 = 3
			Case Else
				TipoCol8 = 0
		End Select

		Select Case Forma.CboColumna9.Text
			Case "Ref1", "Ref2", "Ref3"
				TipoCol9 = 1
			Case Cl_VariablesGlobales.Serie, Cl_VariablesGlobales.Serie1, Cl_VariablesGlobales.Serie2, Cl_VariablesGlobales.Serie3, "Fecha1", "Fecha2", "Peso"
				TipoCol9 = 2
			Case "Celular", "Email", Cl_VariablesGlobales.ProdDato1, Cl_VariablesGlobales.ProdDato2, Cl_VariablesGlobales.ProdDato3
				TipoCol9 = 3
			Case Else
				TipoCol9 = 0
		End Select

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
			Case "Documento"
				Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(13), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(14), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), Campo(3), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "", False)

				Select Case TipoCol7
					Case 1
						Informe.LlenarArr(VCampos(8), Forma.CboColumna7.Text, "Col7" & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Case 2
						If Forma.CboColumna7.Text = "ImptoPlastico" Then
							Informe.LlenarArr(VCampos(8), Forma.CboColumna7.Text, "Col7" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
						End If
				End Select


				If TipoCol8 = 1 Then
					Informe.LlenarArr(VCampos(9), Forma.CboColumna8.Text, "Col8" & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				End If

				If TipoCol9 = 1 Then
					Informe.LlenarArr(VCampos(10), Forma.CboColumna9.Text, "Col9" & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				End If
			Case "Lote"
				Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoFecha, False)

			Case Else
				Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

				If Forma.CboColumna7.Text = "ImptoPlastico" And StrCampo <> "Producto" Then
					Informe.LlenarArr(VCampos(8), Forma.CboColumna7.Text, "Col7" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				End If

				Select Case StrCampo
					Case "Producto"
						Select Case TipoCol7
							Case 2
								Select Case Forma.CboColumna7.Text
									Case "Fecha1", "Fecha2"
										TipoDato = 2 'Tipo Fecha
									Case "Peso", "ImptoPlastico"
										TipoDato = 1 'tipo numero
									Case Else
										TipoDato = 0
								End Select
								Informe.LlenarArr(VCampos(8), Forma.CboColumna7.Text, "Col7" & PintNivel, PintArr, PintAlto, 1, TipoDato, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
							Case 3
								Informe.LlenarArr(VCampos(8), Campo(5), Campo(5) & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
						End Select

						Select Case TipoCol8
							Case 2
								Select Case Forma.CboColumna8.Text
									Case "Fecha1", "Fecha2"
										TipoDato = 2 'Tipo Fecha
									Case "Peso"
										TipoDato = 1 'tipo numero
									Case Else
										TipoDato = 0
								End Select
								Informe.LlenarArr(VCampos(9), Forma.CboColumna8.Text, "Col8" & PintNivel, PintArr, PintAlto, 1, TipoDato, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
							Case 3
								Informe.LlenarArr(VCampos(9), Campo(6), Campo(6) & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
						End Select

						Select Case TipoCol9
							Case 2
								Select Case Forma.CboColumna9.Text
									Case "Fecha1", "Fecha2"
										TipoDato = 2 'Tipo Fecha
									Case "Peso"
										TipoDato = 1 'tipo numero
									Case Else
										TipoDato = 0
								End Select
								Informe.LlenarArr(VCampos(10), Forma.CboColumna9.Text, "Col9" & PintNivel, PintArr, PintAlto, 1, TipoDato, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
							Case 3
								Informe.LlenarArr(VCampos(10), Campo(7), Campo(7) & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

						End Select



						Select Case Forma.CboColumna1.Text
							Case "Detalle"
								Informe.LlenarArr(VCampos(2), Campo(3), Campo(3) & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
						End Select
					Case "Tercero"
						If TipoCol7 = 3 Then
							Informe.LlenarArr(VCampos(8), Campo(3), Campo(3) & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
						End If
						If TipoCol8 = 3 Then
							Informe.LlenarArr(VCampos(9), Campo(4), Campo(4) & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
						End If
						If TipoCol9 = 3 Then
							Informe.LlenarArr(VCampos(10), Campo(5), Campo(5) & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
						End If

				End Select
		End Select
		If Forma.ChkFiltro1.Checked Then
			Informe.LlenarArr(VCampos(4), "Terceros", "Terceros" & PintNivel, PintArr, PintAlto, 1, 1, 1, 15, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Else
			Select Case Forma.CboColumna3.Text
				Case "VrUnitario"
					'Informe.LlenarArr(VCampos(4), "VrUnitario", "VrUnitario" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "")
					Informe.LlenarArr(VCampos(4), "VrUnitario", "VrUnitario" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "VrUnitarioImp" & PintNivel)
					Informe.StrScript += "Private Sub VrUnitarioImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
					Informe.StrScript += "  Try" & vbCrLf
					Informe.StrScript += "    Valor = 0" & vbCrLf
					Informe.StrScript += "    If VGCantidad <> 0 then" & vbCrLf
					Informe.StrScript += "       Valor = (VGSubtotal / VGCantidad) " & vbCrLf
					Informe.StrScript += "    End if" & vbCrLf
					'Informe.StrScript += "    Sender.text = Valor.ToString(""n0"")" & vbCrLf
					Informe.StrScript += "    Sender.Text = Valor.ToString(""" & Cl_VariablesGlobales.FormatoIValor & """)" & vbCrLf
					Informe.StrScript += "  Catch ex As Exception" & vbCrLf
					Informe.StrScript += "    Valor = 0" & vbCrLf
					Informe.StrScript += "  End Try" & vbCrLf
					Informe.StrScript += "End Sub" & vbCrLf
				Case Else
					Informe.LlenarArr(VCampos(4), Forma.CboColumna3.Text, "Col3" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "Col3" & PintNivel)



			End Select




		End If
		Select Case Forma.CboColumna4.Text
			Case "SubTotal"
				Informe.LlenarArr(VCampos(5), "SubTotal", "SubTotal" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "SubTotalImp" & PintNivel)
				Informe.StrScript += "Private Sub SubTotalImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    VGSubTotal = 0" & vbCrLf
				Informe.StrScript += "    VGSubTotal = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

			Case Else
				Informe.LlenarArr(VCampos(5), Forma.CboColumna4.Text, "Col4" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "Col4" & PintNivel)
		End Select

		Select Case Forma.CboColumna2.Text
			Case "Cantidad"
				Informe.LlenarArr(VCampos(3), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "CantidadImp" & PintNivel)
				Informe.StrScript += "Private Sub CantidadImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    VGCantidad = 0 " & vbCrLf
				Informe.StrScript += "    VGCantidad = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

			Case Else
				Informe.LlenarArr(VCampos(3), Forma.CboColumna2.Text, "Col2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "Col2" & PintNivel)
		End Select



		Select Case Forma.CboColumna5.Text
			Case "SubTotal"
				Informe.LlenarArr(VCampos(6), "SubTotal", "SubTotal" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "SubTotalImp" & PintNivel)
				Informe.StrScript += "Private Sub SubTotalImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    VGSubTotal = 0 " & vbCrLf
				Informe.StrScript += "    VGSubTotal = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf
			Case "Telefono", "Fax"
				Informe.LlenarArr(VCampos(6), Campo(1), "Col5" & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


			Case Else
				Informe.LlenarArr(VCampos(6), Forma.CboColumna5.Text, "Col5" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


		End Select

		'Select Case Forma.CboColumna5.Text
		'    Case "Telefono", "Fax"
		'        Informe.LlenarArr(VCampos(6), Campo(1), "Col5" & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'    Case Else
		'        Informe.LlenarArr(VCampos(6), Forma.CboColumna5.Text, "Col5" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


		'End Select





		Select Case Forma.CboColumna6.Text
			Case "Telefono", "Fax"
				Informe.LlenarArr(VCampos(7), Campo(2), "Col6" & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Case Else

				Informe.LlenarArr(VCampos(7), Forma.CboColumna6.Text, "Col6" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)



		End Select


		If StrCampo = "TerceroD" Then
			PintArr = PintArr + 30
			Informe.LlenarArr(VCampos(35), "Dir.", "Dir" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(36), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(37), "Tel.", "Tel" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(38), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End If



		If Forma.ChkFiltro1.Checked Then
			Informe.ImprimeDetNewSoloGrupo(PGruposReporte, Pnivel, PintNivel, VCampos)
		Else

			Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)

		End If



	End Sub
	Private Sub ImprimirDetalleT(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String = ""
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String

		Forma.GrupoReporte.ValidaGrupos()




		Dim VCampos(12) As Cl_VariablesGlobales.CamposInf
		Informe.SetAnchoCampo(VCampos, 1, 0)
		Informe.SetAnchoCampo(VCampos, 2, 100)
		Informe.SetAnchoCampo(VCampos, 3, 40)
		Informe.SetAnchoCampo(VCampos, 4, 60)

		Informe.SetAnchoCampo(VCampos, 11, 0)
		Informe.SetAnchoCampo(VCampos, 12, 200)




		StrSql = SqlDetalle(Forma.GrupoReporte)
		PstrInforme = Forma.Informe.Titulo.Text
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			Case 1
				PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
			Case 2
				PstrCaracteristicas = "Fecha " & Forma.Intervalo.FechaI.EditValue
		End Select
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), Forma.CboColumna1.Text, "Col1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), Forma.CboColumna2.Text, "Col2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, False, PFuente, PTamano, False)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
		Informe.StrScript += "Private VGCantidad As Double = 0" & vbCrLf
		Informe.StrScript += "Private VGSubTotal As Double = 0" & vbCrLf
		Dim i As Integer
		Dim j As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoDetalleT(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j





		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(2), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), Forma.CboColumna2.Text, "Col2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.CrearTotal("Total", 5, Informe.ACampos)

		If Cl_VariablesGlobales.ModoHGIPrint = 1 Then
			Informe.Inf.RollPaper = True
			Informe.Inf.PageWidth = 250
		End If

		Informe.MostrarInformeScript()
	End Sub

	Private Sub LlenarCamposGrupoDetalleT(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
		Dim Pnivel As NivelReporte = Nothing
		Dim StrCampo As String = ""
		Dim StrCodigo As String = ""
		Dim StrDescripcion As String = ""

		Dim pBolNegrilla As Boolean
		Dim PBorde As Integer = 0
		Dim Campo(9) As String

		Dim PLinea As Boolean = True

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





		'Select Case StrCampo
		'    Case "Documento"
		'        Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'        Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'        Informe.LlenarArr(VCampos(13), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'        Informe.LlenarArr(VCampos(14), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'        Informe.LlenarArr(VCampos(15), Campo(3), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		'    Case Else
		'        Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'        Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		'End Select


		'If Forma.ChkFiltro1.Checked Then
		'    'Informe.LlenarArr(VCampos(2), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad1, False)
		'    Informe.LlenarArr(VCampos(3), "Terceros", "Terceros" & PintNivel, PintArr, PintAlto, 1, 1, 1, 15, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		'Else
		'    'Informe.LlenarArr(VCampos(2), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad1, False)



		'    'Informe.LlenarArr(VCampos(3), "VrUnitario", "VrUnitario" & PintNivel, PintArr, PintAlto, 1, 1, 1, 2, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor1, False)
		'    Informe.LlenarArr(VCampos(3), "VrUnitario", "VrUnitario" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "VrUnitarioImp" & PintNivel)
		'    Informe.StrScript += "Private Sub VrUnitarioImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		'    Informe.StrScript += "  Try" & vbCrLf
		'    Informe.StrScript += "    Valor = 0" & vbCrLf
		'    Informe.StrScript += "    If VGCantidad <> 0 then" & vbCrLf
		'    Informe.StrScript += "       Valor = (VGSubtotal \ VGCantidad) " & vbCrLf
		'    Informe.StrScript += "    End if" & vbCrLf
		'    Informe.StrScript += "    Sender.text = Valor.ToString(""n0"")" & vbCrLf
		'    'Informe.StrScript += "    Sender.text = Valor" & vbCrLf

		'    Informe.StrScript += "  Catch ex As Exception" & vbCrLf
		'    Informe.StrScript += "  End Try" & vbCrLf
		'    Informe.StrScript += "End Sub" & vbCrLf




		'End If
		''Informe.LlenarArr(VCampos(4), "SubTotal", "SubTotal" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor1, False)
		'Informe.LlenarArr(VCampos(4), "SubTotal", "SubTotal" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "SubTotalImp" & PintNivel)
		'Informe.StrScript += "Private Sub SubTotalImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		'Informe.StrScript += "  Try" & vbCrLf
		'Informe.StrScript += "    VGSubTotal = Convert.ToDouble(Sender.text)" & vbCrLf
		'Informe.StrScript += "  Catch ex As Exception" & vbCrLf
		'Informe.StrScript += "  End Try" & vbCrLf
		'Informe.StrScript += "End Sub" & vbCrLf

		'Informe.LlenarArr(VCampos(2), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "CantidadImp" & PintNivel)
		'Informe.StrScript += "Private Sub CantidadImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		'Informe.StrScript += "  Try" & vbCrLf
		'Informe.StrScript += "    VGCantidad = Convert.ToDouble(Sender.text)" & vbCrLf
		'Informe.StrScript += "  Catch ex As Exception" & vbCrLf
		'Informe.StrScript += "  End Try" & vbCrLf
		'Informe.StrScript += "End Sub" & vbCrLf




		'Informe.LlenarArr(VCampos(5), Forma.CboColumna2.Text, "Col2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		'Informe.LlenarArr(VCampos(6), "Total", "Total" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


		Select Case StrCampo
			Case "Documento1"
				Informe.LlenarArr(VCampos(1), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd", False)
			Case Else
				Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		End Select



		Select Case StrCampo
			Case "Documento"

				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(3), "SubTotal", "DSubtotal" & PintNivel, PintArr, PintAlto, 0, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(4), "SubTotal", "Subtotal" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

				PintArr += 15
				Informe.LlenarArr(VCampos(3), "Iva", "DIva" & PintNivel, PintArr, PintAlto, 0, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(4), "Iva", "Iva" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

				PintArr += 15
				Informe.LlenarArr(VCampos(3), "ImpConsumo", "DImpConsumo" & PintNivel, PintArr, PintAlto, 0, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(4), "Impuesto1", "Impuesto1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

				PintArr += 15
				Informe.LlenarArr(VCampos(3), "Total", "DTotal" & PintNivel, PintArr, PintAlto, 0, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(4), "Total", "Total" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


			Case Else
				Select Case StrCampo
					Case "Producto"
						If PLinea Then
							Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
							PintArr += 15
						Else
							Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
						End If
					Case Else
						Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


				End Select



				Informe.LlenarArr(VCampos(3), Forma.CboColumna1.Text, "Col1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(4), Forma.CboColumna2.Text, "Col2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End Select



		If Forma.ChkFiltro1.Checked Then
			Informe.ImprimeDetNewSoloGrupo(PGruposReporte, Pnivel, PintNivel, VCampos)
		Else

			Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)

		End If



	End Sub
	Public Function SqlDetalle(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select
		If Forma.ChkFiltro2A.Checked Then
			StrCondicion += "and TblDetalleDocumentos.IntCantidadDoc = 0" & vbCrLf
		End If
		If Forma.Permisos.Gestion.Tag = False Then
			If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") = 1 Then
				StrCondicion += "And TblDocumentos.StrDVendedor = '" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") & "'" & vbCrLf
			End If
		End If


		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf



		'PGrupo.BolRelacion = True
		'PLinea.BolRelacion = True
		RelTercero.BolRelacion = True
		Strsql = "SELECT TblDocumentos.IntEmpresa"
		Strsql += ",Sum(TblDetalleDocumentos.IntCantidadDoc*TblTransacciones.IntOperacionDoc) AS Cantidad" & vbCrLf
		'Strsql += ",Sum(TblDetalleDocumentos.IntValorUnitario) / " & IntExpresado & "  AS VrUnitario" & vbCrLf
		'Strsql += ",Sum(((TblDetalleDocumentos.IntValorTotal-TblDetalleDocumentos.IntValorDescuento) / TblDetalleDocumentos.IntCantidadDoc) *TblTransacciones.IntOperacionDoc) / " & IntExpresado & " AS VrUnitario" & vbCrLf
		Strsql += ",Sum((TblDetalleDocumentos.IntValorTotal)*TblTransacciones.IntOperacionDoc) / " & IntExpresado & " AS Valor" & vbCrLf

		Strsql += ",Sum((TblDetalleDocumentos.IntValorTotal-TblDetalleDocumentos.IntValorDescuento)*TblTransacciones.IntOperacionDoc) / " & IntExpresado & " AS SubTotal" & vbCrLf
		Strsql += ",Sum((TblDetalleDocumentos.IntValorDescuento) *TblTransacciones.IntOperacionDoc) / " & IntExpresado & " AS Descuento" & vbCrLf
		Strsql += ",Sum((TblDetalleDocumentos.IntValorIva) *TblTransacciones.IntOperacionDoc) / " & IntExpresado & " AS Iva" & vbCrLf
		Strsql += ",Sum((TblDetalleDocumentos.IntVrImpuesto1) *TblTransacciones.IntOperacionDoc) / " & IntExpresado & " AS Impuesto1" & vbCrLf
		Strsql += ",Sum((TblDetalleDocumentos.IntVrImpuesto2) *TblTransacciones.IntOperacionDoc) / " & IntExpresado & " AS Impuesto2" & vbCrLf
		Strsql += ",Sum((TblDetalleDocumentos.IntValorCosto) *TblTransacciones.IntOperacionDoc) / " & IntExpresado & " AS Costo" & vbCrLf
		Strsql += ",Sum((TblDetalleDocumentos.IntValorTotal-TblDetalleDocumentos.IntValorDescuento+TblDetalleDocumentos.intValorIva+TblDetalleDocumentos.intVrImpuesto1+TblDetalleDocumentos.intVrImpuesto2) * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " AS Total" & vbCrLf
		Strsql += ",Sum(TblDetalleDocumentos.intVrImpuesto1) AS IntVrImpuesto1 " & vbCrLf
		Strsql += ",Sum(TblDetalleDocumentos.intVrImpuesto2) AS IntVrImpuesto2 " & vbCrLf
		Strsql += ",Sum(TblDetalleDocumentos.intFactor) AS Factor" & vbCrLf
		Strsql += ",Min(TblDocumentos.StrReferencia1) AS Ref1" & vbCrLf
		Strsql += ",Min(TblDocumentos.StrReferencia2) AS Ref2" & vbCrLf
		Strsql += ",Min(TblDocumentos.StrReferencia3) AS Ref3" & vbCrLf
		Strsql += ",Min(TblDetalleDocumentos.StrSerie) AS " & Cl_VariablesGlobales.Serie & vbCrLf
		Strsql += ",Min(TblDetalleDocumentos.StrSerie1) AS " & Cl_VariablesGlobales.Serie1 & vbCrLf
		Strsql += ",Min(TblDetalleDocumentos.StrSerie2) AS " & Cl_VariablesGlobales.Serie2 & vbCrLf
		Strsql += ",Min(TblDetalleDocumentos.StrSerie3) AS " & Cl_VariablesGlobales.Serie3 & vbCrLf
		Strsql += ",Min(TblDetalleDocumentos.DatFecha1) AS Fecha1" & vbCrLf
		Strsql += ",Min(TblDetalleDocumentos.DatFecha2) AS Fecha2" & vbCrLf
		Strsql += " ,Sum(TblDetalleDocumentos.IntCantidadDoc*TblTransacciones.IntOperacionDoc) * TblProductos.IntPeso as Peso " & vbCrLf
		Strsql += " ,TblDetalleDocumentos.IntValorImpPlastico as ImptoPlastico" & vbCrLf
		'.Properties.Items.Add(Cl_FuncionesBD.GetEmpresaCampoString("StrDescSerie1"))
		If Forma.ChkFiltro1.Checked Then
			If RelTercero.BolRelacion Then
				Strsql += ",(TblDocumentos.StrTercero) As Terceros " & vbCrLf
			End If

		End If
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "FROM TblDetalleDocumentos " & vbCrLf
		Strsql += "INNER JOIN TblDocumentos On TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa And TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion And TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
		Strsql += "INNER JOIN TblTransacciones On TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa And TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
		Strsql += "INNER JOIN TblProductos On TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion
		'Strsql += "And TblDetalleDocumentos.IntCantidadDoc <> 0" & vbCrLf
		Strsql += "GROUP BY TblDocumentos.IntEmpresa" & vbCrLf
		Strsql += ", TblProductos.IntPeso" & vbCrLf
		Strsql += ", TblDetalleDocumentos.IntValorImpPlastico" & vbCrLf
		If Forma.ChkFiltro1.Checked Then
			If RelTercero.BolRelacion Then
				Strsql += ",TblDocumentos.StrTercero" & vbCrLf
			End If

		End If
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf

		Return Strsql

	End Function




	Private Sub ImprimirComparativo(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String = ""
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()




		Dim VCampos(5) As Cl_VariablesGlobales.CamposInf

		'VCampos(1).Izquierda = 580
		Informe.SetAnchoCampo(VCampos, 1, 100)
		Informe.SetAnchoCampo(VCampos, 2, 400)
		Informe.SetAnchoCampo(VCampos, 3, 100)
		Informe.SetAnchoCampo(VCampos, 4, 100)
		Informe.SetAnchoCampo(VCampos, 5, 100)



		StrSql = SqlComparativo(Forma.GrupoReporte)
		PstrInforme = Forma.Informe.Titulo.Text
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			Case 1
				PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
			Case 2
				PstrCaracteristicas = "Fecha " & Forma.Intervalo.FechaI.EditValue
		End Select
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), Forma.SpnDocumento1.EditValue, "Col1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), Forma.SpnDocumento2.EditValue, "Col2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), Forma.SpnDocumento3.EditValue, "Col3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
		Dim i As Integer
		Dim j As Integer
		PGrupoReporte.VUltimo = 1
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoComparativo(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j





		Dim Tercero As String

		Array.Resize(Informe.ACampos, 0)
		PintArr = 15
		PintAlto = 15
		Informe.LlenarArr(VCampos(2), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "Valor1", "Valor1", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "Valor2", "Valor2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "Valor3", "Valor3", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		PintArr = PintArr + 15
		PintArr = PintArr + 15
		Tercero = Cl_FuncionesBD.GetDocumentoCampoString(Forma.TblTransaccion1.TxtClave.Text, Forma.SpnDocumento1.EditValue, "StrTercero")
		Tercero = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrNombre")
		Informe.LlenarArr(VCampos(1), "Tercero Doc 1", "Tercero1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), Tercero, "NTercero1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		PintArr = PintArr + 15
		Tercero = Cl_FuncionesBD.GetDocumentoCampoString(Forma.TblTransaccion2.TxtClave.Text, Forma.SpnDocumento2.EditValue, "StrTercero")
		Tercero = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrNombre")
		Informe.LlenarArr(VCampos(1), "Tercero Doc 1", "Tercero2", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), Tercero, "NTercero2", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		PintArr = PintArr + 15
		Tercero = Cl_FuncionesBD.GetDocumentoCampoString(Forma.TblTransaccion3.TxtClave.Text, Forma.SpnDocumento3.EditValue, "StrTercero")
		Tercero = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrNombre")
		Informe.LlenarArr(VCampos(1), "Tercero Doc 1", "Tercero3", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), Tercero, "NTercero3", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.CrearTotal("Total", 5, Informe.ACampos)

		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlComparativo(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String


		CreaComparativos(Forma.TblTransaccion1.TxtClave.Text, Forma.SpnDocumento1.EditValue, Forma.TblTransaccion2.TxtClave.Text, Forma.SpnDocumento2.EditValue, Forma.TblTransaccion3.TxtClave.Text, Forma.SpnDocumento3.EditValue)
		Strsql = "Select StrProducto As StrCodigo1" & vbCrLf
		Strsql += ",TblProductos.StrDescripcion As StrDescripcion1" & vbCrLf
		Strsql += ",IntValorU1 As Valor1" & vbCrLf
		Strsql += ",IntValorU2 As Valor2" & vbCrLf
		Strsql += ",IntValorU3 As Valor3" & vbCrLf
		Strsql += "FROM tblComparativo INNER JOIN TblProductos On tblComparativo.StrProducto = TblProductos.StrIdProducto" & vbCrLf


		Return Strsql

	End Function
	Private Sub LlenarCamposGrupoComparativo(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
			Case "Documento"

			Case Else

		End Select
		Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.LlenarArr(VCampos(3), "Valor1", "Valor1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "Valor2", "Valor2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "Valor3", "Valor3" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)






	End Sub
	Private Sub CreaComparativos(ByVal PTransaccion1 As String, ByVal PDocumento1 As Long, ByVal PTransaccion2 As String, ByVal PDocumento2 As Long, ByVal PTransaccion3 As String, ByVal PDocumento3 As Long)
		Dim Strsql As String
		Strsql = "delete from tblComparativo"
		Cl_Funciones.EjecutaInstruccion(Strsql, 1)
		Call CreaComparativosDet(PTransaccion1, PDocumento1, 1)
		Call CreaComparativosDet(PTransaccion2, PDocumento2, 2)
		Call CreaComparativosDet(PTransaccion3, PDocumento3, 3)
	End Sub
	Private Sub CreaComparativosDet(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PbytPosicion As Byte)
		Dim Strsql As String
		Dim PstrProducto As String
		Dim Pintvalor As Long
		Dim PstrCampo As String
		PstrCampo = "IntCantidad"
		Select Case Forma.CboCompara.SelectedIndex
			Case 0
				PstrCampo = "IntValorUnitario"
			Case 1
				PstrCampo = "IntCantidad"
		End Select







		Strsql = "Select StrProducto As Producto" & vbCrLf
		Strsql += ",Sum(" & PstrCampo & ") As Campo" & vbCrLf
		Strsql = Strsql & "from tbldetalleDocumentos" & vbCrLf
		Strsql = Strsql & "Where intEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql = Strsql & "And IntTransaccion = '" & PTransaccion & "'" & vbCrLf
		Strsql = Strsql & "And IntDocumento = " & PDocumento & vbCrLf
		Strsql = Strsql & "And StrProducto <> '0'" & vbCrLf
		Strsql = Strsql & "Group By StrProducto" & vbCrLf



		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

		Dim J As Integer
		J = 0

		For J = 0 To Lector.Rows.Count - 1
			PstrProducto = Lector.Rows(J)("Producto")
			Pintvalor = Lector.Rows(J)("Campo")
			CreaProductoComparativo(PstrProducto)
			Call ActualizaComparativo(PstrProducto, Pintvalor, PbytPosicion)



		Next J



	End Sub
	Private Sub CreaProductoComparativo(ByVal PstrProducto As String)
		Dim Strsql As String
		Strsql = "insert into TblComparativo( StrProducto )"
		Strsql = Strsql & " SELECT '" & PstrProducto & "' AS Expr1 "
		Cl_Funciones.EjecutaInstruccion(Strsql, 0)

	End Sub
	Private Sub ActualizaComparativo(ByVal PstrProducto As String, ByVal Pintvalor As Long, ByVal PbytPosicion As Byte)
		Dim Strsql As String
		Strsql = "Update TblComparativo"
		Strsql = Strsql & " set IntValorU" & PbytPosicion & " = " & Pintvalor
		Strsql = Strsql & " Where strProducto = '" & PstrProducto & "'"
		Cl_Funciones.EjecutaInstruccion(Strsql, 1)
	End Sub



	Private Sub ImprimirComparativoCantidad(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String = ""
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()




		Dim VCampos(7) As Cl_VariablesGlobales.CamposInf

		'VCampos(1).Izquierda = 580
		Informe.SetAnchoCampo(VCampos, 1, 100)
		Informe.SetAnchoCampo(VCampos, 2, 200)
		Informe.SetAnchoCampo(VCampos, 3, 100)
		Informe.SetAnchoCampo(VCampos, 4, 100)
		Informe.SetAnchoCampo(VCampos, 5, 100)
		Informe.SetAnchoCampo(VCampos, 6, 100)
		Informe.SetAnchoCampo(VCampos, 7, 100)



		StrSql = SqlComparativoCantidad(Forma.GrupoReporte)
		PstrInforme = Forma.Informe.Titulo.Text
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			Case 1
				PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
			Case 2
				PstrCaracteristicas = "Fecha " & Forma.Intervalo.FechaI.EditValue
		End Select
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		Informe.LlenarArr(VCampos(1), "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DOCUMENTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "TR.PRO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "DOC.PRO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "", "Col4", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "CANT", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(7), "CANT.PRO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

		Dim i As Integer
		Dim j As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoComparativoCantidad(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j



		Informe.MostrarInformeScript()
	End Sub

	Public Function SqlComparativoCantidad(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)

		StrCondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select

		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf

		Strsql = " SELECT   SUM (TblDetalleDocumentos.IntCantidad) as Cantidad
                      , (SELECT  SUM (det1.IntCantidad) as CantidadProd " & vbCrLf
		Strsql += "  FROM TblDetalleDocumentos as det1 " & vbCrLf


		Strsql += "WHERE det1.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += " And det1.IntTransaccion = TblDocumentos.IntTranAux
                    and det1.IntDocumento = TblDocumentos.IntDocRef) Cantidad2  " & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "  FROM TblDetalleDocumentos
                                  INNER JOIN  TblDocumentos ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa AND TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion AND 
                                             TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf

		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion

		Strsql += "  GROUP BY TblDocumentos.IntTransaccion, TblDocumentos.IntDocumento, IntTranAux,TblDocumentos.IntDocRef" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
		Return Strsql

	End Function


	Private Sub LlenarCamposGrupoComparativoCantidad(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
			Case "Documento"

				Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

			Case Else
				Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		End Select


		Informe.LlenarArr(VCampos(6), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(7), "Cantidad2", "Cantidad2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)



	End Sub

	Private Sub ImprimirConsecutivos(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double, ByVal Ptipo As Boolean)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String = ""
		Dim Informe As New Cl_Informes(Forma)
		Dim Strsql As String
		Forma.GrupoReporte.ValidaGrupos()





		Dim VCampos(14) As Cl_VariablesGlobales.CamposInf
		QryDocs()

		If Ptipo Then
			Strsql = SqlNoConsecutivos(Forma.GrupoReporte, Ptipo)
		Else
			Strsql = SqlConsecutivos(Forma.GrupoReporte, Ptipo)
		End If



		'VCampos(1).Izquierda = 420
		'VCampos(1).Ancho = 80
		Informe.SetAnchoCampo(VCampos, 1, 100)
		Informe.SetAnchoCampo(VCampos, 2, 300)
		Informe.SetAnchoCampo(VCampos, 3, 100)
		Informe.SetAnchoCampo(VCampos, 4, 100)
		Informe.SetAnchoCampo(VCampos, 5, 100)
		Informe.SetAnchoCampo(VCampos, 6, 100)

		Informe.SetAnchoCampo(VCampos, 11, 100)
		Informe.SetAnchoCampo(VCampos, 12, 100)
		Informe.SetAnchoCampo(VCampos, 13, 100)
		Informe.SetAnchoCampo(VCampos, 14, 100)










		PstrInforme = Forma.Informe.Titulo.Text
		'PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			Case 1
				PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
			Case 2
				PstrCaracteristicas = "Fecha " & Forma.Intervalo.FechaI.EditValue
		End Select
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(Strsql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82

		Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




		Informe.LlenarArr(VCampos(3), "CANTIDAD", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "INICIAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "FINAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "NO VALIDOS", "NOVALIDOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
		Dim i As Integer
		Dim j As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoConsecutivos(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j


		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "SaldoAnt", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "Debitos", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "Creditos", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "Diferencia", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearTotal("Total", 5, Informe.ACampos)

		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlConsecutivos(ByVal PGruponivel As GruposReporte, ByVal Ptipo As Boolean) As String
		Dim Strsql As String
		Dim StrCondicion As String


		QuitaRelaciones()
		SetRelaciones()
		EvaluarCampos(PGruponivel, Ptipo)






		StrCondicion = " Where QryDocs.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(DatFecha,11) As datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select

		StrCondicion += "AND IntTransaccion <> '0' " & vbCrLf
		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf
		Strsql = "SELECT QryDocs.intEmpresa " & vbCrLf
		Strsql += ",Max(IntDocumento) - Min(IntDocumento) + 1 as Cantidad " & vbCrLf
		Strsql += ",Min(IntDocumento) AS Inicial " & vbCrLf
		Strsql += ",Max(IntDocumento) AS Final " & vbCrLf
		Strsql += ",Max(IntDocumento) - Min(IntDocumento) +1  - Count(IntDocumento) AS  Diferencia " & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

		Strsql += "From QryDocs" & vbCrLf

		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY QryDocs.IntTipo,QryDocs.IntEmpresa" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf


		Return Strsql
	End Function
	Public Function SqlNoConsecutivos(ByVal PGruponivel As GruposReporte, ByVal Ptipo As Boolean) As String
		Dim Strsql As String
		Dim StrCondicion As String
		Dim StrCondicion1 As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarCampos(PGruponivel, Ptipo)


		Try

			StrCondicion = "Where QryDocs.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			'StrCondicion1 = "Where QryConsecutivos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrCondicion1 = ""

			Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
				Case 0
					StrCondicion += " And QryDocs.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
					StrCondicion += " And QryDocs.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
				Case 1, 2
					StrCondicion += " And cast(left(QryDocs.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
			End Select

			StrCondicion += "AND QryDocs.IntTransaccion <> '0' " & vbCrLf
			StrCondicion1 += Forma.GrupoReporte.GetCondicion & vbCrLf


			Strsql = "Select QryDocs.intEmpresa" & vbCrLf
			Strsql += ",QryDocs.IntTransaccion as Transaccion" & vbCrLf
			Strsql += ",Min(QryDocs.IntDocumento) AS Inicial " & vbCrLf
			Strsql += ",Max(QryDocs.IntDocumento) AS Final " & vbCrLf
			Strsql += "From QryDocs " & vbCrLf
			Strsql += " INNER JOIN TblTransacciones ON QryDocs.IntEmpresa = TblTransacciones.IntEmpresa and QryDocs.Inttransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
			Strsql += StrCondicion & vbCrLf
			Strsql += StrCondicion1 & vbCrLf

			Strsql += "GROUP BY QryDocs.IntTipo,QryDocs.IntEmpresa, QryDocs.IntTransaccion " & vbCrLf

			Dim Cmd As New Cl_EjecutarSQL(1)
			Dim Lector As New DataTable
			Dim Inicial, final, n As Long
			Dim Comprobante As String
			Dim sql As String = ""

			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)
			Dim J As Integer
			J = 0
			For J = 0 To Lector.Rows.Count - 1
				Comprobante = Lector.Rows(J)("Transaccion")
				Inicial = Lector.Rows(J)("Inicial")
				final = Lector.Rows(J)("Final")
				For n = Inicial To final
					If sql <> "" Then
						sql += "UNION "
					End If
					sql += "Select " & Cl_VariablesGlobales.EmpresaActual & " As IntEmpresa, '" & Comprobante & "' AS StrComprobante," & n & " As IntDocumento," & Inicial & " As Inicial," & final & " As Final" & vbCrLf
				Next
			Next J




			Call Cl_FuncionesBD.ActualizaConsulta("QryConsecutivos", sql)

			'PPlanContable.BolRelacion = True


			Strsql = "SELECT QryConsecutivos.intEmpresa " & vbCrLf
			Strsql += ",Count(QryConsecutivos.IntDocumento) AS Diferencia " & vbCrLf
			Strsql += ",Min(QryConsecutivos.inicial) AS Inicial " & vbCrLf
			Strsql += ",Max(QryConsecutivos.Final) AS Final " & vbCrLf
			Strsql += ",Max(QryConsecutivos.Final) - Min(QryConsecutivos.inicial) AS Cantidad " & vbCrLf
			Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

			Strsql += "From QryConsecutivos" & vbCrLf

			Strsql += EvaluarRelaciones() & vbCrLf
			Strsql += " Where cast(QryConsecutivos.IntEmpresa as varchar) + cast(QryConsecutivos.StrComprobante as varchar) + cast(QryConsecutivos.IntDocumento as varchar) " & vbCrLf
			Strsql += " not in (Select cast(QryDocs.IntEmpresa as varchar) + cast(QryDocs.IntTransaccion as varchar) + cast(QryDocs.IntDocumento as varchar)" & vbCrLf
			Strsql += " From QryDocs" & vbCrLf
			'Strsql += StrCondicion & vbCrLf
			Strsql += ")" & vbCrLf
			Strsql += StrCondicion1 & vbCrLf


			Strsql += "GROUP BY QryConsecutivos.IntEmpresa" & vbCrLf
			Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf

			Return Strsql
		Catch ex As Exception
			Cl_FuncionesForms.MensajeCritico(ex.Message)
		End Try

		Return ""

	End Function
	Private Sub LlenarCamposGrupoConsecutivos(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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

		Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Select Case StrCampo
			Case "Transaccion"
				Informe.LlenarArr(VCampos(3), "Cantidad", PintArr, PintAlto, 1, 1, 1, 2, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(4), "inicial", PintArr, PintAlto, 1, 1, 1, 4, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(5), "final", PintArr, PintAlto, 1, 1, 1, 3, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(6), "Diferencia", PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		End Select


		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)






	End Sub




	Private Sub ImprimirComprobanteDiario(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String = ""
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String

		Forma.GrupoReporte.ValidaGrupos()

		If Forma.GrupoReporte.ValidaCampos(Forma.Informe.CboInforme.Text, "Tarifa Iva") = False Then
			Cl_FuncionesForms.MensajeCritico("En este Informe deben incluirse todas las tarifas de iva")
			Exit Sub
		End If



		Dim VCampos(43) As Cl_VariablesGlobales.CamposInf

		'VCampos(1).Izquierda = 580
		Informe.SetAnchoCampo(VCampos, 1, 70)
		Informe.SetAnchoCampo(VCampos, 2, 180)
		Informe.SetAnchoCampo(VCampos, 3, 70)
		Informe.SetAnchoCampo(VCampos, 4, 70)
		Informe.SetAnchoCampo(VCampos, 5, 60)
		Informe.SetAnchoCampo(VCampos, 6, 50)
		Informe.SetAnchoCampo(VCampos, 7, 70)
		Informe.SetAnchoCampo(VCampos, 8, 70)
		Informe.SetAnchoCampo(VCampos, 9, 50)
		Informe.SetAnchoCampo(VCampos, 10, 50)
		Informe.SetAnchoCampo(VCampos, 11, 80)
		Informe.SetAnchoCampo(VCampos, 12, 80)
		Informe.SetAnchoCampo(VCampos, 13, 80)

		Informe.SetAnchoCampo(VCampos, 21, 20)
		Informe.SetAnchoCampo(VCampos, 22, 50)
		Informe.SetAnchoCampo(VCampos, 23, 50)
		Informe.SetAnchoCampo(VCampos, 24, 180)
		Informe.SetAnchoCampo(VCampos, 25, 200)
		Informe.SetAnchoCampo(VCampos, 26, 60)

		Informe.SetAnchoCampo(VCampos, 31, 70)
		Informe.SetAnchoCampo(VCampos, 32, 260)
		Informe.SetAnchoCampo(VCampos, 33, 60)
		Informe.SetAnchoCampo(VCampos, 34, 100)

		Informe.SetAnchoCampo(VCampos, 41, 70)
		Informe.SetAnchoCampo(VCampos, 42, 70)
		Informe.SetAnchoCampo(VCampos, 43, 640)





		QryDocsComprobanteDiario(Forma.GrupoReporte)


		StrSql = SqlComprobanteDiario(Forma.GrupoReporte)


		PstrInforme = Forma.Informe.Titulo.Text
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			Case 1
				PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
			Case 2
				PstrCaracteristicas = "Fecha " & Forma.Intervalo.FechaI.EditValue
		End Select
		PstrCaracteristicas += "   Dir: " & Cl_FuncionesBD.GetEmpresaCampoString("Strdireccion")
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)
		'If Len(Forma.CboColumna7.Text) > 0 Then
		'    Informe.Horizontal(True)
		'End If
		'If Len(Forma.CboColumna8.Text) > 0 Then
		'    Informe.Horizontal(True)
		'End If
		'If Len(Forma.CboColumna9.Text) > 0 Then
		'    Informe.Horizontal(True)
		'End If

		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "INICIAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "FINAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "DCTOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "ITEMS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Informe.LlenarArr(VCampos(7), "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(8), "IVA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(9), "IMP1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(10), "IMP2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(10), "TOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(11), Forma.CboColumna6.Text, "Col6", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
		Dim i As Integer
		Dim j As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoComprobanteDiario(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j


		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(32), "TOTALES", "TTOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "IntCantidad", "TIntCantidad", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.LlenarArr(VCampos(7), "Valor", "TValor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(8), "Iva", "TIva", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(9), "Impuesto1", "TImpuesto1", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(10), "Impuesto2", "TImpuesto2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(11), Forma.CboColumna6.Text, "Col6", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


		If Forma.ChkFiltro1.Checked Then
			'se crea primero el panel  que muestra los totales de la izquierda
			ImprimirTotalesComprobanteDiario(Informe, PFuente, PTamano, PintArr + 30)
			'se resta los 30  para que inicie en la misma linea  que la seccion anterior que serian 15 del titulo y 15 del registro.
			PintArr = PintArr - 30
		Else
			PintArr = PintArr + 30
		End If



		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Dim Codigo As String
		Dim Descripcion As String
		Dim Cantidad As Double
		Dim Valor As Double
		Dim PbolNegrilla As Boolean
		Dim Pborde As Integer
		Dim TotalCan As Double
		Dim TotalVal As Double
		Dim Cambio As Double
		Dim StrSqlT As String



		Cambio = SqlComprobanteDiarioCambio(Forma.GrupoReporte)
		StrSqlT = SqlComprobanteDiarioPagos(Forma.GrupoReporte) & vbCrLf
		StrSqlT += "Union all" & vbCrLf
		StrSqlT += SqlComprobanteDiarioNoPagos(Forma.GrupoReporte) & vbCrLf
		'StrSqlT += "Union all" & vbCrLf
		'StrSqlT += SqlComprobanteDiarioRetenciones(Forma.GrupoReporte) & vbCrLf

		'StrSqlT = "SElect 0 as fp, 0 as Descripcion, 0 as Cantidad,0 as valor"

		StrSql = "Select Fp" & vbCrLf
		StrSql += ", Descripcion" & vbCrLf
		StrSql += ", Sum(Cantidad)as Cantidad" & vbCrLf
		StrSql += ", Sum(Valor) as Valor" & vbCrLf

		StrSql += "from (" & vbCrLf
		StrSql += StrSqlT & vbCrLf
		StrSql += ")" & vbCrLf

		StrSql += "Total" & vbCrLf
		StrSql += "Group by Fp" & vbCrLf
		StrSql += ", Descripcion" & vbCrLf

		Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
		Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(32), "F.PAGO", "FPAGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.LlenarArr(VCampos(33), "# TR.", "TR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(34), "VALOR", "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		For j = 0 To Lector.Rows.Count - 1
			Try


				PintArr = PintArr + 15
				Codigo = Lector.Rows(j)("Fp")
				Descripcion = Lector.Rows(j)("Descripcion")
				Cantidad = Lector.Rows(j)("Cantidad")
				Try
					Valor = Lector.Rows(j)("Valor")
				Catch ex As Exception
					Valor = 0
				End Try

				If Codigo = 1 Then
					Valor = Valor - Cambio
				End If
				TotalVal = TotalVal + Valor
				TotalCan = TotalCan + Cantidad
				Informe.LlenarArr(VCampos(1), Codigo, "CampoC" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(32), Descripcion, "CampoD" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(33), Format(Cantidad, "#,###"), "Campo1" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(34), Format(Valor, "#,###"), "Campo2" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j



		PintArr = PintArr + 30
		PbolNegrilla = True
		Informe.LlenarArr(VCampos(32), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(23), Format(TotalCan, "#,###"), "Campo1u", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(34), Format(TotalVal, "#,###"), "Campo2u", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		'Invetario de Equipos
		PintArr = PintArr + 30
		Dim Cmd1 As New Cl_EjecutarSQL(1)
		Dim Lector1 As New DataTable
		Dim StrSqlT1 As String = ""
		Dim Descripcion1 As String
		Dim Serial As String
		Dim Ubicacion As String

		StrSqlT1 += SqlComprobanteDiarioInventario() & vbCrLf

		Lector1 = Cmd1.SelectSqlDataSet(StrSqlT1, "TB1").Tables(0)
		Informe.LlenarArr(VCampos(1), "EQUIPO", "EQUIPO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(32), "SERIAL", "SERIAL", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(33), "", "", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(34), "UBICACION", "UBICACI", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		For j = 0 To Lector1.Rows.Count - 1
			Try


				PintArr = PintArr + 15
				Ubicacion = Lector1.Rows(j)("Ubicacion")
				Descripcion1 = Lector1.Rows(j)("Descripcion")
				Serial = Lector1.Rows(j)("Serial")

				Informe.LlenarArr(VCampos(1), Descripcion1, "CampoCI" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(32), Serial, "Campo1I" & j, PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(34), Ubicacion, "CampoDI" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j


		'Documentos por maquina
		PintArr = PintArr + 30
		Dim Cmd2 As New Cl_EjecutarSQL(1)
		Dim Lector2 As New DataTable
		Dim StrSqlT2 As String = ""
		Dim Descripcion2 As String
		Dim CanDoc As String
		Dim ValorVent As Double

		StrSqlT2 += SqlComprobanteDiarioCantidadDocmaquina() & vbCrLf

		Lector2 = Cmd2.SelectSqlDataSet(StrSqlT2, "TB1").Tables(0)
		Informe.LlenarArr(VCampos(1), "EQUIPO", "EQUIPOD", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(32), "CANT_DOC", "CANT_DOC", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(33), "", "P", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(34), "TOTAL", "TOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		For j = 0 To Lector2.Rows.Count - 1
			Try


				PintArr = PintArr + 15

				Descripcion2 = Lector2.Rows(j)("Descripcion")
				CanDoc = Lector2.Rows(j)("cantidad")
				ValorVent = Lector2.Rows(j)("total")

				Informe.LlenarArr(VCampos(1), Descripcion2, "CampoC2" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(32), CanDoc, "CanDoc" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(34), Format(ValorVent, "#,###"), "ValorVent" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j



		Informe.CrearTotal("Total", 5, Informe.ACampos)


		Informe.MostrarInformeScript()
	End Sub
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

		Select Case StrCampo
			Case "Documento"
				Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(23), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(24), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(25), Campo(3), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


			Case Else
				Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				If StrCampo = "Transaccion" Then
					Informe.LlenarArr(VCampos(3), "DocI", "DocI" & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Informe.LlenarArr(VCampos(4), "DocF", "DocF" & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Informe.LlenarArr(VCampos(5), "Docs", "DocS" & PintNivel, PintArr, PintAlto, 1, 0, 2, 3, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Informe.LlenarArr(VCampos(6), "Items", "ProdD" & PintNivel, PintArr, PintAlto, 1, 0, 2, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				End If

		End Select
		'Informe.LlenarArr(VCampos(2), "Valor", PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(7), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(8), "Iva", "Iva" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(9), "Impuesto1", "Impuesto1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(10), "Impuesto2", "Impuesto2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(11), Forma.CboColumna6.Text, "Col6" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		If Forma.ChkFiltro1.Checked Then
			Informe.LlenarArr(VCampos(3), "Terceros", "Terceros" & PintNivel, PintArr, PintAlto, 1, 1, 1, 15, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End If



		Select Case StrCampo
			Case "Transaccion"
				PintArr = PintArr + 15
				Informe.LlenarArr(VCampos(41), "", "Espa" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(42), "Res. Dian", "Res" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(43), Campo(1), "Res1" & PintNivel, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		End Select

		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)







	End Sub


	Private Sub ImprimirComprobanteDiarioT(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String = ""
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Dim PintEspacio As Integer = 15
		Forma.GrupoReporte.ValidaGrupos()





		Dim VCampos(8) As Cl_VariablesGlobales.CamposInf
		Informe.SetAnchoCampo(VCampos, 1, 100)
		Informe.SetAnchoCampo(VCampos, 2, 100)

		Informe.SetAnchoCampo(VCampos, 4, 30)
		Informe.SetAnchoCampo(VCampos, 5, 170)



		Informe.SetAnchoCampo(VCampos, 7, 0)
		Informe.SetAnchoCampo(VCampos, 8, 200)



		QryDocsComprobanteDiario(Forma.GrupoReporte)

		StrSql = SqlComprobanteDiario(Forma.GrupoReporte)
		PstrInforme = Forma.Informe.Titulo.Text
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			Case 1
				PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
			Case 2
				PstrCaracteristicas = "Fecha " & Forma.Intervalo.FechaI.EditValue
		End Select
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		'Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(3), "INICIAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(4), "FINAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(5), "DCTOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(6), "ITEMS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		'Informe.LlenarArr(VCampos(7), "SUBTOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(8), "IVA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(9), "TOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		'Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, False, PFuente, PTamano, False)

		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
		Dim i As Integer
		Dim j As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoComprobanteDiarioT(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j







		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15

		PintArr = PintArr + PintEspacio

		Informe.LlenarArr(VCampos(8), "TOTALES", "TTOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		PintArr = PintArr + PintEspacio
		'Informe.LlenarArr(VCampos(1), "cantidad", "TCantidad", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(2), "IntCantidad", "TIntCantidad", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		PintArr = PintArr + PintEspacio
		Informe.LlenarArr(VCampos(1), "Valor", "TTValor", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "Valor", "TValor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		PintArr = PintArr + PintEspacio
		Informe.LlenarArr(VCampos(1), "Iva", "TTIva", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "Iva", "Iva", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		PintArr = PintArr + PintEspacio
		Informe.LlenarArr(VCampos(1), "Impuesto1", "TImpuesto1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "Impuesto1", "Impuesto1", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		PintArr = PintArr + PintEspacio
		Informe.LlenarArr(VCampos(1), "Impuesto2", "TImpuesto2", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "Impuesto2", "Impuesto2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		PintArr = PintArr + PintEspacio
		Informe.LlenarArr(VCampos(1), "valor1", "TTvalor1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "Tvalor1", "Tvalor1", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		PintArr = PintArr + PintEspacio
		Informe.LlenarArr(VCampos(1), "Total", "TTTotal", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "Total", "Total", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



		'Informe.LlenarArr(VCampos(7), "Valor", "TValor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(8), "Iva", "TIva", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(9), "Total", "TTotal", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		PintArr = PintArr + PintEspacio

		PintArr = PintArr + PintEspacio

		Informe.LlenarArr(VCampos(8), "FORMAS DE PAGO", "TFPAGO", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		PintArr = PintArr + PintEspacio


		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Dim Codigo As String
		Dim Descripcion As String
		Dim Cantidad As Double
		Dim Valor As Double
		Dim PbolNegrilla As Boolean
		Dim Pborde As Integer
		Dim TotalCan As Double
		Dim TotalVal As Double
		Dim Cambio As Double
		Dim StrSqlT As String
		Cambio = SqlComprobanteDiarioCambio(Forma.GrupoReporte)
		StrSqlT = SqlComprobanteDiarioPagos(Forma.GrupoReporte) & vbCrLf
		StrSqlT += "Union all" & vbCrLf
		StrSqlT += SqlComprobanteDiarioNoPagos(Forma.GrupoReporte) & vbCrLf
		StrSql = "Select Fp" & vbCrLf
		StrSql += ", Descripcion" & vbCrLf
		StrSql += ", Sum(Cantidad)as Cantidad" & vbCrLf
		StrSql += ", Sum(Valor) as Valor" & vbCrLf

		StrSql += "from (" & vbCrLf
		StrSql += StrSqlT & vbCrLf
		StrSql += ")" & vbCrLf

		StrSql += "Total" & vbCrLf
		StrSql += "Group by Fp" & vbCrLf
		StrSql += ", Descripcion" & vbCrLf

		Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
		'Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(22), "F.PAGO", "FPAGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		'Informe.LlenarArr(VCampos(23), "# TR.", "TR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(24), "VALOR", "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		For j = 0 To Lector.Rows.Count - 1
			Try


				PintArr = PintArr + 15
				Codigo = Lector.Rows(j)("Fp")
				Descripcion = Lector.Rows(j)("Descripcion")
				Cantidad = Lector.Rows(j)("Cantidad")

				Valor = Lector.Rows(j)("Valor")
				If Codigo = 1 Then
					Valor = Valor - Cambio
				End If
				TotalVal = TotalVal + Valor
				TotalCan = TotalCan + Cantidad
				'Informe.LlenarArr(VCampos(1), Codigo, "CampoC" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(1), Descripcion, "CampoD" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				'Informe.LlenarArr(VCampos(23), Format(Cantidad, "#,###"), "Campo1" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), Format(Valor, "#,###"), "Campo2" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j
		PintArr = PintArr + 30
		PbolNegrilla = True

		Informe.LlenarArr(VCampos(1), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(23), Format(TotalCan, "#,###"), "Campo1u", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), Format(TotalVal, "#,###"), "Campo2u", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		PintArr = PintArr + PintEspacio
		PintArr = PintArr + PintEspacio
		Informe.LlenarArr(VCampos(8), "INVENTARIO DE EQUIPOS", "IEquipo", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		PintArr = PintArr + PintEspacio
		Informe.LlenarArr(VCampos(8), "UBICACION Y SERIAL", "Ubi_Serial", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		PintArr = PintArr + PintEspacio

		'Invetario de Equipos
		PintArr = PintArr + 30
		Dim Cmd1 As New Cl_EjecutarSQL(1)
		Dim Lector1 As New DataTable
		Dim StrSqlT1 As String = ""
		Dim Serial As String
		Dim Ubicacion As String

		StrSqlT1 += SqlComprobanteDiarioInventario() & vbCrLf

		Lector1 = Cmd1.SelectSqlDataSet(StrSqlT1, "TB1").Tables(0)

		For j = 0 To Lector1.Rows.Count - 1
			Try


				PintArr = PintArr + 15
				Ubicacion = Lector1.Rows(j)("Ubicacion")
				Serial = Lector1.Rows(j)("Serial")

				Informe.LlenarArr(VCampos(1), Ubicacion, "CampoDI" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), Serial, "CampoCI" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j

		Informe.CrearTotal("Total", 5, Informe.ACampos)

		If Cl_VariablesGlobales.ModoHGIPrint = 2 Then
			Informe.Inf.RollPaper = True
			Informe.Inf.PageWidth = 250
		End If

		Informe.MostrarInformeScript()
	End Sub
	Private Sub LlenarCamposGrupoComprobanteDiarioT(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
		Dim Pnivel As NivelReporte = Nothing
		Dim StrCampo As String = ""
		Dim StrCodigo As String = ""
		Dim StrDescripcion As String = ""
		Dim PintEspacio As Integer

		Dim pBolNegrilla As Boolean
		Dim PBorde As Integer = 0
		Dim Campo(9) As String

		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintEspacio = 15
		PintArr = 0
		Forma.GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo)


		If Len(Pnivel.CboNivel.Text) = 0 Then
			Exit Sub
		End If


		StrCampo = Pnivel.CboNivel.Text
		PBorde = Pnivel.CboBorde.EditValue
		PintAlto = Pnivel.TxtAlto.EditValue
		PintArr = PintArr + PintEspacio

		Select Case StrCampo
			Case "Documento"
				'Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				'Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				'Informe.LlenarArr(VCampos(13), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				'Informe.LlenarArr(VCampos(14), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				'Informe.LlenarArr(VCampos(15), Campo(3), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


			Case Else
				Informe.LlenarArr(VCampos(4), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(5), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				If StrCampo = "Transaccion" Then
					pBolNegrilla = False
					PintArr = PintArr + PintEspacio
					PintArr = PintArr + PintEspacio
					Informe.LlenarArr(VCampos(8), Campo(1), "Res1" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)

					PintArr = PintArr + PintEspacio
					Informe.LlenarArr(VCampos(1), "Doc. Inicial", "TDocI" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Informe.LlenarArr(VCampos(2), "DocI", "DocI" & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "#", False)

					PintArr = PintArr + PintEspacio
					Informe.LlenarArr(VCampos(1), "Doc. Final", "TDocF" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Informe.LlenarArr(VCampos(2), "DocF", "DocF" & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "#", False)

					PintArr = PintArr + PintEspacio
					Informe.LlenarArr(VCampos(1), "Documentos", "TDocs" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Informe.LlenarArr(VCampos(2), "DocS", "DocS" & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

					PintArr = PintArr + PintEspacio
					Informe.LlenarArr(VCampos(1), "Items", "TItems" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Informe.LlenarArr(VCampos(2), "Items", "ProdD" & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				End If

		End Select
		PintArr = PintArr + PintEspacio
		Informe.LlenarArr(VCampos(1), "Valor", "TeValor" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

		PintArr = PintArr + PintEspacio
		Informe.LlenarArr(VCampos(1), "Iva", "TeIva" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "Iva", "Iva" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

		PintArr = PintArr + PintEspacio
		Informe.LlenarArr(VCampos(1), "Impuesto1", "TeImpuesto1" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "Impuesto1", "Impuesto1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

		PintArr = PintArr + PintEspacio
		Informe.LlenarArr(VCampos(1), "Impuesto2", "TeImpuesto2" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "Impuesto2", "Impuesto2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


		PintArr = PintArr + PintEspacio
		Informe.LlenarArr(VCampos(1), "Valor1", "TeValor1" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "TValor1", "TValor1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

		PintArr = PintArr + PintEspacio
		Informe.LlenarArr(VCampos(1), "Total", "TeTotal" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "Total", "Total" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

		PintArr = PintArr + PintEspacio
		Informe.LlenarArr(VCampos(1), "Serial", "Tserial" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "Descripcio", "Descripcio" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)

	End Sub

	Private Sub ImprimirTotalesComprobanteDiario(ByRef Informe As Cl_Informes, ByRef PFuente As String, ByRef PTamano As Double, ByVal PInicia As Integer)

		Dim StrSql As String
		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector2 As New DataTable()
		Dim VCampos(4) As Cl_VariablesGlobales.CamposInf
		Dim j As Integer
		Dim PbolNegrilla As Boolean
		Dim Pborde As Integer
		Dim campo1 As Double
		Dim campo2 As Double
		Dim campo3 As Double

		VCampos(1).Izquierda = 500
		VCampos(1).Ancho = 100
		Informe.SetAnchoCampo(VCampos, 2, 100)
		Informe.SetAnchoCampo(VCampos, 3, 100)
		Informe.SetAnchoCampo(VCampos, 4, 35)

		StrSql = SqlTotalesComprobanteDiario(Forma.GrupoReporte)
		PbolNegrilla = False
		PintArr = PInicia
		'ImprimirLinea(Informe, PFuente, PTamano, "Totales", VCampos(1).Izquierda, 300)
		Lector2 = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)

		Informe.LlenarArr(VCampos(1), Forma.CboColumna7.Text, "Colx", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), Forma.CboColumna8.Text, "Coly", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), Forma.CboColumna9.Text, "Colz", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



		IncLinea(1)
		Try
			campo1 = Lector2.Rows(j)(Forma.CboColumna7.Text)
		Catch ex As Exception
		End Try
		Try
			campo2 = Lector2.Rows(j)(Forma.CboColumna8.Text)
		Catch ex As Exception

		End Try
		Try
			campo3 = Lector2.Rows(j)(Forma.CboColumna9.Text)
		Catch ex As Exception

		End Try


		Informe.LlenarArr(VCampos(1), Format(campo1, Cl_VariablesGlobales.FormatoIValor), "Campo1", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False,)
		Informe.LlenarArr(VCampos(2), Format(campo2, Cl_VariablesGlobales.FormatoIValor), "Campo2", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(3), Format(campo3, Cl_VariablesGlobales.FormatoIValor), "Campo3", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



		IncLinea(1)





	End Sub

	Public Function SqlComprobanteDiario(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String
		Dim StrCondicion1 As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion1 = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion1 += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion1 += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2

				If Forma.ChkFiltro2A.Checked Then
					StrCondicion1 += " And TblDocumentos.DatFechaGra  BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
				Else
					StrCondicion1 += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
				End If

		End Select
		If Forma.Permisos.Gestion.Tag = False Then
			If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") = 1 Then
				StrCondicion1 += "And TblDocumentos.StrDVendedor = '" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") & "'" & vbCrLf
			End If
		End If


		StrCondicion = StrCondicion1 & Forma.GrupoReporte.GetCondicion({"Establecimiento"}) & vbCrLf


		Strsql = "SELECT " & vbCrLf
		Strsql += " Sum((TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento)  * TblTransacciones.IntOperacionDoc) AS Valor" & vbCrLf
		Strsql += ",Sum(TblDetalleDocumentos.IntValorIva  * TblTransacciones.IntOperacionDoc) AS Iva" & vbCrLf
		Strsql += ",Sum(TblDetalleDocumentos.IntVrImpuesto1  * TblTransacciones.IntOperacionDoc) AS Impuesto1" & vbCrLf
		Strsql += ",Sum(TblDetalleDocumentos.IntVrImpuesto2  * TblTransacciones.IntOperacionDoc) AS Impuesto2" & vbCrLf
		Strsql += ",Sum(TblDetalleDocumentos.IntValorDescuento  * TblTransacciones.IntOperacionDoc) AS Dscto " & vbCrLf
		Strsql += ",Sum((TblDetalleDocumentos.IntValorTotal -  TblDetalleDocumentos.IntValorDescuento + TblDetalleDocumentos.IntValorIva + TblDetalleDocumentos.IntVrImpuesto1 + TblDetalleDocumentos.IntVrImpuesto2)  * TblTransacciones.IntOperacionDoc) AS Total" & vbCrLf
		'se valida si es el informe de tirilla para incluir el filtro el valor 1 
		If Forma.Informe.Titulo.Text = "Comprobante Informe Diario-T" Then
			Strsql += ", (SELECT sum(TblDocumentos.IntValorPar1) from TblDocumentos  " & vbCrLf
			Strsql += StrCondicion1 & vbCrLf

			'se valida si en el filtro de los niles esta  transaccion o documento
			Select Case Forma.GrupoReporte.Nivel1.CboNivel.Text
				Case "Transaccion", "Documento"
					Strsql += Cl_FuncionesBD.GetCondCombo(Forma.GrupoReporte.Nivel1.Combo, Forma.GrupoReporte.Nivel1.Combo.LblNombre.Text)

			End Select

			Select Case Forma.GrupoReporte.Nivel2.CboNivel.Text
				Case "Transaccion", "Documento"
					Strsql += Cl_FuncionesBD.GetCondCombo(Forma.GrupoReporte.Nivel2.Combo, Forma.GrupoReporte.Nivel2.Combo.LblNombre.Text)
			End Select

			Select Case Forma.GrupoReporte.Nivel3.CboNivel.Text
				Case "Transaccion", "Documento"
					Strsql += Cl_FuncionesBD.GetCondCombo(Forma.GrupoReporte.Nivel3.Combo, Forma.GrupoReporte.Nivel3.Combo.LblNombre.Text)
			End Select
			Select Case Forma.GrupoReporte.Nivel4.CboNivel.Text
				Case "Transaccion", "Documento"
					Strsql += Cl_FuncionesBD.GetCondCombo(Forma.GrupoReporte.Nivel4.Combo, Forma.GrupoReporte.Nivel4.Combo.LblNombre.Text)
			End Select
			Select Case Forma.GrupoReporte.Nivel5.CboNivel.Text
				Case "Transaccion", "Documento"
					Strsql += Cl_FuncionesBD.GetCondCombo(Forma.GrupoReporte.Nivel5.Combo, Forma.GrupoReporte.Nivel5.Combo.LblNombre.Text)
			End Select
			Select Case Forma.GrupoReporte.Nivel6.CboNivel.Text
				Case "Transaccion", "Documento"
					Strsql += Cl_FuncionesBD.GetCondCombo(Forma.GrupoReporte.Nivel6.Combo, Forma.GrupoReporte.Nivel6.Combo.LblNombre.Text)
			End Select
			Select Case Forma.GrupoReporte.Nivel7.CboNivel.Text
				Case "Transaccion", "Documento"
					Strsql += Cl_FuncionesBD.GetCondCombo(Forma.GrupoReporte.Nivel7.Combo, Forma.GrupoReporte.Nivel7.Combo.LblNombre.Text)
			End Select



			Strsql += " ) as  Tvalor1 "
		End If

		''Strsql += ",Sum(TblDocumentos.IntValorPar1 * TblTransacciones.IntOperacionDoc) As Tvalor1 " & vbCrLf

		If RelTransaccion.BolRelacion = True Then
			Strsql += ",TblTransacciones.StrPrefijo + '- ' + CAST( Min(QryDocsComprobanteDiario.DocI) as varchar) AS DocI" & vbCrLf
			Strsql += ",TblTransacciones.StrPrefijo + '- ' + CAST( Max(QryDocsComprobanteDiario.DocF)as varchar) AS DocF" & vbCrLf
		Else
			Strsql += ",Min(TblDocumentos.IntDocumento) AS DocI" & vbCrLf
			Strsql += ",Max(TblDocumentos.IntDocumento) AS DocF" & vbCrLf
		End If
		Strsql += ",Max(QryDocsComprobanteDiario.doc) AS Docs" & vbCrLf
		Strsql += ",Max(QryDocsComprobanteDiario.items) AS Items" & vbCrLf
		Strsql += ",Count(DISTINCT TblDetalleDocumentos.StrProducto) AS Prod" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "From TblDetalleDocumentos" & vbCrLf
		'se valida si la relacion de produto esta activa  para incluirla en el la consulta
		If RelProducto.BolRelacion = False Then
			Strsql += RelProducto.StrRelacion
		End If
		'se valida si la relacion de documento esta activa  para incluirla en el la consulta
		If RelDetalledocumentos.BolRelacion = False Then
			Strsql += RelDetalledocumentos.StrRelacion
		End If
		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += "INNER JOIN QryDocsComprobanteDiario" & Cl_VariablesGlobales.Usuario.Usuario & " as QryDocsComprobanteDiario ON QryDocsComprobanteDiario.IntEmpresa = TblDocumentos.IntEmpresa  and QryDocsComprobanteDiario.IntTransaccion = TblDocumentos.IntTransaccion" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		If RelTransaccion.BolRelacion = True Then
			Strsql += " GROUP BY TblDocumentos.IntEmpresa,TblTransacciones.StrPrefijo" & vbCrLf
		Else
			Strsql += " GROUP BY TblDocumentos.IntEmpresa" & vbCrLf
		End If

		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf

		Return Strsql

	End Function

	Public Function SqlTotalesComprobanteDiario(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				If Forma.ChkFiltro2A.Checked Then
					StrCondicion += " And TblDocumentos.DatFechaGra as BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
				Else
					StrCondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
				End If
		End Select
		If Forma.Permisos.Gestion.Tag = False Then
			If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") = 1 Then
				StrCondicion += "And TblDocumentos.StrDVendedor = '" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") & "'" & vbCrLf
			End If
		End If

		'se excluye  dentro de las llaves los filtros que no tendrá en cuenta
		StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion({"Producto", "Establecimiento", "Linea", "Grupo", "Tipo"}) & vbCrLf


		Strsql = "SELECT " & vbCrLf
		Strsql += " Sum(TblDocumentos.Intvalor * TblTransacciones.IntOperacionDoc) as Valor" & vbCrLf
		Strsql += " ,Sum(TblDocumentos.IntDDescuento * TblTransacciones.IntOperacionDoc) as Dscto" & vbCrLf
		Strsql += " ,Sum(TblDocumentos.IntSubtotal  * TblTransacciones.IntOperacionDoc) as SubTotal" & vbCrLf
		Strsql += " ,Sum(TblDocumentos.IntIva  * TblTransacciones.IntOperacionDoc) as Iva" & vbCrLf
		Strsql += " ,Sum(TblDocumentos.IntVrImpuesto1 * TblTransacciones.IntOperacionDoc) as Impuesto1" & vbCrLf
		Strsql += " ,Sum(TblDocumentos.IntRetFte * TblTransacciones.IntOperacionDoc) as RetFte" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntRetCree * TblTransacciones.IntOperacionDoc) as RetCree" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntRetIva * TblTransacciones.IntOperacionDoc) as RetIva" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntRetIca * TblTransacciones.IntOperacionDoc) as RetIca" & vbCrLf
		Strsql += " ,Sum(TblDocumentos.IntCostoAgregado * TblTransacciones.IntOperacionDoc) as CostoA" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntNeto * TblTransacciones.IntOperacionDoc) as Neto" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntTotal * TblTransacciones.IntOperacionDoc) as Total" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntValorPar1 * TblTransacciones.IntOperacionDoc) as Valor1" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntValorPar2 * TblTransacciones.IntOperacionDoc) as Valor2" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntValorPar3 * TblTransacciones.IntOperacionDoc) as Valor3" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntValorPar4 * TblTransacciones.IntOperacionDoc) as Valor4" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntIntereses * TblTransacciones.IntOperacionDoc ) as Intereses" & vbCrLf

		Strsql += "From TblDocumentos" & vbCrLf
		Strsql += "INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf

		Strsql += StrCondicion & vbCrLf





		Return Strsql

	End Function
	Public Function XSqlComprobanteDiario(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select
		StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion & vbCrLf





		Strsql = "SELECT " & vbCrLf
		Strsql += " Sum((TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento)  * TblTransacciones.IntOperacionDoc) AS Valor" & vbCrLf
		Strsql += ",Sum(TblDetalleDocumentos.IntValorIva  * TblTransacciones.IntOperacionDoc) AS Iva" & vbCrLf
		Strsql += ",Sum(TblDetalleDocumentos.IntValorDescuento  * TblTransacciones.IntOperacionDoc) AS Descuento " & vbCrLf
		Strsql += ",Sum((TblDetalleDocumentos.IntValorTotal -  TblDetalleDocumentos.IntValorDescuento + TblDetalleDocumentos.IntValorIva)  * TblTransacciones.IntOperacionDoc) AS Total" & vbCrLf
		Strsql += ",Min(TblDocumentos.IntDocumento ) AS DocI" & vbCrLf
		Strsql += ",Max(TblDocumentos.IntDocumento) AS DocF" & vbCrLf
		Strsql += ",Count(DISTINCT TblDocumentos.IntDocumento) AS Docs" & vbCrLf
		Strsql += ",Count(DISTINCT TblDetalleDocumentos.StrProducto) AS Prod" & vbCrLf
		'Strsql += ",TblDocumentos.IntDocumento AS Doc" & vbCrLf
		'Strsql += ",TblDetalleDocumentos.StrProducto AS Prod" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "From TblDetalleDocumentos" & vbCrLf
		Strsql += "INNER JOIN TblProductos  ON TblDetalleDocumentos.StrProducto  = TblProductos.StrIdProducto " & vbCrLf
		'Strsql += "INNER JOIN TblIvas ON TblIvas.IntIdIva = TblProductos.IntIva" & vbCrLf
		Strsql += "INNER JOIN TblDocumentos ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa  and TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion  and  TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += " GROUP BY TblDocumentos.IntEmpresa" & vbCrLf
		'Strsql += ",TblDocumentos.IntDocumento " & vbCrLf
		'Strsql += ",TblDetalleDocumentos.StrProducto " & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf

		Return Strsql

	End Function
	Public Function SqlComprobanteDiarioPagos(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				If Forma.ChkFiltro2A.Checked Then
					StrCondicion += " And TblDocumentos.DatFechaGra BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
				Else
					StrCondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
				End If

		End Select
		If Forma.Permisos.Gestion.Tag = False Then
			If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") = 1 Then
				StrCondicion += "And TblDocumentos.StrDVendedor = '" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") & "'" & vbCrLf
			End If
		End If
		'con esta linea se excluyen de la condicion los filtros que esten dentro de las llaves
		StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion({"Producto", "Establecimiento", "Linea", "Grupo", "Tipo"}) & vbCrLf

		Strsql = "select TblDocumentosPago.IntForPago as Fp" & vbCrLf
		Strsql += ",TblFormasDepago.StrDescripcion as Descripcion" & vbCrLf
		Strsql += ",Count(TblDocumentosPago.IntEmpresa)as Cantidad" & vbCrLf
		Strsql += ",Sum(TblDocumentosPago.IntValor  * TblTransacciones.IntOperacionDoc)as Valor" & vbCrLf
		Strsql += "from TblDocumentosPago" & vbCrLf
		Strsql += "inner join TblFormasDepago on TblDocumentosPago.IntForPago = TblFormasDepago.intIdFormapago" & vbCrLf
		Strsql += "inner join TblDocumentos on TblDocumentosPago.IntEmpresa = TblDocumentos.intEmpresa and TblDocumentosPago.IntTransaccion = TblDocumentos.intTransaccion And TblDocumentosPago.IntDocumento = TblDocumentos.intDocumento" & vbCrLf
		Strsql += "inner join TblTransacciones on TblDocumentos.IntEmpresa = TblTransacciones.intEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.intIdTransaccion" & vbCrLf
		'If RelDetalledocumentos.BolRelacion = True Or RelProducto.BolRelacion Then
		'    Strsql += " INNER Join TblDetalleDocumentos   ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa  And TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion  And  TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
		'End If
		'If RelProducto.BolRelacion Then
		'    Strsql += RelProducto.StrRelacion & vbCrLf
		'End If
		'If RelGrupo.BolRelacion Then
		'    Strsql += RelGrupo.StrRelacion & vbCrLf
		'End If
		'If RelLinea.BolRelacion Then
		'    Strsql += RelLinea.StrRelacion & vbCrLf
		'End If
		'If PTipoPr.BolRelacion Then
		'    Strsql += PTipoPr.StrRelacion & vbCrLf
		'End If
		Strsql += StrCondicion
		Strsql += "Group by TblDocumentosPago.IntForPago , TblFormasDepago.StrDescripcion" & vbCrLf

		Return Strsql

	End Function
	Public Function SqlComprobanteDiarioNoPagos(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2

				If Forma.ChkFiltro2A.Checked Then
					StrCondicion += " And TblDocumentos.DatFechaGra BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
				Else
					StrCondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
				End If

		End Select

		If Forma.Permisos.Gestion.Tag = False Then
			If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") = 1 Then
				StrCondicion += "And TblDocumentos.StrDVendedor = '" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") & "'" & vbCrLf
			End If
		End If

		StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion({"Producto", "Establecimiento", "Linea", "Grupo", "Tipo"}) & vbCrLf

		Strsql = "select '0' as Fp" & vbCrLf
		Strsql += ",'Sin Pago' as Descripcion" & vbCrLf
		Strsql += ",Count(TblDocumentos.IntEmpresa )as Cantidad" & vbCrLf
		Strsql += ",CASE IntSoloNeto When  1 THEN Sum(TblDocumentos.IntNeto  * TblTransacciones.IntOperacionDoc)  ELSE Sum(TblDocumentos.IntTotal  * TblTransacciones.IntOperacionDoc)  END as Valor" & vbCrLf
		Strsql += "from TblFormasdePAgo, TblDocumentos" & vbCrLf
		Strsql += "inner join TblTransacciones on TblDocumentos.IntEmpresa = TblTransacciones.intEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.intIdTransaccion" & vbCrLf
		Strsql += "Left outer join TblDocumentosPago on TblDocumentos.IntEmpresa = TblDocumentosPago.intEmpresa and TblDocumentos.IntTransaccion = TblDocumentosPago.intTransaccion and TblDocumentos.IntDocumento = TblDocumentosPago.IntDocumento" & vbCrLf
		'If RelDetalledocumentos.BolRelacion = True Or RelProducto.BolRelacion Then
		'    Strsql += " INNER Join TblDetalleDocumentos   ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa  And TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion  And  TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
		'End If
		'If RelProducto.BolRelacion Then
		'    Strsql += RelProducto.StrRelacion & vbCrLf
		'End If
		'If RelGrupo.BolRelacion Then
		'    Strsql += RelGrupo.StrRelacion & vbCrLf
		'End If
		'If RelLinea.BolRelacion Then
		'    Strsql += RelLinea.StrRelacion & vbCrLf
		'End If
		'If PTipoPr.BolRelacion Then
		'    Strsql += PTipoPr.StrRelacion & vbCrLf
		'End If
		Strsql += StrCondicion & vbCrLf
		Strsql += "And (TblDocumentos.IntNeto > 0 or TblDocumentos.IntTotal > 0)" & vbCrLf
		Strsql += "And TblFormasDepago.IntFpGrupo = 5" & vbCrLf
		Strsql += "and TblDocumentosPago.IntEmpresa is null" & vbCrLf
		Strsql += "Group by TblFormasDepago.IntIdFormaPago , TblFormasDepago.StrDescripcion, TblTransacciones.IntSoloNeto, Tbltransacciones.IntPuntoVenta" & vbCrLf
		Return Strsql

	End Function



	Public Function SqlCierreDiarioPagos(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()


		StrCondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select
		If Forma.Permisos.Gestion.Tag = False Then
			If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") = 1 Then
				StrCondicion += "And TblDocumentos.StrDVendedor = '" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") & "'" & vbCrLf
			End If
		End If


		StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion & vbCrLf


		Strsql = "select " & vbCrLf
		Strsql += "CASE TblFormasDepago.IntFpGrupo When  1 THEN Sum(TblDocumentosPago.IntValor  * TblTransacciones.IntOperacionDoc)  ELSE 0  END as Efectivo" & vbCrLf
		Strsql += ",CASE TblFormasDepago.IntFpGrupo When  2 THEN Sum(TblDocumentosPago.IntValor  * TblTransacciones.IntOperacionDoc)  ELSE 0  END as Cheque" & vbCrLf
		Strsql += ",CASE TblFormasDepago.IntFpGrupo When  4 THEN Sum(TblDocumentosPago.IntValor  * TblTransacciones.IntOperacionDoc)  ELSE 0  END as Tarjeta" & vbCrLf
		Strsql += ",CASE TblFormasDepago.IntFpGrupo When  3 THEN Sum(TblDocumentosPago.IntValor  * TblTransacciones.IntOperacionDoc)  ELSE 0  END as Transferencia" & vbCrLf
		Strsql += "from TblDocumentosPago" & vbCrLf
		Strsql += "inner join TblFormasDepago on TblDocumentosPago.IntForPago = TblFormasDepago.intIdFormapago" & vbCrLf
		Strsql += "inner join TblDocumentos on TblDocumentosPago.IntEmpresa = TblDocumentos.intEmpresa and TblDocumentosPago.IntTransaccion = TblDocumentos.intTransaccion And TblDocumentosPago.IntDocumento = TblDocumentos.intDocumento" & vbCrLf
		Strsql += "inner join TblTransacciones on TblDocumentos.IntEmpresa = TblTransacciones.intEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.intIdTransaccion" & vbCrLf
		Strsql += StrCondicion
		Strsql += "Group by TblFormasDepago.IntFpGrupo" & vbCrLf

		Return Strsql

	End Function
	Public Function SqlCierreDiarioNoPagos(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()
		'EvaluarListas(PGruponivel)


		StrCondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select

		If Forma.Permisos.Gestion.Tag = False Then
			If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") = 1 Then
				StrCondicion += "And TblDocumentos.StrDVendedor = '" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") & "'" & vbCrLf
			End If
		End If

		StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion & vbCrLf
		Strsql = "select " & vbCrLf
		Strsql += "CASE TblFormasDepago.IntFpGrupo When  1 THEN Sum(TblDocumentos.IntNeto  * TblTransacciones.IntOperacionDoc)  ELSE Sum(TblDocumentos.IntTotal  * TblTransacciones.IntOperacionDoc)  END as Efectivo" & vbCrLf
		Strsql += ",CASE TblFormasDepago.IntFpGrupo When  2 THEN Sum(TblDocumentos.IntNeto  * TblTransacciones.IntOperacionDoc)  ELSE Sum(TblDocumentos.IntTotal  * TblTransacciones.IntOperacionDoc)  END as Cheque" & vbCrLf
		Strsql += ",CASE TblFormasDepago.IntFpGrupo When  4 THEN Sum(TblDocumentos.IntNeto  * TblTransacciones.IntOperacionDoc)  ELSE Sum(TblDocumentos.IntTotal  * TblTransacciones.IntOperacionDoc)  END as Tarjeta" & vbCrLf
		Strsql += ",CASE TblFormasDepago.IntFpGrupo When  3 THEN Sum(TblDocumentos.IntNeto  * TblTransacciones.IntOperacionDoc)  ELSE Sum(TblDocumentos.IntTotal  * TblTransacciones.IntOperacionDoc)  END as Transferencia" & vbCrLf
		Strsql += "from TblFormasdePAgo, TblDocumentos" & vbCrLf
		Strsql += "inner join TblTransacciones on TblDocumentos.IntEmpresa = TblTransacciones.intEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.intIdTransaccion" & vbCrLf
		Strsql += "Left outer join TblDocumentosPago on TblDocumentos.IntEmpresa = TblDocumentosPago.intEmpresa and TblDocumentos.IntTransaccion = TblDocumentosPago.intTransaccion and TblDocumentos.IntDocumento = TblDocumentosPago.IntDocumento" & vbCrLf
		'Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "And TblFormasDepago.IntFpGrupo = 5" & vbCrLf
		Strsql += "and TblDocumentosPago.IntEmpresa is null" & vbCrLf
		Strsql += "Group by TblFormasDepago.IntFpGrupo" & vbCrLf






		Return Strsql

	End Function
	Public Function SqlComprobanteDiarioRetenciones(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select
		StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion & vbCrLf


		Strsql = "select '99' as Fp" & vbCrLf
		Strsql += ",'Retenciones' as Descripcion" & vbCrLf
		Strsql += ",Count(TblDocumentos.IntEmpresa )as Cantidad" & vbCrLf
		Strsql += ",Sum((TblDocumentos.IntRetFte + TblDocumentos.IntRetCree)  * TblTransacciones.IntOperacionDoc) * 1 as Valor" & vbCrLf
		Strsql += "from TblDocumentos" & vbCrLf
		Strsql += "inner join TblTransacciones on TblDocumentos.IntEmpresa = TblTransacciones.intEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.intIdTransaccion" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "And (TblDocumentos.IntRetFte + TblDocumentos.IntRetCree) <> 0" & vbCrLf
		'Strsql += "Group by TblFormasDepago.IntIdFormaPago , TblFormasDepago.StrDescripcion" & vbCrLf






		Return Strsql

	End Function
	Public Function SqlComprobanteDiarioCambio(ByVal PGruponivel As GruposReporte) As Double
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()
		'    EvaluarListas(PGruponivel)


		StrCondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				If Forma.ChkFiltro2A.Checked Then
					StrCondicion += " And TblDocumentos.DatFechaGra BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
				Else
					StrCondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
				End If

		End Select

		If Forma.Permisos.Gestion.Tag = False Then
			If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") = 1 Then
				StrCondicion += "And TblDocumentos.StrDVendedor = '" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") & "'" & vbCrLf
			End If
		End If


		StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion({"Producto", "Establecimiento", "Linea", "Grupo", "Tipo"}) & vbCrLf


		Strsql = "select Sum(TblDocumentos.IntCambio  * TblTransacciones.IntOperacionDoc) as Cambio" & vbCrLf
		Strsql += "from TblDocumentos" & vbCrLf
		Strsql += "inner join TblTransacciones on TblDocumentos.IntEmpresa = TblTransacciones.intEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.intIdTransaccion" & vbCrLf
		'Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion




		Try
			Return Cl_VariablesGlobales.RetornaSql(Strsql)
		Catch ex As Exception
			Return 0
		End Try


	End Function


	Private Sub ImprimirCuadre(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String = ""
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()


		Dim VCampos(22) As Cl_VariablesGlobales.CamposInf

		VCampos(1).Izquierda = 640
		VCampos(1).Ancho = 80
		Informe.SetAnchoCampo(VCampos, 2, 80)
		Informe.SetAnchoCampo(VCampos, 3, 80)
		Informe.SetAnchoCampo(VCampos, 4, 80)
		Informe.SetAnchoCampo(VCampos, 5, 80)

		Informe.SetAnchoCampo(VCampos, 11, 20)
		Informe.SetAnchoCampo(VCampos, 12, 50)
		Informe.SetAnchoCampo(VCampos, 13, 70)
		Informe.SetAnchoCampo(VCampos, 14, 100)
		Informe.SetAnchoCampo(VCampos, 15, 400)

		Informe.SetAnchoCampo(VCampos, 21, 70)
		Informe.SetAnchoCampo(VCampos, 22, 570)


		StrSql = SqlCuadre(Forma.GrupoReporte)







		PstrInforme = Forma.Informe.Titulo.Text
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			Case 1
				PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
			Case 2
				PstrCaracteristicas = "Fecha " & Forma.Intervalo.FechaI.EditValue
		End Select

		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		If PGrupoReporte.MuestraDetalle("Documento") Then
			Informe.LlenarArr(VCampos(11), "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(12), "DOCUMENTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(13), "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(14), "TERCERO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(15), "", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			'Informe.LlenarArr(VCampos(15), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Else
			Informe.LlenarArr(VCampos(21), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(22), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		End If
		Informe.LlenarArr(VCampos(1), "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "CUADRE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

		Dim i As Integer
		Dim j As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoCuadre(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j



		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(22), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(1), "Valor", "ValorT", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "Cuadre", "CuadreT", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearTotal("Total", 5, Informe.ACampos)
		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlCuadre(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)

		StrCondicion = " Where QryDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf


		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And QryDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And QryDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				If Forma.ChkFiltro1.Checked Then
					'StrCondicion += " And cast(left(QryDocumentos.DatFechaGra,16) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
					StrCondicion += " And cast(QryDocumentos.DatFechaGra as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
				Else
					StrCondicion += " And cast(left(QryDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
				End If
		End Select
		If Forma.ChkFiltro2A.Checked Then
			StrCondicion += "And TblTransacciones.IntCuadre <> 0" & vbCrLf


		End If

		StrCondicion += "And QryDocumentos.IntTransaccion <> '0' " & vbCrLf
		StrCondicion += "And QryDocumentos.IntDocumento Not in (Select IntDocumento From TblPendientes Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & ")" & vbCrLf
		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf

		RelTransaccion.BolRelacion = True
		'RelTercero.BolRelacion = True


		Strsql = "SELECT  QryDocumentos.IntEmpresa" & vbCrLf
		Strsql += ",Sum(abs(QryDocumentos.IntValor) * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as Valor" & vbCrLf
		Select Case Forma.CboColumna1.Text
			Case "Total"
				Strsql += ",Sum(abs(QryDocumentos.IntValor) * TblTransacciones.IntCuadre) / " & IntExpresado & " as Cuadre" & vbCrLf
			Case "Neto"
				Strsql += ",Sum(abs(QryDocumentos.IntNeto) * TblTransacciones.IntCuadre) / " & IntExpresado & " as Cuadre" & vbCrLf
		End Select

		Strsql += ",Count(QryDocumentos.IntDocumento) as Documentos" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

		Strsql += "FROM QryDocumentos " & vbCrLf
		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY QryDocumentos.IntEmpresa" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf
		Return Strsql
	End Function
	Private Sub LlenarCamposGrupoCuadre(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
			Case "Documento"

				Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(13), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(14), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(15), Campo(3), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




			Case Else

				Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End Select
		Informe.LlenarArr(VCampos(1), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "Cuadre", "Cuadre" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)






	End Sub

	Private Sub ImprimirDocumentosPago(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String = ""
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()


		Dim VCampos(22) As Cl_VariablesGlobales.CamposInf

		VCampos(1).Izquierda = 640
		VCampos(1).Ancho = 80

		'VCampos(1).Izquierda = 0
		'VCampos(1).Ancho = 0
		Informe.SetAnchoCampo(VCampos, 2, 80)
		Informe.SetAnchoCampo(VCampos, 3, 80)
		Informe.SetAnchoCampo(VCampos, 4, 80)
		Informe.SetAnchoCampo(VCampos, 5, 80)

		Informe.SetAnchoCampo(VCampos, 11, 20)
		Informe.SetAnchoCampo(VCampos, 12, 50)
		Informe.SetAnchoCampo(VCampos, 13, 570)

		Informe.SetAnchoCampo(VCampos, 21, 70)
		Informe.SetAnchoCampo(VCampos, 22, 570)


		StrSql = SqlDocumentosPago(Forma.GrupoReporte)







		PstrInforme = Forma.Informe.Titulo.Text
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			Case 1
				PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
			Case 2
				PstrCaracteristicas = "Fecha " & Forma.Intervalo.FechaI.EditValue
		End Select

		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		If PGrupoReporte.MuestraDetalle("Documento") Then
			Informe.LlenarArr(VCampos(11), "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(12), "DOCUMENTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(13), "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Else
			Informe.LlenarArr(VCampos(21), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(22), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		End If
		Informe.LlenarArr(VCampos(1), "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "PAGO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

		Dim i As Integer
		Dim j As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoDocumentosPago(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j



		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(22), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(1), "Valor", "ValorT", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "Pago", "PagoT", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearTotal("Total", 5, Informe.ACampos)
		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlDocumentosPago(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String = ""
		Dim StrCondicion1 As String = ""

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = " Where QryDocumentosPago.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And QryDocumentosPago.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And QryDocumentosPago.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(QryDocumentosPago.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select

		StrCondicion += " And QryDocumentosPago.IntTransaccion <> '0' " & vbCrLf
		If Forma.ChkFiltro1.Checked Then
			StrCondicion1 = "Having Sum(QryDocumentosPago.IntValor) <> Sum(QryDocumentosPago.IntPago)" & vbCrLf
		End If
		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf

		RelTransaccion.BolRelacion = True
		'PTercero.BolRelacion = True


		Strsql = "SELECT  QryDocumentosPago.IntEmpresa" & vbCrLf
		Strsql += ",Sum(QryDocumentosPago.IntValor) as Valor" & vbCrLf
		Strsql += ",Sum(QryDocumentosPago.IntPago) as Pago" & vbCrLf

		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

		Strsql += "FROM QryDocumentosPago " & vbCrLf
		Strsql += "INNER JOIN TblDocumentos ON QryDocumentosPago.IntEmpresa = TblDocumentos.IntEmpresa and QryDocumentosPago.IntDocumento = TblDocumentos.IntDocumento and QryDocumentosPago.IntTransaccion = TblDocumentos.IntTransaccion " & vbCrLf
		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY QryDocumentosPago.IntEmpresa" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf
		Strsql += StrCondicion1 & vbCrLf
		Return Strsql
	End Function
	Private Sub LlenarCamposGrupoDocumentosPago(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
			Case "Documento", "Tipo"

				Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(13), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




			Case Else

				Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End Select
		Informe.LlenarArr(VCampos(1), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(2), "Pago", "Pago" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)






	End Sub
	Private Sub ImprimirDocumentosDetalle(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String = ""
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()


		Dim VCampos(22) As Cl_VariablesGlobales.CamposInf

		VCampos(1).Izquierda = 640
		VCampos(1).Ancho = 80
		Informe.SetAnchoCampo(VCampos, 2, 80)
		Informe.SetAnchoCampo(VCampos, 3, 80)
		Informe.SetAnchoCampo(VCampos, 4, 80)
		Informe.SetAnchoCampo(VCampos, 5, 80)

		Informe.SetAnchoCampo(VCampos, 11, 20)
		Informe.SetAnchoCampo(VCampos, 12, 50)
		Informe.SetAnchoCampo(VCampos, 13, 570)

		Informe.SetAnchoCampo(VCampos, 21, 70)
		Informe.SetAnchoCampo(VCampos, 22, 570)


		StrSql = SqlDocumentosDetalle(Forma.GrupoReporte)







		PstrInforme = Forma.Informe.Titulo.Text
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			Case 1
				PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
			Case 2
				PstrCaracteristicas = "Fecha " & Forma.Intervalo.FechaI.EditValue
		End Select

		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		If PGrupoReporte.MuestraDetalle("Documento") Then
			Informe.LlenarArr(VCampos(11), "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(12), "DOCUMENTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(13), "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Else
			Informe.LlenarArr(VCampos(21), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(22), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		End If
		Informe.LlenarArr(VCampos(1), "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DETALLE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

		Dim i As Integer
		Dim j As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoDocumentosDetalle(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j



		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(22), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(1), "Valor", "ValorT", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "Detalle", "DetalleT", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearTotal("Total", 5, Informe.ACampos)
		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlDocumentosDetalle(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = " Where QryDocumentosDetalle.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And QryDocumentosDetalle.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And QryDocumentosDetalle.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(QryDocumentosDetalle.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select

		StrCondicion += " And QryDocumentosDetalle.IntTransaccion <> '0' " & vbCrLf
		If Forma.ChkFiltro1.Checked Then
			StrCondicion += "and QryDocumentosDetalle.IntSubTotal <> TblDocumentos.IntSubTotal" & vbCrLf
		End If

		If Forma.Permisos.Gestion.Tag = False Then
			If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") = 1 Then
				StrCondicion += "And TblDocumentos.StrDVendedor = '" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") & "'" & vbCrLf
			End If
		End If


		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf

		RelTransaccion.BolRelacion = True
		'PTercero.BolRelacion = True


		Strsql = "SELECT  QryDocumentosDetalle.IntEmpresa" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntSubTotal) as Valor" & vbCrLf
		Strsql += ",Sum(QryDocumentosDetalle.IntSubTotal) as Detalle" & vbCrLf

		'Strsql += ",Sum(QryDocumentosDetalle.IntPago) as Pago" & vbCrLf

		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

		Strsql += "FROM QryDocumentosDetalle " & vbCrLf
		Strsql += "Inner join TblDocumentos On QryDocumentosDetalle.IntEmpresa = TblDocumentos.IntEmpresa And QryDocumentosDetalle.IntTransaccion = TblDocumentos.IntTransaccion And QryDocumentosDetalle.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY QryDocumentosDetalle.IntEmpresa" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf
		Return Strsql
	End Function
	Private Sub LlenarCamposGrupoDocumentosDetalle(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
			Case "Documento", "Tipo"

				Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(13), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Case Else

				Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End Select
		Informe.LlenarArr(VCampos(1), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "Detalle", "Detalle" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)

	End Sub
	Public Function SqlComprobanteDiarioInventario() As String
		Dim Strsql As String
		Dim StrCondicion As String = ""

		StrCondicion += Forma.GrupoReporte.GetIncluirCondicion("Establecimiento") & vbCrLf

		Strsql = "select isnull(TblEstacionesPos.StrDescripcion,'') as Descripcion" & vbCrLf
		Strsql += ",isnull(StrSerial,'') as Serial" & vbCrLf
		Strsql += ",isnull(StrUbicacion,'') as Ubicacion" & vbCrLf
		Strsql += "from TblEstacionesPos" & vbCrLf
		Strsql += "inner join TblEstablecimientos on TblEstablecimientos.StrIdEstablecimiento=TblEstacionesPos.StrEstablecimiento" & vbCrLf
		Strsql += "where StrIdEstacion=StrIdEstacion" & vbCrLf
		Strsql += StrCondicion

		Return Strsql

	End Function

	Public Function SqlComprobanteDiarioCantidadDocmaquina() As String
		Dim Strsql As String
		Dim StrCondicion As String = ""

		StrCondicion = Forma.GrupoReporte.GetIncluirCondicion("Establecimiento") & vbCrLf
		StrCondicion = Forma.GrupoReporte.GetIncluirCondicion("Transaccion") & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select

		Strsql = "select isnull(TblEstacionesPos.StrDescripcion,'') as Descripcion" & vbCrLf
		Strsql += ",COUNT(*) as cantidad" & vbCrLf
		Strsql += ", SUM (IntTotal) as total" & vbCrLf
		Strsql += "from TblEstacionesPos" & vbCrLf
		Strsql += "inner join TblEstablecimientos on TblEstablecimientos.StrIdEstablecimiento=TblEstacionesPos.StrEstablecimiento" & vbCrLf
		Strsql += "Left join TblDocumentos on TblEstacionesPos.StrIdEstacion = TblDocumentos.IntCaja" & vbCrLf
		Strsql += "where StrIdEstacion=StrIdEstacion" & vbCrLf
		Strsql += StrCondicion
		Strsql += "group by   TblEstacionesPos.StrDescripcion, StrSerial, StrUbicacion " & vbCrLf

		Return Strsql

	End Function

	Private Sub ImprimirCierreDiario(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String = ""
		Dim Informe As New Cl_Informes(Forma)

		'Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()

		'valida si el primer filtro este activo para desplegar el informe.
		If Forma.GrupoReporte.Nivel1.PbolImprime = False Then
			Exit Sub
		End If


		Dim VCampos(43) As Cl_VariablesGlobales.CamposInf

		VCampos(1).Izquierda = 400
		VCampos(1).Ancho = 150
		Informe.SetAnchoCampo(VCampos, 2, 80)
		Informe.SetAnchoCampo(VCampos, 3, 80)
		Informe.SetAnchoCampo(VCampos, 4, 80)
		Informe.SetAnchoCampo(VCampos, 5, 80)
		Informe.SetAnchoCampo(VCampos, 6, 80)
		Informe.SetAnchoCampo(VCampos, 7, 80)
		Informe.SetAnchoCampo(VCampos, 8, 90)

		Informe.SetAnchoCampo(VCampos, 11, 100)
		Informe.SetAnchoCampo(VCampos, 12, 300)
		Informe.SetAnchoCampo(VCampos, 13, 400)
		Informe.SetAnchoCampo(VCampos, 14, 270)

		Informe.SetAnchoCampo(VCampos, 15, 10)
		Informe.SetAnchoCampo(VCampos, 16, 10)

		Informe.SetAnchoCampo(VCampos, 31, 70)
		Informe.SetAnchoCampo(VCampos, 32, 280)
		Informe.SetAnchoCampo(VCampos, 33, 60)
		Informe.SetAnchoCampo(VCampos, 34, 120)

		Informe.SetAnchoCampo(VCampos, 41, 70)
		Informe.SetAnchoCampo(VCampos, 42, 70)
		Informe.SetAnchoCampo(VCampos, 43, 660)


		PstrInforme = Forma.Informe.Titulo.Text
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			Case 1
				PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
			Case 2
				PstrCaracteristicas = "Fecha " & Forma.Intervalo.FechaI.EditValue
		End Select

		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme("", PstrInforme)

		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		Informe.LlenarArr(VCampos(11), "DOCUMENTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(12), "TERCERO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(13), "PRODUCTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Dim PLineaI As Integer
		Dim PLineaF As Integer

		PLineaI = PintArr
		ImprimirCdIngresos(Informe, PFuente, PTamano)
		PLineaI = PintArr + 30
		ImprimirCdPagos(Informe, PFuente, PTamano, PLineaI)
		PLineaI = PintArr + 30
		ImprimirCdFacturacion(Informe, PFuente, PTamano, PLineaI)
		If PLineaF > PintArr Then
			PintArr = PLineaF
		End If
		ImprimirCdTarifas(Informe, PFuente, PTamano)
		ImprimirCdConsecutivo(Informe, PFuente, PTamano)
		ImprimirCdDocEstacion(Informe, PFuente, PTamano)
		If Forma.ChkFiltro1.Checked Then
			PLineaI = PintArr + 60
			ImprimirCdDocumentos(Informe, PFuente, PTamano, PLineaI)
			PLineaI = PintArr
			ImprimirCdDocPagos(Informe, PFuente, PTamano, PLineaI)
		End If




		Informe.CrearTotal("Total", 5, Informe.ACampos)
		Informe.MostrarInformeScript()
	End Sub
	Private Sub ImprimirCdDocumentos(ByRef Informe As Cl_Informes, ByRef PFuente As String, ByRef PTamano As Double, Pinicia As Integer)

		Dim StrSql As String
		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Dim Transaccion As String
		Dim Documento As Long
		Dim Tercero As String
		Dim Nombre As String
		Dim Estacion As String
		Dim SubTotal As Double
		Dim Descuento As Double
		Dim Iva As Double
		Dim Total As Double
		Dim PbolNegrilla As Boolean
		Dim Pborde As Integer
		Dim TotalVal As Double
		Dim j As Integer
		Dim LineaIn As Integer
		Dim LineaFIn As Integer


		Dim VCampos(12) As Cl_VariablesGlobales.CamposInf

		'VCampos(1).Izquierda = 400
		'VCampos(1).Ancho = 150
		Informe.SetAnchoCampo(VCampos, 1, 30)
		Informe.SetAnchoCampo(VCampos, 2, 50)
		Informe.SetAnchoCampo(VCampos, 3, 80)
		Informe.SetAnchoCampo(VCampos, 4, 180)
		Informe.SetAnchoCampo(VCampos, 5, 360)
		Informe.SetAnchoCampo(VCampos, 6, 50)
		Informe.SetAnchoCampo(VCampos, 7, 50)
		Informe.SetAnchoCampo(VCampos, 8, 90)


		VCampos(10).Izquierda = 50
		VCampos(10).Ancho = 0
		Informe.SetAnchoCampo(VCampos, 11, 80)
		Informe.SetAnchoCampo(VCampos, 12, 80)

		PintArr = Pinicia
		ImprimirLinea(Informe, PFuente, PTamano, "DETALLE", VCampos(1).Izquierda, 800)
		StrSql = SqlCDDoc(Forma.GrupoReporte)
		Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)

		For j = 0 To Lector.Rows.Count - 1
			Try
				Transaccion = Lector.Rows(j)("Transaccion")
				Documento = Lector.Rows(j)("Documento")
				Tercero = Lector.Rows(j)("Tercero")
				Nombre = Lector.Rows(j)("Nombre")
				Try
					Estacion = Lector.Rows(j)("Estacion")
				Catch ex As Exception
					Estacion = ""
				End Try

				Try
					SubTotal = Lector.Rows(j)("Subtotal")
				Catch ex As Exception
					SubTotal = 0
				End Try

				Try
					Descuento = Lector.Rows(j)("Descuento")
				Catch ex As Exception
					Descuento = 0
				End Try

				Try
					Iva = Lector.Rows(j)("Iva")
				Catch ex As Exception
					Iva = 0
				End Try

				Try
					Total = Lector.Rows(j)("total")
				Catch ex As Exception
					Total = 0
				End Try
				TotalVal += Total
				PbolNegrilla = True
				Informe.LlenarArr(VCampos(1), Transaccion, "TrD" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), Documento, "DocD" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(3), Tercero, "TerD" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(4), Nombre, "NomD" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(5), "", "E1D" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(6), "Estacion", "TEstD" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(7), Estacion, "EstD" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				IncLinea(1)
				LineaIn = PintArr
				PbolNegrilla = False
				Informe.LlenarArr(VCampos(11), "SUBTOTAL", "tStD" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(12), Format(SubTotal, "#,###"), "StD" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				IncLinea(1)

				Informe.LlenarArr(VCampos(11), "DESCUENTO", "tdESD" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(12), Format(Descuento, "#,###"), "DesD" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				IncLinea(1)

				Informe.LlenarArr(VCampos(11), "IVA", "tIvaD" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(12), Format(Iva, "#,###"), "IvaD" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				IncLinea(1)

				Informe.LlenarArr(VCampos(11), "VALOR TOTAL", "tTotalD" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(12), Format(Total, "#,###"), "TotalD" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				IncLinea(2)
				LineaFIn = PintArr
				ImprimirCdProd(Informe, PFuente, PTamano, Transaccion, Documento, LineaIn, LineaFIn)
				LineaIn = PintArr
				LineaFIn = PintArr
				ImprimirCdFPago(Informe, PFuente, PTamano, Transaccion, Documento, LineaIn, LineaFIn)
				IncLinea(1)
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j
		IncLinea(1)
		PbolNegrilla = True
		'Informe.LlenarArr(VCampos(32), "TOTAL", "TOTX", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(34), Format(TotalVal, "#,###"), "Campo2uX", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


	End Sub
	Private Sub ImprimirCdDocPagos(ByRef Informe As Cl_Informes, ByRef PFuente As String, ByRef PTamano As Double, Pinicia As Integer)

		Dim StrSql As String
		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Dim Transaccion As String
		Dim Documento As Long
		Dim Tercero As String
		Dim Nombre As String
		Dim Estacion As String
		Dim FPago As String
		Dim Banco As String
		Dim Valor As Double
		Dim Total As Double
		Dim PbolNegrilla As Boolean
		Dim Pborde As Integer
		Dim TotalVal As Double
		Dim j As Integer
		Dim LineaIn As Integer
		Dim LineaFIn As Integer
		Dim mostrarEnc As Boolean
		Dim Pago As Double


		Dim VCampos(12) As Cl_VariablesGlobales.CamposInf

		'VCampos(1).Izquierda = 400
		'VCampos(1).Ancho = 150
		Informe.SetAnchoCampo(VCampos, 1, 30)
		Informe.SetAnchoCampo(VCampos, 2, 50)
		Informe.SetAnchoCampo(VCampos, 3, 80)
		Informe.SetAnchoCampo(VCampos, 4, 180)
		Informe.SetAnchoCampo(VCampos, 5, 360)
		Informe.SetAnchoCampo(VCampos, 6, 50)
		Informe.SetAnchoCampo(VCampos, 7, 50)
		Informe.SetAnchoCampo(VCampos, 8, 90)


		VCampos(10).Izquierda = 50
		VCampos(10).Ancho = 0
		Informe.SetAnchoCampo(VCampos, 11, 80)
		Informe.SetAnchoCampo(VCampos, 12, 80)

		PintArr = Pinicia
		StrSql = SqlConsignaciones()
		Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
		For j = 0 To Lector.Rows.Count - 1
			Try
				mostrarEnc = True
				Transaccion = Lector.Rows(j)("Transaccion")
				Documento = Lector.Rows(j)("Documento")
				Tercero = Lector.Rows(j)("Tercero")
				Nombre = Lector.Rows(j)("Nombre")
				TotalVal = 0
				Try
					Estacion = Lector.Rows(j)("Estacion")
				Catch ex As Exception
					Estacion = ""
				End Try

				Try
					FPago = Lector.Rows(j)("FPago")
				Catch ex As Exception
					FPago = ""
				End Try

				Try
					Banco = Lector.Rows(j)("Banco")
				Catch ex As Exception
					Banco = ""
				End Try

				Try
					Valor = Lector.Rows(j)("valor")
				Catch ex As Exception
					Valor = 0
				End Try

				Try
					Total = Lector.Rows(j)("valor")
				Catch ex As Exception
					Total = 0
				End Try

				Try
					Pago = Lector.Rows(j)("pago")
				Catch ex As Exception
					Pago = 0
				End Try

				If j > 0 Then
					If Transaccion = Lector.Rows(j - 1)("Transaccion") And Documento = Lector.Rows(j - 1)("Documento") Then
						mostrarEnc = False
					End If
				End If


				PbolNegrilla = True
				If mostrarEnc = True Then
					Informe.LlenarArr(VCampos(1), Transaccion, "TrF" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Informe.LlenarArr(VCampos(2), Documento, "DocF" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Informe.LlenarArr(VCampos(3), Tercero, "TerF" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Informe.LlenarArr(VCampos(4), Nombre, "NomF" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Informe.LlenarArr(VCampos(5), "Total: " & Format(Pago, "#,###"), "E1F" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Informe.LlenarArr(VCampos(6), "Estacion", "TEstF" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Informe.LlenarArr(VCampos(7), Estacion, "EstF" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					IncLinea(1)
				End If

				LineaIn = PintArr
				PbolNegrilla = False
				Informe.LlenarArr(VCampos(11), "F.PAGO", "tStF" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(12), FPago, "StF" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				IncLinea(1)

				Informe.LlenarArr(VCampos(11), "BANCO", "tdESF" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(12), Banco, "DesF" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				IncLinea(1)

				Informe.LlenarArr(VCampos(11), "VALOR", "tIvaF" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(12), Format(Valor, "#,###"), "IvaF" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				IncLinea(1)
				LineaFIn = PintArr
				If mostrarEnc = True Then
					ImprimirCdDetallePago(Informe, PFuente, PTamano, Transaccion, Documento, LineaIn, LineaFIn)
				End If

				IncLinea(1)
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j
		IncLinea(1)
		PbolNegrilla = True


	End Sub
	Private Sub ImprimirCdIngresos(ByRef Informe As Cl_Informes, ByRef PFuente As String, ByRef PTamano As Double)

		Dim StrSql As String
		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Dim Efectivo As Double
		Dim Cheque As Double
		Dim Tarjeta As Double
		Dim Transfer As Double
		Dim TEfectivo As Double
		Dim TCheque As Double
		Dim TTarjeta As Double
		Dim TTransfer As Double
		Dim PbolNegrilla As Boolean
		Dim Pborde As Integer
		Dim TotalVal As Double
		Dim j As Integer
		Dim VCampos(6) As Cl_VariablesGlobales.CamposInf
		Informe.SetAnchoCampo(VCampos, 1, 80)
		Informe.SetAnchoCampo(VCampos, 2, 100)
		Informe.SetAnchoCampo(VCampos, 3, 100)
		Informe.SetAnchoCampo(VCampos, 4, 100)
		Informe.SetAnchoCampo(VCampos, 5, 100)
		Informe.SetAnchoCampo(VCampos, 6, 110)
		PintArr = 0
		ImprimirLinea(Informe, PFuente, PTamano, "ENTRADA DE DINERO", VCampos(1).Izquierda, 590)

		'Ingresos

		'Dim TotalCan As Double
		Dim Cambio As Double
		Dim StrSqlT As String
		Dim StrSqlP As String
		TotalVal = 0
		PbolNegrilla = False
		Cambio = SqlComprobanteDiarioCambio(Forma.GrupoReporte)
		StrSqlT = SqlCierreDiarioPagos(Forma.GrupoReporte) & vbCrLf
		StrSqlT += "Union all" & vbCrLf
		StrSqlT += SqlCierreDiarioNoPagos(Forma.GrupoReporte) & vbCrLf

		StrSql = "Select Sum(Efectivo)as Efectivo" & vbCrLf
		StrSql += ", Sum(Cheque) as Cheque" & vbCrLf
		StrSql += ", Sum(Tarjeta) as Tarjeta" & vbCrLf
		StrSql += ", Sum(Transferencia) as Transferencia" & vbCrLf

		StrSql += "from (" & vbCrLf
		StrSql += StrSqlT & vbCrLf
		StrSql += ")" & vbCrLf

		StrSql += "Total" & vbCrLf
		StrSql += "Union all" & vbCrLf
		StrSqlP = SqlComprobantePagos(Forma.GrupoReporte) & vbCrLf
		StrSql += "Select Sum(Efectivo)as Efectivo" & vbCrLf
		StrSql += ", Sum(Cheque) as Cheque" & vbCrLf
		StrSql += ", Sum(Tarjeta) as Tarjeta" & vbCrLf
		StrSql += ", Sum(Transferencia) as Transferencia" & vbCrLf

		StrSql += "from (" & vbCrLf
		StrSql += StrSqlP & vbCrLf
		StrSql += ")" & vbCrLf

		StrSql += "Total" & vbCrLf
		Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
		Informe.LlenarArr(VCampos(1), "CONCEPTO", "PAGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "EFECTIVO", "TR1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "CHEQUE", "CHEQUE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "TARJETAS", "TARJETAS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "TRANFERENCIA", "TRANFERENCIA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "", "Espacio1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		For j = 0 To Lector.Rows.Count - 1
			Try
				PintArr = PintArr + 15
				Try
					Efectivo = Lector.Rows(j)("Efectivo")
				Catch ex As Exception
					Efectivo = 0
				End Try
				TEfectivo += Efectivo
				Try
					Cheque = Lector.Rows(j)("Cheque")
				Catch ex As Exception
					Cheque = 0
				End Try
				TCheque += Cheque
				Try
					Tarjeta = Lector.Rows(j)("Tarjeta")
				Catch ex As Exception
					Tarjeta = 0
				End Try
				TTarjeta += Tarjeta
				Try
					Transfer = Lector.Rows(j)("Transferencia")
				Catch ex As Exception
					Transfer = 0
				End Try
				TTransfer += Transfer
				If j = 0 Then
					Informe.LlenarArr(VCampos(1), "FACTURAS", "CampDo" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Informe.LlenarArr(VCampos(2), Format(Efectivo, "#,##0"), "Cam1po" & j, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
					Informe.LlenarArr(VCampos(3), Format(Cheque, "#,##0"), "Cam2po" & j, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
					Informe.LlenarArr(VCampos(4), Format(Tarjeta, "#,##0"), "Cam3po" & j, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
					Informe.LlenarArr(VCampos(5), Format(Transfer, "#,##0"), "Cam4po" & j, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Else
					IncLinea(1)
					Informe.LlenarArr(VCampos(1), "PAGOS", "pagoef1" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
					Informe.LlenarArr(VCampos(2), Format(Efectivo, "#,##0"), "Pago1" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
					Informe.LlenarArr(VCampos(3), Format(Cheque, "#,##0"), "Pago2" & j, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
					Informe.LlenarArr(VCampos(4), Format(Tarjeta, "#,##0"), "Pago3" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
					Informe.LlenarArr(VCampos(5), Format(Transfer, "#,##0"), "Pago4" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				End If


			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j
		PintArr = PintArr + 30
		PbolNegrilla = True
		TEntrada = TEfectivo + TCheque
		Informe.LlenarArr(VCampos(1), "TOTAL", "TOTALE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), Format(TEfectivo, "#,##0"), "Campoc2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), Format(TCheque, "#,##0"), "Campou2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), Format(TTarjeta, "#,##0"), "Campoc3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), Format(TTransfer, "#,##0"), "Campou4", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




	End Sub
	Private Sub ImprimirCdFacturacion(ByRef Informe As Cl_Informes, ByRef PFuente As String, ByRef PTamano As Double, ByVal PInicia As Integer)

		Dim PbolNegrilla As Boolean
		Dim Pborde As Integer
		Dim TotalVal As Double
		Dim j As Integer
		Dim VCampos(14) As Cl_VariablesGlobales.CamposInf

		VCampos(1).Izquierda = 0
		VCampos(1).Ancho = 200
		Informe.SetAnchoCampo(VCampos, 2, 100)
		TotalVal = 0

		PbolNegrilla = False
		PintArr = PInicia
		ImprimirLinea(Informe, PFuente, PTamano, "CUADRE", VCampos(1).Izquierda, 300)

		Informe.LlenarArr(VCampos(1), "CONCEPTO", "pos", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "VALOR", "cred", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(4), "DEVOL", "dev", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		IncLinea(1)

		Try

			TotalVal += TEntrada + (TSalida * -1)

			Informe.LlenarArr(VCampos(1), "ENTRADA", "pagoef" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(2), Format(TEntrada, "#,##0"), "pagoe1" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			IncLinea(1)
			Informe.LlenarArr(VCampos(1), "SALIDA", "conf" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(2), Format((TSalida * -1), "#,##0"), "cons1" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			IncLinea(1)

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

		IncLinea(1)
		PbolNegrilla = True
		Informe.LlenarArr(VCampos(1), "TOTAL", "1T", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), Format(TotalVal, "#,###"), "total5", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

	End Sub
	Private Sub ImprimirCdTarifas(ByRef Informe As Cl_Informes, ByRef PFuente As String, ByRef PTamano As Double)

		Dim StrSql As String
		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Dim PbolNegrilla As Boolean
		Dim Pborde As Integer
		Dim TotalVal As Double
		Dim j As Integer
		Dim VCampos(14) As Cl_VariablesGlobales.CamposInf

		'VCampos(1).Izquierda = 400
		'VCampos(1).Ancho = 150
		Informe.SetAnchoCampo(VCampos, 1, 50)
		Informe.SetAnchoCampo(VCampos, 2, 150)
		Informe.SetAnchoCampo(VCampos, 3, 100)
		Informe.SetAnchoCampo(VCampos, 4, 100)
		Informe.SetAnchoCampo(VCampos, 5, 100)
		Informe.SetAnchoCampo(VCampos, 6, 100)
		Informe.SetAnchoCampo(VCampos, 7, 100)
		Informe.SetAnchoCampo(VCampos, 8, 90)


		VCampos(10).Izquierda = 50
		VCampos(10).Ancho = 0
		Informe.SetAnchoCampo(VCampos, 11, 80)
		Informe.SetAnchoCampo(VCampos, 12, 80)
		Informe.SetAnchoCampo(VCampos, 13, 80)
		Informe.SetAnchoCampo(VCampos, 14, 80)

		Dim cod As String
		Dim des As String
		Dim iva As Double
		Dim val As Double
		Dim total As Double
		TotalVal = 0
		StrSql = SqlDocExentos()
		PbolNegrilla = False
		IncLinea(2)
		ImprimirLinea(Informe, PFuente, PTamano, "TARIFAS DE IVA", VCampos(1).Izquierda, 500)
		Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
		Informe.LlenarArr(VCampos(1), "COD", "cod11", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", "camp", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "IVA", "iva", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "BASE", "val", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(5), "IMP", "imp", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "TOTAL", "tot1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		For j = 0 To Lector.Rows.Count - 1
			Try
				PintArr = PintArr + 15
				cod = Lector.Rows(j)("Codigo")
				des = Lector.Rows(j)("Descripcion")
				iva = Lector.Rows(j)("Iva")
				val = Lector.Rows(j)("Valor")
				'imp1 = Lector.Rows(j)("Impuesto1")
				total = Lector.Rows(j)("Total")
				TotalVal += total
				Informe.LlenarArr(VCampos(1), cod, "cod" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), des, "des" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(3), Format(iva, "#,##0"), "iva1" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(4), Format(val, "#,##0"), "val1" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				'Informe.LlenarArr(VCampos(5), imp1, "imp1" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(5), Format(total, "#,##0"), "tot21" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				IncLinea(1)
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j
		IncLinea(1)
		PbolNegrilla = True
		Informe.LlenarArr(VCampos(4), "TOTAL", "T1T", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), Format(TotalVal, "#,##0"), "total3", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

	End Sub
	Private Sub ImprimirCdConsecutivo(ByRef Informe As Cl_Informes, ByRef PFuente As String, ByRef PTamano As Double)

		Dim StrSql As String
		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Dim PbolNegrilla As Boolean
		Dim Pborde As Integer
		Dim j As Integer
		Dim VCampos(14) As Cl_VariablesGlobales.CamposInf

		'VCampos(1).Izquierda = 400
		'VCampos(1).Ancho = 150
		Informe.SetAnchoCampo(VCampos, 1, 50)
		Informe.SetAnchoCampo(VCampos, 2, 150)
		Informe.SetAnchoCampo(VCampos, 3, 100)
		Informe.SetAnchoCampo(VCampos, 4, 100)
		Informe.SetAnchoCampo(VCampos, 5, 100)
		Informe.SetAnchoCampo(VCampos, 6, 100)
		Informe.SetAnchoCampo(VCampos, 7, 100)
		Informe.SetAnchoCampo(VCampos, 8, 90)


		VCampos(10).Izquierda = 50
		VCampos(10).Ancho = 0
		Informe.SetAnchoCampo(VCampos, 11, 80)
		Informe.SetAnchoCampo(VCampos, 12, 80)
		Informe.SetAnchoCampo(VCampos, 13, 80)
		Informe.SetAnchoCampo(VCampos, 14, 80)
		IncLinea(2)
		ImprimirLinea(Informe, PFuente, PTamano, "NUMERACION DE DOCUMENTOS", VCampos(1).Izquierda, 600)

		'Numero de Documento

		Dim Cmd1 As New Cl_EjecutarSQL(1)
		Dim Lector1 As New DataTable
		Dim Codigo1 As String
		Dim Descripcion1 As String
		Dim Cantidad As String
		Dim Inicio As Double
		Dim Final As Integer
		Dim TotalVal1 As Double
		Dim TotalCan1 As Double
		Dim Anul As Double

		StrSql = SqlNumeracionDoc()
		PbolNegrilla = False
		Lector1 = Cmd1.SelectSqlDataSet(StrSql, "TB1").Tables(0)
		Informe.LlenarArr(VCampos(1), "TR", "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", "CANT", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "INICIAL", "Ini", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "FINAL", "FINAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "#.Doc", "num", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "#.ANUL", "DIFER", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		For j = 0 To Lector1.Rows.Count - 1
			Try


				PintArr = PintArr + 15
				Codigo1 = Lector1.Rows(j)("Codigo")
				Descripcion1 = Lector1.Rows(j)("Descripcion")
				Cantidad = Lector1.Rows(j)("Cantidad")
				Inicio = Lector1.Rows(j)("Inicial")
				Final = Lector1.Rows(j)("Final")
				Anul = Lector1.Rows(j)("Diferencia")
				TotalVal1 += Anul
				TotalCan1 += Cantidad
				Informe.LlenarArr(VCampos(1), Codigo1, "CampoC1" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), Descripcion1, "CampoD1" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(3), Inicio, "Camp3o" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(4), Final, "Camp2o" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(5), Cantidad, "Ca" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(6), Anul, "Camp4o" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j
		PintArr = PintArr + 30
		PbolNegrilla = True
		Informe.LlenarArr(VCampos(4), "TOTAL", "TOTAL", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), Format(TotalVal1, "#,###"), "Campo", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), Format(TotalCan1, "#,###"), "C1", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


	End Sub
	Private Sub ImprimirCdDocEstacion(ByRef Informe As Cl_Informes, ByRef PFuente As String, ByRef PTamano As Double)

		Dim StrSql As String
		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Dim PbolNegrilla As Boolean
		Dim Pborde As Integer
		Dim j As Integer
		Dim VCampos(14) As Cl_VariablesGlobales.CamposInf

		'VCampos(1).Izquierda = 400
		'VCampos(1).Ancho = 150
		Informe.SetAnchoCampo(VCampos, 1, 100)
		Informe.SetAnchoCampo(VCampos, 2, 150)
		Informe.SetAnchoCampo(VCampos, 3, 150)
		Informe.SetAnchoCampo(VCampos, 4, 100)
		Informe.SetAnchoCampo(VCampos, 5, 360)
		Informe.SetAnchoCampo(VCampos, 6, 50)
		Informe.SetAnchoCampo(VCampos, 7, 50)
		Informe.SetAnchoCampo(VCampos, 8, 90)


		VCampos(10).Izquierda = 50
		VCampos(10).Ancho = 0
		Informe.SetAnchoCampo(VCampos, 11, 80)
		Informe.SetAnchoCampo(VCampos, 12, 80)
		Informe.SetAnchoCampo(VCampos, 13, 80)
		Informe.SetAnchoCampo(VCampos, 14, 80)



		'Numero de Documento
		IncLinea(2)

		Dim Cmd1 As New Cl_EjecutarSQL(1)
		Dim Lector1 As New DataTable
		Dim TotalVal1 As Double
		Dim TotalCan1 As Double


		ImprimirLinea(Informe, PFuente, PTamano, "DOCUMENTOS POR ESTACION", VCampos(1).Izquierda, 400)



		Dim Maquina As String
		Dim doc As Double
		Dim anul1 As Double
		TotalVal1 = 0
		TotalCan1 = 0
		StrSql = SqlDocXEstacion()
		PbolNegrilla = False
		Lector1 = Cmd1.SelectSqlDataSet(StrSql, "TB1").Tables(0)
		Informe.LlenarArr(VCampos(1), "ESTACION", "Maquina", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DOCUMENTOS", "tran", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "DOC. ANULADOS", "anul", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		For j = 0 To Lector1.Rows.Count - 1
			Try
				PintArr = PintArr + 15
				Try
					Maquina = Lector1.Rows(j)("Maquina")
				Catch ex As Exception
					Maquina = ""
				End Try
				doc = Lector1.Rows(j)("documentos")
				anul1 = Lector1.Rows(j)("anulado")
				TotalVal1 += doc
				TotalCan1 += anul1
				Informe.LlenarArr(VCampos(1), Maquina, "maqui" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), doc, "docu" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(3), anul1, "anul1" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j
		PintArr = PintArr + 30
		PbolNegrilla = True
		Informe.LlenarArr(VCampos(1), "TOTAL", "TT", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), Format(TotalVal1, "#,##0"), "total1", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), Format(TotalCan1, "#,##0"), "total2", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)





	End Sub

	Private Sub ImprimirLinea(ByRef Informe As Cl_Informes, ByRef PFuente As String, ByRef PTamano As Double, PTexto As String, PIzquierda As Integer, Pancho As Integer)

		Dim VCampos(1) As Cl_VariablesGlobales.CamposInf
		VCampos(1).Izquierda = PIzquierda
		VCampos(1).Ancho = Pancho

		'Informe.SetAnchoCampo(VCampos, 1, Pancho)

		Informe.LlenarArr(VCampos(1), PTexto, PTexto & PintArr, PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		IncLinea(1)
	End Sub
	Private Sub ImprimirCdProd(ByRef Informe As Cl_Informes, ByRef PFuente As String, ByRef PTamano As Double, Ptransaccion As String, PDocumento As Long, PLineaI As Integer, PLineaF As Integer)

		Dim StrSql As String
		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Dim Producto As String
		Dim Descripcion As String
		Dim PbolNegrilla As Boolean
		Dim Pborde As Integer
		Dim j As Integer

		Dim VCampos(2) As Cl_VariablesGlobales.CamposInf

		VCampos(1).Izquierda = 400
		VCampos(1).Ancho = 80
		Informe.SetAnchoCampo(VCampos, 2, 150)

		PintArr = PLineaI
		StrSql = SqlCDProd(Forma.GrupoReporte, Ptransaccion, PDocumento)
		Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)

		For j = 0 To Lector.Rows.Count - 1
			Try
				Producto = Lector.Rows(j)("Producto")
				Descripcion = Lector.Rows(j)("Descripcion")
				Informe.LlenarArr(VCampos(1), Producto, "PrP" & PLineaI + j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), Descripcion, "DesP" & PLineaI + j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				IncLinea(1)

			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j
		If PLineaF > PintArr Then
			PintArr = PLineaF
		End If


	End Sub

	Private Sub ImprimirCdFPago(ByRef Informe As Cl_Informes, ByRef PFuente As String, ByRef PTamano As Double, Ptransaccion As String, PDocumento As Long, PLineaI As Integer, PLineaF As Integer)

		Dim StrSql As String
		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Dim Descripcion As String
		Dim Valor As Double
		Dim PbolNegrilla As Boolean
		Dim Pborde As Integer
		Dim j As Integer

		Dim VCampos(4) As Cl_VariablesGlobales.CamposInf

		VCampos(1).Izquierda = 80
		VCampos(1).Ancho = 120
		Informe.SetAnchoCampo(VCampos, 2, 100)
		Informe.SetAnchoCampo(VCampos, 3, 80)
		Informe.SetAnchoCampo(VCampos, 4, 80)

		PintArr = PLineaI
		StrSql = SqlCDFPago(Forma.GrupoReporte, Ptransaccion, PDocumento)
		Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
		Informe.LlenarArr(VCampos(1), "FORMAS DE PAGO", "tfpfP" & PLineaI + j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		For j = 0 To Lector.Rows.Count - 1
			Try
				Descripcion = Lector.Rows(j)("Descripcion")
				Valor = Lector.Rows(j)("Valor")
				Informe.LlenarArr(VCampos(2), Descripcion, "DesFP" & PLineaI + j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(3), Format(Valor, "#,###"), "ValFP" & PLineaI + j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				PintArr = PintArr + 15

			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j
		If PLineaF > PintArr Then
			PintArr = PLineaF
		End If


	End Sub
	Private Sub IncLinea(PLineas As Integer)
		PintArr = PintArr + (15 * PLineas)
	End Sub
	Private Sub XImprimirCierreDiario(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String = ""
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()


		Dim VCampos(43) As Cl_VariablesGlobales.CamposInf

		VCampos(1).Izquierda = 400
		VCampos(1).Ancho = 150
		Informe.SetAnchoCampo(VCampos, 2, 80)
		Informe.SetAnchoCampo(VCampos, 3, 80)
		Informe.SetAnchoCampo(VCampos, 4, 80)
		Informe.SetAnchoCampo(VCampos, 5, 80)
		Informe.SetAnchoCampo(VCampos, 6, 80)
		Informe.SetAnchoCampo(VCampos, 7, 80)
		Informe.SetAnchoCampo(VCampos, 8, 90)

		Informe.SetAnchoCampo(VCampos, 11, 40)
		Informe.SetAnchoCampo(VCampos, 12, 80)
		Informe.SetAnchoCampo(VCampos, 13, 90)
		Informe.SetAnchoCampo(VCampos, 14, 270)

		Informe.SetAnchoCampo(VCampos, 15, 10)
		Informe.SetAnchoCampo(VCampos, 16, 10)

		Informe.SetAnchoCampo(VCampos, 31, 70)
		Informe.SetAnchoCampo(VCampos, 32, 280)
		Informe.SetAnchoCampo(VCampos, 33, 60)
		Informe.SetAnchoCampo(VCampos, 34, 120)

		Informe.SetAnchoCampo(VCampos, 41, 70)
		Informe.SetAnchoCampo(VCampos, 42, 70)
		Informe.SetAnchoCampo(VCampos, 43, 660)

		StrSql = XSqlCierreDiario(Forma.GrupoReporte)

		PstrInforme = Forma.Informe.Titulo.Text
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			Case 1
				PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
			Case 2
				PstrCaracteristicas = "Fecha " & Forma.Intervalo.FechaI.EditValue
		End Select

		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)

		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		If PGrupoReporte.MuestraDetalle("Documento") Then
			Informe.LlenarArr(VCampos(11), "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(12), "DOCUMENTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(13), "TERCERO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(14), "", "Col1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(15), "", "Espacio1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(16), "", "Espacio2", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End If
		Informe.LlenarArr(VCampos(1), "Dscto", "Col2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "SubTotal", "Col3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "Iva", "Col4", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "Total", "Col5", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

		Dim i As Integer
		Dim j As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			xLlenarCamposGrupoCierreDiario(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j

		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(22), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		'Consignaciones
		PintArr = PintArr + 30

		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Dim Codigo As String
		Dim Descripcion As String
		Dim Cuenta As String
		Dim Valor As Double
		Dim PbolNegrilla As Boolean
		Dim Pborde As Integer
		Dim TotalVal As Double
		Dim Consig As Double

		StrSql = SqlConsignaciones()
		Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
		Informe.LlenarArr(VCampos(11), "DOC", "DOC", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(12), "SISTEMA", "SISTEMA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(13), "CUENTA", "CUENTA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(14), "", "Col1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(1), "CONSIG", "CONSIG", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "VALOR", "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		For j = 0 To Lector.Rows.Count - 1
			Try


				PintArr = PintArr + 15
				Codigo = Lector.Rows(j)("Tipo")
				Descripcion = Lector.Rows(j)("reg")
				Consig = Lector.Rows(j)("Consig")
				Try
					Cuenta = Lector.Rows(j)("Cuenta")
				Catch ex As Exception
					Cuenta = ""
				End Try

				Try
					Valor = Lector.Rows(j)("Valor")
				Catch ex As Exception
					Valor = 0
				End Try
				TotalVal += Valor
				Informe.LlenarArr(VCampos(11), Codigo, "CampoC" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(12), Descripcion, "CampoD" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(14), Cuenta, "Campo1" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(1), Consig, "Campo3" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), Format(Valor, "#,###"), "Campo2" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j
		PintArr = PintArr + 30
		PbolNegrilla = True
		Informe.LlenarArr(VCampos(32), "TOTAL", "TOT", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(34), Format(TotalVal, "#,###"), "Campo2u", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		'Ingresos
		PintArr = PintArr + 30

		Dim TotalCan As Double
		Dim Cambio As Double
		Dim StrSqlT As String
		Dim Cant As Double
		TotalVal = 0
		PbolNegrilla = False
		Cambio = SqlComprobanteDiarioCambio(Forma.GrupoReporte)
		StrSqlT = SqlCierreDiarioPagos(Forma.GrupoReporte) & vbCrLf
		StrSqlT += "Union all" & vbCrLf
		StrSqlT += SqlCierreDiarioNoPagos(Forma.GrupoReporte) & vbCrLf

		StrSql = "Select Fp" & vbCrLf
		StrSql += ", Descripcion" & vbCrLf
		StrSql += ", Sum(Cantidad)as Cantidad" & vbCrLf
		StrSql += ", Sum(Valor) as Valor" & vbCrLf

		StrSql += "from (" & vbCrLf
		StrSql += StrSqlT & vbCrLf
		StrSql += ")" & vbCrLf

		StrSql += "Total" & vbCrLf
		StrSql += "Group by Fp" & vbCrLf
		StrSql += ", Descripcion" & vbCrLf

		Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
		Informe.LlenarArr(VCampos(11), "COD", "CODI", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(12), "DOCUMENTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(13), "F.PAGO", "PAGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(33), "", "C", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(32), "# TR.", "TR1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(34), "VALOR", "VALRO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		For j = 0 To Lector.Rows.Count - 1
			Try
				PintArr = PintArr + 15
				Codigo = Lector.Rows(j)("Fp")
				Descripcion = Lector.Rows(j)("Descripcion")
				Cant = Lector.Rows(j)("Cantidad")
				Try
					Valor = Lector.Rows(j)("Valor")
				Catch ex As Exception
					Valor = 0
				End Try

				If Codigo = 1 Then
					Valor = Valor - Cambio
				End If
				TotalVal = TotalVal + Valor
				TotalCan = TotalCan + Cant
				Informe.LlenarArr(VCampos(11), Codigo, "CampCo" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(13), Descripcion, "CampDo" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(32), Cant, "Cam1po" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(34), Valor, "Cam2po" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j
		PintArr = PintArr + 30
		PbolNegrilla = True
		Informe.LlenarArr(VCampos(32), "TOTAL", "TOTALE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(34), Format(TotalVal, "#,###"), "Campou2", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		'Total facturación
		PintArr = PintArr + 30
		Dim Pos As Double
		Dim cred As Double
		Dim dev As Double
		TotalVal = 0
		StrSql = SqlTotalDocEfectivo()
		PbolNegrilla = False
		Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
		Informe.LlenarArr(VCampos(2), "POS", "pos", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "CREDITO", "cred", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "DEVOL", "dev", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		For j = 0 To Lector.Rows.Count - 1
			Try
				PintArr = PintArr + 15
				Pos = Lector.Rows(j)("pos")
				cred = Lector.Rows(j)("credito")
				dev = "-" & Lector.Rows(j)("devolucion")
				TotalVal += Pos + cred + dev
				Informe.LlenarArr(VCampos(2), Pos, "pos1" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(3), cred, "cred1" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(4), dev, "dev1" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j
		PintArr = PintArr + 30
		PbolNegrilla = True
		Informe.LlenarArr(VCampos(2), "TOTAL", "1T", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), Format(TotalVal, "#,###"), "total5", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)





		'Valores Gravados y Exentos
		PintArr = PintArr + 30
		Dim cod As String
		Dim des As String
		Dim iva As Double
		Dim val As Double
		Dim imp1 As Double
		Dim total As Double
		TotalVal = 0
		StrSql = SqlDocExentos()
		PbolNegrilla = False
		Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
		Informe.LlenarArr(VCampos(11), "COD", "cod11", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(12), "", "camp", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(13), "IVA", "iva", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(14), "VALOR", "val", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(1), "IMP", "imp", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "TOTAL", "tot1", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		For j = 0 To Lector.Rows.Count - 1
			Try
				PintArr = PintArr + 15
				cod = Lector.Rows(j)("Codigo")
				des = Lector.Rows(j)("Descripcion")
				iva = Lector.Rows(j)("Iva")
				val = Lector.Rows(j)("Valor")
				imp1 = Lector.Rows(j)("Impuesto1")
				total = Lector.Rows(j)("Total")
				TotalVal += total
				Informe.LlenarArr(VCampos(11), cod, "cod" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(12), des, "des" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(13), iva, "iva1" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(14), val, "val1" & j, PintArr, PintAlto, 0, 1, 2, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(1), imp1, "imp1" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), total, "tot1" & j, PintArr, PintAlto, 0, 1, 2, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j
		PintArr = PintArr + 30
		PbolNegrilla = True
		Informe.LlenarArr(VCampos(1), "TOTAL", "T1T", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), Format(TotalVal, "#,###"), "total3", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



		'Numero de Documento
		PintArr = PintArr + 30

		Dim Cmd1 As New Cl_EjecutarSQL(1)
		Dim Lector1 As New DataTable
		Dim Codigo1 As String
		Dim Descripcion1 As String
		Dim Cantidad As String
		Dim Inicio As Double
		Dim Final As Integer
		Dim TotalVal1 As Double
		Dim TotalCan1 As Double
		Dim Anul As Double

		StrSql = SqlNumeracionDoc()
		PbolNegrilla = False
		Lector1 = Cmd1.SelectSqlDataSet(StrSql, "TB1").Tables(0)
		Informe.LlenarArr(VCampos(11), "TR", "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(12), "", "CANT", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(13), "DOCUMENTO", "DOCUM", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(14), "", "Col", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(1), "INICIAL", "Ini", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "FINAL", "FINAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "#.Doc", "num", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "#.ANUL", "DIFER", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		For j = 0 To Lector1.Rows.Count - 1
			Try


				PintArr = PintArr + 15
				Codigo1 = Lector1.Rows(j)("Codigo")
				Descripcion1 = Lector1.Rows(j)("Descripcion")
				Cantidad = Lector1.Rows(j)("Cantidad")
				Inicio = Lector1.Rows(j)("Inicial")
				Final = Lector1.Rows(j)("Final")
				Anul = Lector1.Rows(j)("Diferencia")
				TotalVal1 += Anul
				TotalCan1 += Cantidad
				Informe.LlenarArr(VCampos(11), Codigo1, "CampoC1" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(12), "", "Camp1o" & j, PintArr, PintAlto, 0, 1, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(14), Descripcion1, "CampoD1" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(1), Inicio, "Camp3o" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), Final, "Camp2o" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(3), Cantidad, "Ca" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(4), Anul, "Camp4o" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j
		PintArr = PintArr + 30
		PbolNegrilla = True
		Informe.LlenarArr(VCampos(32), "TOTAL", "TOTAL", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), Format(TotalVal1, "#,###"), "Campo", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), Format(TotalCan1, "#,###"), "C1", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		'Cantidad de Documento por maquina
		PintArr = PintArr + 30


		Dim Maquina As String
		Dim doc As Double
		Dim anul1 As Double
		TotalVal1 = 0
		TotalCan1 = 0
		StrSql = SqlDocXEstacion()
		PbolNegrilla = False
		Lector1 = Cmd1.SelectSqlDataSet(StrSql, "TB1").Tables(0)
		Informe.LlenarArr(VCampos(12), "MAQUINA", "Maquina", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(13), "#.Doc", "tran", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(14), "#.ANUL", "anul", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		For j = 0 To Lector1.Rows.Count - 1
			Try
				PintArr = PintArr + 15
				Try
					Maquina = Lector1.Rows(j)("Maquina")
				Catch ex As Exception
					Maquina = ""
				End Try
				doc = Lector1.Rows(j)("documentos")
				anul1 = Lector1.Rows(j)("anulado")
				TotalVal1 += doc
				TotalCan1 += anul1
				Informe.LlenarArr(VCampos(12), Maquina, "maqui" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(13), doc, "docu" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(14), anul1, "anul1" & j, PintArr, PintAlto, 0, 1, 2, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j
		PintArr = PintArr + 30
		PbolNegrilla = True
		Informe.LlenarArr(VCampos(12), "TOTAL", "TT", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(13), Format(TotalVal1, "#,###"), "total1", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(14), Format(TotalCan1, "#,###"), "total2", PintArr, PintAlto, 0, 1, 2, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Informe.CrearTotal("Total", 5, Informe.ACampos)
		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlCDDoc(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicion += " And TblTransacciones.IntFactura=1" & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select

		StrCondicion += " And TblDocumentos.IntTransaccion <> '0' " & vbCrLf

		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf

		RelTransaccion.BolRelacion = True
		RelTercero.BolRelacion = True


		Strsql = "SELECT TblDocumentos.IntEmpresa as Empresa" & vbCrLf
		Strsql += ",TblDocumentos.IntTransaccion as Transaccion" & vbCrLf
		Strsql += ",TblDocumentos.IntDocumento as Documento" & vbCrLf
		Strsql += ",TblTerceros.StrIdTercero as Tercero" & vbCrLf
		Strsql += ",TblTerceros.StrNombre as Nombre" & vbCrLf
		Strsql += ",case when TblEstacionesPos.StrDescripcion is null then 'sin estación' else TblEstacionesPos.StrDescripcion end as Estacion" & vbCrLf

		Strsql += ",Sum(TblDocumentos.IntSubTotal * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as SubTotal" & vbCrLf
		Strsql += ",sum(TblDocumentos.IntDDescuento * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as Descuento" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntIva * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as Iva" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntTotal * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as Total" & vbCrLf
		Strsql += "FROM TblDocumentos " & vbCrLf
		Strsql += "INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
		Strsql += "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
		Strsql += "LEFT JOIN TblEstacionesPos on TblEstacionesPos.StrIdEstacion=TblDocumentos.IntCaja" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY TblDocumentos.IntEmpresa"
		Strsql += ",TblDocumentos.IntTransaccion"
		Strsql += ",TblDocumentos.IntDocumento"

		Strsql += ",TblTerceros.StrIdTercero" & vbCrLf
		Strsql += ",TblTerceros.StrNombre" & vbCrLf
		Strsql += ",TblEstacionesPos.StrDescripcion" & vbCrLf
		Return Strsql
	End Function
	Public Function SqlCDProd(ByVal PGruponivel As GruposReporte, PTransaccion As String, PDocumento As Long) As String
		Dim Strsql As String
		Dim StrCondicion As String



		StrCondicion = " Where TblDetalleDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicion += " And TblDetalleDocumentos.IntTransaccion = '" & PTransaccion & "'" & vbCrLf
		StrCondicion += " And TblDetalleDocumentos.IntDocumento = " & PDocumento & vbCrLf


		Strsql = "SELECT TblProductos.StrIdProducto as Producto" & vbCrLf
		Strsql += ",TblProductos.StrDescripcion as Descripcion" & vbCrLf

		'Strsql += ",Sum(TblDocumentos.IntSubTotal * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as SubTotal" & vbCrLf
		Strsql += "FROM TblDetalleDocumentos " & vbCrLf
		Strsql += "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY TblDetalleDocumentos.IntEmpresa"
		Strsql += ",TblDetalleDocumentos.IntTransaccion"
		Strsql += ",TblDetalleDocumentos.IntDocumento"
		Strsql += ",TblProductos.StrIdProducto ,TblProductos.StrDescripcion" & vbCrLf
		Return Strsql
	End Function
	Public Function SqlCDFPago(ByVal PGruponivel As GruposReporte, PTransaccion As String, PDocumento As Long) As String
		Dim Strsql As String
		Dim StrCondicion As String



		StrCondicion = " Where TblDocumentosPago.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicion += " And TblDocumentosPago.IntTransaccion = '" & PTransaccion & "'" & vbCrLf
		StrCondicion += " And TblDocumentosPago.IntDocumento = " & PDocumento & vbCrLf


		Strsql = "SELECT Sum(TblDocumentosPago.IntValor) as Valor" & vbCrLf
		Strsql += ",case when TblFormasDePago.IntIdFormaPago is null then 0 else TblFormasDePago.IntIdFormaPago end as FormaPago" & vbCrLf
		Strsql += ",case when TblFormasDePago.StrDescripcion is null then 'sin pago' else TblFormasDePago.StrDescripcion end as Descripcion" & vbCrLf
		Strsql += "FROM TblDocumentosPago " & vbCrLf
		Strsql += "LEFT JOIN TblFormasDePago ON TblDocumentosPago.IntForPago = TblFormasDePago.IntIdFormaPago" & vbCrLf

		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY TblDocumentosPago.IntEmpresa"
		Strsql += ",TblDocumentosPago.IntTransaccion"
		Strsql += ",TblDocumentosPago.IntDocumento"
		Strsql += ",TblFormasDePago.IntIdFormaPago" & vbCrLf
		Strsql += ",TblFormasDePago.StrDescripcion" & vbCrLf
		Return Strsql
	End Function
	Public Function XSqlCierreDiario(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select

		StrCondicion += " And TblDocumentos.IntTransaccion <> '0' " & vbCrLf
		If Forma.ChkFiltro1.Checked Then
			StrCondicion += " And TblDocumentos.IntEstado = 2" & vbCrLf

		End If
		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf

		RelTransaccion.BolRelacion = True
		RelTercero.BolRelacion = True


		Strsql = "SELECT TblDocumentos.IntEmpresa as Empresa" & vbCrLf
		Strsql += ",TblDocumentos.IntTransaccion as Transaccion" & vbCrLf
		Strsql += ",TblDocumentos.IntDocumento as Transaccion" & vbCrLf
		Strsql += ",sum(TblDocumentos.IntDDescuento * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as Dscto" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntSubTotal * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as SubTotal" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntIva * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as Iva" & vbCrLf
		Strsql += ",Sum(TblDocumentos.IntTotal * TblTransacciones.IntOperacionDoc) / " & IntExpresado & " as Total" & vbCrLf
		Strsql += ",Count(TblDocumentos.IntDocumento) as Documentos" & vbCrLf
		Strsql += ", TblTerceros.StrNombre+ ' ' + TblProductos.StrIdProducto +'/'+ TblProductos.StrDescripcion  as StrCampo22" & vbCrLf
		Strsql += ",Sum(TblDocumentosPago.IntValor  * TblTransacciones.IntOperacionDoc)as Valor" & vbCrLf
		Strsql += ", TblDocumentosPago.IntForPago as StrCodigo3" & vbCrLf
		Strsql += ", TblFormasDePago.StrDescripcion as StrDescripcion3" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "FROM TblDocumentos " & vbCrLf
		Strsql += "INNER JOIN TblDetalleDocumentos ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa and TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion and TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
		Strsql += "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		Strsql += "LEFT JOIN TblDocumentosPago ON TblDocumentos.IntTransaccion = TblDocumentosPago.IntTransaccion And TblDocumentos.IntDocumento = TblDocumentosPago.IntDocumento" & vbCrLf
		'Strsql += "LEFT JOIN TblFormasDePago ON TblDocumentosPago.IntForPago = TblFormasDePago.IntIdFormaPago" & vbCrLf
		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY TblDocumentos.IntEmpresa, TblFormasDePago.StrDescripcion,TblDocumentosPago.IntForPago" & vbCrLf
		Strsql += ", TblTerceros.StrNombre,TblProductos.StrIdProducto ,TblProductos.StrDescripcion" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
		Return Strsql
	End Function
	Private Sub xLlenarCamposGrupoCierreDiario(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
			Case "Transaccion"
				Informe.LlenarArr(VCampos(42), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(43), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Case "Documento"
				Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(13), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(14), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(15), Campo(3), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(16), Campo(4), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Case "Caja"
				Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End Select

		Select Case StrCampo
			Case "FormaPago"
				Informe.LlenarArr(VCampos(13), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(14), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(4), "Valor", "Col5" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
			Case Else
				Informe.LlenarArr(VCampos(1), "Dscto", "Col2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(2), "SubTotal", "Col3" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(3), "Iva", "Col4" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(4), "Total", "Col5" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

		End Select

		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
	End Sub
	''' <summary>
	''' Obtiene los movimiento bancarios
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function SqlConsignaciones() As String
		Dim Strsql As String
		Dim StrCondicion As String = ""

		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " Where TblDocPagos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocPagos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

			Case 1, 2
				StrCondicion += " Where cast(left(TblDocPagos.DatFechaPago,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf

		End Select

		StrCondicion += validarcaja()

		Strsql = "SELECT TblDocPagos.IntEmpresa as Empresa" & vbCrLf
		Strsql += ",TblForPagos.IntTipoRecibo as Transaccion" & vbCrLf
		Strsql += ",TblForPagos.IntRecibo as Documento" & vbCrLf
		Strsql += ",TblTerceros.StrIdTercero as Tercero" & vbCrLf
		Strsql += ",TblTerceros.StrNombre as Nombre" & vbCrLf
		Strsql += ",TblEstacionesPos.StrDescripcion as Estacion" & vbCrLf
		Strsql += ",TblBancos.StrDescripcion as Banco" & vbCrLf
		Strsql += ",Case when TblForPagos.IntNaturaleza=2 then TblForPagos.IntValor* -1 else TblForPagos.IntValor end  as valor" & vbCrLf
		Strsql += ",TblFormasDepago.StrDescripcion as  FPago" & vbCrLf
		Strsql += ",TblDocPagos.IntPago as pago" & vbCrLf

		'Strsql = "SELECT TblBancos.StrDescripcion +' '+Case when TblBancos.IntTipoCuenta=1 then 'CORRIENTE'else 'AHORROS' end +' '+ TblBancos.StrNumCuenta as Cuenta" & vbCrLf
		'Strsql += ",TblForPagos.StrDocumento as Documento" & vbCrLf
		'Strsql += ",TblForPagos.IntTipoRecibo as tipoRecibo" & vbCrLf
		'Strsql += ",TblForPagos.IntRecibo as recibo" & vbCrLf
		'Strsql += ",TblForPagos.IntValor valor" & vbCrLf
		Strsql += "FROM TblForPagos " & vbCrLf
		Strsql += "INNER JOIN TblBancos on TblForPagos.StrBanco=TblBancos.StrIdBanco" & vbCrLf
		Strsql += "INNER JOIN TblFormasDepago on TblForPagos.IntForPago=TblFormasDepago.IntIdFormaPago" & vbCrLf
		Strsql += "INNER JOIN TblDocPagos on TblForPagos.IntEmpresa=TblDocPagos.IntEmpresa and TblForPagos.IntTipoRecibo=TblDocPagos.IntTipoRecibo and TblForPagos.IntRecibo=TblDocPagos.IntRecibo" & vbCrLf
		Strsql += "INNER JOIN TblTerceros ON TblDocPagos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
		Strsql += "LEFT JOIN TblEstacionesPos on TblEstacionesPos.StrIdEstacion=TblForPagos.StrCaja" & vbCrLf
		Strsql += " INNER JOIN TblTransacciones  on TblDocPagos.intempresa=TblTransacciones.IntEmpresa and TblDocPagos.IntTipoRecibo = TblTransacciones.IntIdTransaccion" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += " and  intcausacion=2" & vbCrLf

		Return Strsql
	End Function
	''' <summary>
	''' obtiene la cantidad de los documento creados 
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function SqlNumeracionDoc() As String
		Dim Strsql As String
		Dim StrCondicion As String

		QryDocs()

		StrCondicion = "Where QryDocs.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And QryDocs.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And QryDocs.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(QryDocs.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select
		StrCondicion += " AND QryDocs.IntTransaccion <> '0' " & vbCrLf
		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf

		Strsql = "SELECT QryDocs.intEmpresa" & vbCrLf
		Strsql += ",Max(QryDocs.IntDocumento) - Min(QryDocs.IntDocumento) + 1 as Cantidad " & vbCrLf
		Strsql += ",Min(QryDocs.IntDocumento) AS Inicial " & vbCrLf
		Strsql += ",Max(QryDocs.IntDocumento) AS Final" & vbCrLf
		Strsql += ",Max(QryDocs.IntDocumento) - Min(QryDocs.IntDocumento) +1  - Count(QryDocs.IntDocumento) AS  Diferencia" & vbCrLf
		Strsql += ",TblTransacciones.IntIdTransaccion  as Codigo" & vbCrLf
		Strsql += ",TblTransacciones.StrDescripcion  as Descripcion" & vbCrLf
		Strsql += "FROM QryDocs " & vbCrLf
		Strsql += "INNER JOIN TblDocumentos ON QryDocs.IntEmpresa = TblDocumentos.IntEmpresa and QryDocs.IntTransaccion = TblDocumentos.IntTransaccion and QryDocs.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
		Strsql += "INNER JOIN TblTransacciones ON QryDocs.IntEmpresa = TblTransacciones.IntEmpresa and QryDocs.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY QryDocs.IntTipo,QryDocs.IntEmpresa,TblTransacciones.IntIdTransaccion,TblTransacciones.StrDescripcion " & vbCrLf

		Return Strsql
	End Function
	''' <summary>
	''' Obtiene todos los documento que se crearon en la estación de trabajo
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function SqlDocXEstacion() As String
		Dim Strsql As String
		Dim StrCondicion As String

		StrCondicion = "Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select
		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf
		StrCondicion += " AND IntEstado in(2,0) " & vbCrLf

		Strsql = "SELECT TblEstacionesPos.StrDescripcion as Maquina" & vbCrLf
		Strsql += ",case when IntEstado=0 then count(IntDocumento) else 0 end as documentos" & vbCrLf
		Strsql += ",case when IntEstado=2 then count(IntDocumento) else 0 end as anulado " & vbCrLf
		Strsql += "FROM TblDocumentos " & vbCrLf
		Strsql += "INNER JOIN TblEstacionesPos on TblEstacionesPos.StrIdEstacion=TblDocumentos.IntCaja " & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY IntEstado,TblEstacionesPos.StrDescripcion" & vbCrLf

		Return Strsql
	End Function
	''' <summary>
	''' Obtiene los documento que tiene exoneración 
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function SqlDocExentos() As String
		Dim Strsql As String
		Dim StrCondicion As String

		StrCondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select
		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf

		Strsql = "SELECT TblIvas.IntIdIva  as Codigo,TblIvas.StrDescripcion  as Descripcion " & vbCrLf
		Strsql += ",Sum((TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento)  * TblTransacciones.IntOperacionDoc) AS Valor" & vbCrLf
		Strsql += ",Sum(TblDetalleDocumentos.IntValorIva  * TblTransacciones.IntOperacionDoc) AS Iva" & vbCrLf
		Strsql += ",Sum(TblDetalleDocumentos.IntVrImpuesto1  * TblTransacciones.IntOperacionDoc) AS Impuesto1" & vbCrLf
		Strsql += ",Sum((TblDetalleDocumentos.IntValorTotal -  TblDetalleDocumentos.IntValorDescuento + TblDetalleDocumentos.IntValorIva + TblDetalleDocumentos.IntVrImpuesto1)  * TblTransacciones.IntOperacionDoc) AS Total" & vbCrLf
		Strsql += "From TblDetalleDocumentos" & vbCrLf
		Strsql += "INNER JOIN TblProductos  ON TblDetalleDocumentos.StrProducto  = TblProductos.StrIdProducto " & vbCrLf
		Strsql += "INNER JOIN TblDocumentos ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa  and TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion  and  TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
		Strsql += "INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
		Strsql += "INNER JOIN TblIvas ON TblProductos.IntIva = TblIvas.IntIdIva" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "And TblDocumentos.IntTransaccion IN " & vbCrLf
		Strsql += "(Select IntIdTransaccion From TblTransacciones " & vbCrLf
		Strsql += "Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And  IntFactura = 1)" & vbCrLf
		Strsql += " GROUP BY TblDocumentos.IntEmpresa,TblIvas.IntIdIva,TblIvas.StrDescripcion" & vbCrLf

		Return Strsql

	End Function
	''' <summary>
	''' Obtiene el total de las facturas que fueron pagadas en efectivo
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function SqlTotalDocEfectivo() As String
		Dim Strsql As String
		Dim StrCondicion As String

		StrCondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicion += "And TblFormasdePago.IntFpGrupo=1 and TblTransacciones.intcausacion=1"
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select
		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf
		Strsql = "Select sum(TblDocumentosPago.IntValor) as DocEfectivo,0 as PagosEfectivo,0 as Consignaciones " & vbCrLf

		Strsql += "From TblDocumentosPago" & vbCrLf
		Strsql += "INNER join TblFormasdePago on TblDocumentosPago.IntForPago=TblFormasdePago.IntIdFormaPago" & vbCrLf
		Strsql += "INNER join TblDocumentos on TblDocumentosPago.IntEmpresa = TblDocumentos.intEmpresa and TblDocumentosPago.IntTransaccion = TblDocumentos.intTransaccion And TblDocumentosPago.IntDocumento = TblDocumentos.intDocumento" & vbCrLf
		Strsql += "INNER JOIN TblTransacciones ON TblDocumentosPago.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentosPago.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
		Strsql += StrCondicion & vbCrLf


		Return Strsql

	End Function
	''' <summary>
	''' Obtiene el total de los pagos en efectivo
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function SqlTotalPagosEfectivo() As String
		Dim Strsql As String
		Dim StrCondicion As String

		StrCondicion = " Where Tblforpagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicion += "And TblFormasdePago.IntFpGrupo=1 and TblTransacciones.intcausacion=2 and TblForPagos.IntNaturaleza=1 "
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And Tblforpagos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And Tblforpagos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(TblDocpagos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select
		StrCondicion += validarcaja() & vbCrLf
		Strsql = "select 0 as DocEfectivo,sum(TblForPagos.IntValor) as PagosEfectivo ,0 as Consignaciones" & vbCrLf

		Strsql += "From Tblforpagos" & vbCrLf
		Strsql += "INNER join TblFormasdePago on Tblforpagos.IntForPago=TblFormasdePago.IntIdFormaPago" & vbCrLf
		Strsql += "INNER JOIN TblDocPagos on TblForPagos.IntEmpresa=TblDocPagos.IntEmpresa and TblForPagos.IntTipoRecibo=TblDocPagos.IntTipoRecibo and TblForPagos.IntRecibo=TblDocPagos.IntRecibo" & vbCrLf
		Strsql += "INNER JOIN TblTransacciones ON Tblforpagos.IntEmpresa = TblTransacciones.IntEmpresa and Tblforpagos.IntTipoRecibo = TblTransacciones.IntIdTransaccion" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "group by TblForPagos.IntNaturaleza" & vbCrLf

		Return Strsql

	End Function

	''' <summary>
	''' Obtiene el total de los pagos que fueron Consignados
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function SqlTotalConsignaciones() As String
		Dim Strsql As String
		Dim StrCondicion As String

		StrCondicion = " Where Tblforpagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicion += "And TblFormasdePago.IntFpGrupo=9 and TblTransacciones.intcausacion=2"
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And Tblforpagos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And Tblforpagos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(TblDocpagos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select
		StrCondicion += validarcaja() & vbCrLf
		Strsql = "select 0 as DocEfectivo, 0 as PagosEfectivo ,sum(Tblforpagos.IntValor * -1) as Consignaciones" & vbCrLf

		Strsql += "From Tblforpagos" & vbCrLf
		Strsql += "INNER join TblFormasdePago on Tblforpagos.IntForPago=TblFormasdePago.IntIdFormaPago" & vbCrLf
		Strsql += "INNER JOIN TblDocPagos on TblForPagos.IntEmpresa=TblDocPagos.IntEmpresa and TblForPagos.IntTipoRecibo=TblDocPagos.IntTipoRecibo and TblForPagos.IntRecibo=TblDocPagos.IntRecibo" & vbCrLf
		Strsql += "INNER JOIN TblTransacciones ON Tblforpagos.IntEmpresa = TblTransacciones.IntEmpresa and Tblforpagos.IntTipoRecibo = TblTransacciones.IntIdTransaccion" & vbCrLf
		Strsql += StrCondicion & vbCrLf


		Return Strsql

	End Function

	Public Function validarcaja() As String
		Dim StrCondicion As String = ""
		Dim i As Integer = 0

		If Forma.GrupoReporte.Nivel1.CboNivel.Text = "Caja" Then
			StrCondicion += Cl_FuncionesBD.GetCondCombo(Forma.GrupoReporte.Nivel1.Combo, "TblForPagos.StrCaja")
		End If
		If Forma.GrupoReporte.Nivel2.CboNivel.Text = "Caja" Then
			StrCondicion += Cl_FuncionesBD.GetCondCombo(Forma.GrupoReporte.Nivel2.Combo, "TblForPagos.StrCaja")
		End If
		If Forma.GrupoReporte.Nivel3.CboNivel.Text = "Caja" Then
			StrCondicion += Cl_FuncionesBD.GetCondCombo(Forma.GrupoReporte.Nivel3.Combo, "TblForPagos.StrCaja")
		End If

		If Forma.GrupoReporte.Nivel1.CboNivel.Text = "Transaccion" Then
			StrCondicion += Cl_FuncionesBD.GetCondCombo(Forma.GrupoReporte.Nivel1.Combo, "TblDocPagos.IntTipoRecibo")
		End If


		If Forma.GrupoReporte.Nivel2.CboNivel.Text = "Transaccion" Then
			StrCondicion += Cl_FuncionesBD.GetCondCombo(Forma.GrupoReporte.Nivel2.Combo, "TblDocPagos.IntTipoRecibo")
		End If

		If Forma.GrupoReporte.Nivel4.CboNivel.Text = "Transaccion" Then
			StrCondicion += Cl_FuncionesBD.GetCondCombo(Forma.GrupoReporte.Nivel4.Combo, "TblDocPagos.IntTipoRecibo")
		End If

		Return StrCondicion
	End Function
	Private Sub ImprimirDocActivados(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String = ""
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()

		StrSql = SqlDocActivados(Forma.GrupoReporte)

		Dim VCampos(14) As Cl_VariablesGlobales.CamposInf

		Informe.SetAnchoCampo(VCampos, 1, 100)
		Informe.SetAnchoCampo(VCampos, 2, 300)
		Informe.SetAnchoCampo(VCampos, 3, 200)
		Informe.SetAnchoCampo(VCampos, 4, 10)
		Informe.SetAnchoCampo(VCampos, 5, 90)
		Informe.SetAnchoCampo(VCampos, 6, 100)

		Informe.SetAnchoCampo(VCampos, 11, 10)
		Informe.SetAnchoCampo(VCampos, 12, 10)
		Informe.SetAnchoCampo(VCampos, 13, 10)
		Informe.SetAnchoCampo(VCampos, 14, 10)

		PstrInforme = Forma.Informe.Titulo.Text

		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			Case 1
				PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
			Case 2
				PstrCaracteristicas = "Fecha " & Forma.Intervalo.FechaI.EditValue
		End Select
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82

		Informe.LlenarArr(VCampos(1), "CÓDIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCIÓN", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.LlenarArr(VCampos(3), "USUARIO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "", "Espacio2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "", "Espacio1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "ACTIVACIÓN", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

		Dim i As Integer
		Dim j As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoDocActivados(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j

		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.CrearTotal("Total", 5, Informe.ACampos)
		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlDocActivados(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String
		Dim StrCondicion1 As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = " Where IntActivacion >0 " & vbCrLf
		StrCondicion1 = " Where TblDocPagos.IntActivacion >0 " & vbCrLf

		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += "And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(TblDocumentos.DatFecha as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select
		If Forma.Permisos.Gestion.Tag = False Then
			If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") = 1 Then
				StrCondicion += "And TblDocumentos.StrDVendedor = '" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") & "'" & vbCrLf
			End If
		End If


		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion1 += "And TblDocPagos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion1 += "And TblDocPagos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion1 += " And cast(TblDocPagos.DatFecha as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select

		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf
		StrCondicion1 += Forma.GrupoReporte.GetCondicion & vbCrLf


		Strsql = "SELECT StrUsuarioGra as Usuario" & vbCrLf
		Strsql += ",IntActivacion as Activacion" & vbCrLf
		RelDocumento.BolRelacion = True
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "FROM TblDocumentos " & vbCrLf
		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "Union All" & vbCrLf
		Strsql += "SELECT TblDocPagos.StrUsuarioGra as Usuario" & vbCrLf
		Strsql += ",TblDocPagos.IntActivacion as Activacion" & vbCrLf
		RelDocumento.BolRelacion = False
		RelTransaccion.BolRelacion = False
		RelDocPagos.BolRelacion = True
		RelTransDoc.BolRelacion = True
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "FROM TblDocPagos " & vbCrLf
		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion1 & vbCrLf
		Return Strsql
	End Function
	Private Sub LlenarCamposGrupoDocActivados(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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

		Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Select Case StrCampo

			Case "Documento"
				Informe.LlenarArr(VCampos(3), "Usuario", PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(6), "Activacion", PintArr, PintAlto, 1, 1, 1, 4, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End Select

		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)

	End Sub
	Private Sub ImprimirCdDetallePago(ByRef Informe As Cl_Informes, ByRef PFuente As String, ByRef PTamano As Double, Ptransaccion As String, PDocumento As Long, PLineaI As Integer, PLineaF As Integer)

		Dim StrSql As String
		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Dim Codigo As String
		Dim Concepto As String
		Dim Documento As String
		Dim PbolNegrilla As Boolean
		Dim Pborde As Integer
		Dim j As Integer

		Dim VCampos(3) As Cl_VariablesGlobales.CamposInf

		VCampos(1).Izquierda = 400
		VCampos(1).Ancho = 30
		Informe.SetAnchoCampo(VCampos, 2, 50)
		Informe.SetAnchoCampo(VCampos, 3, 150)

		PintArr = PLineaI
		StrSql = SqlCDDetPago(Forma.GrupoReporte, Ptransaccion, PDocumento)
		Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)

		For j = 0 To Lector.Rows.Count - 1
			Try
				Codigo = Lector.Rows(j)("Codigo")
				Documento = Lector.Rows(j)("Documento")
				Concepto = Lector.Rows(j)("Concepto")

				Informe.LlenarArr(VCampos(1), Codigo, "PrD" & PLineaI + j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), Documento, "DesD" & PLineaI + j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(3), Concepto, "ConD" & PLineaI + j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				IncLinea(1)

			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j
		If PLineaF > PintArr Then
			PintArr = PLineaF
		End If


	End Sub

	Public Function SqlCDDetPago(ByVal PGruponivel As GruposReporte, PTransaccion As String, PDocumento As Long) As String
		Dim Strsql As String
		Dim StrCondicion As String



		StrCondicion = " Where TblDetallePagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicion += " And TblDetallePagos.IntTipoRecibo = '" & PTransaccion & "'" & vbCrLf
		StrCondicion += " And TblDetallePagos.Intrecibo = " & PDocumento & vbCrLf


		Strsql = "SELECT TblDetallePagos.IntTransaccion as Codigo" & vbCrLf
		Strsql += ",TblDetallePagos.IntDocumento as Documento" & vbCrLf
		Strsql += ",TblDetallePagos.StrConcepto as Concepto" & vbCrLf

		Strsql += "FROM TblDetallePagos " & vbCrLf
		Strsql += "INNER JOIN TblDocPagos on TblDetallePagos.IntEmpresa=TblDocPagos.IntEmpresa and TblDetallePagos.IntTipoRecibo=TblDocPagos.IntTipoRecibo and TblDetallePagos.IntRecibo=TblDocPagos.IntRecibo" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY TblDetallePagos.IntEmpresa"
		Strsql += ",TblDetallePagos.IntTransaccion"
		Strsql += ",TblDetallePagos.IntDocumento"
		Strsql += ",TblDetallePagos.StrConcepto" & vbCrLf
		Return Strsql
	End Function

	Public Function SqlComprobantePagos(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()
		'EvaluarListas(PGruponivel)


		StrCondicion = " Where TblDocPagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicion += " and TblTransacciones.IntTipoPago=1" & vbCrLf
		StrCondicion += " and TblForPagos.IntNaturaleza=1" & vbCrLf

		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And TblDocPagos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocPagos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(TblDocPagos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select
		StrCondicion = StrCondicion & validarcaja() & vbCrLf


		Strsql = "select " & vbCrLf
		Strsql += "CASE TblFormasDepago.IntFpGrupo When  1 THEN Sum(TblForPagos.IntValor)  ELSE 0  END as Efectivo" & vbCrLf
		Strsql += ",CASE TblFormasDepago.IntFpGrupo When  2 THEN Sum(TblForPagos.IntValor)  ELSE 0  END as Cheque" & vbCrLf
		Strsql += ",CASE TblFormasDepago.IntFpGrupo When  4 THEN Sum(TblForPagos.IntValor)  ELSE 0  END as Tarjeta" & vbCrLf
		Strsql += ",CASE TblFormasDepago.IntFpGrupo When  3 THEN Sum(TblForPagos.IntValor)  ELSE 0  END as Transferencia" & vbCrLf
		Strsql += "from TblForPagos" & vbCrLf
		Strsql += "inner join TblFormasdePago on TblFormasdePago.IntIdFormaPago=TblForPagos.IntForPago" & vbCrLf
		Strsql += "INNER JOIN TblDocPagos on TblForPagos.IntEmpresa=TblDocPagos.IntEmpresa and TblForPagos.IntTipoRecibo=TblDocPagos.IntTipoRecibo and TblForPagos.IntRecibo=TblDocPagos.IntRecibo" & vbCrLf
		Strsql += "INNER JOIN TblTransacciones ON TblDocPagos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocPagos.IntTipoRecibo = TblTransacciones.IntIdTransaccion" & vbCrLf
		Strsql += StrCondicion
		Strsql += "Group by TblFormasDepago.IntFpGrupo" & vbCrLf

		Return Strsql

	End Function
	Public Function SqlSalidaDinero(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()


		StrCondicion = " Where TblDocPagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicion += " and TblTransacciones.IntTipoPago=2" & vbCrLf

		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And TblDocPagos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocPagos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(TblDocPagos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select
		StrCondicion = StrCondicion & validarcaja() & vbCrLf


		Strsql = "select " & vbCrLf
		Strsql += "CASE TblFormasDepago.IntFpGrupo When  1 THEN Sum(TblForPagos.IntValor)  ELSE 0  END as Efectivo" & vbCrLf
		Strsql += ",CASE TblFormasDepago.IntFpGrupo When  2 THEN Sum(TblForPagos.IntValor)  ELSE 0  END as Cheque" & vbCrLf
		Strsql += ",CASE TblFormasDepago.IntFpGrupo When  4 THEN Sum(TblForPagos.IntValor)  ELSE 0  END as Tarjeta" & vbCrLf
		Strsql += ",CASE TblFormasDepago.IntFpGrupo When  3 THEN Sum(TblForPagos.IntValor)  ELSE 0  END as Transferencia" & vbCrLf
		Strsql += ",CASE TblFormasDepago.IntFpGrupo When  9 THEN Sum(TblForPagos.IntValor)  ELSE 0  END as Consigancion" & vbCrLf
		Strsql += "from TblForPagos" & vbCrLf
		Strsql += "inner join TblFormasdePago on TblFormasdePago.IntIdFormaPago=TblForPagos.IntForPago" & vbCrLf
		Strsql += "INNER JOIN TblDocPagos on TblForPagos.IntEmpresa=TblDocPagos.IntEmpresa and TblForPagos.IntTipoRecibo=TblDocPagos.IntTipoRecibo and TblForPagos.IntRecibo=TblDocPagos.IntRecibo" & vbCrLf
		Strsql += "INNER JOIN TblTransacciones ON TblDocPagos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocPagos.IntTipoRecibo = TblTransacciones.IntIdTransaccion" & vbCrLf
		Strsql += StrCondicion
		Strsql += "Group by TblFormasDepago.IntFpGrupo" & vbCrLf

		Return Strsql

	End Function
	Private Sub ImprimirCdPagos(ByRef Informe As Cl_Informes, ByRef PFuente As String, ByRef PTamano As Double, Pinicia As Integer)

		Dim StrSql As String
		Dim StrSqlT As String
		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Dim PbolNegrilla As Boolean
		Dim Pborde As Integer
		Dim TotalVal As Double
		Dim Efectivo As Double
		Dim Cheque As Double
		Dim Tarjeta As Double
		Dim Transfer As Double
		Dim Consigancion As Double
		Dim j As Integer
		Dim VCampos(6) As Cl_VariablesGlobales.CamposInf
		Informe.SetAnchoCampo(VCampos, 1, 80)
		Informe.SetAnchoCampo(VCampos, 2, 100)
		Informe.SetAnchoCampo(VCampos, 3, 100)
		Informe.SetAnchoCampo(VCampos, 4, 100)
		Informe.SetAnchoCampo(VCampos, 5, 100)
		Informe.SetAnchoCampo(VCampos, 6, 110)
		PintArr = Pinicia
		ImprimirLinea(Informe, PFuente, PTamano, "SALIDA DE DINERO", VCampos(1).Izquierda, 590)

		'Ingresos PAGOS

		TotalVal = 0
		PbolNegrilla = False
		StrSqlT = SqlSalidaDinero(Forma.GrupoReporte) & vbCrLf
		StrSql = "Select Sum(Efectivo)as Efectivo" & vbCrLf
		StrSql += ", Sum(Cheque) as Cheque" & vbCrLf
		StrSql += ", Sum(Tarjeta) as Tarjeta" & vbCrLf
		StrSql += ", Sum(Transferencia) as Transferencia" & vbCrLf
		StrSql += ", Sum(Consigancion) as Consigancion" & vbCrLf
		StrSql += "from (" & vbCrLf
		StrSql += StrSqlT & vbCrLf
		StrSql += ")" & vbCrLf

		StrSql += "Total" & vbCrLf

		Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
		Informe.LlenarArr(VCampos(1), "CONCEPTO", "PAGO1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "EFECTIVO", "TR11", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "CHEQUE", "CHEQUE1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "TARJETAS", "TARJETAS1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "TRANFERENCIA", "TRANFERENCIA1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "CONSIGNACIONES", "CONSIGNACIONES1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		For j = 0 To Lector.Rows.Count - 1
			Try
				PintArr = PintArr + 15
				Try
					Efectivo = Lector.Rows(j)("Efectivo")
				Catch ex As Exception
					Efectivo = 0
				End Try
				Try
					Cheque = Lector.Rows(j)("Cheque")
				Catch ex As Exception
					Cheque = 0
				End Try
				Try
					Tarjeta = Lector.Rows(j)("Tarjeta")
				Catch ex As Exception
					Tarjeta = 0
				End Try
				Try
					Transfer = Lector.Rows(j)("Transferencia")
				Catch ex As Exception
					Transfer = 0
				End Try
				Try
					Consigancion = Lector.Rows(j)("Consigancion")
				Catch ex As Exception
					Consigancion = 0
				End Try

				Informe.LlenarArr(VCampos(1), "PAGOS", "Camp1Do" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), Format(Efectivo, "#,##0"), "Cam1po1" & j, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(3), Format(Cheque, "#,##0"), "Cam2po2" & j, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(4), Format(Tarjeta, "#,##0"), "Cam3po3" & j, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(5), Format(Transfer, "#,##0"), "Cam4po4" & j, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(6), Format(Consigancion, "#,##0"), "Cam5po5" & j, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)



			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j
		PintArr = PintArr + 30
		PbolNegrilla = True
		TSalida = Efectivo + Consigancion
		Informe.LlenarArr(VCampos(1), "TOTAL", "TOTALP", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), Format(Efectivo, "#,##0"), "Cam1poc", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), Format(Cheque, "#,##0"), "Cam2pou", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), Format(Tarjeta, "#,##0"), "Cam3poc", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), Format(Transfer, "#,##0"), "Cam4pou", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), Format(Consigancion, "#,##0"), "Cam5pou", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


	End Sub
	''' <summary>
	''' Actualiza el qrydoc para tener los consecutivos para el informe de cierre diario y el de concecutivos.
	''' </summary>
	''' <remarks></remarks>
	Public Sub QryDocs()
		Dim StrSql As String = ""

		StrSql = "select 1 as IntTipo,TblDocumentos.intEmpresa,inttransaccion,IntDocumento,Intano,IntPeriodo,DatFecha" & vbCrLf
		StrSql += "From TblDocumentos" & vbCrLf
		StrSql += "inner join TblTransacciones on TblDocumentos.intempresa=TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
		StrSql += "where intcausacion <> 2" & vbCrLf
		StrSql += "union" & vbCrLf
		StrSql += "select 2 as IntTipo, TblDocPagos.intEmpresa,intTiporecibo,Intrecibo,Intano,IntPeriodo,DatFecha" & vbCrLf
		StrSql += "From TblDocPagos" & vbCrLf
		StrSql += "inner join TblTransacciones on TblDocPagos.intempresa=TblTransacciones.IntEmpresa and TblDocPagos.IntTipoRecibo = TblTransacciones.IntIdTransaccion" & vbCrLf
		StrSql += "where intcausacion=2" & vbCrLf
		Call Cl_FuncionesBD.ActualizaConsulta("QryDocs", StrSql)
	End Sub
	Public Sub QryDocsComprobanteDiario(ByVal PGruponivel As GruposReporte)
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				If Forma.ChkFiltro2A.Checked Then
					StrCondicion += " And TblDocumentos.DatFechaGra BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
				Else
					StrCondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
				End If

		End Select
		StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion({"Establecimiento"}) & vbCrLf




		Strsql = "SELECT TblDocumentos.IntEmpresa, TblDocumentos.IntTransaccion" & vbCrLf
		Strsql += ",max(TblDocumentos.IntDocumento) - min(TblDocumentos.IntDocumento) + 1 Doc" & vbCrLf
		Strsql += ",Count(DISTINCT TblDetalleDocumentos.StrProducto) Items" & vbCrLf
		Strsql += ",min(TblDocumentos.IntDocumento) DocI" & vbCrLf
		Strsql += ",max(TblDocumentos.IntDocumento) DocF" & vbCrLf
		Strsql += "From TblDetalleDocumentos" & vbCrLf
		'se valida si la relacion de produto esta activa  para incluirla en el la consulta
		If RelProducto.BolRelacion = False Then
			Strsql += RelProducto.StrRelacion
		End If
		'se valida si la relacion de documento esta activa  para incluirla en el la consulta
		If RelDetalledocumentos.BolRelacion = False Then
			Strsql += RelDetalledocumentos.StrRelacion
		End If
		'Strsql += "INNER JOIN TblProductos  ON TblDetalleDocumentos.StrProducto  = TblProductos.StrIdProducto " & vbCrLf
		'Strsql += "INNER JOIN TblDocumentos ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa  and TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion  and  TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += " GROUP BY TblDocumentos.IntEmpresa, TblDocumentos.IntTransaccion" & vbCrLf

		Call Cl_FuncionesBD.ActualizaConsulta("QryDocsComprobanteDiario" & Cl_VariablesGlobales.Usuario.Usuario, Strsql)

	End Sub
	Private Sub ImprimirAdmonTurnos(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String = ""
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String

		Forma.GrupoReporte.ValidaGrupos()


		Dim VCampos(43) As Cl_VariablesGlobales.CamposInf

		'VCampos(1).Izquierda = 580
		Informe.SetAnchoCampo(VCampos, 1, 90)
		Informe.SetAnchoCampo(VCampos, 2, 180)
		Informe.SetAnchoCampo(VCampos, 3, 120)
		Informe.SetAnchoCampo(VCampos, 4, 80)
		Informe.SetAnchoCampo(VCampos, 5, 80)
		Informe.SetAnchoCampo(VCampos, 6, 90)
		Informe.SetAnchoCampo(VCampos, 7, 90)
		Informe.SetAnchoCampo(VCampos, 8, 70)
		Informe.SetAnchoCampo(VCampos, 9, 60)
		Informe.SetAnchoCampo(VCampos, 10, 80)
		Informe.SetAnchoCampo(VCampos, 11, 80)
		Informe.SetAnchoCampo(VCampos, 12, 80)
		Informe.SetAnchoCampo(VCampos, 13, 80)

		Informe.SetAnchoCampo(VCampos, 21, 20)
		Informe.SetAnchoCampo(VCampos, 22, 50)
		Informe.SetAnchoCampo(VCampos, 23, 50)
		Informe.SetAnchoCampo(VCampos, 24, 180)
		Informe.SetAnchoCampo(VCampos, 25, 200)
		Informe.SetAnchoCampo(VCampos, 26, 60)

		Informe.SetAnchoCampo(VCampos, 31, 90)
		Informe.SetAnchoCampo(VCampos, 32, 200)
		Informe.SetAnchoCampo(VCampos, 33, 60)
		Informe.SetAnchoCampo(VCampos, 34, 90)
		Informe.SetAnchoCampo(VCampos, 35, 90)
		Informe.SetAnchoCampo(VCampos, 41, 70)
		Informe.SetAnchoCampo(VCampos, 42, 70)
		Informe.SetAnchoCampo(VCampos, 43, 640)


		StrSql = SqlAdmonTurnos(Forma.GrupoReporte)


		PstrInforme = Forma.Informe.Titulo.Text
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			Case 1
				PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
			Case 2
				PstrCaracteristicas = "Fecha " & Forma.Intervalo.FechaI.EditValue
		End Select
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "", "Espacio1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(4), "INICIAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(5), "FINAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		If Forma.CboColumna2.Text = "Fecha" Then
			Informe.LlenarArr(VCampos(4), Forma.CboColumna2.Text, "Col6", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Else
			Informe.LlenarArr(VCampos(4), Forma.CboColumna2.Text, "Col6", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End If
		If Forma.CboColumna3.Text = "Fecha" Then
			Informe.LlenarArr(VCampos(5), Forma.CboColumna3.Text, "Col7", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Else
			Informe.LlenarArr(VCampos(5), Forma.CboColumna3.Text, "Col7", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End If

		Informe.LlenarArr(VCampos(6), "CANTIDAD", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(7), "Vlr  UNITARIO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(8), "TOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
		Dim i As Integer
		Dim j As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoAdmonTurnos(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j


		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(32), "TOTALES", "TTOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "Cantidad", "TIntCantidad", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.LlenarArr(VCampos(7), "VrUnitario", "TValor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(8), "VrTotal", "VrTotal", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



		PintArr = PintArr + 30

		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Dim Codigo As String
		Dim Descripcion As String
		Dim Cantidad As Double
		Dim Valor As Double
		Dim PbolNegrilla As Boolean
		Dim Pborde As Integer
		Dim Total As Double
		Dim SumTotal As Double
		Dim TotalVal As Double
		Dim Cambio As Double
		Dim StrSqlT As String


		StrSqlT = SqlFPAdmonTurnos(Forma.GrupoReporte) & vbCrLf

		StrSql = "Select FormaPago" & vbCrLf
		StrSql += ", Descripcion" & vbCrLf
		StrSql += ", Sum(Cantidad)as Cantidad" & vbCrLf
		StrSql += ", Sum(Valor) as Valor" & vbCrLf
		StrSql += ", Sum(Total) as Total" & vbCrLf
		StrSql += "from (" & vbCrLf
		StrSql += StrSqlT & vbCrLf
		StrSql += ")" & vbCrLf

		StrSql += "Total" & vbCrLf
		StrSql += "Group by FormaPago" & vbCrLf
		StrSql += ", Descripcion" & vbCrLf

		Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
		Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(32), "F.PAGO", "FPAGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.LlenarArr(VCampos(33), "CANTIDAD.", "TR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(34), "VALOR", "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(35), "TOTAL", "TOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		For j = 0 To Lector.Rows.Count - 1
			Try


				PintArr = PintArr + 15
				Codigo = Lector.Rows(j)("FormaPago")
				Descripcion = Lector.Rows(j)("Descripcion")
				Cantidad = Lector.Rows(j)("Cantidad")
				Try
					Valor = Lector.Rows(j)("Valor")
				Catch ex As Exception
					Valor = 0
				End Try

				If Codigo = 1 Then
					Valor = Valor - Cambio
				End If

				Try
					Total = Lector.Rows(j)("Total")
				Catch ex As Exception
					Total = 0
				End Try
				TotalVal = TotalVal + Valor
				SumTotal = SumTotal + Total
				Informe.LlenarArr(VCampos(1), Codigo, "CampoC" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(32), Descripcion, "CampoD" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(33), Format(Cantidad, "#,###"), "Campo1" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(34), Format(Valor, "#,###"), "Campo2" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(35), Format(Total, "#,###"), "Campo3" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j
		PintArr = PintArr + 30
		PbolNegrilla = True
		Informe.LlenarArr(VCampos(32), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(34), Format(TotalVal, "#,###"), "Campo2u", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(35), Format(TotalVal, "#,###"), "Campo3u", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Informe.CrearTotal("Total", 5, Informe.ACampos)


		Informe.MostrarInformeScript()
	End Sub

	Public Function SqlAdmonTurnos(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = " Where TblCambioTurno.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0

				Dim fechaI As Date = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaInicial")
				Dim fechaF As Date = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaFinal")

				StrCondicion += " And cast(left(TblCambioTurno.DatFecha,11) as datetime) BETWEEN '" & fechaI & "' AND '" & fechaF & "'" & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(TblCambioTurno.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select


		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf


		Strsql = "SELECT TblCambioTurno.IntCantidad AS Cantidad" & vbCrLf
		Strsql += ", TblCambioTurno.IntVrUnitario AS VrUnitario" & vbCrLf
		Strsql += ", TblCambioTurno.IntVrTotal AS VrTotal" & vbCrLf
		Strsql += ", TblCambioTurno.StrVendedor as Vendedor" & vbCrLf
		Strsql += ", cast(left(TblCambioTurno.DatFecha,11) as date) as Fecha" & vbCrLf
		Strsql += ", TblCambioTurno.IntInicial as Inicial" & vbCrLf
		Strsql += ", TblCambioTurno.IntFinal as Final" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "From TblCambioTurno" & vbCrLf
		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf


		Return Strsql

	End Function
	Public Function SqlFPAdmonTurnos(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String = String.Empty
		Dim StrCondicion1 As String = String.Empty

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0

				Dim fechaI As Date = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaInicial")
				Dim fechaF As Date = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaFinal")

				StrCondicion = " And cast(left(TblMovimientosCaja.DatFechaC,11) as datetime) BETWEEN '" & fechaI & "' AND '" & fechaF & "'" & vbCrLf
			Case 1, 2
				StrCondicion = " And cast(left(TblMovimientosCaja.DatFechaC,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select


		StrCondicion += Forma.GrupoReporte.GetIncluirCondicion("Caja") & vbCrLf
		StrCondicion1 += Forma.GrupoReporte.GetIncluirCondicion("Turno") & vbCrLf

		Strsql = "SELECT IntFormaPago as FormaPago" & vbCrLf
		Strsql += ", TblFormasDepago.StrDescripcion as Descripcion" & vbCrLf
		Strsql += ", IntCant as Cantidad" & vbCrLf
		Strsql += ", IntValorUni as Valor" & vbCrLf
		Strsql += ", IntValor as Total" & vbCrLf
		Strsql += "From TblDetalleMovCaja1" & vbCrLf
		Strsql += "inner join TblFormasDepago on TblDetalleMovCaja1.IntFormaPago = TblFormasDepago.intIdFormapago" & vbCrLf
		Strsql += "Where IdDetReg in(" & vbCrLf
		Strsql += "Select iddetreg as idreg" & vbCrLf
		Strsql += "From TblDetalleMovCaja" & vbCrLf
		If RelTurno.BolRelacion Then
			Strsql += "INNER JOIN TblTurnos ON TblDetalleMovCaja.IntTurno = TblTurnos.IntIdTurno" & vbCrLf
		End If
		Strsql += "Where IntIdRegCaja in(" & vbCrLf
		Strsql += "Select IntIdRegistroCaja as idreg" & vbCrLf
		Strsql += "from TblMovimientosCaja" & vbCrLf
		If RelCaja.BolRelacion Then
			Strsql += "INNER JOIN TblCajas ON TblMovimientosCaja.StrIdCaja = TblCajas.StrIdCaja" & vbCrLf
		End If
		Strsql += "Where IdDetReg=IdDetReg" & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += ")" & vbCrLf
		Strsql += StrCondicion1 & vbCrLf
		Strsql += "and IntTipo in (1,2)" & vbCrLf
		Strsql += ")" & vbCrLf

		Return Strsql

	End Function
	Private Sub LlenarCamposGrupoAdmonTurnos(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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

		Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		'Informe.LlenarArr(VCampos(4), "Inicial", "Inicial1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		'Informe.LlenarArr(VCampos(5), "Final", "Final1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Select Case Forma.CboColumna2.Text
			Case "Fecha"
				Informe.LlenarArr(VCampos(4), Forma.CboColumna2.Text, "Col6" & PintNivel, PintArr, PintAlto, 1, 2, 2, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yyyy-MM-dd", False)
			Case "Vendedor"
				Informe.LlenarArr(VCampos(4), Forma.CboColumna2.Text, "Col6" & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Case Else
				Informe.LlenarArr(VCampos(4), Forma.CboColumna2.Text, "Col6" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		End Select

		Select Case Forma.CboColumna3.Text
			Case "Fecha"
				Informe.LlenarArr(VCampos(5), Forma.CboColumna3.Text, "Col7" & PintNivel, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yyyy-MM-dd", False)
			Case "Vendedor"
				Informe.LlenarArr(VCampos(5), Forma.CboColumna3.Text, "Col7" & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Case Else
				Informe.LlenarArr(VCampos(5), Forma.CboColumna3.Text, "Col7" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		End Select

		Informe.LlenarArr(VCampos(6), "Cantidad", "Cantidad1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(7), "VrUnitario", "VrUnitario1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(8), "VrTotal", "VrTotal1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)

	End Sub

	Private Sub ImprimirComprasElectronicas(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String = ""
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()


		Dim VCampos(22) As Cl_VariablesGlobales.CamposInf

		VCampos(1).Izquierda = 640
		VCampos(1).Ancho = 80

		'VCampos(1).Izquierda = 0
		'VCampos(1).Ancho = 0
		Informe.SetAnchoCampo(VCampos, 2, 80)
		Informe.SetAnchoCampo(VCampos, 3, 80)
		Informe.SetAnchoCampo(VCampos, 4, 80)
		Informe.SetAnchoCampo(VCampos, 5, 80)

		Informe.SetAnchoCampo(VCampos, 11, 20)
		Informe.SetAnchoCampo(VCampos, 12, 50)
		Informe.SetAnchoCampo(VCampos, 13, 570)

		Informe.SetAnchoCampo(VCampos, 21, 70)
		Informe.SetAnchoCampo(VCampos, 22, 570)


		StrSql = SqlComprasElectronicas(Forma.GrupoReporte)







		PstrInforme = Forma.Informe.Titulo.Text
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			Case 1
				PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
			Case 2
				PstrCaracteristicas = "Fecha " & Forma.Intervalo.FechaI.EditValue
		End Select

		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		If PGrupoReporte.MuestraDetalle("Documento") Then
			Informe.LlenarArr(VCampos(11), "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(12), "DOCUMENTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(13), "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Else
			Informe.LlenarArr(VCampos(21), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(22), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		End If
		Informe.LlenarArr(VCampos(1), "TotalDoc", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "TotalXml", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

		Dim i As Integer
		Dim j As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoComprasElectronicas(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j



		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(22), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(1), "TotalDoc", "TotalDocT", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "TotalXml", "TotalXml", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.CrearTotal("Total", 5, Informe.ACampos)
		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlComprasElectronicas(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String = ""
		Dim StrCondicion1 As String = ""

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = " Where Tbldocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And Tbldocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And Tbldocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(left(Tbldocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select

		StrCondicion += " And Tbldocumentos.IntTransaccion <> '0' " & vbCrLf
		StrCondicion += " And TblTransacciones.IntTipoDocumentoElectronico = 6" & vbCrLf
		If Forma.ChkFiltro1.Checked Then
			StrCondicion1 = "Having Sum(Tbldocumentos.IntTotal) <> Sum(Tbldocumentos.IntControl)" & vbCrLf
		End If
		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf

		RelTransaccion.BolRelacion = True
		'PTercero.BolRelacion = True


		Strsql = "SELECT Tbldocumentos.IntEmpresa" & vbCrLf
		Strsql += ",Sum(Tbldocumentos.IntTotal) as TotalDoc" & vbCrLf
		Strsql += ",Sum(Tbldocumentos.IntControl) as TotalXml" & vbCrLf

		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

		Strsql += "FROM Tbldocumentos " & vbCrLf
		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY Tbldocumentos.IntEmpresa" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf
		Strsql += StrCondicion1 & vbCrLf
		Return Strsql
	End Function

	Private Sub LlenarCamposGrupoComprasElectronicas(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
			Case "Documento", "Tipo"

				Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(13), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

			Case Else

				Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End Select
		Informe.LlenarArr(VCampos(1), "TotalDoc", "TotalDoc" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(2), "TotalXml", "TotalXml" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)






	End Sub



	Private Sub ImprimirFormasDePago(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String = ""
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Dim j As Integer

		Forma.GrupoReporte.ValidaGrupos()

		If Forma.GrupoReporte.ValidaCampos(Forma.Informe.CboInforme.Text, "Tarifa Iva") = False Then
			Cl_FuncionesForms.MensajeCritico("En este Informe deben incluirse todas las tarifas de iva")
			Exit Sub
		End If



		Dim VCampos(43) As Cl_VariablesGlobales.CamposInf

		'VCampos(1).Izquierda = 580
		Informe.SetAnchoCampo(VCampos, 1, 70)
		Informe.SetAnchoCampo(VCampos, 2, 180)
		Informe.SetAnchoCampo(VCampos, 3, 80)
		Informe.SetAnchoCampo(VCampos, 4, 80)
		Informe.SetAnchoCampo(VCampos, 5, 60)
		Informe.SetAnchoCampo(VCampos, 6, 50)
		Informe.SetAnchoCampo(VCampos, 7, 70)
		Informe.SetAnchoCampo(VCampos, 8, 70)
		Informe.SetAnchoCampo(VCampos, 9, 60)
		Informe.SetAnchoCampo(VCampos, 10, 80)
		Informe.SetAnchoCampo(VCampos, 11, 80)
		Informe.SetAnchoCampo(VCampos, 12, 80)
		Informe.SetAnchoCampo(VCampos, 13, 80)

		Informe.SetAnchoCampo(VCampos, 21, 20)
		Informe.SetAnchoCampo(VCampos, 22, 50)
		Informe.SetAnchoCampo(VCampos, 23, 50)
		Informe.SetAnchoCampo(VCampos, 24, 180)
		Informe.SetAnchoCampo(VCampos, 25, 200)
		Informe.SetAnchoCampo(VCampos, 26, 60)

		Informe.SetAnchoCampo(VCampos, 31, 70)
		Informe.SetAnchoCampo(VCampos, 32, 260)
		Informe.SetAnchoCampo(VCampos, 33, 80)
		Informe.SetAnchoCampo(VCampos, 34, 140)

		Informe.SetAnchoCampo(VCampos, 41, 70)
		Informe.SetAnchoCampo(VCampos, 42, 70)
		Informe.SetAnchoCampo(VCampos, 43, 655)

		StrSql = ""


		PstrInforme = Forma.Informe.Titulo.Text
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			Case 1
				PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
			Case 2
				PstrCaracteristicas = "Fecha " & Forma.Intervalo.FechaI.EditValue
		End Select
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)

		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(32), "F.PAGO", "FPAGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(33), "# TR.", "TR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(34), "", "VALOR1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(43), "VALOR", "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf




		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = -15

		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		Dim Codigo As String
		Dim Descripcion As String
		Dim Cantidad As Double
		Dim Valor As Double
		Dim PbolNegrilla As Boolean
		Dim Pborde As Integer
		Dim TotalCan As Double
		Dim TotalVal As Double
		Dim Cambio As Double
		Dim StrSqlT As String



		Cambio = SqlComprobanteDiarioCambio(Forma.GrupoReporte)
		StrSqlT = SqlComprobanteDiarioPagos(Forma.GrupoReporte) & vbCrLf
		StrSqlT += "Union all" & vbCrLf
		StrSqlT += SqlComprobanteDiarioNoPagos(Forma.GrupoReporte) & vbCrLf
		StrSqlT += "Union all" & vbCrLf
		StrSqlT += SqlFormasDePagoDocPagos(Forma.GrupoReporte) & vbCrLf

		'StrSqlT = "SElect 0 as fp, 0 as Descripcion, 0 as Cantidad,0 as valor"

		StrSql = "Select Fp" & vbCrLf
		StrSql += ", Descripcion" & vbCrLf
		StrSql += ", Sum(Cantidad)as Cantidad" & vbCrLf
		StrSql += ", Sum(Valor) as Valor" & vbCrLf

		StrSql += "from (" & vbCrLf
		StrSql += StrSqlT & vbCrLf
		StrSql += ")" & vbCrLf

		StrSql += "Total" & vbCrLf
		StrSql += "Group by Fp" & vbCrLf
		StrSql += ", Descripcion" & vbCrLf

		Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)

		For j = 0 To Lector.Rows.Count - 1
			Try


				PintArr = PintArr + 15
				Codigo = Lector.Rows(j)("Fp")
				Descripcion = Lector.Rows(j)("Descripcion")
				Cantidad = Lector.Rows(j)("Cantidad")
				Try
					Valor = Lector.Rows(j)("Valor")
				Catch ex As Exception
					Valor = 0
				End Try

				If Codigo = 1 Then
					Valor = Valor - Cambio
				End If
				TotalVal = TotalVal + Valor
				TotalCan = TotalCan + Cantidad
				Informe.LlenarArr(VCampos(1), Codigo, "CampoC" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(32), Descripcion, "CampoD" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(33), Format(Cantidad, "#,###"), "Campo1" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(43), Format(Valor, "#,###"), "Campo2" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try
		Next j

		PintArr = PintArr + 30
		PbolNegrilla = True
		Informe.LlenarArr(VCampos(8), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(43), Format(TotalVal, "#,###"), "Campo2u", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.CrearTotal("Total", 5, Informe.ACampos)


		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlFormasDePagoDocPagos(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)


		StrCondicion = " Where TblDocPagos.IntEmpresa =  " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicion += " And   TblTransacciones.IntCausacion = 2 " & vbCrLf
		Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
			Case 0
				StrCondicion += " And TblDocPagos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
				StrCondicion += " And TblDocPagos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
			Case 1, 2
				StrCondicion += " And cast(Left(TblDocPagos.DatFecha, 11) As datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End Select

		'con esta linea se excluyen de la condicion los filtros que esten dentro de las llaves
		StrCondicion = StrCondicion & validarcaja()
		StrCondicion += Forma.GrupoReporte.GetCondicion({"Transaccion"}) & vbCrLf
		Strsql = "select TblForPagos.IntForPago as Fp" & vbCrLf
		Strsql += ",TblFormasDepago.StrDescripcion as Descripcion" & vbCrLf
		Strsql += ",Count(TblForPagos.IntEmpresa)as Cantidad" & vbCrLf
		Strsql += ",Sum(TblForPagos.IntValor  * TblTransacciones.IntOperacionDoc)as Valor" & vbCrLf
		Strsql += "from TblForPagos" & vbCrLf
		Strsql += "inner join TblFormasDepago on TblForPagos.IntForPago = TblFormasDepago.intIdFormapago" & vbCrLf
		Strsql += "inner join TblDocPagos   on TblForPagos.IntEmpresa = TblDocPagos.intEmpresa and TblForPagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo And TblForPagos.IntRecibo = TblDocPagos.IntRecibo " & vbCrLf
		Strsql += "inner join TblTransacciones on TblForPagos.IntEmpresa = TblTransacciones.intEmpresa and TblForPagos.IntTipoRecibo = TblTransacciones.intIdTransaccion" & vbCrLf

		Strsql += StrCondicion
		Strsql += "Group by TblForPagos.IntForPago , TblFormasDepago.StrDescripcion" & vbCrLf
		Return Strsql
	End Function



End Class
