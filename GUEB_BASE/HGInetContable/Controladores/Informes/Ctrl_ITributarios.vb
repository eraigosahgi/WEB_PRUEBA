Imports FworkHgi
Imports System.IO
Imports DevExpress.XtraReports.UI


''' <summary>
''' Clase controladora del formulario Reportes 
''' </summary>
''' <remarks></remarks>

Public Class Ctrl_ITributarios
    Public Structure Relaciones
        Dim StrRelacion As String
        Dim BolRelacion As Boolean
    End Structure

    Private Forma As FrmITributarios
    Dim StrCondicion As String = ""
    Dim IntExpresado As Long = 1
    Dim PintAlto As Integer
    Dim PintArr As Integer
    Dim RelPlanContable As Relaciones
    Dim PComprobante As Relaciones
    Dim RelTercero As Relaciones
    Dim PSucursal As Relaciones
    Dim PCCosto As Relaciones
    Dim PSubCCosto As Relaciones
    Dim PActivo As Relaciones
    Public Reporte As XtraReport
	Public Destino As Integer
	Dim RelCiudad As Relaciones



    Sub New(ByVal _forma As FrmITributarios)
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
                Case "Bases"
                    ImprimirBases(Forma.GrupoReporte, Fuente, Tamano, 1)
                Case "Certificado de RF a titulo de Renta", "Certificado de RF a titulo de impuesto a las ventas", "Certificado de Retención de ICA"
                    ImprimirCertificados("", Forma.GrupoReporte, Fuente, Tamano, 0, False, False, 0)
                Case Else
                    Cl_FuncionesForms.NoCampo()
            End Select






        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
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
                Case "Bases"
                    ImprimirBases(Forma.GrupoReporte, Fuente, Tamano, 1)
                Case "Certificado de RF a titulo de Renta", "Certificado de RF a titulo de impuesto a las ventas", "Certificado de Retención de ICA"


                    Dim CmdEmp As New Cl_EjecutarSQL(1)
                    Dim LectorEmp As New DataTable
                    Dim J As Integer
                    Dim Tercero As String
                    Dim Envio As Integer


                    Strsql = "select Distinct tercero,Nombre,Mail from (" & SqlCertificados("", Forma.GrupoReporte) & ") T"
                    Select Case Pdestino
                        Case 2

                            Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Documentos ... " & vbCrLf
                        Case 3

                            'Strsql = GetSqlImprimePlanilla("", True, True)
                            Cl_FuncionesBD.ValidaEmail(Strsql, 1)
                            Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Mensajes ... " & vbCrLf

                    End Select


                    Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)





                    LectorEmp = CmdEmp.SelectSqlDataSet(Strsql, "TB1").Tables(0)
                    'Array.Resize(SqlDoc, Lector.Rows.Count)
                    Envio = Cl_FuncionesBD.GetCorreoEnvio
                    For J = 0 To LectorEmp.Rows.Count - 1
                        Tercero = LectorEmp.Rows(J)("Tercero")
                        'SqlDoc(J) = GetSqlImprimePlanilla(Empleado)
                        'Strsql = GetSqlImprimePlanilla(Empleado, False)
                        'Informe.ImprimePlanilla(Strsql, Reporte, True, Destino, Empleado)

                        ImprimirCertificados(Tercero, Forma.GrupoReporte, Fuente, Tamano, Pdestino, PMostrardialogo, PImpLote, Envio)


                    Next J
                    Informe.FinalizaImpresionLote(Pdestino, Envio)
                    






                Case Else
                    Cl_FuncionesForms.NoCampo()
            End Select






        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub QuitaRelaciones()
        RelPlanContable.BolRelacion = False
        PComprobante.BolRelacion = False
        RelTercero.BolRelacion = False
        PSucursal.BolRelacion = False
        PCCosto.BolRelacion = False
        PSubCCosto.BolRelacion = False
		PActivo.BolRelacion = False
		RelCiudad.BolRelacion = False




    End Sub
    Private Sub SetRelaciones()
        Select Case Forma.Informe.CboInforme.Text
            Case "Bases"
                'PPlanContable.StrRelacion = "INNER JOIN TblPlanContable ON TblConDetalleDocumentos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
                If Cl_VariablesGlobales.ModoActual = 1 Then
                    RelPlanContable.StrRelacion = "INNER JOIN TblPlanContableNIIF as TblPlanContable ON TblConDetalleDocumentos.Intempresa = TblPlancontable.Intempresa and TblConDetalleDocumentos.StrCuentaNIIF = TblPlanContable.StrIdCuenta" & vbCrLf
                Else
                    RelPlanContable.StrRelacion = "INNER JOIN TblPlanContablePCGA as TblPlanContable ON TblConDetalleDocumentos.Intempresa = TblPlancontable.Intempresa and TblConDetalleDocumentos.StrCuentaPCGA = TblPlanContable.StrIdCuenta" & vbCrLf
                End If
                PComprobante.StrRelacion = "INNER JOIN TblComprobantes ON TblConDocumentos.IntEmpresa = TblComprobantes.IntEmpresa and TblConDocumentos.StrComprobante = TblComprobantes.StrIdComprobante" & vbCrLf
                RelTercero.StrRelacion = "INNER JOIN TblTerceros ON TblConDetalleDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                PSucursal.StrRelacion = "INNER JOIN TblSucursales ON TblConDetalleDocumentos.Intempresa = TblSucursales.Intempresa and TblConDetalleDocumentos.StrSucursal = TblSucursales.StrIdSucursal" & vbCrLf
                PCCosto.StrRelacion = "INNER JOIN TblCCosto ON TblConDetalleDocumentos.IntEmpresa = TblCCosto.IntEmpresa and TblConDetalleDocumentos.StrCCosto = TblCCosto.StrIdCcosto" & vbCrLf
                PSubCCosto.StrRelacion = "INNER JOIN TblSubCCosto ON TblConDetalleDocumentos.IntEmpresa = TblSubCCosto.IntEmpresa and TblConDetalleDocumentos.StrSubCCosto = TblSubCCosto.StrIdSubCcosto" & vbCrLf
                PActivo.StrRelacion = "INNER JOIN TblConActivos ON TblConDetalleDocumentos.StrActivo = TblConActivos.StrIdActivo and TblConDetalleDocumentos.IntEmpresa = TblConActivos.IntEmpresa" & vbCrLf
            Case "Certificado de RF a titulo de Renta", "Certificado de RF a titulo de impuesto a las ventas", "Certificado de Retención de ICA"

                'PPlanContable.StrRelacion = "INNER JOIN TblPlanContable ON TblConDetalleDocumentos.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
                If Cl_VariablesGlobales.ModoActual = 1 Then
                    RelPlanContable.StrRelacion = "INNER JOIN TblPlanContableNIIF as TblPlanContable ON TblConDetalleDocumentos.Intempresa = TblPlancontable.Intempresa and TblConDetalleDocumentos.StrCuentaNIIF = TblPlanContable.StrIdCuenta" & vbCrLf
                Else
                    RelPlanContable.StrRelacion = "INNER JOIN TblPlanContablePCGA as TblPlanContable ON TblConDetalleDocumentos.Intempresa = TblPlancontable.Intempresa and TblConDetalleDocumentos.StrCuentaPCGA = TblPlanContable.StrIdCuenta" & vbCrLf
                End If
                PComprobante.StrRelacion = "INNER JOIN TblComprobantes ON TblConDocumentos.IntEmpresa = TblComprobantes.IntEmpresa and TblConDocumentos.StrComprobante = TblComprobantes.StrIdComprobante" & vbCrLf
                RelTercero.StrRelacion = "INNER JOIN TblTerceros ON TblConDetalleDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
				RelCiudad.StrRelacion = "INNER JOIN TblCiudades ON TblCiudades.StrIdCiudad = TblTerceros.StrCiudad" & vbCrLf
            Case Else
                Cl_FuncionesForms.NoCampo()
        End Select

    End Sub
    Public Sub EvaluarListas(ByVal PGrupoNivel As GruposReporte)
        IntExpresado = 1
        'Select Case Forma.ExpresadoEn.Text
        '    Case "Miles"
        '        IntExpresado = 1000
        '    Case "Millones"
        '        IntExpresado = 1000000
        'End Select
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

                            Case "Bases"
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
                                        .StrCampoC = " TblConDocumentos.StrComprobante "
                                        .StrCampoD = " TblConDocumentos.IntDocumento "
                                        .StrCampo1 = " TblConDocumentos.DatFecha "

                                    Case "Detalle"
                                        .StrCampoC = "TblConDetalleDocumentos.StrComprobante"
                                        .StrCampoD = "TblConDetalleDocumentos.IntDocumento"
                                        .StrCampo1 = "TblConDocumentos.DatFecha"
                                        .StrCampo2 = "TblConDetalleDocumentos.StrDetalle "
                                        .StrCampo3 = "TblConDetalleDocumentos.IntId"

                                    Case "Tercero"
                                        .StrCampoC = " TblTerceros.StrIdTercero "
                                        .StrCampoD = " TblTerceros.StrNombre "
                                        RelTercero.BolRelacion = True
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
                                        PActivo.BolRelacion = True
                                    Case "Referencia"
                                        .StrCampoC = "TblConDetalleDocumentos.StrReferencia"
                                        '.StrCampoD = ""
                                    Case ""
                                    Case Else
                                        Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)

                                End Select
                            Case "Certificado de RF a titulo de Renta", "Certificado de RF a titulo de impuesto a las ventas", "Certificado de Retención de ICA"
                                Select Case PGrupoReporte.AGrupoRep(j).Campo
                                    Case "Cuenta"
                                        .StrCampoC = " TblPlanContable.StrIdCuenta "
                                        .StrCampoD = " TblPlanContable.StrDescripcion "
                                        RelPlanContable.BolRelacion = True
                                    Case "Tercero"
                                        .StrCampoC = " TblTerceros.StrIdTercero "
                                        .StrCampoC = " TblTerceros.StrIdTercero + '-' + cast(TblTerceros.IntDv as varchar) "
                                        'Sql += ",TblDocumentos.StrTercero + '-' + cast(TblTerceros.IntDv as varchar) as Tercero" & vbCrLf
                                        .StrCampoD = " TblTerceros.StrNombre "
										.StrCampo1 = " TblTerceros.StrDireccion "
										.StrCampo2 = " TblCiudades.StrDescripcion"
										RelTercero.BolRelacion = True
										RelCiudad.BolRelacion = True
                                    Case Else
                                        Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)
                                End Select

                            Case Else
                                Cl_FuncionesForms.NoCampo()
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
            Strsql = Strsql & RelPlanContable.StrRelacion
        End If
        If PComprobante.BolRelacion Then
            Strsql = Strsql & PComprobante.StrRelacion
        End If
        If RelTercero.BolRelacion Then
            Strsql = Strsql & RelTercero.StrRelacion
        End If
        If PSucursal.BolRelacion Then
            Strsql = Strsql & PSucursal.StrRelacion
        End If
        If PCCosto.BolRelacion Then
            Strsql = Strsql & PCCosto.StrRelacion
        End If
        If PSubCCosto.BolRelacion Then
            Strsql = Strsql & PSubCCosto.StrRelacion
        End If
        If PActivo.BolRelacion Then
            Strsql = Strsql & PActivo.StrRelacion
		End If
		If RelCiudad.BolRelacion Then
			Strsql = Strsql & RelCiudad.StrRelacion
		End If

        Return Strsql

    End Function
    Public Sub CargarComboLista(ByVal Pinforme As String)
        ''ReDim Forma.GrupoReporte.AOrden1(1)
        ''Forma.GrupoReporte.AOrden1(0) = "Codigo"
        ''Forma.GrupoReporte.AOrden1(1) = "Descripcion"
        Select Case Pinforme
            Case "Bases"
                ReDim Forma.GrupoReporte.ALista(8)
                Forma.GrupoReporte.ALista(0) = "Comprobante"
                Forma.GrupoReporte.ALista(1) = "Documento"
                Forma.GrupoReporte.ALista(2) = "Cuenta"
                Forma.GrupoReporte.ALista(3) = "Tercero"
                Forma.GrupoReporte.ALista(4) = "Referencia"
                Forma.GrupoReporte.ALista(5) = "Sucursal"
                Forma.GrupoReporte.ALista(6) = "CCosto"
                Forma.GrupoReporte.ALista(7) = "SubCCosto"
                Forma.GrupoReporte.ALista(8) = "Detalle"
            Case "Certificado de RF a titulo de Renta", "Certificado de RF a titulo de impuesto a las ventas", "Certificado de Retención de ICA"
                ReDim Forma.GrupoReporte.ALista(1)
                Forma.GrupoReporte.ALista(0) = "Tercero"
                Forma.GrupoReporte.ALista(1) = "Cuenta"


            Case Else
                Cl_FuncionesForms.NoCampo()
        End Select

    End Sub

    Private Sub ImprimirBases(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double, ByVal Ptipo As Byte)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim Strsql As String
        Forma.GrupoReporte.ValidaGrupos()


        Dim VCampos(14) As Cl_VariablesGlobales.CamposInf
        Strsql = SqlBases(Forma.GrupoReporte)

        'VCampos(1).Izquierda = 420
        'VCampos(1).Ancho = 80
        Informe.SetAnchoCampo(VCampos, 1, 100)
        Informe.SetAnchoCampo(VCampos, 2, 300)
        Informe.SetAnchoCampo(VCampos, 3, 100)
        Informe.SetAnchoCampo(VCampos, 4, 100)
        Informe.SetAnchoCampo(VCampos, 5, 100)
        Informe.SetAnchoCampo(VCampos, 6, 100)

        Informe.SetAnchoCampo(VCampos, 11, 20)
        Informe.SetAnchoCampo(VCampos, 12, 80)
        Informe.SetAnchoCampo(VCampos, 13, 60)
        Informe.SetAnchoCampo(VCampos, 14, 300)

        'Informe.SetAnchoCampo(VCampos, 11, 100)
        'Informe.SetAnchoCampo(VCampos, 12, 100)
        'Informe.SetAnchoCampo(VCampos, 13, 100)
        'Informe.SetAnchoCampo(VCampos, 14, 100)










        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        If IntExpresado > 1 Then
            'PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(Strsql, PstrInforme)



        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82

        Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



        Informe.LlenarArr(VCampos(3), "DEBITOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "CREDITOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "BASE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "PORCENTAJE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Informe.StrScript += "Private VGDebito As Double = 0" & vbCrLf
        Informe.StrScript += "Private VGCredito As Double = 0" & vbCrLf
        Informe.StrScript += "Private VGBase As Double = 0" & vbCrLf




        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoBases(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j


        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Debitos", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(4), "Creditos", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        'Informe.LlenarArr(VCampos(5), "Base", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        'Informe.LlenarArr(VCampos(6), "Porcentaje", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()

    End Sub
    Public Function SqlBases(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)


        StrCondicion = " Where TblConDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            StrCondicion += "And TblConDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual
            StrCondicion += "And TblConDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual
        Else
            StrCondicion += "And cast(left(TblConDocumentos.datfecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.DateTime.Date & "' AND '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf
            StrCondicion += "And TblConDocumentos.IntPeriodo <= 12"


        End If

        StrCondicion += "AND TblConDocumentos.StrComprobante <> '0' "
        StrCondicion += "AND TblConDetalleDocumentos.StrTercero <> '" & Cl_FuncionesBD.GetEmpresaCampoString("StrTerceroDian") & "'"

        StrCondicion += "AND TblPlanContable.IntBase = 1 "
        StrCondicion += Forma.GrupoReporte.GetCondicion

        'Cl_FuncionesBD.ActualizaBases(StrCondicion)





        RelPlanContable.BolRelacion = True
        Strsql = "SELECT TblConDetalleDocumentos.intEmpresa" & vbCrLf
        Strsql += ",Sum(TblConDetalleDocumentos.IntDebito)  AS Debitos" & vbCrLf
        Strsql += ",Sum(TblConDetalleDocumentos.IntCredito) AS Creditos" & vbCrLf
        'Strsql += ",(TblConDetalleDocumentos.IntBase) as Base" & vbCrLf
        Strsql += ",Sum(CASE IntDebito When  0 THEN (TblConDetalleDocumentos.IntBase)  ELSE TblConDetalleDocumentos.IntBase * -1  END) AS 'Base'" & vbCrLf
        'Strsql += ",Sum(CASE IntDebito When  0 THEN (TblConDetalleDocumentos.IntBase)  ELSE TblConDetalleDocumentos.IntBase   END) AS 'Base'" & vbCrLf
        'Strsql += ",'Valor/Base' as Porcentaje" & vbCrLf
        Strsql += ",0 as Porcentaje" & vbCrLf
        'Strsql += ",Sum(TblConDetalleDocumentos.IntDebito + TblConDetalleDocumentos.IntCredito) / Sum(TblConDetalleDocumentos.IntBase) as Porcentaje" & vbCrLf


        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

        Strsql += "From TblConDetalleDocumentos" & vbCrLf
        Strsql += "INNER JOIN TblConDocumentos ON TblConDetalleDocumentos.IntEmpresa = TblConDocumentos.intEmpresa and TblConDetalleDocumentos.StrComprobante = TblConDocumentos.StrComprobante and TblConDetalleDocumentos.IntDocumento = TblConDocumentos.intDocumento" & vbCrLf

        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += "GROUP BY TblConDetalleDocumentos.IntEmpresa"
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf

        Return Strsql
    End Function
    Private Sub labe(ByVal sender As DevExpress.XtraReports.UI.XRLabel, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)
        sender.NullValueText = "0"
        sender.XlsxFormatString = "000"

    End Sub

    Private Sub LlenarCamposGrupoBases(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
        If StrCampo = "Detalle" Then
            Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(13), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(14), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, , True)
        Else
            Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        End If
        
        'Informe.LlenarArr(VCampos(6), "Porcentaje", "Porcentaje" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "p2", False, "PorcentajeImp" & PintNivel)
        Informe.LlenarArr(VCampos(6), "Porcentaje", "Porcentaje" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "p2", False, "PorcentajeImp" & PintNivel)
        Informe.StrScript += "Private Sub PorcentajeImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    Valor = math.abs(VGDebito - VGCredito)" & vbCrLf
        'Informe.StrScript += "    Valor = math.abs(VGDebito + VGCredito)" & vbCrLf
        Informe.StrScript += "    If VGbase <> 0 then" & vbCrLf
        Informe.StrScript += "       Valor = math.abs(Valor / VgBase)" & vbCrLf
        If Forma.ChkFiltro1.Checked Then
            Informe.StrScript += "       Sender.Text = Valor.ToString(""p3"")" & vbCrLf
        Else
            Informe.StrScript += "       Sender.Text = Valor.ToString(""p2"")" & vbCrLf
        End If
        Informe.StrScript += "    End if" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf



        Informe.LlenarArr(VCampos(3), "Debitos", "Debitos" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "DebitosImp" & PintNivel)
        Informe.StrScript += "Private Sub DebitosImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  VGDebito = 0" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    VGDebito = Convert.ToDouble(Sender.text)" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf

        Informe.LlenarArr(VCampos(4), "Creditos", "Creditos" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "CreditosImp" & PintNivel)
        Informe.StrScript += "Private Sub CreditosImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  VGCredito = 0" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    VGCredito = Convert.ToDouble(Sender.text)" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf

        Informe.LlenarArr(VCampos(5), "Base", "Base" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False, "BaseImp" & PintNivel)
        Informe.StrScript += "Private Sub BaseImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "    VGBase = 0" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    VGBase = Convert.ToDouble(Sender.text)" & vbCrLf
        'Informe.StrScript += "    Sender.text = math.abs(Convert.ToDouble(Sender.text))" & vbCrLf
        'Informe.StrScript += "    Sender.Text = math.abs(vgbase).ToString(""n"")" & vbCrLf
        Informe.StrScript += "    Sender.Text = math.abs(vgbase).ToString(""" & Cl_VariablesGlobales.FormatoIValor & """)" & vbCrLf

        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf



        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)






    End Sub



    Private Sub ImprimirCertificados(ByVal PTercero As String, ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double, ByVal Pdestino As Integer, ByVal PMostrardialogo As Boolean, ByVal PImpLote As Boolean, ByVal PEnvio As Integer)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim Strsql As String
        Forma.GrupoReporte.ValidaGrupos()


        Dim VCampos(30) As Cl_VariablesGlobales.CamposInf
        Strsql = SqlCertificados(PTercero, Forma.GrupoReporte)

        'VCampos(1).Izquierda = 420
        'VCampos(1).Ancho = 80
        Informe.SetAnchoCampo(VCampos, 1, 100)
        If Forma.ChkFiltro1.Checked Then
            Informe.SetAnchoCampo(VCampos, 2, 250)
        Else
            Informe.SetAnchoCampo(VCampos, 2, 350)

        End If

        Informe.SetAnchoCampo(VCampos, 3, 100)
        Informe.SetAnchoCampo(VCampos, 4, 100)
        Informe.SetAnchoCampo(VCampos, 5, 100)
        Informe.SetAnchoCampo(VCampos, 6, 50)
        If Forma.ChkFiltro1.Checked Then
            Informe.SetAnchoCampo(VCampos, 7, 100)
        Else
            Informe.SetAnchoCampo(VCampos, 7, 0)
        End If


        Informe.SetAnchoCampo(VCampos, 11, 800)

        Informe.SetAnchoCampo(VCampos, 21, 300)










        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        PstrCaracteristicas = ""
        PstrInforme = Cl_FuncionesBD.GetEmpresaCampoString("StrDireccion") & " Tel. " & Cl_FuncionesBD.GetEmpresaCampoString("StrTelefono")
        If IntExpresado > 1 Then
            'PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(Strsql, "Certificado")


        Array.Resize(Informe.ACampos, 0)




        PintAlto = 15
        PintArr = 82

        Informe.LlenarArr(VCampos(11), UCase(Forma.Informe.Titulo.Text), "Cerfiticado", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'PintArr = PintArr + 15
        'Informe.LlenarArr(VCampos(11), UCase("Bimestre 2"), "Cerfiticado1", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        PintArr = PintArr + 45

        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, False, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Informe.StrScript += "Private VGValor As Double = 0" & vbCrLf
        Informe.StrScript += "Private VGBase As Double = 0" & vbCrLf
        Informe.StrScript += "Private VGBase2 As Double = 0" & vbCrLf

        Dim i As Integer

        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoCertificados(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j

        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15



        Informe.LlenarArr(VCampos(2), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "Valor", "Valor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "Base", "Base", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "Porcentaje", "Porcentaje", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "Base2", "Base2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)





        'Informe.CrearTotal("Total", 5, Informe.ACampos)
        Dim Cuerpo As String
        Cuerpo = "Estamos enviando el Respectivo Certificado"

		Informe.MostrarInformeScriptOpciones(Pdestino, PMostrardialogo, PTercero, PImpLote, Forma.Informe.Titulo.Text, Cuerpo, PEnvio, 1, "2")


    End Sub
    Public Function SqlCertificados(ByVal PCodTercero1 As String, ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)


        StrCondicion = " Where TblConDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            StrCondicion += " And TblConDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrCondicion += " And TblConDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Else
            StrCondicion += " And cast(left(TblConDocumentos.datfecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.DateTime.Date & "' AND '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf
            StrCondicion += " AND TblConDocumentos.IntPeriodo < 13" & vbCrLf
        End If


        StrCondicion += " AND TblConDocumentos.StrComprobante <> '0'" & vbCrLf
        StrCondicion += " AND TblConDetalleDocumentos.StrTercero <> '" & Cl_FuncionesBD.GetEmpresaCampoString("StrTerceroDian") & "'" & vbCrLf
        If Cl_VariablesGlobales.ModoActual = 1 Then
            StrCondicion += " AND TblConDetalleDocumentos.StrCuentaNIIF >= '" & Forma.TblCuentaI.TxtClave.Text & "'" & vbCrLf
            StrCondicion += " AND TblConDetalleDocumentos.StrCuentaNIIF <= '" & Forma.TblCuentaF.TxtClave.Text & "'" & vbCrLf
        Else
            StrCondicion += " AND TblConDetalleDocumentos.StrCuentaPCGA >= '" & Forma.TblCuentaI.TxtClave.Text & "'" & vbCrLf
            StrCondicion += " AND TblConDetalleDocumentos.StrCuentaPCGA <= '" & Forma.TblCuentaF.TxtClave.Text & "'" & vbCrLf
        End If

        
        If Len(PCodTercero1) > 0 Then
            StrCondicion += " AND TblConDetalleDocumentos.StrTercero = '" & PCodTercero1 & "'" & vbCrLf
        End If





        'StrCondicion = StrCondicion & " AND TblPlanContable.IntBase = 1 "
        StrCondicion += Forma.GrupoReporte.GetCondicion

        'Cl_FuncionesBD.ActualizaBases(StrCondicion)


        RelTercero.BolRelacion = True


        RelPlanContable.BolRelacion = True


        Strsql = "SELECT TblConDetalleDocumentos.intEmpresa " & vbCrLf
        Strsql += ",TblConDetalleDocumentos.StrTercero as Tercero" & vbCrLf
        Strsql += ",TblTerceros.StrNombre as Nombre" & vbCrLf
        Strsql += ",TblTerceros.StrMail as Mail" & vbCrLf

        Strsql += ",Sum(TblConDetalleDocumentos.Intdebito - TblConDetalleDocumentos.IntCredito) * -1  AS Valor " & vbCrLf
        Strsql += ",Sum(CASE IntDebito When  0 THEN (TblConDetalleDocumentos.IntBase)  ELSE TblConDetalleDocumentos.IntBase * -1  END) AS 'Base'" & vbCrLf
        Strsql += ",Sum(CASE IntDebito When  0 THEN (TblConDetalleDocumentos.IntBase2)  ELSE TblConDetalleDocumentos.IntBase2 * -1  END) AS 'Base2'" & vbCrLf
        Strsql += ",0 as Porcentaje" & vbCrLf


        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

        Strsql += "From TblConDetalleDocumentos" & vbCrLf
        Strsql += "INNER JOIN TblConDocumentos ON TblConDetalleDocumentos.IntEmpresa = TblConDocumentos.intEmpresa and TblConDetalleDocumentos.StrComprobante = TblConDocumentos.StrComprobante and TblConDetalleDocumentos.IntDocumento = TblConDocumentos.intDocumento" & vbCrLf

        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += "GROUP BY TblConDetalleDocumentos.IntEmpresa" & vbCrLf
        Strsql += ",TblConDetalleDocumentos.StrTercero" & vbCrLf
        Strsql += ",TblTerceros.StrNombre" & vbCrLf
        Strsql += ",TblTerceros.StrMail" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf


        Return Strsql
    End Function

    Private Sub LlenarCamposGrupoCertificados(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
        Dim PintAlto1 As Integer = 15





        Select Case StrCampo
            Case "Tercero"

                PintArr = PintArr + 15

                PintArr = PintArr + 15
                Informe.LlenarArr(VCampos(1), "NOMBRE", "NOMBRE", PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

                PintArr = PintArr + 15
                Informe.LlenarArr(VCampos(1), "NIT", "NIT", PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrCodigo, StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "#,###", False)

				PintArr = PintArr + 15
				Informe.LlenarArr(VCampos(1), "CIUDAD", "CIUDAD", PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), Campo(2), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "#,###", False)

                PintArr = PintArr + 15
                Informe.LlenarArr(VCampos(1), "DIRECCION", "DIRECCION", PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), Campo(1), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)

                


                PintArr = PintArr + 60
                Informe.LlenarArr(VCampos(11), Forma.TxtTexto1.Text, "Texto1", PintArr, PintAlto, 8, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                PintArr = PintArr + 30


                Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto1, 0, 0, 0, 0, Pfuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto1, 0, 0, 0, 0, Pfuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), "", "DESCRIPCION1", PintArr, PintAlto1, 0, 0, 1, 0, Pfuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), "VALOR", "VALORT", PintArr, PintAlto1, 0, 0, 1, 0, Pfuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(5), "BASE", "BASE", PintArr, PintAlto1, 0, 0, 1, 0, Pfuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(6), "% APL.", "PORCENTAJE", PintArr, PintAlto1, 0, 0, 1, 0, Pfuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(7), "BASE2", "BASE2", PintArr, PintAlto1, 0, 0, 1, 0, Pfuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


                'Informe.CrearGrupo("Grupo", PGrupoReporte.VUltimo - 1, PintNivel, 15, True, Informe.ACampos)

            Case Else
                Informe.LlenarArr(VCampos(1), StrCodigo, StrCodigo & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, StrDescripcion & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), "", "Espacio" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



                Informe.LlenarArr(VCampos(6), "Porcentaje", "Porcentaje" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "p2", False, "PorcentajeImp" & PintNivel)
                Informe.StrScript += "Private Sub PorcentajeImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
                Informe.StrScript += "  Try" & vbCrLf
                'Informe.StrScript += "    System.Windows.Forms.MessageBox.Show(Valor)" & vbCrLf
                Informe.StrScript += "    If VGbase > 0 then" & vbCrLf
                Informe.StrScript += "       Valor = (VGValor / VGBase) " & vbCrLf
                Informe.StrScript += "       Sender.text = Valor.ToString(""p2"")" & vbCrLf
                Informe.StrScript += "    End if" & vbCrLf
                Informe.StrScript += "  Catch ex As Exception" & vbCrLf
                Informe.StrScript += "  End Try" & vbCrLf
                Informe.StrScript += "End Sub" & vbCrLf


                Informe.LlenarArr(VCampos(4), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "ValorImp" & PintNivel)
                Informe.StrScript += "Private Sub ValorImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
                Informe.StrScript += "  Try" & vbCrLf
                Informe.StrScript += "    VGValor = Convert.ToDouble(Sender.text)" & vbCrLf
                Informe.StrScript += "  Catch ex As Exception" & vbCrLf
                Informe.StrScript += "  End Try" & vbCrLf
                Informe.StrScript += "End Sub" & vbCrLf

                Informe.LlenarArr(VCampos(5), "Base", "Base" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "BaseImp" & PintNivel)
                Informe.StrScript += "Private Sub BaseImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
                Informe.StrScript += "  Try" & vbCrLf
                Informe.StrScript += "    VGBase = Convert.ToDouble(Sender.text)" & vbCrLf
                Informe.StrScript += "  Catch ex As Exception" & vbCrLf
                Informe.StrScript += "  End Try" & vbCrLf
                Informe.StrScript += "End Sub" & vbCrLf

                Informe.LlenarArr(VCampos(7), "Base2", "Base2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "Base2Imp" & PintNivel)
                Informe.StrScript += "Private Sub Base2Imp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
                Informe.StrScript += "  Try" & vbCrLf
                Informe.StrScript += "    VGBase2 = Convert.ToDouble(Sender.text)" & vbCrLf
                Informe.StrScript += "  Catch ex As Exception" & vbCrLf
                Informe.StrScript += "  End Try" & vbCrLf
                Informe.StrScript += "End Sub" & vbCrLf
        End Select

        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)


        Select Case StrCampo
            Case "Tercero"
                Array.Resize(Informe.ACampos, 0)
                PintAlto = 15
                PintArr = 15

                Informe.LlenarArr(VCampos(2), "TOTAL RETENCIONES", "TOTALTR", PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), "Valor", "ValorTR", PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


                PintArr = PintArr + 60
                Informe.LlenarArr(VCampos(11), Forma.TxtTexto2.Text, "Texto2", PintArr, PintAlto, 8, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                PintArr = PintArr + 60
                Informe.LlenarArr(VCampos(11), Forma.TxtCiudadYFecha.Text, "CiudadFecha", PintArr, PintAlto, 8, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)

                PintArr = PintArr + 60
                Informe.LlenarArr(VCampos(21), "Logo1", "Logo1", PintArr, 60, 4, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)


                PintArr = PintArr + 60
                Informe.LlenarArr(VCampos(11), Forma.TxtTexto3.Text, "Firma", PintArr, PintAlto, 8, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)

                


                'CrearCampoEnc(Encabezado, 0, "Logo", "Logo", 1, 1, 150, 78, 4, 0, 0, 0, Pfuente, Ptamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, False, "")




                Informe.CrearTotalGrupo1("TGrupo" & PintNivel, PintNivel - 1, 15, True, Informe.ACampos)
        End Select







    End Sub





End Class
