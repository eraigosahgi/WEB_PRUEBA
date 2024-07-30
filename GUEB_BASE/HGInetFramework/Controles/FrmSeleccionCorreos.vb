Public Class FrmSeleccionCorreos
    Public StrSql As String
    Public Ptipo As Integer
    Dim StrSqlAnos As String
    ''' <summary>
    ''' seleciona los destinatarios
    ''' </summary>
    ''' <param name="PSql"></param>
    ''' <param name="PtipoE">0 si es correo, 1 si es SMS</param>
    ''' <remarks></remarks>
    Public Sub New(ByRef PSql As String, ByVal PtipoE As Integer)
        InitializeComponent()
        Ptipo = PtipoE


    End Sub

    Private Sub BtnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnCancelar.Click

		StrSql = ""
        Me.Close()
    End Sub

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
        'Validar el documento
        Dim Valida As Boolean = False
        'Dim 

        Try
            If CboMesI.EditValue > CboMesF.EditValue Then
                Cl_FuncionesForms.MensajeCriticoOk("El mes inicial no puede ser mayor que el mes final")
                Exit Sub
            End If
            If Ptipo = 0 Then
                StrSql = "Select Mail" & vbCrLf
            Else
                StrSql = "Select Celular" & vbCrLf
            End If

			StrSql += ",(Nombre) as Nombre" & vbCrLf
			StrSql += ",(Tercero) as Tercero" & vbCrLf
            StrSql += ",(Apellido) as Apellido" & vbCrLf
            StrSql += ",(Empresa) as Empresa" & vbCrLf
            StrSql += "From (" & SqlMail() & ") datos" & vbCrLf
            'StrSql += "Group by Mail" & vbCrLf
            If Ptipo = 0 Then
                Cl_FuncionesBD.ActualizaConsulta("QryMail", StrSql)
            Else
                Cl_FuncionesBD.ActualizaConsulta("QryCelular", StrSql)
            End If

            Valida = True
            If Valida = False Then
                Cl_FuncionesForms.MensajeAdvertencia("Documento No Valido")
                'TblCaja.Focus()
            Else
                Me.DialogResult = System.Windows.Forms.DialogResult.OK
                Me.Close()
            End If
        Catch ex As Exception
            Cl_Funciones.DesplegarError(ex)
        End Try
    End Sub

    Private Function SqlMail() As String
        Dim Strsql As String = ""
        Dim StrCondicionTercero As String
        Dim StrCondicionCargo As String
        Dim StrCondicionReferencia As String
        Dim StrCondicionContratos As String


        StrCondicionContratos = "And StrIdTercero in (Select StrIdTercero" & vbCrLf
        
        StrCondicionContratos += "FROM TblReferenciasTercero " & vbCrLf
        StrCondicionContratos += "INNER JOIN TblTerceros ON TblReferenciasTercero.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
        StrCondicionContratos += "INNER JOIN TblReferencias ON TblReferenciasTercero.StrReferencia = TblReferencias.StrIdReferencia" & vbCrLf

        'StrCondicionContratos += "Where TblReferenciasTercero.StrReferencia <>'0'" & vbCrLf
        'StrCondicionContratos += "And '2014-08-13'  BETWEEN cast(left(TblReferenciasTercero.DatFechaI,11) as datetime) AND cast(left(TblReferenciasTercero.DatFechaF,11) as datetime)" & vbCrLf
        StrCondicionContratos += " Where TblReferenciasTercero.StrReferencia <>'0'" & vbCrLf
        StrCondicionContratos += Cl_FuncionesBD.GetCondCombo(TblReferencia, "TblReferenciasTercero.StrReferencia") & vbCrLf

        Select Case CboColumna1.Text
            Case "Vigentes"
                Select Case Intervalo.OptIntervalo.EditValue
                    Case "Periodo"
                        StrCondicionContratos += "And (cast(left(TblReferenciasTercero.datFechaI,11) as datetime) <= '" & Cl_VariablesGlobales.FechaInicial & "'" & " or cast(left(TblReferenciasTercero.datFechaI,11)  as datetime) BETWEEN  '" & Cl_VariablesGlobales.FechaInicial & "'" & " AND '" & Cl_VariablesGlobales.FechaFinal & "')" & vbCrLf
                        StrCondicionContratos += "And (cast(left(TblReferenciasTercero.datFechaF,11) as datetime) >= '" & Cl_VariablesGlobales.FechaFinal & "'" & " or cast(left(TblReferenciasTercero.datFechaF,11)  as datetime) BETWEEN  '" & Cl_VariablesGlobales.FechaInicial & "'" & " AND '" & Cl_VariablesGlobales.FechaFinal & "')" & vbCrLf
                    Case Else
                        StrCondicionContratos += "And cast(left(TblReferenciasTercero.datFechaI,11) as datetime) <= '" & Intervalo.FechaI.Text & "'" & vbCrLf
                        StrCondicionContratos += "And cast(left(TblReferenciasTercero.datFechaF,11) as datetime) >= '" & Intervalo.FechaF.Text & "'" & vbCrLf
                End Select
            Case "Inician"
                Select Case Intervalo.OptIntervalo.EditValue
                    Case "Periodo"
                        StrCondicionContratos += "And cast(left(TblReferenciasTercero.datFechaI,11) as datetime) >= '" & Cl_VariablesGlobales.FechaInicial & "'" & vbCrLf
                        StrCondicionContratos += "And cast(left(TblReferenciasTercero.datFechaI,11) as datetime) <= '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
                    Case Else
                        StrCondicionContratos += "And cast(left(TblReferenciasTercero.datFechaI,11) as datetime) >= '" & Intervalo.FechaI.Text & "'" & vbCrLf
                        StrCondicionContratos += "And cast(left(TblReferenciasTercero.datFechaI,11) as datetime) <= '" & Intervalo.FechaF.Text & "'" & vbCrLf

                End Select
            Case "Vencen"
                Select Case Intervalo.OptIntervalo.EditValue
                    Case "Periodo"
                        StrCondicionContratos += "And cast(left(TblReferenciasTercero.datFechaF,11) as datetime) >= '" & Cl_VariablesGlobales.FechaInicial & "'" & vbCrLf
                        StrCondicionContratos += "And cast(left(TblReferenciasTercero.datFechaF,11) as datetime) <= '" & Cl_VariablesGlobales.FechaFinal & "'" & vbCrLf
                    Case Else
                        StrCondicionContratos += "And cast(left(TblReferenciasTercero.datFechaF,11) as datetime) >= '" & Intervalo.FechaI.Text & "'" & vbCrLf
                        StrCondicionContratos += "And cast(left(TblReferenciasTercero.datFechaF,11) as datetime) <= '" & Intervalo.FechaF.Text & "'" & vbCrLf

                End Select

        End Select
        StrCondicionContratos += "GROUP BY " & vbCrLf
		StrCondicionContratos += "TblTerceros.StrIdTercero)" & vbCrLf

        StrCondicionTercero = "And StrIdTercero in (Select StrIdTercero" & vbCrLf
        StrCondicionTercero += "From TblTerceros" & vbCrLf
        StrCondicionTercero += "inner JOIN TblCiudades on  TblTerceros.strCiudad = tblCiudades.StrIdCiudad" & vbCrLf
        'StrCondicionTercero += "Where StrMail <> ''" & vbCrLf
        StrCondicionTercero += "Where StrIdTercero = strIdTercero" & vbCrLf
        StrCondicionTercero += Cl_FuncionesBD.GetCondCombo(TblTerceros, "StrIdTercero")
        StrCondicionTercero += Cl_FuncionesBD.GetCondCombo(TblTipoTercero, "IntTipoTercero") & vbCrLf
        StrCondicionTercero += Cl_FuncionesBD.GetCondCombo(TblVendedor, "StrVendedor") & vbCrLf
        StrCondicionTercero += Cl_FuncionesBD.GetCondCombo(TblCiudad, "StrCiudad") & vbCrLf
        StrCondicionTercero += Cl_FuncionesBD.GetCondCombo(TblZona, "TblCiudades.StrZona") & vbCrLf
        StrCondicionTercero += Cl_FuncionesBD.GetCondCombo(TblTerParametro1, "StrParametro1") & vbCrLf
        StrCondicionTercero += Cl_FuncionesBD.GetCondCombo(TblTerParametro2, "StrParametro2") & vbCrLf
        StrCondicionTercero += Cl_FuncionesBD.GetCondCombo(TblTerParametro3, "StrParametro3") & vbCrLf
        StrCondicionTercero += Cl_FuncionesBD.GetCondCombo(TblTerParametro4, "StrParametro4") & vbCrLf
        StrCondicionTercero += Cl_FuncionesBD.GetCondCombo(TblTerParametro5, "StrParametro5") & vbCrLf
        If RgrEstado.EditValue < 2 Then
            StrCondicionTercero += "And IntTEstado = " & RgrEstado.EditValue & vbCrLf
		End If

		If ChkCumpleanos.Checked Then
			StrCondicionTercero += "And  MONTH(DatFechaNac) >= '" & CboMesI.EditValue & "'" & vbCrLf
			StrCondicionTercero += "And  DAY(DatFechaNac) >= '" & CboDiaI.EditValue & "'" & vbCrLf
			StrCondicionTercero += "And  MONTH(DatFechaNac) <= '" & CboMesF.EditValue & "'" & vbCrLf
			StrCondicionTercero += "And  DAY(DatFechaNac) <= '" & CboDiaF.EditValue & "'" & vbCrLf
		End If
        StrCondicionTercero += ")"


        StrCondicionCargo = "And strTercero + '-' + StrIdContacto in (Select strTercero + '-' + StrContacto" & vbCrLf
        StrCondicionCargo += "From TblContactosCargo" & vbCrLf
        'StrCondicionCargo += "Where StrMail <> ''" & vbCrLf
        StrCondicionCargo += "Where StrContacto = StrContacto" & vbCrLf
        StrCondicionCargo += Cl_FuncionesBD.GetCondCombo(TblCargos1, "TblContactosCargo.StrCargo")
        StrCondicionCargo += ")"

        StrCondicionReferencia = "And strTercero + '-' + StrIdContacto in (Select strTercero + '-' + StrContacto" & vbCrLf
        StrCondicionReferencia += "From TblContactosReferencia" & vbCrLf
        'StrCondicionCargo += "Where StrMail <> ''" & vbCrLf
        StrCondicionReferencia += "Where StrContacto = StrContacto" & vbCrLf
        StrCondicionReferencia += Cl_FuncionesBD.GetCondCombo(TblReferenciaContactos, "TblContactosReferencia.StrReferencia")
        StrCondicionReferencia += ")"


        If Ptipo = 0 Then
            Strsql = "Select top 0 TblContactos.StrMail as Mail" & vbCrLf
        Else
            Strsql = "Select top 0  TblContactos.StrCelular as Celular" & vbCrLf
        End If

            Strsql += ",TblContactos.StrTercero  as Tercero" & vbCrLf
            Strsql += ",TblContactos.StrNombres  as Nombre" & vbCrLf
            Strsql += ",TblContactos.StrApellidos as Apellido" & vbCrLf
            Strsql += ",TblTerceros.StrNombre as Empresa" & vbCrLf
            Strsql += "From TblContactos" & vbCrLf
            Strsql += "Inner Join TblTerceros On TblContactos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf


        'Strsql += Cl_FuncionesBD.GetCondCombo(TblTerceros, "TblContactos.StrTercero")
        'Strsql += Cl_FuncionesBD.GetCondCombo(TblCargos, "TblContactos.StrCargo")

        If ChkEnviarContactos.Checked Then
            Strsql += "Union all " & vbCrLf
            If Ptipo = 0 Then
                Strsql += "Select TblContactos.StrMail as Mail" & vbCrLf
            Else
                Strsql = "Select  TblContactos.StrCelular as Celular" & vbCrLf
            End If
            Strsql += ",TblContactos.StrTercero  as Tercero" & vbCrLf
            Strsql += ",TblContactos.StrNombres  as Nombre" & vbCrLf
            Strsql += ",TblContactos.StrApellidos as Apellido" & vbCrLf
            Strsql += ",TblTerceros.StrNombre as Empresa" & vbCrLf
            Strsql += "From TblContactos" & vbCrLf
            Strsql += "Inner Join TblTerceros On TblContactos.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
            Strsql += StrCondicionTercero
            If TblProfesion.TxtClave.Text <> "*" Then
                Strsql += Cl_FuncionesBD.GetCondCombo(TblProfesion, "TblContactos.StrProfesion")
            End If


            If TblCargos1.TxtClave.Text <> "*" Then
                Strsql += StrCondicionCargo

            End If

            If ChkFiltroContratos.Checked Then

                Strsql += StrCondicionContratos
            End If

            If TblReferenciaContactos.TxtClave.Text <> "*" Then
                Strsql += StrCondicionReferencia
            End If

        End If

        If ChkEnviarTerceros.Checked Then
            Strsql += "Union all " & vbCrLf
            If Ptipo = 0 Then
                Strsql += "Select StrMail" & vbCrLf
            Else
                Strsql += "Select StrCelular as Celular" & vbCrLf
            End If

            Strsql += ",StrIdTercero  as Tercero" & vbCrLf
            Strsql += ",ltrim(rtrim(StrNombre1 + ' ' + StrNombre2)) as Nombre" & vbCrLf
            Strsql += ",ltrim(rtrim(StrApellido1 + ' ' + StrApellido2)) as Apellido" & vbCrLf
            Strsql += ",StrNombre as Empresa" & vbCrLf
            Strsql += "From TblTerceros" & vbCrLf
            Strsql += "Where StrIdTercero = StrIdTercero" & vbCrLf
            Strsql += StrCondicionTercero

            If ChkFiltroContratos.Checked Then

                Strsql += StrCondicionContratos
            End If
        End If

        If ChkEnviarDependencia.Checked Then
            Strsql += "Union all " & vbCrLf
            If Ptipo = 0 Then
                Strsql += "Select TblVinculados.StrMail" & vbCrLf
            Else
                Strsql += "Select TblVinculados.StrTelefono as Celular" & vbCrLf
            End If

            Strsql += ",StrIdTercero  as Tercero" & vbCrLf
            Strsql += ",ltrim(rtrim(StrNombre1 + ' ' + StrNombre2)) as Nombre" & vbCrLf
            Strsql += ",ltrim(rtrim(StrApellido1 + ' ' + StrApellido2)) as Apellido" & vbCrLf
            Strsql += ",TblTerceros.StrNombre as Empresa" & vbCrLf
            Strsql += "From TblVinculados" & vbCrLf
            Strsql += "Inner Join TblTerceros On TblVinculados.StrTercero = TblTerceros.StrIdTercero" & vbCrLf
            Strsql += StrCondicionTercero

        End If



        If ChkFiltrosOportunidades.Checked Then
            Strsql += "Union all " & vbCrLf
            If Ptipo = 0 Then
                Strsql += "Select Email as StrMail" & vbCrLf
            Else
                Strsql += "Select Strcelular as Celular" & vbCrLf
            End If

            Strsql += ",StrTercero  as Tercero" & vbCrLf
            Strsql += ",Contacto as Nombre" & vbCrLf
            Strsql += ",Contacto as Apellido" & vbCrLf
            Strsql += ",Nombre as Empresa" & vbCrLf
            Strsql += "From TblOportunidades" & vbCrLf
            Strsql += "Where IdOportunidad = IdOportunidad" & vbCrLf
            Strsql += "And IdOportunidad in (Select IdOportunidad" & vbCrLf
            Strsql += "From TblOportunidades" & vbCrLf
            Strsql += "Where EMail <> ''" & vbCrLf
            Strsql += Cl_FuncionesBD.GetCondCombo(TblResultadoOp, "Resultado") & vbCrLf
            Strsql += Cl_FuncionesBD.GetCondCombo(TblVendedorOp, "Vendedor") & vbCrLf
            Strsql += ")"
        End If

        If ChkFiltroCertificado.Checked Then
            Strsql += "Union all " & vbCrLf
            If Ptipo = 0 Then
                Strsql += "Select StrMail" & vbCrLf
            Else
                Strsql += "Select strcelular as Celular" & vbCrLf
            End If

            Strsql += ",StrIdTercero  as Tercero" & vbCrLf
            Strsql += ",ltrim(rtrim(StrNombre1 + ' ' + StrNombre2)) as Nombre" & vbCrLf
            Strsql += ",ltrim(rtrim(StrApellido1 + ' ' + StrApellido2)) as Apellido" & vbCrLf
            Strsql += ",StrNombre as Empresa" & vbCrLf
            Strsql += "From TblTerceros" & vbCrLf
            Strsql += "inner join TblCertificadosRet on TblTerceros.StrIdTercero = TblCertificadosRet.StrTercero" & vbCrLf
            Strsql += "Where StrIdTercero = StrIdTercero" & vbCrLf
            Strsql += "and TblCertificadosRet.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
            Strsql += " and TblCertificadosRet.IntAno = " & CboAno.Text & vbCrLf
            Strsql += " and TblCertificadosRet.InTvalorCer = 0 " & vbCrLf
            Strsql += Cl_FuncionesBD.GetCondCombo(TblTercerosRetencion, "StrIdTercero") & vbCrLf

        End If
        Return Strsql
    End Function


    'Private Sub ChkFiltrosTercero_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChkFiltrosTercero.CheckedChanged, ChkFiltrosOportunidades.CheckedChanged, ChkFiltrosContacto.CheckedChanged, ChkFiltrosTercero1.CheckedChanged, ChkFiltrosContactos1.CheckedChanged
    '    GrFiltrosTercero.Enabled = ChkFiltrosTercero.Checked
    '    GrFiltrosOportunidades.Enabled = ChkFiltrosOportunidades.Checked
    '    GrFiltrosContactos.Enabled = ChkFiltrosContacto.Checked
    'End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    
    Private Sub FrmSeleccionCorreos_Load(sender As Object, e As EventArgs) Handles Me.Load
        TblTerParametro1.LblNombre.Text = Cl_VariablesGlobales.TerParametro1
        TblTerParametro2.LblNombre.Text = Cl_VariablesGlobales.TerParametro2
        TblTerParametro3.LblNombre.Text = Cl_VariablesGlobales.TerParametro3
        TblTerParametro4.LblNombre.Text = Cl_VariablesGlobales.TerParametro4
        TblTerParametro5.LblNombre.Text = Cl_VariablesGlobales.TerParametro5
        LlenarCombo()
        
        StrSqlAnos = "Select Intano From TblCalendarioAdm" & vbCrLf
        StrSqlAnos += "Group by IntAno" & vbCrLf
        StrSqlAnos += "Order by IntAno desc" & vbCrLf
        Cl_Funciones.CargarCombo(CboAno, StrSqlAnos)

    End Sub

    Private Sub ChkFiltroContratos_CheckedChanged(sender As Object, e As EventArgs) Handles ChkFiltroContratos.CheckedChanged

	End Sub
	''' <summary>
	''' llena los combox de mes y día
	''' </summary>
	''' <remarks></remarks>
	Private Sub LlenarCombo()
		With CboMesI
			.Properties.DisplayMember = "Descripcion"
			.Properties.ValueMember = "Codigo"
			.EditValue = "1"
			.Properties.DataSource = Cl_Funciones.GetDatosFijos("MesesDelAño")
			.Inicializa1()
		End With
		With CboMesF
			.Properties.DisplayMember = "Descripcion"
			.Properties.ValueMember = "Codigo"
			.EditValue = "1"
			.Properties.DataSource = Cl_Funciones.GetDatosFijos("MesesDelAño")
			.Inicializa1()
		End With

		With CboDiaI
			.Properties.DisplayMember = "Descripcion"
			.Properties.ValueMember = "Codigo"
			.EditValue = "1"
			.Properties.DataSource = Cl_Funciones.GetDatosFijos("DiasDelMes")
			.Inicializa1()
		End With

		With CboDiaF
			.Properties.DisplayMember = "Descripcion"
			.Properties.ValueMember = "Codigo"
			.EditValue = "1"
			.Properties.DataSource = Cl_Funciones.GetDatosFijos("DiasDelMes")
			.Inicializa1()
		End With
	End Sub
End Class