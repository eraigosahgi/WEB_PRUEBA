Imports FworkHgi
Imports System.Array
Imports System.IO

Public Class FrmContratos
	Dim Strsql As String
	Public cmd As New Cl_EjecutarSQL
	Dim StrOpcion As String = "10711"
	Public LECTOR As BindingSource
	'Dim editar, ingresar, eliminar, anular, imprimir As Boolean

	Private Sub FrmInicio_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		cmd = New Cl_EjecutarSQL
		ChkVigentes.BackColor = Color.Transparent
		Cl_FuncionesForms.CentrarForma(Me)
		ChkVigentes.Checked = True
		XtraTabControl1.Top = 76
		PanelFiltro.BackColor = Cl_VariablesGlobales.ColorFondo1
		Tercero.TxtClave.Focus()
	End Sub
	Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
		Me.Close()
	End Sub

	Public Sub GetContratos(ByVal Foco As Boolean)
		Try
			Dim StrSql As String
			StrSql = "Select IntEmpresa as Empresa" & vbCrLf
			StrSql += ",StrCodLic as CodLic" & vbCrLf
			StrSql += ",StrReferencia as Referencia" & vbCrLf
			StrSql += ",StrProducto as Producto" & vbCrLf
			StrSql += ",StrVendedor as Vendedor" & vbCrLf
			StrSql += ",StrVendedorExterno as VendedorExterno" & vbCrLf

			StrSql += ",StrTercero as Tercero" & vbCrLf
			StrSql += ",DatFechaI as Inicia" & vbCrLf
			StrSql += ",DatFechaF as Termina" & vbCrLf
			StrSql += ",IntDocumento as Documento" & vbCrLf
			StrSql += ",IntRenovacion as Renovacion" & vbCrLf
			StrSql += ",IntCantidad as Cantidad" & vbCrLf
			StrSql += ",IntMes as Meses" & vbCrLf
			StrSql += ",IntVinculado as Dependencia" & vbCrLf
			StrSql += ",IntPorcentaje as Porcentaje" & vbCrLf
			StrSql += ",StrComentario as Observaciones" & vbCrLf
			StrSql += ",IntListaPrecio as ListaPrecio" & vbCrLf
			'StrSql += ",StrEspecificaciones as Observaciones" & vbCrLf
			StrSql += "From TblReferenciasTercero " & vbCrLf
			StrSql += "Where StrTercero = '" & Tercero.TxtClave.Text & "'" & vbCrLf
			If ChkVigentes.Checked Then
				'StrSql += "And DatFechaI <= '" & Date.Now.Date & "'" & vbCrLf
				StrSql += "And DatFechaF >= '" & Date.Now.Date & "'" & vbCrLf
			End If
			StrSql += "Order by DatFechaI" & vbCrLf

			LECTOR = New BindingSource
			LECTOR.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
			LECTOR.MoveFirst()

			HgiGrid1.DataSource = LECTOR

			HgiNavegar1.frm = Me
			HgiNavegar1.AsignarForma()

			'Filtro por defecto del buscar
			Cl_VariablesGlobales.CampoActual = cmd.datos(1).nombre
			FormatoGrid()
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Public Sub FormatoGrid()
		HgiGrid1.Formatogrid(True)
		HgiGrid1.AltoAnchoGrid(Me.XtraTabControl1.Width - HgiGrid1.Left - 30, Me.XtraTabControl1.Width - HgiGrid1.Left - 30, 8)
	End Sub
	Private Sub EnlazarDatos()
		Try
			'Enlace de datos

			cmd.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
			cmd.ds.Tables(0).Columns("Tercero").DefaultValue = Tercero.TxtClave.Text

			HgiTextCodigo.DataBindings.Clear()
			HgiTextCodigo.DataBindings.Add(New Binding("Text", LECTOR, "CodLic", True))
			HgiTextDocumento.DataBindings.Clear()
			HgiTextDocumento.DataBindings.Add(New Binding("Text", LECTOR, "Documento", True))
			TblProductoPpal.TxtClave.DataBindings.Clear()
			TblProductoPpal.TxtClave.Text = String.Empty
			TblProductoPpal.TxtClave.DataBindings.Add(New Binding("text", LECTOR, "Producto", True))
			TblVendedor.TxtClave.DataBindings.Clear()
			TblVendedor.TxtClave.Text = String.Empty
			TblVendedor.TxtClave.DataBindings.Add(New Binding("text", LECTOR, "Vendedor", True))
			TblVendedorExterno.TxtClave.DataBindings.Clear()
			TblVendedorExterno.TxtClave.Text = String.Empty
			TblVendedorExterno.TxtClave.DataBindings.Add(New Binding("text", LECTOR, "VendedorExterno", True))
			HgiComboTablaReferencia.TxtClave.DataBindings.Clear()
			HgiComboTablaReferencia.TxtClave.Text = String.Empty
			HgiComboTablaReferencia.TxtClave.DataBindings.Add(New Binding("Text", LECTOR, "Referencia", True))
			HgiTextObservaciones.DataBindings.Clear()
			HgiTextObservaciones.DataBindings.Add(New Binding("Text", LECTOR, "Observaciones", True))
			HgiTextCantidad.DataBindings.Clear()
			HgiTextCantidad.DataBindings.Add(New Binding("Text", LECTOR, "Cantidad", True))
			HgiTextMeses.DataBindings.Clear()
			HgiTextMeses.DataBindings.Add(New Binding("Text", LECTOR, "Meses", True))
			HgiTextPorcentaje.DataBindings.Clear()
			HgiTextPorcentaje.DataBindings.Add(New Binding("EditValue", LECTOR, "Porcentaje", True))
			ChkRenovacion.DataBindings.Clear()
			ChkRenovacion.DataBindings.Add(New Binding("Checked", LECTOR, "Renovacion", True))
			HgiFechaInicia.DataBindings.Clear()
			HgiFechaInicia.DataBindings.Add(New Binding("EditValue", LECTOR, "Inicia", True))
			HgiFechaTermina.DataBindings.Clear()
			HgiFechaTermina.DataBindings.Add(New Binding("EditValue", LECTOR, "Termina", True))



			With CboListaPrecios

				If .DataBindings("EditValue") IsNot Nothing Then
					.DataBindings.Remove(.DataBindings("EditValue"))
				End If

				.DataBindings.Add("EditValue", LECTOR, "ListaPrecio")
				.Properties.DisplayMember = "Descripcion"
				.Properties.ValueMember = "Codigo"
				.Properties.DataSource = Cl_Funciones.GetDatosFijos("ListaPrecios")
				.Inicializa1()
			End With
			cmd.ds.Tables(0).Columns("Dependencia").DefaultValue = "0"
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub
	Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs)
		Try
			cmd.GrabarGrid()
		Catch ex As Exception

		End Try
	End Sub

	Private Sub Tercero_TeclaEnter(ByVal Sender As Object) Handles Tercero.TeclaEnter
		GetContratos(True)
		EnlazarDatos()
		Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)
	End Sub

	Private Sub ChkVigentes_EditValueChanged(ByVal sender As Object, e As EventArgs) Handles ChkVigentes.EditValueChanged
		GetContratos(True)
		EnlazarDatos()
		Cl_Versiones.ActivarOperacionesBarra(Me.HgiNavegar1, Me.Tag.ToString)
	End Sub

	Private Sub FrmContratos_Activated(sender As Object, e As EventArgs) Handles Me.Activated
		Tercero.TxtClave.Focus()
	End Sub
End Class