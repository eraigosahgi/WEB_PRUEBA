Imports System.IO
Public Class HgiArchivosInterfaz
    Public Event Exporto()
    Public Event Importo()
    Private _titulo As String = "Default" 'Nombre del lbl'
    Private _tabla As String = "Default" 'Nombre del lbl'
    Public ruta As String = ""
    Public Extension As String = "Archivos Excel(*.xls)|*.xls"
    Public Condicion As String = ""
    Public opcion_archivo As Integer


    ''' <summary>
    ''' Consulta o asigna el titulo de combo
    ''' </summary>
    ''' <value>String</value>
    ''' <returns>String</returns>
    ''' <remarks></remarks>
    Public Property titulo() As String
        Get
            titulo = _titulo
        End Get
        Set(ByVal Value As String)
            _titulo = Value
            'GrTitulo.Text = Value
        End Set
    End Property

    ''' <summary>
    ''' Tabla a operar
    ''' </summary>
    ''' <value>String</value>
    ''' <returns>String</returns>
    ''' <remarks></remarks>
    Public Property tabla() As String
        Get
            tabla = _tabla
        End Get
        Set(ByVal Value As String)
            _tabla = Value
        End Set
    End Property

    ''' <summary>
    ''' Buscar Ruta
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub HgiBtnBuscarRuta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiBtnBuscarRuta.Click
        GetExtension()
        Select Case HgiRGOperacion.SelectedIndex
            'Exportación
            Case 0
                ruta = MostarDialogoExportar(_titulo, Extension)
                TxtRuta.Text = ruta

                'Importación
            Case 1
                ruta = Cl_Funciones.MostarDialogoImportar1(_titulo, Extension)
                TxtRuta.Text = ruta

                'Generar plantilla
            Case 2
                ruta = MostarDialogoExportar("Plantilla_" & _titulo, Extension)
                TxtRuta.Text = ruta
        End Select

    End Sub
    ''' <summary>
    ''' Captura la extension del archivo a exportar o importar
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GetExtension()
        Select Case HgiRGFormato.SelectedIndex
            'Excel
            Case 0
                Extension = "Archivos Excel(*.xls)|*.xls"
                'Xml
            Case 1
                Extension = "Archivos Xml(*.xml)|*.xml"
            Case 2
                Extension = "Archivos Texto(*.Txt)|*.Txt"
        End Select
    End Sub
    ''' <summary>
    ''' Mostrar cuadro de dialogo de gauardar
    ''' </summary>
    ''' <param name="title"></param>
    ''' <param name="filter"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function MostarDialogoExportar(ByVal title As String, ByVal filter As String) As String
        Dim dlg As SaveFileDialog = New SaveFileDialog()
        Dim name As String = title
        Dim n As Integer = name.LastIndexOf(".") + 1
        If n > 0 Then
            name = name.Substring(n, name.Length - n)
        End If
        dlg.InitialDirectory = Cl_VariablesGlobales.RutaTempo
        dlg.Title = "Exportar " & title
        dlg.FileName = name
        dlg.Filter = filter

        If dlg.ShowDialog = System.Windows.Forms.DialogResult.OK Then
            Return dlg.FileName
        End If
        Return ""
    End Function
    ''' <summary>
    ''' Aceptar operación
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub HgiBtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiBtnAceptar.Click
        Try
            Select Case HgiRGOperacion.SelectedIndex
                'Exportación
                Case 0
                    If ValidarRuta() Then
                        Exportar(0)
                    Else
                        Cl_FuncionesForms.MensajeAdvertencia("Ruta Invalida")
                        TxtRuta.Focus()
                    End If

                    'Importación
                Case 1
                    If ValidarRuta() Then
                        'Importar(ChkActualizar.Checked)
                        Importar(ChkActualizar.Checked)
                    Else
                        Cl_FuncionesForms.MensajeAdvertencia("La ruta no puede estar en blanco")
                        TxtRuta.Focus()
                    End If

                    'Generar plantilla
                Case 2
                    If ValidarRuta() Then
                        Exportar(1)
                    Else
                        Cl_FuncionesForms.MensajeAdvertencia("La ruta no puede estar en blanco")
                        TxtRuta.Focus()
                    End If
            End Select
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

    ''' <summary>
    ''' Valida que la ruta sea valida y no este en blanco
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function ValidarRuta() As Boolean
        If TxtRuta.Text.Length > 0 Then
            Return True
        Else
            Return False
        End If
    End Function
    Private Sub XImportar(ByVal PActualiza As Boolean)

        Dim DtImp As DataTable = Nothing
        'Dim sql As String = ""

        Cl_Funciones.IniciarBarrarProgreso("... Importando Datos ...", True, False)

        'Formato a exportar
        Select Case HgiRGFormato.SelectedIndex

            'Excel
            Case 0
                Try
                    Dim MyConnection As System.Data.OleDb.OleDbConnection
                    Dim DtSet As System.Data.DataSet
                    Dim MyCommand As System.Data.OleDb.OleDbDataAdapter
                    MyConnection = New System.Data.OleDb.OleDbConnection _
                    ("provider=Microsoft.Jet.OLEDB.4.0;" &
                    " Data Source='" & TxtRuta.Text & "'; " &
                     "Extended Properties=Excel 8.0;")
                    MyCommand = New System.Data.OleDb.OleDbDataAdapter _
                        ("select * from [" & _tabla & "$]", MyConnection)
                    MyCommand.TableMappings.Add("Table", "TestTable")
                    DtSet = New System.Data.DataSet
                    MyCommand.Fill(DtSet)
                    MyConnection.Close()
                    DtImp = DtSet.Tables(0)

                Catch ex As Exception
                    Cl_Funciones.DesplegarError(ex)
                End Try

            Case 1
                Try
                    Dim ds As New DataSet
                    ds.ReadXml(TxtRuta.Text, XmlReadMode.ReadSchema)
                    DtImp = ds.Tables(0)
                Catch ex As Exception
                    Cl_Funciones.DesplegarError(ex)
                End Try
            Case 2
                Try
                    Dim ds As New DataSet
                    ds.ReadXml(TxtRuta.Text)

                    DtImp = ds.Tables(0)
                Catch ex As Exception
                    Cl_Funciones.DesplegarError(ex)
                End Try
            Case Else
                DtImp = Nothing
        End Select


        'Importar los datos a la tabla


        'Dim nroreg As Integer = 0 'Nro de registros del archivo
        'Dim nroregingresados As Integer = 0 'Nro de registros ingresados
        'Dim nroregactualizados As Integer = 0 ' Nro de registros actualizados
        'Dim nroregnovalidos As Integer = 0 ' Nro de registros actualizados
        'Dim nroregIgnorados As Integer = 0 ' Nro de registros Ignorados
        Dim nroColorigen As Integer = 0

        'Dim sql2 As String = ""
        'Dim i, j As Integer
        'Dim campos As String = ""
        'Dim valores As String = ""
        'Dim fi As String = ""
        'Dim tipodato As String = ""
        'Dim cmd As New Cl_EjecutarSQL
        'Dim camposupd As String = ""
        Dim NCampoClave(0) As String
        'Dim campoclave As String = ""

        'Nro de registros a procesar
        'nroreg = dt.Rows.Count
        Try


            nroColorigen = DtImp.Columns.Count
            If ValidarCampoTabla(nroColorigen) Then
                Cl_Funciones.TablaCampo(_tabla, NCampoClave, "", "", 0)

                'Dim cmd As New Cl_EjecutarSQL
                Dim sql As String
                Try


                    sql = "Select  * From " & _tabla & vbCrLf
                    sql = sql & Condicion





                    Dim Cmd As New Cl_EjecutarSQL(1)
                    Dim Lector As New DataTable
                    Dim Msg As String
                    Lector = Cmd.SelectSqlDataSet(sql, "TB1").Tables(0)




                    Cl_FuncionesBD.Merge1(Lector, DtImp, NCampoClave, Not (PActualiza))
                    If Cmd.ds.HasChanges Then

                        Msg = Cmd.ActualizarDatosDataSet2("TB1")
                        Cl_Funciones.PararBarraProgreso()

                        If Msg <> "OK" Then
                            Cl_FuncionesForms.MensajeCritico(Msg)
                        Else
                            Cl_FuncionesForms.MensajeSatisfactorio("Importación Realizada")
                        End If

                    End If



                Catch ex As Exception
                    Cl_Funciones.DesplegarError(ex)
                End Try



                Cl_Funciones.PararBarraProgreso()





            Else
                Cl_Funciones.PararBarraProgreso()
                Cl_FuncionesForms.MensajeError("El nro de columnas del archivo de origen es diferente al número de columnas de la tabla de destino" & vbCrLf &
                "Favor verifique la versión del programa")
            End If


            RaiseEvent Importo()
        Catch ex As Exception

        End Try

    End Sub

    Public Sub ExportarHappgi(ByVal Tipo_consulta As Integer, ByVal tabla_afectar As String, ByVal ruta_archivo As String, ByVal tipo_archivo As Integer, ByRef Mensaje As String)

        _tabla = tabla_afectar
        TxtRuta.Text = ruta_archivo
        opcion_archivo = tipo_archivo

        Exportar(Tipo_consulta)

        Mensaje = Cl_VariablesGlobales.MensajeHappgi


    End Sub

    Private Sub Exportar(ByVal tipo As Integer)
        Dim cmd As New Cl_EjecutarSQL
        Dim sql As String
        Try

            If Cl_VariablesGlobales.IdAplicativo < 23 Then
                Cl_Funciones.IniciarBarrarProgreso("... Exportando Datos ...", True, False)

                opcion_archivo = HgiRGFormato.SelectedIndex

            End If


            If tipo = 0 Then
                sql = "Select  * From " & _tabla & vbCrLf
            Else
                sql = "Select top 1 * From " & _tabla & vbCrLf
            End If

            If _tabla.Contains("SysAudit") Then
                sql = "Select  * From " & Cl_VariablesGlobales.BaseDatosAU & vbCrLf
            End If

            Select Case _tabla

                Case "TblActividadEco"
                    sql = SqlActividadesEco()

                Case "TblBarrios"
                    sql = SqlBarrios()

                Case "TblCiudades"
                    sql = SqlCiudades()

                Case "TblClases"
                    sql = SqlClases()

                Case "TblComprobantes"
                    sql = SqlComprobantes()

                Case "TblConActivos"
                    sql = SqlConActivos()

                Case "TblConceptosNom"
                    sql = SqlConceptosNom()

                Case "TblConceptosPago"
                    sql = SqlConceptosPago()

                Case "TblContactos"
                    sql = SqlContactos()
                Case "TblDetalleInformes"
                    sql = SqlDetalleInformes()

                Case "TblEmpleados"
                    sql = SqlEmpleados()

                Case "TblEmpleadosContratos"
                    sql = SqlEmpleadosContratos()

                Case "TblEntidades"
                    sql = SqlEntidades()

                Case "TblFacturaSerie"
                    sql = SqlFacturaSerie()

                Case "TblLocales"
                    sql = SqlLocales()
                Case "TblLotes"
                    sql = sqlLotes()

                Case "TblMaximoMinimo"
                    sql = SqlMaximoMinimo()

                Case "TblOportunidades"
                    sql = SqlOportunidades()

                Case "TblParametrosContabilidadAdm"
                    sql = sqlParametrosContabilidadAdm()

                Case "TblParametrosContabilidadNom"
                    sql = sqlParametrosContabilidadNom()

                Case "TblPlanContablePCGA", "TblPlanContableNIIF"
                    sql = SqlPlanContablePCGA()

                Case "TblPresentacion"
                    sql = SqlPresentacion()

                Case "TblPresupuesto"
                    sql = SqlPresupuesto()

                Case "TblProdParametro1"
                    sql = SqlProdParametro1()

                Case "TblProductosTercero"
                    sql = SqlProdTerceros()

                Case "TblProductos"
                    sql = SqlProductos()

                Case "TblReferencias"
                    sql = SqlReferencias()

                Case "TblSectores"
                    sql = SqlSectores()

                Case "TblTerceros"
                    sql = SqlTercero()

                Case "TblTerParametro1"
                    sql = SqlTerParametro1()

                Case "TblTerParametro2"
                    sql = SqlTerParametro2()

                Case "TblTiposTercero"
                    sql = sqlTiposTercero()

                Case "TblTransacciones"
                    sql = TblTransaccion()

                Case "TblVendedores"
                    sql = sqlVendedores()

                Case "TblZonas"
                    sql = sqlZonas()

            End Select



            sql = sql & Condicion


            Dim dt As DataTable = Nothing
            dt = cmd.SelectSqlDataSet(sql, "Tb1").Tables(0)

            'Formato a exportar
            Select Case opcion_archivo
                'Excel
                Case 0
                    HgiGrid1.MDefecto()
                    HgiGrid1.DataSource = Nothing
                    Dim opc As New DevExpress.XtraPrinting.XlsExportOptions()
                    opc.ExportMode = DevExpress.XtraPrinting.XlsExportMode.SingleFile
                    opc.SheetName = _tabla
                    opc.TextExportMode = DevExpress.XtraPrinting.TextExportMode.Value


                    opc.ShowGridLines = False
                    'opc.RawDataMode = False


                    Try
                        HgiGrid1.DataSource = dt
                        Dim i As Integer
                        Dim fi As String
                        'Cambiarle el nombre a las columna ya que los separa.
                        For i = 0 To dt.Columns.Count - 1
                            fi = dt.Columns(i).ColumnName.ToString

                            'HgiGrid1.GridView1.Columns(fi).Caption = fi

                        Next

                        'Nota: solo se puede exportar máximo 255 columnas.
                        HgiGrid1.ExportToXls(TxtRuta.Text, opc)

                        If Cl_VariablesGlobales.IdAplicativo < 23 Then
                            Cl_Funciones.PararBarraProgreso()
                            If Cl_FuncionesForms.MensajeInterrogacion("Desea Abrir el archivo guardado?", False) = DialogResult.Yes Then
                                Cl_FuncionesArchivos.AbrirArchivo(TxtRuta.Text)
                            End If
                        End If



                    Catch ex As Exception
                        Cl_Funciones.DesplegarError(ex)
                    End Try

                    'Xml
                Case 1
                    Try
                        Dim xmlDoc As New StreamWriter(TxtRuta.Text, False)
                        'Dim xmlDoc As New StreamWriter(TxtRuta.Text, False, System.Text.Encoding.Unicode)
                        Try
                            cmd.ds.WriteXml(xmlDoc, XmlWriteMode.WriteSchema)
                            'cmd.ds.WriteXml(xmlDoc)
                        Catch ex As Exception

                        End Try


                        xmlDoc.Close()

                        If Cl_VariablesGlobales.IdAplicativo < 23 Then

                            Cl_Funciones.PararBarraProgreso()
                            If Cl_FuncionesForms.MensajeInterrogacion("Desea Abrir el archivo guardado?", False) = DialogResult.Yes Then
                                Cl_FuncionesArchivos.AbrirArchivo(TxtRuta.Text)
                            End If

                        End If


                    Catch ex As Exception
                        Cl_Funciones.PararBarraProgreso()
                        Cl_Funciones.DesplegarError(ex)
                    End Try
            End Select
        Catch ex As Exception

        End Try

        RaiseEvent Exporto()
    End Sub

    Private Sub Exportar1(ByVal tipo As Integer)
        Dim cmd As New Cl_EjecutarSQL
        Dim sql As String
        Try


            Cl_Funciones.IniciarBarrarProgreso("... Exportando Datos ...", True, False)

            If tipo = 0 Then
                sql = "Select  * From " & _tabla & vbCrLf
            Else
                sql = "Select top 1 * From " & _tabla & vbCrLf
            End If
            sql = sql & Condicion

            Dim dt As DataTable = Nothing
            dt = cmd.SelectSqlDataSet(sql, "Tb1").Tables(0)

            'Formato a exportar
            Select Case HgiRGFormato.SelectedIndex
                'Excel
                Case 0
                    HgiGrid1.MDefecto()
                    HgiGrid1.DataSource = Nothing
                    Dim opc As New DevExpress.XtraPrinting.XlsExportOptions()
                    opc.ExportMode = DevExpress.XtraPrinting.XlsExportMode.SingleFile
                    opc.SheetName = _tabla
                    opc.TextExportMode = DevExpress.XtraPrinting.TextExportMode.Value
                    opc.ShowGridLines = False


                    Try
                        HgiGrid1.DataSource = dt
                        Dim i As Integer
                        Dim fi As String
                        'Cambiarle el nombre a las columna ya que los separa.
                        For i = 0 To dt.Columns.Count - 1
                            fi = dt.Columns(i).ColumnName.ToString
                            HgiGrid1.GridView1.Columns(fi).Caption = fi
                        Next

                        HgiGrid1.ExportToXls(TxtRuta.Text, opc)
                        If Cl_FuncionesForms.MensajeInterrogacion("Desea Abrir el archivo guardado?", False) = DialogResult.Yes Then
                            Cl_FuncionesArchivos.AbrirArchivo(TxtRuta.Text)
                        End If
                        Cl_Funciones.PararBarraProgreso()
                    Catch ex As Exception
                        Cl_Funciones.DesplegarError(ex)
                    End Try

                    'Xml
                Case 1
                    Try
                        Dim xmlDoc As New StreamWriter(TxtRuta.Text, False, System.Text.Encoding.Unicode)
                        'cmd.ds.WriteXml(xmlDoc)

                        cmd.ds.WriteXml(xmlDoc)

                        xmlDoc.Close()
                        If Cl_FuncionesForms.MensajeInterrogacion("Desea Abrir el archivo guardado?", False) = DialogResult.Yes Then
                            Cl_FuncionesArchivos.AbrirArchivo(TxtRuta.Text)
                        End If
                        Cl_Funciones.PararBarraProgreso()
                    Catch ex As Exception
                        Cl_Funciones.PararBarraProgreso()
                        Cl_Funciones.DesplegarError(ex)
                    End Try
            End Select
        Catch ex As Exception

        End Try

        RaiseEvent Exporto()
    End Sub

    Public Sub ImportarHappgi(ByVal PActualiza As Boolean, ByVal tabla_afectar As String, ByVal ruta_archivo As String, ByVal tipo_archivo As Integer, ByRef Mensaje As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

        _tabla = tabla_afectar
        TxtRuta.Text = ruta_archivo
        opcion_archivo = tipo_archivo

        Importar(PActualiza, obj_variables_globales)

        Mensaje = Cl_VariablesGlobales.MensajeHappgi


    End Sub

    Private Sub Importar(ByVal PActualiza As Boolean, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
        Dim dt As DataTable = Nothing
        Dim PArchivo As String = ""
        Dim Linea As String = ""
        Dim CodErr As Integer
        Dim NumReg1 As Integer
        Dim Producto As String
        Dim Unidad As String
        Dim VPlano As StreamWriter
        Try

            Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario
            Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
            Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
            If Not IsNothing(obj_variables_globales) Then
                Usuario = obj_variables_globales.Usuario.Usuario
                EmpresaActual = obj_variables_globales.EmpresaActual
                IdAplicativo = obj_variables_globales.IdAplicativo
            End If

            Cl_Versiones.EstablecerConfiguracionRegional()

            If Cl_VariablesGlobales.IdAplicativo < 23 Then
                PArchivo = Cl_VariablesGlobales.GstrLogProceso
                Cl_Funciones.IniciarBarrarProgreso("... Importando Datos ...", True, False)
                opcion_archivo = HgiRGFormato.SelectedIndex
            Else
                'Cl_VariablesGlobales.GstrLogProceso = Cl_VariablesGlobales.RutaTempo & "\" & Cl_VariablesGlobales.Usuario.Usuario & "Log.txt"
                Dim directorio As String = Path.GetDirectoryName(TxtRuta.Text)
                PArchivo = directorio & "\" & Usuario & "Log.txt"
            End If

            Cl_FuncionesArchivos.EliminarArchivo(PArchivo)
            VPlano = New StreamWriter(PArchivo, True, System.Text.Encoding.Default)



            'Formato a exportar
            Select Case opcion_archivo

                'Excel
                Case 0
                    Try
                        Dim MyConnection As System.Data.OleDb.OleDbConnection
                        Dim DtSet As System.Data.DataSet
                        Dim MyCommand As System.Data.OleDb.OleDbDataAdapter
                        'MyConnection = New System.Data.OleDb.OleDbConnection _
                        '("provider=Microsoft.Jet.OLEDB.4.0;" & _
                        '" Data Source='" & TxtRuta.Text & "'; " & _
                        ' "Extended Properties=Excel 8.0;")
                        '';HDR=NO;IMEX=1


                        MyConnection = New System.Data.OleDb.OleDbConnection _
                        ("provider=Microsoft.Jet.OLEDB.4.0" &
                        ";Data Source='" & TxtRuta.Text & "'" &
                         ";Extended Properties='Excel 8.0" &
                         ";HDR=yes" &
                        ";IMEX=1'")
                        MyCommand = New System.Data.OleDb.OleDbDataAdapter _
                            ("select * from [" & _tabla & "$]", MyConnection)
                        MyCommand.TableMappings.Add("Table", "TestTable")


                        DtSet = New System.Data.DataSet
                        MyCommand.Fill(DtSet)
                        MyConnection.Close()
                        dt = DtSet.Tables(0)
                    Catch ex As Exception
                        'Cl_Funciones.DesplegarError(ex)
                        Throw New ApplicationException(ex.Message, ex.InnerException)
                    End Try

                Case 1
                    Try
                        Dim ds As New DataSet
                        ds.ReadXml(TxtRuta.Text)
                        dt = ds.Tables(0)
                    Catch ex As Exception
                        'Cl_Funciones.DesplegarError(ex)
                        Throw New ApplicationException(ex.Message, ex.InnerException)
                    End Try
                Case 2
                    Try
                        Dim ds As New DataSet
                        ds.ReadXml(TxtRuta.Text)

                        dt = ds.Tables(0)
                    Catch ex As Exception
                        'Cl_Funciones.DesplegarError(ex)
                        Throw New ApplicationException(ex.Message, ex.InnerException)
                    End Try
                Case Else
                    dt = Nothing
            End Select


            'Importar los datos a la tabla
            Try
                If dt.Rows.Count Then
                    Dim NroReg As Integer = 0 'Nro de registros del archivo
                    Dim nroregingresados As Integer = 0 'Nro de registros ingresados
                    Dim nroregactualizados As Integer = 0 ' Nro de registros actualizados
                    Dim NroRegnovalidos As Integer = 0 ' Nro de registros actualizados
                    Dim NroRegIgnorados As Integer = 0 ' Nro de registros Ignorados
                    Dim NroRegLeidos As Integer = 0 'Nro de registros del archivo
                    Dim nroColorigen As Integer = 0
                    Dim sql As String = ""
                    Dim sql2 As String = ""
                    Dim i, j As Integer
                    Dim campos As String = ""
                    Dim CamposUpd As String = ""
                    Dim valores As String = ""
                    Dim fi As String = ""
                    'Dim tipodato1 As String = ""
                    Dim cmd As New Cl_EjecutarSQL(obj_variables_globales)

                    Dim NCampoClave(0) As String
                    Dim Campoclave(0) As String


                    'Nro de registros a procesar
                    NroReg = dt.Rows.Count
                    nroColorigen = dt.Columns.Count

                    'Validar si el nro de columnas de origen es el mismo del destino
                    If ValidarCampoTabla(nroColorigen, obj_variables_globales) Then

                        Cl_Funciones.TablaCampo(_tabla, NCampoClave, "", "", 0, obj_variables_globales)

                        'Armar el encabezado del sql insert con los campos
                        'se valida si son las tablas que tienen empresa en su estructura para agregarla
                        Select Case _tabla
                            Case "TblPlanContableNIIF", "TblPlanContablePCGA", "TblComprobantes", "TblTransacciones", "TblConActivos", "TblParametrosContabilidadAdm", "TblParametrosContabilidadNom", "TblDetalleInformes"
                                campos = "IntEmpresa ,"
                        End Select
                        For i = 0 To dt.Columns.Count - 1
                            fi = Cl_FuncionesTexto.ReemplazaCaracter(dt.Columns(i).ColumnName.ToString, " ", "")
                            If fi <> "Foto" Then
                                If LCase(fi) <> LCase("IntID") Then
                                    campos += fi & ","
                                End If
                            End If
                        Next


                        'Armar cada detalle del insert
                        i = 0
                        j = 0

                        ReDim Campoclave(NCampoClave.Length - 1)

                        'Try
                        '	Select Case _tabla
                        '		Case "TblPlanContableNIIF", "TblPlanContablePCGA", "TblComprobantes", "TblTransacciones", "TblConActivos", "TblParametrosContabilidadAdm", "TblParametrosContabilidadNom"
                        '			Dim columna As New DataColumn
                        '			columna.Caption = "intempresa"
                        '			columna.ColumnName = "intempresa"
                        '			columna.DefaultValue = Cl_VariablesGlobales.EmpresaActual
                        '			dt.Columns.Add(columna)

                        '	End Select
                        'Catch ex As Exception

                        'End Try


                        For i = 0 To dt.Rows.Count - 1
                            CamposUpd = ""
                            valores = ""
                            'se valida si son las tablas que tienen empresa en su estructura para agregar la empresa actual
                            Select Case _tabla
                                Case "TblPlanContableNIIF", "TblPlanContablePCGA", "TblComprobantes", "TblTransacciones", "TblConActivos", "TblParametrosContabilidadAdm", "TblParametrosContabilidadNom", "TblDetalleInformes"
                                    valores = EmpresaActual & ","

                            End Select
                            For j = 0 To dt.Columns.Count - 1
                                'fi = dt.Columns(j).ColumnName.ToString
                                fi = Cl_FuncionesTexto.ReemplazaCaracter(dt.Columns(j).ColumnName.ToString, " ", "")
                                'tipodato1 = dt.Columns(j).DataType.Namespace
                                If fi <> "Foto" Then
                                    If LCase(fi) <> LCase("IntID") Then
                                        'If fi = "IntDato1" Then
                                        'fi = fi
                                        'End If
                                        Try
                                            Dim k As Integer
                                            For k = 0 To NCampoClave.Length - 1
                                                If LCase(NCampoClave(k)) = "intempresa" Then
                                                    Campoclave(k) = EmpresaActual
                                                ElseIf LCase(fi) = LCase(NCampoClave(k)) Then
                                                    Campoclave(k) = Trim(dt.Rows(i)(j))
                                                End If
                                            Next

                                            Select Case dt.Columns(j).ColumnName
                                                Case "Fecha"
                                                    Try
                                                        dt.Rows(i)(j) = CDate(dt.Rows(i)(j))
                                                    Catch ex As Exception
                                                        dt.Rows(i)(j) = Date.Now.Date
                                                    End Try
                                                Case "Str Id Producto"
                                                    dt.Rows(i)(j) = Trim(dt.Rows(i)(j))
                                            End Select


                                            If Microsoft.VisualBasic.Left(dt.Columns(j).ColumnName, 3) = "Dat" Then
                                                Try
                                                    dt.Rows(i)(j) = CDate(dt.Rows(i)(j))
                                                Catch ex As Exception
                                                    dt.Rows(i)(j) = Date.Now.Date
                                                End Try

                                            End If


                                            If fi <> NCampoClave(0) Then
                                                CamposUpd += fi & "="

                                                Select Case Cl_FuncionesBD.TipoDato(_tabla, fi, obj_variables_globales)
                                                    Case "String", "DateTime"


                                                        If fi = "StrNombre" Then
                                                            CamposUpd += "'" & Trim(dt.Rows(i)("Str Apellido1") + " " + dt.Rows(i)("Str Apellido2") + " " + dt.Rows(j)("Str Nombre1") + " " + dt.Rows(i)("Str Nombre2")) & "'," & vbCrLf
                                                        Else
                                                            If IsDBNull(dt.Rows(i)(j)) Then
                                                                CamposUpd += "'" & dt.Rows(i)(j) & "'," & vbCrLf
                                                            Else
                                                                CamposUpd += "'" & Trim(dt.Rows(i)(j)) & "'," & vbCrLf
                                                            End If
                                                        End If




                                                    Case Else

                                                        CamposUpd += dt.Rows(i)(j) & "," & vbCrLf
                                                End Select





                                            End If


                                            If _tabla = "TblDetalleInformes" And j = 0 Then

                                                valores += Me.Tag & "," & vbCrLf
                                            Else
                                                Select Case Cl_FuncionesBD.TipoDato(_tabla, fi, obj_variables_globales)
                                                    Case "String", "DateTime"
                                                        Try
                                                            dt.Rows(i)(j) = quitarSaltosLinea(dt.Rows(i)(j), "")


                                                            If fi = "StrNombre" Then
                                                                valores += "'" & dt.Rows(i)("Str Apellido1") + " " + dt.Rows(i)("Str Apellido2") + " " + dt.Rows(i)("Str Nombre1") + " " + dt.Rows(i)("Str Nombre2") & "'," & vbCrLf
                                                            Else
                                                                If IsDBNull(dt.Rows(i)(j)) Then
                                                                    valores += "'" & dt.Rows(i)(j) & "'," & vbCrLf
                                                                Else
                                                                    valores += "'" & Trim(dt.Rows(i)(j)) & "'," & vbCrLf
                                                                End If
                                                            End If


                                                        Catch ex As Exception
                                                            valores += "'" & dt.Rows(i)(j) & "'," & vbCrLf
                                                        End Try

                                                    Case "smallint"
                                                        Try
                                                            valores += dt.Rows(i)(j) & "," & vbCrLf
                                                        Catch ex As Exception
                                                            valores += "0" & "," & vbCrLf
                                                        End Try
                                                    Case Else
                                                        valores += dt.Rows(i)(j) & "," & vbCrLf
                                                End Select
                                            End If

                                        Catch ex As Exception
                                            Exit For

                                        End Try

                                    End If
                                End If
                            Next

                            Try

                                sql = "Insert into " & _tabla & vbCrLf
                                sql += "(" & Mid(campos, 1, campos.Length - 1) & ")" & vbCrLf
                                sql += "values(" & Mid(valores, 1, valores.Length - 3) & ")" & vbCrLf

                                sql2 = "Update " & _tabla & " set" & vbCrLf
                                sql2 += Mid(CamposUpd, 1, CamposUpd.Length - 3) & vbCrLf
                                sql2 += "Where " & NCampoClave(0) & "='" & Campoclave(0) & "'" & vbCrLf
                                For j = 1 To NCampoClave.Length - 1
                                    sql2 += "And " & NCampoClave(j) & "='" & Campoclave(j) & "'" & vbCrLf
                                Next

                            Catch ex As Exception
                            End Try
                            NroRegLeidos += 1
                            NroRegLeidos = i + 1
                            cmd.EjecutarSqlRegistros(sql, Linea, CodErr, NumReg1, obj_variables_globales)


                            If Linea = "OK" Then

                                'If cmd.EjecutarSql(sql) = "OK" Then
                                'If 1 = 2 Then
                                nroregingresados += 1
                                If tabla = "TblProductos" Then
                                    Try
                                        Try
                                            Producto = dt.Rows(i)("StrIdProducto")
                                        Catch ex As Exception
                                            Producto = dt.Rows(i)("Str Id Producto")
                                        End Try
                                        Try
                                            Unidad = dt.Rows(i)("StrUnidad")
                                        Catch ex As Exception
                                            Unidad = dt.Rows(i)("Str Unidad")
                                        End Try


                                        Call Cl_FuncionesBD.CreaPresentacion(Producto, Unidad, False, obj_variables_globales)
                                        Call Cl_FuncionesBD.CreaLote(Producto, obj_variables_globales)
                                        Call Cl_FuncionesBD.CreaCategorias(Producto, obj_variables_globales)
                                        Call Cl_FuncionesBD.CreaImagenProducto(Producto, obj_variables_globales)

                                    Catch ex As Exception

                                    End Try




                                End If
                            Else
                                If PActualiza Then
                                    cmd.EjecutarSqlRegistros(sql2, Linea, CodErr, NumReg1, obj_variables_globales)
                                    If Linea = "OK" Then
                                        If NumReg1 > 0 Then
                                            'nroregactualizados += NumReg1
                                            nroregactualizados += 1
                                        Else

                                            NroRegIgnorados += 1
                                            VPlano.WriteLine("Registro " & NroRegLeidos & " No Ingresado ni Actualizado")
                                            VPlano.Flush()
                                        End If

                                    Else
                                        NroRegnovalidos += 1
                                        'VPlano.WriteLine("Registro " & NroRegLeidos & ": " & Linea)
                                        'Linea += "PR   " & dt.Rows(i)("Str Id Producto")
                                        VPlano.WriteLine("Registro " & NroRegLeidos & ": " & CodErr & ": " & Linea)
                                        VPlano.Flush()
                                    End If
                                Else
                                    NroRegIgnorados += 1
                                    If Linea.Contains("PRIMARY KEY") Then
                                        Linea = "El Registro Ya Existe"
                                    Else
                                        Linea.Contains("Sintaxis incorrecta cerca de")
                                        Linea += " Valores A Insertar: " & valores
                                    End If

                                    Linea = Cl_FuncionesTexto.quitarSaltosLinea(Linea, "")
                                    VPlano.WriteLine("Registro " & NroRegLeidos & ": " & CodErr & ": " & Linea)
                                    'VPlano.WriteLine(Linea)
                                    VPlano.Flush()
                                End If

                            End If
                            'Cl_VariablesGlobales.BarraProgresoMensaje1 = i & " Registros"
                        Next
                        If IdAplicativo < 23 Then
                            Cl_Funciones.PararBarraProgreso()
                        End If
                        'If tabla = "TblProductos" Then
                        'Cl_FuncionesBD.CreaProdPresentacion(False)
                        'Cl_FuncionesBD.CreaProdLote(False)
                        'End If

                        Dim mensaje As String

                        VPlano.Close()
                        VPlano = Nothing
                        mensaje = "Resultado de la importación" & vbCrLf
                        mensaje += "Nro de registros procesados: " & NroRegLeidos & vbCrLf
                        mensaje += "Nro de registros ingresados: " & nroregingresados & vbCrLf
                        mensaje += "Nro de registros actualizados: " & nroregactualizados & vbCrLf
                        mensaje += "Nro de registros Ignorados: " & NroRegIgnorados & vbCrLf
                        mensaje += "Nro de registros nó validos: " & NroRegnovalidos

                        If IdAplicativo < 23 Then

                            Cl_FuncionesForms.MensajeSatisfactorio(mensaje)

                            If (NroRegIgnorados + NroRegnovalidos) > 0 Then
                                If Cl_FuncionesForms.MensajeInterrogacion("Desea ver los registros Ignorados y/o No Válidos", False) = DialogResult.Yes Then
                                    Cl_FuncionesArchivos.AbrirArchivo(PArchivo)
                                End If
                            End If
                            'Shell("notepad " & PArchivo, vbMaximizedFocus)
                        Else
                            Try
                                Cl_VariablesGlobales.MensajeHappgi += mensaje 'IIf(String.IsNullOrEmpty(Cl_VariablesGlobales.MensajeHappgi), String.Empty, mensaje)
                            Catch ex As Exception
                            End Try
                        End If



                    Else
                        If Cl_VariablesGlobales.IdAplicativo < 23 Then
                            Cl_Funciones.PararBarraProgreso()
                        End If

                        Cl_FuncionesForms.MensajeError("El nro de columnas del archivo de origen es diferente al número de columnas de la tabla de destino" & vbCrLf &
                        "Favor verifique la versión del programa")
                    End If

                End If
            Catch ex As Exception
                VPlano.Close()
                VPlano = Nothing
                'If Cl_VariablesGlobales.IdAplicativo < 23 Then
                '	Cl_Funciones.PararBarraProgreso()
                'End If
                'Cl_Funciones.DesplegarError(ex)
                Throw New ApplicationException(ex.Message, ex.InnerException)
            End Try
            RaiseEvent Importo()
        Catch ex As Exception

            'If Cl_VariablesGlobales.IdAplicativo < 23 Then
            '	Cl_Funciones.PararBarraProgreso()
            'End If
            'Cl_Funciones.DesplegarError(ex)
            Throw New ApplicationException(ex.Message, ex.InnerException)
        End Try

    End Sub


    ''' <summary>
    ''' Funcion que valida sui el nro de columnas del origen es el mismo del destino.
    ''' </summary>
    ''' <param name="nrocolorigen"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function ValidarCampoTabla(ByVal nrocolorigen As Integer, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
        Dim cmd As New Cl_EjecutarSQL(obj_variables_globales)
        Dim sql As String
        Dim dt As DataTable
        Dim nroColDestino As Integer
        sql = "Select top 1 * from " & _tabla & vbCrLf
        sql = sql & Condicion

        dt = cmd.SelectSql(sql, obj_variables_globales)

        nroColDestino = dt.Columns.Count
        nroColDestino = nrocolorigen
        If nrocolorigen = nroColDestino Then
            Return True
        Else
            Return False
        End If
    End Function


    Private Sub TxtRuta_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub ChkActualizar_CheckedChanged(sender As Object, e As EventArgs) Handles ChkActualizar.CheckedChanged

    End Sub
    ''' <summary>
    ''' Obtiene las columnas de la tabla TblTransacciones sin los campos de la DIAN
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function TblTransaccion() As String
        Dim sql As String = String.Empty

        sql = "SELECT  IntIdTransaccion, StrDescripcion, IntTipoTransaccion, IntOperacionDoc, IntFactura, IntPuntoVenta, IntIva, IntIvaIncluido, IntIvaMonofasico, "
        sql += "IntManImpuesto1, IntBaseReteFteXTercero, IntBaseReteIvaXTercero, IntBaseReteCreeAIU, IntActividadCreetercero, IntPrecioUnitario, IntCxC, IntCxP, IntRevCartera,"
        sql += "IntCarteraOtroPeriodo, IntSoloNeto, IntManCuotas, IntIntervaloCuotas, IntManInteres, IntCapPorIntereses, IntCapCartera, IntDefaultCartera, IntDctoRef,"
        sql += "IntValidaDocRef, IntBodega, IntBodegaDestino, IntBodegaAux, IntVendedor, IntVendedorUsuario, IntPedido, IntGestionPedidos, IntVinculado, IntImagenes, IntCasos,"
        sql += "IntResumen, IntImpresionLote, IntEmailAuto, IntParametro1, IntOpControlReferencia, IntControlReferencia, IntPagos, IntTalla, IntColor, IntLote, IntManReferencia,"
        sql += "StrTextoReferencia, IntValReferencia, IntCapturaTotal, IntAjuste, IntDescuento, IntCampoProdDet, IntCapturaDescuento, IntCapPorDescuento, IntDescuentoPrioridad1,"
        sql += "IntDescuentoPrioridad2, IntDescuentoPrioridad3, IntDescMaxPrioridad1, IntDescMaxPrioridad2, IntDescMaxPrioridad3, IntDescMaxPrioridad4,"
        sql += "IntDescuentoAplicacion, IntValidaPorDescuento, IntDescuentoFin, IntDescuentoFinProd, IntTipoCosteo, IntMuestraCosto, IntMuestraExistencias, IntCapturaCosto,"
        sql += "IntIvaenCosto, IntMuestra, StrPrefijo, StrResolucion, DatFechaAprob, DatFechaResol, DatFechaIniResol, IntDocI, IntDocF, IntControlRangos, IntAvisoRango, IntAvisoRangoDias, StrObservaciones,"
        sql += "IntObservacionTercero, IntManConsecutivo, IntControlCambios, IntManLista, IntCantidadUno, IntMuestraCantidad, IntManFactor, IntCalculoFactor, StrFactorTexto,"
        sql += "IntNoCantidadFactor, IntFactorFactor, IntTotalCantidadXFactor, IntValidaCantidadFactor, IntAsignaFactor, IntControlExistencias, IntManEvento, IntManSerie,"
        sql += "IntIncrementaSerie, IntManSerie1, IntManSerie2, IntManSerie3, IntManDocRefD, IntManEnsamble, IntTrEnsamble, IntTipoEnsamble, IntEnsamblexBodega,"
        sql += "IntManMenudeo, IntPermiteAjuste, IntTransaccionPedido, IntTipoComprobante, IntVisible, IntProductoProduccion, IntCantidadProduccion, IntPermitePago,"
        sql += "IntTipoReciboPago, StrConceptoPago, IntBloqueaPagoNoTercero, IntIncluyeProductoEnsamble, IntActualizaIvaIncluido, IntActualizaConsecutivo, IntPlazoDoc,"
        sql += "IntTotalesManual, IntTipoPedido, IntCausacion, IntTerceroRfcia, StrNombreTerceroRef, IntBasesTerceroReferencia, IntGenDocumento, IntGenDocumentoCar,"
        sql += "IntTransaccionGenDocumento, IntPorcentajeGen, IntDocumentoAuxTerceroAux, StrMonedaDocAux, IntFecha1, IntFecha2, IntFormatoFecha, IntManReferencia2,"
        sql += "StrTextoReferencia2, IntManReferencia3, StrTextoReferencia3, IntFletes, IntFleteNoBases, IntFleteXCiudad, IntManejaPuntos, DatVencePuntos, IntMuestraTexto1,"
        sql += "IntAnchoRef1, IntUtilidad, IntCapturaEncabezado, IntManClase, IntLocalEnc, IntInicial, StrBodegaDef, StrBodegaDDef, StrTerceroDef, StrClaseDef, StrFPAnticiposDef,"
        sql += "IntFinal, IntDiferencia, IntValidaPrecio1, IntManSucursal, IntManCCosto, IntManSubCCosto, IntContFecha, IntFechas, StrFecha1, StrFecha2, StrFecha3, StrFecha4,"
        sql += "StrFechaDif, IntBloqueaPrecioMenorCosto, IntListaPreciosMinimo, IntCantidadHoras, IntTipoEvento, IntMoneda, IntCargarF8, IntCCostoDet, IntImportar,"
        sql += "IntCostoAlImportar, IntManMoneda, IntSucursalDet, IntSubCCostoDet, IntVendedorDet, IntTerceroDet, IntVinculadoDet, IntAlfaRef2, IntAlfaRef3, IntCuadre,"
        sql += "IntValParametro1, IntValParametro2, IntValParametro3, IntValParametro4, StrValParametro1, StrValParametro2, StrValParametro3, StrValParametro4,"
        sql += "IntPorValParametro1, IntPorValParametro2, IntPorValParametro3, IntPorValParametro4, IntPorOrigen1, IntSumValaTotal, IntControlFechaLote, IntMensajeMAx,"
        sql += "IntMensajeMin, IntBloqueoFecha, IntControlPeriodo, IntBodegaDet, IntFormaPagoCap, IntManReferencia1, StrTextoReferencia1, IntAlfaRef1, IntCargaDescripcion1,"
        sql += "IntFormatoFactura, IntFormato1, IntFormato2, IntImprimeCant0, StrPagoAbr, IntTipoPago, IntNit, IntTercero2Detalle, IntDetalle, IntMuestraCxcYCxp, IntMonedaPago,"
        sql += "IntManCartera, IntBase, IntCuenta, IntComision, IntTerceroDefecto, IntAccion, IntTipoReciboAux, IntCambiar, IntBeneficiario, IntOrigenConceptoPago, StrComprobante,"
        sql += "IntCostoAgregado, IntValidaCantidad, IntValidaCosto, IntDecimalesDet, IntActPosVenta, IntManPresupuesto, IntEstado" & vbCrLf
        sql += "   From " & _tabla & vbCrLf
        sql += "where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual

        Return sql

    End Function
    ''' <summary>
    ''' retorna el sql con los datos de exportacion del tercero con la estructura definida por HGI
    ''' </summary>
    ''' <returns></returns>
    Private Function SqlTercero() As String
        Dim Sql As String
        Sql = "SELECT StrIdTercero, StrNombre, StrTipoId, IntIdentificacion, IntDv, StrApellido1, StrApellido2, StrNombre1, StrNombre2, StrNombreComercial, StrDireccion, StrCodPostal,StrTelefono, StrCelular, IntTipoTercero, IntPlazo, StrVendedor,  " & vbCrLf
        Sql += "       StrCiudad, StrBarrio, StrSector, StrActividadEco, IntTipoPersona, IntRegimen, IntResp05, IntResp07, IntResp09, IntResp35, IntAutoRetenedor, IntGranContribuyente, StrMail, StrMailFE, IntCupo, IntDescuento, IntTEstado, IntTipoCuenta, " & vbCrLf
        Sql += "       StrCuenta, StrEntidad, StrParametro1, StrParametro2 " & vbCrLf
        Sql += "   From " & _tabla & vbCrLf

        Return Sql

    End Function
    ''' <summary>
    ''' retorna el sql con los datos de exportacion del productos con la estructura definida por HGI
    ''' </summary>
    ''' <returns></returns>
    Private Function SqlProductos() As String
        Dim Sql As String
        Sql = "Select StrIdProducto, StrDescripcion, Strauxiliar, StrLinea, StrGrupo, StrClase, StrTipo, StrUnidad, StrUndCompra, StrMoneda, StrProveedor, IntPrecio1, IntPrecio2, IntPrecio3, IntPrecio4, IntPrecio5, IntPrecio6, IntPrecio7, IntPrecio8, 
                         IntImpConsumo, IntKardex, IntManLote, IntIva, IntRetencion, IntImpuesto1, IntIca, IntVigente, IntMarcado, IntAIU,StrParam1, StrPParametro1, DatFechaAct
                       From " & _tabla & vbCrLf

        Return Sql


    End Function
    ''' <summary>
    ''' retorna el sql con los datos de exportacion del Maximosy Minimos con la estructura definida por HGI
    ''' </summary>
    ''' <returns></returns>
    Private Function SqlMaximoMinimo() As String
        Dim Sql As String
        Sql = "SELECT      StrProducto, IntBodega, IntMaximo, IntMinimo " & vbCrLf
        If Cl_VariablesGlobales.IdEdicion = 3 Then
            Sql += "          , StrUbicacion " & vbCrLf
        End If
        Sql += "   From " & _tabla & vbCrLf

        Return Sql
    End Function

    Private Function SqlActividadesEco() As String
        Dim Sql As String
        Sql = "SELECT        StrIdActividadEco, StrDescripcion, IntTarifaCree
                  From " & _tabla & vbCrLf

        Return Sql
    End Function

    Private Function SqlBarrios() As String
        Dim Sql As String
        Sql = "SELECT        StrIdBarrio, StrDescripcion
                  From " & _tabla & vbCrLf

        Return Sql
    End Function


    Private Function SqlCiudades() As String
        Dim Sql As String

        Sql = "SELECT        StrIdCiudad, StrDescripcion, StrZona, StrDivipola, StrMunicipio, StrDepartamento, StrPais, StrCodigoPaisIso
                 From " & _tabla & vbCrLf
        Return Sql
    End Function

    Private Function SqlClases() As String
        Dim Sql As String

        Sql = "SELECT        StrIdClase, StrDescripcion, StrConcepto, StrCuentaNIIF, StrCuentaPCGA, IntTipo, StrIdBanco, StrIdBancoTCredito
                   From " & _tabla & vbCrLf
        Return Sql
    End Function

    Private Function SqlComprobantes() As String
        Dim Sql As String

        Sql = "SELECT        StrIdComprobante, StrDescripcion, IntManConsecutivo
                 From " & _tabla & vbCrLf
        Sql += "where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
        Return Sql
    End Function


    Private Function SqlConActivos() As String
        Dim Sql As String
        Sql = "SELECT StrIdActivo, StrDescripcion, StrTercero, DatFecha, StrActivoPpal, StrGrupo, StrSucursal, StrSubCCosto, StrCCosto, StrSerie, StrResponsable, StrGarantia, StrPignoracion, StrObservaciones," & vbCrLf
        Sql += "IntEstado, DatFechaRetiro, StrCuentaActivo, StrCuentaDep, StrCuentaGasto, IntTiempo,  StrCuentaActivoNiif, StrCuentaDepNiif, StrCuentaGastoNiif," & vbCrLf
        Sql += "StrCuentaDesmantelamientoNiif, StrCuentaDesmantelamientoGastoNiif, IntMetodoNiif, IntVariableNiif, IntVidaUtilNiif, IntVrResidualNiif," & vbCrLf
        Sql += "IntVrDesmantelamientoNiif, StrParametro1, StrUbicacion" & vbCrLf
        Sql += "From " & _tabla & vbCrLf
        Sql += "where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
        Return Sql
    End Function

    Private Function SqlConceptosNom() As String
        Dim Sql As String
        Sql = "SELECT    StrIdConcepto, StrDescripcion, IntRecargo, IntTipoConcepto, IntOperacion, IntFormaLiquida, IntValorBase, IntValor, IntRecargoFestivo, IntBase, IntCtaCte, IntControlSaldo, IntRestaHorasBase, StrConceptoDed, 
                         IntPrioridad, IntPeriodicidad, StrUnidad, StrGrupoUGPP, IntLiquidaPorEmpleado, IntGrupo, IntTipoAusentismo, IntOperacionHoras, IntEstado, IntHaceBase1, IntHaceBase2, IntHaceBase3, IntHaceBase4, IntHaceBase5, 
                         IntHaceBase6, IntHaceBase7, IntHaceBase8, IntHaceBase9, IntHaceBase10, IntHaceBase11, IntHaceBaseH1, IntHaceBaseH2, IntHaceBaseH3, IntHaceBaseH4, IntHaceBaseH5, IntHaceBaseH6, IntHaceBaseH7, 
                         IntHaceBaseH8, IntHaceBaseH9, IntHaceBaseH10, IntHaceBaseH11, IntHaceBaseFestivos, IntHaceBaseOtrosIBC, StrPeriodicidad, StrDescripcionPago, StrBeneficiarioPago, IntPorcentajeBase, IntPorBaseParaFiscales
                        
                 From " & _tabla & vbCrLf
        Return Sql
    End Function
    Private Function SqlConceptosPago() As String
        Dim Sql As String

        Sql = "SELECT        StrIdConceptoPago, StrDescripcion, IntTipoConcepto, StrCuentaNIIF, StrCuentaPCGA, IntOperacion, IntCartera, IntComision, IntValor, IntActualizaValor, IntValidasaldocartera
                 From " & _tabla & vbCrLf
        Return Sql
    End Function


    Private Function SqlContactos() As String
        Dim Sql As String

        Sql = "SELECT        StrIdContacto, StrTercero, StrApellidos, StrNombres, DatFechaNac, StrCargo, StrProfesion, StrParentesco, StrMail, StrTelefono, StrExtension, StrCelular,  IntPerfil
                 From " & _tabla & vbCrLf
        Return Sql
    End Function
    Private Function SqlDetalleInformes() As String
        Dim Sql As String

        Sql = "SELECT        IntInforme, StrLinea, StrCInicial, StrCFinal, StrCInicialNIIF, StrCFinalNIIF, IntNivel, StrDescripcion, IntSigno, IntVer, StrDetalle, IntCreDeb, BitDetalle, StrFormato, StrNotas
                 From " & _tabla & vbCrLf
        Return Sql
    End Function

    Private Function SqlEmpleados() As String
        Dim Sql As String
        Sql = "SELECT    StrIdEmpleado, StrNombre, StrPApellido, StrSApellido, StrPNombre, StrSNombre, StrTipoId, StrIdentificacion, StrCiudadDoc, IntDv, Foto, StrDireccion, StrCiudadDir, StrTelefono1, StrTelefono2, StrTelefono3, StrFax, 
                         StrMail, StrBeeper, StrCelular, DatFecNac, StrCiudadNac, StrEstadoCivil, IntContratoActual, StrCategoria, IntRegimen, IntSalarioIntegral, StrTipoSalario, IntEstado, StrTipoSangre, BolSexo, StrConyugue, StrEscolaridad, IntHijos, 
                         IntVivienda, IntVehiculo, StrCargo, IntEmpresaE, StrSucursal, StrCCosto, StrSubCCosto, IntSubTipoCotizante, StrFondoPensiones, StrFondoCesantias, StrFondoSalud, StrCiudadLab, StrPuesto, StrASF, StrTarifaArp, 
                         StrCodTarEspAFP, InTUpcAdicional, StrBeneficiarioPacto, InTFormaPago, StrEntidadF, IntTipoCuenta, StrCuentaBancaria, StrCiudadBanco, StrCodigoBanco, IntPagaTransporte, IntPignoracion, IntHorasDia, IntValorHora, 
                         IntVacaciones, IntMarcado, IntTurno, IntProcRf, IntPorcentajeRfP2, IntAportePension, IntApoVolPension, IntMedPrepEdu, IntAporteAFC, IntEduViv, IntPersonasCargo, IntAporteSalud, IntPromedioRf, IntAuditaRf, IntDeclaraRenta, 
                         StrAnotaciones, StrTipoIdAnt, StrIdentificacionAnt, IntRiesgoAFP, IntExtranjeroNoCotizaPension, IntColombianoExterior, StrCondicionEspecial
         From " & _tabla & vbCrLf
        Return Sql
    End Function

    Private Function SqlEmpleadosContratos() As String
        Dim Sql As String

        Sql = "SELECT    StrEmpleado, IntContrato, IntTipoContrato, StrTipoCotizante, StrTipoVinculacion, StrCargo, datFecIngreso, DatVenceContrato, DatInicioAno, IntSalarioActual, IntSalarioHora, DatFecRetiro, StrMotivoRetiro, 
                         DatLiqUltimaNomina, IntLiqAuxTransporte, IntLiqCesantias, IntLiqIntCesantias, IntLiqVacaciones, IntLiqPrima, IntLiqSalariosXPagar, IntLiqIndemnizacion, IntLiqOtrosPagos, IntLiqDeducciones, IntLiqPago, IntdiasLaborados, 
                         IntEstado, IntBaseLiquidacion, StrLiqCesantias, StrLiqIntCesantias, StrLiqVacaciones, StrLiqPrima, StrLiqIndemnizacion, IntLiqCesantiasAnt, IntLiqIntCesantiasAnt, StrLiqCesantiasAnt, StrLiqIntCesantiasAnt, StrOtrosPagos, 
                         StrDeducciones
                 From " & _tabla & vbCrLf
        Return Sql
    End Function

    Private Function SqlEntidades() As String
        Dim Sql As String

        Sql = "SELECT        StrIdEntidad, StrDescripcion, StrCodigoAch, StrCodigoAch1
               From " & _tabla & vbCrLf
        Return Sql
    End Function
    Private Function SqlFacturaSerie() As String
        Dim Sql As String

        Sql = "SELECT        StrTercero, StrProducto, StrLocal, StrSerie, StrSucursal, StrCCosto, StrSubCCosto, DatFechaInicial, DatFechaFinal, IntCantidad, IntValor, IntFactor, Tipo, Grupo

                  From " & _tabla & vbCrLf
        Return Sql
    End Function

    Private Function SqlLocales() As String
        Dim Sql As String

        Sql = "SELECT     StrIdLocal, StrDescripcion, IntTipoLocal, IntArea1, IntArea2, Matricula, StrPropietario, StrArrendatario, StrAdministrador, StrRepresentante, StrDelegado, StrUbicacion, StrCaracteristicas,  IntCoef1, IntCoef2, IntCoef3, 
                         IntCoef4, IntCoef5, BloqueaIntereses, BloqueaDF, DiasSem1, DiasFest1, Dias1, Incentivo1, DiasSem2, DiasFest2, Dias2, Incentivo2, DiasSem3, DiasFest3, Dias3, Incentivo3, IntEstadoAsamblea, IntFactor1
                   From " & _tabla & vbCrLf
        Return Sql
    End Function
    Private Function sqlLotes() As String
        Dim Sql As String
        Sql = "SELECT StrProducto, StrLote, StrTalla, StrColor,DatProduccion,DatVencimiento,StrUbicacion,StrEAN,IntPrecio

                From " & _tabla & vbCrLf
        Return Sql
    End Function

    Private Function SqlOportunidades() As String
        Dim Sql As String
        Sql = "SELECT        IdOportunidad, Empresa, Nombre, Direccion, Telefono, StrCelular, Email, Contacto, Cargo, Emailcontacto, StrTercero, Usuario, Interes, Fecha, CierreEst, PrActual, Satisfaccion, Fuente, Vendedor, Parametro1, Parametro2, 
                         PrCompetidor, Presupuesto, Estado, FechaCierre, Resultado, Causa, Observaciones, Contacto2, TelContacto2, StrCrmParametro1, StrCrmParametro2
             From " & _tabla & vbCrLf
        Return Sql
    End Function

    Private Function sqlParametrosContabilidadAdm() As String
        Dim Sql As String
        Sql = "SELECT         IntTransaccion, IntCabeza, IntTipo, IntValor, StrFPago, IntTipoTercero, IntRegimenTercero, IntResp05, StrParametro1Tercero, StrTarActividad, StrCartera, StrVendedor, StrLinea, StrIva, StrImpuesto1, StrIRetFte, 
                         StrSucursalF, StrCCostoF, IntPorcentaje, StrNaturaleza, StrCuentaPCGA, StrCuentaNIIF, StrSucursal, IntOriCCosto, StrCCosto, StrSubCCosto, StrDocumento, StrDocRef, StrNit, StrTercero2, StrAgrupar, StrDetalle, IntBase, 
                         IntBase2, IntVigente
                  From " & _tabla & vbCrLf
        Sql += "where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
        Return Sql
    End Function

    Private Function sqlParametrosContabilidadNom() As String
        Dim Sql As String
        Sql = "SELECT         IntTipo, IntDestino, IntSeccion, StrConcepto, IntValor, StrSucursal, StrCcosto, StrSubCCosto, StrEPPF, IntPorcentaje, StrNaturaleza, StrCuentaPCGA, StrCuentaNIIF, StrComprobante, StrFecha, 
                         StrDocumento, StrDocRef, StrNit, StrTercero2, StrSucursalCon, StrCcostoCon, StrSubCCostoCon, IntBase, IntRegimen, StrDetalle, IntVigente, StrAgrupar
                  From " & _tabla & vbCrLf
        Sql += "where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
        Return Sql
    End Function
    Private Function SqlPlanContablePCGA() As String
        Dim Sql As String
        Sql = "SELECT         StrIdCuenta, StrDescripcion, IntTercero, IntSaldoTercero, IntTercero2, IntSaldoTercero2, IntReferencia, IntSaldoRef, IntSucursal, IntSubCCosto, IntCCosto, IntActivoFijo, IntBase, IntPorcentaje, IntBase2, IntEstado, 
                         StrCuentaEQ
                From " & _tabla & vbCrLf
        Sql += "where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
        Return Sql
    End Function

    Private Function SqlPresentacion() As String
        Dim Sql As String
        Sql = "SELECT        StrProducto, StrUnidad, IntCantidad, IntPrecio1, IntPrecio2, IntPrecio3, IntPrecio4, IntPrecio5, IntPrecio6, IntPrecio7, IntPrecio8
                From " & _tabla & vbCrLf
        Return Sql
    End Function
    Private Function SqlPresupuesto() As String
        Dim Sql As String
        Sql = "SELECT IntEmpresa, IntAno, StrCuenta, StrCuentaNiif, StrSucursal, StrCCosto, StrSubCCosto, IntTotal, IntValor1, IntValor2, IntValor3, IntValor4, IntValor5, IntValor6, IntValor7, IntValor8, IntValor9, IntValor10, IntValor11, IntValor12, IntValor13" & vbCrLf
        Sql += "From " & _tabla & vbCrLf
        Return Sql
    End Function

    Private Function SqlProdParametro1() As String
        Dim Sql As String
        Sql = "SELECT        StrIdPParametro1, StrDescripcion
                From " & _tabla & vbCrLf
        Return Sql
    End Function

    Private Function SqlProdTerceros() As String
        Dim Sql As String
        Sql = "Select StrProducto, StrTercero, IntOrden, IntPrecio, StrMoneda, StrRefTercero" & vbCrLf
        Sql += "From " & _tabla & vbCrLf
        Return Sql
    End Function

    Private Function SqlReferencias() As String
        Dim Sql As String
        Sql = "SELECT        StrIdReferencia, StrDescripcion, StrMarca, StrModelo, StrSerie, StrMotor, StrChasis, StrCapacidad, StrMastil, DatFecha, StrProveedor, IntValidacion, StrTipoCombustible, IntControl, IntControlActual, IntControlMes, 
                         DatFechaControl, StrLinea, StrAnoFab, DatFecha1, DatFecha2, DatFecha3, DatFecha4, IntMarcado
                From " & _tabla & vbCrLf
        Return Sql
    End Function

    Private Function SqlSectores() As String
        Dim Sql As String
        Sql = "SELECT        StrIdSector, StrDescripcion
                From " & _tabla & vbCrLf
        Return Sql
    End Function

    Private Function SqlTerParametro1() As String
        Dim Sql As String
        Sql = "SELECT        StrIdParametro, StrDescripcion
                From " & _tabla & vbCrLf
        Return Sql
    End Function

    Private Function SqlTerParametro2() As String
        Dim Sql As String
        Sql = "SELECT        StrIdParametro, StrDescripcion
                From " & _tabla & vbCrLf
        Return Sql
    End Function

    Private Function sqlTiposTercero() As String
        Dim Sql As String
        Sql = "SELECT        IntIdTipoTercero, StrDescripcion, IntPrecio, IntDiasBloqueoCartera, IntListaValor, IntAgrupa, IntCantidadMinima, IntValorMinimo
                From " & _tabla & vbCrLf
        Return Sql
    End Function

    Private Function sqlVendedores() As String
        Dim Sql As String
        Sql = "SELECT        StrIdVendedor, StrNombre, StrCargo,  StrSupervisor, IntListaPrecios, StrReferencia, StrPwd, IntEstado, StrVendDato1

                From " & _tabla & vbCrLf
        Return Sql
    End Function



    Private Function sqlZonas() As String
        Dim Sql As String
        Sql = "SELECT        StrIdZona, StrDescripcion

                From " & _tabla & vbCrLf
        Return Sql
    End Function


    'Función para quitar los saltos de línea de un texto
    Private Function quitarSaltosLinea(ByVal texto As String, caracterReemplazar As String) As String
        quitarSaltosLinea = Replace(Replace(texto, Chr(10),
                caracterReemplazar), Chr(13), caracterReemplazar)
    End Function
End Class




