Imports FworkHgi
Imports System.Array
Imports System.IO
Imports HGInetControladores
Imports HGIFe

Public Class FrmEdi
    Dim FuncionesBd As New Cl_FuncionesBD(Me)

    Dim Strsql As String
    Dim DatFecha As Date
    Dim StrTexto As String
    Dim IntDocumento As String
    Dim IntValor As Double
    Dim StrDetalle As String
    Dim IntConsecutivo As Integer = 0
    Dim IntTipo As Integer = 0

    Dim PosFecha As Byte = 0
    Dim PosDocumento As Byte = 0
    Dim PosValor As Byte = 0
    Dim PosDetalle As Byte = 0
    Dim PosTipo As Byte = 0
    Dim PosCD As Byte = 0
    Dim Campo As String = ""
    Dim cmd1 As New Cl_EjecutarSQL(1)
    Dim cmdD As New Cl_EjecutarSQL(1)
    Dim LECTOR As New BindingSource


    Dim PbytGrabe As Byte
    Dim PbytTieneDatos As Byte
    Dim DatFechaOrden1 As Date
    Dim DatFechaEntregaMin As Date
    Dim DatFechaEntregaMax As Date
    Dim Hora As String
    Dim Orden As String
    Dim CLIENTEBY As String ' Empresa Compradora
    Dim CLIENTESN As String ' Punto de Venta que Compra
    Dim CLIENTESG As String ' Seccion que Compra
    Dim CLIENTESU As String ' Empresa Proveedora
    Dim CLIENTEDP As String ' Lugar de Entrega
    Dim CLIENTEIV As String ' Empresa a quien se factura
    Dim CLIENTEITO As String ' Lugar de Entrega de la factura
    Dim StrCodigoBarras As String
    Dim StrCodigoBarrasAux As String
    Dim Item As String
    Dim Descripcion As String
    Dim Precio1 As Double
    Dim Precio2 As Double
    Dim Precio3 As Double
    Dim Cantidad1a As Double
    Dim Cantidad2 As Double
    Dim Embalaje As Double
    Dim LOCALIZACION As String
    Dim Contador As Double

    Dim SepSegmento As String = "'"
    Dim SepElemento As String = "+"
    Dim SepCampo As String = ":"
    Dim Datele As String
    Dim CambiaPrecio As Byte
    Public Structure StrSegmento
        Dim Id As String
        Dim Texto As String
    End Structure





    Private Sub Frm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        Cl_FuncionesForms.CentrarForma(Me)
        LeerDetalle(True)
    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub






    Private Sub Importar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdImportar.Click
        ImportarOC()
    End Sub
    Private Sub ImportarOC()


        'Strsql = "Delete From TblEDi" & vbCrLf
        'Cl_Funciones.EjecutaInstruccion(StrSql, 1)
        OpenFileDialog1.Multiselect = True
        Dim dr As DialogResult = Me.OpenFileDialog1.ShowDialog()
        If (dr = System.Windows.Forms.DialogResult.OK) Then
            ' Read the files

            For Each file In OpenFileDialog1.FileNames
                ' Create a PictureBox for each file, and add that file to the FlowLayoutPanel.
                Try
                    LeerOcEdifact(file)
                    'If Cl_FuncionesBD.GetEmpresaCampoByte("IntEdiFormatoEdiFact") = 1 Then
                    '    LeerOcEdifact(file)
                    'Else
                    '    LeerOcEdiSupi(file)

                    'End If



                Catch ex As Exception
                    ' Could not load the image - probably permissions-related.
                    MessageBox.Show(("No se puede leer el archivo " & file.Substring(file.LastIndexOf("\"c)) & _
                    " " _
                    & ControlChars.Lf & ControlChars.Lf & "error: " & ex.Message))
                End Try
            Next file
        End If
        LeerDetalle(True)

    End Sub
    Private Sub xLeerOcEdiSupi(ByVal Parchivo As String)
        'Dim StrMsg As String

        PbytGrabe = 0
        Contador = 0





        Try

            'Strsql = "SELECT * From TblEDi" & vbCrLf
            'cmd = New Cl_EjecutarSQL(1)
            'LECTOR = New BindingSource
            'LECTOR.DataSource = cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")


        Catch ex As Exception

        End Try



        Dim sr As New StreamReader(Parchivo)
        'Dim aDatos() As String ' vector para el cvs   
        Dim Datos As String ' vector para el cvs   

        Do While (sr.Peek >= 0)
            'Datos = sr.ReadLine.Split()
            Datos = sr.ReadLine




            Select Case Mid(Datos, 1, 4)
                Case "BGMA"
                    If PbytGrabe = 1 And PbytTieneDatos = 1 Then
                        Grabar()

                    End If
                    LimpiarOrden()
                    Orden = Trim(Mid(Datos, 5))

                Case "NAD"

                Case "DTM "
                    Select Case Mid(Datos, 1, 7)
                        Case "DTM 137"
                            'DatFechaOrden = Mid(Datos, 9, 8)
                            DatFechaOrden1 = Mid(Datos, 9, 4) & "/" & Mid(Datos, 13, 2) & "/" & Mid(Datos, 15, 2)
                        Case "DTM 64 "
                            DatFechaEntregaMin = Mid(Datos, 9, 4) & "/" & Mid(Datos, 13, 2) & "/" & Mid(Datos, 15, 2)
                        Case "DTM 63 "
                            DatFechaEntregaMax = Mid(Datos, 9, 4) & "/" & Mid(Datos, 13, 2) & "/" & Mid(Datos, 15, 2)
                    End Select
                Case "NAD "
                    Select Case Mid(Datos, 1, 7)
                        Case "NAD BY "
                            CLIENTEBY = Mid(Datos, 9, 13)
                        Case "NAD SU "
                            CLIENTESU = Mid(Datos, 9, 13)
                        Case "NAD DP "
                            CLIENTEDP = Mid(Datos, 9, 13)
                        Case "NAD IV "
                            CLIENTEIV = Mid(Datos, 9, 13)
                        Case "NAD ITO"
                            CLIENTEITO = Mid(Datos, 9, 13)
                    End Select

                Case "LIN "
                    If Len(StrCodigoBarras) > 0 Then
                        Grabar()
                    End If
                    LimpiarProducto()
                    Item = Mid(Datos, 5, 6)
                    StrCodigoBarras = Mid(Datos, 16, 13)
                    StrCodigoBarrasAux = StrCodigoBarras
                    PbytTieneDatos = 1

                Case "QTYA"
                    Select Case Mid(Datos, 1, 7)
                        Case "QTYA21 "
                            Cantidad1a = Val(Trim(Mid(Datos, 9, 16)))
                    End Select
                    PbytTieneDatos = 1
                Case "PRI "
                    Select Case Mid(Datos, 1, 7)
                        Case "PRI AAA"
                            Precio1 = Val(Trim(Mid(Datos, 9, 16)))
                        Case "PRI AAB"
                            Precio2 = Val(Trim(Mid(Datos, 8)))
                    End Select
                    PbytTieneDatos = 1
                Case "PCIC"
                    Descripcion = Mid(Datos, 8)
                    PbytTieneDatos = 1
                Case "LOCR"
                    If Len(LOCALIZACION) > 0 Then
                        Grabar()

                    End If
                    LimpiarVinculado()
                    LOCALIZACION = Trim(Mid(Datos, 9, 13))
                    PbytTieneDatos = 1
                Case "QTYB"
                    Select Case Mid(Datos, 1, 7)
                        Case "QTYB11 "
                            Cantidad2 = Val(Trim(Mid(Datos, 8)))
                            'PbytGrabe = 1

                    End Select
                    PbytTieneDatos = 1
                Case "PAC "
                    Embalaje = Mid(Datos, 4, 9)
                    PbytTieneDatos = 1
                Case "TAXG"
                    'PbytGrabe = 1
                Case "CNT "
                    PbytGrabe = 1


                Case Else
                    PbytGrabe = PbytGrabe
            End Select
            If PbytGrabe = 1 And PbytTieneDatos = 1 Then
                Grabar()
                PbytGrabe = 0
                PbytTieneDatos = 0
            End If

        Loop
        sr.Close() ' cierra el streamReader   
        If Len(LOCALIZACION) > 0 Then
            Grabar()
            PbytGrabe = 0
            PbytTieneDatos = 0
        End If
        'If CopyFile(List1.Path + "\" + List1.FileName, List1.Path + "\Copia\" + List1.FileName) = True Then
        'Kill(List1.Path + "\" + List1.FileName)
        'End If



        'StrMsg = "Registros Procesados:  " & Contador
        'MsgBox(strmsg)




    End Sub
    Private Sub Grabar()
        Try

            'If Len(LOCALIZACION1) >= 0 Then
            'CLIENTESN = LOCALIZACION1
            'End If

            If Len(CLIENTESN) = 0 Then
                CLIENTESN = CLIENTEDP
            End If
            If LOCALIZACION = "" Then
                LOCALIZACION = CLIENTESN
            End If


            Strsql = "Insert into TblEdiOc(DatFecha, DatFechaEntregaMin, DatFechaEntregaMax, DatHora, StrOrden,  StrProveedor,StrTercero, StrDependencia,StrSeccion, StrEntrega,StrFacturaA,StrCodigoBarras, IntItem, StrDescripcion, IntPrecio1, IntPrecio2, IntPrecio3, IntCantidad1, IntEmbalaje, StrLocalizacion, IntCantidad2)" & vbCrLf
            Strsql += "Select " & vbCrLf
            Strsql += "'" & DatFechaOrden1 & "'" & vbCrLf
            Strsql += ",'" & DatFechaEntregaMin & "'" & vbCrLf
            Strsql += ",'" & DatFechaEntregaMax & "'" & vbCrLf
            Strsql += ",'" & Format(Hora, "HH:MM") & "'" & vbCrLf
            Strsql += ",'" & Orden & "'" & vbCrLf
            Strsql += ",'" & CLIENTESU & "'" & vbCrLf
            Strsql += ",'" & CLIENTEBY & "'" & vbCrLf
            Strsql += ",'" & LOCALIZACION & "'" & vbCrLf
            'Strsql += ",'" & CLIENTESN & "'" & vbCrLf
            Strsql += ",'" & CLIENTESG & "'" & vbCrLf
            Strsql += ",'" & CLIENTEDP & "'" & vbCrLf
            Strsql += ",'" & CLIENTEIV & "'" & vbCrLf
            'Strsql += ",'" & CLIENTEITO & "'" & vbCrLf
            Strsql += ",'" & StrCodigoBarras & "'" & vbCrLf
            Strsql += ",'" & Item & "'" & vbCrLf
            Strsql += ",'" & Trim(Descripcion) & "'" & vbCrLf
            Strsql += ",'" & Precio1 & "'" & vbCrLf
            Strsql += ",'" & Precio2 & "'" & vbCrLf
            Strsql += ",'" & Precio3 & "'" & vbCrLf
            Strsql += ",'" & Cantidad1a & "'" & vbCrLf
            Strsql += ",'" & Val(Embalaje) & "'" & vbCrLf

            Strsql += ",'" & LOCALIZACION & "'" & vbCrLf
            Strsql += ",'" & Cantidad2 & "'" & vbCrLf
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)

            LimpiarVinculado()
            Contador = Contador + 1
            PbytGrabe = 0
            PbytTieneDatos = 0
        Catch ex As Exception

        End Try

    End Sub
    Private Sub LimpiarOrden()
        DatFechaOrden1 = Nothing
        DatFechaEntregaMin = Nothing
        DatFechaEntregaMax = Nothing
        Orden = ""
        CLIENTEBY = ""
        CLIENTESN = ""
        CLIENTESG = ""
        CLIENTESU = ""
        CLIENTEDP = ""
        CLIENTEIV = ""
        CLIENTEITO = ""
        LimpiarProducto()

    End Sub
    Private Sub LimpiarProducto()
        StrCodigoBarras = ""
        Descripcion = ""
        Precio1 = 0
        Precio2 = 0
        Precio3 = 0
        Cantidad1a = 0
        Embalaje = 0
        LimpiarVinculado()


    End Sub
    Private Sub LimpiarVinculado()
        LOCALIZACION = ""
        Cantidad2 = 0
    End Sub



    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            StrSql = "Select IntId as Id"
            StrSql += ",StrOrden as Orden" & vbCrLf
            StrSql += ",DatFecha as Fecha " & vbCrLf
            StrSql += ",DatFechaEntregaMin as EntrMin " & vbCrLf
            StrSql += ",DatFechaEntregaMax as EntrMax " & vbCrLf
            StrSql += ",StrProveedor as Proveedor " & vbCrLf
            StrSql += ",StrTercero as Comprador" & vbCrLf
            StrSql += ",StrDependencia as Dependencia" & vbCrLf
            StrSql += ",StrSeccion as Seccion" & vbCrLf
            StrSql += ",StrEntrega as Entrega " & vbCrLf
            StrSql += ",StrCodigoBarras as Producto " & vbCrLf
            StrSql += ",IntPrecio1 as Precio1 " & vbCrLf
            StrSql += ",IntPrecio2 as Precio2 " & vbCrLf
            StrSql += ",IntPrecio3 as Precio3 " & vbCrLf
            StrSql += ",IntCantidad1 as Cantidad1 " & vbCrLf
            StrSql += ",IntCantidad2 as Cantidad2 " & vbCrLf
            StrSql += ",IntEmbalaje as Embalaje " & vbCrLf
            'StrSql += ",StrLocalizacion as Localizacion " & vbCrLf




            StrSql += "From TblEdiOc" & vbCrLf
            DgrDetalle.DataSource = cmdD.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            DgrDetalle.Formatogrid(False)
            DgrDetalle.AltoAnchoGrid(670, 670, 14)
            DgrDetalle.GridView1.Columns("Id").Visible = False
            DgrDetalle.GridView1.BestFitColumns()
            If Foco = True Then
                DgrDetalle.Focus()
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

    Private Sub HgiBoton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGeneraProcat.Click
        GenerarArchivo(1, HgiArchivoPriCat)
    End Sub
    Private Sub GenerarArchivo(ByVal PTipo As Byte, ByVal Parchivo As HgiArchivo)
        Dim PbytForPago As Byte
        Dim VArchivo As String
        PbytForPago = 2
        VArchivo = Parchivo.TxtArchivo.Text

        Cl_FuncionesArchivos.EliminarArchivo(VArchivo)
        Dim VPlano As New StreamWriter(VArchivo)
        Select Case PTipo
            Case 1
                GeneraPricat(VPlano)
            Case 2
                GeneraInvoice(VPlano)
        End Select




        VPlano.Close()
        Cl_FuncionesForms.MensajeSatisfactorio("proceso Finalizado")


    End Sub

    Private Sub HgiBoton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGeneraFactura.Click
        GenerarArchivo(2, HgiArchivoFactura)

    End Sub

    Private Sub HgiBoton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGeneraAd.Click
        GenerarArchivo(3, HgiArchivoAD)
    End Sub

    Private Sub Transaccion_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Transaccion.Load

    End Sub

    Private Sub Transaccion_TeclaEnter(ByVal Sender As Object) Handles Transaccion.TeclaEnter
        TxtDocumentoI.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(Transaccion.TxtClave.Text) + 1
    End Sub



    Private Sub HgiComboTabla1_TeclaEnter(ByVal Sender As Object) Handles TblTransaccionF.TeclaEnter
        TxtFDocI.EditValue = Cl_FuncionesBD.GetDocumentoConsecutivo(TblTransaccionF.TxtClave.Text)
        TxtFDocF.EditValue = TxtFDocI.EditValue
    End Sub


    Private Sub HgiComboTabla2_TeclaEnter(ByVal Sender As Object) Handles HgiComboTabla2.TeclaEnter
        TxtDocumentoI.Text = Cl_FuncionesBD.GetDocumentoConsecutivo(Transaccion.TxtClave.Text) + 1
    End Sub

    Private Sub CmdGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGenerar.Click
        Cargar()
    End Sub
    Private Sub Cargar()
        CambiaPrecio = Cl_FuncionesBD.GetEmpresaCampoByte("IntEdiCambiaPrecio")
        If Proceso() = 0 Then
            Strsql = "Delete From TblEdiOc"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
            Dim procesoInv As New CL_FuncionesInv()
            If Cl_VariablesGlobales.IntKardexAutomatico <> 0 Then

                ' ojo se cambia para todos
                'Select Case Cl_FuncionesBD.GetTransaccionCampoByte(Transaccion.TxtClave.Text, "IntTipoTransaccion")
                '    Case 0, 1, 4, 20
                '        Call procesoInv.GeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "0", 0, 0, 0, 0, 0, Date.Now.Date, "0", 0, 0, True)
                'End Select

                Call procesoInv.GeneraInventario(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "0", 0, 0, 0, 0, Date.Now.Date, "0", 0, 0, True)


            End If

            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")


        Else
            Cl_FuncionesForms.MensajeCritico("Proceso Ignorado")
            'AbrirLogProceso()
        End If
        LeerDetalle(True)

    End Sub
    Private Function Proceso() As Byte
        Dim EdiDocPedido As Byte
        Try


            If Validar() = False Then
                Return 1

            End If




            EdiDocPedido = Cl_FuncionesBD.GetEmpresaCampoByte("IntEdiDocPedido")
            'cmd.ComenzarTransaccion()
            Numerar()
            If Encabezado(EdiDocPedido) = 0 Then
                If Detalle(EdiDocPedido) = 0 Then
                    If Totales(EdiDocPedido) = 0 Then
                        Proceso = 0
                    Else
                        Proceso = 1
                    End If
                Else
                    Proceso = 1
                End If
            Else
                Proceso = 1

            End If
            If Proceso = 0 Then
                '   cmd.ConfirmarTransaccion()
            Else
                '  cmd.CancelarTransaccion()
            End If


        Catch ex As Exception

        End Try



    End Function

    Private Function Numerar() As Byte
        Dim Strsql As String
        Dim PintConsecutivo As Long
        Dim Orden As String
        Dim Item As Long
        Dim PstrDoc As String = ""


        Try



            Strsql = "Select IntId as Id" & vbCrLf
            Strsql += ",StrOrden as Orden" & vbCrLf
            Strsql += ",IntItem as Item" & vbCrLf
            Strsql += "From TblEdiOc" & vbCrLf
            Strsql += "Order by StrOrden,StrTercero" & vbCrLf
            PintConsecutivo = Val(Me.TxtDocumentoI.Text) - 1
            Dim Lector As New DataTable
            Lector = cmd1.SelectSqlDataSet(Strsql, "TB1").Tables(0)
            Dim J As Integer
            J = 0
            Strsql = ""
            For J = 0 To Lector.Rows.Count - 1

                Orden = Lector.Rows(J)("Orden")
                Item = Lector.Rows(J)("Item")
                If PstrDoc <> Orden Then
                    PintConsecutivo = PintConsecutivo + 1
                    PstrDoc = Orden
                End If
                Lector.Rows(J)("Item") = PintConsecutivo
                cmd1.ActualizarDatosDataSet2("TB1")




            Next J

        Catch ex As Exception

        End Try
    End Function

    Private Function Encabezado(ByVal PbytTipo As Byte) As Byte
        Dim Strsql As String
        Dim PstrDoc As String
        Dim PIntDocRef As Integer
        Dim PstrTercero As String
        Dim PstrVinculado As String
        Dim PstrProveedor As String
        Dim PstrVendedor As String
        Dim PdatFecha As Date
        Dim PdatVencimiento As Date
        Dim Msg As String = ""


        Try

            Strsql = " SELECT StrOrden as Orden" & vbCrLf
            Strsql += ",StrTercero as Tercero" & vbCrLf
            Strsql += ",StrProveedor as Proveedor" & vbCrLf
            Strsql += ",StrEntrega as Entrega" & vbCrLf
            Strsql += ",DatFecha as Fecha" & vbCrLf
            Strsql += ",DatFechaEntregaMin as EntregaMin" & vbCrLf
            Strsql += ",DatFechaEntregaMax as EntregaMax" & vbCrLf
            Strsql += ",IntItem as Item" & vbCrLf
            Strsql += "From TblEdiOc" & vbCrLf
            Strsql += "GROUP BY StrOrden, StrTercero, StrProveedor,StrEntrega, DatFecha, DatFechaEntregaMin, DatFechaEntregaMax,IntItem" & vbCrLf
            Strsql += "Order by StrOrden,StrTercero,StrEntrega" & vbCrLf




            Dim Orden As String
            Dim Tercero As String
            Dim Proveedor As String
            Dim Entrega As String
            Dim Fecha As Date
            Dim EntregaMin As Date
            Dim EntregaMax As Date
            Encabezado = 0

            Dim Lector As New DataTable
            Lector = cmd1.SelectSqlDataSet(Strsql, "TB1").Tables(0)
            Dim J As Integer = 0
            For J = 0 To Lector.Rows.Count - 1
                Orden = Lector.Rows(J)("Orden")
                Tercero = Lector.Rows(J)("Tercero")
                Proveedor = Lector.Rows(J)("Proveedor")
                Entrega = Lector.Rows(J)("Entrega")
                Fecha = Lector.Rows(J)("Fecha")
                EntregaMin = Lector.Rows(J)("EntregaMin")
                EntregaMax = Lector.Rows(J)("EntregaMax")

                Item = Lector.Rows(J)("Item")

                If PbytTipo = 0 Then
                    PstrDoc = Cl_FuncionesTexto.Solo9Numeros(Orden)
                Else
                    PstrDoc = Item
                End If
                PdatFecha = Fecha
                If Encabezado = 0 Then
                    If Cl_FuncionesBD.ValidaFechaPeriodo(Me, PdatFecha, True) = False Then
                        Encabezado = 1
                    End If
                End If
                If Encabezado = 0 Then

                    Try
                        PIntDocRef = Cl_FuncionesTexto.Solo9Numeros(Orden)
                    Catch ex As Exception
                        PIntDocRef = 0
                        Cl_Funciones.DesplegarError(ex)
                    End Try



                    PstrTercero = Cl_FuncionesBD.GetTerceroEan(Tercero, 2, PstrDoc)
                    PstrVinculado = Cl_FuncionesBD.GetVinculadoEan(PstrTercero, Entrega, 2, PstrDoc)

                    If Len(PstrTercero) = 0 Then
                        Encabezado = 1
                    End If

                    PstrProveedor = Cl_FuncionesBD.GetTerceroEan(Proveedor, 2, PstrDoc)
                    If Len(PstrProveedor) = 0 Then
                        Encabezado = 1
                    End If




                    PdatVencimiento = EntregaMin
                    PstrVendedor = Cl_FuncionesBD.GetTerceroVendedor(PstrTercero)
                    Cl_FuncionesBD.CreaDocumento(0, Msg, Transaccion.TxtClave.Text, Val(PstrDoc), PdatFecha, PdatVencimiento, "1", "0", PIntDocRef, 0, PstrTercero, PstrVinculado, PstrVendedor, 0, "0", "0", "0", "0", "0", "0", "0", "0", PstrProveedor, "0", "0", TblBodega.TxtClave.Text, "0", 0, 1, 1, 1, "", "0", Date.Now.Date, Date.Now.Date, "0", "0", "0", "0", 0, Date.Now.Date, "0", 0, 0, 0, 0, 0, 0, 0, Cl_VariablesGlobales.NroEstacion, 0, 0, 0, 0, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, "0", Date.Now, 0)
                End If
            Next J



        Catch ex As Exception
            Encabezado = 1
        End Try




    End Function

    Private Function Detalle(ByVal PbytTipo As Byte) As Byte
        Dim Strsql As String
        Dim PstrVinculado As String
        Dim PstrVendedor As String
        Dim PstrDoc1 As String
        Dim PstrProducto As String
        Dim PIntSerie As Long
        Dim PstrLote As String
        Dim Cantidad As Double
        Dim ValorU As Double
        Dim Descuento As Double
        Dim PIntPorDescuento As Double
        Dim PstrTercero As String
        Dim PintPrecio As Double
        Dim PintCambiados As Integer


        Dim Tercero As String
        Dim Fecha As Date
        Dim EntregaMin As Date
        Dim Vinculado As String
        Dim Proveedor As String
        Dim Orden As String
        Dim Producto As String
        Dim Cantidad1 As Double
        Dim Cantidad2 As Double
        Dim Precio1 As Double
        Dim Precio2 As Double
        Dim Item As Long
        Dim EdiCantidadPedido As Byte
        Dim Msg As String = ""

        EdiCantidadPedido = Cl_FuncionesBD.GetEmpresaCampoByte("IntEdiCantidadPedido")
        PintCambiados = 0


        Strsql = "select StrTercero as Tercero" & vbCrLf
        Strsql += ",DatFecha as Fecha" & vbCrLf
        Strsql += ",DatFechaEntregaMin as EntregaMin" & vbCrLf
        Strsql += ",StrDependencia as Vinculado" & vbCrLf
        Strsql += ",StrProveedor as Proveedor" & vbCrLf
        Strsql += ",StrOrden as Orden" & vbCrLf
        Strsql += ",StrCodigoBarras as Producto" & vbCrLf
        Strsql += ",IntCantidad1 as Cantidad1" & vbCrLf
        Strsql += ",IntCantidad2 as Cantidad2" & vbCrLf
        Strsql += ",IntPrecio1 as Precio1" & vbCrLf
        Strsql += ",IntPrecio2 as Precio2" & vbCrLf
        Strsql += ",IntItem as Item" & vbCrLf
        Strsql += "From TblEdiOc" & vbCrLf
        Strsql += "Order by StrOrden,StrTercero,StrLocalizacion,StrCodigoBarras" & vbCrLf
        Detalle = 0




        Dim Lector As New DataTable
        Lector = cmd1.SelectSqlDataSet(Strsql, "TB1").Tables(0)
        Dim J As Integer = 0
        For J = 0 To Lector.Rows.Count - 1
            Tercero = Lector.Rows(J)("Tercero")
            Fecha = Lector.Rows(J)("Fecha")
            EntregaMin = Lector.Rows(J)("EntregaMin")
            Vinculado = Lector.Rows(J)("Vinculado")
            Proveedor = Lector.Rows(J)("Proveedor")
            Orden = Lector.Rows(J)("Orden")
            Producto = Lector.Rows(J)("Producto")
            Cantidad1 = Lector.Rows(J)("Cantidad1")
            Cantidad2 = Lector.Rows(J)("Cantidad2")
            Precio1 = Lector.Rows(J)("Precio1")
            Precio2 = Lector.Rows(J)("Precio2")
            Item = Lector.Rows(J)("Item")

            If PbytTipo = 0 Then
                PstrDoc1 = Cl_FuncionesTexto.Solo9Numeros(Orden)
            Else
                PstrDoc1 = Item
            End If
            'PstrDocRef = SoloNumeros(LarrRegistro1(6))



            PstrTercero = Cl_FuncionesBD.GetTerceroEan(Tercero, 2, PstrDoc1)
            PstrVinculado = Cl_FuncionesBD.GetVinculadoEan(PstrTercero, Vinculado, 2, PstrDoc1)
            PstrVendedor = Cl_FuncionesBD.GetVinculadoCampoString(PstrTercero, PstrVinculado, "StrVendedor")

            If Len(PstrVinculado) = 0 Then
                Detalle = 1
            End If


            'PstrProducto = ProductoCodigoEan(Producto, 2, PstrDoc)
            PstrProducto = Cl_FuncionesBD.GetProductoEan(Producto, 2, PstrDoc1)
            If Len(PstrProducto) = 0 Then
                Detalle = 1
            End If
            Cantidad = Cantidad2
            If Cantidad = 0 Or EdiCantidadPedido = 1 Then
                Cantidad = Cantidad1
            End If
            ValorU = Precio1
            'PintPrecio = ProductoPrecio(PstrTercero, PstrProducto, 1, Date.Now)
            PintPrecio = Cl_FuncionesBD.GetProductoPrecio("0", PstrTercero, PstrProducto, 0, Date.Now, PstrVinculado)
            PIntPorDescuento = Cl_FuncionesBD.GetPorcentajeDescuentoAplicar(PstrTercero, PstrVinculado, PstrProducto, Transaccion.TxtClave.Text, 0, 0)
            If PintPrecio <> ValorU Then
                '     PintCambiados = 1
                '     With miregistro
                '         .Tercero = PstrTercero
                '         .Producto = PstrProducto
                '    .Precio = String(15 - Len(Format(PIntValorU, "#,###")), " ") & Format(PIntValorU, "#,###")
                '    .PrecioNue = String(15 - Len(Format(PintPrecio, "#,###")), " ") & Format(PintPrecio, "#,###")
                '         '-.PrecioNue = PintPrecio


                '     End With
                '     Linea = miregistro.Tercero & " " & miregistro.Producto & " " & miregistro.Precio & " " & miregistro.PrecioNue
                'Open Archivo For Append As #2
                'Print #2, Linea
                'Close #2
                If CambiaPrecio = 1 Then
                    ValorU = PintPrecio
                End If


                ' Else
                '     a = a
            End If


            PstrLote = "0"

            Dim PstrUnidad As String
            Dim PIntCantidadInv As Double
            PstrUnidad = Cl_FuncionesBD.GetProductoCampoString(PstrProducto, "strUnidad")
            PIntCantidadInv = Cantidad



            PIntSerie = PIntSerie + 1
            'Call Cl_FuncionesBD.CreaDetalleDocumento(Transaccion.TxtClave.Text, Val(PstrDoc1), PstrProducto, "0", "0", PstrTercero, Cantidad, ValorU, Str(PIntSerie), PstrLote, 1, Date.Now, Date.Now, TblBodega.TxtClave.Text, False, Descuento, 0, PstrVinculado, "0", "0", "0", "0", 0, 0, "", True)
            Call Cl_FuncionesDoc.CreaDetalleDocumentos(Transaccion.TxtClave.Text, Val(PstrDoc1), PstrProducto, PstrUnidad, "0", "0", "0", "0", PstrTercero, Cantidad, PIntCantidadInv, ValorU, Str(PIntSerie), PstrLote, "0", "0", 1, Date.Now, Date.Now, TblBodega.TxtClave.Text, False, Descuento, PIntPorDescuento, PstrVinculado, PstrVendedor, "0", "0", "0", 0, 0, "", True, 1, Msg)



        Next J





    End Function
    Private Function Totales(ByVal PbytTipo As Byte) As Byte
        Dim Strsql As String
        Dim PstrDoc As String

        Strsql = " SELECT StrOrden, IntItem,StrTercero, StrProveedor, DatFecha, DatFechaEntregaMin, DatFechaEntregaMax" & vbCrLf
        Strsql += "From TblEdiOc" & vbCrLf
        Strsql += "GROUP BY StrOrden, IntItem, StrTercero, StrProveedor, DatFecha, DatFechaEntregaMin, DatFechaEntregaMax" & vbCrLf
        Strsql += "Order by StrOrden,StrTercero" & vbCrLf


        Totales = 0


        Dim Lector As New DataTable
        Lector = cmd1.SelectSqlDataSet(Strsql, "TB1").Tables(0)
        Dim J As Integer = 0
        For J = 0 To Lector.Rows.Count - 1
            'Tercero = Lector.Rows(J)("Tercero")

            If PbytTipo = 0 Then
                PstrDoc = Cl_FuncionesTexto.Solo9Numeros(Lector.Rows(J)("StrOrden"))
            Else
                PstrDoc = Lector.Rows(J)("IntItem")
            End If
            Cl_Funcionesdoc.TotalizaDocumento(Transaccion.TxtClave.Text, CLng(PstrDoc), 0, 0, 1, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual)
            'Dim procesoInv As New CL_FuncionesInv()
            'procesoInv.KardexDocumento(Transaccion.TxtClave.Text, CLng(PstrDoc), Date.Now.Date)
        Next J








    End Function
    Private Function Validar() As Boolean
        Dim Strsql As String
        Dim StrMsg As String
        Try




            Strsql = "select StrProveedor as Tercero" & vbCrLf
            Strsql += ",StrOrden  as Documento" & vbCrLf
            Strsql += "from tblediOc" & vbCrLf
            Strsql += "where StrProveedor not in(Select StrEan From TblTerceros Where Len(strEan) > 0 Group by StrEan)" & vbCrLf
            Strsql += "Group by StrProveedor,StrOrden" & vbCrLf

            StrMsg = "Los Siguientes Ean de Terceros no se encuentran En la Base de Datos " & vbCrLf
            StrMsg += "Favor Corrija La inconsistencia y repita Nuevamente el proceso" & vbCrLf
            StrMsg += "Gracias" & vbCrLf
            Validar = Cl_FuncionesForms.MensajedeInconsistencia(Strsql, StrMsg)




            If Validar Then
                Strsql = "select StrTercero as Tercero" & vbCrLf
                Strsql += ",StrOrden  as Documento" & vbCrLf
                Strsql += "from tblediOc" & vbCrLf
                Strsql += "where StrTercero not in(Select StrEan From TblTerceros Where Len(strEan) > 0 Group by StrEan)" & vbCrLf
                Strsql += "Group by StrTercero,StrOrden" & vbCrLf

                StrMsg = "Los Siguientes Ean de Terceros no se encuentran En la Base de Datos " & vbCrLf
                StrMsg += "Favor Corrija La inconsistencia y repita Nuevamente el proceso" & vbCrLf
                StrMsg += "Gracias" & vbCrLf
                Validar = Cl_FuncionesForms.MensajedeInconsistencia(Strsql, StrMsg)

            End If

            If Validar Then
                Strsql = "select StrCodigoBarras as Tercero" & vbCrLf
                Strsql += ",StrOrden  as Documento" & vbCrLf
                Strsql += "from tblediOc" & vbCrLf
                Strsql += "where StrCodigoBarras not in(Select StrAuxiliar From TblProductos Where Len(StrAuxiliar) > 0 Group by StrAuxiliar)" & vbCrLf
                Strsql += "Group by StrCodigoBarras,strOrden" & vbCrLf

                StrMsg = "Los Siguientes Ean de Productos no se encuentran En la Base de Datos " & vbCrLf
                StrMsg += "Favor Corrija La inconsistencia y repita Nuevamente el proceso" & vbCrLf
                StrMsg += "Gracias" & vbCrLf
                Validar = Cl_FuncionesForms.MensajedeInconsistencia(Strsql, StrMsg)

            End If


            If Validar Then
                Strsql = "select StrDependencia as Dependencia" & vbCrLf
                Strsql += ",StrTercero as Tercero" & vbCrLf
                Strsql += ",StrOrden  as Documento" & vbCrLf
                Strsql += "from tblediOc" & vbCrLf
                Strsql += "where StrLocalizacion not in(Select StrEan From tblVinculados Where Len(StrEan) > 0 Group by StrEan)" & vbCrLf
                Strsql += "Group by StrDependencia,StrTercero,StrOrden" & vbCrLf

                StrMsg = "Los Siguientes Ean de Dependencias no se encuentran En la Base de Datos " & vbCrLf
                StrMsg += "Favor Corrija La inconsistencia y repita Nuevamente el proceso" & vbCrLf
                StrMsg += "Gracias" & vbCrLf
                Validar = Cl_FuncionesForms.MensajedeInconsistencia(Strsql, StrMsg)
            End If

            If Validar Then
                Strsql = "select StrEntrega as Dependencia" & vbCrLf
                Strsql += ",StrTercero as Tercero" & vbCrLf
                Strsql += ",StrOrden  as Documento" & vbCrLf
                Strsql += "from tblediOc" & vbCrLf
                Strsql += "where StrLocalizacion not in(Select StrEan From tblVinculados Where Len(StrEan) > 0 Group by StrEan)" & vbCrLf
                Strsql += "Group by StrEntrega,StrTercero,StrOrden" & vbCrLf

                StrMsg = "Los Siguientes Ean de Vinculados no se encuentran En la Base de Datos " & vbCrLf
                StrMsg += "Favor Corrija La inconsistencia y repita Nuevamente el proceso" & vbCrLf
                StrMsg += "Gracias" & vbCrLf
                Validar = Cl_FuncionesForms.MensajedeInconsistencia(Strsql, StrMsg)
            End If



        Catch ex As Exception

        End Try





    End Function


    Private Sub DgrDetalle_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DgrDetalle.Click

    End Sub

    Private Sub DgrDetalle_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
        cmdD.GrabarGrid()
    End Sub
    Private Sub LeerOcEdifact(ByVal ArchivoCsv As String)
        Dim Segmento As String
        Dim Registros As Integer = 0
        Dim PDato As String
        Dim j As Integer
        Dim Tmp As String



        Try
            If File.Exists(ArchivoCsv) = False Then
                MsgBox("No se encontró el archivo: " & ArchivoCsv)
                Exit Sub
            End If


            Dim sr As New StreamReader(ArchivoCsv)
            Dim ASegmento() As String ' vector para el cvs   
            Dim PosW As Integer


            Do While (sr.Peek >= 0)
                Try


                    ASegmento = sr.ReadLine.Split(SepSegmento)
                    Dim seg(ASegmento.Length - 1) As StrSegmento
                    For j = 0 To ASegmento.Length - 1
                        Try


                            Segmento = ASegmento(j).ToString

                            PosW = InStr(Segmento, SepElemento) - 1
                            seg(j).Id = Mid(Segmento, 1, PosW)
                            seg(j).Texto = Segmento

                            Datele = ""



                            PDato = seg(j).Id
                            'Select Case seg(j).Id
                            Select Case PDato
                                Case "BGM"
                                    If PbytGrabe = 1 And PbytTieneDatos = 1 Then
                                        Grabar()

                                    End If
                                    LimpiarOrden()
                                    Orden = DatoElementocampo(Segmento, 2, 1)

                                    'Case "NAD"


                                Case "UNB", "UNH", "PIA", "TAX", "MOA", "ALC", "PCD", "UNS", "UNT", "UNZ", "TOD", "PAT", "FTX", "RFF"
                                    Tmp = PDato
                                Case "DTM"
                                    Dim Datos As String
                                    Dim Fecha1 As Date

                                    Datos = DatoElementocampo(Segmento, 1, 2)
                                    Fecha1 = Mid(Datos, 1, 4) & "/" & Mid(Datos, 5, 2) & "/" & Mid(Datos, 7, 2)

                                    Select Case DatoElementocampo(Segmento, 1, 1)
                                        Case "137"
                                            'DatFechaOrden = DatoElementocampo(Segmento, 1, 2)
                                            DatFechaOrden1 = Fecha1
                                        Case "64"
                                            DatFechaEntregaMin = Fecha1
                                        Case "63"
                                            DatFechaEntregaMax = Fecha1
                                    End Select
                                Case "NAD"
                                    PDato = DatoElementocampo(Segmento, 1, 1)
                                    'Select Case DatoElementocampo(Segmento, 1, 1)
                                    Select Case PDato
                                        Case "BY"
                                            CLIENTEBY = DatoElementocampo(Segmento, 2, 1)
                                        Case "SN"
                                            CLIENTESN = DatoElementocampo(Segmento, 2, 1)
                                        Case "SG"
                                            CLIENTESG = DatoElementocampo(Segmento, 2, 1)
                                        Case "SU"
                                            CLIENTESU = DatoElementocampo(Segmento, 2, 1)
                                        Case "DP"
                                            CLIENTEDP = DatoElementocampo(Segmento, 2, 1)
                                        Case "IV"
                                            CLIENTEIV = DatoElementocampo(Segmento, 2, 1)
                                        Case "ITO"
                                            CLIENTEITO = DatoElementocampo(Segmento, 2, 1)
                                        Case Else

                                    End Select

                                Case "LIN"
                                    If Len(StrCodigoBarras) > 0 Then
                                        Grabar()
                                    End If
                                    LimpiarProducto()
                                    Item = DatoElementocampo(Segmento, 1, 1)
                                    StrCodigoBarras = DatoElementocampo(Segmento, 3, 1)
                                    StrCodigoBarrasAux = StrCodigoBarras
                                    PbytTieneDatos = 1

                                Case "QTY"
                                    'Select Case DatoElementocampo(Segmento, 1, 1)
                                    PDato = DatoElementocampo(Segmento, 1, 1)

                                    Select Case PDato
                                        Case "21"
                                            Cantidad1a = DatoElementocampo(Segmento, 1, 2)
                                        Case "11"
                                            Cantidad1a = DatoElementocampo(Segmento, 1, 2)
                                            PbytTieneDatos = 1
                                    End Select

                                Case "PRI"
                                    Select Case DatoElementocampo(Segmento, 1, 1)
                                        Case "AAA"
                                            Precio1 = DatoElementocampo(Segmento, 1, 2)
                                        Case "AAB"
                                            Precio2 = DatoElementocampo(Segmento, 1, 2)
                                    End Select
                                    PbytTieneDatos = 1
                                    'Case "PCIC"
                                Case "PCI"
                                    Descripcion = DatoElementocampo(Segmento, 2, 8)
                                    PbytTieneDatos = 1
                                Case "LOCR"
                                Case "LOC"
                                    If Len(LOCALIZACION) > 0 Then
                                        Grabar()

                                    End If
                                    LimpiarVinculado()
                                    LOCALIZACION = DatoElementocampo(Segmento, 2, 1)
                                    PbytTieneDatos = 1
                                Case "QTYB"
                                    Select Case DatoElementocampo(Segmento, 1, 1)
                                        Case "11"
                                            Cantidad2 = DatoElementocampo(Segmento, 1, 2)
                                            'PbytGrabe = 1

                                    End Select
                                    PbytTieneDatos = 1
                                Case "PAC"
                                    Embalaje = DatoElementocampo(Segmento, 1, 1)
                                    PbytTieneDatos = 1
                                Case "TAX"
                                    'PbytGrabe = 1
                                Case "CNT"
                                    PbytGrabe = 1


                                Case Else
                                    MessageBox.Show(seg(j).Id)
                                    PbytGrabe = PbytGrabe
                                    'PbytGrabe = 1
                                    'PbytTieneDatos = 1
                            End Select
                            If PbytGrabe = 1 And PbytTieneDatos = 1 Then
                                Grabar()
                                PbytGrabe = 0
                                PbytTieneDatos = 0
                            End If


                            'If Len(LOCALIZACION1) > 0 Then
                            '    Grabar()
                            '    PbytGrabe = 0
                            '    PbytTieneDatos = 0
                            'End If

                        Catch ex As Exception

                        End Try



                    Next j
                    Registros += 1



                    Cl_VariablesGlobales.BarraProgresoMensaje2 = Registros & " Registros"
                Catch ex As Exception

                End Try


            Loop
            sr.Close() ' cierra el streamReader   
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            MsgBox("Formato no Compatible")
        End Try
    End Sub
    Private Sub XLeerOcEdifact(ByVal ArchivoCsv As String)
        Dim Segmento As String
        Dim Registros As Integer = 0
        Dim PDato As String
        Dim j As Integer



        Try
            If File.Exists(ArchivoCsv) = False Then
                MsgBox("No se encontró el archivo: " & ArchivoCsv)
                Exit Sub
            End If


            Dim sr As New StreamReader(ArchivoCsv)
            Dim ASegmento() As String ' vector para el cvs   
            Dim PosW As Integer


            Do While (sr.Peek >= 0)
                Try


                    ASegmento = sr.ReadLine.Split(SepSegmento)
                    Dim seg(ASegmento.Length - 1) As StrSegmento
                    For j = 0 To ASegmento.Length - 1
                        Try


                            Segmento = ASegmento(j).ToString

                            PosW = InStr(Segmento, SepElemento) - 1
                            seg(j).Id = Mid(Segmento, 1, PosW)
                            seg(j).Texto = Segmento

                            Datele = ""




                            Select Case seg(j).Id
                                Case "BGM"
                                    If PbytGrabe = 1 And PbytTieneDatos = 1 Then
                                        Grabar()

                                    End If
                                    LimpiarOrden()
                                    Orden = DatoElementocampo(Segmento, 2, 1)

                                    'Case "NAD"


                                Case "UNB", "UNH", "PIA", "TAX", "MOA", "ALC", "PCD", "UNS", "UNT", "UNZ", "TOD", "PAT", "FTX"

                                Case "DTM"
                                    Dim Datos As String
                                    Dim Fecha1 As Date

                                    Datos = DatoElementocampo(Segmento, 1, 2)
                                    Fecha1 = Mid(Datos, 1, 4) & "/" & Mid(Datos, 5, 2) & "/" & Mid(Datos, 7, 2)

                                    Select Case DatoElementocampo(Segmento, 1, 1)
                                        Case "137"
                                            'DatFechaOrden = DatoElementocampo(Segmento, 1, 2)
                                            DatFechaOrden1 = Fecha1
                                        Case "64"
                                            DatFechaEntregaMin = Fecha1
                                        Case "63"
                                            DatFechaEntregaMax = Fecha1
                                    End Select
                                Case "NAD"
                                    PDato = DatoElementocampo(Segmento, 1, 1)
                                    'Select Case DatoElementocampo(Segmento, 1, 1)
                                    Select Case PDato
                                        Case "BY"
                                            CLIENTEBY = DatoElementocampo(Segmento, 2, 1)
                                        Case "SN"
                                            CLIENTESN = DatoElementocampo(Segmento, 2, 1)
                                        Case "SG"
                                            CLIENTESG = DatoElementocampo(Segmento, 2, 1)
                                        Case "SU"
                                            CLIENTESU = DatoElementocampo(Segmento, 2, 1)
                                        Case "DP"
                                            CLIENTEDP = DatoElementocampo(Segmento, 2, 1)
                                        Case "IV"
                                            CLIENTEIV = DatoElementocampo(Segmento, 2, 1)
                                        Case "ITO"
                                            CLIENTEITO = DatoElementocampo(Segmento, 2, 1)
                                        Case Else

                                    End Select

                                Case "LIN"
                                    If Len(StrCodigoBarras) > 0 Then
                                        Grabar()
                                    End If
                                    LimpiarProducto()
                                    Item = DatoElementocampo(Segmento, 1, 1)
                                    StrCodigoBarras = DatoElementocampo(Segmento, 3, 1)
                                    StrCodigoBarrasAux = StrCodigoBarras
                                    PbytTieneDatos = 1

                                Case "QTY"
                                    Select Case DatoElementocampo(Segmento, 1, 1)
                                        Case "21"
                                            Cantidad1a = DatoElementocampo(Segmento, 1, 2)
                                        Case "11"
                                            Cantidad2 = DatoElementocampo(Segmento, 1, 2)
                                    End Select
                                    PbytTieneDatos = 1
                                Case "PRI"
                                    Select Case DatoElementocampo(Segmento, 1, 1)
                                        Case "AAA"
                                            Precio1 = DatoElementocampo(Segmento, 1, 2)
                                        Case "AAB"
                                            Precio2 = DatoElementocampo(Segmento, 1, 2)
                                    End Select
                                    PbytTieneDatos = 1
                                    'Case "PCIC"
                                Case "PCI"
                                    Descripcion = DatoElementocampo(Segmento, 2, 8)
                                    PbytTieneDatos = 1
                                Case "LOCR"
                                Case "LOC"
                                    If Len(LOCALIZACION) > 0 Then
                                        Grabar()

                                    End If
                                    LimpiarVinculado()
                                    LOCALIZACION = DatoElementocampo(Segmento, 1, 2)
                                    PbytTieneDatos = 1
                                Case "QTYB"
                                    Select Case DatoElementocampo(Segmento, 1, 1)
                                        Case "11"
                                            Cantidad2 = DatoElementocampo(Segmento, 1, 2)
                                            'PbytGrabe = 1

                                    End Select
                                    PbytTieneDatos = 1
                                Case "PAC"
                                    Embalaje = DatoElementocampo(Segmento, 1, 1)
                                    PbytTieneDatos = 1
                                Case "TAX"
                                    'PbytGrabe = 1
                                Case "CNT"
                                    PbytGrabe = 1


                                Case Else
                                    MessageBox.Show(seg(j).Id)
                                    PbytGrabe = PbytGrabe
                                    'PbytGrabe = 1
                                    'PbytTieneDatos = 1
                            End Select
                            If PbytGrabe = 1 And PbytTieneDatos = 1 Then
                                Grabar()
                                PbytGrabe = 0
                                PbytTieneDatos = 0
                            End If


                            If Len(LOCALIZACION) > 0 Then

                                Grabar()
                                PbytGrabe = 0
                                PbytTieneDatos = 0
                            End If

                        Catch ex As Exception

                        End Try



                    Next j
                    Registros += 1



                    Cl_VariablesGlobales.BarraProgresoMensaje2 = Registros & " Registros"
                Catch ex As Exception

                End Try


            Loop
            sr.Close() ' cierra el streamReader   
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
            MsgBox("Formato no Compatible")
        End Try
    End Sub
    Private Function DatoElementocampo(ByVal PDato As String, ByVal PElemento As Integer, ByVal PCampo As Integer) As String
        DatoElementocampo = ""
        Dim Elemento As String
        Try


            Elemento = DatoElemento(PDato, PElemento)

            DatoElementocampo = ""
            Dim PosCampo As Integer
            Dim Dato As String
            Dato = Elemento
            For j = 1 To PCampo - 1
                PosCampo = InStr(Dato, SepCampo)
                If PosCampo > 0 Then
                    Dato = Mid(Dato, PosCampo + 1)
                Else
                    Dato = ""
                End If

            Next
            Dim ElementoCampo As String
            PosCampo = InStr(Dato, SepCampo)
            If PosCampo > 0 Then
                ElementoCampo = Mid(Dato, 1, PosCampo - 1)
            Else
                ElementoCampo = Mid(Dato, 1)

            End If

            DatoElementocampo = ElementoCampo

        Catch ex As Exception

        End Try
        Datele += PElemento & "," & PCampo & "= " & DatoElementocampo & vbCrLf
    End Function
    Private Function DatoElemento(ByVal PDato As String, ByVal PElemento As Integer) As String
        Try


            DatoElemento = ""
            Dim PosElemento As Integer
            Dim Dato As String
            Dato = PDato
            For j = 1 To PElemento
                Try


                    PosElemento = InStr(Dato, SepElemento)
                    If PosElemento > 0 Then
                        PosElemento = PosElemento + 1
                        Dato = Mid(Dato, PosElemento)
                    Else
                        Dato = ""
                    End If
                Catch ex As Exception
                    Dato = ""
                End Try

            Next
            Dim Elemento As String
            PosElemento = InStr(Dato, SepElemento)
            If PosElemento > 0 Then
                Elemento = Mid(Dato, 1, PosElemento - 1)
            Else
                Elemento = Mid(Dato, 1)
            End If

            DatoElemento = Elemento
        Catch ex As Exception
            DatoElemento = ""
        End Try
    End Function
    Private Sub GeneraPricat(ByVal PPlano As StreamWriter)
        Dim Strsql As String = ""
        Dim Cmd As Cl_EjecutarSQL
        Dim Lector As DataTable
        Dim J As Integer
        Dim Linea As String
        Dim Ean As String
        Dim Descripcion As String

        Strsql = "Select StrAuxiliar as Ean" & vbCrLf
        Strsql += ",StrDescripcion as Descripcion" & vbCrLf
        Strsql += "From TblProductos" & vbCrLf
        Strsql += "Where  StrIdProducto <> '0'" & vbCrLf
        Strsql += Cl_FuncionesBD.GetCondCombo(TblLineas, "StrLinea") & vbCrLf



        Cmd = New Cl_EjecutarSQL(1)
        Lector = New DataTable
        Lector = Cmd.SelectSql(Strsql)
        J = 0
        Linea = "UNH+1+PRICAT:D:00A:UN'"
        Linea += "BGM'"

        'Cl_Funciones.IniciarBarrarProgreso(" ... Generando Plano Contable ... ", True)
        For J = 0 To Lector.Rows.Count - 1
            Try


                Ean = Lector.Rows(J)("Ean")
                Descripcion = Lector.Rows(J)("Descripcion")
                'Linea += "LIN+1++:" & Ean & "'"
                'Linea += "LIN+2+1+5410738377117:SRV'"
                Linea += "LIN"
                Linea += SepElemento
                Linea += CStr(J + 1)
                Linea += SepElemento
                Linea += CStr(1)
                Linea += SepElemento
                Linea += Ean
                Linea += SepCampo
                Linea += "SRV"
                Linea += SepSegmento

                Linea += "IMD+F++:::" & Descripcion & "'"

            Catch ex As Exception

            End Try




        Next J

        PPlano.WriteLine(Linea)
        PPlano.Flush()

        Cl_Funciones.PararBarraProgreso()



    End Sub
    Private Sub GeneraInvoice(ByVal PPlano As StreamWriter)
        Dim Strsql As String = ""
        Dim Cmd As Cl_EjecutarSQL
        Dim Lector As DataTable
        Dim J As Integer
        Dim Linea As String
        Dim Documento As Integer
        Dim DocumentoAnt As Integer
        Dim Registros As Integer
        Dim DTotal As Double
        Dim DIva As Double
        Dim DNeto As Double



        Strsql = "select TblDocumentos.IntDocumento as Documento" & vbCrLf
        Strsql += ",TblTerceros.StrEan as TerceroEan" & vbCrLf
        Strsql += ",TblProductos.Strauxiliar as ProductoEan" & vbCrLf
        Strsql += ",TblDetalleDocumentos.IntCantidadDoc as cantidad" & vbCrLf
        Strsql += ",TblDetalleDocumentos.IntValorUnitario as VrUnitario" & vbCrLf
        Strsql += ",TblProductos.IntIva as ProductoIva" & vbCrLf
        Strsql += ",TblDetalleDocumentos.IntValorIva as VrIva" & vbCrLf
        Strsql += ",TblDocumentos.InTTotal as Total" & vbCrLf
        Strsql += ",TblDocumentos.InTNeto as Neto" & vbCrLf
        Strsql += ",TblDocumentos.IntIva as Iva" & vbCrLf
        Strsql += "from TblDetalleDocumentos" & vbCrLf
        Strsql += "INNER JOIN TblDocumentos ON TblDetalleDocumentos.IntEmpresa = TblDocumentos.IntEmpresa And TblDetalleDocumentos.IntTransaccion = TblDocumentos.IntTransaccion And TblDetalleDocumentos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
        Strsql += "INNER JOIN TblTerceros ON TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
        Strsql += "INNER JOIN TblProductos ON TblDetalleDocumentos.StrProducto = TblProductos.StrIdproducto" & vbCrLf
        Strsql += "Where TblDocumentos.IntTransaccion = '" & TblTransaccionF.TxtClave.Text & "'" & vbCrLf
        Strsql += "And TblDocumentos.IntDocumento >= " & TxtFDocI.EditValue & vbCrLf
        Strsql += "And TblDocumentos.IntDocumento <= " & TxtFDocF.EditValue & vbCrLf



        Cmd = New Cl_EjecutarSQL(1)
        Lector = New DataTable
        Lector = Cmd.SelectSql(Strsql)
        J = 0
        Linea = "UNH+ME000001+INVOIC:D:01B:UN:EAN010'"
        Registros = 0
        DocumentoAnt = 0
        'Cl_Funciones.IniciarBarrarProgreso(" ... Generando Plano Contable ... ", True)
        For J = 0 To Lector.Rows.Count - 1
            Try
                Documento = Lector.Rows(J)("Documento")
                If Documento <> DocumentoAnt Then

                    If DocumentoAnt > 0 Then
                        Linea += "UNS(+S)"
                        Linea += SepSegmento
                        Linea += "CNT+2:"
                        Linea += CStr(Registros)
                        Linea += SepSegmento
                        Linea += "MOA+86:"
                        Linea += CStr(DTotal)
                        Linea += SepSegmento
                        Linea += "MOA+79:"
                        Linea += CStr(DNeto)
                        Linea += SepSegmento
                        Linea += "MOA+176:"
                        Linea += CStr(DIva)
                        Linea += SepSegmento
                    End If






                    Linea += "BGM+380+" & CStr(Documento) & "'"
                    Linea += "DTM+137:"
                    Linea += Year(Now) & Month(Now) & Cl_FuncionesFecha.Dia2(Now) & ":"
                    Linea += "'"
                    Linea += "NAD+BY+"
                    Linea += Lector.Rows(J)("TerceroEan")
                    Linea += "::9'"
                    Linea += "NAD+SU+"
                    Linea += Cl_FuncionesBD.GetEmpresaCampoString("StrEan")
                    Linea += "::9'"
                    Linea += "NAD+DP+"
                    Linea += Lector.Rows(J)("TerceroEan")
                    Linea += "::9'"
                    Registros = 0
                    DTotal = Lector.Rows(J)("Total")
                    DNeto = Lector.Rows(J)("Neto")
                    DIva = Lector.Rows(J)("Iva")


                End If
                Registros = Registros + 1
                Linea += "LIN"
                Linea += SepElemento
                Linea += CStr(Registros)
                Linea += SepElemento
                Linea += SepElemento
                Linea += Lector.Rows(J)("ProductoEan")
                Linea += SepCampo
                Linea += "SRV"
                Linea += SepSegmento

                Linea += "QTY+47"
                Linea += SepCampo
                Linea += CStr(Lector.Rows(J)("Cantidad"))
                Linea += SepSegmento

                Linea += "PRI+AAB"
                Linea += SepCampo
                Linea += CStr(Lector.Rows(J)("VrUnitario"))
                Linea += SepCampo
                Linea += "CA"
                Linea += SepSegmento

                Linea += "TAX+7+VAT+++"
                Linea += SepCampo
                Linea += SepCampo
                Linea += SepCampo
                Linea += CStr(Lector.Rows(J)("ProductoIva"))
                Linea += SepElemento
                Linea += "S"
                Linea += SepSegmento

                Linea += "MOA+124"
                Linea += SepCampo
                Linea += CStr(Lector.Rows(J)("VrIva"))
                Linea += SepSegmento




                'MOA+124:453.60'


            Catch ex As Exception

            End Try



            DocumentoAnt = Documento
        Next J
        If DocumentoAnt > 0 Then
            Linea += "UNS(+S)"
            Linea += SepSegmento
            Linea += "CNT+2:"
            Linea += CStr(Registros)
            Linea += SepSegmento
            Linea += "MOA+86:"
            Linea += CStr(DTotal)
            Linea += SepSegmento
            Linea += "MOA+79:"
            Linea += CStr(DNeto)
            Linea += SepSegmento
            Linea += "MOA+176:"
            Linea += CStr(DIva)
            Linea += SepSegmento
        End If

        PPlano.WriteLine(Linea)
        PPlano.Flush()

        Cl_Funciones.PararBarraProgreso()



    End Sub


End Class