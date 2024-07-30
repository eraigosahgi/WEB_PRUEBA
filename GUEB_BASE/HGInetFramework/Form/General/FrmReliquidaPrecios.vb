Imports FworkHgi
Imports System.Array
Imports System.IO

Public Class FrmReliquidaPrecios
    Dim comando As New Cl_EjecutarSQL
    Dim LECTOR As BindingSource
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    Dim Transaccion As String
    Dim Documento As Long
    Dim FormaReliquida As Byte


    Public Sub New(ByVal PTransaccion As String, ByVal PDocumento As Long)
        InitializeComponent()
        Transaccion = PTransaccion
        Documento = PDocumento
        FormaReliquida = Cl_FuncionesBD.GetEmpresaCampoByte("IntFormaReliquida")
    End Sub

    Private Sub FrmCambioPeriodo_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load



        Cl_FuncionesForms.CentrarForma(Me)
        Try
            LeerDetalle(True)
        Catch
        End Try
    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub





    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            Dim sumaIva As String
            Dim ValorBase As String = String.Empty

            StrSql = "Update " & vbCrLf
            StrSql += "TblProductos" & vbCrLf

            If Cl_FuncionesBD.GetEmpresaCampoByte("IntUsarValorDoc") = 1 Then
                FormaReliquida = 2
            End If

            If Cl_FuncionesBD.GetEmpresaCampoBoolean("IntIncluyeIvaF12") = True And Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion, "IntIvaIncluido") = False Then
                sumaIva = " + (TblDetalleDocumentos.IntValorIva/TblDetalleDocumentos.IntCantidadDoc)"
            Else
                sumaIva = " + 0"
            End If

            Select Case FormaReliquida
                'Costo
                Case 0
                    'StrSql += "SET TblProductos.IntPrecioSug = QrySaldosInv.IntValorFinal*( 1 + (tblproductos.intporcentaje))"
                    If Cl_VariablesGlobales.IntFormaCosteo = 0 Then
                        StrSql += "SET TblProductos.IntPrecioSug = round((QrySaldosInv.IntValorFinal " & sumaIva & ") * (1 + (TblProductos.intporcentaje) )," & Cl_VariablesGlobales.DecimalesPrecio & ")" & vbCrLf
                    Else
                        StrSql += "SET TblProductos.IntPrecioSug = round((QrySaldosInv.IntValorFinal " & sumaIva & ") / (1.0000001 - (TblProductos.intporcentaje)) ," & Cl_VariablesGlobales.DecimalesPrecio & ")" & vbCrLf
                    End If
                'Precio
                Case 1
                    'StrSql += "Set TblProductos.IntPrecioSug = TblDetalleDocumentos.IntValorUnitario *( 1 + (tblproductos.intporcentaje))"
                    If Cl_VariablesGlobales.IntFormaCosteo = 0 Then
                        StrSql += "Set TblProductos.IntPrecioSug = round((TblDetalleDocumentos.IntValorUnitario - (TblDetalleDocumentos.IntValorDescuento/TblDetalleDocumentos.IntCantidadDoc) " & sumaIva & ") * (1 + (TblProductos.intporcentaje) )," & Cl_VariablesGlobales.DecimalesPrecio & ")" & vbCrLf
                    Else
                        StrSql += "Set TblProductos.IntPrecioSug = round((TblDetalleDocumentos.IntValorUnitario - (TblDetalleDocumentos.IntValorDescuento/TblDetalleDocumentos.IntCantidadDoc)" & sumaIva & ") / (1.0000001 - (TblProductos.intporcentaje))," & Cl_VariablesGlobales.DecimalesPrecio & ")" & vbCrLf
                    End If
                'Valor Doc
                Case 2
                    If Cl_VariablesGlobales.IntFormaCosteo = 0 Then
                        StrSql += "Set TblProductos.IntPrecioSug = round(((TblDetalleDocumentos.IntValorTotal/TblDetalleDocumentos.IntCantidadDoc) - (TblDetalleDocumentos.IntValorDescuento/TblDetalleDocumentos.IntCantidadDoc) " & sumaIva & ") * (1 + (TblProductos.intporcentaje) )," & Cl_VariablesGlobales.DecimalesPrecio & ")" & vbCrLf
                    Else
                        StrSql += "Set TblProductos.IntPrecioSug = round(((TblDetalleDocumentos.IntValorTotal/TblDetalleDocumentos.IntCantidadDoc) - (TblDetalleDocumentos.IntValorDescuento / TblDetalleDocumentos.IntCantidadDoc)" & sumaIva & ") / (1.0000001 - (TblProductos.intporcentaje))," & Cl_VariablesGlobales.DecimalesPrecio & ")" & vbCrLf
                    End If
            End Select

            StrSql += StrFrom(False)
            Cl_Funciones.EjecutaInstruccion(StrSql, 1)

            FormaReliquida = Cl_FuncionesBD.GetEmpresaCampoByte("IntFormaReliquida")

            StrSql = "Select " & vbCrLf
            StrSql += "TblProductos.StrIdProducto As Producto" & vbCrLf
            StrSql += ",TblProductos.StrDescripcion As Descripcion" & vbCrLf

            Select Case FormaReliquida
                Case 0
                    'Cuando el costo es 0, no se realiza la suma del Iva, y se lleva 0 al costo en la ventana desplegable
                    StrSql += ",Case When QrySaldosInv.IntValorFinal <> 0 Then" & vbCrLf
                    StrSql += " sum(QrySaldosInv.IntValorFinal " & sumaIva & ")" & vbCrLf
                    StrSql += "Else 0 End As Costo" & vbCrLf

                    StrSql += ",IntPrecio1 As Precio1" & vbCrLf

                    'Cuando el costo es 0, se lleva 0 al precioSugerido en la ventana desplegable
                    StrSql += ",Case When QrySaldosInv.IntValorFinal <> 0 Then" & vbCrLf
                    StrSql += " IntPrecioSug" & vbCrLf
                    StrSql += "Else 0 End As PrecioSug" & vbCrLf

                Case 1
                    StrSql += ",TblDetalleDocumentos.IntValorUnitario As Precio" & vbCrLf
                    StrSql += ",IntPrecio1 As Precio1" & vbCrLf
                    StrSql += ",IntPrecioSug As PrecioSug" & vbCrLf
            End Select


            StrSql += StrFrom(True)

            cmd = New Cl_EjecutarSQL()
            LeerProductosComando(cmd)
            'DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")


            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            'cmd.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual

            With DgrDetalle.GridView1
                .OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False
                .OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False

                '.Columns("Id").Visible = False
                .Columns("Producto").OptionsColumn.AllowFocus = False
                .Columns("Descripcion").OptionsColumn.AllowFocus = False
                Try
                    .Columns("Costo").OptionsColumn.AllowFocus = False
                Catch ex As Exception
                End Try
                Try
                    .Columns("Precio").OptionsColumn.AllowFocus = False
                Catch ex As Exception
                End Try

                .Columns("Precio1").OptionsColumn.AllowFocus = False
                DgrDetalle.Formatogrid(False)

                DgrDetalle.AltoAnchoGrid(2000, 2000, 15)
                DgrDetalle.PonerFormatoColumna("Precio1", Cl_VariablesGlobales.RepFormatoPrecio1)


            End With


            If Foco = True Then
                DgrDetalle.Focus()
            End If
            If Foco = True Then
                DgrDetalle.GridView1.FocusedColumn = DgrDetalle.GridView1.Columns("PrecioSug")
                '    DgrDetalle.GridView1.MoveLast()
                DgrDetalle.Focus()
            End If




        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub


    Private Sub LeerProductosComando(ByRef Cmd As Cl_EjecutarSQL)
        Dim j As Integer
        Dim SqlUpdate As String
        'Dim SqlInsert As String
        'Dim SqlDelete As String
        Dim StrCondicion1 As String
        Cmd.da.UpdateCommand = Cmd.SqlUpdate
        'Cmd.da.DeleteCommand = Cmd.SqlDelete
        'Cmd.da.InsertCommand = Cmd.SqlInsert
        Try

            Dim Param(2) As Cl_VariablesGlobales.Parametro

            Dim CmdTipoD As New Cl_EjecutarSQL(1)
            Param(1).Campo = "Producto"
            Param(2).Campo = "PrecioSug"



            For j = 1 To UBound(Param)
                GetDatosParametro(Param(j))
                Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@" & Param(j).Campo, Param(j).Tipo, Param(j).Tamamo, Param(j).Campo))
                Cmd.SqlInsert.Parameters.Add(New SqlClient.SqlParameter("@" & Param(j).Campo, Param(j).Tipo, Param(j).Tamamo, Param(j).Campo))
                Cmd.SqlDelete.Parameters.Add(New SqlClient.SqlParameter("@" & Param(j).Campo, Param(j).Tipo, Param(j).Tamamo, Param(j).Campo))
            Next

            'Condicion de los comandos
            StrCondicion1 = " Where StrIdProducto=@Producto" & vbCrLf

            'Comando Update
            SqlUpdate = "Update TblProductos " & vbCrLf
            SqlUpdate += "Set IntPrecioSug=@PrecioSug" & vbCrLf

            SqlUpdate = SqlUpdate & StrCondicion1
            Cmd.SqlUpdate.CommandText = SqlUpdate
            Cmd.SqlInsert.CommandText = ""

            'Comando Delete
            Cmd.SqlDelete.CommandText = ""

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Public Sub GetDatosParametro(ByRef PParametro As Cl_VariablesGlobales.Parametro)
        Try


            Select Case PParametro.Campo
                Case "Producto"
                    PParametro.Tipo = SqlDbType.NVarChar
                    PParametro.Tamamo = 50
                Case Else
                    PParametro.Tipo = SqlDbType.Float
                    PParametro.Tamamo = 40

            End Select
        Catch ex As Exception

        End Try
    End Sub


    Private Sub DgrDetalle_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
        cmd.GrabarGridVariasTablas()
    End Sub

    Private Sub CmdGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdReliquidar.Click
        Dim Strsql As String

        Strsql = "Update " & vbCrLf
        Strsql += "TblProductos" & vbCrLf
        Strsql += "Set TblProductos.IntPrecio1 = IntPrecioSug" & vbCrLf
        Strsql += StrFrom(False)
        If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then
            Cl_FuncionesBD.ActualizaPreciosConPrecio1(StrFrom(False))
            Cl_FuncionesForms.MensajeSatisfactorio("Precios Actualizados")
            Me.Close()
        End If





    End Sub
    Private Function StrFrom(ByVal Pagrupa As Boolean) As String
        Dim Strsql As String

        Strsql = "From TblDetalleDocumentos" & vbCrLf
        Strsql += "Inner Join TblProductos On TblDetalleDocumentos.StrProducto = TblProductos.StrIdPRoducto" & vbCrLf
        Strsql += "Inner Join QrySaldosInv On TblProductos.StrIdProducto = QrySaldosInv.StrProducto  And TblDetalleDocumentos.StrLote= QrySaldosInv.StrLote " & vbCrLf
        Strsql += "And TblDetalleDocumentos.IntBodega = QrySaldosInv.IntBodega" & vbCrLf
        Strsql += "Where TblDetalleDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And TblDetalleDocumentos.IntTransaccion = '" & Transaccion & "'" & vbCrLf
        Strsql += "And TblDetalleDocumentos.IntDocumento = " & Documento & vbCrLf
        'Strsql += "And TblDetalleDocumentos.IntBodega = '" & Bodega & "'" & vbCrLf
        Strsql += "And QrySaldosInv.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And QrySaldosInv.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And QrySaldosInv.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        If Pagrupa Then
            Strsql += "group by TblProductos.StrIdProducto" & vbCrLf
            Strsql += ",TblProductos.StrDescripcion" & vbCrLf
            Strsql += ",QrySaldosInv.IntValorFinal " & vbCrLf
            Strsql += ",IntPrecio1 " & vbCrLf
            Strsql += ",IntPrecioSug " & vbCrLf
            If FormaReliquida = 1 Then
                Strsql += ",TblDetalleDocumentos.IntValorUnitario " & vbCrLf
            End If
        End If

            Return Strsql

    End Function

    Private Sub CmdCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCancelar.Click
        Me.Close()
    End Sub
End Class