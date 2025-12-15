Option Explicit On
Imports FworkHgi
Imports FworkHgi.Cl_FuncionesTexto
Imports System.Array
Imports System.IO

Public Structure Cesantias

    Dim Tipo As CampoPlano
    Dim Secuencia As CampoPlano
    Dim TipoDoc As CampoPlano
    Dim Identificacion As CampoPlano
    Dim PApellido As CampoPlano
    Dim SApellido As CampoPlano
    Dim PNombre As CampoPlano
    Dim SNombre As CampoPlano
    Dim CodAfc As CampoPlano
    Dim DesAfc As CampoPlano
    Dim Dias As CampoPlano
    Dim SalBasico As CampoPlano
    Dim Cesantias As CampoPlano






    Public Sub New(ByVal PFormato As String)
        
        Select Case PFormato
            Case "EnlaceOperativo"
                Tipo.Tamano = 2
                Tipo.Relleno = 0
                Tipo.Alin = 1
                Secuencia.Tamano = 5
                Secuencia.Relleno = 0
                Secuencia.Alin = 1
                TipoDoc.Tamano = 2
                Identificacion.Tamano = 16
                Identificacion.Relleno = 0
                Identificacion.Alin = 1

                PApellido.Tamano = 20
                SApellido.Tamano = 20
                PNombre.Tamano = 20
                SNombre.Tamano = 20
                CodAfc.Tamano = 2
                Dias.Tamano = 3
                Dias.Relleno = 0
                Dias.Alin = 1
                SalBasico.Tamano = 13
                SalBasico.Relleno = 0
                SalBasico.Alin = 1
                Cesantias.Tamano = 13
                Cesantias.Relleno = 0
                Cesantias.Alin = 1


            Case Else

                Tipo.Tamano = 0
                Secuencia.Tamano = 0
                TipoDoc.Tamano = 0
                Identificacion.Tamano = 0
                PApellido.Tamano = 0
                SApellido.Tamano = 0
                PNombre.Tamano = 0
                SNombre.Tamano = 0
                CodAfc.Tamano = 0
                DesAfc.Tamano = 0
                Dias.Tamano = 0
                SalBasico.Tamano = 0
                Cesantias.Tamano = 0




        End Select
    End Sub

End Structure




Public Class FrmExpCesantias
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim Strsql As String
    Dim SalarioMinimo As Double
    Dim cmd As New Cl_EjecutarSQL
    Dim NroSalariosTope As Integer = 25





    Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        SalarioMinimo = Cl_FuncionesBD.GetAnoCampoDouble(Cl_VariablesGlobales.AgnoActual, "IntSalarioMinimo")
        Cl_FuncionesForms.CentrarForma(Me)
        TblFondo.TxtClave.Text = "*"
        ArcArchivo.TxtArchivo.Text = Cl_VariablesGlobales.RutaTempo & "\Cesantias" & Cl_VariablesGlobales.AgnoActual & ".Txt"
        LeerDetalle(True)

    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub
    
    Public Sub LeerDetalle(ByVal Foco As Boolean)

        Try
            Dim StrSql As String
            StrSql = SqlCesantias(False)

            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            'cmd.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
            'DgrDetalle.GridView1.Columns("Ano").Visible = False
            'DgrDetalle.GridView1.Columns("Nombre").OptionsColumn.AllowFocus = False
            'DgrDetalle.GridView1.Columns("Empleado").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
            'DgrDetalle.GridView1.Columns("Nombre").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
            'DgrDetalle.GridView1.Columns("Total").Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Right
            'DgrDetalle.GridView1.Columns("Total").OptionsColumn.AllowFocus = False




            DgrDetalle.Formatogrid(False)
            'DgrDetalle.GridView1.BestFitColumns()
            

            DgrDetalle.AltoAnchoGrid(620, 620, 13)
            
            DgrDetalle.PonerTotalGrid("Cesantias", 1)
            DgrDetalle.PonerTotalGrid("Pago", 1)
            'DgrDetalle.GridView1.Columns("Pago").Width = 80







            If Foco = True Then
                DgrDetalle.Focus()
            End If



        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub
    




    'Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
    '    Try

    '        cmd.GrabarGrid()
    '    Catch ex As Exception

    '    End Try
    'End Sub





    Private Sub BtnGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnGenerar.Click
        Dim PEditar As Boolean = True
        Try
            EscribePlano(PEditar, ArcArchivo.TxtArchivo.Text)
        Catch ex As Exception
        End Try

    End Sub

    Private Sub EscribePlano(ByVal PEditar As Boolean, ByVal PArchivo As String)
        Cl_FuncionesArchivos.EliminarArchivo(PArchivo)
        Dim VPlano As New StreamWriter(PArchivo, True, System.Text.Encoding.Default)
        Select Case Me.RgFormato.EditValue
            Case 0, 1
                EscribeRegistro(VPlano, Me.RgFormato.EditValue)
                VPlano.Close()
                Cl_FuncionesForms.MensajeSatisfactorio("proceso Finalizado")
                If PEditar Then
                    Shell("notepad " & PArchivo, vbMaximizedFocus)
                End If
            Case Else
                Cl_FuncionesForms.MensajeCriticoOk("Formato No Soportado")

        End Select

        

    End Sub


    
    Private Sub EscribeRegistro(ByVal PPlano As StreamWriter, PFormato As Byte)
        Dim Empleado As String
        Dim Cmd As Cl_EjecutarSQL
        Dim Lector As DataTable
        Dim Separador As String
        Try
            Cmd = New Cl_EjecutarSQL(1)
            Lector = New DataTable
            Strsql = SqlCesantias(True)
            Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables("TB1")
            Dim J As Integer
            'Dim a As String = ""
            Separador = ""
            Dim MiRegistro As Cesantias
            Select Case PFormato
                Case 0
                    MiRegistro = New Cesantias("EnlaceOperativo")
                    Separador = ""
                Case 1
                    MiRegistro = New Cesantias("AportesEnlinea")
                    Separador = ","
                Case Else
                    MiRegistro = New Cesantias("EnlaceOperativo")

            End Select

            For J = 0 To Lector.Rows.Count - 1
                Empleado = Lector.Rows(J)("Empleado")



                Dim Linea As String

                With MiRegistro
                    If Lector.Rows(J)("Pago") > 0 Then


                        .Tipo.Valor = 2
                        .Secuencia.Valor = J + 1

                        .TipoDoc.Valor = Lector.Rows(J)("TipoId")
                        .Identificacion.Valor = Empleado
                        .PApellido.Valor = Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrPApellido")
                        .SApellido.Valor = Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrSApellido")
                        .PNombre.Valor = Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrPNombre")
                        .SNombre.Valor = Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrSNombre")
                        '.CodAfc.Valor = Microsoft.VisualBasic.Right(Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrFondoCesantias"), 2)
                        .CodAfc.Valor = Microsoft.VisualBasic.Mid(Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrFondoCesantias"), 3, 2)
                        .DesAfc.Valor = Cl_FuncionesBD.GetFondoCampoString(Cl_FuncionesBD.GetEmpleadoCampoString(Empleado, "StrFondoCesantias"), "StrDescripcion")
                        .Dias.Valor = Lector.Rows(J)("Dias")
                        .SalBasico.Valor = Lector.Rows(J)("Salario")
                        .Cesantias.Valor = Lector.Rows(J)("Pago")

                        








                        Linea = ""

                        Select Case PFormato
                            Case 0
                                Linea += FormateaCampo(.Tipo)
                                Linea += FormateaCampo(.Secuencia)
                                Linea += FormateaCampo(.TipoDoc)
                                Linea += FormateaCampo(.Identificacion)
                                Linea += FormateaCampo(.PApellido)
                                Linea += FormateaCampo(.SApellido)
                                Linea += FormateaCampo(.PNombre)
                                Linea += FormateaCampo(.SNombre)
                                Linea += FormateaCampo(.CodAfc)
                                Linea += FormateaCampo(.Dias)
                                Linea += FormateaCampo(.SalBasico)
                                Linea += FormateaCampo(.Cesantias)
                            Case 1
                                Linea += FormateaCampo(.TipoDoc)
                                Linea += Separador & FormateaCampo(.Identificacion)
                                Linea += Separador & FormateaCampo(.PApellido)
                                Linea += Separador & FormateaCampo(.SApellido)
                                Linea += Separador & FormateaCampo(.PNombre)
                                Linea += Separador & FormateaCampo(.SNombre)
                                Linea += Separador & FormateaCampo(.DesAfc)
                                'Linea += Separador & FormateaCampo(.Dias)
                                Linea += Separador & FormateaCampo(.SalBasico)
                                Linea += Separador & FormateaCampo(.Cesantias)
                            Case Else

                        End Select






                        PPlano.WriteLine(Linea)
                        PPlano.Flush()
                    End If
                End With

            Next J

        Catch ex As Exception

        End Try
    End Sub
    




    
  
    Private Function SqlCesantias(PSoloPago As Boolean) As String
        Dim Strsql As String
        Strsql = "Select StrEmpleado as Empleado" & vbCrLf
        Strsql += ",StrNombre as Nombre"
        Strsql += ",IntDocumento as Documento" & vbCrLf
        Strsql += ",StrTipoId as TipoId " & vbCrLf
        Strsql += ",floor(IntDiasLab) As Dias" & vbCrLf
        Strsql += ",floor(IntSalario) As Salario" & vbCrLf
        Strsql += ",floor(IntValor) As Cesantias" & vbCrLf
        Strsql += ",floor(IntPago) As Pago" & vbCrLf
        Strsql += "From TblCesantiasAno" & vbCrLf
        Strsql += "inner Join TblEmpleados On TblCesantiasAno.StrEmpleado = TblEmpleados.stridEmpleado" & vbCrLf
        Strsql += "Where IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
        Strsql += "And TblCesantiasAno.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
        'Strsql += "And TblEmpleados.StrFondoCesantias = '" & TblFondo.TxtClave.Text & "'" & vbCrLf
        Strsql += Cl_FuncionesBD.GetCondCombo(TblFondo, "TblEmpleados.StrFondoCesantias")
        If PSoloPago Then
            Strsql += "And IntPago > 0" & vbCrLf
        End If


        Return Strsql

    End Function


    Private Sub DgrDetalle_Guardar(ByVal sender As Object) Handles DgrDetalle.Guardar
        Cl_FuncionesForms.MensajeCritico("los Cambios deben realizrse por la opcion de movimiento")
    End Sub

    Private Sub TblFondo_TeclaEnter(Sender As Object) Handles TblFondo.TeclaEnter
        LeerDetalle(True)
    End Sub
End Class