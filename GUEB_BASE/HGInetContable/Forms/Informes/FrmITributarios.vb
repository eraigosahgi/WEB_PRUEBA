Imports FworkHgi
Imports System.Threading
Imports DevExpress.XtraBars
Imports DevExpress.Utils.Menu


Public Class FrmITributarios
    Private CtrlForma As Ctrl_ITributarios
	Public FuncionesForms As New Cl_FuncionesForms(Me)
	Public Permisos As CL_Permisos = New CL_Permisos()
    

    Sub New()

        InitializeComponent()
        CtrlForma = New Ctrl_ITributarios(Me)
        Cl_Versiones.PermisosInforme("20414", Informe)
        'Informe.CboInforme.Properties.Items.Add("Bases")
        'Informe.CboInforme.Properties.Items.Add("Certificado de Retención en la Fuente a titulo de Renta")
        'Informe.CboInforme.Properties.Items.Add("Certificado de Retención en la fuenta a titulo de impuesto a las ventas")
        'Informe.CboInforme.Properties.Items.Add("Certificado de Retención de ICA")

        GrupoReporte.frm = Me
        
        



        


    End Sub



    Private Sub Doc_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Cl_FuncionesForms.CentrarForma(Me)
        Informe.frm = Me
        Intervalo.FechaI.EditValue = Cl_VariablesGlobales.FechaInicial
        Intervalo.FechaF.EditValue = Cl_VariablesGlobales.FechaFinal
        Intervalo.OptIntervalo.EditValue = "Periodo"
        Informe.CboInforme.Focus()

    End Sub









    Private Sub BtnSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub


    Public Sub LlenarListas(ByVal PGruponivel As GruposReporte)
        Cl_Informes.CargarPlantillas(Informe.CboPlantilla, Informe.CboInforme.Text)
        Informe.CboPlantilla.Text = ""
        ChkFiltro1.Visible = False

        HgiImprimir.DropDownArrowStyle = DevExpress.XtraEditors.DropDownArrowStyle.Hide
        HgiImprimir.ActAsDropDown = False

		' Valida los permisos del informe seleccionado.
		ValidaPermisos()

        Select Case Informe.CboInforme.Text
            Case "Bases"
                MostrarFiltro1(True, 1)
                'GrupoReporte.VItems1 = 6
                MostrarDatos(False)
                Intervalo.OptIntervalo.SelectedIndex = 0
            Case "Certificado de RF a titulo de Renta"
                MostrarFiltro1(True, 0)
                GrupoReporte.Niveles = 2
                MostrarDatos(True)
                MuestraTextos(1)
                Intervalo.OptIntervalo.SelectedIndex = 1
                Intervalo.FechaI.EditValue = CDate(Cl_VariablesGlobales.AgnoActual & "-01-01")
                Intervalo.FechaF.EditValue = CDate(Cl_VariablesGlobales.AgnoActual & "-12-31")
                HgiImprimir.DropDownArrowStyle = DevExpress.XtraEditors.DropDownArrowStyle.SplitButton
                HgiImprimir.ActAsDropDown = True


            Case "Certificado de RF a titulo de impuesto a las ventas"
                MostrarFiltro1(True, 0)
                GrupoReporte.Niveles = 2
                MostrarDatos(True)
                MuestraTextos(2)
                Intervalo.OptIntervalo.SelectedIndex = 1
                Intervalo.FechaF.EditValue = Cl_VariablesGlobales.FechaFinal
                HgiImprimir.DropDownArrowStyle = DevExpress.XtraEditors.DropDownArrowStyle.SplitButton
                HgiImprimir.ActAsDropDown = True
                If Cl_VariablesGlobales.PeriodoActual = 1 Then
                    Intervalo.FechaI.EditValue = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaInicial")
                Else
                    Intervalo.FechaI.EditValue = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual - 1, "DatFechaInicial")

                End If

            Case "Certificado de Retención de ICA"
                MostrarFiltro1(True, 0)
                GrupoReporte.Niveles = 2
                MostrarDatos(True)
                MuestraTextos(3)
                Intervalo.OptIntervalo.SelectedIndex = 1
                Intervalo.FechaF.EditValue = Cl_VariablesGlobales.FechaFinal
                HgiImprimir.DropDownArrowStyle = DevExpress.XtraEditors.DropDownArrowStyle.SplitButton
                HgiImprimir.ActAsDropDown = True
                If Cl_VariablesGlobales.PeriodoActual = 1 Then
                    Intervalo.FechaI.EditValue = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, "DatFechaInicial")
                Else
                    Intervalo.FechaI.EditValue = Cl_FuncionesBD.GetCalendarioAdmCampoDate(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual - 1, "DatFechaInicial")

                End If




            Case Else
                Cl_FuncionesForms.NoCampo()


        End Select
        CtrlForma.CargarComboLista(Informe.CboInforme.Text)
    End Sub


    Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
        Try


            Informe.Titulo.Text = Pinforme

            Select Case Pinforme
				Case "Bases"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Cuenta"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(2).Campo = "Tercero"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
						Grupo.AGrupoRep(3).Campo = "Documento"
						Grupo.AGrupoRep(3).Muestra = False
						Grupo.AGrupoRep(3).Texto = "*"
					End If

                Case "Certificado de RF a titulo de Renta", "Certificado de RF a titulo de impuesto a las ventas", "Certificado de Retención de ICA"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Tercero"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(1).Sp = True
						Grupo.AGrupoRep(2).Campo = "Cuenta"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
						Grupo.AGrupoRep(2).Sp = True
					End If
                Case Else
                    Cl_FuncionesForms.NoCampo()


            End Select
            Select Case Pinforme
                Case "Bases"


                Case "Certificado de RF a titulo de Renta"
                    MuestraTextos(1)
                Case "Certificado de RF a titulo de impuesto a las ventas"
                    MuestraTextos(2)
                Case "Certificado de Retención de ICA"
                    MuestraTextos(3)


                Case Else
                    Cl_FuncionesForms.NoCampo()


            End Select
            ' MuestraTextos(1)
        Catch ex As Exception

        End Try
    End Sub

    Public Sub LlenarCombo(ByVal Pnivel As NivelReporte)
        Try


            Pnivel.Combo.TxtClave.Text = "*"
            Pnivel.Combo.CboDatos.Visible = True
            Pnivel.Combo.Tabla = ""
            Pnivel.Combo.LblNombre.Text = ""
            Pnivel.CboOrdenC.Properties.Items.Clear()
            Pnivel.CboOrdenC.Properties.Items.Add("Codigo")
            Pnivel.CboOrdenC.Properties.Items.Add("Descripcion")

            Select Case Me.Informe.CboInforme.Text

                Case "Bases"
                    Select Case Pnivel.CboNivel.Text
                        Case "Comprobante"
                            Pnivel.Combo.Tabla = "TblComprobantes"
                            Pnivel.Combo.LblNombre.Text = "TblConDocumentos.strComprobante"
                        Case "Periodo"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = "TblConDocumentos.IntPeriodo"
                        Case "Documento"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = "TblConDocumentos.IntDocumento"
                            Pnivel.Combo.CboDatos.Visible = False
                        Case "Cuenta"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable.strIdCuenta"
                        Case "Detalle"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = "TblConDocumentos.Id"
                            Pnivel.Combo.CboDatos.Visible = False

                        Case "Tercero"
                            Pnivel.Combo.Tabla = "TblTerceros"
                            Pnivel.Combo.LblNombre.Text = "TblTerceros.strIdTercero"
                        Case "Sucursal"
                            Pnivel.Combo.Tabla = "TblSucursales"
                            Pnivel.Combo.LblNombre.Text = "TblSucursales.strIdSucursal"
                        Case "CCosto"
                            Pnivel.Combo.Tabla = "TblCCosto"
                            Pnivel.Combo.LblNombre.Text = "TblCCosto.strIdCCosto"
                        Case "SubCCosto"
                            Pnivel.Combo.Tabla = "TblSubCCosto"
                            Pnivel.Combo.LblNombre.Text = "TblSubCCosto.strIdSubCCosto"
                        Case "Activo"
                            Pnivel.Combo.Tabla = "TblConActivos"
                            Pnivel.Combo.LblNombre.Text = "TblConActivos.strIdActivo"

                        Case "Referencia"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = "TblConDetalleDocumentos.StrReferencia"
                            Pnivel.Combo.CboDatos.Visible = False


                        Case ""
                        Case Else
                            Cl_FuncionesForms.NoCampo()


                    End Select
                Case "Certificado de RF a titulo de Renta", "Certificado de RF a titulo de impuesto a las ventas", "Certificado de Retención de ICA"
                    Select Case Pnivel.CboNivel.Text
                        Case "Cuenta"
                            Pnivel.Combo.Tabla = "TblPlanContable"
                            Pnivel.Combo.LblNombre.Text = "TblPlanContable.strIdCuenta"

                        Case "Tercero"
                            Pnivel.Combo.Tabla = "TblTerceros"
                            Pnivel.Combo.LblNombre.Text = "TblTerceros.strIdTercero"

                        Case ""
                        Case Else
                            Cl_FuncionesForms.NoCampo(Pnivel.CboNivel.Text)


                    End Select

                Case Else
                    Cl_FuncionesForms.NoCampo()
            End Select



        Catch ex As Exception

        End Try

    End Sub
    Private Sub MuestraTextos(ByVal Ptipo As Byte)
        TxtTexto1.Text = "Certificamos que durante el año Gravable de " & Cl_VariablesGlobales.AgnoActual & "  "
        Select Case Ptipo
            Case 2, 3
                TxtTexto1.Text += " Bimestre " & Math.Round(Cl_VariablesGlobales.PeriodoActual / 2) & "  "

        End Select
        TxtTexto1.Text += " Se practicaron las siguientes Retenciones: "

        TxtTexto2.Text = "Retenciones Consignadas oportunamente en la Ciudad de " & Cl_FuncionesBD.GetCiudadCampoString(Cl_FuncionesBD.GetEmpresaCampoString("StrCiudad"), "StrDescripcion") & vbCrLf
        Select Case Ptipo
            Case 1
                TblCuentaI.TxtClave.Text = "2365"
                TblCuentaF.TxtClave.Text = "236599"
                TxtTexto2.Text += "Se expide el presente Certificado en cumplimiento de lo establecido en el Artículo 381 del Estatuto Tributario." & vbCrLf
                TxtTexto2.Text += "Este documento no requiere para su validez firma autógrafa de acuerdo con el artículo 10 del Decreto 836 de 1991, " & vbCrLf
                TxtTexto2.Text += " recopilado en el artículo 1.6.1.12.12 del DUT 1625 de octubre de 2016, que regula el contenido del certificado de retenciones a título de renta " & vbCrLf
            Case 2
                TxtTexto2.Text += "Se expide el presente Certificado en cumplimiento de lo establecido en el Artículo 7 Del Decreto 380 de Febrero 27 de 1996" & vbCrLf
                TxtTexto2.Text += "Este documento no requiere para su validez firma autógrafa de acuerdo con el artículo 7 del Decreto 380 de 1996, " & vbCrLf
                TxtTexto2.Text += "recopilado en el artículo 1.6.1.12.13 del DUT 1625 de octubre de 2016, que regula el contenido del certificado de retenciones a título de IVA " & vbCrLf
                TblCuentaI.TxtClave.Text = "2367"
                TblCuentaF.TxtClave.Text = "236799"

            Case 3
                TblCuentaI.TxtClave.Text = "2368"
                TblCuentaF.TxtClave.Text = "236899"

        End Select

        TxtTexto3.Text = "Firma Autorizada"
        TxtCiudadYFecha.Text = LCase(Cl_FuncionesBD.GetCiudadCampoString(Cl_FuncionesBD.GetEmpresaCampoString("StrCiudad"), "StrDescripcion"))
        TxtCiudadYFecha.Text += ", " & Format(Now.Date, "MMMM d 'de' yyyy")




    End Sub
    Private Sub MostrarDatos(ByVal PMostrar As Boolean)
        TxtTexto1.Visible = PMostrar
        TxtTexto2.Visible = PMostrar
        TxtTexto3.Visible = PMostrar
        TxtCiudadYFecha.Visible = PMostrar
        TblCuentaI.Visible = PMostrar
        TblCuentaF.Visible = PMostrar

        LblFirma.Visible = PMostrar
    End Sub

    Private Sub ChkFiltro1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkFiltro1.CheckedChanged
        Select Case Me.Informe.CboInforme.Text
            Case "Cuadre"
                Intervalo.MuestraHora = ChkFiltro1.Checked
            Case Else

        End Select


    End Sub
    Private Sub MostrarFiltro1(ByVal Pmostrar As Boolean, ByVal PTipo As Byte)
        With ChkFiltro1
            .Visible = False
            Select Case PTipo
                Case 0
                    .Text = "Base2"
                Case 1
                    .Text = "3 Decimales"

            End Select
            .Visible = Pmostrar
        End With

    End Sub



    

    






    Private Sub HgiImprimir_SelOpcion(ByVal IdOpcion As Integer) Handles HgiImprimir.SelOpcion
        Select Case IdOpcion
            Case 1
                CtrlForma.GenerarInformeLote(2, False, False)
            Case 2
                CtrlForma.GenerarInformeLote(3, False, False)
        End Select
    End Sub

    Private Sub HgiImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiImprimir.Click
        CtrlForma.GenerarInforme()
	End Sub
	''' <summary>
	''' Valida los permisos del informe seleccionado.
	''' </summary>
	''' <remarks></remarks>
	Private Sub ValidaPermisos()

		Select Case Informe.CboInforme.Text
			Case "Bases"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204141")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("204141")
					HabilitaCampos()
				End If
			Case "Certificado de RF a titulo de Renta"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204142")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("204142")
					HabilitaCampos()
				End If
			Case "Certificado de RF a titulo de impuesto a las ventas"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204143")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("204143")
					HabilitaCampos()
				End If
			Case "Certificado de Retención de ICA"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204144")
				If CBool(Permisos.Gestion.Tag) = False Then
					Informe.CargarPermisos("204144")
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
			GrupoReporte.Enabled = False
			GroupBox1.Enabled = False
		Else
			GrupoReporte.Enabled = True
			GroupBox1.Enabled = True
		End If
		If CBool(Permisos.Consultar.Tag) = False Then
			Intervalo.Enabled = False
		Else
			Intervalo.Enabled = True
		End If
	End Sub

End Class