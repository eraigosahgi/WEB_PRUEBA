Imports FworkHgi
Imports HGInetFormularios
Imports System.IO
Imports System.Threading
Imports DevExpress.XtraReports.UI
Imports HGIFe
Imports DevExpress.XtraGrid.Views.Grid

Public Class CtrlGestionCaso
    Public forma As FrmGestionCaso

    Public Sub New(ByVal form As FrmGestionCaso)
        forma = form
    End Sub

    ''' <summary>
    ''' Obtiene la consulta para mostrar la información de los casos.
    ''' </summary>
    ''' <param name="Foco">Foco</param>
    ''' <param name="PTipoConsulta">Tipo de Consulta</param>
    ''' <remarks></remarks>
    Public Sub LeerEvento(ByVal Foco As Boolean, ByVal PTipoConsulta As Byte)

        Try

            Dim StrSql As String
            Dim StrCondicion As String

            StrCondicion = " Where TblEventos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf

            StrCondicion += " And TblEventos.IntIdEvento = " & forma.Caso & vbCrLf


            StrSql = "Select TblEventos.IntIdEvento as Caso" & vbCrLf
            StrSql += ",TblEventos.IntEstado as Estado" & vbCrLf
            StrSql += ",TblEventos.IntPrioridad as Pr" & vbCrLf
            StrSql += ",TblEventos.StrUsuarioAsignado as Asignado" & vbCrLf
            StrSql += ",TblEventos.StrTercero as Tercero" & vbCrLf
            StrSql += ",TblEventos.StrSolicito as Solicito" & vbCrLf
            StrSql += ",TblEventos.StrDescripcion As Descripcion " & vbCrLf
            StrSql += ",TblEventos.StrDiagnostico As  Diagnostico " & vbCrLf
            StrSql += ",TblEventos.StrArea As  Area " & vbCrLf
            StrSql += ",TblEventos.StrCausa As   Causa " & vbCrLf
            StrSql += ",TblEventos.StrSolucion As  Solucion " & vbCrLf
            StrSql += ",TblEventos.StrTipoEvento As  TipoEvento " & vbCrLf
            StrSql += ",TblEventos.IntEstado As  Estado " & vbCrLf
            StrSql += ",TblEventos.IntNivel As  Nivel " & vbCrLf
            StrSql += ",TblEventos.StrRecibio as Recibio" & vbCrLf
            StrSql += ",TblEventos.DatFecha as Fecha" & vbCrLf
            'se valida si el caso esta cerrado para el calculo del tiempo a mostrar
            'StrSql += ",case when TblEventos.DatFechaCerro is null then  dbo.calcularTiempo(TblEventos.datfecha,GETDATE(),2) else dbo.calcularTiempo(TblEventos.datfecha,TblEventos.DatFechaCerro,2) end as Tiempo" & vbCrLf
            StrSql += ",TblEventos.StrAtendio as Atendio" & vbCrLf
            StrSql += ",TblEventos.DatFechaProy as FechaPr" & vbCrLf
            StrSql += ",TblEventos.DatFecha2 as FechaPr2" & vbCrLf
            StrSql += ",TblEventos.DatFecha3 as Fecha3" & vbCrLf
            StrSql += ",TblEventos.DatFecha4 as Fecha4" & vbCrLf
            StrSql += ",TblEventos.StrReferencia as Referencia" & vbCrLf
            StrSql += ",TblEventos.StrVersion as Version" & vbCrLf
            StrSql += ",TblEventos.IntReqAccion as ReqAccion" & vbCrLf
            StrSql += ",TblEventos.IntAccion as Accion" & vbCrLf
            StrSql += ",TblEventos.IntSatisfaccion as Satisfaccion" & vbCrLf
            StrSql += ",TblEventos.DatFechaInicio as FechaInicio" & vbCrLf
            StrSql += ",TblEventos.StrParametro4 as Parametro4" & vbCrLf
            StrSql += ",TblEventos.IntPorAvance as PorAvance" & vbCrLf

            StrSql += " FROM TblEventos " & vbCrLf

            StrSql += StrCondicion
            StrSql += " Order by TblEventos.IntPrioridad Desc,TblEventos.DatFecha asc" & vbCrLf
            forma.Lector = New BindingSource
            forma.cmd = New Cl_EjecutarSQL(1)

            forma.Lector.DataSource = forma.cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")

            'se limpian los campos del formulario
            With forma

                .TxtSolicita.DataBindings.Clear()
                .TxtSintoma.DataBindings.Clear()
                .Diagnostico.TxtClave.DataBindings.Clear()
                .TblArea.TxtClave.DataBindings.Clear()
                .TblCausa.TxtClave.DataBindings.Clear()
                .Solucion.DataBindings.Clear()
                .TblVersion.TxtClave.DataBindings.Clear()
                .TblTipoC.TxtClave.DataBindings.Clear()
                .TblEstadoC.TxtClave.DataBindings.Clear()
                .TblNivelC1.TxtClave.DataBindings.Clear()
                .DatFecha1.DataBindings.Clear()
                .DatFecha2.DataBindings.Clear()
                .DatFecha3.DataBindings.Clear()
                .DatFecha4.DataBindings.Clear()
                .DatFechaInicial.DataBindings.Clear()
                .ChkReqAccion1.DataBindings.Clear()
                .TxtAccion.DataBindings.Clear()
                .ChkSatisfecho.DataBindings.Clear()
                .TblUsuarioAsignado.TxtClave.DataBindings.Clear()
                .TblCrmParametro4.TxtClave.DataBindings.Clear()
                .Referencia.TxtClave.DataBindings.Clear()
                .tbProgress.DataBindings.Clear()
                'Enlace de datos

                .TxtSolicita.DataBindings.Add(New Binding("Text", forma.Lector, "Solicito", True))
                .TxtSintoma.DataBindings.Add(New Binding("Text", forma.Lector, "Descripcion", True))
                .Diagnostico.TxtClave.DataBindings.Add(New Binding("Text", forma.Lector, "Diagnostico", True))
                .TblArea.TxtClave.DataBindings.Add(New Binding("Text", forma.Lector, "Area", True))
                .TblCausa.TxtClave.DataBindings.Add(New Binding("Text", forma.Lector, "Causa", True))
                .Solucion.DataBindings.Add(New Binding("Text", forma.Lector, "Solucion", True))
                .TblVersion.TxtClave.DataBindings.Add(New Binding("Text", forma.Lector, "Version", True))
                .TblTipoC.TxtClave.DataBindings.Add(New Binding("Text", forma.Lector, "TipoEvento", True))
                Cl_VariablesGlobales.CRMTipoEvento = .TblTipoC.TxtClave.Text
                .TblEstadoC.TxtClave.DataBindings.Add(New Binding("Text", forma.Lector, "Estado", True))
                .TblNivelC1.TxtClave.DataBindings.Add(New Binding("Text", forma.Lector, "Nivel", True))
                .DatFecha1.DataBindings.Add(New Binding("Text", forma.Lector, "FechaPr", True))
                .DatFecha2.DataBindings.Add(New Binding("Text", forma.Lector, "FechaPr2", True))
                .DatFecha3.DataBindings.Add(New Binding("Text", forma.Lector, "Fecha3", True))
                .DatFecha4.DataBindings.Add(New Binding("Text", forma.Lector, "Fecha4", True))
                .DatFechaInicial.DataBindings.Add(New Binding("Text", forma.Lector, "FechaInicio", True))
                .ChkReqAccion1.DataBindings.Add(New Binding("Checked", forma.Lector, "ReqAccion", True))
                .TxtAccion.DataBindings.Add(New Binding("EditValue", forma.Lector, "Accion", True))
                .ChkSatisfecho.DataBindings.Add(New Binding("Checked", forma.Lector, "Satisfaccion", True))
                .TblUsuarioAsignado.TxtClave.DataBindings.Add(New Binding("Text", forma.Lector, "Asignado", True))
                .TblCrmParametro4.TxtClave.DataBindings.Add(New Binding("Text", forma.Lector, "Parametro4", True))
                .Referencia.TxtClave.DataBindings.Add(New Binding("Text", forma.Lector, "Referencia", True))
                .tbProgress.DataBindings.Add(New Binding("Value", forma.Lector, "PorAvance", True))

                '.TxtDocumento.DataBindings.Add(New Binding("Text", forma.LectorDoc, "Documento", True))
                '.Ano.DataBindings.Add(New Binding("Text", forma.LectorDoc, "Ano", True))
            End With

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub
    ''' <summary>
    ''' Mostrar los datos del Detalle del evento
    ''' </summary>
    ''' <param name="Foco">Foco</param>
    ''' <param name="PIntCaso">Número del caso</param>
    ''' <remarks></remarks>
    Public Sub LeerDetEvento(ByVal Foco As Boolean, ByVal PIntCaso As Integer)
        Try
            Dim StrCondicion As String = ""

            StrCondicion = "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrCondicion += "And IntEvento = " & PIntCaso & vbCrLf
            forma.DgrDet.DataSource = Cl_FuncionesBD.LeerDetEvento(StrCondicion).Tables(0)
            With forma.DgrDet.GridView1
                .Columns("Detalle").Visible = False
                forma.DgrDet.Formatogrid(False)
                .Columns("Fecha").Width = 110
                .Columns("FechaF").Width = 110
                .Columns("TipoD").Width = 40
                .Columns("NivD").Width = 40
                .Columns("ActD").Width = 40
                .Columns("EstD").Width = 40
                forma.DgrDet.AltoAnchoGrid(470, 400, 7)
                .Columns("Caso").DisplayFormat.FormatString = "#"
                .Columns("Caso").Visible = False
                .Columns("Consecutivo").Visible = False
                .Columns("Tipo").Visible = False
                .Columns("Niv").Visible = False
                .Columns("Act").Visible = False
                .Columns("Est").Visible = False
                .Columns("ActD").Caption = "Act"
                .Columns("EstD").Caption = "Est"
                .Columns("NivD").Caption = "Niv"
                .Columns("TipoD").Caption = "Tipo"
                .Columns("Fecha").DisplayFormat.FormatString = "G"
                .Columns("FechaF").DisplayFormat.FormatString = "G"
                '.BestFitColumns()
            End With

            If Foco = True Then
                forma.DgrDet.GridView1.FocusedColumn = forma.DgrDet.GridView1.Columns("Actividad")
                forma.DgrDet.GridView1.MoveLast()
                forma.DgrDet.Focus()

            End If
            'al momento de consultar el caso se carga la primera actividad del caso.
            With forma.DgrDet.GridView1
                forma.TblActividad.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Act")
                forma.Detalle.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Detalle")
            End With


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub
    ''' <summary>
	''' Actualiza el caso
	''' </summary>
	''' <param name="PIntCaso">Número de caso</param>
	''' <remarks></remarks>
    Public Sub ActualizaCaso1(ByVal PIntCaso As Integer, ByVal PEscalamiento As Byte)
        Dim IntAccion As Integer
        Try
            IntAccion = CInt(forma.TxtAccion.Text)
        Catch ex As Exception
            IntAccion = 0
        End Try

        Cl_FuncionesBD.ValidacionesActualizaCaso(PIntCaso, PEscalamiento, forma.TblEstadoC.TxtClave.Text, forma.TxtSolicita.Text, forma.TblNivelC1.TxtClave.Text,
                                         forma.TblTipoC.TxtClave.Text, forma.TxtSintoma.Text, forma.Diagnostico.TxtClave.Text, forma.TblArea.TxtClave.Text,
                                         forma.TblCausa.TxtClave.Text, forma.TblVersion.TxtClave.Text, forma.Solucion.Text, forma.DatFecha1.Text, forma.DatFecha2.Text, forma.DatFecha3.Text, forma.DatFecha4.Text,
                                         CByte(forma.ChkReqAccion1.Checked), IntAccion, CByte(forma.ChkSatisfecho.Checked),
                                         forma.Tercero.TxtClave.Text, forma.Detalle.Text, forma.TblEnviar.TxtClave.Text, forma.TblActividad.TxtClave.Text,
                                          forma.Referencia.TxtClave.Text, forma.TblUsuarioAsignado.TxtClave.Text, forma.DatFechaInicial.Text, forma.TblCrmParametro4.TxtClave.Text, CInt(forma.tbProgress.EditValue))


        If PEscalamiento = 1 Then
            LeerEvento(True, 0)
        Else
            'LeerEvento(True, 1)
        End If
    End Sub


    ''' <summary>
    ''' Inicia la actividad
    ''' </summary>
    ''' <param name="PIntCaso">Número del caso</param>
    ''' <remarks></remarks>
    Public Sub IniciaActividad(ByVal PIntCaso As Integer)
        Try
            forma.Detalle.Text = ""
            If Cl_FuncionesBD.ValidaCaso(PIntCaso) = False Then
                Exit Sub
            End If

            If Cl_FuncionesBD.GetDetalleEventosSinCerrar(PIntCaso) > 0 Then
                Cl_FuncionesForms.MensajeCritico("Evento con Actividades Pendientes")
                Exit Sub
            End If
            If Cl_FuncionesBD.GetEventoSinAtender1(PIntCaso) > 0 Then
                Cl_FuncionesForms.MensajeCritico("Evento Sin Atender")
                Exit Sub
            End If

            CreaDetalleEvento(PIntCaso, False)
            LeerDetEvento(True, PIntCaso)
            forma.TblActividad.Focus()

        Catch ex As Exception
        End Try
    End Sub
    ''' <summary>
    ''' Crea el detalle del caso
    ''' </summary>
    ''' <param name="PIntCaso">Número del caso</param>
    ''' <param name="PFinalizaAct">Finaliza Actividad</param>
    ''' <remarks></remarks>
    Private Sub CreaDetalleEvento(ByVal PIntCaso As Integer, PFinalizaAct As Boolean)

        Cl_FuncionesBD.CreaDetalleEvento(PIntCaso, PFinalizaAct, forma.TblNivelC1.TxtClave.Text, forma.TblEstadoC.TxtClave.Text, forma.TblTipoC.TxtClave.Text, "")

    End Sub
    ''' <summary>
    ''' Finaliza la actividad
    ''' </summary>
    ''' <param name="PIntCaso">Número de caso</param>
    ''' <remarks></remarks>
    Public Sub FinalizaActividad(ByVal PIntCaso As Integer)

        Dim IntConsecutivo As Integer
        Try
            With forma.DgrDet.GridView1
                IntConsecutivo = .GetRowCellDisplayText(.FocusedRowHandle, "Consecutivo")
            End With

            Cl_FuncionesBD.FinalizaActividad(PIntCaso, forma.Detalle.Text, forma.TblActividad.TxtClave.Text, IntConsecutivo, forma.TblEnviar.TxtClave.Text)
            LeerDetEvento(True, PIntCaso)
        Catch ex As Exception
        End Try
    End Sub

    ''' <summary>
    ''' Imprimir Casos
    ''' </summary>
    ''' <param name="PIntCaso">Número de caso</param>
    ''' <remarks></remarks>
    Public Sub ImprimirCaso(ByVal PIntCaso As Integer)

        'Verificar que el formato este cargado si no esperar a que se carge
        forma.Destino = Cl_FuncionesBD.GetFormatoCampoInteger(forma.IntFormato, "IntDestino")
        Do While forma.FormatoCargado = False
        Loop
        Dim Informe As New Cl_Informes(forma)
        Try
            'Cl_FuncionesBD.SetDocPagoCampoInteger(forma.Transaccion.TxtClave.Text, forma.Documento.Text, "Impresiones", Cl_FuncionesBD.GetDocPagosCampoInteger(forma.Transaccion.TxtClave.Text, forma.Documento.Text, "Impresiones") + 1)
            Informe.ImprimeCaso(GetSqlImprimeCaso(forma.Caso), forma.Reporte, forma.Destino, PIntCaso, forma.IntFormato)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    ''' <summary>
    ''' Obtiene la consulta para imprimir el caso
    ''' </summary>
    ''' <param name="PCaso">Número de caso</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetSqlImprimeCaso(ByVal PCaso As Long) As String

        Try
            Return Cl_FuncionesFormatos.GetSqlCaso(PCaso)

        Catch ex As Exception
            Return ""
        End Try
    End Function
    Public Sub EstablecerFormatoImpresion(Optional ByVal FormatoDestinoRuta As Boolean = True)


        'Dim IntFormato As Integer
        Dim Pformato As Byte()
        forma.Reporte = New XtraReport

        Try
            If FormatoDestinoRuta Then
                forma.IntFormato = Cl_FuncionesBD.GetEmpresaCampoInteger("IntFormatoDocumentoCaso")
            End If

            If FormatoDestinoRuta Then
                'Destino
                forma.Destino = Cl_FuncionesBD.GetFormatoCampoInteger(forma.IntFormato, "IntDestino")



                'Separa Doc
                ' SeparaDoc = Cl_FuncionesBD.GetFormatoCampoBoolean(IntFormato, "BitSeparaDoc")


            End If

            'Informe Ppal
            Pformato = Cl_FuncionesBD.GetFormatoCampoArrByte(forma.IntFormato, "ByteFormato")

            forma.IntTipoFormato = 2

            'Crar memory strem a partir de array de bytes
            Dim Pstrem1 As New MemoryStream(Pformato)
            forma.Reporte.LoadLayout(Pstrem1)


            'Terminar hilo
            forma.trd.Abort()
        Catch ex As ArgumentNullException
            forma.FormatoCargado = True
        Catch ex As ThreadAbortException
            forma.FormatoCargado = True

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Public Sub EstablecerFormato(Optional ByVal FormatoDestinoRuta As Boolean = True)
        forma.FormatoCargado = False
        forma.trd = New Thread(AddressOf EstablecerFormatoImpresion)
        forma.trd.CurrentCulture = Application.CurrentCulture.Clone
        forma.trd.IsBackground = True
        forma.trd.Start()
    End Sub

    Public Function GetTblDetalleDocumento(ByVal pTransaccion As String, ByVal pDocumento As Integer) As DataTable
        Dim Strsql As String = ""
        Dim Cmd As New Cl_EjecutarSQL()

        Strsql = "Select *" & vbCrLf
        Strsql += "From TblDetalleDocumentos" & vbCrLf
        Strsql += "Where IntTransaccion = '" & pTransaccion & "'" & vbCrLf
        Strsql += "And  IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And  IntDocumento = " & pDocumento
        Dim Lector As New DataTable
        Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
        GetTblDetalleDocumento = Lector
    End Function


    Public Sub GetDocumentosCasos(ByVal Foco As Boolean)
        Try
            Dim StrSqlDocumentos As String
            StrSqlDocumentos = "Select IntEmpresa as Empresa" & vbCrLf
            StrSqlDocumentos += ",IntId" & vbCrLf
            StrSqlDocumentos += ",StrDocumento as Descripcion" & vbCrLf
            StrSqlDocumentos += ",DatFecha as Fecha" & vbCrLf
            StrSqlDocumentos += ",StrTipoDoc as Tipo" & vbCrLf
            StrSqlDocumentos += ",StrClaseDoc as Clase" & vbCrLf
            StrSqlDocumentos += ",StrTercero as Tercero" & vbCrLf
            StrSqlDocumentos += ",StrEmpleado as Empleado" & vbCrLf
            StrSqlDocumentos += ",StrArchivo as Archivo" & vbCrLf
            StrSqlDocumentos += ",IntEvento as Caso" & vbCrLf
            StrSqlDocumentos += "From TblGestionDocumentos" & vbCrLf
            StrSqlDocumentos += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
            StrSqlDocumentos += "And  IntEvento = " & forma.Caso & vbCrLf
            Dim PTipos As String
            PTipos = Cl_Versiones.PermisosExtras(4, 0, 0)
            If PTipos <> "NO" Then
                StrSqlDocumentos += "And StrTipoDoc IN(" & PTipos & ")" & vbCrLf
            End If

            StrSqlDocumentos += "Order by IntId" & vbCrLf

            forma.cmdD = New Cl_EjecutarSQL(1)

            forma.DgrDocumentosCasos.DataSource = forma.cmdD.SelectSqlDataSet(StrSqlDocumentos, "TB1").Tables(0)
            forma.cmdD.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            forma.cmdD.ds.Tables(0).Columns("Tercero").DefaultValue = forma.Tercero.TxtClave.Text
            forma.cmdD.ds.Tables(0).Columns("Caso").DefaultValue = forma.Caso
            forma.cmdD.ds.Tables(0).Columns("Empleado").DefaultValue = "0"

            With forma.DgrDocumentosCasos

                .GridView1.Columns("Empresa").Visible = False
                .GridView1.Columns("IntId").Visible = False
                .GridView1.Columns("Tercero").Visible = False
                .GridView1.Columns("Empleado").Visible = False
                .GridView1.Columns("Caso").Visible = False
                .Formatogrid(False)
                .GridView1.Columns("Descripcion").Width = 200
                .GridView1.Columns("Tipo").Width = 100
                .GridView1.Columns("Archivo").Width = 200
                .AltoAnchoGrid(1800, 1800, 15)
                .PonerFormatoColumna("Archivo", forma.FormatoBtn)
                .GridView1.Columns("Tipo").Tag = "TblTiposDoc"
                .GridView1.Columns("Tipo").ColumnEdit = Cl_Funciones.GetHgiLookup("TblTiposDoc", 2)
                .GridView1.Columns("Clase").Tag = "TblClasesDoc"
                .GridView1.Columns("Clase").ColumnEdit = Cl_Funciones.GetHgiLookup("TblClasesDoc", 2)
                .SetPermisosGrid(forma.StrOpcion)

            End With



            If Foco = True Then
                forma.DgrDocumentosCasos.Focus()
            End If



        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub


    Public Sub GetCasosRelacionados()
        Try
            Dim StrSql As String
            StrSql = "Select R.IntEmpresa as Empresa" & vbCrLf
            StrSql += ",IntEventoPPal as EventoPPal " & vbCrLf
            StrSql += ",IntEventoRalacionado as Caso" & vbCrLf
            StrSql += ",TblEventos.StrDescripcion as Sintoma" & vbCrLf
            StrSql += "From  TblEventosRelacionados R" & vbCrLf
            StrSql += "INNER Join TblEventos on R.IntEventoRalacionado = TblEventos.IntIdEvento And R.IntEmpresa = TblEventos.IntEmpresa " & vbCrLf
            StrSql += "Where R.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += " And  IntEventoPPal = " & forma.Caso & vbCrLf


            forma.cmdCasos = New Cl_EjecutarSQL(1)
            LeerDatosComando(forma.cmdCasos)
            forma.DgrCasos.DataSource = forma.cmdCasos.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            forma.cmdCasos.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            forma.cmdCasos.ds.Tables(0).Columns("EventoPPal").DefaultValue = forma.Caso


            With forma.DgrCasos

                .GridView1.Columns("Empresa").Visible = False
                .GridView1.Columns("EventoPPal").Visible = False
                .Formatogrid(False)
                .GridView1.Columns("Sintoma").Width = 400
                .SetPermisosGrid(forma.StrOpcion)

            End With

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

    Private Sub LeerDatosComando(ByRef Cmd As Cl_EjecutarSQL)
        Dim j As Integer
        Dim SqlUpdate As String
        Dim SqlInsert As String
        Dim SqlDelete As String
        Dim StrCondicion As String
        Cmd.da.UpdateCommand = Cmd.SqlUpdate
        Cmd.da.DeleteCommand = Cmd.SqlDelete
        Cmd.da.InsertCommand = Cmd.SqlInsert
        Try

            Dim Param(3) As Cl_VariablesGlobales.Parametro


            Dim CmdTipoD As New Cl_EjecutarSQL(1)
            Param(1).Campo = "Empresa"
            Param(2).Campo = "EventoPPal"
            Param(3).Campo = "Caso"






            For j = 1 To UBound(Param)
                Cl_FuncionesBD.GetDatosParametro(Param(j))
                Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@" & Param(j).Campo, Param(j).Tipo, Param(j).Tamamo, Param(j).Campo))
                Cmd.SqlInsert.Parameters.Add(New SqlClient.SqlParameter("@" & Param(j).Campo, Param(j).Tipo, Param(j).Tamamo, Param(j).Campo))
                Cmd.SqlDelete.Parameters.Add(New SqlClient.SqlParameter("@" & Param(j).Campo, Param(j).Tipo, Param(j).Tamamo, Param(j).Campo))
            Next


            'Condicion de los comandos
            StrCondicion = " Where IntEmpresa=@Empresa" & vbCrLf
            StrCondicion += "And IntEventoPPal=@EventoPPal" & vbCrLf
            StrCondicion += "And IntEventoRalacionado=@Caso" & vbCrLf


            'Comando Update
            SqlUpdate = "Update TblEventosRelacionados " & vbCrLf
            SqlUpdate += "Set IntEventoPPal=@EventoPPal" & vbCrLf
            SqlUpdate += ", IntEventoRalacionado=@Caso" & vbCrLf


            SqlUpdate = SqlUpdate & StrCondicion
            Cmd.SqlUpdate.CommandText = SqlUpdate

            'Comando Insert
            SqlInsert = "Insert  into  TblEventosRelacionados(IntEmpresa,IntEventoPPal,IntEventoRalacionado"
            SqlInsert += ")"
            SqlInsert += " Select @Empresa" & vbCrLf
            SqlInsert += ",@EventoPPal" & vbCrLf
            SqlInsert += ",@Caso" & vbCrLf

            Cmd.SqlInsert.CommandText = SqlInsert

            'Comando Delete
            SqlDelete = "Delete From TblEventosRelacionados " & vbCrLf
            SqlDelete += StrCondicion & vbCrLf
            Cmd.SqlDelete.CommandText = SqlDelete

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
End Class
