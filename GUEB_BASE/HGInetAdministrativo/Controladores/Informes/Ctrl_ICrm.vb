Imports FworkHgi
Imports System.IO
''' <summary>
''' Clase controladora del formulario Reportes 
''' </summary>
''' <remarks></remarks>

Public Class Ctrl_ICrm
    Public Structure Relaciones
        Dim StrRelacion As String
        Dim BolRelacion As Boolean
    End Structure
    Private Forma As FrmICrm
    Dim StrCondicion As String = ""
    Dim IntExpresado As Long = 1
    Dim PintAlto As Integer
    Dim PintArr As Integer

    Dim RelTercero As Relaciones
    Dim RelTipoTercero As Relaciones
    Dim PReferencia As Relaciones
    Dim PActividad As Relaciones
    Dim RelDependencia As Relaciones
    Dim RelEstado As Relaciones
    Dim RelUsuario As Relaciones
    Dim PDiagnostico As Relaciones
    Dim PTipo As Relaciones
    Dim PTipoI As Relaciones
    Dim PTipoD As Relaciones
    Dim PCausa As Relaciones
    Dim pCargo As Relaciones
    Dim RelSucursal As Relaciones
    Dim PProveedor As Relaciones
    Dim RelCompetidor As Relaciones
    Dim RelTerceroParametro1 As Relaciones
    Dim RelTerceroParametro2 As Relaciones
    Dim RelCRMParametro1 As Relaciones
    Dim RelCRMParametro2 As Relaciones
    Dim RelCRMParametro3 As Relaciones
    Dim RelCRMParametro4 As Relaciones
    Dim RelOportunidad As Relaciones
    Dim RelDetalle As Relaciones
    Dim PVendedor As Relaciones
    Dim RelFuente As Relaciones
    Dim RelResultado As Relaciones
    Dim RelVersion As Relaciones
    Dim RelArea As Relaciones
    Dim RelAgendaEstadoEs As Relaciones
    Dim RelAgendaEstadoCl As Relaciones
    Dim RelUsuarioAsignado As Relaciones
    Dim RelUsuarioEmail As Relaciones
    Dim RelTransaccion As Relaciones
    Dim RelDocumento As Relaciones


    Sub New(ByVal _forma As FrmICrm)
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
                Case "Agenda"

                    ImprimirAgenda(Forma.GrupoReporte, Fuente, Tamano)
                Case "Casos"

                    ImprimirCasos(Forma.GrupoReporte, Fuente, Tamano)
                Case "Casos validacion"
                    ImprimirCasosValidacion(Forma.GrupoReporte, Fuente, Tamano)
                Case "Cumplimiento Fechas"
                    ImprimirCumplimientoFechas(Forma.GrupoReporte, Fuente, Tamano)

                Case "Tiempos"
                    ImprimirTiempos(Forma.GrupoReporte, Fuente, Tamano)
                Case "Oportunidades"

                    ImprimirOportunidades(Forma.GrupoReporte, Fuente, Tamano)
                Case "Contratos"
                    ImprimirContratos(Forma.GrupoReporte, Fuente, Tamano)
                Case "Gestion Op"

                    ImprimirGestionOp(Forma.GrupoReporte, Fuente, Tamano)
                Case Else
                    Cl_FuncionesForms.NoInforme()

            End Select






        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub QuitaRelaciones()

        RelSucursal.BolRelacion = False
        RelTercero.BolRelacion = False
        RelTipoTercero.BolRelacion = False
        RelOportunidad.BolRelacion = False
        PReferencia.BolRelacion = False
        RelUsuario.BolRelacion = False
        PActividad.BolRelacion = False
        RelDetalle.BolRelacion = False
        PProveedor.BolRelacion = False
        RelCompetidor.BolRelacion = False
        RelTerceroParametro1.BolRelacion = False
        RelTerceroParametro2.BolRelacion = False

        RelEstado.BolRelacion = False
        PDiagnostico.BolRelacion = False
        RelVersion.BolRelacion = False

        RelArea.BolRelacion = False
        RelAgendaEstadoEs.BolRelacion = False
        RelAgendaEstadoCl.BolRelacion = False
        RelDependencia.BolRelacion = False
        PCausa.BolRelacion = False
        PTipo.BolRelacion = False
        PTipoI.BolRelacion = False
        PTipoD.BolRelacion = False
        PVendedor.BolRelacion = False
        RelFuente.BolRelacion = False
        RelResultado.BolRelacion = False
        pCargo.BolRelacion = False
        RelUsuarioAsignado.BolRelacion = False
        RelUsuarioEmail.BolRelacion = False
        RelCRMParametro1.BolRelacion = False
        RelCRMParametro2.BolRelacion = False
        RelCRMParametro3.BolRelacion = False
        RelCRMParametro4.BolRelacion = False

    End Sub
    Private Sub SetRelaciones()
        Select Case Forma.Informe.CboInforme.Text
            Case "Agenda"
                RelTercero.StrRelacion = "INNER JOIN TblTerceros ON TblCitas.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                RelUsuario.StrRelacion = "INNER JOIN TblUsuarios ON TblCitas.StrUsuario = TblUsuarios.StrIdUsuario" & vbCrLf
                PActividad.StrRelacion = "INNER JOIN TblActividades ON TblActividades.StrIdActividad = TblCitas.StrActividad" & vbCrLf
                RelDependencia.StrRelacion = "LEFT JOIN TblVinculados ON TblCitas.StrVinculado = TblVinculados.IntIdVinculado and TblCitas.StrTercero = TblVinculados.StrTercero" & vbCrLf
                RelOportunidad.StrRelacion = "INNER JOIN TblOportunidades ON TblCitas.Oportunidad = TblOportunidades.IdOportunidad" & vbCrLf
                RelArea.StrRelacion = "LEFT JOIN TblAreas ON TblUsuarios.StrArea = TblAreas.StrIdArea" & vbCrLf
                RelAgendaEstadoEs.StrRelacion = "LEFT JOIN TblAgendaEstados as TblAgendaEstadoEs ON TblCitas.IntEstado = TblAgendaEstadoEs.IntCodigo And TblAreas.StrIdArea = TblAgendaEstadoEs.StrIdArea And TblAgendaEstadoEs.IntTipo = 2" & vbCrLf
                RelAgendaEstadoCl.StrRelacion = "LEFT JOIN TblAgendaEstados as TblAgendaEstadoCl ON TblCitas.IntClasificacion = TblAgendaEstadoCl.IntCodigo And TblAreas.StrIdArea = TblAgendaEstadoCl.StrIdArea And TblAgendaEstadoCl.IntTipo = 1" & vbCrLf
                RelCRMParametro3.StrRelacion = "INNER JOIN TblCrmParametro3 ON TblCitas.StrParametro1 = TblCrmParametro3.StrIdParametro" & vbCrLf
            Case "Casos", "Casos validacion", "Cumplimiento Fechas", "Tiempos"
                RelTercero.StrRelacion = "INNER JOIN TblTerceros ON TblEventos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                RelUsuario.StrRelacion = "LEFT JOIN TblUsuarios ON TblEventos.StrAtendio = TblUsuarios.StrIdUsuario" & vbCrLf
                RelDetalle.StrRelacion = "LEFT  JOIN TblDetalleEventos ON TblEventos.IntEmpresa = TblDetalleEventos.IntEmpresa And TblEventos.IntIdEvento = TblDetalleEventos.IntEvento" & vbCrLf
                PActividad.StrRelacion = "LEFT JOIN TblActividades ON TblActividades.StrIdActividad = TblDetalleEventos.StrActividad" & vbCrLf
                PReferencia.StrRelacion = "LEFT JOIN TblReferencias ON TblEventos.StrReferencia = TblReferencias.StrIdReferencia" & vbCrLf
                PDiagnostico.StrRelacion = "LEFT JOIN TblDiagnosticos ON TblEventos.StrDiagnostico = TblDiagnosticos.StrIdDiagnostico" & vbCrLf
                PCausa.StrRelacion = "LEFT JOIN TblCausas ON TblEventos.StrCausa = TblCausas.StrIdCausa" & vbCrLf
                PTipo.StrRelacion = "LEFT JOIN TblTiposEvento ON TblEventos.StrTipoEvento = TblTiposEvento.StrIdTipo" & vbCrLf
                PTipoI.StrRelacion = "LEFT JOIN TblTiposEvento as TblTiposEvento_I ON TblEventos.StrTipoEventoI = TblTiposEvento_I.StrIdTipo" & vbCrLf
                PTipoD.StrRelacion = "LEFT JOIN TblTiposEvento as TblTiposEvento_D ON TblDetalleEventos.StrTipoEvento = TblTiposEvento_D.StrIdTipo" & vbCrLf
                RelEstado.StrRelacion = "LEFT JOIN TblEstado ON TblEventos.IntEstado = TblEstado.IntIdEstado" & vbCrLf
                RelVersion.StrRelacion = "LEFT JOIN TblVersiones ON TblEventos.StrVersion = TblVersiones.StrIdVersion" & vbCrLf
                RelArea.StrRelacion = "LEFT JOIN TblAreas ON TblEventos.StrArea = TblAreas.StrIdArea" & vbCrLf
                RelUsuarioAsignado.StrRelacion = "LEFT JOIN TblUsuarios ON TblEventos.StrUsuarioAsignado = TblUsuarios.StrIdUsuario" & vbCrLf
                RelTransaccion.StrRelacion = "LEFT JOIN TblTransacciones ON TblEventos.IntEmpresa = TblTransacciones.IntEmpresa and TblEventos.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
                RelDocumento.StrRelacion = "LEFT JOIN TblDocumentos ON TblEventos.IntEmpresa = TblDocumentos.IntEmpresa and TblEventos.IntTransaccion = TblDocumentos.IntTransaccion and TblEventos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
                RelUsuarioEmail.StrRelacion = "LEFT JOIN TblUsuarios as TblUsuariosEmail ON TblDetalleEventos.StrUsuarioEmail = TblUsuariosEmail.StrIdUsuario" & vbCrLf
                RelCRMParametro4.StrRelacion = "LEFT JOIN TblCrmParametro4 ON TblCrmParametro4.StrIdParametro = TblEventos.StrParametro4" & vbCrLf
            Case "Oportunidades"
                RelUsuario.StrRelacion = "INNER JOIN TblUsuarios ON TblOportunidades.Usuario = TblUsuarios.StrIdUsuario" & vbCrLf
                PProveedor.StrRelacion = "INNER JOIN TblCompetidores ON TblOportunidades.PrActual = TblCompetidores.IdCompetidor" & vbCrLf
                RelCompetidor.StrRelacion = "INNER JOIN TblCompetidores as TblCompetidores_1 ON TblOportunidades.PrCompetidor = TblCompetidores_1.IdCompetidor" & vbCrLf
                RelTerceroParametro1.StrRelacion = "INNER JOIN TblTerParametro1 ON TblOportunidades.Parametro1 = TblTerParametro1.StrIdParametro" & vbCrLf
                RelTerceroParametro2.StrRelacion = "INNER JOIN TblTerParametro2 ON TblOportunidades.Parametro2 = TblTerParametro2.StrIdParametro" & vbCrLf
                PVendedor.StrRelacion = "INNER JOIN TblVendedores ON TblOportunidades.Vendedor = TblVendedores.StrIdVendedor" & vbCrLf
                RelFuente.StrRelacion = "INNER JOIN TblFuentes ON TblOportunidades.Fuente = TblFuentes.IdFuente" & vbCrLf
                RelEstado.StrRelacion = "INNER JOIN TblEstado ON TblOportunidades.Estado = TblEstado.IntIdEstado" & vbCrLf
                RelResultado.StrRelacion = "INNER JOIN TblResultados ON TblOportunidades.Resultado = TblResultados.IdResultado" & vbCrLf
                PCausa.StrRelacion = "INNER JOIN TblCausas ON TblOportunidades.Causa = TblCausas.StrIdCausa" & vbCrLf
                pCargo.StrRelacion = "INNER JOIN TblCargos ON TblOportunidades.Cargo = TblCargos.StrIdCargo" & vbCrLf
                RelOportunidad.StrRelacion = "" & vbCrLf
            Case "Contratos"
                RelTercero.StrRelacion = "INNER JOIN TblTerceros ON TblReferenciasTercero.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                RelTipoTercero.StrRelacion = "INNER JOIN TblTiposTercero ON TblTerceros.intTipotercero = TblTiposTercero.IntIdTipoTercero" & vbCrLf
                PReferencia.StrRelacion = "INNER JOIN TblReferencias ON TblReferenciasTercero.StrReferencia = TblReferencias.StrIdReferencia" & vbCrLf
            Case "Gestion Op"
                RelUsuario.StrRelacion = "INNER JOIN TblUsuarios ON TblOportunidades.Usuario = TblUsuarios.StrIdUsuario" & vbCrLf
                PProveedor.StrRelacion = "INNER JOIN TblCompetidores ON TblOportunidades.PrActual = TblCompetidores.IdCompetidor" & vbCrLf
                RelCompetidor.StrRelacion = "INNER JOIN TblCompetidores as TblCompetidores_1 ON TblOportunidades.PrCompetidor = TblCompetidores_1.IdCompetidor" & vbCrLf
                RelTerceroParametro1.StrRelacion = "INNER JOIN TblTerParametro1 ON TblOportunidades.Parametro1 = TblTerParametro1.StrIdParametro" & vbCrLf
                RelTerceroParametro2.StrRelacion = "INNER JOIN TblTerParametro2 ON TblOportunidades.Parametro2 = TblTerParametro2.StrIdParametro" & vbCrLf
                RelCRMParametro1.StrRelacion = "INNER JOIN TblCrmParametro1 ON TblOportunidades.StrCrmParametro1 = TblCrmParametro1.StrIdParametro" & vbCrLf
                RelCRMParametro2.StrRelacion = "INNER JOIN TblCrmParametro2 ON TblOportunidades.StrCrmParametro2 = TblCrmParametro2.StrIdParametro" & vbCrLf


                PVendedor.StrRelacion = "INNER JOIN TblVendedores ON TblOportunidades.Vendedor = TblVendedores.StrIdVendedor" & vbCrLf
                RelFuente.StrRelacion = "INNER JOIN TblFuentes ON TblOportunidades.Fuente = TblFuentes.IdFuente" & vbCrLf
                RelSucursal.StrRelacion = "INNER JOIN TblSucursales ON TblVendedores.StrSucursal = TblSucursales.StrIdSucursal" & vbCrLf
                RelEstado.StrRelacion = "INNER JOIN TblEstado ON TblOportunidades.Estado = TblEstado.IntIdEstado" & vbCrLf
                'RelResultado.StrRelacion = "INNER JOIN TblResultados ON TblOportunidades.Resultado = TblResultados.IdResultado" & vbCrLf
                PCausa.StrRelacion = "INNER JOIN TblCausas ON TblOportunidades.Causa = TblCausas.StrIdCausa" & vbCrLf
                pCargo.StrRelacion = "INNER JOIN TblCargos ON TblOportunidades.Cargo = TblCargos.StrIdCargo" & vbCrLf
                RelOportunidad.StrRelacion = "" & vbCrLf
            Case Else
                Cl_FuncionesForms.NoInforme()

        End Select

    End Sub
    Public Sub EvaluarListas(ByVal PGrupoNivel As GruposReporte)
        EvaluarCampos(PGrupoNivel)

    End Sub
    Private Sub EvaluarCampos(ByRef PGrupoReporte As GruposReporte)
        Dim j As Integer
        For j = 1 To PGrupoReporte.VItems
            PGrupoReporte.LimpiarCampos(j)
            If PGrupoReporte.AGrupoRep(j).Campo <> "" Then


                With PGrupoReporte.ACampos(j)
                    Select Case Forma.Informe.CboInforme.Text
                        Case "Agenda"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Area"
                                    .StrCampoC = " TblAreas.StrIdArea"
                                    .StrCampoD = " TblAreas.StrDescripcion"
                                    RelArea.BolRelacion = True
                                    RelUsuario.BolRelacion = True
                                Case "Actividad"
                                    PActividad.BolRelacion = True
                                    .StrCampoC = " TblActividades.StrIdActividad "
                                    .StrCampoD = " TblActividades.StrDescripcion "

                                Case "Dependencia"
                                    .StrCampoC = "TblVinculados.IntIdVinculado "
                                    .StrCampoD = "TblVinculados.StrNombre "
                                    RelDependencia.BolRelacion = True

                                Case "Clasificacion"
                                    .StrCampoC = "TblCitas.IntClasificacion"
                                    .StrCampoD = "TblAgendaEstadoCl.StrNombre"
                                    RelAgendaEstadoCl.BolRelacion = True
                                    RelArea.BolRelacion = True
                                Case "Estado"
                                    .StrCampoC = "TblCitas.IntEstado"
                                    .StrCampoD = "TblAgendaEstadoEs.StrNombre"
                                    RelAgendaEstadoEs.BolRelacion = True
                                    RelArea.BolRelacion = True
                                Case "Tercero"
                                    .StrCampoC = " TblTerceros.StrIdTercero "
                                    .StrCampoD = " TblTerceros.StrNombre "
                                    RelTercero.BolRelacion = True
                                Case "Oportunidad"
                                    .StrCampoC = " TblOportunidades.IdOportunidad "
                                    .StrCampoD = " TblOportunidades.Nombre "
                                    RelOportunidad.BolRelacion = True
                                Case "Usuario"
                                    .StrCampoC = " TblUsuarios.StrIdUsuario "
                                    .StrCampoD = " TblUsuarios.StrNombre "
                                    RelUsuario.BolRelacion = True

                                Case "Fecha"
                                    .StrCampoC = " left(TblCitas.DatInicio,11) "
                                    '.StrCampoC = " Convert(varchar, datinicio, 101)"
                                    .StrCampoC = " cast(left(TblCitas.DatInicio,11) as datetime)"

                                Case "Cita"
                                    .StrCampoC = " TblCitas.DatInicio "
                                    .StrCampoD = " TblCitas.StrUsuario "
                                    .StrCampo1 = " TblTerceros.StrNombre "
                                    .StrCampo2 = " TblCitas.StrObservaciones "
                                    .StrCampo3 = " TblCitas.IntEstado "
                                    RelTercero.BolRelacion = True
                                    'RelDetalle1.BolRelacion = True

                                Case Cl_VariablesGlobales.CRMParametro3
                                    .StrCampoC = "TblCrmParametro3.StrIdParametro"
                                    .StrCampoD = "TblCrmParametro3.StrDescripcion"
                                    RelCRMParametro3.BolRelacion = True
                                Case ""
                                Case Else
                                    Cl_FuncionesForms.NoCampo()
                            End Select
                        Case "Casos"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Actividad", "NivelD"
                                    .StrCampoC = " TblDetalleEventos.DatFecha "
                                    .StrCampoD = " TblActividades.StrDescripcion "
                                    .StrCampo1 = " TblDetalleEventos.StrAtendio "
                                    .StrCampo2 = " TblDetalleEventos.StrDetalle"
                                    .StrCampo3 = " TblDetalleEventos.IntNivel"
                                    PActividad.BolRelacion = True
                                    RelDetalle.BolRelacion = True
                                Case "TipoD"
                                    '.StrCampoC = " TblDetalleEventos.DatFecha "
                                    '.StrCampoD = " TblActividades.StrDescripcion "
                                    '.StrCampo1 = " TblDetalleEventos.StrAtendio "
                                    '.StrCampo2 = " TblDetalleEventos.StrDetalle"
                                    '.StrCampo3 = " TblDetalleEventos.IntNivel"

                                    .StrCampoC = " TblTiposEvento_D.StrIdTipo "
                                    .StrCampoD = " TblTiposEvento_D.StrDescripcion "
                                    PTipoD.BolRelacion = True
                                    RelDetalle.BolRelacion = True
                                Case "Caso"
                                    .StrCampoC = " TblEventos.IntIdEvento "
                                    .StrCampoD = " TblTerceros.StrNombre "
                                    .StrCampo1 = " TblEventos.DatFecha "
                                    .StrCampo2 = " TblEventos.DatFechaSol "
                                    .StrCampo3 = " TblEventos.DatFechaCerro "
                                    RelTercero.BolRelacion = True
                                    'PDetalle.BolRelacion = True
                                Case "CasoDet"
                                    .StrCampoC = " TblEventos.IntIdEvento "
                                    .StrCampoD = " TblTerceros.StrNombre "
                                    .StrCampo1 = " TblEventos.DatFecha "
                                    .StrCampo2 = " TblEventos.DatFechaSol "
                                    .StrCampo3 = " TblEventos.DatFechaCerro "
                                    .StrCampo4 = " TblEventos.StrDescripcion "
                                    .StrCampo5 = " TblEventos.StrSolucion "
                                    RelTercero.BolRelacion = True
                                    'PDetalle.BolRelacion = True
                                Case "Causa"
                                    .StrCampoC = " TblCausas.StrIdCausa "
                                    .StrCampoD = " TblCausas.StrDescripcion "
                                    PCausa.BolRelacion = True
                                Case "Diagnostico"
                                    .StrCampoC = " TblDiagnosticos.StrIdDiagnostico "
                                    .StrCampoD = " TblDiagnosticos.StrDescripcion "
                                    PDiagnostico.BolRelacion = True
                                Case "Documento"
                                    .StrCampoC = " tblDocumentos.IntDocumento "
                                    RelDocumento.BolRelacion = True
                                Case "Estado"
                                    .StrCampoC = " TblEstado.IntIdEstado "
                                    .StrCampoD = " TblEstado.StrDescripcion "
                                    RelEstado.BolRelacion = True
                                Case "Fecha"
                                    .StrCampoC = " cast(left(TblEventos.DatFecha,11) as datetime)"

                                Case "Nivel"
                                    .StrCampoC = " TblEventos.IntNivel "
                                    .StrCampoD = " TblEventos.IntNivel "


                                Case "Tercero"
                                    .StrCampoC = " TblTerceros.StrIdTercero "
                                    .StrCampoD = " TblTerceros.StrNombre "
                                    RelTercero.BolRelacion = True

                                Case "Referencia"
                                    .StrCampoC = " TblReferencias.StrIdReferencia "
                                    .StrCampoD = " TblReferencias.StrDescripcion "
                                    PReferencia.BolRelacion = True
                                Case "Tipo"
                                    .StrCampoC = " TblTiposEvento.StrIdTipo "
                                    .StrCampoD = " TblTiposEvento.StrDescripcion "
                                    PTipo.BolRelacion = True
                                Case "Tipo Inicial"
                                    .StrCampoC = " TblTiposEvento_I.StrIdTipo "
                                    .StrCampoD = " TblTiposEvento_I.StrDescripcion "
                                    PTipoI.BolRelacion = True
                                Case "Transaccion"
                                    .StrCampoC = " TblTransacciones.IntIdTransaccion "
                                    .StrCampoD = " TblTransacciones.StrDescripcion "
                                    RelTransaccion.BolRelacion = True
                                Case "Usuario"
                                    .StrCampoC = " TblUsuarios.StrIdUsuario "
                                    .StrCampoD = " TblUsuarios.StrNombre "
                                    RelUsuario.BolRelacion = True
                                Case "UsuarioAsignado"
                                    .StrCampoC = " TblUsuarios.StrIdUsuario "
                                    .StrCampoD = " TblUsuarios.StrNombre "
                                    RelUsuarioAsignado.BolRelacion = True
                                Case "UsuarioEmail"
                                    .StrCampoC = " TblUsuariosEmail.StrIdUsuario "
                                    .StrCampoD = " TblUsuariosEmail.StrNombre "

                                    RelDetalle.BolRelacion = True
                                    RelUsuarioEmail.BolRelacion = True

                                Case Cl_VariablesGlobales.CRMParametro4
                                    .StrCampoC = "TblCrmParametro4.StrIdParametro"
                                    .StrCampoD = "TblCrmParametro4.StrDescripcion"
                                    RelCRMParametro4.BolRelacion = True

                                Case "Version"
                                    .StrCampoC = " TblVersiones.StrIdVersion "
                                    .StrCampoD = " TblVersiones.StrDescripcion "
                                    RelVersion.BolRelacion = True
                                Case "Area"
                                    .StrCampoC = " TblAreas.StrIdArea "
                                    .StrCampoD = " TblAreas.StrDescripcion "
                                    RelArea.BolRelacion = True
                                Case ""



                                Case Else

                                    Cl_FuncionesForms.NoCampo()
                            End Select
                        Case "Casos validacion", "Cumplimiento Fechas"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Actividad", "NivelD"
                                    .StrCampoC = " TblDetalleEventos.DatFecha "
                                    .StrCampoD = " TblActividades.StrDescripcion "
                                    .StrCampo1 = " TblDetalleEventos.StrAtendio "
                                    .StrCampo2 = " TblDetalleEventos.StrDetalle"
                                    .StrCampo3 = " TblDetalleEventos.IntNivel"
                                    PActividad.BolRelacion = True
                                    RelDetalle.BolRelacion = True
                                Case "TipoD"
                                    .StrCampoC = " TblTiposEvento_D.StrIdTipo "
                                    .StrCampoD = " TblTiposEvento_D.StrDescripcion "
                                    PTipoD.BolRelacion = True
                                    RelDetalle.BolRelacion = True
                                Case "Caso"
                                    .StrCampoC = " TblEventos.IntIdEvento "
                                    .StrCampoD = " TblTerceros.StrNombre "
                                    .StrCampo1 = " TblEventos.DatFecha "
                                    .StrCampo2 = " TblEventos.DatFechaProy "
                                    .StrCampo3 = " TblEventos.DatFecha2 "
                                    RelTercero.BolRelacion = True
                                Case "CasoDet"
                                    .StrCampoC = " TblEventos.IntIdEvento "
                                    .StrCampoD = " TblTerceros.StrNombre "
                                    .StrCampo1 = " TblEventos.DatFecha "
                                    .StrCampo2 = " TblEventos.DatFechaProy "
                                    .StrCampo3 = " TblEventos.DatFecha2 "
                                    .StrCampo4 = " TblEventos.StrDescripcion "
                                    .StrCampo5 = " TblEventos.StrSolucion "
                                    RelTercero.BolRelacion = True
                                Case "Causa"
                                    .StrCampoC = " TblCausas.StrIdCausa "
                                    .StrCampoD = " TblCausas.StrDescripcion "
                                    PCausa.BolRelacion = True
                                Case "Diagnostico"
                                    .StrCampoC = " TblDiagnosticos.StrIdDiagnostico "
                                    .StrCampoD = " TblDiagnosticos.StrDescripcion "
                                    PDiagnostico.BolRelacion = True
                                Case "Documento"
                                    .StrCampoC = " tblDocumentos.IntDocumento "
                                    RelDocumento.BolRelacion = True
                                Case "Estado"
                                    .StrCampoC = " TblEstado.IntIdEstado "
                                    .StrCampoD = " TblEstado.StrDescripcion "
                                    RelEstado.BolRelacion = True
                                Case "Fecha"
                                    .StrCampoC = " cast(left(TblEventos.DatFecha,11) as datetime)"
                                Case "Mes"
                                    .StrCampoC = "Year(TblEventos.DatFecha)"
                                    .StrCampoD = "Month(TblEventos.DatFecha)"
                                Case "Nivel"
                                    .StrCampoC = " TblEventos.IntNivel "
                                    .StrCampoD = " TblEventos.IntNivel "


                                Case "Tercero"
                                    .StrCampoC = " TblTerceros.StrIdTercero "
                                    .StrCampoD = " TblTerceros.StrNombre "
                                    RelTercero.BolRelacion = True

                                Case "Referencia"
                                    .StrCampoC = " TblReferencias.StrIdReferencia "
                                    .StrCampoD = " TblReferencias.StrDescripcion "
                                    PReferencia.BolRelacion = True
                                Case "Tipo"
                                    .StrCampoC = " TblTiposEvento.StrIdTipo "
                                    .StrCampoD = " TblTiposEvento.StrDescripcion "
                                    PTipo.BolRelacion = True
                                Case "Tipo Inicial"
                                    .StrCampoC = " TblTiposEvento_I.StrIdTipo "
                                    .StrCampoD = " TblTiposEvento_I.StrDescripcion "
                                    PTipoI.BolRelacion = True
                                Case "Transaccion"
                                    .StrCampoC = " TblTransacciones.IntIdTransaccion "
                                    .StrCampoD = " TblTransacciones.StrDescripcion "
                                    RelTransaccion.BolRelacion = True
                                Case "Usuario"
                                    .StrCampoC = " TblUsuarios.StrIdUsuario "
                                    .StrCampoD = " TblUsuarios.StrNombre "
                                    RelUsuario.BolRelacion = True
                                Case "UsuarioAsignado"
                                    .StrCampoC = " TblUsuarios.StrIdUsuario "
                                    .StrCampoD = " TblUsuarios.StrNombre "
                                    RelUsuarioAsignado.BolRelacion = True
                                Case "Version"
                                    .StrCampoC = " TblVersiones.StrIdVersion "
                                    .StrCampoD = " TblVersiones.StrDescripcion "
                                    RelVersion.BolRelacion = True
                                Case "Area"
                                    .StrCampoC = " TblAreas.StrIdArea "
                                    .StrCampoD = " TblAreas.StrDescripcion "
                                    RelArea.BolRelacion = True
                                Case ""
                                Case Else

                                    Cl_FuncionesForms.NoCampo()
                            End Select
                        Case "Tiempos"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Caso"
                                    .StrCampoC = " TblEventos.IntIdEvento "
                                    .StrCampoD = " TblTerceros.StrNombre "
                                    RelTercero.BolRelacion = True
                                Case "Fecha"
                                    .StrCampoC = " cast(left(TblEventos.DatFecha,11) as datetime)"
                                Case "Mes"
                                    .StrCampoC = "Year(TblEventos.DatFecha)"
                                    .StrCampoD = "Month(TblEventos.DatFecha)"
                                Case "Tercero"
                                    .StrCampoC = " TblTerceros.StrIdTercero "
                                    .StrCampoD = " TblTerceros.StrNombre "
                                    RelTercero.BolRelacion = True
                                Case "Tipo"
                                    .StrCampoC = " TblTiposEvento.StrIdTipo "
                                    .StrCampoD = " TblTiposEvento.StrDescripcion "
                                    PTipo.BolRelacion = True
                            End Select

                        Case "Oportunidades"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Actividad"
                                    .StrCampoC = "TblActividades.StrIdActividad"
                                    .StrCampoD = "TblActividades.StrDescripcion"
                                    PActividad.BolRelacion = True
                                Case "Proveedor"
                                    .StrCampoC = "TblCompetidores.IdCompetidor"
                                    .StrCampoD = "TblCompetidores.StrDescripcion"
                                    PProveedor.BolRelacion = True
                                Case "Competidor"
                                    .StrCampoC = "TblCompetidores_1.IdCompetidor"
                                    .StrCampoD = "TblCompetidores_1.StrDescripcion"
                                    RelCompetidor.BolRelacion = True
                                Case "Fuente"
                                    .StrCampoC = "TblFuentes.IdFuente"
                                    .StrCampoD = "TblFuentes.Descripcion"
                                    RelFuente.BolRelacion = True
                                Case "Estado"
                                    .StrCampoC = "TblEstado.IntIdEstado"
                                    .StrCampoD = "TblEstado.StrDescripcion"
                                    RelEstado.BolRelacion = True
                                Case "Tercero"
                                    .StrCampoC = "TblTerceros.StrIdTercero"
                                    .StrCampoD = "TblTerceros.StrNombre"
                                    RelTercero.BolRelacion = True
                                Case "Usuario"
                                    .StrCampoC = "TblUsuarios.StrIdUsuario"
                                    .StrCampoD = "TblUsuarios.StrNombre"
                                    RelUsuario.BolRelacion = True

                                Case "Fecha Inicio"
                                    .StrCampoC = "cast(left(TblOportunidades.Fecha,11) as datetime)"
                                Case "Fecha Cierre"
                                    .StrCampoC = "cast(left(TblOportunidades.FechaCierre,11) as datetime)"
                                Case "Fecha Cierre Est"
                                    .StrCampoC = "cast(left(TblOportunidades.CierreEst,11) as datetime)"

                                Case "Vendedor"
                                    .StrCampoC = "TblVendedores.StrIdVendedor"
                                    .StrCampoD = "TblVendedores.StrNombre"
                                    PVendedor.BolRelacion = True
                                Case "Oportunidad"
                                    .StrCampoC = "TblOportunidades.IdOportunidad"
                                    .StrCampoD = "TblOportunidades.Nombre"
                                    .StrCampo1 = "TblOportunidades.Contacto"
                                    .StrCampo2 = "TblOportunidades.Telefono"
                                    .StrCampo3 = "TblOportunidades.Email"
                                    .StrCampo4 = "TblOportunidades.Interes"
                                    .StrCampo5 = "TblOportunidades.Presupuesto"
                                    '.StrCampo2 = " TblOportunidades.Observaciones "
                                    RelOportunidad.BolRelacion = True
                                Case "Resultado"
                                    .StrCampoC = "TblResultados.IdResultado"
                                    .StrCampoD = "TblResultados.StrDescripcion"
                                    RelResultado.BolRelacion = True
                                Case "Causa"
                                    .StrCampoC = "TblCausas.StrIdCausa"
                                    .StrCampoD = "TblCausas.StrDescripcion"
                                    PCausa.BolRelacion = True
                                Case "Cargo"
                                    .StrCampoC = "TblCargos.StrIdCargo"
                                    .StrCampoD = "TblCargos.StrNombre"
                                    pCargo.BolRelacion = True
                                Case Cl_VariablesGlobales.TerParametro1
                                    .StrCampoC = "TblTerParametro1.StrIdParametro"
                                    .StrCampoD = "TblTerParametro1.StrDescripcion"
                                    RelTerceroParametro1.BolRelacion = True
                                Case Cl_VariablesGlobales.TerParametro2
                                    .StrCampoC = "TblTerParametro2.StrIdParametro"
                                    .StrCampoD = "TblTerParametro2.StrDescripcion"
                                    RelTerceroParametro2.BolRelacion = True
                                Case "Detalle"
                                    .StrCampoC = "TblOportunidades.Interes"
                                    .StrCampoD = "TblOportunidades.Observaciones"
                                    RelDetalle.BolRelacion = True
                                Case ""
                                Case Else
                                    Cl_FuncionesForms.NoCampo()
                            End Select
                        Case "Contratos"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "FechaI"
                                    .StrCampoC = "TblReferenciasTercero.DatFechaI"
                                    PReferencia.BolRelacion = True
                                Case "Referencia"
                                    .StrCampoC = "TblReferencias.StrIdReferencia "
                                    .StrCampoD = "TblReferencias.StrDescripcion "
                                    PReferencia.BolRelacion = True
                                Case "Renovacion"
                                    .StrCampoC = "TblReferenciasTercero.Intrenovacion"
                                    PReferencia.BolRelacion = True
                                Case "Tercero"
                                    .StrCampoC = "TblTerceros.StrIdTercero "
                                    .StrCampoD = "TblTerceros.StrNombre "
                                    RelTercero.BolRelacion = True
                                Case "TipoTercero"
                                    .StrCampoC = "TblTiposTercero.IntIdTipoTercero" & vbCrLf
                                    .StrCampoD = "TblTiposTercero.StrDescripcion" & vbCrLf
                                    RelTipoTercero.BolRelacion = True
                                    RelTercero.BolRelacion = True
                                Case ""
                                Case Else
                                    Cl_FuncionesForms.NoCampo()
                            End Select
                        Case "Gestion Op"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Actividad"
                                    .StrCampoC = "TblActividades.StrIdActividad"
                                    .StrCampoD = "TblActividades.StrDescripcion"
                                    PActividad.BolRelacion = True
                                Case "Proveedor"
                                    .StrCampoC = "TblCompetidores.IdCompetidor"
                                    .StrCampoD = "TblCompetidores.StrDescripcion"
                                    PProveedor.BolRelacion = True
                                Case "Competidor"
                                    .StrCampoC = "TblCompetidores_1.IdCompetidor"
                                    .StrCampoD = "TblCompetidores_1.StrDescripcion"
                                    RelCompetidor.BolRelacion = True
                                Case "Fuente"
                                    .StrCampoC = "TblFuentes.IdFuente"
                                    .StrCampoD = "TblFuentes.Descripcion"
                                    RelFuente.BolRelacion = True
                                Case "Estado"
                                    .StrCampoC = "TblEstado.IntIdEstado"
                                    .StrCampoD = "TblEstado.StrDescripcion"
                                    RelEstado.BolRelacion = True
                                Case "Sucursal"
                                    .StrCampoC = "TblSucursales.StrIdSucursal"
                                    .StrCampoD = "TblSucursales.StrDescripcion"
                                    RelSucursal.BolRelacion = True
                                    PVendedor.BolRelacion = True
                                Case "Tercero"
                                    .StrCampoC = "TblTerceros.StrIdTercero"
                                    .StrCampoD = "TblTerceros.StrNombre"
                                    RelTercero.BolRelacion = True
                                Case "Usuario"
                                    .StrCampoC = "TblUsuarios.StrIdUsuario"
                                    .StrCampoD = "TblUsuarios.StrNombre"
                                    RelUsuario.BolRelacion = True
                                Case "Fecha Inicio"
                                    .StrCampoC = "cast(left(TblOportunidades.Fecha,11) as datetime)"
                                Case "Fecha Cierre"
                                    .StrCampoC = "cast(left(TblOportunidades.FechaCierre,11) as datetime)"
                                Case "Fecha Cierre Est"
                                    .StrCampoC = "cast(left(TblOportunidades.CierreEst,11) as datetime)"
                                Case "Vendedor"
                                    .StrCampoC = "TblVendedores.StrIdVendedor"
                                    .StrCampoD = "TblVendedores.StrNombre"
                                    PVendedor.BolRelacion = True
                                Case "Oportunidad"
                                    .StrCampoC = "TblOportunidades.IdOportunidad"
                                    .StrCampoD = "TblOportunidades.Nombre"
                                    RelOportunidad.BolRelacion = True

                                Case "Resultado"
                                    .StrCampoC = "TblResultados.IdResultado"
                                    .StrCampoD = "TblResultados.StrDescripcion"
                                    RelResultado.BolRelacion = True
                                Case "Causa"
                                    .StrCampoC = "TblCausas.StrIdCausa"
                                    .StrCampoD = "TblCausas.StrDescripcion"
                                    PCausa.BolRelacion = True
                                Case "Cargo"
                                    .StrCampoC = "TblCargos.StrIdCargo"
                                    .StrCampoD = "TblCargos.StrNombre"
                                    pCargo.BolRelacion = True
                                Case Cl_VariablesGlobales.TerParametro1
                                    .StrCampoC = "TblTerParametro1.StrIdParametro"
                                    .StrCampoD = "TblTerParametro1.StrDescripcion"
                                    RelTerceroParametro1.BolRelacion = True
                                Case Cl_VariablesGlobales.TerParametro2
                                    .StrCampoC = "TblTerParametro2.StrIdParametro"
                                    .StrCampoD = "TblTerParametro2.StrDescripcion"
                                    RelTerceroParametro2.BolRelacion = True
                                Case Cl_VariablesGlobales.CRMParametro1
                                    .StrCampoC = "TblCrmParametro1.StrIdParametro"
                                    .StrCampoD = "TblCrmParametro1.StrDescripcion"
                                    RelCRMParametro1.BolRelacion = True
                                Case Cl_VariablesGlobales.CRMParametro2
                                    .StrCampoC = "TblCrmParametro2.StrIdParametro"
                                    .StrCampoD = "TblCrmParametro2.StrDescripcion"
                                    RelCRMParametro2.BolRelacion = True
                                Case "Detalle"
                                    .StrCampoC = "TblOportunidades.Interes"
                                    .StrCampoD = "TblOportunidades.Observaciones"
                                    RelDetalle.BolRelacion = True
                                Case ""
                                Case Else
                                    Cl_FuncionesForms.NoCampo()
                            End Select
                        Case Else
                            Cl_FuncionesForms.NoInforme()
                    End Select
                End With
                PGrupoReporte.ValidaCamposSel(j, Forma.Informe)
            End If
        Next
    End Sub

    Private Function EvaluarRelaciones() As String
        Dim Strsql As String = ""

        If RelDetalle.BolRelacion Then
            Strsql += RelDetalle.StrRelacion
        End If
        If RelTercero.BolRelacion Then
            Strsql += RelTercero.StrRelacion
        End If
        If RelTipoTercero.BolRelacion Then
            Strsql += RelTipoTercero.StrRelacion
        End If
        If RelOportunidad.BolRelacion Then
            Strsql += RelOportunidad.StrRelacion
        End If
        If PReferencia.BolRelacion Then
            Strsql += PReferencia.StrRelacion
        End If
        If RelUsuario.BolRelacion Then
            Strsql += RelUsuario.StrRelacion
        End If
        If RelUsuarioAsignado.BolRelacion Then
            Strsql += RelUsuarioAsignado.StrRelacion
        End If
        If RelUsuarioEmail.BolRelacion Then
            Strsql += RelUsuarioEmail.StrRelacion
        End If
        If PVendedor.BolRelacion Then
            Strsql += PVendedor.StrRelacion
        End If
        If RelSucursal.BolRelacion Then
            Strsql += RelSucursal.StrRelacion
        End If


        If PActividad.BolRelacion Then
            Strsql += PActividad.StrRelacion
        End If
        If PProveedor.BolRelacion Then
            Strsql += PProveedor.StrRelacion
        End If
        If RelCompetidor.BolRelacion Then
            Strsql += RelCompetidor.StrRelacion
        End If
        If RelTerceroParametro1.BolRelacion Then
            Strsql += RelTerceroParametro1.StrRelacion
        End If
        If RelTerceroParametro2.BolRelacion Then
            Strsql += RelTerceroParametro2.StrRelacion
        End If
        If RelCRMParametro1.BolRelacion Then
            Strsql += RelCRMParametro1.StrRelacion
        End If
        If RelCRMParametro2.BolRelacion Then
            Strsql += RelCRMParametro2.StrRelacion
        End If
        If RelCRMParametro3.BolRelacion Then
            Strsql += RelCRMParametro3.StrRelacion
        End If
        If RelCRMParametro4.BolRelacion Then
            Strsql += RelCRMParametro4.StrRelacion
        End If
        If RelEstado.BolRelacion Then
            Strsql += RelEstado.StrRelacion
        End If
        If RelVersion.BolRelacion Then
            Strsql += RelVersion.StrRelacion
        End If
        If RelArea.BolRelacion Then
            Strsql += RelArea.StrRelacion
        End If
        If RelAgendaEstadoEs.BolRelacion Then
            Strsql += RelAgendaEstadoEs.StrRelacion
        End If
        If RelAgendaEstadoCl.BolRelacion Then
            Strsql += RelAgendaEstadoCl.StrRelacion
        End If
        If PCausa.BolRelacion Then
            Strsql += PCausa.StrRelacion
        End If
        If PDiagnostico.BolRelacion Then
            Strsql += PDiagnostico.StrRelacion
        End If
        If RelDependencia.BolRelacion Then
            Strsql += RelDependencia.StrRelacion
        End If

        If PTipo.BolRelacion Then
            Strsql += PTipo.StrRelacion
        End If
        If PTipoI.BolRelacion Then
            Strsql += PTipoI.StrRelacion
        End If
        If PTipoD.BolRelacion Then
            Strsql += PTipoD.StrRelacion
        End If

        If RelFuente.BolRelacion Then
            Strsql += RelFuente.StrRelacion
        End If
        If RelResultado.BolRelacion Then
            Strsql += RelResultado.StrRelacion
        End If
        If pCargo.BolRelacion Then
            Strsql += pCargo.StrRelacion
        End If
        If RelDocumento.BolRelacion Then
            Strsql += RelDocumento.StrRelacion
        End If
        If RelTransaccion.BolRelacion Then
            Strsql += RelTransaccion.StrRelacion
        End If

        Return Strsql

    End Function
    Public Sub CargarComboLista(ByVal Pinforme As String)
        Select Case Pinforme

            Case "Agenda"
                ReDim Forma.GrupoReporte.ALista(10)
                Forma.GrupoReporte.ALista(0) = "Actividad"
                Forma.GrupoReporte.ALista(1) = "Area"
                Forma.GrupoReporte.ALista(2) = "Cita"
                Forma.GrupoReporte.ALista(3) = "Clasificacion"
                Forma.GrupoReporte.ALista(4) = "Dependencia"
                Forma.GrupoReporte.ALista(5) = "Estado"
                Forma.GrupoReporte.ALista(6) = "Fecha"
                Forma.GrupoReporte.ALista(7) = "Oportunidad"
                Forma.GrupoReporte.ALista(8) = "Tercero"
                Forma.GrupoReporte.ALista(9) = "Usuario"
                Forma.GrupoReporte.ALista(10) = Cl_VariablesGlobales.CRMParametro3




            Case "Casos"
                ReDim Forma.GrupoReporte.ALista(21)
                Forma.GrupoReporte.ALista(0) = "Tercero"
                Forma.GrupoReporte.ALista(1) = "Usuario"
                Forma.GrupoReporte.ALista(2) = "Caso"
                Forma.GrupoReporte.ALista(3) = "CasoDet"
                Forma.GrupoReporte.ALista(4) = "Documento"
                Forma.GrupoReporte.ALista(5) = "Fecha"
                Forma.GrupoReporte.ALista(6) = "Estado"
                Forma.GrupoReporte.ALista(7) = "Diagnostico"
                Forma.GrupoReporte.ALista(8) = "Causa"
                Forma.GrupoReporte.ALista(9) = "Tipo"
                Forma.GrupoReporte.ALista(10) = "Nivel"
                Forma.GrupoReporte.ALista(11) = "Actividad"
                Forma.GrupoReporte.ALista(12) = "NivelD"
                Forma.GrupoReporte.ALista(13) = "Tipo Inicial"
                Forma.GrupoReporte.ALista(14) = "Version"
                Forma.GrupoReporte.ALista(15) = "TipoD"
                Forma.GrupoReporte.ALista(16) = "Transaccion"
                Forma.GrupoReporte.ALista(17) = "Referencia"
                Forma.GrupoReporte.ALista(18) = "Area"
                Forma.GrupoReporte.ALista(19) = "UsuarioAsignado"
                Forma.GrupoReporte.ALista(20) = "UsuarioEmail"
                Forma.GrupoReporte.ALista(21) = Cl_VariablesGlobales.CRMParametro4

            Case "Casos validacion"
                ReDim Forma.GrupoReporte.ALista(20)
                Forma.GrupoReporte.ALista(0) = "Tercero"
                Forma.GrupoReporte.ALista(1) = "Usuario"
                Forma.GrupoReporte.ALista(2) = "Caso"
                Forma.GrupoReporte.ALista(3) = "CasoDet"
                Forma.GrupoReporte.ALista(4) = "Documento"
                Forma.GrupoReporte.ALista(5) = "Fecha"
                Forma.GrupoReporte.ALista(6) = "Estado"
                Forma.GrupoReporte.ALista(7) = "Diagnostico"
                Forma.GrupoReporte.ALista(8) = "Causa"
                Forma.GrupoReporte.ALista(9) = "Tipo"
                Forma.GrupoReporte.ALista(10) = "Nivel"
                Forma.GrupoReporte.ALista(11) = "Actividad"
                Forma.GrupoReporte.ALista(12) = "NivelD"
                Forma.GrupoReporte.ALista(13) = "Tipo Inicial"
                Forma.GrupoReporte.ALista(14) = "Version"
                Forma.GrupoReporte.ALista(15) = "TipoD"
                Forma.GrupoReporte.ALista(16) = "Transaccion"
                Forma.GrupoReporte.ALista(17) = "Referencia"
                Forma.GrupoReporte.ALista(18) = "Area"
                Forma.GrupoReporte.ALista(19) = "Mes"

            Case "Cumplimiento Fechas"
                ReDim Forma.GrupoReporte.ALista(20)
                Forma.GrupoReporte.ALista(0) = "Tercero"
                Forma.GrupoReporte.ALista(1) = "Usuario"
                Forma.GrupoReporte.ALista(2) = "Caso"
                Forma.GrupoReporte.ALista(3) = "Documento"
                Forma.GrupoReporte.ALista(4) = "Fecha"
                Forma.GrupoReporte.ALista(5) = "Estado"
                Forma.GrupoReporte.ALista(6) = "Tipo"
                Forma.GrupoReporte.ALista(7) = "Nivel"
                Forma.GrupoReporte.ALista(8) = "Transaccion"
                Forma.GrupoReporte.ALista(9) = "Referencia"
                Forma.GrupoReporte.ALista(10) = "Mes"


            Case "Oportunidades"
                ReDim Forma.GrupoReporte.ALista(15)
                Forma.GrupoReporte.ALista(0) = "Cargo"
                Forma.GrupoReporte.ALista(1) = "Usuario"
                Forma.GrupoReporte.ALista(2) = "Fecha Inicio"
                Forma.GrupoReporte.ALista(3) = "Fecha Cierre"
                Forma.GrupoReporte.ALista(4) = "Fecha Cierre Est"
                Forma.GrupoReporte.ALista(5) = "Estado"
                Forma.GrupoReporte.ALista(6) = "Oportunidad"
                Forma.GrupoReporte.ALista(7) = "Proveedor"
                Forma.GrupoReporte.ALista(8) = "Competidor"
                Forma.GrupoReporte.ALista(9) = "Fuente"
                Forma.GrupoReporte.ALista(10) = "Vendedor"
                Forma.GrupoReporte.ALista(11) = "Resultado"
                Forma.GrupoReporte.ALista(12) = "Causa"
                Forma.GrupoReporte.ALista(13) = "Detalle"
                Forma.GrupoReporte.ALista(14) = Cl_VariablesGlobales.TerParametro1
                Forma.GrupoReporte.ALista(15) = Cl_VariablesGlobales.TerParametro2
            Case "Contratos"
                ReDim Forma.GrupoReporte.ALista(4)
                Forma.GrupoReporte.ALista(0) = "FechaI"
                Forma.GrupoReporte.ALista(1) = "Referencia"
                Forma.GrupoReporte.ALista(2) = "Tercero"
                Forma.GrupoReporte.ALista(3) = "TipoTercero"
                Forma.GrupoReporte.ALista(4) = "Renovacion"

            Case "Gestion Op"
                ReDim Forma.GrupoReporte.ALista(17)
                Forma.GrupoReporte.ALista(0) = "Cargo"
                Forma.GrupoReporte.ALista(1) = "Usuario"
                Forma.GrupoReporte.ALista(2) = "Estado"
                Forma.GrupoReporte.ALista(3) = "Oportunidad"
                Forma.GrupoReporte.ALista(4) = "Proveedor"
                Forma.GrupoReporte.ALista(5) = "Competidor"
                Forma.GrupoReporte.ALista(6) = "Fuente"
                Forma.GrupoReporte.ALista(7) = "Vendedor"
                Forma.GrupoReporte.ALista(8) = "Resultado"
                Forma.GrupoReporte.ALista(9) = "Causa"
                Forma.GrupoReporte.ALista(10) = "Detalle"
                Forma.GrupoReporte.ALista(11) = "Sucursal"
                Forma.GrupoReporte.ALista(12) = Cl_VariablesGlobales.TerParametro1
                Forma.GrupoReporte.ALista(13) = Cl_VariablesGlobales.TerParametro2
                Forma.GrupoReporte.ALista(14) = Cl_VariablesGlobales.CRMParametro1
                Forma.GrupoReporte.ALista(15) = Cl_VariablesGlobales.CRMParametro2

            Case "Tiempos"
                ReDim Forma.GrupoReporte.ALista(20)
                Forma.GrupoReporte.ALista(0) = "Caso"
                Forma.GrupoReporte.ALista(1) = "Fecha"
                Forma.GrupoReporte.ALista(2) = "Mes"
                Forma.GrupoReporte.ALista(3) = "Nivel"
                Forma.GrupoReporte.ALista(4) = "Tercero"
                Forma.GrupoReporte.ALista(5) = "Tipo"

            Case Else
                Cl_FuncionesForms.NoInforme()
        End Select
    End Sub

    Private Sub ImprimirAgenda(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim StrSql As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(13) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 80)
        Informe.SetAnchoCampo(VCampos, 2, 20)
        Informe.SetAnchoCampo(VCampos, 3, 200)
        Informe.SetAnchoCampo(VCampos, 4, 450)
        Informe.SetAnchoCampo(VCampos, 5, 50)
        Informe.SetAnchoCampo(VCampos, 11, 70)
        Informe.SetAnchoCampo(VCampos, 12, 200)
        Informe.SetAnchoCampo(VCampos, 13, 270)

        StrSql = SqlAgenda(Forma.GrupoReporte)

        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        'PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82


        Informe.LlenarArr(VCampos(1), "FECHA HORA", "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "TERCERO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "DETALLE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "ESTADO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoAgenda(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j





        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(11), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "Citas", PintArr, PintAlto, 1, 1, 0, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlAgenda(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        If Forma.ChkFiltro1.Checked Then
            Cl_FuncionesBD.QryCartera()
        End If

        StrCondicion = " Where TblCitas.IdCita >=0 " & vbCrLf
        StrCondicion += "And TblCitas.BitAgendar =1 " & vbCrLf
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            StrCondicion += "And cast(left(TblCitas.datInicio,11) as datetime) >= '" & Cl_VariablesGlobales.FechaInicial & "'" & vbCrLf
            StrCondicion += "And cast(left(TblCitas.datInicio,11) as datetime) <= '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
        Else
            StrCondicion += "And cast(left(TblCitas.datInicio,11) as datetime) >= '" & Forma.Intervalo.FechaI.Text & "'" & vbCrLf
            StrCondicion += "And cast(left(TblCitas.datInicio,11) as datetime) <= '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
        End If
        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion
        If RelTercero.BolRelacion Then
            If Forma.ChkFiltro1.Checked Then
                StrCondicion += "And StrTercero in ("
                StrCondicion += "Select StrTercero From QryCarteraVencida" & vbCrLf
                StrCondicion += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrCondicion += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                StrCondicion += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & ")" & vbCrLf


            End If
        End If
        Strsql = "Select " & vbCrLf
        Strsql += "Count(TblCitas.IdCita) as Citas" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblCitas " & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += "GROUP By " & vbCrLf
        Strsql += Mid(Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2), 2) & vbCrLf
        'If PDetalle.BolRelacion Then
        '    Strsql = Strsql & " ORDER BY TblCitas.Datinicio,StrUsuario"
        'End If
        Return Strsql
    End Function
    Private Sub LlenarCamposGrupoAgenda(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Cita"

                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
                'Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
                Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

            Case Else
                If StrCampo = "Fecha" Then
                    Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Else
                    Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                End If

                Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), "Citas", "Citas" & PintNivel, PintArr, PintAlto, 1, 1, 0, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        End Select
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)

    End Sub








    Private Sub ImprimirContratos(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim Strsql As String

        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(13) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 80)
        Informe.SetAnchoCampo(VCampos, 2, 250)
        Informe.SetAnchoCampo(VCampos, 3, 50)
        Informe.SetAnchoCampo(VCampos, 4, 60)
        Informe.SetAnchoCampo(VCampos, 5, 60)
        Informe.SetAnchoCampo(VCampos, 6, 60)
        Informe.SetAnchoCampo(VCampos, 7, 50)
        Informe.SetAnchoCampo(VCampos, 8, 10)
        Informe.SetAnchoCampo(VCampos, 9, 180)


        Strsql = SqlContratos(Forma.GrupoReporte)


        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        'PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(Strsql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82


        Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "DOC", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "INICIO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "FINAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "CANTIDAD", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "PORC", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "DETALLE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoContrato(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j
        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(2), "CODIGO", PintArr, PintAlto, 1, 1, 1, 5, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "CODIGO", "Codigo", PintArr, PintAlto, 1, 1, 1, 5, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(6), "Cantidad", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlContratos(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        Dim StrCondicion1 As String
        Dim DatFechaI As Date
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        DatFechaI = Cl_FuncionesFecha.SumaFecha(Forma.Intervalo.FechaF.Text, DateInterval.Day, CInt(Forma.TxtTexto1.Text) * -1)
        StrCondicion = "Where TblReferenciasTercero.StrReferencia <>'0'" & vbCrLf
        StrCondicion1 = "And TblReferenciasTercero.StrTercero Not in ("
        StrCondicion1 += "Select StrTercero From TblEventos" & vbCrLf
        'StrCondicion1 += "Where TblEventos.StrTercero <>'0'" & vbCrLf
        StrCondicion1 += "Where cast(left(TblEventos.datFecha,11) as datetime) >= '" & DatFechaI & "'" & vbCrLf
        StrCondicion1 += "And cast(left(TblEventos.datFecha,11) as datetime) <= '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
        StrCondicion1 += Cl_FuncionesBD.GetCondCombo(Forma.TblFiltro1, "TblEventos.StrTipoEventoI") & vbCrLf
        StrCondicion1 += "Group By  StrTercero" & vbCrLf
        StrCondicion1 += ")" & vbCrLf


        Select Case Forma.CboColumna1.Text
            Case "Vigentes"
                Select Case Forma.Intervalo.OptIntervalo.EditValue
                    Case "Periodo"
                        StrCondicion += "And (cast(left(TblReferenciasTercero.datFechaI,11) as datetime) <= '" & Cl_VariablesGlobales.FechaInicial & "'" & " or cast(left(TblReferenciasTercero.datFechaI,11)  as datetime) BETWEEN  '" & Cl_VariablesGlobales.FechaInicial & "'" & " AND '" & Cl_VariablesGlobales.FechaFinal & "')" & vbCrLf
                        StrCondicion += "And (cast(left(TblReferenciasTercero.datFechaF,11) as datetime) >= '" & Cl_VariablesGlobales.FechaFinal & "'" & " or cast(left(TblReferenciasTercero.datFechaF,11)  as datetime) BETWEEN  '" & Cl_VariablesGlobales.FechaInicial & "'" & " AND '" & Cl_VariablesGlobales.FechaFinal & "')" & vbCrLf
                    Case Else
                        StrCondicion += "And cast(left(TblReferenciasTercero.datFechaI,11) as datetime) <= '" & Forma.Intervalo.FechaI.Text & "'" & vbCrLf
                        StrCondicion += "And cast(left(TblReferenciasTercero.datFechaF,11) as datetime) >= '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
                End Select
            Case "Inician"
                Select Case Forma.Intervalo.OptIntervalo.EditValue
                    Case "Periodo"
                        StrCondicion += "And cast(left(TblReferenciasTercero.datFechaI,11) as datetime) >= '" & Cl_VariablesGlobales.FechaInicial & "'" & vbCrLf
                        StrCondicion += "And cast(left(TblReferenciasTercero.datFechaI,11) as datetime) <= '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
                    Case Else
                        StrCondicion += "And cast(left(TblReferenciasTercero.datFechaI,11) as datetime) >= '" & Forma.Intervalo.FechaI.Text & "'" & vbCrLf
                        StrCondicion += "And cast(left(TblReferenciasTercero.datFechaI,11) as datetime) <= '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf

                End Select
            Case "Vencen"
                Select Case Forma.Intervalo.OptIntervalo.EditValue
                    Case "Periodo"
                        StrCondicion += "And cast(left(TblReferenciasTercero.datFechaF,11) as datetime) >= '" & Cl_VariablesGlobales.FechaInicial & "'" & vbCrLf
                        StrCondicion += "And cast(left(TblReferenciasTercero.datFechaF,11) as datetime) <= '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
                    Case Else
                        StrCondicion += "And cast(left(TblReferenciasTercero.datFechaF,11) as datetime) >= '" & Forma.Intervalo.FechaI.Text & "'" & vbCrLf
                        StrCondicion += "And cast(left(TblReferenciasTercero.datFechaF,11) as datetime) <= '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf

                End Select

        End Select

        StrCondicion += Forma.GrupoReporte.GetCondicion

        Strsql = "Select" & vbCrLf
        Strsql += "Min(TblReferenciasTercero.DatFechaI) as FechaI" & vbCrLf
        Strsql += ",Min(TblReferenciasTercero.DatFechaF) as FechaF" & vbCrLf
        Strsql += ",sum(TblReferenciasTercero.IntCantidad) as Cantidad" & vbCrLf
        Strsql += ",Min(TblReferenciasTercero.IntPorcentaje) as Porcentaje" & vbCrLf
        'Strsql += ",(TblReferenciasTercero.IntRenovacion) as Renovacion" & vbCrLf

        Strsql += ",Min(TblReferenciasTercero.StrComentario) as Detalle" & vbCrLf
        Strsql += ",Min(TblReferenciasTercero.IntDocumento) as Documento" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblReferenciasTercero" & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        If Forma.ChkFiltro1.Checked Then
            Strsql += StrCondicion1 & vbCrLf
        End If
        Strsql += "GROUP BY TblReferenciasTercero.IntEmpresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf

        Return Strsql
    End Function

    Private Sub LlenarCamposGrupoContrato(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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

        If PGruposReporte.VUltimo <> PintNivel Then
            Informe.LlenarArr(VCampos(4), StrCodigo, "Cantidadx" & PintNivel, PintArr, PintAlto, 1, 1, 1, 5, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)

        End If


        'If PintNivel = 4 Then
        If PGruposReporte.VUltimo = PintNivel Then
            Informe.LlenarArr(VCampos(3), "Documento", "Documento" & PintNivel, PintArr, PintAlto, 1, 0, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "FechaI", "FechaI" & PintNivel, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd", False)
            Informe.LlenarArr(VCampos(5), "FechaF", "FechaF" & PintNivel, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd", False)
            Informe.LlenarArr(VCampos(7), "Porcentaje", "Porcentaje" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "P2", False)
            Informe.LlenarArr(VCampos(8), "Deta", "Deta" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(9), "Detalle", "Det" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If

        Informe.LlenarArr(VCampos(6), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub

    Private Sub ImprimirOportunidades(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim Strsql As String
        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(13) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 80)
        Informe.SetAnchoCampo(VCampos, 2, 250)
        Informe.SetAnchoCampo(VCampos, 3, 120)
        Informe.SetAnchoCampo(VCampos, 4, 100)
        Informe.SetAnchoCampo(VCampos, 5, 150)
        Informe.SetAnchoCampo(VCampos, 6, 100)
        VCampos(9).Izquierda = 80
        Informe.SetAnchoCampo(VCampos, 10, 120)
        Informe.SetAnchoCampo(VCampos, 11, 600)

        Strsql = SqlOportunidades(Forma.GrupoReporte)


        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        'PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(Strsql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82

        Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        If RelOportunidad.BolRelacion = True Then
            Informe.LlenarArr(VCampos(3), "CONTACTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "TELEFONO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(5), "MAIL", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(6), "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Else
            Informe.LlenarArr(VCampos(3), "CANTIDAD", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "", "Espacio1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If


        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoOportunidades(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j
        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Oportunidades", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
        Informe.LlenarArr(VCampos(6), "Valor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlOportunidades(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        Dim Vfecha As String = ""

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        StrCondicion = " Where TblOportunidades.IdOportunidad <> ''"
        Select Case Forma.CboColumna1.Text
            Case "Inicio"
                Vfecha = "cast(left(TblOportunidades.Fecha,11) as datetime)"
            Case "Control"
                Vfecha = "cast(left(TblOportunidades.CierreEst,11) as datetime)"
            Case "Cierre"
                Vfecha = "cast(left(TblOportunidades.FechaCierre,11) as datetime)"
            Case Else
                Vfecha = "cast(left(TblOportunidades.Fecha,11) as datetime)"
        End Select
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            StrCondicion = StrCondicion & " And " & Vfecha & " >= '" & Cl_VariablesGlobales.FechaInicial & "'"
            StrCondicion = StrCondicion & " And " & Vfecha & " <= '" & Cl_VariablesGlobales.FechaFinal & "'"
        Else
            StrCondicion = StrCondicion & " And " & Vfecha & " >= '" & Forma.Intervalo.FechaI.Text & "'"
            StrCondicion = StrCondicion & " And " & Vfecha & " <= '" & Forma.Intervalo.FechaF.Text & "'"
        End If

        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion

        Strsql = "Select" & vbCrLf
        Strsql += "Count(TblOportunidades.IdOportunidad) as Oportunidades" & vbCrLf
        Strsql += ",Sum(TblOportunidades.Presupuesto) as Valor" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblOportunidades" & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += "GROUP BY TblOportunidades.Empresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf

        Return Strsql
    End Function
    Private Sub LlenarCamposGrupoOportunidades(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Detalle"

                Informe.LlenarArr(VCampos(10), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(11), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)

            Case "Oportunidad"

                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

                'Informe.LlenarArr(VCampos(6), Campo(4), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

            Case Else

                If Left(StrCampo, 5) = "Fecha" Then
                    Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd", False)
                    'Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
                Else
                    Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                End If
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                Informe.LlenarArr(VCampos(3), "Oportunidades", "Oportunidades" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                Informe.LlenarArr(VCampos(4), "", "Espacio1" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)

        End Select
        Informe.LlenarArr(VCampos(6), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(6), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub

    Private Sub ImprimirCasos(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(25) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 80)
        Informe.SetAnchoCampo(VCampos, 2, 300)
        Informe.SetAnchoCampo(VCampos, 3, 90)
        Informe.SetAnchoCampo(VCampos, 4, 90)
        Informe.SetAnchoCampo(VCampos, 5, 50)
        Informe.SetAnchoCampo(VCampos, 6, 90)
        Informe.SetAnchoCampo(VCampos, 7, 50)
        Informe.SetAnchoCampo(VCampos, 8, 50)

        Informe.SetAnchoCampo(VCampos, 11, 80)
        Informe.SetAnchoCampo(VCampos, 12, 350)
        Informe.SetAnchoCampo(VCampos, 13, 20)
        Informe.SetAnchoCampo(VCampos, 14, 350)

        Informe.SetAnchoCampo(VCampos, 21, 100)
        Informe.SetAnchoCampo(VCampos, 22, 200)
        Informe.SetAnchoCampo(VCampos, 23, 100)
        Informe.SetAnchoCampo(VCampos, 24, 20)
        Informe.SetAnchoCampo(VCampos, 25, 380)


        'Informe.SetAnchoCampo(VCampos, 21, 500)
        'Informe.SetAnchoCampo(VCampos, 22, 300)


        StrSql = SqlCaso(Forma.GrupoReporte)
        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        'PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82


        If PGrupoReporte.MuestraDetalle("Caso") Then
            Informe.LlenarArr(VCampos(1), "CASO", "Caso", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), "TERCERO", "Tercero", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(3), "HORA CASO", "Hora", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "RESPUESTA", "Respuesta", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(5), "T.RPTA", "TRpta", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(6), "CIERRE", "Cierre", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(7), "T.CIERRE", "TCierre", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(8), "T.R.C", "Trc", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Else
            Informe.LlenarArr(VCampos(1), "CODIGO", "Codigo", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), "DESCRIPCION", "Descripcion", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(3), "CASOS", "Casos", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "", "Espacio1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(5), "T.RPTA", "TRpta", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(6), "", "Espacio2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(7), "T.CRRE", "Tcierre", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(8), "T.R.C", "Trc", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If



        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Informe.StrScript += "Private VGCasos As Double = 0" & vbCrLf
        Informe.StrScript += "Private VGTRespuesta As Double = 0" & vbCrLf
        Informe.StrScript += "Private VGTCierre As Double = 0" & vbCrLf
        Informe.StrScript += "Private VGTRC As Double = 0" & vbCrLf
        Informe.StrScript += "Private VTCasos As Double = 0" & vbCrLf
        Informe.StrScript += "Private VTTRespuesta As Double = 0" & vbCrLf
        Informe.StrScript += "Private VTTCierre As Double = 0" & vbCrLf
        Informe.StrScript += "Private VTTRC As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoCaso(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j








        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Dim PbolNegrilla As Boolean = True
        Dim Pborde As Integer = 0
        Informe.LlenarArr(VCampos(2), "TOTALES", "TOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "TRespuesta", "TTRespuesta", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "0.0", False, "TTRespuestaImp")
        Informe.StrScript += "Private Sub TTRespuestaImp(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    VTTRespuesta = Convert.ToDouble(Sender.text)" & vbCrLf
        Informe.StrScript += "    If VTCasos > 0 then" & vbCrLf
        Informe.StrScript += "       Valor = VTTRespuesta / VTCasos" & vbCrLf
        Informe.StrScript += "       Sender.Text = Valor.ToString(""#,###.00"")" & vbCrLf
        Informe.StrScript += "    End if" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf

        Informe.LlenarArr(VCampos(7), "TCierre", "TTCierre", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "0.0", False, "TTCierreImp")
        Informe.StrScript += "Private Sub TTCierreImp(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    VTTCierre = Convert.ToDouble(Sender.text)" & vbCrLf
        Informe.StrScript += "    If VTCasos > 0 then" & vbCrLf
        Informe.StrScript += "       Valor = VTTCierre / VTCasos" & vbCrLf
        Informe.StrScript += "       Sender.Text = Valor.ToString(""#,###.00"")" & vbCrLf
        Informe.StrScript += "    End if" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf

        Informe.LlenarArr(VCampos(8), "TRC", "TTRC", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "0.0", False, "TTRCImp")
        Informe.StrScript += "Private Sub TTRCImp(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    VTTRC = Convert.ToDouble(Sender.text)" & vbCrLf
        Informe.StrScript += "    If VTCasos > 0 then" & vbCrLf
        Informe.StrScript += "       Valor = VTTRC / VTCasos" & vbCrLf
        Informe.StrScript += "       Sender.Text = Valor.ToString(""#,###.00"")" & vbCrLf
        Informe.StrScript += "    End if" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf


        Informe.LlenarArr(VCampos(3), "caso", "Tcaso", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "TCasoImp")
        Informe.StrScript += "Private Sub TCasoImp(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    VTCasos = Convert.ToDouble(Sender.text)" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf






        Informe.CrearTotal("Total", 5, Informe.ACampos)
        'Try
        Informe.MostrarInformeScript()
        'Catch ex As Exception

        'End Try





    End Sub
    Public Function SqlCaso(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        StrCondicion = " Where TblEventos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual

        Select Case Forma.CboColumna1.Text
            Case "Inicio"
                Select Case Forma.Intervalo.OptIntervalo.EditValue
                    Case "Periodo"
                        StrCondicion = StrCondicion & " And cast(left(TblEventos.DatFecha,11) as datetime) >= '" & Cl_VariablesGlobales.FechaInicial & "'"
                        StrCondicion = StrCondicion & " And cast(left(TblEventos.DatFecha,11) as datetime) <= '" & Cl_VariablesGlobales.FechaFinal & "'"
                    Case Else
                        StrCondicion = StrCondicion & " And cast(left(TblEventos.DatFecha,11) as datetime) >= '" & Forma.Intervalo.FechaI.Text & "'"
                        StrCondicion = StrCondicion & " And cast(left(TblEventos.DatFecha,11) as datetime) <= '" & Forma.Intervalo.FechaF.Text & "'"
                End Select
            Case "Cierre Proyectado"
                Select Case Forma.Intervalo.OptIntervalo.EditValue
                    Case "Periodo"
                        StrCondicion = StrCondicion & " And cast(left(TblEventos.DatFechaProy,11) as datetime) >= '" & Cl_VariablesGlobales.FechaInicial & "'"
                        StrCondicion = StrCondicion & " And cast(left(TblEventos.DatFechaProy,11) as datetime) <= '" & Cl_VariablesGlobales.FechaFinal & "'"
                    Case Else
                        StrCondicion = StrCondicion & " And cast(left(TblEventos.DatFechaProy,11) as datetime) >= '" & Forma.Intervalo.FechaI.Text & "'"
                        StrCondicion = StrCondicion & " And cast(left(TblEventos.DatFechaProy,11) as datetime) <= '" & Forma.Intervalo.FechaF.Text & "'"
                End Select

            Case "Fecha2"
                Select Case Forma.Intervalo.OptIntervalo.EditValue
                    Case "Periodo"
                        StrCondicion = StrCondicion & " And cast(left(TblEventos. DatFecha2,11) as datetime) >= '" & Cl_VariablesGlobales.FechaInicial & "'"
                        StrCondicion = StrCondicion & " And cast(left(TblEventos. DatFecha2,11) as datetime) <= '" & Cl_VariablesGlobales.FechaFinal & "'"
                    Case Else
                        StrCondicion = StrCondicion & " And cast(left(TblEventos. DatFecha2,11) as datetime) >= '" & Forma.Intervalo.FechaI.Text & "'"
                        StrCondicion = StrCondicion & " And cast(left(TblEventos. DatFecha2,11) as datetime) <= '" & Forma.Intervalo.FechaF.Text & "'"
                End Select
            Case "Cierre"
                Select Case Forma.Intervalo.OptIntervalo.EditValue
                    Case "Periodo"
                        StrCondicion = StrCondicion & " And cast(left(TblEventos. DatFechaCerro,11) as datetime) >= '" & Cl_VariablesGlobales.FechaInicial & "'"
                        StrCondicion = StrCondicion & " And cast(left(TblEventos. DatFechaCerro,11) as datetime) <= '" & Cl_VariablesGlobales.FechaFinal & "'"
                    Case Else
                        StrCondicion = StrCondicion & " And cast(left(TblEventos. DatFechaCerro,11) as datetime) >= '" & Forma.Intervalo.FechaI.Text & "'"
                        StrCondicion = StrCondicion & " And cast(left(TblEventos. DatFechaCerro,11) as datetime) <= '" & Forma.Intervalo.FechaF.Text & "'"
                End Select
            Case Else

        End Select

        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion
        Dim StrGrupox

        StrGrupox = "TblEventos.IntEmpresa" & Cl_Informes.SelectGNiv(Forma.GrupoReporte, 0)


        'Strsql = "Select "
        'Strsql = Strsql & " Count(Distinct TblEventos.IntIdEvento) as Caso"
        Strsql = " Select  "
        Strsql += " (CASE ROW_NUMBER() Over (partition by " & StrGrupox & " Order by  TblEventos.IntEmpresa) When 1 THEN Count(TblEventos.IntIdEvento)  ELSE 0 END) as Caso"
        Strsql += ",(CASE ROW_NUMBER() Over (partition by " & StrGrupox & " Order by  TblEventos.IntEmpresa) When 1 THEN Sum(cast(TblEventos.DatFechaSol-TblEventos.DatFecha        as real) * 24 * 60)  ELSE 0 END) as TRespuesta"
        Strsql += ",(CASE ROW_NUMBER() Over (partition by " & StrGrupox & " Order by  TblEventos.IntEmpresa) When 1 THEN Sum(cast(TblEventos.DatFechaCerro - TblEventos.DatFecha    as real) * 24 * 60)  ELSE 0 END) as TCierre"
        Strsql += ",(CASE ROW_NUMBER() Over (partition by " & StrGrupox & " Order by  TblEventos.IntEmpresa) When 1 THEN Sum(cast(TblEventos.DatFechaCerro - TblEventos.DatFechaSol as real) * 24 * 60)  ELSE 0 END) as TRC"
        Strsql = Strsql & ", Min(TblEventos.DatFechaSol) as Respuesta "
        Strsql = Strsql & ", Min(TblEventos.DatFechaCerro) as Cierre "

        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql = Strsql & " FROM TblEventos "
        Strsql = Strsql & EvaluarRelaciones()
        Strsql = Strsql & StrCondicion
        Strsql = Strsql & " GROUP BY TblEventos.IntEmpresa"
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        'If PDetalle.BolRelacion Then
        'Strsql = Strsql & " ORDER BY TblEventos.DatFecha"
        'End If
        Return Strsql
    End Function
    Private Sub LlenarCamposGrupoCaso(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Actividad", "NivelD"
                Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
                Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(23), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(24), Campo(3), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(25), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)

            Case "Caso"
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
                Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
                Informe.LlenarArr(VCampos(5), "TRespuesta", "TRespuesta" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "0.0", False)
                Informe.LlenarArr(VCampos(6), Campo(3), PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
                Informe.LlenarArr(VCampos(7), "TCierre", PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "0.0", False)
                Informe.LlenarArr(VCampos(8), "TRC", PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "0.0", False)

            Case "CasoDet"
                pBolNegrilla = False
                Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(12), Campo(4), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
                Informe.LlenarArr(VCampos(14), Campo(5), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)




            Case Else
                If StrCampo = "Fecha" Then
                    Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Else
                    Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                End If
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



                Informe.LlenarArr(VCampos(5), "TRespuesta", "TRespuesta" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "0.0", False, "TRespuestaImp" & PintNivel)
                Informe.StrScript += "Private Sub TRespuestaImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
                Informe.StrScript += "  Try" & vbCrLf
                Informe.StrScript += "    VGTRespuesta = Convert.ToDouble(Sender.text)" & vbCrLf
                Informe.StrScript += "    If VGCasos > 0 then" & vbCrLf
                Informe.StrScript += "       Valor = VGTRespuesta / VGCasos" & vbCrLf
                Informe.StrScript += "       Sender.text = Valor.ToString(""#,###.00"")" & vbCrLf
                Informe.StrScript += "    End if" & vbCrLf
                Informe.StrScript += "  Catch ex As Exception" & vbCrLf
                Informe.StrScript += "  End Try" & vbCrLf
                Informe.StrScript += "End Sub" & vbCrLf

                Informe.LlenarArr(VCampos(7), "TCierre", "TCierre" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "0.0", False, "TCierreImp" & PintNivel)
                Informe.StrScript += "Private Sub TCierreImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
                Informe.StrScript += "  Try" & vbCrLf
                Informe.StrScript += "    VGTCierre = Convert.ToDouble(Sender.text)" & vbCrLf
                Informe.StrScript += "    If VGCasos > 0 then" & vbCrLf
                Informe.StrScript += "       Valor = VGTCierre / VGCasos" & vbCrLf
                Informe.StrScript += "       Sender.text = Valor.ToString(""#,###.00"")" & vbCrLf
                Informe.StrScript += "    End if" & vbCrLf
                Informe.StrScript += "  Catch ex As Exception" & vbCrLf
                Informe.StrScript += "  End Try" & vbCrLf
                Informe.StrScript += "End Sub" & vbCrLf
                Informe.LlenarArr(VCampos(8), "TRC", "TRC" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "0.0", False, "TRCImp" & PintNivel)
                Informe.StrScript += "Private Sub TRCImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
                Informe.StrScript += "  Try" & vbCrLf
                Informe.StrScript += "    VGTRC = Convert.ToDouble(Sender.text)" & vbCrLf
                Informe.StrScript += "    If VGCasos > 0 then" & vbCrLf
                Informe.StrScript += "       Valor = VGTRC / VGCasos" & vbCrLf
                Informe.StrScript += "       Sender.text = Valor.ToString(""#,###.00"")" & vbCrLf
                Informe.StrScript += "    End if" & vbCrLf
                Informe.StrScript += "  Catch ex As Exception" & vbCrLf
                Informe.StrScript += "  End Try" & vbCrLf
                Informe.StrScript += "End Sub" & vbCrLf




                Informe.LlenarArr(VCampos(3), "Caso", "Caso" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "CasoImp" & PintNivel)
                Informe.StrScript += "Private Sub CasoImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
                Informe.StrScript += "  Try" & vbCrLf
                Informe.StrScript += "    VGCasos = Convert.ToDouble(Sender.text)" & vbCrLf
                Informe.StrScript += "  Catch ex As Exception" & vbCrLf
                Informe.StrScript += "  End Try" & vbCrLf
                Informe.StrScript += "End Sub" & vbCrLf










        End Select

        'Informe.ImprimeDet(PGrupoNivel, PintNivel, VCampos, StrCampo1, StrCampo2, Pnivel, pBolNegrilla, PsoloGrupo)
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub

    Private Sub ImprimirGestionOp(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim Strsql As String
        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(23) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 80)
        Informe.SetAnchoCampo(VCampos, 2, 280)
        Informe.SetAnchoCampo(VCampos, 3, 50)
        Informe.SetAnchoCampo(VCampos, 4, 90)
        Informe.SetAnchoCampo(VCampos, 5, 50)
        Informe.SetAnchoCampo(VCampos, 6, 50)
        Informe.SetAnchoCampo(VCampos, 7, 50)
        Informe.SetAnchoCampo(VCampos, 8, 50)
        Informe.SetAnchoCampo(VCampos, 9, 50)
        Informe.SetAnchoCampo(VCampos, 10, 50)
        VCampos(19).Izquierda = 80
        Informe.SetAnchoCampo(VCampos, 20, 120)
        Informe.SetAnchoCampo(VCampos, 21, 600)
        Strsql = QryGestionOp(Forma.GrupoReporte, 3)
        Strsql += "Union All " & vbCrLf
        Strsql += QryGestionOp(Forma.GrupoReporte, 2)
        Strsql += "Union All " & vbCrLf
        Strsql += QryGestionOp(Forma.GrupoReporte, 1)
        Strsql += "Union All " & vbCrLf
        Strsql += QryGestionOp(Forma.GrupoReporte, 0)
        Cl_FuncionesBD.ActualizaConsulta("QryOportunidades", Strsql)
        Strsql = SqlGestionOp(Forma.GrupoReporte)

        PstrInforme = Forma.Informe.Titulo.Text

        PstrCaracteristicas = Informe.EvaluarRango(Forma.Intervalo)
        'PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(Strsql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82

        Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "FECHA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "INICIA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "NUEVO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "VENTA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "APL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "DESC", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), "FINAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoGestionOp(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j
        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "Valor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
        Informe.LlenarArr(VCampos(5), "Inicial", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
        Informe.LlenarArr(VCampos(6), "Nuevo", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
        Informe.LlenarArr(VCampos(7), "Venta", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
        Informe.LlenarArr(VCampos(8), "Aplazado", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
        Informe.LlenarArr(VCampos(9), "Descartado", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
        Informe.LlenarArr(VCampos(10), "Finaliza", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)



        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function QryGestionOp(ByVal PGruponivel As GruposReporte, PRango As Byte) As String
        Dim Strsql As String
        Dim Vfecha As String = ""
        Dim VfechaC As String = ""
        StrCondicion = " Where TblOportunidades.IdOportunidad <> ''"
        Select Case PRango
            Case 0
                Forma.CboColumna1.Text = "Cierre"
            Case 1, 2, 3
                Forma.CboColumna1.Text = "Inicio"
                Forma.CboColumna1.Text = "Control"
        End Select
        Select Case Forma.CboColumna1.Text
            Case "Inicio"
                Vfecha = "cast(left(TblOportunidades.Fecha,11) as datetime)"
            Case "Control"
                Vfecha = "cast(left(TblOportunidades.CierreEst,11) as datetime)"
            Case "Cierre"
                Vfecha = "cast(left(TblOportunidades.FechaCierre,11) as datetime)"
            Case Else
                Vfecha = "cast(left(TblOportunidades.Fecha,11) as datetime)"
        End Select
        VfechaC = "cast(left(TblOportunidades.FechaCierre,11) as datetime)"
        Select Case PRango
            Case 0, 1
                If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
                    StrCondicion = StrCondicion & " And " & Vfecha & " >= '" & Cl_VariablesGlobales.FechaInicial & "'"
                    StrCondicion = StrCondicion & " And " & Vfecha & " <= '" & Cl_VariablesGlobales.FechaFinal & "'"
                Else
                    StrCondicion = StrCondicion & " And " & Vfecha & " >= '" & Forma.Intervalo.FechaI.Text & "'"
                    StrCondicion = StrCondicion & " And " & Vfecha & " <= '" & Forma.Intervalo.FechaF.Text & "'"
                End If
            Case 2, 3
                If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
                    StrCondicion = StrCondicion & " And " & Vfecha & " < '" & Cl_VariablesGlobales.FechaInicial & "'"
                Else
                    StrCondicion = StrCondicion & " And " & Vfecha & " < '" & Forma.Intervalo.FechaI.Text & "'"
                End If
        End Select

        Strsql = "Select" & vbCrLf
        Strsql += "TblOportunidades.Empresa" & vbCrLf
        Strsql += ",TblOportunidades.IdOportunidad" & vbCrLf
        Strsql += ",TblOportunidades.Nombre" & vbCrLf
        Strsql += ",TblOportunidades.Fecha" & vbCrLf
        Strsql += ",TblOportunidades.Resultado" & vbCrLf
        Strsql += ",TblOportunidades.Parametro1" & vbCrLf
        Strsql += ",TblOportunidades.Parametro2" & vbCrLf
        Strsql += ",TblOportunidades.StrCrmParametro1" & vbCrLf
        Strsql += ",TblOportunidades.StrCrmParametro2" & vbCrLf
        Strsql += ",TblOportunidades.Vendedor" & vbCrLf
        Strsql += ",TblOportunidades.Usuario" & vbCrLf
        Strsql += ",TblOportunidades.Cargo" & vbCrLf
        Strsql += ",TblOportunidades.Causa" & vbCrLf
        Strsql += ",TblOportunidades.PrCompetidor" & vbCrLf
        Strsql += ",TblOportunidades.PrActual" & vbCrLf
        Strsql += ",TblOportunidades.Estado" & vbCrLf
        Strsql += ",TblOportunidades.Fuente" & vbCrLf
        Strsql += ",TblOportunidades.Interes" & vbCrLf
        Strsql += ",TblOportunidades.Observaciones" & vbCrLf
        Select Case PRango
            Case 0
                Strsql += ",0 as Inicial" & vbCrLf
                Strsql += ",0 as Nuevo" & vbCrLf
                Strsql += ",CASE TblResultados.IntTipo When  1 THEN Count(TblOportunidades.IdOportunidad)  ELSE 0  END as Venta" & vbCrLf
                Strsql += ",CASE TblResultados.IntTipo When  2 THEN Count(TblOportunidades.IdOportunidad)  ELSE 0  END as Aplazado" & vbCrLf
                Strsql += ",CASE TblResultados.IntTipo When  3 THEN Count(TblOportunidades.IdOportunidad)  ELSE 0  END as Descartado" & vbCrLf
                Strsql += ",CASE TblResultados.IntTipo When  0 THEN 0 ELSE Count(TblOportunidades.IdOportunidad) * -1   END as Finaliza" & vbCrLf
                Strsql += ",0 as Valor" & vbCrLf
            Case 1
                Strsql += ",0 as Inicial" & vbCrLf
                Strsql += ",Count(TblOportunidades.IdOportunidad)   as Nuevo" & vbCrLf
                Strsql += ",0 as Venta" & vbCrLf
                Strsql += ",0 as Aplazado" & vbCrLf
                Strsql += ",0 as Descartado" & vbCrLf
                Strsql += ",Count(TblOportunidades.IdOportunidad)   as Finaliza" & vbCrLf
                Strsql += ",Sum(TblOportunidades.Presupuesto) as Valor" & vbCrLf
            Case 2, 3
                Strsql += ",Count(TblOportunidades.IdOportunidad)   as Inicial" & vbCrLf
                Strsql += ",0 as Nuevo" & vbCrLf
                Strsql += ",0 as Venta" & vbCrLf
                Strsql += ",0 as Aplazado" & vbCrLf
                Strsql += ",0 as Descartado" & vbCrLf
                Strsql += ",Count(TblOportunidades.IdOportunidad)   as Finaliza" & vbCrLf
                Strsql += ",Sum(TblOportunidades.Presupuesto) as Valor" & vbCrLf
        End Select



        Strsql += "FROM TblOportunidades" & vbCrLf
        Strsql += "Inner Join TblResultados on  TblOportunidades.Resultado = TblResultados.IdResultado" & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Select Case PRango
            Case 0
            Case 1
            Case 2
                Strsql += "And TblResultados.IntTipo = 0" & vbCrLf
            Case 3

                Strsql += "And TblResultados.IntTipo <> 0" & vbCrLf
                If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
                    Strsql += "And " & VfechaC & " >= '" & Cl_VariablesGlobales.FechaInicial & "'"
                    Strsql += "And " & VfechaC & " <= '" & Cl_VariablesGlobales.FechaFinal & "'"
                Else
                    Strsql += "And " & VfechaC & " >= '" & Forma.Intervalo.FechaI.Text & "'"
                    Strsql += "And " & VfechaC & " <= '" & Forma.Intervalo.FechaF.Text & "'"
                End If

        End Select
        Strsql += "GROUP BY TblOportunidades.Empresa" & vbCrLf
        Strsql += ",TblOportunidades.IdOportunidad" & vbCrLf
        Strsql += ",TblOportunidades.Nombre" & vbCrLf
        Strsql += ",TblOportunidades.Resultado" & vbCrLf
        Strsql += ",TblOportunidades.Parametro1" & vbCrLf
        Strsql += ",TblOportunidades.Parametro2" & vbCrLf

        Strsql += ",TblOportunidades.StrCrmParametro1" & vbCrLf
        Strsql += ",TblOportunidades.StrCrmParametro2" & vbCrLf
        Strsql += ",TblResultados.IntTipo" & vbCrLf
        Strsql += ",TblOportunidades.Vendedor" & vbCrLf
        Strsql += ",TblOportunidades.Usuario" & vbCrLf
        Strsql += ",TblOportunidades.Cargo" & vbCrLf
        Strsql += ",TblOportunidades.Causa" & vbCrLf
        Strsql += ",TblOportunidades.PrCompetidor" & vbCrLf
        Strsql += ",TblOportunidades.PrActual" & vbCrLf
        Strsql += ",TblOportunidades.Estado" & vbCrLf
        Strsql += ",TblOportunidades.Fuente" & vbCrLf
        Strsql += ",TblOportunidades.Interes" & vbCrLf
        Strsql += ",TblOportunidades.Observaciones" & vbCrLf
        Strsql += ",TblOportunidades.Fecha" & vbCrLf
        ValidaGestionOp(PGruponivel, PRango)
        Return Strsql
    End Function

    Public Function SqlGestionOp(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        StrCondicion = " Where TblOportunidades.IdOportunidad <> ''"
        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion

        RelResultado.BolRelacion = True
        Strsql = "Select" & vbCrLf
        Strsql += "TblOportunidades.Empresa as Empresa" & vbCrLf
        Strsql += ",Min(TblOportunidades.Fecha) as Fecha" & vbCrLf
        Strsql += ",Sum(Inicial) as Inicial" & vbCrLf
        Strsql += ",Sum(Nuevo) as Nuevo" & vbCrLf
        Strsql += ",Sum(Venta) as Venta" & vbCrLf
        Strsql += ",Sum(Aplazado) as Aplazado" & vbCrLf
        Strsql += ",Sum(Descartado) as Descartado" & vbCrLf
        Strsql += ",Sum(Finaliza) as Finaliza" & vbCrLf
        Strsql += ",Sum(TblOportunidades.Valor) as Valor" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM QryOportunidades as TblOportunidades" & vbCrLf
        'If RelResultado.BolRelacion = False Then
        'Strsql += "Inner Join TblResultados on  TblOportunidades.Resultado = TblResultados.IdResultado" & vbCrLf
        'End If
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += "GROUP BY TblOportunidades.Empresa" & vbCrLf
        'Strsql += ",TblOportunidades.Resultado" & vbCrLf
        'Strsql += ",TblResultados.IntTipo" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf

        Return Strsql
    End Function
    Public Sub ValidaGestionOp(ByVal PGruponivel As GruposReporte, PRango As Byte)
        Dim Strsql As String
        Dim Vfecha As String = ""
        Dim VfechaC As String = ""

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        StrCondicion = " Where TblOportunidades.IdOportunidad <> ''"
        Select Case PRango
            Case 0
                Forma.CboColumna1.Text = "Cierre"
            Case 1, 2, 3
                Forma.CboColumna1.Text = "Inicio"
        End Select
        Select Case Forma.CboColumna1.Text
            Case "Inicio"
                Vfecha = "cast(left(TblOportunidades.Fecha,11) as datetime)"
            Case "Cierre Proyectado"
                Vfecha = "cast(left(TblOportunidades.CierreEst,11) as datetime)"
            Case "Cierre"
                Vfecha = "cast(left(TblOportunidades.FechaCierre,11) as datetime)"
            Case Else
                Vfecha = "cast(left(TblOportunidades.Fecha,11) as datetime)"
        End Select
        VfechaC = "cast(left(TblOportunidades.FechaCierre,11) as datetime)"
        Select Case PRango
            Case 0, 1
                If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
                    StrCondicion = StrCondicion & " And " & Vfecha & " >= '" & Cl_VariablesGlobales.FechaInicial & "'"
                    StrCondicion = StrCondicion & " And " & Vfecha & " <= '" & Cl_VariablesGlobales.FechaFinal & "'"
                Else
                    StrCondicion = StrCondicion & " And " & Vfecha & " >= '" & Forma.Intervalo.FechaI.Text & "'"
                    StrCondicion = StrCondicion & " And " & Vfecha & " <= '" & Forma.Intervalo.FechaF.Text & "'"
                End If
            Case 2, 3
                If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
                    StrCondicion = StrCondicion & " And " & Vfecha & " < '" & Cl_VariablesGlobales.FechaInicial & "'"
                Else
                    StrCondicion = StrCondicion & " And " & Vfecha & " < '" & Forma.Intervalo.FechaI.Text & "'"
                End If
        End Select
        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion

        Dim Strmsg As String = ""
        Strsql = "Select" & vbCrLf
        Strsql += "IdOportunidad, Nombre" & vbCrLf
        Strsql += "," & Vfecha & " as " & Forma.CboColumna1.Text & vbCrLf
        Strsql += "FROM TblOportunidades" & vbCrLf
        Strsql += "Inner Join TblResultados on  TblOportunidades.Resultado = TblResultados.IdResultado" & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf

        Select Case PRango
            Case 0
                Strsql += "And TblResultados.IntTipo = 0" & vbCrLf
                Strmsg = "Las Siguientes Oportunidades tienen Fecha de cierre, sin un Resultado Vàlido" & vbCrLf
            Case 1
                Strsql += "And TblResultados.IntTipo = 1" & vbCrLf
                Strsql += "And (TblOportunidades.FechaCierre is null or TblOportunidades.FechaCierre < TblOportunidades.Fecha)" & vbCrLf
                Strmsg = "Las Siguientes Oportunidades tienen Resultado sin una Fecha de cierre Valida" & vbCrLf
            Case 2
                Strsql += "And TblResultados.IntTipo <> 0" & vbCrLf
                Strsql += "And (TblOportunidades.FechaCierre is null or TblOportunidades.FechaCierre < TblOportunidades.Fecha)" & vbCrLf
                Strmsg = "Las Siguientes Oportunidades tienen Resultado sin una Fecha de cierre Valida" & vbCrLf
            Case 3
                Strsql = "" & vbCrLf

        End Select
        Strmsg += "Favor Validar y Realizar las Correcciones del caso" & vbCrLf
        Cl_FuncionesForms.MensajedeInconsistencia(Strsql, Strmsg)

    End Sub
    Public Function XSqlGestionOp(ByVal PGruponivel As GruposReporte, PRango As Byte) As String
        Dim Strsql As String
        Dim Vfecha As String = ""
        Dim VfechaC As String = ""

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        StrCondicion = " Where TblOportunidades.IdOportunidad <> ''"
        Select Case PRango
            Case 0
                Forma.CboColumna1.Text = "Cierre"
            Case 1, 2, 3
                Forma.CboColumna1.Text = "Inicio"
        End Select
        Select Case Forma.CboColumna1.Text
            Case "Inicio"
                Vfecha = "cast(left(TblOportunidades.Fecha,11) as datetime)"
            Case "Cierre Proyectado"
                Vfecha = "cast(left(TblOportunidades.CierreEst,11) as datetime)"
            Case "Cierre"
                Vfecha = "cast(left(TblOportunidades.FechaCierre,11) as datetime)"
            Case Else
                Vfecha = "cast(left(TblOportunidades.Fecha,11) as datetime)"
        End Select
        VfechaC = "cast(left(TblOportunidades.FechaCierre,11) as datetime)"
        Select Case PRango
            Case 0, 1
                If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
                    StrCondicion = StrCondicion & " And " & Vfecha & " >= '" & Cl_VariablesGlobales.FechaInicial & "'"
                    StrCondicion = StrCondicion & " And " & Vfecha & " <= '" & Cl_VariablesGlobales.FechaFinal & "'"
                Else
                    StrCondicion = StrCondicion & " And " & Vfecha & " >= '" & Forma.Intervalo.FechaI.Text & "'"
                    StrCondicion = StrCondicion & " And " & Vfecha & " <= '" & Forma.Intervalo.FechaF.Text & "'"
                End If
            Case 2, 3
                If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
                    StrCondicion = StrCondicion & " And " & Vfecha & " < '" & Cl_VariablesGlobales.FechaInicial & "'"
                Else
                    StrCondicion = StrCondicion & " And " & Vfecha & " < '" & Forma.Intervalo.FechaI.Text & "'"
                End If
        End Select
        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion

        Dim Strmsg As String = ""
        Strsql = "Select" & vbCrLf
        Strsql += "IdOportunidad, Nombre" & vbCrLf
        Strsql += "," & Vfecha & " as " & Forma.CboColumna1.Text & vbCrLf
        Strsql += "FROM TblOportunidades" & vbCrLf
        Strsql += "Inner Join TblResultados on  TblOportunidades.Resultado = TblResultados.IdResultado" & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf

        Select Case PRango
            Case 0
                Strsql += "And TblResultados.IntTipo = 0" & vbCrLf
                Strmsg = "Las Siguientes Oportunidades tienen Fecha de cierre, sin un Resultado Vàlido" & vbCrLf
            Case 1
                Strsql += "And TblResultados.IntTipo = 1" & vbCrLf
                Strsql += "And (TblOportunidades.FechaCierre is null or TblOportunidades.FechaCierre < TblOportunidades.Fecha)" & vbCrLf
                Strmsg = "Las Siguientes Oportunidades tienen Resultado sin una Fecha de cierre Valida" & vbCrLf
            Case 2
                Strsql += "And TblResultados.IntTipo <> 0" & vbCrLf
                Strsql += "And (TblOportunidades.FechaCierre is null or TblOportunidades.FechaCierre < TblOportunidades.Fecha)" & vbCrLf
                Strmsg = "Las Siguientes Oportunidades tienen Resultado sin una Fecha de cierre Valida" & vbCrLf
            Case 3
                Strsql = "" & vbCrLf

        End Select
        Strmsg += "Favor Validar y Realizar las Correcciones del caso" & vbCrLf
        Cl_FuncionesForms.MensajedeInconsistencia(Strsql, Strmsg)

        Strsql = "Select" & vbCrLf
        Strsql += "TblOportunidades.Empresa as Empresa" & vbCrLf
        Select Case PRango
            Case 0
                Strsql += ",0 as Inicial" & vbCrLf
                Strsql += ",0 as Nuevo" & vbCrLf
                Strsql += ",CASE TblResultados.IntTipo When  1 THEN Count(TblOportunidades.IdOportunidad)  ELSE 0  END as Venta" & vbCrLf
                Strsql += ",CASE TblResultados.IntTipo When  2 THEN Count(TblOportunidades.IdOportunidad)  ELSE 0  END as Aplazado" & vbCrLf
                Strsql += ",CASE TblResultados.IntTipo When  3 THEN Count(TblOportunidades.IdOportunidad)  ELSE 0  END as Descartado" & vbCrLf

                Strsql += ",CASE TblResultados.IntTipo When  0 THEN 0 ELSE Count(TblOportunidades.IdOportunidad) * -1   END as Finaliza" & vbCrLf
                'Strsql += ",CASE TblResultados.IntTipo When  2 THEN Count(TblOportunidades.IdOportunidad) * -1 ELSE 0  END as Finaliza" & vbCrLf
                'Strsql += ",CASE TblResultados.IntTipo When  3 THEN Count(TblOportunidades.IdOportunidad) * -1 ELSE 0  END as Finaliza" & vbCrLf
            Case 1
                Strsql += ",0 as Inicial" & vbCrLf
                'Strsql += ",CASE TblResultados.IntTipo When  0 THEN Count(TblOportunidades.IdOportunidad)  ELSE 0  END as Nuevo" & vbCrLf
                Strsql += ",Count(TblOportunidades.IdOportunidad)   as Nuevo" & vbCrLf
                Strsql += ",0 as Venta" & vbCrLf
                Strsql += ",0 as Aplazado" & vbCrLf
                Strsql += ",0 as Descartado" & vbCrLf

                Strsql += ",Count(TblOportunidades.IdOportunidad)   as Finaliza" & vbCrLf
            Case 2, 3
                Strsql += ",Count(TblOportunidades.IdOportunidad)   as Inicial" & vbCrLf
                Strsql += ",0 as Nuevo" & vbCrLf
                Strsql += ",0 as Venta" & vbCrLf
                Strsql += ",0 as Aplazado" & vbCrLf
                Strsql += ",0 as Descartado" & vbCrLf

                Strsql += ",Count(TblOportunidades.IdOportunidad)   as Finaliza" & vbCrLf
        End Select



        'Strsql += ",case when IntEstado=0 then count(IntDocumento) else 0 end as documentos" & vbCrLf

        Strsql += ",Sum(TblOportunidades.Presupuesto) as Valor" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblOportunidades" & vbCrLf
        Strsql += "Inner Join TblResultados on  TblOportunidades.Resultado = TblResultados.IdResultado" & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Select Case PRango
            Case 0
            Case 1
            Case 2
                Strsql += "And TblResultados.IntTipo = 0" & vbCrLf
            Case 3

                Strsql += "And TblResultados.IntTipo <> 0" & vbCrLf
                If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
                    Strsql += "And " & VfechaC & " >= '" & Cl_VariablesGlobales.FechaInicial & "'"
                    Strsql += "And " & VfechaC & " <= '" & Cl_VariablesGlobales.FechaFinal & "'"
                Else
                    Strsql += "And " & VfechaC & " >= '" & Forma.Intervalo.FechaI.Text & "'"
                    Strsql += "And " & VfechaC & " <= '" & Forma.Intervalo.FechaF.Text & "'"
                End If

        End Select
        Strsql += "GROUP BY TblOportunidades.Empresa" & vbCrLf
        Strsql += ",TblOportunidades.Resultado" & vbCrLf
        Strsql += ",TblResultados.IntTipo" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf

        Return Strsql
    End Function
    Private Sub LlenarCamposGrupoGestionOp(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Detalle"

                Informe.LlenarArr(VCampos(20), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(21), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
            Case Else

                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                If StrCampo = "Oportunidad" Then
                    Informe.LlenarArr(VCampos(3), "Fecha", "Fecha" & PintNivel, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                End If




                Informe.LlenarArr(VCampos(4), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                Informe.LlenarArr(VCampos(5), "Inicial", "Inicial" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                Informe.LlenarArr(VCampos(6), "Nuevo", "Nuevo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                Informe.LlenarArr(VCampos(7), "Venta", "Venta" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                Informe.LlenarArr(VCampos(8), "Aplazado", "Aplazado" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                Informe.LlenarArr(VCampos(9), "Descartado", "Descartado" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                Informe.LlenarArr(VCampos(10), "Finaliza", "Finaliza" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)


        End Select
        'Informe.LlenarArr(VCampos(6), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub
    Private Sub ImprimirCasosValidacion(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(25) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 80)
        Informe.SetAnchoCampo(VCampos, 2, 300)
        If PGrupoReporte.MuestraDetalle("Caso") Then
            Informe.SetAnchoCampo(VCampos, 3, 110)
            Informe.SetAnchoCampo(VCampos, 4, 110)
            Informe.SetAnchoCampo(VCampos, 5, 110)
            Informe.SetAnchoCampo(VCampos, 6, 90)
            Informe.SetAnchoCampo(VCampos, 7, 50)
        Else
            Informe.SetAnchoCampo(VCampos, 3, 90)
            Informe.SetAnchoCampo(VCampos, 4, 90)
            Informe.SetAnchoCampo(VCampos, 5, 90)
            Informe.SetAnchoCampo(VCampos, 6, 90)
            Informe.SetAnchoCampo(VCampos, 7, 60)
        End If

        Informe.SetAnchoCampo(VCampos, 8, 50)

        Informe.SetAnchoCampo(VCampos, 11, 80)
        Informe.SetAnchoCampo(VCampos, 12, 350)
        Informe.SetAnchoCampo(VCampos, 13, 20)
        Informe.SetAnchoCampo(VCampos, 14, 350)

        Informe.SetAnchoCampo(VCampos, 21, 100)
        Informe.SetAnchoCampo(VCampos, 22, 200)
        Informe.SetAnchoCampo(VCampos, 23, 100)
        Informe.SetAnchoCampo(VCampos, 24, 20)
        Informe.SetAnchoCampo(VCampos, 25, 380)



        StrSql = SqlCasoValidacion(Forma.GrupoReporte)
        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        'PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82


        If PGrupoReporte.MuestraDetalle("Caso") Then
            Informe.LlenarArr(VCampos(1), "CASO", "Caso", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), "TERCERO", "Tercero", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(3), "FECHA INICIO", "Hora", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "FECHA PROY", "Respuesta", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(5), "FECHA LISTO", "TRpta", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(6), "CUMPLIO", "Cumplio", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Else
            Informe.LlenarArr(VCampos(1), "CODIGO", "Codigo", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), "DESCRIPCION", "Descripcion", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(3), "CASOS", "Casos", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "FECHA INICIO", "Hora", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(5), "FECHA PROY", "Respuesta", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(6), "FECHA LISTO", "TRpta", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(7), "CUMPLIO", "Cumplio", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If



        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Informe.StrScript += "Private VGCasos As Double = 0" & vbCrLf
        Informe.StrScript += "Private VTCasos As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoCasoValidacion(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j

        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Dim PbolNegrilla As Boolean = True
        Dim Pborde As Integer = 0
        Informe.LlenarArr(VCampos(2), "TOTALES", "TOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(3), "caso", "Tcaso", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "TCasoImp")
        Informe.StrScript += "Private Sub TCasoImp(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    VTCasos = Convert.ToDouble(Sender.text)" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf

        Informe.CrearTotal("Total", 5, Informe.ACampos)
        Informe.MostrarInformeScript()

    End Sub
    Public Function SqlCasoValidacion(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        StrCondicion = " Where TblEventos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual

        Select Case Forma.CboColumna1.Text
            Case "Inicio"
                Select Case Forma.Intervalo.OptIntervalo.EditValue
                    Case "Periodo"
                        StrCondicion = StrCondicion & " And cast(left(TblEventos.DatFecha,11) as datetime) >= '" & Cl_VariablesGlobales.FechaInicial & "'"
                        StrCondicion = StrCondicion & " And cast(left(TblEventos.DatFecha,11) as datetime) <= '" & Cl_VariablesGlobales.FechaFinal & "'"
                    Case Else
                        StrCondicion = StrCondicion & " And cast(left(TblEventos.DatFecha,11) as datetime) >= '" & Forma.Intervalo.FechaI.Text & "'"
                        StrCondicion = StrCondicion & " And cast(left(TblEventos.DatFecha,11) as datetime) <= '" & Forma.Intervalo.FechaF.Text & "'"
                End Select
            Case "Cierre Proyectado"
                Select Case Forma.Intervalo.OptIntervalo.EditValue
                    Case "Periodo"
                        StrCondicion = StrCondicion & " And cast(left(TblEventos.DatFechaProy,11) as datetime) >= '" & Cl_VariablesGlobales.FechaInicial & "'"
                        StrCondicion = StrCondicion & " And cast(left(TblEventos.DatFechaProy,11) as datetime) <= '" & Cl_VariablesGlobales.FechaFinal & "'"
                    Case Else
                        StrCondicion = StrCondicion & " And cast(left(TblEventos.DatFechaProy,11) as datetime) >= '" & Forma.Intervalo.FechaI.Text & "'"
                        StrCondicion = StrCondicion & " And cast(left(TblEventos.DatFechaProy,11) as datetime) <= '" & Forma.Intervalo.FechaF.Text & "'"
                End Select

            Case "Fecha2"
                Select Case Forma.Intervalo.OptIntervalo.EditValue
                    Case "Periodo"
                        StrCondicion = StrCondicion & " And cast(left(TblEventos. DatFecha2,11) as datetime) >= '" & Cl_VariablesGlobales.FechaInicial & "'"
                        StrCondicion = StrCondicion & " And cast(left(TblEventos. DatFecha2,11) as datetime) <= '" & Cl_VariablesGlobales.FechaFinal & "'"
                    Case Else
                        StrCondicion = StrCondicion & " And cast(left(TblEventos. DatFecha2,11) as datetime) >= '" & Forma.Intervalo.FechaI.Text & "'"
                        StrCondicion = StrCondicion & " And cast(left(TblEventos. DatFecha2,11) as datetime) <= '" & Forma.Intervalo.FechaF.Text & "'"
                End Select
            Case Else

        End Select

        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion

        Select Case Forma.CboColumna2.Text
            Case "Cumplio"
                StrCondicion += "AND cast(left(TblEventos.DatFecha2,11) as datetime) < cast(left(TblEventos.DatFechaProy,11) as datetime) " & vbCrLf
            Case "No Cumplio"
                StrCondicion += "AND cast(left(TblEventos.DatFecha2,11) as datetime) > cast(left(TblEventos.DatFechaProy,11) as datetime) " & vbCrLf
        End Select

        Dim StrGrupox

        StrGrupox = "TblEventos.IntEmpresa" & Cl_Informes.SelectGNiv(Forma.GrupoReporte, 0)


        Strsql = " Select  "
        Strsql += " (CASE ROW_NUMBER() Over (partition by " & StrGrupox & " Order by  TblEventos.IntEmpresa) When 1 THEN Count(TblEventos.IntIdEvento)  ELSE 0 END) as Caso" & vbCrLf

        Strsql += ", CASE when cast(left(TblEventos.DatFecha2,11) as datetime) <= cast(left(TblEventos.DatFechaProy,11) as datetime) then 'Si' else 'No' end as cumple " & vbCrLf

        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += " FROM TblEventos " & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += " GROUP BY TblEventos.IntEmpresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        Strsql += ",cast(left(TblEventos.DatFecha2,11) as datetime)" & vbCrLf
        Strsql += ",cast(left(TblEventos.DatFechaProy,11) as datetime) " & vbCrLf

        Return Strsql
    End Function
    Private Sub LlenarCamposGrupoCasoValidacion(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Actividad", "NivelD"
                Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
                Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(23), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(24), Campo(3), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(25), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
                Informe.LlenarArr(VCampos(7), "cumple", "cumple1" & PintNivel, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
            Case "Caso"
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
                Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
                Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
                Informe.LlenarArr(VCampos(6), "cumple", "cumple1" & PintNivel, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)

            Case "CasoDet"
                pBolNegrilla = False
                Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(12), Campo(4), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
                Informe.LlenarArr(VCampos(14), Campo(5), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
                Informe.LlenarArr(VCampos(7), "cumple", "cumple1" & PintNivel, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)



            Case Else
                If StrCampo = "Fecha" Then
                    Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Else
                    Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                End If
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

                Informe.LlenarArr(VCampos(3), "Caso", "Caso" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "CasoImp" & PintNivel)
                Informe.StrScript += "Private Sub CasoImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
                Informe.StrScript += "  Try" & vbCrLf
                Informe.StrScript += "    VGCasos = Convert.ToDouble(Sender.text)" & vbCrLf
                Informe.StrScript += "  Catch ex As Exception" & vbCrLf
                Informe.StrScript += "  End Try" & vbCrLf
                Informe.StrScript += "End Sub" & vbCrLf

        End Select


        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub

    Private Sub ImprimirCumplimientoFechas(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(25) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 80)
        Informe.SetAnchoCampo(VCampos, 2, 300)
        If PGrupoReporte.MuestraDetalle("Caso") Then
            Informe.SetAnchoCampo(VCampos, 3, 110)
            Informe.SetAnchoCampo(VCampos, 4, 110)
            Informe.SetAnchoCampo(VCampos, 5, 110)
            Informe.SetAnchoCampo(VCampos, 6, 90)
            Informe.SetAnchoCampo(VCampos, 7, 50)
        Else
            Informe.SetAnchoCampo(VCampos, 3, 90)
            Informe.SetAnchoCampo(VCampos, 4, 90)
            Informe.SetAnchoCampo(VCampos, 5, 90)
            Informe.SetAnchoCampo(VCampos, 6, 90)
            Informe.SetAnchoCampo(VCampos, 7, 60)
        End If

        Informe.SetAnchoCampo(VCampos, 8, 50)

        Informe.SetAnchoCampo(VCampos, 11, 80)
        Informe.SetAnchoCampo(VCampos, 12, 350)
        Informe.SetAnchoCampo(VCampos, 13, 20)
        Informe.SetAnchoCampo(VCampos, 14, 350)

        Informe.SetAnchoCampo(VCampos, 21, 100)
        Informe.SetAnchoCampo(VCampos, 22, 200)
        Informe.SetAnchoCampo(VCampos, 23, 100)
        Informe.SetAnchoCampo(VCampos, 24, 20)
        Informe.SetAnchoCampo(VCampos, 25, 380)



        StrSql = SqlCumplimientoFechas(Forma.GrupoReporte)
        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        'PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82


        If PGrupoReporte.MuestraDetalle("Caso") Then
            Informe.LlenarArr(VCampos(1), "CASO", "Caso", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), "TERCERO", "Tercero", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Select Case Forma.CboColumna3.SelectedIndex
                Case 0
                    Informe.LlenarArr(VCampos(3), "FECHA INICIO", "Hora", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Case 1
                    Informe.LlenarArr(VCampos(3), Cl_VariablesGlobales.CrmDesFecha1, "Hora", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Case 2
                    Informe.LlenarArr(VCampos(3), Cl_VariablesGlobales.CrmDesFecha2, "Hora", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Case 3
                    Informe.LlenarArr(VCampos(3), Cl_VariablesGlobales.CrmDesFecha3, "Hora", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Case 4
                    Informe.LlenarArr(VCampos(3), Cl_VariablesGlobales.CrmDesFecha4, "Hora", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


            End Select

            Select Case Forma.CboColumna1.SelectedIndex
                Case 0
                    Informe.LlenarArr(VCampos(4), Cl_VariablesGlobales.CrmDesFecha1, "Respuesta", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Case 1
                    Informe.LlenarArr(VCampos(4), Cl_VariablesGlobales.CrmDesFecha2, "Respuesta", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Case 2
                    Informe.LlenarArr(VCampos(4), Cl_VariablesGlobales.CrmDesFecha3, "Respuesta", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Case 3
                    Informe.LlenarArr(VCampos(4), Cl_VariablesGlobales.CrmDesFecha4, "Respuesta", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            End Select

            Informe.LlenarArr(VCampos(5), "DIAS", "TRpta", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(6), "CUMPLIO", "Cumplio", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Else
            Informe.LlenarArr(VCampos(1), "CODIGO", "Codigo", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), "DESCRIPCION", "Descripcion", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(3), "CASOS", "Casos", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Select Case Forma.CboColumna3.SelectedIndex
                Case 0
                    Informe.LlenarArr(VCampos(4), "FECHA INICIO", "Hora", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Case 1
                    Informe.LlenarArr(VCampos(4), Cl_VariablesGlobales.CrmDesFecha1, "Hora", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Case 2
                    Informe.LlenarArr(VCampos(4), Cl_VariablesGlobales.CrmDesFecha2, "Hora", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Case 3
                    Informe.LlenarArr(VCampos(4), Cl_VariablesGlobales.CrmDesFecha3, "Hora", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

                Case 4
                    Informe.LlenarArr(VCampos(4), Cl_VariablesGlobales.CrmDesFecha4, "Hora", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            End Select

            Select Case Forma.CboColumna1.SelectedIndex
                Case 0
                    Informe.LlenarArr(VCampos(5), Cl_VariablesGlobales.CrmDesFecha1, "Respuesta", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Case 1
                    Informe.LlenarArr(VCampos(5), Cl_VariablesGlobales.CrmDesFecha2, "Respuesta", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Case 2
                    Informe.LlenarArr(VCampos(5), Cl_VariablesGlobales.CrmDesFecha3, "Respuesta", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Case 3
                    Informe.LlenarArr(VCampos(5), Cl_VariablesGlobales.CrmDesFecha4, "Respuesta", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            End Select
            Informe.LlenarArr(VCampos(6), "DIAS", "TRpta", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(7), "CUMPLIO", "Cumplio", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If



        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Informe.StrScript += "Private VGCasos As Double = 0" & vbCrLf
        Informe.StrScript += "Private VTCasos As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoCumplimientoFechas(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j

        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Dim PbolNegrilla As Boolean = True
        Dim Pborde As Integer = 0
        Informe.LlenarArr(VCampos(2), "TOTALES", "TOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(3), "caso", "Tcaso", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "TCasoImp")
        Informe.StrScript += "Private Sub TCasoImp(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    VTCasos = Convert.ToDouble(Sender.text)" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf

        Informe.CrearTotal("Total", 5, Informe.ACampos)
        Informe.MostrarInformeScript()

    End Sub

    Public Function SqlCumplimientoFechas(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        Dim Fecha1 As String = "TblEventos.DatFecha"
        Dim fecha2 As String = "TblEventos.DatFechaProy"

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        StrCondicion = " Where TblEventos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual

        Select Case Forma.CboColumna3.SelectedIndex
            Case 0
                Fecha1 = "TblEventos.DatFecha"
            Case 1
                Fecha1 = "TblEventos.DatFechaProy"
            Case 2
                Fecha1 = "TblEventos.DatFecha2"
            Case 3
                Fecha1 = "TblEventos.DatFecha3"
            Case 4
                Fecha1 = "TblEventos.DatFecha4"
        End Select

        Select Case Forma.CboColumna1.SelectedIndex

            Case 0
                fecha2 = "TblEventos.DatFechaProy"
            Case 1
                fecha2 = "TblEventos.DatFecha2"
            Case 2
                fecha2 = "TblEventos.DatFecha3"
            Case 3
                fecha2 = "TblEventos.DatFecha4"
        End Select


        Select Case Forma.Intervalo.OptIntervalo.EditValue
            Case "Periodo"
                StrCondicion += " And cast(left(TblEventos.DatFecha,11) as datetime) >= '" & Cl_VariablesGlobales.FechaInicial & "'"
                StrCondicion += " And cast(left(TblEventos.DatFecha,11) as datetime) <= '" & Cl_VariablesGlobales.FechaFinal & "'"
            Case Else
                StrCondicion += " And cast(left(TblEventos.DatFecha,11) as datetime) >= '" & Forma.Intervalo.FechaI.Text & "'"
                StrCondicion += " And cast(left(TblEventos.DatFecha,11) as datetime) <= '" & Forma.Intervalo.FechaF.Text & "'"
        End Select


        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion

        'se valida la condicion de si cumple o no cumple
        Select Case Forma.CboColumna4.Text
            Case "Cumplio"
                Select Case Forma.CboColumna2.Text
                    'se le suma a la fecha inicial la referencia 1
                    Case "Referencia1"
                        StrCondicion += "AND cast(left(DATEADD(DAY, CONVERT(numeric, Tbldocumentos.StrReferencia1), " & Fecha1 & "),11) As datetime) >= cast(left(" & fecha2 & ",11) as datetime) " & vbCrLf
                        'se le suma a la fecha inicial la referencia 2
                    Case "Referencia2"
                        StrCondicion += "AND cast(left(DATEADD(DAY, CONVERT(numeric, Tbldocumentos.StrReferencia2), " & Fecha1 & "),11) As datetime) >= cast(left(" & fecha2 & ",11) as datetime) " & vbCrLf
                End Select

            Case "No Cumplio"
                Select Case Forma.CboColumna2.Text
                     'se le suma a la fecha inicial la referencia 1
                    Case "Referencia1"
                        StrCondicion += "AND cast(left(DATEADD(DAY, CONVERT(numeric, Tbldocumentos.StrReferencia2), " & Fecha1 & "),11) As datetime) < cast(left(" & fecha2 & ",11) as datetime) " & vbCrLf
                    'se le suma a la fecha inicial la referencia 2
                    Case "Referencia2"
                        StrCondicion += "AND cast(left(DATEADD(DAY, CONVERT(numeric, Tbldocumentos.StrReferencia2), " & Fecha1 & "),11) As datetime)< cast(left(" & fecha2 & ",11) as datetime) " & vbCrLf
                End Select



        End Select

        Dim StrGrupox As String = ""

        StrGrupox = "TblEventos.IntEmpresa" & Cl_Informes.SelectGNiv(Forma.GrupoReporte, 0)


        Strsql = " Select  "
        Strsql += " (CASE ROW_NUMBER() Over (partition by " & StrGrupox & " Order by  TblEventos.IntEmpresa) When 1 THEN Count(TblEventos.IntIdEvento)  ELSE 0 END) as Caso" & vbCrLf

        Strsql += ", cast(left( " & Fecha1 & " ,11) As datetime) As  Fecha1" & vbCrLf
        Strsql += ", cast(left(" & fecha2 & ",11) As datetime) As  Fecha2" & vbCrLf



        Select Case Forma.CboColumna2.Text
            Case "Referencia1"
                Strsql += ", Tbldocumentos.StrReferencia1 As  Dias " & vbCrLf
            Case "Referencia2"
                Strsql += ", Tbldocumentos.StrReferencia2 As  Dias " & vbCrLf
            Case Else
                Strsql += ", 0 As  Dias " & vbCrLf
        End Select

        ''Se comparan las fechas

        Select Case Forma.CboColumna2.Text
            Case "Referencia1"
                Strsql += ", Case When cast(left(DATEADD(DAY, CONVERT(numeric, Tbldocumentos.StrReferencia1), " & Fecha1 & "),11) As datetime) >= cast(left(" & fecha2 & ",11) As datetime) Then 'Si' else 'No' end as cumple " & vbCrLf
            Case "Referencia2"
                Strsql += ", CASE when cast(left(DATEADD(DAY, CONVERT(numeric, Tbldocumentos.StrReferencia2), " & Fecha1 & "),11) as datetime) >= cast(left(" & fecha2 & ",11) as datetime) then 'Si' else 'No' end as cumple " & vbCrLf
            Case Else
                Strsql += ", CASE when cast(left( " & Fecha1 & ",11) as datetime) >= cast(left(" & fecha2 & ",11) as datetime) then 'Si' else 'No' end as cumple " & vbCrLf
        End Select


        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += " FROM TblEventos " & vbCrLf
        Strsql += " INNER Join TblDocumentos ON TblDocumentos.IntEmpresa = TblEventos.IntEmpresa And TblDocumentos.IntTransaccion = tbleventos.IntTransaccion And TblDocumentos.IntDocumento = TblEventos.IntDocumento" & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += " GROUP BY TblEventos.IntEmpresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        Strsql += ",cast(left(TblEventos.DatFecha2,11) as datetime)" & vbCrLf
        Strsql += ",cast(left(TblEventos.DatFechaProy,11) as datetime) " & vbCrLf
        Strsql += ", " & Fecha1 & vbCrLf
        Strsql += ", " & fecha2 & vbCrLf
        Select Case Forma.CboColumna2.Text
            Case "Referencia1"
                Strsql += ", Tbldocumentos.StrReferencia1 " & vbCrLf
            Case "Referencia2"
                Strsql += ", Tbldocumentos.StrReferencia2" & vbCrLf
        End Select


        Return Strsql
    End Function


    Private Sub LlenarCamposGrupoCumplimientoFechas(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Actividad", "NivelD"
                Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
                Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(23), "Fecha1", PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(24), "Fecha2", PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(25), "Dias", PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
                Informe.LlenarArr(VCampos(7), "cumple", "cumple1" & PintNivel, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
            Case "Caso"
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), "Fecha1", PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
                Informe.LlenarArr(VCampos(4), "Fecha2", PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
                Informe.LlenarArr(VCampos(5), "Dias", PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(6), "cumple", "cumple1" & PintNivel, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




            Case Else
                If StrCampo = "Fecha" Then
                    Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Else
                    Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                End If
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

                Informe.LlenarArr(VCampos(3), "Caso", "Caso" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "CasoImp" & PintNivel)
                Informe.StrScript += "Private Sub CasoImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
                Informe.StrScript += "  Try" & vbCrLf
                Informe.StrScript += "    VGCasos = Convert.ToDouble(Sender.text)" & vbCrLf
                Informe.StrScript += "  Catch ex As Exception" & vbCrLf
                Informe.StrScript += "  End Try" & vbCrLf
                Informe.StrScript += "End Sub" & vbCrLf

        End Select


        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub


    Private Sub ImprimirTiempos(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(25) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 80)
        Informe.SetAnchoCampo(VCampos, 2, 300)
        If PGrupoReporte.MuestraDetalle("Caso") Then
            Informe.SetAnchoCampo(VCampos, 3, 110)
            Informe.SetAnchoCampo(VCampos, 4, 110)
            Informe.SetAnchoCampo(VCampos, 5, 110)
            Informe.SetAnchoCampo(VCampos, 6, 90)
            Informe.SetAnchoCampo(VCampos, 7, 50)
        Else
            Informe.SetAnchoCampo(VCampos, 3, 90)
            Informe.SetAnchoCampo(VCampos, 4, 90)
            Informe.SetAnchoCampo(VCampos, 5, 90)
            Informe.SetAnchoCampo(VCampos, 6, 90)
            Informe.SetAnchoCampo(VCampos, 7, 60)
        End If

        Informe.SetAnchoCampo(VCampos, 8, 50)

        Informe.SetAnchoCampo(VCampos, 11, 80)
        Informe.SetAnchoCampo(VCampos, 12, 350)
        Informe.SetAnchoCampo(VCampos, 13, 20)
        Informe.SetAnchoCampo(VCampos, 14, 350)

        Informe.SetAnchoCampo(VCampos, 21, 100)
        Informe.SetAnchoCampo(VCampos, 22, 200)
        Informe.SetAnchoCampo(VCampos, 23, 100)
        Informe.SetAnchoCampo(VCampos, 24, 20)
        Informe.SetAnchoCampo(VCampos, 25, 380)

        If Forma.TblFiltro1.TxtClave.Text = "*" Or Forma.TblFiltro2.TxtClave.Text = "*" Then
            Cl_FuncionesForms.MensajeAdvertencia("Se debe seleccionar una opcion, no se puede filtrar por todas.")
            Exit Sub
        End If

        StrSql = SqlTiempos(Forma.GrupoReporte)
        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        'PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82


        If PGrupoReporte.MuestraDetalle("Caso") Then
            Informe.LlenarArr(VCampos(1), "CASO", "Caso", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), "TERCERO", "Tercero", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(3), "FECHA 1", "Hora", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "FECHA 2", "Respuesta", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(5), "", "TRpta", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(6), "TIEMPO", "Cumplio", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Else
            Informe.LlenarArr(VCampos(1), "CODIGO", "Codigo", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), "DESCRIPCION", "Descripcion", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(3), "CASOS", "Casos", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "FECHA 1", "Hora", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "FECHA 2", "Respuesta", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(6), "", "TRpta", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(7), "TIEMPO", "Cumplio", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If



        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Informe.StrScript += "Private VGCasos As Double = 0" & vbCrLf
        Informe.StrScript += "Private VTCasos As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoTiempos(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j

        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Dim PbolNegrilla As Boolean = True
        Dim Pborde As Integer = 0
        Informe.LlenarArr(VCampos(2), "TOTALES", "TOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(3), "caso", "Tcaso", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "TCasoImp")
        Informe.StrScript += "Private Sub TCasoImp(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    VTCasos = Convert.ToDouble(Sender.text)" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf

        Informe.CrearTotal("Total", 5, Informe.ACampos)
        Informe.MostrarInformeScript()

    End Sub

    Public Function SqlTiempos(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        StrCondicion = " Where TblEventos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual



        Select Case Forma.Intervalo.OptIntervalo.EditValue
            Case "Periodo"
                StrCondicion = StrCondicion & " And cast(left(TblEventos.DatFecha,11) as datetime) >= '" & Cl_VariablesGlobales.FechaInicial & "'"
                StrCondicion = StrCondicion & " And cast(left(TblEventos.DatFecha,11) as datetime) <= '" & Cl_VariablesGlobales.FechaFinal & "'"
            Case Else
                StrCondicion = StrCondicion & " And cast(left(TblEventos.DatFecha,11) as datetime) >= '" & Forma.Intervalo.FechaI.Text & "'"
                StrCondicion = StrCondicion & " And cast(left(TblEventos.DatFecha,11) as datetime) <= '" & Forma.Intervalo.FechaF.Text & "'"
        End Select


        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion
        QryFechasCasos(Forma.GrupoReporte, StrCondicion)

        Strsql = " Select  count(*) as Caso, F.FechaUno as Fecha1, F.FechaDos as Fecha2, AVG( F.Minutos) as Minutos "

        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += " FROM TblEventos " & vbCrLf
        Strsql += " INNER Join QryFechasCasos" & Cl_VariablesGlobales.Usuario.Usuario & " as F ON  tbleventos.IntIdEvento = F.IntEvento" & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += " GROUP BY TblEventos.IntEmpresa" & vbCrLf
        Strsql += ", F.Caso, F.FechaUno, F.FechaDos "
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf




        Return Strsql
    End Function

    Public Function SqlCboFiltro1(ByVal PGruponivel As GruposReporte, Pstrcondicion As String) As String
        Dim Strsql As String
        Dim StrCondicion As String = Pstrcondicion

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)

        Strsql = " Select max(DatFechaF) As fecha1
                    ,null  As fecha2
                    ,TblEventos.IntIdEvento  as IntEvento" & vbCrLf

        Strsql += "FROM TblEventos" & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += "INNER JOIN TblDetalleEventos ON TblEventos.IntEmpresa = TblDetalleEventos.IntEmpresa And TblEventos.IntIdEvento = TblDetalleEventos.IntEvento" & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Select Case Forma.CboColumna1.SelectedIndex
            Case 0
                Strsql += " and IntEstadoEvento = '" & Forma.TblFiltro1.TxtClave.Text & "'" & vbCrLf
            Case 1
                Strsql += " and StrActividad = '" & Forma.TblFiltro1.TxtClave.Text & "'" & vbCrLf
        End Select
        Strsql += " GROUP BY TblEventos.IntEmpresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        Return Strsql
    End Function


    Public Function SqlCboFiltro2(ByVal PGruponivel As GruposReporte, Pstrcondicion As String) As String
        Dim Strsql As String
        Dim StrCondicion As String = Pstrcondicion

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)

        Strsql = " Select null As fecha1
                    ,max(DatFechaF)  As fecha2
                    ,TblEventos.IntIdEvento  as IntEvento" & vbCrLf
        Strsql += "FROM TblEventos" & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += "INNER JOIN TblDetalleEventos ON TblEventos.IntEmpresa = TblDetalleEventos.IntEmpresa And TblEventos.IntIdEvento = TblDetalleEventos.IntEvento" & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Select Case Forma.CboColumna1.SelectedIndex
            Case 0
                Strsql += " and IntEstadoEvento = '" & Forma.TblFiltro2.TxtClave.Text & "'" & vbCrLf
            Case 1
                Strsql += " and StrActividad = '" & Forma.TblFiltro2.TxtClave.Text & "'" & vbCrLf
        End Select
        Strsql += " GROUP BY TblEventos.IntEmpresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        Return Strsql
    End Function

    Public Sub QryFechasCasos(ByVal PGruponivel As GruposReporte, ByVal PStrCondicion As String)
        Dim Strsql As String
        Dim StrSqlfechas As String

        StrSqlfechas = SqlCboFiltro1(Forma.GrupoReporte, PStrCondicion) & vbCrLf
        StrSqlfechas += "Union all" & vbCrLf
        StrSqlfechas += SqlCboFiltro2(Forma.GrupoReporte, PStrCondicion) & vbCrLf

        Strsql = "SELECT count(*) as Caso, max(fecha1) as FechaUno ,max(fecha2) as FechaDos, DATEDIFF(minute,max(fecha1),max(fecha2)) as Minutos, IntEvento "

        Strsql += "from (" & vbCrLf
        Strsql += StrSqlfechas & vbCrLf
        Strsql += ")" & vbCrLf
        Strsql += "Resultado" & vbCrLf
        Strsql += " GROUP BY IntEvento" & vbCrLf


        Call Cl_FuncionesBD.ActualizaConsulta("QryFechasCasos" & Cl_VariablesGlobales.Usuario.Usuario, Strsql)
    End Sub

    Private Sub LlenarCamposGrupoTiempos(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Actividad", "NivelD"
                Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
                Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(23), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(24), "Fecha1", PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(25), "Fecha2", PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
                Informe.LlenarArr(VCampos(6), "Minutos", "cumple1" & PintNivel, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
            Case "Caso"
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), "Fecha1", PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
                Informe.LlenarArr(VCampos(4), "Fecha2", PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd hh:mm", False)
                'Informe.LlenarArr(VCampos(5), "Fecha2", PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(6), "Minutos", "cumple1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




            Case Else
                If StrCampo = "Fecha1" Then
                    Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Else
                    Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                End If
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

                Informe.LlenarArr(VCampos(3), "Caso", "Caso" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "CasoImp" & PintNivel)
                Informe.StrScript += "Private Sub CasoImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
                Informe.StrScript += "  Try" & vbCrLf
                Informe.StrScript += "    VGCasos = Convert.ToDouble(Sender.text)" & vbCrLf
                Informe.StrScript += "  Catch ex As Exception" & vbCrLf
                Informe.StrScript += "  End Try" & vbCrLf
                Informe.StrScript += "End Sub" & vbCrLf

        End Select


        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub

End Class
