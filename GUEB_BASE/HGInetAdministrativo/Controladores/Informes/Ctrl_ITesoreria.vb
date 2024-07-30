Imports FworkHgi
Imports System.IO
Public Class Ctrl_ITesoreria

    Private Forma As FrmITesoreria

    Dim StrCondicion As String = ""
    Dim IntExpresado As Long = 1
    Public Structure Relaciones
        Dim StrRelacion As String
        Dim BolRelacion As Boolean
    End Structure
    Dim PTercero As Relaciones
    Dim PTerceroDet As Relaciones
    Dim PConcepto As Relaciones
    Dim PSucursal As Relaciones
    Dim PTransaccion As Relaciones
    Dim PTrPago As Relaciones
    Dim RelVendedor As Relaciones
    Dim RelUsuario As Relaciones
    Dim PGrupo As Relaciones
    Dim PTipo As Relaciones
    Dim PDocumento As Relaciones
    Dim PDocPago As Relaciones
    Dim PDetPago As Relaciones
    Dim PConPago As Relaciones
    Dim PDocRef As Relaciones

    Dim PCiudad As Relaciones
    Dim PBanco1 As Relaciones
    Dim PFPago As Relaciones


    Dim PintAlto As Integer
    Dim PintArr As Integer
    'Dim PBolNegrilla As Integer = True
    'Dim PbolGrupo1 As Boolean
    'Dim PbolGrupo2 As Boolean
    'Dim PbolGrupo3 As Boolean
    'Dim PbolDetalle As Boolean


    Sub New(ByVal _forma As FrmITesoreria)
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
                Case "Bancos"
                    ImprimirBanco(Forma.GrupoReporte, Fuente, Tamano)
                Case "Pagos"
                    ImprimirPagos(Forma.GrupoReporte, Fuente, Tamano)
                Case "Pagos Banco"
                    ImprimirPagosBanco(Forma.GrupoReporte, Fuente, Tamano)


                Case Else



            End Select






        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Public Sub CargarComboLista(ByVal Pinforme As String)
        Select Case Pinforme

            Case "Bancos"
                ReDim Forma.GrupoReporte.ALista(1)
                Forma.GrupoReporte.ALista(0) = "Banco"
                Forma.GrupoReporte.ALista(1) = "Detalle"
            Case "Pagos"
                ReDim Forma.GrupoReporte.ALista(11)
                Forma.GrupoReporte.ALista(0) = "Transaccion"
                Forma.GrupoReporte.ALista(1) = "Documento"
                Forma.GrupoReporte.ALista(2) = "TrPago"
                Forma.GrupoReporte.ALista(3) = "Pago"
                Forma.GrupoReporte.ALista(4) = "Tercero"
                Forma.GrupoReporte.ALista(5) = "TerceroDet"
                Forma.GrupoReporte.ALista(6) = "Vendedor"
                Forma.GrupoReporte.ALista(7) = "Grupo"
                Forma.GrupoReporte.ALista(8) = "Sucursal"
                Forma.GrupoReporte.ALista(9) = "Tipo"
                Forma.GrupoReporte.ALista(10) = "Cuota"
                Forma.GrupoReporte.ALista(11) = "Concepto"
            Case "Pagos Banco"
                ReDim Forma.GrupoReporte.ALista(10)
                Forma.GrupoReporte.ALista(0) = "Banco"
                Forma.GrupoReporte.ALista(1) = "FPago"
                Forma.GrupoReporte.ALista(2) = "TrPago"
                Forma.GrupoReporte.ALista(3) = "Pago"
                Forma.GrupoReporte.ALista(4) = "Tercero"
                Forma.GrupoReporte.ALista(5) = "Sucursal"
                Forma.GrupoReporte.ALista(6) = "Vendedor"
                Forma.GrupoReporte.ALista(7) = "Fecha"
                Forma.GrupoReporte.ALista(8) = "Documento"
                Forma.GrupoReporte.ALista(9) = "Usuario"
                Forma.GrupoReporte.ALista(10) = "Caja"



            Case Else
                Cl_FuncionesForms.NoInforme()
                ReDim Forma.GrupoReporte.ALista(0)

        End Select
    End Sub
    Private Sub SetRelaciones()
        PTercero.StrRelacion = "  INNER JOIN TblTerceros ON TblDocPagos.StrTercero = TblTerceros.StrIdTercero " & vbCrLf
        PCiudad.StrRelacion = " INNER JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad " & vbCrLf
        RelUsuario.StrRelacion = "LEFT JOIN TblUsuarios ON TblDocPagos.StrUsuarioGra = TblUsuarios.StrIdUsuario" & vbCrLf
        Select Case Forma.Informe.CboInforme.Text
            Case "Pagos"
                PSucursal.StrRelacion = " INNER JOIN TblSucursales ON  TblDocumentos.IntEmpresa = TblSucursales.IntEmpresa And TblDocumentos.StrSucursal = TblSucursales.StrIdSucursal " & vbCrLf
                RelVendedor.StrRelacion = " INNER JOIN TblVendedores ON TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor " & vbCrLf
                PTerceroDet.StrRelacion = "  INNER JOIN TblTerceros ON TblDetallePagos.StrTercero = TblTerceros.StrIdTercero " & vbCrLf
                PDocumento.StrRelacion = " lEFT JOIN TblDocumentos ON (TblDetallePagos.IntEmpresa = TblDocumentos.IntEmpresa and TblDetallePagos.IntTransaccion = TblDocumentos.IntTransaccion and  TblDetallePagos.IntDocumento = TblDocumentos.IntDocumento)" & vbCrLf
                PConcepto.StrRelacion = "  INNER JOIN TblConceptosPago as TblConceptosPago_1 ON TblDetallePagos.StrConcepto = TblConceptosPago_1.StrIdConceptoPago " & vbCrLf
                PTransaccion.StrRelacion = " LEFT JOIN TblTransacciones ON TblDetallePagos.IntEmpresa = TblTransacciones.IntEmpresa and TblDetallePagos.IntTransaccion = TblTransacciones.IntIdTransaccion " & vbCrLf
                PTrPago.StrRelacion = " LEFT JOIN TblTransacciones AS TblTransacciones_P ON TblDocPagos.IntEmpresa = TblTransacciones_P.IntEmpresa and TblDocPagos.IntTipoRecibo = TblTransacciones_P.IntIdTransaccion " & vbCrLf
                PGrupo.StrRelacion = " Left JOIN TblGrupos ON TblDetallePagos.StrGrupo = TblGrupos.StrIdGrupo "
                PTipo.StrRelacion = " Left JOIN TblTipos ON DetallePagos.IntCuota = TblTipos.StrIdTipo "
            Case "Pagos Banco"
                PSucursal.StrRelacion = " INNER JOIN TblSucursales ON   TblTerceros.StrSucursal = TblSucursales.StrIdSucursal " & vbCrLf
                RelVendedor.StrRelacion = " INNER JOIN TblVendedores ON TblTerceros.StrVendedor = TblVendedores.StrIdVendedor " & vbCrLf
                PBanco1.StrRelacion = " INNER JOIN TblBancos ON TblForPagos.StrBanco = TblBancos.StrIdBanco " & vbCrLf
                PFPago.StrRelacion = " INNER JOIN TblFormasdepago ON TblForPagos.IntForPago = TblFormasdepago.intIdFormaPago " & vbCrLf
                PTrPago.StrRelacion = " LEFT JOIN TblTransacciones AS TblTransacciones_P ON TblDocPagos.IntEmpresa = TblTransacciones_P.IntEmpresa and TblDocPagos.IntTipoRecibo = TblTransacciones_P.IntIdTransaccion " & vbCrLf

            Case Else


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
    Private Sub EvaluarCampos(ByRef PGrupoReporte As GruposReporte)
        Dim j As Integer
        For j = 1 To PGrupoReporte.VItems
            PGrupoReporte.LimpiarCampos(j)
            If PGrupoReporte.AGrupoRep(j).Campo <> "" Then


                With PGrupoReporte.ACampos(j)
                    Select Case Forma.Informe.CboInforme.Text
                        Case "Pagos"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Transaccion"
                                    .StrCampoC = " TblTransacciones.IntIdTransaccion "
                                    .StrCampoD = " TblTransacciones.StrDescripcion "
                                    PDocumento.BolRelacion = True
                                    PTransaccion.BolRelacion = True
                                Case "Documento"
                                    .StrCampoC = " TblDocumentos.IntTransaccion "
                                    .StrCampoD = " TblDocumentos.IntDocumento "
                                    .StrCampo1 = " TblDocumentos.DatFecha "
                                    .StrCampo2 = " TblDocumentos.DatVencimiento"
                                    PDocumento.BolRelacion = True
                                Case "TrPago"
                                    .StrCampoC = " TblTransacciones_P.IntIdTransaccion "
                                    .StrCampoD = " TblTransacciones_P.StrDescripcion "
                                    'PDocumento.BolRelacion = True
                                    PTrPago.BolRelacion = True
                                Case "Pago"
                                    .StrCampoC = " TblDetallePagos.IntTipoRecibo "
                                    .StrCampoD = " TblDetallePagos.IntRecibo "
                                    .StrCampoC = " TblDocPagos.IntTipoRecibo "
                                    .StrCampoD = " TblDocPagos.IntRecibo "
                                    .StrCampo1 = " TblDocPagos.DatFecha "
                                    .StrCampo2 = " TblDocPagos.DatFechaPago"
                                Case "Sucursal"
                                    .StrCampoC = " TblSucursales.StrIdSucursal "
                                    .StrCampoD = " TblSucursales.StrDescripcion "
                                    PSucursal.BolRelacion = True
                                Case "Tercero"
                                    .StrCampoC = " TblTerceros.StrIdTercero "
                                    .StrCampoD = " TblTerceros.StrNombre "
                                    PTercero.BolRelacion = True
                                Case "TerceroDet"
                                    .StrCampoC = " TblTercerosDet.StrIdTercero "
                                    .StrCampoD = " TblTercerosDet.StrNombre "
                                    PTerceroDet.BolRelacion = True


                                Case "Vendedor"
                                    .StrCampoC = " TblVendedores.StrIdVendedor "
                                    .StrCampoD = " TblVendedores.StrNombre "
                                    RelVendedor.BolRelacion = True
                                Case "Grupo"
                                    .StrCampoC = " TblGrupos.StrIdGrupo "
                                    .StrCampoD = " TblGrupos.StrDescripcion "
                                    PGrupo.BolRelacion = True



                                Case "Tipo", "Cuota"
                                    .StrCampoC = " TblDetallePagos.StrGrupo "
                                    .StrCampoD = " TblDetallePagos.IntCuota "
                                Case "Concepto"
                                    .StrCampoC = " TblConceptosPago_1.StrIdConceptoPago "
                                    .StrCampoD = " TblConceptosPago_1.StrDescripcion "
                                    PConcepto.BolRelacion = True
                                Case "Usuario"
                                    .StrCampoC = "TblUsuarios.StrIdUsuario "
                                    .StrCampoD = "TblUsuarios.StrNombre "
                                    RelUsuario.BolRelacion = True
                                Case Else
                                    PGrupoReporte.AGrupoRep(j).Campo = PGrupoReporte.AGrupoRep(j).Campo


                            End Select
                        Case "Pagos Banco"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "TrPago"
                                    .StrCampoC = " TblTransacciones_P.IntIdTransaccion "
                                    .StrCampoD = " TblTransacciones_P.StrDescripcion "
                                    PTrPago.BolRelacion = True
                                Case "Pago"
                                    .StrCampoC = " TblDocPagos.IntTipoRecibo "
                                    .StrCampoD = " TblDocPagos.IntRecibo "
                                    .StrCampo1 = " TblDocPagos.DatFecha "
                                    .StrCampo2 = " TblDocPagos.DatFechaPago"
                                    .StrCampo3 = " TblForPagos.StrDocumento "
                                    .StrCampo4 = " TblTerceros.StrIdTercero "
                                    .StrCampo5 = " TblTerceros.StrNombre "
                                    PTercero.BolRelacion = True
                                Case "Sucursal"
                                    .StrCampoC = " TblSucursales.StrIdSucursal "
                                    .StrCampoD = " TblSucursales.StrDescripcion "
                                    PSucursal.BolRelacion = True
                                Case "Tercero"
                                    .StrCampoC = " TblTerceros.StrIdTercero "
                                    .StrCampoD = " TblTerceros.StrNombre "
                                    PTercero.BolRelacion = True


                                Case "Vendedor"
                                    .StrCampoC = " TblVendedores.StrIdVendedor "
                                    .StrCampoD = " TblVendedores.StrNombre "
                                    RelVendedor.BolRelacion = True
                                Case "Banco"
                                    .StrCampoC = " TblBancos.StrIdBanco "
                                    .StrCampoD = " TblBancos.StrDescripcion "
                                    PBanco1.BolRelacion = True



                                Case "FPago"
                                    .StrCampoC = " TblFormasdepago.IntIdFormaPago "
                                    .StrCampoD = " TblFormasdepago.StrDescripcion "
                                    PFPago.BolRelacion = True

                                Case "Documento"
                                    .StrCampoC = " TblForPagos.IntTipoRecibo "
                                    .StrCampoD = " TblForPagos.StrDocumento "
                                Case "Fecha"
                                    .StrCampoC = " TblDocPagos.IntTipoRecibo "
                                    .StrCampoD = " TblDocPagos.DatFecha "
                                    '.StrCampo1 = " TblForPagos.StrDocumento "
                                Case "Usuario"
                                    .StrCampoC = "TblUsuarios.StrIdUsuario "
                                    .StrCampoD = "TblUsuarios.StrNombre "
                                    RelUsuario.BolRelacion = True
                                Case "Caja"
                                    .StrCampoC = " TblDocPagos.IntCaja "
                                    .StrCampoD = " TblDocPagos.IntCaja "
                                Case ""

                                Case Else
                                    PGrupoReporte.AGrupoRep(j).Campo = PGrupoReporte.AGrupoRep(j).Campo


                            End Select
                        Case Else
                    End Select
                End With
                PGrupoReporte.ValidaCamposSel(j, Forma.Informe)
            End If
        Next
    End Sub
    Private Sub QuitaRelaciones()
        PTransaccion.BolRelacion = False
        PTrPago.BolRelacion = False
        PTercero.BolRelacion = False
        PTerceroDet.BolRelacion = False
        PDocumento.BolRelacion = False
        PDocPago.BolRelacion = False
        PDetPago.BolRelacion = False
        PConPago.BolRelacion = False
        PConcepto.BolRelacion = False
        PSucursal.BolRelacion = False
        RelVendedor.BolRelacion = False
        RelUsuario.BolRelacion = False
        PBanco1.BolRelacion = False
        PFPago.BolRelacion = False
        PGrupo.BolRelacion = False
        PTipo.BolRelacion = False
        PDocRef.BolRelacion = False
        PCiudad.BolRelacion = False


    End Sub
    Private Function EvaluarRelaciones() As String
        Dim Strsql As String = ""
        If PTransaccion.BolRelacion Then
            Strsql = Strsql & PTransaccion.StrRelacion
        End If
        If PTrPago.BolRelacion Then
            Strsql = Strsql & PTrPago.StrRelacion
        End If
        If PTercero.BolRelacion Then
            Strsql = Strsql & PTercero.StrRelacion
        End If
        If PTerceroDet.BolRelacion Then
            Strsql = Strsql & PTerceroDet.StrRelacion
        End If
        If PDocumento.BolRelacion Then
            Strsql = Strsql & PDocumento.StrRelacion
        End If
        If PConcepto.BolRelacion Then
            Strsql = Strsql & PConcepto.StrRelacion
        End If
        If PSucursal.BolRelacion Then
            Strsql = Strsql & PSucursal.StrRelacion
        End If
        If RelVendedor.BolRelacion Then
            Strsql = Strsql & RelVendedor.StrRelacion
        End If
        If RelUsuario.BolRelacion Then
            Strsql = Strsql & RelUsuario.StrRelacion
        End If
        If PBanco1.BolRelacion Then
            Strsql = Strsql & PBanco1.StrRelacion
        End If
        If PFPago.BolRelacion Then
            Strsql = Strsql & PFPago.StrRelacion
        End If
        If PGrupo.BolRelacion Then
            Strsql = Strsql & PGrupo.StrRelacion
        End If
        If PTipo.BolRelacion Then
            Strsql = Strsql & PTipo.StrRelacion
        End If
        If PDocRef.BolRelacion Then
            Strsql = Strsql & PDocRef.StrRelacion
        End If

        If PCiudad.BolRelacion Then
            Strsql = Strsql & PCiudad.StrRelacion
        End If

        If PDetPago.BolRelacion Then
            Strsql = Strsql & PDetPago.StrRelacion
        End If
        If PConPago.BolRelacion Then
            Strsql = Strsql & PConPago.StrRelacion
        End If
        If PDocPago.BolRelacion Then
            Strsql = Strsql & PDocPago.StrRelacion
        End If

        Return Strsql

    End Function



    Private Sub ImprimirPagos(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(22) As Cl_VariablesGlobales.CamposInf

        Forma.GrupoReporte.ValidaGrupos()
        Informe.SetAnchoCampo(VCampos, 1, 20)
        Informe.SetAnchoCampo(VCampos, 2, 50)
        Informe.SetAnchoCampo(VCampos, 3, 70)
        Informe.SetAnchoCampo(VCampos, 4, 70)
        Informe.SetAnchoCampo(VCampos, 5, 100)
        Informe.SetAnchoCampo(VCampos, 6, 70)
        Informe.SetAnchoCampo(VCampos, 7, 70)
        Informe.SetAnchoCampo(VCampos, 8, 70)
        Informe.SetAnchoCampo(VCampos, 9, 70)
        Informe.SetAnchoCampo(VCampos, 10, 70)
        Informe.SetAnchoCampo(VCampos, 11, 70)
        Informe.SetAnchoCampo(VCampos, 12, 70)
        Informe.SetAnchoCampo(VCampos, 21, 70)
        Informe.SetAnchoCampo(VCampos, 22, 250)


        StrSql = SqlPagos(Forma.GrupoReporte)







        PstrInforme = Forma.Informe.Titulo.Text & "   " & Forma.RgrTipoCartera.EditValue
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
        'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento" Or PGruponivel.Nivel4.CboNivel.Text = "Tipo") Then
        If PGrupoReporte.MuestraDetalle("Documento") Or PGrupoReporte.MuestraDetalle("Tipo") Then
            Informe.LlenarArr(VCampos(1), "TR", "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), "DOC", "DOC", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(3), "FECHA", "FECHA1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "VENCE", "VENCE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(5), "", "Espacion1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Else
            Informe.LlenarArr(VCampos(21), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(22), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If
        Informe.LlenarArr(VCampos(6), "Pago", "Pago", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "ReteIva", "ReteIva", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "ReteFte", "ReteFte", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "Nota", "Nota", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), "Descuento", "Descuento", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(11), "Otro", "Otro", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(12), "Valor", "Valor", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoPagos(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j


        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(22), "TOTALES", "TTOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "Pago", "TPago", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "ReteIva", "TReteIva", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "ReteFte", "TReteFte", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "Nota", "TNota", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), "Descuento", "TDescuento", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(11), "Otro", "TOtro", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(12), "Total", "TTotal", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlPagos(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)

        StrCondicion = "Where TblDocPagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        'StrCondicion = StrCondicion & Cl_FuncionesBD.GetCondRadioG(Forma.HgiReadioGrupo1, "TblDetallePagos.IntTransaccion")
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            StrCondicion += "And TblDocPagos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrCondicion += " And TblDocPagos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Else
            StrCondicion += "And TblDocPagos.DatFecha >= '" & Forma.Intervalo.FechaI.Text & "'" & vbCrLf
            StrCondicion += "And TblDocPagos.DatFecha <= '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
        End If
        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion
        
        Strsql = "SELECT  TblDocPagos.IntEmpresa"

        'Strsql = Strsql & ",(TblDetallePagos.IntPago) / " & IntExpresado & " as Total"

        'Strsql = Strsql & ",(CASE TblConceptosPago.IntTipoConcepto When 1 THEN (TblDetallePagos.IntPago) / " & IntExpresado & "  ELSE 0 END) AS 'Pago'"
        'Strsql = Strsql & ",(CASE TblConceptosPago.IntTipoConcepto When 2 THEN (TblDetallePagos.IntPago) / " & IntExpresado & "  ELSE 0 END) AS 'ReteIva'"
        'Strsql = Strsql & ",(CASE TblConceptosPago.IntTipoConcepto When 3 THEN (TblDetallePagos.IntPago) / " & IntExpresado & "  ELSE 0 END) AS 'ReteFte'"
        'Strsql = Strsql & ",(CASE TblConceptosPago.IntTipoConcepto When 4 THEN (TblDetallePagos.IntPago) / " & IntExpresado & "  ELSE 0 END) AS 'Nota'"
        'Strsql = Strsql & ",(CASE TblConceptosPago.IntTipoConcepto When 5 THEN (TblDetallePagos.IntPago) / " & IntExpresado & "  ELSE 0 END) AS 'Descuento'"
        'Strsql = Strsql & ",(CASE TblConceptosPago.IntTipoConcepto When 6 THEN (TblDetallePagos.IntPago) / " & IntExpresado & "  ELSE 0 END) AS 'Otro'"


        Strsql = Strsql & ",Sum((CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago  END)) / " & IntExpresado & " as Total"
        Strsql = Strsql & ",Sum(CASE TblConceptosPago.IntTipoConcepto When 1 THEN ((CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END)) / " & IntExpresado & "  ELSE 0 END) AS 'Pago'"
        Strsql = Strsql & ",Sum(CASE TblConceptosPago.IntTipoConcepto When 2 THEN ((CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END)) / " & IntExpresado & "  ELSE 0 END) AS 'ReteIva'"
        Strsql = Strsql & ",Sum(CASE TblConceptosPago.IntTipoConcepto When 3 THEN ((CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END)) / " & IntExpresado & "  ELSE 0 END) AS 'ReteFte'"
        Strsql = Strsql & ",Sum(CASE TblConceptosPago.IntTipoConcepto When 4 THEN ((CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END)) / " & IntExpresado & "  ELSE 0 END) AS 'Nota'"
        Strsql = Strsql & ",Sum(CASE TblConceptosPago.IntTipoConcepto When 5 THEN ((CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END)) / " & IntExpresado & "  ELSE 0 END) AS 'Descuento'"
        Strsql = Strsql & ",Sum(CASE TblConceptosPago.IntTipoConcepto When 6 THEN ((CASE TblDetallePagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblDetallePagos.IntPago * -1 ELSE TblDetallePagos.IntPago END)) / " & IntExpresado & "  ELSE 0 END) AS 'Otro'"

        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        'RIGHT
        PTrPago.BolRelacion = True
        Strsql = Strsql & " FROM TblDocPagos "
        'Strsql = Strsql & " lEFT JOIN TblTransacciones ON TblDocPagos.IntEmpresa = TblTransacciones.IntEmpresa and TblDocPagos.IntTipoRecibo = TblTransacciones.IntIdTransaccion"

        Strsql = Strsql & " lEFT JOIN TblDetallePagos ON (TblDetallePagos.IntEmpresa = TblDocPagos.IntEmpresa and TblDetallePagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo and  TblDetallePagos.IntRecibo = TblDocPagos.IntRecibo)"
        Strsql = Strsql & " lEFT JOIN TblConceptosPago ON (TblDetallePagos.StrConcepto = TblConceptosPago.StrIdConceptoPago)"


        Strsql = Strsql & EvaluarRelaciones()
        Strsql = Strsql & StrCondicion
        Strsql = Strsql & " GROUP BY TblDocPagos.IntEmpresa"
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf



        Return Strsql

    End Function
    Private Sub LlenarCamposGrupoPagos(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
        Dim Pnivel As NivelReporte = Nothing
        Dim StrCampo As String = ""
        Dim StrCodigo As String = ""
        Dim StrDescripcion As String = ""
        Dim pBolNegrilla As Boolean
        Dim PBorde1 As Integer = 0
        Dim Campo(9) As String

        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 0
        Forma.GrupoReporte.EvaluaNivelGrupoNew(PintNivel, Pnivel, pBolNegrilla, PintArr, StrCodigo, StrDescripcion, Campo)

        If Len(Pnivel.CboNivel.Text) = 0 Then
            Exit Sub
        End If


        StrCampo = Pnivel.CboNivel.Text
        PBorde1 = Pnivel.CboBorde.EditValue
        PintAlto = Pnivel.TxtAlto.EditValue
        Select Case StrCampo
            Case "Documento", "Pago", "Tipo"

                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde1, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde1, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde1, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde1, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(5), "", PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde1, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

            Case Else

                Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde1, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde1, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End Select
        Informe.LlenarArr(VCampos(6), "Pago", "Pago" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde1, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "ReteIva", "ReteIva" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde1, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "ReteFte", "ReteFte" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde1, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "Nota", "Nota" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde1, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), "Descuento", "Descuento" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde1, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(11), "Otro", "Otro" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde1, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(12), "Total", "Total" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde1, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)

    End Sub


    Private Sub ImprimirPagosBanco(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(35) As Cl_VariablesGlobales.CamposInf

        Forma.GrupoReporte.ValidaGrupos()
        Informe.SetAnchoCampo(VCampos, 1, 20)
        Informe.SetAnchoCampo(VCampos, 2, 60)
        Informe.SetAnchoCampo(VCampos, 3, 60)
        Informe.SetAnchoCampo(VCampos, 4, 60)
        Informe.SetAnchoCampo(VCampos, 5, 60)
        Informe.SetAnchoCampo(VCampos, 6, 100)
        Informe.SetAnchoCampo(VCampos, 7, 340)
        Informe.SetAnchoCampo(VCampos, 8, 100)
        Informe.SetAnchoCampo(VCampos, 21, 80)
        Informe.SetAnchoCampo(VCampos, 22, 620)
        Informe.SetAnchoCampo(VCampos, 31, 150)
        Informe.SetAnchoCampo(VCampos, 32, 100)
        Informe.SetAnchoCampo(VCampos, 33, 150)
        Informe.SetAnchoCampo(VCampos, 34, 100)
        Informe.SetAnchoCampo(VCampos, 35, 150)


        StrSql = SqlPagosBanco(Forma.GrupoReporte)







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
        'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento" Or PGruponivel.Nivel4.CboNivel.Text = "Tipo") Then
        If PGrupoReporte.MuestraDetalle("Pago") Then
            Informe.LlenarArr(VCampos(1), "TR", "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), "DOC", "DOC", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(3), "FECHA", "FECHA1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "VENCE", "VENCE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(5), "D.BANCO", "DocBanco", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(6), "TERCERO", "Tercero", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(7), "NOMBRE", "NomTercero", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Else
            Informe.LlenarArr(VCampos(21), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(22), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If
        'Informe.LlenarArr(VCampos(6), "", "Pago", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(7), "", "ReteIva", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(8), "", "ReteFte", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(9), "", "Nota", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(10), "", "Descuento", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(11), "", "Otro", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "Valor", "Valor", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoPagosBanco(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j


        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(22), "TOTALES", "TTOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "Pago", "TPago", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "ReteIva", "TReteIva", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "ReteFte", "TReteFte", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "Nota", "TNota", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), "Descuento", "TDescuento", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(11), "Otro", "TOtro", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(12), "Total", "TTotal", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        If Forma.ChkFiltro1.Checked Then
            PintArr += 45
            Informe.LlenarArr(VCampos(31), "Linea1", "Linea1", PintArr, PintAlto, 2, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(33), "Linea2", "Linea2", PintArr, PintAlto, 2, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(35), "Linea3", "Linea3", PintArr, PintAlto, 2, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            PintArr += 15
            Informe.LlenarArr(VCampos(31), "Elaborado", "Elaborado", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(33), "Revisado", "Revisado", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(35), "Aprobado", "Aprobado", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        End If


        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlPagosBanco(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)

        StrCondicion = " Where TblDocPagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
        'StrCondicion = StrCondicion & Cl_FuncionesBD.GetCondRadioG(Forma.HgiReadioGrupo1, "TblDetallePagos.IntTransaccion")
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            StrCondicion = StrCondicion & " And TblDocPagos.IntAno = " & Cl_VariablesGlobales.AgnoActual
            StrCondicion = StrCondicion & " And TblDocPagos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual
        Else
            StrCondicion = StrCondicion & " And TblDocPagos.DatFecha >= '" & Forma.Intervalo.FechaI.Text & "'"
            StrCondicion = StrCondicion & " And TblDocPagos.DatFecha <= '" & Forma.Intervalo.FechaF.Text & "'"
        End If
        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion

        PBanco1.BolRelacion = True
        PFPago.BolRelacion = True
        PTrPago.BolRelacion = True

        Strsql = "SELECT  TblDocPagos.IntEmpresa" & vbCrLf


        Strsql += ",Sum((CASE TblForPagos.IntNaturaleza When TblTransacciones_P.IntTipoPago THEN TblForPagos.IntValor  ELSE TblForPagos.IntValor * -1  END)) / " & IntExpresado & " as Total" & vbCrLf


        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        'RIGHT

        Strsql += "FROM TblDocPagos " & vbCrLf
        Strsql += "lEFT JOIN TblForPagos ON (TblForPagos.IntEmpresa = TblDocPagos.IntEmpresa and TblForPagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo and  TblForPagos.IntRecibo = TblDocPagos.IntRecibo)" & vbCrLf



        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += "GROUP BY TblDocPagos.IntEmpresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf



        Return Strsql

    End Function
    Private Sub LlenarCamposGrupoPagosBanco(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
                Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(6), Campo(4), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(7), Campo(5), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


            Case Else

                Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End Select
        Informe.LlenarArr(VCampos(8), "Total", "Total" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)

    End Sub


    Private Sub ImprimirBanco(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrCaracteristicas As String
        Dim PstrInforme As String = ""
        Dim Informe As New Cl_Informes(Forma)
        Dim PintAlto As Integer
        Dim PintArr As Integer
        Dim PBolNegrilla1 As Integer = True
        'Dim pBolNegrilla As Boolean
        Dim PBorde As Integer = 0
        Dim PBolEstilo As Boolean = False
        Dim StrSql As String

        Dim VCampos(30) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 60)
        Informe.SetAnchoCampo(VCampos, 2, 20)
        Informe.SetAnchoCampo(VCampos, 3, 60)
        Informe.SetAnchoCampo(VCampos, 4, 60)
        Informe.SetAnchoCampo(VCampos, 5, 80)
        Informe.SetAnchoCampo(VCampos, 6, 220)
        Informe.SetAnchoCampo(VCampos, 7, 100)
        Informe.SetAnchoCampo(VCampos, 8, 100)
        Informe.SetAnchoCampo(VCampos, 9, 100)

        Informe.SetAnchoCampo(VCampos, 11, 80)
        Informe.SetAnchoCampo(VCampos, 12, 20)
        Informe.SetAnchoCampo(VCampos, 13, 700)
        Informe.SetAnchoCampo(VCampos, 14, 80)

        StrSql = SqlBanco()

        PstrInforme = Forma.Informe.Titulo.Text
        Informe.CrearInforme(StrSql, "Informe movimiento banco")
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual

        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        Informe.LlenarArr(VCampos(1), "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "DCTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "DOC REF", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "TERCERO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "NOMBRE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "ABONO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "CARGO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "SALDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)



        Array.Resize(Informe.ACampos, 0)
        PintAlto = Forma.GrupoReporte.Nivel1.TxtAlto.Text
        PintArr = 0
        PBolNegrilla1 = True
        PBorde = Forma.GrupoReporte.Nivel1.CboBorde.EditValue
        'PBorde = 0
        Dim PSaldoI As String
        Dim PSaldoF As String
        'PSaldoI = Format(Cl_FuncionesBD.GetBancoSaldoCampoDouble(Banco.TxtClave.Text, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntSaldoI", False), "0,0")
        'PSaldoF = Format(Cl_FuncionesBD.GetBancoSaldoCampoDouble(Banco.TxtClave.Text, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntSaldoF", False), "0,0")

        PSaldoI = Format(Cl_FuncionesBD.GetBancoSaldoCampoDouble(Forma.GrupoReporte.Nivel1.Combo.TxtClave.Text, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntSaldoI", False), Cl_VariablesGlobales.FormatoIValor)
        PSaldoF = Format(Cl_FuncionesBD.GetBancoSaldoCampoDouble(Forma.GrupoReporte.Nivel1.Combo.TxtClave.Text, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntSaldoF", False), Cl_VariablesGlobales.FormatoIValor)

        'PSaldoI = Cl_FuncionesBD.GetBancoSaldoCampoDouble(Forma.GrupoReporte.Nivel1.Combo.TxtClave.Text, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntSaldoI", False)
        'PSaldoF = Cl_FuncionesBD.GetBancoSaldoCampoDouble(Forma.GrupoReporte.Nivel1.Combo.TxtClave.Text, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntSaldoF", False)
        ''PSaldoI = String.Format(PSaldoI, Cl_VariablesGlobales.FormatoIValor1)
        'PSaldoI = String.Format(PSaldoI, "#,###")
        'PSaldoF = Format(PSaldoF, Cl_VariablesGlobales.FormatoIValor1)



        Informe.LlenarArr(VCampos(11), "BANCO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(12), "Banco", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(13), "Desbanco", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(11), "SALDO INICIAL", 15, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PBolNegrilla1, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(13), "SaldoI", 15, PintAlto, 1, 1, 1, 0, PFuente, Ptamano, PBolNegrilla, 0,Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(13), PSaldoI, 15, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PBolNegrilla1, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(11), "SALDO FINAL", 30, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PBolNegrilla1, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(13), "SaldoF", 30, PintAlto, 1, 1, 1, 0, PFuente, Ptamano, PBolNegrilla, 0,Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(13), PSaldoF, 30, PintAlto, 0, 0, 1, 0, PFuente, PTamano, PBolNegrilla1, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.CrearGrupoAnt("Grupo1", "Banco", "Banco", 1, 60, PBolNegrilla1, False, True, Informe.ACampos)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = Forma.GrupoReporte.Nivel2.TxtAlto.Text
        PintArr = 0
        PBolNegrilla1 = False
        PBorde = Forma.GrupoReporte.Nivel2.CboBorde.EditValue
        'PBorde = 0


        Dim VisDet As Boolean = False
        'VisDet = PGrupoReporte.Nivel2.ChkAgrupa.Checked
        VisDet = PGrupoReporte.Nivel2.ChkMuestra.Checked
        Informe.LlenarArr(VCampos(1), "Fecha", PintArr, PintAlto, 1, 2, 0, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "IntTipoRecibo", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "IntRecibo", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "Documento", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "Tercero", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "Nombre", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "1", PintArr, PintAlto, 1, 1, 1, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(8), "2", PintArr, PintAlto, 1, 1, 1, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(9), "saldo", PintArr, PintAlto, 1, 1, 1, 0, PFuente, PTamano, PBolNegrilla1, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        'Informe.CrearDetalle("Detalle", "StrCodigo", 1, 5, True, PBolEstilo, Informe.ACampos, False, 1)
        Informe.CrearDetalle("Detalle", "StrCodigo", 1, 5, VisDet, PBolEstilo, False, 1)


        PBolNegrilla1 = True
        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(6), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PBolNegrilla1, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "1", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla1, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(8), "2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla1, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        
        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeSimple()
    End Sub
    Public Function SqlBanco() As String
        Dim StrSql As String = ""
        Cl_FuncionesBD.GeneraSaldosXBanco(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, 0)
        
        Dim StrCondicion As String
        StrCondicion = " Where TblDocPagos.intempresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        'StrCondicion = StrCondicion & " And  TblDocPagos.DatFecha >= '" & Cl_VariablesGlobales.FechaInicial & "'"
        'StrCondicion = StrCondicion & " And TblDocPagos.DatFecha <= '" & Cl_VariablesGlobales.FechaFinal & "'"
        'StrCondicion = StrCondicion & Forma.GrupoReporte.Nivel1.Combo.TxtClave.Text
        StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then

            StrCondicion += " And TblDocPagos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrCondicion += " And TblDocPagos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

        Else
            StrCondicion += " And cast(left(TblDocPagos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
        End If
        StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf
        StrCondicion += " And TblTransacciones.intCuadre <> 0" & vbCrLf
        'StrCondicion = StrCondicion & " And Tblforpagos.StrBanco = '" & Banco.TxtClave.Text & "'"
        StrCondicion += " And TblSaldosBancos.intEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrCondicion += " And TblSaldosBancos.intAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        StrCondicion += " And TblSaldosBancos.intPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf

        StrSql = " SELECT TblTerceros.StrIdTercero as Tercero, TblTerceros.StrNombre as Nombre,Tblforpagos.IntRegistro,Tblforpagos.StrBanco as Banco, TblDocPagos.DatFecha as Fecha, Tblforpagos.IntTipoRecibo, Tblforpagos.IntRecibo, Tblforpagos.StrDocumento as Documento,  TblFormasdePago.StrDescripcion, TblBancos.StrIdBanco" & vbCrLf

        StrSql += ", Sum(TblSaldosBancos.IntSaldoI) as SaldoI" & vbCrLf
        StrSql += ", Sum(TblSaldosBancos.IntSaldoF) as SaldoF" & vbCrLf
        StrSql += ", TblBancos.StrDescripcion as DesBanco" & vbCrLf
        StrSql += ", Sum(Tblforpagos.IntSaldo) AS Saldo" & vbCrLf
        'StrSql = StrSql & ", (CASE TblForpagos.IntNaturaleza When 1 THEN Sum(abs(Tblforpagos.IntValor*TblTransacciones.intCuadre))  ELSE 0 END) AS '1'"
        'StrSql = StrSql & ", (CASE TblForPagos.IntNaturaleza When 2 THEN Sum(abs(Tblforpagos.IntValor*TblTransacciones.intCuadre))  ELSE 0 END) AS '2' "
        StrSql += ", (CASE TblForpagos.IntNaturaleza When 1 THEN Sum(Tblforpagos.IntValor)  ELSE 0 END) AS '1'" & vbCrLf
        StrSql += ", (CASE TblForPagos.IntNaturaleza When 2 THEN Sum(Tblforpagos.IntValor)  ELSE 0 END) AS '2' " & vbCrLf

        'StrSql = StrSql & ", (CASE TblForPagos.IntNaturaleza When 2 THEN Sum(abs(Tblforpagos.IntValor*TblTransacciones.intCuadre))  ELSE 0 END) AS '2' "
        StrSql += " FROM TblForpagos" & vbCrLf
        StrSql += " INNER JOIN TblDocPagos ON  TblDocPagos.IntEmpresa = Tblforpagos.IntEmpresa and  TblDocPagos.IntTipoRecibo = Tblforpagos.IntTipoRecibo And TblDocPagos.IntRecibo = Tblforpagos.IntRecibo " & vbCrLf
        StrSql += " INNER JOIN TblTransacciones ON TblTransacciones.IntidTransaccion = TblDocPagos.IntTipoRecibo AND TblTransacciones.IntEmpresa = TblDocPagos.IntEmpresa " & vbCrLf
        StrSql += " INNER JOIN TblTerceros ON TblTerceros.StrIdTercero = TblDocPagos.StrTercero" & vbCrLf
        StrSql += " INNER JOIN TblFormasdePago on TblFormasdePago.IntIdFormaPago = Tblforpagos.IntForPago" & vbCrLf
        StrSql += " LEFT JOIN TblBancos ON TblBancos.StrIdBanco = Tblforpagos.StrBanco" & vbCrLf
        StrSql += " LEFT JOIN TblSaldosBancos ON TblSaldosBancos.StrBanco = TblBancos.StrIdBanco" & vbCrLf
        StrSql += StrCondicion & vbCrLf
        StrSql += "GROUP BY Tblforpagos.IntRegistro,Tblforpagos.StrBanco, TblDocPagos.DatFecha, Tblforpagos.IntTipoRecibo, Tblforpagos.IntRecibo, Tblforpagos.StrDocumento, TblTerceros.StrIdTercero, TblTerceros.StrNombre, TblFormasdePago.StrDescripcion, TblBancos.StrIdBanco,TblForpagos.IntNaturaleza,TblBancos.StrDescripcion" & vbCrLf
        'StrSql += "ORDER BY TblDocPagos.DatFecha, Tblforpagos.IntTipoRecibo, Tblforpagos.IntRecibo" & vbCrLf
        'StrSql += "ORDER BY TblDocPagos.DatFecha, TblDocPagos.InttipoRecibo, TblDocPagos.IntRecibo, TblforPAgos.StrDocumento" & vbCrLf
        StrSql += "ORDER BY TblDocPagos.DatFecha, TblForPagos.IntRegistro,TblForpagos.IntTipoRecibo,TblForpagos.IntRecibo,TblForpagos.StrDocumento" & vbCrLf



        Return StrSql
    End Function







End Class
