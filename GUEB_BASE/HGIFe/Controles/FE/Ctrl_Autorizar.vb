Imports FworkHgi
Imports HGInetFeAPI
Imports ConexionDatosHGInet
Imports System.IO
Imports System.Runtime.Serialization
Imports System.IO.Compression
Imports System.Text.RegularExpressions
Imports DevExpress.Office.Utils
Imports LibreriaGlobalHGInet.Error
Imports [Error] = HGInetFeAPI.ServicioNotaDebito.Error
Imports LibreriaGlobalHGInet.RegistroLog
Imports System.Windows.Forms
Imports System.Threading

Public Class Ctrl_Autorizar

    Public Shared Forma As FrmAutorizar
    Public Shared RespuestaDocumento As List(Of ServicioFactura.DocumentoRespuesta) = New List(Of ServicioFactura.DocumentoRespuesta)()
    Public Shared RespuestaNotasCredito As List(Of ServicioNotaCredito.DocumentoRespuesta) = New List(Of ServicioNotaCredito.DocumentoRespuesta)()
    Public Shared RespuestaNotasDebito As List(Of ServicioNotaDebito.DocumentoRespuesta) = New List(Of ServicioNotaDebito.DocumentoRespuesta)()
    Private Shared ListaFacturaConsulta As List(Of ServicioFactura.FacturaConsulta) = New List(Of ServicioFactura.FacturaConsulta)
    Private Shared ListaNCConsulta As List(Of ServicioNotaCredito.NotaCreditoConsulta) = New List(Of ServicioNotaCredito.NotaCreditoConsulta)
    Private Shared ListaNDConsulta As List(Of ServicioNotaDebito.NotaDebitoConsulta) = New List(Of ServicioNotaDebito.NotaDebitoConsulta)
    Public Shared Ambiente As Integer
    Public Shared DatosEmpresa As ServicioEmpresas.Empresa = New ServicioEmpresas.Empresa
    Public Shared TransaccionG As TblTransacciones = New TblTransacciones
    Public Shared Crearlog As Boolean = False
    Public Shared NumF As Byte = 0

    Public Shared informe As Cl_Informes = New Cl_Informes(New Form)

    Public Sub New(ByVal form As FrmAutorizar)
        Forma = form
    End Sub

    '' <remarks></remarks>
    Private Shared Function getSHA1Hash(ByVal strSerial As String) As String

        Dim sha1Obj As New Security.Cryptography.SHA1CryptoServiceProvider
        Dim bytesToHash() As Byte = System.Text.Encoding.ASCII.GetBytes(strSerial)

        bytesToHash = sha1Obj.ComputeHash(bytesToHash)

        Dim strResult As String = ""

        For Each b As Byte In bytesToHash
            strResult += b.ToString("x2")
        Next

        Return strResult

    End Function
#Region "Datos Tercero"


    ''' <summary>
    ''' Obtiene los datos del Obigado y/o del  adquiriente para el envio a Factura Electronica
    ''' </summary>
    ''' <param name="TerceroG">TblTerceros</param>
    ''' <param name="TipoDoc">Tipo Documento: 1-Factura, 2-Nota Debito, 3-Nota Credito</param>
    ''' <returns>Objeto dinamico con la informacion del tercero</returns>
    ''' <remarks></remarks>
    Public Shared Function DatosTercero(ByVal TerceroG As TblTerceros, ByVal TipoDoc As Integer) As Object

        Dim Tercero As Object

        If TipoDoc = 1 Then
            Tercero = New ServicioFactura.Tercero()
        ElseIf TipoDoc = 2 Then
            Tercero = New ServicioNotaDebito.Tercero()
        Else
            Tercero = New ServicioNotaCredito.Tercero()
        End If


        Try
            If (TerceroG.StrTipoId = "CC" Or TerceroG.StrTipoId = "NI") Then
                'valida que la identificacion no contenga caracteres especiales
                If (LibreriaGlobalHGInet.Formato.Texto.ValidarExpresion(7, TerceroG.StrIdTercero) = False) Then
                    Dim mensaje_error As String = (String.Format("La identificación {0} no esta bien formado", TerceroG.StrIdTercero))
                    Throw New ApplicationException(mensaje_error)
                    Tercero.Identificacion = String.Empty
                    Return Tercero
                End If

                'valida que no contenga 0 al inicio
                If (LibreriaGlobalHGInet.Formato.Texto.ValidarExpresion(6, TerceroG.StrIdTercero) = False) Then
                    Dim mensaje_error As String = (String.Format("La identificacion {0} no esta bien formado", TerceroG.StrIdTercero))
                    Throw New ApplicationException(mensaje_error)
                    Tercero.Identificacion = String.Empty
                    Return Tercero
                End If

                If (TerceroG.StrTipoId <> "PA") Then
                    Dim numero_doc As Match = Regex.Match(TerceroG.StrIdTercero, "\d+")
                    Tercero.Identificacion = numero_doc.Value
                Else
                    Tercero.Identificacion = TerceroG.StrIdTercero
                End If

            Else
                Tercero.Identificacion = TerceroG.StrIdTercero
            End If


            Tercero.IdentificacionDv = TerceroG.IntDv
            Tercero.TipoIdentificacion = Cl_FuncionesBD.GetTipoDoc(TerceroG.StrTipoId)
            'Tipo de persona en el ERP 1=Natura 2=Jurido
            If TerceroG.IntTipoPersona = 1 Then
                'Tipo de persona en Fecturaciòn E 1=Jurido 2=Natura
                Tercero.TipoPersona = 2
            Else
                Tercero.TipoPersona = 1
            End If

            'Regimen de IVA para V1: 0 - Simplificado, 2 - Comun
            If TerceroG.IntRegimen = 2 Or TerceroG.IntRegimen = 4 Then
                Tercero.Regimen = 2
                Tercero.CodigoTributo = "01"
            ElseIf TerceroG.IntRegimen = 7 Then '51 - Agente retención impoconsumo de bienes inmuebles equivale en tributo a Impuesto Nacional al Consumo en V2
                Tercero.Regimen = 0
                Tercero.CodigoTributo = "04"
            Else
                Tercero.Regimen = 0
            End If

            Tercero.NombreComercial = TerceroG.StrNombreComercial

            'Regimen Fiscal: 04 - Regimen Simple, 05 - Regimen Ordinario
            Tercero.RegimenFiscal = TerceroG.IntRegimenFiscal.ToString()

            'Responsabilidades
            Dim ListaResponsabilidades As List(Of String) = New List(Of String)
            Dim RegimenIVA As DataTable = Cl_FuncionesBD.GetTabla("TblRegimenTrib", TerceroG.IntRegimen)
            Dim CodRegimenIVA As String = String.Format("{0}{1}", "O-", RegimenIVA.Rows(0)("StrCodigoDian"))
            ListaResponsabilidades.Add(CodRegimenIVA)
            If TerceroG.IntResp07 = 1 Then
                ListaResponsabilidades.Add("O-07")
                If String.IsNullOrEmpty(Tercero.CodigoTributo) Then
                    Tercero.CodigoTributo = "06"
                End If
            End If
            If TerceroG.IntResp09 = 1 Then
                ListaResponsabilidades.Add("O-09")
                If String.IsNullOrEmpty(Tercero.CodigoTributo) Then
                    Tercero.CodigoTributo = "05"
                End If
            End If
            If TerceroG.IntGranContribuyente = 1 Then
                ListaResponsabilidades.Add("O-13")
            End If
            If TerceroG.IntAutoRetenedor = 1 Then
                ListaResponsabilidades.Add("O-15")
            End If

            'Tributos
            Dim TributoTercero As DataTable = Cl_FuncionesBD.GetTabla("TblResponsabilidadesTerceros", TerceroG.StrIdTercero)
            Dim Tributo As String
            Dim i As Integer
            For i = 0 To TributoTercero.Rows.Count - 1
                Tributo = TributoTercero.Rows(i)("StrResponsabilidad")
                ListaResponsabilidades.Add(String.Format("{0}{1}", "O-", Tributo))
                'Se valida si no se lleno la propiedad tributo para que lo hago segun las responsabilidades
                If String.IsNullOrEmpty(Tercero.CodigoTributo) Then
                    Select Case Tributo
                        Case "07"
                            Tercero.CodigoTributo = "06"
                        Case "08"
                            Tercero.CodigoTributo = "21"
                        Case "09"
                            Tercero.CodigoTributo = "05"
                        Case "33"
                            Tercero.CodigoTributo = "04"
                        Case "46"
                            Tercero.CodigoTributo = "01"
                    End Select
                End If
            Next i
            Tercero.Responsabilidades = ListaResponsabilidades
            'Si ninguna de las opciones llenan la propiedad se pone IVA por Defecto.
            If String.IsNullOrEmpty(Tercero.CodigoTributo) Then
                Tercero.CodigoTributo = "01"
            End If

            'obtiene la información de la cuidad
            Dim Ciudad As DataTable = Cl_FuncionesBD.GetTabla("TblCiudades", TerceroG.StrCiudad)
            'convierte el DataTable al objeto
            Dim CiudadG As TblCiudades = Ciudad.DataTableToList(Of TblCiudades)().FirstOrDefault()

            If (CiudadG.StrCodigoPaisIso.Equals("CO")) Then
                Tercero.CodigoDepartamento = CiudadG.StrDepartamento
                Tercero.Departamento = Cl_FuncionesBD.GetCampoTablaString("Tbldepartamento", "strDescripcion", " where stridCodigo = " & CiudadG.StrDepartamento)
                Tercero.CodigoCiudad = CiudadG.StrDivipola
                Tercero.Ciudad = Cl_FuncionesBD.GetCampoTablaString("TblDivipola", "strDescripcion", " where stridCodigo = " & CiudadG.StrDivipola)
            Else
                Tercero.CodigoDepartamento = String.Empty
                Tercero.Departamento = String.Empty
                Tercero.CodigoCiudad = String.Empty
                Tercero.Ciudad = CiudadG.StrDescripcion
            End If


            Tercero.CodigoPostal = TerceroG.StrCodPostal
            Tercero.Direccion = TerceroG.StrDireccion
            Tercero.Telefono = TerceroG.StrTelefono
            Tercero.Email = TerceroG.StrMailFE
            Tercero.PaginaWeb = TerceroG.StrWeb
            Tercero.CodigoPais = CiudadG.StrCodigoPaisIso
            Tercero.RazonSocial = TerceroG.StrNombre
            Tercero.PrimerApellido = TerceroG.StrApellido1
            Tercero.SegundoApellido = TerceroG.StrApellido2
            Tercero.PrimerNombre = TerceroG.StrNombre1
            Tercero.SegundoNombre = TerceroG.StrNombre2

            If (TerceroG.StrActividadEco <> "0" And TerceroG.StrActividadEco <> "01") Then
                Tercero.ActividadEconomica = TerceroG.StrActividadEco
            End If

        Catch ex As Exception
            Dim mensaje_error As String = String.Format("Información del tercero {0} presenta inconsistencia. {1}", TerceroG.StrIdTercero, ex.Message)

            If ex.InnerException IsNot Nothing Then
                mensaje_error = String.Format("{0}. {1}", mensaje_error, ex.InnerException.Message)
            End If

            Throw New ApplicationException(mensaje_error, ex.InnerException)

        End Try

        Return Tercero

    End Function
    ''' <summary>
    ''' Nit del tercero
    ''' </summary>
    ''' <param name="PTercero"></param>
    ''' <returns></returns>
    Public Shared Function ObternerDatosTblTerceros(ByVal PTercero As String) As TblTerceros

        'obtiene la información del Tercero
        Dim TTercero As DataTable = Cl_FuncionesBD.GetTabla("TblTerceros", PTercero)
        Dim TerceroG As TblTerceros = Nothing
        If TTercero.Rows.Count > 0 Then
            'convierte el DataTable al objeto
            TerceroG = TTercero.DataTableToList(Of TblTerceros)().FirstOrDefault()
            Return TerceroG
        Else
            Cl_FuncionesForms.MensajeCriticoOk("El tercero " & PTercero & " No se encuentra creado en el sistema")

            Return TerceroG
        End If
    End Function
#End Region

#Region "Detalle Documento"

    ''' <summary>
    ''' Llena la lista de detalle del documento
    ''' </summary>
    ''' <param name="DocumentoG">Tbl del documento que se esta enviando</param>
    ''' <param name="CalculoIVA">Opcion del Calculo de IVA en el Detalle: 0 - IVA, 1 - Excento, 2 - Excluido</param>
    ''' <param name="TransaccionG">Tbl de la Transaccion en la que se hizo el documento</param>
    ''' <param name="TipoDoc">Tipo del documento a Enviar: 1 - Factura, 2 - Nota Debito, 3 - Nota Credito</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function LlenarListaDetalleDoc(ByRef DocumentoG As TblDocumentos, ByVal CalculoIVA As Integer, ByVal TransaccionG As TblTransacciones, ByVal TipoDoc As Integer) As Object
        Dim strsql As String
        Dim dt As DataTable = New DataTable()
        Dim SqlFacturacionE As Cl_EjecutarSQL = New Cl_EjecutarSQL()
        Dim ListaDetalleDoc As Object
        Dim intManejaInteres As Byte
        Dim BolAgrupadetalle As Boolean
        Dim CamposAdicionales As Boolean

        If TipoDoc = 1 Then
            ListaDetalleDoc = New List(Of ServicioFactura.DocumentoDetalle)
        ElseIf TipoDoc = 2 Then
            ListaDetalleDoc = New List(Of ServicioNotaDebito.DocumentoDetalle)
        Else
            ListaDetalleDoc = New List(Of ServicioNotaCredito.DocumentoDetalle)
        End If
        'se consulta para saber el manejo del interes
        Cl_FuncionesBD.GetParInteres(DocumentoG.IntTransaccion, intManejaInteres, 0)
        Dim i As Integer = 0
        Try
            'valida si agrupa el detalle
            If Cl_FuncionesBD.GetTransaccionCampoByte(DocumentoG.IntTransaccion, "IntAgrupaDetalle") = 0 Then

                strsql = "SELECT  ROW_NUMBER() OVER(ORDER BY strproducto DESC) AS Codigo," & vbCrLf
                strsql += "TblDetalleDocumentos.StrProducto AS ProductoCodigo," & vbCrLf
                strsql += "TblProductos.StrDescripcion AS ProductoNombre," & vbCrLf
                strsql += "TblProductos.Strauxiliar AS CodigoEAN," & vbCrLf
                strsql += "TblProductos.IntAIU AS AIU," & vbCrLf
                strsql += "TblProductos.StrProductoPpal AS ProductoPpal," & vbCrLf
                strsql += "TblUnidades.StrCodigoDIAN AS UndDian," & vbCrLf
                strsql += "TblDetalleDocumentos.StrDescripcion1 AS ProductoDescripcion," & vbCrLf
                If TransaccionG.IntValidaCantidadFactor = 1 Then
                    'se valida si el factor en el documento es cero para que tome  la cantidad
                    strsql += "case When  TblDetalleDocumentos.IntFactor = 0 Then TblDetalleDocumentos.IntCantidadDoc else TblDetalleDocumentos.IntFactor End  AS Cantidad, " & vbCrLf
                    If TransaccionG.IntGratis = 0 Then
                        strsql += "Case When TblDetalleDocumentos.IntFactor <> 0 then  TblDetalleDocumentos.IntValorTotal / TblDetalleDocumentos.IntFactor
                                     when TblDetalleDocumentos.IntCantidadDoc = 0 then 0 else TblDetalleDocumentos.IntValorTotal / TblDetalleDocumentos.IntCantidadDoc  end AS ValorUnitario,  " & vbCrLf
                    Else
                        strsql += "Case When TblDetalleDocumentos.IntFactor <> 0 then  TblDetalleDocumentos.IntVlrBaseImpto / TblDetalleDocumentos.IntFactor
                                     when TblDetalleDocumentos.IntCantidadDoc = 0 then 0 else TblDetalleDocumentos.IntVlrBaseImpto / TblDetalleDocumentos.IntCantidadDoc  end AS ValorUnitario,  " & vbCrLf
                    End If
                Else
                    strsql += "TblDetalleDocumentos.IntCantidadDoc AS Cantidad, " & vbCrLf
                    If TransaccionG.IntGratis = 0 Then
                        strsql += "Case When TblDetalleDocumentos.IntCantidadDoc=0 then 0 else TblDetalleDocumentos.IntValorTotal / TblDetalleDocumentos.IntCantidadDoc end AS ValorUnitario, " & vbCrLf
                    Else
                        strsql += "Case When TblDetalleDocumentos.IntCantidadDoc=0 then 0 else (Case When TblDetalleDocumentos.IntGratis=0 then TblDetalleDocumentos.IntValorTotal / TblDetalleDocumentos.IntCantidadDoc
									else TblDetalleDocumentos.IntVlrBaseImpto / TblDetalleDocumentos.IntCantidadDoc end) end AS ValorUnitario, " & vbCrLf
                    End If

                End If

                If TransaccionG.IntLote = 1 Then
                    strsql += "TblDetalleDocumentos.StrLote AS Lote," & vbCrLf
                    CamposAdicionales = True
                End If

                If TransaccionG.IntManSerie = 1 And TransaccionG.IntIncrementaSerie = 0 Then
                    strsql += "TblDetalleDocumentos.StrSerie AS Serie," & vbCrLf
                    CamposAdicionales = True
                End If

                If TransaccionG.IntManSerie1 = 1 Then
                    strsql += "TblDetalleDocumentos.StrSerie1 AS Serie1," & vbCrLf
                    CamposAdicionales = True
                End If

                If TransaccionG.IntManSerie2 = 1 Then
                    strsql += "TblDetalleDocumentos.StrSerie2 AS Serie2," & vbCrLf
                    CamposAdicionales = True
                End If

                If TransaccionG.IntManSerie3 = 1 Then
                    strsql += "TblDetalleDocumentos.StrSerie3 AS Serie3," & vbCrLf
                    CamposAdicionales = True
                End If

                If TransaccionG.IntGratis = 1 Then
                    strsql += "TblDetalleDocumentos.IntGratis As Gratis," & vbCrLf
                    CamposAdicionales = True
                End If

                If TransaccionG.IntColor = 1 Then
                    strsql += "TblDetalleDocumentos.StrColor As Color," & vbCrLf
                    CamposAdicionales = True
                End If

                If TransaccionG.IntTalla = 1 Then
                    strsql += "TblDetalleDocumentos.StrTalla As Talla," & vbCrLf
                    CamposAdicionales = True
                End If

                strsql += "TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento AS ValorSubTotal," & vbCrLf
                strsql += "(select TblImpuesto1.intValor  from TblProductos i inner join TblImpuesto1 ON i.IntImpuesto1 = TblImpuesto1.IntIdCodigo where StrIdProducto = TblProductos.StrIdProducto) * 100 AS ImpconsumoPorcentaje," & vbCrLf
                strsql += "TblDetalleDocumentos.IntVrImpuesto1 AS ValorImpuestoConsumo,  " & vbCrLf
                strsql += "case when tblterceros.IntContratoEstabilidad = 0 then  TblIvas.intValor * 100 else  TblIvas.intValor2 * 100 end AS IvaPorcentaje, " & vbCrLf
                strsql += "TblDetalleDocumentos.IntValorIva AS IvaValor, " & vbCrLf
                If TransaccionG.IntGratis = 0 Then
                    strsql += "Case When TblDetalleDocumentos.IntReteFte=0 then 0 else ROUND(TblDetalleDocumentos.IntReteFte / (TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento), 3) * 100 end AS ReteFuentePorcentaje, " & vbCrLf
                Else
                    strsql += "Case When TblDetalleDocumentos.IntReteFte=0 then 0 else (Case When TblDetalleDocumentos.IntGratis=0 then ROUND(TblDetalleDocumentos.IntReteFte / (TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento), 3) * 100 
								else ROUND(TblDetalleDocumentos.IntReteFte / (TblDetalleDocumentos.IntVlrBaseImpto - TblDetalleDocumentos.IntValorDescuento), 3) * 100 end) 
								end AS ReteFuentePorcentaje," & vbCrLf
                End If
                strsql += "TblDetalleDocumentos.IntReteFte as ReteFuenteValor, " & vbCrLf
                strsql += "TblDetalleDocumentos.IntPorDescuento * 100 as DescuentoPorcentaje, " & vbCrLf
                strsql += "TblDetalleDocumentos.IntValorDescuento As DescuentoValor, " & vbCrLf
                strsql += "TblDetalleDocumentos.IntVlrBaseImpto As VlrBaseImpto, " & vbCrLf
                strsql += "TblDetalleDocumentos.StrTercero As TerceroDet ," & vbCrLf
                strsql += "TblDetalleDocumentos.IntBienCubierto As BienCubierto " & vbCrLf

                strsql += "FROM   TblDetalleDocumentos" & vbCrLf
                strsql += "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto " & vbCrLf
                strsql += "INNER JOIN  TblIvas ON TblProductos.IntIva = TblIvas.IntIdIva" & vbCrLf
                strsql += "INNER JOIN  TblUnidades ON TblProductos.StrUnidad = TblUnidades.StrIdUnidad" & vbCrLf
                strsql += "INNER JOIN  Tblterceros On TblTerceros.StrIdTercero =  '" & DocumentoG.StrTercero & "'" & vbCrLf

                strsql += "Where TblDetalleDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                strsql += "And (TblDetalleDocumentos.IntTransaccion = '" & DocumentoG.IntTransaccion & "')" & vbCrLf
                strsql += " AND (TblDetalleDocumentos.IntDocumento = " & DocumentoG.IntDocumento & ")" & vbCrLf
                'si es 1 es porque no va a sumar en el detalle el interés y se excluye
                If intManejaInteres = 1 Then
                    strsql += "And TblProductos.StrTipo <> '2'" & vbCrLf
                End If
                'si es ph valida que no se tenga el porducto marcado como incentivo y se excluye
                If Cl_VariablesGlobales.IntPersonalizacion = Cl_VariablesGlobales._IntPersonalizacion.PH Then
                    strsql += "And TblProductos.IntIncentivo =0" & vbCrLf
                End If
            Else
                BolAgrupadetalle = True
                strsql = "SELECT ROW_NUMBER() OVER(ORDER BY TblProductos.StrProductoPpal DESC) AS Codigo, " & vbCrLf
                strsql += "TblProductos.StrProductoPpal AS ProductoCodigo," & vbCrLf
                strsql += "Min(TblProductos.Strauxiliar) AS CodigoEAN," & vbCrLf
                strsql += "Min(TblUnidades.StrCodigoDIAN) AS UndDian," & vbCrLf
                strsql += "Min(TblProductos.IntAIU) AS AIU," & vbCrLf
                strsql += "(select a.StrDescripcion from TblProductos a" & vbCrLf
                strsql += "where StrIdProducto = StrProductoPpal" & vbCrLf
                strsql += "and  StrProductoPpal = TblProductos.StrProductoPpal) ProductoNombre," & vbCrLf
                strsql += "Case When min(TblDetalleDocumentos.StrProducto)<>min(TblProductos.StrProductoPpal) then null else min(TblDetalleDocumentos.StrDescripcion1)  end AS ProductoDescripcion," & vbCrLf
                strsql += "sum(TblDetalleDocumentos.IntCantidadDoc) AS Cantidad, " & vbCrLf
                strsql += "Case When sum(TblDetalleDocumentos.IntCantidadDoc)=0 then 0 else sum(TblDetalleDocumentos.IntValorTotal) / sum(TblDetalleDocumentos.IntCantidadDoc) end AS ValorUnitario, " & vbCrLf
                strsql += "Round(Round(sum(TblDetalleDocumentos.IntValorTotal) / sum(TblDetalleDocumentos.IntCantidadDoc),2) * sum(TblDetalleDocumentos.IntCantidadDoc) - sum(TblDetalleDocumentos.IntValorDescuento),2) AS ValorSubTotal," & vbCrLf
                strsql += "(select TblImpuesto1.intValor from TblProductos i inner join TblImpuesto1 ON i.IntImpuesto1 = TblImpuesto1.IntIdCodigo where StrIdProducto = StrProductoPpal and  StrProductoPpal = TblProductos.StrProductoPpal) * 100 AS ImpconsumoPorcentaje," & vbCrLf
                strsql += "sum(TblDetalleDocumentos.IntVrImpuesto1) AS ValorImpuestoConsumo," & vbCrLf
                strsql += "(select TblIvas.intValor from TblProductos a inner join TblIvas ON a.IntIva = TblIvas.IntIdIva  where StrIdProducto = StrProductoPpal and  StrProductoPpal = TblProductos.StrProductoPpal) * 100 AS IvaPorcentaje," & vbCrLf
                strsql += "sum(TblDetalleDocumentos.IntValorIva) AS IvaValor," & vbCrLf
                strsql += "Case When sum(TblDetalleDocumentos.IntReteFte)=0 then 0 else ROUND(sum(TblDetalleDocumentos.IntReteFte) / (sum(TblDetalleDocumentos.IntValorTotal) - sum(TblDetalleDocumentos.IntValorDescuento)), 4) * 100 end AS ReteFuentePorcentaje," & vbCrLf
                strsql += "sum(TblDetalleDocumentos.IntReteFte) as ReteFuenteValor," & vbCrLf
                strsql += "case when sum(TblDetalleDocumentos.IntValorDescuento) = 0 then 0 else (sum(TblDetalleDocumentos.IntValorDescuento) / sum(TblDetalleDocumentos.IntValorTotal)) * 100 end as DescuentoPorcentaje, " & vbCrLf
                strsql += "sum(TblDetalleDocumentos.IntValorDescuento) As DescuentoValor, " & vbCrLf
                strsql += "Min(TblDetalleDocumentos.StrTercero) As TerceroDet , " & vbCrLf
                strsql += "Min(TblDetalleDocumentos.IntBienCubierto) As  BienCubierto " & vbCrLf

                strsql += "FROM   TblDetalleDocumentos" & vbCrLf
                strsql += "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
                strsql += "INNER JOIN  TblIvas ON TblProductos.IntIva = TblIvas.IntIdIva" & vbCrLf
                strsql += "INNER JOIN TblImpuesto1 ON TblProductos.IntImpuesto1 = TblImpuesto1.IntIdCodigo" & vbCrLf
                strsql += "INNER JOIN  TblUnidades ON TblProductos.StrUnidad = TblUnidades.StrIdUnidad" & vbCrLf

                strsql += "Where TblDetalleDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                strsql += "And (TblDetalleDocumentos.IntTransaccion = '" & DocumentoG.IntTransaccion & "')" & vbCrLf
                strsql += " AND (TblDetalleDocumentos.IntDocumento = " & DocumentoG.IntDocumento & ")" & vbCrLf
                'si es 1 es porque no va a sumar en el detalle el interés y se excluye
                If intManejaInteres = 1 Then
                    strsql += "And TblProductos.StrTipo <> '2'" & vbCrLf
                End If
                'si es ph valida que no se tenga el porducto marcado como incentivo y se excluye
                If Cl_VariablesGlobales.IntPersonalizacion = Cl_VariablesGlobales._IntPersonalizacion.PH Then
                    strsql += "And TblProductos.IntIncentivo =0" & vbCrLf
                End If
                strsql += "Group by TblProductos.StrProductoPpal" & vbCrLf

            End If

            dt = SqlFacturacionE.SelectSqlDataSet(strsql, "TB1").Tables("TB1")
            Dim Detalledoc As Object
            If Crearlog Then
                RegistroLog.EscribirLog(New Exception("Se consulta el detalle del documento"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
            End If
            If dt.Rows.Count = 0 Then
                Throw New ApplicationException("No se encontro items en el detalle")
            End If

            For i = 0 To dt.Rows.Count - 1


                If TipoDoc = 1 Then
                    Detalledoc = New ServicioFactura.DocumentoDetalle()
                ElseIf TipoDoc = 2 Then
                    Detalledoc = New ServicioNotaDebito.DocumentoDetalle()
                Else
                    Detalledoc = New ServicioNotaCredito.DocumentoDetalle()
                End If

                Detalledoc.Codigo = dt.Rows(i)("Codigo")
                Detalledoc.ProductoCodigo = dt.Rows(i)("ProductoCodigo")
                Detalledoc.ProductoNombre = dt.Rows(i)("ProductoNombre")
                'validacion para manejo de dia sin IVA
                Try
                    If dt.Rows(i)("BienCubierto") = 1 Then
                        Detalledoc.ProductoDescripcion = "Bienes Cubiertos"
                    Else
                        Try
                            Detalledoc.ProductoDescripcion = dt.Rows(i)("ProductoDescripcion")
                        Catch ex As Exception
                            Detalledoc.ProductoDescripcion = ""
                        End Try
                    End If

                Catch ex As Exception
                    Detalledoc.ProductoDescripcion = ""
                End Try


                If DatosEmpresa.VersionDian = 2 Then
                    Try
                        Detalledoc.UnidadCodigo = dt.Rows(i)("UndDian")
                    Catch ex As Exception
                        Detalledoc.UnidadCodigo = ""
                    End Try

                End If

                Detalledoc.Cantidad = Decimal.Round(dt.Rows(i)("Cantidad"), Cl_VariablesGlobales.DecimalesCantidad)
                Detalledoc.ValorUnitario = Decimal.Round(dt.Rows(i)("ValorUnitario"), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)

                Dim bolsa = dt.Rows(i)("AIU")
                If bolsa = 4 And Detalledoc.ValorUnitario = 0 Then
                    Detalledoc.ProductoGratis = True
                    Detalledoc.ProductoGratisPrecioRef = "03"
                End If

                Detalledoc.Aiu = dt.Rows(i)("AIU")
                If Detalledoc.Aiu = 2 Then

                    If String.IsNullOrEmpty(Detalledoc.ProductoDescripcion) Then
                        Detalledoc.ProductoDescripcion = "Contrato de AIU por concepto de :"
                    Else
                        Detalledoc.ProductoDescripcion = String.Format("Contrato de AIU por concepto de :{0}", dt.Rows(i)("ProductoDescripcion"))
                    End If

                End If

                If TransaccionG.IntGratis <> 0 Then
                    Dim gratis = dt.Rows(i)("Gratis")
                    If gratis = True Then
                        Detalledoc.ProductoGratis = True
                        Detalledoc.ProductoGratisPrecioRef = "01"
                    End If
                End If

                Detalledoc.ValorSubtotal = Decimal.Round(dt.Rows(i)("ValorSubTotal"), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
                'Si es forma AIU pero el Valor1 no suma al subtotal se le resta este al detalle para que el valor coincida con el subtotal del encabezado
                If TransaccionG.IntValParametro1 = 1 And TransaccionG.IntAplicaValParametro1 = 99 And TransaccionG.IntSumValaTotal = 0 Then
                    If TransaccionG.IntPorOrigen1 = 0 Then
                        Detalledoc.ValorSubtotal = Decimal.Round(Detalledoc.ValorSubtotal - (Detalledoc.ValorSubtotal * TransaccionG.IntPorValParametro1), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
                        Detalledoc.ValorUnitario = Decimal.Round(Detalledoc.ValorUnitario - (Detalledoc.ValorUnitario * TransaccionG.IntPorValParametro1), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
                    Else 'if (Cl_FuncionesBD.GetProductoCampoDouble(Detalledoc.ProductoCodigo,"IntPorcentaje") > 0)
                        Dim porcentaje_producto = Decimal.Round(Cl_FuncionesBD.GetProductoCampoDouble(Detalledoc.ProductoCodigo, "IntPorcentaje"), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
                        If porcentaje_producto > 0 Then
                            Detalledoc.ValorSubtotal = Decimal.Round(Detalledoc.ValorSubtotal - (Detalledoc.ValorSubtotal * porcentaje_producto), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
                            Detalledoc.ValorUnitario = Decimal.Round(Detalledoc.ValorUnitario - (Detalledoc.ValorUnitario * porcentaje_producto), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
                        End If
                    End If

                End If
                Detalledoc.ImpoConsumoPorcentaje = Decimal.Round(dt.Rows(i)("ImpconsumoPorcentaje"), 2, MidpointRounding.AwayFromZero)
                Detalledoc.ValorImpuestoConsumo = Decimal.Round(dt.Rows(i)("ValorImpuestoConsumo"), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
                Detalledoc.IvaValor = Decimal.Round(dt.Rows(i)("IvaValor"), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
                If Detalledoc.IvaValor > 0 Then
                    Detalledoc.IvaPorcentaje = Decimal.Round(dt.Rows(i)("IvaPorcentaje"), 2, MidpointRounding.AwayFromZero)
                    If BolAgrupadetalle Then
                        Detalledoc.IvaValor = Detalledoc.ValorSubtotal * (Detalledoc.IvaPorcentaje / 100)
                        Detalledoc.IvaValor = Decimal.Round(Detalledoc.IvaValor, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
                    End If
                Else
                    Detalledoc.IvaPorcentaje = Decimal.Round(0, 2)
                End If
                If DocumentoG.IntRetFte > 0 Then
                    Detalledoc.ReteFuentePorcentaje = Decimal.Round(dt.Rows(i)("ReteFuentePorcentaje"), 2, MidpointRounding.AwayFromZero)
                    Detalledoc.ReteFuenteValor = Decimal.Round(dt.Rows(i)("ReteFuenteValor"), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
                Else
                    Detalledoc.ReteFuentePorcentaje = Decimal.Round(0, 2)
                    Detalledoc.ReteFuenteValor = Decimal.Round(0, TransaccionG.IntDecimalesDet)
                End If

                Detalledoc.DescuentoPorcentaje = Decimal.Round(dt.Rows(i)("DescuentoPorcentaje"), 6)
                Detalledoc.DescuentoValor = Decimal.Round(dt.Rows(i)("DescuentoValor"), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
                Try
                    Detalledoc.ProductoCodigoEAN = dt.Rows(i)("CodigoEAN")
                Catch ex As Exception
                    Detalledoc.ProductoCodigoEAN = ""
                End Try

                If CamposAdicionales Then
                    Campos_Adicionales(Detalledoc, TipoDoc, dt, i)
                End If



                Detalledoc.CalculaIVA = CalculoIVA

                'se valida si la transaccion tiene marcado que maneja mandatario
                If TransaccionG.IntMandatario = 1 Then
                    'Si el tercero del Detalle es diferente de cero se llena la informacion del Mandantario
                    If (dt.Rows(i)("TerceroDet") <> 0) Then
                        'se obtiene la tabla de tercero con los datos del Mandatario a facturar
                        Dim TerceroMandatario As TblTerceros = ObternerDatosTblTerceros(Cl_FuncionesBD.GetEmpresaCampoString(dt.Rows(i)("TerceroDet")))
                        Dim Tercero As Object = DatosTercero(TerceroMandatario, TipoDoc)
                        If Tercero.Identificacion <> "" Then
                            Detalledoc.DatosMandatario = Tercero
                        End If
                    End If
                End If

                ListaDetalleDoc.Add(Detalledoc)

            Next
            If Crearlog Then
                RegistroLog.EscribirLog(New Exception("Se llena el detalle del documento"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
            End If
            'Se hace validacion si se maneja el Val1 para el calculo de AIU
            If TransaccionG.IntValParametro1 = 1 And TransaccionG.IntAplicaValParametro1 = 99 Then

                If TipoDoc = 1 Then
                    Dim Detalle As ServicioFactura.DocumentoDetalle = New ServicioFactura.DocumentoDetalle()
                    Detalledoc = Detalle
                ElseIf TipoDoc = 2 Then
                    Dim Detalle As ServicioNotaDebito.DocumentoDetalle = New ServicioNotaDebito.DocumentoDetalle()
                    Detalledoc = Detalle
                Else
                    Dim Detalle As ServicioNotaCredito.DocumentoDetalle = New ServicioNotaCredito.DocumentoDetalle()
                    Detalledoc = Detalle
                End If

                Detalledoc.Codigo = ListaDetalleDoc.Count + 1
                Detalledoc.ProductoCodigo = "AIU"
                Detalledoc.ProductoNombre = "Utilidad AIU"

                Detalledoc.Cantidad = 1
                Detalledoc.ValorUnitario = Decimal.Round(DocumentoG.IntValorPar1, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
                Detalledoc.ValorSubtotal = Decimal.Round(DocumentoG.IntValorPar1, TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero)
                Detalledoc.ImpoConsumoPorcentaje = Decimal.Round(0, 2)
                Detalledoc.ValorImpuestoConsumo = Decimal.Round(0, 2)
                Detalledoc.IvaPorcentaje = Decimal.Round((Convert.ToDecimal(Cl_VariablesGlobales.TarIvaTarifa * 100)), TransaccionG.IntDecimalesDet, MidpointRounding.AwayFromZero) + 0.00D
                Detalledoc.IvaValor = Decimal.Round((Convert.ToDecimal(Cl_FuncionesBD.getIvaGeneral(DocumentoG.IntTransaccion, DocumentoG.StrTercero, DocumentoG.IntValorPar1))), 2, MidpointRounding.AwayFromZero) + 0.00D
                Detalledoc.ReteFuentePorcentaje = Decimal.Round(0, 2)
                Detalledoc.ReteFuenteValor = Decimal.Round(0, 2)
                Detalledoc.DescuentoPorcentaje = Decimal.Round(0, 2)
                Detalledoc.DescuentoValor = Decimal.Round(0, 2)
                Detalledoc.UnidadCodigo = "94"
                Try
                    Detalledoc.ProductoCodigoEAN = ""
                Catch ex As Exception
                    Detalledoc.ProductoCodigoEAN = ""
                End Try

                If (TransaccionG.IntSumValaTotal = 1) Then
                    DocumentoG.IntSubtotal += Detalledoc.ValorSubtotal
                End If


                Detalledoc.Aiu = 1
                Detalledoc.CalculaIVA = CalculoIVA
                Detalledoc.OcultarItem = 1

                ListaDetalleDoc.Add(Detalledoc)

            End If


        Catch ex As Exception
            If Crearlog Then
                RegistroLog.EscribirLog(New Exception("Error en el detalle del documento. Proceso LlenarListaDetalleDo " & ex.Message), MensajeCategoria.Conexion, MensajeTipo.Error, MensajeAccion.creacion)
            End If
            Throw New ApplicationException(String.Format("El detalle del documento es inválido.{0}", ex.Message))
        End Try

        Return ListaDetalleDoc
    End Function
#End Region

#Region "Actualización FacturaE"

    ''' <summary>
    ''' Actualiza la tabla FacturaE con los datos de la respuesta
    ''' </summary>
    ''' <param name="Respuesta">respuesta</param>
    ''' <remarks></remarks>
    Private Shared Sub ActualizarFacturaE(ByVal Respuesta As Object, ByVal PstrTransaccion As String)
        Dim StrSql As String = String.Empty
        Try

            For Each item As Object In Respuesta
                Dim Actualizar As Boolean = False

                Dim FacturaE As DataTable = Cl_FuncionesBD.GetTabla("TblFacturaE", PstrTransaccion, item.Documento)

                Try
                    If (DatosEmpresa.VersionDian = 1) Then
                        If item.IdProceso > 2 Then
                            Actualizar = True
                        End If
                    Else
                        If (item.IdProceso > 2 And item.IdProceso < 92) And item.CodigoRegistro.ToString() = FacturaE.Rows(0)("IdSeguridad").ToString() Then
                            Actualizar = True
                        Else
                            If item.IdProceso > 94 And item.CodigoRegistro.ToString() = FacturaE.Rows(0)("IdSeguridad").ToString() Then
                                Actualizar = True
                            End If
                        End If
                    End If

                    If Actualizar = False Then
                        StrSql = "Update TblFacturaE" & vbCrLf

                        If IsNothing(item.Error) Then
                            If item.IdProceso = 94 Then
                                Actualizar = True
                                StrSql += "set IntProceso = " & item.IdProceso & vbCrLf
                            End If
                        Else
                            Actualizar = True
                            item.Error.Mensaje = item.Error.Mensaje.Replace("'", "")
                            StrSql += "Set StrMensaje ='" & item.Error.Mensaje & "'" & vbCrLf
                            If item.IdProceso = 94 Or Cl_FuncionesBD.GetFacturaECampoString(PstrTransaccion, item.Documento, "IntProceso") = 94 Then
                                StrSql += ",IntProceso = " & item.IdProceso & vbCrLf
                            End If
                        End If
                    Else
                        StrSql = "Update TblFacturaE" & vbCrLf
                        StrSql += "Set DatFechaEnvio ='" & item.FechaRecepcion & "'" & vbCrLf
                        StrSql += ",DatFechaProceso ='" & item.FechaUltimoProceso & "'" & vbCrLf
                        StrSql += ",StrFacturaEGuid ='" & item.IdDocumento & "'" & vbCrLf
                        StrSql += ",IntProceso = " & item.IdProceso & vbCrLf
                        StrSql += ",IntEstado = " & item.IdEstado & vbCrLf
                        StrSql += ",StrProcesoDes ='" & item.DescripcionProceso & "'" & vbCrLf
                        StrSql += ",IntAceptacionAdquiriente =" & item.Aceptacion & vbCrLf
                        StrSql += ",StrMotivoRechazo ='" & item.MotivoRechazo & "'" & vbCrLf
                        StrSql += ",StrRutaXML ='" & item.UrlXmlUbl & "'" & vbCrLf
                        StrSql += ",StrRutaPDF ='" & item.UrlPdf & "'" & vbCrLf
                        StrSql += ",StrUrlAnexos ='" & item.UrlAnexo & "'" & vbCrLf

                        Try
                            StrSql += ",IntVersionFe =" & item.IdVersionDian & vbCrLf
                        Catch ex As Exception

                        End Try


                        If Not String.IsNullOrEmpty(item.UrlAuditoria) Then
                            StrSql += ",StrUrlAuditoria ='" & item.UrlAuditoria & "'" & vbCrLf
                        End If
                        StrSql += ",IntProcesoFinalizado =" & item.ProcesoFinalizado & vbCrLf
                        If Not IsNothing(item.Error.Mensaje) And item.IdProceso <> 90 Then
                            If item.IdProceso > 5 Then
                                StrSql += ",StrMensaje = ' ' " & vbCrLf
                            Else
                                item.Error.Mensaje = item.Error.Mensaje.Replace("'", "")
                                StrSql += ",StrMensaje ='" & item.Error.Mensaje & "'" & vbCrLf
                            End If
                        Else

                            StrSql += ",StrMensaje ='Respuesta DIAN: " & item.EstadoDian.Descripcion & " - Cod. " & item.EstadoDian.CodigoRespuesta & "'" & vbCrLf
                        End If
                    End If
                Catch ex As Exception

                End Try

                StrSql += "From TblFacturaE" & vbCrLf
                StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrSql += "And InTtransaccion ='" & PstrTransaccion & "'" & vbCrLf
                StrSql += "And IntDocumento =" & item.Documento & vbCrLf

                If Actualizar = True Then
                    Cl_Funciones.EjecutaInstruccion(StrSql, 1)
                End If


                'If item.IdProceso > 0 Then
                '    'asigna el valor 1 en el campo impresiones de la transacción
                '    Cl_FuncionesBD.SetDocumentoCampoInteger(PstrTransaccion, item.Documento, "Impresiones", Cl_FuncionesBD.GetDocumentoCampoInteger(PstrTransaccion, item.Documento, "Impresiones") + 1)
                'End If
            Next
            If Crearlog Then
                RegistroLog.EscribirLog(New Exception("se actualiza el estado de los documentos en tblfacturaE"), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.creacion)
            End If

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)

        End Try

    End Sub
    ''' <summary>
    ''' Actualiza el esatdo de las facturas en tblfactura  al estado 94 ya sea antes del envio o si no hay respuesta
    ''' </summary>
    ''' <param name="ListaFacturaE">lista de factura E</param>
    ''' <param name="Mensaje">Mensaje que se mostrará</param>
    ''' <param name="PstrTransaccion">Codigo de la transaccion</param>
    Private Shared Sub ActualizaEstadoAntesDeEnvioDian(ByVal ListaFacturaE As List(Of ServicioFactura.Factura), ByVal Mensaje As String, ByVal PstrTransaccion As String)
        Dim ObjetoRespuestaDoc As Object
        Try
            For Each item As ServicioFactura.Factura In ListaFacturaE

                Dim respuesta As ServicioFactura.DocumentoRespuesta = New ServicioFactura.DocumentoRespuesta
                respuesta.Documento = item.Documento
                respuesta.CodigoRegistro = item.CodigoRegistro
                respuesta.IdProceso = 94
                respuesta.IdEstado = 0
                respuesta.Error = New ServicioFactura.Error()
                respuesta.Error.Mensaje = Mensaje

                RespuestaDocumento.Add(respuesta)

            Next

            ObjetoRespuestaDoc = RespuestaDocumento
            ActualizarFacturaE(ObjetoRespuestaDoc, PstrTransaccion)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

#Region "Actualiza Estado FacturasE"

    Public Shared Sub ActualizaEstado(ByVal Tabla As DataTable, ByVal PstrTransaccion As String)

        Dim ListaRespuesta As List(Of ServicioDocumento.DocumentoRespuesta) = New List(Of ServicioDocumento.DocumentoRespuesta)
        Dim ObjetoRespuestaDoc As Object
        Try
            Dim tipo_doc As Integer
            If TransaccionG.IntTipoDocumentoElectronico > 3 Then
                tipo_doc = 1
            Else
                tipo_doc = TransaccionG.IntTipoDocumentoElectronico
            End If

            ListaRespuesta = HGInetFeAPI.Ctl_Documentos.ObtenerPorCodigoRegistro(Cl_VariablesGlobales.StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE"), Cl_FuncionesBD.GetEmpresaCampoString("StrNit"), ListaDocumentos(Tabla), tipo_doc)
            ObjetoRespuestaDoc = ListaRespuesta

            'Valida si la lista no esta vacia
            If Not IsNothing(ListaRespuesta) Then
                ActualizarFacturaE(ObjetoRespuestaDoc, PstrTransaccion)
            End If
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        End Try

    End Sub
    ''' <summary>
    ''' Crea la lista de documentos cocatenada por comas
    ''' </summary>
    ''' <param name="Tabla">tabla</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Shared Function ListaDocumentos(ByVal Tabla As DataTable) As String
        Dim documentos As String = String.Empty
        Dim i As Integer = 0
        Try
            For i = 0 To Tabla.Rows.Count - 1
                '99=Termina Proceso
                If Tabla.Rows(i)("ProcesoCod") <> 99 Then
                    If documentos.Length = 0 Then
                        documentos = String.Format("{0}", Tabla.Rows(i)("IdSeguridad"))
                    Else
                        documentos = String.Format("{0},{1}", documentos, Tabla.Rows(i)("IdSeguridad"))
                    End If
                End If
            Next
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        End Try
        Return documentos
    End Function

#End Region


    ''' <summary>
    ''' Leer las cuotas del documento
    ''' </summary>
    ''' <param name="Ptransaccion">Transaccion</param>
    ''' <param name="Pdocumento">Documento</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function LeerCuotas(ByVal Ptransaccion As String, ByVal Pdocumento As Long) As List(Of ServicioFactura.Cuota)

        Dim strsql As String
        Dim dt As DataTable = New DataTable()
        Dim SqlCuotas As Cl_EjecutarSQL = New Cl_EjecutarSQL()
        Dim ListaCuotas As List(Of ServicioFactura.Cuota) = New List(Of ServicioFactura.Cuota)
        Dim i As Integer = 0

        Try
            strsql = "Select IntCuota as Cuota" & vbCrLf
            strsql += ",DatVencimiento as Vence" & vbCrLf
            strsql += ",IntValor as Valor" & vbCrLf
            strsql += "From TblDocumentosCuotas " & vbCrLf
            strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            strsql += "And IntTransaccion = '" & Ptransaccion & "'" & vbCrLf
            strsql += "And IntDocumento = " & Pdocumento & vbCrLf
            strsql += "Order by intCuota" & vbCrLf
            dt = SqlCuotas.SelectSqlDataSet(strsql, "TB1").Tables("TB1")

            For i = 0 To dt.Rows.Count - 1
                Dim cuota As ServicioFactura.Cuota = New ServicioFactura.Cuota()

                cuota.Codigo = dt.Rows(i)("Cuota")
                cuota.Valor = dt.Rows(i)("Valor")
                cuota.FechaVence = dt.Rows(i)("Vence")

                ListaCuotas.Add(cuota)
            Next

        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        End Try

        Return ListaCuotas
    End Function

    Public Shared Sub Adquiriente(ByVal Tipo As Integer, ByVal DatFechaI As Date, ByVal DatFechaF As Date, ByVal ProcesadoERP As Integer)
        Dim StrSql As String
        Dim NitempresaFE As String = ""
        Dim SerialFacturaFE As String = ""
        Dim documentos As String = ""
        Dim LotePeticion As Integer = 0
        Dim SerialesActualizar As String = ""

        Try
            NitempresaFE = Cl_FuncionesBD.GetEmpresaCampoString("StrNit")
            SerialFacturaFE = Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE")
            Select Case Tipo
                Case 1
                    'Factura
                    ListaFacturaConsulta = Ctl_Factura.ObtenerFacturaPorAdquiriente(Cl_VariablesGlobales.StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, DatFechaI, DatFechaF, ProcesadoERP)
                    For Each item As ServicioFactura.FacturaConsulta In ListaFacturaConsulta
                        If IsNothing(item.Error) And item.Aceptacion <> 2 Then
                            StrSql = "SELECT '" & item.CodigoRegistro & "'" & vbCrLf
                            StrSql += ",'0'" & vbCrLf
                            StrSql += ",0" & vbCrLf
                            StrSql += "," & item.Documento & vbCrLf
                            StrSql += ",'" & item.IdentificacionFacturador & "'" & vbCrLf
                            StrSql += ",'" & item.DatosFactura.Fecha & "'" & vbCrLf
                            StrSql += "," & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                            StrSql += "," & item.IdProceso & vbCrLf
                            StrSql += ",'" & item.DescripcionProceso & "'" & vbCrLf
                            'StrSql += ",'" & item.MotivoRechazo & "'" & vbCrLf
                            StrSql += ",'" & item.UrlAcuse & "'" & vbCrLf
                            StrSql += ",'" & item.UrlXmlUbl & "'" & vbCrLf
                            StrSql += "," & Tipo & vbCrLf
                            StrSql += ",0" & vbCrLf
                            StrSql += "," & item.Aceptacion & vbCrLf
                            'se valida si se grabo el registro
                            If GrabarDocAdquiernte(StrSql) Then
                                'se suma una al lote de peticion para enviara a ctualziar
                                LotePeticion += 1
                                If SerialesActualizar = "" Then
                                    SerialesActualizar = item.CodigoRegistro
                                Else
                                    SerialesActualizar += "," & item.CodigoRegistro
                                End If


                                'se valida si e lote de peticion es 100
                                If LotePeticion = 100 Then
                                    ActualizarEstadoDocumentos(Cl_VariablesGlobales.StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, SerialesActualizar)
                                    'se reinician las variables de lotepoeticion y seriales
                                    LotePeticion = 0
                                    SerialesActualizar = ""
                                    'si no es igual a 100 se valida si es la ultima iterecion para enviar la peticion
                                ElseIf item Is ListaFacturaConsulta.Last Then
                                    ActualizarEstadoDocumentos(Cl_VariablesGlobales.StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, SerialesActualizar)
                                End If
                            Else

                                ActualizaDocAdquiernte(item.CodigoRegistro, "0", "0", "", 0, item.Aceptacion)
                                ActualizaCufeCompraelectronica(item.CodigoRegistro, item.DatosFactura.Cufe)
                            End If
						ElseIf item.Aceptacion = 2
							 ActualizaDocAdquiernte(item.CodigoRegistro, "0", "0", "Documento se encuentra rechazado", 1, item.Aceptacion)
                        End If
                    Next

                Case 2
                    'Nota Débito
                    ListaNDConsulta = Ctl_NotaDebito.ObtenerNotaDebitoPorAdquiriente(Cl_VariablesGlobales.StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, DatFechaI, DatFechaF)
                    For Each item As ServicioNotaDebito.NotaDebitoConsulta In ListaNDConsulta

                        If IsNothing(item.Error) And item.Aceptacion <> 2 Then
                            StrSql = "SELECT '" & item.CodigoRegistro & "'" & vbCrLf
                            StrSql += ",'0'" & vbCrLf
                            StrSql += ",0" & vbCrLf
                            StrSql += "," & item.Documento & vbCrLf
                            StrSql += ",'" & item.IdentificacionFacturador & "'" & vbCrLf
                            StrSql += ",'" & item.FechaUltimoProceso & "'" & vbCrLf
                            StrSql += "," & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                            StrSql += "," & item.IdProceso & vbCrLf
                            StrSql += ",'" & item.DescripcionProceso & "'" & vbCrLf
                            'StrSql += ",'" & item.MotivoRechazo & "'" & vbCrLf
                            StrSql += ",'" & item.UrlAcuse & "'" & vbCrLf
                            StrSql += ",'" & item.UrlXmlUbl & "'" & vbCrLf
                            StrSql += "," & Tipo & vbCrLf
                            StrSql += ",0" & vbCrLf
                            StrSql += "," & item.Aceptacion & vbCrLf
                            'se valida si se grabo el registro
                            If GrabarDocAdquiernte(StrSql) Then
                                'se suma una al lote de peticion para enviara a ctualziar
                                LotePeticion += 1
                                If SerialesActualizar = "" Then
                                    SerialesActualizar = item.CodigoRegistro
                                Else
                                    SerialesActualizar += "," & item.CodigoRegistro
                                End If


                                'se valida si e lote de peticion es 100
                                If LotePeticion = 100 Then
                                    ActualizarEstadoDocumentos(Cl_VariablesGlobales.StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, SerialesActualizar)
                                    'se reinician las variables de lotepoeticion y seriales
                                    LotePeticion = 0
                                    SerialesActualizar = ""
                                    'si no es igual a 100 se valida si es la ultima iterecion para enviar la peticion
                                ElseIf item Is ListaNDConsulta.Last Then
                                    ActualizarEstadoDocumentos(Cl_VariablesGlobales.StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, SerialesActualizar)
                                End If
                            Else

                                ActualizaDocAdquiernte(item.CodigoRegistro, "0", "0", "", 0, item.Aceptacion)

                            End If
                        End If

                    Next
                Case 3
                    'Nota Crédito
                    ListaNCConsulta = Ctl_NotaCredito.ObtenerNotaCreditoPorAdquiriente(Cl_VariablesGlobales.StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, DatFechaI, DatFechaF)
                    For Each item As ServicioNotaCredito.NotaCreditoConsulta In ListaNCConsulta

                        If IsNothing(item.Error) And item.Aceptacion <> 2 Then
                            StrSql = "SELECT '" & item.CodigoRegistro & "'" & vbCrLf
                            StrSql += ",'0'" & vbCrLf
                            StrSql += ",0" & vbCrLf
                            StrSql += "," & item.Documento & vbCrLf
                            StrSql += ",'" & item.IdentificacionFacturador & "'" & vbCrLf
                            StrSql += ",'" & item.FechaUltimoProceso & "'" & vbCrLf
                            StrSql += "," & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                            StrSql += "," & item.IdProceso & vbCrLf
                            StrSql += ",'" & item.DescripcionProceso & "'" & vbCrLf
                            ' StrSql += ",'" & item.MotivoRechazo & "'" & vbCrLf
                            StrSql += ",'" & item.UrlAcuse & "'" & vbCrLf
                            StrSql += ",'" & item.UrlXmlUbl & "'" & vbCrLf
                            StrSql += "," & Tipo & vbCrLf
                            StrSql += ",0" & vbCrLf
                            StrSql += "," & item.Aceptacion & vbCrLf
                            'se valida si se grabo el registro
                            If GrabarDocAdquiernte(StrSql) Then
                                'se suma una al lote de peticion para enviara a ctualziar
                                LotePeticion += 1
                                If SerialesActualizar = "" Then
                                    SerialesActualizar = item.CodigoRegistro
                                Else
                                    SerialesActualizar += "," & item.CodigoRegistro
                                End If


                                'se valida si e lote de peticion es 100
                                If LotePeticion = 100 Then
                                    ActualizarEstadoDocumentos(Cl_VariablesGlobales.StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, SerialesActualizar)
                                    'se reinician las variables de lotepoeticion y seriales
                                    LotePeticion = 0
                                    SerialesActualizar = ""
                                    'si no es igual a 100 se valida si es la ultima iterecion para enviar la peticion
                                ElseIf item Is ListaNCConsulta.Last Then
                                    ActualizarEstadoDocumentos(Cl_VariablesGlobales.StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, SerialesActualizar)
                                End If
                            Else

                                ActualizaDocAdquiernte(item.CodigoRegistro, "0", "0", "", 0, item.Aceptacion)

                            End If
                        End If

                    Next

            End Select
        Catch ex As Exception
            Throw New ApplicationException(ex.Message)
        End Try
    End Sub
    ''' <summary>
    ''' Actualiza el estado de los documentos en FActurae indicando que ya estan descargados
    ''' </summary>
    ''' <param name="RutaFacturaE">Sito al cual se envia la peticion</param>
    ''' <param name="SerialFacturaFE">serial del facturador</param>
    ''' <param name="NitempresaFE">Nit facturador</param>
    ''' <param name="IdDocumentos">Id de documentos separados por comas</param>
    Public Shared Sub ActualizarEstadoDocumentos(ByVal RutaFacturaE As String, ByVal SerialFacturaFE As String, ByVal NitempresaFE As String, ByVal IdDocumentos As String)
        Dim TrdActualiza As Thread
        Cl_Versiones.EstablecerConfiguracionRegional()
        TrdActualiza = New Thread(DirectCast(Sub() Ctl_Factura.ActualizarEstadoProcesoERP(Cl_VariablesGlobales.StrUrlProvFacturaE, SerialFacturaFE, NitempresaFE, IdDocumentos), ThreadStart))
        TrdActualiza.IsBackground = True
        TrdActualiza.Start()

    End Sub
    ''' <summary>
    ''' Graba los documentos del adquieriente
    ''' </summary>
    ''' <param name="PStrsql">Consulto SQL con el Value</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GrabarDocAdquiernte(ByVal PStrsql)
        Dim StrSql As String
        Dim Strmensaje As String

        'StrSql = "INSERT INTO TblDocumentosAdquiriente(StrIdRegistro,IntTransaccion,IntDocumento,IntDocAdquiriente,StrTercero,DatFecha,IntEmpresa,IntProcesoDian,StrProcesoDes,StrMotivoRechazo,StrRutaAcuse,IntTipo,IntEstado)" & vbCrLf
        StrSql = "INSERT INTO TblDocumentosAdquiriente(StrIdRegistro,IntTransaccion,IntDocumento,IntDocAdquiriente,StrTercero,DatFecha,IntEmpresa,IntProcesoDian,StrProcesoDes,StrRutaAcuse,StrRutaXML,IntTipo,IntEstado,  IntEstadoEvento)" & vbCrLf

        StrSql += PStrsql
        Strmensaje = Cl_Funciones.EjecutaInstruccion(StrSql, 0)

        If Strmensaje = "OK" Then
            Return True
        Else
            Return False
        End If
    End Function



    ''' <summary>
    ''' Actualiza el documento del adquiriente
    ''' </summary>
    ''' <param name="IdRegistro">id documento de la plataforma</param>
    ''' <param name="Transaccion">transaccion</param>
    ''' <param name="Documento">documento</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function ActualizaDocAdquiernte(ByVal IdRegistro As String, ByVal Transaccion As String, ByVal Documento As Integer, Optional Mensaje As String = "", Optional ByVal IntEstado As Byte = 1, Optional ByVal IntEstadoAcuse As Byte = 100)
        Dim StrSql As String
        Dim Strmensaje As String

        StrSql = "Update TblDocumentosAdquiriente" & vbCrLf
        StrSql += "Set IntTransaccion='" & Transaccion & "'" & vbCrLf
        StrSql += ",IntDocumento=" & Documento & vbCrLf
        If Mensaje = "" Then
            StrSql += ",IntEstado=" & IntEstado & vbCrLf
        Else
            'Se valida si el documento esta rechazado en plataforma y ponerlo como procesado
            If Mensaje.Contains("se encuentra rechazado") Or Mensaje.Contains("marcado como Procesado") Then
                StrSql += ",IntEstado=  " & IntEstado & vbCrLf
            End If

        End If
        'se valida si se envia estado
        If IntEstadoAcuse <> 100 Then
            StrSql += ",IntEstadoEvento='" & IntEstadoAcuse & "'" & vbCrLf
        End If

        StrSql += ",StrMotivoRechazo='" & Mensaje & "'" & vbCrLf
        StrSql += "Where StrIdRegistro='" & IdRegistro & "'" & vbCrLf
        If IntEstado = 0 Then
            StrSql += "And IntTransaccion = '0'" & vbCrLf
            StrSql += "And IntDocumento = 0" & vbCrLf
        End If

        Strmensaje = Cl_Funciones.EjecutaInstruccion(StrSql, 0)

        If Strmensaje = "OK" Then
            Return True
        Else
            Return False
        End If
    End Function



    Public Shared Sub ActualizaCufeCompraelectronica(ByVal IdRegistro As String, ByVal PstrCufeFactura As String)
        Try
            Dim StrSql As String

            StrSql = "Update D  set D.StrFacturaEcufe = '" & PstrCufeFactura & "'" & vbCrLf
            StrSql += " From TblDocumentos D
                        inner join TblDocumentosAdquiriente A  on D.intempresa = a.IntEmpresa and D.IntTransaccion = A.IntTransaccion  and D.IntDocumento= A.IntDocumento  " & vbCrLf
            StrSql += "where D.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += " And A.IntTransaccion <>'0' " & vbCrLf
            StrSql += "And StrIdRegistro='" & IdRegistro & "'" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(StrSql, 1)
        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Public Shared Function ActualizaAutorizarDocumento(ByVal IdRegistro As String)
        Dim StrSql As String
        Dim Strmensaje As String

        StrSql = "Update TblDocumentosAdquiriente" & vbCrLf
        StrSql += "Set IntAprobado= 1" & vbCrLf
        StrSql += "Where StrIdRegistro='" & IdRegistro & "'" & vbCrLf
        Strmensaje = Cl_Funciones.EjecutaInstruccion(StrSql, 0)

        If Strmensaje = "OK" Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Shared Sub ActualizaTotalfacturaContol(ByVal Transaccion As String, ByVal Documento As Integer, ByVal PIntValor As Double)
        Try
            Dim StrSql As String


            StrSql = "Update TblDocumentos" & vbCrLf
            StrSql += "Set IntControl=" & PIntValor & vbCrLf
            StrSql += "where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
            StrSql += "AND IntTransaccion = '" & Transaccion & "'" & vbCrLf
            StrSql += "AND IntDocumento = " & Documento & vbCrLf
            Cl_Funciones.EjecutaInstruccion(StrSql, 0)
        Catch ex As Exception

        End Try
    End Sub
    ''' <summary>
    ''' retorna la consulta de los documentos recibidos en plataforma como adquiriente
    ''' </summary>
    ''' <param name="Tipo">Tipo de documento a consulatr , factura, nota ....</param>
    ''' <param name="DatFechaI">fecha inicial desde la que se consulta</param>
    ''' <param name="DatFechaF">fecha Final desde la que se consulta</param>
    ''' <param name="StrEstado">0 consulta todos los documentos por el rango, 1 los pendientes por crear, 2 los documentos gestionados</param>
    ''' <returns></returns>
    Public Shared Function SqlConsultaDocAdquiriente(ByVal Tipo As Integer, ByVal DatFechaI As Date, ByVal DatFechaF As Date, ByVal StrEstado As Integer) As String
        Dim StrSql As String = String.Empty

        StrSql = "Select "
		StrSql += " IntGestion as Eliminar" & vbCrLf
        StrSql += ",StrIdRegistro as IdDocumento" & vbCrLf
        StrSql += ",IntTransaccion as Transaccion" & vbCrLf
        StrSql += ",IntDocumento as Documento" & vbCrLf
        StrSql += ",IntDocAdquiriente as DocAdquiriente" & vbCrLf
        StrSql += ",StrTercero as Tercero" & vbCrLf
        StrSql += ", T.StrNombre NombreTercero " & vbCrLf
        StrSql += ",DatFecha As Fecha" & vbCrLf
        StrSql += ",IntEmpresa As Empresa" & vbCrLf
        StrSql += ",IntProcesoDian ProcesoCod " & vbCrLf
        StrSql += ",IntEstadoEvento As EstadoEvento" & vbCrLf
        StrSql += ",StrMotivoRechazo As Mensaje" & vbCrLf
        StrSql += ",StrRutaAcuse As RutaAcuse" & vbCrLf
        StrSql += ",StrRutaXML As RutaXML" & vbCrLf
        StrSql += ",IntTipo As Tipo" & vbCrLf
        StrSql += ",IntEstado As Estado" & vbCrLf
        StrSql += "From TblDocumentosAdquiriente" & vbCrLf
        StrSql += "LEFT join tblterceros t  On TblDocumentosAdquiriente.StrTercero = T.Stridtercero" & vbCrLf
        Select Case StrEstado
            Case 0
                StrSql += "Where IntTipo= " & Tipo & vbCrLf
                StrSql += "And DatFecha >= '" & DatFechaI & "'" & vbCrLf
                StrSql += "And DatFecha <= '" & DatFechaF & "'" & vbCrLf
                StrSql += "AND  IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Case 1
                StrSql += "Where IntTipo= " & Tipo & vbCrLf
                StrSql += "And IntEstado = 0" & vbCrLf
                StrSql += "AND  IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                'StrSql += "And IntAprobado = 0" & vbCrLf
				'StrSql += "And IntestadoEvento not in (3,5)"
            Case 2
                StrSql += "Where IntEstado > 0" & vbCrLf
                StrSql += "And DatFecha >= '" & DatFechaI & "'"
                StrSql += "And DatFecha <= '" & DatFechaF & "'"
                StrSql += "AND  IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                'StrSql += "And Inttransaccion <>  '0'" & vbCrLf
        End Select

        StrSql += "Order By  DatFecha ASC" & vbCrLf

        Return StrSql
    End Function

    Public Shared Sub CrearDocumento(ByVal DtFacturaE As DataTable, ByVal Transaccion As String)
        Dim i As Integer = 0
        Dim Serie As Integer = 0
        Dim Msg As String = String.Empty
        Dim Tipo As Integer = 0
        Dim FuncionesBD As Cl_FuncionesBD = New Cl_FuncionesBD(Forma)
        Dim Msg_error As String = String.Empty
        Dim RutaExp As String = ""
        Try
            'obtiene la información de la transacción
            Dim strTransaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", Transaccion)

            'convierte el DataTable al objeto
            TransaccionG = strTransaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()


            If DtFacturaE.Rows.Count > 0 Then
                For i = 0 To DtFacturaE.Rows.Count - 1
                    Tipo = DtFacturaE.Rows(i)("Tipo")

                    Select Case Tipo
                        Case 1
                            'Factura
                            Dim consulta As List(Of ServicioFactura.FacturaConsulta) = Ctl_Factura.ObtenerPorIdSeguridadAdquiriente(Cl_VariablesGlobales.StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE"), Cl_FuncionesBD.GetEmpresaCampoString("StrNit"), DtFacturaE.Rows(i)("IdDocumento"))

                            For Each item As ServicioFactura.FacturaConsulta In consulta
                                Try
                                    If item.Aceptacion = 2 Then
                                        Msg_error = "El documento se encuentra rechazado en la plataforma de Factura Electrónica"
                                        ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error)
                                        Exit Try
                                    End If
                                    ' se setea la variable ruta exp
                                    RutaExp = ""
                                    'Se valida si el facturador existe en el sistema.
                                    Dim TTercero As DataTable = Cl_FuncionesBD.GetTabla("TblTerceros", item.IdentificacionFacturador)

                                    If TTercero.Rows.Count > 0 Then

                                        Dim documento As Double = Cl_FuncionesBD.GetDocumentoConsecutivo(Transaccion) + 1
                                        'se valida si la fecha del documento pertenece al periodo
                                        If Cl_FuncionesBD.ValidaFechaPeriodo(Forma, item.DatosFactura.Fecha, False) Then



                                            If Cl_FuncionesBD.CreaDocumento(1, Msg, Transaccion, documento, item.DatosFactura.Fecha, item.DatosFactura.FechaVence, "1", "0", item.DatosFactura.Documento, 0, item.IdentificacionFacturador, 0, "0", 0, "0", "0", "0", "0", "0", Cl_FuncionesBD.GetTerceroCampoString(item.DatosFactura.DatosAdquiriente.Identificacion, "StrSucursal"), "0", "0", item.DatosFactura.DatosAdquiriente.Identificacion, "0", "0", TransaccionG.StrBodegaDef, TransaccionG.StrBodegaDDef, 0, 1, 1, 1, "", 0, item.DatosFactura.Fecha, item.DatosFactura.FechaVence, "0", "01", "0", "0", 0, Nothing, 0, "0", 0, 0, 0, 0, 0, 0, Cl_VariablesGlobales.NroEstacion, 0, 0, 0, 0, item.DatosFactura.Fecha.Year, item.DatosFactura.Fecha.Month, False, "0", Date.Now, 0) Then
                                                ActualizaTotalfacturaContol(Transaccion, documento, item.DatosFactura.Total)

                                                For Each detalle As ServicioFactura.DocumentoDetalle In item.DatosFactura.DocumentoDetalles
                                                    Serie += 1

                                                    Dim producto As String = Cl_FuncionesBD.GetTerceroProductoReferencia(item.IdentificacionFacturador, detalle.ProductoCodigo)

                                                    'Si no lo obtiene de la tabla TblProductosTercero lo busca como equivalente
                                                    If String.IsNullOrEmpty(producto) Then
                                                        producto = Cl_FuncionesBD.GetProductoEquivalente(detalle.ProductoCodigo, True)
                                                    End If

                                                    If Cl_FuncionesBD.GetProductoCampoString(producto, "StridProducto") <> Nothing Then
                                                        Creardetalledocumentos(Transaccion, documento, producto, TransaccionG.StrBodegaDef, Serie, "0", "0", "0", detalle.Cantidad, Cl_FuncionesBD.GetProductoCampoString(producto, "StrUnidad"), detalle.ValorUnitario, (detalle.ValorSubtotal + detalle.DescuentoValor), (detalle.DescuentoPorcentaje / 100), detalle.DescuentoValor, detalle.IvaValor, detalle.ValorImpuestoConsumo, detalle.ValorSubtotal, detalle.ProductoCodigo & "-" & detalle.ProductoNombre.Replace("'","''"), detalle.ProductoGratis, detalle.ProductoGratisPrecioRef)
                                                    Else
                                                        Creardetalledocumentos(Transaccion, documento, "0", TransaccionG.StrBodegaDef, Serie, "0", detalle.ProductoCodigo, "0", detalle.Cantidad, Cl_FuncionesBD.GetProductoCampoString("0", "StrUnidad"), detalle.ValorUnitario, (detalle.ValorSubtotal + detalle.DescuentoValor), (detalle.DescuentoPorcentaje / 100), detalle.DescuentoValor, detalle.IvaValor, detalle.ValorImpuestoConsumo, detalle.ValorSubtotal, detalle.ProductoNombre.Replace("'","''"), detalle.ProductoGratis, detalle.ProductoGratisPrecioRef)
                                                        'Cl_FuncionesDoc.CreaDetalleDocumentos(Transaccion, documento, "0", Cl_FuncionesBD.GetProductoCampoString("0", "StrUnidad"), "0", "0", "0", item.DatosFactura.Documento, item.IdentificacionFacturador, detalle.Cantidad, detalle.Cantidad, detalle.ValorUnitario, Serie, "0", detalle.ProductoCodigo, "0", 1, Date.Now, Date.Now, "0", 0, detalle.DescuentoValor, detalle.DescuentoPorcentaje, "0", "0", Cl_FuncionesBD.GetTerceroCampoString(item.DatosFactura.DatosAdquiriente.Identificacion, "StrSucursal"), "0", "0", 0, 0, detalle.ProductoNombre, True, 1, Msg)
                                                        'Cl_FuncionesForms.MensajeCritico("el Producto: " & producto & " No existe en el sistama.")
                                                        Msg_error = "el Producto: " & detalle.ProductoCodigo & " No existe en el sistema."
                                                        ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error)
                                                        ' FuncionesBD.EliminaDocumento(Transaccion, documento, False)
                                                        'Exit Try
                                                    End If

                                                Next
                                                Cl_FuncionesDoc.TotalizaDocumento(Transaccion, documento, 0, 0, 1, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False)
                                                ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), Transaccion, documento)
                                                If String.IsNullOrEmpty(item.UrlPdf) Then
                                                    Cl_FuncionesForms.MensajeCritico("La ruta del PDF esta en blanco")
                                                    CrearRegistroGestionDocumental(Transaccion, documento, item.IdentificacionFacturador, item.DatosFactura.Documento, RutaExp)
                                                Else
                                                    RutaExp = (Cl_VariablesGlobales.RutaDocumentos & "\" & Transaccion & "-" & documento & ".pdf")
                                                    Cl_Funciones.DescargarArchivoDesdeUrl(item.UrlPdf, RutaExp)
                                                    CrearRegistroGestionDocumental(Transaccion, documento, item.IdentificacionFacturador, item.DatosFactura.Documento, RutaExp)
                                                End If


                                            End If
                                        Else

                                            Msg_error = "la fecha del documento  " & item.DatosFactura.Documento & " no pertenece al periodo."
                                            ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error)

                                        End If
                                    Else
                                        Msg_error = "El tercero " & item.IdentificacionFacturador & " No se encuentra creado en el sistema"
                                        ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error)
                                    End If

                                Catch ex As Exception
                                    If String.IsNullOrEmpty(Msg_error) Then
                                        Msg_error = ex.Message
                                    End If
                                    'Cl_FuncionesForms.MensajeError(ex.Message)
                                    ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error)
                                End Try

                            Next

                        Case 2
                            'Nota Débito
                            Dim consulta As List(Of ServicioNotaDebito.NotaDebitoConsulta) = Ctl_NotaDebito.ObtenerPorIdSeguridadAdquiriente(Cl_VariablesGlobales.StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE"), Cl_FuncionesBD.GetEmpresaCampoString("StrNit"), DtFacturaE.Rows(i)("IdDocumento"))

                            For Each item As ServicioNotaDebito.NotaDebitoConsulta In consulta
                                Try

                                    If item.Aceptacion = 2 Then
                                        Msg_error = "El documento se encuentra rechazado en la plataforma de Factura Electrónica"
                                        ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error)
                                        Exit Try
                                    End If

                                    'Se valida si el facturador existe en el sistema.
                                    Dim TTercero As DataTable = Cl_FuncionesBD.GetTabla("TblTerceros", item.IdentificacionFacturador)

                                    If TTercero.Rows.Count > 0 Then

                                        Dim documento As Double = Cl_FuncionesBD.GetDocumentoConsecutivo(Transaccion) + 1
                                        'Obtiene la informaciòn del documento referencia
                                        Dim docReferencia As New DataTable


                                        If IsNothing(item.DatosNotaDebito.CufeFactura) Or item.DatosNotaDebito.CufeFactura = "" Then
                                            Msg_error = "La nota debito no tiene el cufe de la factura electronica, no se puede procesar el documento."
                                            ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error)

                                        Else
                                            docReferencia = Cl_FuncionesBD.GetDocAdquiriente(item.DatosNotaDebito.CufeFactura)

                                            If docReferencia.Rows.Count > 0 Then

                                                If Cl_FuncionesBD.CreaDocumento(1, Msg, Transaccion, documento, item.DatosNotaDebito.FechaFactura, item.DatosNotaDebito.Fecha, "1", docReferencia.Rows(0)("IntTransaccion"), docReferencia.Rows(0)("IntDocumento"), 0, item.DatosNotaDebito.DatosAdquiriente.Identificacion, 0, Cl_FuncionesBD.GetTerceroCampoString(item.DatosNotaDebito.DatosAdquiriente.Identificacion, "StrVendedor"), 0, "0", "0", "0", "0", "0", Cl_FuncionesBD.GetTerceroCampoString(item.DatosNotaDebito.DatosAdquiriente.Identificacion, "StrSucursal"), "0", "0", Cl_FuncionesBD.GetTerceroCampoString(item.DatosNotaDebito.DatosAdquiriente.Identificacion, "IntIdentificacion"), "0", "0", 0, "0", 0, 1, 1, 1, "", 0, item.DatosNotaDebito.Fecha, item.DatosNotaDebito.FechaFactura, "0", "01", "0", "0", 0, Nothing, 0, "0", 0, 0, 0, 0, 0, 0, Cl_VariablesGlobales.NroEstacion, 0, 0, 0, 0, item.DatosNotaDebito.Fecha.Year, item.DatosNotaDebito.Fecha.Month, False, "0", Date.Now, 0) Then
                                                    For Each detalle As ServicioNotaDebito.DocumentoDetalle In item.DatosNotaDebito.DocumentoDetalles
                                                        Serie += 1
                                                        'se valida que el producto si exista en la base de datos.
                                                        Dim producto As String = Cl_FuncionesBD.GetProductoEquivalente(detalle.ProductoCodigo, True)

                                                        If Cl_FuncionesBD.GetProductoCampoString(producto, "StridProducto") <> Nothing Then
                                                            'Cl_FuncionesDoc.CreaDetalleDocumentos(Transaccion, documento, producto, Cl_FuncionesBD.GetProductoCampoString(producto, "StrUnidad"), "0", "0", "0", item.DatosNotaDebito.Documento, item.DatosNotaDebito.DatosAdquiriente.Identificacion, detalle.Cantidad, detalle.Cantidad, detalle.ValorUnitario, Serie, "0", "0", "0", 1, Date.Now, Date.Now, "0", 0, 0, 0, "01", "0", Cl_FuncionesBD.GetTerceroCampoString(item.DatosNotaDebito.DatosAdquiriente.Identificacion, "StrSucursal"), "0", "0", 0, 0, detalle.ProductoCodigo & "-" & detalle.ProductoDescripcion, True, 1, Msg)
                                                            Creardetalledocumentos(Transaccion, documento, producto, TransaccionG.StrBodegaDef, Serie, "0", detalle.ProductoCodigo, "0", detalle.Cantidad, Cl_FuncionesBD.GetProductoCampoString(producto, "StrUnidad"), detalle.ValorUnitario, (detalle.ValorSubtotal + detalle.DescuentoValor), (detalle.DescuentoPorcentaje / 100), detalle.DescuentoValor, detalle.IvaValor, detalle.ValorImpuestoConsumo, detalle.ValorSubtotal, detalle.ProductoCodigo & "-" & detalle.ProductoNombre.Replace("'","''"), detalle.ProductoGratis, detalle.ProductoGratisPrecioRef)
                                                        Else
                                                            Creardetalledocumentos(Transaccion, documento, "0", TransaccionG.StrBodegaDef, Serie, "0", detalle.ProductoCodigo, "0", detalle.Cantidad, Cl_FuncionesBD.GetProductoCampoString("0", "StrUnidad"), detalle.ValorUnitario, (detalle.ValorSubtotal + detalle.DescuentoValor), (detalle.DescuentoPorcentaje / 100), detalle.DescuentoValor, detalle.IvaValor, detalle.ValorImpuestoConsumo, detalle.ValorSubtotal, detalle.ProductoNombre.Replace("'","''"), detalle.ProductoGratis, detalle.ProductoGratisPrecioRef)
                                                            'Cl_FuncionesForms.MensajeCritico("el Producto: " & producto & " No existe en el sistama.")
                                                            Msg_error = "el Producto: " & producto & " No existe en el sistema."
                                                            ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error)
                                                            'FuncionesBD.EliminaDocumento(Transaccion, documento, False)
                                                            Exit Try
                                                        End If
                                                    Next
                                                    Cl_FuncionesDoc.TotalizaDocumento(Transaccion, documento, 0, 0, 1, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)
                                                    ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), Transaccion, documento)
                                                End If
                                            Else
                                                'Cl_FuncionesForms.MensajeCritico("La factura aun No ha sido procesada electrónicamente.")
                                                Msg_error = "La factura aun No ha sido procesada electrónicamente."
                                                ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error)

                                            End If
                                        End If



                                    Else
                                        Msg_error = "El tercero " & item.IdentificacionFacturador & " No se encuentra creado en el sistema"
                                        ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error)
                                    End If


                                Catch ex As Exception
                                    If String.IsNullOrEmpty(Msg_error) Then
                                        Msg_error = ex.Message
                                    End If
                                    'Cl_FuncionesForms.MensajeError(ex.Message)
                                    ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error)
                                End Try

                            Next
                        Case 3
                            'Nota Crédito
                            Dim consulta As List(Of ServicioNotaCredito.NotaCreditoConsulta) = Ctl_NotaCredito.ObtenerPorIdSeguridadAdquiriente(Cl_VariablesGlobales.StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE"), Cl_FuncionesBD.GetEmpresaCampoString("StrNit"), DtFacturaE.Rows(i)("IdDocumento"))

                            For Each item As ServicioNotaCredito.NotaCreditoConsulta In consulta
                                Try

                                    If item.Aceptacion = 2 Then
                                        Msg_error = "El documento se encuentra rechazado en la plataforma de Factura Electrónica"
                                        ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error)
                                        Exit Try
                                    End If

                                    'Se valida si el facturador existe en el sistema.
                                    Dim TTercero As DataTable = Cl_FuncionesBD.GetTabla("TblTerceros", item.IdentificacionFacturador)

                                    If TTercero.Rows.Count > 0 Then

                                        Dim documento As Double = Cl_FuncionesBD.GetDocumentoConsecutivo(Transaccion) + 1
                                        'se valida si no hay cufe de la factura
                                        Dim docReferencia As New DataTable
                                        If IsNothing(item.DatosNotaCredito.CufeFactura) Or item.DatosNotaCredito.CufeFactura = "" Then
                                            Msg_error = "La nota credito no tiene el cufe de la factura electronica, no se puede procesar el documento."
                                            ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error)

                                        Else
                                            docReferencia = Cl_FuncionesBD.GetDocAdquiriente(item.DatosNotaCredito.CufeFactura)

                                            If docReferencia.Rows.Count > 0 Then

                                                If Cl_FuncionesBD.CreaDocumento(1, Msg, Transaccion, documento, item.DatosNotaCredito.FechaFactura, item.DatosNotaCredito.Fecha, "1", docReferencia.Rows(0)("IntTransaccion"), docReferencia.Rows(0)("IntDocumento"), 0, item.DatosNotaCredito.DatosAdquiriente.Identificacion, 0, Cl_FuncionesBD.GetTerceroCampoString(item.DatosNotaCredito.DatosAdquiriente.Identificacion, "StrVendedor"), 0, "0", "0", "0", "0", "0", Cl_FuncionesBD.GetTerceroCampoString(item.DatosNotaCredito.DatosAdquiriente.Identificacion, "StrSucursal"), "0", "0", Cl_FuncionesBD.GetTerceroCampoString(item.DatosNotaCredito.DatosAdquiriente.Identificacion, "IntIdentificacion"), "0", "0", 0, "0", 0, 1, 1, 1, "", 0, item.DatosNotaCredito.FechaFactura, item.DatosNotaCredito.Fecha, "0", "01", "0", "0", 0, Nothing, 0, "0", 0, 0, 0, 0, 0, 0, Cl_VariablesGlobales.NroEstacion, 0, 0, 0, 0, item.DatosNotaCredito.Fecha.Year, item.DatosNotaCredito.Fecha.Month, False, "0", Date.Now, 0) Then
                                                    For Each detalle As ServicioNotaCredito.DocumentoDetalle In item.DatosNotaCredito.DocumentoDetalles
                                                        Serie += 1
                                                        'se valida que el producto si exista en la base de datos.
                                                        Dim producto As String = Cl_FuncionesBD.GetProductoEquivalente(detalle.ProductoCodigo, True)

                                                        If Cl_FuncionesBD.GetProductoCampoString(producto, "StridProducto") <> Nothing Then
                                                            Creardetalledocumentos(Transaccion, documento, producto, TransaccionG.StrBodegaDef, Serie, "0", detalle.ProductoCodigo, "0", detalle.Cantidad, Cl_FuncionesBD.GetProductoCampoString(producto, "StrUnidad"), detalle.ValorUnitario, (detalle.ValorSubtotal + detalle.DescuentoValor), (detalle.DescuentoPorcentaje / 100), detalle.DescuentoValor, detalle.IvaValor, detalle.ValorImpuestoConsumo, detalle.ValorSubtotal, detalle.ProductoCodigo & "-" & detalle.ProductoNombre.Replace("'","''"), detalle.ProductoGratis, detalle.ProductoGratisPrecioRef)
                                                            ' Cl_FuncionesDoc.CreaDetalleDocumentos(Transaccion, documento, producto, Cl_FuncionesBD.GetProductoCampoString(producto, "StrUnidad"), "0", "0", "0", item.DatosNotaCredito.Documento, item.DatosNotaCredito.DatosAdquiriente.Identificacion, detalle.Cantidad, detalle.Cantidad, detalle.ValorUnitario, Serie, "0", "0", "0", 1, Date.Now, Date.Now, "0", 0, 0, 0, "01", "0", Cl_FuncionesBD.GetTerceroCampoString(item.DatosNotaCredito.DatosAdquiriente.Identificacion, "StrSucursal"), "0", "0", 0, 0, detalle.ProductoCodigo & "-" & detalle.ProductoDescripcion, True, 1, Msg)
                                                        Else
                                                            Creardetalledocumentos(Transaccion, documento, "0", TransaccionG.StrBodegaDef, Serie, "0", detalle.ProductoCodigo, "0", detalle.Cantidad, Cl_FuncionesBD.GetProductoCampoString("0", "StrUnidad"), detalle.ValorUnitario, (detalle.ValorSubtotal + detalle.DescuentoValor), (detalle.DescuentoPorcentaje / 100), detalle.DescuentoValor, detalle.IvaValor, detalle.ValorImpuestoConsumo, detalle.ValorSubtotal, detalle.ProductoNombre.Replace("'","''"), detalle.ProductoGratis, detalle.ProductoGratisPrecioRef)
                                                            'Cl_FuncionesForms.MensajeCritico("el Producto: " & producto & " No existe en el sistama.")
                                                            Msg_error = "el Producto: " & producto & " No existe en el sistema."
                                                            ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error)
                                                            'FuncionesBD.EliminaDocumento(Transaccion, documento, False)
                                                            Exit Try
                                                        End If

                                                    Next
                                                    Cl_FuncionesDoc.TotalizaDocumento(Transaccion, documento, 0, 0, 1, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)
                                                    ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), Transaccion, documento)
                                                End If
                                            Else
                                                'Cl_FuncionesForms.MensajeCritico("La factura aun No ha sido procesada electrónicamente.")
                                                Msg_error = "La factura aun no ha sido procesada electrónicamente."
                                                ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error)
                                            End If
                                        End If


                                    Else
                                        Msg_error = "El tercero " & item.IdentificacionFacturador & " No se encuentra creado en el sistema"
                                        ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error)
                                    End If

                                Catch ex As Exception
                                    If String.IsNullOrEmpty(Msg_error) Then
                                        Msg_error = ex.Message
                                    End If
                                    'Cl_FuncionesForms.MensajeError(ex.Message)
                                    ActualizaDocAdquiernte(DtFacturaE.Rows(i)("IdDocumento"), 0, 0, Msg_error)
                                End Try

                            Next

                    End Select

                Next
            End If

        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Public Shared Sub Creardetalledocumentos(ByVal PTransaccion As String, ByVal PDocumento As String, PProducto As String, PstrBodega As String, PstrSerie As String, PstrSerie1 As String,
                                              PstrSerie2 As String, PstrSerie3 As String, cantidad As Double, PStrUnidad As String, PintPrecio1 As Double, MintVrTotal As Double, MintPorDescuento As Double,
                                             MintValDescuento As Double, MIntIva As Double, MIntImpuesto1A As Double, PintValorCosto As Double, PDescripcion1 As String, PGratis As Boolean, PValorBaseImpuesto As Double)
        Dim Strsql As String
        Try
            Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += ",'" & PTransaccion & "'" & vbCrLf
            Strsql += "," & PDocumento & vbCrLf
            Strsql += ",'" & PProducto & "' " & vbCrLf
            Strsql += ",'0' " & vbCrLf
            Strsql += ",'0' " & vbCrLf
            Strsql += ",'0' " & vbCrLf
            Strsql += ",'" & PstrBodega & "' " & vbCrLf
            Strsql += ",'" & PstrSerie & "'" & vbCrLf
            Strsql += ",'" & PstrSerie1 & "'" & vbCrLf
            Strsql += ",'" & PstrSerie2 & "'" & vbCrLf
            Strsql += ",'" & PstrSerie3 & "'" & vbCrLf
            Strsql += "," & cantidad & vbCrLf
            Strsql += "," & cantidad & vbCrLf
            Strsql += ",'" & PStrUnidad & "'" & vbCrLf
            Strsql += "," & 1 & vbCrLf
            Strsql += "," & PintPrecio1 & vbCrLf
            Strsql += "," & MintVrTotal & vbCrLf
            Strsql += "," & MintPorDescuento & vbCrLf
            Strsql += "," & MintValDescuento & vbCrLf
            Strsql += "," & MIntIva & vbCrLf
            Strsql += "," & MIntImpuesto1A & vbCrLf
            Strsql += "," & PintValorCosto & vbCrLf
            Strsql += "," & PintPrecio1 & vbCrLf
            Strsql += ",'0' " & vbCrLf
            Strsql += "," & 0 & vbCrLf
            Strsql += "," & 0 & vbCrLf
            Strsql += "," & 0 & vbCrLf
            Strsql += "," & 0 & vbCrLf
            Strsql += "," & 0 & vbCrLf
            Strsql += "," & 0 & vbCrLf
            Strsql += ",Null" & vbCrLf
            Strsql += ",Null" & vbCrLf
            Strsql += ",'" & 0 & "'" & vbCrLf
            Strsql += ",'" & 0 & "'" & vbCrLf
            Strsql += ",'" & 0 & "'" & vbCrLf
            Strsql += ",'" & PDescripcion1 & "'" & vbCrLf
            Strsql += ",'" & 0 & "'" & vbCrLf
            Strsql += ",'" & 0 & "'" & vbCrLf
            Strsql += ",'" & 0 & "'" & vbCrLf
            Strsql += "," & 0 & vbCrLf
            Strsql += ",'" & PGratis & "'" & vbCrLf
            Strsql += ",'" & PValorBaseImpuesto & "'" & vbCrLf
            Strsql += ",'" & 0 & "'" & vbCrLf
			Strsql += ",'" & 0 & "'" & vbCrLf

			Cl_FuncionesBD.TblDetalleDocumentosInsertar(Strsql, True, "", 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    ''' <summary>
    ''' marca los documentos como procesados
    ''' </summary>
    ''' <param name="DtCompras"></param>
    Public Shared Sub MarcarDocumentosProcesados(ByVal DtCompras As DataTable)
        Dim i As Integer = 0
        Try
            If DtCompras.Rows.Count > 0 Then

                For i = 0 To DtCompras.Rows.Count - 1
                    ActualizaDocAdquiernte(DtCompras.Rows(i)("IdDocumento"), 0, 0, "Documento marcado como Procesado")
                Next

            End If
        Catch ex As Exception

        End Try

    End Sub

    Public Shared Sub AutorizarDocumentos(ByVal DtCompras As DataTable)
        Dim i As Integer = 0
        Try
            If DtCompras.Rows.Count > 0 Then

                For i = 0 To DtCompras.Rows.Count - 1
                    ActualizaAutorizarDocumento(DtCompras.Rows(i)("IdDocumento"))
                Next

            End If
        Catch ex As Exception

        End Try

    End Sub

    ''' <summary>
    ''' Envia correo al usuario con los documentos seleccionados para su aprobación
    ''' </summary>
    ''' <param name="DtCompras">data table con los documentos para autorizar</param>
    ''' <param name="PstrUsuario">usuario para el envio de correo</param>
    Public Shared Sub SolicitarAutorizacion(ByVal DtCompras As DataTable, ByVal PstrUsuario As String)
        Dim i As Integer = 0
        Dim CorreoUsuario As String
        Dim NombreUsuario As String
        Dim EPCuenta As String = ""
        Dim EPDeDir As String = ""
        Dim EPDeNombre As String = ""
        Dim EPPwd As String = ""
        Dim EPSSL As Byte
        Dim EPHostEnvio As String = ""
        Dim EPCC As String = ""
        Dim EPPuerto As Integer
        Dim CamposMail As New Cl_VariablesGlobales.CamposMail
        Dim Envio As Integer = Cl_FuncionesBD.GetCorreoEnvio
        Dim Dt As DataTable = New DataTable()
        Try
            CorreoUsuario = Cl_FuncionesBD.GetUsuarioCampoString(PstrUsuario, "StrMail")
            NombreUsuario = Cl_FuncionesBD.GetUsuarioCampoString(PstrUsuario, "StrNombre")

            Dt = Cl_FuncionesBD.GetParametrosCorreo("1")
            If Dt.Rows.Count > 0 Then
                EPCuenta = Dt.Rows(0)("StrCuentaEnvio")
                EPDeDir = Dt.Rows(0)("StrMailEnvio")
                EPDeNombre = Dt.Rows(0)("StrMailEnvioNombre")
                Try
                    EPPwd = Dt.Rows(0)("StrPwdMailEnvio")
                Catch ex As Exception
                End Try
                EPSSL = Dt.Rows(0)("BitSSlEnvio")
                Try
                    EPHostEnvio = Dt.Rows(0)("StrHostEnvio")
                Catch ex As Exception
                    EPHostEnvio = Cl_FuncionesBD.GetParametroCiaCampoString("StrUrlPlataformaServicios")
                End Try
                Try
                    EPCC = Dt.Rows(0)("StrMailEnvioCCo")
                Catch ex As Exception
                    EPCC = ""
                End Try

                EPPuerto = Dt.Rows(0)("IntPuertoEnvio")
            Else
                Cl_FuncionesForms.MensajeCritico("No Existe ninguna cuenta de correo configurada para el envió")

            End If
            With CamposMail
                .Envio = 1
                .Cuenta = CorreoUsuario
                .Asunto = "¡Compras Pendientes por Autorización!"
                .Cuerpo = "<Html>" & vbCrLf
                .Cuerpo += " <head>" & vbCrLf
                .Cuerpo += "</head>" & vbCrLf
                .Cuerpo += "<Body>" & vbCrLf

                .Cuerpo += "<p>Señor(a): " & "<br>" & vbCrLf
                .Cuerpo += NombreUsuario & vbCrLf & "</p>" & vbCrLf
                .Cuerpo += "<p>Acontinuación se relacionan los documentos que estan pentientes por su autorización<br>" & vbCrLf
                .Cuerpo += "Por favor ingrese al Hgi Administrativo y realice la gestión :</p>" & vbCrLf
                .Cuerpo += vbCrLf

                If DtCompras.Rows.Count > 0 Then
                    .Cuerpo += "   <table border='1' >
                                    <tr>
                                      <td><strong>Documento</strong></td>
                                      <td><strong>Tercero</strong></td>
                                      <td><strong>Nombre</strong></td>
                                    </tr> "
                    For i = 0 To DtCompras.Rows.Count - 1
                        .Cuerpo += " <tr>
                                          <td> " & DtCompras.Rows(i)("DocAdquiriente") & "</td>
                                          <td>" & DtCompras.Rows(i)("Tercero") & "</td>
                                          <td>" & DtCompras.Rows(i)("NombreTercero") & "</td>  
                                      </tr> "

                    Next

                End If
                .Cuerpo += "</table>" & vbCrLf

                .Cuerpo += vbCrLf
                .Cuerpo += vbCrLf
                .Cuerpo += "<p>Cordialmente: " & "<br>" & vbCrLf
                .Cuerpo += Cl_VariablesGlobales.Usuario.Nombre & vbCrLf


                mail.enviar(CamposMail, True, True, EPCuenta, EPDeDir, EPDeNombre, EPPwd, EPSSL, EPHostEnvio, EPPuerto, EPCC, "0")

            End With

        Catch ex As Exception

        End Try

    End Sub

    Private Shared Function GetFormaPago(ByVal Pformapago As Integer) As Integer

        Select Case Pformapago
            Case 1
                'Efectivo
                GetFormaPago = 10
            'Case 2
            '	'Cheque
            '	GetFormaPago = 20
            'Case 3
            '	'Transferencia bancaria
            '	GetFormaPago = 41
            'Case 4
            '	'Tarjeta crédito
            '	GetFormaPago = 54
            Case 2
                'Instrumento no definido(Por defecto para V2 cuando es a Credito)
                GetFormaPago = 1
            'Case 2
            '	'Factura electrónica esperando que el adquirente la ACEPTE
            '	GetFormaPago = 24
            'Case 9
            '	'Consignación bancaria
            '	GetFormaPago = 42
            'Case 2
            '	'Servicio de pago en línea
            '	GetFormaPago = 68
            Case 5
                'Contado V2
                GetFormaPago = 1
            Case 6
                'Credito V2
                GetFormaPago = 2
            Case Else
                'Factura electrónica esperando que el adquirente la ACEPTE
                GetFormaPago = 10
        End Select

        Return GetFormaPago
    End Function

    Private Shared Function GetTerminosPago(ByVal Pterminopago As Integer) As Integer

        Select Case Pterminopago
            Case 1
                'Fin de mes
                GetTerminosPago = 2
            Case 2
                'Fecha fija
                GetTerminosPago = 3
            Case 2
                'Pago contra entrega
                GetTerminosPago = 14
            Case 2
                'Factoring
                GetTerminosPago = 78
            Case Else
                'Fecha fija
                GetTerminosPago = 3
        End Select

        Return GetTerminosPago
    End Function

    ''' <summary>
    ''' Valida parametros activos de la Transaccion para gestionar los valores
    ''' </summary>
    ''' <param name="DocumentoFE">Objeto del documento Electronico que se esta procesando</param>
    ''' <param name="TipoDoc">Indica el tipo de documento que se esta procesando</param>
    ''' <param name="DocumentoG">Documento guardado en Bd</param>
    Public Shared Sub Parametros(ByRef DocumentoFE As Object, ByVal TipoDoc As Integer, ByVal DocumentoG As TblDocumentos)

        If TransaccionG.IntSumValaTotal = 1 Then
            If TransaccionG.IntValParametro1 = 1 Then
                GenerarValoresPar(DocumentoFE, TipoDoc, TransaccionG.IntAplicaValParametro1, DocumentoG.IntValorPar1, TransaccionG.IntPorValParametro1, TransaccionG.StrDescDianVal1, TransaccionG.StrValParametro1, DocumentoG.IntSubtotal)
            End If
            If TransaccionG.IntValParametro2 = 1 Then
                GenerarValoresPar(DocumentoFE, TipoDoc, TransaccionG.IntAplicaValParametro2, DocumentoG.IntValorPar2, TransaccionG.IntPorValParametro2, TransaccionG.StrDescDianVal2, TransaccionG.StrValParametro2, DocumentoG.IntSubtotal)
            End If
            If TransaccionG.IntValParametro3 = 1 Then
                GenerarValoresPar(DocumentoFE, TipoDoc, TransaccionG.IntAplicaValParametro3, DocumentoG.IntValorPar3, TransaccionG.IntPorValParametro3, TransaccionG.StrDescDianVal3, TransaccionG.StrValParametro3, DocumentoG.IntSubtotal)
            End If
            If TransaccionG.IntValParametro4 = 1 Then
                GenerarValoresPar(DocumentoFE, TipoDoc, TransaccionG.IntAplicaValParametro4, DocumentoG.IntValorPar4, TransaccionG.IntPorValParametro4, TransaccionG.StrDescDianVal4, TransaccionG.StrValParametro4, DocumentoG.IntSubtotal)
            End If

        End If

        If DocumentoG.IntIntereses > 0 Then
            GenerarValoresPar(DocumentoFE, TipoDoc, 2, DocumentoG.IntIntereses, 0, "", "Intereses", DocumentoG.IntSubtotal)
        End If

        If DocumentoG.IntFletes > 0 Then
            GenerarValoresPar(DocumentoFE, TipoDoc, 2, DocumentoG.IntFletes, 0, "", "Flete", DocumentoG.IntSubtotal)
        End If
        If Crearlog Then
            RegistroLog.EscribirLog(New Exception(" se Valida parametros activos de la Transaccion para gestionar los valores "), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
        End If
    End Sub

    ''' <summary>
    ''' Genera los valores segun parametros de la transaccion
    ''' </summary>
    ''' <param name="DocumentoFE">Objeto del documento Electronico que se esta procesando</param>
    ''' <param name="TipoDoc">Indica el tipo de documento que se esta procesando</param>
    ''' <param name="AplicaValor">opciones: 1 - Anticipos, 2 - Cargos, 3 - Descuentos, 99 - AIU</param>
    ''' <param name="Valor">Valor ingresado en el documento</param>
    ''' <param name="Porcentaje">Porcentaje que se aplico</param>
    ''' <param name="CodDescuento">Codigo de Descuento DIAN solo para opcion de Descuento</param>
    ''' <param name="Descripcion">Descripcion de la Aplicacion</param>
    Public Shared Sub GenerarValoresPar(ByRef DocumentoFE As Object, ByVal TipoDoc As Integer, ByVal AplicaValor As Integer, ByVal Valor As Decimal, ByVal Porcentaje As Decimal, ByVal CodDescuento As String, ByVal Descripcion As String, ByVal Subtotal As Decimal)

        Dim anticipo As Object
        Dim cargo As Object
        Dim descuento As Object

        If TipoDoc = 1 Then

            Try
                If DocumentoFE.Anticipos = Nothing Then
                    DocumentoFE.Anticipos = New List(Of ServicioFactura.Anticipo)
                End If
            Catch ex As Exception
            End Try
            anticipo = New ServicioFactura.Anticipo

            Try
                If DocumentoFE.Cargos = Nothing Then
                    DocumentoFE.Cargos = New List(Of ServicioFactura.Cargo)
                End If
            Catch ex As Exception
            End Try
            cargo = New ServicioFactura.Cargo

            Try
                If DocumentoFE.Descuentos = Nothing Then
                    DocumentoFE.Descuentos = New List(Of ServicioFactura.Descuento)
                End If
            Catch ex As Exception
            End Try
            descuento = New ServicioFactura.Descuento

        ElseIf TipoDoc = 3 Then

            Try
                If DocumentoFE.Anticipos = Nothing Then
                    DocumentoFE.Anticipos = New List(Of ServicioNotaCredito.Anticipo)
                End If
            Catch ex As Exception
            End Try
            anticipo = New ServicioNotaCredito.Anticipo

            Try
                If DocumentoFE.Cargos = Nothing Then
                    DocumentoFE.Cargos = New List(Of ServicioNotaCredito.Cargo)
                End If
            Catch ex As Exception
            End Try
            cargo = New ServicioNotaCredito.Cargo

            Try
                If DocumentoFE.Descuentos = Nothing Then
                    DocumentoFE.Descuentos = New List(Of ServicioNotaCredito.Descuento)
                End If
            Catch ex As Exception
            End Try
            descuento = New ServicioNotaCredito.Descuento

        Else

            Try
                If DocumentoFE.Anticipos = Nothing Then
                    DocumentoFE.Anticipos = New List(Of ServicioNotaDebito.Anticipo)
                End If
            Catch ex As Exception
            End Try
            anticipo = New ServicioNotaDebito.Anticipo

            Try
                If DocumentoFE.Cargos = Nothing Then
                    DocumentoFE.Cargos = New List(Of ServicioNotaDebito.Cargo)
                End If
            Catch ex As Exception
            End Try
            cargo = New ServicioNotaDebito.Cargo

            Try
                If DocumentoFE.Descuentos = Nothing Then
                    DocumentoFE.Descuentos = New List(Of ServicioNotaDebito.Descuento)
                End If
            Catch ex As Exception
            End Try
            descuento = New ServicioNotaDebito.Descuento


        End If


        If AplicaValor = 1 Then
            anticipo.Codigo = DocumentoFE.Documento
            anticipo.Valor = Decimal.Round(Math.Abs(Valor), 6)
            DocumentoFE.Anticipos.Add(anticipo)
            DocumentoFE.ValorAnticipo += anticipo.Valor

        ElseIf AplicaValor = 2 Then

            cargo.Valor = Decimal.Round(Valor, 6)
            cargo.Porcentaje = Decimal.Round(Porcentaje * 100, 2)
            cargo.Descripcion = Descripcion
            DocumentoFE.Cargos.Add(cargo)
            DocumentoFE.ValorCargo += cargo.Valor

        ElseIf AplicaValor = 3 Then

            descuento.Codigo = CodDescuento
            descuento.Valor = Decimal.Round(Math.Abs(Valor), 6)
            If Porcentaje = 0 And descuento.Valor > 0 Then
                descuento.Porcentaje = Decimal.Round((descuento.Valor / Subtotal) * 100, 2)
            Else
                descuento.Porcentaje = Decimal.Round(Math.Abs(Porcentaje) * 100, 2)
            End If
            DocumentoFE.Descuentos.Add(descuento)
            DocumentoFE.ValorDescuento += descuento.Valor

        End If

        If Crearlog Then
            RegistroLog.EscribirLog(New Exception("Se Genera los valores segun parametros de la transaccion "), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
        End If
    End Sub

    Public Shared Sub CargarParametrosEnvio(ByVal PstrTransaccion As String)
        Try
            Ambiente = Cl_FuncionesBD.GetTransaccionCampoInteger(PstrTransaccion, "IntEstadoFacturaE")
            If Ambiente = 0 Then
                Cl_FuncionesForms.MensajeCritico("La Transacción no tiene configurada facturación electrónica")
                Exit Sub
            End If

            If Crearlog Then
                If Cl_Funciones.ValidarConexionInternet(True) Then
                    RegistroLog.EscribirLog(New ApplicationException(String.Format("Se tiene conexion a internet")), MensajeCategoria.Conexion, MensajeTipo.Error, MensajeAccion.consulta)
                End If
            End If


            Cl_VariablesGlobales.StrUrlProvFacturaE = Cl_Funciones.ObtenerUrlPS(1, Ambiente)
            If Cl_VariablesGlobales.StrUrlProvFacturaE = "" Then
                If Crearlog Then
                    RegistroLog.EscribirLog(New Exception(String.Format("Error al obtener la ruta del servicio: peticion realizada a {0}; Ambiente:{1}", Cl_VariablesGlobales.StrUrlRutaCloudServices, Ambiente)), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)

                End If
                Exit Sub

            Else
                If Crearlog Then
                    RegistroLog.EscribirLog(New Exception(String.Format("Se obtiene la ruta del servicio {0}", Cl_VariablesGlobales.StrUrlProvFacturaE)), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
                End If


                'obtiene la información de la transacción
                Dim Transaccion As DataTable = Cl_FuncionesBD.GetTabla("TblTransacciones", PstrTransaccion)

                'convierte el DataTable al objeto
                TransaccionG = Transaccion.DataTableToList(Of TblTransacciones)().FirstOrDefault()

                If TransaccionG.IntTipoDocumentoElectronico = 0 Then
                    Throw New ApplicationException("La Transacción no tiene configurado tipo de Documento Electrónico")
                    Exit Sub
                End If

                'Se obtiene los datos de la empresa en FE
                Try
                    DatosEmpresa = Ctl_Empresas.Obtener(Cl_VariablesGlobales.StrUrlProvFacturaE, Cl_FuncionesBD.GetEmpresaCampoString("StrSerialFacturaE"), Cl_FuncionesBD.GetEmpresaCampoString("StrNit"))
                    If Crearlog Then
                        RegistroLog.EscribirLog(New Exception(String.Format("Se consulta la empresa en Plataforma Ruta: {0};  Empresa: {1}", Cl_VariablesGlobales.StrUrlProvFacturaE, DatosEmpresa.Identificacion & " " & DatosEmpresa.RazonSocial)), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
                    End If
                Catch ex As Exception
                    If Crearlog Then
                        RegistroLog.EscribirLog(New Exception(String.Format("Error Consultando Empresa en {0}.  {1}", Cl_VariablesGlobales.StrUrlProvFacturaE, ex.Message)), MensajeCategoria.Conexion, MensajeTipo.Exito, MensajeAccion.consulta)
                    End If
                    Dim mensaje_error As String = String.Format("Error Consultando Empresa en {0}.  {1}", Cl_VariablesGlobales.StrUrlProvFacturaE, ex.Message)

                    If ex.InnerException IsNot Nothing Then
                        mensaje_error = String.Format("{0}. {1}", mensaje_error, ex.InnerException.Message)
                    End If

                    'LogExcepcion.Guardar(New Exception(mensaje_error))
                    Throw New ApplicationException(mensaje_error, ex.InnerException)
                End Try

                If DatosEmpresa.VersionDian = 0 Then
                    Throw New ApplicationException("No se encontró información del Facturador Electrónico")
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
                        Throw New ApplicationException("La Transacción no tiene configurado los valores de los parametros correctamente ")
                        Exit Sub
                    End If
                    If TransaccionG.IntMandatario = 1 And TransaccionG.IntTerceroDet = 0 Then
                        Throw New ApplicationException("La Transacción tiene configurado Mandatario y el Tercero del detalle no esta activo ")
                        Exit Sub
                    End If
                ElseIf DatosEmpresa.VersionDian = 1 And TransaccionG.IntTipoDocumentoElectronico = 4 Then
                    Throw New ApplicationException("La Transacción configurada como contingencia no aplica para la version del facturador")
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            Throw ex

        End Try


    End Sub

    Public Shared Sub GenerarDocumentoRef(ByRef DocumentoFE As Object, ByVal TipoDoc As Integer, ByVal DocumentoG As TblDocumentos, ByVal TransaccionG As TblTransacciones)

        Try

            Dim despacho As Object = Nothing
            Dim recepcion As Object = Nothing
            Dim DocAdicional As Object = Nothing


            If TipoDoc = 1 Then

                If TransaccionG.IntDocRefDian <> 5 Then
                    DocumentoFE.OrderReference = New ServicioFactura.ReferenciaAdicional
                End If

                If TransaccionG.InDespatchReference <> 5 Then
                    DocumentoFE.DespatchDocument = New List(Of ServicioFactura.ReferenciaAdicional)
                    despacho = New ServicioFactura.ReferenciaAdicional
                End If

                If TransaccionG.IntReceiptDocument <> 5 Then
                    DocumentoFE.ReceiptDocument = New List(Of ServicioFactura.ReferenciaAdicional)
                    recepcion = New ServicioFactura.ReferenciaAdicional
                End If

                If TransaccionG.IntAdditionalReference <> 5 Then
                    DocumentoFE.DocumentosReferencia = New List(Of ServicioFactura.ReferenciaAdicional)
                    DocAdicional = New ServicioFactura.ReferenciaAdicional
                End If

            ElseIf TipoDoc = 2 Then

                If TransaccionG.IntDocRefDian <> 5 Then
                    DocumentoFE.OrderReference = New ServicioNotaDebito.ReferenciaAdicional
                End If

                If TransaccionG.InDespatchReference <> 5 Then
                    DocumentoFE.DespatchDocument = New List(Of ServicioNotaDebito.ReferenciaAdicional)
                    despacho = New ServicioNotaDebito.ReferenciaAdicional
                End If

                If TransaccionG.IntReceiptDocument <> 5 Then
                    DocumentoFE.ReceiptDocument = New List(Of ServicioNotaDebito.ReferenciaAdicional)
                    recepcion = New ServicioNotaDebito.ReferenciaAdicional
                End If

                If TransaccionG.IntAdditionalReference <> 5 Then
                    DocumentoFE.DocumentosReferencia = New List(Of ServicioNotaDebito.ReferenciaAdicional)
                    DocAdicional = New ServicioNotaDebito.ReferenciaAdicional
                End If

            Else

                If TransaccionG.IntDocRefDian <> 5 Then
                    DocumentoFE.OrderReference = New ServicioNotaCredito.ReferenciaAdicional
                End If

                If TransaccionG.InDespatchReference <> 5 Then
                    DocumentoFE.DespatchDocument = New List(Of ServicioNotaCredito.ReferenciaAdicional)
                    despacho = New ServicioNotaCredito.ReferenciaAdicional
                End If

                If TransaccionG.IntReceiptDocument <> 5 Then
                    DocumentoFE.ReceiptDocument = New List(Of ServicioNotaCredito.ReferenciaAdicional)
                    recepcion = New ServicioNotaCredito.ReferenciaAdicional
                End If

                If TransaccionG.IntAdditionalReference <> 5 Then
                    DocumentoFE.DocumentosReferencia = New List(Of ServicioNotaCredito.ReferenciaAdicional)
                    DocAdicional = New ServicioNotaCredito.ReferenciaAdicional
                End If

            End If

            If TransaccionG.IntDocRefDian <> 5 Then


                Select Case TransaccionG.IntDocRefDian
                    Case 0
                        DocumentoFE.OrderReference.Documento = DocumentoG.IntDocRef.ToString
                    Case 1
                        DocumentoFE.OrderReference.Documento = DocumentoG.StrReferencia1
                    Case 2
                        DocumentoFE.OrderReference.Documento = DocumentoG.StrReferencia2
                    Case 3
                        DocumentoFE.OrderReference.Documento = DocumentoG.StrReferencia3
                    Case 4
                        DocumentoFE.OrderReference.Documento = DocumentoG.IntPedido
                End Select

            End If

            If TransaccionG.InDespatchReference <> 5 Then

                'Valida si maneja documento despacho
                Select Case TransaccionG.InDespatchReference
                    Case 0
                        despacho.Documento = DocumentoG.IntDocRef.ToString
                    Case 1
                        despacho.Documento = DocumentoG.StrReferencia1
                    Case 2
                        despacho.Documento = DocumentoG.StrReferencia2
                    Case 3
                        despacho.Documento = DocumentoG.StrReferencia3
                    Case 4
                        despacho.Documento = DocumentoG.IntPedido
                End Select

                DocumentoFE.DespatchDocument.Add(despacho)

            End If


            If TransaccionG.IntReceiptDocument <> 5 Then

                'Valida si maneja documento despacho
                Select Case TransaccionG.IntReceiptDocument
                    Case 0
                        recepcion.Documento = DocumentoG.IntDocRef.ToString
                    Case 1
                        recepcion.Documento = DocumentoG.StrReferencia1
                    Case 2
                        recepcion.Documento = DocumentoG.StrReferencia2
                    Case 3
                        recepcion.Documento = DocumentoG.StrReferencia3
                    Case 4
                        recepcion.Documento = DocumentoG.IntPedido
                End Select

                DocumentoFE.ReceiptDocument.Add(recepcion)

            End If

            If TransaccionG.IntAdditionalReference <> 5 Then

                'Valida si maneja documento despacho
                Select Case TransaccionG.IntAdditionalReference
                    Case 0
                        DocAdicional.Documento = DocumentoG.IntDocRef.ToString
                    Case 1
                        DocAdicional.Documento = DocumentoG.StrReferencia1
                    Case 2
                        DocAdicional.Documento = DocumentoG.StrReferencia2
                    Case 3
                        DocAdicional.Documento = DocumentoG.StrReferencia3
                    Case 4
                        DocAdicional.Documento = DocumentoG.IntPedido
                End Select
                If (TransaccionG.IntFechaAdditionalReference <> 0) Then
                    Select Case TransaccionG.IntFechaAdditionalReference
                        Case 1
                            DocAdicional.FechaReferencia = DocumentoG.DatFecha1
                        Case 2
                            DocAdicional.FechaReferencia = DocumentoG.DatFecha2
                        Case 3
                            DocAdicional.FechaReferencia = DocumentoG.DatFecha3
                        Case 4
                            DocAdicional.FechaReferencia = DocumentoG.DatFecha4
                    End Select
                End If
                If ((String.IsNullOrEmpty(DocAdicional.Documento) Or DocAdicional.Documento = "0") And DocumentoFE.TipoOperacion = 1) Then
                    Throw New ApplicationException("El documento adicional para el tipo de documento electónico Contingencia debe tener informacion")
                    Exit Sub
                End If

                If (String.IsNullOrEmpty(DocumentoG.StrConceptoDocAdicional)) Then
                    Throw New ApplicationException("El documento adicional no cuenta con un concepto de documento")
                    Exit Sub
                Else
                    DocAdicional.CodigoReferencia = DocumentoG.StrConceptoDocAdicional
                End If

                DocumentoFE.DocumentosReferencia.Add(DocAdicional)

            End If

        Catch ex As Exception
            Throw ex
        End Try

    End Sub


    Public Shared Sub Campos_Adicionales(ByRef Detalledoc As Object, ByVal TipoDoc As Integer, ByVal Detalle As DataTable, ByVal i As Integer)

        Dim campo_lote As Object
        Dim campo_serie As Object
        Dim campo_serie1 As Object
        Dim campo_serie2 As Object
        Dim campo_serie3 As Object
        Dim campo_talla As Object
        Dim campo_color As Object


        If TipoDoc = 1 Then

            Detalledoc.CamposAdicionales = New List(Of ServicioFactura.CampoValor)
            campo_lote = New ServicioFactura.CampoValor
            campo_serie = New ServicioFactura.CampoValor
            campo_serie1 = New ServicioFactura.CampoValor
            campo_serie2 = New ServicioFactura.CampoValor
            campo_serie3 = New ServicioFactura.CampoValor
            campo_talla = New ServicioFactura.CampoValor
            campo_color = New ServicioFactura.CampoValor
        ElseIf TipoDoc = 2 Then

            Detalledoc.CamposAdicionales = New List(Of ServicioNotaDebito.CampoValor)
            campo_lote = New ServicioNotaDebito.CampoValor
            campo_serie = New ServicioNotaDebito.CampoValor
            campo_serie1 = New ServicioNotaDebito.CampoValor
            campo_serie2 = New ServicioNotaDebito.CampoValor
            campo_serie3 = New ServicioNotaDebito.CampoValor
            campo_talla = New ServicioNotaDebito.CampoValor
            campo_color = New ServicioNotaDebito.CampoValor
        Else

            Detalledoc.CamposAdicionales = New List(Of ServicioNotaCredito.CampoValor)
            campo_lote = New ServicioNotaCredito.CampoValor
            campo_serie = New ServicioNotaCredito.CampoValor
            campo_serie1 = New ServicioNotaCredito.CampoValor
            campo_serie2 = New ServicioNotaCredito.CampoValor
            campo_serie3 = New ServicioNotaCredito.CampoValor
            campo_talla = New ServicioNotaCredito.CampoValor
            campo_color = New ServicioNotaCredito.CampoValor
        End If

        If TransaccionG.IntLote = 1 Then
            campo_lote.Valor = Detalle.Rows(i)("Lote")
            campo_lote.Descripcion = Cl_VariablesGlobales.DesLote
            Detalledoc.CamposAdicionales.add(campo_lote)
        End If

        If TransaccionG.IntManSerie = 1 And TransaccionG.IntIncrementaSerie = 0 Then
            campo_serie.Valor = Detalle.Rows(i)("Serie")
            campo_serie.Descripcion = Cl_VariablesGlobales.Serie
            Detalledoc.CamposAdicionales.add(campo_serie)
        End If

        If TransaccionG.IntManSerie1 = 1 Then
            campo_serie1.Valor = Detalle.Rows(i)("Serie1")
            campo_serie1.Descripcion = Cl_VariablesGlobales.Serie1
            Detalledoc.CamposAdicionales.add(campo_serie1)
        End If

        If TransaccionG.IntManSerie2 = 1 Then
            campo_serie2.Valor = Detalle.Rows(i)("Serie2")
            campo_serie2.Descripcion = Cl_VariablesGlobales.Serie2
            Detalledoc.CamposAdicionales.add(campo_serie2)
        End If

        If TransaccionG.IntManSerie3 = 1 Then
            campo_serie3.Valor = Detalle.Rows(i)("Serie3")
            campo_serie3.Descripcion = Cl_VariablesGlobales.Serie3
            Detalledoc.CamposAdicionales.add(campo_serie3)
        End If

        If TransaccionG.IntTalla = 1 Then
            campo_talla.Valor = Detalle.Rows(i)("Talla")
            campo_talla.Descripcion = Cl_VariablesGlobales.DesTalla
            Detalledoc.CamposAdicionales.add(campo_talla)
        End If

        If TransaccionG.IntColor = 1 Then
            campo_color.Valor = Detalle.Rows(i)("Color")
            campo_color.Descripcion = Cl_VariablesGlobales.DesColor
            Detalledoc.CamposAdicionales.add(campo_color)
        End If



    End Sub




    Public Shared Sub CrearRegistroGestionDocumental(ByVal PstrTransaccion As String, PintDocumento As Long, ByVal PstrTercero As String, ByVal PstrDccRef As String, ByVal PStrRUta As String)
        Dim StrSQL As String = ""
        Dim TipoDocumento As String = "0"
        Dim ClaseDocumento As String = "0"
        Try

            StrSQL = "Delete from  TblGestionDocumentos"
            StrSQL += " Where intempresa = " & Cl_VariablesGlobales.EmpresaActual
            StrSQL += " And inttransaccion = '" & PstrTransaccion & "'"
            StrSQL += " And intdocumento = " & PintDocumento

            Cl_Funciones.EjecutaInstruccion(StrSQL, 1)
            If String.IsNullOrEmpty(PStrRUta) Then
                Exit Sub
            End If
            StrSQL = "INSERT INTO TblGestionDocumentos (IntEmpresa,StrDocumento, StrTipoDoc , StrTercero, StrArchivo, DatFecha , IntTransaccion, IntDocumento)" & vbCrLf

            StrSQL += "SELECT " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSQL += " ,'Factura " & PstrDccRef & "'" & vbCrLf
            StrSQL += " ,'" & Cl_VariablesGlobales.TipoDocGestionDocumental & "'" & vbCrLf
            StrSQL += " ,'" & PstrTercero & "'" & vbCrLf
            StrSQL += " ,'" & PStrRUta & "'" & vbCrLf
            StrSQL += ", '" & DateTime.Now() & "'" & vbCrLf
            StrSQL += " ,'" & PstrTransaccion & "'" & vbCrLf
            StrSQL += " ," & PintDocumento & vbCrLf
            Cl_Funciones.EjecutaInstruccion(StrSQL, 1)




        Catch ex As Exception
            Throw ex
        End Try

    End Sub



    ''' <summary>
    ''' Encripta el serial de la empresa en SHA512
    ''' </summary>
    ''' <param name="strSerial">Serial de la empresa mas el nit de la compañia</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function getSHA512Hash(ByVal strSerial As String) As String

        Dim sha512Obj As New Security.Cryptography.SHA512CryptoServiceProvider
        Dim bytesToHash() As Byte = System.Text.Encoding.ASCII.GetBytes(strSerial)

        bytesToHash = sha512Obj.ComputeHash(bytesToHash)

        Dim strResult As String = ""

        For Each b As Byte In bytesToHash
            strResult += b.ToString("x2")
        Next

        Return strResult

    End Function


    Public Shared Sub CalculoImpconsumoCUFE(ByRef imp1 As Decimal, ByVal transaccion As String, ByVal documento As Integer)



        Dim StrSql As String = String.Empty
        'Se agrega validacion si tiene en el detalle impuesto de bolsa y no me afecte el CUFE por que este impuesto no hace parte en Impuesto al consumo
        StrSql = "SELECT  sum(d.IntVrImpuesto1) AS Imp_Bolsa" & vbCrLf
        StrSql += "FROM   TblDetalleDocumentos d" & vbCrLf
        StrSql += "inner join tblproductos p  on p.StrIdProducto = d.StrProducto" & vbCrLf
        StrSql += "Where d.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrSql += "And (d.IntTransaccion = '" & transaccion & "')" & vbCrLf
        StrSql += " AND (d.IntDocumento = " & documento & ")" & vbCrLf
        StrSql += " AND (p.IntAIU = " & 4 & ")" & vbCrLf
        StrSql += " And (p.IntImpConsumo > " & 0 & ")" & vbCrLf
        StrSql += " And (p.IntImpuesto1 = " & 0 & ")" & vbCrLf
        'strsql += "Group by d.StrProducto" & vbCrLf

        Dim Bolsa As Decimal = 0
        Try
            Bolsa = Decimal.Round(Cl_VariablesGlobales.RetornaSql(StrSql), 2)
        Catch ex As Exception
            Bolsa = 0
        End Try

        If Bolsa > 0 Then
            imp1 = imp1 - Bolsa
        End If

        StrSql = "SELECT  sum(d.IntVrImpuesto1) AS Imp_Bolsa" & vbCrLf
        StrSql += "FROM   TblDetalleDocumentos d" & vbCrLf
        StrSql += "inner join tblproductos p  on p.StrIdProducto = d.StrProducto" & vbCrLf
        StrSql += "Where d.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrSql += "And (d.IntTransaccion = '" & transaccion & "')" & vbCrLf
        StrSql += " AND (d.IntDocumento = " & documento & ")" & vbCrLf
        StrSql += " AND (p.IntAIU <> " & 4 & ")" & vbCrLf
        StrSql += " And (p.IntImpConsumo > " & 0 & ")" & vbCrLf
        StrSql += " And (p.IntImpuesto1 = " & 0 & ")" & vbCrLf
        'strsql += "Group by d.StrProducto" & vbCrLf

        Dim Imp_consumo_nominal As Decimal = 0
        Try
            Imp_consumo_nominal = Decimal.Round(Cl_VariablesGlobales.RetornaSql(StrSql), 2)
        Catch ex As Exception
            Imp_consumo_nominal = 0
        End Try

        If Imp_consumo_nominal > 0 Then
            imp1 = imp1 - Imp_consumo_nominal
        End If

    End Sub

	Public Shared sub EliminaDocAdquiriente(ByVal DtCompras As DataTable)

		Dim Strsql As String
		Dim i As Integer = 0
        Try
            If DtCompras.Rows.Count > 0 Then

                For i = 0 To DtCompras.Rows.Count - 1
                    'ActualizaDocAdquiernte(DtCompras.Rows(i)("IdDocumento"), 0, 0, "Documento marcado como Procesado")
					Strsql = "delete  from TblDocumentosAdquiriente"
					Strsql = Strsql & " where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
					Strsql = Strsql & " And StrIdRegistro = '" & DtCompras.Rows(i)("IdDocumento") & "'"

					Cl_Funciones.EjecutaInstruccion(StrSql, 0)

                Next

            End If
        Catch ex As Exception

        End Try

	End sub


End Class
