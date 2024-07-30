Imports FworkHgi

Public Class Ctrl_FrmGenerarFactura
    Private forma As FrmGenerarFactura
    Private cmd As Cl_EjecutarSQL

    Public Sub New(ByVal form As FrmGenerarFactura)
        forma = form
        cmd = New Cl_EjecutarSQL()
    End Sub


    Public Sub LeerDetalle()
        Try
            Cl_FuncionesBD.QryDevengadoEmpleadoFactura()
            Cl_FuncionesBD.QryPrestacionesSocialesEmpleadoFactura()
            Cl_FuncionesBD.QrySeguridadSocialEmpleadoFactura()
            Dim StrCondicion As String
            Dim StrCondicion2 As String
            Dim FuncionLiquidar As New Cl_FuncionesLiquidar

            StrCondicion = "(Select StrIdEmpleado from tblempleados" & vbCrLf
            StrCondicion += "Where StrIdEmpleado = StrIdEmpleado" & vbCrLf
            StrCondicion2 = Cl_FuncionesBD.GetCondCombo(forma.TblSucursal, "StrSucursal")
            StrCondicion2 += Cl_FuncionesBD.GetCondCombo(forma.TblCCosto, "StrCCosto")
            StrCondicion2 += Cl_FuncionesBD.GetCondCombo(forma.TblSubCCosto, "StrSubCCosto")
            StrCondicion2 += Cl_FuncionesBD.GetCondCombo(forma.TblEmpleados, "StrIdEmpleado")
            StrCondicion += StrCondicion2

            StrCondicion += ")"

            ' FuncionLiquidar.CrearDeduccionesYpagosEmpleado(False, StrCondicion)

            Dim StrSql As String
            StrSql = "Select TblPagosEmpleado.IntAno as Ano" & vbCrLf
            StrSql += ",TblPagosEmpleado.IntPeriodo as Periodo" & vbCrLf
            StrSql += ",TblTerceros.StrIdTercero as Tercero " & vbCrLf
            StrSql += ",TblPagosEmpleado.StrEmpleado Empleado" & vbCrLf
            StrSql += ",tblempleados.StrNombre  Nombre" & vbCrLf
            StrSql += ",Max(TblEmpleados.StrPuesto) as Puesto " & vbCrLf
            StrSql += ",TblPagosEmpleado.IntContrato Contrato" & vbCrLf
            StrSql += ", Sum (TblPagosEmpleado.Devengado) Devengado" & vbCrLf
            StrSql += " , Sum(TblPresSociales.Cesantias + TblPresSociales.Primas + TblPresSociales.Vacaciones ) as PresSociales" & vbCrLf
            StrSql += "  , Sum(TblSeguridadSocial.Salud + TblSeguridadSocial.Pension + TblSeguridadSocial.Riesgos + TblSeguridadSocial.CCF + TblSeguridadSocial.Sena + TblSeguridadSocial.ICBF) as ASeguridadSocial" & vbCrLf
            StrSql += " From QryDevengadoEmpleadoFactura TblPagosEmpleado " & vbCrLf
            StrSql += " INNER JOIN TblEmpleados ON TblPagosEmpleado.StrEmpleado = TblEmpleados.StrIdEmpleado " & vbCrLf
            StrSql += " LEFT JOIN TblPuesto  ON  TblEmpleados.StrPuesto = TblPuesto.StrIdPuesto " & vbCrLf
            StrSql += " LEFT JOIN TblTerceros  ON  TblPuesto.StrTercero = TblTerceros.StrIdTercero " & vbCrLf
            StrSql += "  INNER JOIN QryPrestacionesSocialesEmpleadoFactura AS TblPresSociales ON TblPagosEmpleado.IntEmpresa = TblPresSociales.IntEmpresa
                           AND TblPagosEmpleado.IntAno = TblPresSociales.IntAno AND TblPagosEmpleado.IntPeriodo = TblPresSociales.IntPeriodo AND
                           TblPagosEmpleado.StrEmpleado = TblPresSociales.StrEmpleado AND TblPagosEmpleado.IntContrato = TblPresSociales.IntContrato " & vbCrLf

            StrSql += " INNER JOIN  QrySeguridadSocialEmpleadoFactura  TblSeguridadSocial ON TblPagosEmpleado.IntEmpresa = TblSeguridadSocial.IntEmpresa AND TblPagosEmpleado.IntAno = TblSeguridadSocial.IntAno AND 
                         TblPagosEmpleado.IntPeriodo = TblSeguridadSocial.IntPeriodo AND TblPagosEmpleado.StrEmpleado = TblSeguridadSocial.StrEmpleado AND 
                         TblPagosEmpleado.IntContrato = TblSeguridadSocial.IntContrato " & vbCrLf
            StrSql += " Where TblPagosEmpleado.Intempresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += " And TblPagosEmpleado.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += " And TblPagosEmpleado.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            StrSql += StrCondicion2
            StrSql += Cl_FuncionesBD.GetCondCombo(forma.TblPuesto, "StrPuesto")
            StrSql += "GROUP  BY  TblPagosEmpleado.IntAno
                       ,TblPagosEmpleado.IntPeriodo
		               ,TblTerceros.StrIdTercero
		               ,TblPagosEmpleado.StrEmpleado
		               ,TblEmpleados.StrNombre
		               ,TblPagosEmpleado.IntContrato"

            forma.DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables("TB1")
            cmd.ds.Tables("TB1").Columns("Ano").DefaultValue = Cl_VariablesGlobales.AgnoActual
            cmd.ds.Tables("TB1").Columns("Periodo").DefaultValue = Cl_VariablesGlobales.PeriodoActual
            'cmd.ds.Tables("TB1").Columns("Empleado").DefaultValue = forma.TblPpal.TxtClave.Text





            With forma.DgrDetalle
                .GridView1.Columns("Ano").Visible = False
                .GridView1.Columns("Periodo").Visible = False
                .GridView1.Columns("Tercero").Visible = False
                .GridView1.Columns("Puesto").Visible = False


                .GridView1.Columns("Empleado").Tag = "TblEmpleados"
                forma.DgrDetalle.Formatogrid(False)
                '.PonerFormatoColumna("Horas", Cl_VariablesGlobales.FormatoCantidad)
                '.PonerFormatoColumna("Valor", Cl_VariablesGlobales.FormatoValor)
                .PonerFormatoColumna("Devengado", Cl_VariablesGlobales.RePFormatoValorTot)
                .GridView1.BestFitColumns()
            End With




        Catch ex As Exception
            Throw ex
        End Try


    End Sub

    Sub GenerarNovedadesFactura()
        Dim i As Integer
        Dim Registros As DataTable = New DataTable
        Cl_FuncionesBD.ValidaNovedades(4)
        Dim Porcentaje As Double = Replace(forma.TxtPorcentaje.Text, "%", "") / 100

        Try
            Registros = cmd.ds.Tables("TB1")
            For i = 0 To Registros.Rows.Count - 1

                'se inserta el valor de las prestaciones sociales
                GeneraNovedadesFactura(Registros.Rows(i)("Tercero"), Registros.Rows(i)("Empleado"), Registros.Rows(i)("Puesto"), Registros.Rows(i)("Contrato"), forma.TblProdutoPrestacionesSociales.TxtClave.Text, Registros.Rows(i)("PresSociales"), Registros.Rows(i)("Nombre"), 1)
                'se inserta el valor de la seguridad social
                GeneraNovedadesFactura(Registros.Rows(i)("Tercero"), Registros.Rows(i)("Empleado"), Registros.Rows(i)("Puesto"), Registros.Rows(i)("Contrato"), forma.TblProductoSeguridadSocial.TxtClave.Text, Registros.Rows(i)("ASeguridadSocial"), Registros.Rows(i)("Nombre"), 2)

                If Porcentaje <> 0 Then
                    GeneraNovedadesFactura(Registros.Rows(i)("Tercero"), Registros.Rows(i)("Empleado"), Registros.Rows(i)("Puesto"), Registros.Rows(i)("Contrato"), forma.TblProductoAdministracion.TxtClave.Text, ((Registros.Rows(i)("Devengado") + Registros.Rows(i)("ASeguridadSocial") + Registros.Rows(i)("PresSociales")) * Porcentaje), Registros.Rows(i)("Nombre"), 3)
                Else
                    GeneraNovedadesFactura(Registros.Rows(i)("Tercero"), Registros.Rows(i)("Empleado"), Registros.Rows(i)("Puesto"), Registros.Rows(i)("Contrato"), forma.TblProductoAdministracion.TxtClave.Text, CInt(forma.TxtValor.Text), Registros.Rows(i)("Nombre"), 3)
                End If
                'genera las novedades segun los conceptos y el porducto
                GeneraNovedadesFacturaXConceptos(Registros.Rows(i)("Tercero"), Registros.Rows(i)("Empleado"), Registros.Rows(i)("Puesto"), Registros.Rows(i)("Contrato"), Registros.Rows(i)("Nombre"))
            Next
        Catch ex As Exception
            Throw ex
        End Try
    End Sub


    ''' <summary>
    ''' inserta las novedades en la tabla de novedades documento
    ''' </summary>
    ''' <param name="PstrTercero"></param>
    ''' <param name="PstrPuesto"></param>
    ''' <param name="PIntContrato"></param>
    ''' <param name="PstrProducto"></param>
    ''' <param name="PIntValorUnitario"></param>
    ''' <returns></returns>
    Public Function GeneraNovedadesFactura(ByVal PstrTercero As String, ByVal PstrEmpleado As String, ByVal PstrPuesto As String, ByVal PIntContrato As Integer, ByVal PstrProducto As String, ByVal PIntValorUnitario As Double, ByVal StrObservaciones As String, ByVal PStrSerie1 As String) As Boolean

        Dim StrSql As String = ""
        Dim FechaInicial, FechaFinal As Date

        Try

            FechaInicial = Cl_VariablesGlobales.FechaInicial
            FechaFinal = Cl_VariablesGlobales.FechaFinal


            StrSql = "insert into tblnovedadesDocumentos(Tipo,IntEmpresa,Strtercero,StrDoc,StrDocumentoRef,StrProducto,  StrSerie, StrSerie1, IntCantidad, IntValorUnitario,DatFecha,DatFechaI,DatFechaF,IntOrigen, StrDescripcion)" & vbCrLf
            StrSql += "select 1" & vbCrLf
            StrSql += "," & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += ",'" & PstrTercero & "'" & vbCrLf
            StrSql += ",'" & PstrPuesto & "'" & vbCrLf
            StrSql += "," & PIntContrato & vbCrLf
            StrSql += ",'" & PstrProducto & "'" & vbCrLf
            StrSql += ",'" & PstrEmpleado & "'" & vbCrLf
            StrSql += ",'" & PStrSerie1 & "'" & vbCrLf
            StrSql += ",1" & vbCrLf
            StrSql += "," & PIntValorUnitario & vbCrLf
            StrSql += ",'" & Date.Now() & "'" & vbCrLf
            StrSql += ",'" & FechaInicial & "'" & vbCrLf
            StrSql += ",'" & FechaFinal & "'" & vbCrLf
            StrSql += ",4" & vbCrLf
            StrSql += ",'" & StrObservaciones & "'" & vbCrLf


            Cl_Funciones.EjecutaInstruccion(StrSql, 1)



            Return True

        Catch ex As Exception
            Throw ex
            Return False
        End Try
    End Function

    Sub GeneraNovedadesFacturaXConceptos(ByVal PstrTercero As String, ByVal PstrEmpleado As String, ByVal PstrPuesto As String, ByVal PIntContrato As Integer, ByVal StrObservaciones As String)
        Dim StrSql As String = ""


        Try

            StrSql = "insert into tblnovedadesDocumentos(Tipo,IntEmpresa,Strtercero,StrDoc,StrDocumentoRef,StrProducto,  StrSerie,IntCantidad, IntValorUnitario,DatFecha,DatFechaI,DatFechaF,IntOrigen, StrDescripcion)" & vbCrLf
            StrSql += "select 1" & vbCrLf
            StrSql += "," & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += ",'" & PstrTercero & "'" & vbCrLf
            StrSql += ",'" & PstrPuesto & "'" & vbCrLf
            StrSql += "," & PIntContrato & vbCrLf
            StrSql += ",TblConceptosNom.StrProducto" & vbCrLf
            StrSql += ",'" & PstrEmpleado & "'" & vbCrLf
            StrSql += ",1" & vbCrLf
            StrSql += ",sum (TblLiquidacion.intValor ) valor" & vbCrLf
            StrSql += ",'" & Date.Now() & "'" & vbCrLf
            StrSql += ",'" & Cl_VariablesGlobales.FechaInicial & "'" & vbCrLf
            StrSql += ",'" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
            StrSql += ",4" & vbCrLf
            StrSql += ",'" & StrObservaciones & "'" & vbCrLf
            StrSql += " From TblLiquidacion
                        INNER Join TblConceptosNom ON TblConceptosNom.StridConcepto = TblLiquidacion.StrConcepto  " & vbCrLf
            StrSql += " Where TblLiquidacion.Intempresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += " And TblLiquidacion.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
            StrSql += " And TblLiquidacion.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
            StrSql += " And StrEmpleado = '" & PstrEmpleado & "'" & vbCrLf
            StrSql += " And TblLiquidacion.IntContrato =  " & PIntContrato & vbCrLf
            StrSql += " And TblConceptosNom.StrProducto <> '0' " & vbCrLf
            StrSql += " group By TblConceptosNom.StrProducto " & vbCrLf

            Cl_Funciones.EjecutaInstruccion(StrSql, 1)


        Catch ex As Exception
            Throw ex

        End Try
    End Sub

End Class
