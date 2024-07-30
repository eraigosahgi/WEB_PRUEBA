Option Strict On
Option Explicit On

Public Class FrmGrillaAct
    Dim Cmd As Cl_EjecutarSQL
    Dim lector As BindingSource
    'Dim StrSql As String
    Dim Titulo As String
    Dim Strsql As String
    Dim Default1 As String


    Private Sub FrmCombo_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If Cl_VariablesGlobales.BolMaximizaConsulta Then

            Me.WindowState = FormWindowState.Maximized
        Else
            Me.WindowState = FormWindowState.Normal
            Me.Height = 587
            Me.Width = 670

        End If
        Cl_FuncionesForms.CentrarForma(Me)

        Try
            Me.Text = Titulo
            LeerDetalle(True)

            

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub
    


    



    



    'Public Sub New(ByVal PTitulo As String, PStrSql As String, Optional PDefault1 As Date = CDate(Nothing))
    Public Sub New(ByVal PTitulo As String, PStrSql As String, Optional PDefault1 As String = Nothing)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()
        Titulo = PTitulo
        Strsql = PStrSql
        Default1 = PDefault1

    End Sub


    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Cmd = New Cl_EjecutarSQL()
            lector = New BindingSource


            DgrDetalle.DataSource = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
            If Len(Default1) > 0 Then
                Cmd.ds.Tables("TB1").Columns(0).DefaultValue = Default1

            End If
            DgrDetalle.Formatogrid(False)
            DgrDetalle.AltoAnchoGrid(650, 650, 15)
            If Len(Default1) > 0 Then
                DgrDetalle.GridView1.Columns(0).Visible = False

            End If

            DgrDetalle.GridView1.BestFitColumns()
            If Foco = True Then
                DgrDetalle.Focus()
            End If



        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

    Private Sub DgrDetalle_Guardar(sender As Object) Handles DgrDetalle.Guardar
        Cmd.GrabarGrid()
    End Sub
End Class

