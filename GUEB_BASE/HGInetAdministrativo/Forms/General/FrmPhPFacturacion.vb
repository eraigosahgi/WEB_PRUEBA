Imports FworkHgi
Imports System.Array
Imports System.IO

Public Class FrmPhPFacturacion
    'Dim comando As New Cl_EjecutarSQL
    'Dim LECTOR As BindingSource
    Dim Strsql1 As String
    Dim cmd As New Cl_EjecutarSQL



    Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)
        With Coeficiente.Properties
            .DisplayMember = "Descripcion"
            .ValueMember = "Codigo"
            .DataSource = Cl_Funciones.GetDatosFijos("Coeficiente")
            .PopulateColumns()
        End With


    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try

            Dim StrSql As String
            StrSql = "Select StrProducto as Producto" & vbCrLf
            StrSql += ",StrLocal as Inmueble" & vbCrLf
            StrSql += ",StrSerie as Serie" & vbCrLf
            StrSql += ",StrTercero as Tercero" & vbCrLf
            StrSql += ",StrSucursal as Sucursal" & vbCrLf
            StrSql += ",StrCCosto as CCosto" & vbCrLf
            StrSql += ",StrSubCCosto as SubCCosto" & vbCrLf
            StrSql += ",IntCantidad as Cantidad" & vbCrLf
            StrSql += ",IntValor as Valor" & vbCrLf
            StrSql = StrSql & ",IntDescuento as Dcto"
            StrSql += ",Grupo as Grupo" & vbCrLf
            StrSql += ",Tipo as TipoFra" & vbCrLf
            StrSql += ",DatFechaInicial as FechaInicial" & vbCrLf
            StrSql += ",DatFechaFinal as FechaFinal" & vbCrLf
            StrSql += ",StrDetalle as Detalle" & vbCrLf
            StrSql += "From TblFacturaSerie " & vbCrLf
            StrSql += "Where StrProducto = '" & Producto.TxtClave.Text & "'" & vbCrLf
            StrSql += "order by StrLocal" & vbCrLf

            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            cmd.ds.Tables(0).Columns("Producto").DefaultValue = Producto.TxtClave.Text
            cmd.ds.Tables(0).Columns("Serie").DefaultValue = "0"
            DgrDetalle.GridView1.Columns("Producto").Visible = False
            DgrDetalle.GridView1.Columns("Inmueble").Tag = "TblLocales"
            DgrDetalle.GridView1.Columns("Tercero").Tag = "TblTerceros"
            DgrDetalle.GridView1.Columns("Sucursal").Tag = "TblSucursales"
            DgrDetalle.GridView1.Columns("CCosto").Tag = "TblCCosto"
            DgrDetalle.GridView1.Columns("SubCCosto").Tag = "TblSubCCosto"
            DgrDetalle.Formatogrid(False)
            DgrDetalle.PonerTotalGrid("Cantidad", 1)
            DgrDetalle.GridView1.Columns("Serie").Width = 40
            DgrDetalle.GridView1.Columns("TipoFra").Width = 50
            DgrDetalle.GridView1.Columns("Detalle").Width = 220
            DgrDetalle.AltoAnchoGrid(1070, 780, 11)
            DgrDetalle.GridView1.Columns("Cantidad").DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoCantidadPH
            If Foco = True Then
                DgrDetalle.Focus()
            End If
            DgrDetalle.PonerFormatoColumna("Dcto", Cl_VariablesGlobales.RepFormatoPorcentaje2)


        Catch ex As Exception

            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub



    Private Sub Producto_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Producto.Load

    End Sub

    Private Sub Producto_TeclaEnter(ByVal Sender As Object) Handles Producto.TeclaEnter
        LeerDetalle(True)
    End Sub

    Private Sub Crear()
        Dim StrSql As String
        Dim VCoef As String = ""
        Select Case Coeficiente.EditValue
            Case 0
                VCoef = Me.TxtBase.Text
            Case 1
                VCoef = "IntCoef1 "
            Case 2
                VCoef = "IntCoef2 "
            Case 3
                VCoef = "IntCoef3 "
            Case 4
                VCoef = "IntCoef4 "
            Case 5
                VCoef = "IntCoef5 "
            Case 11
                VCoef = "IntArea1"

        End Select

        Strsql = "insert into TblFacturaSerie(StrTercero,StrProducto,StrLocal,IntCantidad,IntValor,Tipo,Grupo,DatFechaInicial,DatFechaFinal)"
        Strsql += "Select StrPropietario" & vbCrLf
        Strsql += ",'" & Producto.TxtClave.Text & "'" & vbCrLf
        Strsql += ",StrIdLocal" & vbCrLf
        Strsql += "," & VCoef & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += "," & Tipo.Text & vbCrLf
        Strsql += "," & TxtGrupo.Text & vbCrLf
        Strsql += ",'" & DatFechaI.Text & "'" & vbCrLf
        Strsql += ",'" & DatFechaF.Text & "'" & vbCrLf
        Strsql += "From TblLocales"
        If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Generado")
        End If
    End Sub

    Private Sub BtnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnEliminar.Click
        Eliminar()
    End Sub
    Private Sub Eliminar()
        Dim StrSql As String
        StrSql = "Delete From TblFacturaSerie" & vbCrLf
        StrSql += "Where StrProducto = '" & Producto.TxtClave.Text & "'" & vbCrLf
        If Cl_FuncionesForms.MensajeInterrogacion("Esta seguro de eliminar ?", False) = DialogResult.Yes Then
            Cl_Funciones.EjecutaInstruccion(StrSql, 1)
            LeerDetalle(True)
        End If
    End Sub
    Private Sub Actualizar()
        Dim StrSql As String
        Dim IntPorcentaje As Double
        Dim Actualiza As Boolean

        Try
            Dim frm As New FrmSeleccionTexto("Porcentaje", "Actualizaciòn del Valor en Porcentaje ", HgiText.TipoDatos.Porcentaje2, IntPorcentaje)
            Dim resp As DialogResult = frm.ShowDialog

            If resp = DialogResult.OK Then
                IntPorcentaje = frm.StrTexto
                IntPorcentaje = IntPorcentaje + 1
                Actualiza = True
                StrSql = "Update TblFacturaSerie" & vbCrLf
                StrSql += "Set IntValor = IntValor * " & IntPorcentaje & vbCrLf
                StrSql += "From TblFacturaSerie" & vbCrLf
                StrSql += " Where StrProducto = '" & Producto.TxtClave.Text & "'" & vbCrLf
                If Cl_FuncionesForms.MensajeInterrogacion("Esta seguro de Actualizar el Valor?", False) = DialogResult.Yes Then
                    Cl_Funciones.EjecutaInstruccion(StrSql, 1)
                    LeerDetalle(True)
                End If
            Else
                IntPorcentaje = 0
                Actualiza = True
            End If


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try



    End Sub

    Private Sub Duplicar()
        Dim StrSql As String
        Strsql = "insert into TblFacturaSerie(StrTercero,StrProducto,StrLocal,IntCantidad,IntValor,Grupo,Tipo,DatFechaInicial,DatfechaFinal)"
        Strsql = Strsql & " Select StrTercero,'" & ProductoAux.TxtClave.Text & "',StrLocal,IntCantidad,IntValor,Grupo,Tipo,DatFechaInicial,DatfechaFinal"
        Strsql = Strsql & " From TblFacturaSerie"
        Strsql = Strsql & " Where StrProducto = '" & Producto.TxtClave.Text & "'"
        If Cl_Funciones.EjecutaInstruccion(Strsql, 1) = "OK" Then
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Generado")
        End If

    End Sub

    Private Sub BtnCrear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCrear.Click
        GrCrear.Visible = True
        BtnCancelar.Visible = True
        CmdGenerar.Visible = True
        CmdGenerar.Text = "Crear"



    End Sub

    Private Sub CmdGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGenerar.Click

        Select Case CmdGenerar.Text
            Case "Crear"
                Crear()

            Case "Duplicar"
                Duplicar()

            Case Else

        End Select
        LeerDetalle(True)
        ocultar()

    End Sub

    Private Sub BtnDuplicar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnDuplicar.Click
        GrDuplicar.Visible = True

        BtnCancelar.Visible = True
        CmdGenerar.Visible = True
        CmdGenerar.Text = "Duplicar"
    End Sub

    Private Sub BtnCancelar_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCancelar.Click
        ocultar()
    End Sub
    Private Sub ocultar()
        GrDuplicar.Visible = False
        GrCrear.Visible = False
        BtnCancelar.Visible = False
        CmdGenerar.Visible = False
    End Sub

    Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
        Try

            cmd.GrabarGrid()
        Catch ex As Exception

        End Try
        Try


            With DgrDetalle.GridView1
                TblTercero.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Tercero")
                TblInmueble.TxtClave.Text = .GetRowCellValue(.FocusedRowHandle, "Inmueble")
            End With
        Catch ex As Exception

        End Try
    End Sub

    'Private Sub GuardarFacturacion()

    '    Dim str As String
    '    Try
    '        If cmd.ds.HasChanges Then
    '            str = cmd.ActualizarDatosDataSet(cmd.ds, "TB1")
    '            If str = "OK" Then
    '            Else
    '                Cl_FuncionesForms.MensajeCritico( str)
    '            End If
    '        End If
    '    Catch ex As Exception
    '    End Try

    'End Sub

    Private Sub DgrDetalle_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DgrDetalle.Click

    End Sub

    Private Sub CmdActualizaValor_Click(sender As Object, e As EventArgs) Handles CmdActualizaValor.Click
        Actualizar()

    End Sub
End Class