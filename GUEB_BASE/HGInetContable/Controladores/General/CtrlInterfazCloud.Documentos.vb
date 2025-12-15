Imports ConexionDatosHGInet
Imports FworkHgi
Imports LibreriaGlobalHGInet
Imports LibreriaGlobalHGInet.General
Imports LibreriaGlobalHGInet.Peticiones
Imports LibreriaGlobalHGInet.RegistroLog
Imports Newtonsoft.Json

Public Class CtrlInterfazCloud

    Public Function ObtenerDocumentos(ByVal Transaccion As String, ByVal DatFechaI As DateTime, ByVal DatFechaF As DateTime, ByVal Documento As String, ByVal tercero As String, ByVal tipo_doc As Integer) As Object

        Try
            If String.IsNullOrEmpty(Transaccion) Then
                Transaccion = "*"
            End If

            If DatFechaI > DatFechaF Then
                Throw New ApplicationException("Fechas invalidas")
            End If
            If tipo_doc = 0 Then
                Dim Consulta As New ClienteRest(Of Object)(String.Format("{0}api/DocumentosInterfaz/ConsultaInterfaz?codigo_transaccion={1}&fecha_inicial={2}&fecha_final={3}&numero_documento={4}&incluye_sincronizado={5}", Forma.respuesta_licencia.IP, Transaccion, DatFechaI, DatFechaF, Documento, Forma.incluir_existentes), 1, Forma.respuesta_autenticacion.JwtToken)
                Dim Datos As Object = Consulta.GET()
                If Consulta.CodHttp <> 200 Then
                    If (Datos.Equals("El usuario no tiene permisos para la ejecución")) Then
                        Throw New ApplicationException(Datos)
                    Else
                        Return ""
                    End If
                Else
                    Return Datos
                End If
            ElseIf tipo_doc = 1 Then
                Dim Consulta As New ClienteRest(Of Object)(String.Format("{0}api/DocPagosInterfaz/ConsultaInterfaz?codigo_transaccion={1}&fecha_inicial={2}&fecha_final={3}&numero_documento={4}&incluye_sincronizado={5}", Forma.respuesta_licencia.IP, Transaccion, DatFechaI, DatFechaF, Documento, Forma.incluir_existentes), 1, Forma.respuesta_autenticacion.JwtToken)
                Dim Datos As Object = Consulta.GET()
                If Consulta.CodHttp <> 200 Then
                    If (Datos.Equals("El usuario no tiene permisos para la ejecución")) Then
                        Throw New ApplicationException(Datos)
                    Else
                        Return ""
                    End If
                Else
                    Return Datos
                End If
            ElseIf tipo_doc = 2 Then
                Dim Consulta As New ClienteRest(Of Object)(String.Format("{0}api/DocumentosInterfaz/ConsultaGastoInterfaz?codigo_transaccion={1}&fecha_inicial={2}&fecha_final={3}&numero_documento={4}&incluye_sincronizado={5}", Forma.respuesta_licencia.IP, Transaccion, DatFechaI, DatFechaF, Documento, Forma.incluir_existentes), 1, Forma.respuesta_autenticacion.JwtToken)
                Dim Datos As Object = Consulta.GET()
                If Consulta.CodHttp <> 200 Then
                    If (Datos.Equals("El usuario no tiene permisos para la ejecución")) Then
                        Throw New ApplicationException(Datos)
                    Else
                        Return ""
                    End If
                Else
                    Return Datos
                End If
            End If



        Catch ex As Exception
            Cl_FuncionesForms.MensajeError(ex.Message)
            Throw ex
        End Try

        Return ""

    End Function

    ''' <summary>
    ''' Carga grid con la lista de documentos
    ''' </summary>
    ''' <param name="estado">estado Marcado o Desmarcado</param>
    Public Sub cargarGridDocumentos(estado As Boolean, ByVal tipo_documento As Integer)

        Try


            Dim ListaDetalleDoc As Object = New List(Of Object)
            Dim item As Object
            Forma.detalles = New DataTable()
            Forma.pagos = New DataTable()
            Dim view_docs As DataTable = New DataTable
            Dim view_det As DataTable = New DataTable
            Dim view_pago As DataTable = New DataTable

            If tipo_documento = 1 Then
                Forma.documentos = Forma.documentos_pagos
            ElseIf tipo_documento = 2 Then
                Forma.documentos = Forma.documentos_causa
            End If

            For Each row As DataRow In Forma.documentos.Rows

                item = (row("detalles"))
                Dim dr As String = JsonConvert.SerializeObject(item)
                Dim dt As DataTable = JsonConvert.DeserializeObject(Of DataTable)(dr)

                Try
                    For i As Integer = 0 To dt.Columns.Count - 1
                        Forma.detalles.Columns.Add(dt.Columns(i).ColumnName)
                    Next
                Catch ex As Exception
                End Try

                For i As Integer = 0 To dt.Rows.Count - 1
                    Forma.detalles.Rows.Add(dt.Rows(i).ItemArray)
                Next

                If tipo_documento <= 1 Then

                    Try

                        item = (row("pagos"))
                        Dim drP As String = JsonConvert.SerializeObject(item)
                        Dim dtP As DataTable = JsonConvert.DeserializeObject(Of DataTable)(drP)

                        Try
                            For i As Integer = 0 To dtP.Columns.Count - 1
                                Forma.pagos.Columns.Add(dtP.Columns(i).ColumnName)
                            Next
                        Catch ex As Exception
                        End Try

                        For i As Integer = 0 To dtP.Rows.Count - 1
                            Forma.pagos.Rows.Add(dtP.Rows(i).ItemArray)
                        Next

                    Catch ex As Exception

                    End Try

                End If

            Next

            'se quita columna que trae objeto que indica los tipos de campos del objeto
            Try
                Forma.documentos.Columns.Remove("$type")
            Catch ex As Exception

            End Try

            Forma.documentos.Columns.Remove("detalles")
            'se valida si no tiene pagos  no genere error
            Try
                If tipo_documento <= 1 Then
                    Forma.documentos.Columns.Remove("pagos")
                End If
            Catch ex As Exception

            End Try


            Forma.TablaEncabezado = Forma.documentos.Copy()
            Forma.TablaEncabezado.Columns.Add("Contabilizado", GetType(Int32))
            Forma.TablaEncabezado.Columns.Add("Resultado", GetType(String))

            Forma.documentos.Columns.Remove("Contabilizar")

            Try
                Forma.detalles.Columns.Remove("$type")
            Catch ex As Exception

            End Try

            'Se duplican para poder controlar la vista segun las columnas que quiero mostrar
            view_docs = Forma.documentos.Copy()
            view_det = Forma.detalles.Copy()

            view_docs.Columns.Remove("IdSeguridad")
            view_docs.Columns.Remove("IntEmpresa")
            view_docs.Columns.Remove("IntAno")

            view_det.Columns.Remove("IdSeguridad")
            view_det.Columns.Remove("IntEmpresa")

            If tipo_documento <= 1 Then

                Try
                    Forma.pagos.Columns.Remove("$type")
                    view_pago = Forma.pagos.Copy()
                    view_pago.Columns.Remove("IdSeguridad")
                    view_pago.Columns.Remove("IntEmpresa")
                Catch ex As Exception

                End Try
            End If



            If tipo_documento = 0 Then

                'Aqui los agreo a un data set para crear la relacion
                Forma.DataSetDocumentos.Tables.Add(Forma.TablaEncabezado)
                Forma.DataSetDocumentos.Tables.Add(view_docs)
                Forma.DataSetDocumentos.Tables.Add(view_det)
                Forma.DataSetDocumentos.Tables.Add(view_pago)

                'Aqui creo la relacion entre las tablas
                Try
                    Dim keyColumn As DataColumn = Forma.DataSetDocumentos.Tables("Table1").Columns("IntDocumento")
                    Dim foreignKeyColumn As DataColumn = Forma.DataSetDocumentos.Tables("Table2").Columns("IntDocumento")
                    Forma.DataSetDocumentos.Relations.Add("Documento", keyColumn, foreignKeyColumn)
                Catch ex As Exception
                    Dim mensaje = ex.Message
                End Try

                Try
                    Dim keyColumn1 As DataColumn = Forma.DataSetDocumentos.Tables("Table2").Columns("IntDocumento")
                    Dim foreignKeyColumn1 As DataColumn = Forma.DataSetDocumentos.Tables("Table3").Columns("IntDocumento")
                    Forma.DataSetDocumentos.Relations.Add("Detalles", keyColumn1, foreignKeyColumn1)
                Catch ex As Exception
                    Dim mensaje = ex.Message
                End Try

                If view_pago.Rows.Count > 0 Then

                    Try
                        Dim keyColumn1 As DataColumn = Forma.DataSetDocumentos.Tables("Table2").Columns("IntDocumento")
                        Dim foreignKeyColumn1 As DataColumn = Forma.DataSetDocumentos.Tables("Table4").Columns("IntDocumento")
                        Forma.DataSetDocumentos.Relations.Add("Pago", keyColumn1, foreignKeyColumn1)
                    Catch ex As Exception
                        Dim mensaje = ex.Message
                    End Try
                End If

            ElseIf tipo_documento = 1 Then

                'Aqui los agreo a un data set para crear la relacion
                Forma.DataSetDocPagos.Tables.Add(Forma.TablaEncabezado)
                Forma.DataSetDocPagos.Tables.Add(view_docs)
                Forma.DataSetDocPagos.Tables.Add(view_det)
                Forma.DataSetDocPagos.Tables.Add(view_pago)

                'Aqui creo la relacion entre las tablas
                Try
                    Dim array_keycolumn = New DataColumn(1) {}
                    array_keycolumn(0) = Forma.DataSetDocPagos.Tables("Table1").Columns("IntDocumento")
                    array_keycolumn(1) = Forma.DataSetDocPagos.Tables("Table1").Columns("IntTipoRecibo")

                    Dim array_foreignkeycolumn = New DataColumn(1) {}
                    array_foreignkeycolumn(0) = Forma.DataSetDocPagos.Tables("Table2").Columns("IntDocumento")
                    array_foreignkeycolumn(1) = Forma.DataSetDocPagos.Tables("Table2").Columns("IntTipoRecibo")

                    Forma.DataSetDocPagos.Relations.Add("Documento", array_keycolumn, array_foreignkeycolumn)

                Catch ex As Exception
                    Dim mensaje = ex.Message
                End Try

                Try
                    Dim array_keycolumn = New DataColumn(1) {}
                    array_keycolumn(0) = Forma.DataSetDocPagos.Tables("Table2").Columns("IntDocumento")
                    array_keycolumn(1) = Forma.DataSetDocPagos.Tables("Table2").Columns("IntTipoRecibo")

                    Dim array_foreignkeycolumn = New DataColumn(1) {}
                    array_foreignkeycolumn(0) = Forma.DataSetDocPagos.Tables("Table3").Columns("IntRecibo")
                    array_foreignkeycolumn(1) = Forma.DataSetDocPagos.Tables("Table3").Columns("IntTipoRecibo")

                    Forma.DataSetDocPagos.Relations.Add("Detalles", array_keycolumn, array_foreignkeycolumn)


                Catch ex As Exception
                    Dim mensaje = ex.Message
                End Try

                Try
                    'Dim keyColumn1 As DataColumn = Forma.DataSetDocPagos.Tables("Table2").Columns("IntDocumento")
                    'Dim foreignKeyColumn1 As DataColumn = Forma.DataSetDocPagos.Tables("Table4").Columns("IntRecibo")
                    'Forma.DataSetDocPagos.Relations.Add("pagos", keyColumn1, foreignKeyColumn1)

                    Dim array_keycolumn = New DataColumn(1) {}
                    array_keycolumn(0) = Forma.DataSetDocPagos.Tables("Table2").Columns("IntDocumento")
                    array_keycolumn(1) = Forma.DataSetDocPagos.Tables("Table2").Columns("IntTipoRecibo")

                    Dim array_foreignkeycolumn = New DataColumn(1) {}
                    array_foreignkeycolumn(0) = Forma.DataSetDocPagos.Tables("Table4").Columns("IntRecibo")
                    array_foreignkeycolumn(1) = Forma.DataSetDocPagos.Tables("Table4").Columns("IntTipoRecibo")

                    Forma.DataSetDocPagos.Relations.Add("pagos", array_keycolumn, array_foreignkeycolumn)

                Catch ex As Exception
                    Dim mensaje = ex.Message
                End Try

            ElseIf tipo_documento = 2 Then

                'Aqui los agreo a un data set para crear la relacion
                Forma.DataSetDocCausa.Tables.Add(Forma.TablaEncabezado)
                Forma.DataSetDocCausa.Tables.Add(view_docs)
                Forma.DataSetDocCausa.Tables.Add(view_det)

                'Aqui creo la relacion entre las tablas
                Try
                    Dim keyColumn As DataColumn = Forma.DataSetDocCausa.Tables("Table1").Columns("IntDocumento")
                    Dim foreignKeyColumn As DataColumn = Forma.DataSetDocCausa.Tables("Table2").Columns("IntDocumento")
                    Forma.DataSetDocCausa.Relations.Add("Documento", keyColumn, foreignKeyColumn)
                Catch ex As Exception
                    Dim mensaje = ex.Message
                End Try

                Try
                    Dim keyColumn1 As DataColumn = Forma.DataSetDocCausa.Tables("Table2").Columns("IntDocumento")
                    Dim foreignKeyColumn1 As DataColumn = Forma.DataSetDocCausa.Tables("Table3").Columns("IntDocumento")
                    Forma.DataSetDocCausa.Relations.Add("Detalles", keyColumn1, foreignKeyColumn1)
                Catch ex As Exception
                    Dim mensaje = ex.Message
                End Try

            End If

            'Se indica que quiero mostrar del grid principal
            If tipo_documento = 0 Then

                Forma.DgrDocInterfaz.DataSource = Forma.DataSetDocumentos.Tables("Table1")
                Forma.DgrDocInterfaz.GridView1.Columns("Contabilizar").Width = 50
                Forma.DgrDocInterfaz.GridView1.Columns("IdSeguridad").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntEmpresa").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntAno").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("StrTerceroAux").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntBodega").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("StrClase").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("StrSucursal").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("StrCCosto").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("StrSubCCosto").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntDocRef").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("StrLocal").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntValor").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntSubtotal").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntDDescuento").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntIva").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntVrImpuesto1").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntFletes").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntIntereses").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntTotal").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntRetFte").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntRetCree").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntRetIva").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntRetIca").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntNeto").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntCostoAgregado").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntCambio").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("StrObservaciones").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntInteres").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntCartera").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntValorPar1").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntValorPar2").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntValorPar3").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("IntValorPar4").Visible = False

                Forma.DgrDocInterfaz.GridView1.Columns("Contabilizado").Visible = False
                Forma.DgrDocInterfaz.GridView1.Columns("Resultado").Width = 400
                Forma.DgrDocInterfaz.PonerFormatoColumna("Pdf", Forma.FormatoBtn)

            ElseIf tipo_documento = 1 Then

                Forma.DgrDocPagoInterfaz.DataSource = Forma.DataSetDocPagos.Tables("Table1")
                Forma.DgrDocPagoInterfaz.GridView1.Columns("Contabilizar").Width = 50
                Forma.DgrDocPagoInterfaz.GridView1.Columns("IdSeguridad").Visible = False
                Forma.DgrDocPagoInterfaz.GridView1.Columns("IntEmpresa").Visible = False
                Forma.DgrDocPagoInterfaz.GridView1.Columns("IntAno").Visible = False
                Forma.DgrDocPagoInterfaz.GridView1.Columns("IntPeriodo").Visible = False
                'Forma.DgrDocPagoInterfaz.GridView1.Columns("IntRegistro").Visible = False
                Forma.DgrDocPagoInterfaz.GridView1.Columns("Contabilizado").Visible = False
                Forma.DgrDocPagoInterfaz.GridView1.Columns("Resultado").Width = 400
                'Forma.DgrDocInterfaz.PonerFormatoColumna("Pdf", Forma.FormatoBtn)

            ElseIf tipo_documento = 2 Then

                'Forma.DgrDocCausaInterfaz = New HgiGrid
                Forma.DgrDocCausaInterfaz.DataSource = Forma.DataSetDocCausa.Tables("Table1")
                Forma.DgrDocCausaInterfaz.GridView1.Columns("Contabilizar").Width = 50
                Forma.DgrDocCausaInterfaz.GridView1.Columns("IdSeguridad").Visible = False
                Forma.DgrDocCausaInterfaz.GridView1.Columns("IntEmpresa").Visible = False
                Forma.DgrDocCausaInterfaz.GridView1.Columns("IntAno").Visible = False
                Forma.DgrDocCausaInterfaz.GridView1.Columns("IntPeriodo").Visible = False
                Forma.DgrDocCausaInterfaz.GridView1.Columns("StrClase").Visible = False
                Forma.DgrDocCausaInterfaz.GridView1.Columns("StrSucursal").Visible = False
                Forma.DgrDocCausaInterfaz.GridView1.Columns("StrCCosto").Visible = False
                Forma.DgrDocCausaInterfaz.GridView1.Columns("StrSubCCosto").Visible = False
                Forma.DgrDocCausaInterfaz.GridView1.Columns("IntValor").Visible = False
                Forma.DgrDocCausaInterfaz.GridView1.Columns("IntIva").Visible = False
                Forma.DgrDocCausaInterfaz.GridView1.Columns("IntRetFte").Visible = False
                Forma.DgrDocCausaInterfaz.GridView1.Columns("IntRetCree").Visible = False
                Forma.DgrDocCausaInterfaz.GridView1.Columns("IntRetIva").Visible = False
                Forma.DgrDocCausaInterfaz.GridView1.Columns("IntRetIca").Visible = False
                Forma.DgrDocCausaInterfaz.GridView1.Columns("IntNeto").Visible = False
                Forma.DgrDocCausaInterfaz.GridView1.Columns("Contabilizado").Visible = False
                Forma.DgrDocCausaInterfaz.GridView1.Columns("Resultado").Width = 400

            End If

            'para no estar cambiando segun el tipo de documento se hace con el mismo datatable y lo vuelvo a poner en blanco
            If tipo_documento = 1 Or tipo_documento = 2 Then
                Forma.documentos = New DataTable()
            End If




        Catch ex As Exception
            Dim mensaje_error As String = String.Format("Error procesando Documentos consultados - {0}", ex.Message)

            If ex.InnerException IsNot Nothing Then
                mensaje_error = String.Format("{0}. {1}", mensaje_error, ex.InnerException.Message)
            End If
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeError(mensaje_error)

        End Try

    End Sub

    Public Sub ActualizarTablasTmp(ByVal tipo_documento As Integer)

        For Each doc As DataRow In Forma.TablaEncabezado.Rows

            Dim Ejecuta As String = ""
            Dim StrSql As String = ""

            If tipo_documento = 0 Then

                StrSql = String.Format("INSERT INTO TMPInterfazTblDocumentos (	Intempresa,	IntTransaccion,	IntDocumento,	IntAno,	IntPeriodo,	DatFecha,	StrTercero,	StrTerceroAux,	IntBodega,	StrClase,	StrSucursal,	StrCCosto,	StrSubCCosto,	IntDocRef,	StrLocal,	IntValor,	IntSubtotal,	IntDDescuento,	IntIva,	IntVrImpuesto1,	IntFletes,	IntIntereses,	IntTotal,	IntRetFte,	IntRetCree,	IntRetIva,	IntRetIca,	IntNeto,	IntCostoAgregado,	IntCambio,	StrObservaciones,	IntInteres,	IntCartera,	IntValorPar1,	IntValorPar2,	IntValorPar3,	IntValorPar4,	IdSeguridad, Resultado, Contabilizado, IntEstado) VALUES (
																					{0},		'{1}',			{2},		{3},		{4},	'{5}',		'{6}',			'{7}',		'{8}',		'{9}',		'{10}',			'{11}',			'{12}',		{13},		'{14}',		{15},			{16},			{17},		{18},		{19},		{20},			{21},		{22},		{23},		{24},		{25},		{26},		{27},				{28},		{29},				'{30}',			{31},	{32},			{33},			{34},			{35},			{36},		'{37}',		'{38}',		'{39}', '{40}')",
                                   Cl_VariablesGlobales.EmpresaActual, doc("IntTransaccion"), doc("IntDocumento"), doc("IntAno"), doc("IntPeriodo"), doc("DatFecha"), doc("StrTercero"), doc("StrTerceroAux"), doc("IntBodega"), doc("StrClase"), doc("StrSucursal"), doc("StrCCosto"), doc("StrSubCCosto"), doc("IntDocRef"), doc("StrLocal"), doc("IntValor"), doc("IntSubtotal"), doc("IntDDescuento"), doc("IntIva"), doc("IntVrImpuesto1"), doc("IntFletes"), doc("IntIntereses"), doc("IntTotal"), doc("IntRetFte"), doc("IntRetCree"), doc("IntRetIva"), doc("IntRetIca"), doc("IntNeto"), doc("IntCostoAgregado"), doc("IntCambio"), doc("StrObservaciones"), doc("IntInteres"), doc("IntCartera"), doc("IntValorPar1"), doc("IntValorPar2"), doc("IntValorPar3"), doc("IntValorPar4"), doc("IdSeguridad"), doc("Resultado"), 0, 0)

            ElseIf tipo_documento = 1 Then

                StrSql = String.Format("INSERT INTO TMPInterfazTblDocumentos (	Intempresa,	IntTipoRecibo,	IntRecibo, IntAno, IntPeriodo, DatFecha,	StrTercero,	IntPago, IntDiferencia,	StrObservaciones, IdSeguridad, Resultado, Contabilizado, IntEstado) VALUES (
																					{0},		'{1}',			{2},		{3},	{4},		'{5}',		'{6}',	 {7},		{8},		'{9}',				'{10}',		'{11}',		'{12}',			{13}	)",
                                                                             Cl_VariablesGlobales.EmpresaActual, doc("IntTipoRecibo"), doc("IntDocumento"), doc("IntAno"), doc("IntPeriodo"), doc("DatFecha"), doc("StrTercero"), doc("IntPago"), doc("IntDiferencia"), doc("StrObservaciones"), doc("IdSeguridad"), doc("Resultado"), 0, 0)

            ElseIf tipo_documento = 2 Then

                StrSql = String.Format("INSERT INTO TMPInterfazTblDocumentos (	Intempresa,	IntTransaccion,	IntDocumento,	IntAno,	IntPeriodo,	DatFecha,	StrTercero,	StrClase,	StrSucursal,	StrCCosto,	StrSubCCosto,	IntDocRef,		IntValor,	IntSubtotal, IntIva,	IntTotal,	IntRetFte,	IntRetCree,	IntRetIva,	IntRetIca,	IntNeto, StrObservaciones,	IdSeguridad, Resultado, Contabilizado, IntEstado, IntOtrosCobros) VALUES (
																					{0},		'{1}',			{2},		{3},		{4},		'{5}',		'{6}',		'{7}',		'{8}',			'{9}',		'{10}',			'{11}',			{12},		{13},		{14},	{15},			{16},		{17},		{18},		{19},	{20},			'{21}',		'{22}',		'{23}',		'{24}',			{25},		{26})",
                                    Cl_VariablesGlobales.EmpresaActual, doc("IntTransaccion"), doc("IntDocumento"), doc("IntAno"), doc("IntPeriodo"), doc("DatFecha"), doc("StrTercero"), doc("StrClase"), doc("StrSucursal"), doc("StrCCosto"), doc("StrSubCCosto"), doc("IntDocRef"), doc("IntValor"), doc("IntSubtotal"), doc("IntIva"), doc("IntTotal"), doc("IntRetFte"), doc("IntRetCree"), doc("IntRetIva"), doc("IntRetIca"), doc("IntNeto"), doc("StrObservaciones"), doc("IdSeguridad"), doc("Resultado"), 0, 0, 0)


            End If


            Ejecuta = Cl_Funciones.EjecutaInstruccion(StrSql, 0)

            If Ejecuta <> "OK" Then
                Ejecuta = Ejecuta
                Cl_FuncionesForms.MensajeError(Ejecuta)
                Throw New ApplicationException(Ejecuta)
            End If

        Next

        For Each det As DataRow In Forma.detalles.Rows

            Dim Ejecuta As String = ""
            Dim StrSql As String = ""

            If tipo_documento = 0 Then

                Dim gratis As Integer = 0
                If det("IntGratis") = True Then
                    gratis = 1
                End If

                StrSql = String.Format("INSERT INTO TMPInterfazTblDetalleDocumentos (	IntEmpresa,	IntTransaccion,	IntDocumento,	StrProducto,	IntValorTotal,	IntValorDescuento,	IntValorIva,	IntVrImpuesto1,	IntValorCosto,	IntCostoAgregado,	IntReteFte,	StrSucursal,	StrCCosto,	StrSubCCosto,	StrDescripcion1,	StrTercero,	IntGratis,	IntVlrBaseImpto,	IdSeguridad, StrClase_det, IntIdIva, IntIdImpuesto1, IntIdRetencion, StrActivoFijo, IntIdImpuesto2, IntVrImpuesto2) VALUES (
																								{0},		'{1}',			{2},			'{3}',			{4},				{5},			{6},				{7},		{8},				{9},		{10},		'{11}',			'{12}',		'{13}',				'{14}',			'{15}',		{16},				{17},		'{18}',			'{19}',	'{20}',			'{21}',		'{22}', '{23}', '{24}', '{25}')",
                                                                                         Cl_VariablesGlobales.EmpresaActual, det("IntTransaccion"), det("IntDocumento"), det("StrProducto"), det("IntValorTotal"), det("IntValorDescuento"), det("IntValorIva"), det("IntVrImpuesto1"), det("IntValorCosto"), det("IntCostoAgregado"), det("IntReteFte"), det("StrSucursal"), det("StrCCosto"), det("StrSubCCosto"), det("StrDescripcion1"), det("StrTercero"), gratis, det("IntVlrBaseImpto"), det("IdSeguridad"), det("StrClase_det"), det("IntIdIva"), det("IntIdImpuesto1"), det("IntIdRetencion"), "0", det("IntIdImpuesto2"), det("IntVrImpuesto2"))

            ElseIf tipo_documento = 1 Then

                StrSql = String.Format("INSERT INTO TMPInterfazTblDetalleDocumentos (	IntEmpresa,	IntTipoRecibo,	IntRecibo,	IntRegistro, IntTransaccion, IntDocumento, IntCuota, StrConcepto, StrGrupo,	IntPago, IntNaturaleza,	StrCuentaPCGA, StrCuentaNIIF, StrSucursal, StrCCosto, StrSubCCosto,	StrDetalle,	IntBase, IntBase2, IntDocRef, IdSeguridad, StrTipoCartera, IntGrupo, StrTercero, StrDesConcepto) VALUES (
																							{0},		'{1}',			{2},		{3},			'{4}',		{5},		 {6},		'{7}',		'{8}',	 {9},		{10},		 '{11}',		 '{12}',		'{13}',		'{14}',		'{15}',		  '{16}',	{17},	  {18},		'{19}',	   '{20}',			'{21}',		'{22}',		'{23}',		'{24}')",
                                                                                         Cl_VariablesGlobales.EmpresaActual, det("IntTipoRecibo"), det("IntRecibo"), det("IntRegistro"), det("IntTransaccion"), det("IntDocumento"), det("IntCuota"), det("StrConcepto"), det("StrGrupo"), det("IntPago"), det("IntNaturaleza"), det("StrCuentaPCGA"), det("StrCuentaNIIF"), det("StrSucursal"), det("StrCCosto"), det("StrSubCCosto"), det("StrDetalle"), det("IntBase"), det("IntBase2"), det("IntDocRef"), det("IdSeguridad"), det("StrTipoCartera"), det("IntGrupo"), det("StrTercero"), det("desc_concepto"))

            ElseIf tipo_documento = 2 Then

                StrSql = String.Format("INSERT INTO TMPInterfazTblDetalleDocumentos (	IntEmpresa,	IntTransaccion,	IntDocumento, IntNaturaleza,	StrCuentaPCGA, StrCuentaNIIF, StrSucursal, StrCCosto, StrSubCCosto,	StrDetalle,	IntBase, IntBase2, StrReferencia, IdSeguridad, StrTercero, IntValor, IntRegistro, IntVrIva, IntTRet, IntVrRet, IntTRIva, IntVrRIva, StrActivo, StrTercero2) VALUES (
																							{0},		'{1}',			{2},		{3},			'{4}',			'{5}',		 '{6}',			'{7}',		'{8}',		'{9}',		{10},		{11},		 '{12}',		'{13}',		'{14}', {15},		{16},		{17},	{18},		{19},	{20},		{21},	'{22}',		'{23}')",
                                                                                         Cl_VariablesGlobales.EmpresaActual, det("IntTransaccion"), det("IntDocumento"), det("IntNaturaleza"), det("StrCuentaPCGA"), det("StrCuentaNIIF"), det("StrSucursal"), det("StrCCosto"), det("StrSubCCosto"), det("StrDetalle"), det("IntBase"), det("IntBase2"), det("StrReferencia"), det("IdSeguridad"), det("StrTercero"), det("IntValor"), det("IntRegistro"), det("IntVrIva"), det("IntTRet"), det("IntVrRet"), det("IntTRIva"), det("IntVrRIva"), det("StrActivo"), det("StrTercero2"))

            End If



            Ejecuta = Cl_Funciones.EjecutaInstruccion(StrSql, 0)

            If Ejecuta <> "OK" Then
                Ejecuta = Ejecuta
                Cl_FuncionesForms.MensajeError(Ejecuta)
                Throw New ApplicationException(Ejecuta)
            End If



        Next

        For Each pago As DataRow In Forma.pagos.Rows

            Dim Ejecuta As String = ""
            Dim StrSql As String = ""

            If tipo_documento = 0 Then
                'Se valida que no sea un pago agregado para poder procesar el objeto del servicio de happgi
                If pago("IntEmpresa") > 0 And pago("IdRegistro") > 0 Then

                    StrSql = String.Format("INSERT INTO TMPInterfazTblDocumentosPago (			IntEmpresa, IntTransaccion, IntDocumento, IntForPago, StrDocref, IdRegistro, StrBanco, StrTransref, IntDenominacion, IntCant, IntPuntos, IntValorUni, IntValor, IdSeguridad, StrObservaciones) VALUES (
																								{0},		'{1}',			{2},		{3},		'{4}',		{5},		'{6}',		'{7}',		{8},			{9},	{10},		{11},	   {12},	  '{13}',		  '{14}')",
                                                                                         Cl_VariablesGlobales.EmpresaActual, pago("IntTransaccion"), pago("IntDocumento"), pago("IntForPago"), pago("StrDocref"), pago("IdRegistro"), pago("StrBanco"), pago("StrTransref"), pago("IntDenominacion"), pago("IntCant"), pago("IntPuntos"), pago("IntValorUni"), pago("IntValor"), pago("IdSeguridad"), pago("StrObservaciones"))

                    Ejecuta = Cl_Funciones.EjecutaInstruccion(StrSql, 0)

                Else
                    Ejecuta = "OK"
                End If


            ElseIf tipo_documento = 1 Then
                'Se valida que no sea un movimiento bancario agregado para poder procesar el objeto del servicio de happgi
                If pago("IntEmpresa") > 0 And pago("Intregistro") > 0 Then

                    StrSql = String.Format("INSERT INTO TMPInterfazTblDocumentosPago (	IntEmpresa,	IntTipoRecibo,	IntRecibo,	IntRegistro, StrDocumento, IntForPago, StrBanco, IntNaturaleza, IntValor, IntSaldo, IdSeguridad, StrCuentaPCGA, StrCuentaNIIF, StrTercero, StrCCosto) VALUES (
																						{0},		'{1}',		  {2},		  {3},			'{4}',		  {5},		 '{6}',		{7},		 {8},		{9},		'{10}',		'{11}',			'{12}', '{13}', '{14}')",
                                                                             Cl_VariablesGlobales.EmpresaActual, pago("IntTipoRecibo"), pago("IntRecibo"), pago("IntRegistro"), pago("StrDocumento"), pago("IntForPago"), pago("StrBanco"), pago("IntNaturaleza"), pago("IntValor"), pago("IntSaldo"), pago("IdSeguridad"), pago("CuentaPCGA"), pago("CuentaNIIF"), pago("StrTercero"), pago("StrCCosto"))

                    Ejecuta = Cl_Funciones.EjecutaInstruccion(StrSql, 0)

                Else
                    Ejecuta = "OK"
                End If

            End If


            If Ejecuta <> "OK" Then
                Ejecuta = Ejecuta
                Cl_FuncionesForms.MensajeError(Ejecuta)
                Throw New ApplicationException(Ejecuta)
            End If



        Next


    End Sub


    ''' <summary>
    ''' Proceso para el envió de la lista de guid de los documentos y causaciones para actualizar el estado de contabilidad
    ''' </summary>
    ''' <param name="lista_de_documentos">Lista de Guid de Documentos</param>
    Public Sub ActualizarDocumentosContabilizados(lista_de_documentos As List(Of Guid))
        Dim StrSql As String
        Try

            Dim Consulta As New ClienteRest(Of List(Of Guid))(String.Format("{0}api/DocumentosInterfaz/ActualizarContabilizados", Forma.respuesta_licencia.IP), 1, Forma.respuesta_autenticacion.JwtToken)

            Dim Datos As Object = Consulta.POST(lista_de_documentos)
            If Consulta.CodHttp <> 200 Then
                Cl_FuncionesForms.MensajeError("Algunos documentos no se actualizaron en los serivcios del cliente")
                Exit Sub
            Else
                For Each item As Guid In Datos
                    Try
                        StrSql = String.Format("UPDATE TblConDocumentos SET IntGestion = 2 WHERE IdSeguridad={0}", item)
                        Dim Ejecuta = Cl_Funciones.EjecutaInstruccion(StrSql, 0)
                    Catch ex As Exception
                        Cl_FuncionesForms.MensajeError(String.Format("Se ha generado un problema al intentar actualizar el documento {0}", item))
                    End Try
                Next
            End If

        Catch ex As Exception
            Cl_FuncionesForms.MensajeError("Algunos documentos no se actualizaron en los serivcios del cliente")
            Exit Sub
        End Try

    End Sub


End Class
