Option Strict On
Option Explicit On
Imports FworkHgi
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.DXErrorProvider
Imports LibreriaGlobalHGInet.ObjetosComunes.PagosEnLinea

Public Class FrmBancos
	Inherits DevExpress.XtraEditors.XtraForm

#Region "Variables Básicas"
	''' <summary>
	''' Comando con dataset
	''' </summary>
	''' <remarks></remarks>
	Public CMD As Cl_EjecutarSQL
	Public CmdSaldos As Cl_EjecutarSQL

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

#End Region

#Region "Eventos Básicos que se deben implementar"

	''' <summary>
	''' Enlaza los datos a los diferentes Campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub FrmAMarcasReferencia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		EnlazarDatos()
		'Activar opciones de barra
		Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)

		Dim SerialPagos As String = Cl_FuncionesBD.GetEmpresaCampoString("StrSerialCloudServices")
		If String.IsNullOrEmpty(SerialPagos) Then
			HgiTab1.TabPages(2).PageVisible = False
			TxtConfiguracionPasarela.Text = String.Empty
			txtDescripcion.Text = String.Empty
		Else
			Dim ListaPasarelas As List(Of ConfigPasarelas) = Cl_Funciones.ObtenerConfiguracionPasarelas(Cl_VariablesGlobales.IdNitEmpresa, SerialPagos)

			If ListaPasarelas Is Nothing Or ListaPasarelas.Count = 0 Then
				Cl_FuncionesForms.MensajeAdvierte("No Existen datos de pasarela para esta empresa")
				TxtConfiguracionPasarela.Text = String.Empty
				txtDescripcion.Text = String.Empty
			Else
				With CboComercioIdPasarela
					.DataBindings.Add(New Binding("Editvalue", ListaPasarelas, "Descripcion", True))
					.Properties.DisplayMember = "Descripcion"
					.Properties.ValueMember = "Valor"
					.Properties.SortColumnIndex = 0
					.Properties.DataSource = ListaPasarelas
					.Inicializa1()
				End With
			End If

		End If


	End Sub

	''' <summary>
	''' Método general para cargar campos
	''' </summary>
	''' <remarks></remarks>
	Private Sub EnlazarDatos()
		Me.Text = "Maestro de Bancos"
		SQL = "SELECT StrIdBanco as Codigo" & vbCrLf
		SQL += ",StrDescripcion as Nombre" & vbCrLf
		SQL += ",IntConsecutivo as Consecutivo" & vbCrLf
		SQL += ",IntIncrementa as Incrementa" & vbCrLf
		SQL += ",StrCuentaPCGA as CuentaPCGA" & vbCrLf
		SQL += ",StrCuentaNIIF as CuentaNIIF" & vbCrLf
		SQL += ",StrCCosto as CCosto" & vbCrLf
		SQL += ",StrNumCuenta as Cuenta" & vbCrLf
		SQL += ",IntTipoCuenta as TipoCuenta"
		SQL += ",StrEntidad as EntidadFin" & vbCrLf
		SQL += ",StrTercero as Tercero" & vbCrLf
		SQL += ",IntConsElectronica as FormatoConsignacion"
		SQL += ",IntAch as AchColombia" & vbCrLf
		SQL += ",StrOficina as Oficina" & vbCrLf
		SQL += ",StrId1 as Id1" & vbCrLf
		SQL += ",StrComercioConfigId as ConfiguracionPasarela" & vbCrLf
		SQL += ",StrComercioConfigDescrip as DescripcionPasarela" & vbCrLf

		'SQL += ",StrComercioId as ComercioId" & vbCrLf
		'SQL += ",StrComercioClave as ComercioClave" & vbCrLf
		'SQL += ",StrComercioIdRuta as ComercioIdRuta" & vbCrLf
		'SQL += ",IntComercioIdPasarela as ComercioIdPasarela" & vbCrLf
		'SQL += ",StrCodigoServicio as CodigoServicio" & vbCrLf
		SQL += "FROM TblBancos"
		CMD = New Cl_EjecutarSQL(1)
		LECTOR = New BindingSource
		LECTOR.DataSource = CMD.SelectSqlDataSet(SQL, "TB1").Tables("TB1")
		LECTOR.MoveFirst()

		CMD.ds.Tables("TB1").Columns("TipoCuenta").DefaultValue = "0"


		'Enlace de datos
		HgiText1.DataBindings.Add(New Binding("Text", LECTOR, "Codigo", True))
		HgiText2.DataBindings.Add(New Binding("Text", LECTOR, "Nombre", True))
		TxtConsecutivo.DataBindings.Add(New Binding("Text", LECTOR, "Consecutivo", True))
		ChkAutoincremento.DataBindings.Add(New Binding("Checked", LECTOR, "Incrementa", True))
		TblCuentaPCGA.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CuentaPCGA", True))
		TblCuentaNIIF.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CuentaNIIF", True))
		TblCCosto.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "CCosto", True))
		TxtNroCuenta.DataBindings.Add(New Binding("Text", LECTOR, "Cuenta", True))
		TblEntidadF.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "EntidadFin", True))
		TblTercero.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Tercero", True))
		Me.RgrRed.DataBindings.Add(New Binding("EditValue", LECTOR, "AchColombia", True))
		'datos de la pestaña pasarela
		TxtConfiguracionPasarela.DataBindings.Add(New Binding("Text", LECTOR, "ConfiguracionPasarela", True))
		txtDescripcion.DataBindings.Add(New Binding("Text", LECTOR, "DescripcionPasarela", True))
		'TxtComercioClave.DataBindings.Add(New Binding("Text", LECTOR, "ComercioClave", True))
		'TxtComercioIdRuta.DataBindings.Add(New Binding("Text", LECTOR, "ComercioIdRuta", True))

		'With CboComercioIdPasarela
		'    .DataBindings.Add(New Binding("Editvalue", LECTOR, "ComercioIdPasarela", True))
		'    .Properties.DisplayMember = "Descripcion"
		'    .Properties.ValueMember = "Codigo"
		'    .Properties.SortColumnIndex = 0
		'    .Properties.DataSource = Cl_Funciones.GetDatosFijos("OperadorPasarelaPago")
		'    .Inicializa1()
		'End With

		'Enlazar combo datos
		With CbmTipoCuenta
			.DataBindings.Add(New Binding("Editvalue", LECTOR, "TipoCuenta", True))
			.Properties.DisplayMember = "Descripcion"
			.Properties.ValueMember = "Codigo"
			.Properties.DataSource = Cl_Funciones.GetDatosFijos("TipoCuenta")
			.Inicializa1()

		End With
		With CboFormatoConsignacion
			.DataBindings.Add(New Binding("Editvalue", LECTOR, "FormatoConsignacion", True))
			.Properties.DisplayMember = "Descripcion"
			.Properties.ValueMember = "Codigo"
			.Properties.SortColumnIndex = 0
			.Properties.DataSource = Cl_Funciones.GetDatosFijos("FormatoConsignacion")
			.Inicializa1()
		End With

		TxtOficina.DataBindings.Add(New Binding("Text", LECTOR, "Oficina", True))
		TxtId.DataBindings.Add(New Binding("Text", LECTOR, "Id1", True))
		'txtCodServicio.DataBindings.Add(New Binding("Text", LECTOR, "CodigoServicio", True))


		'Filtro por Defecto del Buscar
		Cl_VariablesGlobales.CampoActual = CMD.datos(1).nombre

		'Enlazar grid
		HgiGrid1.DataSource = LECTOR
		Me.RepositoryItemLookUpEdit1.DataSource = Cl_Funciones.GetDatosFijos("TipoCuenta")
		Me.RepositoryItemLookUpEdit1.DisplayMember = "Descripcion"
		Me.RepositoryItemLookUpEdit1.ValueMember = "Codigo"
		HgiGrid1.GridView1.Columns(6).ColumnEdit = Me.RepositoryItemLookUpEdit1


		Me.RepositoryItemLookUpEdit2.DataSource = Cl_Funciones.GetDatosFijos("FormatoConsignacion")
		Me.RepositoryItemLookUpEdit2.DisplayMember = "Descripcion"
		Me.RepositoryItemLookUpEdit2.ValueMember = "Codigo"
		HgiGrid1.GridView1.Columns(8).ColumnEdit = Me.RepositoryItemLookUpEdit1

		FormatoGrid()

		'Enlazar el HgiNavegar
		HgiNavegar1.frm = Me
		HgiNavegar1.AsignarForma()
		Cl_FuncionesForms.CentrarForma(Me)


	End Sub

	''' <summary>
	''' Función que da formato al grid
	''' </summary>
	''' <remarks></remarks>
	Public Sub FormatoGrid()
		With HgiGrid1.GridView1
			.OptionsView.ShowFooter = False
			.OptionsView.GroupFooterShowMode = DevExpress.XtraGrid.Views.Grid.GroupFooterShowMode.Hidden
			HgiGrid1.Formatogrid(True)
			HgiGrid1.AltoAnchoGrid(Me.XtraTabControl1.Width - HgiGrid1.Left - 30, Me.XtraTabControl1.Width - HgiGrid1.Left - 30, 8)
		End With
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


	Public Sub GetSaldos()
		Dim StrSql As String
		Dim Dgr As HgiGrid
		Dgr = DgrSaldos
		CmdSaldos = New Cl_EjecutarSQL(1)
		Try
			StrSql = "Select StrBanco as Banco " & vbCrLf
			StrSql += ",IntEmpresa as Empresa" & vbCrLf
			StrSql += ",IntAno as Ano" & vbCrLf
			StrSql += ",IntPeriodo as Periodo" & vbCrLf
			StrSql += ",IntSaldoI as  SaldoI" & vbCrLf
			StrSql += ",IntSaldoF as  SaldoF" & vbCrLf

			StrSql += " From TblSaldosBancos"
			StrSql += " Where StrBanco = '" & HgiText1.Text & "'"
			StrSql += " Order By IntAno Desc,IntPeriodo Desc"
			Dgr.DataSource = CmdSaldos.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
			CmdSaldos.ds.Tables("TB1").Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
			CmdSaldos.ds.Tables("TB1").Columns("Banco").DefaultValue = HgiText1.Text

			Dgr.GridView1.Columns("Empresa").Visible = False
			Dgr.GridView1.Columns("Banco").Visible = False

			Dgr.Formatogrid(False)
			Dgr.GridView1.Columns("Ano").DisplayFormat.FormatString = "#"
			Dgr.GridView1.Columns("Ano").Width = 50
			Dgr.GridView1.Columns("Periodo").DisplayFormat.FormatString = "#"
			Dgr.GridView1.Columns("Periodo").Width = 50
			Dgr.GridView1.Columns("SaldoI").DisplayFormat.FormatString = "n"
			Dgr.GridView1.Columns("SaldoI").Width = 100
			Dgr.GridView1.Columns("SaldoF").DisplayFormat.FormatString = "n"
			Dgr.GridView1.Columns("SaldoF").Width = 100
			Dgr.AltoAnchoGrid(700, 700, 5)
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
#End Region
	Public Sub Guardar()

		Cl_FuncionesForms.RecorreControlesTab(Registro, False, 3, Me.HgiNavegar1)

		If Cl_VariablesGlobales.ValidaCampos Then
			HgiNavegar1.Guardar()
			CmdSaldos.GrabarGrid()


		Else
			' Cl_FuncionesForms.MensajeCritico( "Hay Campos que no cumplen los criterios")
		End If
	End Sub




	Private Sub HgiText1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HgiText1.EditValueChanged
		GetSaldos()
	End Sub

	Private Sub HgiText1_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles HgiText1.Validating

		Cl_FuncionesTexto.ValidarClavePpal(TryCast(sender, BaseEdit), 1, DxErrorProvider1, HgiNavegar1, CMD, Cl_VariablesGlobales.ValidaCampos)

	End Sub

	Private Sub CboComercioIdPasarela_EditValueChanged(sender As Object, e As EventArgs) Handles CboComercioIdPasarela.EditValueChanged

		'Dim aa As String = CboComercioIdPasarela.EditValue.ToString
		TxtConfiguracionPasarela.Text = CboComercioIdPasarela.EditValue.ToString
		If Not String.IsNullOrEmpty(CboComercioIdPasarela.Text) Then
			txtDescripcion.Text = CboComercioIdPasarela.Text.Replace(String.Format("- {0}", TxtConfiguracionPasarela.Text), "")
		End If
	End Sub
End Class