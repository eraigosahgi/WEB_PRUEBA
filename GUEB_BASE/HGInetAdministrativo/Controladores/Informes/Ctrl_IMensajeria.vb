Imports FworkHgi
Imports System.IO
''' <summary>
''' Clase controladora del formulario Reportes 
''' </summary>
''' <remarks></remarks>

Public Class Ctrl_IMensajeria
    Public Structure Relaciones
        Dim StrRelacion As String
        Dim BolRelacion As Boolean
    End Structure
    Private Forma As FrmIMensajeria
    Dim StrCondicion As String = ""
    Dim IntExpresado As Long = 1
    Dim PintAlto As Integer
    Dim PintArr As Integer

	Dim RelTercero1 As Relaciones
	Dim RelTipoTercero1 As Relaciones
	Dim RelCiudad As Relaciones




    Sub New(ByVal _forma As FrmIMensajeria)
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
                Case "Correos Bloqueados"

					ImprimirCorreosBloqueados(Forma.GrupoReporte, Fuente, Tamano)
				Case "Correos Enviados"

					ImprimirCorreosEnviados(Forma.GrupoReporte, Fuente, Tamano)
                Case Else
                    Cl_FuncionesForms.NoCampo()

            End Select






        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub


    Private Sub QuitaRelaciones()
        RelTercero1.BolRelacion = False
		RelTipoTercero1.BolRelacion = False
		RelCiudad.BolRelacion = False


    End Sub
    Private Sub SetRelaciones()
        Select Case Forma.Informe.CboInforme.Text
            Case "Correos Bloqueados"
                RelTercero1.StrRelacion = "LEFT JOIN TblTerceros  ON TblCorreosBloqueados.Strtercero = TblTerceros.StrIdTercero" & vbCrLf
			Case "Correos Enviados"
				RelTercero1.StrRelacion = "INNER JOIN TblTerceros  ON TblCorreosEnviados.Strtercero = TblTerceros.StrIdTercero" & vbCrLf
				RelTipoTercero1.StrRelacion = "INNER JOIN TblTiposTercero ON TblTerceros.IntTipoTercero = TblTiposTercero.IntIdTipoTercero" & vbCrLf
				RelCiudad.StrRelacion = "INNER JOIN TblCiudades ON TblTerceros.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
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
                        Case "Correos Bloqueados"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Tercero"
                                    .StrCampoC = "TblTerceros.StrIdTercero"
                                    .StrCampoD = "TblTerceros.StrNombre"
                                    RelTercero1.BolRelacion = True
                                Case "Email"
                                    .StrCampoC = ""
                                    .StrCampoD = "TblCorreosBloqueados.Strmail"
                                    .StrCampo1 = "TblCorreosBloqueados.DatFecha"
                                    .StrCampo2 = "TblCorreosBloqueados.StrDescripcion"

                                Case ""
                                Case Else
                                    Cl_FuncionesForms.NoCampo()
                            End Select
						Case "Correos Enviados"
							Select Case PGrupoReporte.AGrupoRep(j).Campo
								Case "Ciudad"
									.StrCampoC = "TblCiudades.StrIdCiudad"
									.StrCampoD = "TblCiudades.StrDescripcion"
									RelCiudad.BolRelacion = True
								Case "Tercero"
									.StrCampoC = "TblTerceros.StrIdTercero"
									.StrCampoD = "TblTerceros.StrNombre"
								Case "TipoTercero"
									.StrCampoC = "TblTiposTercero.IntIdTipoTercero"
									.StrCampoD = "TblTiposTercero.StrDescripcion"
									RelTipoTercero1.BolRelacion = True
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

        If RelTercero1.BolRelacion Then
            Strsql += RelTercero1.StrRelacion
		End If
		If RelTipoTercero1.BolRelacion Then
			Strsql += RelTipoTercero1.StrRelacion
		End If
		If RelCiudad.BolRelacion Then
			Strsql += RelCiudad.StrRelacion
		End If
        
        Return Strsql

    End Function
    Public Sub CargarComboLista(ByVal Pinforme As String)
        Select Case Pinforme

            Case "Correos Bloqueados"
                ReDim Forma.GrupoReporte.ALista(1)
                Forma.GrupoReporte.ALista(0) = "Tercero"
                Forma.GrupoReporte.ALista(1) = "Email"
                
			Case "Correos Enviados"
				ReDim Forma.GrupoReporte.ALista(3)
				Forma.GrupoReporte.ALista(0) = "Ciudad"
				Forma.GrupoReporte.ALista(1) = "Detalle"
				Forma.GrupoReporte.ALista(2) = "Tercero"
				Forma.GrupoReporte.ALista(3) = "TipoTercero"

            Case Else
                Cl_FuncionesForms.NoCampo()
        End Select
    End Sub

    Private Sub ImprimirCorreosBloqueados(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(20) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 100)
        Informe.SetAnchoCampo(VCampos, 2, 300)
        Informe.SetAnchoCampo(VCampos, 3, 100)
        Informe.SetAnchoCampo(VCampos, 4, 300)
        Informe.SetAnchoCampo(VCampos, 5, 100)
        

        StrSql = SqlCorreosBloqueados(Forma.GrupoReporte)
        PstrInforme = Forma.Informe.Titulo.Text
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        'PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82


        Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "DETALLE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoCorreosBloqueados(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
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
    Public Function SqlCorreosBloqueados(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        StrCondicion = " Where TblCorreosBloqueados.StrTercero = TblCorreosBloqueados.StrTercero" & vbCrLf
        If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
            StrCondicion += "And cast(left(TblCorreosBloqueados.DatFecha,11) as datetime) >= '" & Cl_VariablesGlobales.FechaInicial & "'" & vbCrLf
            StrCondicion += "And cast(left(TblCorreosBloqueados.DatFecha,11) as datetime) <= '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
        Else
            StrCondicion += "And cast(left(TblCorreosBloqueados.DatFecha,11) as datetime) >= '" & Forma.Intervalo.FechaI.Text & "'" & vbCrLf
            StrCondicion += "And cast(left(TblCorreosBloqueados.DatFecha,11) as datetime) <= '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
        End If
        StrCondicion += Forma.GrupoReporte.GetCondicion

        Strsql = " Select  IntTipo as Tercero1"

        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql = Strsql & " FROM TblCorreosBloqueados "
        Strsql = Strsql & EvaluarRelaciones()
        Strsql = Strsql & StrCondicion
        Strsql = Strsql & "GROUP BY TblCorreosBloqueados.IntTipo"
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf
        'If PDetalle.BolRelacion Then
        'Strsql = Strsql & " ORDER BY TblEventos.DatFecha"
        'End If
        Return Strsql
    End Function
    Private Sub LlenarCamposGrupoCorreosBloqueados(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Detalle1"
                
        End Select

        Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 3, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        'Informe.ImprimeDet(PGrupoNivel, PintNivel, VCampos, StrCampo1, StrCampo2, Pnivel, pBolNegrilla, PsoloGrupo)
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub

	Private Sub ImprimirCorreosEnviados(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
		Dim PstrInforme As String
		Dim PstrCaracteristicas As String
		Dim Informe As New Cl_Informes(Forma)
		Dim StrSql As String
		Forma.GrupoReporte.ValidaGrupos()
		Dim VCampos(20) As Cl_VariablesGlobales.CamposInf

		Informe.SetAnchoCampo(VCampos, 1, 100)
		Informe.SetAnchoCampo(VCampos, 2, 240)
		Informe.SetAnchoCampo(VCampos, 3, 70)
		Informe.SetAnchoCampo(VCampos, 4, 200)
		Informe.SetAnchoCampo(VCampos, 5, 200)

		StrSql = SqlCorreosEnviados(Forma.GrupoReporte)
		PstrInforme = Forma.Informe.Titulo.Text
		PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
		'PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.ExpresadoEn.Text
		PstrInforme = UCase(PstrInforme)
		PstrCaracteristicas = UCase(PstrCaracteristicas)

		Informe.CrearInforme(StrSql, PstrInforme)


		Array.Resize(Informe.ACampos, 0)
		PintAlto = 15
		PintArr = 82


		Informe.LlenarArr(VCampos(1), "CODIGO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(2), "DESCRIPCION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(3), "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(4), "ASUNTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(5), "RESULTADO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


		Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
		Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
		Dim i As Integer
		For j = 1 To PGrupoReporte.VUltimo
			i = PGrupoReporte.VUltimo - j + 1
			LlenarCamposGrupoCorreosEnviados(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
		Next j

		Array.Resize(Informe.ACampos, 0)
		PintArr = 10
		PintAlto = 15
		Dim PbolNegrilla As Boolean = True
		Dim Pborde As Integer = 0
		
		Informe.CrearTotal("Total", 5, Informe.ACampos)
		Informe.MostrarInformeScript()

	End Sub
	Public Function SqlCorreosEnviados(ByVal PGruponivel As GruposReporte) As String
		Dim Strsql As String
		QuitaRelaciones()
		SetRelaciones()
		EvaluarListas(PGruponivel)
		StrCondicion = " Where TblCorreosEnviados.StrTercero = TblCorreosEnviados.StrTercero" & vbCrLf
		If Forma.Intervalo.OptIntervalo.EditValue = "Periodo" Then
			StrCondicion += "And cast(left(TblCorreosEnviados.DatFecha,11) as datetime) >= '" & Cl_VariablesGlobales.FechaInicial & "'" & vbCrLf
			StrCondicion += "And cast(left(TblCorreosEnviados.DatFecha,11) as datetime) <= '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
		Else
			StrCondicion += "And cast(left(TblCorreosEnviados.DatFecha,11) as datetime) >= '" & Forma.Intervalo.FechaI.Text & "'" & vbCrLf
			StrCondicion += "And cast(left(TblCorreosEnviados.DatFecha,11) as datetime) <= '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
		End If
		StrCondicion += Forma.GrupoReporte.GetCondicion

		RelTercero1.BolRelacion = True

		Strsql = " Select cast(left(DatFecha,11) as date) as Fecha"
		Strsql += " , StrAsunto as Asunto"
		Strsql += " , StrResultado as Resultado"
		Strsql += " , TblCorreosEnviados.StrMail as Mail"
		Strsql += " , TblCorreosEnviados.IntEnvio as Envio"
		Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
		Strsql = Strsql & " FROM TblCorreosEnviados "
		Strsql = Strsql & EvaluarRelaciones()
		Strsql = Strsql & StrCondicion
		Return Strsql
	End Function
	Private Sub LlenarCamposGrupoCorreosEnviados(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
			Case "Ciudad", "Tercero", "TipoTercero"
				Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
			Case "Detalle"
				Informe.LlenarArr(VCampos(1), "Envio", "Envio" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(2), "Mail", "Mail" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(3), "Fecha", "Fecha" & PintNivel, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(4), "Asunto", "Asunto" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(5), "Resultado", "Resultado" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		End Select

		

		Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
	End Sub
End Class
