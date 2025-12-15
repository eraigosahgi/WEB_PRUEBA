Imports FworkHgi
Imports System.IO

Public Class FrmPuntos
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Public cmdProductos As Cl_EjecutarSQL
    Public cmdFPago As Cl_EjecutarSQL
    Private Sub Iniciar(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)
        MostrarDatosProductos()
        MostrarDatosFPago()
        MostrarValorPuntos()
        MostrarConfigPuntosColombia()
    End Sub

    Private Sub DgrProductos_Guardar(sender As Object) Handles DgrProductos.Guardar
        Try
            cmdProductos.GrabarGrid()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub CmdConsultar_Click(sender As Object, e As EventArgs) Handles CmdConsultar.Click
        MostrarDatosProductos()
    End Sub
    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MostrarDatosProductos()
        Dim StrSql As String = ""
        Dim StrCondicion As String = ""

        StrCondicion = "WHERE IntPuntos>=0"
        StrCondicion = StrCondicion & Cl_FuncionesBD.GetCondCombo(TblLinea, "StrLinea")
        StrCondicion = StrCondicion & Cl_FuncionesBD.GetCondCombo(TblGrupo, "StrGrupo")

        Try
            StrSql = "SELECT StrTransaccion as transaccion,StrLinea as Linea " & vbCrLf
            StrSql += ",StrGrupo as Grupo " & vbCrLf
            StrSql += ",StrProducto as Producto " & vbCrLf
            StrSql += ",IntValorTotal as ValorTotal " & vbCrLf
            StrSql += ",IntCantidad as Cantidad " & vbCrLf
            StrSql += ",IntPuntos as Puntos " & vbCrLf
            StrSql += " FROM TblPuntosXProductos" & vbCrLf
            StrSql += StrCondicion
            cmdProductos = New Cl_EjecutarSQL(1)
            DgrProductos.DataSource = cmdProductos.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            DgrProductos.GridView1.FocusedColumn = DgrProductos.GridView1.Columns("Producto")
            With DgrProductos
                .GridView1.Columns("ValorTotal").DisplayFormat.FormatString = "#"
                .GridView1.Columns("Puntos").DisplayFormat.FormatString = "#"
                .GridView1.Columns("transaccion").Tag = "TblTransacciones"
                .GridView1.Columns("Linea").Tag = "TblLineas"
                .GridView1.Columns("Grupo").Tag = "TblGrupos"
                .GridView1.Columns("Producto").Tag = "TblProductos"
            End With
            DgrProductos.Formatogrid(True)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MostrarDatosFPago()
        Dim StrSql As String = ""

        Try
            StrSql = "SELECT IntFormaPago as FormaPago " & vbCrLf
            StrSql += ",IntValorTotal as ValorTotal " & vbCrLf
            StrSql += ",IntPuntos as Puntos " & vbCrLf
            StrSql += ",IntTipo as Tipo " & vbCrLf
            StrSql += " FROM TblPuntosXFPago" & vbCrLf
            StrSql += " WHERE IntTipo=0" & vbCrLf
            cmdFPago = New Cl_EjecutarSQL(1)
            DgrFormaPago.DataSource = cmdFPago.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            DgrFormaPago.GridView1.FocusedColumn = DgrProductos.GridView1.Columns("FormaPago")
            cmdFPago.ds.Tables(0).Columns("Tipo").DefaultValue = 0

            With DgrFormaPago
                .GridView1.Columns("ValorTotal").DisplayFormat.FormatString = "#"
                .GridView1.Columns("Puntos").DisplayFormat.FormatString = "#"
                .GridView1.Columns("FormaPago").Tag = "TblFormasdePago"
                .GridView1.Columns("Tipo").Visible = False
            End With
            DgrFormaPago.Formatogrid(True)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub DgrFormaPago_Guardar(sender As Object) Handles DgrFormaPago.Guardar
        Try
            cmdFPago.GrabarGrid()
        Catch ex As Exception

        End Try
    End Sub
    ''' <summary>
    ''' Método general para cargar campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MostrarValorPuntos()
        Dim StrSql As String = ""
        Dim Dt As DataTable = New DataTable()
        Dim cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)

        Try
            StrSql = "SELECT IntFormaPago as FormaPago " & vbCrLf
            StrSql += ",IntValorTotal as ValorTotal " & vbCrLf
            StrSql += ",IntPuntos as Puntos " & vbCrLf
            StrSql += ",IntTipo as Tipo " & vbCrLf
            StrSql += " FROM TblPuntosXFPago" & vbCrLf
            StrSql += " WHERE IntTipo=1" & vbCrLf
            Dt = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

            If Dt.Rows.Count > 0 Then
                TxtVrPuntos.Text = Dt.Rows(0)("ValorTotal")
                TxtPuntos.Text = Dt.Rows(0)("Puntos")
                TblFPago.TxtClave.Text = Dt.Rows(0)("FormaPago")
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Método para mostrar la configuración de los Puntos Colombia
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MostrarConfigPuntosColombia()
        Dim StrSql As String = ""
        Dim Dt As DataTable = New DataTable()
        Dim cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)

        Try
            StrSql = "SELECT IntIdEmpresa" & vbCrLf
            StrSql += ",isnull(StrPrefijo,'') as StrPrefijo " & vbCrLf
            StrSql += ",isnull(StrRutaCertificado,'') as StrRutaCertificado " & vbCrLf
            StrSql += ",isnull(StrToken,'') as StrToken " & vbCrLf
            StrSql += ",DatFechaHora " & vbCrLf
            StrSql += ",isnull(StrClientID,'') as ClientID " & vbCrLf
            StrSql += ",isnull(StrClientSecret,'') as ClientSecret " & vbCrLf
            StrSql += ",isnull(StrScope,'') as Scope " & vbCrLf
            StrSql += ",isnull(StrUrlPuntosColombia,'') as UrlPuntosColombia " & vbCrLf
            StrSql += ",isnull(StrClaveCertificado,'') as ClaveCertificado " & vbCrLf

            StrSql += ",isnull(StrUrlFtp,'') as StrUrlFtp " & vbCrLf
            StrSql += ",isnull(StrUsuario,'') as StrUsuario " & vbCrLf
            StrSql += ",isnull(StrClave,'') as StrClave " & vbCrLf

            StrSql += " FROM TblPuntosColombia" & vbCrLf
            StrSql += " WHERE IntIdEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf

            Dt = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

            If Dt.Rows.Count > 0 Then
                TxtPrefijo.Text = Dt.Rows(0)("StrPrefijo")
                TxtRuta.Text = Dt.Rows(0)("StrRutaCertificado")
                TxtToken.Text = Dt.Rows(0)("StrToken")
                TxtFecha.Time = Dt.Rows(0)("DatFechaHora")
                txtClientID.Text = Dt.Rows(0)("ClientID")
                txtClientSecret.Text = Dt.Rows(0)("ClientSecret")
                txtScope.Text = Dt.Rows(0)("Scope")
                txturlPc.Text = Dt.Rows(0)("UrlPuntosColombia")
                txtclaveCertificado.Text = Dt.Rows(0)("ClaveCertificado")
                txtsftp.Text = Dt.Rows(0)("StrUrlFtp")
                txtusuariosftp.Text = Dt.Rows(0)("StrUsuario")
                txtclavesftp.Text = Dt.Rows(0)("StrClave")
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub


    Private Sub btnGrabar_Click(sender As Object, e As EventArgs) Handles btnGrabar.Click
        Dim StrSql As String = ""
        Dim Valor As Double
        Valor = TxtVrPuntos.Text

        StrSql = "delete from TblPuntosXFPago " & vbCrLf
        StrSql += "WHERE IntTipo=1"
        Call Cl_Funciones.EjecutaInstruccion(StrSql, 1)

        StrSql = "insert into TblPuntosXFPago(IntFormaPago,IntValorTotal,IntPuntos,IntTipo)" & vbCrLf
        StrSql += "Select " & TblFPago.TxtClave.Text & vbCrLf
        StrSql += "," & Valor & vbCrLf
        StrSql += "," & TxtPuntos.Text & vbCrLf
        StrSql += ",1" & vbCrLf

        Call Cl_Funciones.EjecutaInstruccion(StrSql, 1)
    End Sub

    Private Sub HgiBtnBuscarRuta_Click(sender As Object, e As EventArgs) Handles HgiBtnBuscarRuta.Click
        TxtRuta.Text = Cl_Funciones.MostarDialogoImportar1("", "Archivo de Certificado (*.p12)|*.p12")
    End Sub



    Private Sub CmdGrabar_Click(sender As Object, e As EventArgs) Handles CmdGrabar.Click
        Dim StrSql As String = ""
        Dim Dt As DataTable = New DataTable()
        Dim cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL(1)
        Try
            Dim Valor As Double
            Valor = TxtVrPuntos.Text
            Dim intEmpresa As Integer = Cl_VariablesGlobales.EmpresaActual

            StrSql = "SELECT IntIdEmpresa" & vbCrLf
            StrSql += " FROM TblPuntosColombia" & vbCrLf
            StrSql += " WHERE IntIdEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf

            Dt = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            'Valida si existe información en la tabla para ver si la crea o la actualiza.
            If Dt.Rows.Count > 0 Then
                StrSql = "UPDATE TblPuntosColombia  " & vbCrLf
                StrSql += "SET IntIdEmpresa= " & intEmpresa & vbCrLf
                StrSql += ",StrPrefijo ='" & TxtPrefijo.Text & "'" & vbCrLf
                StrSql += ",StrRutaCertificado = '" & TxtRuta.Text & "'" & vbCrLf
                StrSql += ",StrToken = '" & TxtToken.Text & "'" & vbCrLf
                StrSql += ",DatFechaHora = '" & TxtFecha.Text & "'" & vbCrLf
                StrSql += ",StrClientID= '" & txtClientID.Text & "'" & vbCrLf
                StrSql += ",StrClientSecret = '" & txtClientSecret.Text & "'" & vbCrLf
                StrSql += ",StrScope = '" & txtScope.Text & "'"
                StrSql += ",StrUrlPuntosColombia = '" & txturlPc.Text & "'"
                StrSql += ",StrClaveCertificado= '" & txtclaveCertificado.Text & "'"
                StrSql += ",StrUrlFtp = '" & txtsftp.Text & "'"
                StrSql += ",StrUsuario = '" & txtusuariosftp.Text & "'"
                StrSql += ",StrClave= '" & txtclavesftp.Text & "'"
                StrSql += "WHERE IntIdEmpresa=" & intEmpresa
            Else
                StrSql = "INSERT INTO TblPuntosColombia  " & vbCrLf
                StrSql += "(IntIdEmpresa,StrPrefijo,StrRutaCertificado,StrToken,DatFechaHora,StrClientID,StrClientSecret,StrScope,StrUrlPuntosColombia,StrClaveCertificado,StrUrlFtp,StrUsuario,StrClave) VALUES (" & vbCrLf
                StrSql += Cl_VariablesGlobales.EmpresaActual & vbCrLf
                StrSql += ",'" & TxtPrefijo.Text & "'" & vbCrLf
                StrSql += ",'" & TxtRuta.Text & "'" & vbCrLf
                StrSql += ",'" & TxtToken.Text & "'" & vbCrLf
                StrSql += ",'" & TxtFecha.Text & "'" & vbCrLf
                StrSql += ",'" & txtClientID.Text & "'" & vbCrLf
                StrSql += ",'" & txtClientSecret.Text & "'" & vbCrLf
                StrSql += ",'" & txtScope.Text & "'"
                StrSql += ",'" & txturlPc.Text & "'"
                StrSql += ",'" & txtclaveCertificado.Text & "'"
                StrSql += ",'" & txtsftp.Text & "'"
                StrSql += ",'" & txtusuariosftp.Text & "'"
                StrSql += ",'" & txtclavesftp.Text & "') "
            End If
            Call Cl_Funciones.EjecutaInstruccion(StrSql, 1)
            Cl_FuncionesForms.MensajeInforma("Datos guardados con exito")
        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
        End Try
    End Sub

    Private Sub HgiBuscarKeySftp_Click(sender As Object, e As EventArgs) Handles HgiBuscarKeySftp.Click
        txtclavesftp.Text = Cl_Funciones.MostarDialogoImportar1("", "Archivo de Clave Sftp (*.ppk)|*.ppk")
    End Sub
End Class