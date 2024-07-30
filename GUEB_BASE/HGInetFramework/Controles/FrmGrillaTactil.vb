'Option Strict On
Option Explicit On

Public Class FrmGrillaTactil
	Dim Cmd1 As Cl_EjecutarSQL
	Dim lector1 As BindingSource
	Dim Tipo As Byte
	Dim StrSql As String
	Dim Columna As Byte = 0
	Dim NumColumnas As Byte = 2
	Dim Origen As Byte

	Private Sub FrmGrilla_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
		Cmd1 = Nothing
		lector1 = Nothing

		Me.Dispose()

	End Sub

	Private Sub FrmGrilla_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
		Cmd1 = Nothing
		lector1 = Nothing

		Me.Dispose()
	End Sub

	Private Sub FrmCombo_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		Cl_VariablesGlobales.GStrDatoCombo = vbNullString

		If Cl_VariablesGlobales.BolMaximizaConsulta Then
			Me.WindowState = FormWindowState.Maximized
		Else
			Me.WindowState = FormWindowState.Normal
		End If

		Cl_FuncionesForms.CursorNoEspera(Me)

		Cl_FuncionesForms.CentrarForma(Me)
		Cmd1 = New Cl_EjecutarSQL()
		lector1 = New BindingSource


		Cargar()



		'System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Hand
	End Sub
	Public Sub Cargar()
		Dim Columnas As Integer
		Try
			Cl_Funciones.IniciarBarrarProgreso("Cargando Datos", True, False)
			StrSql = Cl_Funciones.SqlTabla(Cl_VariablesGlobales.GStrTabla, Tipo, NumColumnas)

			If StrSql <> "" Then

				'lector1 = New BindingSource
				lector1.DataSource = Cmd1.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
			Else
				'lector1 = New BindingSource
				lector1.DataSource = Cl_Funciones.GetDatosFijos(Cl_VariablesGlobales.GStrTabla)

				Columna = 1


			End If
			Cl_Funciones.PararBarraProgreso()

			DgrDetalle.DataSource = lector1
			With DgrDetalle.GridView1
				'.BestFitColumns()

				Dim J As Integer
				Columnas = .Columns.Count
				If NumColumnas > 0 Then
					For J = 1 To Columnas
						If J > NumColumnas Then
							.Columns(J - 1).Visible = False
						End If
					Next
					Columnas = NumColumnas

				End If

				J = Nothing


				.OptionsView.ShowAutoFilterRow = True
				.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.Never
				.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False
				.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False
				.Columns(Tipo).SortOrder = DevExpress.Data.ColumnSortOrder.Ascending
				.OptionsBehavior.Editable = False
				.OptionsNavigation.UseTabKey = False



				Select Case Origen
					Case 1
						.OptionsSelection.MultiSelect = True
						.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.RowSelect
				End Select

				DgrDetalle.GridView1.ScrollStyle = DevExpress.XtraGrid.Views.Grid.ScrollStyleFlags.None
				DgrDetalle.GridView1.VertScrollVisibility = DevExpress.XtraGrid.Views.Base.ScrollVisibility.Never
				DgrDetalle.AltoAnchoGrid(800, 800, 10)
				DgrDetalle.GridView1.RowHeight = 25
				.BestFitColumns()
				.FocusedRowHandle = DevExpress.XtraGrid.GridControl.AutoFilterRowHandle
				.FocusedColumn = .Columns(Tipo)

				System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Hand

			End With

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	Private Sub Seleccionar()
		Try
			Select Case Origen

				Case 0
					With DgrDetalle.GridView1
						Cl_VariablesGlobales.GStrDatoCombo = CStr(.GetRowCellValue(.FocusedRowHandle, .Columns(Columna)))
					End With
				Case 1
					Dim j As Long
					Cl_VariablesGlobales.GStrDatoCombo = vbNullString
					With DgrDetalle.GridView1
						For j = 0 To .RowCount
							If .IsRowSelected(j) Then
								If Len(Cl_VariablesGlobales.GStrDatoCombo) > 0 Then
									Cl_VariablesGlobales.GStrDatoCombo += ","

								End If
								Cl_VariablesGlobales.GStrDatoCombo += CStr(.GetRowCellValue(j, .Columns(Columna)))
							End If

						Next

					End With
				Case Else
					With DgrDetalle.GridView1
						Cl_VariablesGlobales.GStrDatoCombo = CStr(.GetRowCellValue(.FocusedRowHandle, .Columns(Columna)))
					End With



			End Select
			'Cmd = Nothing
			'lector = Nothing


		Catch ex As Exception
			Cl_VariablesGlobales.GStrDatoCombo = ""
		End Try

		Me.Close()
	End Sub

	Private Sub DgrDetalle_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs)
		With DgrDetalle.GridView1
			.SelectRow(.FocusedRowHandle)



		End With
	End Sub



	Private Sub DgrDetalle_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
		Try
			If e.KeyCode = Keys.Back Then
				Try
					With DgrDetalle.GridView1
						If .FocusedRowHandle <> DevExpress.XtraGrid.GridControl.AutoFilterRowHandle Then
							DgrDetalle.ForceInitialize()
							.FocusedRowHandle = DevExpress.XtraGrid.GridControl.AutoFilterRowHandle
							.ShowEditor()
							.EditingValue = ""
						End If

						'Texto = .EditingValue
						'.EditingValue = Microsoft.VisualBasic.Left(Texto, Len(Texto) - 1)


					End With
				Catch ex As Exception

				End Try
			End If
			If e.KeyCode = Keys.F4 Then
				Dim StrTexto As String

				With DgrDetalle.GridView1
					Tipo = .FocusedColumn.AbsoluteIndex
					StrTexto = CStr(.GetRowCellValue(DevExpress.XtraGrid.GridControl.AutoFilterRowHandle, .Columns(Tipo)))
					lector1.Filter = .Columns(Tipo).FieldName & " like '%" & StrTexto & "%'"
					.EditingValue = ""
				End With
			End If
			If e.KeyCode = Keys.Enter Then
				Seleccionar()
			End If
			If e.KeyCode = Keys.Escape Then
				Seleccionar()
			End If
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)


		End Try
	End Sub



	Public Sub New(ByVal POrigen As Byte)

		' Llamada necesaria para el Diseñador de Windows Forms.
		InitializeComponent()
		Origen = POrigen

		' Agregue cualquier inicialización después de la llamada a InitializeComponent().

	End Sub

	Private Sub BtnAceptar_Click(sender As Object, e As EventArgs) Handles BtnAceptar.Click
		Seleccionar()
	End Sub
End Class

