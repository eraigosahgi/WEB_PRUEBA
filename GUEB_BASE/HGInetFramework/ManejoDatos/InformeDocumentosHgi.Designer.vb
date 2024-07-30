<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class InformeDocumentosHgi
    Inherits DevExpress.XtraReports.UI.XtraReport

    'XtraReport overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Designer
    'It can be modified using the Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Detalle = New DevExpress.XtraReports.UI.DetailBand()
        Me.EncabezadoPagina = New DevExpress.XtraReports.UI.PageHeaderBand()
        Me.PiePagina = New DevExpress.XtraReports.UI.PageFooterBand()
        Me.EncabezadoInforme = New DevExpress.XtraReports.UI.ReportHeaderBand()
        Me.PieInforme = New DevExpress.XtraReports.UI.ReportFooterBand()
        Me.TopMarginBand1 = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMarginBand1 = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.C1 = New DevExpress.XtraReports.UI.CalculatedField()
        Me.SubreporteDetalleDoc = New DevExpress.XtraReports.UI.XRSubreport()
        Me.SubreporteCartera = New DevExpress.XtraReports.UI.XRSubreport()
        'segun caso 490610 imprime el documento en tamaño carta sin respetar el diseño del formato
        'CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detalle
        '
        Me.Detalle.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.SubreporteDetalleDoc})
        Me.Detalle.HeightF = 42.00001!
        Me.Detalle.Name = "Detalle"
        Me.Detalle.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.Detalle.PageBreak = DevExpress.XtraReports.UI.PageBreak.AfterBand
        Me.Detalle.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'EncabezadoPagina
        '
        Me.EncabezadoPagina.HeightF = 0.0!
        Me.EncabezadoPagina.Name = "EncabezadoPagina"
        Me.EncabezadoPagina.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.EncabezadoPagina.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'PiePagina
        '
        Me.PiePagina.BackColor = System.Drawing.Color.Transparent
        Me.PiePagina.HeightF = 12.0!
        Me.PiePagina.Name = "PiePagina"
        Me.PiePagina.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.PiePagina.StylePriority.UseBackColor = False
        Me.PiePagina.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'EncabezadoInforme
        '
        Me.EncabezadoInforme.HeightF = 0.0!
        Me.EncabezadoInforme.Name = "EncabezadoInforme"
        '
        'PieInforme
        '
        Me.PieInforme.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.SubreporteCartera})
        Me.PieInforme.HeightF = 44.00001!
        Me.PieInforme.Name = "PieInforme"
        '
        'TopMarginBand1
        '
        Me.TopMarginBand1.HeightF = 26.0!
        Me.TopMarginBand1.Name = "TopMarginBand1"
        '
        'BottomMarginBand1
        '
        Me.BottomMarginBand1.HeightF = 48.0!
        Me.BottomMarginBand1.Name = "BottomMarginBand1"
        '
        'C1
        '
        Me.C1.FieldType = DevExpress.XtraReports.UI.FieldType.[String]
        Me.C1.Name = "C1"
        '
        'SubreporteDetalleDoc
        '
        Me.SubreporteDetalleDoc.CanShrink = True
        Me.SubreporteDetalleDoc.LocationFloat = New DevExpress.Utils.PointFloat(7.999992!, 0.0!)
        Me.SubreporteDetalleDoc.Name = "SubreporteDetalleDoc"
        Me.SubreporteDetalleDoc.ReportSource = New FworkHgi.SubInformeDetalleDoc()
        Me.SubreporteDetalleDoc.SizeF = New System.Drawing.SizeF(631.9999!, 42.00001!)
        '
        'SubreporteCartera
        '
        Me.SubreporteCartera.LocationFloat = New DevExpress.Utils.PointFloat(10.00001!, 0.0!)
        Me.SubreporteCartera.Name = "SubreporteCartera"
        Me.SubreporteCartera.ReportSource = New FworkHgi.SubInformeCartera()
        Me.SubreporteCartera.SizeF = New System.Drawing.SizeF(629.9999!, 44.00001!)
        '
        'InformeDocumentosHgi
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.Detalle, Me.EncabezadoPagina, Me.PiePagina, Me.EncabezadoInforme, Me.PieInforme, Me.TopMarginBand1, Me.BottomMarginBand1})
        Me.CalculatedFields.AddRange(New DevExpress.XtraReports.UI.CalculatedField() {Me.C1})
        Me.ExportOptions.Image.Format = System.Drawing.Imaging.ImageFormat.Jpeg
        Me.ExportOptions.Pdf.DocumentOptions.Application = "HgiNet"
        Me.ExportOptions.Pdf.DocumentOptions.Author = "HgiNet"
        Me.ExportOptions.Pdf.DocumentOptions.Title = "Documentos"
        Me.ExportOptions.Xls.SheetName = "Hoja1"
        Me.Margins = New System.Drawing.Printing.Margins(50, 50, 26, 48)
        Me.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic
        Me.Version = "15.1"
        'segun caso 490610 imprime el documento en tamaño carta sin respetar el diseño del formato
        'CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Public WithEvents Detalle As DevExpress.XtraReports.UI.DetailBand
    Public WithEvents EncabezadoPagina As DevExpress.XtraReports.UI.PageHeaderBand
    Public WithEvents PiePagina As DevExpress.XtraReports.UI.PageFooterBand
    Public WithEvents SubreporteCartera As DevExpress.XtraReports.UI.XRSubreport
    Public WithEvents SubreporteDetalleDoc As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents PieInforme As DevExpress.XtraReports.UI.ReportFooterBand
    Public WithEvents EncabezadoInforme As DevExpress.XtraReports.UI.ReportHeaderBand

    Friend WithEvents TopMarginBand1 As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMarginBand1 As DevExpress.XtraReports.UI.BottomMarginBand
    Public WithEvents C1 As DevExpress.XtraReports.UI.CalculatedField
End Class
