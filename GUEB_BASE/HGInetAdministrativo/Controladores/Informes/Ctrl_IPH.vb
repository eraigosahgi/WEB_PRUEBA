Imports FworkHgi
Imports System.IO
''' <summary>
''' Clase controladora del formulario Reportes 
''' </summary>
''' <remarks></remarks>

Public Class Ctrl_IPH
    Public Structure Relaciones
        Dim StrRelacion As String
        Dim BolRelacion As Boolean
    End Structure
    Private Forma As FrmIPh
    Dim StrCondicion As String = ""
    Dim IntExpresado As Long = 1
    Dim PintAlto As Integer
    Dim PintArr As Integer

    Dim RelArrendatario As Relaciones
    Dim RelPropietario As Relaciones
    Dim RelRepresentante As Relaciones
    Dim RelPropietarios As Relaciones
    Dim RelPropietariosTer As Relaciones
    Dim RelCiudad As Relaciones
    Dim RelInmueble As Relaciones
    Dim RelTercero As Relaciones
    Dim RelProducto As Relaciones
    Dim RelVotacion As Relaciones
    Dim PVendedor As Relaciones
    Dim FormatoI As String = "#,###"



    Sub New(ByVal _forma As FrmIPh)
        Forma = _forma
    End Sub



    Private Sub QuitaRelaciones()

        RelArrendatario.BolRelacion = False
        RelPropietario.BolRelacion = False
        RelPropietarios.BolRelacion = False
        RelPropietariosTer.BolRelacion = False
        RelCiudad.BolRelacion = False
        RelRepresentante.BolRelacion = False
        RelInmueble.BolRelacion = False
        RelTercero.BolRelacion = False
        RelProducto.BolRelacion = False
        PVendedor.BolRelacion = False
        RelVotacion.BolRelacion = False



    End Sub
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
                Case "Asambleas"
                    ImprimirAsambleas(Forma.GrupoReporte, Fuente, Tamano)
                Case "Facturacion"
                    ImprimirFacturacion(Forma.GrupoReporte, Fuente, Tamano)
                Case "Facturacion Local"
                    ImprimirFacturacionLocal(Forma.GrupoReporte, Fuente, Tamano)
                Case "Inmuebles"
                    ImprimirInmueble(Forma.GrupoReporte, Fuente, Tamano)
                Case "Novedades"
                    ImprimirNovedades(Forma.GrupoReporte, Fuente, Tamano)
                Case "Votaciones"
                    ImprimirVotaciones(Forma.GrupoReporte, Fuente, Tamano)
                Case Else
                    Cl_FuncionesForms.NoCampo()
            End Select






        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub SetRelaciones()
        Select Case Forma.Informe.CboInforme.Text
            Case "Asambleas"
                RelTercero.StrRelacion = "INNER JOIN TblTerceros ON TblAsambleasDetalle.StrAsistente = TblTerceros.StrIdTercero" & vbCrLf
                RelInmueble.StrRelacion = "LEFT JOIN TblLocales ON TblAsambleasDetalle.StrLocal = TblLocales.StrIdLocal" & vbCrLf
            Case "Facturacion"
                RelProducto.StrRelacion = "LEFT JOIN TblProductos ON TblFacturaSerie.StrProducto = TblProductos.StrIdProducto" & vbCrLf
                RelInmueble.StrRelacion = "LEFT JOIN TblLocales ON TblFacturaSerie.StrLocal = TblLocales.StrIdLocal" & vbCrLf
                RelTercero.StrRelacion = " LEFT JOIN TblTerceros ON TblFacturaSerie.StrTercero = TblTerceros.StrIdTercero" & vbCrLf

            Case "Inmuebles"
                RelArrendatario.StrRelacion = " LEFT JOIN TblTerceros ON TblLocales.StrArrendatario = TblTerceros.StrIdTercero" & vbCrLf
                RelPropietario.StrRelacion = " LEFT JOIN TblTerceros AS TblTercerosP ON TblLocales.StrPropietario = TblTercerosP.StrIdTercero" & vbCrLf
                RelPropietarios.StrRelacion = " LEFT JOIN TblLocalesPropietarios  ON TblLocales.StridLocal = TblLocalesPropietarios.StrLocal" & vbCrLf
                RelPropietariosTer.StrRelacion = " LEFT JOIN TblTerceros  AS TblPropietariosTer ON TblLocalesPropietarios.StrPropietario = TblPropietariosTer.StrIdTercero" & vbCrLf
                RelRepresentante.StrRelacion = " LEFT JOIN TblTerceros  AS TblRepresentante ON TblPropietariosTer.StrRepresentante = TblRepresentante.StrIdTercero" & vbCrLf
                RelCiudad.StrRelacion = " LEFT JOIN TblCiudades   ON TblPropietariosTer.StrCiudad = TblCiudades.StrIdCiudad" & vbCrLf
            Case "Novedades"
                RelTercero.StrRelacion = " LEFT JOIN TblTerceros ON TblNovedadesDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
                RelProducto.StrRelacion = " LEFT JOIN TblProductos ON TblNovedadesDocumentos.StrProducto = TblProductos.StrIdProducto" & vbCrLf
                PVendedor.StrRelacion = " LEFT JOIN TblVendedores ON TblNovedadesDocumentos.StrVendedor = TblVendedores.StrIdVendedor" & vbCrLf
                RelInmueble.StrRelacion = " LEFT JOIN TblLocales ON TblNovedadesDocumentos.StrDoc = TblLocales.StrIdLocal" & vbCrLf
            Case "Facturacion Local"
                RelInmueble.StrRelacion = "LEFT JOIN TblLocales ON TblFacturaSerie.StrLocal = TblLocales.StrIdLocal" & vbCrLf
                RelTercero.StrRelacion = " LEFT JOIN TblTerceros ON TblFacturaSerie.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
            Case "Votaciones"
                RelTercero.StrRelacion = "INNER JOIN TblTerceros ON TblAsambleasDetalle.StrAsistente = TblTerceros.StrIdTercero" & vbCrLf
                RelInmueble.StrRelacion = "LEFT JOIN TblLocales ON TblAsambleasDetalle.StrLocal = TblLocales.StrIdLocal" & vbCrLf
                RelVotacion.StrRelacion = "inner JOIN TblVotaciones ON TblVotacionesDetalle.DatFecha = TblVotaciones.DatFecha and TblVotaciones.IntIdVotacion = TblVotacionesDetalle.IntIdVotacion" & vbCrLf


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
            With PGrupoReporte.ACampos(j)
                Select Case Forma.Informe.CboInforme.Text
                    Case "Asambleas"
                        Select Case PGrupoReporte.AGrupoRep(j).Campo
                            Case "Asamblea"
                                .StrCampoC = "TblAsambleas.datIdFecha"
                                .StrCampoD = "TblAsambleas.StrDescripcion"
                            Case "Inmueble"
                                .StrCampoC = " TblLocales.StrIdLocal "
                                .StrCampoD = " TblLocales.StrDescripcion "
                                RelInmueble.BolRelacion = True
                            Case "Tercero"
                                .StrCampoC = "TblTerceros.StrIdTercero"
                                .StrCampoD = "TblTerceros.StrNombre"
                                RelTercero.BolRelacion = True
                            Case ""
                            Case Else
                                Cl_FuncionesForms.NoCampo()

                        End Select
                    Case "Facturacion"
                        Select Case PGrupoReporte.AGrupoRep(j).Campo
                            Case "Producto"
                                .StrCampoC = "TblProductos.StrIdProducto"
                                .StrCampoD = "TblProductos.StrDescripcion"
                                RelProducto.BolRelacion = True
                            Case "Tercero"
                                .StrCampoC = "TblTerceros.StrIdTercero"
                                .StrCampoD = "TblTerceros.StrNombre"
                                RelTercero.BolRelacion = True
                            Case "Inmueble"
                                .StrCampoC = " TblLocales.StrIdLocal "
                                .StrCampoD = " TblLocales.StrDescripcion "
                                RelInmueble.BolRelacion = True
                            Case ""
                            Case Else
                                Cl_FuncionesForms.NoCampo()

                        End Select
                    Case "Facturacion Local"
                        Select Case PGrupoReporte.AGrupoRep(j).Campo
                            Case "Tercero"
                                .StrCampoC = "TblTerceros.StrIdTercero"
                                .StrCampoD = "TblTerceros.StrNombre"
                                RelTercero.BolRelacion = True
                            Case "Inmueble"
                                .StrCampoC = " TblLocales.StrIdLocal "
                                .StrCampoD = " TblLocales.StrDescripcion "
                                RelInmueble.BolRelacion = True
                            Case ""
                            Case Else
                                Cl_FuncionesForms.NoCampo()
                        End Select
                    Case "Inmuebles"
                        Select Case PGrupoReporte.AGrupoRep(j).Campo
                            Case "Arrendatario"
                                .StrCampoC = " TblTerceros.StrIdTercero "
                                .StrCampoD = " TblTerceros.StrNombre "
                                RelArrendatario.BolRelacion = True
                            Case "Propietario"
                                .StrCampoC = " TblTercerosP.StrIdTercero "
                                .StrCampoD = " TblTercerosP.StrNombre "
                                '.StrCampo1 = " TblRepresentante.StrNombre "
                                .StrCampo2 = " TblTercerosP.StrDireccion "
                                '.StrCampo3 = " Tblciudades.StrDescripcion "
                                .StrCampo4 = " TblTercerosP.StrTelefono "
                                '.StrCampo5 = " TblLocalesPropietarios.intporcentaje "
                                RelPropietario.BolRelacion = True
                            Case "Propietarios"
                                .StrCampoC = " TblPropietariosTer.StrIdTercero "
                                .StrCampoD = " TblPropietariosTer.StrNombre "
                                .StrCampo1 = " TblRepresentante.StrNombre "
                                .StrCampo2 = " TblPropietariosTer.StrDireccion "
                                .StrCampo3 = " Tblciudades.StrDescripcion "
                                .StrCampo4 = " TblPropietariosTer.StrTelefono "
                                .StrCampo5 = " TblLocalesPropietarios.intporcentaje "
                                RelPropietarios.BolRelacion = True
                                RelPropietariosTer.BolRelacion = True
                                RelRepresentante.BolRelacion = True
                                RelCiudad.BolRelacion = True
                            Case "Tipo"
                                .StrCampoC = " TblLocales.IntTipoLocal "
                                .StrCampoD = ""
                            Case "Inmueble"
                                .StrCampoC = " TblLocales.StrIdLocal "
                                .StrCampoD = " TblLocales.StrDescripcion "
                                .StrCampo1 = " TblTerceros.StrNombre "
                                RelArrendatario.BolRelacion = True
                                RelInmueble.BolRelacion = True
                            Case ""
                            Case Else
                                Cl_FuncionesForms.NoCampo()
                        End Select
                    Case "Novedades"
                        Select Case PGrupoReporte.AGrupoRep(j).Campo
                            Case "Tercero"
                                .StrCampoC = " TblTerceros.StrIdTercero "
                                .StrCampoD = " TblTerceros.StrNombre "
                                RelTercero.BolRelacion = True
                            Case "Producto"
                                .StrCampoC = " TblProductos.StrIdProducto "
                                .StrCampoD = " TblProductos.StrDescripcion "
                                .StrCampoO = " TblProductos.StrOrden "

                                RelProducto.BolRelacion = True
                            Case "Inmueble"
                                .StrCampoC = " TblLocales.StrIdLocal "
                                .StrCampoD = " TblLocales.StrDescripcion "
                                RelInmueble.BolRelacion = True
                            Case "Detalle"
                                .StrCampoC = " TblTerceros.StrIdTercero "
                                .StrCampoD = " TblTerceros.StrNombre "
                                .StrCampo1 = " TblNovedadesDocumentos.StrDoc "
                                .StrCampo2 = " TblNovedadesDocumentos.StrDocumentoRef "
								.StrCampo3 = " TblNovedadesDocumentos.StrSerie "
								.StrCampo4 = " TblNovedadesDocumentos.StrSerie1 "

                                RelTercero.BolRelacion = True
                            Case ""

                            Case Else
                                Cl_FuncionesForms.NoCampo()
                        End Select
                    Case "Votaciones"
                        Select Case PGrupoReporte.AGrupoRep(j).Campo
                            Case "Asamblea"
                                .StrCampoC = "TblAsambleas.datIdFecha"
                                .StrCampoD = "TblAsambleas.StrDescripcion"
                            Case "Inmueble"
                                .StrCampoC = " TblLocales.StrIdLocal "
                                .StrCampoD = " TblLocales.StrDescripcion "
                                RelInmueble.BolRelacion = True
                            Case "Tercero"
                                .StrCampoC = "TblTerceros.StrIdTercero"
                                .StrCampoD = "TblTerceros.StrNombre"
                                RelTercero.BolRelacion = True
                            Case "Votacion"
                                .StrCampoC = "TblVotaciones.IntIdVotacion"
                                .StrCampoD = "TblVotaciones.StrVotacion"
                                RelVotacion.BolRelacion = True
                            Case "Voto"
                                .StrCampoC = "TblVotacionesDetalle.StrRespuesta"
                                .StrCampoC = ""
                                .StrCampoD = "TblVotacionesDetalle.StrRespuesta"

                            Case ""
                            Case Else
                                Cl_FuncionesForms.NoCampo()

                        End Select
                    Case Else
                        Cl_FuncionesForms.NoCampo()
                End Select
            End With

        Next

    End Sub
    Public Sub CargarComboLista(ByVal Pinforme As String)
        Select Case Pinforme

            Case "Asambleas"
                ReDim Forma.GrupoReporte.ALista(2)
                Forma.GrupoReporte.ALista(0) = "Asamblea"
                Forma.GrupoReporte.ALista(1) = "Inmueble"
                Forma.GrupoReporte.ALista(2) = "Tercero"
                
            Case "Facturacion"
                ReDim Forma.GrupoReporte.ALista(2)
                Forma.GrupoReporte.ALista(0) = "Producto"
                Forma.GrupoReporte.ALista(1) = "Inmueble"
                Forma.GrupoReporte.ALista(2) = "Tercero"
            Case "Facturacion Local"
                ReDim Forma.GrupoReporte.ALista(1)
                Forma.GrupoReporte.ALista(0) = "Inmueble"
                Forma.GrupoReporte.ALista(1) = "Tercero"
                
            Case "Inmuebles"
                ReDim Forma.GrupoReporte.ALista(4)
                Forma.GrupoReporte.ALista(0) = "Arrendatario"
                Forma.GrupoReporte.ALista(1) = "Inmueble"
                Forma.GrupoReporte.ALista(2) = "Propietario"
                Forma.GrupoReporte.ALista(3) = "Propietarios"
                Forma.GrupoReporte.ALista(4) = "Tipo"
            Case "Novedades"
                ReDim Forma.GrupoReporte.ALista(4)
                Forma.GrupoReporte.ALista(0) = "Tercero"
                Forma.GrupoReporte.ALista(1) = "Inmueble"
                Forma.GrupoReporte.ALista(2) = "Producto"
                Forma.GrupoReporte.ALista(3) = "Vendedor"
                Forma.GrupoReporte.ALista(4) = "Detalle"
            Case "Votaciones"
                ReDim Forma.GrupoReporte.ALista(4)
                Forma.GrupoReporte.ALista(0) = "Asamblea"
                Forma.GrupoReporte.ALista(1) = "Inmueble"
                Forma.GrupoReporte.ALista(2) = "Tercero"
                Forma.GrupoReporte.ALista(3) = "Votacion"
                Forma.GrupoReporte.ALista(4) = "Voto"
            Case Else
                Cl_FuncionesForms.NoCampo()
        End Select
    End Sub
    Private Function EvaluarRelaciones() As String
        Dim Strsql As String = ""
        If RelArrendatario.BolRelacion Then
            Strsql = Strsql & RelArrendatario.StrRelacion
        End If
        If RelPropietario.BolRelacion Then
            Strsql = Strsql & RelPropietario.StrRelacion
        End If
        If RelPropietarios.BolRelacion Then
            Strsql = Strsql & RelPropietarios.StrRelacion
        End If
        If RelPropietariosTer.BolRelacion Then
            Strsql = Strsql & RelPropietariosTer.StrRelacion
        End If
        If RelCiudad.BolRelacion Then
            Strsql = Strsql & RelCiudad.StrRelacion
        End If
        If RelRepresentante.BolRelacion Then
            Strsql = Strsql & RelRepresentante.StrRelacion
        End If
        If RelInmueble.BolRelacion Then
            Strsql = Strsql & RelInmueble.StrRelacion
        End If

        If RelTercero.BolRelacion Then
            Strsql = Strsql & RelTercero.StrRelacion
        End If
        If RelProducto.BolRelacion Then
            Strsql = Strsql & RelProducto.StrRelacion
        End If
        If PVendedor.BolRelacion Then
            Strsql = Strsql & Pvendedor.StrRelacion
        End If

        If RelVotacion.BolRelacion Then
            Strsql = Strsql & RelVotacion.StrRelacion
        End If


        Return Strsql

    End Function

    
    Private Sub ImprimirInmueble(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(23) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 70)
        Informe.SetAnchoCampo(VCampos, 2, 150)
        Informe.SetAnchoCampo(VCampos, 3, 180)
        Informe.SetAnchoCampo(VCampos, 4, 80)
        Informe.SetAnchoCampo(VCampos, 5, 80)
        Informe.SetAnchoCampo(VCampos, 6, 80)
        Informe.SetAnchoCampo(VCampos, 7, 80)
        Informe.SetAnchoCampo(VCampos, 8, 80)

        Informe.SetAnchoCampo(VCampos, 11, 0)
        Informe.SetAnchoCampo(VCampos, 12, 200)
        Informe.SetAnchoCampo(VCampos, 13, 200)
        Informe.SetAnchoCampo(VCampos, 14, 180)
        Informe.SetAnchoCampo(VCampos, 15, 100)
        Informe.SetAnchoCampo(VCampos, 16, 80)
        Informe.SetAnchoCampo(VCampos, 17, 40)

        Informe.SetAnchoCampo(VCampos, 21, 70)
        Informe.SetAnchoCampo(VCampos, 22, 300)
        Informe.SetAnchoCampo(VCampos, 23, 30)



        StrSql = SqlInmuebles(Forma.GrupoReporte)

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


        If PGrupoReporte.MuestraDetalle("Inmueble") Then
            'Informe.LlenarArr(VCampos(3), "ARRENDATARIO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(3), "", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Else
            Informe.LlenarArr(VCampos(3), "INMUEBLES", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End If
        Informe.LlenarArr(VCampos(4), "AREA 1", "Col1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "AREA 2", "Col2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "COEF 1", "Col3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "COEF 2", "Col4", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "COEF 3", "Col5", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposgGrupoInmueble(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j





        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Area1", PintArr, PintAlto, 1, 1, 1, 5, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True)
        Informe.LlenarArr(VCampos(4), "Area1A", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n2", True)
        Informe.LlenarArr(VCampos(5), "Area2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n2", True)
        Informe.LlenarArr(VCampos(6), "Coeficiente1", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n5", True)
        Informe.LlenarArr(VCampos(7), "Coeficiente2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n5", True)
        Informe.LlenarArr(VCampos(8), "Coeficiente3", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n5", True)


        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Private Sub LlenarCamposgGrupoInmueble(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Inmueble"

                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
                'Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(3), "", PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), "Area1", "Area1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n2", True)
                Informe.LlenarArr(VCampos(5), "Area2", "Area2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n2", True)
                Informe.LlenarArr(VCampos(6), "Coeficiente1", "Coeficiente1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n5", False)
                Informe.LlenarArr(VCampos(7), "Coeficiente2", "Coeficiente2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n5", False)
                Informe.LlenarArr(VCampos(8), "Coeficiente3", "Coeficiente3" & PintNivel, PintArr, PintAlto, 1, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n5", False)
            Case "Propietarios"

                Informe.LlenarArr(VCampos(11), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, , True)
                Informe.LlenarArr(VCampos(12), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, , True)
                Informe.LlenarArr(VCampos(13), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, , True)
                Informe.LlenarArr(VCampos(14), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, , True)
                Informe.LlenarArr(VCampos(15), Campo(3), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, , True)
                Informe.LlenarArr(VCampos(16), Campo(4), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(17), Campo(5), PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIPorcentaje, False)


            Case Else
                Informe.LlenarArr(VCampos(21), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(22), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", True, "", True)
                Informe.LlenarArr(VCampos(23), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



        End Select
        'Informe.LlenarArr(VCampos(4), "Area1", "Area1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n2", True)
        'Informe.LlenarArr(VCampos(5), "Area2", "Area2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n2", True)
        'Informe.LlenarArr(VCampos(6), "Coeficiente1", "Coeficiente1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n6", False)
        'Informe.LlenarArr(VCampos(7), "Coeficiente2", "Coeficiente2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n6", False)
        'Informe.LlenarArr(VCampos(8), "Coeficiente3", "Coeficiente3" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n6", False)

        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)

    End Sub
    Private Function SqlInmuebles(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        StrCondicion = " Where TblLocales.StrIdLocal <> '0'"
        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion
        Strsql = "Select " & vbCrLf
        Strsql += "Sum(TblLocales.IntArea1) as Area1" & vbCrLf
        Strsql += ",Sum(TblLocales.IntArea2) as Area2" & vbCrLf
        Strsql += ",Sum(TblLocales.IntCoef1) as Coeficiente1" & vbCrLf
        Strsql += ",Sum(TblLocales.IntCoef2) as Coeficiente2" & vbCrLf
        Strsql += ",Sum(TblLocales.IntCoef3) as Coeficiente3" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblLocales " & vbCrLf
        Strsql += EvaluarRelaciones()
        Strsql += StrCondicion
        Strsql += "GROUP BY TblLocales.StrIdLocal" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf

        Return Strsql
    End Function

    
    Private Sub ImprimirFacturacion(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(5) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 100)
        Informe.SetAnchoCampo(VCampos, 2, 400)
        Informe.SetAnchoCampo(VCampos, 3, 100)
        Informe.SetAnchoCampo(VCampos, 4, 100)
        Informe.SetAnchoCampo(VCampos, 5, 100)

        StrSql = SqlFacturacion(Forma.GrupoReporte)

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



        Informe.LlenarArr(VCampos(3), "CANTIDAD", "Col3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "VALOR ", "Col4", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "VALOR TOTAL", "Col5", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoFacturacion(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j





        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Cantidad", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, True)
        'Informe.LlenarArr(VCampos(4), "ValorU", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, True)
        Informe.LlenarArr(VCampos(5), "ValorT", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, True)




        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Private Function SqlFacturacion(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        StrCondicion = " Where Grupo >= 0" & vbCrLf
        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion
        Strsql = "Select TblFacturaSerie.Grupo as Grupo" & vbCrLf
        Strsql += ",Sum(TblFacturaSerie.IntCantidad) as Cantidad" & vbCrLf
        Strsql += ",Sum(TblFacturaSerie.IntValor) as ValorU" & vbCrLf
        Strsql += ",Sum(TblFacturaSerie.IntCantidad * TblFacturaSerie.IntValor) as ValorT" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblFacturaSerie" & vbCrLf
        Strsql += EvaluarRelaciones()
        Strsql += StrCondicion
        Strsql += " GROUP BY TblFacturaSerie.Grupo" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf


        Return Strsql
    End Function
    Private Sub LlenarCamposGrupoFacturacion(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Detalle"



        End Select
        Informe.LlenarArr(VCampos(3), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidadPH, True)
        Informe.LlenarArr(VCampos(4), "ValorU", "ValorU" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, True)
        Informe.LlenarArr(VCampos(5), "ValorT", "ValorT" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, True)
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)

    End Sub

    Private Sub ImprimirFacturacionLocal(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim AnchoCampo As Double = 70

        FormatoI = Cl_VariablesGlobales.FormatoIValor
        FormatoI = "#,##0"

        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(11) As Cl_VariablesGlobales.CamposInf
        AnchoCampo = 60

        Informe.SetAnchoCampo(VCampos, 1, 80)
        Informe.SetAnchoCampo(VCampos, 2, 140)
        Informe.SetAnchoCampo(VCampos, 3, AnchoCampo)
        Informe.SetAnchoCampo(VCampos, 4, AnchoCampo)
        Informe.SetAnchoCampo(VCampos, 5, AnchoCampo)
        Informe.SetAnchoCampo(VCampos, 6, AnchoCampo)
        Informe.SetAnchoCampo(VCampos, 7, AnchoCampo)
        Informe.SetAnchoCampo(VCampos, 8, AnchoCampo)
        Informe.SetAnchoCampo(VCampos, 9, AnchoCampo)
        Informe.SetAnchoCampo(VCampos, 10, AnchoCampo)
        Informe.SetAnchoCampo(VCampos, 11, 100)

        StrSql = SqlFacturacionLocal(Forma.GrupoReporte)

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
        Informe.LlenarArr(VCampos(3), Forma.CboColumna1.Text, "Col1", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), Forma.CboColumna2.Text, "Col2", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), Forma.CboColumna3.Text, "Col3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), Forma.CboColumna4.Text, "Col4", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), Forma.CboColumna5.Text, "Col5", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), Forma.CboColumna6.Text, "Col6", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), Forma.CboColumna7.Text, "Col7", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(10), Forma.CboColumna8.Text, "Col8", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



        Informe.LlenarArr(VCampos(11), "TOTAL", "TOTAL", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoFacturacionLocal(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j





        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(1), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        If Forma.CboColumna1.Text <> "" Then
            Informe.LlenarArr(VCampos(3), Forma.CboColumna1.Text, "Col1", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)
        End If
        If Forma.CboColumna2.Text <> "" Then
            Informe.LlenarArr(VCampos(4), Forma.CboColumna2.Text, "Col2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)
        End If

        If Forma.CboColumna3.Text <> "" Then
            Informe.LlenarArr(VCampos(5), Forma.CboColumna3.Text, "Col3", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)
        End If

        If Forma.CboColumna4.Text <> "" Then
            Informe.LlenarArr(VCampos(6), Forma.CboColumna4.Text, "Col4", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)
        End If
        If Forma.CboColumna5.Text <> "" Then
            Informe.LlenarArr(VCampos(7), Forma.CboColumna5.Text, "Col5", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)
        End If
        If Forma.CboColumna6.Text <> "" Then
            Informe.LlenarArr(VCampos(8), Forma.CboColumna6.Text, "Col6", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)
        End If
        If Forma.CboColumna7.Text <> "" Then
            Informe.LlenarArr(VCampos(9), Forma.CboColumna7.Text, "Col7", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)
        End If
        If Forma.CboColumna8.Text <> "" Then
            Informe.LlenarArr(VCampos(10), Forma.CboColumna8.Text, "Col8", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)
        End If

        Informe.LlenarArr(VCampos(11), "Total", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)




        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Private Function SqlFacturacionLocal(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        StrCondicion = " Where Grupo >= 0" & vbCrLf
        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion
        Strsql = "Select TblFacturaSerie.Grupo as Grupo" & vbCrLf
        Strsql += ",Sum(TblFacturaSerie.IntCantidad) as Cantidad" & vbCrLf
        Strsql += ",Sum(TblFacturaSerie.IntValor) as ValorU" & vbCrLf
        Strsql += ",Sum(TblFacturaSerie.IntCantidad * TblFacturaSerie.IntValor) as ValorT" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblFacturaSerie" & vbCrLf
        Strsql += EvaluarRelaciones()
        Strsql += StrCondicion
        Strsql += " GROUP BY TblFacturaSerie.Grupo" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf

        Strsql = "Select TblFacturaSerie.Grupo as Grupo" & vbCrLf
        'Strsql += ",Sum(TblFacturaSerie.IntCantidad * TblProductos.IntPrecio1) as Total" & vbCrLf
        Strsql += ",Sum(TblFacturaSerie.IntCantidad * TblFacturaSerie.IntValor) as Total" & vbCrLf
        'Strsql += ",Sum(CASE TblFacturaSerie.StrProducto When '" & Forma.CboColumna2.Text & "' THEN TblFacturaSerie.IntCantidad  ELSE 0 END) AS '" & Forma.CboColumna2.Text & "'" & vbCrLf

        Strsql += TraerProducto(Forma.CboColumna1.Text)
        Strsql += TraerProducto(Forma.CboColumna2.Text)
        Strsql += TraerProducto(Forma.CboColumna3.Text)
        Strsql += TraerProducto(Forma.CboColumna4.Text)
        Strsql += TraerProducto(Forma.CboColumna5.Text)
        Strsql += TraerProducto(Forma.CboColumna6.Text)
        Strsql += TraerProducto(Forma.CboColumna7.Text)
        Strsql += TraerProducto(Forma.CboColumna8.Text)
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblFacturaSerie" & vbCrLf
        Strsql += "LEFT JOIN TblProductos ON TblFacturaSerie.StrProducto = TblProductos.StrIdProducto" & vbCrLf
        Strsql += EvaluarRelaciones()
        Strsql += StrCondicion
        Strsql += " And TblFacturaSerie.StrProducto in ("
        Strsql += "'" & Forma.CboColumna1.Text & "'"
        Strsql += ",'" & Forma.CboColumna2.Text & "'"
        Strsql += ",'" & Forma.CboColumna3.Text & "'"
        Strsql += ",'" & Forma.CboColumna4.Text & "'"
        Strsql += ",'" & Forma.CboColumna5.Text & "'"
        Strsql += ",'" & Forma.CboColumna6.Text & "'"
        Strsql += ",'" & Forma.CboColumna7.Text & "'"
        Strsql += ",'" & Forma.CboColumna8.Text & "'"
        Strsql += ")" & vbCrLf
        Strsql += "GROUP BY TblFacturaSerie.Grupo" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf
        Return Strsql






    End Function
    Private Function TraerProducto(ByVal PPRoducto As String) As String
        TraerProducto = ""
        If Len(PPRoducto) > 0 Then
            'TraerProducto = ",Sum(CASE TblFacturaSerie.StrProducto When '" & PPRoducto & "' THEN TblFacturaSerie.IntCantidad * TblProductos.IntPrecio1 ELSE 0 END) AS '" & PPRoducto & "'" & vbCrLf
            TraerProducto = ",Sum(CASE TblFacturaSerie.StrProducto When '" & PPRoducto & "' THEN TblFacturaSerie.IntCantidad * TblFacturaSerie.IntValor ELSE 0 END) AS '" & PPRoducto & "'" & vbCrLf


        End If


    End Function
    Private Sub LlenarCamposGrupoFacturacionLocal(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Detalle"



        End Select
        If Forma.CboColumna1.Text <> "" Then
            Informe.LlenarArr(VCampos(3), Forma.CboColumna1.Text, "Col1" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)
        End If
        If Forma.CboColumna2.Text <> "" Then
            Informe.LlenarArr(VCampos(4), Forma.CboColumna2.Text, "Col2" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)
        End If
        If Forma.CboColumna3.Text <> "" Then
            Informe.LlenarArr(VCampos(5), Forma.CboColumna3.Text, "Col3" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)
        End If
        If Forma.CboColumna4.Text <> "" Then
            Informe.LlenarArr(VCampos(6), Forma.CboColumna4.Text, "Col4" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)

        End If
        If Forma.CboColumna5.Text <> "" Then
            Informe.LlenarArr(VCampos(7), Forma.CboColumna5.Text, "Col5" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)
        End If
        If Forma.CboColumna6.Text <> "" Then
            Informe.LlenarArr(VCampos(8), Forma.CboColumna6.Text, "Col6" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)
        End If
        If Forma.CboColumna7.Text <> "" Then
            Informe.LlenarArr(VCampos(9), Forma.CboColumna7.Text, "Col7" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)
        End If
        If Forma.CboColumna8.Text <> "" Then
            Informe.LlenarArr(VCampos(10), Forma.CboColumna8.Text, "Col8" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)
        End If

        Informe.LlenarArr(VCampos(11), "Total", "Total" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, FormatoI, False)
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)

    End Sub

    Private Sub ImprimirNovedades(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(10) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 100)
		Informe.SetAnchoCampo(VCampos, 2, 280)
        Informe.SetAnchoCampo(VCampos, 3, 80)
        Informe.SetAnchoCampo(VCampos, 4, 80)
		Informe.SetAnchoCampo(VCampos, 5, 50)
		Informe.SetAnchoCampo(VCampos, 6, 50)
		Informe.SetAnchoCampo(VCampos, 7, 80)
		Informe.SetAnchoCampo(VCampos, 8, 80)

        StrSql = SqlNovedades(Forma.GrupoReporte)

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



        Informe.LlenarArr(VCampos(3), "DCTO REF", "Col3", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "DOCUMENTO", "Col4", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "SERIE", "Col5", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(6), "SERIE1", "Col6", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(7), "CANTIDAD", "Col7", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(8), "VALOR UN", "Col8", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoNovedades(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j





        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
		Informe.LlenarArr(VCampos(7), "Cantidad", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, True)
		Informe.LlenarArr(VCampos(8), "Valor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, True)




        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Private Function SqlNovedades(ByVal PGruponivel As GruposReporte) As String



        Dim Strsql As String
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        StrCondicion = " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion
        Strsql = "Select TblNovedadesDocumentos.IntEmpresa as Empresa" & vbCrLf
        Strsql += ",Sum(TblNovedadesDocumentos.IntCantidad) as Cantidad" & vbCrLf
        Strsql += ",Sum(TblNovedadesDocumentos.IntValorUnitario) as Valor" & vbCrLf
        Strsql += ",Sum(TblNovedadesDocumentos.IntBase) as Base" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblNovedadesDocumentos " & vbCrLf
        Strsql += EvaluarRelaciones()
        Strsql += StrCondicion
        Strsql += " GROUP BY TblNovedadesDocumentos.IntEmpresa" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf

        Return Strsql


    End Function
    Private Sub LlenarCamposGrupoNovedades(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Detalle"
                Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(6), Campo(4), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

            Case Else
                Informe.LlenarArr(VCampos(3), "", "Espacio1" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
                Informe.LlenarArr(VCampos(4), "", "Espacio2" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(5), "", "Espacio3" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
				Informe.LlenarArr(VCampos(6), "", "Espacio4" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



        End Select
		Informe.LlenarArr(VCampos(7), "Cantidad", "Cantidad" & PintNivel, PintArr, PintAlto, 1, 1, 1, 5, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, True)
		Informe.LlenarArr(VCampos(8), "Valor", "Valor" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, True)
        'Informe.LlenarArr(VCampos(5), "Base", "Base" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "n2", True)
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)

    End Sub



    Private Sub ImprimirAsambleas(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(3) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 100)
        Informe.SetAnchoCampo(VCampos, 2, 600)
        Informe.SetAnchoCampo(VCampos, 3, 100)

        StrSql = SqlAsambleas(Forma.GrupoReporte)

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
        Informe.LlenarArr(VCampos(3), "VOTOS", "Col3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)



        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoAsambleas(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j





        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        'Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(6), "Cantidad", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, True)
        'Informe.LlenarArr(VCampos(7), "Valor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, True)




        'Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Private Function SqlAsambleas(ByVal PGruponivel As GruposReporte) As String



        Dim Strsql As String
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        StrCondicion = " Where TblAsambleas.DatIdFecha = TblAsambleas.DatIdFecha" & vbCrLf
        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion
        Strsql = "Select TblAsambleas.DatIdFecha as Fecha" & vbCrLf
        Strsql += ",Sum(TblAsambleasDetalle.IntVotos) as Votos" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblAsambleasDetalle " & vbCrLf
        Strsql += "Inner Join TblAsambleas On TblAsambleasDetalle.DatFecha = TblAsambleas.DatIdFecha " & vbCrLf
        Strsql += EvaluarRelaciones()
        Strsql += StrCondicion
        Strsql += " GROUP BY TblAsambleas.DatIdFecha" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf

        Return Strsql


    End Function
    Private Sub LlenarCamposGrupoAsambleas(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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

        Select StrCampo
            Case "Asamblea"
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Case Else
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End Select
        Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        

    
        Informe.LlenarArr(VCampos(3), "Votos", "Votos" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, True)
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)

    End Sub

    

    Private Sub ImprimirVotaciones(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Forma.GrupoReporte.ValidaGrupos()
        Dim VCampos(4) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 100)
        Informe.SetAnchoCampo(VCampos, 2, 500)
        Informe.SetAnchoCampo(VCampos, 3, 100)
        Informe.SetAnchoCampo(VCampos, 4, 100)

        StrSql = SqlVotaciones(Forma.GrupoReporte)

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
        Informe.LlenarArr(VCampos(3), "VOTOS", "Col3", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "COEFICIENTE", "Col4", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf
        Dim i As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoVotaciones(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j





        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        'Informe.LlenarArr(VCampos(2), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(6), "Cantidad", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, True)
        'Informe.LlenarArr(VCampos(7), "Valor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, True)




        'Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()
    End Sub
    Private Function SqlVotaciones(ByVal PGruponivel As GruposReporte) As String



        Dim Strsql As String
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        StrCondicion = " Where TblAsambleas.DatIdFecha = TblAsambleas.DatIdFecha" & vbCrLf
        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion
        Strsql = "Select TblAsambleas.DatIdFecha as Fecha" & vbCrLf
        'Strsql += ",Sum(TblAsambleasDetalle.IntVotos) as Votos" & vbCrLf
        Strsql += ",Sum(TblAsambleasDetalle.IntVotos) as Votos" & vbCrLf
        Strsql += ",Sum(TblAsambleasDetalle.IntCoef) as Coeficiente" & vbCrLf

        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblVotacionesDetalle" & vbCrLf
        Strsql += "Inner Join TblAsambleas On TblVotacionesDetalle.DatFecha = TblAsambleas.DatIdFecha " & vbCrLf
        Strsql += "Inner Join TblLocales as TblLocalesV On TblVotacionesDetalle.StrInmueble = TblLocalesV.StrIdLocal" & vbCrLf
        Strsql += "Inner Join TblAsambleasDetalle On TblVotacionesDetalle.DatFecha  = TblAsambleasDetalle.DatFecha And TblVotacionesDetalle.StrInmueble = TblAsambleasDetalle.StrLocal " & vbCrLf
        Strsql += EvaluarRelaciones()
        Strsql += StrCondicion
        Strsql += " GROUP BY TblAsambleas.DatIdFecha" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf

        Return Strsql


    End Function
    Private Function XSqlVotaciones(ByVal PGruponivel As GruposReporte) As String



        Dim Strsql As String
        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)
        StrCondicion = " Where TblAsambleas.DatIdFecha = TblAsambleas.DatIdFecha" & vbCrLf
        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion
        Strsql = "Select TblAsambleas.DatIdFecha as Fecha" & vbCrLf
        Strsql += ",Sum(TblAsambleasDetalle.IntVotos) as Votos" & vbCrLf

        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblAsambleasDetalle " & vbCrLf
        Strsql += "Inner Join TblAsambleas On TblAsambleasDetalle.DatFecha = TblAsambleas.DatIdFecha " & vbCrLf
        Strsql += "Inner Join TblVotacionesDetalle On TblAsambleasDetalle.DatFecha = TblVotacionesDetalle.DatFecha " & vbCrLf
        Strsql += "And TblAsambleasDetalle.StrLocal = TblVotacionesDetalle.StrInmueble" & vbCrLf
        Strsql += EvaluarRelaciones()
        Strsql += StrCondicion
        Strsql += " GROUP BY TblAsambleas.DatIdFecha" & vbCrLf
        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf & vbCrLf

        Return Strsql


    End Function
    Private Sub LlenarCamposGrupoVotaciones(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Asamblea"
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Case Else
                Informe.LlenarArr(VCampos(1), StrCodigo, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End Select
        Informe.LlenarArr(VCampos(2), StrDescripcion, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)




        Informe.LlenarArr(VCampos(3), "Votos", "Votos" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, True)
        Informe.LlenarArr(VCampos(4), "Coeficiente", "Coeficiente" & PintNivel, PintArr, PintAlto, 1, 1, 1, 1, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoICantidad, True)
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)

    End Sub












End Class
