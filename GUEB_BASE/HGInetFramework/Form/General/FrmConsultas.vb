Option Strict On
Option Explicit On
Imports FworkHgi
Public Class FrmConsultas
    Private cmd1 As Cl_EjecutarSQL
    Dim C1 As String = "?"
    Dim C2 As String = "'"
    Dim StrTexto As String
    Public ControlesActivar(5) As Cl_Versiones.ControlesHgi

    Public Sub New()
        InitializeComponent()
    End Sub
    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        Cl_Funciones.LlenarCombo(CboConsulta, "TblConsultas", "StrIdConsulta")

        ControlesActivar(0).pcontrol = Me.CmdGrabar
        ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Nuevo

        ControlesActivar(1).pcontrol = Me.CmdConsulta1
        ControlesActivar(1).popcion = Cl_Versiones.AccionFrm.Consultar

        ControlesActivar(2).pcontrol = Me.TxtConsulta
        ControlesActivar(2).popcion = Cl_Versiones.AccionFrm.Editar

        ControlesActivar(3).pcontrol = Me.CmdEliminar
        ControlesActivar(3).popcion = Cl_Versiones.AccionFrm.Eliminar


        ControlesActivar(4).pcontrol = Me.CmdEliminar
        ControlesActivar(4).popcion = Cl_Versiones.AccionFrm.Eliminar
        ControlesActivar(5).pcontrol = Me.CmdActualizaDatos1
        ControlesActivar(5).popcion = Cl_Versiones.AccionFrm.Gestion

        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "10537")

            Case 2
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "20537")
            Case 3
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "30537")
            Case 4
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "40537")
            Case 5
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "50537")
            Case 6
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "60537")
            Case Else
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "10537")

        End Select
        CmdActualizaDatos1.Visible = False

    End Sub

    Private Sub CboConsulta_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboConsulta.SelectedIndexChanged
        CargaConsulta()
    End Sub
    Private Sub CargaConsulta()
        StrTexto = Cl_FuncionesBD.GetConsultaCampoString(CboConsulta.Text, "Strsql")
        TxtConsulta.Text = Cl_FuncionesTexto.ReemplazaCaracter(StrTexto, C1, C2)
    End Sub

    Private Sub CboConsulta_TeclaEnter(ByVal Sender As Object) Handles CboConsulta.TeclaEnter
        CargaConsulta()

    End Sub

    Private Sub CmdConsulta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdConsulta1.Click
        LeerDetalle(True)
    End Sub
    Public Sub LeerDetalle(ByVal BolFoco As Boolean)
        Try
            Dim StrSql As String
            Dim TipoConsulta As String
            With DgrDetalle
                .MDefecto()
                StrSql = TxtConsulta.Text

                TipoConsulta = UCase(Microsoft.VisualBasic.Left(StrSql, 6))
                Select Case TipoConsulta
                    'Case "SELECT", "UPDATE"
                    Case "SELECT"
                        TxtConsulta.Text = StrSql
                        cmd1 = New Cl_EjecutarSQL()
                        Cl_Funciones.IniciarBarrarProgreso("Ejecutando Proceso", True, False)
                        Try
                            .DataSource = cmd1.SelectSqlDataSet(StrSql, "TB1", False).Tables(0)
                            .GridView1.BestFitColumns()
                            '' DgrDetalle.AltoAnchoGrid(1050, 1050, 10)
                            Cl_Funciones.PararBarraProgreso()
                            If BolFoco = True Then
                                .GridView1.MoveLast()
                                .Focus()
                            End If
                        Catch ex As Exception

                        End Try
                    Case Else
                        Cl_FuncionesForms.MensajeAdvertencia("Tipo de consulta no Permitido")
                End Select


            End With

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub
    Public Sub FormatoGrid()
        With DgrDetalle.GridView1
        End With
    End Sub


    Private Sub CmdActualizaGrid_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdActualizaDatos1.Click
        cmd1.GrabarGrid()
        'Exportar1()

    End Sub
    Private Sub Exportar()
        Dim opc As New DevExpress.XtraPrinting.XlsExportOptions
        opc.SheetName = "Datos"
        opc.ShowGridLines = False


        Try
            '        DgrDetalle.GridView1.ExportToXls("C:\Dat.xls", opc)


            Dim dialogo As New SaveFileDialog()
            dialogo.Filter = "Archivos Excel(*.xls)|*.xls"
            dialogo.ShowDialog()
            If dialogo.FileName <> "" Then
                DgrDetalle.GridView1.ExportToXls(dialogo.FileName, opc)
                If Cl_FuncionesForms.MensajeInterrogacion("Los datos se exportarón satisfactoriamente a:" & dialogo.FileName & " desea abrirlo?", False) = DialogResult.Yes Then
                    Cl_FuncionesArchivos.AbrirArchivo(dialogo.FileName)
                End If
            End If
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Sub


    Private Sub CmdGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar.Click
        GrabaConsulta()
    End Sub
    Private Sub GrabaConsulta()

        Dim Strsql As String
        Try
            If Cl_FuncionesBD.GetConsultaCampoString(CboConsulta.Text, "IntTipo") = "1" Then
                Cl_FuncionesForms.MensajeAdvertencia("Consulta no Actualizable")
                Exit Sub

            End If

            StrTexto = Cl_FuncionesTexto.ReemplazaCaracter(TxtConsulta.Text, C2, C1)
            Strsql = "Insert into TblConsultas(StrIdConsulta,IntTipo,Strsql)" & vbCrLf
            Strsql += "Select '" & CboConsulta.Text & "'" & vbCrLf
            Strsql += ",0" & vbCrLf
            Strsql += ",'" & StrTexto & "'" & vbCrLf

            Cl_Funciones.EjecutaInstruccion(Strsql, 0)

            Strsql = "update TblConsultas" & vbCrLf
            Strsql += "Set StrSql = '" & StrTexto & "'" & vbCrLf
            Strsql += "Where StrIdConsulta ='" & CboConsulta.Text & "'" & vbCrLf
            Strsql += "And IntTipo =0" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub
    Private Sub EliminaConsulta()

        Dim Strsql As String
        Try
            If Cl_FuncionesBD.GetConsultaCampoString(CboConsulta.Text, "IntTipo") = "1" Then
                Cl_FuncionesForms.MensajeAdvertencia("Consulta no Eliminable")
                Exit Sub

            End If
            If Cl_FuncionesForms.MensajeInterrogacion("Seguro de Eliminar la consulta?", False) = DialogResult.Yes Then

                Strsql = "Delete FRom TblConsultas" & vbCrLf
                Strsql += "Where StrIdConsulta ='" & CboConsulta.Text & "'" & vbCrLf
                'Strsql += "And IntTipo <>1" & vbCrLf
                If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then
                    Try
                        CboConsulta.Properties.Items.Remove(CboConsulta.SelectedItem)
                        CboConsulta.SelectedIndex = 0
                    Catch ex As Exception

                    End Try

                End If

            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try




    End Sub

    Private Sub CmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEliminar.Click
        EliminaConsulta()
    End Sub

    Private Sub PanelPPal_Paint(sender As Object, e As PaintEventArgs) Handles PanelPPal.Paint

    End Sub
    ''' <summary>
    ''' exporta la consulta a excel
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub BtnExportar_Click(sender As Object, e As EventArgs) Handles BtnExportar.Click
        Exportar()
    End Sub
End Class