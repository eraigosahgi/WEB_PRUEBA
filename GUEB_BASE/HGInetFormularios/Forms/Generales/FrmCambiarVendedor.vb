Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs

Public Class FrmCambiarVendedor
    Inherits DevExpress.XtraEditors.XtraForm
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim Funciones As New Cl_Funciones(Me)
    Dim Semestre As Byte
    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub FrmMControl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        TblParametro1.titulo = Cl_VariablesGlobales.TerParametro1
        If TblParametro1.titulo = "" Then
            TblParametro1.titulo = "Parametro1"
        End If
        Cl_FuncionesForms.CentrarForma(Me)
    End Sub

    Private Sub CmdGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGenerar.Click


        Try

            If TblVendedor.TxtClave.Text = "" Then
                Cl_FuncionesForms.MensajeCritico("No se ha seleccionado el vendedor")
                Exit Sub
            End If

            If TblVendedorDestino.TxtClave.Text = "" Then
                Cl_FuncionesForms.MensajeCritico("No se ha seleccionado el vendedor de destino")
                Exit Sub
            End If

            Dim strCondicion As String
            Dim strsql As String





            strCondicion = Cl_FuncionesBD.GetCondCombo(TblTipoTercero, "TblTerceros.IntTipoTercero") & vbCrLf
            strCondicion += Cl_FuncionesBD.GetCondCombo(TblCiudad, "TblTerceros.StrCiudad") & vbCrLf
            strCondicion += Cl_FuncionesBD.GetCondCombo(TblSectores, "TblTerceros.StrSector") & vbCrLf
            strCondicion += Cl_FuncionesBD.GetCondCombo(TblParametro1, "TblTerceros.StrParametro1") & vbCrLf
            strCondicion += Cl_FuncionesBD.GetCondCombo(TblBarrio, "TblTerceros.StrBarrio") & vbCrLf



            strsql = "UPDATE TblTerceros" & vbCrLf
            strsql += "Set  StrVendedor = '" & TblVendedorDestino.TxtClave.Text & "'" & vbCrLf
            strsql += "From TblTerceros" & vbCrLf
            strsql += " Where StrVendedor = '" & TblVendedor.TxtClave.Text & "'" & vbCrLf
            strsql += strCondicion

            If MsgBox("Esta Seguro de Actualizar los vendedores del tercero , Esta operación es Irreversible", vbYesNo) = vbYes Then
                If Cl_Funciones.EjecutaInstruccion(strsql, 1) = "OK" Then
                    If ChkSms.Checked Then
                        If MsgBox("Esta Seguro de Actualizar los vendedores de la dependencia?", vbYesNo) = vbYes Then

                            strsql = "Update TblVinculados" & vbCrLf
                            strsql += "SET TblVinculados.StrVendedor = '" & TblVendedorDestino.TxtClave.Text & "'" & vbCrLf
                            strsql += "From TblVinculados" & vbCrLf
                            strsql += "Inner Join TblTerceros  on TblTerceros.strIdTercero= TblVinculados.Strtercero "
                            strsql += "WHERE TblVinculados.StrVendedor ='" & TblVendedor.TxtClave.Text & "'" & vbCrLf
                            strsql += strCondicion

                            If Cl_Funciones.EjecutaInstruccion(strsql, 1) = "OK" Then
                                Cl_FuncionesForms.MensajeInforma("Proceso Generado")
                            End If
                        End If
                    End If


                Else

                    Cl_FuncionesForms.MensajeCritico("Proceso No Generado")
                End If
            End If
        Catch ex As Exception
            Cl_FuncionesForms.MensajeCritico(ex.Message)
        End Try

    End Sub



End Class