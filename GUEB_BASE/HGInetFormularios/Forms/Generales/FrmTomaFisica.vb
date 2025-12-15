Imports FworkHgi
Imports System.Array
Imports System.IO

Public Class FrmTomaFisica
    Public Funciones As New Cl_Funciones(Me)
    Public FuncionesForms As New Cl_FuncionesForms(Me)
    Dim comando As New Cl_EjecutarSQL
    Dim LECTOR As BindingSource
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    Dim DatFecha As Date
    Dim StrTexto As String
    Dim IntDocumento As String
    Dim IntValor As Double
    Dim StrDetalle As String
    Dim IntTipo As Integer = 0

    Dim PosFecha As Byte = 0
    Dim PosDocumento As Byte = 0
    Dim PosValor As Byte = 0
    Dim PosDetalle As Byte = 0
    Dim PosTipo As Byte = 0
    Dim PosCD As Byte = 0
    Dim Campo As String = ""
    Public ControlesActivar(1) As Cl_Versiones.ControlesHgi
    Dim StrOpcion As String
    Public dtImagen As DataTable = New DataTable()
    Public CmdImagen As Cl_EjecutarSQL = New Cl_EjecutarSQL()

    Private Sub FrmCambioPeriodo_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load

        ControlesActivar(0).pcontrol = Me.CmdEliminar
        ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Eliminar
        ControlesActivar(1).pcontrol = Me.BtnCargar
        ControlesActivar(1).popcion = Cl_Versiones.AccionFrm.Editar

        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1
                StrOpcion = "10221"

            Case 4
                StrOpcion = "40221"

            Case Else
                StrOpcion = "10221"


        End Select
        If Cl_VariablesGlobales.SaldoXUbicacion Then
            TblUbicacionInv.Enabled = True
        Else
            TblUbicacionInv.Enabled = False
            TblUbicacionInv.TxtClave.Text = 0
        End If

		If Cl_VariablesGlobales.AutoGuardar = False
			Dim mensaje As String = "Advertencia" & vbCrLf & vbCrLf
			mensaje += "Actualmente tiene desactivado el parametro general 'Autoguardar', por tal motivo se recomienda que cuando termine o desee guardar lo ingresado en el detalle de la Toma Fisica presione F2." & vbCrLf  & vbCrLf
			mensaje += "De no atender la recomendación perdera la información digitada." & vbCrLf
			Cl_FuncionesForms.MensajeAdvertencia(mensaje)
		End If
        TxtIntCantidad.Text = 0
        HgiImagen.CmdCargarImagen.Visible = False
        HgiImagen.CmdEliminarImagen.Visible = False
        Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, StrOpcion)
        Cl_FuncionesForms.CentrarForma(Me)
    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub





    Private Sub TblBodega_TeclaEnter(ByVal Sender As Object) Handles TblBodega.TeclaEnter
        Try
            LeerDetalle(False)
        Catch
        End Try
    End Sub
    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            StrSql = "Select IntEmpresa as Empresa" & vbCrLf
            StrSql += ",IntAno as Ano" & vbCrLf
            StrSql += ",IntPeriodo as Periodo" & vbCrLf
            StrSql += ",IntBodega as Bodega" & vbCrLf
            StrSql += ",StrProducto as Producto" & vbCrLf
            StrSql += ",StrLote as Lote" & vbCrLf
            StrSql += ",StrTalla as Talla" & vbCrLf
            StrSql += ",StrColor as Color" & vbCrLf
            StrSql += ",StrUbicacion as Ubicacion" & vbCrLf
            StrSql += ",IntFisico as Fisico" & vbCrLf
            StrSql += ",StrObservaciones as Observaciones" & vbCrLf
            StrSql += ",IntImprimir as Imprimir" & vbCrLf
            StrSql += "From TblFisico" & vbCrLf
            StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            StrSql += "And IntBodega = '" & TblBodega.TxtClave.Text & "'" & vbCrLf
            If TblUbicacionInv.Enabled Then

                StrSql += Cl_FuncionesBD.GetCondCombo(TblUbicacionInv, "StrUbicacion")
            End If

            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            cmd.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            cmd.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
            cmd.ds.Tables("TB1").Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
            cmd.ds.Tables("TB1").Columns("Bodega").DefaultValue = TblBodega.TxtClave.Text
            cmd.ds.Tables("TB1").Columns("Fisico").DefaultValue = CInt(TxtIntCantidad.Text)
            cmd.ds.Tables("TB1").Columns("Lote").DefaultValue = 0
            cmd.ds.Tables("TB1").Columns("Talla").DefaultValue = 0
            cmd.ds.Tables("TB1").Columns("Color").DefaultValue = 0
            'se valida si el campo ubicacion inventario esta activo 
            If TblUbicacionInv.Enabled Then
                If TblUbicacionInv.TxtClave.Text = "*" Then
                    cmd.ds.Tables("TB1").Columns("Ubicacion").DefaultValue = 0
                Else
                    cmd.ds.Tables("TB1").Columns("Ubicacion").DefaultValue = TblUbicacionInv.TxtClave.Text
                End If

            Else
                cmd.ds.Tables("TB1").Columns("Ubicacion").DefaultValue = 0
            End If

            cmd.ds.Tables("TB1").Columns("Imprimir").DefaultValue = False
            With DgrDetalle.GridView1
                .Columns("Empresa").Visible = False
                .Columns("Ano").Visible = False
                .Columns("Periodo").Visible = False
                .Columns("Bodega").Visible = False
                .Columns("Producto").Tag = "TblProductos"

                .Columns("Lote").Visible = Cl_VariablesGlobales.SaldoXLote
                .Columns("Lote").Caption = Cl_VariablesGlobales.DesLote
                .Columns("Lote").Tag = "QryLotes"

                .Columns("Talla").Visible = Cl_VariablesGlobales.SaldoXTalla
                .Columns("Talla").Caption = Cl_VariablesGlobales.DesTalla
                .Columns("Talla").Tag = "TblTallas"

                .Columns("Color").Visible = Cl_VariablesGlobales.SaldoXColor
                .Columns("Color").Caption = Cl_VariablesGlobales.DesColor
                .Columns("Color").Tag = "TblColores"

                .Columns("Ubicacion").Visible = Cl_VariablesGlobales.SaldoXUbicacion
                .Columns("Ubicacion").Tag = "TblUbicaciones"


                DgrDetalle.SetOpcionesDocumento()
                DgrDetalle.Formatogrid(False)

                .Columns("Producto").Width = 150
                .Columns("Lote").Width = 50
                .Columns("Talla").Width = 50
                .Columns("Color").Width = 50
                .Columns("Fisico").Width = 70
                .Columns("Imprimir").Width = 50
                'DgrDetalle.AltoAnchoGrid(2000, 2000, 15)
                DgrDetalle.PonerFormatoColumna("Fisico", Cl_VariablesGlobales.RepFormatoCantidad)
                DgrDetalle.SetPermisosGrid(StrOpcion)


                If Foco = True Then
                    DgrDetalle.Focus()
                End If

            End With

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

    Private Sub DgrDetalle_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrDetalle.CambiaColumna
        MuestraProducto()
    End Sub


    Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
        'cmd.GrabarGrid(DgrDetalle)
        MuestraProducto()


    End Sub

    Private Sub DgrDetalle_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DgrDetalle.Click

    End Sub


    Private Sub BtnCargar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCargar.Click
        Dim CampoDestino As String = ""
        Dim Relacion As String = ""
        Dim CamposOrigen As String = ""
        '' se valida los parametros de saldo por lote, talla y color  para agregarlos a la toma fisica de toma fisica.
        If Cl_VariablesGlobales.SaldoXLote Or Cl_VariablesGlobales.SaldoXTalla Or Cl_VariablesGlobales.SaldoXColor Then
            CampoDestino = " ,StrLote"
            CampoDestino += " ,StrTalla"
            CampoDestino += " ,StrColor"

            CamposOrigen = " ,TblLotes.StrLote"
            CamposOrigen += " ,TblLotes.StrTalla"
            CamposOrigen += " ,TblLotes.StrColor"

            Relacion = " INNER JOIN TblLotes ON TblProductos.StrIdProducto = TblLotes.StrProducto" & vbCrLf
            'se valida si se va a realizar filtro por la ubicacion del producto


        End If
        If TblUbicacion.TxtClave.Text <> "*" Then
            Relacion += "Left join TblMaximoMinimo on TblProductos.StrIdProducto = TblMaximoMinimo.StrProducto"
        End If

        Strsql = "INSERT INTO TblFisico ( IntAno, IntPeriodo, IntEmpresa, IntBodega, StrProducto"
        Strsql += CampoDestino
        Strsql += ",  IntCantidad )" & vbCrLf
        Strsql += " SELECT " & Cl_VariablesGlobales.AgnoActual & " AS Expr1, " & Cl_VariablesGlobales.PeriodoActual & " AS Expr2, " & Cl_VariablesGlobales.EmpresaActual & " AS Expr3, '" & TblBodega.TxtClave.Text & "' AS Expr4, TblProductos.StrIdProducto" & vbCrLf
        Strsql += CamposOrigen
        Strsql += ",  0 AS Expr5" & vbCrLf
        Strsql += " FROM TblProductos" & vbCrLf
        Strsql += Relacion & vbCrLf



        Strsql += " WHERE TblProductos.IntKardex=1" & vbCrLf
        Strsql += " And TblProductos.IntVigente=1" & vbCrLf
        'se valida si se va a realizar filtro por la ubicacion del producto
        If TblUbicacion.TxtClave.Text <> "*" Then
            Strsql += Cl_FuncionesBD.GetCondCombo(TblUbicacion, "TblMaximoMinimo.StrUbicacion")
            Strsql += "And TblMaximoMinimo.IntBodega = '" & TblBodega.TxtClave.Text & "'" & vbCrLf
        End If

        Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        LeerDetalle(True)

    End Sub

    Private Sub CmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEliminar.Click
        Strsql = "Delete  FROM TblFisico" & vbCrLf
        Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And intano = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And intperiodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Strsql += "And IntBodega = '" & TblBodega.TxtClave.Text & "'" & vbCrLf
        If Cl_FuncionesForms.MensajeInterrogacion("Esta seguro de Eliminar", False) = DialogResult.Yes Then
            Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        End If

        LeerDetalle(True)

    End Sub

    Private Sub DgrDetalle_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
        cmd.GrabarGrid(True)
    End Sub
    Private Sub MuestraProducto()
        Try
            With DgrDetalle.GridView1
                Me.TblProducto.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Producto")
            End With
            TxtPrecio1.Text = Cl_FuncionesBD.GetProductoCampoDouble(TblProducto.TxtClave.Text, "IntPrecio1")
            If ChkCargar.Checked Then
                GetImagenes()
            Else
                HgiImagen.PicFoto.Image = Nothing
            End If
        Catch ex As Exception

        End Try
    End Sub
    Public Function ValidaCampos(ByRef PstrCampo As String, ByRef Respuesta As Byte, ByRef PMensaje As String, ByRef PValor As String, ByVal PactivarError As Boolean, ByVal PValid As Boolean)
        Dim Producto As String = ""
        Dim PLote As String = ""
        Dim PTalla As String = "0"
        Dim PColor As String = "0"
        Dim Valida As Boolean

        Valida = False
        'PValid = True
        Try
            With DgrDetalle.GridView1
                Try
                    Producto = .GetRowCellValue(.FocusedRowHandle, "Producto")
                Catch ex As Exception

                End Try
            End With

            Select Case LCase(PstrCampo)
                Case "producto"
                    With DgrDetalle.GridView1
                        If PValid Then
                            Respuesta = 0
                            If PValor.Length > 0 Then
                                Producto = PValor
                            Else
                                PValor = Producto
                            End If
                            If PValor.Length = 0 Then
                                PValor = PValor
                            End If

                            If PValid Then



                                If Cl_FuncionesBD.GetProductoCampoByte(Producto, "IntVigente") <> 1 Then
                                    Respuesta = 2
                                    PMensaje = " Producto Inactivo"
                                End If
                                If Cl_FuncionesBD.GetProductoValida(Producto) = False Then

                                    Respuesta = 2
                                    PMensaje = " Producto No Existe"
                                End If

                                If Respuesta = 0 Then
                                    If Cl_VariablesGlobales.CodProducto <> "0" Then
                                        Dim Codigo As String = Cl_FuncionesBD.GetLoteCampoEAN(Cl_VariablesGlobales.CodProducto, "StrLote")
                                        If Len(Codigo) > 0 Then
                                            PLote = Codigo
                                            PTalla = Cl_FuncionesBD.GetLoteCampoEAN(Cl_VariablesGlobales.CodProducto, "StrTalla")
                                            PColor = Cl_FuncionesBD.GetLoteCampoEAN(Cl_VariablesGlobales.CodProducto, "StrColor")
                                        Else
                                            Codigo = Cl_FuncionesBD.GetLoteCampoSKU(Cl_VariablesGlobales.CodProducto, "StrLote")
                                            If Len(Codigo) > 0 Then
                                                PLote = Codigo
                                                PTalla = Cl_FuncionesBD.GetLoteCampoSKU(Cl_VariablesGlobales.CodProducto, "StrTalla")
                                                PColor = Cl_FuncionesBD.GetLoteCampoSKU(Cl_VariablesGlobales.CodProducto, "StrColor")
                                            End If
                                        End If
                                        .SetRowCellValue(.FocusedRowHandle, "Lote", PLote)
                                        .SetRowCellValue(.FocusedRowHandle, "Talla", PTalla)
                                        .SetRowCellValue(.FocusedRowHandle, "Color", PColor)
                                    End If
                                    .SetRowCellValue(.FocusedRowHandle, "Producto", Producto)
                                End If
                            End If
                        End If

                    End With

                Case "fisico"
                    With DgrDetalle.GridView1
                        If PValid Then
                            Respuesta = 0

                            If PValor.Length = 0 Then
                                PValor = PValor
                            End If

                            If PValid Then
                                If CDbl(PValor) < 0 Then
                                    Respuesta = 2
                                    PMensaje = " Cantidad no debe ser inferior a Cero"

                                End If



                                If Respuesta = 0 Then

                                    '.SetRowCellValue(.FocusedRowHandle, "Producto", Producto)
                                    '.SetRowCellValue(.FocusedRowHandle, "Descripcion", Cl_FuncionesBD.GetProductoCampoString(Producto, "strDescripcion"))
                                    '.SetRowCellValue(.FocusedRowHandle, "VrUnitario", Cl_FuncionesBD.GetProductoCampoDouble(Producto, "IntPrecio1"))




                                End If
                            End If
                        End If

                    End With
            End Select
            CalculaValores(LCase(PstrCampo))
            With DgrDetalle.GridView1
                If Len(Producto) = 0 Then
                    '.FocusedColumn = .Columns("Producto")
                    'Valida = False
                    'Return Valida
                    'Exit Function

                End If
            End With
            If PactivarError Then
                With DgrDetalle.GridView1
                    Select Case Respuesta
                        Case 1
                            .SetColumnError(.Columns(PstrCampo), PMensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
                        Case 2
                            .SetColumnError(.Columns(PstrCampo), PMensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical)
                    End Select
                End With

            End If
            If PValid = False Then

                Valida = False

            End If

            Return Valida
        Catch ex As Exception
            Return False
        End Try

    End Function
    Private Sub CalculaValores(ByVal PCampo As String)
        'Dim VrUnitario As Double
        Dim BolInicial As Boolean = True
        With DgrDetalle.GridView1
            Select Case PCampo
                Case "inicial"
                    BolInicial = False
            End Select
            'If BolInicial Then

            '    Try
            '        ValInicial = .GetRowCellValue(.FocusedRowHandle, "Inicial")
            '    Catch ex As Exception
            '        ValInicial = 0
            '    End Try
            'End If

            'ValCantidad = (ValFinal - ValInicial) - ValCalibracion
            'VrTotal = ValCantidad * ValVrUnitario
            '.SetRowCellValue(.FocusedRowHandle, "Cantidad", ValCantidad)
            '.SetRowCellValue(.FocusedRowHandle, "VrTotal", VrTotal)

        End With


    End Sub

    Private Sub DgrDetalle_ValidatingEditor(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles DgrDetalle.ValidatingEditor
        Dim Respuesta As Byte = 0
        Dim PStrValor As String
        Dim Campo As String
        Dim PintColumna As Integer
        Dim Mensaje As String = ""

        Try
            Respuesta = 0
            PStrValor = e.Value
            If PStrValor Is Nothing Then
                Exit Sub
            End If
            'cmd.ds.Tables(0).Columns("IdTurno").DefaultValue = Turno
            'With DgrDetalle.GridView1
            '.SetRowCellValue(.FocusedRowHandle, "IdTurno", Turno)
            'End With

            PintColumna = DgrDetalle.GridView1.FocusedColumn.AbsoluteIndex
            Campo = LCase(DgrDetalle.GridView1.Columns(PintColumna).FieldName)
            ValidaCampos(Campo, Respuesta, Mensaje, PStrValor, False, True)
            If Respuesta = 1 Then
                With DgrDetalle.GridView1
                    .SetColumnError(.FocusedColumn, Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
                End With
            End If
            If Respuesta = 2 Then
                e.ErrorText = Mensaje
                e.Valid = False
            End If
            DgrDetalle.ActualizoColumna = True
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub CmdImportar_Click(sender As Object, e As EventArgs) Handles CmdImportar.Click
        Funciones.LeerDeExcel("TblFisico", TblBodega.TxtClave.Text, 0, 0, True)
        LeerDetalle(True)
    End Sub

    Private Sub DgrDetalle_MostrarMaestro(sender As Object, e As KeyEventArgs) Handles DgrDetalle.MostrarMaestro
        If e.KeyCode = Keys.F11 Then
            With DgrDetalle.GridView1
                If .FocusedColumn.Name = "colProducto" Then
                    CL_FuncionesFormulario.TblProductos_MostrarMaestro(DgrDetalle.GridView1.GetRowCellValue(DgrDetalle.GridView1.FocusedRowHandle, "Producto"))
                End If

            End With
        End If
    End Sub


    Private Sub TxtIntCantidad_TeclaEnter(Sender As Object) Handles TxtIntCantidad.TeclaEnter
        Try
            LeerDetalle(False)
        Catch
        End Try
    End Sub

    Public Sub GetImagenes()
        Dim Sql As String = ""
        Dim Producto As String = ""

        Try
            With DgrDetalle.GridView1

                Producto = .GetRowCellValue(.FocusedRowHandle, "Producto")
                If Producto <> "" Then
                    Sql = Cl_FuncionesBD.GetSqlTblImagenes(Producto, 0, "TblProductos")

                    dtImagen = CmdImagen.SelectSqlDataSet(Sql, "TB1").Tables("TB1")
                    If dtImagen.Rows.Count > 0 Then
                        If dtImagen.Rows(0)("Imagen").ToString() <> Nothing Then
                            HgiImagen.PicFoto.Image = Cl_FuncionesBD.Bytes_Imagen(CType(dtImagen.Rows(0)("Imagen"), Byte()))
                        Else
                            HgiImagen.PicFoto.Image = Nothing
                        End If
                    Else
                        HgiImagen.PicFoto.Image = Nothing
                    End If


                End If
            End With


        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub

    Private Sub ChkCargar_CheckedChanged(sender As Object, e As EventArgs) Handles ChkCargar.CheckedChanged
        If ChkCargar.Checked Then
            GetImagenes()
        Else
            HgiImagen.PicFoto.Image = Nothing
        End If
    End Sub

    Private Sub TblUbicacionInv_TeclaEnter(Sender As Object) Handles TblUbicacionInv.TeclaEnter
        Try
            LeerDetalle(False)
        Catch
        End Try
    End Sub
End Class