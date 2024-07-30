Option Explicit On
Imports FworkHgi
Imports System.IO


Public Class FrmIReporteDocumentos
    'Dim Strsql As String
    Public cmd1 As New Cl_EjecutarSQL
    Private CtrlForma As Ctr_IReporteDocumentos
    Public Ruta As String
    'Dim PFormato As String



    Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        Cl_FuncionesForms.CentrarForma(Me)
        CtrlForma = New Ctr_IReporteDocumentos(Me)


    End Sub

    Private Sub BtnExportar_Click(sender As Object, e As EventArgs) Handles BtnExportar.Click
        CtrlForma.Exportar()
    End Sub

    Private Sub CmdConsulta_Click_1(sender As Object, e As EventArgs) Handles CmdConsulta.Click
        Cl_Funciones.IniciarBarrarProgreso("...Generando Informe...", True, False)
        CtrlForma.cargarInformacion()
        Cl_Funciones.PararBarraProgreso()
        Cl_FuncionesForms.MensajeInforma("Informe generado")
    End Sub

End Class