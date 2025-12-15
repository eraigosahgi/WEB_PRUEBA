Option Explicit On
Option Strict On
Imports FworkHgi
Imports HGInetFormularios
Public Class FrmInicioPos
    Private Sub FrmInicio_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Try
            ' DevExpress.UserSkins.OfficeSkins.Register()
            DevExpress.UserSkins.BonusSkins.Register()
            'Verificar si hay actualizacion de la version
            If Cl_Versiones.OpcionesdeInicio(True) = True Then
                End
            End If
            Me.Visible = False

            'Asignamos variables al menú
            Cl_VariablesGlobales.NombreAplicacion = Cl_VariablesGlobalesPos.GstrNombreAplicacion
            Cl_VariablesGlobales.IdAplicativo = 4

            'Se crea un objeto de tipo menu


            'Dim objfrmClave As New frmClave
            Cl_VariablesGlobales.objfrmClave.Version = Cl_Funciones.VersionApl(My.Application.Info, 2)
            'objfrmClave.FrmPpal1 = FrmPpalPos
            Cl_VariablesGlobales.FormaPpal = FrmPpalPos
            'Cl_VariablesGlobales.FormaModal = New FrmDocumentosPos("0", 0)



            Cl_VariablesGlobales.objfrmClave.ShowDialog()
            Me.Close()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            End
        End Try
    End Sub
End Class