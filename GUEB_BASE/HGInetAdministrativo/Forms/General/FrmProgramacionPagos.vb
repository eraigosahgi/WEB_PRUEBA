Imports FworkHgi
Imports HGInetFormularios
Imports System.Array
Imports System.IO

Public Class FrmProgramacionPagos
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    Dim editar, ingresar, eliminar, anular, imprimir As Boolean

    Private Sub FrmInicio_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        cmd = New Cl_EjecutarSQL
        Cl_FuncionesForms.CentrarForma(Me)
        DatFechaPago.EditValue = Now.Date
        DatFechaCorte.EditValue = Now.Date
        TblParametro1.titulo = Cl_VariablesGlobales.DocParametro1
        TblParametro1.TxtClave.Text = "*"


    End Sub
    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Public Sub GetDatos(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            StrSql = "Select TblProgramacionPagos.IntEmpresa as Empresa" & vbCrLf
            StrSql += ",TblProgramacionPagos.IntTransaccion as Tr" & vbCrLf
            StrSql += ",TblProgramacionPagos.IntDocumento as Documento" & vbCrLf
            StrSql += ",TblProgramacionPagos.IntDocRef as DocRef" & vbCrLf
            If Cl_VariablesGlobales.DocParametro1 <> "" Then
                StrSql += ",TblProgramacionPagos.StrParametroDoc  [" & Cl_VariablesGlobales.DocParametro1 & "]" & vbCrLf
            End If
            StrSql += ",TblTerceros.StrIdTercero as Tercero" & vbCrLf
            StrSql += ",TblTerceros.StrNombre as Nombre" & vbCrLf
            StrSql += ",TblProgramacionPagos.DatFecha as Fecha" & vbCrLf

            StrSql += ",TblDocumentos.DatFecha as FechaDoc" & vbCrLf
            StrSql += ",TblDocumentos.DatVencimiento as Vence" & vbCrLf

            
            StrSql += ",TblProgramacionPagos.IntSaldo as Saldo" & vbCrLf
            StrSql += ",TblProgramacionPagos.IntPago as Pago" & vbCrLf
            StrSql += ",TblProgramacionPagos.IntPagar as Pagar" & vbCrLf
            StrSql += ",TblProgramacionPagos.StrDetalle as Detalle" & vbCrLf

            StrSql += "From TblProgramacionPagos " & vbCrLf
            StrSql += "Inner Join TblDocumentos On TblProgramacionPagos.IntEmpresa = TblDocumentos.IntEmpresa And TblProgramacionPagos.IntTransaccion = TblDocumentos.IntTransaccion And TblProgramacionPagos.IntDocumento = TblDocumentos.IntDocumento" & vbCrLf
            StrSql += "Inner Join TblTerceros On TblDocumentos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
            StrSql += "Where TblProgramacionPagos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And TblProgramacionPagos.DatFecha = '" & DatFechaPago.EditValue & "'" & vbCrLf
			If ChkOrdenRazonS.Checked = True Then
				StrSql += "order by Nombre" & vbCrLf
			End If


            cmd = New Cl_EjecutarSQL()
            LeerDatosComando(cmd)
            'forma.DgrDetalle.DataSource = cmdDet.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")


            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            cmd.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            cmd.ds.Tables(0).Columns("Fecha").DefaultValue = DatFechaPago.EditValue
            'cmd.ds.Tables(0).Columns("Etapa").DefaultValue = 0
            Try
                DgrDetalle.GridView1.Columns("Empresa").Visible = False
                DgrDetalle.GridView1.Columns("Fecha").Visible = False

                'Dgr.GridView1.Columns("Tercero").Visible = False

                DgrDetalle.Formatogrid(False)
                DgrDetalle.PonerTotalGrid("Saldo", 1)
                DgrDetalle.PonerTotalGrid("Pago", 1)
                DgrDetalle.GridView1.Columns("Documento").Width = 70
                DgrDetalle.GridView1.Columns("Nombre").Width = 200
                DgrDetalle.GridView1.Columns("Saldo").MinWidth = 80
                DgrDetalle.GridView1.Columns(Cl_VariablesGlobales.DocParametro1).Width = 50
                DgrDetalle.GridView1.Columns("Pago").MinWidth = 80
                DgrDetalle.GridView1.Columns("Detalle").Width = 200


            Catch ex As Exception

            End Try

            If Foco = True Then
                If Foco = True Then
                    DgrDetalle.GridView1.FocusedColumn = DgrDetalle.GridView1.Columns("Transaccion")
                    DgrDetalle.GridView1.MoveLast()
                    DgrDetalle.Focus()
                End If
            End If

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
        ChkSeleccionar.Text = "Desmarcar Todos"
        ChkSeleccionar.Checked = True
    End Sub

    Private Sub DatFecha_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DatFechaPago.EditValueChanged
        GetDatos(True)
    End Sub

    Private Sub DatFecha_TeclaEnter(ByVal Sender As Object) Handles DatFechaPago.TeclaEnter
        GetDatos(True)
    End Sub


    Private Sub Dgr_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
        cmd.GrabarGridVariasTablas()
    End Sub

    Private Sub ChkSeleccionar_CheckedChanged(sender As Object, e As EventArgs) Handles ChkSeleccionar.CheckedChanged
        Dim i As Integer = 0
        If ChkSeleccionar.Checked = True Then
            ChkSeleccionar.Text = "Desmarcar Todos"
            For i = 0 To cmd.ds.Tables("TB1").Rows.Count - 1
                cmd.ds.Tables("TB1").Rows(i)("Pagar") = True
            Next
        Else
            ChkSeleccionar.Text = "Marcar Todos"
            For i = 0 To cmd.ds.Tables("TB1").Rows.Count - 1
                cmd.ds.Tables("TB1").Rows(i)("Pagar") = False
            Next
        End If
        cmd.GrabarGridVariasTablas()
    End Sub

	Private Sub CmdCargar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdCargar.Click
        Dim Strsql As String
        Strsql = "Delete From TblProgramacionPagos" & vbCrLf
        Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And DatFecha = '" & DatFechaPago.EditValue & "'" & vbCrLf
        Cl_Funciones.EjecutaInstruccion(Strsql, 1)



        Strsql = "Insert Into TblProgramacionPagos(DatFecha,IntEmpresa,IntTransaccion,IntDocumento,IntDocRef,StrParametroDoc,IntSaldo,IntPago,StrUsuarioEjecuta)" & vbCrLf
        Strsql += "Select '" & DatFechaPago.EditValue & "',QryCartera.IntEmpresa" & vbCrLf
        Strsql += ",QryCartera.IntTransaccion" & vbCrLf
        Strsql += ",QryCartera.IntDocumento" & vbCrLf
        Strsql += ",TblDocumentos.IntDocRef" & vbCrLf
        Strsql += ",TblDocumentos.StrParametroDoc" & vbCrLf
        Strsql += ",Sum(IntSaldoF)" & vbCrLf
        Strsql += ",Sum(IntSaldoF)" & vbCrLf
        Strsql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "' As StrUsuarioEjecuta" & vbCrLf
        'Strsql += ",0" & vbCrLf & vbCrLf
        Strsql += "from QryCartera" & vbCrLf
        Strsql += "Left join TblTransacciones on QryCartera.IntEmpresa = TblTransacciones.IntEmpresa and QryCartera.IntTransaccion = TblTransacciones.IntIdTransaccion" & vbCrLf
        Strsql += "Inner Join TblDocumentos ON QryCartera.IntEmpresa = TblDocumentos.IntEmpresa and QryCartera.IntTransaccion = TblDocumentos.IntTransaccion And QryCartera.IntDocumento = TblDocumentos.IntDocumento " & vbCrLf
		Strsql += "Where QryCartera.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        Strsql += "And QryCartera.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And QryCartera.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
        Strsql += "and TblTransacciones.IntCxP = 1" & vbCrLf
        Strsql += "and QryCartera.DatVencimiento <= '" & DatFechaCorte.EditValue & "'" & vbCrLf
        If ChkSoloFecha.Checked Then
            Strsql += "and QryCartera.DatVencimiento = '" & DatFechaCorte.EditValue & "'" & vbCrLf
        End If
        Strsql += Cl_FuncionesBD.GetCondCombo(TblParametro1, "TblDocumentos.StrParametroDoc")
        Strsql += "Group By QryCartera.IntEmpresa,QryCartera.IntTransaccion,QryCartera.IntDocumento  ,TblDocumentos.IntDocRef, TblDocumentos.StrParametroDoc" & vbCrLf
		Strsql += "Having Sum(IntSaldoF) <> 0" & vbCrLf

        Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        GetDatos(True)
    End Sub

    Private Sub CmdFinalizar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdFinalizar.Click
        Dim Strsql As String
        Try
            'cmd.GrabarGridVariasTablas()
            Strsql = "Delete From TblProgramacionPagos" & vbCrLf
            Strsql += "Where IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And DatFecha = '" & DatFechaPago.EditValue & "'" & vbCrLf
            Strsql += "And IntPago =0" & vbCrLf
            Strsql += "or IntPagar= 0" & vbCrLf

            Cl_Funciones.EjecutaInstruccion(Strsql, 1)
        Catch ex As Exception

        End Try

        GetDatos(True)
    End Sub
    Private Sub LeerDatosComando(ByRef Cmd As Cl_EjecutarSQL)
        Dim j As Integer
        Dim SqlUpdate As String
        Dim SqlInsert As String
        Dim SqlDelete As String
        Dim StrCondicion As String
        Cmd.da.UpdateCommand = Cmd.SqlUpdate
        Cmd.da.DeleteCommand = Cmd.SqlDelete
        Cmd.da.InsertCommand = Cmd.SqlInsert
        Try

            Dim Param(8) As Cl_VariablesGlobales.Parametro


            Dim CmdTipoD As New Cl_EjecutarSQL(1)
            Param(1).Campo = "Empresa"
            Param(2).Campo = "Tr"
            Param(3).Campo = "Documento"
            Param(4).Campo = "Fecha"
            Param(5).Campo = "Saldo"
            Param(6).Campo = "Pago"
            Param(7).Campo = "Detalle"
            Param(8).Campo = "Pagar"




            For j = 1 To UBound(Param)
                Cl_FuncionesBD.GetDatosParametro(Param(j))
                Cmd.SqlUpdate.Parameters.Add(New SqlClient.SqlParameter("@" & Param(j).Campo, Param(j).Tipo, Param(j).Tamamo, Param(j).Campo))
                Cmd.SqlInsert.Parameters.Add(New SqlClient.SqlParameter("@" & Param(j).Campo, Param(j).Tipo, Param(j).Tamamo, Param(j).Campo))
                Cmd.SqlDelete.Parameters.Add(New SqlClient.SqlParameter("@" & Param(j).Campo, Param(j).Tipo, Param(j).Tamamo, Param(j).Campo))
            Next

            'Condicion de los comandos
            StrCondicion = " Where IntEmpresa=@Empresa" & vbCrLf
            StrCondicion += "And IntTransaccion=@Tr" & vbCrLf
            StrCondicion += "And IntDocumento=@Documento" & vbCrLf
            StrCondicion += "And DatFecha=@Fecha" & vbCrLf
            
            'Comando Update
            SqlUpdate = "Update TblProgramacionPagos " & vbCrLf
            SqlUpdate += "Set IntPago=@Pago" & vbCrLf
            SqlUpdate += ", StrDetalle=@Detalle" & vbCrLf
            SqlUpdate += ", IntPagar=@Pagar" & vbCrLf

            SqlUpdate = SqlUpdate & StrCondicion
            Cmd.SqlUpdate.CommandText = SqlUpdate

            'Comando Insert
            SqlInsert = "Insert  into TblProgramacionPagos(DatFecha,IntEmpresa,IntTransaccion,intSaldo,IntPago"
            SqlInsert += ")"
            SqlInsert += " Select @Fecha" & vbCrLf
            SqlInsert += ",@Empresa" & vbCrLf
            SqlInsert += ",@Transaccion" & vbCrLf
            SqlInsert += ",@Documento" & vbCrLf
            SqlInsert += ",@Saldo" & vbCrLf
            SqlInsert += ",@Pago" & vbCrLf
            SqlInsert += ",@Detalle" & vbCrLf
            SqlInsert += ",@Pagar" & vbCrLf
            Cmd.SqlInsert.CommandText = SqlInsert

            'Comando Delete
            SqlDelete = "Delete From TblProgramacionPagos " & vbCrLf
            SqlDelete += StrCondicion & vbCrLf
            Cmd.SqlDelete.CommandText = SqlDelete

        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Public Sub New()

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    End Sub
End Class