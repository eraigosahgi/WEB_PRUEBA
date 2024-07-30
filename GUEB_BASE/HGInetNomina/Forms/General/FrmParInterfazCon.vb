Imports FworkHgi
'Imports System.Array
'Imports System.IO

Public Class FrmParInterfazCon
    Dim CmdParInterfaz As Cl_EjecutarSQL
    Dim RepValor1 As New HgiLoockup
    Dim StrSql As String
    Dim RepDetalle As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Dim RepBase As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Dim RepAgrupar As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Private Sub Iniciar(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)
        GetParContabilidad()


    End Sub
    Private Sub GetParContabilidad()
        CmdParInterfaz = New Cl_EjecutarSQL(1)

        With RepDetalle
            .DisplayMember = "Descripcion"
            .ValueMember = "Descripcion"
            .DataSource = Cl_Funciones.GetDatosFijos("InterfazDetalle")
            .PopulateColumns()
            Try
                .Columns(0).Visible = False
                .Columns(2).Visible = False
            Catch ex As Exception
            End Try
        End With

        With RepBase
            .DisplayMember = "Descripcion"
            .ValueMember = "Descripcion"
            .DataSource = Cl_Funciones.GetDatosFijos("InterfazBase")
            .PopulateColumns()
            Try
                .Columns(0).Visible = False
                .Columns(2).Visible = False
            Catch ex As Exception
            End Try
        End With

        With RepAgrupar
            .DisplayMember = "Descripcion"
            .ValueMember = "Descripcion"
            .DataSource = Cl_Funciones.GetDatosFijos("InterfazAgrupar")
            .PopulateColumns()
            Try
                .Columns(0).Visible = False
                .Columns(2).Visible = False
            Catch ex As Exception
            End Try
        End With




        Try
            StrSql = "Select IntEmpresa as Empresa" & vbCrLf
            StrSql += ",IntTipo as Tipo" & vbCrLf
            StrSql += ",IntId as Id" & vbCrLf
            StrSql += ",IntDestino as Destino" & vbCrLf
            StrSql += ",StrConcepto as Concepto" & vbCrLf
            StrSql += ",IntValor as Valor" & vbCrLf
            StrSql += ",StrEPPF as EPPF" & vbCrLf
            StrSql += ",StrSucursal as Sucursal" & vbCrLf
            StrSql += ",StrCcosto as CCosto" & vbCrLf
            StrSql += ",StrSubCCosto as SubCCosto" & vbCrLf
            StrSql += ",IntRegimen as Regimen" & vbCrLf
            StrSql += ",IntPorcentaje as Porcentaje" & vbCrLf

            StrSql += ",StrNaturaleza as Naturaleza" & vbCrLf
            If Cl_VariablesGlobales.ModoActual = 1 Then
                StrSql += ",StrCuentaNIIF as Cuenta" & vbCrLf
                StrSql += ",StrCuentaPCGA as " & Cl_VariablesGlobales.TitCuentaAux & vbCrLf

            Else
                StrSql += ",StrCuentaPCGA as Cuenta" & vbCrLf
                StrSql += ",StrCuentaNIIF as " & Cl_VariablesGlobales.TitCuentaAux & vbCrLf

            End If

            'StrSql += ",StrComprobante as Comprobante" & vbCrLf
            'StrSql += ",StrFecha as Fecha" & vbCrLf
            'StrSql += ",StrDocumento as Documento" & vbCrLf
            'StrSql += ",StrDocRef as DocRef" & vbCrLf
            StrSql += ",StrNit as Tercero" & vbCrLf
            StrSql += ",StrTercero2 as Tercero2" & vbCrLf
            StrSql += ",IntBase as Base" & vbCrLf

            StrSql += ",StrSucursalCon as SucursalC" & vbCrLf
            StrSql += ",StrCCostoCon as CCostoC" & vbCrLf
            StrSql += ",StrSubCCostoCon as SubCCostoC" & vbCrLf
            StrSql += ",StrDetalle as Detalle" & vbCrLf
            StrSql += ",IntSeccion as Seccion" & vbCrLf
            StrSql += ",IntVigente as Vigente" & vbCrLf
            StrSql += ",StrAgrupar As Agrupar" & vbCrLf

            StrSql += "From tblparametroscontabilidadNom" & vbCrLf
            StrSql += "WHERE IntEmpresa =" & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And IntTipo = " & CInt(RgTipoInterfaz1.EditValue) & vbCrLf
            StrSql += "And IntDestino = " & CInt(RgDestino.EditValue) & vbCrLf
            With DgrParInterfaz
                .MDefecto()
                .DataSource = Nothing
                .DataSource = CmdParInterfaz.SelectSqlDataSet(StrSql, "TB1").Tables(0)


                CmdParInterfaz.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
                CmdParInterfaz.ds.Tables(0).Columns("Destino").DefaultValue = RgDestino.EditValue
                CmdParInterfaz.ds.Tables(0).Columns("Concepto").DefaultValue = "0"
                CmdParInterfaz.ds.Tables(0).Columns("Tipo").DefaultValue = RgTipoInterfaz1.EditValue
                CmdParInterfaz.ds.Tables(0).Columns("Valor").DefaultValue = "Valor"
                CmdParInterfaz.ds.Tables(0).Columns("Naturaleza").DefaultValue = 1
                'CmdParInterfaz.ds.Tables(0).Columns("Documento").DefaultValue = "Documento"
                CmdParInterfaz.ds.Tables(0).Columns("Tercero").DefaultValue = "Cedula"
                'CmdParInterfaz.ds.Tables(0).Columns("DocRef").DefaultValue = "Dcto Ref"
                CmdParInterfaz.ds.Tables(0).Columns("Base").DefaultValue = ""
                CmdParInterfaz.ds.Tables(0).Columns("Vigente").DefaultValue = 1
                CmdParInterfaz.ds.Tables(0).Columns("Agrupar").DefaultValue = "Empleado"

                Select Case CInt(RgTipoInterfaz1.EditValue)
                    Case 1
                        .GridView1.Columns("Concepto").Tag = "TblConceptosNom"
                        .GridView1.Columns("EPPF").Visible = False
                    Case 3
                        '.GridView1.Columns("Concepto").Tag = "InterfazNomConceptoSS"
                        .GridView1.Columns("Concepto").Tag = ""
                        .GridView1.Columns("Concepto").ColumnEdit = Cl_Funciones.GetHgiLookup("InterfazNomConceptoSS", 3)
                End Select
                .GridView1.Columns("Concepto").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left

                Select Case CInt(RgTipoInterfaz1.EditValue)
                    Case 3
                        .GridView1.Columns("EPPF").Visible = True
                        .GridView1.Columns("EPPF").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                End Select

                .GridView1.Columns("Valor").ColumnEdit = Cl_Funciones.GetHgiLookup("InterfazNomConValor", 3)
                .GridView1.Columns("Valor").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left

                .GridView1.Columns("Sucursal").Tag = "TblSucursales"
                .GridView1.Columns("Sucursal").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                .GridView1.Columns("CCosto").Tag = "TblCCosto"
                .GridView1.Columns("CCosto").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                .GridView1.Columns("SubCCosto").Tag = "TblSubCCosto"
                .GridView1.Columns("SubCCosto").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left


                .GridView1.Columns("Regimen").Tag = "TblRegimenLab"
                .GridView1.Columns("Regimen").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                .GridView1.Columns("Cuenta").Tag = Cl_VariablesGlobales.PlanContable
                .GridView1.Columns(Cl_VariablesGlobales.TitCuentaAux).Tag = Cl_VariablesGlobales.PlanContableAux



                .GridView1.Columns("Empresa").Visible = False
                .GridView1.Columns("Id").Visible = False
                .GridView1.Columns("Destino").Visible = False
                .GridView1.Columns("Tipo").Visible = False
                .GridView1.Columns("Valor").Visible = False
                .GridView1.Columns("Concepto").Visible = True
                .GridView1.Columns("Seccion").Visible = False
                Select Case CInt(RgTipoInterfaz1.EditValue)
                    Case 2
                        .GridView1.Columns("Concepto").Visible = False
                        .GridView1.Columns("EPPF").Visible = False
                        Select Case CInt(RgDestino.EditValue)
                            Case 2
                                .GridView1.Columns("Seccion").Visible = True



                        End Select


                End Select





                .GridView1.Columns("Naturaleza").ColumnEdit = Cl_Funciones.GetHgiLookup("Naturaleza", 2)
                '.GridView1.Columns("Tercero").ColumnEdit = Cl_Funciones.GetHgiLookup("InterfazNomTercero", 3)
                .GridView1.Columns("Tercero").Tag = "InterfazNomTercero"
                .GridView1.Columns("Tercero2").Tag = "InterfazNomTercero"
                '.GridView1.Columns("Documento").ColumnEdit = RepDocumento
                '.GridView1.Columns("DocRef").ColumnEdit = RepDocumento
                .GridView1.Columns("Agrupar").ColumnEdit = RepAgrupar
                '.GridView1.Columns("Detalle").ColumnEdit = RepDetalle
                .GridView1.Columns("Base").ColumnEdit = RepBase
                '.GridView1.Columns("Base2").ColumnEdit = RepBase

                .GridView1.Columns("Detalle").Tag = "InterfazDetalle"
                '.GridView1.Columns("Detalle").ColumnEdit = RepDetalle


                .GridView1.Columns("Vigente").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Right

                .MuestraTitulo = True
                .Titulo = RgTipoInterfaz1.Properties.Items(RgTipoInterfaz1.SelectedIndex).Description




                DgrParInterfaz.Formatogrid(False)
                .GridView1.BestFitColumns()
                .GridView1.Columns("Detalle").Width = 130
                DgrParInterfaz.AltoAnchoGrid(810, 810, 12)

                If Cl_VariablesGlobales.ModoGral <> 2 Then
                    .GridView1.Columns(Cl_VariablesGlobales.TitCuentaAux).Visible = False

                End If



            End With

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            Me.Close()
        End Try
    End Sub


    Private Sub RgTipoInterfaz_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RgTipoInterfaz1.SelectedIndexChanged
        GetParContabilidad()
    End Sub

    Private Sub CambiaFila()
        Try
            With DgrParInterfaz.GridView1
                TblConcepto.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Concepto")
                TblCuenta.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Cuenta")
            End With
        Catch ex As Exception
            TblConcepto.TxtClave.Text = ""
        End Try
    End Sub

    Private Sub DgrParInterfaz_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrParInterfaz.CambiaFila
        CambiaFila()
    End Sub



    Private Sub DgrParInterfaz_Guardar(ByVal sender As Object) Handles DgrParInterfaz.Guardar
        CmdParInterfaz.GrabarGrid()
    End Sub

    Private Sub DgrParInterfaz_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DgrParInterfaz.Click

    End Sub

    Private Sub RgDestino_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RgDestino.SelectedIndexChanged
        GetParContabilidad()
    End Sub

    Private Sub DgrParInterfaz_ValidatingEditor(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrParInterfaz.ValidatingEditor
        Dim Respuesta As Boolean = True
        Dim PStrValor As String
        Dim PstrCampo As String
        Dim PintColumna As Integer
        Dim Mensaje As String = ""

        Try
            Respuesta = True
            PStrValor = CStr(e.Value)
            If PStrValor Is Nothing Then
                Exit Sub
            End If
            PintColumna = DgrParInterfaz.GridView1.FocusedColumn.AbsoluteIndex
            PstrCampo = LCase(DgrParInterfaz.GridView1.Columns(PintColumna).FieldName)

            Select Case PstrCampo
                Case "cuenta"

                    If Cl_FuncionesBD.ValidaCuentaNivel(PStrValor, False, Mensaje, False, False) = False Then
                        Respuesta = False
                    Else
                        Respuesta = True

                        With DgrParInterfaz.GridView1
                            '.SetRowCellValue(.FocusedRowHandle, PstrCampo, 0)
                            .SetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux, "0")
                            If Cl_VariablesGlobales.ModoGral = 2 Then
                                .SetRowCellValue(.FocusedRowHandle, Cl_VariablesGlobales.TitCuentaAux, Cl_FuncionesBD.GetPlanContableCampoString(PStrValor, "StrCuentaEQ", Cl_VariablesGlobales.ModoActual))
                            End If

                        End With


                    End If
                Case LCase(Cl_VariablesGlobales.TitCuentaAux)
                    If Cl_FuncionesBD.ValidaCuentaNivel(PStrValor, False, Mensaje, True, False) = False Then
                        Respuesta = False
                        With DgrParInterfaz.GridView1
                            .SetRowCellValue(.FocusedRowHandle, PstrCampo, 0)
                        End With
                    End If



            End Select
            'ActualizaDatos()
            If Respuesta = False Then
                'e.ErrorText = " El campo " & DgrDetalle.GridView1.Columns(PintColumna).Caption & " " & PstrCondicion
                e.ErrorText = Mensaje
                e.Valid = False
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

End Class