'Option Strict On
Option Explicit On
Imports FworkHgi
Imports System.Xml
Imports DevExpress.XtraEditors
Imports System.Threading

''' <summary>
''' Combo de datos para consulta rápida
''' </summary>
''' <remarks>
''' Juan Carlos Cardona 15/04/2009
''' Juan Carlos Cardona 15/04/2009
''' </remarks>

Public Class HgiComboTabla
    Inherits System.Windows.Forms.UserControl
    Event TeclaEnter(ByVal Sender As System.Object)
    Event CambiaCodigo(ByVal Sender As System.Object)
    Event MostrarMaestro(ByVal sender As Object, ByVal e As KeyEventArgs)
    Event Cambia(ByVal sender As System.Object, ByVal e As EventArgs)
    'RaiseEvent Cambia(Me, New EventArgs)
    Event ClickMaestro(ByVal sender As System.Object, ByVal e As EventArgs)
    Event RecibeFoco(ByVal sender As System.Object, ByVal e As System.EventArgs)
    Event PierdeFoco(ByVal sender As System.Object, ByVal e As System.EventArgs)
    Event Valida(ByVal sender As System.Object, ByVal e As System.EventArgs)






#Region "Variables"


    ''' <summary>
    ''' Nombre de la tabla a buscar
    ''' </summary>
    ''' <remarks></remarks>
    Private _tabla As String
    Private _Grid As Boolean
    Private _ncampoDes As String
    Private _nReadOnly As Boolean
    Private _AnchoClave As Integer
    Private _Consulta As Boolean
    Private _Personaliza As Boolean
    Private _NcampoClave As String
    Private _toolTip As ToolTip
    Private _stt As DevExpress.Utils.SuperToolTipPreviewControl
    Private _Tactil As Boolean






    ''' <summary>
    ''' Nombre del lb para el título
    ''' </summary>
    ''' <remarks></remarks>
    Private _titulo As String = "Default" 'Nombre del lbl'

    ''' <summary>
    ''' Nombre de la opción a ejecutar en el botón de comando'
    ''' </summary>
    ''' <remarks></remarks>
    Private _pOpcion As String = "Default"

    Private _Frm As Form
    Private _Edicion As Integer = 1
    Public Property P_Edicion() As Integer
        Get
            Return _Edicion
        End Get
        Set(ByVal Value As Integer)
            _Edicion = Value
            EvaluarEdicion()

        End Set
    End Property
    Public Property P_STT() As DevExpress.Utils.SuperToolTipPreviewControl
        Get
            '_stt.Detalle.Text = "Muestra los datos"
            Return _stt
        End Get
        Set(ByVal Value As DevExpress.Utils.SuperToolTipPreviewControl)

            _stt = Value



        End Set
    End Property
    Public Property P_Tooltip() As ToolTip
        Get
            Return _toolTip
        End Get
        Set(ByVal Value As ToolTip)
            _toolTip = Value


        End Set
    End Property

    Public Property titulo() As String
        Get
            titulo = _titulo
        End Get
        Set(ByVal Value As String)
            _titulo = Value
            LblNombre.Text = Value
        End Set
    End Property
    ''' <summary>
    ''' Tabla a manejar
    ''' </summary>
    ''' <value>String</value>
    ''' <returns>String</returns>
    ''' <remarks>Fecha: 26/03/2009 Por:Juan Carlos Cardona </remarks>
    Public Property Tabla() As String
        Get
            Tabla = _tabla
        End Get
        Set(ByVal Value As String)
            _tabla = Value
            AnchoTabla()
        End Set
    End Property
    ''' <summary>
    ''' Si solo
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property _EsConsulta() As Boolean
        Get
            _EsConsulta = _Consulta
        End Get
        Set(ByVal Value As Boolean)
            _Consulta = Value
        End Set
    End Property

    Public Property _EsGrid() As Boolean
        Get
            _EsGrid = _Grid
        End Get
        Set(ByVal Value As Boolean)
            _Grid = Value
        End Set
    End Property
    Public Property _EsPersonaliza() As Boolean
        Get
            _EsPersonaliza = _Personaliza
        End Get
        Set(ByVal Value As Boolean)
            _Personaliza = Value
        End Set
    End Property
    Public Property _EsTactil() As Boolean
        Get
            _EsTactil = _Tactil
        End Get
        Set(ByVal Value As Boolean)
            _Tactil = Value
        End Set
    End Property


    ''' <summary>
    ''' Campo descripcion
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property CampoDes() As String
        Get
            CampoDes = _ncampoDes
        End Get
        Set(ByVal Value As String)
            _ncampoDes = Value
        End Set
    End Property
    Public Property PReadOnly() As Boolean
        Get
            PReadOnly = _nReadOnly
        End Get
        Set(ByVal Value As Boolean)
            _nReadOnly = Value
            TxtClave.Properties.ReadOnly = _nReadOnly
            CboDatos.Properties.ReadOnly = _nReadOnly
            LblNombre.Enabled = Not _nReadOnly
        End Set
    End Property
    Public Property CampoClave1() As String
        Get
            CampoClave1 = _NcampoClave
        End Get
        Set(ByVal Value As String)
            _NcampoClave = Value
            Me.CboDatos.Properties.Items.Clear()

        End Set
    End Property

#End Region

#Region "Contructores"
    Public Sub New()
        ' Llamada necesaria para el Diseñador de Windows Forms.

        InitializeComponent()
        TxtClave.P_HgiNavegar = TxtClave.P_HgiNavegar
        'Me.TxtClave.Font = Cl_VariablesGlobales.Fuente
        'Me.TxtClave.MaximumSize = Cl_VariablesGlobales.Tamano
        'Me.TxtClave.Height = Cl_VariablesGlobales.Tamano.Height

        'Me.CboDatos.Font = Cl_VariablesGlobales.Fuente
        'Me.CboDatos.MaximumSize = Cl_VariablesGlobales.Tamano
        'Me.CboDatos.Height = Cl_VariablesGlobales.Tamano.Height
        TxtClave.Mdefecto()

        CboDatos.Mdefecto()


        Me.TxtClave.Left = 72
        Me.CboDatos.TabStop = False



        'TxtClave.DataBindings.Clear()
    End Sub
#End Region

#Region "Metodos"

    'Cargar el control
    Private Sub HgiCombo_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        '_toolTip1.ShowAlways = True
        Me.LblNombre.Text = _titulo

        'Lista = ""
        'RangoI1 = ""
        'RangoF = ""
        'Cl_Funciones.LlenarCombo(CboDatos, _tabla, _ncampoDes)

        If _Consulta = True Then
            If TxtClave.Text = "" Then
                TxtClave.Text = "*"
            End If

        End If
        If _Personaliza Then

            Select Case Cl_VariablesGlobales.IntPersonalizacion
                Case Cl_VariablesGlobales._IntPersonalizacion.EStacionDeServicio
                    If _tabla = "TblCajas" Then
                        LblNombre.Text = "Isla"
                    End If
            End Select

        End If



    End Sub
    Public Sub AnchoTabla()
        Dim C(0) As String
        Dim Ancho As Integer
        Cl_Funciones.TablaCampo(_tabla, C, "", "", Ancho)
        If Ancho >= 0 Then
            TxtClave.Width = Ancho
        End If

        If _Grid = True Then
            CboDatos.Left = TxtClave.Left
            TxtClave.Visible = False
            TxtClave.Width = 0
        End If
        CboDatos.Left = TxtClave.Left + TxtClave.Width + 1
        CboDatos.Width = Me.Width - TxtClave.Left - TxtClave.Width - 2
    End Sub

    Private Sub CboDatos_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles CboDatos.Click
        'TxtClave.Text = Cl_Funciones.ConsultarCodigo(_tabla, CboDatos.Text, _ncampoDes, "")
        'RaiseEvent Cambia(Me, New EventArgs)
    End Sub



    '//////////////////////////////////
    'Eventos del combo de datos
    '//////////////////////////////////
    Private Sub CboDatos_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles CboDatos.Enter
        If CboDatos.Properties.Items.Count = 0 Then
            CboDatos.Tag = CampoClave1

            Cl_Funciones.LlenarCombo(CboDatos, _tabla, _ncampoDes)
        End If
    End Sub

    Private Sub CboDatos_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CboDatos.KeyDown
        Dim KeyCode As Integer = e.KeyCode
        Dim Shift As Integer = e.KeyData \ &H10000
        'Si presionan Enter
        If KeyCode = Keys.Enter Then
            TxtClave.Text = Cl_Funciones.ConsultarCodigo(_tabla, CboDatos.Text, _NcampoClave, "", _ncampoDes)
        End If
    End Sub

    Private Sub CboDatos_KeyPress(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.KeyPressEventArgs) Handles CboDatos.KeyPress
        Dim KeyAscii As Integer = Asc(eventArgs.KeyChar)
        If KeyAscii = 13 Then
            TxtClave.Text = Cl_Funciones.ConsultarCodigo(_tabla, CboDatos.Text, _NcampoClave, "", _ncampoDes)
            TxtClave.Focus()
        End If
    End Sub

    Private Sub CboDatos_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboDatos.SelectedIndexChanged
        'TxtClave.Text = Cl_Funciones.ConsultarCodigo(_tabla, CboDatos.Text, _ncampoDes, "")
        'RaiseEvent Cambia(Me, New EventArgs)
    End Sub

    Private Sub TxtClave_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TxtClave.GotFocus
        RaiseEvent RecibeFoco(sender, e)
    End Sub


    '//////////////////////////////////
    'Eventos del campo de texto
    '//////////////////////////////////
    'Private Sub TxtTercero_KeyPress(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.KeyPressEventArgs) Handles TxtTercero.KeyPress

    Private Sub TxtClave_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtClave.TextChanged
        Dim Simbolo As String


        Simbolo = Microsoft.VisualBasic.Left(TxtClave.Text, 1)
        If _tabla = "TblEdiciones" Then
            If Simbolo = "-" Then
                Simbolo = ""
            End If
        End If


        Select Case TxtClave.Text
            Case "*V", "*v"
                CboDatos.Text = "Ventas"
            Case Else
                Select Case Simbolo
                    Case "*"
                        CboDatos.Text = "Todos"
                    Case "("
                        CboDatos.Text = "Algunos"
                    Case ")"
                        CboDatos.Text = "No Algunos"

                    Case "-"
                        CboDatos.Text = "Rango"

                    Case "."
                        CboDatos.Text = "No Rango"
                    Case "="
                        CboDatos.Text = "Igual"
                    Case ":"
                        CboDatos.Text = "Diferente"
                    Case Else
                        If Cl_FuncionesTexto.EstallenoCampo(TxtClave.Text) Then

                            If _tabla <> "" Then
                                CboDatos.Text = Cl_Funciones.ConsultarDescripcion(_tabla, TxtClave.Text, _NcampoClave, _ncampoDes)
                            End If
                        Else
                            CboDatos.Text = ""
                        End If
                End Select
        End Select



        RaiseEvent Cambia(Me, New EventArgs)
    End Sub
    'Evento del boton para invocar el formulario
    Private Sub BtnMostrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        RaiseEvent ClickMaestro(Me, New EventArgs)
    End Sub

    Private Sub TxtClave_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TxtClave.KeyDown
        Dim KeyCode As Integer = e.KeyCode
        Dim Shift As Integer = e.KeyData \ &H10000
        Dim Pbusq As Boolean = True
        Dim ApCombo As Boolean = True



        If Not TxtClave.Properties.ReadOnly And _tabla <> "" Then
            If KeyCode = System.Windows.Forms.Keys.F1 Then
                RaiseEvent ClickMaestro(Me, New EventArgs)
            End If
            TxtClave.Text = Cl_Funciones.TeclaMaestro(_tabla, TxtClave.Text, _NcampoClave, _ncampoDes, KeyCode, 0, Shift)


            RaiseEvent MostrarMaestro(sender, e)
        End If
    End Sub

    Private Sub HgiCombo_Resize(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Resize
        CboDatos.Left = TxtClave.Left + TxtClave.Width + 1
        CboDatos.Width = Me.Width - TxtClave.Left - TxtClave.Width - 2
    End Sub

    Private Sub TxtClave_KeyPress1(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TxtClave.KeyPress
        If Asc(e.KeyChar) = Keys.Enter Then
            If Cl_FuncionesTexto.EstallenoCampo(TxtClave.Text) Then
                'CboDatos.Text = Cl_Funciones.ConsultarDescripcion(_tabla, TxtClave.Text, "", _ncampoDes)
            End If
            RaiseEvent TeclaEnter(Me)
        End If
    End Sub
    Private Sub HgiComboTabla_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles Me.Validating
        Dim VValor As String
        Dim StrFormulario As String

        StrFormulario = Me.ParentForm.Name
        VValor = TxtClave.Text

        Select Case Tabla
            Case "TblProductos"
                VValor = Cl_FuncionesBD.GetProductoItem(TxtClave.Text)
                Cl_VariablesGlobales.GStrCampoClave1 = VValor
            Case "TblTerceros"
                VValor = Cl_FuncionesBD.GetTerceroItem(TxtClave.Text)
            Case "TblTiposEvento"
                Cl_VariablesGlobales.GStrCampoClave1 = VValor
        End Select
        TxtClave.Text = VValor
        Cl_FuncionesTexto.ValidarComboTabla(TryCast(TxtClave, BaseEdit), DxErrorProvider1, _tabla, TxtClave.Text, _NcampoClave, Cl_VariablesGlobales.ValidaCampos, _EsConsulta, _EsGrid, StrFormulario)
        RaiseEvent Valida(sender, e)

    End Sub
#End Region

    Private Sub LblNombre_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LblNombre.Click

        'Cl_Funciones.MostrarMaestro(_tabla, "")

        Cl_Funciones.TeclaMaestro(Tabla, CampoClave1, "", "", System.Windows.Forms.Keys.F11, 0)
        Dim Evento As KeyEventArgs = New KeyEventArgs(Keys.F11)
        RaiseEvent MostrarMaestro(sender, Evento)

    End Sub

    Public Sub Primero()
        TxtClave.Text = Cl_Funciones.PrimerRegistroClave(_tabla, 0)
    End Sub
    Public Sub Ultimo()
        TxtClave.Text = Cl_Funciones.PrimerRegistroClave(_tabla, 1)
    End Sub
    Private Sub CboDatos_TeclaEnter(ByVal Sender As Object) Handles CboDatos.TeclaEnter
        TxtClave.Text = Cl_Funciones.ConsultarCodigo(_tabla, CboDatos.Text, _NcampoClave, "", _ncampoDes)
        RaiseEvent Cambia(Me, New EventArgs)
    End Sub


    Private Sub CboDatos_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CboDatos.TextChanged
        'TxtClave.Text = Cl_Funciones.ConsultarCodigo(_tabla, CboDatos.Text, _NcampoClave, _ncampoDes)
        'RaiseEvent Cambia(Me, New EventArgs)
        'TxtClave.Focus()
    End Sub

    Private Sub TxtClave_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TxtClave.LostFocus
        RaiseEvent PierdeFoco(sender, e)
    End Sub

    Private Sub TxtClave_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TxtClave.EditValueChanged
        Try

            RaiseEvent CambiaCodigo(Me)

            'Se excluye la tabla referencias ya que segun caso 486288 el cliente maneja espacios en el codigo de la referencia.
            If Me.Tabla <> "TblReferencias" Then
                TxtClave.Text = Cl_FuncionesTexto.QuitaEspaciosPF(TxtClave.Text).ToString
            End If

            If Me.Tabla = "TblTerceros" Then
                If Me.ParentForm.Name = "FrmDocumentos" Then
                    Dim PTexto As String = Cl_FuncionesBD.GetTerceroCampoString(TxtClave.EditValue, "StrOtrosDatos")
                    If Len(PTexto) > 0 Then
                        TxtClave.ForeColor = Color.Red
                        TxtClave.ToolTip = PTexto
                    Else
                        TxtClave.ForeColor = Color.Black
                        TxtClave.ToolTip = ""

                    End If

                End If
            End If

        Catch ex As Exception
            '    Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub
    Private Sub EvaluarEdicion()

        If Cl_VariablesGlobales.IdEdicion < P_Edicion Then
            Me.Enabled = False
            'Me.ToolTip = "Opción no Permitida para esta Edición"
        End If
    End Sub

    Private Sub TxtClave_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles TxtClave.Validating
        RaiseEvent Valida(sender, e)
    End Sub

    Private Sub TxtClave_DoubleClick(sender As Object, e As EventArgs) Handles TxtClave.DoubleClick
        If Not TxtClave.Properties.ReadOnly And _tabla <> "" And _Tactil = True Then
            TxtClave.Text = Cl_Funciones.TeclaMaestro(_tabla, TxtClave.Text, _NcampoClave, _ncampoDes, 115, 0)
        End If
    End Sub
End Class
