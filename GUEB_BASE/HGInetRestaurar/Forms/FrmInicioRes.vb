Option Explicit On
Option Strict On
Imports FworkHgi
Imports System.Threading
Imports System.Globalization

Public Class FrmInicioRes
    Private Sub FrmInicio_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try

            'DevExpress.UserSkins.OfficeSkins.Register()
            DevExpress.UserSkins.BonusSkins.Register()



            Me.Visible = False
            Cl_Versiones.OpcionesdeInicio(False)
            Cl_VariablesGlobales.IdEdicion = 3
			Dim frmini As FrmInicio = New FrmInicio
			frmini.ShowDialog()
			'FrmRestauraCion.ShowDialog()
            



            Me.Close()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            'End
        End Try
    End Sub
End Class