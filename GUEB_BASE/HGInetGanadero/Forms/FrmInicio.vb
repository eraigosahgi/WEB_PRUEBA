Imports FworkHgi
Public Class FrmInicio
    Private Sub FrmInicio_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'Me.Visible = False
        'Cl_Versiones.OpcionesdeInicio(True)
        'Dim objfrmClave As New frmClave
        'objfrmClave.Aplicacion = Cl_VariablesGlobalesGanadero.GstrNombreAplicacion
        'objfrmClave.Version = Cl_Funciones.VersionApl(My.Application.Info, 2)
        'objfrmClave.FrmPpal = FrmPpalGan
        'Cl_VariablesGlobales.IdAplicativo = 6
        'Cl_VariablesGlobales.FormatoValor = "n"
        'objfrmClave.ShowDialog()
        'Me.Close()




        'DevExpress.UserSkins.OfficeSkins.Register()
        DevExpress.UserSkins.BonusSkins.Register()


        Try

            Me.Visible = False
            Cl_Versiones.OpcionesdeInicio(False)

            'Asignamos variables al menú
            Cl_VariablesGlobales.NombreAplicacion = Cl_VariablesGlobalesGanadero.GstrNombreAplicacion
            Cl_VariablesGlobales.IdAplicativo = 6

            'Se crea un objeto de tipo menu ppal
            'Dim objfrmClave As New frmClave
            Cl_VariablesGlobales.objfrmClave.Version = Cl_Funciones.VersionApl(My.Application.Info, 2)
            'objfrmClave.FrmPpal1 = FrmPpalGan
            Cl_VariablesGlobales.FormaPpal = FrmPpalGan
            Cl_VariablesGlobales.FormatoValorD = "n"
            Cl_VariablesGlobales.FormatoValorT = "n"


            Cl_VariablesGlobales.objfrmClave.ShowDialog()
            Me.Close()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
            'End
        End Try
    End Sub
End Class