Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.Utils
Imports DevExpress.Data
Imports DevExpress.XtraGrid
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class HgiText

    Inherits DevExpress.XtraEditors.TextEdit
    Event TeclaEnter(ByVal Sender As System.Object)

    'Private objHgiNavegar As New HgiNavegar
    Private objHgiNavegar As HgiNavegar
    Private objDefecto As Byte = 0
    Private objTabla As String = ""
    Private ObjTipoDato As TipoDatos = TipoDatos.Texto
    Private ObjAceptaDigitos As AceptaDigitos = AceptaDigitos.Todos
    Private _Muestra As Boolean = True
    Private _Edicion As Integer = 1

    Public Enum TipoDatos
        Texto      'Solo Letras 
        Cantidad   'Cantidades
        Precio   'Precios
        Valor   'Valores
        ValorDet   'Valores Detalle
        Porcentaje2   'Porcentaje
        Porcentaje3   'Porcentaje
        Entero   'Valores
        Libre   'Valores
        NumSf   'Valores

    End Enum
    Public Enum AceptaDigitos
        Todos      'Solo Letras 
        SoloNumeros   'Cantidades
        TextoSinComilla   'Texto son comilla
        TextoSinOperadores   'Texto sin los simbolos del + - * / &

    End Enum

    Public Property P_Edicion() As Integer
        Get
            Return _Edicion
        End Get
        Set(ByVal Value As Integer)
            _Edicion = Value
            EvaluarEdicion()

        End Set
    End Property
    Public Property P_HgiNavegar() As HgiNavegar
        Get
            Return objhginavegar
        End Get
        Set(ByVal Value As HgiNavegar)
            objhginavegar = Value
        End Set
    End Property
    Public Property P_Muestra() As Boolean
        Get
            Return _Muestra
        End Get
        Set(ByVal Value As Boolean)
            _Muestra = Value
        End Set
    End Property
    Public Property P_Tabla() As String
        Get
            Return objTabla
        End Get
        Set(ByVal Value As String)
            objTabla = Value
        End Set
    End Property
    Public Property P_Defecto() As Byte
        Get
            Return objDefecto
        End Get
        Set(ByVal Value As Byte)
            objDefecto = Value
            Mdefecto()
        End Set
    End Property
    Public Property TipoDato() As TipoDatos
        Get
            Return ObjTipoDato

        End Get
        Set(ByVal Value As TipoDatos)
            ObjTipoDato = Value
            EvaluarTipoDato()

        End Set
    End Property
    Public Property AceptaDigito() As AceptaDigitos
        Get
            Return ObjAceptaDigitos

        End Get
        Set(ByVal Value As AceptaDigitos)
            ObjAceptaDigitos = Value
            'EvaluarTipoDato()

        End Set
    End Property

    Sub New()
        Mdefecto()


    End Sub

    Private Sub HgiText_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.GotFocus
        Me.SelectAll()

    End Sub



    Private Sub HgiText_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        Dim Pbusq As Boolean = True
		Dim Vtabla As String = ""

		Dim Shift As Short = e.KeyData \ &H10000
		Try
            If objHgiNavegar.CmdGrabar.Enabled = False Then

                Select Case e.KeyCode
                    Case Keys.F3
                        Try
                            Cl_VariablesGlobales.CampoActual = Me.DataBindings(0).BindingMemberInfo.BindingField
                            If e.Shift = False Then
                                objHgiNavegar.Lector.RemoveFilter()
                                objHgiNavegar.formBuscar.FilterControl1.FilterString = ""
                            End If

                            If Cl_VariablesGlobales.CampoActual = "Codigo" And Pbusq = False Then
                                If objHgiNavegar.formBuscar.FilterControl1.FilterString = "" Then
                                    objHgiNavegar.formBuscar.FilterControl1.FilterString = " and [" & Cl_VariablesGlobales.CampoActual & "] = ?"
                                Else
                                    objHgiNavegar.formBuscar.FilterControl1.FilterString += " and [" & Cl_VariablesGlobales.CampoActual & "] = ?"
                                End If

                            Else
                                If objHgiNavegar.formBuscar.FilterControl1.FilterString = "" Then
                                    objHgiNavegar.formBuscar.FilterControl1.FilterString = "Contains([" & Cl_VariablesGlobales.CampoActual & "],null)"

                                Else
                                    objHgiNavegar.formBuscar.FilterControl1.FilterString += " and [" & Cl_VariablesGlobales.CampoActual & "] like '% %'"
                                End If

                            End If

                            objHgiNavegar.formBuscar.FilterControl1.Select()
                            objHgiNavegar.Buscar()
                        Catch ex As Exception
                        End Try





                    Case Keys.PageDown
                        Cl_VariablesGlobales.CampoActual = Me.DataBindings(0).BindingMemberInfo.BindingField
                        objHgiNavegar.Lector.Sort = Cl_VariablesGlobales.CampoActual

                    Case Keys.PageUp
                        Cl_VariablesGlobales.CampoActual = Me.DataBindings(0).BindingMemberInfo.BindingField
                        objHgiNavegar.Lector.Sort = Cl_VariablesGlobales.CampoActual & " DESC"


                End Select


                If (e.KeyCode = Keys.F4 Or e.KeyCode = Keys.F5 Or e.KeyCode = Keys.F6) Then
                    If objHgiNavegar.CmdGrabar.Enabled = False Then



                        Cl_VariablesGlobales.GStrDatoCombo = ""


                        Select Case e.KeyCode
                            Case Keys.F4
                                Vtabla = Cl_FuncionesTexto.ExtraerPalabra(objTabla, 1)
                            Case Keys.F5
                                Vtabla = Cl_FuncionesTexto.ExtraerPalabra(objTabla, 2)
                            Case Keys.F6
                                Vtabla = Cl_FuncionesTexto.ExtraerPalabra(objTabla, 3)

                        End Select


                        If Vtabla <> "" Then

                            Try
                                Try
                                    Cl_VariablesGlobales.CampoActual = Me.DataBindings(0).BindingMemberInfo.BindingField
                                Catch ex As Exception

                                End Try

								If Vtabla.Equals("TblProductosPr")
									Cl_VariablesGlobales.BodegaActual =	Cl_FuncionesBD.GetEmpresaCampoString("TblBodegasDef")
								End If

								Dim Techa_Shift As Boolean = IIf(Shift = 1, True, False)

								Cl_Funciones.LlamarFrmCombo1a(Vtabla, "D", Me.Text, "", "", 0, Techa_Shift)
								'Me.Text = Cl_VariablesGlobales.GStrDatoCombo
								Select Case Vtabla
                                    Case "TblProductos"
                                        'Cl_VariablesGlobales.GStrDatoCombo = Cl_FuncionesBD.GetProductoItem(Me.Text)
                                        Cl_VariablesGlobales.GStrDatoCombo = Cl_FuncionesBD.GetProductoItem(Cl_VariablesGlobales.GStrDatoCombo)
                                        'Me.Text = Cl_VariablesGlobales.GStrDatoCombo
                                End Select



                            Catch ex As Exception

                            End Try
                            objHgiNavegar.formBuscar.FilterControl1.FilterString = Nothing
                            If Len(Cl_VariablesGlobales.GStrDatoCombo) > 0 Then
                                Me.Text = Cl_VariablesGlobales.GStrDatoCombo

                                Select Case Cl_VariablesGlobales.CampoActual
                                    Case Nothing
                                    Case "Codigo"
                                        objHgiNavegar.formBuscar.FilterControl1.FilterString = "[" & Cl_VariablesGlobales.CampoActual & "] = '" & Cl_VariablesGlobales.GStrDatoCombo & "'"
                                    Case Else
                                        objHgiNavegar.formBuscar.FilterControl1.FilterString = "[" & Cl_VariablesGlobales.CampoActual & "] like '% %'"
                                End Select
                            End If
                            'If Cl_VariablesGlobales.CampoActual = "Codigo" Then
                            '    objhginavegar.formBuscar.FilterControl1.FilterString = "[" & Cl_VariablesGlobales.CampoActual & "] = '" & Cl_VariablesGlobales.GStrDatoCombo & "'"
                            'Else
                            '    objhginavegar.formBuscar.FilterControl1.FilterString = "[" & Cl_VariablesGlobales.CampoActual & "] like '% %'"
                            'End If
                            Try
                                objHgiNavegar.Buscar(False)
                                'If Len(Me.Text) = 0 Then
                                'Me.Text = "0"
                                'End If

                            Catch ex As Exception

                            End Try
                        Else
                            Vtabla = ""
                        End If

                    End If
                End If
            End If

        Catch ex As Exception
            'Cl_Funciones.DesplegarError(ex)

        End Try

    End Sub

    Private Sub HgiText_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress
        Dim Caracter As String
        Caracter = e.KeyChar
        If Asc(e.KeyChar) = Keys.Enter Then
            If Len(Me.ErrorText) = 0 Then
                RaiseEvent TeclaEnter(sender)
            End If

        End If

        Select Case AceptaDigito
            Case AceptaDigitos.SoloNumeros
                e.Handled = True
                If Char.IsDigit(e.KeyChar) Then
                    e.Handled = False
                End If
                If Char.IsControl(e.KeyChar) Then
                    e.Handled = False
                End If
            Case AceptaDigitos.TextoSinComilla
                'Dim caracteres() As String = {"'", "/", "."}
                'If Array.IndexOf(caracteres, Caracter) >= 0 Then
                '    e.Handled = True
                'End If
                Select Case Caracter
                    Case "'", """"
                        e.Handled = True

                End Select

            Case AceptaDigitos.TextoSinOperadores
                e.Handled = False
                'Select Case Caracter
                '    Case "'", """", "+", "-", " ", "/", "*",
                '        e.Handled = True

                'End Select
                If Caracter = " " Or Caracter = "+" Or Caracter = "-" Or Caracter = "/" Or Caracter = "*" Or Caracter = "&" Or Caracter = "!" Then
                    e.Handled = True

                End If

        End Select
        'MessageBox.Show(Asc(e.KeyChar))
        'Select Case AceptaDigito
        '    Case AceptaDigitos.SoloNumeros
        '        If Char.IsDigit(e.KeyChar) Then
        '            e.Handled = False
        '        ElseIf Char.IsControl(e.KeyChar) Then
        '            e.Handled = False
        '        Else
        '            e.Handled = True
        '        End If

        'End Select

    End Sub
    Public Overridable Sub Mdefecto()
        Try
            Me.EnterMoveNextControl = True

            'objDefecto = 1
            If objDefecto = 1 Then


                Me.InitializeDefault()
                Me.Properties.Appearance.Font = Cl_VariablesGlobales.FuenteGral
                Me.Font = Cl_VariablesGlobales.FuenteGral
                Me.MinimumSize = Cl_VariablesGlobales.Tamano
                Me.Height = Cl_VariablesGlobales.Tamano.Height
                Me.Properties.Appearance.BackColor = Cl_VariablesGlobales.ColorFActivo
                Me.Properties.Appearance.ForeColor = Cl_VariablesGlobales.ColorTActivo

                Me.Properties.AppearanceFocused.BackColor = Cl_VariablesGlobales.ColorFFoco
                Me.Properties.AppearanceFocused.ForeColor = Cl_VariablesGlobales.ColorTFoco


                Me.Properties.AppearanceReadOnly.BackColor = Cl_VariablesGlobales.ColorFSoloLectura
                Me.Properties.AppearanceReadOnly.ForeColor = Cl_VariablesGlobales.ColorTSoloLectura


                Me.Properties.AppearanceDisabled.BackColor = Cl_VariablesGlobales.ColorFInactivo
                Me.Properties.AppearanceDisabled.ForeColor = Cl_VariablesGlobales.ColorTInactivo




                Me.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
                'Me.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Default
                Me.EnterMoveNextControl = True
                'MessageBox.Show(Me.Name)

            End If

        Catch ex As Exception

        End Try
    End Sub
    Private Sub EvaluarTipoDato()
        Select Case TipoDato
            Case TipoDatos.Cantidad
                Try
                    Me.Properties.Mask.EditMask = Cl_VariablesGlobales.RepFormatoCantidad.DisplayFormat.FormatString
                Catch ex As Exception

                End Try

            Case TipoDatos.Precio
                Me.Properties.Mask.EditMask = Cl_VariablesGlobales.FormatoPrecio
            Case TipoDatos.Valor
                Try
                    Me.Properties.Mask.EditMask = Cl_VariablesGlobales.RePFormatoValorTot.DisplayFormat.FormatString
                Catch ex As Exception

                End Try
            Case TipoDatos.ValorDet
                Try
                    Me.Properties.Mask.EditMask = Cl_VariablesGlobales.RePFormatoValorDet.DisplayFormat.FormatString
                Catch ex As Exception

                End Try


            Case TipoDatos.Porcentaje2
                Try
                    Me.Properties.Mask.EditMask = Cl_VariablesGlobales.RepFormatoPorcentaje2.DisplayFormat.FormatString
                Catch ex As Exception
                End Try

            Case TipoDatos.Porcentaje3
                Me.Properties.Mask.EditMask = "p3"
            Case TipoDatos.Entero
                Me.Properties.Mask.EditMask = "n"
            Case TipoDatos.Texto
                Me.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None
                Me.Properties.Mask.EditMask = ""


            Case TipoDatos.NumSf
                Me.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
                Me.Properties.Mask.EditMask = "d"
                
            Case TipoDatos.Libre

            Case Else



        End Select
        If Me.Name = "TxtSubtotal" Then
            Me.Properties.Appearance.TextOptions.HAlignment = HorzAlignment.Near
        End If
        If TipoDato = TipoDatos.Texto Then
            Me.Properties.Appearance.TextOptions.HAlignment = HorzAlignment.Near
            Me.Properties.AppearanceReadOnly.TextOptions.HAlignment = HorzAlignment.Near





        Else
            Me.RightToLeft = RightToLeft.No
            Me.Properties.Appearance.TextOptions.HAlignment = HorzAlignment.Far
            Me.Properties.AppearanceReadOnly.TextOptions.HAlignment = HorzAlignment.Far
            Me.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
            Me.Properties.Mask.UseMaskAsDisplayFormat = True

        End If

    End Sub
    Private Sub EvaluarEdicion()

        If Cl_VariablesGlobales.IdEdicion < P_Edicion Then
            Me.Enabled = False
            'Me.ToolTip = "Opción no Permitida para esta Edición"
        End If
    End Sub
    Public Sub PonerFormato(ByVal PstrColumna As String, ByVal PFormato As DevExpress.XtraEditors.Repository.RepositoryItem)

        'With Me.GridView1.Columns(PstrColumna)
        '    .DisplayFormat.FormatType = PFormato.DisplayFormat.FormatType
        '    .DisplayFormat.FormatString = PFormato.DisplayFormat.FormatString
        '    .ColumnEdit = PFormato
        'End With
        'Me.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        'Me.Properties.Mask.EditMask = "d"
        Me.Properties.Mask.MaskType = PFormato.DisplayFormat.FormatType
        'Me.Properties.Mask.EditMask = PFormato




    End Sub

    'Private Sub HgiText_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles Me.Validating
    '    ValidarTexto(TryCast(sender, BaseEdit), True)


    'End Sub
    'Public Shared Sub ValidarTexto(ByRef control As BaseEdit, ByRef BolValidar As Boolean)
    '    Dim DxErrorProvider1 As New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
    '    BolValidar = True
    '    DxErrorProvider1.SetError(control, "")
    '    DxErrorProvider1.SetIconAlignment(control, ErrorIconAlignment.BottomRight)
    '    If Cl_FuncionesTexto.EstallenoCampo(control.Text) = False Then
    '        DxErrorProvider1.SetError(control, "El campo no puede estar vacio", ErrorType.Critical)
    '        control.Focus()
    '        BolValidar = False
    '        Exit Sub

    '    End If
    'End Sub
End Class
