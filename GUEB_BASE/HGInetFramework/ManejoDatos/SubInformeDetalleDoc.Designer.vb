<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class SubInformeDetalleDoc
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

Me.Detalle = New DevExpress.XtraReports.UI.DetailBand
Me.TopMarginBand1 = New DevExpress.XtraReports.UI.TopMarginBand
Me.BottomMarginBand1 = New DevExpress.XtraReports.UI.BottomMarginBand
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
'
        '
'Detalle
'
Me.Detalle.HeightF = 22.0!
Me.Detalle.Name = "Detalle"
Me.Detalle.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
Me.Detalle.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
'
'TopMarginBand1
'
Me.TopMarginBand1.HeightF = 12.0!
Me.TopMarginBand1.Name = "TopMarginBand1"
'
'BottomMarginBand1
'
Me.BottomMarginBand1.HeightF = 9.0!
Me.BottomMarginBand1.Name = "BottomMarginBand1"
'
'SubInformeDetalleDoc
'
Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.Detalle, Me.TopMarginBand1, Me.BottomMarginBand1})
Me.Margins = New System.Drawing.Printing.Margins(100, 100, 12, 9)
Me.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic
Me.Version = "10.1"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Public WithEvents Detalle As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMarginBand1 As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMarginBand1 As DevExpress.XtraReports.UI.BottomMarginBand
End Class
