Imports FworkHgi
Imports System.Array
Imports System.IO
Imports HGInetControladores
Imports HGIFe

Public Class FrmValorNetoR
    Public Funciones As New Cl_Funciones(Me)
    Dim FuncionesBD As New Cl_FuncionesBD(Me)
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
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



    Private Sub Frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        ControlesActivar(0).pcontrol = Me.CmdEliminar
        ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Eliminar
        ControlesActivar(1).pcontrol = Me.BtnCargar
        ControlesActivar(1).popcion = Cl_Versiones.AccionFrm.Editar

        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1
                StrOpcion = "10222"

            Case 4
                StrOpcion = "40222"

            Case Else
                StrOpcion = "10222"


        End Select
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
            StrSql += ",IntValorNeto as ValorNeto" & vbCrLf
            StrSql += "From TblValorNetoR" & vbCrLf
            StrSql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            StrSql += "And IntBodega = '" & TblBodega.TxtClave.Text & "'" & vbCrLf


            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            cmd.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            cmd.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
            cmd.ds.Tables("TB1").Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
            cmd.ds.Tables("TB1").Columns("Bodega").DefaultValue = TblBodega.TxtClave.Text
            cmd.ds.Tables("TB1").Columns("Lote").DefaultValue = 0
            With DgrDetalle.GridView1
                .Columns("Empresa").Visible = False
                .Columns("Ano").Visible = False
                .Columns("Periodo").Visible = False
                .Columns("Bodega").Visible = False
                .Columns("Lote").Visible = Cl_VariablesGlobales.SaldoXLote
                .Columns("Lote").Tag = "QryLotes"
                .Columns("Producto").Tag = "TblProductos"
                DgrDetalle.SetOpcionesDocumento()
                DgrDetalle.Formatogrid(False)
                .BestFitColumns()

                '.Columns("Valor").Width = 100
                '.Columns("Detalle").Width = 250

                DgrDetalle.AltoAnchoGrid(2000, 2000, 15)
                DgrDetalle.PonerFormatoColumna("ValorNeto", Cl_VariablesGlobales.RePFormatoValorDet)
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
        
        Strsql = "INSERT INTO TblValorNetoR ( IntEmpresa,IntAno, IntPeriodo,  IntBodega, StrProducto,StrLote, IntValorNeto )" & vbCrLf
        Strsql += "Select IntEmpresa,IntAno, IntPeriodo,  IntBodega, StrProducto,strlote, Sum(IntValorFinal)" & vbCrLf
        Strsql += "FROM QrySaldosInv" & vbCrLf
        Strsql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Strsql += "And IntBodega = '" & TblBodega.TxtClave.Text & "'" & vbCrLf
        Strsql += "Group by IntEmpresa,IntAno, IntPeriodo,  IntBodega, StrProducto,strlote" & vbCrLf


            
        'Strsql += "WHERE TblProductos.IntKardex=1"
        'Strsql += "And TblProductos.IntVigente=1"

        Call Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        LeerDetalle(True)

    End Sub

    Private Sub CmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEliminar.Click
        Strsql = "Delete  FROM TblValorNetoR" & vbCrLf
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

        Catch ex As Exception

        End Try
    End Sub
    
    

    Private Sub CmdImportar_Click(sender As Object, e As EventArgs) Handles CmdImportar.Click
        Funciones.LeerDeExcel("TblValorNetoR", TblBodega.TxtClave.Text, 0, 0, True)
        LeerDetalle(True)
    End Sub

    Private Sub PanelPpal_Paint(sender As Object, e As PaintEventArgs) Handles PanelPpal.Paint

    End Sub

    Private Sub CmdProceso_Click(sender As Object, e As EventArgs) Handles CmdProceso.Click
        Proceso()
    End Sub
    Private Sub Proceso()

        If CreaDocumentos() Then
            Cl_Funciones.IniciarBarrarProgreso("Ejecutando Proceso", True, False)
            ProcesaDetalle()
            Cl_FuncionesDoc.TotalizaDocumento(TblTransaccionEntrada.TxtClave.Text, TxtDocEntrada.EditValue, 0, 0, 1, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)
            Cl_FuncionesDoc.TotalizaDocumento(TblTransaccionSalida.TxtClave.Text, TxtDocSalida.EditValue, 0, 0, 1, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)

            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Realizado")

        End If
        


    End Sub

    Private Function CreaDocumentos() As Boolean

        Dim Fecha As Date
        Dim Bodega As String
        Dim Tercero As String
        Dim Observaciones As String
        Dim Msg As String = ""
        Observaciones = "Generado por proceo VNR"
        Bodega = Me.TblBodega.TxtClave.Text
        Tercero = Cl_FuncionesBD.GetEmpresaCampoString("StrNit")
        If Len(Cl_FuncionesBD.GetTerceroCampoString(Tercero, "StrIdTercero")) = 0 Then
            Cl_FuncionesForms.MensajeCritico("El Nit de la Empresa " & Tercero & " No esta creado como tercero")
            Return False



        End If
        Fecha = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaFinal")

        Cl_FuncionesBD.CreaDocumento(1, Msg, TblTransaccionEntrada.TxtClave.Text, TxtDocEntrada.EditValue, Fecha, Fecha, "1", "0", 0, 0, Tercero, 0, 0, 0, 0, 0, 0, 0, "0", "0", "0", "0", 0, "0", "0", Bodega, "0", 0, 1, 1, 1, Observaciones, "0", Fecha, Fecha, "0", "0", "0", "0", 0, Fecha, 0, "0", 0, 0, 0, 0, 0, 0, Cl_VariablesGlobales.NroEstacion, 0, 0, 0, 0, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, "0", Date.Now)



        Fecha = Cl_FuncionesFecha.SumaFecha(Fecha, DateInterval.Day, -1)
        Cl_FuncionesBD.CreaDocumento(1, Msg, TblTransaccionSalida.TxtClave.Text, TxtDocSalida.EditValue, Fecha, Fecha, "1", "0", 0, 0, Tercero, 0, 0, 0, 0, 0, 0, 0, "0", "0", "0", "0", 0, "0", "0", Bodega, "0", 0, 1, 1, 1, Observaciones, "0", Fecha, Fecha, "0", "0", "0", "0", 0, Fecha, 0, "0", 0, 0, 0, 0, 0, 0, Cl_VariablesGlobales.NroEstacion, 0, 0, 0, 0, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, "0", Date.Now)
        Return True


    End Function
    Private Sub ProcesaDetalle()
        Dim Producto As String
        Dim Lote As String
        Dim Cantidad As Double
        Dim Costo As Double
        Dim VrNeto As Double
        Strsql = "SELECT QrySaldosInv.StrProducto as Producto" & vbCrLf
        Strsql += ",QrySaldosInv.StrLote as Lote" & vbCrLf
        Strsql += ",QrySaldosInv.IntCantidadFinal as Cantidad" & vbCrLf
        Strsql += ",QrySaldosInv.IntValorFinal as Costo" & vbCrLf
        Strsql += ",TblValorNetoR.IntValorNeto as ValorNeto" & vbCrLf
        Strsql += "FROM QrySaldosInv" & vbCrLf
        Strsql += "INNER JOIN TblValorNetoR ON QrySaldosInv.IntEmpresa = TblValorNetoR.IntEmpresa" & vbCrLf
        Strsql += "And QrySaldosInv.IntAno = TblValorNetoR.IntAno" & vbCrLf
        Strsql += "And QrySaldosInv.IntPeriodo = TblValorNetoR.IntPeriodo" & vbCrLf
        Strsql += "And QrySaldosInv.StrProducto = TblValorNetoR.StrProducto" & vbCrLf
        Strsql += "And QrySaldosInv.IntBodega = TblValorNetoR.IntBodega" & vbCrLf
        Strsql += "And QrySaldosInv.StrLote = TblValorNetoR.StrLote" & vbCrLf
        Strsql += "WHERE QrySaldosInv.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And QrySaldosInv.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And QrySaldosInv.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Strsql += "And QrySaldosInv.IntBodega = '" & TblBodega.TxtClave.Text & "'" & vbCrLf


        Dim Cmd As Cl_EjecutarSQL
        Dim Lector As DataTable

        Cmd = New Cl_EjecutarSQL(1)
        Lector = New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
        Dim J As Integer


        For J = 0 To Lector.Rows.Count - 1
            Try


                Producto = Lector.Rows(J)("Producto")
                Lote = Lector.Rows(J)("Lote")
                Cantidad = Lector.Rows(J)("Cantidad")
                Costo = Lector.Rows(J)("Costo")
                VrNeto = Lector.Rows(J)("ValorNeto")
                CreaDetalle(1, Producto, Lote, Cantidad, Costo)
                CreaDetalle(2, Producto, Lote, Cantidad, VrNeto)



            Catch ex As Exception

            End Try

        Next J

        'Cl_FuncionesBD.TblDetalleDocumentosInsertar1(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)

    End Sub
    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="PTipo">1:Salida 2:Entrada</param>
    ''' <param name="PProducto"></param>
    ''' <param name="Plote"></param>
    ''' <param name="PCantidad"></param>
    ''' <param name="PValor"></param>
    ''' <remarks></remarks>
    Private Sub CreaDetalle(PTipo As Byte, PProducto As String, Plote As String, PCantidad As Double, PValor As Double)
        Dim Msg As String = ""
        Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual
        Select Case PTipo
            Case 1
                Strsql += ",'" & TblTransaccionSalida.TxtClave.Text & "'" & vbCrLf
                Strsql += ", " & CLng(TxtDocSalida.Text) & vbCrLf

            Case 2
                Strsql += ",'" & TblTransaccionEntrada.TxtClave.Text & "'" & vbCrLf
                Strsql += ", " & CLng(TxtDocEntrada.Text) & vbCrLf
        End Select
        Strsql += ",'" & PProducto & "'" & vbCrLf
        Strsql += ",'" & Plote & "'" & vbCrLf
        Strsql += ",'0'" & vbCrLf
        Strsql += ",'0'" & vbCrLf
        Strsql += ",'" & TblBodega.TxtClave.Text & "'" & vbCrLf
        Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Strsql += ",'0' " & vbCrLf
		Strsql += ",'0' " & vbCrLf
        Strsql += "," & PCantidad & vbCrLf
        Strsql += "," & PCantidad & vbCrLf
        Strsql += ",'" & Cl_FuncionesBD.GetProductoCampoString(PProducto, "StrUnidad") & "'" & vbCrLf
        Strsql += ",1" & vbCrLf
        Strsql += "," & PValor & vbCrLf
        Strsql += "," & PCantidad * PValor & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += ",0" & vbCrLf
        'Strsql += "," & PValor & vbCrLf
        Strsql += "," & PCantidad * PValor & vbCrLf
		Strsql += ",0" & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += ",'0'" & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += ",0" & vbCrLf
        Strsql += ",'" & Date.Now & "'" & vbCrLf
        Strsql += ",'" & Date.Now & "'" & vbCrLf
        Strsql += ",'0'" & vbCrLf
        Strsql += ",'0'" & vbCrLf
        Strsql += ",'0'" & vbCrLf
        Strsql += ",'0'" & vbCrLf
        Strsql += ",'0'" & vbCrLf
        Strsql += ",'0'" & vbCrLf
        Strsql += ",'0'" & vbCrLf
        Strsql += ",'0'" & vbCrLf
	    Strsql += ",'0'" & vbCrLf
        Strsql += ",'0'" & vbCrLf
        Strsql += ",'0'" & vbCrLf
		Strsql += ",'0'" & vbCrLf
		Cl_FuncionesBD.TblDetalleDocumentosInsertar(Strsql, 1, Msg, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0)

	End Sub

    'Private Sub XProceso()
    '    Dim Fecha As Date
    '    Dim Bodega As String
    '    Dim Tercero As String
    '    Dim Observaciones As String
    '    Observaciones = "Generado por proceo VNR"
    '    Bodega = Me.TblBodega.TxtClave.Text
    '    Tercero = Cl_FuncionesBD.GetEmpresaCampoString("StrNit")
    '    Fecha = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaFinal")

    '    'Cl_FuncionesBD.CreaDocumento1(1, PTransaccionS, PDocumento, PdatFecha, PdatVence, PintDocRef, 0, PstrTercero, PstrVinculado, PstrVendedor, 0, PstrReferencia, PstrReferencia1, PstrReferencia2, PstrReferencia3, "0", "0", "0", PstrTerceroAux, "0", PIntBodega, 0, 1, PintCuotas, PIntIntervaloCuotas, PStrObservaciones, PStrLocal, PDatFecha1, PDatFecha2, PstrClase, "0", "0", PIntPorDescuentoFin, PDatFeclDescuentoFin, PIntTipoDoc, "0", PintRetFte, PintRetIva, PBytTotalesManual, PIntPorDescuento, PIntFlete, Cl_VariablesGlobales.NroEstacion, 0, 0, 0, 0)

    '    Cl_FuncionesBD.CreaDocumento(1, TblTransaccionSalida.TxtClave.Text, TxtDocSalida.EditValue, Fecha, Fecha, 0, 0, Tercero, 0, 0, 0, 0, 0, 0, 0, "0", "0", "0", 0, "0", Bodega, 0, 1, 1, 1, Observaciones, "0", Fecha, Fecha, "0", "0", "0", 0, Fecha, 0, "0", 0, 0, 0, 0, 0, Cl_VariablesGlobales.NroEstacion, 0, 0, 0, 0)

    '    Fecha = Cl_FuncionesFecha.SumaFecha(Fecha, DateInterval.Day, -1)
    '    Cl_FuncionesBD.CreaDocumento(1, TblTransaccionEntrada.TxtClave.Text, TxtDocEntrada.EditValue, Fecha, Fecha, 0, 0, Tercero, 0, 0, 0, 0, 0, 0, 0, "0", "0", "0", 0, "0", Bodega, 0, 1, 1, 1, Observaciones, "0", Fecha, Fecha, "0", "0", "0", 0, Fecha, 0, "0", 0, 0, 0, 0, 0, Cl_VariablesGlobales.NroEstacion, 0, 0, 0, 0)



    '    Strsql = "SELECT TblFisicoInf.IntEmpresa"
    '    Strsql += ",'" & TblTransaccion.TxtClave.Text & "'" & vbCrLf
    '    Strsql += ", " & CLng(TxtDocumento.Text) & vbCrLf
    '    Strsql += ",TblFisicoInf.StrProducto" & vbCrLf
    '    Strsql += ",TblFisicoInf.StrLote" & vbCrLf
    '    Strsql += ",'" & TblBodega.TxtClave.Text & "'" & vbCrLf
    '    Strsql += ",'0'" & vbCrLf
    '    Strsql += ",'0'" & vbCrLf
    '    Strsql += ",abs(TblFisicoInf.IntDiferencia)" & vbCrLf
    '    Strsql += ",abs(TblFisicoInf.IntDiferencia)" & vbCrLf
    '    Strsql += ",TblProductos.strunidad" & vbCrLf
    '    Strsql += ",1" & vbCrLf
    '    Strsql += ",TblFisicoInf.IntCosto" & vbCrLf
    '    Strsql += ",abs(TblFisicoInf.IntDiferencia) * TblFisicoInf.IntCosto" & vbCrLf
    '    Strsql += ",0" & vbCrLf
    '    Strsql += ",0" & vbCrLf
    '    Strsql += ",0" & vbCrLf
    '    Strsql += ",0" & vbCrLf
    '    Strsql += ",TblFisicoInf.IntCosto" & vbCrLf
    '    Strsql += ",0" & vbCrLf
    '    Strsql += ",'0'" & vbCrLf
    '    Strsql += ",0" & vbCrLf
    '    Strsql += ",0" & vbCrLf
    '    Strsql += ",0" & vbCrLf
    '    Strsql += ",0" & vbCrLf
    '    Strsql += ",0" & vbCrLf
    '    Strsql += ",0" & vbCrLf
    '    Strsql += ",'" & Date.Now & "'" & vbCrLf
    '    Strsql += ",'" & Date.Now & "'" & vbCrLf
    '    Strsql += ",'0'" & vbCrLf
    '    Strsql += ",'0'" & vbCrLf
    '    Strsql += ",'0'" & vbCrLf
    '    Strsql += ",'0'" & vbCrLf
    '    Strsql += ",'0'" & vbCrLf
    '    Strsql += ",'0'" & vbCrLf
    '    Strsql += ",'0'" & vbCrLf
    '    Strsql += ",'0'" & vbCrLf
    '    Strsql += "FROM TblFisicoInf" & vbCrLf
    '    Strsql += "INNER JOIN TblProductos ON TblFisicoInf.StrProducto = TblProductos.StrIdProducto" & vbCrLf
    '    Strsql += "WHERE TblFisicoInf.IntBodega = '" & TblBodega.TxtClave.Text & "'" & vbCrLf
    '    If Cl_FuncionesBD.GetTransaccionCampoByte(TblTransaccion.TxtClave.Text, "IntTipoTransaccion") = 1 Then
    '        Strsql += "and TblFisicoInf.IntDiferencia > 0" & vbCrLf
    '    Else
    '        Strsql += "and TblFisicoInf.IntDiferencia < 0" & vbCrLf
    '    End If
    '    'Call Cl_Funciones.EjecutaInstruccion(StrSql, 1)
    '    Cl_FuncionesBD.TblDetalleDocumentosInsertar1(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)
    '    CtrlForma.LeerDocumento(TblTransaccion.TxtClave.Text, CLng(TxtDocumento.Text), True)

    'End Sub

    Private Sub TblTransaccionSalida_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles TblTransaccionSalida.Validating
        TxtDocSalida.EditValue = Cl_FuncionesBD.GetDocumentoConsecutivo(TblTransaccionSalida.TxtClave.Text) + 1
    End Sub

    Private Sub TblTransaccionEntrada_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles TblTransaccionEntrada.Validating
        TxtDocEntrada.EditValue = Cl_FuncionesBD.GetDocumentoConsecutivo(TblTransaccionEntrada.TxtClave.Text) + 1
    End Sub
End Class