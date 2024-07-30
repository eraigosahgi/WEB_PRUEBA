Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.Utils
Imports DevExpress.Data
Imports DevExpress.XtraGrid
Imports DevExpress.XtraEditors
Imports System.Threading



Public Class HgiGrid
	Inherits DevExpress.XtraGrid.GridControl
	Public Event CambiaColumna(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs)
	Public Event CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs)
	Public Event NuevaFila(ByVal sender As Object)
	Public Event TeclaFuncion(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
	Public Event TeclaEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
	Public Event ValidatingEditor(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs)
	Public Event ValidateRow(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs)
	Public Event Ordenar(ByVal Campo As String, ByVal Asc As Byte)
	'Public Event ActualizaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs)
	Public Event ActualizaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.RowObjectEventArgs)
	Public Event EliminaFila(ByVal sender As Object, ByVal e As RowDeletedEventArgs)
	'GridView1_CustomRowCellEdit(sender As Object, e As CustomRowCellEditEventArgs) Handles GridView1.CustomRowCellEdit
	Public Event PersonalizaCelda(ByVal sender As Object, ByVal e As CustomRowCellEditEventArgs)
	Event MostrarMaestro(ByVal sender As Object, ByVal e As KeyEventArgs)
	'sender As Object, e As RowDeletedEventArgs
	Public Event Guardar(ByVal sender As Object)
	Public Event Actualizar(ByVal sender As Object)
	Public Event Salir(ByVal sender As Object)
	Public Event Recalcula(ByVal sender As Object)
	Public Event CambiaRegistros(ByVal sender As Object)
	Public Event RowStyle(sender As Object, e As DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs)
	Dim _AutoGuardar As Boolean
	Dim _SoloLectura As Boolean
	Dim _SoloLecturaW As Boolean
	Dim _ValidaCeros As Boolean = True
	Dim _MuestraTitulo As Boolean
	Dim _TeclaMaestro As Boolean = False
	Dim _MuestraGrupo As Boolean
	Dim _CamposAnt As Boolean = True
	Dim _Defecto As Boolean = True
	Dim _Adicionar As Boolean = True
	Private _Edicion As Integer = 1
	Friend WithEvents GridView2 As DevExpress.XtraGrid.Views.Grid.GridView
	Dim _Titulo As String
	Public Event CambiaFormatoCelda(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs)
	Dim ColumnasAnt(52) As String
	Dim CampoClave1 As String = ""
	Dim CampoClave2 As String = ""
	Dim FilaActual As Integer
	Public ActualizoColumna As Boolean = False
	Public Valido As Boolean = False
	Public ListaValidacion As String()

	Dim SumaGrupo As GridGroupSummaryItemCollection
	Public editar, ingresar, eliminar, anular, imprimir, gestionar As Boolean
	Public eventoKeydown As Boolean = True
	'Dim CampoActual As String
	Public Property P_Edicion() As Integer
		Get
			Return _Edicion
		End Get
		Set(ByVal Value As Integer)
			_Edicion = Value
			EvaluarEdicion()

		End Set
	End Property

	Public Overridable Property AutoGuardar() As Boolean
		Get
			Return _AutoGuardar
		End Get
		Set(ByVal value As Boolean)
			_AutoGuardar = value
		End Set
	End Property
	Public Overridable Property SoloLectura() As Boolean
		Get
			'Me.GridView1.OptionsBehavior.Editable = Not _SoloLectura1

			Return _SoloLectura


		End Get
		Set(ByVal value As Boolean)
			_SoloLectura = value
			Me.GridView1.OptionsBehavior.Editable = Not _SoloLectura
			If _SoloLectura = True Then
				Me.GridView1.Appearance.OddRow.BackColor = Cl_VariablesGlobales.ColorFSoloLectura

			End If
		End Set
	End Property
	Public Overridable Property SoloLecturaW() As Boolean
		Get
			If Me.SoloLectura = False Then
				Me.GridView1.OptionsBehavior.Editable = Not _SoloLecturaW
			End If

			Return _SoloLecturaW


		End Get
		Set(ByVal value As Boolean)
			_SoloLecturaW = value
			If Me.SoloLectura = False Then
				Me.GridView1.OptionsBehavior.Editable = Not _SoloLecturaW
			End If

			If _SoloLecturaW = True Then
				Me.GridView1.Appearance.OddRow.BackColor = Cl_VariablesGlobales.ColorFSoloLectura
			Else
				Me.GridView1.Appearance.OddRow.BackColor = System.Drawing.Color.WhiteSmoke
			End If
		End Set
	End Property
	Public Overridable Property Adicionar() As Boolean
		Get
			Return _Adicionar
		End Get
		Set(ByVal value As Boolean)
			_Adicionar = value

		End Set
	End Property
	Public Overridable Property ValidaCeros() As Boolean
		Get
			Return _ValidaCeros
		End Get
		Set(ByVal value As Boolean)
			_ValidaCeros = value
		End Set
	End Property
	Public Overridable Property CamposAnt() As Boolean
		Get
			Return _CamposAnt
		End Get
		Set(ByVal value As Boolean)
			_CamposAnt = value
		End Set
	End Property
	Public Overridable Property MuestraTitulo() As Boolean
		Get
			Me.GridView1.OptionsView.ShowViewCaption = _MuestraTitulo
			Return _MuestraTitulo
		End Get
		Set(ByVal value As Boolean)
			_MuestraTitulo = value
			Me.GridView1.OptionsView.ShowViewCaption = _MuestraTitulo
		End Set
	End Property
	Public Overridable Property TeclaMaestro() As Boolean
		Get
			Return _TeclaMaestro
		End Get
		Set(ByVal value As Boolean)
			_TeclaMaestro = value

		End Set
	End Property
	Public Overridable Property Defecto() As Boolean
		Get
			Return _Defecto
		End Get
		Set(ByVal value As Boolean)
			_Defecto = value


		End Set
	End Property

	Public Overridable Property MuestraGrupo() As Boolean
		Get
			Me.GridView1.OptionsView.ShowGroupPanel = _MuestraGrupo
			Return _MuestraGrupo
		End Get
		Set(ByVal value As Boolean)
			_MuestraGrupo = value
			Me.GridView1.OptionsView.ShowGroupPanel = _MuestraGrupo

			'Me.LookAndFeel.SkinName = "DevExpress Style"
			'Me.LookAndFeel.UseDefaultLookAndFeel = True
			'Me.LookAndFeel.UseWindowsXPTheme = False
			'Me.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.UltraFlat

			'DevExpress.LookAndFeel.UserLookAndFeel.Default.SkinName = "Caramel"
			'DevExpress.LookAndFeel.UserLookAndFeel.Default.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Skin
			Me.LookAndFeel.UseDefaultLookAndFeel = False
			Me.LookAndFeel.UseWindowsXPTheme = False
			'Me.LookAndFeel.Style = DevExpress.LookAndFeel.UserLookAndFeel.Default.Style
			Me.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
			Me.LookAndFeel.SkinName = DevExpress.LookAndFeel.UserLookAndFeel.Default.SkinName





			'"DevExpress Style"
			'"iMaginary"
			'"Caramel"
			'"Black"



		End Set
	End Property
	Public Overridable Property Titulo() As String
		Get
			Return _Titulo
		End Get
		Set(ByVal value As String)
			_Titulo = value
			Me.GridView1.ViewCaption = _Titulo
		End Set
	End Property



	Sub New()
		MDefecto()
	End Sub
	Public Sub MDefecto()
		Try
			SumaGrupo = New GridGroupSummaryItemCollection(GridView1)
			Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView
			Me.MainView = Me.GridView1

			'Me.LookAndFeel.SkinName = "DevExpress Style"
			'Me.LookAndFeel.UseDefaultLookAndFeel = True
			'Me.LookAndFeel.UseWindowsXPTheme = False
			'Me.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003


			Me.GridView1.Columns.Clear()
			Me.ForceInitialize()



			Me.GridView1.OptionsNavigation.EnterMoveNextColumn = True
			'Me.GridView1.OptionsBehavior.u = True
			'Me.GridView1.OptionsBehavior.FocusLeaveOnTab = True
			'Me.GridView1.OptionsNavigation.EnterMoveNextColumn = False
			Me.UseEmbeddedNavigator = False
			Me.EmbeddedNavigator.Visible = False
			Me.EmbeddedNavigator.Text = "Barra de desplazamiento"

			GridView1.OptionsSelection.MultiSelect = True
			With GridView1.OptionsView
				.ShowColumnHeaders = True
				.ShowFooter = False
				.ColumnAutoWidth = False
				.ShowGroupPanel = False


			End With

			With GridView1.OptionsBehavior
				.AllowDeleteRows = DefaultBoolean.True
				.AutoSelectAllInEditor = True
			End With
			With GridView1.OptionsSelection
				.MultiSelect = True
				.MultiSelectMode = GridMultiSelectMode.CellSelect
				.UseIndicatorForSelection = True
			End With

			With GridView1.OptionsCustomization
			End With

			With GridView1.OptionsDetail
			End With
			With GridView1.OptionsHint
			End With

			With GridView1.OptionsLayout

			End With
			With GridView1.OptionsMenu
				.EnableColumnMenu = True
			End With
			Me.GridView1.Appearance.EvenRow.BackColor = System.Drawing.Color.White
			Me.GridView1.Appearance.OddRow.BackColor = System.Drawing.Color.WhiteSmoke

			'Dim ColorImPar As System.Drawing.Color
			'Dim ColorPar As System.Drawing.Color
			'ColorPar = Color.FromArgb(Cl_FuncionesBD.GetEmpresaCampoInteger("IntGridColorPar"))
			'ColorImPar = Color.FromArgb(Cl_FuncionesBD.GetEmpresaCampoInteger("IntGridColorImPar"))

			'Me.GridView1.Appearance.EvenRow.BackColor = ColorImPar
			'Me.GridView1.Appearance.OddRow.BackColor = ColorPar
			If Me.SoloLectura Then
				Me.GridView1.Appearance.OddRow.BackColor = Cl_VariablesGlobales.ColorFSoloLectura
			End If



			Me.GridView1.OptionsView.EnableAppearanceEvenRow = True
			Me.GridView1.OptionsView.EnableAppearanceOddRow = True
			Me.GridView1.Appearance.EvenRow.Options.UseBackColor = True
			Me.GridView1.Appearance.OddRow.Options.UseBackColor = True

			'Me.GridView1.Appearance.GroupRow.BackColor = Cl_VariablesGlobales.ColorFActivo
			'Me.GridView1.Appearance.GroupRow.ForeColor = Cl_VariablesGlobales.ColorTActivo

			Me.GridView1.Appearance.GroupPanel.BackColor = System.Drawing.Color.LightGray
			Me.GridView1.Appearance.GroupPanel.BackColor2 = System.Drawing.SystemColors.ButtonHighlight
			Me.GridView1.Appearance.GroupPanel.GradientMode = Drawing2D.LinearGradientMode.BackwardDiagonal
			Me.GridView1.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black
			Me.GridView1.Appearance.GroupPanel.Options.UseBackColor = True
			Me.GridView1.Appearance.GroupPanel.Options.UseForeColor = True








			Me.GridView1.Appearance.FooterPanel.BackColor = System.Drawing.Color.LightGray
			Me.GridView1.Appearance.FooterPanel.BackColor = System.Drawing.SystemColors.Control
			Me.GridView1.Appearance.FooterPanel.BorderColor = System.Drawing.Color.DarkGray
			Me.GridView1.Appearance.FooterPanel.Options.UseBackColor = True
			Me.GridView1.Appearance.FooterPanel.Options.UseBorderColor = True



			Me.GridView1.Appearance.HeaderPanel.BackColor = System.Drawing.Color.Red
			Me.GridView1.Appearance.HeaderPanel.BackColor = System.Drawing.SystemColors.AppWorkspace
			Me.GridView1.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.Gray
			Me.GridView1.Appearance.HeaderPanel.BorderColor = Me.GridView1.Appearance.HeaderPanel.BackColor
			Me.GridView1.Appearance.HeaderPanel.Options.UseBackColor = True
			Me.GridView1.Appearance.HeaderPanel.Options.UseBorderColor = True


			Me.GridView1.IndicatorWidth = 30
			Me.GridView1.Appearance.HeaderPanel.TextOptions.HAlignment = HorzAlignment.Center

			Me.GridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Sub Iniciar1()
		Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView
		Me.MainView = Me.GridView1
		Me.LookAndFeel.UseDefaultLookAndFeel = False
		Me.LookAndFeel.UseWindowsXPTheme = False
		Me.LookAndFeel.Style = Nothing

		Me.GridView1.OptionsNavigation.EnterMoveNextColumn = True
		Me.UseEmbeddedNavigator = False
		Me.EmbeddedNavigator.Visible = False
		Me.EmbeddedNavigator.Text = "barra de despalzamiento"
		GridView1.OptionsSelection.MultiSelect = True
		With GridView1.OptionsView
			.ShowColumnHeaders = True
			.ShowFooter = False
			.ColumnAutoWidth = False
		End With

		Me.GridView1.Appearance.EvenRow.BackColor = System.Drawing.Color.White
		Me.GridView1.Appearance.EvenRow.Options.UseBackColor = True
		Me.GridView1.Appearance.OddRow.BackColor = System.Drawing.Color.WhiteSmoke
		Me.GridView1.Appearance.OddRow.Options.UseBackColor = True
		Me.GridView1.Appearance.Row.BackColor = System.Drawing.Color.White
		Me.GridView1.Appearance.Row.BackColor = System.Drawing.Color.White
		Me.GridView1.Appearance.Row.Options.UseBackColor = True
		Me.GridView1.Appearance.GroupPanel.BackColor = System.Drawing.Color.LightGray
		Me.GridView1.Appearance.GroupPanel.BackColor2 = System.Drawing.SystemColors.ButtonHighlight
		Me.GridView1.Appearance.GroupPanel.GradientMode = Drawing2D.LinearGradientMode.BackwardDiagonal
		Me.GridView1.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black
		Me.GridView1.Appearance.GroupPanel.Options.UseBackColor = True
		Me.GridView1.Appearance.GroupPanel.Options.UseForeColor = True
		Me.GridView1.Appearance.FooterPanel.BackColor = System.Drawing.Color.LightGray
		Me.GridView1.Appearance.FooterPanel.BackColor = System.Drawing.SystemColors.Control
		Me.GridView1.Appearance.FooterPanel.BorderColor = System.Drawing.Color.DarkGray
		Me.GridView1.Appearance.FooterPanel.Options.UseBackColor = True
		Me.GridView1.Appearance.FooterPanel.Options.UseBorderColor = True

		Me.GridView1.Appearance.HeaderPanel.BackColor = System.Drawing.Color.Red
		Me.GridView1.Appearance.HeaderPanel.BackColor = System.Drawing.SystemColors.AppWorkspace
		Me.GridView1.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.Gray
		Me.GridView1.Appearance.HeaderPanel.BorderColor = Me.GridView1.Appearance.HeaderPanel.BackColor
		Me.GridView1.Appearance.HeaderPanel.Options.UseBackColor = True
		Me.GridView1.Appearance.HeaderPanel.Options.UseBorderColor = True
		Me.GridView1.Appearance.HeaderPanel.TextOptions.HAlignment = HorzAlignment.Center
		Me.GridView1.Appearance.HeaderPanel.TextOptions.VAlignment = VertAlignment.Default

		Me.GridView1.IndicatorWidth = 100

		Me.GridView1.Appearance.FocusedRow.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
		Me.GridView1.Appearance.FocusedRow.ForeColor = System.Drawing.Color.Black
		Me.GridView1.Appearance.FocusedRow.BorderColor = System.Drawing.Color.Black
		Me.GridView1.Appearance.FocusedRow.Options.UseBackColor = True
		Me.GridView1.Appearance.FocusedRow.Options.UseForeColor = True
		Me.GridView1.Appearance.FocusedRow.Options.UseBorderColor = True


		Me.GridView1.Appearance.SelectedRow.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
		Me.GridView1.Appearance.SelectedRow.Options.UseBackColor = True
		Me.GridView1.OptionsView.EnableAppearanceEvenRow = True
		Me.GridView1.OptionsView.EnableAppearanceOddRow = True
		Me.GridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom
	End Sub


	Public WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
	''Public WithEvents CardView1 As DevExpress.XtraGrid.Views.Card.CardView
	''Public WithEvents LayoutView1 As DevExpress.XtraGrid.Views.Layout.LayoutView
	''Public WithEvents LayoutViewCard1 As DevExpress.XtraGrid.Views.Layout.LayoutViewCard
	Private Sub InitializeComponent()
		Me.GridView2 = New DevExpress.XtraGrid.Views.Grid.GridView
		CType(Me.GridView2, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		'
		'GridView2
		'
		Me.GridView2.GridControl = Me
		Me.GridView2.Name = "GridView2"
		'
		'HgiGrid
		'
		Me.MainView = Me.GridView2
		Me.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView2})
		CType(Me.GridView2, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub
	Public Sub MostrarMensaje(ByVal PColumna As DevExpress.XtraGrid.Columns.GridColumn, ByVal Pmensaje As String, PTipo As DevExpress.XtraEditors.DXErrorProvider.ErrorType)
		Try
			With Me.GridView1

				'.SetColumnError(.Columns(PColumna), Pmensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
				.SetColumnError(PColumna, Pmensaje, PTipo)

			End With

		Catch ex As Exception

		End Try

		'.SetColumnError(.FocusedColumn, Mensaje, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Warning)
	End Sub


	Public Overridable Property DesactivarEvento() As Boolean
		Get
			'Me.GridView1.OptionsBehavior.Editable = Not _SoloLectura1

			Return _SoloLectura


		End Get
		Set(ByVal value As Boolean)
			_SoloLectura = value
			Me.GridView1.OptionsBehavior.Editable = Not _SoloLectura
			If _SoloLectura = True Then
				Me.GridView1.Appearance.OddRow.BackColor = Cl_VariablesGlobales.ColorFSoloLectura

			End If
		End Set
	End Property





	Public Sub HgiGrid_EditorKeyDown1(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown, Me.EditorKeyDown
		If eventoKeydown = True Then
			ValidarTecla(e)
			RaiseEvent TeclaFuncion(Me, e)
		End If
	End Sub
	Private Sub ValidarTecla(ByVal e As System.Windows.Forms.KeyEventArgs)


		Dim Tabla As String = ""
		Dim StrValor As String
		Dim Col As Integer
		Try

			If e.Control Then
				If e.KeyCode = Keys.Enter Then

					RaiseEvent Recalcula(e)
				End If
			End If



			If e.Shift = True Then
				If e.KeyCode = Keys.Enter Then
					If CamposAnt Then
						'If Asc(e.KeyChar) = Keys.Space Then
						Dim Valor As String
						'e.Handled = True
						Try
							With GridView1
								Try
									Valor = .GetRowCellValue(.FocusedRowHandle, .FocusedColumn.FieldName)
								Catch ex As Exception
									Valor = ""
								End Try

								If Len(Valor) = 0 Or Valor = "0" Then
									SetVrCelda(.FocusedColumn.FieldName, ColumnasAnt(.FocusedColumn.ColumnHandle), True)
									'GridView1.FocusedColumn = gcItemNumber
									'GridView1.ShowEditor()
									'GridView1.ActiveEditor.EditValue = CInt(ValorAnt)
									'GridView1.ActiveEditor.EditValue = ColumnasAnt(.FocusedColumn.ColumnHandle)
									'SendKeys.Send("{ENTER}")
									'GridView1.CloseEditor()




									'e1 = New DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs(ColumnasAnt(.FocusedColumn.ColumnHandle))
									'Validar(Me, e1)
									'If Me.Valido = False Then
									'.FocusedColumn = .Columns(PCol)
									'.Focus()
									'End If




								End If

							End With

						Catch ex As Exception
							Cl_Funciones.DesplegarError(ex)
						End Try

					End If

				End If
			End If
			If e.Control = True Then
				Exit Sub
			End If
			If e.Alt = True Then
				Exit Sub
			End If

			With Me.GridView1
				Dim Pcampo As String

				If e.KeyCode = Keys.Delete And Me.SoloLectura = False And Me.SoloLecturaW = False And Me.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True Then
					Dim Msg As String
					Dim PuedeBorrar As Boolean = True
					If Me.TieneUnId Then
						If Me.GridView1.ActiveFilter.Count = 0 Then
						Else
							PuedeBorrar = False
						End If
						If Me.GridView1.SortedColumns.Count = 0 Then
						Else
							PuedeBorrar = False
						End If
					End If

					If PuedeBorrar Then



						If .GetSelectedCells.Length > 0 And .IsEditing = False Then
							If .SelectedRowsCount >= 1 Then
								Msg = " Esta seguro de Eliminar la Fila Seleccionada?"
							Else
								Msg = " Esta seguro de Eliminar las " & .SelectedRowsCount & " Filas Seleccionadas?"
							End If
							If MessageBox.Show(Msg, "HGI", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) = DialogResult.Yes Then
								'  RaiseEvent Guardar(Me)
								.DeleteSelectedRows()
								.RefreshData()
								'Dim c As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs = New DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs(GridView1.FocusedColumn, GridView1.FocusedColumn)
								'RaiseEvent AtualizaFila(Me, c)
								FilaActual = .FocusedRowHandle
								ReorganizaID()

								If Cl_VariablesGlobales.AutoGuardar Or AutoGuardar Then
									RaiseEvent Guardar(Me)
								End If
								'RaiseEvent Guardar(Me)

								.MoveLast()
							End If
						End If
					Else
						Cl_FuncionesForms.MensajeCritico("No Es posible la eliminación, Favor quitar las opciones de ordenación y/o filtrado")
					End If
				End If
				If (e.KeyCode = Keys.F4 Or e.KeyCode = Keys.F5 Or e.KeyCode = Keys.F6 Or e.KeyCode = Keys.F7 Or e.KeyCode = Keys.F3) And Me.SoloLecturaW = False And Me.SoloLectura = False Then
					Try
						Col = .FocusedColumn.AbsoluteIndex
					Catch ex As Exception
						Col = 0
					End Try


					Pcampo = .FocusedColumn.FieldName
					Cl_VariablesGlobales.GStrDatoCombo = ""
					Select Case e.KeyCode
						Case Keys.F4
							Tabla = Cl_FuncionesTexto.ExtraerPalabra(.Columns(Col).Tag, 1)
						Case Keys.F5
							If e.Shift Then
								Tabla = Cl_FuncionesTexto.ExtraerPalabra(.Columns(Col).Tag, 3)
							Else
								Tabla = Cl_FuncionesTexto.ExtraerPalabra(.Columns(Col).Tag, 2)
							End If
						Case Keys.F6
							Dim dtPermisos As DataTable
							Dim Habilitado As Boolean = False
							Dim i As Integer
							Dim permiso As String = String.Empty

							If e.Shift Then
								Tabla = Cl_FuncionesTexto.ExtraerPalabra(.Columns(Col).Tag, 5)
							Else
								If Pcampo <> "Lote" Then
									Tabla = Cl_FuncionesTexto.ExtraerPalabra(.Columns(Col).Tag, 3)
								End If

								If Tabla = "TblProductosPr" Then

									Select Case Cl_VariablesGlobales.IdAplicativo
										Case 1
											permiso = "102118"
										Case 4
											If Me.Parent.Parent.Name = "FrmDocumentos" Then
												permiso = "402112"
											Else
												permiso = "402132"
											End If

									End Select

									dtPermisos = Cl_Versiones.OpcionesxForm(permiso)

									For i = 0 To dtPermisos.Rows.Count - 1
										If dtPermisos.Rows(i)("Consultar") = True Then
											Habilitado = True
										End If
									Next

									If Habilitado = False Then
										Exit Sub
									End If
								End If
							End If

						Case Keys.F7
							If e.Shift Then
								Tabla = Cl_FuncionesTexto.ExtraerPalabra(.Columns(Col).Tag, 2)
							Else
								Tabla = Cl_FuncionesTexto.ExtraerPalabra(.Columns(Col).Tag, 4)
							End If




					End Select

					Select Case Tabla

						Case "TblLotes", "TblProductosEquivalentes", "TblPresentacion", "TblTallasDoc", "TblColoresDoc"
							Try
								CampoClave1 = .GetRowCellValue(.FocusedRowHandle, "Producto")
							Catch ex As Exception
							End Try
						Case "QryLotes"
							Cl_VariablesGlobales.GStrCampoClave1 = .GetRowCellValue(.FocusedRowHandle, "Producto")
						Case "QryProductosEquivalentes", "QryPresentacion"
							Try
								CampoClave1 = .GetRowCellValue(.FocusedRowHandle, "Producto")
							Catch ex As Exception
							End Try
						Case "QryPresentacionE"
							Try
								CampoClave1 = .GetRowCellValue(.FocusedRowHandle, "ProductoE")
							Catch ex As Exception
							End Try
						Case "TblLotesCant"
							Try
								CampoClave1 = .GetRowCellValue(.FocusedRowHandle, "Producto")
								CampoClave2 = .GetRowCellValue(.FocusedRowHandle, "Bodega")
							Catch ex As Exception
							End Try
						Case "TblMMConceptos"
							Try
								CampoClave1 = Cl_VariablesGlobales.CampoActual
							Catch ex As Exception
							End Try
						Case "TblVinculados", "TblProductosTercero"
							Try
								CampoClave1 = Cl_VariablesGlobales.TerceroActual
							Catch ex As Exception
							End Try
						Case "TblVotaciones"
							Try
								CampoClave1 = Cl_VariablesGlobales.TerceroActual
							Catch ex As Exception
							End Try
						Case "QryConSaldos"
							Try
								CampoClave1 = .GetRowCellValue(.FocusedRowHandle, "Cuenta")
								CampoClave2 = .GetRowCellValue(.FocusedRowHandle, "Tercero")
							Catch ex As Exception
							End Try
						Case "TblDetalleDocumentos"
							Try
								CampoClave1 = .GetRowCellValue(.FocusedRowHandle, "Producto")
								CampoClave2 = .GetRowCellValue(.FocusedRowHandle, "Lote")
							Catch ex As Exception
							End Try
						Case "ProductosTercero"
							Try
								CampoClave1 = .GetRowCellValue(.FocusedRowHandle, "Producto")
							Catch ex As Exception
							End Try
						Case Else

					End Select
					If _TeclaMaestro Then
						Tabla = Cl_FuncionesTexto.ExtraerPalabra(.Columns(Col).Tag, 1)
						Try
							StrValor = .EditingValue
						Catch ex As Exception
							StrValor = ""
						End Try

						Try
							.EditingValue = Cl_Funciones.TeclaMaestro(Tabla, StrValor, CampoClave1, "", e.KeyCode, 0)

						Catch ex As Exception

						End Try

					Else

						If Tabla <> "" Then
							Dim Shift As Integer = e.KeyData \ &H10000
							Cl_Funciones.LlamarFrmCombo1a(Tabla, "D", CampoClave1, CampoClave2, "", 0, Shift)
						Else
							Tabla = ""
						End If
						Try
							If Cl_VariablesGlobales.GStrDatoCombo <> "" Then
								.EditingValue = Cl_VariablesGlobales.GStrDatoCombo
							End If
						Catch ex As Exception
							.EditingValue = Cl_VariablesGlobales.GStrDatoCombo
						End Try
					End If



				End If
			End With
			If e.KeyCode = Keys.F2 Then
				RaiseEvent Guardar(Me)
			End If
			If e.KeyCode = Keys.F5 Then
				RaiseEvent Actualizar(Me)
			End If
			If e.KeyCode = Keys.F11 Then
				With Me.GridView1
					Col = .FocusedColumn.AbsoluteIndex
					Cl_VariablesGlobales.GStrDatoCombo = ""
					Tabla = Cl_FuncionesTexto.ExtraerPalabra(.Columns(Col).Tag, 1)
					Try
						CampoClave1 = CStr(.EditingValue.ToString)
					Catch ex As Exception
						CampoClave1 = .GetRowCellValue(.FocusedRowHandle, .Columns(Col).FieldName)
					End Try
					If Tabla <> Nothing Then
						'Cl_Funciones.MostrarMaestro(Tabla, CampoClave1)
						Cl_Funciones.TeclaMaestro(Tabla, CampoClave1, "", "", e.KeyCode, 0)
					End If

					RaiseEvent MostrarMaestro(New Object, e)

				End With

			End If
			If e.KeyCode = Keys.Escape Then
				RaiseEvent Salir(Me)
			End If
			If e.KeyCode = Keys.Enter Then
				RaiseEvent TeclaEnter(Me, e)
				Try
					With Me

						'If Me.GridView1.IsNewItemRow(Me.GridView1.FocusedRowHandle) Then
						If Array.IndexOf(.ListaValidacion, .GridView1.FocusedColumn.FieldName) >= 0 Then
							'.GridView1.ShowEditor()
							.GridView1.ActiveEditor.IsModified = True
							'.GridView1.PostEditor()
						End If
						'End If

					End With
				Catch ex As Exception

				End Try

			End If

		Catch ex As Exception
			'Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub


	Public Sub ActualizaId1(ByVal Pcampo As String, ByVal IntFila As Integer)
		Try

			If IntFila >= 0 Then
				With GridView1
					.SetRowCellValue(IntFila - 1, Pcampo, IntFila)
				End With
			End If
		Catch ex As Exception

		End Try
	End Sub
	Private Sub TomaFoco(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.LostFocus

	End Sub
	Private Sub GridView1_BeforeLeaveRow(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.RowAllowEventArgs) Handles GridView1.BeforeLeaveRow
		Dim CantidadMinima As Double

		If CamposAnt Then
			LlenarCamposAnt()

		End If

		'[741921] Se agrega validación para cuando la cantidad sea menor al minimo, no haga el cambio de fila.
		Try
			With GridView1

				If .FocusedColumn.Name = "colCantidad" And Me.Parent.Parent.Name = "FrmDocumentosPos" Then
					Try
						CantidadMinima = Cl_FuncionesBD.GetTransaccionCampoDouble(GridView1.GetRowCellValue(GridView1.FocusedRowHandle, "Transaccion"), "IntCantidadMinima")
					Catch ex As Exception
						CantidadMinima = 0
					End Try

					If GridView1.GetRowCellValue(GridView1.FocusedRowHandle, "Cantidad") < CantidadMinima Then
						e.Allow = False
						.SetColumnError(.Columns("Cantidad"), "La cantididad minima debe ser: " & CantidadMinima, DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical)
						Valido = False
					Else
						.ClearColumnErrors()
						Valido = True
					End If
				End If
			End With
		Catch ex As Exception
		End Try

	End Sub

	Private Sub GridView1_CustomDrawRowIndicator(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventArgs) Handles GridView1.CustomDrawRowIndicator
		Dim rowIndex As Integer = e.RowHandle
		If rowIndex >= 0 Then
			rowIndex += 1
			e.Info.DisplayText = rowIndex.ToString()


		End If
	End Sub

	Private Sub GridView1_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView1.RowCountChanged
		If Me.GridView1.RowCount > 100000 Then
			Me.GridView1.IndicatorWidth = 45
		ElseIf Me.GridView1.RowCount > 10000 Then
			Me.GridView1.IndicatorWidth = 40
		ElseIf Me.GridView1.RowCount > 1000 Then
			Me.GridView1.IndicatorWidth = 35
		End If
		RaiseEvent CambiaRegistros(e)

	End Sub


	Private Sub GridView1_FocusedColumnChanged(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs) Handles GridView1.FocusedColumnChanged
		RaiseEvent CambiaColumna(sender, e)
		Try
			Dim PTabla As String
			Dim PCampo As String
			Dim PValorCampo As String = ""
			With Me.GridView1
				PCampo = Me.GridView1.FocusedColumn.FieldName
				Try
					PValorCampo = .GetRowCellValue(.FocusedRowHandle, PCampo)
				Catch ex As Exception

				End Try
				If PValorCampo = "0" Then
					If Cl_VariablesGlobales.BytPermiteDatoCeroDoc = 0 Then
						PTabla = Cl_FuncionesTexto.ExtraerPalabra(GridView1.FocusedColumn.Tag, 1)
						If Cl_FuncionesBD.GetTablaDato0(PTabla) Then
							'.SetColumnError(.FocusedColumn, "", DevExpress.XtraEditors.DXErrorProvider.ErrorType.None)

							Try
								'.SetRowCellValue(.FocusedRowHandle, PCampo, "")

							Catch ex As Exception

							End Try
						End If
					End If

				End If
			End With
		Catch ex As Exception
		End Try
	End Sub

	Public Sub GridView1_FocusedRowChanged(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles GridView1.FocusedRowChanged
		Try
			If CamposAnt Then
				LlenarCamposAnt()
			End If
			RaiseEvent CambiaFila(sender, e)
			'Dim c As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs = New DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs(GridView1.FocusedColumn, GridView1.FocusedColumn)
			'RaiseEvent CambiaColumna(sender, c)
			'ReCalcularId()
		Catch ex As Exception
		End Try


	End Sub
	Private Sub LlenarCamposAnt()




		Try

			Dim j As Integer

			With GridView1
				'ReDim Columnas(.Columns.Count)
				If .FocusedRowHandle >= 0 Then
					For j = 0 To .Columns.Count - 1
						Try
							ColumnasAnt(j) = .GetRowCellValue(.FocusedRowHandle, .Columns(j).FieldName)
						Catch ex As InvalidCastException
							ColumnasAnt(j) = 0

						Catch ex As Exception
							' pasa de 40 campos
							ColumnasAnt(j) = 0
						End Try
					Next
				End If



			End With
		Catch ex As Exception

		End Try

	End Sub
	Private Sub GridView1_InitNewRow(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Grid.InitNewRowEventArgs) Handles GridView1.InitNewRow

		RaiseEvent NuevaFila(sender)
		With Me.GridView1
			GeneraID(.RowCount)
		End With



	End Sub

	Private Sub GridView1_RowUpdated(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.RowObjectEventArgs) Handles GridView1.RowUpdated
		Dim CantidadMinima As Double
		'[741921] Se agrega para cuando la cantidad sea menor al minimo, no guarde la fila.
		Try
			If GridView1.FocusedColumn.Name = "colCantidad" And Me.Parent.Parent.Name = "FrmDocumentosPos" Then
				Try
					CantidadMinima = Cl_FuncionesBD.GetTransaccionCampoDouble(GridView1.GetRowCellValue(GridView1.FocusedRowHandle, "Transaccion"), "IntCantidadMinima")
				Catch ex As Exception
					CantidadMinima = 0
				End Try

				If GridView1.GetRowCellValue(GridView1.FocusedRowHandle, "Cantidad") < CantidadMinima Or GridView1.GetRowCellValue(GridView1.FocusedRowHandle, "Cantidad") = Nothing Then
					Exit Sub
					Valido = False
				Else
					GridView1.ClearColumnErrors()
					Valido = True
				End If
			End If
		Catch ex As Exception

		End Try

		'Dim f As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs = New DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs(GridView1.FocusedRowHandle, GridView1.FocusedRowHandle)
		Dim c As DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs = New DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs(GridView1.FocusedColumn, GridView1.FocusedColumn)
		RaiseEvent ActualizaFila(sender, e)
		If Cl_VariablesGlobales.AutoGuardar Or AutoGuardar Then
			RaiseEvent Guardar(sender)
		End If



	End Sub

	Private Sub GridView1_ValidateRow(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs) Handles GridView1.ValidateRow
		RaiseEvent ValidateRow(sender, e)
	End Sub

	Public Sub Validar(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs) Handles GridView1.ValidatingEditor

		Dim VRespuesta As Boolean = True
		Dim VValor As String = ""
		Dim VValor1 As String = ""
		Dim VValor2 As String = ""
		Dim VCampo As String
		Dim VColumna As Integer
		Dim VTabla As String
		Dim StrMsg As String = ""
		Dim Dato As String


		Try



			VValor = e.Value.ToString



			VColumna = GridView1.FocusedColumn.AbsoluteIndex
			VCampo = GridView1.Columns(VColumna).FieldName
			VTabla = Cl_FuncionesTexto.ExtraerPalabra(GridView1.Columns(VColumna).Tag, 1)

			With GridView1
				Try
					Dato = .GetRowCellValue(.FocusedRowHandle, VCampo)
				Catch ex As Exception
					Dato = ""
				End Try


			End With
			If Dato = VValor Then
				'Exit Sub

			End If
			Select Case VTabla

				Case "QryPresentacionE"
					Try
						CampoClave1 = GridView1.GetRowCellValue(GridView1.FocusedRowHandle, "ProductoE")
					Catch ex As Exception
					End Try
			End Select


			'VValor1A = Cl_VariablesGlobales.CampoActual
			VValor1 = CampoClave1
			VValor2 = CampoClave2
			If VTabla = "TblLotes" Then
				VValor1 = ""
			End If




			Select Case LCase(VTabla)
				Case "tblproductos"
					If LCase(VCampo) = "producto" Or LCase(VCampo) = "productoe" Then
						'VValor = Cl_FuncionesTexto.ReemplazaCaracter(VValor, Chr(13), "")

						VValor = Cl_FuncionesBD.GetProductoItem(VValor)
						'                 VValor = "1051"
						e.Value = VValor
					End If
				Case "tblterceros"
					If LCase(VCampo) = "tercero" Then
						VValor = Cl_FuncionesBD.GetTerceroItem(VValor)
						e.Value = VValor
					End If
				Case "tblvinculados", "tblproductostercero"
					Try
						VValor1 = Cl_VariablesGlobales.TerceroActual
					Catch ex As Exception
					End Try
			End Select








			If CStr(GridView1.Columns(VColumna).CustomizationCaption) = "OK" Then
				VRespuesta = True
			Else
				VRespuesta = Cl_Funciones.ValidaRegistro(VTabla, VCampo, VValor, VValor1, _ValidaCeros, Cl_VariablesGlobales.BytPermiteDatoCeroDoc)
			End If

			If VRespuesta = False Then
				StrMsg = "Valor invalido para " & GridView1.Columns(VColumna).Caption & vbCrLf & VValor
				StrMsg = GridView1.Columns(VColumna).Caption & " No Existe "
				StrMsg = VCampo & " No Existe "
			End If
			If VRespuesta = True Then
				Cl_FuncionesBD.ValidarEstado(VTabla, VValor, StrMsg, VRespuesta)

			End If
			If UCase(Microsoft.VisualBasic.Left(VTabla, 3)) <> "TBL" And VTabla <> "QryPresentacionE" And VTabla <> "QryPresentacion" Then
				VRespuesta = True
			End If
			If Cl_Funciones.ValidaSimbolos(e.Value.ToString) Then
				VRespuesta = True
			End If
			'VRespuesta = False
			If VRespuesta = False Then
				e.ErrorText = "Valor invalido para " & GridView1.Columns(VColumna).Caption & vbCrLf & VValor
				e.ErrorText = GridView1.Columns(VColumna).Caption & " No Existe "
				e.ErrorText = StrMsg
				e.Valid = False

			End If
			Valido = e.Valid
			If VRespuesta = True Then
				RaiseEvent ValidatingEditor(sender, e)
			End If

		Catch ex As Exception
			Valido = e.Valid
		End Try

	End Sub
	''' <summary>
	''' Pone Totales al Grid
	''' </summary>
	''' <param name="PstrColumna"></param>
	''' <param name="PTipo">1 Suma,2 Cuenta,3 Promedio</param>
	''' <remarks></remarks>
	Public Sub PonerTotalGrid(ByVal PstrColumna As String, ByVal PTipo As Byte)


		Dim ColTotal As Columns.GridColumn
		Dim PstrFormato As String = "{0:#,###}"
		'    MessageBox.Show(Grid.GridView1.Columns(PstrColumna).DisplayFormat.FormatString)
		Select Case GridView1.Columns(PstrColumna).DisplayFormat.FormatString
			Case "P"
				PstrFormato = "{0:0.0%}"
			Case "p2"
				PstrFormato = "{0:0.00%}"
			Case "n", "n0"
				PstrFormato = "{0:#,###}"
			Case Else
				PstrFormato = "{0:#,###.00}"
		End Select
		ColTotal = Me.GridView1.Columns(PstrColumna)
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
		GridView1.GroupSummary.Assign(SumaGrupo)
		GridView1.OptionsView.ShowFooter = True
		GridView1.OptionsView.GroupFooterShowMode = GroupFooterShowMode.VisibleAlways


		'GridView1.BestFitColumns()
		GridView1.Columns(ColTotal.FieldName).BestFit()
	End Sub
	Public Sub Formatogrid(ByVal BolMaestro As Boolean)
		Try
			With Me.GridView1
				Dim j As Integer
				Dim PstrCampo As String
				Dim PIntAncho As Integer
				Dim PstrFormato As String
				Dim PIntAlin As Integer
				Dim Pdes As String

				If BolMaestro = True Then
					'.GroupFooterShowMode = DevExpress.XtraGrid.Views.Grid.GroupFooterShowMode.Hidden
					.OptionsView.ShowFooter = False
					Me.SoloLectura = False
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
										If PstrCampo = "Cantidad" Then
											Ptipo = 5
										Else
											Ptipo = 1
										End If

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
											'si es cantidad para cambiar el formato segun losp arametros generales
										Case 5
											.Columns(j).DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
											.Columns(j).DisplayFormat.FormatString = Cl_VariablesGlobales.RepFormatoCantidad.DisplayFormat.FormatString
											.Columns(j).AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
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
	Public Sub AltoAnchoGrid(ByVal PintAnchoMin As Integer, ByVal PintAnchoMax As Integer, ByVal PintLineas As Byte)
		Dim j As Byte
		Dim AnchoEnc As Integer = 0
		Dim AnchoGrupo As Integer = 0
		Dim AnchoTotal As Integer = 0
		Dim AnchoTitulo As Integer = 0
		Dim AnchoNavega As Integer = 0
		Dim AnchoFila As Double = 0
		Dim PintAncho As Integer
		With Me.GridView1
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
			Me.Width = PintAncho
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
			If Me.UseEmbeddedNavigator = True Then
				AnchoNavega = 20
			End If
			AnchoFila = 18
			Me.Height = AnchoEnc + AnchoGrupo + AnchoTotal + AnchoNavega + AnchoTitulo + (AnchoFila * PintLineas) + 1

		End With
	End Sub


	Public Sub PonerFormatoColumna(ByVal PstrColumna As String, ByVal PFormato As DevExpress.XtraEditors.Repository.RepositoryItem)
		Try
			With Me.GridView1.Columns(PstrColumna)
				.DisplayFormat.FormatType = PFormato.DisplayFormat.FormatType
				.DisplayFormat.FormatString = PFormato.DisplayFormat.FormatString
				.ColumnEdit = PFormato
			End With
		Catch ex As Exception

		End Try



	End Sub
	''' <summary>
	''' 
	''' </summary>
	''' <param name="PstrCampo"></param>
	''' <param name="PstrValor"></param>
	''' <param name="PbolSiempre">Siempre Actualiza</param>
	''' <param name="PCeros">Actualiza si es  Cero</param>
	''' <remarks></remarks>
	Public Sub SetVrDefectoGrid(ByVal PstrCampo As String, ByVal PstrValor As String, ByVal PbolSiempre As Boolean, ByVal PCeros As Boolean, PRecalcula As Boolean)
		Dim StrTexto As String
		Dim BolNumero As Boolean = False
		If IsNumeric(PstrValor) Then
			BolNumero = True
		End If
		If BolNumero = False Then
			Select Case PstrCampo
				Case "Factor"
					Exit Sub
			End Select
		End If

		Try


			If Len(PstrValor) = 0 Then
				Select Case PstrCampo
					Case "Unidad"
					Case "Sucursal", "CCosto", "SubCCosto", "Vendedor"
						PstrValor = "0"
					Case "Bodega"
						'PstrValor = GStrBodegaDef
						PstrValor = "0"
					Case "VrUnitario"
						PstrValor = PstrValor
					Case Else
						'PstrValor = "0"

				End Select
			End If
			With Me.GridView1
				Try
					StrTexto = CInt(.GetRowCellDisplayText(.FocusedRowHandle, PstrCampo))
				Catch ex As Exception
					Try
						StrTexto = .GetRowCellDisplayText(.FocusedRowHandle, PstrCampo)
					Catch ex1 As Exception
						StrTexto = 0
					End Try

				End Try

				If PstrValor = "0" And (PstrCampo = "VrRIva" Or PstrCampo = "VrRetIca") Then
					StrTexto = "0"
				End If

				If .Columns(PstrCampo).Visible = False Or StrTexto = "" Or StrTexto = "0" Or PbolSiempre Then
					If StrTexto = "" Then
						SetVrCelda(PstrCampo, PstrValor, False)

						'.SetRowCellValue(.FocusedRowHandle, PstrCampo, PstrValor)



					End If
					If StrTexto = "0" And PCeros Then
						'.SetRowCellValue(.FocusedRowHandle, PstrCampo, PstrValor)
						SetVrCelda(PstrCampo, PstrValor, False)
					End If
					If PbolSiempre Then
						SetVrCelda(PstrCampo, PstrValor, False)
						'.SetRowCellValue(.FocusedRowHandle, PstrCampo, PstrValor)
						'.SetFocusedRowCellValue(PstrCampo, PstrValor)

						'.FocusedColumn = .Columns(PstrCampo)
						'.ShowEditor()
						'.EditingValue = PstrValor
						'.CloseEditor()
						'.PostEditor()











					End If


				End If
			End With
			Select Case PstrCampo
				Case "VrUnitario"
					PstrValor = PstrValor
				Case Else
					'PstrValor = "0"

			End Select
			If PRecalcula Then
				Dim Evento As New System.Windows.Forms.KeyEventArgs(Keys.Enter)
				RaiseEvent Recalcula(Evento)
			End If

			'Dim e As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs
			'sender = Me

			'RaiseEvent ValidatingEditor(sender, e)



			'System.Windows.Forms.Application.DoEvents()

		Catch ex As Exception

		End Try


	End Sub

	Public Sub SetVrCelda(ByVal PstrCampo As String, ByVal PstrValor As String, PValida As Boolean)
		With Me.GridView1
			If PValida Then
				.FocusedColumn = .Columns(PstrCampo)
				.ShowEditor()
				.ActiveEditor.EditValue = PstrValor

				'.CloseEditor()

			Else
				'.SetRowCellValue(.FocusedRowHandle, PstrCampo, PstrValor)
				.SetFocusedRowCellValue(PstrCampo, PstrValor)

				'.PostEditor()

			End If

		End With

	End Sub

	Public Sub SetOpcionesDocumento()
		With Me.GridView1
			'Dim fuente As String
			'Dim tam As Single

			'fuente = GridView1.Appearance.HeaderPanel.Font.Name
			'tam = GridView1.Appearance.HeaderPanel.Font.Size


			.ColumnPanelRowHeight = Cl_FuncionesBD.GetEmpresaCampoInteger("IntGridAltoTit")
			.RowHeight = Cl_FuncionesBD.GetEmpresaCampoInteger("IntGridAltoFila")
			'.Appearance.Row.Font = Cl_Funciones.TipoDeletra(False)
			'.Appearance.HeaderPanel.Font = Cl_Funciones.TipoDeletra(False)
			.Appearance.Row.Font = Cl_VariablesGlobales.FuenteDoc
			.Appearance.HeaderPanel.Font = Cl_VariablesGlobales.FuenteDoc


			.BestFitColumns()


		End With
		With Me.GridView1.OptionsView
			.ColumnAutoWidth = Cl_FuncionesBD.GetEmpresaCampoBoolean("IntGridAltoAnchar")
		End With
	End Sub

	Private Sub EvaluarEdicion()
		If Cl_VariablesGlobales.IdEdicion < P_Edicion Then
			Me.Enabled = False
			'Me.ToolTip = "Opción no Permitida para esta Edición"
		End If
	End Sub
	Public Sub SetPermisosGrid(ByVal POpcion As String)
		Dim DtPermisos As New DataTable
		Dim i, n As Integer
		DtPermisos = Cl_Versiones.OpcionesxForm(POpcion)
		'Dim editar, ingresar, eliminar, anular, imprimir, gestionar As Boolean
		n = DtPermisos.Rows.Count
		Try


			If n > 0 Then
				For i = 0 To n - 1
					editar = DtPermisos.Rows(i).Item("Editar")
					ingresar = DtPermisos.Rows(i).Item("ingresar")
					eliminar = DtPermisos.Rows(i).Item("Eliminar")
					anular = DtPermisos.Rows(i).Item("Anular")
					imprimir = DtPermisos.Rows(i).Item("imprimir")
					gestionar = DtPermisos.Rows(i).Item("Gestion")
					Me.SoloLectura = True
					Me.Adicionar = False
					Me.GridView1.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False
					Me.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False



					If editar Then
						Me.SoloLectura = False
						Me.Adicionar = False
						Me.GridView1.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False
						Me.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False
					End If
					If ingresar Then
						'Me.SoloLectura = False
						Me.GridView1.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.True
						Me.Adicionar = True
						'Me.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True
					End If

					If eliminar Then
						'Me.SoloLectura = False
						Me.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True
					End If


					If gestionar Then
						Me.SoloLectura = False
						Me.GridView1.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.True
						Me.GridView1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True
						Me.Adicionar = True
						Exit For
					End If
					If imprimir Then
						Me.SoloLectura = False
					End If
				Next
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Private Sub GridView1_ShowingEditor(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles GridView1.ShowingEditor
		If Me.GridView1.IsNewItemRow(Me.GridView1.FocusedRowHandle) Then
			If Adicionar = False Then
				e.Cancel = True
			End If
		End If
	End Sub
	Public Sub GeneraID(PFila As Integer)
		With Me.GridView1
			Me.SetVrDefectoGrid("IdRegistro", PFila, True, True, False)
		End With

	End Sub
	Public Sub ReorganizaID()
		Dim j As Integer
		Dim TieneIdx As Boolean = False
		Try
			With Me.GridView1
				TieneIdx = TieneUnId()
				If .DataRowCount > 0 And TieneIdx Then
					'For j = 0 To Me.GridView1.DataRowCount - 1
					For j = FilaActual To Me.GridView1.DataRowCount - 1
						.FocusedRowHandle = j
						GeneraID(j + 1)
					Next
					.FocusedRowHandle = FilaActual
				End If
			End With
		Catch ex As Exception
		End Try
	End Sub

	Public Function TieneUnId() As Boolean
		Dim j As Integer
		Dim TieneId As Boolean = False
		Try
			With Me.GridView1

				For j = 0 To Me.GridView1.Columns.Count - 1
					If .Columns(j).Name = "colIdRegistro" Then
						TieneId = True
						j = Me.GridView1.Columns.Count - 1
					End If
				Next


			End With
			Return TieneId
		Catch ex As Exception
			Return False
		End Try
	End Function

	Private Sub GridView1_RowDeleted(sender As Object, e As RowDeletedEventArgs) Handles GridView1.RowDeleted
		RaiseEvent EliminaFila(sender, e)
	End Sub

	Private Sub GridView1_CellValueChanged(sender As Object, e As Views.Base.CellValueChangedEventArgs) Handles GridView1.CellValueChanged
		'Dim e1 As DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs
		'e1 = New DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs(ColumnasAnt(e.Value))
		'Validar(Me, e1)
	End Sub

	Private Sub GridView1_CustomRowCellEdit(sender As Object, e As CustomRowCellEditEventArgs) Handles GridView1.CustomRowCellEdit
		RaiseEvent PersonalizaCelda(sender, e)
	End Sub

	Private Sub GridView1_RowStyle(sender As Object, e As DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs) Handles GridView1.RowStyle
		RaiseEvent RowStyle(sender, e)
	End Sub
End Class
