Imports FworkHgi
Imports System.Array
Imports System.IO

Public Class FrmEnsamble
    Dim comando As New Cl_EjecutarSQL
    Dim LECTOR As BindingSource
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    'Dim DatFecha As Date
    'Dim StrTexto As String
    'Dim IntDocumento As String
    'Dim IntValor As Double
    'Dim StrDetalle As String
    'Dim IntConsecutivo As Integer = 0
    'Dim IntTipo As Integer = 0

    'Dim PosFecha As Byte = 0
    'Dim PosDocumento As Byte = 0
    'Dim PosValor As Byte = 0
    'Dim PosDetalle As Byte = 0
    'Dim PosTipo As Byte = 0
    'Dim PosCD As Byte = 0
    'Dim Campo As String = ""



    Private Sub FrmInicio_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load




        Cl_FuncionesForms.CentrarForma(Me)
        Dim Strsql As String
        Dim msg As String
        Strsql = "select StrProductoPPal as ProductoPPal" & vbCrLf
        Strsql += ",StrProductoSecundario as ProductoSecundario" & vbCrLf
        Strsql += "From tblensamble" & vbCrLf
        Strsql += "Where StrProductoPPal <> StrProductoSecundario" & vbCrLf
        Strsql += "and cast(REPLACE(StrProductoPPal,'-','') as varchar) + '-' + Cast(REPLACE(StrProductoSecundario,'-','') as varchar)" & vbCrLf
        Strsql += "in (select cast(REPLACE(StrProductoSecundario,'-','') as varchar) + '-' + Cast(REPLACE(StrProductoPPal,'-','') as varchar)" & vbCrLf
        Strsql += "From TblEnsamble)" & vbCrLf
        msg = "Los Siguientes Productos Tienen Un Ensamble Anidado" & vbCrLf
        msg += "Favor Revisar y Realizar las correcciones del caso" & vbCrLf
        If Cl_FuncionesForms.MensajedeInconsistencia(Strsql, msg) = False Then
        End If

    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub


    Private Sub Banco_TeclaEnter(ByVal Sender As Object) Handles TblProducto.TeclaEnter
        Try
            LeerProductos(True)
        Catch
        End Try
    End Sub

    Public Sub LeerProductos(ByVal Foco As Boolean)
        Dim StrSql As String = ""

        Try
            StrSql = "SELECT TblEnsamble.IntEmpresa as Empresa" & vbCrLf
            StrSql += ",TblEnsamble.StrProductoPpal as Producto" & vbCrLf
            StrSql += ",TblEnsamble.StrProductoSecundario as ProductoE" & vbCrLf
            StrSql += ",TblEnsamble.StrProductoSecundario as ProductoEU" & vbCrLf
            StrSql += ",TblProductos.StrDescripcion as Descripcion" & vbCrLf
            StrSql += ",TblEnsamble.StrUnidad as Unidad" & vbCrLf
            StrSql += ",TblEnsamble.IntTipo as Tipo" & vbCrLf
            StrSql += ",TblEnsamble.IntOrden as Orden" & vbCrLf
            StrSql += ",TblEnsamble.StrBodega as Bodega" & vbCrLf
            StrSql += ",TblEnsamble.IntCantidad as Cantidad" & vbCrLf
            StrSql += ",TblEnsamble.StrDetalle as Detalle" & vbCrLf
            StrSql += ",TblEnsamble.IntId as Id" & vbCrLf
            StrSql += "FROM TblEnsamble" & vbCrLf
            StrSql += "INNER JOIN TblProductos On TblEnsamble.strProductoSecundario = TblProductos.StrIdProducto" & vbCrLf
            StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And TblEnsamble.StrProductoPpal = '" & TblProducto.TxtClave.Text & "'" & vbCrLf
            StrSql += "Order by IntOrden , IntId" & vbCrLf


            cmd = New Cl_EjecutarSQL()
            LeerProductosComando(cmd)
            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")


            'cmd.ds.Tables("TB1").Columns("ProductoE").DefaultValue = TblProducto.TxtClave.Text
            With DgrDetalle.GridView1
                cmd.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
                cmd.ds.Tables("TB1").Columns("Producto").DefaultValue = TblProducto.TxtClave.Text
                cmd.ds.Tables("TB1").Columns("Tipo").DefaultValue = 0
                cmd.ds.Tables("TB1").Columns("Orden").DefaultValue = 0
                cmd.ds.Tables("TB1").Columns("Bodega").DefaultValue = 0

                .Columns("ProductoE").Tag = "TblProductos"
                .Columns("Empresa").Visible = False
                .Columns("Producto").Visible = False
                .Columns("ProductoEU").Visible = False
                .Columns("Id").Visible = False
                .Columns("Descripcion").OptionsColumn.AllowFocus = False
                .Columns("Bodega").Tag = "TblBodegas"
                .Columns("Unidad").Tag = "QryPresentacionE"

                DgrDetalle.Formatogrid(False)
                .Columns("Descripcion").Width = 245
                .Columns("Detalle").Width = 245
                DgrDetalle.AltoAnchoGrid(600, 600, 10)

                '.Columns("Cantidad").DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoCantidad
                DgrDetalle.PonerFormatoColumna("Cantidad", Cl_VariablesGlobales.RepFormatoCantidad)
                If Cl_VariablesGlobales.IdEdicion < 3 Then
                    '.Columns("Bodega").Visible = False
                    .Columns("Tipo").Visible = False
                End If


                If Foco = True Then
                    DgrDetalle.GridView1.FocusedColumn = DgrDetalle.GridView1.Columns("ProductoE")
                    'DgrDetalle.GridView1.MoveFirst()
                    DgrDetalle.Focus()
                End If
            End With

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub LeerProductosComando(ByRef Cmd As Cl_EjecutarSQL)
        Dim j As Integer
        Dim SqlUpdate As String
        Dim SqlInsert As String
        Dim SqlDelete As String
        Dim StrCondicion As String
        Cmd.da.UpdateCommand = Cmd.SqlUpdate
        Cmd.da.DeleteCommand = Cmd.SqlDelete
        Cmd.da.InsertCommand = Cmd.SqlInsert
        Try

            Dim Param(11) As Cl_VariablesGlobales.Parametro
            Dim CmdTipoD As New Cl_EjecutarSQL(1)
            Param(1).Campo = "Empresa"
            Param(2).Campo = "Producto"
            Param(3).Campo = "ProductoE"
            Param(4).Campo = "Tipo"
            Param(5).Campo = "Bodega"
            Param(6).Campo = "Cantidad"
            Param(7).Campo = "ProductoEU"
            Param(8).Campo = "Detalle"
            Param(9).Campo = "Id"
            Param(10).Campo = "Unidad"
            Param(11).Campo = "Orden"


            For j = 1 To UBound(Param)
                GetDatosParametro(Param(j))
                Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@" & Param(j).Campo, Param(j).Tipo, Param(j).Tamamo, Param(j).Campo))
                Cmd.SqlInsert.Parameters.Add(New SqlClient.SqlParameter("@" & Param(j).Campo, Param(j).Tipo, Param(j).Tamamo, Param(j).Campo))
                Cmd.SqlDelete.Parameters.Add(New SqlClient.SqlParameter("@" & Param(j).Campo, Param(j).Tipo, Param(j).Tamamo, Param(j).Campo))
            Next

            'Condicion de los comandos
            StrCondicion = "Where IntEmpresa=@Empresa" & vbCrLf
            StrCondicion += "And StrProductoPpal=@Producto" & vbCrLf
            StrCondicion += "And StrProductoSecundario=@ProductoEU" & vbCrLf
            StrCondicion += "And IntId=@Id" & vbCrLf

            'Comando Update
            SqlUpdate = "Update TblEnsamble" & vbCrLf
            SqlUpdate += "Set StrProductoSecundario=@ProductoE" & vbCrLf
            SqlUpdate += ",IntTipo=@Tipo" & vbCrLf
            SqlUpdate += ",StrBodega=@Bodega" & vbCrLf
            SqlUpdate += ",IntCantidad=@Cantidad" & vbCrLf
            SqlUpdate += ",StrDetalle=@Detalle" & vbCrLf
            SqlUpdate += ",StrUnidad=@Unidad" & vbCrLf
            SqlUpdate += ",IntOrden=@Orden" & vbCrLf

            SqlUpdate = SqlUpdate & StrCondicion
            Cmd.SqlUpdate.CommandText = SqlUpdate

            'Comando Insert
            SqlInsert = "Insert  into TblEnsamble(IntEmpresa,StrProductoPpal,StrProductoSecundario,StrUnidad,IntTipo,StrBodega,intCantidad,StrDetalle, IntOrden)"
            SqlInsert += " Select @Empresa"
            SqlInsert += ",@Producto"
            SqlInsert += ",@ProductoE"
            SqlInsert += ",@Unidad"
            SqlInsert += ",@Tipo"
            SqlInsert += ",@Bodega"
            SqlInsert += ",@Cantidad"
            SqlInsert += ",@Detalle"
            SqlInsert += ",@Orden"

            Cmd.SqlInsert.CommandText = SqlInsert

            'Comando Delete
            SqlDelete = "Delete From TblEnsamble "
            SqlDelete = SqlDelete & StrCondicion
            Cmd.SqlDelete.CommandText = SqlDelete

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Public Sub GetDatosParametro(ByRef PParametro As Cl_VariablesGlobales.Parametro)
        Try


            Select Case PParametro.Campo
                Case "Producto", "ProductoE", "ProductoEU", "Bodega"
                    PParametro.Tipo = SqlDbType.NVarChar
                    PParametro.Tamamo = 50
                Case "Detalle"
                    PParametro.Tipo = SqlDbType.NVarChar
                    PParametro.Tamamo = 255
                Case "Unidad"
                    PParametro.Tipo = SqlDbType.NVarChar
                    PParametro.Tamamo = 6
                Case Else
                    PParametro.Tipo = SqlDbType.Float
                    PParametro.Tamamo = 40

            End Select
        Catch ex As Exception

        End Try
    End Sub

    Private Sub DgrDetalle_CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles DgrDetalle.CambiaColumna
        CambiaColumna(e)
    End Sub
    Public Sub CambiaColumna(ByVal Columna As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs)
        Dim PProducto As String
        Dim MValor As String = ""
        Dim PstrCampo As String = ""
        Dim PUnidad As String = ""
        Try
            With DgrDetalle.GridView1
                Try
                    PstrCampo = Columna.PrevFocusedColumn.FieldName
                Catch ex As Exception

                End Try
                Try
                    MValor = .GetRowCellValue(.FocusedRowHandle, PstrCampo)
                Catch ex As Exception

                End Try



                Select Case LCase(PstrCampo)
                    Case "productoe"

                        PProducto = .GetRowCellValue(.FocusedRowHandle, "ProductoE")
                        If Len(PProducto) = 0 Then
                            .FocusedColumn = .Columns("ProductoE")
                            Exit Sub

                        End If
                        .SetRowCellValue(.FocusedRowHandle, "Descripcion", Cl_FuncionesBD.GetProductoCampoString(.GetRowCellDisplayText(.FocusedRowHandle, "ProductoE"), "strDescripcion"))
                        PUnidad = Cl_FuncionesBD.GetProductoCampoString(MValor, "strUnidad")
                        DgrDetalle.SetVrDefectoGrid("Unidad", PUnidad, True, True, False)
                End Select


            End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub



    Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
        'cmd.GrabarGrid()
        cmd.ActualizarDatosVariasTablas()
    End Sub

    Private Sub BtnCopiar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCopiar.Click
        CopiarEnsamble()
    End Sub
    Private Sub CopiarEnsamble()
        Dim Strsql As String
        Dim BProducto As String
        Bproducto = ""



        Cl_FuncionesForms.CargarTabla("TblProductos", BProducto, "CARGAR PRODUCTO")

        If BProducto <> "" Then
            Strsql = "Insert  into TblEnsamble(StrProductoPpal,StrProductoSecundario,StrUnidad,IntTipo,StrBodega,intCantidad,StrDetalle, IntOrden)"
            Strsql += "Select '" & TblProducto.TxtClave.Text & "'" & vbCrLf
            Strsql += ",StrProductoSecundario" & vbCrLf
            Strsql += ",StrUnidad" & vbCrLf
            Strsql += ",IntTipo" & vbCrLf
            Strsql += ",StrBodega" & vbCrLf
            Strsql += ",IntCantidad" & vbCrLf
            Strsql += ",StrDetalle" & vbCrLf
            Strsql += ",IntOrden" & vbCrLf
            Strsql += "From TblEnsamble" & vbCrLf
            Strsql += "Where StrProductoPpal ='" & BProducto & "'" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            LeerProductos(True)

        End If
    End Sub

    Private Sub TblProducto_MostrarMaestro(sender As Object, e As KeyEventArgs) Handles TblProducto.MostrarMaestro
        Try
            If e.KeyCode = Keys.F11 Then
                CL_FuncionesFormulario.TblProductos_MostrarMaestro(TblProducto.TxtClave.Text)
            End If
        Catch ex As Exception

        End Try


    End Sub

    Private Sub DgrDetalle_MostrarMaestro(sender As Object, e As KeyEventArgs) Handles DgrDetalle.MostrarMaestro
        Dim PstrCampo As String = ""
        Dim PProducto As String = ""


        With DgrDetalle.GridView1
            Try
                PstrCampo = .FocusedColumn.FieldName
            Catch ex As Exception

            End Try

            Try
                PProducto = .GetRowCellValue(.FocusedRowHandle, "ProductoE")
            Catch ex As Exception
                PProducto = ""
            End Try
        End With

        Select Case LCase(PstrCampo)
            Case "productoe"
                If e.KeyCode = Keys.F11 Then
                    CL_FuncionesFormulario.TblProductos_MostrarMaestro(PProducto)
                End If
        End Select
    End Sub
End Class