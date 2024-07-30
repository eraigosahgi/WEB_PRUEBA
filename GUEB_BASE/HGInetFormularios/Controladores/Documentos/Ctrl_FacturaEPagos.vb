Imports FworkHgi
Imports HGInetFeAPI
Imports ConexionDatosHGInet
Imports System.IO
Imports System.Runtime.Serialization
Imports HGInetControladores
Imports System.IO.Compression
Imports System.Text.RegularExpressions
Imports DevExpress.Office.Utils
Imports LibreriaGlobalHGInet.Error
Imports [Error] = HGInetFeAPI.ServicioNotaDebito.Error
Imports LibreriaGlobalHGInet.RegistroLog
Imports LibreriaGlobalHGInet.Enumerables

Public Class Ctrl_FacturaEPagos
    Public Shared Forma As FrmFactuaEPagos
    Public Shared Ambiente As Integer
    Public Shared DatosEmpresa As ServicioEmpresas.Empresa = New ServicioEmpresas.Empresa
    Public Shared TransaccionG As TblTransacciones = New TblTransacciones
    Public Shared DocPagosG As New TblDocPagos
    Public Shared TransaccionPagoG As New TblTransacciones
    Public Sub New(ByVal form As FrmFactuaEPagos)
        Forma = form
    End Sub


    ''' <summary>
    ''' Retrona el sql con los docuemntos electronicos  entre las fechas  seleccionadas y la transaccion
    ''' </summary>
    ''' <param name="Ptransaccion">codigo de la transaccion</param>
    ''' <returns></returns>
    Public Function SqlFacturaE(ByVal Ptransaccion As String) As String
        Dim StrSql As String = String.Empty
        Try

            StrSql = "Select TblFacturaE.IntEmpresa as Empresa" & vbCrLf
            StrSql += ",TblFacturaE.IntTransaccion as Transaccion" & vbCrLf
            StrSql += ",TblFacturaE.IntEnviar as Enviar" & vbCrLf
            StrSql += ",TblFacturaE.IntDocumento as Documento" & vbCrLf
            StrSql += ",TblDocumentos.DatFecha as Fecha_Doc" & vbCrLf
            StrSql += ",TblTerceros.StrIdTercero as Adquiriente" & vbCrLf
            StrSql += ",TblTerceros.strNombre as NombreAdquiriente" & vbCrLf
            StrSql += ",TblDocumentos.IntNeto as Valor" & vbCrLf
            'StrSql += ",TblFacturaE.StrFacturaEGuid as IdSeguridad" & vbCrLf
            StrSql += " ,Cartera.IntSaldoF as SaldoCartera " & vbCrLf
            StrSql += ",TblFacturaE.IdSeguridad as IdSeguridad" & vbCrLf
            StrSql += "From TblFacturaE" & vbCrLf
            StrSql += "INNER JOIN TblDocumentos ON TblDocumentos.IntEmpresa = TblFacturaE.IntEmpresa AND TblDocumentos.IntTransaccion = TblFacturaE.IntTransaccion AND TblDocumentos.IntDocumento = TblFacturaE.IntDocumento" & vbCrLf
            StrSql += "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
            StrSql += " INNER Join QryCartera  Cartera on Cartera.IntEmpresa = TblFacturaE.IntEmpresa AND Cartera.IntTransaccion = TblFacturaE.IntTransaccion AND Cartera.IntDocumento = TblFacturaE.IntDocumento " & vbCrLf
            StrSql += "WHERE TblFacturaE.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And TblFacturaE.IntTransaccion = '" & Ptransaccion & "'" & vbCrLf
            StrSql += "And TblFacturaE.IntProceso > 0" & vbCrLf
            StrSql += "And TblFacturaE.IntEstado > 0" & vbCrLf
            StrSql += "And Cartera.IntAno =" & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "And Cartera.IntPeriodo =" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            StrSql += "And Cartera.IntSaldoF <> 0 " & vbCrLf
            StrSql += " And cast(Left(TblDocumentos.DatFecha, 11) As datetime) BETWEEN '" & Forma.DatFechaI.Text & "' AND '" & Forma.DatFechaF.Text & "'" & vbCrLf
            StrSql += "Order By TblFacturaE.IntDocumento Desc"

        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try

        Return StrSql

    End Function
    ''' <summary>
    ''' Retrona el sql con los pagos que fueron descargados
    ''' </summary>
    ''' <returns></returns>
    Public Function SqlPagosDescargadosPlataforma(ByVal BolPendientes As Boolean, ByVal TodosEstados As Boolean) As String
        Dim StrSql As String = String.Empty
        Try

            StrSql = "SELECT      E.StrIdRegistro,
                                  E.IntProcesar Procesar,
                                  DET.IntTransaccion Transaccion, 
			                      DET.IntDocumento Documento,
			                      E.DatFecha FechaPago, 
                                  E.StrTransaccionPago Referencia,
			                      E.StrCliente Tercero,
                                  T.StrNombre NombreTercero,
			                      E.IntFormaPago,
			                      E.StrCodigoFranquicia Franquicia,
			                      E.IntValorPago ValorPago,
			                      			                      E.StrTransDocPago IntRecibo,
                                  E.IntDocPago Numero " & vbCrLf
            If TodosEstados Then
                StrSql += "  , E.IntEstadoPago Estado  " & vbCrLf
            End If
            StrSql += "  From      TblEncabezadoPagosE As E
                        INNER JOIN    TblDetallesPagoE AS DET ON E.StrIdRegistro = DET.StrIdRegistro" & vbCrLf

            StrSql += "LEFT join tblterceros t  on E.StrCliente = T.Stridtercero" & vbCrLf
            StrSql += "Where E.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            If TodosEstados Then
                StrSql += "And cast(left(E.DatFecha,11) As datetime) BETWEEN '" & Forma.DatFechaI.Text & "' AND '" & Forma.DatFechaF.Text & "'" & vbCrLf
            Else

                If BolPendientes Then
                    StrSql += " And E.IntTipoPago = 0 " & vbCrLf
                    'StrSql += "And E.StrTransDocPago = 0 " & vbCrLf
                    StrSql += "And E.IntEstadoPago = 1 " & vbCrLf
                    StrSql += "And IntEstado = 0" & vbCrLf
                Else
                    StrSql += " And cast(left(E.DatFecha,11) As datetime) BETWEEN '" & Forma.DatFechaIRecibo.Text & "' AND '" & Forma.DatFechaFRecibo.Text & "'" & vbCrLf
                    'StrSql += "And E.StrTransDocPago <> 0 " & vbCrLf
                    StrSql += "And IntEstado = 1" & vbCrLf
                End If
            End If

            StrSql += "Order By  E.DatFecha desc" & vbCrLf


        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try

        Return StrSql

    End Function

    Public Shared Function ConsultarpagosFacturaE() As Boolean
        Dim i As Integer = 0
        Dim LotePeticion = 0
        Dim CantidadEnvioDoc As Integer = 5

        'Dim ListaPagoElectronicoRespuesta As List(Of ServicioPagosElectronicos.PagoElectronicoRespuesta) = New List(Of ServicioPagosElectronicos.PagoElectronicoRespuesta)()
        Dim ListaPagoElectronicoRespuestaxFechas As List(Of ServicioPagosElectronicos.PagoElectronicoRespuestaPorFecha) = New List(Of ServicioPagosElectronicos.PagoElectronicoRespuestaPorFecha)
        Dim Documentos As String = ""


        Try

            Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Enviando Documentos a la Plataforma para la consulta de pagos ... "
            Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)


            ListaPagoElectronicoRespuestaxFechas = Ctl_PagosElectronicos.ConsultaPorFechaElaboracion(Cl_VariablesGlobales.StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE"), Cl_VariablesGlobales.IdNitEmpresa, Forma.DatFechaI.Text, Forma.DatFechaF.Text, Forma.CboEstadoPago.ItemIndex)

            If ListaPagoElectronicoRespuestaxFechas.Count = 0 Then

                Cl_FuncionesForms.MensajeInforma("No se encontraron pagos nuevos")
                If Forma.ChkLog.Checked Then
                    RegistroLog.EscribirLog(New Exception("No se encontraron pagos "), MensajeCategoria.Conexion, MensajeTipo.Error, MensajeAccion.creacion)
                End If
            Else


                CreaListaDepagosRealizados(ListaPagoElectronicoRespuestaxFechas)



            End If

            Cl_Funciones.PararBarraProgreso()

            Return True
        Catch ex As Exception
            If Forma.ChkLog.Checked Then
                RegistroLog.EscribirLog(New Exception("error en proceso de consulta de pagos. Proceso envio a consulta pagos"), MensajeCategoria.Conexion, MensajeTipo.Error, MensajeAccion.creacion)
            End If
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeCritico(ex.Message)
            Return False

        End Try
    End Function
    ''' <summary>
    ''' realiza los recibos de caja con los registros de pagos consultados
    ''' </summary>
    ''' <param name="DtPagosFacturaE">datatable con los registros para crear los recibos</param>
    ''' <returns></returns>
    Public Shared Function CrearRecibosDeCajaFacturaE(ByVal DtPagosFacturaE As DataTable) As Boolean
        Dim i As Integer = 0
        Dim NumeroRecibo, Documento As Long
        Dim Fechas As Date
        Dim Tercero, Observacion, Strsql As String
        Dim ValorPago As Double
        Dim FormaPago As Byte
        Dim Banco As String
        Dim Concepto As String
        Dim Docref, Transaccion As String
        Dim NaturalezaBanco As Byte
        Dim NaturalezaDetalle As Byte
        Dim cmdObj As New Cl_EjecutarSQL
        Try


            Banco = Cl_FuncionesBD.GetDefectoTabla("TblBancos")
            Concepto = Cl_FuncionesBD.GetDefectoTabla("TblConceptosPago")

            For i = 0 To DtPagosFacturaE.Rows.Count - 1
                NumeroRecibo = Cl_FuncionesBD.GetDocPagosConsecutivo(Forma.TblTransaccionPago.TxtClave.Text) + 1
                Fechas = DtPagosFacturaE.Rows(i)("FechaPago")
                Tercero = DtPagosFacturaE.Rows(i)("Tercero")
                Observacion = DtPagosFacturaE.Rows(i)("Franquicia")
                ValorPago = DtPagosFacturaE.Rows(i)("ValorPago")
                Docref = DtPagosFacturaE.Rows(i)("Referencia")
                Transaccion = DtPagosFacturaE.Rows(i)("Transaccion")
                Documento = DtPagosFacturaE.Rows(i)("Documento")

                'graba el encabezado del documento
                LoadObjetos(DocPagosG, TransaccionPagoG, NumeroRecibo, Fechas, Tercero, Observacion, ValorPago)
                If ValidacionGrabar(Cl_FuncionesGenerales.GrabarPago(DocPagosG, TransaccionPagoG, True, False, cmdObj, cmdObj)) Then
                    Select Case DtPagosFacturaE.Rows(i)("IntFormaPago")
                        Case 29
                            FormaPago = Cl_FuncionesBD.GetEmpresaCampoString("TblFormaDefPagoPSE")
                        Case 31, 32
                            FormaPago = Cl_FuncionesBD.GetEmpresaCampoString("TblFormaDefPagoTaCredito")
                        Case Else
                            FormaPago = Cl_FuncionesBD.GetEmpresaCampoString("TblFormasDePAgoDef")
                    End Select
                    'inserta la  informacion del pago en la sesion de bancos
                    Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                    Strsql += ",'" & Forma.TblTransaccionPago.TxtClave.Text & "'" & vbCrLf
                    Strsql += "," & NumeroRecibo & vbCrLf
                    Strsql += "," & Cl_FuncionesBD.GetForPagoIdRegistro(Forma.TblTransaccionPago.TxtClave.Text, NumeroRecibo) & vbCrLf
                    Strsql += "," & FormaPago & vbCrLf
                    Strsql += ",'" & Banco & "'" & vbCrLf
                    Strsql += ", '" & Docref & "'" & vbCrLf
                    Strsql += "," & ValorPago
                    Strsql += ",1"


                    Cl_FuncionesBD.TblForPagosInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)
                    'inserta el detalle del pago
                    NaturalezaBanco = Cl_FuncionesBD.GetTransaccionNaturaleza(Forma.TblTransaccionPago.TxtClave.Text, True)
                    NaturalezaDetalle = Cl_FuncionesBD.GetTransaccionNaturaleza(Forma.TblTransaccionPago.TxtClave.Text, False)
                    Cl_FuncionesGenerales.CreaDetallePagosElectronicos(Documento, Transaccion, Fechas, Tercero, ValorPago, "", Forma.TblTransaccionPago.TxtClave.Text, NumeroRecibo, False, NaturalezaBanco, NaturalezaDetalle)

                    Strsql = "update TblDocPagos" & vbCrLf
                    Strsql += "Set IntPago =" & Cl_FuncionesBD.GetPagoTotalBanco(Forma.TblTransaccionPago.TxtClave.Text, NumeroRecibo) & vbCrLf
                    Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                    Strsql += "And IntTipoRecibo = '" & Forma.TblTransaccionPago.TxtClave.Text & "'" & vbCrLf
                    Strsql += "And IntRecibo = " & NumeroRecibo & vbCrLf
                    Cl_Funciones.EjecutaInstruccion(Strsql, 1)

                    If Cl_VariablesGlobales.InterfazEnlinea Then
                        Cl_Contabilizacion.Contabiliza(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Forma.TblTransaccionPago, NumeroRecibo, "", Nothing, Nothing, Nothing, Nothing, 1, 2, 1, Now.Date, 1, 0, 0, 0, 0, Nothing)
                    End If
                    Strsql = "update TblEncabezadoPagosE" & vbCrLf
                    Strsql += "Set StrTransDocPago = '" & Forma.TblTransaccionPago.TxtClave.Text & "'" & vbCrLf
                    Strsql += ",IntDocPago = " & NumeroRecibo & vbCrLf
                    Strsql += ",IntEstado = 1 " & vbCrLf
                    Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                    Strsql += "And StrIdRegistro = '" & DtPagosFacturaE.Rows(i)("StrIdRegistro").ToString & "'" & vbCrLf

                    Cl_Funciones.EjecutaInstruccion(Strsql, 1)


                End If
            Next
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Function

    Public Shared Function MarcarRegistrosProcesados(ByVal DtPagosFacturaE As DataTable) As Boolean
        Dim i As Integer
        Dim Strsql As String
        Try
            For i = 0 To DtPagosFacturaE.Rows.Count - 1
                Strsql = "update TblEncabezadoPagosE set IntEstado = 1 " & vbCrLf
                Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Strsql += "And StrIdRegistro = '" & DtPagosFacturaE.Rows(i)("StrIdRegistro").ToString & "'" & vbCrLf

                Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Next

        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Function

    Public Shared Sub LoadObjetos(ByRef PDocPago As TblDocPagos, ByRef TransaccionPagoG As TblTransacciones, ByVal PDocumento As Long, ByVal DatFecha As Date, ByVal Pstrtercero As String, ByVal PstrObservacion As String, ByVal PintPago As Double)

        Try

            Dim Caracter(0) As String
            Caracter(0) = "'"

            PDocPago.IntEmpresa = Cl_VariablesGlobales.EmpresaActual
            PDocPago.IntTipoRecibo = Forma.TblTransaccionPago.TxtClave.Text
            PDocPago.IntRecibo = PDocumento
            PDocPago.DatFecha = If(IsDate(DatFecha), DatFecha, Cl_VariablesGlobales.FechaNula)
            PDocPago.StrTercero = Pstrtercero
            PDocPago.IntVinculado = "0"
            PDocPago.StrMoneda = "0"
            PDocPago.StrObservaciones = PstrObservacion
            PDocPago.IntAno = Cl_VariablesGlobales.AgnoActual
            PDocPago.IntPeriodo = Cl_VariablesGlobales.PeriodoActual
            PDocPago.DatFechaPago = If(IsDate(DatFecha), DatFecha, Cl_VariablesGlobales.FechaNula)
            PDocPago.StrBeneficiario = Cl_FuncionesTexto.QuitaCaracteres(Cl_FuncionesBD.GetTerceroCampoString(Pstrtercero, "StrNombre") & " Nit. " & Pstrtercero, Caracter)
            PDocPago.IntPago = PintPago
            PDocPago.IntDiferencia = 0
            PDocPago.IntCaja = Cl_VariablesGlobales.NroEstacion
            PDocPago.StrParametroDoc = "0"
            PDocPago.StrVendedor = "0"
            PDocPago.IdSeguridad = New Guid()
            PDocPago.IntPosFechado = "0"
            'obtiene la información de la transacción
            Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", PDocPago.IntTipoRecibo)

            'convierte el DataTable al objeto
            TransaccionPagoG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

        Catch ex As Exception
            Throw ex
        End Try

    End Sub
    ''' <summary>
    ''' valida las reglas de grabar el documento de pago 
    ''' </summary>
    ''' <param name="respuesta"></param>
    ''' <returns></returns>
    Public Shared Function ValidacionGrabar(ByVal respuesta As Respuesta) As Boolean
        Dim retorna As Boolean
        Try


            For Each item As String In respuesta.IdRespuesta
                Select Case item
                    Case 1

                        retorna = True
                    Case 2
                        Cl_FuncionesForms.MensajeCritico("Fecha no pertenece al Periodo")
                        retorna = False

                    Case 3
                        Cl_FuncionesForms.MensajeCritico("Fecha del Documento Anterior Superior a Fecha Actual")
                        retorna = False

                    Case 4
                        Cl_FuncionesForms.MensajeCritico("Fecha del Documento diferente a Fecha Actual")
                        retorna = False

                    Case 5
                        Call Cl_Funciones.MensajePeriodoGuardado(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Cl_VariablesGlobales.IdAplicativo)
                        retorna = False

                    Case 6
                        Cl_FuncionesForms.MensajeCritico("Transaccion Inactiva")
                        Forma.TblTransaccionPago.Focus()
                        retorna = False


                    Case 18
                        Cl_FuncionesForms.MensajeCritico("Solo es permitido realizar cambios al documento Original")
                        retorna = False

                End Select
            Next


            Return retorna


        Catch ex As Exception
            Throw ex
        End Try
    End Function

#Region "Registra los pagos consultados en Factura E"

    ''' <summary>
    ''' Actualiza la tabla FacturaE con los datos de la respuesta
    ''' </summary>
    ''' <param name="Respuesta">respuesta</param>
    ''' <remarks></remarks>
    Private Shared Sub CreaListaDepagosRealizados(ByVal Respuesta As List(Of ServicioPagosElectronicos.PagoElectronicoRespuestaPorFecha))
        Dim StrSql As String = String.Empty
        Dim Registros As Integer
        Dim Guidregistro As String
        Dim Transaccion As String
        Try
            'se recorren cada una de las peticiones enviads
            For Each item As Object In Respuesta
                Dim Actualizar As Boolean = False





                StrSql = "SELECT count(*) FROM TblEncabezadoPagosE " & vbCrLf
                StrSql += "Where StrIdPlataforma = '" & item.idpago & "'" & vbCrLf
                Try
                    Registros = Cl_VariablesGlobales.RetornaSql(StrSql)
                Catch ex As Exception
                    Registros = 0
                End Try
                'se valida si el registro no existe para ingresarlo
                If Registros = 0 Then
                    If IsNothing(item.IdPago) = False Then

                        Transaccion = Cl_FuncionesBD.GetFacturaETransaccion(item.IdDocumento)
                        StrSql = "INSERT INTO TblEncabezadoPagosE ( StrIdRegistro, IntEmpresa, StrIdPlataforma,DatFecha,IntEstadoPago, StrCliente, StrTransaccionPago,IntFormaPago,  StrCodigoFranquicia,IntValorPago, IntTipoPago, StrTransDocPago, IntDocPago)" & vbCrLf
                        Guidregistro = Convert.ToString(Guid.NewGuid())
                        StrSql += " SELECT '" & Guidregistro & "'" & vbCrLf
                        StrSql += "," & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                        StrSql += ",'" & item.IdPago & "'" & vbCrLf
                        StrSql += ",'" & item.Fecha & "'" & vbCrLf
                        StrSql += ",'" & item.PagoEstado & "'" & vbCrLf
                        StrSql += ",'" & item.Identificacion & "'" & vbCrLf
                        StrSql += ",'" & item.ReferenciaCUS & "'" & vbCrLf
                        StrSql += ",'" & item.FormaPago & "'" & vbCrLf
                        StrSql += ",'" & item.Franquicia & "'" & vbCrLf
                        StrSql += "," & item.Valor & vbCrLf
                        StrSql += ",'" & PagosEnLinea.TipoPagoRecibo.ReciboCaja & "'" & vbCrLf
                        StrSql += ",'0'" & vbCrLf
                        StrSql += ",0 " & vbCrLf

                        If Cl_Funciones.EjecutaInstruccion(StrSql, 1) = "OK" Then
                            StrSql = "INSERT INTO TblDetallesPagoE (StrIdRegistro, IntEmpresa, IntTransaccion, IntDocumento, StrIdBanco, IntValorPago) "
                            StrSql += " SELECT '" & Guidregistro & "'" & vbCrLf
                            StrSql += "," & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                            StrSql += ",'" & Transaccion & "'" & vbCrLf
                            StrSql += "," & item.Documento & vbCrLf
                            StrSql += ", '0'" & vbCrLf
                            StrSql += "," & item.Valor & vbCrLf

                            Cl_Funciones.EjecutaInstruccion(StrSql, 1)
                        End If
                        'se actualiza el estdo del pago en plataforma
                        Ctl_PagosElectronicos.ActualizarEstadoPago(Cl_VariablesGlobales.StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE"), Cl_VariablesGlobales.IdNitEmpresa, item.IdRegistro)
                    Else
                        If IsNothing(item.IdPago) = False Then
                            StrSql = "Update TblEncabezadoPagosE  Set IntEstadoPago =  " & item.PagoEstado & vbCrLf
                            StrSql += "Where  StrIdPlataforma = " & item.IdPago & vbCrLf

                            Cl_Funciones.EjecutaInstruccion(StrSql, 1)
                        End If
                    End If

                Else
                    StrSql = "Update TblEncabezadoPagosE  Set IntEstado = 0" & vbCrLf
                    StrSql += "Where  StrIdPlataforma = " & item.IdPago & vbCrLf
                    StrSql += "AND StrTransDocPago = '0'" & vbCrLf
                    StrSql += "AND IntDocPago = 0" & vbCrLf

                    Cl_Funciones.EjecutaInstruccion(StrSql, 1)


                End If






            Next
            If Forma.ChkLog.Checked Then
                RegistroLog.EscribirLog(New Exception("se actualiza el estado de los documentos en tblfacturaE"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
            End If

        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try

    End Sub

#End Region



    Public Shared Sub CargarParametrosEnvio(ByVal PstrTransaccion As String)
        Try
            Ambiente = Cl_FuncionesBD.GetTransaccionCampoInteger(PstrTransaccion, "IntEstadoFacturaE")
            If Ambiente = 0 Then
                Cl_FuncionesForms.MensajeCritico("La Transacción no tiene configurada facturación electrónica")
                Exit Sub
            End If

            Cl_VariablesGlobales.StrUrlProvFacturaE = Cl_Funciones.ObtenerUrlPS(1, Ambiente)
            If Cl_VariablesGlobales.StrUrlProvFacturaE = "" Then
                If Forma.ChkLog.Checked Then
                    RegistroLog.EscribirLog(New Exception("Error al obtener la ruta del servicio"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
                End If
                Exit Sub

            Else
                If Forma.ChkLog.Checked Then
                    RegistroLog.EscribirLog(New Exception("Se obtiene la ruta del servicio"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
                End If


                'obtiene la información de la transacción
                Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", PstrTransaccion)

                'convierte el DataTable al objeto
                TransaccionG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

                If TransaccionG.IntTipoDocumentoElectronico = 0 Then
                    Cl_FuncionesForms.MensajeCritico("La Transacción no tiene configurado tipo de Documento Electrónico")
                    Exit Sub
                End If

                'Se obtiene los datos de la empresa en FE
                Try
                    DatosEmpresa = Ctl_Empresas.Obtener(Cl_VariablesGlobales.StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE"), Cl_FuncionesBD.GetEmpresaCampoString("StrNit"))
                    If Forma.ChkLog.Checked Then
                        RegistroLog.EscribirLog(New Exception("Se consulta la empresa en Plataforma"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
                    End If
                Catch ex As Exception
                    If Forma.ChkLog.Checked Then
                        RegistroLog.EscribirLog(New Exception("Error al obtener los datos de la empresa"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
                    End If
                    Dim mensaje_error As String = String.Format("Error Consultando Empresa en {0}.  {1}", Cl_VariablesGlobales.StrUrlProvFacturaE, ex.Message)

                    If ex.InnerException IsNot Nothing Then
                        mensaje_error = String.Format("{0}. {1}", mensaje_error, ex.InnerException.Message)
                    End If

                    'LogExcepcion.Guardar(New Exception(mensaje_error))
                    Throw New ApplicationException(mensaje_error, ex.InnerException)
                End Try

                If DatosEmpresa.VersionDian = 0 Then
                    Cl_FuncionesForms.MensajeCritico("No se encontró información del Facturador Electrónico")
                    Exit Sub
                ElseIf DatosEmpresa.VersionDian = 2 Then
                    'Determinar la opcion de parametros que tiene y los valores que debe llenar
                    Dim parametros As Boolean = True
                    If TransaccionG.IntSumValaTotal = 1 Then
                        If TransaccionG.IntValParametro1 = 1 And TransaccionG.IntAplicaValParametro1 = 0 Then
                            parametros = False
                        End If
                        If TransaccionG.IntValParametro2 = 1 And TransaccionG.IntAplicaValParametro2 = 0 Then
                            parametros = False
                        End If
                        If TransaccionG.IntValParametro3 = 1 And TransaccionG.IntAplicaValParametro3 = 0 Then
                            parametros = False
                        End If
                        If TransaccionG.IntValParametro4 = 1 And TransaccionG.IntAplicaValParametro4 = 0 Then
                            parametros = False
                        End If
                    End If
                    If parametros = False Then
                        Cl_FuncionesForms.MensajeCritico("La Transacción no tiene configurado los valores de los parametros correctamente ")
                        Exit Sub
                    End If
                    If TransaccionG.IntMandatario = 1 And TransaccionG.IntTerceroDet = 0 Then
                        Cl_FuncionesForms.MensajeCritico("La Transacción tiene configurado Mandatario y el Tercero del detalle no esta activo ")
                        Exit Sub
                    End If
                ElseIf DatosEmpresa.VersionDian = 1 And TransaccionG.IntTipoDocumentoElectronico = 4 Then
                    Cl_FuncionesForms.MensajeCritico("La Transacción configurada como contingencia no aplica para la version del facturador")
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
            Throw New ApplicationException("No fue posible enviar el documento")
        End Try


    End Sub

    Private Sub ElaboraPago()
        Dim FormaPago As Byte
        Dim Banco As String
        Dim Concepto
        Dim Strsql As String
        Dim mintTipoRecibo As String
        Dim MintRecibo As Long
        Dim PrIntvalor As Double
        Dim CuentaPCGA As String
        Dim CuentaNIIF As String
        Try

            'If Cl_FuncionesBD.ValidaFechaPeriodo(Me, DatFecha.EditValue, True) = False Then
            '    Exit Sub
            'End If
            If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, True) = False Then
                Exit Sub
            End If
            FormaPago = Cl_FuncionesBD.GetDefectoTabla("TblFormasdePago")
            Banco = Cl_FuncionesBD.GetDefectoTabla("TblBancos")
            Concepto = Cl_FuncionesBD.GetDefectoTabla("TblConceptosPago")
            Try
                mintTipoRecibo = TransaccionG.IntTipoReciboPago
            Catch ex As Exception
                mintTipoRecibo = ""
            End Try

            MintRecibo = Cl_FuncionesBD.GetDocPagosConsecutivo(mintTipoRecibo) + 1
            ' PrIntvalor = Cl_FuncionesBD.GetCarteraSaldo(TblTransaccion.TxtClave.Text, TxtDocumento.Text, "0", "*", "0", 0, 1)
            'PrIntvalor = Cl_FuncionesBD.GetCarteraSaldo(TblTransaccion.TxtClave.Text, TxtDocumento.Text, 1, "*", "0", 0, 1)

            CuentaPCGA = Cl_FuncionesBD.GetConceptoPagoCampoString(Concepto, "StrCuentaPCGA")
            CuentaNIIF = Cl_FuncionesBD.GetConceptoPagoCampoString(Concepto, "StrCuentaNIIF")


            If PrIntvalor <= 0 Then
                Cl_FuncionesForms.MensajeCritico("Documento sin saldo en cartera")
                Exit Sub
            Else


                Strsql = " INSERT INTO TblDocPagos ( IntEmpresa, IntTipoRecibo, IntRecibo, DatFecha, StrTercero, IntAno, IntPeriodo, DatFechaPago, StrUsuarioGra )"
                Strsql = Strsql & "  Select TblDocumentos.IntEmpresa, '" & mintTipoRecibo & "' AS Expr1, " & MintRecibo & " AS Expr2, TblDocumentos.DatFecha, TblDocumentos.StrTercero, TblDocumentos.IntAno, TblDocumentos.IntPeriodo, TblDocumentos.DatFecha, '" & Cl_VariablesGlobales.Usuario.Nombre & "' as usuario"
                Strsql = Strsql & " From TblDocumentos"
                Strsql = Strsql & " WHERE TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
                'Strsql = Strsql & " And TblDocumentos.IntTransaccion = '" & TblTransaccion.TxtClave.Text & "'"
                'Strsql = Strsql & " AND TblDocumentos.IntDocumento = " & Me.TxtDocumento.Text
                Cl_Funciones.EjecutaInstruccion(Strsql, 1)

                Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Strsql += ",'" & mintTipoRecibo & "'" & vbCrLf
                Strsql += "," & MintRecibo & vbCrLf
                Strsql += "," & Cl_FuncionesBD.GetForPagoIdRegistro(mintTipoRecibo, MintRecibo) & vbCrLf
                Strsql += "," & FormaPago & vbCrLf
                Strsql += ",'" & Banco & "'" & vbCrLf
                Strsql += ",0"

                Strsql += "," & PrIntvalor
                Strsql += ",1"

                Cl_FuncionesBD.TblForPagosInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)

                Strsql = "SELECT TblCartera.IntEmpresa" & vbCrLf
                Strsql += ", '" & mintTipoRecibo & "' AS Expr1" & vbCrLf
                Strsql += ", " & MintRecibo & " AS Expr2" & vbCrLf
                Strsql += ",ROW_NUMBER() OVER(ORDER BY TblCartera.IntEmpresa DESC) AS Row" & vbCrLf
                Strsql += ", TblCartera.IntTransaccion" & vbCrLf
                Strsql += ", TblCartera.IntDocumento" & vbCrLf
                Strsql += ", TblCartera.IntCuota" & vbCrLf
                'Strsql += ",'0'" & vbCrLf
                Strsql += ", TblCartera.StrGrupo" & vbCrLf
                Strsql += ", TblCartera.StrTipoCartera" & vbCrLf
                Strsql += ", '" & Concepto & "' AS Expr3" & vbCrLf
                Strsql += ", TblCartera.IntSaldoF" & vbCrLf
                Strsql += ", TblDocumentos.IntDocRef" & vbCrLf
                Strsql += ",tblDocumentos.strtercero" & vbCrLf
                Strsql += ",2" & vbCrLf & vbCrLf
                Strsql += ",'" & CuentaPCGA & "'" & vbCrLf & vbCrLf
                Strsql += ",'" & CuentaNIIF & "'" & vbCrLf & vbCrLf
                Strsql += ",'0'" & vbCrLf
                Strsql += ",'0'" & vbCrLf
                Strsql += ",'0'" & vbCrLf
                Strsql += ",''" & vbCrLf
                Strsql += ",0" & vbCrLf
                Strsql += ",0" & vbCrLf

                Strsql += "From QryCartera as TblCartera" & vbCrLf
                Strsql += "INNER JOIN TblDocumentos on TblCartera.IntEmpresa = TblDocumentos.IntEmpresa and TblCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblCartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
                ' Strsql += "WHERE TblCartera.IntTransaccion = '" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
                ' Strsql += "AND TblCartera.IntDocumento = " & TxtDocumento.Text & vbCrLf
                Strsql += "AND TblCartera.IntAno= " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Strsql += "AND TblCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Cl_FuncionesBD.TblDetallePagosInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)

                Dim Frm As FrmPagos
                Frm = New FrmPagos(0, "0", 0)
                'Frm.MdiParent = FrmPpalAdmin
                Frm.MdiParent = Cl_VariablesGlobales.FormaPpal
                Frm.Show()

                Frm.TxtDocumento.Enabled = True
                Frm.TblTransaccion.TxtClave.Text = mintTipoRecibo
                Frm.Transaccion_TeclaEnter(Frm.TxtDocumento)



                Frm.TxtDocumento.Text = MintRecibo
                'Frm.Documento.Focus()

                Frm.Documento_TeclaEnter(Frm.TxtDocumento)



                'FrmMPagos.TxtTipoRecibo = mintTipoRecibo
                'FrmMPagos.TxtRecibo = MintRecibo
                'FrmMPagos.TxtRecibo_KeyPress(13)
            End If
        Catch ex As Exception

        End Try

    End Sub





End Class
