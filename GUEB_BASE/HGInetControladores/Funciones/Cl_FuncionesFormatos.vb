Imports System.IO
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports FworkHgi

''' <summary>
''' Clase con funciones para documentos
''' </summary>
''' <remarks></remarks>
Public Class Cl_FuncionesFormatos




    ''' <summary>
    ''' Get Sql documentos
    ''' </summary>
    ''' <param name="PDocumento"></param>
    ''' <param name="PTransaccion"></param>
    ''' <param name="PBolDesdeImprimir ">Indica si se esta cargando el sql desde el boton imprimir</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetSqlDocumentos(ByVal PTransaccion As String, ByVal PDocumento As Long, PFormato1 As Integer, Optional ByVal PBolDesdeImprimir As Boolean = False) As String
        Dim Strsql As String
        Dim StrMarcaAgua As String
        StrMarcaAgua = Cl_FuncionesBD.GetFormatoCampoString(PFormato1, "StrMarcaAgua")

        Strsql = "SELECT  TOP(1)" & vbCrLf
        Strsql += "TblDocumentos.IntEmpresa as Empresa" & vbCrLf
        Strsql += ",TblDocumentos.IntTransaccion as Transaccion" & vbCrLf
        Strsql += ",TblDocumentos.IntDocumento as Documento" & vbCrLf
        Strsql += ",TblDocumentos.DatFecha as Fecha" & vbCrLf
        Strsql += ",TblDocumentos.DatVencimiento as Vence" & vbCrLf
        Strsql += ",TblDocumentos.DatFeclDescuentoFin as FechaDesFin" & vbCrLf
        Strsql += ",TblDocumentos.StrPlazo as Plazo" & vbCrLf
        Strsql += ",TblDocumentos.StrTercero + '-' + cast(TblTerceros.IntDv as varchar) as Tercero" & vbCrLf
        Strsql += ",TblDocumentos.IntValor as Valor " & vbCrLf
        Strsql += ",TblDocumentos.IntDDescuento as Descuento" & vbCrLf
        Strsql += ",TblDocumentos.IntValDescuentoFin as DescuentoFin" & vbCrLf
        Strsql += ",TblDocumentos.IntSubTotal as SubTotal" & vbCrLf
        Strsql += ",TblDocumentos.IntIva as Iva" & vbCrLf
        Strsql += ",TblDocumentos.IntVrImpuesto1 as Impuesto1" & vbCrLf
        Strsql += ",TblDocumentos.IntRetFte as RetFte" & vbCrLf
        Strsql += ",TblDocumentos.IntRetCree as RetCree" & vbCrLf
        Strsql += ",TblDocumentos.IntRetIva as RetIva" & vbCrLf
        Strsql += ",TblDocumentos.IntRetIca as RetIca" & vbCrLf
        Strsql += ",TblDocumentos.IntTotal as Total" & vbCrLf
        Strsql += ",TblDocumentos.IntNeto as Neto" & vbCrLf
        Strsql += ",TblDocumentos.IntPago as Pago" & vbCrLf
        Strsql += ",TblDocumentos.IntCambio as Cambio" & vbCrLf
        Strsql += ",TblDocumentos.IntCaja as Caja" & vbCrLf
        Strsql += ",TblDocumentos.IntIntereses as Intereses" & vbCrLf
        Strsql += ",TblDocumentos.IntCostoAgregado as CostoAgregado" & vbCrLf
        Strsql += ",TblDocumentos.IntFletes as Fletes" & vbCrLf

        Strsql += ",TblDocumentos.IntPorDescuento as PorDescuento" & vbCrLf
        Strsql += ",TblDocumentos.IntPorDescuentoFin as PorDescuentoFin" & vbCrLf
        Strsql += ",TblDocumentos.StrObservaciones as Observaciones" & vbCrLf
        Strsql += ",TblDocumentos.StrCampo1 as Campo1" & vbCrLf

        Strsql += ",TblDocumentos.IntDocRef as DocRef" & vbCrLf
        Strsql += ",TblDocumentos.Impresiones as Impresiones" & vbCrLf
        'Strsql += ",TblDocumentos.StrReferencia as Referencia" & vbCrLf
        Strsql += ",TblDocumentos.StrReferencia1 as Referencia1" & vbCrLf
        Strsql += ",TblDocumentos.StrReferencia2 as Referencia2" & vbCrLf
        Strsql += ",TblDocumentos.StrReferencia3 as Referencia3" & vbCrLf
        Strsql += ",TblDocumentos.IntPedido as NroPedido" & vbCrLf
        Strsql += ",TblDocumentos.IntValorPar1 as ValorPar1" & vbCrLf
        Strsql += ",TblDocumentos.IntValorPar2 as ValorPar2" & vbCrLf
        Strsql += ",TblDocumentos.IntValorPar3 as ValorPar3" & vbCrLf
        Strsql += ",TblDocumentos.IntValorPar4 as ValorPar4" & vbCrLf
        Strsql += ",TblDocumentos.DatFechaGra as FechaGra" & vbCrLf
        Strsql += ",TblDocumentos.StrUsuarioGra as UsuarioGra" & vbCrLf
        Strsql += ",TblDocumentos.IntValor1 as Valor1" & vbCrLf
        Strsql += ",TblDocumentos.IntValor2 as Valor2" & vbCrLf
        Strsql += ",TblDocumentos.IntValor3 as Valor3" & vbCrLf
        Strsql += ",TblDocumentos.IntValor4 as Valor4" & vbCrLf
        Strsql += ",TblDocumentos.IntCuotas as Cuotas" & vbCrLf
        Strsql += ",TblDocumentos.DatFecha1 as Fecha1" & vbCrLf
        Strsql += ",TblDocumentos.DatFecha2 as Fecha2" & vbCrLf
        Strsql += ",TblDocumentos.DatFecha3 as Fecha3" & vbCrLf
        Strsql += ",TblDocumentos.DatFecha4 as Fecha4" & vbCrLf
        Strsql += ",TblDocumentos.IntCartera as Cartera" & vbCrLf
        Strsql += ",TblDocumentos.IntEstado as Estado" & vbCrLf
        Strsql += ",TblDocumentos.StrFacturaECufe as FacturaECufe" & vbCrLf
        Strsql += ",TblDocumentos.IntPuntos as PCPuntos" & vbCrLf
        Strsql += ",TblDocumentos.DatVencimientoPuntos as PCFechavencPuntos" & vbCrLf
        Strsql += ",TblDocumentos.IntSaldoPuntos as PCSaldoPuntos" & vbCrLf
        Strsql += ",TblDocumentos.IntPuntosPVenc as PCPuntosPVenc" & vbCrLf
        Strsql += ",TblEmpresas.IntTipoPuntos as PCTipoPuntos" & vbCrLf

        Strsql += ",CASE " & vbCrLf
        Strsql += "When TblFacturaE.StrCodigoQR IS NOT NULL THEN TblFacturaE.StrCodigoQR" & vbCrLf
        Strsql += "else " & vbCrLf
        Strsql += "dbo.GenerarQR(TblDocumentos.intEmpresa,TblDocumentos.intTransaccion,TblDocumentos.intdocumento,TblTransacciones.intTipoDocumentoElectronico)" & vbCrLf
        Strsql += "End as Codigo_QR" & vbCrLf

        Strsql += ",CASE " & vbCrLf
        'Strsql += "When 0 THEN ''" & vbCrLf
        If PBolDesdeImprimir Then
            Strsql += "When TblFacturaE.IntEstado <= 200 THEN 'DOCUMENTO SIN VALIDAR POR LA DIAN'  " & vbCrLf
        End If
        Strsql += "When TblDocumentos.IntEstado = 2 THEN 'ANULADO'  " & vbCrLf
        'Strsql += "else  TblTransacciones.StrMarcaAgua" & vbCrLf
        Strsql += "else '" & StrMarcaAgua & "'" & vbCrLf
        Strsql += "End as MarcaAgua" & vbCrLf


        Strsql += ",QryPuntos.IntPuntos as PuntosAc" & vbCrLf


        Strsql += ",CONVERT(NVARCHAR ,TblDocumentos.DatVencimiento,112) as VenceTexto"


        'Strsql += ",dbo.MontoEscrito(Round(TblDocumentos.IntTotal,0)) + ' " & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrMoneda") & "' as MontoEscrito" & vbCrLf
        'Strsql += ",dbo.MontoEscrito(Round(TblDocumentos.IntNeto,0)) + ' " & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrMoneda") & "' as MontoEscritoNeto" & vbCrLf

        Strsql += ",dbo.MontoEscrito(TblDocumentos.IntTotal,'" & Cl_VariablesGlobales.Usuario.Moneda & "')  as MontoEscrito" & vbCrLf
        Strsql += ",dbo.MontoEscrito(TblDocumentos.IntNeto,'" & Cl_VariablesGlobales.Usuario.Moneda & "')  as MontoEscritoNeto" & vbCrLf


        'Strsql += ",'(415)' + " & CampoEsp("TblEmpresas.StrEan", 13)

        'Strsql += ",'(415)' + TblEmpresas.StrEan + '(8020)' + CAST(TblDocumentos.IntDocumento as nvarchar) + '(3900)' + CAST(CAST(TblDocumentos.IntTotal as Decimal(18,0)) as nvarchar) + '(96)' + CONVERT(NVARCHAR ,TblDocumentos.DatVencimiento,112)as CodBarraRecaudoP" & vbCrLf
        'Strsql += ",'(415)' + " & CampoEsp("TblEmpresas.StrEan", 13) & " + '(8020)' + CAST(TblDocumentos.IntDocumento as nvarchar) + '(3900)' + CAST(CAST(TblDocumentos.IntTotal as Decimal(18,0)) as nvarchar) + '(96)' + CONVERT(NVARCHAR ,TblDocumentos.DatVencimiento,112)as CodBarraRecaudoP" & vbCrLf
        'Strsql += ",'415' + TblEmpresas.StrEan + '8020' + CAST(TblDocumentos.IntDocumento as nvarchar) + '3900' + CAST(CAST(TblDocumentos.IntTotal as Decimal(18,0)) as nvarchar) + '96' + CONVERT(NVARCHAR ,TblDocumentos.DatVencimiento,112)as CodBarraRecaudo" & vbCrLf
        'Strsql += ",'415' + " & CampoEsp("TblEmpresas.StrEan", 13) & " + '8020' + CAST(TblDocumentos.IntDocumento as nvarchar) + '3900' + CAST(CAST(TblDocumentos.IntTotal as Decimal(18,0)) as nvarchar) + '96' + CONVERT(NVARCHAR ,TblDocumentos.DatVencimiento,112)as CodBarraRecaudo" & vbCrLf
        Strsql += ",TblEmpresas.StrEmpresa as EmpresaNombre" & vbCrLf
        Strsql += ",TblEmpresas.StrNit + '-' + cast(TblEmpresas.StrDV as nvarchar) as EmpresaNit" & vbCrLf
        Strsql += ",TblEmpresas.StrNit as EmpresaNitSinDv" & vbCrLf
        Strsql += ",TblEmpresas.StrDireccion as EmpresaDireccion" & vbCrLf
        Strsql += ",TblEmpresas.StrEAN as EmpresaEAN" & vbCrLf
        'Strsql += ",TblEmpresas.StrEAN as EAN" & vbCrLf


        Strsql += ",TblEmpresas.StrTelefono as EmpresaTelefono" & vbCrLf
        Strsql += ",TblEmpresas.StrFax as EmpresaFax" & vbCrLf
        Strsql += ",TblEmpresas.Logo as Logo" & vbCrLf
        Strsql += ",TblEmpresas.StrActividad as EmpresaActividad" & vbCrLf
        Strsql += ",CiudadEmpresa.StrDescripcion as EmpresaCiudadDes" & vbCrLf
        Strsql += ",TblTransacciones.StrDescripcion as TransaccionDes" & vbCrLf
        Strsql += ",TblTransacciones.StrResolucion as TransaccionResDian" & vbCrLf
        Strsql += ",TblTransacciones.StrPrefijo as TransaccionPrefijo" & vbCrLf
        Strsql += ",TblTerceros.StrNombre as TerceroNombre" & vbCrLf
        Strsql += ",TblTerceros.StrNombreComercial as TerceroNombreComercial" & vbCrLf
        Strsql += ",TblTerceros.StrDireccion as TerceroDireccion" & vbCrLf
        Strsql += ",TblTerceros.StrDireccion2 as TerceroDireccionAlterna" & vbCrLf
        Strsql += ",TblTerceros.StrTelefono as TerceroTelefono" & vbCrLf
        Strsql += ",TblTerceros.StrCelular as TerceroCelular" & vbCrLf
        Strsql += ",TblTerceros.StrFax as TerceroFax" & vbCrLf
        Strsql += ",TblTerceros.StrDato0 as TerceroDato0" & vbCrLf
        Strsql += ",TblTerceros.StrDato1 as TerceroDato1" & vbCrLf
        Strsql += ",TblTerceros.StrDato2 as TerceroDato2" & vbCrLf
        Strsql += ",TblTerceros.StrDato3 as TerceroDato3" & vbCrLf
        Strsql += ",TblTerceros.StrDato4 as TerceroDato4" & vbCrLf
        Strsql += ",TblTerceros.StrDato5 as TerceroDato5" & vbCrLf
        Strsql += ",TblTerceros.StrDato6 as TerceroDato6" & vbCrLf
        Strsql += ",TblTerceros.StrDato7 as TerceroDato7" & vbCrLf
        Strsql += ",TblTerceros.IntIdentificacion as TerceroCodAux" & vbCrLf
        Strsql += ",TblTerceros.StrMail as TerceroEMail" & vbCrLf
        Strsql += ",TblTerceros.StrMailFE as TerceroEMailFE" & vbCrLf
        Strsql += ",TblTerceros.StrContactoComercal as TerceroContactoComercial" & vbCrLf
        Strsql += ",TblTerceros.StrCuenta as TerceroCuentaBanco" & vbCrLf
        Strsql += ",TblTerceros.IntTipoCuenta as TerceroTipoCuentaBanco" & vbCrLf
        Strsql += ",TblTerceros.StrEntidad as TerceroBanco" & vbCrLf
        Strsql += ",TblTerceros.IntPlazo as TerceroPlazo" & vbCrLf
        Strsql += ",TblTerceros.IntDescuento as TerceroDescuento" & vbCrLf
        Strsql += ",TblTercerosAux.StrIdTercero as TerceroAux" & vbCrLf
        Strsql += ",TblTercerosAux.StrNombre as TerceroAuxNombre" & vbCrLf
        Strsql += ",TblTercerosAux.StrIdTercero + '-' + cast(TblTercerosAux.IntDv as nvarchar) as TerceroAuxNit" & vbCrLf
        Strsql += ",TblTercerosAux.StrDireccion as TerceroAuxDireccion" & vbCrLf
        Strsql += ",TblTercerosAux.StrTelefono as TerceroAuxTelefono" & vbCrLf
        Strsql += ",TblTercerosAux.StrMail as TerceroAuxEMail" & vbCrLf

        Strsql += ",TblTerParametro1.StrIdParametro as TerParametro1" & vbCrLf
        Strsql += ",TblTerParametro1.StrDescripcion as TerParametro1Des" & vbCrLf
        Strsql += ",TblTerParametro2.StrIdParametro as TerParametro2" & vbCrLf
        Strsql += ",TblTerParametro2.StrDescripcion as TerParametro2Des" & vbCrLf
        Strsql += ",TblTerParametro3.StrIdParametro as TerParametro3" & vbCrLf
        Strsql += ",TblTerParametro3.StrDescripcion as TerParametro3Des" & vbCrLf
        Strsql += ",TblTerParametro4.StrIdParametro as TerParametro4" & vbCrLf
        Strsql += ",TblTerParametro4.StrDescripcion as TerParametro4Des" & vbCrLf
        Strsql += ",TblTerParametro5.StrIdParametro as TerParametro5" & vbCrLf
        Strsql += ",TblTerParametro5.StrDescripcion as TerParametro5Des" & vbCrLf

        Strsql += ",TblVinculados.IntIdVinculado as DependenciaCodigo" & vbCrLf
        Strsql += ",TblVinculados.StrNombre as DependenciaNombre" & vbCrLf
        Strsql += ",TblVinculados.StrDireccion as DependenciaDireccion" & vbCrLf
        Strsql += ",TblVinculados.StrTelefono as DependenciaTelefono" & vbCrLf
        Strsql += ",TblVinculados.StrEan as DependenciaEan" & vbCrLf
        Strsql += ",TblVinculados.StrContacto as DependenciaContacto" & vbCrLf


        Strsql += ",TblCiudades.StrIdCiudad as TerceroCiudad" & vbCrLf
        Strsql += ",TblCiudades.StrDescripcion as TerceroCiudadDes" & vbCrLf
        Strsql += ",TblCiudadesTerceroAux.StrDescripcion as TerceroAuxCiudadDes" & vbCrLf

        Strsql += ",TblCiudadesVin.StrIdCiudad as DependenciaCiudad" & vbCrLf
        Strsql += ",TblCiudadesVin.StrDescripcion as DependenciaCiudadDes" & vbCrLf

        Strsql += ",TblZonas.StrIdZona as TerceroZona" & vbCrLf
        Strsql += ",TblZonas.StrDescripcion as TerceroZonaDes" & vbCrLf
        Strsql += ",TblZonasVin.StrIdZona as DependenciaZona" & vbCrLf
        Strsql += ",TblZonasVin.StrDescripcion as DependenciaZonaDes" & vbCrLf



        Strsql += ",TblBarrios.StrIdBarrio as TerceroBarrio" & vbCrLf
        Strsql += ",TblBarrios.StrDescripcion as TerceroBarrioDes" & vbCrLf

        Strsql += ",TblBarriosVin.StrIdBarrio as DependenciaBarrio" & vbCrLf
        Strsql += ",TblBarriosVin.StrDescripcion as DependenciaBarrioDes" & vbCrLf


        Strsql += ",TblSectores.StrIdSector as TerceroSector" & vbCrLf
        Strsql += ",TblSectores.StrDescripcion as TerceroSectorDes" & vbCrLf

        Strsql += ",TblSectoresVin.StrIdSector as DependenciaSector" & vbCrLf
        Strsql += ",TblSectoresVin.StrDescripcion as DependenciaSectorDes" & vbCrLf

        Strsql += ",TblRegimenTrib.IntIdRegimen as TerceroRegimen" & vbCrLf
        Strsql += ",TblRegimenTrib.StrDescripcion as TerceroRegimenDes" & vbCrLf
        Strsql += ",TblEntidades.StrIdEntidad as Entidad" & vbCrLf
        Strsql += ",TblEntidades.StrDescripcion as EntidadDes" & vbCrLf


        Strsql += ",TblVendedores.StrIdVendedor as Vendedor" & vbCrLf
        Strsql += ",TblVendedores.StrNombre as VendedorNom" & vbCrLf
        Strsql += ",TblVendedoresVin.StrIdVendedor as DependenciaVendedor" & vbCrLf
        Strsql += ",TblVendedoresVin.StrNombre as DependenciaVendedorNom" & vbCrLf

        Strsql += ",TblSucursales.StrIdSucursal as Sucursal" & vbCrLf
        Strsql += ",TblSucursales.StrDescripcion as SucursalDes" & vbCrLf
        Strsql += ",TblCCosto.StrIdCcosto as CCosto" & vbCrLf
        Strsql += ",TblCCosto.StrDescripcion as CCostoDes" & vbCrLf
        Strsql += ",TblSubCCosto.StrIdSubCcosto as SubCCosto" & vbCrLf
        Strsql += ",TblSubCCosto.StrDescripcion as SubCCostoDes" & vbCrLf

        Strsql += ",TblClases.StrIdClase as Clase" & vbCrLf
        Strsql += ",TblClases.StrDescripcion as ClaseDes" & vbCrLf

        Strsql += ",TblBodegas.IntIdBodega as Bodega" & vbCrLf
        Strsql += ",TblBodegas.StrBodega as BodegaDes" & vbCrLf

        Strsql += ",TblBodegasAux.IntIdBodega as BodegaAux" & vbCrLf
        Strsql += ",TblBodegasAux.StrBodega as BodegaAuxDes" & vbCrLf

        Strsql += ",TblReferencias.StrIdReferencia as Referencia" & vbCrLf
        Strsql += ",TblReferencias.StrDescripcion as ReferenciaDes" & vbCrLf
        Strsql += ",TblReferencias.StrModelo as ReferenciaModelo" & vbCrLf
        Strsql += ",TblReferencias.StrMarca as ReferenciaMarca" & vbCrLf
        Strsql += ",TblReferenciaMarca.StrDescripcion as ReferenciaMarcaDes" & vbCrLf
        Strsql += ",TblReferencias.Strlinea as ReferenciaLinea" & vbCrLf
        Strsql += ",TblReferenciaLinea.StrDescripcion as ReferenciaLineaDes" & vbCrLf

        Strsql += ",TblLocales.StrIdLocal as Local" & vbCrLf
        Strsql += ",TblLocales.StrDescripcion as LocalDes" & vbCrLf
        Strsql += ",TblLocales.StrUbicacion as LocalDireccion" & vbCrLf
        Strsql += ",TblLocales.StrCaracteristicas as LocalCaracteristicas" & vbCrLf
        Strsql += ",TblLocales.Incentivo1 as LocalIncentivo1" & vbCrLf
        Strsql += ",TblLocales.Dias1 as LocalDias1" & vbCrLf

        Strsql += ",TblLocales.Incentivo2 as LocalIncentivo2" & vbCrLf
        Strsql += ",TblLocales.Dias2 as LocalDias2" & vbCrLf

        Strsql += ",TblLocales.Incentivo3 as LocalIncentivo3" & vbCrLf
        Strsql += ",TblLocales.Dias3 as LocalDias3" & vbCrLf


        Strsql += ",TblArrendatarios.StrIdTercero as Arrendatario" & vbCrLf
        Strsql += ",TblArrendatarios.StrNombre as ArrendatarioNom" & vbCrLf

        Strsql += ",TblMonedas.StrIdMoneda as Moneda" & vbCrLf
        Strsql += ",TblMonedas.StrDescripcion as MonedaDes" & vbCrLf

        Strsql += ",TblTiposEvento.StrIdTipo as TipoEvento" & vbCrLf
        Strsql += ",TblTiposEvento.StrDescripcion as TipoEventoDes" & vbCrLf

        Strsql += ",TblTransportadores.StrIdTransportador as Transportador" & vbCrLf
        Strsql += ",TblTransportadores.StrDescripcion as TransportadorDes" & vbCrLf

        Strsql += ",TblProductos.StrIdProducto as ProductoP" & vbCrLf
        Strsql += ",TblProductos.StrDescripcion as ProductoPDes" & vbCrLf

        Strsql += ",TblDocParametro1.StrIdCodigo as ParamDoc1" & vbCrLf
        Strsql += ",TblDocParametro1.StrDescripcion as ParamDoc1Des" & vbCrLf

        'Strsql += ",TblContactos.StrIdContacto as ContactoDependencia" & vbCrLf

        Strsql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "' as Usuario" & vbCrLf
        Strsql += ",'" & Cl_VariablesGlobales.Usuario.Nombre & "' as UsuarioNom" & vbCrLf
        ''optiene los puntos disponibles
        Strsql += ",QrySaldosPuntos.saldoFinal as PuntosDisponibles" & vbCrLf
        Strsql += ",TblEventos.IntIdEvento as Caso" & vbCrLf
        Strsql += ", TblFormasdePagoDIAN.StrIdCodigo as FpagoDian " & vbCrLf
        Strsql += ", TblFormasdePagoDIAN.StrDescripcion as FpagoDianDes " & vbCrLf
        Strsql += "  , TRFactura.StrPrefijo as TranAuxPrefijo " & vbCrLf
        Strsql += ", DocFactura.StrFacturaECufe As DocAuxCufe " & vbCrLf
        Strsql += ", DocFactura.DatFecha as DocAuxFecha " & vbCrLf
        Strsql += ",TblConceptosNotasDIAN.IntIdCodigo as ConceptosNotasDIAN " & vbCrLf
        Strsql += ",TblConceptosNotasDIAN.StrDescripcion as ConceptosNotasDIANDes " & vbCrLf

        Strsql += "FROM TblDocumentos" & vbCrLf
        Strsql += "LEFT JOIN TblEmpresas On TblDocumentos.IntEmpresa = TblEmpresas.IntIdEmpresa" & vbCrLf
        Strsql += "LEFT JOIN TblTransacciones On TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa And TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
        Strsql += "LEFT JOIN TblTerceros On TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
        'Strsql += "LEFT JOIN TblContactos On TblContactos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
        Strsql += "LEFT JOIN TblTerceros As TblTercerosAux On TblDocumentos.StrTerceroAux = TblTercerosAux.StrIdTercero" & vbCrLf
        Strsql += "LEFT JOIN TblTerParametro1 On TblTerParametro1.StrIdParametro = TblTerceros.StrParametro1" & vbCrLf
        Strsql += "LEFT JOIN TblTerParametro2 On TblTerParametro2.StrIdParametro = TblTerceros.StrParametro2" & vbCrLf
        Strsql += "LEFT JOIN TblTerParametro3 On TblTerParametro3.StrIdParametro = TblTerceros.StrParametro3" & vbCrLf
        Strsql += "LEFT JOIN TblTerParametro4 On TblTerParametro4.StrIdParametro = TblTerceros.StrParametro4" & vbCrLf
        Strsql += "LEFT JOIN TblTerParametro5 On TblTerParametro5.StrIdParametro = TblTerceros.StrParametro5" & vbCrLf
        Strsql += "LEFT JOIN TblCiudades On TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
        Strsql += "LEFT JOIN TblCiudades As CiudadEmpresa On TblEmpresas.StrCiudad = CiudadEmpresa.StrIdCiudad" & vbCrLf
        Strsql += "LEFT JOIN TblZonas On TblCiudades.StrZona = TblZonas.StrIdZona" & vbCrLf
        Strsql += "LEFT JOIN TblSectores On TblTerceros.StrSector = TblSectores.StrIdSector" & vbCrLf
        Strsql += "LEFT JOIN TblBarrios On TblTerceros.StrBarrio = TblBarrios.StrIdBarrio" & vbCrLf
        Strsql += "LEFT JOIN TblRegimenTrib On TblTerceros.IntRegimen = TblRegimenTrib.IntIdRegimen" & vbCrLf
        Strsql += "LEFT JOIN TblEntidades On TblTerceros.StrEntidad = TblEntidades.StrIdEntidad" & vbCrLf
        Strsql += "LEFT JOIN QryPuntos On TblTerceros.StrIdTercero = QryPuntos.StrTercero" & vbCrLf

        Strsql += "LEFT JOIN TblVendedores On TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor" & vbCrLf
        Strsql += "LEFT JOIN TblVinculados On TblDocumentos.IntVinculado = TblVinculados.IntIdVinculado And TblDocumentos.StrTercero = TblVinculados.StrTercero" & vbCrLf
        Strsql += "LEFT JOIN TblCiudades As TblCiudadesVin On TblVinculados.StrZona = TblCiudadesVin.StrIdCiudad" & vbCrLf
        Strsql += "LEFT JOIN TblZonas As TblZonasVin On TblCiudadesVin.StrZona = TblZonasVin.StrIdZona" & vbCrLf
        Strsql += "LEFT JOIN TblBarrios As TblBarriosVin On  TblVinculados.StrBarrio = TblBarriosVin.StrIdBarrio" & vbCrLf
        Strsql += "LEFT JOIN TblSectores As TblSectoresVin On  TblVinculados.StrSector = TblSectoresVin.StrIdSector" & vbCrLf
        Strsql += "LEFT JOIN TblVendedores As TblVendedoresVin On  TblVinculados.StrVendedor = TblVendedoresVin.StrIdVendedor" & vbCrLf

        Strsql += "LEFT JOIN TblCiudades As TblCiudadesTerceroAux On TblTercerosAux.StrCiudad = TblCiudadesTerceroAux.StrIdCiudad" & vbCrLf
        Strsql += "LEFT JOIN TblSucursales On TblDocumentos.IntEmpresa = TblSucursales.IntEmpresa  And  TblDocumentos.StrSucursal = TblSucursales.StrIdSucursal" & vbCrLf
        Strsql += "LEFT JOIN TblCCosto On TblDocumentos.IntEmpresa = TblCCosto.IntEmpresa And TblDocumentos.StrCCosto = TblCCosto.StrIdCCosto" & vbCrLf
        Strsql += "LEFT JOIN TblSubCCosto On TblDocumentos.IntEmpresa = TblSubCCosto.IntEmpresa And TblDocumentos.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" & vbCrLf
        Strsql += "LEFT JOIN TblReferencias On TblDocumentos.StrReferencia = TblReferencias.StrIdReferencia" & vbCrLf
        Strsql += "LEFT JOIN TblReferenciaMarca On TblReferenciaMarca.StridReferenciamarca = TblReferencias.StrMarca" & vbCrLf
        Strsql += "LEFT JOIN TblReferenciaLinea On TblReferenciaLinea.StridReferenciaLinea = TblReferencias.StrLinea" & vbCrLf
        Strsql += "LEFT JOIN TblBodegas On TblDocumentos.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
        Strsql += "LEFT JOIN TblBodegas As TblBodegasAux On TblDocumentos.IntBodegaDes = TblBodegasAux.IntIdBodega" & vbCrLf
        'Strsql += "LEFT JOIN TblLocales  On TblDocumentos.IntDocRef = TblLocales.StrIdLocal" & vbCrLf
        Strsql += "LEFT JOIN TblLocales  On TblDocumentos.StrLocal = TblLocales.StrIdLocal" & vbCrLf
        Strsql += "LEFT JOIN TblTerceros As TblArrendatarios  On TblLocales.StrArrendatario = TblArrendatarios.StrIdTercero" & vbCrLf
        Strsql += "LEFT JOIN TblMonedas   On TblDocumentos.StrMoneda = TblMonedas.StrIdMoneda" & vbCrLf
        Strsql += "LEFT JOIN TblTiposEvento   On TblDocumentos.StrTipoEvento = TblTiposEvento.StrIdTipo" & vbCrLf
        Strsql += "LEFT JOIN TblTransportadores   On TblDocumentos.StrTransportador = TblTransportadores.StrIdTransportador" & vbCrLf
        Strsql += "LEFT JOIN TblProductos   On TblDocumentos.StrProductoP = TblProductos.StrIdProducto" & vbCrLf
        Strsql += "LEFT JOIN TblDocParametro1 On TblDocParametro1.StrIdCodigo = TblDocumentos.StrParametroDoc" & vbCrLf
        Strsql += "LEFT JOIN QrySaldosPuntos On TblDocumentos.IntEmpresa = QrySaldosPuntos.IntEmpresa And TblDocumentos.IntAno = QrySaldosPuntos.IntAno And TblDocumentos.IntPeriodo = QrySaldosPuntos.IntPeriodo And TblDocumentos.StrTercero = QrySaldosPuntos.StrTercero" & vbCrLf
        Strsql += "LEFT JOIN TblEventos On TblEventos.IntEmpresa = TblDocumentos.IntEmpresa And TblEventos.IntTransaccion = TblDocumentos.IntTransaccion And  TblEventos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
        Strsql += "LEFT JOIN TblClases   On TblDocumentos.StrClase = TblClases.StrIdClase" & vbCrLf
        Strsql += "LEFT JOIN TblFacturaE On TblDocumentos.IntEmpresa = TblFacturaE.IntEmpresa And TblDocumentos.IntTransaccion = TblFacturaE.IntTransaccion And TblDocumentos.Intdocumento = tblFacturae.Intdocumento" & vbCrLf
        Strsql += "LEFT JOIN  TblFormasdePagoDIAN On  TblDocumentos.StrFormaDePagoDian = TblFormasdePagoDIAN.StrIdCodigo " & vbCrLf
        Strsql += " Left Join TblTransacciones TRFactura  On TblDocumentos.IntEmpresa =  TRFactura.IntEmpresa And  TblDocumentos.IntTranAux =  TRFactura.IntIdTransaccion " & vbCrLf
        Strsql += "Left Join TblDocumentos DocFactura On TblDocumentos.IntEmpresa =  DocFactura.IntEmpresa And TblDocumentos.IntTranAux =  DocFactura.IntTransaccion And TblDocumentos.IntDocRef =  DocFactura.IntDocumento " & vbCrLf
        Strsql += "Left Join TblConceptosNotasDIAN On TblDocumentos.IntConceptoNotasDian = TblConceptosNotasDIAN.IntIdCodigo And TblTransacciones.IntTipoDocumentoElectronico = TblConceptosNotasDIAN.IntTipo " & vbCrLf

        Strsql += "WHERE" & vbCrLf
        Strsql += "TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And TblDocumentos.IntTransaccion = '" & PTransaccion & "'" & vbCrLf
        Strsql += "AND TblDocumentos.IntDocumento = " & PDocumento & vbCrLf

        Return Strsql
    End Function
    ''' <summary>
    ''' DataSet de Documentos
    ''' </summary>
    ''' <param name="sql"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetDataSetDocumentos(ByVal sql As String) As DataSet
        Dim cmd As New Cl_EjecutarSQL
        Return cmd.SelectSqlDataSet(sql, "Datos")
    End Function

    ''' <summary>
    ''' Sql DetalleDocumentos
    ''' </summary>
    ''' <returns>SQL DETALLE DOC</returns>
    ''' <remarks></remarks>
    Public Shared Function GetSqlDetalleDocAgrupado(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PCondicion As String) As String
        Dim StrSql As String = ""
        Dim ImprimeCantidad0 As Byte
        Dim GbytManejaInteres As Byte
        GbytManejaInteres = Cl_FuncionesBD.GetTransaccionCampoInteger(PTransaccion, "IntManInteres")
        ImprimeCantidad0 = Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntImprimeCant0")
        StrSql += "SELECT" & vbCrLf


        StrSql += "TblDetalleDocumentos.IntEmpresa as Empresa" & vbCrLf
        StrSql += ",TblDetalleDocumentos.IntTransaccion as Transaccion" & vbCrLf
        StrSql += ",TblDetalleDocumentos.IntDocumento as Documento" & vbCrLf
        StrSql += ",TblDetalleDocumentos.StrProducto as Producto" & vbCrLf
        StrSql += ",Min(TblDetalleDocumentos.StrDescripcion1) as Detalle" & vbCrLf

        StrSql += ",Sum(TblDetalleDocumentos.IntCantidadDoc) as Cantidad" & vbCrLf
        StrSql += ",Sum(TblDetalleDocumentos.IntCantidad) as CantidadK" & vbCrLf
        StrSql += ",Avg(TblDetalleDocumentos.IntFactor) as Factor" & vbCrLf
        StrSql += ",Avg(TblDetalleDocumentos.IntValorUnitario) as VrUnitario" & vbCrLf
        StrSql += ",Sum(TblDetalleDocumentos.IntValorTotal) as VrTotal" & vbCrLf

        StrSql += ",Sum(TblDetalleDocumentos.IntValorIva) as VrIva" & vbCrLf
        StrSql += ",Sum(TblDetalleDocumentos.IntVrImpuesto1) as VrImpuesto1" & vbCrLf
        StrSql += ",Sum(TblDetalleDocumentos.IntValorDescuento) as VrDescuento" & vbCrLf
        StrSql += ",avg(TblDetalleDocumentos.IntPorDescuento) as PorDescuento" & vbCrLf
        StrSql += ",Sum(TblDetalleDocumentos.IntCostoAgregado) as CostoAgregado" & vbCrLf
        'StrSql += ",Cast(TblDetalleDocumentos.StrSerie as Integer) as Serie" & vbCrLf
        StrSql += ",Min(TblDetalleDocumentos.StrSerie) as Serie" & vbCrLf
        StrSql += ",Min(TblDetalleDocumentos.StrSerie1)  as Serie1" & vbCrLf
        StrSql += ",Min(TblDetalleDocumentos.StrSerie2)  as Serie2" & vbCrLf
        StrSql += ",Min(TblDetalleDocumentos.IntDocRefD)  as DocRef" & vbCrLf
        StrSql += ",Min(TblDetalleDocumentos.IntId)  as Id" & vbCrLf
        StrSql += ",Min(TblDetalleDocumentos.DatFecha1)  as Fecha1" & vbCrLf
        StrSql += ",Min(TblDetalleDocumentos.DatFecha2)  as Fecha2" & vbCrLf
        StrSql += ",Min(TblDetalleDocumentos.IntTipo)  as Tipo" & vbCrLf
        StrSql += ",Sum(TblDetalleDocumentos.IntValorTotal + TblDetalleDocumentos.IntValorIva) as VrTotalMasIva" & vbCrLf
        StrSql += ",Sum(TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento + TblDetalleDocumentos.IntValorIva) as VrTotalMenDesMasIva" & vbCrLf
        StrSql += ",Sum(TblDetalleDocumentos.IntCantidadDoc * TblProductos.IntControl) as Control" & vbCrLf
        StrSql += ",Sum(TblDocumentos.IntValorPar1)  as DocumentoValorPar1" & vbCrLf
        StrSql += ",Sum(TblDocumentos.IntValorPar2)  as DocumentoValorPar2" & vbCrLf
        StrSql += ",Sum(TblDocumentos.IntValorPar3)  as DocumentoValorPar3" & vbCrLf
        StrSql += ",Sum(TblDocumentos.IntValorPar4)  as DocumentoValorPar4" & vbCrLf
        StrSql += ",Min(TblDocumentos.IntPorDescuento) as DocumentoPorDescuento" & vbCrLf
        StrSql += ",Min(TblTerceros.IntDescuento) as TerceroDescuento" & vbCrLf
        StrSql += ",Min(TblProductos.StrDescripcion) as ProductoDes" & vbCrLf
        StrSql += ",Min(TblProductos.StrAuxiliar) as ProductoEAN" & vbCrLf
        StrSql += ",Min(TblImagenes.Imagen) as ProductoFoto" & vbCrLf
        StrSql += ",Min(TblProductos.StrParam1) as ProductoParam1" & vbCrLf
        StrSql += ",Min(TblProductos.StrParam2) as ProductoParam2" & vbCrLf
        StrSql += ",Min(TblProductos.StrParam3) as ProductoParam3" & vbCrLf
        StrSql += ",Min(TblProductos.IntMarcado) as ProductoMarcado" & vbCrLf
        StrSql += ",Min(TblProductos.StrCodAlterno) as ProductoCodigoAlterno" & vbCrLf
        StrSql += ",Min(TblProductos.IntDescuento) as ProductoDescuento" & vbCrLf
        StrSql += ",Min(TblProductos.IntPrecio1) as Precio1" & vbCrLf
        StrSql += ",Min(TblProductos.IntPrecio2) as Precio2" & vbCrLf
        StrSql += ",Min(TblProductos.IntPrecio3) as Precio3" & vbCrLf
        StrSql += ",Min(TblProductos.IntPrecio4) as Precio4" & vbCrLf
        StrSql += ",Min(TblProductos.IntPrecio5) as Precio5" & vbCrLf
        StrSql += ",Min(TblProductos.IntPrecio6) as Precio6" & vbCrLf
        StrSql += ",Min(TblProductos.IntPrecio7) as Precio7" & vbCrLf
        StrSql += ",Min(TblProductos.IntPrecio8) as Precio8" & vbCrLf
        StrSql += ",Min(TblProductos.IntPorDesc1) as PorDesc1" & vbCrLf
        StrSql += ",Min(TblProductos.IntPorDesc2) as PorDesc2" & vbCrLf
        StrSql += ",Min(TblProductos.IntPorDesc3) as PorDesc3" & vbCrLf
        StrSql += ",Min(TblProductos.IntPorDesc4) as PorDesc4" & vbCrLf
        StrSql += ",Min(TblProductos.IntPorDesc5) as PorDesc5" & vbCrLf
        StrSql += ",Min(TblProductos.IntPorDesc6) as PorDesc6" & vbCrLf
        StrSql += ",Min(TblProductos.IntPorDesc7) as PorDesc7" & vbCrLf
        StrSql += ",Min(TblProductos.IntPorDesc8) as PorDesc8" & vbCrLf
        StrSql += ",Min(TblBodegas.IntIdBodega)  as Bodega" & vbCrLf
        StrSql += ",Min(TblBodegas.StrBodega)  as BodegaDescripcion" & vbCrLf


        StrSql += ",Min(TblLineas.StrIdLinea) as Linea" & vbCrLf
        StrSql += ",Min(TblLineas.StrDescripcion) as LineaDescripcion" & vbCrLf
        StrSql += ",Min(TblGrupos.StrIdGrupo) as Grupo" & vbCrLf
        StrSql += ",Min(TblGrupos.StrDescripcion) as GrupoDescripcion" & vbCrLf
        StrSql += ",Min(TblGrupos.StrTexto) as GrupoTexto" & vbCrLf
        StrSql += ",Min(TblClases.StrIdClase) as Clase" & vbCrLf
        StrSql += ",Min(TblClases.StrDescripcion) as ClaseDescripcion" & vbCrLf
        StrSql += ",Min(TblIvas.IntIdIva) as TarifaIva" & vbCrLf
        StrSql += ",Min(TblIvas.StrDescripcion) as TarifaIvaDes" & vbCrLf
        StrSql += ",Min(TblIvas.IntValor) as TarifaIvaPorcentaje" & vbCrLf
        StrSql += ",Min(TblTipos.StrIdTipo) as Tipo" & vbCrLf
        StrSql += ",Min(TblTipos.StrDescripcion) as TipoDescripcion" & vbCrLf
        StrSql += ",Min(TblLotes.StrLote) as Lote" & vbCrLf
        StrSql += ",Min(TblLotes.DatProduccion) as LoteFecProd" & vbCrLf
        StrSql += ",Min(TblLotes.DatVencimiento) as LoteFecVence" & vbCrLf
        StrSql += ",Min(TblLotes.StrEAN) as EANLote" & vbCrLf
        StrSql += ",Min(TblLotes.StrSKU) as SKULote" & vbCrLf
        StrSql += ",Min(TblTerceros.StrIdTercero) as Tercero" & vbCrLf
        StrSql += ",Min(TblTerceros.StrNombre) as TerceroNombre" & vbCrLf
        StrSql += ",Min(TblVendedores.StrIdVendedor) as Vendedor" & vbCrLf
        StrSql += ",Min(TblVendedores.StrNombre) as VendedorNombre" & vbCrLf
        StrSql += ",Min(TblUnidades.StrIdUnidad) as Unidad" & vbCrLf
        StrSql += ",Min(TblUnidades.StrDescripcion) as UnidadDescripcion" & vbCrLf

        StrSql += ",Min(TblVinculados.IntIdVinculado) as Dependencia" & vbCrLf
        StrSql += ",Min(TblVinculados.StrNombre) as DependenciaDescripcion" & vbCrLf

        'StrSql += ",TblCiudadesVin.StrIdCiudad as DependenciaCiudad" & vbCrLf
        'StrSql += ",TblCiudadesVin.StrDescripcion as DependenciaCiudadDes" & vbCrLf
        'StrSql += ",TblBarriosVin.StrIdBarrio as DependenciaBarrio" & vbCrLf
        'StrSql += ",TblBarriosVin.StrDescripcion as DependenciaBarrioDes" & vbCrLf

        StrSql += ",TblColores.StrIdColor as Color" & vbCrLf
        StrSql += ",TblColores.StrDescripcion as ColorDes" & vbCrLf
        StrSql += ",TblTallas.StrIdTalla as Talla" & vbCrLf
        StrSql += ",TblTallas.StrDescripcion as TallaDes" & vbCrLf
        StrSql += ",TblRetencionFte.IntIdRetencion as RetencionFte" & vbCrLf
        StrSql += ",TblRetencionFte.StrDescripcion as RetencionFteDes" & vbCrLf


        StrSql += "FROM TblDetalleDocumentos" & vbCrLf
        StrSql += "LEFT JOIN TblDocumentos ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa and TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion And TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
        StrSql += "LEFT JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
        StrSql += "LEFT JOIN TblBodegas ON TblDetalleDocumentos.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
        StrSql += "LEFT JOIN TblUnidades ON TblDetalleDocumentos.StrUnidad = TblUnidades.StrIdUnidad" & vbCrLf
        StrSql += "LEFT JOIN TblVendedores ON TblDetalleDocumentos.StrVendedor = TblVendedores.StrIdVendedor" & vbCrLf
        StrSql += "LEFT JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
        StrSql += "LEFT JOIN TblLotes ON TblDetalleDocumentos.StrProducto = TblLotes.StrProducto And TblDetalleDocumentos.StrLote = TblLotes.StrLote  And TblDetalleDocumentos.StrTalla = TblLotes.StrTalla And TblDetalleDocumentos.StrColor = TblLotes.StrColor " & vbCrLf
        StrSql += "LEFT JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea" & vbCrLf
        StrSql += "LEFT JOIN TblColores ON TblColores.StrIdColor = TblDetalleDocumentos.StrColor" & vbCrLf
        StrSql += "LEFT JOIN TblTallas ON TblTallas.StrIdTalla = TblDetalleDocumentos.StrTalla" & vbCrLf
        StrSql += "LEFT JOIN TblGrupos ON TblProductos.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
        StrSql += "LEFT JOIN TblClases ON TblProductos.StrClase = TblClases.StrIdClase" & vbCrLf
        StrSql += "LEFT JOIN TblTipos ON TblProductos.StrTipo = TblTipos.StrIdTipo" & vbCrLf
        StrSql += "LEFT JOIN TblIvas ON TblProductos.IntIva = TblIvas.IntIdIva" & vbCrLf
        StrSql += "LEFT JOIN TblImagenes ON TblProductos.StrIdProducto = TblImagenes.StrIdCodigo AND TblImagenes.StrTabla = 'TblProductos' AND TblImagenes.IntOrden = 0" & vbCrLf
        StrSql += "LEFT JOIN TblVinculados ON TblDocumentos.StrTercero = TblVinculados.StrTercero And TblDetalleDocumentos.StrVinculado = TblVinculados.IntIdVinculado" & vbCrLf
        'StrSql += "LEFT JOIN TblCiudades AS TblCiudadesVin ON TblCiudadesVin.StrIdCiudad = TblVinculados.StrZona" & vbCrLf
        'StrSql += "LEFT JOIN TblBarrios AS TblBarriosVin ON TblBarriosVin.StrIdBarrio = TblVinculados.StrBarrio" & vbCrLf
        StrSql += "LEFT JOIN TblRetencionFte ON TblRetencionFte.IntIdRetencion = TblProductos.IntRetencion" & vbCrLf


        StrSql += "WHERE TblDetalleDocumentos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrSql += "AND TblDetalleDocumentos.IntTransaccion = '" & PTransaccion & "'" & vbCrLf
        StrSql += "AND TblDetalleDocumentos.IntDocumento  = " & PDocumento & vbCrLf
        ' StrSql += "AND TblImagenes.StrTabla = 'TblProductos' " & vbCrLf
        'StrSql += "AND TblImagenes.IntOrden = 0 " & vbCrLf

        If GbytManejaInteres = 1 Then
            StrSql += "AND TblProductos.StrTipo <> '2'" & vbCrLf
        End If
        If ImprimeCantidad0 = 0 Then
            StrSql += "AND TblDetalleDocumentos.IntCantidadDoc <> 0" & vbCrLf
        End If
        StrSql += PCondicion & vbCrLf
        'StrSql += " Order By cast(TblDetalleDocumentos.StrSerie as Integer)"
        'StrSql += " Order By TblDetalleDocumentos.IntId"
        StrSql += "Group by TblDetalleDocumentos.IntEmpresa" & vbCrLf
        StrSql += ",TblDetalleDocumentos.IntTransaccion" & vbCrLf
        StrSql += ",TblDetalleDocumentos.IntDocumento" & vbCrLf
        StrSql += ",TblDetalleDocumentos.StrProducto" & vbCrLf
        StrSql += ",TblDetalleDocumentos.StrLote" & vbCrLf
        StrSql += ",TblColores.StrIdColor" & vbCrLf
        StrSql += ",TblColores.StrDescripcion" & vbCrLf
        StrSql += ",TblTallas.StrIdTalla" & vbCrLf
        StrSql += ",TblTallas.StrDescripcion" & vbCrLf
        StrSql += ",TblRetencionFte.IntIdRetencion" & vbCrLf
        StrSql += ",TblRetencionFte.StrDescripcion" & vbCrLf

        Return StrSql
    End Function
    Public Shared Function GetSqlDetDoc(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PCondicion As String, PAgrupado As Byte, ByVal PFormato As Integer, ByVal PAgrupaDetalle As Boolean) As String

        If PAgrupado = 0 Then
            GetSqlDetDoc = GetSqlDetalleDocumento(PTransaccion, PDocumento, PCondicion, PFormato, PAgrupaDetalle)

        Else
            GetSqlDetDoc = GetSqlDetalleDocAgrupado(PTransaccion, PDocumento, PCondicion)
        End If
    End Function

    Public Shared Function GetSqlDetalleDocumento(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PCondicion As String, ByVal PFormato As Integer, PAgrupaDetalle As Boolean) As String
        Dim StrSql As String = ""
        Dim ImprimeCantidad0 As Byte
        Dim GbytManejaInteres As Byte
        Dim ImprimeImagnes As Byte
        Dim Lector As New DataTable
        Dim Cmd As New Cl_EjecutarSQL(1)
        GbytManejaInteres = Cl_FuncionesBD.GetTransaccionCampoInteger(PTransaccion, "IntManInteres")

        ImprimeCantidad0 = Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntImprimeCant0")
        ImprimeImagnes = Cl_FuncionesBD.GetFormatoCampoInteger(PFormato, "IntImprimeImagenes")

        If PAgrupaDetalle = True Then

            StrSql = "SELECT ROW_NUMBER() OVER(ORDER BY TblProductos.StrProductoPpal DESC) AS Codigo, " & vbCrLf
            StrSql += "TblProductos.StrProductoPpal AS Producto," & vbCrLf
            StrSql += "(select a.Strauxiliar from TblProductos a  " & vbCrLf
            StrSql += "where StrIdProducto = StrProductoPpal " & vbCrLf
            StrSql += "and  StrProductoPpal = TblProductos.StrProductoPpal) AS ProductoEAN," & vbCrLf
            StrSql += "(select a.StrUnidad from TblProductos a " & vbCrLf
            StrSql += "where StrIdProducto = StrProductoPpal " & vbCrLf
            StrSql += "and  StrProductoPpal = TblProductos.StrProductoPpal) as Unidad, " & vbCrLf
            StrSql += "(select a.StrDescripcion from TblProductos a" & vbCrLf
            StrSql += "where StrIdProducto = StrProductoPpal" & vbCrLf
            StrSql += "And  StrProductoPpal = TblProductos.StrProductoPpal) ProductoDes," & vbCrLf
            StrSql += "Case When min(TblDetalleDocumentos.StrProducto)<>min(TblProductos.StrProductoPpal) Then null Else min(TblDetalleDocumentos.StrDescripcion1)  End As Detalle," & vbCrLf
            StrSql += "sum(TblDetalleDocumentos.IntCantidad) As Cantidad, " & vbCrLf
            StrSql += "Case When sum(TblDetalleDocumentos.IntCantidad)=0 Then 0 Else sum(TblDetalleDocumentos.IntValorTotal) / sum(TblDetalleDocumentos.IntCantidad) End As ValorUnitario, " & vbCrLf
            StrSql += "sum(TblDetalleDocumentos.IntValorTotal) - sum(TblDetalleDocumentos.IntValorDescuento) As ValorSubTotal," & vbCrLf
            StrSql += "sum(TblDetalleDocumentos.IntVrImpuesto1) As ValorImpuestoConsumo," & vbCrLf
            StrSql += "(Select TblIvas.intValor from TblProductos a inner join TblIvas On a.IntIva = TblIvas.IntIdIva  where StrIdProducto = StrProductoPpal And  StrProductoPpal = TblProductos.StrProductoPpal)As IvaPorcentaje," & vbCrLf
            StrSql += "sum(TblDetalleDocumentos.IntValorIva) As IvaValor," & vbCrLf
            StrSql += "Case When sum(TblDetalleDocumentos.IntReteFte)=0 Then 0 Else ROUND(sum(TblDetalleDocumentos.IntReteFte) / (sum(TblDetalleDocumentos.IntVlrBaseImpto) ), 4) * 100 End As ReteFuentePorcentaje," & vbCrLf
            StrSql += "sum(TblDetalleDocumentos.IntReteFte) As ReteFuenteValor," & vbCrLf
            StrSql += "sum(TblDetalleDocumentos.IntPorDescuento * 100) As DescuentoPorcentaje, " & vbCrLf
            StrSql += "sum(TblDetalleDocumentos.IntValorDescuento) As DescuentoValor " & vbCrLf
            StrSql += "FROM   TblDetalleDocumentos" & vbCrLf
            StrSql += "INNER JOIN TblProductos On TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
            StrSql += "INNER JOIN  TblIvas On TblProductos.IntIva = TblIvas.IntIdIva" & vbCrLf

            StrSql += "Where TblDetalleDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And (TblDetalleDocumentos.IntTransaccion = '" & PTransaccion & "')" & vbCrLf
            StrSql += " AND (TblDetalleDocumentos.IntDocumento = " & PDocumento & ")" & vbCrLf
            StrSql += "Group by TblProductos.StrProductoPpal " & vbCrLf

        Else
            StrSql += "SELECT" & vbCrLf

            StrSql += "TblDetalleDocumentos.IntEmpresa as Empresa" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntTransaccion as Transaccion" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntDocumento as Documento" & vbCrLf
            StrSql += ",TblDetalleDocumentos.StrProducto as Producto" & vbCrLf
            StrSql += ",TblDetalleDocumentos.StrDescripcion1 as Detalle" & vbCrLf
            'StrSql += ",TblDetalleDocumentos.StrUnidad as Unidad" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntCantidadDoc as Cantidad" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntCantidad as CantidadK" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntFactor as Factor" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntValorUnitario as VrUnitario" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntValorTotal as VrTotal" & vbCrLf


            'StrSql += ",(CASE TblProductos.StrTipo When '0' THEN TblDetalleDocumentos.IntValorTotal  ELSE 0 END) AS 'VrTipo0'" & vbCrLf
            'StrSql += ",(CASE TblProductos.StrTipo When '1' THEN TblDetalleDocumentos.IntValorTotal  ELSE 0 END) AS 'VrTipo1'" & vbCrLf
            'StrSql += ",(CASE TblProductos.StrTipo When '2' THEN TblDetalleDocumentos.IntValorTotal  ELSE 0 END) AS 'VrTipo2'" & vbCrLf

            StrSql += ",TblDetalleDocumentos.IntValorIva as VrIva" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntVrImpuesto1 as VrImpuesto1" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntValorDescuento as VrDescuento" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntPorDescuento as PorDescuento" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntCostoAgregado as VrCostoAgregado" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntValorCosto as VrCosto" & vbCrLf
            'StrSql += ",Cast(TblDetalleDocumentos.StrSerie as Integer) as Serie" & vbCrLf
            StrSql += ",TblDetalleDocumentos.StrSerie as Serie" & vbCrLf
            StrSql += ",TblDetalleDocumentos.StrSerie1  as Serie1" & vbCrLf
            StrSql += ",TblDetalleDocumentos.StrSerie2  as Serie2" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntDocRefD  as DocRef" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntId  as Id" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntSaldoF   as Existencia" & vbCrLf
            StrSql += ",TblDetalleDocumentos.DatFecha1  as Fecha1" & vbCrLf
            StrSql += ",TblDetalleDocumentos.DatFecha2  as Fecha2" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntTipo  as Tipo" & vbCrLf
            StrSql += ",(TblDetalleDocumentos.IntValorTotal + TblDetalleDocumentos.IntValorIva) as VrTotalMasIva" & vbCrLf
            StrSql += ",(TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento + TblDetalleDocumentos.IntValorIva) as VrTotalMenDesMasIva" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntCantidadDoc * TblProductos.IntControl as Control" & vbCrLf
            StrSql += ",TblDetalleDocumentos.IntCantidadDoc * TblProductos.IntPeso as Peso" & vbCrLf
            StrSql += ",TblDocumentos.IntValorPar1  as DocumentoValorPar1" & vbCrLf
            StrSql += ",TblDocumentos.IntValorPar2  as DocumentoValorPar2" & vbCrLf
            StrSql += ",TblDocumentos.IntValorPar3  as DocumentoValorPar3" & vbCrLf
            StrSql += ",TblDocumentos.IntValorPar4  as DocumentoValorPar4" & vbCrLf
            StrSql += ",TblDocumentos.IntPorDescuento as DocumentoPorDescuento" & vbCrLf
            StrSql += ",TblProductos.StrProductoPpal as ProductoPpal" & vbCrLf
            StrSql += ",(select a.StrDescripcion from TblProductos a where StrIdProducto = StrProductoPpal and  StrProductoPpal = TblProductos.StrProductoPpal) ProductoPpalDesc" & vbCrLf
            StrSql += ",TblProductos.StrDescripcion as ProductoDes" & vbCrLf
            StrSql += ",TblProductos.StrAuxiliar as ProductoEAN" & vbCrLf
            If ImprimeImagnes = 1 Then
                StrSql += ",TblImagenes.Imagen as ProductoFoto" & vbCrLf
            End If

            StrSql += ",TblProductos.StrParam1 as ProductoParam1" & vbCrLf
            StrSql += ",TblProductos.StrParam2 as ProductoParam2" & vbCrLf
            StrSql += ",TblProductos.StrParam3 as ProductoParam3" & vbCrLf
            StrSql += ",TblProductos.IntMarcado as ProductoMarcado" & vbCrLf
            StrSql += ",TblProductos.StrCodAlterno as ProductoCodigoAlterno" & vbCrLf
            StrSql += ",TblProductos.IntDescuento as ProductoDescuento" & vbCrLf
            StrSql += ",TblProductos.IntPrecio1 as Precio1" & vbCrLf
            StrSql += ",TblProductos.IntPrecio2 as Precio2" & vbCrLf
            StrSql += ",TblProductos.IntPrecio3 as Precio3" & vbCrLf
            StrSql += ",TblProductos.IntPrecio4 as Precio4" & vbCrLf
            StrSql += ",TblProductos.IntPrecio5 as Precio5" & vbCrLf
            StrSql += ",TblProductos.IntPrecio6 as Precio6" & vbCrLf
            StrSql += ",TblProductos.IntPrecio7 as Precio7" & vbCrLf
            StrSql += ",TblProductos.IntPrecio8 as Precio8" & vbCrLf
            StrSql += ",TblProductos.IntPorDesc1 as PorDesc1" & vbCrLf
            StrSql += ",TblProductos.IntPorDesc2 as PorDesc2" & vbCrLf
            StrSql += ",TblProductos.IntPorDesc3 as PorDesc3" & vbCrLf
            StrSql += ",TblProductos.IntPorDesc4 as PorDesc4" & vbCrLf
            StrSql += ",TblProductos.IntPorDesc5 as PorDesc5" & vbCrLf
            StrSql += ",TblProductos.IntPorDesc6 as PorDesc6" & vbCrLf
            StrSql += ",TblProductos.IntPorDesc7 as PorDesc7" & vbCrLf
            StrSql += ",TblProductos.IntPorDesc8 as PorDesc8" & vbCrLf
            StrSql += ",TblBodegas.IntIdBodega  as Bodega" & vbCrLf
            StrSql += ",TblBodegas.StrBodega  as BodegaDescripcion" & vbCrLf


            StrSql += ",TblLineas.StrIdLinea as Linea" & vbCrLf
            StrSql += ",TblLineas.StrDescripcion as LineaDescripcion" & vbCrLf
            StrSql += ",TblLineas.IntDescuento as LineaDescuento" & vbCrLf
            StrSql += ",TblGrupos.StrIdGrupo as Grupo" & vbCrLf
            StrSql += ",TblGrupos.StrDescripcion as GrupoDescripcion" & vbCrLf
            StrSql += ",TblGrupos.StrTexto as GrupoTexto" & vbCrLf
            StrSql += ",TblGrupos.IntDescuento as GrupoDescuento" & vbCrLf
            StrSql += ",TblClases.StrIdClase as Clase" & vbCrLf
            StrSql += ",TblClases.StrDescripcion as ClaseDescripcion" & vbCrLf
            StrSql += ",TblIvas.IntIdIva as TarifaIva" & vbCrLf
            StrSql += ",TblIvas.StrDescripcion as TarifaIvaDes" & vbCrLf
            StrSql += ",TblIvas.IntValor as TarifaIvaPorcentaje" & vbCrLf
            StrSql += ",TblTipos.StrIdTipo as Tipo" & vbCrLf
            StrSql += ",TblTipos.StrDescripcion as TipoDescripcion" & vbCrLf
            StrSql += ",TblLotes.StrLote as Lote" & vbCrLf
            StrSql += ",TblLotes.DatProduccion as LoteFecProd" & vbCrLf
            StrSql += ",TblLotes.DatVencimiento as LoteFecVence" & vbCrLf
            StrSql += ",TblLotes.StrEAN as EANLote" & vbCrLf
            StrSql += ",TblLotes.StrSKU as LoteSKU" & vbCrLf
            StrSql += ",TblTerceros.StrIdTercero as Tercero" & vbCrLf
            StrSql += ",TblTerceros.StrNombre as TerceroNombre" & vbCrLf
            StrSql += ",TblTerceros.IntDescuento as TerceroDescuento" & vbCrLf
            StrSql += ",TblVendedores.StrIdVendedor as Vendedor" & vbCrLf
            StrSql += ",TblVendedores.StrNombre as VendedorNombre" & vbCrLf
            StrSql += ",TblUnidades.StrIdUnidad as Unidad" & vbCrLf
            StrSql += ",TblUnidades.StrDescripcion as UnidadDescripcion" & vbCrLf

            StrSql += ",TblVinculados.IntIdVinculado as Dependencia" & vbCrLf
            StrSql += ",TblVinculados.StrNombre as DependenciaDescripcion" & vbCrLf

            StrSql += ",TblMAximoMinimo.StrUbicacion as Ubicacion" & vbCrLf

            'StrSql += ",TblCiudadesVin.StrIdCiudad as DependenciaCiudad" & vbCrLf
            'StrSql += ",TblCiudadesVin.StrDescripcion as DependenciaCiudadDes" & vbCrLf
            'StrSql += ",TblBarriosVin.StrIdBarrio as DependenciaBarrio" & vbCrLf
            'StrSql += ",TblBarriosVin.StrDescripcion as DependenciaBarrioDes" & vbCrLf

            StrSql += ",TblSucursales.StrIdSucursal as Sucursal" & vbCrLf
            StrSql += ",TblSucursales.StrDescripcion as SucursalDet" & vbCrLf
            StrSql += ",TblCCosto.StrIdCCosto as CCosto" & vbCrLf
            StrSql += ",TblCCosto.StrDescripcion as CCostoDet" & vbCrLf
            StrSql += ",TblSubCCosto.StrIdSubCCosto as SubCCosto" & vbCrLf
            StrSql += ",TblSubCCosto.StrDescripcion as SubCCostoDet" & vbCrLf

            StrSql += ",TblColores.StrIdColor as Color" & vbCrLf
            StrSql += ",TblColores.StrDescripcion as ColorDes" & vbCrLf
            StrSql += ",TblTallas.StrIdTalla as Talla" & vbCrLf
            StrSql += ",TblTallas.StrDescripcion as TallaDes" & vbCrLf

            StrSql += ",TblRetencionFte.IntIdRetencion as RetencionFte" & vbCrLf
            StrSql += ",TblRetencionFte.StrDescripcion as RetencionFteDes" & vbCrLf


            StrSql += "FROM TblDetalleDocumentos" & vbCrLf
            StrSql += "LEFT JOIN TblDocumentos ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa and TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion And TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
            StrSql += "LEFT JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
            StrSql += "LEFT JOIN TblBodegas ON TblDetalleDocumentos.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
            StrSql += "LEFT JOIN TblUnidades ON TblDetalleDocumentos.StrUnidad = TblUnidades.StrIdUnidad" & vbCrLf
            StrSql += "LEFT JOIN TblVendedores ON TblDetalleDocumentos.StrVendedor = TblVendedores.StrIdVendedor" & vbCrLf
            StrSql += "LEFT JOIN TblTerceros ON TblDetalleDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
            StrSql += "LEFT JOIN TblLotes ON TblDetalleDocumentos.StrProducto = TblLotes.StrProducto And TblDetalleDocumentos.StrLote = TblLotes.StrLote And TblDetalleDocumentos.StrTalla = TblLotes.StrTalla And TblDetalleDocumentos.StrColor = TblLotes.StrColor" & vbCrLf
            StrSql += "LEFT JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea" & vbCrLf
            StrSql += "LEFT JOIN TblColores ON TblColores.StrIdColor = TblDetalleDocumentos.StrColor" & vbCrLf
            StrSql += "LEFT JOIN TblTallas ON TblTallas.StrIdTalla = TblDetalleDocumentos.StrTalla" & vbCrLf
            StrSql += "LEFT JOIN TblGrupos ON TblProductos.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
            StrSql += "LEFT JOIN TblClases ON TblProductos.StrClase = TblClases.StrIdClase" & vbCrLf
            StrSql += "LEFT JOIN TblTipos ON TblProductos.StrTipo = TblTipos.StrIdTipo" & vbCrLf
            StrSql += "LEFT JOIN TblIvas ON TblProductos.IntIva = TblIvas.IntIdIva" & vbCrLf
            If ImprimeImagnes = 1 Then
                StrSql += "LEFT JOIN TblImagenes ON TblProductos.StrIdProducto = TblImagenes.StrIdCodigo AND TblImagenes.StrTabla = 'TblProductos' AND TblImagenes.IntOrden = 0 " & vbCrLf
            End If

            StrSql += "LEFT JOIN TblMaximoMinimo ON TblDetalleDocumentos.StrProducto = TblMaximoMinimo.StrProducto and TblDetalleDocumentos.IntBodega = TblMaximoMinimo.IntBodega" & vbCrLf
            StrSql += "LEFT JOIN TblVinculados ON TblDocumentos.StrTercero = TblVinculados.StrTercero And TblDetalleDocumentos.StrVinculado = TblVinculados.IntIdVinculado" & vbCrLf
            'StrSql += "LEFT JOIN TblCiudades AS TblCiudadesVin ON TblCiudadesVin.StrIdCiudad = TblVinculados.StrZona" & vbCrLf
            'StrSql += "LEFT JOIN TblBarrios AS TblBarriosVin ON TblBarriosVin.StrIdBarrio = TblVinculados.StrBarrio" & vbCrLf
            StrSql += "LEFT JOIN TblSucursales ON TblDetalleDocumentos.IntEmpresa = TblSucursales.IntEmpresa and TblDetalleDocumentos.StrSucursal = TblSucursales.StrIdSucursal" & vbCrLf
            StrSql += "LEFT JOIN TblCCosto ON TblDetalleDocumentos.IntEmpresa = TblCCosto.IntEmpresa and TblDetalleDocumentos.StrCCosto = TblCCosto.StrIdCCosto" & vbCrLf
            StrSql += "LEFT JOIN TblSubCCosto ON TblDetalleDocumentos.IntEmpresa = TblSubCCosto.IntEmpresa And TblDetalleDocumentos.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" & vbCrLf
            StrSql += "LEFT JOIN TblRetencionFte ON TblRetencionFte.IntIdRetencion = TblProductos.IntRetencion" & vbCrLf

            StrSql += "WHERE TblDetalleDocumentos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "AND TblDetalleDocumentos.IntTransaccion = '" & PTransaccion & "'" & vbCrLf
            StrSql += "AND TblDetalleDocumentos.IntDocumento  = " & PDocumento & vbCrLf


            If GbytManejaInteres = 1 Then
                StrSql += "AND TblProductos.StrTipo <> '2'" & vbCrLf
            End If
            If ImprimeCantidad0 = 0 Then
                StrSql += "AND TblDetalleDocumentos.IntCantidadDoc <> 0" & vbCrLf
            End If

            If Cl_VariablesGlobales.IntPersonalizacion = Cl_VariablesGlobales._IntPersonalizacion.PH Then
                StrSql += "And TblProductos.IntIncentivo =0" & vbCrLf
            End If
        End If

        StrSql += PCondicion & vbCrLf
        'StrSql += " Order By cast(TblDetalleDocumentos.StrSerie as Integer)"
        'StrSql += " Order By TblDetalleDocumentos.IntId"
        Return StrSql
    End Function

    Public Shared Function GetSqlDetDocEnsamble(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PCondicion As String, PAgrupado As Byte, ByVal PFormato As Integer) As String

        GetSqlDetDocEnsamble = GetSqlDetalleDocumentoEnsamble(PTransaccion, PDocumento, PCondicion, PFormato)
    End Function

    ''' <summary>
    ''' retorna el sql para los formatos de ensamble
    ''' </summary>
    ''' <param name="PTransaccion"></param>
    ''' <param name="PDocumento"></param>
    ''' <param name="PCondicion"></param>
    ''' <param name="PFormato"></param>
    ''' <returns></returns>
    Public Shared Function GetSqlDetalleDocumentoEnsamble(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal PCondicion As String, ByVal PFormato As Integer) As String
        Dim StrSql As String = ""
        Dim ImprimeCantidad0 As Byte
        Dim Lector As New DataTable
        Dim Cmd As New Cl_EjecutarSQL(1)


        ImprimeCantidad0 = Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntImprimeCant0")



        StrSql += "SELECT" & vbCrLf

        StrSql += "TblDetalleDocumentos.IntEmpresa as Empresa
                    ,TblDetalleDocumentos.IntTransaccion as Transaccion
                    ,EnsambleDet.IntTransaccion as Trensamble
                    ,TblDetalleDocumentos.IntDocumento as Documento
                    ,TblDetalleDocumentos.StrProducto as Producto
                    ,EnsambleDet.StrProducto as ProductoComp
                    ,TblDetalleDocumentos.StrDescripcion1 as Detalle
                    ,EnsambleDet.StrDescripcion1 as DetalleComp
                    ,TblDetalleDocumentos.IntCantidadDoc as Cantidad
                    ,EnsambleDet.IntCantidadDoc as CantidadComp
                    ,TblDetalleDocumentos.IntValorUnitario as VrUnitario
                    ,EnsambleDet.IntValorUnitario as VrUnitarioComp
                    ,TblDetalleDocumentos.IntValorTotal as VrTotal
                    ,EnsambleDet.IntValorTotal as VrTotalComp
                    ,TblDetalleDocumentos.IntValorIva as VrIva
                    ,TblDetalleDocumentos.IntVrImpuesto1 as VrImpuesto1
                    ,TblDetalleDocumentos.IntValorDescuento as VrDescuento
                    ,TblDetalleDocumentos.IntPorDescuento as PorDescuento
                    ,TblDetalleDocumentos.IntCostoAgregado as VrCostoAgregado
                    ,TblDetalleDocumentos.IntValorCosto as VrCosto
                    ,TblDetalleDocumentos.StrSerie as Serie
                    ,TblDetalleDocumentos.StrSerie1  as Serie1
                    ,TblDetalleDocumentos.StrSerie2  as Serie2
                    ,TblDetalleDocumentos.IntDocRefD  as DocRef
                    ,EnsambleDet.IntId  as Id
                    ,TblDetalleDocumentos.DatFecha1  as Fecha1
                    ,TblDetalleDocumentos.DatFecha2  as Fecha2
                    ,TblDetalleDocumentos.IntTipo  as Tipo
                    ,(TblDetalleDocumentos.IntValorTotal + TblDetalleDocumentos.IntValorIva) as VrTotalMasIva
                    ,(TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento + TblDetalleDocumentos.IntValorIva) as VrTotalMenDesMasIva
                    ,TblDetalleDocumentos.IntCantidadDoc * TblProductos.IntControl as Control
                    ,TblDetalleDocumentos.IntCantidadDoc * TblProductos.IntPeso as Peso
                    ,TblProductos.StrDescripcion as ProductoDes
                    ,ProdComponente.StrDescripcion as ProductoDesComp
                    ,TblProductos.StrAuxiliar as ProductoEAN
                    ,TblProductos.StrParam1 as ProductoParam1
                    ,TblProductos.StrParam2 as ProductoParam2
                    ,TblProductos.StrParam3 as ProductoParam3
                    ,TblProductos.IntMarcado as ProductoMarcado
                    ,TblProductos.StrCodAlterno as ProductoCodigoAlterno
                    ,TblProductos.IntDescuento as ProductoDescuento
                    ,TblBodegas.IntIdBodega  as Bodega
                    ,TblBodegas.StrBodega  as BodegaDescripcion
                    ,TblLineas.StrIdLinea as Linea
                    ,TblLineas.StrDescripcion as LineaDescripcion
                    ,TblLineas.IntDescuento as LineaDescuento
                    ,TblGrupos.StrIdGrupo as Grupo
                    ,TblGrupos.StrDescripcion as GrupoDescripcion
                    ,TblGrupos.StrTexto as GrupoTexto
                    ,TblGrupos.IntDescuento as GrupoDescuento
                    ,TblClases.StrIdClase as Clase
                    ,TblClases.StrDescripcion as ClaseDescripcion
                    ,TblIvas.IntIdIva as TarifaIva
                    ,TblIvas.StrDescripcion as TarifaIvaDes
                    ,TblIvas.IntValor as TarifaIvaPorcentaje
                    ,TblTipos.StrIdTipo as Tipo
                    ,TblTipos.StrDescripcion as TipoDescripcion
                    ,TblLotes.StrLote as Lote
                    ,TblLotes.DatProduccion as LoteFecProd
                    ,TblLotes.DatVencimiento as LoteFecVence
                    ,TblLotes.StrEAN as EANLote
                    ,TblLotes.StrSKU as LoteSKU
                    ,TblUnidades.StrIdUnidad as Unidad
                    ,TblUnidades.StrDescripcion as UnidadDescripcion
                    ,TblMAximoMinimo.StrUbicacion as Ubicacion
                    ,TblColores.StrIdColor as Color
                    ,TblColores.StrDescripcion as ColorDes
                    ,TblTallas.StrIdTalla as Talla
                    ,TblTallas.StrDescripcion as TallaDes" & vbCrLf



        StrSql += "FROM TblDetalleDocumentos" & vbCrLf
        StrSql += "LEFT JOIN TblDocumentos ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa and TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion And TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
        StrSql += "LEFT JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
        StrSql += "LEFT JOIN TblBodegas ON TblDetalleDocumentos.IntBodega = TblBodegas.IntIdBodega" & vbCrLf
        StrSql += "LEFT JOIN TblUnidades ON TblDetalleDocumentos.StrUnidad = TblUnidades.StrIdUnidad" & vbCrLf
        StrSql += "LEFT JOIN TblLotes ON TblDetalleDocumentos.StrProducto = TblLotes.StrProducto And TblDetalleDocumentos.StrLote = TblLotes.StrLote And TblDetalleDocumentos.StrTalla = TblLotes.StrTalla And TblDetalleDocumentos.StrColor = TblLotes.StrColor" & vbCrLf
        StrSql += "LEFT JOIN TblLineas ON TblProductos.StrLinea = TblLineas.StrIdLinea" & vbCrLf
        StrSql += "LEFT JOIN TblColores ON TblColores.StrIdColor = TblDetalleDocumentos.StrColor" & vbCrLf
        StrSql += "LEFT JOIN TblTallas ON TblTallas.StrIdTalla = TblDetalleDocumentos.StrTalla" & vbCrLf
        StrSql += "LEFT JOIN TblGrupos ON TblProductos.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
        StrSql += "LEFT JOIN TblClases ON TblProductos.StrClase = TblClases.StrIdClase" & vbCrLf
        StrSql += "LEFT JOIN TblTipos ON TblProductos.StrTipo = TblTipos.StrIdTipo" & vbCrLf
        StrSql += "LEFT JOIN TblIvas ON TblProductos.IntIva = TblIvas.IntIdIva" & vbCrLf
        StrSql += "LEFT JOIN TblMaximoMinimo ON TblDetalleDocumentos.StrProducto = TblMaximoMinimo.StrProducto and TblDetalleDocumentos.IntBodega = TblMaximoMinimo.IntBodega" & vbCrLf
        StrSql += "LEFT JOIN TblRetencionFte ON TblRetencionFte.IntIdRetencion = TblProductos.IntRetencion" & vbCrLf
        StrSql += "LEFT JOIN  TblTransacciones on TblTransacciones.IntEmpresa = TblDetalleDocumentos.IntEmpresa AND TblTransacciones.IntIdTransaccion = TblDetalleDocumentos.IntTransaccion" & vbCrLf
        StrSql += "LEFT JOIN TblDetalleDocumentos EnsambleDet On TblTransacciones.IntTrEnsamble = EnsambleDet.IntTransaccion and TblDetalleDocumentos.IntDocumento = EnsambleDet.IntDocumento AND EnsambleDet.StrSerie =TblDetalleDocumentos.StrProducto" & vbCrLf
        StrSql += "LEFT JOIN TblProductos ProdComponente ON EnsambleDet.StrProducto = ProdComponente.StrIdProducto" & vbCrLf

        StrSql += "WHERE TblDetalleDocumentos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrSql += "And TblDetalleDocumentos.IntTransaccion = '" & PTransaccion & "'" & vbCrLf
        StrSql += "AND TblDetalleDocumentos.IntDocumento  = " & PDocumento & vbCrLf

        If ImprimeCantidad0 = 0 Then
            StrSql += "AND TblDetalleDocumentos.IntCantidadDoc <> 0" & vbCrLf
        End If

        StrSql += PCondicion & vbCrLf

        Return StrSql
    End Function


    ''' <summary>
    ''' DataSet Detalle documentos
    ''' </summary>
    ''' <param name="sql"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetDataSetlistachequeo(ByVal sql As String) As DataSet
        Dim cmd As New Cl_EjecutarSQL
        Return cmd.SelectSqlDataSet(sql, "DetalleListaChequeo")
    End Function


    ''' <summary>
    ''' Sql Detalle Cartera
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetSqlAnexo(Forma As System.Windows.Forms.Form, ByVal NumRep As Byte, ByVal PFormato As Integer, ByVal Transaccion As String, ByVal PDocumento As Long) As String
        Dim Tercero As String
        Dim StrLocal As String
        Dim PAnexoSoloTr As Byte
        Dim Tipo As Byte

        Tipo = Cl_FuncionesBD.GetFormatoCampoInteger(PFormato, "IntTipo")
        PAnexoSoloTr = Cl_FuncionesBD.GetFormatoCampoInteger(PFormato, "IntAnexoSoloTr")
        Tercero = "0"
        StrLocal = "0"

        Select Case Tipo
            Case 1
                Tercero = Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, PDocumento, "StrTercero")
                StrLocal = Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, PDocumento, "StrLocal")
            Case 2
                Tercero = Cl_FuncionesBD.GetDocPagosCampoString(Transaccion, PDocumento, "StrTercero")
                PAnexoSoloTr = 0
            Case 18
                Tercero = Cl_FuncionesBD.GetDocPagosCampoString(Transaccion, PDocumento, "StrTercero")
                StrLocal = Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, PDocumento, "StrLocal")
        End Select



        'Formato = Cl_FuncionesBD.GetTransaccionCampoLong(Transaccion, "IntFormatoFactura")



        Dim StrSql As String = ""
        'TipoCartera = 0
        Select Case Cl_VariablesGlobales.TipoAnexo(NumRep)

            Case 0
                Select Case Tipo
                    Case 18
                        StrSql += "SELECT distinct( TblCartera.IntTransaccion)" & vbCrLf
                        StrSql += ",TblCartera.IntDocumento" & vbCrLf
                        StrSql += ",TblCartera.IntCuota" & vbCrLf
                        StrSql += ",TblCartera.StrGrupo" & vbCrLf
                        StrSql += ",TblCartera.DatFecha" & vbCrLf
                        StrSql += ",TblCartera.DatVencimiento" & vbCrLf
                        StrSql += ",TblCartera.IntEdadDoc" & vbCrLf
                        StrSql += ",TblCartera.IntVrDocumento as IntValorDocumento" & vbCrLf
                        StrSql += ",TblCartera.IntSaldoI as IntValorInicial" & vbCrLf
                        StrSql += ",TblCartera.IntIngresos as IntValorIngresos" & vbCrLf
                        StrSql += ",TblCartera.IntPagos as IntValorPagos" & vbCrLf
                        StrSql += ",TblCartera.IntSaldoF as IntValorSaldo" & vbCrLf
                        StrSql += ",TblCartera.IntIntereses" & vbCrLf


                        StrSql += "FROM QryCartera as TblCartera" & vbCrLf
                        StrSql += "INNER JOIN TblDetallePagos on TblDetallePagos.IntEmpresa = TblCartera.IntEmpresa and TblDetallePagos.IntTransaccion = TblCartera.IntTransaccion And TblDetallePagos.IntDocumento = TblCartera.IntDocumento" & vbCrLf
                        StrSql += "Where TblCartera.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                        StrSql += "and TblCartera.IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
                        StrSql += "and TblCartera.IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                        StrSql += "and TblDetallePagos.IntTipoRecibo='" & Transaccion & "'" & vbCrLf
                        StrSql += "and TblDetallePagos.IntRecibo=" & PDocumento & vbCrLf
                        StrSql += "Order by TblCartera.IntDocumento"
                    Case Else
                        StrSql += "SELECT TblCartera.IntTransaccion" & vbCrLf
                        StrSql += ",TblCartera.IntDocumento" & vbCrLf
                        StrSql += ",TblCartera.IntCuota" & vbCrLf
                        StrSql += ",TblCartera.StrGrupo" & vbCrLf
                        StrSql += ",TblCartera.DatFecha" & vbCrLf
                        StrSql += ",TblCartera.DatVencimiento" & vbCrLf
                        StrSql += ",TblDocumentos.StrLocal as StrLocal" & vbCrLf
                        StrSql += ",TblCartera.IntEdadDoc" & vbCrLf
                        StrSql += ",TblCartera.IntVrDocumento as IntValorDocumento" & vbCrLf
                        StrSql += ",TblCartera.IntSaldoI as IntValorInicial" & vbCrLf
                        StrSql += ",TblCartera.IntIngresos as IntValorIngresos" & vbCrLf
                        StrSql += ",TblCartera.IntPagos as IntValorPagos" & vbCrLf
                        StrSql += ",TblCartera.IntSaldoF as IntValorSaldo" & vbCrLf
                        StrSql += ",TblCartera.IntIntereses" & vbCrLf
                        StrSql += ",TblDependencias.IntIdVinculado as DependenciaCod" & vbCrLf
                        StrSql += ",TblDependencias.StrNombre as DependenciaDes" & vbCrLf


                        StrSql += "FROM QryCartera as TblCartera" & vbCrLf
                        StrSql += "INNER JOIN TblDocumentos on TblCartera.IntEmpresa = TblDocumentos.IntEmpresa and TblCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblCartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
                        StrSql += "LEFT JOIN TblVinculados as TblDependencias on TblDocumentos.StrTercero = TblDependencias.StrTercero and TblDocumentos.IntVinculado = TblDependencias.IntIdVinculado" & vbCrLf
                        StrSql += "Where TblCartera.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                        StrSql += "and TblCartera.IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
                        StrSql += "and TblCartera.IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf

                        If PAnexoSoloTr = 1 Then
                            StrSql += "and TblDocumentos.IntTransaccion='" & Transaccion & "'" & vbCrLf
                        End If
                        StrSql += "and TblDocumentos.StrTercero='" & Tercero & "'" & vbCrLf
                        StrSql += "and TblDocumentos.StrLocal='" & StrLocal & "'" & vbCrLf
                        StrSql += "Order by TblCartera.IntDocumento"
                End Select
                'SQL += "SELECT *" & vbCrLf

            Case 1
                Select Case Tipo
                    Case 18
                        StrSql += "SELECT QryCarGrupo.IntTransaccion" & vbCrLf
                        StrSql += ",QryCarGrupo.IntDocumento" & vbCrLf
                        StrSql += ",QryCarGrupo.IntCuota" & vbCrLf
                        StrSql += ",QryCarGrupo.StrGrupo" & vbCrLf
                        StrSql += ",QryCarGrupo.DatFecha" & vbCrLf
                        StrSql += ",QryCarGrupo.DatVencimiento" & vbCrLf
                        StrSql += ",QryCarGrupo.StrLocal as StrLocal" & vbCrLf
                        StrSql += ",QryCarGrupo.IntEdadDoc" & vbCrLf
                        StrSql += ",QryCarGrupo.SaldoAnt as IntValorInicial" & vbCrLf
                        StrSql += ",QryCarGrupo.Ingresos as IntValorIngresos" & vbCrLf
                        StrSql += ",QryCarGrupo.Pagos as IntValorPagos" & vbCrLf
                        StrSql += ",QryCarGrupo.Saldo as IntValorSaldo" & vbCrLf

                        StrSql += ",QryCarGrupo.SaldoAnt1 as IntCapitalInicial" & vbCrLf
                        StrSql += ",QryCarGrupo.Ingresos1 as IntCapitalIngresos" & vbCrLf
                        StrSql += ",QryCarGrupo.Pagos1 as IntCapitalPagos" & vbCrLf
                        StrSql += ",QryCarGrupo.Saldo1 as IntCapitalSaldo" & vbCrLf

                        StrSql += ",QryCarGrupo.SaldoAnt2 as IntInteresesInicial" & vbCrLf
                        StrSql += ",QryCarGrupo.Ingresos2 as IntInteresesIngresos" & vbCrLf
                        StrSql += ",QryCarGrupo.Pagos2 as IntInteresesPagos" & vbCrLf
                        StrSql += ",QryCarGrupo.Saldo2 as IntInteresesSaldo" & vbCrLf

                        StrSql += ",QryCarGrupo.SaldoAnt3 as IntManejoInicial" & vbCrLf
                        StrSql += ",QryCarGrupo.Ingresos3 as IntManejoIngresos" & vbCrLf
                        StrSql += ",QryCarGrupo.Pagos3 as IntManejoPagos" & vbCrLf
                        StrSql += ",QryCarGrupo.Saldo3 as IntManejoSaldo" & vbCrLf

                        StrSql += ",TblGrupos.StrDescripcion as GrupoDes" & vbCrLf

                        StrSql += "From QryCarGrupo" & vbCrLf
                        StrSql += "Left Join TblGrupos on  QryCarGrupo.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
                        StrSql += "INNER JOIN TblDetallePagos on TblDetallePagos.IntEmpresa = QryCarGrupo.IntEmpresa and TblDetallePagos.IntTransaccion = QryCarGrupo.IntTransaccion And TblDetallePagos.IntDocumento = QryCarGrupo.IntDocumento" & vbCrLf
                        StrSql += "Where QryCarGrupo.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                        StrSql += "and IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
                        StrSql += "and IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                        StrSql += "and QryCarGrupo.StrTercero='" & Tercero & "'" & vbCrLf
                        StrSql += "and TblDetallePagos.IntTipoRecibo='" & Transaccion & "'" & vbCrLf
                        StrSql += "and TblDetallePagos.IntRecibo=" & PDocumento & vbCrLf
                        If PAnexoSoloTr = 1 Then
                            StrSql += "and QryCarGrupo.IntTransaccion='" & Transaccion & "'" & vbCrLf
                        End If

                        StrSql += "and StrLocal='" & StrLocal & "'" & vbCrLf
                        StrSql += "Order by QryCarGrupo.IntDocumento"
                    Case Else
                        'SQL += "SELECT *" & vbCrLf
                        StrSql += "SELECT QryCarGrupo.IntTransaccion" & vbCrLf
                        StrSql += ",QryCarGrupo.IntDocumento" & vbCrLf
                        StrSql += ",QryCarGrupo.IntCuota" & vbCrLf
                        StrSql += ",QryCarGrupo.StrGrupo" & vbCrLf
                        StrSql += ",QryCarGrupo.DatFecha" & vbCrLf
                        StrSql += ",QryCarGrupo.DatVencimiento" & vbCrLf
                        StrSql += ",QryCarGrupo.StrLocal as StrLocal" & vbCrLf
                        StrSql += ",QryCarGrupo.IntEdadDoc" & vbCrLf
                        'SQL += ",QryCarGrupo.IntVrDocumento as IntValorDocumento" & vbCrLf
                        StrSql += ",QryCarGrupo.SaldoAnt as IntValorInicial" & vbCrLf
                        StrSql += ",QryCarGrupo.Ingresos as IntValorIngresos" & vbCrLf
                        StrSql += ",QryCarGrupo.Pagos as IntValorPagos" & vbCrLf
                        StrSql += ",QryCarGrupo.Saldo as IntValorSaldo" & vbCrLf

                        StrSql += ",QryCarGrupo.SaldoAnt1 as IntCapitalInicial" & vbCrLf
                        StrSql += ",QryCarGrupo.Ingresos1 as IntCapitalIngresos" & vbCrLf
                        StrSql += ",QryCarGrupo.Pagos1 as IntCapitalPagos" & vbCrLf
                        StrSql += ",QryCarGrupo.Saldo1 as IntCapitalSaldo" & vbCrLf

                        StrSql += ",QryCarGrupo.SaldoAnt2 as IntInteresesInicial" & vbCrLf
                        StrSql += ",QryCarGrupo.Ingresos2 as IntInteresesIngresos" & vbCrLf
                        StrSql += ",QryCarGrupo.Pagos2 as IntInteresesPagos" & vbCrLf
                        StrSql += ",QryCarGrupo.Saldo2 as IntInteresesSaldo" & vbCrLf

                        StrSql += ",QryCarGrupo.SaldoAnt3 as IntManejoInicial" & vbCrLf
                        StrSql += ",QryCarGrupo.Ingresos3 as IntManejoIngresos" & vbCrLf
                        StrSql += ",QryCarGrupo.Pagos3 as IntManejoPagos" & vbCrLf
                        StrSql += ",QryCarGrupo.Saldo3 as IntManejoSaldo" & vbCrLf

                        StrSql += ",TblGrupos.StrDescripcion as GrupoDes" & vbCrLf

                        StrSql += "From QryCarGrupo" & vbCrLf
                        StrSql += "Left Join TblGrupos on  QryCarGrupo.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
                        'SQL += "INNER Join TblTransacciones on  QryCarGrupo.IntEmpresa = TblTransacciones.intEmpresa and QryCarGrupo.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
                        StrSql += "Where QryCarGrupo.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                        StrSql += "and IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
                        StrSql += "and IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                        StrSql += "and StrTercero='" & Tercero & "'" & vbCrLf
                        If PAnexoSoloTr = 1 Then
                            StrSql += "and IntTransaccion='" & Transaccion & "'" & vbCrLf
                        End If

                        StrSql += "and StrLocal='" & StrLocal & "'" & vbCrLf
                        StrSql += "Order by IntDocumento"

                End Select



            Case 2
                StrSql += "SELECT IntForPago as ForPagoCod" & vbCrLf
                StrSql += ",StrDocRef as  DocRef" & vbCrLf
                StrSql += ",IntValor as  Valor" & vbCrLf
                StrSql += ",TblFormasdepago.StrDescripcion as ForPagoDes" & vbCrLf
                StrSql += ",StrObservaciones as Observaciones" & vbCrLf
                StrSql += "From TblDocumentosPago	" & vbCrLf
                StrSql += "inner join TblFormasdepago on tbldocumentospago.intforpago = tblformasdepago.intidformapago" & vbCrLf
                'SQL += "Left Join TblGrupos on  QryCarGrupo.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
                'SQL += "INNER Join TblTransacciones on  QryCarGrupo.IntEmpresa = TblTransacciones.intEmpresa and QryCarGrupo.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
                StrSql += "Where IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrSql += "and IntTransaccion='" & Transaccion & "'" & vbCrLf
                StrSql += "and IntDocumento=" & PDocumento & vbCrLf

                'SQL += "Order by IntDocumento"
            Case 3
                StrSql += "SELECT TblIvas.IntIdIva as Codigo" & vbCrLf
                StrSql += ",TblIvas.Strdescripcion as Descripcion" & vbCrLf
                StrSql += ",TblIvas.IntValor  as Porcentaje" & vbCrLf
                StrSql += ",Sum(TblDetalleDocumentos.IntValorTotal) as Valor" & vbCrLf
                StrSql += ",Sum(TblDetalleDocumentos.IntValorTotal - TblDetalleDocumentos.IntValorDescuento) as SubTotal" & vbCrLf

                StrSql += ",Sum(TblDetalleDocumentos.IntValorIva) as Iva" & vbCrLf
                StrSql += "From TblDetalleDocumentos" & vbCrLf
                StrSql += "inner join TblProductos on TblDetalleDocumentos.StrProducto = TblProductos.Stridproducto" & vbCrLf
                StrSql += "inner join TblIvas on TblProductos.IntIva = TblIvas.intidiva" & vbCrLf


                StrSql += "Where IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrSql += "and IntTransaccion='" & Transaccion & "'" & vbCrLf
                StrSql += "and IntDocumento=" & PDocumento & vbCrLf

                StrSql += "Group by TblIvas.IntIdIva" & vbCrLf
                StrSql += ",TblIvas.Strdescripcion" & vbCrLf
                StrSql += ",TblIvas.IntValor" & vbCrLf
            Case 4
                'SQL += "SELECT *" & vbCrLf
                StrSql += "SELECT TblCuotas.IntTransaccion as Transaccion" & vbCrLf
                StrSql += ",TblCuotas.IntDocumento as Documento" & vbCrLf
                StrSql += ",TblCuotas.IntCuota as Cuota" & vbCrLf
                StrSql += ",TblCuotas.DatVencimiento as Vencimiento" & vbCrLf
                StrSql += ",TblCuotas.IntPorcentaje as Porcentaje" & vbCrLf
                StrSql += ",TblCuotas.IntValor as Valor" & vbCrLf
                StrSql += ",TblDocumentos.DatFecha as Fecha" & vbCrLf
                StrSql += ",TblDocumentos.IntCuotas as Cuotas" & vbCrLf
                StrSql += ",TblTerceros.StrIdTercero as TerceroCodigo" & vbCrLf
                StrSql += ",TblTerceros.StrNombre as TerceroNombre" & vbCrLf
                StrSql += ",TblTerceros.IntIdentificacion as TerceroCodAuxiliar" & vbCrLf
                StrSql += ",TblTerceros.StrDireccion as TerceroDireccion" & vbCrLf
                StrSql += ",TblTerceros.StrTelefono as TerceroTelefono" & vbCrLf
                StrSql += ",TblCiudades.StrIdCiudad as TerceroCiudad" & vbCrLf
                StrSql += ",TblCiudades.StrDescripcion as TerceroCiudadDes" & vbCrLf
                StrSql += ",dbo.MontoEscrito(TblCuotas.IntValor,'" & Cl_VariablesGlobales.Usuario.Moneda & "')  as MontoEscrito" & vbCrLf




                StrSql += "FROM TblDocumentosCuotas as TblCuotas" & vbCrLf
                StrSql += "INNER JOIN TblDocumentos on TblCuotas.IntEmpresa = TblDocumentos.IntEmpresa and TblCuotas.IntTransaccion = TblDocumentos.IntTransaccion And TblCuotas.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
                StrSql += "INNER JOIN TblTerceros on TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                StrSql += "LEFT JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
                StrSql += "Where TblCuotas.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrSql += "and TblCuotas.IntTransaccion='" & Transaccion & "'" & vbCrLf
                StrSql += "and TblCuotas.IntDocumento=" & PDocumento & vbCrLf
                StrSql += "Order by TblCuotas.IntCuota"
            Case 5
                StrSql = "Select TblDescuentoFin.IntEmpresa as Empresa " & vbCrLf
                StrSql += ",TblDescuentoFin.IntTransaccion as Transaccion " & vbCrLf
                StrSql += ",TblDescuentoFin.IntDocumento as Documento" & vbCrLf
                StrSql += ",TblDescuentoFin.DatFeclDescuentoFin as Fecha " & vbCrLf
                StrSql += ",TblDescuentoFin.IntPorDescuentoFin as DescFin" & vbCrLf
                StrSql += ",TblDescuentoFin.IntValDescuentoFin as ValorDescFin" & vbCrLf
                StrSql += ",TblDescuentoFin.StrConceptoPago as Cpto" & vbCrLf
                StrSql += ",(TblDocumentos.IntNeto-TblDescuentoFin.IntValDescuentoFin) as TotalDescFin" & vbCrLf
                StrSql += ",TblDocumentos.IntValor1 as Valor1" & vbCrLf
                StrSql += ",TblDocumentos.IntValor2 as Valor2" & vbCrLf
                StrSql += ",TblDocumentos.IntValor3 as Valor3" & vbCrLf
                StrSql += ",TblDocumentos.IntValor4 as Valor4" & vbCrLf
                StrSql += " From TblDescuentoFin" & vbCrLf
                StrSql += " Inner Join TblDocumentos on TblDocumentos.IntEmpresa=TblDescuentoFin.IntEmpresa and TblDocumentos.IntTransaccion=TblDescuentoFin.IntTransaccion and TblDocumentos.IntDocumento=TblDescuentoFin.IntDocumento" & vbCrLf
                StrSql += " Where TblDescuentoFin.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrSql += " And TblDescuentoFin.IntTransaccion  = '" & Transaccion & "'" & vbCrLf
                StrSql += " And TblDescuentoFin.IntDocumento  = " & PDocumento & vbCrLf
                StrSql += " Order By TblDescuentoFin.DatFeclDescuentoFin" & vbCrLf
            Case 6

                Try


                    'Si esta entrando desde el diseñador de Formatos, entonces mostramos los campos basicos que debe tener el formato
                    If PDocumento = 0 Then
                        Return "SELECT 'UNIDAD' AS UNIDAD, 'MES 1' AS [MES 1],'MES 2' AS [MES 2],'MES 3' AS [MES 3],'MES 4' AS [MES 4]"
                    End If

                    Dim SQLWHERE As String
                    Dim PeriodosAtras As Integer
                    Dim AnioAtras As Integer
                    Dim strSQLMeses As String = ""

                    Dim AnioDocumento As Integer
                    Dim PeriodoDocumento As Integer
                    Dim FechaDocumento As DateTime

                    'Ubico el año del documento que estan consultando
                    AnioDocumento = Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, PDocumento, "IntAno")
                    'Ubico el periodo del documento que estan consultando
                    PeriodoDocumento = Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, PDocumento, "IntPeriodo")

                    FechaDocumento = Cl_FuncionesBD.GetDocumentoCampoFecha(Transaccion, PDocumento, "DatFecha")

                    'Si el Documento consultado no tiene periodo, entonces ubico el periodo actual
                    If AnioDocumento = 0 Then
                        AnioDocumento = Cl_VariablesGlobales.AgnoActual
                    End If

                    If PeriodoDocumento = 0 Then
                        PeriodoDocumento = Cl_VariablesGlobales.PeriodoActual
                    End If


                    ''Validar Periodo actual
                    Select Case PeriodoDocumento
                        Case 1
                            ''Si es Enero, entonces debo restar un año y comienza desde OCTUBRE
                            PeriodosAtras = 10
                            AnioAtras = AnioDocumento - 1
                        Case 2
                            ''Si es Febrero, entonces debo restar un año y comienza desde NOVIEMBRE
                            PeriodosAtras = 11
                            AnioAtras = AnioDocumento - 1
                        Case 3
                            ''Si es MARZO, entonces debo restar un año y comienza desde DICIEMBRE
                            PeriodosAtras = 12
                            AnioAtras = AnioDocumento - 1
                        Case Else
                            ''Si es MAYOR A MARZO, entonces el año es el mismo y resto 3 meses
                            AnioAtras = AnioDocumento
                            PeriodosAtras = PeriodoDocumento - 3
                    End Select

                    SQLWHERE = "WHERE       " & vbCrLf
                    SQLWHERE += "((TblDocumentos.StrTercero = '" & Cl_VariablesGlobales.TerceroActual & "' ) And (TblDocumentos.IntTransaccion = '" & Transaccion & "'))" & vbCrLf

                    SQLWHERE += "AND (((TblDocumentos.IntPeriodo >= " & PeriodosAtras & " ) And (TblDocumentos.IntAno = " & AnioAtras & ")" & vbCrLf


                    If AnioAtras = AnioDocumento Then
                        SQLWHERE += "AND (TblDocumentos.IntPeriodo <= " & PeriodoDocumento & ")"
                    End If

                    SQLWHERE += " OR (TblDocumentos.IntPeriodo <= " & PeriodoDocumento & ") And (TblDocumentos.IntAno = " & AnioDocumento & "))" & vbCrLf

                    If AnioAtras = AnioDocumento Then
                        SQLWHERE += "AND (TblDocumentos.IntPeriodo >= " & PeriodosAtras & ")"
                    End If

                    SQLWHERE += ")"


                    ''Variable para la conversión de numero a meses
                    strSQLMeses = "When	TblDocumentos.IntPeriodo  = 1 Then 'ENERO'" & vbCrLf
                    strSQLMeses += "WHEN	TblDocumentos.IntPeriodo  = 2 THEN 'FEBRERO'" & vbCrLf
                    strSQLMeses += "When	TblDocumentos.IntPeriodo  = 3 Then 'MARZO'" & vbCrLf
                    strSQLMeses += "WHEN	TblDocumentos.IntPeriodo  = 4 THEN 'ABRIL'" & vbCrLf
                    strSQLMeses += "When	TblDocumentos.IntPeriodo  = 5 Then 'MAYO'" & vbCrLf
                    strSQLMeses += "WHEN	TblDocumentos.IntPeriodo  = 6 THEN 'JUNIO'" & vbCrLf
                    strSQLMeses += "When	TblDocumentos.IntPeriodo  = 7 Then 'JULIO'" & vbCrLf
                    strSQLMeses += "WHEN	TblDocumentos.IntPeriodo  = 8 THEN 'AGOSTO'" & vbCrLf
                    strSQLMeses += "When	TblDocumentos.IntPeriodo  = 9 Then 'SEPTIEMBRE'" & vbCrLf
                    strSQLMeses += "WHEN	TblDocumentos.IntPeriodo  = 10 THEN 'OCTUBRE'" & vbCrLf
                    strSQLMeses += "When	TblDocumentos.IntPeriodo  = 11 Then 'NOVIEMBRE'" & vbCrLf
                    strSQLMeses += "WHEN	TblDocumentos.IntPeriodo  = 12 THEN 'DICIEMBRE'" & vbCrLf

                    'Consulta Inicial para ubicar los meses donde se encuentra información
                    StrSql = "DECLARE @CAMPOS As VARCHAR(250)" & vbCrLf
                    StrSql += "DECLARE @sql nvarchar(max)" & vbCrLf
                    StrSql += "Set @CAMPOS = STUFF(" & vbCrLf
                    StrSql += "(" & vbCrLf
                    StrSql += "SELECT " & vbCrLf
                    StrSql += "    ',' + QUOTENAME(LTRIM(Periodo))" & vbCrLf
                    StrSql += "	FROM " & vbCrLf
                    StrSql += "(Select DISTINCT TblDocumentos.IntAno,TblDocumentos.IntPeriodo," & vbCrLf
                    StrSql += "CASE " & vbCrLf
                    StrSql += strSQLMeses & vbCrLf
                    StrSql += "End As Periodo" & vbCrLf
                    StrSql += "FROM            TblDocumentos INNER JOIN" & vbCrLf
                    StrSql += "TblDetalleDocumentos On TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa And TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion And " & vbCrLf
                    StrSql += "TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento INNER JOIN" & vbCrLf
                    StrSql += "TblProductos On TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto INNER JOIN" & vbCrLf
                    StrSql += "TblUnidades On TblProductos.StrUnidad = TblUnidades.StrIdUnidad						" & vbCrLf
                    StrSql += SQLWHERE
                    StrSql += "GROUP BY TblDocumentos.IntAno,TblDocumentos.IntPeriodo,TblDocumentos.IntEmpresa, TblDetalleDocumentos.StrUnidad, TblUnidades.StrDescripcion" & vbCrLf
                    StrSql += ") As T " & vbCrLf
                    StrSql += "ORDER BY IntAno,IntPeriodo" & vbCrLf
                    StrSql += "For XML PATH('')" & vbCrLf
                    StrSql += "),1 , 1, '');" & vbCrLf
                    StrSql += "Select @CAMPOS as Columnas" & vbCrLf

                    Dim Campos As String
                    Dim ds1 As New DataSet
                    ds1 = Cl_FuncionesFormatos.GetDataSetAnexo(StrSql)
                    'string con los meses donde se encuentra información
                    Campos = ds1.Tables(0).Rows(0).Item(0).ToString

                    If String.IsNullOrEmpty(Campos) Then
                        'Aqui se debe validar si no se generan las columnas dinamicas, entonces debememos retornar un error.
                        Return "SELECT '' AS UNIDAD, '' AS [MES 1],'' AS [MES 2],'' AS [MES 3],'' AS [MES 4]"
                    End If

                    Dim TituloRegistro As String = ""
                    Dim Registros As String = ""
                    'Convertimos a lista los campos donde tenemos información
                    Dim ListaCampos = Campos.Split(",")
                    Dim i As Integer = 1
                    'Ubicamos los Meses que deben existir en la consulta sin importar si tenemos datos en ellos
                    TituloRegistro = ObtenerTituloReporte(PeriodoDocumento)

                    Dim ListaReal = TituloRegistro.Split(",")
                    TituloRegistro = ""
                    ''Recorremos la lista de meses
                    For Each item As String In ListaReal

                        TituloRegistro += item.Replace("[", "'").Replace("]", "' AS [MES " & i & "],")
                        ''Si en la lista de meses que debemos mostrar no existe información debemos crear el titulo en la consulta final
                        If ListaCampos.Contains(item) Then
                            Registros += item.Replace("[", "CAST([").Replace("]", "] As VARCHAR(20)),")
                        Else
                            Registros += "'' AS " & item & " ,"
                        End If


                        i = i + 1
                    Next

                    'Quitamos la ultima coma(,) de la lista de campos y lista de titulos
                    TituloRegistro = Left(TituloRegistro, TituloRegistro.Length - 1)
                    Registros = Left(Registros, Registros.Length - 1)



                    'Generamos la consulta definitiva ya con todos los cambios
                    StrSql = "SELECT 'Unidad de medida' UNIDAD,  " + TituloRegistro & vbCrLf
                    StrSql += "UNION SELECT UPPER (StrDescripcion) StrUnidad,  " + Registros & vbCrLf
                    StrSql += "FROM" & vbCrLf
                    StrSql += "(" & vbCrLf
                    StrSql += "SELECT TblDocumentos.IntEmpresa AS empresa,  " & vbCrLf
                    StrSql += "CASE " & vbCrLf
                    StrSql += strSQLMeses & vbCrLf
                    StrSql += "End As Periodo" & vbCrLf
                    StrSql += ",TblUnidades.StrDescripcion, SUM(CAST(TblDetalleDocumentos.IntCantidad AS  decimal(10," & IIf(Cl_VariablesGlobales.DecimalesCantidad > 6, 6, Cl_VariablesGlobales.DecimalesCantidad) & "))) as Total" & vbCrLf
                    StrSql += "FROM            TblDocumentos INNER JOIN" & vbCrLf
                    StrSql += "TblDetalleDocumentos ON TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa AND TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion AND " & vbCrLf
                    StrSql += "TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento INNER JOIN" & vbCrLf
                    StrSql += "TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto INNER JOIN" & vbCrLf
                    StrSql += "TblUnidades On TblDetalleDocumentos.StrUnidad = TblUnidades.StrIdUnidad " & vbCrLf
                    StrSql += SQLWHERE
                    StrSql += "AND TblDocumentos.DatFecha <='" & FechaDocumento & "'" & vbCrLf
                    StrSql += "GROUP BY TblDocumentos.IntAno,TblDocumentos.IntPeriodo,TblDocumentos.IntEmpresa, TblUnidades.StrDescripcion" & vbCrLf
                    StrSql += ") As Datos" & vbCrLf
                    StrSql += "PIVOT" & vbCrLf
                    StrSql += "(SUM(Datos.Total) " & vbCrLf
                    StrSql += "For Datos.Periodo IN (" & vbCrLf
                    StrSql += Campos & vbCrLf
                    StrSql += ")" & vbCrLf
                    StrSql += ") As Consumo ORDER BY 2 DESC;" & vbCrLf
                Catch ex As Exception
                    Return "SELECT '' AS UNIDAD, '' AS [MES 1],'' AS [MES 2],'' AS [MES 3],'' AS [MES 4]"
                End Try
            Case Else
                Cl_FuncionesForms.MensajeCritico("Anexo no Configurado")
        End Select

        Return StrSql
    End Function


    ''' <summary>
    ''' Sirve para obtener la lista de meses que se debe mostrar en el anexo de consumo
    ''' </summary>
    ''' <param name="Mes">Mes actual del documento</param>
    ''' <returns>String</returns>
    Public Shared Function ObtenerTituloReporte(Mes As Integer) As String
        Select Case Mes
            Case 1
                Return "[OCTUBRE],[NOVIEMBRE],[DICIEMBRE],[ENERO]"
            Case 2
                Return "[NOVIEMBRE],[DICIEMBRE],[ENERO],[FEBRERO]"
            Case 3
                Return "[DICIEMBRE],[ENERO],[FEBRERO],[MARZO]"
            Case 4
                Return "[ENERO],[FEBRERO],[MARZO],[ABRIL]"
            Case 5
                Return "[FEBRERO],[MARZO],[ABRIL],[MAYO]"
            Case 6
                Return "[MARZO],[ABRIL],[MAYO],[JUNIO]"
            Case 7
                Return "[ABRIL],[MAYO],[JUNIO],[JULIO]"
            Case 8
                Return "[MAYO],[JUNIO],[JULIO],[AGOSTO]"
            Case 9
                Return "[JUNIO],[JULIO],[AGOSTO],[SEPTIEMBRE]"
            Case 10
                Return "[JULIO],[AGOSTO],[SEPTIEMBRE],[OCTUBRE]"
            Case 11
                Return "[AGOSTO],[SEPTIEMBRE],[OCTUBRE],[NOVIEMBRE]"
            Case 12
                Return "[SEPTIEMBRE],[OCTUBRE],[NOVIEMBRE],[DICIEMBRE]"
        End Select

        Return ""
    End Function
    ''' <summary>
    ''' DataSet Detalle Cartera
    ''' </summary>
    ''' <param name="sql"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetDataSetAnexo(ByVal sql As String) As DataSet
        Dim cmd As New Cl_EjecutarSQL
        Return cmd.SelectSqlDataSet(sql, "Anexo")
    End Function

    Public Shared Function GetSqlPago(ByVal PTransaccion As String, ByVal PDocumento As Long, PFormato As Integer) As String
        Dim Strsql As String = ""
        Dim AplicaA As Byte
        Dim StrMarcaAgua As String
        StrMarcaAgua = Cl_FuncionesBD.GetFormatoCampoString(PFormato, "StrMarcaAgua")
        AplicaA = Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntTipoPago")
        Try

            Strsql = "Select TblDocumentos.StrTercero,Sum(TblCartera.IntSaldoF) As ValorS" & vbCrLf
            Strsql += "from QryCartera As TblCartera" & vbCrLf
            Strsql += "INNER JOIN TblDocumentos  On TblCartera.IntEmpresa = TblDocumentos.IntEmpresa And TblCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblCartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
            Strsql += "Inner Join TblTransacciones On TblCartera.IntEmpresa = TblTransacciones.IntEmpresa And TblCartera.IntTransaccion= TblTransacciones.IntIdTransaccion" & vbCrLf
            Strsql += "Where TblCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And TblCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And TblCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Select Case AplicaA
                Case 1
                    Strsql += "And Tbltransacciones.IntCxc = 1" & vbCrLf
                Case 2
                    Strsql += "And Tbltransacciones.IntCxP = 1" & vbCrLf
            End Select



            Strsql += "Group by TblDocumentos.Strtercero" & vbCrLf
            Cl_FuncionesBD.ActualizaConsulta("QryCarteraTercero" & Cl_VariablesGlobales.Usuario.Usuario, Strsql)


            Strsql = "Select Origen" & vbCrLf
            Strsql += ",Id As Id" & vbCrLf
            Strsql += ",Empresa" & vbCrLf
            Strsql += ",Transaccion As TrPago" & vbCrLf
            Strsql += ",Documento As DocPago" & vbCrLf
            Strsql += ",ForPago" & vbCrLf
            Strsql += ",Banco" & vbCrLf
            Strsql += ",TrPago As Transaccion" & vbCrLf
            Strsql += ",DocPago As Documento" & vbCrLf
            Strsql += ",Cuota" & vbCrLf
            Strsql += ",Cuotas" & vbCrLf
            Strsql += ",Concepto" & vbCrLf
            Strsql += ",Grupo" & vbCrLf
            Strsql += ",Naturaleza" & vbCrLf
            Strsql += ",DocRef" & vbCrLf
            Strsql += ",Local" & vbCrLf
            Strsql += ",Referencia" & vbCrLf
            If Cl_VariablesGlobales.ModoActual = 1 Then
                Strsql += ",CuentaNIIF As Cuenta" & vbCrLf
            Else
                Strsql += ",CuentaPCGA As Cuenta" & vbCrLf
            End If
            Strsql += ",CuentaNIIF As CuentaNIIF" & vbCrLf
            Strsql += ",CuentaPCGA As CuentaPCGA" & vbCrLf
            Strsql += ",Base" & vbCrLf
            Strsql += ",TblSucursales.StrIdSucursal As Sucursal" & vbCrLf
            Strsql += ",TblSucursales.StrDescripcion As SucursalDes" & vbCrLf
            Strsql += ",TblCCosto.StrIdCcosto As CCosto" & vbCrLf
            Strsql += ",TblCCosto.StrDescripcion As CCostoDes" & vbCrLf
            Strsql += ",TblSubCCosto.StrIdSubCcosto As SubCCosto" & vbCrLf
            Strsql += ",TblSubCCosto.StrDescripcion As SubCCostoDes" & vbCrLf
            Strsql += ",Detalle" & vbCrLf
            Strsql += ",BancoCon" & vbCrLf
            Strsql += ",BancoConDes" & vbCrLf
            Strsql += ",(Valor) As Valor" & vbCrLf
            Strsql += ",(Case Naturaleza When 1 Then (Valor)  Else 0 End) As 'Debito'" & vbCrLf
            Strsql += ",(CASE Naturaleza When 2 THEN (Valor)  ELSE 0 END) AS 'Credito' " & vbCrLf
            Strsql += ",TblDocPagos.DatFecha as Fecha" & vbCrLf
            Strsql += ",TblDocPagos.DatFechaPago as FechaPago" & vbCrLf
            Strsql += ",TblDocPagos.StrObservaciones as Observaciones" & vbCrLf
            Strsql += ",TblDocPagos.StrBeneficiario as Beneficiario" & vbCrLf
            Strsql += ",TblDocPagos.IntPago as Pago" & vbCrLf
            Strsql += ",TblDocPagos.StrUsuarioGra as UsuarioGra" & vbCrLf
            Strsql += ",TblDocPagos.IntCaja as Caja " & vbCrLf
            'Strsql += ",dbo.MontoEscrito(abs(TblDocPagos.IntPago)) + ' " & Cl_FuncionesBD.GetUsuarioCampoString1(Cl_VariablesGlobales.Usuario.Usuario, "StrMoneda") & "' as MontoEscrito" & vbCrLf
            Strsql += ",dbo.MontoEscrito(abs(TblDocPagos.IntPago),'" & Cl_VariablesGlobales.Usuario.Moneda & "')  as MontoEscrito" & vbCrLf

            Strsql += ",CASE TblDocPagos.IntEstado" & vbCrLf
            Strsql += "When 2 THEN 'ANULADO' " & vbCrLf
            Strsql += "else '" & StrMarcaAgua & "'" & vbCrLf
            Strsql += "End as MarcaAgua" & vbCrLf




            Strsql += ",TblTerceros.StrNombre as TerceroNombre" & vbCrLf
            Strsql += ",TblTerceros.StrIdTercero + '-' + cast(TblTerceros.IntDv as varchar) as Tercero" & vbCrLf
            Strsql += ",TblTerceros.StrCiudad as Ciudad" & vbCrLf
            Strsql += ",TblTerceros.StrDireccion as TerceroDireccion" & vbCrLf
            Strsql += ",TblTerceros.StrTelefono as TerceroTelefono" & vbCrLf
            Strsql += ",TblTerceros.StrCuenta as TerceroCuentaBanco" & vbCrLf
            Strsql += ",TblTerceros.IntTipoCuenta as TerceroTipoCuentaBanco" & vbCrLf
            Strsql += ",TblTerceros.StrEntidad as TerceroBanco" & vbCrLf
            Strsql += ",TblTerceros.StrDato1 as TerceroDato1" & vbCrLf

            Strsql += ",TblVinculados.IntIdVinculado as DependenciaCodigo" & vbCrLf
            Strsql += ",TblVinculados.StrNombre as DependenciaNombre" & vbCrLf
            Strsql += ",TblVinculados.StrDireccion as DependenciaDireccion" & vbCrLf
            Strsql += ",TblVinculados.StrTelefono as DependenciaTelefono" & vbCrLf
            Strsql += ",TblVinculados.StrEan as DependenciaEan" & vbCrLf
            Strsql += ",TblCiudadesVin.StrIdCiudad as DependenciaCiudad" & vbCrLf
            Strsql += ",TblCiudadesVin.StrDescripcion as DependenciaCiudadDes" & vbCrLf
            Strsql += ",TblVendedoresVin.StrIdVendedor as DependenciaVendedor" & vbCrLf
            Strsql += ",TblVendedoresVin.StrNombre as DependenciaVendedorNom" & vbCrLf


            Strsql += ",TblPlanContable.StrDescripcion as CuentaDes" & vbCrLf

            Strsql += ",TblEntidades.StrIdEntidad as Entidad" & vbCrLf
            Strsql += ",TblEntidades.StrDescripcion as EntidadDes" & vbCrLf
            Strsql += ",TblCiudades.StrDescripcion as TerceroCiudadDes" & vbCrLf
            Strsql += ",TblFormasdePago.StrDescripcion as ForPagoDes" & vbCrLf
            Strsql += ",TblEmpresas.StrEmpresa as EmpresaNombre" & vbCrLf
            Strsql += ",TblEmpresas.StrNit as EmpresaNit" & vbCrLf
            Strsql += ",TblEmpresas.Logo as Logo" & vbCrLf
            Strsql += ",TblEmpresas.StrDireccion as EmpresaDireccion" & vbCrLf
            Strsql += ",TblEmpresas.StrTelefono as EmpresaTelefono" & vbCrLf
            Strsql += ",TblTransacciones.StrDescripcion as TransaccionDes" & vbCrLf
            Strsql += ",QryPagos.Tercero as TerceroDetalle" & vbCrLf
            Strsql += ",T1.StrNombre as TerceroDetalleNombre" & vbCrLf
            Strsql += ",TblLocales.StrDescripcion as LocalDes" & vbCrLf
            Strsql += ",TblLocales.StrUbicacion as LocalDireccion" & vbCrLf
            Strsql += ",TblArrendatarios.StrIdTercero as Arrendatario" & vbCrLf
            Strsql += ",TblArrendatarios.StrNombre as ArrendatarioNom" & vbCrLf
            Strsql += ",QryCarteraTercero.Valors as TerceroSaldoCartera" & vbCrLf
            Strsql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "' as Usuario" & vbCrLf
            Strsql += ",'" & Cl_VariablesGlobales.Usuario.Nombre & "' as UsuarioNom" & vbCrLf
            Strsql += ",TblSectores.StrIdSector as Sector" & vbCrLf
            Strsql += ",TblSectores.StrDescripcion as SectorDes" & vbCrLf
            Strsql += ",TblTerParametro1.StrIdParametro as TerParametro1" & vbCrLf
            Strsql += ",TblTerParametro1.StrDescripcion as TerParametro1Des" & vbCrLf



            Strsql += "FROM QryPagos " & vbCrLf
            Strsql += "INNER JOIN TblDocPagos ON QryPagos.Empresa = TblDocPagos.IntEmpresa And QryPagos.TrPago = TblDocPagos.IntTipoRecibo and QryPagos.DocPago = TblDocPagos.IntRecibo" & vbCrLf
            Strsql += "INNER JOIN TblTerceros ON TblDocPagos.StrTercero = TblTerceros.StrIdTercero " & vbCrLf
            Strsql += "LEFT JOIN QryCarteraTercero" & Cl_VariablesGlobales.Usuario.Usuario & " As QryCarteraTercero  ON TblTerceros.StrIdTercero = QryCarteraTercero.StrTercero" & vbCrLf
            Strsql += "INNER JOIN TblEmpresas ON QryPagos.Empresa = TblEmpresas.IntIdEmpresa" & vbCrLf
            Strsql += "INNER JOIN TblTransacciones ON QryPagos.Empresa = TblTransacciones.IntEmpresa And QryPagos.TrPago = TblTransacciones.IntIdTransaccion" & vbCrLf
            Strsql += "INNER JOIN TblTerceros AS T1 ON QryPagos.Tercero = T1.StrIdTercero " & vbCrLf
            Strsql += "INNER JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
            Strsql += "INNER JOIN TblVinculados ON TblDocPagos.IntVinculado = TblVinculados.IntIdVinculado and TblDocPagos.StrTercero = TblVinculados.StrTercero" & vbCrLf
            Strsql += "INNER JOIN TblCiudades AS TblCiudadesVin ON TblCiudadesVin.StrIdCiudad = TblVinculados.StrZona" & vbCrLf
            Strsql += "INNER JOIN TblVendedores AS TblVendedoresVin ON TblVendedoresVin.StrIdVendedor = TblVinculados.StrVendedor" & vbCrLf
            Strsql += "LEFT JOIN TblFormasdePago ON QryPagos.ForPago = TblFormasdePago.IntIdFormaPago " & vbCrLf
            Strsql += "LEFT JOIN TblEntidades ON TblTerceros.StrEntidad = TblEntidades.StrIdEntidad" & vbCrLf
            Strsql += "LEFT JOIN TblSucursales ON QryPagos.Empresa = TblSucursales.IntEmpresa and  QryPagos.Sucursal = TblSucursales.StrIdSucursal" & vbCrLf
            Strsql += "LEFT JOIN TblCCosto ON QryPagos.Empresa = TblCCosto.IntEmpresa And QryPagos.CCosto = TblCCosto.StrIdCCosto" & vbCrLf
            Strsql += "LEFT JOIN TblSubCCosto ON QryPagos.Empresa = TblSubCCosto.IntEmpresa And QryPagos.SubCCosto = TblSubCCosto.StrIdSubCCosto" & vbCrLf
            Strsql += "LEFT JOIN TblSectores ON TblSectores.StrIdSector = TblTerceros.StrSector" & vbCrLf
            Strsql += "LEFT JOIN TblTerParametro1 ON TblTerParametro1.StrIdParametro = TblTerceros.StrParametro1" & vbCrLf


            If Cl_VariablesGlobales.ModoActual = 1 Then
                Strsql += "INNER JOIN TblPlanContableNIIF as TblPlanContable ON    QryPagos.empresa = TblPlancontable.Intempresa and QryPagos.CuentaNIIF = TblPlanContable.StrIdCuenta" & vbCrLf
            Else

                Strsql += "INNER JOIN TblPlanContablePCGA as TblPlanContable ON QryPagos.empresa = TblPlancontable.Intempresa and  QryPagos.CuentaPCGA = TblPlanContable.StrIdCuenta" & vbCrLf

            End If

            'Strsql += "LEFT JOIN TblLocales ON QryPagos.DocRef = TblLocales.StrIdLocal" & vbCrLf
            Strsql += "LEFT JOIN TblLocales ON QryPagos.Local = TblLocales.StrIdLocal" & vbCrLf
            Strsql += "LEFT JOIN TblTerceros as TblArrendatarios  ON TblLocales.StrArrendatario = TblArrendatarios.StrIdTercero" & vbCrLf

            Strsql += "Where Empresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And TrPago = '" & PTransaccion & "'" & vbCrLf
            Strsql += "AND DocPago  = " & PDocumento & vbCrLf

            'ojo para manejo

            'If Cl_FuncionesBD.GetEmpresaCampoInteger("IntCalculaCartera") <> 1 Then
            'Strsql += "AND Cuota <> " & Cl_VariablesGlobales.TipoManejo & vbCrLf
            'End If

            'Strsql += "order by QryPagos.Origen Desc,QryPagos.DocRef Desc"
            Strsql += "order by QryPagos.Origen ,QryPagos.DocRef Desc"


            Return Strsql
        Catch ex As Exception
            Return ""
        End Try

    End Function
    ''' <summary>
    ''' DataSet de Pagos
    ''' </summary>
    ''' <param name="sql"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetDataSetPagos(ByVal sql As String) As DataSet
        Dim cmd As New Cl_EjecutarSQL
        Return cmd.SelectSqlDataSet(sql, "Datos")
    End Function
    Public Shared Function GetSqlPagoEncabezado(ByVal PTransaccion As String, ByVal PDocumento As Long, PFormato As Integer) As String
        Dim Strsql As String = ""
        Dim AplicaA As Byte
        Dim StrMarcaAgua As String
        StrMarcaAgua = Cl_FuncionesBD.GetFormatoCampoString(PFormato, "StrMarcaAgua")
        AplicaA = Cl_FuncionesBD.GetTransaccionCampoByte(PTransaccion, "IntTipoPago")
        Try

            Strsql = "select TblDocumentos.StrTercero,Sum(TblCartera.IntSaldoF) as ValorS" & vbCrLf
            Strsql += "from QryCartera as TblCartera" & vbCrLf
            Strsql += "INNER JOIN TblDocumentos  on TblCartera.IntEmpresa = TblDocumentos.IntEmpresa And TblCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblCartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
            Strsql += "Inner Join TblTransacciones on TblCartera.IntEmpresa = TblTransacciones.IntEmpresa and TblCartera.IntTransaccion= TblTransacciones.IntIdTransaccion" & vbCrLf
            Strsql += "Where TblCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And TblCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "and TblCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Select Case AplicaA
                Case 1
                    Strsql += "And Tbltransacciones.IntCxc = 1" & vbCrLf
                Case 2
                    Strsql += "And Tbltransacciones.IntCxP = 1" & vbCrLf
            End Select



            Strsql += "Group by TblDocumentos.Strtercero" & vbCrLf
            Cl_FuncionesBD.ActualizaConsulta("QryCarteraTercero" & Cl_VariablesGlobales.Usuario.Usuario, Strsql)


            Strsql = "SELECT TblDocPagos.IntTipoRecibo as Transaccion" & vbCrLf
            Strsql += ",TblTransacciones.StrDescripcion as NomTransaccion" & vbCrLf
            Strsql += ",TblDocPagos.IntRecibo as Documento" & vbCrLf
            Strsql += ",TblDocPagos.DatFecha as Fecha" & vbCrLf
            Strsql += ",TblDocPagos.DatFechaPago as FechaPago" & vbCrLf
            Strsql += ",TblDocPagos.StrObservaciones as Observaciones" & vbCrLf
            Strsql += ",TblDocPagos.StrBeneficiario as Beneficiario" & vbCrLf
            Strsql += ",TblDocPagos.IntPago as Pago" & vbCrLf
            Strsql += ",TblDocPagos.StrUsuarioGra as UsuarioGra" & vbCrLf
            Strsql += ",TblDocPagos.IntCaja as Caja " & vbCrLf
            Strsql += ",dbo.MontoEscrito(abs(TblDocPagos.IntPago),'" & Cl_VariablesGlobales.Usuario.Moneda & "')  as MontoEscrito" & vbCrLf

            Strsql += ",CASE TblDocPagos.IntEstado" & vbCrLf
            Strsql += "When 2 THEN 'ANULADO' " & vbCrLf
            Strsql += "else '" & StrMarcaAgua & "'" & vbCrLf
            Strsql += "End as MarcaAgua" & vbCrLf


            Strsql += ",TblTerceros.StrNombre as TerceroNombre" & vbCrLf
            Strsql += ",TblTerceros.StrIdTercero + '-' + cast(TblTerceros.IntDv as varchar) as Tercero" & vbCrLf
            Strsql += ",TblTerceros.StrCiudad as Ciudad" & vbCrLf
            Strsql += ",TblTerceros.StrDireccion as TerceroDireccion" & vbCrLf
            Strsql += ",TblTerceros.StrTelefono as TerceroTelefono" & vbCrLf
            Strsql += ",TblTerceros.StrCuenta as TerceroCuentaBanco" & vbCrLf
            Strsql += ",TblTerceros.IntTipoCuenta as TerceroTipoCuentaBanco" & vbCrLf
            Strsql += ",TblTerceros.StrEntidad as TerceroBanco" & vbCrLf

            Strsql += ",TblVinculados.IntIdVinculado as DependenciaCodigo" & vbCrLf
            Strsql += ",TblVinculados.StrNombre as DependenciaNombre" & vbCrLf
            Strsql += ",TblVinculados.StrDireccion as DependenciaDireccion" & vbCrLf
            Strsql += ",TblVinculados.StrTelefono as DependenciaTelefono" & vbCrLf
            Strsql += ",TblVinculados.StrEan as DependenciaEan" & vbCrLf
            Strsql += ",TblCiudadesVin.StrIdCiudad as DependenciaCiudad" & vbCrLf
            Strsql += ",TblCiudadesVin.StrDescripcion as DependenciaCiudadDes" & vbCrLf
            Strsql += ",TblVendedoresVin.StrIdVendedor as DependenciaVendedor" & vbCrLf
            Strsql += ",TblVendedoresVin.StrNombre as DependenciaVendedorNom" & vbCrLf


            Strsql += ",TblEntidades.StrIdEntidad as Entidad" & vbCrLf
            Strsql += ",TblEntidades.StrDescripcion as EntidadDes" & vbCrLf
            Strsql += ",TblCiudades.StrDescripcion as TerceroCiudadDes" & vbCrLf
            Strsql += ",TblEmpresas.StrEmpresa as EmpresaNombre" & vbCrLf
            Strsql += ",TblEmpresas.StrNit as EmpresaNit" & vbCrLf
            Strsql += ",TblEmpresas.Logo as Logo" & vbCrLf
            Strsql += ",TblEmpresas.StrDireccion as EmpresaDireccion" & vbCrLf
            Strsql += ",TblEmpresas.StrTelefono as EmpresaTelefono" & vbCrLf
            Strsql += ",TblTransacciones.StrDescripcion as TransaccionDes" & vbCrLf
            Strsql += ",TblDocPagos.strTercero as Tercero" & vbCrLf
            Strsql += ",T1.StrNombre as TerceroNombre" & vbCrLf
            Strsql += ",QryCarteraTercero.Valors as TerceroSaldoCartera" & vbCrLf
            Strsql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "' as Usuario" & vbCrLf
            Strsql += ",'" & Cl_VariablesGlobales.Usuario.Nombre & "' as UsuarioNom" & vbCrLf





            Strsql += "FROM TblDocPagos" & vbCrLf
            Strsql += "INNER JOIN TblTerceros ON TblDocPagos.StrTercero = TblTerceros.StrIdTercero " & vbCrLf
            Strsql += "LEFT JOIN QryCarteraTercero" & Cl_VariablesGlobales.Usuario.Usuario & " As QryCarteraTercero  ON TblTerceros.StrIdTercero = QryCarteraTercero.StrTercero" & vbCrLf
            Strsql += "INNER JOIN TblEmpresas ON TblDocPagos.IntEmpresa = TblEmpresas.IntIdEmpresa" & vbCrLf
            Strsql += "INNER JOIN TblTransacciones ON TblDocPagos.IntEmpresa = TblTransacciones.IntEmpresa And TblDocPagos.IntTipoRecibo = TblTransacciones.IntIdTransaccion" & vbCrLf
            Strsql += "INNER JOIN TblTerceros AS T1 ON TblDocPagos.StrTercero = T1.StrIdTercero " & vbCrLf
            Strsql += "INNER JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
            Strsql += "INNER JOIN TblVinculados ON TblDocPagos.IntVinculado = TblVinculados.IntIdVinculado and TblDocPagos.StrTercero = TblVinculados.StrTercero" & vbCrLf
            Strsql += "INNER JOIN TblCiudades AS TblCiudadesVin ON TblCiudadesVin.StrIdCiudad = TblVinculados.StrZona" & vbCrLf
            Strsql += "INNER JOIN TblVendedores AS TblVendedoresVin ON TblVendedoresVin.StrIdVendedor = TblVinculados.StrVendedor" & vbCrLf
            Strsql += "INNER JOIN TblEntidades ON TblTerceros.StrEntidad = TblEntidades.StrIdEntidad" & vbCrLf

            Strsql += "Where TblDocPagos.intEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And TblDocPagos.IntTipoRecibo = '" & PTransaccion & "'" & vbCrLf
            Strsql += "AND TblDocPagos.IntRecibo  = " & PDocumento & vbCrLf


            Return Strsql
        Catch ex As Exception
            Return ""
        End Try

    End Function
    ''' <summary>
    ''' DataSet de Pagos
    ''' </summary>
    ''' <param name="sql"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetDataSetPagosEncabezado(ByVal sql As String) As DataSet
        Dim cmd As New Cl_EjecutarSQL
        Return cmd.SelectSqlDataSet(sql, "Datos")
    End Function
    ''' <summary>
    ''' Sql Causación
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetSqlCausacion(ByVal Transaccion As String, ByVal Doc As Long, PFormato As Integer) As String
        Dim Strsql As String = ""
        Dim StrMarcaAgua As String
        StrMarcaAgua = Cl_FuncionesBD.GetFormatoCampoString(PFormato, "StrMarcaAgua")
        Try
            Strsql = "SELECT TblDocumentos.IntEmpresa as Empresa" & vbCrLf
            Strsql += ",TblDocumentos.IntTransaccion as Transaccion" & vbCrLf
            Strsql += ",TblDocumentos.IntDocumento as Documento" & vbCrLf
            Strsql += ",TblDocumentos.DatFecha as Fecha" & vbCrLf
            Strsql += ",TblDocumentos.DatVencimiento as Vence" & vbCrLf
            Strsql += ",TblDocumentos.IntDocRef as DocRef" & vbCrLf
            Strsql += ",TblDocumentos.IntSubTotal as SubTotal" & vbCrLf
            Strsql += ",TblDocumentos.IntIva as Iva" & vbCrLf
            Strsql += ",TblDocumentos.IntRetFte as RetFte" & vbCrLf
            Strsql += ",TblDocumentos.IntRetCree as RetCree" & vbCrLf
            Strsql += ",TblDocumentos.IntNeto as Neto" & vbCrLf
            Strsql += ",TblDocumentos.IntTotal as Total" & vbCrLf
            Strsql += ",TblDocumentos.StrObservaciones as Observaciones" & vbCrLf
            Strsql += ",TblDocumentos.StrUsuarioGra as UsuarioGra" & vbCrLf
            Strsql += ",CASE TblDocumentos.IntEstado" & vbCrLf
            Strsql += "When 2 THEN 'ANULADO' " & vbCrLf
            Strsql += "else '" & StrMarcaAgua & "'" & vbCrLf
            Strsql += "End as MarcaAgua" & vbCrLf


            If Cl_VariablesGlobales.ModoActual = 1 Then
                Strsql += ",TblDetalleDocumentosGastos.StrCuentaNIIF as Cuenta" & vbCrLf
            Else
                Strsql += ",TblDetalleDocumentosGastos.StrCuentaPCGA as Cuenta" & vbCrLf
            End If
            Strsql += ",TblDetalleDocumentosGastos.StrCuentaNIIF as CuentaNIIF" & vbCrLf
            Strsql += ",TblDetalleDocumentosGastos.StrCuentaPCGA as CuentaPCGA" & vbCrLf

            Strsql += ",TblDetalleDocumentosGastos.StrReferencia as DocRefDet" & vbCrLf
            Strsql += ",TblSucursales.StrIdSucursal as Sucursal" & vbCrLf
            Strsql += ",TblSucursales.StrDescripcion as SucursalDes" & vbCrLf
            Strsql += ",TblCCosto.StrIdCcosto as CCosto" & vbCrLf
            Strsql += ",TblCCosto.StrDescripcion as CCostoDes" & vbCrLf
            Strsql += ",TblSubCCosto.StrIdSubCcosto as SubCCosto" & vbCrLf
            Strsql += ",TblSubCCosto.StrDescripcion as SubCCostoDes" & vbCrLf
            Strsql += ",TblDetalleDocumentosGastos.StrDetalle as Detalle" & vbCrLf

            Strsql += ",(TblDetalleDocumentosGastos.IntValor) AS Valor" & vbCrLf
            Strsql += ",(TblDetalleDocumentosGastos.IntBase) AS Base" & vbCrLf
            Strsql += ",(CASE IntNaturaleza When 1 THEN (TblDetalleDocumentosGastos.IntValor)  ELSE 0 END) AS 'Debito'" & vbCrLf
            Strsql += ",(CASE IntNaturaleza When 2 THEN (TblDetalleDocumentosGastos.IntValor)  ELSE 0 END) AS 'Credito' " & vbCrLf
            Strsql += ",TblPlanContable.StrDescripcion as CuentaDes" & vbCrLf


            Strsql += ",TblTerceros.StrIdTercero as Tercero" & vbCrLf
            Strsql += ",TblTerceros.StrNombre as TerceroNombre" & vbCrLf
            Strsql += ",TblTerceros.StrDireccion as TerceroDireccion" & vbCrLf
            Strsql += ",TblTerceros.StrTelefono as TerceroTelefono" & vbCrLf
            Strsql += ",TblTerceros.StrEntidad as TerceroBanco" & vbCrLf
            Strsql += ",TblEntidades.StrDescripcion as EntidadDes" & vbCrLf
            Strsql += ",TblTerceros.StrCuenta as TerceroCuentaBanco" & vbCrLf

            Strsql += ",TblCiudades.StrIdCiudad as TerceroCiudadCod" & vbCrLf
            Strsql += ",TblCiudades.StrDescripcion as TerceroCiudadDes" & vbCrLf


            Strsql += ",TblTercerosDet.StrIdTercero as TerceroDet" & vbCrLf
            Strsql += ",TblTercerosDet.StrNombre as TerceroDetNombre" & vbCrLf

            Strsql += ",CASE TblTerceros.IntTipoCuenta" & vbCrLf
            Strsql += "When 2 THEN 'Ahorros' " & vbCrLf
            Strsql += "else 'Corriente'" & vbCrLf
            Strsql += "End as TipoCuentaBanco" & vbCrLf

            Strsql += ",TblEmpresas.StrEmpresa as EmpresaNombre" & vbCrLf
            Strsql += ",TblEmpresas.StrNit as EmpresaNit" & vbCrLf
            Strsql += ",TblEmpresas.StrDireccion as EmpresaDireccion" & vbCrLf
            Strsql += ",TblEmpresas.StrTelefono as EmpresaTelefono" & vbCrLf
            Strsql += ",TblTransacciones.StrDescripcion as TransaccionDes" & vbCrLf
            Strsql += ",TblClases.StrIdClase as Clase" & vbCrLf
            Strsql += ",TblClases.StrDescripcion as ClaseDes" & vbCrLf
            Strsql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "' as Usuario" & vbCrLf
            Strsql += ",'" & Cl_VariablesGlobales.Usuario.Nombre & "' as UsuarioNom" & vbCrLf

            Strsql += "FROM TblDetalleDocumentosGastos " & vbCrLf
            Strsql += "INNER JOIN TblEmpresas ON TblDetalleDocumentosGastos.IntEmpresa = TblEmpresas.IntIdEmpresa" & vbCrLf
            Strsql += "INNER JOIN TblTransacciones ON (TblDetalleDocumentosGastos.IntTransaccion = TblTransacciones.IntIdTransaccion and (TblDetalleDocumentosGastos.IntEmpresa = TblTransacciones.IntEmpresa))" & vbCrLf
            Strsql += "INNER JOIN TblDocumentos ON (TblDetalleDocumentosGastos.IntEmpresa = TblDocumentos.IntEmpresa and TblDetalleDocumentosGastos.IntTransaccion = TblDocumentos.IntTransaccion and TblDetalleDocumentosGastos.IntDocumento = TblDocumentos.IntDocumento )" & vbCrLf
            Strsql += "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero " & vbCrLf
            Strsql += "INNER JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad " & vbCrLf
            Strsql += "INNER JOIN TblTerceros as TblTercerosDet ON TblDetalleDocumentosGastos.StrTercero = TblTercerosDet.StrIdTercero " & vbCrLf
            If Cl_VariablesGlobales.ModoActual = 1 Then
                Strsql += "LEFT JOIN TblPlanContableNIIF as TblPlanContable ON TblDetalleDocumentosGastos.Intempresa = TblPlancontable.Intempresa and TblDetalleDocumentosGastos.StrCuentaNIIF = TblPlanContable.StrIdCuenta" & vbCrLf
            Else
                Strsql += "LEFT JOIN TblPlanContablePCGA as TblPlanContable ON TblDetalleDocumentosGastos.Intempresa = TblPlancontable.Intempresa and TblDetalleDocumentosGastos.StrCuentaPCGA = TblPlanContable.StrIdCuenta" & vbCrLf
            End If

            Strsql += "LEFT JOIN TblEntidades ON TblTerceros.StrEntidad = TblEntidades.StrIdEntidad" & vbCrLf
            Strsql += "LEFT JOIN TblClases ON TblDocumentos.StrClase = TblClases.StrIdClase " & vbCrLf
            Strsql += "LEFT JOIN TblSucursales ON TblDetalleDocumentosGastos.IntEmpresa = TblSucursales.IntEmpresa and  TblDetalleDocumentosGastos.StrSucursal = TblSucursales.StrIdSucursal" & vbCrLf
            Strsql += "LEFT JOIN TblCCosto ON TblDetalleDocumentosGastos.IntEmpresa = TblCCosto.IntEmpresa and TblDetalleDocumentosGastos.StrCCosto = TblCCosto.StrIdCCosto" & vbCrLf
            Strsql += "LEFT JOIN TblSubCCosto ON  TblDetalleDocumentosGastos.IntEmpresa = TblSubCCosto.IntEmpresa and TblDetalleDocumentosGastos.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" & vbCrLf
            Strsql += "Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And TblDocumentos.IntTransaccion = '" & Transaccion & "'" & vbCrLf
            Strsql += "And TblDocumentos.intDocumento >= " & Doc & vbCrLf
            Strsql += "And TblDocumentos.IntDocumento <= " & Doc & vbCrLf
            Return Strsql
        Catch ex As Exception
            Return ""
        End Try
    End Function
    Public Shared Function GetSqlComprobante(ByVal Comprobante As String, ByVal Doc As Long, PFormato As Integer) As String
        Dim Strsql As String = ""
        Dim StrMarcaAgua As String
        StrMarcaAgua = Cl_FuncionesBD.GetFormatoCampoString(PFormato, "StrMarcaAgua")
        Try
            Strsql = "SELECT TblConDocumentos.IntEmpresa as Empresa" & vbCrLf
            Strsql += ",TblConDocumentos.StrComprobante as Comprobante" & vbCrLf
            Strsql += ",TblConDocumentos.IntDocumento as Documento" & vbCrLf
            Strsql += ",TblConDocumentos.DatFecha as Fecha" & vbCrLf
            Strsql += ",CASE TblConDocumentos.IntEstado" & vbCrLf
            Strsql += "When 2 THEN 'ANULADO' " & vbCrLf
            Strsql += "else '" & StrMarcaAgua & "'" & vbCrLf
            Strsql += "End as MarcaAgua" & vbCrLf

            Strsql += ",TblConDetalleDocumentos.IntId as Id" & vbCrLf
            Strsql += ",TblConDetalleDocumentos.StrCuenta as Cuenta" & vbCrLf
            Strsql += ",TblConDetalleDocumentos.StrCuentaNIIF as CuentaNIIF" & vbCrLf
            Strsql += ",TblConDetalleDocumentos.StrCuentaPCGA as CuentaPCGA" & vbCrLf
            Strsql += ",TblConDetalleDocumentos.StrReferencia AS Referencia" & vbCrLf
            Strsql += ",TblConDetalleDocumentos.StrSucursal as Sucursal" & vbCrLf
            Strsql += ",TblConDetalleDocumentos.StrCCosto as CCosto" & vbCrLf
            Strsql += ",TblConDetalleDocumentos.StrSubCCosto as SubCCosto" & vbCrLf
            Strsql += ",TblConDetalleDocumentos.StrActivo AS Activo" & vbCrLf
            Strsql += ",TblConDetalleDocumentos.StrDetalle AS Detalle" & vbCrLf
            Strsql += ",TblConDetalleDocumentos.IntDebito AS Debito" & vbCrLf
            Strsql += ",TblConDetalleDocumentos.IntCredito AS Credito" & vbCrLf
            Strsql += ",TblConDetalleDocumentos.IntValor AS Valor" & vbCrLf
            Strsql += ",TblConDetalleDocumentos.IntBase AS Base" & vbCrLf
            'Strsql += ",(CASE IntNaturaleza When 1 THEN (TblDetalleDocumentosGastos.IntValor)  ELSE 0 END) AS 'Debito'" & vbCrLf
            'Strsql += ",(CASE IntNaturaleza When 2 THEN (TblDetalleDocumentosGastos.IntValor)  ELSE 0 END) AS 'Credito' " & vbCrLf

            Strsql += ",TblTerceros.StrIdTercero as Tercero" & vbCrLf
            Strsql += ",TblTerceros.StrNombre as TerceroNombre" & vbCrLf
            Strsql += ",TblSucursales.StrDescripcion as SucursalDes" & vbCrLf
            Strsql += ",TblCCosto.StrDescripcion as CCostoDes" & vbCrLf
            Strsql += ",TblSubCCosto.StrDescripcion as SubCCostoDes" & vbCrLf
            Strsql += ",TblCCosto.StrDescripcion as CCostoDes" & vbCrLf
            Strsql += ",TblConActivos.StrDescripcion as ActivoDes" & vbCrLf
            Strsql += ",TblPlanContable.StrDescripcion as CuentaDes" & vbCrLf


            Strsql += ",TblEmpresas.StrEmpresa as EmpresaNombre" & vbCrLf
            Strsql += ",TblEmpresas.StrNit as EmpresaNit" & vbCrLf
            Strsql += ",TblEmpresas.StrDireccion as EmpresaDireccion" & vbCrLf
            Strsql += ",TblEmpresas.StrTelefono as EmpresaTelefono" & vbCrLf
            Strsql += ",TblComprobantes.StrDescripcion as ComprobantesDes" & vbCrLf
            Strsql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "' as Usuario" & vbCrLf
            Strsql += ",'" & Cl_VariablesGlobales.Usuario.Nombre & "' as UsuarioNom" & vbCrLf
            If Cl_VariablesGlobales.ModoActual = 1 Then
                Strsql += "FROM QryConDetalleDocumentosNIIF as TblConDetalleDocumentos" & vbCrLf
            Else
                Strsql += "FROM QryConDetalleDocumentosPCGA as TblConDetalleDocumentos" & vbCrLf
                'Strsql += "LEFT JOIN TblPlanContablePCGA ON TblConDetalleDocumentos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf

            End If

            'Strsql += "FROM QryConDetalleDocumentos as TblConDetalleDocumentos" & vbCrLf
            Strsql += "INNER JOIN TblEmpresas ON TblConDetalleDocumentos.IntEmpresa = TblEmpresas.IntIdEmpresa" & vbCrLf
            Strsql += "INNER JOIN TblComprobantes ON TblConDetalleDocumentos.StrComprobante = TblComprobantes.StrIdComprobante and TblConDetalleDocumentos.IntEmpresa = TblComprobantes.IntEmpresa" & vbCrLf
            Strsql += "INNER JOIN TblConDocumentos ON TblConDetalleDocumentos.IntEmpresa = TblConDocumentos.IntEmpresa and TblConDetalleDocumentos.StrComprobante = TblConDocumentos.StrComprobante and TblConDetalleDocumentos.IntDocumento = TblConDocumentos.IntDocumento " & vbCrLf
            Strsql += "INNER JOIN TblTerceros ON TblConDetalleDocumentos.StrTercero = TblTerceros.StrIdTercero " & vbCrLf
            'Strsql += "LEFT JOIN TblPlanContable ON TblConDetalleDocumentos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
            Strsql += "LEFT JOIN " & Cl_VariablesGlobales.PlanContable & " AS TblPlanContable ON  TblConDetalleDocumentos.Intempresa = TblPlancontable.Intempresa  and TblConDetalleDocumentos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf

            Strsql += "LEFT JOIN TblSucursales ON TblConDetalleDocumentos.Intempresa = TblSucursales.Intempresa And TblConDetalleDocumentos.StrSucursal = TblSucursales.StrIdSucursal" & vbCrLf
            Strsql += "LEFT JOIN TblCCosto ON TblConDetalleDocumentos.Intempresa = TblCCosto.Intempresa and TblConDetalleDocumentos.StrCCosto = TblCCosto.StrIdCCosto" & vbCrLf
            Strsql += "LEFT JOIN TblSubCCosto ON TblConDetalleDocumentos.IntEmpresa = TblSubCCosto.IntEmpresa and TblConDetalleDocumentos.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" & vbCrLf
            Strsql += "LEFT JOIN TblConActivos ON TblConDetalleDocumentos.IntEmpresa = TblConActivos.IntEmpresa" & vbCrLf
            Strsql += "And TblConDetalleDocumentos.StrActivo = TblConActivos.StrIdActivo" & vbCrLf

            Strsql += "Where TblConDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And TblConDocumentos.StrComprobante = '" & Comprobante & "'" & vbCrLf
            Strsql += "And TblConDocumentos.intDocumento >= " & Doc & vbCrLf
            Strsql += "And TblConDocumentos.IntDocumento <= " & Doc & vbCrLf
            Return Strsql
        Catch ex As Exception
            Return ""
        End Try
    End Function
    Public Shared Function GetSqlPlanilla(ByVal PEmpleado As String, ByVal PTblEmpleado As HgiComboTabla, ByVal PTblSucursal As HgiComboTabla, ByVal PTblCCosto As HgiComboTabla, ByVal PTblSubCcosto As HgiComboTabla, ByVal PVacaciones1 As String, ByVal PFiltro1 As Boolean, ByVal PFiltro2 As Boolean, ByVal PFiltro3 As Boolean, ByVal CboCombo1A As HgiCombo) As String
        Dim Strsql As String = ""
        Dim StrCondicion As String
        Try





            StrCondicion = "Where QryLiquidacion.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrCondicion += "And QryLiquidacion.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrCondicion += "And QryLiquidacion.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Select Case CboCombo1A.Text
                Case "Nomina"
                    StrCondicion += " And QryLiquidacion.Intnomina = 1" & vbCrLf
                Case "Vacaciones"
                    StrCondicion += " And QryLiquidacion.Intnomina = 0" & vbCrLf
            End Select
            'StrCondicion += "And QryLiquidacion.IntValor <> 0" & vbCrLf
            'StrCondicion += "And (QryLiquidacion.IntValor <> 0 or  QryLiquidacion.IntHoras <> 0)" & vbCrLf
            If Len(PEmpleado) > 0 Then
                StrCondicion += "And QryLiquidacion.StrEmpleado = '" & PEmpleado & "'" & vbCrLf

            End If

            'Select Case PVacaciones
            '    Case "General"
            '        StrCondicion += "And TblEmpleados.IntVacaciones = 0" & vbCrLf
            '    Case "Vacaciones"
            '        StrCondicion += "And TblEmpleados.IntVacaciones = 1" & vbCrLf
            'End Select

            StrCondicion += "And (TblEmpleados.intEstado = 9" & vbCrLf
            If PFiltro1 Then
                StrCondicion += "or (TblEmpleados.IntVacaciones = 0" & vbCrLf
                StrCondicion += "And TblEmpleados.intEstado = 1)" & vbCrLf
            End If
            If PFiltro2 Then
                'StrCondicion += "or TblEmpleados.IntVacaciones = 1" & vbCrLf
                StrCondicion += "or (TblEmpleados.IntVacaciones = 1" & vbCrLf
                StrCondicion += "And TblEmpleados.intEstado = 1)" & vbCrLf
            End If


            If PFiltro3 Then
                StrCondicion += "or TblEmpleados.intEstado = 0" & vbCrLf
            End If
            StrCondicion += ")"

            StrCondicion += "And QryLiquidacion.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf


            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblEmpleado, "QryLiquidacion.StrEmpleado")
            'StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblSucursal, "QryLiquidacion.StrSucursal")
            'StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblCCosto, "QryLiquidacion.StrCCosto")
            'StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblSubCcosto, "QryLiquidacion.StrSubCCosto")

            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblSucursal, "TblEmpleados.StrSucursal")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblCCosto, "TblEmpleados.StrCCosto")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblSubCcosto, "TblEmpleados.StrSubCCosto")

            Strsql = "SELECT QryLiquidacion.IntEmpresa as Empresa" & vbCrLf
            Strsql += ",QryLiquidacion.intAno as Año" & vbCrLf
            Strsql += ",QryLiquidacion.intPeriodo as Periodo" & vbCrLf
            Strsql += ",QryLiquidacion.IntDocumento as Documento" & vbCrLf
            Strsql += ",QryLiquidacion.DatFecha as Fecha" & vbCrLf


            Strsql += ",QryLiquidacion.intHoras as Cantidad" & vbCrLf
            Strsql += ",QryLiquidacion.intHorasW as Horas" & vbCrLf
            Strsql += ",QryLiquidacion.IntValor AS Valor" & vbCrLf
            Strsql += ",QryLiquidacion.IntSaldo as Saldo" & vbCrLf
            Strsql += ",QryLiquidacion.StrObservaciones as Observacion" & vbCrLf

            Strsql += ",CASE TblConceptosNom.IntTipoConcepto WHEN 1 THEN (QryLiquidacion.IntValor) ELSE 0 END AS 'Dev'" & vbCrLf
            Strsql += ",CASE TblConceptosNom.IntTipoConcepto WHEN 2 THEN (QryLiquidacion.IntValor) ELSE 0 END AS 'Ded'" & vbCrLf



            Strsql += ",TblEmpresas.StrEmpresa as EmpresaNombre" & vbCrLf
            Strsql += ",TblEmpresas.StrNit + '-' + cast(TblEmpresas.StrDV as nvarchar) as EmpresaNit" & vbCrLf
            Strsql += ",TblEmpresas.StrDireccion as EmpresaDireccion" & vbCrLf
            Strsql += ",TblEmpresas.StrEAN as EAN" & vbCrLf
            Strsql += ",TblEmpresas.StrTelefono as EmpresaTelefono" & vbCrLf
            'Strsql += ",TblEmpresas.Logo as Logo" & vbCrLf
            Strsql += ",TblConceptosNom.StrIdConcepto as Concepto" & vbCrLf
            Strsql += ",TblConceptosNom.StrDescripcion as ConceptoDes" & vbCrLf
            Strsql += ",TblConceptosNom.IntTipoConcepto as TipoConcepto" & vbCrLf
            Strsql += ",TblConceptosNom.IntValor as ConceptoValor" & vbCrLf
            Strsql += ",TblConceptosNom.IntFormaLiquida as TipoLiquida" & vbCrLf
            Strsql += ",TblConceptosNom.StrUnidad as Unidad" & vbCrLf
            Strsql += ",TblEmpleados.StrIdEmpleado as Empleado" & vbCrLf
            Strsql += ",TblEmpleados.StrIdentificacion as EmpleadoIdentificacionAlt" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntContrato as EmpleadoContrato" & vbCrLf
            Strsql += ",TblEmpleados.StrNombre as EmpleadoNombre" & vbCrLf
            Strsql += ",TblEmpleados.StrDireccion as EmpleadoDir" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntSalarioActual as EmpleadoSalario" & vbCrLf
            Strsql += ",TblNetos.StrDocumento as EmpleadoCuenta" & vbCrLf
            Strsql += ",TblEntidades.StrIdEntidad as Entidad" & vbCrLf
            Strsql += ",TblEntidades.StrDescripcion as EntidadDes" & vbCrLf
            Strsql += ",TblCargos.StrIdCargo as Cargo" & vbCrLf
            Strsql += ",TblCargos.StrNombre as CargoDes" & vbCrLf
            Strsql += ",TblCCosto.StrIdCCosto as CCosto" & vbCrLf
            Strsql += ",TblCCosto.StrDescripcion as CCostoDes" & vbCrLf
            Strsql += ",TblCCostoEmpl.StrIdCCosto as CCostoEmpl" & vbCrLf
            Strsql += ",TblCCostoEmpl.StrDescripcion as CCostoDesEmpl" & vbCrLf
            Strsql += ",TblFondosP.StrIdFondo as FondoPension" & vbCrLf
            Strsql += ",TblFondosP.StrDescripcion as FondoPensionDes" & vbCrLf
            Strsql += ",TblFondosS.StrIdFondo as FondoSalud" & vbCrLf
            Strsql += ",TblFondosS.StrDescripcion as FondoSaludDes" & vbCrLf
            Strsql += ",TblCalendarioNom.StrTexto1 as PeriodoDescripcion" & vbCrLf
            Strsql += ",TblNetos.IntSalario as SalarioPeriodo" & vbCrLf
            Strsql += ",TblNetos.IntNomina as Nomina" & vbCrLf
            Strsql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "' as Usuario" & vbCrLf
            Strsql += ",'" & Cl_VariablesGlobales.Usuario.Nombre & "' as UsuarioNom" & vbCrLf
            Strsql += ",'" & Cl_VariablesGlobales.FechaInicial & "' as PeriodoFechaI" & vbCrLf
            Strsql += ",'" & Cl_VariablesGlobales.FechaFinal & "' as PeriodoFechaF" & vbCrLf


            Strsql += "FROM QryLiquidacion" & vbCrLf
            Strsql += "Left JOIN TblEmpresas ON QryLiquidacion.IntEmpresa = TblEmpresas.IntIdEmpresa" & vbCrLf
            Strsql += "INNER JOIN TblConceptosNom ON QryLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
            Strsql += "INNER JOIN TblEmpleados ON QryLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
            Strsql += "INNER JOIN TblEmpleadosContratos ON QryLiquidacion.StrEmpleado = TblEmpleadosContratos.StrEmpleado And QryLiquidacion.IntContrato = TblEmpleadosContratos.IntContrato" & vbCrLf
            Strsql += "INNER JOIN TblCCosto as TblCCostoEmpl ON  TblEmpleados.StrCCosto = tblCCostoEmpl.StrIdCCosto and TblCCostoEmpl.IntEmpresa = TblEmpleados.IntEmpresaE" & vbCrLf
            Strsql += "INNER JOIN TblCargos ON TblEmpleados.StrCargo = TblCargos.StrIdCargo" & vbCrLf
            'Strsql += "INNER JOIN TblNetos ON  TblNetos.StrEmpleado = tblEmpleados.StrIdEmpleado" & vbCrLf
            Strsql += "INNER JOIN TblNetos ON QryLiquidacion.StrEmpleado = TblNetos.StrEmpleado And QryLiquidacion.IntContrato = TblNetos.IntContrato And QryLiquidacion.IntNomina = TblNetos.IntNomina " & vbCrLf
            Strsql += "and  TblNetos.IntEmpresa = QryLiquidacion.intEmpresa" & vbCrLf
            Strsql += "and  TblNetos.IntAno = QryLiquidacion.intano" & vbCrLf
            Strsql += "and  TblNetos.IntPeriodo = QryLiquidacion.intPeriodo" & vbCrLf
            Strsql += "LEFT JOIN TblCalendarioNom ON QryLiquidacion.IntEmpresa = TblCalendarioNom.IntEmpresa And QryLiquidacion.IntAno = TblCalendarioNom.IntAno And QryLiquidacion.IntPeriodo = TblCalendarioNom.IntPeriodo" & vbCrLf

            Strsql += "Left JOIN TblCCosto ON QryLiquidacion.IntEmpresa = tblCCosto.IntEmpresa and  QryLiquidacion.StrCCosto = tblCCosto.StrIdCCosto" & vbCrLf
            Strsql += "Left JOIN TblEntidades ON  TblNetos.StrEntidadF = TblEntidades.StrIdEntidad" & vbCrLf
            Strsql += "LEFT JOIN TblFondos as TblFondosP ON TblEmpleados.StrFondoPensiones = TblFondosP.StrIdFondo" & vbCrLf
            Strsql += "LEFT JOIN TblFondos as TblFondosS ON TblEmpleados.StrFondoSalud = TblFondosS.StrIdFondo" & vbCrLf

            Strsql += StrCondicion
            Return Strsql



        Catch ex As Exception
            Return ""
        End Try
    End Function
    Public Shared Function GetSqlPlanillaRes(ByVal PTblEmpleado As HgiComboTabla, ByVal PTblSucursal As HgiComboTabla, ByVal PTblCCosto As HgiComboTabla, ByVal PTblSubCcosto As HgiComboTabla, ByVal PVacaciones1 As String, ByVal PValidaMail As Boolean, ByVal PFiltro1 As Boolean, ByVal PFiltro2 As Boolean, ByVal PFiltro3 As Boolean) As String
        Dim Strsql As String = ""
        Dim StrCondicion As String
        Try





            StrCondicion = "Where QryLiquidacion.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrCondicion += "And QryLiquidacion.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrCondicion += "And QryLiquidacion.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf


            'Select Case PVacaciones
            '    Case "General"
            '        StrCondicion += "And TblEmpleados.IntVacaciones = 0" & vbCrLf
            '    Case "Vacaciones"
            '        StrCondicion += "And TblEmpleados.IntVacaciones = 1" & vbCrLf
            'End Select

            StrCondicion += "And (TblEmpleados.intEstado = 9" & vbCrLf
            If PFiltro1 Then
                StrCondicion += "or (TblEmpleados.IntVacaciones = 0" & vbCrLf
                StrCondicion += "And TblEmpleados.intEstado = 1)" & vbCrLf
            End If
            If PFiltro2 Then
                'StrCondicion += "or TblEmpleados.IntVacaciones = 1" & vbCrLf
                StrCondicion += "or (TblEmpleados.IntVacaciones = 1" & vbCrLf
                StrCondicion += "And TblEmpleados.intEstado = 1)" & vbCrLf
            End If


            If PFiltro3 Then
                StrCondicion += "or TblEmpleados.intEstado = 0" & vbCrLf
            End If
            StrCondicion += ")"

            StrCondicion += "And QryLiquidacion.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf


            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblEmpleado, "QryLiquidacion.StrEmpleado")

            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblSucursal, "TblEmpleados.StrSucursal")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblCCosto, "TblEmpleados.StrCCosto")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblSubCcosto, "TblEmpleados.StrSubCCosto")
            If PValidaMail Then
                StrCondicion += "And (TblEmpleados.StrMail  not like '%@%'" & vbCrLf
                StrCondicion += "or TblEmpleados.StrMail  is null)" & vbCrLf

            End If

            Strsql = "SELECT "
            Strsql += "TblEmpleados.StrIdEmpleado as Empleado" & vbCrLf
            If PValidaMail Then
                Strsql += ",TblEmpleados.StrNombre as Nombre" & vbCrLf
                Strsql += ",TblEmpleados.StrMail as Mail" & vbCrLf

            End If


            Strsql += "FROM QryLiquidacion" & vbCrLf
            Strsql += "Left JOIN TblEmpresas ON QryLiquidacion.IntEmpresa = TblEmpresas.IntIdEmpresa" & vbCrLf
            Strsql += "INNER JOIN TblConceptosNom ON QryLiquidacion.StrConcepto = TblConceptosNom.StrIdConcepto" & vbCrLf
            Strsql += "INNER JOIN TblEmpleados ON QryLiquidacion.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
            Strsql += "INNER JOIN TblEmpleadosContratos ON QryLiquidacion.StrEmpleado = TblEmpleadosContratos.StrEmpleado And QryLiquidacion.IntContrato = TblEmpleadosContratos.IntContrato" & vbCrLf
            Strsql += "INNER JOIN TblCCosto as TblCCostoEmpl ON  TblEmpleados.StrCCosto = tblCCostoEmpl.StrIdCCosto" & vbCrLf
            Strsql += "INNER JOIN TblCargos ON TblEmpleados.StrCargo = TblCargos.StrIdCargo" & vbCrLf
            'Strsql += "INNER JOIN TblNetos ON  TblNetos.StrEmpleado = tblEmpleados.StrIdEmpleado" & vbCrLf
            Strsql += "INNER JOIN TblNetos ON QryLiquidacion.StrEmpleado = TblNetos.StrEmpleado And QryLiquidacion.IntContrato = TblNetos.IntContrato" & vbCrLf
            Strsql += "INNER JOIN TblCCosto ON QryLiquidacion.IntEmpresa = tblCCosto.IntEmpresa and  QryLiquidacion.StrCCosto = tblCCosto.StrIdCCosto" & vbCrLf
            Strsql += "and  TblNetos.IntAno = QryLiquidacion.intano" & vbCrLf
            Strsql += "and  TblNetos.IntPeriodo = QryLiquidacion.intPeriodo" & vbCrLf
            Strsql += "INNER JOIN TblEntidades ON  TblNetos.StrEntidadF = TblEntidades.StrIdEntidad" & vbCrLf

            Strsql += StrCondicion
            Strsql += "Group by TblEmpleados.StrIdEmpleado" & vbCrLf
            If PValidaMail Then
                Strsql += ",TblEmpleados.StrNombre " & vbCrLf
                Strsql += ",TblEmpleados.StrMail " & vbCrLf

            End If
            Return Strsql



        Catch ex As Exception
            Return ""
        End Try
    End Function


    Public Shared Function GetSqlCesantias1(ByVal PEmpleado As String, ByVal PTblEmpleado As HgiComboTabla, ByVal PTblSucursal As HgiComboTabla, ByVal PTblCCosto As HgiComboTabla, ByVal PTblSubCcosto As HgiComboTabla) As String
        Dim Strsql As String = ""
        Dim StrCondicion As String
        Try
            StrCondicion = "Where TblCesantiasAno.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrCondicion += "And TblCesantiasAno.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            If Len(PEmpleado) > 0 Then
                StrCondicion += "And TblCesantiasAno.StrEmpleado = '" & PEmpleado & "'" & vbCrLf

            End If




            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblEmpleado, "TblCesantiasAno.StrEmpleado")

            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblSucursal, "TblEmpleados.StrSucursal")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblCCosto, "TblEmpleados.StrCCosto")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblSubCcosto, "TblEmpleados.StrSubCCosto")

            Strsql = "SELECT TblCesantiasAno.intEmpresa as Empresa" & vbCrLf
            Strsql += ",TblCesantiasAno.intAno as Año" & vbCrLf
            Strsql += ",TblCesantiasAno.IntDocumento as Documento" & vbCrLf
            Strsql += ",TblCesantiasAno.IntDiasLab as DiasLab" & vbCrLf
            Strsql += ",TblCesantiasAno.IntDiasPag as DiasPag" & vbCrLf
            Strsql += ",TblCesantiasAno.IntSalario as Salario" & vbCrLf
            Strsql += ",TblCesantiasAno.IntValor as Valor" & vbCrLf
            Strsql += ",TblCesantiasAno.IntIntereses as Intereses" & vbCrLf
            Strsql += ",TblCesantiasAno.IntPago as Pago" & vbCrLf


            Strsql += ",TblEmpresas.StrEmpresa as EmpresaNombre" & vbCrLf
            Strsql += ",TblEmpresas.StrNit + '-' + cast(TblEmpresas.StrDV as nvarchar) as EmpresaNit" & vbCrLf
            Strsql += ",TblEmpresas.StrDireccion as EmpresaDireccion" & vbCrLf
            Strsql += ",TblEmpresas.StrEAN as EAN" & vbCrLf
            Strsql += ",TblEmpresas.StrTelefono as EmpresaTelefono" & vbCrLf
            'Strsql += ",TblEmpresas.Logo as Logo" & vbCrLf
            Strsql += ",TblEmpleados.StrIdEmpleado as Empleado" & vbCrLf
            Strsql += ",TblEmpleados.StrIdentificacion as EmpleadoIdentificacionAlt" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntContrato as EmpleadoContrato" & vbCrLf
            Strsql += ",TblEmpleados.StrNombre as EmpleadoNombre" & vbCrLf
            Strsql += ",TblEmpleados.StrDireccion as EmpleadoDir" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntSalarioActual as EmpleadoSalario" & vbCrLf
            Strsql += ",TblEmpleados.StrNombre as Nombre" & vbCrLf
            Strsql += ",TblEmpleados.StrMail as Mail" & vbCrLf

            Strsql += ",TblCargos.StrIdCargo as Cargo" & vbCrLf
            Strsql += ",TblCargos.StrNombre as CargoDes" & vbCrLf
            Strsql += ",TblCCostoEmpl.StrIdCCosto as CCostoEmpl" & vbCrLf
            Strsql += ",TblCCostoEmpl.StrDescripcion as CCostoDesEmpl" & vbCrLf
            Strsql += ",TblFondosC.StrIdFondo as FondoCesantias" & vbCrLf
            Strsql += ",TblFondosC.StrDescripcion as FondoCesantiasDes" & vbCrLf
            'Strsql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "' as Usuario" & vbCrLf
            'Strsql += ",'" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrNombre") & "' as UsuarioNom" & vbCrLf
            'Strsql += ",'" & Cl_VariablesGlobales.FechaInicial & "' as PeriodoFechaI" & vbCrLf
            'Strsql += ",'" & Cl_VariablesGlobales.FechaFinal & "' as PeriodoFechaF" & vbCrLf


            Strsql += "FROM TblCesantiasAno" & vbCrLf
            Strsql += "Left JOIN TblEmpresas ON TblCesantiasAno.IntEmpresa = TblEmpresas.IntIdEmpresa" & vbCrLf
            Strsql += "INNER JOIN TblEmpleados ON TblCesantiasAno.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
            Strsql += "INNER JOIN TblEmpleadosContratos ON TblCesantiasAno.StrEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato" & vbCrLf
            Strsql += "INNER JOIN TblCCosto as TblCCostoEmpl ON  TblEmpleados.StrCCosto = tblCCostoEmpl.StrIdCCosto" & vbCrLf
            Strsql += "INNER JOIN TblCargos ON TblEmpleados.StrCargo = TblCargos.StrIdCargo" & vbCrLf
            Strsql += "LEFT JOIN TblFondos as TblFondosC ON TblEmpleados.StrFondoCesantias = TblFondosC.StrIdFondo" & vbCrLf


            Strsql += StrCondicion
            Return Strsql



        Catch ex As Exception
            Return ""
        End Try
    End Function
    Public Shared Function GetSqlCesantiasAnt(ByVal PEmpleado As String, ByVal PTblEmpleado As HgiComboTabla, PFecha As Date) As String
        Dim Strsql As String = ""
        Dim StrCondicion As String
        Try
            StrCondicion = "Where TblCesantiasAnt.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrCondicion += "And TblCesantiasAnt.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            If Len(PEmpleado) > 0 Then
                StrCondicion += "And TblCesantiasAnt.StrEmpleado = '" & PEmpleado & "'" & vbCrLf

            End If

            If Len(PFecha) > 0 Then
                StrCondicion += "And TblCesantiasAnt.DatFecha = '" & PFecha & "'" & vbCrLf

            End If




            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblEmpleado, "TblCesantiasAnt.StrEmpleado")

            'StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblSucursal, "TblEmpleados.StrSucursal")
            'StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblCCosto, "TblEmpleados.StrCCosto")
            'StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblSubCcosto, "TblEmpleados.StrSubCCosto")

            Strsql = "SELECT TblCesantiasAnt.intEmpresa as Empresa" & vbCrLf
            Strsql += ",TblCesantiasAnt.intAno as Año" & vbCrLf
            Strsql += ",TblCesantiasAnt.DatFecha as Fecha" & vbCrLf
            Strsql += ",TblCesantiasAnt.IntDias as Dias" & vbCrLf
            'Strsql += ",TblCesantiasAnt.IntSalario as Salario" & vbCrLf
            Strsql += ",TblCesantiasAnt.IntValor as Valor" & vbCrLf
            Strsql += ",TblCesantiasAnt.IntIntereses as Intereses" & vbCrLf
            'Strsql += ",TblCesantiasAnt.IntPago as Pago" & vbCrLf


            Strsql += ",TblEmpresas.StrEmpresa as EmpresaNombre" & vbCrLf
            Strsql += ",TblEmpresas.StrNit + '-' + cast(TblEmpresas.StrDV as nvarchar) as EmpresaNit" & vbCrLf
            Strsql += ",TblEmpresas.StrDireccion as EmpresaDireccion" & vbCrLf
            Strsql += ",TblEmpresas.StrEAN as EAN" & vbCrLf
            Strsql += ",TblEmpresas.StrTelefono as EmpresaTelefono" & vbCrLf
            'Strsql += ",TblEmpresas.Logo as Logo" & vbCrLf
            Strsql += ",TblEmpleados.StrIdEmpleado as Empleado" & vbCrLf
            Strsql += ",TblEmpleados.StrIdentificacion as EmpleadoIdentificacionAlt" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntContrato as EmpleadoContrato" & vbCrLf
            Strsql += ",TblEmpleados.StrNombre as EmpleadoNombre" & vbCrLf
            Strsql += ",TblEmpleados.StrDireccion as EmpleadoDir" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntSalarioActual as EmpleadoSalario" & vbCrLf
            Strsql += ",TblEmpleados.StrNombre as Nombre" & vbCrLf
            Strsql += ",TblEmpleados.StrMail as Mail" & vbCrLf

            Strsql += ",TblCargos.StrIdCargo as Cargo" & vbCrLf
            Strsql += ",TblCargos.StrNombre as CargoDes" & vbCrLf
            Strsql += ",TblCCostoEmpl.StrIdCCosto as CCostoEmpl" & vbCrLf
            Strsql += ",TblCCostoEmpl.StrDescripcion as CCostoDesEmpl" & vbCrLf
            Strsql += ",TblFondosC.StrIdFondo as FondoCesantias" & vbCrLf
            Strsql += ",TblFondosC.StrDescripcion as FondoCesantiasDes" & vbCrLf
            'Strsql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "' as Usuario" & vbCrLf
            'Strsql += ",'" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrNombre") & "' as UsuarioNom" & vbCrLf
            'Strsql += ",'" & Cl_VariablesGlobales.FechaInicial & "' as PeriodoFechaI" & vbCrLf
            'Strsql += ",'" & Cl_VariablesGlobales.FechaFinal & "' as PeriodoFechaF" & vbCrLf


            Strsql += "FROM TblCesantiasAnt" & vbCrLf
            Strsql += "Left JOIN TblEmpresas ON TblCesantiasAnt.IntEmpresa = TblEmpresas.IntIdEmpresa" & vbCrLf
            Strsql += "INNER JOIN TblEmpleados ON TblCesantiasAnt.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
            Strsql += "INNER JOIN TblEmpleadosContratos ON TblCesantiasAnt.StrEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato" & vbCrLf
            Strsql += "INNER JOIN TblCCosto as TblCCostoEmpl ON  TblEmpleados.StrCCosto = tblCCostoEmpl.StrIdCCosto" & vbCrLf
            Strsql += "INNER JOIN TblCargos ON TblEmpleados.StrCargo = TblCargos.StrIdCargo" & vbCrLf
            Strsql += "LEFT JOIN TblFondos as TblFondosC ON TblEmpleados.StrFondoCesantias = TblFondosC.StrIdFondo" & vbCrLf


            Strsql += StrCondicion
            Return Strsql



        Catch ex As Exception
            Return ""
        End Try
    End Function
    Public Shared Function GetSqlPrima(ByVal PEmpleado As String, ByVal PTblEmpleado As HgiComboTabla, ByVal PTblSucursal As HgiComboTabla, ByVal PTblCCosto As HgiComboTabla, ByVal PTblSubCcosto As HgiComboTabla) As String
        Dim Strsql As String = ""
        Dim StrCondicion As String
        Dim IntSemestre As Integer = 1

        Try
            If Cl_VariablesGlobales.MesActual > 6 Then
                IntSemestre = 2

            End If
            StrCondicion = "Where TblPrimasem.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf


            StrCondicion += "And TblPrimasem.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrCondicion += "And TblPrimasem.IntSemestre = " & IntSemestre & vbCrLf

            If Len(PEmpleado) > 0 Then
                StrCondicion += "And TblPrimasem.StrEmpleado = '" & PEmpleado & "'" & vbCrLf

            End If




            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblEmpleado, "TblPrimasem.StrEmpleado")

            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblSucursal, "TblEmpleados.StrSucursal")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblCCosto, "TblEmpleados.StrCCosto")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblSubCcosto, "TblEmpleados.StrSubCCosto")

            Strsql = "SELECT TblPrimasem.intEmpresa as Empresa" & vbCrLf
            Strsql += ",TblPrimasem.intAno as Año" & vbCrLf
            Strsql += ",TblPrimasem.IntSemestre as Semestre" & vbCrLf
            Strsql += ",cast(TblPrimasem.IntDias as numeric(17,5)) as Dias" & vbCrLf
            Strsql += ",TblPrimasem.IntSalario as Salario" & vbCrLf
            Strsql += ",TblPrimasem.IntValor as Valor" & vbCrLf


            Strsql += ",TblEmpresas.StrEmpresa as EmpresaNombre" & vbCrLf
            Strsql += ",TblEmpresas.StrNit + '-' + cast(TblEmpresas.StrDV as nvarchar) as EmpresaNit" & vbCrLf
            Strsql += ",TblEmpresas.StrDireccion as EmpresaDireccion" & vbCrLf
            Strsql += ",TblEmpresas.StrEAN as EAN" & vbCrLf
            Strsql += ",TblEmpresas.StrTelefono as EmpresaTelefono" & vbCrLf
            'Strsql += ",TblEmpresas.Logo as Logo" & vbCrLf
            Strsql += ",TblEmpleados.StrIdEmpleado as Empleado" & vbCrLf
            Strsql += ",TblEmpleados.StrIdentificacion as EmpleadoIdentificacionAlt" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntContrato as EmpleadoContrato" & vbCrLf
            Strsql += ",TblEmpleados.StrNombre as EmpleadoNombre" & vbCrLf
            Strsql += ",TblEmpleados.StrDireccion as EmpleadoDir" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntSalarioActual as EmpleadoSalario" & vbCrLf
            Strsql += ",TblEmpleados.StrNombre as Nombre" & vbCrLf
            Strsql += ",TblEmpleados.StrMail as Mail" & vbCrLf

            Strsql += ",TblCargos.StrIdCargo as Cargo" & vbCrLf
            Strsql += ",TblCargos.StrNombre as CargoDes" & vbCrLf
            Strsql += ",TblCCostoEmpl.StrIdCCosto as CCostoEmpl" & vbCrLf
            Strsql += ",TblCCostoEmpl.StrDescripcion as CCostoDesEmpl" & vbCrLf

            'Strsql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "' as Usuario" & vbCrLf
            'Strsql += ",'" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrNombre") & "' as UsuarioNom" & vbCrLf
            'Strsql += ",'" & Cl_VariablesGlobales.FechaInicial & "' as PeriodoFechaI" & vbCrLf
            'Strsql += ",'" & Cl_VariablesGlobales.FechaFinal & "' as PeriodoFechaF" & vbCrLf


            Strsql += "FROM TblPrimasem" & vbCrLf
            Strsql += "Left JOIN TblEmpresas ON TblPrimasem.IntEmpresa = TblEmpresas.IntIdEmpresa" & vbCrLf
            Strsql += "INNER JOIN TblEmpleados ON TblPrimasem.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
            Strsql += "INNER JOIN TblEmpleadosContratos ON TblPrimasem.StrEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato" & vbCrLf
            Strsql += "INNER JOIN TblCCosto as TblCCostoEmpl ON  TblEmpleados.StrCCosto = tblCCostoEmpl.StrIdCCosto" & vbCrLf
            Strsql += "INNER JOIN TblCargos ON TblEmpleados.StrCargo = TblCargos.StrIdCargo" & vbCrLf



            Strsql += StrCondicion
            Return Strsql



        Catch ex As Exception
            Return ""
        End Try
    End Function
    Public Shared Function GetSqlLiquidacionDef(ByVal PTblEmpleado As HgiComboTabla, ByVal PTblSucursal As HgiComboTabla, ByVal PTblCCosto As HgiComboTabla, ByVal PTblSubCcosto As HgiComboTabla, Optional ByVal PMasiva As Boolean = False) As String
        Dim Strsql As String = ""
        Dim StrCondicion As String
        Try
            StrCondicion = "Where TblEmpresas.IntIdEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblEmpleado, "TblEmpleados.StrIdEmpleado")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblSucursal, "TblEmpleados.StrSucursal")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblCCosto, "TblEmpleados.StrCCosto")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblSubCcosto, "TblEmpleados.StrSubCCosto")

            Strsql = "Select TblEmpleados.StrIdEmpleado As Empleado" & vbCrLf
            Strsql += ",TblEmpleados.StrIdentificacion As Identificacion" & vbCrLf
            Strsql += ",TblEmpleados.StrNombre As EmpleadoNombre" & vbCrLf
            Strsql += ",TblEmpleados.StrMail As Mail" & vbCrLf
            Strsql += ",TblEmpleados.StrCuentaBancaria As NumCuenta" & vbCrLf
            Strsql += ",TblEmpleados.StrDireccion As Direccion" & vbCrLf
            Strsql += ",TblEmpleados.StrTelefono1 As Telefono" & vbCrLf
            Strsql += ",TblEmpleados.StrCelular As Celular" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntSalarioActual As SalarioActual" & vbCrLf
            Strsql += ", Case When Tblempleados.IntPagaTransporte = 1 Then  (Select        IntSubTransporte   FROM    TblAnos  WHERE  IntIdAno = year(TblEmpleadosContratos.DatFecRetiro)) Else 0 End As AuxilioTrasporte" & vbCrLf
            Strsql += ",TblEmpleadosContratos.DatFecIngreso As FechaIngreso" & vbCrLf
            Strsql += ",TblEmpleadosContratos.DatFecRetiro As FechaRetiro" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntDiasLaborados As DiasLaborados" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntLiqCesantias As LiqCesantias" & vbCrLf
            Strsql += ",TblEmpleadosContratos.StrLiqCesantias As StrCesantias" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntLiqIntCesantias As LiqIntCesantias" & vbCrLf
            Strsql += ",TblEmpleadosContratos.StrLiqIntCesantias As StrIntCesantias" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntLiqCesantiasAnt As LiqCesantiasAnt" & vbCrLf
            Strsql += ",TblEmpleadosContratos.StrLiqCesantiasAnt As StrCesantiasAnt" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntLiqIntCesantiasAnt As LiqIntCesantiasAnt" & vbCrLf
            Strsql += ",TblEmpleadosContratos.StrLiqIntCesantiasAnt As StrIntCesantiasAnt" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntLiqVacaciones As LiqVacaciones" & vbCrLf
            Strsql += ",TblEmpleadosContratos.StrLiqVacaciones As StrVacaciones" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntLiqPrima As LiqPrima" & vbCrLf
            Strsql += ",TblEmpleadosContratos.StrLiqPrima As StrPrima" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntLiqSalariosXPagar As LiqSalariosXPagar" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntLiqIndemnizacion As LiqIndemnizacion" & vbCrLf
            Strsql += ",TblEmpleadosContratos.StrLiqIndemnizacion As StrIndemnizacion" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntLiqOtrosPagos As LiqOtrosPagos" & vbCrLf
            Strsql += ",TblEmpleadosContratos.StrOtrosPagos As StrOtrosPagos" & vbCrLf
            Strsql += ",TblEmpleadosContratos.DatInicioAno As FecIniLabUltimaAño" & vbCrLf
            Strsql += ",TblCargos.StrIdCargo As CodCargo" & vbCrLf
            Strsql += ",TblCargos.StrNombre As NomCargo" & vbCrLf

            Strsql += ",TblEmpleadosContratos.IntLiqCesantias + TblEmpleadosContratos.IntLiqIntCesantias + TblEmpleadosContratos.IntLiqCesantiasAnt + TblEmpleadosContratos.IntLiqIntCesantiasAnt  + TblEmpleadosContratos.IntLiqVacaciones  + TblEmpleadosContratos.IntLiqPrima + TblEmpleadosContratos.IntLiqSalariosXPagar  + TblEmpleadosContratos.IntLiqIndemnizacion  + TblEmpleadosContratos.IntLiqOtrosPagos As TotalPagos" & vbCrLf

            Strsql += ",TblEmpleadosContratos.IntLiqDeducciones As LiqDeducciones" & vbCrLf
            Strsql += ",TblEmpleadosContratos.StrDeducciones As StrDeducciones" & vbCrLf
            Strsql += ",TblEmpleadosContratos.StrMotivoRetiro As MotivoRetiro" & vbCrLf
            Strsql += ",TblCCosto.StrIdCCosto As CCosto" & vbCrLf
            Strsql += ",TblCCosto.StrDescripcion As CCostoDes" & vbCrLf

            Strsql += ",TblEmpresas.StrEmpresa As EmpresaNombre" & vbCrLf
            Strsql += ",TblEmpresas.StrNit + '-' + cast(TblEmpresas.StrDV as nvarchar) as EmpresaNit" & vbCrLf
            Strsql += ",TblEmpresas.StrDireccion as EmpresaDireccion" & vbCrLf
            Strsql += ",TblEmpresas.StrEAN as EAN" & vbCrLf
            Strsql += ",TblEmpresas.StrTelefono as EmpresaTelefono" & vbCrLf
            Strsql += ",TblEntidades.StrIdEntidad as CodBanco" & vbCrLf
            Strsql += ",TblEntidades.StrDescripcion as DesBanco" & vbCrLf

            Strsql += "FROM TblEmpresas,TblEmpleados" & vbCrLf
            Strsql += "INNER JOIN TblEmpleadosContratos ON TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado And tblempleados.IntContratoActual =TblEmpleadosContratos.IntContrato" & vbCrLf
            Strsql += "INNER JOIN TblCCosto ON  TblEmpleados.StrCCosto = tblCCosto.StrIdCCosto" & vbCrLf
            Strsql += "INNER JOIN TblCargos ON  TblCargos.StrIdCargo = TblEmpleadosContratos.StrCargo" & vbCrLf
            Strsql += "INNER JOIN TblEntidades  ON  TblEntidades.StrIdEntidad = TblEmpleados.StrEntidadF" & vbCrLf
            Strsql += StrCondicion
            If PMasiva Then
                Strsql += "AND TblEmpleados.StrIdEmpleado in (Select strempleado FROM TMPLiquidacionEmpleados)"
            End If


            Return Strsql


        Catch ex As Exception
            Return ""
        End Try
    End Function
    Public Shared Function GetSqlRecaudos(ByVal PReg As Integer) As String
        Dim Strsql As String = ""
        Dim StrCondicion As String
        Try
            StrCondicion = "Where TblDetalleMovCaja1.IdDetReg=" & PReg & vbCrLf
            Strsql = "SELECT TblDetalleMovCaja1.IdDetReg as DetReg" & vbCrLf
            Strsql += ",TblDetalleMovCaja.IntIdRegCaja as IdRegCaja" & vbCrLf
            Strsql += ",StrIdUsuario as Usuario" & vbCrLf
            Strsql += ",DatFecha as Fecha" & vbCrLf
            Strsql += ",IntDocumento as Documento" & vbCrLf
            Strsql += ",IntTipo as Tipo" & vbCrLf
            Strsql += ",TblDetalleMovCaja1.IntFormaPago as FormaPagoCod" & vbCrLf
            Strsql += ",TblDetalleMovCaja1.IntDenominacion as DenominacionCod" & vbCrLf
            Strsql += ",TblDetalleMovCaja1.IntCant as Cantidad" & vbCrLf
            Strsql += ",TblDetalleMovCaja1.IntValorUni as ValorUnitario" & vbCrLf
            Strsql += ",TblDetalleMovCaja1.IntValor as Valor" & vbCrLf
            Strsql += ",StrObs as Observaciones" & vbCrLf
            Strsql += ",TblFormasdePago.StrDescripcion as FormaPagoDes" & vbCrLf
            Strsql += "FROM TblDetalleMovCaja1" & vbCrLf
            Strsql += "Inner Join TblDetalleMovCaja On TblDetalleMovCaja1.IdDetReg = TblDetalleMovCaja.IdDetReg" & vbCrLf
            Strsql += "Left Join TblFormasdePago On TblDetalleMovCaja1.IntFormaPago = TblFormasdePago.IntIdFormapago" & vbCrLf

            Strsql += StrCondicion
            Return Strsql

        Catch ex As Exception
            Return ""
        End Try
    End Function
    Public Shared Function XGetSqlRecaudos(ByVal PReg As Integer) As String
        Dim Strsql As String = ""
        Dim StrCondicion As String
        Try
            StrCondicion = "Where IdDetReg=" & PReg & vbCrLf
            Strsql = "SELECT IdDetReg as DetReg" & vbCrLf
            Strsql += ",IntIdRegCaja as IdRegCaja" & vbCrLf
            Strsql += ",StrIdUsuario as Usuario" & vbCrLf
            Strsql += ",DatFecha as Fecha" & vbCrLf
            Strsql += ",IntDocumento as Documento" & vbCrLf
            Strsql += ",IntTipo as Tipo" & vbCrLf
            Strsql += ",IntValor as Valor" & vbCrLf
            Strsql += ",StrObs as Observaciones" & vbCrLf
            Strsql += "FROM TblDetalleMovCaja" & vbCrLf
            Strsql += StrCondicion
            Return Strsql

        Catch ex As Exception
            Return ""
        End Try
    End Function


    Public Shared Function GetSqlCaso(ByVal PCaso As String) As String
        Dim Strsql As String = ""
        Dim StrCondicion As String
        Try

            If PCaso = "" Then
                PCaso = 0

            End If



            StrCondicion = "Where TblEventos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrCondicion += "And TblEventos.IntIdEvento = " & CLng(PCaso) & vbCrLf

            Strsql = "SELECT TblEventos.IntIdEvento as Caso" & vbCrLf
            Strsql += ",TblEventos.DatFecha as Fecha" & vbCrLf
            Strsql += ",TblEventos.StrTercero as Tercero" & vbCrLf
            Strsql += ",TblEventos.StrSolicito as Solicito" & vbCrLf
            Strsql += ",TblEventos.StrDescripcion as Descripcion" & vbCrLf
            Strsql += ",TblEventos.StrSolucion as Solucion" & vbCrLf
            Strsql += ",TblEventos.DatFechaUltAct as UltActualizacion" & vbCrLf
            Strsql += ",TblEventos.DatFechaCerro as FechaCerro" & vbCrLf
            Strsql += ",TblEventos.StrUsuarioCerro as UsuarioCerro" & vbCrLf
            Strsql += ",TblEventosUsuarios.StrNombre as NombreUsuarioCerro" & vbCrLf
            Strsql += ",TblEventos.StrRecibio as Recibio" & vbCrLf
            Strsql += ",TblEventos.IntEstado as EstadoEvento" & vbCrLf
            Strsql += ",TblEstadoDes.StrDescripcion AS EstadoEventoDes" & vbCrLf
            Strsql += ",TblEventos.StrTipoEvento as TipoEvento" & vbCrLf
            Strsql += ",TblTiposEvento.StrDescripcion AS TipoEventoDes" & vbCrLf
            Strsql += ",TblEmpresas.StrEmpresa as EmpresaNombre" & vbCrLf
            Strsql += ",TblEmpresas.StrNit + '-' + cast(TblEmpresas.StrDV as nvarchar) as EmpresaNit" & vbCrLf
            Strsql += ",TblEmpresas.StrDireccion as EmpresaDireccion" & vbCrLf
            Strsql += ",TblEmpresas.StrEAN as EAN" & vbCrLf
            Strsql += ",TblEmpresas.StrTelefono as EmpresaTelefono" & vbCrLf
            Strsql += ",TblEmpresas.Logo as Logo" & vbCrLf
            Strsql += ",TblTerceros.StrNombre as TerceroNombre" & vbCrLf
            Strsql += ",TblTerceros.StrNombreComercial as TerceroNombreComercial" & vbCrLf
            Strsql += ",TblTerceros.StrDireccion as TerceroDireccion" & vbCrLf
            Strsql += ",TblTerceros.StrTelefono as TerceroTelefono" & vbCrLf
            Strsql += ",TblTerceros.StrFax as TerceroFax" & vbCrLf
            Strsql += ",TblTerceros.StrTipoId as TipoDocumento" & vbCrLf
            Strsql += ",TblTerceros.StrMail as TerceroMail" & vbCrLf
            Strsql += ",TblCiudades.StrDescripcion as TerceroCiudadDes" & vbCrLf
            Strsql += ",TblReferencias.StrIdReferencia as Referencia" & vbCrLf
            Strsql += ",TblReferencias.StrDescripcion as ReferenciaDes" & vbCrLf
            Strsql += ",TblTiposEvento.StrIdTipo as TiposCaso" & vbCrLf
            Strsql += ",TblTiposEvento.StrDescripcion as TiposCasoDes" & vbCrLf
            Strsql += ",pp.StrIdTipo as TiposAct" & vbCrLf
            Strsql += ",pp.StrDescripcion as TiposActDes" & vbCrLf
            Strsql += ",TblActividades.StrIdActividad as DetalleActividad" & vbCrLf
            Strsql += ",TblActividades.StrDescripcion as DetalleActividadDes" & vbCrLf
            Strsql += ",TblDetalleEventos.StrAtendio as DetalleAtendio" & vbCrLf
            Strsql += ",TblUsuarios.StrNombre as NombreUsuarioAtendio" & vbCrLf
            Strsql += ",TblDetalleEventos.StrDetalle as DetalleDetalle" & vbCrLf
            Strsql += ",TblDetalleEventos.DatFecha as FechaInicioAct" & vbCrLf
            Strsql += ",TblDetalleEventos.DatFechaF as FechaFinalAct" & vbCrLf
            Strsql += ", TblEstado.IntIdEstado AS Estado" & vbCrLf
            Strsql += ",TblEstado.StrDescripcion AS EstadoDes" & vbCrLf
            Strsql += ",TblCausas.StrIdCausa AS Causa" & vbCrLf
            Strsql += ",TblCausas.StrDescripcion AS CausaDes" & vbCrLf
            Strsql += ",TblDiagnosticos.StrIdDiagnostico AS Diagnosticos" & vbCrLf
            Strsql += ",TblDiagnosticos.StrDescripcion AS DiagnosticoDes" & vbCrLf
            Strsql += ",TblNivelEvento.IntIdNivel AS Nivel" & vbCrLf
            Strsql += ", TblNivelEvento.StrDescripcion AS NivelDes" & vbCrLf



            'Strsql += "FROM TblEventos" & vbCrLf
            Strsql += "FROM TblDetalleEventos" & vbCrLf
            Strsql += "Left JOIN TblEventos ON TblDetalleEventos.IntEmpresa = TblEventos.IntEmpresa And TblDetalleEventos.IntEvento = TblEventos.IntIdEvento" & vbCrLf
            Strsql += " INNER JOIN TblEstado as TblEstadoDes ON TblEventos.IntEstado = TblEstadoDes.IntIdEstado" & vbCrLf
            Strsql += "Left JOIN TblActividades ON TblDetalleEventos.StrActividad = TblActividades.StrIdActividad" & vbCrLf
            Strsql += "Left JOIN TblEmpresas ON TblEventos.IntEmpresa = TblEmpresas.IntIdEmpresa" & vbCrLf
            Strsql += "Left JOIN TblTerceros ON TblEventos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
            Strsql += "INNER JOIN TblCiudades on TblTerceros.StrCiudad= TblCiudades.StrIdCiudad	" & vbCrLf
            Strsql += "Left JOIN TblReferencias ON TblEventos.StrReferencia = TblReferencias.StrIdReferencia" & vbCrLf
            Strsql += "Left JOIN TblTiposEvento ON TblEventos.StrTipoEventoI = TblTiposEvento.StrIdTipo" & vbCrLf
            Strsql += "Left JOIN TblTiposEvento as pp ON TblDetalleEventos.StrTipoEvento = pp.StrIdTipo" & vbCrLf
            Strsql += " INNER JOIN TblEstado ON TblDetalleEventos.IntEstadoEvento = TblEstado.IntIdEstado" & vbCrLf
            Strsql += "INNER JOIN  TblCausas ON TblEventos.StrCausa = TblCausas.StrIdCausa " & vbCrLf
            Strsql += "INNER JOIN TblDiagnosticos ON TblEventos.StrDiagnostico = TblDiagnosticos.StrIdDiagnostico" & vbCrLf
            Strsql += "INNER JOIN  TblNivelEvento ON TblDetalleEventos.IntNivel = TblNivelEvento.IntIdNivel" & vbCrLf
            Strsql += "Left JOIN  TblUsuarios ON TblDetalleEventos.StrAtendio = TblUsuarios.StrIdUsuario" & vbCrLf
            Strsql += "Left JOIN  TblUsuarios as TblEventosUsuarios  ON TblEventos.StrUsuarioCerro = TblEventosUsuarios.StrIdUsuario" & vbCrLf

            Strsql += StrCondicion & vbCrLf
            Return Strsql



        Catch ex As Exception
            Return ""
        End Try
    End Function
    Public Shared Function GetSqlVotos(ByVal PFecha As Date, ByVal PAsistente As HgiComboTabla, ByVal PVotacion As HgiComboTabla, PPorLocal As Boolean) As String
        Dim Strsql As String = ""
        Dim StrCondicion As String
        Try





            StrCondicion = "Where TblEmpresas.IntIdEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrCondicion += "And TblAsambleas.DatIdFecha = '" & PFecha & "'" & vbCrLf
            'StrCondicion += "And TblAsambleasDetalle.StrAsistente = '" & PAsistente.TxtClave.Text & "'" & vbCrLf
            StrCondicion += Cl_FuncionesBD.GetCondCombo(PAsistente, "TblAsambleasDetalle.StrAsistente")
            StrCondicion += Cl_FuncionesBD.GetCondCombo(PVotacion, "tblvotaciones.IntIdVotacion")




            Strsql = "SELECT TblAsambleas.DatIdFecha as Fecha" & vbCrLf
            Strsql += ",TblAsambleas.StrDescripcion as AsambleaDescripcion" & vbCrLf
            Strsql += ",tblvotaciones.IntIdVotacion as VotacionNro" & vbCrLf
            Strsql += ",tblvotaciones.StrVotacion as VotacionDes" & vbCrLf
            Strsql += ",sum(TblAsambleasDetalle.IntVotos) as Votos" & vbCrLf
            'Strsql += ",TblAsambleasDetalle.StrLocal as Local" & vbCrLf

            Strsql += ",TblEmpresas.StrEmpresa as EmpresaNombre" & vbCrLf
            'Strsql += ",TblEmpresas.StrNit + '-' + cast(TblEmpresas.StrDV as nvarchar) as EmpresaNit" & vbCrLf
            'Strsql += ",TblEmpresas.StrDireccion as EmpresaDireccion" & vbCrLf
            'Strsql += ",TblEmpresas.StrEAN as EAN" & vbCrLf
            'Strsql += ",TblEmpresas.StrTelefono as EmpresaTelefono" & vbCrLf
            'Strsql += ",TblEmpresas.Logo as EmpresaLogo" & vbCrLf
            Strsql += ",TblTerceros.StridTercero as AsistenteId" & vbCrLf
            Strsql += ",TblTerceros.StrNombre as AsistenteNombre" & vbCrLf

            If PPorLocal Then

                Strsql += ",TblLocales.StrIdLocal as InmuebleCodigo" & vbCrLf
                Strsql += ",TblLocales.StrDescripcion as InmuebleDesc" & vbCrLf
                Strsql += ",TblLocales.IntTipoLocal as InmuebleTipo" & vbCrLf

                Strsql += ",TblLocales.IntCoef1 as InmuebleCoef1" & vbCrLf
                Strsql += ",TblLocales.IntCoef2 as InmuebleCoef2" & vbCrLf
                Strsql += ",TblLocales.IntCoef3 as InmuebleCoef3" & vbCrLf
                Strsql += ",TblLocales.IntCoef4 as InmuebleCoef4" & vbCrLf
                Strsql += ",TblLocales.IntCoef5 as InmuebleCoef5" & vbCrLf
            End If
            'Strsql += "FROM TblVotaciones,TblEmpresas,TblAsambleasDetalle" & vbCrLf
            Strsql += "FROM TblEmpresas,TblAsambleasDetalle" & vbCrLf
            Strsql += "Left JOIN TblAsambleas ON TblAsambleasDetalle.DatFecha = TblAsambleas.DatIdFecha" & vbCrLf
            Strsql += "INNER JOIN TblVotaciones ON TblAsambleas.DatIdFecha = TblVotaciones.DatFecha" & vbCrLf
            Strsql += "Left JOIN TblTerceros ON TblAsambleasDetalle.StrAsistente = TblTerceros.StrIdTercero" & vbCrLf
            If PPorLocal Then
                Strsql += "Left JOIN TblLocales ON TblAsambleasDetalle.StrLocal = TblLocales.StrIdLocal" & vbCrLf
            End If
            Strsql += StrCondicion & vbCrLf
            Strsql += "Group by TblAsambleas.DatIdFecha" & vbCrLf
            Strsql += ",TblAsambleas.StrDescripcion" & vbCrLf
            Strsql += ",TblEmpresas.StrEmpresa" & vbCrLf
            Strsql += ",TblEmpresas.Logo" & vbCrLf
            Strsql += ",TblTerceros.StrIdTercero" & vbCrLf
            Strsql += ",TblTerceros.StrNombre" & vbCrLf
            Strsql += ",Tblvotaciones.IntIdVotacion" & vbCrLf
            Strsql += ",Tblvotaciones.StrVotacion" & vbCrLf
            If PPorLocal Then
                Strsql += ",TblLocales.StrIdLocal" & vbCrLf
                Strsql += ",TblLocales.StrDescripcion" & vbCrLf
                Strsql += ",TblLocales.IntTipoLocal" & vbCrLf
                Strsql += ",TblLocales.IntCoef1" & vbCrLf
                Strsql += ",TblLocales.IntCoef2" & vbCrLf
                Strsql += ",TblLocales.IntCoef3" & vbCrLf
                Strsql += ",TblLocales.IntCoef4" & vbCrLf
                Strsql += ",TblLocales.IntCoef5" & vbCrLf

            End If
            Return Strsql
        Catch ex As Exception
            Return ""
        End Try
    End Function
    ''' <summary>
    ''' DataSet de Causación
    ''' </summary>
    ''' <param name="sql"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetDataCausacion(ByVal sql As String) As DataSet
        Dim cmd As New Cl_EjecutarSQL
        Return cmd.SelectSqlDataSet(sql, "Datos")
    End Function
    Public Shared Function GetDataComprobante(ByVal sql As String) As DataSet
        Dim cmd As New Cl_EjecutarSQL
        Return cmd.SelectSqlDataSet(sql, "Datos")
    End Function
    'Public Shared Function GetDataPlanilla(ByVal sql As String) As DataSet
    'Dim cmd As New Cl_EjecutarSQL
    '   Return cmd.SelectSqlDataSet(sql, "Datos")
    'End Function
    Public Shared Function GetDataReporte(ByVal sql As String) As DataSet
        Dim cmd As New Cl_EjecutarSQL
        Return cmd.SelectSqlDataSet(sql, "Datos")
    End Function

    Public Shared Function GetSqlListachequeo(ByVal PTransaccion As String, ByVal PDocumento As Long) As String
        Dim StrSql As String = ""
        StrSql += "SELECT" & vbCrLf


        StrSql += "StrNotas as Notas" & vbCrLf
        StrSql += ",TblDetalleListaChequeo.StrDescripcion As OtrasCaracteristica " & vbCrLf
        StrSql += ",StrReferencia As Referencia" & vbCrLf
        StrSql += ",StrReferencia1 As Referencia1" & vbCrLf
        StrSql += ",TblLineas.StrDescripcion as LineaDes" & vbCrLf
        StrSql += ",TblLineas.StrIdLinea as linea" & vbCrLf
        StrSql += ",TblDetalleListaChequeo.IntItem AS 'CaracteristicaXLinea'" & vbCrLf
        StrSql += ",TblDetalleListaChequeo.IntBodegaDes as BodegaDes" & vbCrLf
        StrSql += ",TblDetalleListaChequeo.StrTransportador as Transportador" & vbCrLf
        StrSql += ",TblDetalleListaChequeo.StrContacto as Contacto" & vbCrLf
        StrSql += ",TblDetalleListaChequeo.StrNGuia as NumGuia" & vbCrLf
        StrSql += ",TblDetalleListaChequeo.DatFecha as FechaEnvio" & vbCrLf
        StrSql += ",TblProdParametro1.StrIdPParametro1 as ProParametro1 " & vbCrLf
        StrSql += ",TblProdParametro1.StrDescripcion As ProParametro1Des " & vbCrLf
        StrSql += ",Case When TblDetalleListaChequeo.IntItem Is NULL  Then '' ELSE(SELECT TblListaChequeo.StrDescripcion" & vbCrLf
        StrSql += "FROM  TblListaChequeo " & vbCrLf
        StrSql += "inner join tbllineas on TblListaChequeo.StrLinea=tbllineas.StrIdLinea  inner join tblproductos on tblproductos.StrLinea=tbllineas.StrIdLinea" & vbCrLf
        StrSql += "WHERE (tblproductos.StrIdProducto = TblDetalleListaChequeo.StrProducto and TblListaChequeo.IntIdItem = TblDetalleListaChequeo.IntItem) )  END AS 'CaracteristicaXLineaDes'" & vbCrLf
        StrSql += ",TblDetalleListaChequeo.StrCaracteristica1 As Caracteristica1" & vbCrLf
        StrSql += ",CASE WHEN TblDetalleListaChequeo.StrCaracteristica1 IS NULL  THEN '' ELSE (SELECT TblCaracteristicas.StrDescripcion" & vbCrLf
        StrSql += "FROM TblCaracteristicas" & vbCrLf
        StrSql += "inner join tblproductos on tblproductos.StrLinea=TblCaracteristicas.StrLinea " & vbCrLf
        StrSql += "WHERE (TblCaracteristicas.IntItem = TblDetalleListaChequeo.IntItem) AND (TblCaracteristicas.IntCaracteristica = 1 ) "
        StrSql += "AND (TblCaracteristicas.StrIdCaracteristica = TblDetalleListaChequeo.StrCaracteristica1) AND (TblProductos.StrIdProducto=TblDetalleListaChequeo.StrProducto)) END AS 'CaracteristicaDes1'" & vbCrLf
        StrSql += ",TblDetalleListaChequeo.StrCaracteristica2 As Caracteristica2 " & vbCrLf
        StrSql += ",CASE WHEN TblDetalleListaChequeo.StrCaracteristica2 IS NULL  THEN '' ELSE (SELECT TblCaracteristicas.StrDescripcion" & vbCrLf
        StrSql += "FROM TblCaracteristicas " & vbCrLf
        StrSql += "inner join tblproductos on tblproductos.StrLinea=TblCaracteristicas.StrLinea " & vbCrLf
        StrSql += "WHERE (TblCaracteristicas.IntItem = TblDetalleListaChequeo.IntItem) AND (TblCaracteristicas.IntCaracteristica = 2) "
        StrSql += "AND (TblCaracteristicas.StrIdCaracteristica = TblDetalleListaChequeo.StrCaracteristica2) AND (TblProductos.StrIdProducto=TblDetalleListaChequeo.StrProducto))  END AS 'CaracteristicaDes2' " & vbCrLf
        StrSql += ",TblDetalleListaChequeo.StrCaracteristica3 As Caracteristica3 " & vbCrLf
        StrSql += ",CASE WHEN TblDetalleListaChequeo.StrCaracteristica3 IS NULL  THEN '' ELSE(SELECT TblCaracteristicas.StrDescripcion" & vbCrLf
        StrSql += "FROM  TblCaracteristicas " & vbCrLf
        StrSql += "inner join tblproductos on tblproductos.StrLinea=TblCaracteristicas.StrLinea " & vbCrLf
        StrSql += "WHERE (TblCaracteristicas.IntItem = TblDetalleListaChequeo.IntItem) AND (TblCaracteristicas.IntCaracteristica = 3) "
        StrSql += "AND (TblCaracteristicas.StrIdCaracteristica = TblDetalleListaChequeo.StrCaracteristica3) AND (TblProductos.StrIdProducto=TblDetalleListaChequeo.StrProducto))  END AS 'CaracteristicaDes3'" & vbCrLf
        StrSql += ",TblDetalleListaChequeo.StrCaracteristica4 As Caracteristica4" & vbCrLf
        StrSql += ",CASE WHEN TblDetalleListaChequeo.StrCaracteristica4 IS NULL  THEN '' ELSE(SELECT TblCaracteristicas.StrDescripcion" & vbCrLf
        StrSql += "FROM TblCaracteristicas" & vbCrLf
        StrSql += "inner join tblproductos on tblproductos.StrLinea=TblCaracteristicas.StrLinea " & vbCrLf
        StrSql += "WHERE (TblCaracteristicas.IntItem = TblDetalleListaChequeo.IntItem) AND (TblCaracteristicas.IntCaracteristica = 4) "
        StrSql += "AND (TblCaracteristicas.StrIdCaracteristica = TblDetalleListaChequeo.StrCaracteristica4) AND (TblProductos.StrIdProducto=TblDetalleListaChequeo.StrProducto))  END AS 'CaracteristicaDes4'" & vbCrLf
        StrSql += ",TblDetalleListaChequeo.StrCaracteristica5 As Caracteristica5" & vbCrLf
        StrSql += ",CASE WHEN TblDetalleListaChequeo.StrCaracteristica5 IS NULL  THEN '' ELSE(SELECT TblCaracteristicas.StrDescripcion" & vbCrLf
        StrSql += "FROM  TblCaracteristicas " & vbCrLf
        StrSql += "inner join tblproductos on tblproductos.StrLinea=TblCaracteristicas.StrLinea " & vbCrLf
        StrSql += "WHERE (TblCaracteristicas.IntItem = TblDetalleListaChequeo.IntItem) AND (TblCaracteristicas.IntCaracteristica = 5) "
        StrSql += "AND (TblCaracteristicas.StrIdCaracteristica = TblDetalleListaChequeo.StrCaracteristica5) AND (TblProductos.StrIdProducto=TblDetalleListaChequeo.StrProducto))  END AS 'CaracteristicaDes5'" & vbCrLf

        StrSql += "FROM TblDetalleListaChequeo" & vbCrLf
        StrSql += "LEFT JOIN TblProductos on TblProductos.StrIdProducto=TblDetalleListaChequeo.StrProducto" & vbCrLf
        StrSql += "LEFT JOIN TblLineas on TblLineas.StrIdLinea=TblProductos.StrLinea" & vbCrLf
        StrSql += "LEFT JOIN TblProdParametro1 ON TblProdParametro1.StrIdPParametro1 = TblDetalleListaChequeo.StrPParametro1" & vbCrLf
        StrSql += "WHERE TblDetalleListaChequeo.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrSql += "And TblDetalleListaChequeo.IntTransaccion = '" & PTransaccion & "'" & vbCrLf
        StrSql += "AND TblDetalleListaChequeo.IntDocumento  = " & PDocumento & vbCrLf


        Return StrSql
    End Function

    ''' <summary>
    ''' DataSet Detalle documentos
    ''' </summary>
    ''' <param name="sql"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function GetDataSetDetalleDoc(ByVal sql As String) As DataSet
        Dim cmd As New Cl_EjecutarSQL
        Return cmd.SelectSqlDataSet(sql, "DetalleDoc")
    End Function

    Public Shared Function GetDataSetDetalleDocEnsamble(ByVal sql As String) As DataSet
        Dim cmd As New Cl_EjecutarSQL
        Return cmd.SelectSqlDataSet(sql, "DetalleDoc")
    End Function
    Public Shared Function GetSqlDetallePago(ByVal PTransaccion As String, ByVal PDocumento As Long) As String
        Dim StrSql As String = ""
        StrSql += "SELECT *" & vbCrLf
        StrSql += "FROM  TblDetallePagos " & vbCrLf
        StrSql += "WHERE IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrSql += "AND IntTipoRecibo = '" & PTransaccion & "'" & vbCrLf
        StrSql += "AND IntRecibo  = " & PDocumento & vbCrLf
        Return StrSql
    End Function

    Public Shared Function GetDataSetDetallePago(ByVal sql As String) As DataSet
        Dim cmd As New Cl_EjecutarSQL
        Return cmd.SelectSqlDataSet(sql, "DetallePago")
    End Function
    Public Shared Function GetSqlCertificadoLab(ByVal StrEmpleado As String) As String
        Dim Strsql As String = ""
        Dim StrCondicion As String = ""
        Try


            StrCondicion += "Where TblEmpresas.IntIdEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrCondicion += StrEmpleado

            Strsql = "Select TblEmpresas.StrEmpresa as EmpresaNombre" & vbCrLf
            Strsql += ",TblEmpresas.StrNit + '-' + cast(TblEmpresas.StrDV as nvarchar) as EmpresaNit" & vbCrLf
            Strsql += ",TblEmpresas.StrDireccion as EmpresaDireccion" & vbCrLf
            Strsql += ",TblEmpresas.StrEAN as EAN" & vbCrLf
            Strsql += ",TblEmpresas.StrTelefono as EmpresaTelefono" & vbCrLf
            Strsql += ",TblEmpresas.Logo as Logo" & vbCrLf
            Strsql += ",TblEmpleados.StrIdEmpleado as Empleado" & vbCrLf
            Strsql += ",TblEmpleados.StrIdentificacion as EmpleadoIdentificacionAlt" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntContrato as EmpleadoContrato" & vbCrLf
            Strsql += ",TblEmpleados.StrNombre as EmpleadoNombre" & vbCrLf
            Strsql += ",TblEmpleados.StrDireccion as EmpleadoDir" & vbCrLf
            Strsql += ",TblEmpleados.StrMail as Mail" & vbCrLf

            Strsql += ",TblEmpleadosContratos.IntSalarioActual as SalarioActual" & vbCrLf
            Strsql += ",dbo.MontoEscrito(TblEmpleadosContratos.IntSalarioActual,'" & Cl_VariablesGlobales.Usuario.Moneda & "')  as SalarioActualEscrito"
            Strsql += ",TblEmpleadosContratos.DatFecIngreso as FechaIngreso" & vbCrLf
            Strsql += ",TblEmpleadosContratos.DatFecRetiro as FechaRetiro" & vbCrLf
            Strsql += ",TblEmpleadosContratos.DatVenceContrato as VenciminetoContrato" & vbCrLf

            Strsql += ",TblCargos.StrIdCargo as Cargo" & vbCrLf
            Strsql += ",TblCargos.StrNombre as CargoDes" & vbCrLf

            Strsql += ",TblTipoContrato.IntIdTipoContrato as TipoContrato" & vbCrLf
            Strsql += ",TblTipoContrato.StrDescripcionTipoContrato as DescripcionTipoContrato" & vbCrLf

            Strsql += ",TblCiudades.StrDescripcion as CiudadDocDes" & vbCrLf
            Strsql += ",'" & Cl_VariablesGlobales.Usuario.Nombre & "' as NomUsuario" & vbCrLf

            Strsql += "FROM TblEmpleados" & vbCrLf
            Strsql += "Left JOIN TblEmpresas ON TblEmpleados.IntEmpresaE = TblEmpresas.IntIdEmpresa" & vbCrLf
            Strsql += "INNER JOIN TblEmpleadosContratos ON TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato" & vbCrLf
            Strsql += "INNER JOIN TblTipoContrato ON TblTipoContrato.IntIdTipoContrato = TblEmpleadosContratos.IntTipoContrato" & vbCrLf
            Strsql += "INNER JOIN TblCargos ON TblEmpleados.StrCargo = TblCargos.StrIdCargo" & vbCrLf
            Strsql += "INNER JOIN TblCiudades on TblEmpleados.StrCiudadDoc= TblCiudades.StrIdCiudad	" & vbCrLf

            Strsql += StrCondicion & vbCrLf
            Return Strsql



        Catch ex As Exception
            Return ""
        End Try
    End Function
    Public Shared Function GetSqlSaldosContables(ByVal PTblEmpleado As HgiComboTabla, ByVal PTblSucursal As HgiComboTabla, ByVal PTblCCosto As HgiComboTabla, ByVal PTblSubCcosto As HgiComboTabla, ByVal PTblCuenta As HgiComboTabla) As String
        Dim Strsql As String = ""
        Dim StrCondicion As String
        Try

            StrCondicion = "Where TblConSaldos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrCondicion += "And TblConSaldos.IntAno =" & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrCondicion += "And TblConSaldos.IntPeriodo =" & Cl_VariablesGlobales.MesActual & vbCrLf

            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblSucursal, "TblEmpleados.StrSucursal") & vbCrLf
            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblCCosto, "TblEmpleados.StrCCosto") & vbCrLf
            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblSubCcosto, "TblEmpleados.StrSubCCosto") & vbCrLf
            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblEmpleado, "TblEmpleados.StrIdEmpleado") & vbCrLf
            StrCondicion += Cl_FuncionesBD.GetCondCombo(PTblCuenta, "TblPlanContable.strIdCuenta") & vbCrLf

            Strsql = "SELECT TblEmpresas.StrEmpresa as EmpresaNombre" & vbCrLf
            Strsql += ",TblEmpresas.StrNit + '-' + cast(TblEmpresas.StrDV as nvarchar) as EmpresaNit" & vbCrLf
            Strsql += ",TblEmpresas.StrDireccion as EmpresaDireccion" & vbCrLf
            Strsql += ",TblEmpresas.StrEAN as EAN" & vbCrLf
            Strsql += ",TblEmpresas.StrTelefono as EmpresaTelefono" & vbCrLf

            Strsql += ",TblEmpleados.StrIdEmpleado as Empleado" & vbCrLf
            Strsql += ",TblEmpleados.StrIdentificacion as EmpleadoIdentificacionAlt" & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntContrato as EmpleadoContrato" & vbCrLf
            Strsql += ",TblEmpleados.StrNombre as Nombre" & vbCrLf
            Strsql += ",TblEmpleados.StrDireccion as EmpleadoDir" & vbCrLf
            Strsql += ",TblEmpleados.StrMail as Mail" & vbCrLf
            Strsql += ",TblCargos.StrIdCargo as Cargo" & vbCrLf
            Strsql += ",TblCargos.StrNombre as CargoDes" & vbCrLf
            Strsql += ",TblSucursales.StrIdSucursal as Sucursal" & vbCrLf
            Strsql += ",TblSucursales.StrDescripcion as SucursalDes" & vbCrLf
            Strsql += ",TblCCosto.StrIdCcosto as CCosto" & vbCrLf
            Strsql += ",TblCCosto.StrDescripcion as CCostoDes" & vbCrLf
            Strsql += ",TblSubCCosto.StrIdSubCcosto as SubCCosto" & vbCrLf
            Strsql += ",TblSubCCosto.StrDescripcion as SubCCostoDes" & vbCrLf
            Strsql += ",Abs(Sum(TblConSaldos.IntSaldo)) AS Valor" & vbCrLf
            Strsql += ",TblPlanContable.strIdCuenta as Cuenta" & vbCrLf
            Strsql += ",TblPlanContable.strDescripcion as NomCuenta" & vbCrLf

            If Cl_VariablesGlobales.ModoActual = 1 Then
                Strsql += "From QryConsaldosNIIF as TblConsaldos" & vbCrLf
                Strsql += "LEFT JOIN QryConsaldosNIIF as TblPlanContable ON Tblconsaldos.Intempresa = TblPlancontable.Intempresa and TblConsaldos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
            Else
                Strsql += "From QryConsaldosPCGA as TblConsaldos" & vbCrLf
                Strsql += "LEFT JOIN TblPlanContablePCGA as TblPlanContable ON Tblconsaldos.Intempresa = TblPlancontable.Intempresa and TblConsaldos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
            End If
            Strsql += "LEFT JOIN TblEmpleados ON TblConsaldos.StrTercero = TblEmpleados.StrIdEmpleado" & vbCrLf
            Strsql += "Left JOIN TblEmpresas ON TblConsaldos.IntEmpresa = TblEmpresas.IntIdEmpresa" & vbCrLf
            Strsql += "INNER JOIN TblEmpleadosContratos ON TblEmpleados.StrIdEmpleado = TblEmpleadosContratos.StrEmpleado And TblEmpleados.IntContratoActual = TblEmpleadosContratos.IntContrato" & vbCrLf
            Strsql += "INNER JOIN TblCargos ON TblEmpleados.StrCargo = TblCargos.StrIdCargo" & vbCrLf
            Strsql += "LEFT JOIN TblSucursales ON TblEmpleados.IntEmpresaE = TblSucursales.IntEmpresa and TblEmpleados.StrSucursal = TblSucursales.StrIdSucursal" & vbCrLf
            Strsql += "INNER JOIN TblCCosto  ON TblEmpleados.IntEmpresaE = tblCCosto.INtEmpresa and  TblEmpleados.StrCCosto = tblCCosto.StrIdCCosto" & vbCrLf
            Strsql += "LEFT JOIN TblSubCCosto ON TblEmpleados.IntEmpresaE = TblSubCCosto.IntEmpresa and TblEmpleados.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" & vbCrLf
            Strsql += StrCondicion

            Strsql += "Group by TblEmpresas.StrEmpresa" & vbCrLf
            Strsql += ",TblEmpresas.StrNit" & vbCrLf
            Strsql += ",TblEmpresas.StrDV" & vbCrLf
            Strsql += ",TblEmpresas.StrDireccion " & vbCrLf
            Strsql += ",TblEmpresas.StrEAN " & vbCrLf
            Strsql += ",TblEmpresas.StrTelefono " & vbCrLf
            Strsql += ",TblEmpleados.StrIdEmpleado " & vbCrLf
            Strsql += ",TblEmpleados.StrIdentificacion " & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntContrato " & vbCrLf
            Strsql += ",TblEmpleados.StrNombre " & vbCrLf
            Strsql += ",TblEmpleados.StrDireccion " & vbCrLf
            Strsql += ",TblEmpleadosContratos.IntSalarioActual " & vbCrLf
            Strsql += ",TblCargos.StrIdCargo " & vbCrLf
            Strsql += ",TblCargos.StrNombre " & vbCrLf
            Strsql += ",TblSucursales.StrIdSucursal " & vbCrLf
            Strsql += ",TblSucursales.StrDescripcion " & vbCrLf
            Strsql += ",TblCCosto.StrIdCcosto " & vbCrLf
            Strsql += ",TblCCosto.StrDescripcion " & vbCrLf
            Strsql += ",TblSubCCosto.StrIdSubCcosto " & vbCrLf
            Strsql += ",TblSubCCosto.StrDescripcion " & vbCrLf
            Strsql += ",TblPlanContable.strIdCuenta" & vbCrLf
            Strsql += ",TblPlanContable.strDescripcion" & vbCrLf
            Strsql += ",TblEmpleados.StrMail" & vbCrLf

            Return Strsql



        Catch ex As Exception
            Return ""
        End Try
    End Function

    Public Shared Function GetSqlVen_Contratos(ByVal PTercero As String)
        Dim Strsql As String = ""
        Dim StrCondicion As String = ""
        Try


            StrCondicion += "Where TblTerceros.StrIdTercero = '" & PTercero & "'" & vbCrLf
            StrCondicion += "And year(TblReferenciasTercero.DatFechaF) =" & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrCondicion += "And Month (TblReferenciasTercero.DatFechaF) =" & 12 & vbCrLf
            StrCondicion += "And TblReferenciasTercero.StrReferencia <" & 5 & vbCrLf
            StrCondicion += "And TblReferenciasTercero.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf

            Strsql = "Select TblTerceros.StrIdTercero as TerceroCodigo" & vbCrLf
            Strsql += ",TblTerceros.StrNombre as TerceroNombre" & vbCrLf
            Strsql += ",TblReferenciasTercero.StrReferencia as ReferenciaCodigo" & vbCrLf
            Strsql += ",TblReferencias.StrDescripcion as ReferenciaNombre" & vbCrLf
            Strsql += ",TblReferenciasTercero.DatFechaI as FechaIni" & vbCrLf
            Strsql += ",TblReferenciasTercero.DatFechaF as FechaFin" & vbCrLf
            Strsql += ",TblReferenciasTercero.IntRenovacion as Renovacion" & vbCrLf

            Strsql += "FROM TblTerceros" & vbCrLf
            Strsql += "INNER JOIN  TblReferenciasTercero ON TblTerceros.StrIdTercero = TblReferenciasTercero.StrTercero" & vbCrLf
            Strsql += "INNER JOIN     TblReferencias on TblReferenciasTercero.StrReferencia = TblReferencias.StrIdReferencia" & vbCrLf


            Strsql += StrCondicion & vbCrLf
            Return Strsql



        Catch ex As Exception
            Return ""
        End Try
    End Function
End Class