
Public Class FrmUsuariosXPerfil
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Public cmd As Cl_EjecutarSQL
    Dim dt As DataTable
    Dim sql As String = ""

    Private Sub FrmPermisosXGrupo_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        cmd = New Cl_EjecutarSQL
        Cl_FuncionesForms.CentrarForma(Me)
        HgiGrid1.GridView1.OptionsView.ShowGroupPanel = False
        TblPerfil.TxtClave.Focus()
    End Sub

    ''' <summary>
    ''' Cargar los usuarios para este perfil
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub CargarUsuariosXPerfil()
        sql = ""
        sql += "Select TblUsuariosXPerfil.Usuario" & vbCrLf
        sql += ",TblUsuariosXPerfil.Perfil" & vbCrLf
        sql += ",TblUsuariosXPerfil.Activado" & vbCrLf
        sql += "From TblUsuariosXPerfil" & vbCrLf
        Select Case RGTipo.EditValue
            Case 1
                sql += "Where Perfil='" & TblPerfil.TxtClave.Text & "'"
                sql += "Order by Usuario"
            Case 2
                sql += "Where Usuario='" & TblPerfil.TxtClave.Text & "'"
                sql += "Order by Perfil"
        End Select


        HgiGrid1.DataSource = Nothing
        HgiGrid1.DataSource = cmd.SelectSqlDataSet(sql, "TB1").Tables("TB1")

        'Formato de las columnas
        cmd.ds.Tables(0).Columns("Activado").DefaultValue = 1
        HgiGrid1.GridView1.Columns("Usuario").Visible = True
        HgiGrid1.GridView1.Columns("Perfil").Visible = True
        Select Case RGTipo.EditValue
            Case 1
                cmd.ds.Tables("TB1").Columns("Perfil").DefaultValue = TblPerfil.TxtClave.Text
                HgiGrid1.GridView1.Columns("Perfil").Visible = False
                HgiGrid1.GridView1.Columns("Usuario").Tag = "TblUsuarios"
                HgiGrid1.GridView1.Columns("Usuario").ColumnEdit = Cl_Funciones.GetHgiLookup("TblUsuarios", 2)
                HgiGrid1.GridView1.Columns("Usuario").Width = 400


            Case 2
                cmd.ds.Tables("TB1").Columns("Usuario").DefaultValue = TblPerfil.TxtClave.Text
                HgiGrid1.GridView1.Columns("Usuario").Visible = False
                HgiGrid1.GridView1.Columns("Perfil").Tag = "TblPerfiles"
                HgiGrid1.GridView1.Columns("Perfil").ColumnEdit = Cl_Funciones.GetHgiLookup("TblPerfiles", 2)
                HgiGrid1.GridView1.Columns("Perfil").Width = 400
        End Select

        'HgiGrid1.GridView1.Columns(0).Tag = "TblUsuarios"

        'HgiGrid1.GridView1.Columns(2).Visible = False
        HgiGrid1.GridView1.Focus()
    End Sub

    ''' <summary>
    ''' Guardar cambios realizados en la opcion
    ''' </summary>
    ''' <remarks></remarks>
    Friend Sub Guardar()
        Dim result As String
        result = cmd.ActualizarDatosDataSet2("Tb1")
        If result = "OK" Then
            Cl_FuncionesForms.MensajeSatisfactorio("El registro se actualizó correctamente")
        Else
            Cl_FuncionesForms.MensajeError(result)
        End If
    End Sub



    Private Sub BtnGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnGuardar.Click
        Guardar()
    End Sub



    Private Sub TblPerfil_TeclaEnter(ByVal Sender As Object) Handles TblPerfil.TeclaEnter
        CargarUsuariosXPerfil()
    End Sub

    Private Sub RGTipo_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RGTipo.SelectedIndexChanged
        TblPerfil.TxtClave.Text = ""
        Select Case RGTipo.EditValue
            Case 1
                TblPerfil.titulo = "Perfil"
                TblPerfil.Tabla = "TblPerfiles"
            Case 2
                TblPerfil.titulo = "Usuario"
                TblPerfil.Tabla = "TblUsuarios"
        End Select
        TblPerfil.TxtClave.Focus()

    End Sub
End Class