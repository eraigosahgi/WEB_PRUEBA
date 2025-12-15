Imports FworkHgi
Imports System.Array
Imports System.IO

Public Class FrmUbicacionLote
    Public Funciones As New Cl_Funciones(Me)
    Public FuncionesForms As New Cl_FuncionesForms(Me)
    Dim Strsql As String
    Dim CmdLotes As New Cl_EjecutarSQL
    Public ControlesActivar(1) As Cl_Versiones.ControlesHgi
    Dim mensaje As String = ""
    Dim Pausado As Boolean

    Private Sub FrmUbicacionLote_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)

        With CboDato
            .Properties.Items.Clear()
            .Properties.Items.Add("Dato1")
            .Properties.Items.Add("Dato2")
            .Properties.Items.Add("Dato3")
            .Properties.Items.Add("Dato4")
            .Properties.Items.Add("Dato5")
            .Properties.Items.Add("Dato6")
            .Properties.Items.Add("Dato7")
            .Properties.Items.Add("Dato8")
            .Properties.Items.Add("Dato9")
            .Properties.Items.Add("")
        End With
        CboDato.SelectedIndex = 0
        LblDato1.Text = Cl_VariablesGlobales.ProdDato1
        Dato1.Width = 350

    End Sub


    Private Sub TblUbicaciones_TeclaEnter(ByVal Sender As Object) Handles TblUbicaciones.TeclaEnter
        Try
            LeerDetalle(False)
        Catch
        End Try
    End Sub
    Private Sub TblLotes_TeclaEnter(Sender As Object) Handles TblLotes.TeclaEnter
        Try
            ActualizaUbicacionLote()
        Catch
        End Try
    End Sub

    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            With DgrDetalle
                If TblUbicaciones.TxtClave.Text <> "" Then
                    Strsql = "SELECT" & vbCrLf
                    Strsql += "StrProducto as Producto" & vbCrLf
                    Strsql += ",StrLote as Lote" & vbCrLf
                    Strsql += ",StrUbicacion as Ubicacion" & vbCrLf
                    Strsql += "From TblLotes" & vbCrLf
                    Strsql += "WHERE StrUbicacion ='" & TblUbicaciones.TxtClave.Text & "'"
                    .DataSource = Nothing
                    .DataSource = CmdLotes.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
                    CmdLotes.ds.Tables("TB1").Columns("Ubicacion").DefaultValue = TblUbicaciones.TxtClave.Text
                    .GridView1.Columns("Ubicacion").Tag = "TblUbicaciones"
                    .GridView1.Columns("Producto").Tag = "Tblproductos"
                    '.GridView1.Columns("Bodega").Tag = "TblBodegas"
                    DgrDetalle.Formatogrid(False)
                    DgrDetalle.AltoAnchoGrid(800, 800, 8)

                End If
            End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub

    Public Sub ActualizaUbicacionLote()
        Dim saldo As Double
        Try
            'se valida si el producto el lote estan en blanco
            If TblProductos.TxtClave.Text <> "" Or TblLotes.TxtClave.Text <> "" Then
                If (TblProductos.TxtClave.Text = "0" And TblLotes.TxtClave.Text = "0") Then
                    TblProductos.TxtClave.Text = ""
                    TblLotes.TxtClave.Text = ""
                    TblProductos.Focus()
                    Exit Sub
                End If
                'se valida si el lote existe
                If Cl_FuncionesBD.GetLoteCampoString(TblLotes.TxtClave.Text, TblProductos.TxtClave.Text, "StrLote") = "" Then
                    Cl_FuncionesForms.MensajeAdvierte("El lote no existe")
                Else


                    saldo = Cl_FuncionesBD.GetInventarioSaldo(TblProductos.TxtClave.Text, TblLotes.TxtClave.Text, "0", "0", TblBodega.TxtClave.Text, "0", True, False, False, True)
                    'valida si tiene saldo en la bodega seleccionada
                    If saldo > 0 Then
                        Strsql = "update TblLotes" & vbCrLf
                        Strsql += "Set StrUltUbicacion = StrUbicacion" & vbCrLf
                        Strsql += ",StrUbicacion = '" & TblUbicaciones.TxtClave.Text & "'" & vbCrLf
                        Strsql += ",StrUsuarioUbico	 = '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
                        Strsql += "WHERE StrProducto ='" & TblProductos.TxtClave.Text & "'" & vbCrLf
                        Strsql += "and Strlote ='" & TblLotes.TxtClave.Text & "'"
                        Cl_Funciones.EjecutaInstruccion(Strsql, 1)
                    Else
                        'Valida el saldo en alguna bodega
                        saldo = Cl_FuncionesBD.GetInventarioSaldo(TblProductos.TxtClave.Text, TblLotes.TxtClave.Text, "0", "0", "0", "0", True, False, False, False)
                        If saldo > 0 Then
                            Cl_FuncionesForms.MensajeAdvierte("Favor verificar el saldo del producto o comunicarse con el departamento de inventarios")
                        Else
                            'Actualiza el parametro en el lote y envia correo
                            EnviarMailUsuario(TblProductos.TxtClave.Text, TblLotes.TxtClave.Text, Cl_FuncionesBD.GetLoteCampoString(TblLotes.TxtClave.Text, TblProductos.TxtClave.Text, "StrEAN"), TblUbicaciones.TxtClave.Text)
                            Strsql = "update TblLotes" & vbCrLf
                            Strsql += "Set StrUltUbicacion = StrUbicacion" & vbCrLf
                            Strsql += ",StrUbicacion = '" & TblUbicaciones.TxtClave.Text & "'" & vbCrLf
                            Strsql += ",StrUsuarioUbico	 = '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
                            Strsql += "WHERE StrProducto ='" & TblProductos.TxtClave.Text & "'" & vbCrLf
                            Strsql += "and Strlote ='" & TblLotes.TxtClave.Text & "'"
                            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
                        End If
                    End If


                End If
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
        LeerDetalle(False)
        TblProductos.TxtClave.Text = ""
        TblLotes.TxtClave.Text = ""
        TblProductos.Focus()
    End Sub


    'Private Sub DgrDetalle_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrDetalle.CambiaColumna
    '    MuestraProducto()
    'End Sub


    Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
        CmdLotes.GrabarGrid(True)

    End Sub

    Private Sub DgrDetalle_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
        CmdLotes.GrabarGrid(True)
    End Sub


    Private Sub CboProductos_TeclaEnter(Sender As Object) Handles CboProductos.TeclaEnter
        BuscarparametroProduto()

    End Sub

    Public Function ActualizaDato1() As String

        Try
            If CboProductos.TxtClave.Text <> "" Then
                Strsql = "update TblProductos" & vbCrLf
                Strsql += "Set StrParam" & CboDato.SelectedIndex + 1 & " ='" & Dato1.Text & "'" & vbCrLf
                Strsql += "WHERE StrIdProducto ='" & CboProductos.TxtClave.Text & "'"
                mensaje = Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

        Return mensaje

    End Function

    Private Sub CmdCargar_Click(sender As Object, e As EventArgs) Handles CmdCargar.Click
        ActualizaDato1()
        If mensaje = "OK" Then
            Cl_FuncionesForms.MensajeSatisfactorio("El producto se actualizo correctamente.")
        Else
            Cl_FuncionesForms.MensajeCriticoOk(mensaje)
        End If
    End Sub
    Private Sub TblProductos_Valida(sender As Object, e As EventArgs) Handles TblProductos.Valida

        If Cl_VariablesGlobales.CodProducto <> Nothing Then
            Dim Codigo As String = ""
            If Cl_VariablesGlobales.CodProducto <> 0 Then
                Codigo = Cl_FuncionesBD.GetLoteCampoEAN(Cl_VariablesGlobales.CodProducto, "StrLote")
            End If

            If Len(Codigo) > 0 Then
                TblLotes.TxtClave.Text = Codigo
                ActualizaUbicacionLote()
                Cl_VariablesGlobales.CodProducto = ""
                TblProductos.Focus()
            End If
        End If

    End Sub
    Private Sub EnviarMailUsuario(ByVal PstrProducto As String, ByVal PstrLote As String, ByVal PstrEAN As String, ByVal PstrUbicacion As String)

        Dim Sql As String = String.Empty
        Dim dt As DataTable = New DataTable()
        Dim cmd As Cl_EjecutarSQL = New Cl_EjecutarSQL()
        Dim i As Integer = 0
        Dim EPCuenta As String = ""
        Dim EPDeDir As String = ""
        Dim EPDeNombre As String = ""
        Dim EPPwd As String = ""
        Dim EPSSL As Byte = 0
        Dim EPHostEnvio As String = ""
        Dim EPCC As String = ""
        Dim EPPuerto As Integer = 1
        Dim CamposMail As New Cl_VariablesGlobales.CamposMail

        Sql = "SELECT StrUsuario as Usuario" & vbCrLf
        Sql += " from TblCorreosPos" & vbCrLf
        Sql += " Where IntTipoProceso = 2" & vbCrLf
        dt = cmd.SelectSqlDataSet(Sql, "TB1").Tables("TB1")

        If dt.Rows.Count > 0 Then
            Cl_FuncionesBD.GetParametrosVariablesCorreo("1", EPCuenta, EPDeDir, EPDeNombre, EPPwd, EPSSL, EPHostEnvio, EPCC, EPPuerto)
            For i = 0 To dt.Rows.Count - 1
                Dim Envio As Integer = Cl_FuncionesBD.GetCorreoEnvio
                Try
                    With CamposMail
                        .Envio = Envio
                        .Cuenta = Cl_FuncionesBD.GetUsuarioCampoString(dt.Rows(i)("Usuario").ToString(), "StrMail")
                        .Asunto = "Ubicación Producto sin Existencia"
                        .Cuerpo = ""
                        .Cuerpo += "Señor(a): " & vbCrLf
                        .Cuerpo += Cl_FuncionesBD.GetUsuarioCampoString(dt.Rows(i)("Usuario").ToString(), "StrNombre") & vbCrLf & vbCrLf
                        .Cuerpo += "Estamos Informando que se realizó la siguiente novedad en el proceso de ubicación de lote " & vbCrLf
                        .Cuerpo += vbCrLf
                        .Cuerpo += "Producto:" & PstrProducto & vbCrLf
                        .Cuerpo += "Lote: " & PstrLote & vbCrLf
                        .Cuerpo += "Codigo EAN: " & PstrEAN & vbCrLf
                        .Cuerpo += "Nueva Ubicación: " & PstrUbicacion & vbCrLf
                        .Cuerpo += "Usuario: " & Cl_VariablesGlobales.Usuario.Nombre & vbCrLf

                        .Cuerpo += vbCrLf
                        .Cuerpo += vbCrLf
                        .Cuerpo += "Cordialmente " & vbCrLf
                        .Cuerpo += Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa") & vbCrLf

                        mail.enviar(CamposMail, False, True, EPCuenta, EPDeDir, EPDeNombre, EPPwd, EPSSL, EPHostEnvio, EPPuerto, EPCC, "0")
                    End With

                Catch ex As Exception
                    Cl_Funciones.DesplegarError(ex)
                End Try
            Next

        End If


    End Sub

    Private Sub BtnPausar_Click(sender As Object, e As EventArgs) Handles BtnPausar.Click
        If Pausado Then

            BtnPausar.Text = "Pausar"
            TblUbicaciones.Enabled = True
            TblProductos.Enabled = True
            TblLotes.Enabled = True
            Pausado = False
            TblBodega.Focus()
        Else
            BtnPausar.Text = "Activar"
            TblUbicaciones.Enabled = False
            TblProductos.Enabled = False
            TblLotes.Enabled = False
            Pausado = True
            TblBodega.Focus()
        End If
    End Sub

    Private Sub CboDato_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CboDato.SelectedIndexChanged
        Select Case CboDato.SelectedIndex
            Case 0
                LblDato1.Text = Cl_VariablesGlobales.ProdDato1
                BuscarparametroProduto()
            Case 1
                LblDato1.Text = Cl_VariablesGlobales.ProdDato2
                BuscarparametroProduto()
            Case 2
                LblDato1.Text = Cl_VariablesGlobales.ProdDato3
                BuscarparametroProduto()
            Case 3
                LblDato1.Text = Cl_VariablesGlobales.ProdDato4
                BuscarparametroProduto()
            Case 4
                LblDato1.Text = Cl_VariablesGlobales.ProdDato5
                BuscarparametroProduto()
            Case 5
                LblDato1.Text = Cl_VariablesGlobales.ProdDato6
                BuscarparametroProduto()
            Case 6
                LblDato1.Text = Cl_VariablesGlobales.ProdDato7
                BuscarparametroProduto()
            Case 7
                LblDato1.Text = Cl_VariablesGlobales.ProdDato8
                BuscarparametroProduto()
            Case 8
                LblDato1.Text = Cl_VariablesGlobales.ProdDato9
                BuscarparametroProduto()

        End Select

    End Sub

    Sub BuscarparametroProduto()
        Try
            Dato1.Text = Cl_FuncionesBD.GetProductoCampoString(CboProductos.TxtClave.Text, "StrParam" & CboDato.SelectedIndex + 1)
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub
End Class