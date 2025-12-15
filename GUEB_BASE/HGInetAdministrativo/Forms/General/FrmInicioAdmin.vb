Option Explicit On
Option Strict On
Imports FworkHgi
Imports System.Threading
Imports System.Globalization
Public Class FrmInicioAdmin
    Private Sub FrmInicio_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
     Try
            
            'DevExpress.UserSkins.OfficeSkins.Register()
            DevExpress.UserSkins.BonusSkins.Register()
            Me.Visible = False
            If Cl_Versiones.OpcionesdeInicio(True) = True Then
                End
            End If
            

        
        'Asignamos variables al menú
        Cl_VariablesGlobales.NombreAplicacion = Cl_VariablesGlobalesAdministrativo.GstrNombreAplicacion
            Cl_VariablesGlobales.IdAplicativo = 1

        
        'Se crea un objeto de tipo menu ppal
            'Dim objfrmClave As New frmClave
            Cl_VariablesGlobales.objfrmClave.Version = Cl_Funciones.VersionApl(My.Application.Info, 2)
            Cl_VariablesGlobales.FormaPpal = FrmPpalAdmin
            Cl_VariablesGlobales.objfrmClave.ShowDialog()
            Me.Close()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            'End
        End Try
    End Sub
End Class