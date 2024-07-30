Imports FworkHgi
Imports HgiLibrerias

Public Class FrmDesconectarUsr

    Dim StrClave As String
    Dim cmd As New Cl_EjecutarSQL
    Dim sql As String = ""
    Dim UsuarioDesconecta As String
    Dim Origen As Integer

    Public Sub New(ByVal PUsuarioDes As String, ByVal POrigen As Integer)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        UsuarioDesconecta = PUsuarioDes
        Origen = POrigen

        If Origen = 1 Then
            LblTituloMsj.Text = "Ha sobrepasado el número de accesos licenciados para esta estación."
            LblTituloMsj.Height = 36
            LblTituloMsj.Location = New Point(51, 14)
        Else
            LblTituloMsj.Text = "Desconectar Usuarios"
            LblTituloMsj.Height = 17
            LblTituloMsj.Location = New Point(51, 23)
        End If
    End Sub
    Private Sub FrmDesconectarUsr_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDatos()

        If DgrUsuariosConectados.GridView1.RowCount = 0 Then
            BtnResetearAccesos.Visible = True
            BtnDesconectar.Enabled = False
        End If

        Cl_FuncionesForms.CentrarForma(Me)
    End Sub

    Public Sub DesconectarUsuario()
        Try
            Dim DtSeleccionados As DataTable
            Dim row As DataRow
            Dim UsuarioSeleccionado As String
            Dim PinEstacion As String = ""
            Dim TotalDesconectados As Integer
            Dim mensaje As String

            Try
                DtSeleccionados = cmd.ds.Tables("TB1").Select("Seleccion = 1 ").CopyToDataTable
            Catch ex As Exception
                If ex.ToString.Contains("El origen no contiene DataRows.") Then
                    Cl_FuncionesForms.MensajeCritico("No se desconectó ningun usuario")
                Else
                    Cl_Funciones.DesplegarError(ex)
                End If
                Exit Sub
            End Try

            TotalDesconectados = DtSeleccionados.Rows.Count

            For Each row In dtSeleccionados.Rows
                UsuarioSeleccionado = row("strIdUsuario")
                If row("PinEstacion") IsNot DBNull.Value Then
                    PinEstacion = row("PinEstacion")
                Else
                    PinEstacion = Nothing
                End If

                If PinEstacion <> Nothing Then
                    Cl_Versiones.ResetearEstaciones(False, PinEstacion, UsuarioSeleccionado)
                Else
                    Cl_FuncionesBD.DesconectarAplicativo(0, row("strIdUsuario"), Cl_VariablesGlobales.NombreEstacion)
                End If
            Next row

            If TotalDesconectados = 1 Then
                mensaje = "Se desconectó " & TotalDesconectados & " usuario de manera correcta." & vbCrLf & vbCrLf
                If Origen = 1 Then
                    mensaje += "Por favor haga clic nuevamente en ingresar."
                End If
                Cl_FuncionesForms.MensajeSatisfactorio(mensaje)
            Else
                mensaje = "Se desconectaron " & TotalDesconectados & " usuarios de manera correcta." & vbCrLf & vbCrLf
                If Origen = 1 Then
                    mensaje += "Por favor haga clic nuevamente en ingresar."
                End If
                Cl_FuncionesForms.MensajeSatisfactorio(mensaje)
            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub

    Public Sub CargarDatos()
        DgrUsuariosConectados.DataSource = cmd.SelectSqlDataSet(Cl_Versiones.SqlUsuariosConectados(False, True), "TB1").Tables(0)

        Dim CampoEstacion As String = ""
        Dim CampoFecha As String = ""

        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1
                CampoEstacion = "StrEstacionAd"
                CampoFecha = "DatUaAd"
            Case 2
                CampoEstacion = "StrEstacionCo"
                CampoFecha = "DatUaCo"
            Case 3
                CampoEstacion = "StrEstacionNo"
                CampoFecha = "DatUaNo"
            Case 4
                CampoEstacion = "StrEstacionPo"
                CampoFecha = "DatUaPo"
        End Select

        With DgrUsuariosConectados.GridView1
            .Columns(CampoEstacion).OptionsColumn.AllowEdit = False
            .Columns("strIdUsuario").OptionsColumn.AllowEdit = False
            .Columns(CampoFecha).OptionsColumn.AllowEdit = False

            .Columns(CampoEstacion).Caption = "Estación"
            .Columns("strIdUsuario").Caption = "Usuario"

            .Columns(CampoEstacion).Width = 130
            .Columns(CampoFecha).Width = 130
            .Columns("strIdUsuario").Width = 95
            .Columns("Seleccion").Width = 55
            .Columns("PinEstacion").Visible = False

            .Columns(CampoFecha).Caption = "Fecha Ingreso"
            .Columns(CampoFecha).DisplayFormat.FormatString = "dd/MM/yyyy HH:mm:ss"
            '.Columns(CampoFecha).SortOrder = DevExpress.Data.ColumnSortOrder.Ascending
            .OptionsSelection.MultiSelect = False
            .OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None
        End With
    End Sub

    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCancelar.Click
        Me.Close()
    End Sub
    Private Sub BtnDesconectar_Click(sender As Object, e As EventArgs) Handles BtnDesconectar.Click
        DesconectarUsuario()
        Me.Close()
    End Sub

    Private Sub ChkSeleccionar_CheckedChanged(sender As Object, e As EventArgs) Handles ChkSeleccionar.CheckedChanged
        Dim i As Integer = 0
        If ChkSeleccionar.Checked = True Then
            ChkSeleccionar.Text = "Desmarcar Todos"
            For i = 0 To cmd.ds.Tables("TB1").Rows.Count - 1
                cmd.ds.Tables("TB1").Rows(i)("Seleccion") = True
            Next
        Else
            ChkSeleccionar.Text = "Marcar Todos"
            For i = 0 To cmd.ds.Tables("TB1").Rows.Count - 1
                cmd.ds.Tables("TB1").Rows(i)("Seleccion") = False
            Next
        End If
    End Sub

    Private Sub BtnResetearAccesos_Click(sender As Object, e As EventArgs) Handles BtnResetearAccesos.Click
        If Cl_FuncionesForms.MensajeInterrogacion("Desea resetear todos los accesos para esta estación?", False) = vbYes Then
            Cl_Versiones.ResetearEstaciones(True, "", "", Cl_FuncionesBD.usuariosConectados(Cl_VariablesGlobales.IdAplicativo))
            Cl_FuncionesForms.MensajeInforma("Se resetearon todos los accesos para esta estación" & vbCrLf & vbCrLf & "Porfavor haga clic de nuevo en ingresar.")
            Me.Close()
        End If
    End Sub
End Class