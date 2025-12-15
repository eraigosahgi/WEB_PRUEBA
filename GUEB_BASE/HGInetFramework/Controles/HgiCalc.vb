Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.Utils
Imports DevExpress.Data
Imports DevExpress.XtraGrid
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider

Public Class HgiCalc

    Inherits DevExpress.XtraEditors.CalcEdit
    Event TeclaEnter(ByVal Sender As System.Object)

    Private objhginavegar As HgiNavegar
    Private objDefecto1 As Byte = 0
    Private objTabla As String = ""
    Private ObjTipoDato As TipoDatos = TipoDatos.Texto
    Private _Edicion As Integer = 1
    Public Enum TipoDatos
        Texto      'Solo Letras 
        Cantidad   'Cantidades
        Precio   'Precios
        Valor   'Valores
        ValorDet   'Valores Detalle
        Porcentaje   'Porcenta
        Entero   'Valores
        Libre   'Valores
        NumSf   'Valores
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
            Return objDefecto1
        End Get
        Set(ByVal Value As Byte)
            objDefecto1 = Value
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



    Sub New()
        '        MyBase.New()


        Mdefecto()
        'Cl_VariablesGlobales.ColorActivo = Color.White
        'Cl_VariablesGlobales.ColorInActivo = Color.Beige
        'Cl_VariablesGlobales.ColorFoco = Color.AliceBlue

        'Me.Properties.Appearance.BackColor = Cl_VariablesGlobales.ColorActivo
        'Me.Properties.AppearanceReadOnly.BackColor = Cl_VariablesGlobales.ColorInActivo
        'Me.Properties.AppearanceFocused.BackColor = Cl_VariablesGlobales.ColorFoco
        'Me.Properties.AppearanceDisabled.BackColor = Cl_VariablesGlobales.ColorInActivo
        'Me.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        'Me.EnterMoveNextControl = True



    End Sub

    Private Sub HgiText_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.GotFocus
        Me.SelectAll()
    End Sub



    Private Sub HgiText_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        Dim Pbusq As Boolean = True
        Dim Vtabla As String = ""
        Try


            Select Case e.KeyCode
                Case Keys.F3
                    Try
                        Cl_VariablesGlobales.CampoActual = Me.DataBindings(0).BindingMemberInfo.BindingField
                        If e.Shift = False Then
                            objhginavegar.Lector.RemoveFilter()
                            objhginavegar.formBuscar.FilterControl1.FilterString = ""
                        End If

                        If Cl_VariablesGlobales.CampoActual = "Codigo" And Pbusq = False Then
                            If objhginavegar.formBuscar.FilterControl1.FilterString = "" Then
                                objhginavegar.formBuscar.FilterControl1.FilterString = " and [" & Cl_VariablesGlobales.CampoActual & "] = ?"
                            Else
                                objhginavegar.formBuscar.FilterControl1.FilterString += " and [" & Cl_VariablesGlobales.CampoActual & "] = ?"
                            End If

                        Else
                            If objhginavegar.formBuscar.FilterControl1.FilterString = "" Then
                                objhginavegar.formBuscar.FilterControl1.FilterString = "[" & Cl_VariablesGlobales.CampoActual & "] like '% %'"
                            Else
                                objhginavegar.formBuscar.FilterControl1.FilterString += " and [" & Cl_VariablesGlobales.CampoActual & "] like '% %'"
                            End If

                        End If

                        objhginavegar.formBuscar.FilterControl1.Select()
                        objhginavegar.Buscar()
                    Catch ex As Exception
                    End Try





                Case Keys.PageDown
                    Cl_VariablesGlobales.CampoActual = Me.DataBindings(0).BindingMemberInfo.BindingField
                    objhginavegar.Lector.Sort = Cl_VariablesGlobales.CampoActual

                Case Keys.PageUp
                    Cl_VariablesGlobales.CampoActual = Me.DataBindings(0).BindingMemberInfo.BindingField
                    objhginavegar.Lector.Sort = Cl_VariablesGlobales.CampoActual & " DESC"


            End Select


            If (e.KeyCode = Keys.F4 Or e.KeyCode = Keys.F5 Or e.KeyCode = Keys.F6) Then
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
                        Cl_VariablesGlobales.CampoActual = Me.DataBindings(0).BindingMemberInfo.BindingField
                        Cl_Funciones.LlamarFrmCombo1a(Vtabla, "D", "", "", "", 0)
                        Me.Text = Cl_VariablesGlobales.GStrDatoCombo
                    Catch ex As Exception

                    End Try
                    If Cl_VariablesGlobales.CampoActual = "Codigo" Then
                        objhginavegar.formBuscar.FilterControl1.FilterString = "[" & Cl_VariablesGlobales.CampoActual & "] = '" & Cl_VariablesGlobales.GStrDatoCombo & "'"
                    Else
                        objhginavegar.formBuscar.FilterControl1.FilterString = "[" & Cl_VariablesGlobales.CampoActual & "] like '% %'"
                    End If
                    Try
                        objhginavegar.Buscar(False)

                    Catch ex As Exception

                    End Try
                Else
                    Vtabla = ""
                End If


            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Sub HgiText_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress
        If Asc(e.KeyChar) = Keys.Enter Then
            RaiseEvent TeclaEnter(sender)
        End If
    End Sub
    Public Overridable Sub Mdefecto()
        Try
            Me.EnterMoveNextControl = True


            If objDefecto1 = 1 Then

                Try

                
                Me.InitializeDefault()
                Me.Properties.Appearance.Font = Cl_VariablesGlobales.FuenteGral
                Me.Font = Cl_VariablesGlobales.FuenteGral
                    Me.MinimumSize = Cl_VariablesGlobales.Tamano
                    Me.Height = Cl_VariablesGlobales.Tamano.Height
                Me.Properties.Appearance.BackColor = Cl_VariablesGlobales.ColorFActivo
                Me.Properties.Appearance.ForeColor = Cl_VariablesGlobales.ColorTActivo
                Me.Properties.AppearanceReadOnly.BackColor = Cl_VariablesGlobales.ColorFSoloLectura
                Me.Properties.AppearanceReadOnly.ForeColor = Cl_VariablesGlobales.ColorTSoloLectura
                Me.Properties.AppearanceFocused.BackColor = Cl_VariablesGlobales.ColorFFoco
                Me.Properties.AppearanceFocused.ForeColor = Cl_VariablesGlobales.ColorTFoco
                Me.Properties.AppearanceDisabled.BackColor = Cl_VariablesGlobales.ColorFInactivo
                Me.Properties.AppearanceDisabled.ForeColor = Cl_VariablesGlobales.ColorTInactivo
                Me.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
                'Me.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Default
                Me.EnterMoveNextControl = True
                    'MessageBox.Show(Me.Name)
                Catch ex As Exception

                End Try



                '.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                '.DisplayFormat.FormatString = Cl_VariablesGlobales.DecValor
                '.Mask.EditMask = Cl_VariablesGlobales.DecValor
                '.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric

                Me.Properties.ShowCloseButton = True
                Me.Properties.ValidateOnEnterKey = True
                Me.Properties.CloseUpKey = New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.Insert)
                Me.Properties.Buttons(0).Visible = False



                With Me.Properties
                    .DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                    .DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoCantidad
                    .Mask.EditMask = Cl_VariablesGlobales.FormatoCantidad
                    .Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
                    .ShowCloseButton = True
                    .ValidateOnEnterKey = True
                    .CloseUpKey = New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.Insert)
                    .Buttons(0).Visible = False
                End With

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
                    Me.Properties.Mask.EditMask = Cl_VariablesGlobales.RePFormatoValorDet.DisplayFormat.FormatString
                Catch ex As Exception

                End Try


            Case TipoDatos.Porcentaje
                Me.Properties.Mask.EditMask = "p2"
            Case TipoDatos.Entero
                Me.Properties.Mask.EditMask = "n"
            Case TipoDatos.Texto
                Me.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None
                Me.Properties.Mask.EditMask = ""
            Case TipoDatos.NumSf
                Me.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
                Me.Properties.Mask.EditMask = "d"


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
