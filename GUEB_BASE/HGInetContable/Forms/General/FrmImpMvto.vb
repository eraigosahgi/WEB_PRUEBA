Imports FworkHgi
Imports System.Array
Imports System.IO

Public Class FrmImpMvto
    Dim comando As New Cl_EjecutarSQL
    Dim LECTOR As BindingSource
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    Dim BolDetalle As String
    Dim StrComprobanteAnt As String
    Dim IntDocumentoAnt As Long

    Dim StrComprobante As String
    Dim IntDocumento As Long
    'Dim IntAno As Integer
    'Dim IntPeriodo As Integer
    Dim DatFecha As Date



    Dim strCuentaNIIF As String
    Dim strCuentaPCGA As String
    Dim strDocRef As String
    Dim strTercero As String
    Dim strTercero2 As String
    Dim strSucursal As String
    Dim strCCosto As String
    Dim strSubCCosto As String
    Dim StrDetalle As String
    Dim intDebito As Double
    Dim intCredito As Double
    Dim intNaturaleza As Byte
    Dim intValor As Double
    Dim IntBase As Double
    Dim IntBase2 As Double
    Dim intOrigen As Byte
    Dim strActivoFijo As String
    Dim IntEsatdo As Byte

    Dim PosFecha As Byte = 0
    Dim PosComprobante As Byte = 0
    Dim PosDocumento As Byte = 0
    Dim PosCuentaNIIF As Byte = 0
    Dim PosCuentaPCGA As Byte = 0
    Dim PosDocRef As Byte = 0
    Dim PosTercero As Byte = 0
    Dim PosTercero2 As Byte = 0
    Dim PosSucursal As Byte = 0
    Dim PosCCosto As Byte = 0
    Dim PosSubCCosto As Byte = 0
    Dim PosDetalle As Byte = 0
    Dim PosDebito As Byte = 0
    Dim PosCredito As Byte = 0
    Dim PosValor As Byte = 0
    Dim PosNaturaleza As Byte = 0
    Dim PosBase As Byte = 0
    Dim PosBase2 As Byte = 0
    Dim PosActivo As Byte = 0
    Dim PosEstado As Byte = 0
    Dim Campo As String = ""
    Dim BolImporto As Boolean



    Private Sub Frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)
    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Importar()
    End Sub
    Private Sub Importar()

        Try
            Cl_Funciones.IniciarBarrarProgreso("... Importando datos", True, False)
            Strsql = "Delete From TblInterfaz"
            Strsql = Strsql & " Where StrUsuario= '" & Cl_VariablesGlobales.Usuario.Usuario & "'"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            ImpMovimiento(HgiArchivo.TxtArchivo.Text)
            BolImporto = Cl_Contabilizacion.InsertaDocumentosContabilidad1(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Nothing, Nothing, Nothing, Nothing, 2)

            CuadreDocumentos()

            Cl_Funciones.PararBarraProgreso()
            If BolImporto Then
                Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
            Else
                Cl_FuncionesForms.MensajeAdvertencia("Proceso No Generado")
				Strsql = "Delete From TblInterfaz"
				Strsql = Strsql & " Where StrUsuario= '" & Cl_VariablesGlobales.Usuario.Usuario & "'"
				Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub ImpMovimiento(ByVal ArchivoCsv As String)
        Dim SDelimitador As String = ","
        Dim Registros As Integer = 0
        Dim TipoArchivo As Integer = Cl_FuncionesBD.GetEmpresaCampoInteger("IntTipoArchivoPlano")

        If TipoArchivo = 0 Then
            Dim AEncabezado() As String = {"Fecha", "Comprobante", "Documento", "CuentaNIIF", "CuentaPCGA", "DocRef", "Tercero", "Tercero2", "Sucursal", "CCosto", "SubCCosto", "Detalle", "Debito", "Credito", "Base", "Base2", "Activo", "Estado"}
            Try
                If File.Exists(ArchivoCsv) = False Then
                    MsgBox("No se encontró el archivo: " & ArchivoCsv)
                    Exit Sub
                End If
                For i As Integer = 0 To UBound(AEncabezado)
                    Try


                        Campo = AEncabezado(i)
                        Select Case Campo
                            Case "Fecha"
                                PosFecha = i
                            Case "Comprobante"
                                PosComprobante = i
                            Case "Documento"
                                PosDocumento = i
                            Case "CuentaNIIF"
                                PosCuentaNIIF = i
                            Case "CuentaPCGA"
                                PosCuentaPCGA = i
                            Case "DocRef"
                                PosDocRef = i
                            Case "Tercero"
                                PosTercero = i
                            Case "Tercero2"
                                PosTercero2 = i
                            Case "Sucursal"
                                PosSucursal = i
                            Case "CCosto"
                                PosCCosto = i
                            Case "SubCCosto"
                                PosSubCCosto = i
                            Case "Detalle"
                                PosDetalle = i
                            Case "Debito"
                                PosDebito = i
                            Case "Credito"
                                PosCredito = i
                            Case "Base"
                                PosBase = i
                            Case "Base2"
                                PosBase2 = i
                            Case "Activo"
                                PosActivo = i
                            Case "Estado"
                                PosEstado = i
                        End Select
                    Catch ex As Exception
                        Cl_Funciones.DesplegarError(ex)
                        'Cl_Funciones.DesplegarError(ex)

                    End Try

                Next

                Dim sr As New StreamReader(ArchivoCsv)
                Dim aDatos() As String ' vector para el cvs   

                Do While (sr.Peek >= 0)
                    Try


                        aDatos = sr.ReadLine.Split(SDelimitador)
                        Registros += 1

                        StrComprobante = Trim(aDatos(PosComprobante).ToString)
                        IntDocumento = Trim(aDatos(PosDocumento).ToString)
                        strCuentaNIIF = Trim(aDatos(PosCuentaNIIF).ToString)
                        strCuentaPCGA = Trim(aDatos(PosCuentaPCGA).ToString)
                        strDocRef = Trim(aDatos(PosDocRef).ToString)
                        strTercero = Trim(aDatos(PosTercero).ToString)
                        strTercero2 = Trim(aDatos(PosTercero2).ToString)
                        strSucursal = Trim(aDatos(PosSucursal).ToString)
                        strCCosto = Trim(aDatos(PosCCosto).ToString)
                        strSubCCosto = Trim(aDatos(PosSubCCosto).ToString)
                        StrDetalle = LTrim(RTrim(aDatos(PosDetalle).ToString))
                        If Cl_FuncionesTexto.BuscaCaracter(StrDetalle, "'") Then
                            Cl_FuncionesForms.MensajeCritico("Caracter Invalido " & "Linea " & Registros)
                        End If
                        Try
                            intDebito = CDbl(Trim(aDatos(PosDebito).ToString))
                        Catch ex As Exception
                            intDebito = 0
                        End Try
                        Try
                            intCredito = CDbl(Trim(aDatos(PosCredito).ToString))
                        Catch ex As Exception
                            intCredito = 0
                        End Try
                        Try
                            IntBase = CDbl(Trim(aDatos(PosBase).ToString))
                        Catch ex As Exception
                            IntBase = 0
                        End Try

                        Try
                            IntBase2 = CDbl(Trim(aDatos(PosBase2).ToString))
                        Catch ex As Exception
                            IntBase2 = 0
                        End Try


                        strActivoFijo = Trim(aDatos(PosActivo).ToString)

                        Try
                            IntEsatdo = Trim(aDatos(PosEstado).ToString)
                        Catch ex As Exception
                            IntEsatdo = 0
                        End Try

                        If intDebito > 0 Then
                            intNaturaleza = 1
                            intValor = intDebito
                        Else
                            intNaturaleza = 2
                            intValor = intCredito
                        End If
                        DatFecha = Cl_FuncionesFecha.FechaDeTexto(aDatos(PosFecha).ToString, 1)

                        GrabaInterfaz(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)

                        Cl_VariablesGlobales.BarraProgresoMensaje2 = Registros & " Registros"
                    Catch ex As Exception

                    End Try


                Loop
                sr.Close() ' cierra el streamReader   
            Catch ex As IOException
                Cl_Funciones.PararBarraProgreso()
                Cl_Funciones.DesplegarError(ex)
            Catch ex As Exception
                Cl_Funciones.PararBarraProgreso()
                Cl_FuncionesForms.MensajeCritico("Formato no Compatible")

            End Try

        Else
            Dim AEncabezado() As String = {"Fecha", "Comprobante", "Documento", "CuentaNIIF", "CuentaPCGA", "DocRef", "Tercero", "Tercero2", "Sucursal", "CCosto", "SubCCosto", "Detalle", "Valor", "Naturaleza", "Base", "Base2", "Activo", "Estado"}
            Try
                If File.Exists(ArchivoCsv) = False Then
                    MsgBox("No se encontró el archivo: " & ArchivoCsv)
                    Exit Sub
                End If
                For i As Integer = 0 To UBound(AEncabezado)
                    Try


                        Campo = AEncabezado(i)
                        Select Case Campo
                            Case "Fecha"
                                PosFecha = i
                            Case "Comprobante"
                                PosComprobante = i
                            Case "Documento"
                                PosDocumento = i
                            Case "CuentaNIIF"
                                PosCuentaNIIF = i
                            Case "CuentaPCGA"
                                PosCuentaPCGA = i
                            Case "DocRef"
                                PosDocRef = i
                            Case "Tercero"
                                PosTercero = i
                            Case "Tercero2"
                                PosTercero2 = i
                            Case "Sucursal"
                                PosSucursal = i
                            Case "CCosto"
                                PosCCosto = i
                            Case "SubCCosto"
                                PosSubCCosto = i
                            Case "Detalle"
                                PosDetalle = i
                            Case "Valor"
                                PosValor = i
                            Case "Naturaleza"
                                PosNaturaleza = i
                            Case "Base"
                                PosBase = i
                            Case "Base2"
                                PosBase2 = i
                            Case "Activo"
                                PosActivo = i
                            Case "Estado"
                                PosEstado = i
                        End Select
                    Catch ex As Exception
                        Cl_Funciones.DesplegarError(ex)
                        'Cl_Funciones.DesplegarError(ex)

                    End Try

                Next

                Dim sr As New StreamReader(ArchivoCsv)
                Dim aDatos() As String ' vector para el cvs   

                Do While (sr.Peek >= 0)
                    Try


                        aDatos = sr.ReadLine.Split(SDelimitador)
                        Registros += 1

                        StrComprobante = Trim(aDatos(PosComprobante).ToString)
                        IntDocumento = Trim(aDatos(PosDocumento).ToString)
                        strCuentaNIIF = Trim(aDatos(PosCuentaNIIF).ToString)
                        strCuentaPCGA = Trim(aDatos(PosCuentaPCGA).ToString)
                        strDocRef = Trim(aDatos(PosDocRef).ToString)
                        strTercero = Trim(aDatos(PosTercero).ToString)
                        strTercero2 = Trim(aDatos(PosTercero2).ToString)
                        strSucursal = Trim(aDatos(PosSucursal).ToString)
                        strCCosto = Trim(aDatos(PosCCosto).ToString)
                        strSubCCosto = Trim(aDatos(PosSubCCosto).ToString)
                        StrDetalle = LTrim(RTrim(aDatos(PosDetalle).ToString))
                        If Cl_FuncionesTexto.BuscaCaracter(StrDetalle, "'") Then
                            Cl_FuncionesForms.MensajeCritico("Caracter Invalido " & "Linea " & Registros)
                        End If
                        Try
                            intValor = CDbl(Trim(aDatos(PosValor).ToString))
                        Catch ex As Exception
                            intValor = 0
                        End Try
                        Try
                            intNaturaleza = CDbl(Trim(aDatos(PosNaturaleza).ToString))
                        Catch ex As Exception
                            intNaturaleza = 1
                        End Try
                        Try
                            IntBase = CDbl(Trim(aDatos(PosBase).ToString))
                        Catch ex As Exception
                            IntBase = 0
                        End Try

                        Try
                            IntBase2 = CDbl(Trim(aDatos(PosBase2).ToString))
                        Catch ex As Exception
                            IntBase2 = 0
                        End Try

                        strActivoFijo = Trim(aDatos(PosActivo).ToString)
                        Try
                            IntEsatdo = Trim(aDatos(PosEstado).ToString)
                        Catch ex As Exception
                            IntEsatdo = 0
                        End Try
                        DatFecha = Cl_FuncionesFecha.FechaDeTexto(aDatos(PosFecha).ToString, 1)

                        GrabaInterfaz(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)

                        Cl_VariablesGlobales.BarraProgresoMensaje2 = Registros & " Registros"
                    Catch ex As Exception

                    End Try
                Loop
                sr.Close() ' cierra el streamReader   
            Catch ex As IOException
                Cl_Funciones.PararBarraProgreso()
                Cl_Funciones.DesplegarError(ex)
            Catch ex As Exception
                Cl_Funciones.PararBarraProgreso()
                Cl_FuncionesForms.MensajeCritico("Formato no Compatible")

            End Try

        End If

    End Sub




    Private Sub GrabaInterfaz(ByVal PAno As Integer, ByVal PPeriodo As Integer)


        Strsql = "INSERT INTO TblInterfaz (IntEmpresa,StrComprobante,IntDocumento,IntAno,IntPeriodo,DatFecha,StrCuentaNIIF,StrCuentaPCGA,StrDocRef, StrTercero,StrTercero2,StrSucursal,StrCCosto,StrSubCCosto, StrActivo,StrDetalle, IntNaturaleza, IntValor, IntBase, IntBase2,StrUsuario, IntEstado)" & vbCrLf
        Strsql += "SELECT " & Cl_VariablesGlobales.EmpresaActual & "" & vbCrLf
        Strsql += ",'" & StrComprobante & "'" & vbCrLf
        Strsql += "," & IntDocumento & vbCrLf
        Strsql += "," & PAno & vbCrLf
        Strsql += "," & PPeriodo & vbCrLf
        Strsql += ",'" & DatFecha & "'" & vbCrLf
        'If Cl_VariablesGlobales.ModoActual1 = 1 Then
        '    Strsql = Strsql & ",'0'"
        '    Strsql = Strsql & ",'" & strCuenta & "'"
        'Else
        '    Strsql = Strsql & ",'" & strCuenta & "'"
        '    Strsql = Strsql & ",'0'"
        'End If

        Strsql += ",'" & strCuentaNIIF & "'" & vbCrLf
        Strsql += ",'" & strCuentaPCGA & "'" & vbCrLf
        Strsql += ",'" & strDocRef & "'" & vbCrLf
        Strsql += ",'" & strTercero & "'" & vbCrLf
        Strsql += ",'" & strTercero2 & "'" & vbCrLf
        Strsql += ",'" & strSucursal & "'" & vbCrLf
        Strsql += ",'" & strCCosto & "'" & vbCrLf
        Strsql += ",'" & strSubCCosto & "'" & vbCrLf

        'Strsql += ",'" & 0 & "'" & vbCrLf
        Strsql += ",'" & strActivoFijo & "'" & vbCrLf
        Strsql += ",'" & StrDetalle & "'" & vbCrLf
        Strsql += "," & intNaturaleza & vbCrLf
        Strsql += "," & intValor & vbCrLf
        Strsql += "," & IntBase & vbCrLf
        Strsql += "," & IntBase2 & vbCrLf
        Strsql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
        Strsql += "," & IntEsatdo & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)
    End Sub


    Private Sub CmdExportar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdExportar.Click
        If RgrTipo.EditValue = 1 Then
            Exportar()
        Else
            Importar()

        End If

    End Sub
    Private Sub Exportar()

        Dim Archivo As String
        Cl_Funciones.IniciarBarrarProgreso("... Exportando datos", True, False)
        Strsql = "Delete From TblInterfaz"
        Strsql = Strsql & " Where StrUsuario= '" & Cl_VariablesGlobales.Usuario.Usuario & "'"
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)

        Try
            Archivo = HgiArchivo.TxtArchivo.Text
            Cl_Funciones.IniciarBarrarProgreso("Generando Archivo Plano", True, False)
            Cl_FuncionesArchivos.EliminarArchivo(Archivo)
            Dim VPlano As New StreamWriter(Archivo, True, System.Text.Encoding.Default)
            Cl_Contabilizacion.ExportarMvto(TblComprobante, TxtDocI.EditValue, TxtDocF.EditValue)
            Cl_Contabilizacion.InsertaDocumentosPlano(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, VPlano, Nothing, Nothing, Nothing, Nothing)



            VPlano.Close()
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeSatisfactorio("proceso Finalizado")
            If ChkEditar.Checked Then
                Shell("notepad " & Archivo, vbMaximizedFocus)
            End If
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            Cl_Funciones.DesplegarError(ex)

        End Try
        Cl_Funciones.PararBarraProgreso()
    End Sub


    Private Sub HgiLabel1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiLabel1.Click

    End Sub

    Private Sub HgiGroup1_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        HgiArchivo.TipoDialogo = 0

    End Sub





    Private Sub RgrTipo_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RgrTipo.SelectedIndexChanged
        HgiArchivo.TipoDialogo = RgrTipo.EditValue
        GrExportar.Enabled = HgiArchivo.TipoDialogo
    End Sub
    ''' <summary>
    ''' Realiza el cuadre de los documentos contable cuando se hacer la interfaz manual.
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CuadreDocumentos()
        Dim PbytCuadra As Byte
        Dim sql As String

        PbytCuadra = Cl_FuncionesBD.GetEmpresaCampoByte("IntConCuadra")

        If PbytCuadra = 1 Then
            sql = "select IntEmpresa as Empresa,StrComprobante as Comprobante,IntDocumento as Documento" & vbCrLf
            sql += "from tblcondocumentos" & vbCrLf
            sql += "Where DatFecha >= '" & Cl_VariablesGlobales.FechaInicial & "'" & vbCrLf
            sql += "And DatFecha <= '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
            sql += "Group by IntEmpresa ,StrComprobante ,IntDocumento " & vbCrLf

            Dim Cmd As New Cl_EjecutarSQL(1)
            Dim Lector As New DataTable
            Lector = Cmd.SelectSqlDataSet(sql, "TB1").Tables("TB1")

            Dim J As Integer
            For J = 0 To Lector.Rows.Count - 1
                Cl_FuncionesContables.CuadraDocumento(Lector.Rows(J)("Comprobante"), Lector.Rows(J)("Documento"), PbytCuadra)
            Next
        End If

    End Sub
End Class