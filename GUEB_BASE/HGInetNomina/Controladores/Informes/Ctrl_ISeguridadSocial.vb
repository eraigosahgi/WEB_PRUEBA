Imports FworkHgi
Imports System.IO
Imports DevExpress.XtraReports.UI
Imports System.Threading

''' <summary>
''' Clase controladora del formulario Reportes Mantenimiento
''' </summary>
''' <remarks></remarks>

Public Class Ctrl_ISeguridadSocial
    Public Structure Relaciones
        Dim StrRelacion As String
        Dim BolRelacion As Boolean
    End Structure
    Private Forma As FrmISeguridadSocial
    Dim PintAlto As Integer
    Dim PintArr As Integer
    Dim StrCondicion As String = ""
    Dim IntExpresado As Long = 1
    Dim j As Integer
    Dim PEmpleado As Relaciones
    Dim PCargo As Relaciones
    Dim PSucursal As Relaciones
    Dim PCCosto As Relaciones
    Dim PSubCCosto As Relaciones
	Dim RelFondo As Relaciones
	Dim RelDiagnostico As Relaciones
    Dim PTipoAportes As Relaciones
    



    Sub New(ByVal _forma As FrmISeguridadSocial)
        Forma = _forma
    End Sub



    ''' <summary>
    ''' Generar el respectivo informe
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub GenerarInforme()
        Dim sql As String = ""
        'Dim UltSecc As Byte = 0
        Dim PstrCaracteristicas As String = ""
        Dim cmd As New Cl_EjecutarSQL(1)
        Dim Fuente As String = Cl_FuncionesBD.GetEmpresaCampoString("StrFuenteNombre")
        Dim Tamano As Double = Cl_FuncionesBD.GetEmpresaCampoDouble("StrFuenteTamano")
        Forma.GrupoReporte.GetParametros()

        Try
            'CL_FuncionesFastReport.VisualizarInformeGen(cmd.SelectSqlDataSet(sql, "TB1"), "TB1", InformesNomina.Rinforme("Planilla"), "Planilla de nomina")
            'sql = "select * from TblEmpleados"
            PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
            Select Case Forma.Informe.CboInforme.Text
                Case "Aportes"
                    Forma.Intervalo.FechaI.EditValue = Cl_VariablesGlobales.FechaInicial
                    Forma.Intervalo.FechaF.EditValue = Cl_VariablesGlobales.FechaFinal
                    ImprimirAportes(Forma.GrupoReporte, Fuente, Tamano)
                Case "AportesGen"
                    Forma.Intervalo.FechaI.EditValue = Cl_VariablesGlobales.FechaInicial
                    Forma.Intervalo.FechaF.EditValue = Cl_VariablesGlobales.FechaFinal
                    ImprimirAportesGen(Forma.GrupoReporte, Fuente, Tamano)
                Case "Incapacidades"
                    ImprimirIncapacidades(Forma.GrupoReporte, Fuente, Tamano)

                Case Else


            End Select







        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub





    Private Sub QuitaRelaciones()
        PEmpleado.BolRelacion = False
        PCargo.BolRelacion = False
        PSucursal.BolRelacion = False
        PCCosto.BolRelacion = False
        PSubCCosto.BolRelacion = False
        RelFondo.BolRelacion = False
		PTipoAportes.BolRelacion = False
		RelDiagnostico.BolRelacion = False
        



    End Sub
    Private Function EvaluarRelaciones() As String
        Dim Strsql As String = ""
        If PEmpleado.BolRelacion Then
            Strsql = Strsql & PEmpleado.StrRelacion
        End If
        If PCargo.BolRelacion Then
            Strsql = Strsql & PCargo.StrRelacion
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
        If RelFondo.BolRelacion Then
            Strsql = Strsql & RelFondo.StrRelacion
        End If
        If PTipoAportes.BolRelacion Then
            Strsql = Strsql & PTipoAportes.StrRelacion
		End If
		If RelDiagnostico.BolRelacion Then
			Strsql = Strsql & RelDiagnostico.StrRelacion
		End If
        Return Strsql

    End Function
    Private Sub SetRelaciones()
        PSucursal.StrRelacion = " INNER JOIN TblSucursales ON TblEmpleados.IntEmpresaE = TblSucursales.IntEmpresa  and  TblEmpleados.StrSucursal = TblSucursales.StrIdSucursal "
        PCCosto.StrRelacion = " INNER JOIN TblCCosto ON TblEmpleados.IntEmpresaE= TblCCosto.IntEmpresa and  TblEmpleados.StrCCosto = TblCCosto.StrIdCCosto "
        PSubCCosto.StrRelacion = " INNER JOIN TblSubCCosto ON  TblEmpleados.IntEmpresaE = TblSubCCosto.IntEmpresa and TblEmpleados.StrSubCCosto = TblSubCCosto.StrIdSubCCosto "
        PCargo.StrRelacion = " INNER JOIN TblCargos ON TblEmpleados.StrCargo = TblCargos.StrIdCargo "
        Select Case Forma.Informe.CboInforme.Text
            Case "Aportes"
                PEmpleado.StrRelacion = " INNER JOIN TblEmpleados ON QryAportes.StrEmpleado = TblEmpleados.StrIdEmpleado "
                RelFondo.StrRelacion = " Left JOIN TblFondos ON QryAportes.StrFondo = TblFondos.StrIdFondo "
                PTipoAportes.StrRelacion = " Left JOIN QryTipoAportes ON QryAportes.Tipo = QryTipoAportes.Codigo"
            Case "AportesGen"
                PEmpleado.StrRelacion = " INNER JOIN TblEmpleados ON TblPlu2.StrEmpleado = TblEmpleados.StrIdEmpleado "
                RelFondo.StrRelacion = " INNER JOIN TblFondos ON TblPlu2.StrCodEps = TblFondos.StrIdFondo "
            Case "Incapacidades"
                PEmpleado.StrRelacion = " INNER JOIN TblEmpleados ON TblIncapacidades.StrEmpleado = TblEmpleados.StrIdEmpleado "
				RelFondo.StrRelacion = " Left JOIN TblFondos ON TblIncapacidades.StrFondo = TblFondos.StrIdFondo "
				RelDiagnostico.StrRelacion = " INNER JOIN TblDiagnosticos ON TblIncapacidades.StrDiagnostico = TblDiagnosticos.StrIdDiagnostico "
                'PTipoAportes.StrRelacion = " Left JOIN QryTipoAportes ON QryAportes.Tipo = QryTipoAportes.Codigo"
            Case Else
        End Select

    End Sub
    Public Sub EvaluarListas(ByVal PGruponivel As GruposReporte)
        'IntExpresado = 1
        'Select Case Forma.ExpresadoEn.Text
        '    Case "Miles"
        '        IntExpresado = 1000
        '    Case "Millones"
        '        IntExpresado = 1000000
        'End Select
        EvaluarCampos(PGruponivel)

    End Sub
    Private Sub EvaluarCampos(ByRef PGrupoReporte As GruposReporte)

        Dim j As Integer
        For j = 1 To PGrupoReporte.VItems
            PGrupoReporte.LimpiarCampos(j)
            If PGrupoReporte.AGrupoRep(j).Campo <> "" Then


                With PGrupoReporte.ACampos(j)
                    Select Case Forma.Informe.CboInforme.Text

                        Case "Aportes"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Empleado"
                                    PEmpleado.BolRelacion = True
                                    'If PGrupoReporte.AGrupoRep(j).Muestra1 = True Then
                                    .StrCampoC = " TblEmpleados.StrIdEmpleado "
                                    .StrCampoD = " TblEmpleados.StrNombre "
                                    'End If
                                    '.StrCampo1 = " TblPlu2.Ing "
                                    '.StrCampo2 = " TblPlu2.Ret "
                                    '.StrCampo3 = " TblPlu2.Vsp "
                                    '.StrCampo4 = " TblPlu2.Ige "
                                    '.StrCampo5 = " TblPlu2.Lma "
                                    '.StrCampo6 = " TblPlu2.Vac "


                                Case "Sucursal"
                                    PSucursal.BolRelacion = True
                                    'If PGrupoReporte.AGrupoRep(j).Muestra1 = True Then
                                    .StrCampoC = " TblSucursales.StrIdSucursal "
                                    .StrCampoD = " TblSucursales.StrDescripcion "
                                    'End If
                                Case "CCosto"
                                    PCCosto.BolRelacion = True
                                    'If PGrupoReporte.AGrupoRep(j).Muestra1 = True Then
                                    .StrCampoC = " TblCCosto.StrIdCCosto "
                                    .StrCampoD = " TblCCosto.StrDescripcion "
                                    'End If
                                Case "SubCCosto"
                                    PSubCCosto.BolRelacion = True
                                    'If PGrupoReporte.AGrupoRep(j).Muestra1 = True Then
                                    .StrCampoC = " TblSubCCosto.StrIdSubCCosto "
                                    .StrCampoD = " TblSubCCosto.StrDescripcion "

                                    'End If
                                Case "Fondo"
                                    RelFondo.BolRelacion = True
                                    'If PGrupoReporte.AGrupoRep(j).Muestra1 = True Then
                                    .StrCampoC = " QryAportes.StrFondo "
                                    .StrCampoD = " TblFondos.StrDescripcion "

                                    'End If
                                Case "Tipo"
                                    PTipoAportes.BolRelacion = True
                                    'If PGrupoReporte.AGrupoRep(j).Muestra1 = True Then
                                    .StrCampoC = " QryTipoAportes.Codigo "
                                    .StrCampoD = " QryTipoAportes.Descripcion "

                                    'End If
                                Case ""


                                Case Else

                            End Select
                        Case "Incapacidades"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "CCosto"
                                    PCCosto.BolRelacion = True
                                    'If PGrupoReporte.AGrupoRep(j).Muestra1 = True Then
                                    .StrCampoC = "TblCCosto.StrIdCCosto" & vbCrLf
                                    .StrCampoD = "TblCCosto.StrDescripcion" & vbCrLf
                                    'End If
                                Case "Documento"
                                    'If PGrupoReporte.AGrupoRep(j).Muestra1 = True Then
                                    .StrCampoC = "TblIncapacidades.StrDocumento" & vbCrLf
                                    .StrCampoD = "TblIncapacidades.StrDocumento" & vbCrLf
                                    .StrCampoD = "Left(TblIncapacidades.StrDocumento,0)" & vbCrLf
                                    .StrCampo1 = "TblIncapacidades.DatFechaInicial" & vbCrLf
                                    .StrCampo2 = "TblIncapacidades.DatFechaFinal" & vbCrLf
                                    'End If
                                Case "Empleado"
                                    PEmpleado.BolRelacion = True
                                    'If PGrupoReporte.AGrupoRep(j).Muestra1 = True Then
                                    .StrCampoC = "TblEmpleados.StrIdEmpleado" & vbCrLf
                                    .StrCampoD = "TblEmpleados.StrNombre" & vbCrLf

                                    'End If

                                Case "Sucursal"
                                    PSucursal.BolRelacion = True
                                    'If PGrupoReporte.AGrupoRep(j).Muestra1 = True Then
                                    .StrCampoC = "TblSucursales.StrIdSucursal" & vbCrLf
                                    .StrCampoD = "TblSucursales.StrDescripcion" & vbCrLf
                                    'End If

                                Case "SubCCosto"
                                    PSubCCosto.BolRelacion = True
                                    'If PGrupoReporte.AGrupoRep(j).Muestra1 = True Then
                                    .StrCampoC = "TblSubCCosto.StrIdSubCCosto" & vbCrLf
                                    .StrCampoD = "TblSubCCosto.StrDescripcion" & vbCrLf

                                    'End If
                                Case "Fondo"
                                    RelFondo.BolRelacion = True
                                    'If PGrupoReporte.AGrupoRep(j).Muestra1 = True Then
                                    .StrCampoC = "TblFondos.StrIdFondo" & vbCrLf
                                    .StrCampoD = "TblFondos.StrDescripcion" & vbCrLf

									'End If
								Case "Diagnostico"
									RelDiagnostico.BolRelacion = True
									'If PGrupoReporte.AGrupoRep(j).Muestra1 = True Then
									.StrCampoC = "TblDiagnosticos.StrIdDiagnostico" & vbCrLf
									.StrCampoD = "TblDiagnosticos.StrDescripcion" & vbCrLf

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
    
    Public Sub CargarComboLista(ByVal Pinforme As String)
        Select Case Pinforme

            Case "Aportes"
                ReDim Forma.GrupoReporte.ALista(5)
                Forma.GrupoReporte.ALista(0) = "Fondo"
                Forma.GrupoReporte.ALista(1) = "Empleado"
                Forma.GrupoReporte.ALista(2) = "Tipo"
                Forma.GrupoReporte.ALista(3) = "Sucursal"
                Forma.GrupoReporte.ALista(4) = "CCosto"
                Forma.GrupoReporte.ALista(5) = "SubCCosto"

            Case "Incapacidades"
				ReDim Forma.GrupoReporte.ALista(6)
                Forma.GrupoReporte.ALista(0) = "Fondo"
                Forma.GrupoReporte.ALista(1) = "Empleado"
                Forma.GrupoReporte.ALista(2) = "Documento"
                Forma.GrupoReporte.ALista(3) = "Sucursal"
                Forma.GrupoReporte.ALista(4) = "CCosto"
				Forma.GrupoReporte.ALista(5) = "SubCCosto"
				Forma.GrupoReporte.ALista(6) = "Diagnostico"





            Case Else



        End Select
    End Sub


    Private Sub ImprimirAportes(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(15) As Cl_VariablesGlobales.CamposInf

        Forma.GrupoReporte.ValidaGrupos()
        Informe.SetAnchoCampo(VCampos, 1, 80)
        Informe.SetAnchoCampo(VCampos, 2, 250)
        Informe.SetAnchoCampo(VCampos, 3, 80)
        Informe.SetAnchoCampo(VCampos, 4, 0)
        Informe.SetAnchoCampo(VCampos, 5, 0)
        Informe.SetAnchoCampo(VCampos, 6, 80)
        Informe.SetAnchoCampo(VCampos, 7, 80)
        Informe.SetAnchoCampo(VCampos, 8, 80)
        Informe.SetAnchoCampo(VCampos, 9, 80)
        Informe.SetAnchoCampo(VCampos, 10, 80)
        Informe.SetAnchoCampo(VCampos, 11, 80)
        Informe.SetAnchoCampo(VCampos, 12, 80)
        Informe.SetAnchoCampo(VCampos, 13, 80)


        StrSql = SqlAportes(Forma.GrupoReporte)







        PstrInforme = Forma.Informe.Titulo.Text '& "   " & Forma.HgiReadioGrupo1.EditValue
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
        If IntExpresado > 1 Then
            PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)
        Informe.Horizontal(True)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento" Or PGruponivel.Nivel4.CboNivel.Text = "Tipo") Then
        Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "IBC", "IBC", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "1", "ing", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "2", "Ret", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(6), "PENSION", "PENSION", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "FSP", "FSP", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "SALUD", "SALUD", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "RP", "Rp", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), "CAJA C", "Cc", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(11), "SENA", "SENA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(12), "ICBF", "ICBF", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(13), "TOTAL", "TOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoAportes(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j



        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Dim PbolNegrilla As Boolean = True
        Dim Pborde As Integer = 0
        Informe.LlenarArr(VCampos(2), "TOTALES", "TTOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(3), "IbcP", "Ibcp", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "", "es1", PintArr, PintAlto, 1, 0, 2, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "", "es2", PintArr, PintAlto, 1, 0, 2, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(6), "CotP", "Cotp", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(7), "CotFSP", "Cotfsp", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(8), "CotS", "Cots", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(9), "CotRP", "CotRp", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(10), "CotCC", "CotCC", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(11), "CotSena", "CotSena", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(12), "CotIcbf", "CotIcbf", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(13), "Total", "Total", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlAportes(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)

        StrCondicion = " Where QryAportes.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            StrCondicion = StrCondicion & " And QryAportes.IntAno = " & Cl_VariablesGlobales.AgnoActual
            StrCondicion = StrCondicion & " And QryAportes.IntMes = " & Cl_VariablesGlobales.MesActual
        Else
            StrCondicion += "And cast(left(TblCalendarioNom.datfechaInicial,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.DateTime.Date & "' AND '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf
        End If

        PEmpleado.BolRelacion = True

        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion
        Strsql = "SELECT  QryAportes.IntEmpresa" & vbCrLf
        Strsql += ",Sum(QryAportes.IntIbc) as Ibc" & vbCrLf

        Strsql += ",Sum(IntCotP) as CotP" & vbCrLf
        Strsql += ",Sum(IntApoFspSSol + IntApoFspSSub) as CotFSP" & vbCrLf
        Strsql += ",Sum(IntCotS) as CotS" & vbCrLf
        Strsql += ",Sum(IntCotRP) as CotRP" & vbCrLf
        Strsql += ",Sum(IntCotCC) as CotCC" & vbCrLf
        Strsql += ",Sum(IntCotSena) as CotSena" & vbCrLf
        Strsql += ",Sum(IntCotIcbf) as CotIcbf" & vbCrLf
        Strsql += ",Sum(IntCotP + IntApoVolCotP + IntApoVolEmpP + IntApoFspSSol + IntApoFspSSub + IntCotS + IntUpcAdic + IntCotRP + IntCotCC + IntCotSena + IntCotIcbf + IntCotEsap  + IntCotMen) as Total" & vbCrLf



        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf


        Strsql += " FROM QryAportes "
        'Strsql += " Inner Join TblCalendarioNom On TblNovedadesP.IntAno = TblCalendarioNom.IntAno and TblNovedadesP.IntPeriodo = TblCalendarioNom.IntPeriodo "
        Strsql += EvaluarRelaciones()
        Strsql += StrCondicion
        Strsql += "GROUP BY QryAportes.IntEmpresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf



        Return Strsql

    End Function
    Private Sub LlenarCamposGrupoAportes(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Documento"

            Case Else


        End Select
        Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Ibc", "Ibc" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(4), Campo(1), PintArr, PintAlto, 1, 0, 2, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), Campo(2), PintArr, PintAlto, 1, 0, 2, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(6), "CotP", "Cotp" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(7), "CotFSP", "Cotfsp" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(8), "CotS", "Cots" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(9), "CotRP", "CotRp" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(10), "CotCC", "CotCC" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(11), "CotSena", "CotSena" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(12), "CotIcbf", "CotIcbf" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(13), "Total", "Total" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)




    End Sub


    Private Sub ImprimirAportesGen(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(15) As Cl_VariablesGlobales.CamposInf

        Forma.GrupoReporte.ValidaGrupos()
        Informe.SetAnchoCampo(VCampos, 1, 80)
        Informe.SetAnchoCampo(VCampos, 2, 250)
        Informe.SetAnchoCampo(VCampos, 3, 80)
        Informe.SetAnchoCampo(VCampos, 4, 0)
        Informe.SetAnchoCampo(VCampos, 5, 0)
        Informe.SetAnchoCampo(VCampos, 6, 80)
        Informe.SetAnchoCampo(VCampos, 7, 80)
        Informe.SetAnchoCampo(VCampos, 8, 80)
        Informe.SetAnchoCampo(VCampos, 9, 80)
        Informe.SetAnchoCampo(VCampos, 10, 80)
        Informe.SetAnchoCampo(VCampos, 11, 80)
        Informe.SetAnchoCampo(VCampos, 12, 80)
        Informe.SetAnchoCampo(VCampos, 13, 80)


        StrSql = SqlAportesGen(Forma.GrupoReporte)







        PstrInforme = Forma.Informe.Titulo.Text '& "   " & Forma.HgiReadioGrupo1.EditValue
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
        If IntExpresado > 1 Then
            PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)
        Informe.Horizontal(True)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento" Or PGruponivel.Nivel4.CboNivel.Text = "Tipo") Then
        Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "IBC", "IBC", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "1", "ing", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "2", "Ret", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(6), "PENSION", "PENSION", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "FSP", "FSP", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "SALUD", "SALUD", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "RP", "Rp", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), "CAJA C", "Cc", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(11), "SENA", "SENA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(12), "ICBF", "ICBF", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(13), "TOTAL", "TOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoAportesGen(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j



        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Dim PbolNegrilla As Boolean = True
        Dim Pborde As Integer = 0
        Informe.LlenarArr(VCampos(2), "TOTALES", "TTOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(3), "IbcP", "Ibcp", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "", "es1", PintArr, PintAlto, 1, 0, 2, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "", "es2", PintArr, PintAlto, 1, 0, 2, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(6), "CotP", "Cotp", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(7), "CotFSP", "Cotfsp", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(8), "CotS", "Cots", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(9), "CotRP", "CotRp", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(10), "CotCC", "CotCC", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(11), "CotSena", "CotSena", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(12), "CotIcbf", "CotIcbf", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(13), "Total", "Total", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlAportesGen(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)

        StrCondicion = " Where TblPlu2.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            StrCondicion = StrCondicion & " And TblPlu2.IntAno = " & Cl_VariablesGlobales.AgnoActual
            StrCondicion = StrCondicion & " And TblPlu2.IntMes = " & Cl_VariablesGlobales.MesActual
        Else
            StrCondicion += "And cast(left(TblCalendarioNom.datfechaInicial,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.DateTime.Date & "' AND '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf
        End If



        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion
        Strsql = "SELECT  TblPlu2.IntEmpresa" & vbCrLf
        Strsql += ",Avg(TblPlu2.IntIbcS) as IbcP" & vbCrLf
        Strsql += ",Sum(TblPlu2.IntCotP) as CotP" & vbCrLf
        Strsql += ",Sum(TblPlu2.IntApoFspSSol + TblPlu2.IntApoFspSSub) as CotFSP" & vbCrLf
        Strsql += ",Sum(TblPlu2.IntCotS) as CotS" & vbCrLf
        Strsql += ",Sum(TblPlu2.IntCotRP) as CotRP" & vbCrLf
        Strsql += ",Sum(TblPlu2.IntCotCC) as CotCC" & vbCrLf
        Strsql += ",Sum(TblPlu2.IntCotSena) as CotSena" & vbCrLf
        Strsql += ",Sum(TblPlu2.IntCotIcbf) as CotIcbf" & vbCrLf
        Strsql += ",Sum(TblPlu2.IntCotP + TblPlu2.IntApoVolCotP + TblPlu2.IntApoVolEmpP + TblPlu2.IntApoFspSSol + TblPlu2.IntApoFspSSub + TblPlu2.IntCotS + TblPlu2.IntUpcAdic + TblPlu2.IntCotRP + TblPlu2.IntCotCC + TblPlu2.IntCotSena + TblPlu2.IntCotIcbf + TblPlu2.IntCotEsap  + TblPlu2.IntCotMen) as Total" & vbCrLf



        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf


        Strsql += " FROM TblPlu2 "
        'Strsql += " Inner Join TblCalendarioNom On TblNovedadesP.IntAno = TblCalendarioNom.IntAno and TblNovedadesP.IntPeriodo = TblCalendarioNom.IntPeriodo "
        Strsql += EvaluarRelaciones()
        Strsql += StrCondicion
        Strsql += "GROUP BY TblPlu2.IntEmpresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf



        Return Strsql

    End Function
    Private Sub LlenarCamposGrupoAportesGen(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Documento"

            Case Else


        End Select
        Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "IbcP", "Ibcp" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(4), Campo(1), PintArr, PintAlto, 1, 0, 2, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), Campo(2), PintArr, PintAlto, 1, 0, 2, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(6), "CotP", "Cotp" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(7), "CotFSP", "Cotfsp" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(8), "CotS", "Cots" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(9), "CotRP", "CotRp" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(10), "CotCC", "CotCC" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(11), "CotSena", "CotSena" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(12), "CotIcbf", "CotIcbf" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(13), "Total", "Total" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)




    End Sub

    Private Sub ImprimirIncapacidades(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(7) As Cl_VariablesGlobales.CamposInf

        Forma.GrupoReporte.ValidaGrupos()
        Informe.SetAnchoCampo(VCampos, 1, 80)
        Informe.SetAnchoCampo(VCampos, 2, 220)
        Informe.SetAnchoCampo(VCampos, 3, 100)
        Informe.SetAnchoCampo(VCampos, 4, 100)
        Informe.SetAnchoCampo(VCampos, 5, 100)
        Informe.SetAnchoCampo(VCampos, 6, 100)
        Informe.SetAnchoCampo(VCampos, 7, 100)


        StrSql = SqlIncapacidades(Forma.GrupoReporte)







        PstrInforme = Forma.Informe.Titulo.Text '& "   " & Forma.HgiReadioGrupo1.EditValue
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
        If IntExpresado > 1 Then
            PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)
        'Informe.Orientacion(True)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento" Or PGruponivel.Nivel4.CboNivel.Text = "Tipo") Then
        Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Desde", "Desde", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "Hasta", "Hasta", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "Dias", "Dias", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "Valor", "Valor", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "Saldo", "Saldo", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoIncapacidades(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j



        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Dim PbolNegrilla As Boolean = True
        Dim Pborde As Integer = 0
        Informe.LlenarArr(VCampos(2), "TOTALES", "TTOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "Dias", "Dias", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(6), "Valor", "Valor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(7), "Saldo", "Saldo", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlIncapacidades(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)

        StrCondicion = " Where TblIncapacidades.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            StrCondicion += "And year(TblIncapacidades.DatFechaInicial) = " & Cl_VariablesGlobales.AgnoActual
            StrCondicion += "And Month(TblIncapacidades.DatFechaInicial) = " & Cl_VariablesGlobales.MesActual

        Else
            StrCondicion += "And cast(left(TblIncapacidades.DatFechaInicial,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.DateTime.Date & "' AND '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf
        End If
        If Forma.ChkFiltro1.Checked Then
            StrCondicion += "And TblIncapacidades.IntSaldo <> 0"

        End If



        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion
        Strsql = "SELECT  TblIncapacidades.IntEmpresa" & vbCrLf
        Strsql += ",Sum(IntDias) as Dias" & vbCrLf
        Strsql += ",Sum(IntDiasCobro) as DiasCobro" & vbCrLf
        Strsql += ",Sum(IntValor) as Valor" & vbCrLf
        Strsql += ",Sum(IntPago) as Pago" & vbCrLf
        Strsql += ",Sum(IntSaldo) as Saldo" & vbCrLf
        'Strsql += ",Sum(IntApoFspSSol + IntApoFspSSub) as CotFSP" & vbCrLf


        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf


        Strsql += " FROM TblIncapacidades "
        'Strsql += " Inner Join TblCalendarioNom On TblNovedadesP.IntAno = TblCalendarioNom.IntAno and TblNovedadesP.IntPeriodo = TblCalendarioNom.IntPeriodo "
        Strsql += EvaluarRelaciones()
        Strsql += StrCondicion
        Strsql += "GROUP BY TblIncapacidades.IntEmpresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf



        Return Strsql

    End Function
    Private Sub LlenarCamposGrupoIncapacidades(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Documento"
                Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoFecha, False)
                Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoFecha, False)
                'Informe.LlenarArr(VCampos(4), Campo(4), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Case Else
                'Informe.LlenarArr(VCampos(3), "", PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoFecha, False)
                'Informe.LlenarArr(VCampos(4), "", PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoFecha, False)


        End Select

        Informe.LlenarArr(VCampos(5), "Dias", "Dias" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(6), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(7), "Saldo", "Saldo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)




    End Sub


End Class
