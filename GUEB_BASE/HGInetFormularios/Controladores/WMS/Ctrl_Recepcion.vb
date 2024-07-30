Imports FworkHgi
Imports HGIFe
Imports ConexionDatosHGInet
Public Class Ctrl_Recepcion
    Public Shared Forma As FrmRecepcion
    Public Sub New(ByVal form As FrmRecepcion)
        Forma = form
    End Sub


    Public Function SqlPendientes(ByVal Ptransaccion As HgiComboTabla) As String
        Dim StrSql As String = String.Empty
        Try

            StrSql = "SELECT 
                    TblPedidos.IntTransaccion as Transaccion
                    , TblPedidos.IntDocumento as Documento
                    , TblPedidos.Strtercero as  Proveedor
                    ,TblTerceros.StrNombre as Nombre
                    ,TblPedidos.DatFecha
                    ,TblPedidos.DatVence
                     FROM QrySaldoPedidos TblPedidos
                    INNER JOIN tblterceros On  TblPedidos.StrTercero = TblTerceros.StrIdTercero
                    INNER JOIN TblDocumentos doc ON TblPedidos.intEmpresa = doc.IntEmpresa and TblPedidos.IntTransaccion = doc.IntTransaccion
													and TblPedidos.IntDocumento = doc.IntDocumento
                    INNER JOIN TblTransacciones Tr ON doc.IntEmpresa = Tr.IntEmpresa and doc.IntTransaccion = Tr.IntIdTransaccion " & vbCrLf

            StrSql += "WHERE TblPedidos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += " And TblPedidos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += " And TblPedidos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            StrSql += " And TblPedidos.IntTransaccion = '" & Ptransaccion.TxtClave.Text & "'" & vbCrLf
            StrSql += " and doc.IntGestion = 2"
            StrSql += " And IntSaldoFinal > 0 "
            StrSql += "  And tr.IntTipoPedido= 4 " & vbCrLf

            StrSql += "  group by TblPedidos.IntTransaccion  
			, TblPedidos.IntDocumento 
			, TblPedidos.Strtercero 
			,TblTerceros.StrNombre 
			,TblPedidos.DatFecha
			,TblPedidos.DatVence " & vbCrLf

        Catch ex As Exception

        End Try
        Return StrSql

    End Function


    Public Function CambiarEstadoOrdenCompra(ByVal DtOrdenCompra As DataTable) As Boolean
        Dim StrSql As String = String.Empty
        Dim i As Integer
        Try
            For i = 0 To DtOrdenCompra.Rows.Count - 1
                StrSql = "Update TblDocumentos Set  IntGestion = 3 " & vbCrLf
                StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrSql += "AND Inttransaccion  = '" & DtOrdenCompra.Rows(i)("Transaccion") & "'" & vbCrLf
                StrSql += "AND IntDocumento  = '" & DtOrdenCompra.Rows(i)("Documento") & "'" & vbCrLf
                Cl_Funciones.EjecutaInstruccion(StrSql, 0)

            Next
        Catch ex As Exception
            Return False
        End Try
        Return True
    End Function

    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="PTransaccion"></param>
    ''' <param name="PDocumento"></param>
    ''' <param name="PTransaccionPed"></param>
    ''' <remarks></remarks>
    Public Sub CargarDetallePedido(ByVal PTransaccion As TblTransacciones, ByVal PDocumento As Long, ByVal PTransaccionPed As String, ByVal PDocumentoPedido As Long)
        Dim PStrPedido As String
        Dim PintTotalizaPedido1 As Byte
        Dim PrStrTercero As String
        Dim StrProducto As String
        Dim StrLote As String
        Dim StrTalla As String
        Dim StrColor As String
        Dim StrLoteInv As String
        Dim StrTallaInv As String
        Dim StrColorInv As String
        Dim StrBodegaDocumento As String
        Dim StrBodega As String
        Dim StrBodegaInv As String = "0"
        Dim PrIntCantidad As Double
        Dim PrIntvalorU As Double
        Dim PrPorDescuento As Double
        Dim PrStrSerie As String
        Dim PrStrSerie1 As String
        Dim PrStrSerie2 As String
        Dim PrStrSerie3 As String
        Dim IntFactor As Single
        Dim PDatFecha1 As Date
        Dim PDatFecha2 As Date
        Dim PbolInserta As Boolean
        Dim a As String = ""
        Dim PstrTransaccion As String
        Dim PintDocumento As Long
        Dim PstrSucursalDet As String
        Dim PstrCCostoDet As String
        Dim PstrSubCCostoDet As String
        Dim Vinculado As String
        Dim StrVendedor As String
        Dim StrDescripcion1 As String
        Dim StrSql As String
        Dim Msg As String = ""



        Dim StrUnidad As String
        Dim IntCantidadInv As Double
        Dim PbolProductoGratis As Boolean
        Dim PintBase As Double


        Try

            Dim BProducto As String
            BProducto = ""


            StrBodegaDocumento = Cl_FuncionesBD.GetDocumentoCampoString(PTransaccion.IntIdTransaccion, PDocumento, "IntBodega")


            PintTotalizaPedido1 = 1


            'Validación del control de Periodo
            If PTransaccion.IntControlPeriodo = 1 Then
                'Actualiza los pedidos
                Dim i As Integer
                Dim FechaFinal As Date
                FechaFinal = Cl_FuncionesBD.GetDocumentoCampoFecha(PTransaccionPed, PDocumentoPedido, "DatFecha")
                Dim mes = Cl_FuncionesFecha.Mes(FechaFinal) - 1
                For i = mes To Cl_VariablesGlobales.PeriodoActual
                    Dim Proceso As New Cl_FuncionesBD(Forma)
                    Proceso.GeneraSaldosPedido(0, Cl_VariablesGlobales.AgnoActual, i, 0, 0, True)
                Next i
            End If

            PStrPedido = PDocumentoPedido
            StrSql = "SELECT TblSaldoPedidos.IntTransaccion as Transaccion" & vbCrLf
            StrSql += ",TblSaldoPedidos.StrTercero as TerceroEnca" & vbCrLf
            StrSql += ",TblSaldoPedidos.StrProducto as Producto" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntId as IntId" & vbCrLf

            If Cl_VariablesGlobales.PedidoXLote = True Then
                StrSql += ",TblSaldoPedidos.StrLote As Lote" & vbCrLf
            Else
                StrSql += ", TblDetalleDocumentos.StrLote as Lote" & vbCrLf
            End If

            StrSql += ",TblSaldoPedidos.StrTalla As Talla" & vbCrLf
            StrSql += ",TblSaldoPedidos.StrColor As Color" & vbCrLf
            StrSql += ",TblSaldoPedidos.IntValor As Valor" & vbCrLf
            'StrSql += ",Sum(TblSaldoPedidos.IntSaldoFinal) As Saldo" & vbCrLf
            StrSql += ",(TblSaldoPedidos.IntSaldoFinal) As Saldo" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntPorDescuento As PorDescuento" & vbCrLf
            StrSql += ",TblSaldoPedidos.StrSerie As Serie" & vbCrLf
            StrSql += ",TblSaldoPedidos.IntDocumento As Documento" & vbCrLf
            StrSql += ",TblSaldoPedidos.IntBodega As Bodega" & vbCrLf
            StrSql += ",TblSaldoPedidos.StrVinculado As Vinculado" & vbCrLf
            'StrSql += ",TblSaldoPedidos.StrDVendedor As Vendedor" & vbCrLf
            StrSql += ",TblDetalleDocumentos.StrVendedor As Vendedor" & vbCrLf
            StrSql += ",TblDetalleDocumentos.StrTercero As Tercero" & vbCrLf
            If Cl_VariablesGlobales.PedidoXSerie1 = True Then
                StrSql += ",TblDetalleDocumentos.StrSerie1 As Serie1" & vbCrLf
            End If
            If PTransaccion.IntManSerie2 = 1 Then
                StrSql += ",TblDetalleDocumentos.StrSerie2 As Serie2" & vbCrLf
            End If
            If PTransaccion.IntManSerie3 = 1 Then
                StrSql += ",TblDetalleDocumentos.StrSerie3 As Serie3" & vbCrLf
            End If
            StrSql += ",TblDetalleDocumentos.IntFactor As Factor" & vbCrLf
            StrSql += ",TblDetalleDocumentos.DatFecha1 As Fecha1" & vbCrLf
            StrSql += ",TblDetalleDocumentos.DatFecha2 As Fecha2" & vbCrLf

            'StrSql += ",Max(TblDetalleDocumentos.IntId) As IntId" & vbCrLf
            'StrSql += ",isnull(TblDetalleDocumentos.StrDescripcion1,'') as Descripcion1" & vbCrLf
            StrSql += ",Min(TblDetalleDocumentos.StrDescripcion1) as Descripcion1" & vbCrLf
            StrSql += ",TblDetalleDocumentos.StrSucursal as Sucursal" & vbCrLf
            StrSql += ",TblDetalleDocumentos.StrCCosto as CCosto" & vbCrLf
            StrSql += ",TblDetalleDocumentos.StrSubCCosto as SubCCosto" & vbCrLf

            StrSql += ",TblDetalleDocumentos.IntGratis as Gratis" & vbCrLf
            StrSql += ",SUM (TblDetalleDocumentos.IntVlrBaseImpto) as VlrBaseImpto" & vbCrLf
            StrSql += ",TblDetalleDocumentos. StrUnidad as Unidad " & vbCrLf
            StrSql += " , max (ubi.StrUbicacion) AS Ubicacion " & vbCrLf
            StrSql += "From QrySaldoPedidos As TblSaldoPedidos" & vbCrLf
            StrSql += "Left Join TblDetalleDocumentos On TblSaldoPedidos.IntEmpresa = TblDetalleDocumentos.IntEmpresa And TblSaldoPedidos.IntTransaccion = TblDetalleDocumentos.IntTransaccion And TblSaldoPedidos.IntDocumento = TblDetalleDocumentos.IntDocumento And TblSaldoPedidos.StrProducto = TblDetalleDocumentos.StrProducto" & vbCrLf
            If Cl_VariablesGlobales.PedidoXSerie = True Then
                StrSql += "And TblSaldoPedidos.StrSerie = TblDetalleDocumentos.StrSerie" & vbCrLf
            End If
            If Cl_VariablesGlobales.PedidoXLote = True Then
                StrSql += "And TblSaldoPedidos.Strlote = TblDetalleDocumentos.StrLote" & vbCrLf
            End If
            If Cl_VariablesGlobales.PedidoXColor = True Then
                StrSql += "And TblSaldoPedidos.StrColor = TblDetalleDocumentos.StrColor" & vbCrLf
            End If

            If Cl_VariablesGlobales.PedidoXTalla = True Then
                StrSql += "And TblSaldoPedidos.StrTalla = TblDetalleDocumentos.StrTalla" & vbCrLf
            End If

            If Cl_VariablesGlobales.PedidoXVinculado = True Then
                StrSql += "And TblSaldoPedidos.StrVinculado = TblDetalleDocumentos.StrVinculado" & vbCrLf
            End If

            StrSql += "Left Join TblMaximoMinimo ubi On ubi.StrProducto = TblSaldoPedidos.StrProducto  And  ubi.IntBodega= " & "'" & StrBodegaDocumento & "'" & vbCrLf


            StrSql += "Where TblSaldoPedidos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

            StrSql += "And TblSaldoPedidos.IntDocumento = " & PDocumentoPedido & vbCrLf



            StrSql += "And TblSaldoPedidos.IntTransaccion = '" & PTransaccionPed & "'" & vbCrLf
            If Cl_VariablesGlobales.PedidoCargaCeros Then
                StrSql += "And (TblSaldoPedidos.IntSaldoFinal > 0 or (TblSaldoPedidos.IntSaldoFinal = 0 and TblSaldoPedidos.IntSaldoAnterior = 0))" & vbCrLf
            Else
                StrSql += "And TblSaldoPedidos.IntSaldoFinal > 0 " & vbCrLf
            End If

            StrSql += "And TblSaldoPedidos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "And TblSaldoPedidos.Intperiodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            StrSql += "GROUP BY TblSaldoPedidos.IntTransaccion" & vbCrLf
            StrSql += ",TblSaldoPedidos.StrTercero" & vbCrLf
            StrSql += ",TblSaldoPedidos.StrProducto" & vbCrLf
            StrSql += ",TblSaldoPedidos.StrLote" & vbCrLf
            StrSql += ",TblSaldoPedidos.StrTalla" & vbCrLf
            StrSql += ",TblSaldoPedidos.StrColor" & vbCrLf
            StrSql += ",TblSaldoPedidos.IntValor" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntPorDescuento" & vbCrLf
            StrSql += ",TblSaldoPedidos.StrSerie" & vbCrLf
            StrSql += ",TblSaldoPedidos.IntDocumento" & vbCrLf
            StrSql += ",TblSaldoPedidos.IntBodega" & vbCrLf
            StrSql += ",TblSaldoPedidos.StrVinculado" & vbCrLf
            StrSql += ",TblSaldoPedidos.IntSaldoFinal" & vbCrLf
            StrSql += ",TblDetalleDocumentos.StrVendedor" & vbCrLf
            StrSql += ",TblDetalleDocumentos.StrTercero" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntFactor" & vbCrLf
            StrSql += ",TblDetalleDocumentos.DatFecha1" & vbCrLf
            StrSql += ",TblDetalleDocumentos.DatFecha2" & vbCrLf
            StrSql += ",TblDetalleDocumentos.StrSucursal" & vbCrLf
            StrSql += ",TblDetalleDocumentos.StrCCosto" & vbCrLf
            StrSql += ",TblDetalleDocumentos.StrSubCCosto" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntGratis " & vbCrLf
            StrSql += ",TblDetalleDocumentos. StrUnidad  " & vbCrLf
            If Cl_VariablesGlobales.PedidoXSerie1 = True Then
                StrSql += ",TblDetalleDocumentos.StrSerie1" & vbCrLf
            End If
            If Cl_VariablesGlobales.PedidoXLote = False Then
                StrSql += ", TblDetalleDocumentos.StrLote " & vbCrLf
            End If

            If PTransaccion.IntManSerie2 = 1 Then
                StrSql += ",TblDetalleDocumentos.StrSerie2" & vbCrLf
            End If

            If PTransaccion.IntManSerie2 = 1 Then
                StrSql += ",TblDetalleDocumentos.StrSerie3" & vbCrLf
            End If

            StrSql += ",TblDetalleDocumentos.IntId" & vbCrLf
            StrSql += " , ubi.StrUbicacion " & vbCrLf

            StrSql += "ORDER BY ubi.StrUbicacion" & vbCrLf

            'StrSql += "ORDER BY Max(TblDetalleDocumentos.IntId)" & vbCrLf


            Dim Cmd As Cl_EjecutarSQL
            Dim Lector As DataTable

            Cmd = New Cl_EjecutarSQL(1)
            Lector = New DataTable
            Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            Dim J As Integer
            If Lector.Rows.Count = 0 Then
                Cl_FuncionesForms.MensajeSatisfactorio("No hay Pedidos Pendientes")
            End If


            For J = 0 To Lector.Rows.Count - 1
                Try


                    PstrTransaccion = Lector.Rows(J)("Transaccion")
                    Try
                        PrStrTercero = Lector.Rows(J)("Tercero")
                    Catch ex As Exception
                        PrStrTercero = "0"
                    End Try

                    StrProducto = Lector.Rows(J)("Producto")
                    StrBodega = Lector.Rows(J)("Bodega")
                    StrLote = Lector.Rows(J)("lote")
                    StrTalla = Lector.Rows(J)("Talla")
                    StrColor = Lector.Rows(J)("Color")
                    Try
                        IntFactor = Lector.Rows(J)("Factor")
                    Catch ex As Exception
                        IntFactor = 1
                    End Try

                    PDatFecha1 = If(IsDate(Lector.Rows(J)("Fecha1")), Lector.Rows(J)("Fecha1"), Cl_VariablesGlobales.FechaNula)
                    PDatFecha2 = If(IsDate(Lector.Rows(J)("Fecha2")), Lector.Rows(J)("Fecha2"), Cl_VariablesGlobales.FechaNula)
                    PintDocumento = Lector.Rows(J)("Documento")

                    PrIntvalorU = Cl_FuncionesBD.GetDetalleDocumentosCampoDouble(PstrTransaccion, PintDocumento, StrProducto, "IntValorUnitario", Lector.Rows(J)("IntId"))
                    PrIntCantidad = Lector.Rows(J)("Saldo")
                    Try
                        PrPorDescuento = Lector.Rows(J)("PorDescuento")
                    Catch ex As Exception
                        PrPorDescuento = 0
                    End Try

                    PrStrSerie = J

                    If Cl_VariablesGlobales.PedidoXSerie = True Then
                        PrStrSerie = Lector.Rows(J)("Serie")
                    End If


                    If PTransaccion.IntPrecioUnitario = 7 Then
                        PrIntvalorU = Cl_FuncionesBD.GetInventarioCostoProducto(StrProducto, StrLote, StrBodegaDocumento)
                    End If


                    PrStrSerie1 = PintDocumento
                    If Cl_VariablesGlobales.PedidoXSerie1 = True Then
                        PrStrSerie1 = Lector.Rows(J)("Serie1")

                    End If

                    If PTransaccion.IntManSerie2 = 1 Then
                        PrStrSerie2 = Lector.Rows(J)("Serie2")
                    Else
                        PrStrSerie2 = "0"
                    End If

                    If PTransaccion.IntManSerie3 = 1 Then
                        PrStrSerie3 = Lector.Rows(J)("Serie3")
                    Else
                        PrStrSerie3 = "0"
                    End If


                    Vinculado = Lector.Rows(J)("Vinculado")
                    Try
                        StrVendedor = Lector.Rows(J)("Vendedor")
                    Catch ex As Exception
                        StrVendedor = "0"
                    End Try

                    Try
                        StrDescripcion1 = CStr(Lector.Rows(J)("Descripcion1"))
                    Catch ex As Exception
                        StrDescripcion1 = ""
                    End Try



                    PbolInserta = True
                    If Cl_VariablesGlobales.PedidoXBodega Then
                        StrBodegaInv = StrBodega
                    Else
                        StrBodegaInv = StrBodegaDocumento
                    End If
                    If Cl_VariablesGlobales.PedidoSoloSaldo = True And (PTransaccion.IntTipoTransaccion = 20 Or PTransaccion.IntTipoTransaccion = 4) Then

                        If Cl_VariablesGlobales.PedidoXLote Then
                            StrLoteInv = StrLote
                        Else
                            StrLoteInv = "0"
                        End If

                        If Cl_VariablesGlobales.PedidoXTalla Then
                            StrTallaInv = StrTalla
                        Else
                            StrTallaInv = "0"
                        End If
                        If Cl_VariablesGlobales.PedidoXColor Then
                            StrColorInv = StrColor
                        Else
                            StrColorInv = "0"
                        End If

                    End If


                    Try
                        PstrSucursalDet = Lector.Rows(J)("Sucursal")
                    Catch ex As Exception
                        PstrSucursalDet = "0"
                    End Try

                    Try
                        PstrCCostoDet = Lector.Rows(J)("CCosto")
                    Catch ex As Exception
                        PstrCCostoDet = "0"
                    End Try

                    Try
                        PstrSubCCostoDet = Lector.Rows(J)("SubCCosto")
                    Catch ex As Exception
                        PstrSubCCostoDet = "0"
                    End Try

                    Try
                        StrUnidad = Lector.Rows(J)("Unidad")
                    Catch ex As Exception
                        StrUnidad = Cl_FuncionesBD.GetDetalleDocumentosCampoString(PstrTransaccion, PintDocumento, StrProducto, "StrUnidad")
                    End Try
                    IntCantidadInv = PrIntCantidad * Cl_FuncionesBD.GetPresentacionCantidad(StrProducto, StrUnidad)

                    Try
                        PbolProductoGratis = Lector.Rows(J)("Gratis")
                    Catch ex As Exception
                        PbolProductoGratis = False
                    End Try

                    Try
                        PintBase = Lector.Rows(J)("VlrBaseImpto")
                    Catch ex As Exception
                        PintBase = 0
                    End Try


                    If PbolInserta = True Then


                        'Insertar detalle 
                        Dim insertar As Boolean = True

                        'Se agrega ciclo para ingresar detalles si se maneja lotes segun la cantidad pedida y disponibilidad de inv en lotes.
                        While insertar = True
                            insertar = Cl_FuncionesDoc.CreaDetalleDocumentos(PTransaccion.IntIdTransaccion, PDocumento, StrProducto, StrUnidad, StrLote, StrTalla, StrColor, PintDocumento, PrStrTercero, PrIntCantidad, IntCantidadInv, PrIntvalorU, PrStrSerie, PrStrSerie1, PrStrSerie2, PrStrSerie3, IntFactor, PDatFecha1, PDatFecha2, StrBodegaInv, False, 0, PrPorDescuento, Vinculado, StrVendedor, PstrSucursalDet, PstrCCostoDet, PstrSubCCostoDet, 0, 0, StrDescripcion1, False, 1, Msg, True, PbolProductoGratis, PintBase)
                        End While



                    End If


                Catch ex As Exception
                    Cl_Funciones.DesplegarError(ex)
                End Try
            Next J

            Cl_FuncionesBD.ActualizaDetalleDocumento(PTransaccion.IntIdTransaccion, PDocumento, False, PTransaccion.IntIvaIncluido)
            'actualiza la ubicacion del producto con la registrada en el maestro deproductos en la pestaña maximos y minimos
            ActualizaUbicacionProducto(PTransaccion.IntIdTransaccion, PDocumento)

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    ''' <summary>
    ''' actualiza la ubicacion en el detalle del documento
    ''' </summary>
    ''' <param name="PTransaccion">codigo de la transaccion</param>
    ''' <param name="PDocumento">numero de documento</param>
    Public Sub ActualizaUbicacionProducto(ByVal PTransaccion As String, ByVal PDocumento As Long)
        Dim Strsql As String = ""
        Try
            Strsql = "Update TblDetalleDocumentos" & vbCrLf
            Strsql += "Set TbldetalleDocumentos.StrUbicacion = M.StrUbicacion " & vbCrLf
            Strsql += "From TbldetalleDocumentos Det  " & vbCrLf
            Strsql += " INNER JOIN TblProductos P On P.StrIdProducto = Det.StrProducto " & vbCrLf
            Strsql += "INNER JOIN TblMaximoMinimo M On M.StrProducto = det.StrProducto And M.IntBodega = Det.IntBodega " & vbCrLf
            Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntTransaccion = '" & PTransaccion & "'" & vbCrLf
            Strsql += "And IntDocumento = " & PDocumento & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)


        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Sub

End Class
