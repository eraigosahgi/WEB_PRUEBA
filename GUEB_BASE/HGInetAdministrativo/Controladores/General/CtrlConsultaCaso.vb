Imports FworkHgi
Imports HGInetFormularios
Imports System.IO
Imports System.Threading
Imports DevExpress.XtraReports.UI
Imports HGIFe
Imports DevExpress.XtraGrid.Views.Grid

Public Class CtrlConsultaCaso
    Public forma As FrmConsultaCaso

    Public Sub New(ByVal form As FrmConsultaCaso)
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
            Select Case PTipoConsulta
                Case 0
                    forma.TxtCaso.EditValue = 0
                    StrCondicion = StrCondicion & Cl_FuncionesBD.GetCondCombo(forma.TblTipo1, "TblEventos.StrTipoEvento") & vbCrLf
                    StrCondicion = StrCondicion & Cl_FuncionesBD.GetCondCombo(forma.TblEstado, "TblEventos.IntEstado") & vbCrLf
                    StrCondicion = StrCondicion & Cl_FuncionesBD.GetCondCombo(forma.TblNivel, "TblEventos.Intnivel") & vbCrLf
                Case 1
                    StrCondicion += " And TblEventos.IntIdEvento = " & forma.TxtCaso.EditValue & vbCrLf
                Case 2
                    StrCondicion += " And TblEventos.StrDescripcion Like '%" & forma.TxtSintoma.Text & "%'" & vbCrLf

                Case 3
                    StrCondicion += " And TblEventos.StrSolucion Like '%" & forma.Solucion.Text & "%'" & vbCrLf

            End Select

            StrSql = "Select TblEventos.IntIdEvento as Caso" & vbCrLf
            StrSql += ",TblEventos.IntEstado as Estado" & vbCrLf
            StrSql += ",TblEventos.IntPrioridad as Pr" & vbCrLf
            If Cl_VariablesGlobales.MostrarTransDoc Then
                StrSql += ",TblEventos.IntTransaccion as Tr" & vbCrLf
                StrSql += ",TblEventos.IntDocumento as Doc" & vbCrLf
            End If
            If Cl_VariablesGlobales.MostrarFecVen Then
                StrSql += ",TblDocumentos.DatVencimiento as FechaVence" & vbCrLf
            End If
            StrSql += ",TblEventos.StrTercero as Tercero" & vbCrLf
            StrSql += ",TblTerceros.StrNombre as NombreTercero" & vbCrLf
            StrSql += ",TblEventos.StrRecibio as Recibio" & vbCrLf
            StrSql += ",TblEventos.DatFecha as Fecha" & vbCrLf
            'se valida si el caso esta cerrado para el calculo del tiempo a mostrar
            StrSql += ",case when TblEventos.DatFechaCerro is null then  dbo.calcularTiempo(TblEventos.datfecha,GETDATE(),2) else dbo.calcularTiempo(TblEventos.datfecha,TblEventos.DatFechaCerro,2) end as Tiempo" & vbCrLf
            StrSql += ",TblEventos.StrAtendio as Atendio" & vbCrLf
            StrSql += ",TblEventos.DatFechaSol as FechaA" & vbCrLf
            StrSql += ",TblEventos.DatFechaUltAct as UltAct" & vbCrLf
            StrSql += ",TblEventos.DatFechaProy as FechaPr" & vbCrLf
            StrSql += ",TblEventos.DatFecha2 as FechaPr2" & vbCrLf
            StrSql += ",TblEventos.DatFecha3 as Fecha3" & vbCrLf
            StrSql += ",TblEventos.DatFecha4 as Fecha4" & vbCrLf
            StrSql += ",TblEventos.DatFechaCerro as FechaC" & vbCrLf
            StrSql += ",TblEventos.StrReferencia as Referencia" & vbCrLf
            StrSql += ",TblEventos.StrVersion as Version" & vbCrLf
            StrSql += ",TblEventos.StrUsuarioAsignado as Asignado" & vbCrLf
            StrSql += " FROM TblEventos INNER JOIN TblTerceros ON TblEventos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
            If Cl_VariablesGlobales.MostrarFecVen Then
                StrSql += " INNER JOIN TblDocumentos ON TblEventos.IntEmpresa = TblDocumentos.IntEmpresa and TblEventos.IntTransaccion = TblDocumentos.IntTransaccion and  TblEventos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
            End If
            StrSql += StrCondicion
            StrSql += " Order by TblEventos.IntPrioridad Desc,TblEventos.DatFecha asc" & vbCrLf

            forma.DgrEvento1.DataSource = forma.cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            With forma.DgrEvento1.GridView1
                '.Columns("CodTercero").Visible = False
                .Columns("Referencia").Visible = False
                .Columns("Version").Visible = False
                .Columns("Asignado").Visible = False
                forma.DgrEvento1.Formatogrid(False)
                .Columns("Caso").Width = 100
                .Columns("Pr").Width = 30
                .Columns("Estado").Width = 45
                .Columns("Asignado").Width = 100
                If Cl_VariablesGlobales.MostrarTransDoc Then
                    .Columns("Tr").Width = 35
                    .Columns("Doc").Width = 50
                End If
                If Cl_VariablesGlobales.MostrarFecVen Then
                    .Columns("FechaVence").Width = 95
                    .Columns("FechaVence").DisplayFormat.FormatString = "G"
                End If
                .Columns("Tercero").Tag = "TblTerceros"
                .Columns("NombreTercero").Width = 200
                .Columns("Fecha").Width = 95
                .Columns("FechaA").Width = 95
                .Columns("FechaC").Width = 95
                .Columns("UltAct").Width = 95
                .Columns("FechaPr").Width = 80
                'forma.DgrEvento1.AltoAnchoGrid(1000, 1000, 8)
                .Columns("Caso").DisplayFormat.FormatString = "#"
                .Columns("Pr").DisplayFormat.FormatString = "#"
                .Columns("Pr").ToolTip = "Prioridad"
                .Columns("Pr").Tag = "TblPrioridadEsEventos"
                .Columns("Fecha").DisplayFormat.FormatString = "G"
                .Columns("FechaA").DisplayFormat.FormatString = "G"
                .Columns("FechaA").ToolTip = "Fecha Atencion"
                .Columns("UltAct").DisplayFormat.FormatString = "G"
                .Columns("UltAct").ToolTip = "Ultima Actualización"
                '.Columns("FechaPr").DisplayFormat.FormatString = "G"
                .Columns("FechaPr").DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
                .Columns("FechaPr").DisplayFormat.FormatString = "d"
                .Columns("FechaPr").ToolTip = "Fecha Proyectada"
                .Columns("FechaC").DisplayFormat.FormatString = "G"
                .Columns("FechaC").ToolTip = "Fecha Cierre"


                If Cl_VariablesGlobales.CrmFecha1 Then
                    .Columns("FechaPr").Visible = True
                    .Columns("FechaPr").Caption = Cl_VariablesGlobales.CrmDesFecha1

                Else
                    .Columns("FechaPr").Visible = False
                End If

                If Cl_VariablesGlobales.CrmFecha2 Then
                    .Columns("FechaPr2").Visible = True
                    .Columns("FechaPr2").Caption = Cl_VariablesGlobales.CrmDesFecha2
                Else
                    .Columns("FechaPr2").Visible = False
                End If

                If Cl_VariablesGlobales.CrmFecha3 Then
                    .Columns("Fecha3").Visible = True
                    .Columns("Fecha3").Caption = Cl_VariablesGlobales.CrmDesFecha3
                Else
                    .Columns("Fecha3").Visible = False
                End If
                If Cl_VariablesGlobales.CrmFecha4 Then
                    .Columns("Fecha4").Visible = True
                    .Columns("Fecha4").Caption = Cl_VariablesGlobales.CrmDesFecha4
                Else
                    .Columns("Fecha4").Visible = False
                End If

            End With


            If Foco = True Then
                forma.DgrEvento1.Focus()
            End If
            forma.LblCasos1.Text = forma.DgrEvento1.GridView1.RowCount - 1 & " Casos"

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
                forma.DgrDet.AltoAnchoGrid(400, 400, 7)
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

        Cl_FuncionesBD.ValidacionesActualizaCaso(PIntCaso, PEscalamiento, forma.TblEstadoC.TxtClave.Text, forma.TxtSolicita.Text, forma.TblNivelC1.TxtClave.Text,
                                         forma.TblTipoC.TxtClave.Text, forma.TxtSintoma.Text, forma.Diagnostico.TxtClave.Text, forma.TblArea.TxtClave.Text,
                                         forma.TblCausa.TxtClave.Text, forma.TblVersion.TxtClave.Text, forma.Solucion.Text, forma.DatFecha1.Text, forma.DatFecha2.Text,
                                        "00:00:00", "00:00:00", CByte(forma.ChkReqAccion1.Checked), forma.TxtAccion.EditValue, CByte(forma.ChkSatisfecho.Checked),
                                         forma.Tercero.TxtClave.Text, forma.Detalle.Text, forma.TblEnviar.TxtClave.Text, forma.TblActividad.TxtClave.Text,
                                                 forma.Referencia.TxtClave.Text, forma.TblUsuarioAsignado.TxtClave.Text, "00:00:00", "0", 0)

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
    ''' Actualiza el caso para se atentido
    ''' </summary>
    ''' <param name="PIntCaso">codigo del caso</param>
    ''' <remarks></remarks>
    Public Sub TomaCaso(ByVal PIntCaso As Integer)
        If Cl_FuncionesBD.GetEventoSinAtender1(PIntCaso) Then

            Cl_FuncionesBD.TomaCaso(PIntCaso)

            With forma.DgrEvento1.GridView1
                .SetRowCellValue(.FocusedRowHandle, "Atendio", Cl_FuncionesBD.GetEventoCampoString(PIntCaso, "StrAtendio"))
                .SetRowCellValue(.FocusedRowHandle, "FechaA", Cl_FuncionesBD.GetEventoCampoFecha(PIntCaso, "DatFechaSol"))

            End With

        End If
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
            Informe.ImprimeCaso(GetSqlImprimeCaso(forma.TxtCaso.EditValue), forma.Reporte, forma.Destino, PIntCaso, forma.IntFormato)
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
    ''' <summary>
    ''' Actualiza el campo referencia del encabezado.
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub ActualizaRefernciaCaso()
        Dim StrSql As String

        With forma.DgrEvento1.GridView1
            If forma.Referencia.TxtClave.Text <> .GetRowCellDisplayText(.FocusedRowHandle, "Referencia") Then
                StrSql = "Update TblEventos" & vbCrLf
                StrSql += "Set StrReferencia = '" & forma.Referencia.TxtClave.Text & "'" & vbCrLf
                StrSql += "Where IntIdEvento = " & .GetRowCellDisplayText(.FocusedRowHandle, "Caso") & vbCrLf
                Cl_Funciones.EjecutaInstruccion(StrSql, 1)
            End If

        End With

    End Sub
    ''' <summary>
    ''' Actualiza el campo Usuario que tiene asignado la solución del caso ubicado en el encabezado.
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub ActualizaUsuarioAsignado()
        Dim StrSql As String

        With forma.DgrEvento1.GridView1
            If forma.TblUsuarioAsignado.TxtClave.Text <> .GetRowCellDisplayText(.FocusedRowHandle, "Asignado") Then
                StrSql = "Update TblEventos" & vbCrLf
                StrSql += "Set StrUsuarioAsignado = '" & forma.TblUsuarioAsignado.TxtClave.Text & "'" & vbCrLf
                StrSql += "Where IntIdEvento = " & .GetRowCellDisplayText(.FocusedRowHandle, "Caso") & vbCrLf
                Cl_Funciones.EjecutaInstruccion(StrSql, 1)
            End If

        End With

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

    Public Sub ActualizaPrioridadCaso(ByVal PIntvalor As Integer, PIntCaso As Integer)
        Dim StrSql As String

        StrSql = "Update TblEventos" & vbCrLf
        StrSql += "Set IntPrioridad = " & PIntvalor & vbCrLf
        StrSql += "Where IntIdEvento = " & PIntCaso & vbCrLf
        StrSql += "And IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
        Cl_Funciones.EjecutaInstruccion(StrSql, 1)
    End Sub
End Class
