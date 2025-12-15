Imports FworkHgi
Imports HgiLibrerias

Public Class FrmBuscarActualizacion

    Public LECTOR As BindingSource
    Dim cmd As New Cl_EjecutarSQL
    Dim StrSql As String = ""

    Public Sub New()

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()
    End Sub
    Private Sub FrmBuscarActualizacion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        EnlazarDatos()
        Cl_FuncionesForms.CentrarForma(Me)
    End Sub
    Public Sub EnlazarDatos()
        StrSql = "Select IntModoActuaAuto as ActualizaAuto" & vbCrLf
        StrSql += "FROM TblEmpresas" & vbCrLf
        cmd = New Cl_EjecutarSQL(1)
        LECTOR = New BindingSource
        LECTOR.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
        LECTOR.MoveFirst()

        ChkActualizacionAuto.DataBindings.Add(New Binding("Checked", LECTOR, "ActualizaAuto", True))
        'HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "FechaC", True))
    End Sub

    Private Sub BtnBuscarAct_Click(sender As Object, e As EventArgs) Handles BtnBuscarAct.Click
        BuscarActualizacion()
    End Sub

    Private Sub BuscarActualizacion()
        Dim mensaje As String = ""
        Dim existeActualizacion As Boolean
        'Se debe implementar logica para validar si hay actualizacion disponible  
        '
        If existeActualizacion = 0 Then
            mensaje = "Se encontró una nueva actualización disponible, haga clic en el botón descargar para descargarla"
            BtnBuscarAct.Enabled = False
            BtnDescargarAct.Enabled = True
        Else
            mensaje = "No se encontró actualizacion disponible"
        End If
        LblMensaje.Text = mensaje

    End Sub
    Private Sub BtnDescargarAct_Click(sender As Object, e As EventArgs) Handles BtnDescargarAct.Click
        Dim rutaDescarga
        rutaDescarga = MostarDialogoRuta("ArchivoDeActualizacion", "Todos los archivos (*.*)|*.*")
    End Sub

    Private Function MostarDialogoRuta(ByVal title As String, ByVal filter As String) As String
        Dim dlg As SaveFileDialog = New SaveFileDialog()
        Dim name As String = title
        Dim n As Integer = name.LastIndexOf(".") + 1
        If n > 0 Then
            name = name.Substring(n, name.Length - n)
        End If
        dlg.InitialDirectory = Cl_VariablesGlobales.RutaTempo
        dlg.Title = "Exportar " & title
        dlg.FileName = name
        dlg.Filter = filter

        If dlg.ShowDialog = System.Windows.Forms.DialogResult.OK Then
            Return dlg.FileName
        End If
        Return ""
    End Function

    Private Sub guardarDatos()
        StrSql = "UPDATE TblEmpresas" & vbCrLf
        StrSql += "SET IntModoActuaAuto = " & If(ChkActualizacionAuto.Checked, 1, 0) & vbCrLf
        StrSql += "WHERE IntIdEmpresa = " & Cl_VariablesGlobales.EmpresaActual

        Cl_Funciones.EjecutaInstruccion(StrSql, 1)
    End Sub

    Private Sub FrmBuscarActualizacion_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        guardarDatos()
    End Sub
End Class