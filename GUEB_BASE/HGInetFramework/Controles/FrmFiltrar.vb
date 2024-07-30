Public Class FrmFiltrar
    Public Sub New(ByVal Origen As BindingSource)
        Try


            ' Llamada necesaria para el Diseñador de Windows Forms.
            InitializeComponent()
            FilterControl1.SortFilterColumns = False
            ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
            FilterControl1.SourceControl = Origen
            FilterControl1.FilterString = "[" & Cl_VariablesGlobales.CampoActual & "] = ?"
            FilterControl1.FilterString = ""
        Catch ex As Exception

        End Try
    End Sub



    Private Sub FrmFiltrar_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Cl_FuncionesForms.CentrarForma(Me)
            Cl_VariablesGlobales.CadenaFiltro = ""


            'FilterControl1.Focus()
            SendKeys.Send("{LEFT}")
            SendKeys.Send("{LEFT}")
            'MessageBox.Show(FilterControl1.FilterViewInfo.NodeActionMenu.Items.Count)
            'SendKeys.Send("{DOWN}")
            'SendKeys.Send("{RIGHT}")
            'SendKeys.Send("{RIGHT}")
            'SendKeys.Send("{F2}")
            'SendKeys.Send("{F1}")
            'SendKeys.Send("{F1}")
        Catch ex As Exception

        End Try
    End Sub

    Private Sub FilterControl1_FilterChanged(ByVal sender As System.Object, ByVal e As DevExpress.XtraEditors.FilterChangedEventArgs) Handles FilterControl1.FilterChanged
        Try
            BtnBuscar.Focus()
        Catch ex As Exception

        End Try

    End Sub

    Private Sub BtnBuscar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnBuscar.Click
        Try
            Buscar()
        Catch ex As Exception

        End Try

    End Sub

    Public Sub Buscar()

        Try
            If FilterControl1.FilterString <> "" Then
                FilterControl1.ApplyFilter()
                Cl_VariablesGlobales.CadenaFiltro = FilterControl1.FilterString
            End If

            'Me.Close()
        Catch ex As Exception
            Cl_FuncionesForms.MensajeAdvertencia("No esta Permitido el Operador para el Tipo de Dato")
            'Me.Close()
        End Try


    End Sub

    Private Sub BtnLimpiarBusqueda_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnLimpiarBusqueda.Click
        FilterControl1.FilterString = ""
        Cl_VariablesGlobales.CadenaFiltro = FilterControl1.FilterString
    End Sub

    Private Sub FrmFiltrar_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        'FilterControl1.FilterString = ""
    End Sub

    Private Sub FilterControl1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles FilterControl1.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()

        End If
        'If e.KeyCode = Keys.Enter Then
        '    BtnBuscar.Focus()

        'End If
    End Sub
End Class