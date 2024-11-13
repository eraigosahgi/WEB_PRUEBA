Option Explicit On
Imports DevExpress.Data
Imports DevExpress.XtraGrid
Imports System.Xml
Imports DevExpress.XtraEditors
Imports DevExpress.XtraBars.Alerter
Imports DevExpress.XtraScheduler.UI


''' <summary>
''' Clase con funciones para formularios
''' </summary>
''' <remarks></remarks>
Public Class Cl_FuncionesForms
	Public Shared Forma As Form

	''' <summary>
	''' Centra las formas y controles en un formulario
	''' </summary>
	''' <param name="Pforma">Forma</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_FuncionesForms.ColoresForma
	''' </see></remarks>
	Public Shared Sub CentrarForma(ByRef Pforma As Form)
		Pforma.Top = CInt((Screen.PrimaryScreen.WorkingArea.Height - Pforma.Height) / 2) ' - 75
		Pforma.Left = CInt((Screen.PrimaryScreen.WorkingArea.Width - Pforma.Width) / 2)
		Pforma.BackColor = Color.White

		'Cl_FuncionesForms.ColoresForma(Pforma)
		Dim pforma2 As Object
		pforma2 = Pforma
		Try

			Try
				pforma2.PanelTitulo.Left = 5
				pforma2.PanelTitulo.top = 5
				pforma2.PanelTitulo.Corners = Dna2.Forms.Corner.None
			Catch ex As Exception
			End Try

			Try
				pforma2.LblTitulo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
				pforma2.LblTitulo.Text = pforma2.Text
				pforma2.LblTitulo.top = 0
				pforma2.LblTitulo.left = 0
				pforma2.LblTitulo.Height = 30
				pforma2.LblTitulo.width = pforma2.paneltitulo.Width - 10
				pforma2.LblTitulo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
				pforma2.PanelTitulo.Height = 30
			Catch ex As Exception
			End Try

			Try
				pforma2.XtraTabControl1.Left = pforma2.PanelTitulo.Left
				pforma2.XtraTabControl1.Width = pforma2.PanelTitulo.Width + 23
				pforma2.XtraTabControl1.Top = pforma2.PanelTitulo.Top + pforma2.PanelTitulo.Height
				pforma2.PanelBotones.left = pforma2.XtraTabControl1.left
				pforma2.PanelBotones.Top = pforma2.XtraTabControl1.Top + pforma2.XtraTabControl1.Height
				pforma2.PanelBotones.Corners = Dna2.Forms.Corner.None
				pforma2.PanelBotones.Width = pforma2.XtraTabControl1.Width
				pforma2.PanelBotones.Width = 400
				pforma2.PanelBotones.Left = pforma2.XtraTabControl1.Left
			Catch ex As Exception
			End Try

			Try
				pforma2.Panelppal.Corners = Dna2.Forms.Corner.None
				pforma2.PanelPpal.left = pforma2.paneltitulo.left
				pforma2.PanelPpal.Top = pforma2.paneltitulo.Top + pforma2.paneltitulo.Height + 5
				pforma2.Panelppal.Width = pforma2.Paneltitulo.Width
			Catch ex As Exception
			End Try
			Try
				Cl_FuncionesForms.ColoresForma(pforma2)
			Catch ex As Exception

			End Try

			Try

				pforma2.HgiNavegar1.left = (pforma2.PanelTitulo.Width / 2) - 241
				pforma2.HgiNavegar1.top = pforma2.PanelTitulo.Height + pforma2.XtraTabControl1.Height + 5
				pforma2.HgiNavegar1.top = pforma2.HgiNavegar1.top + pforma2.PanelFiltro.Height
			Catch ex As Exception

			End Try
		Catch ex As Exception
		End Try
	End Sub

	''' <summary>
	''' Muestra un mensaje de crítico en un MessageBox
	''' </summary>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    MensajeCritico
	''' </see></remarks>
	Public Shared Sub NoInforme()
		MensajeCritico("Informe No Disponible")
	End Sub

	''' <summary>
	''' ???
	''' </summary>
	''' <param name="Pcampo">String</param>
	''' <relation>Utilidades</relation>
	''' <remarks></remarks>
	Public Shared Sub NoCampo(Optional ByVal Pcampo As String = "")
		If Pcampo = "" Then
		Else
			MensajeCritico("Campo " & Pcampo & "  No Parametrizado")
		End If
	End Sub

	''' <summary>
	''' Muestra un mensaje de respuesta crítica
	''' </summary>
	''' <param name="Texto">Texto</param>
	''' <relation>Utilidades</relation>
	''' <remarks></remarks>
	Public Shared Sub MensajeError(ByVal Texto As String)
		Dim Aplicativo_externo As Boolean = False
		Try
			'Validacion si la ejecucion es de un aplicativo diferente al ERP
			If Cl_VariablesGlobales.IdAplicativo >= 23 And Cl_VariablesGlobales.IdAplicativo < 30 Then
				Aplicativo_externo = True
				Throw New ApplicationException(Texto)
			Else
				Dim FrmMensaje As New FrmMensajeError
				FrmMensaje.StrError = Texto
				FrmMensaje.ShowDialog()
			End If

		Catch ex As Exception
			Throw New ApplicationException(String.Format("Inconsistencia: {0}", ex.Message))
		End Try

	End Sub

	''' <summary>
	''' Muestra un mensaje de inconsistencia o resultado
	''' </summary>
	''' <param name="Strsql">Sentencia SQL</param>
	''' <param name="Mensaje">Mensaje</param>
	''' <param name="EsError">True o False</param>
	''' <relation>Utilidades</relation>
	''' <returns>True si el DataTable tiene algún dato</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Public Shared Function MensajedeInconsistencia(ByVal Strsql As String, ByVal Mensaje As String, Optional ByVal EsError As Boolean = True, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As Boolean
		Dim dt As DataTable
		'Validacion Happgi		
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		If Not IsNothing(obj_variables_globales) Then
			IdAplicativo = obj_variables_globales.IdAplicativo
		End If

		dt = Cl_VariablesGlobales.RetornaSqlDataTable(Strsql, obj_variables_globales)

		If dt.Rows.Count > 0 Then
			Dim FrmMensaje As New FrmMensajeErrorGrid
			FrmMensaje.LblMensaje.Text = Mensaje
			If EsError Then
				FrmMensaje.Text = "Hgi Inconsistencia de Datos"
				FrmMensaje.LblMensaje.ForeColor = Color.Red

			Else
				FrmMensaje.Text = "Resultado"
				FrmMensaje.LblMensaje.ForeColor = Color.Green


			End If

			'FrmMensaje.Icon = Global.FworkHgi.My.Resources.

			FrmMensaje.dt = dt

			If IdAplicativo >= 23 And IdAplicativo < 30 Then
				If EsError Then

					Dim resultado As String = ""
					If dt.Rows.Count > 0 Then
						resultado = "Inconsistencia de Datos: " & vbCrLf
						'resultado += Mensaje & vbCrLf

						For Each row As DataRow In dt.Rows
							'resultado += "" + vbCrLf
							Dim cantidad_columnas As Integer = 0
							Dim i As Integer = 0
							Dim tabla_res As String = String.Empty
							cantidad_columnas = row.ItemArray.Length
							For i = 0 To cantidad_columnas - 1
								tabla_res += String.Format("{0}: {1}, ", row.Table.Columns(i), row.Item(i))
							Next
							resultado += String.Format("- {0} {1} ", tabla_res, vbCrLf)
							'resultado += String.Format("- {0}: {1}, {2}: {3} , {4}: {5} {6} ",row.Table.Columns(0),row.Item(0),row.Table.Columns(1),row.Item(1),row.Table.Columns(2),row.Item(2),vbCrLf)
							'resultado += String.Format("- Identificación: {0}, Nombre: {1} , Contrato Actual: {2} {3} <br/>",row.Item(0),row.Item(1),row.Item(2), vbCrLf)
							resultado += "" + vbCrLf
						Next row

					End If

					Throw New ApplicationException(String.Format("Inconsistencia: {0} - {1}", Mensaje, resultado))
				End If
			Else
				FrmMensaje.ShowDialog()
			End If

			dt.Dispose()
			Return False
		Else
			dt.Dispose()
			Return True
		End If


	End Function
	Public Shared Function MensajeInconsistenciaHappgi(ByVal Strsql As String, ByVal Mensaje As String, campo1 As String, campo2 As String, campo3 As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As String
		Dim dt As DataTable
		dt = Cl_VariablesGlobales.RetornaSqlDataTable(Strsql, obj_variables_globales)

		Dim resultado As String = ""
		If dt.Rows.Count > 0 Then

			resultado = "Inconsistencia de Datos: " & vbCrLf
			resultado += Mensaje & vbCrLf

			For Each row As DataRow In dt.Rows
				resultado += "" + vbCrLf
				resultado += String.Format("- {0}: {1} , {2}: {3} , {4} : {5}  {6} ", campo1, row.Item(campo1), campo2, row.Item(campo2), campo3, row.Item(campo3), vbCrLf)
				resultado += "" + vbCrLf
			Next row

			dt.Dispose()
			Return resultado
		Else
			dt.Dispose()
			Return ""
		End If


	End Function

	''' <summary>
	''' Muestra un mensaje de interrogación y espera un resultado positivo o negativo de respuesta
	''' </summary>
	''' <param name="PTexto">Texto</param>
	''' <param name="PDefault">True o False</param>
	''' <relation>Utilidades</relation>
	''' <returns>Mensaje</returns>
	''' <remarks></remarks>
	Public Shared Function MensajeInterrogacion(ByVal PTexto As String, PDefault As Boolean) As DialogResult

		Try
			Dim BDefault As MessageBoxDefaultButton
			If PDefault Then
				BDefault = MessageBoxDefaultButton.Button1
			Else
				BDefault = MessageBoxDefaultButton.Button2
			End If
			Return MessageBox.Show(PTexto, "HGInet ", MessageBoxButtons.YesNo, MessageBoxIcon.Question, BDefault)

		Catch ex As Exception


		End Try
	End Function

	''' <summary>
	''' Muestra un mensaje de advertencia
	''' </summary>
	''' <param name="PTexto">Texto</param>
	''' <relation>Utilidades</relation>
	''' <returns>Mensaje</returns>
	''' <remarks></remarks>
	Public Shared Function MensajeCriticoOk(ByVal PTexto As String) As DialogResult

		Try
			'Return MessageBox.Show(CType(Forma, System.Windows.Forms.IWin32Window), PTexto, "HGInet ", MessageBoxButtons.OK, MessageBoxIcon.Warning)
			'Return MessageBox.Show(PTexto, "HGInet ", MessageBoxButtons.OK, MessageBoxIcon.Warning)
			If Cl_VariablesGlobales.IdAplicativo >= 23 And Cl_VariablesGlobales.IdAplicativo < 30 Then
				Throw New ApplicationException(PTexto)
			Else
				Return MessageBox.Show(PTexto, "HGInet ", MessageBoxButtons.OK, MessageBoxIcon.Warning)
			End If


		Catch ex As Exception
			Throw New ApplicationException(PTexto)
		End Try
	End Function


	''' <summary>
	''' Muestra un mensaje de exclamación
	''' </summary>
	''' <param name="PTexto">Texto</param>
	''' <relation>Utilidades</relation>
	''' <returns>Mensaje</returns>
	''' <remarks></remarks>
	Public Shared Function MensajeOkCancelar(ByVal PTexto As String) As DialogResult
		Try
			If Cl_VariablesGlobales.IdAplicativo >= 23 And Cl_VariablesGlobales.IdAplicativo < 30 Then
				Throw New ApplicationException(PTexto)
			Else
				Return MessageBox.Show(PTexto, "HGInet ", MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk)
			End If
		Catch ex As Exception

		End Try


	End Function

	''' <summary>
	''' Muestra un mensaje de advertencia
	''' </summary>
	''' <param name="PTexto">Texto</param>
	''' <relation>Utilidades</relation>
	''' <returns>Mensaje</returns>
	''' <remarks></remarks>
	Public Shared Function MensajeAdvertencia(ByVal PTexto As String) As DialogResult
		Try
			If Cl_VariablesGlobales.IdAplicativo >= 23 And Cl_VariablesGlobales.IdAplicativo < 30 Then
				Throw New ApplicationException(PTexto)
			Else
				Return MessageBox.Show(PTexto, "HGInet", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1)
			End If
		Catch ex As Exception
			Throw ex
		End Try


	End Function

	''' <summary>
	''' Muestra un mensaje afirmando acción satisfactoria
	''' </summary>
	''' <param name="PTexto">Texto</param>
	''' <relation>Utilidades</relation>
	''' <remarks></remarks>
	Public Shared Sub MensajeSatisfactorio(ByVal PTexto As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)

		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		If Not IsNothing(obj_variables_globales) Then
			IdAplicativo = obj_variables_globales.IdAplicativo
		End If

		If IdAplicativo >= 23 And IdAplicativo < 30 Then
			Throw New ApplicationException(PTexto)
		Else
			MessageBox.Show(PTexto, "HGInet", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
		End If
	End Sub



	''' <summary>
	''' Muestra un mensaje de error
	''' </summary>
	''' <param name="PTexto">Texto</param>
	''' <relation>Utilidades</relation>
	''' <returns>Mensaje</returns>
	''' <remarks></remarks>
	Public Shared Function MensajeCritico(ByVal PTexto As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As DialogResult

		Try

			Throw New ApplicationException(PTexto)

			'If Not IsNothing(obj_variables_globales) Then
			'	Throw New ApplicationException(PTexto)
			'Else
			'	Return MessageBox.Show(PTexto, "HGInet", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1)
			'End If

		Catch ex As Exception
			'Cl_Funciones.DesplegarError(ex)
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try

	End Function
	Public Shared Function MensajeInforma(ByVal PTexto As String) As DialogResult
		Try
			If Cl_VariablesGlobales.IdAplicativo >= 23 And Cl_VariablesGlobales.IdAplicativo < 30 Then
				Throw New ApplicationException(PTexto)
			Else
				Return MessageBox.Show(PTexto, "HGInet", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
			End If
		Catch ex As Exception
			Throw ex
		End Try

	End Function
	Public Shared Function MensajeAdvierte(ByVal PTexto As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing) As DialogResult
		Try
			Throw New ApplicationException(PTexto)
			'If Not IsNothing(obj_variables_globales) Then
			'	Throw New ApplicationException(PTexto)
			'Else
			'	Return MessageBox.Show(PTexto, "HGInet", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1)
			'End If

		Catch ex As Exception
			'Cl_Funciones.DesplegarError(ex)
			Throw New ApplicationException(ex.Message, ex.InnerException)
		End Try

	End Function















	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Pforma"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub CursorEspera(ByRef Pforma As Form)
		System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
		Dim a As String
		a = "1"
	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Pforma"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub CursorNoEspera(ByRef Pforma As Form)
		System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default
		Dim a As String
		a = "1"
	End Sub

	''' <summary>
	''' !!! Para limpiar los campos de un formulario
	''' </summary>
	''' <param name="frmLimpiar">el formulario a limpiar</param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub LimpiarLaForma(ByRef frmLimpiar As System.Windows.Forms.Form)
		Dim txtLimpiar As System.Windows.Forms.Control
		For Each txtLimpiar In frmLimpiar.Controls
			'  LimpiarControlsForma(txtLimpiar)
		Next txtLimpiar
	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="pcontrol"></param>
	''' <param name="activar"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub LimpiarControlsForma(ByRef pcontrol As Dna2.Forms.AlphaGradientPanel, ByVal activar As Boolean)
		Dim pcontrol2 As System.Windows.Forms.Control
		Try
			For Each pcontrol2 In pcontrol.Controls
				LimpiarControles(pcontrol2, activar)
			Next
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="pTab"></param>
	''' <param name="PActivar"></param>
	''' <param name="Paccion"></param>
	''' <param name="PhgiNavegar"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub RecorreControlesTab(ByRef pTab As DevExpress.XtraTab.XtraTabPage, ByVal PActivar As Boolean, ByVal Paccion As Byte, ByVal PhgiNavegar As HgiNavegar)
		Cl_VariablesGlobales.ValidaCampos = True
		Dim Pagina As Integer
		Pagina = pTab.TabControl.SelectedTabPageIndex
		Dim pcontrol As System.Windows.Forms.Control
		Try
			For Each pcontrol In pTab.Controls
				Select Case Paccion
					Case 1
						InControl(pcontrol, PhgiNavegar)
					Case 2
						LimpiarControles(pcontrol, PActivar)
					Case 3
						FocoControles1(pcontrol)
						If Cl_VariablesGlobales.ValidaCampos = False Then
							'    Exit Sub
						End If
				End Select

			Next
			pTab.TabControl.SelectedTabPageIndex = Pagina
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="pTab"></param>
	''' <param name="PActivar"></param>
	''' <param name="Paccion"></param>
	''' <param name="PhgiNavegar"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub XRecorreControlesTab(ByRef pTab As DevExpress.XtraTab.XtraTabPage, ByVal PActivar As Boolean, ByVal Paccion As Byte, ByVal PhgiNavegar As HgiNavegar)
		Cl_VariablesGlobales.ValidaCampos = True

		Dim PAgina As Integer
		PAgina = pTab.TabControl.SelectedTabPageIndex
		Dim pcontrol As System.Windows.Forms.Control
		Try
			For Each pcontrol In pTab.Controls
				Select Case Paccion
					Case 1
						InControl(pcontrol, PhgiNavegar)
					Case 2
						LimpiarControles(pcontrol, PActivar)
					Case 3

						FocoControles1(pcontrol)
				End Select

			Next
			pTab.TabControl.SelectedTabPageIndex = PAgina
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PForma"></param>
	''' <param name="activar"></param>
	''' <param name="Paccion"></param>
	''' <param name="PhgiNavegar"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub RecorreControlesForma(ByRef PForma As System.Windows.Forms.Form, ByVal activar As Boolean, ByVal Paccion As Byte, ByVal PhgiNavegar As HgiNavegar)
		Cl_VariablesGlobales.ValidaCampos = True
		Dim pcontrol As System.Windows.Forms.Control
		Try
			For Each pcontrol In PForma.Controls
				Select Case Paccion
					Case 1
						InControl(pcontrol, PhgiNavegar)
					Case 2
						LimpiarControles(pcontrol, activar)
					Case 3

						FocoControles1(pcontrol)
				End Select

			Next



		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	''' <summary>
	''' !!! Referencias: RecorreControlesForma(que no es usado)
	''' </summary>
	''' <param name="pcontrol"></param>
	''' <param name="PhgiNavegar"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub InControl(ByRef pcontrol As System.Windows.Forms.Control, ByVal PhgiNavegar As HgiNavegar)
		Dim PhgiText As HgiText
		Dim PhgiCalc As HgiCalc
		Dim PhgimemoText As HgiMemoText
		Dim PhgiCombo As HgiCombo
		Dim PhgiComboMultiple As HgiComboMultiple
		Dim PhgiComboTabla As HgiComboTabla
		Dim pcontrol1 As System.Windows.Forms.Control
		Try
			If pcontrol.Controls.Count > 0 Then
				For Each pcontrol1 In pcontrol.Controls
					InControl(pcontrol1, PhgiNavegar)
				Next
			End If
			If TypeOf pcontrol Is HgiText Then
				PhgiText = pcontrol
				PhgiText.Mdefecto()
				PhgiText.P_HgiNavegar = PhgiNavegar
			End If
			If TypeOf pcontrol Is HgiCalc Then
				PhgiCalc = pcontrol
				PhgiCalc.Mdefecto()
				PhgiCalc.P_HgiNavegar = PhgiNavegar
			End If
			If TypeOf pcontrol Is HgiMemoText Then
				PhgimemoText = pcontrol
				PhgimemoText.Mdefecto()
			End If
			If TypeOf pcontrol Is HgiCombo Then
				PhgiCombo = pcontrol
				PhgiCombo.Mdefecto()
			End If
			If TypeOf pcontrol Is HgiComboTabla Then
				PhgiComboTabla = pcontrol
				'PhgiComboTabla.Mdefecto()
				PhgiComboTabla.TxtClave.P_HgiNavegar = PhgiNavegar
			End If
			If TypeOf pcontrol Is HgiComboMultiple Then
				PhgiComboMultiple = pcontrol
				PhgiComboMultiple.MDefecto()
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' !!! Referencias: RecorreControlesForma(que no es usado) y xFocoControles1(que no es usado)
	''' </summary>
	''' <param name="pcontrol"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub FocoControles1(ByRef pcontrol As Object)
		Dim pcontrol2 As System.Windows.Forms.Control = Nothing
		Dim Tabx As FworkHgi.HgiTab = Nothing
		Dim Pagina As Integer


		Try

			If TypeOf pcontrol2 Is DevExpress.XtraTab.XtraTabPage Then
				Tabx = pcontrol2
				Pagina = Tabx.SelectedTabPageIndex

			End If
			For Each pcontrol2 In pcontrol.Controls
				If Cl_VariablesGlobales.ValidaCampos = True Then
					If TypeOf pcontrol2 Is DevExpress.XtraTab.XtraTabPage Then

						Tabx = pcontrol2.Parent
						Tabx.SelectedTabPage = pcontrol2
						pcontrol2.Focus()

					Else
						If TypeOf pcontrol2 IsNot FworkHgi.HgiCombo And TypeOf pcontrol2 IsNot TextBox Then
							Dim dd = pcontrol2.Name
							pcontrol2.Focus()
						End If


					End If


					If Cl_VariablesGlobales.ValidaCampos = True Then
						If pcontrol2.Controls.Count > 0 Then

							FocoControles1(pcontrol2)
						End If
					Else

					End If


				Else
					'MessageBox.Show(pcontrol2.Name)
					Exit Sub

				End If
			Next
			If TypeOf pcontrol2 Is DevExpress.XtraTab.XtraTabPage Then
				Tabx.SelectedTabPageIndex = Pagina
			End If



		Catch ex As Exception
			'Cl_Funciones.DesplegarError(ex)

		End Try


	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="pcontrol"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub xFocoControles1(ByRef pcontrol As Object)
		Dim pcontrol2 As System.Windows.Forms.Control = Nothing
		Dim Tabx As FworkHgi.HgiTab = Nothing
		Dim Pagina As Integer
		pcontrol2 = pcontrol
		If TypeOf pcontrol2 Is DevExpress.XtraTab.XtraTabPage Then
			Tabx = pcontrol2
			Pagina = Tabx.SelectedTabPageIndex

		End If

		Try
			For Each pcontrol2 In pcontrol.Controls
				If Cl_VariablesGlobales.ValidaCampos = True Then
					If TypeOf pcontrol2 Is DevExpress.XtraTab.XtraTabPage Then

						Tabx = pcontrol2.Parent
						Tabx.SelectedTabPage = pcontrol2
						MessageBox.Show(pcontrol2.Name)
						pcontrol2.Focus()

					Else
						pcontrol2.Focus()
						If Cl_VariablesGlobales.ValidaCampos = False Then
							Exit Sub
						End If
					End If



					If pcontrol2.Controls.Count > 0 Then

						FocoControles1(pcontrol2)
						If Cl_VariablesGlobales.ValidaCampos = False Then
							'    Exit Sub
						End If

					End If


				Else
					'MessageBox.Show(pcontrol2.Name)
					Exit Sub

				End If
			Next
			If TypeOf pcontrol2 Is DevExpress.XtraTab.XtraTabPage Then
				Tabx.SelectedTabPageIndex = Pagina
			End If



		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)

		End Try


	End Sub

	''' <summary>
	''' !!! Referencias: LimpiarControlsForma(que no es usado) y RecorreControlesForma(que no es usado)
	''' </summary>
	''' <param name="pControlX"></param>
	''' <param name="activar"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub LimpiarControles(ByRef pControlX As System.Windows.Forms.Control, ByVal activar As Boolean)

		Dim phgicombotabla As HgiComboTabla
		Dim pHgiText As HgiText
		Dim pHgiCalc As HgiCalc
		Dim pHgiMemoText As HgiMemoText
		Dim PhgiLabel As HgiLabel
		Dim pHgiCombo As HgiCombo
		Dim pHgiComboMultiple As HgiComboMultiple
		Dim pHgiChk As HgiCheck
		Dim pHgiFecha As HgiFecha
		Dim phgiBoton As HgiBoton
		Dim pHgiRG As HgiRadioGrupo
		Dim PHgiGrid As HgiGrid
		Dim PHgiImagen As CtrHgiImagen
		Dim PHgiComboBoxE As DevExpress.XtraEditors.ImageComboBoxEdit
		Dim PHgiLoockup As DevExpress.XtraEditors.LookUpEdit
		Dim pcontrolDet As System.Windows.Forms.Control
		Dim pcontrolDiasWeek As DevExpress.XtraScheduler.UI.WeekDaysCheckEdit
		Dim pcontrolhora As DevExpress.XtraEditors.TimeEdit
		Dim pcontrolspin As DevExpress.XtraEditors.SpinEdit

		Try

			If TypeOf pControlX Is HgiText Then
				pHgiText = pControlX
				pHgiText.Properties.ReadOnly = activar



			ElseIf TypeOf pControlX Is HgiCalc Then
				pHgiCalc = pControlX
				pHgiCalc.Properties.ReadOnly = activar

			ElseIf TypeOf pControlX Is HgiLabel Then
				'pHgilabel = pControlX
				'PhgiLabel.Enabled = Not activar
			ElseIf TypeOf pControlX Is HgiLabel Then
				PhgiLabel = pControlX
				PhgiLabel.Enabled = Not activar

			ElseIf TypeOf pControlX Is HgiCheck Then
				pHgiChk = pControlX
				If pHgiChk.DeshabilitaM = True Then
					If Cl_VariablesGlobales.IdEdicion >= pHgiChk.P_Edicion Then

						pHgiChk.Properties.ReadOnly = activar

					End If
				Else
					pHgiChk.Properties.ReadOnly = False


				End If

				'pHgiChk = pControlX
				'pHgiChk.Properties.ReadOnly = activar

			ElseIf TypeOf pControlX Is HgiFecha Then
				pHgiFecha = pControlX
				pHgiFecha.Properties.ReadOnly = activar

			ElseIf TypeOf pControlX Is HgiComboTabla Then
				phgicombotabla = pControlX
				phgicombotabla.TxtClave.Properties.ReadOnly = activar
				phgicombotabla.CboDatos.Properties.ReadOnly = activar

			ElseIf TypeOf pControlX Is HgiCombo Then
				pHgiCombo = pControlX
				pHgiCombo.Properties.ReadOnly = activar
			ElseIf TypeOf pControlX Is HgiComboMultiple Then
				pHgiComboMultiple = pControlX
				pHgiComboMultiple.Properties.ReadOnly = activar

			ElseIf TypeOf pControlX Is HgiBoton Then
				phgiBoton = pControlX
				phgiBoton.Enabled = Not activar
				If phgiBoton.DeshabilitaM = False Then
					phgiBoton.Enabled = True
					If phgiBoton.P_Edicion > Cl_VariablesGlobales.IdEdicion Then
						phgiBoton.Enabled = False

					End If
				End If


			ElseIf TypeOf pControlX Is HgiRadioGrupo Then
				pHgiRG = pControlX
				If pHgiRG.DeshabilitaM = True Then
					pHgiRG.Properties.ReadOnly = activar
				Else
					pHgiRG.Properties.ReadOnly = False
				End If
			ElseIf TypeOf pControlX Is HgiMemoText Then
				pHgiMemoText = pControlX
				pHgiMemoText.Properties.ReadOnly = activar
			ElseIf TypeOf pControlX Is HgiGrid Then
				PHgiGrid = pControlX
				If PHgiGrid.SoloLectura = False Then
					PHgiGrid.SoloLecturaW = activar
				End If

			ElseIf TypeOf pControlX Is ImageComboBoxEdit Then
				PHgiComboBoxE = pControlX
				PHgiComboBoxE.Properties.ReadOnly = activar

			ElseIf TypeOf pControlX Is LookUpEdit Then
				PHgiLoockup = pControlX
				PHgiLoockup.Properties.ReadOnly = activar

			ElseIf TypeOf pControlX Is DevExpress.XtraScheduler.UI.WeekDaysCheckEdit Then
				pcontrolDiasWeek = pControlX
				pcontrolDiasWeek.Enabled = Not activar

			ElseIf TypeOf pControlX Is DevExpress.XtraEditors.TimeEdit Then
				pcontrolhora = pControlX
				pcontrolhora.Properties.ReadOnly = activar

			ElseIf TypeOf pControlX Is DevExpress.XtraEditors.SpinEdit Then
				pcontrolspin = pControlX
				pcontrolspin.Properties.ReadOnly = activar

			ElseIf TypeOf pControlX Is CtrHgiImagen Then
				PHgiImagen = pControlX
				PHgiImagen.CmdCargarImagen.Enabled = Not activar
				PHgiImagen.CmdEliminarImagen.Enabled = Not activar


			ElseIf TypeOf pControlX Is DevExpress.XtraEditors.CheckEdit Then
			ElseIf TypeOf pControlX Is DevExpress.XtraEditors.LabelControl Then
			ElseIf TypeOf pControlX Is Label Then

			Else

				'MessageBox.Show(pControlX.Name)

				For Each pcontrolDet In pControlX.Controls
					Try


						LimpiarControles(pcontrolDet, activar)
					Catch ex As Exception

					End Try
				Next

			End If


			'ElseIf TypeOf pcontrol Is DataGrid Then
			' CType(pcontrol, System.Windows.Forms.DataGrid).DataSource = Nothing
			'End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="pcontrol"></param>
	''' <param name="PAccion">1=Habilitar, 2= SoloLectura</param>
	''' <param name="PActivar"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub HabilitaControl(ByRef pcontrol As System.Windows.Forms.Control, ByVal PAccion As Byte, ByVal PActivar As Boolean)
		Dim phgicombotabla As HgiComboTabla
		Dim pHgiText As HgiText
		Dim pHgiCombo As HgiCombo
		Dim PHgiFecha As HgiFecha
		Dim PHgiGrid As HgiGrid
		Dim PHgiMemo As HgiMemoText
		Dim PHgiBoton As HgiBoton
		Dim PHgiMultiple As HgiComboMultiple
		Dim PHgiGroup As HgiGroup

		If TypeOf pcontrol Is HgiText Then
			pHgiText = pcontrol
			Select Case PAccion
				Case 1
					pHgiText.Enabled = PActivar


				Case 2
					pHgiText.Properties.ReadOnly = Not PActivar


			End Select



		ElseIf TypeOf pcontrol Is HgiComboTabla Then
			phgicombotabla = pcontrol
			'phgicombotabla.Enabled = PActivar
			Select Case PAccion
				Case 1
					phgicombotabla.Enabled = PActivar
				Case 2
					phgicombotabla.TxtClave.Properties.ReadOnly = Not PActivar
					phgicombotabla.CboDatos.Properties.ReadOnly = Not PActivar
			End Select


		ElseIf TypeOf pcontrol Is HgiCombo Then
			pHgiCombo = pcontrol
			'pHgiCombo.Enabled = PActivar
			Select Case PAccion
				Case 1
					pHgiCombo.Enabled = PActivar
				Case 2
					pHgiCombo.Properties.ReadOnly = Not PActivar
			End Select

		ElseIf TypeOf pcontrol Is HgiFecha Then
			PHgiFecha = pcontrol
			'pHgiCombo.Enabled = PActivar
			Select Case PAccion
				Case 1
					PHgiFecha.Enabled = PActivar
				Case 2
					PHgiFecha.Properties.ReadOnly = Not PActivar
			End Select

		ElseIf TypeOf pcontrol Is HgiGrid Then
			PHgiGrid = pcontrol
			Select Case PAccion
				Case 1
					PHgiGrid.Enabled = PActivar
				Case 2
					'PHgiGrid1.GridView1.OptionsBehavior.Editable = PActivar
					PHgiGrid.SoloLecturaW = Not PActivar
			End Select
		ElseIf TypeOf pcontrol Is HgiMemoText Then
			PHgiMemo = pcontrol
			Select Case PAccion
				Case 1
					PHgiMemo.Enabled = PActivar
				Case 2
					PHgiMemo.Properties.ReadOnly = Not PActivar
			End Select
		ElseIf TypeOf pcontrol Is HgiBoton Then
			PHgiBoton = pcontrol


			Select Case PAccion
				Case 1
					PHgiBoton.Enabled = PActivar
				Case 2
					PHgiBoton.Enabled = PActivar
			End Select
			If PActivar Then
				PHgiBoton.EvaluarEdicion()
			End If
		ElseIf TypeOf pcontrol Is HgiComboMultiple Then
			PHgiMultiple = pcontrol

			Select Case PAccion
				Case 1
					PHgiMultiple.Enabled = PActivar
				Case 2
					PHgiMultiple.Properties.ReadOnly = Not PActivar
			End Select
		ElseIf TypeOf pcontrol Is HgiGroup Then
			PHgiGroup = pcontrol

			Select Case PAccion
				Case 1
					PHgiGroup.Enabled = PActivar
				Case 2
					PHgiGroup.Enabled = PActivar
			End Select

		ElseIf TypeOf pcontrol Is DataGrid Then
			CType(pcontrol, System.Windows.Forms.DataGrid).DataSource = Nothing
		End If

	End Sub

	''' <summary>
	''' !!! Resaltar el enfoque de un campo
	''' </summary>
	''' <param name="Texto"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub ResaltarEnfoque(ByVal Texto As System.Windows.Forms.TextBox)
		Texto.SelectionStart = 0
		Texto.SelectionLength = Len(Texto.Text)
	End Sub


	''' <summary>
	''' Cambia el color de los controles
	''' </summary>
	''' <param name="frmLimpiar">Formulario</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    CambiarColoresForma
	''' </see></remarks>
	Public Shared Sub ColoresForma(ByRef frmLimpiar As System.Windows.Forms.Form)
		Dim txtLimpiar As System.Windows.Forms.Control
		For Each txtLimpiar In frmLimpiar.Controls
			CambiarColoresForma(txtLimpiar)
		Next txtLimpiar
	End Sub

	''' <summary>
	''' Limpia los controles de una coleccion de controles
	''' </summary>
	''' <param name="pcontrol">Control TextBox, ListBox, etc</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    CambiarColoresControles
	'''    CambiarColoresForma
	''' </see></remarks>
	Private Shared Sub CambiarColoresForma(ByRef pcontrol As System.Windows.Forms.Control)
		Dim pcontrol2 As System.Windows.Forms.Control
		CambiarColoresControles(pcontrol)
		For Each pcontrol2 In pcontrol.Controls
			If pcontrol2.Controls.Count > 0 Then
				CambiarColoresForma(pcontrol2)
			Else

				CambiarColoresControles(pcontrol2)
			End If
		Next
	End Sub

	''' <summary>
	''' Limpia los controles de una coleccion de controles según el tipo de control
	''' </summary>
	''' <param name="pcontrol">Control</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Private Shared Sub CambiarColoresControles(ByRef pcontrol As System.Windows.Forms.Control)
		Dim Panel As Dna2.Forms.AlphaGradientPanel

		Dim ColorFondo1 As New Dna2.Forms.ColorWithAlpha
		ColorFondo1.Alpha = 255
		ColorFondo1.Color = Cl_VariablesGlobales.ColorFondo1

		Dim ColorFondo2 As New Dna2.Forms.ColorWithAlpha
		ColorFondo2.Alpha = 255
		ColorFondo2.Color = Cl_VariablesGlobales.ColorFondo2

		If TypeOf pcontrol Is Dna2.Forms.AlphaGradientPanel Then
			Panel = pcontrol
			Panel.Colors.Add(ColorFondo1)
			Panel.Colors.Add(ColorFondo2)
			Panel.Corners = Dna2.Forms.Corner.None
		End If
	End Sub

	''' <summary>
	''' Asigna ancho y alto a un control HgiGrid
	''' </summary>
	''' <param name="DgrDetalle">Detalle</param>
	''' <param name="PintAnchoMin">Ancho mínimo</param>
	''' <param name="PintAnchoMax">Ancho máximo</param>
	''' <param name="PintLineas">Líneas</param>
	''' <relation>Utilidades</relation>
	''' <remarks></remarks>
	Public Shared Sub XAltoAnchoGrid(ByRef DgrDetalle As HgiGrid, ByVal PintAnchoMin As Integer, ByVal PintAnchoMax As Integer, ByVal PintLineas As Byte)
		Dim j As Byte
		Dim AnchoEnc As Integer = 0
		Dim AnchoGrupo As Integer = 0
		Dim AnchoTotal As Integer = 0
		Dim AnchoTitulo As Integer = 0
		Dim AnchoNavega As Integer = 0
		Dim AnchoFila As Double = 0
		Dim PintAncho As Integer
		With DgrDetalle.GridView1
			Try
				For j = 0 To .Columns.Count - 1
					If .Columns(j).Visible = True Then
						PintAncho = PintAncho + .Columns(j).Width()
					End If
				Next
			Catch ex As Exception

			End Try

			If .RowCount > 100000 Then
				.IndicatorWidth = 45
			ElseIf .RowCount > 10000 Then
				.IndicatorWidth = 40
			ElseIf .RowCount > 1000 Then
				.IndicatorWidth = 35
			Else
				.IndicatorWidth = 30
			End If




			'PintAncho1 = PintAncho1 + 52
			PintAncho = PintAncho + 22 + .IndicatorWidth
			If PintAncho > PintAnchoMax Then
				PintAncho = PintAnchoMax
			End If
			If PintAnchoMax = PintAnchoMin Then
				PintAnchoMin = 0

			End If

			If PintAncho < PintAnchoMin Then
				PintAncho = PintAnchoMin
			End If
			DgrDetalle.Width = PintAncho
			.HorzScrollVisibility = DevExpress.XtraGrid.Views.Base.ScrollVisibility.Auto
			If .OptionsView.ShowColumnHeaders = True Then
				AnchoEnc = 19
				AnchoEnc = 20
			End If
			If .OptionsView.ShowGroupPanel = True Then
				AnchoGrupo = 31
			End If
			If .OptionsView.ShowFooter = True Then
				AnchoTotal = 25
			End If
			If .OptionsView.ShowViewCaption = True Then
				AnchoTitulo = 25
			End If
			If DgrDetalle.UseEmbeddedNavigator = True Then
				AnchoNavega = 20
			End If
			AnchoFila = 18
			DgrDetalle.Height = AnchoEnc + AnchoGrupo + AnchoTotal + AnchoNavega + AnchoTitulo + (AnchoFila * PintLineas) + 1

		End With
	End Sub

	''' <summary>
	''' !!! Método que devuelve el nombre del campo enviado y su valor
	''' </summary>
	''' <param name="pcontrol">Control de win forms</param>
	''' <param name="vcontrol">Variable por ref del vcontrol</param>
	''' <relation></relation>
	''' <returns>nombre del campo</returns>
	''' <remarks>Juan Carlos Cardona 13/07/2009</remarks>
	Public Shared Function NombreCampoActivo(ByRef pcontrol As System.Windows.Forms.Control, ByRef vcontrol As String, ByRef descampo As String, ByRef TipoCampo As String) As String
		Dim ncampo As String = ""
		Dim controlhgiCombo As HgiComboTabla
		Dim ControlHgiTextBox As HgiText

		'Si es un hgi combo
		If TypeOf pcontrol Is HgiComboTabla Then
			controlhgiCombo = pcontrol

		End If

		'Si es un hgi text bix
		If TypeOf pcontrol Is HgiText Then
			ControlHgiTextBox = pcontrol
			TipoCampo = "Let_Num"
		End If

		If pcontrol.DataBindings.Count > 0 Then
			ncampo = pcontrol.DataBindings.Item(0).BindingMemberInfo.BindingField
			descampo = pcontrol.AccessibleDescription
			vcontrol = pcontrol.Text
		Else
			ncampo = ""
			descampo = ""
			vcontrol = ""
			TipoCampo = "Let_Num"
		End If
		Return ncampo
	End Function

	''' <summary>
	''' Da formato a un HgiGrid
	''' </summary>
	''' <param name="DgrDetalle">HgiGrid</param>
	''' <param name="BolMaestro">True o False</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_Funciones
	''' </see></remarks>
	Public Shared Sub XFormatogrid(ByRef DgrDetalle As HgiGrid, ByVal BolMaestro As Boolean)
		Try
			With DgrDetalle.GridView1
				Dim j As Integer
				Dim PstrCampo As String
				Dim PIntAncho As Integer
				Dim PstrFormato As String
				Dim PIntAlin As Integer
				Dim Pdes As String

				If BolMaestro = True Then
					'.GroupFooterShowMode = DevExpress.XtraGrid.Views.Grid.GroupFooterShowMode.Hidden
					.OptionsView.ShowFooter = False
					DgrDetalle.SoloLectura = False
					.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False
					'DgrDetalle.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True
					.OptionsBehavior.Editable = False

					'AltoAnchoGrid(DgrDetalle, 390, 390, 4)
				End If

				For j = 0 To .Columns.Count - 1
					Try


						PstrCampo = .Columns(j).FieldName

						PstrFormato = ""
						PIntAncho = 0
						PIntAlin = 0
						Pdes = ""
						If .Columns(j).Visible = True Then
							Cl_Funciones.DatosCampo(PstrCampo, PIntAncho, PstrFormato, PIntAlin, "", Pdes)
							If Len(PstrCampo) > 0 Then
								'                    .Columns(j).Caption = PstrCampo
								If PIntAncho > 0 Then
									.Columns(j).Width = PIntAncho
								End If
								'1 Numero
								'2 Texto
								'3 Fecha
								'4 Boleano
								Dim Ptipo As Byte = 0
								Select Case .Columns(j).ColumnType.FullName
									Case "System.String"
										Ptipo = 2
									Case "System.Int16"
										Ptipo = 0
									Case "System.Int32"
										Ptipo = 0
									Case "System.Single"
										Ptipo = 1
									Case "System.Double"
										Ptipo = 1
									Case "System.Double"
										Ptipo = 1

									Case "System.Decimal"
										Ptipo = 1
									Case "System.DateTime"
										Ptipo = 3
									Case "System.Boolean"
										Ptipo = 4
									Case "System.Byte[]"
									Case "System.Object"

									Case Else

										'MsgBox(.Columns(j).ColumnType.FullName())


								End Select
								If Len(PstrFormato) > 0 Then
									.Columns(j).DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom
									.Columns(j).DisplayFormat.FormatString = PstrFormato

								Else
									Select Case Ptipo
										Case 0
											.Columns(j).DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
											.Columns(j).AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
											.Columns(j).DisplayFormat.FormatString = ""
										Case 1
											.Columns(j).DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
											.Columns(j).DisplayFormat.FormatString = Cl_VariablesGlobales.RePFormatoValorTot.DisplayFormat.FormatString
											.Columns(j).AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
										Case 2
											.Columns(j).AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
										Case 3
											'.Columns(j).DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom
											'.Columns(j).DisplayFormat.FormatString = "d"

									End Select


								End If
								PstrCampo = PstrCampo
								If Len(Pdes) > 0 Then
									.Columns(j).ToolTip = Pdes
								End If
							End If


						End If
					Catch ex As Exception
						'Cl_Funciones.DesplegarError(ex)
					End Try
				Next


			End With

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="dgrdetalle"></param>
	''' <param name="e"></param>
	''' <param name="PintCol"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function XValidaTeclaGrid(ByRef dgrdetalle As HgiGrid, ByVal e As System.Windows.Forms.KeyEventArgs, ByVal PintCol As Integer) As Boolean

	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Grid"></param>
	''' <param name="PstrColumna"></param>
	''' <param name="PTipo">1=Suma, 2= Cuenta</param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub XPonerTotalGrid(ByVal Grid As HgiGrid, ByVal PstrColumna As String, ByVal PTipo As Byte)
		Dim SumaGrupo As GridGroupSummaryItemCollection
		SumaGrupo = New GridGroupSummaryItemCollection(Grid.GridView1)
		Dim ColTotal As Columns.GridColumn
		Dim PstrFormato As String = "{0:#,###}"
		'    MessageBox.Show(Grid.GridView1.Columns(PstrColumna).DisplayFormat.FormatString)
		Select Case Grid.GridView1.Columns(PstrColumna).DisplayFormat.FormatString
			Case "P"
				PstrFormato = "{0:0.0%}"
			Case "n", "n0"
				PstrFormato = "{0:#,###}"
			Case Else
				PstrFormato = "{0:#,###.00}"
		End Select
		ColTotal = Grid.GridView1.Columns(PstrColumna)
		Select Case PTipo
			Case 1
				ColTotal.SummaryItem.SummaryType = SummaryItemType.Sum
			Case 2
				ColTotal.SummaryItem.SummaryType = SummaryItemType.Count
				PstrFormato = "{0:#,###}"
			Case 3
				ColTotal.SummaryItem.SummaryType = SummaryItemType.Average

		End Select


		'ColTotal.SummaryItem.DisplayFormat = "{0:#,###}"
		ColTotal.SummaryItem.DisplayFormat = PstrFormato

		'SumaGrupo.Add(SummaryItemType.Sum, ColTotal.FieldName, ColTotal, "{0:#,###}")
		SumaGrupo.Add(SummaryItemType.Sum, ColTotal.FieldName, ColTotal, PstrFormato)
		Grid.GridView1.GroupSummary.Assign(SumaGrupo)
		Grid.GridView1.OptionsView.ShowFooter = True
	End Sub

	''' <summary>
	''' !!! Coloca totales a un gridcontrol
	''' </summary>
	''' <param name="Grid"></param>
	''' <param name="PstrColumna"></param>
	''' <param name="PTipo"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub XPonerTotalGrid2(ByVal Grid As DevExpress.XtraGrid.Views.Grid.GridView, ByVal PstrColumna As String, ByVal PTipo As Byte)
		Dim SumaGrupo As GridGroupSummaryItemCollection
		SumaGrupo = New GridGroupSummaryItemCollection(Grid)
		Dim ColTotal As Columns.GridColumn
		Dim PstrFormato As String = "{0:#,###}"
		'    MessageBox.Show(Grid.GridView1.Columns(PstrColumna).DisplayFormat.FormatString)
		Select Case Grid.Columns(PstrColumna).DisplayFormat.FormatString
			Case "P"
				PstrFormato = "{0:0.0%}"
			Case "n"
				PstrFormato = "{0:#,###}"
		End Select
		ColTotal = Grid.Columns(PstrColumna)
		Select Case PTipo
			Case 1
				ColTotal.SummaryItem.SummaryType = SummaryItemType.Sum
			Case 2
				ColTotal.SummaryItem.SummaryType = SummaryItemType.Count
				PstrFormato = "{0:#,###}"
			Case 3
				ColTotal.SummaryItem.SummaryType = SummaryItemType.Average

		End Select


		'ColTotal.SummaryItem.DisplayFormat = "{0:#,###}"
		ColTotal.SummaryItem.DisplayFormat = PstrFormato

		'SumaGrupo.Add(SummaryItemType.Sum, ColTotal.FieldName, ColTotal, "{0:#,###}")
		SumaGrupo.Add(SummaryItemType.Sum, ColTotal.FieldName, ColTotal, PstrFormato)
		Grid.GroupSummary.Assign(SumaGrupo)
		Grid.OptionsView.ShowFooter = True
	End Sub

	''' <summary>
	''' ???
	''' </summary>
	''' <param name="PTitulo">Título</param>
	''' <param name="Popciones">True o False</param>
	''' <param name="PCond1">True o False</param>
	''' <param name="PCond2">True o False</param>
	''' <param name="PTCond1A">Condición</param>
	''' <param name="PTCond2">Condición</param>
	''' <param name="pdesde">Valor desde</param>
	''' <param name="pHasta">Valor hasta</param>
	''' <param name="pEstado">True o False</param>
	''' <param name="pTipoFormato">Tipo formato</param>
	''' <param name="pDestino">Destino</param>
	''' <param name="pformato">Formato</param>
	''' <param name="pSolicitarImp">True o False</param>
	''' <param name="pRuta">Ruta</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    FrmImpLote
	''' </see></remarks>
	Public Shared Sub RangoImpresionLote(ByVal PTitulo As String, ByVal Popciones As Boolean, ByRef PCond1 As Boolean, ByRef PCond2 As Boolean, ByVal PTCond1A As String, ByVal PTCond2 As String, ByRef pdesde As Integer, ByRef pHasta As Integer, ByRef pEstado As Boolean, ByRef pTipoFormato As Integer, ByRef pDestino As Integer, ByRef pformato As Integer, ByRef pSolicitarImp As Boolean, ByRef pRuta As String, ByRef PCond3 As Boolean, ByVal PTCond3 As String, Optional ByRef pEnvAnexo As Boolean = False, Optional ByVal transaccion As String = "")
		Dim frm As New FrmImpLote(PTitulo, Popciones, PCond1, PTCond1A, PCond2, PTCond2, pdesde, pHasta, pEstado, pTipoFormato, pDestino, pformato, pSolicitarImp, pRuta, PCond3, PTCond3, pEnvAnexo, transaccion)
		Dim resp As DialogResult = frm.ShowDialog
		If resp = DialogResult.OK Then
			pdesde = frm.Desde
			pHasta = frm.Hasta
			pEstado = frm.Estado

			pTipoFormato = frm.TipoFormato
			pDestino = frm.Destino
			pformato = frm.Formato
			pSolicitarImp = frm.SolicitarImp
			pEnvAnexo = frm.EnvAnexo
			pRuta = frm.Ruta
			PCond1 = frm.ChkOpcion1.Checked
			PCond2 = frm.ChkOpcion2.Checked
			PCond3 = frm.ChkOpcion3.Checked
		Else
			pdesde = frm.Desde
			pHasta = frm.Hasta
			pEstado = frm.Estado
			pTipoFormato = frm.TipoFormato
			pDestino = frm.Destino
			pformato = frm.Formato
			pSolicitarImp = frm.SolicitarImp
			pEnvAnexo = frm.EnvAnexo
			If (pSolicitarImp = True) Then
				pRuta = String.Format("{0}\FacturaElectronica", frm.Ruta)
			Else
				pRuta = frm.Ruta
			End If
			PCond1 = frm.ChkOpcion1.Checked
			PCond2 = frm.ChkOpcion2.Checked
			PCond3 = frm.ChkOpcion3.Checked
		End If
	End Sub
	Public Shared Function SelCaja(ByRef PCaja As String, ByRef PUsuario As String, ByRef PTurno As Integer, Optional ByRef PTransaccion As String = "", Optional ByRef PStrEstablecimiento As String = "0") As Boolean
		'Dim frm As New FrmImpLote(PTitulo, Popciones, PCond1, PTCond1A, PCond2, PTCond2, pdesde, pHasta, pEstado, pTipoFormato, pDestino, pformato, pSolicitarImp, pRuta)
		Dim frm As New FrmSeleccionarCaja(2)
		Dim resp As DialogResult = frm.ShowDialog
		If resp = DialogResult.OK Then
			PCaja = frm.SCaja
			PUsuario = frm.SUsuario
			PTransaccion = frm.STransaccion
			PStrEstablecimiento = frm.SEstablecimiento
			If PCaja = "" Or PUsuario = "" Then
				Return False
				Exit Function
			End If
			PTurno = frm.STurno
			Return True

		End If
		Return False
	End Function

	''' <summary>
	''' Carga un documento
	''' </summary>
	''' <param name="PTransaccion">Transacción</param>
	''' <param name="PDocumento">Documento</param>
	''' <param name="ptipo">Byte 1, 2, 3 o 4</param>
	''' <param name="PTitulo">Título</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    FrmSeleccionDocumento
	''' </see></remarks>
	Public Shared Sub CargarDocumento(ByRef PTransaccion As String, ByRef PDocumento As Long, ByVal ptipo As Byte, ByVal PTitulo As String)
		Dim frm As New FrmSeleccionDocumento(PTransaccion, PDocumento, ptipo)
		'Dim frm As New FrmSeleccionDocumentos(PTransaccion, PDocumento, PDocumento, ptipo)
		frm.LblTitulo.Text = PTitulo
		Dim resp As DialogResult = frm.ShowDialog
		If resp = DialogResult.OK Then
			PTransaccion = frm.Transaccion
			PDocumento = frm.Documento

		Else
			PTransaccion = frm.Transaccion
			PDocumento = frm.Documento


		End If
	End Sub

	''' <summary>
	''' Carga una tabla
	''' </summary>
	''' <param name="PTabla">Tabla</param>
	''' <param name="PClave">Clave</param>
	''' <param name="PTitulo">Título</param>
	''' <param name="PTabla2">(Opcional) Segunda Tabla</param>
	''' <param name="PClave2">(Opcional) Segunada Clave</param>
	''' <param name="PMostrar">(Opcional) Muestra el campo de la segunda tabla</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    FrmSeleccionTabla
	''' </see></remarks>
	Public Shared Sub CargarTabla(ByVal PTabla As String, ByRef PClave As String, ByVal PTitulo As String, Optional ByVal PTabla2 As String = "", Optional ByRef PClave2 As String = "", Optional PMostrar As Boolean = False)
		Dim frm As New FrmSeleccionTabla(PTabla, PClave, PTabla2, PClave2, PMostrar)
		frm.LabelControl3.Text = PTitulo
		Dim resp As DialogResult = frm.ShowDialog
		If resp = DialogResult.OK Then
			PClave = frm.Clave
			PClave2 = frm.Clave2

		Else
			PClave = frm.Clave
			PClave2 = frm.Clave2
		End If
	End Sub

	''' <summary>
	''' !!! Despliega una alerta en la parte inferior de la pantalla
	''' </summary>
	''' <param name="Alerta"></param>
	''' <param name="Tipo"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub DesplegarAlerta(ByRef Alerta As AlertControl, ByVal Tipo As Integer)
		Dim cmd As New Cl_EjecutarSQL
		Dim sql As String = ""
		Dim Mensaje As String = ""
		Dim dt As DataTable
		Dim i As Integer
		Dim idcita As String
		Select Case Tipo
			'Citas  
			Case 1
				Select Case Cl_VariablesGlobales.IdAplicativo
					Case 1
						sql = "Select" & vbCrLf
						sql += "TblTerceros.StrNombre as Tercero" & vbCrLf
						sql += ",TblOportunidades.Nombre as Oportunidad" & vbCrLf
						sql += ",TblActividades.StrDescripcion as Actividad" & vbCrLf
						sql += ",TblCitas.IdCita" & vbCrLf
						sql += ",TblCitas.DatInicio as FInicio" & vbCrLf
						sql += ",TblCitas.DatFinal as FFin" & vbCrLf
						sql += ",TblCitas.StrObservaciones as Obs" & vbCrLf
						sql += "From TblCitas" & vbCrLf
						sql += "left join TblTerceros on TblTerceros.StrIdTercero = TblCitas.StrTercero" & vbCrLf
						sql += "left join TblOportunidades on TblOportunidades.IdOportunidad = TblCitas.Oportunidad" & vbCrLf
						sql += "Left join TblActividades on TblActividades.StrIdActividad = TblCitas.StrActividad" & vbCrLf
						sql += "Where" & vbCrLf
						sql += "StrUsuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
						sql += "and DATEDIFF(n,GETDATE(),datinicio)<=" & Cl_VariablesGlobales.TiempoRecordarCitas & vbCrLf
						sql += "and getdate() <= datinicio" & vbCrLf
						sql += "and TblCitas.BitVolverRecordar=1"
						sql += "and TblCitas.BitAgendar = 1 "
						sql += "union 
                                Select
                                TblTerceros.StrNombre as Tercero
                                ,TblOportunidades.Nombre as Oportunidad
                                ,TblActividades.StrDescripcion as Actividad
                                ,TblCitas.IdCita
                                ,TblCitas.DatInicio as FInicio
                                ,TblCitas.DatFinal as FFin
                                ,TblCitas.StrObservaciones as Obs

                                From TblCitas
                                left join TblTerceros on TblTerceros.StrIdTercero = TblCitas.StrTercero
                                left join TblOportunidades on TblOportunidades.IdOportunidad = TblCitas.Oportunidad
                                Left join TblActividades on TblActividades.StrIdActividad = TblCitas.StrActividad
                                Where " & vbCrLf
						sql += "StrUsuario='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
						sql += "and DATEDIFF(n,GETDATE(),datinicio)<=" & Cl_VariablesGlobales.TiempoRecordarCitas & vbCrLf
						sql += "and TblCitas.BitVolverRecordar=1"
						sql += "and TblCitas.BitAgendar =0 "




					Case Else
						sql = ""
				End Select

				dt = cmd.SelectSql(sql)

				If dt.Rows.Count > 0 Then
					For i = 0 To dt.Rows.Count - 1
						Mensaje = "Tercero: " & dt.Rows(i)("Tercero").ToString & vbCrLf
						Mensaje += "Oportunidad: " & dt.Rows(i)("Oportunidad").ToString & vbCrLf
						Mensaje += "Actividad: " & dt.Rows(i)("Actividad").ToString & vbCrLf
						Mensaje += "Fecha Ini: " & dt.Rows(i)("FInicio").ToString & vbCrLf
						Mensaje += "Fecha Fin: " & dt.Rows(i)("FFin").ToString & vbCrLf
						Mensaje += "Detalle: " & vbCrLf & dt.Rows(i)("Obs").ToString & vbCrLf
						idcita = dt.Rows(i)("idcita")
						Alerta.Show(Cl_VariablesGlobales.FormaPpal, "Cita", Mensaje, Mensaje, My.Resources.hgiAlarma, idcita)
					Next
				End If
		End Select
	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PFuenteNom"></param>
	''' <param name="PFuenteTam"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub AplicarFuente(ByRef PFuenteNom As String, ByRef PFuenteTam As String)

		Dim FuenteNom As String
		Dim FuenteTam As Single
		Dim FontDialog1 As New FontDialog


		FuenteNom = PFuenteNom
		FuenteTam = CType(PFuenteTam, Single)
		If FuenteTam = 0 Then
			FuenteTam = 8

		End If

		Try
			Dim Fuente As New System.Drawing.Font(FuenteNom, FuenteTam)
			With FontDialog1
				'.Flags = cdlCFBoth
				'Dlg1.Flags = cdlCFPrinterFonts
				.Font = Fuente
				FontDialog1.ShowDialog()
				Fuente = .Font
				PFuenteNom = Fuente.Name
				PFuenteTam = CType(Fuente.Size, String)
			End With
		Catch ex As Exception
		End Try
	End Sub

	''' <summary>
	''' Constructor de la clase Cl_FuncionesForms
	''' </summary>
	''' <param name="PForma">Form</param>
	''' <relation>Negocio</relation>
	''' <remarks></remarks>
	Public Sub New(PForma As Form)
		Forma = PForma
	End Sub

	Public Shared Sub MostrarContraseña(ByVal PBoton As SimpleButton, ByVal PCampo1 As HgiText, Optional ByVal PCampo2 As HgiText = Nothing)
		If PCampo1.Properties.PasswordChar = "*" Then
			PCampo1.Properties.PasswordChar = Nothing
			PBoton.SuperTip = Cl_Versiones.GetHgiSuperToolTip("", "Ocultar Clave")
			PBoton.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Flat
			PBoton.Appearance.BorderColor = Color.Black

			If PCampo2 IsNot Nothing Then
				PCampo2.Properties.PasswordChar = Nothing
			End If
		Else
			PCampo1.Properties.PasswordChar = CType("*", Char)
			PBoton.SuperTip = Cl_Versiones.GetHgiSuperToolTip("", "Mostrar Clave")
			PBoton.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
			PBoton.Appearance.BorderColor = Color.Transparent

			If PCampo2 IsNot Nothing Then
				PCampo2.Properties.PasswordChar = CType("*", Char)
			End If
		End If
	End Sub
End Class
