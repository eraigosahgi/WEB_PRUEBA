Imports System.IO
Imports FworkHgi
Imports System.Windows.Forms
''Imports HGInetLibreriaDTOs.Modelos
Imports DevExpress.XtraEditors.DXErrorProvider
Imports DevExpress.XtraEditors
Imports ConexionDatosHGInet


''' <summary>
''' Clase con funciones para documentos
''' </summary>
''' <remarks></remarks>
Public Class Cl_FuncionesDoc

    'si se realiza un cambio en la columna cantidad envía el valor que tenía para cálculo de inventario
    Public Shared IntCantidadAnterior As Double = 0
    Public Shared StrValidaSerie As String
    Public Shared StrValidaSerie1 As String
    Public Shared StrValidaSerie2 As String
    Public Shared StrValidaSerie3 As String
    Public Shared StrMensajeDescuento As String


    'Public Shared GBolIvaIncluido As Boolean
    'Public Shared GbytValidaDescuento As Byte
    'Public Shared GintAsumeCantidadUno As Byte
    'Public Shared GBytMensajeMaximo As Byte
    'Public Shared GBytMensajeMinimo As Byte
    'Public Shared GintCapturaTotal As Byte
    'Public Shared GintDescuentoCompuesto As Byte
    'Public Shared MintControlExistencias As Integer
    'Public Shared MBytManejaEnsamble As Byte
    'Public Shared IntValorUnitarioTr As Byte
    'Public Shared MbytIncrementaSerie As Byte
    'Public Shared MintValidaCosto As Integer
    'Public Shared GintValidaPrecio As Byte
    'Public Shared GBytListaPreciosMinimo As Byte
    'Public Shared NoCantidadFactor As Byte
    'Public Shared AsignaFactor As Integer


    'Public Shared GStrTransaccion As String
    'Public Shared GStrTercero As String
    'Public Shared GStrBodega As String
    'Public Shared GDatFecha As Date
    'Public Shared GPorDescuento As Double

    ''' <summary>
    ''' !!!
    ''' </summary>
    ''' <param name="PDocumento"></param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetPendienteDocumento(ByVal PDocumento As Long) As Boolean
        Dim Strsql As String
        Dim Cantidad As Long
        Strsql = "Select Count(IntDocumento)"
        Strsql += "from TblPendientes "
        Strsql += "where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
        Strsql += "And IntDocumento = " & PDocumento

        Try
            Cantidad = Cl_VariablesGlobales.RetornaSql(Strsql)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Cantidad = 0
        End Try
        If Cantidad > 0 Then
            Return True
        Else
            Return False
        End If

    End Function


    ''' <summary>
    ''' !!!
    ''' </summary>
    ''' <param name="PStrTransaccion"></param>
    ''' <param name="PintDocumento"></param>
    ''' <param name="PbytTipoCartera"></param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function ActualizaDocValores(ByVal PStrTransaccion As String, ByVal PintDocumento As Long, ByVal PbytTipoCartera As Byte) As Boolean
        Dim PbytValor As Byte
        Dim PbytValDoc As Byte
        Dim PbytSoloTransaccion As Byte
        Dim StrTercero As String
        Dim Strlocal As String
        Dim j As Integer
        StrTercero = Cl_FuncionesBD.GetDocumentoCampoString(PStrTransaccion, PintDocumento, "StrTercero")
        Strlocal = Cl_FuncionesBD.GetDocumentoCampoString(PStrTransaccion, PintDocumento, "StrLocal")

        'PbytSoloTransaccion = EmpresaDocValST(Gintempresa)
        PbytSoloTransaccion = Cl_FuncionesBD.GetEmpresaCampoByte("intDocValSt")

        For j = 1 To 4
            PbytValDoc = j
            'PbytValor = EmpresaDocVal(Gintempresa, PbytValDoc)
            PbytValor = Cl_FuncionesBD.GetEmpresaCampoByte("intDocVal" & j)
            Call ActualizaDocValoresDet(PbytValDoc, PbytValor, PStrTransaccion, PintDocumento, StrTercero, Strlocal, PbytTipoCartera, PbytSoloTransaccion)
        Next j

        Return True
    End Function

    ''' <summary>
    ''' !!! Referencias: ActualizaDocValores(no es usado)
    ''' </summary>
    ''' <param name="PbytValDoc"></param>
    ''' <param name="PbytValor"></param>
    ''' <param name="PStrTransaccion"></param>
    ''' <param name="PintDocumento"></param>
    ''' <param name="PstrTercero"></param>
    ''' <param name="pstrlocal"></param>
    ''' <param name="PbytTipoCartera"></param>
    ''' <param name="PbytSoloTransaccion"></param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function ActualizaDocValoresDet(ByVal PbytValDoc As Byte, ByVal PbytValor As Byte, ByVal PStrTransaccion As String, ByVal PintDocumento As Long, ByVal PstrTercero As String, ByVal pstrlocal As String, ByVal PbytTipoCartera As Byte, ByVal PbytSoloTransaccion As Byte) As Boolean
        Dim Strsql As String
        Dim IntValor As Double
        Dim StrTransaccion As String = PStrTransaccion
        If PbytSoloTransaccion = 0 Then
            StrTransaccion = "*"

        End If

        IntValor = 0
        Select Case PbytValor
            Case 0
                IntValor = IntValor
            Case 1
                IntValor = Cl_FuncionesBD.GetCarteraSaldo(StrTransaccion, 0, "0", PstrTercero, "0", PbytTipoCartera, 1)

            Case 2
                IntValor = Cl_FuncionesBD.GetCarteraSaldo(StrTransaccion, 0, "0", PstrTercero, pstrlocal, PbytTipoCartera, 1)
            Case 3
                IntValor = Cl_FuncionesBD.GetCarteraSaldo(StrTransaccion, 0, "0", PstrTercero, "0", PbytTipoCartera, 2)
            Case 4
                IntValor = Cl_FuncionesBD.GetCarteraSaldo(StrTransaccion, 0, "0", PstrTercero, pstrlocal, PbytTipoCartera, 2)
            Case 5
                IntValor = Cl_FuncionesBD.GetCarteraSaldo(StrTransaccion, 0, "1", PstrTercero, pstrlocal, PbytTipoCartera, 2)
            Case 6
                IntValor = Cl_FuncionesBD.GetCarteraSaldo(StrTransaccion, 0, "2", PstrTercero, pstrlocal, PbytTipoCartera, 2)
            Case 7
                'IntValor = PagosTerceroPeriodo(PstrTercero, pstrlocal, 1, PintTransaccion)
                IntValor = Cl_FuncionesBD.GetPagosDet(StrTransaccion, PstrTercero, "*")
            Case 8
                IntValor = Cl_FuncionesBD.GetPagosDet(StrTransaccion, PstrTercero, pstrlocal)

            Case 9
                'IntValor = DocumentoVrGrabado("TblDetalleDocumentos", PintTransaccion, PintDocumento, 0)
            Case 10
                'IntValor = DocumentoVrExcento("TblDetalleDocumentos", PintTransaccion, PintDocumento, 0)

        End Select
        If PbytValor > 0 Then




            Strsql = "UPDATE TblDocumentos SET IntValor" & PbytValDoc & " = " & IntValor & vbCrLf
            Strsql += "Where IntEmpresa  = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntTransaccion  = '" & PStrTransaccion & "'" & vbCrLf
            Strsql += "And IntDocumento  = " & PintDocumento & vbCrLf
            If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then
                ActualizaDocValoresDet = True
            End If
        End If
        Return True
    End Function

    ''' <summary>
    ''' !!!
    ''' </summary>
    ''' <param name="PstrTercero"></param>
    ''' <param name="Pbytlocal"></param>
    ''' <param name="pstrlocal"></param>
    ''' <param name="PintTipoCartera1"></param>
    ''' <param name="PbytCapInt"></param>
    ''' <param name="PbytSoloTransaccion1"></param>
    ''' <param name="PStrTransaccion"></param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function SaldoInicialTerceroLocal1(ByVal PstrTercero As String, ByVal Pbytlocal As Byte, ByVal pstrlocal As String, ByVal PintTipoCartera1 As Byte, ByVal PbytCapInt As Byte, ByVal PbytSoloTransaccion1 As Byte, ByVal PStrTransaccion As Integer) As Double

        Dim StrSql As String
        StrSql = "SELECT Sum(TblCartera.IntValorInicial) AS SumaDeIntValorSaldo"
        StrSql = StrSql & " FROM TblTransacciones INNER JOIN TblCartera ON (TblTransacciones.IntEmpresa = TblCartera.IntEmpresa) AND (TblTransacciones.IntIdTransaccion = TblCartera.IntTransaccion)"
        If PintTipoCartera1 = 1 Then
            StrSql = StrSql & " WHERE TblTransacciones.IntCxC =1"
        Else
            StrSql = StrSql & " WHERE TblTransacciones.IntCxP =1"
        End If
        StrSql = StrSql & " AND TblCartera.StrTercero ='" & PstrTercero & "'"
        StrSql = StrSql & " AND TblCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
        StrSql = StrSql & " AND TblCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual
        StrSql = StrSql & " AND TblCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual
        If Pbytlocal = 1 Then
            StrSql = StrSql & " AND TblCartera.IntDocRef = '" & pstrlocal & "'"
        End If
        If PbytCapInt = 1 Then
            StrSql = StrSql & " AND TblCartera.IntCuota < '" & 99 & "'"
        End If
        If PbytCapInt = 2 Then
            StrSql = StrSql & " AND TblCartera.IntCuota = '" & 99 & "'"
        End If

        If PbytSoloTransaccion1 = 1 Then
            StrSql = StrSql & " AND TblCartera.Inttransaccion = '" & PStrTransaccion & "'"
        End If


        StrSql = StrSql & " GROUP BY TblCartera.StrTercero"
        Try
            Return Cl_VariablesGlobales.RetornaSql(StrSql)
        Catch ex As Exception
            'Cl_Funciones.DesplegarError(ex)
            Return 0
        End Try



    End Function


    'Public Function SaldoTerceroLocal(ByVal PstrTercero As String, ByVal Pbytlocal As Byte, ByVal pstrlocal As String, ByVal PintTipoCartera As Byte, ByVal PbytSoloTransaccion As Byte, ByVal PintTransaccion As Integer) As Double
    '    Dim LobjDatos1 As ClsDatos
    '    Dim LarrRegistro1()
    '    Dim Strsql As String
    '    LobjDatos1 = New ClsDatos
    '    SaldoTerceroLocal = 0

    '    Strsql = "SELECT Sum(TblCartera.IntValorSaldo) AS SumaDeIntValorSaldo"
    '    Strsql = Strsql & " FROM TblTransacciones INNER JOIN TblCartera ON (TblTransacciones.IntEmpresa = TblCartera.IntEmpresa) AND (TblTransacciones.IntIdTransaccion = TblCartera.IntTransaccion)"
    '    If PintTipoCartera = 1 Then
    '        Strsql = Strsql & " WHERE TblTransacciones.IntCxC =1"
    '    Else
    '        Strsql = Strsql & " WHERE TblTransacciones.IntCxP =1"
    '    End If
    '    Strsql = Strsql & " AND TblCartera.StrTercero ='" & PstrTercero & "'"
    '    Strsql = Strsql & " AND TblCartera.IntEmpresa = " & Gintempresa
    '    Strsql = Strsql & " AND TblCartera.IntAno = " & gIntAno
    '    Strsql = Strsql & " AND TblCartera.IntPeriodo = " & gIntperiodo
    '    If Pbytlocal = 1 Then
    '        Strsql = Strsql & " AND TblCartera.IntDocRef = '" & pstrlocal & "'"
    '    End If
    '    If PbytSoloTransaccion = 1 Then
    '        Strsql = Strsql & " AND TblCartera.Inttransaccion = " & PintTransaccion
    '    End If
    '    Strsql = Strsql & " GROUP BY TblCartera.StrTercero"



    '    If (LobjDatos1.AbrirQ(Strsql, lobjadoconexion, 1) = "0") Then
    '    Else
    '        NoConsulta(Strsql)
    '    End If
    '    If LobjDatos1.NumRegistros > 0 Then
    '        LobjDatos1.Primero()
    '        LobjDatos1.LeerRegistro(LarrRegistro1)
    '        SaldoTerceroLocal = Val(LarrRegistro1(1))
    '    End If
    '    LobjDatos1.Cerrar()
    '    LobjDatos1 = Nothing

    'End Function

    ''' <summary>
    ''' Valida un descuento
    ''' </summary>
    ''' <param name="GbytValidaDescuento">???</param>
    ''' <param name="PPorcentaje">Porcentaje</param>
    ''' <param name="PTercero">Tercero</param>
    ''' <param name="PProducto">Producto</param>
    ''' <relation>Negocio</relation>
    ''' <returns>True si tiene descuento</returns>
    ''' <remarks><see>
    '''    Cl_FuncionesBD.GetTerceroCampoDouble
    '''    Cl_FuncionesBD.GetProductoDescuento
    ''' </see></remarks>
    Public Shared Function ValidaDescuentoMaximo(ByVal GbytValidaDescuento As Byte, ByVal PPorcentaje As Double, ByVal PTercero As String, ByVal PProducto As String, ByVal PLote As String, ByVal PTransaccion As String) As Boolean
        Dim Resultado As Boolean = False
        Dim DescuentoMaximo As Double
        If GbytValidaDescuento = 0 Then
            Return True
        End If
        If PProducto = "0" Then
            Return True
        End If
        If PPorcentaje > 1 Then
            Return False

        End If

        DescuentoMaximo = Cl_FuncionesBD.GetProductoDescuentoMaximo(PTransaccion, PProducto, PLote)

        If DescuentoMaximo = 0 Then
            Return True
        End If

        If DescuentoMaximo >= PPorcentaje Then
            Return True
        End If
        Return False


    End Function

    ''' <summary>
    ''' !!! Referencias: ValidaCampos(que lo refencia Recalcularvalores(que no es usado))
    ''' </summary>
    ''' <param name="PTransaccion"></param>
    ''' <param name="GBytMensajeMaximo"></param>
    ''' <param name="GBytMensajeMinimo"></param>
    ''' <param name="MintTipoTransaccion"></param>
    ''' <param name="MintControlExistencias"></param>
    ''' <param name="MBytManejaEnsamble"></param>
    ''' <param name="PProducto"></param>
    ''' <param name="PLote"></param>
    ''' <param name="PBodega"></param>
    ''' <param name="Respuesta"></param>
    ''' <param name="PMensaje"></param>
    ''' <param name="PCantidad"></param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function ValidaCantidad(ByVal PTransaccion As String, ByVal GBytMensajeMaximo As Byte, ByVal GBytMensajeMinimo As Byte, ByVal MintTipoTransaccion As Byte, ByVal MintControlExistencias As Byte, ByVal MBytManejaEnsamble As Byte, ByVal PProducto As String, ByVal PUnidad As String, ByVal PLote As String, ByVal PTalla As String, ByVal PColor As String, ByRef PBodega As String, ByRef Respuesta As Byte, ByRef PMensaje As String, ByRef PCantidad As String, ByVal PCantidadMinima As Integer) As Integer
        Dim IntKardex As Byte
        Dim Cantidad As Double
        Dim Saldo As Double
        Cantidad = Val(PCantidad) * Cl_FuncionesBD.GetPresentacionCantidad(PProducto, PUnidad)

        IntKardex = Cl_FuncionesBD.GetProductoCampoByte(PProducto, "IntKardex")


        If IntKardex = 1 Then
            If Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntLote") And (Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntTipoTransaccion") = 20 Or Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntTipoTransaccion") = 4) Then
                Saldo = Cl_FuncionesBD.GetInventarioSaldo(PProducto, PLote, PTalla, PColor, PBodega, True, True, True)
            Else
                Saldo = Cl_FuncionesBD.GetInventarioSaldo(PProducto, PLote, PTalla, PColor, PBodega, False, True, True)
            End If



            Select Case MintTipoTransaccion
                    Case 1
                        If GBytMensajeMaximo = 1 Then
                            If (Saldo + Cantidad) > Cl_FuncionesBD.GetInventarioMaximo(PProducto, PLote, PBodega) Then
                                Respuesta = 1
                                PMensaje = "Existencia Por Encima del Máximo" & vbCrLf & vbCrLf

                            End If
                        End If
                    Case 20, 4
                        If GBytMensajeMinimo = 1 Then
                            If (Saldo - Cantidad) < Cl_FuncionesBD.GetInventarioMinimo(PProducto, PLote, PBodega) Then
                                Respuesta = 1
                                PMensaje = "Existencia Por debajo del Mínimo" & vbCrLf & vbCrLf
                            End If
                        End If
                End Select
            If PCantidadMinima > Cantidad And PCantidadMinima <> 0 Then
                Respuesta = 2
                PMensaje = "La cantidad minima debe ser : " & PCantidadMinima & vbCrLf
            End If

            Select Case MintControlExistencias
                    Case 1
                    If Cantidad > Saldo Then
                        'se valida si ya hay bloqueo
                        If Respuesta <> 2 Then
                            Respuesta = 1
                            PMensaje = " Saldo Inexistente"
                        Else
                            PMensaje += "  Saldo Inexistente"
                        End If

                    End If
                Case 2
                        If Cantidad < 0 Then
                        Else
                            If Saldo <= 0 Then
                                Respuesta = 2
                                PMensaje = " Saldo Inexistente"
                            Else
                                If Cantidad > Saldo Then
                                    Respuesta = 2
                                    PMensaje = " Saldo Inexistente"
                                End If
                            End If
                        End If
                    Case 3
                        Saldo = Saldo - Cl_FuncionesBD.GetSaldoPedidoTotalXProducto(PTransaccion, PProducto)
                        If Cantidad < 0 Then
                        Else
                            If Saldo <= 0 Then
                                Respuesta = 2
                                PMensaje = "la cantidad mas los pedidos supera el saldo existente"
                            Else
                                If Cantidad > Saldo Then
                                    Respuesta = 2
                                    PMensaje = "la cantidad mas los pedidos supera el saldo existente"
                                End If
                            End If
                        End If
                End Select

            End If
            ValidaCantidad = Respuesta
        If MBytManejaEnsamble Then
            Dim TrEnsamble As String
            Dim EnsambleXBodega As Byte
            Dim TipoEnsamble As Byte
            TrEnsamble = Cl_FuncionesBD.GetTransaccionCampoString(PTransaccion, "IntTrEnsamble")
            EnsambleXBodega = Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntEnsamblexBodega")
            TipoEnsamble = Cl_FuncionesBD.GetTransaccionCampoInteger(PTransaccion, "IntTipoEnsamble")
            ValidaExistenciasEnsamble(TrEnsamble, PProducto, TipoEnsamble, EnsambleXBodega, PBodega, Cantidad, Respuesta, PMensaje)

        End If


    End Function
    ''' <summary>
    ''' Valida la cantidad del producto tiene el pedido y esta descargando.
    ''' </summary>
    ''' <param name="PStrTransaccion">Transaccion</param>
    ''' <param name="PProducto">Producto</param>
    ''' <param name="PLote">Lote</param>
    ''' <param name="PTalla">Talla</param>
    ''' <param name="PColor">Color</param>
    ''' <param name="PBodega">Bodega</param>
    ''' <param name="Respuesta">Respuesta</param>
    ''' <param name="PCantidad">Cantidad</param>
    ''' <param name="PstrTercero"></param>
    ''' <param name="PintDocumento"></param>
    ''' <returns></returns>
    Public Shared Function ValidaCantidadPedido(ByVal PstrTercero As String, ByVal PStrTransaccion As String, ByVal PintDocumento As Integer, ByVal PProducto As String, ByVal PLote As String, ByVal PTalla As String, ByVal PColor As String, ByRef PBodega As String, ByRef Respuesta As Byte, ByRef PCantidad As String, ByRef PMensaje As String) As Integer
        Dim Saldo As Double

        Saldo = Cl_FuncionesBD.GetSaldoPedidoPorProducto(PProducto, PLote, PTalla, PColor, PBodega, PstrTercero, PStrTransaccion, PintDocumento)

        Select Case Cl_VariablesGlobales.ControlExistenciasPedidos
            Case 1
                If PCantidad > Saldo Then
                    Respuesta = 1
                    PMensaje = " La cantidad Supera el pedido"
                End If
            Case 2
                'cuando es bloqueo se valida si tiene despachos parciales  para realizar el bloqueo respectivo
                If Cl_VariablesGlobales.PedidoParcial = False Then
                    If PCantidad <> Saldo Then
                        Respuesta = 2
                        PMensaje = " La cantidad es diferente al saldo del pedido"
                    End If
                Else
                    'si permite despachos parciales solo se valida que la cantidad no sea  superior al saldo
                    If PCantidad > 0 Then

                        If PCantidad > Saldo Then
                            Respuesta = 2
                            PMensaje = " La cantidad Supera el pedido"
                        End If
                    End If
                End If


        End Select


        ValidaCantidadPedido = Respuesta


    End Function

    ''' <summary>
    ''' !!! Referencias: ValidaCantidad(que lo referencia ValidaCampos(que lo refencia Recalcularvalores(que no es usado))) y XValidaCantidad(que no es usado)
    ''' </summary>
    ''' <param name="TREnsamble"></param>
    ''' <param name="PProducto"></param>
    ''' <param name="PEnsambleXBodega"></param>
    ''' <param name="Pbodega"></param>
    ''' <param name="PCantidad"></param>
    ''' <param name="PRespuesta"></param>
    ''' <param name="Pmensaje"></param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Shared Function ValidaExistenciasEnsamble(ByVal TREnsamble As String, ByVal PProducto As String, PTipoEnsamble As Byte, ByVal PEnsambleXBodega As Byte, ByVal Pbodega As String, ByVal PCantidad As Double, ByRef PRespuesta As Byte, ByRef Pmensaje As String) As Boolean
        Dim Kardex As Byte
        Dim ControlExistencias As Byte
        Dim StrSql As String
        Dim ProductoPPal As String
        Dim ProductoSec As String
        Dim Cantidad As Double
        Dim CantidadTotal As Double
        Dim PLote As String = "0"
        Dim PTalla As String = "0"
        Dim PColor As String = "0"
        If PRespuesta > 0 Then
            Return True

        End If

        ControlExistencias = Cl_FuncionesBD.GetTransaccionCampoByte(TREnsamble, "intControlExistencias")

        StrSql = "SELECT StrProductoPpal as ProductoPpal" & vbCrLf
        StrSql += ",StrProductoSecundario as ProductoSec" & vbCrLf
        StrSql += ",IntCantidad as Cantidad" & vbCrLf
        StrSql += ",StrBodega as Bodega" & vbCrLf
        StrSql += "From TblEnsamble " & vbCrLf
        StrSql += "Where StrProductoPPal = '" & PProducto & "'" & vbCrLf
        StrSql += "And IntTipo = " & PTipoEnsamble & vbCrLf

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            Try

                ProductoPPal = Lector.Rows(J)("ProductoPpal")
                ProductoSec = Lector.Rows(J)("ProductoSec")
                Cantidad = Lector.Rows(J)("Cantidad")
                If PEnsambleXBodega = 1 Then
                    Pbodega = Lector.Rows(J)("Bodega")

                End If
                Kardex = Cl_FuncionesBD.GetProductoCampoByte(ProductoSec, "IntKardex")
                CantidadTotal = PCantidad * Cantidad

                If Kardex = 1 Then
                    Select Case ControlExistencias
                        Case 1
                            If CantidadTotal > Cl_FuncionesBD.GetInventarioSaldo(ProductoSec, PLote, PTalla, PColor, Pbodega, True, True, True) Then
                                PRespuesta = 1
                                Pmensaje = " Saldo Inexistente Producto Ensamble " & ProductoSec

                            End If
                        Case 2
                            If CantidadTotal > Cl_FuncionesBD.GetInventarioSaldo(ProductoSec, PLote, PTalla, PColor, Pbodega, True, True, True) Then
                                PRespuesta = 2
                                Pmensaje = " Saldo Inexistente Producto Ensamble " & ProductoSec

                            End If
                    End Select
                End If

            Catch ex As Exception

            End Try

        Next J
        Return True

    End Function

    ''' <summary>
    ''' !!! Referencias: Recalcularvalores(no es usado).
    ''' </summary>
    ''' <param name="PTercero"></param>
    ''' <param name="PProducto"></param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function DescuentoMaximo(ByVal PTercero As String, ByVal PProducto As String) As Double
        Dim DescuentoW As Double
        Dim Descuento As Double

        'DescuentoW = Cl_FuncionesBD.GetTerceroCampoDouble(PTercero, "IntDescuento")
        'If DescuentoW > Descuento Then
        'Descuento = DescuentoW

        'End If

        DescuentoW = Cl_FuncionesBD.GetProductoDescuentoMaximo(PProducto, True, True)
        If DescuentoW > Descuento Then
            Descuento = DescuentoW
        End If

        Return Descuento
    End Function


    ''' <summary>
    ''' Valida el valor unitario de un producto
    ''' </summary>
    ''' <param name="Producto">Producto</param>
    ''' <param name="PBodega">Bodega</param>
    ''' <param name="PLote">Lote</param>
    ''' <param name="PTransaccion">Transacción</param>
    ''' <param name="PTercero">Tercero</param>
    ''' <param name="PFecha">Fecha</param>
    ''' <param name="PValor">Valor</param>
    ''' <param name="PValidaCosto">1 o 2</param>
    ''' <param name="PValidaPrecio">1</param>
    ''' <param name="GBytListaPreciosMinimo">Parametro de la transacción con el codigo de la lista minima a validar</param>
    ''' <param name="Respuesta">Respuesta</param>
    ''' <param name="PMensaje">Mensaje</param>
    ''' <param name="GBolIvaIncluido">True o False</param>
    ''' <relation>Negocio</relation>
    ''' <remarks><see>
    '''    Cl_FuncionesBD.GetProductoCampoByte
    '''    Cl_FuncionesBD.ProductoIva
    '''    Cl_FuncionesBD.ProductoImpuesto1
    '''    Cl_FuncionesBD.GetInventarioCosto
    '''    Cl_FuncionesBD.GetProductoPrecio
    ''' </see></remarks>
    Public Shared Sub ValidaVrUnitario(ByVal Producto As String, ByVal PBodega As String, ByVal PLote As String, ByVal PTransaccion As String, ByVal PTercero As String, ByVal PVinculado As String, ByVal PFecha As Date, ByVal PValor As Double, ByVal PValidaCosto As Byte, ByVal PValidaPrecio As Byte, ByVal GBytListaPreciosMinimo As Byte, ByRef Respuesta As Byte, ByRef PMensaje As String, ByVal GBolIvaIncluido As Boolean, Optional ByVal BolDescuentaIvaDelvalor As Boolean = True)

        Dim IntKardex As Byte
        Dim IntActualiza As Byte = 1
        Dim DecimalesTransaccion As Integer = Cl_FuncionesBD.GetTransaccionCampoInteger(PTransaccion, "IntDecimalesDet ")
        'Se Puso byVal al Valor para que no cambie el vr unitario
        'Frescongeados

        IntKardex = Cl_FuncionesBD.GetProductoCampoByte(Producto, "IntKardex")

        If IntKardex = 1 Then
            If IntActualiza = 1 Then
                If GBolIvaIncluido Then
                    'se valida si el valor se debe descontar el iva.
                    If BolDescuentaIvaDelvalor Then

                        Dim valor As Double
                        valor = PValor
                        valor = PValor / (1 + Cl_FuncionesBD.ProductoIva(Producto, PTercero) + Cl_FuncionesBD.ProductoImpuesto1(Producto))
                        PValor = Decimal.Round(valor, DecimalesTransaccion, MidpointRounding.AwayFromZero)

                    End If
                End If

            End If

            Select Case PValidaCosto

                Case 1
                    If PValor < Cl_FuncionesBD.GetInventarioCosto(Producto, PLote, PBodega, PTransaccion, False) Then
                        Respuesta = 1
                        PMensaje = " Precio por Debajo Del costo"
                    End If
                Case 2
                    If PValor < Cl_FuncionesBD.GetInventarioCosto(Producto, PLote, PBodega, PTransaccion, False) Then
                        Respuesta = 2
                        PMensaje = " Precio por Debajo Del costo"


                    End If


            End Select
        End If
        'Se valida si ya hay bloqueo por costo para que se siga con esa restriccion
        If Respuesta <> 2 Then
            If PValidaPrecio = 1 Then
                Dim Precio As Double
                Precio = Cl_FuncionesBD.GetProductoPrecio(PBodega, PTercero, Producto, GBytListaPreciosMinimo, PFecha, PVinculado)

                If GBolIvaIncluido Then
                    Dim valor1 As Double
                    valor1 = Precio / (1 + Cl_FuncionesBD.ProductoIva(Producto, PTercero) + Cl_FuncionesBD.ProductoImpuesto1(Producto))
                    Precio = valor1
                    Precio = Decimal.Round(Precio, DecimalesTransaccion, MidpointRounding.AwayFromZero)
                    'End If
                End If
                If Val(PValor) < Precio Then
                    Respuesta = 2
                    PMensaje = "Precio por debajo del Registrado al Producto"
                End If


            End If

        End If


    End Sub

    ''' <summary>
    ''' Recuepera el valor unitario del producto
    ''' </summary>
    ''' <param name="PstrBodega">Bodega</param>
    ''' <param name="PstrTercero">Tercero</param>
    ''' <param name="PstrProducto">Producto</param>
    ''' <param name="PstrLote">Lote</param>
    ''' <param name="PdatFecha">Fecha</param>
    ''' <param name="GintCapturaTotal">parametro de la transacción si Captura el valor Total</param>
    ''' <param name="IntValorUnitarioTr">Valor unitario</param>
    ''' <param name="GBolIvaIncluido">True o False</param>
    ''' <param name="PTransaccion">Transacción</param>
    ''' <relation>Negocio</relation>
    ''' <returns>Retorna un Double</returns>
    ''' <remarks><see>
    '''    Cl_FuncionesBD
    '''    PrecioPorcentaje
    ''' </see></remarks>
    Public Shared Function ProductoVrUnitario(ByVal PstrBodega As String, ByVal PstrTercero As String, ByVal PVinculado As String, ByVal PstrProducto As String, ByVal PstrUnidad As String, ByVal PstrLote As String, ByVal PdatFecha As Date, ByVal GintCapturaTotal As Byte, ByVal IntValorUnitarioTr As Byte, ByVal GBolIvaIncluido As Boolean, ByVal PTransaccion As String) As Double
        If GintCapturaTotal = 0 Then
            Select Case IntValorUnitarioTr
                Case 0
                Case 1, 3, 6

                    If Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntManMenudeo") = False Then
                        Return Cl_FuncionesBD.GetProductoPrecio(PstrBodega, PstrTercero, PstrProducto, 0, PdatFecha, PVinculado)
                    Else
                        Return Cl_FuncionesDoc.GetProductoPrecioMenudeo(PstrBodega, PstrTercero, PVinculado, PstrProducto, PdatFecha, PstrUnidad)
                    End If



                Case 2, 4
                    Return Cl_FuncionesBD.GetInventarioCosto(PstrProducto, PstrLote, PstrBodega, PTransaccion, False)
                Case 5
                    Return PrecioPorcentaje(PstrTercero, PVinculado, PstrProducto, PstrLote, PdatFecha, PstrBodega, GBolIvaIncluido, PTransaccion)
            End Select

        End If
        Return 0
    End Function

    ''' <summary>
    ''' ???
    ''' </summary>
    ''' <param name="PstrTercero">Tercero</param>
    ''' <param name="PstrProducto">Producto</param>
    ''' <param name="PstrLote">Lote</param>
    ''' <param name="PdatFecha">Fecha</param>
    ''' <param name="PstrBodega">Bodega</param>
    ''' <param name="GBolIvaIncluido">True o False</param>
    ''' <param name="PTransaccion">Transacción</param>
    ''' <relation>Negocio</relation>
    ''' <returns>Porcentaje</returns>
    ''' <remarks><see>
    '''    Cl_VariablesGlobales
    '''    Cl_FuncionesBD.GetProductoCampoDouble
    '''    Cl_FuncionesBD.GetProductoPrecio
    '''    Cl_FuncionesBD.GetInventarioCosto
    '''    Cl_FuncionesBD.GetProductoUltimoCosto
    '''    Cl_FuncionesBD.ProductoIva
    '''    Cl_FuncionesBD.ProductoImpuesto1
    ''' </see></remarks>
    Public Shared Function PrecioPorcentaje(ByVal PstrTercero As String, ByVal PVinculado As String, ByVal PstrProducto As String, ByVal PstrLote As String, ByVal PdatFecha As Date, ByVal PstrBodega As String, ByVal GBolIvaIncluido As Boolean, ByVal PTransaccion As String) As Double
        Dim IntPorcentaje As Double
        Dim IntPrecioPorcentaje As Double

        If Cl_VariablesGlobales.IntFormaCosteo = 0 Then

            IntPorcentaje = (Cl_FuncionesBD.GetProductoCampoDouble(PstrProducto, "IntPorcentaje")) + 1
            If IntPorcentaje = 1 Then
                'Call PrecioProducto(PstrProducto, GBytManejaFechas, PdatFecha)
                Cl_FuncionesBD.GetProductoPrecio(PstrBodega, PstrTercero, PstrProducto, 0, PdatFecha, PVinculado)
            Else
                'DgrDetalle.Columns(GistrVrUnitario).Text = ValN(ProductoUltimoCosto(DgrDetalle.Columns(GistrProducto).Text)) * IntPorcentaje
                If Len(PstrBodega) > 0 Then
                    IntPrecioPorcentaje = Cl_FuncionesBD.GetInventarioCosto(PstrProducto, PstrLote, PstrBodega, PTransaccion, False) * IntPorcentaje
                Else
                    IntPrecioPorcentaje = Cl_FuncionesBD.GetProductoUltimoCosto(PstrProducto) * IntPorcentaje
                End If
                If GBolIvaIncluido Then
                    IntPrecioPorcentaje = IntPrecioPorcentaje + (IntPrecioPorcentaje * (Cl_FuncionesBD.ProductoIva(PstrProducto, PstrTercero) + Cl_FuncionesBD.ProductoImpuesto1(PstrProducto)))
                End If
            End If
        Else
            IntPorcentaje = 1 - (Cl_FuncionesBD.GetProductoCampoDouble(PstrProducto, "IntPorcentaje"))
            If IntPorcentaje = 0 Then
                'Call PrecioProducto(PstrProducto, GBytManejaFechas, PdatFecha)
                Cl_FuncionesBD.GetProductoPrecio(PstrBodega, PstrTercero, PstrProducto, 0, PdatFecha, PVinculado)
            Else
                IntPrecioPorcentaje = Cl_FuncionesBD.GetProductoUltimoCosto(PstrProducto) / IntPorcentaje
                If GBolIvaIncluido Then
                    IntPrecioPorcentaje = IntPrecioPorcentaje + (IntPrecioPorcentaje * (Cl_FuncionesBD.ProductoIva(PstrProducto, PstrTercero) + Cl_FuncionesBD.ProductoImpuesto1(PstrProducto)))
                End If
            End If
        End If
        Return IntPrecioPorcentaje
    End Function

    ''' <summary>
    ''' !!!
    ''' </summary>
    ''' <param name="PDgrDetalle"></param>
    ''' <param name="PstrTransaccion"></param>
    ''' <param name="PStrTercero"></param>
    ''' <param name="PStrBodega"></param>
    ''' <param name="GDatFecha"></param>
    ''' <param name="MBytManejaEnsamble"></param>
    ''' <param name="GBolIvaIncluido"></param>
    ''' <param name="GbytValidaDescuento"></param>
    ''' <param name="GBytMensajeMaximo"></param>
    ''' <param name="GBytMensajeMinimo"></param>
    ''' <param name="GintCapturaTotal"></param>
    ''' <param name="GIntPorDescuentoDoc"></param>
    ''' <param name="MintTipoTransaccion"></param>
    ''' <param name="MintControlExistencias"></param>
    ''' <param name="IntValorUnitarioTr"></param>
    ''' <param name="MbytIncrementaSerie"></param>
    ''' <param name="MintValidaCantidad"></param>
    ''' <param name="MintValidaCosto"></param>
    ''' <param name="GintValidaPrecio"></param>
    ''' <param name="GBytListaPreciosMinimo"></param>
    ''' <param name="FactorFactor"></param>
    ''' <param name="NoCantidadFactor"></param>
    ''' <param name="AsignaFactor"></param>
    ''' <param name="GintImpuesto1"></param>
    ''' <param name="PDecimalesDetTr"></param>
    ''' <param name="PAjuste"></param>
    ''' <param name="PBytControlFechaLote"></param>
    ''' <relation></relation>
    ''' <remarks></remarks>
    Public Shared Sub Recalcularvalores(ByRef PDgrDetalle As HgiGrid, ByVal PStrTransaccion As String, ByVal PStrTercero As String, ByVal PVinculado As String, ByVal PStrBodega As String, ByVal GDatFecha As Date, ByVal MBytManejaEnsamble As Byte, ByVal GBolIvaIncluido As Boolean, ByVal GbytValidaDescuento As Byte, ByVal GBytMensajeMaximo As Byte, ByVal GBytMensajeMinimo As Byte, ByVal GintCapturaTotal As Byte, ByVal GIntPorDescuentoDoc As Double, ByVal MintTipoTransaccion As Byte, ByVal MintControlExistencias As Byte, ByVal IntValorUnitarioTr As Byte, ByVal MbytIncrementaSerie As Byte, ByVal MintValidaCantidad As Byte, ByVal MintValidaCosto As Byte, ByVal GintValidaPrecio As Byte, ByVal GBytListaPreciosMinimo As Byte, ByVal FactorFactor As Double, ByVal NoCantidadFactor As Byte, ByVal AsignaFactor As Byte, ByVal GintImpuesto1 As Byte, PDecimalesDetTr As Byte, PAjuste As Byte, ByVal PBytControlFechaLote As Byte, PBytAsumeCantidadUno1 As Byte, Produccion As Byte, pIntBaseProd As Double, PIntCantidadProducto As Double, ByVal ValidaFactor As Byte, ByVal BolDocExentoIva As Boolean)
        Dim IntCantidad As Decimal
        Dim IntCantidadInv As Decimal
        Dim IntVrUnitario As Decimal
        Dim IntVrTotal As Decimal
        Dim IntVrSubTotal As Decimal
        Dim IntBaseAjuste As Integer = 10
        Dim VrIvaC As Decimal
        Dim IntVrCosto As Decimal
        Dim IntVrDescuento As Double
        Dim IntPorDescuentoDet As Decimal
        Dim VrImpuesto1 As Decimal
        Dim VrImpConsumo As Decimal
        'Dim ImpConsumoXVal As Byte
        Dim VrIva As Decimal
        Dim IntVrRet As Decimal
        Dim IntFactor As Decimal
        Dim IntFactorW As Decimal = 1
        'Dim IntVrCosto As Double
        Dim Producto As String = ""
        Dim Unidad As String
        Dim Lote As String
        Dim Bodega As String
        Dim Serie As String = ""
        Dim Serie1 As String = ""
        Dim Serie2 As String = ""
        Dim Serie3 As String = ""
        Dim Gratis As Boolean
        Dim IntValorBase As Decimal
        Dim TransaccionG As TblTransacciones
        Dim VrUVT As Double = 0
        Dim IntValorunitariosinIva As Double
        Dim Biencubierto As Integer
        Try
            'obtiene la información de la transacción
            Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", PStrTransaccion)

            'convierte el DataTable al objeto
            TransaccionG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

            With PDgrDetalle.GridView1

                Try
                    Producto = .GetRowCellValue(.FocusedRowHandle, "Producto")
                Catch ex As Exception
                End Try
                Lote = .GetRowCellValue(.FocusedRowHandle, "Lote")
                Bodega = .GetRowCellValue(.FocusedRowHandle, "Bodega")

                Try
                    Serie = .GetRowCellValue(.FocusedRowHandle, "Serie")
                Catch ex As Exception
                End Try
                Try
                    Serie1 = .GetRowCellValue(.FocusedRowHandle, "Serie1")
                Catch ex As Exception
                End Try

                Try
                    Serie2 = .GetRowCellValue(.FocusedRowHandle, "Serie2")
                Catch ex As Exception
                End Try

                Try
                    Serie3 = .GetRowCellValue(.FocusedRowHandle, "Serie3")
                Catch ex As Exception
                End Try

                Try
                    IntCantidad = CDbl(.GetRowCellValue(.FocusedRowHandle, "Cantidad"))
                Catch ex As Exception
                    IntCantidad = 0
                End Try
                Try
                    IntCantidadInv = CDbl(.GetRowCellValue(.FocusedRowHandle, "CantidadInv"))
                Catch ex As Exception
                    IntCantidadInv = IntCantidad
                End Try
                Try
                    IntFactor = CDbl(.GetRowCellValue(.FocusedRowHandle, "Factor"))
                Catch ex As Exception
                    IntFactor = 1
                End Try

                Try
                    IntVrUnitario = .GetRowCellValue(.FocusedRowHandle, "VrUnitario")
                Catch ex As Exception
                    IntVrUnitario = 0
                End Try

                Try
                    IntVrTotal = .GetRowCellValue(.FocusedRowHandle, "VrTotal")
                Catch ex As Exception
                    IntVrTotal = 0
                End Try
                Try
                    VrImpuesto1 = .GetRowCellValue(.FocusedRowHandle, "VrImpuesto1")
                Catch ex As Exception
                    VrImpuesto1 = 0
                End Try

                Try
                    IntVrCosto = .GetRowCellValue(.FocusedRowHandle, "VrCosto")
                Catch ex As Exception
                    IntVrCosto = 0
                End Try

                Try
                    IntVrDescuento = .GetRowCellValue(.FocusedRowHandle, "VrDes")
                Catch ex As Exception
                    IntVrDescuento = 0
                End Try

                Try
                    IntPorDescuentoDet = .GetRowCellValue(.FocusedRowHandle, "PDes")
                    'se redondea a 8 decimales que es los que semanejan en el envio a la DIAN
                    IntPorDescuentoDet = Decimal.Round(IntPorDescuentoDet, 8, MidpointRounding.AwayFromZero)
                Catch ex As Exception
                    IntPorDescuentoDet = 0
                End Try


                Try
                    Unidad = .GetRowCellValue(.FocusedRowHandle, "Unidad")
                Catch ex As Exception
                    Unidad = Cl_FuncionesBD.GetProductoCampoString(Producto, "strUnidad")
                End Try

                Try
                    Gratis = .GetRowCellValue(.FocusedRowHandle, "Gratis")
                Catch ex As Exception
                    Gratis = 0
                End Try

                Try
                    IntValorBase = .GetRowCellValue(.FocusedRowHandle, "IntVlrBaseImpto")
                Catch ex As Exception
                    IntValorBase = 0
                End Try


                If Gratis Then
                    .Columns("PDes").OptionsColumn.AllowFocus = False
                    IntPorDescuentoDet = 0
                    .Columns("VrDes").OptionsColumn.AllowFocus = False
                    IntVrDescuento = 0
                End If



            End With


            If TransaccionG.IntCalculoFactor = 1 Then
                IntFactor = Serie * Serie1 * Serie2 * Serie3
            End If

            If Produccion = 1 Then
                NoCantidadFactor = TransaccionG.IntNoCantidadFactor
                If NoCantidadFactor = 1 Then
                    'Valida si se encuentra en la pestaña de producción
                    'y si los valores de base y cantidad traen valores.
                    If pIntBaseProd > 0 And PIntCantidadProducto > 0 Then
                        IntFactor = (IntCantidad / pIntBaseProd / PIntCantidadProducto) * 100
                    Else
                        IntFactor = 0
                    End If

                Else
                    IntCantidad = (IntFactor / 100) * pIntBaseProd * PIntCantidadProducto
                End If

            End If
            Try
                'IntCantidad = CDbl(Serie1) - CDbl(Serie)
            Catch ex As Exception

            End Try

            If Cl_FuncionesDoc.ValidaDescuentoMaximo(GbytValidaDescuento, IntPorDescuentoDet, PStrTercero, Producto, Lote, PStrTransaccion) = False Then
                'ojo Prueba
                'ValidaCampos(PDgrDetalle, PTransaccion, GStrTercero, GStrBodega, GDatFecha, "PDes", 0, "", IntPorDescuento, True, False, True, MBytManejaEnsamble, GBolIvaIncluido, GbytValidaDescuento, GBytMensajeMaximo, GBytMensajeMinimo, GintCapturaTotal, GIntPorDescuento, GintDescuentoCompuesto, MintTipoTransaccion, MintControlExistencias, IntValorUnitarioTr, MbytIncrementaSerie, MintValidaCantidad, MintValidaCosto, GintValidaPrecio, GBytListaPreciosMinimo, AsignaFactor, PBytControlFechaLote, PBytAsumeCantidadUno)
                StrMensajeDescuento = "El descuento para el producto: " & Producto & " supero el Descuento Máximo permitido."
                IntPorDescuentoDet = Cl_FuncionesDoc.DescuentoMaximo(PStrTercero, Producto)
            Else
                StrMensajeDescuento = ""

            End If

            If GintCapturaTotal = 1 Then
                Try
                    If IntCantidad <> 0 Then
                        IntVrUnitario = IntVrTotal / IntCantidad
                    Else
                        IntVrUnitario = 0
                    End If



                Catch ex As Exception
                    IntVrUnitario = 0
                End Try
            Else

                If NoCantidadFactor = 1 Then
                    IntFactorW = 1
                Else
                    IntFactorW = IntFactor
                End If


            End If





            Dim Restaporcentaje As Double
            Dim RestaValor As Double




            Restaporcentaje = 0
            RestaValor = 0

            If GintImpuesto1 = 1 Then

                VrImpConsumo = Cl_FuncionesBD.GetProductoCampoDouble(Producto, "IntImpConsumo") * IntCantidad

            Else
                VrImpConsumo = 0

            End If


            CalculaValorTotalDetalle(GBolIvaIncluido, PStrTransaccion, PStrTercero, Producto, Restaporcentaje, VrImpConsumo, RestaValor, FactorFactor, IntCantidadInv, IntCantidad, IntVrUnitario, IntVrTotal, IntFactorW, IntFactor, Unidad, ValidaFactor, PDecimalesDetTr)


            'se valida si la cantidad es cero antes de calcular el descuento.
            If IntCantidad <> 0 Then
                IntVrDescuento = GetVrDescuento((IntVrTotal / IntCantidad), IntCantidad, PStrTercero, PVinculado, Producto, PStrTransaccion, GIntPorDescuentoDoc, IntPorDescuentoDet)
            Else
                IntVrDescuento = 0
            End If

            IntVrDescuento = Decimal.Round(IntVrDescuento, PDecimalesDetTr, MidpointRounding.AwayFromZero)
            IntVrRet = Cl_FuncionesBD.RetencionProducto(Producto, PStrTercero) * (IntVrTotal - IntVrDescuento)

            'proceso para el manejo de iva excento
            If BolDocExentoIva Then
                If IntCantidad > 3 Then
                    VrIva = calcularValorIva(TransaccionG, PStrTercero, Producto, (IntVrTotal - IntVrDescuento))
                    Biencubierto = 0
                Else

                    VrUVT = Cl_FuncionesBD.GetLineaValorTotalUVTs(Cl_FuncionesBD.GetProductoCampoString(Producto, "StrLinea"))
                    'Se valida si los uvt son cero es por que no debe hacer validacion de la norma de exepcion de IVA
                    If VrUVT = 0 Then
                        VrIva = calcularValorIva(TransaccionG, PStrTercero, Producto, (IntVrTotal - IntVrDescuento))
                        Biencubierto = 0
                    Else
                        'se valida si la transaccion tiene l parametro de valida factor para que la cantidad sea el factor y sobre este se hagan los calculos
                        If ValidaFactor = 1 Then
                            If IntFactor <> 0 Then
                                IntValorunitariosinIva = IntVrTotal / IntFactor
                            Else
                                If IntCantidad <> 0 Then
                                    IntValorunitariosinIva = IntVrTotal / IntCantidad
                                End If
                            End If
                        Else
                            If IntCantidad <> 0 Then
                                IntValorunitariosinIva = IntVrTotal / IntCantidad
                            End If

                        End If
                        'se validan las uvts  superan el toper
                        If VrUVT < IntValorunitariosinIva Then
                            VrIva = calcularValorIva(TransaccionG, PStrTercero, Producto, (IntVrTotal - IntVrDescuento))
                            Biencubierto = 0
                        Else
                            VrIva = 0
                            'se actualzia el valor de intbiencubieto en 1
                            Biencubierto = 1
                        End If
                    End If

                End If
            Else

                VrIva = calcularValorIva(TransaccionG, PStrTercero, Producto, (IntVrTotal - IntVrDescuento))
                PDgrDetalle.GridView1.SetRowCellValue(PDgrDetalle.GridView1.FocusedRowHandle, "IntBienCubierto", 0)
            End If



            ' ojo se quita por caso 228500
            ' Validar con posible error en mercatodo
            'If GBolIvaIncluido Then
            '    If IntVrDescuento = 0 Then
            '        If Restaporcentaje = Cl_FuncionesBD.ProductoIva(Producto) Then
            '            '    VrIva = (IntVrUnitario * IntCantidad1) - (IntVrTotal - IntVrDescuento)
            '            VrIva = (IntVrUnitario * IntCantidad1) - (IntVrTotal - IntVrDescuento)

            '        End If

            '    End If

            'End If
            ''VrIva = Math.Round(VrIva, PDecimalesDetTr )
            VrIva = Decimal.Round(VrIva, PDecimalesDetTr, MidpointRounding.AwayFromZero)

            If GintImpuesto1 = 1 Then
                If VrImpConsumo = 0 Then
                    VrImpuesto1 = Cl_FuncionesBD.ProductoImpuesto1(Producto) * (IntVrTotal - IntVrDescuento)
                Else
                    VrImpuesto1 = VrImpConsumo
                End If
            Else
                VrImpuesto1 = 0
            End If





            VrImpuesto1 = Decimal.Round(VrImpuesto1, PDecimalesDetTr, MidpointRounding.AwayFromZero)

            'Se valida que la grid tenga columnas
            If PDgrDetalle.GridView1.Columns.Count > 0 Then
                ' se quita el calculo del costo
                If PDgrDetalle.GridView1.Columns("VrCosto").Visible Then
                    If Cl_VariablesGlobales.IntKardexAutomatico = 1 Then

                        If TransaccionG.IntTipoCosteo = 3 Then
                            If IntVrCosto = 0 Then
                                IntVrCosto = Cl_FuncionesBD.GetInventarioCosto(Producto, Lote, Bodega, PStrTransaccion, False) * IntCantidad
                            End If
                        Else
                            IntVrCosto = Cl_FuncionesBD.GetInventarioCosto(Producto, Lote, Bodega, PStrTransaccion, False) * IntCantidad
                        End If
                        IntVrCosto = Decimal.Round(IntVrCosto, PDecimalesDetTr, MidpointRounding.AwayFromZero)
                        'If TransaccionG.IntFactura <> 1 And Gratis Then
                        '    IntVrCosto = 0
                        'End If
                    End If
                    End If
            End If




            IntVrTotal = Decimal.Round(IntVrTotal, PDecimalesDetTr, MidpointRounding.AwayFromZero)

            If PAjuste = 1 And VrIva > 0 Then
                If TransaccionG.IntTipoDocumentoElectronico = 0 Then
                    IntBaseAjuste = 10
                    IntVrSubTotal = IntVrTotal - IntVrDescuento + VrIva
                    VrIvaC = IntVrSubTotal Mod IntBaseAjuste
                    If IntVrSubTotal / IntBaseAjuste <> Int(IntVrSubTotal / IntBaseAjuste) Then
                        VrIva = (Decimal.Round(IntVrSubTotal / IntBaseAjuste, PDecimalesDetTr, MidpointRounding.AwayFromZero) * IntBaseAjuste) - (IntVrTotal - IntVrDescuento)
                    End If
                End If
            End If


            IntValorBase = Decimal.Round(IntVrTotal, PDecimalesDetTr, MidpointRounding.AwayFromZero) - Decimal.Round(IntVrDescuento, PDecimalesDetTr, MidpointRounding.AwayFromZero) + 0.00D

            'Proceso para el producto que es gratis y no debe sumar a los totales
            If TransaccionG.IntGratis > 0 And Gratis Then
                IntVrTotal = Decimal.Round(0, PDecimalesDetTr, MidpointRounding.AwayFromZero) + 0.00D
            End If


            With PDgrDetalle.GridView1

                .SetRowCellValue(.FocusedRowHandle, "Cantidad", IntCantidad)
                .SetRowCellValue(.FocusedRowHandle, "CantidadInv", IntCantidadInv)
                .SetRowCellValue(.FocusedRowHandle, "VrUnitario", IntVrUnitario)
                .SetRowCellValue(.FocusedRowHandle, "VrTotal", IntVrTotal)
                .SetRowCellValue(.FocusedRowHandle, "VrIva", VrIva)
                .SetRowCellValue(.FocusedRowHandle, "VrImpuesto1", VrImpuesto1)
                .SetRowCellValue(.FocusedRowHandle, "Factor", IntFactor)
                .SetRowCellValue(.FocusedRowHandle, "VrCosto", IntVrCosto)
                'PDgrDetalle.SetVrDefectoGrid("VrCosto", IntVrCosto, False, True)
                IntVrRet = Decimal.Round(IntVrRet, PDecimalesDetTr, MidpointRounding.AwayFromZero)
                .SetRowCellValue(.FocusedRowHandle, "PDes", IntPorDescuentoDet)
                .SetRowCellValue(.FocusedRowHandle, "VrDes", IntVrDescuento)
                .SetRowCellValue(.FocusedRowHandle, "ReteFte", IntVrRet)
                .SetRowCellValue(.FocusedRowHandle, "VrBaseImpto", IntValorBase)
                .SetRowCellValue(.FocusedRowHandle, "BienCubierto", Biencubierto)

            End With

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub

    Public Shared Function calcularValorIva(ByVal PStrTransaccion As TblTransacciones, ByVal PStrTercero As String, PstrProducto As String, ByVal IntValor As Double) As Double
        Dim VrIva As Double
        Try
            If Cl_FuncionesBD.GetTransaccionIva(PStrTransaccion.IntIdTransaccion, PStrTercero) = 1 Then
                VrIva = Cl_FuncionesBD.ProductoIva(PstrProducto, PStrTercero) * (IntValor)
                If VrIva > 0 Then
                    If Cl_FuncionesBD.GetProductoCampoByte(PstrProducto, "IntIvaMonofasico") = 1 Then
                        If PStrTransaccion.IntIvaMonofasico = 0 Then
                            VrIva = 0
                        End If
                    End If

                End If
            Else
                VrIva = 0
            End If
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
        Return VrIva
    End Function

    Public Shared Function GetVrDescuento(ByVal PValorUnitario As Double, ByVal PCantidad As Double, ByVal PstrTercero As String, ByVal PVinculado As String, PstrProducto As String, ByVal PStrTransaccion As String, PPorDescuentoDoc As Double, PPorDescuentoDet As Double) As Double
        Dim Base As Double
        Dim DescuentoTotal As Double
        Dim AplicacionDes As Byte
        Dim ValDescuento() As Double
        AplicacionDes = Cl_FuncionesBD.GetTransaccionCampoByte(PStrTransaccion, "IntDescuentoAplicacion")
        Try
            DescuentoTotal = ((PValorUnitario * PCantidad) * PPorDescuentoDet)
            If AplicacionDes = 3 Then
                DescuentoTotal = 0
                Dim PorDescuento(0) As Double
                Try

                    PorDescuento = Cl_FuncionesBD.HallaPorcentajeDescuentoAplicar(PstrTercero, PVinculado, PstrProducto, PStrTransaccion, PPorDescuentoDoc, PPorDescuentoDet)
                    ReDim ValDescuento(PorDescuento.Length)
                    Dim j As Integer
                    Base = PValorUnitario * PCantidad
                    For j = 0 To PorDescuento.Length - 1


                        ValDescuento(j) = Convert.ToDouble(Base * PorDescuento(j))
                        Base = Base - ValDescuento(j)
                        DescuentoTotal = DescuentoTotal + ValDescuento(j)



                    Next



                Catch ex As Exception

                End Try

            End If


            Return DescuentoTotal
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
        Return DescuentoTotal
    End Function

    ''' <summary>
    ''' !!!
    ''' </summary>
    ''' <param name="PDgrDetalle"></param>
    ''' <param name="PDescuento"></param>
    ''' <relation></relation>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function SetVrDescuento(ByRef PDgrDetalle As HgiGrid, ByVal PDescuento As Double) As Double

        Try
            With PDgrDetalle.GridView1
                .SetRowCellValue(.FocusedRowHandle, "VrDes", PDescuento)
            End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
        Return PDescuento
    End Function

    ''' <summary>
    ''' Realiza la validacion de campos en la grid del documento.
    ''' </summary>
    ''' <param name="PDgrDetalle"></param>
    ''' <param name="PTransaccion"></param>
    ''' <param name="PDocumento"></param>
    ''' <param name="GStrTercero"></param>
    ''' <param name="PVinculado"></param>
    ''' <param name="GStrBodega"></param>
    ''' <param name="GDatFecha"></param>
    ''' <param name="PstrCampo"></param>
    ''' <param name="Respuesta"></param>
    ''' <param name="PMensaje"></param>
    ''' <param name="PValor"></param>
    ''' <param name="PactivarError"></param>
    ''' <param name="PValid"></param>
    ''' <param name="PCantidadCero"></param>
    ''' <param name="GIntPorDescuentoDoc"></param>
    ''' <param name="PTransaccionG"></param>
    ''' <returns></returns>
    Public Shared Function ValidaCampos(ByRef PDgrDetalle As HgiGrid, ByVal PTransaccion As String, ByVal PDocumento As Integer, ByVal GStrTercero As String, ByVal PVinculado As String, ByVal GStrBodega As String, ByVal GDatFecha As Date, ByRef PstrCampo As String, ByRef Respuesta As Byte, ByRef PMensaje As String, ByRef PValor As String, ByVal PactivarError As Boolean, ByVal PValid As Boolean, ByVal PCantidadCero As Boolean, ByVal GIntPorDescuentoDoc As Double, ByVal PTransaccionG As TblTransacciones, ByRef PDocumentog As TblDocumentos)
        Dim Producto As String = ""
        Dim PUnidad As String = ""
        Dim PBodega As String
        Dim PLote As String = ""
        Dim PTalla As String = ""
        Dim PColor As String = ""
        Dim Valida As Boolean
        Dim VrUnitario As Double
        Dim PArchivo As String = ""
        Dim PDocRefD As String = ""
        Dim PIntDocumentoPedido As Integer = 0
        Dim StrCondicion As String = ""
        'If PBytAsumeCantidadUno = 1 Then
        '    PCantidadCero = False

        'End If



        Valida = False
        'PValid = True
        Try



            With PDgrDetalle.GridView1
                Try
                    Producto = .GetRowCellValue(.FocusedRowHandle, "Producto")
                Catch ex As Exception

                End Try
                Try
                    PUnidad = .GetRowCellValue(.FocusedRowHandle, "Unidad")
                Catch ex As Exception
                    PUnidad = "0"
                End Try
                Try
                    PBodega = .GetRowCellValue(.FocusedRowHandle, "Bodega")
                Catch ex As Exception
                    PBodega = GStrBodega
                End Try


                Try
                    PLote = .GetRowCellValue(.FocusedRowHandle, "Lote")
                Catch ex As Exception
                    PLote = "0"
                End Try

                Try
                    PTalla = .GetRowCellValue(.FocusedRowHandle, "Talla")
                Catch ex As Exception
                    PTalla = "0"
                End Try

                Try
                    PColor = .GetRowCellValue(.FocusedRowHandle, "Color")
                Catch ex As Exception
                    PColor = "0"
                End Try
                Try
                    PDocRefD = PDocumentog.IntPedido
                Catch ex As Exception
                    PDocRefD = 0
                End Try

            End With


            Select Case LCase(PstrCampo)
                Case "archivo"
                    If File.Exists(PValor) Then
                    Else
                        Respuesta = 2
                        PMensaje = " Archivo no válido "
                    End If

                Case "producto"
                    With PDgrDetalle.GridView1
                        If PValid Then
                            'forma.DgrDetalle.SetVrDefectoGrid("Cantidad", 0, True, True)
                            Respuesta = 0
                            If PValor.Length > 0 Then
                                Producto = PValor
                            Else
                                PValor = Producto
                            End If
                            If PValor.Length = 0 Then
                                PValor = PValor
                            End If
                            'If Producto = PProductoAnt Then
                            'PValid = False
                            'End If
                            'PValid = True
                            'se crea la condicion para la consultas de campos en el detalle del documento
                            StrCondicion = " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                            StrCondicion += " And IntTransaccion = '" & PTransaccionG.IntTransaccionPedido & "'" & vbCrLf
                            StrCondicion += " AND IntDocumento = " & PDocRefD & vbCrLf
                            StrCondicion += " AND StrProducto = '" & Producto & "'" & vbCrLf
                            'se valida si maneja pedidos por lote
                            If Cl_VariablesGlobales.PedidoXLote Then
                                StrCondicion += " AND Strlote = '" & PLote & "'" & vbCrLf
                            End If
                            'se valida si maneja pedidos por talla
                            If Cl_VariablesGlobales.PedidoXTalla Then
                                StrCondicion += " AND StrTalla = '" & PTalla & "'" & vbCrLf
                            End If
                            'se valida si maneja pedidos por color
                            If Cl_VariablesGlobales.PedidoXColor Then
                                StrCondicion += " AND Strcolor= '" & PColor & "'" & vbCrLf
                            End If


                            If PValid Then
                                If Cl_FuncionesBD.GetProductoLineaTercero(Producto, GStrTercero) Then
                                    Respuesta = 2
                                    PMensaje = "Producto no permitido para este tercero"

                                End If

                                If Cl_FuncionesBD.GetProductoCampoByte(Producto, "IntVigente") <> 1 Then
                                    Respuesta = 2
                                    PMensaje = " Producto Inactivo"
                                End If
                                If Cl_FuncionesBD.GetProductoValida(Producto) = False Then
                                    Respuesta = 2
                                    PMensaje = " Producto No Existe"
                                End If
                                If Producto = "0" Then
                                    If Cl_VariablesGlobales.BytPermiteDatoCeroDoc = 0 Then
                                        Respuesta = 2
                                        PMensaje = " Producto No Existe"
                                    End If
                                End If
                                If Cl_VariablesGlobales.DocControlUbicacion = True Then
                                    If Cl_FuncionesBD.GetUbicacionCampoInteger(Cl_FuncionesBD.GetMaxMinCampoString(Producto, PBodega, "StrUbicacion"), "IntEstado") = 0 Then
                                        Respuesta = 2
                                        PMensaje = "Ubicación Inactiva"
                                    End If
                                End If
                                If .Columns("VrUnitario").OptionsColumn.AllowFocus = False Then
                                    If PUnidad = "0" Then
                                        PUnidad = Cl_FuncionesBD.GetProductoCampoString(Producto, "strUnidad")
                                    End If
                                    'se valida si la transaccion maneja pedido y el documento del pedido es difernte de cero para trear el valor unitario del item segun el pedido
                                    If PTransaccionG.IntPedido And PDocRefD <> 0 Then
                                        VrUnitario = Cl_FuncionesBD.GetCampoTablaDouble("TblDetalleDocumentos", "IntvalorUnitario", StrCondicion)
                                        'se valida si el valor unitario es cero para conultar el valor unitario
                                        If VrUnitario = 0 Then
                                            VrUnitario = Cl_FuncionesDoc.ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, "0", GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)
                                        End If
                                    Else
                                        VrUnitario = Cl_FuncionesDoc.ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, "0", GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)

                                    End If

                                    Cl_FuncionesDoc.ValidaVrUnitario(Producto, PBodega, PLote, PTransaccion, GStrTercero, PVinculado, GDatFecha, VrUnitario, PTransaccionG.IntValidaCosto, PTransaccionG.IntValidaPrecio1, PTransaccionG.IntListaPreciosMinimo, Respuesta, PMensaje, PTransaccionG.IntIvaIncluido)
                                End If
                                'Valida el mensaje de error del Costo si la respuesta es 0=no controla ó 1=Alerta
                                If Respuesta <= 1 Then
                                    If Cl_VariablesGlobales.CodProducto <> "0" Then
                                        Dim Codigo As String = Cl_FuncionesBD.GetLoteCampoEAN(Cl_VariablesGlobales.CodProducto, "StrLote")
                                        If Len(Codigo) > 0 Then
                                            PLote = Codigo
                                        Else
                                            Codigo = Cl_FuncionesBD.GetLoteCampoSKU(Cl_VariablesGlobales.CodProducto, "StrLote")
                                            If Len(Codigo) > 0 Then
                                                PLote = Codigo
                                            End If
                                        End If
                                        Codigo = Cl_FuncionesBD.GetLoteCampoEAN(Cl_VariablesGlobales.CodProducto, "StrTalla")
                                        If Len(Codigo) > 0 Then
                                            PTalla = Codigo
                                        Else
                                            Codigo = Cl_FuncionesBD.GetLoteCampoSKU(Cl_VariablesGlobales.CodProducto, "StrTalla")
                                            If Len(Codigo) > 0 Then
                                                PTalla = Codigo
                                            End If
                                        End If
                                        Codigo = Cl_FuncionesBD.GetLoteCampoEAN(Cl_VariablesGlobales.CodProducto, "StrColor")
                                        If Len(Codigo) > 0 Then
                                            PColor = Codigo
                                        Else
                                            Codigo = Cl_FuncionesBD.GetLoteCampoSKU(Cl_VariablesGlobales.CodProducto, "StrColor")
                                            If Len(Codigo) > 0 Then
                                                PColor = Codigo
                                            End If
                                        End If
                                        .SetRowCellValue(.FocusedRowHandle, "Lote", PLote)
                                        .SetRowCellValue(.FocusedRowHandle, "Talla", PTalla)
                                        .SetRowCellValue(.FocusedRowHandle, "Color", PColor)
                                    End If
                                    .SetRowCellValue(.FocusedRowHandle, "Producto", Producto)
                                    .SetRowCellValue(.FocusedRowHandle, "Descripcion", Cl_FuncionesBD.GetProductoCampoString(Producto, "strDescripcion"))

                                    .SetRowCellValue(.FocusedRowHandle, "DocRefD", PDocRefD)
                                    Select Case PTransaccionG.IntAsignaFactor
                                        Case 0
                                        Case 1
                                            If PDgrDetalle.GridView1.Columns("Factor").Visible Then
                                                Try
                                                    PDgrDetalle.SetVrDefectoGrid("Factor", Cl_FuncionesBD.GetProductoParametro(Producto, 3), True, True, False)
                                                Catch ex As Exception
                                                    PDgrDetalle.SetVrDefectoGrid("Factor", 1, True, True, False)
                                                End Try
                                            End If

                                    End Select
                                    PUnidad = Cl_FuncionesBD.GetProductoCampoString(Producto, "strUnidad")
                                    PDgrDetalle.SetVrDefectoGrid("Unidad", PUnidad, True, True, False)
                                    If PTransaccionG.IntIncrementaSerie = 1 Then
                                        PDgrDetalle.SetVrDefectoGrid("Serie", .RowCount, False, True, False)
                                    End If
                                    If PCantidadCero Then
                                        If PDgrDetalle.GridView1.IsNewItemRow(PDgrDetalle.GridView1.FocusedRowHandle) Then
                                            PDgrDetalle.SetVrDefectoGrid("Cantidad", 0, True, True, False)
                                        End If
                                    End If
                                    If .Columns("VrUnitario").OptionsColumn.AllowFocus = False Then
                                        If Cl_FuncionesBD.GetProductoCampoByte(Producto, "IntActualizaPrecio") = 1 Then
                                            .Columns("VrUnitario").OptionsColumn.AllowFocus = True
                                        End If
                                    End If
                                    'se valida si la transaccion maneja pedido y el documento del pedido es difernte de cero para trear el valor unitario del item segun el pedido
                                    If PTransaccionG.IntPedido And PDocRefD <> 0 Then
                                        VrUnitario = Cl_FuncionesBD.GetCampoTablaDouble("TblDetalleDocumentos", "IntvalorUnitario", StrCondicion)
                                        'se valida si el valor unitario es cero para conultar el valor unitario
                                        If VrUnitario = 0 Then
                                            VrUnitario = Cl_FuncionesDoc.ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, "0", GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)
                                        End If
                                    Else
                                        VrUnitario = ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, PLote, GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)
                                    End If

                                    'Cl_FuncionesDoc.ValidaVrUnitario(Producto, PBodega, PLote, PTransaccion, GStrTercero, GDatFecha, VrUnitario, MintValidaCosto, GintValidaPrecio, GBytListaPreciosMinimo, Respuesta, PMensaje, GBolIvaIncluido)
                                    'If Respuesta <> 2 Then
                                    PDgrDetalle.SetVrDefectoGrid("VrUnitario", VrUnitario, True, True, False)
                                    'End If
                                    Dim Des As Double
                                    'Try
                                    '    Dim Login As New AutenticacionDto
                                    '    With Login

                                    '        .IdAplicativo = Cl_VariablesGlobales.IdAplicativo
                                    '        .IdEdicionFuncion = Cl_VariablesGlobales.IdEdicion
                                    '        .CodigoCompania = Cl_VariablesGlobales.Compania
                                    '        .CodigoEmpresa = Cl_VariablesGlobales.EmpresaActual
                                    '        .Usuario = Cl_VariablesGlobales.Usuario.Usuario
                                    '        .Clave = Cl_VariablesGlobales.UsuarioPwd
                                    '    End With
                                    '    Dim desc1 As New HGInetLibreriaLogicaNegocio.Comunes.LdnDocumentos(Login)
                                    '    Des = desc1.GetPorcentajeDescuentoAplicar(GStrTercero, Producto, PTransaccion, GIntPorDescuentoDoc)
                                    'Catch ex As Exception

                                    'End Try
                                    'se valida si la transaccion maneja pedido y el documento del pedido es difernte de cero para trear el valor del descuento del item segun el pedido
                                    If PTransaccionG.IntPedido And PDocRefD <> 0 Then
                                        'se valida si el producto esta en el documento de pedido.
                                        If Cl_FuncionesBD.GetDetalledocumentosRegistros(PTransaccionG.IntTransaccionPedido, PDocRefD, "And Strproducto = '" & Producto & "'") > 0 Then
                                            Des = Cl_FuncionesBD.GetCampoTablaDouble("TblDetalleDocumentos", "IntPorDescuento", StrCondicion)
                                        Else
                                            Des = Cl_FuncionesBD.GetPorcentajeDescuentoAplicar(GStrTercero, PVinculado, Producto, PTransaccion, GIntPorDescuentoDoc, 0)
                                        End If

                                    Else
                                        Des = Cl_FuncionesBD.GetPorcentajeDescuentoAplicar(GStrTercero, PVinculado, Producto, PTransaccion, GIntPorDescuentoDoc, 0)
                                    End If

                                    If Des >= 0 Then
                                        PDgrDetalle.SetVrDefectoGrid("PDes", Des, True, True, False)
                                    End If
                                    If PCantidadCero Then
                                        PDgrDetalle.SetVrDefectoGrid("Cantidad", 0, False, True, False)
                                    End If
                                End If
                            End If
                        End If
                        'se valida para actualizar los datos de la referencia 1 y 2
                        If PTransaccionG.IntReferenciaDatosLote Then
                            'Validación de la lista de chequeo
                            If PTransaccionG.IntManLista Then
                                ActualizaReferenciaDocumento(PTransaccion, PDocumento, Producto, "0", PDocumentog)
                            End If

                        End If
                    End With
                Case "bodegax"

                    With PDgrDetalle.GridView1




                        If Respuesta = 0 Then

                            'se valida si la transaccion maneja pedido y el documento del pedido es difernte de cero para trear el valor unitario del item segun el pedido
                            If PTransaccionG.IntPedido And PDocRefD <> 0 Then
                                VrUnitario = Cl_FuncionesBD.GetCampoTablaDouble("TblDetalleDocumentos", "IntvalorUnitario", StrCondicion)
                                'se valida si el valor unitario es cero para conultar nuevamente.
                                If VrUnitario = 0 Then
                                    VrUnitario = Cl_FuncionesDoc.ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, "0", GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)
                                End If
                            Else
                                VrUnitario = Cl_FuncionesDoc.ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, "0", GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)
                            End If

                            Cl_FuncionesDoc.ValidaVrUnitario(Producto, PBodega, PLote, PTransaccion, GStrTercero, PVinculado, GDatFecha, VrUnitario, PTransaccionG.IntValidaCosto, PTransaccionG.IntValidaPrecio1, PTransaccionG.IntListaPreciosMinimo, Respuesta, PMensaje, PTransaccionG.IntIvaIncluido)
                            If Respuesta <> 2 Then
                                PDgrDetalle.SetVrDefectoGrid("VrUnitario", VrUnitario, True, True, False)
                            End If






                        End If

                    End With

                Case "bodega"
                    VrUnitario = Cl_FuncionesDoc.ProductoVrUnitario(PValor, GStrTercero, PVinculado, Producto, PUnidad, PLote, GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)

                    PDgrDetalle.SetVrDefectoGrid("VrUnitario", VrUnitario, True, True, False)

                Case "detalle"
                    If PValor.Contains("'") Then
                        Respuesta = 2
                        PMensaje = " No se permite la comilla simple."
                    End If
                    If PValor.Contains(ChrW(31)) Then
                        Respuesta = 2
                        PMensaje = " No se permite caracter especial."
                    End If

                Case "lote"

                    If Cl_FuncionesBD.GetLoteCampoString(PValor, Producto, "StrLote") = "" Then
                        If MsgBox("Lote No Existe, desea Crearlo ? ", vbYesNo + vbDefaultButton2) = vbYes Then
                            Dim Lote As New FrmCreacionLote(Producto, PValor, GDatFecha)
                            Lote.ShowDialog()

                            If Lote.Cancelar Then
                                Respuesta = 2
                                PMensaje = " Lote No Existe"
                            ElseIf Lote.Grabar Then
                                Respuesta = 0
                            End If

                        Else
                            Respuesta = 2
                            PMensaje = " Lote No Existe"
                        End If


                    End If
                    If PTransaccionG.IntControlFechaLote = 1 Then
                        If Cl_FuncionesBD.GetLoteCampoFecha(PValor, Producto, "DatVencimiento") < GDatFecha Then
                            Respuesta = 2
                            PMensaje = " Lote Vencido"
                        End If
                    End If



                    If Len(PValor) = 0 Then
                        'Respuesta = 2
                        'PstrMensaje = " Producto Invalido"
                    End If

                    If PTransaccionG.IntAsignaFactor = 2 Then
                        If PDgrDetalle.GridView1.Columns("Factor").Visible Then
                            Try
                                PDgrDetalle.SetVrDefectoGrid("Factor", Cl_FuncionesBD.GetLoteCampoDouble(PValor, Producto, "IntFactor"), True, True, False)
                            Catch ex As Exception
                                PDgrDetalle.SetVrDefectoGrid("Factor", 1, True, True, False)
                            End Try
                        End If
                    End If
                    'se valida si la transaccion maneja pedido y el documento del pedido es difernte de cero para trear el valor unitario del item segun el pedido
                    If PTransaccionG.IntPedido And PDocRefD <> 0 Then
                        'Se valida que si tenga condicion para que retorne el vl unit correcto
                        If String.IsNullOrEmpty(StrCondicion) Then
                            StrCondicion = " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                            StrCondicion += " AND IntTransaccion = '" & PTransaccionG.IntTransaccionPedido & "'" & vbCrLf
                            StrCondicion += " AND IntDocumento = " & PDocRefD & vbCrLf
                            StrCondicion += " AND StrProducto = '" & Producto & "'" & vbCrLf
                            'se valida si maneja pedidos por lote
                            If Cl_VariablesGlobales.PedidoXLote Then
                                StrCondicion += " AND Strlote = '" & PLote & "'" & vbCrLf
                            End If
                        End If
                        VrUnitario = Cl_FuncionesBD.GetCampoTablaDouble("TblDetalleDocumentos", "IntvalorUnitario", StrCondicion)
                        'se valida si el valor unitario es cero para conultar nuevamente.
                        If VrUnitario = 0 Then
                            VrUnitario = Cl_FuncionesDoc.ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, PValor, GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)
                        End If
                    Else
                        VrUnitario = Cl_FuncionesDoc.ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, PValor, GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)
                    End If


                    PDgrDetalle.SetVrDefectoGrid("VrUnitario", VrUnitario, False, True, False)
                    ValidaVrUnitario(Producto, PBodega, PValor, PTransaccion, GStrTercero, PVinculado, GDatFecha, VrUnitario, PTransaccionG.IntValidaCosto, PTransaccionG.IntValidaPrecio1, PTransaccionG.IntListaPreciosMinimo, Respuesta, PMensaje, PTransaccionG.IntIvaIncluido)
                    'se valida para actualizar los datos de la referencia 1 y 2
                    If PTransaccionG.IntReferenciaDatosLote Then
                        'Validación de la lista de chequeo
                        If PTransaccionG.IntManLista Then
                            ActualizaReferenciaDocumento(PTransaccion, PDocumento, Producto, PValor, PDocumentog)
                        End If

                    End If

                Case "serie"
                    If Len(StrValidaSerie) > 0 Then
                        Dim Valores() As String = StrValidaSerie.Split(",")
                        If Cl_FuncionesTexto.ValidaTextoEnArray(PValor, Valores) = False Then
                            Respuesta = 2
                            PMensaje = "Dato No Válido"
                        End If
                    End If
                Case "serie1"
                    If Len(StrValidaSerie1) > 0 Then
                        Dim Valores() As String = StrValidaSerie1.Split(",")
                        If Cl_FuncionesTexto.ValidaTextoEnArray(PValor, Valores) = False Then
                            Respuesta = 2
                            PMensaje = "Dato No Válido"
                        End If
                    End If
                Case "serie2"
                    If Len(StrValidaSerie2) > 0 Then
                        Dim Valores() As String = StrValidaSerie2.Split(",")
                        If Cl_FuncionesTexto.ValidaTextoEnArray(PValor, Valores) = False Then
                            Respuesta = 2
                            PMensaje = "Dato No Válido"
                        End If
                    End If
                Case "serie3"
                    If Len(StrValidaSerie3) > 0 Then
                        Dim Valores() As String = StrValidaSerie3.Split(",")
                        If Cl_FuncionesTexto.ValidaTextoEnArray(PValor, Valores) = False Then
                            Respuesta = 2
                            PMensaje = "Dato No Válido"
                        End If
                    End If



                Case "cantidad"
                    With PDgrDetalle.GridView1
                        PBodega = .GetRowCellValue(.FocusedRowHandle, "Bodega")
                    End With
                    If PTransaccionG.IntValidaCantidad = 1 Then
                        ValidaCantidad(PTransaccion, PTransaccionG.IntMensajeMAx, PTransaccionG.IntMensajeMin, PTransaccionG.IntTipoTransaccion, PTransaccionG.IntControlExistencias, PTransaccionG.IntManEnsamble, Producto, PUnidad, PLote, PTalla, PColor, PBodega, Respuesta, PMensaje, PValor, PTransaccionG.IntCantidadMinima)
                    End If
                    ''se valida si tiene el control de saldo de pedidos  y si la transaccion maneja pedido 
                    If Cl_VariablesGlobales.ControlExistenciasPedidos <> 0 And PTransaccionG.IntPedido = 1 And Respuesta = 0 And PDocumentog.IntPedido <> 0 Then

                        With PDgrDetalle.GridView1
                            PIntDocumentoPedido = .GetRowCellValue(.FocusedRowHandle, "DocRefD")
                        End With
                        ValidaCantidadPedido(GStrTercero, PTransaccion, PIntDocumentoPedido, Producto, PLote, PTalla, PColor, PBodega, Respuesta, PValor, PMensaje)


                    End If
                    'se declaran variables para el control del costo
                    Dim VrTotal As Double
                    Dim VrUnitarioConDescuento As Double
                    Dim PorDescuento As Double

                    With PDgrDetalle.GridView1
                        PorDescuento = .GetRowCellValue(.FocusedRowHandle, "PDes")
                        VrTotal = .GetRowCellValue(.FocusedRowHandle, "VrUnitario") * PValor
                        Dim VrDescuento As Double
                        If PValor <> 0 Then
                            VrDescuento = GetVrDescuento((VrTotal / PValor), PValor, GStrTercero, PVinculado, Producto, PTransaccion, GIntPorDescuentoDoc, PorDescuento)
                        End If

                        VrUnitarioConDescuento = (VrTotal - VrDescuento) / PValor

                    End With

                    'Se valida si la transaccion es Precio Producto Fijo para validar el costo desde la cantidad
                    If PTransaccionG.IntPrecioUnitario = 3 Then
                        'se envia a la funcion para el control del costo
                        'Se envia False al final por que el Vlr unit se calcula del total y este no tiene impuestos independiente de la parametrizacion de la transaccion
                        ValidaVrUnitario(Producto, PBodega, PLote, PTransaccion, GStrTercero, PVinculado, GDatFecha, VrUnitarioConDescuento, PTransaccionG.IntValidaCosto, PTransaccionG.IntValidaPrecio1, PTransaccionG.IntListaPreciosMinimo, Respuesta, PMensaje, False)
                    End If


                Case "vrunitario"
                    'ValidaVrUnitario(Producto, PBodega, PValor, Respuesta, PMensaje)
                    ValidaVrUnitario(Producto, PBodega, PLote, PTransaccion, GStrTercero, PVinculado, GDatFecha, PValor, PTransaccionG.IntValidaCosto, PTransaccionG.IntValidaPrecio1, PTransaccionG.IntListaPreciosMinimo, Respuesta, PMensaje, PTransaccionG.IntIvaIncluido)

                Case "pdes"

                    If ValidaDescuentoMaximo(PTransaccionG.IntValidaPorDescuento, Val(PValor), GStrTercero, Producto, PLote, PTransaccion) = False Then
                        Respuesta = 2
                        PMensaje = "Descuento Sobrepasa el descuento Maximo"


                    Else
                        Dim VrTotal As Double
                        With PDgrDetalle.GridView1
                            VrTotal = .GetRowCellValue(.FocusedRowHandle, "VrTotal")

                        End With

                        'se declaran variables para el control del costo
                        Dim VrUnitarioConDescuento As Double
                        Dim Cantidad As Double

                        With PDgrDetalle.GridView1
                            Cantidad = .GetRowCellValue(.FocusedRowHandle, "Cantidad")
                            Dim VrDescuento As Double
                            If Cantidad <> 0 Then
                                VrDescuento = GetVrDescuento((VrTotal / Cantidad), Cantidad, GStrTercero, PVinculado, Producto, PTransaccion, GIntPorDescuentoDoc, Val(PValor))
                            End If

                            VrUnitarioConDescuento = (VrTotal - VrDescuento) / Cantidad

                        End With
                        'se envia la funcion del control del costo
                        'Se envia False al final por que el Vlr unit se calcula del total y este no tiene impuestos independiente de la parametrizacion de la transaccion
                        ValidaVrUnitario(Producto, PBodega, PLote, PTransaccion, GStrTercero, PVinculado, GDatFecha, VrUnitarioConDescuento, PTransaccionG.IntValidaCosto, PTransaccionG.IntValidaPrecio1, PTransaccionG.IntListaPreciosMinimo, Respuesta, PMensaje, PTransaccionG.IntIvaIncluido, False)


                    End If

                Case "vrdes"
                    CalculaPDescuento(PDgrDetalle, PValor)
                    Dim PDes As Double
                    With PDgrDetalle.GridView1
                        Try
                            PDes = .GetRowCellValue(.FocusedRowHandle, "PDes")
                        Catch ex As Exception
                            PDes = 0
                        End Try

                    End With
                    If ValidaDescuentoMaximo(PTransaccionG.IntValidaPorDescuento, PDes, GStrTercero, Producto, PLote, PTransaccion) = False Then
                        Respuesta = 2
                        PMensaje = "Descuento Sobrepasa el descuento Maximo"
                    End If
                    'se declararn variables para el control del costo
                    Dim VrTotal As Double
                    Dim VrUnitarioConDescuento As Double
                    Dim Cantidad As Double

                    With PDgrDetalle.GridView1
                        VrTotal = .GetRowCellValue(.FocusedRowHandle, "VrTotal")
                        PValor = VrTotal * PDes
                        Cantidad = .GetRowCellValue(.FocusedRowHandle, "Cantidad")
                        VrUnitarioConDescuento = (VrTotal - PValor) / Cantidad
                        .SetRowCellValue(.FocusedRowHandle, "vrdes", PValor)

                    End With
                    'se envia a la funcion del control del costo.
                    'Se pone False al final por que el Vlr. unit se calcula del total y este no tiene impuestos
                    ValidaVrUnitario(Producto, PBodega, PLote, PTransaccion, GStrTercero, PVinculado, GDatFecha, VrUnitarioConDescuento, PTransaccionG.IntValidaCosto, PTransaccionG.IntValidaPrecio1, PTransaccionG.IntListaPreciosMinimo, Respuesta, PMensaje, PTransaccionG.IntIvaIncluido, False)
                Case "Val"

                    'If Val(PStrValor) > 120 Then
                    '    Respuesta = False
                    '    PstrCondicion = " No debe ser mayor a 120"
                    'End If
                Case "unidad"

                    Try
                        PUnidad = PValor
                    Catch ex As Exception
                        PUnidad = "0"
                    End Try
                    'se valida si la transaccion maneja pedido y el documento del pedido es difernte de cero para trear el valor unitario del item segun el pedido
                    If PTransaccionG.IntPedido And PDocRefD <> 0 Then
                        VrUnitario = Cl_FuncionesBD.GetCampoTablaDouble("TblDetalleDocumentos", "IntvalorUnitario", StrCondicion)
                        'se valida si el valor unitario es cero para conultar nuevamente.
                        If VrUnitario = 0 Then
                            VrUnitario = Cl_FuncionesDoc.ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, "0", GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)
                        End If

                    Else
                        VrUnitario = Cl_FuncionesDoc.ProductoVrUnitario(PBodega, GStrTercero, PVinculado, Producto, PUnidad, "0", GDatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PTransaccion)
                    End If

                    'VrUnitario = Cl_FuncionesDoc.GetProductoPrecioMenudeo(PBodega, GStrTercero, Producto, GDatFecha, PValor)


                    ValidaVrUnitario(Producto, PBodega, PLote, PTransaccion, GStrTercero, PVinculado, GDatFecha, VrUnitario, PTransaccionG.IntValidaCosto, PTransaccionG.IntValidaPrecio1, PTransaccionG.IntListaPreciosMinimo, Respuesta, PMensaje, PTransaccionG.IntIvaIncluido)
                    If Respuesta <> 2 Then
                        PDgrDetalle.SetVrDefectoGrid("VrUnitario", VrUnitario, True, True, False)
                    End If
                    PDgrDetalle.SetVrDefectoGrid("Cantidad", 0, True, True, False)

            End Select
            'Se valida para que no lo ejecute si es la grid de imagenes
            If PDgrDetalle.Name <> "DgrImagenes" Then
                With PDgrDetalle.GridView1
                    If Len(Producto) = 0 Then
                        .FocusedColumn = .Columns("Producto")
                        Valida = False
                        Return Valida
                        Exit Function

                    End If
                End With
            End If
            If PactivarError Then
                With PDgrDetalle.GridView1
                    Select Case Respuesta
                        Case 1
                            '.SetColumnError(.Columns(PstrCampo), PMensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
                            PDgrDetalle.MostrarMensaje(.Columns(PstrCampo), PMensaje, ErrorType.Warning)
                        Case 2
                            '.SetColumnError(.Columns(PstrCampo), PMensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical)
                            PDgrDetalle.MostrarMensaje(.Columns(PstrCampo), PMensaje, ErrorType.Critical)
                        Case 0
                            '.SetColumnError(.Columns(PstrCampo), "", ErrorType.None)

                    End Select
                End With

            End If
            If PValid = False Then
                Valida = False
            End If

            Return Valida
        Catch ex As Exception
            Return False
        End Try

    End Function
    ''' <summary>
    ''' !!! Referencias: ValidaCampos(que lo referencia Recalcularvalores(que no es usado))
    ''' </summary>
    ''' <param name="PDgrDetalle"></param>
    ''' <param name="PDescuento"></param>
    ''' <relation></relation>
    ''' <remarks></remarks>
    Public Shared Sub CalculaPDescuento(ByRef PDgrDetalle As HgiGrid, ByVal PDescuento As Double)
        Dim IntVrTotal As Double
        Dim IntVrDes As Double
        Dim VIntPdes As Double
        Try

            'With forma.DgrDetalle.GridView1
            '    VIntPdes = .GetRowCellValue(.FocusedRowHandle, "PDes")
            'End With

            'If ValidaDescuento(VIntPdes, forma.Tercero.TxtClave.Text, PProducto) = False Then
            '    Cl_FuncionesForms.MensajeCritico( "Descuento Invalido")
            '    With forma.DgrDetalle.GridView1
            '        .SetRowCellValue(.FocusedRowHandle, "VrDes", 0)
            '        .SetRowCellValue(.FocusedRowHandle, "PDes", 0)
            '    End With

            'End If


            With PDgrDetalle.GridView1
                'IntVrDes = .GetRowCellValue(.FocusedRowHandle, "VrDes")
                IntVrDes = PDescuento

                IntVrTotal = .GetRowCellValue(.FocusedRowHandle, "VrTotal")
                If IntVrTotal = 0 Then
                    VIntPdes = 0
                Else
                    VIntPdes = (IntVrDes / IntVrTotal)
                    VIntPdes = Decimal.Round(VIntPdes, 8, MidpointRounding.AwayFromZero)
                End If

                .SetRowCellValue(.FocusedRowHandle, "PDes", VIntPdes)

            End With

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub


    ''' <summary>
    ''' Valida la restricciones del tercero
    ''' </summary>
    ''' <param name="Tbltercero">Tercero</param>
    ''' <param name="TblDependencia">Dependencia</param>
    ''' <param name="PTransaccion">Transacciòn</param>
    ''' <param name="PFecha">Fecha</param>
    ''' <param name="control">Control</param>
    ''' <param name="DxErrorProvider2">DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider</param>
    ''' <param name="Opcion">Opciòn para la validaciòn del cupo del tercero y saber si es llamado desde el tercero o la dependencia</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function ValidarTercero(ByRef Tbltercero As HgiComboTabla, ByRef TblDependencia As HgiComboTabla, PTransaccion As String, PFecha As Date, ByRef control As BaseEdit, ByRef DxErrorProvider2 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider, Optional ByVal Opcion As Boolean = False) As Integer
        Dim StrMsg As String = ""
        Dim ValorPar As Integer
        DxErrorProvider2.SetError(control, "")
        DxErrorProvider2.SetIconAlignment(control, ErrorIconAlignment.BottomRight)
        Dim busq As Integer = 0


        Dim TipoRes As Byte
        Dim TipoResAnt As Byte
        TipoRes = 2
        StrMsg = ""

        ValorPar = Cl_FuncionesBD.GetTipoRestriccionTransaccion(PTransaccion, TipoRes, Tbltercero.TxtClave.Text)

        If ValorPar > busq Then
            busq = ValorPar
            TipoResAnt = TipoRes
        End If

        TipoRes = 4
        ValorPar = Cl_FuncionesBD.GetTipoRestriccionTransaccion(PTransaccion, TipoRes, Tbltercero.TxtClave.Text)
        If ValorPar > busq Then
            busq = ValorPar
        Else
            TipoRes = TipoResAnt
        End If



        If busq > 0 Then
            StrMsg = Cl_FuncionesBD.GetMensajeRestriccionTransaccion(PTransaccion, TipoRes, Tbltercero.TxtClave.Text)
        End If




        Try
            ValorPar = Cl_FuncionesBD.ValidaTerceroDiasCartera(Tbltercero.TxtClave.Text, PTransaccion, PFecha, TblDependencia.TxtClave.Text)
        Catch ex As Exception

        End Try

        If ValorPar >= busq Then
            busq = ValorPar
            StrMsg = "Tercero Con Cartera Vencida"
        End If

        Try
            ValorPar = Cl_FuncionesBD.ValidaTerceroCupoCartera(Tbltercero.TxtClave.Text, PTransaccion, PFecha, False, TblDependencia.TxtClave.Text, Opcion)
        Catch ex As Exception

        End Try

        If ValorPar >= busq Then
            StrMsg = "Tercero Sin Cupo de Credito"
            busq = ValorPar
        End If




        If busq = 1 Then
            DxErrorProvider2.SetError(control, StrMsg, ErrorType.Warning)
            'control.Focus()

        End If
        ValidarTercero = busq
        If busq = 2 Then
            DxErrorProvider2.SetError(control, StrMsg, ErrorType.Critical)
            control.Focus()

        End If

    End Function


    ''' <summary>
    ''' !!!
    ''' </summary>
    ''' <param name="control"></param>
    ''' <param name="DxErrorProvider2"></param>
    ''' <relation></relation>
    ''' <remarks></remarks>
    Public Shared Sub QuitarAlertas(ByRef control As BaseEdit, ByRef DxErrorProvider2 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider)
        DxErrorProvider2.SetError(control, "")


    End Sub
    Public Shared Sub HabilitaPrecioUnitario(PDgrDetalle As HgiGrid, PintValorUnitarioTr As Byte, Optional ByVal producto As String = "")
        Select Case PintValorUnitarioTr
            Case 0, 3, 4
                'Valida si el producto actualiza precio para no sobre escribir el valor del evento asiginado cuando ingreso el producto.
                If Cl_FuncionesBD.GetProductoCampoByte(producto, "IntActualizaPrecio") = 0 Then
                    PDgrDetalle.GridView1.Columns("VrUnitario").OptionsColumn.AllowFocus = False
                End If


            Case 6
                If Cl_Versiones.EsUsuarioAdmin(Cl_VariablesGlobales.Usuario.Usuario) = False Then
                    PDgrDetalle.GridView1.Columns("VrUnitario").OptionsColumn.AllowFocus = False

                End If


        End Select
    End Sub
    ''' <summary>
    ''' Optiene el valor del producto cuando tiene el parametro menudeo activo
    ''' </summary>
    ''' <param name="PstrBodega">Bodega</param>
    ''' <param name="PstrTercero">Tercero</param>
    ''' <param name="PstrProducto">Producto</param>
    ''' <param name="PdatFecha">Fecha</param>
    ''' <param name="PUnidad">Unidad de Medida</param>
    ''' <returns>Valor del producto</returns>
    ''' <remarks></remarks>
    Public Shared Function GetProductoPrecioMenudeo(ByVal PstrBodega As String, ByVal PstrTercero As String, ByVal PVinculado As String, ByVal PstrProducto As String, ByVal PdatFecha As Date, ByVal PUnidad As String) As Double
        Dim Lista As Integer = 0
        Dim VPrecio As Double

        Lista = Cl_FuncionesBD.GetTerceroProductoCampo(2, PstrTercero, PstrProducto, PVinculado)

        If Lista = 0 Then
            Lista = Cl_FuncionesBD.GetTerceroListaPrecio(PstrTercero)
        End If
        If Lista = 0 Then
            Lista = Cl_FuncionesBD.GetBodegaListaPrecio(PstrBodega)
        End If

        If Lista = 0 Then
            Lista = 1
        End If

        If Cl_FuncionesBD.TieneEnsambleProducto(PstrProducto) And Cl_VariablesGlobales.EnsambleRecalculaPrecio = 1 Then
            VPrecio = GetProductoEnsamblePrecio(PstrProducto, Lista)
        Else
            VPrecio = GetTerceroProductoPrecio(PstrTercero, PstrProducto)
        End If

        If VPrecio = 0 Then
            VPrecio = GetProductoPrecioProducto(PstrProducto, Lista, PdatFecha, PUnidad)
        End If

        Return VPrecio

    End Function

    ''' <summary>
    ''' Optiene el valor del emsable del ta tabla TBlTblpresentacion
    ''' </summary>
    ''' <param name="PstrProducto">Producto</param>
    ''' <param name="PbytListaPrecio">Número de la lista de precio</param>
    ''' <returns>Valor unitario</returns>
    ''' <remarks></remarks>
    Public Shared Function GetProductoEnsamblePrecio(ByVal PstrProducto As String, ByVal PbytListaPrecio As Byte) As Double
        Dim Strsql As String
        Dim Cmd As Cl_EjecutarSQL
        Dim Lector As DataTable
        Dim PrTotal As Double
        Dim Cantidad As Double
        Dim Precio As Double
        Strsql = "SELECT Tblpresentacion.StrProducto as Producto" & vbCrLf
        Strsql += ",TblEnsamble.IntCantidad as Cantidad" & vbCrLf
        Strsql += ",Tblpresentacion.IntPrecio" & PbytListaPrecio & " as Precio " & vbCrLf
        Strsql += "FROM Tblpresentacion" & vbCrLf
        Strsql += "INNER JOIN TblEnsamble ON Tblpresentacion.StrProducto = TblEnsamble.StrProductoSecundario" & vbCrLf
        Strsql += "INNER JOIN TblProductos on TblProductos.strunidad = Tblpresentacion.strunidad AND TblProductos.StrIdProducto = TblEnsamble.StrProductoSecundario" & vbCrLf
        Strsql += "WHERE TblEnsamble.StrProductoPPal='" & PstrProducto & "'" & vbCrLf

        PrTotal = 0


        Cmd = New Cl_EjecutarSQL(1)
        Lector = New DataTable
        Lector = Cmd.SelectSql(Strsql)

        Dim J As Integer
        J = 0

        For J = 0 To Lector.Rows.Count - 1
            Cantidad = Lector.Rows(J)("Cantidad")
            Precio = Lector.Rows(J)("Precio")
            PrTotal = PrTotal + (Cantidad * Precio)

        Next J
        Return PrTotal

    End Function

    ''' <summary>
    ''' toma el valor de la lista de precio del tercero
    ''' </summary>
    ''' <param name="PstrTercero">Tercero</param>
    ''' <param name="PstrProducto">Producto</param>
    ''' <returns>Valor Unitario</returns>
    ''' <remarks></remarks>
    Public Shared Function GetTerceroProductoPrecio(ByVal PstrTercero As String, ByVal PstrProducto As String) As Double
        Dim Strsql As String
        Strsql = "select intprecio" & vbCrLf
        Strsql += "from TblProductosTercero" & vbCrLf
        Strsql += "where StrTercero = '" & PstrTercero & "'" & vbCrLf
        Strsql += "And StrProducto = '" & PstrProducto & "'" & vbCrLf
        Try
            Return Cl_VariablesGlobales.RetornaSql(Strsql)
        Catch ex As Exception
            Return 0
        End Try

    End Function
    ''' <summary>
    ''' Optiene el valor del produto teniendo en cuenta la unidad de medida
    ''' </summary>
    ''' <param name="PstrProducto">Producto</param>
    ''' <param name="PbytLista">Número de la lista de precio</param>
    ''' <param name="PdatFecha">Fecha</param>
    ''' <param name="PUnidad">Unidad de medida</param>
    ''' <returns>Valor Unitario</returns>
    ''' <remarks></remarks>
    Public Shared Function GetProductoPrecioProducto(ByVal PstrProducto As String, ByVal PbytLista As Byte, ByVal PdatFecha As Date, ByVal PUnidad As String) As Double
        Dim Strsql As String
        Dim VPrecio As Double

        If PbytLista = 0 Then
            PbytLista = 1
        End If
        Strsql = "Select Tblpresentacion.intprecio" & PbytLista & vbCrLf
        Strsql += "From Tblpresentacion" & vbCrLf
        If PUnidad = "" Then
            Strsql += "INNER JOIN TblProductos ON TblProductos.stridproducto = Tblpresentacion.strproducto AND TblProductos.strunidad = Tblpresentacion.strunidad" & vbCrLf
        End If
        Strsql += "Where StrProducto = '" & PstrProducto & "'"
        If PUnidad <> "" Then
            Strsql += "And StrUnidad='" & PUnidad & "'" & vbCrLf
        End If
        VPrecio = Cl_VariablesGlobales.RetornaSql(Strsql)

        Return VPrecio
    End Function
    Public Shared Function GetProductoVrUnitario(ByVal PstrBodega As String, ByVal PstrTercero As String, ByVal PstrProducto As String, ByVal PdatFecha As Date, ByVal PUnidad As String, Lista As Integer) As Double
        Dim VPrecio As Double



        If Cl_FuncionesBD.TieneEnsambleProducto(PstrProducto) And Cl_VariablesGlobales.EnsambleRecalculaPrecio = 1 Then
            VPrecio = GetProductoEnsamblePrecio(PstrProducto, Lista)
        Else
            VPrecio = GetTerceroProductoPrecio(PstrTercero, PstrProducto)
        End If

        If VPrecio = 0 Then
            VPrecio = GetProductoPrecioProducto(PstrProducto, Lista, PdatFecha, PUnidad)
        End If

        GetProductoVrUnitario = VPrecio

    End Function
    Public Shared Function ValidaPago(ByVal PTransaccion As String, ByVal PDocumento As Long, PBytPuntodeVenta As Byte, PCartera As Boolean, PTotal As Double) As Boolean
        Dim Retorna As Boolean = True
        If PBytPuntodeVenta = 1 Then
            If PCartera = False Then
                If Cl_FuncionesBD.GetDocumentoPagoRegistros(PTransaccion, PDocumento) = 0 Then
                    'If Cl_FuncionesBD.GetDocumentoNeto(PTransaccion, PDocumento) <> 0 Then
                    If PTotal <> 0 Then
                        Cl_FuncionesForms.MensajeCritico("Documento Sin Pago")
                        Retorna = False
                    End If

                Else

                    If Cl_FuncionesBD.GetDocumentoPagoValor(PTransaccion, PDocumento) < Cl_FuncionesBD.GetDocumentoNeto(PTransaccion, PDocumento) Then
                        Cl_FuncionesForms.MensajeCritico("Documento No cancelado en su totalidad")
                        Retorna = False
                    End If
                End If

            End If

        End If
        Return Retorna
    End Function

    Public Shared Function ValidaRangoFactura1(ByVal PTransaccion As String, ByVal PDocumento As Long) As Boolean
        Dim MIntRangoInicial As Long
        Dim MIntRangoFinal As Long
        Dim MIntAvisoRango As Integer
        Dim MIntAvisoRangoDias As Integer
        Dim Retorna As Boolean = True
        Dim MDatRangoFechaVence As Date
        Dim a As Long

        Try
            MIntAvisoRango = Cl_FuncionesBD.GetTransaccionCampoInteger(PTransaccion, "IntAvisoRango")
            MIntAvisoRangoDias = Cl_FuncionesBD.GetTransaccionCampoInteger(PTransaccion, "IntAvisoRangoDias")
            MDatRangoFechaVence = Cl_FuncionesBD.GetTransaccionCampoDate(PTransaccion, "DatFechaResol")
            MIntRangoInicial = Cl_FuncionesBD.GetTransaccionCampoLong(PTransaccion, "IntDocI")
            MIntRangoFinal = Cl_FuncionesBD.GetTransaccionCampoLong(PTransaccion, "IntDocF")

            If Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntControlRangos") = 1 Then
                If PDocumento < MIntRangoInicial Or PDocumento > MIntRangoFinal Then
                    Cl_FuncionesForms.MensajeCritico("Documento No esta dentro del Rango Permitido")
                    Retorna = False
                    Return Retorna
                End If
                a = MIntRangoFinal - PDocumento
                If a <= MIntAvisoRango Then
                    Cl_FuncionesForms.MensajeAdvierte("Solo le quedan " & a & " Documentos Disponibles de la Resolución Actual")
                    Retorna = True
                End If
                a = Cl_FuncionesFecha.DiasEntreFechas(Date.Now.Date, MDatRangoFechaVence, 0)
                If a > 0 And a <= MIntAvisoRangoDias Then
                    Cl_FuncionesForms.MensajeAdvierte("Solo le quedan " & a & " Dias Disponibles de la Resolución Actual")
                    Retorna = True
                End If
                If a < 0 Then
                    Cl_FuncionesForms.MensajeCritico("Resolución Vencida")
                    Retorna = False
                End If
                Return Retorna
            End If


        Catch ex As Exception
            Throw ex
        End Try
        Return Retorna
    End Function
    ''' <summary>
    ''' recalcula el valortotal del detalle validadon los impuestos incluidos
    ''' </summary>
    ''' <param name="GBolIvaIncluido">parametro de la transaccion si tiene iva incluido</param>
    ''' <param name="PStrTransaccion">codigo de la transaccion</param>
    ''' <param name="PStrTercero">tercero del documento</param>
    ''' <param name="producto">codigo del producto</param>
    ''' <param name="Restaporcentaje">porcentaje que se calcula segun los impuestos que tenga el producto</param>
    ''' <param name="VrImpConsumo">valor del impuesto al consumo</param>
    ''' <param name="RestaValor">valor a restar segun los impuestos incluidos</param>
    ''' <param name="FactorFactor">parametro de la transaccion si maneja factor</param>
    ''' <param name="IntCantidadInv">cantidad que afectara en el inventario</param>
    ''' <param name="IntCantidad">cantidad que se muestra en el documento</param>
    ''' <param name="IntVrUnitario">valor unitario</param>
    ''' <param name="IntVrTotal">valor total  del detalle, sin impuestos</param>
    ''' <param name="IntFactorW">si tiene el parametro de no cantidad factor es 1, sino la el factor</param>
    ''' <param name="IntFactor">Cantidad factor</param>
    ''' <param name="Unidad">unidad del produto</param>
    ''' <param name="ValidaFactor">indica si la transaccion tiene activa IntValidaCantidadFactor</param>
    ''' <param name="PDecimalesDetTr">indica los decimales de la transaccion tiene activados en el detalle</param>
    ''' <remarks></remarks>
    Public Shared Sub CalculaValorTotalDetalle(ByVal GBolIvaIncluido As Boolean, ByVal PStrTransaccion As String, ByVal PStrTercero As String, ByVal producto As String, ByRef Restaporcentaje As Double, ByRef VrImpConsumo As Double, ByRef RestaValor As Double, ByVal FactorFactor As Double, ByRef IntCantidadInv As Decimal, ByRef IntCantidad As Decimal, ByRef IntVrUnitario As Decimal, ByRef IntVrTotal As Decimal, ByRef IntFactorW As Decimal, ByRef IntFactor As Decimal, ByVal Unidad As String, ByVal ValidaFactor As Byte, ByVal PDecimalesDetTr As Byte)
        Dim IntValorunitariosinIva As Double = 0
        If GBolIvaIncluido Then
            If Cl_FuncionesBD.GetTransaccionIva(PStrTransaccion, PStrTercero) = 1 Then
                If Cl_FuncionesBD.GetProductoCampoByte(producto, "IntIvaMonofasico") = 1 Then
                    If Cl_FuncionesBD.GetTransaccionCampoByte(PStrTransaccion, "IntIvaMonofasico") = 0 Then

                        Restaporcentaje = 0
                    Else
                        Restaporcentaje = Restaporcentaje + Cl_FuncionesBD.ProductoIva(producto, PStrTercero)
                    End If
                Else
                    Restaporcentaje = Restaporcentaje + Cl_FuncionesBD.ProductoIva(producto, PStrTercero)
                End If
            End If
            If VrImpConsumo = 0 Then
                If Cl_FuncionesBD.GetTransaccionCampoByte(PStrTransaccion, "IntManImpuesto1") = 1 Then
                    Restaporcentaje = Restaporcentaje + Cl_FuncionesBD.ProductoImpuesto1(producto)
                End If
            Else
                RestaValor = VrImpConsumo


            End If

        End If


        If FactorFactor = 0 Then
            IntCantidadInv = IntCantidad * Cl_FuncionesBD.GetPresentacionCantidad(producto, Unidad)
            IntVrTotal = ((IntCantidad * IntVrUnitario * IntFactorW) - RestaValor) / (1 + Restaporcentaje)
        Else
            IntCantidadInv = IntCantidad - (FactorFactor * IntFactor)
            IntVrTotal = ((IntCantidadInv * IntVrUnitario * IntFactorW) - RestaValor) / (1 + Restaporcentaje)
        End If

        'Valida el parametro de la transacción 
        If ValidaFactor = 1 Then
            If IntFactor <> 0 Then
                IntVrTotal = (IntFactor * IntVrUnitario)
            Else
                IntVrTotal = (IntCantidad * IntVrUnitario)
            End If
        End If

        IntVrTotal = Decimal.Round(IntVrTotal, PDecimalesDetTr, MidpointRounding.AwayFromZero)
        'se valida si es un documento electronico para realziar el recalculo del valor unitario y total.
        If Cl_FuncionesBD.GetTransaccionCampoInteger(PStrTransaccion, "IntTipoDocumentoElectronico") <> 0 Then
            'se valida si la transaccion tiene l parametro de valida factor para que la cantidad sea el factor y sobre este se hagan los calculos
            If ValidaFactor = 1 Then
                If IntFactor <> 0 Then
                    IntValorunitariosinIva = Decimal.Round(IntVrTotal / IntFactor, PDecimalesDetTr, MidpointRounding.AwayFromZero)
                    IntVrTotal = IntValorunitariosinIva * IntFactor
                    IntVrTotal = Decimal.Round((IntVrTotal), PDecimalesDetTr, MidpointRounding.AwayFromZero)
                Else
                    If IntCantidad <> 0 Then
                        IntValorunitariosinIva = Decimal.Round(IntVrTotal / IntCantidad, PDecimalesDetTr, MidpointRounding.AwayFromZero)
                        IntVrTotal = IntValorunitariosinIva * IntCantidad
                        IntVrTotal = Decimal.Round((IntVrTotal), PDecimalesDetTr, MidpointRounding.AwayFromZero)
                    End If
                End If

            Else
                'se valida si la cantidad es diferete de cero
                If IntCantidad <> 0 Then
                    IntValorunitariosinIva = Decimal.Round(IntVrTotal / IntCantidad, PDecimalesDetTr, MidpointRounding.AwayFromZero)
                    IntVrTotal = IntValorunitariosinIva * IntCantidad
                    IntVrTotal = Decimal.Round((IntVrTotal), PDecimalesDetTr, MidpointRounding.AwayFromZero)
                End If
            End If
        End If



    End Sub
    ''' <summary>
    ''' Realiza la validaciòn de porcentaje màximo para el valor 1
    ''' </summary>
    ''' <param name="PStrTransaccion">Transaccion</param>
    ''' <param name="SubTotal">SubTotal</param>
    ''' <param name="Valor1">Valor1</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function ValidarPorcentajeValor1(ByVal PStrTransaccion As String, ByVal SubTotal As Double, ByVal Valor1 As Double) As Boolean
        Dim respuesta As Boolean = False
        Dim porcentaje As Double = 0
        Dim pormaximo As Double = 0
        If Cl_FuncionesBD.GetTransaccionCampoByte(PStrTransaccion, "IntPorMaximo") Then

            pormaximo = Cl_FuncionesBD.GetTransaccionCampoDouble(PStrTransaccion, "IntPorValParametro1")

            porcentaje = Math.Round((CDbl((Valor1 * 100) / SubTotal) / 100), 4)
            If Math.Round((SubTotal * pormaximo), Cl_VariablesGlobales.DecimalesValorAdmTot) = Valor1 Then
                respuesta = False
            Else
                If porcentaje > pormaximo Then
                    respuesta = True
                Else
                    respuesta = False
                End If
            End If
        Else
            respuesta = False
        End If


        Return respuesta
    End Function

    ''' <summary>
    ''' actualiza la referencia 1 y 2 del documento con los dias parametrizados en el lote
    ''' </summary>
    ''' <param name="Pstrtransaccion"></param>
    ''' <param name="PDocumento"></param>
    ''' <param name="PstrProducto"></param>
    ''' <param name="PstrLote"></param>
    ''' <param name="PDocumentoG"></param>
    Public Shared Sub ActualizaReferenciaDocumento(ByVal Pstrtransaccion As String, ByVal PDocumento As Integer, PstrProducto As String, PstrLote As String, ByRef PDocumentoG As TblDocumentos)
        Dim strcondicion As String

        If Cl_FuncionesBD.GetProductoCampoByte(PstrProducto, "IntListaChequeo") Then

            strcondicion = " Where StrProducto = '" & PstrProducto & "'" & vbCrLf
            strcondicion += " And Strlote = '" & PstrLote & "'" & vbCrLf
            'se actualzai en el docuemnto los dias con los dias consultados
            PDocumentoG.StrReferencia1 = Cl_FuncionesBD.GetCampoTablaDouble("TblLotes", "IntCotizacion", strcondicion)

            'se actualzai en el docuemnto los dias con los dias consultados
            PDocumentoG.StrReferencia2 = Cl_FuncionesBD.GetCampoTablaDouble("TblLotes", "IntProceso", strcondicion)


        End If
    End Sub
End Class
