Imports FworkHgi

Public Class Ctrl_FrmProduccion
    Private forma As FrmProduccion
    Private cmd As Cl_EjecutarSQL
    Public PorAnimal As Boolean

    Public Sub New(ByVal form As FrmProduccion)
        forma = form
        cmd = New Cl_EjecutarSQL()
    End Sub

    Public Sub LeerDetalleAnimal(ByVal BolFoco As Boolean, ByVal BolSoloMes As Boolean)
        Try
            Dim StrSql As String
            PorAnimal = True
            StrSql = " select Animal " & vbCrLf
            StrSql += ",Parto" & vbCrLf
            StrSql += ",Fecha" & vbCrLf
            StrSql += ",Peso1 as AM" & vbCrLf
            StrSql += ",Peso2 as PM" & vbCrLf
            StrSql += "From TblProduccion " & vbCrLf
            StrSql += "Where Animal = '" & forma.TblAnimal.TxtClave.Text & "'" & vbCrLf

            StrSql += "And Fecha >= '" & Cl_VariablesGlobales.FechaInicial & "'" & vbCrLf
            If BolSoloMes Then
                StrSql += "And Fecha <= '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
            End If
            'StrSql += "And Fecha >= '" & Cl_FuncionesFecha.Fecha(forma.DatDesde.EditValue) & "'" & vbCrLf
            'StrSql += "And Fecha <= '" & Cl_FuncionesFecha.Fecha(forma.DatHasta.EditValue) & "'" & vbCrLf
            StrSql += "Order By IntId" & vbCrLf
            forma.DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            cmd.ds.Tables("TB1").Columns("AM").DefaultValue = 0
            cmd.ds.Tables("TB1").Columns("PM").DefaultValue = 0
            FormatoGridAnimal()
            If BolFoco = True Then
                forma.DgrDetalle.GridView1.MoveLast()
                forma.DgrDetalle.Focus()
            End If
            MostrarTotal()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub
    Public Sub LeerDetalle(ByVal BolFoco As Boolean)
        Try
            Dim StrSql As String
            PorAnimal = False
            StrSql = " select Animal " & vbCrLf
            StrSql += ",Parto" & vbCrLf
            StrSql += ",Fecha" & vbCrLf
            StrSql += ",Peso1 as AM" & vbCrLf
            StrSql += ",Peso2 as PM" & vbCrLf
            StrSql += "From TblProduccion " & vbCrLf

            StrSql += "Where Fecha = '" & Cl_FuncionesFecha.Fecha(forma.DatFecha.EditValue) & "'" & vbCrLf
            StrSql += "Order By IntId" & vbCrLf
            forma.DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            cmd.ds.Tables("TB1").Columns("AM").DefaultValue = 0
            cmd.ds.Tables("TB1").Columns("PM").DefaultValue = 0
            With forma.DgrDetalle.GridView1
                .Columns("Animal").Tag = "TblAnimales"
                .Columns("Fecha").Visible = False
                .Columns("Parto").Visible = False
                forma.DgrDetalle.Formatogrid(False)
                forma.DgrDetalle.AltoAnchoGrid(800, 800, 10)
                forma.DgrDetalle.PonerTotalGrid("AM", 1)
                forma.DgrDetalle.PonerTotalGrid("PM", 1)



            End With
            If BolFoco = True Then
                forma.DgrDetalle.Focus()
            End If
            MostrarTotal()
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub

    Public Sub DatosFijosGrid()
        Try
            With forma.DgrDetalle.GridView1
                If PorAnimal Then
                    .SetRowCellValue(.FocusedRowHandle, "Animal", forma.TblAnimal.TxtClave.Text)
                Else
                    .SetRowCellValue(.FocusedRowHandle, "Fecha", forma.DatFecha.Text)
                End If

            End With
        Catch ex As Exception

        End Try
    End Sub
    Public Sub CambiaCelda()
        Try
            With forma.DgrDetalle.GridView1
                forma.XmAnimal.TxtClave.Text = .GetRowCellDisplayText(.FocusedRowHandle, "Animal")
                guardar()
            End With
        Catch ex As Exception



        End Try
    End Sub

    Public Sub guardar()
        Dim StrResultado As String
        Try
            If cmd.ds.HasChanges Then
                StrResultado = cmd.ActualizarDatosDataSet(cmd.ds, "TB1")
                If StrResultado = "OK" Then
                    'Cl_FuncionesForms.MensajeSatisfactorio("El registro se guardo con éxito")
                Else
                    'Cl_FuncionesForms.MensajeError(StrResultado)
                End If
            End If
            MostrarTotal()



        Catch ex As Exception
        End Try
    End Sub

    Public Sub FormatoGridAnimal()
        With forma.DgrDetalle.GridView1
            .Columns("Animal").Visible = False
            .Columns("Parto").Visible = False
            forma.DgrDetalle.Formatogrid(False)
            forma.DgrDetalle.AltoAnchoGrid(800, 800, 10)
            forma.DgrDetalle.PonerTotalGrid("AM", 1)
            forma.DgrDetalle.PonerTotalGrid("PM", 1)



        End With

    End Sub
    
    Private Sub MostrarTotal()
        If PorAnimal Then
            forma.TxtTotal.EditValue = Cl_GeneralGanadero.ProduccionFechaAnimal(Cl_VariablesGlobales.FechaInicial, Cl_VariablesGlobales.FechaFinal, forma.TblAnimal.TxtClave.Text, 1)
            forma.TxtPromedio.EditValue = Cl_GeneralGanadero.ProduccionFechaAnimal(Cl_VariablesGlobales.FechaInicial, Cl_VariablesGlobales.FechaFinal, forma.TblAnimal.TxtClave.Text, 2)
            forma.TxtVacas.EditValue = Cl_GeneralGanadero.ProduccionFechaAnimal(Cl_VariablesGlobales.FechaInicial, Cl_VariablesGlobales.FechaFinal, forma.TblAnimal.TxtClave.Text, 3)
            forma.LblVacas.Text = "Dias"
        Else
            forma.TxtTotal.EditValue = Cl_GeneralGanadero.ProduccionFechaAnimal(forma.DatFecha.Text, forma.DatFecha.Text, "*", 1)
            forma.TxtPromedio.EditValue = Cl_GeneralGanadero.ProduccionFechaAnimal(forma.DatFecha.Text, forma.DatFecha.Text, "*", 2)
            forma.TxtVacas.EditValue = Cl_GeneralGanadero.ProduccionFechaAnimal(forma.DatFecha.Text, forma.DatFecha.Text, "*", 3)
            forma.LblVacas.Text = "Vacas"

        End If
        

    End Sub
    Public Sub ValidaTecla(ByVal e As System.Windows.Forms.KeyEventArgs)

        Try
            
            If e.KeyCode = Keys.F3 Then
                If PorAnimal Then
                    forma.TblAnimal.TxtClave.Focus()
                Else
                    forma.DatFecha.Focus()
                End If


            End If
            

        Catch ex As Exception

        End Try
    End Sub

End Class
