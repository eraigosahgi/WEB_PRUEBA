Imports DevExpress.XtraReports.UI
Imports FworkHgi
Imports System.IO
Imports HGIFe

Public Class Frm_DesingInf
    Public reporte As New XtraReport
    Public ObjFrmReportes As FrmFormatosNet
    Public MiFuncionesForms As New Cl_FuncionesForms(ObjFrmReportes)
    Public ds As DataSet
    Public ds1 As DataSet
    Public ds2 As DataSet
    Public EstadoReporte As Boolean = False
    Public Tabla As HgiComboTabla
    Public Documento As Long
    Public PFormato As Integer

    Private Sub Frm_DesingInf_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If EstadoReporte Then
            If Cl_FuncionesForms.MensajeInterrogacion("El formato a cambiado desea guardar los cambios?", True) = DialogResult.Yes Then
                Guardar()
            End If
        End If
    End Sub

    Private Sub Frm_DesingInf_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            'se coloca para deshabilitar mensaje que si se cambia el origen de datos de databinding
            DevExpress.XtraReports.Configuration.Settings.Default.UserDesignerOptions.DataBindingMode = DevExpress.XtraReports.UI.PromptBoolean.False

            Select Case CInt(ObjFrmReportes.CboTipoFormato.EditValue)

                Case 1
                    'Documentos 
                    Select Case ObjFrmReportes.FormatoActual
                        Case "Encabezado"
                            If Not IsArray(ObjFrmReportes.HgiMemoFormato.EditValue) Then
                                ObjFrmReportes.CrearInforme(CType(ObjFrmReportes.CboTipoFormato.EditValue, Byte))
                            End If
                            Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato.EditValue, Byte()))
                            reporte.LoadLayout(Pstream)
                            ds = Cl_FuncionesFormatos.GetDataSetDocumentos(Cl_FuncionesFormatos.GetSqlDocumentos(Tabla.TxtClave.Text, Documento, ObjFrmReportes.HgiText1.EditValue))

                            If Cl_FuncionesArchivos.ValidarArchivo(My.Application.Info.DirectoryPath & "\DataSetDocumentos.Xml", False) Then
                                ds.ReadXml(My.Application.Info.DirectoryPath & "\DataSetDocumentos.Xml")

                            End If
                            reporte.DataSource = ds
                            XrDesignPanel1.OpenReport(reporte)

                        Case "Anexo"
                            If Not IsArray(ObjFrmReportes.HgiMemoFormato1.EditValue) Then
                                ObjFrmReportes.CrearInformeAnexo()
                            End If
                            Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato1.EditValue, Byte()))
                            reporte.LoadLayout(Pstream)
                            'ds1 = New DataSetCartera()
                            Cl_VariablesGlobales.TipoAnexo(0) = ObjFrmReportes.CboTipoAnexo.EditValue
                            ds1 = Cl_FuncionesFormatos.GetDataSetAnexo(Cl_FuncionesFormatos.GetSqlAnexo(Me, 0, ObjFrmReportes.HgiText1.EditValue, Tabla.TxtClave.Text, Documento))
                            If Cl_FuncionesArchivos.ValidarArchivo(My.Application.Info.DirectoryPath & "\DataSetCartera.Xml", False) Then
                                ds1.ReadXml(My.Application.Info.DirectoryPath & "\DataSetCartera.Xml")
                            End If
                            reporte.DataSource = ds1
                            XrDesignPanel1.OpenReport(reporte)

                        Case "Detalle"
                            If Not IsArray(ObjFrmReportes.HgiMemoFormato2.EditValue) Then
                                ObjFrmReportes.CrearInformeDetalle()
                            End If
                            Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato2.EditValue, Byte()))
                            reporte.LoadLayout(Pstream)
                            'ds2 = New DataSetDetalleDoc
                            ds2 = Cl_FuncionesFormatos.GetDataSetDetalleDoc(Cl_FuncionesFormatos.GetSqlDetDoc(Tabla.TxtClave.Text, Documento, "", ObjFrmReportes.ChkAgrupa.EditValue, PFormato, ObjFrmReportes.ChkAgrupaDetalle.EditValue))
                            If Cl_FuncionesArchivos.ValidarArchivo(My.Application.Info.DirectoryPath & "\DataSetDetalleDoc.Xml", False) Then
                                ds2.ReadXml(My.Application.Info.DirectoryPath & "\DataSetDetalleDoc.Xml")

                            End If
                            reporte.DataSource = ds2
                            XrDesignPanel1.OpenReport(reporte)
                    End Select

                Case 2
                    'Pagos 




                    Select Case ObjFrmReportes.FormatoActual
                        Case "Encabezado"
                            If Not IsArray(ObjFrmReportes.HgiMemoFormato.EditValue) Then
                                ObjFrmReportes.CrearInforme(CType(ObjFrmReportes.CboTipoFormato.EditValue, Byte))
                            End If
                            Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato.EditValue, Byte()))
                            reporte.LoadLayout(Pstream)
                            'ds = Cl_FuncionesBD.GetDataSetPagos(Cl_FuncionesBD.GetSqlPago("0", 0))
                            ds = Cl_FuncionesFormatos.GetDataSetPagos(Cl_FuncionesFormatos.GetSqlPago(Tabla.TxtClave.Text, Documento, ObjFrmReportes.HgiText1.EditValue))

                            If Cl_FuncionesArchivos.ValidarArchivo(My.Application.Info.DirectoryPath & "\DataSetPagos.Xml", False) Then
                                ds.ReadXml(My.Application.Info.DirectoryPath & "\DataSetPagos.Xml")
                            End If
                            reporte.DataSource = ds
                            XrDesignPanel1.OpenReport(reporte)


                        Case "Anexo"
                            If Not IsArray(ObjFrmReportes.HgiMemoFormato1.EditValue) Then
                                ObjFrmReportes.CrearInformeAnexo()
                            End If
                            Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato1.EditValue, Byte()))
                            reporte.LoadLayout(Pstream)
                            'ds1 = New DataSetCartera()
                            Cl_VariablesGlobales.TipoAnexo(0) = ObjFrmReportes.CboTipoAnexo.EditValue
                            ds1 = Cl_FuncionesFormatos.GetDataSetAnexo(Cl_FuncionesFormatos.GetSqlAnexo(Me, 0, ObjFrmReportes.HgiText1.EditValue, Tabla.TxtClave.Text, Documento))
                            If Cl_FuncionesArchivos.ValidarArchivo(My.Application.Info.DirectoryPath & "\DataSetCartera.Xml", False) Then
                                ds1.ReadXml(My.Application.Info.DirectoryPath & "\DataSetCartera.Xml")
                            End If
                            reporte.DataSource = ds1
                            XrDesignPanel1.OpenReport(reporte)


                    End Select
                Case 3
                    'Causaciones
                    If Not IsArray(ObjFrmReportes.HgiMemoFormato.EditValue) Then
                        ObjFrmReportes.CrearInforme(CType(ObjFrmReportes.CboTipoFormato.EditValue, Byte))
                    End If
                    Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato.EditValue, Byte()))
                    reporte.LoadLayout(Pstream)
                    ds = Cl_FuncionesFormatos.GetDataCausacion(Cl_FuncionesFormatos.GetSqlCausacion(Tabla.TxtClave.Text, Documento, ObjFrmReportes.HgiText1.EditValue))
                    If Cl_FuncionesArchivos.ValidarArchivo(My.Application.Info.DirectoryPath & "\DataSetCausasiones.Xml", False) Then
                        ds.ReadXml(My.Application.Info.DirectoryPath & "\DataSetCausaciones.Xml")

                    End If

                    reporte.DataSource = ds
                    XrDesignPanel1.OpenReport(reporte)

                Case 4
                    'Comprobante Contable
                    If Not IsArray(ObjFrmReportes.HgiMemoFormato.EditValue) Then
                        ObjFrmReportes.CrearInforme(CType(ObjFrmReportes.CboTipoFormato.EditValue, Byte))
                    End If
                    Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato.EditValue, Byte()))
                    reporte.LoadLayout(Pstream)
                    ds = Cl_FuncionesFormatos.GetDataComprobante(Cl_FuncionesFormatos.GetSqlComprobante(Tabla.TxtClave.Text, Documento, ObjFrmReportes.HgiText1.EditValue))
                    reporte.DataSource = ds
                    XrDesignPanel1.OpenReport(reporte)
                Case 5
                    'Planilla de nomina
                    If Not IsArray(ObjFrmReportes.HgiMemoFormato.EditValue) Then
                        ObjFrmReportes.CrearInforme(CType(ObjFrmReportes.CboTipoFormato.EditValue, Byte))
                    End If
                    Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato.EditValue, Byte()))
                    reporte.LoadLayout(Pstream)
                    Dim Tabla1 As New HgiComboTabla
                    Tabla1.TxtClave.Text = "*"
                    Dim CboCombo1A As New HgiCombo
                    CboCombo1A.Text = "Todas"
                    ds = Cl_FuncionesFormatos.GetDataReporte(Cl_FuncionesFormatos.GetSqlPlanilla("", Tabla, Tabla1, Tabla1, Tabla1, "", True, True, True, CboCombo1A))
                    reporte.DataSource = ds
                    XrDesignPanel1.OpenReport(reporte)
                Case 6
                    'Casos
                    If Not IsArray(ObjFrmReportes.HgiMemoFormato.EditValue) Then
                        ObjFrmReportes.CrearInforme(CType(ObjFrmReportes.CboTipoFormato.EditValue, Byte))
                    End If
                    Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato.EditValue, Byte()))
                    reporte.LoadLayout(Pstream)
                    Dim Tabla1 As New HgiComboTabla
                    Tabla1.TxtClave.Text = "*"
                    ds = Cl_FuncionesFormatos.GetDataReporte(Cl_FuncionesFormatos.GetSqlCaso(Tabla.TxtClave.Text))
                    reporte.DataSource = ds

                    XrDesignPanel1.OpenReport(reporte)
                Case 7, 8
                    'Productos
                    If Not IsArray(ObjFrmReportes.HgiMemoFormato.EditValue) Then
                        ObjFrmReportes.CrearInforme(CType(ObjFrmReportes.CboTipoFormato.EditValue, Byte))
                    End If
                    Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato.EditValue, Byte()))
                    reporte.LoadLayout(Pstream)
                    Dim Tabla1 As New HgiComboTabla
                    Tabla1.TxtClave.Text = "*"
                    Select Case CInt(ObjFrmReportes.CboTipoFormato.EditValue)
                        Case 7
                            ds = Cl_FuncionesFormatos.GetDataReporte(Cl_FuncionesBD.GetSqlProducto(Tabla, "", "0", "0", "0"))
                        Case 8
                            ds = Cl_FuncionesFormatos.GetDataReporte(Cl_FuncionesBD.GetSqlTercero(Tabla, ""))
                        Case Else

                    End Select

                    reporte.DataSource = ds

                    XrDesignPanel1.OpenReport(reporte)

                Case 9
                    'Votos
                    If Not IsArray(ObjFrmReportes.HgiMemoFormato.EditValue) Then
                        ObjFrmReportes.CrearInforme(CType(ObjFrmReportes.CboTipoFormato.EditValue, Byte))
                    End If
                    Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato.EditValue, Byte()))
                    reporte.LoadLayout(Pstream)
                    Dim Tabla1 As New HgiComboTabla
                    Tabla1.TxtClave.Text = "*"
                    ds = Cl_FuncionesFormatos.GetDataReporte(Cl_FuncionesFormatos.GetSqlVotos(Now.Date, Tabla, Tabla1, True))
                    reporte.DataSource = ds

                    XrDesignPanel1.OpenReport(reporte)

                Case 10
                    'Planilla de Cesantias
                    If Not IsArray(ObjFrmReportes.HgiMemoFormato.EditValue) Then
                        ObjFrmReportes.CrearInforme(CType(ObjFrmReportes.CboTipoFormato.EditValue, Byte))
                    End If
                    Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato.EditValue, Byte()))
                    reporte.LoadLayout(Pstream)
                    Dim Tabla1 As New HgiComboTabla
                    Tabla1.TxtClave.Text = "*"
                    ds = Cl_FuncionesFormatos.GetDataReporte(Cl_FuncionesFormatos.GetSqlCesantias1("", Tabla, Tabla1, Tabla1, Tabla1))
                    reporte.DataSource = ds

                    XrDesignPanel1.OpenReport(reporte)
                Case 11
                    'Liquidación Definitiva
                    If Not IsArray(ObjFrmReportes.HgiMemoFormato.EditValue) Then
                        ObjFrmReportes.CrearInforme(CType(ObjFrmReportes.CboTipoFormato.EditValue, Byte))
                    End If
                    Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato.EditValue, Byte()))
                    reporte.LoadLayout(Pstream)
                    Dim Tabla1 As New HgiComboTabla
                    Tabla1.TxtClave.Text = "*"
                    ds = Cl_FuncionesFormatos.GetDataReporte(Cl_FuncionesFormatos.GetSqlLiquidacionDef(Tabla, Tabla1, Tabla1, Tabla1))

                    reporte.DataSource = ds

                    XrDesignPanel1.OpenReport(reporte)

                Case 12
                    'Recaudos
                    If Not IsArray(ObjFrmReportes.HgiMemoFormato.EditValue) Then
                        ObjFrmReportes.CrearInforme(CType(ObjFrmReportes.CboTipoFormato.EditValue, Byte))
                    End If
                    Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato.EditValue, Byte()))
                    reporte.LoadLayout(Pstream)

                    ds = Cl_FuncionesFormatos.GetDataReporte(Cl_FuncionesFormatos.GetSqlRecaudos(Documento))
                    reporte.DataSource = ds

                    XrDesignPanel1.OpenReport(reporte)
                Case 13
                    'Planilla de Prima
                    If Not IsArray(ObjFrmReportes.HgiMemoFormato.EditValue) Then
                        ObjFrmReportes.CrearInforme(CType(ObjFrmReportes.CboTipoFormato.EditValue, Byte))
                    End If
                    Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato.EditValue, Byte()))
                    reporte.LoadLayout(Pstream)
                    Dim Tabla1 As New HgiComboTabla
                    Tabla1.TxtClave.Text = "*"
                    ds = Cl_FuncionesFormatos.GetDataReporte(Cl_FuncionesFormatos.GetSqlPrima("", Tabla, Tabla1, Tabla1, Tabla1))
                    reporte.DataSource = ds

                    XrDesignPanel1.OpenReport(reporte)
                Case 14
                    'Planilla de Cesantias Anticipadas
                    If Not IsArray(ObjFrmReportes.HgiMemoFormato.EditValue) Then
                        ObjFrmReportes.CrearInforme(CType(ObjFrmReportes.CboTipoFormato.EditValue, Byte))
                    End If
                    Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato.EditValue, Byte()))
                    reporte.LoadLayout(Pstream)
                    Dim Tabla1 As New HgiComboTabla
                    Tabla1.TxtClave.Text = "*"
                    ds = Cl_FuncionesFormatos.GetDataReporte(Cl_FuncionesFormatos.GetSqlCesantiasAnt("", Tabla, Date.Now))
                    reporte.DataSource = ds

                    XrDesignPanel1.OpenReport(reporte)
                Case 15
                    'Lista Chequeo
                    Select Case ObjFrmReportes.FormatoActual
                        Case "Encabezado"
                            If Not IsArray(ObjFrmReportes.HgiMemoFormato.EditValue) Then
                                ObjFrmReportes.CrearInforme(CType(ObjFrmReportes.CboTipoFormato.EditValue, Byte))
                            End If
                            Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato.EditValue, Byte()))
                            reporte.LoadLayout(Pstream)
                            ds = Cl_FuncionesFormatos.GetDataSetDocumentos(Cl_FuncionesFormatos.GetSqlDocumentos(Tabla.TxtClave.Text, Documento, ObjFrmReportes.HgiText1.EditValue))

                            If Cl_FuncionesArchivos.ValidarArchivo(My.Application.Info.DirectoryPath & "\DataSetDocumentos.Xml", False) Then
                                ds.ReadXml(My.Application.Info.DirectoryPath & "\DataSetDocumentos.Xml")

                            End If
                            reporte.DataSource = ds
                            XrDesignPanel1.OpenReport(reporte)
                        Case "Detalle"
                            If Not IsArray(ObjFrmReportes.HgiMemoFormato2.EditValue) Then
                                ObjFrmReportes.CrearInformeDetalle()
                            End If
                            Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato2.EditValue, Byte()))
                            reporte.LoadLayout(Pstream)
                            'ds2 = New DataSetDetalleDoc
                            ds2 = Cl_FuncionesFormatos.GetDataSetlistachequeo(Cl_FuncionesFormatos.GetSqlListachequeo(Tabla.TxtClave.Text, Documento))
                            If Cl_FuncionesArchivos.ValidarArchivo(My.Application.Info.DirectoryPath & "\DataSetListachequeo.Xml", False) Then
                                ds2.ReadXml(My.Application.Info.DirectoryPath & "\DataSetListachequeo.Xml")

                            End If
                            reporte.DataSource = ds2
                            XrDesignPanel1.OpenReport(reporte)
                    End Select
                Case 16
                    'Certificado Laboral
                    If Not IsArray(ObjFrmReportes.HgiMemoFormato.EditValue) Then
                        ObjFrmReportes.CrearInforme(CType(ObjFrmReportes.CboTipoFormato.EditValue, Byte))
                    End If
                    Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato.EditValue, Byte()))
                    reporte.LoadLayout(Pstream)
                    Dim Tabla1 As New HgiComboTabla
                    Tabla1.TxtClave.Text = "*"
                    ds = Cl_FuncionesFormatos.GetDataReporte(Cl_FuncionesFormatos.GetSqlCertificadoLab(Cl_FuncionesBD.GetCondCombo(Tabla, "TblEmpleados.StrIdEmpleado")))
                    reporte.DataSource = ds
                    XrDesignPanel1.OpenReport(reporte)
                Case 17
                    'Saldo Contable
                    If Not IsArray(ObjFrmReportes.HgiMemoFormato.EditValue) Then
                        ObjFrmReportes.CrearInforme(CType(ObjFrmReportes.CboTipoFormato.EditValue, Byte))
                    End If
                    Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato.EditValue, Byte()))
                    reporte.LoadLayout(Pstream)
                    Dim Tabla1 As New HgiComboTabla
                    Tabla1.TxtClave.Text = "*"
                    ds = Cl_FuncionesFormatos.GetDataReporte(Cl_FuncionesFormatos.GetSqlSaldosContables(Tabla, Tabla1, Tabla1, Tabla1, Tabla1))
                    reporte.DataSource = ds
                    XrDesignPanel1.OpenReport(reporte)
                Case 18
                    'Pagos con Anexo 
                    Select Case ObjFrmReportes.FormatoActual
                        Case "Encabezado"
                            If Not IsArray(ObjFrmReportes.HgiMemoFormato.EditValue) Then
                                ObjFrmReportes.CrearInforme(CType(ObjFrmReportes.CboTipoFormato.EditValue, Byte))
                            End If
                            Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato.EditValue, Byte()))
                            reporte.LoadLayout(Pstream)
                            ds = Cl_FuncionesFormatos.GetDataSetPagosEncabezado(Cl_FuncionesFormatos.GetSqlPagoEncabezado(Tabla.TxtClave.Text, Documento, ObjFrmReportes.HgiText1.EditValue))

                            If Cl_FuncionesArchivos.ValidarArchivo(My.Application.Info.DirectoryPath & "\DataSetDocumentos.Xml", False) Then
                                ds.ReadXml(My.Application.Info.DirectoryPath & "\DataSetDocumentos.Xml")

                            End If
                            reporte.DataSource = ds
                            XrDesignPanel1.OpenReport(reporte)

                        Case "Anexo"
                            If Not IsArray(ObjFrmReportes.HgiMemoFormato1.EditValue) Then
                                ObjFrmReportes.CrearInformeAnexo()
                            End If
                            Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato1.EditValue, Byte()))
                            reporte.LoadLayout(Pstream)
                            'ds1 = New DataSetCartera()
                            Cl_VariablesGlobales.TipoAnexo(0) = ObjFrmReportes.CboTipoAnexo.EditValue
                            ds1 = Cl_FuncionesFormatos.GetDataSetAnexo(Cl_FuncionesFormatos.GetSqlAnexo(Me, 0, ObjFrmReportes.HgiText1.EditValue, Tabla.TxtClave.Text, Documento))
                            If Cl_FuncionesArchivos.ValidarArchivo(My.Application.Info.DirectoryPath & "\DataSetCartera.Xml", False) Then
                                ds1.ReadXml(My.Application.Info.DirectoryPath & "\DataSetCartera.Xml")
                            End If
                            reporte.DataSource = ds1
                            XrDesignPanel1.OpenReport(reporte)

                        Case "Detalle"
                            If Not IsArray(ObjFrmReportes.HgiMemoFormato2.EditValue) Then
                                ObjFrmReportes.CrearInformeDetalle()
                            End If
                            Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato2.EditValue, Byte()))
                            reporte.LoadLayout(Pstream)
                            'ds2 = New DataSetDetalleDoc
                            ds2 = Cl_FuncionesFormatos.GetDataSetPagos(Cl_FuncionesFormatos.GetSqlPago(Tabla.TxtClave.Text, Documento, ObjFrmReportes.HgiText1.EditValue))
                            If Cl_FuncionesArchivos.ValidarArchivo(My.Application.Info.DirectoryPath & "\DataSetDetalleDoc.Xml", False) Then
                                ds2.ReadXml(My.Application.Info.DirectoryPath & "\DataSetDetalleDoc.Xml")

                            End If
                            reporte.DataSource = ds2
                            XrDesignPanel1.OpenReport(reporte)
                    End Select
                Case 19
                    'Vencimiento de contrato
                    If Not IsArray(ObjFrmReportes.HgiMemoFormato.EditValue) Then
                        ObjFrmReportes.CrearInforme(CType(ObjFrmReportes.CboTipoFormato.EditValue, Byte))
                    End If
                    Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato.EditValue, Byte()))
                    reporte.LoadLayout(Pstream)
                    ds = Cl_FuncionesFormatos.GetDataReporte(Cl_FuncionesFormatos.GetSqlVen_Contratos(Tabla.TxtClave.Text))
                    reporte.DataSource = ds
                    XrDesignPanel1.OpenReport(reporte)
                Case 20
                    'Documentos 
                    Select Case ObjFrmReportes.FormatoActual
                        Case "Encabezado"
                            If Not IsArray(ObjFrmReportes.HgiMemoFormato.EditValue) Then
                                ObjFrmReportes.CrearInforme(CType(ObjFrmReportes.CboTipoFormato.EditValue, Byte))
                            End If
                            Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato.EditValue, Byte()))
                            reporte.LoadLayout(Pstream)
                            ds = Cl_FuncionesFormatos.GetDataSetDocumentos(Cl_FuncionesFormatos.GetSqlDocumentos(Tabla.TxtClave.Text, Documento, ObjFrmReportes.HgiText1.EditValue))

                            If Cl_FuncionesArchivos.ValidarArchivo(My.Application.Info.DirectoryPath & "\DataSetDocumentos.Xml", False) Then
                                ds.ReadXml(My.Application.Info.DirectoryPath & "\DataSetDocumentos.Xml")

                            End If
                            reporte.DataSource = ds
                            XrDesignPanel1.OpenReport(reporte)



                        Case "Detalle"
                            If Not IsArray(ObjFrmReportes.HgiMemoFormato2.EditValue) Then
                                ObjFrmReportes.CrearInformeDetalle()
                            End If
                            Dim Pstream As New MemoryStream(CType(ObjFrmReportes.HgiMemoFormato2.EditValue, Byte()))
                            reporte.LoadLayout(Pstream)

                            ds2 = Cl_FuncionesFormatos.GetDataSetDetalleDocEnsamble(Cl_FuncionesFormatos.GetSqlDetDocEnsamble(Tabla.TxtClave.Text, Documento, "", ObjFrmReportes.ChkAgrupa.EditValue, PFormato))
                            If Cl_FuncionesArchivos.ValidarArchivo(My.Application.Info.DirectoryPath & "\DataSetDetalleDoc.Xml", False) Then
                                ds2.ReadXml(My.Application.Info.DirectoryPath & "\DataSetDetalleDoc.Xml")

                            End If
                            reporte.DataSource = ds2
                            XrDesignPanel1.OpenReport(reporte)
                    End Select
                Case Else
                    ObjFrmReportes.CboTipoFormato.EditValue = ObjFrmReportes.CboTipoFormato.EditValue


            End Select

            XrDesignPanel1.Report.DesignerOptions.ShowDesignerHints = False
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    ''' <summary>
    ''' Guardar formato
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Guardar()
        Dim stream As New MemoryStream()
        XrDesignPanel1.Report.SaveLayout(stream)
        Try
            Select Case ObjFrmReportes.FormatoActual
                Case "Encabezado"
                    ObjFrmReportes.HgiMemoFormato.EditValue = stream.ToArray
                Case "Anexo"
                    ObjFrmReportes.HgiMemoFormato1.EditValue = stream.ToArray
                Case "Detalle"
                    ObjFrmReportes.HgiMemoFormato2.EditValue = stream.ToArray
                Case Else
                    Cl_FuncionesForms.MensajeCritico("Seccion del Formato no Definido")
            End Select
            ObjFrmReportes.HgiNavegar1.Guardar()
            EstadoReporte = False
            BarBtnGuardar.Enabled = False
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
    Private Sub XrDesignPanel1_ReportStateChanged(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UserDesigner.ReportStateEventArgs) Handles XrDesignPanel1.ReportStateChanged
        If XrDesignPanel1.ReportState = DevExpress.XtraReports.UserDesigner.ReportState.Changed Then
            EstadoReporte = True
            XrDesignPanel1.ReportState = DevExpress.XtraReports.UserDesigner.ReportState.None
        End If

        If EstadoReporte Then
            BarBtnGuardar.Enabled = True
        Else
            BarBtnGuardar.Enabled = False
        End If

    End Sub

    Private Sub BarBtnGuardar_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarBtnGuardar.ItemClick
        Guardar()
    End Sub
End Class