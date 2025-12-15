Imports FworkHgi
Public Class FrmCaso
    Dim comando As New Cl_EjecutarSQL
    Dim LECTOR As BindingSource
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL

    Private Sub FrmInicio_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Cl_FuncionesForms.CentrarForma(Me)

        With CboEnvio
            .Properties.DisplayMember = "Descripcion"
            .Properties.ValueMember = "Codigo"
            .Properties.DataSource = Cl_Funciones.GetDatosFijos("EnvioEmail")
            .Inicializa1()
        End With
        Tercero.TxtClave.Text = ""
        If Cl_VariablesGlobales.IdNitEmpresa = "811021438" Then
            Referencia.Tabla = "TblReferenciasTercero"

        Else
            Referencia.Tabla = "TblReferencias"
        End If
        Tercero.Focus()

    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click

        Cl_FuncionesBD.CreaCaso(MemObservacion.Text, Tercero.TxtClave.Text, TipoEvento.TxtClave.Text, Referencia.TxtClave.Text, TxtSolicito1.Text, "0", 0, CboEnvio.EditValue, "", Nothing)
        LeerDetalle(True)
        LimpiarDatos()

        Try

        Catch ex As Exception
        End Try
    End Sub
    Private Sub LimpiarDatos()
        'Tercero.TxtClave.Text = ""
        Referencia.TxtClave.Text = ""
        TipoEvento.TxtClave.Text = ""
        TxtSolicito1.Text = ""
        LblDP.Text = ""
        MemObservacion.Text = ""
        Tercero.Focus()
    End Sub
    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            StrSql = "Select IntIdEvento as Caso"
            StrSql = StrSql & ",DatFecha as Fecha"
            StrSql = StrSql & ",StrTipoEvento as Tipo"
            StrSql = StrSql & ",StrReferencia as Referencia"
            StrSql = StrSql & ",IntEstado as Estado"
            StrSql = StrSql & ",StrSolicito as Usuario"
            StrSql = StrSql & ",StrDescripcion as Detalle"
            StrSql = StrSql & " From TblEventos "
            StrSql = StrSql & " Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual
            StrSql = StrSql & " And StrTercero = '" & Tercero.TxtClave.Text & "'"
            If Len(Referencia.TxtClave.Text) > 0 Then
                StrSql = StrSql & " And StrReferencia = '" & Referencia.TxtClave.Text & "'"

            End If
            StrSql = StrSql & " And StrTercero = '" & Tercero.TxtClave.Text & "'"
            StrSql = StrSql & " And IntEstado <> 9"
            StrSql = StrSql & " Order by DatFecha desc"

            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            FormatoGrid()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub
    Public Sub FormatoGrid()

        With DgrDetalle.GridView1
            '.Columns("Valor").Width = 100
            DgrDetalle.Formatogrid(False)
            DgrDetalle.AltoAnchoGrid(1500, 1500, 10)
            .Columns("Caso").DisplayFormat.FormatString = "#"
            '.Columns("Valor").DisplayFormat.FormatString = Formato
        End With

    End Sub



    Private Sub Tercero_TeclaEnter(ByVal Sender As Object) Handles Tercero.TeclaEnter
        Try
            LeerDetalle(True)
            If Cl_FuncionesBD.GetTerceroCampoInteger(Tercero.TxtClave.Text, "IntTEstado") = 0 Then
                Cl_FuncionesForms.MensajeCritico("Tercero Inactivo")

            End If
            If Cl_FuncionesBD.ValidaTerceroCarteraVencida(Tercero.TxtClave.Text) = 1 Then
                Cl_FuncionesForms.MensajeCritico("Tercero Con Cartera Vencida")
            End If

            Referencia.CampoClave1 = Tercero.TxtClave.Text
            LblTelefono.Text = Cl_FuncionesBD.GetTerceroCampoString(Tercero.TxtClave.Text, "StrTelefono")
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Referencia_TeclaEnter(ByVal Sender As Object) Handles Referencia.TeclaEnter
        Try
            LeerDetalle(True)
            If Cl_FuncionesBD.GetEmpresaCampoByte("IntCasoValidaContrato") = 1 Then
                If Cl_FuncionesBD.TerceroReferenciaValida(Tercero.TxtClave.Text, Referencia.TxtClave.Text, Date.Now.Date) = False Then
                    Cl_FuncionesForms.MensajeCritico("Tercero Referencia Invalido")
                End If
            End If

            TxtSolicito1.Text = Cl_FuncionesBD.GetDirectoresProyecto(Tercero.TxtClave.Text, Referencia.TxtClave.Text, 1)
            LblDP.Text = Cl_FuncionesBD.GetDirectoresProyecto(Tercero.TxtClave.Text, Referencia.TxtClave.Text, 0)




            Dim CMDFOR As New Cl_EjecutarSQL
            With CboTipo
                .Properties.DisplayMember = "Contacto"
                .Properties.ValueMember = "Id"
                .Properties.DataSource = CMDFOR.SelectSql(Cl_FuncionesBD.GetSqlDPNom(Tercero.TxtClave.Text, Referencia.TxtClave.Text, 0))
                .Properties.DropDownRows = 5
            End With






        Catch ex As Exception

        End Try
    End Sub

    Private Sub CboTipo_EditValueChanged(sender As Object, e As EventArgs) Handles CboTipo.EditValueChanged
        Dim fila As DataRowView
        fila = CboTipo.GetSelectedDataRow
        TxtSolicito1.Text = fila.Item(1).ToString
    End Sub
End Class