Imports FworkHgi
Imports HGInetControladores
Imports ConexionDatosHGInet
Imports DevExpress.Data
Imports DevExpress.XtraGrid
Imports System.Xml
Imports System.Windows.Forms
Imports DevExpress.XtraGrid.Dragging
Public Class FrmPagos
    Public FuncionesBd As New Cl_FuncionesBD(Me)
    Public FuncionesForms As New Cl_FuncionesForms(Me)
    Public Funciones As New Cl_Funciones(Me)
    Dim CtrlForma As New CtrlPagos
    Public ControlesActivar(7) As Cl_Versiones.ControlesHgi
    'Public LokConcepto As New HgiLoockup
    'Public LokCuenta As New HgiLoockup
    'Public LokTercero As New HgiLoockup
    Public LokNaturaleza As New HgiLoockup
    Public BolCuotaVis As Boolean
    Public BolGrupoVis As Boolean
    Public CuotaTexto As String
    Public GrupoTexto As String
    Public GintTipoReciboAux As String
    Public OrigenConceptoPago As Integer
    Public TipoPago As Integer
    Public TipoCartera As Integer
    Public BolCargarDoc As Boolean
    Public ActualizaCartera As Integer
    Public SaldoDocCartera As Double
    'Dim CampoAnt As String = ""
    Dim MouseIsDown As Boolean
    Dim FormCerrando As Boolean
    Public ConsultaDoc As Boolean
    Public DocPagosG As New ConexionDatosHGInet.TblDocPagos
    Public TransaccionG As New ConexionDatosHGInet.TblTransacciones
    Public Permisos As CL_Permisos = New CL_Permisos()
    Public BolValidacionDato0 As Boolean = False
    Public BolDescargandoDoc As Boolean

    Public Structure CamposInf1
        Dim Campo As String
        Dim Objeto As String
        Dim Izquierda As Integer
        Dim Ancho As Integer
    End Structure


    Private Sub Frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim Navegar As New HgiNavegar
        CtrlForma.forma = Me
        Cl_FuncionesForms.CentrarForma(Me)
        Cl_FuncionesForms.RecorreControlesForma(Me, False, 1, Navegar)
        ControlesActivar(0).pcontrol = Me.CmdGrabar
        ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Editar
        ControlesActivar(1).pcontrol = Me.CmdImprimir
        ControlesActivar(1).popcion = Cl_Versiones.AccionFrm.Imprimir
        ControlesActivar(2).pcontrol = Me.CmdImprimirLote
        ControlesActivar(2).popcion = Cl_Versiones.AccionFrm.Imprimir
        ControlesActivar(3).pcontrol = Me.CmdEliminar1
        ControlesActivar(3).popcion = Cl_Versiones.AccionFrm.Eliminar
        ControlesActivar(4).pcontrol = Me.CmdAnular
        ControlesActivar(4).popcion = Cl_Versiones.AccionFrm.Anular
        ControlesActivar(5).pcontrol = Me.CmdManejo
        ControlesActivar(5).popcion = Cl_Versiones.AccionFrm.Gestion
        ControlesActivar(6).pcontrol = Me.CmdGestion
        ControlesActivar(6).popcion = Cl_Versiones.AccionFrm.Gestion

        ControlesActivar(7).pcontrol = Me.CmdImportar
        ControlesActivar(7).popcion = Cl_Versiones.AccionFrm.Editar


        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "10212")
            Case 4
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "40215")
            Case Else
                Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, "10212")

        End Select


        'LokConcepto = Cl_Funciones.GetHgiLookup("TblConceptos")
        'LokCuenta = Cl_Funciones.GetHgiLookup("TblPlanContable")
        'LokTercero = Cl_Funciones.GetHgiLookup("TblTerceros")
        LokNaturaleza = Cl_Funciones.GetHgiLookup("Naturaleza")

        'Colores por defecto fondos
        GrupoCuadre.Appearance.Options.UseBackColor = True
        GrupoCuadre.Appearance.BackColor = Cl_VariablesGlobales.ColorFondo1
        GrupoCuadre.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2

        PanelBotones1.Appearance.Options.UseBackColor = True
        PanelBotones1.Appearance.BackColor = Cl_VariablesGlobales.ColorFondo1
        PanelBotones1.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2

        PanelControl2.Appearance.Options.UseBackColor = True
        PanelControl2.Appearance.BackColor = Cl_VariablesGlobales.ColorFondo1
        PanelControl2.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2

        PanelTotales.Appearance.Options.UseBackColor = True
        PanelTotales.Appearance.BackColor = Cl_VariablesGlobales.ColorFondo1
        PanelTotales.Appearance.BackColor2 = Cl_VariablesGlobales.ColorFondo2
        TxtTotalBanco1.TipoDato = HgiText.TipoDatos.Valor
        TxtTotalPago1.TipoDato = HgiText.TipoDatos.Valor
        TxtDiferencia.TipoDato = HgiText.TipoDatos.Valor
        TblCuenta.Tabla = Cl_VariablesGlobales.PlanContable
        TipoCartera = Cl_FuncionesBD.GetEmpresaCampoInteger("IntTipoCartera")

        TblTransaccion.TxtClave.Text = DocPagosG.IntTipoRecibo
        TxtDocumento.Text = DocPagosG.IntRecibo

        DgrDetallePago.ListaValidacion = ({"Cpto", "Valor", "cuota", "Sucursal", "CCosto", "SubCCosto"})

        CtrlForma.HabilitarBotones(1, False)

        TabPagoCartera.TabPages(0).PageVisible = True





    End Sub
    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Private Sub Transaccion_RecibeFoco(ByVal sender As Object, ByVal e As System.EventArgs) Handles TblTransaccion.RecibeFoco
        'TxtDocumento.Enabled = False
        '706953 - Si se posicionan en transaccion y con un documento diferente a 0 inhabilita los botones 
        If TxtDocumento.Text <> "0" Then
            CtrlForma.HabilitarBotones(1, False)
        End If

    End Sub


    Public Sub Transaccion_TeclaEnter(ByVal Sender As Object) Handles TblTransaccion.TeclaEnter
        Dim Transacciones As String
        Transacciones = Cl_Versiones.PermisosExtras(1, 0, 0)
        If Transacciones <> "NO" Then
            Cl_Versiones.ActivarOpcionesxTransaccion(ControlesActivar, TblTransaccion.TxtClave.Text)
        End If

        Try
            'Valida si el documento fue cargado desde otro formulario
            If Sender <> 0 Then
                DocPagosG.IntRecibo = 0
            End If
        Catch ex As Exception
            DocPagosG.IntRecibo = 0
        End Try

        CtrlForma.ValidaTransaccion()
    End Sub

    Public Sub Documento_TeclaEnter(ByVal Sender As Object) Handles TxtDocumento.TeclaEnter
        Try
            'Si el campo documento esta vacio, no se hace ningun otro proceso de carga del documento
            If TxtDocumento.Text = Nothing Then
                TxtDocumento.Focus()
                Exit Sub
            End If

            'Valida si el documento fue cargado desde otro formulario
            If DocPagosG.IntRecibo <> 0 Then
                TxtDocumento.Text = DocPagosG.IntRecibo
            End If
            CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub CambiaColumnaDetallePago(ByVal Ptransaccion As String, ByVal Pdocumento As Long, ByVal Columna As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs)
        Try
            Dim VCampo As String = ""
            Dim Valor As String = ""
            Dim VCuenta As String = ""
            Dim VCuentaAux As String = ""
            Dim VBase As Double
            Dim VTercero As String
            Dim Msg As String = ""
            Dim PermiteDatoCero As Boolean = Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntNoPermite0")

            'Dim ValorCampo As String
            CtrlForma.MostrarTablasDetallePago()



            With DgrDetallePago.GridView1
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

                If BolValidacionDato0 = True And PermiteDatoCero Then
                    Exit Sub
                End If


                Select Case VCampo
                    'Case "Cuenta"
                    '    VCuenta = .GetRowCellValue(.FocusedRowHandle, "Cuenta")
                    '    If Cl_FuncionesBD.ValidaCuentaNivel(VCuenta, False) = False Then
                    '        .FocusedColumn = .Columns("Cuenta")
                    '        .SetColumnError(.Columns("Cuenta"), "Cuenta no es de nivel de detalle", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical)
                    '    End If


                    Case "Cpto"
                        If Cl_VariablesGlobales.ModoActual = 1 Then
                            Valor = Cl_FuncionesBD.GetConceptoPagoCampoString(.GetRowCellDisplayText(.FocusedRowHandle, "Cpto"), "strCuentaNIIF")
                            If Valor <> "0" Then
                                DgrDetallePago.SetVrDefectoGrid("Cuenta", Valor, True, True, False)
                                DgrDetallePago.SetVrDefectoGrid(Cl_VariablesGlobales.TitCuentaAux, Cl_FuncionesBD.GetConceptoPagoCampoString(.GetRowCellDisplayText(.FocusedRowHandle, "Cpto"), "strCuentaPCGA"), True, True, False)
                            End If
                        Else
                            Valor = Cl_FuncionesBD.GetConceptoPagoCampoString(.GetRowCellDisplayText(.FocusedRowHandle, "Cpto"), "strCuentaPCGA")
                            If Valor <> "0" Then
                                DgrDetallePago.SetVrDefectoGrid("Cuenta", Valor, True, True, False)
                                DgrDetallePago.SetVrDefectoGrid(Cl_VariablesGlobales.TitCuentaAux, Cl_FuncionesBD.GetConceptoPagoCampoString(.GetRowCellDisplayText(.FocusedRowHandle, "Cpto"), "strCuentaNIIF"), True, True, False)

                            End If
                        End If


                        DgrDetallePago.SetVrDefectoGrid("Tr", 0, False, False, False)
                        DgrDetallePago.SetVrDefectoGrid("Doc", 0, False, False, False)
                        If .IsNewItemRow(.FocusedRowHandle) Then
                            If .GetRowCellDisplayText(.FocusedRowHandle, "Tr") <> "0" Then
                                'se captura el saldo de la cartera
                                SaldoDocCartera = Cl_FuncionesBD.GetCarteraSaldo(.GetRowCellDisplayText(.FocusedRowHandle, "Tr"), .GetRowCellDisplayText(.FocusedRowHandle, "Doc"), .GetRowCellDisplayText(.FocusedRowHandle, "Cuota"), "*", "0", 0, 1)
                                'DgrDetallePago.SetVrDefectoGrid("Valor", Cl_FuncionesBD.GetCarteraSaldo(.GetRowCellDisplayText(.FocusedRowHandle, "Tr"), .GetRowCellDisplayText(.FocusedRowHandle, "Doc"), .GetRowCellDisplayText(.FocusedRowHandle, "Cuota"), "*", "0", 1, 1), False, True)

                                DgrDetallePago.SetVrDefectoGrid("Valor", SaldoDocCartera, False, True, False)

                                If Cl_FuncionesBD.ValidaDocumento(.GetRowCellDisplayText(.FocusedRowHandle, "Tr"), .GetRowCellDisplayText(.FocusedRowHandle, "Doc")) Then
                                    VTercero = Cl_FuncionesBD.GetDocumentoCampoString(.GetRowCellDisplayText(.FocusedRowHandle, "Tr"), .GetRowCellDisplayText(.FocusedRowHandle, "Doc"), "StrTercero")

                                    DgrDetallePago.SetVrDefectoGrid("Tercero", VTercero, True, True, False)
                                    DgrDetallePago.SetVrDefectoGrid("DocRef", Cl_FuncionesBD.GetDocumentoCampoInteger(.GetRowCellDisplayText(.FocusedRowHandle, "Tr"), .GetRowCellDisplayText(.FocusedRowHandle, "Doc"), "IntDocRef"), True, True, False)
                                    If VTercero <> TblTerceroDet.TxtClave.Text Then
                                        DgrDetallePago.MostrarMensaje(DgrDetallePago.GridView1.Columns("Tercero"), "Documento no Pertenece al tercero", 1)
                                        If CtrlForma.GIntBloqueaPagosNoTercero = 1 Then
                                            DgrDetallePago.SetVrDefectoGrid("Tercero", ",.", True, True, False)
                                            DgrDetallePago.GridView1.FocusedColumn = DgrDetallePago.GridView1.Columns("Tercero")
                                            DgrDetallePago.Focus()
                                            System.Windows.Forms.SendKeys.Send("{BS}")
                                        End If
                                    End If
                                End If
                            End If
                        End If
                        'valida si el concepto tiene que actualzia el valor, y selecciona el valor que tiene en concepto y lo lleva a la grit
                        If Cl_FuncionesBD.GetConceptoPagoCampoInteger(.GetRowCellDisplayText(.FocusedRowHandle, "Cpto"), "IntActualizaValor") Then
                            Dim pago As Double
                            pago = Cl_FuncionesBD.GetConceptoPagoCampoInteger(.GetRowCellDisplayText(DgrDetallePago.GridView1.FocusedRowHandle, "Cpto"), "IntValor")
                            .SetRowCellValue(.FocusedRowHandle, "Valor", pago)
                        End If

                    Case "Doc"
                        Try
                            'Hago validacion para asignar los mismos maestros que tiene el documento original
                            If .GetRowCellDisplayText(.FocusedRowHandle, "Tr") <> "0" And .GetRowCellDisplayText(.FocusedRowHandle, "Doc") <> "0" Then
                                'Busco el documento que maestro tiene asignado para que lo cargue en el detalle con el mismo
                                Dim sucursal As String = Cl_FuncionesBD.GetDocumentoCampoString(.GetRowCellDisplayText(.FocusedRowHandle, "Tr"), .GetRowCellDisplayText(.FocusedRowHandle, "Doc"), "StrSucursal")
                                Dim ccosto As String = Cl_FuncionesBD.GetDocumentoCampoString(.GetRowCellDisplayText(.FocusedRowHandle, "Tr"), .GetRowCellDisplayText(.FocusedRowHandle, "Doc"), "StrCCosto")
                                Dim subccosto As String = Cl_FuncionesBD.GetDocumentoCampoString(.GetRowCellDisplayText(.FocusedRowHandle, "Tr"), .GetRowCellDisplayText(.FocusedRowHandle, "Doc"), "StrSubCCosto")

                                If String.IsNullOrWhiteSpace(sucursal) Then
                                    sucursal = "0"
                                End If

                                If String.IsNullOrWhiteSpace(ccosto) Then
                                    ccosto = "0"
                                End If

                                If String.IsNullOrWhiteSpace(subccosto) Then
                                    subccosto = "0"
                                End If

                                .SetRowCellValue(.FocusedRowHandle, "Sucursal", sucursal)
                                .SetRowCellValue(.FocusedRowHandle, "CCosto", ccosto)
                                .SetRowCellValue(.FocusedRowHandle, "SubCCosto", subccosto)
                            End If
                        Catch ex As Exception

                        End Try

                    Case "Valor"
                        Try
                            VBase = Cl_FuncionesBD.BaseCuenta(.GetRowCellDisplayText(.FocusedRowHandle, "Cuenta"), .GetRowCellDisplayText(.FocusedRowHandle, "Valor"))
                        Catch ex As Exception
                            VBase = 0
                        End Try
                        .SetRowCellValue(.FocusedRowHandle, "Base", VBase)

                    Case "Sucursal", "CCosto", "SubCCosto"
                        If PermiteDatoCero And BolDescargandoDoc = False Then
                            If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "Int" & VCampo) Then
                                validaDato0(VCampo, CStr(.GetRowCellValue(.FocusedRowHandle, VCampo)))
                                BolValidacionDato0 = False
                            End If

                            If VCampo = "Sucursal" Then
                                If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntSubCCosto") And CStr(.GetRowCellValue(.FocusedRowHandle, "SubCCosto")) = 0 Then
                                    BolValidacionDato0 = True
                                    .FocusedColumn = .Columns("SubCCosto")
                                    BolValidacionDato0 = False
                                End If
                                If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntCCosto") And CStr(.GetRowCellValue(.FocusedRowHandle, "CCosto")) = 0 Then
                                    BolValidacionDato0 = True
                                    .FocusedColumn = .Columns("CCosto")
                                    BolValidacionDato0 = False
                                End If
                            End If

                            If VCampo = "CCosto" Then
                                If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntSubCCosto") And CStr(.GetRowCellValue(.FocusedRowHandle, "SubCCosto")) = 0 Then
                                    BolValidacionDato0 = True
                                    .FocusedColumn = .Columns("SubCCosto")
                                    BolValidacionDato0 = False
                                End If
                            End If
                        End If
                    Case "Cuenta"
                        If PermiteDatoCero Then
                            If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntSubCCosto") Then
                                BolValidacionDato0 = True
                                .FocusedColumn = .Columns("SubCCosto")
                                BolValidacionDato0 = False
                            End If
                            If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntCCosto") Then
                                BolValidacionDato0 = True
                                .FocusedColumn = .Columns("CCosto")
                                BolValidacionDato0 = False
                            End If
                            If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(VCuenta, VCuentaAux, "IntSucursal") Then
                                BolValidacionDato0 = True
                                .FocusedColumn = .Columns("Sucursal")
                                BolValidacionDato0 = False
                            End If
                        End If
                End Select
                Try
                    If Len(VCuenta) > 0 And Len(VCuentaAux) > 0 Then
                        .Columns("Tercero").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntTercero")
                        .Columns("Tercero2").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntTercero2")
                        .Columns("Sucursal").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntSucursal")
                        .Columns("CCosto").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntCCosto")
                        .Columns("SubCCosto").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntSubCCosto")
                        '.Columns("Activo").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableCampoByte(VCuenta, "IntActivoFijo")
                        .Columns("DocRef").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntReferencia")
                        .Columns("Base").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntBase")
                        .Columns("Base2").OptionsColumn.AllowFocus = Cl_FuncionesBD.GetPlanContableAmbosCampoByte(VCuenta, VCuentaAux, "IntBase2")
                    Else
                        .Columns("Tercero").OptionsColumn.AllowFocus = True
                        .Columns("Tercero2").OptionsColumn.AllowFocus = True
                        .Columns("Sucursal").OptionsColumn.AllowFocus = True
                        .Columns("CCosto").OptionsColumn.AllowFocus = True
                        .Columns("SubCCosto").OptionsColumn.AllowFocus = True
                        '.Columns("Activo").OptionsColumn.AllowFocus = True
                        '.Columns("Referencia").OptionsColumn.AllowFocus = True
                        .Columns("Base").OptionsColumn.AllowFocus = True
                        .Columns("Base2").OptionsColumn.AllowFocus = True
                    End If
                    If .Columns("Sucursal").OptionsColumn.AllowFocus = False Then
                        DgrDetallePago.SetVrDefectoGrid("Sucursal", 0, False, False, False)
                    End If
                    If .Columns("CCosto").OptionsColumn.AllowFocus = False Then
                        DgrDetallePago.SetVrDefectoGrid("CCosto", 0, False, False, False)
                    End If
                    If .Columns("SubCCosto").OptionsColumn.AllowFocus = False Then
                        DgrDetallePago.SetVrDefectoGrid("SubCCosto", 0, False, False, False)
                    End If
                Catch ex As Exception
                End Try
            End With



            If DgrDetallePago.GridView1.FocusedColumn.AbsoluteIndex > 15 Then
                Dim TR As String
                Dim Doc As Long
                Dim DocRef As String
                Dim Tercero As String
                With DgrDetallePago.GridView1
                    Try


                        TR = .GetRowCellValue(.FocusedRowHandle, "Tr")
                        Doc = .GetRowCellValue(.FocusedRowHandle, "Doc")
                        DocRef = .GetRowCellValue(.FocusedRowHandle, "DocRef")
                        Tercero = .GetRowCellValue(.FocusedRowHandle, "Tercero")
                        'Dias = Cl_FuncionesFecha.DiasEntreFechas(Cl_FuncionesBD.GetDocumentoCampoFecha(TR, Doc, "DatFecha"), DatFecha.EditValue, False)

                        'Cl_FuncionesForms.SetVrDefectoGrid(DgrDetallePago, "EdadDoc", Dias, True, True)

                        Try
                            If Len(TR) > 0 Then



                                If Cl_FuncionesBD.ValidaDocumento(TR, Doc) = False Then
                                    'se valida si la transaccion  esta activa para crear  o no el documento
                                    If Cl_FuncionesBD.GetTransaccionCampoInteger(TR, "IntEstado") = 1 Then
                                        If MsgBox("Documento no Existe, desea Crearlo ? ", vbYesNo + vbDefaultButton2) = vbYes Then
                                            Dim StrVendedor As String = String.Empty
                                            Dim StrLocal As String = String.Empty
                                            Cl_FuncionesForms.CargarTabla("TblVendedores", StrVendedor, "Seleccione los campos", "TblLocales", StrLocal, True)
                                            If StrVendedor = "" And StrLocal = "" Then
                                                Cl_FuncionesForms.MensajeCritico("El Documento no se creo")
                                                System.Windows.Forms.SendKeys.Send("{LEFT}")
                                            Else
                                                If Cl_FuncionesBD.CreaDocumento(1, Msg, TR, Doc, DatFecha.EditValue, DatFecha.EditValue, "1", "0", DocRef, 0, Tercero, TblDependencia.TxtClave.Text, StrVendedor, 0, "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", Cl_FuncionesBD.GetTransaccionCampoString(TR, "StrBodegaDef"), "0", 0, 1, 1, 1, "", StrLocal, Date.Now.Date, Date.Now.Date, Cl_FuncionesBD.GetTransaccionCampoString(TR, "StrClaseDef"), TblMoneda.TxtClave.Text, "0", "0", 0, Date.Now.Date, 0, "0", 0, 0, 0, 0, 0, 0, Cl_VariablesGlobales.NroEstacion, 0, 0, 0, 0, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, "0", Now, 0) = False Then
                                                    System.Windows.Forms.SendKeys.Send("{LEFT}")
                                                End If
                                            End If


                                        End If
                                    Else
                                        Cl_FuncionesForms.MensajeCritico("La transaccion esta inactiva, no se puede crear el documento")
                                    End If

                                End If
                            End If

                        Catch ex As Exception
                            '                            Doc = 0
                        End Try
                    Catch ex As Exception
                        Cl_Funciones.DesplegarError(ex)
                    End Try

                End With
            End If





        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub


    Private Sub DgrDetallePago_AtualizaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.RowObjectEventArgs) Handles DgrDetallePago.ActualizaFila
        With DgrDetallePago.GridView1
            'DgrDetallePago.SetVrDefectoGrid("Id", .FocusedRowHandle + 1, True, True)
        End With


    End Sub

    Private Sub DgrDetallePago_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrDetallePago.CambiaColumna

        With DgrDetallePago.GridView1
            'Valida si el concepto ingresado actualiza cartera
            If Cl_FuncionesBD.GetConceptoPagoCampoInteger(.GetRowCellDisplayText(.FocusedRowHandle, "Cpto"), "IntCartera") = 1 Then
                CtrlForma.refrescaCartera = True
            Else
                CtrlForma.refrescaCartera = False
            End If
        End With

        CambiaColumnaDetallePago(TblTransaccion.TxtClave.Text, TxtDocumento.Text, e)
    End Sub


    Private Sub Documento_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TxtDocumento.KeyDown
        ConsultaDoc = False
        If e.KeyCode = Keys.Up Or e.KeyCode = Keys.Down Then
            Try
                Dim Doc As Double
                Doc = CType(TxtDocumento.Text, Long)
                If e.KeyCode = Keys.Down Then
                    Doc = Doc - 1
                End If
                If e.KeyCode = Keys.Up Then
                    Doc = Doc + 1
                End If
                TxtDocumento.Text = CType(Doc, String)
                'se valida si el documento existe para mostrarlo
                If Cl_FuncionesBD.ValidaDocPago(TblTransaccion.TxtClave.Text, TxtDocumento.Text) Then
                    ConsultaDoc = True
                    DocPagosG.IntRecibo = 0
                    CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, False)
                Else
                    'si no existe se valida el consecutivo antes de cargar el documento
                    If CtrlForma.ValidaConsecutivoDocumento(True) Then

                        ConsultaDoc = True
                        DocPagosG.IntRecibo = 0
                        CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, False)

                    End If
                End If

                'se valida si la transacción maenja anexos
                If Cl_FuncionesBD.GetTransaccionCampoInteger(TblTransaccion.TxtClave.Text, "IntManejaAnexos") = 1 Then
                    TabPagoCartera.TabPages(1).PageVisible = True
                    CtrlForma.LeerAnexos(TblTransaccion.TxtClave.Text, TxtDocumento.Text)
                Else
                    TabPagoCartera.TabPages(1).PageVisible = False
                End If


            Catch ex As Exception

            End Try
        End If
        If e.KeyCode = Keys.F8 Then
            If Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntCargarF8") = 0 Then
                Cl_FuncionesForms.MensajeCritico("No Esta Permitido Cargar un Documento")
            Else
                Cargar()
            End If

        End If
        'Borra el numero del documento
        If e.KeyCode = Keys.Back Or e.KeyCode = Keys.NumPad6 Then
            DocPagosG.IntRecibo = 0
        End If

    End Sub


    Private Sub DgrDetallePago_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DgrDetallePago.KeyDown, DgrDetallePago.EditorKeyDown
        Dim PintColumna As Integer
        Dim PstrCampo As String
        PintColumna = DgrDetallePago.GridView1.FocusedColumn.AbsoluteIndex
        PstrCampo = LCase(DgrDetallePago.GridView1.Columns(PintColumna).FieldName)

        Select Case e.KeyCode
            Case Keys.F2
                CtrlForma.ProcesoGuardar(DocPagosG, TransaccionG, False)
            Case Keys.F3
                CtrlForma.ProcesoGuardar(DocPagosG, TransaccionG, False)
                'TxtDocumento.Enabled = True
                TxtDocumento.Text = Cl_FuncionesBD.GetDocPagosConsecutivo(TblTransaccion.TxtClave.Text) + 1
                TxtDocumento.Focus()
            Case Keys.F5
                If UCase(PstrCampo) = "DOC" Then
                    Dim Valor As String = ""
                    Dim ed As New DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs(Valor)
                    Dim Tr As String
                    With DgrDetallePago.GridView1
                        Tr = .GetRowCellValue(.FocusedRowHandle, "Tr")
                        .SetRowCellValue(.FocusedRowHandle, "Doc", Cl_FuncionesBD.GetDocumentoConsecutivo(Tr) + 1)
                        ed.Value = .GetRowCellValue(.FocusedRowHandle, "Doc")
                        Validar(sender, ed)
                    End With
                End If
            Case Keys.F6
                DgrBanco.Focus()
            Case Keys.Delete
                If Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntNoPermite0") Then
                    BolValidacionDato0 = False
                End If
        End Select

        Select Case PstrCampo
            'se valida si el campo es docref
            Case "docref"
                If IsNumeric(e.GetType.GetType) Then
                    e.Handled = True
                    MsgBox("Solo se puede ingresar valores de tipo número", MsgBoxStyle.Exclamation, "Ingreso de Número")
                ElseIf IsNumeric(e.KeyValue) Then
                    e.Handled = False
                Else
                    e.Handled = False
                End If
            Case "doc"
                Dim Tr As String
                With DgrDetallePago.GridView1
                    Tr = .GetRowCellValue(.FocusedRowHandle, "Tr")
                    .SetRowCellValue(.FocusedRowHandle, "Tc", Cl_FuncionesBD.GetTransaccionCampoString(Tr, "StrTipoCarteraDef"))
                End With
        End Select
    End Sub


    Private Sub DgrBanco_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrBanco.CambiaColumna
        CtrlForma.MostrarTablasBanco()
        If TipoPago = 2 Then
            ValidaBanco()
        End If


    End Sub




    Private Sub DgrBanco_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DgrBanco.KeyDown, DgrBanco.EditorKeyDown
        If e.KeyCode = Keys.F2 Then
            CtrlForma.ProcesoGuardar(DocPagosG, TransaccionG, False)
        End If
        If e.KeyCode = Keys.F3 Then
            CtrlForma.ProcesoGuardar(DocPagosG, TransaccionG, False)
            TxtDocumento.Text = Cl_FuncionesBD.GetDocPagosConsecutivo(TblTransaccion.TxtClave.Text) + 1
            TxtDocumento.Focus()
        End If
        If e.KeyCode = Keys.F6 Then
            DgrDetallePago.Focus()
        End If
        If e.KeyCode = Keys.F8 Then
            CtrlForma.ProcesoGuardar(DocPagosG, TransaccionG, True)
            Dim intValor As Double

            intValor = TxtDiferencia.EditValue
            intValor = Math.Abs(intValor)


            With DgrBanco.GridView1
                .SetRowCellValue(.FocusedRowHandle, "Valor", intValor)
            End With

        End If
        If e.KeyData = Keys.F9 Then
            CtrlForma.LlenarBanco()

        End If
    End Sub


    Public Sub Validar(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrDetallePago.ValidatingEditor
        Dim Respuesta As Byte = 0
        Dim PStrValor As String
        Dim PstrCampo As String
        Dim PintColumna As Integer
        Dim Mensaje As String = ""
        Dim DocRef As String
        Dim tr As String
        Dim Doc As Long
        Dim NoPermiteCero As Boolean = Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntNoPermite0")


        Try

            Respuesta = 0
            PStrValor = e.Value
            If PStrValor Is Nothing Then
                Exit Sub

            End If
            PintColumna = DgrDetallePago.GridView1.FocusedColumn.AbsoluteIndex
            PstrCampo = LCase(DgrDetallePago.GridView1.Columns(PintColumna).FieldName)

            Select Case PstrCampo
                Case "doc"
                    With DgrDetallePago.GridView1
                        tr = .GetRowCellValue(.FocusedRowHandle, "Tr")
                        Doc = PStrValor
                        Try
                            If Cl_VariablesGlobales.CarteraPagosSinCartera = 0 Then
                                If Cl_FuncionesBD.ValidaCarteraDocumento(tr, Doc, True) = False Then
                                    Respuesta = 2
                                    Mensaje = "Documento no Tiene Cartera"
                                    Cl_FuncionesForms.MensajeAdvertencia(Mensaje)
                                End If
                            End If
                        Catch ex As Exception
                        End Try

                    End With
                Case "cuota"
                    If PStrValor = "" Then
                        Respuesta = 2
                        Mensaje = "La cuota no puede estar en blanco"
                    End If
                Case "docref"
                    With DgrDetallePago.GridView1
                        tr = .GetRowCellValue(.FocusedRowHandle, "Tr")
                        Doc = .GetRowCellValue(.FocusedRowHandle, "Doc")
                        Try
                            DocRef = PStrValor
                            'If Cl_FuncionesBD.ValidaDocumento(tr, Doc) = False Then
                            '    Respuesta = 2
                            '    If MsgBox("Documento no Existe, desea Crearlo ? ", vbYesNo + vbDefaultButton2) = vbYes Then
                            '        Cl_FuncionesBD.CreaDocumento(tr, Doc, DatFecha.EditValue, DatFecha.EditValue, Tercero.TxtClave.Text, 0, Cl_FuncionesBD.GetTerceroCampoString(Tercero.TxtClave.Text, "StrVendedor"), 0, 0, 0, 0, 0, 0, 0, DocRef, 1, 1, 0, Cl_FuncionesBD.GetTransaccionCampoString(tr, "StrBodegaDef"), 1, 0)
                            '    End If


                            'End If
                            If Cl_VariablesGlobales.CarteraPagosSinCartera = 0 Then


                                If Cl_FuncionesBD.ValidaCarteraDocumento(tr, Doc, True) = False Then
                                    Respuesta = 2
                                    Mensaje = "Documento no Tiene Cartera"
                                    Cl_FuncionesForms.MensajeAdvertencia(Mensaje)
                                End If
                            End If
                        Catch ex As Exception
                            '                            Doc = 0
                        End Try

                    End With
                Case "cpto"
                    Dim Op As Boolean = False
                    'Dim PstrCuentaPCGA As String
                    'Dim PstrCuentaNIIF As String

                    If Cl_FuncionesBD.GetConceptoPagoCampoInteger(PStrValor, "IntOperacion") - 1 Then
                        Op = True
                    End If
                    Cl_FuncionesBD.GetTransaccionNaturaleza(TblTransaccion.TxtClave.Text, Op)
                    If Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntCuenta") = 0 Then
                        DgrDetallePago.SetVrDefectoGrid("N", Cl_FuncionesBD.GetTransaccionNaturaleza(TblTransaccion.TxtClave.Text, Op), True, True, False)
                    End If

                    'DgrDetallePago1.SetVrDefectoGrid("Cuenta", Cl_FuncionesBD.GetConceptoPagoCampoString(PStrValor, "strCtaContable"), True, True)
                    'PstrCuentaPCGA = Cl_FuncionesBD.GetConceptoPagoCampoString(PStrValor, "strCuentaPCGA")
                    'PstrCuentaNIIF = Cl_FuncionesBD.GetConceptoPagoCampoString(PStrValor, "strCuentaNIIF")
                    'DgrDetallePago.SetVrDefectoGrid("CuentaPCGA", PstrCuentaPCGA, True, True)
                    'DgrDetallePago.SetVrDefectoGrid("CuentaNIIF", PstrCuentaNIIF, True, True)
                    'cmdDetallePago.ds.Tables(0).Columns("Cuenta").DefaultValue = 0
                    'cmdDetallePago.ds.Tables(0).Columns(Cl_VariablesGlobales.TitCuentaAux).DefaultValue = 0
                    'If Cl_VariablesGlobales.ModoActual = 1 Then
                    '    ValidaCuentaDetalle(PstrCuentaNIIF)
                    'Else
                    '    ValidaCuentaDetalle(PstrCuentaPCGA)

                    'End If


                    If Cl_VariablesGlobales.BytPermiteDatoCeroDoc = False Then
                        If PStrValor = "0" Then
                            Respuesta = 2
                            Mensaje = " Concepto Invalido"

                            With DgrDetallePago.GridView1
                                .SetRowCellValue(.FocusedRowHandle, PstrCampo, 0)
                            End With
                        End If

                    End If


                Case "cuenta"

                    If Cl_FuncionesBD.ValidaCuentaNivel(PStrValor, False, Mensaje, False, False) = False Then
                        Respuesta = 2
                        With DgrDetallePago.GridView1
                            .SetRowCellValue(.FocusedRowHandle, PstrCampo, 0)
                        End With

                    Else
                        Respuesta = True
                        Mensaje = ""

                        With DgrDetallePago.GridView1
                            .SetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux, "0")
                            If Cl_VariablesGlobales.ModoGral = 2 Then
                                .SetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux, Cl_FuncionesBD.GetPlanContableCampoString(PStrValor, "StrCuentaEQ", Cl_VariablesGlobales.ModoActual))
                            End If

                        End With


                    End If
                    ValidaCuentaDetalle(PStrValor)
                    'If Cl_VariablesGlobales.ModoActual1 = 0 Then
                    'ValidaCuentaDetalle1(PStrValor)
                    'End If


                Case LCase(Cl_VariablesGlobales.TitCuentaAux)
                    If Cl_FuncionesBD.ValidaCuentaNivel(PStrValor, False, Mensaje, True, False) = False Then
                        Respuesta = 2
                        With DgrDetallePago.GridView1
                            .SetRowCellValue(.FocusedRowHandle, PstrCampo, 0)
                        End With

                    End If
                    If Cl_VariablesGlobales.ModoActual = 1 Then
                        ValidaCuentaDetalle(PStrValor)
                    End If







                Case "tercero"
                    With DgrDetallePago.GridView1
                        tr = .GetRowCellValue(.FocusedRowHandle, "Tr")
                        Doc = .GetRowCellValue(.FocusedRowHandle, "Doc")
                        If Cl_FuncionesBD.GetDocumentoCampoString(tr, Doc, "StrTercero") <> PStrValor Then

                            Respuesta = 1

                            Mensaje = "Documento no Pertenece al Tercero"
                            If CtrlForma.GIntBloqueaPagosNoTercero = 1 Then
                                Respuesta = 2
                            End If

                        End If
                    End With

                Case "valor"
                    With DgrDetallePago.GridView1

                        Try
                            'Se valida si el concepto valida el saldo de cartera
                            If Cl_FuncionesBD.GetConceptoPagoCampoInteger(.GetRowCellValue(.FocusedRowHandle, "Cpto"), "IntValidaSaldoCartera") = 1 Then
                                'Se valida si el saldo de cartera es mayor al pagado 
                                If SaldoDocCartera < PStrValor Then
                                    Respuesta = 2
                                    Mensaje = " El Valor a pagar es superior al saldo en cartera"


                                End If
                            End If


                        Catch ex As Exception
                            Cl_FuncionesForms.MensajeCritico(ex.Message)
                        End Try

                    End With
                Case "sucursal"
                    If NoPermiteCero Then

                        If PStrValor = "0" Then
                            Respuesta = 2
                            Mensaje = "Este campo no puede estar en 0"
                        End If
                    End If

                Case "subccosto"
                    If NoPermiteCero Then

                        If PStrValor = "0" Then
                            Respuesta = 2
                            Mensaje = "Este campo no puede estar en 0"
                        End If
                    End If

                Case "subccosto"
                    If NoPermiteCero Then

                        If PStrValor = "0" Then
                            Respuesta = 2
                            Mensaje = "Este campo no puede estar en 0"
                        End If
                    End If

                Case Else
                    '    pstrcampo = pstrcampo
            End Select
            'If Respuesta = False Then
            '    e.ErrorText = PstrCondicion
            '    e.Valid = False
            'End If
            If Respuesta = 1 Then
                With DgrDetallePago.GridView1
                    .SetColumnError(.FocusedColumn, Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
                End With
            End If
            If Respuesta = 2 Then
                e.ErrorText = Mensaje
                e.Valid = False
            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub DgrBanco_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrBanco.CambiaFila
        CtrlForma.CambiaFilaBanco()

    End Sub

    Private Sub DgrDetallePago_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetallePago.CambiaFila
        Dim col As New DevExpress.XtraGrid.Columns.GridColumn
        Dim col1 As New DevExpress.XtraGrid.Columns.GridColumn
        Dim Columna As New DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs(col, col1)
        CambiaColumnaDetallePago(TblTransaccion.TxtClave.Text, TxtDocumento.Text, Columna)


        If (BolValidacionDato0 = False) Then
            CtrlForma.CambiaFilaDetallePago(e)
        End If

        'se recarga la variable antes de cambiar de fila.
        With DgrDetallePago.GridView1
            'Valida si el concepto ingresado actualiza cartera
            If Cl_FuncionesBD.GetConceptoPagoCampoInteger(.GetRowCellDisplayText(.FocusedRowHandle, "Cpto"), "IntCartera") = 1 Then
                CtrlForma.refrescaCartera = True
            Else
                CtrlForma.refrescaCartera = False
            End If
        End With

    End Sub
    Private Sub CmdGrabar_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar.Click

        If CtrlForma.ProcesoGuardar(DocPagosG, TransaccionG, False) Then
            CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
        End If
    End Sub

    Private Sub CmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEliminar1.Click


        If FuncionesBd.EliminaDocumentoPago(TblTransaccion.TxtClave.Text, CDbl(TxtDocumento.Text), True, GintTipoReciboAux, CboPosFechados.EditValue) Then
            CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, False)
            TxtDocumento.Focus()


        End If
    End Sub

    Private Sub CmdImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdImprimir.Click
        Try
            CtrlForma.ImprimirPago(0)
            CtrlForma.EstablecerFormatosTransaccion()
            CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub DatFecha_TeclaEnter(ByVal Sender As Object) Handles DatFecha.TeclaEnter
        DatFechaPago.EditValue = DatFecha.EditValue
    End Sub

    Private Sub CmdImprimirLote_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdImprimirLote.Click


        Dim Docini As Integer
        Dim DocFin As Integer
        Dim Estado As Boolean = False
        Dim formatotmp As Integer = 0
        Try
            formatotmp = CtrlForma.IntFormato
            Docini = CInt(Me.TxtDocumento.Text)
            DocFin = CInt(Me.TxtDocumento.Text)
            CtrlForma.Destino = 0
            Cl_VariablesGlobales.RutaDocumentos = Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos")
            Cl_FuncionesForms.RangoImpresionLote("IMPRESION POR LOTE", True, False, False, "", "", Docini, DocFin, Estado, CtrlForma.IntTipoFormato, CtrlForma.Destino, CtrlForma.IntFormato, CtrlForma.SolicitarImp, Cl_VariablesGlobales.RutaDocumentos, False, "", CtrlForma.EnvAnexo, TblTransaccion.TxtClave.Text)
            If Estado Then
                If formatotmp <> CtrlForma.IntFormato Then
                    CtrlForma.EstablecerFormatosTransaccion()

                End If
                CtrlForma.ImprimirDocLote(CInt(Docini), CInt(DocFin), CtrlForma.EnvAnexo)
            End If
            CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub DatFechaPago_TeclaEnter(ByVal Sender As Object) Handles DatFechaPago.TeclaEnter
        If CboPosFechados.Visible = True Then
            CboPosFechados.Focus()
        ElseIf TblParametro1.TxtClave.Visible Then
            TblParametro1.TxtClave.Focus()
        ElseIf TblVendedor.TxtClave.Visible Then
            TblVendedor.TxtClave.Focus()
        Else
            CmdGrabar.Focus()
        End If

    End Sub


    Private Sub DgrBanco_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles DgrBanco.Enter
        TblConceptos.titulo = "Forma Pago"
        TblConceptos.Tabla = "TblFormasDePago"
        TblCuenta.titulo = "Banco"
        TblCuenta.Tabla = "TblBancos"
        TblTerceroDet.Visible = False
        CtrlForma.CambiaFilaBanco()
    End Sub

    Private Sub DgrDetallePago_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles DgrDetallePago.Enter
        TblTerceroDet.Visible = True
        TblConceptos.titulo = "Concepto"
        TblConceptos.Tabla = "TblConceptosPago"
        TblCuenta.titulo = "Cuenta"
        TblCuenta.Tabla = Cl_VariablesGlobales.PlanContable
        TblTerceroDet.titulo = "Tercero"
        TblTerceroDet.Tabla = "TblTerceros"
        CtrlForma.CambiaFilaDetallePago()
    End Sub

    Private Sub CmdAnular_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdAnular.Click
        If FuncionesBd.AnulaDocumento(Me, TblTransaccion.TxtClave.Text, CDbl(TxtDocumento.Text), 2, True) Then
            CtrlForma.ProcesoGuardar(DocPagosG, TransaccionG, False)
            CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, CDbl(TxtDocumento.Text), True)
        End If
    End Sub

    Private Sub Tercero_Cambia(ByVal sender As Object, ByVal e As System.EventArgs) Handles TblTercero.Cambia
        TblDependencia.CampoClave1 = TblTercero.TxtClave.Text
        Cl_VariablesGlobales.TerceroActual = TblTercero.TxtClave.Text
    End Sub

    Private Sub Tercero_TeclaEnter(ByVal Sender As Object) Handles TblTercero.TeclaEnter
        Try
            Dim Caracter(0) As String
            Caracter(0) = "'"

            TxtBeneficiario.Text = Cl_FuncionesTexto.QuitaCaracteres(Cl_FuncionesBD.GetTerceroCampoString(TblTercero.TxtClave.Text, "StrNombre") & " Nit. " & TblTercero.TxtClave.Text, Caracter)
            If CboPosFechados.Visible = True And GintTipoReciboAux <> 0 Then
                If Len(TblTercero.TxtClave.Text) > 0 Then
                    Dim StrSql As String





                    StrSql = "SELECT DISTINCT TblDetallePagos.IntRecibo" & vbCrLf
                    StrSql += "From TblDetallePagos" & vbCrLf
                    StrSql += "Where TblDetallePagos.IntTipoRecibo='" & GintTipoReciboAux & "'" & vbCrLf
                    StrSql += "and  CAST(IntEmpresa AS nvarchar) + cast(IntTransaccion as Nvarchar) + Cast(IntDocumento as Nvarchar)" & vbCrLf
                    StrSql += "in (SELECT CAST(TblCartera.IntEmpresa AS nvarchar) + cast(TblCartera.IntTransaccion as Nvarchar) + Cast(TblCartera.IntDocumento as Nvarchar)" & vbCrLf
                    StrSql += "From QryCartera as TblCartera" & vbCrLf
                    StrSql += "INNER JOIN TblDocumentos on TblCartera.IntEmpresa = TblDocumentos.IntEmpresa And TblCartera.IntTransaccion = TblDocumentos.IntTransaccion And TblCartera.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
                    StrSql += "WHERE TblCartera.IntEmpresa=" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                    StrSql += "And TblCartera.IntAno=" & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    StrSql += "And TblCartera.IntPeriodo=" & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                    StrSql += "AND TblCartera.IntSaldoF <> 0" & vbCrLf
                    'StrSql = StrSql & " AND TblCartera.StrPrefijo='P'" & vbCrLf
                    StrSql += "AND TblCartera.StrPrefijo='" & Cl_FuncionesBD.GetTransaccionCampoString(GintTipoReciboAux, "StrPrefijo") & "'" & vbCrLf
                    StrSql += "AND TblDocumentos.StrTercero='" & TblTercero.TxtClave.Text & "'" & vbCrLf
                    StrSql += ")" & vbCrLf
                    Cl_Funciones.CargarCombo(CboPosFechados, StrSql)
                    Try
                        CboPosFechados.Text = CboPosFechados.Properties.Items(0)
                    Catch ex As Exception

                    End Try


                Else
                    'Tercero.Focus()
                End If

            End If

        Catch ex As Exception

        End Try
        CargaVinculados()
    End Sub

    Private Sub CargarDocumento(ByVal PTransaccion As String, ByVal PDocumento As Long)
        Dim Strsql As String
        Strsql = "Delete from tblForpagos" & vbCrLf
        Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntTipoRecibo = '" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
        Strsql += "And IntRecibo = " & TxtDocumento.Text & vbCrLf
        Strsql += "And IntValor = 0" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)


        Strsql = "SELECT IntEmpresa" & vbCrLf
        Strsql += ",'" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
        Strsql += "," & TxtDocumento.Text & vbCrLf
        Strsql += ",IntRegistro" & vbCrLf
        'Strsql += ",IntForPago,StrBanco,StrDocumento,IntValor,IntSaldo,IntNaturaleza" & vbCrLf
        Strsql += ",IntForPago,StrBanco,StrDocumento,IntValor,IntNaturaleza" & vbCrLf

        Strsql += "From TblForpagos" & vbCrLf
        Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntTipoRecibo = '" & PTransaccion & "'" & vbCrLf
        Strsql += "And IntRecibo = " & PDocumento & vbCrLf
        Cl_FuncionesBD.TblForPagosInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)
        'IntEmpresa, IntTipoRecibo, IntRecibo,IntRegistro,IntForPago,StrBanco,StrDocumento,IntValor,IntNaturaleza


        Strsql = "delete from tblDetallepagos" & vbCrLf
        Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntTipoRecibo = '" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
        Strsql += "And IntRecibo = " & TxtDocumento.Text & vbCrLf
        Strsql += "And IntPago = " & 0 & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        If PTransaccion <> "" Then

            Strsql = "SELECT IntEmpresa" & vbCrLf
            Strsql += ",'" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
            Strsql += "," & TxtDocumento.Text & vbCrLf
            Strsql += ",ROW_NUMBER() OVER(ORDER BY TblDetallepagos.IntEmpresa DESC) AS Row" & vbCrLf
            Strsql += ",IntTransaccion,IntDocumento,IntCuota,StrGrupo,StrTipoCartera,StrConcepto,IntPago,IntDocRef,StrTercero,IntNaturaleza,StrCuentaPCGA,StrCuentaNIIF,StrSucursal,StrCCosto,StrSubCcosto,StrDetalle,IntBase,IntBase2" & vbCrLf
            Strsql += "From TblDetallepagos" & vbCrLf
            Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntTipoRecibo = '" & PTransaccion & "'" & vbCrLf
            Strsql += "And IntRecibo = " & PDocumento & vbCrLf
            'se valida si se realizo la descarga del detalle para poner el estado en 1 indicando que el posfechado se descargo
            If Cl_FuncionesBD.TblDetallePagosInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1) Then
                Strsql = "Update TblDocPagos " & vbCrLf
                Strsql += "Set IntEstado= 1  " & vbCrLf
                Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Strsql += "And IntTipoRecibo = '" & PTransaccion & "'" & vbCrLf
                Strsql += "And IntRecibo = " & PDocumento & vbCrLf
                Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            End If


            CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
        End If
    End Sub

    Private Sub CboPosFechados_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CboPosFechados.KeyDown
        If e.KeyCode = Keys.F8 Then
            Dim BTransaccion As String
            Dim BDocumento As Long
            BTransaccion = GintTipoReciboAux
            BDocumento = Val(CboPosFechados.Text)
            CargarDocumento(BTransaccion, BDocumento)
        End If
    End Sub

    Private Sub Cargar()
        Dim BTransaccion As String
        Dim BDocumento As Long



        BTransaccion = TblTransaccion.TxtClave.Text
        BDocumento = Me.TxtDocumento.Text


        Cl_FuncionesForms.CargarDocumento(BTransaccion, BDocumento, 2, "CARGAR DOCUMENTO")
        If BTransaccion <> "0" Then
            CargarDocumento(BTransaccion, BDocumento)
        End If
    End Sub



    Private Sub DgrCartera_DragDrop(sender As Object, e As DragEventArgs) Handles DgrCartera.DragDrop
        CargarCarteraSel()
    End Sub


    Private Sub DgrCartera_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DgrCartera.KeyDown, DgrCartera.EditorKeyDown
        If e.KeyCode = Keys.F8 Then
            BolDescargandoDoc = True
            CargarCarteraSel()
            BolDescargandoDoc = False
            'CargarCarteraXdoc()

            If Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntNoPermite0") = False Then
                Exit Sub
            End If

            Dim Vcuenta As String
            Dim VCuentaAux As String

            With DgrDetallePago.GridView1
                Try
                    Vcuenta = CStr(.GetRowCellValue(.FocusedRowHandle, "Cuenta"))
                Catch ex As Exception
                    Vcuenta = "0"
                End Try

                Try
                    VCuentaAux = CStr(.GetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux))
                Catch ex As Exception
                    VCuentaAux = "0"
                End Try

                If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(Vcuenta, VCuentaAux, "IntSucursal") Then
                    .FocusedColumn = .Columns("Sucursal")
                    .ShowEditor()
                    Exit Sub
                End If

                If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(Vcuenta, VCuentaAux, "IntCCosto") Then
                    .FocusedColumn = .Columns("CCosto")
                    .ShowEditor()
                    Exit Sub
                End If

                If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(Vcuenta, VCuentaAux, "IntSubCCosto") Then
                    .FocusedColumn = .Columns("SubCCosto")
                    .ShowEditor()
                    Exit Sub
                End If
            End With
        End If
        'If CtrlForma.CargarCartera(0) = True Then
        'DgrCartera.Focus()
        'End If
    End Sub


    Private Sub DgrCartera_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles DgrCartera.DoubleClick
        Try
            BolDescargandoDoc = True
            With DgrCartera.GridView1
                SaldoDocCartera = Cl_FuncionesBD.GetCarteraDocumento(.GetRowCellValue(.FocusedRowHandle, "Tr"), .GetRowCellValue(.FocusedRowHandle, "Doc"))

                If CtrlForma.CargarCartera(0, .FocusedRowHandle) = True Then
                    'DgrCartera.Focus()

                End If

            End With

        Catch ex As Exception

        End Try

        Adicionar(False, True)
        BolDescargandoDoc = False

        If Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntNoPermite0") = False Then
            Exit Sub
        End If

        Dim Vcuenta As String
        Dim VCuentaAux As String

        With DgrDetallePago.GridView1
            Try
                Vcuenta = CStr(.GetRowCellValue(.FocusedRowHandle, "Cuenta"))
            Catch ex As Exception
                Vcuenta = "0"
            End Try

            Try
                VCuentaAux = CStr(.GetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux))
            Catch ex As Exception
                VCuentaAux = "0"
            End Try

            If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(Vcuenta, VCuentaAux, "IntSucursal") Then
                .FocusedColumn = .Columns("Sucursal")
                .ShowEditor()
                Exit Sub
            End If

            If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(Vcuenta, VCuentaAux, "IntCCosto") Then
                .FocusedColumn = .Columns("CCosto")
                .ShowEditor()
                Exit Sub
            End If

            If Cl_FuncionesBD.GetPlanContableAmbosCampoBoolean(Vcuenta, VCuentaAux, "IntSubCCosto") Then
                .FocusedColumn = .Columns("SubCCosto")
                .ShowEditor()
                Exit Sub
            End If
        End With
    End Sub
    ''' <summary>
    ''' graba en el detalle del pago
    ''' </summary>
    ''' <param name="PEliminar">Accion de eliminar el registro false=no se va a eliminar; True= Si se va a eliminar</param>
    ''' <remarks></remarks>
    Private Sub Adicionar(ByVal PEliminar As Boolean, ByVal PRecargarDatos As Boolean)
        Cl_FuncionesGenerales.GuardarDetallePago(CtrlForma.CmdDetallePago)
        If PEliminar = False Then
            DgrDetallePago.GridView1.AddNewRow()
        End If
        If PRecargarDatos Then
            CtrlForma.MostrarCartera(TblTercero.TxtClave.Text, TblDependencia.TxtClave.Text)
        End If
        CtrlForma.MostrarDetallePago(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
        CtrlForma.MostrarTotales()
    End Sub
    Private Sub CargarCarteraXdoc()
        Dim Doc As Long
        Try



            Doc = DgrCartera.GridView1.GetRowCellDisplayText(DgrCartera.GridView1.FocusedRowHandle, "Doc")
            With DgrCartera.GridView1
                CtrlForma.CargarCartera(1, .FocusedRowHandle)
                Do Until .FocusedRowHandle >= .RowCount - 2
                    .MoveNext()
                    'If Doc = DgrCartera.GridView1.GetRowCellDisplayText(DgrCartera.GridView1.FocusedRowHandle, "Doc") Then
                    CtrlForma.CargarCartera(1, .FocusedRowHandle)
                    'End If
                Loop

                .MoveFirst()


            End With

        Catch ex As Exception

        End Try

    End Sub
    ''' <summary>
    ''' Cargar los registros que se seleccionaron en la grid de Cartera.
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CargarCarteraSel()
        Try
            Dim j As Integer
            Dim i As Integer
            Dim k As Integer
            Dim registros As List(Of Integer) = New List(Of Integer)

            With DgrCartera.GridView1

                For j = 0 To .RowCount - 1
                    'Obtiene los registros seleccionados.
                    If .IsRowSelected(j) = True Then
                        registros.Add(j)
                    End If
                Next j
                'Valida cuantos registros fueron seleccionado
                If registros.Count > 0 Then
                    For i = 0 To registros.Count - 1
                        If i = 0 Then
                            CtrlForma.CargarCartera(1, registros(i))
                        Else
                            'Valida si el concepto del registro descargado no actualiza cartera
                            If ActualizaCartera = 0 Then
                                CtrlForma.CargarCartera(1, registros(i))
                            Else
                                CtrlForma.CargarCartera(1, registros(i) - 1)
                                'Reajusta los valores de la lista con la misma información de la grid
                                'ya que cuando descarga la grid de cartera se reacomoda y cambia los valores de las filas.
                                Dim fila As Integer = i + 1
                                For k = fila To registros.Count - 1
                                    If i + 1 = k Then
                                        registros.Item(k) = registros(i)
                                    Else
                                        registros.Item(k) = registros(k - 1) + 1
                                    End If
                                Next
                            End If
                        End If
                        .MoveFirst()
                        If registros.Count - 1 = i Then
                            Adicionar(False, True)
                        Else
                            Adicionar(False, False)
                        End If
                    Next

                End If
                .MoveFirst()
            End With

            'Adicionar(False)
        Catch ex As Exception

        End Try

    End Sub
    Private Sub AplicaManejo()
        Dim StrSql As String
        Dim dt As DataTable = New DataTable()
        Dim J As Integer = 0
        Dim PEdad As Double = 0
        Dim Cmd As New Cl_EjecutarSQL(1)
        Dim Lector As New DataTable
        'Realiza el proceso de cartera tipo=3
        StrSql = Cl_FuncionesBD.SqlDetallePagoManejo(TblTransaccion.TxtClave.Text, TxtDocumento.Text, Cl_VariablesGlobales.TipoManejo)
        Lector = Cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)

        If Lector.Rows.Count > 0 Then
            For J = 0 To Lector.Rows.Count - 1
                PEdad = Lector.Rows(J)("Edad")
                If PEdad <= 0 Then
                    Cl_FuncionesBD.NuevoRegistroDetallePago(Lector, J)
                End If
            Next
        End If


    End Sub




    Private Function GetValorDetallePago(ByVal PTipoRecibo As String, ByVal PRecibo As Long, ByVal PTr As String, ByVal PDoc As Long, ByVal PCuota As Integer, ByVal PTipoGrupo1 As String) As Double
        Dim Strsql As String
        Strsql = "Select isnull(Sum(IntPago),0)" & vbCrLf
        Strsql += "From TblDetallePagos" & vbCrLf
        Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntTipoRecibo = '" & PTipoRecibo & "'" & vbCrLf
        Strsql += "And IntRecibo = " & PRecibo & vbCrLf
        Strsql += "And IntTransaccion = '" & PTr & "'" & vbCrLf
        Strsql += "And IntDocumento = " & PDoc & vbCrLf
        Strsql += "And IntCuota = " & PCuota & vbCrLf
        'Strsql += "And StrGrupo = '" & PGrupo & "'" & vbCrLf
        Strsql += "And StrGrupo  in (Select Isnull(StrIdGrupo,'') From TblGrupos Where TipoGrupo ='" & PTipoGrupo1 & "')" & vbCrLf
        Try
            Return Cl_VariablesGlobales.RetornaSql(Strsql)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Return 0
        End Try
    End Function
    Private Sub DgrBanco_TeclaEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DgrBanco.TeclaEnter
        'ValidaBanco()
    End Sub
    Private Sub ValidaBanco()
        Dim PintColumna As Integer
        Dim PstrCampo As String
        Dim Fpago As Integer
        Dim Banco As String = ""
        Dim Doc As Integer
        Dim GrupoFpago As Integer
        Dim Strsql As String

        If DgrBanco.GridView1.FocusedRowHandle >= 0 Then
            Exit Sub
        End If
        PintColumna = DgrBanco.GridView1.FocusedColumn.AbsoluteIndex
        PstrCampo = LCase(DgrBanco.GridView1.Columns(PintColumna).FieldName)
        With DgrBanco.GridView1
            Try
                Fpago = .GetRowCellValue(.FocusedRowHandle, "FPago")

            Catch ex As Exception

            End Try
            Try
                Banco = .GetRowCellValue(.FocusedRowHandle, "Banco")
            Catch ex As Exception

            End Try

        End With
        Try
            Strsql = "select IntFpGrupo from TblFormasdePago" & vbCrLf
            Strsql += "where IntIdFormaPago = '" & Fpago & "'" & vbCrLf
            GrupoFpago = Cl_FuncionesBD.GetCampoInteger(Strsql)
        Catch ex As Exception

        End Try
        Select Case PstrCampo

            Case "docref"

                If GrupoFpago = 2 Then
                    With DgrBanco.GridView1
                        Try
                            Banco = .GetRowCellValue(.FocusedRowHandle, "Banco")
                        Catch ex As Exception
                        End Try

                        Doc = Cl_FuncionesBD.GetBancoCampoInteger(Banco, "IntConsecutivo") + 1
                        .SetRowCellValue(.FocusedRowHandle, "DocRef", Doc)
                    End With
                End If
            Case "valor"
                If GrupoFpago = 2 Then
                    With DgrBanco.GridView1
                        Doc = .GetRowCellValue(.FocusedRowHandle, "DocRef")
                    End With
                    Cl_FuncionesBD.SetBancoCampoInteger(Banco, "IntConsecutivo", Doc)

                End If

        End Select

    End Sub



    Private Sub CmdManejo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdManejo.Click
        AplicaManejo()
        CtrlForma.MostrarDetallePago(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
        CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)

    End Sub


    Private Sub DgrDetallePago_Guardar(ByVal sender As Object) Handles DgrDetallePago.Guardar
        Cl_FuncionesGenerales.GuardarDetallePago(CtrlForma.CmdDetallePago)
        CtrlForma.MostrarTotales()

    End Sub



    Private Sub DgrBanco_Guardar(ByVal sender As Object) Handles DgrBanco.Guardar
        CtrlForma.cmdBanco.GrabarGrid()
        'CtrlForma.MostrarBanco(Transaccion.TxtClave.Text, Documento.EditValue, True)

        CtrlForma.MostrarTotales()


    End Sub
    Private Sub ValidaCuentaDetalle(ByVal PCuenta As String)
        If Cl_FuncionesBD.GetPlanContableCampoByte(PCuenta, "IntTercero", Cl_VariablesGlobales.ModoActual) = 0 Then
            If Len(PCuenta) > 1 Then
                DgrDetallePago.SetVrDefectoGrid("Tercero", 0, True, True, False)
            End If
        Else
            DgrDetallePago.SetVrDefectoGrid("Tercero", TblTerceroDet.TxtClave.Text, False, True, False)
            'DgrDetallePago.SetVrDefectoGrid("Tercero", TblTercero.TxtClave.Text, False, True)
        End If
    End Sub

    Private Sub CboPosFechados_TeclaEnter(ByVal Sender As Object) Handles CboPosFechados.TeclaEnter

        If TblParametro1.TxtClave.Enabled Then
            TblParametro1.TxtClave.Focus()
        Else
            CmdGrabar.Focus()
        End If


    End Sub


    Private Sub CargaVinculados()
        Dim Vinculados As Integer
        TblDependencia.CampoClave1 = TblTercero.TxtClave.Text
        Vinculados = Cl_FuncionesBD.GetTerceroVinculados(TblTercero.TxtClave.Text)
        If Vinculados <> 1 And TblDependencia.Enabled = True Then
            TblDependencia.TxtClave.Text = ""
        End If
    End Sub






    Private Sub CmdImportar_Click(sender As Object, e As EventArgs) Handles CmdImportar.Click
        Importar()
    End Sub
    Private Sub Importar()


        Dim CostoAlImportar As Byte
        CostoAlImportar = Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntCostoAlImportar")
        Funciones.LeerDeExcel("TblDetallePagos", TblTransaccion.TxtClave.Text, TxtDocumento.Text, "0", False)

        Dim Strsql As String

        Select Case CostoAlImportar
            Case 1
                Strsql = "UPDATE TblDetalleDocumentos" & vbCrLf
                Strsql += "SET IntValorUnitario = TblSaldosInv.IntValorFinal" & vbCrLf
                Strsql += "From TblDetalleDocumentos" & vbCrLf
                Strsql += "Inner Join QrySaldosInv as TblSaldosInv on TblDetalleDocumentos.IntEmpresa = TblSaldosInv.IntEmpresa And TblDetalleDocumentos.StrProducto = TblSaldosInv.StrProducto And TblDetalleDocumentos.IntBodega = TblSaldosInv.IntBodega" & vbCrLf
                Strsql += "WHERE TblSaldosInv.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Strsql += "And TblSaldosInv.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                Strsql += "And TblSaldosInv.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Strsql += "And TblDetalleDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
                Strsql += "AND TblDetalleDocumentos.IntTransaccion = '" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
                Strsql += "AND TblDetalleDocumentos.IntDocumento = " & TxtDocumento.Text & vbCrLf
                '         Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        End Select


        'Cl_FuncionesBD.ActualizaDetalleDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, False, CtrlForma.GBolIvaIncluido)


        CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
    End Sub


    'Public Sub New()

    '    ' Llamada necesaria para el diseñador.
    '    InitializeComponent()

    '    ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    'End Sub
    Public Sub New(ByVal PIntOrigen As Byte, ByVal PStrCaja As String, ByVal PIntTurno As Integer)
        InitializeComponent()
        CtrlForma.IntOrigen = PIntOrigen
        CtrlForma.StrCaja = PStrCaja
        CtrlForma.IntTurno = PIntTurno


    End Sub
    Public Sub New(ByVal PIntOrigen As Byte, ByVal PStrCaja As String, ByVal PIntTurno As Integer, ByVal PTransaccion As String, ByVal PDocumento As Long)
        InitializeComponent()
        CtrlForma.IntOrigen = PIntOrigen
        CtrlForma.StrCaja = PStrCaja
        CtrlForma.IntTurno = PIntTurno
        DocPagosG.IntTipoRecibo = PTransaccion
        DocPagosG.IntRecibo = PDocumento

    End Sub

    Private Sub DgrDetallePago_DragDrop(sender As Object, e As DragEventArgs) Handles DgrDetallePago.DragDrop
        CargarCarteraSel()
    End Sub


    Private Sub DgrDetallePago_DragOver(sender As Object, e As DragEventArgs) Handles DgrDetallePago.DragOver
        'CargarCarteraSel1()
        e.Effect = DragDropEffects.Move
    End Sub

    Private Sub DgrCartera_MouseMove(sender As Object, e As MouseEventArgs) Handles DgrCartera.MouseMove
        'dgrdetallepag.DoDragDrop(TextBox1.Text, DragDropEffects.Copy)
        If MouseIsDown Then
            ' Initiate dragging.
            If e.Button = MouseButtons.Left Then
                DgrDetallePago.DoDragDrop(DgrCartera, DragDropEffects.Move)
            End If
        End If

        MouseIsDown = False
    End Sub

    Private Sub DgrCartera_MouseDown(sender As Object, e As MouseEventArgs) Handles DgrCartera.MouseDown
        MouseIsDown = True
    End Sub

    Private Sub DgrDetallePago_EliminaFila(sender As Object, e As RowDeletedEventArgs) Handles DgrDetallePago.EliminaFila
        Adicionar(True, True)
    End Sub


    Private Sub CmdIntereses_Click(sender As Object, e As EventArgs) Handles CmdIntereses.Click
        Dim Frm As FrmUGenDocumentos
        Frm = New FrmUGenDocumentos(TblTercero.TxtClave.Text, True, "0", False)
        'Frm.MdiParent = FrmPpalAdmin
        Frm.MdiParent = Cl_VariablesGlobales.FormaPpal
        Frm.Show()
    End Sub

    Private Sub TblTransaccion_Load(sender As Object, e As EventArgs) Handles TblTransaccion.Load

    End Sub

    Private Sub DgrCartera_Click(sender As Object, e As EventArgs) Handles DgrCartera.Click

    End Sub

    Private Sub DgrCartera_CambiaColumna(sender As Object, e As Views.Base.FocusedColumnChangedEventArgs) Handles DgrCartera.CambiaColumna
        'Dim PstrCampo As String = ""

        'DgrCartera.ContextMenuStrip = Nothing
        'With DgrCartera.GridView1
        '	Try
        '		PstrCampo = e.FocusedColumn.FieldName
        '		Select Case PstrCampo
        '			Case "Tr"
        '				DgrCartera.ContextMenuStrip = ContextMenuStrip1()
        '		End Select
        '	Catch ex As Exception

        '	End Try
        'End With
    End Sub


    Private Sub VerDocumentosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VerDocumentosToolStripMenuItem.Click
        'Dim transaccion As String
        'Dim documento As Integer
        'Dim TipoTr As Byte

        'With DgrCartera.GridView1
        '	transaccion = .GetRowCellValue(.FocusedRowHandle, "Tr")
        '	documento = .GetRowCellValue(.FocusedRowHandle, "Doc")
        'End With

        'TipoTr = Cl_FuncionesBD.GetTransaccionCampoByte(transaccion, "intCausacion")
        'CtrlVerDocumentos.MostrarDocumentosGrid(TipoTr, transaccion, documento)
    End Sub

    Private Sub TblTercero_MostrarMaestro(sender As Object, e As KeyEventArgs) Handles TblTercero.MostrarMaestro
        If e.KeyCode = Keys.F11 Then
            CL_FuncionesFormulario.TblTercero_MostrarMaestro(TblTercero.TxtClave.Text)
        End If
    End Sub

    Private Sub TblParametro1_TeclaEnter(Sender As Object) Handles TblParametro1.TeclaEnter

        If TblVendedor.TxtClave.Visible Then
            TblVendedor.TxtClave.Focus()
        Else
            CmdGrabar.Focus()
        End If

    End Sub

    Private Sub TblVendedor_TeclaEnter(Sender As Object) Handles TblVendedor.TeclaEnter
        CmdGrabar.Focus()
    End Sub


    Private Sub DgrDetallePago_EditorKeyPress(sender As Object, e As KeyPressEventArgs) Handles DgrDetallePago.EditorKeyPress
        Dim PstrCampo As String = ""
        Dim PintColumna As Integer

        Try
            'se captura el indexdel grit para poder capturar el nombre del campo.
            With DgrDetallePago.GridView1
                PintColumna = .FocusedColumn.AbsoluteIndex
                PstrCampo = .Columns(PintColumna).FieldName
            End With
            'se valida si el campo es docref
            If PstrCampo = "DocRef" Then
                If Char.IsDigit(e.KeyChar) Then
                    e.Handled = False
                ElseIf Char.IsControl(e.KeyChar) Then
                    e.Handled = False
                Else
                    'Caso 609602 - Se quita validacion por que actualmente este campo permite que sea alfanumerico
                    'e.Handled = True
                    'Cl_FuncionesForms.MensajeAdvertencia("Solo se puede ingresar valores de tipo número")
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub LblNumDoc_Click(sender As Object, e As EventArgs) Handles LblNumDoc.Click
        Try
            TxtDocumento.Text = LblNumDoc.Text
        Catch ex As Exception

        End Try
    End Sub

    Private Sub TxtDocumento_EditValueChanged(sender As Object, e As EventArgs) Handles TxtDocumento.EditValueChanged
        Dim PagoDoc As TblDocPagos = New TblDocPagos

        'Si el campo documento esta vacío, no se realiza ningun proceso de carga del documento
        If TxtDocumento.Text = Nothing Then
            Exit Sub
        End If

        Dim Pago As DataTable = Cl_FuncionesBD.GetTabla("TblDocPagos", TblTransaccion.TxtClave.Text, TxtDocumento.Text)

        Try
            'convierte el DataTable al objeto
            PagoDoc = Pago.DataTableToList(Of TblDocPagos)().FirstOrDefault()
            'Deshabilita los controles del documento     
            CtrlForma.HabilitarCamposDocumento(2, False)


            If Not IsNothing(PagoDoc) Then
                'Cambiar por TransaccionG.IntGestionPagos
                If Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntGestionPagos") Then
                    LblUsuarioCrea.Text = "Elaborado por: " & Cl_FuncionesBD.GetDocPagosCampoString(TblTransaccion.TxtClave.Text, TxtDocumento.Text, "StrUsuarioGra")
                Else
                    LblUsuarioCrea.Text = Nothing
                End If

                If PagoDoc.IntEstado = 2 Then
                    CmdGestion.Enabled = False
                Else
                    CmdGestion.Enabled = True
                End If
            Else
                LblAnulado.Visible = False
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub DgrAnexos_Guardar(sender As Object) Handles DgrAnexos.Guardar

        CtrlForma.CmdAnexos.GrabarGrid()

    End Sub

    Private Sub CmdAprobar_Click(sender As Object, e As EventArgs) Handles CmdGestion.Click
        Dim Strsql As String
        Dim Estado As Integer = 1
        Dim Mensaje As String
        Dim PagoDoc As TblDocPagos = New TblDocPagos

        Dim Pago As DataTable = Cl_FuncionesBD.GetTabla("TblDocPagos", TblTransaccion.TxtClave.Text, TxtDocumento.Text)

        'convierte el DataTable al objeto
        PagoDoc = Pago.DataTableToList(Of TblDocPagos)().FirstOrDefault()

        Try
            'Cambiar por DocPagosG.IntGestion

            'Se valida si el pago ya esta aprobado
            If Cl_FuncionesBD.GetDocPagosCampoInteger(TblTransaccion.TxtClave.Text, TxtDocumento.Text, "IntGestion") = 1 Then
                Mensaje = "Este pago fue aprobado previamente." & vbCrLf
                Mensaje += vbCrLf & "Desea cambiar el estado del pago?"

                If Cl_FuncionesForms.MensajeInterrogacion(Mensaje, False) = vbNo Then
                    Exit Sub
                End If
                Estado = 0
            End If

            Strsql = " UPDATE TblDocPagos" & vbCrLf
            Strsql += " SET IntGestion=" & Estado & vbCrLf
            Strsql += " From TblDocPagos" & vbCrLf
            Strsql += " WHERE TblDocPagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += " And TblDocPagos.IntTipoRecibo = '" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
            Strsql += " AND TblDocPagos.IntRecibo = " & TxtDocumento.Text & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)


            If Estado = 1 Then
                Cl_FuncionesForms.MensajeSatisfactorio("El pago ha sido aprobado.")
            Else
                Cl_FuncionesForms.MensajeSatisfactorio("Estado del pago: NO Aprobado.")
            End If

            'Se actualiza el documento
            CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, TxtDocumento.Text, True)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub DgrDetallePago_FocusedViewChanged(sender As Object, e As ViewFocusEventArgs) Handles DgrDetallePago.FocusedViewChanged
        MsgBox("Foco")
    End Sub

    Private Sub DgrDetallePago_Leave(sender As Object, e As EventArgs) Handles DgrDetallePago.Leave
        Dim camposAValidar() As String = {"Sucursal", "CCosto", "SubCCosto"}
        Dim NoPermite0 As Boolean = Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntNoPermite0")
        Dim campo As String
        Dim RespuestaDato0 As Boolean

        Try
            With DgrDetallePago.GridView1

                campo = .FocusedColumn.FieldName

                If NoPermite0 = False Or Not camposAValidar.Contains(campo) Then
                    Exit Sub
                End If

                RespuestaDato0 = validaDato0(campo, CStr(.GetRowCellValue(.FocusedRowHandle, campo)))

                If RespuestaDato0 = False Then
                    BolValidacionDato0 = False
                    DgrDetallePago.Select()
                    .FocusedColumn = .Columns(campo)
                    .ShowEditor()
                End If
            End With

        Catch ex As Exception

        End Try
    End Sub

    Public Function validaDato0(ByRef VCampo As String, ByVal Valor As String)

        With DgrDetallePago.GridView1

            If Valor = "0" Then
                BolValidacionDato0 = True
                .FocusedColumn = .Columns(VCampo)
                .SetColumnError(.Columns(VCampo), "Este campo no puede ser 0", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical)
                Cl_FuncionesForms.MensajeCritico("Campo " & VCampo & " no puede estar en 0." & vbCrLf & "Validar por favor.")
                .ShowEditor()
                Return False
            End If

            .SetColumnError(.Columns(VCampo), String.Empty)
            Return True

        End With
    End Function

    Private Sub FrmPagos_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Dim campo As String
		Dim camposAValidar() As String = {"Sucursal", "CCosto", "SubCCosto"}
		Dim NoPermite0 As Boolean = Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntNoPermite0")
        Try
            With DgrDetallePago.GridView1

                campo = .FocusedColumn.FieldName

				If NoPermite0 = False Or Not camposAValidar.Contains(campo) Then
					Exit Sub
				End If

				'No permite cerrar el formulario si los campos Sucursal, CCosto o SubCCosto estan en 0
				If validaDato0(campo, CStr(.GetRowCellValue(.FocusedRowHandle, campo))) = False And Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntNoPermite0") Then
                    e.Cancel = True
                    .FocusedColumn = .Columns(DgrDetallePago.GridView1.FocusedColumn.FieldName)
                    .ShowEditor()
                End If
            End With
        Catch ex As Exception

        End Try
    End Sub
    Private Sub DgrDetallePago_PreviewKeyDown(sender As Object, e As PreviewKeyDownEventArgs) Handles DgrDetallePago.PreviewKeyDown
        If e.KeyCode = Keys.Delete Then
            If Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntNoPermite0") Then
                BolValidacionDato0 = True
            End If
        End If
    End Sub
End Class