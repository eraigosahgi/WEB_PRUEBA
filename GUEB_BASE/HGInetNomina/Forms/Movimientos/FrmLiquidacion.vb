Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs

Public Class FrmLiquidacion
    Inherits DevExpress.XtraEditors.XtraForm
    Private CtrlForma As Ctrl_FrmLiquidacion
    Public PTipo As Byte = 1
    Public FuncionesBd As New Cl_FuncionesBD(Me)

    Public Sub New(ByVal Tipo As Byte)
        PTipo = Tipo
        InitializeComponent()
        CtrlForma = New Ctrl_FrmLiquidacion(Me)
    End Sub
    


    Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Select Case PTipo
            Case 1
                TblPpal.Tabla = "TblEmpleados"
                TblPpal.titulo = "Empleado"

            Case 2
                TblPpal.Tabla = "TblConceptosNom"
                TblPpal.titulo = "Concepto"

            Case 3
                TblPpal.Visible = False



            Case Else


        End Select
        PanelTitulo.Width = 930
        Cl_FuncionesForms.CentrarForma(Me)
        'Me.LblTitulo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        'Me.LblTitulo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None

        


        CtrlForma.LeerDetalle1(False)

        TblPpal.Focus()



    End Sub
    Private Sub OptGeneral_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        CtrlForma.LeerDetalle1(True)
    End Sub

    Private Sub OptPeriodo_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Try
            CtrlForma.LeerDetalle1(True)



        Catch

        End Try
    End Sub

    Private Sub XmEmpleado_TeclaEnter1(ByVal Sender As Object) Handles TblPpal.TeclaEnter
        Try
            CtrlForma.LeerDetalle1(False)
        Catch
        End Try
    End Sub

    Private Sub DgrLiquidacion1_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrLiquidacion1.CambiaFila
        Try
            With DgrLiquidacion1.GridView1
                TblConcepto.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Concepto")
                
            End With
        Catch ex As Exception
            'Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    


    


    Private Sub HgiGrid1_ValidatingEditor(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrLiquidacion1.ValidatingEditor
        Dim Respuesta As Boolean = True
        Dim PStrValor As String
        Dim PstrCampo As String
        Dim PintColumna As Integer
        Dim PstrCondicion As String = ""

        Try

            Respuesta = True
            PStrValor = e.Value.ToString
            PintColumna = DgrLiquidacion1.GridView1.FocusedColumn.AbsoluteIndex
            PstrCampo = DgrLiquidacion1.GridView1.Columns(PintColumna).FieldName
            Select Case PstrCampo
                Case "Empleado"
                    Try
                        With DgrLiquidacion1.GridView1
                            .SetRowCellValue(.FocusedRowHandle, "Sucursal", Cl_FuncionesBD.GetEmpleadoCampoString(PStrValor, "StrSucursal"))
                            .SetRowCellValue(.FocusedRowHandle, "CCosto", Cl_FuncionesBD.GetEmpleadoCampoString(PStrValor, "StrCCosto"))
                            .SetRowCellValue(.FocusedRowHandle, "SubCCosto", Cl_FuncionesBD.GetEmpleadoCampoString(PStrValor, "StrSubCCosto"))
                            .SetRowCellValue(.FocusedRowHandle, "Contrato", Cl_FuncionesBD.GetEmpleadoCampoInteger(PStrValor, "IntContratoActual"))



                        End With
                    Catch ex As Exception
                        Cl_Funciones.DesplegarError(ex)
                    End Try

                    'If Val(PStrValor) > 120 Then
                    '    Respuesta = False
                    '    PstrCondicion = " No debe ser mayor a 120"
                    'End If
            End Select
            If Respuesta = False Then
                e.ErrorText = " El campo " & DgrLiquidacion1.GridView1.Columns(PintColumna).Caption & " " & PstrCondicion
                e.Valid = False
            End If
        Catch ex As Exception
        End Try
    End Sub



    Private Sub DgrLiquidacion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DgrLiquidacion1.Click

    End Sub

    Private Sub DgrLiquidacion_Guardar(ByVal sender As Object) Handles DgrLiquidacion1.Guardar
        CtrlForma.GuardarLiq()
    End Sub

    Private Sub DgrNetos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DgrNetos.Click

    End Sub

    Private Sub DgrNetos_Guardar(ByVal sender As Object) Handles DgrNetos.Guardar
        CtrlForma.GuardarNet()
    End Sub
End Class