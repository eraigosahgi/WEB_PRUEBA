Imports FworkHgi
Imports System.IO
Public Class Ctr_IDecreto551
    Private Forma As FrmIDecreto551
    Dim cmd As New Cl_EjecutarSQL

    Sub New(ByVal _forma As FrmIDecreto551)
        Forma = _forma
    End Sub

    Sub cargarInfirmacion()
        Try
            Dim StrSql As String
            Dim Strcondicion As String

            Strcondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
                Case 0
                    Strcondicion += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strcondicion += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Case 1, 2
                    Strcondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
            End Select
            Strcondicion += Cl_FuncionesBD.GetCondCombo(Forma.TblTransaciones, "TblDocumentos.IntTransaccion")
            Strcondicion += Cl_FuncionesBD.GetCondCombo(Forma.TblLinea, "TblProductos.StrLinea")


            StrSql = "SELECT TblEmpresas.StrSeccionalDIAN 'DirecciónSeccional',  " & vbCrLf
            StrSql += "   Case TblTerceros.StrTipoId " & vbCrLf
            StrSql += "         WHEN 'RC' THEN '11' " & vbCrLf
            StrSql += "         WHEN 'TI' THEN '12' " & vbCrLf
            StrSql += "         WHEN 'CC' THEN '13' " & vbCrLf
            StrSql += "         WHEN 'TE' THEN '21' " & vbCrLf
            StrSql += "         WHEN 'CE' THEN '22' " & vbCrLf
            StrSql += "         WHEN 'NI' THEN '31' " & vbCrLf
            StrSql += "         WHEN 'PA' THEN '41' " & vbCrLf
            StrSql += "         WHEN 'DE' THEN '42' " & vbCrLf
            StrSql += "         WHEN 'PE' THEN '42' " & vbCrLf
            StrSql += "         WHEN 'DI' THEN '43' " & vbCrLf
            StrSql += "         Else TblTerceros.StrTipoId End  As 'TipoIdentificación' " & vbCrLf
            StrSql += "     ,TblTerceros.StrIdTercero Identificacion " & vbCrLf
            StrSql += "     ,tblterceros.StrNombre 'Nombre/RS' " & vbCrLf
            StrSql += "     , TblProductos.StrCodAlterno  Bien " & vbCrLf
            StrSql += "     , detalle.StrUnidad UnidadComercial " & vbCrLf
            StrSql += "     , detalle.IntDocumento Factura " & vbCrLf
            StrSql += "     , TblDocumentos.DatFecha Fecha " & vbCrLf
            StrSql += "     , detalle.IntCantidadDoc Cantidad " & vbCrLf
            StrSql += "     ,detalle.IntValorTotal VrTotal " & vbCrLf
            StrSql += " FROM TblDetalleDocumentos detalle " & vbCrLf
            StrSql += " INNER JOIN TblProductos ON detalle.StrProducto= TblProductos.StrIdProducto " & vbCrLf
            StrSql += " INNER Join  TblEmpresas ON TblEmpresas.IntIdEmpresa = detalle.IntEmpresa " & vbCrLf
            StrSql += "INNER JOIN  TblDocumentos ON detalle.IntEmpresa = TblDocumentos.IntEmpresa AND detalle.IntTransaccion = TblDocumentos.IntTransaccion  " & vbCrLf
            StrSql += "                       AND detalle.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
            StrSql += "INNER JOIN  TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero " & vbCrLf
            StrSql += Strcondicion


            Forma.DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            Forma.DgrDetalle.Formatogrid(False)
            With Forma.DgrDetalle.GridView1
                .Columns("Nombre/RS").Width = 200
                .Columns("identificacion").Width = 90
            End With

        Catch ex As Exception

        End Try


    End Sub


    Sub Exportar()
        Dim opc As New DevExpress.XtraPrinting.XlsExportOptions
        opc.SheetName = "REPORTE_DIAN"
        opc.ShowGridLines = False


        Try



            Dim dialogo As New SaveFileDialog()
            dialogo.Filter = "Archivos Excel(*.xls)|*.xls"
            dialogo.ShowDialog()
            If dialogo.FileName <> "" Then
                Forma.DgrDetalle.GridView1.ExportToXls(dialogo.FileName, opc)
                If Cl_FuncionesForms.MensajeInterrogacion("Los datos se exportarón satisfactoriamente a:" & dialogo.FileName & " desea abrirlo?", False) = DialogResult.Yes Then
                    Cl_FuncionesArchivos.AbrirArchivo(dialogo.FileName)
                End If
            End If
        Catch ex As Exception

        End Try

    End Sub
End Class
