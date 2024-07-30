Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class FrmUnirEmpresas
    Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
    ''' <summary>
    ''' Comando con dataset
    ''' </summary>
    ''' <remarks></remarks>
    Public CMD As Cl_EjecutarSQL

    ''' <summary>
    ''' Sql de la Maestra
    ''' </summary>
    ''' <remarks></remarks>
    Dim SQL As String

    ''' <summary>
    ''' Binding Source
    ''' </summary>
    ''' <remarks></remarks>
    Public LECTOR As BindingSource


    ''' <summary>
    ''' Variable para validar Si se puede hacer el envio de la informacion
    ''' </summary>
    ''' <remarks></remarks>
    Public BolPermiteEnvio As Boolean = False


    Private CtrlForma As Ctrl_UnirEmpresas

#End Region

#Region "Eventos Básicos que se deben implementar"

    ''' <summary>
    ''' Enlaza los datos a los diferentes Campos
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        CtrlForma = New Ctrl_UnirEmpresas(Me)
        Cl_FuncionesForms.CentrarForma(Me)
    End Sub


#End Region

#Region "Eventos Propios de la forma"


    Private Sub BtnCargarBD_Click(sender As Object, e As EventArgs) Handles BtnCargarBD.Click
        CtrlForma.BuscarBasesDatos()
    End Sub

    Private Sub CboBD_TeclaEnter(Sender As Object) Handles CboBD.TeclaEnter

        ValidacionBasededatos()
    End Sub
    ''' <summary>
    ''' realiza la validacion de la base de datos antes de hacer el envio que no sea  la misma y que tenga la misma periodicidad
    ''' </summary>
    Private Sub ValidacionBasededatos()
        Try
            If Cl_VariablesGlobales.BaseDatosSql = CboBD.Text Then
                Cl_FuncionesForms.MensajeInforma("La base de datos de destino es la misma, no se puede realizar el envio de la informacion")
                Exit Sub
            Else
                CtrlForma.CargarEmpresas()
                CtrlForma.CargarEmpresasDestino()

                BolPermiteEnvio = True

            End If
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub

    Private Sub CmdEnviar_Click(sender As Object, e As EventArgs) Handles CmdEnviar.Click

        Try
            If BolPermiteEnvio = False Then
                Cl_FuncionesForms.MensajeAdvertencia("No se realizo el envio de la informacion")
                Exit Sub
            End If
            If CtrlForma.cmd.ds.Tables("TB1").Rows.Count > 0 Then
                Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Generando Envio de informacion ... "
                Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)
                Dim DtDocSeleccionados As DataTable = New DataTable

                DtDocSeleccionados = CtrlForma.cmd.ds.Tables("TB1").Select("Enviar = True").CopyToDataTable
                If CtrlForma.EnviarInformacionEmpresa(DtDocSeleccionados) Then
                    Cl_Funciones.PararBarraProgreso()
                    Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
                Else
                    Cl_Funciones.PararBarraProgreso()
                    Cl_FuncionesForms.MensajeAdvertencia("No se realizo el envio de la informacion")
                End If


            End If

            CtrlForma.CargarEmpresas()
            CtrlForma.CargarEmpresasDestino()

        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Sub

    Private Sub BtnEliminar_Click(sender As Object, e As EventArgs) Handles BtnEliminar.Click
        Try
            If CtrlForma.cmdDestino.ds.Tables("TB1").Rows.Count > 0 Then
                Cl_VariablesGlobales.BarraProgresoMensaje1 = "... Generando eliminacion de informacion ... "
                Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)
                Dim DtDocSeleccionados As DataTable = New DataTable

                DtDocSeleccionados = CtrlForma.cmdDestino.ds.Tables("TB1").Select("Eliminar = True").CopyToDataTable
                If CtrlForma.ELiminarInformacionEmpresa(DtDocSeleccionados) Then
                    Cl_Funciones.PararBarraProgreso()
                    CtrlForma.CargarEmpresas()
                    CtrlForma.CargarEmpresasDestino()
                    Cl_FuncionesForms.MensajeSatisfactorio("Proceso Finalizado")
                Else
                    Cl_Funciones.PararBarraProgreso()
                    Cl_FuncionesForms.MensajeAdvertencia("No se realizo la eliminacion")
                End If


            End If

        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try
    End Sub
#End Region


End Class