Imports FworkHgi
Imports System.IO
Public Class Ctrl_ISeguridad

    Private Forma As FrmISeguridad

    Dim StrCondicion As String = ""
    Dim IntExpresado As Long = 1
    Public Structure Relaciones
        Dim StrRelacion As String
        Dim BolRelacion As Boolean
    End Structure
    Dim RelArea As Relaciones
    Dim RelUsuarios As Relaciones
    Dim RelPerfiles As Relaciones
    Dim RelOpciones As Relaciones
    Dim RelUsuariosXPerfil As Relaciones


    Dim PintAlto As Integer
    Dim PintArr As Integer


    Sub New(ByVal _forma As FrmISeguridad)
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
                Case "Auditoria"
                    ImprimirAuditoria(Forma.GrupoReporte, Fuente, Tamano)
                Case "Perfiles"
                    ImprimirPerfiles(Forma.GrupoReporte, Fuente, Tamano)
                Case "Permisos Perfil"
                    ImprimirPermisos(Forma.GrupoReporte, Fuente, Tamano, False)
                Case "Permisos Extras Perfil"
                    ImprimirPermisosTr(Forma.GrupoReporte, Fuente, Tamano, False)
                Case "Permisos Usuario"
                    ImprimirPermisos(Forma.GrupoReporte, Fuente, Tamano, True)
                Case "Permisos Extras Usuario"
                    ImprimirPermisosTr(Forma.GrupoReporte, Fuente, Tamano, True)

                Case "Usuarios"
                    ImprimirUsuarios(Forma.GrupoReporte, Fuente, Tamano)
                Case Else
                    Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)
            End Select
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub



    Public Sub CargarComboLista(ByVal Pinforme As String)
        Select Case Pinforme

            Case "Auditoria"
                ReDim Forma.GrupoReporte.ALista(8)
                Forma.GrupoReporte.ALista(0) = "Aplicacion"
                Forma.GrupoReporte.ALista(1) = "Campo"
                Forma.GrupoReporte.ALista(2) = "Detalle"
                Forma.GrupoReporte.ALista(3) = "Fecha"
                Forma.GrupoReporte.ALista(4) = "Maquina"
                Forma.GrupoReporte.ALista(5) = "Registro"
                Forma.GrupoReporte.ALista(6) = "Tabla"
                Forma.GrupoReporte.ALista(7) = "Tipo"
                Forma.GrupoReporte.ALista(8) = "Usuario"


            Case "Perfiles"
                ReDim Forma.GrupoReporte.ALista(1)
                Forma.GrupoReporte.ALista(0) = "Perfil"
                Forma.GrupoReporte.ALista(1) = "Usuario"
            Case "Permisos Usuario"
                ReDim Forma.GrupoReporte.ALista(1)
                Forma.GrupoReporte.ALista(0) = "Usuario"
                Forma.GrupoReporte.ALista(1) = "Opcion"
            Case "Permisos Extras Usuario"
                ReDim Forma.GrupoReporte.ALista(1)
                Forma.GrupoReporte.ALista(0) = "Usuario"
                Forma.GrupoReporte.ALista(1) = "Tabla"
            
            Case "Permisos Perfil"
                ReDim Forma.GrupoReporte.ALista(1)
                Forma.GrupoReporte.ALista(0) = "Perfil"
                Forma.GrupoReporte.ALista(1) = "Opcion"
            Case "Permisos Extras Perfil"
                ReDim Forma.GrupoReporte.ALista(1)
                Forma.GrupoReporte.ALista(0) = "Perfil"
                Forma.GrupoReporte.ALista(1) = "Tabla"
            Case "Usuarios"
                ReDim Forma.GrupoReporte.ALista(2)
                Forma.GrupoReporte.ALista(0) = "Area"
                Forma.GrupoReporte.ALista(1) = "Estado"
                Forma.GrupoReporte.ALista(2) = "Usuario"
                


            Case Else
                ReDim Forma.GrupoReporte.ALista(0)
                Cl_FuncionesForms.NoCampo(Pinforme)

        End Select
    End Sub
    Private Sub SetRelaciones()
        Select Case Forma.Informe.CboInforme.Text
            Case "Auditoria"
                
            Case "Usuarios"
                RelArea.StrRelacion = "INNER JOIN TblAreas ON TblUsuarios.StrArea = TblAreas.StrIdArea " & vbCrLf
            Case "Permisos Perfil"
                RelPerfiles.StrRelacion = "INNER JOIN TblPerfiles ON TblOpcXPerfil.Perfil = TblPerfiles.IdPerfil" & vbCrLf
                RelOpciones.StrRelacion = "INNER JOIN TblOpciones ON TblOpcXPerfil.Opcion = TblOpciones.IdOpcion" & vbCrLf
            Case "Permisos Extras Perfil"
                RelPerfiles.StrRelacion = "LEFT JOIN TblPerfiles ON TblOpcExtrasXPerfil.Perfil = TblPerfiles.IdPerfil" & vbCrLf

                Select Case Forma.CboColumna1.Text
                    Case "Transacciones"
                        RelOpciones.StrRelacion = "LEFT JOIN TblTransacciones ON TblOpcExtrasXPerfil.IntEmpresa = TblTransacciones.IntEmpresa And TblOpcExtrasXPerfil.StrValor = TblTransacciones.IntIdTransaccion" & vbCrLf
                    Case "Bodegas"
                        RelOpciones.StrRelacion = "LEFT JOIN TblBodegas ON TblOpcExtrasXPerfil.StrValor = TblBodegas.IntIdBodega" & vbCrLf
                    Case "Tipos Tercero"
						RelOpciones.StrRelacion = "LEFT JOIN TblTiposTercero ON TblOpcExtrasXPerfil.IntValor = TblTiposTercero.IntIdTipoTercero" & vbCrLf
					Case "Tipos Documento"
						RelOpciones.StrRelacion = "LEFT JOIN TblTiposDoc ON TblOpcExtrasXPerfil.StrValor = TblTiposDoc.StrIdTipoDoc" & vbCrLf
					Case "Lineas"
						RelOpciones.StrRelacion = "LEFT JOIN TblLineas ON TblOpcExtrasXPerfil.StrValor = TblLineas.StrIdLinea" & vbCrLf
                    Case Else

                End Select


            Case "Permisos Usuario"
                RelUsuarios.StrRelacion = "INNER JOIN TblUsuarios ON TblOpcXUsuario.Usuario = TblUsuarios.StrIdUsuario" & vbCrLf
                RelOpciones.StrRelacion = "INNER JOIN TblOpciones ON TblOpcXUsuario.Opcion = TblOpciones.IdOpcion" & vbCrLf
            Case "Permisos Extras Usuario"
                RelUsuarios.StrRelacion = "LEFT JOIN TblUsuarios ON TblOpcExtrasXUsuario.Usuario = TblUsuarios.StrIdUsuario" & vbCrLf

                Select Case Forma.CboColumna1.Text
                    Case "Transacciones"
                        RelOpciones.StrRelacion = "LEFT JOIN TblTransacciones ON TblOpcExtrasXUsuario.IntEmpresa = TblTransacciones.IntEmpresa And TblOpcExtrasXUsuario.StrValor = TblTransacciones.IntIdTransaccion" & vbCrLf
                    Case "Bodegas"
                        RelOpciones.StrRelacion = "LEFT JOIN TblBodegas ON TblOpcExtrasXUsuario.StrValor = TblBodegas.IntIdBodega" & vbCrLf
                    Case "Tipos Tercero"
						RelOpciones.StrRelacion = "LEFT JOIN TblTiposTercero ON TblOpcExtrasXUsuario.IntValor = TblTiposTercero.IntIdTipoTercero" & vbCrLf
					Case "Tipos Documento"
						RelOpciones.StrRelacion = "LEFT JOIN TblTiposDoc ON TblOpcExtrasXPerfil.StrValor = TblTiposDoc.StrIdTipoDoc" & vbCrLf
					Case "Lineas"
						RelOpciones.StrRelacion = "LEFT JOIN TblLineas ON TblOpcExtrasXPerfil.StrValor = TblLineas.StrIdLinea" & vbCrLf
                    Case Else

                End Select
            Case "Perfiles"
                RelUsuariosXPerfil.StrRelacion = "INNER JOIN TblUsuariosXPerfil ON TblPerfiles.IdPerfil = TblUsuariosXPerfil.Perfil" & vbCrLf
                RelUsuarios.StrRelacion = "INNER JOIN TblUsuarios ON TblUsuariosXPerfil.Usuario = TblUsuarios.StrIdUsuario" & vbCrLf



            Case Else
                Cl_FuncionesForms.NoCampo(Forma.Informe.CboInforme.Text)

        End Select

    End Sub
    Public Sub EvaluarListas(ByVal PGruponivel As GruposReporte)
        IntExpresado = 1
        Select Case Forma.CboExpresadoEn.Text
            Case "Miles"
                IntExpresado = 1000
            Case "Millones"
                IntExpresado = 1000000
        End Select
        EvaluarCampos(PGruponivel)

    End Sub
    Private Sub QuitaRelaciones()
        
        RelArea.BolRelacion = False
        RelUsuariosXPerfil.BolRelacion = False
        RelUsuarios.BolRelacion = False
        RelPerfiles.BolRelacion = False
        RelOpciones.BolRelacion = False

        



    End Sub
    Private Function EvaluarRelaciones() As String
        Dim Strsql As String = ""

        
        If RelArea.BolRelacion Then
            Strsql += RelArea.StrRelacion
        End If
        If RelUsuariosXPerfil.BolRelacion Then
            Strsql += RelUsuariosXPerfil.StrRelacion
        End If
        If RelUsuarios.BolRelacion Then
            Strsql += RelUsuarios.StrRelacion
        End If
        If RelPerfiles.BolRelacion Then
            Strsql += RelPerfiles.StrRelacion
        End If
        If RelOpciones.BolRelacion Then
            Strsql += RelOpciones.StrRelacion
        End If


        Return Strsql

    End Function

    Private Sub EvaluarCampos(ByRef PGrupoReporte As GruposReporte)
        Dim j As Integer
        For j = 1 To PGrupoReporte.VItems
            PGrupoReporte.LimpiarCampos(j)
            If PGrupoReporte.AGrupoRep(j).Campo <> "" Then



                With PGrupoReporte.ACampos(j)
                    Select Case Forma.Informe.CboInforme.Text
                        Case "Auditoria"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Aplicacion"
                                    .StrCampoC = "Aplicacion"
                                    .StrCampoD = ""
                                Case "Campo"
                                    .StrCampoC = "Campo"
                                    .StrCampoD = ""
                                Case "Detalle"
                                    '.StrCampoC = "CampoClave"
                                    .StrCampoC = "Tabla"
                                    .StrCampoD = "ValorClave"
                                    .StrCampo1 = "Campo"
                                    .StrCampo2 = "VrAnt"
                                    .StrCampo3 = "VrNuevo"
                                    .StrCampo4 = "Fecha"
                                    .StrCampo5 = "Usuario"
                                    .StrCampo6 = "Aplicacion"
                                    '.StrCampo6 = "Maquina"
                                Case "Fecha"
                                    .StrCampoC = "cast(left(Fecha,11) as datetime)"
                                    .StrCampoD = ""
                                Case "Maquina"
                                    .StrCampoC = "Maquina"
                                    .StrCampoD = ""
                                Case "Registro"
                                    .StrCampoC = "ValorClave"
                                    .StrCampoD = ""
                                Case "Tabla"
                                    .StrCampoC = "SUBSTRING([Tabla],4,LEN(tabla))"
                                    .StrCampoD = ""
                                Case "Tipo"
                                    .StrCampoC = "Tipo"
                                    .StrCampoD = ""
                                Case "Usuario"
                                    .StrCampoC = "Usuario"
                                    .StrCampoD = "Usuario"
                                    RelUsuarios.BolRelacion = True



                                Case Else
                                    Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)


                            End Select
                        Case "Permisos Perfil"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Opcion"
                                    .StrCampoC = "TblOpciones.IdOpcion"
                                    .StrCampoD = "TblOpciones.Descripcion"
                                    RelOpciones.BolRelacion = True
                                Case "Perfil"
                                    .StrCampoC = "TblPerfiles.idPerfil"
                                    .StrCampoD = "TblPerfiles.Descripcion"
                                    RelPerfiles.BolRelacion = True


                                Case Else
                                    Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)


                            End Select
                        Case "Permisos Extras Perfil", "Permisos Extras Usuario"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Tabla"
                                    Select Case Forma.CboColumna1.Text
                                        Case "Transacciones"
                                            .StrCampoC = "TblTransacciones.IntIdTransaccion"
                                            .StrCampoD = "TblTransacciones.StrDescripcion"
                                        Case "Bodegas"
                                            .StrCampoC = "TblBodegas.IntIdBodega"
                                            .StrCampoD = "TblBodegas.StrBodega"
                                        Case "Tipos Tercero"
                                            .StrCampoC = "TblTiposTercero.IntIdTipoTercero"
											.StrCampoD = "TblTiposTercero.StrDescripcion"
										Case "Tipos Documento"
											.StrCampoC = "TblTiposDoc.StrIdTipoDoc"
											.StrCampoD = "TblTiposDoc.StrDescripcion"
										Case "Lineas"
											.StrCampoC = "TblLineas.StrIdLinea"
											.StrCampoD = "TblLineas.StrDescripcion"
                                        Case Else

                                    End Select

                                    RelOpciones.BolRelacion = True
                                Case "Perfil"
                                    .StrCampoC = "TblPerfiles.idPerfil"
                                    .StrCampoD = "TblPerfiles.Descripcion"
                                    RelPerfiles.BolRelacion = True
                                Case "Usuario"
                                    .StrCampoC = "TblUsuarios.StrIdUsuario"
                                    .StrCampoD = "TblUsuarios.StrNombre"
                                    RelUsuarios.BolRelacion = True


                                Case Else
                                    Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)


                            End Select
                        Case "Permisos Usuario"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Opcion"
                                    .StrCampoC = "TblOpciones.IdOpcion"
                                    .StrCampoD = "TblOpciones.Descripcion"
                                    RelOpciones.BolRelacion = True
                                Case "Usuario"
                                    .StrCampoC = "TblUsuarios.StrIdUsuario"
                                    .StrCampoD = "TblUsuarios.StrNombre"
                                    RelUsuarios.BolRelacion = True


                                Case Else
                                    Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)


                            End Select
                        Case "Perfiles"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Perfil"
                                    .StrCampoC = "TblPerfiles.IdPerfil"
                                    .StrCampoD = "TblPerfiles.Descripcion"
                                Case "Usuario"
                                    .StrCampoC = "TblUsuarios.StrIdUsuario"
                                    .StrCampoD = "TblUsuarios.StrNombre"
                                    RelUsuariosXPerfil.BolRelacion = True
                                    RelUsuarios.BolRelacion = True


                                Case Else
                                    Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)


                            End Select
                        Case "Usuarios"
                            Select Case PGrupoReporte.AGrupoRep(j).Campo
                                Case "Area"
                                    .StrCampoC = "TblAreas.StrIdArea"
                                    .StrCampoD = "TblAreas.StrDescripcion"
                                    RelArea.BolRelacion = True

                                Case "Estado"
                                    .StrCampoC = "TblUsuarios.IntEstadoUsuario"
                                    .StrCampoD = "TblUsuarios.IntEstadoUsuario"
                                Case "Perfil"
                                    .StrCampoC = "TblUsuarios.IntPerfil"
                                    .StrCampoD = "TblUsuarios.IntPerfil"
                                Case "Usuario"
                                    .StrCampoC = "TblUsuarios.StrIdUsuario"
                                    .StrCampoD = "TblUsuarios.StrNombre"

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

    Private Sub ImprimirAuditoria(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(22) As Cl_VariablesGlobales.CamposInf

        Forma.GrupoReporte.ValidaGrupos()




        Informe.SetAnchoCampo(VCampos, 1, 80)
        Informe.SetAnchoCampo(VCampos, 2, 80)
        Informe.SetAnchoCampo(VCampos, 3, 80)
        Informe.SetAnchoCampo(VCampos, 4, 160)
        Informe.SetAnchoCampo(VCampos, 5, 160)
        Informe.SetAnchoCampo(VCampos, 6, 80)
        Informe.SetAnchoCampo(VCampos, 7, 80)
        Informe.SetAnchoCampo(VCampos, 8, 80)


        StrSql = SqlAuditoria(Forma.GrupoReporte)

        PstrInforme = Forma.Informe.Titulo.Text

        'PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        'PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
        'If IntExpresado > 1 Then
        '    PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.CboExpresadoEn.Text
        'End If
        PstrCaracteristicas = ""
        PstrInforme = UCase(PstrInforme)
        PstrCaracteristicas = UCase(PstrCaracteristicas)

        Informe.CrearInforme(StrSql, PstrInforme)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        If PGrupoReporte.MuestraDetalle("Documento") Or PGrupoReporte.MuestraDetalle("Tipo") Then
        End If

        Informe.LlenarArr(VCampos(1), "TABLA", "Col1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "REGISTRO", "ID", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "CAMPO", "CAMPO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(4), "VR ANT", "Col2", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "VR NUEVO", "Col3", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "FECHA", "Col4", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "USUARIO", "Col5", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "APLICACION", "Col6", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf


        Dim i As Integer
        Dim j As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoAuditoria(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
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
    Public Function SqlAuditoria(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        'Dim Transaccion As String
        'Dim TipoRecibo As String
        Dim Tipo As Byte = 0
        'Transaccion = "03"
        'TipoRecibo = "01"


        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)


        StrCondicion = " Where IntId  = IntId" & vbCrLf
        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion & vbCrLf
        Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
            Case 0
                StrCondicion += " And cast(left(Fecha,11) as datetime) BETWEEN '" & Cl_VariablesGlobales.FechaInicial & "' AND '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf

            Case 1
                StrCondicion += " And cast(left(Fecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
            Case 2
                StrCondicion += " And cast(left(Fecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaF.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
        End Select


        Strsql = "SELECT  CampoClave" & vbCrLf
        Strsql += ",ValorClave"


        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM " & Cl_VariablesGlobales.BaseDatosAU & vbCrLf


        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf
        'Strsql += " GROUP BY TblParametrosContabilidadAdm.IntTransaccion"
        'Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 2) & vbCrLf



        Return Strsql

    End Function
    Private Sub LlenarCamposGrupoAuditoria(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Informe.LlenarArr(VCampos(3), Campo(1), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), Campo(2), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(5), Campo(3), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(6), Campo(4), PintArr, PintAlto, 1, 2, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoFechaHora, False)
            Informe.LlenarArr(VCampos(7), Campo(5), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(8), Campo(6), PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        End If
        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub


    Private Sub ImprimirUsuarios(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(3) As Cl_VariablesGlobales.CamposInf

        Forma.GrupoReporte.ValidaGrupos()




        Informe.SetAnchoCampo(VCampos, 1, 100)
        Informe.SetAnchoCampo(VCampos, 2, 400)
        Informe.SetAnchoCampo(VCampos, 3, 300)

        StrSql = SqlUsuarios(Forma.GrupoReporte)

        PstrInforme = Forma.Informe.Titulo.Text

        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
        If IntExpresado > 1 Then
            PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.CboExpresadoEn.Text
        End If
        PstrCaracteristicas = ""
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
        Informe.LlenarArr(VCampos(3), "CORREO", "CORREO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf


        Dim i As Integer
        Dim j As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoUsuarios(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j



        Array.Resize(Informe.ACampos, 0)
        Dim PbolNegrilla As Boolean = True
        'Dim Pborde As Integer
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", "Col1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Usuario", "Col2", PintArr, PintAlto, 1, 1, 0, 5, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()




    End Sub
    Public Function SqlUsuarios(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        'Dim Transaccion As String
        'Dim TipoRecibo As String
        Dim Tipo As Byte = 0
        'Transaccion = "03"
        'TipoRecibo = "01"


        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)

        StrCondicion = "Where TblUsuarios.IntEstadoUsuario >=0" & vbCrLf
        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion & vbCrLf
        Strsql = "SELECT  TblUsuarios.StrIdUsuario as Usuario" & vbCrLf
        Strsql += ",TblUsuarios.StrMail as Mail" & vbCrLf




        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblUsuarios" & vbCrLf


        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf



        Return Strsql

    End Function
    Private Sub LlenarCamposGrupoUsuarios(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
            Case "Usuario"
                Informe.LlenarArr(VCampos(3), "Mail", "Mail" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        End Select

        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub


    Private Sub ImprimirPerfiles(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(3) As Cl_VariablesGlobales.CamposInf

        Forma.GrupoReporte.ValidaGrupos()




        Informe.SetAnchoCampo(VCampos, 1, 100)
        Informe.SetAnchoCampo(VCampos, 2, 700)
        'Informe.SetAnchoCampo(VCampos, 3, 300)

        StrSql = SqlPerfiles(Forma.GrupoReporte)

        PstrInforme = Forma.Informe.Titulo.Text

        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
        If IntExpresado > 1 Then
            PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.CboExpresadoEn.Text
        End If
        PstrCaracteristicas = ""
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
        'Informe.LlenarArr(VCampos(3), "CORREO", "CORREO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf


        Dim i As Integer
        Dim j As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoPerfiles(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j



        Array.Resize(Informe.ACampos, 0)
        Dim PbolNegrilla As Boolean = True
        'Dim Pborde As Integer
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", "Col1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Usuario", "Col2", PintArr, PintAlto, 1, 1, 0, 5, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()




    End Sub
    Public Function SqlPerfiles(ByVal PGruponivel As GruposReporte) As String
        Dim Strsql As String
        'Dim Transaccion As String
        'Dim TipoRecibo As String
        Dim Tipo As Byte = 0
        'Transaccion = "03"
        'TipoRecibo = "01"


        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)

        StrCondicion = "Where TblPerfiles.idPerfil = TblPerfiles.idPerfil" & vbCrLf
        StrCondicion = StrCondicion & Forma.GrupoReporte.GetCondicion & vbCrLf
        Strsql = "SELECT  TblPerfiles.idPerfil as Perfil" & vbCrLf
        'Strsql += ",TblUsuarios.StrMail as Mail" & vbCrLf




        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf
        Strsql += "FROM TblPerfiles" & vbCrLf


        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf



        Return Strsql

    End Function
    Private Sub LlenarCamposGrupoPerfiles(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
        'Select Case StrCampo
        '    Case "Usuario"
        '        Informe.LlenarArr(VCampos(3), "Mail", "Mail" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'End Select

        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub


    Private Sub ImprimirPermisos(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double, ByVal PXUsuario As Boolean)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(9) As Cl_VariablesGlobales.CamposInf
        Dim AnchoCol As Integer = 50

        Forma.GrupoReporte.ValidaGrupos()




        Informe.SetAnchoCampo(VCampos, 1, 100)
        Informe.SetAnchoCampo(VCampos, 2, 350)
        Informe.SetAnchoCampo(VCampos, 3, AnchoCol)
        Informe.SetAnchoCampo(VCampos, 4, AnchoCol)
        Informe.SetAnchoCampo(VCampos, 5, AnchoCol)
        Informe.SetAnchoCampo(VCampos, 6, AnchoCol)
        Informe.SetAnchoCampo(VCampos, 7, AnchoCol)
        Informe.SetAnchoCampo(VCampos, 8, AnchoCol)
        Informe.SetAnchoCampo(VCampos, 9, AnchoCol)


        StrSql = SqlPermisos(Forma.GrupoReporte, PXUsuario)

        PstrInforme = Forma.Informe.Titulo.Text

        'PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        'PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
        'If IntExpresado > 1 Then
        '    PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.CboExpresadoEn.Text
        'End If
        PstrCaracteristicas = ""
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
        'Informe.LlenarArr(VCampos(3), "CONSULTA", "CONSULTA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(4), "EDITAR", "EDITAR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(5), "INGRESAR", "INGRESAR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(6), "ELIMINAR", "ELIMINAR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(7), "ANULAR", "ANULAR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(8), "IMPRIMIR", "IMPRIMIR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(9), "GESTION", "GESTION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(3), "CON", "CONSULTA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "EDI", "EDITAR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "ING", "INGRESAR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "ELI", "ELIMINAR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "ANU", "ANULAR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "IMP", "IMPRIMIR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "GES", "GESTION", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf


        Dim i As Integer
        Dim j As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoPermisos(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j



        Array.Resize(Informe.ACampos, 0)
        Dim PbolNegrilla As Boolean = True
        'Dim Pborde As Integer
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", "Col1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Usuario", "Col2", PintArr, PintAlto, 1, 1, 0, 5, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        '    Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()




    End Sub
    Private Sub LlenarCamposGrupoPermisos(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
        'Select Case StrCampo
        '    Case "Usuario"
        'Informe.LlenarArr(VCampos(3), "Activado", "Activado" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        If PintNivel = PGruposReporte.VUltimo Then
            Informe.LlenarArr(VCampos(3), "Activado", "Activado" & PintNivel, PintArr, PintAlto, 9, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "Editar", "Editar" & PintNivel, PintArr, PintAlto, 9, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(5), "Ingresar", "Ingresar" & PintNivel, PintArr, PintAlto, 9, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(6), "Eliminar", "Eliminar" & PintNivel, PintArr, PintAlto, 9, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(7), "Anular", "Anular" & PintNivel, PintArr, PintAlto, 9, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(8), "Imprimir", "Imprimir" & PintNivel, PintArr, PintAlto, 9, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(9), "Gestion", "Gestion" & PintNivel, PintArr, PintAlto, 9, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        End If
        'End Select

        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub
    Public Function SqlPermisos(ByVal PGruponivel As GruposReporte, ByVal PXUsuario As Boolean) As String
        Dim Strsql As String
        'Dim Transaccion As String
        'Dim TipoRecibo As String
        Dim Tipo As Byte = 0
        'Transaccion = "03"
        'TipoRecibo = "01"


        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)

        If PXUsuario Then
            StrCondicion = "Where left(TblOpcXUsuario.Opcion,1)=" & Cl_VariablesGlobales.IdAplicativo & vbCrLf
        Else
            StrCondicion = "Where left(TblOpcXPerfil.Opcion,1)=" & Cl_VariablesGlobales.IdAplicativo & vbCrLf

        End If

        StrCondicion += "And (Activado = 1 or Editar = 1 or Ingresar = 1 or Eliminar = 1 or Anular = 1 or Imprimir = 1 or Gestion = 1)" & vbCrLf
        StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf
        Strsql = "SELECT  Activado as Activado" & vbCrLf
        Strsql += ",Editar as Editar" & vbCrLf
        Strsql += ",Ingresar as Ingresar" & vbCrLf
        Strsql += ",Eliminar as Eliminar" & vbCrLf
        Strsql += ",Anular as Anular" & vbCrLf
        Strsql += ",Imprimir as Imprimir" & vbCrLf
        Strsql += ",Gestion as Gestion" & vbCrLf




        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

        If PXUsuario Then
            Strsql += "FROM TblOpcXUsuario" & vbCrLf
        Else
            Strsql += "FROM TblOpcXPerfil" & vbCrLf

        End If


        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf



        Return Strsql

    End Function

    Private Sub ImprimirPermisosTr(ByVal PGrupoReporte As GruposReporte, ByVal PFuente As String, ByVal PTamano As Double, ByVal PXUsuario As Boolean)
        Dim PstrInforme As String
        Dim PstrCaracteristicas As String
        Dim Informe As New Cl_Informes(Forma)
        Dim StrSql As String
        Dim VCampos(9) As Cl_VariablesGlobales.CamposInf
        Dim AnchoCol As Integer = 50

        Forma.GrupoReporte.ValidaGrupos()




        Informe.SetAnchoCampo(VCampos, 1, 100)
        Informe.SetAnchoCampo(VCampos, 2, 350)
        Informe.SetAnchoCampo(VCampos, 3, AnchoCol)
        Informe.SetAnchoCampo(VCampos, 4, AnchoCol)
        Informe.SetAnchoCampo(VCampos, 5, AnchoCol)
        Informe.SetAnchoCampo(VCampos, 6, AnchoCol)
        Informe.SetAnchoCampo(VCampos, 7, AnchoCol)
        Informe.SetAnchoCampo(VCampos, 8, AnchoCol)
        Informe.SetAnchoCampo(VCampos, 9, AnchoCol)


        StrSql = SqlPermisosTr(Forma.GrupoReporte, PXUsuario)

        PstrInforme = Forma.Informe.Titulo.Text

        'PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
        'PstrCaracteristicas = PstrCaracteristicas & "  Entre " & Forma.Intervalo.FechaI.Text & "  y " & Forma.Intervalo.FechaF.Text
        'If IntExpresado > 1 Then
        '    PstrCaracteristicas = PstrCaracteristicas & "  Expresado en  " & Forma.CboExpresadoEn.Text
        'End If
        PstrCaracteristicas = ""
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
        'Informe.LlenarArr(VCampos(3), "CONSULTA", "CONSULTA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(4), "EDITAR", "EDITAR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(5), "INGRESAR", "INGRESAR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(6), "ELIMINAR", "ELIMINAR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(7), "ANULAR", "ANULAR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(8), "IMPRIMIR", "IMPRIMIR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(9), "GESTION", "GESTION", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.LlenarArr(VCampos(3), "CON", "CONSULTA", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "EDI", "EDITAR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "ING", "INGRESAR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "ELI", "ELIMINAR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "ANU", "ANULAR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "IMP", "IMPRIMIR", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "GES", "GESTION", PintArr, PintAlto, 0, 0, 1, 0, PFuente, PTamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)


        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, PTamano)
        Informe.StrScript += "Private Valor As Double = 0" & vbCrLf


        Dim i As Integer
        Dim j As Integer
        For j = 1 To PGrupoReporte.VUltimo
            i = PGrupoReporte.VUltimo - j + 1
            LlenarCamposGrupoPermisosTr(Informe, PGrupoReporte, i, PintArr, PintAlto, PFuente, PTamano, VCampos)
        Next j



        Array.Resize(Informe.ACampos, 0)
        Dim PbolNegrilla As Boolean = True
        'Dim Pborde As Integer
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(2), "TOTALES", "Col1", PintArr, PintAlto, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Usuario", "Col2", PintArr, PintAlto, 1, 1, 0, 5, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        '    Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeScript()




    End Sub
    Private Sub LlenarCamposGrupoPermisosTr(ByVal Informe As Cl_Informes, ByVal PGruposReporte As GruposReporte, ByVal PintNivel As Byte, ByVal PintArr As Integer, ByVal PintAlto As Integer, ByVal Pfuente As String, ByVal Ptamano As Single, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)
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
        'Select Case StrCampo
        '    Case "Usuario"
        'Informe.LlenarArr(VCampos(3), "Activado", "Activado" & PintNivel, PintArr, PintAlto, 1, 0, 0, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        If PintNivel = PGruposReporte.VUltimo Then
            Informe.LlenarArr(VCampos(3), "Activado", "Activado" & PintNivel, PintArr, PintAlto, 9, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(4), "Editar", "Editar" & PintNivel, PintArr, PintAlto, 9, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(5), "Ingresar", "Ingresar" & PintNivel, PintArr, PintAlto, 9, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(6), "Eliminar", "Eliminar" & PintNivel, PintArr, PintAlto, 9, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(7), "Anular", "Anular" & PintNivel, PintArr, PintAlto, 9, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(8), "Imprimir", "Imprimir" & PintNivel, PintArr, PintAlto, 9, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
            Informe.LlenarArr(VCampos(9), "Gestion", "Gestion" & PintNivel, PintArr, PintAlto, 9, 1, 1, 0, Pfuente, Ptamano, pBolNegrilla, PBorde, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        End If
        'End Select

        Informe.ImprimeSeccion(PGruposReporte, Pnivel, PintNivel, VCampos)
    End Sub
    Public Function SqlPermisosTr(ByVal PGruponivel As GruposReporte, ByVal PXUsuario As Boolean) As String
        Dim Strsql As String
        'Dim Transaccion As String
        'Dim TipoRecibo As String
        Dim Tipo As Byte = 0
        'Transaccion = "03"
        'TipoRecibo = "01"


        QuitaRelaciones()
        SetRelaciones()
        EvaluarListas(PGruponivel)

        If PXUsuario Then
            'StrCondicion = "Where left(TblOpcExtrasXUsuario.Opcion,1)=" & Cl_VariablesGlobales.IdAplicativo & vbCrLf
            StrCondicion = "Where tblopcextrasxUsuario.IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Else
            StrCondicion = "Where tblopcextrasxperfil.IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf

        End If
        Select Case Forma.CboColumna1.Text
            Case "Transacciones"
                StrCondicion += "And IntTipo = 1" & vbCrLf
                StrCondicion += "And (Activado = 1 or Editar = 1 or Ingresar = 1 or Eliminar = 1 or Anular = 1 or Imprimir = 1 or Gestion = 1)" & vbCrLf
            Case "Tipos Tercero"
                StrCondicion += "And IntTipo = 2" & vbCrLf
            Case "Bodegas"
				StrCondicion += "And IntTipo = 3" & vbCrLf
			Case "Tipos Documento"
				StrCondicion += "And IntTipo = 4" & vbCrLf
			Case "Lineas"
				StrCondicion += "And IntTipo = 5" & vbCrLf
			Case Else
				Cl_FuncionesForms.NoCampo()

		End Select


        StrCondicion += Forma.GrupoReporte.GetCondicion & vbCrLf
        Strsql = "SELECT  Activado as Activado" & vbCrLf
        Strsql += ",Editar as Editar" & vbCrLf
        Strsql += ",Ingresar as Ingresar" & vbCrLf
        Strsql += ",Eliminar as Eliminar" & vbCrLf
        Strsql += ",Anular as Anular" & vbCrLf
        Strsql += ",Imprimir as Imprimir" & vbCrLf
        Strsql += ",Gestion as Gestion" & vbCrLf




        Strsql += Cl_Informes.SelectGNiveles(Forma.GrupoReporte, 1) & vbCrLf

        If PXUsuario Then
            Strsql += "FROM TblOpcExtrasXUsuario" & vbCrLf
        Else
            Strsql += "FROM TblOpcExtrasXPerfil" & vbCrLf

        End If


        Strsql += EvaluarRelaciones() & vbCrLf
        Strsql += StrCondicion & vbCrLf



        Return Strsql

    End Function
End Class
