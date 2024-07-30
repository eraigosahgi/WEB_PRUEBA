Imports FworkHgi
Imports System.Threading
Public Class FrmIInformes
    Private CtrlForma As Ctrl_IInformes
    Sub New()
        InitializeComponent()
        CtrlForma = New Ctrl_IInformes(Me)
        Informe.CboInforme.Properties.Items.Add("Inventario")
        Informe.CboInforme.Properties.Items.Add("Produccion")
        Informe.CboInforme.Properties.Items.Add("Actividades")
        GrupoReporte.frm = Me



    End Sub



    Private Sub Doc_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        CL_FuncionesGanadero.ActualizaDatosAnimales()
        Informe.frm = Me
        Informe.CboInforme.Focus()

    End Sub




    Private Sub HgiComboRaza_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = Keys.F11 Then

        End If
    End Sub





    Private Sub BtnGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnGenerar.Click
        Cl_FuncionesForms.CursorEspera(Me)
        CL_FuncionesGanadero.ActualizaDatosAnimales()
        CL_FuncionesGanadero.ActualizaActividad(Intervalo.FechaI.Text, Intervalo.FechaF.Text)
        CtrlForma.GenerarInforme()
        Cl_FuncionesForms.CursorNoEspera(Me)
    End Sub

    Private Sub BtnSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub


    Public Sub LlenarListas(ByVal PGruponivel As GruposReporte)
        Cl_Informes.CargarPlantillas(Informe.CboPlantilla, Informe.CboInforme.Text)
        Informe.CboPlantilla.Text = ""
        ChkFiltro1.Visible = False
        ChkFiltro2.Visible = False
        ChkFiltro3.Visible = False

        Select Case Informe.CboInforme.Text
            Case "Inventario"
                'HgiCombo1.titulo = "Tipo"
                'HgiCombo1.Tabla = "TblTiposTercero"
                'GrupoReporte.VItems1 = 6
                MostrarFiltro1(True, 0)
                MostrarFiltro2(True, 0)
                MostrarFiltro3(True, 0)
            Case "Produccion"
            Case "Actividades"
            Case Else



        End Select
        CtrlForma.CargarComboLista(Informe.CboInforme.Text)

    End Sub
    Public Sub LlenarCombo(ByVal Pnivel As NivelReporte)
        Pnivel.Combo.TxtClave.Text = "*"
        Pnivel.Combo.CboDatos.Visible = True
        Pnivel.Combo.Tabla = ""
        Pnivel.Combo.LblNombre.Text = ""
        Pnivel.CboOrdenC.Properties.Items.Clear()
        Pnivel.CboOrdenC.Properties.Items.Add("Codigo")
        Pnivel.CboOrdenC.Properties.Items.Add("Descripcion")
        Select Case Informe.CboInforme.Text
            Case "Actividades"

                Select Case Pnivel.CboNivel.Text
                    Case "Actividad"
                        Pnivel.Combo.Tabla = "QryGanActividades"
                        Pnivel.Combo.LblNombre.Text = "TblAnimales.Sactividad"
                    Case "Raza"
                        Pnivel.Combo.Tabla = "TblRazas"
                        Pnivel.Combo.LblNombre.Text = "TblAnimales.Raza"
                    Case "Tipo"
                        Pnivel.Combo.Tabla = "TblTiposAnimal"
                        Pnivel.Combo.LblNombre.Text = "TblAnimales.TipoAnimal"
                    Case "Lote"
                        Pnivel.Combo.Tabla = "TblLotesG"
                        Pnivel.Combo.LblNombre.Text = "TblLotesG.IdLote"
                    Case "Grupo 1"
                        Pnivel.Combo.Tabla = "TblGrupos1"
                        Pnivel.Combo.LblNombre.Text = "TblAnimales.Grupo1"
                    Case "Grupo 2"
                        Pnivel.Combo.Tabla = "TblGrupos2"
                        Pnivel.Combo.LblNombre.Text = "TblAnimales.Grupo2"
                    Case "Animal"
                        Pnivel.Combo.Tabla = "TblAnimales"
                        Pnivel.Combo.LblNombre.Text = "TblAnimales.IdAnimal"

                        Pnivel.CboOrdenC.Properties.Items.Add("FPP")
                        Pnivel.CboOrdenC.Properties.Items.Add("DUP")
                    Case "Padre"
                        Pnivel.Combo.Tabla = "TblAnimales"
                        Pnivel.Combo.LblNombre.Text = "TblPadres.IdAnimal"
                    Case "Madre"
                        Pnivel.Combo.Tabla = "TblAnimales"
                        Pnivel.Combo.LblNombre.Text = "TblMadres.IdAnimal"
                    Case "Estado"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblAnimales.Estado"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case ""

                    Case Else
                        Cl_FuncionesForms.NoCampo()
                End Select
            Case "Inventario"

                Select Case Pnivel.CboNivel.Text
                    Case "Raza"
                        Pnivel.Combo.Tabla = "TblRazas"
                        Pnivel.Combo.LblNombre.Text = "TblAnimales.Raza"
                    Case "Tipo"
                        Pnivel.Combo.Tabla = "TblTiposAnimal"
                        Pnivel.Combo.LblNombre.Text = "TblAnimales.TipoAnimal"
                    Case "Lote"
                        Pnivel.Combo.Tabla = "TblLotesG"
                        Pnivel.Combo.LblNombre.Text = "TblLotesG.IdLote"
                    Case "Grupo 1"
                        Pnivel.Combo.Tabla = "TblGrupos1"
                        Pnivel.Combo.LblNombre.Text = "TblAnimales.Grupo1"
                    Case "Grupo 2"
                        Pnivel.Combo.Tabla = "TblGrupos2"
                        Pnivel.Combo.LblNombre.Text = "TblAnimales.Grupo2"
                    Case "Animal"
                        Pnivel.Combo.Tabla = "TblAnimales"
                        Pnivel.Combo.LblNombre.Text = "TblAnimales.IdAnimal"
                        Pnivel.CboOrdenC.Properties.Items.Add("FPP")
                        Pnivel.CboOrdenC.Properties.Items.Add("DUP")
                    Case "Padre"
                        Pnivel.Combo.Tabla = "TblAnimales"
                        Pnivel.Combo.LblNombre.Text = "TblPadres.IdAnimal"
                    Case "Madre"
                        Pnivel.Combo.Tabla = "TblAnimales"
                        Pnivel.Combo.LblNombre.Text = "TblMadres.IdAnimal"
                    Case "Estado"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblAnimales.Estado"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Sexo"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblAnimales.Sexo"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case ""

                    Case Else
                        Cl_FuncionesForms.NoCampo()
                End Select
            Case "Produccion"
                Pnivel.CboOrdenC.Properties.Items.Add("Valor")
                Pnivel.CboOrdenC.Properties.Items.Add("Promedio")
                Pnivel.CboOrdenC.Properties.Items.Add("Dias")
                Select Case Pnivel.CboNivel.Text
                    Case "Animal"
                        Pnivel.Combo.Tabla = "TblAnimales"
                        Pnivel.Combo.LblNombre.Text = "TblAnimales.IdAnimal"
                    Case "Lactancia"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblProduccion.Parto"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Estado"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblAnimales.Estado"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Fecha"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "TblProduccion.Fecha"
                        Pnivel.Combo.CboDatos.Visible = False
                    Case "Mes"
                        Pnivel.Combo.Tabla = ""
                        Pnivel.Combo.LblNombre.Text = "Month(TblProduccion.Fecha)"
                        'Pnivel.Combo.CboDatos.Visible = False
                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo()
                End Select
        End Select


    End Sub
    Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
        Informe.Titulo.Text = Pinforme
        Select Case Pinforme
            Case "Actividades"

                Grupo.AGrupoRep(1).Campo = "Animal"
                Grupo.AGrupoRep(1).Muestra = True
                Grupo.AGrupoRep(1).Texto = "*"
            Case "Inventario"
                Grupo.AGrupoRep(1).Campo = "Tipo"
                Grupo.AGrupoRep(1).Muestra = True
                Grupo.AGrupoRep(1).Texto = "*"

                Grupo.AGrupoRep(2).Campo = "Animal"
                Grupo.AGrupoRep(2).Muestra = True
                Grupo.AGrupoRep(2).Texto = "*"

                Grupo.AGrupoRep(3).Campo = "Estado"
                Grupo.AGrupoRep(3).Muestra = False
                Grupo.AGrupoRep(3).Texto = "1"

            Case "Produccion"

                Grupo.AGrupoRep(1).Campo = "Animal"
                Grupo.AGrupoRep(1).Muestra = True
                Grupo.AGrupoRep(1).Texto = "*"

            Case Else


        End Select

    End Sub
    Private Sub MostrarFiltro1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        With ChkFiltro1
            Select Case PTipo
                Case 0
                    .Text = "Nacimientos"
            End Select
            .Visible = Pmostrar
        End With
    End Sub
    Private Sub MostrarFiltro2(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        With ChkFiltro2
            Select Case PTipo
                Case 0
                    .Text = "Bajas"
            End Select
            .Visible = Pmostrar
        End With
    End Sub
    Private Sub MostrarFiltro3(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        With ChkFiltro3
            Select Case PTipo
                Case 0
                    .Text = "Servidas"
            End Select
            .Visible = Pmostrar
        End With
    End Sub
End Class