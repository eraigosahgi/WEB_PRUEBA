Imports FworkHgi
Imports DevExpress.Data
Imports DevExpress.XtraGrid
Imports System.Xml


Public Class FrmDocumentosConsulta
    Dim CtrlForma As New CtrlDocumentosConsulta
    Public ControlesActivar(5) As Cl_Versiones.ControlesHgi

    Public Destino As Integer
    Public SeparaDoc As Boolean


    Private Sub FrmConDocumentos_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Navegar As New HgiNavegar
        CtrlForma.Forma = Me
        Cl_FuncionesForms.CentrarForma(Me)
        Cl_FuncionesForms.RecorreControlesForma(Me, False, 1, Navegar)
        ControlesActivar(0).pcontrol = Me.CmdGrabar
        ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Editar
        ControlesActivar(1).pcontrol = Me.CmdImprimir
        ControlesActivar(1).popcion = Cl_Versiones.AccionFrm.Imprimir
        ControlesActivar(2).pcontrol = Me.CmdCambiar
        ControlesActivar(2).popcion = Cl_Versiones.AccionFrm.Imprimir
        ControlesActivar(3).pcontrol = Me.CmdEliminar
        ControlesActivar(3).popcion = Cl_Versiones.AccionFrm.Eliminar
        ControlesActivar(4).pcontrol = Me.CmdAnular
        ControlesActivar(4).popcion = Cl_Versiones.AccionFrm.Anular
        ControlesActivar(5).pcontrol = Me.CmdCargar
        ControlesActivar(5).popcion = Cl_Versiones.AccionFrm.Editar
        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 2
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "20212")
            Case Else
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "20212")

        End Select


        'Colores por defecto fondos
        PanelBotones.Appearance.Options.UseBackColor = True
        PanelBotones.Appearance.BackColor = Cl_VariablesGlobales.ColorFondo1
        PanelBotones.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2

        PanelTotales.Appearance.Options.UseBackColor = True
        PanelTotales.Appearance.BackColor = Cl_VariablesGlobales.ColorFondo1
        PanelTotales.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2


        CtrlForma.LeerDocumento()

    End Sub

    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub



    

    Private Sub DgrDetallePago_CambiaRegistros(ByVal sender As Object) Handles DgrDetallePago.CambiaRegistros
        CtrlForma.MostrarTotales()
    End Sub



    

    

    

    Public Sub Validar(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrDetallePago.ValidatingEditor
        Dim Respuesta As Boolean = True
        Dim PStrValor As String
        Dim PstrCampo As String
        Dim PintColumna As Integer
        Dim PstrCondicion As String = ""
        Dim Cuenta As String
        Dim Base As Double
        Dim Valor As Double

        Try

            Respuesta = True
            PStrValor = e.Value
            If PStrValor Is Nothing Then
                Exit Sub

            End If
            PintColumna = DgrDetallePago.GridView1.FocusedColumn.AbsoluteIndex
            PstrCampo = LCase(DgrDetallePago.GridView1.Columns(PintColumna).FieldName)
            With DgrDetallePago.GridView1
                Try
                    Cuenta = .GetRowCellValue(.FocusedRowHandle, "Cuenta")
                Catch ex As Exception
                    Cuenta = ""
                End Try

            End With


            Select Case PstrCampo
                Case "debito", "credito"
                    Valor = CDbl(PStrValor)
                    With DgrDetallePago.GridView1
                        Try
                            Base = Cl_FuncionesBD.BaseCuenta(Cuenta, Valor)
                        Catch ex As Exception
                            Base = 0
                        End Try
                        .SetRowCellValue(.FocusedRowHandle, "Base", Base)
                    End With

            End Select
            If Respuesta = False Then
                e.ErrorText = PstrCondicion
                e.Valid = False
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub DgrDetallePago_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetallePago.CambiaFila
        'CtrlForma.GuardarDetalleDoc()
        With DgrDetallePago.GridView1
            Try
                CboTercero.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Tercero")
                TblCuenta1.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Cuenta")
                Tblccosto.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "CCosto")
                TblSubCCosto.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "SubCCosto")
                TblActivo.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Activo")

            Catch ex As Exception
            End Try

        End With

    End Sub

    
    Private Sub CmdGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar.Click
        CtrlForma.LeerDocumento()
    End Sub

End Class