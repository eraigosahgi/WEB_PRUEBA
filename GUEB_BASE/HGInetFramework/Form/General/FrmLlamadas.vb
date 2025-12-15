Imports FworkHgi
Imports System.Array
Imports System.IO


Public Class FrmLlamadas
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    'Dim editar, ingresar, eliminar, anular, imprimir As Boolean
    'Public ControlesActivar(0) As Cl_Versiones.ControlesHgi
    Dim StrOpcion1 As String



    Private Sub FrmInicio_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        cmd = New Cl_EjecutarSQL

        'ControlesActivar(0).pcontrol = Me.Escuchar
        'ControlesActivar(0).popcion = Cl_Versiones.AccionFrm.Imprimir
        
        Select Case Cl_VariablesGlobales.IdAplicativo
            Case 1
                StrOpcion1 = "10715"

            Case Else
                StrOpcion1 = "10715"


        End Select
        'Cl_Versiones.ActivarOpcionesxForm(ControlesActivar, StrOpcion)
        Cl_FuncionesForms.CentrarForma(Me)

        DatFechaI.EditValue = Now.Date
        DatFechaF.EditValue = Now.Date
        'SetPermisosGrid()
        GetDatos()

    End Sub
    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Public Sub GetDatos()
        Try
            Dim StrSql As String
            Dim FechaI As Date
            Dim FechaF As Date
            FechaI = DatFechaI.DateTime.Date & " 00:00"
            Fechaf = DatFechaF.DateTime.Date & " 23:59"
            StrSql = "Select calldate as Fecha" & vbCrLf
            StrSql += ",calldate as Hora" & vbCrLf
            StrSql += ",Src as Origen" & vbCrLf
            StrSql += ",Dst as Destino" & vbCrLf
            StrSql += ",tbleventosllamada.IntEvento as Caso" & vbCrLf
            StrSql += ",Cdr.DContext as Contexto" & vbCrLf
            StrSql += ",Cdr.Disposition as Estado" & vbCrLf
            StrSql += ",Cdr.Canal as Canal" & vbCrLf
            StrSql += ",Cdr.Duration as duracion" & vbCrLf
            StrSql += ",Cdr.UniqueId as Identificador" & vbCrLf

            StrSql += "From QryCdr as Cdr" & vbCrLf
            StrSql += "Left Join tbleventosllamada On Cdr.UniqueId = tbleventosllamada.StrLlamada" & vbCrLf

            StrSql += "Where cast(left(Cdr.calldate,11) as datetime) >= '" & FechaI & "'" & vbCrLf
            StrSql += "And cast(left(Cdr.calldate,11) as datetime) <= '" & Fechaf & "'" & vbCrLf




            'StrSql += "Order by DatFechaI" & vbCrLf

            Dgr.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            'cmd.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            'cmd.ds.Tables(0).Columns("Tercero").DefaultValue = Tercero.TxtClave.Text
            'cmd.ds.Tables(0).Columns("Renovacion").DefaultValue = 1
            'Dgr.GridView1.Columns("Empresa").Visible = False
            'Dgr.GridView1.Columns("Tercero").Visible = False
            'Dgr.GridView1.Columns("Referencia").Tag = "TblReferencias"
            Dgr.GridView1.Columns("Hora").DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
            'Dgr.GridView1.Columns("Hora").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
            Dgr.GridView1.Columns("Hora").DisplayFormat.FormatString = "t"

            Dgr.Formatogrid(False)
            'Dgr.GridView1.Columns("Comentario").Width = 150
            'Dgr.GridView1.Columns("Destino").Width = 100
            Dgr.GridView1.Columns("Identificador").Width = 100
            Dgr.AltoAnchoGrid(1000, 1000, 20)
            Dgr.SetPermisosGrid(StrOpcion1)


        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try

    End Sub

    Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles Dgr.CambiaFila
        Try
            cmd.GrabarGrid()
        Catch ex As Exception

        End Try
    End Sub

    'Private Sub SetPermisosGrid()
    '    Dim DtPermisos As New DataTable
    '    Dim i, n As Integer
    '    Dim BIngresar, BEliminar As Byte

    'DtPermisos = Cl_Versiones.OpcionesxForm("10715")
    '    n = DtPermisos.Rows.Count
    '    If n > 0 Then
    '        For i = 0 To n - 1
    '            editar = DtPermisos.Rows(i).Item("Editar")
    '            ingresar = DtPermisos.Rows(i).Item("ingresar")
    '            eliminar = DtPermisos.Rows(i).Item("Eliminar")
    '            anular = DtPermisos.Rows(i).Item("Anular")
    '            imprimir = DtPermisos.Rows(i).Item("imprimir")
    '        Next
    '    End If
    '    Dgr.SoloLectura = Not (editar)

    '    Dgr.GridView1.OptionsBehavior.AllowAddRows = ingresar
    '    Dgr.GridView1.OptionsBehavior.AllowDeleteRows = eliminar
    '    If ingresar Then
    '        BIngresar = 0
    '    Else
    '        BIngresar = 1
    '    End If
    '    If eliminar Then
    '        BEliminar = 0
    '    Else
    '        BEliminar = 1
    '    End If
    '    Dgr.GridView1.OptionsBehavior.AllowAddRows = BIngresar
    '    Dgr.GridView1.OptionsBehavior.AllowDeleteRows = BEliminar




    'End Sub


    Private Sub DatFecha_TeclaEnter(Sender As Object) Handles DatFechaI.TeclaEnter, DatFechaF.TeclaEnter
        GetDatos()
    End Sub

    Private Sub Dgr_DoubleClick(sender As Object, e As EventArgs) Handles Dgr.DoubleClick
        If Dgr.imprimir Then
            MuestraLlamada()
        End If
        

    End Sub
    
    Private Sub MuestraLlamada()
        Dim Directorio As String = "C:\Tmp\Sonidos\Prueba\"
        Dim Archivo As String = ""
        Dim Sonido As String = ""
        Directorio = Cl_FuncionesBD.GetEmpresaCampoString("StrRutaCdr") & "\"
        Try
            With Dgr.GridView1
                Try
                    Archivo = LTrim(RTrim(.GetRowCellValue(.FocusedRowHandle, "Identificador")))
                Catch ex As Exception
                End Try
                Sonido = Directorio & Archivo & ".Wav"
                If Cl_FuncionesArchivos.ValidarArchivo(Sonido, True) Then
                    Dim forma As New FrmSonido
                    forma.Url = Sonido
                    forma.ShowDialog()
                End If
            End With
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub
End Class