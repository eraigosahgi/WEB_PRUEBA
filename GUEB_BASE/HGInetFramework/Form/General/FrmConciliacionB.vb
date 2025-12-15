Imports FworkHgi
'Imports System.Array
'Imports System.IO

Public Class FrmConciliacionB
    Dim Origen As Integer

    Public Sub New(ByVal POrigen As Integer)
        InitializeComponent()
        Origen = POrigen



    End Sub

    Private Sub Iniciar(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        


        Cl_FuncionesForms.CentrarForma(Me)
    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub







    Private Sub Generar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Generar.Click
        If ChkRecalcula.Checked = True Then
            Call CalcularDiferenciasExtracto(Banco.TxtClave.Text, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)
        End If
        GenerarInforme(1)
    End Sub
    Public Sub CalcularDiferenciasExtracto(ByVal PstrBanco As String, ByVal PAno As Integer, ByVal PPeriodo As Integer)
        Dim Strsql As String
        Try

            Cl_Funciones.IniciarBarrarProgreso("... Generando Conciliacion Bancaria ...", True, False)
            Strsql = "DELETE  From TmpExtracto" & vbCrLf
            Strsql += "Where StrBanco='" & Banco.TxtClave.Text & "'" & vbCrLf
            Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "DELETE  From TblExtractoMov" & vbCrLf
            Strsql += "Where StrBanco='" & Banco.TxtClave.Text & "'" & vbCrLf
            Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            If Origen = 1 Then
                Strsql = "Insert into TblExtractoMov(StrBanco,IntTransaccion,IntDocumento,DatFecha,StrDocumento,IntNaturaleza,IntValor)" & vbCrLf
                Strsql += "Select TblForPagos.StrBanco" & vbCrLf
                Strsql += ",TblDocPagos.IntTipoRecibo" & vbCrLf
                Strsql += ",TblDocPagos.IntRecibo" & vbCrLf
                Strsql += ",TblDocPagos.DatFecha" & vbCrLf
                Strsql += ",TblforPagos.StrDocumento" & vbCrLf
                Strsql += ",TblforPagos.IntNaturaleza" & vbCrLf

                Strsql += ",TblforPagos.IntValor" & vbCrLf
                Strsql += "From Tblforpagos" & vbCrLf
                Strsql += "INNER JOIN TblDocpagos ON Tblforpagos.IntEmpresa  = TblDocPagos.IntEmpresa And TblForPagos.IntTipoRecibo = TblDocpagos.IntTipoRecibo AND TblForPagos.IntRecibo = TblDocpagos.IntRecibo " & vbCrLf
                Strsql += "INNER JOIN TblTransacciones ON TblDocPagos.IntEmpresa  = TblTransacciones.IntEmpresa And TblDocPagos.IntTipoRecibo = TblTransacciones.IntIdTransaccion " & vbCrLf
                Strsql += "WHERE TblDocPagos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Strsql += "AND TblDocPagos.IntAno=" & PAno & vbCrLf
                Strsql += "AND TblDocPagos.IntPeriodo=" & PPeriodo & vbCrLf
                Strsql += "And TblTransacciones.intCuadre <> 0" & vbCrLf
                Strsql += "AND TblForPagos.StrBanco='" & Banco.TxtClave.Text & "'" & vbCrLf
            Else
                Strsql = "Insert into TblExtractoMov(StrBanco,IntTransaccion,IntDocumento,DatFecha,StrDocumento,IntNaturaleza,IntValor)" & vbCrLf
                Strsql += "Select TblBancos.StrIdBanco" & vbCrLf
                Strsql += ",TblConDetalleDocumentos.StrComprobante" & vbCrLf
                Strsql += ",TblConDetalleDocumentos.IntDocumento" & vbCrLf
                Strsql += ",TblConDocumentos.DatFecha" & vbCrLf
                Strsql += ",TblConDetalleDocumentos.StrReferencia" & vbCrLf
                Strsql += ",1" & vbCrLf
                Strsql += ",TblConDetalleDocumentos.IntDebito" & vbCrLf
                Strsql += "From TblConDetalleDocumentos" & vbCrLf
                Strsql += "INNER JOIN TblConDocumentos ON TblConDetalleDocumentos.IntEmpresa  = TblConDocumentos.IntEmpresa And TblConDetalleDocumentos.StrComprobante = TblConDocumentos.StrComprobante AND TblConDetalleDocumentos.IntDocumento = TblConDocumentos.IntDocumento " & vbCrLf
                'se valida el modo Ni
                If Cl_VariablesGlobales.ModoActual = 1 Then
                    Strsql += "INNER JOIN TblBancos ON TblConDetalleDocumentos.StrCuentaNIIF  = TblBancos.StrCuentaNIIF  " & vbCrLf
                Else
                    Strsql += "INNER JOIN TblBancos ON TblConDetalleDocumentos.StrCuentaPCGA  = TblBancos.StrCuentaPCGA " & vbCrLf
                End If

                Strsql += "WHERE TblConDocumentos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                    Strsql += "AND TblConDocumentos.IntAno=" & PAno & vbCrLf
                    Strsql += "AND TblConDocumentos.IntPeriodo=" & PPeriodo & vbCrLf
                    Strsql += "AND TblBancos.StrIdBanco='" & Banco.TxtClave.Text & "'" & vbCrLf
                    Strsql += "And TblConDetalleDocumentos.IntDebito <> 0" & vbCrLf
                    Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)

                    Strsql = "Insert into TblExtractoMov(StrBanco,IntTransaccion,IntDocumento,DatFecha,StrDocumento,IntNaturaleza,IntValor)" & vbCrLf
                    Strsql += "Select TblBancos.StrIdBanco" & vbCrLf
                    Strsql += ",TblConDetalleDocumentos.StrComprobante" & vbCrLf
                    Strsql += ",TblConDetalleDocumentos.IntDocumento" & vbCrLf
                    Strsql += ",TblConDocumentos.DatFecha" & vbCrLf
                    Strsql += ",TblConDetalleDocumentos.StrReferencia" & vbCrLf
                    Strsql += ",2" & vbCrLf
                    Strsql += ",TblConDetalleDocumentos.IntCredito" & vbCrLf
                    Strsql += "From TblConDetalleDocumentos" & vbCrLf
                    Strsql += "INNER JOIN TblConDocumentos ON TblConDetalleDocumentos.IntEmpresa  = TblConDocumentos.IntEmpresa And TblConDetalleDocumentos.StrComprobante = TblConDocumentos.StrComprobante AND TblConDetalleDocumentos.IntDocumento = TblConDocumentos.IntDocumento " & vbCrLf
                If Cl_VariablesGlobales.ModoActual = 1 Then
                    Strsql += "INNER JOIN TblBancos ON TblConDetalleDocumentos.StrCuentaNIIF  = TblBancos.StrCuentaNIIF " & vbCrLf
                Else
                    Strsql += "INNER JOIN TblBancos ON TblConDetalleDocumentos.StrCuentaPCGA  = TblBancos.StrCuentaPCGA " & vbCrLf
                End If

                Strsql += "WHERE TblConDocumentos.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                    Strsql += "AND TblConDocumentos.IntAno=" & PAno & vbCrLf
                    Strsql += "AND TblConDocumentos.IntPeriodo=" & PPeriodo & vbCrLf
                    Strsql += "AND TblBancos.StrIdBanco='" & Banco.TxtClave.Text & "'" & vbCrLf
                    Strsql += "And TblConDetalleDocumentos.IntCredito <> 0" & vbCrLf

                End If



                Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            Strsql = "Update TblExtracto" & vbCrLf
            Strsql += "SET IntConciliado = 0" & vbCrLf
            Strsql += "WHERE IntAno=" & PAno & vbCrLf
            Strsql += "AND IntPeriodo=" & PPeriodo & vbCrLf
            Strsql += "AND StrBanco='" & Banco.TxtClave.Text & "'" & vbCrLf
            Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)




            BuscaMovimiento(Origen, 1, PstrBanco, PAno, PPeriodo)
            BuscaMovimiento(Origen, 2, PstrBanco, PAno, PPeriodo)
            BuscaMovimiento(Origen, 3, PstrBanco, PAno, PPeriodo)
            BuscaExtracto(PstrBanco, PAno, PPeriodo)











            Strsql = "update TmpExtracto"
            Strsql = Strsql & " Set IntDiferencia = (intExtracto - intvalor)"
            Strsql += "Where StrBanco='" & Banco.TxtClave.Text & "'" & vbCrLf
            Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Cl_Funciones.PararBarraProgreso()
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
        End Try
    End Sub



    Private Sub BuscaExtracto(ByVal PBanco As String, ByVal PAno As Integer, ByVal PPeriodo As Integer)
        Dim Strsql As String
        Dim BolEncontro As Boolean
        Dim PDocumento As String
        Dim PValor As Double
        Dim PFecha As Date
        Dim PDocumentoExt As String




        Dim Cmd As Cl_EjecutarSQL
        Dim Lector As DataTable
        Try


            Strsql = "SELECT IntEmpresa"
            Strsql = Strsql & ",IntAno as Ano"
            Strsql = Strsql & ",IntPeriodo as Periodo"
            Strsql = Strsql & ",StrBanco as Banco"
            Strsql = Strsql & ",IntId as Id"
            Strsql = Strsql & ",isnull(StrDocumento,0) as Documento"
            Strsql = Strsql & ",IntValor as Valor"
            Strsql = Strsql & ",IntConciliado as Conciliado"
            Strsql = Strsql & ",DatFecha as Fecha "
            Strsql = Strsql & ",StrDetalle as Detalle"
            Strsql = Strsql & " FROM TblExtracto"
            Strsql = Strsql & " Where intempresa = " & Cl_VariablesGlobales.EmpresaActual
            Strsql = Strsql & " AND IntAno=" & PAno
            Strsql = Strsql & " AND IntPeriodo=" & PPeriodo
            Strsql = Strsql & " AND StrBanco='" & PBanco & "'"
            Strsql = Strsql & " AND IntConciliado=0"
            Cmd = New Cl_EjecutarSQL(1)
            Lector = New DataTable
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            Dim J As Integer
            J = 0

            For J = 0 To Lector.Rows.Count - 1

                PDocumento = Lector.Rows(J)("Documento")
                PValor = Lector.Rows(J)("Valor")
                PFecha = Lector.Rows(J)("Fecha")
                PDocumentoExt = ""
                If PValor = 87000 Then
                    PValor = PValor
                End If
                BolEncontro = False
                If BolEncontro = False Then
                    PDocumentoExt = BuscaPagoExtractoMov(1, PBanco, PAno, PPeriodo, PDocumento, PFecha, PValor)
                    If Len(PDocumentoExt) > 0 Then
                        BolEncontro = True
                        Lector.Rows(J)("Conciliado") = 1
                        Strsql = "Insert Into TmpExtracto(StrBanco,StrDocumentoM,StrDocumentoE,IntExtracto,IntValor,StrDetalle,DatFecha)"
                        Strsql = Strsql & " Select '" & PBanco & "','" & PDocumentoExt & "','" & PDocumento & "'," & PValor & "," & PValor & ",'Por Fecha','" & PFecha & "'"
                        Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)
                    End If
                End If
                If BolEncontro = False Then
                    PDocumentoExt = BuscaPagoExtractoMov(2, PBanco, PAno, PPeriodo, PDocumento, PFecha, PValor)
                    If Len(PDocumentoExt) > 0 Then
                        BolEncontro = True
                        Lector.Rows(J)("Conciliado") = 1
                        Strsql = "Insert Into TmpExtracto(StrBanco,StrDocumentom,StrDocumentoE,IntExtracto,IntValor,StrDetalle,DatFecha)"
                        Strsql = Strsql & " Select '" & PBanco & "','" & PDocumentoExt & "','" & PDocumento & "'," & PValor & "," & PValor & ",'Por Valor','" & PFecha & "'"
                        Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)
                    End If
                End If
                If BolEncontro = False Then
                    Strsql = "Insert Into TmpExtracto(StrBanco,StrDocumentoE,IntExtracto,DatFecha)"
                    Strsql = Strsql & " Select '" & PBanco & "','" & PDocumento & "'," & PValor & ",'" & PFecha & "'"
                    Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)
                End If


            Next J
            Cmd.ActualizarDatosDataSet2("TB1")


        Catch ex As Exception

        End Try



    End Sub
    Private Sub XBuscaMovimiento(POrigen As Byte, ByVal PBanco As String, ByVal PAno As Integer, ByVal PPeriodo As Integer)

        Dim Strsql As String
        Dim BolEncontro As Boolean
        Dim Transaccion As String
        Dim Documento As Long
        Dim DocRef As String
        Dim Fecha As Date
        Dim Valor As Double
        Dim Naturaleza As Byte
        Dim Conciliado As Byte

        Dim PDocumentoMov As String

        Dim Cmd As Cl_EjecutarSQL
        Dim Lector As DataTable
        Try



            Strsql = "SELECT IntId as Id" & vbCrLf
            Strsql += ",IntTransaccion as Transaccion" & vbCrLf
            Strsql += ",IntDocumento as Documento" & vbCrLf
            Strsql += ",StrBanco as Banco" & vbCrLf
            Strsql += ",DatFecha as Fecha" & vbCrLf
            Strsql += ",StrDocumento as DocRef" & vbCrLf
            Strsql += ",IntValor as Valor" & vbCrLf
            Strsql += ",IntNaturaleza as Naturaleza" & vbCrLf
            Strsql += ",IntConciliado as Conciliado" & vbCrLf
            Strsql += "From TblExtractoMov" & vbCrLf
            Strsql += "WHERE StrBanco='" & PBanco & "'" & vbCrLf
            Strsql += "AND IntConciliado=0" & vbCrLf
            Cmd = New Cl_EjecutarSQL(1)
            Lector = New DataTable
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            Dim J As Integer
            J = 0
            For J = 0 To Lector.Rows.Count - 1

                Transaccion = Lector.Rows(J)("Transaccion")
                Documento = Lector.Rows(J)("Documento")
                DocRef = Lector.Rows(J)("DocRef")
                Try
                    Valor = Lector.Rows(J)("Valor")
                Catch ex As Exception
                    Valor = 0
                End Try

                If Valor = 80000 Then
                    Naturaleza = Lector.Rows(J)("Naturaleza")
                End If
                Naturaleza = Lector.Rows(J)("Naturaleza")
                Conciliado = Lector.Rows(J)("Conciliado")
                Fecha = Lector.Rows(J)("Fecha")
                If POrigen = 1 Then


                    If Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "IntTipoPago") = 2 Then
                        Valor = Valor * -1
                    End If
                    If Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "IntTipoPago") <> Naturaleza Then
                        Valor = Valor * -1
                    End If
                Else
                    If Naturaleza = 2 Then
                        Valor = Valor * -1
                    End If
                End If
                BolEncontro = False
                If BolEncontro = False Then
                    PDocumentoMov = BuscaPagoExtractoExtracto(1, PBanco, PAno, PPeriodo, DocRef, Fecha, Valor)
                    If Len(PDocumentoMov) > 0 Then
                        BolEncontro = True
                        Lector.Rows(J)("Conciliado") = 1

                        Strsql = "Insert Into TmpExtracto(IntTipoRecibo,IntRecibo,StrBanco,StrDocumentoM,StrDocumentoE,IntValor,IntExtracto,StrDetalle,DatFecha)"
                        Strsql = Strsql & " Select '" & Transaccion & "'," & Documento & ",'" & PBanco & "','" & DocRef & "','" & PDocumentoMov & "'," & Valor & "," & Valor & ",'Por Fecha','" & Fecha & "'"
                        Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)
                    End If
                End If
                If BolEncontro = False Then
                    PDocumentoMov = BuscaPagoExtractoExtracto(2, PBanco, PAno, PPeriodo, DocRef, Fecha, Valor)
                    If Len(PDocumentoMov) > 0 Then
                        BolEncontro = True
                        Lector.Rows(J)("Conciliado") = 1

                        Strsql = "Insert Into TmpExtracto(IntTipoRecibo,IntRecibo,StrBanco,StrDocumentoM,StrDocumentoE,IntValor,IntExtracto,StrDetalle,Datfecha)"
                        Strsql = Strsql & " Select '" & Transaccion & "'," & Documento & ",'" & PBanco & "','" & DocRef & "','" & PDocumentoMov & "'," & Valor & "," & Valor & ",'Por Valor','" & Fecha & "'"
                        Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)
                    End If
                End If
                If BolEncontro = False Then
                    Strsql = "Insert Into TmpExtracto(IntTipoRecibo,IntRecibo,StrBanco,StrDocumentoM,IntValor,DatFecha)"
                    Strsql = Strsql & " Select '" & Transaccion & "'," & Documento & ",'" & PBanco & "','" & DocRef & "'," & Valor & ",'" & Fecha & "'"
                    Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)
                End If



            Next J
            Cmd.ActualizarDatosDataSet2("TB1")
        Catch ex As Exception

        End Try
    End Sub
    Private Sub BuscaMovimiento(POrigen As Byte, ByVal PbytTipo As Byte, ByVal PBanco As String, ByVal PAno As Integer, ByVal PPeriodo As Integer)

        Dim Strsql As String
        Dim BolEncontro As Boolean
        Dim Transaccion As String
        Dim Documento As Long
        Dim DocRef As String
        Dim Fecha As Date
        Dim Valor As Double
        Dim Naturaleza As Byte
        Dim Conciliado As Byte
        Dim StrTipo As String

        Dim PDocumentoMov As String

        Dim Cmd As Cl_EjecutarSQL
        Dim Lector As DataTable
        Try
            StrTipo = ""
            Select Case PbytTipo
                Case 1
                    StrTipo = "Por Fecha"
                Case 2
                    StrTipo = "Por Valor"
            End Select


            Strsql = "SELECT IntId as Id" & vbCrLf
            Strsql += ",IntTransaccion as Transaccion" & vbCrLf
            Strsql += ",IntDocumento as Documento" & vbCrLf
            Strsql += ",StrBanco as Banco" & vbCrLf
            Strsql += ",DatFecha as Fecha" & vbCrLf
            Strsql += ",StrDocumento as DocRef" & vbCrLf
            Strsql += ",IntValor as Valor" & vbCrLf
            Strsql += ",IntNaturaleza as Naturaleza" & vbCrLf
            Strsql += ",IntConciliado as Conciliado" & vbCrLf
            Strsql += "From TblExtractoMov" & vbCrLf
            Strsql += "WHERE StrBanco='" & PBanco & "'" & vbCrLf
            Strsql += "AND IntConciliado=0" & vbCrLf
            Cmd = New Cl_EjecutarSQL(1)
            Lector = New DataTable
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            Dim J As Integer
            J = 0
            For J = 0 To Lector.Rows.Count - 1

                Transaccion = Lector.Rows(J)("Transaccion")
                Documento = Lector.Rows(J)("Documento")
                DocRef = Lector.Rows(J)("DocRef")
                Try
                    Valor = Lector.Rows(J)("Valor")
                Catch ex As Exception
                    Valor = 0
                End Try

                If Valor = 80000 Then
                    Naturaleza = Lector.Rows(J)("Naturaleza")
                End If
                Naturaleza = Lector.Rows(J)("Naturaleza")
                Conciliado = Lector.Rows(J)("Conciliado")
                Fecha = Lector.Rows(J)("Fecha")
                If POrigen = 1 Then


                    If Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "IntTipoPago") = 2 Then
                        Valor = Valor * -1
                    End If
                    If Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "IntTipoPago") <> Naturaleza Then
                        Valor = Valor * -1
                    End If
                Else
                    If Naturaleza = 2 Then
                        Valor = Valor * -1
                    End If
                End If
                BolEncontro = False
                If BolEncontro = False Then
                    PDocumentoMov = BuscaPagoExtractoExtracto(PbytTipo, PBanco, PAno, PPeriodo, DocRef, Fecha, Valor)
                    If Len(PDocumentoMov) > 0 Then
                        BolEncontro = True
                        Lector.Rows(J)("Conciliado") = 1

                        Strsql = "Insert Into TmpExtracto(IntTipoRecibo,IntRecibo,StrBanco,StrDocumentoM,StrDocumentoE,IntValor,IntExtracto,StrDetalle,DatFecha)"
                        'Strsql = Strsql & " Select '" & Transaccion & "'," & Documento & ",'" & PBanco & "','" & DocRef & "','" & PDocumentoMov & "'," & Valor & "," & Valor & ",'Por Fecha','" & Fecha & "'"
                        Strsql = Strsql & " Select '" & Transaccion & "'," & Documento & ",'" & PBanco & "','" & DocRef & "','" & PDocumentoMov & "'," & Valor & "," & Valor & ",'" & StrTipo & "','" & Fecha & "'"
                        Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)
                    End If
                End If
                If PbytTipo = 3 Then


                    If BolEncontro = False Then
                        Strsql = "Insert Into TmpExtracto(IntTipoRecibo,IntRecibo,StrBanco,StrDocumentoM,IntValor,DatFecha)"
                        Strsql = Strsql & " Select '" & Transaccion & "'," & Documento & ",'" & PBanco & "','" & DocRef & "'," & Valor & ",'" & Fecha & "'"
                        Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)
                    End If
                End If



            Next J
            Cmd.ActualizarDatosDataSet2("TB1")
        Catch ex As Exception

        End Try
    End Sub
    Public Function BuscaPagoExtractoMov(ByVal PbytTipo As Byte, ByVal PBanco As String, ByVal PAno As Integer, ByVal PPeriodo As Integer, ByVal PStrDocumento As String, ByVal PFecha As Date, ByVal Pvalor As Double) As String
        Dim Strsql As String
        BuscaPagoExtractoMov = ""

        Dim Cmd As Cl_EjecutarSQL
        Dim Lector As DataTable
        Try



            Strsql = "SELECT Top 1 IntId as Id"
            Strsql = Strsql & ",StrBanco as  Banco"
            Strsql = Strsql & ",Isnull(StrDocumento,0) as DocRef"
            Strsql = Strsql & ",IntConciliado as Conciliado"
            Strsql = Strsql & " FROM TblExtractoMov"
            Strsql = Strsql & " WHERE StrBanco='" & PBanco & "'"
            Strsql = Strsql & " AND IntConciliado=0"
            If PbytTipo = 1 Then
                Strsql = Strsql & " AND DatFecha='" & PFecha & "'"
            End If

            Strsql = Strsql & " AND abs(IntValor)=" & Math.Abs(Pvalor)
            If PValor < 0 Then
                Strsql = Strsql & " AND IntNaturaleza = 2"
            Else
                Strsql = Strsql & " AND IntNaturaleza = 1"
            End If
            'Strsql = Strsql & " AND round(IntValor,0)=" & Pintvalor



            Cmd = New Cl_EjecutarSQL(1)
            Lector = New DataTable
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            Dim J As Integer
            J = 0

            For J = 0 To Lector.Rows.Count - 1


                Lector.Rows(J)("Conciliado") = 1
                BuscaPagoExtractoMov = Lector.Rows(J)("DocRef")
                If BuscaPagoExtractoMov = "" Then
                    BuscaPagoExtractoMov = "0"
                End If
                J = Lector.Rows.Count - 1


            Next J

            Cmd.ActualizarDatosDataSet2("TB1")
        Catch ex As Exception

        End Try
    End Function
    Public Function BuscaPagoExtractoMov1(ByVal PbytTipo As Byte, ByVal PBanco As String, ByVal PAno As Integer, ByVal PPeriodo As Integer, ByVal PDocumento As String, ByVal PFecha As Date, ByVal PValor As Double) As String
        Dim Strsql As String
        Dim PrIntvalor As Double
        Dim PrIntNaturaleza As Single
        BuscaPagoExtractoMov1 = ""

        Dim Cmd As Cl_EjecutarSQL
        Dim Lector As DataTable
        Try


            Strsql = "SELECT Top 1 TblForPagos.IntEmpresa as Empresa"
            Strsql = Strsql & ",TblForPagos.IntTipoRecibo as TipoRecibo"
            Strsql = Strsql & ",TblForPagos.IntRecibo as Recibo"
            Strsql = Strsql & ",TblForPagos.IntId as Id"
            Strsql = Strsql & ",TblForPagos.IntForPago as ForPago"
            Strsql = Strsql & ",TblForPagos.StrBanco as Banco"
            Strsql = Strsql & ",TblForPagos.StrDocumento as Documento"
            Strsql = Strsql & ",TblForPagos.IntValor as Valor"
            Strsql = Strsql & ",TblForPagos.IntNaturaleza as Naturaleza "
            Strsql = Strsql & ",TblForPagos.IntConciliado as Conciliado "
            Strsql = Strsql & " From TblForPagos "
            Strsql = Strsql & " Inner Join TblDocPagos on TblForPagos.IntEmpresa = TblDocPagos.IntEmpresa And TblForPagos.IntTipoRecibo = TblDocPagos.IntTipoRecibo And TblForPagos.IntRecibo = TblDocPagos.IntRecibo"

            Strsql = Strsql & " WHERE TblDocPagos.IntEmpresa= " & Cl_VariablesGlobales.EmpresaActual
            Strsql = Strsql & " aND TblDocPagos.IntAno=" & PAno
            Strsql = Strsql & " AND TblDocPagos.IntPeriodo=" & PPeriodo
            Strsql = Strsql & " AND Tblforpagos.StrBanco='" & PBanco & "'"
            Strsql = Strsql & " AND Tblforpagos.IntConciliado=0"
            If PbytTipo = 1 Then
                'Strsql = Strsql & " AND Tblforpagos.StrDocumento='" & PDocumento & "'"
                Strsql = Strsql & " AND TblDocpagos.DatFecha='" & PFecha & "'"
            End If
            Strsql = Strsql & " AND abs(Tblforpagos.IntValor)=" & Math.Abs(PValor)
            If PValor < 0 Then
                Strsql = Strsql & " AND IntNaturaleza = 2"
            Else
                Strsql = Strsql & " AND IntNaturaleza = 1"
            End If





            Cmd = New Cl_EjecutarSQL(1)
            Lector = New DataTable
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            Dim J As Integer
            J = 0

            For J = 0 To Lector.Rows.Count - 1


                PrIntvalor = Lector.Rows(J)("Valor")
                PrIntNaturaleza = Lector.Rows(J)("Naturaleza")
                If PrIntNaturaleza = 2 Then
                    PrIntvalor = PrIntvalor * -1
                End If
                If PValor = PrIntvalor Then
                    Lector.Rows(J)("Conciliado") = 1

                    BuscaPagoExtractoMov1 = True
                    BuscaPagoExtractoMov1 = Lector.Rows(J)("Documento")
                    If Len(BuscaPagoExtractoMov1) = 0 Then
                        BuscaPagoExtractoMov1 = 0
                    End If
                    Strsql = "Update TblForPagos "
                    Strsql = Strsql & " Set IntConciliado = 1"
                    Strsql = Strsql & " Where IntEmpresa = " & Lector.Rows(J)("Empresa")
                    Strsql = Strsql & " And IntTipoRecibo = " & Lector.Rows(J)("TipoRecibo")
                    Strsql = Strsql & " And IntRecibo = " & Lector.Rows(J)("Recibo")
                    Strsql = Strsql & " And IntId = " & Lector.Rows(J)("Id")
                    Cl_Funciones.EjecutaInstruccion(Strsql, 1)





                End If
                J = Lector.Rows.Count - 1

            Next J
            'Cmd.ActualizarDatosDataSet2("TB1")
        Catch ex As Exception

        End Try
    End Function


    Public Function BuscaPagoExtractoExtracto(ByVal PbytTipo As Byte, ByVal PBanco As String, ByVal PAno As Integer, ByVal PPeriodo As Integer, ByVal PStrDocumento As String, ByVal PFecha As Date, ByVal Pintvalor As Double) As String
        Dim Strsql As String
        BuscaPagoExtractoExtracto = ""

        Dim Cmd As Cl_EjecutarSQL
        Dim Lector As DataTable
        Try



            Strsql = "SELECT Top 1 IntId as Id" & vbCrLf
            Strsql += ",IntEmpresa as Empresa" & vbCrLf
            Strsql += ",IntAno as Ano" & vbCrLf
            Strsql += ",IntPeriodo as Periodo" & vbCrLf
            Strsql += ",StrBanco as  Banco" & vbCrLf
            Strsql += ",Isnull(StrDocumento,0) as Documento" & vbCrLf
            Strsql += ",IntConciliado as Conciliado" & vbCrLf
            Strsql += "FROM TblExtracto" & vbCrLf
            Strsql += "WHERE IntEmpresa= " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "AND IntAno=" & PAno & vbCrLf
            Strsql += "AND IntPeriodo=" & PPeriodo & vbCrLf
            Strsql += "AND StrBanco='" & PBanco & "'" & vbCrLf
            Strsql += "AND IntConciliado=0" & vbCrLf
            If PbytTipo = 1 Then
                Strsql += "AND DatFecha='" & PFecha & "'" & vbCrLf
            End If
            Strsql += "AND IntValor=" & Pintvalor & vbCrLf



            Cmd = New Cl_EjecutarSQL(1)
            Lector = New DataTable
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

            Dim J As Integer
            J = 0

            For J = 0 To Lector.Rows.Count - 1


                Lector.Rows(J)("Conciliado") = 1
                BuscaPagoExtractoExtracto = Lector.Rows(J)("Documento")
                If BuscaPagoExtractoExtracto = "" Then
                    BuscaPagoExtractoExtracto = "0"
                End If
                J = Lector.Rows.Count - 1


            Next J

            Cmd.ActualizarDatosDataSet2("TB1")
        Catch ex As Exception

        End Try
    End Function
    Public Sub GenerarInforme(ByVal Pintforme As Byte)
        Dim sql As String = ""
        Dim UltSecc As Byte = 0
        Dim PstrCaracteristicas As String = ""
        Dim cmd As New Cl_EjecutarSQL(1)
        Dim Fuente As String = Cl_FuncionesBD.GetEmpresaCampoString("StrFuenteNombre")
        Dim Tamano As Double = Cl_FuncionesBD.GetEmpresaCampoDouble("StrFuenteTamano")
        'Forma.GrupoNivel.CargarParametros()



        Try

            PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
            Select Case Pintforme
                Case 1
                    ImprimirConciliacion(Fuente, Tamano)
                Case 2
                    ImprimirBanco(Fuente, Tamano)
            End Select

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Public Function SqlConciliacion() As String
        Dim StrSql As String = ""

        StrSql = "SELECT IntTipoRecibo" & vbCrLf
        StrSql = StrSql & ",IntRecibo" & vbCrLf
        StrSql = StrSql & ",StrBanco" & vbCrLf
        StrSql = StrSql & ",StrDocumentoM" & vbCrLf
        StrSql = StrSql & ",StrDocumentoE" & vbCrLf
        StrSql = StrSql & ",IntExtracto" & vbCrLf
        StrSql = StrSql & ",IntValor" & vbCrLf
        StrSql = StrSql & ",IntDiferencia" & vbCrLf
        StrSql = StrSql & ",StrDetalle" & vbCrLf
        StrSql = StrSql & ",DatFecha" & vbCrLf
        StrSql = StrSql & " From TmpExtracto" & vbCrLf
        StrSql = StrSql & " Where StrBanco = '" & Banco.TxtClave.Text & "'" & vbCrLf
        If Me.ChkSoloDiferencias.Checked = True Then
            StrSql = StrSql & " And IntDiferencia <> 0"
        End If
        Select Case Orden.Text
            Case "Vr Extracto"
                StrSql = StrSql & " Order by IntExtracto"
            Case "Vr Mvto"
                StrSql = StrSql & " Order by IntValor"
            Case "Fecha"
                StrSql = StrSql & " Order by DatFecha"
        End Select
        Return StrSql
    End Function



    Private Sub ImprimirConciliacion(ByVal PFuente As String, ByVal Ptamano As Double)
        Dim PstrCaracteristicas As String
        Dim PstrInforme As String = ""
        Dim Informe As New Cl_Informes(Me)
        Dim PintAlto As Integer
        Dim PintArr As Integer
        Dim PBolNegrilla As Integer = True
        Dim PBolEstilo As Boolean = False
        Dim StrSql As String

        Dim VCampos(30) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 80)
        Informe.SetAnchoCampo(VCampos, 2, 80)
        Informe.SetAnchoCampo(VCampos, 3, 80)
        Informe.SetAnchoCampo(VCampos, 4, 30)
        Informe.SetAnchoCampo(VCampos, 5, 80)
        Informe.SetAnchoCampo(VCampos, 6, 150)
        Informe.SetAnchoCampo(VCampos, 7, 100)
        Informe.SetAnchoCampo(VCampos, 8, 100)
        Informe.SetAnchoCampo(VCampos, 9, 100)


        StrSql = SqlConciliacion()


        Informe.CrearInforme(StrSql, "Conciliacion Bancaria")

        PstrInforme = "Conciliacion Bancaria"
        PstrCaracteristicas = "Banco: " & Me.Banco.TxtClave.Text & "   " & Me.Banco.CboDatos.Text
        PstrCaracteristicas += "   "
        PstrCaracteristicas += "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        Informe.LlenarArr(VCampos(1), "Dcto Ext", PintArr, PintAlto, 0, 0, 0, 0, PFuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "Dcto Mov", PintArr, PintAlto, 0, 0, 0, 0, PFuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "Fecha", PintArr, PintAlto, 0, 0, 0, 0, PFuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "Tipo", PintArr, PintAlto, 0, 0, 0, 0, PFuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "Doc", PintArr, PintAlto, 0, 0, 0, 0, PFuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "Forma Cruce", PintArr, PintAlto, 0, 0, 0, 0, PFuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "Vr Extracto", PintArr, PintAlto, 0, 0, 1, 0, PFuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "Vr Movimiento", PintArr, PintAlto, 0, 0, 1, 0, PFuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "DiFerencia", PintArr, PintAlto, 0, 0, 1, 0, PFuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, Ptamano)

        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 0
        PBolNegrilla = False
        Informe.LlenarArr(VCampos(1), "StrDocumentoE", PintArr, PintAlto, 1, 0, 0, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "StrDocumentoM", PintArr, PintAlto, 1, 0, 0, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "DatFecha", PintArr, PintAlto, 1, 2, 0, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "IntTipoRecibo", PintArr, PintAlto, 1, 0, 0, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "IntRecibo", PintArr, PintAlto, 1, 0, 0, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "StrDetalle", PintArr, PintAlto, 1, 0, 0, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "IntExtracto", PintArr, PintAlto, 1, 1, 1, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(8), "IntValor", PintArr, PintAlto, 1, 1, 1, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(9), "IntDiferencia", PintArr, PintAlto, 1, 1, 1, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.CrearDetalle("Detalle", "StrCodigo", 5, 1, True, False, False, 1)


        PBolNegrilla = True
        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(6), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "IntExtracto", PintArr, PintAlto, 1, 1, 1, 1, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(8), "IntValor", PintArr, PintAlto, 1, 1, 1, 1, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)
        Informe.LlenarArr(VCampos(9), "IntDiferencia", PintArr, PintAlto, 1, 1, 1, 1, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, Cl_VariablesGlobales.FormatoIValor, False)

        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeSimple()
    End Sub
    Public Function SqlBanco() As String
        Dim StrSql As String = ""
        Dim Cmd As Cl_EjecutarSQL
        Dim Lector As DataTable

        StrSql = "Select StrIdBanco as Banco From TblBancos"
        Cmd = New Cl_EjecutarSQL(1)
        Lector = New DataTable
        Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
        Dim J As Integer

        J = 0
        For J = 0 To Lector.Rows.Count - 1
            Call Cl_FuncionesBD.GetSaldoBancoPeriodo(Lector.Rows(J)("Banco"), Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)
        Next J
        Dim StrCondicion As String
        StrCondicion = " Where TblDocPagos.intempresa = " & Cl_VariablesGlobales.EmpresaActual
        'StrCondicion = StrCondicion & " And  TblDocPagos.DatFecha >= '" & Cl_VariablesGlobales.FechaInicial & "'"
        'StrCondicion = StrCondicion & " And TblDocPagos.DatFecha <= '" & Cl_VariablesGlobales.FechaFinal & "'"

        If Intervalo.OptIntervalo.EditValue = "Periodo" Then
            StrCondicion = StrCondicion & " And TblDocPagos.IntAno = " & Cl_VariablesGlobales.AgnoActual
            StrCondicion = StrCondicion & " And TblDocPagos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual

        Else
            StrCondicion = StrCondicion & " And cast(left(TblDocPagos.DatFecha,11) as datetime) BETWEEN '" & Intervalo.FechaI.Text & "' AND '" & Intervalo.FechaF.Text & "'" & vbCrLf
        End If

        StrCondicion = StrCondicion & " And TblTransacciones.intCuadre <> 0"
        'If XMBanco.Banco > " " Then
        StrCondicion = StrCondicion & " And Tblforpagos.StrBanco = '" & Banco.TxtClave.Text & "'"
        StrCondicion = StrCondicion & " And TblSaldosBancos.intEmpresa = " & Cl_VariablesGlobales.EmpresaActual
        StrCondicion = StrCondicion & " And TblSaldosBancos.intAno = " & Cl_VariablesGlobales.AgnoActual
        StrCondicion = StrCondicion & " And TblSaldosBancos.intPeriodo = " & Cl_VariablesGlobales.PeriodoActual
        'End If


        'StrSql = " SELECT Tblforpagos.StrBanco, TblDocPagos.DatFecha, Tblforpagos.IntTipoRecibo, Tblforpagos.IntRecibo, Tblforpagos.StrDocumento, TblTerceros.StrIdTercero, TblTerceros.StrNombre, TblFormasdePago.StrDescripcion, TblBancos.StrIdBanco"
        StrSql = " SELECT TblTerceros.StrIdTercero as Tercero, TblTerceros.StrNombre as Nombre,Tblforpagos.IntId,Tblforpagos.StrBanco as Banco, TblDocPagos.DatFecha as Fecha, Tblforpagos.IntTipoRecibo, Tblforpagos.IntRecibo, Tblforpagos.StrDocumento as Documento,  TblFormasdePago.StrDescripcion, TblBancos.StrIdBanco"

        StrSql = StrSql & ", Sum(TblSaldosBancos.IntSaldoI) as SaldoI"
        StrSql = StrSql & ", Sum(TblSaldosBancos.IntSaldoF) as SaldoF"
        StrSql = StrSql & ", TblBancos.StrDescripcion as DesBanco"
        StrSql = StrSql & ", Sum(Tblforpagos.IntSaldo) AS Saldo"
        StrSql = StrSql & ", (CASE TblForpagos.IntNaturaleza When 1 THEN Sum(abs(Tblforpagos.IntValor*TblTransacciones.intCuadre))  ELSE 0 END) AS '1'"
        StrSql = StrSql & ", (CASE TblForPagos.IntNaturaleza When 2 THEN Sum(abs(Tblforpagos.IntValor*TblTransacciones.intCuadre))  ELSE 0 END) AS '2' "
        StrSql = StrSql & " FROM TblForpagos"
        StrSql = StrSql & " INNER JOIN TblDocPagos ON  TblDocPagos.IntEmpresa = Tblforpagos.IntEmpresa and  TblDocPagos.IntTipoRecibo = Tblforpagos.IntTipoRecibo And TblDocPagos.IntRecibo = Tblforpagos.IntRecibo "
        StrSql = StrSql & " INNER JOIN TblTransacciones ON TblTransacciones.IntidTransaccion = TblDocPagos.IntTipoRecibo AND TblTransacciones.IntEmpresa = TblDocPagos.IntEmpresa "
        StrSql = StrSql & " INNER JOIN TblTerceros ON TblTerceros.StrIdTercero = TblDocPagos.StrTercero"
        StrSql = StrSql & " INNER JOIN TblFormasdePago on TblFormasdePago.IntIdFormaPago = Tblforpagos.IntForPago"
        StrSql = StrSql & " LEFT JOIN TblBancos ON TblBancos.StrIdBanco = Tblforpagos.StrBanco"
        StrSql = StrSql & " LEFT JOIN TblSaldosBancos ON TblSaldosBancos.StrBanco = TblBancos.StrIdBanco"
        StrSql = StrSql & StrCondicion
        'Where TblDocPagos.intempresa = 1 And  TblDocPagos.DatFecha >= '2009-12-01' And TblDocPagos.DatFecha <= '2009-12-31 11:59' And TblTransacciones.intCuadre <> 0 And Tblforpagos.StrBanco = '06' 
        StrSql = StrSql & "GROUP BY Tblforpagos.IntId,Tblforpagos.StrBanco, TblDocPagos.DatFecha, Tblforpagos.IntTipoRecibo, Tblforpagos.IntRecibo, Tblforpagos.StrDocumento, TblTerceros.StrIdTercero, TblTerceros.StrNombre, TblFormasdePago.StrDescripcion, TblBancos.StrIdBanco,TblForpagos.IntNaturaleza,TblBancos.StrDescripcion "
        StrSql = StrSql & "ORDER BY TblDocPagos.DatFecha, Tblforpagos.IntTipoRecibo, Tblforpagos.IntRecibo"

        'StrSql = StrSql & " (CASE TblForpagos.IntNaturaleza When 1 THEN Sum(abs(Tblforpagos.IntValor*TblTransacciones.intCuadre))  ELSE 0 END) AS '1',"
        'StrSql = StrSql & " (CASE TblForPagos.IntNaturaleza When 2 THEN Sum(abs(Tblforpagos.IntValor*TblTransacciones.intCuadre))  ELSE 0 END) AS '2'"
        'StrSql = StrSql & " FROM TblTransacciones INNER JOIN (TblTerceros INNER JOIN (TblDocPagos INNER JOIN (TblFormasdePago INNER JOIN (TblBancos INNER JOIN Tblforpagos ON TblBancos.StrIdBanco = Tblforpagos.StrBanco) ON TblFormasdePago.IntIdFormaPago = Tblforpagos.IntForPago) ON (TblDocPagos.IntRecibo = Tblforpagos.IntRecibo) AND (TblDocPagos.IntTipoRecibo = Tblforpagos.IntTipoRecibo) "
        'StrSql = StrSql & " AND (TblDocPagos.IntEmpresa = Tblforpagos.IntEmpresa)) ON TblTerceros.StrIdTercero = TblDocPagos.StrTercero) ON (TblTransacciones.IntidTransaccion = TblDocPagos.IntTipoRecibo) AND (TblTransacciones.IntEmpresa = TblDocPagos.IntEmpresa)"
        'StrSql = StrSql & StrCondicion
        'StrSql = StrSql & " GROUP BY Tblforpagos.StrBanco, TblDocPagos.DatFecha, Tblforpagos.IntTipoRecibo, Tblforpagos.IntRecibo, Tblforpagos.StrDocumento, TblTerceros.StrIdTercero, TblTerceros.StrNombre, TblFormasdePago.StrDescripcion, TblBancos.StrIdBanco,TblForpagos.IntNaturaleza"
        'StrSql = StrSql & " ORDER BY TblDocPagos.DatFecha, Tblforpagos.IntTipoRecibo, Tblforpagos.IntRecibo"



        Return StrSql
    End Function



    Private Sub ImprimirBanco(ByVal PFuente As String, ByVal Ptamano As Double)
        Dim PstrCaracteristicas As String
        Dim PstrInforme As String = ""
        Dim Informe As New Cl_Informes(Me)
        Dim PintAlto As Integer
        Dim PintArr As Integer
        Dim PBolNegrilla As Integer = True
        Dim PBolEstilo As Boolean = False
        Dim StrSql As String

        Dim VCampos(30) As Cl_VariablesGlobales.CamposInf

        Informe.SetAnchoCampo(VCampos, 1, 60)
        Informe.SetAnchoCampo(VCampos, 2, 20)
        Informe.SetAnchoCampo(VCampos, 3, 60)
        Informe.SetAnchoCampo(VCampos, 4, 60)
        Informe.SetAnchoCampo(VCampos, 5, 80)
        Informe.SetAnchoCampo(VCampos, 6, 220)
        Informe.SetAnchoCampo(VCampos, 7, 100)
        Informe.SetAnchoCampo(VCampos, 8, 100)
        Informe.SetAnchoCampo(VCampos, 9, 100)

        Informe.SetAnchoCampo(VCampos, 11, 80)
        Informe.SetAnchoCampo(VCampos, 12, 20)
        Informe.SetAnchoCampo(VCampos, 13, 150)
        Informe.SetAnchoCampo(VCampos, 14, 80)

        StrSql = SqlBanco()

        Informe.CrearInforme(StrSql, "Informe movimiento banco")
        PstrCaracteristicas = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual

        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 82
        Informe.LlenarArr(VCampos(1), "FECHA", PintArr, PintAlto, 0, 0, 0, 0, PFuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "TR", PintArr, PintAlto, 0, 0, 0, 0, PFuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "DCTO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "DOC REF", PintArr, PintAlto, 0, 0, 0, 0, PFuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "TERCERO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "NOMBRE", PintArr, PintAlto, 0, 0, 0, 0, PFuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "ABONO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "CARGO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "SALDO", PintArr, PintAlto, 0, 0, 1, 0, PFuente, Ptamano, True, Cl_VariablesGlobales.BordeTit, Cl_VariablesGlobales.ColorIFondoTit, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearEnc("Encabezado", 100, PstrInforme, PstrCaracteristicas, Informe.ACampos, True, True, PFuente, Ptamano)



        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 0
        PBolNegrilla = True
        Dim PSaldoI As String
        Dim PSaldoF As String
        PSaldoI = Format(Cl_FuncionesBD.GetBancoSaldoCampoDouble(Banco.TxtClave.Text, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntSaldoI", False), "0,0")
        PSaldoF = Format(Cl_FuncionesBD.GetBancoSaldoCampoDouble(Banco.TxtClave.Text, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "IntSaldoF", False), "0,0")

        Informe.LlenarArr(VCampos(11), "BANCO", PintArr, PintAlto, 0, 0, 0, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(12), "Banco", PintArr, PintAlto, 1, 0, 0, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(13), "Desbanco", PintArr, PintAlto, 1, 0, 0, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(11), "SALDO INICIAL", 15, PintAlto, 0, 0, 0, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(13), "SaldoI", 15, PintAlto, 1, 1, 1, 0, PFuente, Ptamano, PBolNegrilla, 0,Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(13), PSaldoI, 15, PintAlto, 0, 0, 1, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(11), "SALDO FINAL", 30, PintAlto, 0, 0, 0, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(13), "SaldoF", 30, PintAlto, 1, 1, 1, 0, PFuente, Ptamano, PBolNegrilla, 0,Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(13), PSaldoF, 30, PintAlto, 0, 0, 1, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearGrupoAnt("Grupo1", "Banco", "Banco", 1, 60, PBolNegrilla, False, True, Informe.ACampos)


        Array.Resize(Informe.ACampos, 0)
        PintAlto = 15
        PintArr = 0
        PBolNegrilla = False
        Informe.LlenarArr(VCampos(1), "Fecha", PintArr, PintAlto, 1, 2, 0, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(2), "IntTipoRecibo", PintArr, PintAlto, 1, 0, 0, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(3), "IntRecibo", PintArr, PintAlto, 1, 0, 0, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(4), "Documento", PintArr, PintAlto, 1, 0, 0, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(5), "Tercero", PintArr, PintAlto, 1, 0, 0, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(6), "Nombre", PintArr, PintAlto, 1, 0, 0, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "1", PintArr, PintAlto, 1, 1, 1, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "2", PintArr, PintAlto, 1, 1, 1, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(9), "saldo", PintArr, PintAlto, 1, 1, 1, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.CrearDetalle("Detalle", "StrCodigo", 1, 5, True, False, False, 1)


        PBolNegrilla = True
        Array.Resize(Informe.ACampos, 0)
        PintArr = 10
        PintAlto = 15
        Informe.LlenarArr(VCampos(6), "TOTALES", PintArr, PintAlto, 0, 0, 0, 0, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(7), "1", PintArr, PintAlto, 1, 1, 1, 1, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        Informe.LlenarArr(VCampos(8), "2", PintArr, PintAlto, 1, 1, 1, 1, PFuente, Ptamano, PBolNegrilla, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)
        'Informe.LlenarArr(VCampos(9), "saldo", PintArr, PintAlto, 1, 1, 1, 0, PFuente, Ptamano, PBolNegrilla, 0,Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False)

        Informe.CrearTotal("Total", 5, Informe.ACampos)

        Informe.MostrarInformeSimple()
    End Sub

    Private Sub CmdBanco_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdBanco.Click
        GenerarInforme(2)
    End Sub

    Private Sub PanelPpal_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles PanelPpal.Paint

    End Sub
End Class