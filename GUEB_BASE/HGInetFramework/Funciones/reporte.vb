Imports System.Drawing
Imports DevExpress.XtraReports.UI

    Public Class MyReport
        Inherits XtraReport

    Private Detalle As DetailBand
    Private Encabezado As PageHeaderBand
    Private PiePagina As PageFooterBand
    Private Texto As XRLabel

        Public Sub New()
        Me.Detalle = New DetailBand()
        Me.Encabezado = New PageHeaderBand()
        Me.PiePagina = New PageFooterBand()
        Me.Encabezado.Height = 30
        Me.PiePagina.Height = 30


        Me.Bands.AddRange(New Band() {Me.Detalle, Me.Encabezado, Me.PiePagina})

        Me.Texto = New XRLabel()
        Me.Texto.Text = "50000"
        Me.Texto.Name = "Caso"
        Texto.Scripts.OnPrintOnPage = "CasoImp"
        Me.Texto.Font = New Font("Tahoma", 15, FontStyle.Bold)

        Me.Encabezado.Controls.Add(Me.Texto)
        End Sub
    End Class


