Option Explicit On
Option Strict On
Imports System.Xml

Public Class GruposReporte
    Public VUltimo As Byte
    Public VUltimoAct As Byte
    Public VItems As Byte = 7
    Public Niveles As Byte = 7
    Public ALista() As String
    'Public AOrden1() As String
    Public frm As Object
    Dim VNivel As NivelReporte
    Public Structure GrupoRep
        Dim Campo As String
        Dim Agrupa As Boolean
        Dim Muestra As Boolean
        Dim Sp As Boolean
        Dim Repite As Boolean
        Dim Borde As Byte
        Dim Alto As Integer
        Dim Texto As String
        Dim OrdenC As String
        Dim OrdenAsc As Boolean


    End Structure
    Public Structure Campos
        Dim StrCampoO As String
        Dim StrCampoC As String
        Dim StrCampoD As String
        Dim StrCampo1 As String
        Dim StrCampo2 As String
        Dim StrCampo3 As String
        Dim StrCampo4 As String
        Dim StrCampo5 As String
        Dim StrCampo6 As String
        Dim StrCampo7 As String
        Dim StrCampo8 As String
        Dim StrCampo9 As String
        Dim StrCampo10 As String
        Dim StrCampo11 As String
        Dim StrCampo12 As String
        Dim StrCampo13 As String
        Dim StrCampo14 As String
        Dim StrCampo15 As String
        Dim StrCampoDO As String
        Dim StrCampoDCA As String
        Dim StrCampoDD As String
        Dim StrCampoD1 As String

    End Structure
    Public AGrupoRep() As GrupoRep
    Public ACampos() As Campos
    Public Function BuscaUltimoNivel(PActivo As Boolean) As Byte
        Dim Pultimo As Byte = 0
        BuscaUltimoNivelDetalle(Nivel1, 1, PActivo, Pultimo)
        BuscaUltimoNivelDetalle(Nivel2, 2, PActivo, Pultimo)
        BuscaUltimoNivelDetalle(Nivel3, 3, PActivo, Pultimo)
        BuscaUltimoNivelDetalle(Nivel4, 4, PActivo, Pultimo)
        BuscaUltimoNivelDetalle(Nivel5, 5, PActivo, Pultimo)
        BuscaUltimoNivelDetalle(Nivel6, 6, PActivo, Pultimo)
        BuscaUltimoNivelDetalle(Nivel7, 7, PActivo, Pultimo)


        Return Pultimo
    End Function
    Public Function BuscaUltimoNivelDetalle(Pnivel As NivelReporte, PNivelNivel As Byte, PActivo As Boolean, ByRef PUltimo As Byte) As Byte
        With Pnivel
            If Len(.CboNivel.Text) > 0 Then
                If PActivo = True Then
                    If .ChkMuestra.Checked Then
                        PUltimo = PNivelNivel
                    End If
                Else
                    PUltimo = PNivelNivel
                End If
            End If
        End With
        Return PUltimo
    End Function
    
    
    Public Function MuestraDetalle(ByVal PCampo As String) As Boolean
        MuestraDetalle = False
        If Nivel1.CboNivel.Text = PCampo And Nivel1.ChkMuestra.Checked Then
            MuestraDetalle = True
        End If
        If Nivel2.CboNivel.Text = PCampo And Nivel2.ChkMuestra.Checked Then
            MuestraDetalle = True
        End If
        If Nivel3.CboNivel.Text = PCampo And Nivel3.ChkMuestra.Checked Then
            MuestraDetalle = True
        End If
        If Nivel4.CboNivel.Text = PCampo And Nivel4.ChkMuestra.Checked Then
            MuestraDetalle = True
        End If
        If Nivel5.CboNivel.Text = PCampo And Nivel5.ChkMuestra.Checked Then
            MuestraDetalle = True
        End If
        If Nivel6.CboNivel.Text = PCampo And Nivel6.ChkMuestra.Checked Then
            MuestraDetalle = True
        End If
        If Nivel7.CboNivel.Text = PCampo And Nivel7.ChkMuestra.Checked Then
            MuestraDetalle = True
        End If
        If Len(PCampo) = 0 Then
            MuestraDetalle = False
        End If
    End Function

    Private Sub Nivel1_CambiaNivel(ByVal Sender As Object) Handles Nivel1.CambiaNivel, Nivel2.CambiaNivel, Nivel3.CambiaNivel, Nivel4.CambiaNivel, Nivel5.CambiaNivel, Nivel6.CambiaNivel, Nivel7.CambiaNivel
        ValidaNivel()

    End Sub
    Private Sub ValidaNivel()
        VUltimo = BuscaUltimoNivel(False)
        VUltimoAct = BuscaUltimoNivel(True)


        Nivel1.ChkSp.Properties.PictureChecked = Global.FworkHgi.My.Resources.hgiSPc
        Nivel2.ChkSp.Properties.PictureChecked = Global.FworkHgi.My.Resources.hgiSPc
        Nivel3.ChkSp.Properties.PictureChecked = Global.FworkHgi.My.Resources.hgiSPc
        Nivel4.ChkSp.Properties.PictureChecked = Global.FworkHgi.My.Resources.hgiSPc
        Nivel5.ChkSp.Properties.PictureChecked = Global.FworkHgi.My.Resources.hgiSPc
        Nivel6.ChkSp.Properties.PictureChecked = Global.FworkHgi.My.Resources.hgiSPc
        Nivel7.ChkSp.Properties.PictureChecked = Global.FworkHgi.My.Resources.hgiSPc


        Select Case VUltimo
            Case 1
                'Nivel1.ChkOrdenar.Enabled = False
                Nivel1.ChkSp.Properties.PictureChecked = Global.FworkHgi.My.Resources.hgiSPn

            Case 2
                'Nivel2.ChkOrdenar.Enabled = False
                Nivel2.ChkSp.Properties.PictureChecked = Global.FworkHgi.My.Resources.hgiSPn
            Case 3
                'Nivel3.ChkOrdenar.Enabled = False
                Nivel3.ChkSp.Properties.PictureChecked = Global.FworkHgi.My.Resources.hgiSPn
            Case 4
                'Nivel4.ChkOrdenar.Enabled = False
                Nivel4.ChkSp.Properties.PictureChecked = Global.FworkHgi.My.Resources.hgiSPn
            Case 5
                'Nivel5.ChkOrdenar.Enabled = False
                Nivel5.ChkSp.Properties.PictureChecked = Global.FworkHgi.My.Resources.hgiSPn
            Case 6
                'Nivel6.ChkOrdenar.Enabled = False
                Nivel6.ChkSp.Properties.PictureChecked = Global.FworkHgi.My.Resources.hgiSPn
            Case 7
                Nivel7.ChkSp.Properties.PictureChecked = Global.FworkHgi.My.Resources.hgiSPn

        End Select

    End Sub
    Public Sub GetParametros()
        Dim j As Integer
        Try
            For j = 1 To VItems
                ACampos(j).StrCampoC = ""
                ACampos(j).StrCampoD = ""
                ACampos(j).StrCampo1 = ""
                ACampos(j).StrCampo2 = ""
                ACampos(j).StrCampo3 = ""
                ACampos(j).StrCampo4 = ""
                ACampos(j).StrCampo5 = ""
                ACampos(j).StrCampo6 = ""
                ACampos(j).StrCampo7 = ""
                ACampos(j).StrCampo8 = ""
                ACampos(j).StrCampo9 = ""
                ACampos(j).StrCampo10 = ""
                ACampos(j).StrCampo11 = ""
                ACampos(j).StrCampo12 = ""
                ACampos(j).StrCampo13 = ""
                ACampos(j).StrCampo14 = ""
                ACampos(j).StrCampo15 = ""
                ACampos(j).StrCampoDO = ""
                ACampos(j).StrCampoDCA = ""
                ACampos(j).StrCampoDD = ""
                ACampos(j).StrCampoD1 = ""

                Select Case j
                    Case 1
                        With Nivel1
                            AGrupoRep(j).Muestra = .ChkMuestra.Checked
                            AGrupoRep(j).Campo = .CboNivel.Text
                            AGrupoRep(j).Texto = .Combo.TxtClave.Text
                            AGrupoRep(j).Sp = .ChkSp.Checked
                            AGrupoRep(j).Repite = .ChkRepite.Checked
                            AGrupoRep(j).Borde = CByte(.CboBorde.EditValue)
                            AGrupoRep(j).OrdenC = .CboOrdenC.Text
                            AGrupoRep(j).OrdenAsc = .ChkAsc.Checked
                            AGrupoRep(j).Alto = CInt(.TxtAlto.Text)
                        End With
                    Case 2
                        With Nivel2
                            AGrupoRep(j).Muestra = .ChkMuestra.Checked
                            AGrupoRep(j).Campo = .CboNivel.Text
                            AGrupoRep(j).Texto = .Combo.TxtClave.Text
                            AGrupoRep(j).Sp = .ChkSp.Checked
                            AGrupoRep(j).Repite = .ChkRepite.Checked
                            AGrupoRep(j).Borde = CByte(.CboBorde.EditValue)
                            AGrupoRep(j).OrdenC = .CboOrdenC.Text
                            AGrupoRep(j).OrdenAsc = .ChkAsc.Checked
                            AGrupoRep(j).Alto = CInt(.TxtAlto.Text)
                        End With
                    Case 3
                        With Nivel3
                            AGrupoRep(j).Muestra = .ChkMuestra.Checked
                            AGrupoRep(j).Campo = .CboNivel.Text
                            AGrupoRep(j).Texto = .Combo.TxtClave.Text
                            AGrupoRep(j).Sp = .ChkSp.Checked
                            AGrupoRep(j).Repite = .ChkRepite.Checked
                            AGrupoRep(j).Borde = CByte(.CboBorde.EditValue)
                            AGrupoRep(j).OrdenC = .CboOrdenC.Text
                            AGrupoRep(j).OrdenAsc = .ChkAsc.Checked
                            AGrupoRep(j).Alto = CInt(.TxtAlto.Text)
                        End With
                    Case 4
                        With Nivel4
                            AGrupoRep(j).Muestra = .ChkMuestra.Checked
                            AGrupoRep(j).Campo = .CboNivel.Text
                            AGrupoRep(j).Texto = .Combo.TxtClave.Text
                            AGrupoRep(j).Sp = .ChkSp.Checked
                            AGrupoRep(j).Repite = .ChkRepite.Checked
                            AGrupoRep(j).Borde = CByte(.CboBorde.EditValue)
                            AGrupoRep(j).OrdenC = .CboOrdenC.Text
                            AGrupoRep(j).OrdenAsc = .ChkAsc.Checked
                            AGrupoRep(j).Alto = CInt(.TxtAlto.Text)
                        End With
                    Case 5
                        With Nivel5
                            AGrupoRep(j).Muestra = .ChkMuestra.Checked
                            AGrupoRep(j).Campo = .CboNivel.Text
                            AGrupoRep(j).Texto = .Combo.TxtClave.Text
                            AGrupoRep(j).Sp = .ChkSp.Checked
                            AGrupoRep(j).Repite = .ChkRepite.Checked
                            AGrupoRep(j).Borde = CByte(.CboBorde.EditValue)
                            AGrupoRep(j).OrdenC = .CboOrdenC.Text
                            AGrupoRep(j).OrdenAsc = .ChkAsc.Checked
                            AGrupoRep(j).Alto = CInt(.TxtAlto.Text)
                        End With
                    Case 6
                        With Nivel6
                            AGrupoRep(j).Muestra = .ChkMuestra.Checked
                            AGrupoRep(j).Campo = .CboNivel.Text
                            AGrupoRep(j).Texto = .Combo.TxtClave.Text
                            AGrupoRep(j).Sp = .ChkSp.Checked
                            AGrupoRep(j).Repite = .ChkRepite.Checked
                            AGrupoRep(j).Borde = CByte(.CboBorde.EditValue)
                            AGrupoRep(j).OrdenC = .CboOrdenC.Text
                            AGrupoRep(j).OrdenAsc = .ChkAsc.Checked
                            AGrupoRep(j).Alto = CInt(.TxtAlto.Text)
                        End With
                    Case 7
                        With Nivel7
                            AGrupoRep(j).Muestra = .ChkMuestra.Checked
                            AGrupoRep(j).Campo = .CboNivel.Text
                            AGrupoRep(j).Texto = .Combo.TxtClave.Text
                            AGrupoRep(j).Sp = .ChkSp.Checked
                            AGrupoRep(j).Repite = .ChkRepite.Checked
                            AGrupoRep(j).Borde = CByte(.CboBorde.EditValue)
                            AGrupoRep(j).OrdenC = .CboOrdenC.Text
                            AGrupoRep(j).OrdenAsc = .ChkAsc.Checked
                            AGrupoRep(j).Alto = CInt(.TxtAlto.Text)
                        End With
                End Select


            Next

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try




    End Sub
    Public Sub SetParametros()
        Dim j As Integer
        'VItems1 = Niveles
        Try
            
            For j = 1 To VItems
                Select Case j
                    Case 1
                        With Nivel1

                            .CboNivel.Text = CType(AGrupoRep(j).Campo, String)
                            .ChkMuestra.EditValue = AGrupoRep(j).Muestra
                            .Combo.TxtClave.Text = AGrupoRep(j).Texto
                            .ChkSp.EditValue = AGrupoRep(j).Sp
                            .ChkRepite.EditValue = AGrupoRep(j).Repite
                            .CboBorde.EditValue = AGrupoRep(j).Borde
                            .CboOrdenC.Text = AGrupoRep(j).OrdenC
                            .ChkAsc.Checked = AGrupoRep(j).OrdenAsc
                            .TxtAlto.Text = CStr(AGrupoRep(j).Alto)

                        End With
                    Case 2
                        With Nivel2

                            .CboNivel.Text = CType(AGrupoRep(j).Campo, String)
                            .ChkMuestra.EditValue = AGrupoRep(j).Muestra
                            .Combo.TxtClave.Text = AGrupoRep(j).Texto
                            .ChkSp.EditValue = AGrupoRep(j).Sp
                            .ChkRepite.EditValue = AGrupoRep(j).Repite
                            .CboBorde.EditValue = AGrupoRep(j).Borde
                            .CboOrdenC.Text = AGrupoRep(j).OrdenC
                            .ChkAsc.Checked = AGrupoRep(j).OrdenAsc
                            .TxtAlto.Text = CStr(AGrupoRep(j).Alto)
                        End With
                    Case 3
                        With Nivel3

                            .CboNivel.Text = CType(AGrupoRep(j).Campo, String)
                            .ChkMuestra.EditValue = AGrupoRep(j).Muestra
                            .Combo.TxtClave.Text = AGrupoRep(j).Texto
                            .ChkSp.EditValue = AGrupoRep(j).Sp
                            .ChkRepite.EditValue = AGrupoRep(j).Repite
                            .CboBorde.EditValue = AGrupoRep(j).Borde
                            .CboOrdenC.Text = AGrupoRep(j).OrdenC
                            .ChkAsc.Checked = AGrupoRep(j).OrdenAsc
                            .TxtAlto.Text = CStr(AGrupoRep(j).Alto)
                        End With
                    Case 4
                        With Nivel4

                            .CboNivel.Text = CType(AGrupoRep(j).Campo, String)
                            .ChkMuestra.EditValue = AGrupoRep(j).Muestra
                            .Combo.TxtClave.Text = AGrupoRep(j).Texto
                            .ChkSp.EditValue = AGrupoRep(j).Sp
                            .ChkRepite.EditValue = AGrupoRep(j).Repite
                            .CboBorde.EditValue = AGrupoRep(j).Borde
                            .CboOrdenC.Text = AGrupoRep(j).OrdenC
                            .ChkAsc.Checked = AGrupoRep(j).OrdenAsc
                            .TxtAlto.Text = CStr(AGrupoRep(j).Alto)
                        End With
                    Case 5
                        With Nivel5

                            .CboNivel.Text = CType(AGrupoRep(j).Campo, String)
                            .ChkMuestra.EditValue = AGrupoRep(j).Muestra
                            .Combo.TxtClave.Text = AGrupoRep(j).Texto
                            .ChkSp.EditValue = AGrupoRep(j).Sp
                            .ChkRepite.EditValue = AGrupoRep(j).Repite
                            .CboBorde.EditValue = AGrupoRep(j).Borde
                            .CboOrdenC.Text = AGrupoRep(j).OrdenC
                            .ChkAsc.Checked = AGrupoRep(j).OrdenAsc
                            .TxtAlto.Text = CStr(AGrupoRep(j).Alto)
                        End With
                    Case 6
                        With Nivel6

                            .CboNivel.Text = CType(AGrupoRep(j).Campo, String)
                            .ChkMuestra.EditValue = AGrupoRep(j).Muestra
                            .Combo.TxtClave.Text = AGrupoRep(j).Texto
                            .ChkSp.EditValue = AGrupoRep(j).Sp
                            .ChkRepite.EditValue = AGrupoRep(j).Repite
                            .CboBorde.EditValue = AGrupoRep(j).Borde
                            .CboOrdenC.Text = AGrupoRep(j).OrdenC
                            .ChkAsc.Checked = AGrupoRep(j).OrdenAsc
                            .TxtAlto.Text = CStr(AGrupoRep(j).Alto)
                        End With
                    Case 7
                        With Nivel7

                            .CboNivel.Text = CType(AGrupoRep(j).Campo, String)
                            .ChkMuestra.EditValue = AGrupoRep(j).Muestra
                            .Combo.TxtClave.Text = AGrupoRep(j).Texto
                            .ChkSp.EditValue = AGrupoRep(j).Sp
                            .ChkRepite.EditValue = AGrupoRep(j).Repite
                            .CboBorde.EditValue = AGrupoRep(j).Borde
                            .CboOrdenC.Text = AGrupoRep(j).OrdenC
                            .ChkAsc.Checked = AGrupoRep(j).OrdenAsc
                            .TxtAlto.Text = CStr(AGrupoRep(j).Alto)
                        End With

                End Select


            Next





            Dim Pnivel As NivelReporte
            Pnivel = Nivel4
            Nivel1.Visible = True
            Nivel2.Visible = True
            Nivel3.Visible = True
            Nivel4.Visible = True
            Nivel5.Visible = True
            Nivel6.Visible = True
            Nivel7.Visible = True
            Select Case VItems
                Case 1

                    Pnivel = Nivel1
                    Nivel2.Visible = False
                    Nivel3.Visible = False
                    Nivel4.Visible = False
                    Nivel5.Visible = False
                    Nivel6.Visible = False
                    Nivel7.Visible = False
                Case 2
                    Pnivel = Nivel2
                    Nivel3.Visible = False
                    Nivel4.Visible = False
                    Nivel5.Visible = False
                    Nivel6.Visible = False
                    Nivel7.Visible = False
                Case 3
                    Pnivel = Nivel3
                    Nivel4.Visible = False
                    Nivel5.Visible = False
                    Nivel6.Visible = False
                    Nivel7.Visible = False

                Case 4
                    Pnivel = Nivel4
                    Nivel5.Visible = False
                    Nivel6.Visible = False
                    Nivel7.Visible = False


                Case 5
                    Pnivel = Nivel5
                    Nivel6.Visible = False
                    Nivel7.Visible = False

                Case 6
                    Pnivel = Nivel6
                    Nivel7.Visible = False
                Case 7
                    Pnivel = Nivel7

            End Select
            ValidaNivel()


            

            

        Catch ex As Exception
            'Cl_Funciones.DesplegarError(ex)
        End Try




    End Sub
    Public Sub LlenarLista()
        Try

            VItems = Niveles
            ReDim AGrupoRep(Niveles)
            ReDim ACampos(Niveles)




            Dim j As Integer

            With Nivel1
                .CboNivel.Text = ""
                .ChkMuestra.Checked = False
                .Combo.TxtClave.Text = "*"
                .CboOrdenC.Text = ""
                .TxtAlto.EditValue = 15
            End With

            With Nivel2
                .CboNivel.Text = ""
                .ChkMuestra.Checked = False
                .Combo.TxtClave.Text = "*"
                .CboOrdenC.Text = ""
            End With

            With Nivel3
                .CboNivel.Text = ""
                .ChkMuestra.Checked = False
                .Combo.TxtClave.Text = "*"
                .CboOrdenC.Text = ""
            End With

            With Nivel4
                .CboNivel.Text = ""
                .ChkMuestra.Checked = False
                .Combo.TxtClave.Text = "*"
                .CboOrdenC.Text = ""
            End With

            With Nivel5
                .CboNivel.Text = ""
                .ChkMuestra.Checked = False
                .Combo.TxtClave.Text = "*"
                .CboOrdenC.Text = ""
            End With

            With Nivel6
                .CboNivel.Text = ""
                .ChkMuestra.Checked = False
                .Combo.TxtClave.Text = "*"
                .CboOrdenC.Text = ""
            End With

            With Nivel7
                .CboNivel.Text = ""
                .ChkMuestra.Checked = False
                .Combo.TxtClave.Text = "*"
                .CboOrdenC.Text = ""
            End With



            Nivel1.CboNivel.Properties.Items.Clear()
            Nivel2.CboNivel.Properties.Items.Clear()
            Nivel3.CboNivel.Properties.Items.Clear()
            Nivel4.CboNivel.Properties.Items.Clear()
            Nivel5.CboNivel.Properties.Items.Clear()
            Nivel6.CboNivel.Properties.Items.Clear()
            Nivel7.CboNivel.Properties.Items.Clear()

            Nivel1.CboOrdenC.Properties.Items.Clear()
            Nivel2.CboOrdenC.Properties.Items.Clear()
            Nivel3.CboOrdenC.Properties.Items.Clear()
            Nivel4.CboOrdenC.Properties.Items.Clear()
            Nivel5.CboOrdenC.Properties.Items.Clear()
            Nivel6.CboOrdenC.Properties.Items.Clear()
            Nivel7.CboOrdenC.Properties.Items.Clear()

            Try


                For j = 0 To ALista.Length - 1
                    Nivel1.CboNivel.Properties.Items.Add(ALista(j))
                    Nivel2.CboNivel.Properties.Items.Add(ALista(j))
                    Nivel3.CboNivel.Properties.Items.Add(ALista(j))
                    Nivel4.CboNivel.Properties.Items.Add(ALista(j))
                    Nivel5.CboNivel.Properties.Items.Add(ALista(j))
                    Nivel6.CboNivel.Properties.Items.Add(ALista(j))
                    Nivel7.CboNivel.Properties.Items.Add(ALista(j))




                Next j
            Catch ex As Exception
                'El vector de opciones de nivel es mayor

            End Try
            'Try

            '    For j = 0 To AOrden.Length - 1
            '        Nivel1.CboOrdenC.Properties.Items.Add(AOrden1(j))
            '        Nivel2.CboOrdenC.Properties.Items.Add(AOrden1(j))
            '        Nivel3.CboOrdenC.Properties.Items.Add(AOrden1(j))
            '        Nivel4.CboOrdenC.Properties.Items.Add(AOrden1(j))
            '        Nivel5.CboOrdenC.Properties.Items.Add(AOrden1(j))
            '        Nivel6.CboOrdenC.Properties.Items.Add(AOrden1(j))
            '    Next j

            'Catch ex As Exception

            'End Try


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try




    End Sub
    

    Private Sub GruposReporte_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        AsignarForma()
        VNivel = Nivel1

    End Sub
    Public Sub AsignarForma()
        Nivel1.frm = frm
        Nivel2.frm = frm
        Nivel3.frm = frm
        Nivel4.frm = frm
        Nivel5.frm = frm
        Nivel6.frm = frm
        Nivel7.frm = frm
    End Sub

    Public Sub ValidaGrupos()
        Nivel1.ValidarSecciones()
        Nivel2.ValidarSecciones()
        Nivel3.ValidarSecciones()
        Nivel4.ValidarSecciones()
        Nivel5.ValidarSecciones()
        Nivel6.ValidarSecciones()
        Nivel7.ValidarSecciones()

        

    End Sub
    ''' <summary>
    ''' Obtiene las condiciones para los informe segun los filtros seleccionados
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
	Public Function GetCondicion() As String
		Dim StrCondicion As String = ""
		If Nivel1.CboNivel.Text <> "" Then
			StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel1.Combo, Nivel1.Combo.LblNombre.Text)
		End If
		If Nivel2.CboNivel.Text <> "" Then
			StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel2.Combo, Nivel2.Combo.LblNombre.Text)
		End If
		If Nivel3.CboNivel.Text <> "" Then
			StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel3.Combo, Nivel3.Combo.LblNombre.Text)
		End If
		If Nivel4.CboNivel.Text <> "" Then
			StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel4.Combo, Nivel4.Combo.LblNombre.Text)
		End If
		If Nivel5.CboNivel.Text <> "" Then
			StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel5.Combo, Nivel5.Combo.LblNombre.Text)
		End If
		If Nivel6.CboNivel.Text <> "" Then
			StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel6.Combo, Nivel6.Combo.LblNombre.Text)
		End If
		If Nivel7.CboNivel.Text <> "" Then
			StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel7.Combo, Nivel7.Combo.LblNombre.Text)
		End If
		Return StrCondicion
	End Function
    ''' <summary>
    ''' Obtiene las condiciones para los informe segun los filtros seleccionados
    ''' </summary>
    ''' <param name="lista">lista con las colunas que no se validan</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetCondicion(lista() As String) As String
        Dim StrCondicion As String = ""

        'Valida que la columna no esta vacia y que no se encuentre en la lista valor por defecto -1
        'Si se encuentra en la lista devenve la posición de la columna de la lista
        If Nivel1.CboNivel.Text <> "" And Array.IndexOf(lista, Nivel1.CboNivel.Text) < 0 Then
            StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel1.Combo, Nivel1.Combo.LblNombre.Text)
        End If
        If Nivel2.CboNivel.Text <> "" And Array.IndexOf(lista, Nivel2.CboNivel.Text) < 0 Then
            StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel2.Combo, Nivel2.Combo.LblNombre.Text)
        End If
        If Nivel3.CboNivel.Text <> "" And Array.IndexOf(lista, Nivel3.CboNivel.Text) < 0 Then
            StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel3.Combo, Nivel3.Combo.LblNombre.Text)
        End If
        If Nivel4.CboNivel.Text <> "" And Array.IndexOf(lista, Nivel4.CboNivel.Text) < 0 Then
            StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel4.Combo, Nivel4.Combo.LblNombre.Text)
        End If
        If Nivel5.CboNivel.Text <> "" And Array.IndexOf(lista, Nivel5.CboNivel.Text) < 0 Then
            StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel5.Combo, Nivel5.Combo.LblNombre.Text)
        End If
        If Nivel6.CboNivel.Text <> "" And Array.IndexOf(lista, Nivel6.CboNivel.Text) < 0 Then
            StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel6.Combo, Nivel6.Combo.LblNombre.Text)
        End If
        If Nivel7.CboNivel.Text <> "" And Array.IndexOf(lista, Nivel7.CboNivel.Text) < 0 Then
            StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel7.Combo, Nivel7.Combo.LblNombre.Text)
        End If
        Return StrCondicion
	End Function
	Public Function GetIncluirCondicion(ByVal PFiltro As String) As String
		Dim StrCondicion As String = ""
		If Nivel1.CboNivel.Text = PFiltro Then
			StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel1.Combo, Nivel1.Combo.LblNombre.Text)
		End If
		If Nivel2.CboNivel.Text = PFiltro Then
			StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel2.Combo, Nivel2.Combo.LblNombre.Text)
		End If
		If Nivel3.CboNivel.Text = PFiltro Then
			StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel3.Combo, Nivel3.Combo.LblNombre.Text)
		End If
		If Nivel4.CboNivel.Text = PFiltro Then
			StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel4.Combo, Nivel4.Combo.LblNombre.Text)
		End If
		If Nivel5.CboNivel.Text = PFiltro Then
			StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel5.Combo, Nivel5.Combo.LblNombre.Text)
		End If
		If Nivel6.CboNivel.Text = PFiltro Then
			StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel6.Combo, Nivel6.Combo.LblNombre.Text)
		End If
		If Nivel7.CboNivel.Text = PFiltro Then
			StrCondicion += Cl_FuncionesBD.GetCondCombo(Nivel7.Combo, Nivel7.Combo.LblNombre.Text)
		End If
		Return StrCondicion
	End Function
    Public Function EvaluarGrupo(ByVal PintNivel As Byte) As Boolean



        Select Case PintNivel
            Case 1
                If Nivel2.PbolImprime Or Nivel3.PbolImprime Or Nivel4.PbolImprime Or Nivel5.PbolImprime Or Nivel6.PbolImprime Or Nivel7.PbolImprime Then
                    Return True
                End If
            Case 2
                If Nivel3.PbolImprime Or Nivel4.PbolImprime Or Nivel5.PbolImprime Or Nivel6.PbolImprime Or Nivel7.PbolImprime Then
                    Return True
                End If
            Case 3
                If Nivel4.PbolImprime Or Nivel5.PbolImprime Or Nivel6.PbolImprime Or Nivel7.PbolImprime Then
                    Return True
                End If
            Case 4
                If Nivel5.PbolImprime Or Nivel6.PbolImprime Or Nivel7.PbolImprime Then
                    Return True
                End If

            Case 5
                If Nivel6.PbolImprime Or Nivel7.PbolImprime Then
                    Return True
                End If

            Case 6
                If Nivel7.PbolImprime Then
                    Return True
                End If


        End Select

    End Function
    Public Sub EvaluaNivelGrupoNew(ByVal PintNivel As Byte, ByRef Pnivel As NivelReporte, ByRef PNegrilla As Boolean, ByRef PArr As Integer, ByRef StrCodigo As String, ByRef StrDescripcion As String, ByRef Campo() As String)

        StrCodigo = "StrCodigo" & PintNivel
        StrDescripcion = "StrDescripcion" & PintNivel
        Dim j As Integer
        For j = 1 To 9
            Campo(j) = "StrCampo" & j & PintNivel
        Next

        Select Case PintNivel
            Case 1
                Pnivel = Nivel1
            Case 2
                Pnivel = Nivel2

            Case 3
                Pnivel = Nivel3

            Case 4
                Pnivel = Nivel4
            Case 5
                Pnivel = Nivel5
            Case 6
                Pnivel = Nivel6
            Case 7
                Pnivel = Nivel7
            Case Else


        End Select
        PNegrilla = EvaluarGrupo(PintNivel)
        If PNegrilla = True Then
            'PArr = 15
        End If
    End Sub
    

    Public Sub New()

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    End Sub

    Private Sub Nivel1_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles Nivel1.Enter, Nivel2.Enter, Nivel3.Enter, Nivel4.Enter, Nivel5.Enter, Nivel6.Enter, Nivel7.Enter
        Nivel1.CboNivel.BackColor = Color.White
        Nivel2.CboNivel.BackColor = Color.White
        Nivel3.CboNivel.BackColor = Color.White
        Nivel4.CboNivel.BackColor = Color.White
        Nivel5.CboNivel.BackColor = Color.White
        Nivel6.CboNivel.BackColor = Color.White
        Nivel7.CboNivel.BackColor = Color.White
        VNivel = CType(sender, NivelReporte)
        VNivel.CboNivel.BackColor = Color.AliceBlue

    End Sub

    Private Sub Nivel1_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Nivel1.GotFocus, Nivel2.GotFocus


    End Sub


    Private Sub CmdSube_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdSube.Click
        Subir()
        ValidaNivel()
    End Sub

    Private Sub Bajar()
        
        Dim NivelR As New NivelReporte
        Dim NumNivel As Integer

        Select Case VNivel.Name
            Case "Nivel1"
                NumNivel = 1
            Case "Nivel2"
                NumNivel = 2
            Case "Nivel3"
                NumNivel = 3
            Case "Nivel4"
                NumNivel = 4
            Case "Nivel5"
                NumNivel = 5
            Case "Nivel6"
                NumNivel = 6
            Case "Nivel7"
                NumNivel = 7
        End Select
        If NumNivel < VItems Then

            Select Case NumNivel
                Case 1
                    NivelR = Nivel2
                Case 2
                    NivelR = Nivel3
                Case 3
                    NivelR = Nivel4
                Case 4
                    NivelR = Nivel5
                Case 5
                    NivelR = Nivel6
                Case 6
                    NivelR = Nivel7
                Case 7
                    NivelR = Nivel1
            End Select
            Cambiar(VNivel, NivelR)
        End If
    End Sub
    Private Sub Subir()

        Dim NivelR As New NivelReporte
        Dim NumNivel As Integer
        Select Case VNivel.Name

            Case "Nivel1"
                NumNivel = 1
            Case "Nivel2"
                NumNivel = 2
            Case "Nivel3"
                NumNivel = 3
            Case "Nivel4"
                NumNivel = 4
            Case "Nivel5"
                NumNivel = 5
            Case "Nivel6"
                NumNivel = 6
            Case "Nivel7"
                NumNivel = 7
        End Select
        If NumNivel > 1 Then

            Select Case NumNivel
                Case 1
                    NivelR = Nivel7
                Case 2
                    NivelR = Nivel1
                Case 3
                    NivelR = Nivel2
                Case 4
                    NivelR = Nivel3
                Case 5
                    NivelR = Nivel4
                Case 6
                    NivelR = Nivel5
                Case 7
                    NivelR = Nivel6
            End Select
            Cambiar(VNivel, NivelR)
        End If
    End Sub
    Private Sub Cambiar(ByVal NivD As NivelReporte, ByVal NivO As NivelReporte)
        Dim Niv As New NivelReporte

        Niv.CboNivel.Text = NivO.CboNivel.Text
        Niv.ChkMuestra.Checked = NivO.ChkMuestra.Checked
        Niv.Combo.TxtClave.Text = NivO.Combo.TxtClave.Text
        Niv.ChkSp.Checked = NivO.ChkSp.Checked
        Niv.ChkRepite.Checked = NivO.ChkRepite.Checked
        Niv.CboBorde.EditValue = NivO.CboBorde.EditValue
        Niv.TxtAlto.EditValue = NivO.TxtAlto.EditValue
        Niv.CboOrdenC.Text = NivO.CboOrdenC.Text
        Niv.ChkAsc.Checked = NivO.ChkAsc.Checked

        NivO.CboNivel.Text = NivD.CboNivel.Text
        NivO.ChkMuestra.Checked = NivD.ChkMuestra.Checked
        NivO.Combo.TxtClave.Text = NivD.Combo.TxtClave.Text
        NivO.ChkSp.Checked = NivD.ChkSp.Checked
        NivO.ChkRepite.Checked = NivD.ChkRepite.Checked
        NivO.CboBorde.EditValue = NivD.CboBorde.EditValue
        NivO.TxtAlto.EditValue = NivD.TxtAlto.EditValue

        NivO.CboOrdenC.Text = NivD.CboOrdenC.Text
        NivO.ChkAsc.Checked = NivD.ChkAsc.Checked

        NivD.CboNivel.Text = Niv.CboNivel.Text
        NivD.ChkMuestra.Checked = Niv.ChkMuestra.Checked
        NivD.Combo.TxtClave.Text = Niv.Combo.TxtClave.Text
        NivD.ChkSp.Checked = Niv.ChkSp.Checked
        NivD.ChkRepite.Checked = Niv.ChkRepite.Checked
        NivD.CboBorde.EditValue = Niv.CboBorde.EditValue
        NivD.TxtAlto.EditValue = Niv.TxtAlto.EditValue
        NivD.CboOrdenC.Text = Niv.CboOrdenC.Text
        NivD.ChkAsc.Checked = Niv.ChkAsc.Checked

        VNivel = NivO
        NivO.CboNivel.BackColor = Color.AliceBlue
        NivD.CboNivel.BackColor = Color.White
    End Sub

    
    Private Sub CmdBaja_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdBaja.Click
        Bajar()
        ValidaNivel()
    End Sub
    Public Sub VaciarCampos()
        ACampos = Nothing
    End Sub
    Public Function LimpiarCampos(ByVal J As Integer) As Boolean
        ACampos(J).StrCampoC = ""
        ACampos(J).StrCampoD = ""
        ACampos(J).StrCampoO = ""
        ACampos(J).StrCampo1 = ""
        ACampos(J).StrCampo2 = ""
        ACampos(J).StrCampo3 = ""
        ACampos(J).StrCampo4 = ""
        ACampos(J).StrCampo5 = ""
        ACampos(J).StrCampo6 = ""
        ACampos(J).StrCampo7 = ""
        ACampos(J).StrCampo8 = ""
        ACampos(J).StrCampo9 = ""
        ACampos(J).StrCampo10 = ""
        ACampos(J).StrCampo11 = ""
        ACampos(J).StrCampo12 = ""
        ACampos(J).StrCampo13 = ""
        ACampos(J).StrCampo14 = ""
        ACampos(J).StrCampo15 = ""
        ACampos(J).StrCampoDO = ""
        ACampos(J).StrCampoDCA = ""
        ACampos(J).StrCampoDD = ""
        ACampos(J).StrCampoD1 = ""
    End Function
    Public Sub ValidaCamposSel(ByVal J As Integer, ByVal PInforme As HgiInforme)

        'If AGrupoRep(J).Campo = "" Or (AGrupoRep(J).Muestra = False And PInforme.ChkAgrupaSeccion1.Checked = False) Then
        'LimpiarCampos(J)
        'End If

        If AGrupoRep(J).Muestra = False And PInforme.ChkAgrupaSeccion1.Checked = False Then
            LimpiarCampos(J)
        End If



    End Sub
    Public Function GetTabla(ByVal PTabla As String) As HgiComboTabla
        If Nivel1.Combo.Tabla = PTabla Then
            Return Nivel1.Combo
        End If
        If Nivel2.Combo.Tabla = PTabla Then
            Return Nivel2.Combo
        End If
        If Nivel3.Combo.Tabla = PTabla Then
            Return Nivel3.Combo
        End If
        If Nivel4.Combo.Tabla = PTabla Then
            Return Nivel4.Combo
        End If
        If Nivel5.Combo.Tabla = PTabla Then
            Return Nivel5.Combo
        End If
        If Nivel6.Combo.Tabla = PTabla Then
            Return Nivel6.Combo
        End If

        If Nivel7.Combo.Tabla = PTabla Then
            Return Nivel7.Combo
        End If

        Return Nothing

        
    End Function
    Public Function ValidaCampos(Pinforme As String, PCampo As String) As Boolean
        Dim j As Integer
        ValidaCampos = True
        Try
            For j = 1 To Me.VItems
                Me.LimpiarCampos(j)
                If Me.AGrupoRep(j).Campo <> "" Then
                    With Me.ACampos(j)




                        Select Case Pinforme
                            Case "Comprobante Informe Diario", "Comprobante Informe Diario-T"
                                Select Case Me.AGrupoRep(j).Campo
                                    Case "Tarifa Iva"
                                        If Me.AGrupoRep(j).Texto <> "*" Then
                                            ValidaCampos = False

                                        End If

                                End Select

                        End Select

                    End With

                End If

            Next

        Catch ex As Exception

        End Try
    End Function
    Public Function XValidaCampos(ByRef PGrupoReporte As GruposReporte, Pinforme As String, PCampo As String) As Boolean
        Dim j As Integer
        XValidaCampos = True
        Try
            For j = 1 To PGrupoReporte.VItems
                PGrupoReporte.LimpiarCampos(j)
                If PGrupoReporte.AGrupoRep(j).Campo <> "" Then
                    With PGrupoReporte.ACampos(j)




                        Select Case Pinforme
                            Case "Comprobante Informe Diario", "Comprobante Informe Diario-T"
                                Select Case PGrupoReporte.AGrupoRep(j).Campo
                                    Case "Tarifa Iva"
                                        If PGrupoReporte.AGrupoRep(j).Texto <> "*" Then
                                            XValidaCampos = False

                                        End If

                                    Case ""
                                    Case Else
                                        .StrCampoC = " TblDocumentos.IntDocumento "
                                        Cl_FuncionesForms.NoCampo(PGrupoReporte.AGrupoRep(j).Campo)

                                End Select

                        End Select

                    End With

                End If

            Next

        Catch ex As Exception

        End Try
    End Function
        

End Class
