Imports FworkHgi
Imports System.IO
Public Class Ctrl_ICartera

    Private Forma As FrmICartera

    Dim StrCondicion As String = ""
    Dim IntExpresado As Long = 1
    Public Structure Relaciones
        Dim StrRelacion As String
        Dim BolRelacion As Boolean
    End Structure
    Dim RelTercero As Relaciones
    Dim RelTerParametro1 As Relaciones
    Dim RelTerParametro2 As Relaciones
    Dim RelTerParametro3 As Relaciones
    Dim RelTerParametro4 As Relaciones
    Dim RelTerParametro5 As Relaciones
    Dim RelTipoTercero As Relaciones
    Dim RelEstado As Relaciones
    Dim RelTerceroDet As Relaciones
    Dim RelTerceroAux As Relaciones
    Dim RelContactos As Relaciones
    Dim RelContactosCargo As Relaciones
    Dim RelConcepto As Relaciones
    Dim PSucursal As Relaciones
    Dim RelCcosto As Relaciones
    Dim RSubCCosto As Relaciones
    Public RelTransaccion As Relaciones
    Dim RelTrPago As Relaciones
    Dim RelUsuario As Relaciones
    Dim RelVendedor As Relaciones
    Dim RelSupervisor As Relaciones
    Dim RelVendedorTer As Relaciones
    Dim RelVendedorTerDet As Relaciones
    Dim RelRecaudador As Relaciones
    Dim RelDependencia As Relaciones
    Dim RelDependenciaP As Relaciones
    Dim RelDocParametro1 As Relaciones
    Dim RelDocParametro1Pago As Relaciones
    Dim RelCiudadDep As Relaciones
    Dim RelGrupo As Relaciones
    Dim RelReferencia As Relaciones
    Dim RelInmueble As Relaciones
    Dim RelTipo As Relaciones
    Dim RelTipoCartera As Relaciones
    Dim RelFPago As Relaciones
    Dim RelBanco As Relaciones
    Dim RelDocumento As Relaciones
    Dim RelDocPago As Relaciones
    Dim RelDetPago As Relaciones
    Dim RelConPago As Relaciones
    Dim RelCuota As Relaciones
    Dim RelZona As Relaciones
    Dim RelZonaDep As Relaciones
    Dim RelSector As Relaciones
    Dim RelCiudad As Relaciones
    Dim RelGestion As Relaciones
    Dim RelMoneda As Relaciones
    Dim RelClase As Relaciones
    Public TotalCuadre As Double = 0
    'Dim RelCuota1 As Relaciones
    Public TituloMensajeEmail As String
    Public CuerpoMensaje As String


    Dim PintAlto As Integer
    Dim PintArr As Integer
    'Dim PBolNegrilla As Integer = True
    'Dim PbolGrupo1 As Boolean
    'Dim PbolGrupo2 As Boolean
    'Dim PbolGrupo3 As Boolean
    'Dim PbolDetalle As Boolean


    Sub New(ByVal _forma As FrmICartera)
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
                Case "Acta Reembolso"
                    ImprimirActaReembolso(Forma.GrupoReporte, Fuente, Tamano)
                Case "Cartera x Edades"
                    ImprimirCarteraXEdades("", Forma.GrupoReporte, Fuente, Tamano, 1, 0, False, False, 0)
                Case "Cartera x Tipo"
                    ImprimirCarteraXTipo(Forma.GrupoReporte, Fuente, Tamano)
                Case "Extracto"
                    'ImprimirExtracto(Forma.GrupoReporte, Fuente, Tamano)
                    ImprimirCarteraXEdades("", Forma.GrupoReporte, Fuente, Tamano, 2, 0, False, False, 0)
                Case "Pagos"
                    ImprimirPagos(Forma.GrupoReporte, Fuente, Tamano)
                Case "Pago Documento"
                    ImprimirPagoDocumentos(Forma.GrupoReporte, Fuente, Tamano)
                Case "PagosDet"
                    ImprimirPagosDet(Forma.GrupoReporte, Fuente, Tamano)
                Case "Pagos Combinados"
                    ImprimirQryPAgos(Forma.GrupoReporte, Fuente, Tamano)
                Case "Movimiento"
                    ImprimirMovimiento(Forma.GrupoReporte, Fuente, Tamano, 1)
                Case Else
                    Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)



            End Select






        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Public Sub CargarComboLista(ByVal Pinforme As String)
        'ReDim Forma.GrupoReporte.AOrden1(1)
        'Forma.GrupoReporte.AOrden1(0) = "Codigo"
        'Forma.GrupoReporte.AOrden1(1) = "Descripcion"
        Select Case Pinforme
            Case "Acta Reembolso"
                ReDim Forma.GrupoReporte.ALista(1)
                Forma.GrupoReporte.ALista(0) = Cl_VariablesGlobales.DocParametro1

            Case "Cartera x Edades", "Cartera x Tipo", "Extracto", "Movimiento"
                ReDim Forma.GrupoReporte.ALista(38)

                Forma.GrupoReporte.ALista(0) = "CCosto"
                Forma.GrupoReporte.ALista(1) = "Ciudad"
                Forma.GrupoReporte.ALista(2) = "CiudadDep"
                Forma.GrupoReporte.ALista(3) = "Cuota"
                Forma.GrupoReporte.ALista(4) = "Dependencia"
                Forma.GrupoReporte.ALista(5) = "DependenciaD"
                Forma.GrupoReporte.ALista(6) = "Documento"
                Forma.GrupoReporte.ALista(7) = "DocRef"
                Forma.GrupoReporte.ALista(8) = "Estado"
                Forma.GrupoReporte.ALista(9) = "Gestion"
                Forma.GrupoReporte.ALista(10) = "Grupo"
                Forma.GrupoReporte.ALista(11) = "Inmueble"
                Forma.GrupoReporte.ALista(12) = "Moneda"
                Forma.GrupoReporte.ALista(13) = "Pago"
                Forma.GrupoReporte.ALista(14) = "Referencia"
                Forma.GrupoReporte.ALista(15) = "Referencia1"
                Forma.GrupoReporte.ALista(16) = "Referencia2"
                Forma.GrupoReporte.ALista(17) = "Referencia3"
                Forma.GrupoReporte.ALista(18) = "Sector"
                Forma.GrupoReporte.ALista(19) = "Sucursal"
                Forma.GrupoReporte.ALista(20) = "SubCCosto"
                Forma.GrupoReporte.ALista(21) = "Supervisor"
                Forma.GrupoReporte.ALista(22) = "Tipo"
                Forma.GrupoReporte.ALista(23) = "TipoCartera"
                Forma.GrupoReporte.ALista(24) = "TipoTercero"
                Forma.GrupoReporte.ALista(25) = "Transaccion"
                Forma.GrupoReporte.ALista(26) = "Tercero"
                Forma.GrupoReporte.ALista(27) = "TerceroAux"
                Forma.GrupoReporte.ALista(28) = "TerceroD"
                Forma.GrupoReporte.ALista(29) = "Vendedor"
                Forma.GrupoReporte.ALista(30) = "Zona"
                Forma.GrupoReporte.ALista(31) = "ZonaDep"
                Forma.GrupoReporte.ALista(32) = Cl_VariablesGlobales.TerParametro1
                Forma.GrupoReporte.ALista(33) = Cl_VariablesGlobales.TerParametro2
                Forma.GrupoReporte.ALista(34) = Cl_VariablesGlobales.TerParametro3
                Forma.GrupoReporte.ALista(35) = Cl_VariablesGlobales.TerParametro4
                Forma.GrupoReporte.ALista(36) = Cl_VariablesGlobales.TerParametro5
                Forma.GrupoReporte.ALista(37) = Cl_VariablesGlobales.DocParametro1
                Forma.GrupoReporte.ALista(38) = "Clase"


            Case "Pagos", "PagosDet", "Pago Documento"
                ReDim Forma.GrupoReporte.ALista(30)
                Forma.GrupoReporte.ALista(0) = "Ciudad"
                Forma.GrupoReporte.ALista(1) = "Concepto"
                Forma.GrupoReporte.ALista(2) = "Cuota"
                Forma.GrupoReporte.ALista(3) = "Dependencia"
                Forma.GrupoReporte.ALista(4) = "DependenciaP"
                Forma.GrupoReporte.ALista(5) = "Documento"
                Forma.GrupoReporte.ALista(6) = "DocRef"
                Forma.GrupoReporte.ALista(7) = "DocRefPago"
                Forma.GrupoReporte.ALista(8) = "Fecha"
                Forma.GrupoReporte.ALista(9) = "Fecha Pago"
                Forma.GrupoReporte.ALista(10) = "Grupo"
                Forma.GrupoReporte.ALista(11) = "Imprimir"
                Forma.GrupoReporte.ALista(12) = "Inmueble"
                Forma.GrupoReporte.ALista(13) = "Pago"
                Forma.GrupoReporte.ALista(14) = "Referencia"
                Forma.GrupoReporte.ALista(15) = "Sector"
                Forma.GrupoReporte.ALista(16) = "Sucursal"
                Forma.GrupoReporte.ALista(17) = "Tercero"
                Forma.GrupoReporte.ALista(18) = "TerceroD"
                Forma.GrupoReporte.ALista(19) = "TerceroDet"
                Forma.GrupoReporte.ALista(20) = "TerceroAux"
                Forma.GrupoReporte.ALista(21) = "Tipo"
                Forma.GrupoReporte.ALista(22) = "Transaccion"
                Forma.GrupoReporte.ALista(23) = "TrPago"
                Forma.GrupoReporte.ALista(24) = "Usuario"
                Forma.GrupoReporte.ALista(25) = "Vendedor"
                Forma.GrupoReporte.ALista(26) = "VendedorTer"
                Forma.GrupoReporte.ALista(27) = "VendedorTerDet"
                Forma.GrupoReporte.ALista(28) = "Recaudador"
                Forma.GrupoReporte.ALista(29) = Cl_VariablesGlobales.TerParametro1
                Forma.GrupoReporte.ALista(30) = Cl_VariablesGlobales.DocParametro1

            Case "Pagos Combinados"
                ReDim Forma.GrupoReporte.ALista(7)
                Forma.GrupoReporte.ALista(0) = "Transaccion"
                Forma.GrupoReporte.ALista(1) = "Documento"
                Forma.GrupoReporte.ALista(2) = "TrPago"
                Forma.GrupoReporte.ALista(3) = "Pago"
                Forma.GrupoReporte.ALista(4) = "PagoTer"
                Forma.GrupoReporte.ALista(5) = "Tercero"
                Forma.GrupoReporte.ALista(6) = "FPago"
                Forma.GrupoReporte.ALista(7) = "Banco"

            Case Else
                Cl_FuncionesForms.NoInforme()
                ReDim Forma.GrupoReporte.ALista(0)

        End Select
    End Sub
    Private Sub SetRelaciones()
        PSucursal.StrRelacion = "LEFT JOIN TblSucursales ON TblDocumentos.IntEmpresa = TblSucursales.IntEmpresa and TblDocumentos.StrSucursal = TblSucursales.StrIdSucursal " & vbCrLf
        RelCcosto.StrRelacion = "LEFT JOIN TblCCosto ON TblDocumentos.IntEmpresa = TblCCosto.IntEmpresa and TblDocumentos.StrCCosto = TblCCosto.StrIdCCosto " & vbCrLf
        RSubCCosto.StrRelacion = "LEFT JOIN TblSubCCosto ON TblDocumentos.IntEmpresa = TblSubCCosto.IntEmpresa and TblDocumentos.StrSubCCosto = TblSubCCosto.StrIdSubCCosto " & vbCrLf
        RelVendedor.StrRelacion = "LEFT JOIN TblVendedores ON TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor " & vbCrLf
        RelSupervisor.StrRelacion = "LEFT JOIN TblVendedores as TblSupervisores ON TblVendedores.StrSupervisor = TblSupervisores.StrIdVendedor" & vbCrLf
        RelVendedorTer.StrRelacion = "LEFT JOIN TblVendedores as TblVendedoresTer ON TblTerceros.StrVendedor = TblVendedoresTer.StrIdVendedor " & vbCrLf
        RelCiudad.StrRelacion = "LEFT JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad " & vbCrLf
        RelZona.StrRelacion = "LEFT JOIN TblZonas ON TblCiudades.StrZona = TblZonas.StrIdZona " & vbCrLf
        RelSector.StrRelacion = "LEFT JOIN TblSectores ON TblTerceros.StrSector = TblSectores.StrIdSector " & vbCrLf
        RelEstado.StrRelacion = "LEFT JOIN TblEstados ON TblTerceros.IntTEstado = TblEstados.IntIdEstado" & vbCrLf

        Select Case Forma.Informe.CboInforme.Text
            Case "Cartera x Edades", "Cartera x Tipo", "Extracto", "Movimiento"

                'PTercero.StrRelacion = " INNER JOIN TblTerceros ON TblCartera.StrTercero = TblTerceros.StrIdTercero " & vbCrLf
                RelTercero.StrRelacion = "LEFT JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                RelContactosCargo.StrRelacion = "LEFT JOIN tblcontactoscargo ON TblTerceros.StrIdTercero = TblContactosCargo.StrTercero and TblContactosCargo.Strcargo = '" & Cl_FuncionesBD.GetEmpresaCampoString("StrCargoCartera") & "'" & vbCrLf
                RelContactos.StrRelacion = "LEFT JOIN TblContactos ON tblcontactoscargo.StrTercero = TblContactos.StrTercero and tblcontactoscargo.StrContacto = TblContactos.StrIdContacto" & vbCrLf

                RelTipoTercero.StrRelacion = "LEFT JOIN TblTiposTercero ON TblTerceros.IntTipoTercero = TblTiposTercero.IntIdTipoTercero" & vbCrLf
                RelTerParametro1.StrRelacion = "LEFT JOIN TblTerParametro1 ON TblTerceros.StrParametro1 = TblTerParametro1.StrIdParametro" & vbCrLf
                RelTerParametro2.StrRelacion = "LEFT JOIN TblTerParametro2 ON TblTerceros.StrParametro2 = TblTerParametro2.StrIdParametro" & vbCrLf
                RelTerParametro3.StrRelacion = "LEFT JOIN TblTerParametro3 ON TblTerceros.StrParametro3 = TblTerParametro3.StrIdParametro" & vbCrLf
                RelTerParametro4.StrRelacion = "LEFT JOIN TblTerParametro4 ON TblTerceros.StrParametro4 = TblTerParametro4.StrIdParametro" & vbCrLf
                RelTerParametro5.StrRelacion = "LEFT JOIN TblTerParametro5 ON TblTerceros.StrParametro5 = TblTerParametro5.StrIdParametro" & vbCrLf
                RelTransaccion.StrRelacion = "LEFT JOIN TblTransacciones ON TblDocumentos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocumentos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
                RelGrupo.StrRelacion = "LEFT JOIN TblGrupos ON TblCartera.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
                RelTipo.StrRelacion = "LEFT JOIN TblTipos ON cast(TblCartera.IntCuota as Varchar) = TblTipos.StrIdTipo" & vbCrLf
                RelTipoCartera.StrRelacion = "LEFT JOIN TblTiposCartera ON TblCartera.StrTipoCartera = TblTiposCartera.StrIdTipoCartera" & vbCrLf
                RelTerceroAux.StrRelacion = "LEFT JOIN TblTerceros as TblTercerosAux ON TblDocumentos.StrTerceroAux = TblTercerosAux.StrIdTercero" & vbCrLf
                RelInmueble.StrRelacion = "LEFT JOIN TblLocales ON TblDocumentos.StrLocal = TblLocales.StrIdLocal" & vbCrLf
                RelDetPago.StrRelacion = "LEFT JOIN TblDetallePagos ON TblCartera.IntEmpresa = TblDetallePagos.IntEmpresa and TblCartera.IntTransaccion = TblDetallePagos.IntTransaccion And TblCartera.IntDocumento = TblDetallePagos.IntDocumento And TblCartera.IntCuota = TblDetallePagos.IntCuota" & vbCrLf
                RelDocPago.StrRelacion = "LEFT JOIN TblDocPagos ON TblDetallePagos.IntEmpresa = TblDocPagos.IntEmpresa and TblDetallePagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo And TblDetallePagos.IntRecibo = TblDocPagos.IntRecibo" & vbCrLf
                RelConPago.StrRelacion = "LEFT JOIN TblConceptosPago  ON TblDetallePagos.StrConcepto = TblConceptosPago.StrIdConceptoPago" & vbCrLf
                RelDependencia.StrRelacion = "LEFT JOIN TblVinculados ON TblDocumentos.StrTercero = TblVinculados.StrTercero and TblDocumentos.IntVinculado = TblVinculados.IntIdVinculado" & vbCrLf
                RelCiudadDep.StrRelacion = "LEFT JOIN TblCiudades as TblCiudadesDep ON TblVinculados.StrZona = TblCiudadesDep.StrIdCiudad " & vbCrLf
                RelZonaDep.StrRelacion = "LEFT JOIN TblZonas TblZonasDep  ON TblCiudadesDep.StrZona = TblZonasDep.StrIdZona " & vbCrLf
                RelReferencia.StrRelacion = "LEFT JOIN TblReferencias ON TblDocumentos.StrReferencia = TblReferencias.StrIdReferencia" & vbCrLf
                RelGestion.StrRelacion = "LEFT JOIN TblDocumentosGestion ON TblCartera.IntEmpresa = TblDocumentosGestion.IntEmpresa and TblCartera.IntTransaccion = TblDocumentosGestion.IntTransaccion And TblCartera.IntDocumento = TblDocumentosGestion.IntDocumento " & vbCrLf
                RelMoneda.StrRelacion = "LEFT JOIN TblMonedas ON TblDocumentos.StrMoneda = TblMonedas.StrIdMoneda" & vbCrLf
                RelDocParametro1.StrRelacion = "LEFT JOIN TblDocParametro1 ON TblDocumentos.StrParametroDoc = TblDocParametro1.StrIdCodigo" & vbCrLf
                RelClase.StrRelacion = "LEFT JOIN TblClases ON TblDocumentos.StrClase = TblClases.StrIdClase" & vbCrLf

            Case "Pagos", "PagosDet", "Pago Documento"
                RelTercero.StrRelacion = "LEFT JOIN TblTerceros ON TblDocPagos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                RelContactosCargo.StrRelacion = "LEFT JOIN tblcontactoscargo ON TblTerceros.StrIdTercero = TblContactosCargo.StrTercero and TblContactosCargo.Strcargo = '" & Cl_FuncionesBD.GetEmpresaCampoString("StrCargoCartera") & "'" & vbCrLf
                RelContactos.StrRelacion = "LEFT JOIN TblContactos ON tblcontactoscargo.StrTercero = TblContactos.StrTercero and tblcontactoscargo.StrContacto = TblContactos.StrIdContacto" & vbCrLf
                RelTerParametro1.StrRelacion = "LEFT JOIN TblTerParametro1 ON TblTerceros.StrParametro1 = TblTerParametro1.StrIdParametro" & vbCrLf
                RelTerParametro2.StrRelacion = "LEFT JOIN TblTerParametro2 ON TblTerceros.StrParametro2 = TblTerParametro2.StrIdParametro" & vbCrLf
                RelTerParametro3.StrRelacion = "LEFT JOIN TblTerParametro3 ON TblTerceros.StrParametro3 = TblTerParametro3.StrIdParametro" & vbCrLf
                RelTerParametro4.StrRelacion = "LEFT JOIN TblTerParametro4 ON TblTerceros.StrParametro4 = TblTerParametro4.StrIdParametro" & vbCrLf
                RelTerParametro5.StrRelacion = "LEFT JOIN TblTerParametro5 ON TblTerceros.StrParametro5 = TblTerParametro5.StrIdParametro" & vbCrLf
                RelTerceroDet.StrRelacion = "LEFT JOIN TblTerceros as TblTercerosDet ON TblDetallePagos.StrTercero = TblTercerosDet.StrIdTercero" & vbCrLf
                RelVendedorTerDet.StrRelacion = "INNER JOIN TblVendedores as TblVendedoresTerDet ON TblTercerosDet.StrVendedor = TblVendedoresTerDet.StrIdVendedor" & vbCrLf
                RelRecaudador.StrRelacion = "INNER JOIN TblVendedores as TblRecaudador ON TblDocPagos.StrVendedor = TblRecaudador.StrIdVendedor" & vbCrLf
                RelDocumento.StrRelacion = "lEFT JOIN TblDocumentos ON TblDetallePagos.IntEmpresa = TblDocumentos.IntEmpresa and TblDetallePagos.IntTransaccion = TblDocumentos.IntTransaccion and  TblDetallePagos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
                RelTerceroAux.StrRelacion = "LEFT JOIN TblTerceros as TblTercerosAux ON TblDocumentos.StrTerceroAux = TblTercerosAux.StrIdTercero" & vbCrLf
                RelDependencia.StrRelacion = "LEFT JOIN TblVinculados ON TblDocumentos.StrTercero = TblVinculados.StrTercero and TblDocumentos.IntVinculado = TblVinculados.IntIdVinculado" & vbCrLf
                'RelCuota1.StrRelacion = "lEFT JOIN TblDocumentosCuotas ON TblDetallePagos.IntEmpresa = TblDocumentosCuotas.IntEmpresa and TblDetallePagos.IntTransaccion = TblDocumentosCuotas.IntTransaccion and  TblDetallePagos.IntDocumento = TblDocumentosCuotas.IntDocumento" & vbCrLf
                RelDependenciaP.StrRelacion = "LEFT JOIN TblVinculados AS TblVinculadosP ON TblDocPagos.StrTercero = TblVinculadosP.StrTercero and TblDocPagos.IntVinculado = TblVinculadosP.IntIdVinculado" & vbCrLf
                'RelCuota1.StrRelacion = "" & vbCrLf


                RelConcepto.StrRelacion = "LEFT JOIN TblConceptosPago as TblConceptosPago_1 ON TblDetallePagos.StrConcepto = TblConceptosPago_1.StrIdConceptoPago" & vbCrLf
                RelTransaccion.StrRelacion = "LEFT JOIN TblTransacciones ON TblDetallePagos.IntEmpresa = TblTransacciones.IntEmpresa and TblDetallePagos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
                'PTrPago1.StrRelacion = " LEFT JOIN TblTransacciones AS TblTransacciones_P ON TblDetallePagos.IntEmpresa = TblTransacciones_P.IntEmpresa and TblDetallePagos.IntTipoRecibo = TblTransacciones_P.IntIdTransaccion " & vbCrLf
                RelTrPago.StrRelacion = "LEFT JOIN TblTransacciones AS TblTransacciones_P ON TblDetallePagos.IntEmpresa = TblTransacciones_P.IntEmpresa and TblDetallePagos.IntTipoRecibo = TblTransacciones_P.IntIdTransaccion" & vbCrLf
                RelGrupo.StrRelacion = "LEFT JOIN TblGrupos ON TblDetallePagos.StrGrupo = TblGrupos.StrIdGrupo" & vbCrLf
                RelTipo.StrRelacion = "LEFT JOIN TblTipos ON DetallePagos.IntCuota = TblTipos.StrIdTipo" & vbCrLf
                RelTipoCartera.StrRelacion = "LEFT JOIN TblTiposCartera ON DetallePagos.StrTipoCartera = TblTiposCartera.StrIdTipoCartera" & vbCrLf
                RelReferencia.StrRelacion = "LEFT JOIN TblReferencias ON TblDocumentos.StrReferencia = TblReferencias.StrIdReferencia" & vbCrLf
                RelInmueble.StrRelacion = "LEFT JOIN TblLocales ON TblDocumentos.StrLocal = TblLocales.StrIdLocal" & vbCrLf
                RelCuota.StrRelacion = "lEFT JOIN TblDocumentosCuotas ON TblDocumentosCuotas.IntEmpresa = TblDetallePagos.IntEmpresa and TblDocumentosCuotas.IntTransaccion = TblDetallePagos.IntTransaccion and  TblDocumentosCuotas.IntDocumento = TblDetallePagos.IntDocumento and TblDocumentosCuotas.IntCuota=TblDetallePagos.IntCuota" & vbCrLf
                RelDocParametro1Pago.StrRelacion = "LEFT JOIN TblDocParametro1 ON TblDocPagos.StrParametroDoc = TblDocParametro1.StrIdCodigo" & vbCrLf
                RelUsuario.StrRelacion = "LEFT JOIN TblUsuarios ON TblDocPagos.StrUsuarioGra = TblUsuarios.StrIdUsuario" & vbCrLf

            Case "Pagos Combinados"
                RelTercero.StrRelacion = "LEFT JOIN TblTerceros ON TblDocPagos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                RelTerParametro1.StrRelacion = "LEFT JOIN TblTerParametro1 ON TblTerceros.StrParametro1 = TblTerParametro1.StrIdParametro" & vbCrLf
                RelTerParametro2.StrRelacion = "LEFT JOIN TblTerParametro2 ON TblTerceros.StrParametro2 = TblTerParametro2.StrIdParametro" & vbCrLf
                RelTerParametro3.StrRelacion = "LEFT JOIN TblTerParametro3 ON TblTerceros.StrParametro3 = TblTerParametro3.StrIdParametro" & vbCrLf
                RelTerParametro4.StrRelacion = "LEFT JOIN TblTerParametro4 ON TblTerceros.StrParametro4 = TblTerParametro4.StrIdParametro" & vbCrLf
                RelTerParametro5.StrRelacion = "LEFT JOIN TblTerParametro5 ON TblTerceros.StrParametro5 = TblTerParametro5.StrIdParametro" & vbCrLf
                RelTransaccion.StrRelacion = "LEFT JOIN TblTransacciones ON QryPagos.Empresa = TblTransacciones.IntEmpresa and QryPagos.Transaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
                'PTrPago.StrRelacion = " LEFT JOIN TblTransacciones AS TblTransacciones_P ON QryPagos.Empresa = TblTransacciones_P.IntEmpresa and QryPagos.TRPago = TblTransacciones_P.IntIdTransaccion " & vbCrLf
                RelTrPago.StrRelacion = "LEFT JOIN TblTransacciones AS TblTransacciones_P ON QryPagos.Empresa = TblTransacciones_P.IntEmpresa and QryPagos.TRPago = TblTransacciones_P.IntIdTransaccion" & vbCrLf
                RelFPago.StrRelacion = " LEFT JOIN TblFormasdepago ON QryPagos.ForPago = TblFormasdepago.intIdFormaPago"
                RelBanco.StrRelacion = "LEFT JOIN TblBancos ON QryPagos.Banco = TblBancos.StrIdBanco" & vbCrLf
                RelConcepto.StrRelacion = "LEFT JOIN TblConceptosPago  ON QryPagos.Concepto = TblConceptosPago.StrIdConceptoPago" & vbCrLf
            Case Else
                Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)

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
        EvaluarCampos(PGruponivel)

    End Sub
    Private Sub QuitaRelaciones()

        'PTransaccion.BolRelacion = False
        'PTrPago.BolRelacion = False
        'PTercero.BolRelacion = False
        'PTerceroDet.BolRelacion = False
        'PDocumento.BolRelacion = False
        'PDocPago1.BolRelacion = False
        'PDetPago.BolRelacion = False
        'PConPago.BolRelacion = False
        'PConcepto.BolRelacion = False
        'PSucursal.BolRelacion = False
        'PVendedor.BolRelacion = False
        'PVinculado.BolRelacion = False
        'PGrupo.BolRelacion = False
        'PTipo1.BolRelacion = False
        'PFPago.BolRelacion = False
        'PDocRef.BolRelacion = False
        'PCiudad.BolRelacion = False


        RelTransaccion = Nothing
        RelTrPago = Nothing
        RelTercero = Nothing
        RelTipoTercero = Nothing
        RelTerParametro1 = Nothing
        RelTerParametro2 = Nothing
        RelTerParametro3 = Nothing
        RelTerParametro4 = Nothing
        RelTerParametro5 = Nothing
        RelEstado = Nothing
        RelTerceroDet = Nothing
        RelTerceroAux = Nothing
        RelContactosCargo = Nothing
        RelContactos = Nothing
        RelDocumento = Nothing
        RelDocPago = Nothing
        RelDocParametro1 = Nothing
        RelDocParametro1Pago = Nothing
        RelDetPago = Nothing
        RelConPago = Nothing
        RelConcepto = Nothing
        PSucursal = Nothing
        RelCcosto = Nothing
        RSubCCosto = Nothing
        RelVendedor = Nothing
        RelSupervisor = Nothing
        RelVendedorTer = Nothing
        RelVendedorTerDet = Nothing
        RelRecaudador = Nothing
        RelDependencia = Nothing
        RelDependenciaP = Nothing
        RelCiudadDep = Nothing
        RelGrupo = Nothing
        RelReferencia = Nothing
        RelInmueble = Nothing
        RelTipo = Nothing
        RelTipoCartera = Nothing
        RelFPago = Nothing
        RelBanco = Nothing
        RelCuota = Nothing
        RelCiudad = Nothing
        RelUsuario = Nothing
        ' RelCuota1 = Nothing
        RelZona = Nothing
        RelZonaDep = Nothing
        RelSector = Nothing
        RelGestion = Nothing
        RelMoneda = Nothing
        RelClase = Nothing


    End Sub
    Private Function EvaluarRelaciones() As String
        Dim Strsql As String = ""
        If RelTransaccion.BolRelacion Then
            Strsql += RelTransaccion.StrRelacion & vbCrLf
        End If
        If RelTrPago.BolRelacion Then
            Strsql += RelTrPago.StrRelacion & vbCrLf
        End If


        If RelTercero.BolRelacion Then
            Strsql += RelTercero.StrRelacion & vbCrLf
        End If
        If RelTipoTercero.BolRelacion Then
            Strsql += RelTipoTercero.StrRelacion & vbCrLf
        End If
        If RelTerParametro1.BolRelacion Then
            Strsql += RelTerParametro1.StrRelacion & vbCrLf
        End If
        If RelTerParametro2.BolRelacion Then
            Strsql += RelTerParametro2.StrRelacion & vbCrLf
        End If
        If RelTerParametro3.BolRelacion Then
            Strsql += RelTerParametro3.StrRelacion & vbCrLf
        End If
        If RelTerParametro4.BolRelacion Then
            Strsql += RelTerParametro4.StrRelacion & vbCrLf
        End If
        If RelTerParametro5.BolRelacion Then
            Strsql += RelTerParametro5.StrRelacion & vbCrLf
        End If
        If RelEstado.BolRelacion Then
            Strsql += RelEstado.StrRelacion & vbCrLf
        End If
        If RelDocumento.BolRelacion Then
            Strsql += RelDocumento.StrRelacion & vbCrLf
        End If
        If RelTerceroAux.BolRelacion Then
            Strsql += RelTerceroAux.StrRelacion & vbCrLf
        End If
        If RelTerceroDet.BolRelacion Then
            Strsql += RelTerceroDet.StrRelacion & vbCrLf
        End If

        If RelContactosCargo.BolRelacion Then
            Strsql += RelContactosCargo.StrRelacion & vbCrLf
        End If
        If RelContactos.BolRelacion Then
            Strsql += RelContactos.StrRelacion & vbCrLf
        End If

        If RelDocParametro1.BolRelacion Then
            Strsql += RelDocParametro1.StrRelacion
        End If

        If RelDocParametro1Pago.BolRelacion Then
            Strsql += RelDocParametro1Pago.StrRelacion
        End If

        If RelConcepto.BolRelacion Then
            Strsql += RelConcepto.StrRelacion & vbCrLf
        End If
        If PSucursal.BolRelacion Then
            Strsql += PSucursal.StrRelacion & vbCrLf
        End If
        If RelCcosto.BolRelacion Then
            Strsql += RelCcosto.StrRelacion & vbCrLf
        End If
        If RSubCCosto.BolRelacion Then
            Strsql += RSubCCosto.StrRelacion & vbCrLf
        End If
        If RelVendedor.BolRelacion Then
            Strsql += RelVendedor.StrRelacion & vbCrLf
        End If
        If RelSupervisor.BolRelacion Then
            Strsql += RelSupervisor.StrRelacion & vbCrLf
        End If
        If RelVendedorTer.BolRelacion Then
            Strsql += RelVendedorTer.StrRelacion & vbCrLf
        End If
        If RelVendedorTerDet.BolRelacion Then
            Strsql += RelVendedorTerDet.StrRelacion & vbCrLf
        End If
        If RelRecaudador.BolRelacion Then
            Strsql += RelRecaudador.StrRelacion & vbCrLf
        End If
        If RelDependencia.BolRelacion Then
            Strsql += RelDependencia.StrRelacion & vbCrLf
        End If
        If RelDependenciaP.BolRelacion Then
            Strsql += RelDependenciaP.StrRelacion & vbCrLf
        End If
        If RelCiudadDep.BolRelacion Then
            Strsql += RelCiudadDep.StrRelacion & vbCrLf
        End If
        If RelGrupo.BolRelacion Then
            Strsql += RelGrupo.StrRelacion & vbCrLf
        End If
        If RelTipo.BolRelacion Then
            Strsql += RelTipo.StrRelacion & vbCrLf
        End If
        If RelTipoCartera.BolRelacion Then
            Strsql += RelTipoCartera.StrRelacion & vbCrLf
        End If
        If RelUsuario.BolRelacion Then
            Strsql += RelUsuario.StrRelacion
        End If
        If RelFPago.BolRelacion Then
            Strsql += RelFPago.StrRelacion & vbCrLf
        End If
        If RelBanco.BolRelacion Then
            Strsql += RelBanco.StrRelacion & vbCrLf
        End If



        If RelCiudad.BolRelacion Then
            Strsql += RelCiudad.StrRelacion & vbCrLf
        End If

        'If RelCuota1.BolRelacion Then
        '    Strsql += RelCuota1.StrRelacion & vbCrLf
        'End If
        If RelZona.BolRelacion Then
            Strsql += RelZona.StrRelacion & vbCrLf
        End If
        If RelZonaDep.BolRelacion Then
            Strsql += RelZonaDep.StrRelacion & vbCrLf
        End If
        If RelSector.BolRelacion Then
            Strsql += RelSector.StrRelacion & vbCrLf
        End If

        If RelDetPago.BolRelacion Then
            Strsql += RelDetPago.StrRelacion & vbCrLf
        End If
        If RelConPago.BolRelacion Then
            Strsql += RelConPago.StrRelacion & vbCrLf
        End If
        If RelDocPago.BolRelacion Then
            Strsql += RelDocPago.StrRelacion & vbCrLf
        End If
        If RelReferencia.BolRelacion Then
            Strsql += RelReferencia.StrRelacion & vbCrLf
        End If
        If RelInmueble.BolRelacion Then
            Strsql += RelInmueble.StrRelacion & vbCrLf
        End If
        If RelGestion.BolRelacion Then
            Strsql += RelGestion.StrRelacion & vbCrLf
        End If
        If RelMoneda.BolRelacion Then
            Strsql += RelMoneda.StrRelacion & vbCrLf
        End If
        If RelCuota.BolRelacion Then
            Strsql += RelCuota.StrRelacion & vbCrLf
        End If
        If RelClase.BolRelacion Then
            Strsql += RelClase.StrRelacion & vbCrLf
        End If

        Return Strsql

    End Function
    Private Sub EvaluarCampos(ByRef PGrupoReporte As GruposReporte)
        Dim j As Integer
        For j = 1 To PGrupoReporte.VItems
            PGrupoReporte.LimpiarCampos(j)
            If PGrupoReporte.AGrupoRep(j).Campo <> "" Then

                With PGrupoReporte.ACampos(j)



                    Select Case Forma.Informe.CboInforme.Text

                        Case "Acta Reembolso"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case Cl_VariablesGlobales.DocParametro1
                                    .StrCampoC = "TblDocParametro1.StrIdCodigo" & vbCrLf
                                    .StrCampoD = "TblDocParametro1.StrDescripcion" & vbCrLf
                            End Select

                        Case "Cartera x Edades", "Cartera x Tipo", "Extracto", "Movimiento"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo

                                Case "CCosto"
                                    RelCcosto.BolRelacion = True
                                    .StrCampoC = "TblCCosto.StrIdCCosto "
                                    .StrCampoD = "TblCCosto.StrDescripcion "

                                Case "Clase"
                                    .StrCampoC = "TblClases.StrIdClase" & vbCrLf
                                    .StrCampoD = "TblClases.StrDescripcion" & vbCrLf
                                    RelClase.BolRelacion = True

                                Case "Ciudad"
                                    .StrCampoC = "TblCiudades.StrIdCiudad" & vbCrLf
                                    .StrCampoD = "TblCiudades.StrDescripcion" & vbCrLf
                                    RelTercero.BolRelacion = True
                                    RelCiudad.BolRelacion = True
                                Case "CiudadDep"
                                    .StrCampoC = "TblCiudadesDep.StrIdCiudad" & vbCrLf
                                    .StrCampoD = "TblCiudadesDep.StrDescripcion" & vbCrLf
                                    RelTercero.BolRelacion = True
                                    RelDependencia.BolRelacion = True
                                    RelCiudadDep.BolRelacion = True
                                Case "Cuota"
                                    .StrCampoC = "TblCartera.StrGrupo" & vbCrLf
                                    .StrCampoD = "cast(TblCartera.IntCuota as Int)" & vbCrLf
                                    .StrCampo1 = "TblCartera.DatFecha" & vbCrLf
                                    .StrCampo2 = "TblCartera.DatVencimiento" & vbCrLf
                                    '.StrCampo3 = " TblCartera.StrPrefijo"


                                Case "Dependencia"
                                    .StrCampoC = "TblVinculados.IntIdVinculado" & vbCrLf
                                    .StrCampoD = "TblVinculados.StrNombre" & vbCrLf
                                    RelDependencia.BolRelacion = True
                                Case "DependenciaD"
                                    .StrCampoC = "TblVinculados.IntIdVinculado" & vbCrLf
                                    .StrCampoD = "TblVinculados.StrNombre" & vbCrLf
                                    .StrCampo1 = "TblVinculados.StrContacto"
                                    .StrCampo2 = "TblVinculados.StrDireccion" & vbCrLf
                                    .StrCampo3 = "TblVinculados.StrTelefono" & vbCrLf
                                    .StrCampo6 = "TblVinculados.IntCupo"
                                    RelDependencia.BolRelacion = True
                                Case "DocRef"
                                    .StrCampoC = "TblDocumentos.IntDocRef" & vbCrLf
                                    .StrCampoD = "TblDocumentos.IntDocRef" & vbCrLf

                                Case "Documento"

                                    .StrCampoC = "TblDocumentos.IntTransaccion" & vbCrLf
                                    .StrCampoD = "TblDocumentos.IntDocumento" & vbCrLf
                                    .StrCampo1 = "TblDocumentos.DatFecha" & vbCrLf
                                    .StrCampo2 = "TblDocumentos.DatVencimiento" & vbCrLf
                                    '.StrCampo3 = "TblDocumentos.IntDocRef" & vbCrLf

                                    Select Case Forma.CboColumna1.Text
                                        Case "Valor"
                                            .StrCampo3 = " TblDocumentos.IntTotal"
                                        Case "Doc Ref"
                                            .StrCampo3 = " TblDocumentos.IntDocRef"

                                    End Select


                                Case "DocumentoP"
                                    .StrCampoC = "TblDocumentos.IntTransaccion" & vbCrLf
                                    .StrCampoD = "TblDocumentos.IntDocumento" & vbCrLf
                                    .StrCampo1 = "TblDocumentos.DatFecha" & vbCrLf
                                    .StrCampo2 = "TblDocumentos.DatVencimiento" & vbCrLf
                                    '.StrCampo3 = " TblCartera.StrPrefijo"
                                    RelDocPago.BolRelacion = True
                                    RelDetPago.BolRelacion = True
                                    RelConPago.BolRelacion = True

                                Case "Estado"
                                    .StrCampoC = "TblEstados.IntIdEstado" & vbCrLf
                                    .StrCampoD = "TblEstados.StrDescripcion" & vbCrLf
                                    RelEstado.BolRelacion = True
                                Case "Grupo"
                                    .StrCampoC = "TblGrupos.StrIdGrupo" & vbCrLf
                                    .StrCampoD = "TblGrupos.StrDescripcion" & vbCrLf
                                    RelGrupo.BolRelacion = True
                                Case "Gestion"
                                    .StrCampoC = "TblDocumentosGestion.DatFecha" & vbCrLf
                                    .StrCampoD = "TblDocumentosGestion.Strusuario" & vbCrLf
                                    .StrCampo1 = "TblDocumentosGestion.StrDetalle" & vbCrLf
                                    RelGestion.BolRelacion = True
                                Case "Inmueble"
                                    .StrCampoC = "TblLocales.StrIdLocal" & vbCrLf
                                    .StrCampoD = "TblLocales.StrDescripcion" & vbCrLf
                                    RelInmueble.BolRelacion = True
                                Case "Moneda"
                                    .StrCampoC = "TblMonedas.StrIdMoneda" & vbCrLf
                                    .StrCampoD = "TblMonedas.StrDescripcion" & vbCrLf
                                    RelMoneda.BolRelacion = True
                                Case "Pago"
                                    .StrCampoC = "TblDetallePagos.IntTipoRecibo" & vbCrLf
                                    .StrCampoD = "TblDetallePagos.IntRecibo" & vbCrLf
                                    .StrCampo1 = "TblDocPagos.DatFecha" & vbCrLf
                                    .StrCampo2 = "TblDetallePagos.IntPago" & vbCrLf
                                    .StrCampo3 = "tblConceptosPago.StrDescripcion" & vbCrLf
                                    .StrCampo4 = "TblDetallePagos.StrDetalle" & vbCrLf
                                    RelDocPago.BolRelacion = True
                                    RelDetPago.BolRelacion = True
                                    RelConPago.BolRelacion = True
                                Case "Referencia"
                                    .StrCampoC = "TblReferencias.StrIdReferencia" & vbCrLf
                                    .StrCampoD = "TblReferencias.StrDescripcion" & vbCrLf
                                    RelReferencia.BolRelacion = True

                                Case "Referencia1"
                                    .StrCampoC = "TblDocumentos.StrReferencia1" & vbCrLf

                                Case "Referencia2"
                                    .StrCampoC = "TblDocumentos.StrReferencia2" & vbCrLf

                                Case "Referencia3"
                                    .StrCampoC = "TblDocumentos.StrReferencia3" & vbCrLf


                                Case "Sector"
                                    .StrCampoC = "TblSectores.StrIdSector" & vbCrLf
                                    .StrCampoD = "TblSectores.StrDescripcion" & vbCrLf
                                    RelTercero.BolRelacion = True
                                    'PCiudad.BolRelacion = True
                                    RelSector.BolRelacion = True

                                Case "SubCCosto"
                                    RSubCCosto.BolRelacion = True
                                    .StrCampoC = " TblSubCCosto.StrIdSubCCosto "
                                    .StrCampoD = " TblSubCCosto.StrDescripcion "

                                Case "Sucursal"
                                    PSucursal.BolRelacion = True
                                    .StrCampoC = "TblSucursales.StrIdSucursal" & vbCrLf
                                    .StrCampoD = "TblSucursales.StrDescripcion" & vbCrLf

                                Case "Supervisor"
                                    .StrCampoC = "TblSupervisores.StrIdVendedor" & vbCrLf
                                    .StrCampoD = "TblSupervisores.StrNombre" & vbCrLf
                                    RelVendedor.BolRelacion = True
                                    RelSupervisor.BolRelacion = True


                                Case "Tercero"
                                    .StrCampoC = "TblTerceros.StrIdTercero" & vbCrLf
                                    .StrCampoD = "TblTerceros.StrNombre" & vbCrLf
                                    If Forma.ChkFiltro4.Checked Then
                                        .StrCampoD = "TblTerceros.StrNombreComercial" & vbCrLf

                                    End If

                                    RelTercero.BolRelacion = True

                                Case "TerceroD"

                                    .StrCampoC = "TblTerceros.StrIdTercero" & vbCrLf
                                    .StrCampoD = "TblTerceros.StrNombre" & vbCrLf
                                    .StrCampo1 = "TblTerceros.StrContactoCartera" & vbCrLf
                                    .StrCampo1 = "TblContactos.StrApellidos + ' ' + TblContactos.StrNombres" & vbCrLf
                                    .StrCampo2 = "TblTerceros.StrDireccion" & vbCrLf
                                    .StrCampo3 = "TblTerceros.StrTelefono" & vbCrLf
                                    .StrCampo4 = "TblTerceros.StrNombreComercial" & vbCrLf
                                    .StrCampo5 = "TblTerceros.Strcelular" & vbCrLf
                                    .StrCampo6 = "TblTerceros.IntCupo"
                                    .StrCampo7 = "TblTerceros.IntPlazo"
                                    RelTercero.BolRelacion = True
                                    RelContactosCargo.BolRelacion = True
                                    RelContactos.BolRelacion = True


                                Case "TerceroAux"
                                    .StrCampoC = "TblTercerosAux.StrIdTercero" & vbCrLf
                                    .StrCampoD = "TblTercerosAux.StrNombre" & vbCrLf
                                    RelDocumento.BolRelacion = True
                                    RelTerceroAux.BolRelacion = True

                                Case "Tipo"
                                    .StrCampoC = "TblTipos.StrIdTipo" & vbCrLf
                                    .StrCampoD = "TblTipos.StrDescripcion" & vbCrLf
                                    RelTipo.BolRelacion = True
                                Case "TipoCartera"
                                    .StrCampoC = "TblTiposCartera.StrIdTipoCartera" & vbCrLf
                                    .StrCampoD = "TblTiposCartera.StrDescripcion" & vbCrLf
                                    RelTipoCartera.BolRelacion = True
                                Case "TipoTercero"
                                    .StrCampoC = "TblTiposTercero.IntIdTipoTercero" & vbCrLf
                                    .StrCampoD = "TblTiposTercero.StrDescripcion" & vbCrLf
                                    RelTipoTercero.BolRelacion = True
                                    RelTercero.BolRelacion = True
                                Case "Transaccion"
                                    .StrCampoC = "TblTransacciones.IntIdTransaccion" & vbCrLf
                                    .StrCampoD = "TblTransacciones.StrDescripcion" & vbCrLf
                                    RelTransaccion.BolRelacion = True
                                Case "Vendedor"
                                    .StrCampoC = "TblVendedores.StrIdVendedor" & vbCrLf
                                    .StrCampoD = "TblVendedores.StrNombre" & vbCrLf
                                    RelVendedor.BolRelacion = True
                                Case "Zona"
                                    .StrCampoC = "TblZonas.StrIdZona" & vbCrLf
                                    .StrCampoD = "TblZonas.StrDescripcion" & vbCrLf
                                    RelTercero.BolRelacion = True
                                    RelCiudad.BolRelacion = True
                                    RelZona.BolRelacion = True
                                Case "ZonaDep"
                                    .StrCampoC = "TblZonasDep.StrIdZona" & vbCrLf
                                    .StrCampoD = "TblZonasDep.StrDescripcion" & vbCrLf
                                    RelTercero.BolRelacion = True
                                    RelDependencia.BolRelacion = True
                                    RelCiudadDep.BolRelacion = True
                                    RelZonaDep.BolRelacion = True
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

                                Case Cl_VariablesGlobales.TerParametro3
                                    .StrCampoC = "TblTerParametro3.StrIdParametro"
                                    .StrCampoD = "TblTerParametro3.StrDescripcion"
                                    RelTercero.BolRelacion = True
                                    RelTerParametro3.BolRelacion = True

                                Case Cl_VariablesGlobales.TerParametro4
                                    .StrCampoC = "TblTerParametro4.StrIdParametro"
                                    .StrCampoD = "TblTerParametro4.StrDescripcion"
                                    RelTercero.BolRelacion = True
                                    RelTerParametro4.BolRelacion = True

                                Case Cl_VariablesGlobales.TerParametro5
                                    .StrCampoC = "TblTerParametro5.StrIdParametro"
                                    .StrCampoD = "TblTerParametro5.StrDescripcion"
                                    RelTercero.BolRelacion = True
                                    RelTerParametro5.BolRelacion = True

                                Case Cl_VariablesGlobales.DocParametro1
                                    .StrCampoC = " TblDocParametro1.StrIdCodigo"
                                    .StrCampoD = " TblDocParametro1.StrDescripcion "
                                    RelDocParametro1.BolRelacion = True



                                Case ""

                                Case Else
                                    Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)



                            End Select
                        Case "Pagos", "PagosDet", "Pago Documento"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Ciudad"
                                    .StrCampoC = "TblCiudades.StrIdCiudad" & vbCrLf
                                    .StrCampoD = "TblCiudades.StrDescripcion" & vbCrLf
                                    RelCiudad.BolRelacion = True

                                Case "Concepto"
                                    .StrCampoC = "TblConceptosPago_1.StrIdConceptoPago" & vbCrLf
                                    .StrCampoD = "TblConceptosPago_1.StrDescripcion" & vbCrLf
                                    RelConcepto.BolRelacion = True

                                Case "Cuota"
                                    .StrCampoC = "TblDetallePagos.StrGrupo" & vbCrLf
                                    .StrCampoD = "TblDetallePagos.IntCuota" & vbCrLf
                                    .StrCampo3 = "TblDocumentosCuotas.DatVencimiento" & vbCrLf
                                    RelCuota.BolRelacion = True
                                    '.StrCampo2 = "TblDocumentos.DatFecha" & vbCrLf
                                    '.StrCampo3 = "TblDocumentosCuotas.DatVencimiento" & vbCrLf
                                    'RelCuota1.BolRelacion = True
                                Case "Dependencia"
                                    .StrCampoC = "TblVinculados.IntIdVinculado" & vbCrLf
                                    .StrCampoD = "TblVinculados.StrNombre" & vbCrLf
                                    RelDependencia.BolRelacion = True
                                    RelDocumento.BolRelacion = True

                                Case "DependenciaP"
                                    .StrCampoC = "TblVinculadosP.IntIdVinculado" & vbCrLf
                                    .StrCampoD = "TblVinculadosP.StrNombre" & vbCrLf
                                    RelDependenciaP.BolRelacion = True
                                    ''RelDocumento.BolRelacion = True

                                Case "Documento"
                                    .StrCampoC = "TblDocumentos.IntTransaccion" & vbCrLf
                                    .StrCampoD = "TblDocumentos.IntDocumento" & vbCrLf
                                    .StrCampo1 = "TblDocumentos.IntDocRef" & vbCrLf
                                    .StrCampo2 = "TblDocumentos.DatFecha" & vbCrLf
                                    .StrCampo3 = "TblDocumentos.DatVencimiento" & vbCrLf
                                    .StrCampo4 = "TblDetallePagos.StrDetalle" & vbCrLf
                                    RelTransaccion.BolRelacion = True
                                    RelDocumento.BolRelacion = True
                                Case "DocRef"

                                    .StrCampoC = "TblDocumentos.IntDocRef" & vbCrLf
                                    '.StrCampoD = "TblDocumentos.IntDocRef" & vbCrLf
                                    RelTransaccion.BolRelacion = True
                                    RelDocumento.BolRelacion = True
                                Case "DocRefPago"
                                    .StrCampoC = "TblDetallePagos.IntDocRef" & vbCrLf
                                    '.StrCampoD = "" & vbCrLf
                                    'PTransaccion.BolRelacion = True
                                    'PDocumento.BolRelacion = True
                                Case "Fecha"
                                    .StrCampoC = "cast(left(TblDocPagos.DatFecha,11) as datetime)" & vbCrLf
                                    'StrCondicion += "And cast(left(TblDocPagos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
                                    '.StrCampoD = "" & vbCrLf
                                Case "Fecha Pago"
                                    .StrCampoC = "cast(left(TblDocPagos.DatFechaPago,11) as datetime)" & vbCrLf
                                    '.StrCampoD = "" & vbCrLf

                                Case "Grupo"
                                    .StrCampoC = "TblGrupos.StrIdGrupo" & vbCrLf
                                    .StrCampoD = "TblGrupos.StrDescripcion" & vbCrLf
                                    RelGrupo.BolRelacion = True

                                Case "Imprimir"
                                    .StrCampoC = "TblDocPagos.Impresiones"

                                Case "Inmueble"
                                    .StrCampoC = "TblLocales.StrIdLocal" & vbCrLf
                                    .StrCampoD = "TblLocales.StrDescripcion" & vbCrLf
                                    RelInmueble.BolRelacion = True


                                Case "Pago"
                                    '.StrCampoC = " TblDetallePagos.IntTipoRecibo "
                                    '.StrCampoD = " TblDetallePagos.IntRecibo "
                                    .StrCampoC = "TblDocPagos.IntTipoRecibo" & vbCrLf
                                    .StrCampoD = "TblDocPagos.IntRecibo" & vbCrLf
                                    '.StrCampo1 = " TblDetallePagos.IntDocRef "
                                    .StrCampo2 = "TblDocPagos.DatFechaPago" & vbCrLf
                                    '.StrCampo3 = "TblDocPagos.DatFechaPago" & vbCrLf
                                    .StrCampo3 = "TblDocumentos.DatVencimiento" & vbCrLf

                                    RelTrPago.BolRelacion = True
                                    RelDocPago.BolRelacion = True
                                    RelDocumento.BolRelacion = True

                                Case "Recaudador"
                                    .StrCampoC = "TblRecaudador.StrIdVendedor" & vbCrLf
                                    .StrCampoD = "TblRecaudador.StrNombre" & vbCrLf
                                    RelRecaudador.BolRelacion = True

                                Case "Referencia"
                                    .StrCampoC = "TblReferencias.StrIdReferencia" & vbCrLf
                                    .StrCampoD = "TblReferencias.StrDescripcion" & vbCrLf
                                    RelReferencia.BolRelacion = True

                                Case "Sector"
                                    .StrCampoC = "Tblsectores.StrIdSector" & vbCrLf
                                    .StrCampoD = "Tblsectores.StrDescripcion" & vbCrLf
                                    RelSector.BolRelacion = True

                                Case "Sucursal"
                                    .StrCampoC = "TblSucursales.StrIdSucursal" & vbCrLf
                                    .StrCampoD = "TblSucursales.StrDescripcion" & vbCrLf
                                    PSucursal.BolRelacion = True

                                Case "Supervisor"
                                    .StrCampoC = "TblSupervisores.StrIdVendedor" & vbCrLf
                                    .StrCampoD = "TblSupervisores.StrNombre" & vbCrLf
                                    RelDocumento.BolRelacion = True
                                    RelVendedor.BolRelacion = True
                                    RelSupervisor.BolRelacion = True

                                Case "Tercero"
                                    .StrCampoC = "TblTerceros.StrIdTercero" & vbCrLf
                                    .StrCampoD = "TblTerceros.StrNombre" & vbCrLf
                                    RelTercero.BolRelacion = True

                                Case "TerceroD"

                                    .StrCampoC = "TblTerceros.StrIdTercero" & vbCrLf
                                    .StrCampoD = "TblTerceros.StrNombre" & vbCrLf
                                    .StrCampo1 = "TblTerceros.StrContactoCartera" & vbCrLf
                                    .StrCampo1 = "TblContactos.StrApellidos + ' ' + TblContactos.StrNombres" & vbCrLf
                                    .StrCampo2 = "TblTerceros.StrDireccion" & vbCrLf
                                    .StrCampo3 = "TblTerceros.StrTelefono" & vbCrLf
                                    .StrCampo4 = "TblTerceros.StrNombreComercial" & vbCrLf
                                    .StrCampo5 = "TblTerceros.Strcelular" & vbCrLf
                                    .StrCampo6 = "TblTerceros.IntCupo"
                                    .StrCampo7 = "TblTerceros.IntPlazo"
                                    RelTercero.BolRelacion = True
                                    RelContactosCargo.BolRelacion = True
                                    RelContactos.BolRelacion = True
                                Case "TerceroDet"
                                    .StrCampoC = "TblTercerosDet.StrIdTercero" & vbCrLf
                                    .StrCampoD = "TblTercerosDet.StrNombre" & vbCrLf
                                    RelTerceroDet.BolRelacion = True

                                Case "TerceroAux"
                                    .StrCampoC = "TblTercerosAux.StrIdTercero" & vbCrLf
                                    .StrCampoD = "TblTercerosAux.StrNombre" & vbCrLf
                                    RelDocumento.BolRelacion = True
                                    RelTerceroAux.BolRelacion = True


                                Case "Tipo"
                                    .StrCampoC = "TblDetallePagos.StrGrupo" & vbCrLf
                                    .StrCampoD = "TblDetallePagos.IntCuota" & vbCrLf

                                Case "Transaccion"
                                    .StrCampoC = "TblTransacciones.IntIdTransaccion" & vbCrLf
                                    .StrCampoD = "TblTransacciones.StrDescripcion" & vbCrLf
                                    'PDocumento.BolRelacion = True
                                    RelTransaccion.BolRelacion = True

                                Case "TrPago"
                                    .StrCampoC = "TblTransacciones_P.IntIdTransaccion" & vbCrLf
                                    .StrCampoD = "TblTransacciones_P.StrDescripcion" & vbCrLf
                                    'PDocumento.BolRelacion = True
                                    RelTrPago.BolRelacion = True

                                Case "Usuario"
                                    .StrCampoC = "TblUsuarios.StrIdUsuario "
                                    .StrCampoD = "TblUsuarios.StrNombre "
                                    RelUsuario.BolRelacion = True

                                Case "Vendedor"
                                    .StrCampoC = "TblVendedores.StrIdVendedor" & vbCrLf
                                    .StrCampoD = "TblVendedores.StrNombre" & vbCrLf
                                    RelDocumento.BolRelacion = True
                                    RelVendedor.BolRelacion = True
                                Case "VendedorTer"
                                    .StrCampoC = "TblVendedoresTer.StrIdVendedor" & vbCrLf
                                    .StrCampoD = "TblVendedoresTer.StrNombre" & vbCrLf
                                    RelTercero.BolRelacion = True
                                    RelVendedorTer.BolRelacion = True
                                Case "VendedorTerDet"
                                    .StrCampoC = "TblVendedoresTerDet.StrIdVendedor" & vbCrLf
                                    .StrCampoD = "TblVendedoresTerDet.StrNombre" & vbCrLf
                                    RelTerceroDet.BolRelacion = True
                                    RelVendedorTerDet.BolRelacion = True
                                Case Cl_VariablesGlobales.TerParametro1
                                    .StrCampoC = "TblTerParametro1.StrIdParametro"
                                    .StrCampoD = "TblTerParametro1.StrDescripcion"
                                    RelTercero.BolRelacion = True
                                    RelTerParametro1.BolRelacion = True
                                Case Cl_VariablesGlobales.DocParametro1
                                    .StrCampoC = " TblDocParametro1.StrIdCodigo"
                                    .StrCampoD = " TblDocParametro1.StrDescripcion "
                                    RelDocParametro1Pago.BolRelacion = True
                                Case ""
                                Case Else
                                    Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)


                            End Select
                        Case "Pagos Combinados"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Transaccion"
                                    .StrCampoC = "TblTransacciones.IntIdTransaccion" & vbCrLf
                                    .StrCampoD = "TblTransacciones.StrDescripcion" & vbCrLf
                                    RelTransaccion.BolRelacion = True
                                Case "Documento"
                                    '.StrCampoC = " QryPagos.TrPago" & vbCrLf
                                    '.StrCampoD = " QryPagos.DocPago "
                                    '.StrCampo1 = " QryPagos.Banco"
                                    '.StrCampo2 = " QryPagos.ForPago"
                                    '.StrCampo3 = " QryPagos.DocRef"
                                    '.StrCampo5 = " QryPagos.id"


                                    .StrCampoC = "QryPagos.Transaccion" & vbCrLf
                                    .StrCampoD = "QryPagos.Documento" & vbCrLf
                                    .StrCampo1 = "QryPagos.Concepto" & vbCrLf
                                    .StrCampo2 = "TblConceptosPago.StrIdConcepto" & vbCrLf
                                    .StrCampo2 = "TblConceptosPago.StrDescripcion" & vbCrLf
                                    '.StrCampo3 = " QryPagos.DocRef"
                                    '.StrCampo5 = " QryPagos.id"


                                    RelTransaccion.BolRelacion = True
                                    RelDocumento.BolRelacion = True
                                    RelConcepto.BolRelacion = True
                                Case "TrPago"
                                    .StrCampoC = "TblTransacciones_P.IntIdTransaccion" & vbCrLf
                                    .StrCampoD = "TblTransacciones_P.StrDescripcion" & vbCrLf
                                    'PDocumento.BolRelacion = True
                                    RelTrPago.BolRelacion = True
                                Case "Pago"
                                    .StrCampoC = "TblDocPagos.IntTipoRecibo" & vbCrLf
                                    .StrCampoD = "TblDocPagos.IntRecibo" & vbCrLf
                                    .StrCampo1 = "TblDocPagos.DatFecha" & vbCrLf
                                    .StrCampo2 = "TblDocPagos.DatFechaPago" & vbCrLf
                                    RelTrPago.BolRelacion = True
                                    RelDocPago.BolRelacion = True
                                Case "PagoTer"
                                    .StrCampoC = "TblDocPagos.IntTipoRecibo" & vbCrLf
                                    .StrCampoD = "TblDocPagos.IntRecibo" & vbCrLf
                                    .StrCampo1 = "TblDocPagos.DatFecha" & vbCrLf
                                    .StrCampo2 = "TblDocPagos.StrTercero" & vbCrLf
                                    .StrCampo3 = "TblTerceros.StrNombre" & vbCrLf
                                    .StrCampo4 = "TblTerceros.StrEntidad" & vbCrLf
                                    .StrCampo5 = "TblTerceros.StrCuenta" & vbCrLf

                                    RelTrPago.BolRelacion = True
                                    RelDocPago.BolRelacion = True
                                    RelTercero.BolRelacion = True
                                Case "Tercero"
                                    .StrCampoC = "TblTerceros.StrIdTercero" & vbCrLf
                                    .StrCampoD = "TblTerceros.StrNombre" & vbCrLf
                                    RelTercero.BolRelacion = True

                                Case "Fecha"
                                    '.StrCampoC = " TblDocPagos.DatFecha "
                                    .StrCampoC = "cast(left(TblDocPagos.DatFecha,11) as datetime)" & vbCrLf
                                    'StrCondicion += "And cast(left(TblDocPagos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
                                    .StrCampoD = ""
                                Case "FPago"
                                    .StrCampoC = "TblFormasdepago.IntIdFormaPago" & vbCrLf
                                    .StrCampoD = "TblFormasdepago.StrDescripcion" & vbCrLf
                                    RelFPago.BolRelacion = True
                                Case "Banco"
                                    .StrCampoC = "TblBancos.StrIdBanco" & vbCrLf
                                    .StrCampoD = "TblBancos.StrDescripcion" & vbCrLf
                                    RelBanco.BolRelacion = True
                                Case ""
                                Case Else
                                    PGrupoReporte.AGrupoRep(j).Campo = PGrupoReporte.AGrupoRep(j).Campo
                                    Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)


                            End Select
                        Case Else
                            Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)
                    End Select

                End With
                PGrupoReporte.ValidaCamposSel(j, Forma.Informe)
            End If
        Next
    End Sub


    Public Sub ImprimirCarteraXEdades(ByVal PTercero As String, ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double, ByVal PTipo As Byte, ByVal Pdestino As Integer, ByVal PMostrardialogo As Boolean, ByVal PImpLote As Boolean, ByVal PEnvio As Integer)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim VCampos(52) As Cl_VariablesGlobales.CamposInf
        Dim StrSql As String
        Dim bolPago As Boolean
        Dim TipoTotal As Integer
        Forma.GrupoReporte.ValidaGrupos()

        Dim x As Integer
        For x = 1 To PGrupoReporte.VItems
            If PGrupoReporte.AGrupoRep(x).Campo = "Pago" Then
                bolPago = True
            End If
        Next

        Informe.SetAnchoCampo(VCampos, 1, 22)
        Informe.SetAnchoCampo(VCampos, 2, 60)
        Informe.SetAnchoCampo(VCampos, 3, 48)
        If PGrupoReporte.MuestraDetalle("DocumentoP") Then
            Informe.SetAnchoCampo(VCampos, 4, 100)
            Informe.SetAnchoCampo(VCampos, 5, 100)
            Informe.SetAnchoCampo(VCampos, 6, 20)
            Informe.SetAnchoCampo(VCampos, 7, 450)

        Else
            Informe.SetAnchoCampo(VCampos, 4, 50)
            Informe.SetAnchoCampo(VCampos, 5, 40)
            Informe.SetAnchoCampo(VCampos, 6, 10)
            Informe.SetAnchoCampo(VCampos, 7, 70)


        End If



        Informe.SetAnchoCampo(VCampos, 12, 70)
        Informe.SetAnchoCampo(VCampos, 13, 230)



        VCampos(20).Izquierda = 0
        VCampos(20).Ancho = 300
        If Cl_FuncionesBD.GetEmpresaCampoInteger("intCartera6Col") = 1 Then
            Informe.SetAnchoCampo(VCampos, 21, 60)
            Informe.SetAnchoCampo(VCampos, 22, 60)
            Informe.SetAnchoCampo(VCampos, 23, 60)
            Informe.SetAnchoCampo(VCampos, 24, 60)
            Informe.SetAnchoCampo(VCampos, 25, 60)
            Informe.SetAnchoCampo(VCampos, 26, 60)
            Informe.SetAnchoCampo(VCampos, 27, 60)
        Else
            Informe.SetAnchoCampo(VCampos, 21, 70)
            Informe.SetAnchoCampo(VCampos, 22, 70)
            Informe.SetAnchoCampo(VCampos, 23, 70)
            Informe.SetAnchoCampo(VCampos, 24, 70)
            'Se cambia tamaño de la columna detalle pagos
            If Forma.ChkDetallePagos.Checked And Cl_VariablesGlobales.IdAplicativo < 23 And bolPago Then
                Informe.SetAnchoCampo(VCampos, 25, 15)
                Informe.SetAnchoCampo(VCampos, 26, 125)
            Else
                Informe.SetAnchoCampo(VCampos, 25, 70)
                Informe.SetAnchoCampo(VCampos, 26, 70)
            End If
            Informe.SetAnchoCampo(VCampos, 27, 0)
        End If
            Informe.SetAnchoCampo(VCampos, 28, 80)


        VCampos(30).Izquierda = 0
        VCampos(30).Ancho = 0
        Informe.SetAnchoCampo(VCampos, 31, 70)

        'Informe.SetAnchoCampo(VCampos, 32, 140)
        Informe.SetAnchoCampo(VCampos, 32, 250)
        Informe.SetAnchoCampo(VCampos, 33, 70)
        Informe.SetAnchoCampo(VCampos, 34, 100)
        Informe.SetAnchoCampo(VCampos, 35, 30)
        Informe.SetAnchoCampo(VCampos, 36, 140)
        Informe.SetAnchoCampo(VCampos, 37, 30)
        Informe.SetAnchoCampo(VCampos, 38, 80)

        VCampos(40).Izquierda = 0
        VCampos(40).Ancho = 0
        Informe.SetAnchoCampo(VCampos, 41, 800)

        VCampos(50).Izquierda = 0
        VCampos(50).Ancho = 80
        Informe.SetAnchoCampo(VCampos, 51, 80)
        Informe.SetAnchoCampo(VCampos, 52, 640)





        StrSql = SqlCarteraXEdades(PTercero, Forma.GrupoReporte)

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
            PstrCaracteristicas += "  Expresado en  " & Forma.ExpresadoEn.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        Select Case PTipo
            Case 1
                LlenarEncabezadoCarteraXEdades1(PGrupoReporte, 0, Informe, VCampos, PFuente, PTamano, PintArr)
        End Select




        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

        Dim i As Integer
        Dim j As Integer

        TipoTotal = If(RelGestion.BolRelacion, 0, 1)

        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            Select Case PTipo
                Case 1
                    LlenarCamposGrupoCarteraXEdades(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
                Case 2
                    LlenarCamposGrupoExtracto(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
            End Select

        Next j

        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15

        If RelGestion.BolRelacion = False Then
            Informe.LlenarArr(VCampos(12), "TOTALES", "TOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(21), "V1", "V1", PintArr, PintAlto, 1, 1, 1, TipoTotal, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(22), "V2", "V2", PintArr, PintAlto, 1, 1, 1, TipoTotal, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(23), "V3", "V3", PintArr, PintAlto, 1, 1, 1, TipoTotal, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(24), "V4", "V4", PintArr, PintAlto, 1, 1, 1, TipoTotal, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(25), "V5", "V5", PintArr, PintAlto, 1, 1, 1, TipoTotal, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(26), "V6", "V6", PintArr, PintAlto, 1, 1, 1, TipoTotal, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(27), "V7", "V7", PintArr, PintAlto, 1, 1, 1, TipoTotal, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(28), "Saldo", "Saldo", PintArr, PintAlto, 1, 1, 1, TipoTotal, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If
        Select Case PTipo
            Case 1
                Informe.CrearTotal("Total", 5, Informe.ACampos)
        End Select



        Informe.MostrarInformeScriptOpciones(Pdestino, PMostrardialogo, PTercero, PImpLote, TituloMensajeEmail, CuerpoMensaje, PEnvio, 1, "1")
    End Sub
    Public Function SqlCarteraXEdades(ByVal PCodTercero As String, ByVal PGrupoReporte As GruposReporte) As String
        Dim Strsql As String
        'Cl_FuncionesBD.QryCarteraEdad(Forma.FechaCorte.EditValue)
        Dim Netea As Integer = Cl_FuncionesBD.GetEmpresaCampoInteger("IntNetearInforme")


        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 2
                Cl_FuncionesBD.QryCarteraEdad(Forma.Intervalo.FechaI.EditValue)
            Case Else
                Cl_FuncionesBD.QryCarteraEdad(Date.Now)
        End Select

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGrupoReporte)

        RelTercero.BolRelacion = True
        'Se valida si la opcion de ambos esta seleccionada para activar la relacion de transaccion
        If Forma.RgrTipoCartera.EditValue Is "Ambos" Then
            RelTransaccion.BolRelacion = True
        End If

        StrCondicion = "Where TblCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrCondicion += "And TblCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        StrCondicion += "And TblCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

        If Cl_VariablesGlobales.IdAplicativo < 23 Then
            StrCondicion += "And TblCartera.DatFecha <= '" & Forma.Intervalo.FechaI.EditValue & "'" & vbCrLf
        End If

        If Forma.SpnDiasI.EditValue <> 0 Then
            StrCondicion += "And TblCartera.IntEdadDoc >= " & CDbl(Forma.SpnDiasI.Text) & vbCrLf
        End If
        If Forma.SpnDiasF.EditValue <> 0 Then
            StrCondicion += "And TblCartera.IntEdadDoc <= " & CDbl(Forma.SpnDiasF.Text) & vbCrLf
        End If


        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 1
                StrCondicion += "And TblCartera.DatVencimiento >= '" & Forma.Intervalo.FechaI.EditValue & "'" & vbCrLf
                StrCondicion += "And TblCartera.DatVencimiento <= '" & Forma.Intervalo.FechaF.EditValue & "'" & vbCrLf
            Case 2
                If Forma.ChkFiltro1.Checked Then
                    StrCondicion += "And TblCartera.DatVencimiento = '" & Forma.Intervalo.FechaI.EditValue & "'" & vbCrLf
                End If
        End Select


        If Forma.ChkFiltro2.Checked = False Then
            StrCondicion += "And TblCartera.IntSaldoF <> 0" & vbCrLf
        End If
        If Forma.ChkFiltro3.Checked Then
            StrCondicion += "And TblDocumentos.StrTercero in (Select StrTercero from qrycarteratercero" & vbCrLf
            StrCondicion += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrCondicion += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrCondicion += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            StrCondicion += "And intSaldoF > intCupo" & vbCrLf
            StrCondicion += ")" & vbCrLf

        End If

        If Len(PCodTercero) > 0 Then
            StrCondicion += "And TblDocumentos.StrTercero = '" & PCodTercero & "'" & vbCrLf
        End If


        Select Case Forma.CboPostFechados1.Text
            Case "Solo PostF"
                StrCondicion += "And TblCartera.strPrefijo='P'" & vbCrLf
            Case "No Incluye"
                StrCondicion += "And TblCartera.strPrefijo<>'P'" & vbCrLf
        End Select
        If RelDocPago.BolRelacion Then
            'StrCondicion += " And TblDocPagos.DatFecha <= '" & Forma.FechaCorte.EditValue & "'"
            StrCondicion += " And isnull(TblDocPagos.DatFecha,'" & Forma.Intervalo.FechaI.EditValue & "') <= '" & Forma.Intervalo.FechaI.EditValue & "'"
        End If

        If Forma.Permisos.Gestion.Tag = False Then
            If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") = 1 Then
                StrCondicion += "And TblDocumentos.StrDVendedor = '" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") & "'" & vbCrLf
            End If
        End If


        StrCondicion += Cl_FuncionesBD.GetCondRadioG(Forma.RgrTipoCartera, "TblCartera.IntTransaccion") & vbCrLf
        StrCondicion += Forma.GrupoReporte.GetCondicion() & vbCrLf


        Dim StrGrupoX As String




        Strsql = "SELECT  TblCartera.IntEmpresa" & vbCrLf
        Strsql += ",TblDocumentos.StrTercero as Tercero" & vbCrLf
        Strsql += ",TblTerceros.StrNombre as Nombre" & vbCrLf
        Strsql += ",TblTerceros.StrMail as Mail" & vbCrLf
        Strsql += ",Min(TblCartera.IntEdadDoc) as Edad" & vbCrLf
        Strsql += ",Min(TblCartera.StrPrefijo) as Prefijo" & vbCrLf

        If RelDetPago.BolRelacion = True Then
            'StrGrupoX = "TblCartera.IntEmpresa" & Cl_Informes.SelectGNiv(Forma.GrupoReporte, 1)
            StrGrupoX = "TblCartera.IntEmpresa,cast(TblCartera.IntCuota as Int)" & Cl_Informes.SelectGNiv(Forma.GrupoReporte, 1)
            Strsql += ",Sum(TblDetallePagos.IntPago) as ValorPagos" & vbCrLf
            Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " & StrGrupoX & " ORDER BY  TblCartera.IntEmpresa) When 1 THEN Sum(TblCartera.IntSaldoF) / " & IntExpresado & "  ELSE 0 END) AS Saldo" & vbCrLf
            Strsql += ",(CASE ROW_NUMBER() OVER (PARTITION BY " & StrGrupoX & " ORDER BY  TblCartera.IntEmpresa) When 1 THEN Sum(TblCartera.IntVrDocumento) / " & IntExpresado & "  ELSE 0 END) AS ValorDocumento" & vbCrLf

        Else
            '[735025]
            'If RelGestion.BolRelacion Then
            '    Strsql += ",0 as Saldo" & vbCrLf
            'Else
            'se valida si tiene activo el parametro para que netee el informe
            If Netea = 1 Then
                    If Forma.RgrTipoCartera.EditValue Is "Ambos" Then
                        Strsql += ",  Case   when TblTransacciones.IntCxP =1 THEN Sum(TblCartera.IntSaldoF * -1 ) / " & IntExpresado & " Else Sum(TblCartera.IntSaldoF) / " & IntExpresado & " End As Saldo " & vbCrLf
                    Else
                        Strsql += ",Sum(TblCartera.IntSaldoF) / " & IntExpresado & " as Saldo" & vbCrLf
                    End If
                Else
                    Strsql += ",Sum(TblCartera.IntSaldoF) / " & IntExpresado & " as Saldo" & vbCrLf
                End If



            'End If

            Strsql += ",Sum(TblCartera.IntVrDocumento) as ValorDocumento" & vbCrLf
            Dim J As Integer
            'If RelGestion.BolRelacion Then
            '    Strsql += ",0 as V1" & vbCrLf
            '    Strsql += ",0 as V2" & vbCrLf
            '    Strsql += ",0 as V3" & vbCrLf
            '    Strsql += ",0 as V4" & vbCrLf
            '    Strsql += ",0 as V5" & vbCrLf
            '    Strsql += ",0 as V6" & vbCrLf
            'Else



            For J = 1 To 1
                'se valida si tiene activo el parametro para que netee el informe
                If Netea = 1 Then
                    If Forma.RgrTipoCartera.EditValue Is "Ambos" Then
                        Strsql += ",Sum(CASE TblCartera.intGrupo When " & J & " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / " & IntExpresado & "  ELSE 0 END) AS 'V" & J & "'" & vbCrLf
                    Else
                        Strsql += ",Sum(CASE TblCartera.intGrupo When " & J & " THEN (TblCartera.IntSaldoF) / " & IntExpresado & "  ELSE 0 END) AS 'V" & J & "'" & vbCrLf
                    End If
                Else
                    Strsql += ",Sum(CASE TblCartera.intGrupo When " & J & " THEN (TblCartera.IntSaldoF) / " & IntExpresado & "  ELSE 0 END) AS 'V" & J & "'" & vbCrLf
                End If

            Next J
            'se valida si tiene activo el parametro para que netee el informe
            If Netea = 1 Then
                If Forma.RgrTipoCartera.EditValue Is "Ambos" Then
                    If Cl_FuncionesBD.GetEmpresaCampoInteger("intCartera6Col") = 1 Then
                        Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1_1") & " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / " & IntExpresado & "   ELSE 0 END) AS 'V2'" & vbCrLf
                        Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2_1") & " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / " & IntExpresado & "   ELSE 0 END) AS 'V3'" & vbCrLf
                        Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3_1") & " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / " & IntExpresado & "  ELSE 0 END) AS 'V4'" & vbCrLf
                        Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4_1") & " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / " & IntExpresado & "   ELSE 0 END) AS 'V5'" & vbCrLf
                        Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna5") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna5_1") & " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / " & IntExpresado & "   ELSE 0 END) AS 'V6'" & vbCrLf
                        Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna6") & " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / 1  ELSE 0 END) AS 'V7'" & vbCrLf
                    Else
                        Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1_1") & " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / " & IntExpresado & "   ELSE 0 END) AS 'V2'" & vbCrLf
                        Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2_1") & " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / " & IntExpresado & "   ELSE 0 END) AS 'V3'" & vbCrLf
                        Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3_1") & " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / " & IntExpresado & "  ELSE 0 END) AS 'V4'" & vbCrLf
                        Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4_1") & " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / " & IntExpresado & "   ELSE 0 END) AS 'V5'" & vbCrLf
                        Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna6") & " THEN (case   when TblTransacciones.IntCxP =1 TheN (TblCartera.IntSaldoF * -1)  else (TblCartera.IntSaldoF)  End) / 1  ELSE 0 END) AS 'V6'" & vbCrLf
                    End If
                Else
                    If Cl_FuncionesBD.GetEmpresaCampoInteger("intCartera6Col") = 1 Then
                        Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1_1") & " THEN (TblCartera.IntSaldoF) / " & IntExpresado & "   ELSE 0 END) AS 'V2'" & vbCrLf
                        Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2_1") & " THEN (TblCartera.IntSaldoF) / " & IntExpresado & "   ELSE 0 END) AS 'V3'" & vbCrLf
                        Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3_1") & " THEN (TblCartera.IntSaldoF) / " & IntExpresado & "  ELSE 0 END) AS 'V4'" & vbCrLf
                        Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4_1") & " THEN (TblCartera.IntSaldoF) / " & IntExpresado & "   ELSE 0 END) AS 'V5'" & vbCrLf
                        Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna5") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna5_1") & " THEN (TblCartera.IntSaldoF) / " & IntExpresado & "   ELSE 0 END) AS 'V6'" & vbCrLf
                        Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna6") & " THEN (TblCartera.IntSaldoF) / 1  ELSE 0 END) AS 'V7'" & vbCrLf
                    Else
                        Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1_1") & " THEN (TblCartera.IntSaldoF) / " & IntExpresado & "   ELSE 0 END) AS 'V2'" & vbCrLf
                        Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2_1") & " THEN (TblCartera.IntSaldoF) / " & IntExpresado & "   ELSE 0 END) AS 'V3'" & vbCrLf
                        Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3_1") & " THEN (TblCartera.IntSaldoF) / " & IntExpresado & "  ELSE 0 END) AS 'V4'" & vbCrLf
                        Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4_1") & " THEN (TblCartera.IntSaldoF) / " & IntExpresado & "   ELSE 0 END) AS 'V5'" & vbCrLf
                        Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna6") & " THEN (TblCartera.IntSaldoF) / 1  ELSE 0 END) AS 'V6'" & vbCrLf
                    End If
                End If

            Else
                If Cl_FuncionesBD.GetEmpresaCampoInteger("intCartera6Col") = 1 Then
                    Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1_1") & " THEN (TblCartera.IntSaldoF) / " & IntExpresado & "   ELSE 0 END) AS 'V2'" & vbCrLf
                    Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2_1") & " THEN (TblCartera.IntSaldoF) / " & IntExpresado & "   ELSE 0 END) AS 'V3'" & vbCrLf
                    Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3_1") & " THEN (TblCartera.IntSaldoF) / " & IntExpresado & "  ELSE 0 END) AS 'V4'" & vbCrLf
                    Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4_1") & " THEN (TblCartera.IntSaldoF) / " & IntExpresado & "   ELSE 0 END) AS 'V5'" & vbCrLf
                    Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna5") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna5_1") & " THEN (TblCartera.IntSaldoF) / " & IntExpresado & "   ELSE 0 END) AS 'V6'" & vbCrLf
                    Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna6") & " THEN (TblCartera.IntSaldoF) / 1  ELSE 0 END) AS 'V7'" & vbCrLf
                Else
                    Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1_1") & " THEN (TblCartera.IntSaldoF) / " & IntExpresado & "   ELSE 0 END) AS 'V2'" & vbCrLf
                    Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2_1") & " THEN (TblCartera.IntSaldoF) / " & IntExpresado & "   ELSE 0 END) AS 'V3'" & vbCrLf
                    Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3_1") & " THEN (TblCartera.IntSaldoF) / " & IntExpresado & "  ELSE 0 END) AS 'V4'" & vbCrLf
                    Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4") & " and TblCartera.IntEdadDoc<" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4_1") & " THEN (TblCartera.IntSaldoF) / " & IntExpresado & "   ELSE 0 END) AS 'V5'" & vbCrLf
                    Strsql += ",Sum(CASE  When TblCartera.IntEdadDoc>=" & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna6") & " THEN (TblCartera.IntSaldoF) / 1  ELSE 0 END) AS 'V6'" & vbCrLf
                End If
            End If
        End If


        'Strsql = Strsql & Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1, Forma.Informe)
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

        Strsql += "FROM QryCartera as TblCartera" & vbCrLf
        Strsql += "INNER JOIN TblDocumentos ON TblCartera.IntEmpresa = TblDocumentos.IntEmpresa and TblCartera.IntTransaccion = TblDocumentos.IntTransaccion and  TblCartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion
        Strsql += "GROUP BY TblCartera.IntEmpresa"
        Strsql += ",TblDocumentos.StrTercero " & vbCrLf
        Strsql += ",TblTerceros.StrNombre" & vbCrLf
        Strsql += ",TblTerceros.StrMail " & vbCrLf

        If RelDetPago.BolRelacion = True Then
            Strsql += ",cast(TblCartera.IntCuota as Int)"
        End If


        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        'se valida si tiene activo el parametro para que netee el informe
        If Netea = 1 Then
            If Forma.RgrTipoCartera.EditValue Is "Ambos" Then
                Strsql += ", TblTransacciones.IntCxP " & vbCrLf
            End If
        End If

        Return Strsql

    End Function

    Private Sub LlenarCamposGrupoCarteraXEdades(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
        Dim Pnivel As NivelReporte = Nothing
        Dim Detalle As Boolean
        Dim StrCampo As String = ""
        Dim StrCodigo As String = ""
        Dim StrDescripcion As String = ""
        Dim pBolNegrilla As Boolean
        Dim PBorde As Integer = 0
        Dim TipoTotal As Integer
        Dim GestionTercero As Boolean = True
        Dim Campo1(9) As String

        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 0
        Forma.GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo1)

        TipoTotal = If(RelGestion.BolRelacion, 0, 1)


        If Len(Pnivel.CboNivel.Text) = 0 Then
            Exit Sub
        End If

        If PintNivel = PGruposReporte.VUltimo Then
            Detalle = True
        Else
            Detalle = False
        End If
        StrCampo = Pnivel.CboNivel.Text
        '[735025] 
        If StrCampo <> "Gestion" And StrCampo <> "Documento" And RelGestion.BolRelacion Then
            GestionTercero = False
        End If

        PBorde = (Pnivel.CboBorde.EditValue)
        PintAlto = (Pnivel.TxtAlto.EditValue)
        If StrCampo = "Gestion" Then
            Informe.LlenarArr(VCampos(50), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(51), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
            Informe.LlenarArr(VCampos(52), Campo1(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
        Else


            Select Case StrCampo
                Case "Documento", "Cuota", "Tipo"

                    Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

                    Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    Informe.LlenarArr(VCampos(3), Campo1(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    Informe.LlenarArr(VCampos(4), Campo1(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    Informe.LlenarArr(VCampos(5), "Edad", "Edad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    Informe.LlenarArr(VCampos(6), "Prefijo", "Prefijo" & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    Select Case Forma.CboColumna1.Text
                        Case "Valor"
                            Informe.LlenarArr(VCampos(7), Campo1(3), PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        Case "Doc Ref"
                            Informe.LlenarArr(VCampos(7), Campo1(3), PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    End Select


                Case "DocumentoP"

                    Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    Informe.LlenarArr(VCampos(3), Campo1(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    Informe.LlenarArr(VCampos(4), "ValorDocumento", "ValorDocumento" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                    Informe.LlenarArr(VCampos(5), "ValorPagos", "ValorPagos" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                    Informe.LlenarArr(VCampos(6), "", "Espacio1" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    Informe.LlenarArr(VCampos(7), Campo1(3), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


                Case "Pago"

                    Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    Informe.LlenarArr(VCampos(3), Campo1(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    Informe.LlenarArr(VCampos(4), "", "Espacio1" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    'Informe.LlenarArr(VCampos(5), Campo(2), PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    Informe.LlenarArr(VCampos(6), "", "Espacio2" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    'Informe.LlenarArr(VCampos(7), Campo1(3), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




                Case Else

                    Informe.LlenarArr(VCampos(12), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    Informe.LlenarArr(VCampos(13), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            End Select
            Select Case StrCampo
                Case "Pago"
                    Informe.LlenarArr(VCampos(22), Campo1(2), PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    Informe.LlenarArr(VCampos(24), Campo1(3), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                    If Forma.ChkDetallePagos.Checked And Cl_VariablesGlobales.IdAplicativo < 23 Then
                        Informe.LlenarArr(VCampos(26), Campo1(4), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                    End If
                Case Else
                    '[735025]
                    If GestionTercero = True Then

                        If RelDetPago.BolRelacion Then
                            Informe.LlenarArr(VCampos(21), "ValorDocumento", "V1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                            Informe.LlenarArr(VCampos(22), "ValorPagos", "V2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                        Else
                            'Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                            'Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                            Informe.LlenarArr(VCampos(21), "V1", "V1" & PintNivel, PintArr, PintAlto, 1, 1, 1, TipoTotal, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                            Informe.LlenarArr(VCampos(22), "V2", "V2" & PintNivel, PintArr, PintAlto, 1, 1, 1, TipoTotal, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

                        End If

                        Informe.LlenarArr(VCampos(23), "V3", "V3" & PintNivel, PintArr, PintAlto, 1, 1, 1, TipoTotal, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                        Informe.LlenarArr(VCampos(24), "V4", "V4" & PintNivel, PintArr, PintAlto, 1, 1, 1, TipoTotal, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                        Informe.LlenarArr(VCampos(25), "V5", "V5" & PintNivel, PintArr, PintAlto, 1, 1, 1, TipoTotal, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                        Informe.LlenarArr(VCampos(26), "V6", "V6" & PintNivel, PintArr, PintAlto, 1, 1, 1, TipoTotal, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                        Informe.LlenarArr(VCampos(27), "V7", "V7" & PintNivel, PintArr, PintAlto, 1, 1, 1, TipoTotal, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                        Informe.LlenarArr(VCampos(28), "Saldo", "Saldo" & PintNivel, PintArr, PintAlto, 1, 1, 1, TipoTotal, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                    End If
            End Select



            If StrCampo = "TerceroD" Or StrCampo = "DependenciaD" Then
                PintArr = PintArr + 15
                Informe.LlenarArr(VCampos(33), "Contacto", "Contacto" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(34), Campo1(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(25), "Cupo", "Cupo" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(26), Campo1(6), PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

                Informe.LlenarArr(VCampos(31), "Nombre C.", "NombreC" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(32), Campo1(4), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


                PintArr = PintArr + 15

                Informe.LlenarArr(VCampos(31), "Dir.", "Dir" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(32), Campo1(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(33), "Tel.", "Tel" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(34), Campo1(3), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(35), "Cel.", "Cel" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(36), Campo1(5), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(25), "Plazo", "Plazo" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(26), Campo1(7), PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

                PintArr = PintArr + 15
            End If
        End If
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)




    End Sub
    Private Sub LlenarCamposGrupoExtracto(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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

        PBorde = (Pnivel.CboBorde.EditValue)
        PintAlto = (Pnivel.TxtAlto.EditValue)
        Select Case StrCampo
            Case "TerceroD"
                PintArr = PintArr + 15

                Informe.LlenarArr(VCampos(41), "Señores:", "Senores" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                PintArr = PintArr + 15
                Informe.LlenarArr(VCampos(41), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                PintArr = PintArr + 15
                Informe.LlenarArr(VCampos(41), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                PintArr = PintArr + 25
                'Informe.LlenarArr(VCampos(41), StrDescripcion1, "Atencion", PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                'PintArr = PintArr + 15
                Informe.LlenarArr(VCampos(41), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                PintArr = PintArr + 15
                Informe.LlenarArr(VCampos(41), Campo(3), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

                'Informe.LlenarArr(VCampos(33), "Tel.", PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                'Informe.LlenarArr(VCampos(34), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


                PintArr = PintArr + 30

                Informe.LlenarArr(VCampos(41), Cl_FuncionesBD.GetEmpresaCampoString("StrTextoEstadoCuenta1"), "Texto1" & PintNivel, PintArr, PintAlto, 8, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)

                PintArr = PintArr + 45
                LlenarEncabezadoCarteraXEdades1(PGruposReporte, PintNivel, Informe, VCampos, Pfuente, Ptamano, PintArr)





                'Informe.LlenarArr(VCampos(1), "TR", "TR" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                'Informe.LlenarArr(VCampos(2), "DOCUMENTO", "DOCUMENTO" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                'Informe.LlenarArr(VCampos(3), "FECHA", "FECHA" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                'Informe.LlenarArr(VCampos(4), "VENCE", "VENCE" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                'Informe.LlenarArr(VCampos(5), "EDAD", "EDAD" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

                'Informe.LlenarArr(VCampos(21), "POR VENCER", "PORVENCER" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                'Informe.LlenarArr(VCampos(22), "0 A 30", "T0A30" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                'Informe.LlenarArr(VCampos(23), "30 A 60", "T30A60" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                'Informe.LlenarArr(VCampos(24), "60 A 90", "T60A90" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                'Informe.LlenarArr(VCampos(25), "90 A 120", "T90A120" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                'Informe.LlenarArr(VCampos(26), "> 120", "Mas120" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                'Informe.LlenarArr(VCampos(27), "SALDO", "SALDO" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Case "Pago"

                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(7), Campo(2), PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(8), "", "Espacio1" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(9), Campo(3), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Case Else
                Select Case StrCampo
                    Case "Documento", "Cuota"

                        Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        'Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        'Informe.LlenarArr(VCampos(6), "EdadDoc", "EdadDoc" & PintNivel, PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        Informe.LlenarArr(VCampos(5), "Edad", "Edad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        Select Case Forma.CboColumna1.Text
                            Case "Valor"
                                Informe.LlenarArr(VCampos(7), Campo(3), PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                            Case "Doc Ref"
                                Informe.LlenarArr(VCampos(7), Campo(3), PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        End Select
                    Case "DocumentoP"

                        Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        Informe.LlenarArr(VCampos(4), "ValorDocumento", "ValorDocumento" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        Informe.LlenarArr(VCampos(7), "ValorPagos", "ValorPagos" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        Informe.LlenarArr(VCampos(8), Campo(3), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



                    Case Else

                        Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                        Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                End Select
                Informe.LlenarArr(VCampos(21), "V1", "V1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(22), "V2", "V2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(23), "V3", "V3" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(24), "V4", "V4" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(25), "V5", "V5" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(26), "V6", "V6" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(27), "V7", "V7" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(28), "Saldo", "Saldo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




        End Select
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
        If StrCampo = "TerceroD" Then
            Array.Resize(Informe.ACampos, 0)
            PintAlto = 15
            PintArr = 15
            Informe.LlenarArr(VCampos(21), "V1", "V1T" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(22), "V2", "V2T" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(23), "V3", "V3T" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(24), "V4", "V4T" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(25), "V5", "V5T" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(26), "V6", "V6T" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(27), "V7", "V7T" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(28), "Saldo", "SaldoT" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

            PintArr = 45

            Informe.LlenarArr(VCampos(41), Cl_FuncionesBD.GetEmpresaCampoString("StrTextoEstadoCuenta2"), "Texto2" & PintNivel, PintArr, PintAlto, 8, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
            ' Informe.CrearTotalGrupo1("TGrupo" & PintNivel, PintNivel, 15, True, Informe.ACampos)
            Informe.CrearTotalGrupo1("TGrupo" & PintNivel, PintNivel - 1, 15, True, Informe.ACampos)

        End If


    End Sub
    Private Sub LlenarEncabezadoCarteraXEdades1(ByVal PGrupoReporte As GruposReporte, ByVal PintNivel As Integer, ByVal Informe As Cl_Informes, ByVal vcampos() As Cl_VariablesGlobales.CamposInf, ByVal PFuente As String, ByVal PTamano As Double, ByVal PintArr As Integer)

        Informe.LlenarArr(vcampos(1), "TR", "ETR" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(vcampos(2), "DOCUMEN", "EDOCUMENTO" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(vcampos(3), "FECHA", "EFECHA" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(vcampos(4), "VENCE", "EVENCE" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(vcampos(5), "EDAD", "EEDAD" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(vcampos(6), "", "EEspacio1" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(vcampos(7), Forma.CboColumna1.Text, "Col1" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, True)
        'Informe.LlenarArr(vcampos(7), "DOC REF", "Col1" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, True)
        'Informe.LlenarArr(vcampos(7), "", "ColX" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        If RelDetPago.BolRelacion Then
            Informe.LlenarArr(vcampos(21), "VR DOC", "EALDIA" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(vcampos(22), "PAGOS", "ET0A30" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(vcampos(23), "", "ET30A60" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(vcampos(24), "CONCEPTO", "ET60A90" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(vcampos(25), "", "ET90A120" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            If Forma.ChkDetallePagos.Checked And Cl_VariablesGlobales.IdAplicativo < 23 Then
                Informe.LlenarArr(vcampos(26), "DETALLE PAGO", "ET70A90" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Else
                Informe.LlenarArr(vcampos(26), "", "EMAY120" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            End If

            Informe.LlenarArr(vcampos(28), "SALDO", "ESALDO" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Else
            Informe.LlenarArr(vcampos(21), "AL DIA", "EALDIA" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            If Cl_FuncionesBD.GetEmpresaCampoInteger("intCartera6Col") = 1 Then
                Informe.LlenarArr(vcampos(22), Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1") & " A " & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1_1"), "ET0A30" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(vcampos(23), Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2") & " A " & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2_1"), "ET30A60" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(vcampos(24), Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3") & " A " & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3_1"), "ET60A90" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(vcampos(25), Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4") & " A " & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4_1"), "ET90A120" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(vcampos(26), Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna5") & " A " & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna5_1"), "ET121A360" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(vcampos(27), "> " & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna6"), "EMAY360" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Else
                Informe.LlenarArr(vcampos(22), Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1") & " A " & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna1_1"), "ET0A30" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(vcampos(23), Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2") & " A " & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna2_1"), "ET30A60" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(vcampos(24), Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3") & " A " & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna3_1"), "ET60A90" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(vcampos(25), Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4") & " A " & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna4_1"), "ET90A120" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(vcampos(26), "> " & Cl_FuncionesBD.GetEmpresaCampoString("IntInfColumna6"), "EMAY360" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            End If


            Informe.LlenarArr(vcampos(28), "SALDO", "ESALDO" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If




    End Sub


    Private Sub ImprimirCarteraXTipo(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim VCampos(36) As Cl_VariablesGlobales.CamposInf
        Dim Strsql As String
        Forma.GrupoReporte.ValidaGrupos()

        Informe.SetAnchoCampo(VCampos, 1, 20)
        Informe.SetAnchoCampo(VCampos, 2, 50)
        Informe.SetAnchoCampo(VCampos, 3, 60)
        Informe.SetAnchoCampo(VCampos, 4, 70)
        Informe.SetAnchoCampo(VCampos, 5, 100)

        Informe.SetAnchoCampo(VCampos, 11, 70)
        Informe.SetAnchoCampo(VCampos, 12, 230)



        VCampos(20).Izquierda = 0
        VCampos(20).Ancho = 300
        Informe.SetAnchoCampo(VCampos, 21, 70)
        Informe.SetAnchoCampo(VCampos, 22, 70)
        Informe.SetAnchoCampo(VCampos, 23, 70)
        Informe.SetAnchoCampo(VCampos, 24, 70)
        Informe.SetAnchoCampo(VCampos, 25, 70)
        Informe.SetAnchoCampo(VCampos, 26, 70)
        Informe.SetAnchoCampo(VCampos, 27, 80)


        VCampos(30).Izquierda = 0
        VCampos(30).Ancho = 0
        Informe.SetAnchoCampo(VCampos, 31, 70)
        Informe.SetAnchoCampo(VCampos, 32, 150)
        Informe.SetAnchoCampo(VCampos, 33, 10)
        Informe.SetAnchoCampo(VCampos, 34, 150)





        Strsql = SqlCarteraXTipo(Forma.GrupoReporte)


        PstrInforme = Forma.Informe.Titulo.Text & "   " & Forma.RgrTipoCartera.EditValue
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        PstrCaracteristicas = PstrCaracteristicas & "  Fecha de Corte " & Forma.Intervalo.FechaI.EditValue
        If IntExpresado > 1 Then
            PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        End If

        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(Strsql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        If PGrupoReporte.MuestraDetalle("Documento") Or PGrupoReporte.MuestraDetalle("Tipo") Or PGrupoReporte.MuestraDetalle("Cuota") Then
            Informe.LlenarArr(VCampos(1), "TR", "ECol1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), "DOCUMENTO", "ECol2", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(3), "FECHA", "ECol3", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "VENCE", "ECol4", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(5), "EDAD", "ECol5", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Else
            Informe.LlenarArr(VCampos(11), "CODIGO", "ECol6", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(12), "DESCRIPCION", "Col7", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If
        Informe.LlenarArr(VCampos(21), "MES", "Col8", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(22), "VENCIDO", "Col9", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(23), "TOTAL", "Col10", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(24), "MES", "Col11", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(25), "VENCIDO", "Col12", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(26), "TOTAL", "Col13", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(27), "SALDO", "Col14", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

        Dim i As Integer
        Dim j As Integer

        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoCarteraXTipo(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)

        Next j


        Array.Resize(Informe.ACampos, 0)
        Dim PbolNegrilla As Boolean = True
        Dim Pborde As Integer
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(12), "TOTALES", "Col1", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(21), "Ingresos1y3", "ColI2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(22), "SaldoAnt1y3", "Col3", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(23), "Saldo1y3", "Col4", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(24), "Ingresos2", "Col5", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(25), "SaldoAnt2", "Col6", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(26), "Saldo2", "Col7", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(27), "IntSaldo", "Col8", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlCarteraXTipo(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        'Call Cl_FuncionesBD.GeneraEdadCartera(Cl_VariablesGlobales.EmpresaActual, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Forma.FechaCorte.Text, 0, 0, 1)
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)

        StrCondicion = " Where TblCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrCondicion += "And TblCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        StrCondicion += "And TblCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        StrCondicion += "And TblCartera.IntSaldoF <> 0" & vbCrLf
        If CDbl(Forma.SpnDiasI.Text) <> 0 Then
            StrCondicion += "And TblCartera.IntEdadDoc >= " & CDbl(Forma.SpnDiasI.Text) & vbCrLf
        End If
        If CDbl(Forma.SpnDiasF.Text) <> 0 Then
            StrCondicion += "And TblCartera.IntEdadDoc <= " & CDbl(Forma.SpnDiasF.Text) & vbCrLf
        End If

        If Forma.Permisos.Gestion.Tag = False Then
            If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") = 1 Then
                StrCondicion += "And TblDocumentos.StrDVendedor = '" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") & "'" & vbCrLf
            End If
        End If


        StrCondicion += Cl_FuncionesBD.GetCondRadioG(Forma.RgrTipoCartera, "TblCartera.IntTransaccion")
        StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf



        Strsql = "SELECT  TblCartera.IntEmpresa as Empresa" & vbCrLf
        Strsql += ",Sum(IntSaldoF) / " & IntExpresado & " as IntSaldo" & vbCrLf
        Strsql += ",Min(TblCartera.IntEdadDoc) as IntEdadDoc" & vbCrLf

        Strsql += ",Sum(SaldoAnt1) as SaldoAnt1" & vbCrLf
        Strsql += ",Sum(SaldoAnt2) as SaldoAnt2" & vbCrLf
        Strsql += ",Sum(SaldoAnt3) as SaldoAnt3" & vbCrLf
        Strsql += ",Sum(SaldoAnt1 + SaldoAnt3) as SaldoAnt1Y3" & vbCrLf


        Strsql += ",Sum(Saldo1) as Saldo1" & vbCrLf
        Strsql += ",Sum(Saldo2) as Saldo2" & vbCrLf
        Strsql += ",Sum(Saldo3) as Saldo3" & vbCrLf
        Strsql += ",Sum(Saldo1 + Saldo3) as Saldo1Y3" & vbCrLf

        Strsql += ",Sum(Ingresos1) as Ingresos1" & vbCrLf
        Strsql += ",Sum(Ingresos2) as Ingresos2" & vbCrLf
        Strsql += ",Sum(Ingresos3) as Ingresos3" & vbCrLf
        Strsql += ",Sum(Ingresos1 + Ingresos3) as Ingresos1y3" & vbCrLf



        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

        Strsql += "FROM QryCarGrupo as TblCartera" & vbCrLf
        Strsql += " INNER JOIN TblDocumentos ON TblCartera.IntEmpresa = TblDocumentos.IntEmpresa and TblCartera.IntTransaccion = TblDocumentos.IntTransaccion and  TblCartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
        Strsql = Strsql & EvaluarRelaciones() & vbCrLf
        Strsql = Strsql & StrCondicion
        Strsql += " GROUP BY TblCartera.IntEmpresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf



        Return Strsql

    End Function
    Private Sub LlenarCamposGrupoCarteraXTipo(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Documento", "Cuota"
                '"DocRef"

                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



            Case Else

                Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End Select
        'Informe.LlenarArr(VCampos(21), "I1MI3", "col1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(22), "S1EI1MS3EI3", "col2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(21), "Ingresos1y3", "col1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(22), "SaldoAnt1y3", "col2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        'Informe.LlenarArr(VCampos(23), "S1MS3", "col3" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(23), "Saldo1y3", "col3" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(24), "Ingresos2", "col4" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(25), "SaldoAnt2", "col5" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(26), "Saldo2", "col6" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(27), "IntSaldo", "col7" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        If StrCampo = "TerceroD" Then
            PintArr = PintArr + 15
            Informe.LlenarArr(VCampos(31), "Contacto", "col8" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(32), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(33), "Tel.", "col9" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(34), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)


    End Sub

    Private Sub ImprimirPagos(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(38) As Cl_VariablesGlobales.CamposInf

        Forma.GrupoReporte.ValidaGrupos()
        Informe.SetAnchoCampo(VCampos, 1, 20)
        Informe.SetAnchoCampo(VCampos, 2, 50)
        Informe.SetAnchoCampo(VCampos, 3, 70)
        Informe.SetAnchoCampo(VCampos, 4, 70)
        Informe.SetAnchoCampo(VCampos, 5, 70)
        Informe.SetAnchoCampo(VCampos, 6, 30)
        Informe.SetAnchoCampo(VCampos, 7, 70)
        Informe.SetAnchoCampo(VCampos, 8, 70)
        Informe.SetAnchoCampo(VCampos, 9, 70)
        Informe.SetAnchoCampo(VCampos, 10, 70)
        Informe.SetAnchoCampo(VCampos, 11, 70)
        Informe.SetAnchoCampo(VCampos, 12, 70)
        Informe.SetAnchoCampo(VCampos, 13, 70)

        Informe.SetAnchoCampo(VCampos, 21, 70)
        Informe.SetAnchoCampo(VCampos, 22, 210)


        VCampos(30).Izquierda = 0
        VCampos(30).Ancho = 0
        Informe.SetAnchoCampo(VCampos, 31, 70)

        'Informe.SetAnchoCampo(VCampos, 32, 140)
        Informe.SetAnchoCampo(VCampos, 32, 250)
        Informe.SetAnchoCampo(VCampos, 33, 70)
        Informe.SetAnchoCampo(VCampos, 34, 250)
        Informe.SetAnchoCampo(VCampos, 35, 30)
        Informe.SetAnchoCampo(VCampos, 36, 140)
        Informe.SetAnchoCampo(VCampos, 37, 30)
        Informe.SetAnchoCampo(VCampos, 38, 80)

        If PGrupoReporte.MuestraDetalle("Pago") = False Then
            Cl_FuncionesForms.MensajeAdvertencia("En este informe es necesario Incluir el filtro Pago")
            Exit Sub
        End If

        StrSql = SqlPagos(Forma.GrupoReporte)







        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 2
                PstrCaracteristicas += "  Fecha  " & Forma.Intervalo.FechaI.EditValue
            Case 1
                PstrCaracteristicas += "  Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
        End Select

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
            Informe.LlenarArr(VCampos(1), "TR", "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), "DOC", "DOC", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(3), "REF", "REF", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "FECHA", "FECHA1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(5), "VENCE", "VENCE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

            'Informe.LlenarArr(VCampos(5), "", "Espacion1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Else
            Informe.LlenarArr(VCampos(21), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(22), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If
        Informe.LlenarArr(VCampos(6), "Edad", "Edad", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "Pago", "Pago", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "ReteIva", "ReteIva", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "ReteFte", "ReteFte", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), "Nota", "Nota", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(11), "Desnto", "Desnto", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(12), "Otro", "Otro", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(13), "Valor", "Valor", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        Dim j As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoPagos(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j


        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(22), "TOTALES", "TTOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "Edad", "TEdad", PintArr, PintAlto, 1, 1, 1, 2, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "Pago", "TPago", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "ReteIva", "TReteIva", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "ReteFte", "TReteFte", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), "Nota", "TNota", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(11), "Descuento", "TDescuento", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(12), "Otro", "TOtro", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(13), "Total", "TTotal", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearTotal("Total", 5, Informe.ACampos)
        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlPagos(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)

        StrCondicion = " Where TblDocPagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
        'If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
        ' StrCondicion += "And TblDocPagos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        ' StrCondicion += "And TblDocPagos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        'Else
        'StrCondicion += "And TblDocPagos.DatFecha >= '" & Forma.Intervalo.FechaI.Text & "'"
        'StrCondicion += "And TblDocPagos.DatFecha <= '" & Forma.Intervalo.FechaF.Text & "'"
        'End If


        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 0
                StrCondicion += "And TblDocPagos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                StrCondicion += "And TblDocPagos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Case 1
                StrCondicion += "And TblDocPagos.DatFecha >= '" & Forma.Intervalo.FechaI.Text & "'"
                StrCondicion += "And TblDocPagos.DatFecha <= '" & Forma.Intervalo.FechaF.Text & "'"
            Case 2
                StrCondicion += "And TblDocPagos.DatFecha = '" & Forma.Intervalo.FechaI.Text & "'"

        End Select
        If Forma.ChkFiltro1.Checked Then
            StrCondicion += "And TblDocPagos.IntEstado = 2" & vbCrLf

        End If

        If Forma.Permisos.Gestion.Tag = False Then
            If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") = 1 Then
                StrCondicion += "And TblDocumentos.StrDVendedor = '" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") & "'" & vbCrLf
            End If
        End If


        StrCondicion += Forma.GrupoReporte.GetCondicion



        RelTrPago.BolRelacion = True
        RelTercero.BolRelacion = True
        RelDocumento.BolRelacion = True
        'PVendedor.BolRelacion = True


        Strsql = "SELECT  TblDocPagos.IntEmpresa" & vbCrLf
        Strsql += ",TblDocPagos.DatFechaPago as fecha" & vbCrLf
        Strsql += ",Sum(CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago  END) / " & IntExpresado & " as Total" & vbCrLf
        Strsql += ",Sum(CASE TblConceptosPago.IntTipoConcepto When 1 THEN ((CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END)) / " & IntExpresado & "  ELSE 0 END) AS 'Pago'" & vbCrLf
        Strsql += ",Sum(CASE TblConceptosPago.IntTipoConcepto When 2 THEN ((CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END)) / " & IntExpresado & "  ELSE 0 END) AS 'ReteIva'" & vbCrLf
        Strsql += ",Sum(CASE TblConceptosPago.IntTipoConcepto When 3 THEN ((CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END)) / " & IntExpresado & "  ELSE 0 END) AS 'ReteFte'" & vbCrLf
        Strsql += ",Sum(CASE TblConceptosPago.IntTipoConcepto When 4 THEN ((CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END)) / " & IntExpresado & "  ELSE 0 END) AS 'Nota'" & vbCrLf
        Strsql += ",Sum(CASE TblConceptosPago.IntTipoConcepto When 5 THEN ((CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END)) / " & IntExpresado & "  ELSE 0 END) AS 'Descuento'" & vbCrLf
        Strsql += ",Sum(CASE TblConceptosPago.IntTipoConcepto When 6 THEN ((CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END)) / " & IntExpresado & "  ELSE 0 END) AS 'Otro'" & vbCrLf
        'If PDocPago.BolRelacion = True Or PTipo1.BolRelacion = True Then
        If RelCuota.BolRelacion = False Then
            Strsql += ",avg(" & Cl_FuncionesBD.StringEdadPago(True) & ") as Edad " & vbCrLf
        Else
            Strsql += ",Case when TblDocumentos.IntCartera=1 then  avg(DATEDIFF(day,TblDocumentosCuotas.DatVencimiento,TblDocPagos.datFecha)) else avg(" & Cl_FuncionesBD.StringEdadPago(True) & ") end as Edad " & vbCrLf
        End If
        If Forma.ChkFiltro1.Checked Then
            Strsql += ",TblTerceros.StrIdTercero as Tercero" & vbCrLf
            Strsql += ",TblTerceros.StrNombre as TerceroNom" & vbCrLf
            Strsql += ",TblDetallePagos.IntTransaccion as Transaccion" & vbCrLf
            Strsql += ",TblDetallePagos.IntDocumento as Documento" & vbCrLf
            Strsql += ",TblDetallePagos.IntDocRef as DocRef" & vbCrLf
        End If

        If Cl_FuncionesBD.GetEmpresaCampoBoolean("BitEdadXFDoc") = True Then
            Forma.GrupoReporte.ACampos(2).StrCampo3 = "TblDocumentos.DatFecha" & vbCrLf
        End If
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblDocPagos " & vbCrLf
        Strsql += "INNER JOIN TblDetallePagos ON (TblDetallePagos.IntEmpresa = TblDocPagos.IntEmpresa and TblDetallePagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo and  TblDetallePagos.IntRecibo = TblDocPagos.IntRecibo)" & vbCrLf
        Strsql += "lEFT JOIN TblConceptosPago ON (TblDetallePagos.StrConcepto = TblConceptosPago.StrIdConceptoPago)" & vbCrLf
        'Strsql += "Left JOIN TblDocumentos ON TblDetallePagos.IntEmpresa = TblDocumentos.IntEmpresa AND  TblDetallePagos.IntTransaccion = TblDocumentos.IntTransaccion and  TblDetallePagos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf



        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += "GROUP BY TblDocPagos.IntEmpresa" & vbCrLf
        Strsql += ",TblDocPagos.DatFechaPago " & vbCrLf
        'Strsql += "," & Cl_FuncionesBD.StringEdadPago & vbCrLf
        'If PDocPago.BolRelacion = True Or PTipo1.BolRelacion = True Then
        If Forma.ChkFiltro1.Checked Then
            Strsql += ",TblTerceros.StrIdTercero" & vbCrLf
            Strsql += ",TblTerceros.StrNombre" & vbCrLf
            Strsql += ",TblDetallePagos.IntTransaccion" & vbCrLf
            Strsql += ",TblDetallePagos.IntDocumento" & vbCrLf
            Strsql += ",TblDetallePagos.IntDocRef" & vbCrLf
        End If
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        If RelCuota.BolRelacion = True Then
            Strsql += ",TblDocumentos.IntCartera" & vbCrLf
        End If
        Return Strsql

    End Function
    Private Sub LlenarCamposGrupoPagos(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            'Case "Documento", "Pago", "Tipo"
            Case "Pago", "Tipo", "Documento"

                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                'Informe.LlenarArr(VCampos(5), "", "Espacio1" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Case "Documento1"
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), "", "Espacio1" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(5), "", "Espacio2" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Case "Cuota"
                Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), Campo(3), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoFecha, False)

            Case Else
                Select Case StrCampo
                    Case "Fecha", "Fecha Pago"
                        Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoFecha, False)
                    Case Else
                        Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                End Select
                Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End Select
        Informe.LlenarArr(VCampos(6), "Edad", "Edad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 2, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(7), "Pago", "Pago" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(8), "ReteIva", "ReteIva" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(9), "ReteFte", "ReteFte" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(10), "Nota", "Nota" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(11), "Descuento", "Descuento" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(12), "Otro", "Otro" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(13), "Total", "Total" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        If StrCampo = "TerceroD" Or StrCampo = "DependenciaD" Then
            PintArr = PintArr + 15
            Informe.LlenarArr(VCampos(33), "Contacto", "Contacto" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(34), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(11), "Cupo", "Cupo" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(12), Campo(6), PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

            Informe.LlenarArr(VCampos(31), "Nombre C.", "NombreC" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(32), Campo(4), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


            PintArr = PintArr + 15

            Informe.LlenarArr(VCampos(31), "Dir.", "Dir" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(32), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(33), "Tel.", "Tel" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(34), Campo(3), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(11), "Plazo", "Plazo" & PintNivel, PintArr, PintAlto, 0, 0, 1, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(12), Campo(7), PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

            PintArr = PintArr + 15
        End If
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub


    Private Sub ImprimirPagoDocumentos(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(38) As Cl_VariablesGlobales.CamposInf

        Forma.GrupoReporte.ValidaGrupos()
        Informe.SetAnchoCampo(VCampos, 1, 20)
        Informe.SetAnchoCampo(VCampos, 2, 60)
        Informe.SetAnchoCampo(VCampos, 3, 60)
        Informe.SetAnchoCampo(VCampos, 4, 70)
        Informe.SetAnchoCampo(VCampos, 5, 70)
        Informe.SetAnchoCampo(VCampos, 6, 30)
        Informe.SetAnchoCampo(VCampos, 7, 70)
        Informe.SetAnchoCampo(VCampos, 8, 70)
        Informe.SetAnchoCampo(VCampos, 9, 70)
        Informe.SetAnchoCampo(VCampos, 10, 70)
        Informe.SetAnchoCampo(VCampos, 11, 70)
        Informe.SetAnchoCampo(VCampos, 12, 70)
        Informe.SetAnchoCampo(VCampos, 13, 70)

        Informe.SetAnchoCampo(VCampos, 21, 70)
        Informe.SetAnchoCampo(VCampos, 22, 210)


        VCampos(30).Izquierda = 0
        VCampos(30).Ancho = 0
        Informe.SetAnchoCampo(VCampos, 31, 70)

        'Informe.SetAnchoCampo(VCampos, 32, 140)
        Informe.SetAnchoCampo(VCampos, 32, 250)
        Informe.SetAnchoCampo(VCampos, 33, 70)
        Informe.SetAnchoCampo(VCampos, 34, 250)
        Informe.SetAnchoCampo(VCampos, 35, 30)
        Informe.SetAnchoCampo(VCampos, 36, 140)
        Informe.SetAnchoCampo(VCampos, 37, 30)
        Informe.SetAnchoCampo(VCampos, 38, 80)

        If PGrupoReporte.MuestraDetalle("Pago") = False Then
            Cl_FuncionesForms.MensajeAdvertencia("En este informe es necesario Incluir el filtro Pago")
            Exit Sub
        End If

        StrSql = SqlPagoDocumentos(Forma.GrupoReporte)







        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 2
                PstrCaracteristicas += "  Fecha  " & Forma.Intervalo.FechaI.EditValue
            Case 1
                PstrCaracteristicas += "  Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
        End Select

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
            Informe.LlenarArr(VCampos(1), "TR", "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), "DOC", "DOC", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(3), "REF", "REF", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "FECHA", "FECHA1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(5), "VENCE", "VENCE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

            'Informe.LlenarArr(VCampos(5), "", "Espacion1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Else
            Informe.LlenarArr(VCampos(21), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(22), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If
        Informe.LlenarArr(VCampos(6), "Edad", "Edad", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "Subtotal", "Subtotal", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "Iva", "Iva", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "ReteFte", "ReteFte", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), "Nota", "Nota", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(11), "Descnto", "Descuento", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(12), "Otro", "Otro", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(13), "Valor", "Valor", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        Dim j As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoPagoDocumentos(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j


        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(22), "TOTALES", "TTOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "Edad", "TEdad", PintArr, PintAlto, 1, 1, 1, 2, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "Subtotal", "TSubtotal", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "Iva", "TIva", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "ReteFte", "TReteFte", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), "Nota", "TNota", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(11), "Descuento", "TDescuento", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(12), "Otro", "TOtro", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(13), "Total", "TTotal", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearTotal("Total", 5, Informe.ACampos)
        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlPagoDocumentos(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)

        StrCondicion = " Where TblDocPagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual

        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 0
                StrCondicion += "And TblDocPagos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                StrCondicion += "And TblDocPagos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Case 1
                StrCondicion += "And TblDocPagos.DatFecha >= '" & Forma.Intervalo.FechaI.Text & "'"
                StrCondicion += "And TblDocPagos.DatFecha <= '" & Forma.Intervalo.FechaF.Text & "'"
            Case 2
                StrCondicion += "And TblDocPagos.DatFecha = '" & Forma.Intervalo.FechaI.Text & "'"

        End Select
        If Forma.ChkFiltro1.Checked Then
            StrCondicion += "And TblDocPagos.IntEstado = 2" & vbCrLf

        End If

        If Forma.Permisos.Gestion.Tag = False Then
            If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") = 1 Then
                StrCondicion += "And TblDocumentos.StrDVendedor = '" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") & "'" & vbCrLf
            End If
        End If


        StrCondicion += Forma.GrupoReporte.GetCondicion



        RelTrPago.BolRelacion = True
        RelTercero.BolRelacion = True
        RelDocumento.BolRelacion = True


        Strsql = "SELECT  TblDocPagos.IntEmpresa" & vbCrLf
        Strsql += ",TblDocPagos.DatFechaPago as fecha" & vbCrLf
        Strsql += ",Sum(CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago  END) / " & IntExpresado & " as Total" & vbCrLf
        Strsql += ",Sum(Tbldocumentos.IntSubtotal) / " & IntExpresado & "  AS 'Subtotal'" & vbCrLf
        Strsql += ",Sum(TblDocumentos.IntIva) / " & IntExpresado & "  AS 'Iva'" & vbCrLf
        Strsql += ",Sum(TblDocumentos.IntRetFte) / " & IntExpresado & "  AS 'ReteFte'" & vbCrLf
        Strsql += ",Sum(CASE TblConceptosPago.IntTipoConcepto When 4 THEN ((CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END)) / " & IntExpresado & "  ELSE 0 END) AS 'Nota'" & vbCrLf
        Strsql += ",Sum(CASE TblConceptosPago.IntTipoConcepto When 5 THEN ((CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END)) / " & IntExpresado & "  ELSE 0 END) AS 'Descuento'" & vbCrLf
        Strsql += ",Sum(CASE TblConceptosPago.IntTipoConcepto When 6 THEN ((CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END)) / " & IntExpresado & "  ELSE 0 END) AS 'Otro'" & vbCrLf

        If RelCuota.BolRelacion = False Then
            Strsql += ",avg(" & Cl_FuncionesBD.StringEdadPago & ") as Edad " & vbCrLf
        Else
            Strsql += ",Case when TblDocumentos.IntCartera=1 then  avg(DATEDIFF(day,TblDocumentosCuotas.DatVencimiento,TblDocPagos.datFecha)) else avg(" & Cl_FuncionesBD.StringEdadPago & ") end as Edad " & vbCrLf
        End If
        If Forma.ChkFiltro1.Checked Then
            Strsql += ",TblTerceros.StrIdTercero as Tercero" & vbCrLf
            Strsql += ",TblTerceros.StrNombre as TerceroNom" & vbCrLf
            Strsql += ",TblDetallePagos.IntTransaccion as Transaccion" & vbCrLf
            Strsql += ",TblDetallePagos.IntDocumento as Documento" & vbCrLf
            Strsql += ",TblDetallePagos.IntDocRef as DocRef" & vbCrLf
        End If
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblDocPagos " & vbCrLf
        Strsql += "INNER JOIN TblDetallePagos ON (TblDetallePagos.IntEmpresa = TblDocPagos.IntEmpresa and TblDetallePagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo and  TblDetallePagos.IntRecibo = TblDocPagos.IntRecibo)" & vbCrLf
        Strsql += "lEFT JOIN TblConceptosPago ON (TblDetallePagos.StrConcepto = TblConceptosPago.StrIdConceptoPago)" & vbCrLf


        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += "GROUP BY TblDocPagos.IntEmpresa" & vbCrLf

        If Forma.ChkFiltro1.Checked Then
            Strsql += ",TblTerceros.StrIdTercero" & vbCrLf
            Strsql += ",TblTerceros.StrNombre" & vbCrLf
            Strsql += ",TblDetallePagos.IntTransaccion" & vbCrLf
            Strsql += ",TblDetallePagos.IntDocumento" & vbCrLf
            Strsql += ",TblDetallePagos.IntDocRef" & vbCrLf
        End If
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        If RelCuota.BolRelacion = True Then
            Strsql += ",TblDocumentos.IntCartera" & vbCrLf
        End If
        Return Strsql

    End Function
    Private Sub LlenarCamposGrupoPagoDocumentos(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            'Case "Documento", "Pago", "Tipo"
            Case "Subtotal", "Tipo", "Documento"

                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                'Informe.LlenarArr(VCampos(5), "", "Espacio1" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Case "Documento1"
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), "", "Espacio1" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(5), "", "Espacio2" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Case "Cuota"
                Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), Campo(3), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoFecha, False)

            Case Else
                Select Case StrCampo
                    Case "Fecha", "Fecha Pago"
                        Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoFecha, False)
                    Case Else
                        Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                End Select
                Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End Select
        Informe.LlenarArr(VCampos(6), "Edad", "Edad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 2, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(7), "Subtotal", "Subtotal" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(8), "Iva", "Iva" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(9), "ReteFte", "ReteFte" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(10), "Nota", "Nota" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(11), "Descuento", "Descuento" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(12), "Otro", "Otro" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(13), "Total", "Total" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        If StrCampo = "TerceroD" Or StrCampo = "DependenciaD" Then
            PintArr = PintArr + 15
            Informe.LlenarArr(VCampos(33), "Contacto", "Contacto" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(34), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

            Informe.LlenarArr(VCampos(31), "Nombre C.", "NombreC" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(32), Campo(4), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


            PintArr = PintArr + 15

            Informe.LlenarArr(VCampos(31), "Dir.", "Dir" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(32), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(33), "Tel.", "Tel" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(34), Campo(3), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            PintArr = PintArr + 15
        End If
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub

    Private Sub ImprimirPagosDet(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(22) As Cl_VariablesGlobales.CamposInf

        Forma.GrupoReporte.ValidaGrupos()
        Informe.SetAnchoCampo(VCampos, 1, 20)
        Informe.SetAnchoCampo(VCampos, 2, 60)
        Informe.SetAnchoCampo(VCampos, 3, 70)
        Informe.SetAnchoCampo(VCampos, 4, 70)
        Informe.SetAnchoCampo(VCampos, 5, 480)
        Informe.SetAnchoCampo(VCampos, 6, 100)
        Informe.SetAnchoCampo(VCampos, 21, 70)
        Informe.SetAnchoCampo(VCampos, 22, 630)


        StrSql = SqlPagos(Forma.GrupoReporte)







        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 2
                PstrCaracteristicas += "  Fecha  " & Forma.Intervalo.FechaI.EditValue
            Case 1
                PstrCaracteristicas += "  Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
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
        If PGrupoReporte.MuestraDetalle("Documento") Or PGrupoReporte.MuestraDetalle("Pago") Or PGrupoReporte.MuestraDetalle("Tipo") Or PGrupoReporte.MuestraDetalle("Cuota") Then
            Informe.LlenarArr(VCampos(1), "TR", "TRP", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), "DOC", "DOCP", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(3), "FECHA", "FECHA1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "VENCE", "VENCE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(5), "DETALLE", "DETALLE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Else
            Informe.LlenarArr(VCampos(21), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(22), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        End If


        Informe.LlenarArr(VCampos(6), "PAGO", "PAGO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(12), "Valor", "Valor", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        Dim J As Integer
        For J = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - J + 1
            LlenarCamposGrupoPagosDet(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next J


        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(22), "TOTALES", "TTOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(10), "Pago", "TPago", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), "Total", "Total", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.CrearTotal("Total", 5, Informe.ACampos)
        Informe.MostrarInformeScript()
    End Sub
    Private Sub LlenarCamposGrupoPagosDet(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Documento", "Pago", "Tipo", "Cuota"
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), Campo(3), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(5), Campo(4), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

            Case Else
                Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        End Select
        Informe.LlenarArr(VCampos(6), "Total", "Total" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)

    End Sub

    Private Sub YImprimirPagosDet(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(22) As Cl_VariablesGlobales.CamposInf

        Forma.GrupoReporte.ValidaGrupos()
        Informe.SetAnchoCampo(VCampos, 1, 20)
        Informe.SetAnchoCampo(VCampos, 2, 60)
        Informe.SetAnchoCampo(VCampos, 3, 70)
        Informe.SetAnchoCampo(VCampos, 4, 70)
        Informe.SetAnchoCampo(VCampos, 5, 70)
        Informe.SetAnchoCampo(VCampos, 6, 270)
        Informe.SetAnchoCampo(VCampos, 7, 20)
        Informe.SetAnchoCampo(VCampos, 8, 60)
        Informe.SetAnchoCampo(VCampos, 9, 60)
        Informe.SetAnchoCampo(VCampos, 10, 100)
        Informe.SetAnchoCampo(VCampos, 21, 70)
        Informe.SetAnchoCampo(VCampos, 22, 630)


        StrSql = SqlPagos(Forma.GrupoReporte)







        PstrInforme = Forma.Informe.Titulo.Text & "   " & Forma.RgrTipoCartera.EditValue
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 2
                PstrCaracteristicas += "  Fecha  " & Forma.Intervalo.FechaI.EditValue
            Case 1
                PstrCaracteristicas += "  Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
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

        If PGrupoReporte.MuestraDetalle("Documento1") Or PGrupoReporte.MuestraDetalle("Pago1") Or PGrupoReporte.MuestraDetalle("Tipo1") Then
            Informe.LlenarArr(VCampos(1), "TR", "TRP", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), "DOC", "DOCP", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(3), "FECHA", "FECHA1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "VENCE", "VENCE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(5), "TERCERO", "TERCERO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(6), "NOMBRE", "NOMBRE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(7), "TR", "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(8), "DOC", "DOC", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(9), "DOCREF", "DOCREF", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        Else
            Informe.LlenarArr(VCampos(21), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(22), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If
        Informe.LlenarArr(VCampos(10), "PAGO", "PAGO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(12), "Valor", "Valor", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        Dim J As Integer
        For J = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - J + 1
            YLlenarCamposGrupoPagosDet(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next J


        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(22), "TOTALES", "TTOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(10), "Pago", "TPago", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), "Total", "Total", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.CrearTotal("Total", 5, Informe.ACampos)
        Informe.MostrarInformeScript()
    End Sub
    Private Sub YLlenarCamposGrupoPagosDet(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Documento", "Pago", "Tipo", "Cuota"

                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), Campo(3), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(5), "Tercero", "Tercero" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(6), "TerceroNom", "TerceroNom" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(7), "Transaccion", "Transaccion" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(8), "Documento", "Documento" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(9), "DocRef", "DocRef" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

            Case Else

                Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        End Select
        'Informe.LlenarArr(VCampos(10), "Pago", "Pago" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), "Total", "Total" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)

    End Sub


    Private Sub ImprimirQryPAgos(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(22) As Cl_VariablesGlobales.CamposInf

        Forma.GrupoReporte.ValidaGrupos()
        Informe.SetAnchoCampo(VCampos, 1, 30)
        Informe.SetAnchoCampo(VCampos, 2, 60)
        Informe.SetAnchoCampo(VCampos, 3, 70)
        Informe.SetAnchoCampo(VCampos, 4, 70)
        Informe.SetAnchoCampo(VCampos, 5, 200)
        Informe.SetAnchoCampo(VCampos, 6, 70)
        Informe.SetAnchoCampo(VCampos, 7, 100)
        Informe.SetAnchoCampo(VCampos, 8, 100)
        Informe.SetAnchoCampo(VCampos, 9, 100)
        Informe.SetAnchoCampo(VCampos, 21, 70)
        Informe.SetAnchoCampo(VCampos, 22, 530)


        StrSql = SqlQryPagos(Forma.GrupoReporte)







        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
        If IntExpresado > 1 Then
            PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        If PGrupoReporte.MuestraDetalle("DocumentoX") Or PGrupoReporte.MuestraDetalle("PagoX") Then
            Informe.LlenarArr(VCampos(1), "TR", "TRP", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), "DOC", "DOCP", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(3), "BANCO", "BANCO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "FPAGO", "FPAGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(5), "DOCREF", "DOCREF", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(6), "", "NOMBRE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        Else
            Informe.LlenarArr(VCampos(21), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(22), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If
        Informe.LlenarArr(VCampos(8), "Vr BANCO", "VrBANCO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "Vr PAGO", "VrPAGO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        Dim J As Integer
        For J = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - J + 1
            LlenarCamposGrupoQryPagos(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next J


        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(22), "TOTALES", "TTOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "VrBanco", "TBanco", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(9), "VrPago", "TPago", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

        Informe.CrearTotal("Total", 5, Informe.ACampos)
        Informe.MostrarInformeScript()
    End Sub
    Private Sub LlenarCamposGrupoQryPagos(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "PagoTer"

                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 2, 2, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoFecha, False)
                Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(6), Campo(4), PintArr, PintAlto, 1, 0, 2, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(7), Campo(5), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Case "Documento"

                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), "", PintArr, PintAlto, 1, 2, 2, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoFecha, False)
                Informe.LlenarArr(VCampos(4), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(5), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(6), Campo(3), PintArr, PintAlto, 1, 0, 2, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(7), Campo(4), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

            Case Else

                Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



        End Select
        Informe.LlenarArr(VCampos(8), "VrBanco", "VrBanco" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(9), "VrPago", "VrPago" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)



        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)

    End Sub
    Public Function SqlQryPagos(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)

        StrCondicion = " Where TblDocPagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            StrCondicion += "And TblDocPagos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrCondicion += "And TblDocPagos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Else
            StrCondicion += "And cast(left(TblDocPagos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
        End If
        StrCondicion += Forma.GrupoReporte.GetCondicion



        RelTransaccion.BolRelacion = True
        RelTercero.BolRelacion = True


        Strsql = "SELECT  QryPagos.Empresa" & vbCrLf
        Strsql += ",Sum(CASE QryPagos.Origen When 0 THEN ((CASE QryPagos.Naturaleza When 1 THEN QryPagos.Valor  ELSE QryPagos.Valor * -1 END)) / " & IntExpresado & "  ELSE 0 END) AS 'VrBanco'" & vbCrLf
        Strsql += ",Sum(CASE QryPagos.Origen When 1 THEN ((CASE QryPagos.Naturaleza When 2 THEN QryPagos.Valor * -1 ELSE QryPagos.Valor END)) / " & IntExpresado & "  ELSE 0 END) AS 'VrPago'" & vbCrLf



        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

        Strsql += "FROM TblDocPagos " & vbCrLf
        Strsql += "lEFT JOIN QryPagos ON QryPagos.Empresa = TblDocPagos.IntEmpresa and QryPagos.TrPago = TblDocPagos.IntTipoRecibo and  QryPagos.DocPago = TblDocPagos.IntRecibo" & vbCrLf
        'Strsql += "lEFT JOIN QryPagos ON QryPagos.Empresa = TblDocPagos.IntEmpresa and QryPagos.Transaccion = TblDocPagos.IntTipoRecibo and  QryPagos.Documento = TblDocPagos.IntRecibo" & vbCrLf



        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += "GROUP BY QryPagos.Empresa" & vbCrLf
        'If PDocPago.BolRelacion = True Or PTipo.BolRelacion = True Then


        '    Strsql += ",TblTerceros.StrIdTercero" & vbCrLf
        '    Strsql += ",TblTerceros.StrNombre" & vbCrLf
        '    Strsql += ",TblDetallePagos.IntTransaccion" & vbCrLf
        '    Strsql += ",TblDetallePagos.IntDocumento" & vbCrLf
        '    Strsql += ",TblDetallePagos.IntDocRef" & vbCrLf
        'End If
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        Return Strsql

    End Function


    Private Sub ImprimirMovimiento(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double, ByVal PTipo As Byte)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim VCampos(12) As Cl_VariablesGlobales.CamposInf
        Dim StrSql As String
        Forma.GrupoReporte.ValidaGrupos()

        Informe.SetAnchoCampo(VCampos, 1, 30)
        Informe.SetAnchoCampo(VCampos, 2, 70)

        Informe.SetAnchoCampo(VCampos, 3, 80)
        Informe.SetAnchoCampo(VCampos, 4, 80)
        Informe.SetAnchoCampo(VCampos, 5, 180)

        Informe.SetAnchoCampo(VCampos, 6, 90)
        Informe.SetAnchoCampo(VCampos, 7, 90)
        Informe.SetAnchoCampo(VCampos, 8, 90)
        Informe.SetAnchoCampo(VCampos, 9, 90)

        Informe.SetAnchoCampo(VCampos, 11, 100)
        Informe.SetAnchoCampo(VCampos, 12, 340)



        StrSql = SqlMovimiento(Forma.GrupoReporte)

        '        PstrInforme = "Informe de " & Forma.Informe.CboInforme.Text & "   " & Forma.HgiReadioGrupo1.EditValue
        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        'PstrCaracteristicas = PstrCaracteristicas & "  Fecha de Corte " & Forma.Intervalo.FechaI.EditValue
        If IntExpresado > 1 Then
            PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)

        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82

        If PGrupoReporte.MuestraDetalle("Documento") Or PGrupoReporte.MuestraDetalle("Tipo") Then
            Informe.LlenarArr(VCampos(1), "TR", "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), "DOC", "DOC", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(3), "FECHA", "FECHA1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "VENCE", "VENCE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(5), "", "Espacio1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Else
            Informe.LlenarArr(VCampos(11), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(12), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If
        Informe.LlenarArr(VCampos(6), "SALDO I", "SaldoI", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "CARGOS", "Entradas", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "PAGOS", "Salidas", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "SALDO F", "SaldoF", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

        Dim i As Integer
        Dim J As Integer
        For J = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - J + 1
            LlenarCamposGrupoMovimiento(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)

        Next J

        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(12), "TOTALES", "TOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(21), "V1", "V1", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "SaldoI", "SaldoI", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "Entradas", "Entradas", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "Salidas", "Salidas", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "SaldoF", "SaldoF", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlMovimiento(ByVal PGrupoReporte As GruposReporte) As String
        Dim Strsql As String
        '  Call Cl_FuncionesBD.GeneraEdadCartera(Cl_VariablesGlobales.EmpresaActual, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Forma.FechaCorte.Text, "*", 0, 1)
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGrupoReporte)

        StrCondicion = "Where TblCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrCondicion += "And TblCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        StrCondicion += "And TblCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        If Forma.ChkFiltro2.Checked = False Then
            StrCondicion += "And TblCartera.IntSaldoF <> 0" & vbCrLf
        End If

        Select Case Forma.CboPostFechados1.Text
            Case "Solo PostF"
                StrCondicion += "And TblCartera.strPrefijo='P'" & vbCrLf
            Case "No Incluye"
                StrCondicion += "And TblCartera.strPrefijo<>'P'" & vbCrLf
        End Select
        'If PDocPago.BolRelacion Then
        ' StrCondicion += " And TblDocPagos.DatFecha <= '" & Forma.FechaCorte.EditValue & "'"
        ' End If

        If Forma.Permisos.Gestion.Tag = False Then
            If Cl_FuncionesBD.GetEmpresaCampoInteger("IntDocConsultaXUsuario") = 1 Then
                StrCondicion += "And TblDocumentos.StrDVendedor = '" & Cl_FuncionesBD.GetUsuarioCampoString(Cl_VariablesGlobales.Usuario.Usuario, "StrVendedor") & "'" & vbCrLf
            End If
        End If


        StrCondicion += Cl_FuncionesBD.GetCondRadioG(Forma.RgrTipoCartera, "TblCartera.IntTransaccion") & vbCrLf
        StrCondicion += Forma.GrupoReporte.GetCondicion() & vbCrLf





        Strsql = "SELECT  TblCartera.IntEmpresa" & vbCrLf

        Strsql += ",Sum(TblCartera.IntSaldoI) / " & IntExpresado & " as SaldoI" & vbCrLf
        Strsql += ",Sum(TblCartera.IntIngresos) / " & IntExpresado & " as Entradas" & vbCrLf
        Strsql += ",Sum(TblCartera.IntPagos) / " & IntExpresado & " as Salidas" & vbCrLf
        Strsql += ",Sum(TblCartera.IntSaldoF) / " & IntExpresado & " as Saldof" & vbCrLf
        Strsql += ",Sum(TblCartera.IntVrDocumento) as ValorDocumento" & vbCrLf




        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

        Strsql += " FROM QryCartera as TblCartera "
        Strsql += " INNER JOIN TblDocumentos ON TblCartera.IntEmpresa = TblDocumentos.IntEmpresa and TblCartera.IntTransaccion = TblDocumentos.IntTransaccion and  TblCartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion
        Strsql += "GROUP BY TblCartera.IntEmpresa"
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf



        Return Strsql

    End Function
    Private Sub LlenarCamposGrupoMovimiento(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Pago"
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), "", "Espacio2" & PintNivel, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(5), "", "Espacio1" & PintNivel, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

            Case "Documento", "Cuota", "Tipo"

                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(5), "", "Espacio1" & PintNivel, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

            Case Else

                Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End Select
        If StrCampo <> "Pago" Then
            Informe.LlenarArr(VCampos(6), "SaldoI", "SaldoI" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(7), "Entradas", "Entradas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(8), "Salidas", "Salidas" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(9), "SaldoF", "SaldoF" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If

        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub

    Public Sub GenerarInformeLote(ByVal Pdestino As Integer, ByVal PMostrardialogo As Boolean, ByVal PImpLote As Boolean)
        Dim sql As String = ""
        Dim UltSecc As Byte = 0
        Dim PstrCaracteristicas As String = ""
        Dim cmd As New Cl_EjecutarSQL(1)
        Dim Fuente As String = Cl_FuncionesBD.GetEmpresaCampoString("StrFuenteNombre")
        Dim Tamano As Double = Cl_FuncionesBD.GetEmpresaCampoDouble("StrFuenteTamano")
        Dim Strsql As String

        Forma.GrupoReporte.GetParametros()

        Dim Informe As New Cl_Informes(Forma)

        Try
            PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual

            Select Case Forma.Informe.CboInforme.Text
                Case "Extracto"

                    Dim CmdEmp As New Cl_EjecutarSQL(1)
                    Dim LectorEmp As New DataTable
                    Dim J As Integer
                    Dim Tercero As String
                    Dim Envio As Integer


                    Strsql = "select Distinct tercero,Nombre,Mail from (" & SqlCarteraXEdades("", Forma.GrupoReporte) & ") T"
                    Select Case Pdestino
                        Case 2
                            Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Documentos ... " & vbCrLf
                        Case 3
                            Cl_FuncionesBD.ValidaEmail(Strsql, 1)
                            Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Mensajes ... " & vbCrLf
                            TituloMensajeEmail = Cl_FuncionesBD.GetCampoTablaString("TblPlantillaCorreo", "StrTitulo", " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & " And IntTipoPlantilla = 2")
                            CuerpoMensaje = Cl_FuncionesBD.GetCampoTablaString("TblPlantillaCorreo", "StrMensaje", " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & " And IntTipoPlantilla = 2")
                    End Select

                    Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

                    LectorEmp = CmdEmp.SelectSqlDataSet(Strsql, "TB1").Tables(0)
                    Envio = Cl_FuncionesBD.GetCorreoEnvio
                    For J = 0 To LectorEmp.Rows.Count - 1
                        Tercero = LectorEmp.Rows(J)("Tercero")
                        ImprimirCarteraXEdades(Tercero, Forma.GrupoReporte, Fuente, Tamano, 2, Pdestino, PMostrardialogo, PImpLote, Envio)
                    Next J
                    Informe.FinalizaImpresionLote(Pdestino, Envio)
                Case Else
                    Cl_FuncionesForms.NoCampo()
            End Select
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    ''' <summary>
    ''' Imprimer el informe de Actas de Reemboso Costos Reembolsables
    ''' </summary>
    ''' <param name="PGrupoReporte">Grupo Reporte</param>
    ''' <param name="PFuente">Fuente</param>
    ''' <param name="PTamano">Tamaño</param>
    ''' <remarks></remarks>
    Private Sub ImprimirActaReembolso(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String = String.Empty
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable()

        Dim VCampos(16) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 20)
        Informe.SetAnchoCampo(VCampos, 2, 40)
        Informe.SetAnchoCampo(VCampos, 3, 70)
        Informe.SetAnchoCampo(VCampos, 4, 200)
        Informe.SetAnchoCampo(VCampos, 5, 70)
        Informe.SetAnchoCampo(VCampos, 6, 200)
        Informe.SetAnchoCampo(VCampos, 7, 40)
        Informe.SetAnchoCampo(VCampos, 8, 95)
        Informe.SetAnchoCampo(VCampos, 9, 95)
        Informe.SetAnchoCampo(VCampos, 10, 80)
        Informe.SetAnchoCampo(VCampos, 11, 80)
        Informe.SetAnchoCampo(VCampos, 12, 80)
        Informe.SetAnchoCampo(VCampos, 13, 68)
        Informe.SetAnchoCampo(VCampos, 14, 60)
        Informe.SetAnchoCampo(VCampos, 15, 60)
        Informe.SetAnchoCampo(VCampos, 16, 90)

        TotalCuadre = 0

        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 2
                PstrCaracteristicas += "  Fecha  " & Forma.Intervalo.FechaI.EditValue
            Case 1
                PstrCaracteristicas += "  Entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
        End Select

        If IntExpresado > 1 Then
            PstrCaracteristicas += "  Expresado en  " & Forma.ExpresadoEn.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme("", PstrInforme)

        Informe.Horizontal(True)
        'propiedad para cambiar el tamaño de la hoja
        Informe.Inf.PaperKind = Drawing.Printing.PaperKind.Legal
        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82

        Informe.LlenarArr(VCampos(1), "TR", "tr", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DOC", "DOC", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "FECHA", "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "BENEFICIARIO", "BENEFICIARIO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "NIT", "NITT", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "CONCEPTO", "CONCEPTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "DOC/FAC", "FACTURA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "VlrTOTAL", "VlrTOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "VlrBRUTO", "VlrBRUTO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), "VlrIVA", "VlrIVA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(11), "ANTICIPOS", "ANTICIPOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(12), "RETENIDO", "RETENIDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(13), "RETEFTE", "RETEFTE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(14), "RETEIVA", "RETEIVA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(15), "RETEICA", "RETEICA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(16), "VlrPAGO", "Pago", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)

        Array.Resize(Informe.ACampos, 0)
        Dim PLineaI As Integer
        Dim PLineaF As Integer

        ImprimirAREgresos(Informe, PFuente, PTamano, VCampos)
        PLineaI = PintArr + 30
        PagosActas(Informe, PFuente, PTamano, PLineaI)
        PLineaF = PintArr
        ImprimirObra(Informe, PFuente, PTamano, PLineaI)
        PLineaI = PLineaF + 30
        LineaTotal(Informe, PFuente, PTamano, PLineaI)

        Informe.CrearTotal("Total", 0, Informe.ACampos)


        Informe.MostrarInformeScript()
    End Sub
    Private Sub ImprimirObra(ByRef Informe As Cl_Informes, ByRef PFuente As String, ByRef PTamano As Double, ByVal PInicia As Integer)

        Dim StrSql As String
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable()
        Dim VCampos(2) As Cl_VariablesGlobales.CamposInf
        Dim j As Integer
        Dim PbolNegrilla As Boolean
        Dim Pborde As Integer

        VCampos(1).Izquierda = 745
        VCampos(1).Ancho = 300
        Informe.SetAnchoCampo(VCampos, 2, 300)


        StrSql = SqlCCOSTO(Forma.GrupoReporte)
        PbolNegrilla = False
        PintArr = PInicia
        ImprimirLinea(Informe, PFuente, PTamano, "OBRA", VCampos(1).Izquierda, 600)
        Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
        Informe.LlenarArr(VCampos(1), "CLIENTE", "CLIENTE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "OBRA", "OBRA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        IncLinea(1)



        For j = 0 To Lector.Rows.Count - 1
            Informe.LlenarArr(VCampos(1), Lector.Rows(j)("tercero"), "tercero" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), Lector.Rows(j)(2), "StrDescripcion" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            IncLinea(1)
        Next




    End Sub
    ''' <summary>
    ''' crea 
    ''' </summary>
    ''' <param name="Informe"></param>
    ''' <param name="PFuente"></param>
    ''' <param name="PTamano"></param>
    ''' <param name="PInicia"></param>
    Private Sub LineaTotal(ByRef Informe As Cl_Informes, ByRef PFuente As String, ByRef PTamano As Double, ByVal PInicia As Integer)

        Dim StrSql As String
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable()
        Dim VCampos(2) As Cl_VariablesGlobales.CamposInf
        Dim PbolNegrilla As Boolean
        Dim Pborde As Integer

        VCampos(1).Izquierda = 0
        VCampos(1).Ancho = 300
        Informe.SetAnchoCampo(VCampos, 2, 300)


        StrSql = SqlCCOSTO(Forma.GrupoReporte)
        PbolNegrilla = False
        PintArr = PInicia


        Informe.LlenarArr(VCampos(1), "DISPONIBLE", "DISPONIBLE", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        IncLinea(1)

        Informe.LlenarArr(VCampos(1), Format(TotalCuadre, "#,###"), "Cuadre", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        IncLinea(1)





    End Sub
    ''' <summary>
    ''' Obtiene la informeción del Centro de Costo
    ''' </summary>
    ''' <param name="PGruponivel">Grupo nivel</param>
    ''' <returns>Consulta de SQL</returns>
    ''' <remarks></remarks>
    Public Function SqlCCOSTO(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        EvaluarListas(PGruponivel)

        StrCondicion = Forma.GrupoReporte.GetCondicion

        Strsql = "SELECT TblTerceros.StrNombre as tercero" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblDocParametro1 " & vbCrLf
        Strsql += "INNER JOIN TblTerceros  ON TblDocParametro1.StrTercero = TblTerceros.StrIdTercero" & vbCrLf

        Strsql += StrCondicion & vbCrLf


        Return Strsql

    End Function
    ''' <summary>
    ''' Obtiene la consuta de los Egresos
    ''' </summary>
    ''' <param name="PGruponivel">Grupo nivel</param>
    ''' <returns>Consulta SQL</returns>
    ''' <remarks></remarks>
    Public Function SqlActaReembolso(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        EvaluarListas(PGruponivel)

        StrCondicion = " Where TblDocPagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrCondicion += " And IntTipoPago=2 " & vbCrLf

        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 0
                StrCondicion += "And TblDocPagos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                StrCondicion += "And TblDocPagos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Case 1
                StrCondicion += "And TblDocPagos.DatFecha >= '" & Forma.Intervalo.FechaI.Text & "'"
                StrCondicion += "And TblDocPagos.DatFecha <= '" & Forma.Intervalo.FechaF.Text & "'"
            Case 2
                StrCondicion += "And TblDocPagos.DatFecha = '" & Forma.Intervalo.FechaI.Text & "'"

        End Select

        StrCondicion += Forma.GrupoReporte.GetCondicion

        Strsql = "SELECT TblDocPagos.datfecha as Fecha" & vbCrLf
        Strsql += ",TblDocPagos.IntTipoRecibo As Tr" & vbCrLf
        Strsql += ",TblDocPagos.IntRecibo As Doc" & vbCrLf
        Strsql += ",TblDetallePagos.StrTercero as Nit" & vbCrLf
        Strsql += ",TblTerceros.StrNombre AS Nom" & vbCrLf
        Strsql += ",TblDetallePagos.StrDetalle as Concepto" & vbCrLf

        Strsql += ",(TblDocumentos.IntSubtotal +TblDocumentos.IntValorPar1 +TblDocumentos.IntIva ) as 'VlrTotal'" & vbCrLf
        Strsql += ",TblDocumentos.IntSubtotal as 'VlrBruto'" & vbCrLf
        Strsql += ",TblDocumentos.IntIva as 'IVA'" & vbCrLf
        Strsql += ",TblDocumentos.IntRetFte AS 'ReteFte'" & vbCrLf
        Strsql += ",TblDocumentos.IntRetIva AS 'ReteIva'" & vbCrLf
        Strsql += ",TblDetallePagos.IntPago AS 'Pago'" & vbCrLf
        Strsql += ",TblDetallePagos.IntDocRef as Factura" & vbCrLf
        Strsql += ",TblDocumentos.IntRetIca AS ReteIca " & vbCrLf
        Strsql += ",TblDocumentos.IntValorPar1 AS Anticipo " & vbCrLf
        Strsql += ",TblDocumentos.IntValorPar2 AS Retenido " & vbCrLf
        'Strsql += ",CASE WHEN TblConceptosPago.IntTipoConcepto = 6 THEN TblDetallePagos.IntPago ELSE 0 END AS 'ReteIca'" & vbCrLf
        'Strsql += ",CASE WHEN TblConceptosPago.IntTipoConcepto = 8 THEN TblDetallePagos.IntPago ELSE 0 END AS Anticipo" & vbCrLf
        'Strsql += ",CASE WHEN TblConceptosPago.IntTipoConcepto = 9 THEN TblDetallePagos.IntPago ELSE 0 END AS Retenido " & vbCrLf

        Strsql += "FROM TblDocPagos " & vbCrLf
        Strsql += "INNER JOIN TblDetallePagos ON TblDocPagos.IntEmpresa = TblDetallePagos.IntEmpresa AND TblDocPagos.IntTipoRecibo = TblDetallePagos.IntTipoRecibo AND TblDocPagos.IntRecibo = TblDetallePagos.IntRecibo" & vbCrLf
        Strsql += "INNER JOIN TblDocParametro1 ON TblDocPagos.StrParametroDoc = TblDocParametro1.StrIdCodigo" & vbCrLf
        Strsql += "INNER JOIN TblTerceros ON TblDetallePagos.StrTercero = TblTerceros.StrIdTercero " & vbCrLf
        Strsql += "LEFT JOIN TblDocumentos ON TblDetallePagos.IntEmpresa = TblDocumentos.IntEmpresa AND TblDetallePagos.IntTransaccion = TblDocumentos.IntTransaccion AND TblDetallePagos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
        Strsql += "INNER JOIN TblTransacciones ON TblDocPagos.IntEmpresa = TblTransacciones.IntEmpresa AND TblDocPagos.IntTipoRecibo = TblTransacciones.IntidTransaccion" & vbCrLf
        Strsql += "INNER JOIN TblConceptosPago ON TblDetallePagos.StrConcepto = TblConceptosPago.StrIdConceptoPago" & vbCrLf
        Strsql += StrCondicion & vbCrLf

        Return Strsql

    End Function
    ''' <summary>
    ''' Obtiene la consulta de los Egresos sin tener en cuanta los filtros de fechas
    ''' </summary>
    ''' <param name="PGruponivel">Grupo nivel</param>
    ''' <returns>Consulta SQL</returns>
    ''' <remarks></remarks>
    Public Function SqlConsolidado(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        EvaluarListas(PGruponivel)

        StrCondicion = " Where TblDocPagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrCondicion += " And IntTipoPago=2 " & vbCrLf


        StrCondicion += Forma.GrupoReporte.GetCondicion

        Strsql = "Select Sum(VlrBruto + Anticipo +IVA) as VlrTotal" & vbCrLf
        Strsql += ", Sum(VlrBruto) as VlrBruto" & vbCrLf
        Strsql += ", Sum(IVA) as IVA" & vbCrLf
        Strsql += ", Sum(ReteFte) as ReteFte" & vbCrLf
        Strsql += ", Sum(ReteIva) as ReteIva" & vbCrLf
        Strsql += ", Sum(Pago) as Pago" & vbCrLf
        Strsql += ", Sum(ReteIca) as ReteIca" & vbCrLf
        Strsql += ", Sum(Anticipo) as Anticipo" & vbCrLf
        Strsql += ", Sum(Retenido) as Retenido" & vbCrLf
        Strsql += "from (" & vbCrLf

        Strsql += "SELECT TblDocumentos.Inttotal as 'VlrTotal'" & vbCrLf
        Strsql += ",TblDocumentos.IntSubtotal as 'VlrBruto'" & vbCrLf
        Strsql += ",TblDocumentos.IntIva as 'IVA'" & vbCrLf
        Strsql += ",TblDocumentos.IntRetFte AS 'ReteFte'" & vbCrLf
        Strsql += ",TblDocumentos.IntRetIva AS 'ReteIva'" & vbCrLf
        Strsql += ",0 AS 'Pago'" & vbCrLf
        Strsql += ",TblDocumentos.IntRetIca AS ReteIca " & vbCrLf
        Strsql += ",TblDocumentos.IntValorPar1 AS Anticipo " & vbCrLf
        Strsql += ",TblDocumentos.IntValorPar2 AS Retenido " & vbCrLf
        Strsql += "FROM TblDocPagos " & vbCrLf
        Strsql += "INNER JOIN TblDetallePagos ON TblDocPagos.IntEmpresa = TblDetallePagos.IntEmpresa AND TblDocPagos.IntTipoRecibo = TblDetallePagos.IntTipoRecibo AND TblDocPagos.IntRecibo = TblDetallePagos.IntRecibo" & vbCrLf
        Strsql += "INNER JOIN TblDocParametro1 ON TblDocPagos.StrParametroDoc = TblDocParametro1.StrIdCodigo" & vbCrLf
        Strsql += "INNER JOIN TblTerceros ON TblDocPagos.StrTercero = TblTerceros.StrIdTercero AND TblDetallePagos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
        Strsql += "INNER JOIN TblTerceros as TerceroDocParametro ON TblDocParametro1.StrTercero = TerceroDocParametro.StrIdTercero" & vbCrLf
        Strsql += "LEFT JOIN TblDocumentos ON TblDetallePagos.IntEmpresa = TblDocumentos.IntEmpresa AND TblDetallePagos.IntTransaccion = TblDocumentos.IntTransaccion AND TblDetallePagos.IntDocumento = TblDocumentos.IntDocumento AND TblTerceros.StrIdTercero = TblDocumentos.StrTercero" & vbCrLf
        Strsql += "INNER JOIN TblTransacciones ON TblDocPagos.IntEmpresa = TblTransacciones.IntEmpresa AND TblDocPagos.IntTipoRecibo = TblTransacciones.IntidTransaccion" & vbCrLf
        Strsql += "INNER JOIN TblConceptosPago ON TblDetallePagos.StrConcepto = TblConceptosPago.StrIdConceptoPago" & vbCrLf
        Strsql += StrCondicion & vbCrLf

        Strsql += "Union All" & vbCrLf

        Strsql += "SELECT 0 as 'VlrTotal'" & vbCrLf
        Strsql += ",0 as 'VlrBruto'" & vbCrLf
        Strsql += ",0 as 'IVA'" & vbCrLf
        Strsql += ",0 AS 'ReteFte'" & vbCrLf
        Strsql += ",0 AS 'ReteIva'" & vbCrLf
        Strsql += ",TblDocPagos.IntPago AS 'Pago'" & vbCrLf
        Strsql += ",0 AS 'ReteIca'" & vbCrLf
        Strsql += ",0 AS Anticipo" & vbCrLf
        Strsql += ",0 AS Retenido " & vbCrLf
        Strsql += "FROM TblDocPagos " & vbCrLf
        Strsql += "INNER JOIN TblDocParametro1 ON TblDocPagos.StrParametroDoc = TblDocParametro1.StrIdCodigo" & vbCrLf
        Strsql += "INNER JOIN TblTransacciones ON TblDocPagos.IntEmpresa = TblTransacciones.IntEmpresa AND TblDocPagos.IntTipoRecibo = TblTransacciones.IntidTransaccion" & vbCrLf

        Strsql += StrCondicion & vbCrLf
        Strsql += ")"
        Strsql += "Total " & vbCrLf


        Return Strsql

    End Function
    ''' <summary>
    ''' Obtiene todos los anticipos realizados al centro de costo
    ''' </summary>
    ''' <param name="PGruponivel">Grupo nivel</param>
    ''' <returns>Consulta SQL</returns>
    ''' <remarks></remarks>
    Public Function SqlPagosActas(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        EvaluarListas(PGruponivel)

        StrCondicion = " Where TblDocPagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrCondicion += " And IntTipoPago=1 " & vbCrLf


        StrCondicion += Forma.GrupoReporte.GetCondicion

        Strsql = "SELECT TblDocPagos.IntTipoRecibo As tr" & vbCrLf
        Strsql += ",TblDocPagos.IntRecibo as doc" & vbCrLf
        Strsql += ",TblDocPagos.intpago as 'VlrTotal'" & vbCrLf
        Strsql += ",TblDocPagos.DatFecha as fecha" & vbCrLf
        Strsql += "FROM TblDocPagos " & vbCrLf
        Strsql += "INNER JOIN TblDetallePagos ON TblDocPagos.IntEmpresa = TblDetallePagos.IntEmpresa AND TblDocPagos.IntTipoRecibo = TblDetallePagos.IntTipoRecibo AND TblDocPagos.IntRecibo = TblDetallePagos.IntRecibo" & vbCrLf
        Strsql += "INNER JOIN TblDocParametro1 ON TblDocPagos.StrParametroDoc = TblDocParametro1.StrIdCodigo" & vbCrLf
        Strsql += "INNER JOIN TblTransacciones ON TblDocPagos.IntEmpresa = TblTransacciones.IntEmpresa AND TblDocPagos.IntTipoRecibo = TblTransacciones.IntidTransaccion" & vbCrLf

        Strsql += StrCondicion & vbCrLf


        Return Strsql

    End Function
    ''' <summary>
    ''' Obtiene los documentos realiacionados a los egresos.
    ''' </summary>
    ''' <param name="PGruponivel">Grupo nivel</param>
    ''' <returns>Consulta SQL</returns>
    ''' <remarks></remarks>
    Public Function SqlARDoc(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        EvaluarListas(PGruponivel)

        StrCondicion = " Where TblDocPagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrCondicion += " And IntTipoPago=2 " & vbCrLf

        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 0
                StrCondicion += "And TblDocPagos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                StrCondicion += "And TblDocPagos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Case 1
                StrCondicion += "And TblDocPagos.DatFecha >= '" & Forma.Intervalo.FechaI.Text & "'"
                StrCondicion += "And TblDocPagos.DatFecha <= '" & Forma.Intervalo.FechaF.Text & "'"
            Case 2
                StrCondicion += "And TblDocPagos.DatFecha = '" & Forma.Intervalo.FechaI.Text & "'"

        End Select

        StrCondicion += Forma.GrupoReporte.GetCondicion

        Strsql = "SELECT distinct TblDocPagos.IntTipoRecibo As Tr" & vbCrLf
        Strsql += ",TblDocPagos.IntRecibo As Doc" & vbCrLf
        Strsql += "FROM TblDocPagos " & vbCrLf
        Strsql += "INNER JOIN TblDetallePagos ON TblDocPagos.IntEmpresa = TblDetallePagos.IntEmpresa AND TblDocPagos.IntTipoRecibo = TblDetallePagos.IntTipoRecibo AND TblDocPagos.IntRecibo = TblDetallePagos.IntRecibo" & vbCrLf
        Strsql += "INNER JOIN TblDocParametro1 ON TblDocPagos.StrParametroDoc = TblDocParametro1.StrIdCodigo" & vbCrLf
        Strsql += "INNER JOIN TblTerceros ON TblDocPagos.StrTercero = TblTerceros.StrIdTercero AND TblDetallePagos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
        Strsql += "INNER JOIN TblTerceros as TerceroDocParametro ON TblDocParametro1.StrTercero = TerceroDocParametro.StrIdTercero" & vbCrLf
        Strsql += "INNER JOIN TblDocumentos ON TblDetallePagos.IntEmpresa = TblDocumentos.IntEmpresa AND TblDetallePagos.IntTransaccion = TblDocumentos.IntTransaccion AND TblDetallePagos.IntDocumento = TblDocumentos.IntDocumento AND TblTerceros.StrIdTercero = TblDocumentos.StrTercero" & vbCrLf
        Strsql += "INNER JOIN TblTransacciones ON TblDocPagos.IntEmpresa = TblTransacciones.IntEmpresa AND TblDocPagos.IntTipoRecibo = TblTransacciones.IntidTransaccion" & vbCrLf
        Strsql += "INNER JOIN TblConceptosPago ON TblDetallePagos.StrConcepto = TblConceptosPago.StrIdConceptoPago" & vbCrLf

        Strsql += StrCondicion & vbCrLf


        Return Strsql
    End Function
    ''' <summary>
    ''' Obtiene los documentos referencia
    ''' </summary>
    ''' <param name="PTransaccion">Transacción</param>
    ''' <param name="PDocumento">Documento</param>
    ''' <returns>Consulta SQL</returns>
    ''' <remarks></remarks>
    Public Function SqlARRef(PTransaccion As String, PDocumento As Long) As String
        Dim Strsql As String
        Dim StrCondicion As String


        StrCondicion = " Where TblDocPagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrCondicion += " And TblDocPagos.IntTipoRecibo = '" & PTransaccion & "'" & vbCrLf
        StrCondicion += " And TblDocPagos.IntRecibo = " & PDocumento & vbCrLf


        Strsql = "SELECT Distinct TblDetallePagos.IntDocRef as ref" & vbCrLf

        Strsql += "FROM TblDocPagos " & vbCrLf
        Strsql += "INNER JOIN TblDetallePagos ON TblDocPagos.IntEmpresa = TblDetallePagos.IntEmpresa AND TblDocPagos.IntTipoRecibo = TblDetallePagos.IntTipoRecibo AND TblDocPagos.IntRecibo = TblDetallePagos.IntRecibo" & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Return Strsql
    End Function
    ''' <summary>
    ''' Llena los campos del encabezado del informe
    ''' </summary>
    ''' <param name="Informe">Informe</param>
    ''' <param name="PGruposReporte">Grupos Reporte</param>
    ''' <param name="PintNivel">Nivel</param>
    ''' <param name="PintArr">Arr</param>
    ''' <param name="PintAlto">Alto</param>
    ''' <param name="Pfuente">Fuente</param>
    ''' <param name="Ptamano">Tamaño</param>
    ''' <param name="VCampos">Campos</param>
    ''' <remarks></remarks>
    Private Sub LlenarCamposGrupoActaReembolso(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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


        Informe.LlenarArr(VCampos(1), "tercero", "tercero" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub
    Private Sub IncLinea(PLineas As Integer)
        PintArr = PintArr + (15 * PLineas)
    End Sub
    Private Sub ImprimirLinea(ByRef Informe As Cl_Informes, ByRef PFuente As String, ByRef PTamano As Double, PTexto As String, PIzquierda As Integer, Pancho As Integer)

        Dim VCampos(1) As Cl_VariablesGlobales.CamposInf
        VCampos(1).Izquierda = PIzquierda
        VCampos(1).Ancho = Pancho

        Informe.LlenarArr(VCampos(1), PTexto, PTexto & PintArr, PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        IncLinea(1)
    End Sub
    ''' <summary>
    ''' Obtiene todos los Egresos asociados al Centro de Costo
    ''' </summary>
    ''' <param name="Informe">Informe</param>
    ''' <param name="PFuente">Fuente</param>
    ''' <param name="PTamano">Tamaño</param>
    ''' <remarks></remarks>
    Private Sub ImprimirAREgresos(ByRef Informe As Cl_Informes, ByRef PFuente As String, ByRef PTamano As Double, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)

        Dim StrSql As String
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim PbolNegrilla As Boolean
        Dim Pborde As Integer
        Dim TotalVal As Double
        Dim j As Integer
        'Dim VCampos(16) As Cl_VariablesGlobales.CamposInf

        'Informe.SetAnchoCampo(VCampos, 1, 40)
        'Informe.SetAnchoCampo(VCampos, 2, 40)
        'Informe.SetAnchoCampo(VCampos, 3, 70)
        'Informe.SetAnchoCampo(VCampos, 4, 70)
        'Informe.SetAnchoCampo(VCampos, 5, 70)
        'Informe.SetAnchoCampo(VCampos, 6, 80)
        'Informe.SetAnchoCampo(VCampos, 7, 60)
        'Informe.SetAnchoCampo(VCampos, 8, 70)
        'Informe.SetAnchoCampo(VCampos, 9, 70)
        'Informe.SetAnchoCampo(VCampos, 10, 70)
        'Informe.SetAnchoCampo(VCampos, 11, 70)
        'Informe.SetAnchoCampo(VCampos, 12, 70)
        'Informe.SetAnchoCampo(VCampos, 13, 70)
        'Informe.SetAnchoCampo(VCampos, 14, 70)
        'Informe.SetAnchoCampo(VCampos, 15, 70)
        'Informe.SetAnchoCampo(VCampos, 16, 70)

        Dim val As Double
        Dim total As Double
        Dim iva As Double
        Dim Totaliva As Double
        Dim valBruto As Double
        Dim totalBruto As Double
        Dim Anti As Double
        Dim totalAnti As Double
        Dim Retenido As Double
        Dim totalRetenido As Double
        Dim Retefte As Double
        Dim totalRetefte As Double
        Dim ReteIva As Double
        Dim totalReteIva As Double
        Dim ReteIca As Double
        Dim totalReteIca As Double
        Dim Pago As Double
        Dim totalPago As Double
        TotalVal = 0
        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 0
        StrSql = SqlActaReembolso(Forma.GrupoReporte)
        PbolNegrilla = False
        'IncLinea(2)
        Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)

        'Informe.LlenarArr(VCampos(1), "TR", "tr", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(2), "DOC", "DOC", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(3), "FECHA", "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(4), "BENEFICIARIO", "BENEFICIARIO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(5), "NIT", "NIT", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(6), "CONCEPTO", "CONCEPTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(7), "DOC/FAC", "FACTURA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(8), "VlrTOTAL", "VlrTOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(9), "VlrBRUTO", "VlrBRUTO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(10), "VlrIVA", "VlrIVA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(11), "ANTICIPOS", "ANTICIPOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(12), "RETENIDO", "RETENIDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(13), "RETEFTE", "RETEFTE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(14), "RETEIVA", "RETEIVA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(15), "RETEICA", "RETEICA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(16), "VlrPAGO", "Pago", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        For j = 0 To Lector.Rows.Count - 1
            Try
                If j = 0 Then
                    'PintArr = PintArr + 20
                Else
                    'PintArr = PintArr - 3
                End If

                Try
                    val = Lector.Rows(j)("VlrTOTAL")
                Catch ex As Exception
                    val = 0
                End Try
                total += val

                Try
                    valBruto = Lector.Rows(j)("VlrBRUTO")
                Catch ex As Exception
                    valBruto = 0
                End Try
                totalBruto += valBruto
                Try
                    iva = Lector.Rows(j)("IVA")
                Catch ex As Exception
                    iva = 0
                End Try
                Totaliva += iva
                Try
                    Anti = Lector.Rows(j)("Anticipo")
                Catch ex As Exception
                    Anti = 0
                End Try
                totalAnti += Anti
                Try
                    Retenido = Lector.Rows(j)("RETENIDO")
                Catch ex As Exception
                    Retenido = 0
                End Try
                totalRetenido += Retenido
                Try
                    Retefte = Lector.Rows(j)("RETEFTE")
                Catch ex As Exception
                    Retefte = 0
                End Try
                totalRetefte += Retefte
                Try
                    ReteIva = Lector.Rows(j)("RETEIVA")
                Catch ex As Exception
                    ReteIva = 0
                End Try
                totalReteIva += ReteIva
                Try
                    ReteIca = Lector.Rows(j)("RETEICA")
                Catch ex As Exception
                    ReteIca = 0
                End Try
                totalReteIca += ReteIca
                Try
                    Pago = Lector.Rows(j)("Pago")
                Catch ex As Exception
                    Pago = 0
                End Try
                totalPago += Pago
                Informe.LlenarArr(VCampos(1), Lector.Rows(j)("Tr"), "cod" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), Lector.Rows(j)("Doc"), "des" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), Lector.Rows(j)("Fecha"), "Fecha" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), Lector.Rows(j)("Nom"), "nom1" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(5), Lector.Rows(j)("Nit"), "nit" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(6), Lector.Rows(j)("Concepto").ToString(), "concepto1" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
                Informe.LlenarArr(VCampos(7), Lector.Rows(j)("Factura").ToString(), "factura1" & j, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(8), Format(val, "#,##0"), "Campo1" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                Informe.LlenarArr(VCampos(9), Format(valBruto, "#,##0"), "Campo2" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                Informe.LlenarArr(VCampos(10), Format(iva, "#,##0"), "Campo3" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                Informe.LlenarArr(VCampos(11), Format(Anti, "#,##0"), "Campo4" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                Informe.LlenarArr(VCampos(12), Format(Retenido, "#,##0"), "Campo5" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                Informe.LlenarArr(VCampos(13), Format(Retefte, "#,##0"), "Campo6" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                Informe.LlenarArr(VCampos(14), Format(ReteIva, "#,##0"), "Campo7" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                Informe.LlenarArr(VCampos(15), Format(ReteIca, "#,##0"), "Campo8" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                Informe.LlenarArr(VCampos(16), Format(Pago, "#,##0"), "Campo9" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

                IncLinea(1)
            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)
            End Try
        Next j
        IncLinea(1)
        PbolNegrilla = True
        Informe.LlenarArr(VCampos(6), "TOTAL", "T1T", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), Format(total, "#,##0"), "total3", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), Format(totalBruto, "#,##0"), "totalBruto", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), Format(Totaliva, "#,##0"), "totalIva", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(11), Format(totalAnti, "#,##0"), "totalAnti", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(12), Format(totalRetenido, "#,##0"), "totalRetenido", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(13), Format(totalRetefte, "#,##0"), "totalRetefte", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(14), Format(totalReteIva, "#,##0"), "totalReteIva", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(15), Format(totalReteIca, "#,##0"), "totalReteIca", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(16), Format(totalPago, "#,##0"), "", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        Cmd = New Cl_EjecutarSQL(1)
        Lector = New DataTable()
        Lector = Cmd.SelectSqlDataSet(SqlConsolidado(Forma.GrupoReporte), "TB1").Tables(0)

        For j = 0 To Lector.Rows.Count - 1
            Try
                PintArr = PintArr + 15
                Try
                    val = Lector.Rows(j)("VlrTOTAL")
                Catch ex As Exception
                    val = 0
                End Try
                Try
                    valBruto = Lector.Rows(j)("VlrBRUTO")
                Catch ex As Exception
                    valBruto = 0
                End Try
                Try
                    iva = Lector.Rows(j)("IVA")
                Catch ex As Exception
                    iva = 0
                End Try
                Try
                    Anti = Lector.Rows(j)("Anticipo")
                Catch ex As Exception
                    Anti = 0
                End Try
                Try
                    Retenido = Lector.Rows(j)("RETENIDO")
                Catch ex As Exception
                    Retenido = 0
                End Try
                Try
                    Retefte = Lector.Rows(j)("RETEFTE")
                Catch ex As Exception
                    Retefte = 0
                End Try
                Try
                    ReteIva = Lector.Rows(j)("RETEIVA")
                Catch ex As Exception
                    ReteIva = 0
                End Try
                Try
                    ReteIca = Lector.Rows(j)("RETEICA")
                Catch ex As Exception
                    ReteIca = 0
                End Try
                Try
                    Pago = Lector.Rows(j)("Pago")
                Catch ex As Exception
                    Pago = 0
                End Try
                IncLinea(2)
                Informe.LlenarArr(VCampos(2), "ACTA ", "CampD1" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), "NÚMERO", "Camp3D" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), Forma.TxtNumActa.Text, "CampD3" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                Informe.LlenarArr(VCampos(6), "ACUMULADO", "ValorD22" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(8), Format(val, "#,##0"), "CampDo" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, False, 28, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(9), Format(valBruto, "#,##0"), "CampDo1" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, False, 28, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                Informe.LlenarArr(VCampos(10), Format(iva, "#,##0"), j & "CampDo2", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, False, 28, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                Informe.LlenarArr(VCampos(11), Format(Anti, "#,##0"), j & "CampDo3", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, False, 28, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                Informe.LlenarArr(VCampos(12), Format(Retenido, "#,##0"), j & "CampDo4", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, False, 28, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                Informe.LlenarArr(VCampos(13), Format(Retefte, "#,##0"), j & "CampDo5", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, False, 28, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                Informe.LlenarArr(VCampos(14), Format(ReteIva, "#,##0"), j & "Campo7" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, False, 28, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                Informe.LlenarArr(VCampos(15), Format(ReteIca, "#,##0"), j & "Campo8" & j, PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, False, 28, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
                Informe.LlenarArr(VCampos(16), Format(Pago, "#,##0"), j & "CampDo6", PintArr, PintAlto, 0, 1, 1, 0, PFuente, PTamano, False, 28, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

                TotalCuadre = val
            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)
            End Try
        Next j

    End Sub
    ''' <summary>
    ''' Obtiene todos los documentos Anticiopos realizados al centro de costo
    ''' </summary>
    ''' <param name="Informe">Informe</param>
    ''' <param name="PFuente">Fuente</param>
    ''' <param name="PTamano">Tamaño</param>
    ''' <param name="Pinicia">linea inicial donde muestra la información</param>
    ''' <remarks></remarks>
    Private Sub PagosActas(ByRef Informe As Cl_Informes, ByRef PFuente As String, ByRef PTamano As Double, Pinicia As Integer)

        Dim StrSql As String
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim PbolNegrilla As Boolean
        Dim Pborde As Integer
        Dim TotalVal As Double
        Dim Efectivo As Double
        Dim total As Double
        Dim j As Integer
        Dim VCampos(4) As Cl_VariablesGlobales.CamposInf
        Informe.SetAnchoCampo(VCampos, 1, 40)
        Informe.SetAnchoCampo(VCampos, 2, 40)
        Informe.SetAnchoCampo(VCampos, 3, 80)
        Informe.SetAnchoCampo(VCampos, 4, 140)
        PintArr = Pinicia
        ImprimirLinea(Informe, PFuente, PTamano, "PAGOS REALIZADOS", VCampos(1).Izquierda, 300)

        Informe.LlenarArr(VCampos(1), "TR", "tr1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DOC", "doc1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "FECHA", "facha1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "VALOR", "valor1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        TotalVal = 0
        PbolNegrilla = False
        StrSql = SqlPagosActas(Forma.GrupoReporte) & vbCrLf

        Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)

        For j = 0 To Lector.Rows.Count - 1
            Try
                If j = 0 Then
                    PintArr = PintArr + 20
                Else
                    PintArr = PintArr + 15
                End If

                Try
                    Efectivo = Lector.Rows(j)("VlrTotal")
                Catch ex As Exception
                    Efectivo = 0
                End Try
                total += Efectivo


                Informe.LlenarArr(VCampos(1), Lector.Rows(j)("tr").ToString(), "Camp1Do" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), Lector.Rows(j)("doc").ToString(), "Camp2Do" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), Lector.Rows(j)("fecha"), "Camp3Do" & j, PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), Format(Efectivo, "#,##0"), "Cam1po1" & j, PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)
            End Try
        Next j
        PintArr = PintArr + 30
        PbolNegrilla = True
        Informe.LlenarArr(VCampos(3), "TOTAL", "TOTALP", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), Format(total, "#,##0"), "Cam1poc", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        TotalCuadre += (total * -1)

    End Sub
End Class
