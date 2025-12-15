Imports FworkHgi
Imports System.IO
Public Class Ctr_IReporteDocumentos
    Private Forma As FrmIReporteDocumentos
    Dim cmd As New Cl_EjecutarSQL

    Sub New(ByVal _forma As FrmIReporteDocumentos)
        Forma = _forma
    End Sub

    Sub cargarInformacion()
        Try
            Dim StrSql As String
            Dim Strcondicion As String

            Strcondicion = " Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strcondicion = " AND TblDocumentos.IntTransaccion <> '0'" & vbCrLf
            Strcondicion += Cl_FuncionesBD.GetCondCombo(Forma.TblTransaccion, "TblDocumentos.IntTransaccion") & vbCrLf
            Strcondicion += Cl_FuncionesBD.GetCondCombo(Forma.TblTerceros, "TblTerceros.StrIdTercero") & vbCrLf
            Strcondicion += Cl_FuncionesBD.GetCondCombo(Forma.TblVendedores, "TblDocumentos.StrDVendedor") & vbCrLf
            Strcondicion += Cl_FuncionesBD.GetCondCombo(Forma.TblCiudades, "TblTerceros.StrCiudad") & vbCrLf
            Strcondicion += Cl_FuncionesBD.GetCondCombo(Forma.TblBodegas, "TblDocumentos.IntBodega") & vbCrLf
            Strcondicion += Cl_FuncionesBD.GetCondCombo(Forma.TblGrupos, "TblProductos.StrGrupo") & vbCrLf
            Strcondicion += Cl_FuncionesBD.GetCondCombo(Forma.TblLineas, "TblProductos.StrLinea") & vbCrLf
            Strcondicion += Cl_FuncionesBD.GetCondCombo(Forma.TblProductos, "TblDetalleDocumentos.StrProducto") & vbCrLf




            Select Case Forma.Intervalo.OptIntervalo.SelectedIndex
                Case 0
                    Strcondicion += " And TblDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
                    Strcondicion += " And TblDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
                Case 1, 2
                    Strcondicion += " And cast(left(TblDocumentos.DatFecha,11) as datetime) BETWEEN '" & Forma.Intervalo.FechaI.Text & "' AND '" & Forma.Intervalo.FechaF.Text & "'" & vbCrLf
            End Select


            'CrearVista(Fecha.Year, Fecha.Month, i, Strcondicion, Forma.TblLinea.TxtClave.Text)


            StrSql = "SELECT TblDocumentos.IntTransaccion AS Transaccion,
                             TblDocumentos.IntDocumento AS Documento,
                             TblDocumentos.IntPedido as NºPedido,
                             TblDocumentos.StrTercero AS Tercero,
                             TblTerceros.StrNombre AS Nombre,
                             TblDocumentos.DatFecha AS Fecha, 
                             TblDocumentos.IntDocRef AS DocRef,
                             TblDetalleDocumentos.StrProducto AS Producto,
                             TblProductos.StrDescripcion AS ProductoDes,
                             TblDetalleDocumentos.IntValorUnitario as ValorUnitario,
                             TblDetalleDocumentos.IntCantidad AS Cantidad,
                             TblDetalleDocumentos.IntValorTotal as SubTotalP,
							 TblDetalleDocumentos.IntValorIva as IVA,
							 TblDetalleDocumentos.IntValorTotal + TblDetalleDocumentos.IntValorIva as Total,
                             TblDetalleDocumentos.StrLote AS Lote, 
                             TblLotes.DatVencimiento AS FechVenceLote,
                             TblProductos.StrParam1 Parametro1,
							 TblVendedores.StrIdVendedor as Vendedor,
							 TblVendedores.StrNombre as NombreVendedor,
							 TblDetalleDocumentos.StrVinculado as Dependencia,
							 TblVinculados.StrNombre as DescripciónDependencia,
                             TblDetalleDocumentos.StrDescripcion1 as Detalle
                        FROM TblDocumentos
                        INNER JOIN TblDetalleDocumentos ON TblDocumentos.IntEmpresa = TblDetalleDocumentos.IntEmpresa AND TblDocumentos.IntTransaccion = TblDetalleDocumentos.IntTransaccion AND 
                                   TblDocumentos.IntDocumento = TblDetalleDocumentos.IntDocumento
                        INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero
                        INNER JOIN  TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdProducto
                        INNER JOIN  TblLotes ON TblDetalleDocumentos.StrProducto = TblLotes.StrProducto AND TblDetalleDocumentos.StrLote = TblLotes.StrLote AND TblDetalleDocumentos.StrTalla = TblLotes.StrTalla AND 
                                    TblDetalleDocumentos.StrColor = TblLotes.StrColor  
                        INNER JOIN  TblVinculados ON TblDetalleDocumentos.StrVinculado = TblVinculados.IntIdVinculado AND
                                    TblDocumentos.StrTercero = TblVinculados.StrTercero  
                        INNER JOIN  TblVendedores ON TblDocumentos.StrDVendedor = TblVendedores.StrIdVendedor" & vbCrLf
            StrSql += Strcondicion
            StrSql += "ORDER BY tbldocumentos.datfecha"

            Forma.DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            Forma.DgrDetalle.Formatogrid(True)
            With Forma.DgrDetalle.GridView1
                '.BestFitColumns()
            End With

        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try


    End Sub


    Sub Exportar()
        Dim opc As New DevExpress.XtraPrinting.XlsExportOptions
        opc.SheetName = "Reporte"
        opc.ShowGridLines = False


        Try



            Dim dialogo As New SaveFileDialog()
            dialogo.Filter = "Archivos Excel(*.xls)|*.xls"
            dialogo.ShowDialog()
            If dialogo.FileName <> "" Then
                Forma.DgrDetalle.GridView1.ExportToXlsx(dialogo.FileName)
                If Cl_FuncionesForms.MensajeInterrogacion("Los datos se exportarón satisfactoriamente a:" & dialogo.FileName & " desea abrirlo?", False) = DialogResult.Yes Then
                    Cl_FuncionesArchivos.AbrirArchivo(dialogo.FileName)
                End If
            End If
        Catch ex As Exception

        End Try

    End Sub



    
End Class


