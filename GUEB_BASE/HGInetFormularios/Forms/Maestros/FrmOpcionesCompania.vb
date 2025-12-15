Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports LibreriaGlobalHGInet
Imports System.Drawing.Imaging
Imports LibreriaGlobalHGInet.General
Imports System.IO
Imports System.Drawing

Public Class FrmOpcionesCompania
	Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
	Dim Versiones As New Cl_Versiones(Me)
	Public CMD As Cl_EjecutarSQL
	Public CMD_Imagenes As Cl_EjecutarSQL
	'Public CMDImp As New Cl_EjecutarSQL
	Dim RepositoryItemTextEdit3 As New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit

	''' <summary>
	''' Sql de la Maestra
	''' </summary>
	''' <remarks></remarks>
	Dim SQL As String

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
	'Public LokRegimen As New HgiLoockup
	'Public LokTipoPersona As New HgiLoockup
	'Public CMDTemporales As Cl_EjecutarSQL
	'Dim Colores As New DevExpress.XtraEditors.Repository.RepositoryItemColorEdit



#End Region

#Region "Eventos Básicos que se deben implementar"

	Private Sub FrmOpcionesEmpresa_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
		Versiones.SetParametrosApliacion()

		Cl_FuncionesBD.TrCreaQryBd(False)
	End Sub

	''' <summary>
	''' Enlaza los datos a los diferentes Campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub Frm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		'RepositoryItemTextEdit3.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
		'TxtPwdM.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
		'TxtPwdR1.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)

		EnlazarDatos()
		HgiNavegar1.CmdAnterior.Visible = False
		HgiNavegar1.CmdNuevo.Visible = False
		HgiNavegar1.CmdBuscar.Visible = False
		HgiNavegar1.CmdEliminar.Visible = False
		HgiNavegar1.CmdImprimir.Visible = False
		HgiNavegar1.CmdPrimero.Visible = False
		HgiNavegar1.CmdUltimo.Visible = False
		HgiNavegar1.CmdCancelar.Visible = False
		HgiNavegar1.CmdSiguiente.Visible = False
		HgiNavegar1.TxtNroRegistro.Visible = False
		HgiNavegar1.LblRegistro.Visible = False
		HgiNavegar1.DatFechaAct.Visible = False



    End Sub

	''' <summary>
	''' Método general para cargar campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub EnlazarDatos()
		Try



			Me.Text = "Parametros Generales Compañia"
			SQL = "SELECT IntCompania as Compania" & vbCrLf
			SQL += ",StrRutaPublica as RutaPublica" & vbCrLf
            SQL += ",StrUsuario as Usuario" & vbCrLf
            SQL += ",StrClave as Clave" & vbCrLf
			SQL += ",IntTPProductos as TPProductos" & vbCrLf
			SQL += ",IntTPImgProductos as TPImgProductos" & vbCrLf
			SQL += ",IntTPDocumentos as TPDocumentos" & vbCrLf
			SQL += ",IntListaPreciosDef as ListaPrecio" & vbCrLf
            SQL += ",StrUrlPlataformaServicios as PlataformaServicios" & vbCrLf
            SQL += ",StrUsuarioHgi as UsuarioHgi" & vbCrLf

            SQL += " from TblParametrosCia" & vbCrLf
			SQL += " Where IntCompania = 1" & vbCrLf

			CMD = New Cl_EjecutarSQL(1)
			LECTOR = New BindingSource
			LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
			LECTOR.MoveFirst()

			'CMD.ds.Tables("TB1").Columns("DecimalesCon").DefaultValue = 0




			'Enlace de datos
			HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Compania", True))
			TxtRutaPublica.DataBindings.Add(New Binding("Text", LECTOR, "RutaPublica", True))
            TxtUsuario.DataBindings.Add(New Binding("Text", LECTOR, "Usuario", True))
            TxtPwd.DataBindings.Add(New Binding("Text", LECTOR, "Clave", True))
			TxtTPProductos.DataBindings.Add(New Binding("Text", LECTOR, "TPProductos", True))
			TxtTPImagenes.DataBindings.Add(New Binding("Text", LECTOR, "TPImgProductos", True))
			TxtTPDocumentos.DataBindings.Add(New Binding("Text", LECTOR, "TPDocumentos", True))
            TxtRutaPlataformaServicios.DataBindings.Add(New Binding("Text", LECTOR, "PlataformaServicios", True))
            TblUsuario.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "UsuarioHgi", True))


            With CboListaPrecios
				.DataBindings.Add("EditValue", LECTOR, "ListaPrecio")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("ListaPrecios")
				.Inicializa1()

			End With



			FormatoGrid()
			'Enlazar el HgiNavegar
			HgiNavegar1.frm = Me
			HgiNavegar1.AsignarForma()
			Cl_FuncionesForms.CentrarForma(Me)



			'
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub


	''' <summary>
	''' Función que da formato al grid
	''' </summary>
	''' <remarks></remarks>
	Public Sub FormatoGrid()
		Try
			With HgiGrid1.GridView1
				HgiGrid1.Formatogrid(True)
				HgiGrid1.AltoAnchoGrid(Me.XtraTabControl1.Width - HgiGrid1.Left - 30, Me.XtraTabControl1.Width - HgiGrid1.Left - 30, 8)
			End With
		Catch ex As Exception

		End Try

	End Sub

	''' <summary>
	''' Ordenar
	''' </summary>
	''' <param name="Campo"></param>
	''' <param name="Asc"></param>
	''' <remarks></remarks>
	Private Sub HgiGrid1_Ordenar(ByVal Campo As String, ByVal Asc As Byte)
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
	Private Sub HgiText1_Validating(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs)
		Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)
	End Sub
	Private Sub HgiText2_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs)
		Cl_FuncionesTexto.ValidarTexto(TryCast(sender, BaseEdit), DxErrorProvider1, BolValidar)
	End Sub
#End Region


	Public Sub Posicionar()
		MostrarDatos()
	End Sub


	Public Sub Guardar()
		'TxtPwdM.Text = Cl_FuncionesTexto.Encripta(TxtPwdM.Text)
		'TxtPwdR1.Text = Cl_FuncionesTexto.Encripta(TxtPwdR1.Text)
		If ValidaDatos() Then
			HgiNavegar1.Guardar()
			Cl_VariablesGlobales.StrUrlRutaCloudServices = TxtRutaPlataformaServicios.Text
			MostrarDatos()
		End If




	End Sub
	Public Sub Editar()
		'Dim a As String
		'a = Cl_FuncionesTexto.DesEncripta(TxtPwdM1.Text)
		'TxtPwdM1.Text = a

		'TxtPwdM1.EditValue = Cl_FuncionesTexto.DesEncripta(CStr(TxtPwdM1.EditValue))
		'TxtPwdR1.Text = Cl_FuncionesTexto.DesEncripta(TxtPwdR1.Text)

		HgiNavegar1.Editar()


	End Sub









	Private Function ValidaDatos() As Boolean
		Dim Msg As String = "Valor no Permitido"

		'Dim j As Integer
		ValidaDatos = True
		With TxtTPProductos
			If CInt(.Text) < 10 And CInt(.Text) <> 0 Then
				.ErrorText = Msg
				.Focus()
				ValidaDatos = False

			End If
		End With

		With TxtTPImagenes
			If CInt(.Text) < 10 And CInt(.Text) <> 0 Then
				.ErrorText = Msg
				.Focus()
				ValidaDatos = False

			End If
		End With

		With TxtTPDocumentos
			If CInt(.Text) < 10 And CInt(.Text) <> 0 Then
				.ErrorText = Msg
				.Focus()
				ValidaDatos = False

			End If
		End With








	End Function

	Private Sub MostrarDatos()
		Dim Tabx As DevExpress.XtraTab.XtraTabPage
		Tabx = Tab.SelectedTabPage
		Tab.SelectedTabPage = Tab.TabPages(0)
		'Tab.SelectedTabPage = Tab.TabPages(1)
		'Tab.SelectedTabPage = Tab.TabPages(2)
		'Tab.SelectedTabPage = Tab.TabPages(3)
		Tab.SelectedTabPage = Tabx




		'If IntPoneDefaults = 1 Then
		'    If HgiNavegar1.Operacion <> HgiNavegar.Accion.Nuevo Then
		'        PonerDefaults()
		'    End If


		'End If


	End Sub


End Class