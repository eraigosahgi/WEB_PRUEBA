Imports FworkHgi
Imports DevExpress.Data
Imports DevExpress.XtraGrid
Imports System.Xml
Imports HGInetFormularios

Public Class FrmConDocumentos
    Dim CtrlForma As New CtrlConDocumentos
    Public ControlesActivar(6) As Cl_Versiones.ControlesHgi

    Public Destino As Integer
    Public SeparaDoc As Boolean
    Public CapTercero2 As Byte
    Public IntControlConsecutivo As Byte
    Public LectorDoc As BindingSource
    Public CmdDoc As Cl_EjecutarSQL



    Private Sub FrmConDocumentos_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Navegar As New HgiNavegar
        CtrlForma.Forma = Me

        CtrlForma.ValoresDefecto()
        CapTercero2 = Cl_FuncionesBD.GetEmpresaCampoByte("IntTercero2")
        Cl_FuncionesForms.CentrarForma(Me)
        DatFecha1.EditValue = Date.Now.Date
        Cl_FuncionesForms.RecorreControlesForma(Me, False, 1, Navegar)
        ControlesActivar(0).pcontrol = Me.CmdGrabar
        ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Editar
        ControlesActivar(1).pcontrol = Me.CmdImprimir
        ControlesActivar(1).popcion = Cl_Versiones.AccionFrm.Imprimir
        ControlesActivar(2).pcontrol = Me.CmdImprimirLote
        ControlesActivar(2).popcion = Cl_Versiones.AccionFrm.Imprimir
        ControlesActivar(3).pcontrol = Me.CmdCambiar
        ControlesActivar(3).popcion = Cl_Versiones.AccionFrm.Imprimir
        ControlesActivar(4).pcontrol = Me.CmdEliminar
        ControlesActivar(4).popcion = Cl_Versiones.AccionFrm.Eliminar
        ControlesActivar(5).pcontrol = Me.CmdAnular
        ControlesActivar(5).popcion = Cl_Versiones.AccionFrm.Anular
        ControlesActivar(6).pcontrol = Me.CmdCargar
        ControlesActivar(6).popcion = Cl_Versiones.AccionFrm.Editar
        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 2
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "20211")
            Case Else
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "20211")

        End Select


        'Colores por defecto fondos
        PanelDocumento.Appearance.Options.UseBackColor = True
        PanelDocumento.Appearance.BackColor = Cl_VariablesGlobales.ColorFondo1
        PanelDocumento.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2

        PanelBotones.Appearance.Options.UseBackColor = True
        PanelBotones.Appearance.BackColor = Cl_VariablesGlobales.ColorFondo1
        PanelBotones.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2

        PanelTotales.Appearance.Options.UseBackColor = True
        PanelTotales.Appearance.BackColor = Cl_VariablesGlobales.ColorFondo1
        PanelTotales.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2
        TblCuenta.Tabla = Cl_VariablesGlobales.PlanContable

        DgrDetalle.ListaValidacion = ({"Sucursal", "CCosto", "SubCCosto", "Tercero", "Tercero2"})



    End Sub

    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Private Sub Comprobante_RecibeFoco(ByVal sender As Object, ByVal e As System.EventArgs) Handles Comprobante.RecibeFoco
        Documento.Enabled = False
    End Sub

    Private Sub Comprobante_TeclaEnter(ByVal Sender As Object) Handles Comprobante.TeclaEnter
        Try
            Documento.Text = Cl_FuncionesBD.GetDocumentoConConsecutivo(Comprobante.TxtClave.Text) + 1
            LbLTituloTransaccion.Text = Comprobante.CboDatos.Text
            CtrlForma.EstablecerFormato()
            DgrDetalle.GridView1.OptionsView.NewItemRowPosition = Views.Grid.NewItemRowPosition.Bottom
            IntControlConsecutivo = Cl_FuncionesContables.GetManejaConsecutivo(Comprobante.TxtClave.Text)
            'DatFecha.EditValue = Date.Now
            Documento.Enabled = True
            Documento.Focus()
            Documento.SelectAll()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub Documento_TeclaEnter(ByVal Sender As Object) Handles Documento.TeclaEnter
        Try
            CtrlForma.LeerDocumento(Comprobante.TxtClave.Text, Documento.Text, True)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub CambiaColumna(ByVal Ptransaccion As String, ByVal Pdocumento As Long, ByVal Columna As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs)
        Try
            Dim VCampo As String = ""
            Dim VCuenta As String = ""
            Dim VCuentaAux As String = ""
            Dim VCuentaW As String = ""

            With DgrDetalle.GridView1
                Try
                    VCampo = Columna.PrevFocusedColumn.FieldName
                Catch ex As Exception

                End Try
                Try
                    VCuenta = .GetRowCellValue(.FocusedRowHandle, "Cuenta")
                Catch ex As Exception

                End Try


                Try
                    VCuentaAux = .GetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux)
                Catch ex As Exception

                End Try
                Select Case VCampo
                    Case "Cuenta"
                        VCuentaW = .GetRowCellValue(.FocusedRowHandle, "Cuenta")

                    Case Cl_VariablesGlobales.TitCuentaAux
                        VCuentaW = .GetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux)

                End Select
                Try

                    If Len(VCuenta) > 0 Then
                        '.Columns("Tercero").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableCampoByte(VCuenta, "IntTercero")

                        .Columns("Tercero").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntTercero")
                        .Columns("Tercero2").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntTercero2")
                        .Columns("Sucursal").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntSucursal")
                        .Columns("CCosto").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntCCosto")
                        .Columns("SubCCosto").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntSubCCosto")
                        .Columns("Activo").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntActivoFijo")
                        .Columns("Referencia").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntReferencia")
                        .Columns("Base").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntBase")
                        .Columns("Base2").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntBase2")

                    End If
                    'CtrlForma.MostrarTotales1()

                Catch ex As Exception
                End Try
                CboTercero.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Tercero")
                TblCuenta.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Cuenta")

            End With

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub XCambiaColumna(ByVal Ptransaccion As String, ByVal Pdocumento As Long, ByVal Columna As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs)
        Try
            Dim VCampo As String = ""
            Dim VCuenta As String = ""
            Dim VCuentaAux As String = ""
            Dim VCuentaW As String = ""
            Dim Mensaje As String = ""

            With DgrDetalle.GridView1
                Try
                    VCampo = Columna.PrevFocusedColumn.FieldName
                Catch ex As Exception

                End Try
                Try
                    VCuenta = .GetRowCellValue(.FocusedRowHandle, "Cuenta")
                Catch ex As Exception

                End Try


                Try
                    VCuentaAux = .GetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux)
                Catch ex As Exception

                End Try
                Select Case VCampo
                    Case "Cuenta"
                        VCuentaW = .GetRowCellValue(.FocusedRowHandle, "Cuenta")
                        If Len(VCuentaW) > 0 Then
                            If Cl_FuncionesBD.ValidaCuentaNivel(VCuentaW, False, Mensaje, False, False) = False Then
                                .FocusedColumn = .Columns("Cuenta")
                                .SetColumnError(.Columns("Cuenta"), Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical)

                            Else
                                .SetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux, "0")

                                'Modos: 0:PCGA  -  1: NIIF  -  2: Mixto
                                If Cl_VariablesGlobales.ModoGral = 2 Then
                                    .SetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux, Cl_FuncionesBD.GetPlanContableCampoString(VCuentaW, "StrCuentaEQ", Cl_VariablesGlobales.ModoActual))
                                End If
                            End If
                        Else
                            '.FocusedColumn = .Columns("Cuenta")
                            'DgrDetallePago.Focus()

                        End If


                    Case Cl_VariablesGlobales.TitCuentaAux
                        VCuentaW = .GetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux)
                        If Len(VCuentaW) > 0 Then
                            If Cl_FuncionesBD.ValidaCuentaNivel(VCuentaW, False, Mensaje, True, False) = False Then
                                .FocusedColumn = .Columns(Cl_VariablesGlobales.TitCuentaAux)
                                .SetColumnError(.Columns(Cl_VariablesGlobales.TitCuentaAux), Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical)

                            End If

                        End If
                End Select

                Try

                    If Len(VCuenta) > 0 Then
                        '.Columns("Tercero").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableCampoByte(VCuenta, "IntTercero")

                        .Columns("Tercero").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntTercero")
                        .Columns("Tercero2").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntTercero2")
                        .Columns("Sucursal").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntSucursal")
                        .Columns("CCosto").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntCCosto")
                        .Columns("SubCCosto").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntSubCCosto")
                        .Columns("Activo").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntActivoFijo")
                        .Columns("Referencia").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntReferencia")
                        .Columns("Base").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntBase")
                        .Columns("Base2").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntBase2")

                    End If
                    'CtrlForma.MostrarTotales1()

                Catch ex As Exception
                End Try
                CboTercero.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Tercero")
                TblCuenta.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Cuenta")

            End With

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub



    Private Sub DgrDetallePago_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrDetalle.CambiaColumna
        If Comprobante.TxtClave.Text <> "" And Documento.Text <> "" Then
            CambiaColumna(Comprobante.TxtClave.Text, Documento.Text, e)
        End If

    End Sub

    Private Sub Documento_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Documento.KeyDown
        If e.KeyCode = Keys.Up Or e.KeyCode = Keys.Down Then
            Try
                Dim Doc As Double
                Doc = CType(Documento.Text, Long)
                If e.KeyCode = Keys.Down Then
                    Doc = Doc - 1
                End If
                If e.KeyCode = Keys.Up Then
                    Doc = Doc + 1
                End If
                Documento.Text = CType(Doc, String)
                CtrlForma.LeerDocumento(Comprobante.TxtClave.Text, Documento.Text, False)
            Catch ex As Exception

            End Try
        End If
        If e.KeyCode = Keys.F8 Then
            Cargar()
        End If
    End Sub

    Private Sub DgrDetallePago_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DgrDetalle.KeyDown, DgrDetalle.EditorKeyDown
        Try


            If e.KeyCode = Keys.F2 Then
                CtrlForma.Grabar()
            End If
            If e.KeyCode = Keys.F3 Then
                Documento.Text = Cl_FuncionesBD.GetDocumentoConConsecutivo(Comprobante.TxtClave.Text) + 1
                Documento.Focus()
            End If
            If e.KeyCode = Keys.F8 Then
                'If e.KeyCode = Keys.ControlKey Then
                With DgrDetalle.GridView1
                    If CDbl(TxtDiferencia.EditValue) > 0 Then
                        .SetRowCellValue(.FocusedRowHandle, "Debito", Math.Abs(CDbl((TxtDiferencia.EditValue))))
                    Else
                        .SetRowCellValue(.FocusedRowHandle, "Credito", Math.Abs(CDbl((TxtDiferencia.EditValue))))

                    End If

                End With
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Public Sub Validar(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrDetalle.ValidatingEditor
        Dim Respuesta As Boolean = True
        Dim PStrValor As String
        Dim PstrCampo As String
        Dim PintColumna As Integer
        Dim Mensaje As String = ""
        Dim Cuenta As String
        Dim Base1 As Double
        Dim Valor1 As Double
        Dim Debito As Double
        Dim Credito As Double

        Try

            Respuesta = True
            PStrValor = e.Value
            If PStrValor Is Nothing Then
                Exit Sub

            End If
            PintColumna = DgrDetalle.GridView1.FocusedColumn.AbsoluteIndex
            PstrCampo = LCase(DgrDetalle.GridView1.Columns(PintColumna).FieldName)
            With DgrDetalle.GridView1
                Try
                    Cuenta = .GetRowCellValue(.FocusedRowHandle, "Cuenta")
                Catch ex As Exception
                    Cuenta = ""
                End Try

            End With


            Select Case PstrCampo
                Case "cuenta"
                    If Cl_FuncionesBD.ValidaCuentaNivel(PStrValor, False, Mensaje, False, False) = False Then
                        Respuesta = False

                    Else
                        Respuesta = True
                        With DgrDetalle.GridView1
                            '.SetRowCellValue(.FocusedRowHandle, PstrCampo, 0)
                            .SetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux, "0")
                            If Cl_VariablesGlobales.ModoGral = 2 Then
                                .SetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux, Cl_FuncionesBD.GetPlanContableCampoString(PStrValor, "StrCuentaEQ", Cl_VariablesGlobales.ModoActual))
                            End If

                        End With


                    End If
                Case Cl_VariablesGlobales.TitCuentaAux
                    If Cl_FuncionesBD.ValidaCuentaNivel(PStrValor, False, Mensaje, True, False) = False Then
                        Respuesta = False

                    Else
                        Respuesta = True

                    End If

                Case "referencia"
                    'se valida si la cuenta maneja saldo por doc ref
                    If Cl_FuncionesBD.GetPlanContableCampoByte(Cuenta, "IntSaldoRef", Cl_VariablesGlobales.ModoActual) = 1 Then
                        With DgrDetalle.GridView1
                            'se captura el valor dela cuenta para el tercero y el documento
                            Valor1 = Cl_FuncionesBD.GetSaldoCuentaPeriodo(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, Cuenta, .GetRowCellValue(.FocusedRowHandle, "Tercero"), "0", "0", "0", "0", PStrValor, 0, False, Cl_VariablesGlobales.ModoActual)

                            'si el valor es positivo es debito  el saldo y se lleva al credito
                            Select Case Valor1
                                Case > 0
                                    .SetRowCellValue(.FocusedRowHandle, "Credito", Valor1)
                                Case < 0
                                    .SetRowCellValue(.FocusedRowHandle, "Debito", (Valor1 * -1))
                            End Select

                        End With

                    End If



                Case "debito", "credito"
                    Valor1 = CDbl(PStrValor)
                    With DgrDetalle.GridView1
                        Try
                            Base1 = Cl_FuncionesBD.BaseCuenta(Cuenta, Valor1)
                        Catch ex As Exception
                            Base1 = 0
                        End Try

                    End With
                    Select Case PstrCampo
                        Case "debito"
                            Debito = Valor1
                            With DgrDetalle.GridView1
                                Credito = .GetRowCellValue(.FocusedRowHandle, "Credito")
                            End With

                        Case "credito"
                            Credito = Valor1
                            With DgrDetalle.GridView1
                                Debito = .GetRowCellValue(.FocusedRowHandle, "Debito")
                            End With
                    End Select
                    If Debito <> 0 And Credito <> 0 Then
                        Respuesta = False
                        Mensaje = "Debito y credito contienen valores"
                    Else
                        With DgrDetalle.GridView1
                            .SetRowCellValue(.FocusedRowHandle, "Base", Base1)
                        End With


                    End If

                Case "base"
                    If Cl_FuncionesBD.GetEmpresaCampoByte("IntActualizaValorConBase") = 1 Then
                        Base1 = CDbl(PStrValor)
                        With DgrDetalle.GridView1
                            Try
                                Valor1 = Cl_FuncionesBD.ValorCuenta(Cuenta, Base1)
                            Catch ex As Exception
                                Valor1 = 0
                            End Try

                        End With
                        With DgrDetalle.GridView1
                            Credito = .GetRowCellValue(.FocusedRowHandle, "Credito")
                            Debito = .GetRowCellValue(.FocusedRowHandle, "Debito")
                        End With

                        If Debito > 0 Then
                            With DgrDetalle.GridView1
                                .SetRowCellValue(.FocusedRowHandle, "Debito", Valor1)
                            End With
                        End If

                        If Credito > 0 Then
                            With DgrDetalle.GridView1
                                .SetRowCellValue(.FocusedRowHandle, "Credito", Valor1)
                            End With
                        End If
                    End If
            End Select









            If Respuesta = False Then
                e.ErrorText = Mensaje
                e.Valid = False
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub DgrDetallePago_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
        'CtrlForma.GuardarDetalleDoc()
        With DgrDetalle.GridView1
            Try
                CboTercero.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Tercero")
                TblCuenta.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Cuenta")
                TblCCosto.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "CCosto")
                TblSubCCosto.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "SubCCosto")
                TblActivo.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Activo")

            Catch ex As Exception
            End Try

        End With

    End Sub

    Private Sub CmdGrabar_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar.Click
        If CtrlForma.Grabar() Then
            'CtrlForma.LeerDocumento(Comprobante.TxtClave.Text, Documento.Text, True)
            'Documento_TeclaEnter(sender)


        End If
    End Sub

    Private Sub CmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEliminar.Click
        'CtrlForma.EliminarDoc1()
        Cl_FuncionesBD.EliminaDocumentoCon(Comprobante.TxtClave.Text, Documento.Text, True, True)

        CtrlForma.LeerDocumento(Comprobante.TxtClave.Text, Documento.Text, True)
        Documento.Focus()
    End Sub
    Private Sub Cargar()
        Dim Strsql As String
        Dim BComprobante As String
        Dim BDocumento As Long
        BComprobante = Comprobante.TxtClave.Text
        BDocumento = Documento.Text



        Cl_FuncionesForms.CargarDocumento(BComprobante, BDocumento, 4, "CARGAR DOCUMENTO")
        If BComprobante <> "" Then
            Strsql = "Select IntEmpresa" & vbCrLf
            Strsql += ",'" & Comprobante.TxtClave.Text & "'" & vbCrLf
            Strsql += "," & CLng(Documento.Text) & vbCrLf
            Strsql += ",StrCuentaPCGA"
            Strsql += ",StrCuentaNIIF"
            Strsql += ",StrReferencia"
            Strsql += ",StrTercero"
            Strsql += ",StrTercero2"
            Strsql += ",StrSucursal"
            Strsql += ",StrCCosto"
            Strsql += ",StrSubCCosto"
            Strsql += ",StrActivo"
            Strsql += ",StrDetalle"
            Strsql += ",0"
            Strsql += ",IntDebito"
            Strsql += ",IntCredito"
            Strsql += ",IntBase" & vbCrLf
            Strsql += ",IntBase2" & vbCrLf
            Strsql += ",DatFecha" & vbCrLf
            Strsql += "From TblConDetalleDocumentos" & vbCrLf
            Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And StrComprobante = '" & BComprobante & "'" & vbCrLf
            Strsql += "AND IntDocumento = " & BDocumento & vbCrLf
            Strsql += "Order by IntId" & vbCrLf

            If Cl_FuncionesBD.TblConDetalleDocumentosInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1) Then

                MsgBox("Documento Cargado")

                CtrlForma.LeerDocumento(Comprobante.TxtClave.Text, Documento.Text, True)
            End If
        End If
    End Sub


    Private Sub Imprime(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim Forma As FrmIAdministrativos
        Dim CtrlFormaImp As Ctrl_IAdministrativos
        Forma = New FrmIAdministrativos
        CtrlFormaImp = New Ctrl_IAdministrativos(Forma)
        Forma.GrupoReporte.frm = Forma
        Forma.Informe.frm = Forma
        Forma.GrupoReporte.AsignarForma()

        Forma.Informe.CboInforme.Text = "Documentos"
        Forma.GrupoReporte.Nivel1.Combo.TxtClave.Text = Me.Comprobante.TxtClave.Text
        Forma.GrupoReporte.Nivel2.Combo.TxtClave.Text = Me.Documento.Text


        CtrlFormaImp.GenerarInforme()
    End Sub

    Private Sub CmdAnular_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAnular.Click
        Try
            CtrlForma.FuncionesBd.AnulaDocumentoCon(Me, Comprobante.TxtClave.Text, Documento.Text, True)
            CtrlForma.LeerDocumento(Comprobante.TxtClave.Text, Documento.Text, True)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

    Private Sub CmdImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdImprimir.Click
        Try
            CtrlForma.ImprimirDocumento(0)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub


    'Private Sub DgrDetallePago_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles DgrDetallePago.LostFocus
    '    Dim PintColumna As Integer
    '    Dim PStrCampo As String
    '    Dim ValorCampo As String
    '    With DgrDetallePago.GridView1



    '        PintColumna = DgrDetallePago.GridView1.FocusedColumn.AbsoluteIndex
    '        PStrCampo = LCase(DgrDetallePago.GridView1.Columns(PintColumna).FieldName)
    '        Select Case PStrCampo
    '            Case "tercero"
    '                Try
    '                    ValorCampo = .GetRowCellValue(.FocusedRowHandle, "Tercero")
    '                    If ValorCampo = "0" Then
    '                        System.Windows.Forms.SendKeys.Send("{BS}")
    '                     End If
    '                Catch ex As Exception

    '                End Try

    '        End Select
    '    End With
    'End Sub
    'Private Sub DgrDetallePago_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles DgrDetallePago.LostFocus
    '    Dim PintColumna As Integer
    '    Dim PStrCampo As String
    '    Dim ValorCampo As String
    '    With DgrDetallePago.GridView1



    '        PintColumna = DgrDetallePago.GridView1.FocusedColumn.AbsoluteIndex
    '        PStrCampo = DgrDetallePago.GridView1.Columns(PintColumna).FieldName
    '        Select Case LCase(PStrCampo)
    '            Case "tercero", "sucursal", "subccosto", "ccosto"
    '                Try
    '                    ValorCampo = .GetRowCellValue(.FocusedRowHandle, PStrCampo)
    '                    If ValorCampo = "0" Then
    '                        System.Windows.Forms.SendKeys.Send("{BS}")
    '                    End If
    '                Catch ex As Exception

    '                End Try

    '        End Select
    '    End With
    'End Sub

    Private Sub DgrDetallePago_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
        CtrlForma.CmdDetalleDoc.GrabarGrid()


        'CtrlForma.MostrarDetallePago(Transaccion.TxtClave.Text, Documento.EditValue, True)
        'CtrlForma.MostrarDetalleDocumento(Comprobante.TxtClave.Text, Documento.EditValue, True)
        CtrlForma.MostrarTotales()
    End Sub



    Private Sub Documento_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Documento.EditValueChanged

    End Sub

    Private Sub Comprobante_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Comprobante.Load

    End Sub

    Private Sub CmdImprimirLote_Click(sender As Object, e As EventArgs) Handles CmdImprimirLote.Click
        Dim Docini As Integer
        Dim DocFin As Integer
        Dim Estado As Boolean = False
        Dim formatotmp As Integer = 0
        Try
            formatotmp = CtrlForma.IntFormato
            Docini = CInt(Me.Documento.Text)
            DocFin = CInt(Me.Documento.Text)
            Cl_VariablesGlobales.RutaDocumentos = Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos")
            Cl_FuncionesForms.RangoImpresionLote("IMPRESION POR LOTE", True, False, False, "", "", Docini, DocFin, Estado, CtrlForma.IntTipoFormato, CtrlForma.Destino, CtrlForma.IntFormato, CtrlForma.SolicitarImp, Cl_VariablesGlobales.RutaDocumentos, False, "")
            If Estado Then
                If formatotmp <> CtrlForma.IntFormato Then
                    CtrlForma.EstablecerFormatoImpresion(False)

                End If
                CtrlForma.ImprimirDocLote(CInt(Docini), CInt(DocFin))
            End If
            CtrlForma.LeerDocumento(Comprobante.TxtClave.Text, Documento.Text, True)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub DgrDetalle_MostrarMaestro(sender As Object, e As KeyEventArgs) Handles DgrDetalle.MostrarMaestro
        If e.KeyCode = Keys.F11 Then
            With DgrDetalle.GridView1
                If .FocusedColumn.Name = "colTercero" Then
                    CL_FuncionesFormulario.TblTercero_MostrarMaestro(DgrDetalle.GridView1.GetRowCellValue(DgrDetalle.GridView1.FocusedRowHandle, "Tercero"))
                End If

            End With
        End If
    End Sub
End Class