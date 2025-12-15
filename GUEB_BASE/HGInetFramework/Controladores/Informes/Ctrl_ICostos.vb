Imports FworkHgi
Imports System.IO
Public Class Ctrl_ICostos

    Private Forma As FrmICostos

    Dim StrCondicion As String = ""
    Dim IntExpresado As Long = 1
    Public Structure Relaciones
        Dim StrRelacion As String
        Dim BolRelacion As Boolean
    End Structure
    Dim RelProducto As Relaciones
    Dim RelLinea As Relaciones
    Dim PGrupo As Relaciones
    Dim RelUnidad As Relaciones
    Dim PTransaccion As Relaciones
    Dim PDocumentoX As Relaciones
    Dim RelTercero As Relaciones
    Dim RelTerParametro1 As Relaciones
    Dim RelTerParametro2 As Relaciones
	Dim PVendedor As Relaciones
	Dim PVendedorDetalle As Relaciones
    Dim RelBodegaE As Relaciones
    Dim RelBodegaDet As Relaciones
	Dim RelSucursal As Relaciones
	Dim RelCcosto As Relaciones
	Dim PSubCCosto As Relaciones
    Dim RelLote As Relaciones
    Dim RelCiudad As Relaciones
    Dim RelZona As Relaciones
    Dim RelDependencia As Relaciones

    Dim PintAlto As Integer
    Dim PintArr As Integer


    Sub New(ByVal _forma As FrmICostos)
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
                Case "Utilidad Operativa"
                    ImprimirUtilidad(Forma.GrupoReporte, Fuente, Tamano)
                Case Else
            End Select
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub



    Public Sub CargarComboLista(ByVal Pinforme As String)
        Select Case Pinforme

            Case "Utilidad Operativa"
                ReDim Forma.GrupoReporte.ALista(19)
                Forma.GrupoReporte.ALista(0) = "Bodega"
				Forma.GrupoReporte.ALista(1) = "BodegaDet"
				Forma.GrupoReporte.ALista(2) = "CCosto"
				Forma.GrupoReporte.ALista(3) = "Documento"
				Forma.GrupoReporte.ALista(4) = "Grupo"
				Forma.GrupoReporte.ALista(5) = "Linea"
				Forma.GrupoReporte.ALista(6) = "Producto"
				Forma.GrupoReporte.ALista(7) = "SubCCosto"
				Forma.GrupoReporte.ALista(8) = "Sucursal"
				Forma.GrupoReporte.ALista(9) = "Transaccion"
				Forma.GrupoReporte.ALista(10) = "Tercero"
				Forma.GrupoReporte.ALista(11) = "Unidad"
				Forma.GrupoReporte.ALista(12) = "Vendedor"
				Forma.GrupoReporte.ALista(13) = Cl_VariablesGlobales.TerParametro1
				Forma.GrupoReporte.ALista(14) = Cl_VariablesGlobales.TerParametro2
				Forma.GrupoReporte.ALista(15) = "VendedorDetalle"
                Forma.GrupoReporte.ALista(16) = "Lote"
                Forma.GrupoReporte.ALista(17) = "Ciudad"
                Forma.GrupoReporte.ALista(18) = "Zona"
                Forma.GrupoReporte.ALista(19) = "Dependencia"

            Case Else
                ReDim Forma.GrupoReporte.ALista(0)

        End Select
    End Sub
    Private Sub SetRelaciones()
        Select Case Forma.Informe.CboInforme.Text
            Case "Utilidad Operativa"
                RelProducto.StrRelacion = "LEFT JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
                RelLinea.StrRelacion = "LEFT JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea" & vbCrLf
                PGrupo.StrRelacion = "LEFT JOIN TblGrupos ON TblProductos.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
                RelUnidad.StrRelacion = "LEFT JOIN TblUnidades ON TblDetalleDocumentos.StrUnidad = TblUnidades.StrIdUnidad" & vbCrLf
                PTransaccion.StrRelacion = "LEFT JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
                'PDocumento.StrRelacion = " INNER JOIN TblDocumentos ON TblCostoVentas.IntEmpresa = TblDocumentos.IntEmpresa and TblCostoVentas.IntTransaccion = TblDocumentos.IntTransaccion and TblCostoVentas.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
                RelTercero.StrRelacion = "LEFT JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                RelTerParametro1.StrRelacion = "LEFT JOIN TblTerParametro1 ON TblTerceros.StrParametro1 = TblTerParametro1.StrIdParametro" & vbCrLf
                RelTerParametro2.StrRelacion = "LEFT JOIN TblTerParametro2 ON TblTerceros.StrParametro2 = TblTerParametro2.StrIdParametro" & vbCrLf
				PVendedor.StrRelacion = "LEFT JOIN TblVendedores ON TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor" & vbCrLf
				PVendedorDetalle.StrRelacion = "LEFT JOIN TblVendedores as TblVendedoresDetalle ON TblDetalleDocumentos.StrVendedor = TblVendedoresDetalle.StrIdVendedor" & vbCrLf
                RelBodegaE.StrRelacion = "LEFT JOIN TblBodegas ON TblDocumentos.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
                RelBodegadet.StrRelacion = "LEFT JOIN TblBodegas as TblBodegasDet ON TblDetalleDocumentos.IntBodega = TblBodegasDet.IntIdBodega" & vbCrLf
                RelSucursal.StrRelacion = "LEFT JOIN TblSucursales ON TblDocumentos.IntEmpresa = TblSucursales.IntEmpresa and TblDocumentos.StrSucursal = TblSucursales.StrIdSucursal" & vbCrLf
                RelCcosto.StrRelacion = "LEFT JOIN TblCCosto ON TblDocumentos.IntEmpresa = TblCCosto.IntEmpresa and TblDocumentos.StrCCosto = TblCCosto.StrIdCCosto" & vbCrLf
                PSubCCosto.StrRelacion = "LEFT JOIN TblSubCCosto ON TblDocumentos.IntEmpresa = TblSubCCosto.IntEmpresa And TblDocumentos.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" & vbCrLf
                RelLote.StrRelacion = "lEFT JOIN TblLotes ON TblDetalleDocumentos.StrProducto = TblLotes.StrProducto AND TblDetalleDocumentos.StrLote = TblLotes.StrLote AND TblDetalleDocumentos.StrTalla = TblLotes.StrTalla AND "
                RelLote.StrRelacion += " TblDetalleDocumentos.StrColor = TblLotes.StrColor" & vbCrLf
                RelCiudad.StrRelacion = " LEFT JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
                RelDependencia.StrRelacion = "LEFT JOIN TblVinculados ON TblDocumentos.IntVinculado = TblVinculados.IntIdVinculado and TblTerceros.StrIdTercero = TblVinculados.StrTercero" & vbCrLf
                RelZona.StrRelacion = " LEFT JOIN tblzonas ON TblZonas.strIdzona = TblCiudades.StrZona" & vbCrLf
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
        Select Case Forma.Informe.CboInforme.Text

            Case "Utilidad Operativa"
                EvaluarCampos(PGruponivel)
            Case Else




        End Select
    End Sub
    Private Sub QuitaRelaciones()
        RelProducto.BolRelacion = False
        RelLinea.BolRelacion = False
        PGrupo.BolRelacion = False
        RelUnidad.BolRelacion = False
        PTransaccion.BolRelacion = False
        RelTercero.BolRelacion = False
        RelTerParametro1.BolRelacion = False
        RelTerParametro2.BolRelacion = False
        PVendedor.BolRelacion = False
        RelBodegaE.BolRelacion = False
        RelBodegaDet.BolRelacion = False
		RelSucursal.BolRelacion = False
		RelCcosto.BolRelacion = False
		PSubCCosto.BolRelacion = False
		PVendedorDetalle.BolRelacion = False
        RelLote.BolRelacion = False
        RelDependencia.BolRelacion = False
        RelCiudad.BolRelacion = False
        RelZona.BolRelacion = False

    End Sub
    Private Function EvaluarRelaciones() As String
        Dim Strsql As String = ""
        If RelProducto.BolRelacion Then
            Strsql += RelProducto.StrRelacion
        End If
        If RelLinea.BolRelacion Then
            Strsql += RelLinea.StrRelacion
        End If
        If PGrupo.BolRelacion Then
            Strsql += PGrupo.StrRelacion
        End If
        If RelUnidad.BolRelacion Then
            Strsql += RelUnidad.StrRelacion
        End If
        If PTransaccion.BolRelacion Then
            Strsql += PTransaccion.StrRelacion
        End If
        'If PDocumento.BolRelacion Then
        'Strsql += PDocumento.StrRelacion
        'End If
        If RelTercero.BolRelacion Then
            Strsql += RelTercero.StrRelacion
        End If
        If RelTerParametro1.BolRelacion Then
            Strsql += RelTerParametro1.StrRelacion
        End If
        If RelTerParametro2.BolRelacion Then
            Strsql += RelTerParametro2.StrRelacion
        End If
        If PVendedor.BolRelacion Then
            Strsql += PVendedor.StrRelacion
        End If
		If PVendedorDetalle.BolRelacion Then
			Strsql += PVendedorDetalle.StrRelacion
		End If
        If RelBodegaE.BolRelacion Then
            Strsql += RelBodegaE.StrRelacion
        End If
        If RelBodegaDet.BolRelacion Then
            Strsql += RelBodegaDet.StrRelacion
		End If
		If RelSucursal.BolRelacion Then
			Strsql += RelSucursal.StrRelacion
		End If
		If RelCcosto.BolRelacion Then
			Strsql += RelCcosto.StrRelacion
		End If
		If PSubCCosto.BolRelacion Then
			Strsql += PSubCCosto.StrRelacion
		End If
        If RelLote.BolRelacion Then
            Strsql += RelLote.StrRelacion
        End If
        If RelCiudad.BolRelacion Then
            Strsql += RelCiudad.StrRelacion
        End If
        If RelDependencia.BolRelacion Then
            Strsql += RelDependencia.StrRelacion
        End If
        If RelZona.BolRelacion Then
            Strsql += RelZona.StrRelacion
        End If

        Return Strsql

    End Function



    Private Sub ImprimirUtilidad(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(34) As Cl_VariablesGlobales.CamposInf

        Forma.GrupoReporte.ValidaGrupos()




        Informe.SetAnchoCampo(VCampos, 1, 70)
        Informe.SetAnchoCampo(VCampos, 2, 150)
        Informe.SetAnchoCampo(VCampos, 3, 60)
        Informe.SetAnchoCampo(VCampos, 4, 70)
        Informe.SetAnchoCampo(VCampos, 5, 80)
        Informe.SetAnchoCampo(VCampos, 6, 70)
        Informe.SetAnchoCampo(VCampos, 7, 80)
        Informe.SetAnchoCampo(VCampos, 8, 70)
        Informe.SetAnchoCampo(VCampos, 9, 70)
        Informe.SetAnchoCampo(VCampos, 10, 40)
        Informe.SetAnchoCampo(VCampos, 11, 40)


        Informe.SetAnchoCampo(VCampos, 21, 70)
        Informe.SetAnchoCampo(VCampos, 22, 250)

        Informe.SetAnchoCampo(VCampos, 31, 70)
        Informe.SetAnchoCampo(VCampos, 32, 50)
        Informe.SetAnchoCampo(VCampos, 33, 50)
        Informe.SetAnchoCampo(VCampos, 34, 50)



        StrSql = SqlUtilidad(Forma.GrupoReporte)

        PstrInforme = Forma.Informe.Titulo.Text

        If Forma.Intervalo.OptIntervalo.SelectedIndex = 0 Then
            PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        Else
            PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue

        End If
        If IntExpresado > 1 Then
            PstrCaracteristicas += "  Expresado en  " & Forma.ExpresadoEn.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        If PGrupoReporte.MuestraDetalle("Documento") Or PGrupoReporte.MuestraDetalle("Tipo") Then
        End If
        
        Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(3), "CANTIDAD", "CANTIDAD", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "VR.UNITARIO", "VRUNITARIO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "VR.TOTAL", "VRTOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "CT.UNITARIO", "CTUNITARIO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "CT.TOTAL", "CTTOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "UT.UNITARIO", "UTUNITARIO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "UT.TOTAL", "UTTOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), "PAR", "PAR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(11), "% UTIL", "POR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Informe.StrScript += "Private VGCantidad As Double = 0" & vbCrLf
        Informe.StrScript += "Private VGValorTotal As Double = 0" & vbCrLf
        Informe.StrScript += "Private VGCostoTotal As Double = 0" & vbCrLf
        Informe.StrScript += "Private VGUtTotal As Double = 0" & vbCrLf

        Informe.StrScript += "Private VTValorTotal As Double = 0" & vbCrLf
        Informe.StrScript += "Private VTCostoTotal As Double = 0" & vbCrLf
        Informe.StrScript += "Private VTUtTotal As Double = 0" & vbCrLf
        

        
        Dim i As Integer
        Dim j As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoUtilidad(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j


        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Dim PbolNegrilla As Boolean = True
        Dim Pborde As Integer = 0

		Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Cantidad", "Cantidad", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        


        Informe.LlenarArr(VCampos(10), "Pareto", "TPareto", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "p0", False, "TParetoImp")
        Informe.StrScript += "Private Sub TParetoImp(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    Valor = 0" & vbCrLf
        Informe.StrScript += "    If VTUtTotal > 0 then" & vbCrLf
        Informe.StrScript += "       Valor = (VTUtTotal / VTUtTotal) * 100 " & vbCrLf
        Informe.StrScript += "    End if" & vbCrLf

        Informe.StrScript += "    Sender.text = Valor.ToString(""n2"")" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf


        Informe.LlenarArr(VCampos(11), "Porcentaje", "TPorcentaje", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "p0", False, "TPorcentajeImp")
        Informe.StrScript += "Private Sub TPorcentajeImp(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    Valor = 0" & vbCrLf
        If Cl_FuncionesBD.GetEmpresaCampoByte("IntPorUtilidadSobreVenta") = 1 Then
            Informe.StrScript += "    If VTValorTotal > 0 then" & vbCrLf
            Informe.StrScript += "       Valor = (VTUtTotal / VTValorTotal) * 100 " & vbCrLf
            Informe.StrScript += "    End if" & vbCrLf
        Else
            Informe.StrScript += "    If VTCostoTotal > 0 then" & vbCrLf
            Informe.StrScript += "       Valor = (VTUtTotal / VTCostoTotal) * 100" & vbCrLf
            Informe.StrScript += "    End if" & vbCrLf
        End If
        Informe.StrScript += "    Sender.text = Valor.ToString(""n2"")" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf



        Informe.LlenarArr(VCampos(5), "VrTotal", "TVrTotal", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "TVrTotalImp")
        Informe.StrScript += "Private Sub TVrTotalImp(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    VTValorTotal = Convert.ToDouble(Sender.text)" & vbCrLf
        Informe.StrScript += "    VGValorTotal = 0" & vbCrLf
        Informe.StrScript += "    VGCantidad = 0" & vbCrLf

        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf

        Informe.LlenarArr(VCampos(7), "CostoTotal", "TCostoTotal", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "TCostoTotalImp")
        Informe.StrScript += "Private Sub TCostoTotalImp(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    VTCostoTotal = Convert.ToDouble(Sender.text)" & vbCrLf
        Informe.StrScript += "    VGCostoTotal = 0" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf

        Informe.LlenarArr(VCampos(9), "UtTotal", "TUtTotal", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "TUtTotalImp")
        Informe.StrScript += "Private Sub TUtTotalImp(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    VTUtTotal = Convert.ToDouble(Sender.text)" & vbCrLf
        Informe.StrScript += "    VGUtTotal = 0" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "    VTUtTotal = 0" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf



        Informe.CrearTotal("Total", 5, Informe.ACampos)


        

        Informe.MostrarInformeScript()

    End Sub
    Public Function SqlUtilidad(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        Dim Tipo As Byte = 0
        Dim StrUtilidadT As String
        Dim StrValorT As String
        Dim StrCostoT As String
        
        'Call Cl_FuncionesBD.GeneraCosto(Forma.Intervalo.FechaI.Text, Forma.Intervalo.FechaF.Text, 0, 1)

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        PTransaccion.BolRelacion = True

        StrCondicion = " Where TblDocumentos.IntEmpresa  = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            StrCondicion += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrCondicion += "And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Else
            StrCondicion += "And TblDocumentos.DatFecha >= '" & Forma.Intervalo.FechaI.Text & "'" & vbCrLf
            StrCondicion += "And TblDocumentos.DatFecha <= '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
        End If
        StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf
        StrCondicion += "And TblTransacciones.IntFactura =1" & vbCrLf
        StrCondicion += "And TblDetalleDocumentos.IntCantidadDoc <> 0" & vbCrLf
        If Forma.ChkFiltro1.Checked Then
            StrCondicion += " And TblProductos.IntKardex = 1" & vbCrLf
            RelProducto.BolRelacion = True
        End If



        'Strsql = "SELECT  TblDocumentos.IntEmpresa as Empresa"
        'Strsql += ",Sum(TblDetalleDocumentos.IntCantidad * tbltransacciones.IntUtilidad) as Cantidad" & vbCrLf
        'Strsql += ",Sum((TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento)  * tbltransacciones.IntUtilidad) as VrTotal" & vbCrLf
        'Strsql += ",Sum(TblDetalleDocumentos.IntValorCosto * tbltransacciones.IntUtilidad) as CostoTotal" & vbCrLf
        'Strsql += ",Sum((TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento) * tbltransacciones.IntUtilidad) - Sum(TblDetalleDocumentos.IntValorCosto * tbltransacciones.IntUtilidad)   as UtTotal"

        StrValorT = "Sum((TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento)  * tbltransacciones.IntUtilidad)"
        StrCostoT = "Sum(TblDetalleDocumentos.IntValorCosto * tbltransacciones.IntUtilidad)"
        StrUtilidadT = StrValorT & " - " & StrCostoT
        StrValorT = "((TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento)  * tbltransacciones.IntUtilidad)" & vbCrLf
        StrCostoT = "(TblDetalleDocumentos.IntValorCosto * tbltransacciones.IntUtilidad)" & vbCrLf
        StrUtilidadT = StrValorT & " - " & StrCostoT & vbCrLf
        Strsql = "SELECT  TblDocumentos.IntEmpresa as Empresa"
        Strsql += ",Sum(TblDetalleDocumentos.IntCantidad * tbltransacciones.IntUtilidad) as Cantidad" & vbCrLf
        Strsql += ",Sum(" & StrValorT & ") as VrTotal" & vbCrLf
        Strsql += ",Sum(" & StrCostoT & ") as CostoTotal" & vbCrLf
        Strsql += ",Sum(" & StrUtilidadT & ")  as UtTotal" & vbCrLf
        If Cl_FuncionesBD.GetEmpresaCampoByte("IntPorUtilidadSobreVenta") = 1 Then
            
            Strsql += ",case Sum(" & StrValorT & ")" & vbCrLf
            Strsql += "when  0 then 0" & vbCrLf
            Strsql += "else "
            Strsql += "Sum(" & StrUtilidadT & ") / (Sum(" & StrValorT & ") + .0001) * 100 " & vbCrLf
            Strsql += "End"
            Strsql += " as porcentaje"
        Else
            Strsql += ",case Sum(" & StrCostoT & ")" & vbCrLf
            Strsql += "when  0 then 0" & vbCrLf
            Strsql += "else "
            Strsql += "Sum(" & StrUtilidadT & ") / (Sum(" & StrCostoT & ") + .0001) * 100 " & vbCrLf
            Strsql += "End"
            Strsql += " as porcentaje"
        End If
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblDetalleDocumentos " & vbCrLf
        Strsql += "Inner join TblDocumentos on TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa and TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion and TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += " GROUP BY TblDocumentos.IntEmpresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        Return Strsql
    End Function
    Public Function XSqlUtilidad(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        Dim Tipo As Byte = 0
        Dim StrUtilidadT As String
        Dim StrValorT As String
        Dim StrCostoT As String

        'Call Cl_FuncionesBD.GeneraCosto(Forma.Intervalo.FechaI.Text, Forma.Intervalo.FechaF.Text, 0, 1)

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        PTransaccion.BolRelacion = True

        StrCondicion = " Where TblDocumentos.IntEmpresa  = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            StrCondicion += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrCondicion += "And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Else
            StrCondicion += "And TblDocumentos.DatFecha >= '" & Forma.Intervalo.FechaI.Text & "'" & vbCrLf
            StrCondicion += "And TblDocumentos.DatFecha <= '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
        End If
        StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf
        StrCondicion += "And TblTransacciones.IntFactura =1" & vbCrLf
        StrCondicion += "And TblDetalleDocumentos.IntCantidadDoc <> 0" & vbCrLf
        If Forma.ChkFiltro1.Checked Then
            StrCondicion += " And TblProductos.IntKardex = 1" & vbCrLf
            RelProducto.BolRelacion = True
        End If



        'Strsql = "SELECT  TblDocumentos.IntEmpresa as Empresa"
        'Strsql += ",Sum(TblDetalleDocumentos.IntCantidad * tbltransacciones.IntUtilidad) as Cantidad" & vbCrLf
        'Strsql += ",Sum((TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento)  * tbltransacciones.IntUtilidad) as VrTotal" & vbCrLf
        'Strsql += ",Sum(TblDetalleDocumentos.IntValorCosto * tbltransacciones.IntUtilidad) as CostoTotal" & vbCrLf
        'Strsql += ",Sum((TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento) * tbltransacciones.IntUtilidad) - Sum(TblDetalleDocumentos.IntValorCosto * tbltransacciones.IntUtilidad)   as UtTotal"

        StrValorT = "Sum((TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento)  * tbltransacciones.IntUtilidad)"
        StrCostoT = "Sum(TblDetalleDocumentos.IntValorCosto * tbltransacciones.IntUtilidad)"
        StrUtilidadT = StrValorT & " - " & StrCostoT
        StrValorT = "((TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento)  * tbltransacciones.IntUtilidad)" & vbCrLf
        StrCostoT = "(TblDetalleDocumentos.IntValorCosto * tbltransacciones.IntUtilidad)" & vbCrLf
        StrUtilidadT = StrValorT & " - " & StrCostoT & vbCrLf
        Strsql = "SELECT  TblDocumentos.IntEmpresa as Empresa"
        Strsql += ",Sum(TblDetalleDocumentos.IntCantidad * tbltransacciones.IntUtilidad) as Cantidad" & vbCrLf
        Strsql += ",Sum(" & StrValorT & ") as VrTotal" & vbCrLf
        Strsql += ",Sum(" & StrCostoT & ") as CostoTotal" & vbCrLf
        Strsql += ",Sum(" & StrUtilidadT & ")  as UtTotal" & vbCrLf
        If Cl_FuncionesBD.GetEmpresaCampoByte("IntPorUtilidadSobreVenta") = 1 Then
            Strsql += ",Sum(" & StrUtilidadT & ") / (Sum(" & StrValorT & ") + .0001) * 100 as Porcentaje" & vbCrLf
        Else
            Strsql += ",Sum(" & StrUtilidadT & ") / (Sum(" & StrCostoT & ") + .0001) * 100 as Porcentaje" & vbCrLf
        End If
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblDetalleDocumentos " & vbCrLf
        Strsql += "Inner join TblDocumentos on TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa and TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion and TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += " GROUP BY TblDocumentos.IntEmpresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        Return Strsql
    End Function
    
    Private Sub EvaluarCampos(ByRef PGrupoReporte As GruposReporte)
        Dim j As Integer
        For j = 1 To PGrupoReporte.VItems
            PGrupoReporte.LimpiarCampos(j)
            If PGrupoReporte.AGrupoRep(j).Campo <> "" Then



                With PGrupoReporte.ACampos(j)
                    Select Case PGrupoReporte.AGrupoRep(j).Campo
                        Case "Producto"
                            .StrCampoC = " TblProductos.StrIdProducto "
                            .StrCampoD = " TblProductos.StrDescripcion "
                            .StrCampoO = " TblProductos.StrOrden "
                            RelProducto.BolRelacion = True
                        Case "Linea"
                            .StrCampoC = "TblLineas.StrIdLinea"
                            .StrCampoD = "TblLineas.StrDescripcion"
                            RelProducto.BolRelacion = True
                            RelLinea.BolRelacion = True
                        Case "Grupo"
                            .StrCampoC = "TblGrupos.StrIdGrupo"
                            .StrCampoD = "TblGrupos.StrDescripcion"
                            RelProducto.BolRelacion = True
                            PGrupo.BolRelacion = True

                        Case "Tercero"
                            .StrCampoC = "TblTerceros.StrIdTercero"
                            .StrCampoD = "TblTerceros.StrNombre"
                            RelTercero.BolRelacion = True
                            'PDocumentoX.BolRelacion = True
                        Case "Unidad"
                            .StrCampoC = "TblUnidades.StrIdUnidad"
                            .StrCampoD = "TblUnidades.StrDescripcion"
                            RelUnidad.BolRelacion = True

                        Case "Vendedor"
                            .StrCampoC = " TblVendedores.StrIdVendedor "
                            .StrCampoD = " TblVendedores.StrNombre "
                            'PDocumentoX.BolRelacion = True
							PVendedor.BolRelacion = True

						Case "VendedorDetalle"
							.StrCampoC = " TblVendedoresDetalle.StrIdVendedor "
							.StrCampoD = " TblVendedoresDetalle.StrNombre "
							'PDocumentoX.BolRelacion = True
							PVendedorDetalle.BolRelacion = True

                        Case "Transaccion"
                            .StrCampoC = " TblTransacciones.IntIdTransaccion "
                            .StrCampoD = " TblTransacciones.StrDescripcion "
                            PTransaccion.BolRelacion = True
                        Case "Bodega"
                            .StrCampoC = " TblBodegas.IntIdBodega "
                            .StrCampoD = " TblBodegas.StrBodega "
                            RelBodegaE.BolRelacion = True
                        Case "BodegaDet"
                            .StrCampoC = " TblBodegasDet.IntIdBodega "
                            .StrCampoD = " TblBodegasDet.StrBodega "
                            RelBodegaDet.BolRelacion = True
                        Case "Documento"
                            .StrCampoC = " cast(TblDetalleDocumentos.IntTransaccion as varchar) + '-' +  cast(TblDetalleDocumentos.IntDocumento as Varchar) "
                            .StrCampoC = " TblDetalleDocumentos.IntTransaccion "
                            .StrCampoD = " TblDetalleDocumentos.IntDocumento "
                            .StrCampo1 = " TblDocumentos.IntDocRef "
                            .StrCampo2 = " TblDocumentos.DatFecha "

                            'PDocumento.BolRelacion = True
                        Case Cl_VariablesGlobales.TerParametro1
                            .StrCampoC = "TblTerParametro1.StrIdParametro"
                            .StrCampoD = "TblTerParametro1.StrDescripcion"
                            RelTercero.BolRelacion = True
                            RelTerParametro1.BolRelacion = True
                        Case Cl_VariablesGlobales.TerParametro2
                            .StrCampoC = "TblTerParametro2.StrIdParametro"
                            .StrCampoD = "TblTerParametro2.StrDescripcion"
                            RelTercero.BolRelacion = True
                            RelTerParametro2.BolRelacion = True
						Case "CCosto"
							.StrCampoC = "TblCCosto.StrIdCCosto "
							.StrCampoD = "TblCCosto.StrDescripcion "
							RelCcosto.BolRelacion = True
						Case "SubCCosto"
							.StrCampoC = " TblSubCCosto.StrIdSubCCosto "
							.StrCampoD = " TblSubCCosto.StrDescripcion "
							PSubCCosto.BolRelacion = True
						Case "Sucursal"
							.StrCampoC = " TblSucursales.StrIdSucursal "
							.StrCampoD = " TblSucursales.StrDescripcion "
                            RelSucursal.BolRelacion = True
                        Case "Lote"
                            '.StrCampoC = " TblLotes.StrLote "
                            .StrCampoD = " TblLotes.StrLote "
                            RelLote.BolRelacion = True
                        Case "Ciudad"
                            .StrCampoC = " TblCiudades.StrIdCiudad "
                            .StrCampoD = " TblCiudades.StrDescripcion "
                            RelCiudad.BolRelacion = True
                            RelTercero.BolRelacion = True
                        Case "Dependencia"
                            .StrCampoC = " TblVinculados.IntIdVinculado "
                            .StrCampoD = " TblVinculados.StrNombre "
                            RelDependencia.BolRelacion = True
                        Case "Zona"
                            .StrCampoC = " TblZonas.strIdzona "
                            .StrCampoD = " Tblzonas.StrDescripcion "
                            RelZona.BolRelacion = True
                            RelCiudad.BolRelacion = True
                            RelTercero.BolRelacion = True
                        Case ""
                        Case Else
                            Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)


                    End Select
                End With
                PGrupoReporte.ValidaCamposSel(j, Forma.Informe)
            End If

        Next
    End Sub
    Private Sub LlenarCamposGrupoUtilidad(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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

        If StrCampo = "Documento" Then
            Informe.LlenarArr(VCampos(31), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(32), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(33), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(34), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Else
            Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        End If
        'Informe.LlenarArr(VCampos(3), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        If StrCampo = "Producto" Then
            Informe.LlenarArr(VCampos(4), "VrUnitario", "VrUnitario" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "VrUnitarioImp" & PintNivel)
            Informe.StrScript += "Private Sub VrUnitarioImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
            Informe.StrScript += "  Try" & vbCrLf
            Informe.StrScript += "    Valor = 0" & vbCrLf
            Informe.StrScript += "    If VGCantidad <> 0 then" & vbCrLf
            Informe.StrScript += "       Valor = (VGValorTotal / VGCantidad) " & vbCrLf
            Informe.StrScript += "    End if" & vbCrLf
            Informe.StrScript += "    Sender.text = Valor.ToString(""n0"")" & vbCrLf
            'Informe.StrScript += "  Sender.Text = Valor.ToString(""" & Cl_VariablesGlobales.FormatoIValor & """)" & vbCrLf

            Informe.StrScript += "  Catch ex As Exception" & vbCrLf
            Informe.StrScript += "  End Try" & vbCrLf
            Informe.StrScript += "End Sub" & vbCrLf

            Informe.LlenarArr(VCampos(6), "CostoUnitario", "CostoUnitario" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "CostoUnitarioImp" & PintNivel)
            Informe.StrScript += "Private Sub CostoUnitarioImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
            Informe.StrScript += "  Try" & vbCrLf
            Informe.StrScript += "    Valor = 0" & vbCrLf
            Informe.StrScript += "    If VGCantidad <> 0 then" & vbCrLf
            'Informe.StrScript += "       Valor = Convert.ToDecimal(VGCostoTotal * VGCantidad) / VGCantidad / VGCantidad" & vbCrLf
            Informe.StrScript += "       Valor = (VGCostoTotal / VGCantidad) " & vbCrLf
            Informe.StrScript += "    End if" & vbCrLf
            Informe.StrScript += "    Sender.text = Valor.ToString(""n2"")" & vbCrLf
            Informe.StrScript += "  Catch ex As Exception" & vbCrLf
            Informe.StrScript += "  End Try" & vbCrLf
            Informe.StrScript += "End Sub" & vbCrLf

            Informe.LlenarArr(VCampos(8), "UtUnitario", "UtUnitario" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "UtUnitarioImp" & PintNivel)
            Informe.StrScript += "Private Sub UtUnitarioImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
            Informe.StrScript += "  Try" & vbCrLf
            Informe.StrScript += "    Valor = 0" & vbCrLf
            Informe.StrScript += "    If VGCantidad <> 0 then" & vbCrLf
            Informe.StrScript += "       Valor = (VGUtTotal / VGCantidad) " & vbCrLf
            Informe.StrScript += "    End if" & vbCrLf
            Informe.StrScript += "    If VGUtTotal = 0 then" & vbCrLf
            Informe.StrScript += "       Valor = 0 " & vbCrLf
            Informe.StrScript += "    End if" & vbCrLf
            Informe.StrScript += "    Sender.text = Valor.ToString(""n0"")" & vbCrLf
            Informe.StrScript += "  Catch ex As Exception" & vbCrLf
            Informe.StrScript += "  End Try" & vbCrLf
            Informe.StrScript += "End Sub" & vbCrLf
        Else
            Informe.LlenarArr(VCampos(4), "", "ValorUnitario" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(6), "", "CostoUnitario" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(8), "", "UtUnitario" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If

        Informe.LlenarArr(VCampos(3), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False, "CantidadImp" & PintNivel)

        Informe.StrScript += "Private Sub CantidadImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  VGCantidad = 0" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    VGCantidad = Convert.ToDouble(Sender.text)" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf

        Informe.LlenarArr(VCampos(11), "Porcentaje", "Porcentaje" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "p2", False, "PorcentajeImp" & PintNivel)
        Informe.StrScript += "Private Sub PorcentajeImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    Valor = 0" & vbCrLf
        If Cl_FuncionesBD.GetEmpresaCampoByte("IntPorUtilidadSobreVenta") = 1 Then
            Informe.StrScript += "    If VGValorTotal <> 0 then" & vbCrLf
            Informe.StrScript += "       Valor = (VGUtTotal / VGValorTotal) * 100 " & vbCrLf
            Informe.StrScript += "    End if" & vbCrLf
        Else
            Informe.StrScript += "    If VGCostoTotal <> 0 then" & vbCrLf
            Informe.StrScript += "       Valor = (VGUtTotal / VGCostoTotal) * 100" & vbCrLf
            Informe.StrScript += "    End if" & vbCrLf
        End If
        Informe.StrScript += "    Sender.text = Valor.ToString(""n2"")" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf




        Informe.LlenarArr(VCampos(10), "Pareto", "Pareto" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "p0", False, "ParetoImp" & PintNivel)
        Informe.StrScript += "Private Sub ParetoImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    Valor = 0" & vbCrLf
        Informe.StrScript += "    If VTUtTotal <> 0 then" & vbCrLf
        Informe.StrScript += "       Valor = (VGUtTotal / VTUtTotal) * 100 " & vbCrLf
        Informe.StrScript += "    End if" & vbCrLf
        Informe.StrScript += "    Sender.text = Valor.ToString(""n2"")" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf


        




        Informe.LlenarArr(VCampos(5), "VrTotal", "VrTotal" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "VrTotalImp" & PintNivel)
        Informe.StrScript += "Private Sub VrTotalImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  VGValorTotal = 0" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    VGValorTotal = Convert.ToDouble(Sender.text)" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf

        Informe.LlenarArr(VCampos(7), "CostoTotal", "CostoTotal" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "CostoTotalImp" & PintNivel)
        Informe.StrScript += "Private Sub CostoTotalImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  VGCostoTotal = 0" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    VGCostoTotal = Convert.ToDouble(Sender.text)" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf

        Informe.LlenarArr(VCampos(9), "UtTotal", "UtTotal" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "UtTotalImp" & PintNivel)
        Informe.StrScript += "Private Sub UtTotalImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  VGUtTotal = 0" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    VGUtTotal = Convert.ToDouble(Sender.text)" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "    VGUtTotal = 0" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf



        



        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)










    End Sub










End Class
