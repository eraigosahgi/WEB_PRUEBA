Imports FworkHgi
Imports System.Threading
Public Class FrmIMaestros
	Private CtrlForma As Ctrl_IMaestros
	Dim j As Integer
	Dim OpcionPrin As String
	Dim Opcion As String
	Public CmdPerImprimir As HgiBoton
	Public ControlesActivar(0) As Cl_Versiones.ControlesHgi
	Public Permisos As CL_Permisos = New CL_Permisos()

	Sub New()
		InitializeComponent()
		Try


			CtrlForma = New Ctrl_IMaestros(Me)
			Select Case Cl_VariablesGlobales.IdAplicativo
				Case 1
					OpcionPrin = "10401"
				Case 2
					OpcionPrin = "20411"
				Case 3
					OpcionPrin = "30411"
				Case 4
					OpcionPrin = "40401"
				Case Else
					OpcionPrin = "10401"
			End Select

			Cl_Versiones.PermisosInforme(OpcionPrin, Informe)
			GrupoReporte.frm = Me
		Catch ex As Exception

		End Try

	End Sub



	Private Sub Doc_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		Cl_FuncionesForms.CentrarForma(Me)
		TxtFuenteNom.Text = Cl_FuncionesBD.GetEmpresaCampoString("StrFuenteNombre")
		TxtFuenteTam.Text = Cl_FuncionesBD.GetEmpresaCampoDouble("StrFuenteTamano")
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
		Dim Muestra As Boolean
		Try
			Opcion = Cl_FuncionesBD.GetOpcionInforme(OpcionPrin, Informe.CboInforme.Text)
			CmdPerImprimir = New HgiBoton

			ControlesActivar(0).pcontrol = CmdPerImprimir
			ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Imprimir

			Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, Opcion)

			Cl_Informes.CargarPlantillas(Informe.CboPlantilla, Informe.CboInforme.Text)
			Informe.CboPlantilla.Text = ""

			Intervalo.Visible = True

			'Valida los permisos del informe seleccionado.
			ValidaPermisos()

			Select Case Informe.CboInforme.Text
                Case "Conceptos", "Empleados", "Dependencias", "Inmuebles", "Plan Contable", "Productos", "Referencias", "Terceros", "Precio Unidades", "Terceros Sin Movimiento"

                    Muestra = True

					FijarColumna(CboColumna1, Informe.CboInforme.Text)
					FijarColumna(CboColumna2, Informe.CboInforme.Text)
					FijarColumna(CboColumna3, Informe.CboInforme.Text)
                    FijarColumna(CboColumna4, Informe.CboInforme.Text)
                    FijarColumna(CboColumna5, Informe.CboInforme.Text)
                    FijarColumna(CboColumna6, Informe.CboInforme.Text)
                    FijarColumna(CboColumna7, Informe.CboInforme.Text)
                    FijarColumna(CboColumna8, Informe.CboInforme.Text)
                Case "Contacto Tercero", "Dotación"

                    Intervalo.Visible = False
					Muestra = True

					FijarColumna(CboColumna1, Informe.CboInforme.Text)
					FijarColumna(CboColumna2, Informe.CboInforme.Text)
					FijarColumna(CboColumna3, Informe.CboInforme.Text)
					FijarColumna(CboColumna4, Informe.CboInforme.Text)
					FijarColumna(CboColumna5, Informe.CboInforme.Text)
					FijarColumna(CboColumna6, Informe.CboInforme.Text)
					FijarColumna(CboColumna7, Informe.CboInforme.Text)
					FijarColumna(CboColumna8, Informe.CboInforme.Text)
				Case "Activos Fijos"
					Muestra = True
					Intervalo.Visible = False
					FijarColumna(CboColumna1, Informe.CboInforme.Text)
					FijarColumna(CboColumna2, Informe.CboInforme.Text)
					FijarColumna(CboColumna3, Informe.CboInforme.Text)
					FijarColumna(CboColumna4, Informe.CboInforme.Text)
					FijarColumna(CboColumna5, Informe.CboInforme.Text)
					FijarColumna(CboColumna6, Informe.CboInforme.Text)
					FijarColumna(CboColumna7, Informe.CboInforme.Text)
					FijarColumna(CboColumna8, Informe.CboInforme.Text)
                Case "Precios Tercero"
                    Muestra = False

                Case Else
					Cl_FuncionesForms.NoCampo()

			End Select
			LblColumna1.Visible = Muestra
			LblColumna2.Visible = Muestra
			LblColumna3.Visible = Muestra
			LblColumna4.Visible = Muestra
			LblColumna5.Visible = Muestra
			LblColumna6.Visible = Muestra
			LblColumna7.Visible = Muestra
			LblColumna8.Visible = Muestra
			CboColumna1.Visible = Muestra
			CboColumna2.Visible = Muestra
			CboColumna3.Visible = Muestra
			CboColumna4.Visible = Muestra
			CboColumna5.Visible = Muestra
			CboColumna6.Visible = Muestra
			CboColumna7.Visible = Muestra
			CboColumna8.Visible = Muestra
			SpnAncho1.Visible = Muestra
			SpnAncho2.Visible = Muestra
			SpnAncho3.Visible = Muestra
			SpnAncho4.Visible = Muestra
			SpnAncho5.Visible = Muestra
			SpnAncho6.Visible = Muestra
			SpnAncho7.Visible = Muestra
            SpnAncho8.Visible = Muestra

            If Informe.CboInforme.Text = "Terceros Sin Movimiento" Then
                ChkPV.Visible = True
                CboColumna8.Visible = False
                SpnAncho8.Visible = False
                LblColumna8.Visible = False
            Else
                ChkPV.Visible = False
                CboColumna8.Visible = True
                SpnAncho8.Visible = True
                LblColumna8.Visible = True
            End If

            Select Case Informe.CboInforme.Text
                Case "Dotación"
                    LblColumna4.Visible = False
                    LblColumna5.Visible = False
                    LblColumna6.Visible = False
                    LblColumna7.Visible = False
                    LblColumna8.Visible = False
                    CboColumna4.Visible = False
                    CboColumna5.Visible = False
                    CboColumna6.Visible = False
                    CboColumna7.Visible = False
                    CboColumna8.Visible = False
                    SpnAncho4.Visible = False
                    SpnAncho5.Visible = False
                    SpnAncho6.Visible = False
                    SpnAncho7.Visible = False
                    SpnAncho8.Visible = False

            End Select

            CtrlForma.CargarComboLista(Informe.CboInforme.Text)

		Catch ex As Exception

		End Try



	End Sub
	Private Sub FijarColumna(ByRef CboColumna As HgiCombo, ByVal Ptabla As String)
		CboColumna.Properties.Items.Clear()
		CboColumna.Properties.Items.Add("")
		Dim Texto As String
		Select Case Ptabla
			Case "Activos Fijos"
				CboColumna.Properties.Items.Add("CCosto")
				CboColumna.Properties.Items.Add("Codigo")
				CboColumna.Properties.Items.Add("Descripcion")
				CboColumna.Properties.Items.Add("FechaAdqui")
				CboColumna.Properties.Items.Add("Grupo")
				CboColumna.Properties.Items.Add("Responsable")
				CboColumna.Properties.Items.Add("SubCCosto")
                CboColumna.Properties.Items.Add("Sucursal")
                CboColumna.Properties.Items.Add("Serial")
                CboColumna.Properties.Items.Add("Tercero")
				CboColumna.Properties.Items.Add("Ubicacion")
                Texto = Cl_VariablesGlobales.DesActParametro1
				If Len(Texto) > 0 Then
					CboColumna.Properties.Items.Add(Texto)
				End If

			Case "Conceptos"
				CboColumna.Properties.Items.Add("Codigo")
				CboColumna.Properties.Items.Add("Descripcion")
				CboColumna.Properties.Items.Add("FormaLiquida")
				CboColumna.Properties.Items.Add("TipoConcepto")

            Case "Dotación"
                CboColumna.Properties.Items.Add("Codigo")
                CboColumna.Properties.Items.Add("Descripcion")
                CboColumna.Properties.Items.Add("Talla")

            Case "Empleados"
				CboColumna.Properties.Items.Add("Cargo")
				CboColumna.Properties.Items.Add("CargoD")
				CboColumna.Properties.Items.Add("Sucursal")
				CboColumna.Properties.Items.Add("SucursalD")
				CboColumna.Properties.Items.Add("CCosto")
				CboColumna.Properties.Items.Add("CCostoD")
				CboColumna.Properties.Items.Add("SubCCosto")
                CboColumna.Properties.Items.Add("SubCCostoD")
                CboColumna.Properties.Items.Add("Escolaridad")
                CboColumna.Properties.Items.Add("EscolaridadD")


                CboColumna.Properties.Items.Add("Celular")
				CboColumna.Properties.Items.Add("Cuenta")
				CboColumna.Properties.Items.Add("M.Retiro")
				CboColumna.Properties.Items.Add("Fecha Nac")
				CboColumna.Properties.Items.Add("Fecha Ing")
				CboColumna.Properties.Items.Add("Fecha Ret")
				CboColumna.Properties.Items.Add("F.Salud")
				CboColumna.Properties.Items.Add("F.SaludD")

				CboColumna.Properties.Items.Add("F.Pension")
				CboColumna.Properties.Items.Add("F.PensionD")
				CboColumna.Properties.Items.Add("F.Cesantias")
				CboColumna.Properties.Items.Add("F.CesantiasD")
				CboColumna.Properties.Items.Add("Identificacion")
				CboColumna.Properties.Items.Add("IdentificacionAlt")


				CboColumna.Properties.Items.Add("Direccion")
				CboColumna.Properties.Items.Add("Mail")
				CboColumna.Properties.Items.Add("Nombre")
				CboColumna.Properties.Items.Add("Sal Basico")
				CboColumna.Properties.Items.Add("Sal Promedio")
				CboColumna.Properties.Items.Add("TarifaArp")
				CboColumna.Properties.Items.Add("TarifaArpD")
				CboColumna.Properties.Items.Add("Telefono")
				CboColumna.Properties.Items.Add("Tipo Cta")
				CboColumna.Properties.Items.Add("Tipo Contrato")
				CboColumna.Properties.Items.Add("Tipo ContratoD")
				CboColumna.Properties.Items.Add("CCF")
				CboColumna.Properties.Items.Add("CCFD")
				CboColumna.Properties.Items.Add("CiudadLab")
                CboColumna.Properties.Items.Add("CiudadLabD")
                CboColumna.Properties.Items.Add("Banco")
                CboColumna.Properties.Items.Add("BancoDes")

            Case "Dependencias"
				CboColumna.Properties.Items.Add("Codigo")
				CboColumna.Properties.Items.Add("Nombre")
				CboColumna.Properties.Items.Add("Direccion")
				CboColumna.Properties.Items.Add("Telefono")

			Case "Inmuebles"
				CboColumna.Properties.Items.Add("Local")
				CboColumna.Properties.Items.Add("Codigo")
				CboColumna.Properties.Items.Add("Nombre")
				CboColumna.Properties.Items.Add("Direccion")
				CboColumna.Properties.Items.Add("Ciudad")
				CboColumna.Properties.Items.Add("Telefono")
				CboColumna.Properties.Items.Add("Mail")
				CboColumna.Properties.Items.Add("Nombre Com")

			Case "Plan Contable"
				CboColumna.Properties.Items.Add("Codigo")
				CboColumna.Properties.Items.Add("Descripcion")
				CboColumna.Properties.Items.Add("Tercero")
				CboColumna.Properties.Items.Add("Referencia")
				CboColumna.Properties.Items.Add("Sucursal")
				CboColumna.Properties.Items.Add("CCosto")
				CboColumna.Properties.Items.Add("SubCCosto")
			Case "Precios Tercero"
				' CboColumna.Visible = False

			Case "Productos"
				CboColumna.Properties.Items.Add("Codigo")
				CboColumna.Properties.Items.Add("Descripcion")
				CboColumna.Properties.Items.Add("Unidad")
				CboColumna.Properties.Items.Add("EAN")
				CboColumna.Properties.Items.Add("Precio1")
				CboColumna.Properties.Items.Add("Precio2")
				CboColumna.Properties.Items.Add("Precio3")
				CboColumna.Properties.Items.Add("Precio4")
				CboColumna.Properties.Items.Add("Precio5")
				CboColumna.Properties.Items.Add("Precio6")
				CboColumna.Properties.Items.Add("Precio7")
				CboColumna.Properties.Items.Add("Precio8")
				CboColumna.Properties.Items.Add("Iva1")
				CboColumna.Properties.Items.Add("Iva2")
				CboColumna.Properties.Items.Add("Iva3")
				CboColumna.Properties.Items.Add("Iva4")
				CboColumna.Properties.Items.Add("Iva5")
				CboColumna.Properties.Items.Add("Iva6")
				CboColumna.Properties.Items.Add("Iva7")
				CboColumna.Properties.Items.Add("Iva8")
				CboColumna.Properties.Items.Add("PrecioI1")
				CboColumna.Properties.Items.Add("PrecioI2")
				CboColumna.Properties.Items.Add("PrecioI3")
				CboColumna.Properties.Items.Add("PrecioI4")
				CboColumna.Properties.Items.Add("PrecioI5")
				CboColumna.Properties.Items.Add("PrecioI6")
				CboColumna.Properties.Items.Add("PrecioI7")
                CboColumna.Properties.Items.Add("PrecioI8")
                CboColumna.Properties.Items.Add("PreCompra")
                CboColumna.Properties.Items.Add("Costo")
				CboColumna.Properties.Items.Add("Conteo1")
				CboColumna.Properties.Items.Add("Conteo2")
				CboColumna.Properties.Items.Add("CodAlterno")
				CboColumna.Properties.Items.Add("Ubicacion")
                CboColumna.Properties.Items.Add(Cl_VariablesGlobales.ProdDato1)
                CboColumna.Properties.Items.Add(Cl_FuncionesBD.GetEmpresaCampoString("StrParam2Producto"))
				CboColumna.Properties.Items.Add(Cl_FuncionesBD.GetEmpresaCampoString("StrParam3Producto"))
				'Texto = Cl_VariablesGlobales.ProdParametro1
				'If Len(Texto) > 0 Then
				'    CboColumna.Properties.Items.Add(Texto)
				'End If


			Case "Referencias"
				CboColumna.Properties.Items.Add("Codigo")
				CboColumna.Properties.Items.Add("Descripcion")
				CboColumna.Properties.Items.Add("Fecha")
				CboColumna.Properties.Items.Add("Fecha1")
				CboColumna.Properties.Items.Add("Fecha2")
				CboColumna.Properties.Items.Add("Fecha3")
				CboColumna.Properties.Items.Add("Fecha4")
            Case "Terceros"
                CboColumna.Properties.Items.Add("Codigo")
				CboColumna.Properties.Items.Add("Nombre")
				CboColumna.Properties.Items.Add("Direccion")
				CboColumna.Properties.Items.Add("Ciudad")
				CboColumna.Properties.Items.Add("Telefono")
				CboColumna.Properties.Items.Add("Fax")
				CboColumna.Properties.Items.Add("Mail")
				CboColumna.Properties.Items.Add("Fecha Ing")
				CboColumna.Properties.Items.Add("Fecha UN")
				CboColumna.Properties.Items.Add("Contacto Com")
				CboColumna.Properties.Items.Add("Cupo")
				CboColumna.Properties.Items.Add("Nombre Com")
				CboColumna.Properties.Items.Add("Plazo")
				CboColumna.Properties.Items.Add("Descuento")
				CboColumna.Properties.Items.Add("Observacion")
                CboColumna.Properties.Items.Add("Puntos")
                Texto = Cl_VariablesGlobales.TerDato1
				If Len(Texto) > 0 Then
					CboColumna.Properties.Items.Add(Texto)
				End If

				Texto = Cl_VariablesGlobales.TerDato2
				If Len(Texto) > 0 Then
					CboColumna.Properties.Items.Add(Texto)
				End If

				Texto = Cl_VariablesGlobales.TerDatoN1
				If Len(Texto) > 0 Then
					CboColumna.Properties.Items.Add(Texto)
				End If

				Texto = Cl_VariablesGlobales.TerDatoN2
				If Len(Texto) > 0 Then
					CboColumna.Properties.Items.Add(Texto)
				End If

                'Texto = Cl_VariablesGlobales.TerParametro1
                'If Len(Texto) > 0 Then
                '    CboColumna.Properties.Items.Add(Texto)
                'End If
                'Texto = Cl_VariablesGlobales.TerParametro2
                'If Len(Texto) > 0 Then
                '    CboColumna.Properties.Items.Add(Texto)
                'End If
            Case "Terceros Sin Movimiento"
                CboColumna.Properties.Items.Add("Codigo")
                CboColumna.Properties.Items.Add("Nombre")
                CboColumna.Properties.Items.Add("Direccion")
                CboColumna.Properties.Items.Add("Ciudad")
                CboColumna.Properties.Items.Add("Telefono")
                CboColumna.Properties.Items.Add("Fax")
                CboColumna.Properties.Items.Add("Mail")
                CboColumna.Properties.Items.Add("Fecha Ing")
                CboColumna.Properties.Items.Add("Fecha UN")
                CboColumna.Properties.Items.Add("Contacto Com")
                CboColumna.Properties.Items.Add("Cupo")
                CboColumna.Properties.Items.Add("Nombre Com")
                CboColumna.Properties.Items.Add("Plazo")
                CboColumna.Properties.Items.Add("Descuento")
                CboColumna.Properties.Items.Add("Observacion")
                CboColumna.Properties.Items.Add("Puntos")
            Case "Contacto Tercero"
				CboColumna.Properties.Items.Add("Contacto")
				CboColumna.Properties.Items.Add("Apellidos")
				CboColumna.Properties.Items.Add("Nombres")
				CboColumna.Properties.Items.Add("Fecha Nac")
				CboColumna.Properties.Items.Add("Profesion")
				CboColumna.Properties.Items.Add("Telefono")
				CboColumna.Properties.Items.Add("Celular")
				CboColumna.Properties.Items.Add("Mail")
				CboColumna.Properties.Items.Add("Perfil")

			Case "Precio Unidades"
				CboColumna.Properties.Items.Add("Codigo")
				CboColumna.Properties.Items.Add("Descripcion")
				CboColumna.Properties.Items.Add("Precio1")
				CboColumna.Properties.Items.Add("Precio2")
				CboColumna.Properties.Items.Add("Precio3")
				CboColumna.Properties.Items.Add("Precio4")
				CboColumna.Properties.Items.Add("Precio5")
				CboColumna.Properties.Items.Add("Precio6")
				CboColumna.Properties.Items.Add("Precio7")
				CboColumna.Properties.Items.Add("Precio8")

			Case Else
				Cl_FuncionesForms.NoCampo()
		End Select




	End Sub


	Public Sub CargarPlantillaDefault(ByVal Pinforme As String, ByRef Grupo As GruposReporte)
		Try
			'Grupo.CboOrden.Text = "Descripcion"
			Informe.Titulo.Text = Pinforme
			CboColumna1.SelectedIndex = 0
			CboColumna2.SelectedIndex = 0
			CboColumna3.SelectedIndex = 0
			CboColumna4.SelectedIndex = 0
			CboColumna5.SelectedIndex = 0
			CboColumna6.SelectedIndex = 0
			CboColumna7.SelectedIndex = 0
			CboColumna8.SelectedIndex = 0

			CboColumna1.Text = ""
			CboColumna2.Text = ""
			CboColumna3.Text = ""
			CboColumna4.Text = ""
			CboColumna5.Text = ""
			CboColumna6.Text = ""
			CboColumna7.Text = ""
			CboColumna8.Text = ""




			Select Case Pinforme
				Case "Activos Fijos"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Tercero"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(2).Campo = "Activos"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
						CboColumna1.Text = "Codigo"
						SpnAncho1.Text = 100
						CboColumna2.Text = "Descripcion"
						SpnAncho2.EditValue = 250
						CboColumna3.Text = "Ubicacion"
						SpnAncho3.EditValue = 150
						CboColumna4.Text = "FechaAdqui"
						SpnAncho4.EditValue = 100
						CboColumna5.Text = "Responsable"
						SpnAncho5.EditValue = 200
					End If
				Case "Conceptos"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Codigo"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						CboColumna1.Text = "Codigo"
						SpnAncho1.Text = 100
						CboColumna2.Text = "Descripcion"
						SpnAncho2.EditValue = 250
						SpnAncho3.EditValue = 150
						SpnAncho4.EditValue = 100
						SpnAncho5.EditValue = 200
					End If
				Case "Dependencias"
                    If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                        Grupo.AGrupoRep(1).Campo = "Dependencia"
                        Grupo.AGrupoRep(1).Muestra = True
                        Grupo.AGrupoRep(1).Texto = "*"
                        CboColumna1.Text = "Codigo"
                        SpnAncho1.Text = 100
                        CboColumna2.Text = "Nombre"
                        SpnAncho2.EditValue = 250
                        CboColumna3.Text = "Direccion"
                        SpnAncho3.EditValue = 150
                        CboColumna4.Text = "Telefono"
                        SpnAncho4.EditValue = 100
                    End If
                Case "Dotación"
                    If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                        Grupo.AGrupoRep(1).Campo = "Empleado"
                        Grupo.AGrupoRep(1).Muestra = True
                        Grupo.AGrupoRep(1).Texto = "*"
                        Grupo.AGrupoRep(2).Campo = "Dotación"
                        Grupo.AGrupoRep(2).Muestra = True
                        Grupo.AGrupoRep(2).Texto = "*"
                        CboColumna1.Text = "Codigo"
                        SpnAncho1.Text = 100
                        CboColumna2.Text = "Descripcion"
                        SpnAncho2.EditValue = 250
                        CboColumna3.Text = "Talla"
                        SpnAncho3.EditValue = 50
                        SpnAncho4.EditValue = 200
                        SpnAncho5.EditValue = 200
                    End If
                Case "Empleados"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Cargo"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(2).Campo = "Empleado"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
						CboColumna1.Text = "Identificacion"
						SpnAncho1.Text = 100
						CboColumna2.Text = "Nombre"
						SpnAncho2.EditValue = 250
						CboColumna3.Text = "Direccion"
						SpnAncho3.EditValue = 150
						CboColumna4.Text = "Telefono"
						SpnAncho4.EditValue = 100
						CboColumna5.Text = "Mail"
						SpnAncho5.EditValue = 200
					End If
				Case "Inmuebles"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Propietario"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(2).Campo = "Inmueble"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
						CboColumna1.Text = "Codigo"
						SpnAncho1.Text = 100
						CboColumna2.Text = "Nombre"
						SpnAncho2.EditValue = 250
						CboColumna3.Text = "Direccion"
						SpnAncho3.EditValue = 150
						CboColumna4.Text = "Telefono"
						SpnAncho4.EditValue = 100
						CboColumna5.Text = "Mail"
						SpnAncho5.EditValue = 200
					End If
				Case "Productos"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Linea"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(1).OrdenC = "Codigo"
						Grupo.AGrupoRep(2).Campo = "Producto"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
						Grupo.AGrupoRep(2).OrdenC = "Codigo"
						CboColumna1.Text = "Codigo"
						SpnAncho1.Text = 100
						CboColumna2.Text = "Descripcion"
						SpnAncho2.EditValue = 350
						CboColumna3.Text = "Unidad"
						SpnAncho3.EditValue = 150
						CboColumna4.Text = "Precio1"
						SpnAncho4.EditValue = 100
						CboColumna5.Text = "Precio2"
						SpnAncho5.EditValue = 100
					End If
				Case "Plan Contable"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Cuenta"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						CboColumna1.Text = "Codigo"
						SpnAncho1.Text = 100
						CboColumna2.Text = "Descripcion"
						SpnAncho2.EditValue = 300
						CboColumna3.Text = "Tercero"
						SpnAncho3.EditValue = 100
						CboColumna4.Text = "Referencia"
						SpnAncho4.EditValue = 100
						CboColumna5.Text = "Sucursal"
						SpnAncho5.EditValue = 100
						CboColumna6.Text = "CCosto"
						SpnAncho6.EditValue = 100
					End If
				Case "Precios Tercero"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Tercero"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(2).Campo = "Producto"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
					End If
				Case "Referencias"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Referencia"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						CboColumna1.Text = "Codigo"
						SpnAncho1.Text = 100
						CboColumna2.Text = "Descripcion"
						SpnAncho2.EditValue = 250
					End If
				Case "Terceros"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Tipo"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						Grupo.AGrupoRep(2).Campo = "Tercero"
						Grupo.AGrupoRep(2).Muestra = True
						Grupo.AGrupoRep(2).Texto = "*"
						CboColumna1.Text = "Codigo"
						SpnAncho1.Text = 100
						CboColumna2.Text = "Nombre"
						SpnAncho2.EditValue = 250
						CboColumna3.Text = "Direccion"
						SpnAncho3.EditValue = 150
						CboColumna4.Text = "Telefono"
						SpnAncho4.EditValue = 100
						CboColumna5.Text = "Mail"
						SpnAncho5.EditValue = 200
					End If
				Case "Contacto Tercero"
					If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
						Grupo.AGrupoRep(1).Campo = "Contacto"
						Grupo.AGrupoRep(1).Muestra = True
						Grupo.AGrupoRep(1).Texto = "*"
						CboColumna1.Text = "Contacto"
						SpnAncho1.Text = 100
						CboColumna2.Text = "Apellidos"
						SpnAncho2.EditValue = 250
						CboColumna3.Text = "Nombres"
						SpnAncho3.EditValue = 150
						CboColumna4.Text = "Telefono"
						SpnAncho4.EditValue = 100
						CboColumna5.Text = "Fecha Nac"
						SpnAncho5.EditValue = 200
					End If
				Case "Precio Unidades"
                    If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                        Grupo.AGrupoRep(1).Campo = "Producto"
                        Grupo.AGrupoRep(1).Muestra = True
                        Grupo.AGrupoRep(1).Texto = "*"
                        Grupo.AGrupoRep(2).Campo = "Unidad"
                        Grupo.AGrupoRep(2).Muestra = True
                        Grupo.AGrupoRep(2).Texto = "*"
                        CboColumna1.Text = "Codigo"
                        SpnAncho1.EditValue = 150
                        CboColumna2.Text = "Descripcion"
                        SpnAncho2.EditValue = 250
                        CboColumna3.Text = "Precio1"
                        SpnAncho3.EditValue = 150
                        CboColumna4.Text = "Precio2"
                        SpnAncho4.EditValue = 150
                        CboColumna5.Text = "Precio3"
                        SpnAncho5.EditValue = 100
                    End If

                Case "Terceros Sin Movimiento"
                    If Cl_VariablesGlobales.BolPlantillaDefault = 1 Then
                        Grupo.AGrupoRep(1).Campo = "Tipo"
                        Grupo.AGrupoRep(1).Muestra = True
                        Grupo.AGrupoRep(1).Texto = "*"
                        Grupo.AGrupoRep(2).Campo = "Tercero"
                        Grupo.AGrupoRep(2).Muestra = True
                        Grupo.AGrupoRep(2).Texto = "*"
                        CboColumna1.Text = "Codigo"
                        SpnAncho1.Text = 100
                        CboColumna2.Text = "Nombre"
                        SpnAncho2.EditValue = 250
                        CboColumna3.Text = "Direccion"
                        SpnAncho3.EditValue = 150
                        CboColumna4.Text = "Telefono"
                        SpnAncho4.EditValue = 100
                        CboColumna5.Text = "Mail"
                        SpnAncho5.EditValue = 200
                    End If
                Case Else
					Cl_FuncionesForms.NoCampo()



			End Select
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
				Case "Activos Fijos"
					Select Case Pnivel.CboNivel.Text
						Case "Activos"
							Pnivel.Combo.Tabla = "TblConActivos"
							Pnivel.Combo.LblNombre.Text = "TblConActivos.StrIdActivo"
						Case "Grupo"
							Pnivel.Combo.Tabla = "TblGrupoActivos"
							Pnivel.Combo.LblNombre.Text = "TblGrupoActivos.StrIdGrupoActivo"
						Case "Tercero"
							Pnivel.Combo.Tabla = "TblTerceros"
							Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
						Case "CCosto"
							Pnivel.Combo.Tabla = "TblCCosto"
							Pnivel.Combo.LblNombre.Text = "TblCCosto.StrIdCCosto"
						Case "SubCCosto"
							Pnivel.Combo.Tabla = "TblSubCCosto"
							Pnivel.Combo.LblNombre.Text = "TblSubCCosto.StrIdSubCCosto"
						Case "Sucursal"
							Pnivel.Combo.Tabla = "TblSucursales"
							Pnivel.Combo.LblNombre.Text = "TblSucursales.StrIdSucursal"
						Case "Ubicacion"
							Pnivel.Combo.Tabla = "TblUbicaciones"
							Pnivel.Combo.LblNombre.Text = "TblUbicaciones.StrIdUbicacion"
                        Case Cl_VariablesGlobales.DesActParametro1
                            Pnivel.Combo.Tabla = "TblActParametro1"
                            Pnivel.Combo.LblNombre.Text = "TblActParametro1.StrIdParametro1"
						Case "FechaAdqui"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblConActivos.DatFecha"
							Pnivel.Combo.CboDatos.Visible = False
						Case ""
						Case Else
							Cl_FuncionesForms.NoCampo()
					End Select
				Case "Conceptos"
                    Select Case Pnivel.CboNivel.Text
                        Case "Codigo"
                            Pnivel.Combo.Tabla = "TblConceptosNom"
                            Pnivel.Combo.LblNombre.Text = "TblConceptosNom.StrIdConcepto"
                        Case "Grupo"
                            Pnivel.Combo.Tabla = "TblGruposConcepto"
                            Pnivel.Combo.LblNombre.Text = "TblGruposConcepto.IntIdGrupo"
                        Case "Tipo"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = "TblConceptosNom.IntTipoConcepto"
                            Pnivel.Combo.CboDatos.Visible = False

                        Case ""
                        Case Else
                            Cl_FuncionesForms.NoCampo()
                    End Select
                Case "Dotación"
                    Select Case Pnivel.CboNivel.Text
                        Case "Dotación"
                            Pnivel.Combo.Tabla = "TblDotaciones"
                            Pnivel.Combo.LblNombre.Text = "TblDotaciones.StrIdDotacion"
                        Case "Empleado"
                            Pnivel.Combo.Tabla = "TblEmpleados"
                            Pnivel.Combo.LblNombre.Text = "TblEmpleados.StrIdEmpleado"
                    End Select
                Case "Empleados"
                    Select Case Pnivel.CboNivel.Text
                        Case "Caja de Compensacion"
                            Pnivel.Combo.Tabla = "TblFondosCCF"
                            Pnivel.Combo.LblNombre.Text = "TblFondosCC.StrIdFondo"
                        Case "Cargo"
                            Pnivel.Combo.Tabla = "TblCargos"
                            Pnivel.Combo.LblNombre.Text = "TblCargos.StrIdCargo"

                        Case "CCosto"
                            Pnivel.Combo.Tabla = "TblCCosto"
                            Pnivel.Combo.LblNombre.Text = "TblCCosto.StrIdCCosto"
                        Case "Empleado"
                            Pnivel.Combo.Tabla = "TblEmpleados"
                            Pnivel.Combo.LblNombre.Text = "TblEmpleados.StrIdEmpleado"
                        Case "Entidad"
                            Pnivel.Combo.Tabla = "TblEntidades"
                            Pnivel.Combo.LblNombre.Text = "TblEmpleados.StrEntidadF"
                        Case "Estado"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = "TblEmpleados.IntEstado"
                            Pnivel.Combo.CboDatos.Visible = False
                        Case "Eps"
                            Pnivel.Combo.Tabla = "TblFondosSalud"
                            Pnivel.Combo.LblNombre.Text = "TblFondosSalud.StrIdFondo"

                        Case "Fondo Cesantias"
                            Pnivel.Combo.Tabla = "TblFondosCesantias"
                            Pnivel.Combo.LblNombre.Text = "TblFondosCes.StrIdFondo"
                        Case "Fondo Pension"
                            Pnivel.Combo.Tabla = "TblFondosPension"
                            Pnivel.Combo.LblNombre.Text = "TblFondosPension.StrIdFondo"
                        Case "Fecha Nac"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = "TblEmpleados.DatFecNac"
                            Pnivel.Combo.CboDatos.Visible = False
                        Case "Marcado"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = "TblEmpleados.IntMarcado"
                            Pnivel.Combo.CboDatos.Visible = False
                        Case "Mes Nac"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = "Month(TblEmpleados.DatFecNac)"
                            Pnivel.Combo.CboDatos.Visible = False
                        Case "Mes Ing"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = "Month(TblEmpleadosContratos.DatFecIngreso)"
                            Pnivel.Combo.CboDatos.Visible = False
                        Case "SubCCosto"
                            Pnivel.Combo.Tabla = "TblSubCCosto"
                            Pnivel.Combo.LblNombre.Text = "TblSubCCosto.StrIdSubCCosto"
                        Case "Sucursal"
                            Pnivel.Combo.Tabla = "TblSucursales"
                            Pnivel.Combo.LblNombre.Text = "TblSucursales.StrIdSucursal"
                        Case "Tipo Contrato"
                            Pnivel.Combo.Tabla = "QryTipoContrato"
                            Pnivel.Combo.LblNombre.Text = "QryTipoContrato.Codigo"
                        Case ""


                        Case Else
                            Cl_FuncionesForms.NoCampo()
                    End Select

                Case "Dependencias"
					Select Case Pnivel.CboNivel.Text
						Case "Ciudad"
							Pnivel.Combo.Tabla = "TblCiudades"
							Pnivel.Combo.LblNombre.Text = "TblCiudades.StrIdCiudad"
						Case "CiudadTer"
							Pnivel.Combo.Tabla = "TblCiudadesTer"
							Pnivel.Combo.LblNombre.Text = "TblCiudadesTer.StrIdCiudad"
						Case "Dependencia"
							Pnivel.Combo.Tabla = "TblDependencias"
							Pnivel.Combo.LblNombre.Text = "TblVinculados.intIdVinculado"
						Case "Sector"
							Pnivel.Combo.Tabla = "TblSectores"
							Pnivel.Combo.LblNombre.Text = "TblSectores.StrIdSector"
						Case "Tercero"
							Pnivel.Combo.Tabla = "TblTerceros"
							Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
						Case "TipoTercero"
							Pnivel.Combo.Tabla = "TblTiposTercero"
							Pnivel.Combo.LblNombre.Text = "TblTiposTercero.IntIdTipoTercero"

						Case "Vendedor"
							Pnivel.Combo.Tabla = "TblVendedores"
							Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor"
						Case "Barrio"
							Pnivel.Combo.Tabla = "TblBarrios"
							Pnivel.Combo.LblNombre.Text = "TblBarrios.StrIdBarrio"
						Case ""

						Case Else
							Cl_FuncionesForms.NoCampo()



					End Select

				Case "Inmuebles"
					Select Case Pnivel.CboNivel.Text
						Case "Propietario"
							Pnivel.Combo.Tabla = "TblTerceros"
							Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
						Case "Inmueble"
							Pnivel.Combo.Tabla = "TblLocales"
							Pnivel.Combo.LblNombre.Text = "TblLocales.StrIdLocal"


						Case ""

						Case Else
							Cl_FuncionesForms.NoCampo()



					End Select


				Case "Plan Contable"
					Select Case Pnivel.CboNivel.Text
						Case "Cuenta"
							Pnivel.Combo.Tabla = "TblPlanContable"
							Pnivel.Combo.LblNombre.Text = "TblPlanContable.StrIdCuenta"
						Case ""
						Case Else
							Cl_FuncionesForms.NoCampo()
					End Select
				Case "Precios Tercero"
					Select Case Pnivel.CboNivel.Text
						Case "Grupo"
							Pnivel.Combo.Tabla = "TblGrupos"
							Pnivel.Combo.LblNombre.Text = "TblGrupos.StrIdGrupo"
						Case "Linea"
							Pnivel.Combo.Tabla = "TblLineas"
							Pnivel.Combo.LblNombre.Text = "TblLineas.StrIdLinea"
						Case "Producto"
							Pnivel.Combo.Tabla = "TblProductos"
							Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto"

						Case "Tercero"
							Pnivel.Combo.Tabla = "TblTerceros"
							Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
						Case "Vendedor"
							Pnivel.Combo.Tabla = "TblVendedores"
                            Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor"

                        Case "Sector"
                            Pnivel.Combo.Tabla = "TblSectores"
                            Pnivel.Combo.LblNombre.Text = "TblSectores.StrIdSector"



						Case ""
						Case Else
							Cl_FuncionesForms.NoCampo()
					End Select


				Case "Productos"
					Select Case Pnivel.CboNivel.Text
						Case "Equivalente"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblProductosEquivalentes.StrEquivalente"
							Pnivel.Combo.CboDatos.Visible = False
						Case "Grupo"
							Pnivel.Combo.Tabla = "TblGrupos"
							Pnivel.Combo.LblNombre.Text = "TblProductos.StrGrupo"
						Case "Linea"
							Pnivel.Combo.Tabla = "TblLineas"
							Pnivel.Combo.LblNombre.Text = "TblProductos.StrLinea"

						Case "Tarifa Iva"
							Pnivel.Combo.Tabla = "TblIvas"
							'Pnivel.Combo.LblNombre.Text = "TblProductos.IntIva"
							Pnivel.Combo.LblNombre.Text = "TblIvas.IntIdIva"


						Case "Producto"
							Pnivel.Combo.Tabla = "TblProductos"
							Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto"
							Pnivel.CboOrdenC.Properties.Items.Add("Orden")


						Case "Vigente"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "TblProductos.IntVigente"
							Pnivel.Combo.CboDatos.Visible = False
						Case Cl_VariablesGlobales.ProdParametro1
							Pnivel.Combo.Tabla = "TblProdParametro1"
							Pnivel.Combo.LblNombre.Text = "TblProdParametro1.StrDescripcion"
						Case "Ubicacion"
							Pnivel.Combo.Tabla = "tblubicaciones"
							Pnivel.Combo.LblNombre.Text = "tblubicaciones.StrIdUbicacion"
						Case "Proveedor"
							Pnivel.Combo.Tabla = "TblTerceros"
							Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
						Case ""
						Case Else
							Cl_FuncionesForms.NoCampo()
					End Select

				Case "Referencias"
					Select Case Pnivel.CboNivel.Text
						Case "Referencia"
							Pnivel.Combo.Tabla = "TblReferencias"
							Pnivel.Combo.LblNombre.Text = "TblReferencias.StrIdReferencia"
						Case "Tercero"
							Pnivel.Combo.Tabla = "TblTerceros"
							Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
						Case ""
						Case Else
							Cl_FuncionesForms.NoCampo()
					End Select





                Case "Terceros", "Terceros Sin Movimiento"
                    Select Case Pnivel.CboNivel.Text
                        Case "Barrio"
                            Pnivel.Combo.Tabla = "TblBarrios"
                            Pnivel.Combo.LblNombre.Text = "TblBarrios.StrIdBarrio"

                        Case "Ciudad"
                            Pnivel.Combo.Tabla = "TblCiudades"
                            Pnivel.Combo.LblNombre.Text = "TblCiudades.StrIdCiudad"
                        Case "Sector"
                            Pnivel.Combo.Tabla = "TblSectores"
                            Pnivel.Combo.LblNombre.Text = "TblSectores.StrIdSector"

                        Case "Tipo"
                            Pnivel.Combo.Tabla = "TblTiposTercero"
                            Pnivel.Combo.LblNombre.Text = "TblTerceros.IntTipoTercero"
                        Case "Tercero"
                            Pnivel.Combo.Tabla = "TblTerceros"
                            Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
                        Case "Vendedor"
                            Pnivel.Combo.Tabla = "TblVendedores"
                            Pnivel.Combo.LblNombre.Text = "TblVendedores.StrIdVendedor"
                        Case "Estado"
                            Pnivel.Combo.Tabla = "TblEstados"
                            Pnivel.Combo.LblNombre.Text = "TblEstados.IntIdEstado"

                        Case "FechaIng"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = "TblTerceros.DatFechaIngreso"
                            Pnivel.Combo.CboDatos.Visible = False
                        Case Cl_VariablesGlobales.TerParametro1
                            Pnivel.Combo.Tabla = "TblTerParametro1"
                            Pnivel.Combo.LblNombre.Text = "TblTerParametro1.StrIdParametro"
                        Case Cl_VariablesGlobales.TerParametro2
                            Pnivel.Combo.Tabla = "TblTerParametro2"
                            Pnivel.Combo.LblNombre.Text = "TblTerParametro2.StrIdParametro"
                        Case Cl_VariablesGlobales.TerParametro3
                            Pnivel.Combo.Tabla = "TblTerParametro3"
                            Pnivel.Combo.LblNombre.Text = "TblTerParametro3.StrIdParametro"
                        Case Cl_VariablesGlobales.TerParametro4
                            Pnivel.Combo.Tabla = "TblTerParametro4"
                            Pnivel.Combo.LblNombre.Text = "TblTerParametro4.StrIdParametro"
                        Case Cl_VariablesGlobales.TerParametro5
                            Pnivel.Combo.Tabla = "TblTerParametro5"
                            Pnivel.Combo.LblNombre.Text = "TblTerParametro5.StrIdParametro"
                        Case "Marcado"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = "TblTerceros.IntMarcado"
                            Pnivel.Combo.CboDatos.Visible = False
                        Case "Puntos"
                            Pnivel.Combo.Tabla = ""
                            Pnivel.Combo.LblNombre.Text = "QryPuntos.IntPuntos"
                            Pnivel.Combo.CboDatos.Visible = False
                        Case "Transacción"
                            Pnivel.Combo.Tabla = "TblTransacciones"
                            Pnivel.Combo.LblNombre.Text = "TblTransacciones.IntIdTransaccion"

                        Case ""

                        Case Else

                            Cl_FuncionesForms.NoCampo()


                    End Select

                Case "Contacto Tercero"
					Select Case Pnivel.CboNivel.Text
						Case "Tercero"
							Pnivel.Combo.Tabla = "TblTerceros"
							Pnivel.Combo.LblNombre.Text = "TblTerceros.StrIdTercero"
						Case "Mes Nac"
							Pnivel.Combo.Tabla = ""
							Pnivel.Combo.LblNombre.Text = "Month(TblContactos.DatFechaNac)"
							Pnivel.Combo.CboDatos.Visible = False
						Case "Profesion"
							Pnivel.Combo.Tabla = "TblProfesiones"
							Pnivel.Combo.LblNombre.Text = "TblProfesiones.IntIdProfesion"
						Case "Cargo"
							Pnivel.Combo.Tabla = "TblCargos"
							Pnivel.Combo.LblNombre.Text = "TblCargos.StrIdCargo"
						Case "Referencia"
							Pnivel.Combo.Tabla = "TblReferencias"
							Pnivel.Combo.LblNombre.Text = "TblReferencias.StrIdReferencia"
					End Select


				Case "Precio Unidades"
					Select Case Pnivel.CboNivel.Text
						Case "Producto"
							Pnivel.Combo.Tabla = "TblProductos"
							Pnivel.Combo.LblNombre.Text = "TblProductos.StrIdProducto"
						Case "Unidad"
							Pnivel.Combo.Tabla = "TblUnidades"
							Pnivel.Combo.LblNombre.Text = "TblUnidades.StrIdUnidad"
						Case ""
						Case Else
							Cl_FuncionesForms.NoCampo()
					End Select

				Case Else
					Cl_FuncionesForms.NoCampo()
			End Select

		Catch ex As Exception

		End Try

	End Sub

	Private Sub PanelPpal_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles PanelPpal.Paint

	End Sub

	Private Sub CboColumna1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboColumna1.SelectedIndexChanged, CboColumna2.SelectedIndexChanged, CboColumna3.SelectedIndexChanged, CboColumna4.SelectedIndexChanged, CboColumna5.SelectedIndexChanged, CboColumna6.SelectedIndexChanged, CboColumna7.SelectedIndexChanged, CboColumna8.SelectedIndexChanged
		PonerTagColumna(sender)


	End Sub
	Private Sub PonerTagColumna(ByRef Pcolumna As HgiCombo)
		Pcolumna.Tag = Nothing
		Select Case Informe.CboInforme.Text
			Case "Activos Fijos"
				Select Case Pcolumna.Text
					Case "Codigo"
						Pcolumna.Tag = "TblConActivos.StrIdActivo"
					Case "Descripcion"
						Pcolumna.Tag = "TblConActivos.StrDescripcion"
					Case "Sucursal"
						Pcolumna.Tag = "TblConActivos.StrSucursal"
					Case "CCosto"
						Pcolumna.Tag = "TblConActivos.StrCCosto"
					Case "SubCCosto"
						Pcolumna.Tag = "TblConActivos.StrSubCCosto"
					Case "FechaAdqui"
						Pcolumna.Tag = "TblConActivos.DatFecha"
						Pcolumna.TipoDato = HgiCombo.TipoDatos.Octal
					Case "Grupo"
						Pcolumna.Tag = "TblConActivos.StrGrupo"
					Case "Responsable"
                        Pcolumna.Tag = "TblConActivos.StrResponsable"
                    Case "Serial"
                        Pcolumna.Tag = "TblConActivos.StrSerie"
                    Case "Tercero"
						Pcolumna.Tag = "TblConActivos.StrTercero"
					Case "Ubicacion"
						Pcolumna.Tag = "TblConActivos.StrUbicacion"
                    Case Cl_VariablesGlobales.DesActParametro1
                        Pcolumna.Tag = "TblConActivos.StrParametro1"


					Case ""
						Pcolumna.Tag = Nothing
					Case Else
						Cl_FuncionesForms.NoCampo()
						Pcolumna.Tag = Nothing
				End Select
			Case "Conceptos"
				Select Case Pcolumna.Text
					Case "Codigo"
						Pcolumna.Tag = "TblConceptosNom.StrIdConcepto"
					Case "Descripcion"
						Pcolumna.Tag = "TblConceptosNom.StrDescripcion"
					Case "FormaLiquida"
						Pcolumna.Tag = "TblConceptosNom.IntFormaLiquida"
					Case "TipoConcepto"
						Pcolumna.Tag = "TblConceptosNom.IntTipoConcepto"


					Case ""
						Pcolumna.Tag = Nothing
					Case Else
						Cl_FuncionesForms.NoCampo()
						Pcolumna.Tag = Nothing
				End Select
			Case "Dependencias"
                Select Case Pcolumna.Text
                    Case "Codigo"
                        Pcolumna.Tag = "TblVinculados.IntIdVinculado"
                    Case "Nombre"
                        Pcolumna.Tag = "TblVinculados.StrNombre"
                    Case "Direccion"
                        Pcolumna.Tag = "TblVinculados.StrDireccion"
                    Case "Telefono"
                        Pcolumna.Tag = "TblVinculados.StrTelefono"


                    Case ""
                        Pcolumna.Tag = Nothing
                    Case Else
                        Cl_FuncionesForms.NoCampo()
                        Pcolumna.Tag = Nothing
                End Select
            Case "Dotación"
                Select Case Pcolumna.Text
                    Case "Dotación"
                        Pcolumna.Tag = "TblDotaciones.StrIdDotacion"
                    Case "Empleado"
                        Pcolumna.Tag = "TblEmpleados.StrIdEmpleado"
                    Case "Talla"
                        Pcolumna.Tag = "TblDotacionEmpleados.StrTalla"

                    Case ""
                        Pcolumna.Tag = Nothing
                    Case Else
                        Cl_FuncionesForms.NoCampo()
                        Pcolumna.Tag = Nothing
                End Select
            Case "Empleados"
                Select Case Pcolumna.Text
                    Case "Banco"
                        Pcolumna.Tag = "TblEntidades.StrIdEntidad"
                    Case "BancoDes"
                        Pcolumna.Tag = "TblEntidades.StrDescripcion"
                    Case "Cargo"
                        Pcolumna.Tag = "TblCargos.StrIdCargo"
                    Case "CargoD"
                        Pcolumna.Tag = "TblCargos.StrNombre"
                    Case "Sucursal"
                        Pcolumna.Tag = "TblSucursales.StrIdSucursal"
                    Case "SucursalD"
                        Pcolumna.Tag = "TblSucursales.StrDescripcion"
                    Case "CCosto"
                        Pcolumna.Tag = "TblCCosto.StrIdCCosto"
                    Case "CCostoD"
                        Pcolumna.Tag = "TblCCosto.StrDescripcion"
                    Case "SubCCosto"
                        Pcolumna.Tag = "TblSubCCosto.StrIdSubCCosto"
                    Case "SubCCostoD"
                        Pcolumna.Tag = "TblSubCCosto.StrDescripcion"
                    Case "Celular"
                        Pcolumna.Tag = "TblEmpleados.StrCelular"

                    Case "Cuenta"
                        Pcolumna.Tag = "TblEmpleados.StrCuentaBancaria"
                    Case "Direccion"
                        Pcolumna.Tag = "TblEmpleados.StrDireccion"
                    Case "Escolaridad"
                        Pcolumna.Tag = "TblEscolaridad.StrIdEscolaridad"
                    Case "EscolaridadD"
                        Pcolumna.Tag = "TblEscolaridad.StrDescripcion"
                    Case "Fecha Nac"
                        Pcolumna.Tag = "TblEmpleados.DatFecNac"
                        Pcolumna.TipoDato = HgiCombo.TipoDatos.Octal
                    Case "Fecha Ing"
                        Pcolumna.Tag = "TblEmpleadosContratos.DatFecIngreso"
                        Pcolumna.TipoDato = HgiCombo.TipoDatos.Octal
                    Case "Fecha Ret"
                        Pcolumna.Tag = "TblEmpleadosContratos.DatFecRetiro"
                        Pcolumna.TipoDato = HgiCombo.TipoDatos.Octal
                    Case "F.Salud"
                        Pcolumna.Tag = "TblFondosSalud.StrIdFondo"
                    Case "F.SaludD"
                        Pcolumna.Tag = "TblFondosSalud.StrDescripcion"
                    Case "M.Retiro"
                        Pcolumna.Tag = "TblEmpleadosContratos.StrMotivoRetiro"
                    Case "F.Pension"
                        Pcolumna.Tag = "TblFondosPension.StrIdFondo"
                    Case "F.PensionD"
                        Pcolumna.Tag = "TblFondosPension.StrDescripcion"
                    Case "F.Cesantias"
                        Pcolumna.Tag = "TblFondosCes.StrIdFondo"
                    Case "F.CesantiasD"
                        Pcolumna.Tag = "TblFondosCes.StrDescripcion"
                    Case "Identificacion"
                        Pcolumna.Tag = "TblEmpleados.StrIdEmpleado"
                    Case "IdentificacionAlt"
                        Pcolumna.Tag = "TblEmpleados.StrIdentificacion"
                    Case "Mail"
                        Pcolumna.Tag = "TblEmpleados.StrMail"
                    Case "Nombre"
                        Pcolumna.Tag = "TblEmpleados.StrNombre"

                    Case "Sal Basico"
                        Pcolumna.Tag = "TblEmpleadosContratos.IntSalarioActual"
                        Pcolumna.TipoDato = HgiCombo.TipoDatos.Doble
                    Case "Sal Promedio"
                        'Pcolumna.Tag = "TblEmpleados.IntPromedio4"
                        Pcolumna.Tag = "TblAcumulado.IntValor4"
                        Pcolumna.TipoDato = HgiCombo.TipoDatos.Doble
                    Case "TarifaArp"
                        Pcolumna.Tag = "TblTarifasArp.StrIdCodigo"
                    Case "TarifaArpD"
                        Pcolumna.Tag = "TblTarifasArp.StrDescripcion"
                    Case "Telefono"
                        Pcolumna.Tag = "TblEmpleados.StrTelefono1"



                    Case "Tipo Cta"
                        Pcolumna.Tag = "TblEmpleados.IntTipoCuenta"
                    Case "Tipo Contrato"
                        'Pcolumna.Tag = "TblEmpleados.IntTipoCuenta"
                        Pcolumna.Tag = "TblEmpleadosContratos.IntTipoContrato"
                        'Pcolumna.TipoDato = HgiCombo.TipoDatos.Doble
                        Pcolumna.Tag = "QryTipoContrato.Codigo"
                    Case "Tipo ContratoD"
                        Pcolumna.Tag = "QryTipoContrato.Descripcion"
                    Case "CCF"
                        Pcolumna.Tag = "TblFondosCC.StrIdFondo"
                    Case "CCFD"
                        Pcolumna.Tag = "TblFondosCC.StrDescripcion"
                    Case "CiudadLab"
                        Pcolumna.Tag = "TblCiudades.StrIdCiudad"
                    Case "CiudadLabD"
                        Pcolumna.Tag = "TblCiudades.StrDescripcion"

                    Case ""
                        Pcolumna.Tag = Nothing
                    Case Else
                        Pcolumna.Tag = Nothing
                        Cl_FuncionesForms.NoCampo()
                End Select

            Case "Inmuebles"
				Select Case Pcolumna.Text
					Case "Inmueble"
						Pcolumna.Tag = "TblLocales.StrIdLocal"
					Case "Codigo"
						Pcolumna.Tag = "TblTerceros.StrIdTercero"
					Case "Nombre"
						Pcolumna.Tag = "TblTerceros.StrNombre"
					Case "Direccion"
						Pcolumna.Tag = "TblTerceros.StrDireccion"
					Case "Ciudad"
						Pcolumna.Tag = "TblCiudades.StrDescripcion"
					Case "Telefono"
						Pcolumna.Tag = "TblTerceros.StrTelefono"
					Case "Mail"
						Pcolumna.Tag = "TblTerceros.StrMail"
					Case "Nombre Com"
						Pcolumna.Tag = "TblTerceros.StrNombreComercial"

					Case ""
					Case Else
						Cl_FuncionesForms.NoCampo()
						Pcolumna.Tag = Nothing
				End Select
			Case "Productos"
				Select Case Pcolumna.Text
					Case "Codigo"
						Pcolumna.Tag = "TblProductos.StrIdProducto"
					Case "CodAlterno"
						Pcolumna.Tag = "TblProductos.StrCodAlterno"
					Case "Descripcion"
						Pcolumna.Tag = "TblProductos.StrDescripcion"
					Case "Unidad"
						Pcolumna.Tag = "TblProductos.StrUnidad"
					Case "Precio1"
						Pcolumna.Tag = "TblProductos.IntPrecio1"
					Case "Precio2"
						Pcolumna.Tag = "TblProductos.IntPrecio2"
					Case "Precio3"
						Pcolumna.Tag = "TblProductos.IntPrecio3"
					Case "Precio4"
						Pcolumna.Tag = "TblProductos.IntPrecio4"
					Case "Precio5"
						Pcolumna.Tag = "TblProductos.IntPrecio5"
					Case "Precio6"
						Pcolumna.Tag = "TblProductos.IntPrecio6"
					Case "Precio7"
						Pcolumna.Tag = "TblProductos.IntPrecio7"
					Case "Precio8"
						Pcolumna.Tag = "TblProductos.IntPrecio8"
					Case "EAN"
						Pcolumna.Tag = "TblProductos.StrAuxiliar"
					Case "Costo"
						Pcolumna.Tag = "TmpProductos.IntValorFinal"
						'Cl_FuncionesBD.QryTmpProductos1("0")
					Case "Conteo1", "Conteo2"
						Pcolumna.Tag = "''"
                    Case Cl_VariablesGlobales.ProdDato1
                        Pcolumna.Tag = "TblProductos.StrParam1"
					Case Cl_FuncionesBD.GetEmpresaCampoString("StrParam2Producto")
						Pcolumna.Tag = "TblProductos.StrParam2"
					Case Cl_FuncionesBD.GetEmpresaCampoString("StrParam3Producto")
						Pcolumna.Tag = "TblProductos.StrParam3"
					Case "Iva1"
						Pcolumna.Tag = "TblProductos.IntPrecio1 * TblIvas.IntValor"
					Case "Iva2"
						Pcolumna.Tag = "TblProductos.IntPrecio2 * TblIvas.IntValor"
					Case "Iva3"
						Pcolumna.Tag = "TblProductos.IntPrecio3 * TblIvas.IntValor"
					Case "Iva4"
						Pcolumna.Tag = "TblProductos.IntPrecio4 * TblIvas.IntValor"
					Case "Iva5"
						Pcolumna.Tag = "TblProductos.IntPrecio5 * TblIvas.IntValor"
					Case "Iva6"
						Pcolumna.Tag = "TblProductos.IntPrecio6 * TblIvas.IntValor"
					Case "Iva7"
						Pcolumna.Tag = "TblProductos.IntPrecio7 * TblIvas.IntValor"
					Case "Iva8"
						Pcolumna.Tag = "TblProductos.IntPrecio8 * TblIvas.IntValor"
					Case "PrecioI1"
						Pcolumna.Tag = "TblProductos.IntPrecio1 * (1 +(TblIvas.IntValor))"
					Case "PrecioI2"
						Pcolumna.Tag = "TblProductos.IntPrecio2 * (1 +(TblIvas.IntValor))"
					Case "PrecioI3"
						Pcolumna.Tag = "TblProductos.IntPrecio3 * (1 +(TblIvas.IntValor))"
					Case "PrecioI4"
						Pcolumna.Tag = "TblProductos.IntPrecio4 * (1 +(TblIvas.IntValor))"
					Case "PrecioI5"
						Pcolumna.Tag = "TblProductos.IntPrecio5 * (1 +(TblIvas.IntValor))"
					Case "PrecioI6"
						Pcolumna.Tag = "TblProductos.IntPrecio6 * (1 +(TblIvas.IntValor))"
					Case "PrecioI7"
						Pcolumna.Tag = "TblProductos.IntPrecio7 * (1 +(TblIvas.IntValor))"
					Case "PrecioI8"
                        Pcolumna.Tag = "TblProductos.IntPrecio8 * (1 +(TblIvas.IntValor))"
                    Case "PreCompra"
                        Pcolumna.Tag = "TblProductos.IntPrecioCompra"
                    Case "Ubicacion"
						Pcolumna.Tag = "tblubicaciones.StrDescripcion"
					Case ""
					Case Else
						Cl_FuncionesForms.NoCampo()
						Pcolumna.Tag = Nothing
				End Select

			Case "Plan Contable"
				Select Case Pcolumna.Text
					Case "Codigo"
						Pcolumna.Tag = "TblPlanContable.StrIdCuenta"
					Case "Descripcion"
						Pcolumna.Tag = "TblPlanContable.StrDescripcion"
					Case "Tercero"
						Pcolumna.Tag = "TblPlanContable.IntTercero"
					Case "Referencia"
						Pcolumna.Tag = "TblPlanContable.IntReferencia"
					Case "Sucursal"
						Pcolumna.Tag = "TblPlanContable.IntSucursal"
					Case "CCosto"
						Pcolumna.Tag = "TblPlanContable.IntCCosto"
					Case "SubCCosto"
						Pcolumna.Tag = "TblPlanContable.IntSubCCosto"

					Case ""
					Case Else
						Cl_FuncionesForms.NoCampo()
						Pcolumna.Tag = Nothing
				End Select
			Case "Precios Tercero"
				Select Case Pcolumna.Text

					Case ""
					Case Else
						Pcolumna.Tag = Nothing
				End Select
            Case "Terceros"
                Select Case Pcolumna.Text
					Case "Codigo"
						Pcolumna.Tag = "TblTerceros.StrIdTercero"
					Case "Nombre"
						Pcolumna.Tag = "TblTerceros.StrNombre"
					Case "Direccion"
						Pcolumna.Tag = "TblTerceros.StrDireccion"
					Case "Ciudad"
						Pcolumna.Tag = "TblCiudades.StrDescripcion"
					Case "Telefono"
						Pcolumna.Tag = "TblTerceros.StrTelefono"
					Case "Fax"
						Pcolumna.Tag = "TblTerceros.StrFax"
					Case "Mail"
						Pcolumna.Tag = "TblTerceros.StrMail"
					Case "Fecha Ing"
						Pcolumna.Tag = "TblTerceros.DatFechaIngreso"
						Pcolumna.TipoDato = HgiCombo.TipoDatos.Octal
					Case "Fecha UN"
						Pcolumna.Tag = "QryTerceros.DatFechaUN"
						Pcolumna.TipoDato = HgiCombo.TipoDatos.Octal
					Case "Contacto Com"
						Pcolumna.Tag = "TblTerceros.StrContactoComercal"
					Case "Cupo"
						Pcolumna.Tag = "TblTerceros.IntCupo"
					Case "Nombre Com"
						Pcolumna.Tag = "TblTerceros.StrNombreComercial"
					Case "Plazo"
						Pcolumna.Tag = "TblTerceros.IntPlazo"
					Case "Descuento"
						Pcolumna.Tag = "TblTerceros.IntDescuento"
					Case "Observacion"
						Pcolumna.Tag = "TblTerceros.StrOtrosDatos"
					Case "Puntos"
						Pcolumna.Tag = "QryPuntos.IntPuntos"
					Case Cl_VariablesGlobales.TerDatoN1
						Pcolumna.Tag = "TblTerceros.IntDato1"
					Case Cl_VariablesGlobales.TerDatoN2
						Pcolumna.Tag = "TblTerceros.IntDato2"
					Case Cl_VariablesGlobales.TerDato1
						Pcolumna.Tag = "TblTerceros.StrDato1"
					Case Cl_VariablesGlobales.TerDato2
						Pcolumna.Tag = "TblTerceros.StrDato2"


					Case ""
					Case Else
						Cl_FuncionesForms.NoCampo()
						Pcolumna.Tag = Nothing

				End Select

            Case "Terceros Sin Movimiento"
                Select Case Pcolumna.Text
                    Case "Codigo"
                        Pcolumna.Tag = "TblTerceros.StrIdTercero"
                    Case "Nombre"
                        Pcolumna.Tag = "TblTerceros.StrNombre"
                    Case "Direccion"
                        Pcolumna.Tag = "TblTerceros.StrDireccion"
                    Case "Ciudad"
                        Pcolumna.Tag = "TblCiudades.StrDescripcion"
                    Case "Telefono"
                        Pcolumna.Tag = "TblTerceros.StrTelefono"
                    Case "Fax"
                        Pcolumna.Tag = "TblTerceros.StrFax"
                    Case "Mail"
                        Pcolumna.Tag = "TblTerceros.StrMail"
                    Case "Fecha Ing"
                        Pcolumna.Tag = "TblTerceros.DatFechaIngreso"
                        Pcolumna.TipoDato = HgiCombo.TipoDatos.Octal
                    Case "Fecha UN"
                        Pcolumna.Tag = "QryTerceros.DatFechaUN"
                        Pcolumna.TipoDato = HgiCombo.TipoDatos.Octal
                    Case "Contacto Com"
                        Pcolumna.Tag = "TblTerceros.StrContactoComercal"
                    Case "Cupo"
                        Pcolumna.Tag = "TblTerceros.IntCupo"
                    Case "Nombre Com"
                        Pcolumna.Tag = "TblTerceros.StrNombreComercial"
                    Case "Plazo"
                        Pcolumna.Tag = "TblTerceros.IntPlazo"
                    Case "Descuento"
                        Pcolumna.Tag = "TblTerceros.IntDescuento"
                    Case "Observacion"
                        Pcolumna.Tag = "TblTerceros.StrOtrosDatos"
                    Case "Puntos"
                        Pcolumna.Tag = "QryPuntos.IntPuntos"
                    Case ""
                    Case Else
                        Cl_FuncionesForms.NoCampo()
                        Pcolumna.Tag = Nothing

                End Select

            Case "Contacto Tercero"
                Select Case Pcolumna.Text
					Case "Contacto"
						Pcolumna.Tag = "TblContactos.StrIdContacto"
					Case "Apellidos"
						Pcolumna.Tag = "TblContactos.StrApellidos"
					Case "Nombres"
						Pcolumna.Tag = "TblContactos.StrNombres"
					Case "Fecha Nac"
						Pcolumna.Tag = "TblContactos.DatFechaNac"
					Case "Profesion"
						Pcolumna.Tag = "TblContactos.StrProfesion"
					Case "Telefono"
						Pcolumna.Tag = "TblContactos.StrTelefono"
					Case "Celular"
						Pcolumna.Tag = "TblContactos.StrCelular"
					Case "Mail"
						Pcolumna.Tag = "TblContactos.StrMail"
					Case "Perfil"
						Pcolumna.Tag = "TblContactos.IntPerfil"
					Case ""
					Case Else
						Cl_FuncionesForms.NoCampo()
						Pcolumna.Tag = Nothing

				End Select

			Case "Referencias"
				Select Case Pcolumna.Text
					Case "Codigo"
						Pcolumna.Tag = "TblReferencias.StrIdReferencia"
					Case "Descripcion"
						Pcolumna.Tag = "TblReferencias.StrDescripcion"
					Case "Fecha"
						Pcolumna.Tag = "TblReferencias.DatFecha"
						Pcolumna.TipoDato = HgiCombo.TipoDatos.Octal
					Case "Fecha1"
						Pcolumna.Tag = "TblReferencias.DatFecha1"
						Pcolumna.TipoDato = HgiCombo.TipoDatos.Octal
					Case "Fecha2"
						Pcolumna.Tag = "TblReferencias.DatFecha2"
						Pcolumna.TipoDato = HgiCombo.TipoDatos.Octal
					Case "Fecha3"
						Pcolumna.Tag = "TblReferencias.DatFecha3"
						Pcolumna.TipoDato = HgiCombo.TipoDatos.Octal
					Case "Fecha4"
						Pcolumna.Tag = "TblReferencias.DatFecha4"
						Pcolumna.TipoDato = HgiCombo.TipoDatos.Octal
					Case ""
					Case Else
						Cl_FuncionesForms.NoCampo()
						Pcolumna.Tag = Nothing
				End Select
			Case "Precio Unidades"
				Select Case Pcolumna.Text
					Case "Codigo"
						Pcolumna.Tag = "TblProductos.StrIdProducto"
					Case "Descripcion"
						Pcolumna.Tag = "TblProductos.StrDescripcion"
					Case "Unidad"
						Pcolumna.Tag = "Tblpresentacion.StrUnidad"
					Case "Precio1"
						Pcolumna.Tag = "Tblpresentacion.IntPrecio1"
					Case "Precio2"
						Pcolumna.Tag = "Tblpresentacion.IntPrecio2"
					Case "Precio3"
						Pcolumna.Tag = "Tblpresentacion.IntPrecio3"
					Case "Precio4"
						Pcolumna.Tag = "Tblpresentacion.IntPrecio4"
					Case "Precio5"
						Pcolumna.Tag = "Tblpresentacion.IntPrecio5"
					Case "Precio6"
						Pcolumna.Tag = "Tblpresentacion.IntPrecio6"
					Case "Precio7"
						Pcolumna.Tag = "Tblpresentacion.IntPrecio7"
					Case "Precio8"
						Pcolumna.Tag = "Tblpresentacion.IntPrecio8"
					Case ""
					Case Else
						Cl_FuncionesForms.NoCampo()
						Pcolumna.Tag = Nothing
				End Select
			Case ""

			Case Else
				Cl_FuncionesForms.NoCampo()
				Informe.CboInforme.Text = Informe.CboInforme.Text

		End Select

	End Sub

	Private Sub Fuente_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Fuente.Click
		Dim Fuente As New System.Drawing.Font(TxtFuenteNom.Text, CType(TxtFuenteTam.Text, Single))


		With FontDialog1
			'.Flags = cdlCFBoth

			'Dlg1.Flags = cdlCFPrinterFonts
			.Font = Fuente

			FontDialog1.ShowDialog()
			Fuente = .Font
			TxtFuenteNom.Text = Fuente.Name
			TxtFuenteTam.Text = CType(Fuente.Size, String)
		End With

	End Sub
	''' <summary>
	''' Valida los permisos del informe seleccionado.
	''' </summary>
	''' <remarks></remarks>
	Private Sub ValidaPermisos()
		Select Case Informe.CboInforme.Text
			Case "Activos Fijos"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204113")
				If Permisos.Gestion.Tag = False Then
					Informe.CargarPermisos("204113")
					HabilitaCampos()
				End If
			Case "Conceptos"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304112")
				If Permisos.Gestion.Tag = False Then
					Informe.CargarPermisos("304112")
					HabilitaCampos()
				End If

			Case "Empleados"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304111")
				If Permisos.Gestion.Tag = False Then
					Informe.CargarPermisos("304111")
					HabilitaCampos()
				End If

			Case "Dependencias"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104013")
				If Permisos.Gestion.Tag = False Then
					Informe.CargarPermisos("104013")
					HabilitaCampos()
				End If

			Case "Inmuebles"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104014")
				If Permisos.Gestion.Tag = False Then
					Informe.CargarPermisos("104014")
					HabilitaCampos()
				End If

			Case "Plan Contable"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "204112")
				If Permisos.Gestion.Tag = False Then
					Informe.CargarPermisos("204112")
					HabilitaCampos()
				End If

			Case "Productos"
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104011")
						If Permisos.Gestion.Tag = False Then
							Informe.CargarPermisos("104011")
							HabilitaCampos()
						End If

					Case 4
						Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "404011")
						If Permisos.Gestion.Tag = False Then
							Informe.CargarPermisos("404011")
							HabilitaCampos()
						End If

				End Select

			Case "Referencias"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104016")
				If Permisos.Gestion.Tag = False Then
					Informe.CargarPermisos("104016")
					HabilitaCampos()
				End If

			Case "Terceros"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104012")
				If Permisos.Gestion.Tag = False Then
					Informe.CargarPermisos("104012")
					HabilitaCampos()
				End If

			Case "Precio Unidades"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "")
				If Permisos.Gestion.Tag = False Then
					Informe.CargarPermisos("")
					HabilitaCampos()
				End If

			Case "Contacto Tercero"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104017")
				If Permisos.Gestion.Tag = False Then
					Informe.CargarPermisos("104017")
					HabilitaCampos()
				End If

			Case "Precios Tercero"
				Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104015")
				If Permisos.Gestion.Tag = False Then
					Informe.CargarPermisos("104015")
					HabilitaCampos()
				End If
            Case "Dotación"
                Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "304113")
                If Permisos.Gestion.Tag = False Then
                    Informe.CargarPermisos("304113")
                    HabilitaCampos()
                End If

            Case "Terceros Sin Movimiento"
                Permisos.CargarPermisos(7, 1, 1, 1, 1, 1, 1, 1, "104018")
                If Permisos.Gestion.Tag = False Then
                    Informe.CargarPermisos("104018")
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

		If Permisos.Editar.Tag = False Then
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