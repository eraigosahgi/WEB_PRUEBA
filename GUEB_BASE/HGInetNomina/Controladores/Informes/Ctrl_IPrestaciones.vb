Imports FworkHgi
Imports System.IO
''' <summary>
''' Clase controladora del formulario Reportes Mantenimiento
''' </summary>
''' <remarks></remarks>

Public Class Ctrl_IPrestaciones
    Public Structure Relaciones
        Dim StrRelacion As String
        Dim BolRelacion As Boolean
    End Structure
    Private Forma As FrmIPrestaciones
    Dim PintAlto As Integer
    Dim PintArr As Integer
    Dim StrCondicion As String = ""
    Dim IntExpresado As Long = 1
    Dim j As Integer
    Dim Semestre As Integer
    Dim RelEmpleado As Relaciones
    Dim PCargo As Relaciones
    Dim PSucursal As Relaciones
    Dim PCCosto As Relaciones
    Dim PSubCCosto As Relaciones
    Dim PFondo As Relaciones
    Dim PRegimenLab As Relaciones

    Sub New(ByVal _forma As FrmIPrestaciones)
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
        'Dim cmd As New Cl_EjecutarSQL(1)
        Dim Fuente As String = Cl_FuncionesBD.GetEmpresaCampoString("StrFuenteNombre")
        Dim Tamano As Double = Cl_FuncionesBD.GetEmpresaCampoDouble("StrFuenteTamano")
        Forma.GrupoReporte.GetParametros()

        Try
            'CL_FuncionesFastReport.VisualizarInformeGen(cmd.SelectSqlDataSet(sql, "TB1"), "TB1", InformesNomina.Rinforme("Planilla"), "Planilla de nomina")
            'sql = "select * from TblEmpleados"
            PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
            Select Case Forma.Informe.CboInforme.Text
                Case "Prima de Servicios"
                    ImprimirPrima(Forma.GrupoReporte, Fuente, Tamano)
                Case "Cesantias"
                    ImprimirCesantias(Forma.GrupoReporte, Fuente, Tamano)
                Case "Consolidado"
                    ImprimirConsolidado(Forma.GrupoReporte, Fuente, Tamano)
                Case "Vacaciones"
                    ImprimirVacaciones(Forma.GrupoReporte, Fuente, Tamano)
                Case "CesantiasPl"
                    ImprimirCesantiasPl(Forma.GrupoReporte, Fuente, Tamano)
                Case "Liquidacion Def"
                    ImprimirLiquidacionDef(Forma.GrupoReporte, Fuente, Tamano)
                Case Else
                    Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)



            End Select







        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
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

                        Case "Prima de Servicios"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Cargo"
                                    .StrCampoC = " TblCargos.StrIdCargo "
                                    .StrCampoD = " TblCargos.StrNombre "
                                    PCargo.BolRelacion = True
                                Case "CCosto"
                                    .StrCampoC = " TblCCosto.StrIdCCosto "
                                    .StrCampoD = " TblCCosto.StrDescripcion "
                                    PCCosto.BolRelacion = True
                                Case "Empleado"
                                    .StrCampoC = " TblEmpleados.StrIdEmpleado "
                                    .StrCampoD = " TblEmpleados.StrNombre "
                                    RelEmpleado.BolRelacion = True
                                Case "SubCCosto"
                                    .StrCampoC = " TblSubCCosto.StrIdSubCCosto "
                                    .StrCampoD = " TblSubCCosto.StrDescripcion "
                                    PSubCCosto.BolRelacion = True
                                Case "Sucursal"
                                    .StrCampoC = " TblSucursales.StrIdSucursal "
                                    .StrCampoD = " TblSucursales.StrDescripcion "
                                    PSucursal.BolRelacion = True
                                Case Else
                                    Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)
                            End Select

                        Case "Cesantias"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Cargo"
                                    .StrCampoC = " TblCargos.StrIdCargo "
                                    .StrCampoD = " TblCargos.StrNombre "
                                    PCargo.BolRelacion = True
                                Case "CCosto"
                                    .StrCampoC = " TblCCosto.StrIdCCosto "
                                    .StrCampoD = " TblCCosto.StrDescripcion "
                                    PCCosto.BolRelacion = True
                                Case "Empleado"
                                    .StrCampoC = " TblEmpleados.StrIdEmpleado "
                                    .StrCampoD = " TblEmpleados.StrNombre "
                                    RelEmpleado.BolRelacion = True
                                Case "Fondo"
                                    .StrCampoC = " TblFondos.StrIdFondo "
                                    .StrCampoD = " TblFondos.StrDescripcion "
                                    PFondo.BolRelacion = True
                                Case "SubCCosto"
                                    .StrCampoC = " TblSubCCosto.StrIdSubCCosto "
                                    .StrCampoD = " TblSubCCosto.StrDescripcion "
                                    PSubCCosto.BolRelacion = True
                                Case "Sucursal"
                                    .StrCampoC = " TblSucursales.StrIdSucursal "
                                    .StrCampoD = " TblSucursales.StrDescripcion "
                                    PSucursal.BolRelacion = True
                                Case Else
                                    Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)
                            End Select
                        Case "CesantiasPl"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Empleado"
                                    .StrCampoC = " TblEmpleados.StrIdEmpleado "
                                    .StrCampoD = " TblEmpleados.StrPApellido "
                                    .StrCampo1 = " TblEmpleados.StrSApellido "
                                    .StrCampo2 = " TblEmpleados.StrPNombre "
                                    .StrCampo3 = " TblEmpleados.StrsNombre "
                                    .StrCampo4 = " TblEmpleados.StrFondoCesantias "
                                    RelEmpleado.BolRelacion = True
                                Case "Fondo"
                                    .StrCampoC = " TblFondos.StrIdFondo "
                                    .StrCampoD = " TblFondos.StrDescripcion "
                                    PFondo.BolRelacion = True
                                Case "SubCCosto"
                                    .StrCampoC = " TblSubCCosto.StrIdSubCCosto "
                                    .StrCampoD = " TblSubCCosto.StrDescripcion "
                                    PSubCCosto.BolRelacion = True
                                Case "Sucursal"
                                    .StrCampoC = " TblSucursales.StrIdSucursal "
                                    .StrCampoD = " TblSucursales.StrDescripcion "
                                    PSucursal.BolRelacion = True
                                Case Else
                                    Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)
                            End Select

                        Case "Consolidado"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "CCosto"
                                    .StrCampoC = " TblCCosto.StrIdCCosto "
                                    .StrCampoD = " TblCCosto.StrDescripcion "
                                    PCCosto.BolRelacion = True
                                Case "Empleado"
                                    .StrCampoC = " TblEmpleados.StrIdEmpleado "
                                    .StrCampoD = " TblEmpleados.StrNombre "
                                    RelEmpleado.BolRelacion = True
                                Case "SubCCosto"
                                    .StrCampoC = " TblSubCCosto.StrIdSubCCosto "
                                    .StrCampoD = " TblSubCCosto.StrDescripcion "
                                    PSubCCosto.BolRelacion = True
                                Case "Sucursal"
                                    .StrCampoC = " TblSucursales.StrIdSucursal "
                                    .StrCampoD = " TblSucursales.StrDescripcion "
                                    PSucursal.BolRelacion = True
                                Case "Regimen"
                                    .StrCampoC = " TblRegimenLab.IntIdRegimen "
                                    .StrCampoD = " TblRegimenLab.StrDescripcion "
                                    PRegimenLab.BolRelacion = True

                                Case ""

                                Case Else
                                    Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)
                            End Select

                        Case "Vacaciones"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Cargo"
                                    .StrCampoC = " TblCargos.StrIdCargo "
                                    .StrCampoD = " TblCargos.StrNombre "
                                    PCargo.BolRelacion = True
                                Case "CCosto"
                                    .StrCampoC = " TblCCosto.StrIdCCosto "
                                    .StrCampoD = " TblCCosto.StrDescripcion "
                                    PCCosto.BolRelacion = True
                                Case "Empleado"
                                    .StrCampoC = " TblEmpleados.StrIdEmpleado "
                                    .StrCampoD = " TblEmpleados.StrNombre "
                                    RelEmpleado.BolRelacion = True
                                Case "Fondo"
                                    .StrCampoC = " TblFondos.StrIdFondo "
                                    .StrCampoD = " TblFondos.StrDescripcion "
                                    PFondo.BolRelacion = True
                                Case "SubCCosto"
                                    .StrCampoC = " TblSubCCosto.StrIdSubCCosto "
                                    .StrCampoD = " TblSubCCosto.StrDescripcion "
                                    PSubCCosto.BolRelacion = True
                                Case "Sucursal"
                                    .StrCampoC = " TblSucursales.StrIdSucursal "
                                    .StrCampoD = " TblSucursales.StrDescripcion "
                                    PSucursal.BolRelacion = True
                                Case "Periodo"
                                    .StrCampoC = " TblVacaciones.IntPeriodo "
                                    .StrCampo1 = " TblVacaciones.IntDiasCausados "
                                    .StrCampo2 = " TblVacaciones.DatFechaInicial "
                                    .StrCampo3 = " TblVacaciones.DatFechaFinal "
                                    .StrCampo4 = " TblVacaciones.IntDiasLiquidados "
                                    .StrCampo5 = " TblVacaciones.IntDiasPendientes "
                                    '.StrCampo5 = " TblVacaciones.DatFechaInicialD "

                                    RelEmpleado.BolRelacion = True
                                Case ""
                                Case Else
                                    Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)
                            End Select
                        Case "Liquidacion Def"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "CCosto"
                                    .StrCampoC = " TblCCosto.StrIdCCosto "
                                    .StrCampoD = " TblCCosto.StrDescripcion "
                                    PCCosto.BolRelacion = True
                                Case "Empleado"
                                    .StrCampoC = " TblEmpleados.StrIdEmpleado "
                                    .StrCampoD = " TblEmpleados.StrNombre "
                                    RelEmpleado.BolRelacion = True
                                Case "SubCCosto"
                                    .StrCampoC = " TblSubCCosto.StrIdSubCCosto "
                                    .StrCampoD = " TblSubCCosto.StrDescripcion "
                                    PSubCCosto.BolRelacion = True
                                Case "Sucursal"
                                    .StrCampoC = " TblSucursales.StrIdSucursal "
                                    .StrCampoD = " TblSucursales.StrDescripcion "
                                    PSucursal.BolRelacion = True
                                Case ""

                                Case Else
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
    Public Sub CargarComboLista(ByVal Pinforme As String)
        Select Case Pinforme
            Case "Prima de Servicios"
                ReDim Forma.GrupoReporte.ALista(4)
                Forma.GrupoReporte.ALista(0) = "Empleado"
                Forma.GrupoReporte.ALista(1) = "Sucursal"
                Forma.GrupoReporte.ALista(2) = "CCosto"
                Forma.GrupoReporte.ALista(3) = "SubCCosto"
                Forma.GrupoReporte.ALista(4) = "Cargo"
            Case "Cesantias", "CesantiasPl"
                ReDim Forma.GrupoReporte.ALista(5)
                Forma.GrupoReporte.ALista(0) = "Empleado"
                Forma.GrupoReporte.ALista(1) = "Sucursal"
                Forma.GrupoReporte.ALista(2) = "CCosto"
                Forma.GrupoReporte.ALista(3) = "SubCCosto"
                Forma.GrupoReporte.ALista(4) = "Cargo"
                Forma.GrupoReporte.ALista(5) = "Fondo"
            Case "Vacaciones"
                ReDim Forma.GrupoReporte.ALista(1)
                Forma.GrupoReporte.ALista(0) = "Empleado"
                Forma.GrupoReporte.ALista(1) = "Periodo"
            Case "Liquidacion Def"
                ReDim Forma.GrupoReporte.ALista(3)
                Forma.GrupoReporte.ALista(0) = "Empleado"
                Forma.GrupoReporte.ALista(1) = "Sucursal"
                Forma.GrupoReporte.ALista(2) = "CCosto"
                Forma.GrupoReporte.ALista(3) = "SubCCosto"
            Case "Consolidado"
                ReDim Forma.GrupoReporte.ALista(4)
                Forma.GrupoReporte.ALista(0) = "Empleado"
                Forma.GrupoReporte.ALista(1) = "Sucursal"
                Forma.GrupoReporte.ALista(2) = "CCosto"
                Forma.GrupoReporte.ALista(3) = "SubCCosto"
                Forma.GrupoReporte.ALista(4) = "Regimen"


            Case Else
                Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)


        End Select
    End Sub
    Private Sub SetRelaciones()
        PCargo.StrRelacion = "INNER JOIN TblCargos ON TblEmpleados.StrCargo = TblCargos.StrIdCargo" & vbCrLf
        PSucursal.StrRelacion = "INNER JOIN TblSucursales ON TblEmpleados.IntEmpresaE = TblSucursales.IntEmpresa and TblEmpleados.StrSucursal = TblSucursales.StrIdSucursal" & vbCrLf
        PCCosto.StrRelacion = "INNER JOIN TblCCosto ON TblEmpleados.IntEmpresaE = TblCCosto.IntEmpresa and TblEmpleados.StrCCosto = TblCCosto.StrIdCCosto" & vbCrLf
        PSubCCosto.StrRelacion = "INNER JOIN TblSubCCosto ON TblEmpleados.IntEmpresaE = TblSubCCosto.IntEmpresa and TblEmpleados.StrSubCCosto = TblSubCCosto.StrIdSubCCosto" & vbCrLf
        Select Case Forma.Informe.CboInforme.Text

            Case "Prima de Servicios"
				If Forma.ChkFiltro1.Checked = False
					RelEmpleado.StrRelacion = "INNER JOIN TblEmpleados ON TblPrimaSem.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
				Else
					RelEmpleado.StrRelacion = "INNER JOIN TblEmpleados ON TblPrestacionesNominaE.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
				End If
            Case "Cesantias", "CesantiasPl"
                RelEmpleado.StrRelacion = "INNER JOIN TblEmpleados ON TblCesantiasAno.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
                PFondo.StrRelacion = "INNER JOIN TblFondos ON TblEmpleados.StrFondoCesantias = TblFondos.StrIdFondo" & vbCrLf
            Case "Consolidado"
				If Forma.ChkFiltro1.Checked = False
					RelEmpleado.StrRelacion = "INNER JOIN TblEmpleados ON TblPrestaciones.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
				Else
					RelEmpleado.StrRelacion = "INNER JOIN TblEmpleados ON TblPrestacionesNominaE.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
				End If
                
                PRegimenLab.StrRelacion = "INNER JOIN TblRegimenLab ON TblEmpleados.Intregimen = TblRegimenLab.IntIdRegimen " & vbCrLf
            Case "Vacaciones"
                RelEmpleado.StrRelacion = "INNER JOIN TblEmpleados ON TblVacaciones.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
                RelEmpleado.StrRelacion += " And TblVacaciones.IntContrato =TblEmpleados.IntContratoActual" & vbCrLf
            Case "Liquidacion Def"
                RelEmpleado.StrRelacion = "INNER JOIN TblEmpleados ON TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
            Case Else
                Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)
        End Select

    End Sub
    Private Sub QuitaRelaciones()
        RelEmpleado.BolRelacion = False
        PCargo.BolRelacion = False
        PSucursal.BolRelacion = False
        PCCosto.BolRelacion = False
        PSubCCosto.BolRelacion = False
        PFondo.BolRelacion = False




    End Sub
    Private Function EvaluarRelaciones() As String
        Dim Strsql As String = ""
        If RelEmpleado.BolRelacion Then
			Strsql += RelEmpleado.StrRelacion & vbCrLf
        End If
        If PCargo.BolRelacion Then
            Strsql += PCargo.StrRelacion & vbCrLf
        End If
        If PSucursal.BolRelacion Then
            Strsql += PSucursal.StrRelacion & vbCrLf
        End If
        If PCCosto.BolRelacion Then
            Strsql += PCCosto.StrRelacion & vbCrLf
        End If
        If PSubCCosto.BolRelacion Then
            Strsql += PSubCCosto.StrRelacion & vbCrLf
        End If
        If PFondo.BolRelacion Then
            Strsql += PFondo.StrRelacion & vbCrLf
        End If

        If PRegimenLab.BolRelacion Then
            Strsql += PRegimenLab.StrRelacion & vbCrLf
        End If


        Return Strsql

    End Function


    Private Sub ImprimirPrima(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(5) As Cl_VariablesGlobales.CamposInf
        Semestre = Cl_FuncionesFecha.Intervalo(Cl_VariablesGlobales.FechaInicial, 6)

        Forma.GrupoReporte.ValidaGrupos()
        Informe.SetAnchoCampo(VCampos, 1, 100)
        Informe.SetAnchoCampo(VCampos, 2, 400)
        Informe.SetAnchoCampo(VCampos, 3, 100)
        Informe.SetAnchoCampo(VCampos, 4, 100)
        Informe.SetAnchoCampo(VCampos, 5, 100)


        StrSql = SqlPrima(Forma.GrupoReporte)




		If Forma.ChkFiltro1.Checked = False
			PstrInforme = Forma.Informe.Titulo.Text '& "   " & Forma.HgiReadioGrupo1.EditValue
		Else
			PstrInforme = Forma.Informe.Titulo.Text & " NominaE" 
		End If


        
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
		If Forma.ChkFiltro1.Checked = False
			Select Case Semestre
			Case 1
				PstrCaracteristicas = "Primer "
			Case 2
				PstrCaracteristicas = "Segundo "

			End Select

			PstrCaracteristicas += " Semestre " & " de " & Cl_VariablesGlobales.AgnoActual
		Else
			PstrCaracteristicas = "Generado para el Mes " & Cl_VariablesGlobalesNomina.gIntMes
		End If
       
        If IntExpresado > 1 Then
            PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn1.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento" Or PGruponivel.Nivel4.CboNivel.Text = "Tipo") Then
        Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(3), "DIAS", "DIAS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "BASE", "BASE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "VALOR", "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoPrima(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j


        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Empleados", "Empleados", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "Base", "Base", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(5), "Valor", "Valor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlPrima(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        RelEmpleado.BolRelacion = True

		If Forma.ChkFiltro1.Checked = False

			StrCondicion = "Where TblPrimaSem.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrCondicion += "And TblPrimaSem.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			StrCondicion += "And TblPrimaSem.Intsemestre = " & Semestre & vbCrLf

			StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion
			Strsql = "SELECT  TblPrimaSem.IntAno" & vbCrLf
			'Strsql = Strsql & ",Min(TblPrimaSem.StrEmpleado) as Empleados" & vbCrLf
			Strsql += ",Sum(TblPrimaSem.IntDias) as Dias" & vbCrLf
			Strsql += ",Sum(TblPrimaSem.IntSalario) as Base" & vbCrLf
			Strsql += ",Sum(TblPrimaSem.IntValor) as Valor" & vbCrLf
			Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
			Strsql += "FROM TblPrimaSem " & vbCrLf

			Strsql += EvaluarRelaciones()
			Strsql += StrCondicion & vbCrLf
			Strsql += "GROUP BY TblPrimaSem.IntAno" & vbCrLf
			Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
		
		Else
			
			StrCondicion = "Where TblPrestacionesNominaE.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			StrCondicion += "And TblPrestacionesNominaE.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			StrCondicion += "And TblPrestacionesNominaE.IntMes = " & Cl_VariablesGlobalesNomina.gIntMes & vbCrLf

			StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion
			Strsql = "SELECT  TblPrestacionesNominaE.IntAno" & vbCrLf
			'Strsql = Strsql & ",Min(TblPrimaSem.StrEmpleado) as Empleados" & vbCrLf
			Strsql += ",Sum(TblPrestacionesNominaE.IntPrimaDias) as Dias" & vbCrLf
			Strsql += ",Sum(TblPrestacionesNominaE.IntSalario) as Base" & vbCrLf
			Strsql += ",Sum(TblPrestacionesNominaE.IntPrimaValor) as Valor" & vbCrLf
			Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
			Strsql += "FROM TblPrestacionesNominaE " & vbCrLf

			Strsql += EvaluarRelaciones()
			Strsql += StrCondicion & vbCrLf
			Strsql += "GROUP BY TblPrestacionesNominaE.IntAno" & vbCrLf
			Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf

		End If

        Return Strsql

    End Function
    Private Sub LlenarCamposGrupoPrima(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Empleado"
                Informe.LlenarArr(VCampos(3), "Dias", "Dias" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Case Else
                Informe.LlenarArr(VCampos(3), "Empleados", "Empleados" & PintNivel, PintArr, PintAlto, 1, 1, 1, 5, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        End Select
        Informe.LlenarArr(VCampos(1), StrCodigo, StrCodigo & PintNivel, PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), StrDescripcion, StrDescripcion & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(4), "Base", "Base" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(5), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)




    End Sub



    Private Sub ImprimirCesantias(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(25) As Cl_VariablesGlobales.CamposInf
        Semestre = Cl_FuncionesFecha.Intervalo(Cl_VariablesGlobales.FechaInicial, 6)

        Forma.GrupoReporte.ValidaGrupos()
        Informe.SetAnchoCampo(VCampos, 1, 80)
        Informe.SetAnchoCampo(VCampos, 2, 180)
        Informe.SetAnchoCampo(VCampos, 3, 40)
        Informe.SetAnchoCampo(VCampos, 4, 60)
        Informe.SetAnchoCampo(VCampos, 5, 80)
        Informe.SetAnchoCampo(VCampos, 6, 70)
        Informe.SetAnchoCampo(VCampos, 7, 110)
        Informe.SetAnchoCampo(VCampos, 8, 110)
        Informe.SetAnchoCampo(VCampos, 9, 70)
        Informe.SetAnchoCampo(VCampos, 10, 100)
        Informe.SetAnchoCampo(VCampos, 11, 80)
        Informe.SetAnchoCampo(VCampos, 12, 140)
        Informe.SetAnchoCampo(VCampos, 21, 140)
        Informe.SetAnchoCampo(VCampos, 22, 190)
        Informe.SetAnchoCampo(VCampos, 23, 200)
        Informe.SetAnchoCampo(VCampos, 24, 190)
        Informe.SetAnchoCampo(VCampos, 25, 0)

        StrSql = SqlCesantias(Forma.GrupoReporte)

        PstrInforme = Forma.Informe.Titulo.Text '& "   " & Forma.HgiReadioGrupo1.EditValue
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text

        PstrCaracteristicas = "Año " & Cl_VariablesGlobales.AgnoActual
        If IntExpresado > 1 Then
            PstrCaracteristicas += "  Expresado en  " & Forma.ExpresadoEn1.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82

        Informe.LlenarArr(VCampos(23), "CESANTIAS AÑO", "CESANTIAS AÑO", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, 29, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(24), "CESANTIAS ANTICIPADA", "CESANTIAS ANTICIPADA", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, 29, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        PintArr = PintArr + 15

        'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento" Or PGruponivel.Nivel4.CboNivel.Text = "Tipo") Then
        Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "DIAS", "DIAS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "BASE", "BASE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "CESANTIAS", "CESANTIAS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "INTERESES", "INTERESES", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "CESANTIAS ANT", "CESANTIAS ANT", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "INTERESES ANT", "INTERESES ANT", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "PAGO", "PAGO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoCesantias(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j



        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", "TOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Empleados", "Empleados", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "Base", "Base", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(5), "Valor", "Valor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(6), "Intereses", "Intereses", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(7), "cesantiasAnt", "cesantiasAnt", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(8), "intersesAnt", "intersesAnt", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(9), "Pago", "Pago", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlCesantias(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        RelEmpleado.BolRelacion = True

        StrCondicion = "Where TblCesantiasAno.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrCondicion += "And TblCesantiasAno.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf

        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion
        Strsql = "SELECT  TblCesantiasAno.IntAno" & vbCrLf
        'Strsql = Strsql & ",(TblCesantiasAno.StrEmpleado) as Empleados" & vbCrLf
        Strsql = Strsql & ",Sum(TblCesantiasAno.IntDiasLab) as Dias" & vbCrLf
        Strsql = Strsql & ",Sum(TblCesantiasAno.IntSalario) as Base" & vbCrLf
        Strsql = Strsql & ",Sum(TblCesantiasAno.IntValor) as Valor" & vbCrLf
        Strsql = Strsql & ",Sum(TblCesantiasAno.IntIntereses) as Intereses" & vbCrLf
        Strsql = Strsql & ",Sum(TblCesantiasAno.IntPago) as Pago" & vbCrLf
        Strsql = Strsql & ",Sum(TblCesantiasAno.IntInteresesAnt)as intersesAnt" & vbCrLf
        Strsql = Strsql & ",Sum(TblCesantiasAno.IntCesantiasAnt) as cesantiasAnt" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql = Strsql & " FROM TblCesantiasAno " & vbCrLf
        Strsql = Strsql & EvaluarRelaciones()
        Strsql = Strsql & StrCondicion & vbCrLf
        Strsql = Strsql & " GROUP BY TblCesantiasAno.IntAno" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf

        Return Strsql

    End Function
    Private Sub LlenarCamposGrupoCesantias(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Empleado"
                Informe.LlenarArr(VCampos(3), "Dias", "Dias" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Case Else
                Informe.LlenarArr(VCampos(3), "Empleados", "Empleados" & PintNivel, PintArr, PintAlto, 1, 1, 1, 5, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        End Select
        Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(4), "Base", "Base" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(5), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(6), "Intereses", "Intereses" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(7), "cesantiasAnt", "cesantiasAnt" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(8), "intersesAnt", "intersesAnt" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(9), "Pago", "Pago" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)




    End Sub

    Private Sub ImprimirCesantiasPl(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(10) As Cl_VariablesGlobales.CamposInf
        Semestre = Cl_FuncionesFecha.Intervalo(Cl_VariablesGlobales.FechaInicial, 6)

        Forma.GrupoReporte.ValidaGrupos()

        Informe.SetAnchoCampo(VCampos, 1, 50)
        Informe.SetAnchoCampo(VCampos, 2, 80)
        Informe.SetAnchoCampo(VCampos, 3, 80)
        Informe.SetAnchoCampo(VCampos, 4, 80)
        Informe.SetAnchoCampo(VCampos, 5, 80)
        Informe.SetAnchoCampo(VCampos, 6, 80)
        Informe.SetAnchoCampo(VCampos, 7, 80)
        Informe.SetAnchoCampo(VCampos, 8, 80)
        Informe.SetAnchoCampo(VCampos, 9, 80)
        Informe.SetAnchoCampo(VCampos, 10, 80)


        StrSql = SqlCesantiasPl(Forma.GrupoReporte)







        PstrInforme = Forma.Informe.Titulo.Text '& "   " & Forma.HgiReadioGrupo1.EditValue
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text

        PstrCaracteristicas = "Año " & Cl_VariablesGlobales.AgnoActual
        If IntExpresado > 1 Then
            PstrCaracteristicas += "  Expresado en  " & Forma.ExpresadoEn1.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento" Or PGruponivel.Nivel4.CboNivel.Text = "Tipo") Then
        Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(3), "DIAS", "DIAS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "BASE", "BASE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "CESANTIAS", "CESANTIAS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "INTERESES", "INTERESES", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoCesantiasPl(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j



        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", "TOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Empleados", "Empleados", PintArr, PintAlto, 1, 1, 1, 5, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "Base", "Base", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(10), "Valor", "Valor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlCesantiasPl(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        RelEmpleado.BolRelacion = True

        StrCondicion = " Where TblCesantiasAno.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf

        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion
        Strsql = "SELECT  TblCesantiasAno.IntAno" & vbCrLf
        'Strsql = Strsql & ",(TblCesantiasAno.StrEmpleado) as Empleados" & vbCrLf
        Strsql = Strsql & ",Sum(TblCesantiasAno.IntDiasLab) as Dias" & vbCrLf
        Strsql = Strsql & ",Sum(TblCesantiasAno.IntSalario) as Base" & vbCrLf
        Strsql = Strsql & ",Sum(TblCesantiasAno.IntValor) as Valor" & vbCrLf
        Strsql = Strsql & ",Sum(TblCesantiasAno.IntIntereses) as Intereses" & vbCrLf

        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf


        Strsql = Strsql & " FROM TblCesantiasAno " & vbCrLf

        Strsql = Strsql & EvaluarRelaciones()
        Strsql = Strsql & StrCondicion & vbCrLf
        Strsql = Strsql & " GROUP BY TblCesantiasAno.IntAno" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf



        Return Strsql

    End Function
    Private Sub LlenarCamposGrupoCesantiasPl(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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

        Informe.LlenarArr(VCampos(1), "cc", "cc" & PintNivel, PintArr, PintAlto, 0, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), StrCodigo, PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), Campo(3), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), Campo(4), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "Dias", "Dias" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "#", False)
        Informe.LlenarArr(VCampos(9), "Base", "Base" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "#", False)
        Informe.LlenarArr(VCampos(10), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "#", False)
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)




    End Sub




    Private Sub ImprimirVacaciones(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(13) As Cl_VariablesGlobales.CamposInf

        Forma.GrupoReporte.ValidaGrupos()
        Informe.SetAnchoCampo(VCampos, 1, 100)
        Informe.SetAnchoCampo(VCampos, 2, 270)
        Informe.SetAnchoCampo(VCampos, 3, 70)
        Informe.SetAnchoCampo(VCampos, 4, 60)
        Informe.SetAnchoCampo(VCampos, 5, 60)
        Informe.SetAnchoCampo(VCampos, 6, 70)
        Informe.SetAnchoCampo(VCampos, 7, 60)
        Informe.SetAnchoCampo(VCampos, 8, 60)
        Informe.SetAnchoCampo(VCampos, 9, 80)

        Informe.SetAnchoCampo(VCampos, 10, 70)
        Informe.SetAnchoCampo(VCampos, 11, 80)
        Informe.SetAnchoCampo(VCampos, 11, 70)
        Informe.SetAnchoCampo(VCampos, 12, 80)







        StrSql = SqlVacaciones(Forma.GrupoReporte)







        PstrInforme = Forma.Informe.Titulo.Text '& "   " & Forma.HgiReadioGrupo1.EditValue
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text

        PstrCaracteristicas = "Año " & Cl_VariablesGlobales.AgnoActual
        If IntExpresado > 1 Then
            PstrCaracteristicas += "  Expresado en  " & Forma.ExpresadoEn1.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)
        Informe.Horizontal(True)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento" Or PGruponivel.Nivel4.CboNivel.Text = "Tipo") Then
        Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(3), "CAUSADOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "DESDE", "DESDE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "HASTA", "HASTA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(6), "DISF", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "DESDE", "DESDEd", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "HASTA", "HASTAd", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "VALOR", "VALORD", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(10), "COMP", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(11), "VALOR", "VALORC", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(12), "PEND", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)





        'Informe.LlenarArr(VCampos(6), "LIQUID", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(7), "PENDIENTES", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoVacaciones(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j


        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Empleados", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(4), "Base", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(9), "ValorD", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)



        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlVacaciones(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        RelEmpleado.BolRelacion = True

        StrCondicion = "Where TblEmpleados.IntEstado = 1" & vbCrLf
        StrCondicion += "And TblVacaciones.IntContrato = TblEmpleados.IntContratoActual" & vbCrLf
        'StrCondicion = "And TblEmpleadosContratos.IntEstado = 1" & vbCrLf
		'StrCondicion = "Where TblEmpleados.IntEstado = 1" & vbCrLf

		If Forma.CboColumna1.EditValue = "Disfrute" Then
			If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
				StrCondicion += "And cast(left(TblVacacionesDet.DatFechaInicialD,11) as datetime) BETWEEN '" & Cl_VariablesGlobales.FechaInicial & "' AND '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
			Else

				StrCondicion += "And cast(left(TblVacacionesDet.DatFechaInicialD,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.DateTime.Date & "' AND '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf
			End If
		Else
			If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
				StrCondicion += "And cast(left(TblVacaciones.DatFechaInicial,11) as datetime) BETWEEN '" & Cl_VariablesGlobales.FechaInicial & "' AND '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
			Else

				StrCondicion += "And cast(left(TblVacaciones.DatFechaInicial,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.DateTime.Date & "' AND '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf
			End If
		End If


        If Forma.ChkFiltro1.Checked Then

            StrCondicion += "And TblVacaciones.IntDiasPendientes > 0" & vbCrLf
        End If
        If Forma.ChkFiltro2.Checked Then

            StrCondicion += "And TblVacacionesDet.IntDiasDisfrutados > 0" & vbCrLf
        End If



        StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf
        Strsql = "SELECT  TblVacaciones.StrEmpleado" & vbCrLf
        Strsql += ",TblVacaciones.IntDiasCausados as DiasCausados" & vbCrLf
        Strsql += ",(TblVacaciones.IntDiasLiquidados) as DiasLiquidados" & vbCrLf
        Strsql += ",(TblVacaciones.IntDiasPendientes) as DiasPendientes" & vbCrLf
        Strsql += ",(TblVacacionesDet.IntDiasDisfrutados) as DiasDisfrutados" & vbCrLf
        Strsql += ",(TblVacacionesDet.DatFechaInicialD) as FechaInicialD" & vbCrLf
        Strsql += ",(TblVacacionesDet.DatFechaFinalD) as FechaFinalD" & vbCrLf
        Strsql += ",(TblVacacionesDet.IntValorDis) as ValorD" & vbCrLf
        Strsql += ",(TblVacacionesDet.IntDiasCompensados) as DiasCompensados" & vbCrLf
        Strsql += ",(TblVacacionesDet.IntValorCom) as Valorc" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblVacaciones " & vbCrLf
        'Strsql += "INNER Join TblEmpleados On TblVacaciones.StrEmpleado = TblEmpleados.StrIdEmpleado" & vbCrLf
        Strsql += "Left Join TblVacacionesDet On TblVacaciones.StrEmpleado = TblVacacionesDet.StrEmpleado And TblVacaciones.IntContrato = TblVacacionesDet.IntContrato and TblVacaciones.IntPeriodo = TblVacacionesDet.IntPeriodo" & vbCrLf
        'Strsql += "Left Join TblEmpleadosContratos On TblVacaciones.StrEmpleado = TblEmpleadosContratos.StrEmpleado And TblVacaciones.IntContrato = TblVacacionesDet.IntContrato" & vbCrLf

        Strsql += EvaluarRelaciones()
        Strsql += StrCondicion & vbCrLf
        'Strsql += "GROUP BY TblVacaciones.StrEmpleado" & vbCrLf
        ''Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf



        Return Strsql

    End Function

    Private Sub LlenarCamposGrupoVacaciones(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
        Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(3), "DiasCausados", PintArr, PintAlto, 1, 1, 1, 3, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)



        Select Case StrCampo
            Case "Periodo"


                Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(7), "FechaInicialD", "FechaInicialD" & PintNivel, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(8), "FechaFinalD", "FechaFinalD" & PintNivel, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

                Informe.LlenarArr(VCampos(12), "DiasPendientes", PintArr, PintAlto, 1, 1, 1, 4, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)




            Case Else


        End Select
        Informe.LlenarArr(VCampos(6), "DiasDisfrutados", PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(9), "ValorD", "ValorD" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(10), "DiasCompensados", PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(11), "ValorC", "ValorC" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)






        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)




    End Sub

    Private Sub ImprimirLiquidacionDef(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(12) As Cl_VariablesGlobales.CamposInf

        Forma.GrupoReporte.ValidaGrupos()
        Informe.SetAnchoCampo(VCampos, 1, 80)
        Informe.SetAnchoCampo(VCampos, 2, 150)
        Informe.SetAnchoCampo(VCampos, 3, 80)
        Informe.SetAnchoCampo(VCampos, 4, 80)
        Informe.SetAnchoCampo(VCampos, 5, 80)
        Informe.SetAnchoCampo(VCampos, 6, 80)
        Informe.SetAnchoCampo(VCampos, 7, 80)
        Informe.SetAnchoCampo(VCampos, 8, 80)
        Informe.SetAnchoCampo(VCampos, 9, 80)
        Informe.SetAnchoCampo(VCampos, 10, 80)
        Informe.SetAnchoCampo(VCampos, 11, 80)
        Informe.SetAnchoCampo(VCampos, 12, 100)






        StrSql = SqlLiquidacionDef(Forma.GrupoReporte)







        PstrInforme = Forma.Informe.Titulo.Text '& "   " & Forma.HgiReadioGrupo1.EditValue

        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
            PstrCaracteristicas += " Entre " & Cl_VariablesGlobales.FechaInicial & "  y " & Cl_VariablesGlobales.FechaFinal
        Else
            PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
        End If




        If IntExpresado > 1 Then
            PstrCaracteristicas += "  Expresado en  " & Forma.ExpresadoEn1.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)
        Informe.Horizontal(True)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento" Or PGruponivel.Nivel4.CboNivel.Text = "Tipo") Then
        Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(3), "CESANTIAS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "INTERESES", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "PRIMA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "VACACIONES", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "INDEMN", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "CESANT", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "INTANT", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), "OTROS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(11), "DEDUCC", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(12), "TOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoLiquidacionDef(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j


        Array.Resize(Informe.ACampos, 0)
        Dim PBolNegrilla As Boolean = True
        Dim PBorde As Integer = 0
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        'Informe.LlenarArr(VCampos(3), "Cesantias", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

        Informe.LlenarArr(VCampos(3), "Cesantias", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(4), "IntCesantias", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(5), "Prima", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(6), "Vacaciones", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

        Informe.LlenarArr(VCampos(7), "Indemnizacion", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(8), "CesantiasAnt", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(9), "IntCesantiasAnt", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(10), "OtrosPagos", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

        Informe.LlenarArr(VCampos(11), "Deducciones", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(12), "Pago", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlLiquidacionDef(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        RelEmpleado.BolRelacion = True

        StrCondicion = " Where TblEmpleados.IntEstado = TblEmpleados.IntEstado" & vbCrLf
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            'StrCondicion += "And TblLiquidacion.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            'StrCondicion += "And TblLiquidacion.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            StrCondicion += "And cast(left(TblEmpleadosContratos.DatfecRetiro,11) as datetime) BETWEEN '" & Cl_VariablesGlobales.FechaInicial & "' AND '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
        Else
            StrCondicion += "And cast(left(TblEmpleadosContratos.DatfecRetiro,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.DateTime.Date & "' AND '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf
        End If


        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion
        Strsql = "SELECT  TblEmpleadosContratos.StrEmpleado" & vbCrLf
        Strsql += ",Sum(TblEmpleadosContratos.IntLiqCesantias) as Cesantias" & vbCrLf
        Strsql += ",Sum(TblEmpleadosContratos.IntLiqIntCesantias) as IntCesantias" & vbCrLf
        Strsql += ",Sum(TblEmpleadosContratos.IntLiqPrima) as Prima" & vbCrLf
        Strsql += ",Sum(TblEmpleadosContratos.IntLiqVacaciones) as Vacaciones" & vbCrLf
        Strsql += ",Sum(TblEmpleadosContratos.IntLiqIndemnizacion) as Indemnizacion" & vbCrLf
        Strsql += ",Sum(TblEmpleadosContratos.IntLiqCesantiasAnt) as CesantiasAnt" & vbCrLf
        Strsql += ",Sum(TblEmpleadosContratos.IntLiqIntCesantiasAnt) as IntCesantiasAnt" & vbCrLf
        Strsql += ",Sum(TblEmpleadosContratos.IntLiqOtrosPagos) as OtrosPagos" & vbCrLf
        Strsql += ",Sum(TblEmpleadosContratos.IntLiqDeducciones) as Deducciones" & vbCrLf
        Strsql += ",Sum(TblEmpleadosContratos.IntLiqPago) as Pago" & vbCrLf




        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf


        Strsql = Strsql & " FROM TblEmpleadosContratos " & vbCrLf

        Strsql = Strsql & EvaluarRelaciones()
        Strsql = Strsql & StrCondicion & vbCrLf
        Strsql = Strsql & " GROUP BY TblEmpleadosContratos.StrEmpleado" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf



        Return Strsql

    End Function
    Private Sub LlenarCamposGrupoLiquidacionDef(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
        Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(3), "Cesantias", "Cesantias" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(4), "IntCesantias", "IntCesantias" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(5), "Prima", "Prima" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(6), "Vacaciones", "Vacaciones" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(7), "Indemnizacion", "Indemnizacion" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(8), "CesantiasAnt", "CesantiasAnt" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(9), "IntCesantiasAnt", "IntCesantiasAnt" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(10), "OtrosPagos", "OtrosPagos" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

        Informe.LlenarArr(VCampos(11), "Deducciones", "Deducciones" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(12), "Pago", "Pago" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)



        Select Case StrCampo
            Case "Periodo"
                Informe.LlenarArr(VCampos(4), Campo(2) & PintNivel, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(5), Campo(3) & PintNivel, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Case Else
        End Select




        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)




    End Sub



    Private Sub ImprimirConsolidado(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(25) As Cl_VariablesGlobales.CamposInf

        Forma.GrupoReporte.ValidaGrupos()
        Informe.SetAnchoCampo(VCampos, 1, 80)
        Informe.SetAnchoCampo(VCampos, 2, 180)
        Informe.SetAnchoCampo(VCampos, 3, 50)
        Informe.SetAnchoCampo(VCampos, 4, 50)
        Informe.SetAnchoCampo(VCampos, 5, 80)
        Informe.SetAnchoCampo(VCampos, 6, 80)
        Informe.SetAnchoCampo(VCampos, 7, 50)
        Informe.SetAnchoCampo(VCampos, 8, 50)
        Informe.SetAnchoCampo(VCampos, 9, 80)
        Informe.SetAnchoCampo(VCampos, 10, 100)
        Informe.SetAnchoCampo(VCampos, 11, 80)
        Informe.SetAnchoCampo(VCampos, 12, 100)

        Informe.SetAnchoCampo(VCampos, 21, 260)
        Informe.SetAnchoCampo(VCampos, 22, 0)
        Informe.SetAnchoCampo(VCampos, 23, 260)
        Informe.SetAnchoCampo(VCampos, 24, 180)
        Informe.SetAnchoCampo(VCampos, 25, 130)

		If Forma.ChkFiltro1.Checked = False
			CL_FuncionesNomina.GeneraConsolidadoPrestaciones(Forma.Intervalo.FechaI.EditValue)
		End If
        






        StrSql = SqlConsolidado(Forma.GrupoReporte)





		If Forma.ChkFiltro1.Checked = False

			PstrInforme = Forma.Informe.Titulo.Text '& "   " & Forma.HgiReadioGrupo1.EditValue
		Else
			PstrInforme = Forma.Informe.Titulo.Text & " PRESTACIONES NOMINAE" 

		End If

        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
            PstrCaracteristicas += " Entre " & Cl_VariablesGlobales.FechaInicial & "  y " & Cl_VariablesGlobales.FechaFinal
        Else
            'PstrCaracteristicas = "Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
			PstrCaracteristicas = "Entre " & Cl_FuncionesFecha.Ano4(Forma.Intervalo.FechaI.Text) & "-01-01" & "  y " & Forma.Intervalo.FechaF.Text
        End If




        If IntExpresado > 1 Then
            PstrCaracteristicas += "  Expresado en  " & Forma.ExpresadoEn1.Text
        End If
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)
        'Informe.Horizontal(False)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82



        Informe.LlenarArr(VCampos(23), "CESANTIAS", "CESANTIAS", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, 29, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(24), "VACACIONES", "VACACIONES", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, 29, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(25), "PRIMA", "PRIMA", PintArr, PintAlto, 0, 0, 2, 0, PFuente, PTamano, True, 29, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        PintArr = PintArr + 15
        'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento" Or PGruponivel.Nivel4.CboNivel.Text = "Tipo") Then
        Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(3), "D BASE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "DIAS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "VALOR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "INTERESES", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "D BASE", "DIAS BASEV", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "DIAS", "DIASV", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "VALOR", "VALORV", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), "TOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        
        
        
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoConsolidado(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j


        Array.Resize(Informe.ACampos, 0)
        Dim PBolNegrilla As Boolean = True
        Dim PBorde As Integer = 0
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        'Informe.LlenarArr(VCampos(3), "Cesantias", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

        'Informe.LlenarArr(VCampos(3), "CesantiasDiasBase", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        'Informe.LlenarArr(VCampos(4), "CesantiasDias", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(5), "CesantiasValor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(6), "CesantiasIntereses", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

        Informe.LlenarArr(VCampos(9), "VacacionesValor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(10), "Total", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlConsolidado(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        RelEmpleado.BolRelacion = True

        StrCondicion = " Where TblEmpleados.IntEstado = TblEmpleados.IntEstado" & vbCrLf
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            'StrCondicion += "And cast(left(TblEmpleadosContratos.DatfecRetiro,11) as datetime) BETWEEN '" & Cl_VariablesGlobales.FechaInicial & "' AND '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
        Else
            'StrCondicion += "And cast(left(TblEmpleadosContratos.DatfecRetiro,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.DateTime.Date & "' AND '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf
        End If


        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion

		If Forma.ChkFiltro1.Checked = False
			Strsql = "SELECT  TblPrestaciones.StrEmpleado" & vbCrLf
			Strsql += ",Sum(TblPrestaciones.IntCesantiasDiasBase) as CesantiasDiasBase" & vbCrLf
			Strsql += ",Sum(TblPrestaciones.IntCesantiasDias) as CesantiasDias" & vbCrLf
			Strsql += ",Sum(TblPrestaciones.IntCesantiasValor) as CesantiasValor" & vbCrLf
			Strsql += ",Sum(TblPrestaciones.IntCesantiasIntereses) as CesantiasIntereses" & vbCrLf

			Strsql += ",Sum(TblPrestaciones.IntVacacionesDiasBase) as VacacionesDiasBase" & vbCrLf
			Strsql += ",Sum(TblPrestaciones.IntVacacionesDias) as VacacionesDias" & vbCrLf
			Strsql += ",Sum(TblPrestaciones.IntVacacionesValor) as VacacionesValor" & vbCrLf
			Strsql += ",Sum(TblPrestaciones.IntCesantiasValor + TblPrestaciones.IntCesantiasIntereses + TblPrestaciones.IntVacacionesValor) as Total" & vbCrLf
			Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf


			Strsql = Strsql & " FROM TblPrestaciones" & vbCrLf

			Strsql = Strsql & EvaluarRelaciones()
			Strsql = Strsql & StrCondicion & vbCrLf
			Strsql = Strsql & " GROUP BY TblPrestaciones.StrEmpleado" & vbCrLf
		Else
			
			Strsql = "SELECT  TblPrestacionesNominaE.StrEmpleado" & vbCrLf
			Strsql += ",Sum(TblPrestacionesNominaE.IntCesantiasDiasBase) as CesantiasDiasBase" & vbCrLf
			Strsql += ",Sum(TblPrestacionesNominaE.IntCesantiasDias) as CesantiasDias" & vbCrLf
			Strsql += ",Sum(TblPrestacionesNominaE.IntCesantiasValor) as CesantiasValor" & vbCrLf
			Strsql += ",Sum(TblPrestacionesNominaE.IntCesantiasIntereses) as CesantiasIntereses" & vbCrLf

			Strsql += ",Sum(TblPrestacionesNominaE.IntVacacionesDiasBase) as VacacionesDiasBase" & vbCrLf
			Strsql += ",Sum(TblPrestacionesNominaE.IntVacacionesDias) as VacacionesDias" & vbCrLf
			Strsql += ",Sum(TblPrestacionesNominaE.IntVacacionesValor) as VacacionesValor" & vbCrLf
			Strsql += ",Sum(TblPrestacionesNominaE.IntCesantiasValor + TblPrestacionesNominaE.IntCesantiasIntereses + TblPrestacionesNominaE.IntVacacionesValor) as Total" & vbCrLf
			Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf


			Strsql = Strsql & " FROM TblPrestacionesNominaE" & vbCrLf

			Strsql = Strsql & EvaluarRelaciones()
			Strsql = Strsql & StrCondicion & vbCrLf
			Strsql += "And TblPrestacionesNominaE.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
			Strsql += "And TblPrestacionesNominaE.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
			Strsql += "And TblPrestacionesNominaE.IntMes = " & Cl_VariablesGlobalesNomina.gIntMes & vbCrLf
			Strsql = Strsql & " GROUP BY TblPrestacionesNominaE.StrEmpleado" & vbCrLf

		End If

       

       
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf



        Return Strsql

    End Function
    Private Sub LlenarCamposGrupoConsolidado(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
        Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(3), "CesantiasDiasBase", "CesantiasDiasBase" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(4), "CesantiasDias", "CesantiasDias" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(5), "CesantiasValor", "CesantiasValor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(6), "CesantiasIntereses", "CesantiasIntereses" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(7), "VacacionesDiasBase", "VacacionesDiasBase" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(8), "VacacionesDias", "VacacionesDias" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(9), "VacacionesValor", "VacacionesValor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
    
        Informe.LlenarArr(VCampos(10), "Total", "Total" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)




        Select Case StrCampo
            Case "Periodo"
                Informe.LlenarArr(VCampos(4), Campo(2) & PintNivel, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(5), Campo(3) & PintNivel, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Case Else
        End Select




        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)




    End Sub
    

End Class
