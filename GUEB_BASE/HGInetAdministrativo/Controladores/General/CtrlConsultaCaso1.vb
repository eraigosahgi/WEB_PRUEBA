Imports FworkHgi
Imports HGInetFormularios
Imports System.IO
Imports System.Threading
Imports DevExpress.XtraReports.UI
Imports HGInetControladores
Imports DevExpress.XtraGrid.Views.Grid
Imports HGIFe

Public Class CtrlConsultaCaso1
    Public forma As FrmConsultaCaso1

    Public Sub New(ByVal form As FrmConsultaCaso1)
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
                    StrCondicion = StrCondicion & Cl_FuncionesBD.GetCondCombo(forma.Tercero, "TblTerceros.StrIdTercero") & vbCrLf
                    StrCondicion = StrCondicion & Cl_FuncionesBD.GetCondCombo(forma.TblReferencia, "TblEventos.StrReferencia") & vbCrLf
                    StrCondicion = StrCondicion & Cl_FuncionesBD.GetCondCombo(forma.TblVersion, "TblEventos.StrVersion") & vbCrLf
                    StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblCrmParametro4, "TblEventos.StrParametro4") & vbCrLf
                    StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblPrioridadesEventos, "TblEventos.IntPrioridad") & vbCrLf
                    StrCondicion += Cl_FuncionesBD.GetCondCombo(forma.TblAsignado, "TblEventos.StrUsuarioAsignado") & vbCrLf
                Case 1
                    StrCondicion += " And TblEventos.IntIdEvento = " & forma.TxtCaso.EditValue & vbCrLf
                Case 2
                    StrCondicion += " And TblEventos.StrDescripcion Like '%" & forma.TxtSintoma.Text & "%'" & vbCrLf

                Case 3
                    StrCondicion += " And TblEventos.StrSolucion Like '%" & forma.Solucion.Text & "%'" & vbCrLf

            End Select

            StrSql = "Select TblEventos.IntIdEvento as Caso" & vbCrLf
            StrSql += ",TblEventos.StrTipoEvento as Tipo" & vbCrLf
            StrSql += ",TblEventos.IntEstado as Estado" & vbCrLf
            StrSql += ",TblEventos.Intnivel as Nivel" & vbCrLf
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
            StrSql += ", TblEventos.StrParametro4 as parametro4"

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
                .Columns("parametro4").Visible = False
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
                forma.DgrEvento1.PonerFormatoColumna("Caso", forma.FormatoBtn)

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
