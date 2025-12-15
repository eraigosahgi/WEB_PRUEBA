Option Explicit On
'Option Strict On
Imports DevExpress.XtraPrinting
Imports System.IO
Imports DevExpress.XtraReports.UI
Imports Microsoft.VisualBasic
Imports DevExpress.XtraEditors
Imports DevExpress.XtraPrinting.Drawing
Imports HgiLibrerias
Imports System
Imports System.Windows.Forms
Imports System.Drawing.Printing
Imports DevExpress.XtraPrinting.Native
Imports LibreriaGlobalHGInet
Imports System.Management
Imports System.Net.Mail
Imports System.Net.Mime
Imports Newtonsoft.Json
Imports LibreriaGlobalHGInet.RegistroLog
Imports System.Threading

''' <summary>
''' Clase utilizada para informes
''' </summary>
''' <remarks></remarks>
Public Class Cl_Informes
	Dim Forma As Form
	Dim FuncionesForms As Cl_FuncionesForms
	Dim EnviarAnexo As Boolean
	Public Shared RutaExp As String = String.Empty
	Public Structure CamposInf
		Dim Nombre As String
		Dim Campo As String
		Dim Izq As Integer
		Dim Arr As Integer
		Dim Alto As Integer
		Dim Ancho As Integer
		Dim Objeto As Byte
		Dim TipoDato As Byte
		Dim Alin As Byte
		Dim Total As Byte
		Dim Fuente As String
		Dim Tamano As Single
		Dim Negrilla As Boolean
		Dim Borde As Integer
		Dim ColorFondo As System.Drawing.Color
		Dim ColorTexto As System.Drawing.Color
		Dim ColorBorde As System.Drawing.Color
		Dim Rotacion As Byte
		Dim Formato As String
		Dim Crece As Boolean
		Dim AjusteLinea As Boolean
		Dim Script As String
	End Structure
	Public ACampos() As CamposInf
	Public Inf As New DevExpress.XtraReports.UI.XtraReport

	'Public InfPag As InformePag
	Public cdm As Cl_EjecutarSQL
	Public lector As BindingSource
	Public frminf As FrmInforme
	Public StrScript As String

	''' <summary>
	''' Crea un informe predeterminado
	''' </summary>
	''' <param name="StrSql">Sentencia sql</param>
	''' <param name="NombreInf1">Nombre de informe</param>
	''' <relation>Informes</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Public Sub CrearInforme(ByVal StrSql As String, ByVal NombreInf1 As String)

		Inf = New DevExpress.XtraReports.UI.XtraReport
		cdm = New Cl_EjecutarSQL
		lector = New BindingSource
		Dim VMizq As Integer
		Dim VMDer As Integer
		Dim VMSup As Integer
		Dim VMInf As Integer
		VMizq = Cl_FuncionesBD.GetEmpresaCampoInteger("IntMargenIzq")
		VMDer = Cl_FuncionesBD.GetEmpresaCampoInteger("IntMargenDer")
		VMSup = Cl_FuncionesBD.GetEmpresaCampoInteger("IntMargenSup")
		VMInf = Cl_FuncionesBD.GetEmpresaCampoInteger("IntMargenInf")

		Inf.ExportOptions.Xls.TextExportMode = TextExportMode.Text
		Inf.ExportOptions.Xls.SheetName = "HgiNet"

		Inf.ExportOptions.Xlsx.TextExportMode = TextExportMode.Text
		Inf.ExportOptions.Xlsx.SheetName = "HgiNet"
		Inf.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic

		Inf.Margins = New System.Drawing.Printing.Margins(VMizq, VMDer, VMSup, VMInf)
		Inf.Name = NombreInf1
		Inf.Name = "INFORME"

		Inf.PageHeight = 1100
		Inf.PageWidth = 850

		lector.DataSource = cdm.SelectSql(StrSql)
		Inf.DataSource = lector
		Inf.Landscape = False

	End Sub

	''' <summary>
	''' ???
	''' </summary>
	''' <param name="PdataTable">DataTable</param>
	''' <param name="NombreInf1">Nombre de informe</param>
	''' <relation>Informes</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Public Sub CrearInformeNav(ByVal PdataTable As DataTable, ByVal NombreInf1 As String)



		Inf = New DevExpress.XtraReports.UI.XtraReport
		cdm = New Cl_EjecutarSQL
		lector = New BindingSource
		Dim VMizq As Integer
		Dim VMDer As Integer
		Dim VMSup As Integer
		Dim VMInf As Integer
		VMizq = Cl_FuncionesBD.GetEmpresaCampoInteger("IntMargenIzq")
		VMDer = Cl_FuncionesBD.GetEmpresaCampoInteger("IntMargenDer")
		VMSup = Cl_FuncionesBD.GetEmpresaCampoInteger("IntMargenSup")
		VMInf = Cl_FuncionesBD.GetEmpresaCampoInteger("IntMargenInf")

		Inf.ExportOptions.Xls.TextExportMode = TextExportMode.Text
		Inf.ExportOptions.Xlsx.TextExportMode = TextExportMode.Text


		Inf.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic
		'Inf.ScriptsSource = "Imports Microsoft.VisualBasic" & vbCrLf





		Inf.Margins = New System.Drawing.Printing.Margins(VMizq, VMDer, VMSup, VMInf)
		Inf.Name = NombreInf1
		Inf.Name = "INFORME"
		Inf.PageHeight = 1100
		Inf.PageWidth = 850

		lector.DataSource = PdataTable

		Inf.DataSource = lector
		Inf.Landscape = False

	End Sub

	''' <summary>
	''' Pone la vista de un informe en forma horizontal
	''' </summary>
	''' <param name="Aplica">True</param>
	''' <relation>Utilidades</relation>
	''' <remarks></remarks>
	Public Sub Horizontal(ByVal Aplica As Boolean)

		Inf.Landscape = Aplica


	End Sub

	''' <summary>
	''' Crea el encabezado de un informe
	''' </summary>
	''' <param name="PstrEncabezado">Nombre</param>
	''' <param name="PintAlto">Alto</param>
	''' <param name="PstrInforme">Informe</param>
	''' <param name="PstrCaracteristicas">Características</param>
	''' <param name="ApCampos">Campos</param>
	''' <param name="PBolDefault">True o False</param>
	''' <param name="PBolPaginacion">True o False</param>
	''' <param name="PFuente">Fuente</param>
	''' <param name="PTamano">Tamaño</param>
	''' <param name="PBolLogo">True o False</param>
	''' <relation>Informes</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Public Sub CrearEnc(ByVal PstrEncabezado As String, ByVal PintAlto As Integer, ByVal PstrInforme As String, ByVal PstrCaracteristicas As String, ByVal ApCampos() As CamposInf, ByVal PBolDefault As Boolean, ByVal PBolPaginacion As Boolean, ByVal PFuente As String, ByVal PTamano As Single, Optional ByVal PBolLogo As Boolean = True)
		Dim Encabezado As New DevExpress.XtraReports.UI.PageHeaderBand
		Dim PoneLogo As Boolean
		Dim Nit As String
		Dim fechaInfo As String


		Dim Izq As Integer
		Dim j As Integer
		Encabezado.Height = PintAlto
		Encabezado.Name = PstrEncabezado
		PoneLogo = Cl_FuncionesBD.GetEmpresaCampoBoolean("LogoEnInformes")
		If PBolLogo = False Then
			PoneLogo = False

		End If
		Izq = 0
		If PBolDefault Then
			If PoneLogo Then
				CrearCampoEnc(Encabezado, 0, "Logo", "Logo", 1, 1, 150, 78, 4, 0, 0, 0, PFuente, PTamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, False, "")
				Izq = 152
			End If
			Try
				Nit = Format(CInt(Cl_FuncionesBD.GetEmpresaCampoString("StrNit")), "#,###")
			Catch ex As Exception
				Nit = "Invalido"
			End Try

			If PstrInforme = "COMPROBANTE INFORME DIARIO-T" Then

				fechaInfo = "Hola esta es la fecha"

			End If

			Nit += "-" & Cl_FuncionesBD.GetEmpresaCampoString("StrDv")
			CrearCampoEnc(Encabezado, 0, Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa"), "Empresa", Izq, 0, 400, 20, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, False, "")
			CrearCampoEnc(Encabezado, 0, "Nit  " & Nit, "Nit", Izq, 20, 400, 20, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, False, "")
			CrearCampoEnc(Encabezado, 0, PstrInforme, "Informe", Izq, 40, 400, 20, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, False, "")
			CrearCampoEnc(Encabezado, 0, PstrCaracteristicas, "Caracteristicas", Izq, 60, 600, 20, 0, 0, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, False, "")
			'se valida si el informe es el comprobante de tirilla para agregar la fecha  y hora 
			If PstrInforme = "COMPROBANTE INFORME DIARIO-T" Then
				CrearCampoEnc(Encabezado, 0, "Fecha", "FechaPag", Izq, 80, 80, 20, 3, 2, 0, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, False, "")
				CrearCampoEnc(Encabezado, 0, "Hora", "HoraPag", Izq, 100, 80, 20, 3, 3, 0, 0, PFuente, PTamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, False, "")
			End If


			Izq = 700
			If Inf.Landscape Then
				If Inf.PaperKind = Drawing.Printing.PaperKind.Legal Then
					Izq = 1240
				Else
					Izq = 950
				End If

			End If
			If PBolPaginacion Then
				CrearCampoEnc(Encabezado, 0, "Fecha", "FechaPag", Izq, 0, 100, 20, 3, 2, 1, 0, PFuente, PTamano, True, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, False, "")
				CrearCampoEnc(Encabezado, 0, "Hora", "HoraPag", Izq, 20, 100, 20, 3, 3, 1, 0, PFuente, PTamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, False, "")
				CrearCampoEnc(Encabezado, 0, "Pagina", "PaginaPag", Izq, 40, 100, 20, 3, 4, 1, 0, PFuente, PTamano, False, 0, Cl_VariablesGlobales.ColorIFondo, Cl_VariablesGlobales.ColorITexto, Cl_VariablesGlobales.ColorIBorde, 0, "", False, False, "")
			End If
		End If

		Inf.Bands.Add(Encabezado)
		For j = 0 To ACampos.Length - 1
			CrearCampoEnc(Encabezado, 0, ACampos(j).Campo, ACampos(j).Nombre, ACampos(j).Izq, ACampos(j).Arr, ACampos(j).Ancho, ACampos(j).Alto, ACampos(j).Objeto, ACampos(j).TipoDato, ACampos(j).Alin, ACampos(j).Total, ACampos(j).Fuente, ACampos(j).Tamano, ACampos(j).Negrilla, ACampos(j).Borde, ACampos(j).ColorFondo, ACampos(j).ColorTexto, ACampos(j).ColorBorde, ACampos(j).Rotacion, ACampos(j).Formato, ACampos(j).Crece, ACampos(j).AjusteLinea, ACampos(j).Script)
		Next j
	End Sub

	''' <summary>
	''' Crea un grupo
	''' </summary>
	''' <param name="PstrGrupo">Grupo</param>
	''' <param name="PstrCampo1">Campo1</param>
	''' <param name="PstrCampo2">Campo2</param>
	''' <param name="PNivel">Nivel</param>
	''' <param name="PintAlto">Alto</param>
	''' <param name="PbolNegrilla">True o False</param>
	''' <param name="PbolSaltaPagina">True o False</param>
	''' <param name="PbolRepiteEnPagina">True o False</param>
	''' <param name="ApCampos">Campos</param>
	''' <relation>Informes</relation>
	''' <remarks></remarks>
	Public Sub CrearGrupoAnt(ByVal PstrGrupo As String, ByVal PstrCampo1 As String, ByVal PstrCampo2 As String, ByVal PNivel As Byte, ByVal PintAlto As Integer, ByVal PbolNegrilla As Boolean, ByVal PbolSaltaPagina As Boolean, ByVal PbolRepiteEnPagina As Boolean, ByVal ApCampos() As CamposInf)
		Dim Grupo As New DevExpress.XtraReports.UI.GroupHeaderBand
		Dim Campogrupo1 As New DevExpress.XtraReports.UI.GroupField
		Dim Campogrupo2 As New DevExpress.XtraReports.UI.GroupField



		Dim j As Integer

		Grupo.Height = PintAlto
		Grupo.Name = PstrGrupo
		Campogrupo1.FieldName = PstrCampo1
		Campogrupo2.FieldName = PstrCampo2



		Grupo.GroupFields.Add(Campogrupo1)
		Grupo.GroupFields.Add(Campogrupo2)



		Grupo.Level = PNivel

		Grupo.GroupUnion = DevExpress.XtraReports.UI.GroupUnion.WithFirstDetail
		Grupo.RepeatEveryPage = PbolRepiteEnPagina





		If PbolSaltaPagina = True Then
			Grupo.PageBreak = DevExpress.XtraReports.UI.PageBreak.BeforeBand
		End If
		Inf.Bands.Add(Grupo)
		For j = 0 To ACampos.Length - 1
			CrearCampoGrupo(Grupo, PNivel, ACampos(j).Nombre, ACampos(j).Campo, ACampos(j).Izq, ACampos(j).Arr, ACampos(j).Ancho, ACampos(j).Alto, ACampos(j).Objeto, ACampos(j).TipoDato, ACampos(j).Alin, ACampos(j).Total, ACampos(j).Fuente, ACampos(j).Tamano, ACampos(j).Negrilla, ACampos(j).Borde, ACampos(j).ColorFondo, ACampos(j).ColorBorde, ACampos(j).ColorTexto, ACampos(j).Rotacion, ACampos(j).Formato, ACampos(j).Crece, ACampos(j).AjusteLinea, ACampos(j).Script)
		Next j


	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PstrGrupo"></param>
	''' <param name="PUltNivel"></param>
	''' <param name="PVisible"></param>
	''' <param name="PCampo"></param>
	''' <param name="Porden"></param>
	''' <param name="PAsc"></param>
	''' <param name="PNivel"></param>
	''' <param name="PintAlto"></param>
	''' <param name="PbolSaltaPagina"></param>
	''' <param name="PbolRepiteEnPagina"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Sub CrearGrupo(ByVal PstrGrupo As String, ByVal PUltNivel As Boolean, ByVal PVisible As Boolean, ByVal PCampo() As String, ByVal Porden As String, ByVal PAsc As Boolean, ByVal PNivel As Byte, ByVal PintAlto As Integer, ByVal PbolSaltaPagina As Boolean, ByVal PbolRepiteEnPagina As Boolean)

		Dim Grupo As New DevExpress.XtraReports.UI.GroupHeaderBand
		Dim OrdenaCodDes As Boolean = False

		Dim EstiloPar As New DevExpress.XtraReports.UI.XRControlStyle
		Dim EstiloImPar As New DevExpress.XtraReports.UI.XRControlStyle
		Inf.StyleSheet.Add(EstiloPar)
		Inf.StyleSheet.Add(EstiloImPar)
		EstiloPar.Name = "EstiloPar" & PNivel
		EstiloImPar.Name = "EstiloImPar"
		EstiloPar.BackColor = Cl_VariablesGlobales.ColorIFondoPar
		EstiloImPar.BackColor = Cl_VariablesGlobales.ColorIFondo
		Grupo.StyleName = "EstiloImPar"
		Grupo.StylePriority.UseBackColor = True
		Grupo.EvenStyleName = "EstiloImPar"
		Grupo.Visible = PVisible

		Select Case Porden
			Case "Codigo"
				PCampo(0) = PCampo(1)
				Porden = PCampo(1)
				OrdenaCodDes = True
			Case "Descripcion"
				PCampo(0) = PCampo(2)
				Porden = PCampo(2)
				OrdenaCodDes = True
			Case "Orden"
				PCampo(0) = PCampo(3)
				Porden = PCampo(3)
				OrdenaCodDes = True
			Case Else

				'PCampo(0) = ""
		End Select

		Dim j As Integer

		Grupo.Height = PintAlto
		Grupo.Name = PstrGrupo
		For j = 0 To PCampo.Length - 1
			If Len(PCampo(j)) > 0 Then
				Dim Campogrupo As New DevExpress.XtraReports.UI.GroupField
				Campogrupo.FieldName = PCampo(j)
				Grupo.GroupFields.Add(Campogrupo)
			End If
		Next j
		Grupo.SortingSummary.Enabled = True
		Grupo.SortingSummary.FieldName = Porden
		If OrdenaCodDes = True Then
			Grupo.SortingSummary.Function = SortingSummaryFunction.Custom
		Else

		End If

		If PAsc Then
			Grupo.SortingSummary.SortOrder = XRColumnSortOrder.Ascending
		Else
			Grupo.SortingSummary.SortOrder = XRColumnSortOrder.Descending
		End If

		'Grupo.Level = PNivel - 1  En la version 18, el nivel genera conflicto.
		Grupo.GroupUnion = DevExpress.XtraReports.UI.GroupUnion.WithFirstDetail
		Grupo.RepeatEveryPage = PbolRepiteEnPagina

		If PbolSaltaPagina = True Then

			If PUltNivel Then


				Me.StrScript += "Private Sub " & Grupo.Name & "Before(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintEventArgs)" & vbCrLf
				Me.StrScript += "Valor +=1" & vbCrLf
				Me.StrScript += "If Valor Mod 2 = 0 Then" & vbCrLf
				Me.StrScript += "   " & Grupo.Name & ".StyleName = ""EstiloImPar""" & vbCrLf
				Me.StrScript += "Else" & vbCrLf
				Me.StrScript += "   " & Grupo.Name & ".StyleName = ""EstiloPar""" & vbCrLf
				Me.StrScript += "End If" & vbCrLf
				'    Me.StrScript += "    System.Windows.Forms.MessageBox.Show(Valor Mod 2)" & vbCrLf

				Me.StrScript += "End Sub" & vbCrLf
			Else
				Grupo.PageBreak = DevExpress.XtraReports.UI.PageBreak.BeforeBand
			End If
		End If
		'MessageBox.Show(Grupo.Level)

		Inf.Bands.Add(Grupo)
		For j = 0 To ACampos.Length - 1
			CrearCampoGrupo(Grupo, PNivel, ACampos(j).Nombre, ACampos(j).Campo, ACampos(j).Izq, ACampos(j).Arr, ACampos(j).Ancho, ACampos(j).Alto, ACampos(j).Objeto, ACampos(j).TipoDato, ACampos(j).Alin, ACampos(j).Total, ACampos(j).Fuente, ACampos(j).Tamano, ACampos(j).Negrilla, ACampos(j).Borde, ACampos(j).ColorFondo, ACampos(j).ColorBorde, ACampos(j).ColorTexto, ACampos(j).Rotacion, ACampos(j).Formato, ACampos(j).Crece, ACampos(j).AjusteLinea, ACampos(j).Script)

		Next j
		'Grupo.Scripts.OnBeforePrint = Pscript
		Grupo.Scripts.OnBeforePrint = Grupo.Name & "Before"

	End Sub

	''' <summary>
	''' ???
	''' </summary>
	''' <param name="PstrGrupo">Grupo</param>
	''' <param name="PNivel">Nivel</param>
	''' <param name="PintAlto">Alto</param>
	''' <param name="PbolNegrilla">True o False</param>
	''' <param name="ApCampos">Campos</param>
	''' <relation>Informes</relation>
	''' <remarks></remarks>
	Public Sub CrearTotalGrupo1(ByVal PstrGrupo As String, ByVal PNivel As Byte, ByVal PintAlto As Integer, ByVal PbolNegrilla As Boolean, ByVal ApCampos() As CamposInf)
		Dim Grupo As New DevExpress.XtraReports.UI.GroupFooterBand
		'Dim Grupo As New DevExpress.XtraReports.UI.GroupFooterUnion



		Dim j As Integer
		Grupo.Height = PintAlto
		Grupo.Name = PstrGrupo
		Grupo.GroupUnion = GroupFooterUnion.None

		Grupo.Level = PNivel






		'Grupo.RepeatEveryPage = True


		Inf.Bands.Add(Grupo)
		For j = 0 To ACampos.Length - 1
			CrearCampoTotalGrupo(Grupo, PNivel, ACampos(j).Nombre, ACampos(j).Campo, ACampos(j).Izq, ACampos(j).Arr, ACampos(j).Ancho, ACampos(j).Alto, ACampos(j).Objeto, ACampos(j).TipoDato, ACampos(j).Alin, ACampos(j).Total, ACampos(j).Fuente, ACampos(j).Tamano, ACampos(j).Negrilla, ACampos(j).Borde, ACampos(j).ColorFondo, ACampos(j).ColorBorde, ACampos(j).ColorTexto, ACampos(j).Rotacion, ACampos(j).Formato, ACampos(j).Crece, ACampos(j).AjusteLinea, ACampos(j).Script)

		Next j
	End Sub

	''' <summary>
	''' ???
	''' </summary>
	''' <param name="PstrTotal">Total</param>
	''' <param name="PintAlto">Alto</param>
	''' <param name="ApCampos">Campos</param>
	''' <relation>Informes</relation>
	''' <remarks></remarks>
	Public Sub CrearTotal(ByVal PstrTotal As String, ByVal PintAlto As Integer, ByVal ApCampos() As CamposInf)
		Dim Total As New DevExpress.XtraReports.UI.ReportFooterBand
		Dim j As Integer

		Total.Height = PintAlto
		Total.Name = PstrTotal
		Inf.Bands.Add(Total)

		For j = 0 To ACampos.Length - 1

			CrearCampoTotal(Total, 0, ACampos(j).Campo, ACampos(j).Nombre, ACampos(j).Izq, ACampos(j).Arr, ACampos(j).Ancho, ACampos(j).Alto, ACampos(j).Objeto, ACampos(j).TipoDato, ACampos(j).Alin, ACampos(j).Total, ACampos(j).Fuente, ACampos(j).Tamano, ACampos(j).Negrilla, ACampos(j).Borde, ACampos(j).ColorFondo, ACampos(j).ColorBorde, ACampos(j).ColorTexto, ACampos(j).Rotacion, ACampos(j).Formato, ACampos(j).Crece, ACampos(j).AjusteLinea, ACampos(j).Script)
		Next j

	End Sub


	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PstrPie"></param>
	''' <param name="PintAlto"></param>
	''' <param name="ApCampos"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Sub CrearPiePagina(ByVal PstrPie As String, ByVal PintAlto As Integer, ByVal ApCampos() As CamposInf)
		Dim PiePag As New DevExpress.XtraReports.UI.PageFooterBand
		Dim j As Integer


		PiePag.Height = PintAlto
		PiePag.Name = PstrPie

		Inf.Bands.Add(PiePag)


		For j = 0 To ACampos.Length - 1
			CrearCampoPiePag(PiePag, 0, ACampos(j).Nombre, ACampos(j).Campo, ACampos(j).Izq, ACampos(j).Arr, ACampos(j).Ancho, ACampos(j).Alto, ACampos(j).Objeto, ACampos(j).TipoDato, ACampos(j).Alin, ACampos(j).Total, ACampos(j).Fuente, ACampos(j).Tamano, ACampos(j).Negrilla, ACampos(j).Borde, ACampos(j).ColorFondo, ACampos(j).ColorBorde, ACampos(j).ColorTexto, ACampos(j).Rotacion, ACampos(j).Formato, ACampos(j).Crece, ACampos(j).AjusteLinea, ACampos(j).Script)
		Next j

	End Sub

	''' <summary>
	''' Crea un detalle predeterminado
	''' </summary>
	''' <param name="PstrDetalle">Detalle</param>
	''' <param name="PstrCampoOrden">Campo órden</param>
	''' <param name="PAsc">True o False</param>
	''' <param name="PintAlto">Alto</param>
	''' <param name="PbolVisible">True o False</param>
	''' <param name="PBolEstilo">True o False</param>
	''' <param name="PbolSalto">True o False</param>
	''' <param name="PColumnas">Columnas</param>
	''' <relation>Informes</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_Funciones
	''' </see></remarks>
	Public Sub CrearDetalle(ByVal PstrDetalle As String, ByVal PstrCampoOrden As String, ByVal PAsc As Boolean, ByVal PintAlto As Integer, ByVal PbolVisible As Boolean, ByVal PBolEstilo As Boolean, ByVal PbolSalto As Boolean, ByVal PColumnas As Integer)
		Dim Detalle As New DevExpress.XtraReports.UI.DetailBand
		Dim Campogrupo As New DevExpress.XtraReports.UI.GroupField
		Dim j As Integer
		Try


			Dim EstiloPar As New DevExpress.XtraReports.UI.XRControlStyle
			Campogrupo.FieldName = PstrCampoOrden
			If PAsc Then
				Campogrupo.SortOrder = XRColumnSortOrder.Ascending
			Else
				Campogrupo.SortOrder = XRColumnSortOrder.Descending
			End If


			If PbolSalto Then
				Detalle.PageBreak = PageBreak.AfterBand
			End If
			If PColumnas > 1 Then
				Detalle.MultiColumn.ColumnCount = PColumnas
				Detalle.MultiColumn.Mode = MultiColumnMode.UseColumnCount
				Detalle.MultiColumn.ColumnSpacing = 10
				Detalle.MultiColumn.Layout = ColumnLayout.AcrossThenDown
			End If










			If PBolEstilo Then
				Inf.StyleSheet.Add(EstiloPar)
				EstiloPar.Name = "EstiloPar"
				EstiloPar.BackColor = Cl_VariablesGlobales.ColorIFondoPar
				Detalle.Styles.EvenStyle = EstiloPar
			End If

			Detalle.Height = PintAlto
			Detalle.Name = "Detalle"
			If PstrCampoOrden <> "" Then
				Detalle.SortFields.Add(Campogrupo)
			End If




			Inf.Bands.Add(Detalle)
			Try
				For j = 0 To ACampos.Length - 1
					CrearCampoDet(Detalle, 1, ACampos(j).Nombre, ACampos(j).Campo, ACampos(j).Izq, ACampos(j).Arr, ACampos(j).Ancho, ACampos(j).Alto, ACampos(j).Objeto, ACampos(j).TipoDato, ACampos(j).Alin, ACampos(j).Total, ACampos(j).Fuente, ACampos(j).Tamano, ACampos(j).Negrilla, ACampos(j).Borde, ACampos(j).ColorFondo, ACampos(j).ColorBorde, ACampos(j).ColorTexto, ACampos(j).Rotacion, ACampos(j).Formato, ACampos(j).Crece, ACampos(j).AjusteLinea, ACampos(j).Script)

				Next j
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try


			Detalle.Visible = PbolVisible
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	''' <summary>
	''' Crea un script
	''' </summary>
	''' <relation>Utilidades</relation>
	''' <remarks></remarks>
	Public Sub CrearScript()
		Inf.ScriptsSource = StrScript

	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PstrDetalle"></param>
	''' <param name="PBolEstilo"></param>
	''' <param name="ApCampos"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Sub CrearDetalle1(ByVal PstrDetalle As String, ByVal PBolEstilo As Boolean, ByVal ApCampos() As CamposInf)
		Dim detalle As New DevExpress.XtraReports.UI.DetailBand
		Dim Campogrupo1 As New DevExpress.XtraReports.UI.GroupField
		Dim j As Integer
		Dim EstiloPar As New DevExpress.XtraReports.UI.XRControlStyle
		If PBolEstilo Then
			Inf.StyleSheet.Add(EstiloPar)
		End If

		EstiloPar.Name = "EstiloPar"
		EstiloPar.BackColor = Cl_VariablesGlobales.ColorIFondoPar


		detalle.Styles.EvenStyle = EstiloPar
		detalle.Height = 5
		detalle.Name = "Detalle"
		Inf.Bands.Add(detalle)

		Try



			If ACampos.Length > 0 Then
				Try
					For j = 0 To ACampos.Length - 1
						CrearCampoDet(detalle, 1, ACampos(j).Nombre, ACampos(j).Campo, ACampos(j).Izq, ACampos(j).Arr, ACampos(j).Ancho, ACampos(j).Alto, ACampos(j).Objeto, ACampos(j).TipoDato, ACampos(j).Alin, ACampos(j).Total, ACampos(j).Fuente, ACampos(j).Tamano, ACampos(j).Negrilla, ACampos(j).Borde, ACampos(j).ColorFondo, ACampos(j).ColorBorde, ACampos(j).ColorTexto, ACampos(j).Rotacion, ACampos(j).Formato, ACampos(j).Crece, ACampos(j).AjusteLinea, ACampos(j).Script)

					Next j
				Catch ex As Exception
					Cl_Funciones.DesplegarError(ex)
				End Try

			End If
		Catch ex As Exception

		End Try


	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Banda"></param>
	''' <param name="Pnivel"></param>
	''' <param name="PCampo"></param>
	''' <param name="PNombre"></param>
	''' <param name="izq"></param>
	''' <param name="Arr"></param>
	''' <param name="Ancho"></param>
	''' <param name="Alto"></param>
	''' <param name="PObjeto"></param>
	''' <param name="PTipoDato"></param>
	''' <param name="PAlin"></param>
	''' <param name="PTotal"></param>
	''' <param name="PFuente"></param>
	''' <param name="PTamano"></param>
	''' <param name="PNegrilla"></param>
	''' <param name="Pborde"></param>
	''' <param name="PColorFondo"></param>
	''' <param name="PcolorTexto"></param>
	''' <param name="PcolorBorde"></param>
	''' <param name="PRotacion"></param>
	''' <param name="PFormato"></param>
	''' <param name="PCrece"></param>
	''' <param name="PAjusteLinea"></param>
	''' <param name="PScript"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Private Sub CrearCampoEnc(ByRef Banda As DevExpress.XtraReports.UI.PageHeaderBand, ByVal Pnivel As Byte, ByVal PCampo As String, ByVal PNombre As String, ByVal izq As Integer, ByVal Arr As Integer, ByVal Ancho As Integer, ByVal Alto As Integer, ByVal PObjeto As Byte, ByVal PTipoDato As Byte, ByVal PAlin As Byte, ByVal PTotal As Byte, ByVal PFuente As String, ByVal PTamano As Single, ByVal PNegrilla As Boolean, ByVal Pborde As Integer, ByVal PColorFondo As System.Drawing.Color, ByVal PcolorTexto As System.Drawing.Color, ByVal PcolorBorde As System.Drawing.Color, ByVal PRotacion As Byte, ByVal PFormato As String, ByVal PCrece As Boolean, ByVal PAjusteLinea As Boolean, ByVal PScript As String)
		Dim Campo As Object = Nothing
		Try
			PCampo = UCase(PCampo)
			AdicionarCampo(1, Pnivel, Campo, PCampo, "E" & PNombre, CType(Inf.DataSource, BindingSource), izq, Arr, Ancho, Alto, PObjeto, PTipoDato, PAlin, PTotal, PFuente, PTamano, PNegrilla, Pborde, PColorFondo, PcolorBorde, PcolorTexto, PRotacion, PFormato, PCrece, PAjusteLinea, PScript)
			Banda.Controls.Add(CType(Campo, XRControl))
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Banda"></param>
	''' <param name="Pnivel"></param>
	''' <param name="PNombre"></param>
	''' <param name="PCampo"></param>
	''' <param name="izq"></param>
	''' <param name="Arr"></param>
	''' <param name="Ancho"></param>
	''' <param name="Alto"></param>
	''' <param name="PObjeto"></param>
	''' <param name="PTipoDato"></param>
	''' <param name="PAlin"></param>
	''' <param name="PTotal"></param>
	''' <param name="PFuente"></param>
	''' <param name="PTamano"></param>
	''' <param name="PNegrilla"></param>
	''' <param name="Pborde"></param>
	''' <param name="PColorFondo"></param>
	''' <param name="PcolorTexto"></param>
	''' <param name="PcolorBorde"></param>
	''' <param name="PRotacion"></param>
	''' <param name="PFormato"></param>
	''' <param name="PCrece"></param>
	''' <param name="PAjusteLinea"></param>
	''' <param name="PScript"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Private Sub CrearCampoGrupo(ByRef Banda As DevExpress.XtraReports.UI.GroupHeaderBand, ByVal Pnivel As Byte, ByVal PNombre As String, ByVal PCampo As String, ByVal izq As Integer, ByVal Arr As Integer, ByVal Ancho As Integer, ByVal Alto As Integer, ByVal PObjeto As Byte, ByVal PTipoDato As Byte, ByVal PAlin As Byte, ByVal PTotal As Byte, ByVal PFuente As String, ByVal PTamano As Single, ByVal PNegrilla As Boolean, ByVal Pborde As Integer, ByVal PColorFondo As System.Drawing.Color, ByVal PcolorTexto As System.Drawing.Color, ByVal PcolorBorde As System.Drawing.Color, ByVal PRotacion As Byte, ByVal PFormato As String, ByVal PCrece As Boolean, ByVal PAjusteLinea As Boolean, ByVal PScript As String)
		Dim Campo As Object = Nothing
		Try


			AdicionarCampo(2, Pnivel, Campo, PCampo, PNombre, CType(Inf.DataSource, BindingSource), izq, Arr, Ancho, Alto, PObjeto, PTipoDato, PAlin, PTotal, PFuente, PTamano, PNegrilla, Pborde, PColorFondo, PcolorBorde, PcolorTexto, PRotacion, PFormato, PCrece, PAjusteLinea, PScript)
			Banda.Controls.Add(CType(Campo, XRControl))
		Catch ex As Exception

		End Try
	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Banda"></param>
	''' <param name="Pnivel"></param>
	''' <param name="PNombre"></param>
	''' <param name="PCampo"></param>
	''' <param name="izq"></param>
	''' <param name="Arr"></param>
	''' <param name="Ancho"></param>
	''' <param name="Alto"></param>
	''' <param name="PObjeto"></param>
	''' <param name="PTipoDato"></param>
	''' <param name="PAlin"></param>
	''' <param name="PTotal"></param>
	''' <param name="PFuente"></param>
	''' <param name="PTamano"></param>
	''' <param name="PNegrilla"></param>
	''' <param name="Pborde"></param>
	''' <param name="PColorFondo"></param>
	''' <param name="PcolorTexto"></param>
	''' <param name="PcolorBorde"></param>
	''' <param name="PRotacion"></param>
	''' <param name="PFormato"></param>
	''' <param name="PCrece"></param>
	''' <param name="PAjusteLinea"></param>
	''' <param name="PScript"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Private Sub CrearCampoTotalGrupo(ByRef Banda As DevExpress.XtraReports.UI.GroupFooterBand, ByVal Pnivel As Byte, ByVal PNombre As String, ByVal PCampo As String, ByVal izq As Integer, ByVal Arr As Integer, ByVal Ancho As Integer, ByVal Alto As Integer, ByVal PObjeto As Byte, ByVal PTipoDato As Byte, ByVal PAlin As Byte, ByVal PTotal As Byte, ByVal PFuente As String, ByVal PTamano As Single, ByVal PNegrilla As Boolean, ByVal Pborde As Integer, ByVal PColorFondo As System.Drawing.Color, ByVal PcolorTexto As System.Drawing.Color, ByVal PcolorBorde As System.Drawing.Color, ByVal PRotacion As Byte, ByVal PFormato As String, ByVal PCrece As Boolean, ByVal PAjusteLinea As Boolean, ByVal PScript As String)
		Dim Campo As Object = Nothing
		Try
			AdicionarCampo(2, Pnivel, Campo, PCampo, PNombre, CType(Inf.DataSource, BindingSource), izq, Arr, Ancho, Alto, PObjeto, PTipoDato, PAlin, PTotal, PFuente, PTamano, PNegrilla, Pborde, PColorFondo, PcolorBorde, PcolorTexto, PRotacion, PFormato, PCrece, PAjusteLinea, PScript)
			Banda.Controls.Add(CType(Campo, XRControl))
		Catch ex As Exception

		End Try

	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Banda"></param>
	''' <param name="Pnivel"></param>
	''' <param name="PNombre"></param>
	''' <param name="PCampo"></param>
	''' <param name="izq"></param>
	''' <param name="Arr"></param>
	''' <param name="Ancho"></param>
	''' <param name="Alto"></param>
	''' <param name="PObjeto"></param>
	''' <param name="PTipoDato"></param>
	''' <param name="PAlin"></param>
	''' <param name="PTotal"></param>
	''' <param name="PFuente"></param>
	''' <param name="PTamano"></param>
	''' <param name="PNegrilla"></param>
	''' <param name="Pborde"></param>
	''' <param name="PColorFondo"></param>
	''' <param name="PcolorTexto"></param>
	''' <param name="PcolorBorde"></param>
	''' <param name="PRotacion"></param>
	''' <param name="PFormato"></param>
	''' <param name="PCrece"></param>
	''' <param name="PAjusteLinea"></param>
	''' <param name="PScript"></param>
	''' <remarks></remarks>
	Private Sub CrearCampoDet(ByRef Banda As DevExpress.XtraReports.UI.DetailBand, ByVal Pnivel As Byte, ByVal PNombre As String, ByVal PCampo As String, ByVal izq As Integer, ByVal Arr As Integer, ByVal Ancho As Integer, ByVal Alto As Integer, ByVal PObjeto As Byte, ByVal PTipoDato As Byte, ByVal PAlin As Byte, ByVal PTotal As Byte, ByVal PFuente As String, ByVal PTamano As Single, ByVal PNegrilla As Boolean, ByVal Pborde As Integer, ByVal PColorFondo As System.Drawing.Color, ByVal PcolorTexto As System.Drawing.Color, ByVal PcolorBorde As System.Drawing.Color, ByVal PRotacion As Byte, ByVal PFormato As String, ByVal PCrece As Boolean, ByVal PAjusteLinea As Boolean, ByVal PScript As String)
		Dim Campo As Object = Nothing
		AdicionarCampo(3, Pnivel, Campo, PCampo, "D" & PNombre, CType(Inf.DataSource, BindingSource), izq, Arr, Ancho, Alto, PObjeto, PTipoDato, PAlin, PTotal, PFuente, PTamano, PNegrilla, Pborde, PColorFondo, PcolorBorde, PcolorTexto, PRotacion, PFormato, PCrece, PAjusteLinea, PScript)
		Banda.Controls.Add(CType(Campo, XRControl))
	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Banda"></param>
	''' <param name="Pnivel"></param>
	''' <param name="PNombre"></param>
	''' <param name="PCampo"></param>
	''' <param name="izq"></param>
	''' <param name="Arr"></param>
	''' <param name="Ancho"></param>
	''' <param name="Alto"></param>
	''' <param name="PObjeto"></param>
	''' <param name="PTipoDato"></param>
	''' <param name="PAlin"></param>
	''' <param name="PTotal"></param>
	''' <param name="PFuente"></param>
	''' <param name="PTamano"></param>
	''' <param name="PNegrilla"></param>
	''' <param name="Pborde"></param>
	''' <param name="PColorFondo"></param>
	''' <param name="PcolorTexto"></param>
	''' <param name="PcolorBorde"></param>
	''' <param name="PRotacion"></param>
	''' <param name="PFormato"></param>
	''' <param name="PCrece"></param>
	''' <param name="PAjusteLinea"></param>
	''' <param name="PScript"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Private Sub CrearCampoPiePag(ByRef Banda As DevExpress.XtraReports.UI.PageFooterBand, ByVal Pnivel As Byte, ByVal PNombre As String, ByVal PCampo As String, ByVal izq As Integer, ByVal Arr As Integer, ByVal Ancho As Integer, ByVal Alto As Integer, ByVal PObjeto As Byte, ByVal PTipoDato As Byte, ByVal PAlin As Byte, ByVal PTotal As Byte, ByVal PFuente As String, ByVal PTamano As Single, ByVal PNegrilla As Boolean, ByVal Pborde As Integer, ByVal PColorFondo As System.Drawing.Color, ByVal PcolorTexto As System.Drawing.Color, ByVal PcolorBorde As System.Drawing.Color, ByVal PRotacion As Byte, ByVal PFormato As String, ByVal PCrece As Boolean, ByVal PAjusteLinea As Boolean, ByVal PScript As String)
		Dim Campo As Object = Nothing
		AdicionarCampo(5, Pnivel, Campo, PNombre, PCampo, CType(Inf.DataSource, BindingSource), izq, Arr, Ancho, Alto, PObjeto, PTipoDato, PAlin, PTotal, PFuente, PTamano, PNegrilla, Pborde, PColorFondo, PcolorBorde, PcolorTexto, PRotacion, PFormato, PCrece, PAjusteLinea, PScript)
		Banda.Controls.Add(CType(Campo, XRControl))
	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Banda"></param>
	''' <param name="Pnivel"></param>
	''' <param name="PCampo"></param>
	''' <param name="PNombre"></param>
	''' <param name="izq"></param>
	''' <param name="Arr"></param>
	''' <param name="Ancho"></param>
	''' <param name="Alto"></param>
	''' <param name="PObjeto"></param>
	''' <param name="PTipoDato"></param>
	''' <param name="PAlin"></param>
	''' <param name="PTotal"></param>
	''' <param name="PFuente"></param>
	''' <param name="PTamano"></param>
	''' <param name="PNegrilla"></param>
	''' <param name="Pborde"></param>
	''' <param name="PColorFondo"></param>
	''' <param name="PcolorTexto"></param>
	''' <param name="PcolorBorde"></param>
	''' <param name="PRotacion"></param>
	''' <param name="PFormato"></param>
	''' <param name="PCrece"></param>
	''' <param name="PAjusteLinea"></param>
	''' <param name="PScript"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Private Sub CrearCampoTotal(ByRef Banda As DevExpress.XtraReports.UI.ReportFooterBand, ByVal Pnivel As Byte, ByVal PCampo As String, ByVal PNombre As String, ByVal izq As Integer, ByVal Arr As Integer, ByVal Ancho As Integer, ByVal Alto As Integer, ByVal PObjeto As Byte, ByVal PTipoDato As Byte, ByVal PAlin As Byte, ByVal PTotal As Byte, ByVal PFuente As String, ByVal PTamano As Single, ByVal PNegrilla As Boolean, ByVal Pborde As Integer, ByVal PColorFondo As System.Drawing.Color, ByVal PcolorTexto As System.Drawing.Color, ByVal PcolorBorde As System.Drawing.Color, ByVal PRotacion As Byte, ByVal PFormato As String, ByVal PCrece As Boolean, ByVal PAjusteLinea As Boolean, ByVal PScript As String)
		Dim Campo As Object = Nothing
		AdicionarCampo(4, Pnivel, Campo, PCampo, "T" & PNombre, CType(Inf.DataSource, BindingSource), izq, Arr, Ancho, Alto, PObjeto, PTipoDato, PAlin, PTotal, PFuente, PTamano, PNegrilla, Pborde, PColorFondo, PcolorBorde, PcolorTexto, PRotacion, PFormato, PCrece, PAjusteLinea, PScript)
		Banda.Controls.Add(CType(Campo, XRControl))
	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Sub AdicionarPagina1()
		Dim Repor As New DevExpress.XtraReports.UI.XtraReport
		Repor = Inf
		Dim Pagina As Page
		Repor.CreateDocument()
		Pagina = Repor.Pages(0)
		Try
			'MsgBox(Inf.Pages.Add(Pagina))
			Inf.PrintingSystem.ContinuousPageNumbering = True
		Catch ex As Exception

		End Try


	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PSeccion"></param>
	''' <param name="PNivel"></param>
	''' <param name="Campo"></param>
	''' <param name="PCampo"></param>
	''' <param name="PNombre"></param>
	''' <param name="Lector"></param>
	''' <param name="izq"></param>
	''' <param name="Arr"></param>
	''' <param name="Ancho"></param>
	''' <param name="Alto"></param>
	''' <param name="PObjeto"></param>
	''' <param name="PTipoDato"></param>
	''' <param name="PAlin"></param>
	''' <param name="PTotal"></param>
	''' <param name="PFuente"></param>
	''' <param name="PTamano"></param>
	''' <param name="PBolNegrilla"></param>
	''' <param name="Pborde"></param>
	''' <param name="PColorFondo"></param>
	''' <param name="PcolorTexto"></param>
	''' <param name="PcolorBorde"></param>
	''' <param name="PRotacion"></param>
	''' <param name="PFormato"></param>
	''' <param name="PCrece"></param>
	''' <param name="PAjusteLinea"></param>
	''' <param name="PScript"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Private Sub AdicionarCampo(ByVal PSeccion As Byte, ByVal PNivel As Byte, ByRef Campo As Object, ByVal PCampo As String, ByVal PNombre As String, ByVal Lector As BindingSource, ByVal izq As Integer, ByVal Arr As Integer, ByVal Ancho As Integer, ByVal Alto As Integer, ByVal PObjeto As Byte, ByVal PTipoDato As Byte, ByVal PAlin As Byte, ByVal PTotal As Byte, ByVal PFuente As String, ByVal PTamano As Single, ByVal PBolNegrilla As Boolean, ByVal Pborde As Integer, ByVal PColorFondo As System.Drawing.Color, ByVal PcolorTexto As System.Drawing.Color, ByVal PcolorBorde As System.Drawing.Color, ByVal PRotacion As Byte, ByVal PFormato As String, ByVal PCrece As Boolean, ByVal PAjusteLinea As Boolean, ByVal PScript As String)
		Select Case PObjeto
			Case 0
				Campo = New DevExpress.XtraReports.UI.XRLabel
				Campo.BackColor = PColorFondo
				Campo.Text = PCampo

			Case 1
				Dim Campo1 As New DevExpress.XtraReports.UI.XRLabel
				Campo = New DevExpress.XtraReports.UI.XRLabel
				Campo.Name = PNombre
				Campo.DataBindings.Add(New DevExpress.XtraReports.UI.XRBinding("Text", Lector, PCampo))
				Campo.CanGrow = False
				Campo1.ProcessDuplicatesTarget = CType(ValueSuppressType.Suppress, ProcessDuplicatesTarget)
				Campo.Text = PCampo

				'Campo.BackColor = PColorFondo

			Case 2
				Campo = New DevExpress.XtraReports.UI.XRLine
			Case 3
				Campo = New DevExpress.XtraReports.UI.XRPageInfo
				Campo.Text = PCampo

			Case 4
				Campo = New DevExpress.XtraReports.UI.XRPictureBox
				Select Case UCase(PCampo)
					Case "LOGO"
						Campo.Image = Cl_FuncionesArchivos.GetLogoEmpresa(0)
					Case "LOGO1"
						Campo.Image = Cl_FuncionesArchivos.GetLogoEmpresa(1)
					Case Else
						Campo.Image = Cl_FuncionesArchivos.GetImagendeArchivo(PCampo)

				End Select
				Select Case PTipoDato
					Case 0
						Campo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage
					Case Else
						Campo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.Normal
				End Select


				Campo.Text = PCampo
			Case 5
				Campo = New DevExpress.XtraReports.UI.XRShape
				Campo.Text = PCampo
			Case 6
				Dim Campo1 As New DevExpress.XtraReports.UI.XRBarCode
				Campo = New DevExpress.XtraReports.UI.XRBarCode
				Campo.DataBindings.Add(New DevExpress.XtraReports.UI.XRBinding("Text", Lector, PCampo))
				Campo.Text = PCampo

			Case 7
				Dim Campo1 As New DevExpress.XtraReports.UI.CalculatedField
				Campo1 = New DevExpress.XtraReports.UI.CalculatedField
				Campo1.DisplayName = PNombre
				Campo1.Expression = PCampo
				Campo1.FieldType = DevExpress.XtraReports.UI.FieldType.Float
				Campo1.Name = PNombre
				Campo1.DisplayName = PNombre



				Inf.CalculatedFields.Add(Campo1)

				Campo = New DevExpress.XtraReports.UI.XRLabel
				Campo.DataBindings.Add(New DevExpress.XtraReports.UI.XRBinding("Text", Lector, Campo1.Name))
				Campo.Text = PCampo
				'Campo.BackColor = PColorFondo
			Case 8


				Campo = New DevExpress.XtraReports.UI.XRRichText
				Campo.BackColor = PColorFondo
				Campo.Text = PCampo

			Case 9
				Dim Campo1 As New DevExpress.XtraReports.UI.XRCheckBox
				Campo = New DevExpress.XtraReports.UI.XRCheckBox
				Campo.BackColor = PColorFondo
				Campo.Text = ""
				Campo.TextAlignment = TextAlignment.BottomLeft


				Select Case PAlin
					Case 0
						Campo.GlyphAlignment = DevExpress.Utils.HorzAlignment.Near
					Case 1
						Campo.GlyphAlignment = DevExpress.Utils.HorzAlignment.Far
					Case 2
						Campo.GlyphAlignment = DevExpress.Utils.HorzAlignment.Center
					Case 3
						Campo.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default

				End Select
				'Campo.GlyphAlignment = PAlin



				Campo.Name = PNombre
				Campo.DataBindings.Add(New DevExpress.XtraReports.UI.XRBinding("Checked", Lector, PCampo))

			Case 10
				Dim Campo1 As New DevExpress.XtraReports.UI.XRPageBreak


				Campo = New DevExpress.XtraReports.UI.XRPageBreak


				'Campo.BackColor = PColorFondo
				'Campo.Text = PCampo


		End Select

		Try
			Campo.Location = New System.Drawing.Point(izq, Arr)
			Campo.Size = New System.Drawing.Point(Ancho, Alto)
		Catch ex As Exception

		End Try


		Select Case PAlin
			Case 0
				Dim Campo1 As New DevExpress.XtraReports.UI.XRLabel
				Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.BottomLeft
				'Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
			Case 1
				Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.BottomRight
				'Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
			Case 2
				Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.BottomCenter
				'Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
			Case 3
				Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.BottomJustify
				'Campo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopJustify

		End Select


		If PTotal > 0 Then
			Select Case PSeccion
				Case 2
					Campo.Summary.Running = DevExpress.XtraReports.UI.SummaryRunning.Group
				Case 4
					Campo.Summary.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
				Case 5
					Campo.Summary.Running = DevExpress.XtraReports.UI.SummaryRunning.Page

			End Select
			If PFormato <> "" Then
				Campo.Summary.FormatString = "{0:" & PFormato & "}"
			Else
				Campo.Summary.FormatString = "{0:#,#}"
			End If

		End If
		Dim Campo2 As New DevExpress.XtraReports.UI.XRLabel
		Select Case PTotal
			Case 1
				Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Sum
			Case 2
				Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Avg
			Case 3
				Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Max
			Case 4
				Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Min
			Case 5
				Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Count

			Case 6
				Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Percentage
				Campo.Summary.Running = SummaryRunning.Group

			Case 11
				Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.DSum
			Case 12
				Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.DAvg
			Case 15
				Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.DCount
			Case 20
				Campo.Summary.Func = DevExpress.XtraReports.UI.SummaryFunc.Custom








		End Select
		If Pborde > 0 Then
			Select Case PTipoDato
				Case 0, 1, 2, 3
					Dim borde As DevExpress.XtraPrinting.BorderSide

					'borde = CType(DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Right, DevExpress.XtraPrinting.BorderSide)

					Dim Campo1 As New DevExpress.XtraReports.UI.XRLabel

					Select Case Pborde
						Case 14
							borde = CType(DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Right, DevExpress.XtraPrinting.BorderSide)
							Campo.Borders = borde


						Case 28
							borde = CType(DevExpress.XtraPrinting.BorderSide.Top Or DevExpress.XtraPrinting.BorderSide.Bottom, DevExpress.XtraPrinting.BorderSide)
							Campo.Borders = borde
						Case 29
							borde = CType(DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Right Or DevExpress.XtraPrinting.BorderSide.Top, DevExpress.XtraPrinting.BorderSide)
							Campo.Borders = borde
						Case Else
							Campo.Borders = Pborde


							' se quita para que no crezca en los maestros
							'PBolCrece = True




					End Select


			End Select
		End If
		Select Case PTipoDato

			Case 1
				Select Case PObjeto
					Case 0
						Dim Campo1 As New DevExpress.XtraReports.UI.XRLabel
						If PFormato <> "" Then
							'Campo.FormatString = "{0:" & PFormato1 & "}"
							'Campo.Text = String.Format(PFormato1, Campo.Text)

							'Convert.ToDouble(this.GetCurrentColumnValue("FieldName")).ToString("c2");
						Else

							Campo.Summary.FormatString = "{0:#,#}"

						End If
					Case 1, 7
						If PFormato <> "" Then
							Campo.DataBindings.Item(0).FormatString = "{0:" & PFormato & "}"
						Else
							Campo.DataBindings.Item(0).FormatString = "{0:#,#}"
						End If
					Case Else


				End Select



			Case 2
				If PObjeto = 3 Then
					Campo.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime
					Campo.format = "{0:yyyy-MM-dd}"
				Else
					If PFormato <> "" Then
						Campo.DataBindings.Item(0).FormatString = "{0:" & PFormato & "}"
					Else
						Campo.DataBindings.Item(0).FormatString() = "{0:yy-MM-dd}"
					End If


				End If
			Case 3
				'Campo.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime
				'Campo.format = "{0:hh:mm tt}"


				If PObjeto = 3 Then
					Campo.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime
					Campo.format = "{0:hh:mm tt}"
				Else
					If PFormato <> "" Then
						Campo.DataBindings.Item(0).FormatString = "{0:" & PFormato & "}"
					Else
						Campo.DataBindings.Item(0).FormatString() = "{0:hh:mm tt}"
					End If


				End If

			Case 4
				Campo.PageInfo = DevExpress.XtraPrinting.PageInfo.NumberOfTotal
				Campo.format = "Página {0} de {1}"
			Case 5
				Dim Rectangulo As New DevExpress.XtraPrinting.Shape.ShapeRectangle
				Rectangulo.Fillet = 10
				Campo.Shape = Rectangulo
			Case 6
				Dim Rectangulo As New DevExpress.XtraPrinting.Shape.ShapeRectangle
				Rectangulo.Fillet = 0
				Campo.Shape = Rectangulo
		End Select


		If PFuente = "" Then
			PFuente = "Arial"
		End If


		If PTamano = 0 Then
			PTamano = 7.5
		End If

		If PBolNegrilla Then
			Try
				Campo.Font = New System.Drawing.Font(PFuente, PTamano, FontStyle.Bold)
			Catch ex As Exception

			End Try

		Else
			Campo.Font = New System.Drawing.Font(PFuente, PTamano)
		End If
		Try
			Campo.Name = PNombre
		Catch ex As Exception

		End Try


		'Dim Carateres() As String = {".", ",", "#"}
		'Campo.Name = Cl_FuncionesTexto.QuitaCaracteres(PNombre, Carateres)


		'Campo.CanShrink = False
		Try
			Dim Campo1 As New DevExpress.XtraReports.UI.XRLabel
			Campo.CanShrink = False
			Campo.cangrow = PCrece
			Campo.WordWrap = PAjusteLinea


			'Campo.cangrow = False
			'Campo.WordWrap = False

			'Campo.ProcessDuplicates = ValueSuppressType.Suppress
		Catch ex As Exception

		End Try

		'Dim Campo3 As New DevExpress.XtraReports.UI.XRLabel

		Try
			Campo.Scripts.OnPrintOnPage = PScript
		Catch ex As Exception

		End Try





	End Sub


	''' <summary>
	''' Llena el arreglo con los campos para el informe
	''' Recibe un string no un vector
	''' </summary>
	''' <param name="PCampo">Campo</param>
	''' <param name="izq">???</param>
	''' <param name="Arr">???</param>
	''' <param name="Ancho">Ancho</param>
	''' <param name="Alto">Alto</param>
	''' <param name="PObjeto">0 Label, 1 Campo, 2 Linea, 3 PageInfo, 4 Imagen, 5 Shape, 6 Codigo Barra, 7 Campo Calculado, 8 Texto Enriquecido</param>
	''' <param name="PTipoDato">0 Texto, 1 Numero, 2 Fecha, 3 Hora (PI), 4 Pagina (PI), 5 Rectangulo Ov (sh), 6 Rectangula (Sh)</param>
	''' <param name="PAlin">0 Izquierda, 1 Derecha, 2 Centro, 3 Justificado</param>
	''' <param name="PTotal">1 Suma, 2 Promedio, 3 Máximo, 4 Mínimo, 5 Cuenta, 6 Porcentaje, 11 Suma Dif, 15 Cuenta Dif</param>
	''' <param name="PFuente">Fuente</param>
	''' <param name="PTamano">Tamaño</param>
	''' <param name="PNegrilla">True o False</param>
	''' <param name="PBorde">Borde</param>
	''' <param name="PColorFondo">Color de fondo</param>
	''' <param name="PColorTexto">Color de texto</param>
	''' <param name="PColorBorde">Color de borde</param>
	''' <param name="PRotacion">Rotación</param>
	''' <param name="PFormato">Formato</param>
	''' <param name="PCrece">True o False</param>
	''' <param name="PScript">Script</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_Funciones
	''' </see></remarks>
	Public Sub LlenarArrCampo(ByVal PCampo As String, ByVal izq As Integer, ByVal Arr As Integer, ByVal Ancho As Integer, ByVal Alto As Integer, ByVal PObjeto As Byte, ByVal PTipoDato As Byte, ByVal PAlin As Byte, ByVal PTotal As Byte, ByVal PFuente As String, ByVal PTamano As Double, ByVal PNegrilla As Boolean, ByVal PBorde As Integer, ByVal PColorFondo As System.Drawing.Color, ByVal PColorTexto As System.Drawing.Color, ByVal PColorBorde As System.Drawing.Color, ByVal PRotacion As Byte, ByVal PFormato As String, ByVal PCrece As Boolean, Optional ByVal PScript As String = "")
		Dim j As Integer
		Try
			j = ACampos.Length
			Array.Resize(ACampos, j + 1)
			ACampos(j).Campo = PCampo
			ACampos(j).Izq = izq
			ACampos(j).Arr = Arr
			ACampos(j).Ancho = Ancho
			ACampos(j).Alto = Alto
			ACampos(j).Objeto = PObjeto
			ACampos(j).TipoDato = PTipoDato
			ACampos(j).Alin = PAlin
			'ACampos(j).Fuente = PFuente
			'ACampos(j).Tamano = PTamano
			ACampos(j).Fuente = Cl_VariablesGlobales.FuenteInf.Name
			ACampos(j).Tamano = Cl_VariablesGlobales.FuenteInf.Size
			ACampos(j).Negrilla = PNegrilla
			ACampos(j).Borde = PBorde
			ACampos(j).ColorFondo = PColorFondo
			ACampos(j).ColorTexto = PColorTexto
			ACampos(j).ColorBorde = PColorBorde
			ACampos(j).Rotacion = PRotacion
			ACampos(j).Total = PTotal
			ACampos(j).Formato = PFormato
			ACampos(j).Script = PScript
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' Llena el arreglo con los campos para el informe
	''' </summary>
	''' <param name="Campos">Campos</param>
	''' <param name="PCampo">Campo</param>
	''' <param name="Arr">???</param>
	''' <param name="Alto">Alto</param>
	''' <param name="PObjeto">0 Label, 1 Campo, 2 Linea, 3 PageInfo, 4 Imagen, 5 Shape, 6 Codigo Barra, 7 Campo Calculado , 8 Texto Enriquecido, 9 CheckBox, 10 Salto de pag</param>
	''' <param name="PTipoDato">0 Texto, 1 Numero, 2 Fecha, 3 Hora (PI), 4 Pagina (PI), 5 Rectangulo Ov (sh), 6 Rectangula (Sh)</param>
	''' <param name="PAlin">0 Izquierda, 1 Derecha, 2 Centro, 3 Justificado</param>
	''' <param name="PTotal">1 Suma, 2 Promedio, 3 Máximo, 4 Mínimo, 5 Cuenta, 6 Porcentaje, 11 Suma Dif, 15 Cuenta Dif</param>
	''' <param name="PFuente">Fuente</param>
	''' <param name="PTamano">Tamaño</param>
	''' <param name="PNegrilla">True o False</param>
	''' <param name="PBorde">0 Ninguno, 1 Izquierda, 2 Arriba, 4 Derecha, 8 Abajo, 15 todo, 14 Izquieda-Derecha, 28 Arriba-Abajo, 29 Izquieda-Derecha-Arriba</param>
	''' <param name="PColorFondo">Color de fondo</param>
	''' <param name="PColorTexto">Color de texto</param>
	''' <param name="PColorBorde">Color de borde</param>
	''' <param name="PRotacion">Rotación</param>
	''' <param name="PFormato">Formato</param>
	''' <param name="PCrece">True o False</param>
	''' <param name="PScript">Script</param>
	''' <param name="PAjusteLinea">True o False</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_Funciones
	''' </see></remarks>
	Public Sub LlenarArr(ByVal Campos As Cl_VariablesGlobales.CamposInf, ByVal PCampo As String, ByVal Arr As Integer, ByVal Alto As Integer, ByVal PObjeto As Byte, ByVal PTipoDato As Byte, ByVal PAlin As Byte, ByVal PTotal As Byte, ByVal PFuente As String, ByVal PTamano As Double, ByVal PNegrilla As Boolean, ByVal PBorde As Integer, ByVal PColorFondo As System.Drawing.Color, ByVal PColorTexto As System.Drawing.Color, ByVal PColorBorde As System.Drawing.Color, ByVal PRotacion As Byte, ByVal PFormato As String, ByVal PCrece As Boolean, Optional ByVal PScript As String = "", Optional ByVal PAjusteLinea As Boolean = False)
		Dim j As Integer
		Try
			If Campos.Ancho = 0 Then
				Exit Sub
			End If


			j = ACampos.Length

			Array.Resize(ACampos, j + 1)
			ACampos(j).Campo = PCampo
			ACampos(j).Nombre = PCampo
			ACampos(j).Izq = Campos.Izquierda
			ACampos(j).Arr = Arr
			ACampos(j).Ancho = Campos.Ancho
			ACampos(j).Alto = Alto
			ACampos(j).Objeto = PObjeto
			ACampos(j).TipoDato = PTipoDato
			ACampos(j).Alin = PAlin
			'ACampos(j).Fuente = PFuente
			'ACampos(j).Tamano = PTamano
			ACampos(j).Fuente = Cl_VariablesGlobales.FuenteInf.Name
			ACampos(j).Tamano = Cl_VariablesGlobales.FuenteInf.Size


			ACampos(j).Negrilla = PNegrilla
			ACampos(j).Borde = PBorde
			ACampos(j).ColorFondo = PColorFondo
			ACampos(j).ColorTexto = PColorTexto
			ACampos(j).ColorBorde = PColorBorde
			ACampos(j).Rotacion = PRotacion
			ACampos(j).Total = PTotal
			ACampos(j).Formato = PFormato
			ACampos(j).Crece = PCrece
			ACampos(j).AjusteLinea = PAjusteLinea
			ACampos(j).Script = PScript

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' Llena el arreglo con los campos para el informe
	''' </summary>
	''' <param name="Campos">Campos</param>
	''' <param name="PCampo">Campo</param>
	''' <param name="PNombre">Nombre</param>
	''' <param name="Arr">???</param>
	''' <param name="Alto">Alto</param>
	''' <param name="PObjeto">0 Label, 1 Campo, 2 Linea, 3 PageInfo, 4 Imagen, 5 Shape, 6 Codigo Barra, 7 Campo Calculado, 8 Texto Enriquecido, 9 Check Box</param>
	''' <param name="PTipoDato">0 Texto, 1 Numero, 2 Fecha, 3 Hora (PI), 4 Pagina (PI), 5 Rectangulo Ov (sh), 6 Rectangula (Sh)</param>
	''' <param name="PAlin">0 Izquierda, 1 Derecha, 2 Centro, 3 Justificado</param>
	''' <param name="PTotal">1 Suma, 2 Promedio, 3 Máximo, 4 Mínimo, 5 Cuenta, 6 Porcentaje, 11 Suma Dif, 15 Cuenta Dif</param>
	''' <param name="PFuente">Fuente</param>
	''' <param name="PTamano">Tamaño</param>
	''' <param name="PNegrilla">True o False</param>
	''' <param name="PBorde">0 Ninguno, 1 Izquierda, 2 Arriba, 4 Derecha, 8 Abajo, 15 todo, 14 Izquieda-Derecha, 28 Arriba-Abajo, 29 Izquieda-Derecha-Arriba</param>
	''' <param name="PColorFondo">Color de fondo</param>
	''' <param name="PColorTexto">Color de texto</param>
	''' <param name="PColorBorde">Color de borde</param>
	''' <param name="PRotacion">Rotación</param>
	''' <param name="PFormato">Formato</param>
	''' <param name="PCrece">True o False</param>
	''' <param name="PScript">Script</param>
	''' <param name="PAjusteLinea">True o False</param>
	''' <relation>Utilidades</relation>
	''' <remarks><see>
	'''    Cl_Funciones
	''' </see></remarks>
	Public Sub LlenarArr(ByVal Campos As Cl_VariablesGlobales.CamposInf, ByVal PCampo As String, ByVal PNombre As String, ByVal Arr As Integer, ByVal Alto As Integer, ByVal PObjeto As Byte, ByVal PTipoDato As Byte, ByVal PAlin As Byte, ByVal PTotal As Byte, ByVal PFuente As String, ByVal PTamano As Double, ByVal PNegrilla As Boolean, ByVal PBorde As Integer, ByVal PColorFondo As System.Drawing.Color, ByVal PColorTexto As System.Drawing.Color, ByVal PColorBorde As System.Drawing.Color, ByVal PRotacion As Byte, ByVal PFormato As String, ByVal PCrece As Boolean, Optional ByVal PScript As String = "", Optional ByVal PAjusteLinea As Boolean = False)
		Dim j As Integer
		Try
			If Campos.Ancho = 0 Then
				Exit Sub
			End If

			j = ACampos.Length

			Array.Resize(ACampos, j + 1)
			ACampos(j).Nombre = PNombre
			ACampos(j).Campo = PCampo
			ACampos(j).Izq = Campos.Izquierda
			ACampos(j).Arr = Arr
			ACampos(j).Ancho = Campos.Ancho
			ACampos(j).Alto = Alto
			ACampos(j).Objeto = PObjeto
			ACampos(j).TipoDato = PTipoDato
			ACampos(j).Alin = PAlin
			'ACampos(j).Fuente = PFuente
			'ACampos(j).Tamano = PTamano

			ACampos(j).Fuente = Cl_VariablesGlobales.FuenteInf.Name
			ACampos(j).Tamano = Cl_VariablesGlobales.FuenteInf.Size

			ACampos(j).Negrilla = PNegrilla
			ACampos(j).Borde = PBorde
			ACampos(j).ColorFondo = PColorFondo
			ACampos(j).ColorTexto = PColorTexto
			ACampos(j).ColorBorde = PColorBorde
			ACampos(j).Rotacion = PRotacion
			ACampos(j).Total = PTotal
			ACampos(j).Formato = PFormato
			ACampos(j).Crece = PCrece
			ACampos(j).AjusteLinea = PAjusteLinea
			ACampos(j).Script = PScript

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Pstrsql"></param>
	''' <param name="PstrCondicion"></param>
	''' <param name="Informe"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Sub LlenarCampos(ByVal Pstrsql As String, ByVal PstrCondicion As String, ByRef Informe As Cl_Informes)
		Dim Cmd As Cl_EjecutarSQL
		Dim Lector As DataTable
		Dim PstrCampo As String
		Dim Pintizq As Integer
		Dim PintAnc As Integer
		Dim PintAlt As Integer
		Dim PintArr As Integer
		Dim PintObj As Byte
		Dim PintTip As Byte
		Dim PintAlin As Byte
		Dim PBolNeg As Boolean
		Dim PStrFuente As String
		Dim PintTamano As Double
		Dim PIntBorde As Integer
		Dim PColorFondo As System.Drawing.Color
		Dim PColorTexto As System.Drawing.Color
		Dim PColorBorde As System.Drawing.Color
		Dim PintRotacion As Byte
		Dim PintTotal As Byte
		Dim PStrFormato As String
		Dim PBolCrece As Boolean

		Dim IntRegistros As Integer

		Cmd = New Cl_EjecutarSQL(1)
		Lector = New DataTable
		Lector = Cmd.SelectSql(Pstrsql & PstrCondicion)
		IntRegistros = Lector.Rows.Count - 1
		Dim VCampos(IntRegistros) As Cl_VariablesGlobales.CamposInf
		Dim J As Integer
		Array.Resize(Informe.ACampos, 0)

		For J = 0 To IntRegistros
			PintObj = CByte(Lector.Rows(J)("Objeto"))
			PstrCampo = Lector.Rows(J)("Campo").ToString
			PintTip = CByte(Lector.Rows(J)("TipoCampo"))
			Pintizq = CInt(Lector.Rows(J)("Izq"))
			PintAnc = CInt(Lector.Rows(J)("Anc"))
			PintAlt = CInt(Lector.Rows(J)("Alt"))
			PintArr = CInt(Lector.Rows(J)("Arr"))
			PBolNeg = CType(Lector.Rows(J)("Neg"), Boolean)
			PintAlin = CByte(Lector.Rows(J)("Alin"))
			PStrFuente = Lector.Rows(J)("Fuente").ToString
			PintTamano = CDbl(Lector.Rows(J)("Tamano"))
			PIntBorde = CInt(Lector.Rows(J)("Borde"))
			PColorFondo = CType(Lector.Rows(J)("ColorFondo"), System.Drawing.Color)
			PColorTexto = CType(Lector.Rows(J)("ColorTexto"), System.Drawing.Color)
			PColorBorde = CType(Lector.Rows(J)("ColorBorde"), System.Drawing.Color)
			PintRotacion = CByte(Lector.Rows(J)("Rotacion"))
			PintTotal = CByte(Lector.Rows(J)("Total"))
			PStrFormato = Lector.Rows(J)("Formato").ToString
			PBolCrece = CBool(Lector.Rows(J)("Crece"))
			Informe.LlenarArrCampo(PstrCampo, Pintizq, PintArr, PintAnc, PintAlt, PintObj, PintTip, PintAlin, PintTotal, PStrFuente, PintTamano, PBolNeg, PIntBorde, PColorFondo, PColorBorde, PColorTexto, 0, PStrFormato, PBolCrece)
		Next J
	End Sub

	''' <summary>
	''' Muestra un informe simple predeterminado
	''' </summary>
	''' <relation>Informes</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	'''    Cl_VariablesGlobales
	''' </see></remarks>
	Public Sub MostrarInformeSimple()

		Inf.CreateDocument(True)
		frminf = New FrmInforme()
		frminf.PrintControl1.PrintingSystem = Inf.PrintingSystem
		If Cl_VariablesGlobales.ModoHGIPrint = 0 Then

			frminf.GHGIPrint.Enabled = False
			frminf.GHGIPrint.Visible = False
			frminf.BtnHGIPrint.Enabled = False
			frminf.BtnExportarXls.Enabled = False
			frminf.BtnExportarXlsx.Enabled = False
			frminf.BtnExportarPdf.Enabled = False
			frminf.ChkModoExport.Enabled = False

			If Cl_VariablesGlobales.Usuario.ExportaInformes = 0 Then
				frminf.Exportar.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
				frminf.Mail.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
			Else
				frminf.Exportar.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
				frminf.Mail.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
			End If

		Else
			frminf.GExportar.Visible = False
			frminf.GExportar.Enabled = False
			frminf.GImprimir.Enabled = False
			frminf.GImprimir.Visible = False

			Dim ruta_usuario As String = String.Format("{0}\{1}\{2}", Dms.ObtenerCarpeta(Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos", Nothing), Cl_VariablesGlobales.IdNitEmpresa, Cl_VariablesGlobales.Compania, Cl_VariablesGlobales.EmpresaActual, Dms.DmsTipo.Documento, True), Cl_VariablesGlobales.Usuario.Usuario, "Informes")
			General.Directorio.CrearDirectorio(ruta_usuario)
			RutaExp = ruta_usuario & "\" & "Informe-" & LibreriaGlobalHGInet.Funciones.Fecha.GetFecha.Date & ".pdf"

			frminf.GHGIPrint.Enabled = True
			frminf.BtnHGIPrint.Enabled = True
			frminf.BtnExportarXls.Enabled = True
			frminf.BtnExportarXlsx.Enabled = True
			frminf.ChkModoExport.Enabled = True
			frminf.BtnExportarPdf.Enabled = True
			frminf.RutaExp = RutaExp
			frminf.Reporte = Inf.Report
			frminf.Formato = "Informe"

		End If
		frminf.MdiParent = Cl_VariablesGlobales.FormaPpal
		frminf.Show()
	End Sub

	''' <summary>
	''' ???
	''' </summary>
	''' <param name="BolImprimir">True o False</param>
	''' <relation>Informes</relation>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_FuncionesBD
	''' </see></remarks>
	Public Sub MostrarInformeScript(Optional BolImprimir As Boolean = True, Optional PDestino As Integer = 0)

		DesplegarInforme(Inf, PDestino, BolImprimir)







		'CrearScript()

		'Inf.CreateDocument(True)
		'frminf = New FrmInforme()
		'frminf.PrintControl1.PrintingSystem = Inf.PrintingSystem
		'frminf.MdiParent = Cl_VariablesGlobales.FormaPpal
		'frminf.Show()
		''Inf.CreateDocument(True)
		'frminf.Focus()





		''If Cl_FuncionesBD.GetUsuarioCampoByte(Cl_VariablesGlobales.Usuario.Usuario, "ExportarInformes") = 0 Then
		''    frminf.Exportar.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
		''    frminf.Mail.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
		''Else
		''    frminf.Exportar.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
		''    frminf.Mail.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
		''End If






		'frminf.GImprimir.Enabled = BolImprimir
		'If Cl_VariablesGlobales.Usuario.ExportaInformes = 0 Then
		'	frminf.GExportar.Enabled = False
		'Else
		'	frminf.GExportar.Enabled = True
		'End If

	End Sub




	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="destino"></param>
	''' <param name="Mostrardialogo"></param>
	''' <param name="Ndoc"></param>
	''' <param name="ImpLote"></param>
	''' <param name="PTitulo"></param>
	''' <param name="PEnvio"></param>
	''' <param name="POrigenCuenta">1 Terceros, 2 Empleados</param>
	''' <param name="PProceso">Codigo del proceso que llama el envio *=Todos;1=Administrativo;2=Contable;3=Nomina;4CRM</param>
	''' <remarks></remarks>
	Public Sub MostrarInformeScriptOpciones(ByVal destino As Integer, ByVal Mostrardialogo As Boolean, ByVal Ndoc As String, ByVal ImpLote As Boolean, ByVal PTitulo As String, ByVal PCuerpo As String, ByVal PEnvio As Integer, ByVal POrigenCuenta As Byte, ByVal PProceso As String)
		Dim Dt As DataTable = New DataTable()
		Dim EPCuenta As String = ""
		Dim EPDeDir As String = ""
		Dim EPDeNombre As String = ""
		Dim EPPwd As String = ""
		Dim EPSSL As Byte
		Dim EPHostEnvio As String = ""
		Dim EPCC As String = ""
		Dim EPPuerto As Integer

		CrearScript()

		'Dim opc As New DevExpress.XtraPrinting.XlsExportOptions
		'opc.SheetName = "Datos"
		'opc.ShowGridLines = False
		'opc.TextExportMode = TextExportMode.Text









		'Cl_Funciones.IniciarBarrarProgreso("Generando Informe", True, False)


		'frminf = New FrmInforme()
		'frminf.PrintControl1.PrintingSystem = Inf.PrintingSystem

		'If Cl_FuncionesBD.GetUsuarioCampoByte(Cl_VariablesGlobales.Usuario.Usuario, "ExportarInformes") = 0 Then
		'    frminf.Exportar.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
		'    frminf.Mail.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
		'Else
		'    frminf.Exportar.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
		'    frminf.Mail.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
		'End If

		'frminf.MdiParent = forma
		'frminf.Show()



		'Inf.CreateDocument(True)



		Dim RutaExp As String
		Dim currentCursor As Cursor = Cursor.Current
		frminf = New FrmInforme()
		Try
			Cursor.Current = Cursors.WaitCursor
			Select Case destino
				'Vista Previa
				Case 0


					'Dim FrmMuestraInformes As New FrmInforme
					frminf.PrintControl1.PrintingSystem = Inf.PrintingSystem

					If Cl_VariablesGlobales.ModoHGIPrint = 0 Then

						frminf.GHGIPrint.Enabled = False
						frminf.GHGIPrint.Visible = False
						frminf.BtnHGIPrint.Enabled = False
						frminf.BtnExportarXls.Enabled = False
						frminf.BtnExportarXlsx.Enabled = False
						frminf.BtnExportarPdf.Enabled = False
						frminf.ChkModoExport.Enabled = False

						If ImpLote Then
							frminf.GExportar.Visible = False
							frminf.GImprimir.Visible = True
							frminf.GSetup.Visible = True
							frminf.GFondoPagina.Visible = False
						Else
							frminf.GExportar.Visible = True
							frminf.GImprimir.Visible = True
							frminf.GSetup.Visible = True
							frminf.GFondoPagina.Visible = True
						End If

					Else
						frminf.GExportar.Visible = False
						frminf.GExportar.Enabled = False
						frminf.GImprimir.Enabled = False
						frminf.GImprimir.Visible = False

						Dim ruta_usuario As String = String.Format("{0}\{1}\{2}", Dms.ObtenerCarpeta(Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos", Nothing), Cl_VariablesGlobales.IdNitEmpresa, Cl_VariablesGlobales.Compania, Cl_VariablesGlobales.EmpresaActual, Dms.DmsTipo.Documento, True), Cl_VariablesGlobales.Usuario.Usuario, "Informes")
						General.Directorio.CrearDirectorio(ruta_usuario)
						RutaExp = ruta_usuario & "\" & "Informe-" & LibreriaGlobalHGInet.Funciones.Fecha.GetFecha.Date & ".pdf"

						frminf.GHGIPrint.Enabled = True
						frminf.BtnHGIPrint.Enabled = True
						frminf.BtnExportarXls.Enabled = True
						frminf.BtnExportarXlsx.Enabled = True
						frminf.ChkModoExport.Enabled = True
						frminf.BtnExportarPdf.Enabled = True
						frminf.RutaExp = RutaExp
						frminf.Reporte = Inf.Report
						frminf.Formato = "Informe"

					End If

					Dim Dialogo As Boolean = False
					If Dialogo Then
						'FrmMuestraInformes.MinimizeBox = False
						'FrmMuestraInformes.MaximizeBox = False
						frminf.WindowState = FormWindowState.Maximized
						frminf.ShowDialog()
					Else
						frminf.MdiParent = Cl_VariablesGlobales.FormaPpal
						frminf.Show()

					End If
					Inf.CreateDocument(True)


				Case 1
					Inf.Print()


					'Reporte.PrintDialog()
					'Pdf
				Case 2, 3, 4
					RutaExp = Cl_VariablesGlobales.RutaDocumentos & "\Doc" & Ndoc & ".pdf"
					Dim OpcionesPdf As New DevExpress.XtraPrinting.PdfExportOptions
					OpcionesPdf.DocumentOptions.Application = Cl_VariablesGlobales.NombreAplicacion
					OpcionesPdf.DocumentOptions.Author = Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa")
					OpcionesPdf.DocumentOptions.Title = PTitulo
					OpcionesPdf.PasswordSecurityOptions.PermissionsOptions.ChangingPermissions = ChangingPermissions.None
					'OpcionesPdf.PasswordSecurityOptions.PermissionsPassword = "a12"
					'OpcionesPdf.PasswordSecurityOptions.OpenPassword = "a12"
					Inf.ExportToPdf(RutaExp, OpcionesPdf)
					If Mostrardialogo Then
						Cursor.Current = currentCursor
						If Cl_FuncionesForms.MensajeInterrogacion("El documento se exporto exitosamente,Desea Abrir el documento guardado?", False) = DialogResult.Yes Then
							Cl_FuncionesArchivos.AbrirArchivo(RutaExp)
						End If
					End If


					If destino = 3 Then
						Dim PCamposMail As New Cl_VariablesGlobales.CamposMail
						Dt = Cl_FuncionesBD.GetParametrosCorreo(PProceso)
						If Dt.Rows.Count > 0 Then
							EPCuenta = Dt.Rows(0)("StrCuentaEnvio")
							EPDeDir = Dt.Rows(0)("StrMailEnvio")
							EPDeNombre = Dt.Rows(0)("StrMailEnvioNombre")
							Try
								EPPwd = Dt.Rows(0)("StrPwdMailEnvio")
							Catch ex As Exception
							End Try
							EPSSL = Dt.Rows(0)("BitSSlEnvio")
							Try
								EPHostEnvio = Dt.Rows(0)("StrHostEnvio")
							Catch ex As Exception
								EPHostEnvio = Cl_FuncionesBD.GetParametroCiaCampoString("StrUrlPlataformaServicios")
							End Try
							Try
								EPCC = Dt.Rows(0)("StrMailEnvioCCo")
							Catch ex As Exception
								EPCC = ""
							End Try

							EPPuerto = Dt.Rows(0)("IntPuertoEnvio")
						Else
							If Mostrardialogo Then
								'Cl_FuncionesForms.MensajeCritico("No Existe ninguna cuenta de correo configurada para el envió")
							End If


						End If


						With PCamposMail
							.Envio = PEnvio
							.Asunto = OpcionesPdf.DocumentOptions.Title
							.Cuerpo = ""
							Select Case POrigenCuenta
								Case 1
									.Cuenta = Cl_FuncionesBD.GetTerceroCampoString(Ndoc, "StrMail")
									.Cuerpo += "Señores: " & vbCrLf

									.Cuerpo += Cl_FuncionesBD.GetTerceroCampoString(Ndoc, "StrNombre") & vbCrLf
								Case 2
									.Cuenta = Cl_FuncionesBD.GetEmpleadoCampoString(Ndoc, "StrMail")
									If Cl_FuncionesBD.GetEmpleadoCampoInteger(Ndoc, "BolSexo") = 1 Then
										.Cuerpo += "Estimado "
									Else
										.Cuerpo += "Estimada "
									End If
									.Cuerpo += Cl_FuncionesBD.GetEmpleadoCampoString(Ndoc, "StrPNombre") & vbCrLf
							End Select

							.Cuerpo += vbCrLf
							.Cuerpo += vbCrLf
							.Cuerpo += PCuerpo
							'& Cl_VariablesGlobales.FechaInicial & " y " & Cl_VariablesGlobales.FechaFinal & vbCrLf
							.Cuerpo += vbCrLf
							.Cuerpo += vbCrLf
							.Cuerpo += "Cordialmente " & vbCrLf
							.Cuerpo += Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa") & vbCrLf
							ReDim .Adjunto(0)
							.Adjunto(0) = RutaExp
							mail.enviar(PCamposMail, False, True, EPCuenta, EPDeDir, EPDeNombre, EPPwd, EPSSL, EPHostEnvio, EPPuerto, EPCC, "0")
						End With
					End If

					'Imagen
				Case 3
					RutaExp = Cl_VariablesGlobales.RutaTempo & "\Doc" & Ndoc & ".jpeg"
					Inf.ExportToImage(RutaExp)
					If Mostrardialogo Then
						Cursor.Current = currentCursor
						If XtraMessageBox.Show(Cl_VariablesGlobales.FormaPpal, "El documento se exporto exitosamente,Desea Abrir el documento guardado?") = DialogResult.Yes Then
							Cl_FuncionesArchivos.AbrirArchivo(RutaExp)
						End If
					End If

			End Select


			Try

			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try


		Catch ex As Exception

			Cl_Funciones.DesplegarError(ex)
		End Try

		Cl_Funciones.PararBarraProgreso()

		'frminf.PrintControl1.SelectedPageIndex = 3

	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="forma"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Sub MostrarInformeScriptMail(ByVal forma As Form)

		CrearScript()



		'Cl_Funciones.IniciarBarrarProgreso("Generando Informe", True, False)


		frminf = New FrmInforme()
		frminf.PrintControl1.PrintingSystem = Inf.PrintingSystem
		If Cl_VariablesGlobales.Usuario.ExportaInformes = 0 Then
			frminf.Exportar.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
			frminf.Mail.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
		Else
			frminf.Exportar.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
			frminf.Mail.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
		End If
		frminf.MdiParent = forma
		frminf.Show()
		Inf.CreateDocument(True)

		'Inf.StopPageBuilding()
		'Inf.BeginUpdate()


		'Cl_Funciones.PararBarraProgreso()
		'frminf.Show()









	End Sub


	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="forma"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Sub MostrarInformeAnt(ByVal forma As Form)
		Dim informe As New MyReport
		'Dim Informe As New Cl_Informes(Forma)
		'informe.CrearInforme("", "informe")


		informe.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic
		informe.ScriptsSource = "Private Valor as Double" & vbCrLf
		informe.ScriptsSource += "Private Registros As Double = 10" & vbCrLf & vbCrLf
		informe.ScriptsSource += "Private TotalGrupo As Double = 5" & vbCrLf & vbCrLf
		informe.ScriptsSource += "Private Sub CasoImp(ByVal sender As Object, ByVal e As DevExpress.XtraReports.UI.PrintOnPageEventArgs)" & vbCrLf
		informe.ScriptsSource += "    Registros = Convert.ToDouble(Caso.text)" & vbCrLf
		informe.ScriptsSource += "    System.Windows.Forms.MessageBox.Show(Cl_VariablesGlobales.FormaActual,""Script 1"")" & vbCrLf
		informe.ScriptsSource += "    System.Windows.Forms.MessageBox.Show(Registros.ToString(""#,###""))" & vbCrLf
		informe.ScriptsSource += "    Registros = Registros * 3" & vbCrLf
		informe.ScriptsSource += "    Caso.text = (Registros.ToString(""#,###""))" & vbCrLf

		informe.ScriptsSource += "End Sub" & vbCrLf

		informe.ShowPreview()



	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="forma"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Sub MostrarInformeSinCrear(ByVal forma As Form)
		frminf = New FrmInforme()
		frminf.PrintControl1.PrintingSystem = Inf.PrintingSystem
		'Inf.CreateDocument()
		frminf.MdiParent = forma
		frminf.Show()
	End Sub


	''' <summary>
	''' Referencias: MostrarInforme2(que no es usado). Crear informe por defecto
	''' </summary>
	''' <param name="PbytTipo">Tipo</param>
	''' <relation>Informes</relation>
	''' <remarks></remarks>
	Public Sub CrearInforme2(ByVal PbytTipo As Byte)

		If PbytTipo = 1 Or PbytTipo = 18 Then
			Inf = New InformeDocumentosHgi
			Exit Sub
		Else
			Inf = New InformeHgiSinAnexo
			Exit Sub

		End If

	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="forma"></param>
	''' <param name="Inf2"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Sub MostrarInforme2(ByVal forma As Form, ByVal Inf2 As DevExpress.XtraReports.UI.XtraReport)
		Try
			frminf = New FrmInforme()
			frminf.PrintControl1.PrintingSystem = Inf2.PrintingSystem
			frminf.MdiParent = Cl_VariablesGlobales.FormaPpal
			frminf.Show()

			Inf2.CreateDocument()
			'frminf.Parent = Cl_VariablesGlobales.FormaPpal
			'frminf.ShowDialog()
		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' Graba una plantilla
	''' </summary>
	''' <param name="PGrupoReporte">Grupo reporte</param>
	''' <param name="PhInforme">Ph informe</param>
	''' <param name="PCol1">Columna 1</param>
	''' <param name="PAnchoCol1">Ancho columna 1</param>
	''' <param name="PTxt">Texto</param>
	''' <param name="Pchk">???</param>
	''' <param name="PFuenteNom">Fuente</param>
	''' <param name="PFuenteTam">Tamaño</param>
	''' <relation>Informes</relation>
	''' <returns>???</returns>
	''' <remarks><see>
	'''    Cl_VariablesGlobales
	'''    Cl_Funciones
	''' </see></remarks>
	Public Shared Function GrabarPlantilla(ByVal PGrupoReporte As GruposReporte, ByVal PhInforme As HgiInforme, ByVal PCol1() As String, ByVal PAnchoCol1() As Integer, ByVal PTxt() As String, ByVal Pchk() As Integer, ByVal PFuenteNom As String, ByVal PFuenteTam As Single) As Boolean
		Dim Strsql As String
		Dim Pinforme As String
		Dim Pplantilla As String
		Dim PTitulo As String
		Dim PAgrupaSeccion As Byte



		Pinforme = PhInforme.CboInforme.Text
		Pplantilla = PhInforme.CboPlantilla.Text
		PTitulo = PhInforme.Titulo.Text
		PAgrupaSeccion = PhInforme.ChkAgrupaSeccion1.Checked
		If Len(Pplantilla) = 0 Then
			'Cl_FuncionesForms.MensajeCritico( "Plantilla No Valida")

		End If


		Strsql = "Insert into TblPlantillas(Informe,Aplicacion,Usuario,Plantilla)" & vbCrLf
		Strsql += "Select '" & Pinforme & "'" & vbCrLf
		Strsql += "," & Cl_VariablesGlobales.IdAplicativo & vbCrLf
		Strsql += ",'" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
		Strsql += ",'" & Pplantilla & "'" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 0)
		PGrupoReporte.GetParametros()


		Strsql = "Update TblPlantillas" & vbCrLf
		Strsql += "Set Titulo  = '" & PTitulo & "'" & vbCrLf
		Strsql += ",StrFuenteNom  = '" & PFuenteNom & "'" & vbCrLf
		Strsql += ",IntFuenteTam  = " & PFuenteTam & vbCrLf
		Strsql += ",AgrupaSeccion  = " & PAgrupaSeccion & vbCrLf
		Dim j As Integer
		For j = 1 To PGrupoReporte.VItems
			With PGrupoReporte.AGrupoRep(j)
				Strsql += ",Muestra" & j & " = " & CInt(.Muestra) & vbCrLf
				Strsql += ",StrCampo" & j & " = '" & .Campo & "'" & vbCrLf
				Strsql += ",StrTexto" & j & " = '" & .Texto & "'" & vbCrLf
				Strsql += ",IntSp" & j & " = " & CInt(.Sp) & vbCrLf
				Strsql += ",IntRepite" & j & " = " & CInt(.Repite) & vbCrLf
				Strsql += ",IntBorde" & j & " = " & CInt(.Borde) & vbCrLf
				Strsql += ",StrOrden" & j & " = '" & CStr(.OrdenC) & "'" & vbCrLf
				Strsql += ",IntOrden" & j & " = " & CInt(.OrdenAsc) & vbCrLf
				Strsql += ",IntAlto" & j & " = " & CInt(.Alto) & vbCrLf
			End With
		Next j
		For j = 1 To 10
			Strsql += ",StrCol" & j & "  = '" & PCol1(j) & "'" & vbCrLf
			Strsql += ",IntAnchoCol" & j & "  = " & PAnchoCol1(j) & vbCrLf

		Next
		For j = 1 To 6
			Strsql += ",StrTxt" & j & "  = '" & PTxt(j) & "'" & vbCrLf
			Strsql += ",IntChk" & j & "  = " & Pchk(j) & vbCrLf
		Next




		Strsql += "Where Informe = '" & Pinforme & "'" & vbCrLf
		Strsql += "And Plantilla ='" & Pplantilla & "'" & vbCrLf
		Strsql += "And Usuario ='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1)
	End Function

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Pinforme"></param>
	''' <param name="Pplantilla"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Shared Function EliminarPlantilla(ByVal Pinforme As String, ByVal Pplantilla As String) As Boolean
		Dim Strsql As String
		Strsql = "Delete From TblPlantillas" & vbCrLf
		Strsql += "Where Informe ='" & Pinforme & "'" & vbCrLf
		Strsql += "And Aplicacion = " & Cl_VariablesGlobales.IdAplicativo & vbCrLf
		Strsql += "And Plantilla ='" & Pplantilla & "'" & vbCrLf
		Strsql += "And Usuario ='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
		Cl_Funciones.EjecutaInstruccion(Strsql, 1)
	End Function
	Public Shared Function CompartirPlantilla(ByVal Pinforme As String, ByVal Pplantilla As String) As Boolean
		Dim Strsql As String

		Dim StrUsuario As String
		StrUsuario = ""
		Cl_FuncionesForms.CargarTabla("TblUsuarios", StrUsuario, "CARGAR USUARIO")

		If StrUsuario <> "" Then
			Cl_FuncionesBD.BorrarTabla("TblTempo")

			Strsql = "Select * Into TblTempo" & vbCrLf
			Strsql += "From TblPlantillas" & vbCrLf
			Strsql += "Where Informe ='" & Pinforme & "'" & vbCrLf
			Strsql += "And Aplicacion = " & Cl_VariablesGlobales.IdAplicativo & vbCrLf
			Strsql += "And Plantilla ='" & Pplantilla & "'" & vbCrLf
			Strsql += "And Usuario ='" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)

			Strsql = "Update TblTempo" & vbCrLf
			Strsql += "Set Usuario ='" & StrUsuario & "'" & vbCrLf
			Cl_Funciones.EjecutaInstruccion(Strsql, 1)



			Strsql = "Insert into TblPlantillas" & vbCrLf
			Strsql += "Select * from tblTempo"
			If Cl_Funciones.EjecutaInstruccion(Strsql, 0) <> "OK" Then
				Cl_FuncionesForms.MensajeCritico("Usuario ya posee esta Plantilla")
			Else
				'FuncionesForms.MensajeSatisfactorio("Plantilla Cargada")
			End If

			Cl_FuncionesBD.BorrarTabla("TblTempo")
		End If


	End Function

	''' <summary>
	''' Llena una plantilla
	''' </summary>
	''' <param name="Frm">!!!</param>
	''' <param name="PGrupoReporte">Grupo reporte</param>
	''' <param name="PHinforme">Ph informe</param>
	''' <param name="PCol1">Columna 1</param>
	''' <param name="PAnchoCol1">Ancho columna 1</param>
	''' <param name="PTxt">Texto</param>
	''' <param name="PChk">???</param>
	''' <param name="PFuenteNom">Fuente</param>
	''' <param name="PFuenteTam">Tamaño</param>
	''' <relation>Informes</relation>
	''' <remarks><see>
	'''    Cl_FuncionesBD
	'''    Cl_Funciones
	''' </see></remarks>
	Public Shared Sub LlenarPlantilla(ByRef Frm As Form, ByRef PGrupoReporte As GruposReporte, ByRef PHinforme As HgiInforme, ByRef PCol1() As String, ByRef PAnchoCol1() As Integer, ByRef PTxt() As String, ByRef PChk() As Integer, ByRef PFuenteNom As String, ByRef PFuenteTam As Single)
		Dim Pinforme As String
		Dim PPlantilla As String
		Pinforme = PHinforme.CboInforme.Text
		PPlantilla = PHinforme.CboPlantilla.Text



		PHinforme.Titulo.Text = Cl_FuncionesBD.GetPlantillaCampoString(Pinforme, PPlantilla, "Titulo")
		PFuenteNom = Cl_FuncionesBD.GetPlantillaCampoString(Pinforme, PPlantilla, "StrFuenteNom")
		PFuenteTam = Cl_FuncionesBD.GetPlantillaCampoSingle(Pinforme, PPlantilla, "IntFuenteTam")
		PHinforme.ChkAgrupaSeccion1.Checked = Cl_FuncionesBD.GetPlantillaCampoBoolean(Pinforme, PPlantilla, "AgrupaSeccion")
		If Len(PFuenteNom) = 0 Then

			PFuenteNom = Cl_FuncionesBD.GetEmpresaCampoString("StrFuenteNombre")
			PFuenteTam = Cl_FuncionesBD.GetEmpresaCampoSingle("StrFuenteTamano")
		End If
		Dim j As Integer
		Try


			For j = 1 To PGrupoReporte.VItems
				With PGrupoReporte.AGrupoRep(j)
					.Muestra = Cl_FuncionesBD.GetPlantillaCampoBoolean(Pinforme, PPlantilla, "Muestra" & j)
					.Campo = CStr(Cl_FuncionesBD.GetPlantillaCampoString(Pinforme, PPlantilla, "StrCampo" & j))
					.Texto = Cl_FuncionesBD.GetPlantillaCampoString(Pinforme, PPlantilla, "StrTexto" & j)
					.Sp = Cl_FuncionesBD.GetPlantillaCampoBoolean(Pinforme, PPlantilla, "IntSp" & j)
					.Repite = Cl_FuncionesBD.GetPlantillaCampoBoolean(Pinforme, PPlantilla, "IntRepite" & j)
					.Borde = Cl_FuncionesBD.GetPlantillaCampoByte(Pinforme, PPlantilla, "IntBorde" & j)
					.OrdenC = Cl_FuncionesBD.GetPlantillaCampoString(Pinforme, PPlantilla, "StrOrden" & j)
					.OrdenAsc = Cl_FuncionesBD.GetPlantillaCampoBoolean(Pinforme, PPlantilla, "IntOrden" & j)
					.Alto = Cl_FuncionesBD.GetPlantillaCampoInteger(Pinforme, PPlantilla, "IntAlto" & j)
					If .Alto = 0 Then
						.Alto = 15
					End If

				End With



			Next
			For j = 1 To 10
				Try
					PCol1(j) = Cl_FuncionesBD.GetPlantillaCampoString(Pinforme, PPlantilla, "StrCol" & j)
				Catch ex As Exception
					PCol1(j) = ""
				End Try
				Try
					PAnchoCol1(j) = Cl_FuncionesBD.GetPlantillaCampoInteger(Pinforme, PPlantilla, "IntAnchoCol" & j)
				Catch ex As Exception
					PAnchoCol1(j) = 0
				End Try




			Next

			For j = 1 To 6

				Try
					PTxt(j) = Cl_FuncionesBD.GetPlantillaCampoString(Pinforme, PPlantilla, "StrTxt" & j)
				Catch ex As Exception
					PTxt(j) = ""
				End Try

				Try
					PChk(j) = Cl_FuncionesBD.GetPlantillaCampoInteger(Pinforme, PPlantilla, "IntChk" & j)

				Catch ex As Exception
					PChk(j) = 0
				End Try



			Next




		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="Combo"></param>
	''' <param name="PInforme"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Shared Sub CargarPlantillas(ByRef Combo As HgiCombo, ByVal PInforme As String)
		Dim Cmd As New Cl_EjecutarSQL
		Dim Strsql As String
		Dim dt As New DataTable
		Strsql = "Select Plantilla" & vbCrLf
		Strsql += "From TblPlantillas" & vbCrLf
		Strsql += "Where Informe = '" & PInforme & "'" & vbCrLf
		Strsql += "And Aplicacion = " & Cl_VariablesGlobales.IdAplicativo & vbCrLf
		Strsql += "And Usuario = '" & Cl_VariablesGlobales.Usuario.Usuario & "'" & vbCrLf

		dt = Cmd.SelectSqlDataSetOLEDB(Strsql, "TB1").Tables("TB1")
		dt = Cmd.SelectSql(Strsql)
		Cl_Funciones.CargarDatosCombo(Combo, dt)
	End Sub

	''' <summary>
	''' ???
	''' </summary>
	''' <param name="pGrupoReporte">Grupo reporte</param>
	''' <param name="Ptipo">Tipo</param>
	''' <relation>Utilidades</relation>
	''' <returns>Sentencia sql</returns>
	''' <remarks></remarks>
	Public Shared Function SelectGNiveles(ByVal pGrupoReporte As GruposReporte, ByVal Ptipo As Byte) As String

		Dim Strsql As String = ""
		Dim j As Integer
		Select Case Ptipo
			Case 1
				For j = 1 To pGrupoReporte.VItems
					'If pGrupoReporte.AGrupoRep(j).Muestra = pGrupoReporte.AGrupoRep(j).Muestra Then
					With pGrupoReporte.ACampos(j)
						If .StrCampoC <> "" Then
							Strsql += "," & .StrCampoC & " as StrCodigo" & j & vbCrLf
						End If

						If .StrCampoD <> "" Then
							Strsql += "," & .StrCampoD & " as StrDescripcion" & j & vbCrLf
						End If
						If .StrCampo1 <> "" Then
							Strsql += "," & .StrCampo1 & " as StrCampo1" & j & vbCrLf
						End If
						If .StrCampo2 <> "" Then
							Strsql += "," & .StrCampo2 & " as StrCampo2" & j & vbCrLf
						End If
						If .StrCampo3 <> "" Then
							Strsql += "," & .StrCampo3 & " as StrCampo3" & j & vbCrLf
						End If
						If .StrCampo4 <> "" Then
							Strsql += "," & .StrCampo4 & " as StrCampo4" & j & vbCrLf
						End If
						If .StrCampo5 <> "" Then
							Strsql += "," & .StrCampo5 & " as StrCampo5" & j & vbCrLf
						End If
						If .StrCampo6 <> "" Then
							Strsql += "," & .StrCampo6 & " as StrCampo6" & j & vbCrLf
						End If
						If .StrCampo7 <> "" Then
							Strsql += "," & .StrCampo7 & " as StrCampo7" & j & vbCrLf
						End If
						If .StrCampo8 <> "" Then
							Strsql += "," & .StrCampo8 & " as StrCampo8" & j & vbCrLf
						End If
						If .StrCampo9 <> "" Then
							Strsql += "," & .StrCampo9 & " as StrCampo9" & j & vbCrLf
						End If
						If .StrCampo10 <> "" Then
							Strsql += "," & .StrCampo10 & " as StrCampo10" & j & vbCrLf
						End If
						If .StrCampo11 <> "" Then
							Strsql += "," & .StrCampo11 & " as StrCampo11" & j & vbCrLf
						End If
						If .StrCampo12 <> "" Then
							Strsql += "," & .StrCampo12 & " as StrCampo12" & j & vbCrLf
						End If
						If .StrCampo13 <> "" Then
							Strsql += "," & .StrCampo13 & " as StrCampo13" & j & vbCrLf
						End If
						If .StrCampo14 <> "" Then
							Strsql += "," & .StrCampo14 & " as StrCampo14" & j & vbCrLf
						End If
						If .StrCampo15 <> "" Then
							Strsql = Strsql & "," & .StrCampo15 & " as StrCampo15" & j & vbCrLf
						End If
						If .StrCampoO <> "" Then
							Strsql += "," & .StrCampoO & " as StrOrden" & j & vbCrLf
						End If
					End With

					'End If
				Next



			Case 2
				For j = 1 To pGrupoReporte.VItems
					'If pGrupoReporte.AGrupoRep(j).Muestra = pGrupoReporte.AGrupoRep(j).Muestra Then

					With pGrupoReporte.ACampos(j)
						EvaluaTextoGrupo(.StrCampoC, Strsql)

						EvaluaTextoGrupo(.StrCampoD, Strsql)
						EvaluaTextoGrupo(.StrCampo1, Strsql)

						EvaluaTextoGrupo(.StrCampo2, Strsql)
						EvaluaTextoGrupo(.StrCampo3, Strsql)
						EvaluaTextoGrupo(.StrCampo4, Strsql)
						EvaluaTextoGrupo(.StrCampo5, Strsql)
						EvaluaTextoGrupo(.StrCampo6, Strsql)
						EvaluaTextoGrupo(.StrCampo7, Strsql)
						EvaluaTextoGrupo(.StrCampo8, Strsql)
						EvaluaTextoGrupo(.StrCampo9, Strsql)
						EvaluaTextoGrupo(.StrCampo10, Strsql)
						EvaluaTextoGrupo(.StrCampo11, Strsql)
						EvaluaTextoGrupo(.StrCampo12, Strsql)
						EvaluaTextoGrupo(.StrCampo13, Strsql)
						EvaluaTextoGrupo(.StrCampo14, Strsql)
						EvaluaTextoGrupo(.StrCampo15, Strsql)

						EvaluaTextoGrupo(.StrCampoO, Strsql)

					End With

				Next
		End Select

		Return Strsql
	End Function
	Public Shared Function SelectGNivelesDoble(ByVal pGrupoReporte As GruposReporte, ByVal Ptipo As Byte) As String

		Dim Strsql As String = ""
		Dim j As Integer
		Select Case Ptipo
			Case 1
				For j = 1 To pGrupoReporte.VItems
					'If pGrupoReporte.AGrupoRep(j).Muestra = pGrupoReporte.AGrupoRep(j).Muestra Then
					With pGrupoReporte.ACampos(j)
						If .StrCampoDCA <> "" Then
							Strsql += "," & .StrCampoDCA & " as StrCodigo" & j & vbCrLf
						End If

						If .StrCampoDD <> "" Then
							Strsql += "," & .StrCampoDD & " as StrDescripcion" & j & vbCrLf
						End If
						If .StrCampoD1 <> "" Then
							Strsql += "," & .StrCampoD1 & " as StrCampo1" & j & vbCrLf
						End If

					End With

					'End If
				Next



			Case 2
				For j = 1 To pGrupoReporte.VItems
					'If pGrupoReporte.AGrupoRep(j).Muestra = pGrupoReporte.AGrupoRep(j).Muestra Then

					With pGrupoReporte.ACampos(j)
						EvaluaTextoGrupo(.StrCampoDCA, Strsql)

						EvaluaTextoGrupo(.StrCampoDD, Strsql)
						EvaluaTextoGrupo(.StrCampoD1, Strsql)

					End With

				Next
			Case 3
				For j = 1 To pGrupoReporte.VItems
					'If pGrupoReporte.AGrupoRep(j).Muestra = pGrupoReporte.AGrupoRep(j).Muestra Then
					With pGrupoReporte.ACampos(j)
						If .StrCampoDCA <> "" Then
							Strsql += ",StrCodigo" & j & vbCrLf
						End If

						If .StrCampoDD <> "" Then
							Strsql += ",StrDescripcion" & j & vbCrLf
						End If
						If .StrCampoD1 <> "" Then
							Strsql += ",StrCampo1" & j & vbCrLf
						End If

					End With

					'End If
				Next
		End Select

		Return Strsql
	End Function

	''' <summary>
	''' Evalúa texto de grupo
	''' </summary>
	''' <param name="PTexto">Texto</param>
	''' <param name="pStrSql">Sentencia sql</param>
	''' <relation>Utilidades</relation>
	''' <returns>True si la evaluación se realizó exitosamente</returns>
	''' <remarks></remarks>
	Public Shared Function EvaluaTextoGrupo(ByVal PTexto As String, ByRef pStrSql As String) As Boolean
		Dim Evaluar As Boolean
		Evaluar = True
		EvaluaTextoGrupo = True
		If PTexto = "" Then
			Evaluar = False
		End If

		If PTexto = "''" Then
			Evaluar = False
		End If

		If PTexto = "''" Then
			Evaluar = False
		End If

		If PTexto = "'0'" Then
			Evaluar = False
		End If

		If UCase(Left(PTexto, 3)) = "MIN" Then
			Evaluar = False
		End If
		If Evaluar Then
			pStrSql += "," & PTexto & vbCrLf
		Else

		End If

		Return Evaluar
	End Function

	''' <summary>
	''' ???
	''' </summary>
	''' <param name="pGrupoReporte">Grupo reporte</param>
	''' <param name="PResta">Resta</param>
	''' <relation>Utilidades</relation>
	''' <returns>Sentencia sql</returns>
	''' <remarks></remarks>
	Public Shared Function SelectGNiv(ByVal pGrupoReporte As GruposReporte, ByVal PResta As Byte) As String
		Dim Strsql As String = ""
		Dim j As Integer
		For j = 1 To pGrupoReporte.VUltimo - PResta

			If pGrupoReporte.AGrupoRep(j).Muestra = True Then
				With pGrupoReporte.ACampos(j)
					If Len(.StrCampoC) > 0 Then
						Strsql += "," & .StrCampoC & vbCrLf
					End If
					If Len(.StrCampoD) > 0 Then
						Strsql += "," & .StrCampoD & vbCrLf
					End If
					If Len(.StrCampo1) > 0 Then
						Strsql += "," & .StrCampo1 & vbCrLf
					End If
					If Len(.StrCampo2) > 0 Then
						Strsql += "," & .StrCampo2 & vbCrLf
					End If
					If Len(.StrCampo3) > 0 Then
						Strsql += "," & .StrCampo3 & vbCrLf
					End If
					If Len(.StrCampo4) > 0 Then
						Strsql += "," & .StrCampo4 & vbCrLf
					End If
					If Len(.StrCampo5) > 0 Then
						Strsql += "," & .StrCampo5 & vbCrLf
					End If
					If Len(.StrCampo6) > 0 Then
						Strsql += "," & .StrCampo6 & vbCrLf
					End If
					If Len(.StrCampo7) > 0 Then
						Strsql += "," & .StrCampo7 & vbCrLf
					End If
					If Len(.StrCampo8) > 0 Then
						Strsql += "," & .StrCampo8 & vbCrLf
					End If
					If Len(.StrCampo9) > 0 Then
						Strsql += "," & .StrCampo9 & vbCrLf
					End If
					If Len(.StrCampo10) > 0 Then
						Strsql += "," & .StrCampo10 & vbCrLf
					End If
					If Len(.StrCampo11) > 0 Then
						Strsql += "," & .StrCampo11 & vbCrLf
					End If
					If Len(.StrCampo12) > 0 Then
						Strsql += "," & .StrCampo12 & vbCrLf
					End If
					If Len(.StrCampo13) > 0 Then
						Strsql += "," & .StrCampo13 & vbCrLf
					End If
					If Len(.StrCampo14) > 0 Then
						Strsql += "," & .StrCampo14 & vbCrLf
					End If
					If Len(.StrCampo15) > 0 Then
						Strsql += "," & .StrCampo15 & vbCrLf
					End If


				End With
			End If
		Next

		Return Strsql
	End Function

	''' <summary>
	''' Asigna el ancho de un campo
	''' </summary>
	''' <param name="Campo">Campo</param>
	''' <param name="J">Índice</param>
	''' <param name="Ancho">Ancho</param>
	''' <relation>Utilidades</relation>
	''' <remarks></remarks>
	Public Sub SetAnchoCampo(ByRef Campo() As Cl_VariablesGlobales.CamposInf, ByVal J As Integer, ByVal Ancho As Integer)
		Campo(J).Ancho = Ancho
		If J > 1 Then
			Campo(J).Izquierda = Campo(J - 1).Izquierda + Campo(J - 1).Ancho
		Else
			Campo(J).Izquierda = 0
		End If
	End Sub

	''' <summary>
	''' Crea el subreporte para cartera
	''' </summary>
	''' <relation>Informes</relation>
	''' <remarks></remarks>
	Public Sub CrearInformeCartera()
		Inf = New SubInformeCartera
	End Sub

	''' <summary>
	''' Crea un subreporte para detalle documento
	''' </summary>
	''' <relation>Informes</relation>
	''' <remarks></remarks>
	Public Sub CrearInformeDetalleDoc()
		Inf = New SubInformeDetalleDoc
	End Sub

	''' <summary>
	''' !!! Imprime documentos 
	''' </summary>
	''' <param name="SQL1">Sql del encabezado</param>
	''' <param name="SQL2">Sql del detalle del doc</param>
	''' <param name="SQL3">Sel de la Cartera</param>
	''' <param name="Reporte">Reporte ppal</param>
	''' <param name="SubReporteDetalleDoc">SubReporte Detalle Documento</param>
	''' <param name="SubReporteAnexo">Subreporte Anexo</param>
	''' <param name="PFormato">Codigo del formato de la trasancción</param>
	''' <param name="Linea">Lista de productos que se seleccionaron en la grid para imprimir</param>
	''' <relation></relation>

	Public Sub ImprimeDocumentoSubReporte1(ByVal SQL1 As String, ByVal SQL2 As String, ByVal SQL3 As String, ByRef Reporte As InformeDocumentosHgi, ByRef SubReporteDetalleDoc As SubInformeDetalleDoc, ByRef SubReporteAnexo As SubInformeCartera, ByVal ImprimeAnexo As Boolean, ByVal destino As Integer, ByVal Ndoc As String, ByVal PFormato As Integer, ByVal Linea As ArrayList, Optional ByVal PTransaccion As String = "0", Optional ByVal Mostrardialogo As Boolean = True, Optional ByVal PComanda As Boolean = False, Optional ByVal Proceso_FE As Boolean = False, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Cmd As New Cl_EjecutarSQL(1)
		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
		End If

		'[758530] Se agrega para que al imprimir se terminen los procesos del hilo de ensamble
		If Cl_FuncionesBD.GetFormatoCampoInteger(PFormato, "IntTipo") = 20 Then
			Thread.Sleep(10000)
		End If

		Dim parametro As Boolean = True
		Dim DetalleDoc As DataTable = New DataTable()
		Dim DtDetalle As DataTable = New DataTable()
		Dim i As Integer = 0
		Dim k As Integer = 0
		Dim l As Integer = 0
		Dim Cmd1 As New Cl_EjecutarSQL(1)
		If Not IsNothing(obj_variables_globales) Then
			Cmd1.CerrarConexionSQL()
			Cmd1 = New Cl_EjecutarSQL(obj_variables_globales)
		End If

		Dim SqlSQL As String = ""


		'Valida si el formato tiene marcada la casilla Stickers
		parametro = Cl_FuncionesBD.GetFormatoCampoBoolean(PFormato, "IntStickers", obj_variables_globales)


		Try
			Cmd.SelectSqlDataSetVariasTablas(SQL1, "Datos", obj_variables_globales)
			Cmd.SelectSqlDataSetVariasTablas(SQL2, "DetalleDoc", obj_variables_globales)
			If ImprimeAnexo Then
				Cmd.SelectSqlDataSetVariasTablas(SQL3, "Cartera", obj_variables_globales)
			End If
			Reporte.DataSource = Cmd.ds.Tables("Datos")
			Reporte.DataMember = "Datos"

			'Detalle Documento
			Try



				'Proceso para imprimir el detalle del documento segun la cantidad del producto. CASO 360588
				If parametro = True Then
					DetalleDoc = Cmd.ds.Tables("DetalleDoc")

					If DetalleDoc.Rows.Count > 0 Then
						'Valida si seleccionarion productos en la grid.
						If Linea.Count > 0 Then
							For l = 0 To Linea.Count - 1
								Dim Row As DataRow = CType(Linea(l), DataRow)

								Dim productos As String = Row.Item("Producto").ToString()
								Dim ProdSerie As String = "0"
								Try
									ProdSerie = Row.Item("Serie").ToString()
								Catch ex As Exception
									ProdSerie = "0"
								End Try
								For i = 0 To DetalleDoc.Rows.Count - 1
									Dim cantidad As Double = DetalleDoc.Rows(i)("Cantidad")
									'Valida que el producto seleccionado sea igual al de la consulta 
									If productos = DetalleDoc.Rows(i)("Producto") And ProdSerie = DetalleDoc.Rows(i)("Serie") Then
										For k = 0 To cantidad - 1
											SqlSQL = SQL2
											SqlSQL += "and TblDetalleDocumentos.StrProducto='" & DetalleDoc.Rows(i)("Producto") & "'"
											SqlSQL += "and TblDetalleDocumentos.IntId='" & DetalleDoc.Rows(i)("id") & "'"
											Cmd1.SelectSqlDataSetVariasTablas(SqlSQL, "DetalleDoc", obj_variables_globales)
											DtDetalle = Cmd1.ds.Tables("DetalleDoc").Copy()
										Next
										Exit For
									End If
								Next
							Next
						Else
							'No seleccionó registros.
							For i = 0 To DetalleDoc.Rows.Count - 1
								Dim cantidad As Double = DetalleDoc.Rows(i)("Cantidad")

								For k = 0 To cantidad - 1
									SqlSQL = SQL2
									SqlSQL += "and TblDetalleDocumentos.StrProducto='" & DetalleDoc.Rows(i)("Producto") & "'"
									SqlSQL += "and TblDetalleDocumentos.IntId='" & DetalleDoc.Rows(i)("id") & "'"
									Cmd1.SelectSqlDataSetVariasTablas(SqlSQL, "DetalleDoc", obj_variables_globales)
									DtDetalle = Cmd1.ds.Tables("DetalleDoc").Copy()
								Next

							Next
						End If
					End If
					SubReporteDetalleDoc.DataSource = DtDetalle
				Else
					If PComanda = True Then
						SqlSQL = SQL2
						SqlSQL += "and TblDetalleDocumentos.IntImpresion=0"
						Cmd1.SelectSqlDataSetVariasTablas(SqlSQL, "DetalleDoc", obj_variables_globales)
						DtDetalle = Cmd1.ds.Tables("DetalleDoc").Copy()

						SubReporteDetalleDoc.DataSource = DtDetalle
					Else
						SubReporteDetalleDoc.DataSource = Cmd.ds.Tables("DetalleDoc")
					End If

				End If




				Reporte.SubreporteDetalleDoc.ReportSource = SubReporteDetalleDoc
				SubReporteDetalleDoc.DataMember = "DetalleDoc"
				SubReporteDetalleDoc.CreateDocument()

			Catch ex As Exception
				RegistroLog.EscribirLog(ex, MensajeCategoria.Archivos, MensajeTipo.Error, MensajeAccion.creacion, String.Format("ImprimeDocumentoSubReporte1 Detalle el Formato: {0}, Transaccion: {1}, Documento: {2}", PFormato, PTransaccion, Ndoc))
				If Proceso_FE = True Then
					Throw ex
				End If
				Cl_Funciones.DesplegarError(ex)
			End Try

			'Anexo 
			If ImprimeAnexo Then
				Try
					SubReporteAnexo.DataSource = Cmd.ds.Tables("Cartera")
					SubReporteAnexo.DataMember = "Cartera"
					Reporte.SubreporteCartera.ReportSource = SubReporteAnexo
					SubReporteAnexo.CreateDocument()
				Catch ex As Exception
					RegistroLog.EscribirLog(ex, MensajeCategoria.Archivos, MensajeTipo.Error, MensajeAccion.creacion, String.Format("ImprimeDocumentoSubReporte1 Anexo el Formato: {0}, Transaccion: {1}, Documento: {2}", PFormato, PTransaccion, Ndoc))
					If Proceso_FE = True Then
						Throw ex
					End If
					Cl_Funciones.DesplegarError(ex)
				End Try
			End If

			If Cmd.ds.Tables("Datos").Rows.Count > 0 Then

				Try
					Reporte.Watermark.Text = Cmd.ds.Tables(0).Rows(0).Item("MarcaAgua").ToString
				Catch ex As Exception
					RegistroLog.EscribirLog(ex, MensajeCategoria.Archivos, MensajeTipo.Error, MensajeAccion.creacion, String.Format("ImprimeDocumentoSubReporte1 Marca Agua el Formato: {0}, Transaccion: {1}, Documento: {2}", PFormato, PTransaccion, Ndoc))
					Cl_Funciones.DesplegarError(ex)
				End Try

				Reporte.CreateDocument()
				'Valida que el formato sea igual al de la transaccion
				If Cl_FuncionesBD.GetTransaccionCampoLong(PTransaccion, "IntFormatoFactura", obj_variables_globales) = PFormato Then
					DesplegarFormato(CType(Reporte, InformeDocumentosHgi), destino, Mostrardialogo, Ndoc, False, PTransaccion, obj_variables_globales, PFormato)

				Else
					'valida que el destino sea 2 para cuando sea el formato linea que tiene la transaccion y generar el anexo
					If Cl_FuncionesBD.GetCampoTablaString("TblFormatosTransaccion", "IntFormato", "Where StrTransaccion ='" & PTransaccion & "'", obj_variables_globales) = PFormato And destino = 2 Then
						DesplegarFormato(CType(Reporte, InformeDocumentosHgi), destino, Mostrardialogo, Ndoc, False, PTransaccion, obj_variables_globales, PFormato)

					Else
						'cuando es destino 0 le envio el documento en blanco para que no exporte el pdf y solo haga la vista previa
						DesplegarFormato(CType(Reporte, InformeDocumentosHgi), destino, Mostrardialogo, Ndoc, False, PTransaccion, obj_variables_globales, PFormato)
					End If
				End If
			Else

				Cl_FuncionesForms.MensajeAdvertencia("El Documento no tiene datos")

			End If
		Catch ex As Exception
			RegistroLog.EscribirLog(ex, MensajeCategoria.Archivos, MensajeTipo.Error, MensajeAccion.creacion, String.Format("ImprimeDocumentoSubReporte1 el Formato: {0}, Transaccion: {1}, Documento: {2}", PFormato, PTransaccion, Ndoc))
			Throw ex
		End Try
	End Sub

	''' <summary>
	''' !!! Imprime Documentos en lote
	''' </summary>
	''' <param name="SQL1">Sql encabezado</param>
	''' <param name="SQL2">Sql detalle doc</param>
	''' <param name="SQL3">Sql cartera</param>
	''' <param name="Reporte">Reporte ppal</param>
	''' <param name="SubReporteDetalleDoc">subreporte detalle doc</param>
	''' <param name="SubReporteAnexo">subreporte Anexo</param>
	''' <param name="PTransaccion">Transaccion</param>
	''' <param name="PDocInicio">Documento de Inicio</param>
	''' <param name="PDocFinal">Documento Final</param>
	''' <param name="impAnexo">Si imprime Anexo</param> 
	''' <param name="Linea">Lista de productos que se seleccionaron en la grid para imprimir</param>   
	''' <param name="PProceso">Codigo del proceso que llama el envio *=Todos;1=Administrativo;2=Contable;3=Nomina;4CRM</param>
	''' <relation></relation> 
	''' <remarks></remarks>
	Public Sub ImprimeDocumentoLote2SubReportes(ByVal SQL1() As String, ByVal SQL2() As String, ByVal SQL3() As String, ByVal Reporte As InformeDocumentosHgi, ByVal SubReporteDetalleDoc As SubInformeDetalleDoc, ByVal SubReporteAnexo As SubInformeCartera, ByVal PTransaccion As String, ByVal PDocInicio As Long, ByVal PDocFinal As Long, ByVal PFormato As Integer, ByVal PDestino As Integer, ByVal impAnexo As Boolean, ByVal Penvio As Integer, ByVal Linea As ArrayList, ByVal PProceso As String, Optional PNomFacE As Boolean = False, Optional EnvAnexo As Boolean = False, Optional DtDocumentos As DataTable = Nothing)
		Dim ReportePpal As New InformePpal
		'Dim ReportePpal As New InformeDocumentosHgi
		Dim Ndoc As Long
		Dim DocActual As Long
		Dim StrTercero As String
		Dim j As Integer
		Dim l As Integer
		Dim ds As DataSet = Nothing
		Dim parametro As Boolean = True
		Dim DetalleDoc As DataTable = New DataTable()
		Dim DtDetalle As DataTable = New DataTable()
		Dim i As Integer = 0
		Dim k As Integer = 0
		Dim Cmd1 As New Cl_EjecutarSQL(1)
		Dim SqlSQL As String = ""
		Dim noImprime As Boolean
		Dim indicesLlenos As Integer

		'[758530] Se agrega para que al imprimir se terminen los procesos del hilo de ensamble
		If Cl_FuncionesBD.GetFormatoCampoInteger(PFormato, "IntTipo") = 20 Then
			Thread.Sleep(10000)
		End If

		EnviarAnexo = EnvAnexo
		'Valida si el formato tiene marcada la casilla Stickers
		parametro = Cl_FuncionesBD.GetFormatoCampoBoolean(PFormato, "IntStickers")
		'Se agrega en la version 18 de devexpress para poder solucionar el inconveniente con las X en los reportes
		Dim Pformato1 As Byte() = Cl_FuncionesBD.GetFormatoCampoArrByte(PFormato, "ByteFormato")

		Try
			Select Case PDestino
				Case 2
					Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Documentos ... " & vbCrLf
				Case 3, 4
					Dim Strsql As String
					Strsql = "select Distinct Tercero,Nombre,Mail from (" & SqlTerDocumentos(PTransaccion, PDocInicio, PDocFinal) & ") T"
					Cl_FuncionesBD.ValidaEmail(Strsql, 1)
					Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Mensajes ... " & vbCrLf
			End Select
			Cl_Funciones.IniciarBarrarProgreso(Cl_VariablesGlobales.BarraProgresoMensaje1, True, False)

			'DtDocumentos esta en nothing cuando se esta imprimiendo desde el documento
			If IsNothing(DtDocumentos) Then
				Ndoc = PDocFinal - PDocInicio + 1
			Else
				Ndoc = DtDocumentos.Rows.Count
			End If
			DocActual = PDocInicio
			ReportePpal.CreateDocument(False)

			'Se recorre el arreglo para buscar las posiciones que no estan vacias
			For j = 0 To CInt(Ndoc) - 1
				If SQL1(j) <> Nothing Then
					indicesLlenos += 1
				End If
			Next


			For j = 0 To CInt(Ndoc) - 1
				Try
					If Not IsNothing(DtDocumentos) Then
						DocActual = DtDocumentos.Rows(j)("Documento")
					End If

					ds = New DataSet
					' Si esta posicion esta vacia, se pasa a la siguiente iteracion del ciclo y se continua con el siguiente documento
					If SQL1(j) = Nothing Then
						DocActual += 1
						'Se valida si el arreglo tiene todas la posciones vacias para no imprimir
						If indicesLlenos = 0 Then
							noImprime = True
						End If
						Continue For
					End If

					ds = ObtenerFuenteDatosDocumentos(SQL1(CInt(j)), SQL2(CInt(j)), SQL3(CInt(j)), impAnexo)
					If ds.Tables(0).Rows.Count > 0 Then
						'Datos del primer reporte

						'Se agrega en la version 18 de devexpress para poder solucionar el inconveniente con las X en los reportes
						Reporte = New InformeDocumentosHgi()
						Reporte.CreateDocument()
						Dim Pstrem1 As New MemoryStream(Pformato1)
						Reporte.LoadLayout(Pstrem1)
						'Se agrega en la version 18 de devexpress para poder solucionar el inconveniente con las X en los reportes

						Reporte.DataSource = ds.Tables("Datos")
						Reporte.DataMember = "Datos"

						'DetalleDoc del subreporte
						SubReporteDetalleDoc.DataSource = Nothing

						'Proceso para imprimir el detalle del documento segun la cantidad del producto. CASO 360588
						If parametro = True Then
							DetalleDoc = ds.Tables("DetalleDoc")
							If DetalleDoc.Rows.Count > 0 Then
								If Linea.Count > 0 Then
									For l = 0 To Linea.Count - 1
										Dim Row As DataRow = CType(Linea(l), DataRow)

										Dim productos As String = Row.Item("Producto").ToString()
										Dim ProdSerie As String = "0"
										Try
											ProdSerie = Row.Item("Serie").ToString()
										Catch ex As Exception
											ProdSerie = "0"
										End Try

										For i = 0 To DetalleDoc.Rows.Count - 1
											Dim cantidad As Double = DetalleDoc.Rows(i)("Cantidad")
											'Valida que el producto seleccionado sea igual al de la consulta 
											If productos = DetalleDoc.Rows(i)("Producto") And ProdSerie = DetalleDoc.Rows(i)("Serie") Then
												For k = 0 To cantidad - 1
													SqlSQL = SQL2(CInt(j))
													SqlSQL += "And TblDetalleDocumentos.StrProducto='" & DetalleDoc.Rows(i)("Producto") & "'"
													SqlSQL += "and TblDetalleDocumentos.IntId='" & DetalleDoc.Rows(i)("id") & "'"
													Cmd1.SelectSqlDataSetVariasTablas(SqlSQL, "DetalleDoc")
													DtDetalle = Cmd1.ds.Tables("DetalleDoc").Copy()
												Next
												Exit For
											End If
										Next
									Next
								Else
									'No seleccionó registros.
									For i = 0 To DetalleDoc.Rows.Count - 1
										Dim cantidad As Double = DetalleDoc.Rows(i)("Cantidad")

										For k = 0 To cantidad - 1
											SqlSQL = SQL2(CInt(j))
											SqlSQL += "and TblDetalleDocumentos.StrProducto='" & DetalleDoc.Rows(i)("Producto") & "'"
											SqlSQL += "and TblDetalleDocumentos.IntId='" & DetalleDoc.Rows(i)("id") & "'"
											Cmd1.SelectSqlDataSetVariasTablas(SqlSQL, "DetalleDoc")
											DtDetalle = Cmd1.ds.Tables("DetalleDoc").Copy()
										Next

									Next
								End If
							End If
							SubReporteDetalleDoc.DataSource = DtDetalle
						Else
							SubReporteDetalleDoc.DataSource = ds.Tables("DetalleDoc")
						End If



						SubReporteDetalleDoc.DataMember = "DetalleDoc"
						SubReporteDetalleDoc.CreateDocument()

						If impAnexo Then
							'Cartera del subreporte
							SubReporteAnexo.DataSource = ds.Tables("Cartera")
							SubReporteAnexo.DataMember = "Cartera"
							Reporte.SubreporteCartera.ReportSource = SubReporteAnexo
							SubReporteAnexo.CreateDocument()




						End If

						Reporte.SubreporteDetalleDoc.ReportSource = Nothing
						Reporte.SubreporteDetalleDoc.ReportSource = SubReporteDetalleDoc
						Try
							Reporte.Watermark.Text = ds.Tables(0).Rows(0).Item("MarcaAgua").ToString
						Catch ex As Exception
						End Try
						Reporte.CreateDocument(False)

						Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Documento ... " & vbCrLf & "Nro " & DocActual
						'Reporte.Watermark.ImageViewMode = DevExpress.XtraPrinting.Drawing.ImageViewMode.Stretch
						'DesplegarInforme(Reporte, destino, False, DocActual, pRuta)
						If PDestino <> 0 Then

							'DesplegarFormato(Reporte, destino, False, DocActual, False)
							StrTercero = Cl_FuncionesBD.GetDocumentoCampoString(PTransaccion, DocActual, "StrTercero")
							DesplegarFormatoLote(Reporte, PFormato, PDestino, False, True, Penvio, StrTercero, PTransaccion, DocActual, PProceso, PNomFacE)
						Else
							'ReportePpal.Pages.AddRange(Reporte.Pages)

							ReportePpal.PrintingSystem.Pages.AddRange(Reporte.PrintingSystem.Pages)
							ReportePpal.Report.Borders = Reporte.Report.Borders
							ReportePpal.TextAlignment = TextAlignment.BottomLeft


							ReportePpal.PrintingSystem.ContinuousPageNumbering = True
						End If
						DocActual += 1

					End If
				Catch ex As Exception

				End Try
			Next

			'Cuando no se va imprimir ningun documento del lote, termina la ejecucion del metodo
			If noImprime = True Then
				Cl_Funciones.PararBarraProgreso()
				Exit Sub
			End If

			'Si no separa los doc
			If PDestino = 0 Then
				If ReportePpal.Pages.Count > 0 Then
					Dim pwm As New PageWatermark()
					pwm = Reporte.Watermark

					For j = 0 To ReportePpal.Pages.Count - 1
						ReportePpal.Pages(j).AssignWatermark(pwm)
					Next
					ReportePpal.Report.Borders = Reporte.Report.Borders

					Cl_Funciones.PararBarraProgreso()


					If PDocInicio <> PDocFinal Then
						DesplegarFormato(CType(ReportePpal, XtraReport), PDestino, False, PFormato & "-" & PDocInicio & "-" & PDocFinal, True, PTransaccion, Nothing, PFormato)
					Else
						DesplegarFormato(CType(ReportePpal, XtraReport), PDestino, False, CStr(PFormato & "-" & PDocInicio), False, PTransaccion, Nothing, PFormato)

					End If

				Else
					MessageBox.Show(Cl_VariablesGlobales.FormaPpal, "El Documento no tiene datos", "HgiNet", MessageBoxButtons.OK, MessageBoxIcon.Warning)
					Exit Sub
				End If
			End If
			Cl_Funciones.PararBarraProgreso()

		Catch ex As Exception
			Cl_Funciones.DesplegarError(ex)
		End Try
	End Sub

	''' <summary>
	''' !!! Procedimiento que imprime pagos y causaciones
	''' </summary>
	''' <param name="SQL1"></param>
	''' <param name="Reporte"></param>
	''' <param name="destino"></param>
	''' <param name="Ndoc"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Sub ImprimeDocumentoPagoSubReporte(ByVal SQL1 As String, ByVal SQL3 As String, ByRef Reporte As InformeDocumentosHgi, ByRef SubReporteAnexo As SubInformeCartera, ByVal ImprimeAnexo As Boolean, ByVal destino As Integer, ByVal Ndoc As String, ByVal PTransaccion As String, Optional ByVal Mostrardialogo As Boolean = True, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing, Optional ByVal Formato As String = "0")
		Dim Cmd As New Cl_EjecutarSQL(1)

		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo

		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
			IdAplicativo = obj_variables_globales.IdAplicativo
		End If

		Try
			Cmd.SelectSqlDataSetVariasTablas(SQL1, "Datos", obj_variables_globales)
			Reporte.DataSource = Cmd.ds.Tables("Datos")
			Reporte.DataMember = "Datos"

			If ImprimeAnexo Then
				Cmd.SelectSqlDataSetVariasTablas(SQL3, "Cartera", obj_variables_globales)
			End If

			'Anexo 
			If ImprimeAnexo Then
				Try
					SubReporteAnexo.DataSource = Cmd.ds.Tables("Cartera")
					SubReporteAnexo.DataMember = "Cartera"
					Reporte.SubreporteCartera.ReportSource = SubReporteAnexo

					SubReporteAnexo.CreateDocument()
				Catch ex As Exception
				End Try
			End If

			If Cmd.ds.Tables("Datos").Rows.Count > 0 Then
				Try
					Reporte.Watermark.Text = Cmd.ds.Tables(0).Rows(0).Item("MarcaAgua").ToString
				Catch ex As Exception
				End Try
				Reporte.CreateDocument()
				DesplegarFormato(Reporte, destino, Mostrardialogo, Ndoc, False, PTransaccion, obj_variables_globales, Formato)
			Else
				'Cl_FuncionesForms.MensajeAdvertencia("El Documento no tiene datos")
				Throw New ApplicationException("El Documento no tiene datos")
			End If
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	''' <summary>
	''' !!! Imprime Pagos en lote
	''' </summary>
	''' <param name="SQL1">Sql encabezado</param>
	''' <param name="Reporte">Reporte ppal</param>
	''' <param name="DocInicio">Documento de Inicio</param>
	''' <param name="DocFinal">Documento Final</param>
	''' <param name="destino">destino de impresion</param>    
	''' <param name="SeparaDoc">Si sepra los docuemtnos o los une</param>   
	''' <param name="PProceso">Codigo del proceso que llama el envio *=Todos;1=Administrativo;2=Contable;3=Nomina;4CRM</param> 
	''' <relation></relation>
	''' <remarks></remarks>
	Public Sub ImprimePagosLote(ByVal SQL1() As String, ByRef Reporte As InformeDocumentosHgi, ByVal PTr As String, ByVal DocInicio As Integer, ByVal DocFinal As Integer, ByVal destino As Integer, ByVal SeparaDoc As Boolean, ByVal SolicitarImp As Boolean, ByVal PIntFormato As Integer, ByVal PProceso As String, Optional EnvAnexo As Boolean = False)
		Dim ReportePpal As New InformePpal
		Dim Ndoc As Integer
		Dim DocActual As Integer
		Dim j As Integer
		Dim ds As DataSet = Nothing

		EnviarAnexo = EnvAnexo
		Try
			Ndoc = DocFinal - DocInicio + 1
			DocActual = DocInicio
			ReportePpal.CreateDocument(False)

			Dim Pformato1 As Byte() = Cl_FuncionesBD.GetFormatoCampoArrByte(PIntFormato, "ByteFormato")

			For j = 0 To Ndoc - 1
				ds = New DataSet
				ds = ObtenerFuenteDatosPagos(SQL1(j))
				If ds.Tables(0).Rows.Count > 0 Then
					'Datos del primer reporte
					'Se agrega en la version 18 de devexpress para poder solucionar el inconveniente con las X en los reportes
					Reporte = New InformeDocumentosHgi
					Reporte.CreateDocument()
					Dim Pstrem1 As New MemoryStream(Pformato1)
					Reporte.LoadLayout(Pstrem1)
					'Se agrega en la version 18 de devexpress para poder solucionar el inconveniente con las X en los reportes

					Reporte.DataSource = Nothing
					Reporte.DataSource = ds.Tables("Datos")
					Reporte.DataMember = "Datos"
					Try
						Reporte.Watermark.Text = ds.Tables(0).Rows(0).Item("MarcaAgua").ToString
					Catch ex As Exception
					End Try
					Reporte.CreateDocument(False)

					Cl_VariablesGlobales.BarraProgresoMensaje1 = " ... Generando Documento ... " & vbCrLf & "Nro " & DocActual

					If destino <> 0 Then
						DesplegarFormatoLote(Reporte, PIntFormato, destino, False, True, 0, Cl_FuncionesBD.GetDocPagosTercero(PTr, CStr(DocActual)), PTr, CStr(DocActual), PProceso)
						'DesplegarFormatoLote(Reporte, "", destino, False, CStr(DocActual), False, PTr, "0")
					Else
						ReportePpal.Pages.AddRange(Reporte.Pages)
						ReportePpal.PrintingSystem.ContinuousPageNumbering = True
						ReportePpal.TextAlignment = TextAlignment.MiddleLeft
					End If
					Cl_FuncionesBD.SetDocPagoCampoInteger(PTr, DocActual, "Impresiones", Cl_FuncionesBD.GetDocPagosCampoInteger(PTr, DocActual, "Impresiones") + 1)

				End If
				DocActual += 1
			Next

			'Si no separa los doc
			If destino = 0 Then
				If ReportePpal.Pages.Count > 0 Then
					Dim pwm1 As New PageWatermark()
					pwm1 = Reporte.Watermark

					For j = 0 To ReportePpal.Pages.Count - 1
						ReportePpal.Pages(j).AssignWatermark(pwm1)
					Next

					If DocInicio <> DocFinal Then
						DesplegarFormato(ReportePpal, destino, False, DocInicio & "-" & DocFinal, True, PTr, Nothing, PIntFormato)
					Else
						DesplegarFormato(ReportePpal, destino, False, DocInicio, False, PTr, Nothing, PIntFormato)
					End If

				Else
					Cl_FuncionesForms.MensajeAdvertencia("El Documento no tiene datos")
					Exit Sub
				End If
			End If
			Cl_Funciones.PararBarraProgreso()
			If Not destino = 0 Then
				Cl_FuncionesForms.MensajeSatisfactorio("La impresión en lote se generó satisfactoriamente")
			End If
		Catch ex As Exception
			Throw ex
		End Try

	End Sub

	''' <summary>
	''' Muestra el informe sin detalle 
	''' </summary>
	''' <param name="PFormato">Formato</param>
	''' <param name="SQL1">consutal Sql</param>
	''' <param name="Reporte">Reporte</param>
	''' <param name="PMail">Mail</param>
	''' <param name="PEnvio">Envio</param>
	''' <param name="PDestino">Destino</param>
	''' <param name="Empleado">Empleado</param>
	''' <param name="PProceso">Codigo del proceso que llama el envio *=Todos;1=Administrativo;2=Contable;3=Nomina;4CRM</param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Sub ImprimeDocumentoSinSubReporte(PFormato As Integer, ByVal SQL1 As String, ByRef Reporte As XtraReport, ByVal PMail As Boolean, ByVal PEnvio As Integer, ByVal PDestino As Integer, ByVal Empleado As String, ByVal PProceso As String)
		Dim Cmd As New Cl_EjecutarSQL(1)


		Try
			Cmd.SelectSqlDataSetVariasTablas(SQL1, "Datos")
			Reporte.DataSource = Cmd.ds.Tables("Datos")
			Reporte.DataMember = "Datos"

			If Cmd.ds.Tables("Datos").Rows.Count > 0 Then
				Try
					Reporte.Watermark.Text = Cmd.ds.Tables(0).Rows(0).Item("MarcaAgua").ToString
				Catch ex As Exception
				End Try
				Reporte.CreateDocument()

				If PMail Then
					DesplegarFormatoLote(Reporte, PFormato, PDestino, False, True, PEnvio, Empleado, "", 0, PProceso)
				Else
					DesplegarFormato(Reporte, PDestino, True, Empleado, False, "0", Nothing, PFormato)
				End If

			Else
				Cl_FuncionesForms.MensajeAdvertencia("El Documento no tiene datos")
			End If
		Catch ex As Exception
			Throw ex
		End Try
	End Sub
	''' <summary>
	''' Impresión de documentos que seran enviados por correo electronico.
	''' </summary>
	''' <param name="PFormato">Formato de Impresión</param>
	''' <param name="SQL1">Consulta Encabezado</param>
	''' <param name="SQL2">Consulta Detalle</param>
	''' <param name="SQL3">Consita Anexo</param>
	''' <param name="Reporte">Reporte</param>
	''' <param name="PEnvio">Envio</param>
	''' <param name="PDestino">Destino 4=correo electronico</param>
	''' <param name="Tercero">Tercero</param>
	''' <param name="Transaccion">Transacción</param>
	''' <param name="Documento">Documento</param>
	''' <remarks></remarks>
	Public Sub ImprimeDocumentoParaEnvio(PFormato As Integer, ByVal SQL1 As String, ByVal SQL2 As String, ByVal SQL3 As String, ByRef Reporte As InformeDocumentosHgi, ByRef SubReporteDetalleDoc As SubInformeDetalleDoc, ByRef SubReporteAnexo As SubInformeCartera, ByVal PEnvio As Integer, ByVal PDestino As Integer, ByVal Tercero As String, ByVal Transaccion As String, ByVal Documento As Integer, Optional ByVal PstrCorreoDestino As String = "", Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Cmd As New Cl_EjecutarSQL(1)
		If Not IsNothing(obj_variables_globales) Then
			Cmd.CerrarConexionSQL()
			Cmd = New Cl_EjecutarSQL(obj_variables_globales)
		End If

		Try
			Cmd.SelectSqlDataSetVariasTablas(SQL1, "Datos", obj_variables_globales)
			Cmd.SelectSqlDataSetVariasTablas(SQL2, "DetalleDoc", obj_variables_globales)
			Cmd.SelectSqlDataSetVariasTablas(SQL3, "Cartera", obj_variables_globales)
			Reporte.DataSource = Cmd.ds.Tables("Datos")
			Reporte.DataMember = "Datos"

			'Detalle Documento
			Try
				SubReporteDetalleDoc.DataSource = Cmd.ds.Tables("DetalleDoc")
				Reporte.SubreporteDetalleDoc.ReportSource = SubReporteDetalleDoc
				SubReporteDetalleDoc.DataMember = "DetalleDoc"
				SubReporteDetalleDoc.CreateDocument()

			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try

			'Anexo 
			Try
				SubReporteAnexo.DataSource = Cmd.ds.Tables("Cartera")
				SubReporteAnexo.DataMember = "Cartera"
				Reporte.SubreporteCartera.ReportSource = SubReporteAnexo
				SubReporteAnexo.CreateDocument()
			Catch ex As Exception
				Cl_Funciones.DesplegarError(ex)
			End Try


			If Cmd.ds.Tables("Datos").Rows.Count > 0 Then
				Try
					Reporte.Watermark.Text = Cmd.ds.Tables(0).Rows(0).Item("MarcaAgua").ToString
				Catch ex As Exception
				End Try
				Reporte.CreateDocument()

				DesplegarFormatoLote(Reporte, PFormato, PDestino, False, True, PEnvio, Tercero, Transaccion, Documento, "1", False, PstrCorreoDestino, obj_variables_globales)

			Else
				Cl_FuncionesForms.MensajeAdvertencia("El Documento no tiene datos")
			End If
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="SQL1"></param>
	''' <param name="Reporte"></param>
	''' <param name="destino"></param>
	''' <param name="Caso"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Sub ImprimeCaso(ByVal SQL1 As String, ByRef Reporte As XtraReport, ByVal destino As Integer, ByVal Caso As Long, ByVal PIntFormato As Integer)
		Dim Cmd As New Cl_EjecutarSQL(1)
		Try
			Cmd.SelectSqlDataSetVariasTablas(SQL1, "Datos")
			Reporte.DataSource = Cmd.ds.Tables("Datos")
			Reporte.DataMember = "Datos"
			If Cmd.ds.Tables("Datos").Rows.Count > 0 Then
				Try
					Reporte.Watermark.Text = Cmd.ds.Tables(0).Rows(0).Item("MarcaAgua").ToString
				Catch ex As Exception
				End Try
				Reporte.CreateDocument()
				DesplegarFormato(Reporte, destino, True, CStr(Caso), False, "0")
			Else
				Cl_FuncionesForms.MensajeAdvertencia("El Documento no tiene datos")
			End If
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="SQL1"></param>
	''' <param name="Reporte"></param>
	''' <param name="destino"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Sub ImprimeDato(ByVal SQL1 As String, ByRef Reporte As XtraReport, ByVal destino As Integer, ByVal PIntFormato As Integer)
		Dim Cmd As New Cl_EjecutarSQL(1)
		Try
			Cmd.SelectSqlDataSetVariasTablas(SQL1, "Datos")
			Reporte.DataSource = Cmd.ds.Tables("Datos")
			Reporte.DataMember = "Datos"

			If Cmd.ds.Tables("Datos").Rows.Count > 0 Then
				Try
					Reporte.Watermark.Text = Cmd.ds.Tables(0).Rows(0).Item("MarcaAgua").ToString
				Catch ex As Exception
				End Try
				Reporte.CreateDocument()
				DesplegarFormato(Reporte, destino, True, CStr(0), False, "0", Nothing, PIntFormato)


			Else
				Cl_FuncionesForms.MensajeAdvertencia("El Documento no tiene datos")
			End If
		Catch ex As Exception
			Throw ex
		End Try
	End Sub

	''' <summary>
	''' !!! Despliega un informe al destino especificado
	''' </summary>
	''' <param name="destino">0=vista previa 1=impresión directa 2=Pdf 3=imagen</param>
	''' <param name="Reporte">Reporte</param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Sub DesplegarFormato(ByRef Reporte As XtraReport, ByVal destino As Integer, ByVal Mostrardialogo As Boolean, ByVal Ndoc As String, ByVal ImpLote As Boolean, ByVal PTransaccion As String, Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing, Optional ByVal Formato As String = "0")
		'Public Sub DesplegarFormato(ByRef Reporte As InformeDocumentosHgi, ByVal destino As Integer, ByVal Mostrardialogo As Boolean, ByVal Ndoc As String, ByVal ImpLote As Boolean)

		'Validacion Happgi
		Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
		Dim IdNitEmpresa As String = Cl_VariablesGlobales.IdNitEmpresa
		Dim Compania As Integer = Cl_VariablesGlobales.Compania
		Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
		Dim ModoControlSerial As Integer = Cl_VariablesGlobales.ModoControlSerial
		Dim ModoHGIPrint As Integer = Cl_VariablesGlobales.ModoHGIPrint
		Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario
		Dim ExportarAlImprimir As Boolean = Cl_VariablesGlobales.ExportarAlImprimir
		If Not IsNothing(obj_variables_globales) Then
			EmpresaActual = obj_variables_globales.EmpresaActual
			IdNitEmpresa = obj_variables_globales.IdNitEmpresa
			Compania = obj_variables_globales.Compania
			IdAplicativo = obj_variables_globales.IdAplicativo
			ModoControlSerial = obj_variables_globales.ModoControlSerial
			ModoHGIPrint = obj_variables_globales.ModoHGIPrint
			Usuario = obj_variables_globales.Usuario.Usuario
			ExportarAlImprimir = obj_variables_globales.ExportarAlImprimir
		End If

		Dim currentCursor As Cursor = Cursor.Current

		Try
			Cursor.Current = Cursors.WaitCursor

			'Reporte.Watermark.Text = "DOCUMENTO ANULADO"
			'Reporte.Watermark.TextDirection = DirectionMode.ForwardDiagonal
			'Reporte.Watermark.Font = New Font(Reporte.Watermark.Font.FontFamily, 40)
			'Reporte.Watermark.ForeColor = Color.Red
			'Reporte.Watermark.ImageTransparency = 150
			'Reporte.Watermark.TextTransparency = 150
			'Reporte.Watermark.ShowBehind = True
			'Reporte.Watermark.PageRange = "1,3-5"

			Select Case destino
				'Vista Previa
				Case 0

					Dim FrmMuestraInformes As New FrmInforme
					FrmMuestraInformes.PrintControl1.PrintingSystem = Reporte.PrintingSystem
					'Dim ps As PrintingSystemBase = Reporte.PrintingSystem
					'ps.SetCommandVisibility()

					'FrmMuestraInformes.PrintControl1.PrintingSystem.SetCommandVisibility(New PrintingSystemCommand() {PrintingSystemCommand.ExportCsv, _
					'PrintingSystemCommand.ExportTxt}, CommandVisibility.All)


					'FrmMuestraInformes.PrintControl1.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.ExportPdf, CommandVisibility.None)
					FrmMuestraInformes.PrintControl1.PrintingSystem.SetCommandVisibility({PrintingSystemCommand.ExportCsv, PrintingSystemCommand.ExportTxt, PrintingSystemCommand.ExportGraphic, PrintingSystemCommand.ExportHtm, PrintingSystemCommand.ExportMht, PrintingSystemCommand.SendMht, PrintingSystemCommand.SendRtf, PrintingSystemCommand.SendXls, PrintingSystemCommand.SendXlsx, PrintingSystemCommand.SendCsv, PrintingSystemCommand.SendTxt, PrintingSystemCommand.SendGraphic}, CommandVisibility.None)
					FrmMuestraInformes.PrintControl1.PrintingSystem.SetCommandVisibility({PrintingSystemCommand.ExportPdf, PrintingSystemCommand.SendPdf, PrintingSystemCommand.ExportRtf, PrintingSystemCommand.ExportXlsx}, CommandVisibility.All)

					If ModoHGIPrint = 0 Then

						'Cuando no sea Cloud la Opcion de HGIPrint no se debe mostrar 
						FrmMuestraInformes.GHGIPrint.Enabled = False
						FrmMuestraInformes.GHGIPrint.Visible = False
						FrmMuestraInformes.BtnHGIPrint.Enabled = False
						FrmMuestraInformes.BtnExportarXls.Enabled = False
						FrmMuestraInformes.BtnExportarXlsx.Enabled = False
						FrmMuestraInformes.ChkModoExport.Enabled = False

						If ImpLote Then
							FrmMuestraInformes.GExportar.Visible = False
							FrmMuestraInformes.GImprimir.Visible = True
							FrmMuestraInformes.GSetup.Visible = True
							FrmMuestraInformes.GFondoPagina.Visible = False
						Else
							FrmMuestraInformes.GExportar.Visible = True
							FrmMuestraInformes.GImprimir.Visible = True
							FrmMuestraInformes.GSetup.Visible = True
							FrmMuestraInformes.GFondoPagina.Visible = True

							'FrmMuestraInformes.GExportar.Visible = False
							'FrmMuestraInformes.ExpPdf.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
							'FrmMuestraInformes.ExpPdf.Enabled = False
							'FrmMuestraInformes.ExpHTML.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
							'FrmMuestraInformes.ExpHTML.Enabled = False
							'FrmMuestraInformes.ExpHTML = Nothing
							'FrmMuestraInformes.ExpPdf = Nothing
							'FrmMuestraInformes.set()


						End If

					Else
						FrmMuestraInformes.GExportar.Visible = False
						FrmMuestraInformes.GExportar.Enabled = False
						FrmMuestraInformes.GImprimir.Enabled = False
						FrmMuestraInformes.GImprimir.Visible = False

						Dim ruta_usuario As String = String.Format("{0}\{1}\{2}", Dms.ObtenerCarpeta(Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos", obj_variables_globales), IdNitEmpresa, Compania, EmpresaActual, Dms.DmsTipo.Documento, True), Usuario, Formato)
						General.Directorio.CrearDirectorio(ruta_usuario)
						If String.IsNullOrWhiteSpace(Ndoc) Then
							' Initialize the random-number generator.
							Randomize()
							' Generate random value between 1 and 100.
							Dim val_random As Integer = CInt(Int((100 * Rnd()) + 1))
							Ndoc = val_random
						End If
						RutaExp = ruta_usuario & "\" & PTransaccion & "-" & Ndoc & ".pdf"
						FrmMuestraInformes.GHGIPrint.Enabled = True
						FrmMuestraInformes.BtnHGIPrint.Enabled = True
						FrmMuestraInformes.BtnExportarXls.Enabled = True
						FrmMuestraInformes.BtnExportarXlsx.Enabled = True
						FrmMuestraInformes.ChkModoExport.Enabled = True
						FrmMuestraInformes.BtnExportarPdf.Enabled = True
						FrmMuestraInformes.RutaExp = RutaExp
						FrmMuestraInformes.Reporte = Reporte
						FrmMuestraInformes.Formato = Formato

					End If

					Dim Dialogo As Boolean = False
					If Dialogo Then
						'FrmMuestraInformes.MinimizeBox = False
						'FrmMuestraInformes.MaximizeBox = False
						FrmMuestraInformes.WindowState = FormWindowState.Maximized
						FrmMuestraInformes.ShowDialog()
					Else
						FrmMuestraInformes.MdiParent = Cl_VariablesGlobales.FormaPpal
						FrmMuestraInformes.Show()

					End If

				Case 1
					If ModoHGIPrint = 0 Then
						Reporte.Print()
					Else
						Dim ruta_usuario As String = String.Format("{0}\{1}\{2}", Dms.ObtenerCarpeta(Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos", obj_variables_globales), IdNitEmpresa, Compania, EmpresaActual, Dms.DmsTipo.Documento, True), Usuario, Formato)
						General.Directorio.CrearDirectorio(ruta_usuario)

						' Initialize the random-number generator.
						Randomize()
						' Generate random value between 1 and 100.
						Dim val_random As Integer = CInt(Int((100 * Rnd()) + 1))
						Ndoc = Ndoc & "-" & val_random

						RutaExp = ruta_usuario & "\" & PTransaccion & "-" & Ndoc & ".pdf"
						Reporte.ExportToPdf(RutaExp)
					End If

					'Pdf
				Case 2

					RutaExp = Dms.ObtenerCarpeta(Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos", obj_variables_globales), IdNitEmpresa, Compania, EmpresaActual, Dms.DmsTipo.Documento, True) & "\" & PTransaccion & "-" & Ndoc & ".pdf"


					Reporte.ExportToPdf(RutaExp)
					If Mostrardialogo And IdAplicativo < 5 Then
						Cursor.Current = currentCursor
						If Cl_FuncionesForms.MensajeInterrogacion("El documento se exporto exitosamente,Desea Abrir el documento guardado?", False) = DialogResult.Yes Then
							Cl_FuncionesArchivos.AbrirArchivo(RutaExp)
						End If
					End If
					'Imagen
					'Case 3
					'    RutaExp = Cl_VariablesGlobales.RutaTempo & "\Doc" & Ndoc & ".jpeg"
					'    Reporte.ExportToImage(RutaExp)
					'    If Mostrardialogo Then
					'        Cursor.Current = currentCursor
					'        If FuncionesForms.MensajeInterrogacion("El documento se exporto exitosamente,Desea Abrir el documento guardado?", False) = DialogResult.Yes Then
					'            Cl_FuncionesArchivos.AbrirArchivo(RutaExp)
					'        End If
					'    End If

				'Factura Elctronica
				Case 3
					Dim OpcionesPdf As New DevExpress.XtraPrinting.PdfExportOptions
					OpcionesPdf.ImageQuality = 40
					OpcionesPdf.Compressed = True
					'Dim ruta As String = LibreriaGlobalHGInet.General.Directorio.CrearDirectorio(String.Format("{0}\FacturaElectronica", Cl_VariablesGlobales.RutaDocumentos))
					RutaExp = LibreriaGlobalHGInet.General.Directorio.CrearDirectorio(String.Format("{0}\FacturaElectronica", Dms.ObtenerCarpeta(Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos", obj_variables_globales), IdNitEmpresa, Compania, EmpresaActual, Dms.DmsTipo.Documento, True))) & PTransaccion & "-" & Ndoc & ".pdf"
					Reporte.ExportToPdf(RutaExp, OpcionesPdf)


			End Select

			'Si el documento es vacio es por que es un formato anexo de FacturaE, viene del proceso de imprimir y no lo exporta de nuevo, lo hace en el proceso de grabar
			If ExportarAlImprimir = True And Ndoc <> "" And ModoHGIPrint = 0 Then

				RutaExp = Dms.ObtenerCarpeta(Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos", obj_variables_globales), IdNitEmpresa, Compania, EmpresaActual, Dms.DmsTipo.Documento, True) & "\" & PTransaccion & "-" & Ndoc & ".pdf"
				Reporte.ExportToPdf(RutaExp)
			End If

		Catch ex As Exception
			Throw ex
			'Cl_Funciones.DesplegarError(ex)
		End Try
		'Cl_Funciones.PararBarraProgreso()
	End Sub
	''' <summary>
	''' Muestra el informe segun el destino.
	''' </summary>
	''' <param name="Reporte">Reporte</param>
	''' <param name="PFormato">Formato</param>
	''' <param name="PDestino">Destino</param>
	''' <param name="Mostrardialogo">Mostrar el Dialog</param>
	''' <param name="ImpLote">Imprime Lote</param>
	''' <param name="PEnvio">Envio</param>
	''' <param name="PTercero">Tercero</param>
	''' <param name="PTransaccion">Transacción</param>
	''' <param name="Pdocumento">documento</param>
	''' <param name="PProceso">Codigo del proceso que llama el envio *=Todos;1=Administrativo;2=Contable;3=Nomina;4CRM</param>
	''' <remarks></remarks>
	Public Sub DesplegarFormatoLote(ByRef Reporte As XtraReport, PFormato As Integer, ByVal PDestino As Integer, ByVal Mostrardialogo As Boolean, ByVal ImpLote As Boolean, ByVal PEnvio As Integer, ByVal PTercero As String, PTransaccion As String, Pdocumento As Long, ByVal PProceso As String, Optional ByVal PNomFacE As Boolean = False, Optional ByVal PstrCorreoDestino As String = "", Optional ByRef obj_variables_globales As ObjVariablesGlobales = Nothing)
		Dim Dt As DataTable = New DataTable()
		Dim EPCuenta As String = ""
		Dim EPDeDir As String = ""
		Dim EPDeNombre As String = ""
		Dim EPPwd As String = ""
		Dim EPSSL As Byte
		Dim EPHostEnvio As String = ""
		Dim EPCC As String = ""
		Dim EPPuerto As Integer
		Dim RutaExp As String = ""
		Dim currentCursor As Cursor = Cursor.Current
		Dim Anexos As DataTable = Cl_FuncionesBD.GetTabla("TblDocumentosAnexos", PTransaccion, Pdocumento, obj_variables_globales)

		Try
			Cursor.Current = Cursors.WaitCursor

			'Validacion Happgi
			Dim EmpresaActual As Integer = Cl_VariablesGlobales.EmpresaActual
			Dim IdNitEmpresa As String = Cl_VariablesGlobales.IdNitEmpresa
			Dim Compania As Integer = Cl_VariablesGlobales.Compania
			Dim IdAplicativo As Integer = Cl_VariablesGlobales.IdAplicativo
			Dim NombreAplicacion As String = Cl_VariablesGlobales.NombreAplicacion
			Dim TituloPlanilla As String = Cl_VariablesGlobales.TituloPlanilla
			Dim MensajePlanilla As String = Cl_VariablesGlobales.MensajePlanilla
			Dim FechaInicial As Date = Cl_VariablesGlobales.FechaInicial
			Dim FechaFinal As Date = Cl_VariablesGlobales.FechaFinal
			Dim AgnoActual As Integer = Cl_VariablesGlobales.AgnoActual
			Dim MesActual As Integer = Cl_VariablesGlobales.MesActual
			Dim RutaDocumentos As String = Cl_VariablesGlobales.RutaDocumentos
			Dim RutaTempo As String = Cl_VariablesGlobales.RutaTempo
			Dim PeriodoActual As Integer = Cl_VariablesGlobales.PeriodoActual
			Dim Usuario As String = Cl_VariablesGlobales.Usuario.Usuario

			If Not IsNothing(obj_variables_globales) Then
				EmpresaActual = obj_variables_globales.EmpresaActual
				IdNitEmpresa = obj_variables_globales.IdNitEmpresa
				Compania = obj_variables_globales.Compania
				IdAplicativo = obj_variables_globales.IdAplicativo
				EmpresaActual = obj_variables_globales.EmpresaActual
				NombreAplicacion = obj_variables_globales.NombreAplicacion
				TituloPlanilla = obj_variables_globales.TituloPlanilla
				MensajePlanilla = obj_variables_globales.MensajePlanilla
				FechaInicial = obj_variables_globales.FechaInicial
				FechaFinal = obj_variables_globales.FechaFinal
				AgnoActual = obj_variables_globales.AgnoActual
				RutaDocumentos = obj_variables_globales.RutaDocumentos
				RutaTempo = obj_variables_globales.RutaTempo
				PeriodoActual = obj_variables_globales.PeriodoActual
				Usuario = obj_variables_globales.Usuario.Usuario
			End If


			Select Case PDestino
				'Vista Previa
				Case 0

					Dim FrmMuestraInformes As New FrmInforme
					FrmMuestraInformes.PrintControl1.PrintingSystem = Reporte.PrintingSystem

					If Cl_VariablesGlobales.ModoHGIPrint = 0 Then

						'Cuando no sea Cloud la Opcion de HGIPrint no se debe mostrar 
						FrmMuestraInformes.GHGIPrint.Enabled = False
						FrmMuestraInformes.GHGIPrint.Visible = False
						FrmMuestraInformes.BtnHGIPrint.Enabled = False
						FrmMuestraInformes.BtnExportarXls.Enabled = False
						FrmMuestraInformes.BtnExportarXlsx.Enabled = False
						FrmMuestraInformes.ChkModoExport.Enabled = False

						If ImpLote Then
							FrmMuestraInformes.GExportar.Visible = False
							FrmMuestraInformes.GImprimir.Visible = True
							FrmMuestraInformes.GSetup.Visible = True
							FrmMuestraInformes.GFondoPagina.Visible = False
						Else
							FrmMuestraInformes.GExportar.Visible = True
							FrmMuestraInformes.GImprimir.Visible = True
							FrmMuestraInformes.GSetup.Visible = True
							FrmMuestraInformes.GFondoPagina.Visible = True

							'FrmMuestraInformes.GExportar.Visible = False
							'FrmMuestraInformes.ExpPdf.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
							'FrmMuestraInformes.ExpPdf.Enabled = False
							'FrmMuestraInformes.ExpHTML.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
							'FrmMuestraInformes.ExpHTML.Enabled = False
							'FrmMuestraInformes.ExpHTML = Nothing
							'FrmMuestraInformes.ExpPdf = Nothing
							'FrmMuestraInformes.set()


						End If

					Else
						FrmMuestraInformes.GExportar.Visible = False
						FrmMuestraInformes.GExportar.Enabled = False
						FrmMuestraInformes.GImprimir.Enabled = False
						FrmMuestraInformes.GImprimir.Visible = False

						Dim ruta_usuario As String = String.Format("{0}\{1}\{2}", Dms.ObtenerCarpeta(Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos", obj_variables_globales), IdNitEmpresa, Compania, EmpresaActual, Dms.DmsTipo.Documento, True), Usuario, PFormato)
						General.Directorio.CrearDirectorio(ruta_usuario)
						RutaExp = ruta_usuario & "\" & PTransaccion & "-" & Pdocumento & ".pdf"
						FrmMuestraInformes.GHGIPrint.Enabled = True
						FrmMuestraInformes.BtnHGIPrint.Enabled = True
						FrmMuestraInformes.BtnExportarXls.Enabled = True
						FrmMuestraInformes.BtnExportarXlsx.Enabled = True
						FrmMuestraInformes.ChkModoExport.Enabled = True
						FrmMuestraInformes.BtnExportarPdf.Enabled = True
						FrmMuestraInformes.RutaExp = RutaExp
						FrmMuestraInformes.Reporte = Reporte
						FrmMuestraInformes.Formato = PFormato

					End If

					Dim Dialogo As Boolean = False
					If Dialogo Then
						'FrmMuestraInformes.MinimizeBox = False
						'FrmMuestraInformes.MaximizeBox = False
						FrmMuestraInformes.WindowState = FormWindowState.Maximized
						FrmMuestraInformes.ShowDialog()
					Else
						FrmMuestraInformes.MdiParent = Cl_VariablesGlobales.FormaPpal
						FrmMuestraInformes.Show()

					End If


				Case 1
					' 'Reporte.PrintDialog()
					'Valida si la impresora predeterminada  esta  dentro de las permitidas
					'If Cl_Impresoras.GetPermiteImprimir Then
					'Reporte.Print()

					If Cl_VariablesGlobales.ModoHGIPrint = 0 Then
						Reporte.Print()
					Else
						Dim ruta_usuario As String = String.Format("{0}\{1}\{2}", Dms.ObtenerCarpeta(Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos", obj_variables_globales), IdNitEmpresa, Compania, EmpresaActual, Dms.DmsTipo.Documento, True), Cl_VariablesGlobales.Usuario.Usuario, PFormato)
						General.Directorio.CrearDirectorio(ruta_usuario)
						RutaExp = ruta_usuario & "\" & PTransaccion & "-" & Pdocumento & ".pdf"
						Reporte.ExportToPdf(RutaExp)
					End If

					'End If

					'Pdf
				Case 2, 3, 4


					Dim TipoFormato As Byte
					Dim AplFormato As Byte
					Dim Titulo As String = ""
					Dim CuerpoHtml As String = ""
					Dim Semestre As String = "Primer"
					TipoFormato = Cl_FuncionesBD.GetFormatoCampoInteger(PFormato, "IntTipo", obj_variables_globales)

					'Selecciona el titulo y el cuerpo del mensaje
					Select Case TipoFormato

						Case 1
							Titulo = Cl_FuncionesBD.GetCampoTablaString("TblPlantillaCorreo", "StrTitulo", " Where IntEmpresa = " & EmpresaActual & " And IntTipoPlantilla = 3", obj_variables_globales)
							CuerpoHtml = "<p>" & Cl_FuncionesBD.GetCampoTablaString("TblPlantillaCorreo", "StrMensaje", " Where IntEmpresa = " & EmpresaActual & " And IntTipoPlantilla = 3", obj_variables_globales) & vbCrLf
							'If Cl_FuncionesBD.GetDocumentoCampoString(PTransaccion, Pdocumento, "StrFacturaECufe") <> "0" And Cl_FuncionesBD.GetDocumentoCampoString(PTransaccion, Pdocumento, "StrFacturaECufe") <> "" Then
							'    AdJunto += "http://facturae.hginet.co/pages/facturae/AcuseRecibo.aspx?id=" & Cl_FuncionesBD.GetDocumentoCampoString(PTransaccion, Pdocumento, "StrFacturaEGuid") & vbCrLf
							'End If
							AplFormato = 1

						Case 2
							Titulo = "Comprobante De Pago"
							CuerpoHtml = "<p> Adjuntamos Comprobante  " & Pdocumento & "<p>" & vbCrLf

							AplFormato = 1
						Case 3, 4
							AplFormato = 2

						Case 5
							Titulo = TituloPlanilla
							CuerpoHtml = "<p>" & MensajePlanilla & " " & FechaInicial & " y " & FechaFinal & "</p>" & vbCrLf
							AplFormato = 3
							If PDestino = 2 Then
								AplFormato = 5
							End If
						Case 8
							Titulo = "Envío de Registro de Puntos"
							CuerpoHtml = "<p>A continuación encontrará la información para la acumulación de puntos en nuestro sistema." & "</p>" & vbCrLf
							AplFormato = 3
						Case 10
							Titulo = "Planilla de pago de Cesantias"
							CuerpoHtml = "<p> Adjuntamos Planilla de Pago de Cesantias del Año  " & AgnoActual & "</p>"
							AplFormato = 3
						Case 11
							Titulo = "Liquidación Definitiva"
							CuerpoHtml = "<p>Adjuntamos Liquidación Definitiva </p>"
							AplFormato = 3
						Case 12
							Titulo = "Cierre de Caja"
							CuerpoHtml = "<p>Adjuntamos el Informe del cierre de Caja </p> "
							AplFormato = 0
						Case 13
							If MesActual > 6 Then
								Semestre = "<p>Segundo </p>"
							End If
							Titulo = "Planilla de Pago de Prima"

							CuerpoHtml = "<p>Adjuntamos Planilla de Pago de Prima se Servicios del " & Semestre & " Semestre de " & AgnoActual & "</p>"
							AplFormato = 3
						Case 17
							Titulo = "Saldo Contable"
							CuerpoHtml = "<p>Adjuntamos el Saldo Contable </p>"
							AplFormato = 3
						Case 19
							Titulo = "Renovación de contratos "
							AplFormato = 4

						Case Else
							AplFormato = 0

					End Select

					Select Case AplFormato
						Case 1, 2
							If ImpLote = False Then
								RutaExp = RutaDocumentos & "\" & PTransaccion & "-" & Pdocumento & ".pdf"
							Else
								If PNomFacE = False Then
									RutaExp = RutaDocumentos & "\" & PTransaccion & "-" & PFormato & "-" & Pdocumento & ".pdf"
								Else
									'Convierte el consecutivo de la factura en hexadecimal
									Dim hexdecimal_documento As String = Pdocumento.ToString("X10")
									Dim nitempresa As String = Cl_VariablesGlobales.IdNitEmpresa.PadLeft(10, "0")
									Dim prefijo As String = Cl_FuncionesBD.GetTransaccionCampoString(PTransaccion, "StrPrefijo", obj_variables_globales)
									'Crea el nombre segun se requiere para FacturaE, solo lo hace para Documentos de Factura
									Dim nombre_archivo = String.Format("face_f{0}{1}{2}", nitempresa, prefijo, hexdecimal_documento)
									RutaExp = RutaDocumentos & "\" & nombre_archivo & ".pdf"
									'Creo la Carpeta que FacturaElectronica
									LibreriaGlobalHGInet.General.Directorio.CrearDirectorio(RutaDocumentos)

								End If

							End If

						Case 3, 0
							RutaExp = RutaTempo & "\Doc" & PTercero & "-" & PeriodoActual & ".pdf"
						Case 4
							RutaExp = RutaTempo & "\VenCont" & PTercero & "-" & PEnvio & ".html"
							AplFormato = 4
						Case 5
							RutaExp = RutaDocumentos & "\Doc" & PTercero & "-" & PeriodoActual & ".pdf"
					End Select


					Dim OpcionesPdf As New DevExpress.XtraPrinting.PdfExportOptions
					Dim i As Integer
					Dim carpeta As String = RutaDocumentos & PTransaccion & "-" & Pdocumento

					OpcionesPdf.DocumentOptions.Title = Titulo
					If AplFormato <> 4 Then
						OpcionesPdf.DocumentOptions.Application = NombreAplicacion
						OpcionesPdf.DocumentOptions.Author = Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa", obj_variables_globales)
						OpcionesPdf.PasswordSecurityOptions.PermissionsOptions.ChangingPermissions = ChangingPermissions.None
						OpcionesPdf.ImageQuality = 40
						OpcionesPdf.Compressed = True
						'OpcionesPdf.PasswordSecurityOptions.PermissionsPassword = "a12"
						'OpcionesPdf.PasswordSecurityOptions.OpenPassword = "a12"
						Reporte.ExportToPdf(RutaExp, OpcionesPdf)

						If EnviarAnexo = True And PDestino = 2 Then
							'Se valida si el documento tiene anexos para exportarlos
							If Anexos.Rows().Count > 0 Then
								File.Delete(RutaExp)
								'Si la carpeta para exportar los documentos ya existe, elimina el contenido
								If Directory.Exists(carpeta) = True Then
									For Each archivo As String In Directory.GetFiles(carpeta)
										File.Delete(archivo)
									Next
								Else
									Directory.CreateDirectory(carpeta)
								End If
								'Se exportan los archivos en la carpeta
								RutaExp = carpeta & "\" & PTransaccion & "-" & PFormato & "-" & Pdocumento & ".pdf"
								Reporte.ExportToPdf(RutaExp, OpcionesPdf)
								For i = 0 To Anexos.Rows().Count - 1
									RutaExp = carpeta & "\" & Mid(Anexos.Rows(i)("StrArchivo"), InStrRev(Anexos.Rows(i)("StrArchivo"), "\") + 1)
									File.Copy(Anexos.Rows(i)("StrArchivo"), RutaExp)
								Next
							End If
						End If
					Else
						Dim opcionesHtml As New DevExpress.XtraPrinting.HtmlExportOptions
						opcionesHtml.Title = Titulo
						opcionesHtml.ExportMode = HtmlExportMode.SingleFilePageByPage
						opcionesHtml.TableLayout = True
						opcionesHtml.PageBorderWidth = 0
						'opcionesHtml.EmbedImagesInHTML = False
						Reporte.ExportToHtml(RutaExp, opcionesHtml)

						Dim file As New FileInfo(RutaExp)
						Dim mensaje As String = ""
						mensaje = file.OpenText().ReadToEnd()
						CuerpoHtml = mensaje
					End If

					If PDestino = 3 Or PDestino = 4 Then
						Dt = Cl_FuncionesBD.GetParametrosCorreo(PProceso, obj_variables_globales)
						If Dt.Rows.Count > 0 Then
							Try
								EPCuenta = Dt.Rows(0)("StrCuentaEnvio")
								EPDeDir = Dt.Rows(0)("StrMailEnvio")
								EPDeNombre = Dt.Rows(0)("StrMailEnvioNombre")
								Try
									EPPwd = Dt.Rows(0)("StrPwdMailEnvio")
								Catch ex As Exception
								End Try
								EPSSL = Dt.Rows(0)("BitSSlEnvio")
								Try
									EPHostEnvio = Dt.Rows(0)("StrHostEnvio")
								Catch ex As Exception
									EPHostEnvio = Cl_FuncionesBD.GetParametroCiaCampoString("StrUrlPlataformaServicios", obj_variables_globales)
								End Try
							Catch ex As Exception
								Throw ex
								Exit Sub
							End Try

							Try
								EPCC = Dt.Rows(0)("StrMailEnvioCCo")
							Catch ex As Exception
								EPCC = ""
							End Try

							EPPuerto = Dt.Rows(0)("IntPuertoEnvio")
						Else
							'Cl_FuncionesForms.MensajeCritico("No Existe ninguna cuenta de correo configurada para el envió")
						End If



						Dim PCamposMail As New Cl_VariablesGlobales.CamposMail
						With PCamposMail
							.Envio = PEnvio
							.Asunto = OpcionesPdf.DocumentOptions.Title
							.Cuerpo = ""
							.Tercero = PTercero
							.Cuerpo += "<Html>" & vbCrLf
							.Cuerpo += " <head>" & vbCrLf
							.Cuerpo += "</head>" & vbCrLf
							.Cuerpo += "<Body>" & vbCrLf
							Select Case AplFormato
								Case 0
									If PstrCorreoDestino = "" Then
										.Cuenta = Cl_FuncionesBD.GetUsuarioCampoString(PTercero, "StrMail", obj_variables_globales)
									Else
										.Cuenta = PstrCorreoDestino
									End If

									.Cuerpo += "<p>Señores: <br> " & vbCrLf

									.Cuerpo += Cl_FuncionesBD.GetUsuarioCampoString(PTercero, "StrNombre", obj_variables_globales) & vbCrLf & vbCrLf
								Case 1
									If PstrCorreoDestino = "" Then
										.Cuenta = Cl_FuncionesBD.GetTerceroCampoString(PTercero, "StrMail", obj_variables_globales)
									Else
										.Cuenta = PstrCorreoDestino
									End If

									.Cuerpo += "<p>Señores: <br>" & vbCrLf

									.Cuerpo += Cl_FuncionesBD.GetTerceroCampoString(PTercero, "StrNombre", obj_variables_globales) & vbCrLf & vbCrLf
								Case 3
									.Cuenta = Cl_FuncionesBD.GetEmpleadoCampoString(PTercero, "StrMail", obj_variables_globales)
									If Cl_FuncionesBD.GetEmpleadoCampoInteger(PTercero, "BolSexo", obj_variables_globales) = 1 Then
										.Cuerpo += " <p>Estimado "
									Else
										.Cuerpo += "<p>Estimada "
									End If
									.Cuerpo += Cl_FuncionesBD.GetEmpleadoCampoString(PTercero, "StrPNombre", obj_variables_globales) & "</p>" & vbCrLf
								Case 4
									.Cuenta = Cl_FuncionesBD.GetTerceroCampoString(PTercero, "StrMail", obj_variables_globales)

							End Select

							If AplFormato <> 4 Then

								.Cuerpo += vbCrLf
								.Cuerpo += vbCrLf
								.Cuerpo += CuerpoHtml
								.Cuerpo += vbCrLf
								.Cuerpo += vbCrLf
								.Cuerpo += "<P>Cordialmente: <br>" & vbCrLf
								.Cuerpo += Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa", obj_variables_globales) & "</p>" & vbCrLf
								.Cuerpo += "</body>
                                            </html>"

								ReDim .Adjunto(0)
								i = 0

								.Adjunto(0) = RutaExp

								If EnviarAnexo = True Then
									ReDim .Adjunto(Anexos.Rows().Count)
									.Adjunto(0) = RutaExp
									'Se valida si el documento tiene anexos y se adjuntan
									If Anexos.Rows().Count > 0 Then
										For i = 0 To Anexos.Rows().Count - 1
											.Adjunto(i + 1) = Anexos.Rows(i)("StrArchivo")
										Next
									End If
								End If


								mail.enviar(PCamposMail, True, True, EPCuenta, EPDeDir, EPDeNombre, EPPwd, EPSSL, EPHostEnvio, EPPuerto, EPCC, "0", True, obj_variables_globales)

							Else
								.Cuerpo += CuerpoHtml
								mail.enviar(PCamposMail, True, True, EPCuenta, EPDeDir, EPDeNombre, EPPwd, EPSSL, EPHostEnvio, EPPuerto, EPCC, "0", True, obj_variables_globales)
							End If
						End With

					End If

					'Imagen
					'Case 3
					'    'RutaExp = Cl_VariablesGlobales.Ruta & "\Doc" & PTercero & ".jpeg"
					'    RutaExp = Cl_VariablesGlobales.RutaTempo & "\Doc" & Pdocumento & ".jpeg"
					'    Reporte.ExportToImage(RutaExp)
					'    If Mostrardialogo Then
					'        Cursor.Current = currentCursor
					'        If FuncionesForms.MensajeInterrogacion("El documento se exporto exitosamente,Desea Abrir el documento guardado?", False) = DialogResult.Yes Then
					'            Cl_FuncionesArchivos.AbrirArchivo(RutaExp)
					'        End If
					'    End If


			End Select


		Catch ex As Exception

			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub

	''' <summary>
	''' ???
	''' </summary>
	''' <param name="PDestino"></param>
	''' <param name="PEnvio"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Sub FinalizaImpresionLote(PDestino As Integer, PEnvio As Integer)
		Select Case PDestino
			Case 2
				Dim Pmensaje As String
				Pmensaje = "Proceso Finalizado" & vbCrLf
				If Cl_VariablesGlobales.IdAplicativo = 3 Then
					Pmensaje += "Documento(s) Genenerados en " & Cl_VariablesGlobales.RutaDocumentos
				Else
					Pmensaje += "Documento(s) Genenerados en " & Cl_VariablesGlobales.RutaDocumentos
				End If
				Cl_FuncionesForms.MensajeSatisfactorio(Pmensaje)

			Case 3, 4
				Cl_FuncionesBD.MuestraResultadoMail(PEnvio)

		End Select
	End Sub


	''' <summary>
	''' Referencias: ImprimeDocumentoLote(que no es usado). Data set con las tablas de cada reporte
	''' </summary>
	''' <param name="SQL1">Sql encabezado del documento</param>
	''' <param name="SQL2">Sql detalle del doc</param>
	''' <param name="SQL3">sql cartera doc</param>
	''' <relation>Datos</relation>
	''' <returns>Datset con tablas Datos, DetalleDoc, Cartera</returns>
	''' <remarks>Juan Carlos Cardona P</remarks>
	Private Function ObtenerFuenteDatosDocumentos(ByVal SQL1 As String, ByVal SQL2 As String, ByVal SQL3 As String, ByVal ImprimeAnexo As Boolean) As DataSet
		Dim Cmd As New Cl_EjecutarSQL(1)
		Cmd.SelectSqlDataSetVariasTablas(SQL1, "Datos")
		Cmd.SelectSqlDataSetVariasTablas(SQL2, "DetalleDoc")
		If ImprimeAnexo Then
			Cmd.SelectSqlDataSetVariasTablas(SQL3, "Cartera")
		End If
		Return Cmd.ds
	End Function

	''' <summary>
	''' Referencias: ImprimePagosLote(que no es usado). Dataset con los datos del pago
	''' </summary>
	''' <param name="SQL1">Sentencia sql</param>
	''' <relation>Datos</relation>
	''' <returns>DataSet</returns>
	''' <remarks></remarks>
	Private Function ObtenerFuenteDatosPagos(ByVal SQL1 As String) As DataSet
		Dim Cmd As New Cl_EjecutarSQL(1)
		'Cmd.SelectSqlDataSetVariasTablas(SQL1, "Datos")
		Cmd.SelectSqlDataSet(SQL1, "Datos")
		Return Cmd.ds
	End Function


	''' <summary>
	''' Imprime detalle solo grupo
	''' </summary>
	''' <param name="PGrupoNivel">Grupo nivel</param>
	''' <param name="Pnivel">Nivel</param>
	''' <param name="PintNivel">Nivel</param>
	''' <param name="VCampos">Campos</param>
	''' <relation>Informes</relation>
	''' <remarks></remarks>
	Public Sub ImprimeDetNewSoloGrupo(ByVal PGrupoNivel As GruposReporte, ByVal Pnivel As NivelReporte, ByVal PintNivel As Byte, ByVal VCampos() As Cl_VariablesGlobales.CamposInf)

		Dim Campos(2) As String
		Dim POrden As String = ""
		Dim PAsc As Boolean = True
		Select Case PintNivel
			Case 1
				POrden = PGrupoNivel.Nivel1.CboOrdenC.Text
				PAsc = PGrupoNivel.Nivel1.ChkAsc.Checked
			Case 2
				POrden = PGrupoNivel.Nivel2.CboOrdenC.Text
				PAsc = PGrupoNivel.Nivel2.ChkAsc.Checked
			Case 3
				POrden = PGrupoNivel.Nivel3.CboOrdenC.Text
				PAsc = PGrupoNivel.Nivel3.ChkAsc.Checked
			Case 4
				POrden = PGrupoNivel.Nivel4.CboOrdenC.Text
				PAsc = PGrupoNivel.Nivel4.ChkAsc.Checked
			Case 5
				POrden = PGrupoNivel.Nivel5.CboOrdenC.Text
				PAsc = PGrupoNivel.Nivel5.ChkAsc.Checked
			Case 6
				POrden = PGrupoNivel.Nivel6.CboOrdenC.Text
				PAsc = PGrupoNivel.Nivel6.ChkAsc.Checked
			Case 7
				POrden = PGrupoNivel.Nivel7.CboOrdenC.Text
				PAsc = PGrupoNivel.Nivel7.ChkAsc.Checked

		End Select
		PAsc = Not (PAsc)
		Try
			'Campos(1) = StrCampo1
			'Campos(2) = StrCampo2
			Campos(1) = "StrCodigo" & PintNivel
			Campos(2) = "StrDescripcion" & PintNivel
			'Campos(3) = "StrOrden" & PintNivel
		Catch ex As Exception

		End Try






		Dim Porden1 As String = ""
		Try

			If PintNivel = PGrupoNivel.VUltimo Then
				'Select Case POrden
				'    Case "", "Codigo"
				'        Porden1 = StrCampo1
				'    Case "Descripcion"
				'        Porden1 = StrCampo2
				'    Case Else
				'        Porden1 = POrden

				'End Select

				Select Case POrden
					Case "", "Codigo"
						Porden1 = "StrCodigo" & PintNivel
					Case "Descripcion"
						Porden1 = "StrDescripcion" & PintNivel
					Case "Orden"
						Porden1 = "StrOrden" & PintNivel
					Case Else
						Porden1 = POrden
				End Select

				CrearDetalle("Detalle", Porden1, PAsc, 5, False, Pnivel.ChkSp.Checked, False, 1)
				CrearGrupo("Grupo" & PintNivel, False, True, Campos, POrden, PAsc, PintNivel, 5, Pnivel.ChkSp.Checked, Pnivel.ChkRepite.Checked)
			Else
				CrearGrupo("Grupo" & PintNivel, False, True, Campos, POrden, PAsc, PintNivel, 5, Pnivel.ChkSp.Checked, Pnivel.ChkRepite.Checked)
			End If

		Catch ex As Exception

		End Try

	End Sub

	''' <summary>
	''' Imprime detalle
	''' </summary>
	''' <param name="PGruposReporte">Grupos reporte</param>
	''' <param name="Pnivel">Nivel</param>
	''' <param name="PintNivel">Nivel</param>
	''' <param name="VCampos">Campos</param>
	''' <param name="Psalto">Salto</param>
	''' <relation>Informes</relation>
	''' <remarks></remarks>
	Public Sub ImprimeSeccion(ByVal PGruposReporte As GruposReporte, ByVal Pnivel As NivelReporte, ByVal PintNivel As Byte, ByVal VCampos() As Cl_VariablesGlobales.CamposInf, Optional ByVal Psalto As Boolean = False)

		Dim Campos(4) As String
		Dim Orden As String = ""
		Dim Asc As Boolean = True
		Dim Visible As Boolean = True

		Orden = Pnivel.CboOrdenC.Text
		Asc = Pnivel.ChkAsc.Checked
		Visible = Pnivel.ChkMuestra.Checked
		'Visible1 = True
		If Len(Pnivel.CboNivel.Text) = 0 Then
			Exit Sub
		End If


		Asc = Not (Asc)
		Try
			'Campos(1) = StrCampo1
			'Campos(2) = StrCampo2
			'Campos(3) = "StrOrden" & PintNivel
			Campos(1) = "StrCodigo" & PintNivel
			Campos(2) = "StrDescripcion" & PintNivel
			Campos(3) = "StrOrden" & PintNivel
			Campos(4) = "StrDescripcion3" & PintNivel
		Catch ex As Exception

		End Try






		Dim POrden As String = ""
		Try

			If PintNivel = PGruposReporte.VUltimo Then
				Select Case Orden
					Case "", "Codigo"
						POrden = "StrCodigo" & PintNivel
					Case "Descripcion"
						POrden = "StrDescripcion" & PintNivel
					Case "Descripcion3"
						POrden = "StrCampo3" & PintNivel
					Case "Fecha"
						POrden = "StrCampo1" & PintNivel

					Case "Orden"
						POrden = "StrOrden" & PintNivel
					Case Else
						POrden = Orden
						'Porden1 = "TblTerceros.StrIdTercero"
				End Select
				'CrearDetalle("Detalle", Porden1, Asc, 5, Pnivel.PbolImprime1, Pnivel.ChkSp.Checked, ACampos, False, 1)
				CrearDetalle("Detalle", POrden, Asc, 5, Pnivel.PbolImprime, Pnivel.ChkSp.Checked, Psalto, 1)

			Else
				CrearGrupo("Grupo" & PintNivel, False, Visible, Campos, Orden, Asc, PintNivel, 5, Pnivel.ChkSp.Checked, Pnivel.ChkRepite.Checked)
			End If

		Catch ex As Exception

		End Try

	End Sub


	''' <summary>
	''' !!!
	''' </summary>
	''' <param name="PGrupoNivel"></param>
	''' <param name="PintNivel"></param>
	''' <param name="VCampos"></param>
	''' <param name="StrCampo1"></param>
	''' <param name="StrCampo2"></param>
	''' <param name="Pnivel"></param>
	''' <param name="PBolNegrilla"></param>
	''' <param name="Pdetalle"></param>
	''' <relation></relation>
	''' <remarks></remarks>
	Public Sub ImprimeSeccionAnt(ByVal PGrupoNivel As GruposReporte, ByVal PintNivel As Byte, ByVal VCampos() As Cl_VariablesGlobales.CamposInf, ByVal StrCampo1 As String, ByVal StrCampo2 As String, ByVal Pnivel As NivelReporte, ByVal PBolNegrilla As Boolean, ByVal Pdetalle As Boolean)

		Dim Porden1 As String = ""
		Try

			If PintNivel = PGrupoNivel.VUltimo Then
				'If PGrupo = False Then

				'Porden1 = Cl_FuncionesBD.GetNombreCampo(PGrupoNivel.CboOrden.Text)

				Select Case Porden1
					Case "", "Codigo"
						Porden1 = StrCampo1
					Case "Descripcion"
						Porden1 = StrCampo2

				End Select
				If Left(Porden1, 7) = "Columna" Then
					Porden1 = StrCampo1
				End If



				If Pdetalle Then
					CrearDetalle("Detalle", Porden1, 0, 5, Pnivel.PbolImprime, Pnivel.ChkSp.Checked, False, 1)

				Else
					CrearDetalle("Detalle", Porden1, 0, 5, False, Pnivel.ChkSp.Checked, False, 1)
					CrearGrupoAnt("Grupo" & PintNivel, StrCampo1, StrCampo2, PintNivel, 5, PBolNegrilla, Pnivel.ChkSp.Checked, Pnivel.ChkRepite.Checked, ACampos)

				End If
			Else
				CrearGrupoAnt("Grupo" & PintNivel, StrCampo1, StrCampo2, PintNivel, 5, PBolNegrilla, Pnivel.ChkSp.Checked, Pnivel.ChkRepite.Checked, ACampos)
			End If

		Catch ex As Exception

		End Try

	End Sub

	''' <summary>
	''' ???
	''' </summary>
	''' <param name="PTransaccion"></param>
	''' <param name="PDocI"></param>
	''' <param name="PDocF"></param>
	''' <relation></relation>
	''' <returns></returns>
	''' <remarks></remarks>
	Private Function SqlTerDocumentos(PTransaccion As String, PDocI As Long, PDocF As Long) As String
		Dim Strsql As String
		Strsql = "SELECT "
		Strsql += "TblTerceros.StrIdTercero as Tercero" & vbCrLf
		Strsql += ",TblTerceros.StrNombre as Nombre" & vbCrLf
		Strsql += ",TblTerceros.StrMail as Mail" & vbCrLf




		Strsql += "FROM TblTerceros" & vbCrLf
		Strsql += "Inner JOIN TblDocumentos ON TblTerceros.StrIdTercero = TblDocumentos.StrTercero" & vbCrLf
		Strsql += "Where TblDocumentos.IntEmpresa = " & Cl_VariablesGlobales.EmpresaActual & vbCrLf
		Strsql += "And TblDocumentos.IntTransaccion = '" & PTransaccion & "'" & vbCrLf
		Strsql += "And TblDocumentos.IntDocumento >= " & PDocI & vbCrLf
		Strsql += "And TblDocumentos.IntDocumento <= " & PDocF & vbCrLf

		Return Strsql
	End Function


	''' <summary>
	''' Constructor de la clase
	''' </summary>
	''' <param name="PForma">Forma</param>
	''' <relation>Negocio</relation>
	''' <remarks><see>
	'''    Cl_FuncionesForms
	''' </see></remarks>
	Public Sub New(PForma As Form)
		Forma = PForma
		FuncionesForms = New Cl_FuncionesForms(Forma)

	End Sub

	''' <summary>
	''' 
	''' </summary>
	''' <param name="Reporte"></param>
	''' <param name="PDestino">0: vista previa, 2: Pdf</param>
	''' <param name="BolImprimir"></param>
	''' <remarks></remarks>
	Public Sub DesplegarInforme(ByRef Reporte As XtraReport, ByVal PDestino As Integer, Optional BolImprimir As Boolean = True)

		Dim RutaExp As String = ""
		Dim currentCursor As Cursor = Cursor.Current
		Try
			Cursor.Current = Cursors.WaitCursor

			CrearScript()

			Select Case PDestino
				'Vista Previa
				Case 0

					Inf.CreateDocument(True)
					frminf = New FrmInforme()
					frminf.PrintControl1.PrintingSystem = Inf.PrintingSystem
					frminf.MdiParent = Cl_VariablesGlobales.FormaPpal

					frminf.Show()
					'Inf.CreateDocument(True)
					frminf.Focus()


					'If Cl_FuncionesBD.GetUsuarioCampoByte(Cl_VariablesGlobales.Usuario.Usuario, "ExportarInformes") = 0 Then
					'    frminf.Exportar.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
					'    frminf.Mail.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
					'Else
					'    frminf.Exportar.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
					'    frminf.Mail.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
					'End If

					frminf.GImprimir.Enabled = BolImprimir

					If Cl_VariablesGlobales.ModoHGIPrint = 0 Then

						frminf.GHGIPrint.Enabled = False
						frminf.GHGIPrint.Visible = False
						frminf.BtnHGIPrint.Enabled = False
						frminf.BtnExportarXls.Enabled = False
						frminf.BtnExportarXlsx.Enabled = False
						frminf.BtnExportarPdf.Enabled = False
						frminf.ChkModoExport.Enabled = False

						If Cl_VariablesGlobales.Usuario.ExportaInformes = 0 Then
							frminf.GExportar.Enabled = False
						Else
							frminf.GExportar.Enabled = True
						End If

					Else
						frminf.GExportar.Visible = False
						frminf.GExportar.Enabled = False
						frminf.GImprimir.Enabled = False
						frminf.GImprimir.Visible = False

						Dim ruta_usuario As String = String.Format("{0}\{1}\{2}", Dms.ObtenerCarpeta(Cl_FuncionesBD.GetEmpresaCampoString("StrRutaDocumentos", Nothing), Cl_VariablesGlobales.IdNitEmpresa, Cl_VariablesGlobales.Compania, Cl_VariablesGlobales.EmpresaActual, Dms.DmsTipo.Documento, True), Cl_VariablesGlobales.Usuario.Usuario, "Informes")
						General.Directorio.CrearDirectorio(ruta_usuario)
						RutaExp = ruta_usuario & "\" &  "Informe-" & LibreriaGlobalHGInet.Funciones.Fecha.GetFecha.ToString("yyyy-MM-dd-ss-ff") & ".pdf"

						frminf.GHGIPrint.Enabled = True
						frminf.BtnHGIPrint.Enabled = True
						frminf.BtnExportarXls.Enabled = True
						frminf.BtnExportarXlsx.Enabled = True
						frminf.ChkModoExport.Enabled = True
						frminf.BtnExportarPdf.Enabled = True
						frminf.RutaExp = RutaExp
						frminf.Reporte = Reporte
						frminf.Formato = "Informe"

					End If

				Case 1
					Reporte.Print()

					'Reporte.PrintDialog()
					'Pdf

				Case 2, 3
					RutaExp = Cl_VariablesGlobales.RutaTempo & Cl_VariablesGlobales.NombreInforme & ".pdf"

					Dim OpcionesPdf As New DevExpress.XtraPrinting.PdfExportOptions
					OpcionesPdf.DocumentOptions.Application = Cl_VariablesGlobales.NombreAplicacion
					OpcionesPdf.DocumentOptions.Author = Cl_FuncionesBD.GetEmpresaCampoString("StrEmpresa")
					OpcionesPdf.DocumentOptions.Title = Cl_VariablesGlobales.NombreInforme
					OpcionesPdf.PasswordSecurityOptions.PermissionsOptions.ChangingPermissions = ChangingPermissions.None
					'OpcionesPdf.PasswordSecurityOptions.PermissionsPassword = "a12"
					'OpcionesPdf.PasswordSecurityOptions.OpenPassword = "a12"
					Reporte.ExportToPdf(RutaExp, OpcionesPdf)

			End Select




		Catch ex As Exception

			Cl_Funciones.DesplegarError(ex)
		End Try

	End Sub
	Public Function EvaluarRango(PIntervalo As IntervaloReporte) As String
		Dim StrMensaje As String = ""
		Select Case PIntervalo.OptIntervalo.EditValue
			Case "Periodo"
				StrMensaje = "Periodo " & Cl_VariablesGlobales.PeriodoActual & " de " & Cl_VariablesGlobales.AgnoActual
			Case "Rango"
				StrMensaje = "Entre " & PIntervalo.FechaI.EditValue & " y " & PIntervalo.FechaF.EditValue
			Case "Fecha"
				StrMensaje = "A " & PIntervalo.FechaF.EditValue
		End Select
		EvaluarRango = StrMensaje
	End Function

End Class

