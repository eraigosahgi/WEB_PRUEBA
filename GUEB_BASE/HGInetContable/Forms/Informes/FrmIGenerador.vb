Imports FworkHgi
Imports System.Threading
Public Class FrmIGenerador
	Private CtrlForma As Ctrl_IGenerador
	Public Permisos As CL_Permisos = New CL_Permisos()

    Sub New()

        InitializeComponent()
        CtrlForma = New Ctrl_IGenerador(Me)
        HgiGroup1.Size = New System.Drawing.Size(700, 224)
        Cl_Funciones.LlenarCombo(Informe.CboInforme, "TblInformes", "StrDescripcion")
        CboIntervalo.EditValue = 1




    End Sub



    Private Sub Doc_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim StrSql As String
        Dim RepLegal As String
        Dim Contador As String
		Dim RevFiscal As String

		' Valida los permisos del informe seleccionado.
		ValidaPermisos()

        With CboFuente1A
            .Properties.Items.Clear()
            .Properties.Items.Add("Pcga")
            .Properties.Items.Add("Niif")
            If Cl_VariablesGlobales.IdEdicion >= 3 Then
                .Properties.Items.Add("Ppto")
            End If
            If Cl_VariablesGlobales.ModoActual = 1 Then
                .Text = "Niif"
            Else
                .Text = "Pcga"
            End If
        End With

        With CboFuente2A
            .Properties.Items.Clear()
            .Properties.Items.Add("Pcga")
            .Properties.Items.Add("Niif")
            If Cl_VariablesGlobales.IdEdicion >= 3 Then
                .Properties.Items.Add("Ppto")
            End If
            If Cl_VariablesGlobales.ModoActual = 1 Then
                .Text = "Niif"
            Else
                .Text = "Pcga"
            End If
        End With

        Try


            Cl_FuncionesForms.CentrarForma(Me)
            Informe.frm = Me
            StrSql = "Select Intano From TblCalendarioAdm"
            StrSql = StrSql & " Group by IntAno"
            Cl_Funciones.CargarCombo(CboAno1, StrSql)
            Cl_Funciones.CargarCombo(CboAno2, StrSql)
            CboAno1.Text = Cl_VariablesGlobales.AgnoActual
            CboAno2.Text = Cl_VariablesGlobales.AgnoActual
            CboPeriodo1.Text = Cl_VariablesGlobales.PeriodoActual
            CboPeriodo2.Text = Cl_VariablesGlobales.PeriodoActual

            With CboIntervalo
                .Properties.DisplayMember = "Descripcion"
                .Properties.ValueMember = "Codigo"
                .Properties.DataSource = Cl_Funciones.GetDatosFijos("Intervalo")
                .Inicializa1()
                .EditValue = 1
            End With



            ActualizaIntervalo()

            'Intervalo1.FechaI.EditValue = Cl_VariablesGlobales.FechaInicial
            'Intervalo1.FechaF.EditValue = Cl_VariablesGlobales.FechaFinal
            'Intervalo1.OptIntervalo.EditValue = "Periodo"
            RepLegal = Cl_FuncionesBD.GetEmpresaCampoString("StrRepLegal")
            Contador = Cl_FuncionesBD.GetEmpresaCampoString("StrContador")
            RevFiscal = Cl_FuncionesBD.GetEmpresaCampoString("StrRevisorFiscal")
            Informe.CboInforme.Focus()
            With TxtFirma1
                .Text = "_______________________________" & vbCrLf
                'TxtFirma1.Text += Cl_FuncionesBD.GetTerceroCampoString(RepLegal, "StrNombre1 + ' ' + StrNombre2 + ' ' + StrApellido1 + ' ' + StrApellido2") & vbCrLf
                .Text += Cl_FuncionesBD.GetTerceroCampoString(RepLegal, "StrNombre1") & " "
                .Text += Cl_FuncionesBD.GetTerceroCampoString(RepLegal, "StrNombre2") & " "
                .Text += Cl_FuncionesBD.GetTerceroCampoString(RepLegal, "StrApellido1") & " "
                .Text += Cl_FuncionesBD.GetTerceroCampoString(RepLegal, "StrApellido2") & vbCrLf
                .Text += "REPRESENTANTE LEGAL" & vbCrLf
                .Text += "C.C. " & Format(CLng(RepLegal), "#,###") & vbCrLf
            End With

            With TxtFirma2A
                .Text = "_______________________________" & vbCrLf
                'TxtFirma2A.Text += Cl_FuncionesBD.GetTerceroCampoString(Contador, "StrNombre1 + ' ' + StrNombre2 + ' ' + StrApellido1 + ' ' + StrApellido2") & vbCrLf
                .Text += Cl_FuncionesBD.GetTerceroCampoString(Contador, "StrNombre1") & " "
                .Text += Cl_FuncionesBD.GetTerceroCampoString(Contador, "StrNombre2") & " "
                .Text += Cl_FuncionesBD.GetTerceroCampoString(Contador, "StrApellido1") & " "
                .Text += Cl_FuncionesBD.GetTerceroCampoString(Contador, "StrApellido2") & vbCrLf
                .Text += "CONTADOR" & vbCrLf
                .Text += "C.C. " & Format(CLng(Contador), "#,###") & vbCrLf
                .Text += Cl_FuncionesBD.GetTerceroCampoString(Contador, "IntIdentificacion") & vbCrLf
            End With

            With TxtFirma3
                .Text = "_______________________________" & vbCrLf
                .Text += Cl_FuncionesBD.GetTerceroCampoString(RevFiscal, "StrNombre1") & " "
                .Text += Cl_FuncionesBD.GetTerceroCampoString(RevFiscal, "StrNombre2") & " "
                .Text += Cl_FuncionesBD.GetTerceroCampoString(RevFiscal, "StrApellido1") & " "
                .Text += Cl_FuncionesBD.GetTerceroCampoString(RevFiscal, "StrApellido2") & vbCrLf
                .Text += "REVISOR FISCAL" & vbCrLf
                .Text += "C.C. " & Format(CLng(RevFiscal), "#,###") & vbCrLf
                .Text += Cl_FuncionesBD.GetTerceroCampoString(RevFiscal, "IntIdentificacion") & vbCrLf
            End With

            TblIndicador1.TxtClave.Text = "0"

        Catch ex As Exception

        End Try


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

    Public Sub CargarPlantillaDefault(ByVal Pinforme As String)
        Informe.Titulo.Text = Pinforme
        CboNivel.Text = 3
        CboIntervalo.EditValue = 1

        ChkColumna1.Checked = True

    End Sub
    Public Sub LlenarListas()
        Cl_Informes.CargarPlantillas(Informe.CboPlantilla, Informe.CboInforme.Text)

        'Informe.CboPlantilla.Text = ""
        'PGruponivel.CboOrden.Properties.Items.Clear()
        'PGruponivel.CboOrden.Properties.Items.Add("Codigo")
        'PGruponivel.CboOrden.Properties.Items.Add("Descripcion")



    End Sub




    Private Sub ActualizaIntervalo()
        Dim Gbytintervalo As Integer
        CboPeriodo1.Properties.Items.Clear()
        CboPeriodo2.Properties.Items.Clear()
        Select Case CboIntervalo.Text
            Case "Mes"
                Gbytintervalo = 12
            Case "Bimestre"
                Gbytintervalo = 6
            Case "Trimestre"
                Gbytintervalo = 4
            Case "Semestre"
                Gbytintervalo = 2
            Case "Año"
                Gbytintervalo = 1

        End Select
        For j = 1 To Gbytintervalo
            CboPeriodo1.Properties.Items.Add(j)
            CboPeriodo2.Properties.Items.Add(j)
        Next j

    End Sub



    Private Sub ChkFirmas_EditValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkFirmas.EditValueChanged
        GrFirmas1.Visible = ChkFirmas.Checked
        If ChkFirmas.Checked Then
            HgiGroup1.Size = New System.Drawing.Size(700, 224)
            GrFirmas1.Size = New System.Drawing.Size(320, 160)
            ChkRevFiscal.Visible = True
            SpnAncho.Value = 400
        Else
            ChkRevFiscal.Visible = False
            ChkRevFiscal.Checked = False
        End If

    End Sub

    Private Sub RgTipoInforme_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RgTipoInforme.SelectedIndexChanged
        Dim Estado As Boolean

        Select Case RgTipoInforme.EditValue
            Case 1
                Estado = True
            Case 2
                Estado = False
                ChkAV1.Checked = False
                ChkAV2.Checked = False
                ChkAH.Checked = False
                ChkColumna2.Checked = False
                CboPA1.SelectedIndex = 0




        End Select
        ChkColumna1.Enabled = Estado
        ChkColumna2.Enabled = Estado
        CboAno2.Enabled = Estado
        CboPeriodo1.Enabled = Estado
        CboPeriodo2.Enabled = Estado
        CboPA2.Enabled = Estado
        CboFuente2A.Enabled = Estado
        ChkAH.Enabled = Estado
        ChkAV1.Enabled = Estado
        ChkAV2.Enabled = Estado
        ChkVariacion.Enabled = Estado


    End Sub

    Private Sub ChkAH_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkAH.CheckedChanged
        RgAh.Enabled = ChkAH.Checked
    End Sub
    Public Function GrabarPlantilla() As Boolean
        Dim Strsql As String
        Dim Pinforme As String
        Dim Pplantilla As String
        Dim PTitulo As String
        Pinforme = Informe.CboInforme.Text
        Pplantilla = Informe.CboPlantilla.Text
        PTitulo = Informe.Titulo.Text

        Strsql = "Insert into TblPlantillas(Informe,Aplicacion,Usuario,Plantilla)"
        Strsql = Strsql & " Select '" & Pinforme & "'"
        Strsql = Strsql & "," & Cl_VariablesGlobales.IdAplicativo
        Strsql = Strsql & ",'" & Cl_VariablesGlobales.Usuario.Usuario & "'"
        Strsql = Strsql & ",'" & Pplantilla & "'"
        Cl_Funciones.EjecutaInstruccion(Strsql, 0)
        'PGrupoReporte.GetParametros()


        Strsql = "Update TblPlantillas"
        Strsql = Strsql & " Set Titulo  = '" & PTitulo & "'"
        Strsql = Strsql & ",StrCampo1 = '" & CboIntervalo.EditValue & "'"
        Strsql = Strsql & ",StrCampo2 = '" & CboNivel.Text & "'"
        Strsql = Strsql & ",Muestra1 = " & CInt(ChkColumna1.EditValue)
        Strsql = Strsql & ",Muestra2 = " & CInt(ChkColumna2.EditValue)
        Strsql = Strsql & ",Muestra3 = " & CInt(ChkAH.EditValue)
        Strsql = Strsql & ",Muestra4 = " & CInt(ChkVariacion.EditValue)
        Strsql = Strsql & ",Muestra5 = " & CInt(ChkAV1.EditValue)
        Strsql = Strsql & ",Muestra6 = " & CInt(ChkAV2.EditValue)



        Strsql = Strsql & " Where Informe = '" & Pinforme & "'"
        Strsql = Strsql & " And Plantilla ='" & Pplantilla & "'"
        Strsql = Strsql & " And Usuario ='" & Cl_VariablesGlobales.Usuario.Usuario & "'"
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)
    End Function
    Public Sub LlenarPlantilla()
        Dim Pinforme As String
        Dim PPlantilla As String
        Try


            Pinforme = Informe.CboInforme.Text
            PPlantilla = Informe.CboPlantilla.Text


            'PGrupoReporte.CboOrden.Text = Cl_FuncionesBD.GetPlantillaCampoString(Pinforme, PPlantilla, "Orden")
            'PGrupoReporte.ChkAsc.Checked = Cl_FuncionesBD.GetPlantillaCampoBoolean(Pinforme, PPlantilla, "OrAsc")
            Informe.Titulo.Text = Cl_FuncionesBD.GetPlantillaCampoString(Pinforme, PPlantilla, "Titulo")
            Try
                CboIntervalo.EditValue = CInt(Cl_FuncionesBD.GetPlantillaCampoString(Pinforme, PPlantilla, "StrCampo1"))
            Catch ex As Exception

            End Try

            CboNivel.Text = CStr(Cl_FuncionesBD.GetPlantillaCampoString(Pinforme, PPlantilla, "StrCampo2"))
            Try
                ChkColumna1.Checked = CBool(Cl_FuncionesBD.GetPlantillaCampoString(Pinforme, PPlantilla, "Muestra1"))
            Catch ex As Exception
                ChkColumna1.Checked = False
            End Try

            Try
                ChkColumna2.Checked = CBool(Cl_FuncionesBD.GetPlantillaCampoString(Pinforme, PPlantilla, "Muestra2"))
            Catch ex As Exception
                ChkColumna2.Checked = False
            End Try

            Try
                ChkAH.Checked = CBool(Cl_FuncionesBD.GetPlantillaCampoString(Pinforme, PPlantilla, "Muestra3"))
            Catch ex As Exception
                ChkAH.Checked = False
            End Try

            Try
                ChkVariacion.Checked = CBool(Cl_FuncionesBD.GetPlantillaCampoString(Pinforme, PPlantilla, "Muestra4"))
            Catch ex As Exception
                ChkVariacion.Checked = False
            End Try

            Try
                ChkAV1.Checked = CBool(Cl_FuncionesBD.GetPlantillaCampoString(Pinforme, PPlantilla, "Muestra5"))
            Catch ex As Exception
                ChkAV1.Checked = False
            End Try

            Try
                ChkAV2.Checked = CBool(Cl_FuncionesBD.GetPlantillaCampoString(Pinforme, PPlantilla, "Muestra6"))
            Catch ex As Exception
                ChkAV2.Checked = False
            End Try


        Catch ex As Exception

        End Try

    End Sub

    Private Sub CboIntervalo_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboIntervalo.EditValueChanged
        ActualizaIntervalo()
    End Sub

    Private Sub Informe_Load(sender As Object, e As EventArgs) Handles Informe.Load

    End Sub

    Private Sub ChkFirmas_CheckedChanged(sender As Object, e As EventArgs) Handles ChkFirmas.CheckedChanged

    End Sub

    Private Sub ChkRevFiscal_EditValueChanged(sender As Object, e As EventArgs) Handles ChkRevFiscal.EditValueChanged
        If ChkRevFiscal.Checked Then
            HgiGroup1.Size = New System.Drawing.Size(700, 254)
            GrFirmas1.Size = New System.Drawing.Size(320, 210)
            TxtFirma3.Visible = True
            SpnAncho.Value = 265
        Else
            GrFirmas1.Size = New System.Drawing.Size(320, 160)
            HgiGroup1.Size = New System.Drawing.Size(700, 224)
            TxtFirma3.Visible = False
            SpnAncho.Value = 400
        End If

    End Sub

    Private Sub PanelPpal_Paint(sender As Object, e As PaintEventArgs) Handles PanelPpal.Paint

	End Sub
	''' <summary>
	''' Valida los permisos del informe seleccionado.
	''' </summary>
	''' <remarks></remarks>
	Private Sub ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Balance de Prueba"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204121")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("204121")
					HabilitaCampos()
				End If
			Case "Auxiliar"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204122")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("204122")
					HabilitaCampos()
				End If
			Case Else

		End Select

	End Sub
	''' <summary>
	''' Habilita los campos del formulario segun los permisos.
	''' </summary>
	''' <remarks></remarks>
	Private Sub HabilitaCampos()

		If CBool(Permisos.Editar.Tag) = False Then
			HgiGroup1.Enabled = False
            RgAgrupacion.Enabled = False
            TblSucursal.Enabled = False
		Else
			HgiGroup1.Enabled = True
            RgAgrupacion.Enabled = True
            TblSucursal.Enabled = True
		End If
	End Sub

    Private Sub ChkSucursal_CheckedChanged(sender As Object, e As EventArgs) Handles ChkSucursal.CheckedChanged
        TblSucursal.Visible = ChkSucursal.Checked
        TblSucursal.TxtClave.Text = "*"
    End Sub

    Private Sub ChkCcosto_CheckedChanged(sender As Object, e As EventArgs) Handles ChkCcosto.CheckedChanged
        TblCcosto.Visible = ChkCcosto.Checked
        TblCcosto.TxtClave.Text = "*"
    End Sub

    Private Sub ChkSubCcosto_CheckedChanged(sender As Object, e As EventArgs) Handles ChkSubCcosto.CheckedChanged
        TblSubCCosto.Visible = ChkSubCcosto.Checked
        TblSubCCosto.TxtClave.Text = "*"
    End Sub
End Class