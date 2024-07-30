Imports FworkHgi
Imports System.IO
Public Class Ctrl_IGenerales

    Private Forma As FrmIGenerales

    Dim StrCondicion As String = ""
    Dim IntExpresado As Long = 1
    Public Structure Relaciones
        Dim StrRelacion As String
        Dim BolRelacion As Boolean
    End Structure
    Dim PTransaccion As Relaciones
    Dim RelPlanContable As Relaciones
    Dim RelClase As Relaciones
    Dim RelCCosto As Relaciones
    

    Dim PintAlto As Integer
    Dim PintArr As Integer


    Sub New(ByVal _forma As FrmIGenerales)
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
                Case "Parametrizacion Contable"
                    ImprimirParametrizacionContable(Forma.GrupoReporte, Fuente, Tamano)
                Case Else
                    Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)
            End Select
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub



    Public Sub CargarComboLista(ByVal Pinforme As String)
        Select Case Pinforme

            Case "Parametrizacion Contable"
                ReDim Forma.GrupoReporte.ALista(5)
                Forma.GrupoReporte.ALista(0) = "CCosto"
                Forma.GrupoReporte.ALista(1) = "Cuenta"
                Forma.GrupoReporte.ALista(2) = "Clase"
                Forma.GrupoReporte.ALista(3) = "Detalle"
                Forma.GrupoReporte.ALista(4) = "Naturaleza"
                Forma.GrupoReporte.ALista(5) = "Transaccion"





            Case Else
                ReDim Forma.GrupoReporte.ALista(0)
                Cl_FuncionesForms.NoCampo(Pinforme)

        End Select
    End Sub
    Private Sub SetRelaciones()
        Select Case Forma.Informe.CboInforme.Text
            Case "Parametrizacion Contable"
                PTransaccion.StrRelacion = "INNER JOIN TblTransacciones ON TblParametrosContabilidadAdm.IntEmpresa = TblTransacciones.IntEmpresa and TblParametrosContabilidadAdm.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
                'RelPlanContable.StrRelacion = "LEFT JOIN " & Cl_VariablesGlobales.PlanContable & " as TblPlanContable ON TblParametrosContabilidadAdm.StrCuenta = TblPlanContable.StrIdCuenta" & vbCrLf
                If Cl_VariablesGlobales.ModoActual = 1 Then
                    RelPlanContable.StrRelacion = "LEFT JOIN " & Cl_VariablesGlobales.PlanContable & " as TblPlanContable ON  TblParametrosContabilidadAdm.Intempresa = TblPlancontable.Intempresa and TblParametrosContabilidadAdm.StrCuentaNIIF = TblPlanContable.StrIdCuenta" & vbCrLf
                Else
                    RelPlanContable.StrRelacion = "LEFT JOIN " & Cl_VariablesGlobales.PlanContable & " as TblPlanContable ON  TblParametrosContabilidadAdm.Intempresa = TblPlancontable.Intempresa  and TblParametrosContabilidadAdm.StrCuentaPCGA = TblPlanContable.StrIdCuenta" & vbCrLf

                End If

                RelClase.StrRelacion = "LEFT JOIN TblClases ON TblParametrosContabilidadAdm.Strlinea = TblClases.StrIdClase" & vbCrLf
                RelCCosto.StrRelacion = "LEFT JOIN TblCCosto ON TblParametrosContabilidadAdm.StrCCosto = TblCCosto.StrIdCCosto" & vbCrLf
                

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
        PTransaccion.BolRelacion = False
        RelPlanContable.BolRelacion = False
        RelClase.BolRelacion = False
        RelCCosto.BolRelacion = False

        PTransaccion.BolRelacion = True
        RelPlanContable.BolRelacion = True


        


    End Sub
    Private Function EvaluarRelaciones() As String
        Dim Strsql As String = ""
        
        If PTransaccion.BolRelacion Then
            Strsql += PTransaccion.StrRelacion
        End If
        If RelPlanContable.BolRelacion Then
            Strsql += RelPlanContable.StrRelacion
        End If
        If RelClase.BolRelacion Then
            Strsql += RelClase.StrRelacion
        End If
        If RelCCosto.BolRelacion Then
            Strsql += RelCCosto.StrRelacion
        End If
        

        Return Strsql

    End Function



    Private Sub ImprimirParametrizacionContable(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(22) As Cl_VariablesGlobales.CamposInf

        Forma.GrupoReporte.ValidaGrupos()




        Informe.SetAnchoCampo(VCampos, 1, 70)
        Informe.SetAnchoCampo(VCampos, 2, 150)
        Informe.SetAnchoCampo(VCampos, 3, 70)
        Informe.SetAnchoCampo(VCampos, 4, 70)
        Informe.SetAnchoCampo(VCampos, 5, 80)
        Informe.SetAnchoCampo(VCampos, 6, 70)
        Informe.SetAnchoCampo(VCampos, 7, 80)
        Informe.SetAnchoCampo(VCampos, 8, 70)
        Informe.SetAnchoCampo(VCampos, 9, 70)
        Informe.SetAnchoCampo(VCampos, 10, 70)
        Informe.SetAnchoCampo(VCampos, 11, 70)

        Informe.SetAnchoCampo(VCampos, 21, 70)
        Informe.SetAnchoCampo(VCampos, 22, 250)


        StrSql = SqlParametrizacionContable(Forma.GrupoReporte)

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
        If PGrupoReporte.MuestraDetalle("Documento") Or PGrupoReporte.MuestraDetalle("Tipo") Then
        End If

        Informe.LlenarArr(VCampos(1), "CODIGO", "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(3), "CABEZA", "Col1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "NAT", "Col2", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "CUENTA", "Col3", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "TERCERO", "Col4", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "DOCUMENTO", "Col5", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "DOC REF", "Col6", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "VENDEDOR", "Col7", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), "CLASE", "Col8", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(10), "IVA", "POR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        

        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoParametrizacionContable(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j



        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Dim PbolNegrilla As Boolean = True
        Dim Pborde As Integer = 0

        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Cantidad", "TCantidad", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), "Porcentaje", "TPorcentaje", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "p2", False, "TPorcentajeImp")
        

        'Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Public Function SqlParametrizacionContable(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        'Dim Transaccion As String
        'Dim TipoRecibo As String
        Dim Tipo As Byte = 0
        'Transaccion = "03"
        'TipoRecibo = "01"

    
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        PTransaccion.BolRelacion = True

        StrCondicion = " Where TblParametrosContabilidadAdm.IntEmpresa  = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion & vbCrLf
        Strsql = "SELECT  TblParametrosContabilidadAdm.IntTransaccion as Transaccion" & vbCrLf
        Strsql += ",TblTransacciones.StrComprobante as Comprobante "
        Strsql += ",(TblParametrosContabilidadAdm.IntCabeza) as Cabeza" & vbCrLf
        Strsql += ",(TblParametrosContabilidadAdm.IntTipo) as Tipo" & vbCrLf
        Strsql += ",(TblParametrosContabilidadAdm.IntValor) as Valor" & vbCrLf
        Strsql += ",(TblParametrosContabilidadAdm.IntCabeza) as Cabeza" & vbCrLf
        Strsql += ",(TblParametrosContabilidadAdm.StrVendedor) as Vendedor" & vbCrLf
        Strsql += ",(TblParametrosContabilidadAdm.StrLinea) as Clase" & vbCrLf
        Strsql += ",(TblParametrosContabilidadAdm.StrIva) as Iva" & vbCrLf
        Strsql += ",(TblParametrosContabilidadAdm.IntPorcentaje) as Porcentaje" & vbCrLf
        Strsql += ",(TblParametrosContabilidadAdm.StrNaturaleza) as Naturaleza" & vbCrLf
        If Cl_VariablesGlobales.ModoActual = 1 Then
            Strsql += ",(TblParametrosContabilidadAdm.StrCuentaNIIF) as Cuenta" & vbCrLf
        Else
            Strsql += ",(TblParametrosContabilidadAdm.StrCuentaPCGA) as Cuenta" & vbCrLf


        End If

        Strsql += ",(TblParametrosContabilidadAdm.StrSucursal) as Sucursal" & vbCrLf
        Strsql += ",(TblParametrosContabilidadAdm.StrCCosto) as CCosto" & vbCrLf
        Strsql += ",(TblParametrosContabilidadAdm.StrSubCCosto) as SubCCosto" & vbCrLf
        Strsql += ",(TblParametrosContabilidadAdm.StrDocumento) as Documento" & vbCrLf
        Strsql += ",(TblParametrosContabilidadAdm.StrDocRef) as DocRef" & vbCrLf
        Strsql += ",(TblParametrosContabilidadAdm.StrNit) as Nit" & vbCrLf
        Strsql += ",(TblParametrosContabilidadAdm.StrAgrupar) as Agrupar" & vbCrLf
        Strsql += ",(TblParametrosContabilidadAdm.StrDetalle) as Detalle" & vbCrLf
        Strsql += ",(TblParametrosContabilidadAdm.IntBase) as Base" & vbCrLf
        Strsql += ",(TblParametrosContabilidadAdm.IntBase2) as Base2" & vbCrLf
        Strsql += ",(TblParametrosContabilidadAdm.IntVigente) as Vigente" & vbCrLf





        



        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblParametrosContabilidadAdm " & vbCrLf


        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        'Strsql += " GROUP BY TblParametrosContabilidadAdm.IntTransaccion"
        'Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf



        Return Strsql

    End Function
    Private Sub EvaluarCampos(ByRef PGrupoReporte As GruposReporte)
        Dim j As Integer
        For j = 1 To PGrupoReporte.VItems
            PGrupoReporte.LimpiarCampos(j)
            If PGrupoReporte.AGrupoRep(j).Campo <> "" Then



                With PGrupoReporte.ACampos(j)
                    Select Case Forma.Informe.CboInforme.Text
                        Case "Parametrizacion Contable"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Transaccion"
                                    .StrCampoC = " TblTransacciones.IntIdTransaccion "
                                    .StrCampoD = " TblTransacciones.StrDescripcion "
                                    '.StrCampo1 = " TblTransacciones.StrComprobante "
                                    PTransaccion.BolRelacion = True
                                Case "Cuenta"
                                    .StrCampoC = " TblPlanContable.StrIdCuenta "
                                    .StrCampoD = " TblPlanContable.StrDescripcion "
                                    RelPlanContable.BolRelacion = True
                                Case "Clase"
                                    .StrCampoC = " TblClases.StrIdClase "
                                    .StrCampoD = " TblClases.StrDescripcion "
                                    RelClase.BolRelacion = True
                                Case "CCosto"
                                    .StrCampoC = "TblCCosto.StrIdCCosto"
                                    .StrCampoD = "TblCCosto.StrDescripcion "
                                    RelCCosto.BolRelacion = True
                                Case "Detalle"
                                    .StrCampoC = " TblParametrosContabilidadAdm.IntValor "
                                    .StrCampoD = " TblParametrosContabilidadAdm.StrDetalle "
                                Case "Naturaleza"
                                    .StrCampoC = " TblParametrosContabilidadAdm.StrNaturaleza "
                                    .StrCampoD = " TblParametrosContabilidadAdm.StrNaturaleza "

                                Case Else
                                    Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)


                            End Select
                        Case Else

                            Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)


                    End Select

                End With
                PGrupoReporte.ValidaCamposSel(j, Forma.Informe)
            End If

        Next
    End Sub
    Private Sub LlenarCamposGrupoParametrizacionContable(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Transaccion"
                'Informe.LlenarArr(VCampos(3), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), "Comprobante", "Comprobante" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End Select
        'Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        If StrCampo = "Detalle" Then
            Informe.LlenarArr(VCampos(3), "Cabeza", "Cabeza" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "Naturaleza", "Naturaleza" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(5), "Cuenta", "Cuenta" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(6), "Tercero", "Tercero" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(7), "Documento", "Documento" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(8), "DocRef", "DocRef" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(9), "Vendedor", "Vendedor" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(10), "Clase", "Clase" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        End If
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub
End Class
