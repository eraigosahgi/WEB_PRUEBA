<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class InformePpal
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
Me.Detail = New DevExpress.XtraReports.UI.DetailBand
Me.PageHeader = New DevExpress.XtraReports.UI.PageHeaderBand
Me.PageFooter = New DevExpress.XtraReports.UI.PageFooterBand

Me.CalculatedField1 = New DevExpress.XtraReports.UI.CalculatedField
Me.CalculatedField2 = New DevExpress.XtraReports.UI.CalculatedField
Me.CalculatedField3 = New DevExpress.XtraReports.UI.CalculatedField
Me.CalculatedField4 = New DevExpress.XtraReports.UI.CalculatedField
Me.CalculatedField5 = New DevExpress.XtraReports.UI.CalculatedField
Me.CalculatedField6 = New DevExpress.XtraReports.UI.CalculatedField
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
'
'Detail
'
Me.Detail.Height = 0
Me.Detail.Name = "Detail"
Me.Detail.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
Me.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
'
'PageHeader
'
Me.PageHeader.Height = 0
Me.PageHeader.Name = "PageHeader"
Me.PageHeader.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
Me.PageHeader.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
'
'PageFooter
'
Me.PageFooter.Height = 0
Me.PageFooter.Name = "PageFooter"
Me.PageFooter.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
Me.PageFooter.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
'InformePpal
'
Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.Detail, Me.PageHeader, Me.PageFooter})
Me.CalculatedFields.AddRange(New DevExpress.XtraReports.UI.CalculatedField() {Me.CalculatedField1, Me.CalculatedField2, Me.CalculatedField3, Me.CalculatedField4, Me.CalculatedField5, Me.CalculatedField6})
Me.DataMember = "Datos"
        Me.Margins = New System.Drawing.Printing.Margins(0, 0, 0, 0)
Me.Name = "InformePpal"
Me.PageHeight = 1100
Me.PageWidth = 850
Me.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic
Me.Version = "9.1"

CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

End Sub
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents PageHeader As DevExpress.XtraReports.UI.PageHeaderBand
    Friend WithEvents PageFooter As DevExpress.XtraReports.UI.PageFooterBand
    Friend WithEvents CalculatedField1 As DevExpress.XtraReports.UI.CalculatedField
    Friend WithEvents CalculatedField2 As DevExpress.XtraReports.UI.CalculatedField
    Friend WithEvents CalculatedField3 As DevExpress.XtraReports.UI.CalculatedField
    Friend WithEvents CalculatedField4 As DevExpress.XtraReports.UI.CalculatedField
    Friend WithEvents CalculatedField5 As DevExpress.XtraReports.UI.CalculatedField
    Friend WithEvents CalculatedField6 As DevExpress.XtraReports.UI.CalculatedField
End Class
