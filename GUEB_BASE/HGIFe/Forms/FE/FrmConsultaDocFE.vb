Imports FworkHgi
Public Class FrmConsultaDocFE
    Public Tipo As String
    Public PDatFechaI As Date
    Public PDatFechaF As Date
    Public ProcesadoERP As Integer

    Public Sub New(ByRef Tipo As String, ByRef PDatFechaI As Date, ByRef PDatFechaF As Date, ByRef ProcesadoERP As Integer, ByVal PLblRutaFE As String)
        InitializeComponent()
        Try
            With CboTipoDoc
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.SortColumnIndex = 0
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoDocumentoElectronico")
                .Inicializa1()
            End With


            With CboEstadoDoc
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.SortColumnIndex = 2
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("EstadosProcesoPagosE")
                .Inicializa1()
            End With
            DatFechaI.EditValue = Cl_VariablesGlobales.FechaInicial
            DatFechaF.EditValue = Cl_VariablesGlobales.FechaFinal

            CboTipoDoc.EditValue = Tipo
            CboEstadoDoc.ItemIndex = ProcesadoERP
            LblRutaFE.Text = PLblRutaFE
        Catch ex As Exception

        End Try

    End Sub

    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCancelar.Click
        Tipo = ""
        PDatFechaI = Nothing
        PDatFechaF = Nothing
        ProcesadoERP = 0
        Me.Close()
    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click


        Try
            Tipo = CboTipoDoc.EditValue
            PDatFechaI = DatFechaI.EditValue
            PDatFechaF = DatFechaF.EditValue
            ProcesadoERP = CboEstadoDoc.ItemIndex

            Me.DialogResult = System.Windows.Forms.DialogResult.OK
            Me.Close()

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub



End Class