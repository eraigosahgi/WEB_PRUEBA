Imports FworkHgi
Imports System.IO
''' <summary>
''' Clase controladora del formulario Reportes 
''' </summary>
''' <remarks></remarks>

Public Class Ctrl_IHgi
    Public Structure Relaciones
        Dim StrRelacion As String
        Dim BolRelacion As Boolean
    End Structure
    Private Forma As FrmIHgi
    Dim StrCondicion As String = ""
    Dim IntExpresado As Long = 1
    Dim PintAlto As Integer
    Dim PintArr As Integer

    Dim PTercero As Relaciones
    Dim PAplicativo As Relaciones
    Dim PEdicion As Relaciones
    Dim PReferencia As Relaciones



    Sub New(ByVal _forma As FrmIHgi)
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
                Case "Aplicativos"
                    ImprimirAplicativos(Forma.GrupoReporte, Fuente, Tamano)
                Case Else
            End Select






        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub QuitaRelaciones()

        PTercero.BolRelacion = False
        PAplicativo.BolRelacion = False
        PEdicion.BolRelacion = False
        PReferencia.BolRelacion = False



    End Sub
    Private Sub SetRelaciones()
        Select Case Forma.Informe.CboInforme.Text
            Case "Aplicativos"
                PTercero.StrRelacion = " INNER JOIN TblTerceros ON TblAplicativos.StrTercero = TblTerceros.StrIdTercero "
                PAplicativo.StrRelacion = " INNER JOIN QryAplicativos ON TblAplicativos.IntAplicativo = QryAplicativos.Codigo "
                PEdicion.StrRelacion = " INNER JOIN QryEdiciones ON TblAplicativos.IntEdicion = QryEdiciones.Codigo "
                PReferencia.StrRelacion = "INNER JOIN TblReferencias ON TblAplicativos.StrReferencia = TblReferencias.StrIdReferencia"
            Case Else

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
                        Case "Aplicativos"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Tercero"
                                    .StrCampoC = " TblTerceros.StrIdTercero "
                                    .StrCampoD = " TblTerceros.StrNombre "
                                    PTercero.BolRelacion = True
                                Case "Aplicativo"
                                    .StrCampoC = " QryAplicativos.Codigo "
                                    .StrCampoD = " QryAplicativos.Descripcion "
                                    PAplicativo.BolRelacion = True
                                Case "Edicion"
                                    .StrCampoC = " QryEdiciones.Codigo "
                                    .StrCampoD = " QryEdiciones.Descripcion "
                                    PEdicion.BolRelacion = True
                                Case "Estado"
                                    .StrCampoC = " TblAplicativos.IntEstado "
                                    .StrCampoD = " TblAplicativos.IntEstado "
                                Case "Sesion"
                                    .StrCampoC = " TblAplicativos.IntEtapa "
                                    .StrCampoD = " TblAplicativos.IntEtapa "
                                Case "Tipo"
                                    .StrCampoC = " TblAplicativos.IntTipo "
                                    .StrCampoD = " TblAplicativos.IntTipo "
                                Case "Licencia"
                                    .StrCampoC = " TblAplicativos.StrCod "
                                    .StrCampoD = " TblAplicativos.DatFecha "
                                Case "Referencia"
                                    .StrCampoC = " TblReferencias.StrIdReferencia "
                                    .StrCampoD = " TblReferencias.StrDescripcion "
                                    PReferencia.BolRelacion = True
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

    Private Function EvaluarRelaciones() As String
        Dim Strsql As String = ""
        If PTercero.BolRelacion Then
            Strsql = Strsql & PTercero.StrRelacion
        End If
        If PAplicativo.BolRelacion Then
            Strsql = Strsql & PAplicativo.StrRelacion
        End If
        If PEdicion.BolRelacion Then
            Strsql = Strsql & PEdicion.StrRelacion
        End If
        If PReferencia.BolRelacion Then
            Strsql = Strsql & PReferencia.StrRelacion
        End If

        Return Strsql

    End Function
    Public Sub CargarComboLista(ByVal Pinforme As String)
        Select Case Pinforme

            Case "Aplicativos"
                ReDim Forma.GrupoReporte.ALista(7)
                Forma.GrupoReporte.ALista(0) = "Aplicativo"
                Forma.GrupoReporte.ALista(1) = "Edicion"
                Forma.GrupoReporte.ALista(2) = "Tercero"
                Forma.GrupoReporte.ALista(3) = "Licencia"
                Forma.GrupoReporte.ALista(4) = "Tipo"
                Forma.GrupoReporte.ALista(5) = "Estado"
                Forma.GrupoReporte.ALista(6) = "Sesion"
                Forma.GrupoReporte.ALista(7) = "Referencia"

            Case Else

        End Select
    End Sub

   
    Private Sub ImprimirAplicativos(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(6) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 100)
        Informe.SetAnchoCampo(VCampos, 2, 350)
        Informe.SetAnchoCampo(VCampos, 3, 50)
        Informe.SetAnchoCampo(VCampos, 4, 100)
        Informe.SetAnchoCampo(VCampos, 5, 100)
        Informe.SetAnchoCampo(VCampos, 6, 100)
        

        StrSql = SqlAplicativos(Forma.GrupoReporte)
        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        'PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82

        Informe.LlenarArr(VCampos(1), "CODIGO", "Codigo", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", "Descripcion", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "", "", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "LICENCIAS", "LICENCIAS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "ESTACIONES", "ESTACIONES", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "ACCESOS", "ACCESOS", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            

        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoAplicativo(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j








        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Dim PbolNegrilla As Boolean = True
        Dim Pborde As Integer = 0
        Informe.LlenarArr(VCampos(2), "TOTALES", "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "CODIGO", "Codigo", PintArr, PintAlto, 1, 1, 1, 5, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(4), "Licencias", "TLicencias", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(5), "Estaciones", "TEstaciones", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(6), "Accesos", "TAccesos", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)


        Informe.CrearTotal("Total", 5, Informe.ACampos)
        'Try
        Informe.MostrarInformeScript()
        'Catch ex As Exception

        'End Try





    End Sub
    Public Function SqlAplicativos(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        StrCondicion = " Where TblAplicativos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            StrCondicion += " And cast(left(TblAplicativos.DatFecha,11) as datetime) >= '" & Cl_VariablesGlobales.FechaInicial & "'" & vbCrLf
            StrCondicion += " And cast(left(TblAplicativos.DatFecha,11) as datetime) <= '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
        Else
            StrCondicion += " And cast(left(TblAplicativos.DatFecha,11) as datetime) >= '" & Forma.Intervalo.FechaI.Text & "'" & vbCrLf
            StrCondicion += " And cast(left(TblAplicativos.DatFecha,11) as datetime) <= '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
        End If
        StrCondicion += Forma.GrupoReporte.GetCondicion

        Strsql = "Select  TblAplicativos.IntEmpresa as Empresa" & vbCrLf
        Strsql += ", Count(TblAplicativos.IntIdAplicativo) as Licencias" & vbCrLf
        Strsql += ", Sum(TblAplicativos.IntNroEstaciones) as Estaciones" & vbCrLf
        Strsql += ", Sum(TblAplicativos.IntNroAccesos) as Accesos" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += " FROM TblAplicativos " & vbCrLf
        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        Strsql += "GROUP BY TblAplicativos.IntEmpresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf

        Return Strsql
    End Function
    Private Sub LlenarCamposGrupoAplicativo(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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

            Informe.LlenarArr(VCampos(3), StrCodigo, "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 5, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, False)
        End If

        Informe.LlenarArr(VCampos(4), "Licencias", "Licencias" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(5), "Estaciones", "Estaciones" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(6), "Accesos", "Accesos" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)



        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub


End Class
