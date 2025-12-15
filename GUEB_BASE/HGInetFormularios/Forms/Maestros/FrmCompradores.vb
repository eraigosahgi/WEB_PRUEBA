Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports HgiLibrerias

Public Class FrmCompradores
	Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
	''' <summary>
	''' Comando con dataset
	''' </summary>
	''' <remarks></remarks>
	Public CMD As Cl_EjecutarSQL

	''' <summary>
	''' Sql de la Maestra
	''' </summary>
	''' <remarks></remarks>
	Dim StrSql As String

	''' <summary>
	''' Binding Source
	''' </summary>
	''' <remarks></remarks>
	Public LECTOR As BindingSource
	''' <summary>
	''' Variable para validar todos los campos
	''' </summary>
	''' <remarks></remarks>
	Public BolValidar As Boolean

#End Region

#Region "Eventos Básicos que se deben implementar"

	''' <summary>
	''' Enlaza los datos a los diferentes Campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub FrmInicio(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		EnlazarDatos()
	End Sub

	''' <summary>
	''' Método general para cargar campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub EnlazarDatos()
		Me.Text = "Maestro de Compradores"
		StrSql = "SELECT Guid"
		StrSql += ",StrTipoId as TipoID "
		StrSql += ",IntIdentificacion as Identificacion "
		StrSql += ",StrNombres as Nombres "
		StrSql += ",StrApellidos as Apellidos "
		StrSql += ",StrTelefono as Telefono "
		StrSql += ",StrMail as Mail "
		StrSql += ",StrDireccion as Direccion "
		StrSql += ",StrCodPostal as CodPostal "
		StrSql += ",StrCiudad as Ciudad "
		'StrSql += ",DatFecha as Fecha "
		StrSql += ",StrClave as Clave "
		StrSql += ",StrCodClave as CodClave "
		StrSql += ",BitValidadoMail as ValidadoMail "
		StrSql += ",BitValidadoTercero as ValidadoTercero "
		StrSql += ",IntPerfil as Perfil "
		StrSql += " FROM TblEcommerceComprador"
		CMD = New Cl_EjecutarSQL(1)
		LECTOR = New BindingSource
		LECTOR.DataSource = CMD.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
		LECTOR.MoveFirst()



		With CboTipoId
			.DataBindings.Add("EditValue", LECTOR, "TipoId")
			.Properties.DisplayMember = "Codigo"
			.Properties.ValueMember = "Codigo"
			.Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoId")
			.Inicializa1()
		End With

		With HgiPerfilComprador
			.DataBindings.Add("EditValue", LECTOR, "Perfil")
			.Properties.DisplayMember = "Descripcion"
			.Properties.ValueMember = "Codigo"
			.Properties.DataSource = Cl_Funciones.GetDatosFijos("PerfilesComprador")
			.Inicializa1()
		End With


		'Enlace de datos
		txtIdentificacion.DataBindings.Add(New Binding("Text", LECTOR, "Identificacion", True))
		TxtNombres.DataBindings.Add(New Binding("Text", LECTOR, "Nombres", True))
		txtApellidos.DataBindings.Add(New Binding("Text", LECTOR, "Apellidos", True))
		TxtEmail.DataBindings.Add(New Binding("Text", LECTOR, "Mail", True))
		txtTelefono.DataBindings.Add(New Binding("Text", LECTOR, "Telefono", True))
		TxtDireccion.DataBindings.Add(New Binding("Text", LECTOR, "Direccion", True))
		CboCiudad.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Ciudad", True))
		CboCiudad.TxtClave.P_HgiNavegar = HgiNavegar1
		TxtCodPostal.DataBindings.Add(New Binding("Text", LECTOR, "CodPostal", True))
		ChkValidadoComoTercero.DataBindings.Add(New Binding("Checked", LECTOR, "ValidadoTercero", True))
		chkCorreoValidado.DataBindings.Add(New Binding("Checked", LECTOR, "ValidadoMail", True))
		txtClave.DataBindings.Add(New Binding("Text", LECTOR, "Clave", True))

		'Filtro por defecto del buscar
		Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

		'Enlazar grid
		HgiGrid1.DataSource = LECTOR
		HgiNavegar1.frm = Me
		HgiNavegar1.AsignarForma()
		Cl_FuncionesForms.CentrarForma(Me)

		FormatoGrid()
	End Sub

	Public Sub Editar()
		If ChkValidadoComoTercero.Checked = False Then
			BtnCrearTercero.Visible = True
		Else
			BtnCrearTercero.Visible = False
		End If
		txtClave.Text = Cl_SeguridadLocal.DesEncripta(txtClave.Text)
		HgiNavegar1.Editar()

	End Sub
	Public Sub Cancelar()
		BtnCrearTercero.Visible = False
		HgiNavegar1.Cancelar()
	End Sub
	Public Sub Nuevo()
		BtnCrearTercero.Visible = False
		HgiNavegar1.Nuevo()
	End Sub
	Public Sub Guardar()
		If Cl_VariablesGlobales.ValidaCampos Then
			If ValidaDatos() Then
				txtClave.Text = Cl_Seguridad.Encripta(txtClave.Text)

				HgiNavegar1.Guardar()
				BtnCrearTercero.Visible = False
			End If

		End If
	End Sub

	Private Function ValidaDatos(Optional muestra_mensaje As Boolean = True) As Boolean

		Dim Msg As String = ""

		If Len(TxtDireccion.EditValue) < 8 Then
			'TAB.SelectedTabPage = Me.TabGeneral
			Me.TxtDireccion.Focus()
			Msg = "Dirección no valida"
			If (muestra_mensaje) Then
				Cl_FuncionesForms.MensajeCritico(Msg)
			End If
			Return False

		End If
		If Len(TxtEmail.EditValue) > 0 And Cl_FuncionesTexto.ValidaEmail(TxtEmail.Text) = False Then
			'TAB.SelectedTabPage = Me.TabGeneral
			Me.TxtEmail.Focus()
			Msg = "Dirección de correo no valida"
			If (muestra_mensaje) Then
				Cl_FuncionesForms.MensajeCritico(Msg)
			End If
			Return False

		End If
		Return True
	End Function

	''' <summary>
	''' Función que da formato al grid
	''' </summary>
	''' <remarks></remarks>
	Public Sub FormatoGrid()
		HgiGrid1.Formatogrid(True)
	End Sub

	''' <summary>
	''' Ordenar
	''' </summary>
	''' <param name="Campo"></param>
	''' <param name="Asc"></param>
	''' <remarks></remarks>
	Private Sub HgiGrid1_Ordenar(ByVal Campo As String, ByVal Asc As Byte) Handles HgiGrid1.Ordenar
		Dim PAsc As String
		If Asc = 1 Then
			PAsc = " Asc"
		Else
			PAsc = " Desc"
		End If
		LECTOR.Sort = Campo & PAsc
	End Sub

#End Region

#Region "Eventos Propios de la forma"
	Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles txtIdentificacion.Validating
		Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
	End Sub

	Private Sub BtnCrearTercero_Click(sender As Object, e As EventArgs) Handles BtnCrearTercero.Click
		Dim tercero As String
		'Consultamos el tercero		
		tercero = Cl_FuncionesBD.GetTerceroCampoString(txtIdentificacion.Text, "stridTercero")
		'si no existe, entonces abrimos el formulario de terceros y lo colocamos como un registro nuevo
		If tercero = String.Empty Then
			Dim Forma As New FrmTerceros
			Forma.MdiParent = Me.ParentForm
			Forma.Show()
			Forma.CrearComprador(CboTipoId.Text, txtIdentificacion.Text, TxtNombres.Text, txtApellidos.Text, TxtEmail.Text, txtTelefono.Text, TxtDireccion.Text, CboCiudad.TxtClave.Text, TxtCodPostal.Text)
		Else
			'si el tercero ya existe, guardamos el tercero como validado
			ChkValidadoComoTercero.Checked = True
			Guardar()
			If ValidaDatos(False) Then
				Cl_FuncionesForms.MensajeInforma("Tercero validado de manera correcta")
			Else
				ChkValidadoComoTercero.Checked = False
			End If

		End If
	End Sub

#End Region

End Class