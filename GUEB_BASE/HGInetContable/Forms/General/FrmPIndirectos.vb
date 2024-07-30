Option Explicit On
Imports FworkHgi

Public Class FrmPIndirectos
    Dim FuncionesBd As New Cl_FuncionesBD(Me)
    Dim FuncionesForms As New Cl_FuncionesForms(Me)
    Dim Strsql As String
    Dim cmd As New Cl_EjecutarSQL
    Dim PorTercero As Byte
	Dim LookValor As New HgiLoockup



    Private Sub FrmInicio(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        DatFecha.EditValue = Cl_VariablesGlobales.FechaFinal
		Cl_FuncionesForms.CentrarForma(Me)
		LookValor = Cl_Funciones.GetHgiLookup("ValorIndirectos", 2)

    End Sub



    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Public Sub LeerDetalle(ByVal Foco As Boolean)
        Try
            Dim StrSql As String
            StrSql = "Select IntId as Id" & vbCrLf
            StrSql += ",IntGrupo as Grupo" & vbCrLf
            StrSql += ",IntEmpresa as Empresa" & vbCrLf
            StrSql += ",IntModo as Modo" & vbCrLf
            StrSql += ",StrSucursal as Sucursal" & vbCrLf
            StrSql += ",StrCCosto as CCosto" & vbCrLf
            StrSql += ",StrSubCCosto as SubCCosto" & vbCrLf
            StrSql += ",StrCBase as CtaBase" & vbCrLf
            StrSql += ",StrCDebito as CtaDebito" & vbCrLf
			StrSql += ",StrCCredito as CtaCredito" & vbCrLf
			StrSql += ",IntTipo as Valor" & vbCrLf
            StrSql += ",StrSucursalDes as SucursalDes" & vbCrLf
            StrSql += ",StrCCostoDes as CCostoDes" & vbCrLf
            StrSql += ",StrSubCCostoDes as SubCCostoDes" & vbCrLf
            StrSql += ",IntPorcentaje as Porcentaje" & vbCrLf
            StrSql += ",IntVisible as Visible" & vbCrLf
            StrSql += "From TblParIndirectos" & vbCrLf
            StrSql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            StrSql += "And IntModo = " & Cl_VariablesGlobales.ModoActual & vbCrLf
            StrSql += "And IntGrupo = '" & TblGrupo.TxtClave.Text & "'" & vbCrLf


            DgrDetalle.DataSource = cmd.SelectSqlDataSet(StrSql, "TB1").Tables(0)
            cmd.ds.Tables(0).Columns("Empresa").DefaultValue = Cl_VariablesGlobales.EmpresaActual
            cmd.ds.Tables(0).Columns("Modo").DefaultValue = Cl_VariablesGlobales.ModoActual
            cmd.ds.Tables(0).Columns("Grupo").DefaultValue = TblGrupo.TxtClave.Text
            DgrDetalle.GridView1.Columns("Id").Visible = False
            DgrDetalle.GridView1.Columns("Empresa").Visible = False
            DgrDetalle.GridView1.Columns("Modo").Visible = False
            DgrDetalle.GridView1.Columns("Sucursal").Tag = "TblSucursales"
            DgrDetalle.GridView1.Columns("CCosto").Tag = "TblCCosto"
            DgrDetalle.GridView1.Columns("SubCCosto").Tag = "TblSubCCosto"
            DgrDetalle.GridView1.Columns("CtaBase").Tag = "TblPlanContable"
            DgrDetalle.GridView1.Columns("CtaDebito").Tag = "TblPlanContable"
			DgrDetalle.GridView1.Columns("CtaCredito").Tag = "TblPlanContable"
			DgrDetalle.GridView1.Columns("Valor").ColumnEdit = LookValor
            DgrDetalle.GridView1.Columns("SucursalDes").Tag = "TblSucursales"
            DgrDetalle.GridView1.Columns("CCostoDes").Tag = "TblCCosto"
            DgrDetalle.GridView1.Columns("SubCCostoDes").Tag = "TblSubCCosto"
            DgrDetalle.Formatogrid(False)
            DgrDetalle.PonerFormatoColumna("Porcentaje", Cl_VariablesGlobales.RepFormatoPorcentaje3)



            DgrDetalle.AltoAnchoGrid(550, 887, 10)

            'DgrDetalle.GridView1.Columns("Cantidad").DisplayFormat.FormatString = Cl_VariablesGlobales.FormatoCantidad

            If Foco = True Then
                DgrDetalle.Focus()
            End If



        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try


    End Sub





    Private Sub DgrDetalle_CambiaFila(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles DgrDetalle.CambiaFila
        Try

            cmd.GrabarGrid()
        Catch ex As Exception

        End Try
    End Sub




    Private Sub Grupo_TeclaEnter(ByVal Sender As Object) Handles TblGrupo.TeclaEnter
        LeerDetalle(True)
        If Len(TblComprobante.TxtClave.Text) = 0 Then
            TblComprobante.TxtClave.Text = "0"
        End If

        TblComprobante.TxtClave.Focus()
    End Sub

    Private Sub BtnGenerar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmdGenerar.Click
        Try


            If Proceso(TblComprobante.TxtClave.Text, CLng(TxtDocumento.Text)) Then
            Else

            End If
        Catch ex As Exception

        End Try

    End Sub
    Private Function Proceso(ByVal PComprobante As String, ByVal PDocumento As Long) As Boolean
        Dim Strsql As String

        Try

            Cl_Funciones.IniciarBarrarProgreso("Generando Proceso ", True, False)
            PorTercero = Cl_FuncionesBD.GetEmpresaCampoByte("IntIndirectosXtercero")

            If Cl_FuncionesBD.GetPeriodoAbierto(Cl_VariablesGlobales.AgnoActual, Cl_VariablesGlobales.PeriodoActual, False, True) = False Then
                Cl_Funciones.PararBarraProgreso()
                Return False
            End If

            If Cl_FuncionesBD.ValidaDocCon(PComprobante, PDocumento) = True Then
                Cl_Funciones.PararBarraProgreso()
                Cl_FuncionesForms.MensajeCritico("Documento ya existe ")
                Exit Function
            End If

            If Cl_FuncionesBD.ValidaFechaPeriodo(Me, DatFecha.EditValue, True) = False Then
                Cl_Funciones.PararBarraProgreso()
                Exit Function
            End If

            Strsql = "INSERT INTO TblConDocumentos ( IntEmpresa, StrComprobante, IntDocumento, IntAno, IntPeriodo, DatFecha, IntTipo )"
            Strsql = Strsql & "  SELECT " & Cl_VariablesGlobales.EmpresaActual & " AS Expr1,"
            Strsql = Strsql & "'" & PComprobante & "' AS Expr2,"
            Strsql = Strsql & PDocumento & " AS Expr3,"
            Strsql = Strsql & Cl_VariablesGlobales.AgnoActual & " AS Expr4,"
            Strsql = Strsql & Cl_VariablesGlobales.PeriodoActual & " AS Expr5,"
            Strsql = Strsql & "'" & DatFecha.DateTime.Date & "' AS Expr6,"
            Strsql = Strsql & "0 AS Expr7"
            Cl_Funciones.EjecutaInstruccion(Strsql, 1)



            Strsql = "SELECT StrCBase as Cbase" & vbCrLf
            Strsql += ",StrSucursal as Sucursal" & vbCrLf
            Strsql += ",StrCCosto as CCosto" & vbCrLf
            Strsql += ",StrSubCCosto as SubCCosto" & vbCrLf
            Strsql += ",StrCDebito as CDebito" & vbCrLf
			Strsql += ",StrCCredito as CCredito" & vbCrLf
			Strsql += ",IntTipo as Valor" & vbCrLf
            Strsql += ",StrSucursalDes as SucursalDes" & vbCrLf
            Strsql += ",StrCCostoDes as CCostoDes" & vbCrLf
            Strsql += ",StrSubCCostoDes as SubCCostoDes" & vbCrLf
            Strsql += ",IntPorcentaje as Porcentaje" & vbCrLf
            Strsql += "From  tblParIndirectos " & vbCrLf
            Strsql += "WHERE IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += "And IntGrupo = " & TblGrupo.TxtClave.Text & vbCrLf
            Strsql += "And IntVisible = 1" & vbCrLf
            Strsql += "And IntModo = " & Cl_VariablesGlobales.ModoActual





            Dim CBase, Cdebito, CCredito As String
            Dim Sucursal As String
            Dim CCosto As String
            Dim SubCCosto As String
            Dim SucursalDes As String
            Dim CCostoDes As String
            Dim SubCCostoDes As String
			Dim VPorcentaje As Double
			Dim Valor As Integer
			Dim Cmd As New Cl_EjecutarSQL(1)
			Dim Lector As New DataTable
			Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

			Dim J As Integer
			J = 0
			For J = 0 To Lector.Rows.Count - 1
				Sucursal = Lector.Rows(J)("Sucursal")
				CCosto = Lector.Rows(J)("CCosto")
				SubCCosto = Lector.Rows(J)("SubCCosto")
				CBase = Lector.Rows(J)("CBase")
				Cdebito = Lector.Rows(J)("CDebito")
				CCredito = Lector.Rows(J)("CCredito")
				SucursalDes = Lector.Rows(J)("SucursalDes")
				CCostoDes = Lector.Rows(J)("CCostoDes")
				SubCCostoDes = Lector.Rows(J)("SubCCostoDes")
				VPorcentaje = Lector.Rows(J)("Porcentaje")
				Valor = Lector.Rows(J)("Valor")
				Call CuentasAplicar(Sucursal, CCosto, SubCCosto, CBase, Cdebito, CCredito, VPorcentaje, PorTercero, SucursalDes, CCostoDes, SubCCostoDes, Valor)
			Next J
            Cl_Funciones.PararBarraProgreso()
            Cl_FuncionesForms.MensajeSatisfactorio("Proceso Concluido")
        Catch ex As Exception
            Cl_Funciones.PararBarraProgreso()
        End Try

    End Function
	Private Sub CuentasAplicar(ByVal PStrSucursal As String, ByVal PStrCCosto As String, ByVal PStrSubCCosto As String, ByVal PStrCuentaBase As String, ByVal PstrCDebito As String, ByVal PstrCCredito As String, ByVal PIntPorcentaje As Single, ByVal PbytTercero As Byte, ByVal PStrSucursalDes As String, ByVal PStrCCostoDes As String, ByVal PStrSubCCostoDes As String, ByVal PValor As Integer)
		Dim Strsql As String
		Dim Pstrcuenta As String
		Dim PstrTercero As String
		Dim PstrTercero2 As String
		Dim StrSucursal As String
		Dim StrCCosto As String
		Dim StrSubCCosto As String
		Dim StrSucursalDes As String
		Dim StrCCostoDes As String
		Dim StrSubCCostoDes As String
		Dim PstrReferencia As String
		Dim PstrActivo As String
		Dim PintValorD As Long
		Dim PintValorC As Long

		Dim PCombo As New HgiComboTabla








		Strsql = "SELECT tblConDocumentos.IntEmpresa as Empresa" & vbCrLf
		Strsql += ",tblConDocumentos.IntAno as Ano" & vbCrLf
		Strsql += ",tblConDocumentos.IntPeriodo as Periodo" & vbCrLf
		If Cl_VariablesGlobales.ModoActual = 1 Then
			Strsql += ",tblConDetalleDocumentos.StrCuentaNIIF as Cuenta" & vbCrLf
		Else
			Strsql += ",tblConDetalleDocumentos.StrCuentaPCGA as Cuenta" & vbCrLf

		End If

		Strsql += ",tblConDetalleDocumentos.StrSucursal as Sucursal" & vbCrLf
		Strsql += ",tblConDetalleDocumentos.StrCCosto as CCosto" & vbCrLf
		Strsql += ",tblConDetalleDocumentos.StrSubCCosto as SubCCosto" & vbCrLf
		Strsql += ",tblConDetalleDocumentos.StrActivo as Activo" & vbCrLf
		Select Case PValor
			Case 0
				Strsql += ", Sum(tblConDetalleDocumentos.IntDebito - tblConDetalleDocumentos.IntCredito) AS  Valor" & vbCrLf
			Case 1
				Strsql += ", Sum(tblConDetalleDocumentos.IntDebito) AS  Valor" & vbCrLf
			Case 2
				Strsql += ", Sum(tblConDetalleDocumentos.IntCredito) AS  Valor" & vbCrLf
            Case 3
                Strsql += ", Sum(tblConDetalleDocumentos.IntSaldoAnt + tblConDetalleDocumentos.IntDebito - tblConDetalleDocumentos.IntCredito) AS  Valor" & vbCrLf
        End Select

		If PbytTercero = 1 Then
			Strsql += ",tblConDetalleDocumentos.Strtercero as Tercero" & vbCrLf
			Strsql += ",tblConDetalleDocumentos.StrTercero2 as Tercero2" & vbCrLf
		End If
		Strsql += "FROM tblConDetalleDocumentos" & vbCrLf
		Strsql += "INNER JOIN tblConDocumentos ON tblConDetalleDocumentos.IntEmpresa = tblConDocumentos.IntEmpresa And tblConDetalleDocumentos.StrComprobante = tblConDocumentos.StrComprobante and tblConDetalleDocumentos.IntDocumento = tblConDocumentos.IntDocumento" & vbCrLf
		Strsql += "Where tblConDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "AND tblConDocumentos.IntAno = " & Cl_VariablesGlobales.AgnoActual & vbCrLf
		Strsql += "AND tblConDocumentos.IntPeriodo = " & Cl_VariablesGlobales.PeriodoActual & vbCrLf
		If Cl_VariablesGlobales.ModoActual = 1 Then
			Strsql += "AND tblConDetalleDocumentos.StrCuentaNIIF = '" & PStrCuentaBase & "'" & vbCrLf
		Else
			Strsql += "AND tblConDetalleDocumentos.StrCuentaPCGA = '" & PStrCuentaBase & "'" & vbCrLf
		End If

		PCombo.TxtClave.Text = PStrSucursal
		Strsql += Cl_FuncionesBD.GetCondCombo(PCombo, "TblConDetalleDocumentos.StrSucursal")
		PCombo.TxtClave.Text = PStrCCosto
		Strsql += Cl_FuncionesBD.GetCondCombo(PCombo, "TblConDetalleDocumentos.StrCCosto")
		PCombo.TxtClave.Text = PStrSubCCosto
		Strsql += Cl_FuncionesBD.GetCondCombo(PCombo, "TblConDetalleDocumentos.StrSubCCosto")


		Strsql += "GROUP BY tblConDocumentos.IntEmpresa, tblConDocumentos.IntAno, tblConDocumentos.IntPeriodo, tblConDetalleDocumentos.Strsucursal,tblConDetalleDocumentos.StrCCosto,tblConDetalleDocumentos.StrsubCCosto, tblConDetalleDocumentos.StrActivo" & vbCrLf
		If Cl_VariablesGlobales.ModoActual = 1 Then
			Strsql += ",TblConDetalleDocumentos.StrCuentaNIIF" & vbCrLf
		Else
			Strsql += ",TblConDetalleDocumentos.StrCuentaPCGA" & vbCrLf

		End If
		If PbytTercero = 1 Then
			Strsql += ",tblConDetalleDocumentos.Strtercero" & vbCrLf
			Strsql += ",tblConDetalleDocumentos.StrTercero2" & vbCrLf
		End If






		Dim Cmd As New Cl_EjecutarSQL(1)
		Dim Lector As New DataTable
		'Cmd = New Cl_EjecutarSQL(1)
		'Lector = New DataTable
		Lector = Cmd.SelectSqlDataSet(Strsql, "TB1").Tables(0)

		Dim J As Integer
		J = 0
		For J = 0 To Lector.Rows.Count - 1
			Pstrcuenta = Lector.Rows(J)("Cuenta")
			'PstrTercero = Lector.Rows(J)("Tercero")
			'PstrReferencia = Lector.Rows(J)("DocRef")
			PstrTercero = 0
			PstrTercero2 = 0
			PstrReferencia = 0
			StrSucursal = Lector.Rows(J)("Sucursal")
			StrCCosto = Lector.Rows(J)("CCosto")
			If StrCCosto = "01" Then
				StrCCosto = StrCCosto

			End If
			StrSubCCosto = Lector.Rows(J)("SubCCosto")
			PstrActivo = Lector.Rows(J)("Activo")
			PintValorD = Math.Abs(Val(Lector.Rows(J)("Valor")))
			PintValorC = Math.Abs(Val(Lector.Rows(J)("Valor")))
			If PbytTercero = 1 Then
				PstrTercero = Lector.Rows(J)("Tercero")
				PstrTercero2 = Lector.Rows(J)("Tercero2")
			End If
			If PStrSucursalDes = "=" Then
				StrSucursalDes = StrSucursal
			Else
				StrSucursalDes = PStrSucursalDes
			End If
			If PStrCCostoDes = "=" Then
				StrCCostoDes = StrCCosto
			Else
				StrCCostoDes = PStrCCostoDes
			End If
			If PStrSubCCostoDes = "=" Then
				StrSubCCostoDes = StrSubCCosto
			Else
				StrSubCCostoDes = PStrSubCCostoDes
			End If
			Call GeneraValores(PstrCDebito, PstrTercero, StrSucursalDes, StrCCostoDes, StrSubCCostoDes, PstrReferencia, PintValorD, 1, PIntPorcentaje, PstrActivo, PstrTercero2)
			Call GeneraValores(PstrCCredito, PstrTercero, StrSucursalDes, StrCCostoDes, StrSubCCostoDes, PstrReferencia, PintValorC, 2, PIntPorcentaje, PstrActivo, PstrTercero2)

		Next J

	End Sub
    Public Sub GeneraValores(ByVal Pstrcuenta As String, ByVal PstrTercero As String, ByVal PstrSucursal As String, ByVal PstrCCosto As String, ByVal PstrSubCCosto As String, ByVal PstrReferencia As String, ByVal PIntValor As Long, ByVal MintTipo As Integer, ByVal PIntPorcentaje As Single, ByVal PstrActivo As String, ByVal PstrTercero2 As String)
        Dim Strsql As String
        Dim PintTipo As Integer
        'Dim PStrTercero2 As String = "0"
        PintTipo = MintTipo
        PIntValor = (PIntValor * PIntPorcentaje)
        If PIntValor = 0 Then
            Exit Sub
        End If

		If String.IsNullOrEmpty(PstrTercero2)
			 PStrTercero2 = "0"
		End If

        Pstrcuenta = Cl_FuncionesTexto.ReemplazaCaracter(Pstrcuenta, " ", "")
        'Strsql = "INSERT INTO TblConDetalleDocumentos ( IntEmpresa, StrComprobante, IntDocumento, StrCuenta, StrReferencia, StrTercero, StrSucursal,StrCCosto,StrsubCCosto, IntBase, StrDetalle, IntSaldoAnt, IntDebito, IntCredito,  StrActivo,DatFecha )"
        'Strsql = Strsql & "SELECT "
        'Strsql = Strsql & Cl_VariablesGlobales.EmpresaActual & " AS Expr1,"
        'Strsql = Strsql & "'" & TblComprobante.TxtClave.Text & "' AS Expr2,"
        'Strsql = Strsql & CLng(TxtDocumento.Text) & " AS Expr3,"
        'Strsql = Strsql & "'" & Pstrcuenta & "'AS Expr4,"
        'Strsql = Strsql & "'" & PstrReferencia & "' AS Expr5,"
        'Strsql = Strsql & "'" & PstrTercero & "' AS Expr6,"
        'Strsql = Strsql & "'" & PstrSucursal & "' AS Expr7,"
        'Strsql = Strsql & "'" & PstrCCosto & "' AS Expr71,"
        'Strsql = Strsql & "'" & PstrSubCCosto & "' AS Expr72,"
        'Strsql = Strsql & 0 & " AS Expr8,"
        'Strsql = Strsql & "'" & TxtDetalle.Text & "' AS Expr9,"
        'Strsql = Strsql & 0 & " AS Expr10,"
        'If PintTipo = 1 Then
        '    Strsql = Strsql & PIntValor & " AS Expr11,"
        '    Strsql = Strsql & 0 & " AS Expr12,"
        '    PintTipo = 2
        'Else
        '    Strsql = Strsql & 0 & " AS Expr11,"
        '    Strsql = Strsql & PIntValor & " AS Expr12,"
        '    PintTipo = 1
        'End If
        'Strsql = Strsql & "'" & PstrActivo & "' AS Expr15,"
        'Strsql = Strsql & "'" & DatFecha.DateTime.Date & "' AS Expr16"
        'Cl_Funciones.EjecutaInstruccion(StrSql, 1)
        Strsql = "SELECT " & Cl_VariablesGlobales.EmpresaActual
        Strsql += ",'" & TblComprobante.TxtClave.Text & "'"
        Strsql += "," & Val(TxtDocumento.Text)
        If Cl_VariablesGlobales.ModoActual = 1 Then
            Strsql += ",'0'"
            Strsql += ",'" & Pstrcuenta & "'"
        Else
            Strsql += ",'" & Pstrcuenta & "'"
            Strsql += ",'0'"

        End If
        Strsql += ",'" & PstrReferencia & "'"
        Strsql += ",'" & PstrTercero & "'"
        Strsql += ",'" & PStrTercero2 & "'"
        Strsql += ",'" & PstrSucursal & "'"
        Strsql += ",'" & PstrCCosto & "'"
        Strsql += ",'" & PstrSubCCosto & "'"
        Strsql += ",'" & PstrActivo & "'"
        Strsql += ",'" & TxtDetalle.Text & "'"
        Strsql += ",0"
        If PintTipo = 1 Then
            Strsql += "," & PIntValor
            Strsql += ",0"
            PintTipo = 2
        Else
            Strsql += ",0"
            Strsql += "," & PIntValor
            PintTipo = 1
        End If
        If Cl_FuncionesBD.GetPlanContableAmbosCampoByte(Pstrcuenta, "0", "IntBase") = 1 Then
            Strsql += "," & Cl_FuncionesBD.BaseCuenta(Pstrcuenta, PIntValor)
        Else
            Strsql += ",0"
        End If
        Strsql += ",0"
        Strsql += ",'" & Me.DatFecha.EditValue & "'"
        Cl_FuncionesBD.TblConDetalleDocumentosInsertar(Strsql, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1)


    End Sub


    Private Sub TblComprobante_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TblComprobante.Load

    End Sub

    Private Sub TblComprobante_TeclaEnter(ByVal Sender As Object) Handles TblComprobante.TeclaEnter
        TxtDocumento.Text = Cl_FuncionesBD.GetDocumentoConConsecutivo(TblComprobante.TxtClave.Text) + 1
    End Sub


End Class