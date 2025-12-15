Imports FworkHgi
Imports System.IO
Imports System.Xml
''' <summary>
''' Clase controladora del formulario Reportes 
''' </summary>
''' <remarks></remarks>

Public Class Ctrl_IAdministrativos
    Public Structure Relaciones
        Dim StrRelacion As String
        Dim BolRelacion As Boolean
    End Structure

    Private Forma As FrmIAdministrativos
    Dim StrCondicion As String = ""
    Dim IntExpresado As Long = 1
    Dim PintAlto As Integer
    Dim PintArr As Integer
    Dim RelPlanContable As Relaciones
    Dim PComprobante As Relaciones
    Dim PComprobanteQ As Relaciones

    Dim PTercero As Relaciones
    Dim PTercero2 As Relaciones
    Dim PSucursal As Relaciones
    Dim PCCosto As Relaciones
    Dim PSubCCosto As Relaciones
    Dim RelActivo As Relaciones
    Dim RelActivoPpal As Relaciones
    Dim PGrupo As Relaciones



    Sub New(ByVal _forma As FrmIAdministrativos)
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
                Case "Documentos", "Documentos Año"
                    ImprimirDocumentos(Forma.GrupoReporte, Fuente, Tamano, 1)
                Case "Activos Fijos"
                    ImprimirActivos(Forma.GrupoReporte, Fuente, Tamano, 1)
                Case "Diferidos"
                    ImprimirDiferidos(Forma.GrupoReporte, Fuente, Tamano, 1)
                Case "Consecutivos"
                    ImprimirConsecutivos(Forma.GrupoReporte, Fuente, Tamano, Forma.ChkFiltro1.Checked)
                Case "Hojas Registrados"
                    ImprimirRegistrados(Forma.GrupoReporte, Fuente, Tamano)
                Case "Saldos por Edades"
                    ImprimirSaldoporEdades(Forma.GrupoReporte, Fuente, Tamano)
                Case Else

            End Select






        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub



    Private Sub QuitaRelaciones()
        RelPlanContable.BolRelacion = False
        PComprobanteQ.BolRelacion = False
        PComprobante.BolRelacion = False
        PTercero.BolRelacion = False
        PTercero.BolRelacion = False
        PSucursal.BolRelacion = False
        PCCosto.BolRelacion = False
        PSubCCosto.BolRelacion = False
        RelActivo.BolRelacion = False
        RelActivoPpal.BolRelacion = False
        PGrupo.BolRelacion = False




    End Sub
    Private Sub SetRelaciones()
        Select Case Forma.Informe.CboInforme.Text
            Case "Documentos", "Documentos Año"



                RelPlanContable.StrRelacion = "LEFT JOIN " & Cl_VariablesGlobales.PlanContable & " AS TblPlanContable ON TblConDetalleDocumentos.intempresa= TblPlanContable.intEmpresa and TblConDetalleDocumentos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
                PComprobante.StrRelacion = "LEFT JOIN TblComprobantes ON TblConDocumentos.IntEmpresa = TblComprobantes.IntEmpresa and TblConDocumentos.StrComprobante = TblComprobantes.StrIdComprobante" & vbCrLf
                PTercero.StrRelacion = "LEFT JOIN TblTerceros ON TblConDetalleDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                PTercero2.StrRelacion = "LEFT JOIN TblTerceros TblTerceros2  ON TblConDetalleDocumentos.StrTercero2 = TblTerceros2.StrIdTercero" & vbCrLf
                PSucursal.StrRelacion = "LEFT JOIN TblSucursales ON TblConDetalleDocumentos.IntEmpresa = TblSucursales.IntEmpresa and TblConDetalleDocumentos.StrSucursal = TblSucursales.StrIdSucursal" & vbCrLf
                PCCosto.StrRelacion = "LEFT JOIN TblCCosto ON TblConDetalleDocumentos.IntEmpresa  = TblCCosto.IntEmpresa and TblConDetalleDocumentos.StrCCosto = TblCCosto.StrIdCcosto" & vbCrLf
                PSubCCosto.StrRelacion = "LEFT JOIN TblSubCCosto ON TblConDetalleDocumentos.IntEmpresa = TblSubCCosto.IntEmpresa and TblConDetalleDocumentos.StrSubCCosto = TblSubCCosto.StrIdSubCcosto" & vbCrLf
                RelActivo.StrRelacion = "LEFT JOIN TblConActivos ON TblConDetalleDocumentos.StrActivo = TblConActivos.StrIdActivo and TblConDetalleDocumentos.IntEmpresa = TblConActivos.IntEmpresa" & vbCrLf
            Case "Activos Fijos"
                PTercero.StrRelacion = "LEFT JOIN TblTerceros ON TblConActivos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                PSucursal.StrRelacion = "LEFT JOIN TblSucursales ON  TblConActivos.IntEmpresa = TblSucursales.IntEmpresa AND TblConActivos.StrSucursal = TblSucursales.StrIdSucursal" & vbCrLf
                PCCosto.StrRelacion = "LEFT JOIN TblCCosto ON  TblConActivos.IntEmpresa = TblCCosto.IntEmpresa and  TblConActivos.StrCCosto = TblCCosto.StrIdCcosto" & vbCrLf
                PSubCCosto.StrRelacion = "LEFT JOIN TblSubCCosto ON TblConActivos.IntEmpresa = TblSubCCosto.IntEmpresa And TblConActivos.StrSubCCosto = TblSubCCosto.StrIdSubCcosto" & vbCrLf
                PGrupo.StrRelacion = "LEFT JOIN TblGrupoActivos ON  TblConActivos.IntEmpresa = TblGrupoActivos.IntEmpresa and TblConActivos.StrGrupo = TblGrupoActivos.StrIdGrupoActivo" & vbCrLf
                RelActivoPpal.StrRelacion = "LEFT JOIN TblConActivos as TblConActivosPpal ON TblConActivos.IntEmpresa = TblConActivosPpal.IntEmpresa and TblConActivos.StrActivoPpal = TblConActivosPpal.StrIdActivo" & vbCrLf
            Case "Diferidos"
                PTercero.StrRelacion = "LEFT JOIN TblTerceros ON TblParDiferidos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                PSucursal.StrRelacion = "LEFT JOIN TblSucursales ON TblParDiferidos.Intempresa = TblSucursales.IntEmpresa And TblParDiferidos.StrSucursal = TblSucursales.StrIdSucursal" & vbCrLf
                PCCosto.StrRelacion = "LEFT JOIN TblCCosto ON TblParDiferidos.IntEmpresa = TblCCosto.IntEmpresa And TblParDiferidos.StrCCosto = TblCCosto.StrIdCcosto" & vbCrLf
                PSubCCosto.StrRelacion = "LEFT JOIN TblSubCCosto ON TblParDiferidos.IntEmpresa = TblSubCCosto.IntEmpresa and  TblParDiferidos.StrSubCCosto = TblSubCCosto.StrIdSubCcosto" & vbCrLf
            Case "Consecutivos"
                PComprobante.StrRelacion = "LEFT JOIN TblComprobantes ON TblConDocumentos.IntEmpresa = TblComprobantes.IntEmpresa and TblConDocumentos.StrComprobante = TblComprobantes.StrIdComprobante" & vbCrLf
                PComprobanteQ.StrRelacion = "LEFT JOIN TblComprobantes ON QryConsecutivos.IntEmpresa = TblComprobantes.IntEmpresa and QryConsecutivos.StrComprobante = TblComprobantes.StrIdComprobante" & vbCrLf

            Case "Saldos por Edades"
                If Cl_VariablesGlobales.ModoActual = 1 Then
                    RelPlanContable.StrRelacion = "LEFT JOIN TblPlanContableNIIF as TblPlanContable ON QryConSaldos.IntEmpresa = TblPlanContable.IntEmpresa and  QryConSaldos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
                Else
                    RelPlanContable.StrRelacion = "LEFT JOIN TblPlanContablePCGA as TblPlanContable ON  QryConSaldos.IntEmpresa = TblPlanContable.IntEmpresa and  QryConSaldos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
                End If
                PTercero.StrRelacion = "LEFT JOIN TblTerceros ON QryConSaldos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf

            Case Else


        End Select

    End Sub
    Public Sub EvaluarListas(ByVal PGrupoNivel As GruposReporte)
        IntExpresado = 1
        Select Case Forma.ExpresadoEn.Text
            Case "Miles"
                IntExpresado = 1000
            Case "Millones"
                IntExpresado = 1000000
        End Select
        EvaluarCampos(PGrupoNivel)

    End Sub
    Private Sub EvaluarCampos(ByRef PGrupoReporte As GruposReporte)
        Dim j As Integer
        Try
            For j = 1 To PGrupoReporte.VItems
                PGrupoReporte.LimpiarCampos(j)
                If PGrupoReporte.AGrupoRep(j).Campo <> "" Then


                    With PGrupoReporte.ACampos(j)


                        Select Case Forma.Informe.CboInforme.Text
                            Case "Documentos", "Documentos Año"
                                Select Case PGrupoReporte.AGrupoRep(j).Campo
                                    Case "Cuenta"
                                        .StrCampoC = " TblPlanContable.StrIdCuenta "
                                        .StrCampoD = " TblPlanContable.StrDescripcion "
                                        RelPlanContable.BolRelacion = True
                                    Case "Comprobante"
                                        .StrCampoC = " TblComprobantes.StrIdComprobante "
                                        .StrCampoD = " TblComprobantes.StrDescripcion "
                                        PComprobante.BolRelacion = True
                                    Case "Periodo"
                                        .StrCampoC = " TblConDocumentos.IntPeriodo "
                                        .StrCampoD = " TblConDocumentos.IntAno "

                                    Case "Documento"
                                        .StrCampoC = " TblConDocumentos.IntDocumento "
                                        .StrCampo1 = " TblConDocumentos.DatFecha "

                                    Case "Detalle"
                                        '.StrCampoC = " TblConDetalleDocumentos.StrCuenta "
                                        .StrCampoC = " TblPlanContable.StrIdCuenta"
                                        .StrCampoD = " TblConDetalleDocumentos.StrTercero "
                                        .StrCampo1 = " TblConDetalleDocumentos.StrReferencia "
                                        .StrCampo2 = " TblConDetalleDocumentos.StrDetalle "
                                        '.StrCampo3 = " TblConDetalleDocumentos.IntId "
                                        RelPlanContable.BolRelacion = True

                                    Case "Tercero"
                                        .StrCampoC = " TblTerceros.StrIdTercero "
                                        .StrCampoD = " TblTerceros.StrNombre "
                                        PTercero.BolRelacion = True

                                    Case "Tercero2"
                                        .StrCampoC = " TblTerceros2.StrIdTercero "
                                        .StrCampoD = " TblTerceros2.StrNombre "
                                        PTercero2.BolRelacion = True
                                    Case "Sucursal"
                                        .StrCampoC = " TblSucursales.StrIdSucursal "
                                        .StrCampoD = " TblSucursales.StrDescripcion "
                                        PSucursal.BolRelacion = True
                                    Case "CCosto"
                                        .StrCampoC = " TblCCosto.StrIdCCosto "
                                        .StrCampoD = " TblCCosto.StrDescripcion "
                                        PCCosto.BolRelacion = True
                                    Case "SubCCosto"
                                        .StrCampoC = " TblSubCCosto.StrIdSubCCosto "
                                        .StrCampoD = " TblSubCCosto.StrDescripcion "
                                        PSubCCosto.BolRelacion = True
                                    Case "Activo"
                                        .StrCampoC = " TblConActivos.StrIdActivo "
                                        .StrCampoD = " TblConActivos.StrDescripcion "
                                        RelActivo.BolRelacion = True
                                    Case ""
                                    Case Else
                                        Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)

                                End Select
                            Case "Activos Fijos"
                                Select Case PGrupoReporte.AGrupoRep(j).Campo
                                    Case "Tercero"
                                        .StrCampoC = " TblTerceros.StrIdTercero "
                                        .StrCampoD = " TblTerceros.StrNombre "
                                        PTercero.BolRelacion = True
                                    Case "Sucursal"
                                        .StrCampoC = " TblSucursales.StrIdSucursal "
                                        .StrCampoD = " TblSucursales.StrDescripcion "
                                        PSucursal.BolRelacion = True
                                    Case "CCosto"
                                        .StrCampoC = " TblCCosto.StrIdCCosto "
                                        .StrCampoD = " TblCCosto.StrDescripcion "
                                        PCCosto.BolRelacion = True
                                    Case "SubCCosto"
                                        .StrCampoC = " TblSubCCosto.StrIdSubCCosto "
                                        .StrCampoD = " TblSubCCosto.StrDescripcion "
                                        PSubCCosto.BolRelacion = True
                                    Case "Activo"
                                        .StrCampoC = "TblConActivos.StrIdActivo"
                                        .StrCampoD = "TblConActivos.StrDescripcion"
                                        .StrCampo1 = "TblConActivos.DatFecha"
                                        If Cl_VariablesGlobales.ModoActual = 1 Then
                                            .StrCampo2 = "TblConActivos.IntVidaUtilNIIF"
                                        Else
                                            .StrCampo2 = "TblConActivos.IntTiempo"

                                        End If

                                    Case "ActivoPpal"
                                        .StrCampoC = "TblConActivosPpal.StrIdActivo"
                                        .StrCampoD = "TblConActivosPpal.StrDescripcion"
                                        .StrCampo1 = "TblConActivosPpal.DatFecha"
                                        If Cl_VariablesGlobales.ModoActual = 1 Then
                                            .StrCampo2 = "TblConActivosPpal.IntVidaUtilNIIF"
                                        Else
                                            .StrCampo2 = "TblConActivosPpal.IntTiempo"

                                        End If

                                        RelActivoPpal.BolRelacion = True
                                    Case "Grupo"
                                        .StrCampoC = " TblGrupoActivos.StrIdGrupoActivo "
                                        .StrCampoD = " TblGrupoActivos.StrDescripcion "
                                        PGrupo.BolRelacion = True





                                    Case ""

                                    Case Else
                                        Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)

                                End Select
                            Case "Diferidos"
                                Select Case PGrupoReporte.AGrupoRep(j).Campo
                                    Case "Tercero"
                                        .StrCampoC = " TblTerceros.StrIdTercero "
                                        .StrCampoD = " TblTerceros.StrNombre "
                                        PTercero.BolRelacion = True
                                    Case "Sucursal"
                                        .StrCampoC = " TblSucursales.StrIdSucursal "
                                        .StrCampoD = " TblSucursales.StrDescripcion "
                                        PSucursal.BolRelacion = True
                                    Case "CCosto"
                                        .StrCampoC = " TblCCosto.StrIdCCosto "
                                        .StrCampoD = " TblCCosto.StrDescripcion "
                                        PCCosto.BolRelacion = True
                                    Case "SubCCosto"
                                        .StrCampoC = " TblSubCCosto.StrIdSubCCosto "
                                        .StrCampoD = " TblSubCCosto.StrDescripcion "
                                        PSubCCosto.BolRelacion = True
                                    Case "Diferido"
                                        .StrCampoC = " TblParDiferidos.StrDocumento "
                                        '.StrCampoD = " TblParDiferidos.StrTercero "
                                    Case ""
                                    Case Else
                                        Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)

                                End Select
                            Case "Consecutivos"
                            Case "Saldos por Edades"
                                Select Case PGrupoReporte.AGrupoRep(j).Campo
                                    Case "Tercero"
                                        .StrCampoC = " TblTerceros.StrIdTercero "
                                        .StrCampoD = " TblTerceros.StrNombre "
                                        PTercero.BolRelacion = True
                                    Case "Referencia"
                                        .StrCampo3 = "QryConSaldos.StrReferencia "
                                        .StrCampo1 = "QryConSaldos.DatFecha "
                                    Case "Cuenta"
                                        .StrCampoC = " TblPlanContable.StrIdCuenta "
                                        .StrCampoD = " TblPlanContable.StrDescripcion "
                                        RelPlanContable.BolRelacion = True
                                End Select
                            Case Else
                        End Select



                    End With
                    PGrupoReporte.ValidaCamposSel(j, Forma.Informe)
                End If

            Next
        Catch ex As Exception

        End Try

    End Sub
    Private Function EvaluarRelaciones() As String
        Dim Strsql As String = ""
        If RelPlanContable.BolRelacion Then
            Strsql += RelPlanContable.StrRelacion
        End If
        If PComprobante.BolRelacion Then
            Strsql += PComprobante.StrRelacion
        End If
        If PComprobanteQ.BolRelacion Then
            Strsql += PComprobanteQ.StrRelacion
        End If
        If PTercero.BolRelacion Then
            Strsql += PTercero.StrRelacion
        End If
        If PTercero2.BolRelacion Then
            Strsql += PTercero2.StrRelacion
        End If
        If PSucursal.BolRelacion Then
            Strsql += PSucursal.StrRelacion
        End If
        If PCCosto.BolRelacion Then
            Strsql += PCCosto.StrRelacion
        End If
        If PSubCCosto.BolRelacion Then
            Strsql += PSubCCosto.StrRelacion
        End If
        If RelActivo.BolRelacion Then
            Strsql += RelActivo.StrRelacion
        End If
        If RelActivoPpal.BolRelacion Then
            Strsql += RelActivoPpal.StrRelacion
        End If
        If PGrupo.BolRelacion Then
            Strsql += PGrupo.StrRelacion
        End If

        Return Strsql

    End Function
    Public Sub CargarComboLista(ByVal Pinforme As String)
        'ReDim Forma.GrupoReporte.AOrden1(1)
        'Forma.GrupoReporte.AOrden1(0) = "Codigo"
        'Forma.GrupoReporte.AOrden1(1) = "Descripcion"
        Select Case Pinforme
            Case "Documentos"
                ReDim Forma.GrupoReporte.ALista(8)
                Forma.GrupoReporte.ALista(0) = "Comprobante"
                Forma.GrupoReporte.ALista(1) = "Documento"
                Forma.GrupoReporte.ALista(2) = "Cuenta"
                Forma.GrupoReporte.ALista(3) = "Detalle"
                Forma.GrupoReporte.ALista(4) = "Sucursal"
                Forma.GrupoReporte.ALista(5) = "CCosto"
                Forma.GrupoReporte.ALista(6) = "SubCCosto"
                Forma.GrupoReporte.ALista(7) = "Tercero"
                Forma.GrupoReporte.ALista(8) = "Tercero2"

            Case "Documentos Año"
                ReDim Forma.GrupoReporte.ALista(2)
                Forma.GrupoReporte.ALista(0) = "Año"
                Forma.GrupoReporte.ALista(1) = "Comprobante"
                Forma.GrupoReporte.ALista(2) = "Documento"
            Case "Activos Fijos"
                ReDim Forma.GrupoReporte.ALista(4)
                Forma.GrupoReporte.ALista(0) = "Sucursal"
                Forma.GrupoReporte.ALista(1) = "Tercero"
                Forma.GrupoReporte.ALista(2) = "Grupo"
                Forma.GrupoReporte.ALista(3) = "Activo"
                Forma.GrupoReporte.ALista(4) = "ActivoPpal"

            Case "Diferidos"
                ReDim Forma.GrupoReporte.ALista(5)
                Forma.GrupoReporte.ALista(0) = "Tercero"
                Forma.GrupoReporte.ALista(1) = "Sucursal"
                Forma.GrupoReporte.ALista(2) = "CCosto"
                Forma.GrupoReporte.ALista(3) = "SubCCosto"
                Forma.GrupoReporte.ALista(5) = "Diferido"
            Case "Consecutivos"
                ReDim Forma.GrupoReporte.ALista(1)
                Forma.GrupoReporte.ALista(0) = "Comprobante"
                Forma.GrupoReporte.ALista(1) = "Documento"
            Case "Hojas Registrados"
                ReDim Forma.GrupoReporte.ALista(0)
            Case "Saldos por Edades"
                ReDim Forma.GrupoReporte.ALista(6)
                Forma.GrupoReporte.ALista(0) = "Referencia"
                Forma.GrupoReporte.ALista(1) = "Tercero"
                Forma.GrupoReporte.ALista(2) = "Cuenta"
            Case Else
                'Cl_FuncionesForms.NoInforme()
        End Select

    End Sub


    Private Sub ImprimirActivos(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double, ByVal Ptipo As Byte)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim Strsql As String
        Forma.GrupoReporte.ValidaGrupos()

        Cl_FuncionesBD.ActualizaActivos(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)

        Dim VCampos(14) As Cl_VariablesGlobales.CamposInf
        Strsql = SqlActivos(Forma.GrupoReporte)

        'VCampos(1).Izquierda = 420
        'VCampos(1).Ancho = 80
        Informe.SetAnchoCampo(VCampos, 1, 80)
        Informe.SetAnchoCampo(VCampos, 2, 240)
        Informe.SetAnchoCampo(VCampos, 3, 50)
        Informe.SetAnchoCampo(VCampos, 4, 30)
        Informe.SetAnchoCampo(VCampos, 5, 100)
        Informe.SetAnchoCampo(VCampos, 6, 100)
        Informe.SetAnchoCampo(VCampos, 7, 100)
        Informe.SetAnchoCampo(VCampos, 8, 100)

        Informe.SetAnchoCampo(VCampos, 11, 100)
        Informe.SetAnchoCampo(VCampos, 12, 100)
        Informe.SetAnchoCampo(VCampos, 13, 100)
        Informe.SetAnchoCampo(VCampos, 14, 100)










        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        If IntExpresado > 1 Then
            PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(Strsql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "FECHA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "V.UT", "VUT", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(5), "VR ACTIVO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "DEPRECIACION", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "DEP PERIODO", "col1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "POR DEPRECIAR", "col2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoActivos(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j




        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "VrActivo", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "VrDepreciacion", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "VrDepPeriodo", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "VrPorDepreciar", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlActivos(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        'Cl_FuncionesBD.ActualizaActivos(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)


        StrCondicion = "Where TblConActivos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrCondicion += "And TblConActivos.StrIdActivo <> '0'" & vbCrLf
        StrCondicion += "And TblConActivos.datfecha > 0" & vbCrLf
        StrCondicion += "And TblConActivos.DatFecha <= '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
        If Cl_VariablesGlobales.ModoActual = 1 Then
            StrCondicion += "And TblConActivos.IntValorNIIF <> 0" & vbCrLf
            
        Else
            StrCondicion += "And TblConActivos.IntValor <> 0" & vbCrLf
            
        End If
        StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf





        'PTercero.BolRelacion = True
        Strsql = "SELECT TblConActivos.intEmpresa" & vbCrLf


        If Cl_VariablesGlobales.ModoActual = 1 Then
            Strsql += ",Sum(TblConActivos.IntValorNIIF) AS VrActivo" & vbCrLf
            Strsql += ",Sum(TblConActivos.IntVrDepreciacionNIIF) AS VrDepreciacion" & vbCrLf
            Strsql += ",Sum(TblConActivos.IntVrPorDepreciarNIIF) AS VrPorDepreciar" & vbCrLf
            Strsql += ",Sum(TblConActivos.IntVrDepPeriodoNIIF) AS VrDepPeriodo" & vbCrLf
        Else
            Strsql += ",Sum(TblConActivos.IntValor) AS VrActivo" & vbCrLf
            Strsql += ",Sum(TblConActivos.IntVrDepreciacion) AS VrDepreciacion" & vbCrLf
            Strsql += ",Sum(TblConActivos.IntVrPorDepreciar) AS VrPorDepreciar" & vbCrLf
            Strsql += ",Sum(TblConActivos.IntVrDepPeriodo) AS VrDepPeriodo" & vbCrLf

        End If




        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

        Strsql = Strsql & " From TblConActivos" & vbCrLf
        'Strsql = Strsql & " INNER JOIN TblConDocumentos ON TblConDetalleDocumentos.IntEmpresa = TblConDocumentos.intEmpresa and TblConDetalleDocumentos.StrComprobante = TblConDocumentos.StrComprobante and TblConDetalleDocumentos.IntDocumento = TblConDocumentos.intDocumento"

        Strsql = Strsql & EvaluarRelaciones()
        Strsql = Strsql & StrCondicion
        Strsql = Strsql & " GROUP BY TblConActivos.IntEmpresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf

        Return Strsql
    End Function
    Private Sub LlenarCamposGrupoActivos(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
        Dim Pnivel As NivelReporte = Nothing
        Dim Detalle As Boolean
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

        If PintNivel = PGruposReporte.VUltimo Then
            Detalle = True
        Else
            Detalle = False
        End If
        StrCampo = Pnivel.CboNivel.Text
        PBorde = Pnivel.CboBorde.EditValue
        PintAlto = Pnivel.TxtAlto.EditValue

        Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Select Case StrCampo
            Case "Activo"
                Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoFecha, False)
                Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End Select

        Informe.LlenarArr(VCampos(5), "VrActivo", "VrActivo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(6), "VrDepreciacion", "VrDepreciacion" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(7), "VrDepPeriodo", "VrDepPeriodo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(8), "VrPorDepreciar", "VrPorDepreciar" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)




        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)






    End Sub



    Private Sub ImprimirDiferidos(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double, ByVal Ptipo As Byte)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim Strsql As String
        Forma.GrupoReporte.ValidaGrupos()


        Dim VCampos(14) As Cl_VariablesGlobales.CamposInf
        Strsql = SqlDiferidos(Forma.GrupoReporte)

        'VCampos(1).Izquierda = 420
        'VCampos(1).Ancho = 80
        Informe.SetAnchoCampo(VCampos, 1, 100)
        Informe.SetAnchoCampo(VCampos, 2, 300)
        Informe.SetAnchoCampo(VCampos, 3, 100)
        Informe.SetAnchoCampo(VCampos, 4, 100)
        Informe.SetAnchoCampo(VCampos, 5, 100)
        Informe.SetAnchoCampo(VCampos, 6, 100)

        Informe.SetAnchoCampo(VCampos, 11, 100)
        Informe.SetAnchoCampo(VCampos, 12, 100)
        Informe.SetAnchoCampo(VCampos, 13, 100)
        Informe.SetAnchoCampo(VCampos, 14, 100)










        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        If IntExpresado > 1 Then
            PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(Strsql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "AMORTIZACION", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "AMORT. MES", "Col1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "SALDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoDiferidos(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j




        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "VrDif", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "Valor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "ValorMes", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "Saldo", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlDiferidos(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        Cl_FuncionesBD.ActualizaDiferidos(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)


        StrCondicion = " Where TblParDiferidos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrCondicion += " And IntModo= " & Cl_VariablesGlobales.ModoActual & vbCrLf
        'StrCondicion = StrCondicion & " And TblParDiferidos.StrDocumento <> '0'"
        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion





        'PTercero.BolRelacion = True
        Strsql = "SELECT TblParDiferidos.intEmpresa" & vbCrLf
        Strsql += ",Sum(TblParDiferidos.IntValor) AS VrDif" & vbCrLf
        Strsql += ",Sum(TblParDiferidos.IntAmortizacion) AS Valor" & vbCrLf
        Strsql += ",Sum(TblParDiferidos.IntAmortizacionMes) AS ValorMes" & vbCrLf
        Strsql += ",Sum(TblParDiferidos.IntSaldo) AS Saldo" & vbCrLf


        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

        Strsql += "From TblParDiferidos" & vbCrLf
        'Strsql = Strsql & " INNER JOIN TblConDocumentos ON TblConDetalleDocumentos.IntEmpresa = TblConDocumentos.intEmpresa and TblConDetalleDocumentos.StrComprobante = TblConDocumentos.StrComprobante and TblConDetalleDocumentos.IntDocumento = TblConDocumentos.intDocumento"

        Strsql = Strsql & EvaluarRelaciones()
        Strsql = Strsql & StrCondicion
        Strsql += "GROUP BY TblParDiferidos.IntEmpresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf

        Return Strsql
    End Function
    Private Sub LlenarCamposGrupoDiferidos(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
        Informe.LlenarArr(VCampos(3), "VrDif", "VrDif" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(4), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(5), "ValorMes", "ValorMes" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(6), "Saldo", "Saldo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)




        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)






    End Sub



    Private Sub ImprimirDocumentos(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double, ByVal Ptipo As Byte)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim Strsql As String
        Forma.GrupoReporte.ValidaGrupos()


        Dim VCampos(14) As Cl_VariablesGlobales.CamposInf
        Strsql = SqlDocumentos(Forma.GrupoReporte, Forma.ChkFiltro1.Checked)

        'VCampos(1).Izquierda = 420
        'VCampos(1).Ancho = 80
        Informe.SetAnchoCampo(VCampos, 1, 100)
        Informe.SetAnchoCampo(VCampos, 2, 300)
        Informe.SetAnchoCampo(VCampos, 3, 100)
        Informe.SetAnchoCampo(VCampos, 4, 100)
        Informe.SetAnchoCampo(VCampos, 5, 100)
        Informe.SetAnchoCampo(VCampos, 6, 100)

        Informe.SetAnchoCampo(VCampos, 11, 100)
        Informe.SetAnchoCampo(VCampos, 12, 100)
        Informe.SetAnchoCampo(VCampos, 13, 80)
        Informe.SetAnchoCampo(VCampos, 14, 220)










        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        If IntExpresado > 1 Then
            PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(Strsql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82

        If PGrupoReporte.MuestraDetalle("Detalle") Then
            Informe.LlenarArr(VCampos(11), "CUENTA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(12), "TERCERO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(13), "DOC.REF", "DOCREF", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(14), "DETALLE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        Else
            Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        End If


        Informe.LlenarArr(VCampos(3), "", "Espacio1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "DEBITOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "CREDITOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "DIFERENCIA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoDocumentos(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j



        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(3), "SaldoAnt", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(4), "Debitos", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(5), "Creditos", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(6), "Diferencia", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlDocumentos(ByVal PGruponivel As GruposReporte, ByVal PDescuadrados As Boolean) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)


        StrCondicion = " Where TblConDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            StrCondicion = StrCondicion & " And TblConDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual
            StrCondicion = StrCondicion & " And TblConDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual
        Else
            StrCondicion = StrCondicion & " And cast(left(TblConDocumentos.datfecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.DateTime.Date & "' AND '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf
        End If

        StrCondicion = StrCondicion & " AND TblConDocumentos.StrComprobante <> '0' "
        'StrCondicion = StrCondicion & " AND TblPlanContable.IntNivel = 9 "
        'StrCondicion = StrCondicion & " And StrIdCuenta >='1' And StrIdCuenta <='9415' "
        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion





        RelPlanContable.BolRelacion = True
        Strsql = "SELECT TblConDetalleDocumentos.intEmpresa " & vbCrLf
        Strsql += ",Sum(TblConDetalleDocumentos.IntSaldoAnt) AS SaldoAnt " & vbCrLf
        Strsql += ",Sum(TblConDetalleDocumentos.IntDebito) AS Debitos " & vbCrLf
        Strsql += ",Sum(TblConDetalleDocumentos.IntCredito) AS Creditos " & vbCrLf
        Strsql += ",Sum(TblConDetalleDocumentos.IntDebito - TblConDetalleDocumentos.IntCredito) AS Diferencia " & vbCrLf


        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        'Strsql += "From TblConDetalleDocumentos" & vbCrLf
        'Strsql += "From QryConDetalleDocumentos as TblConDetalleDocumentos" & vbCrLf
        If Cl_VariablesGlobales.ModoActual = 1 Then
            Strsql += "From QryConDetalleDocumentosNIIF as TblConDetalleDocumentos" & vbCrLf
        Else
            Strsql += "From QryConDetalleDocumentosPCGA as TblConDetalleDocumentos" & vbCrLf
        End If
        Strsql += "INNER JOIN TblConDocumentos ON TblConDetalleDocumentos.IntEmpresa = TblConDocumentos.intEmpresa and TblConDetalleDocumentos.StrComprobante = TblConDocumentos.StrComprobante and TblConDetalleDocumentos.IntDocumento = TblConDocumentos.intDocumento" & vbCrLf

        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        If PDescuadrados Then
            'Strsql = Strsql & " And Sum(TblConDetalleDocumentos.IntDebito) <> Sum(TblConDetalleDocumentos.IntCredito)"
            Strsql += "And cast(TblConDocumentos.IntEmpresa as nvarchar) + '-' + cast(TblConDocumentos.StrComprobante as Nvarchar) + '-' + cast(TblConDocumentos.IntDocumento as Nvarchar) " & vbCrLf
            Strsql += "in (Select cast(TblConDocumentos.IntEmpresa as nvarchar) + '-' + cast(TblConDocumentos.StrComprobante as Nvarchar) + '-' + cast(TblConDocumentos.IntDocumento as Nvarchar)" & vbCrLf
            'Strsql += "From TblConDetalleDocumentos" & vbCrLf
            If Cl_VariablesGlobales.ModoActual = 1 Then
                Strsql += "From QryConDetalleDocumentosNIIF as TblConDetalleDocumentos" & vbCrLf
            Else
                Strsql += "From QryConDetalleDocumentosPCGA as TblConDetalleDocumentos" & vbCrLf
            End If
            Strsql += "INNER JOIN TblConDocumentos ON TblConDetalleDocumentos.IntEmpresa = TblConDocumentos.intEmpresa and TblConDetalleDocumentos.StrComprobante = TblConDocumentos.StrComprobante and TblConDetalleDocumentos.IntDocumento = TblConDocumentos.intDocumento" & vbCrLf
            Strsql += StrCondicion & vbCrLf
            Strsql += "Group by TblConDocumentos.IntEmpresa,TblConDocumentos.StrComprobante,TblConDocumentos.IntDocumento" & vbCrLf
            Strsql += "having(SUM(intdebito) - Sum(intcredito) <> 0))" & vbCrLf
        End If

        Strsql += "GROUP BY TblConDetalleDocumentos.IntEmpresa"
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        Return Strsql
    End Function
    Private Sub LlenarCamposGrupoDocumentos(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
                Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(13), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(14), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", False)
            Case "Documento"
                Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(12), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "yy-MM-dd", False)

            Case Else
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End Select
        'Informe.LlenarArr(VCampos(3), "SaldoAnt", "SaldoAnt" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(4), "Debitos", "Debitos" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(5), "Creditos", "Creditos" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        If StrCampo <> "Detalle" Then
            Informe.LlenarArr(VCampos(6), "Diferencia", "Diferencia" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        End If
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub


    Private Sub ImprimirConsecutivos(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double, ByVal Ptipo As Boolean)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim Strsql As String
        Forma.GrupoReporte.ValidaGrupos()





        Dim VCampos(14) As Cl_VariablesGlobales.CamposInf
        If Ptipo Then
            Strsql = SqlNoConsecutivos(Forma.GrupoReporte, Ptipo)
        Else
            Strsql = SqlConsecutivos(Forma.GrupoReporte, Ptipo)
        End If



        'VCampos(1).Izquierda = 420
        'VCampos(1).Ancho = 80
        Informe.SetAnchoCampo(VCampos, 1, 100)
        Informe.SetAnchoCampo(VCampos, 2, 300)
        Informe.SetAnchoCampo(VCampos, 3, 100)
        Informe.SetAnchoCampo(VCampos, 4, 100)
        Informe.SetAnchoCampo(VCampos, 5, 100)
        Informe.SetAnchoCampo(VCampos, 6, 100)

        Informe.SetAnchoCampo(VCampos, 11, 100)
        Informe.SetAnchoCampo(VCampos, 12, 100)
        Informe.SetAnchoCampo(VCampos, 13, 100)
        Informe.SetAnchoCampo(VCampos, 14, 100)










        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        If IntExpresado > 1 Then
            PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(Strsql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82

        Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




        Informe.LlenarArr(VCampos(3), "CANTIDAD", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "INICIAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "FINAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "NO VALIDOS", "Col1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoConsecutivos(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j




        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "SaldoAnt", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "Debitos", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "Creditos", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "Diferencia", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlConsecutivos(ByVal PGruponivel As GruposReporte, ByVal Ptipo As Boolean) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarCampos(PGruponivel, Ptipo)






        StrCondicion = " Where TblConDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            StrCondicion += "And TblConDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrCondicion += "And TblConDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Else
            StrCondicion += "And cast(left(TblConDocumentos.datfecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.DateTime.Date & "' AND '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf
        End If

        StrCondicion += "AND TblConDocumentos.StrComprobante <> '0'" & vbCrLf
        StrCondicion += Forma.GrupoReporte.GetCondicion



        'PPlanContable.BolRelacion = True
        Strsql = "SELECT TblConDocumentos.intEmpresa" & vbCrLf
        Strsql += ",Max(TblConDocumentos.IntDocumento) - Min(TblConDocumentos.IntDocumento)  + 1 as Cantidad" & vbCrLf
        Strsql += ",Min(TblConDocumentos.IntDocumento) AS Inicial" & vbCrLf
        Strsql += ",Max(TblConDocumentos.IntDocumento) AS Final" & vbCrLf
        Strsql += ",Max(TblConDocumentos.IntDocumento) - Min(TblConDocumentos.IntDocumento) +1  - Count(TblConDocumentos.IntDocumento) AS  Diferencia" & vbCrLf




        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

        Strsql += "From TblConDocumentos" & vbCrLf

        Strsql = Strsql & EvaluarRelaciones()
        Strsql = Strsql & StrCondicion
        Strsql += "GROUP BY TblConDocumentos.IntEmpresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf

        Return Strsql
    End Function
    Public Function SqlNoConsecutivos(ByVal PGruponivel As GruposReporte, ByVal Ptipo As Boolean) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarCampos(PGruponivel, Ptipo)






        StrCondicion = " Where TblConDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            StrCondicion += "And TblConDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrCondicion += "And TblConDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Else
            StrCondicion += "And cast(left(TblConDocumentos.datfecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.DateTime.Date & "' AND '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf
        End If

        StrCondicion += "AND TblConDocumentos.StrComprobante <> '0'" & vbCrLf
        StrCondicion += Forma.GrupoReporte.GetCondicion


        Strsql = " Select TblConDocumentos.intEmpresa" & vbCrLf
        Strsql += ",TblConDocumentos.StrComprobante as Comprobante" & vbCrLf
        Strsql += ",Min(TblConDocumentos.IntDocumento) AS Inicial" & vbCrLf
        Strsql += ",Max(TblConDocumentos.IntDocumento) AS Final" & vbCrLf
        Strsql += "From TblConDocumentos" & vbCrLf


        Strsql += StrCondicion
        Strsql += "GROUP BY TblConDocumentos.IntEmpresa, TblConDocumentos.StrComprobante" & vbCrLf

        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        Dim Inicial, final, n As Long
        Dim Comprobante As String
        Dim sql As String = ""

        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)
        Dim J As Integer
        J = 0
        For J = 0 To Lector.Rows.Count - 1
            Comprobante = Lector.Rows(J)("Comprobante")
            Inicial = Lector.Rows(J)("Inicial")
            final = Lector.Rows(J)("Final")
            For n = Inicial To final
                If sql <> "" Then
                    sql += "UNION "
                End If
                sql += "Select " & Cl_VariablesGlobales.EmpresaActual & " As IntEmpresa, '" & Comprobante & "' AS StrComprobante," & n & " As IntDocumento," & Inicial & " As Inicial," & final & " As Final" & vbCrLf
            Next
        Next J




        Call Cl_FuncionesBD.ActualizaConsulta("QryConsecutivos", sql)

        'PPlanContable1.BolRelacion = True


        Strsql = "SELECT QryConsecutivos.intEmpresa" & vbCrLf
        Strsql += ",Count(QryConsecutivos.IntDocumento) AS Diferencia" & vbCrLf
        Strsql += ",Min(QryConsecutivos.inicial) AS Inicial" & vbCrLf
        Strsql += ",Max(QryConsecutivos.Final) AS Final" & vbCrLf
        Strsql += ",Max(QryConsecutivos.Final) - Min(QryConsecutivos.inicial) AS Cantidad" & vbCrLf




        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

        Strsql += "From QryConsecutivos" & vbCrLf

        Strsql += EvaluarRelaciones()
        Strsql += "Where cast(QryConsecutivos.IntEmpresa as varchar) + cast(QryConsecutivos.StrComprobante as varchar) + cast(QryConsecutivos.IntDocumento as varchar)" & vbCrLf
        Strsql += "not in (Select cast(TblConDocumentos.IntEmpresa as varchar) + cast(TblConDocumentos.StrComprobante as varchar) + cast(TblConDocumentos.IntDocumento as varchar)" & vbCrLf
        Strsql += "From TblConDocumentos" & vbCrLf
        Strsql += StrCondicion
        Strsql += ")" & vbCrLf



        Strsql += "GROUP BY QryConsecutivos.IntEmpresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf

        Return Strsql
    End Function
    Private Sub LlenarCamposGrupoConsecutivos(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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

        Select Case StrCampo
            Case "Comprobante"
                Informe.LlenarArr(VCampos(3), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 2, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), "inicial", "inicial" & PintNivel, PintArr, PintAlto, 1, 1, 1, 4, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(5), "final", "final" & PintNivel, PintArr, PintAlto, 1, 1, 1, 3, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(6), "Diferencia", "Diferencia" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        End Select


        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)






    End Sub
    Private Sub EvaluarCampos(ByRef PGrupoReporte As GruposReporte, ByVal Ptipo As Boolean)
        Dim j As Integer
        Try
            For j = 1 To PGrupoReporte.VItems
                PGrupoReporte.LimpiarCampos(j)
                If PGrupoReporte.AGrupoRep(j).Campo <> "" Then


                    With PGrupoReporte.ACampos(j)
                        Select Case PGrupoReporte.AGrupoRep(j).Campo
                            Case "Comprobante"
                                .StrCampoC = " TblComprobantes.StrIdComprobante "
                                .StrCampoD = " TblComprobantes.StrDescripcion "
                                If Ptipo Then
                                    PComprobanteQ.BolRelacion = True
                                Else
                                    PComprobante.BolRelacion = True
                                End If


                            Case "Documento"
                                If Ptipo Then
                                    .StrCampoC = " QryConsecutivos.IntDocumento "

                                Else
                                    .StrCampoC = " TblConDocumentos.IntDocumento "
                                    .StrCampo1 = " TblConDocumentos.DatFecha "
                                End If
                            Case Else
                                Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)

                        End Select

                    End With
                    PGrupoReporte.ValidaCamposSel(j, Forma.Informe)
                End If

            Next
        Catch ex As Exception

        End Try

    End Sub

    Private Sub ImprimirRegistrados(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String = ""
        Dim Informe As New Cl_Informes(Forma)
        Dim Strsql As String = ""
        Dim Strsql1 As String = ""
        Forma.GrupoReporte.ValidaGrupos()
        Dim Inicial, Final As Integer
        Inicial = Forma.TxtDesde.Text
        Final = Forma.TxtHasta.Text
        Dim j As Integer
        Dim VCampos(14) As Cl_VariablesGlobales.CamposInf

        VCampos(1).Izquierda = 0
        VCampos(1).Ancho = 700
        VCampos(2).Izquierda = 0
        VCampos(2).Ancho = 700
        VCampos(3).Izquierda = Forma.TxtTIzq.Text
        VCampos(3).Ancho = 100
        VCampos(4).Izquierda = Forma.TxtPIzq.Text
        If Forma.TxtPag.Text = "Pág." Then
            VCampos(4).Ancho = 50
            Informe.SetAnchoCampo(VCampos, 5, 50)
        Else
            VCampos(4).Ancho = 70
            Informe.SetAnchoCampo(VCampos, 5, 30)
        End If




        'Informe.SetAnchoCampo(VCampos, 1, Forma.TxtTIzq.Text)
        'Informe.SetAnchoCampo(VCampos, 2, 100)
        'Informe.SetAnchoCampo(VCampos, 3, 50)
        'Informe.SetAnchoCampo(VCampos, 4, 50)

        Strsql = "select top 100 * from tblcondetalledocumentos"



        For j = Inicial To Final
            If Strsql1 <> "" Then
                Strsql1 = Strsql1 & " Union "
            End If
            Strsql1 = Strsql1 & " Select  " & j & " as Numero"


        Next

        Strsql = "Select Numero From (" & Strsql1
        Strsql = Strsql & ") as Num"











        PstrInforme = Forma.Informe.Titulo.Text

        PGrupoReporte.VUltimo = 1
        'PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        'If IntExpresado > 1 Then
        '    PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        'End If
        'PstrInforme = UCase(PstrInforme)
        'PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(Strsql, PstrInforme)


        'Array.Resize(Informe.ACampos, 0)
        'PintAlto = 15
        'PintArr = 82

        'Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




        'Informe.LlenarArr(VCampos(3), "CANTIDAD", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(4), "INICIAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(5), "FINAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(6), "NO VALIDOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        'Informe.CrearDetalle("Detalle", "", 1, 5, False, False, False, Informe.ACampos, False)
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoRegistrados(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j


        'Dim i As Integer
        'If PGrupoReporte.VUltimo > 0 Then
        '    LlenarCamposGrupoRegistrados(Informe, PGrupoReporte, PGrupoReporte.VUltimo, PintArr, PintAlto, PFuente, PTamano, VCampos)
        'End If
        'For j = 1 To PGrupoReporte.VUltimo - 1
        '    i = PGrupoReporte.VUltimo - j
        '    LlenarCamposGrupoRegistrados(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        'Next j





        Informe.MostrarInformeScript()
    End Sub
    Private Sub LlenarCamposGrupoRegistrados(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
        Dim Pnivel As NivelReporte = Nothing
        Dim StrCampo As String = ""
        Dim StrCodigo As String = ""
        Dim StrDescripcion As String = ""
        Dim Empresa As String

        Dim pBolNegrilla As Boolean
        Dim PBorde As Integer = 0
        Dim Campo(9) As String
        Try


            Array.Resize(Informe.ACampos, 0)
            PintAlto = 15
            PintArr = 0
            Forma.GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo)

            If Len(Pnivel.CboNivel.Text) = 0 Then
                'Exit Sub
            End If


            StrCampo = Pnivel.CboNivel.Text
            PBorde = Pnivel.CboBorde.EditValue
            PintAlto = Pnivel.TxtAlto.EditValue
            Empresa = Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa")


            Empresa += "     NIT. "
            Try
                Empresa += Format(CInt(Cl_FuncionesBD.GetEmpresaCampoString("StrNit")), "#,###")
            Catch ex As Exception
                Empresa += Cl_FuncionesBD.GetEmpresaCampoString("StrNit")
            End Try

            Empresa += "-" & Cl_FuncionesBD.GetEmpresaCampoString("StrDv")

            PintArr = 0
            If Forma.ChkFiltro1.Checked Then
                Informe.LlenarArr(VCampos(1), Empresa, "Emp" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                PintArr = 15
                Informe.LlenarArr(VCampos(2), Forma.Informe.Titulo.Text, "Emp1" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            End If

            PintArr = Me.Forma.TxtTSup.Text
            Informe.LlenarArr(VCampos(3), Forma.TxtTexto.Text, "Texto" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            PintArr = Me.Forma.TxtPSup.Text
            Informe.LlenarArr(VCampos(4), Forma.TxtPag.Text, "Pag" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(5), "Numero", "Numero" & PintNivel, PintArr, PintAlto, 1, 1, 0, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "#,###", False)



            'Informe.CrearDetalle("Detalle", "", 0, 5, Pnivel.PbolImprime1, Pnivel.ChkSp.Checked, Informe.ACampos, True, 1)
            Informe.CrearDetalle("Detalle", "", 0, 5, True, Pnivel.ChkSp.Checked, True, 1)


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)

        End Try
    End Sub
    ''' <summary>
    ''' Imprime el informe de Cartera por Edades
    ''' </summary>
    ''' <param name="PGrupoReporte"></param>
    ''' <param name="PFuente"></param>
    ''' <param name="PTamano"></param>
    ''' <remarks></remarks>
    Private Sub ImprimirSaldoporEdades(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(10) As Cl_VariablesGlobales.CamposInf
        StrSql = SqlSaldoporEdades(PGrupoReporte)

        Informe.SetAnchoCampo(VCampos, 1, 120)
        Informe.SetAnchoCampo(VCampos, 2, 140)
        Informe.SetAnchoCampo(VCampos, 3, 50)
        Informe.SetAnchoCampo(VCampos, 4, 120)
        Informe.SetAnchoCampo(VCampos, 5, 120)
        Informe.SetAnchoCampo(VCampos, 6, 130)
        Informe.SetAnchoCampo(VCampos, 7, 130)
        Informe.Horizontal(False)

        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        If IntExpresado > 1 Then
            PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        End If
        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 2
                PstrCaracteristicas += "  Fecha de Corte " & Forma.Intervalo.FechaI.EditValue
            Case 1
                PstrCaracteristicas += "  Vencimientos entre " & Forma.Intervalo.FechaI.EditValue & " y " & Forma.Intervalo.FechaF.EditValue
        End Select
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        Dim Col1 As String = "1 a 180"
        Dim Col2 As String = "181 a 360"
        Dim Col3 As String = "> 360"

        Informe.LlenarArr(VCampos(1), "DOC REFERENCIA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "EDAD", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), Col1, "Col1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), Col2, "Col2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), Col3, "Col3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "SALDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoSaldoXEdades(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j

        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15

        Col1 = "1-180"
        Col2 = "181-360"
        Col3 = "+360"

        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), Col1, "Col1", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), Col2, "Col2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), Col3, "Col3", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "Saldo", "Saldo", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    ''' <summary>
    ''' Realiza el Query de Consulta
    ''' </summary>
    ''' <param name="PGruponivel"></param>
    ''' <returns>retorna el Query para su ejecución</returns>
    ''' <remarks></remarks>
    Public Function SqlSaldoporEdades(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String = ""
        Dim StrCondicion As String = ""
        Dim StrCondicionFrom As String = ""

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)

        If Cl_VariablesGlobales.ModoActual = 1 Then
            StrCondicionFrom += "From QryConSaldosNIIF as QryConSaldos" & vbCrLf
        Else
            StrCondicionFrom += "From QryConSaldosPCGA as QryConSaldos" & vbCrLf
        End If

        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 0
                StrCondicion += "Where QryConSaldos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrCondicion += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                StrCondicion += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                'StrCondicion += "And IntSaldo >0 " & vbCrLf
            Case 1
                StrCondicion += "Where QryConSaldos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrCondicion += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                StrCondicion += "And cast(left(datfecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.DateTime.Date & "' AND '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf
                StrCondicion += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                'StrCondicion += "And IntSaldo >0 " & vbCrLf
            Case 2
                StrCondicion += "Where QryConSaldos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrCondicion += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                StrCondicion += "And DatFecha <= '" & Forma.Intervalo.FechaI.DateTime.Date & "'" & vbCrLf
                StrCondicion += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                'StrCondicion += "And IntSaldo >0 " & vbCrLf
        End Select

        StrCondicion += Forma.GrupoReporte.GetCondicion() & vbCrLf

        Strsql += "Select DATEDIFF(DD,DatFecha,'" & Forma.Intervalo.FechaI.DateTime.Date & "') as edad" & vbCrLf
        Strsql += ",case when DATEDIFF(DD,DatFecha,'" & Forma.Intervalo.FechaI.DateTime.Date & "')>= 0 and DATEDIFF(DD,DatFecha,'" & Forma.Intervalo.FechaI.DateTime.Date & "')<=180 then IntSaldo else 0 end as '1-180'" & vbCrLf
        Strsql += ",case when DATEDIFF(DD,DatFecha,'" & Forma.Intervalo.FechaI.DateTime.Date & "')>= 181 and DATEDIFF(DD,DatFecha,'" & Forma.Intervalo.FechaI.DateTime.Date & "')<=360 then IntSaldo else 0 end as '181-360'" & vbCrLf
        Strsql += ",case when DATEDIFF(DD,DatFecha,'" & Forma.Intervalo.FechaI.DateTime.Date & "')>= 361 then IntSaldo else 0 end as '+360'" & vbCrLf
        Strsql += ",QryConSaldos.IntSaldo as Saldo" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += StrCondicionFrom & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += "GROUP BY QryConSaldos.IntSaldo"
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        Strsql += "ORDER BY StrReferencia" & vbCrLf

        Return Strsql
    End Function
    Private Sub LlenarCamposGrupoSaldoXEdades(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
        Dim Pnivel As NivelReporte = Nothing
        Dim StrCampo As String = ""
        Dim StrCodigo As String = ""
        Dim StrDescripcion As String = ""
        Dim pBolNegrilla As Boolean = False
        Dim PBorde As Integer = 0
        Dim Campo1(9) As String

        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 0
        Forma.GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo1)


        If Len(Pnivel.CboNivel.Text) = 0 Then
            Exit Sub
        End If

        StrCampo = Pnivel.CboNivel.Text
        PBorde = Pnivel.CboBorde.EditValue
        PintAlto = Pnivel.TxtAlto.EditValue

        Dim Col4, Col5, Col6 As String
        Col4 = "1-180"
        Col5 = "181-360"
        Col6 = "+360"

        Select Case StrCampo
            Case "Referencia"
                Informe.LlenarArr(VCampos(1), Campo1(3), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), Campo1(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), "Edad", "Edad" & PintNivel, PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Case Else
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        End Select

        Informe.LlenarArr(VCampos(4), Col4, "Col4" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(5), Col5, "Col5" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(6), Col6, "Col6" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(7), "Saldo", "Saldo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub

End Class
