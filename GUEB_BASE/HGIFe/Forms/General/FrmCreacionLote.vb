Imports FworkHgi
Imports System.Windows.Forms

Public Class FrmCreacionLote
	Dim FuncionesForms As New Cl_FuncionesForms(Me)
	Public Grabar As Boolean = False
	Public Cancelar As Boolean = False
	Dim FechaDoc As Date
	Public VrlFactor As Double

	Public Sub New(ByRef PProducto As String, ByRef PLote As String, ByRef PFechaDoc As Date)
		InitializeComponent()

		lblNProducto.Text = PProducto
		lblNLote.Text = PLote
		DatFechaIni.EditValue = DateTime.Now.Date
		DatFechaFin.EditValue = DateTime.Now.Date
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
		Dim Ean8 As String = String.Empty

		If TxtFactor.Text = "" Then
			MessageBox.Show("Debe ingresar el Factor", "HGI", MessageBoxButtons.OK, MessageBoxIcon.Error)
			TxtFactor.Focus()
			Exit Sub
		Else
			VrlFactor = TxtFactor.Text
		End If

		If DatFechaIni.EditValue > FechaDoc Then
			MessageBox.Show("Fecha de Fabricación no puede ser mayor a la fecha del documeto", "HGI", MessageBoxButtons.OK, MessageBoxIcon.Error)
		ElseIf DatFechaFin.EditValue < DatFechaIni.EditValue Then
			MessageBox.Show("Fecha de vencimiento no puede ser manor a la fecha de Fabricación", "HGI", MessageBoxButtons.OK, MessageBoxIcon.Error)
		Else

			If Cl_FuncionesBD.GetEmpresaCampoByte("IntEanLoteAuto") Then
				Ean8 = Cl_FuncionesBD.GetEANOcho("TblLotes")
			End If

			Strsql = "INSERT INTO TBLLotes(StrProducto,StrLote,DatProduccion,DatVencimiento,IntFactor,StrEAN) Values " & vbCrLf
			Strsql += "('" & lblNProducto.Text & "'"
			Strsql += ", '" & lblNLote.Text & "'"
			Strsql += ", '" & DatFechaIni.EditValue & "'"
			Strsql += ", '" & DatFechaFin.EditValue & "'"
			Strsql += ", " & TxtFactor.Text
			Strsql += ", '" & Ean8 & "'"
			Strsql += ") "

			If Cl_Funciones.EjecutaInstruccion(Strsql, 1) <> "" Then
				Grabar = True
			End If

			Me.Close()
		End If


	End Sub
End Class