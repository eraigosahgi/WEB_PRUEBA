Imports FworkHgi
Imports System.IO
Public Class Ctrl_IPedidos

    Private Forma As FrmIPedidos

    Dim StrCondicion As String = ""
    Dim IntExpresado As Long = 1
    Public Structure Relaciones
        Dim StrRelacion As String
        Dim BolRelacion As Boolean
    End Structure
    Dim PintAlto As Integer
    Dim PintArr As Integer
    Dim RelTransaccion As Relaciones
    Dim RelTercero As Relaciones
    Dim RelTerceroAux As Relaciones
    Dim RelReferencia As Relaciones
    Dim RelDependencia As Relaciones
    Dim RelDocParametro1 As Relaciones
    Dim RelVendedor As Relaciones
    Dim RelLinea As Relaciones
    Dim RelGrupo As Relaciones
    Dim RelProducto As Relaciones
    Dim RelBodega As Relaciones
    Dim RelCiudad As Relaciones
    Dim RelClase As Relaciones
    Dim RelCcosto As Relaciones
    Dim RelMoneda As Relaciones
    Dim RelTipoEvento As Relaciones
    Dim RelTipo As Relaciones
    Dim RelProdParametro1 As Relaciones
    Dim RelProdParametro2 As Relaciones
    Dim RelProdParametro3 As Relaciones
    Dim RelProdParametro4 As Relaciones
    Dim RelProdParametro5 As Relaciones
	Dim RelProdParametro6 As Relaciones
	Dim RelDetalle As Relaciones
    Dim RelSubCcosto As Relaciones





    Sub New(ByVal _forma As FrmIPedidos)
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
                Case "Pendientes"
                    If Forma.chkFiltro2.Checked Or Forma.chkFiltro4.Checked Or Forma.ChkFiltro1.Checked Then
                        'se valida que el producto este activo
                        If Forma.GrupoReporte.MuestraDetalle("Producto") = False Then
                            Cl_FuncionesForms.MensajeAdvertencia("En este informe es necesario Incluir el Producto")

                            Exit Sub

                        End If
                        ImprimirPendientesConcantidadDetalle(Forma.GrupoReporte, Fuente, Tamano)
                    Else
                        ImprimirPendientes(Forma.GrupoReporte, Fuente, Tamano)
                    End If

                Case Else
                    Cl_FuncionesForms.NoCampo()



            End Select






        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    

    Private Sub EvaluarCampos(ByRef PGrupoReporte As GruposReporte)
        Dim j As Integer
        For j = 1 To PGrupoReporte.VItems
            PGrupoReporte.LimpiarCampos(j)
            If PGrupoReporte.AGrupoRep(j).Campo <> "" Then


                With PGrupoReporte.ACampos(j)
                    Select Case Forma.Informe.CboInforme.Text

                        Case "Pendientes"
                            If Forma.chkFiltro4.Checked = True Or Forma.chkFiltro2.Checked = True Then
                                RelDetalle.BolRelacion = True
                            End If

                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Bodega"
                                    .StrCampoC = " TblBodegas.IntIdBodega "
                                    .StrCampoD = " TblBodegas.StrBodega "
                                    RelBodega.BolRelacion = True
                                Case "Ciudad"
                                    .StrCampoC = " TblCiudades.StrIdCiudad "
                                    .StrCampoD = " TblCiudades.StrDescripcion"
                                    RelCiudad.BolRelacion = True
                                    RelTercero.BolRelacion = True

                                Case "Clase"
                                    .StrCampoC = " TblClases.StrIdClase"
                                    .StrCampoD = " TblClases.StrDescripcion "
                                    RelClase.BolRelacion = True

                                Case "Tercero"
                                    .StrCampoC = " TblTerceros.StrIdTercero "
                                    .StrCampoD = " TblTerceros.StrNombre "
                                    RelTercero.BolRelacion = True

                                Case "TerceroAux"
                                    .StrCampoC = "TblTercerosAux.StrIdTercero" & vbCrLf
                                    .StrCampoD = "TblTercerosAux.StrNombre" & vbCrLf
                                    RelTerceroAux.BolRelacion = True

                                Case "Transaccion"
                                    .StrCampoC = " TblTransacciones.IntIdTransaccion "
                                    .StrCampoD = " TblTransacciones.StrDescripcion "
                                    RelTransaccion.BolRelacion = True
                                Case "Vendedor"
                                    .StrCampoC = " TblVendedores.StrIdVendedor "
                                    .StrCampoD = " TblVendedores.StrNombre "
                                    RelVendedor.BolRelacion = True
                                Case "Linea"
                                    .StrCampoC = " TblLineas.StrIdLinea "
                                    .StrCampoD = " TblLineas.StrDescripcion "
                                    RelLinea.BolRelacion = True
                                    RelProducto.BolRelacion = True
                                Case "Color"
                                    .StrCampoC = "TblSaldoPedidos.StrColor"
                                    .StrCampoD = "TblSaldoPedidos.StrColor"
                                Case "Talla"
                                    .StrCampoC = "TblSaldoPedidos.StrTalla"
                                    .StrCampoD = "TblSaldoPedidos.StrTalla"
                                Case "Lote"
                                    .StrCampoC = "TblSaldoPedidos.StrLote"
                                    .StrCampoD = "TblSaldoPedidos.StrLote"
                                    '.StrCampoC = ""
                                Case "Grupo"
                                    .StrCampoC = " TblGrupos.StrIdGrupo "
                                    .StrCampoD = " TblGrupos.StrDescripcion "
                                    RelGrupo.BolRelacion = True
                                    RelProducto.BolRelacion = True
                                Case "Producto"
                                    .StrCampoC = " TblProductos.StrIdProducto "
                                    .StrCampoD = " TblProductos.StrDescripcion "
                                    .StrCampoO = " TblProductos.StrOrden"
                                    RelProducto.BolRelacion = True

                                Case "Referencia"
                                    .StrCampoC = "TblReferencias.StrIdReferencia "
                                    .StrCampoD = "TblReferencias.StrDescripcion "
                                    RelReferencia.BolRelacion = True

                                Case "TipoEvento"
                                    .StrCampoC = "TblTiposEvento.StrIdTipo "
                                    .StrCampoD = "TblTiposEvento.StrDescripcion "
                                    RelTipoEvento.BolRelacion = True

                                Case "Tipo"
                                    .StrCampoC = "TblTipos.StrIdTipo "
                                    .StrCampoD = "TblTipos.StrDescripcion "
                                    RelTipo.BolRelacion = True

                                Case "Pedido"
                                    .StrCampoC = " TblSaldoPedidos.IntTransaccion "
                                    .StrCampoD = " TblSaldoPedidos.IntDocumento "
                                    .StrCampo1 = " TblSaldoPedidos.DatFecha "
                                    .StrCampo2 = " TblSaldoPedidos.DatVence"
                                    .StrCampo3 = "TblDocumentos.IntDocRef"
                                    '.StrCampo2 = " TblDocumentos.IntDocRef"
                                Case "Serie"

                                    .StrCampoC = " TblSaldoPedidos.StrSerie "
                                    .StrCampoD = " TblSaldoPedidos.StrSerie "
                                    '.StrCampoD = " TblDocumentos.IntDocumento "
                                Case "Dependencia"
                                    .StrCampoC = " TblVinculados.IntIdVinculado "
                                    .StrCampoD = " TblVinculados.StrNombre "
                                    RelDependencia.BolRelacion = True
                                Case "Documento"
                                    .StrCampoC = "TblDocumentos.IntTransaccion"
                                    .StrCampoD = "TblDocumentos.IntDocumento"

                                    'RelDependencia.BolRelacion = True
                                Case "Gestion"
                                    .StrCampoC = "TblDocumentos.IntGestion"
                                    .StrCampoD = ""

                                Case Cl_VariablesGlobales.DocParametro1
                                    .StrCampoC = " TblDocParametro1.StrIdCodigo"
                                    .StrCampoD = " TblDocParametro1.StrDescripcion "
                                    RelDocParametro1.BolRelacion = True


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

                                Case "CCosto"
                                    .StrCampoC = " Tblccosto.StrIdCCosto"
                                    .StrCampoD = "Tblccosto.StrDescripcion"
                                    RelCcosto.BolRelacion = True

                                Case "Moneda"
                                    .StrCampoC = " TblMonedas.StrIdMoneda"
                                    .StrCampoD = "TblMonedas.StrDescripcion"
                                    RelMoneda.BolRelacion = True

                                Case "Sub CCosto"
                                    .StrCampoC = " TblSubccosto.StrIdSubCCosto"
                                    .StrCampoD = "TblSubccosto.StrDescripcion"
                                    RelSubCcosto.BolRelacion = True
                                Case ""
                                    'Case "Despacho"

                                    '   .StrCampoC = " TblDespachado.IntTransaccion "
                                    '  .StrCampoD = " TblDespachado.IntDocumento "
                                    '.StrCampo1 = " TblDespachado.DatFecha "
                                    '.StrCampo2 = " TblDespachado.DatVence"
                                Case Else
                                    Cl_FuncionesForms.NoCampo()



                            End Select
                        Case Else
                            Cl_FuncionesForms.NoCampo()
                    End Select
                End With
                PGrupoReporte.ValidaCamposSel(j, Forma.Informe)
            End If

        Next
    End Sub

    Public Sub CargarComboLista(ByVal Pinforme As String)
        Select Case Pinforme
            Case "Pendientes"
                ReDim Forma.GrupoReporte.ALista(29)
                Forma.GrupoReporte.ALista(0) = "Bodega"
                Forma.GrupoReporte.ALista(1) = "Ciudad"
                Forma.GrupoReporte.ALista(2) = "Clase"
                Forma.GrupoReporte.ALista(3) = "Dependencia"
                Forma.GrupoReporte.ALista(4) = "Grupo"
                Forma.GrupoReporte.ALista(5) = "Linea"
                Forma.GrupoReporte.ALista(6) = "Lote"
                Forma.GrupoReporte.ALista(7) = "Talla"
                Forma.GrupoReporte.ALista(8) = "Color"
                Forma.GrupoReporte.ALista(9) = "Pedido"
                Forma.GrupoReporte.ALista(10) = "Producto"
                Forma.GrupoReporte.ALista(11) = "Referencia"
                Forma.GrupoReporte.ALista(12) = "Serie"
                Forma.GrupoReporte.ALista(13) = "Transaccion"
                Forma.GrupoReporte.ALista(14) = "Tercero"
                Forma.GrupoReporte.ALista(15) = "TerceroAux"
                Forma.GrupoReporte.ALista(16) = "Vendedor"
                Forma.GrupoReporte.ALista(17) = "Gestion"
                Forma.GrupoReporte.ALista(18) = "TipoEvento"
                Forma.GrupoReporte.ALista(19) = "Tipo"
                'Forma.GrupoReporte.ALista(13) = "Documento"
                Forma.GrupoReporte.ALista(20) = Cl_VariablesGlobales.DocParametro1
                Forma.GrupoReporte.ALista(21) = Cl_VariablesGlobales.ProdParametro1
                Forma.GrupoReporte.ALista(22) = Cl_VariablesGlobales.ProdParametro2
                Forma.GrupoReporte.ALista(23) = Cl_VariablesGlobales.ProdParametro3
                Forma.GrupoReporte.ALista(24) = Cl_VariablesGlobales.ProdParametro4
                Forma.GrupoReporte.ALista(25) = Cl_VariablesGlobales.ProdParametro5
                Forma.GrupoReporte.ALista(26) = Cl_VariablesGlobales.ProdParametro6
                Forma.GrupoReporte.ALista(27) = "CCosto"
                Forma.GrupoReporte.ALista(28) = "Moneda"
                Forma.GrupoReporte.ALista(29) = "Sub CCosto"









            Case Else
                ReDim Forma.GrupoReporte.ALista(0)
                Cl_FuncionesForms.NoCampo()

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

            Case "Pendientes"
                EvaluarCampos(PGruponivel)
            Case Else
                Cl_FuncionesForms.NoCampo()


        End Select
    End Sub
    Private Sub QuitaRelaciones()
        RelTransaccion.BolRelacion = False
        RelTercero.BolRelacion = False
        RelTerceroAux = Nothing
        RelDependencia.BolRelacion = False
        RelDocParametro1.BolRelacion = False
        RelVendedor.BolRelacion = False
        RelReferencia.BolRelacion = False
        RelProducto.BolRelacion = False
        RelGrupo.BolRelacion = False
        RelLinea.BolRelacion = False
        RelBodega.BolRelacion = False
        RelCiudad.BolRelacion = False
        RelClase.BolRelacion = False
        RelTipoEvento.BolRelacion = False
        RelTipo.BolRelacion = False
        RelProdParametro1.BolRelacion = False
        RelProdParametro2.BolRelacion = False
        RelProdParametro3.BolRelacion = False
        RelProdParametro4.BolRelacion = False
        RelProdParametro5.BolRelacion = False
        RelProdParametro6.BolRelacion = False
		RelDetalle.BolRelacion = False
        RelCcosto.BolRelacion = False
        RelMoneda.BolRelacion = False
        RelSubCcosto.BolRelacion = false

    End Sub
    Private Sub SetRelaciones()



        Select Case Forma.Informe.CboInforme.Text
            Case "Pendientes"
                RelVendedor.StrRelacion = "INNER JOIN TblVendedores ON TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor" & vbCrLf
                RelReferencia.StrRelacion = "INNER JOIN TblReferencias ON TblDocumentos.StrReferencia = TblReferencias.StrIdReferencia" & vbCrLf
                RelTransaccion.StrRelacion = "INNER JOIN TblTransacciones ON TblSaldoPedidos.IntEmpresa = TblTransacciones.IntEmpresa and TblSaldoPedidos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
                RelTercero.StrRelacion = "INNER JOIN TblTerceros ON TblSaldoPedidos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                'RelDependencia.StrRelacion = "INNER JOIN TblTerceros ON TblSaldoPedidos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                RelDependencia.StrRelacion = " Left JOIN TblVinculados ON TblSaldoPedidos.StrVinculado = TblVinculados.IntIdVinculado and TblSaldoPedidos.StrTercero = TblVinculados.StrTercero" & vbCrLf
                RelDocParametro1.StrRelacion = "LEFT JOIN TblDocParametro1 ON TblDocumentos.StrParametroDoc = TblDocParametro1.StrIdCodigo" & vbCrLf
                RelProducto.StrRelacion = "INNER JOIN TblProductos ON TblSaldoPedidos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
                RelGrupo.StrRelacion = "INNER JOIN TblGrupos ON TblProductos.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
                RelLinea.StrRelacion = "INNER JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea" & vbCrLf
                RelBodega.StrRelacion = "INNER JOIN TblBodegas ON TblSaldoPedidos.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
                RelCiudad.StrRelacion = "LEFT JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
                RelClase.StrRelacion = "LEFT JOIN TblClases ON TblDocumentos.StrClase = TblClases.StrIdClase" & vbCrLf
                RelTipoEvento.StrRelacion = "LEFT JOIN TblTiposEvento ON TblDocumentos.StrTipoEvento = tbltiposevento.StrIdTipo" & vbCrLf
                RelTipo.StrRelacion = "lEFT JOIN TblTipos ON TblProductos.StrTipo = TblTipos.StrIdTipo" & vbCrLf
                RelProdParametro1.StrRelacion = "LEFT JOIN TblProdParametro1 ON TblProductos.StrPParametro1 = TblProdParametro1.StrIdPParametro1" & vbCrLf
                RelProdParametro2.StrRelacion = "LEFT JOIN TblProdParametro2 ON TblProductos.StrPParametro2 = TblProdParametro2.StrIdPParametro" & vbCrLf
                RelProdParametro3.StrRelacion = "LEFT JOIN TblProdParametro3 ON TblProductos.StrPParametro3 = TblProdParametro3.StrIdPParametro" & vbCrLf
                RelProdParametro4.StrRelacion = "LEFT JOIN TblProdParametro4 ON TblProductos.StrPParametro4 = TblProdParametro4.StrIdPParametro" & vbCrLf
                RelProdParametro5.StrRelacion = "LEFT JOIN TblProdParametro5 ON TblProductos.StrPParametro5 = TblProdParametro5.StrIdPParametro" & vbCrLf
                RelProdParametro6.StrRelacion = "LEFT JOIN TblProdParametro6 ON TblProductos.StrPParametro6 = TblProdParametro6.StrIdPParametro" & vbCrLf
                RelDetalle.StrRelacion = "INNER JOIN TblDetalleDocumentos On  TblDetalleDocumentos.IntEmpresa = TblSaldoPedidos .intEmpresa " & vbCrLf
                RelDetalle.StrRelacion += "AND  TblDetalleDocumentos.IntTransaccion = TblSaldoPedidos .IntTransaccion AND TblDetalleDocumentos.IntDocumento = TblSaldoPedidos .IntDocumento " & vbCrLf
                RelDetalle.StrRelacion += "AND TblDetalleDocumentos.StrProducto = TblSaldoPedidos .StrProducto" & vbCrLf
                RelTerceroAux.StrRelacion = "LEFT JOIN TblTerceros as TblTercerosAux ON TblDocumentos.StrTerceroAux = TblTercerosAux.StrIdTercero" & vbCrLf
                RelCcosto.StrRelacion = "LEFT JOIN TblCcosto ON TblDocumentos.StrCcosto = TblCcosto.StrIdCcosto and TblCCosto.IntEmpresa = TblSaldoPedidos.intEmpresa"
                RelMoneda.StrRelacion = "LEFT JOIN TblMonedas ON TblDocumentos.StrMoneda = TblMonedas.StrIdMoneda"
                RelSubCcosto.StrRelacion = "LEFT JOIN TblSubCcosto ON TblDocumentos.StrSubCcosto = TblSubCcosto.StrIdSubCcosto and TblSubCCosto.IntEmpresa = TblSaldoPedidos.intEmpresa"
                If Cl_VariablesGlobales.PedidoXLote Then
                    RelDetalle.StrRelacion += "AND TblDetalleDocumentos.StrLote = TblSaldoPedidos .StrLote" & vbCrLf
                End If
                If Cl_VariablesGlobales.PedidoXTalla Then
                    RelDetalle.StrRelacion += "AND TblDetalleDocumentos.StrTalla = TblSaldoPedidos.StrTalla" & vbCrLf
                End If
                If Cl_VariablesGlobales.PedidoXColor Then
                    RelDetalle.StrRelacion += "AND TblDetalleDocumentos.StrColor = TblSaldoPedidos.StrColor " & vbCrLf
                End If
                If Cl_VariablesGlobales.PedidoXSerie Then
                    RelDetalle.StrRelacion += "AND TblDetalleDocumentos.StrSerie = TblSaldoPedidos.StrSerie" & vbCrLf
                End If
               
            Case Else



        End Select

    End Sub
    Private Function EvaluarRelaciones() As String
        Dim Strsql As String = ""
        If RelTransaccion.BolRelacion Then
            Strsql = Strsql & RelTransaccion.StrRelacion
        End If
        If RelVendedor.BolRelacion Then
            Strsql = Strsql & RelVendedor.StrRelacion
        End If
        If RelReferencia.BolRelacion Then
            Strsql = Strsql & RelReferencia.StrRelacion
        End If
        If RelTercero.BolRelacion Then
            Strsql = Strsql & RelTercero.StrRelacion
        End If

        If RelTerceroAux.BolRelacion Then
            Strsql += RelTerceroAux.StrRelacion & vbCrLf
        End If
        If RelDependencia.BolRelacion Then
            Strsql = Strsql & RelDependencia.StrRelacion
        End If
        If RelDocParametro1.BolRelacion Then
            Strsql += RelDocParametro1.StrRelacion
        End If
        If RelProducto.BolRelacion Then
            Strsql = Strsql & RelProducto.StrRelacion
        End If

        If RelLinea.BolRelacion Then
            Strsql = Strsql & RelLinea.StrRelacion
        End If
        If RelGrupo.BolRelacion Then
            Strsql = Strsql & RelGrupo.StrRelacion
        End If
        If RelBodega.BolRelacion Then
            Strsql = Strsql & RelBodega.StrRelacion
        End If

        If RelCiudad.BolRelacion Then
            Strsql = Strsql & RelCiudad.StrRelacion
        End If

        If RelClase.BolRelacion Then
            Strsql += RelClase.StrRelacion
        End If

        If RelTipoEvento.BolRelacion Then
            Strsql = Strsql & RelTipoEvento.StrRelacion
        End If

        If RelTipo.BolRelacion Then
            Strsql += RelTipo.StrRelacion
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
        If RelDetalle.BolRelacion Then
            Strsql += RelDetalle.StrRelacion & vbCrLf
        End If
        If RelCcosto.BolRelacion Then
            Strsql += RelCcosto.StrRelacion & vbCrLf
        End If
        If RelMoneda.BolRelacion Then
            Strsql += RelMoneda.StrRelacion & vbCrLf
        End If
        If RelSubCcosto.BolRelacion Then
            Strsql += RelSubCcosto.StrRelacion & vbCrLf
        End If
        Return Strsql

    End Function


    Private Sub ImprimirPendientesConcantidadDetalle(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(18) As Cl_VariablesGlobales.CamposInf
        Forma.GrupoReporte.ValidaGrupos()

        Informe.SetAnchoCampo(VCampos, 1, 80)
        Informe.SetAnchoCampo(VCampos, 2, 280)
        Informe.SetAnchoCampo(VCampos, 3, 60)
        Informe.SetAnchoCampo(VCampos, 4, 60)
        Informe.SetAnchoCampo(VCampos, 5, 60)
        Informe.SetAnchoCampo(VCampos, 6, 60)
        Informe.SetAnchoCampo(VCampos, 7, 60)
        Informe.SetAnchoCampo(VCampos, 7, 60)
        Informe.SetAnchoCampo(VCampos, 8, 60)
        Informe.SetAnchoCampo(VCampos, 9, 80)

        Informe.SetAnchoCampo(VCampos, 12, 30)
        Informe.SetAnchoCampo(VCampos, 13, 50)
        Informe.SetAnchoCampo(VCampos, 14, 50)
        Informe.SetAnchoCampo(VCampos, 15, 50)
        Informe.SetAnchoCampo(VCampos, 16, 50)
        Informe.SetAnchoCampo(VCampos, 17, 60)
        Informe.SetAnchoCampo(VCampos, 18, 50)

        If Forma.chkFiltro3.Checked = True And Forma.chkFiltro2.Checked = True Then
            Informe.SetAnchoCampo(VCampos, 10, 150)
            Informe.SetAnchoCampo(VCampos, 11, 140)
        ElseIf Forma.chkFiltro3.Checked Then
            Informe.SetAnchoCampo(VCampos, 10, 0)
            Informe.SetAnchoCampo(VCampos, 11, 250)
        ElseIf Forma.chkFiltro2.Checked Then
            Informe.SetAnchoCampo(VCampos, 10, 250)
            Informe.SetAnchoCampo(VCampos, 11, 0)

        End If


        StrSql = SqlPendientescantidadDetalle(Forma.GrupoReporte)





        '        PstrInforme = "Informe de " & Forma.Informe.CboInforme.Text & "   " & Forma.HgiReadioGrupo1.EditValue
        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual

        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 2
                PstrCaracteristicas += "  Fecha de Corte " & Forma.Intervalo.FechaI.EditValue
            Case 1
                PstrCaracteristicas += "  Vencimientos entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
        End Select
        If IntExpresado > 1 Then
            PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)
        If Forma.chkFiltro3.Checked Or Forma.chkFiltro2.Checked Then
            Informe.Horizontal(True)
        End If

        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82



        'If PGrupoReporte.Nivel4.ChkMuestra.Checked = True And (PGrupoReporte.Nivel4.CboNivel.Text = "Documento" Or PGrupoReporte.Nivel4.CboNivel.Text = "Tipo" Or PGrupoReporte.Nivel4.CboNivel.Text = "Cuota") Then
        Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "CANT", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "ANTER", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "PEDIDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "DESPACHA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "CANCEL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "SALDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        If Forma.chkFiltro2.Checked Then
            Informe.LlenarArr(VCampos(10), "Detalle", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If
        If Forma.chkFiltro3.Checked Then
            Informe.LlenarArr(VCampos(11), "OBSERVACIONES", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If
        If Forma.ChkFiltro1.Checked Then
            Informe.LlenarArr(VCampos(12), "Unidad", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        Dim j As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoPendientesCantidadDetalle(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j



        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Cantidad", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        Informe.LlenarArr(VCampos(4), "Anterior", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        Informe.LlenarArr(VCampos(5), "Pedido", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        Informe.LlenarArr(VCampos(6), "Despachado", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        Informe.LlenarArr(VCampos(7), "Cancelado", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        Informe.LlenarArr(VCampos(8), "Saldo", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(9), "Valor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub



    Private Sub ImprimirPendientes(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(16) As Cl_VariablesGlobales.CamposInf
        Forma.GrupoReporte.ValidaGrupos()

        Informe.SetAnchoCampo(VCampos, 1, 80)
        Informe.SetAnchoCampo(VCampos, 2, 290)
        Informe.SetAnchoCampo(VCampos, 3, 70)
        Informe.SetAnchoCampo(VCampos, 4, 70)
        Informe.SetAnchoCampo(VCampos, 5, 70)
        Informe.SetAnchoCampo(VCampos, 6, 70)
        Informe.SetAnchoCampo(VCampos, 7, 70)
        Informe.SetAnchoCampo(VCampos, 8, 80)

        Informe.SetAnchoCampo(VCampos, 11, 30)
        Informe.SetAnchoCampo(VCampos, 12, 50)
        Informe.SetAnchoCampo(VCampos, 13, 50)
        Informe.SetAnchoCampo(VCampos, 14, 50)
        Informe.SetAnchoCampo(VCampos, 15, 50)
        Informe.SetAnchoCampo(VCampos, 9, 250)


        StrSql = SqlPendientes(Forma.GrupoReporte)





        '        PstrInforme = "Informe de " & Forma.Informe.CboInforme.Text & "   " & Forma.HgiReadioGrupo1.EditValue
        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual

        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 2
                PstrCaracteristicas += "  Fecha de Corte " & Forma.Intervalo.FechaI.EditValue
            Case 1
                PstrCaracteristicas += "  Vencimientos entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
        End Select
        If IntExpresado > 1 Then
            PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)
        If Forma.chkFiltro3.Checked Then
            Informe.Horizontal(True)
        End If

        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82



        'If PGrupoReporte.Nivel4.ChkMuestra.Checked = True And (PGrupoReporte.Nivel4.CboNivel.Text = "Documento" Or PGrupoReporte.Nivel4.CboNivel.Text = "Tipo" Or PGrupoReporte.Nivel4.CboNivel.Text = "Cuota") Then
        Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "ANTERIOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "PEDIDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "DESPACHADO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "CANCELADO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "SALDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        If Forma.chkFiltro3.Checked Then
            Informe.LlenarArr(VCampos(9), "OBSERVACIONES", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        Dim j As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoPendientes(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j



        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Anterior", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        Informe.LlenarArr(VCampos(4), "Pedido", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        Informe.LlenarArr(VCampos(5), "Despachado", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        Informe.LlenarArr(VCampos(6), "Cancelado", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        Informe.LlenarArr(VCampos(7), "Saldo", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(8), "Valor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    ''' <summary>
    ''' genera el sql para el informe de pedidos cuando no se tiene activo cantidad o detalle
    ''' </summary>
    ''' <param name="PGrupoReporte"></param>
    ''' <returns></returns>
    Public Function SqlPendientescantidadDetalle(ByVal PGrupoReporte As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGrupoReporte)

        If Forma.chkFiltro2.Checked Or Forma.ChkFiltro1.Checked Then
            RelDetalle.BolRelacion = True
        End If


        StrCondicion = "Where TblSaldoPedidos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrCondicion += "And TblSaldoPedidos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        StrCondicion += "And TblSaldoPedidos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        'StrCondicion = StrCondicion & " And TblSaldoPedidos.IntValorSaldo <> 0"
        'StrCondicion += "And TblSaldoPedidos.DatVence <= '" & Forma.FceFechaCorte.EditValue & "'"

        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 1
                StrCondicion += "And TblSaldoPedidos.DatVence >= '" & Forma.Intervalo.FechaI.EditValue & "'" & vbCrLf
                StrCondicion += "And TblSaldoPedidos.DatVence <= '" & Forma.Intervalo.FechaF.EditValue & "'" & vbCrLf
            Case 2
                StrCondicion += "And TblSaldoPedidos.DatVence <= '" & Forma.Intervalo.FechaI.EditValue & "'" & vbCrLf
        End Select


        StrCondicion += Forma.GrupoReporte.GetCondicion()
        'If Len(Forma.HgiCombo1.Text) > 0 Then
        '    StrCondicion = StrCondicion & " And TblCartera.IntCuota = " & Forma.HgiCombo1.Text
        'End If
        'Se hace validacion para que muestre el informe segun el saldo final del pedido
        Select Case Forma.CboColumna1.Text
            Case "Saldos"
                StrCondicion += " And TblSaldoPedidos.IntSaldoFinal > 0" & vbCrLf
            Case "Cumplidos"
                StrCondicion += " And TblSaldoPedidos.IntSaldoFinal = 0" & vbCrLf
            Case "Sobre Pedido"
                StrCondicion += " And TblSaldoPedidos.IntSaldoFinal < 0" & vbCrLf

        End Select
        'If Forma.ChkFiltro1.Checked Then
        '    StrCondicion += " And TblSaldoPedidos.IntSaldoFinal <> 0" & vbCrLf
        'End If

        Strsql = "SELECT  TblSaldoPedidos.IntEmpresa" & vbCrLf
        Strsql += ",SUM(TblDetalleDocumentos.Intcantidad) as Cantidad" & vbCrLf
        If Cl_VariablesGlobales.PedidoXSerie Or PGrupoReporte.MuestraDetalle("Producto") = False Then
            Strsql += ",SUM(TblSaldoPedidos.IntPedidoInicial) as Inicial" & vbCrLf
            Strsql += ",SUM(TblSaldoPedidos.IntSaldoAnterior) as Anterior" & vbCrLf
            Strsql += ",SUM(TblSaldoPedidos.IntPedido) as Pedido" & vbCrLf
            Strsql += ",SUM(TblSaldoPedidos.IntDespachado) as Despachado" & vbCrLf
            'Strsql += ",Sum(TblDespachado.IntCantidadDoc) as Despachado" & vbCrLf
            Strsql += ",SUM(TblSaldoPedidos.IntCancelado) as Cancelado" & vbCrLf
            Strsql += ",SUM(TblSaldoPedidos.IntSaldoFinal) as Saldo" & vbCrLf
            'Strsql += ",Sum(TblSaldoPedidos.IntValor) as Valor" & vbCrLf
            Strsql += ",SUM(TblSaldoPedidos.IntValor * TblSaldoPedidos.IntSaldoFinal) as Valor1" & vbCrLf
            Strsql += " , SUM((CASE When TblDetalleDocumentos.IntCantidadDoc = 0 THEN TblDetalleDocumentos.IntValorTotal  ELSE (TblDetalleDocumentos.IntValorTotal-TblDetalleDocumentos.IntValorDescuento)/TblDetalleDocumentos.IntCantidadDoc end)  * TblSaldoPedidos.IntSaldoFinal) as Valor" & vbCrLf
        Else
            Strsql += ",Max(TblSaldoPedidos.IntPedidoInicial) as Inicial" & vbCrLf
            Strsql += ",MAx(TblSaldoPedidos.IntSaldoAnterior) as Anterior" & vbCrLf
            Strsql += ",Max(TblSaldoPedidos.IntPedido) as Pedido" & vbCrLf
            Strsql += ",Max(TblSaldoPedidos.IntDespachado) as Despachado" & vbCrLf
            'Strsql += ",Sum(TblDespachado.IntCantidadDoc) as Despachado" & vbCrLf
            Strsql += ",Max(TblSaldoPedidos.IntCancelado) as Cancelado" & vbCrLf
            Strsql += ",Max(TblSaldoPedidos.IntSaldoFinal) as Saldo" & vbCrLf
            'Strsql += ",Sum(TblSaldoPedidos.IntValor) as Valor" & vbCrLf
            Strsql += ",MAX(TblSaldoPedidos.IntValor * TblSaldoPedidos.IntSaldoFinal) as Valor1" & vbCrLf
            Strsql += " , avg((CASE When TblDetalleDocumentos.IntCantidadDoc = 0 THEN TblDetalleDocumentos.IntValorTotal  ELSE (TblDetalleDocumentos.IntValorTotal-TblDetalleDocumentos.IntValorDescuento)/TblDetalleDocumentos.IntCantidadDoc end)  * TblSaldoPedidos.IntSaldoFinal) as Valor" & vbCrLf
        End If

        'Strsql += ",Sum((TblSaldoPedidos.IntValor * TblSaldoPedidos.IntSaldoFinal) - (TblSaldoPedidos.IntValor * TblSaldoPedidos.IntSaldoFinal) * TblSaldoPedidos.IntPorDescuento ) as Valor" & vbCrLf
        If Forma.chkFiltro3.Checked Then
            Strsql += ",TblDocumentos.StrObservaciones as Observacion" & vbCrLf
        End If
        If Forma.chkFiltro2.Checked Then
            Strsql += ",TblDetalleDocumentos.StrDescripcion1 as Detalle" & vbCrLf
        End If

        If Forma.ChkFiltro1.Checked Then
            Strsql += ",TblDetalleDocumentos.StrUnidad as Unidad" & vbCrLf
        End If


        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

        Strsql += "FROM QrySaldoPedidos as TblSaldoPedidos " & vbCrLf
        Strsql += "INNER JOIN TblDocumentos On  TblSaldoPedidos.IntEmpresa = TblDocumentos.IntEmpresa and TblSaldoPedidos.IntTransaccion = TblDocumentos.IntTransaccion And TblSaldoPedidos.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
        Strsql += EvaluarRelaciones()
        Strsql += StrCondicion
        Strsql += "GROUP BY TblSaldoPedidos.IntEmpresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        If Forma.chkFiltro3.Checked Then
            Strsql += ",TblDocumentos.StrObservaciones" & vbCrLf
        End If
        If Forma.chkFiltro2.Checked Then
            Strsql += ",TblDetalleDocumentos.StrDescripcion1" & vbCrLf
        End If
        If Forma.ChkFiltro1.Checked Then
            Strsql += ",TblDetalleDocumentos.StrUnidad " & vbCrLf
        End If
        Return Strsql

    End Function
    ''' <summary>
    ''' genera el sql para el informe de pedidos cuando no se tiene activo que muestre cantidad y detalle
    ''' </summary>
    ''' <param name="PGrupoReporte"></param>
    ''' <returns></returns>
    Public Function SqlPendientes(ByVal PGrupoReporte As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGrupoReporte)

        StrCondicion = "Where TblSaldoPedidos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrCondicion += "And TblSaldoPedidos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        StrCondicion += "And TblSaldoPedidos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        'StrCondicion = StrCondicion & " And TblSaldoPedidos.IntValorSaldo <> 0"
        'StrCondicion += "And TblSaldoPedidos.DatVence <= '" & Forma.FceFechaCorte.EditValue & "'"

        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 1
                StrCondicion += "And TblSaldoPedidos.DatVence >= '" & Forma.Intervalo.FechaI.EditValue & "'" & vbCrLf
                StrCondicion += "And TblSaldoPedidos.DatVence <= '" & Forma.Intervalo.FechaF.EditValue & "'" & vbCrLf
            Case 2
                StrCondicion += "And TblSaldoPedidos.DatVence <= '" & Forma.Intervalo.FechaI.EditValue & "'" & vbCrLf
        End Select


        StrCondicion += Forma.GrupoReporte.GetCondicion()
        'If Len(Forma.HgiCombo1.Text) > 0 Then
        '    StrCondicion = StrCondicion & " And TblCartera.IntCuota = " & Forma.HgiCombo1.Text
        'End If
        'Se hace validacion para que muestre el informe segun el saldo final del pedido
        Select Case Forma.CboColumna1.Text
            Case "Saldos"
                StrCondicion += " And TblSaldoPedidos.IntSaldoFinal > 0" & vbCrLf
            Case "Cumplidos"
                StrCondicion += " And TblSaldoPedidos.IntSaldoFinal = 0" & vbCrLf
            Case "Sobre Pedido"
                StrCondicion += " And TblSaldoPedidos.IntSaldoFinal < 0" & vbCrLf

        End Select

        Strsql = "SELECT  TblSaldoPedidos.IntEmpresa" & vbCrLf
        Strsql += ",Sum(TblSaldoPedidos.IntPedidoInicial) as Inicial" & vbCrLf
        Strsql += ",Sum(TblSaldoPedidos.IntSaldoAnterior) as Anterior" & vbCrLf
        Strsql += ",Sum(TblSaldoPedidos.IntPedido) as Pedido" & vbCrLf
        Strsql += ",Sum(TblSaldoPedidos.IntDespachado) as Despachado" & vbCrLf
        'Strsql += ",Sum(TblDespachado.IntCantidadDoc) as Despachado" & vbCrLf
        Strsql += ",Sum(TblSaldoPedidos.IntCancelado) as Cancelado" & vbCrLf
        Strsql += ",Sum(TblSaldoPedidos.IntSaldoFinal) as Saldo" & vbCrLf
        'Strsql += ",Sum(TblSaldoPedidos.IntValor) as Valor" & vbCrLf
        'Strsql += ",Sum(TblSaldoPedidos.IntValor * TblSaldoPedidos.IntSaldoFinal) as Valor" & vbCrLf
        Strsql += ",Sum((TblSaldoPedidos.IntValor * TblSaldoPedidos.IntSaldoFinal) - (TblSaldoPedidos.IntValor * TblSaldoPedidos.IntSaldoFinal) * TblSaldoPedidos.IntPorDescuento ) as Valor" & vbCrLf
        If Forma.chkFiltro3.Checked Then
            Strsql += ",TblDocumentos.StrObservaciones as Observacion" & vbCrLf
        End If



        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

        Strsql += "FROM QrySaldoPedidos as TblSaldoPedidos " & vbCrLf
        Strsql += "INNER JOIN TblDocumentos On  TblSaldoPedidos.IntEmpresa = TblDocumentos.IntEmpresa and TblSaldoPedidos.IntTransaccion = TblDocumentos.IntTransaccion And TblSaldoPedidos.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
        Strsql += EvaluarRelaciones()
        Strsql += StrCondicion
        Strsql += "GROUP BY TblSaldoPedidos.IntEmpresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        If Forma.chkFiltro3.Checked Then
            Strsql += ",TblDocumentos.StrObservaciones" & vbCrLf
        End If
        Return Strsql

    End Function

    Private Sub LlenarCamposGrupoPendientesCantidadDetalle(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Pedido"
                Informe.LlenarArr(VCampos(12), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(13), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(14), Campo(3), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(15), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(16), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

                If Forma.chkFiltro3.Checked Then
                    Informe.LlenarArr(VCampos(11), "Observacion", "Observacion" & PintNivel, PintArr, PintAlto, 1, 0, 3, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
                    'Informe.LlenarArr(VCampos(2), Campo(3), Campo(3) & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
                End If

                If Forma.chkFiltro2.Checked Then
                    Informe.LlenarArr(VCampos(10), "Detalle", "Detalle" & PintNivel, PintArr, PintAlto, 1, 0, 3, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
                End If
            Case "Producto"
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), "Unidad", PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

                If Forma.chkFiltro2.Checked Then
                    Informe.LlenarArr(VCampos(10), "Detalle", "Detalle" & PintNivel, PintArr, PintAlto, 1, 0, 3, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
                End If
            Case Else
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End Select



        Informe.LlenarArr(VCampos(3), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        Informe.LlenarArr(VCampos(4), "Anterior", "Anterior" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        Informe.LlenarArr(VCampos(5), "Pedido", "Pedido" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        Informe.LlenarArr(VCampos(6), "Despachado", "Despachado" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        Informe.LlenarArr(VCampos(7), "Cancelado", "Cancelado" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        Informe.LlenarArr(VCampos(8), "Saldo", "Saldo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(9), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)


    End Sub


    Private Sub LlenarCamposGrupoPendientes(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Pedido"
                Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(13), Campo(3), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(14), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(15), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                If Forma.chkFiltro3.Checked Then
                    Informe.LlenarArr(VCampos(9), "Observacion", "Observacion" & PintNivel, PintArr, PintAlto, 1, 0, 3, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
                    'Informe.LlenarArr(VCampos(2), Campo(3), Campo(3) & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
                End If
            Case Else
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End Select




        Informe.LlenarArr(VCampos(3), "Anterior", "Anterior" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        Informe.LlenarArr(VCampos(4), "Pedido", "Pedido" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        Informe.LlenarArr(VCampos(5), "Despachado", "Despachado" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        Informe.LlenarArr(VCampos(6), "Cancelado", "Cancelado" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        Informe.LlenarArr(VCampos(7), "Saldo", "Saldo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(8), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)


    End Sub






End Class
