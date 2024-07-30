'Option Strict On
Option Explicit On

Public Class FrmGrillaSel
    Dim Cmd1 As Cl_EjecutarSQL
    Dim lector1 As BindingSource
    Dim Tipo As Byte
    Dim StrSql As String
    Dim Columna As Byte = 0
    Dim NumColumnas As Byte = 2
    Dim Origen As Byte
    Dim CargarTodo As Boolean = False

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

        'Cl_VariablesGlobales.BolConsultaMaximiza = False
        If Cl_VariablesGlobales.BolMaximizaConsulta Then

            Me.WindowState = FormWindowState.Maximized
        Else
            Me.WindowState = FormWindowState.Normal
            Me.Height = 587
            Me.Width = 670

        End If

        Cl_FuncionesForms.CursorNoEspera(Me)

        Cl_FuncionesForms.CentrarForma(Me)
        Cmd1 = New Cl_EjecutarSQL()
        lector1 = New BindingSource
        Cargar()

        'Se envia teclas para refrescar el cuadro de busqueda del grid



        'System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Hand
    End Sub
    Public Sub Cargar()
        Dim Columnas As Integer
        Try
            Cl_Funciones.IniciarBarrarProgreso("Cargando Datos", True, False)
            StrSql = Cl_Funciones.SqlTabla(Cl_VariablesGlobales.GStrTabla, Tipo, NumColumnas)

            Dim Existe As Boolean = False
            Dim Tabla As New DataTable()

            If StrSql <> "" Then
                'Consultamos en el Dataset en Memoria, si no esta presionando Shift
                'Si el parametros Maestros en Memoria esta Marcando

                'Se crea una lista de tablas reservadas que  pueden estar en memoria porque los datos son dinamicos
                Dim ListTablasReservadas As New List(Of String)

                ' ListTablasReservadas.Add("TblTransacciones")
                ListTablasReservadas.Add("TblTerceros")
                ListTablasReservadas.Add("TblProductos")

                Dim TblReserva As Boolean = ListTablasReservadas.Contains(Cl_VariablesGlobales.GStrTabla)

                If TblReserva Then
                    If CargarTodo = False And Cl_VariablesGlobales.IntMaestrosEnMemoria Then
                        For Each item As DataTable In Cl_VariablesGlobales.lectorGlobal.Tables
                            If item.TableName = Cl_VariablesGlobales.GStrTabla Then
                                lector1.DataSource = item
                                'Si la tabla existe en el dataset Global, entonces coloco la variable en true para no consultarla nuevamente. 
                                Existe = True
                                Exit For
                            End If
                        Next
                    End If
                Else
                    Existe = False
                End If
                'Si el parametro Maestros en Memoria se cambia en tiempo de ejecución, se debe recargar la data.
                If Existe = False Then
                    Tabla = Cmd1.SelectSqlDataSet(StrSql, Cl_VariablesGlobales.GStrTabla).Tables(Cl_VariablesGlobales.GStrTabla)
                    lector1.DataSource = Tabla.Copy()
                End If
            Else
                lector1.DataSource = Cl_Funciones.GetDatosFijos(Cl_VariablesGlobales.GStrTabla)
                Columna = 1
            End If

            Cl_Funciones.PararBarraProgreso()

            DgrDetalle.DataSource = lector1


            With DgrDetalle.GridView1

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
                'se consulta si se tiene mas de 5 columnas para que el formulario se muestre mas grande teniendo en cuenta que no tenga maximiza consulta.
                If Columnas >= 5 Then
                    If Cl_VariablesGlobales.BolMaximizaConsulta Then

                        Me.WindowState = FormWindowState.Maximized
                    Else
                        Me.WindowState = FormWindowState.Normal
                        Me.Height = 587
                        Me.Width = 948
                    End If

                End If

                If Columnas >= 10 Then
                    If Cl_VariablesGlobales.BolMaximizaConsulta Then

                        Me.WindowState = FormWindowState.Maximized
                    Else
                        'Se obtiene medidas de la pantalla
                        Dim screenWidth As Integer = Screen.PrimaryScreen.Bounds.Width
                        Dim screenHeight As Integer = Screen.PrimaryScreen.Bounds.Height

                        Me.WindowState = FormWindowState.Normal
                        Me.Height = 587
                        Me.Width = 1150
                        'Se centra la ventana en funcion de las medidas de la pantalla
                        Me.Location = New System.Drawing.Point((screenWidth - Me.Width) \ 2, (screenHeight - Me.Height) \ 2)
                    End If
                End If

                J = Nothing

                '.OptionsSelection.MultiSelect = False
                'selectedFilterOperation
                .OptionsView.ShowAutoFilterRow = True
                .OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.Never
                .OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False
                .OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False
                .Columns(Tipo).SortOrder = DevExpress.Data.ColumnSortOrder.Ascending
                .OptionsBehavior.Editable = False
                .OptionsNavigation.UseTabKey = True

                Select Case Origen
                    Case 1
                        .OptionsSelection.MultiSelect = True
                        .OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.RowSelect
                End Select

                DgrDetalle.ForceInitialize()
                DgrDetalle.Formatogrid(False)

                If Not Existe Then

                    Select Case Cl_VariablesGlobales.GStrTabla
                        Case "TblTerceros", "TblTercerosMaestro"
                            .Columns(0).Width = 80
                            .Columns(1).Width = 400
                        Case "TblProductos", "TblProductosPr"
                            .Columns(0).Width = 120
                            .Columns(1).Width = 400
                        Case Else
                            .BestFitColumns()
                    End Select

                    'se evalua la propiedad de la columna 2 si existe, se coloca un try pra que no muestre mensaje
                    Try
                            Select Case .Columns(2).Name
                                Case "colCodigoalt"
                                    .Columns(2).Width = 120
                                Case "colDato1"
                                    .Columns(2).Width = 400
                            End Select

                        Catch ex As Exception

                        End Try




                        ' If Cl_VariablesGlobales.BolTerceroConsultaDato1A And ( Or Cl_VariablesGlobales.GStrTabla = "TblTerceros") Then
                        '        .Columns(2).Width = 400
                        'End If
                        For J = 0 To .Columns.Count - 1
                        'If .Columns(J).Width > 400 Then
                        '    .Columns(J).Width = 400
                        'End If
                        If StrSql <> "" Then
                            Tabla.Columns(J).ExtendedProperties.Add("Col" & J, .Columns(J).Width)
                        End If
                    Next
                    J = Nothing
                    'Si el parametro Maestro en Memoria esta activo, entonces guardo la tabla en memoria
                    If Cl_VariablesGlobales.IntMaestrosEnMemoria Then
                        Try
                            Cl_VariablesGlobales.lectorGlobal.Tables.Remove(Cl_VariablesGlobales.GStrTabla)
                        Catch ex As Exception
                        End Try
                        Cl_VariablesGlobales.lectorGlobal.Tables.Add(Tabla.Copy())
                    End If
                Else
                    If StrSql <> "" Then
                        For J = 0 To .Columns.Count - 1
                            .Columns(J).Width = Cl_VariablesGlobales.lectorGlobal.Tables.Item(Cl_VariablesGlobales.GStrTabla).Columns(J).ExtendedProperties("Col" & J).ToString()
                        Next
                        J = Nothing
                    End If
                End If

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

    Private Sub DgrDetalle_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles DgrDetalle.DoubleClick
        With DgrDetalle.GridView1
            .SelectRow(.FocusedRowHandle)


            Seleccionar()

        End With
    End Sub



    Private Sub DgrDetalle_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DgrDetalle.KeyDown, DgrDetalle.EditorKeyDown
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

    Public Sub New(ByVal POrigen As Byte, Optional ByVal RecargarTodo As Boolean = False)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()
        Origen = POrigen
        CargarTodo = RecargarTodo
        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    End Sub
End Class

