Option Explicit On
Imports FworkHgi
Imports System.IO


Public Class FrmIDecreto551
    'Dim Strsql As String
	Public cmd1 As New Cl_EjecutarSQL
    Private CtrlForma As Ctr_IDecreto551
    Dim Pid As Integer
	Public Ruta As String
	'Dim PFormato As String
	Dim PstrDocRef As String
    Dim PIntBase1 As Double
    Dim PIntValor As Double
    Dim PintDebito As Double
    Dim PintCredito As Double
	Dim PBytTipoFormato As Byte
	Dim PBytTermina As Byte
    Dim PrIntDebito1 As Double
    Dim PrIntCredito1 As Double
	Dim PrIntBase1 As Double
    Dim StrMsg As String

    Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        Cl_FuncionesForms.CentrarForma(Me)
        CtrlForma = New Ctr_IDecreto551(Me)


    End Sub




    Private Sub CmdConsulta_Click(sender As Object, e As EventArgs) Handles CmdConsulta.Click
        CtrlForma.cargarInfirmacion()

    End Sub

    Private Sub BtnExportar_Click(sender As Object, e As EventArgs) Handles BtnExportar.Click
        CtrlForma.Exportar()
    End Sub
End Class