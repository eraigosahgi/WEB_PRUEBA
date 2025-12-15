Public Class FrmConsultaTercero
    
    Private Sub FrmConsultaTercero_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try

        
            LblTxtCartera.Txt.TipoDato = HgiText.TipoDatos.Valor
            LblTxtVentas.Txt.TipoDato = HgiText.TipoDatos.Valor
            LblTxtPagos.Txt.TipoDato = HgiText.TipoDatos.Valor
            LblTxtPPMes.Txt.TipoDato = HgiText.TipoDatos.Valor
            LblTxtPPAno.Txt.TipoDato = HgiText.TipoDatos.Valor
            LblTxtPPGeneral.Txt.TipoDato = HgiText.TipoDatos.Valor
            LblTxtDMMayor.Txt.TipoDato = HgiText.TipoDatos.Valor
            LblTxtDMPromedio.Txt.TipoDato = HgiText.TipoDatos.Valor
            LblTxtCCTotal.Txt.TipoDato = HgiText.TipoDatos.Valor
            LblTxtCCDisponible.Txt.TipoDato = HgiText.TipoDatos.Valor

            TxtMPAno.TipoDato = HgiText.TipoDatos.Valor
            TxtMPMes.TipoDato = HgiText.TipoDatos.Valor
            TxtMPGeneral.TipoDato = HgiText.TipoDatos.Valor
            LLenarDatos()
        Catch ex As Exception

        End Try
    End Sub
    Private Sub LLenarDatos()
        Try
            
            Cl_FuncionesBD.QryCarteraEdad(Date.Now.Date)
            LblTxtCartera.Txt.EditValue = (Cl_FuncionesBD.GetCarteraSaldo("*", 0, "0", TblTercero.TxtClave.Text, "0", 1, 1))
            LblTxtVentas.Txt.EditValue = (Cl_FuncionesBD.GetVentas("*", 0, TblTercero.TxtClave.Text))
            LblTxtPagos.Txt.EditValue = (Cl_FuncionesBD.GetPagos("*", 0, TblTercero.TxtClave.Text))
            LblTxtPPMes.Txt.EditValue = (Cl_FuncionesBD.GetPagosDias(0, TblTercero.TxtClave.Text, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual))
            LblTxtPPAno.Txt.EditValue = (Cl_FuncionesBD.GetPagosDias(0, TblTercero.TxtClave.Text, Cl_VariablesGlobales.AgnoActual, 0))
            LblTxtPPGeneral.Txt.EditValue = (Cl_FuncionesBD.GetPagosDias(0, TblTercero.TxtClave.Text, 0, 0))
            LblTxtDMMayor.Txt.EditValue = (Cl_FuncionesBD.GetCarteraEdad(1, TblTercero.TxtClave.Text))
            LblTxtDMPromedio.Txt.EditValue = (Cl_FuncionesBD.GetCarteraEdad(2, TblTercero.TxtClave.Text))
            LblTxtCCTotal.Txt.EditValue = Cl_FuncionesBD.GetTerceroCampoDouble(TblTercero.TxtClave.Text, "IntCupo")
            LblTxtCCDisponible.Txt.EditValue = LblTxtCCTotal.Txt.EditValue - LblTxtCartera.Txt.EditValue

            TxtMPMes.EditValue = (Cl_FuncionesBD.GetPagosDias(1, TblTercero.TxtClave.Text, Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual))
            TxtMPAno.EditValue = (Cl_FuncionesBD.GetPagosDias(1, TblTercero.TxtClave.Text, Cl_VariablesGlobales.AgnoActual, 0))
            TxtMPGeneral.EditValue = (Cl_FuncionesBD.GetPagosDias(1, TblTercero.TxtClave.Text, 0, 0))
        Catch ex As Exception

        End Try
    End Sub

    Public Sub New(ByVal PTercero As String)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        TblTercero.TxtClave.Text = PTercero
        Me.LabelControl3.Text = TblTercero.CboDatos.Text

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    End Sub

    Private Sub TblTercero_Cambia(ByVal sender As Object, ByVal e As System.EventArgs) Handles TblTercero.Cambia
        LLenarDatos()
    End Sub

   
    
End Class