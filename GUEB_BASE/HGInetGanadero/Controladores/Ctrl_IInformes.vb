Imports FworkHgi
Imports System.IO
''' <summary>
''' Clase controladora del formulario Reportes 
''' </summary>
''' <remarks></remarks>

Public Class Ctrl_IInformes
    Public Structure Relaciones
        Dim StrRelacion As String
        Dim BolRelacion As Boolean
    End Structure
    Private Forma As FrmIInformes
    Dim StrCondicion As String = ""
    Dim IntExpresado As Long = 1
    Dim PintAlto As Integer
    Dim PintArr As Integer

    Dim RelRaza As Relaciones
    Dim RelPadre As Relaciones
    Dim RelMadre As Relaciones
    Dim RelTipo As Relaciones
    Dim RelGanActividad As Relaciones
    Dim RelLoteG As Relaciones
    Dim RelGrupo1 As Relaciones
    Dim RelGrupo2 As Relaciones





    Sub New(ByVal _forma As FrmIInformes)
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
                Case "Actividades"
                    sql = SqlActividades(Forma.GrupoReporte)
                    ImprimirActividades(sql, Forma.GrupoReporte, Fuente, Tamano)

                Case "Inventario"
                    sql = SqlInventario(Forma.GrupoReporte)
                    ImprimirInventario(sql, Forma.GrupoReporte, Fuente, Tamano)
                Case "Produccion"
                    sql = SqlProduccion(Forma.GrupoReporte)
                    ImprimirProduccion(sql, Forma.GrupoReporte, Fuente, Tamano)
                Case Else



            End Select






        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub




    Public Sub CargarComboLista(ByVal Pinforme As String)
        'ReDim Forma.GrupoReporte.AOrden1(1)
        'Forma.GrupoReporte.AOrden1(0) = "Codigo"
        'Forma.GrupoReporte.AOrden1(1) = "Descripcion"
        Try

        
            Select Case Pinforme
                Case "Actividades"
                    ReDim Forma.GrupoReporte.ALista(4)
                    Forma.GrupoReporte.ALista(0) = "Animal"
                    Forma.GrupoReporte.ALista(1) = "Actividad"
                    Forma.GrupoReporte.ALista(2) = "Estado"
                    Forma.GrupoReporte.ALista(3) = "Fecha"
                    Forma.GrupoReporte.ALista(4) = "Mes"
                Case "Inventario"
                    ReDim Forma.GrupoReporte.ALista(9)
                    Forma.GrupoReporte.ALista(0) = "Raza"
                    Forma.GrupoReporte.ALista(1) = "Tipo"
                    Forma.GrupoReporte.ALista(2) = "Lote"
                    Forma.GrupoReporte.ALista(3) = "Grupo 1"
                    Forma.GrupoReporte.ALista(4) = "Grupo 2"
                    Forma.GrupoReporte.ALista(5) = "Animal"
                    Forma.GrupoReporte.ALista(6) = "Padre"
                    Forma.GrupoReporte.ALista(7) = "Madre"
                    Forma.GrupoReporte.ALista(8) = "Estado"
                    Forma.GrupoReporte.ALista(9) = "Sexo"
                Case "Produccion"
                    ReDim Forma.GrupoReporte.ALista(4)
                    Forma.GrupoReporte.ALista(0) = "Animal"
                    Forma.GrupoReporte.ALista(1) = "Lactancia"
                    Forma.GrupoReporte.ALista(2) = "Estado"
                    Forma.GrupoReporte.ALista(3) = "Fecha"
                    Forma.GrupoReporte.ALista(4) = "Mes"
                Case Else

            End Select
        Catch ex As Exception

        End Try
    End Sub


    Private Sub ImprimirInventario(ByVal Pstrsql As String, ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(10) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 70)
        Informe.SetAnchoCampo(VCampos, 2, 240)
        Informe.SetAnchoCampo(VCampos, 3, 70)
        Informe.SetAnchoCampo(VCampos, 4, 70)
        Informe.SetAnchoCampo(VCampos, 5, 70)
        Informe.SetAnchoCampo(VCampos, 6, 70)
        Informe.SetAnchoCampo(VCampos, 7, 70)
        Informe.SetAnchoCampo(VCampos, 8, 70)
        Informe.SetAnchoCampo(VCampos, 9, 70)


        'Informe.SetAnchoCampo(VCampos, 11, 70)
        'Informe.SetAnchoCampo(VCampos, 12, 200)


        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        'PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(Pstrsql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        Informe.LlenarArr(VCampos(1), "CODIGO", "Campo1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", "Campo2", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "CANTIDAD", "Campo3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "EDAD", "Campo4", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "U.PARTO", "Campo5", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "TIEMPO", "Campo6", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "U.SERVICIO", "Campo7", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "TIEMPO", "Campo8", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "FPP", "Campo9", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf


        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoInventario(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j



        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Cantidad", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
        Informe.LlenarArr(VCampos(4), "Edad", PintArr, PintAlto, 1, 1, 1, 2, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n2", True)
        Informe.CrearTotal("Total", 5, Informe.ACampos)
        Informe.MostrarInformeScript()
    End Sub
    Private Sub LlenarCamposGrupoInventario(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
        Dim Pnivel As NivelReporte = Nothing
        Dim Detalle As Boolean
        Dim StrCampo1 As String = ""
        Dim StrCampo2 As String = ""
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
        StrCampo1 = StrCodigo
        StrCampo2 = StrDescripcion

        PBorde = Pnivel.CboBorde.EditValue
        PintAlto = Pnivel.TxtAlto.EditValue
        Select Case StrCampo
            Case Else


                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                Informe.LlenarArr(VCampos(4), "Edad", "Edad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 2, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                'Informe.LlenarArr(VCampos(4), "UA", "UA" & PintNivel, PintArr, PintAlto, 1, 1, 1, 2, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                Informe.LlenarArr(VCampos(5), Campo(1), PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(6), Campo(2), PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "#", False)
                Informe.LlenarArr(VCampos(7), Campo(3), PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(8), Campo(4), PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "#", False)
                Informe.LlenarArr(VCampos(9), Campo(5), PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        End Select


        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)






    End Sub
    Public Function SqlInventario(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        StrCondicion = " Where TblAnimales.estado = TblAnimales.estado" & vbCrLf



        If Forma.ChkFiltro1.Checked Then
            Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
                Case 0, 1, 2
                    StrCondicion += " And cast(left(TblAnimales.FechaNacimiento,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
            End Select

        End If
        If Forma.ChkFiltro2.Checked Then
            Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
                Case 0, 1, 2
                    StrCondicion += " And cast(left(TblAnimales.Fechabaja,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
            End Select

        End If
        If Forma.ChkFiltro3.Checked Then
            StrCondicion += " And TblAnimales.DiasUltimoServicio > 0" & vbCrLf


        End If

        StrCondicion += Forma.GrupoReporte.GetCondicion




        'StrCondicion = StrCondicion & Cl_FuncionesBD.GetCondCombo(Forma.HgiCombo2, "TblCitas.StrUsuario")

        Strsql = "Select" & vbCrLf
        Strsql += "Count(TblAnimales.IdAnimal) as Cantidad" & vbCrLf
        Strsql += ",Sum(TblAnimales.Edad) as Edad" & vbCrLf
        Strsql += ",AVG(TblAnimales.DiasUltimoServicio) as FPP" & vbCrLf
        Strsql += ",AVG(TblAnimales.DiasUltimoParto) as DUP" & vbCrLf
        Strsql += ",min(TblAnimales.UActividad) as UA" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblAnimales" & vbCrLf
        Strsql += EvaluarRelaciones()
        Strsql += StrCondicion
        Strsql += "GROUP BY TblAnimales.Estado" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        Return Strsql
    End Function


    Private Sub ImprimirProduccion(ByVal Pstrsql As String, ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(13) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 100)
        Informe.SetAnchoCampo(VCampos, 2, 400)
        Informe.SetAnchoCampo(VCampos, 3, 100)
        Informe.SetAnchoCampo(VCampos, 4, 100)
        Informe.SetAnchoCampo(VCampos, 5, 100)

        Informe.SetAnchoCampo(VCampos, 11, 70)
        Informe.SetAnchoCampo(VCampos, 12, 200)


        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        'PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(Pstrsql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        Informe.LlenarArr(VCampos(1), "CODIGO", "Campo1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", "Campo2", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "VALOR", "Campo3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "PROMEDIO", "Campo4", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "DIAS", "Campo5", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private GValor As Double = 0" & vbCrLf
        Informe.StrScript += "Private GDias As Double = 0" & vbCrLf
        Informe.StrScript += "Private GPromedio As Double = 0" & vbCrLf

        Informe.StrScript += "Private TValor As Double = 0" & vbCrLf
        Informe.StrScript += "Private TDias As Double = 0" & vbCrLf
        Informe.StrScript += "Private TPromedio As Double = 0" & vbCrLf


        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoProduccion(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j


        Dim PintNivel As Integer = 0
        Dim Pbolnegrilla As Boolean = True
        Dim Pborde As Integer = 0



        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(3), "Valor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
        'Informe.LlenarArr(VCampos(4), "Promedio", PintArr, PintAlto, 1, 1, 1, 2, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n2", True)
        'Informe.LlenarArr(VCampos(5), "Dias", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)

        Informe.LlenarArr(VCampos(1), "StrCodigo2", "StrCodigo2" & PintNivel, PintArr, PintAlto, 1, 1, 0, 5, PFuente, PTamano, Pbolnegrilla, Pborde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "Promedio", "Promedio" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "PromedioImp" & PintNivel)
        Informe.StrScript += "Private Sub PromedioImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    TPromedio = 0" & vbCrLf
        Informe.StrScript += "       TPromedio = (TValor / TDias) " & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "       TPromedio = 0 " & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "  Sender.text = Tpromedio.ToString(""n2"")" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf


        Informe.LlenarArr(VCampos(3), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "ValorImp" & PintNivel)
        Informe.StrScript += "Private Sub ValorImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    TValor = Convert.ToDouble(Sender.text)" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "    TValor = 0" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf

        Informe.LlenarArr(VCampos(5), "Dias", "Dias" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "DiasImp" & PintNivel)
        Informe.StrScript += "Private Sub DiasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    TDias = Convert.ToDouble(Sender.text)" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "    TDias = 0" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf
        





        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Private Sub LlenarCamposGrupoProduccion(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
        Dim Pnivel As NivelReporte = Nothing
        Dim Detalle As Boolean
        Dim StrCampo1 As String = ""
        Dim StrCampo2 As String = ""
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
        StrCampo1 = StrCodigo
        StrCampo2 = StrDescripcion

        PBorde = Pnivel.CboBorde.EditValue
        PintAlto = Pnivel.TxtAlto.EditValue
        Select Case StrCampo
            Case "Fecha"
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                'Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 1, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n", False)
            Case Else
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        End Select
        Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        'Informe.LlenarArr(VCampos(3), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
        'Informe.LlenarArr(VCampos(4), "Promedio", "Promedio" & PintNivel, PintArr, PintAlto, 1, 1, 1, 2, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n2", True)
        'Informe.LlenarArr(VCampos(5), "Dias", "Dias" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)

        Informe.LlenarArr(VCampos(4), "Promedio", "Promedio" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "PromedioImp" & PintNivel)
        Informe.StrScript += "Private Sub PromedioImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    GPromedio = 0" & vbCrLf
        Informe.StrScript += "       GPromedio = (GValor / GDias) " & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "       GPromedio = 0 " & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "  Sender.text = Gpromedio.ToString(""n2"")" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf


        Informe.LlenarArr(VCampos(3), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "ValorImp" & PintNivel)
        Informe.StrScript += "Private Sub ValorImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    GValor = Convert.ToDouble(Sender.text)" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "    GValor = 0" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf

        Informe.LlenarArr(VCampos(5), "Dias", "Dias" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, "DiasImp" & PintNivel)
        Informe.StrScript += "Private Sub DiasImp" & PintNivel & "(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
        Informe.StrScript += "  Try" & vbCrLf
        Informe.StrScript += "    GDias = Convert.ToDouble(Sender.text)" & vbCrLf
        Informe.StrScript += "  Catch ex As Exception" & vbCrLf
        Informe.StrScript += "    GDias = 0" & vbCrLf
        Informe.StrScript += "  End Try" & vbCrLf
        Informe.StrScript += "End Sub" & vbCrLf




        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)






    End Sub
    Public Function SqlProduccion(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        StrCondicion = " Where TblAnimales.estado = TblAnimales.estado" & vbCrLf
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            'StrCondicion += "And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual
            'StrCondicion += "And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual
            StrCondicion += "And cast(left(TblProduccion.Fecha,11) as datetime) BETWEEN '" & Cl_VariablesGlobales.FechaInicial & "' AND '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
        Else
            StrCondicion += "And cast(left(TblProduccion.Fecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
        End If
        StrCondicion += Forma.GrupoReporte.GetCondicion
        'StrCondicion = StrCondicion & Cl_FuncionesBD.GetCondCombo(Forma.HgiCombo2, "TblCitas.StrUsuario")
        Strsql = "Select" & vbCrLf
        Strsql += "Sum(TblProduccion.Peso1 + TblProduccion.Peso2) as Valor" & vbCrLf
        Strsql += ",Avg(TblProduccion.Peso1 + TblProduccion.Peso2) as Promedio" & vbCrLf
        Strsql += ",Count(TblProduccion.Animal) as Dias" & vbCrLf

        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblProduccion" & vbCrLf
        Strsql += "Inner Join TblAnimales on TblProduccion.Animal = TblAnimales.IdAnimal" & vbCrLf
        Strsql += EvaluarRelaciones()
        Strsql += StrCondicion
        Strsql += "GROUP BY TblAnimales.Estado" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        Return Strsql
    End Function


    Private Sub ImprimirActividades(ByVal Pstrsql As String, ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(10) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 70)
        Informe.SetAnchoCampo(VCampos, 2, 240)
        Informe.SetAnchoCampo(VCampos, 3, 70)
        Informe.SetAnchoCampo(VCampos, 4, 70)
        Informe.SetAnchoCampo(VCampos, 5, 70)
        Informe.SetAnchoCampo(VCampos, 6, 70)
        Informe.SetAnchoCampo(VCampos, 7, 70)
        Informe.SetAnchoCampo(VCampos, 8, 70)
        Informe.SetAnchoCampo(VCampos, 9, 70)


        'Informe.SetAnchoCampo(VCampos, 11, 70)
        'Informe.SetAnchoCampo(VCampos, 12, 200)


        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        'PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(Pstrsql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        Informe.LlenarArr(VCampos(1), "CODIGO", "Campo1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", "Campo2", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "FUP", "Campo3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "FUS", "Campo4", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "FUA", "Campo5", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "DUA", "Campo6", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "FSA", "Campo7", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "DSA", "Campo8", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "FPP", "Campo9", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf


        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoActividades(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j



        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Cantidad", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
        Informe.LlenarArr(VCampos(4), "Edad", PintArr, PintAlto, 1, 1, 1, 2, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n2", True)
        Informe.CrearTotal("Total", 5, Informe.ACampos)
        Informe.MostrarInformeScript()
    End Sub
    Private Sub LlenarCamposGrupoActividades(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
        Dim Pnivel As NivelReporte = Nothing
        Dim Detalle As Boolean
        Dim StrCampo1 As String = ""
        Dim StrCampo2 As String = ""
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
        StrCampo1 = StrCodigo
        StrCampo2 = StrDescripcion

        PBorde = Pnivel.CboBorde.EditValue
        PintAlto = Pnivel.TxtAlto.EditValue
        Select Case StrCampo
            Case Else


                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), "FUP", "FUS" & PintNivel, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), "FUS", "FUP" & PintNivel, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(5), "FUA", "FUA" & PintNivel, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(6), "DUA", "DUA" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                Informe.LlenarArr(VCampos(7), "FSA", "FSA" & PintNivel, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(8), "DSA", "DSA" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
                Informe.LlenarArr(VCampos(9), "FPP", "FPP" & PintNivel, PintArr, PintAlto, 1, 2, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        End Select


        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)






    End Sub
    Public Function SqlActividades(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        StrCondicion = " Where TblAnimales.estado = TblAnimales.estado" & vbCrLf



        If Forma.ChkFiltro1.Checked Then
            Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
                Case 0, 1, 2
                    StrCondicion += " And cast(left(TblAnimales.FechaNacimiento,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
            End Select

        End If
        If Forma.ChkFiltro2.Checked Then
            Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
                Case 0, 1, 2
                    StrCondicion += " And cast(left(TblAnimales.Fechabaja,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
            End Select

        End If
        If Forma.ChkFiltro3.Checked Then
            StrCondicion += " And TblAnimales.DiasUltimoServicio > 0" & vbCrLf


        End If
        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 0, 1, 2
                '            StrCondicion += " And cast(left(TblAnimales.FechaSActividad,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
        End Select

        StrCondicion += Forma.GrupoReporte.GetCondicion




        'StrCondicion = StrCondicion & Cl_FuncionesBD.GetCondCombo(Forma.HgiCombo2, "TblCitas.StrUsuario")

        Strsql = "Select" & vbCrLf
        Strsql += "Count(TblAnimales.IdAnimal) as Cantidad" & vbCrLf
        Strsql += ",Sum(TblAnimales.Edad) as Edad" & vbCrLf
        Strsql += ",AVG(TblAnimales.DiasUltimoServicio) as DUS" & vbCrLf
        Strsql += ",AVG(TblAnimales.DiasUltimoParto) as DUP" & vbCrLf
        Strsql += ",min(TblAnimales.UActividad) as UA" & vbCrLf
        Strsql += ",min(TblAnimales.FechaUActividad) as FUA" & vbCrLf
        Strsql += ",min(TblAnimales.FechaSActividad) as FSA" & vbCrLf
        Strsql += ",min(TblAnimales.DiasUActividad) as DUA" & vbCrLf
        Strsql += ",min(TblAnimales.DiasSActividad) as DSA" & vbCrLf
        Strsql += ",min(TblAnimales.FechaUltimoParto) as FUP" & vbCrLf
        Strsql += ",min(TblAnimales.FechaUltimoServicio) as  FUS" & vbCrLf
        Strsql += ",min(TblAnimales.FechaParir) as FPP" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblAnimales" & vbCrLf
        Strsql += EvaluarRelaciones()
        Strsql += StrCondicion
        Strsql += "GROUP BY TblAnimales.Estado" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        Return Strsql
    End Function




    Private Sub EvaluarCampos(ByRef PGrupoReporte As GruposReporte)
        Dim j As Integer
        For j = 1 To PGrupoReporte.VItems
            PGrupoReporte.LimpiarCampos(j)
            If PGrupoReporte.AGrupoRep(j).Campo <> "" Then


                With PGrupoReporte.ACampos(j)
                    Select Case Forma.Informe.CboInforme.Text



                        Case "Actividades"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Actividad"
                                    .StrCampoC = " QryGanActividades.Codigo"
                                    .StrCampoD = " QryGanActividades.Descripcion "
                                    RelGanActividad.BolRelacion = True
                                Case "Tipo"
                                    .StrCampoC = " TblTiposAnimal.IdTipo "
                                    .StrCampoD = " TblTiposAnimal.Descripcion "
                                    RelTipo.BolRelacion = True
                                Case "Raza"
                                    .StrCampoC = " TblRazas.IdRaza "
                                    .StrCampoD = " TblRazas.Descripcion "
                                    RelRaza.BolRelacion = True
                                Case "Lote"
                                    .StrCampoC = " TblLotesG.IdLote "
                                    .StrCampoD = " TblLotesG.Descripcion "
                                    RelLoteG.BolRelacion = True
                                Case "Grupo 1"
                                    .StrCampoC = " TblGrupos1.IdGrupo1 "
                                    .StrCampoD = " TblGrupos1.Descripcion "
                                    RelGrupo1.BolRelacion = True
                                Case "Grupo 2"
                                    .StrCampoC = " TblGrupos2.IdGrupo2 "
                                    .StrCampoD = " TblGrupos2.Descripcion "
                                    RelGrupo2.BolRelacion = True
                                Case "Animal"
                                    .StrCampoC = " TblAnimales.IdAnimal "
                                    .StrCampoD = " TblAnimales.Nombre "
                                    '.StrCampo1 = " TblAnimales.FechaUltimoParto "
                                    '.StrCampo2 = " TblAnimales.DiasUltimoParto "
                                    '.StrCampo3 = " TblAnimales.FechaUltimoServicio "
                                    '.StrCampo4 = " TblAnimales.DiasUltimoServicio "
                                    '.StrCampo5 = " TblAnimales.FechaParir"
                                Case "Padre"
                                    .StrCampoC = " TblPadres.IdAnimal "
                                    .StrCampoD = " TblPadres.Nombre "
                                    RelPadre.BolRelacion = True
                                Case "Madre"
                                    .StrCampoC = " TblMadres.IdAnimal "
                                    .StrCampoD = " TblMadres.Nombre "
                                    RelMadre.BolRelacion = True
                                Case "Estado"
                                    .StrCampoC = " TblAnimales.Estado"
                                    .StrCampoD = " TblAnimales.Estado"
                                Case "Sexo"
                                    .StrCampoC = " TblAnimales.Sexo"
                                    .StrCampoD = " TblAnimales.Sexo"
                                Case ""
                                Case Else
                                    Cl_FuncionesForms.NoCampo()


                            End Select
                        Case "Inventario"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Tipo"
                                    .StrCampoC = " TblTiposAnimal.IdTipo "
                                    .StrCampoD = " TblTiposAnimal.Descripcion "
                                    RelTipo.BolRelacion = True
                                Case "Raza"
                                    .StrCampoC = " TblRazas.IdRaza "
                                    .StrCampoD = " TblRazas.Descripcion "
                                    RelRaza.BolRelacion = True
                                Case "Lote"
                                    .StrCampoC = " TblLotesG.IdLote "
                                    .StrCampoD = " TblLotesG.Descripcion "
                                    RelLoteG.BolRelacion = True
                                Case "Grupo 1"
                                    .StrCampoC = " TblGrupos1.IdGrupo1 "
                                    .StrCampoD = " TblGrupos1.Descripcion "
                                    RelGrupo1.BolRelacion = True
                                Case "Grupo 2"
                                    .StrCampoC = " TblGrupos2.IdGrupo2 "
                                    .StrCampoD = " TblGrupos2.Descripcion "
                                    RelGrupo2.BolRelacion = True
                                Case "Animal"
                                    .StrCampoC = " TblAnimales.IdAnimal "
                                    .StrCampoD = " TblAnimales.Nombre "
                                    .StrCampo1 = " TblAnimales.FechaUltimoParto "
                                    .StrCampo2 = " TblAnimales.DiasUltimoParto "
                                    .StrCampo3 = " TblAnimales.FechaUltimoServicio "
                                    .StrCampo4 = " TblAnimales.DiasUltimoServicio "
                                    .StrCampo5 = " TblAnimales.FechaParir"
                                Case "Padre"
                                    .StrCampoC = " TblPadres.IdAnimal "
                                    .StrCampoD = " TblPadres.Nombre "
                                    RelPadre.BolRelacion = True
                                Case "Madre"
                                    .StrCampoC = " TblMadres.IdAnimal "
                                    .StrCampoD = " TblMadres.Nombre "
                                    RelMadre.BolRelacion = True
                                Case "Estado"
                                    .StrCampoC = " TblAnimales.Estado"
                                    .StrCampoD = " TblAnimales.Estado"
                                Case "Sexo"
                                    .StrCampoC = " TblAnimales.Sexo"
                                    .StrCampoD = " TblAnimales.Sexo"
                                Case ""
                                Case Else
                                    Cl_FuncionesForms.NoCampo()


                            End Select
                        Case "Produccion"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Animal"
                                    .StrCampoC = " TblAnimales.IdAnimal "
                                    .StrCampoD = " TblAnimales.Nombre "
                                Case "Estado"
                                    .StrCampoC = " TblAnimales.Estado"
                                    .StrCampoD = " TblAnimales.Estado"

                                Case "Lactancia"
                                    .StrCampoC = "TblProduccion.Parto"
                                    .StrCampoD = "TblProduccion.Parto"
                                Case "Fecha"
                                    .StrCampoC = "TblProduccion.fecha"
                                    .StrCampoD = "cast(TblProduccion.DiaLactancia as int)"

                                Case "Mes"
                                    .StrCampoC = "Year(TblProduccion.fecha)"
                                    .StrCampoD = "Month(TblProduccion.fecha)"



                                Case ""
                                Case Else
                                    Cl_FuncionesForms.NoCampo()



                            End Select

                        Case Else



                    End Select

                End With
                PGrupoReporte.ValidaCamposSel(j, Forma.Informe)
            End If
        Next

    End Sub




    Private Sub QuitaRelaciones()

        RelTipo.BolRelacion = False
        RelGanActividad.BolRelacion = False
        RelRaza.BolRelacion = False
        RelPadre.BolRelacion = False
        RelMadre.BolRelacion = False
        RelLoteG.BolRelacion = False
        RelGrupo1.BolRelacion = False
        RelGrupo2.BolRelacion = False
        


    End Sub
    Private Sub SetRelaciones()
        Select Case Forma.Informe.CboInforme.Text
            Case "Inventario"
                RelTipo.StrRelacion = "LEFT JOIN TblTiposAnimal ON TblAnimales.TipoAnimal = TblTiposAnimal.IdTipo" & vbCrLf
                RelRaza.StrRelacion = "LEFT JOIN TblRazas ON TblAnimales.Raza = TblRazas.IdRaza" & vbCrLf
                RelPadre.StrRelacion = "LEFT JOIN TblAnimales as TblPadres ON TblAnimales.Padre = TblPadres.IdAnimal" & vbCrLf
                RelMadre.StrRelacion = "LEFT JOIN TblAnimales as TblMadres ON TblAnimales.Madre = TblMadres.IdAnimal" & vbCrLf
                RelLoteG.StrRelacion = "LEFT JOIN TblLotesG ON TblAnimales.StrLote = TblLotesG.IdLote" & vbCrLf
                RelGrupo1.StrRelacion = "LEFT JOIN TblGrupos1 ON TblAnimales.Grupo1 = TblGrupos1.IdGrupo1" & vbCrLf
                RelGrupo2.StrRelacion = "LEFT JOIN TblGrupos2 ON TblAnimales.Grupo2 = TblGrupos2.IdGrupo2" & vbCrLf
            Case "Actividades"
                RelGanActividad.StrRelacion = "LEFT JOIN QryGanActividades ON TblAnimales.SActividad = QryGanActividades.Codigo" & vbCrLf
                RelRaza.StrRelacion = "LEFT JOIN TblRazas ON TblAnimales.Raza = TblRazas.IdRaza" & vbCrLf
                RelPadre.StrRelacion = "LEFT JOIN TblAnimales as TblPadres ON TblAnimales.Padre = TblPadres.IdAnimal" & vbCrLf

            Case "Produccion"
                
            Case Else

        End Select

    End Sub

    Public Sub EvaluarListas(ByVal PGrupoReporte As GruposReporte)







        EvaluarCampos(PGrupoReporte)






    End Sub
    Private Function EvaluarRelaciones() As String
        Dim Strsql As String = ""
        If RelTipo.BolRelacion Then
            Strsql += RelTipo.StrRelacion
        End If
        If RelGanActividad.BolRelacion Then
            Strsql += RelGanActividad.StrRelacion
        End If
        If RelRaza.BolRelacion Then
            Strsql += RelRaza.StrRelacion
        End If
        If RelPadre.BolRelacion Then
            Strsql += RelPadre.StrRelacion
        End If
        If RelMadre.BolRelacion Then
            Strsql += RelMadre.StrRelacion
        End If
        If RelLoteG.BolRelacion Then
            Strsql += RelLoteG.StrRelacion
        End If
        If RelGrupo1.BolRelacion Then
            Strsql += RelGrupo1.StrRelacion
        End If
        If RelGrupo2.BolRelacion Then
            Strsql += RelGrupo2.StrRelacion
        End If
        



        Return Strsql

    End Function













End Class
