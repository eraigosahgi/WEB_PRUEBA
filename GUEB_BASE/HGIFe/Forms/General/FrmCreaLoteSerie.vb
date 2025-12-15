Imports FworkHgi
Imports System.Windows.Forms

Public Class FrmCreaLoteSerie
	Dim FuncionesForms As New Cl_FuncionesForms(Me)
	Public Grabar As Boolean = False
	Public Cancelar As Boolean = False
	Public cantidad As Double
	Public VrlUnitario As Double
	Public consecutivo As String
	Public VrlFactor As Double
	Dim FechaDoc As Date

	Public Sub New(ByRef PProducto As String, ByRef PFechaDoc As Date)
		InitializeComponent()

		lblNProducto.Text = PProducto
		DatFechaIni.EditValue = PFechaDoc
		DatFechaFin.EditValue = PFechaDoc
		FechaDoc = PFechaDoc
		TxtFactor.Visible = Cl_VariablesGlobales.BolFactor
		HgiLabel6.Visible = Cl_VariablesGlobales.BolFactor
		If Cl_VariablesGlobales.BolFactor = False Then
			TxtFactor.Text = "1"
		End If


	End Sub

	Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCancelar.Click
		Me.Close()
		Cancelar = True
	End Sub

	Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
		Dim Strsql As String
		Dim i As Integer
		Dim Ean8 As String = String.Empty

		Dim EanAuto As Byte = Cl_FuncionesBD.GetEmpresaCampoByte("IntEanLoteAuto")

		consecutivo = Cl_FuncionesBD.GetLoteConsecutivo(lblNProducto.Text)

		If TxtCantidad.Text = "" Then
			MessageBox.Show("Debe ingresar la catidad", "HGI", MessageBoxButtons.OK, MessageBoxIcon.Error)
			TxtCantidad.Focus()
			Exit Sub
		Else
			cantidad = CInt(TxtCantidad.Text)
		End If

		If TxtValor.Text = "" Then
			MessageBox.Show("Debe ingresar el Valor Unitario", "HGI", MessageBoxButtons.OK, MessageBoxIcon.Error)
			TxtValor.Focus()
			Exit Sub
		Else
			VrlUnitario = TxtValor.Text
		End If

		If TxtFactor.Text = "" Then
			MessageBox.Show("Debe ingresar el Factor", "HGI", MessageBoxButtons.OK, MessageBoxIcon.Error)
			TxtFactor.Focus()
			Exit Sub
		Else
			VrlFactor = TxtFactor.Text
		End If

		If DatFechaIni.EditValue > FechaDoc Then
			MessageBox.Show("Fecha de Fabricación no puede ser mayor a la fecha del documeto", "HGI", MessageBoxButtons.OK, MessageBoxIcon.Error)
			Exit Sub
		ElseIf DatFechaFin.EditValue < DatFechaIni.EditValue Then
			MessageBox.Show("Fecha de vencimiento no puede ser manor a la fecha de Fabricación", "HGI", MessageBoxButtons.OK, MessageBoxIcon.Error)
			Exit Sub
		End If

		For i = 0 To cantidad - 1

			If EanAuto Then
				Ean8 = Cl_FuncionesBD.GetEANOcho("TblLotes")
			End If

			Strsql = "INSERT INTO TBLLotes(StrProducto,StrLote,DatProduccion,DatVencimiento,IntFactor,StrEAN) Values " & vbCrLf
			Strsql += "('" & lblNProducto.Text & "'"
			Strsql += ", '" & CInt(Cl_FuncionesBD.GetLoteConsecutivo(lblNProducto.Text)) + 1 & "'"
			Strsql += ", '" & DatFechaIni.EditValue & "'"
			Strsql += ", '" & DatFechaFin.EditValue & "'"
			Strsql += ", " & TxtFactor.Text
			Strsql += ", '" & Ean8 & "'"
			Strsql += ") "

			If Cl_Funciones.EjecutaInstruccion(Strsql, 1) <> "" Then
				Grabar = True
			End If
		Next

		Me.Close()

	End Sub

	Private Sub FrmCreaLoteSerie_Load(sender As Object, e As EventArgs) Handles MyBase.Load
		TxtCantidad.Focus()
	End Sub
End Class