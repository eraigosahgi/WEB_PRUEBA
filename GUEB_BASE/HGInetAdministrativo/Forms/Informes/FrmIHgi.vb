Imports FworkHgi
Imports System.Threading
Public Class FrmIHgi
    Private CtrlForma As Ctrl_IHgi
    Sub New()
        InitializeComponent()
        CtrlForma = New Ctrl_IHgi(Me)
        Informe.CboInforme.Properties.Items.Add("Aplicativos")
        GrupoReporte.frm = Me



    End Sub



    Private Sub Doc_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        Intervalo.FechaI.EditValue = Cl_VariablesGlobales.FechaInicial
        Intervalo.FechaF.EditValue = Cl_VariablesGlobales.FechaFinal
        Informe.frm = Me
        Informe.CboInforme.Focus()

    End Sub




    Private Sub HgiComboRaza_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = Keys.F11 Then

        End If
    End Sub





    Private Sub BtnGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnGenerar.Click
        Cl_FuncionesForms.CursorEspera(Me)
        CtrlForma.GenerarInforme()
        Cl_FuncionesForms.CursorNoEspera(Me)
    End Sub

    Private Sub BtnSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub


    Public Sub LlenarListas(ByVal PGruponivel As GruposReporte)
        Cl_Informes.CargarPlantillas(Informe.CboPlantilla, Informe.CboInforme.Text)
        Informe.CboPlantilla.Text = ""
        Select Case Informe.CboInforme.Text
            Case "Aplicativos"

            Case Else

        End Select
        CtrlForma.CargarComboLista(Informe.CboInforme.Text)

    End Sub
    Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
        Try


            Informe.Titulo.Text = Pinforme
            Select Case Pinforme
				Case "Aplicativos"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Aplicativo"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(1).OrdenC = "Codigo"
					End If


					'Grupo.AGrupoRep(2).Campo = "Edicion"
					'Grupo.AGrupoRep(2).Muestra = True
					'Grupo.AGrupoRep(2).Texto = "*"
					'Grupo.AGrupoRep(2).OrdenC = "Codigo"
                
                Case Else


            End Select
        Catch ex As Exception

        End Try

    End Sub
    Public Sub LlenarCombo(ByVal Pnivel As NivelReporte)

        




        Pnivel.Combo.TxtClave.Text = "*"
        Pnivel.Combo.CboDatos.Visible = True
        Pnivel.Combo.Visible = True
        Pnivel.Combo.Tabla = ""
        Pnivel.Combo.LblNombre.Text = ""
        Pnivel.CboOrdenC.Properties.Items.Clear()
        Pnivel.CboOrdenC.Properties.Items.Add("Codigo")
        Pnivel.CboOrdenC.Properties.Items.Add("Descripcion")
        Select Case Me.Informe.CboInforme.Text
            Case "Aplicativos"
                Select Case Pnivel.CboNivel.Text
                    Case "Tercero"
                        Pnivel.Combo.Tabla = "TblTerceros"
                        Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
                    Case "Aplicativo"
                        Pnivel.Combo.Tabla = "QryAplicativos"
                        Pnivel.Combo.LblNombre.Text = "QryAplicativos.Codigo"
                    Case "Edicion"
                        Pnivel.Combo.Tabla = "QryEdiciones"
                        Pnivel.Combo.LblNombre.Text = "QryEdiciones.Codigo"
                    Case "Estado"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblAplicativos.IntEstado"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Sesion"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblAplicativos.IntEtapa"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Tipo"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblAplicativos.IntTipo"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Licencia"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblAplicativos.StrCod"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Referencia"
                        Pnivel.Combo.Tabla = "TblReferencias"
                        Pnivel.Combo.LblNombre.Text = "TblReferencias.StrIdReferencia"

                    Case ""
                    Case Else
                        Pnivel.CboNivel.Text = Pnivel.CboNivel.Text
                End Select

            Case Else



        End Select
    End Sub

    Private Sub PanelPpal_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles PanelPpal.Paint

    End Sub
End Class