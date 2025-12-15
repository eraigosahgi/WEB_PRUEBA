Imports FworkHgi
Imports System.IO
''' <summary>
''' Clase controladora del formulario Reportes 
''' </summary>
''' <remarks></remarks>

Public Class Ctrl_ITelefonia
    Public Structure Relaciones
        Dim StrRelacion As String
        Dim BolRelacion As Boolean
    End Structure
    Private Forma As FrmITelefonia
    Dim StrCondicion As String = ""
    Dim IntExpresado As Long = 1
    Dim PintAlto As Integer
    Dim PintArr As Integer

    Dim RelTercero As Relaciones

    Dim RelReferencia1 As Relaciones
    Dim RelTipoBloqueo1 As Relaciones
    Dim RelTelefonoOrg As Relaciones
    Dim RelTerceroOrg As Relaciones
    Dim RelTelefonoDst As Relaciones
    Dim RelTerceroDst As Relaciones

    

    Sub New(ByVal _forma As FrmITelefonia)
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
                Case "Llamadas"

                    ImprimirLlamadas(Forma.GrupoReporte, Fuente, Tamano)
                Case "Servicio"

                    ImprimirServicio(Forma.GrupoReporte, Fuente, Tamano)
                Case Else
                    Cl_FuncionesForms.NoCampo()

            End Select






        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub


    Private Sub QuitaRelaciones()
        RelTercero.BolRelacion = False
        RelReferencia1.BolRelacion = False
        RelTipoBloqueo1.BolRelacion = False
        RelTelefonoOrg.BolRelacion = False
        RelTerceroOrg.BolRelacion = False
        RelTelefonoDst.BolRelacion = False
        RelTerceroDst.BolRelacion = False




    End Sub
    Private Sub SetRelaciones()
        Select Case Forma.Informe.CboInforme.Text
            Case "Llamadas"
                RelTelefonoOrg.StrRelacion = "LEFT JOIN TblTelefonos as TblTelefonosOrg ON Cdr.src = TblTelefonosOrg.StrTelefono" & vbCrLf
                RelTerceroOrg.StrRelacion = "LEFT JOIN TblTerceros as TblTercerosOrg ON TblTelefonosOrg.StrTercero = TblTercerosOrg.StrIdTercero" & vbCrLf
                RelTelefonoDst.StrRelacion = "LEFT JOIN TblTelefonos as TblTelefonosDst ON Cdr.dst = TblTelefonosDst.StrTelefono" & vbCrLf
                RelTerceroDst.StrRelacion = "LEFT JOIN TblTerceros as TblTercerosDst ON TblTelefonosDst.StrTercero = TblTercerosDst.StrIdTercero" & vbCrLf
                
            Case "Servicio"
                RelTercero.StrRelacion = "INNER JOIN TblTerceros ON TblNoServicio.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                RelReferencia1.StrRelacion = "LEFT JOIN TblReferencias ON TblNoServicio.StrReferencia = TblReferencias.StrIdReferencia" & vbCrLf
                RelTipoBloqueo1.StrRelacion = "LEFT JOIN QryTipoBloqueo ON TblNoServicio.IntTipo = QryTipoBloqueo.Codigo" & vbCrLf


            Case Else
                Cl_FuncionesForms.NoCampo()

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
                        Case "Servicio"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Tercero"
                                    .StrCampoC = "TblTerceros.StrIdTercero"
                                    .StrCampoD = "TblTerceros.StrNombre"
                                    RelTercero.BolRelacion = True

                                Case "Fecha"
                                    .StrCampoC = "left(TblNoServicio.DatFecha,11) "
                                    .StrCampoC = "cast(left(TblNoServicio.DatFecha,11) as datetime)"

                                Case "Referencia"
                                    .StrCampoC = "TblReferencias.StrIdReferencia"
                                    .StrCampoD = "TblReferencias.StrDescripcion"
                                    RelReferencia1.BolRelacion = True
                                Case "Tipo"
                                    .StrCampoC = "QryTipoBloqueo.Codigo"
                                    .StrCampoD = "QryTipoBloqueo.Descripcion"
                                    RelTipoBloqueo1.BolRelacion = True
                                Case "Detalle"

                                    .StrCampoC = "cast(left(TblNoServicio.DatFecha,11) as datetime)"
                                    .StrCampoD = "cast(left(TblNoServicio.DatFecha,20) as datetime)"

                                    .StrCampo1 = "TblTerceros.StrIdTercero"
                                    .StrCampo2 = "TblTerceros.StrNombre"
                                    RelTercero.BolRelacion = True
                                    .StrCampo3 = "TblReferencias.StrDescripcion"
                                    RelReferencia1.BolRelacion = True
                                    .StrCampo4 = "QryTipoBloqueo.Descripcion"
                                    RelTipoBloqueo1.BolRelacion = True
                                Case ""
                                Case Else
                                    Cl_FuncionesForms.NoCampo()
                            End Select

                        Case "Llamadas"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Origen"
                                    .StrCampoC = "Cdr.Src"
                                    .StrCampoD = ""
                                Case "Destino"
                                    .StrCampoC = "Cdr.Dst"
                                    .StrCampoD = ""
                                Case "Estado"
                                    .StrCampoC = "Cdr.Disposition"
                                    .StrCampoD = ""
                                Case "Canal"
                                    .StrCampoC = "Cdr.Canal"
                                    .StrCampoD = ""
                                Case "Contexto"
                                    .StrCampoC = "Cdr.Dcontext"
                                    .StrCampoD = ""

                                Case "Tercero Dst"
                                    .StrCampoC = "TblTercerosDst.StrIdTercero"
                                    .StrCampoD = "TblTercerosDst.StrNombre"
                                    RelTelefonoDst.BolRelacion = True
                                    RelTerceroDst.BolRelacion = True

                                Case "Tercero Org"
                                    .StrCampoC = "TblTercerosOrg.StrIdTercero"
                                    .StrCampoD = "TblTercerosOrg.StrNombre"
                                    RelTelefonoOrg.BolRelacion = True
                                    RelTerceroOrg.BolRelacion = True


                                Case "Fecha"
                                    .StrCampoC = "left(Cdr.CallDate,11) "
                                    .StrCampoC = "cast(left(Cdr.CallDate,11) as datetime)"
                                Case "Detalle"
                                    .StrCampoC = "cast(left(Cdr.CallDate,11) as datetime)"
                                    .StrCampoD = "cast(left(Cdr.CallDate,20) as datetime)"
                                    .StrCampo1 = "Cdr.Src"
                                    .StrCampo2 = "Cdr.Dst"
                                    .StrCampo3 = "Cdr.DContext"
                                    .StrCampo4 = "Cdr.Disposition"
                                    .StrCampo5 = "Replace(Substring(left(Cdr.DstChannel,CHARINDEX('-',Cdr.DstChannel,1) ),5,100),'-', '')"
                                    .StrCampo5 = "Cdr.DstChannel"
                                    .StrCampo5 = "Cdr.Canal"

                                    .StrCampo6 = "Cdr.UniqueId"


                                
                                Case ""
                                Case Else
                                    Cl_FuncionesForms.NoCampo()
                            End Select
                        
                        Case Else
                            Cl_FuncionesForms.NoCampo()
                    End Select

                End With
                PGrupoReporte.ValidaCamposSel(j, Forma.Informe)
            End If

        Next


    End Sub

    Private Function EvaluarRelaciones() As String
        Dim Strsql As String = ""

        If RelTercero.BolRelacion Then
            Strsql += RelTercero.StrRelacion
        End If
        If RelReferencia1.BolRelacion Then
            Strsql += RelReferencia1.StrRelacion
        End If

        If RelTipoBloqueo1.BolRelacion Then
            Strsql += RelTipoBloqueo1.StrRelacion
        End If


        If RelTelefonoOrg.BolRelacion Then
            Strsql += RelTelefonoOrg.StrRelacion
        End If
        If RelTerceroOrg.BolRelacion Then
            Strsql += RelTerceroOrg.StrRelacion
        End If


        If RelTelefonoDst.BolRelacion Then
            Strsql += RelTelefonoDst.StrRelacion
        End If
        If RelTerceroDst.BolRelacion Then
            Strsql += RelTerceroDst.StrRelacion
        End If
        
        


        Return Strsql

    End Function
    Public Sub CargarComboLista(ByVal Pinforme As String)
        Select Case Pinforme

            Case "Llamadas"
                ReDim Forma.GrupoReporte.ALista(8)
                Forma.GrupoReporte.ALista(0) = "Canal"
                Forma.GrupoReporte.ALista(1) = "Contexto"
                Forma.GrupoReporte.ALista(2) = "Destino"
                Forma.GrupoReporte.ALista(3) = "Detalle"
                Forma.GrupoReporte.ALista(4) = "Estado"
                Forma.GrupoReporte.ALista(5) = "Fecha"
                Forma.GrupoReporte.ALista(6) = "Origen"
                Forma.GrupoReporte.ALista(7) = "Tercero Dst"
                Forma.GrupoReporte.ALista(8) = "Tercero Org"



            Case "Servicio"
                ReDim Forma.GrupoReporte.ALista(4)
                Forma.GrupoReporte.ALista(0) = "Fecha"
                Forma.GrupoReporte.ALista(1) = "Tercero"
                Forma.GrupoReporte.ALista(2) = "Referencia"
                Forma.GrupoReporte.ALista(3) = "Tipo"
                Forma.GrupoReporte.ALista(4) = "Detalle"
                




            Case Else
                Cl_FuncionesForms.NoCampo()
        End Select
    End Sub







    Private Sub ImprimirServicio(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(20) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 70)
        Informe.SetAnchoCampo(VCampos, 2, 70)
        Informe.SetAnchoCampo(VCampos, 3, 100)
        Informe.SetAnchoCampo(VCampos, 4, 300)
        Informe.SetAnchoCampo(VCampos, 5, 160)
        Informe.SetAnchoCampo(VCampos, 6, 100)




        Informe.SetAnchoCampo(VCampos, 11, 140)
        Informe.SetAnchoCampo(VCampos, 12, 540)



        StrSql = SqlServicio(Forma.GrupoReporte)
        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        'PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82


        Informe.LlenarArr(VCampos(1), "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "HORA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "TERCERO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "NOMBRE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "REFERENCIA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "TIPO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            


        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoServicio(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j








        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Dim PbolNegrilla As Boolean = True
        Dim Pborde As Integer = 0
        Informe.LlenarArr(VCampos(2), "TOTALES", "TOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)





        Informe.CrearTotal("Total", 5, Informe.ACampos)
        'Try
        Informe.MostrarInformeScript()
        'Catch ex As Exception

        'End Try





    End Sub
    Public Function SqlServicio(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        StrCondicion = " Where TblNoServicio.StrTercero = TblNoServicio.StrTercero" & vbCrLf
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            StrCondicion += "And cast(left(TblNoServicio.DatFecha,11) as datetime) >= '" & Cl_VariablesGlobales.FechaInicial & "'" & vbCrLf
            StrCondicion += "And cast(left(TblNoServicio.DatFecha,11) as datetime) <= '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
        Else
            StrCondicion += "And cast(left(TblNoServicio.DatFecha,11) as datetime) >= '" & Forma.Intervalo.FechaI.Text & "'" & vbCrLf
            StrCondicion += "And cast(left(TblNoServicio.DatFecha,11) as datetime) <= '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
        End If
        StrCondicion += Forma.GrupoReporte.GetCondicion
        
        Strsql = " Select  IntEmpresa as Empresa"
        
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql = Strsql & " FROM TblNoServicio "
        Strsql = Strsql & EvaluarRelaciones()
        Strsql = Strsql & StrCondicion
        Strsql = Strsql & "GROUP BY TblNoServicio.IntEmpresa"
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        'If PDetalle.BolRelacion Then
        'Strsql = Strsql & " ORDER BY TblEventos.DatFecha"
        'End If
        Return Strsql
    End Function
    Private Sub LlenarCamposGrupoServicio(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 3, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

            Case "Fecha"
                Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

            Case Else
                Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End Select

        Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), Campo(4), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

















        'Informe.ImprimeDet(PGrupoNivel, PintNivel, VCampos, StrCampo1, StrCampo2, Pnivel, pBolNegrilla, PsoloGrupo)
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub


    Private Sub ImprimirLlamadas(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(30) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 70)
        Informe.SetAnchoCampo(VCampos, 2, 70)
        Informe.SetAnchoCampo(VCampos, 3, 80)
        Informe.SetAnchoCampo(VCampos, 4, 80)
        Informe.SetAnchoCampo(VCampos, 5, 80)
        Informe.SetAnchoCampo(VCampos, 6, 80)
        Informe.SetAnchoCampo(VCampos, 7, 80)
        Informe.SetAnchoCampo(VCampos, 8, 100)
        Informe.SetAnchoCampo(VCampos, 9, 80)
        Informe.SetAnchoCampo(VCampos, 10, 80)

        Informe.SetAnchoCampo(VCampos, 21, 140)
        Informe.SetAnchoCampo(VCampos, 22, 640)



        StrSql = SqlLlamadas(Forma.GrupoReporte)
        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        'PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82


        Informe.LlenarArr(VCampos(1), "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "HORA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "ORIGEN", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "DESTINO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "CONTEXTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "ESTADO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "CANAL", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "IDENTIFICADOR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "DURACION", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), "TIEMPO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoLlamadas(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j








        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Dim PbolNegrilla As Boolean = True
        Dim Pborde As Integer = 0
        Informe.LlenarArr(VCampos(2), "TOTALES", "TOTALES", PintArr, PintAlto, 1, 0, 0, 0, PFuente, PTamano, PbolNegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)





        Informe.CrearTotal("Total", 5, Informe.ACampos)
        'Try
        Informe.MostrarInformeScript()
        'Catch ex As Exception

        'End Try





    End Sub
    Public Function SqlLlamadas(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        StrCondicion = " Where Cdr.amaflags = Cdr.amaflags" & vbCrLf
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            StrCondicion += "And cast(left(Cdr.calldate,11) as datetime) >= '" & Cl_VariablesGlobales.FechaInicial & "'" & vbCrLf
            StrCondicion += "And cast(left(Cdr.calldate,11) as datetime) <= '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
        Else
            StrCondicion += "And cast(left(Cdr.calldate,11) as datetime) >= '" & Forma.Intervalo.FechaI.Text & "'" & vbCrLf
            StrCondicion += "And cast(left(Cdr.calldate,11) as datetime) <= '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
        End If
        StrCondicion += Forma.GrupoReporte.GetCondicion

        Strsql = " Select  amaflags as Empresa"
        Strsql += ",Cdr.callDate"
        Strsql += ",Sum(duration) / 60 as Duracion"
        Strsql += ",Sum(billsec)  / 60 as tiempo"
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM QryCdr as Cdr" & vbCrLf
        Strsql += EvaluarRelaciones()
        Strsql += StrCondicion
        Strsql += "GROUP BY amaflags,Calldate"
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        'If PDetalle.BolRelacion Then
        'Strsql = Strsql & " ORDER BY TblEventos.DatFecha"
        Strsql += "ORDER BY Cdr.callDate"
        'End If
        Return Strsql
    End Function
    Private Sub LlenarCamposGrupoLlamadas(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Fecha"
                Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Case "Detalle"
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 3, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



            Case Else
                Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End Select


        Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), Campo(4), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), Campo(5), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), Campo(6), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "Duracion", "Duracion" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), "Tiempo", "Tiempo" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



















        'Informe.ImprimeDet(PGrupoNivel, PintNivel, VCampos, StrCampo1, StrCampo2, Pnivel, pBolNegrilla, PsoloGrupo)
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub













End Class
