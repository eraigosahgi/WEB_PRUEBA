Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs

Public Class FrmAperturaLocales
    Inherits DevExpress.XtraEditors.XtraForm
    Private CtrlForma As Ctrl_APerturaLocales
    Public Sub New()
        Me.Text = "Apertura Locales"
        InitializeComponent()
        CtrlForma = New Ctrl_APerturaLocales(Me)
    End Sub
    Private Sub CmdGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        CtrlForma.guardar()
    End Sub


    Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        PanelTitulo.Width = 600
        Cl_FuncionesForms.CentrarForma(Me)


        Me.LblTitulo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LblTitulo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None


        CtrlForma.LeerDetalle(False)

        Local.Focus()


        'GridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom
        '.OptionsBehavior.Editable = False
    End Sub


    Private Sub Local_TeclaEnter(ByVal Sender As Object) Handles Local.TeclaEnter
        CtrlForma.LeerDetalle(True)

    End Sub
    Private Sub HgiGrid1_TeclaFuncion(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = Keys.Delete Then
            CtrlForma.guardar()
        End If
    End Sub



    Private Sub DgrDetalle_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrDetalle.CambiaColumna
        CtrlForma.DatosFijosGrid()
        CtrlForma.CambiaFila()

    End Sub

    Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
        CtrlForma.CambiaFila()

        'CtrlForma.guardar()
    End Sub


    Private Sub DgrDetalle_ValidatingEditor(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrDetalle.ValidatingEditor
        Dim Respuesta As Boolean = True
        Dim PStrValor As String
        Dim PstrCampo As String
        Dim PintColumna As Integer
        Dim PstrCondicion As String = ""

        Try

            Respuesta = True
            PStrValor = e.Value.ToString
            PintColumna = DgrDetalle.GridView1.FocusedColumn.AbsoluteIndex
            PstrCampo = DgrDetalle.GridView1.Columns(PintColumna).FieldName
            Select Case PstrCampo
                Case "Fecha"
                    Respuesta = Cl_FuncionesBD.ValidaFechaPeriodo(Me, CDate(PStrValor), True)

                    
            End Select
            If Respuesta = False Then
                e.ErrorText = " El campo " & DgrDetalle.GridView1.Columns(PintColumna).Caption & " " & PstrCondicion
                e.Valid = False
            End If
        Catch ex As Exception
        End Try
    End Sub

    




    

    Private Sub CmdGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar.Click
        CtrlForma.guardar()
    End Sub

    Private Sub PanelPPal_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles PanelPPal.Paint

    End Sub
End Class