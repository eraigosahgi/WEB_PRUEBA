Public Class HgiInforme
    Public frm As Object
    Public ObjFuncion As Byte
    Dim CCol1(10) As String
    Dim CAnchoCol1(10) As Integer
    Dim CTxt(6) As String
    Dim CChk(6) As Integer
    Dim CTxtFuenteNom As String
	Dim CTxtFuenteTam As Single
    'Dim CChkAgrupaSeccion As Byte
    Public Property P_Funcion() As Byte
        Get
            Return ObjFuncion
        End Get
        Set(ByVal Value As Byte)
            ObjFuncion = Value
        End Set
    End Property

    Private Sub CboInforme_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboInforme.SelectedIndexChanged
        CambiaElInforme()
    End Sub
    Public Sub CambiaElInforme()
        Try
            Cl_Funciones.IniciarBarrarProgreso("Cargando Parametros del informe", True, False)
            LlenarListas(True)
            LlenarPlantilla()
            SetParametros()
            CargarPlantillaDefault()
            SetParametros()
            Cl_Funciones.PararBarraProgreso()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

    

    Private Sub CboPlantilla_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CboPlantilla.SelectedIndexChanged
        'CargarPlantilla()
        

    End Sub

    Private Sub CmdGrabar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGrabar.Click
        Dim j As Integer
        For j = 1 To 10
            CCol1(j) = ""
            CAnchoCol1(j) = 0
            
        Next
        For j = 1 To 6
            CTxt(j) = ""
            CChk(j) = 0
        Next

        Try
            CTxtFuenteNom = frm.txtfuentenom.text
            CTxtFuenteTam = frm.txtfuentetam.editvalue
            'CChkAgrupaSeccion = frm.chkAgrupaSeccion.checked

        Catch ex As Exception
        End Try


        Try
            CCol1(1) = frm.CboColumna1.text
            CAnchoCol1(1) = frm.SpnAncho1.editValue
        Catch ex As Exception
        End Try

        Try
            CCol1(2) = frm.CboColumna2.text
            CAnchoCol1(2) = frm.SpnAncho2.editValue
        Catch ex As Exception
        End Try
        Try
            CCol1(3) = frm.CboColumna3.text
            CAnchoCol1(3) = frm.SpnAncho3.editValue
        Catch ex As Exception
        End Try
        Try
            CCol1(4) = frm.CboColumna4.text
            CAnchoCol1(4) = frm.SpnAncho4.editValue
        Catch ex As Exception
        End Try
        Try
            CCol1(5) = frm.CboColumna5.text
            CAnchoCol1(5) = frm.SpnAncho5.editValue
        Catch ex As Exception
        End Try
        Try
            CCol1(6) = frm.CboColumna6.text
            CAnchoCol1(6) = frm.SpnAncho6.editValue
        Catch ex As Exception
        End Try
        Try
            CCol1(7) = frm.CboColumna7.text
            CAnchoCol1(7) = frm.SpnAncho7.editValue
        Catch ex As Exception
        End Try
        Try
            CCol1(8) = frm.CboColumna8.text
            CAnchoCol1(8) = frm.SpnAncho8.editValue
        Catch ex As Exception
        End Try
        Try
            CCol1(9) = frm.CboColumna9.text
            CAnchoCol1(9) = frm.SpnAncho9.editValue
        Catch ex As Exception
        End Try
        Try
            CCol1(10) = frm.CboColumna10.text
            CAnchoCol1(10) = frm.SpnAncho10.editValue
        Catch ex As Exception
        End Try

        Try
            CTxt(1) = frm.TxtTexto1.text
        Catch ex As Exception
        End Try
        Try
            CTxt(2) = frm.TxtTexto2.text
        Catch ex As Exception
        End Try
        Try
            CTxt(3) = frm.TxtTexto3.text
        Catch ex As Exception
        End Try
        Try
            CTxt(4) = frm.TxtTexto4.text
        Catch ex As Exception
        End Try

        Try
            CTxt(5) = frm.TxtTexto5.text
        Catch ex As Exception
        End Try

        Try
            CTxt(6) = frm.TxtTexto6.text
        Catch ex As Exception
        End Try

        Try
            CChk(1) = frm.chkFiltro1.Checked
        Catch ex As Exception
        End Try

        Try
            CChk(2) = frm.chkFiltro2.Checked
        Catch ex As Exception
        End Try

        Try
            CChk(3) = frm.chkFiltro3.Checked
        Catch ex As Exception
        End Try

        Try
            CChk(4) = frm.chkFiltro4.Checked
        Catch ex As Exception
        End Try

        Try
            CChk(5) = frm.chkFiltro5.Checked
        Catch ex As Exception
        End Try

        Try
            CChk(6) = frm.chkFiltro6.Checked
        Catch ex As Exception
        End Try



        Try
            frm.GrabarPlantilla()

        Catch ex As Exception
            Try
                Cl_Informes.GrabarPlantilla(frm.GrupoReporte, Me, CCol1, CAnchoCol1, CTxt, CChk, CTxtFuenteNom, CTxtFuenteTam)


            Catch ex1 As Exception
            End Try

        End Try
        'LlenarListas(False)
        Cl_Informes.CargarPlantillas(CboPlantilla, CboInforme.Text)

    End Sub
    Public Sub LlenarPlantilla()

        Try
            frm.LlenarPlantilla()
        Catch ex As Exception
            Cl_Informes.LlenarPlantilla(frm, frm.GrupoReporte, Me, CCol1, CAnchoCol1, CTxt, CChk, CTxtFuenteNom, CTxtFuenteTam)
        End Try

        Try
            frm.TxtFuentenom.text = CTxtFuenteNom
            frm.TxtFuentetam.editvalue = CTxtFuenteTam
            'frm.chkAgrupaseccion.checked = CChkAgrupaSeccion
        Catch ex As Exception
        End Try
        Try
            frm.CboColumna1.text = CCol1(1)
            frm.SpnAncho1.EditValue = CAnchoCol1(1)
        Catch ex As Exception
        End Try

        Try
            frm.CboColumna2.text = CCol1(2)
            frm.SpnAncho2.EditValue = CAnchoCol1(2)
        Catch ex As Exception

        End Try
        Try
            frm.CboColumna3.text = CCol1(3)
            frm.SpnAncho3.EditValue = CAnchoCol1(3)
        Catch ex As Exception

        End Try
        Try
            frm.CboColumna4.text = CCol1(4)
            frm.SpnAncho4.EditValue = CAnchoCol1(4)
        Catch ex As Exception

        End Try
        Try
            frm.CboColumna5.text = CCol1(5)
            frm.SpnAncho5.EditValue = CAnchoCol1(5)
        Catch ex As Exception

        End Try
        Try
            frm.CboColumna6.text = CCol1(6)
            frm.SpnAncho6.EditValue = CAnchoCol1(6)
        Catch ex As Exception
        End Try
        Try
            frm.CboColumna7.text = CCol1(7)
            frm.SpnAncho7.EditValue = CAnchoCol1(7)
        Catch ex As Exception
        End Try
        Try
            frm.CboColumna8.text = CCol1(8)
            frm.SpnAncho8.EditValue = CAnchoCol1(8)
        Catch ex As Exception
        End Try
        Try
            frm.CboColumna9.text = CCol1(9)
            frm.SpnAncho9.EditValue = CAnchoCol1(9)
        Catch ex As Exception
        End Try
        Try
            frm.CboColumna10.text = CCol1(10)
            frm.SpnAncho10.EditValue = CAnchoCol1(10)
        Catch ex As Exception
        End Try


        Try
            frm.TxtTexto1.text = CTxt(1)
        Catch ex As Exception
        End Try

        Try
            frm.TxtTexto2.text = CTxt(2)
        Catch ex As Exception
        End Try

        Try
            frm.TxtTexto3.text = CTxt(3)
        Catch ex As Exception
        End Try

        Try
            frm.TxtTexto4.text = CTxt(4)
        Catch ex As Exception
        End Try

        Try
            frm.TxtTexto5.text = CTxt(5)
        Catch ex As Exception
        End Try

        Try
            frm.TxtTexto6.text = CTxt(6)
        Catch ex As Exception
        End Try

        Try
            frm.ChkFiltro1.Checked = CChk(1)
        Catch ex As Exception
        End Try

        Try
            frm.ChkFiltro2.Checked = CChk(2)
        Catch ex As Exception
        End Try

        Try
            frm.ChkFiltro3.Checked = CChk(3)
        Catch ex As Exception
        End Try

        Try
            frm.ChkFiltro4.Checked = CChk(4)
        Catch ex As Exception
        End Try

        Try
            frm.ChkFiltro5.Checked = CChk(5)
        Catch ex As Exception
        End Try

        Try
            frm.ChkFiltro6.Checked = CChk(6)
        Catch ex As Exception
        End Try

    End Sub
    Private Sub LlenarListas(ByVal PLimpiar As Boolean)
        Try
            frm.GrupoReporte.niveles = 7
            frm.LlenarListas(frm.GrupoReporte)
        Catch ex As Exception
            frm.LlenarListas()
        End Try
        Try
            frm.GrupoReporte.Llenarlista()
        Catch ex As Exception

        End Try
        'Try
        '    frm.LlenarListas(frm.GrupoReporte)
        '    frm.GrupoReporte.Llenarlista(frm.GrupoReporte.ALista, frm.GrupoReporte.Aorden)
        'Catch ex As Exception
        '    frm.LlenarListas()
        'End Try
        If PLimpiar Then
            Me.CboPlantilla.Text = ""
        End If
    End Sub
    Private Sub CargarPlantillaDefault()
        
        Try
            frm.CargarPlantillaDefault(CboInforme.Text, frm.GrupoReporte)

        Catch ex As Exception
            Try
                frm.CargarPlantillaDefault(CboInforme.Text)
            Catch ex1 As Exception

            End Try

        End Try
        Try
            PoneDefault(frm.GrupoReporte)
        Catch ex As Exception

        End Try
        


    End Sub
    Public Sub PoneDefault(ByRef Gr As GruposReporte)
        Dim Pultimo As Byte = 0
        Try

        

            Dim j As Integer
            For j = 1 To Gr.VItems
                If Gr.AGrupoRep(j).Muestra Then
                    Gr.AGrupoRep(j).Alto = 30
                    Pultimo = j
                End If
            Next
            Gr.AGrupoRep(Pultimo).Alto = 15
        
        Catch ex As Exception

        End Try

    End Sub
    Private Sub SetParametros()
    
        Try
            frm.GrupoReporte.SetParametros()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub CmdEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdEliminar.Click, CmdElimina.Click

        Try
            Cl_Informes.EliminarPlantilla(CboInforme.Text, CboPlantilla.Text)
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
        LlenarListas(True)

    End Sub

    
    Private Sub HgiInforme_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
		ChkAgrupaSeccion1.Checked = Cl_VariablesGlobales.AgrupaSeccion1

		



    End Sub
	''' <summary>
	''' Obtiene los permisos del usuario sobre el informe
	''' </summary>
	''' <param name="IdFormulario">Código del formulario.</param>
	Public Sub CargarPermisos(ByVal IdFormulario As String)

		Dim ControlesActivar(2) As Cl_Versiones.ControlesHgi

		ControlesActivar(0).pcontrol = Me.CmdGrabar
		ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Editar
		ControlesActivar(1).pcontrol = Me.CmdEliminar
		ControlesActivar(1).popcion = Cl_Versiones.AccionFrm.Eliminar
		ControlesActivar(2).pcontrol = Me.CmdCompartir
		ControlesActivar(2).popcion = Cl_Versiones.AccionFrm.Editar

		Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, IdFormulario)
	End Sub

    Private Sub CboPlantilla_TeclaEnter(ByVal Sender As Object) Handles CboPlantilla.TeclaEnter
        CargarPlantilla()
    End Sub
    Public Sub CargarPlantilla(Optional ByVal PPlantilla As String = "")
        Try
            If CboPlantilla.Text = "" Then
                CargarPlantillaDefault()
            Else
                'se controla si el frm.GrupoReporte.AGrupoRe esta null
                Try
                    If IsNothing(frm.GrupoReporte.AGrupoRep) Then
                        LlenarListas(False)
                        CargarPlantillaDefault()
                        CboPlantilla.Text = PPlantilla

                    End If
                Catch ex As Exception

                End Try

                LlenarPlantilla()

            End If
            If Cl_FuncionesBD.ValidaPlantilla(CboInforme.Text, CboPlantilla.Text) Then
                SetParametros()
            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Sub CmdCompartir_Click(sender As Object, e As EventArgs) Handles CmdCompartir.Click

        Cl_Informes.CompartirPlantilla(CboInforme.Text, CboPlantilla.Text)
    End Sub
    
End Class
