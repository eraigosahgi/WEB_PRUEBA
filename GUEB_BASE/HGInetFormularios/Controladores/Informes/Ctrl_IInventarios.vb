Imports FworkHgi
Imports System.IO
''' <summary>
''' Clase controladora del formulario Reportes 
''' </summary>
''' <remarks></remarks>

Public Class Ctrl_Inventarios
	Public Structure Relaciones
		Dim StrRelacion As String
		Dim BolRelacion As Boolean

	End Structure
	Private Forma As FrmIInventario
	Dim StrCondicion As String = ""
	Dim IntExpresado As Long = 1
	Dim PintAlto As Integer
	Dim PintArr As Integer
	Dim RelEnsamble As Relaciones
	Dim Relsucursal As Relaciones
	Dim RelTercero As Relaciones
	Dim PTransaccion As Relaciones
	Dim RelVendedor As Relaciones
	Dim PDocRef As Relaciones
	Dim RelLinea1 As Relaciones
	Dim RelGrupo As Relaciones
	Dim RelClase As Relaciones
	Dim RelTarifaIva As Relaciones
	Dim RelTipo As Relaciones
	Dim RelProdParametro1 As Relaciones
	Dim RelProdParametro2 As Relaciones
	Dim RelProdParametro3 As Relaciones
	Dim RelProdParametro4 As Relaciones
	Dim RelProdParametro5 As Relaciones
	Dim RelProdParametro6 As Relaciones
	Dim RelProducto As Relaciones
	Dim RelProveedor As Relaciones
	Dim RelProductoPpal As Relaciones


	Dim PComponente As Relaciones
	Dim RelLote As Relaciones
	Dim RelTalla As Relaciones
	Dim RelColor As Relaciones

	Dim RelBodega As Relaciones
	Dim RelDocumento1 As Relaciones
	Dim RelUbicacion As Relaciones
	Dim RelUbicacionInv As Relaciones
	Dim RelUltimoCosto As Relaciones
	Dim RelUbic_Lote As Relaciones
	Dim BolDocumento As Boolean
	Dim RelDocumento As Relaciones
	Dim RelCcosto As Relaciones
	Dim RelMoneda As Relaciones

	Sub New(ByVal _forma As FrmIInventario)
		Forma = _forma
	End Sub



	''' <summary>
	''' Generar el respectivo informe
	''' </summary>
	''' <remarks></remarks>
	Public Sub GenerarInforme(Optional ByRef PDestino As Integer = 0)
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
				Case "Diferencias en Físico"
					ImprimirDifFisico(Forma.GrupoReporte, Fuente, Tamano)
				Case "Diferencias en Físico Por Fecha"
					ImprimirDifFisicoFecha(Forma.GrupoReporte, Fuente, Tamano)
				Case "Kardex"
					ImprimirKardex(Forma.GrupoReporte, Fuente, Tamano)
				Case "Máximos y Mínimos"
					ImprimirMaxMin(Forma.GrupoReporte, Fuente, Tamano, PDestino)
				Case "Productos Sin Movimiento"
					ImprimirProductosSinMvto(Forma.GrupoReporte, Fuente, Tamano)
				Case "Rotación de Inventarios"
					ImprimirRotacionInv(Forma.GrupoReporte, Fuente, Tamano)
				Case "Saldos"
					ImprimirSaldos(Forma.GrupoReporte, Fuente, Tamano)
				Case "Ultimo Costo"
					ImprimirUltimoCoto(Forma.GrupoReporte, Fuente, Tamano)
				Case "Ensamble"
					ImprimirEnsamble(Forma.GrupoReporte, Fuente, Tamano)
				Case "Saldos Vs Pedidos"

					ImprimirSaldosVsPedidos(Forma.GrupoReporte, Fuente, Tamano)

				Case "Movimiento"
					ImprimirMvto(Forma.GrupoReporte, Fuente, Tamano)
				Case Else
					Cl_FuncionesForms.NoCampo()
					PDestino = 0


			End Select






		Catch ex As Exception
			'Se realiza la validación para saber el proceso de donde los estan llamado
			'True=ERP y False=HGINetCrons
			If Cl_VariablesGlobales.BarraProgresoMostrarTiempo Then
				Throw ex
			Else
				PDestino = 0
			End If
		End Try
	End Sub





	Public Sub CargarComboLista(ByVal Pinforme As String)

		Select Case Pinforme

			Case "Kardex"
				ReDim Forma.GrupoReporte.ALista(14)
				If Cl_VariablesGlobales.CostoXBodega = 1
					Forma.GrupoReporte.ALista(0) = "Transaccion"
					Forma.GrupoReporte.ALista(1) = "Documento"
					Forma.GrupoReporte.ALista(2) = "Bodega"
					Forma.GrupoReporte.ALista(3) = "Linea"
					Forma.GrupoReporte.ALista(4) = "Grupo"
					Forma.GrupoReporte.ALista(5) = "Producto"
					Forma.GrupoReporte.ALista(6) = Cl_VariablesGlobales.ProdParametro1
					Forma.GrupoReporte.ALista(7) = Cl_VariablesGlobales.ProdParametro2
					Forma.GrupoReporte.ALista(8) = Cl_VariablesGlobales.ProdParametro3
					Forma.GrupoReporte.ALista(9) = Cl_VariablesGlobales.ProdParametro4
					Forma.GrupoReporte.ALista(10) = Cl_VariablesGlobales.ProdParametro5
					Forma.GrupoReporte.ALista(11) = Cl_VariablesGlobales.ProdParametro6
					Forma.GrupoReporte.ALista(12) = "CCosto"
					Forma.GrupoReporte.ALista(13) = "Moneda"
				Else
					Forma.GrupoReporte.ALista(0) = "Transaccion"
					Forma.GrupoReporte.ALista(1) = "Documento"
					Forma.GrupoReporte.ALista(2) = "Linea"
					Forma.GrupoReporte.ALista(3) = "Grupo"
					Forma.GrupoReporte.ALista(4) = "Producto"
					Forma.GrupoReporte.ALista(5) = Cl_VariablesGlobales.ProdParametro1
					Forma.GrupoReporte.ALista(6) = Cl_VariablesGlobales.ProdParametro2
					Forma.GrupoReporte.ALista(7) = Cl_VariablesGlobales.ProdParametro3
					Forma.GrupoReporte.ALista(8) = Cl_VariablesGlobales.ProdParametro4
					Forma.GrupoReporte.ALista(9) = Cl_VariablesGlobales.ProdParametro5
					Forma.GrupoReporte.ALista(10) = Cl_VariablesGlobales.ProdParametro6
					Forma.GrupoReporte.ALista(11) = "CCosto"
					Forma.GrupoReporte.ALista(12) = "Moneda"
				End If
				
				If Cl_VariablesGlobales.IntCostoxLote = 1 Then
					Forma.GrupoReporte.ALista(14) = Cl_VariablesGlobales.DesLote
				End If

				'Forma.GrupoReporte.ALista(6) = "Lote"
				'Forma.GrupoReporte.ALista(8) = "Serie"



			Case "Diferencias en Físico", "Diferencias en Físico Por Fecha"
				ReDim Forma.GrupoReporte.ALista(7)
				Forma.GrupoReporte.ALista(0) = "Bodega"
				Forma.GrupoReporte.ALista(1) = "Linea"
				Forma.GrupoReporte.ALista(2) = "Grupo"
				Forma.GrupoReporte.ALista(3) = "Imprimir"
				Forma.GrupoReporte.ALista(4) = "Producto"
				Forma.GrupoReporte.ALista(5) = Cl_VariablesGlobales.DesLote
				Forma.GrupoReporte.ALista(6) = Cl_VariablesGlobales.DesTalla
				Forma.GrupoReporte.ALista(7) = Cl_VariablesGlobales.DesColor

			Case "Máximos y Mínimos"
				ReDim Forma.GrupoReporte.ALista(5)
				Forma.GrupoReporte.ALista(0) = "Bodega"
				Forma.GrupoReporte.ALista(1) = "Linea"
				Forma.GrupoReporte.ALista(2) = "Grupo"
				Forma.GrupoReporte.ALista(3) = "Producto"
				Forma.GrupoReporte.ALista(4) = "Tipo"
				Forma.GrupoReporte.ALista(5) = "Proveedor"
			Case "Productos Sin Movimiento"
				ReDim Forma.GrupoReporte.ALista(12)
				Forma.GrupoReporte.ALista(0) = "Transaccion"
				Forma.GrupoReporte.ALista(1) = "Bodega"
				Forma.GrupoReporte.ALista(2) = "Linea"
				Forma.GrupoReporte.ALista(3) = "Grupo"
				Forma.GrupoReporte.ALista(4) = "Producto"
				Forma.GrupoReporte.ALista(5) = Cl_VariablesGlobales.DesLote
				Forma.GrupoReporte.ALista(6) = "Documento"
				Forma.GrupoReporte.ALista(7) = Cl_VariablesGlobales.ProdParametro1
				Forma.GrupoReporte.ALista(8) = Cl_VariablesGlobales.ProdParametro2
				Forma.GrupoReporte.ALista(9) = Cl_VariablesGlobales.ProdParametro3
				Forma.GrupoReporte.ALista(10) = Cl_VariablesGlobales.ProdParametro4
				Forma.GrupoReporte.ALista(11) = Cl_VariablesGlobales.ProdParametro5
				Forma.GrupoReporte.ALista(12) = Cl_VariablesGlobales.ProdParametro6

			Case "Saldos", "Rotación de Inventarios"
				ReDim Forma.GrupoReporte.ALista(22)
				Forma.GrupoReporte.ALista(0) = "Bodega"
				Forma.GrupoReporte.ALista(1) = "Clase"
				Forma.GrupoReporte.ALista(2) = "Estado"
				Forma.GrupoReporte.ALista(3) = "Grupo"
				Forma.GrupoReporte.ALista(4) = "Linea"
				Forma.GrupoReporte.ALista(5) = "LoteFecha"
				Forma.GrupoReporte.ALista(6) = "Producto"
				Forma.GrupoReporte.ALista(7) = "Proveedor"
				Forma.GrupoReporte.ALista(8) = "Tipo"
				Forma.GrupoReporte.ALista(9) = "Ubicacion"
				Forma.GrupoReporte.ALista(10) = "UbicacionInv"
				Forma.GrupoReporte.ALista(11) = "Ubic_Lote"
				Forma.GrupoReporte.ALista(12) = "Tarifa Iva"
				Forma.GrupoReporte.ALista(13) = Cl_VariablesGlobales.DesLote
				Forma.GrupoReporte.ALista(14) = Cl_VariablesGlobales.DesTalla
				Forma.GrupoReporte.ALista(15) = Cl_VariablesGlobales.DesColor
				Forma.GrupoReporte.ALista(16) = Cl_VariablesGlobales.ProdParametro1
				Forma.GrupoReporte.ALista(17) = Cl_VariablesGlobales.ProdParametro2
				Forma.GrupoReporte.ALista(18) = Cl_VariablesGlobales.ProdParametro3
				Forma.GrupoReporte.ALista(19) = Cl_VariablesGlobales.ProdParametro4
				Forma.GrupoReporte.ALista(20) = Cl_VariablesGlobales.ProdParametro5
				Forma.GrupoReporte.ALista(21) = Cl_VariablesGlobales.ProdParametro6
				Forma.GrupoReporte.ALista(22) = "SKU"

			Case "Ultimo Costo"
				ReDim Forma.GrupoReporte.ALista(10)
				Forma.GrupoReporte.ALista(0) = "Bodega"
				Forma.GrupoReporte.ALista(1) = "Estado"
				Forma.GrupoReporte.ALista(2) = "Grupo"
				Forma.GrupoReporte.ALista(3) = "Linea"
				Forma.GrupoReporte.ALista(4) = "Producto"
				Forma.GrupoReporte.ALista(5) = Cl_VariablesGlobales.ProdParametro1
				Forma.GrupoReporte.ALista(6) = Cl_VariablesGlobales.ProdParametro2
				Forma.GrupoReporte.ALista(7) = Cl_VariablesGlobales.ProdParametro3
				Forma.GrupoReporte.ALista(8) = Cl_VariablesGlobales.ProdParametro4
				Forma.GrupoReporte.ALista(9) = Cl_VariablesGlobales.ProdParametro5
				Forma.GrupoReporte.ALista(10) = "Transaccion"

			Case "Ensamble"
				ReDim Forma.GrupoReporte.ALista(3)
				Forma.GrupoReporte.ALista(0) = "Producto"
				Forma.GrupoReporte.ALista(1) = "Componente"
				Forma.GrupoReporte.ALista(2) = "Bodega"
				Forma.GrupoReporte.ALista(3) = "Tipo"
			Case "Saldos Vs Pedidos"
				ReDim Forma.GrupoReporte.ALista(6)
				Forma.GrupoReporte.ALista(0) = "Bodega"
				Forma.GrupoReporte.ALista(1) = "Linea"
				Forma.GrupoReporte.ALista(2) = "Grupo"
				Forma.GrupoReporte.ALista(3) = "Producto"
				Forma.GrupoReporte.ALista(4) = "ProductoPpal"
				Forma.GrupoReporte.ALista(5) = "Transaccion"
				Forma.GrupoReporte.ALista(6) = "Ubicacion"


			Case "Movimiento"
				ReDim Forma.GrupoReporte.ALista(9)
				Forma.GrupoReporte.ALista(0) = "Transaccion"
				Forma.GrupoReporte.ALista(1) = "Documento"
				Forma.GrupoReporte.ALista(2) = "Bodega"
				Forma.GrupoReporte.ALista(3) = "Linea"
				Forma.GrupoReporte.ALista(4) = "Grupo"
				Forma.GrupoReporte.ALista(5) = "Producto"
				Forma.GrupoReporte.ALista(6) = Cl_VariablesGlobales.DesLote
				Forma.GrupoReporte.ALista(7) = Cl_VariablesGlobales.DesColor
				Forma.GrupoReporte.ALista(8) = Cl_VariablesGlobales.DesTalla
				Forma.GrupoReporte.ALista(9) = "SKU"




			Case Else
				Cl_FuncionesForms.NoCampo()







		End Select
	End Sub
	Private Sub QuitaRelaciones()

		Relsucursal.BolRelacion = False
		RelTercero.BolRelacion = False
		PTransaccion.BolRelacion = False
		RelVendedor.BolRelacion = False
		PDocRef.BolRelacion = False
		RelProducto.BolRelacion = False
		RelEnsamble.BolRelacion = False
		RelProductoPpal.BolRelacion = False
		RelLinea1.BolRelacion = False
		RelGrupo.BolRelacion = False
		RelClase.BolRelacion = False
		RelProveedor.BolRelacion = False
		RelTarifaIva.BolRelacion = False
		RelTipo.BolRelacion = False
		RelProdParametro1.BolRelacion = False
		RelProdParametro2.BolRelacion = False
		RelProdParametro3.BolRelacion = False
		RelProdParametro4.BolRelacion = False
		RelProdParametro5.BolRelacion = False
		RelProdParametro6.BolRelacion = False
		PComponente.BolRelacion = False
		RelLote.BolRelacion = False
		RelTalla.BolRelacion = False
		RelColor.BolRelacion = False
		RelBodega.BolRelacion = False
		RelDocumento1.BolRelacion = False
		BolDocumento = False
		RelUbicacion.BolRelacion = False
		RelUbicacionInv.BolRelacion = False
		RelUbic_Lote.BolRelacion = False
		RelDocumento.BolRelacion = False
		RelCcosto.BolRelacion = False
		RelMoneda.BolRelacion = False


	End Sub
	Private Sub SetRelaciones()
		RelLinea1.StrRelacion = "INNER JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea" & vbCrLf
		RelGrupo.StrRelacion = "INNER JOIN TblGrupos ON TblProductos.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
		RelClase.StrRelacion = "INNER JOIN TblClases ON TblProductos.StrClase = TblClases.StrIdClase" & vbCrLf
		RelProveedor.StrRelacion = "INNER JOIN TblTerceros as TblProveedores ON TblProductos.StrProveedor = TblProveedores.StrIdTercero" & vbCrLf
		RelTarifaIva.StrRelacion = "INNER JOIN TblIvas ON TblProductos.IntIva = TblIvas.IntIdIva" & vbCrLf
		RelTipo.StrRelacion = "INNER JOIN TblTipos ON TblProductos.StrTipo = TblTipos.StrIdTipo" & vbCrLf
		RelProdParametro1.StrRelacion = "LEFT JOIN TblProdParametro1 ON TblProductos.StrPParametro1 = TblProdParametro1.StrIdPParametro1" & vbCrLf
		RelProdParametro2.StrRelacion = "LEFT JOIN TblProdParametro2 ON TblProductos.StrPParametro2 = TblProdParametro2.StrIdPParametro" & vbCrLf
		RelProdParametro3.StrRelacion = "LEFT JOIN TblProdParametro3 ON TblProductos.StrPParametro3 = TblProdParametro3.StrIdPParametro" & vbCrLf
		RelProdParametro4.StrRelacion = "LEFT JOIN TblProdParametro4 ON TblProductos.StrPParametro4 = TblProdParametro4.StrIdPParametro" & vbCrLf
		RelProdParametro5.StrRelacion = "LEFT JOIN TblProdParametro5 ON TblProductos.StrPParametro5 = TblProdParametro5.StrIdPParametro" & vbCrLf
		RelProdParametro6.StrRelacion = "LEFT JOIN TblProdParametro6 ON TblProductos.StrPParametro6 = TblProdParametro6.StrIdPParametro" & vbCrLf

		Select Case Forma.Informe.CboInforme.Text
			Case "Diferencias en Físico", "Diferencias en Físico Por Fecha"
				RelProducto.StrRelacion = "INNER JOIN TblProductos ON TblFisicoInf.StrProducto = TblProductos.StrIdProducto" & vbCrLf
				RelBodega.StrRelacion = "INNER JOIN TblBodegas ON TblFisicoInf.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
				RelLote.StrRelacion = "INNER JOIN TblLotes ON TblFisicoInf.StrProducto = TblLotes.StrProducto and TblFisicoInf.StrLote = TblLotes.StrLote And TblFisicoInf.StrTalla = TblLotes.StrTalla And TblFisicoInf.StrColor = TblLotes.StrColor" & vbCrLf
				RelTalla.StrRelacion = "INNER JOIN TblTallas ON TblFisicoInf.StrTalla = TblTallas.StrIdTalla" & vbCrLf
				RelColor.StrRelacion = "INNER JOIN TblColores ON TblFisicoInf.StrColor = TblColores.StrIdColor" & vbCrLf
			Case "Kardex", "Productos Sin Movimiento", "Rotación de Inventarios"
				RelTercero.StrRelacion = "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
				RelVendedor.StrRelacion = "INNER JOIN TblVendedores ON TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor" & vbCrLf
				PTransaccion.StrRelacion = "INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
				RelProducto.StrRelacion = "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
				' ''RelLote1.StrRelacion = "INNER JOIN TblLotes ON TblDetalleDocumentos.StrProducto = TblLotes.StrProducto and TblDetalleDocumentos.StrLote = TblLotes.StrLote" & vbCrLf
				RelBodega.StrRelacion = "INNER JOIN TblBodegas ON TblDetalleDocumentos.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
				RelLote.StrRelacion = "INNER JOIN TblLotes ON TblDetalleDocumentos.StrProducto = TblLotes.StrProducto and TblDetalleDocumentos.StrLote = TblLotes.StrLote And TblDetalleDocumentos.StrTalla = TblLotes.StrTalla And TblDetalleDocumentos.StrColor = TblLotes.StrColor" & vbCrLf
				RelTalla.StrRelacion = "lEFT JOIN TblTallas ON TblDetalleDocumentos.StrTalla = TblTallas.StrIdTalla" & vbCrLf
				RelColor.StrRelacion = "lEFT JOIN TblColores ON TblDetalleDocumentos.StrColor = TblColores.StrIdColor" & vbCrLf
				RelCcosto.StrRelacion = "INNER JOIN TblCcosto ON TblDocumentos.StrCcosto = TblCcosto.StrIdCcosto and TblCCosto.IntEmpresa = TblDetalleDocumentos.intEmpresa" & vbCrLf
				RelMoneda.StrRelacion = "INNER JOIN TblMonedas ON TblDocumentos.StrMoneda = TblMonedas.StrIdMoneda" & vbCrLf
				Select Case Forma.Informe.CboInforme.Text
					Case "Kardex"
						If Cl_VariablesGlobales.IntCostoxLote = 0 Then
							RelLote.StrRelacion = "" & vbCrLf
						End If
						If Cl_VariablesGlobales.CostoXBodega = 0 Then
							RelBodega.StrRelacion =	"" & vbCrLf
						End If
				End Select
			Case "Movimiento"
				RelTercero.StrRelacion = "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
				RelVendedor.StrRelacion = "INNER JOIN TblVendedores ON TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor" & vbCrLf
				PTransaccion.StrRelacion = "INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
				RelProducto.StrRelacion = "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
				RelLote.StrRelacion = "INNER JOIN TblLotes ON TblDetalleDocumentos.StrProducto = TblLotes.StrProducto and TblDetalleDocumentos.StrLote = TblLotes.StrLote And TblDetalleDocumentos.StrTalla = TblLotes.StrTalla And TblDetalleDocumentos.StrColor = TblLotes.StrColor" & vbCrLf
				RelBodega.StrRelacion = "INNER JOIN TblBodegas ON TblDetalleDocumentos.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
				RelTalla.StrRelacion = "lEFT JOIN TblTallas ON TblDetalleDocumentos.StrTalla = TblTallas.StrIdTalla" & vbCrLf
				RelColor.StrRelacion = "lEFT JOIN TblColores ON TblDetalleDocumentos.StrColor = TblColores.StrIdColor" & vbCrLf


			Case "Máximos y Mínimos"
				RelProducto.StrRelacion = "INNER JOIN TblProductos ON TblMaxMinInf.StrProducto = TblProductos.StrIdProducto" & vbCrLf
				RelBodega.StrRelacion = "INNER JOIN TblBodegas ON TblMaxMinInf.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
				RelProveedor.StrRelacion = "INNER JOIN TblTerceros as TblProveedores ON TblProductos.StrProveedor = TblProveedores.StrIdTercero" & vbCrLf
				RelDocumento.StrRelacion = "INNER JOIN TblDetalleDocumentos on TblDetalleDocumentos.StrProducto = TblMaxMinInf.StrProducto" & vbCrLf
				'PLote.StrRelacion = " INNER JOIN TblProductos ON TblSaldosInv.StrProducto = TblLotes.StrProducto and TblSaldosInv.StrLote = TblLotes.StrLote "
			Case "Saldos"
				RelProducto.StrRelacion = "INNER JOIN TblProductos ON TblSaldosInv.StrProducto = TblProductos.StrIdProducto" & vbCrLf
				RelBodega.StrRelacion = "INNER JOIN TblBodegas ON TblSaldosInv.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
				RelLote.StrRelacion = "INNER JOIN TblLotes ON TblSaldosInv.StrProducto = TblLotes.StrProducto and TblSaldosInv.StrLote = TblLotes.StrLote And TblSaldosInv.StrTalla = TblLotes.StrTalla And TblSaldosInv.StrColor = TblLotes.StrColor" & vbCrLf
				RelTalla.StrRelacion = "lEFT JOIN TblTallas ON TblSaldosInv.StrTalla = TblTallas.StrIdTalla" & vbCrLf
				RelColor.StrRelacion = "lEFT JOIN TblColores ON TblSaldosInv.StrColor = TblColores.StrIdColor" & vbCrLf
				RelUbicacion.StrRelacion = "lEFT JOIN TblMaximoMinimo ON TblProductos.StrIdProducto = TblMaximoMinimo.StrProducto and TblMaximoMinimo.IntBodega=TblSaldosInv.IntBodega" & vbCrLf
				RelUbicacion.StrRelacion += "lEFT JOIN tblUbicaciones ON tblUbicaciones.StrIdUbicacion = TblMaximoMinimo.StrUbicacion" & vbCrLf
				RelUbicacionInv.StrRelacion = " lEFT JOIN TblUbicaciones ON TblSaldosInv.StrUbicacion = TblUbicaciones.StrIdUbicacion" & vbCrLf
				RelUbic_Lote.StrRelacion = "lEFT JOIN tblUbicaciones On tblUbicaciones.StrIdUbicacion = TblLotes.StrUbicacion" & vbCrLf

			Case "Ultimo Costo"
				RelBodega.StrRelacion = "INNER JOIN TblBodegas On d.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
				RelLote.StrRelacion = "INNER JOIN TblLotes On d.StrProducto = TblLotes.StrProducto And d.StrLote = TblLotes.StrLote " & vbCrLf

			Case "Ensamble"
				RelProducto.StrRelacion = "INNER JOIN TblProductos On TblEnsamble.StrProductoPpal = TblProductos.StrIdProducto" & vbCrLf
				PComponente.StrRelacion = "INNER JOIN TblProductos As TblComponentes On TblEnsamble.StrProductoSecundario = TblComponentes.StrIdProducto" & vbCrLf
				'RelBodega.StrRelacion = "INNER JOIN TblBodegas On TblEnsamble.StrBodega = TblBodegas.IntIdBodega" & vbCrLf
				RelBodega.StrRelacion = "INNER JOIN TblBodegas On TblEnsamble.StrBodega = TblBodegas.IntIdBodega" & vbCrLf
				RelUbicacion.StrRelacion = "lEFT JOIN TblMaximoMinimo On TblComponentes.StrIdProducto = TblMaximoMinimo.StrProducto " & vbCrLf
				RelUbicacion.StrRelacion += "lEFT JOIN tblUbicaciones On tblUbicaciones.StrIdUbicacion = TblMaximoMinimo.StrUbicacion" & vbCrLf

			Case "Saldos Vs Pedidos"
				RelProducto.StrRelacion = "INNER JOIN TblProductos On TblInvPed.StrProducto = TblProductos.StrIdProducto" & vbCrLf
				RelBodega.StrRelacion = "INNER JOIN TblBodegas On TblInvPed.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
				RelEnsamble.StrRelacion = "INNER JOIN TblEnsamble  On TblProductos.StrIdProducto = TblEnsamble.StrProductoSecundario" & vbCrLf
				RelProductoPpal.StrRelacion = "INNER JOIN TblProductos As TblProductosPpal On TblEnsamble.StrProductoPpal = TblProductosPpal.StrIdProducto" & vbCrLf
				RelUbicacion.StrRelacion = "lEFT JOIN TblMaximoMinimo ON TblProductos.StrIdProducto = TblMaximoMinimo.StrProducto and TblMaximoMinimo.IntBodega = TblInvPed.IntBodega" & vbCrLf
				RelUbicacion.StrRelacion += "lEFT JOIN tblUbicaciones ON tblUbicaciones.StrIdUbicacion = TblMaximoMinimo.StrUbicacion" & vbCrLf
				''RelUbicacionInv.StrRelacion = " lEFT JOIN TblUbicaciones ON TblSaldosInv.StrUbicacion = TblUbicaciones.StrIdUbicacion" & vbCrLf


			Case Else
				Cl_FuncionesForms.NoCampo()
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
		If PTransaccion.BolRelacion Then
			Strsql += PTransaccion.StrRelacion & vbCrLf
		End If
		If RelTercero.BolRelacion Then
			Strsql += RelTercero.StrRelacion & vbCrLf
		End If
		If Relsucursal.BolRelacion Then
			Strsql += Relsucursal.StrRelacion & vbCrLf
		End If
		If RelVendedor.BolRelacion Then
			Strsql += RelVendedor.StrRelacion & vbCrLf
		End If
		If PDocRef.BolRelacion Then
			Strsql += PDocRef.StrRelacion & vbCrLf
		End If
		If RelProducto.BolRelacion Then
			Strsql += RelProducto.StrRelacion & vbCrLf
		End If
		If RelEnsamble.BolRelacion Then
			Strsql += RelEnsamble.StrRelacion & vbCrLf
		End If
		If RelProductoPpal.BolRelacion Then
			Strsql += RelProductoPpal.StrRelacion & vbCrLf
		End If

		If RelLote.BolRelacion Then
			Strsql += RelLote.StrRelacion & vbCrLf
		End If
		If RelTalla.BolRelacion Then
			Strsql += RelTalla.StrRelacion & vbCrLf
		End If
		If RelColor.BolRelacion Then
			Strsql += RelColor.StrRelacion & vbCrLf
		End If
		If RelBodega.BolRelacion Then
			Strsql += RelBodega.StrRelacion & vbCrLf
		End If

		If RelLinea1.BolRelacion Then
			Strsql += RelLinea1.StrRelacion & vbCrLf
		End If

		If RelGrupo.BolRelacion Then
			Strsql += RelGrupo.StrRelacion & vbCrLf
		End If
		If RelClase.BolRelacion Then
			Strsql += RelClase.StrRelacion & vbCrLf
		End If
		If RelProveedor.BolRelacion Then
			Strsql += RelProveedor.StrRelacion & vbCrLf
		End If

		If RelTarifaIva.BolRelacion Then
			Strsql += RelTarifaIva.StrRelacion & vbCrLf
		End If
		If RelTipo.BolRelacion Then
			Strsql += RelTipo.StrRelacion & vbCrLf
		End If
		If RelProdParametro1.BolRelacion Then
			Strsql += RelProdParametro1.StrRelacion & vbCrLf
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
		If PComponente.BolRelacion Then
			Strsql += PComponente.StrRelacion & vbCrLf
		End If
		If RelUbicacion.BolRelacion Then
			Strsql += RelUbicacion.StrRelacion
		End If
		If RelUbicacionInv.BolRelacion Then
			Strsql += RelUbicacionInv.StrRelacion
		End If
		If RelUltimoCosto.BolRelacion Then
			Strsql += RelUltimoCosto.StrRelacion
		End If
		If RelUbic_Lote.BolRelacion Then
			Strsql += RelUbic_Lote.StrRelacion
		End If
		If RelDocumento.BolRelacion Then
			Strsql += RelDocumento.StrRelacion
		End If
		If RelCcosto.BolRelacion Then
			Strsql += RelCcosto.StrRelacion
		End If
		If RelMoneda.BolRelacion Then
			Strsql += RelMoneda.StrRelacion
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

						Case "Kardex", "Productos Sin Movimiento", "Rotación de Inventarios"
							Select Case PGrupoReporte.AGrupoRep(j).Campo
								Case "Documento"

									RelTercero.BolRelacion = True
									PTransaccion.BolRelacion = True
									If PGrupoReporte.AGrupoRep(j).Muestra Then
										BolDocumento = True
									End If




									.StrCampoC = "TblDocumentos.DatFecha"
									.StrCampoD = "TblTransacciones.IntTipoTransaccion"

									.StrCampo1 = "TblDocumentos.IntTransaccion"
									.StrCampo2 = "TblDocumentos.IntDocumento"
									.StrCampo3 = "TblDetalleDocumentos.StrSerie"
									.StrCampo4 = "TblDetalleDocumentos.StrSerie1"
									.StrCampo5 = "TblDetalleDocumentos.StrLote"
									'.StrCampo5 = "TblDetalleDocumentos.IntId"
									'.StrCampo5 = "TblDetalleDocumentos.StrSerie"
									.StrCampo6 = "TblDocumentos.DatFechaGra"
									.StrCampo7 = "TblDocumentos.IntDocRef"
									'            .StrCampo8 = "TblDocumentos.IntPedido"
									.StrCampo8 = "TblDetalleDocumentos.IntDocRefD"




								Case "Grupo"

									.StrCampoC = " TblGrupos.StrIdGrupo "
									.StrCampoD = " TblGrupos.StrDescripcion "
									RelGrupo.BolRelacion = True
								Case "Linea"
									.StrCampoC = "TblLineas.StrIdLinea"
									.StrCampoD = "TblLineas.StrDescripcion"
									RelLinea1.BolRelacion = True

								Case "Producto"
									.StrCampoC = " TblProductos.StrIdProducto "
									.StrCampoD = " TblProductos.StrDescripcion "
									.StrCampoO = " TblProductos.StrOrden"
									RelProducto.BolRelacion = True


								Case "Sucursal"
									.StrCampoC = " TblSucursales.StrIdSucursal "
									.StrCampoD = " TblSucursales.StrDescripcion "
									Relsucursal.BolRelacion = True
								Case "Tercero"
									.StrCampoC = " TblTerceros.StrIdTercero "
									.StrCampoD = " TblTerceros.StrNombre "
									RelTercero.BolRelacion = True
								Case "Tarifa Iva"
									.StrCampoC = "TblIvas.IntIdIva"
									.StrCampoD = "TblIvas.StrDescripcion "
									RelTarifaIva.BolRelacion = True
								Case "Transaccion"
									.StrCampoC = " TblTransacciones.IntIdTransaccion "
									.StrCampoD = " TblTransacciones.StrDescripcion "
									PTransaccion.BolRelacion = True

								Case "Proveedor"
									.StrCampoC = "TblProveedores.StrIdtercero"
									.StrCampoD = "TblProveedores.StrNombre"
									RelProveedor.BolRelacion = True
								Case "Vendedor"
									.StrCampoC = " TblVendedores.StrIdVendedor "
									.StrCampoD = " TblVendedores.StrNombre "
									RelVendedor.BolRelacion = True


								Case "Bodega"
									If Cl_VariablesGlobales.CostoXBodega = 1
										.StrCampoC = " TblBodegas.IntIdBodega "
										'.StrCampoC = " TblDetalleDocumentos.IntBodega "
										.StrCampoD = " TblBodegas.StrBodega "
									End If
									
									.StrCampo1 = " TblDetalleDocumentos.IntBodega "

									RelBodega.BolRelacion = True
								Case "Serie"
									.StrCampoC = "TblDetalleDocumentos.StrSerie"
									.StrCampoD = "TblDetalleDocumentos.StrSerie"

								Case Cl_VariablesGlobales.DesLote
									.StrCampoC = "TblLotes.StrLote"
									'.StrCampoD = "TblLotes.DatVencimiento"
									'.StrCampoD = "cast(left(TblLotes.DatVencimiento,11) As Date)"
									.StrCampoD = ""
									RelLote.BolRelacion = True

								Case Cl_VariablesGlobales.DesTalla
									.StrCampoC = "TblTallas.StrIdTalla"
									.StrCampoD = "TblTallas.StrDescripcion"
									RelTalla.BolRelacion = True

								Case Cl_VariablesGlobales.DesColor
									.StrCampoC = "TblColores.StrIdColor"
									.StrCampoD = "TblColores.StrDescripcion"
									RelColor.BolRelacion = True

								Case Cl_VariablesGlobales.ProdParametro1
									.StrCampoC = "TblProdParametro1.StrIdPParametro1"
									.StrCampoD = "TblProdParametro1.StrDescripcion"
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

								Case "SKU"
									.StrCampoC = "TblLotes.StrSKU"
									RelLote.BolRelacion = True

								Case "CCosto"
									.StrCampoC = "TblCcosto.StrIdCcosto"
									.StrCampoD = "TblCcosto.StrDescripcion"
									RelCcosto.BolRelacion = True

								Case "Moneda"
									.StrCampoC = "TblMonedas.StrIdMoneda"
									.StrCampoD = "TblMonedas.StrDescripcion"
									RelMoneda.BolRelacion = True

								Case ""


								Case Else
									Cl_FuncionesForms.NoCampo()

							End Select

						Case "Movimiento"
							Select Case PGrupoReporte.AGrupoRep(j).Campo
								Case "Documento"

									RelTercero.BolRelacion = True
									PTransaccion.BolRelacion = True
									If PGrupoReporte.AGrupoRep(j).Muestra Then
										BolDocumento = True
									End If




									.StrCampoC = "TblDocumentos.DatFecha"
									.StrCampoD = "TblTransacciones.IntTipoTransaccion"

									.StrCampo1 = "TblDocumentos.IntTransaccion"
									.StrCampo2 = "TblDocumentos.IntDocumento"
									.StrCampo3 = "TblDetalleDocumentos.StrSerie"
									.StrCampo4 = "TblDetalleDocumentos.StrSerie1"
									.StrCampo5 = "TblDocumentos.IntDocRef"
									.StrCampo6 = "TblDetalleDocumentos.IntDocRefD"




								Case "Grupo"

									.StrCampoC = " TblGrupos.StrIdGrupo "
									.StrCampoD = " TblGrupos.StrDescripcion "
									RelGrupo.BolRelacion = True
								Case "Linea"
									.StrCampoC = "TblLineas.StrIdLinea"
									.StrCampoD = "TblLineas.StrDescripcion"
									RelLinea1.BolRelacion = True

								Case "Producto"
									.StrCampoC = " TblProductos.StrIdProducto "
									.StrCampoD = " TblProductos.StrDescripcion "
									.StrCampoO = " TblProductos.StrOrden"
									RelProducto.BolRelacion = True



								Case "Sucursal"
									.StrCampoC = " TblSucursales.StrIdSucursal "
									.StrCampoD = " TblSucursales.StrDescripcion "
									Relsucursal.BolRelacion = True

								Case "SKU"
									.StrCampoC = "TblLotes.StrSKU"
									RelLote.BolRelacion = True

								Case "Tercero"
									.StrCampoC = " TblTerceros.StrIdTercero "
									.StrCampoD = " TblTerceros.StrNombre "
									RelTercero.BolRelacion = True
								Case "Tarifa Iva"
									.StrCampoC = "TblIvas.IntIdIva"
									.StrCampoD = "TblIvas.StrDescripcion "
									RelTarifaIva.BolRelacion = True
								Case "Transaccion"
									.StrCampoC = " TblTransacciones.IntIdTransaccion "
									.StrCampoD = " TblTransacciones.StrDescripcion "
									PTransaccion.BolRelacion = True


								Case "Vendedor"
									.StrCampoC = " TblVendedores.StrIdVendedor "
									.StrCampoD = " TblVendedores.StrNombre "
									RelVendedor.BolRelacion = True


								Case Cl_VariablesGlobales.DesLote
									.StrCampoC = "TblLotes.StrLote "
									'.StrCampoD = "TblLotes.DatVencimiento"
									'.StrCampoD = "cast(left(TblLotes.DatVencimiento,11) As Date)"
									.StrCampoD = ""
									RelLote.BolRelacion = True

								Case Cl_VariablesGlobales.DesTalla
									.StrCampoC = "TblTallas.StrIdTalla"
									.StrCampoD = "TblTallas.StrDescripcion"
									RelTalla.BolRelacion = True

								Case Cl_VariablesGlobales.DesColor
									.StrCampoC = "TblColores.StrIdColor"
									.StrCampoD = "TblColores.StrDescripcion"
									RelColor.BolRelacion = True

								Case "Bodega"
									'.StrCampoC = " TblBodegas.IntIdBodega "
									.StrCampoC = " TblDetalleDocumentos.IntBodega "
									.StrCampoD = " TblBodegas.StrBodega "
									RelBodega.BolRelacion = True
								Case "Serie"
									.StrCampoC = "TblDetalleDocumentos.StrSerie"
									.StrCampoD = "TblDetalleDocumentos.StrSerie"
								Case Cl_VariablesGlobales.ProdParametro1
									.StrCampoC = "TblProdParametro1.StrIdPParametro1"
									.StrCampoD = "TblProdParametro1.StrDescripcion"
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
								Case ""



								Case Else
									Cl_FuncionesForms.NoCampo()

							End Select

						Case "Saldos", "Máximos y Mínimos", "Diferencias en Físico", "Diferencias en Físico Por Fecha", "Saldos Vs Pedidos", "Ultimo Costo"
							', "Rotación de Inventarios"
							Select Case PGrupoReporte.AGrupoRep(j).Campo

								Case "Bodega"
									.StrCampoC = " TblBodegas.IntIdBodega "
									.StrCampoD = " TblBodegas.StrBodega "
									RelBodega.BolRelacion = True

								Case "Clase"
									.StrCampoC = "TblClases.StrIdClase"
									.StrCampoD = "TblClases.StrDescripcion"
									RelClase.BolRelacion = True

								Case "Estado"
									.StrCampoC = "TblProductos.IntVigente"
									.StrCampoD = "TblProductos.IntVigente"
									RelProducto.BolRelacion = True

								Case "Grupo"
									.StrCampoC = " TblGrupos.StrIdGrupo "
									.StrCampoD = " TblGrupos.StrDescripcion "
									RelGrupo.BolRelacion = True

								Case "Imprimir"
									.StrCampoC = "TblFisicoInf.IntImprimir"

								Case "Linea"
									.StrCampoC = " TblLineas.StrIdLinea "
									.StrCampoD = " TblLineas.StrDescripcion "
									RelLinea1.BolRelacion = True

								Case "LoteFecha"
									.StrCampoC = " TblLotes.StrLote "
									.StrCampoD = " TblLotes.DatVencimiento "
									RelLote.BolRelacion = True
								Case "Producto"
									.StrCampoC = " TblProductos.StrIdProducto "
									.StrCampoD = " TblProductos.StrDescripcion "
									.StrCampo1 = " TblProductos.StrAuxiliar"
									.StrCampo2 = " TblProductos.StrUnidad"
									.StrCampoO = " TblProductos.StrOrden"

									If Forma.Informe.CboInforme.Text = "Ultimo Costo" Then
										.StrCampo1 = "TblDocumentos.DatFecha"
									End If

									Select Case Forma.CboColumna1.Text
										Case ""
										Case "CodAlterno"
											.StrCampo1 = " TblProductos.StrCodAlterno"
										Case "Ean"
											.StrCampo1 = " TblProductos.StrAuxiliar"
										Case "Grupo"
											.StrCampo1 = " TblProductos.StrGrupo"
										Case "Unidad"
											.StrCampo1 = " TblProductos.StrUnidad"
										Case "Lote"
											.StrCampo1 = "TblLotes.StrLote"
											RelLote.BolRelacion = True
										Case "Ubicacion"
											.StrCampo1 = "Tblubicaciones.StrDescripcion"
											RelUbicacion.BolRelacion = True
										Case "Ubic_Lote"
											.StrCampo1 = "Tblubicaciones.StrDescripcion"
											RelUbic_Lote.BolRelacion = True
										Case "UltimoCosto"
											.StrCampo1 = "QryUltimoCosto.IntCosto"
											RelUltimoCosto.BolRelacion = True
										Case Cl_VariablesGlobales.ProdDato1
											.StrCampo1 = " TblProductos.StrParam1"
										Case Cl_FuncionesBD.GetEmpresaCampoString("StrParam2Producto")
											.StrCampo1 = " TblProductos.StrParam2"
										Case Cl_FuncionesBD.GetEmpresaCampoString("StrParam3Producto")
											.StrCampo1 = " TblProductos.StrParam3"
										Case Else
											.StrCampo1 = ""
											Cl_FuncionesForms.NoCampo()
									End Select

									Select Case Forma.CboColumna2.Text
										Case "Precio1"
											.StrCampo3 = " TblProductos.IntPrecio1"
										Case "Precio2"
											.StrCampo3 = " TblProductos.IntPrecio2"
										Case "Precio3"
											.StrCampo3 = " TblProductos.IntPrecio3"
										Case "Precio4"
											.StrCampo3 = " TblProductos.IntPrecio4"
										Case "Precio5"
											.StrCampo3 = " TblProductos.IntPrecio5"
										Case "Precio6"
											.StrCampo3 = " TblProductos.IntPrecio6"
										Case "Precio7"
											.StrCampo3 = " TblProductos.IntPrecio7"
										Case "Precio8"
											.StrCampo3 = " TblProductos.IntPrecio8"
										Case "PrecioCompra"
											.StrCampo4 = " TblProductos.IntPrecioCompra"

										Case "Costo"
											.StrCampo3 = " TblSaldosInv.IntValorFinal" & vbCrLf
										Case "Ubicacion"
											.StrCampo3 = " Tblubicaciones.StrDescripcion"
											RelUbicacion.BolRelacion = True
										Case "UltimoCosto"
											.StrCampo1 = "QryUltimoCosto.IntCosto"
											RelUltimoCosto.BolRelacion = True
										Case ""
											.StrCampo3 = ""
										Case Else
											.StrCampo3 = ""
											Cl_FuncionesForms.NoCampo()
									End Select

									Select Case Forma.CboColumna3.Text
										Case "Precio1"
											.StrCampo4 = " TblProductos.IntPrecio1"
										Case "Precio2"
											.StrCampo4 = " TblProductos.IntPrecio2"
										Case "Precio3"
											.StrCampo4 = " TblProductos.IntPrecio3"
										Case "Precio4"
											.StrCampo4 = " TblProductos.IntPrecio4"
										Case "Precio5"
											.StrCampo4 = " TblProductos.IntPrecio5"
										Case "Precio6"
											.StrCampo4 = " TblProductos.IntPrecio6"
										Case "Precio7"
											.StrCampo4 = " TblProductos.IntPrecio7"
										Case "Precio8"
											.StrCampo4 = " TblProductos.IntPrecio8"
										Case "PrecioCompra"
											.StrCampo4 = " TblProductos.IntPrecioCompra"
										Case "Costo"
											.StrCampo4 = " TblSaldosInv.IntValorFinal" & vbCrLf
										Case "Ubicacion"
											.StrCampo4 = " Tblubicaciones.StrDescripcion"
											RelUbicacion.BolRelacion = True
										Case "UltimoCosto"
											.StrCampo1 = "QryUltimoCosto.IntCosto"
											RelUltimoCosto.BolRelacion = True

										Case ""
											.StrCampo4 = ""
										Case Else
											.StrCampo4 = ""
											Cl_FuncionesForms.NoCampo()
									End Select
									RelProducto.BolRelacion = True
								Case "ProductoPpal"
									.StrCampoC = "TblProductosPpal.StrIdProducto"
									.StrCampoD = "TblProductosPpal.StrDescripcion "
									RelEnsamble.BolRelacion = True
									RelProductoPpal.BolRelacion = True
								Case "Proveedor"
									.StrCampoC = "TblProveedores.StrIdtercero"
									.StrCampoD = "TblProveedores.StrNombre"
									RelProveedor.BolRelacion = True

								Case "Tarifa Iva"
									.StrCampoC = "TblIvas.IntIdIva"
									.StrCampoD = "TblIvas.StrDescripcion "
									RelTarifaIva.BolRelacion = True
								Case "Tipo"
									.StrCampoC = " TblTipos.StrIdTipo "
									.StrCampoD = " TblTipos.StrDescripcion "
									RelTipo.BolRelacion = True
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

								Case "SKU"
									.StrCampoC = "TblLotes.StrSKU"
									RelLote.BolRelacion = True

								Case "Ubicacion"
									.StrCampoC = "Tblubicaciones.StrIdUbicacion "
									.StrCampoD = "Tblubicaciones.StrDescripcion "
									RelUbicacion.BolRelacion = True
								Case "Ubic_Lote"
									.StrCampoC = "Tblubicaciones.StrIdUbicacion "
									.StrCampoD = "Tblubicaciones.StrDescripcion "
									RelUbic_Lote.BolRelacion = True
									RelLote.BolRelacion = True
								Case "UbicacionInv"
									.StrCampoC = "Tblubicaciones.StrIdUbicacion "
									.StrCampoD = "Tblubicaciones.StrDescripcion "
									RelUbicacionInv.BolRelacion = True

								Case Cl_VariablesGlobales.DesLote
									.StrCampoC = "TblLotes.StrLote"
									.StrCampoD = "TblLotes.DatVencimiento"
									RelLote.BolRelacion = True
									Select Case Forma.CboColumna1.Text
										Case "Ubic_Lote"
											.StrCampo1 = "TblLotes.StrUbicacion"
									End Select
								Case Cl_VariablesGlobales.DesTalla
									.StrCampoC = "TblTallas.StrIdTalla"
									.StrCampoD = "TblTallas.StrDescripcion"
									RelTalla.BolRelacion = True
								Case Cl_VariablesGlobales.DesColor
									.StrCampoC = "TblColores.StrIdColor"
									.StrCampoD = "TblColores.StrDescripcion"
									RelColor.BolRelacion = True
								Case "Transaccion"
									.StrCampoC = "TblTransacciones.IntIdTransaccion"
									.StrCampoD = "TblTransacciones.StrDescripcion"
									PTransaccion.BolRelacion = True
								Case ""


								Case Else
									Cl_FuncionesForms.NoCampo()

							End Select
						Case "Ensamble"
							', "Rotación de Inventarios"
							Select Case PGrupoReporte.AGrupoRep(j).Campo
								Case "Componente"
									.StrCampoC = " TblComponentes.StrIdProducto "
									.StrCampoD = " TblComponentes.StrDescripcion "
									PComponente.BolRelacion = True
								Case "Tipo"
									.StrCampoC = "TblEnsamble.IntTipo"
									.StrCampoD = "TblEnsamble.IntTipo"
									'PComponente.BolRelacion = True


								Case "Producto"
									.StrCampoC = " TblProductos.StrIdProducto "
									.StrCampoD = " TblProductos.StrDescripcion "
									.StrCampoO = " TblProductos.StrOrden"
									RelProducto.BolRelacion = True


								Case "Bodega"
									.StrCampoC = " TblBodegas.IntIdBodega "
									.StrCampoD = " TblBodegas.StrBodega "
									RelBodega.BolRelacion = True
								Case ""


								Case Else
									Cl_FuncionesForms.NoCampo()

							End Select

							Select Case Forma.CboColumna1.Text
								Case ""
								Case "Ubicacion"
									.StrCampo1 = "Tblubicaciones.StrIdUbicacion"
									RelUbicacion.BolRelacion = True
							End Select



						Case Else
							Cl_FuncionesForms.NoCampo()
					End Select

				End With

				'If PGrupoReporte.AGrupoRep(j).Campo = "" Or (PGrupoReporte.AGrupoRep(j).Muestra = False And Forma.Informe.ChkAgrupaSeccion.Checked = False) Then
				'PGrupoReporte.LimpiarCampos(j)
				'End If
				PGrupoReporte.ValidaCamposSel(j, Forma.Informe)
			End If

		Next

	End Sub

	Private Sub ImprimirDifFisicoFecha(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()
		Dim VCampos(10) As Cl_VariablesGlobales.CamposInf

		Informe.SetAnchoCampo(VCampos, 1, 100)
		Informe.SetAnchoCampo(VCampos, 2, 200)
		Informe.SetAnchoCampo(VCampos, 3, 100)
		Informe.SetAnchoCampo(VCampos, 4, 100)
		Informe.SetAnchoCampo(VCampos, 5, 100)
		Informe.SetAnchoCampo(VCampos, 6, 100)
		Informe.SetAnchoCampo(VCampos, 7, 100)
		If Forma.ChkFiltro3.Checked Then
			Informe.SetAnchoCampo(VCampos, 8, 8)
			Informe.SetAnchoCampo(VCampos, 9, 242)
		End If

		StrSql = SqlDifFisicoFecha(Forma.GrupoReporte)

		PstrInforme = Forma.Informe.Titulo.Text
		PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)
		Informe.Horizontal(False)

		If Forma.ChkFiltro3.Checked Then
			Informe.Horizontal(True)
		End If

		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		'If PGrupoReporte.MuestraDetalle("Documento") Then

		Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		'End If

		Informe.LlenarArr(VCampos(3), "SALDO", "SALDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "FISICO", "FISICO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "DIFERENCIA", "DIFERENCIA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "VR UNITARIO", "VrUni", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(7), "COSTO", "COSTO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		If Forma.ChkFiltro3.Checked Then
			Informe.LlenarArr(VCampos(8), "", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(9), "OBSERVACIONES", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End If




		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
		Dim I As Integer
		Dim J As Integer
		For J = 1 To PGrupoReporte.VUltimo
			I = PGrupoReporte.VUltimo - J + 1
			LlenarCamposGrupoDifFisicoFecha(Informe, PGrupoReporte, I, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next J

		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(2), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "Saldo", "TSAldo", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
		Informe.LlenarArr(VCampos(4), "Fisico", "tFisico", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
		Informe.LlenarArr(VCampos(5), "Diferencia", "TDiferencia", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
		Informe.LlenarArr(VCampos(6), "Valor", "TVlrUni", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(7), "Costo", "TCosto", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

		Informe.CrearTotal("Total", 5, Informe.ACampos)

		Informe.MostrarInformeScript()
	End Sub

	Public Function SqlDifFisicoFecha(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim proceso As New CL_FuncionesInv()

		CalcularSaldoInventarioFecha(PGruponivel, 1)

		proceso.CalcularDiferenciasFisicoFecha(1, Forma.ChkFiltro1.Checked, Forma.Intervalo1.FechaI.DateTime.Date)

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)
		RelProducto.BolRelacion = True


		StrCondicion = " Where TblFisicoInf.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		'StrCondicion = StrCondicion & " And TblFisico.IntAno = " & Cl_VariablesGlobales.AgnoActual
		'StrCondicion = StrCondicion & " And TblFisico.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual
		'StrCondicion = " Where TblFisicoInf.IntDiferencia <>0 " & vbCrLf
		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf



		Strsql = "Select IntEmpresa" & vbCrLf
		Strsql += ",Sum(TblFisicoInf.IntExistencia) As Fisico" & vbCrLf
		Strsql += ",Sum(TblFisicoInf.IntKardex) As Saldo" & vbCrLf
		Strsql += ",Sum(TblFisicoInf.IntDiferencia) As Diferencia" & vbCrLf
		Strsql += ",Sum(TblFisicoInf.IntCosto) As Valor" & vbCrLf
		Strsql += ",Sum(TblFisicoInf.IntCosto * TblFisicoInf.IntDiferencia) As Costo" & vbCrLf
		'Strsql += ",Sum(TblProductos.IntUltimoCosto * TblFisicoInf.IntDiferencia) As Costo"
		If Forma.ChkFiltro3.Checked Then
			Strsql += ",StrObservaciones As Observacion" & vbCrLf
		End If


		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "FROM TblFisicoInf " & vbCrLf

		Strsql = Strsql & EvaluarRelaciones() & vbCrLf
		Strsql = Strsql & StrCondicion & vbCrLf
		Select Case Forma.RgTipo1.SelectedIndex
			Case 0
				Strsql += "And Intdiferencia > 0" & vbCrLf

			Case 1
				Strsql += "And Intdiferencia < 0" & vbCrLf
		End Select
		'If Forma.ChkFiltro1.Checked Then
		'Strsql += "And IntExistencia > 0" & vbCrLf
		'End If
		If Forma.ChkFiltro2.Checked Then
			Strsql += "And Intdiferencia <> 0" & vbCrLf
		End If

		Strsql += "GROUP BY IntEmpresa" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
		If Forma.ChkFiltro3.Checked Then
			Strsql += ",StrObservaciones" & vbCrLf
		End If


		Return Strsql

	End Function

	Public Sub CalcularSaldoInventarioFecha(ByVal PGruponivel As GruposReporte, PTipo As Byte)
		Dim Strsql As String
		Dim Strsql1 As String
		Dim StrGrupox As String
		Dim StrCondicionK1 As String
		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)
		PTransaccion.BolRelacion = True
		RelProducto.BolRelacion = True
		PTipo = 1


		StrCondicion = "Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicionK1 = "Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

		StrCondicion += "And TblDocumentos.DatFecha >= '" & Cl_VariablesGlobales.FechaInicial & "'" & vbCrLf
		StrCondicion += "And TblDocumentos.DatFecha <= '" & Forma.Intervalo1.FechaF.DateTime.Date & "'" & vbCrLf

		StrCondicionK1 += "And TblDocumentos.IntAno = " & Cl_FuncionesFecha.Ano4(Forma.Intervalo1.FechaI.DateTime.Date) & vbCrLf
		StrCondicionK1 += "And TblDocumentos.IntPeriodo = " & Cl_FuncionesFecha.Mes(Forma.Intervalo1.FechaI.DateTime.Date) & vbCrLf

		StrCondicion += "And TblProductos.intKardex = 1" & vbCrLf
		StrCondicion += "And TblTransacciones.IntTipoTransaccion in (0,1,4,20)" & vbCrLf
		'  StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion & vbCrLf
		StrCondicionK1 += "And TblProductos.intKardex = 1" & vbCrLf
		StrCondicionK1 += "And TblTransacciones.IntTipoTransaccion in (0)" & vbCrLf
		' StrCondicionK1 = StrCondicionK1 & Forma.GrupoReporte.GetCondicion & vbCrLf


		Strsql1 = "Select * From (Select TblDetalleDocumentos.IntEmpresa" & vbCrLf
		Strsql1 += ",TblDetalleDocumentos.StrProducto " & vbCrLf
		Strsql1 += ",TblDetalleDocumentos.StrLote " & vbCrLf
		Strsql1 += ",TblDetalleDocumentos.StrTalla " & vbCrLf
		Strsql1 += ",TblDetalleDocumentos.StrColor " & vbCrLf
		Strsql1 += ",TblDetalleDocumentos.IntBodega" & vbCrLf
		Strsql1 += ",TblDetalleDocumentos.StrSerie" & vbCrLf
		Strsql1 += ",TblDetalleDocumentos.StrSerie1" & vbCrLf
		Strsql1 += ",(TblDetalleDocumentos.IntSaldoI) as SaldoII" & vbCrLf
		Strsql1 += ",ROW_NUMBER() Over (partition by  TblDetalleDocumentos.StrProducto" & vbCrLf
		Strsql1 += ",TblDetalleDocumentos.StrLote " & vbCrLf
		Strsql1 += ",TblDetalleDocumentos.StrTalla " & vbCrLf
		Strsql1 += ",TblDetalleDocumentos.StrColor " & vbCrLf
		Strsql1 += ",TblDetalleDocumentos.IntBodega" & vbCrLf
		Strsql1 += Cl_FuncionesBD.GetOrdenKardex(True) & vbCrLf
		Strsql1 += ")  NroReg" & vbCrLf
		Strsql1 += "FROM QryDetalleDocumentosInv as TblDetalleDocumentos" & vbCrLf
		Strsql1 += "inner join TblDocumentos on TblDetalleDocumentos.IntEmpresa = tblDocumentos.intEmpresa And TblDetalleDocumentos.IntTransaccion = tblDocumentos.intTransaccion And TblDetalleDocumentos.IntDocumento = tblDocumentos.intDocumento" & vbCrLf

		Strsql1 += "INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion

                    INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto
                        " & vbCrLf
		Strsql1 += StrCondicionK1 & vbCrLf
		Strsql1 += "And TblTransacciones.IntTipoTransaccion in (0)" & vbCrLf

		Strsql1 += ") Q" & vbCrLf
		Strsql1 += "Where nroreg = 1" & vbCrLf
		Cl_FuncionesBD.ActualizaConsulta("QryK1" & Cl_VariablesGlobales.Usuario.Usuario, Strsql1)


		StrGrupox = "TblDetalleDocumentos.IntEmpresa"
		StrGrupox += ",TblProductos.StrIdProducto"
		If PTipo = 1 Then
			Strsql1 += ",TblDetalleDocumentos.StrLote " & vbCrLf
		End If
		StrGrupox += ",TblDetalleDocumentos.IntBodega"
		StrGrupox += ",TblProductos.StrLinea"
		StrGrupox += ",TblProductos.StrGrupo"


		Strsql = "Select TblDetalleDocumentos.IntEmpresa" & vbCrLf
		Strsql += ",CASE When ((CASE ROW_NUMBER() OVER (PARTITION BY TblDetalleDocumentos.IntEmpresa, TblDetalleDocumentos.IntBodega 
                    
                    , TblProductos.StrIdProducto 
                    , TblProductos.StrDescripcion 
                    ,TblLotes.StrLote 
                     ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 THEN min(QryK1.SaldoII)  ELSE 0 END)  is null) THEN 0  ELSE(CASE ROW_NUMBER() OVER (PARTITION BY TblDetalleDocumentos.IntEmpresa, TblDetalleDocumentos.IntBodega 
                    
                    , TblProductos.StrIdProducto 
                    , TblProductos.StrDescripcion 
                    ,TblLotes.StrLote 
                     ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 THEN min(QryK1.SaldoII)  ELSE 0 END)  END +
                    Sum(CASE TblTransacciones.intTipoTransaccion When 1 THEN TblDetalleDocumentos.IntCantidad  ELSE 0 END) -
                    Sum(CASE When (TblTransacciones.intTipoTransaccion in (4,20)) THEN TblDetalleDocumentos.IntCantidad  ELSE 0 END) AS Saldo" & vbCrLf

		Strsql += ", avg(TblDetalleDocumentos.IntVUSaldoF) as Costo " & vbCrLf
		Strsql += ", TblDetalleDocumentos.IntBodega 
                    , TblProductos.StrIdProducto  
                    ,TblDetalleDocumentos.Strlote " & vbCrLf


		Strsql += ",TblDetalleDocumentos.StrTalla " & vbCrLf
		Strsql += ",TblDetalleDocumentos.StrColor " & vbCrLf


		Strsql += "FROM QryDetalleDocumentosInv As TblDetalleDocumentos " & vbCrLf
		Strsql += "inner join TblDocumentos On TblDetalleDocumentos.IntEmpresa = tblDocumentos.intEmpresa And TblDetalleDocumentos.IntTransaccion = tblDocumentos.intTransaccion And TblDetalleDocumentos.IntDocumento = tblDocumentos.intDocumento" & vbCrLf
		Strsql += "Left join QryK1" & Cl_VariablesGlobales.Usuario.Usuario & " As QryK1  On TblDetalleDocumentos.IntEmpresa = QryK1.intEmpresa And TblDetalleDocumentos.StrProducto = QryK1.StrProducto" & vbCrLf
		Strsql += "And TblDetalleDocumentos.StrLote = QryK1.StrLote "
		Strsql += "And TblDetalleDocumentos.StrTalla = QryK1.StrTalla "
		Strsql += "And TblDetalleDocumentos.StrColor = QryK1.StrColor "
		Strsql += "And TblDetalleDocumentos.IntBodega = QryK1.intBodega " & vbCrLf
		Strsql += " INNER JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion
                    INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		Strsql += "INNER JOIN TblLotes ON TblDetalleDocumentos.StrProducto = TblLotes.StrProducto 
                                        AND TblDetalleDocumentos.StrLote = TblLotes.StrLote And TblDetalleDocumentos.StrTalla = TblLotes.StrTalla
                                        And TblDetalleDocumentos.StrColor = TblLotes.StrColor " & vbCrLf
		Strsql += StrCondicion & vbCrLf

		Strsql += " GROUP BY TblDetalleDocumentos.IntEmpresa" & vbCrLf
		Strsql += ",TblProductos.StrIdProducto 
                    ,TblProductos.StrDescripcion 
                    ,TblLotes.StrLote" & vbCrLf
		Strsql += ",TblDetalleDocumentos.IntBodega" & vbCrLf
		Strsql += ",TblDetalleDocumentos.strlote " & vbCrLf
		Strsql += ",TblDetalleDocumentos.StrTalla " & vbCrLf
		Strsql += ",TblDetalleDocumentos.StrColor " & vbCrLf

		If Cl_FuncionesBD.GetEmpresaCampoByte("IntProcesaPEntradas") = 0 Then
			Strsql += ",TblDocumentos.DatFechaGra" & vbCrLf
		End If

		If BolDocumento And RelProducto.BolRelacion And RelBodega.BolRelacion Then
			Strsql += Cl_FuncionesBD.GetOrdenKardex(True) & vbCrLf
		End If
		Cl_FuncionesBD.ActualizaConsulta("QrySaldoInventarioFecha" & Cl_VariablesGlobales.Usuario.Usuario, Strsql)
	End Sub
	Private Sub LlenarCamposGrupoDifFisicoFecha(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)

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
				Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(3), "Saldo", "Saldo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
				Informe.LlenarArr(VCampos(4), "Fisico", "Fisico" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
				Informe.LlenarArr(VCampos(5), "Diferencia", "Diferencia" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
				Informe.LlenarArr(VCampos(6), "VALOR", "VALOR" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(7), "Costo", "Costo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				If Forma.ChkFiltro3.Checked And StrCampo = "Producto" Then
					Informe.LlenarArr(VCampos(9), "Observacion", "Observacion" & PintNivel, PintArr, PintAlto, 1, 0, 3, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
				End If
		End Select
		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
	End Sub


	Private Sub ImprimirDifFisico(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()
		Dim VCampos(10) As Cl_VariablesGlobales.CamposInf

		Informe.SetAnchoCampo(VCampos, 1, 100)
		Informe.SetAnchoCampo(VCampos, 2, 200)
		Informe.SetAnchoCampo(VCampos, 3, 100)
		Informe.SetAnchoCampo(VCampos, 4, 100)
		Informe.SetAnchoCampo(VCampos, 5, 100)
		Informe.SetAnchoCampo(VCampos, 6, 100)
		Informe.SetAnchoCampo(VCampos, 7, 100)
		If Forma.ChkFiltro3.Checked Then
			Informe.SetAnchoCampo(VCampos, 8, 8)
			Informe.SetAnchoCampo(VCampos, 9, 242)
		End If

		StrSql = SqlDifFisico(Forma.GrupoReporte)



		PstrInforme = Forma.Informe.Titulo.Text
		PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
		If IntExpresado > 1 Then
			PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		End If
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)
		Informe.Horizontal(False)

		If Forma.ChkFiltro3.Checked Then
			Informe.Horizontal(True)
		End If

		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		'If PGrupoReporte.MuestraDetalle("Documento") Then

		Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		'End If

		Informe.LlenarArr(VCampos(3), "SALDO", "SALDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "FISICO", "FISICO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "DIFERENCIA", "DIFERENCIA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "VR UNITARIO", "VrUni", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(7), "COSTO", "COSTO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		If Forma.ChkFiltro3.Checked Then
			Informe.LlenarArr(VCampos(8), "", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(9), "OBSERVACIONES", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End If




		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
		Dim I As Integer
		Dim J As Integer
		For J = 1 To PGrupoReporte.VUltimo
			I = PGrupoReporte.VUltimo - J + 1
			LlenarCamposGrupoDifFisico(Informe, PGrupoReporte, I, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next J

		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(2), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "Saldo", "TSAldo", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
		Informe.LlenarArr(VCampos(4), "Fisico", "tFisico", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
		Informe.LlenarArr(VCampos(5), "Diferencia", "TDiferencia", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
		Informe.LlenarArr(VCampos(6), "Valor", "TVlrUni", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(7), "Costo", "TCosto", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

		Informe.CrearTotal("Total", 5, Informe.ACampos)

		Informe.MostrarInformeScript()
	End Sub

	Public Function SqlDifFisico(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim proceso As New CL_FuncionesInv()

		proceso.CalcularDiferenciasFisico(1, Forma.ChkFiltro1.Checked)

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)
		RelProducto.BolRelacion = True


		StrCondicion = " Where TblFisicoInf.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		'StrCondicion = StrCondicion & " And TblFisico.IntAno = " & Cl_VariablesGlobales.AgnoActual
		'StrCondicion = StrCondicion & " And TblFisico.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual
		'StrCondicion = " Where TblFisicoInf.IntDiferencia <>0 " & vbCrLf
		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf



		Strsql = "Select IntEmpresa" & vbCrLf
		Strsql += ",Sum(TblFisicoInf.IntExistencia) As Fisico" & vbCrLf
		Strsql += ",Sum(TblFisicoInf.IntKardex) As Saldo" & vbCrLf
		Strsql += ",Sum(TblFisicoInf.IntDiferencia) As Diferencia" & vbCrLf
		Strsql += ",Sum(TblFisicoInf.IntCosto) As Valor" & vbCrLf
		Strsql += ",Sum(TblFisicoInf.IntCosto * TblFisicoInf.IntDiferencia) As Costo" & vbCrLf
		'Strsql += ",Sum(TblProductos.IntUltimoCosto * TblFisicoInf.IntDiferencia) As Costo"
		If Forma.ChkFiltro3.Checked Then
			Strsql += ",StrObservaciones As Observacion" & vbCrLf
		End If


		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "FROM TblFisicoInf " & vbCrLf

		Strsql = Strsql & EvaluarRelaciones() & vbCrLf
		Strsql = Strsql & StrCondicion & vbCrLf
		Select Case Forma.RgTipo1.SelectedIndex
			Case 0
				Strsql += "And Intdiferencia > 0" & vbCrLf

			Case 1
				Strsql += "And Intdiferencia < 0" & vbCrLf
		End Select
		'If Forma.ChkFiltro1.Checked Then
		'Strsql += "And IntExistencia > 0" & vbCrLf
		'End If
		If Forma.ChkFiltro2.Checked Then
			Strsql += "And Intdiferencia <> 0" & vbCrLf
		End If

		Strsql += "GROUP BY IntEmpresa" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
		If Forma.ChkFiltro3.Checked Then
			Strsql += ",StrObservaciones" & vbCrLf
		End If


		Return Strsql

	End Function
	Private Sub LlenarCamposGrupoDifFisico(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)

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
				Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(3), "Saldo", "Saldo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
				Informe.LlenarArr(VCampos(4), "Fisico", "Fisico" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
				Informe.LlenarArr(VCampos(5), "Diferencia", "Diferencia" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
				Informe.LlenarArr(VCampos(6), "VALOR", "VALOR" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(7), "Costo", "Costo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				If Forma.ChkFiltro3.Checked And StrCampo = "Producto" Then
					Informe.LlenarArr(VCampos(9), "Observacion", "Observacion" & PintNivel, PintArr, PintAlto, 1, 0, 3, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
				End If
		End Select
		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
	End Sub


	Private Sub ImprimirKardex(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String

		Try
			Forma.GrupoReporte.ValidaGrupos()
			Dim VCampos(40) As Cl_VariablesGlobales.CamposInf

			If Forma.ChkFiltro1.Checked Then
				VCampos(1).Izquierda = 400
				VCampos(1).Ancho = 100
				Informe.SetAnchoCampo(VCampos, 2, 0)
				Informe.SetAnchoCampo(VCampos, 3, 0)
				Informe.SetAnchoCampo(VCampos, 4, 100)
				Informe.SetAnchoCampo(VCampos, 5, 0)
				Informe.SetAnchoCampo(VCampos, 6, 0)
				Informe.SetAnchoCampo(VCampos, 7, 100)
				Informe.SetAnchoCampo(VCampos, 8, 0)
				Informe.SetAnchoCampo(VCampos, 9, 0)
				Informe.SetAnchoCampo(VCampos, 10, 100)
				Informe.SetAnchoCampo(VCampos, 11, 0)
				Informe.SetAnchoCampo(VCampos, 12, 0)

				VCampos(20).Izquierda = 400
				Informe.SetAnchoCampo(VCampos, 21, 100)
				Informe.SetAnchoCampo(VCampos, 22, 100)
				Informe.SetAnchoCampo(VCampos, 23, 100)
				Informe.SetAnchoCampo(VCampos, 24, 100)


				VCampos(31).Izquierda = 0
				Informe.SetAnchoCampo(VCampos, 31, 100)
				Informe.SetAnchoCampo(VCampos, 32, 300)


				VCampos(35).Izquierda = 0
				Informe.SetAnchoCampo(VCampos, 35, 60)
				Informe.SetAnchoCampo(VCampos, 36, 50)
				Informe.SetAnchoCampo(VCampos, 37, 210)
				Informe.SetAnchoCampo(VCampos, 38, 55)
				Informe.SetAnchoCampo(VCampos, 39, 55)
			Else
				VCampos(1).Izquierda = 280
				VCampos(1).Ancho = 40
				Informe.SetAnchoCampo(VCampos, 2, 70)
				Informe.SetAnchoCampo(VCampos, 3, 80)
				Informe.SetAnchoCampo(VCampos, 4, 40)
				Informe.SetAnchoCampo(VCampos, 5, 70)
				Informe.SetAnchoCampo(VCampos, 6, 80)
				Informe.SetAnchoCampo(VCampos, 7, 40)
				Informe.SetAnchoCampo(VCampos, 8, 70)
				Informe.SetAnchoCampo(VCampos, 9, 80)
				Informe.SetAnchoCampo(VCampos, 10, 40)
				Informe.SetAnchoCampo(VCampos, 11, 70)
				Informe.SetAnchoCampo(VCampos, 12, 80)

				VCampos(20).Izquierda = 280
				Informe.SetAnchoCampo(VCampos, 21, 190)
				Informe.SetAnchoCampo(VCampos, 22, 190)
				Informe.SetAnchoCampo(VCampos, 23, 190)
				Informe.SetAnchoCampo(VCampos, 24, 190)


				VCampos(31).Izquierda = 0
				Informe.SetAnchoCampo(VCampos, 31, 100)
				Informe.SetAnchoCampo(VCampos, 32, 150)


				VCampos(35).Izquierda = 0
				Informe.SetAnchoCampo(VCampos, 35, 60)
				Informe.SetAnchoCampo(VCampos, 36, 50)
				Informe.SetAnchoCampo(VCampos, 37, 60)
				Informe.SetAnchoCampo(VCampos, 38, 55)
				Informe.SetAnchoCampo(VCampos, 39, 55)

			End If
			StrSql = SqlKardex(Forma.GrupoReporte, Cl_VariablesGlobales.IntCostoxLote, False)

			'If RelProducto.BolMuestra = False Then
			If PGrupoReporte.MuestraDetalle("Producto") = False Then
				'If RelProducto.BolRelacion = False Then
				Cl_FuncionesForms.MensajeAdvertencia("En este informe es necesario Incluir el Producto")


				Exit Sub

			End If

			PstrInforme = Forma.Informe.Titulo.Text
			PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			If IntExpresado > 1 Then
				PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
			End If
			PstrInforme = UCase(PstrInforme)
			PstrCaracteristicas = UCase(PstrCaracteristicas)

			Informe.CrearInforme(StrSql, PstrInforme)
			If Forma.ChkFiltro1.Checked = False Then
				Informe.Horizontal(True)
			End If



			Array.Resize(Informe.ACampos, 0)
			PintAlto = 15
			PintArr = 82




			'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento") Then
			If PGrupoReporte.MuestraDetalle("Documento") Then

				Informe.LlenarArr(VCampos(35), "FECHA", "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(36), "TR", "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(37), "DOCUM", "DOCUM", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(38), "DOCREF", "DOCREF", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(39), "PEDIDO", "PEDIDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				'Informe.LlenarArr(VCampos(38), "", "Espacio1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Else
				Informe.LlenarArr(VCampos(31), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(32), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

			End If
			Informe.LlenarArr(VCampos(21), "SALDO INICIAL", "SINICIAL", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(22), "ENTRADAS", "ENTRADAS", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(23), "SALIDAS", "SALIDAS", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(24), "SALDO FINAL", "SFINAL", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			PintArr = 97
			Informe.LlenarArr(VCampos(1), "Cant.", "CantI", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(2), "V.Unit", "VUnitI", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(3), "V.Total", "VTotalI", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(4), "Cant.", "CantE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(5), "V.Unit", "VUnitE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(6), "V.Total", "VTotalE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(7), "Cant.", "CantS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(8), "V.Unit", "VUnitS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(9), "V.Total", "VTotalS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(10), "Cant.", "CantF", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(11), "V.Unit", "VUnitF", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(12), "V.Total", "VTotalF", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




			Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
			Informe.StrScript += "Private Valor As Decimal = 0" & vbCrLf
			Informe.StrScript += "Private VGEntradas As Decimal = 0" & vbCrLf
			Informe.StrScript += "Private VGVTEntradas As Decimal = 0" & vbCrLf
			Informe.StrScript += "Private VGSalidas As Decimal = 0" & vbCrLf
			Informe.StrScript += "Private VGVTSalidas As Decimal = 0" & vbCrLf
			Informe.StrScript += "Private VGSaldoII As Decimal = 0" & vbCrLf
			Informe.StrScript += "Private VGVTSaldoII As Decimal = 0" & vbCrLf
			Informe.StrScript += "Private VGSaldoFF As Decimal = 0" & vbCrLf
			Informe.StrScript += "Private VGVTSaldoFF As Decimal = 0" & vbCrLf
			Dim i As Integer
			Dim J As Integer
			For J = 1 To PGrupoReporte.VUltimo
				i = PGrupoReporte.VUltimo - J + 1
				LlenarCamposGrupoKardex(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
			Next J

			Dim PintNivel As Integer = 0
			Dim Pbolnegrilla As Boolean = True
			Dim Pborde As Integer = 0
			Array.Resize(Informe.ACampos, 0)
			PintArr = 10
			PintAlto = 15
			Informe.LlenarArr(VCampos(32), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

			Informe.LlenarArr(VCampos(1), "SaldoII", "SaldoII", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
			Informe.LlenarArr(VCampos(2), "VUSaldoII", "VUSaldoII", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
			Informe.LlenarArr(VCampos(3), "VTSaldoII", "VTSaldoII", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


			'Informe.LlenarArr(VCampos(4), "Entradas", "Entradas", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
			'Informe.LlenarArr(VCampos(5), "VUEntradas", "VUEntradas", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor1, False)
			'Informe.LlenarArr(VCampos(6), "VTEntradas", "VTEntradas", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			'Informe.LlenarArr(VCampos(7), "Salidas", "Salidas", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
			'Informe.LlenarArr(VCampos(8), "VUSalidas", "VUSalidas", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor1, False)
			'Informe.LlenarArr(VCampos(9), "VTSalidas", "VTSalidas", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

			Informe.LlenarArr(VCampos(10), "SaldoFF", "SaldoFF", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
			Informe.LlenarArr(VCampos(11), "VUSaldoFF", "VUSaldoFF", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
			Informe.LlenarArr(VCampos(12), "VTSaldoFF", "VTSaldoFF", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

			Informe.LlenarArr(VCampos(5), "VUEntradas", "VUEntradas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, Pbolnegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "VUEntradasImp" & PintNivel)
			Informe.StrScript += "Private Sub VUEntradasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
			Informe.StrScript += "  Try" & vbCrLf
			Informe.StrScript += "    Valor = 0" & vbCrLf
			Informe.StrScript += "       Valor = (VGVTEntradas / VGEntradas) " & vbCrLf
			Informe.StrScript += "  Catch ex As Exception" & vbCrLf
			Informe.StrScript += "       Valor = 0 " & vbCrLf
			Informe.StrScript += "  End Try" & vbCrLf
			Informe.StrScript += "  Sender.text = Valor.ToString(""n0"")" & vbCrLf
			Informe.StrScript += "End Sub" & vbCrLf


			Informe.LlenarArr(VCampos(4), "Entradas", "Entradas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, Pbolnegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "EntradasImp" & PintNivel)
			Informe.StrScript += "Private Sub EntradasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
			Informe.StrScript += "  Try" & vbCrLf
			Informe.StrScript += "    VGEntradas = Convert.ToDouble(Sender.text)" & vbCrLf
			Informe.StrScript += "  Catch ex As Exception" & vbCrLf
			Informe.StrScript += "    VGEntradas = 0" & vbCrLf
			Informe.StrScript += "  End Try" & vbCrLf
			Informe.StrScript += "End Sub" & vbCrLf

			Informe.LlenarArr(VCampos(6), "VTEntradas", "VTEntradas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, Pbolnegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "VTEntradasImp" & PintNivel)
			Informe.StrScript += "Private Sub VTEntradasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
			Informe.StrScript += "  Try" & vbCrLf
			Informe.StrScript += "    VGVTEntradas = Convert.ToDouble(Sender.text)" & vbCrLf
			Informe.StrScript += "  Catch ex As Exception" & vbCrLf
			Informe.StrScript += "    VGVTEntradas = 0" & vbCrLf
			Informe.StrScript += "  End Try" & vbCrLf
			Informe.StrScript += "End Sub" & vbCrLf




			Informe.LlenarArr(VCampos(8), "VUSalidas", "VUSalidas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, Pbolnegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "VUSalidasImp" & PintNivel)
			Informe.StrScript += "Private Sub VUSalidasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
			Informe.StrScript += "  Try" & vbCrLf
			Informe.StrScript += "    Valor = 0" & vbCrLf
			Informe.StrScript += "       Valor = (VGVTSalidas / VGSalidas) " & vbCrLf
			Informe.StrScript += "  Catch ex As Exception" & vbCrLf
			Informe.StrScript += "       Valor = 0 " & vbCrLf
			Informe.StrScript += "  End Try" & vbCrLf
			Informe.StrScript += "  Sender.text = Valor.ToString(""n0"")" & vbCrLf

			Informe.StrScript += "End Sub" & vbCrLf

			Informe.LlenarArr(VCampos(7), "Salidas", "Salidas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, Pbolnegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "SalidasImp" & PintNivel)
			Informe.StrScript += "Private Sub SalidasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
			Informe.StrScript += "  Try" & vbCrLf
			Informe.StrScript += "    VGSalidas = Convert.ToDouble(Sender.text)" & vbCrLf
			Informe.StrScript += "  Catch ex As Exception" & vbCrLf
			Informe.StrScript += "    VGSalidas = 0" & vbCrLf
			Informe.StrScript += "  End Try" & vbCrLf
			Informe.StrScript += "End Sub" & vbCrLf



			Informe.LlenarArr(VCampos(9), "VTSalidas", "VTSalidas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, Pbolnegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "VTSalidasImp" & PintNivel)
			Informe.StrScript += "Private Sub VTSalidasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
			Informe.StrScript += "  Try" & vbCrLf
			Informe.StrScript += "    VGVTSalidas = Convert.ToDouble(Sender.text)" & vbCrLf
			Informe.StrScript += "  Catch ex As Exception" & vbCrLf
			Informe.StrScript += "    VGVTSalidas = 0" & vbCrLf
			Informe.StrScript += "  End Try" & vbCrLf
			Informe.StrScript += "End Sub" & vbCrLf

			Informe.CrearTotal("Total", 5, Informe.ACampos)
			Informe.MostrarInformeScript()
		Catch ex As Exception
			Throw ex
		End Try
	End Sub
	Public Function SqlKardex(ByVal PGruponivel As GruposReporte, PCostoXLote As Byte, ByVal PBolDiferenciaFisicoFecha As Boolean) As String
		Dim Strsql As String
		Dim Strsql1 As String
		Dim Strsql2 As String
		Dim StrGrupox As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)
		'EvaluarCamposKardex(PGruponivel)
		PTransaccion.BolRelacion = True
		RelProducto.BolRelacion = True
		'RelLote1.BolRelacion = True



		StrCondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		If Forma.Intervalo1.OptIntervalo.EditValue = "Periodo" Then
			StrCondicion += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			StrCondicion += "And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

		Else


			StrCondicion += "And TblDocumentos.DatFecha >= '" & Forma.Intervalo1.FechaI.DateTime.Date & "'" & vbCrLf
			StrCondicion += "And TblDocumentos.DatFecha <= '" & Forma.Intervalo1.FechaF.DateTime.Date & "'" & vbCrLf

		End If
		StrCondicion += "And TblProductos.intKardex = 1" & vbCrLf
		StrCondicion += "And TblTransacciones.IntTipoTransaccion in (0,1,4,20)" & vbCrLf
		StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion & vbCrLf




		Strsql1 = "Select * From (Select TblDetalleDocumentos.IntEmpresa" & vbCrLf
		Strsql1 += ",TblDetalleDocumentos.StrProducto " & vbCrLf
		If PCostoXLote = 1 Then
			Strsql1 += ",TblDetalleDocumentos.StrLote " & vbCrLf
		End If
		If Cl_VariablesGlobales.CostoXBodega = 1 Then
			Strsql1 += ",TblDetalleDocumentos.IntBodega" & vbCrLf
		End If
		
		Strsql1 += ",TblDetalleDocumentos.StrSerie" & vbCrLf
		Strsql1 += ",TblDetalleDocumentos.StrSerie1" & vbCrLf
		Strsql1 += ",(TblDetalleDocumentos.IntSaldoI) as SaldoII" & vbCrLf
		Strsql1 += ",(TblDetalleDocumentos.IntVUSaldoI) as VUSaldoII" & vbCrLf
		Strsql1 += ",(TblDetalleDocumentos.IntSaldoI * TblDetalleDocumentos.IntVUSaldoI) as VTSaldoII" & vbCrLf
		Strsql1 += ",ROW_NUMBER() Over (partition by  TblDetalleDocumentos.StrProducto" & vbCrLf
		If PCostoXLote = 1 Then
			Strsql1 += ",TblDetalleDocumentos.StrLote"
		End If
		If Cl_VariablesGlobales.CostoXBodega = 1 Then
			Strsql1 += ",TblDetalleDocumentos.IntBodega" & vbCrLf
		End If
		

		Strsql1 += Cl_FuncionesBD.GetOrdenKardex(True) & vbCrLf
		Strsql1 += ")  NroReg" & vbCrLf
		Strsql1 += "FROM QryDetalleDocumentosCosto as TblDetalleDocumentos" & vbCrLf
		Strsql1 += "inner join TblDocumentos on TblDetalleDocumentos.IntEmpresa = tblDocumentos.intEmpresa And TblDetalleDocumentos.IntTransaccion = tblDocumentos.intTransaccion And TblDetalleDocumentos.IntDocumento = tblDocumentos.intDocumento" & vbCrLf

		Strsql1 += EvaluarRelaciones() & vbCrLf
		Strsql1 += StrCondicion & vbCrLf

		Strsql1 += ") Q" & vbCrLf
		Strsql1 += "Where nroreg = 1" & vbCrLf
		Cl_FuncionesBD.ActualizaConsulta("QryK1" & Cl_VariablesGlobales.Usuario.Usuario, Strsql1)


		Strsql2 = "Select * From (Select TblDetalleDocumentos.IntEmpresa" & vbCrLf
		Strsql2 += ",TblProductos.StrLinea " & vbCrLf
		Strsql2 += ",TblProductos.StrGrupo " & vbCrLf
		Strsql2 += ",TblDetalleDocumentos.StrProducto " & vbCrLf
		If PCostoXLote = 1 Then
			Strsql2 += ",TblDetalleDocumentos.StrLote " & vbCrLf
		End If
		'Strsql2 += ",TblDetalleDocumentos.IntBodega" & vbCrLf
		If Cl_VariablesGlobales.CostoXBodega = 1 Then
			Strsql2 += ",TblDetalleDocumentos.IntBodega" & vbCrLf
		End If
		Strsql2 += ",TblDetalleDocumentos.StrSerie" & vbCrLf
		Strsql2 += ",TblDetalleDocumentos.StrSerie1" & vbCrLf
		Strsql2 += ",(TblDetalleDocumentos.IntSaldoF) as SaldoFF" & vbCrLf
		Strsql2 += ",(TblDetalleDocumentos.IntVUSaldoF) as VUSaldoFF" & vbCrLf
		Strsql2 += ",(TblDetalleDocumentos.IntSaldoF * TblDetalleDocumentos.IntVUSaldoF) as VTSaldoFF" & vbCrLf
		Strsql2 += ",ROW_NUMBER() Over (partition by  TblDetalleDocumentos.StrProducto" & vbCrLf
		If PCostoXLote = 1 Then
			Strsql2 += ",TblDetalleDocumentos.StrLote"
		End If
		'Strsql2 += ",TblDetalleDocumentos.IntBodega" & vbCrLf
		If Cl_VariablesGlobales.CostoXBodega = 1 Then
			Strsql2 += ",TblDetalleDocumentos.IntBodega" & vbCrLf
		End If


		Strsql2 += Cl_FuncionesBD.GetOrdenKardex(False, True) & vbCrLf
		Strsql2 += ")  NroReg" & vbCrLf
		Strsql2 += "FROM QryDetalleDocumentosCosto as TblDetalleDocumentos" & vbCrLf
		Strsql2 += "inner join TblDocumentos on TblDetalleDocumentos.IntEmpresa = tblDocumentos.intEmpresa And TblDetalleDocumentos.IntTransaccion = tblDocumentos.intTransaccion And TblDetalleDocumentos.IntDocumento = tblDocumentos.intDocumento" & vbCrLf
		Strsql2 += EvaluarRelaciones() & vbCrLf
		Strsql2 += StrCondicion & vbCrLf

		Strsql2 += ") Q" & vbCrLf
		Strsql2 += "Where nroreg = 1" & vbCrLf
		Cl_FuncionesBD.ActualizaConsulta("QryK2" & Cl_VariablesGlobales.Usuario.Usuario, Strsql2)


		StrGrupox = "TblDetalleDocumentos.IntEmpresa"
		StrGrupox += ",TblProductos.StrIdProducto"
		If PCostoXLote = 1 Then
			StrGrupox += ",TblDetalleDocumentos.StrLote"
		End If
		'StrGrupox += ",TblDetalleDocumentos.IntBodega"
		If Cl_VariablesGlobales.CostoXBodega = 1 Then
			StrGrupox += ",TblDetalleDocumentos.IntBodega"
		End If

		'StrGrupox += ",TblDetalleDocumentos.StrSerie"
		'StrGrupox += ",TblDetalleDocumentos.StrSerie1"
		StrGrupox += ",TblProductos.StrLinea"
		StrGrupox += ",TblProductos.StrGrupo"

		Strsql = "Select TblDetalleDocumentos.IntEmpresa" & vbCrLf
		'Strsql += ",TblDetalleDocumentos.StrProducto" & vbCrLf




		Strsql += ",Sum(TblDetalleDocumentos.IntSaldoI) as SaldoI" & vbCrLf
		Strsql += ",Sum(TblDetalleDocumentos.IntVUSaldoI) as VUSaldoI" & vbCrLf
		Strsql += ",Sum(TblDetalleDocumentos.IntSaldoI * TblDetalleDocumentos.IntVUSaldoI) as VTSaldoI" & vbCrLf

		Strsql += ",Sum(CASE TblTransacciones.intTipoTransaccion When 1 THEN TblDetalleDocumentos.IntCantidad  ELSE 0 END) AS Entradas" & vbCrLf
		Strsql += ",Sum(CASE When (TblTransacciones.intTipoTransaccion = 20 or TblTransacciones.intTipoTransaccion = 4) THEN TblDetalleDocumentos.IntCantidad  ELSE 0 END) AS Salidas" & vbCrLf



		Strsql += ",Sum(CASE TblTransacciones.intTipoTransaccion When 1 THEN TblDetalleDocumentos.IntValorUnitarioW  ELSE 0 END) AS VuEntradas" & vbCrLf
		Strsql += ",Sum(CASE When (TblTransacciones.intTipoTransaccion = 20 or TblTransacciones.intTipoTransaccion = 4) THEN TblDetalleDocumentos.IntValorUnitarioW  ELSE 0 END) AS VUSalidas" & vbCrLf

		Strsql += ",Sum(CASE TblTransacciones.intTipoTransaccion When 1 THEN TblDetalleDocumentos.IntCantidad * TblDetalleDocumentos.IntValorUnitarioW  ELSE 0 END) AS VTEntradas" & vbCrLf
		'Strsql += ",Sum(CASE TblTransacciones.intTipoTransaccion When 20 THEN TblDetalleDocumentos.IntCantidad * TblDetalleDocumentos.IntValorUnitarioW  ELSE 0 END) AS VTSalidas" & vbCrLf
		Strsql += ",Sum(CASE When (TblTransacciones.intTipoTransaccion = 20 or TblTransacciones.intTipoTransaccion = 4) THEN TblDetalleDocumentos.IntCantidad * TblDetalleDocumentos.IntValorUnitarioW  ELSE 0 END) AS VTSalidas" & vbCrLf







		'Strsql += ",Sum(TblDetalleDocumentos.IntCantidad) as Entradas" & vbCrLf
		'Strsql += ",Sum(TblDetalleDocumentos.IntVrUnitarioW) as VuEntradas" & vbCrLf
		'Strsql += ",Sum(TblDetalleDocumentos.IntCantidad * TblDetalleDocumentos.IntVrUnitarioW) as VTEntradas" & vbCrLf

		'Strsql += ",Sum(TblDetalleDocumentos.IntSalidas) as Salidas" & vbCrLf
		'Strsql += ",Sum(TblDetalleDocumentos.IntVUSalidas) as VUSalidas" & vbCrLf
		'Strsql += ",Sum(TblDetalleDocumentos.IntSalidas * TblDetalleDocumentos.IntVUSalidas) as VTSalidas" & vbCrLf

		Strsql += ",Sum(TblDetalleDocumentos.IntSaldoF) SaldoF" & vbCrLf
		Strsql += ",Sum(TblDetalleDocumentos.IntVUSaldoF) as VuSaldoF" & vbCrLf
		Strsql += ",Sum(TblDetalleDocumentos.IntSaldoF * TblDetalleDocumentos.IntVUSaldoF) as VTSaldoF" & vbCrLf
		'If PDocumento.BolRelacion = True Then
		If BolDocumento = True Then
			StrGrupox = "TblDetalleDocumentos.IntEmpresa" & Cl_Informes.SelectGNiv(Forma.GrupoReporte, 1)
		Else
			StrGrupox = "TblDetalleDocumentos.IntEmpresa" & Cl_Informes.SelectGNiv(Forma.GrupoReporte, 0)
		End If
		'StrGrupox += ",TblDetalleDocumentos.StrProducto"

		Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " & StrGrupox & " ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 THEN max(QryK1.SaldoII)  ELSE 0 END) AS SaldoII" & vbCrLf
		Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " & StrGrupox & " ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 THEN Max(QryK1.VUSaldoII)  ELSE 0 END) AS VUSaldoII" & vbCrLf
		Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " & StrGrupox & " ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 THEN Max(QryK1.VTSaldoII)  ELSE 0 END) AS VTSaldoII" & vbCrLf
		Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " & StrGrupox & " ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 THEN Max(QryK2.SaldoFF)  ELSE 0 END) AS SaldoFF" & vbCrLf
		Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " & StrGrupox & " ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 THEN Max(QryK2.VUSaldoFF)  ELSE 0 END) AS VUSaldoFF" & vbCrLf
		Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " & StrGrupox & " ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 THEN Max(QryK2.VTSaldoFF)  ELSE 0 END) AS VTSaldoFF" & vbCrLf



		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += " FROM QryDetalleDocumentosCosto as TblDetalleDocumentos " & vbCrLf
		Strsql += " inner join TblDocumentos on TblDetalleDocumentos.IntEmpresa = tblDocumentos.intEmpresa And TblDetalleDocumentos.IntTransaccion = tblDocumentos.intTransaccion And TblDetalleDocumentos.IntDocumento = tblDocumentos.intDocumento" & vbCrLf
		Strsql += " inner join QryK1" & Cl_VariablesGlobales.Usuario.Usuario & " As QryK1  on TblDetalleDocumentos.IntEmpresa = QryK1.intEmpresa and TblDetalleDocumentos.StrProducto = QryK1.StrProducto" & vbCrLf
		If PCostoXLote = 1 Then
			Strsql += "And TblDetalleDocumentos.StrLote = QryK1.StrLote "
		End If
		'Strsql += "And TblDetalleDocumentos.IntBodega = QryK1.intBodega " & vbCrLf
		If Cl_VariablesGlobales.CostoXBodega = 1 Then
			Strsql += "And TblDetalleDocumentos.IntBodega = QryK1.intBodega " & vbCrLf
		End If


		Strsql += "inner join QryK2" & Cl_VariablesGlobales.Usuario.Usuario & " As QryK2 on TblDetalleDocumentos.IntEmpresa = QryK2.intEmpresa and TblDetalleDocumentos.StrProducto = QryK2.StrProducto" & vbCrLf
		If PCostoXLote = 1 Then
			Strsql += "And TblDetalleDocumentos.StrLote = QryK2.StrLote "
		End If
		'Strsql += "And TblDetalleDocumentos.IntBodega = QryK2.intBodega " & vbCrLf
		If Cl_VariablesGlobales.CostoXBodega = 1 Then
			Strsql += "And TblDetalleDocumentos.IntBodega = QryK2.intBodega " & vbCrLf
		End If

		'Strsql += " inner join QryK1" & Cl_VariablesGlobales.Usuario.Usuario & " As QryK1  on TblDetalleDocumentos.IntEmpresa = QryK1.intEmpresa and TblDetalleDocumentos.StrProducto = QryK1.StrProducto And TblDetalleDocumentos.StrLote = QryK1.StrLote And TblDetalleDocumentos.IntBodega = QryK1.intBodega " & vbCrLf
		'Strsql += " inner join QryK2" & Cl_VariablesGlobales.Usuario.Usuario & " As QryK2 on TblDetalleDocumentos.IntEmpresa = QryK2.intEmpresa and TblDetalleDocumentos.StrProducto = QryK2.StrProducto And TblDetalleDocumentos.StrLote = QryK2.StrLote And TblDetalleDocumentos.IntBodega = QryK2.intBodega " & vbCrLf

		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += " GROUP BY TblDetalleDocumentos.IntEmpresa" & vbCrLf
		'Strsql += ",TblDetalleDocumentos.StrProducto" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf
		'Strsql += ",TblDetalleDocumentos.StrProducto"
		'If PDocumento.BolRelacion And PProducto.BolRelacion And PBodega.BolRelacion Then
		If BolDocumento And RelProducto.BolRelacion And RelBodega.BolRelacion Then
			Strsql += Cl_FuncionesBD.GetOrdenKardex(True) & vbCrLf
		End If
		Return Strsql

	End Function
	Private Sub LlenarCamposGrupoKardex(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)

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
				Informe.LlenarArr(VCampos(35), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(36), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(37), Campo(2), PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(38), Campo(7), PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(39), Campo(8), PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				'Informe.LlenarArr(VCampos(38), " ", "Espacio1" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

				Informe.LlenarArr(VCampos(1), "SaldoI", "SaldoI" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
				Informe.LlenarArr(VCampos(2), "VUSaldoI", "VUSaldoI" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(3), "VTSaldoI", "VTSaldoI" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


				Informe.LlenarArr(VCampos(4), "Entradas", "Entradas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
				Informe.LlenarArr(VCampos(5), "VUEntradas", "VUEntradas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(6), "VTEntradas", "VTEntradas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

				Informe.LlenarArr(VCampos(7), "Salidas", "Salidas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
				Informe.LlenarArr(VCampos(8), "VUSalidas", "VUSalidas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(9), "VTSalidas", "VTSalidas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

				Informe.LlenarArr(VCampos(10), "SaldoF", "SaldoF" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
				Informe.LlenarArr(VCampos(11), "VUSaldoF", "VUSaldoF" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(12), "VTSaldoF", "VTSaldoF" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)




			Case Else
				Informe.LlenarArr(VCampos(31), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(32), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				'Informe.LlenarArr(VCampos(1), "SaldoII", "SaldoII" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
				'Informe.LlenarArr(VCampos(2), "VUSaldoII", "VUSaldoII" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				'Informe.LlenarArr(VCampos(3), "VTSaldoII", "VTSaldoII" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

				'Informe.LlenarArr(VCampos(10), "SaldoFF", "SaldoFF" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
				'Informe.LlenarArr(VCampos(11), "VUSaldoFF", "VUSaldoFF" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				'Informe.LlenarArr(VCampos(12), "VTSaldoFF", "VTSaldoFF" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)



				Informe.LlenarArr(VCampos(2), "VUSaldoII", "VUSaldoII" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "VUSaldoIIImp" & PintNivel)
				Informe.StrScript += "Private Sub VUSaldoIIImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    Valor = 0" & vbCrLf
				Informe.StrScript += "       Valor = (VGVTSaldoII / VGSaldoII) " & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "       Valor = 0 " & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "  Sender.text = Valor.ToString(""n0"")" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf


				'Informe.LlenarArr(VCampos(1), "SaldoII", "SaldoII" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "SaldoIIImp" & PintNivel)
				Informe.LlenarArr(VCampos(1), "SaldoII", "SaldoII" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "SaldoIIImp" & PintNivel)
				Informe.StrScript += "Private Sub SaldoIIImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    VGSaldoII = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "    VGSaldoII = 0" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				'Informe.StrScript += "  Sender.Text = (VGSALDOii).ToString(""" & Cl_VariablesGlobales.FormatoICantidad & """)" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(3), "VTSaldoII", "VTSaldoII" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "VTSaldoIIImp" & PintNivel)
				Informe.StrScript += "Private Sub VTSaldoIIImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    VGVTSaldoII = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "    VGVTSaldoII = 0" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf






				Informe.LlenarArr(VCampos(11), "VUSaldoFF", "VUSaldoFF" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "VUSaldoFFImp" & PintNivel)
				Informe.StrScript += "Private Sub VUSaldoFFImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    Valor = 0" & vbCrLf
				Informe.StrScript += "       Valor = (VGVTSaldoFF / VGSaldoFF) " & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "       Valor = 0 " & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "  Sender.text = Valor.ToString(""n0"")" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf


				Informe.LlenarArr(VCampos(10), "SaldoFF", "SaldoFF" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "SaldoFFImp" & PintNivel)
				Informe.StrScript += "Private Sub SaldoFFImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    VGSaldoFF = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "    VGSaldoFF = 0" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(12), "VTSaldoFF", "VTSaldoFF" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "VTSaldoFFImp" & PintNivel)
				Informe.StrScript += "Private Sub VTSaldoFFImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    VGVTSaldoFF = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "    VGVTSaldoFF = 0" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf








				Informe.LlenarArr(VCampos(5), "VUEntradas", "VUEntradas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "VUEntradasImp" & PintNivel)
				Informe.StrScript += "Private Sub VUEntradasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    Valor = 0" & vbCrLf
				Informe.StrScript += "       Valor = (VGVTEntradas / VGEntradas) " & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "       Valor = 0 " & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "  Sender.text = Valor.ToString(""n0"")" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf


				Informe.LlenarArr(VCampos(4), "Entradas", "Entradas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "EntradasImp" & PintNivel)
				Informe.StrScript += "Private Sub EntradasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    VGEntradas = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "    VGEntradas = 0" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(6), "VTEntradas", "VTEntradas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "VTEntradasImp" & PintNivel)
				Informe.StrScript += "Private Sub VTEntradasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    VGVTEntradas = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "    VGVTEntradas = 0" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf




				Informe.LlenarArr(VCampos(8), "VUSalidas", "VUSalidas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "VUSalidasImp" & PintNivel)
				Informe.StrScript += "Private Sub VUSalidasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    Valor = 0" & vbCrLf
				Informe.StrScript += "       Valor = (VGVTSalidas / VGSalidas) " & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "       Valor = 0 " & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "  Sender.text = Valor.ToString(""n0"")" & vbCrLf

				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(7), "Salidas", "Salidas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "SalidasImp" & PintNivel)
				Informe.StrScript += "Private Sub SalidasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    VGSalidas = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "    VGSalidas = 0" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf



				Informe.LlenarArr(VCampos(9), "VTSalidas", "VTSalidas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "VTSalidasImp" & PintNivel)
				Informe.StrScript += "Private Sub VTSalidasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    VGVTSalidas = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "    VGVTSalidas = 0" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

		End Select










		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)


	End Sub




	Private Sub ImprimirMvto(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Try

			Forma.GrupoReporte.ValidaGrupos()
			Dim VCampos(40) As Cl_VariablesGlobales.CamposInf
			Forma.ChkFiltro1.Checked = True
			If Forma.ChkFiltro1.Checked Then
				VCampos(1).Izquierda = 400
				VCampos(1).Ancho = 100
				Informe.SetAnchoCampo(VCampos, 2, 0)
				Informe.SetAnchoCampo(VCampos, 3, 0)
				Informe.SetAnchoCampo(VCampos, 4, 100)
				Informe.SetAnchoCampo(VCampos, 5, 0)
				Informe.SetAnchoCampo(VCampos, 6, 0)
				Informe.SetAnchoCampo(VCampos, 7, 100)
				Informe.SetAnchoCampo(VCampos, 8, 0)
				Informe.SetAnchoCampo(VCampos, 9, 0)
				Informe.SetAnchoCampo(VCampos, 10, 100)
				Informe.SetAnchoCampo(VCampos, 11, 0)
				Informe.SetAnchoCampo(VCampos, 12, 0)

				VCampos(20).Izquierda = 400
				Informe.SetAnchoCampo(VCampos, 21, 100)
				Informe.SetAnchoCampo(VCampos, 22, 100)
				Informe.SetAnchoCampo(VCampos, 23, 100)
				Informe.SetAnchoCampo(VCampos, 24, 100)


				VCampos(31).Izquierda = 0
				Informe.SetAnchoCampo(VCampos, 31, 100)
				Informe.SetAnchoCampo(VCampos, 32, 300)


				VCampos(35).Izquierda = 0
				Informe.SetAnchoCampo(VCampos, 35, 60)
				Informe.SetAnchoCampo(VCampos, 36, 20)
				Informe.SetAnchoCampo(VCampos, 37, 210)
				Informe.SetAnchoCampo(VCampos, 38, 55)
				Informe.SetAnchoCampo(VCampos, 39, 55)
			Else
				VCampos(1).Izquierda = 250
				VCampos(1).Ancho = 50
				Informe.SetAnchoCampo(VCampos, 2, 70)
				Informe.SetAnchoCampo(VCampos, 3, 80)
				Informe.SetAnchoCampo(VCampos, 4, 50)
				Informe.SetAnchoCampo(VCampos, 5, 70)
				Informe.SetAnchoCampo(VCampos, 6, 80)
				Informe.SetAnchoCampo(VCampos, 7, 50)
				Informe.SetAnchoCampo(VCampos, 8, 70)
				Informe.SetAnchoCampo(VCampos, 9, 80)
				Informe.SetAnchoCampo(VCampos, 10, 50)
				Informe.SetAnchoCampo(VCampos, 11, 70)
				Informe.SetAnchoCampo(VCampos, 12, 80)

				VCampos(20).Izquierda = 250
				Informe.SetAnchoCampo(VCampos, 21, 200)
				Informe.SetAnchoCampo(VCampos, 22, 200)
				Informe.SetAnchoCampo(VCampos, 23, 200)
				Informe.SetAnchoCampo(VCampos, 24, 200)


				VCampos(31).Izquierda = 0
				Informe.SetAnchoCampo(VCampos, 31, 100)
				Informe.SetAnchoCampo(VCampos, 32, 150)


				VCampos(35).Izquierda = 0
				Informe.SetAnchoCampo(VCampos, 35, 60)
				Informe.SetAnchoCampo(VCampos, 36, 20)
				Informe.SetAnchoCampo(VCampos, 37, 60)
				Informe.SetAnchoCampo(VCampos, 38, 55)
				Informe.SetAnchoCampo(VCampos, 39, 55)

			End If









			StrSql = SqlMvto(Forma.GrupoReporte, 1)

			'If RelProducto.BolMuestra = False Then
			If PGrupoReporte.MuestraDetalle("Producto") = False Then
				'If RelProducto.BolRelacion = False Then
				Cl_FuncionesForms.MensajeAdvertencia("En este informe es necesario Seleccionar el Producto")
				Exit Sub
			End If
			PstrInforme = Forma.Informe.Titulo.Text
			PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			If IntExpresado > 1 Then
				PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
			End If
			PstrInforme = UCase(PstrInforme)
			PstrCaracteristicas = UCase(PstrCaracteristicas)

			Informe.CrearInforme(StrSql, PstrInforme)
			If Forma.ChkFiltro1.Checked = False Then
				Informe.Horizontal(True)
			End If



			Array.Resize(Informe.ACampos, 0)
			PintAlto = 15
			PintArr = 82




			'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento") Then
			If PGrupoReporte.MuestraDetalle("Documento") Then

				Informe.LlenarArr(VCampos(35), "FECHA", "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(36), "TR", "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(37), "DOCUM", "DOCUM", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(38), "DOCREF", "DOCREF", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(39), "PEDIDO", "PEDIDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				'Informe.LlenarArr(VCampos(38), "", "Espacio1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Else
				Informe.LlenarArr(VCampos(31), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(32), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

			End If
			Informe.LlenarArr(VCampos(21), "SALDO INICIAL", "SINICIAL", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(22), "ENTRADAS", "ENTRADAS", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(23), "SALIDAS", "SALIDAS", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(24), "SALDO FINAL", "SFINAL", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			PintArr = 97
			Informe.LlenarArr(VCampos(1), "Cant.", "CantI", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(2), "V.Unit", "VUnitI", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(3), "V.Total", "VTotalI", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(4), "Cant.", "CantE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(5), "V.Unit", "VUnitE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(6), "V.Total", "VTotalE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(7), "Cant.", "CantS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(8), "V.Unit", "VUnitS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(9), "V.Total", "VTotalS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(10), "Cant.", "CantF", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(11), "V.Unit", "VUnitF", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(12), "V.Total", "VTotalF", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, 15, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




			Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
			Informe.StrScript += "Private Valor As Decimal = 0" & vbCrLf
			Informe.StrScript += "Private VSaldoAnt As Decimal = 0" & vbCrLf
			Informe.StrScript += "Private VSaldoAntW As Decimal = 0" & vbCrLf
			Informe.StrScript += "Private VEntradas As Decimal = 0" & vbCrLf
			Informe.StrScript += "Private VSalidas As Decimal = 0" & vbCrLf
			Informe.StrScript += "Private VSaldo As Decimal = 0" & vbCrLf


			Informe.StrScript += "Private VGSaldoAnt As Decimal = 0" & vbCrLf
			Informe.StrScript += "Private VGEntradas As Decimal = 0" & vbCrLf
			Informe.StrScript += "Private VGSalidas As Decimal = 0" & vbCrLf
			Informe.StrScript += "Private VGSaldo As Decimal = 0" & vbCrLf

			'Informe.StrScript += "Private VGSaldoII As Decimal = 0" & vbCrLf
			'Informe.StrScript += "Private VGSaldoFF As Decimal = 0" & vbCrLf
			Dim i As Integer
			Dim J As Integer
			For J = 1 To PGrupoReporte.VUltimo
				i = PGrupoReporte.VUltimo - J + 1
				LlenarCamposGrupoMvto(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
			Next J

			Dim PintNivel As Integer = 0
			Dim Pbolnegrilla As Boolean = True
			Dim Pborde As Integer = 0
			Array.Resize(Informe.ACampos, 0)
			PintArr = 10
			PintAlto = 15


			'        Informe.CrearTotal("Total", 5, Informe.ACampos)
			Informe.MostrarInformeScript()
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	Public Function SqlMvto(ByVal PGruponivel As GruposReporte, PTipo As Byte) As String
		Dim Strsql As String
		Dim Strsql1 As String
		Dim StrGrupox As String
		Dim StrCondicionK1 As String
		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)
		'EvaluarCamposKardex(PGruponivel)
		PTransaccion.BolRelacion = True
		RelProducto.BolRelacion = True
		'RelLote.BolRelacion = True
		PTipo = 1



		StrCondicion = "Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicionK1 = "Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		If Forma.Intervalo1.OptIntervalo.EditValue = "Periodo" Then
			StrCondicion += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			StrCondicion += "And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

			StrCondicionK1 += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			StrCondicionK1 += "And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		Else
			StrCondicion += "And TblDocumentos.DatFecha >= '" & Forma.Intervalo1.FechaI.DateTime.Date & "'" & vbCrLf
			StrCondicion += "And TblDocumentos.DatFecha <= '" & Forma.Intervalo1.FechaF.DateTime.Date & "'" & vbCrLf

			StrCondicionK1 += "And TblDocumentos.IntAno = " & Cl_FuncionesFecha.Ano4(Forma.Intervalo1.FechaI.DateTime.Date) & vbCrLf
			StrCondicionK1 += "And TblDocumentos.IntPeriodo = " & Cl_FuncionesFecha.Mes(Forma.Intervalo1.FechaI.DateTime.Date) & vbCrLf

		End If
		StrCondicion += "And TblProductos.intKardex = 1" & vbCrLf
		StrCondicion += "And TblTransacciones.IntTipoTransaccion in (0,1,4,20)" & vbCrLf
		StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion & vbCrLf







		StrCondicionK1 += "And TblProductos.intKardex = 1" & vbCrLf
		StrCondicionK1 += "And TblTransacciones.IntTipoTransaccion in (0)" & vbCrLf

		StrCondicionK1 = StrCondicionK1 & Forma.GrupoReporte.GetCondicion & vbCrLf


		Strsql1 = "Select * From (Select TblDetalleDocumentos.IntEmpresa" & vbCrLf
		Strsql1 += ",TblDetalleDocumentos.StrProducto " & vbCrLf
		If PTipo = 1 Then
			Strsql1 += ",TblDetalleDocumentos.StrLote " & vbCrLf
		End If

		Strsql1 += ",TblDetalleDocumentos.IntBodega" & vbCrLf

		Strsql1 += ",TblDetalleDocumentos.StrSerie" & vbCrLf
		Strsql1 += ",TblDetalleDocumentos.StrSerie1" & vbCrLf
		Strsql1 += ",(TblDetalleDocumentos.IntSaldoI) as SaldoII" & vbCrLf
		Strsql1 += ",ROW_NUMBER() Over (partition by  TblDetalleDocumentos.StrProducto" & vbCrLf
		If PTipo = 1 Then
			Strsql1 += ",TblDetalleDocumentos.StrLote " & vbCrLf
		End If
		Strsql1 += ",TblDetalleDocumentos.IntBodega" & vbCrLf
		Strsql1 += Cl_FuncionesBD.GetOrdenKardex(True) & vbCrLf
		Strsql1 += ")  NroReg" & vbCrLf
		Strsql1 += "FROM QryDetalleDocumentosInv as TblDetalleDocumentos" & vbCrLf
		Strsql1 += "inner join TblDocumentos on TblDetalleDocumentos.IntEmpresa = tblDocumentos.intEmpresa And TblDetalleDocumentos.IntTransaccion = tblDocumentos.intTransaccion And TblDetalleDocumentos.IntDocumento = tblDocumentos.intDocumento" & vbCrLf

		Strsql1 += EvaluarRelaciones() & vbCrLf
		Strsql1 += StrCondicionK1 & vbCrLf
		Strsql1 += "And TblTransacciones.IntTipoTransaccion in (0)" & vbCrLf

		Strsql1 += ") Q" & vbCrLf
		Strsql1 += "Where nroreg = 1" & vbCrLf
		Cl_FuncionesBD.ActualizaConsulta("QryK1" & Cl_VariablesGlobales.Usuario.Usuario, Strsql1)


		StrGrupox = "TblDetalleDocumentos.IntEmpresa"
		StrGrupox += ",TblProductos.StrIdProducto"
		If PTipo = 1 Then
			Strsql1 += ",TblDetalleDocumentos.StrLote " & vbCrLf
		End If
		StrGrupox += ",TblDetalleDocumentos.IntBodega"


		'StrGrupox += ",TblDetalleDocumentos.StrSerie"
		'StrGrupox += ",TblDetalleDocumentos.StrSerie1"
		StrGrupox += ",TblProductos.StrLinea"
		StrGrupox += ",TblProductos.StrGrupo"







		Strsql = "Select TblDetalleDocumentos.IntEmpresa" & vbCrLf


		Strsql += ",Sum(CASE TblTransacciones.intTipoTransaccion When 0 THEN TblDetalleDocumentos.IntCantidad  ELSE 0 END) AS SaldoI" & vbCrLf
		Strsql += ",Sum(CASE TblTransacciones.intTipoTransaccion When 1 THEN TblDetalleDocumentos.IntCantidad  ELSE 0 END) AS Entradas" & vbCrLf
		Strsql += ",Sum(CASE When (TblTransacciones.intTipoTransaccion in (4,20)) THEN TblDetalleDocumentos.IntCantidad  ELSE 0 END) AS Salidas" & vbCrLf

		If BolDocumento = True Then
			StrGrupox = "TblDetalleDocumentos.IntEmpresa" & Cl_Informes.SelectGNiv(Forma.GrupoReporte, 1)
		Else
			StrGrupox = "TblDetalleDocumentos.IntEmpresa" & Cl_Informes.SelectGNiv(Forma.GrupoReporte, 0)
		End If
		'StrGrupox += ",TblDetalleDocumentos.StrProducto"

		' [756989] Se cambia para que muestre correctamente los saldos cuando se tienen lotes con varias tallas o colores
		'ojo es necesario seleccionar el lote, problemas de agrupado
		'Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " & StrGrupox & " ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 THEN min(QryK1.SaldoII)  ELSE 0 END) AS SaldoII" & vbCrLf
		Strsql += ",Sum(CASE TblTransacciones.intTipoTransaccion When 0 THEN TblDetalleDocumentos.IntSaldoI  ELSE 0 END) AS SaldoII" & vbCrLf

		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "FROM QryDetalleDocumentosInv as TblDetalleDocumentos " & vbCrLf
		Strsql += "inner join TblDocumentos on TblDetalleDocumentos.IntEmpresa = tblDocumentos.intEmpresa And TblDetalleDocumentos.IntTransaccion = tblDocumentos.intTransaccion And TblDetalleDocumentos.IntDocumento = tblDocumentos.intDocumento" & vbCrLf
		Strsql += "Left join QryK1" & Cl_VariablesGlobales.Usuario.Usuario & " As QryK1  on TblDetalleDocumentos.IntEmpresa = QryK1.intEmpresa and TblDetalleDocumentos.StrProducto = QryK1.StrProducto" & vbCrLf
		If PTipo = 1 Then
			Strsql += "And TblDetalleDocumentos.StrLote = QryK1.StrLote "
		End If
		Strsql += "And TblDetalleDocumentos.IntBodega = QryK1.intBodega " & vbCrLf


		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf

		Strsql += " GROUP BY TblDetalleDocumentos.IntEmpresa" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
		If Cl_FuncionesBD.GetEmpresaCampoByte("IntProcesaPEntradas") = 0 Then
			Strsql += ",TblDocumentos.DatFechaGra" & vbCrLf
		End If
		If Cl_VariablesGlobales.IntCostoxLote = 1 Then
			Strsql += ",TblDetalleDocumentos.StrLote" & vbCrLf
		End If
		If BolDocumento And RelProducto.BolRelacion And RelBodega.BolRelacion Then
			Strsql += Cl_FuncionesBD.GetOrdenKardex(True) & vbCrLf
		End If
		Return Strsql

	End Function
	Public Function xSqlMvto(ByVal PGruponivel As GruposReporte, PTipo As Byte) As String
		Dim Strsql As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)
		'EvaluarCamposKardex(PGruponivel)
		PTransaccion.BolRelacion = True
		RelProducto.BolRelacion = True
		RelLote.BolRelacion = True



		StrCondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		If Forma.Intervalo1.OptIntervalo.EditValue = "Periodo" Then
			StrCondicion += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			StrCondicion += "And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

		Else


			StrCondicion += "And TblDocumentos.DatFecha >= '" & Forma.Intervalo1.FechaI.DateTime.Date & "'" & vbCrLf
			StrCondicion += "And TblDocumentos.DatFecha <= '" & Forma.Intervalo1.FechaF.DateTime.Date & "'" & vbCrLf

		End If
		StrCondicion += "And TblProductos.intKardex = 1" & vbCrLf
		StrCondicion += "And TblTransacciones.IntTipoTransaccion in (0,1,4,20)" & vbCrLf
		StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion & vbCrLf











		Strsql = "Select TblDetalleDocumentos.IntEmpresa" & vbCrLf


		Strsql += ",Sum(CASE TblTransacciones.intTipoTransaccion When 0 THEN TblDetalleDocumentos.IntCantidad  ELSE 0 END) AS SaldoI" & vbCrLf
		Strsql += ",Sum(CASE TblTransacciones.intTipoTransaccion When 1 THEN TblDetalleDocumentos.IntCantidad  ELSE 0 END) AS Entradas" & vbCrLf
		Strsql += ",Sum(CASE When (TblTransacciones.intTipoTransaccion in (4,20)) THEN TblDetalleDocumentos.IntCantidad  ELSE 0 END) AS Salidas" & vbCrLf

		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += " FROM QryDetalleDocumentosInv as TblDetalleDocumentos " & vbCrLf
		Strsql += " inner join TblDocumentos on TblDetalleDocumentos.IntEmpresa = tblDocumentos.intEmpresa And TblDetalleDocumentos.IntTransaccion = tblDocumentos.intTransaccion And TblDetalleDocumentos.IntDocumento = tblDocumentos.intDocumento" & vbCrLf

		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += " GROUP BY TblDetalleDocumentos.IntEmpresa" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf
		If BolDocumento And RelProducto.BolRelacion And RelBodega.BolRelacion Then
			Strsql += Cl_FuncionesBD.GetOrdenKardex(True) & vbCrLf
		End If
		Return Strsql

	End Function
	Public Function XSqlMvtoKardex(ByVal PGruponivel As GruposReporte, PTipo As Byte) As String
		Dim Strsql As String
		Dim Strsql1 As String
		Dim Strsql2 As String
		Dim StrGrupox As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)
		'EvaluarCamposKardex(PGruponivel)
		PTransaccion.BolRelacion = True
		RelProducto.BolRelacion = True
		'RelLote1.BolRelacion = True



		StrCondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		If Forma.Intervalo1.OptIntervalo.EditValue = "Periodo" Then
			StrCondicion += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			StrCondicion += "And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

		Else


			StrCondicion += "And TblDocumentos.DatFecha >= '" & Forma.Intervalo1.FechaI.DateTime.Date & "'" & vbCrLf
			StrCondicion += "And TblDocumentos.DatFecha <= '" & Forma.Intervalo1.FechaF.DateTime.Date & "'" & vbCrLf

		End If
		StrCondicion += "And TblProductos.intKardex = 1" & vbCrLf
		StrCondicion += "And TblTransacciones.IntTipoTransaccion in (0,1,4,20)" & vbCrLf
		StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion & vbCrLf




		Strsql1 = "Select * From (Select TblDetalleDocumentos.IntEmpresa" & vbCrLf
		Strsql1 += ",TblDetalleDocumentos.StrProducto " & vbCrLf
		If PTipo = 1 Then
			Strsql1 += ",TblDetalleDocumentos.StrLote " & vbCrLf
			Strsql1 += ",TblDetalleDocumentos.IntBodega" & vbCrLf
		End If
		Strsql1 += ",TblDetalleDocumentos.StrSerie" & vbCrLf
		Strsql1 += ",TblDetalleDocumentos.StrSerie1" & vbCrLf
		Strsql1 += ",(TblDetalleDocumentos.IntSaldoI) as SaldoII" & vbCrLf
		Strsql1 += ",(TblDetalleDocumentos.IntVUSaldoI) as VUSaldoII" & vbCrLf
		Strsql1 += ",(TblDetalleDocumentos.IntSaldoI * TblDetalleDocumentos.IntVUSaldoI) as VTSaldoII" & vbCrLf
		Strsql1 += ",ROW_NUMBER() Over (partition by  TblDetalleDocumentos.StrProducto" & vbCrLf
		If PTipo = 1 Then
			Strsql1 += ",TblDetalleDocumentos.StrLote"
			Strsql1 += ",TblDetalleDocumentos.IntBodega" & vbCrLf
		End If

		Strsql1 += Cl_FuncionesBD.GetOrdenKardex(True) & vbCrLf
		Strsql1 += ")  NroReg" & vbCrLf
		Strsql1 += "FROM QryDetalleDocumentosInv as TblDetalleDocumentos" & vbCrLf
		Strsql1 += "inner join TblDocumentos on TblDetalleDocumentos.IntEmpresa = tblDocumentos.intEmpresa And TblDetalleDocumentos.IntTransaccion = tblDocumentos.intTransaccion And TblDetalleDocumentos.IntDocumento = tblDocumentos.intDocumento" & vbCrLf

		Strsql1 += EvaluarRelaciones() & vbCrLf
		Strsql1 += StrCondicion & vbCrLf

		Strsql1 += ") Q" & vbCrLf
		Strsql1 += "Where nroreg = 1" & vbCrLf
		Cl_FuncionesBD.ActualizaConsulta("QryK1" & Cl_VariablesGlobales.Usuario.Usuario, Strsql1)


		Strsql2 = "Select * From (Select TblDetalleDocumentos.IntEmpresa" & vbCrLf
		Strsql2 += ",TblProductos.StrLinea " & vbCrLf
		Strsql2 += ",TblProductos.StrGrupo " & vbCrLf
		Strsql2 += ",TblDetalleDocumentos.StrProducto " & vbCrLf
		If PTipo = 1 Then
			Strsql2 += ",TblDetalleDocumentos.StrLote " & vbCrLf
			Strsql2 += ",TblDetalleDocumentos.IntBodega" & vbCrLf
		End If
		Strsql2 += ",TblDetalleDocumentos.StrSerie" & vbCrLf
		Strsql2 += ",TblDetalleDocumentos.StrSerie1" & vbCrLf
		Strsql2 += ",(TblDetalleDocumentos.IntSaldoF) as SaldoFF" & vbCrLf
		Strsql2 += ",(TblDetalleDocumentos.IntVUSaldoF) as VUSaldoFF" & vbCrLf
		Strsql2 += ",(TblDetalleDocumentos.IntSaldoF * TblDetalleDocumentos.IntVUSaldoF) as VTSaldoFF" & vbCrLf
		Strsql2 += ",ROW_NUMBER() Over (partition by  TblDetalleDocumentos.StrProducto" & vbCrLf
		If PTipo = 1 Then
			Strsql2 += ",TblDetalleDocumentos.StrLote"
			Strsql2 += ",TblDetalleDocumentos.IntBodega" & vbCrLf
		End If


		Strsql2 += Cl_FuncionesBD.GetOrdenKardex(True) & vbCrLf
		Strsql2 += ")  NroReg" & vbCrLf
		Strsql2 += "FROM QryDetalleDocumentosInv as TblDetalleDocumentos" & vbCrLf
		Strsql2 += "inner join TblDocumentos on TblDetalleDocumentos.IntEmpresa = tblDocumentos.intEmpresa And TblDetalleDocumentos.IntTransaccion = tblDocumentos.intTransaccion And TblDetalleDocumentos.IntDocumento = tblDocumentos.intDocumento" & vbCrLf
		Strsql2 += EvaluarRelaciones() & vbCrLf
		Strsql2 += StrCondicion & vbCrLf

		Strsql2 += ") Q" & vbCrLf
		Strsql2 += "Where nroreg = 1" & vbCrLf
		Cl_FuncionesBD.ActualizaConsulta("QryK2" & Cl_VariablesGlobales.Usuario.Usuario, Strsql2)


		StrGrupox = "TblDetalleDocumentos.IntEmpresa"
		StrGrupox += ",TblProductos.StrIdProducto"
		If PTipo = 1 Then
			StrGrupox += ",TblDetalleDocumentos.StrLote"
			StrGrupox += ",TblDetalleDocumentos.IntBodega"
		End If

		'StrGrupox += ",TblDetalleDocumentos.StrSerie"
		'StrGrupox += ",TblDetalleDocumentos.StrSerie1"
		StrGrupox += ",TblProductos.StrLinea"
		StrGrupox += ",TblProductos.StrGrupo"

		Strsql = "Select TblDetalleDocumentos.IntEmpresa" & vbCrLf
		'Strsql += ",TblDetalleDocumentos.StrProducto" & vbCrLf




		Strsql += ",Sum(TblDetalleDocumentos.IntSaldoI) as SaldoI" & vbCrLf
		Strsql += ",Sum(TblDetalleDocumentos.IntVUSaldoI) as VUSaldoI" & vbCrLf
		Strsql += ",Sum(TblDetalleDocumentos.IntSaldoI * TblDetalleDocumentos.IntVUSaldoI) as VTSaldoI" & vbCrLf

		Strsql += ",Sum(CASE TblTransacciones.intTipoTransaccion When 1 THEN TblDetalleDocumentos.IntCantidad  ELSE 0 END) AS Entradas" & vbCrLf
		Strsql += ",Sum(CASE When (TblTransacciones.intTipoTransaccion = 20 or TblTransacciones.intTipoTransaccion = 4) THEN TblDetalleDocumentos.IntCantidad  ELSE 0 END) AS Salidas" & vbCrLf



		Strsql += ",Sum(CASE TblTransacciones.intTipoTransaccion When 1 THEN TblDetalleDocumentos.IntValorUnitarioW  ELSE 0 END) AS VuEntradas" & vbCrLf
		Strsql += ",Sum(CASE When (TblTransacciones.intTipoTransaccion = 20 or TblTransacciones.intTipoTransaccion = 4) THEN TblDetalleDocumentos.IntValorUnitarioW  ELSE 0 END) AS VUSalidas" & vbCrLf

		Strsql += ",Sum(CASE TblTransacciones.intTipoTransaccion When 1 THEN TblDetalleDocumentos.IntCantidad * TblDetalleDocumentos.IntValorUnitarioW  ELSE 0 END) AS VTEntradas" & vbCrLf
		'Strsql += ",Sum(CASE TblTransacciones.intTipoTransaccion When 20 THEN TblDetalleDocumentos.IntCantidad * TblDetalleDocumentos.IntValorUnitarioW  ELSE 0 END) AS VTSalidas" & vbCrLf
		Strsql += ",Sum(CASE When (TblTransacciones.intTipoTransaccion = 20 or TblTransacciones.intTipoTransaccion = 4) THEN TblDetalleDocumentos.IntCantidad * TblDetalleDocumentos.IntValorUnitarioW  ELSE 0 END) AS VTSalidas" & vbCrLf





		Strsql += ",Sum(TblDetalleDocumentos.IntSaldoF) SaldoF" & vbCrLf
		Strsql += ",Sum(TblDetalleDocumentos.IntVUSaldoF) as VuSaldoF" & vbCrLf
		Strsql += ",Sum(TblDetalleDocumentos.IntSaldoF * TblDetalleDocumentos.IntVUSaldoF) as VTSaldoF" & vbCrLf
		'If PDocumento.BolRelacion = True Then
		If BolDocumento = True Then
			StrGrupox = "TblDetalleDocumentos.IntEmpresa" & Cl_Informes.SelectGNiv(Forma.GrupoReporte, 1)
		Else
			StrGrupox = "TblDetalleDocumentos.IntEmpresa" & Cl_Informes.SelectGNiv(Forma.GrupoReporte, 0)
		End If
		'StrGrupox += ",TblDetalleDocumentos.StrProducto"

		Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " & StrGrupox & " ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 THEN max(QryK1.SaldoII)  ELSE 0 END) AS SaldoII" & vbCrLf
		Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " & StrGrupox & " ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 THEN Max(QryK1.VUSaldoII)  ELSE 0 END) AS VUSaldoII" & vbCrLf
		Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " & StrGrupox & " ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 THEN Max(QryK1.VTSaldoII)  ELSE 0 END) AS VTSaldoII" & vbCrLf
		Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " & StrGrupox & " ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 THEN Max(QryK2.SaldoFF)  ELSE 0 END) AS SaldoFF" & vbCrLf
		Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " & StrGrupox & " ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 THEN Max(QryK2.VUSaldoFF)  ELSE 0 END) AS VUSaldoFF" & vbCrLf
		Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " & StrGrupox & " ORDER BY  TblDetalleDocumentos.IntEmpresa) When 1 THEN Max(QryK2.VTSaldoFF)  ELSE 0 END) AS VTSaldoFF" & vbCrLf



		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += " FROM QryDetalleDocumentosInv as TblDetalleDocumentos " & vbCrLf
		Strsql += " inner join TblDocumentos on TblDetalleDocumentos.IntEmpresa = tblDocumentos.intEmpresa And TblDetalleDocumentos.IntTransaccion = tblDocumentos.intTransaccion And TblDetalleDocumentos.IntDocumento = tblDocumentos.intDocumento" & vbCrLf
		Strsql += " inner join QryK1" & Cl_VariablesGlobales.Usuario.Usuario & " As QryK1  on TblDetalleDocumentos.IntEmpresa = QryK1.intEmpresa and TblDetalleDocumentos.StrProducto = QryK1.StrProducto" & vbCrLf
		If PTipo = 1 Then
			Strsql += "And TblDetalleDocumentos.StrLote = QryK1.StrLote "
			Strsql += "And TblDetalleDocumentos.IntBodega = QryK1.intBodega " & vbCrLf
		End If

		Strsql += "inner join QryK2" & Cl_VariablesGlobales.Usuario.Usuario & " As QryK2 on TblDetalleDocumentos.IntEmpresa = QryK2.intEmpresa and TblDetalleDocumentos.StrProducto = QryK2.StrProducto" & vbCrLf
		If PTipo = 1 Then
			Strsql += "And TblDetalleDocumentos.StrLote = QryK2.StrLote "
			Strsql += "And TblDetalleDocumentos.IntBodega = QryK2.intBodega " & vbCrLf

		End If


		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += " GROUP BY TblDetalleDocumentos.IntEmpresa" & vbCrLf
		'Strsql += ",TblDetalleDocumentos.StrProducto" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf
		'Strsql += ",TblDetalleDocumentos.StrProducto"
		'If PDocumento.BolRelacion And PProducto.BolRelacion And PBodega.BolRelacion Then
		If BolDocumento And RelProducto.BolRelacion And RelBodega.BolRelacion Then
			Strsql += Cl_FuncionesBD.GetOrdenKardex(True) & vbCrLf
		End If
		Return Strsql

	End Function


	Private Sub LlenarCamposGrupoMvto(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)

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
			Case "Documento1"


			Case "Documento"
				Informe.LlenarArr(VCampos(35), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(36), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(37), Campo(2), PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(38), Campo(7), PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(39), Campo(8), PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



				Informe.LlenarArr(VCampos(10), "SaldoF", "SaldoF" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "SaldoFImp" & PintNivel)
				Informe.StrScript += "Private Sub SaldoFImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    VSaldo = VsaldoAnt + VEntradas - VSalidas" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "    VSaldo = 0" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "  Sender.Text = VSaldo.ToString(""" & Cl_VariablesGlobales.FormatoIValor & """)" & vbCrLf
				'Informe.StrScript += "  VSaldoAntW = VSaldo" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(4), "Entradas", "Col4" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "EntradasImp" & PintNivel)
				Informe.StrScript += "Private Sub EntradasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    VEntradas = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "    VEntradas = 0" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(7), "Salidas", "Col7" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "SalidasImp" & PintNivel)
				Informe.StrScript += "Private Sub SalidasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    VSalidas = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "    VSalidas = 0" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(1), "SaldoI", "SaldoI" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "SaldoIImp" & PintNivel)
				Informe.StrScript += "Private Sub SaldoIImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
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
				Informe.StrScript += "  Sender.Text = VSaldoAnt.ToString(""" & Cl_VariablesGlobales.FormatoIValor & """)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf
			Case Else
				Informe.LlenarArr(VCampos(31), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(32), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



				Informe.LlenarArr(VCampos(10), "Saldo", "Col10" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "SaldoGImp" & PintNivel)
				Informe.StrScript += "Private Sub SaldoGImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    VGSaldo = VGsaldoAnt + VGEntradas - VGSalidas" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "    VGSaldo = 0" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "  VGSaldoAnt = 0" & vbCrLf
				Informe.StrScript += "  Sender.Text = VGSaldo.ToString(""" & Cl_VariablesGlobales.FormatoIValor & """)" & vbCrLf

				Informe.StrScript += "End Sub" & vbCrLf




				Informe.LlenarArr(VCampos(1), "SaldoII", "Col1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "SaldoAntGImp" & PintNivel)
				Informe.StrScript += "Private Sub SaldoAntGImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    VSaldoAntW = 0" & vbCrLf
				Informe.StrScript += "    VSaldoAnt = 0" & vbCrLf
				Informe.StrScript += "    VEntradas = 0" & vbCrLf
				Informe.StrScript += "    VSalidas = 0" & vbCrLf
				Informe.StrScript += "    VSaldo = 0" & vbCrLf
				Informe.StrScript += "    VGSaldoAnt = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(4), "Entradas", "Col4" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "EntradasGImp" & PintNivel)
				Informe.StrScript += "Private Sub EntradasGImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    VGEntradas = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "    VGEntradas = 0" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(7), "Salidas", "Col7" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "SalidasGImp" & PintNivel)
				Informe.StrScript += "Private Sub SalidasGImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    VGSalidas = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "    VGSalidas = 0" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

		End Select

		'Informe.LlenarArr(VCampos(10), "SaldoF", "SaldoF" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)

































		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)


	End Sub




	Private Sub ImprimirMaxMin(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double, Pdestino As Integer)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()
		Dim VCampos(10) As Cl_VariablesGlobales.CamposInf

		Informe.SetAnchoCampo(VCampos, 1, 100)
		Informe.SetAnchoCampo(VCampos, 2, 280)
		Informe.SetAnchoCampo(VCampos, 3, 70)
		Informe.SetAnchoCampo(VCampos, 4, 70)
		Informe.SetAnchoCampo(VCampos, 5, 70)
		Informe.SetAnchoCampo(VCampos, 6, 70)
		Informe.SetAnchoCampo(VCampos, 7, 70)
		Informe.SetAnchoCampo(VCampos, 8, 70)



		StrSql = SqlMaxMin(Forma.GrupoReporte)
		ActualizarMaxMin(StrSql)



		PstrInforme = Forma.Informe.Titulo.Text & "  --  " & Forma.RgTipo1.Properties.Items(Forma.RgTipo1.SelectedIndex).Description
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

		'End If

		'Informe.LlenarArr(VCampos(3), "UNIDAD", "UNIDAD", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "SALDO", "SALDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "PEDIDOS", "PEDIDOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "MÁXIMO", "MAXIMO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "MÍNIMO", "MINIMO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(7), "PROMEDIO", "PROMEDIO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(8), "REORDEN", "PEDIDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)





		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
		Dim i As Integer
		Dim J As Integer
		For J = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - J + 1
			LlenarCamposGrupoMaxMin(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next J
		Dim PbolNegrilla As Boolean = True
		Dim Pborde As Integer = 0
		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15

		Informe.LlenarArr(VCampos(2), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.LlenarArr(VCampos(4), "Saldo", "TSaldo", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "Maximo", "TMaximo", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "Minimo", "TMinimo", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(7), "Promedio", "TPromedio", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(8), "Pedido", "TPedido", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.CrearTotal("Total", 5, Informe.ACampos)
		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlMaxMin(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Cl_FuncionesBD.GeneraMaximosYminimos(1, CInt(Forma.TxtTexto1.EditValue))


		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)
		RelProducto.BolRelacion = True
		StrCondicion = "Where StrUsuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'"

		StrCondicion += Forma.GrupoReporte.GetCondicion
		StrCondicion += "And  TblProductos.IntVigente = 1"

		Strsql = "Select StrUsuario" & vbCrLf
		Strsql += ",Sum(IntSaldo) as Saldo" & vbCrLf
		Strsql += ",Sum(IntMaximo) as Maximo" & vbCrLf
		Strsql += ",Sum(IntMinimo) as Minimo" & vbCrLf
		Strsql += ",Sum(IntPromedio) as Promedio" & vbCrLf
		Strsql += ",Sum(IntTransito) as Pedido" & vbCrLf
		'Caso 279179 se agrega el campo para el almacenamiento en la tabla de TblMaxMinInf
		'para el manejo de ordenes de compra en la generacion de novedades.
		Strsql += ", TblProductos.StrIdProducto as Producto" & vbCrLf

		Select Case Forma.RgTipo2.SelectedIndex
			Case 0
				If Forma.ChkFiltro1.Checked Then
					If Forma.ChkFiltro2.Checked Then
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ",case when Sum(IntMinimo - (IntSaldo + IntTransito))<0 then Sum(IntMinimo - (IntSaldo + IntTransito)) + Sum(IntMinimo) else  Sum(IntMinimo) end as Reorden" & vbCrLf
						Else
							Strsql = Strsql & ",case when Sum(IntMinimo - (IntSaldo + IntTransito))<0 then Sum(IntMinimo - (IntSaldo + IntTransito))  else 0 end as Reorden" & vbCrLf
						End If

					ElseIf Forma.ChkFiltro3.Checked Then
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ",case when Sum(IntMinimo - (IntSaldo + IntTransito))>0 then Sum(IntMinimo - (IntSaldo + IntTransito)) + Sum(IntMinimo) else Sum(IntMinimo) end as Reorden" & vbCrLf
						Else
							Strsql = Strsql & ",case when Sum(IntMinimo - (IntSaldo + IntTransito))>0 then Sum(IntMinimo - (IntSaldo + IntTransito))  else 0 end as Reorden" & vbCrLf
						End If

					Else
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ", Sum(IntMinimo - (IntSaldo + IntTransito)) + Sum(IntMinimo)  as Reorden"
						Else
							Strsql = Strsql & ", Sum(IntMinimo - (IntSaldo + IntTransito)) as Reorden"
						End If

					End If
				Else
					If Forma.ChkFiltro2.Checked Then
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ",case when Sum(IntMinimo - IntSaldo)<0 then Sum(IntMinimo - IntSaldo) + Sum(IntMinimo) else Sum(IntMinimo) end as Reorden" & vbCrLf
						Else
							Strsql = Strsql & ",case when Sum(IntMinimo - IntSaldo)<0 then Sum(IntMinimo - IntSaldo) else 0 end as Reorden" & vbCrLf
						End If

					ElseIf Forma.ChkFiltro3.Checked Then
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ",case when Sum(IntMinimo - IntSaldo)>0 then Sum(IntMinimo - IntSaldo) + Sum(IntMinimo) else Sum(IntMinimo) end as Reorden" & vbCrLf
						Else
							Strsql = Strsql & ",case when Sum(IntMinimo - IntSaldo)>0 then Sum(IntMinimo - IntSaldo) else 0 end as Reorden" & vbCrLf
						End If

					Else
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ", Sum(IntMinimo - IntSaldo) + Sum(IntMinimo) as Reorden"
						Else
							Strsql = Strsql & ", Sum(IntMinimo - IntSaldo) as Reorden"
						End If

					End If

				End If

			Case 1
				If Forma.ChkFiltro1.Checked Then
					If Forma.ChkFiltro2.Checked Then
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ",case when Sum(IntMaximo - (IntSaldo + IntTransito)) < 0 then Sum(IntMaximo - (IntSaldo + IntTransito)) + Sum(IntMinimo) else Sum(IntMinimo) end as Reorden" & vbCrLf
						Else
							Strsql = Strsql & ",case when Sum(IntMaximo - (IntSaldo + IntTransito)) < 0 then Sum(IntMaximo - (IntSaldo + IntTransito)) else 0 end as Reorden" & vbCrLf
						End If

					ElseIf Forma.ChkFiltro3.Checked Then
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ",case when Sum(IntMaximo - (IntSaldo + IntTransito)) > 0 then Sum(IntMaximo - (IntSaldo + IntTransito)) + Sum(IntMinimo) else Sum(IntMinimo) end as Reorden" & vbCrLf
						Else
							Strsql = Strsql & ",case when Sum(IntMaximo - (IntSaldo + IntTransito)) > 0 then Sum(IntMaximo - (IntSaldo + IntTransito)) else 0 end as Reorden" & vbCrLf
						End If

					Else
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ", Sum(IntMaximo - (IntSaldo + IntTransito)) + Sum(IntMinimo) as Reorden"
						Else
							Strsql = Strsql & ", Sum(IntMaximo - (IntSaldo + IntTransito)) as Reorden"
						End If

					End If
				Else
					If Forma.ChkFiltro2.Checked Then
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ",case when Sum(IntMaximo - IntSaldo) < 0 then Sum(IntMaximo - IntSaldo) + Sum(IntMinimo) else  Sum(IntMinimo) end as Reorden" & vbCrLf
						Else
							Strsql = Strsql & ",case when Sum(IntMaximo - IntSaldo) < 0 then Sum(IntMaximo - IntSaldo) else 0 end as Reorden" & vbCrLf
						End If

					ElseIf Forma.ChkFiltro3.Checked Then
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ",case when Sum(IntMaximo - IntSaldo) > 0 then Sum(IntMaximo - IntSaldo) + Sum(IntMinimo) else  Sum(IntMinimo) end as Reorden" & vbCrLf
						Else
							Strsql = Strsql & ",case when Sum(IntMaximo - IntSaldo) > 0 then Sum(IntMaximo - IntSaldo) else 0 end as Reorden" & vbCrLf
						End If

					Else
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ", Sum(IntMaximo - IntSaldo) + Sum(IntMinimo) as Reorden"
						Else
							Strsql = Strsql & ", Sum(IntMaximo - IntSaldo) as Reorden"
						End If

					End If
				End If

			Case 2
				If Forma.ChkFiltro1.Checked Then
					If Forma.ChkFiltro2.Checked Then
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ",case when Sum(IntPromedio - (IntSaldo + IntTransito)) < 0 then Sum(IntPromedio - (IntSaldo + IntTransito)) + Sum(IntMinimo) else Sum(IntMinimo) end as Reorden" & vbCrLf
						Else
							Strsql = Strsql & ",case when Sum(IntPromedio - (IntSaldo + IntTransito)) < 0 then Sum(IntPromedio - (IntSaldo + IntTransito)) else 0 end as Reorden" & vbCrLf
						End If

					ElseIf Forma.ChkFiltro3.Checked Then
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ",case when Sum(IntPromedio - (IntSaldo + IntTransito)) > 0 then Sum(IntPromedio - (IntSaldo + IntTransito)) + Sum(IntMinimo) else Sum(IntMinimo) end as Reorden" & vbCrLf
						Else
							Strsql = Strsql & ",case when Sum(IntPromedio - (IntSaldo + IntTransito)) > 0 then Sum(IntPromedio - (IntSaldo + IntTransito)) else 0 end as Reorden" & vbCrLf
						End If

					Else
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ", Sum(IntPromedio - (IntSaldo + IntTransito)) + Sum(IntMinimo) as Reorden"
						Else
							Strsql = Strsql & ", Sum(IntPromedio - (IntSaldo + IntTransito)) as Reorden"
						End If

					End If
				Else
					If Forma.ChkFiltro2.Checked Then
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ",case when Sum(IntPromedio - IntSaldo) < 0 then Sum(IntPromedio - IntSaldo) + Sum(IntMinimo) else Sum(IntMinimo) end as Reorden" & vbCrLf
						Else
							Strsql = Strsql & ",case when Sum(IntPromedio - IntSaldo) < 0 then Sum(IntPromedio - IntSaldo) else 0 end as Reorden" & vbCrLf
						End If

					ElseIf Forma.ChkFiltro3.Checked Then
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ",case when Sum(IntPromedio - IntSaldo) > 0 then Sum(IntPromedio - IntSaldo) + Sum(IntMinimo) else Sum(IntMinimo) end as Reorden" & vbCrLf
						Else
							Strsql = Strsql & ",case when Sum(IntPromedio - IntSaldo) > 0 then Sum(IntPromedio - IntSaldo) else 0 end as Reorden" & vbCrLf
						End If

					Else
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ", Sum(IntPromedio - IntSaldo) + Sum(IntMinimo) as Reorden"
						Else
							Strsql = Strsql & ", Sum(IntPromedio - IntSaldo) as Reorden"
						End If

					End If
				End If
			Case 3
				RelDocumento.BolRelacion = True

				If Forma.ChkFiltro1.Checked Then
					If Forma.ChkFiltro2.Checked Then
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ",case when Sum(intcantidad - (IntSaldo + IntTransito)) < 0 then Sum(intcantidad - (IntSaldo + IntTransito)) + Sum(IntMinimo) else Sum(IntMinimo) end as Reorden" & vbCrLf
						Else
							Strsql = Strsql & ",case when Sum(intcantidad - (IntSaldo + IntTransito)) < 0 then Sum(intcantidad - (IntSaldo + IntTransito)) else 0 end as Reorden" & vbCrLf
						End If

					ElseIf Forma.ChkFiltro3.Checked Then
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ",case when Sum(intcantidad - (IntSaldo + IntTransito)) > 0 then Sum(intcantidad - (IntSaldo + IntTransito)) + Sum(IntMinimo) else Sum(IntMinimo) end as Reorden" & vbCrLf
						Else
							Strsql = Strsql & ",case when Sum(intcantidad - (IntSaldo + IntTransito)) > 0 then Sum(intcantidad - (IntSaldo + IntTransito)) else 0 end as Reorden" & vbCrLf
						End If

					Else
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ", Sum(intcantidad - (IntSaldo + IntTransito)) + Sum(IntMinimo) as Reorden"
						Else
							Strsql = Strsql & ", Sum(intcantidad - (IntSaldo + IntTransito)) as Reorden"
						End If

					End If
				Else
					If Forma.ChkFiltro2.Checked Then
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ",case when Sum(intcantidad - IntSaldo) < 0 then Sum(intcantidad - IntSaldo) + Sum(IntMinimo) else Sum(IntMinimo) end as Reorden" & vbCrLf
						Else
							Strsql = Strsql & ",case when Sum(intcantidad - IntSaldo) < 0 then Sum(intcantidad - IntSaldo) else 0 end as Reorden" & vbCrLf
						End If

					ElseIf Forma.ChkFiltro3.Checked Then
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ",case when Sum(intcantidad - IntSaldo) > 0 then Sum(intcantidad - IntSaldo) + Sum(IntMinimo) else Sum(IntMinimo) end as Reorden" & vbCrLf
						Else
							Strsql = Strsql & ",case when Sum(intcantidad - IntSaldo) > 0 then Sum(intcantidad - IntSaldo) else 0 end as Reorden" & vbCrLf
						End If

					Else
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ", Sum(intcantidad - IntSaldo) + Sum(IntMinimo) as Reorden"
						Else
							Strsql = Strsql & ", Sum(intcantidad - IntSaldo) as Reorden"
						End If

					End If
				End If
			Case 4
				If Forma.ChkFiltro1.Checked Then
					If Forma.ChkFiltro2.Checked Then
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ",case when Sum(IntTransito - (IntSaldo + IntTransito)) < 0 then Sum(IntTransito - (IntSaldo + IntTransito)) + Sum(IntMinimo) else Sum(IntMinimo) end as Reorden" & vbCrLf
						Else
							Strsql = Strsql & ",case when Sum(IntTransito - (IntSaldo + IntTransito)) < 0 then Sum(IntTransito - (IntSaldo + IntTransito)) else 0 end as Reorden" & vbCrLf
						End If

					ElseIf Forma.ChkFiltro3.Checked Then
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ",case when Sum(IntTransito - (IntSaldo + IntTransito)) > 0 then Sum(IntTransito - (IntSaldo + IntTransito)) + Sum(IntMinimo) else Sum(IntMinimo) end as Reorden" & vbCrLf
						Else
							Strsql = Strsql & ",case when Sum(IntTransito - (IntSaldo + IntTransito)) > 0 then Sum(IntTransito - (IntSaldo + IntTransito)) else 0 end as Reorden" & vbCrLf
						End If

					Else
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ", Sum(IntTransito - (IntSaldo + IntTransito)) + Sum(IntMinimo) as Reorden"
						Else
							Strsql = Strsql & ", Sum(IntTransito - (IntSaldo + IntTransito)) as Reorden"
						End If

					End If
				Else
					If Forma.ChkFiltro2.Checked Then
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ",case when Sum(IntTransito - IntSaldo) < 0 then Sum(IntTransito - IntSaldo) + Sum(IntMinimo) else Sum(IntMinimo) end as Reorden" & vbCrLf
						Else
							Strsql = Strsql & ",case when Sum(IntTransito - IntSaldo) < 0 then Sum(IntTransito - IntSaldo) else 0 end as Reorden" & vbCrLf
						End If

					ElseIf Forma.ChkFiltro3.Checked Then
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ",case when Sum(IntTransito - IntSaldo) > 0 then Sum(IntTransito - IntSaldo) + Sum(IntMinimo) else Sum(IntMinimo) end as Reorden" & vbCrLf
						Else
							Strsql = Strsql & ",case when Sum(IntTransito - IntSaldo) > 0 then Sum(IntTransito - IntSaldo) else 0 end as Reorden" & vbCrLf
						End If

					Else
						If Forma.ChkFiltro4.Checked Then
							Strsql = Strsql & ", Sum(IntTransito - IntSaldo) + Sum(IntMinimo) as Reorden"
						Else
							Strsql = Strsql & ", Sum(IntTransito - IntSaldo) as Reorden"
						End If

					End If
				End If
		End Select

		RelProducto.BolRelacion = True

		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql = Strsql & " FROM TblMaxMinInf " & vbCrLf

		Strsql = Strsql & EvaluarRelaciones() & vbCrLf
		Strsql = Strsql & StrCondicion & vbCrLf


		Select Case Forma.RgTipo1.SelectedIndex
			Case 0
				Strsql = Strsql & "and (IntSaldo - IntMinimo) < 0" & vbCrLf
				Strsql = Strsql & "and IntMinimo <> 0" & vbCrLf
			Case 1
				Strsql = Strsql & "and (IntMaximo - IntSaldo ) < 0" & vbCrLf
				Strsql = Strsql & "and IntMaximo <> 0" & vbCrLf
		End Select

		Select Case Forma.RgTipo2.SelectedIndex
			Case 3
				Strsql = Strsql & "and TblDetalleDocumentos.IntTransaccion='" & Forma.TblTabla.TxtClave.Text & "'" & vbCrLf
				Strsql = Strsql & "and TblDetalleDocumentos.IntDocumento='" & Forma.TxtDocumento.Text & "'" & vbCrLf
		End Select

		Strsql = Strsql & " GROUP BY StrUsuario"
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf



		Return Strsql

	End Function
	Private Sub LlenarCamposGrupoMaxMin(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)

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
				Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				'Informe.LlenarArr(VCampos(3), Campo(2), PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(3), "Saldo", "Saldo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
				Informe.LlenarArr(VCampos(4), "Pedido", "Pedido" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)

				Informe.LlenarArr(VCampos(5), "Maximo", "Maximo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
				Informe.LlenarArr(VCampos(6), "Minimo", "Minimo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
				Informe.LlenarArr(VCampos(7), "Promedio", "Promedio" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
				Informe.LlenarArr(VCampos(8), "Reorden", "Reorden" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)

		End Select
		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
	End Sub

	Private Sub ImprimirProductosSinMvto(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()
		Dim VCampos(10) As Cl_VariablesGlobales.CamposInf

		Informe.SetAnchoCampo(VCampos, 1, 100)
		Informe.SetAnchoCampo(VCampos, 2, 240)
		Informe.SetAnchoCampo(VCampos, 3, 60)
		Informe.SetAnchoCampo(VCampos, 4, 60)
		Informe.SetAnchoCampo(VCampos, 5, 70)
		Informe.SetAnchoCampo(VCampos, 6, 100)
		Informe.SetAnchoCampo(VCampos, 7, 70)
		Informe.SetAnchoCampo(VCampos, 8, 100)



		StrSql = SqlProductosSinMvto(Forma.GrupoReporte)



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

		'End If

		Informe.LlenarArr(VCampos(3), "Fecha", "Fecha", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "Dias", "Dias", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "Cantidad", "Cantidad", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "Valor", "Valor", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(7), "Saldo", "Saldo", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(8), "Costo", "Costo", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
		Informe.StrScript += "Private GInicial As Double = 0" & vbCrLf
		Informe.StrScript += "Private GEntradas As Double = 0" & vbCrLf
		Informe.StrScript += "Private GSalidas As Double = 0" & vbCrLf
		Informe.StrScript += "Private GFinal As Double = 0" & vbCrLf
		Informe.StrScript += "Private GPorRotacion As Double = 0" & vbCrLf
		Informe.StrScript += "Private GDiasRotacion As Double = 0" & vbCrLf
		Informe.StrScript += "Private GVecesRotacion As Double = 0" & vbCrLf


		Dim i As Integer
		Dim J As Integer
		For J = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - J + 1
			LlenarCamposGrupoProductosSinMvto(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next J
		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "Inicial", "InicialT", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
		Informe.LlenarArr(VCampos(4), "Entradas", "EntradasT", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
		Informe.LlenarArr(VCampos(5), "Salidas", "SalidasT", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
		Informe.LlenarArr(VCampos(6), "Final", "FinalT", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)





		'Informe.CrearTotal("Total", 5, Informe.ACampos)


		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlProductosSinMvto(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim Bodega As New HgiComboTabla
		Dim VarFecha As Date
		Dim StrNoProductos As String

		If PGruponivel.MuestraDetalle("Bodega") = False Then
			Bodega.TxtClave.Text = "*"
		Else
			If PGruponivel.Nivel1.CboNivel.Text = "Bodega" Then
				Bodega.TxtClave.Text = PGruponivel.Nivel1.Combo.TxtClave.Text
			End If
			If PGruponivel.Nivel2.CboNivel.Text = "Bodega" Then
				Bodega.TxtClave.Text = PGruponivel.Nivel2.Combo.TxtClave.Text
			End If
			If PGruponivel.Nivel3.CboNivel.Text = "Bodega" Then
				Bodega.TxtClave.Text = PGruponivel.Nivel3.Combo.TxtClave.Text
			End If
			If PGruponivel.Nivel4.CboNivel.Text = "Bodega" Then
				Bodega.TxtClave.Text = PGruponivel.Nivel4.Combo.TxtClave.Text
			End If
			If PGruponivel.Nivel5.CboNivel.Text = "Bodega" Then
				Bodega.TxtClave.Text = PGruponivel.Nivel5.Combo.TxtClave.Text
			End If
			If PGruponivel.Nivel6.CboNivel.Text = "Bodega" Then
				Bodega.TxtClave.Text = PGruponivel.Nivel6.Combo.TxtClave.Text
			End If
			If PGruponivel.Nivel7.CboNivel.Text = "Bodega" Then
				Bodega.TxtClave.Text = PGruponivel.Nivel7.Combo.TxtClave.Text
			End If

		End If



		Cl_FuncionesBD.QryTmpProductos(Bodega)
		'Valida que el campo de días tenga el cero como valor por defecto.
		If Forma.TxtTexto1.EditValue = Nothing Then
			Forma.TxtTexto1.EditValue = 0
		End If

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)
		RelProducto.BolRelacion = True

		VarFecha = Date.Now.Date
		'VarFecha = "2011-12-31"


		StrCondicion = "Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicion += "And TblDocumentos.IntTransaccion <> '0' " & vbCrLf
		StrCondicion += "And TblDetalleDocumentos.IntCantidadDoc <> 0 " & vbCrLf

		If Forma.ChkFiltro1.Checked Then
			StrCondicion += "And TmpProductos.IntCantidadFinal <> 0" & vbCrLf
		End If

		If CInt(Forma.TxtTexto1.EditValue) <> 0 Then
			'StrCondicion += "And DateDiff(day,TblDocumentos.DatFecha,GETDATE())  >= " & Forma.TxtTexto1.EditValue & vbCrLf
			StrCondicion += "And DateDiff(day,TblDocumentos.DatFecha,'" & VarFecha & "')  >= " & CInt(Forma.TxtTexto1.EditValue) & vbCrLf

		End If

		StrNoProductos = "Select TblProductos.StrIdProducto" & vbCrLf
		StrNoProductos += "FROM TblDocumentos" & vbCrLf
		StrNoProductos += "INNER JOIN  TblDetalleDocumentos on TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa And TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion And TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
		StrNoProductos += "Left JOIN TblProductos on TblDetalleDocumentos.StrProducto = TblProductos.strIdproducto" & vbCrLf
		StrNoProductos += "Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrNoProductos += "And TblDocumentos.IntTransaccion <> '0' " & vbCrLf
		'StrNoProductos += "And DateDiff(day,TblDocumentos.DatFecha,'2012-09-11')  >=350"
		StrNoProductos += "And DateDiff(day,TblDocumentos.DatFecha,'" & VarFecha & "')  < " & CInt(Forma.TxtTexto1.EditValue) & vbCrLf
		StrNoProductos += Forma.GrupoReporte.GetCondicion & vbCrLf
		StrNoProductos += "Group by TblProductos.StrIdProducto" & vbCrLf


		StrCondicion += Forma.GrupoReporte.GetCondicion

		StrCondicion += "And StrIdProducto not in (" & StrNoProductos & ")"


		RelProducto.BolRelacion = True
		Strsql = "Select * From ("
		Strsql += "Select TblDetalleDocumentos.IntEmpresa" & vbCrLf
		Strsql += ",Max(TblDocumentos.DatFecha) as Fecha" & vbCrLf
		'Strsql += ",DateDiff(day,Max(TblDocumentos.DatFecha),GETDATE()) as Dias" & vbCrLf
		Strsql += ",DateDiff(day,Max(TblDocumentos.DatFecha),'" & VarFecha & "') as Dias" & vbCrLf
		Strsql += ",sum(TblDetalleDocumentos.IntCantidadDoc) as Cantidad" & vbCrLf
		Strsql += ",Max(TmpProductos.IntCantidadFinal) as Saldo" & vbCrLf
		Strsql += ",Sum(TmpProductos.IntValorFinal) as Costo" & vbCrLf
		Strsql += ",Avg(TblDetalleDocumentos.IntValorUnitario) as Precio" & vbCrLf
		Strsql += ",ROW_NUMBER() Over (partition by  TblDetalleDocumentos.IntEmpresa,TblDetalleDocumentos.IntTransaccion, TblDetalleDocumentos.StrProducto" & vbCrLf
		Strsql += "ORDER BY TblDetalleDocumentos.IntEmpresa Desc" & vbCrLf
		Strsql += ",TblDetalleDocumentos.StrProducto Desc" & vbCrLf
		Strsql += ",TblDetalleDocumentos.IntDocumento Desc" & vbCrLf
		Strsql += ")  NroReg" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "FROM TblDocumentos " & vbCrLf
		Strsql += "INNER JOIN  TblDetalleDocumentos on TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa And TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion And TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
		Strsql = Strsql & EvaluarRelaciones()
		Strsql += "Left JOIN TmpProductos on TblProductos.StrIdProducto = TmpProductos.strproducto " & vbCrLf

		Strsql = Strsql & StrCondicion
		Strsql += "Group by TblDetalleDocumentos.IntEmpresa" & vbCrLf
		Strsql += ",TblDetalleDocumentos.IntTransaccion" & vbCrLf
		Strsql += ",TblDetalleDocumentos.StrProducto" & vbCrLf
		Strsql += ",TblDetalleDocumentos.IntDocumento" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf
		Strsql += ") Q" & vbCrLf
		Strsql += "Where nroreg = 1" & vbCrLf
		Return Strsql






	End Function

	Private Sub LlenarCamposGrupoProductosSinMvto(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)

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
				Informe.LlenarArr(VCampos(1), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

			Case Else

				Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End Select

		Informe.LlenarArr(VCampos(3), "Fecha", "Fecha" & PintNivel, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoFecha, False)
		Informe.LlenarArr(VCampos(4), "Dias", "Dias" & PintNivel, PintArr, PintAlto, 1, 1, 1, 2, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
		Informe.LlenarArr(VCampos(6), "Precio", "Precio" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


		Select Case StrCampo
			Case "Producto"
				Informe.LlenarArr(VCampos(7), "Saldo", "Saldo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 2, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(8), "Costo", "Costo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 2, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

			Case Else

				Informe.LlenarArr(VCampos(7), "Saldo", "Saldo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Informe.LlenarArr(VCampos(8), "Costo", "Costo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

		End Select









		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
	End Sub


	Private Sub ImprimirRotacionInv(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()
		Dim VCampos(10) As Cl_VariablesGlobales.CamposInf
		Try

			Informe.SetAnchoCampo(VCampos, 1, 100)
			Informe.SetAnchoCampo(VCampos, 2, 230)
			Informe.SetAnchoCampo(VCampos, 3, 80)
			Informe.SetAnchoCampo(VCampos, 4, 80)
			Informe.SetAnchoCampo(VCampos, 5, 80)
			Informe.SetAnchoCampo(VCampos, 6, 80)
			Informe.SetAnchoCampo(VCampos, 7, 50)
			Informe.SetAnchoCampo(VCampos, 8, 50)
			Informe.SetAnchoCampo(VCampos, 9, 50)



			'StrSql = SqlRotacionInv(Forma.GrupoReporte)
			StrSql = SqlKardex(Forma.GrupoReporte, Cl_VariablesGlobales.IntCostoxLote, False)
			If PGrupoReporte.MuestraDetalle("Producto") = False Then
				Cl_FuncionesForms.MensajeAdvertencia("En este informe es necesario Seleccionar el Producto")
				Exit Sub

			End If

			If PGrupoReporte.MuestraDetalle("Bodega") = False Then
				Cl_FuncionesForms.MensajeAdvertencia("En este informe es necesario Seleccionar Bodega")
				Exit Sub

			End If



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

			'End If

			Informe.LlenarArr(VCampos(3), "Inicial", "Inicial", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(4), "Entradas", "Entradas", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(5), "Salidas", "Salidas", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(6), "Final", "Final", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(7), "Por", "Por", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(8), "Dias", "Dias", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(9), "Veces", "Veces", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




			Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

			Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
			Informe.StrScript += "Private GInicial As Double = 0" & vbCrLf
			Informe.StrScript += "Private GEntradas As Double = 0" & vbCrLf
			Informe.StrScript += "Private GSalidas As Double = 0" & vbCrLf
			Informe.StrScript += "Private GFinal As Double = 0" & vbCrLf
			Informe.StrScript += "Private GPorRotacion As Double = 0" & vbCrLf
			Informe.StrScript += "Private GDiasRotacion As Double = 0" & vbCrLf
			Informe.StrScript += "Private GVecesRotacion As Double = 0" & vbCrLf


			Dim i As Integer
			Dim J As Integer
			For J = 1 To PGrupoReporte.VUltimo
				i = PGrupoReporte.VUltimo - J + 1
				LlenarCamposGrupoRotacionInv(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
			Next J
			Array.Resize(Informe.ACampos, 0)
			PintArr = 10
			PintAlto = 15
			Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(3), "SaldoII", "InicialT", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
			Informe.LlenarArr(VCampos(4), "Entradas", "EntradasT", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
			Informe.LlenarArr(VCampos(5), "Salidas", "SalidasT", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
			Informe.LlenarArr(VCampos(6), "SaldoFF", "FinalT", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)





			'Informe.CrearTotal("Total", 5, Informe.ACampos)


			Informe.MostrarInformeScript()
		Catch ex As Exception
			Throw ex
		End Try
	End Sub
	Public Function SqlRotacionInv(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)
		RelProducto.BolRelacion = True


		StrCondicion = " Where TblSaldosInv.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
		StrCondicion = StrCondicion & " And TblSaldosInv.IntAno = " & Cl_VariablesGlobales.AgnoActual
		StrCondicion = StrCondicion & " And TblSaldosInv.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual
		'StrCondicion = StrCondicion & " And TblSaldosInv.IntCantidadFinal <> 0"
		'If Forma.ChkFiltro1.Checked Then
		'StrCondicion = StrCondicion & " And TblSaldosInv.IntCantidadFinal < 0"
		'End If
		StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion

		Strsql = "Select TblSaldosInv.IntEmpresa"
		Strsql = Strsql & ", Sum(TblSaldosInv.IntCantidadInicial) as Inicial"
		Strsql = Strsql & ", Sum(TblSaldosInv.IntCantidadEntradas) as Entradas"
		Strsql = Strsql & ", Sum(TblSaldosInv.IntCantidadSalidas) as Salidas"
		Strsql = Strsql & ", Sum(TblSaldosInv.IntCantidadFinal) as Final"

		If RelProducto.BolRelacion = True Then
			Strsql = Strsql & ", TblProductos.StrOrden as Orden"
		End If

		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql = Strsql & " FROM QrySaldosInv as TblSaldosInv "

		Strsql = Strsql & EvaluarRelaciones()
		Strsql = Strsql & StrCondicion
		Strsql = Strsql & " GROUP BY TblSaldosInv.IntEmpresa"
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
		If RelProducto.BolRelacion = True Then
			Strsql = Strsql & ", TblProductos.StrOrden"
		End If
		Return Strsql

	End Function
	Private Sub LlenarCamposGrupoRotacionInv(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)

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

				Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


				Informe.LlenarArr(VCampos(7), "PorRotacion", "TPorRotacion" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "p2", False, "TPorRotacionImp" & PintNivel)
				Informe.StrScript += "Private Sub TPorRotacionImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    Valor = 0" & vbCrLf
				Informe.StrScript += "    If (Ginicial + GEntradas) <> 0 then" & vbCrLf
				Informe.StrScript += "       Valor = GSalidas / (Ginicial + GEntradas) * 100" & vbCrLf
				Informe.StrScript += "    End if" & vbCrLf
				Informe.StrScript += "    Sender.Text = Valor.ToString(""#,###.00"")" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(8), "DiasRotacion", "TDiasRotacion" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "p2", False, "TDiasRotacionImp" & PintNivel)
				Informe.StrScript += "Private Sub TDiasRotacionImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				'Informe.StrScript += "    Dim Dias as integer = " & 30 & vbCrLf
				Informe.StrScript += "    Dim Dias as integer = " & Cl_FuncionesFecha.DiasEntreFechas(Forma.Intervalo1.FechaI.EditValue, Forma.Intervalo1.FechaF.EditValue, 0) & vbCrLf
				Informe.StrScript += "    Valor = 0" & vbCrLf
				Informe.StrScript += "    If (Gsalidas / Dias) <> 0 then" & vbCrLf
				Informe.StrScript += "       Valor = GFinal / (GSalidas / Dias) " & vbCrLf
				Informe.StrScript += "    End if" & vbCrLf
				Informe.StrScript += "    Sender.Text = Valor.ToString(""#,###"")" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(9), "VecesRotacion", "TVecesRotacion" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "p2", False, "TVecesRotacionImp" & PintNivel)
				Informe.StrScript += "Private Sub TVecesRotacionImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    Valor = 0" & vbCrLf
				Informe.StrScript += "    If (GInicial) <> 0 then" & vbCrLf
				Informe.StrScript += "       Valor = GSalidas / GInicial " & vbCrLf
				Informe.StrScript += "    End if" & vbCrLf
				Informe.StrScript += "    Sender.Text = Valor.ToString(""#,###.0"")" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				'Informe.LlenarArr(VCampos(3), "Inicial", "Inicial" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoCantidadA, False)
				Informe.LlenarArr(VCampos(3), "SaldoII", "TInicial" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "TInicialImp" & PintNivel)
				Informe.StrScript += "Private Sub TInicialImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    Ginicial = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(4), "Entradas", "TEntradas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "TEntradasImp" & PintNivel)
				Informe.StrScript += "Private Sub TEntradasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    GEntradas = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(5), "Salidas", "TSalidas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "TSalidasImp" & PintNivel)
				Informe.StrScript += "Private Sub TSalidasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    GSalidas = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf

				Informe.LlenarArr(VCampos(6), "SaldoFF", "TFinal" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "TFinalImp" & PintNivel)
				Informe.StrScript += "Private Sub TFinalImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
				Informe.StrScript += "  Try" & vbCrLf
				Informe.StrScript += "    GFinal = Convert.ToDouble(Sender.text)" & vbCrLf
				Informe.StrScript += "  Catch ex As Exception" & vbCrLf
				Informe.StrScript += "  End Try" & vbCrLf
				Informe.StrScript += "End Sub" & vbCrLf








		End Select
		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
	End Sub

	Private Sub ImprimirSaldos(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Dim AnchoDes As Integer
		Forma.GrupoReporte.ValidaGrupos()
		Dim VCampos(10) As Cl_VariablesGlobales.CamposInf
		AnchoDes = 430
		Select Case Forma.CboColumna1.Text
			Case ""
			Case "CodAlterno", "Ean", "Grupo", "Lote", "Unidad", "Ubicacion", "Ubic_Lote", Cl_VariablesGlobales.ProdDato1, Cl_FuncionesBD.GetEmpresaCampoString("StrParam2Producto"), Cl_FuncionesBD.GetEmpresaCampoString("StrParam3Producto")
				AnchoDes = AnchoDes - 100
			Case Else

		End Select

		Select Case Forma.CboColumna2.Text
			Case "Precio1", "Precio2", "Precio3", "Precio4", "Precio5", "Precio6", "Precio7", "Precio8", "PrecioCompra", "Costo", "Ubicacion"
				AnchoDes = AnchoDes - 80
		End Select
		Select Case Forma.CboColumna3.Text
			Case "Precio1", "Precio2", "Precio3", "Precio4", "Precio5", "Precio6", "Precio7", "Precio8", "PrecioCompra", "Costo", "Ubicacion"
				AnchoDes = AnchoDes - 80
		End Select


		If Forma.ChkFiltro4.Checked = False Then
			AnchoDes = AnchoDes + 180
		End If

		Informe.SetAnchoCampo(VCampos, 1, 120)
		Informe.SetAnchoCampo(VCampos, 2, AnchoDes)
		Select Case Forma.CboColumna1.Text
			Case ""
				Informe.SetAnchoCampo(VCampos, 3, 0)
			Case "CodAlterno", "Ean", "Grupo", "Unidad", "Lote", "Ubicacion", "Ubic_Lote", Cl_VariablesGlobales.ProdDato1, Cl_FuncionesBD.GetEmpresaCampoString("StrParam2Producto"), Cl_FuncionesBD.GetEmpresaCampoString("StrParam3Producto")
				Informe.SetAnchoCampo(VCampos, 3, 100)

			Case Else
				Cl_FuncionesForms.NoCampo()
				Informe.SetAnchoCampo(VCampos, 3, 0)

		End Select
		Informe.SetAnchoCampo(VCampos, 4, 70)
		'If Forma.ChkFiltro2.Checked Then
		'    Informe.SetAnchoCampo(VCampos, 5, 80)
		'Else
		'    Informe.SetAnchoCampo(VCampos, 5, 0)
		'End If

		Select Case Forma.CboColumna2.Text
			Case ""
				Informe.SetAnchoCampo(VCampos, 5, 0)
			Case "Precio1", "Precio2", "Precio3", "Precio4", "Precio5", "Precio6", "Precio7", "Precio8", "PrecioCompra", "Costo", "Ubicacion"
				Informe.SetAnchoCampo(VCampos, 5, 80)

			Case Else
				Cl_FuncionesForms.NoCampo()
				Informe.SetAnchoCampo(VCampos, 5, 0)
		End Select

		Select Case Forma.CboColumna3.Text
			Case ""
				Informe.SetAnchoCampo(VCampos, 6, 0)
			Case "Precio1", "Precio2", "Precio3", "Precio4", "Precio5", "Precio6", "Precio7", "Precio8", "PrecioCompra", "Costo", "Ubicacion", "Ubic_Lote"
				Informe.SetAnchoCampo(VCampos, 6, 80)

			Case Else
				Cl_FuncionesForms.NoCampo()
				Informe.SetAnchoCampo(VCampos, 6, 0)
		End Select


		If Forma.ChkFiltro4.Checked Then
			Informe.SetAnchoCampo(VCampos, 7, 80)
			Informe.SetAnchoCampo(VCampos, 8, 100)
		Else
			Informe.SetAnchoCampo(VCampos, 7, 0)
			Informe.SetAnchoCampo(VCampos, 8, 0)



		End If




		StrSql = SqlSaldos(Forma.GrupoReporte)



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

		'End If
		Informe.LlenarArr(VCampos(3), Forma.CboColumna1.Text, "Campo1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "CANT.", "Cant", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.LlenarArr(VCampos(5), Forma.CboColumna2.Text, "Campo2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), Forma.CboColumna3.Text, "Campo3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

		Informe.LlenarArr(VCampos(7), "V.UNIT", "VUnit", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(8), "V.TOTAL", "VTotal", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)






		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
		Informe.StrScript += "Private Cantidad As Double = 0" & vbCrLf
		Informe.StrScript += "Private VrTotal As Double = 0" & vbCrLf
		Informe.StrScript += "Private TCantidad As Double = 0" & vbCrLf
		Informe.StrScript += "Private TVrTotal As Double = 0" & vbCrLf


		Dim i As Integer
		Dim J As Integer
		For J = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - J + 1
			LlenarCamposGrupoSaldos(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next J
		Array.Resize(Informe.ACampos, 0)
		Dim PBolNegrilla As Boolean = True
		Dim Pborde As Integer = 0
		PintArr = 10
		PintAlto = 15

		Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(4), "Cantidad", "CantT", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
		'Informe.LlenarArr(VCampos(6), "VrUnitario", "VrUnitario", PintArr, PintAlto, 1, 1, 1, 2, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor1, False)
		'Informe.LlenarArr(VCampos(7), "VrTotal", "VrTotT", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor1, False)

		'Informe.LlenarArr(VCampos(7), "VrUnitario", "TVrUnitario", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor1, False, "TVrUnitarioImp")
		'Informe.StrScript += "Private Sub TVrUnitarioImp" & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		'Informe.StrScript += "  Try" & vbCrLf
		'Informe.StrScript += "    Valor = TVrTotal / TCantidad " & vbCrLf
		'Informe.StrScript += "  Catch ex As Exception" & vbCrLf
		'Informe.StrScript += "    Valor = 0" & vbCrLf
		'Informe.StrScript += "  End Try" & vbCrLf
		'Informe.StrScript += "  Sender.Text = Valor.ToString(""" & Cl_VariablesGlobales.FormatoIValor1 & """)" & vbCrLf
		'Informe.StrScript += "End Sub" & vbCrLf




		Informe.LlenarArr(VCampos(4), "Cantidad", "TCantidad", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "TCantidadImp")
		Informe.StrScript += "Private Sub TCantidadImp" & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		Informe.StrScript += "  Try" & vbCrLf
		Informe.StrScript += "    TCantidad = Convert.ToDouble(Sender.text)" & vbCrLf
		Informe.StrScript += "  Catch ex As Exception" & vbCrLf
		Informe.StrScript += "  End Try" & vbCrLf
		Informe.StrScript += "End Sub" & vbCrLf

		Informe.LlenarArr(VCampos(8), "VrTotal", "TVrTotal", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "TVrTotalImp")
		Informe.StrScript += "Private Sub TVrTotalImp" & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		Informe.StrScript += "  Try" & vbCrLf
		Informe.StrScript += "    TVrTotal = Convert.ToDouble(Sender.text)" & vbCrLf
		Informe.StrScript += "  Catch ex As Exception" & vbCrLf
		Informe.StrScript += "  End Try" & vbCrLf
		Informe.StrScript += "End Sub" & vbCrLf


		'Select Case Forma.CboColumna2.Text
		'    Case "Precio1", "Precio2", "Precio3", "Precio4", "Precio5", "Precio6", "Precio7", "Precio8", "Costo"
		'        Informe.LlenarArr(VCampos(5), Forma.CboColumna2.Text, PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIPrecio, False)
		'End Select
		'Select Case Forma.CboColumna3.Text
		'    Case "Precio1", "Precio2", "Precio3", "Precio4", "Precio5", "Precio6", "Precio7", "Precio8", "Costo"
		'        Informe.LlenarArr(VCampos(6), Forma.CboColumna3.Text, PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIPrecio, False)
		'End Select





		Informe.CrearTotal("Total", 5, Informe.ACampos)


		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlSaldos(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim CheckBoxMarcado As Boolean = False

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)
		RelProducto.BolRelacion = False


		StrCondicion = " Where TblSaldosInv.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicion += " And Convert(int, TblSaldosInv.IntAno) = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		StrCondicion += " And TblSaldosInv.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf

		'[753721] Se agrega condición para cuando se agregue el filtro Ubicación, genere la información de esta manera
		If RelUbicacionInv.BolRelacion = True And Cl_VariablesGlobales.SaldoXUbicacion Then
			StrCondicion += " And (TblSaldosInv.IntCantidadFinal <> TblSaldosInv.IntCantidadFinal" & vbCrLf
			If Forma.ChkFiltro1.Checked Then
				StrCondicion += "Or TblSaldosInv.IntCantidadFinal > 0" & vbCrLf
			End If
			If Forma.ChkFiltro2.Checked Then
				StrCondicion += "Or TblSaldosInv.IntCantidadFinal < 0" & vbCrLf
			End If
			If Forma.ChkFiltro3.Checked Then
				StrCondicion += "Or TblSaldosInv.IntCantidadFinal = 0" & vbCrLf
			End If

			StrCondicion += " )"
			If CInt(Forma.TxtTexto1.EditValue) <> 0 Then
				StrCondicion += "And TblSaldosInv.IntCantidadFinal < " & CInt(Forma.TxtTexto1.EditValue) & vbCrLf
			End If
		End If

		Strsql = "Select TblSaldosInv.IntEmpresa" & vbCrLf
		Strsql += ",Sum(TblSaldosInv.IntCantidadFinal) as Cantidad" & vbCrLf
		'Strsql += ",Avg(TblSaldosInv.IntValorFinal) as Costo" & vbCrLf
		Select Case Forma.CboColumna4.EditValue

			Case "Costo"
				Strsql += ",Avg(TblSaldosInv.IntValorFinal) as VrUnitario" & vbCrLf
				Strsql += ",Sum(TblSaldosInv.IntValorTotalFinal) as VrTotal" & vbCrLf
				'Case "P.Compra"
				'   Strsql += ",Avg(TblProductos.IntPrecioCompra) as VrUnitario" & vbCrLf
				'  Strsql += ",Sum(TblProductos.IntPrecioCompra * TblSaldosInv.IntCantidadFinal) as VrTotal" & vbCrLf
			Case Else
				Strsql += ",Avg(TblProductos.Int" & Forma.CboColumna4.EditValue & ") as VrUnitario" & vbCrLf
				Strsql += ",Sum(TblProductos.Int" & Forma.CboColumna4.EditValue & " * TblSaldosInv.IntCantidadFinal) as VrTotal" & vbCrLf


		End Select




		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "FROM QrySaldosInv as TblSaldosInv " & vbCrLf
		Strsql += "Inner Join TblProductos On TblSaldosInv.StrProducto = TblProductos.StrIdProducto" & vbCrLf

		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY TblSaldosInv.IntEmpresa" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf

		'[753721] Se agrega para que cuando se marque el check Solo Negativos o Solo Positivos, muestre correctamente la información
		If RelUbicacionInv.BolRelacion = False Or Cl_VariablesGlobales.SaldoXUbicacion = False Then

			Strsql += "HAVING" & vbCrLf
			Strsql += "(" & vbCrLf

			If Forma.ChkFiltro1.Checked Then
				Strsql += "SUM(TblSaldosInv.IntCantidadFinal) > 0" & vbCrLf
				CheckBoxMarcado = True
			End If

			If Forma.ChkFiltro2.Checked Then
				Strsql += If(CheckBoxMarcado, "OR ", "") & "SUM(TblSaldosInv.IntCantidadFinal) < 0" & vbCrLf
				CheckBoxMarcado = True
			End If

			If Forma.ChkFiltro3.Checked Then
				Strsql += If(CheckBoxMarcado, "OR ", "") & "SUM(TblSaldosInv.IntCantidadFinal) = 0" & vbCrLf
				CheckBoxMarcado = True
			End If

			'Cuando no se marca ningun checkbox, se muestran positivos y negativos
			If CheckBoxMarcado = False Then
				Strsql += "SUM(TblSaldosInv.IntCantidadFinal) > 0" & vbCrLf
				Strsql += "OR SUM(TblSaldosInv.IntCantidadFinal) < 0" & vbCrLf
			End If
			Strsql += ")" & vbCrLf
			'
			If CInt(Forma.TxtTexto1.EditValue) <> 0 Then
				Strsql += "AND SUM(TblSaldosInv.IntCantidadFinal) < " & CInt(Forma.TxtTexto1.EditValue) & vbCrLf
			End If
		End If

		Return Strsql

	End Function
	Private Sub LlenarCamposGrupoSaldos(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)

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
		Select Case StrCampo
			Case Cl_VariablesGlobales.DesLote
				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoFecha, False)
			Case Else
				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End Select

		Select Case Forma.CboColumna1.Text
			Case ""
			Case "CodAlterno", "Ean", "Grupo", "Unidad", "Lote", "Ubicacion", "Ubic_Lote", Cl_VariablesGlobales.ProdDato1, Cl_FuncionesBD.GetEmpresaCampoString("StrParam2Producto"), Cl_FuncionesBD.GetEmpresaCampoString("StrParam3Producto")
				Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Case "UltimoCosto"
				Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 1, 1, 2, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIPrecio, False)
			Case Else
				Cl_FuncionesForms.NoCampo()

		End Select

		Select Case Forma.CboColumna2.Text
			Case "Precio1", "Precio2", "Precio3", "Precio4", "Precio5", "Precio6", "Precio7", "Precio8", "PrecioCompra", "Costo", "Ubicacion", "UltimoCosto"
				Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, 1, 1, 1, 2, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIPrecio, False)
		End Select
		Select Case Forma.CboColumna3.Text
			Case "Precio1", "Precio2", "Precio3", "Precio4", "Precio5", "Precio6", "Precio7", "Precio8", "PrecioCompra", "Costo", "Ubicacion", "Ubic_Lote", "UltimoCosto"
				Informe.LlenarArr(VCampos(6), Campo(4), PintArr, PintAlto, 1, 1, 1, 2, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIPrecio, False)
		End Select


		'Informe.LlenarArr(VCampos(4), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
		'Informe.LlenarArr(VCampos(7), "VrUnitario", "VrUnt" & PintNivel, PintArr, PintAlto, 1, 1, 1, 2, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor1, False)
		'Informe.LlenarArr(VCampos(8), "VrTotal", "VrTotal" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor1, False)


		Informe.LlenarArr(VCampos(7), "VrUnitario", "VrUnitario" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "VrUnitarioImp" & PintNivel)
		Informe.StrScript += "Private Sub VrUnitarioImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		Informe.StrScript += "  Try" & vbCrLf
		Informe.StrScript += "    If Cantidad <> 0 Then" & vbCrLf
		Informe.StrScript += "       Valor = VrTotal / Cantidad " & vbCrLf
		Informe.StrScript += "    Else" & vbCrLf
		'Informe.StrScript += "       Valor = 0 " & vbCrLf
		Informe.StrScript += "       Valor = Sender.Text " & vbCrLf
		Informe.StrScript += "    End If" & vbCrLf
		Informe.StrScript += "  Catch ex As Exception" & vbCrLf
		Informe.StrScript += "    Valor = 0" & vbCrLf
		Informe.StrScript += "  End Try" & vbCrLf
		Informe.StrScript += "  Sender.Text = Valor.ToString(""" & Cl_VariablesGlobales.FormatoIValor & """)" & vbCrLf
		Informe.StrScript += "End Sub" & vbCrLf



		Informe.LlenarArr(VCampos(4), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "CantidadImp" & PintNivel)
		Informe.StrScript += "Private Sub CantidadImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		Informe.StrScript += "  Cantidad = 0" & vbCrLf
		Informe.StrScript += "  Try" & vbCrLf
		Informe.StrScript += "    Cantidad = Convert.ToDouble(Sender.text)" & vbCrLf
		Informe.StrScript += "  Catch ex As Exception" & vbCrLf
		Informe.StrScript += "  End Try" & vbCrLf
		Informe.StrScript += "End Sub" & vbCrLf

		Informe.LlenarArr(VCampos(8), "VrTotal", "VrTotal" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "VrTotalImp" & PintNivel)
		Informe.StrScript += "Private Sub VrTotalImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		Informe.StrScript += "  VrTotal = 0" & vbCrLf
		Informe.StrScript += "  Try" & vbCrLf
		Informe.StrScript += "    VrTotal = Convert.ToDouble(Sender.text)" & vbCrLf
		Informe.StrScript += "  Catch ex As Exception" & vbCrLf
		Informe.StrScript += "  End Try" & vbCrLf
		Informe.StrScript += "End Sub" & vbCrLf






		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
	End Sub

	Private Sub ImprimirUltimoCoto(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Dim AnchoDes As Integer
		Forma.GrupoReporte.ValidaGrupos()
		Dim VCampos(10) As Cl_VariablesGlobales.CamposInf
		AnchoDes = 350
		Informe.SetAnchoCampo(VCampos, 1, 120)
		Informe.SetAnchoCampo(VCampos, 2, AnchoDes)
		Informe.SetAnchoCampo(VCampos, 3, 10)
		Informe.SetAnchoCampo(VCampos, 4, 20)
		Informe.SetAnchoCampo(VCampos, 5, 40)
		Informe.SetAnchoCampo(VCampos, 6, 80)
		Informe.SetAnchoCampo(VCampos, 7, 100)
		Informe.SetAnchoCampo(VCampos, 8, 80)

		StrSql = SqlUltimoCosto(Forma.GrupoReporte)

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
		Informe.LlenarArr(VCampos(3), "", "Campo1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "", "Cant", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "", "Campo2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "", "Campo3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(7), "COSTO", "VUnit", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(8), "FECHA", "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

		Informe.StrScript += "Private Costo As Double = 0" & vbCrLf

		Dim i As Integer
		Dim J As Integer
		For J = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - J + 1
			LlenarCamposGrupoUltimoCosto(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next J
		Array.Resize(Informe.ACampos, 0)
		Dim PBolNegrilla As Boolean = True
		Dim Pborde As Integer = 0
		PintArr = 10
		PintAlto = 15

		Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Informe.CrearTotal("Total", 5, Informe.ACampos)

		Informe.MostrarInformeScript()
	End Sub

	Public Function SqlUltimoCosto(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)
		RelProducto.BolRelacion = False

		StrCondicion = " Where d.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf



		Strsql = ";With ultima_entrada As ( " & vbCrLf
		Strsql += "Select TblDocumentos.IntEmpresa,  TblDetalleDocumentos.StrProducto " & vbCrLf
		If Forma.GrupoReporte.MuestraDetalle("Bodega") = True Then
			Strsql += " , TblDetalleDocumentos.IntBodega " & vbCrLf
		End If

		Strsql += ", MAX(TblDocumentos.DatFecha) As DatFecha " & vbCrLf
		Strsql += "From TblDetalleDocumentos " & vbCrLf
		Strsql += "INNER Join  TblDocumentos On TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa " & vbCrLf
		Strsql += " And TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion And TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
		Strsql += " INNER Join  TblTransacciones On TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa And TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion " & vbCrLf
		Strsql += " WHERE  (TblDetalleDocumentos .IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & ") And (TblTransacciones.IntTipoTransaccion = 1) " & vbCrLf
		Strsql += "group by TblDocumentos.IntEmpresa, TblDetalleDocumentos.StrProducto  " & vbCrLf
		If Forma.GrupoReporte.MuestraDetalle("Bodega") = True Then
			Strsql += " , TblDetalleDocumentos.IntBodega " & vbCrLf
		End If

		Strsql += ") " & vbCrLf

		Strsql += " Select  u.IntEmpresa,  u.StrProducto, avg(d.IntValorUnitarioW) As Costo " & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "From tbldetalleDocumentos d inner Join ultima_entrada u  On d.StrProducto = u.StrProducto And  d.intempresa= u.intempresa " & vbCrLf
		If Forma.GrupoReporte.MuestraDetalle("Bodega") = True Then
			Strsql += "And d.intBodega = u.intbodega " & vbCrLf
		End If

		Strsql += " INNER Join  TblDocumentos  On TblDocumentos.intempresa= u.intempresa  And TblDocumentos.Datfecha = u.DatFecha " & vbCrLf
		Strsql += " And d.IntEmpresa = TblDocumentos.IntEmpresa And d.IntTransaccion = TblDocumentos.IntTransaccion And d.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
		Strsql += "      INNER Join  TblTransacciones On TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa And TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion " & vbCrLf
		Strsql += "Inner Join TblProductos On d.StrProducto = TblProductos.StrIdProducto" & vbCrLf

		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "group by u.IntEmpresa, u.StrProducto " & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf




		Return Strsql

	End Function
	Private Sub LlenarCamposGrupoUltimoCosto(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)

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
		Select Case StrCampo
			Case Cl_VariablesGlobales.DesLote
				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoFecha, False)
			Case Else
				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End Select

		Informe.LlenarArr(VCampos(7), "Costo", PintArr, PintAlto, 1, 1, 0, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "TCosto" & PintNivel)
		Informe.LlenarArr(VCampos(8), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.StrScript += "Private Sub TCosto" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		Informe.StrScript += "  Costo = 0" & vbCrLf
		Informe.StrScript += "  Try" & vbCrLf
		Informe.StrScript += "    Costo = Convert.ToDouble(Sender.text)" & vbCrLf
		Informe.StrScript += "  Catch ex As Exception" & vbCrLf
		Informe.StrScript += "  End Try" & vbCrLf
		Informe.StrScript += "End Sub" & vbCrLf

		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
	End Sub

	Private Sub ImprimirEnsamble(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()
		Dim VCampos(5) As Cl_VariablesGlobales.CamposInf

		Informe.SetAnchoCampo(VCampos, 1, 100)
		'se valida si el campo de la columna 1 es Ubicacion para cambiar los tamaños de los campos
		Select Case Forma.CboColumna1.Text
			Case "Ubicacion"
				Informe.SetAnchoCampo(VCampos, 2, 400)
			Case Else
				Informe.SetAnchoCampo(VCampos, 2, 500)
		End Select
		Informe.SetAnchoCampo(VCampos, 3, 100)
		Informe.SetAnchoCampo(VCampos, 4, 100)
		Informe.SetAnchoCampo(VCampos, 5, 100)




		StrSql = SqlEnsamble(Forma.GrupoReporte)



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
		Select Case Forma.CboColumna1.Text
			Case "Ubicacion"
				Informe.LlenarArr(VCampos(3), "UBICACIÓN", "Ubi", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(4), "CANTIDAD", "Cant", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(5), "COSTO", "COSTO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
			Case Else
				Informe.LlenarArr(VCampos(3), "CANTIDAD", "Cant", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(4), "COSTO", "COSTO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

		End Select

		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
		Dim i As Integer
		Dim J As Integer
		For J = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - J + 1
			LlenarCamposGrupoEnsamble(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next J
		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		'Informe.LlenarArr(VCampos(4), "Costo", "CostoT", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(4), "Costo", "CostoT", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n2", False)





		Informe.CrearTotal("Total", 5, Informe.ACampos)


		Informe.MostrarInformeScript()
	End Sub
	Public Function SqlEnsamble(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim Bodega As New HgiComboTabla

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)
		RelProducto.BolRelacion = True
		Bodega.TxtClave.Text = "*"

		Cl_FuncionesBD.QryTmpProductos(Bodega)



		StrCondicion = " Where TblEnsamble.IntEmpresa >= 0" & vbCrLf
		'StrCondicion += " And TblSaldosInv.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		'StrCondicion += " And TblSaldosInv.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		'StrCondicion += " And TblSaldosInv.IntCantidadFinal <> 0" & vbCrLf
		'If Forma.ChkFiltro1.Checked Then
		'StrCondicion += " And TblSaldosInv.IntCantidadFinal < 0" & vbCrLf
		'End If
		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf

		Strsql = "Select TblEnsamble.IntEmpresa" & vbCrLf
		Strsql += ",Sum(TblEnsamble.IntCantidad) As Cantidad" & vbCrLf

		Strsql += ",Sum(TmpProductos.IntValorFinal) * Sum(TblEnsamble.IntCantidad) As Costo" & vbCrLf
		'Strsql += ",(Sum(TblSaldosInv.IntValorTotalFinal) / (Sum(TblSaldosInv.IntCantidadFinal) + .00001)) * Sum(TblEnsamble.IntCantidad) As Costo" & vbCrLf




		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "FROM TblEnsamble" & vbCrLf
		'Strsql += "LEFT JOIN QrySaldosInv As TblSaldosInv On TblEnsamble.StrProductoSecundario = TblSaldosInv.StrProducto" & vbCrLf
		Strsql += "Left Join TmpProductos On TblEnsamble.StrProductoSecundario = TmpProductos.StrProducto" & vbCrLf

		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY TblEnsamble.IntEmpresa" & vbCrLf
		Strsql += ",TblEnsamble.IntOrden " & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf

		Strsql += "ORDER BY TblEnsamble.IntOrden"

		Return Strsql

	End Function
	Private Sub LlenarCamposGrupoEnsamble(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)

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
				Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				'Informe.LlenarArr(VCampos(3), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
				'Informe.LlenarArr(VCampos(4), "Costo", "Costo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
				Select Case Forma.CboColumna1.Text
					Case "Ubicacion"
						If StrCampo = "Componente" Then
							Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
						End If

						Informe.LlenarArr(VCampos(4), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n3", False)
						Informe.LlenarArr(VCampos(5), "Costo", "Costo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n2", False)

					Case Else
						Informe.LlenarArr(VCampos(3), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n3", False)
						Informe.LlenarArr(VCampos(4), "Costo", "Costo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n2", False)
				End Select







		End Select

		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
	End Sub

	Private Sub ImprimirSaldosVsPedidos(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Try
			Forma.GrupoReporte.ValidaGrupos()
			Dim VCampos(10) As Cl_VariablesGlobales.CamposInf


			Informe.SetAnchoCampo(VCampos, 1, 80)
			Informe.SetAnchoCampo(VCampos, 2, 300)
			Informe.SetAnchoCampo(VCampos, 3, 80)
			Informe.SetAnchoCampo(VCampos, 4, 80)
			Informe.SetAnchoCampo(VCampos, 5, 80)
			Informe.SetAnchoCampo(VCampos, 6, 80)
			Informe.SetAnchoCampo(VCampos, 7, 100)



			StrSql = SqlSaldosVsPedidos(Forma.GrupoReporte)
			If Forma.ChkFiltro3.Checked <> PGrupoReporte.MuestraDetalle("ProductoPpal") Then
				Cl_FuncionesForms.MensajeAdvertencia("Cuando se selecciona la opción Componentes, es Necesario Incluir el Producto Principal")
				Exit Sub

			End If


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
			Informe.LlenarArr(VCampos(3), "SALDO", "SALDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(4), "PEDIDO", "PEDIDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(5), "DIFERENCIA", "DIFERENCIA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(6), "V.UNIT", "VUnit", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Informe.LlenarArr(VCampos(7), "V.TOTAL", "VTotal", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




			Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

			Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
			Informe.StrScript += "Private TCantidad As Double = 0" & vbCrLf
			Informe.StrScript += "Private TVrTotal As Double = 0" & vbCrLf


			Dim i As Integer
			Dim J As Integer
			For J = 1 To PGrupoReporte.VUltimo
				i = PGrupoReporte.VUltimo - J + 1
				LlenarCamposGrupoSaldosVsPedidos(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
			Next J
			Array.Resize(Informe.ACampos, 0)
			Dim PBolNegrilla As Boolean = True
			Dim Pborde As Integer = 0
			PintArr = 10
			PintAlto = 15
			Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

			Informe.LlenarArr(VCampos(3), "Saldo", "TSaldo", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
			Informe.LlenarArr(VCampos(4), "Pedido", "TPedido", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
			Informe.LlenarArr(VCampos(5), "Diferencia", "TDiferencia", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
			Informe.LlenarArr(VCampos(7), "VrTotal", "TVrTotal", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


			'Informe.LlenarArr(VCampos(5), "VrUnitario", "TVrUnitario", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor1, False, "TVrUnitarioImp")
			'Informe.StrScript += "Private Sub TVrUnitarioImp" & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
			'Informe.StrScript += "  Try" & vbCrLf
			'Informe.StrScript += "    Valor = TVrTotal / TCantidad " & vbCrLf
			'Informe.StrScript += "  Catch ex As Exception" & vbCrLf
			'Informe.StrScript += "    Valor = 0" & vbCrLf
			'Informe.StrScript += "  End Try" & vbCrLf
			'Informe.StrScript += "  Sender.Text = Valor.ToString(""#,###.0"")" & vbCrLf
			'Informe.StrScript += "End Sub" & vbCrLf



			'Informe.LlenarArr(VCampos(4), "Cantidad", "TCantidad", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "TCantidadImp")
			'Informe.StrScript += "Private Sub TCantidadImp" & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
			'Informe.StrScript += "  Try" & vbCrLf
			'Informe.StrScript += "    TCantidad = Convert.ToDouble(Sender.text)" & vbCrLf
			'Informe.StrScript += "  Catch ex As Exception" & vbCrLf
			'Informe.StrScript += "  End Try" & vbCrLf
			'Informe.StrScript += "End Sub" & vbCrLf

			'Informe.LlenarArr(VCampos(7), "VrTotal", "TVrTotal", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "TVrTotalImp")
			'Informe.StrScript += "Private Sub TVrTotalImp" & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
			'Informe.StrScript += "  Try" & vbCrLf
			'Informe.StrScript += "    TVrTotal = Convert.ToDouble(Sender.text)" & vbCrLf
			'Informe.StrScript += "  Catch ex As Exception" & vbCrLf
			'Informe.StrScript += "  End Try" & vbCrLf
			'Informe.StrScript += "End Sub" & vbCrLf





			Informe.CrearTotal("Total", 5, Informe.ACampos)


			Informe.MostrarInformeScript()
		Catch ex As Exception
			Throw ex
		End Try
	End Sub
	Public Function SqlSaldosVsPedidos(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		Dim StrCondicion1 As String
		Dim Transaccion As New HgiComboTabla

		Transaccion = PGruponivel.GetTabla("TblTransacciones")
		If Transaccion Is Nothing Then
			Try
				Transaccion = New HgiComboTabla
				Transaccion.TxtClave.Text = "*"
			Catch ex As Exception

			End Try

		End If
		Cl_FuncionesBD.QryInvPed(Transaccion)

		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)
		RelProducto.BolRelacion = True




		StrCondicion = " Where TblInvPed.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf
		'StrCondicion += " And (TblSaldosInv.IntCantidadFinal <> TblSaldosInv.IntCantidadFinal" & vbCrLf
		'If Forma.ChkFiltro1.Checked Then
		'    StrCondicion += "Or TblSaldosInv.IntCantidadFinal > 0" & vbCrLf
		'End If

		'StrCondicion += " )"



		StrCondicion1 = "Having TblInvPed.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

		If Forma.ChkFiltro1.Checked Then
			StrCondicion1 += "And Sum(TblInvPed.IntPedido) <> 0" & vbCrLf
		End If

		If Forma.ChkFiltro2.Checked Then
			StrCondicion1 += "And Sum(TblInvPed.IntSaldo - TblInvPed.IntPedido) < 0" & vbCrLf
		End If


		Strsql = "Select TblInvPed.IntEmpresa" & vbCrLf
		Strsql += ",Sum(TblInvPed.IntSaldo) As Saldo" & vbCrLf
		Strsql += ",Sum(TblInvPed.IntPedido) As Pedido" & vbCrLf
		Strsql += ",Sum(TblInvPed.IntSaldo - TblInvPed.IntPedido) As Diferencia" & vbCrLf
		Strsql += ",Avg(TblInvPed.IntValor) As VrUnitario" & vbCrLf
		Strsql += ",Sum(TblInvPed.IntSaldo) * Avg(TblInvPed.IntValor) As VrTotal" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql += "FROM QryInvPed As TblInvPed " & vbCrLf
		'Strsql += "Full Join TblProductos On TblSaldosInv.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		'Strsql += "Inner Join TblProductos On TblSaldosInv.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		'Strsql += "Left Join TblProductos On TblSaldosInv.StrProducto = TblProductos.StrIdProducto" & vbCrLf
		'Strsql += "Right Join TblProductos On TblSaldosInv.StrProducto = TblProductos.StrIdProducto" & vbCrLf

		Strsql += EvaluarRelaciones() & vbCrLf
		Strsql += StrCondicion & vbCrLf
		Strsql += "GROUP BY TblInvPed.IntEmpresa" & vbCrLf
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf
		Strsql += StrCondicion1 & vbCrLf





		Return Strsql

	End Function
	Private Sub LlenarCamposGrupoSaldosVsPedidos(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)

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
		Informe.LlenarArr(VCampos(3), "Saldo", "Saldo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(4), "Pedido", "Pedido" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(5), "Diferencia", "Diferencia" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
		Informe.LlenarArr(VCampos(7), "VrTotal", "VrTotal" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

		Select Case StrCampo
			Case "Producto"
				Informe.LlenarArr(VCampos(6), "VrUnitario", "VrUnt" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
			Case Else
				Informe.LlenarArr(VCampos(6), "", "VrUnt" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)




		End Select
		'If Forma.ChkFiltro2.Checked Then
		'    If StrCampo = "Producto" Then
		'        Informe.LlenarArr(VCampos(5), StrDescripcion3, "Precio" & PintNivel, PintArr, PintAlto, 1, 1, 1, 2, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor1, False)
		'    End If
		'End If

		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
	End Sub

	''' <summary>
	''' Realiza la actualizacion de los campos de reorden,proveedor y precio de compra
	''' </summary>
	''' <param name="Strsql">query con los datos del informe</param>
	''' <remarks></remarks>
	Public Sub ActualizarMaxMin(ByVal Strsql As String)
		Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
		Dim Lector As DataTable
		Dim Lector1 As DataTable = New DataTable()

		Try
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

			Dim J As Integer
			For J = 0 To Lector.Rows.Count - 1

				Lector1 = GetTblProductosTercero(Lector.Rows(J)("Producto"))

				Strsql = "UPDATE TblMaxMinInf" & vbCrLf
				If Lector1.Rows.Count >= 1 Then
					Strsql += " Set TblMaxMinInf.StrProveedor= '" & Lector1.Rows(0)("Tercero") & "'" & vbCrLf
					Strsql += ",TblMaxMinInf.IntPrecioCompra=" & Lector1.Rows(0)("Precio") & vbCrLf
					Strsql += ",TblMaxMinInf.StrMoneda='" & Lector1.Rows(0)("Moneda") & "'" & vbCrLf
				Else
					Strsql += " SET TblMaxMinInf.StrProveedor='0'" & vbCrLf
					Strsql += ",TblMaxMinInf.IntPrecioCompra=0 " & vbCrLf
					Strsql += ",TblMaxMinInf.StrMoneda='0' " & vbCrLf
				End If
				Strsql += ",TblMaxMinInf.IntReorden=" & Math.Round(Lector.Rows(J)("Reorden")) & vbCrLf

				Strsql = Strsql & " FROM TblMaxMinInf " & vbCrLf
				Strsql = Strsql & " INNER JOIN TblProductos ON TblMaxMinInf.StrProducto = TblProductos.StrIdProducto " & vbCrLf
				Strsql = Strsql & "Where StrUsuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
				Strsql = Strsql & "And  StrProducto = '" & Lector.Rows(J)("Producto") & "'" & vbCrLf

				Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Next
		Catch ex As Exception
			Throw ex
		End Try


	End Sub

	''' <summary>
	''' Obtiene el tercero y el precio segun el producto
	''' </summary>
	''' <param name="productos">codigo del producto</param>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function GetTblProductosTercero(ByVal productos As String) As DataTable
		Dim Cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
		Dim dt As DataTable = New DataTable()
		Dim StrSql As String

		StrSql = "Select StrTercero as Tercero" & vbCrLf
		StrSql += ",IntPrecio as Precio" & vbCrLf
		StrSql += ",StrMoneda as Moneda" & vbCrLf
		StrSql += "From TblProductosTercero" & vbCrLf
		StrSql += "Where StrProducto = '" & productos & "'" & vbCrLf
		StrSql += "And IntOrden = 1" & vbCrLf

		dt = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

		Return dt
	End Function
End Class
