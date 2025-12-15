Imports FworkHgi
Imports System.Array
Imports System.IO
Imports HGInetControladores
Imports ConexionDatosHGInet
Imports HGIFe
Public Class FrmSeleccionDocDetalle
    Dim comando As New Cl_EjecutarSQL
    Dim LECTOR As BindingSource
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    Dim Transaccion As String
    Dim Documento As Long
    Dim PTransaccionG As TblTransacciones
    Dim PDocumentosG As TblDocumentos
    Dim Tipo As Byte
    Dim Origen As Byte
    Dim Columna As Byte = 0
    Dim CargarTodo As Boolean = False
    Dim ConsultaInventario As Boolean
    Dim i As Integer
    Dim DtItemCrearDetalle As DataTable = New DataTable
    Dim PstrProducto As String
    Dim PstrUnidad As String
    Dim PstrLote As String
    Dim PstrTalla As String
    Dim PstrColor As String
    Dim PstrUbicacion As String
    Dim IntCantidad As Double
    Dim msg As String = ""
    Dim VrUnitario As Double
    Dim StrBodega As String

    Public Sub New(ByVal PTransaccion As String, ByVal PDocumento As Long, ByVal Pstrsql As String, ByVal PConsultaInventario As Boolean)
        InitializeComponent()
        Transaccion = PTransaccion
        Documento = PDocumento
        Strsql = Pstrsql
        ConsultaInventario = PConsultaInventario

        'obtiene los datos de la transaccion y documentos
        Cl_FuncionesBD.GetTblTransaccion_TblDocumento(PTransaccionG, PDocumentosG, Transaccion, Documento)

    End Sub

    Private Sub FrmSeleccionDocDetalle_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load



        Cl_FuncionesForms.CentrarForma(Me)
        Try
            LECTOR = New BindingSource
            If ConsultaInventario Then
                LeerDetalle(True)
            Else
                LeerDetalleDocumento(True)
            End If

        Catch
        End Try
    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub




    ''' <summary>
    ''' Carga el grid en el formulario desde la consulta  al inventario
    ''' </summary>
    ''' <param name="Foco"></param>
    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try




            cmd = New Cl_EjecutarSQL()

            LECTOR.DataSource = cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

            DgrDetalle.DataSource = LECTOR.DataSource
            With DgrDetalle.GridView1


                .Columns("Producto").OptionsColumn.AllowFocus = False
                .Columns("Descripcion").OptionsColumn.AllowFocus = False
                Try
                    .Columns(Cl_VariablesGlobales.DesLote).OptionsColumn.AllowFocus = False
                Catch ex As Exception
                End Try
                Try
                    .Columns(Cl_VariablesGlobales.DesTalla).OptionsColumn.AllowFocus = False
                Catch ex As Exception
                End Try
                Try
                    .Columns(Cl_VariablesGlobales.DesColor).OptionsColumn.AllowFocus = False
                Catch ex As Exception
                End Try
                .Columns("Bodega").OptionsColumn.AllowFocus = False
                .Columns("CantidadInv").OptionsColumn.AllowFocus = False

                DgrDetalle.Formatogrid(False)

                DgrDetalle.PonerFormatoColumna("CantidadInv", Cl_VariablesGlobales.RepFormatoCantidad)
                DgrDetalle.PonerFormatoColumna("CantidadDoc", Cl_VariablesGlobales.RepFormatoCantidad)
                .Columns("CantidadDoc").Width = 100
                .OptionsView.ShowAutoFilterRow = True
                .OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.Never

                '.OptionsSelection.MultiSelect = True
                '.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.RowSelect

            End With


            If Foco = True Then
                DgrDetalle.Focus()
            End If
            If Foco = True Then
                DgrDetalle.GridView1.FocusedColumn = DgrDetalle.GridView1.Columns("CantidadPedido")

                DgrDetalle.Focus()
            End If




        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

    ''' <summary>
    ''' Carga el grid en el formulario desde la consulta a la tabla documentos dela factura  o la compra para elaborar la nota credito
    ''' </summary>
    ''' <param name="Foco"></param>
    Public Sub LeerDetalleDocumento(ByVal Foco As Boolean)
        Try

            cmd = New Cl_EjecutarSQL()

            LECTOR.DataSource = cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")

            DgrDetalle.DataSource = LECTOR.DataSource
            With DgrDetalle.GridView1

                .Columns("Empresa").Visible = False
                .Columns("Transaccion").Visible = False
                .Columns("Documento").Visible = False
                .Columns("DocRefD").Visible = False
                .Columns("CantidadInv").Visible = False
                .Columns("SaldoI").Visible = False
                .Columns("VUSaldoI").Visible = False
                .Columns("SaldoF").Visible = False
                .Columns("VUSaldoF").Visible = False
                .Columns("ReteFte").Visible = False
                .Columns("Producto").OptionsColumn.AllowFocus = False
                .Columns("Cantidad").OptionsColumn.AllowFocus = False
                .Columns("VrUnitario").OptionsColumn.AllowFocus = False
                .Columns("VrIva").OptionsColumn.AllowFocus = False
                .Columns("Total").OptionsColumn.AllowFocus = False 
                .Columns("CampoProd").Visible = False
                .Columns("Detalle").Visible = False
                .Columns("Descripcion").OptionsColumn.AllowFocus = False
                If Cl_VariablesGlobales.SaldoXLote Then
                    .Columns("Lote").Visible = Cl_VariablesGlobales.SaldoXLote
                    .Columns("Lote").Caption = Cl_VariablesGlobales.DesLote
                Else
                    .Columns("Lote").Visible = False
                End If
                .Columns("Lote").OptionsColumn.AllowFocus = False

                If Cl_VariablesGlobales.SaldoXTalla Then
                    .Columns("Talla").Visible = Cl_VariablesGlobales.SaldoXTalla
                    .Columns("Talla").Caption = Cl_VariablesGlobales.DesTalla
                Else
                    .Columns("Talla").Visible = False
                End If
                .Columns("Talla").OptionsColumn.AllowFocus = False

                If Cl_VariablesGlobales.SaldoXColor Then
                    .Columns("Color").Visible = Cl_VariablesGlobales.SaldoXColor
                    .Columns("Color").Caption = Cl_VariablesGlobales.DesColor
                Else
                    .Columns("Color").Visible = False
                End If
                .Columns("Color").OptionsColumn.AllowFocus = False

                If Cl_VariablesGlobales.SaldoXUbicacion Then
                    .Columns("Ubicacion").Visible = Cl_VariablesGlobales.SaldoXUbicacion

                Else
                    .Columns("Ubicacion").Visible = False
                End If
                .Columns("Ubicacion").OptionsColumn.AllowFocus = False

                .Columns("Serie").Visible = False
                .Columns("Serie1").Visible = False
                .Columns("Serie2").Visible = False
                .Columns("Serie3").Visible = False
                .Columns("VrCosto").Visible = False
                .Columns("Unidad").Visible = False
                .Columns("Gratis").Visible = False
                .Columns("VrBaseImpto").Visible = False
                .Columns("Factor").Visible = False
                .Columns("PDes").Visible = False
                .Columns("PDes").OptionsColumn.AllowFocus = False
                .Columns("VrDes").Visible = True
                .Columns("VrDes").OptionsColumn.AllowFocus = False
                .Columns("Sucursal").Visible = False
                .Columns("CCosto").Visible = False
                .Columns("SubCCosto").Visible = False
                .Columns("Vendedor").Visible = False
                .Columns("Bodega").Visible = False
                .Columns("Tercero").Visible = False
                .Columns("Dependencia").Visible = False
                .Columns("VrImpuesto1").Visible = False
                .Columns("Fecha1").Visible = False
                .Columns("Fecha2").Visible = False
                .Columns("ProductoU").Visible = False
                .Columns("BodegaU").Visible = False
                .Columns("LoteU").Visible = False
                .Columns("TallaU").Visible = False
                .Columns("ColorU").Visible = False
                .Columns("SerieU").Visible = False
                .Columns("Serie1U").Visible = False
                .Columns("BienCubierto").Visible = False


                DgrDetalle.Formatogrid(False)

                DgrDetalle.PonerFormatoColumna("Cantidad", Cl_VariablesGlobales.RepFormatoCantidad)
                DgrDetalle.PonerFormatoColumna("CantidadDoc", Cl_VariablesGlobales.RepFormatoCantidad)
                .Columns("CantidadDoc").Width = 100
                .OptionsView.ShowAutoFilterRow = True
                .OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.Never

                '.OptionsSelection.MultiSelect = True
                '.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.RowSelect

            End With


            If Foco = True Then
                DgrDetalle.Focus()
            End If
            If Foco = True Then
                DgrDetalle.GridView1.FocusedColumn = DgrDetalle.GridView1.Columns("CantidadPedido")

                DgrDetalle.Focus()
            End If




        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub
    Private Sub DgrDetalle_Guardar(ByVal sender As Object)
        cmd.GrabarGridVariasTablas()
    End Sub

    Private Sub CmdCrearDet_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCrearDet.Click
        If ConsultaInventario Then
            CrearDetalleDocDesdeInventario()
        Else
            CrearDetalleDocDesdeDocumento()
        End If
    End Sub

    ''' <summary>
    ''' crea el detalle del documento con las cantidades ingresadas en la grid
    ''' </summary>
    Private Sub CrearDetalleDocDesdeInventario()


        Try
            Cl_VariablesGlobales.BarraProgresoMensaje1 = "... creando el detalle del documento... "

			Dim PIntVrCosto As Double

            'Se selecciona del Cmd los item en los cuales se ingresaron las cantidades
            DtItemCrearDetalle = cmd.ds.Tables("TB1").Select("CantidadDoc> 0").CopyToDataTable
            'se recorre el datatable ingresando cada uno de los registros en el detalle del documento
            For i = 0 To DtItemCrearDetalle.Rows.Count - 1
                PstrProducto = DtItemCrearDetalle.Rows(i)("Producto")
                PstrUnidad = Cl_FuncionesBD.GetProductoCampoString(PstrProducto, "strUnidad")
                Try
                    PstrLote = DtItemCrearDetalle.Rows(i)(Cl_VariablesGlobales.DesLote)
                Catch ex As Exception
                    PstrLote = 0
                End Try

                Try
                    PstrTalla = DtItemCrearDetalle.Rows(i)(Cl_VariablesGlobales.DesTalla)
                Catch ex As Exception
                    PstrTalla = 0
                End Try
                Try
                    PstrColor = DtItemCrearDetalle.Rows(i)(Cl_VariablesGlobales.DesColor)
                Catch ex As Exception
                    PstrColor = 0
                End Try
                Try
                    PstrUbicacion = DtItemCrearDetalle.Rows(i)("Ubicacion")
                Catch ex As Exception
                    PstrUbicacion = "0"
                End Try
                IntCantidad = DtItemCrearDetalle.Rows(i)("CantidadDoc")
                'se valida si se maneja bodega en el detalle del documento
                If PTransaccionG.IntBodegaDet = 1 Then
                    Try
                        StrBodega = DtItemCrearDetalle.Rows(i)("Bodega")
                    Catch ex As Exception
                        StrBodega = PDocumentosG.IntBodega
                    End Try
                Else
                    StrBodega = PDocumentosG.IntBodega
                End If

                VrUnitario = Cl_FuncionesDoc.ProductoVrUnitario(StrBodega, PDocumentosG.StrTercero, PDocumentosG.IntVinculado, PstrProducto, PstrUnidad, "0", "0", "0", 0, PDocumentosG.DatFecha, PTransaccionG.IntCapturaTotal, PTransaccionG.IntPrecioUnitario, PTransaccionG.IntIvaIncluido, PDocumentosG.IntTransaccion)

				PIntVrCosto = Cl_FuncionesBD.GetInventarioCosto(PstrProducto, PstrLote, StrBodega, Transaccion, False) * IntCantidad

                Cl_FuncionesDoc.CreaDetalleDocumentos(Transaccion, Documento, PstrProducto, PstrUnidad, PstrLote, PstrTalla, PstrColor, "0", "0", IntCantidad, IntCantidad, VrUnitario, i, "0", "0", "0", 1, Now.Date, Now.Date, StrBodega, False, 0, 0, "0", "0", PDocumentosG.StrSucursal, PDocumentosG.StrCCosto, PDocumentosG.StrSubCCosto, 0, PIntVrCosto, "", True, 0, msg, False, False, 0, 0, PstrUbicacion)
            Next

            Cl_Funciones.PararBarraProgreso()
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

        Me.Close()
    End Sub
    ''' <summary>
    ''' Crea el detalle dela nota creadito con la informacion de la compra o la factura
    ''' </summary>
    Private Sub CrearDetalleDocDesdeDocumento()
        Dim PorDescuento As Double
        Dim PrStrSerie As String
        Dim PrStrSerie1 As String
        Dim PrStrSerie2 As String
        Dim PrStrSerie3 As String
        Dim IntFactor As Single
        Dim PDatFecha1 As Date
        Dim PDatFecha2 As Date
        Dim PstrSucursalDet As String
        Dim PstrCCostoDet As String
        Dim PstrSubCCostoDet As String
        Dim Tercero As String
        Dim Vinculado As String
        Dim StrVendedor As String
        Dim StrDescripcion1 As String
        Dim Productogratis As Boolean
        Dim PIntVrCosto As Double

        Try
            Cl_VariablesGlobales.BarraProgresoMensaje1 = "... creando el detalle del documento... "

            'Se selecciona del Cmd los item en los cuales se ingresaron las cantidades
            Try
                 DtItemCrearDetalle = cmd.ds.Tables("TB1").Select("CantidadDoc> 0").CopyToDataTable
            Catch ex As Exception

            End Try

            'se recorre el datatable ingresando cada uno de los registros en el detalle del documento
            For i = 0 To DtItemCrearDetalle.Rows.Count - 1
                PstrProducto = DtItemCrearDetalle.Rows(i)("Producto")
                PstrUnidad = DtItemCrearDetalle.Rows(i)("Unidad")
                PstrLote = DtItemCrearDetalle.Rows(i)("Lote")
                PstrTalla = DtItemCrearDetalle.Rows(i)("Talla")
                PstrColor = DtItemCrearDetalle.Rows(i)("Color")
                PstrUbicacion = DtItemCrearDetalle.Rows(i)("Ubicacion")
                IntCantidad = DtItemCrearDetalle.Rows(i)("CantidadDoc")
                StrBodega = DtItemCrearDetalle.Rows(i)("Bodega")
                PorDescuento = DtItemCrearDetalle.Rows(i)("PDes")
                VrUnitario = DtItemCrearDetalle.Rows(i)("VrUnitario")
                PrStrSerie = DtItemCrearDetalle.Rows(i)("Serie")
                PrStrSerie1 = DtItemCrearDetalle.Rows(i)("Serie1")
                PrStrSerie2 = DtItemCrearDetalle.Rows(i)("Serie2")
                PrStrSerie3 = DtItemCrearDetalle.Rows(i)("Serie3")
                IntFactor = DtItemCrearDetalle.Rows(i)("Factor")
                PDatFecha1 = If(IsDate(DtItemCrearDetalle.Rows(i)("Fecha1")), DtItemCrearDetalle.Rows(i)("Fecha1"), Cl_VariablesGlobales.FechaNula)
                PDatFecha2 = If(IsDate(DtItemCrearDetalle.Rows(i)("Fecha2")), DtItemCrearDetalle.Rows(i)("Fecha2"), Cl_VariablesGlobales.FechaNula)
                PstrSucursalDet = DtItemCrearDetalle.Rows(i)("Sucursal")
                PstrCCostoDet = DtItemCrearDetalle.Rows(i)("CCosto")
                PstrSubCCostoDet = DtItemCrearDetalle.Rows(i)("SubCCosto")
                Tercero = DtItemCrearDetalle.Rows(i)("Tercero")
                Vinculado = DtItemCrearDetalle.Rows(i)("Dependencia")
                StrVendedor = DtItemCrearDetalle.Rows(i)("Vendedor")
                Try
                    StrDescripcion1 = DtItemCrearDetalle.Rows(i)("Detalle")
                Catch ex As Exception
                    StrDescripcion1 = ""
                End Try

                Productogratis = DtItemCrearDetalle.Rows(i)("Gratis")
                Select Case Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "IntTipoCosteo")
                    'Costo Doc Referencia
                    Case 4
                        Try
                            PIntVrCosto = Cl_FuncionesBD.GetProductoCostoDocumento(Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, Documento, "IntTranAux"), Cl_FuncionesBD.GetDocumentoCampoString(Transaccion, Documento, "IntDocRef"), PstrProducto) * IntCantidad
                        Catch ex As Exception
                        End Try

                    Case Else
                        PIntVrCosto = Cl_FuncionesBD.GetInventarioCosto(PstrProducto, PstrLote, StrBodega, Transaccion, False) * IntCantidad
                End Select


                Cl_FuncionesDoc.CreaDetalleDocumentos(Transaccion, Documento, PstrProducto, PstrUnidad, PstrLote, PstrTalla, PstrColor, "0", Tercero, IntCantidad, IntCantidad, VrUnitario, PrStrSerie, PrStrSerie1, PrStrSerie2, PrStrSerie3, IntFactor, PDatFecha1, PDatFecha2, StrBodega, False, 0, PorDescuento, Vinculado, StrVendedor, PstrSucursalDet, PstrCCostoDet, PstrSubCCostoDet, 0, PIntVrCosto, StrDescripcion1, True, 0, msg, False, Productogratis, 0, 0, PstrUbicacion)
            Next

            Cl_Funciones.PararBarraProgreso()
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

        Me.Close()
    End Sub
    Private Sub CmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCancelar.Click
        Me.Close()
    End Sub




    Private Sub DgrDetalle_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles DgrDetalle.DoubleClick
        With DgrDetalle.GridView1
            .SelectRow(.FocusedRowHandle)



        End With
    End Sub



    Private Sub DgrDetalle_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DgrDetalle.KeyDown, DgrDetalle.EditorKeyDown
        Try
            If e.KeyCode = Keys.Back Then
                Try
                    With DgrDetalle.GridView1
                        If .FocusedRowHandle <> DevExpress.XtraGrid.GridControl.AutoFilterRowHandle Then
                            DgrDetalle.ForceInitialize()
                            .FocusedRowHandle = DevExpress.XtraGrid.GridControl.AutoFilterRowHandle
                            .ShowEditor()
                            .EditingValue = ""
                        End If

                        'Texto = .EditingValue
                        '.EditingValue = Microsoft.VisualBasic.Left(Texto, Len(Texto) - 1)


                    End With
                Catch ex As Exception

                End Try
            End If
            If e.KeyCode = Keys.F4 Then
                Dim StrTexto As String

                With DgrDetalle.GridView1
                    Tipo = .FocusedColumn.AbsoluteIndex
                    StrTexto = CStr(.GetRowCellValue(DevExpress.XtraGrid.GridControl.AutoFilterRowHandle, .Columns(Tipo)))
                    LECTOR.Filter = .Columns(Tipo).FieldName & " like '%" & StrTexto & "%'"
                    .EditingValue = ""
                End With
            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)


        End Try
    End Sub



    Public Sub New(ByVal POrigen As Byte)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()
        Origen = POrigen

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    End Sub

    Public Sub New(ByVal POrigen As Byte, Optional ByVal RecargarTodo As Boolean = False)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()
        Origen = POrigen
        CargarTodo = RecargarTodo
        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    End Sub

End Class