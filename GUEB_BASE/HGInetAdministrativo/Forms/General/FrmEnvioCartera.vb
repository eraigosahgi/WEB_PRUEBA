Imports FworkHgi
Imports System.IO
Imports FworkHgi.Cl_FuncionesTexto
Imports System.Array


Public Class FrmEnvioCartera
    Dim LECTOR As BindingSource
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    Dim Origen As Byte
    Dim TDeudor As String
    Dim Tercero As String
    Dim PTransaccion As String
    Dim Ciudad As String
    Dim Nombre As String
    Dim Documento As Long
    Dim Fecha As Date
    Dim FechaDePago As Date
    Dim Vence As Date
    Dim Valor As Double
    Dim ValorPagado As Double
    Dim Saldo As Double
    Dim Mora As Double
    Dim Cuotas As Integer
    Dim CuotasEnMora As Integer
    Dim Cuota As Integer
    Dim Dias As Integer
    Dim Novedad As String
    Dim CaracterDataCredito As String = ""
    Dim IntRegistros As Double
    Dim IntTotal As Double
    Dim IntTotalReg As Double
    Dim Prefijo As String

    Public Structure DatosPlanoProCredito

        Dim TipoReg As CampoPlano
        Dim TipoNovedad As CampoPlano
        Dim Refinanciacion As CampoPlano
        Dim FechaCorte As CampoPlano
        Dim Seccional As CampoPlano
        Dim ConsecutivoAfiliado As CampoPlano
        Dim CodigoSucursalViejo As CampoPlano
        Dim TipoDocumentoAfiliado As CampoPlano
        Dim NumeroDocumentoAfiliado As CampoPlano
        Dim CodigoSucursalNuevo As CampoPlano
        Dim TipoGarante As CampoPlano
        Dim TipoDocumentoCliente As CampoPlano
        Dim NumeroDocumentoCliente As CampoPlano
        Dim PrimerNombreCliente As CampoPlano
        Dim SegundoNombreCliente As CampoPlano
        Dim PrimerApellidoCliente As CampoPlano
        Dim SegundoApellidoCliente As CampoPlano
        Dim NombreComercial As CampoPlano
        Dim Pais As CampoPlano
        Dim Departamento As CampoPlano
        Dim Ciudad As CampoPlano
        Dim TipoDireccion As CampoPlano
        Dim Direccion As CampoPlano
        Dim TipoTelefono As CampoPlano
        Dim Telefono As CampoPlano
        Dim Extension As CampoPlano
        Dim TipoUbicacionElectronica As CampoPlano
        Dim UbicacionElectronica As CampoPlano
        Dim CupoTotal As CampoPlano
        Dim CupoUtilizado As CampoPlano
        Dim TipoDocumentoSoporteObligacion As CampoPlano
        Dim TipoContrato As CampoPlano
        Dim NumeroObligacion As CampoPlano
        Dim FechaObligacion As CampoPlano
        Dim PeriodicidadDePAgo As CampoPlano
        Dim TerminodelContrato As CampoPlano
        Dim MesesCelebrados As CampoPlano
        Dim MesesClausulaPermanencia As CampoPlano
        Dim ValorObligacion As CampoPlano
        Dim CargoFijo As CampoPlano
        Dim SaldoAFechadeCorte As CampoPlano
        Dim SaldoEnMoraAFechadeCorte As CampoPlano
        Dim CuotasPactadas As CampoPlano
        Dim CuotasPagadas As CampoPlano
        Dim CuotasEnMora As CampoPlano
        Dim MotivodePago As CampoPlano
        Dim SituacionOEstadoTitular As CampoPlano
        Dim TipoDocumentoSoporteObligacionReferenciado As CampoPlano
        Dim NumeroObligacionReferenciada As CampoPlano
        Dim NumeroDeCuota As CampoPlano
        Dim ValorCuota As CampoPlano
        Dim ValorPagado As CampoPlano
        Dim EstadoCuota As CampoPlano
        Dim DiasEnMora As CampoPlano
        Dim FechadePago As CampoPlano
        Dim FechaVencimiento As CampoPlano






        Public Sub New(ByVal PEntidad As String)
            Select Case PEntidad
                Case "EProcredito"
                    TipoReg.Tamano = 1
                    TipoNovedad.Tamano = 1
                    Refinanciacion.Tamano = 1
                    FechaCorte.Tamano = 8
                    Seccional.Tamano = 3
                    ConsecutivoAfiliado.Tamano = 5
                    ConsecutivoAfiliado.Alin = 1
                    CodigoSucursalViejo.Tamano = 5
                    CodigoSucursalViejo.Alin = 1
                    TipoDocumentoAfiliado.Tamano = 8
                    NumeroDocumentoAfiliado.Tamano = 15
                    CodigoSucursalNuevo.Tamano = 5
                    CodigoSucursalNuevo.Alin = 1
                    TipoGarante.Tamano = 8
                    TipoDocumentoCliente.Tamano = 8
                    NumeroDocumentoCliente.Tamano = 15
                    PrimerNombreCliente.Tamano = 60
                    SegundoNombreCliente.Tamano = 30
                    PrimerApellidoCliente.Tamano = 30
                    SegundoApellidoCliente.Tamano = 30
                    NombreComercial.Tamano = 60
                    Pais.Tamano = 8
                    Departamento.Tamano = 8
                    Ciudad.Tamano = 8
                    TipoDireccion.Tamano = 8
                    Direccion.Tamano = 100
                    TipoTelefono.Tamano = 8
                    Telefono.Tamano = 20
                    Telefono.Alin = 1
                    Extension.Tamano = 5
                    Extension.Alin = 1
                    TipoUbicacionElectronica.Tamano = 1
                    TipoUbicacionElectronica.Alin = 1
                    UbicacionElectronica.Tamano = 60
                    CupoTotal.Tamano = 15
                    CupoTotal.Alin = 1
                    CupoUtilizado.Tamano = 15
                    CupoUtilizado.Alin = 1
                    TipoDocumentoSoporteObligacion.Tamano = 8
                    TipoContrato.Tamano = 8
                    NumeroObligacion.Tamano = 30
                    FechaObligacion.Tamano = 8
                    PeriodicidadDePAgo.Tamano = 3
                    PeriodicidadDePAgo.Alin = 1
                    TerminodelContrato.Tamano = 1
                    MesesCelebrados.Tamano = 3
                    MesesCelebrados.Alin = 1
                    MesesClausulaPermanencia.Tamano = 3
                    MesesClausulaPermanencia.Alin = 1
                    ValorObligacion.Tamano = 15
                    ValorObligacion.Alin = 1
                    CargoFijo.Tamano = 15
                    CargoFijo.Alin = 1
                    SaldoAFechadeCorte.Tamano = 15
                    SaldoAFechadeCorte.Alin = 1
                    SaldoEnMoraAFechadeCorte.Tamano = 15
                    SaldoEnMoraAFechadeCorte.Alin = 1
                    CuotasPactadas.Tamano = 4
                    CuotasPactadas.Alin = 1
                    CuotasPagadas.Tamano = 4
                    CuotasPagadas.Alin = 1
                    CuotasEnMora.Tamano = 4
                    CuotasEnMora.Alin = 1
                    MotivodePago.Tamano = 1
                    SituacionOEstadoTitular.Tamano = 8
                    'TipoDocumentoSoporteObligacionReferenciado.Tamano = 8
                    'NumeroObligacionReferenciada.Tamano = 10





                Case "DProcredito"
                    TipoReg.Tamano = 1
                    TipoDocumentoSoporteObligacion.Tamano = 8
                    NumeroObligacion.Tamano = 30
                    NumeroDeCuota.Tamano = 4
                    ValorCuota.Tamano = 15
                    ValorCuota.Alin = 1
                    ValorPagado.Tamano = 15
                    ValorPagado.Alin = 1
                    EstadoCuota.Tamano = 8
                    DiasEnMora.Tamano = 4
                    DiasEnMora.Alin = 1
                    FechadePago.Tamano = 8
                    FechaVencimiento.Tamano = 8

            End Select
        End Sub

    End Structure
    Public Structure DatosPlanoDataCredito

        Dim RegistroInicial As CampoPlano
        Dim CodSuscriptor As CampoPlano
        Dim TipoCuenta As CampoPlano
        Dim FechaCorte As CampoPlano
        Dim AmpliacionMilenio As CampoPlano
        Dim IndMiles As CampoPlano
        Dim TipoEntrega As CampoPlano
        Dim FechaIReporte As CampoPlano
        Dim FechaFReporte As CampoPlano
        Dim IndicadorPartir As CampoPlano
        Dim Espacio1 As CampoPlano

        Dim TipoIdentificacion As CampoPlano
        Dim NumIdentificacion As CampoPlano
        Dim NumObligacion As CampoPlano
        Dim NombreTitular As CampoPlano
        Dim SituacionTitular As CampoPlano
        Dim FechaAperetura As CampoPlano
        Dim FechaVence As CampoPlano
        Dim Responsable As CampoPlano
        Dim TipoObligacion As CampoPlano
        Dim SubsidioHipotecario As CampoPlano
        Dim FechaSubsidio As CampoPlano
        Dim TerminoContrato As CampoPlano
        Dim FormaDePago As CampoPlano
        Dim PeriodicidadPago As CampoPlano
        Dim Novedad As CampoPlano
        Dim EstadoOrigenDelaCuenta As CampoPlano
        Dim FechaEstadoOrigen As CampoPlano
        Dim EstadoDeLaCuenta As CampoPlano
        Dim FechaEstadoDeLaCuenta As CampoPlano
        Dim EstadoPlastico As CampoPlano
        Dim FechaEstadoPlastico As CampoPlano
        Dim Adjetivo As CampoPlano
        Dim FechaAdjetivo As CampoPlano
        Dim ClaseTarjeta As CampoPlano
        Dim Franquicia As CampoPlano
        Dim NombreMarcaPrivada As CampoPlano
        Dim TipoMoeda As CampoPlano
        Dim TipoGarantia As CampoPlano
        Dim Calificacion As CampoPlano
        Dim ProbabilidadDeIncumplimiento As CampoPlano
        Dim EdadDeMora As CampoPlano
        Dim ValorInicial As CampoPlano
        Dim SaldoDeuda As CampoPlano
        Dim ValorDisponible As CampoPlano
        Dim ValorCuotaMensual As CampoPlano
        Dim ValorSaldoEnMora As CampoPlano
        Dim TotalCuotas As CampoPlano
        Dim CuotasCanceladas As CampoPlano
        Dim CuotasEnMora As CampoPlano
        Dim ClausulaPermanencia As CampoPlano
        Dim FechaClausulaPermanencia As CampoPlano
        Dim FechaLimitePago As CampoPlano
        Dim FechaPago As CampoPlano
        Dim OficinaRadicacion As CampoPlano
        Dim CiudadRadicacion As CampoPlano
        Dim CodDaneCiudadRadicacion As CampoPlano
        Dim CiudadResidencia As CampoPlano
        Dim CodDaneCiudadResidencia As CampoPlano
        Dim DepartamentoResidencia As CampoPlano
        Dim DireccionResidencia As CampoPlano
        Dim TelefonoResidencia As CampoPlano
        Dim CiudadLaboral As CampoPlano
        Dim CodigoDaneCiudadLaboral As CampoPlano
        Dim DepartamentoLaboral As CampoPlano
        Dim DireccionLaboral As CampoPlano
        Dim TelefonoLaboral As CampoPlano
        Dim CiudadCorrespondencia As CampoPlano
        Dim CodDaneCiudadCorrespondencia As CampoPlano
        Dim DepartamentoCorrespondencia As CampoPlano
        Dim DireccionCorrespondencia As CampoPlano
        Dim CorreoElectronico As CampoPlano
        Dim Celular As CampoPlano
        Dim SuscriptorDestino As CampoPlano
        Dim Espacio2 As CampoPlano

        Dim Identificador As CampoPlano
        Dim FechaDeProceso As CampoPlano
        Dim NroRegistros As CampoPlano
        Dim SumatoriaNovedades As CampoPlano
        Dim Espacio3 As CampoPlano








        Public Sub New(ByVal PEntidad As String)
            Select Case PEntidad
                Case "EDataCredito"
                    RegistroInicial.Tamano = 18
                    CodSuscriptor.Tamano = 6
                    CodSuscriptor.Alin = 1
                    TipoCuenta.Tamano = 2
                    TipoCuenta.Alin = 1
                    FechaCorte.Tamano = 8
                    AmpliacionMilenio.Tamano = 1
                    IndMiles.Tamano = 1
                    TipoEntrega.Tamano = 1
                    FechaIReporte.Tamano = 8
                    FechaFReporte.Tamano = 8
                    IndicadorPartir.Tamano = 1
                    Espacio1.Tamano = 746





                Case "DDatacredito"
                    TipoIdentificacion.Tamano = 1
                    NumIdentificacion.Tamano = 11
                    NumIdentificacion.Alin = 1
                    NumObligacion.Tamano = 18
                    NombreTitular.Tamano = 45
                    SituacionTitular.Tamano = 1
                    FechaAperetura.Tamano = 8
                    FechaVence.Tamano = 8
                    Responsable.Tamano = 2
                    Responsable.Alin = 1
                    TipoObligacion.Tamano = 1
                    SubsidioHipotecario.Tamano = 1
                    FechaSubsidio.Tamano = 8
                    TerminoContrato.Tamano = 1
                    FormaDePago.Tamano = 1
                    PeriodicidadPago.Tamano = 1
                    Novedad.Tamano = 2
                    Novedad.Alin = 1
                    EstadoOrigenDelaCuenta.Tamano = 1
                    FechaEstadoOrigen.Tamano = 8
                    EstadoDeLaCuenta.Tamano = 2
                    FechaEstadoDeLaCuenta.Tamano = 8
                    EstadoPlastico.Tamano = 1
                    FechaEstadoPlastico.Tamano = 8
                    Adjetivo.Tamano = 1
                    FechaAdjetivo.Tamano = 8
                    ClaseTarjeta.Tamano = 1
                    Franquicia.Tamano = 1
                    NombreMarcaPrivada.Tamano = 30
                    TipoMoeda.Tamano = 1
                    TipoGarantia.Tamano = 1
                    Calificacion.Tamano = 2
                    ProbabilidadDeIncumplimiento.Tamano = 3
                    ProbabilidadDeIncumplimiento.Alin = 1
                    EdadDeMora.Tamano = 3
                    EdadDeMora.Alin = 1
                    ValorInicial.Tamano = 11
                    ValorInicial.Alin = 1
                    SaldoDeuda.Tamano = 11
                    SaldoDeuda.Alin = 1
                    ValorDisponible.Tamano = 11
                    ValorDisponible.Alin = 1
                    ValorCuotaMensual.Tamano = 11
                    ValorCuotaMensual.Alin = 1
                    ValorSaldoEnMora.Tamano = 11
                    ValorSaldoEnMora.Alin = 1
                    TotalCuotas.Tamano = 3
                    TotalCuotas.Alin = 1
                    CuotasCanceladas.Tamano = 3
                    CuotasCanceladas.Alin = 1
                    CuotasEnMora.Tamano = 3
                    CuotasEnMora.Alin = 1
                    ClausulaPermanencia.Tamano = 3
                    ClausulaPermanencia.Alin = 1
                    FechaClausulaPermanencia.Tamano = 8
                    FechaLimitePago.Tamano = 8
                    FechaPago.Tamano = 8
                    OficinaRadicacion.Tamano = 30
                    CiudadRadicacion.Tamano = 20
                    CodDaneCiudadRadicacion.Tamano = 8
                    CiudadResidencia.Tamano = 20
                    CodDaneCiudadResidencia.Tamano = 8
                    DepartamentoResidencia.Tamano = 20
                    DireccionResidencia.Tamano = 60
                    TelefonoResidencia.Tamano = 12
                    TelefonoResidencia.Alin = 1
                    CiudadLaboral.Tamano = 20
                    CodigoDaneCiudadLaboral.Tamano = 8
                    DepartamentoLaboral.Tamano = 20
                    DireccionLaboral.Tamano = 60
                    TelefonoLaboral.Tamano = 12
                    TelefonoLaboral.Alin = 1
                    CiudadCorrespondencia.Tamano = 20
                    CodDaneCiudadCorrespondencia.Tamano = 8
                    DepartamentoCorrespondencia.Tamano = 20
                    DireccionCorrespondencia.Tamano = 60
                    CorreoElectronico.Tamano = 60
                    Celular.Tamano = 12
                    Celular.Alin = 1
                    SuscriptorDestino.Tamano = 6
                    SuscriptorDestino.Alin = 1
                    Espacio2.Tamano = 37
                Case "TDatacredito"
                    Identificador.Tamano = 18
                    FechaDeProceso.Tamano = 8
                    NroRegistros.Tamano = 8
                    NroRegistros.Alin = 1
                    SumatoriaNovedades.Tamano = 8
                    SumatoriaNovedades.Alin = 1
                    Espacio3.Tamano = 758
            End Select
        End Sub

    End Structure

    Public Structure DatosPlanoCifin


        Dim TipoReg As CampoPlano
        Dim CodigoPaquete As CampoPlano
        Dim TipoEntidad As CampoPlano
        Dim CodigoEntidad As CampoPlano
        Dim Reservado As CampoPlano
        Dim ReservadoDetalle As CampoPlano
        Dim TipoReporte As CampoPlano
        Dim FechaCorte As CampoPlano
        Dim FechaInicio As CampoPlano
        Dim FechaTerminacion As CampoPlano
        Dim FechaExigibilidad As CampoPlano
        Dim FechaPrescripcion As CampoPlano
        Dim FechadePago As CampoPlano
        Dim TipoRegistro As CampoPlano
        Dim TipoDocumentoCliente As CampoPlano
        Dim NumeroDocumentoCliente As CampoPlano
        Dim PrimerNombreCliente As CampoPlano
        Dim SegundoNombreCliente As CampoPlano
        Dim PrimerApellidoCliente As CampoPlano
        Dim SegundoApellidoCliente As CampoPlano
        Dim NombreComercial As CampoPlano
        Dim NumeroObligacion As CampoPlano
        Dim CodigoSucursalNuevo As CampoPlano
        Dim Calidad As CampoPlano
        Dim Calificacion As CampoPlano
        Dim EstudiosTitular As CampoPlano
        Dim Estado As CampoPlano
        Dim DiasEnMora As CampoPlano
        Dim AñosEnMora As CampoPlano
        Dim ModoExtincion As CampoPlano
        Dim TipoPago As CampoPlano
        Dim PeriodicidadDePAgo As CampoPlano
        Dim ProbabilidadNoPAgo As CampoPlano
        Dim NumeroDeCuota As CampoPlano
        Dim CuotasPactadas As CampoPlano
        Dim CuotasPagadas As CampoPlano
        Dim CuotasEnMora As CampoPlano
        Dim CupoTotal As CampoPlano
        Dim SaldoEnMoraAFechadeCorte As CampoPlano
        Dim SaldoAFechadeCorte As CampoPlano
        Dim ValorCuota As CampoPlano
        Dim CargoFijo As CampoPlano
        Dim LineaCredito As CampoPlano
        Dim ClausulaPermanencia As CampoPlano
        Dim TipoContrato As CampoPlano
        Dim EstadoContrato As CampoPlano
        Dim TerminodelContrato As CampoPlano
        Dim NumeroMesesContrato As CampoPlano
        Dim NaturalezaJuridica As CampoPlano
        Dim ModalidadCredito As CampoPlano
        Dim TipoModalidad As CampoPlano
        Dim TipoGarantia As CampoPlano
        Dim ValorGarantia As CampoPlano
        Dim ObligacionReestructurada As CampoPlano
        Dim NaturalezaReestructurada As CampoPlano
        Dim NumeroReestructurada As CampoPlano
        Dim ClaseTarjeta As CampoPlano
        Dim ChequesDevueltos As CampoPlano
        Dim CategoriaServicios As CampoPlano
        Dim Plazo As CampoPlano
        Dim DiasCartera As CampoPlano
        Dim TipoCuenta As CampoPlano
        Dim CupoSobregirado As CampoPlano
        Dim DiasAutorizados As CampoPlano
        Dim Direccion As CampoPlano
        Dim Telefono As CampoPlano
        Dim CodigoCiudad As CampoPlano
        Dim NombreCiudad As CampoPlano
        Dim Departamento As CampoPlano
        Dim NombreDepartamento As CampoPlano
        Dim NombreEmpresa As CampoPlano
        Dim DireccionEmpresa As CampoPlano
        Dim TelefonoEmpresa As CampoPlano
        Dim CiudadEmpresa As CampoPlano
        Dim NomCiudadEmpresa As CampoPlano
        Dim DepartamentoEmpresa As CampoPlano
        Dim NomDepartamentoEmpresa As CampoPlano
        Dim FechaIniGMF As CampoPlano
        Dim FechaFinGMF As CampoPlano
        Dim NumeroRenovacion As CampoPlano
        Dim CuentaAhorrosGMF As CampoPlano
        Dim TipoIdOriginaria As CampoPlano
        Dim NumeroIdOriginaria As CampoPlano
        Dim TipoEntidadOriginaria As CampoPlano
        Dim CodigoEntidadOriginaria As CampoPlano
        Dim TipoFideicomiso As CampoPlano
        Dim NumeroFideicomiso As CampoPlano
        Dim NombreFideicomiso As CampoPlano
        Dim TipoDeudaCartera As CampoPlano
        Dim TipoPoliza As CampoPlano
        Dim CodigoRamo As CampoPlano
        Dim NumeroRealdeTarjeta As CampoPlano
        Dim CorreoElectronico As CampoPlano
        Dim Celular As CampoPlano
        Dim ValorPagado As CampoPlano
        Dim TotalReg As CampoPlano
        Dim RegistroTipo2 As CampoPlano
        Dim RegistroTipo3 As CampoPlano
        Dim RegistroTipo4 As CampoPlano

        Public Sub New(ByVal PEntidad As String)
            Select Case PEntidad
                Case "ECifin"
                    TipoReg.Tamano = 1
                    CodigoPaquete.Tamano = 2
                    TipoEntidad.Tamano = 3
                    CodigoEntidad.Tamano = 3
                    Reservado.Tamano = 10
                    TipoReporte.Tamano = 2
                    FechaCorte.Tamano = 8
                    TipoRegistro.Tamano = 1
                    TipoDocumentoCliente.Tamano = 2
                    NumeroDocumentoCliente.Tamano = 15
                    PrimerNombreCliente.Tamano = 15
                    SegundoNombreCliente.Tamano = 15
                    PrimerApellidoCliente.Tamano = 15
                    SegundoApellidoCliente.Tamano = 15
                    NombreComercial.Tamano = 60
                    ReservadoDetalle.Tamano = 2
                    FechadePago.Tamano = 8
                    NumeroObligacion.Tamano = 20
                    CodigoSucursalNuevo.Tamano = 6
                    CodigoSucursalNuevo.Alin = 1
                    Calidad.Tamano = 1
                    Calificacion.Tamano = 2
                    EstudiosTitular.Tamano = 2
                    Estado.Tamano = 2
                    DiasEnMora.Tamano = 2
                    AñosEnMora.Tamano = 2
                    FechaInicio.Tamano = 8
                    FechaExigibilidad.Tamano = 8
                    FechaTerminacion.Tamano = 8
                    FechaPrescripcion.Tamano = 8
                    ModoExtincion.Tamano = 2
                    TipoPago.Tamano = 2
                    PeriodicidadDePAgo.Tamano = 2
                    PeriodicidadDePAgo.Alin = 1
                    ProbabilidadNoPAgo.Tamano = 3
                    CuotasPactadas.Tamano = 3
                    CuotasPactadas.Alin = 1
                    CuotasPagadas.Tamano = 3
                    CuotasPagadas.Alin = 1
                    CuotasEnMora.Tamano = 3
                    CuotasEnMora.Alin = 1
                    NumeroDeCuota.Tamano = 3
                    CupoTotal.Tamano = 12
                    CupoTotal.Alin = 1
                    SaldoEnMoraAFechadeCorte.Tamano = 12
                    SaldoEnMoraAFechadeCorte.Alin = 1
                    SaldoAFechadeCorte.Tamano = 12
                    SaldoAFechadeCorte.Alin = 1
                    ValorCuota.Tamano = 12
                    ValorCuota.Alin = 1
                    CargoFijo.Tamano = 12
                    CargoFijo.Alin = 1
                    LineaCredito.Tamano = 3
                    ClausulaPermanencia.Tamano = 3
                    TipoContrato.Tamano = 3
                    EstadoContrato.Tamano = 3
                    TerminodelContrato.Tamano = 2
                    NumeroMesesContrato.Tamano = 3
                    NaturalezaJuridica.Tamano = 3
                    ModalidadCredito.Tamano = 2
                    TipoModalidad.Tamano = 2
                    TipoGarantia.Tamano = 2
                    ValorGarantia.Tamano = 12
                    ObligacionReestructurada.Tamano = 2
                    NaturalezaReestructurada.Tamano = 2
                    NumeroReestructurada.Tamano = 3
                    ClaseTarjeta.Tamano = 2
                    ChequesDevueltos.Tamano = 4
                    CategoriaServicios.Tamano = 2
                    Plazo.Tamano = 2
                    DiasCartera.Tamano = 6
                    TipoCuenta.Tamano = 2
                    CupoSobregirado.Tamano = 12
                    DiasAutorizados.Tamano = 3
                    Direccion.Tamano = 60
                    Telefono.Tamano = 20
                    CodigoCiudad.Tamano = 6
                    NombreCiudad.Tamano = 20
                    Departamento.Tamano = 3
                    NombreDepartamento.Tamano = 20
                    NombreEmpresa.Tamano = 60
                    DireccionEmpresa.Tamano = 60
                    TelefonoEmpresa.Tamano = 20
                    CiudadEmpresa.Tamano = 6
                    NomCiudadEmpresa.Tamano = 20
                    DepartamentoEmpresa.Tamano = 3
                    NomDepartamentoEmpresa.Tamano = 20
                    FechaIniGMF.Tamano = 8
                    FechaFinGMF.Tamano = 8
                    NumeroRenovacion.Tamano = 2
                    TipoIdOriginaria.Tamano = 2
                    CuentaAhorrosGMF.Tamano = 2
                    NumeroIdOriginaria.Tamano = 14
                    TipoEntidadOriginaria.Tamano = 3
                    CodigoEntidadOriginaria.Tamano = 3
                    TipoFideicomiso.Tamano = 2
                    NumeroFideicomiso.Tamano = 12
                    NombreFideicomiso.Tamano = 60
                    TipoDeudaCartera.Tamano = 4
                    TipoPoliza.Tamano = 4
                    CodigoRamo.Tamano = 6
                    NumeroRealdeTarjeta.Tamano = 20
                    CorreoElectronico.Tamano = 60
                    Celular.Tamano = 60
                    TotalReg.Tamano = 8
                    TotalReg.Alin = 1
                    RegistroTipo2.Tamano = 8
                    RegistroTipo2.Alin = 1
                    RegistroTipo3.Tamano = 8
                    RegistroTipo3.Alin = 1
                    RegistroTipo4.Tamano = 8
                    RegistroTipo4.Alin = 1


            End Select
        End Sub

    End Structure


    Public Sub New()
        InitializeComponent()


    End Sub
    Private Sub Frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Transaccion.TxtClave.Text = "*"
        DatFechaCorte.Text = Cl_VariablesGlobales.FechaFinal
        Cl_FuncionesForms.CentrarForma(Me)
        LeerDetalle(True)
    End Sub
    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub




    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            StrSql = "Select IntId as Id" & vbCrLf
            StrSql += ",IntEmpresa as Empresa" & vbCrLf
            StrSql += ",StrTDeudor as T" & vbCrLf
            StrSql += ",StrTercero as Tercero" & vbCrLf
            StrSql += ",StrNombre as Nombre" & vbCrLf
            'StrSql += ",StrDireccion as Direccion" & vbCrLf
            'StrSql += ",StrTelefono as Telefono" & vbCrLf
            StrSql += ",IntTransaccion as Tr" & vbCrLf
            StrSql += ",IntDocumento as Documento" & vbCrLf
            StrSql += ",IntCuota as Cuota" & vbCrLf
            StrSql += ",IntDocRef as Referencia" & vbCrLf
            StrSql += ",DatFecha as Fecha" & vbCrLf
            StrSql += ",DatVencimiento as Vence" & vbCrLf
            StrSql += ",StrVendedor as Vendedor" & vbCrLf
            StrSql += ",IntValorDocumento as Valor" & vbCrLf
            StrSql += ",IntValorSaldo as Saldo" & vbCrLf
            StrSql += ",IntValorMora as Mora" & vbCrLf
            StrSql += ",IntEdadDoc as Edad" & vbCrLf
            StrSql += ",StrNovedad as Novedad" & vbCrLf
            StrSql += "From TmpCarteraEnvio " & vbCrLf
            If RgrFormato.EditValue = 1 Then
                StrSql += "where StrTDeudor = 'P' " & vbCrLf
            ElseIf RgrFormato.EditValue = 2 Then
                StrSql += "where StrTDeudor = 'D' " & vbCrLf
            Else
                StrSql += "where StrTDeudor = 'C' " & vbCrLf
            End If
            StrSql += "Order By Strtercero " & vbCrLf
            StrSql += ",IntTransaccion" & vbCrLf
            StrSql += ",IntDocumento" & vbCrLf
            StrSql += ",IntCuota" & vbCrLf
            StrSql += ",StrTDeudor" & vbCrLf
            StrSql += ",IntDocRef" & vbCrLf
            'StrSql += "Where IntDocumento =4230 " & vbCrLf

            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            'cmd.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
            'cmd.ds.Tables("TB1").Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
            'cmd.ds.Tables("TB1").Columns("Banco").DefaultValue = Banco.TxtClave.Text
            With DgrDetalle.GridView1
                .Columns("Empresa").Visible = False
                '.Columns("Ano").Visible = False
                '.Columns("Periodo").Visible = False
                .Columns("Id").Visible = False

                DgrDetalle.Formatogrid(False)
                .BestFitColumns()



                .Columns("Saldo").Width = 100
                .Columns("Documento").DisplayFormat.FormatString = ""



                DgrDetalle.AltoAnchoGrid(800, 800, 9)
                DgrDetalle.PonerTotalGrid("Documento", 2)
                DgrDetalle.PonerTotalGrid("Valor", 1)
                DgrDetalle.PonerTotalGrid("Saldo", 1)
                DgrDetalle.PonerTotalGrid("Mora", 1)

            End With


            If Foco = True Then
                DgrDetalle.Focus()
            End If



        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)

        End Try


    End Sub





    Private Sub Guardar()
        cmd.GrabarGrid()

    End Sub


    Private Sub Banco_TeclaEnter(ByVal Sender As Object) Handles Transaccion.TeclaEnter
        Me.Archivo.TxtArchivo.Text = Cl_VariablesGlobales.RutaTempo
        LeerDetalle(True)
    End Sub



    Private Sub CmdPlano_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdPlano.Click
        If Archivo.TxtArchivo.Text <> "" Then
            GeneraPlano(RgrFormato.EditValue, ChkEditar.Checked, Archivo.TxtArchivo.Text, DatFechaCorte.EditValue)
        Else
            Cl_FuncionesForms.MensajeCritico("Debe seleccionar la ruta donde va a quedar guardado el archivo plano")
        End If

    End Sub


    Private Sub CmdGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar.Click
        Guardar()
    End Sub


    Private Sub DgrDetalle_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
        Guardar()
    End Sub

    Private Sub ConsultaCartera(ByVal PTransaccion As String)
        Dim Strsql As String = ""
        Dim cmd As New Cl_EjecutarSQL(1)
        Dim LECTOR As New DataTable
        Try

            Dim Proceso As New Cl_FuncionesBD(Me)
            'Proceso.GenerarCartera(Cl_VariablesGlobales.FechaFinal, DatFechaCorte.EditValue, "0", Cl_VariablesGlobales.EmpresaActual, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 0, 0, True)


            'Dim PStrTransaccion As String
            'Dim PintRecibo As Long
            Strsql = "delete  from TmpCarteraEnvio" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Strsql = "Insert into TmpCarteraEnvio(IntEmpresa,IntTransaccion,IntDocumento,IntCuota,IntDocRef,DatFecha,DatVencimiento,StrTDeudor,StrTercero,StrVendedor,IntValorDocumento,IntValorSaldo,IntEdadDoc) " & vbCrLf
            Strsql += "Select TblCartera.IntEmpresa" & vbCrLf
            Strsql += ",TblCartera.IntTransaccion" & vbCrLf
            Strsql += ",TblCartera.IntDocumento" & vbCrLf
            Strsql += ",TblCartera.IntCuota" & vbCrLf
            Strsql += ",TblDocumentos.IntDocRef" & vbCrLf
            Strsql += ",TblCartera.DatFecha" & vbCrLf
            Strsql += ",isnull(TblCartera.DatVencimiento,TblCartera.DatFecha)" & vbCrLf
            Strsql += ",'D'" & vbCrLf
            Strsql += ",TblDocumentos.StrTercero" & vbCrLf
            Strsql += ",TblDocumentos.StrDVendedor" & vbCrLf
            Strsql += ",TblCartera.IntVrDocumento" & vbCrLf
            Strsql += ",TblCartera.IntSaldoF" & vbCrLf
            Strsql += ",TblCartera.IntEdadDoc" & vbCrLf
            Strsql += "FROM QryCartera as TblCartera " & vbCrLf
            Strsql += "INNER JOIN TblDocumentos on TblCartera.IntEmpresa = TblDocumentos.IntEmpresa And TblCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblCartera.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
            Strsql += "INNER JOIN  TblTransacciones on TblCartera.IntEmpresa = TblTransacciones.IntEmpresa And TblCartera.IntTransaccion = TblTransacciones.IntIdTransaccion " & vbCrLf
            Strsql += "WHERE TblCartera.intEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And TblTransacciones.IntCxC =1" & vbCrLf
            If ChkSoloVencido.Checked Then
                Strsql += "And TblCartera.IntEdadDoc > 0" & vbCrLf

            End If
            Strsql += Cl_FuncionesBD.GetCondCombo(Transaccion, "TblCartera.IntTransaccion") & vbCrLf
            Strsql += Cl_FuncionesBD.GetCondCombo(TblTercero, "TblDocumentos.StrTercero") & vbCrLf
            Strsql += "And TblCartera.intAno =" & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And TblCartera.intPeriodo =" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "And TblCartera.IntSaldoF > 0" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "Insert into TmpCarteraEnvio(IntEmpresa,IntTransaccion,IntDocumento,IntCuota,IntDocRef,DatFecha,DatVencimiento,StrTDeudor,StrTercero,StrVendedor,IntValorDocumento, IntValorTotalDocumento,IntValorPago,IntValorSaldo,IntEdadDoc,StrNovedad) " & vbCrLf
            Strsql += "Select TblCartera.IntEmpresa" & vbCrLf
            Strsql += ",TblCartera.IntTransaccion" & vbCrLf
            Strsql += ",TblCartera.IntDocumento" & vbCrLf
            Strsql += ",TblCartera.IntCuota" & vbCrLf
            Strsql += ",IntDocRef" & vbCrLf
            Strsql += ",TblCartera.DatFecha" & vbCrLf
            Strsql += ",isnull(TblCartera.DatVencimiento,TblCartera.DatFecha)" & vbCrLf
            Strsql += ",'P'" & vbCrLf
            'Strsql += ",TblLocalesPropietarios.StrPropietario" & vbCrLf
            Strsql += ",TblTerceros.StrIdTercero" & vbCrLf
            Strsql += ",TblDocumentos.StrDVendedor" & vbCrLf
            Strsql += ",TblCartera.IntVrDocumento" & vbCrLf
            Strsql += ",TblDocumentos.IntNeto" & vbCrLf
            Strsql += ",TblCartera.IntPagos" & vbCrLf
            Strsql += ",TblCartera.IntSaldoF" & vbCrLf
            Strsql += ",TblCartera.IntEdadDoc" & vbCrLf
            Strsql += ",'01'" & vbCrLf
            Strsql += "FROM QryCartera as TblCartera " & vbCrLf
            Strsql += "INNER JOIN TblDocumentos on TblCartera.IntEmpresa = TblDocumentos.IntEmpresa And TblCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblCartera.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
            Strsql += "INNER JOIN  TblTransacciones on TblCartera.IntEmpresa = TblTransacciones.IntEmpresa And TblCartera.IntTransaccion = TblTransacciones.IntIdTransaccion " & vbCrLf
            Strsql += "INNER JOIN TblTerceros on TblDocumentos.Strtercero = TblTerceros.StrIdTercero " & vbCrLf
            'Strsql += "INNER JOIN  TblLocalesPropietarios on TblDocumentos.IntDocRef = TblLocalesPropietarios.StrLocal" & vbCrLf
            Strsql += "WHERE TblCartera.intEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And TblTransacciones.IntCxC =1" & vbCrLf
            If ChkSoloVencido.Checked Then
                Strsql += "And TblCartera.IntEdadDoc > 0" & vbCrLf

            End If

            Strsql += Cl_FuncionesBD.GetCondCombo(Transaccion, "TblCartera.IntTransaccion") & vbCrLf
            Strsql += Cl_FuncionesBD.GetCondCombo(TblTercero, "TblDocumentos.StrTercero") & vbCrLf
            Strsql += "And TblCartera.intAno =" & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And TblCartera.intPeriodo =" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            'Strsql += "And TblCartera.IntSaldoF > 0" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "Insert into TmpCarteraEnvio(IntEmpresa,IntTransaccion,IntDocumento,IntCuota,IntDocRef,DatFecha,DatVencimiento,StrTDeudor,StrTercero,StrVendedor,IntValorDocumento,IntValorSaldo,IntEdadDoc,StrNovedad) " & vbCrLf
            Strsql += "Select TblCartera.IntEmpresa" & vbCrLf
            Strsql += ",TblCartera.IntTransaccion" & vbCrLf
            Strsql += ",TblCartera.IntDocumento" & vbCrLf
            Strsql += ",TblCartera.IntCuota" & vbCrLf
            Strsql += ",IntDocRef" & vbCrLf
            Strsql += ",TblCartera.DatFecha" & vbCrLf
            Strsql += ",isnull(TblCartera.DatVencimiento,TblCartera.DatFecha)" & vbCrLf
            Strsql += ",'C'" & vbCrLf
            'Strsql += ",TblLocalesPropietarios.StrPropietario" & vbCrLf
            Strsql += ",TblTerceros.StrIdTercero" & vbCrLf
            Strsql += ",TblDocumentos.StrDVendedor" & vbCrLf
            Strsql += ",TblCartera.IntVrDocumento" & vbCrLf
            Strsql += ",TblCartera.IntSaldoF" & vbCrLf
            Strsql += ",TblCartera.IntEdadDoc" & vbCrLf
            Strsql += ",'01'" & vbCrLf
            Strsql += "FROM QryCartera as TblCartera " & vbCrLf
            Strsql += "INNER JOIN TblDocumentos on TblCartera.IntEmpresa = TblDocumentos.IntEmpresa And TblCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblCartera.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
            Strsql += "INNER JOIN  TblTransacciones on TblCartera.IntEmpresa = TblTransacciones.IntEmpresa And TblCartera.IntTransaccion = TblTransacciones.IntIdTransaccion " & vbCrLf
            Strsql += "INNER JOIN TblTerceros on TblDocumentos.Strtercero = TblTerceros.StrIdTercero " & vbCrLf
            'Strsql += "INNER JOIN  TblLocalesPropietarios on TblDocumentos.IntDocRef = TblLocalesPropietarios.StrLocal" & vbCrLf
            Strsql += "WHERE TblCartera.intEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And TblTransacciones.IntCxC =1" & vbCrLf
            If ChkSoloVencido.Checked Then
                Strsql += "And TblCartera.IntEdadDoc > 0" & vbCrLf

            End If

            Strsql += Cl_FuncionesBD.GetCondCombo(Transaccion, "TblCartera.IntTransaccion") & vbCrLf
            Strsql += Cl_FuncionesBD.GetCondCombo(TblTercero, "TblDocumentos.StrTercero") & vbCrLf
            Strsql += "And TblCartera.intAno =" & Cl_VariablesGlobales.AgnoActual & vbCrLf
            Strsql += "And TblCartera.intPeriodo =" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            Strsql += "And TblCartera.IntSaldoF > 0" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)


            Strsql = "Update TmpCarteraEnvio" & vbCrLf
            Strsql += "set StrNombre = TblTerceros.StrNombre" & vbCrLf
            Strsql += ",StrDireccion = TblTerceros.StrDireccion" & vbCrLf
            Strsql += ",StrTelefono = TblTerceros.StrTelefono" & vbCrLf
            Strsql += "From TmpCarteraEnvio" & vbCrLf
            Strsql += "inner join TblTerceros on TmpCarteraEnvio.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "Update TmpCarteraEnvio" & vbCrLf
            Strsql += "set StrNombre = TblTerceros.StrNombre" & vbCrLf
            Strsql += ",StrDireccion = TblTerceros.StrDireccion" & vbCrLf
            Strsql += ",StrTelefono = TblTerceros.StrTelefono" & vbCrLf
            Strsql += "From TmpCarteraEnvio" & vbCrLf
            Strsql += "inner join TblTerceros on TmpCarteraEnvio.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)


            Strsql = "Update TmpCarteraEnvio" & vbCrLf
            Strsql += "set IntValorMora = IntValorSaldo" & vbCrLf
            Strsql += "From TmpCarteraEnvio" & vbCrLf
            Strsql += "Where IntEdadDoc > 0" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "Update TmpCarteraEnvio" & vbCrLf
            Strsql += "set StrNovedad = '06'" & vbCrLf
            Strsql += "From TmpCarteraEnvio" & vbCrLf
            Strsql += "Where IntEdadDoc >= 30" & vbCrLf
            Strsql += "And IntEdadDoc <= 59" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "Update TmpCarteraEnvio" & vbCrLf
            Strsql += "set StrNovedad = '07'" & vbCrLf
            Strsql += "From TmpCarteraEnvio" & vbCrLf
            Strsql += "Where IntEdadDoc >= 60" & vbCrLf
            Strsql += "And IntEdadDoc <= 89" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "Update TmpCarteraEnvio" & vbCrLf
            Strsql += "set StrNovedad = '08'" & vbCrLf
            Strsql += "From TmpCarteraEnvio" & vbCrLf
            Strsql += "Where IntEdadDoc >= 90" & vbCrLf
            Strsql += "And IntEdadDoc <= 120" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "Update TmpCarteraEnvio" & vbCrLf
            Strsql += "set StrNovedad = '09'" & vbCrLf
            Strsql += "From TmpCarteraEnvio" & vbCrLf
            Strsql += "Where IntEdadDoc >= 120" & vbCrLf

            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

    Private Sub CmdConsulta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdConsulta.Click
        ConsultaCartera(Transaccion.TxtClave.Text)
        LeerDetalle(True)
    End Sub
    Private Sub GeneraPlano(ByVal PFormato As Byte, ByVal PEditar As Boolean, ByVal PArchivo As String, ByVal PFechaElab As Date)
        Try



            Cl_Funciones.IniciarBarrarProgreso("Generando Archivo Plano", True, False)
            Cl_FuncionesArchivos.EliminarArchivo(PArchivo)
            Dim VPlano As New StreamWriter(PArchivo, True, System.Text.Encoding.Default)

            Select Case PFormato
                Case 1
                    DetallePlano(PFormato, VPlano)
                Case 2
                    DetallePlano(PFormato, VPlano)
                Case 3
                    DetallePlano(PFormato, VPlano)
                Case Else
                    Cl_FuncionesForms.MensajeCritico("No Existe Formato para Esta Entidad")
            End Select


            VPlano.Close()
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeSatisfactorio("proceso Finalizado")
            If PEditar Then
                Shell("notepad " & PArchivo, vbMaximizedFocus)
            End If
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_Funciones.DesplegarError(ex)

        End Try

    End Sub
    Private Sub DetallePlano(ByVal PFormato As Byte, ByVal PPlano As StreamWriter)

        Dim Strsql As String = ""
        Dim cmd As New Cl_EjecutarSQL(1)
        Dim LECTOR As New DataTable

        Try

            Select Case PFormato
                Case 1
                    Strsql = SqlDocumentoProCredito()
                Case 2
                    Strsql = SqlDocumentoDataCredito()
                Case 3
                    Strsql = SqlDocumentoCifin(0)
                Case Else
                    Cl_FuncionesForms.MensajeCritico("No Existe Consignacion Electronica para Este Banco")
            End Select

            IntRegistros = 0
            IntTotal = 0


            Call EnviaEncabezado(PFormato, PPlano)


            cmd = New Cl_EjecutarSQL(1)
            LECTOR = New DataTable
            LECTOR = cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
            IntTotalReg = LECTOR.Rows.Count
            Dim J As Integer
            J = 0
            For J = 0 To LECTOR.Rows.Count - 1


                TDeudor = LECTOR.Rows(J)("T")
                Tercero = LECTOR.Rows(J)("Codigo")
                Try
                    PTransaccion = LECTOR.Rows(J)("Transaccion")
                Catch ex As Exception

                End Try

                Nombre = LECTOR.Rows(J)("Nombre")
                Documento = LECTOR.Rows(J)("Documento")
                Fecha = LECTOR.Rows(J)("Fecha")
                Try
                    Vence = LECTOR.Rows(J)("Vence")
                Catch ex As Exception
                    Vence = LECTOR.Rows(J)("Fecha")
                End Try

                Valor = LECTOR.Rows(J)("Valor")
                Saldo = LECTOR.Rows(J)("Saldo")
                Mora = LECTOR.Rows(J)("Mora")
                Cuotas = LECTOR.Rows(J)("Cuotas")

                Try
                    Dias = LECTOR.Rows(J)("Dias")
                Catch ex As Exception
                    Dias = 0
                End Try

                Try
                    Novedad = LECTOR.Rows(J)("Novedad")
                Catch ex As Exception
                    Novedad = "01"
                End Try

                Try
                    Prefijo = Cl_FuncionesBD.GetTransaccionCampoString(LECTOR.Rows(J)("Transaccion"), "StrPrefijo")
                Catch ex As Exception
                    Prefijo = ""
                End Try

                Call EnviaDocumento(PFormato, PPlano)

            Next J

            Call EnviaTotal(PFormato, PPlano)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub EnviaDocumento(ByVal PBytFormato As Byte, ByVal PPlano As StreamWriter)
        Select Case PBytFormato
            Case 1
                Call EnviaDocumentoProcredito(PPlano)
            Case 2
                Call EnviaDocumentoDatacredito(PPlano)
            Case 3
                Call EnviaDocumentoCifin(PPlano)
            Case Else
                Cl_FuncionesForms.MensajeCritico("No Existe Consignacion Electronica para Este Banco")
        End Select
    End Sub
    Private Sub EnviaEncabezado(ByVal PBytFormato As Byte, ByVal PPlano As StreamWriter)
        Select Case PBytFormato
            Case 1
                'Call RegistroProcredito(PPlano)
            Case 2
                Call EncabezadoDatacredito(PPlano)
            Case 3
                Call EncabezadoCifin(PPlano)
            Case Else
                Cl_FuncionesForms.MensajeCritico("No Existe Consignacion Electronica para Este Banco")
        End Select
    End Sub
    Private Sub EnviaTotal(ByVal PBytFormato As Byte, ByVal PPlano As StreamWriter)
        Select Case PBytFormato
            Case 1
                'Call RegistroProcredito(PPlano)
            Case 2
                Call TotalDatacredito(PPlano)
            Case 3
                Call TotalCifin(PPlano)
            Case Else
                Cl_FuncionesForms.MensajeCritico("No Existe Consignacion Electronica para Este Banco")
        End Select
    End Sub
    Private Sub EnviaDocumentoProcredito(ByVal PPlano As StreamWriter)
        Dim Caracter As String = "|"

        Dim Linea As String
        Dim MiRegistro As DatosPlanoProCredito
        Try


            MiRegistro = New DatosPlanoProCredito("EProcredito")

            CrearRegistroProcredito(MiRegistro, PPlano, False)
            'se valida si se maneja codeudor para crear la segunda linea con el codeudor
            If Cl_FuncionesBD.GetEmpresaCampoInteger("Intcodeudor") Then
                Dim StrCondicion As String
                StrCondicion = "where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrCondicion += "And IntTransaccion ='" & PTransaccion & "'" & vbCrLf
                StrCondicion += "And IntDocumento = " & Documento & vbCrLf
                'se consulta el tercero auxiliar del documento.
                Tercero = Cl_FuncionesBD.GetCampoTablaString("TblDocumentos", "StrTerceroAux", StrCondicion)
                CrearRegistroProcredito(MiRegistro, PPlano, True)
            End If


            Dim Strsql As String = ""
            Dim cmd As New Cl_EjecutarSQL(1)
            Dim LECTOR As New DataTable

            Try

                Strsql = SqlCuotasProCredito(Documento)


                IntRegistros = 0
                IntTotal = 0


                cmd = New Cl_EjecutarSQL(1)
                LECTOR = New DataTable
                LECTOR = cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

                Dim J As Integer
                J = 0
                For J = 0 To LECTOR.Rows.Count - 1


                    TDeudor = LECTOR.Rows(J)("T")
                    Tercero = LECTOR.Rows(J)("Codigo")

                    Nombre = LECTOR.Rows(J)("Nombre")
                    Documento = LECTOR.Rows(J)("Documento")
                    Fecha = LECTOR.Rows(J)("Fecha")
                    Try
                        Vence = LECTOR.Rows(J)("Vence")
                    Catch ex As Exception
                        Vence = LECTOR.Rows(J)("Fecha")
                    End Try

                    Valor = LECTOR.Rows(J)("Valor")
                    ValorPagado = LECTOR.Rows(J)("ValorPago")
                    Saldo = LECTOR.Rows(J)("Saldo")
                    Mora = LECTOR.Rows(J)("Mora")
                    Cuota = LECTOR.Rows(J)("Cuota")
                    Try
                        Dias = LECTOR.Rows(J)("Dias")
                    Catch ex As Exception
                        Dias = 0
                    End Try




                    MiRegistro = New DatosPlanoProCredito("DProcredito")
                    With MiRegistro

                        .TipoReg.Valor = "D"
                        .TipoDocumentoSoporteObligacion.Valor = 3
                        .NumeroObligacion.Valor = Prefijo & Documento
                        .NumeroDeCuota.Valor = Cuota
                        '.ValorCuota.Valor = Valor
                        .ValorCuota.Valor = Valor
                        '.ValorPagado.Valor = Valor - Saldo
                        .ValorPagado.Valor = ValorPagado
                        If Dias > 0 Then
                            .EstadoCuota.Valor = 2
                        Else
                            .EstadoCuota.Valor = 1
                        End If
                        .DiasEnMora.Valor = Dias
                        .FechadePago.Valor = ""
                        .FechaVencimiento.Valor = Cl_FuncionesFecha.Dia2(Vence) & Cl_FuncionesFecha.Mes2(Vence) & Cl_FuncionesFecha.Ano4(Vence)
                        If .ValorPagado.Valor > 0 Then
                            'se consulta la fecha de pago
                            FechaDePago = Cl_FuncionesBD.GetfechaUltimoPago(PTransaccion, Documento, Cuota)
                            .FechadePago.Valor = Cl_FuncionesFecha.Dia2(FechaDePago) & Cl_FuncionesFecha.Mes2(FechaDePago) & Cl_FuncionesFecha.Ano4(FechaDePago)

                        End If







                        Linea = ""
                        Linea = Linea & FormateaCampoSimple(.TipoReg)
                        Linea += Caracter & FormateaCampoSimple(.TipoDocumentoSoporteObligacion)
                        Linea += Caracter & FormateaCampoSimple(.NumeroObligacion)
                        Linea += Caracter & FormateaCampoSimple(.NumeroDeCuota)
                        Linea += Caracter & FormateaCampoSimple(.ValorCuota)
                        Linea += Caracter & FormateaCampoSimple(.ValorPagado)
                        Linea += Caracter & FormateaCampoSimple(.EstadoCuota)
                        Linea += Caracter & FormateaCampoSimple(.DiasEnMora)
                        Linea += Caracter & FormateaCampoSimple(.FechadePago)
                        Linea += Caracter & FormateaCampoSimple(.FechaVencimiento)
                        PPlano.WriteLine(Linea)
                        PPlano.Flush()


                    End With



                Next J
            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)
            End Try










        Catch ex As Exception

        End Try
    End Sub

    Public Sub CrearRegistroProcredito(ByRef MiRegistro As DatosPlanoProCredito, ByRef PPlano As StreamWriter, ByVal Codeudor As Boolean)
        Dim Linea As String
        Dim Caracter As String = "|"

        With MiRegistro
            If Codeudor Then
                .TipoReg.Valor = "G"
            Else
                .TipoReg.Valor = "E"
            End If

            .TipoNovedad.Valor = 1
            .Refinanciacion.Valor = " "
            .FechaCorte.Valor = Cl_FuncionesFecha.Dia2(DatFechaCorte.EditValue) & Cl_FuncionesFecha.Mes2(DatFechaCorte.EditValue) & Cl_FuncionesFecha.Ano4(DatFechaCorte.EditValue)
            'Buscar
            .Seccional.Valor = 1
            'Buscar
            .ConsecutivoAfiliado.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrCodProcredito")
            'Buscar
            .CodigoSucursalViejo.Valor = 1
            .TipoDocumentoAfiliado.Valor = 2

            .NumeroDocumentoAfiliado.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrNit")
            'Buscar
            .CodigoSucursalNuevo.Valor = 0
            'se valida si es codeudor para enviar el tipo de garante en 2
            If Codeudor Then
                .TipoGarante.Valor = 2
            Else
                .TipoGarante.Valor = 1
            End If


            Select Case Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrTipoId")
                Case "CC"
                    .TipoDocumentoCliente.Valor = 1
                Case "NI"
                    .TipoDocumentoCliente.Valor = 2
                Case "CE"
                    .TipoDocumentoCliente.Valor = 3
                Case Else
                    .TipoDocumentoCliente.Valor = 1
            End Select

            .NumeroDocumentoCliente.Valor = Tercero
            If Cl_FuncionesBD.GetTerceroCampoByte(Tercero, "IntTipoPersona") = 1 Then
                .PrimerNombreCliente.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrNombre1")
            Else
                .PrimerNombreCliente.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrApellido1")
            End If
            .SegundoNombreCliente.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrNombre2")
            If Cl_FuncionesBD.GetTerceroCampoByte(Tercero, "IntTipoPersona") = 1 Then
                .PrimerApellidoCliente.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrApellido1")
            Else
                .PrimerApellidoCliente.Valor = ""
            End If

            .SegundoApellidoCliente.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrApellido2")
            .NombreComercial.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrNombreComercial")
            Ciudad = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrCiudad")
            .Pais.Valor = 57
            .Departamento.Valor = Cl_FuncionesBD.GetCiudadCampoString(Ciudad, "StrDepartamento")
            .Ciudad.Valor = Cl_FuncionesBD.GetCiudadCampoString(Ciudad, "StrMunicipio")
            .TipoDireccion.Valor = 1
            .Direccion.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrDireccion")
            .TipoTelefono.Valor = 1
            .Telefono.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrTelefono")
            .Extension.Valor = ""
            .TipoUbicacionElectronica.Valor = 0
            .UbicacionElectronica.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrMail")
            If Len(.UbicacionElectronica.Valor) = 0 Then
                .TipoUbicacionElectronica.Valor = ""
            End If
            .CupoTotal.Valor = 0
            .CupoUtilizado.Valor = 0
            .TipoDocumentoSoporteObligacion.Valor = 3
            .TipoContrato.Valor = 1
            .NumeroObligacion.Valor = Prefijo & Documento
            .FechaObligacion.Valor = Cl_FuncionesFecha.Dia2(Fecha) & Cl_FuncionesFecha.Mes2(Fecha) & Cl_FuncionesFecha.Ano4(Fecha)
            .PeriodicidadDePAgo.Valor = 1
            .TerminodelContrato.Valor = ""
            .MesesCelebrados.Valor = ""
            .MesesClausulaPermanencia.Valor = ""




            '.ValorObligacion.Valor = Valor
            .ValorObligacion.Valor = Valor
            .CargoFijo.Valor = 0
            .SaldoAFechadeCorte.Valor = Saldo
            .SaldoEnMoraAFechadeCorte.Valor = Mora
            .CuotasPactadas.Valor = Cuotas
            .CuotasPagadas.Valor = Cl_FuncionesBD.GetCuotasPagadasProcredito(PTransaccion, Documento)
            If Mora > 0 Then
                CuotasEnMora = Cl_FuncionesBD.GetCuotasEnMoraProcredito(PTransaccion, Documento)
                .CuotasEnMora.Valor = CuotasEnMora
            Else
                .CuotasEnMora.Valor = 0
            End If
            .MotivodePago.Valor = ""
            .SituacionOEstadoTitular.Valor = 1
            '.TipoDocumentoSoporteObligacionReferenciado.Valor = 0
            '.NumeroObligacionReferenciada.Valor = 0

            Linea = ""
            Linea = Linea & FormateaCampoSimple(.TipoReg)
            Linea += Caracter & FormateaCampoSimple(.TipoNovedad)
            Linea += Caracter & FormateaCampoSimple(.Refinanciacion)
            Linea += Caracter & FormateaCampoSimple(.FechaCorte)
            Linea += Caracter & FormateaCampoSimple(.Seccional)
            Linea += Caracter & FormateaCampoSimple(.ConsecutivoAfiliado)
            Linea += Caracter & FormateaCampoSimple(.CodigoSucursalViejo)
            Linea += Caracter & FormateaCampoSimple(.TipoDocumentoAfiliado)
            Linea += Caracter & FormateaCampoSimple(.NumeroDocumentoAfiliado)
            Linea += Caracter & FormateaCampoSimple(.CodigoSucursalNuevo)
            Linea += Caracter & FormateaCampoSimple(.TipoGarante)
            Linea += Caracter & FormateaCampoSimple(.TipoDocumentoCliente)
            Linea += Caracter & FormateaCampoSimple(.NumeroDocumentoCliente)
            Linea += Caracter & FormateaCampoSimple(.PrimerNombreCliente)
            Linea += Caracter & FormateaCampoSimple(.SegundoNombreCliente)
            Linea += Caracter & FormateaCampoSimple(.PrimerApellidoCliente)
            Linea += Caracter & FormateaCampoSimple(.SegundoApellidoCliente)
            Linea += Caracter & FormateaCampoSimple(.NombreComercial)
            Linea += Caracter & FormateaCampoSimple(.Pais)
            Linea += Caracter & FormateaCampoSimple(.Departamento)
            Linea += Caracter & FormateaCampoSimple(.Ciudad)
            Linea += Caracter & FormateaCampoSimple(.TipoDireccion)
            Linea += Caracter & FormateaCampoSimple(.Direccion)
            Linea += Caracter & FormateaCampoSimple(.TipoTelefono)
            Linea += Caracter & FormateaCampoSimple(.Telefono)
            Linea += Caracter & FormateaCampoSimple(.Extension)
            Linea += Caracter & FormateaCampoSimple(.TipoUbicacionElectronica)
            Linea += Caracter & FormateaCampoSimple(.UbicacionElectronica)
            Linea += Caracter & FormateaCampoSimple(.CupoTotal)
            Linea += Caracter & FormateaCampoSimple(.CupoUtilizado)
            Linea += Caracter & FormateaCampoSimple(.TipoDocumentoSoporteObligacion)
            Linea += Caracter & FormateaCampoSimple(.TipoContrato)
            Linea += Caracter & FormateaCampoSimple(.NumeroObligacion)
            Linea += Caracter & FormateaCampoSimple(.FechaObligacion)
            Linea += Caracter & FormateaCampoSimple(.PeriodicidadDePAgo)
            Linea += Caracter & FormateaCampoSimple(.TerminodelContrato)
            Linea += Caracter & FormateaCampoSimple(.MesesCelebrados)
            Linea += Caracter & FormateaCampoSimple(.MesesClausulaPermanencia)
            Linea += Caracter & FormateaCampoSimple(.ValorObligacion)
            Linea += Caracter & FormateaCampoSimple(.CargoFijo)
            Linea += Caracter & FormateaCampoSimple(.SaldoAFechadeCorte)
            Linea += Caracter & FormateaCampoSimple(.SaldoEnMoraAFechadeCorte)
            Linea += Caracter & FormateaCampoSimple(.CuotasPactadas)
            Linea += Caracter & FormateaCampoSimple(.CuotasPagadas)
            Linea += Caracter & FormateaCampoSimple(.CuotasEnMora)
            Linea += Caracter & FormateaCampoSimple(.MotivodePago)
            Linea += Caracter & FormateaCampoSimple(.SituacionOEstadoTitular)
            Linea += Caracter & FormateaCampoSimple(.TipoDocumentoSoporteObligacionReferenciado)
            Linea += Caracter & FormateaCampoSimple(.NumeroObligacionReferenciada)
            Linea += Caracter & FormateaCampoSimple(.NumeroDeCuota)

            PPlano.WriteLine(Linea)
            PPlano.Flush()

        End With
    End Sub
    Private Sub EnviaDocumentoDatacredito(ByVal PPlano As StreamWriter)
        'se crea la primera linea con el  tercero principal
        CrearRegistroDatacredito(PPlano, False)
        'se valida si se maneja codeudor para  crear una segunda linea con el codeudor
        If Cl_FuncionesBD.GetEmpresaCampoInteger("Intcodeudor") Then
            Dim StrCondicion As String
            StrCondicion = "where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrCondicion += "And IntTransaccion ='" & PTransaccion & "'" & vbCrLf
            StrCondicion += "And IntDocumento = " & Documento & vbCrLf
            'se consulta el tercero auxiliar del documento.
            Tercero = Cl_FuncionesBD.GetCampoTablaString("TblDocumentos", "StrTerceroAux", StrCondicion)
            CrearRegistroDatacredito(PPlano, True)
        End If


    End Sub

    Public Sub CrearRegistroDatacredito(ByVal PPlano As StreamWriter, ByVal Codeudor As Boolean)
        Dim Linea As String
        Dim MiRegistro As DatosPlanoDataCredito
        MiRegistro = New DatosPlanoDataCredito("DDatacredito")
        With MiRegistro

            Select Case Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrTipoId")
                Case "CC"
                    .TipoIdentificacion.Valor = 1
                Case "NI"
                    .TipoIdentificacion.Valor = 2
                Case "CE"
                    .TipoIdentificacion.Valor = 3
                Case Else
                    .TipoIdentificacion.Valor = 1
            End Select

            .NumIdentificacion.Valor = Tercero
            .NumObligacion.Valor = Documento
            .NombreTitular.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrNombre")
            .SituacionTitular.Valor = 0
            .FechaAperetura.Valor = Cl_FuncionesFecha.Fecha8(Fecha)
            .FechaVence.Valor = Cl_FuncionesFecha.Fecha8(Vence)
            If Codeudor Then
                .Responsable.Valor = 1
            Else
                .Responsable.Valor = 0
            End If

            .TipoObligacion.Valor = 1
            .SubsidioHipotecario.Valor = 0
            .FechaSubsidio.Valor = 0
            .TerminoContrato.Valor = 2
            .FormaDePago.Valor = 0
            .PeriodicidadPago.Valor = 6
            'validar
            .Novedad.Valor = Novedad
            .EstadoOrigenDelaCuenta.Valor = 0
            '.FechaEstadoOrigen.Valor = Cl_FuncionesFecha.Fecha8(Fecha)
            .FechaEstadoOrigen.Valor = Cl_FuncionesFecha.Fecha8(DatFechaCorte.EditValue)

            'validar
            .EstadoDeLaCuenta.Valor = "01"
            .FechaEstadoDeLaCuenta.Valor = Cl_FuncionesFecha.Fecha8(DatFechaCorte.EditValue)
            .EstadoPlastico.Valor = 0
            .FechaEstadoPlastico.Valor = 0
            .Adjetivo.Valor = 0
            .FechaAdjetivo.Valor = 0
            .ClaseTarjeta.Valor = 0
            .Franquicia.Valor = 0
            .NombreMarcaPrivada.Valor = "0"
            .TipoMoeda.Valor = 1
            .TipoGarantia.Valor = 2
            .Calificacion.Valor = ""
            .ProbabilidadDeIncumplimiento.Valor = 0
            .EdadDeMora.Valor = Cl_FuncionesBD.GetEdadBase30(Dias)
            .ValorInicial.Valor = Valor
            .SaldoDeuda.Valor = Saldo
            .ValorDisponible.Valor = 0
            .ValorCuotaMensual.Valor = 0
            .ValorSaldoEnMora.Valor = Mora
            .TotalCuotas.Valor = 0
            .CuotasCanceladas.Valor = 0
            .CuotasEnMora.Valor = 0
            .ClausulaPermanencia.Valor = 0
            .FechaClausulaPermanencia.Valor = 0
            .FechaLimitePago.Valor = 0
            .FechaPago.Valor = 0
            .OficinaRadicacion.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa")
            Ciudad = Cl_FuncionesBD.GetEmpresaCampoString("StrCiudad")
            .CiudadRadicacion.Valor = Cl_FuncionesBD.GetCiudadCampoString(Ciudad, "StrDescripcion")
            .CodDaneCiudadRadicacion.Valor = Cl_FuncionesBD.GetCiudadCampoString(Ciudad, "StrMunicipio")
            Ciudad = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrCiudad")
            .CiudadResidencia.Valor = Cl_FuncionesBD.GetCiudadCampoString(Ciudad, "StrDescripcion")
            .CodDaneCiudadResidencia.Valor = Cl_FuncionesBD.GetCiudadCampoString(Ciudad, "StrMunicipio")
            .DepartamentoResidencia.Valor = Cl_FuncionesBD.GetCiudadCampoString(Ciudad, "StrDepartamento")
            .DireccionResidencia.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrDireccion")
            .TelefonoResidencia.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrTelefono")
            .CiudadLaboral.Valor = Cl_FuncionesBD.GetCiudadCampoString(Ciudad, "StrDescripcion")
            .CodigoDaneCiudadLaboral.Valor = Cl_FuncionesBD.GetCiudadCampoString(Ciudad, "StrMunicipio")
            .DepartamentoLaboral.Valor = Cl_FuncionesBD.GetCiudadCampoString(Ciudad, "StrDepartamento")
            .DireccionLaboral.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrDireccion")
            .TelefonoLaboral.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrTelefono")
            .CiudadCorrespondencia.Valor = Cl_FuncionesBD.GetCiudadCampoString(Ciudad, "StrDescripcion")
            .CodDaneCiudadCorrespondencia.Valor = Cl_FuncionesBD.GetCiudadCampoString(Ciudad, "StrMunicipio")
            .DepartamentoCorrespondencia.Valor = Cl_FuncionesBD.GetCiudadCampoString(Ciudad, "StrDepartamento")
            .DireccionCorrespondencia.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrDireccion")
            .CorreoElectronico.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrMail")
            .Celular.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrCelular")
            .SuscriptorDestino.Valor = 0
            .Espacio2.Valor = ""

            IntRegistros = IntRegistros + 1
            IntTotal = IntTotal + Saldo





            Linea = ""
            Linea = FormateaCampo(.TipoIdentificacion)
            Linea += CaracterDataCredito & FormateaCampo(.NumIdentificacion)
            Linea += CaracterDataCredito & FormateaCampo(.NumObligacion)
            Linea += CaracterDataCredito & FormateaCampo(.NombreTitular)
            Linea += CaracterDataCredito & FormateaCampo(.SituacionTitular)
            Linea += CaracterDataCredito & FormateaCampo(.FechaAperetura)
            Linea += CaracterDataCredito & FormateaCampo(.FechaVence)
            Linea += CaracterDataCredito & FormateaCampo(.Responsable)
            Linea += CaracterDataCredito & FormateaCampo(.TipoObligacion)
            Linea += CaracterDataCredito & FormateaCampo(.SubsidioHipotecario)
            Linea += CaracterDataCredito & FormateaCampo(.FechaSubsidio)
            Linea += CaracterDataCredito & FormateaCampo(.TerminoContrato)
            Linea += CaracterDataCredito & FormateaCampo(.FormaDePago)
            Linea += CaracterDataCredito & FormateaCampo(.PeriodicidadPago)
            Linea += CaracterDataCredito & FormateaCampo(.Novedad)
            Linea += CaracterDataCredito & FormateaCampo(.EstadoOrigenDelaCuenta)
            Linea += CaracterDataCredito & FormateaCampo(.FechaEstadoOrigen)
            Linea += CaracterDataCredito & FormateaCampo(.EstadoDeLaCuenta)
            Linea += CaracterDataCredito & FormateaCampo(.FechaEstadoDeLaCuenta)
            Linea += CaracterDataCredito & FormateaCampo(.EstadoPlastico)
            Linea += CaracterDataCredito & FormateaCampo(.FechaEstadoPlastico)
            Linea += CaracterDataCredito & FormateaCampo(.Adjetivo)
            Linea += CaracterDataCredito & FormateaCampo(.FechaAdjetivo)
            Linea += CaracterDataCredito & FormateaCampo(.ClaseTarjeta)
            Linea += CaracterDataCredito & FormateaCampo(.Franquicia)
            Linea += CaracterDataCredito & FormateaCampo(.NombreMarcaPrivada)
            Linea += CaracterDataCredito & FormateaCampo(.TipoMoeda)
            Linea += CaracterDataCredito & FormateaCampo(.TipoGarantia)
            Linea += CaracterDataCredito & FormateaCampo(.Calificacion)
            Linea += CaracterDataCredito & FormateaCampo(.ProbabilidadDeIncumplimiento)
            Linea += CaracterDataCredito & FormateaCampo(.EdadDeMora)
            Linea += CaracterDataCredito & FormateaCampo(.ValorInicial)
            Linea += CaracterDataCredito & FormateaCampo(.SaldoDeuda)
            Linea += CaracterDataCredito & FormateaCampo(.ValorDisponible)
            Linea += CaracterDataCredito & FormateaCampo(.ValorCuotaMensual)
            Linea += CaracterDataCredito & FormateaCampo(.ValorSaldoEnMora)
            Linea += CaracterDataCredito & FormateaCampo(.TotalCuotas)
            Linea += CaracterDataCredito & FormateaCampo(.CuotasCanceladas)
            Linea += CaracterDataCredito & FormateaCampo(.CuotasEnMora)
            Linea += CaracterDataCredito & FormateaCampo(.ClausulaPermanencia)
            Linea += CaracterDataCredito & FormateaCampo(.FechaClausulaPermanencia)
            Linea += CaracterDataCredito & FormateaCampo(.FechaLimitePago)
            Linea += CaracterDataCredito & FormateaCampo(.FechaPago)
            Linea += CaracterDataCredito & FormateaCampo(.OficinaRadicacion)
            Linea += CaracterDataCredito & FormateaCampo(.CiudadRadicacion)
            Linea += CaracterDataCredito & FormateaCampo(.CodDaneCiudadRadicacion)
            Linea += CaracterDataCredito & FormateaCampo(.CiudadResidencia)
            Linea += CaracterDataCredito & FormateaCampo(.CodDaneCiudadResidencia)
            Linea += CaracterDataCredito & FormateaCampo(.DepartamentoResidencia)
            Linea += CaracterDataCredito & FormateaCampo(.DireccionResidencia)
            Linea += CaracterDataCredito & FormateaCampo(.TelefonoResidencia)
            Linea += CaracterDataCredito & FormateaCampo(.CiudadLaboral)
            Linea += CaracterDataCredito & FormateaCampo(.CodigoDaneCiudadLaboral)
            Linea += CaracterDataCredito & FormateaCampo(.DepartamentoLaboral)
            Linea += CaracterDataCredito & FormateaCampo(.DireccionLaboral)
            Linea += CaracterDataCredito & FormateaCampo(.TelefonoLaboral)
            Linea += CaracterDataCredito & FormateaCampo(.CiudadCorrespondencia)
            Linea += CaracterDataCredito & FormateaCampo(.CodDaneCiudadCorrespondencia)
            Linea += CaracterDataCredito & FormateaCampo(.DepartamentoCorrespondencia)
            Linea += CaracterDataCredito & FormateaCampo(.DireccionCorrespondencia)
            Linea += CaracterDataCredito & FormateaCampo(.CorreoElectronico)
            Linea += CaracterDataCredito & FormateaCampo(.Celular)
            Linea += CaracterDataCredito & FormateaCampo(.SuscriptorDestino)
            Linea += CaracterDataCredito & FormateaCampo(.Espacio2)



            PPlano.WriteLine(Linea)
            PPlano.Flush()

        End With
    End Sub
    Private Sub EncabezadoDatacredito(ByVal PPlano As StreamWriter)


        Dim Linea As String
        Dim MiRegistro As DatosPlanoDataCredito
        MiRegistro = New DatosPlanoDataCredito("EDataCredito")
        With MiRegistro


            .RegistroInicial.Valor = "HHHHHHHHHHHHHHHHHH"
            .CodSuscriptor.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrCodDatacredito")
            .TipoCuenta.Valor = "16" 'Cl_FuncionesBD.GetEmpresaCampoString("StrCodCartera")
            .TipoCuenta.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrTipoCuenta")
            .FechaCorte.Valor = Cl_FuncionesFecha.Fecha8(DatFechaCorte.EditValue)
            .AmpliacionMilenio.Valor = "M"
            .IndMiles.Valor = "0"
            .TipoEntrega.Valor = "T"
            .FechaIReporte.Valor = ""
            .FechaFReporte.Valor = ""
            .IndicadorPartir.Valor = "N"
            .Espacio1.Valor = ""


            Linea = ""
            Linea = FormateaCampo(.RegistroInicial)
            Linea += CaracterDataCredito & FormateaCampo(.CodSuscriptor)
            Linea += CaracterDataCredito & FormateaCampo(.TipoCuenta)
            Linea += CaracterDataCredito & FormateaCampo(.FechaCorte)
            Linea += CaracterDataCredito & FormateaCampo(.AmpliacionMilenio)
            Linea += CaracterDataCredito & FormateaCampo(.IndMiles)
            Linea += CaracterDataCredito & FormateaCampo(.TipoEntrega)
            Linea += CaracterDataCredito & FormateaCampo(.FechaIReporte)
            Linea += CaracterDataCredito & FormateaCampo(.FechaFReporte)
            Linea += CaracterDataCredito & FormateaCampo(.IndicadorPartir)
            Linea += CaracterDataCredito & FormateaCampo(.Espacio1)
            PPlano.WriteLine(Linea)
            PPlano.Flush()

        End With

    End Sub
    Private Sub TotalDatacredito(ByVal PPlano As StreamWriter)


        Dim Linea As String
        Dim MiRegistro As DatosPlanoDataCredito
        MiRegistro = New DatosPlanoDataCredito("TDatacredito")
        With MiRegistro
            .Identificador.Valor = "ZZZZZZZZZZZZZZZZZZ"
            .FechaDeProceso.Valor = Cl_FuncionesFecha.Fecha8(DatFechaCorte.EditValue)
            .NroRegistros.Valor = IntRegistros + 2
            .SumatoriaNovedades.Valor = IntTotal
            .Espacio3.Valor = ""




            Linea = ""
            Linea += FormateaCampo(.Identificador)
            Linea += CaracterDataCredito & FormateaCampo(.FechaDeProceso)
            Linea += CaracterDataCredito & FormateaCampo(.AmpliacionMilenio)
            Linea += CaracterDataCredito & FormateaCampo(.NroRegistros)
            Linea += CaracterDataCredito & FormateaCampo(.SumatoriaNovedades)
            Linea += CaracterDataCredito & FormateaCampo(.Espacio3)
            PPlano.WriteLine(Linea)
            PPlano.Flush()

        End With

    End Sub
    Private Function XSqlDocumentoDataCredito() As String
        Dim StrSql As String
        StrSql = "Select IntId As Id" & vbCrLf
        StrSql += ", StrTDeudor As T" & vbCrLf
        StrSql += ", StrTercero As Codigo" & vbCrLf
        StrSql += ", StrNombre As Nombre" & vbCrLf
        StrSql += ", IntDocumento As Documento" & vbCrLf
        StrSql += ", DatFecha As Fecha" & vbCrLf
        StrSql += ", DatVencimiento As Vence" & vbCrLf
        StrSql += ", IntValorDocumento As Valor" & vbCrLf
        StrSql += ", IntValorSaldo As Saldo" & vbCrLf
        StrSql += ", IntValorMora As Mora" & vbCrLf
        StrSql += ", IntCuota As Cuotas" & vbCrLf
        StrSql += ", IntEdadDoc As Dias" & vbCrLf
        StrSql += "FROM TmpCarteraEnvio" & vbCrLf
        'Strsql += "Where IntDocumento =4230 " & vbCrLf
        Return StrSql

    End Function
    Private Function SqlDocumentoDataCredito() As String
        Dim StrSql As String
        StrSql = "Select IntId As Id" & vbCrLf
        StrSql = "Select" & vbCrLf
        StrSql += "StrTercero As Codigo" & vbCrLf
        StrSql += ", StrNombre As Nombre" & vbCrLf
        StrSql += ", IntDocumento As Documento" & vbCrLf
        StrSql += ", Min(StrTDeudor) As T" & vbCrLf
        StrSql += ", Max(DatFecha) As Fecha" & vbCrLf
        StrSql += ", max(DatVencimiento) As Vence" & vbCrLf
        StrSql += ", Sum(IntValorDocumento) As Valor" & vbCrLf
        StrSql += ", Sum(IntValorSaldo) As Saldo" & vbCrLf
        StrSql += ", Sum(IntValorMora) As Mora" & vbCrLf
        StrSql += ", max(IntCuota) As Cuotas" & vbCrLf
        StrSql += ", Max(IntEdadDoc) As Dias" & vbCrLf
        StrSql += ", Min(StrNovedad) as Novedad" & vbCrLf
        StrSql += ",IntTransaccion as Transaccion" & vbCrLf
        StrSql += "FROM TmpCarteraEnvio" & vbCrLf
        If RgrFormato.EditValue = 2 Then
            StrSql += "WHERE StrTDeudor = 'D'" & vbCrLf
            End If
        StrSql += "Group by StrTercero" & vbCrLf
        StrSql += ",StrNombre" & vbCrLf
        StrSql += ",IntDocumento,IntTransaccion" & vbCrLf
        'Strsql += "Where IntDocumento =4230 " & vbCrLf
        Return StrSql

    End Function
    Private Function SqlDocumentoProCredito() As String
        Dim StrSql As String
        StrSql = "SELECT" & vbCrLf
        StrSql += "Min(StrTDeudor) as T" & vbCrLf
        StrSql += ",StrTercero as Codigo" & vbCrLf
        StrSql += ",StrNombre as Nombre" & vbCrLf
        StrSql += ",IntDocumento as Documento" & vbCrLf
        StrSql += ",min(DatFecha) as Fecha" & vbCrLf
        StrSql += ",Min(DatVencimiento) as Vence" & vbCrLf
        StrSql += ",min(IntValorTotalDocumento) as Valor" & vbCrLf
        StrSql += ",Sum(IntValorSaldo) as Saldo" & vbCrLf
        StrSql += ",Sum(IntValorMora) as Mora" & vbCrLf
        StrSql += ",Sum(IntCuota) as Cuota" & vbCrLf
        StrSql += ",min(IntEdadDoc) as Dias" & vbCrLf
        StrSql += ",Count(IntCuota) as Cuotas" & vbCrLf
        StrSql += ",IntTransaccion as Transaccion" & vbCrLf
        'StrSql += ",IntEdadDoc as Dias" & vbCrLf
        StrSql += "FROM TmpCarteraEnvio" & vbCrLf
        If RgrFormato.EditValue = 1 Then
            StrSql += "WHERE StrTDeudor = 'P'" & vbCrLf
        End If
        StrSql += "Group by StrTercero" & vbCrLf
        StrSql += ",StrNombre " & vbCrLf
        StrSql += ",IntDocumento " & vbCrLf
        StrSql += ",IntTransaccion" & vbCrLf

        'Strsql += "Where IntDocumento =4230 " & vbCrLf
        Return StrSql

    End Function
    Private Function SqlCuotasProCredito(PDocumento As Long) As String
        Dim StrSql As String
        StrSql = "SELECT IntId as Id" & vbCrLf
        StrSql += ",StrTDeudor as T" & vbCrLf
        StrSql += ",StrTercero as Codigo" & vbCrLf
        StrSql += ",StrNombre as Nombre" & vbCrLf
        StrSql += ",IntDocumento as Documento" & vbCrLf
        StrSql += ",DatFecha as Fecha" & vbCrLf
        StrSql += ",DatVencimiento as Vence" & vbCrLf
        StrSql += ",IntValorDocumento as Valor" & vbCrLf
        StrSql += ",IntValorPago as ValorPago" & vbCrLf
        StrSql += ",IntValorSaldo as Saldo" & vbCrLf
        StrSql += ",IntValorMora as Mora" & vbCrLf
        StrSql += ",IntCuota as Cuota" & vbCrLf
        StrSql += ",IntEdadDoc as Dias" & vbCrLf
        StrSql += "FROM TmpCarteraEnvio" & vbCrLf
        StrSql += "Where IntDocumento = " & PDocumento & vbCrLf
        If RgrFormato.EditValue = 1 Then
            StrSql += "And StrTDeudor = 'P'" & vbCrLf
        End If
        StrSql += " ORDER by DatVencimiento " & vbCrLf
        Return StrSql

    End Function
    ''' <summary>
    ''' Consulta el encabezado para el archivo plano de Cifin
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function SqlDocumentoCifin(PDocumento As Long) As String
        Dim StrSql As String
        StrSql = "SELECT IntId as Id" & vbCrLf
        StrSql = "SELECT" & vbCrLf
        StrSql += "StrTercero as Codigo" & vbCrLf
        StrSql += ",StrNombre as Nombre" & vbCrLf
        StrSql += ",IntDocumento as Documento" & vbCrLf
        StrSql += ",Min(StrTDeudor) as T" & vbCrLf
        StrSql += ",Max(DatFecha) as Fecha" & vbCrLf
        StrSql += ",max(DatVencimiento) as Vence" & vbCrLf
        StrSql += ",Sum(IntValorDocumento) as Valor" & vbCrLf
        StrSql += ",Sum(IntValorSaldo) as Saldo" & vbCrLf
        StrSql += ",Sum(IntValorMora) as Mora" & vbCrLf
        StrSql += ",max(IntCuota) as Cuotas" & vbCrLf
        StrSql += ",Max(IntEdadDoc) as Dias" & vbCrLf
        StrSql += ",Min(StrNovedad) as Novedad" & vbCrLf
        StrSql += ",Sum(IntValorPago) as ValorPago" & vbCrLf
        StrSql += "FROM TmpCarteraEnvio" & vbCrLf
        If RgrFormato.EditValue = 3 Then
            StrSql += "WHERE StrTDeudor = 'C'" & vbCrLf
        End If
        If PDocumento <> 0 Then
            StrSql += "And IntDocumento = " & PDocumento & vbCrLf
        End If
        StrSql += "Group by StrTercero" & vbCrLf
        StrSql += ",StrNombre" & vbCrLf
        StrSql += ",IntDocumento" & vbCrLf
        Return StrSql

    End Function
    ''' <summary>
    ''' Consulta el coutas pagadas dando el número del documento para el archivo plano de Cifin
    ''' </summary>
    ''' <param name="PDocumento">Número del documento</param>
    ''' <returns>Query por Numero de Documento</returns>
    ''' <remarks></remarks>
    Private Function SqlCuotasPagadas(PDocumento As Long) As String
        Dim StrSql As String
        StrSql = "SELECT IntCuota as Cuota" & vbCrLf
        StrSql += "FROM QryCartera" & vbCrLf
        StrSql += "Where IntDocumento = " & PDocumento & vbCrLf
        StrSql += "And QryCartera.IntSaldoF = 0" & vbCrLf
        StrSql += "And QryCartera.intAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
        StrSql += "And QryCartera.intPeriodo =" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Return StrSql

    End Function


    ''' <summary>
    ''' Creación el archivo plano con la estructura definida
    ''' </summary>
    ''' <param name="PPlano">archivo plano</param>
    ''' <remarks></remarks>
    Private Sub EnviaDocumentoCifin(ByVal PPlano As StreamWriter)

        Dim Linea As String
        Dim MiRegistro As DatosPlanoCifin
        Dim Cuotaspagadas As Integer = 0
        Dim Plazo As Integer
        Dim meses As Integer = 0
        Try
            Dim Strsql As String = ""
            Dim cmd As New Cl_EjecutarSQL(1)
            Dim LECTOR As New DataTable

            Try
                cmd = New Cl_EjecutarSQL(1)
                LECTOR = New DataTable
                IntRegistros = 0
                IntTotal = 0

                Strsql = SqlCuotasPagadas(Documento)
                LECTOR = cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
                Dim i As Integer
                i = 0
                For i = 0 To LECTOR.Rows.Count - 1
                    Cuotaspagadas = LECTOR.Rows(i)("cuota")
                Next

                Strsql = ""
                Strsql = SqlDocumentoCifin(Documento)

                LECTOR = cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

                Dim J As Integer
                J = 0
                For J = 0 To LECTOR.Rows.Count - 1

                    TDeudor = LECTOR.Rows(J)("T")
                    Tercero = LECTOR.Rows(J)("Codigo")

                    Nombre = LECTOR.Rows(J)("Nombre")
                    Documento = LECTOR.Rows(J)("Documento")
                    Fecha = LECTOR.Rows(J)("Fecha")
                    Try
                        Vence = LECTOR.Rows(J)("Vence")
                    Catch ex As Exception
                        Vence = LECTOR.Rows(J)("Fecha")
                    End Try
                    'se calcula los dias de plazo
                    Plazo = Cl_FuncionesFecha.DiasEntreFechas(Fecha, Vence, 1)
                    meses = Cl_FuncionesFecha.MesesEntreFechas(Fecha, Vence, 1)

                    Valor = LECTOR.Rows(J)("Valor")
                    Saldo = LECTOR.Rows(J)("Saldo")
                    Mora = LECTOR.Rows(J)("Mora")
                    Cuota = LECTOR.Rows(J)("Cuotas")
                    ValorPagado = Valor - Saldo
                    Try
                        Dias = LECTOR.Rows(J)("Dias")
                    Catch ex As Exception
                        Dias = 0
                    End Try

                    MiRegistro = New DatosPlanoCifin("ECifin")
                    With MiRegistro

                        .TipoRegistro.Valor = 2
                        Select Case Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrTipoId")
                            Case "CC"
                                .TipoDocumentoCliente.Valor = "01"
                            Case "NI"
                                .TipoDocumentoCliente.Valor = "02"
                            Case "CE"
                                .TipoDocumentoCliente.Valor = "03"
                            Case "TI"
                                .TipoDocumentoCliente.Valor = "04"
                            Case "PA"
                                .TipoDocumentoCliente.Valor = "05"
                            Case Else
                                .TipoDocumentoCliente.Valor = "06"
                        End Select
                        .NumeroDocumentoCliente.Valor = Tercero
                        If Cl_FuncionesBD.GetTerceroCampoByte(Tercero, "IntTipoPersona") = 1 Then
                            .PrimerApellidoCliente.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrApellido1")
                        Else
                            .PrimerApellidoCliente.Valor = ""
                        End If

                        .SegundoApellidoCliente.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrApellido2")
                        If Cl_FuncionesBD.GetTerceroCampoByte(Tercero, "IntTipoPersona") = 1 Then
                            .PrimerNombreCliente.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrNombre1")
                        Else
                            .PrimerNombreCliente.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrApellido1")
                        End If

                        .SegundoNombreCliente.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrNombre2")

                        .NombreComercial.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrNombreComercial")

                        .ReservadoDetalle.Valor = ""
                        .FechadePago.Valor = Cl_FuncionesFecha.Ano4(Vence) & Cl_FuncionesFecha.Mes2(Vence) & Cl_FuncionesFecha.Dia2(Vence)
                        .NumeroObligacion.Valor = Documento
                        .CodigoSucursalNuevo.Valor = ""
                        .Calidad.Valor = "P"
                        .Calificacion.Valor = ""
                        .EstudiosTitular.Valor = ""
                        .Estado.Valor = "01"
                        If Dias > 0 And Dias <= 29 Then
                            .DiasEnMora.Valor = "00"
                        ElseIf Dias >= 30 And Dias <= 59 Then
                            .DiasEnMora.Valor = "01"
                        ElseIf Dias >= 60 And Dias <= 89 Then
                            .DiasEnMora.Valor = "02"
                        ElseIf Dias >= 90 And Dias <= 119 Then
                            .DiasEnMora.Valor = "03"
                        ElseIf Dias >= 120 And Dias <= 149 Then
                            .DiasEnMora.Valor = "04"
                        ElseIf Dias >= 150 And Dias <= 179 Then
                            .DiasEnMora.Valor = "05"
                        ElseIf Dias >= 180 And Dias <= 209 Then
                            .DiasEnMora.Valor = "06"
                        ElseIf Dias >= 210 And Dias <= 239 Then
                            .DiasEnMora.Valor = "07"
                        ElseIf Dias >= 240 And Dias <= 269 Then
                            .DiasEnMora.Valor = "08"
                        ElseIf Dias >= 270 And Dias <= 299 Then
                            .DiasEnMora.Valor = "09"
                        ElseIf Dias >= 300 And Dias <= 329 Then
                            .DiasEnMora.Valor = "10"
                        ElseIf Dias >= 330 And Dias <= 359 Then
                            .DiasEnMora.Valor = "11"
                        ElseIf Dias >= 360 And Dias <= 539 Then
                            .DiasEnMora.Valor = "12"
                        ElseIf Dias >= 540 And Dias <= 729 Then
                            .DiasEnMora.Valor = "13"
                        ElseIf Dias >= 730 Then
                            .DiasEnMora.Valor = "14"
                        End If
                        .AñosEnMora.Valor = Cl_FuncionesFecha.DiasEnAno(Cl_FuncionesFecha.Ano4(DatFechaCorte.EditValue), DatFechaCorte.EditValue, Vence)
                        If .AñosEnMora.Valor.Length < 2 Then
                            .AñosEnMora.Valor = "0" & .AñosEnMora.Valor
                        End If
                        .FechaCorte.Valor = Cl_FuncionesFecha.Ano4(DatFechaCorte.EditValue) & Cl_FuncionesFecha.Mes2(DatFechaCorte.EditValue) & Cl_FuncionesFecha.Dia2(DatFechaCorte.EditValue)
                        .FechaInicio.Valor = Cl_FuncionesFecha.Ano4(Date.Now) & Cl_FuncionesFecha.Mes2(Date.Now) & Cl_FuncionesFecha.Dia2(Date.Now)
                        .FechaTerminacion.Valor = Cl_FuncionesFecha.Ano4(Vence) & Cl_FuncionesFecha.Mes2(Vence) & Cl_FuncionesFecha.Dia2(Vence)
                        .FechaExigibilidad.Valor = ""
                        .FechaPrescripcion.Valor = ""
                        .FechadePago.Valor = ""
                        .ModoExtincion.Valor = ""
                        .TipoPago.Valor = ""
                        .PeriodicidadDePAgo.Valor = "05"
                        .ProbabilidadNoPAgo.Valor = ""
                        .CuotasPagadas.Valor = Cuotaspagadas
                        .CuotasPactadas.Valor = Cuotas
                        If Mora > 0 Then
                            .CuotasEnMora.Valor = Cuotas
                        Else
                            .CuotasEnMora.Valor = 0
                        End If
                        .CupoTotal.Valor = 0
                        .SaldoEnMoraAFechadeCorte.Valor = Mora
                        .SaldoAFechadeCorte.Valor = Saldo
                        .ValorCuota.Valor = Saldo
                        .CargoFijo.Valor = 0
                        .LineaCredito.Valor = "003"
                        .ClausulaPermanencia.Valor = ""
                        .TipoContrato.Valor = "001"
                        .EstadoContrato.Valor = "001"
                        .TerminodelContrato.Valor = ""
                        .NumeroMesesContrato.Valor = ""
                        .NaturalezaJuridica.Valor = ""
                        .ModalidadCredito.Valor = ""
                        .TipoModalidad.Valor = ""
                        .TipoGarantia.Valor = ""
                        .ValorGarantia.Valor = ""
                        .ObligacionReestructurada.Valor = "02"
                        .NaturalezaReestructurada.Valor = ""
                        .NumeroReestructurada.Valor = ""
                        .ClaseTarjeta.Valor = ""
                        .ChequesDevueltos.Valor = ""
                        .CategoriaServicios.Valor = ""
                        .Plazo.Valor = "11"

                        If meses < 12 Then
                            If Plazo <= 10 Then
                                .Plazo.Valor = "01"
                            ElseIf Plazo = 15 Then
                                .Plazo.Valor = "02"
                            ElseIf Plazo = 30 Then
                                .Plazo.Valor = "03"
                            ElseIf Plazo = 60 Then
                                .Plazo.Valor = "04"
                            ElseIf Plazo = 90 Then
                                .Plazo.Valor = "05"
                            ElseIf Plazo < 360 Then
                                .Plazo.Valor = "06"

                            End If

                        Else
                            If meses <= 12 Then
                                .Plazo.Valor = "07"
                            ElseIf meses = 24 Then
                                .Plazo.Valor = "08"
                            ElseIf meses = 36 Then
                                .Plazo.Valor = "09"
                            ElseIf meses >= 48 Then
                                .Plazo.Valor = "10"
                            End If

                        End If

                        .DiasCartera.Valor = "" '0
                        .TipoCuenta.Valor = "" '0
                        .CupoSobregirado.Valor = "" '0
                        .DiasAutorizados.Valor = "" '0
                        .Direccion.Valor = ""
                        .Telefono.Valor = ""
                        .CodigoCiudad.Valor = ""
                        .NombreCiudad.Valor = ""
                        .Departamento.Valor = ""
                        .NombreDepartamento.Valor = ""
                        .NombreEmpresa.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrNombreComercial")
                        .DireccionEmpresa.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrDireccion")
                        .TelefonoEmpresa.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrTelefono")
                        Dim ciudad As String = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "Strciudad")
                        .CiudadEmpresa.Valor = Cl_FuncionesBD.GetCiudadCampoString(ciudad, "StrMunicipio")
                        .NomCiudadEmpresa.Valor = Cl_FuncionesBD.GetCiudadCampoString(ciudad, "StrDescripcion")
                        .DepartamentoEmpresa.Valor = Cl_FuncionesBD.GetCiudadCampoString(ciudad, "StrDepartamento")
                        .NomDepartamentoEmpresa.Valor = ""
                        .FechaIniGMF.Valor = ""
                        .FechaFinGMF.Valor = ""
                        .NumeroRenovacion.Valor = ""
                        .CuentaAhorrosGMF.Valor = ""
                        .TipoIdOriginaria.Valor = ""
                        .NumeroIdOriginaria.Valor = ""
                        .TipoEntidadOriginaria.Valor = ""
                        .CodigoEntidadOriginaria.Valor = ""
                        .TipoFideicomiso.Valor = ""
                        .NumeroFideicomiso.Valor = ""
                        .NombreFideicomiso.Valor = ""
                        .TipoDeudaCartera.Valor = ""
                        .TipoPoliza.Valor = ""
                        .CodigoRamo.Valor = ""
                        .NumeroRealdeTarjeta.Valor = ""
                        .CorreoElectronico.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrMail")
                        .Celular.Valor = Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrCelular")
                        .ValorPagado.Valor = ValorPagado

                        Linea = ""
                        Linea = FormateaCampo(.TipoRegistro)
                        Linea += CaracterDataCredito & FormateaCampo(.TipoDocumentoCliente)
                        Linea += CaracterDataCredito & FormateaCampo(.NumeroDocumentoCliente)
                        If .TipoDocumentoCliente.Valor.ToString() = "01" Or .TipoDocumentoCliente.Valor.ToString() = "03" Or .TipoDocumentoCliente.Valor.ToString() = "04" Or .TipoDocumentoCliente.Valor.ToString() = "05" Then
                            Linea += CaracterDataCredito & FormateaCampo(.PrimerApellidoCliente)
                            Linea += CaracterDataCredito & FormateaCampo(.SegundoApellidoCliente)
                            Linea += CaracterDataCredito & FormateaCampo(.PrimerNombreCliente)
                            Linea += CaracterDataCredito & FormateaCampo(.SegundoNombreCliente)
                        Else
                            Linea += CaracterDataCredito & FormateaCampo(.NombreComercial)
                        End If
                        Linea += CaracterDataCredito & FormateaCampo(.ReservadoDetalle)
                        Linea += CaracterDataCredito & FormateaCampo(.FechadePago)
                        Linea += CaracterDataCredito & FormateaCampo(.NumeroObligacion)
                        Linea += CaracterDataCredito & FormateaCampo(.CodigoSucursalNuevo)
                        Linea += CaracterDataCredito & FormateaCampo(.Calidad)
                        Linea += CaracterDataCredito & FormateaCampo(.Calificacion)
                        Linea += CaracterDataCredito & FormateaCampo(.EstudiosTitular)
                        Linea += CaracterDataCredito & FormateaCampo(.Estado)
                        Linea += CaracterDataCredito & FormateaCampo(.DiasEnMora)
                        Linea += CaracterDataCredito & FormateaCampo(.AñosEnMora)
                        Linea += CaracterDataCredito & FormateaCampo(.FechaCorte)
                        Linea += CaracterDataCredito & FormateaCampo(.FechaInicio)
                        Linea += CaracterDataCredito & FormateaCampo(.FechaTerminacion)
                        Linea += CaracterDataCredito & FormateaCampo(.FechaExigibilidad)
                        Linea += CaracterDataCredito & FormateaCampo(.FechaPrescripcion)
                        Linea += CaracterDataCredito & FormateaCampo(.FechadePago)
                        Linea += CaracterDataCredito & FormateaCampo(.ModoExtincion)
                        Linea += CaracterDataCredito & FormateaCampo(.TipoPago)
                        Linea += CaracterDataCredito & FormateaCampo(.PeriodicidadDePAgo)
                        Linea += CaracterDataCredito & FormateaCampo(.ProbabilidadNoPAgo)
                        Linea += CaracterDataCredito & FormateaCampo(.CuotasPagadas)
                        Linea += CaracterDataCredito & FormateaCampo(.CuotasPactadas)
                        Linea += CaracterDataCredito & FormateaCampo(.CuotasEnMora)
                        Linea += CaracterDataCredito & FormateaCampo(.CupoTotal)
                        Linea += CaracterDataCredito & FormateaCampo(.SaldoEnMoraAFechadeCorte)
                        Linea += CaracterDataCredito & FormateaCampo(.SaldoAFechadeCorte)
                        Linea += CaracterDataCredito & FormateaCampo(.ValorCuota)
                        Linea += CaracterDataCredito & FormateaCampo(.CargoFijo)
                        Linea += CaracterDataCredito & FormateaCampo(.LineaCredito)
                        Linea += CaracterDataCredito & FormateaCampo(.ClausulaPermanencia)
                        Linea += CaracterDataCredito & FormateaCampo(.TipoContrato)
                        Linea += CaracterDataCredito & FormateaCampo(.EstadoContrato)
                        Linea += CaracterDataCredito & FormateaCampo(.TerminodelContrato)
                        Linea += CaracterDataCredito & FormateaCampo(.NumeroMesesContrato)
                        Linea += CaracterDataCredito & FormateaCampo(.NaturalezaJuridica)
                        Linea += CaracterDataCredito & FormateaCampo(.ModalidadCredito)
                        Linea += CaracterDataCredito & FormateaCampo(.TipoModalidad)
                        Linea += CaracterDataCredito & FormateaCampo(.TipoGarantia)
                        Linea += CaracterDataCredito & FormateaCampo(.ValorGarantia)
                        Linea += CaracterDataCredito & FormateaCampo(.ObligacionReestructurada)
                        Linea += CaracterDataCredito & FormateaCampo(.NaturalezaReestructurada)
                        Linea += CaracterDataCredito & FormateaCampo(.NumeroReestructurada)
                        Linea += CaracterDataCredito & FormateaCampo(.ClaseTarjeta)
                        Linea += CaracterDataCredito & FormateaCampo(.ChequesDevueltos)
                        Linea += CaracterDataCredito & FormateaCampo(.CategoriaServicios)
                        Linea += CaracterDataCredito & FormateaCampo(.Plazo)
                        Linea += CaracterDataCredito & FormateaCampo(.DiasCartera)
                        Linea += CaracterDataCredito & FormateaCampo(.TipoCuenta)
                        Linea += CaracterDataCredito & FormateaCampo(.CupoSobregirado)
                        Linea += CaracterDataCredito & FormateaCampo(.DiasAutorizados)
                        Linea += CaracterDataCredito & FormateaCampo(.Direccion)
                        Linea += CaracterDataCredito & FormateaCampo(.Telefono)
                        Linea += CaracterDataCredito & FormateaCampo(.CodigoCiudad)
                        Linea += CaracterDataCredito & FormateaCampo(.NombreCiudad)
                        Linea += CaracterDataCredito & FormateaCampo(.Departamento)
                        Linea += CaracterDataCredito & FormateaCampo(.NombreDepartamento)
                        Linea += CaracterDataCredito & FormateaCampo(.NombreEmpresa)
                        Linea += CaracterDataCredito & FormateaCampo(.DireccionEmpresa)
                        Linea += CaracterDataCredito & FormateaCampo(.TelefonoEmpresa)
                        Linea += CaracterDataCredito & FormateaCampo(.CiudadEmpresa)
                        Linea += CaracterDataCredito & FormateaCampo(.NomCiudadEmpresa)
                        Linea += CaracterDataCredito & FormateaCampo(.DepartamentoEmpresa)
                        Linea += CaracterDataCredito & FormateaCampo(.NomDepartamentoEmpresa)
                        Linea += CaracterDataCredito & FormateaCampo(.FechaIniGMF)
                        Linea += CaracterDataCredito & FormateaCampo(.FechaFinGMF)
                        Linea += CaracterDataCredito & FormateaCampo(.NumeroRenovacion)
                        Linea += CaracterDataCredito & FormateaCampo(.CuentaAhorrosGMF)
                        Linea += CaracterDataCredito & FormateaCampo(.TipoIdOriginaria)
                        Linea += CaracterDataCredito & FormateaCampo(.NumeroIdOriginaria)
                        Linea += CaracterDataCredito & FormateaCampo(.TipoEntidadOriginaria)
                        Linea += CaracterDataCredito & FormateaCampo(.CodigoEntidadOriginaria)
                        Linea += CaracterDataCredito & FormateaCampo(.TipoFideicomiso)
                        Linea += CaracterDataCredito & FormateaCampo(.NumeroFideicomiso)
                        Linea += CaracterDataCredito & FormateaCampo(.NombreFideicomiso)
                        Linea += CaracterDataCredito & FormateaCampo(.TipoDeudaCartera)
                        Linea += CaracterDataCredito & FormateaCampo(.TipoPoliza)
                        Linea += CaracterDataCredito & FormateaCampo(.CodigoRamo)
                        Linea += CaracterDataCredito & FormateaCampo(.NumeroRealdeTarjeta)
                        Linea += CaracterDataCredito & FormateaCampo(.CorreoElectronico)
                        Linea += CaracterDataCredito & FormateaCampo(.Celular)
                        Linea += CaracterDataCredito & FormateaCampo(.ValorPagado)


                        PPlano.WriteLine(Linea)
                        PPlano.Flush()
                    End With
                Next J
            Catch ex As Exception
                Cl_Funciones.DesplegarError(ex)
            End Try
        Catch ex As Exception

        End Try

    End Sub
    ''' <summary>
    ''' Crea el encabezado del archivo plano para Cifin
    ''' </summary>
    ''' <param name="PPlano">archivo plano</param>
    ''' <remarks></remarks>
    Private Sub EncabezadoCifin(ByVal PPlano As StreamWriter)


        Dim Linea As String
        Dim MiRegistro As DatosPlanoCifin
        MiRegistro = New DatosPlanoCifin("ECifin")
        With MiRegistro

            .TipoReg.Valor = 1
            .CodigoPaquete.Valor = "06"
            .TipoEntidad.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrTipoEntCifin")
            .CodigoEntidad.Valor = Cl_FuncionesBD.GetEmpresaCampoString("StrCodEntCifin")
            .Reservado.Valor = ""
            .TipoReporte.Valor = "01"
            .FechaCorte.Valor = Cl_FuncionesFecha.Ano4(DatFechaCorte.EditValue) & Cl_FuncionesFecha.Mes2(DatFechaCorte.EditValue) & Cl_FuncionesFecha.Dia2(DatFechaCorte.EditValue)


            Linea = ""
            Linea = FormateaCampo(.TipoReg)
            Linea += CaracterDataCredito & FormateaCampo(.CodigoPaquete)
            Linea += CaracterDataCredito & FormateaCampo(.TipoEntidad)
            Linea += CaracterDataCredito & FormateaCampo(.CodigoEntidad)
            Linea += CaracterDataCredito & FormateaCampo(.Reservado)
            Linea += CaracterDataCredito & FormateaCampo(.TipoReporte)
            Linea += CaracterDataCredito & FormateaCampo(.FechaCorte)
            PPlano.WriteLine(Linea)
            PPlano.Flush()

        End With

    End Sub
    ''' <summary>
    ''' Cierra el formato de CIFIN
    ''' </summary>
    ''' <param name="PPlano"></param>
    ''' <remarks></remarks>
    Private Sub TotalCifin(ByVal PPlano As StreamWriter)


        Dim Linea As String
        Dim MiRegistro As DatosPlanoCifin
        MiRegistro = New DatosPlanoCifin("ECifin")
        With MiRegistro
            .TipoReg.Valor = 9
            .TotalReg.Valor = IntTotalReg + 2
            .RegistroTipo2.Valor = IntTotalReg
            .RegistroTipo3.Valor = 0
            .RegistroTipo4.Valor = 0

            Linea = ""
            Linea += CaracterDataCredito & FormateaCampo(.TipoReg)
            Linea += CaracterDataCredito & FormateaCampo(.TotalReg)
            Linea += CaracterDataCredito & FormateaCampo(.RegistroTipo2)
            Linea += CaracterDataCredito & FormateaCampo(.RegistroTipo3)
            Linea += CaracterDataCredito & FormateaCampo(.RegistroTipo4)
            PPlano.WriteLine(Linea)
            PPlano.Flush()

        End With

    End Sub

End Class
