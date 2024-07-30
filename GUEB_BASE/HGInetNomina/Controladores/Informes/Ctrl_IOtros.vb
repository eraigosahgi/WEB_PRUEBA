Imports FworkHgi
Imports System.IO
Imports DevExpress.XtraReports.UI
Imports System.Threading

''' <summary>
''' Clase controladora del formulario Reportes Mantenimiento
''' </summary>
''' <remarks></remarks>

Public Class Ctrl_IOtros
    Public Structure Relaciones
        Dim StrRelacion As String
        Dim BolRelacion As Boolean
    End Structure
    Private Forma As FrmIOtros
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
    Dim PFondo1 As Relaciones
    Dim PTipoAportes As Relaciones




    Sub New(ByVal _forma As FrmIOtros)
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
                Case "Contratos"
                    ImprimirContratos(Forma.GrupoReporte, Fuente, Tamano)
                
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
        If PFondo1.BolRelacion Then
            Strsql = Strsql & PFondo1.StrRelacion
        End If
        If PTipoAportes.BolRelacion Then
            Strsql = Strsql & PTipoAportes.StrRelacion
        End If
        Return Strsql

    End Function
    Private Sub SetRelaciones()
        PSucursal.StrRelacion = " INNER JOIN TblSucursales ON TblEmpleados.IntEmpresaE= TblSucursales.IntEmpresa and TblEmpleados.StrSucursal = TblSucursales.StrIdSucursal "
        PCCosto.StrRelacion = " INNER JOIN TblCCosto ON TblEmpleados.IntEmpresaE = TblCCosto.IntEmpresa  and TblEmpleados.StrCCosto = TblCCosto.StrIdCCosto "
        PSubCCosto.StrRelacion = " INNER JOIN TblSubCCosto ON TblEmpleados.IntEmpresaE = TblSubCCosto.IntEmpresa and TblEmpleados.StrSubCCosto = TblSubCCosto.StrIdSubCCosto "
        PCargo.StrRelacion = " INNER JOIN TblCargos ON TblEmpleados.StrCargo = TblCargos.StrIdCargo "
        Select Case Forma.Informe.CboInforme.Text
            Case "Contratos"
                PEmpleado.StrRelacion = " INNER JOIN TblEmpleados ON TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado "
            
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
                        Case "Contratos"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Empleado"
                                    PEmpleado.BolRelacion = True
                                    'If PGrupoReporte.AGrupoRep(j).Muestra1 = True Then
                                    .StrCampoC = " TblEmpleados.StrIdEmpleado "
                                    .StrCampoD = " TblEmpleados.StrNombre "
                                    .StrCampo1 = " TblEmpleadosContratos.IntContrato "
                                    .StrCampo2 = " TblEmpleadosContratos.IntTipoContrato "
                                    .StrCampo3 = " TblEmpleadosContratos.DatFecIngreso "
                                    .StrCampo4 = " TblEmpleadosContratos.DatVenceContrato "
                                    .StrCampo5 = " TblEmpleadosContratos.DatFecRetiro "
                                    'End If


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
                                Case "Contrato"
                                    'If PGrupoReporte.AGrupoRep(j).Muestra1 = True Then
                                    .StrCampoC = " TblEmpleadosContratos.IntContrato "
                                    .StrCampoD = " TblEmpleadosContratos.IntContrato "

                                    'End If
                                Case "Tipo"
                                    'If PGrupoReporte.AGrupoRep(j).Muestra1 = True Then
                                    .StrCampoC = " TblEmpleadosContratos.IntTipoContrato "
                                    .StrCampoD = " TblEmpleadosContratos.IntTipoContrato "

                                    'End If

                                Case ""


                                Case Else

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

            Case "Contratos"
                ReDim Forma.GrupoReporte.ALista(5)
                Forma.GrupoReporte.ALista(0) = "Empleado"
                Forma.GrupoReporte.ALista(1) = "Sucursal"
                Forma.GrupoReporte.ALista(2) = "CCosto"
                Forma.GrupoReporte.ALista(3) = "SubCCosto"
                Forma.GrupoReporte.ALista(4) = "Contrato"
                Forma.GrupoReporte.ALista(5) = "Tipo"

                'ReDim Preserve Forma.GrupoReporte.AOrden1(2)
                'Forma.GrupoReporte.AOrden1(2) = "Vence"





            Case Else



        End Select
    End Sub


    Private Sub ImprimirContratos(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(7) As Cl_VariablesGlobales.CamposInf

        Forma.GrupoReporte.ValidaGrupos()
        Informe.SetAnchoCampo(VCampos, 1, 100)
        Informe.SetAnchoCampo(VCampos, 2, 300)
        Informe.SetAnchoCampo(VCampos, 3, 100)
        Informe.SetAnchoCampo(VCampos, 4, 100)
        Informe.SetAnchoCampo(VCampos, 5, 100)
        Informe.SetAnchoCampo(VCampos, 6, 100)

        

        StrSql = SqlContratos(Forma.GrupoReporte)







        PstrInforme = Forma.Informe.Titulo.Text '& "   " & Forma.HgiReadioGrupo1.EditValue
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
        
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)
        Informe.Horizontal(False)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        'If PGruponivel.Nivel4.ChkMuestra.Checked = True And (PGruponivel.Nivel4.CboNivel.Text = "Documento" Or PGruponivel.Nivel4.CboNivel.Text = "Tipo") Then
        Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "NRO", "NRO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "INICIO", "INICIO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "VENCE", "VENCE", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "RETIRO", "RETIRO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf

        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoContratos(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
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


        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlContratos(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        Dim PFecha As String = ""

        Select Case Forma.CboControl.Text
            Case "Inicio"
                PFecha = "TblEmpleadosContratos.DatFecIngreso"
            Case "Vence"
                PFecha = "TblEmpleadosContratos.DatVenceContrato"
            Case "Retiro"
                PFecha = "TblEmpleadosContratos.DatFecRetiro"
        End Select

        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)

        StrCondicion = " Where TblEmpleadosContratos.StrEmpleado <> '0' "
        If Len(PFecha) > 0 Then



            If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
                StrCondicion += "And cast(left(" & PFecha & ",11) as datetime) BETWEEN '" & Cl_VariablesGlobales.FechaInicial & "' AND '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
            Else
                StrCondicion += "And cast(left(" & PFecha & ",11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.DateTime.Date & "' AND '" & Forma.Intervalo.FechaF.DateTime.Date & "'" & vbCrLf
            End If
        End If


        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion
        Strsql = "SELECT  TblEmpleadosContratos.StrEmpleado" & vbCrLf
        Strsql += ",Sum(TblEmpleadosContratos.IntSalarioActual) as Salario" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf


        Strsql += " FROM TblEmpleadosContratos "
        'Strsql += " Inner Join TblEmpleados On TblEmpleadosContratos.StrEmpleado = TblEmpleados.StrIdEmpleado "
        Strsql += EvaluarRelaciones()
        Strsql += StrCondicion
        Strsql += "GROUP BY TblEmpleadosContratos.StrEmpleado" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf



        Return Strsql

    End Function
    Private Sub LlenarCamposGrupoContratos(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
        Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(4), Campo(3), PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), Campo(4), PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), Campo(5), PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)




    End Sub




End Class
