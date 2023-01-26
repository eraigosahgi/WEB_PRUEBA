namespace HGIDataMigraciones.Migrations
{

	using System;
	using System.Data.Entity.Migrations;

	public partial class Inicial : DbMigration
	{
		public override void Up()
		{
			CreateTable(
				"dbo.cdr",
				c => new
				{
					duration = c.Int(nullable: false, defaultValueSql: "(0)"),
					billsec = c.Int(nullable: false, defaultValueSql: "(0)"),
					amaflags = c.Int(nullable: false, defaultValueSql: "(0)"),
					accountcode = c.String(nullable: false, maxLength: 20, unicode: false),
					userfield = c.String(nullable: false, maxLength: 255, unicode: false),
					uniqueid = c.String(nullable: false, maxLength: 32, unicode: false),
					calldate = c.DateTime(),
					clid = c.String(maxLength: 80, unicode: false),
					src = c.String(maxLength: 80, unicode: false),
					dst = c.String(maxLength: 80, unicode: false),
					dcontext = c.String(maxLength: 80, unicode: false),
					channel = c.String(maxLength: 80, unicode: false),
					dstchannel = c.String(maxLength: 80, unicode: false),
					lastapp = c.String(maxLength: 80, unicode: false),
					lastdata = c.String(maxLength: 80, unicode: false),
					disposition = c.String(maxLength: 45, unicode: false),
				})
				.PrimaryKey(t => new { t.duration, t.billsec, t.amaflags, t.accountcode, t.userfield, t.uniqueid });

			CreateTable(
				"dbo.DblParametrosContabilidad",
				c => new
				{
					Id = c.Int(nullable: false, identity: true),
					IntEmpresa = c.Int(),
					IntTipo = c.Short(),
					IntTransaccion = c.Short(),
					StrLinea = c.String(maxLength: 50, unicode: false),
					IntValor = c.String(maxLength: 50, unicode: false),
					IntPorcentaje = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					StrNaturaleza = c.Short(),
					StrCuenta = c.String(maxLength: 50, unicode: false),
					StrSucursal = c.String(maxLength: 50, unicode: false),
					StrCCosto = c.String(maxLength: 50, unicode: false),
					StrSubCCosto = c.String(maxLength: 50, unicode: false),
					StrComprobante = c.String(maxLength: 10, unicode: false),
					StrFecha = c.DateTime(),
					StrDocumento = c.String(maxLength: 50, unicode: false),
					StrDocRef = c.String(maxLength: 50, unicode: false),
					StrNit = c.String(maxLength: 50, unicode: false),
					StrAgrupar = c.String(maxLength: 50, unicode: false),
					StrDetalle = c.String(maxLength: 50, unicode: false),
					IntBase = c.String(maxLength: 50, unicode: false),
					IntVigente = c.Short(),
					StrVendedor = c.String(maxLength: 50, unicode: false),
					StrIva = c.String(maxLength: 50, unicode: false),
					StrCartera = c.String(maxLength: 50, unicode: false),
					IntCabeza = c.Short(),
					StrFPago = c.String(maxLength: 50, unicode: false),
					IntTipoTercero = c.Int(),
					IntRegimenTercero = c.Int(),
					IntBase2 = c.String(maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => t.Id);

			CreateTable(
				"dbo.DblTiposLiquidacionNom",
				c => new
				{
					IntIdTipoLiquidacion = c.Short(nullable: false, defaultValueSql: "(0)"),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => t.IntIdTipoLiquidacion);

			CreateTable(
				"dbo.DblTransaccionTipoTercero",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValue: 0),
					StrTransaccion = c.String(nullable: false, maxLength: 50, unicode: false, defaultValue: "0"),
					StrTipoTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValue: "0"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrTransaccion, t.StrTipoTercero });

			CreateTable(
				"dbo.DSysAudit",
				c => new
				{
					IntID = c.Int(nullable: false, identity: true),
					Tipo = c.String(maxLength: 50, unicode: false),
					Tabla = c.String(maxLength: 50, unicode: false),
					CampoClave = c.String(unicode: false),
					ValorClave = c.String(unicode: false),
					Campo = c.String(unicode: false),
					VrAnt = c.String(unicode: false),
					VrNuevo = c.String(unicode: false),
					Fecha = c.DateTime(),
					Usuario = c.String(maxLength: 50, unicode: false),
					Aplicacion = c.String(maxLength: 50, unicode: false),
					Maquina = c.String(maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => t.IntID);

			CreateTable(
				"dbo.DTblIntereses",
				c => new
				{
					IntEmpresa = c.Short(nullable: false, defaultValue: 0),
					IntTransaccion = c.Short(nullable: false, defaultValue: 0),
					IntDocumento = c.Int(nullable: false, defaultValue: 0),
					IntDocRef = c.Int(defaultValue: 0),
					DatFecha = c.DateTime(),
					DatVencimiento = c.DateTime(),
					StrTercero = c.String(maxLength: 15, unicode: false),
					StrVendedor = c.String(maxLength: 50, unicode: false),
					IntValorDocumento = c.Int(defaultValue: 0),
					IntValorInTeres = c.Int(defaultValue: 0),
					IntEdadDoc = c.Int(nullable: false, defaultValue: 0),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento });

			CreateTable(
				"dbo.dtproperties",
				c => new
				{
					id = c.Int(nullable: false),
					property = c.String(nullable: false, maxLength: 64, unicode: false),
					version = c.Int(nullable: false),
					objectid = c.Int(),
					value = c.String(maxLength: 255, unicode: false),
					uvalue = c.String(maxLength: 255),
					lvalue = c.Binary(storeType: "image"),
				})
				.PrimaryKey(t => new { t.id, t.property, t.version });

			CreateTable(
				"dbo.QryFactor",
				c => new
				{
					StrProducto = c.String(nullable: false, maxLength: 50),
					IntFactor = c.Double(),
				})
				.PrimaryKey(t => t.StrProducto);

			CreateTable(
				"dbo.TblAcciones",
				c => new
				{
					IntIdAccion = c.Int(nullable: false),
					IntTipoAccion = c.String(maxLength: 1, fixedLength: true),
					StrDescripcion = c.String(unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "newid()"),
				})
				.PrimaryKey(t => t.IntIdAccion);

			CreateTable(
				"dbo.TblActividadEco",
				c => new
				{
					StrIdActividadEco = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 250, unicode: false),
					IntTarifaCree = c.Int(),
					Borrar = c.String(maxLength: 1, fixedLength: true),
					DIntTarCree = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValue: 0),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "(newid())"),
				})
				.PrimaryKey(t => t.StrIdActividadEco)
				.ForeignKey("dbo.TblTarifasCree", t => t.IntTarifaCree)
				.Index(t => t.IntTarifaCree);

			CreateTable(
				"dbo.TblActividadEcoTercero",
				c => new
				{
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "(0)"),
					StrActividad = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('01')"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "(newid())"),
				})
				.PrimaryKey(t => new { t.StrTercero, t.StrActividad })
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.ForeignKey("dbo.TblActividadEco", t => t.StrActividad)
				.Index(t => t.StrTercero)
				.Index(t => t.StrActividad);

			CreateTable(
				"dbo.TblTerceros",
				c => new
				{
					StrIdTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrNombre = c.String(nullable: false, maxLength: 150, unicode: false),
					StrTipoId = c.String(nullable: false, maxLength: 2, unicode: false),
					IntIdentificacion = c.String(maxLength: 50, unicode: false),
					IntDv = c.Short(),
					IntDvC = c.Short(),
					StrApellido1 = c.String(maxLength: 150, unicode: false),
					StrApellido2 = c.String(maxLength: 50, unicode: false),
					StrNombre1 = c.String(maxLength: 50, unicode: false),
					StrNombre2 = c.String(maxLength: 50, unicode: false),
					StrNombreComercial = c.String(maxLength: 150, unicode: false),
					StrDireccion = c.String(maxLength: 80, unicode: false),
					StrDireccion2 = c.String(maxLength: 80, unicode: false),
					StrCodPostal = c.String(maxLength: 80, unicode: false),
					StrTelefono = c.String(maxLength: 50, unicode: false),
					StrCelular = c.String(maxLength: 50, unicode: false),
					StrFax = c.String(maxLength: 50, unicode: false),
					IntTipoTercero = c.String(maxLength: 50, unicode: false),
					IntPlazo = c.Short(),
					IntDiasGracia = c.Short(),
					StrVendedor = c.String(maxLength: 50, unicode: false),
					StrCiudad = c.String(maxLength: 50, unicode: false),
					StrSector = c.String(maxLength: 50, unicode: false),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrBarrio = c.String(maxLength: 50, unicode: false),
					StrActividadEco = c.String(maxLength: 50, unicode: false),
					IntTipoPersona = c.Short(nullable: false),
					IntRegimen = c.Short(nullable: false),
					IntRegimenFiscal = c.Short(nullable: false),
					IntResp05 = c.Short(nullable: false),
					IntResp07 = c.Short(nullable: false),
					IntResp09 = c.Short(nullable: false),
					IntResp35 = c.Short(nullable: false),
					IntAutoRetenedor = c.Short(),
					IntContratoEstabilidad = c.Short(),
					IntGranContribuyente = c.Short(),
					StrRepLegal = c.String(maxLength: 50, unicode: false),
					StrContactoComercal = c.String(maxLength: 50, unicode: false),
					StrContactoCartera = c.String(maxLength: 50, unicode: false),
					StrMail = c.String(maxLength: 200, unicode: false),
					StrMailFE = c.String(maxLength: 200, unicode: false),
					StrWeb = c.String(maxLength: 200, unicode: false),
					IntCupo = c.Long(),
					IntDescuento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorGenDocAux = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrFechaNacComercial = c.String(maxLength: 50, unicode: false),
					StrFechaNacCartera = c.String(maxLength: 50, unicode: false),
					StrFechaNacRepLegal = c.String(maxLength: 50, unicode: false),
					StrContactoTecnico1 = c.String(maxLength: 50, unicode: false),
					StrFechaNacTecnico1 = c.String(maxLength: 50, unicode: false),
					StrContactoTecnico2 = c.String(maxLength: 50, unicode: false),
					StrFechaNacTecnico2 = c.String(maxLength: 50, unicode: false),
					IntTEstado = c.Short(),
					DatFechaIngreso = c.DateTime(defaultValueSql: "(getdate())"),
					DatFechaUNegocio = c.DateTime(),
					IntNoManejaBases = c.Short(),
					IntFacturaSerie = c.Short(),
					IntNoManejaBasesReteIva = c.Short(),
					IntTipoCuenta = c.Short(),
					StrCuenta = c.String(maxLength: 50, unicode: false),
					StrEntidad = c.String(maxLength: 50, unicode: false),
					StrCiudadBanco = c.String(maxLength: 50, unicode: false),
					StrCodigoBanco = c.String(maxLength: 50, unicode: false),
					IntTSaldoInicial = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntTSaldoFinal = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntRetenedorIca = c.Short(),
					StrParametro1 = c.String(maxLength: 50, unicode: false),
					StrParametro2 = c.String(maxLength: 50, unicode: false),
					StrParametro3 = c.String(maxLength: 50, unicode: false),
					StrParametro4 = c.String(maxLength: 50, unicode: false),
					StrParametro5 = c.String(maxLength: 50, unicode: false),
					InTPuntos = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntMarcado = c.Short(),
					IntDato0 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntDato1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntDato2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrDato0 = c.String(maxLength: 200, unicode: false),
					StrDato1 = c.String(maxLength: 200, unicode: false),
					StrDato2 = c.String(maxLength: 200, unicode: false),
					StrDato3 = c.String(maxLength: 200, unicode: false),
					StrDato4 = c.String(maxLength: 200, unicode: false),
					StrDato5 = c.String(maxLength: 200, unicode: false),
					StrDato6 = c.String(maxLength: 200, unicode: false),
					StrDato7 = c.String(maxLength: 200, unicode: false),
					StrOtrosDatos = c.String(unicode: false),
					IntActualizaNombre = c.Short(),
					StrRepresentante = c.String(maxLength: 50, unicode: false),
					StrProvTecnologico = c.String(nullable: false, maxLength: 50, unicode: false),
					StrEan = c.String(maxLength: 50, unicode: false),
					DatFechaRetiro = c.DateTime(),
					StrCausaRetiro = c.String(maxLength: 50, unicode: false),
					DatFechaAct = c.DateTime(),
					DatFechaActEstado = c.DateTime(),
					DatFechaSmart = c.DateTime(),
					IntSms = c.Short(),
					IntTelefono = c.Short(),
					IntMail = c.Short(),
					IntDireccion = c.Short(),
					StrTarjetapuntos = c.String(maxLength: 50, unicode: false),
					StrCategoriaPuntos = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
					StrLineaNegocio = c.String(maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => t.StrIdTercero)
				.ForeignKey("dbo.TblCiudades", t => t.StrCiudad)
				.ForeignKey("dbo.TblBarrios", t => t.StrBarrio)
				.ForeignKey("dbo.TblSectores", t => t.StrSector)
				.ForeignKey("dbo.TblTerParametro1", t => t.StrParametro1)
				.ForeignKey("dbo.TblTerParametro3", t => t.StrParametro3)
				.ForeignKey("dbo.TblTerParametro4", t => t.StrParametro4)
				.ForeignKey("dbo.TblTerParametro5", t => t.StrParametro5)
				.ForeignKey("dbo.TblTiposTercero", t => t.IntTipoTercero)
				.ForeignKey("dbo.TblActividadEco", t => t.StrActividadEco)
				.Index(t => t.IntTipoTercero)
				.Index(t => t.StrCiudad)
				.Index(t => t.StrSector)
				.Index(t => t.StrBarrio)
				.Index(t => t.StrActividadEco)
				.Index(t => t.StrParametro1)
				.Index(t => t.StrParametro3)
				.Index(t => t.StrParametro4)
				.Index(t => t.StrParametro5);

			CreateTable(
				"dbo.TblAplicativosServidores",
				c => new
				{
					StrCodigoLicencia = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdCompania = c.String(nullable: false, maxLength: 255, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false),
					StrServidor = c.String(nullable: false, maxLength: 255, unicode: false),
					StrBaseDatos = c.String(nullable: false, maxLength: 255, unicode: false),
					IntEstado = c.Byte(nullable: false),
					StrDescripcion = c.String(maxLength: 500, unicode: false),
					StrClaveBd = c.String(maxLength: 50, unicode: false),
					StrUsuarioBd = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
					IntEmpresaEcommerce = c.Short(nullable: false),
				})
				.PrimaryKey(t => new { t.StrCodigoLicencia, t.StrIdCompania, t.StrTercero, t.DatFecha })
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero, cascadeDelete: true)
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblAsambleasDetalle",
				c => new
				{
					DatFecha = c.DateTime(nullable: false),
					StrLocal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrAsistente = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTipo = c.String(maxLength: 50, unicode: false),
					IntVotos = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric"),
					DatLLegada = c.String(maxLength: 50, unicode: false),
					IntCoef = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.DatFecha, t.StrLocal })
				.ForeignKey("dbo.TblAsambleas", t => t.DatFecha, cascadeDelete: true)
				.ForeignKey("dbo.TblLocales", t => t.StrLocal, cascadeDelete: true)
				.ForeignKey("dbo.TblTerceros", t => t.StrAsistente, cascadeDelete: true)
				.Index(t => t.DatFecha)
				.Index(t => t.StrLocal)
				.Index(t => t.StrAsistente);

			CreateTable(
				"dbo.TblAsambleas",
				c => new
				{
					DatIdFecha = c.DateTime(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntQuorum = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVotaciones = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntAsistentesT = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVotosT = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntAsistentes = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVotos = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					DatApertura = c.DateTime(),
					DatCierre = c.DateTime(),
					IntTipo = c.Short(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.DatIdFecha);

			CreateTable(
				"dbo.TblLocales",
				c => new
				{
					StrIdLocal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 150, unicode: false),
					IntTipoLocal = c.Short(),
					IntArea1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntArea2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					Matricula = c.String(maxLength: 50, unicode: false),
					StrPropietario = c.String(maxLength: 50, unicode: false),
					StrArrendatario = c.String(maxLength: 50, unicode: false),
					StrAdministrador = c.String(maxLength: 50, unicode: false),
					StrRepresentante = c.String(maxLength: 50, unicode: false),
					StrDelegado = c.String(maxLength: 50, unicode: false),
					StrUbicacion = c.String(maxLength: 50, unicode: false),
					StrCaracteristicas = c.String(maxLength: 1000, unicode: false),
					IntVotos = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric"),
					IntCoef1 = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric"),
					IntCoef2 = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric"),
					IntCoef3 = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric"),
					IntCoef4 = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric"),
					IntCoef5 = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric"),
					BloqueaIntereses = c.Int(nullable: false),
					BloqueaDF = c.Int(nullable: false),
					DiasSem1 = c.Int(nullable: false),
					DiasFest1 = c.Int(nullable: false),
					Dias1 = c.String(maxLength: 200, unicode: false),
					Incentivo1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					DiasSem2 = c.Int(nullable: false),
					DiasFest2 = c.Int(nullable: false),
					Dias2 = c.String(maxLength: 200, unicode: false),
					Incentivo2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					DiasSem3 = c.Int(nullable: false),
					DiasFest3 = c.Int(nullable: false),
					Dias3 = c.String(maxLength: 200, unicode: false),
					Incentivo3 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntEstadoAsamblea = c.Short(nullable: false),
					IntFactor1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdLocal);

			CreateTable(
				"dbo.TblDocumentos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					IntAnoCartera = c.Short(nullable: false),
					IntPeriodoCartera = c.Short(nullable: false),
					DatFecha = c.DateTime(nullable: false),
					DatVencimiento = c.DateTime(nullable: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntVinculado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTerceroAux = c.String(nullable: false, maxLength: 50, unicode: false),
					StrOportunidad = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDVendedor = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTransportador = c.String(nullable: false, maxLength: 50, unicode: false),
					IntBodegaDes = c.String(nullable: false, maxLength: 50, unicode: false),
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false),
					StrClase = c.String(nullable: false, maxLength: 50, unicode: false),
					StrMoneda = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSubCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProductoP = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLoteP = c.String(nullable: false, maxLength: 50, unicode: false),
					IntCantidadP = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntBaseP = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrTipoEvento = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTranAux = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocRef = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLocal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrReferencia = c.String(maxLength: 50, unicode: false),
					StrReferencia1 = c.String(maxLength: 50, unicode: false),
					StrReferencia2 = c.String(maxLength: 50, unicode: false),
					StrReferencia3 = c.String(maxLength: 50, unicode: false),
					StrConceptoDocAdicional = c.String(maxLength: 50, unicode: false),
					StrPlazo = c.String(maxLength: 50, unicode: false),
					StrFormaDePagoDian = c.String(maxLength: 50, unicode: false),
					IntTipoDoc = c.Short(nullable: false),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntSubtotal = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntDDescuento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntIva = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVrImpuesto1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntFletes = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntIntereses = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					intPorIntereses = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntOtrosCobros = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntTotal = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntRetFte = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntRetCree = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntRetIva = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntRetIca = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntNeto = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntCostoAgregado = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPago = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntCambio = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrObservaciones = c.String(maxLength: 1000, unicode: false),
					StrCampo1 = c.String(maxLength: 50, unicode: false),
					IntPasoCupo = c.Int(nullable: false),
					IntControl = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntEstado = c.Short(nullable: false),
					IntExportado = c.Short(nullable: false),
					IntGestion = c.Short(nullable: false),
					IntTotalesManual = c.Short(nullable: false),
					Impresiones = c.Int(nullable: false),
					IntActivacion = c.Int(nullable: false),
					IntPedido = c.Int(nullable: false),
					IntPorDescuento = c.Decimal(nullable: false, precision: 17, scale: 10, storeType: "numeric"),
					IntPorDescuentoFin = c.Decimal(nullable: false, precision: 17, scale: 10, storeType: "numeric"),
					IntValDescuentoFin = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					DatFeclDescuentoFin = c.DateTime(),
					IntInteres = c.Short(nullable: false),
					IntRegistros = c.Short(nullable: false),
					IntCartera = c.Short(nullable: false),
					IntCuotas = c.Int(nullable: false),
					IntIntervaloCuotas = c.Int(nullable: false),
					IntConceptoNotasDian = c.Short(nullable: false),
					IntTipoPuntos = c.Int(nullable: false),
					IntPuntos = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					DatVencimientoPuntos = c.DateTime(nullable: false, storeType: "date"),
					IntSaldoPuntos = c.Int(nullable: false),
					IntPuntosPVenc = c.Int(nullable: false),
					IntCaja = c.String(maxLength: 50, unicode: false),
					IntTurno = c.Int(nullable: false),
					IntTCantidad = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValor1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValor2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValor3 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValor4 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					DatFecha1 = c.DateTime(),
					DatFecha2 = c.DateTime(),
					DatFecha3 = c.DateTime(),
					DatFecha4 = c.DateTime(),
					IntValorPar1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValorPar2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValorPar3 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValorPar4 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					DatFechaGra = c.DateTime(),
					StrUsuarioGra = c.String(nullable: false, maxLength: 50, unicode: false),
					StrParametroDoc = c.String(nullable: false, maxLength: 50, unicode: false),
					StrFacturaECufe = c.String(maxLength: 200, unicode: false),
					StrTipoCartera = c.String(nullable: false, maxLength: 50, unicode: false),
					IntCosto1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
					IntBienCubierto = c.Short(nullable: false),
					IdSeguridadEnvio = c.Guid(),
					IntSincronizado = c.Short(nullable: false),
					StrMsjSincronizado = c.String(unicode: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento })
				.ForeignKey("dbo.TblCalendarioAdm", t => new { t.IntAno, t.IntPeriodo })
				.ForeignKey("dbo.TblSucursales", t => new { t.IntEmpresa, t.StrSucursal })
				.ForeignKey("dbo.TblSubCCosto", t => new { t.IntEmpresa, t.StrSubCCosto })
				.ForeignKey("dbo.TblTransacciones", t => new { t.IntEmpresa, t.IntTransaccion })
				.ForeignKey("dbo.TblDocParametro1", t => t.StrParametroDoc)
				.ForeignKey("dbo.TblVendedores", t => t.StrDVendedor)
				.ForeignKey("dbo.TblTiposEvento", t => t.StrTipoEvento)
				.ForeignKey("dbo.TblReferencias", t => t.StrReferencia)
				.ForeignKey("dbo.TblOportunidades", t => t.StrOportunidad)
				.ForeignKey("dbo.TblClases", t => t.StrClase)
				.ForeignKey("dbo.TblMonedas", t => t.StrMoneda)
				.ForeignKey("dbo.TblCCosto", t => new { t.IntEmpresa, t.StrCCosto })
				.ForeignKey("dbo.TblTransportadores", t => t.StrTransportador)
				.ForeignKey("dbo.TblBodegas", t => t.IntBodegaDes)
				.ForeignKey("dbo.TblConceptosDocAdicionalDIAN", t => t.StrConceptoDocAdicional)
				.ForeignKey("dbo.TblFormasdePagoDIAN", t => t.StrFormaDePagoDian)
				.ForeignKey("dbo.TblLocales", t => t.StrLocal)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => new { t.IntEmpresa, t.StrSucursal })
				.Index(t => new { t.IntEmpresa, t.StrSubCCosto })
				.Index(t => new { t.IntEmpresa, t.IntTransaccion })
				.Index(t => new { t.IntEmpresa, t.StrCCosto })
				.Index(t => new { t.IntAno, t.IntPeriodo })
				.Index(t => t.StrTercero)
				.Index(t => t.StrOportunidad)
				.Index(t => t.StrDVendedor)
				.Index(t => t.StrTransportador)
				.Index(t => t.IntBodegaDes)
				.Index(t => t.StrClase)
				.Index(t => t.StrMoneda)
				.Index(t => t.StrTipoEvento)
				.Index(t => t.StrLocal)
				.Index(t => t.StrReferencia)
				.Index(t => t.StrConceptoDocAdicional)
				.Index(t => t.StrFormaDePagoDian)
				.Index(t => t.StrParametroDoc);

			CreateTable(
				"dbo.TblBodegas",
				c => new
				{
					IntIdBodega = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrBodega = c.String(maxLength: 50, unicode: false),
					StrDireccion = c.String(maxLength: 50, unicode: false),
					StrTelefono = c.String(maxLength: 50, unicode: false),
					StrResponsable = c.String(maxLength: 50, unicode: false),
					StrTercero = c.String(maxLength: 15, unicode: false),
					IntEstado = c.Int(),
					IntListaPrecio = c.Int(),
					IntEcommerce = c.Int(),
					IdSeguridad = c.Guid(nullable: false),
					StrCiudad = c.String(maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => t.IntIdBodega)
				.ForeignKey("dbo.TblCiudades", t => t.StrCiudad)
				.Index(t => t.StrCiudad);

			CreateTable(
				"dbo.TblCiudades",
				c => new
				{
					StrIdCiudad = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrZona = c.String(maxLength: 50, unicode: false),
					StrDivipola = c.String(nullable: false, maxLength: 50, unicode: false),
					StrMunicipio = c.String(maxLength: 50, unicode: false),
					StrDepartamento = c.String(maxLength: 50, unicode: false),
					StrPais = c.String(maxLength: 50, unicode: false),
					StrCodigoPaisIso = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
					StrCentroPoblado = c.String(maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => t.StrIdCiudad)
				.ForeignKey("dbo.TblZonas", t => t.StrZona)
				.Index(t => t.StrZona);

			CreateTable(
				"dbo.TblContactos",
				c => new
				{
					StrIdContacto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrApellidos = c.String(maxLength: 100, unicode: false),
					StrNombres = c.String(maxLength: 100, unicode: false),
					DatFechaNac = c.DateTime(),
					StrCargo = c.String(maxLength: 50, unicode: false),
					StrProfesion = c.String(maxLength: 50, unicode: false),
					StrParentesco = c.String(maxLength: 50, unicode: false),
					StrMail = c.String(maxLength: 200, unicode: false),
					StrTelefono = c.String(maxLength: 50, unicode: false),
					StrExtension = c.String(maxLength: 50, unicode: false),
					StrCelular = c.String(maxLength: 50, unicode: false),
					DatFechaAct = c.DateTime(),
					IntPerfil = c.Int(),
					IdSeguridad = c.Guid(nullable: false),
					StrDireccion = c.String(maxLength: 80, unicode: false),
					StrCiudad = c.String(maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => new { t.StrIdContacto, t.StrTercero })
				.ForeignKey("dbo.TblProfesiones", t => t.StrProfesion)
				.ForeignKey("dbo.TblParentesco", t => t.StrParentesco)
				.ForeignKey("dbo.TblCiudades", t => t.StrCiudad)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero, cascadeDelete: true)
				.Index(t => t.StrTercero)
				.Index(t => t.StrProfesion)
				.Index(t => t.StrParentesco)
				.Index(t => t.StrCiudad);

			CreateTable(
				"dbo.TblContactosCargo",
				c => new
				{
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrContacto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCargo = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrTercero, t.StrContacto, t.StrCargo })
				.ForeignKey("dbo.TblCargos", t => t.StrCargo)
				.ForeignKey("dbo.TblContactos", t => new { t.StrTercero, t.StrContacto }, cascadeDelete: true)
				.Index(t => new { t.StrTercero, t.StrContacto })
				.Index(t => t.StrCargo);

			CreateTable(
				"dbo.TblCargos",
				c => new
				{
					StrIdCargo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrNombre = c.String(maxLength: 50, unicode: false),
					TxtFunciones = c.String(unicode: false),
					TxtPerfil = c.String(unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdCargo);

			CreateTable(
				"dbo.TblCargoProfesion",
				c => new
				{
					StrCargo = c.String(nullable: false, maxLength: 50, unicode: false),
					IntProfesion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntExperiencia = c.Short(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrCargo, t.IntProfesion })
				.ForeignKey("dbo.TblProfesiones", t => t.IntProfesion)
				.ForeignKey("dbo.TblCargos", t => t.StrCargo, cascadeDelete: true)
				.Index(t => t.StrCargo)
				.Index(t => t.IntProfesion);

			CreateTable(
				"dbo.TblProfesiones",
				c => new
				{
					IntIdProfesion = c.String(nullable: false, maxLength: 50, unicode: false),
					Strnombre = c.String(maxLength: 50, unicode: false),
					IntEducacion = c.Short(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdProfesion)
				.ForeignKey("dbo.TblEducacion", t => t.IntEducacion)
				.Index(t => t.IntEducacion);

			CreateTable(
				"dbo.TblEducacion",
				c => new
				{
					IntidEducacion = c.Short(nullable: false),
					strEducacion = c.String(maxLength: 50, unicode: false),
					BolFormal = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntidEducacion);

			CreateTable(
				"dbo.TblEmpleadoProfesion",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntProfesion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrInstitucion = c.String(maxLength: 50, unicode: false),
					StrCiudad = c.String(maxLength: 50, unicode: false),
					StrTarjProfesional = c.String(maxLength: 50, unicode: false),
					StrDuracion = c.String(maxLength: 50, unicode: false),
					StrAno = c.String(maxLength: 4, unicode: false),
					StrTermino = c.String(maxLength: 1, unicode: false),
					StrEstudia = c.String(maxLength: 1, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.IntProfesion })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.ForeignKey("dbo.TblProfesiones", t => t.IntProfesion)
				.Index(t => t.StrEmpleado)
				.Index(t => t.IntProfesion);

			CreateTable(
				"dbo.TblEmpleados",
				c => new
				{
					StrIdEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrNombre = c.String(maxLength: 50, unicode: false),
					StrPApellido = c.String(maxLength: 50, unicode: false),
					StrSApellido = c.String(maxLength: 50, unicode: false),
					StrPNombre = c.String(maxLength: 50, unicode: false),
					StrSNombre = c.String(maxLength: 50, unicode: false),
					StrTipoId = c.String(maxLength: 2, unicode: false),
					StrIdentificacion = c.String(maxLength: 11, unicode: false),
					StrCiudadDoc = c.String(maxLength: 50, unicode: false),
					IntDv = c.String(maxLength: 50, unicode: false),
					Foto = c.Binary(),
					StrDireccion = c.String(maxLength: 50, unicode: false),
					StrCiudadDir = c.String(maxLength: 50, unicode: false),
					StrTelefono1 = c.String(maxLength: 50, unicode: false),
					StrTelefono2 = c.String(maxLength: 50, unicode: false),
					StrTelefono3 = c.String(maxLength: 50, unicode: false),
					StrFax = c.String(maxLength: 50, unicode: false),
					StrMail = c.String(maxLength: 200, unicode: false),
					StrBeeper = c.String(maxLength: 50, unicode: false),
					StrCelular = c.String(maxLength: 50, unicode: false),
					DatFecNac = c.DateTime(),
					StrCiudadNac = c.String(maxLength: 50, unicode: false),
					StrEstadoCivil = c.Short(nullable: false),
					IntContratoActual = c.Short(nullable: false),
					StrCategoria = c.String(maxLength: 1, unicode: false),
					IntRegimen = c.String(nullable: false, maxLength: 50, unicode: false),
					IntSalarioIntegral = c.Short(nullable: false),
					StrTipoSalario = c.String(maxLength: 1, unicode: false),
					IntEstado = c.Int(nullable: false),
					StrTipoSangre = c.String(maxLength: 4, unicode: false),
					BolSexo = c.Int(nullable: false),
					StrConyugue = c.String(maxLength: 50, unicode: false),
					StrEscolaridad = c.String(nullable: false, maxLength: 50, unicode: false),
					IntHijos = c.Short(nullable: false),
					IntVivienda = c.Short(nullable: false),
					IntVehiculo = c.Short(nullable: false),
					StrCargo = c.String(maxLength: 50, unicode: false),
					IntEmpresaE = c.Short(),
					StrSucursal = c.String(maxLength: 50, unicode: false),
					StrCCosto = c.String(maxLength: 50, unicode: false),
					StrSubCCosto = c.String(maxLength: 50, unicode: false),
					IntSubTipoCotizante = c.Short(nullable: false),
					StrFondoPensiones = c.String(maxLength: 50, unicode: false),
					StrFondoCesantias = c.String(maxLength: 50, unicode: false),
					StrFondoSalud = c.String(maxLength: 50, unicode: false),
					StrCiudadLab = c.String(maxLength: 50, unicode: false),
					StrPuesto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrASF = c.String(maxLength: 50, unicode: false),
					StrTarifaArp = c.String(maxLength: 50, unicode: false),
					StrCodTarEspAFP = c.String(maxLength: 50, unicode: false),
					InTUpcAdicional = c.Int(nullable: false),
					StrBeneficiarioPacto = c.String(maxLength: 50, unicode: false),
					InTFormaPago = c.Short(nullable: false),
					StrEntidadF = c.String(maxLength: 50, unicode: false),
					IntTipoCuenta = c.Short(nullable: false),
					StrCuentaBancaria = c.String(maxLength: 20, unicode: false),
					StrCiudadBanco = c.String(maxLength: 50, unicode: false),
					StrCodigoBanco = c.String(maxLength: 50, unicode: false),
					IntPagaTransporte = c.Short(nullable: false),
					IntPignoracion = c.Short(nullable: false),
					IntHorasDia = c.Short(nullable: false),
					IntValorHora = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntVacaciones = c.Short(nullable: false),
					IntMarcado = c.Short(nullable: false),
					IntTurno = c.Int(nullable: false),
					IntProcRf = c.Short(),
					IntPorcentajeRfP2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntAportePension = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntApoVolPension = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntMedPrepEdu = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntAporteAFC = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntEduViv = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPersonasCargo = c.Short(nullable: false),
					IntAporteSalud = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPromedioRf = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntAuditaRf = c.Short(nullable: false),
					IntDeclaraRenta = c.Short(nullable: false),
					StrAnotaciones = c.String(unicode: false),
					StrTipoIdAnt = c.String(maxLength: 2, unicode: false),
					StrIdentificacionAnt = c.String(maxLength: 11, unicode: false),
					IntRiesgoAFP = c.Short(nullable: false),
					IntExtranjeroNoCotizaPension = c.Short(nullable: false),
					IntColombianoExterior = c.Short(nullable: false),
					StrCondicionEspecial = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
					IntId = c.Int(nullable: false, identity: true),
					StrSubActividad = c.String(maxLength: 50, unicode: false),
					IntIndentificacionAlterna = c.Short(),
					StrTipoIdBanco = c.String(maxLength: 2, unicode: false),
					StrIdentificacionBanco = c.String(maxLength: 11, unicode: false),
					StrTipoIDSeguridadSocial = c.String(maxLength: 2, unicode: false),
					StrIdentificacionSeguridadSocial = c.String(maxLength: 11, unicode: false),
				})
				.PrimaryKey(t => t.StrIdEmpleado)
				.ForeignKey("dbo.TblFormasdePago", t => t.InTFormaPago)
				.ForeignKey("dbo.TblSucursales", t => new { t.IntEmpresaE, t.StrSucursal })
				.ForeignKey("dbo.TblSubCCosto", t => new { t.IntEmpresaE, t.StrSubCCosto })
				.ForeignKey("dbo.TblTurnos", t => t.IntTurno)
				.ForeignKey("dbo.TblCCosto", t => new { t.IntEmpresaE, t.StrCCosto })
				.ForeignKey("dbo.TblEntidades", t => t.StrEntidadF)
				.ForeignKey("dbo.TblFondos", t => t.StrFondoPensiones)
				.ForeignKey("dbo.TblPuesto", t => t.StrPuesto)
				.ForeignKey("dbo.TblRegimenLab", t => t.IntRegimen)
				.ForeignKey("dbo.TblTarifasArp", t => t.StrTarifaArp)
				.ForeignKey("dbo.TblCargos", t => t.StrCargo)
				.ForeignKey("dbo.TblCiudades", t => t.StrCiudadDoc)
				.Index(t => t.StrCiudadDoc)
				.Index(t => t.IntRegimen)
				.Index(t => t.StrCargo)
				.Index(t => new { t.IntEmpresaE, t.StrSucursal })
				.Index(t => new { t.IntEmpresaE, t.StrSubCCosto })
				.Index(t => new { t.IntEmpresaE, t.StrCCosto })
				.Index(t => t.StrFondoPensiones)
				.Index(t => t.StrPuesto)
				.Index(t => t.StrTarifaArp)
				.Index(t => t.InTFormaPago)
				.Index(t => t.StrEntidadF)
				.Index(t => t.IntTurno);

			CreateTable(
				"dbo.TblCCosto",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrIdCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrGrupo = c.String(maxLength: 50, unicode: false),
					IntEstado = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrIdCCosto });

			CreateTable(
				"dbo.TblConDetalleDocumentos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrComprobante = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntId = c.Int(nullable: false),
					StrCuentaPCGA = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCuentaNIIF = c.String(nullable: false, maxLength: 50, unicode: false),
					StrReferencia = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero2 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSubCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrActivo = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(),
					StrDetalle = c.String(maxLength: 500, unicode: false),
					IntSaldoAnt = c.Decimal(precision: 20, scale: 5, storeType: "numeric"),
					IntDebito = c.Decimal(nullable: false, precision: 20, scale: 5, storeType: "numeric"),
					IntCredito = c.Decimal(nullable: false, precision: 20, scale: 5, storeType: "numeric"),
					IntBase = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntBase2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrComprobante, t.IntDocumento, t.IntId })
				.ForeignKey("dbo.TblConActivos", t => new { t.IntEmpresa, t.StrActivo })
				.ForeignKey("dbo.TblConDocumentos", t => new { t.IntEmpresa, t.StrComprobante, t.IntDocumento }, cascadeDelete: true)
				.ForeignKey("dbo.TblPlanContablePCGA", t => new { t.IntEmpresa, t.StrCuentaPCGA })
				.ForeignKey("dbo.TblPlanContableNIIF", t => new { t.IntEmpresa, t.StrCuentaNIIF })
				.ForeignKey("dbo.TblSubCCosto", t => new { t.IntEmpresa, t.StrSubCCosto })
				.ForeignKey("dbo.TblSucursales", t => new { t.IntEmpresa, t.StrSucursal })
				.ForeignKey("dbo.TblCCosto", t => new { t.IntEmpresa, t.StrCCosto })
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => new { t.IntEmpresa, t.StrActivo })
				.Index(t => new { t.IntEmpresa, t.StrComprobante, t.IntDocumento })
				.Index(t => new { t.IntEmpresa, t.StrCuentaPCGA })
				.Index(t => new { t.IntEmpresa, t.StrCuentaNIIF })
				.Index(t => new { t.IntEmpresa, t.StrSubCCosto })
				.Index(t => new { t.IntEmpresa, t.StrSucursal })
				.Index(t => new { t.IntEmpresa, t.StrCCosto })
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblConActivos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrIdActivo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false),
					IntVrAdquisicion = c.Int(nullable: false),
					StrActivoPpal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrGrupo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSubCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSerie = c.String(maxLength: 50, unicode: false),
					StrResponsable = c.String(maxLength: 50, unicode: false),
					StrGarantia = c.String(maxLength: 1000, unicode: false),
					StrPignoracion = c.String(maxLength: 1000, unicode: false),
					StrObservaciones = c.String(maxLength: 1000, unicode: false),
					IntEstado = c.Short(),
					DatFechaRetiro = c.DateTime(),
					StrCuentaActivo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCuentaDep = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCuentaGasto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTiempo = c.Int(nullable: false),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVrDepreciacion = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVrDepPeriodo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVrPorDepreciar = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrCuentaActivoNiif = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCuentaDepNiif = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCuentaGastoNiif = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCuentaDesmantelamientoNiif = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCuentaDesmantelamientoGastoNiif = c.String(nullable: false, maxLength: 50, unicode: false),
					IntMetodoNiif = c.Int(nullable: false),
					IntVariableNiif = c.String(nullable: false, maxLength: 50, unicode: false),
					IntVidaUtilNiif = c.Int(nullable: false),
					IntValorNiif = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVrDepreciacionNiif = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVrDepPeriodoNiif = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVrPorDepreciarNiif = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVrResidualNiif = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVrDesmantelamientoNiif = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrParametro1 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrUbicacion = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
					IntDesmantelamientoNiif = c.Short(nullable: false),
					IntVrResidual = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrIdActivo })
				.ForeignKey("dbo.TblActParametro1", t => t.StrParametro1)
				.ForeignKey("dbo.TblGrupoActivos", t => new { t.IntEmpresa, t.StrGrupo })
				.ForeignKey("dbo.TblUbicaciones", t => t.StrUbicacion)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => new { t.IntEmpresa, t.StrGrupo })
				.Index(t => t.StrTercero)
				.Index(t => t.StrParametro1)
				.Index(t => t.StrUbicacion);

			CreateTable(
				"dbo.TblActParametro1",
				c => new
				{
					StrIdParametro1 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "(newid())"),
				})
				.PrimaryKey(t => t.StrIdParametro1);

			CreateTable(
				"dbo.TblGrupoActivos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrIdGrupoActivo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrIdGrupoActivo });

			CreateTable(
				"dbo.TblUbicaciones",
				c => new
				{
					StrIdUbicacion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEstado = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdUbicacion);

			CreateTable(
				"dbo.TblMaximoMinimo",
				c => new
				{
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false),
					IntMaximo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntMinimo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrUbicacion = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrProducto, t.IntBodega })
				.ForeignKey("dbo.TblProductos", t => t.StrProducto, cascadeDelete: true)
				.ForeignKey("dbo.TblUbicaciones", t => t.StrUbicacion, cascadeDelete: true)
				.ForeignKey("dbo.TblBodegas", t => t.IntBodega, cascadeDelete: true)
				.Index(t => t.StrProducto)
				.Index(t => t.IntBodega)
				.Index(t => t.StrUbicacion);

			CreateTable(
				"dbo.TblProductos",
				c => new
				{
					StrIdProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(nullable: false, maxLength: 255, unicode: false),
					Strauxiliar = c.String(maxLength: 50, unicode: false),
					StrCodAlterno = c.String(maxLength: 50, unicode: false),
					StrProductoPpal = c.String(maxLength: 50, unicode: false),
					StrLinea = c.String(maxLength: 50, unicode: false),
					StrGrupo = c.String(maxLength: 50, unicode: false),
					StrClase = c.String(maxLength: 50, unicode: false),
					StrTipo = c.String(maxLength: 50, unicode: false),
					StrUnidad = c.String(maxLength: 6, unicode: false),
					StrUndCompra = c.String(nullable: false, maxLength: 6, unicode: false),
					StrMoneda = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProveedor = c.String(nullable: false, maxLength: 50, unicode: false),
					IntPrecio1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPrecio2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPrecio3 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPrecio4 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPrecio5 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPrecio6 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPrecio7 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPrecio8 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorDesc1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorDesc2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorDesc3 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorDesc4 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorDesc5 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorDesc6 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorDesc7 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorDesc8 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntImpConsumo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPrecioSug = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPrecioCompra = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntKardex = c.Short(nullable: false),
					IntMovil = c.Short(nullable: false),
					IntListaChequeo = c.Short(nullable: false),
					IntManLote = c.Short(nullable: false),
					IntIva = c.String(nullable: false, maxLength: 50, unicode: false),
					IntIvaMonofasico = c.Short(nullable: false),
					IntRetencion = c.String(maxLength: 50, unicode: false),
					IntImpuesto1 = c.String(maxLength: 50, unicode: false),
					IntIca = c.Short(nullable: false),
					IntVigente = c.Short(nullable: false),
					IntMarcado = c.Short(nullable: false),
					IntAIU = c.Short(nullable: false),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPFactor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntActualizaDescripcion = c.Short(nullable: false),
					IntActualizaPrecio = c.Short(nullable: false),
					IntCapturaCantidad = c.Short(nullable: false),
					StrDescripcion1 = c.String(maxLength: 255, unicode: false),
					StrOrden = c.String(maxLength: 50, unicode: false),
					StrParam1 = c.String(maxLength: 200, unicode: false),
					StrParam2 = c.String(maxLength: 50, unicode: false),
					StrParam3 = c.String(maxLength: 50, unicode: false),
					StrPParametro1 = c.String(maxLength: 50, unicode: false),
					StrPParametro2 = c.String(maxLength: 50, unicode: false),
					StrPParametro3 = c.String(maxLength: 50, unicode: false),
					StrPParametro4 = c.String(maxLength: 50, unicode: false),
					StrPParametro5 = c.String(maxLength: 50, unicode: false),
					StrPParametro6 = c.String(maxLength: 50, unicode: false),
					IntPuntos = c.Short(),
					IntPresupuesto = c.Int(nullable: false),
					IntTotalCoef = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntDescuento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntDescuentoMax = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntDescPromocion = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					DatFechaIPromocion = c.DateTime(),
					DatFechaFPromocion = c.DateTime(),
					IntControl = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPeso = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrDescripcionCorta = c.String(unicode: false),
					DatFechaIProdHab = c.DateTime(),
					DatFechaFProdHab = c.DateTime(),
					DatFechaIProdNuevo = c.DateTime(),
					DatFechaFProdNuevo = c.DateTime(),
					IntHabilitar = c.Short(nullable: false),
					IntBajoPedido = c.Short(nullable: false),
					IntMostrarPedido = c.Short(nullable: false),
					IntVisibilidad = c.Short(nullable: false),
					IntMaximos = c.Short(nullable: false),
					IntMinimos = c.Short(nullable: false),
					IntHabilitarProd = c.Short(nullable: false),
					DatFechaAct = c.DateTime(),
					DatFechaActMovil = c.DateTime(),
					DatFechaSmart = c.DateTime(),
					IdSeguridad = c.Guid(nullable: false),
					IntIncentivo = c.Short(nullable: false),
					StrConceptoPago = c.String(nullable: false, maxLength: 50, unicode: false),
					StrParam4 = c.String(maxLength: 50, unicode: false),
					StrParam5 = c.String(maxLength: 50, unicode: false),
					StrParam6 = c.String(maxLength: 50, unicode: false),
					StrParam7 = c.String(maxLength: 50, unicode: false),
					StrParam8 = c.String(maxLength: 50, unicode: false),
					StrParam9 = c.String(maxLength: 50, unicode: false),
					StrDescripcionUrlEcomerce = c.String(maxLength: 355, unicode: false),
					IntAncho = c.Int(nullable: false),
					IntAlto = c.Int(nullable: false),
					IntLargo = c.Int(nullable: false),
					IntEmbalajeIndividual = c.Short(nullable: false),
					IntFormaEmpaque = c.Short(nullable: false),
				})
				.PrimaryKey(t => t.StrIdProducto)
				.ForeignKey("dbo.TblUnidades", t => t.StrUnidad)
				.ForeignKey("dbo.TblClases", t => t.StrClase)
				.ForeignKey("dbo.TblGrupos", t => t.StrGrupo)
				.ForeignKey("dbo.TblImpuesto1", t => t.IntImpuesto1)
				.ForeignKey("dbo.TblIvas", t => t.IntIva)
				.ForeignKey("dbo.TblLineas", t => t.StrLinea)
				.ForeignKey("dbo.TblMonedas", t => t.StrMoneda)
				.ForeignKey("dbo.TblProdParametro1", t => t.StrPParametro1)
				.ForeignKey("dbo.TblProdParametro2", t => t.StrPParametro2)
				.ForeignKey("dbo.TblProdParametro3", t => t.StrPParametro3)
				.ForeignKey("dbo.TblProdParametro4", t => t.StrPParametro4)
				.ForeignKey("dbo.TblProdParametro5", t => t.StrPParametro5)
				.ForeignKey("dbo.TblProdParametro6", t => t.StrPParametro6)
				.ForeignKey("dbo.TblRetencionFte", t => t.IntRetencion)
				.ForeignKey("dbo.TblTipos", t => t.StrTipo)
				.Index(t => t.StrLinea)
				.Index(t => t.StrGrupo)
				.Index(t => t.StrClase)
				.Index(t => t.StrTipo)
				.Index(t => t.StrUnidad)
				.Index(t => t.StrMoneda)
				.Index(t => t.IntIva)
				.Index(t => t.IntRetencion)
				.Index(t => t.IntImpuesto1)
				.Index(t => t.StrPParametro1)
				.Index(t => t.StrPParametro2)
				.Index(t => t.StrPParametro3)
				.Index(t => t.StrPParametro4)
				.Index(t => t.StrPParametro5)
				.Index(t => t.StrPParametro6);

			CreateTable(
				"dbo.TblClases",
				c => new
				{
					StrIdClase = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrConcepto = c.String(maxLength: 50, unicode: false),
					StrCuentaNIIF = c.String(maxLength: 50, unicode: false),
					StrCuentaPCGA = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Int(nullable: false),
					StrIdBanco = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdBancoTCredito = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdClase)
				.ForeignKey("dbo.TblBancos", t => t.StrIdBancoTCredito)
				.Index(t => t.StrIdBancoTCredito);

			CreateTable(
				"dbo.TblBancos",
				c => new
				{
					StrIdBanco = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrCuentaNIIF = c.String(maxLength: 50, unicode: false),
					StrCuentaPCGA = c.String(maxLength: 50, unicode: false),
					StrSucursal = c.String(maxLength: 50, unicode: false),
					StrCCosto = c.String(maxLength: 50, unicode: false),
					StrSubCCosto = c.String(maxLength: 50, unicode: false),
					IntConsecutivo = c.Int(nullable: false),
					IntIncrementa = c.Short(nullable: false),
					IntFormatoEgreso = c.Short(nullable: false),
					IntTipoCuenta = c.Short(nullable: false),
					StrNumCuenta = c.String(maxLength: 50, unicode: false),
					IntConsElectronica = c.Short(nullable: false),
					StrEntidad = c.String(maxLength: 50, unicode: false),
					IntAch = c.Int(nullable: false),
					StrTercero = c.String(maxLength: 50, unicode: false),
					StrId1 = c.String(maxLength: 50, unicode: false),
					StrOficina = c.String(maxLength: 50, unicode: false),
					StrComercioConfigId = c.String(maxLength: 50, unicode: false),
					StrComercioConfigDescrip = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdBanco);

			CreateTable(
				"dbo.TblFormasdePago",
				c => new
				{
					IntIdFormaPago = c.Short(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntFpGrupo = c.Short(),
					IntDescuento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntRetencion = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntComision = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntConsulta = c.Short(),
					IntPos = c.Short(),
					IntFpPuntosColombia = c.Short(),
					StrCodigoDIAN = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
					StrIdBancoFPago = c.String(nullable: false, maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => t.IntIdFormaPago)
				.ForeignKey("dbo.TblBancos", t => t.StrIdBancoFPago)
				.Index(t => t.StrIdBancoFPago);

			CreateTable(
				"dbo.TblForPagos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTipoRecibo = c.String(nullable: false, maxLength: 50, unicode: false),
					IntRecibo = c.Int(nullable: false),
					IntRegistro = c.Int(nullable: false),
					IntForPago = c.Short(nullable: false),
					StrBanco = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDocumento = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValor = c.Decimal(nullable: false, precision: 18, scale: 5, storeType: "numeric"),
					IntSaldo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntConciliado = c.Short(nullable: false),
					IntNaturaleza = c.Int(nullable: false),
					StrCaja = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTurno = c.String(maxLength: 10, fixedLength: true),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTipoRecibo, t.IntRecibo, t.IntRegistro })
				.ForeignKey("dbo.TblDocPagos", t => new { t.IntEmpresa, t.IntTipoRecibo, t.IntRecibo }, cascadeDelete: true)
				.ForeignKey("dbo.TblFormasdePago", t => t.IntForPago)
				.ForeignKey("dbo.TblBancos", t => t.StrBanco)
				.Index(t => new { t.IntEmpresa, t.IntTipoRecibo, t.IntRecibo })
				.Index(t => t.IntForPago)
				.Index(t => t.StrBanco);

			CreateTable(
				"dbo.TblDocPagos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTipoRecibo = c.String(nullable: false, maxLength: 50, unicode: false),
					IntRecibo = c.Int(nullable: false),
					DatFecha = c.DateTime(nullable: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntVinculado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrVendedor = c.String(nullable: false, maxLength: 50, unicode: false),
					StrMoneda = c.String(nullable: false, maxLength: 50, unicode: false),
					IntRecibido = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					StrObservaciones = c.String(maxLength: 500, unicode: false),
					IntEstado = c.Short(),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					DatFechaPago = c.DateTime(nullable: false),
					IntPosFechado = c.Int(nullable: false),
					StrBeneficiario = c.String(maxLength: 180, unicode: false),
					IntPago = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntDiferencia = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntExportado = c.Short(),
					StrCopia = c.String(maxLength: 50, unicode: false),
					DatFechaGra = c.DateTime(),
					StrUsuarioGra = c.String(maxLength: 50, unicode: false),
					IntCaja = c.String(maxLength: 50, unicode: false),
					Impresiones = c.Int(),
					IntActivacion = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
					StrParametroDoc = c.String(nullable: false, maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTipoRecibo, t.IntRecibo })
				.ForeignKey("dbo.TblCalendarioAdm", t => new { t.IntAno, t.IntPeriodo })
				.ForeignKey("dbo.TblTransacciones", t => new { t.IntEmpresa, t.IntTipoRecibo })
				.ForeignKey("dbo.TblDocParametro1", t => t.StrParametroDoc)
				.ForeignKey("dbo.TblVendedores", t => t.StrVendedor)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => new { t.IntEmpresa, t.IntTipoRecibo })
				.Index(t => t.StrTercero)
				.Index(t => t.StrVendedor)
				.Index(t => new { t.IntAno, t.IntPeriodo })
				.Index(t => t.StrParametroDoc);

			CreateTable(
				"dbo.TblCalendarioAdm",
				c => new
				{
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					DatFechaInicial = c.DateTime(storeType: "smalldatetime"),
					DatFechaFinal = c.DateTime(storeType: "smalldatetime"),
					IntCambio = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPer = c.Short(),
					IntMes = c.Short(),
					IntPaaG = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntTasa = c.Decimal(precision: 17, scale: 6, storeType: "numeric"),
					IntDias = c.Int(),
					IntFestivos = c.Int(),
					StrTexto1 = c.String(maxLength: 100, unicode: false),
					StrTexto2 = c.String(maxLength: 100, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntAno, t.IntPeriodo });

			CreateTable(
				"dbo.TblConDocumentos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrComprobante = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					DatFecha = c.DateTime(nullable: false),
					IntTipo = c.Short(nullable: false),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntEstado = c.Short(nullable: false),
					Impresiones = c.Int(nullable: false),
					IntGestion = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrComprobante, t.IntDocumento })
				.ForeignKey("dbo.TblComprobantes", t => new { t.IntEmpresa, t.StrComprobante })
				.ForeignKey("dbo.TblCalendarioAdm", t => new { t.IntAno, t.IntPeriodo })
				.Index(t => new { t.IntEmpresa, t.StrComprobante })
				.Index(t => new { t.IntAno, t.IntPeriodo });

			CreateTable(
				"dbo.TblComprobantes",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrIdComprobante = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntManConsecutivo = c.Short(),
					IntConsecutivo = c.Int(),
					IntInicial = c.Int(),
					IntFinal = c.Int(),
					IntDiferencia = c.Int(),
					IntRegistros = c.String(maxLength: 50, unicode: false),
					IntContFecha = c.Int(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrIdComprobante });

			CreateTable(
				"dbo.TblFisico",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLote = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTalla = c.String(nullable: false, maxLength: 50, unicode: false),
					StrColor = c.String(nullable: false, maxLength: 50, unicode: false),
					StrUbicacion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntFisico = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntEntradas = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntSalidas = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntCantidad = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntInicial = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntImprimir = c.Boolean(nullable: false),
					StrObservaciones = c.String(maxLength: 150, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.IntBodega, t.StrProducto, t.StrLote, t.StrTalla, t.StrColor, t.StrUbicacion })
				.ForeignKey("dbo.TblEmpresas", t => t.IntEmpresa, cascadeDelete: true)
				.ForeignKey("dbo.TblLotes", t => new { t.StrProducto, t.StrLote, t.StrTalla, t.StrColor }, cascadeDelete: true)
				.ForeignKey("dbo.TblCalendarioAdm", t => new { t.IntAno, t.IntPeriodo }, cascadeDelete: true)
				.ForeignKey("dbo.TblProductos", t => t.StrProducto, cascadeDelete: true)
				.ForeignKey("dbo.TblBodegas", t => t.IntBodega, cascadeDelete: true)
				.Index(t => t.IntEmpresa)
				.Index(t => new { t.IntAno, t.IntPeriodo })
				.Index(t => t.IntBodega)
				.Index(t => new { t.StrProducto, t.StrLote, t.StrTalla, t.StrColor });

			CreateTable(
				"dbo.TblEmpresas",
				c => new
				{
					IntIdEmpresa = c.Short(nullable: false, defaultValue: 0),
					StrEmpresa = c.String(maxLength: 200, unicode: false),
					StrTipoId = c.String(maxLength: 2, unicode: false),
					StrNit = c.String(maxLength: 50, unicode: false),
					StrDV = c.Short(),
					StrNombreComercial = c.String(maxLength: 50, unicode: false),
					StrDireccion = c.String(maxLength: 50, unicode: false),
					StrCiudad = c.String(maxLength: 50, unicode: false),
					StrTelefono = c.String(maxLength: 50, unicode: false),
					StrFax = c.String(maxLength: 50, unicode: false),
					StrMail = c.String(maxLength: 50, unicode: false),
					StrWeb = c.String(maxLength: 50, unicode: false),
					StrEan = c.String(maxLength: 50, unicode: false),
					IntRegimen = c.Short(nullable: false),
					IntResp05 = c.Short(nullable: false),
					IntResp07 = c.Short(nullable: false),
					IntResp09 = c.Short(nullable: false),
					IntResp35 = c.Short(nullable: false),
					IntTipoPersona = c.Short(nullable: false),
					IntNaturalezaJuridica = c.Short(nullable: false),
					IntAutoRetenedor = c.Short(nullable: false),
					IntGranContribuyente = c.Short(nullable: false),
					IntNoManejaBasesReteFte = c.Short(nullable: false),
					IntNoManejaBasesReteIva = c.Short(nullable: false),
					strResolContri = c.String(maxLength: 200, unicode: false),
					StrActividad = c.String(maxLength: 50, unicode: false),
					IntTiempoTareas = c.Int(nullable: false),
					IntDiasCopia = c.Int(nullable: false),
					IntTipoPuntos = c.Short(nullable: false),
					IntLogo = c.Short(nullable: false),
					StrLogo = c.String(maxLength: 50, unicode: false),
					LogoEnInformes = c.Short(nullable: false),
					IntPlantillaDefault = c.Short(nullable: false),
					IntPlantillaEcomerce = c.Short(nullable: false),
					Logo = c.Binary(),
					Logo1 = c.Binary(),
					IntLogoPantalla = c.Short(nullable: false),
					BitAutoGuardar = c.Boolean(nullable: false),
					IntProcesosAdm = c.Short(nullable: false),
					IntImagenes = c.Short(nullable: false),
					IntSeparaCartera = c.Short(nullable: false),
					IntSoloNetoInforme = c.Short(nullable: false),
					IntSoloNetoCxC = c.Int(nullable: false),
					IntSoloNetoCxP = c.Int(nullable: false),
					IntDiasPorCuota = c.Short(nullable: false),
					IntCalculaCartera = c.Int(nullable: false),
					IntFormaCarteraCXP = c.Int(nullable: false),
					IntActualizaCupo = c.Short(nullable: false),
					IntAgrupaCarteraCxP = c.Short(nullable: false),
					IntIniciaCarteraPeriodo = c.Short(nullable: false),
					IntControlCupoCartera = c.Int(nullable: false),
					IntCupoXDependencia = c.Int(nullable: false),
					IntControlDiasCartera = c.Int(nullable: false),
					IntDiasBloqueoCartera = c.Short(nullable: false),
					IntCarteraPlazoMayor0 = c.Short(nullable: false),
					IntTipoCartera = c.Short(nullable: false),
					IntCartera6Col = c.Short(nullable: false),
					BitEdadXFDoc = c.Boolean(),
					StrTextoEstadoCuenta1 = c.String(maxLength: 1000, unicode: false),
					StrTextoEstadoCuenta2 = c.String(maxLength: 1000, unicode: false),
					IntPagosSinCartera = c.Short(nullable: false),
					IntCalculaInteres = c.Short(nullable: false),
					StrReferenciaIntereses = c.String(maxLength: 50, unicode: false),
					IntTasaInteres = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntInteresesXFraccion = c.Short(nullable: false),
					IntInteresesEnTotal = c.Short(nullable: false),
					IntFechaActualDoc = c.Short(nullable: false),
					StrCodProcredito = c.String(maxLength: 50, unicode: false),
					StrCodDatacredito = c.String(maxLength: 50, unicode: false),
					StrTipoEntCifin = c.String(maxLength: 50, unicode: false),
					StrCodEntCifin = c.String(maxLength: 50, unicode: false),
					IntCodeudor = c.Short(nullable: false),
					IntInfColumna1 = c.Int(nullable: false),
					IntInfColumna1_1 = c.Int(nullable: false),
					IntInfColumna2 = c.Int(nullable: false),
					IntInfColumna2_1 = c.Int(nullable: false),
					IntInfColumna3 = c.Int(nullable: false),
					IntInfColumna3_1 = c.Int(nullable: false),
					IntInfColumna4 = c.Int(nullable: false),
					IntInfColumna4_1 = c.Int(nullable: false),
					IntInfColumna5 = c.Int(nullable: false),
					IntInfColumna5_1 = c.Int(nullable: false),
					IntInfColumna6 = c.Int(nullable: false),
					StrCargoCartera = c.String(nullable: false, maxLength: 50, unicode: false),
					IntNetearInforme = c.Short(nullable: false),
					StrTipoCuenta = c.String(maxLength: 50, unicode: false),
					StrDetCarteraCtaGasto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDetCarteraCtaDeterioro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescSerie = c.String(maxLength: 50, unicode: false),
					StrDescSerie1 = c.String(maxLength: 50, unicode: false),
					StrDescSerie2 = c.String(maxLength: 50, unicode: false),
					StrDescSerie3 = c.String(maxLength: 50, unicode: false),
					StrValidaSerie = c.String(maxLength: 50, unicode: false),
					StrDesAutoRetencion = c.String(maxLength: 50, unicode: false),
					StrValidaSerie1 = c.String(maxLength: 50, unicode: false),
					StrValidaSerie2 = c.String(maxLength: 50, unicode: false),
					StrValidaSerie3 = c.String(maxLength: 50, unicode: false),
					IntFormatoChequeo = c.Int(nullable: false),
					IntFormatoTraslado = c.Int(nullable: false),
					IntKardexAut = c.Int(nullable: false),
					IntProcesaPEntradas = c.Short(nullable: false),
					IntValuacionInventario = c.Int(nullable: false),
					IntInventarioPeriodico = c.Short(nullable: false),
					IntInventarioLote = c.Short(nullable: false),
					StrNombreLote = c.String(maxLength: 50, unicode: false),
					IntFechaLote = c.Short(nullable: false),
					IntCostoLote = c.Short(nullable: false),
					IntEanLoteAuto = c.Short(nullable: false),
					IntDiasLote = c.Short(nullable: false),
					IntInvTalla = c.Short(nullable: false),
					StrInvDesTalla = c.String(maxLength: 50, unicode: false),
					IntInvColor = c.Short(nullable: false),
					StrInvDesColor = c.String(maxLength: 50, unicode: false),
					IntFactorLote = c.Short(nullable: false),
					IntUbicacionLote = c.Short(nullable: false),
					IntUltUbicacionLote = c.Short(nullable: false),
					IntPesoLote = c.Short(nullable: false),
					IntUsuarioLote = c.Short(nullable: false),
					IntFormaCosteo = c.Short(nullable: false),
					IntValidaCosteoSalidas = c.Short(nullable: false),
					IntManSerie = c.Short(nullable: false),
					IntDocVal1 = c.Short(nullable: false),
					IntDocVal2 = c.Short(nullable: false),
					IntDocVal3 = c.Short(nullable: false),
					IntDocVal4 = c.Short(nullable: false),
					IntEnsambleRecalculaPrecio = c.Short(nullable: false),
					IntEnsambleRecalculaCosto = c.Short(nullable: false),
					IntNuevoAlImprimir = c.Short(nullable: false),
					IntReimprimir = c.Short(nullable: false),
					IntDocControlUbicacion = c.Short(nullable: false),
					IntDocConsultaXUsuario = c.Short(nullable: false),
					IntSeparaIva = c.Short(nullable: false),
					IntTotalizaXLinea = c.Short(nullable: false),
					IntRetencionporproducto = c.Short(nullable: false),
					IntRecalculaVrUnitario = c.Short(nullable: false),
					IntDocumentosGrabarAlImprimir = c.Short(nullable: false),
					IntTotalizaCantidad = c.Short(nullable: false),
					IntExportarAlImprimir = c.Short(nullable: false),
					IntCasoAuto = c.Short(nullable: false),
					IntDescLista = c.Short(nullable: false),
					StrIvaGeneral = c.String(nullable: false, maxLength: 50, unicode: false),
					IntAnularImpreso = c.Short(nullable: false),
					IntIncluyeDescuentoEnCosto = c.Short(nullable: false),
					IntNitEnBeneficiario = c.Short(nullable: false),
					IntInteresesPagos = c.Short(nullable: false),
					IntAbreCajaF9 = c.Short(nullable: false),
					IntInterfazCajon = c.Int(nullable: false),
					IntPCajon = c.Int(nullable: false),
					IntPCajonBS = c.Int(nullable: false),
					IntPCajonBDatos = c.Int(nullable: false),
					IntPCajonParidad = c.Int(nullable: false),
					IntPCajonBParada = c.Int(nullable: false),
					IntPBalanza = c.Int(nullable: false),
					IntPBalanzaBS = c.Int(nullable: false),
					IntPBalanzaBDatos = c.Int(nullable: false),
					IntPBalanzaParidad = c.Int(nullable: false),
					IntPBalanzaBParada = c.Int(nullable: false),
					IntPBalanzaTipo = c.Int(nullable: false),
					IntPBalanzaFactor = c.Int(nullable: false),
					StrPBalanzaComPesa = c.String(nullable: false, maxLength: 50, unicode: false),
					StrPBalanzaComLector = c.String(nullable: false, maxLength: 50, unicode: false),
					IntMostrarBanco = c.Short(nullable: false),
					IntCorreoPos = c.Short(nullable: false),
					IntManejaMesas = c.Short(nullable: false),
					IntModificaFPago = c.Short(nullable: false),
					IntImpresionPos = c.Short(nullable: false),
					IntComisionRecProC = c.Short(nullable: false),
					StrConceptoComision = c.String(maxLength: 50, unicode: false),
					IntComisionFechaVence = c.Short(nullable: false),
					IntRestaNotasComisiones = c.Short(nullable: false),
					IntImprimeComisionCero = c.Short(nullable: false),
					StrFormatoValor = c.String(maxLength: 50, unicode: false),
					StrFormatoValorD = c.String(maxLength: 50, unicode: false),
					StrFormatoPorcentaje = c.String(maxLength: 50, unicode: false),
					StrFormatoValorContable = c.String(maxLength: 50, unicode: false),
					StrFormatoValorN = c.String(maxLength: 50, unicode: false),
					StrFormatoCantidad = c.String(maxLength: 50, unicode: false),
					StrFormatoCantidadN = c.String(maxLength: 50, unicode: false),
					StrFormatoPrecio = c.String(maxLength: 50, unicode: false),
					StrFormatoFecha = c.String(maxLength: 50, unicode: false),
					IntDecimalesInterfaz = c.Short(nullable: false),
					IntDecimalesAdm = c.Short(nullable: false),
					IntDecimalesAdmD = c.Short(nullable: false),
					IntDecimalesCan = c.Short(nullable: false),
					IntDecimalesPrecio = c.Short(nullable: false),
					IntDecimalesPorcentaje = c.Short(nullable: false),
					IntDecimalesVotos = c.Short(nullable: false),
					IntDecimalesCon = c.Short(nullable: false),
					IntDecimalesNom = c.Short(nullable: false),
					IntImportarInterfaz = c.Short(nullable: false),
					StrCuentaInventario = c.String(maxLength: 50, unicode: false),
					IntIndirectosXtercero = c.Short(nullable: false),
					IntTercero2 = c.Short(nullable: false),
					IntConCuadra = c.Short(nullable: false),
					IntDescuadreInterfaz = c.Short(nullable: false),
					IntDigitosPlanContable = c.Short(nullable: false),
					IntInterfazLinea = c.Short(nullable: false),
					StrNombreActParametro1 = c.String(nullable: false, maxLength: 50, unicode: false),
					IntActualizaValorConBase = c.Short(nullable: false),
					IntTipoArchivoPlano = c.Short(nullable: false),
					IntBloqueoDocumentoInterfaz = c.Short(nullable: false),
					IntValDep = c.Short(nullable: false),
					StrRepLegal = c.String(maxLength: 50, unicode: false),
					StrContador = c.String(maxLength: 50, unicode: false),
					StrRevisorFiscal = c.String(maxLength: 50, unicode: false),
					IntFormatoDocumentoCon = c.Int(nullable: false),
					IntSaldoCero = c.Short(nullable: false),
					IntPedidosXBodega = c.Short(nullable: false),
					IntPedidosXLote = c.Short(nullable: false),
					IntPedidosXTalla = c.Short(nullable: false),
					IntPedidosXColor = c.Short(nullable: false),
					IntPedidosXSerie = c.Short(nullable: false),
					IntPedidosXSerie1 = c.Short(nullable: false),
					IntPedidosXDctoRef = c.Short(nullable: false),
					IntPedidosXVinculado = c.Short(nullable: false),
					IntTotalizaPedido = c.Short(nullable: false),
					IntPedidosSoloSaldo = c.Short(nullable: false),
					IntPedidoParcial = c.Short(nullable: false),
					IntPedidoIniciaEnPeriodo = c.Short(nullable: false),
					IntPedidoIgnoraNegativos = c.Short(nullable: false),
					IntPedidosSoloTercero = c.Short(nullable: false),
					IntPedidoCargaCeros = c.Short(nullable: false),
					IntPedidoCargaCeros1 = c.Short(nullable: false),
					IntCtlExistenciasPedidos = c.Int(nullable: false),
					IntVendedor0 = c.Short(nullable: false),
					IntSucursal0 = c.Short(nullable: false),
					IntCCosto0 = c.Short(nullable: false),
					IntSubCCosto0 = c.Short(nullable: false),
					StrServidorRemoto = c.String(maxLength: 50, unicode: false),
					StrBDRemota = c.String(maxLength: 50, unicode: false),
					StrUsrRemoto = c.String(maxLength: 50, unicode: false),
					StrPwdRemoto = c.String(maxLength: 50, unicode: false),
					IntModoAutRemoto = c.Short(nullable: false),
					IntCrmManejaVersion = c.Short(nullable: false),
					IntInTerValo = c.Int(nullable: false),
					IntNovedadesPeriodo = c.Short(nullable: false),
					IntPeriodosNom = c.Int(nullable: false),
					StrArp = c.String(maxLength: 50, unicode: false),
					StrNovedadProducto = c.String(maxLength: 50, unicode: false),
					StrConceptoBasico = c.String(maxLength: 50, unicode: false),
					StrConceptoBasicoTurno = c.String(maxLength: 50, unicode: false),
					StrConceptoCesantias = c.String(maxLength: 50, unicode: false),
					StrConceptoIntCesantias = c.String(maxLength: 50, unicode: false),
					StrConceptoPrima = c.String(maxLength: 50, unicode: false),
					StrConceptoVacaciones = c.String(maxLength: 50, unicode: false),
					StrConceptoVacacionesDef = c.String(maxLength: 50, unicode: false),
					StrConceptoVacacionesCom = c.String(maxLength: 50, unicode: false),
					StrConceptoVacacionesAnt = c.String(maxLength: 50, unicode: false),
					StrConceptoVacaAnticipada = c.String(maxLength: 50, unicode: false),
					StrConceptoIndemnizacion = c.String(maxLength: 50, unicode: false),
					StrConceptoEG = c.String(maxLength: 50, unicode: false),
					StrConceptoEGFinal = c.String(maxLength: 50, unicode: false),
					IntDiasEGInicial = c.Int(nullable: false),
					StrConceptoLM = c.String(maxLength: 50, unicode: false),
					StrConceptoLNR = c.String(maxLength: 50, unicode: false),
					StrConceptoAUS = c.String(maxLength: 50, unicode: false),
					StrConceptoAT = c.String(maxLength: 50, unicode: false),
					StrConceptoPriVac = c.String(maxLength: 50, unicode: false),
					StrCHorasOd = c.String(maxLength: 50, unicode: false),
					StrCHorasON = c.String(maxLength: 50, unicode: false),
					StrCHorasFD = c.String(maxLength: 50, unicode: false),
					StrCHorasFN = c.String(maxLength: 50, unicode: false),
					StrCHorasED = c.String(maxLength: 50, unicode: false),
					StrCHorasEN = c.String(maxLength: 50, unicode: false),
					StrCHorasEFD = c.String(maxLength: 50, unicode: false),
					StrCHorasEFN = c.String(maxLength: 50, unicode: false),
					IntPrimaAuxTte = c.Short(nullable: false),
					IntCesantiasAuxTte = c.Short(nullable: false),
					IntIbcVacacionesMes = c.Short(nullable: false),
					IntLiqPorFecha = c.Short(nullable: false),
					IntExoneracionParaf = c.Short(nullable: false),
					IntTipoAportante = c.Int(nullable: false),
					IntDestajo = c.Short(nullable: false),
					IntFormulasLiqDef = c.Short(nullable: false),
					IntIdentificacionAlt = c.Short(nullable: false),
					IntVlrFondoSolidaridad = c.Short(nullable: false),
					StrEmpleadoParametro1 = c.String(maxLength: 50, unicode: false),
					IntCuentaDia31Vac = c.Short(nullable: false),
					IntPagaDia31Vac = c.Short(nullable: false),
					IntCargaVac = c.Int(nullable: false),
					IntFestivosVacComp = c.Short(nullable: false),
					IntFestivoVacaciones = c.Short(nullable: false),
					IntVacAnticipadas = c.Short(nullable: false),
					IntVacOtroPeriodo = c.Short(nullable: false),
					IntVacPromBasico = c.Short(nullable: false),
					IntVacacionesNomina = c.Short(nullable: false),
					StrTextoLiquidacion = c.String(maxLength: 2000, unicode: false),
					StrTextoVacaciones = c.String(maxLength: 2000, unicode: false),
					IntLey1429 = c.Short(nullable: false),
					IntLey1604 = c.Short(nullable: false),
					IntAportesSLN = c.Short(nullable: false),
					IntAjustaDias = c.Short(nullable: false),
					IntRecargoNovedad = c.Short(nullable: false),
					DatFechaExoneracion = c.DateTime(storeType: "date"),
					IntDeduccionRteFte = c.Short(nullable: false),
					IntFormatoDocumentoNom = c.Int(nullable: false),
					IntFormatoCesantias = c.Int(nullable: false),
					IntFormatoCesantiasAnt = c.Int(nullable: false),
					IntFormatoPrima = c.Int(nullable: false),
					IntFormatoLiquidacionDef = c.Int(nullable: false),
					IntFormatoCertificadoLab = c.Int(nullable: false),
					IntFormatoSaldoContable = c.Int(nullable: false),
					IntFormatoDocumentoCaso = c.Int(nullable: false),
					IntFormatoTercero = c.Int(nullable: false),
					IntFormatoTerceroPuntos = c.Int(nullable: false),
					IntFormatoProducto = c.Int(nullable: false),
					IntFormatoVotosPh = c.Int(nullable: false),
					IntFormatoRetiroPos = c.Int(nullable: false),
					IntCasoValidaContrato = c.Short(nullable: false),
					IntDefaultReg = c.Int(nullable: false),
					TblActividadDef = c.String(maxLength: 50, unicode: false),
					TblBarriosDef = c.String(maxLength: 50, unicode: false),
					TblBancosDef = c.String(maxLength: 50, unicode: false),
					TblBodegasDef = c.String(maxLength: 50, unicode: false),
					TblCCostoDef = c.String(maxLength: 50, unicode: false),
					TblCausasDef = c.String(maxLength: 50, unicode: false),
					TblCiudadesDef = c.String(maxLength: 50, unicode: false),
					TblClasesDef = c.String(maxLength: 50, unicode: false),
					TblConceptosPagoDef = c.String(maxLength: 50, unicode: false),
					TblConceptoPagoDFDef = c.String(maxLength: 50, unicode: false),
					TblConceptoPagoMVPDef = c.String(maxLength: 50, unicode: false),
					TblCptoCambioMoneda = c.String(maxLength: 50, unicode: false),
					TblDiagnosticosDef = c.String(maxLength: 50, unicode: false),
					TblEntidadesDef = c.String(maxLength: 50, unicode: false),
					TblEstadosDef = c.String(maxLength: 50, unicode: false),
					TblEstadosCierre = c.String(maxLength: 50, unicode: false),
					TblFormasDePAgoDef = c.String(maxLength: 50, unicode: false),
					TblFormaDefPagoPSE = c.String(maxLength: 50, unicode: false),
					TblFormaDefPagoTaCredito = c.String(maxLength: 50, unicode: false),
					TblFPAnticipoDef = c.String(maxLength: 50, unicode: false),
					TblGruposDef = c.String(maxLength: 50, unicode: false),
					TblImpuesto1Def = c.String(maxLength: 50, unicode: false),
					TblIvasDef = c.String(maxLength: 50, unicode: false),
					TblLineasDef = c.String(maxLength: 50, unicode: false),
					TblMonedasDef = c.String(maxLength: 50, unicode: false),
					TblNivelEventoDef = c.String(maxLength: 50, unicode: false),
					TblProdParametro1Def = c.String(maxLength: 50, unicode: false),
					TblProdParametro2Def = c.String(maxLength: 50, unicode: false),
					TblProductosDef = c.String(maxLength: 50, unicode: false),
					TblReferenciasDef = c.String(maxLength: 50, unicode: false),
					TblRegimenLabDef = c.String(maxLength: 50, unicode: false),
					TblRetencionFteDef = c.String(maxLength: 50, unicode: false),
					TblSectoresDef = c.String(maxLength: 50, unicode: false),
					TblSubCCostoDef = c.String(maxLength: 50, unicode: false),
					TblSucursalesDef = c.String(maxLength: 50, unicode: false),
					TblTercerosDef = c.String(maxLength: 50, unicode: false),
					TblTerParametro1Def = c.String(maxLength: 50, unicode: false),
					TblTerParametro2Def = c.String(maxLength: 50, unicode: false),
					TblTiposDef = c.String(maxLength: 50, unicode: false),
					TblTiposEventoDef = c.String(maxLength: 50, unicode: false),
					TblTiposTerceroDef = c.String(maxLength: 50, unicode: false),
					TblTransportadoresDef = c.String(maxLength: 50, unicode: false),
					TblUnidadesDef = c.String(maxLength: 50, unicode: false),
					TblVendedoresDef = c.String(maxLength: 50, unicode: false),
					IntTipoPersonaDef = c.Short(nullable: false),
					IntRegimenDef = c.Short(nullable: false),
					TblTiposDocDef = c.String(maxLength: 50, unicode: false),
					IntPermiteDatoCero = c.Short(nullable: false),
					IntPermiteDatoCeroTbl = c.Short(nullable: false),
					KardexDef = c.Short(nullable: false),
					CausacionImpuestos = c.Boolean(nullable: false),
					IntCausacionClaseEnDetalle = c.Short(nullable: false),
					FotoAgenda = c.Boolean(nullable: false),
					StrFuenteNombre = c.String(maxLength: 50, unicode: false),
					StrFuenteTamano = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrFuenteDocNom = c.String(maxLength: 50, unicode: false),
					StrFuenteDocTam = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrFuenteNombrePOS = c.String(maxLength: 50, unicode: false),
					StrFuenteTamanoPOS = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntMargenSup = c.Short(nullable: false),
					IntMargenInf = c.Short(nullable: false),
					IntMargenDer = c.Short(nullable: false),
					IntMargenIzq = c.Short(nullable: false),
					BitAgrupaSeccion = c.Boolean(nullable: false),
					IntGridAltoTit = c.Int(nullable: false),
					IntGridAltoFila = c.Int(nullable: false),
					IntGridAltoAnchar = c.Boolean(nullable: false),
					IntGridColorPar = c.Int(nullable: false),
					IntGridColorImpar = c.Int(nullable: false),
					StrFormatoIValor = c.String(maxLength: 50, unicode: false),
					StrFormatoICantidad = c.String(maxLength: 50, unicode: false),
					StrFormatoIPrecio = c.String(maxLength: 50, unicode: false),
					BitMaximizaConsulta = c.Boolean(nullable: false),
					BitConsultaInactivos = c.Boolean(nullable: false),
					IntMaestrosMemoria = c.Short(nullable: false),
					BitImagenesM = c.Boolean(nullable: false),
					IntModoGral = c.Int(nullable: false),
					IntOrdenaContable = c.Short(nullable: false),
					IntActualizaPrecio1 = c.Short(nullable: false),
					IntReordenar = c.Short(nullable: false),
					IntActualizaPrecioAuto = c.Short(nullable: false),
					IntAnchoProducto = c.Short(nullable: false),
					IntInfUtilidad = c.Int(nullable: false),
					StrLinUtilidad = c.String(maxLength: 50, unicode: false),
					IntUtilidadP = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntUtilidadA = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntActualizaConPrecio1 = c.Short(nullable: false),
					IntPorPrecio2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorPrecio3 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorPrecio4 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorPrecio5 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorPrecio6 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorPrecio7 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorPrecio8 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrDocParametro1 = c.String(maxLength: 50, unicode: false),
					StrProductoParametro1 = c.String(maxLength: 50, unicode: false),
					StrProductoParametro2 = c.String(maxLength: 50, unicode: false),
					StrProductoParametro3 = c.String(maxLength: 50, unicode: false),
					StrProductoParametro4 = c.String(maxLength: 50, unicode: false),
					StrProductoParametro5 = c.String(maxLength: 50, unicode: false),
					StrProductoParametro6 = c.String(maxLength: 50, unicode: false),
					BitProductoConsultaCodAlt = c.Boolean(nullable: false),
					IntLabel1Doc = c.Short(nullable: false),
					IntLabel2Doc = c.Short(nullable: false),
					IntLabel3Doc = c.Short(nullable: false),
					StrParam1Producto = c.String(maxLength: 50, unicode: false),
					StrParam2Producto = c.String(maxLength: 50, unicode: false),
					StrParam3Producto = c.String(maxLength: 50, unicode: false),
					StrF8Dato1 = c.String(maxLength: 50, unicode: false),
					StrF8Dato2 = c.String(maxLength: 50, unicode: false),
					IntF8SoloBodega = c.Short(nullable: false),
					IntF6TodasListas = c.Short(nullable: false),
					IntParam1ProductoAncho = c.Short(nullable: false),
					IntParam2ProductoAncho = c.Short(nullable: false),
					IntParam3ProductoAncho = c.Short(nullable: false),
					IntParam1ProductoTercero = c.Short(nullable: false),
					StrTerceroDato0 = c.String(maxLength: 50, unicode: false),
					StrTerceroDato1 = c.String(maxLength: 50, unicode: false),
					StrTerceroDato2 = c.String(maxLength: 50, unicode: false),
					StrTerceroDato3 = c.String(maxLength: 50, unicode: false),
					StrTerceroDato4 = c.String(maxLength: 50, unicode: false),
					StrTerceroDato5 = c.String(maxLength: 50, unicode: false),
					StrTerceroDato6 = c.String(maxLength: 50, unicode: false),
					StrTerceroDato7 = c.String(maxLength: 50, unicode: false),
					StrTerceroDatoN1 = c.String(maxLength: 50, unicode: false),
					StrTerceroDatoN2 = c.String(maxLength: 50, unicode: false),
					IntTerceroAnchoDato0 = c.Short(nullable: false),
					IntTerceroAnchoDato1 = c.Short(nullable: false),
					IntTerceroAnchoDato2 = c.Short(nullable: false),
					IntTerceroAnchoDato3 = c.Short(nullable: false),
					IntTerceroAnchoDato4 = c.Short(nullable: false),
					IntTerceroAnchoDato5 = c.Short(nullable: false),
					IntTerceroAnchoDato6 = c.Short(nullable: false),
					IntTerceroAnchoDato7 = c.Short(nullable: false),
					IntTerceroAnchoDatoN1 = c.Short(nullable: false),
					IntTerceroAnchoDatoN2 = c.Short(nullable: false),
					BitTerceroConsultaDato1 = c.Boolean(nullable: false),
					StrTerceroParametro1 = c.String(maxLength: 50, unicode: false),
					StrTerceroParametro2 = c.String(maxLength: 50, unicode: false),
					StrTerceroParametro3 = c.String(maxLength: 50, unicode: false),
					StrTerceroParametro4 = c.String(maxLength: 50, unicode: false),
					StrTerceroParametro5 = c.String(maxLength: 50, unicode: false),
					StrCrmParametro1 = c.String(maxLength: 50, unicode: false),
					StrCrmParametro2 = c.String(maxLength: 50, unicode: false),
					StrCrmParametro3 = c.String(maxLength: 50, unicode: false),
					IntMostrarTransDoc = c.Short(nullable: false),
					IntMostrarFecVen = c.Short(nullable: false),
					IntModFechas = c.Short(nullable: false),
					IntColorEstado = c.Short(nullable: false),
					IntFecha1 = c.Short(nullable: false),
					IntFecha2 = c.Short(nullable: false),
					IntFecha3 = c.Short(nullable: false),
					IntFecha4 = c.Short(nullable: false),
					StrDesFecha1 = c.String(maxLength: 50, unicode: false),
					StrDesFecha2 = c.String(maxLength: 50, unicode: false),
					StrDesFecha3 = c.String(maxLength: 50, unicode: false),
					StrDesFecha4 = c.String(maxLength: 50, unicode: false),
					StrNombreContactoTecnico1 = c.String(maxLength: 50, unicode: false),
					StrNombreContactoTecnico2 = c.String(maxLength: 50, unicode: false),
					StrNombreContactoTecnico3 = c.String(maxLength: 50, unicode: false),
					StrNombreContactoTecnico4 = c.String(maxLength: 50, unicode: false),
					StrNombreContactoTecnico5 = c.String(maxLength: 50, unicode: false),
					StrTerceroDian = c.String(maxLength: 50, unicode: false),
					StrRutaTempo = c.String(maxLength: 150, unicode: false),
					StrRutaCopias = c.String(maxLength: 150, unicode: false),
					StrRutaCDR = c.String(maxLength: 150, unicode: false),
					StrRutaImagenes = c.String(maxLength: 150, unicode: false),
					StrRutaDocumentos = c.String(maxLength: 150, unicode: false),
					IntControlTrUsuario = c.Short(nullable: false),
					IntControlTrTipoTercero = c.Short(nullable: false),
					IntConcatenaNombreTercero = c.Short(nullable: false),
					IntSeguridadEnCampos = c.Short(nullable: false),
					IntVariableInventario = c.Short(nullable: false),
					IntMuestraDocumento = c.Short(nullable: false),
					IntIAD1 = c.Short(nullable: false),
					IntPh = c.Short(nullable: false),
					IntPhTerceroAux = c.Short(nullable: false),
					PhFacturaxInmueble = c.Short(nullable: false),
					IntPhTiempoAsamblea = c.Int(nullable: false),
					IntIncentivoModo = c.Short(nullable: false),
					IntIncentivoPorDia = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntIncentivoPorFestivo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					TblIncentivoProducto = c.String(maxLength: 50, unicode: false),
					IntBusquedaCodigo = c.Short(nullable: false),
					IntMensajeXDocumento = c.Short(nullable: false),
					IntPorUtilidadSobreVenta = c.Int(nullable: false),
					IntPermiteValorPago = c.Short(nullable: false),
					IntCapturaPuertoLpt1 = c.Short(nullable: false),
					IntDocValST = c.Short(nullable: false),
					IntProcesando = c.Short(nullable: false),
					IntCursorDetalle = c.Short(nullable: false),
					IntMostrarDetalle = c.Short(nullable: false),
					IntMostrarArbol = c.Short(nullable: false),
					IntlOrdenaDocumento = c.Short(nullable: false),
					StrObsListaPrecios = c.String(maxLength: 1000, unicode: false),
					IntCostoConIva = c.Short(nullable: false),
					IntFormaReliquida = c.Int(nullable: false),
					IntManPresupuesto = c.Int(nullable: false),
					IntEdiDocPedido = c.Int(nullable: false),
					IntEdiCambiaPrecio = c.Short(nullable: false),
					IntEdiCantidadPedido = c.Short(nullable: false),
					IntWapFormato = c.Int(nullable: false),
					IntApl1 = c.Int(nullable: false),
					IntApl2 = c.Int(nullable: false),
					IntApl3 = c.Int(nullable: false),
					IntApl4 = c.Int(nullable: false),
					IntApl5 = c.Int(nullable: false),
					StrSerialFacturaE = c.String(maxLength: 50, unicode: false),
					StrSerialCloudServices = c.String(maxLength: 50, unicode: false),
					DatFechaAct = c.DateTime(),
					DatFechaSmart = c.DateTime(),
					StrTitulo1 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrBoton = c.String(nullable: false, maxLength: 50, unicode: false),
					IntVisibleDocTer = c.Short(nullable: false),
					IntVisibleCodEmp = c.Short(nullable: false),
					IntVisibleCodCom = c.Short(nullable: false),
					IntColorSmart = c.Int(nullable: false),
					IntCargaVisible = c.Int(nullable: false),
					LogoSmart = c.Binary(),
					StrPlantilla = c.String(maxLength: 50, unicode: false),
					IntTiempo = c.Int(nullable: false),
					StrRutaTerminos = c.String(maxLength: 150, unicode: false),
					StrRutaManual = c.String(maxLength: 150, unicode: false),
					StrRutaOtros = c.String(maxLength: 150, unicode: false),
					StrDescripcionOtros = c.String(maxLength: 150, unicode: false),
					StrInicioUsuarioExterno = c.String(maxLength: 50, unicode: false),
					StrInicioUsuarioInterno = c.String(maxLength: 50, unicode: false),
					IntTiempoToken = c.Int(nullable: false),
					IntMovilCampo1 = c.Short(),
					IntMovilCampo2 = c.Short(),
					IntMovilCampo3 = c.Short(),
					IntMovilCampo4 = c.Short(),
					StrCondicionEspecial = c.String(maxLength: 500, unicode: false),
					IntMostrarSaldoCero = c.Short(),
					IdSeguridad = c.Guid(nullable: false),
					StrSeccionalDIAN = c.String(maxLength: 3, unicode: false),
					IntPedidosEnCupoCartera = c.Short(),
					IntInformacionXempresa = c.Short(),
					IntMaestrosXempresa = c.Short(),
					StrCrmParametro4 = c.String(maxLength: 50, unicode: false),
					TblCajaDef = c.String(maxLength: 50, unicode: false),
					TblTrTactilDef = c.String(maxLength: 50, unicode: false),
					StrTransaccionDocEcommerce = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTerceroDocEcommerce = c.String(nullable: false, maxLength: 50, unicode: false),
					StrVendedorDocEcommerce = c.String(nullable: false, maxLength: 50, unicode: false),
					StrBodegaDocEcommerce = c.String(nullable: false, maxLength: 50, unicode: false),
					StrRutaFisica = c.String(maxLength: 50, unicode: false),
					IntDiasXDependencia = c.Short(),
					IntPasaValorCero = c.Short(),
					IntF6ProdutosSinSaldo = c.Short(nullable: false),
					StrConceptoApoyoSostenimiento = c.String(maxLength: 50, unicode: false),
					IntTiempoSincronizacion = c.Int(nullable: false),
					StrTransaccionDocCRM = c.String(nullable: false, maxLength: 50, unicode: false),
					IntInvUbicacion = c.Short(nullable: false),
					StrParam4Producto = c.String(maxLength: 50, unicode: false),
					StrParam5Producto = c.String(maxLength: 50, unicode: false),
					StrParam6Producto = c.String(maxLength: 50, unicode: false),
					StrParam7Producto = c.String(maxLength: 50, unicode: false),
					StrParam8Producto = c.String(maxLength: 50, unicode: false),
					StrParam9Producto = c.String(maxLength: 50, unicode: false),
					IntParam4ProductoAncho = c.Short(nullable: false),
					IntParam5ProductoAncho = c.Short(nullable: false),
					IntParam6ProductoAncho = c.Short(nullable: false),
					IntParam7ProductoAncho = c.Short(nullable: false),
					IntParam8ProductoAncho = c.Short(nullable: false),
					IntParam9ProductoAncho = c.Short(nullable: false),
					IntSeparaCuenta = c.Short(nullable: false),
					IntAmbienteFENomina = c.Short(nullable: false),
					StrPOSParametro1 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrPOSParametro2 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrPOSParametro1Destino = c.Short(nullable: false),
					StrPOSParametro2Destino = c.Short(nullable: false),
					StrPerfilCrmUsuarioExterno = c.String(nullable: false, maxLength: 50, unicode: false),
					StrUrlCrm = c.String(nullable: false, maxLength: 50, unicode: false),
					StrFacebook = c.String(maxLength: 200, unicode: false),
					StrTwitter = c.String(maxLength: 200, unicode: false),
					StrInstagram = c.String(maxLength: 200, unicode: false),
					StrYouTube = c.String(maxLength: 200, unicode: false),
					StrLinkedIn = c.String(maxLength: 200, unicode: false),
					StrWhatsapp = c.String(maxLength: 15, unicode: false),
					StrTextowhatsapp = c.String(maxLength: 200, unicode: false),
					StrAvisoPrivacidadEcommerce = c.String(maxLength: 200, unicode: false),
					StrTerminosEcommerce = c.String(maxLength: 200, unicode: false),
					StrGuiaUsoEcomerce = c.String(maxLength: 200, unicode: false),
					IntMostrarColor = c.Boolean(nullable: false),
					StrUrlEcomerce = c.String(maxLength: 200, unicode: false),
					IntConcatenaLinea = c.Boolean(nullable: false),
					IntConcatenaGrupo = c.Boolean(nullable: false),
					IntAnchoImagenTactil = c.Int(nullable: false),
					IntAltoImagenTactil = c.Int(nullable: false),
					StrProductoSeguridadSocial = c.String(maxLength: 50, unicode: false),
					StrProdutoPrestacionesSociales = c.String(maxLength: 50, unicode: false),
					IntCodigoProductoEcommerce = c.Short(nullable: false),
					IntPreferenciaTransportadora = c.Short(nullable: false),
					IntVacacionesIBCParafiscales = c.Short(nullable: false),
					IntEstadoPedidoMovil = c.Boolean(nullable: false),
					IntUsarValorDoc = c.Int(nullable: false),
					IntOperacionIncentivo = c.Short(nullable: false),
					IntNotificaVendedorEcommerce = c.Boolean(nullable: false),
					IntResumenCompraEcommerce = c.Boolean(nullable: false),
				})
				.PrimaryKey(t => t.IntIdEmpresa);

			CreateTable(
				"dbo.TblEmpresasCamposFormato",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrCampo1 = c.String(maxLength: 1000, unicode: false),
					StrCampo2 = c.String(maxLength: 1000, unicode: false),
				})
				.PrimaryKey(t => t.IntEmpresa)
				.ForeignKey("dbo.TblEmpresas", t => t.IntEmpresa)
				.Index(t => t.IntEmpresa);

			CreateTable(
				"dbo.TblParametrosCorreo",
				c => new
				{
					IntIdEmpresa = c.Short(nullable: false),
					StrtipoCorreo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrMailEnvio = c.String(maxLength: 50, unicode: false),
					StrMailEnvioNombre = c.String(maxLength: 50, unicode: false),
					StrCuentaEnvio = c.String(maxLength: 50, unicode: false),
					StrPwdMailEnvio = c.String(maxLength: 50, unicode: false),
					StrHostEnvio = c.String(maxLength: 50, unicode: false),
					IntPuertoEnvio = c.Int(nullable: false),
					BitSslEnvio = c.Boolean(nullable: false),
					StrMailEnvioCCO = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntIdEmpresa, t.StrtipoCorreo })
				.ForeignKey("dbo.TblTiposCorreo", t => t.StrtipoCorreo)
				.ForeignKey("dbo.TblEmpresas", t => t.IntIdEmpresa)
				.Index(t => t.IntIdEmpresa)
				.Index(t => t.StrtipoCorreo);

			CreateTable(
				"dbo.TblTiposCorreo",
				c => new
				{
					StrIdTipoCorreo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdTipoCorreo);

			CreateTable(
				"dbo.TblPresupuesto",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					StrCuenta = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSubCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTotal = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor3 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor4 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor5 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor6 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor7 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor8 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor9 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor10 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor11 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor12 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor13 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.StrCuenta, t.StrSucursal, t.StrCCosto, t.StrSubCCosto })
				.ForeignKey("dbo.TblSucursales", t => new { t.IntEmpresa, t.StrSucursal }, cascadeDelete: true)
				.ForeignKey("dbo.TblSubCCosto", t => new { t.IntEmpresa, t.StrSubCCosto })
				.ForeignKey("dbo.TblPlanContablePCGA", t => new { t.IntEmpresa, t.StrCuenta })
				.ForeignKey("dbo.TblEmpresas", t => t.IntEmpresa)
				.ForeignKey("dbo.TblCCosto", t => new { t.IntEmpresa, t.StrCCosto })
				.Index(t => new { t.IntEmpresa, t.StrSucursal })
				.Index(t => new { t.IntEmpresa, t.StrSubCCosto })
				.Index(t => new { t.IntEmpresa, t.StrCuenta })
				.Index(t => new { t.IntEmpresa, t.StrCCosto });

			CreateTable(
				"dbo.TblPlanContablePCGA",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrIdCuenta = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 100, unicode: false),
					IntTercero = c.Short(nullable: false),
					IntSaldoTercero = c.Short(nullable: false),
					IntTercero2 = c.Short(nullable: false),
					IntSaldoTercero2 = c.Short(nullable: false),
					IntReferencia = c.Short(nullable: false),
					IntSaldoRef = c.Short(nullable: false),
					IntSucursal = c.Short(nullable: false),
					IntSubCCosto = c.Short(nullable: false),
					IntCCosto = c.Short(nullable: false),
					IntActivoFijo = c.Short(nullable: false),
					IntBase = c.Short(nullable: false),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntBase2 = c.Short(nullable: false),
					IntEstado = c.Short(nullable: false),
					StrCuentaEQ = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrIdCuenta });

			CreateTable(
				"dbo.TblDetalleDocumentosGastos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntRegistro = c.Int(nullable: false),
					StrCuentaNIIF = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCuentaPCGA = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCcosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSubCcosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero2 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrActivo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrReferencia = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntBase = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntBase2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntTRet = c.String(nullable: false, maxLength: 50, unicode: false),
					IntVrRet = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntTIva = c.String(nullable: false, maxLength: 50, unicode: false),
					IntVrIva = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntTRIva = c.String(nullable: false, maxLength: 50, unicode: false),
					IntVrRIva = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntNaturaleza = c.Int(nullable: false),
					StrDetalle = c.String(maxLength: 500, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.IntRegistro })
				.ForeignKey("dbo.TblPlanContableNIIF", t => new { t.IntEmpresa, t.StrCuentaNIIF })
				.ForeignKey("dbo.TblSucursales", t => new { t.IntEmpresa, t.StrSucursal })
				.ForeignKey("dbo.TblSubCCosto", t => new { t.IntEmpresa, t.StrSubCcosto })
				.ForeignKey("dbo.TblPlanContablePCGA", t => new { t.IntEmpresa, t.StrCuentaPCGA })
				.ForeignKey("dbo.TblCCosto", t => new { t.IntEmpresa, t.StrCcosto })
				.ForeignKey("dbo.TblDocumentos", t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento }, cascadeDelete: true)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => new { t.IntEmpresa, t.StrCuentaNIIF })
				.Index(t => new { t.IntEmpresa, t.StrSucursal })
				.Index(t => new { t.IntEmpresa, t.StrSubCcosto })
				.Index(t => new { t.IntEmpresa, t.StrCuentaPCGA })
				.Index(t => new { t.IntEmpresa, t.StrCcosto })
				.Index(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento })
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblPlanContableNIIF",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrIdCuenta = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 100, unicode: false),
					IntTercero = c.Short(nullable: false),
					IntSaldoTercero = c.Short(nullable: false),
					IntTercero2 = c.Short(nullable: false),
					IntSaldoTercero2 = c.Short(nullable: false),
					IntReferencia = c.Short(nullable: false),
					IntSaldoRef = c.Short(nullable: false),
					IntSucursal = c.Short(nullable: false),
					IntSubCCosto = c.Short(nullable: false),
					IntCCosto = c.Short(nullable: false),
					IntActivoFijo = c.Short(nullable: false),
					IntBase = c.Short(nullable: false),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntBase2 = c.Short(nullable: false),
					IntEstado = c.Short(nullable: false),
					StrCuentaEQ = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrIdCuenta });

			CreateTable(
				"dbo.TblDetallePagos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTipoRecibo = c.String(nullable: false, maxLength: 50, unicode: false),
					IntRecibo = c.Int(nullable: false),
					IntRegistro = c.Int(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntCuota = c.Int(nullable: false),
					StrConcepto = c.String(maxLength: 50, unicode: false),
					StrGrupo = c.String(maxLength: 50, unicode: false),
					StrTipoCartera = c.String(maxLength: 50, unicode: false),
					IntPago = c.Decimal(nullable: false, precision: 18, scale: 5, storeType: "numeric"),
					IntGrupo = c.Short(nullable: false),
					IntDocRef = c.String(maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero2 = c.String(nullable: false, maxLength: 50, unicode: false),
					IntNaturaleza = c.Int(nullable: false),
					StrCuentaNIIF = c.String(maxLength: 50, unicode: false),
					StrCuentaPCGA = c.String(maxLength: 50, unicode: false),
					IntBase = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntBase2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrSucursal = c.String(maxLength: 50, unicode: false),
					StrCCosto = c.String(maxLength: 50, unicode: false),
					StrSubCCosto = c.String(maxLength: 50, unicode: false),
					StrDetalle = c.String(maxLength: 500, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTipoRecibo, t.IntRecibo, t.IntRegistro })
				.ForeignKey("dbo.TblConceptosPago", t => t.StrConcepto)
				.ForeignKey("dbo.TblSucursales", t => new { t.IntEmpresa, t.StrSucursal })
				.ForeignKey("dbo.TblSubCCosto", t => new { t.IntEmpresa, t.StrSubCCosto })
				.ForeignKey("dbo.TblPlanContableNIIF", t => new { t.IntEmpresa, t.StrCuentaNIIF })
				.ForeignKey("dbo.TblPlanContablePCGA", t => new { t.IntEmpresa, t.StrCuentaPCGA })
				.ForeignKey("dbo.TblDocPagos", t => new { t.IntEmpresa, t.IntTipoRecibo, t.IntRecibo }, cascadeDelete: true)
				.ForeignKey("dbo.TblCCosto", t => new { t.IntEmpresa, t.StrCCosto })
				.ForeignKey("dbo.TblDocumentos", t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento })
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => new { t.IntEmpresa, t.StrSucursal })
				.Index(t => new { t.IntEmpresa, t.StrSubCCosto })
				.Index(t => new { t.IntEmpresa, t.StrCuentaNIIF })
				.Index(t => new { t.IntEmpresa, t.StrCuentaPCGA })
				.Index(t => new { t.IntEmpresa, t.IntTipoRecibo, t.IntRecibo })
				.Index(t => new { t.IntEmpresa, t.StrCCosto })
				.Index(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento })
				.Index(t => t.StrConcepto)
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblConceptosPago",
				c => new
				{
					StrIdConceptoPago = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntTipoConcepto = c.Short(),
					StrCuentaNIIF = c.String(maxLength: 50, unicode: false),
					StrCuentaPCGA = c.String(maxLength: 50, unicode: false),
					IntOperacion = c.Int(),
					IntCartera = c.Short(),
					IntComision = c.Int(),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntActualizaValor = c.Short(nullable: false),
					IntValidasaldocartera = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdConceptoPago);

			CreateTable(
				"dbo.TblSubCCosto",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrIdSubCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntEstado = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrIdSubCCosto });

			CreateTable(
				"dbo.TblDetalleDocumentos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLote = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTalla = c.String(nullable: false, maxLength: 50, unicode: false),
					StrColor = c.String(nullable: false, maxLength: 50, unicode: false),
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSerie = c.String(nullable: false, maxLength: 100, unicode: false),
					StrSerie1 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrUbicacion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSerie2 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSerie3 = c.String(nullable: false, maxLength: 50, unicode: false),
					IntId = c.Int(nullable: false, identity: true),
					IntCantidadDoc = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric"),
					IntCantidad = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric"),
					StrUnidad = c.String(nullable: false, maxLength: 6, unicode: false),
					IntFactor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValorUnitario = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValorTotal = c.Decimal(nullable: false, precision: 20, scale: 5, storeType: "numeric"),
					IntPorDescuento = c.Decimal(nullable: false, precision: 17, scale: 10, storeType: "numeric"),
					IntValorDescuento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValorIva = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVrImpuesto1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValorCosto = c.Decimal(nullable: false, precision: 20, scale: 5, storeType: "numeric"),
					IntValorUnitarioW = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntDocRefD = c.Int(nullable: false),
					IntCostoAgregado = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntReteFte = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntSaldoI = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVUSaldoI = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntSaldoF = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVUSaldoF = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					DatFecha1 = c.DateTime(),
					DatFecha2 = c.DateTime(),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSubCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion1 = c.String(maxLength: 500, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrVinculado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrVendedor = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTipo = c.Short(nullable: false),
					IntImpresion = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
					IntGratis = c.Boolean(nullable: false),
					IntVlrBaseImpto = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntBienCubierto = c.Short(nullable: false),
					StrActivoFijo = c.String(nullable: false, maxLength: 50, unicode: false),
					IntRegistroTransporte = c.Boolean(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.StrProducto, t.StrLote, t.StrTalla, t.StrColor, t.IntBodega, t.StrSerie, t.StrSerie1, t.StrUbicacion })
				.ForeignKey("dbo.TblLotes", t => new { t.StrProducto, t.StrLote, t.StrTalla, t.StrColor })
				.ForeignKey("dbo.TblPresentacion", t => new { t.StrProducto, t.StrUnidad })
				.ForeignKey("dbo.TblSucursales", t => new { t.IntEmpresa, t.StrSucursal })
				.ForeignKey("dbo.TblSubCCosto", t => new { t.IntEmpresa, t.StrSubCCosto })
				.ForeignKey("dbo.TblProductos", t => t.StrProducto)
				.ForeignKey("dbo.TblCCosto", t => new { t.IntEmpresa, t.StrCCosto })
				.ForeignKey("dbo.TblBodegas", t => t.IntBodega)
				.ForeignKey("dbo.TblDocumentos", t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.StrSucursal })
				.Index(t => new { t.IntEmpresa, t.StrSubCCosto })
				.Index(t => new { t.IntEmpresa, t.StrCCosto })
				.Index(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento })
				.Index(t => new { t.StrProducto, t.StrLote, t.StrTalla, t.StrColor })
				.Index(t => new { t.StrProducto, t.StrUnidad })
				.Index(t => t.IntBodega);

			CreateTable(
				"dbo.TblDetalleListaChequeo",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLote = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTalla = c.String(nullable: false, maxLength: 50, unicode: false),
					StrColor = c.String(nullable: false, maxLength: 50, unicode: false),
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSerie = c.String(nullable: false, maxLength: 100, unicode: false),
					StrSerie1 = c.String(nullable: false, maxLength: 50, unicode: false),
					IntItem = c.Int(nullable: false),
					StrNotas = c.String(maxLength: 500, unicode: false),
					StrDescripcion = c.String(maxLength: 500, unicode: false),
					StrReferencia = c.String(maxLength: 50, unicode: false),
					StrReferencia1 = c.String(maxLength: 50, unicode: false),
					StrPParametro1 = c.String(maxLength: 50, unicode: false),
					StrCaracteristica1 = c.String(maxLength: 50, unicode: false),
					StrCaracteristica2 = c.String(maxLength: 50, unicode: false),
					StrCaracteristica3 = c.String(maxLength: 50, unicode: false),
					StrCaracteristica4 = c.String(maxLength: 50, unicode: false),
					StrCaracteristica5 = c.String(maxLength: 50, unicode: false),
					Impresiones = c.Int(nullable: false),
					IntBodegaDes = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTransportador = c.String(nullable: false, maxLength: 50, unicode: false),
					StrContacto = c.String(maxLength: 50, unicode: false),
					StrNGuia = c.String(maxLength: 50, unicode: false),
					DatFecha = c.DateTime(),
					IdSeguridad = c.Guid(nullable: false),
					StrUbicacion = c.String(nullable: false, maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.StrProducto, t.StrLote, t.StrTalla, t.StrColor, t.IntBodega, t.StrSerie, t.StrSerie1, t.IntItem })
				.ForeignKey("dbo.TblDetalleDocumentos", t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.StrProducto, t.StrLote, t.StrTalla, t.StrColor, t.IntBodega, t.StrSerie, t.StrSerie1, t.StrUbicacion }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.StrProducto, t.StrLote, t.StrTalla, t.StrColor, t.IntBodega, t.StrSerie, t.StrSerie1, t.StrUbicacion });

			CreateTable(
				"dbo.TblLotes",
				c => new
				{
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLote = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTalla = c.String(nullable: false, maxLength: 50, unicode: false),
					StrColor = c.String(nullable: false, maxLength: 50, unicode: false),
					DatProduccion = c.DateTime(),
					IntDescuentoMax = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					DatVencimiento = c.DateTime(),
					StrDescripcion = c.String(maxLength: 255, unicode: false),
					IntFactor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrUbicacion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrUltUbicacion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrUsuarioUbico = c.String(nullable: false, maxLength: 50, unicode: false),
					IntPeso = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrEAN = c.String(maxLength: 50, unicode: false),
					StrSKU = c.String(maxLength: 50, unicode: false),
					IntId = c.Int(nullable: false, identity: true),
					IntDias = c.Int(),
					IntCotizacion = c.Int(),
					IntProceso = c.Int(),
					IdSeguridad = c.Guid(nullable: false),
					IntPrecio = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntOrden = c.Int(nullable: false),
					IntEstado = c.Short(nullable: false),
				})
				.PrimaryKey(t => new { t.StrProducto, t.StrLote, t.StrTalla, t.StrColor });

			CreateTable(
				"dbo.TblFisicoTmp",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLote = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTalla = c.String(nullable: false, maxLength: 50, unicode: false),
					StrColor = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false, storeType: "date"),
					StrUsuarioGra = c.String(nullable: false, maxLength: 50, unicode: false),
					IntFisico = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
				})
				.PrimaryKey(t => t.IntId)
				.ForeignKey("dbo.TblLotes", t => new { t.StrProducto, t.StrLote, t.StrTalla, t.StrColor }, cascadeDelete: true)
				.Index(t => new { t.StrProducto, t.StrLote, t.StrTalla, t.StrColor });

			CreateTable(
				"dbo.TblPresentacion",
				c => new
				{
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrUnidad = c.String(nullable: false, maxLength: 6, unicode: false),
					IntCantidad = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPrecio1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPrecio2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPrecio3 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPrecio4 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPrecio5 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPrecio6 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPrecio7 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPrecio8 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrProducto, t.StrUnidad })
				.ForeignKey("dbo.TblProductos", t => t.StrProducto, cascadeDelete: true)
				.Index(t => t.StrProducto);

			CreateTable(
				"dbo.TblSucursales",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrIdSucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntDato1 = c.Int(),
					IntEstado = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrIdSucursal });

			CreateTable(
				"dbo.TblVariablesDetalle",
				c => new
				{
					IntVariable = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCcosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSubCcosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrReferencia = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPresupuesto = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrAnalisisCausa = c.String(unicode: false),
					StrPropuesta = c.String(unicode: false),
					BolCumple = c.Boolean(nullable: false),
					BolReqAccion = c.Boolean(nullable: false),
					IntAccion = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntVariable, t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrSucursal, t.StrCcosto, t.StrSubCcosto, t.StrReferencia })
				.ForeignKey("dbo.TblVariables", t => t.IntVariable)
				.ForeignKey("dbo.TblSucursales", t => new { t.IntEmpresa, t.StrSucursal })
				.ForeignKey("dbo.TblSubCCosto", t => new { t.IntEmpresa, t.StrSubCcosto })
				.ForeignKey("dbo.TblEmpresas", t => t.IntEmpresa)
				.ForeignKey("dbo.TblCalendarioAdm", t => new { t.IntAno, t.IntPeriodo })
				.ForeignKey("dbo.TblCCosto", t => new { t.IntEmpresa, t.StrCcosto })
				.Index(t => t.IntVariable)
				.Index(t => new { t.IntEmpresa, t.StrSucursal })
				.Index(t => new { t.IntEmpresa, t.StrSubCcosto })
				.Index(t => new { t.IntEmpresa, t.StrCcosto })
				.Index(t => new { t.IntAno, t.IntPeriodo });

			CreateTable(
				"dbo.TblVariables",
				c => new
				{
					IntIdVariable = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntValor = c.Short(),
					StrDetalle = c.String(maxLength: 200, unicode: false),
					StrArea = c.String(maxLength: 50, unicode: false),
					StrFrecuencia = c.String(maxLength: 50, unicode: false),
					StrFuente = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdVariable);

			CreateTable(
				"dbo.TblRetRegimen",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTerceroReg = c.Short(nullable: false),
					IntTerceroResp05 = c.Boolean(nullable: false),
					IntTerceroResp07 = c.Boolean(nullable: false),
					IntTerceroResp09 = c.Boolean(nullable: false),
					IntTerceroGranC = c.Boolean(nullable: false),
					IntTerceroAutoR = c.Boolean(nullable: false),
					IntIva = c.Boolean(),
					IntRetIva = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					BolRetFuente = c.Boolean(),
					BolRetCree = c.Boolean(),
					IntRetIvaSubTotal = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntRetIca = c.Boolean(),
					IntRestaRetFte = c.Boolean(),
					IntRestaRetIva = c.Boolean(),
					IntRestaRetIca = c.Boolean(),
					IntPersonaReg = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntTerceroReg, t.IntTerceroResp05, t.IntTerceroResp07, t.IntTerceroResp09, t.IntTerceroGranC, t.IntTerceroAutoR })
				.ForeignKey("dbo.TblTransacciones", t => new { t.IntEmpresa, t.IntTransaccion }, cascadeDelete: true)
				.ForeignKey("dbo.TblEmpresas", t => t.IntEmpresa)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion });

			CreateTable(
				"dbo.TblTransacciones",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntIdTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntTipoTransaccion = c.Short(nullable: false),
					IntOperacionDoc = c.Int(nullable: false),
					IntFacturaE = c.Short(nullable: false),
					IntFactura = c.Short(nullable: false),
					IntPuntoVenta = c.Short(nullable: false),
					IntTipoDocumentoElectronico = c.Short(nullable: false),
					IntPagoF3 = c.Short(nullable: false),
					IntIva = c.Int(nullable: false),
					IntIvaIncluido = c.Short(nullable: false),
					IntIvaMonofasico = c.Short(nullable: false),
					IntManImpuesto1 = c.Short(nullable: false),
					IntBaseReteFteXTercero = c.Short(nullable: false),
					IntBaseReteIvaXTercero = c.Short(nullable: false),
					IntBaseReteCreeAIU = c.Short(nullable: false),
					IntActividadCreetercero = c.Short(nullable: false),
					IntPrecioUnitario = c.Short(nullable: false),
					IntCxC = c.Short(nullable: false),
					IntCxP = c.Short(nullable: false),
					IntRevCartera = c.Short(nullable: false),
					IntCarteraOtroPeriodo = c.Short(nullable: false),
					IntSoloNeto = c.Int(nullable: false),
					IntManCuotas = c.Short(nullable: false),
					IntIntervaloCuotas = c.Short(nullable: false),
					IntManInteres = c.Int(nullable: false),
					IntCapPorIntereses = c.Int(nullable: false),
					IntCapCartera = c.Short(nullable: false),
					IntDefaultCartera = c.Short(nullable: false),
					IntDctoRef = c.Short(nullable: false),
					IntValidaDocRef = c.Short(nullable: false),
					IntBodega = c.Short(nullable: false),
					IntBodegaDestino = c.Short(nullable: false),
					IntBodegaAux = c.Short(nullable: false),
					IntVendedor = c.Short(nullable: false),
					IntVendedorUsuario = c.Short(nullable: false),
					IntPedido = c.Int(nullable: false),
					IntGestionPedidos = c.Int(nullable: false),
					IntVinculado = c.Short(nullable: false),
					IntImagenes = c.Short(nullable: false),
					IntCasos = c.Short(),
					IntResumen = c.Short(nullable: false),
					IntValidaEstado = c.Short(nullable: false),
					IntImpresionLote = c.Short(nullable: false),
					IntEmailAuto = c.Short(nullable: false),
					IntEmailDependencia = c.Short(nullable: false),
					IntParametro1 = c.Short(),
					IntOpControlReferencia = c.Short(),
					IntControlReferencia = c.Int(nullable: false),
					IntPagos = c.Short(),
					IntForPagoDIAN = c.Short(),
					IntConceptoDocAdicional = c.Short(),
					IntGratis = c.Short(),
					IntVlrBaseImpto = c.Short(),
					IntTalla = c.Short(),
					IntColor = c.Short(),
					IntLote = c.Short(),
					IntManReferencia = c.Short(nullable: false),
					StrTextoReferencia = c.String(maxLength: 50, unicode: false),
					IntValReferencia = c.Short(nullable: false),
					IntCapturaTotal = c.Short(nullable: false),
					IntAjuste = c.Short(nullable: false),
					IntAjusteValor = c.Short(nullable: false),
					IntDescuento = c.Short(nullable: false),
					IntCampoProdDet = c.Short(nullable: false),
					IntBaseImptoDet = c.Short(nullable: false),
					IntCapturaDescuento = c.Short(nullable: false),
					IntCapPorDescuento = c.Short(nullable: false),
					IntDescuentoPrioridad1 = c.Short(nullable: false),
					IntDescuentoPrioridad2 = c.Short(nullable: false),
					IntDescuentoPrioridad3 = c.Short(nullable: false),
					IntDescMaxPrioridad1 = c.Short(nullable: false),
					IntDescMaxPrioridad2 = c.Short(nullable: false),
					IntDescMaxPrioridad3 = c.Short(nullable: false),
					IntDescMaxPrioridad4 = c.Short(nullable: false),
					IntDescuentoAplicacion = c.Short(nullable: false),
					IntValidaPorDescuento = c.Short(nullable: false),
					IntDescuentoFin = c.Short(nullable: false),
					IntDescuentoFinProd = c.Short(),
					IntTipoCosteo = c.Short(nullable: false),
					IntMuestraCosto = c.Short(nullable: false),
					IntMuestraExistencias = c.Short(nullable: false),
					IntCapturaCosto = c.Short(nullable: false),
					IntIvaenCosto = c.Short(nullable: false),
					IntMuestra = c.Short(nullable: false),
					StrPrefijo = c.String(maxLength: 50, unicode: false),
					StrResolucion = c.String(maxLength: 80, unicode: false),
					DatFechaAprob = c.DateTime(),
					DatFechaResol = c.DateTime(),
					DatFechaIniResol = c.DateTime(),
					IntDocI = c.Int(nullable: false),
					IntDocF = c.Int(nullable: false),
					StrNumResolucion = c.String(maxLength: 80, unicode: false),
					StrIdSetDian = c.String(maxLength: 50, unicode: false),
					StrClaveTecnicaDIAN = c.String(maxLength: 150, unicode: false),
					IntControlRangos = c.Short(nullable: false),
					IntAvisoRango = c.Int(nullable: false),
					IntAvisoRangoDias = c.Int(nullable: false),
					IntMandatario = c.Short(nullable: false),
					IntManejaAnexos = c.Short(nullable: false),
					IntVersionFe = c.Short(nullable: false),
					IntEstadoFacturaE = c.Short(nullable: false),
					IntDocRefDian = c.Short(),
					InDespatchReference = c.Short(),
					IntAdditionalReference = c.Short(),
					IntFechaAdditionalReference = c.Short(),
					IntReceiptDocument = c.Short(),
					IntAgrupaDetalle = c.Short(nullable: false),
					StrObservaciones = c.String(maxLength: 255, unicode: false),
					IntObservacionTercero = c.Int(nullable: false),
					IntManConsecutivo = c.Short(nullable: false),
					IntControlCambios = c.Short(nullable: false),
					IntManLista = c.Short(nullable: false),
					IntCantidadUno = c.Short(nullable: false),
					IntCantidadMinima = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntMuestraCantidad = c.Short(nullable: false),
					IntManFactor = c.Short(nullable: false),
					IntCalculoFactor = c.Short(nullable: false),
					StrFactorTexto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntNoCantidadFactor = c.Short(nullable: false),
					IntFactorFactor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntTotalCantidadXFactor = c.Short(nullable: false),
					IntValidaCantidadFactor = c.Short(nullable: false),
					IntAsignaFactor = c.Int(nullable: false),
					IntControlExistencias = c.Int(nullable: false),
					IntManEvento = c.Short(nullable: false),
					IntManSerie = c.Short(nullable: false),
					IntIncrementaSerie = c.Short(nullable: false),
					IntManSerie1 = c.Short(nullable: false),
					IntManSerie2 = c.Short(nullable: false),
					IntManSerie3 = c.Short(nullable: false),
					IntManDocRefD = c.Short(nullable: false),
					IntManEnsamble = c.Short(nullable: false),
					IntTrEnsamble = c.String(maxLength: 50, unicode: false),
					IntTipoEnsamble = c.Short(nullable: false),
					IntEnsamblexBodega = c.Short(nullable: false),
					IntManMenudeo = c.Short(nullable: false),
					IntPermiteAjuste = c.Short(nullable: false),
					IntTransaccionPedido = c.String(maxLength: 50, unicode: false),
					IntTipoComprobante = c.String(maxLength: 50, unicode: false),
					IntVisible = c.Short(nullable: false),
					IntProductoProduccion = c.Short(nullable: false),
					IntCantidadProduccion = c.Int(nullable: false),
					IntVrUnitarioProduccion = c.Int(nullable: false),
					IntPermitePago = c.Short(nullable: false),
					IntTipoReciboPago = c.String(maxLength: 50, unicode: false),
					StrConceptoPago = c.String(maxLength: 50, unicode: false),
					StrTipoCarteraDiferencia = c.String(maxLength: 50, unicode: false),
					IntBloqueaPagoNoTercero = c.Short(nullable: false),
					IntIncluyeProductoEnsamble = c.Short(nullable: false),
					IntActualizaIvaIncluido = c.Short(nullable: false),
					IntActualizaConsecutivo = c.Int(nullable: false),
					IntPlazoDoc = c.Int(nullable: false),
					IntTotalesManual = c.Short(nullable: false),
					IntTipoPedido = c.Short(nullable: false),
					IntCausacion = c.Short(nullable: false),
					IntTerceroRfcia = c.Short(nullable: false),
					StrNombreTerceroRef = c.String(maxLength: 50, unicode: false),
					StrTipoTerceroRef = c.String(maxLength: 50, unicode: false),
					IntBasesTerceroReferencia = c.Short(nullable: false),
					IntGenDocumento = c.Short(nullable: false),
					IntGenDocumentoCar = c.Short(nullable: false),
					IntTransaccionGenDocumento = c.String(maxLength: 50, unicode: false),
					IntPorcentajeGen = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntDocumentoAuxTerceroAux = c.Int(nullable: false),
					StrMonedaDocAux = c.String(maxLength: 50, unicode: false),
					IntFecha1 = c.Short(nullable: false),
					IntFecha2 = c.Short(nullable: false),
					IntFormatoFecha = c.Int(nullable: false),
					IntManReferencia2 = c.Short(nullable: false),
					StrTextoReferencia2 = c.String(maxLength: 50, unicode: false),
					IntManReferencia3 = c.Short(nullable: false),
					StrTextoReferencia3 = c.String(maxLength: 50, unicode: false),
					IntReferenciaDatosLote = c.Short(nullable: false),
					IntSmartPdfAdjunto = c.Short(nullable: false),
					StrCampania = c.String(maxLength: 50, unicode: false),
					IntFletes = c.Short(nullable: false),
					IntFleteNoBases = c.Short(nullable: false),
					IntFleteXCiudad = c.Short(nullable: false),
					IntManejaPuntos = c.Short(nullable: false),
					DatVencePuntos = c.DateTime(storeType: "date"),
					IntMuestraTexto1 = c.Int(nullable: false),
					IntAnchoRef1 = c.Short(nullable: false),
					IntUtilidad = c.Int(nullable: false),
					IntCapturaEncabezado = c.Short(nullable: false),
					IntManClase = c.Short(nullable: false),
					IntLocalEnc = c.Short(nullable: false),
					IntInicial = c.Int(nullable: false),
					StrBodegaDef = c.String(maxLength: 50, unicode: false),
					StrBodegaDDef = c.String(maxLength: 50, unicode: false),
					StrTerceroDef = c.String(maxLength: 50, unicode: false),
					StrClaseDef = c.String(maxLength: 50, unicode: false),
					StrFPAnticiposDef = c.String(maxLength: 50, unicode: false),
					StrCCostoDef = c.String(maxLength: 50, unicode: false),
					StrSubCCostoDef = c.String(maxLength: 50, unicode: false),
					StrSucursalesDef = c.String(maxLength: 50, unicode: false),
					StrTransaccionDef = c.String(maxLength: 50, unicode: false),
					StrFormaDePagoDef = c.String(maxLength: 50, unicode: false),
					StrConceptoDocAdicionalDef = c.String(maxLength: 50, unicode: false),
					StrTipoCarteraDef = c.String(maxLength: 50, unicode: false),
					IntFinal = c.Int(nullable: false),
					IntDiferencia = c.Int(nullable: false),
					IntValidaPrecio1 = c.Short(nullable: false),
					IntManSucursal = c.Short(nullable: false),
					IntManCCosto = c.Short(nullable: false),
					IntManSubCCosto = c.Short(nullable: false),
					IntContFecha = c.Short(nullable: false),
					IntFechas = c.Short(nullable: false),
					StrFecha1 = c.String(maxLength: 50, unicode: false),
					StrFecha2 = c.String(maxLength: 50, unicode: false),
					StrFecha3 = c.String(maxLength: 50, unicode: false),
					StrFecha4 = c.String(maxLength: 50, unicode: false),
					StrFechaDif = c.String(maxLength: 50, unicode: false),
					IntBloqueaPrecioMenorCosto = c.Short(nullable: false),
					IntListaPreciosMinimo = c.Short(nullable: false),
					IntCantidadHoras = c.Short(nullable: false),
					IntTipoEvento = c.Short(nullable: false),
					IntMoneda = c.Short(nullable: false),
					IntCargarF8 = c.Short(nullable: false),
					IntCCostoDet = c.Short(nullable: false),
					IntImportar = c.Short(nullable: false),
					IntCostoAlImportar = c.Short(nullable: false),
					IntManMoneda = c.Short(nullable: false),
					IntSucursalDet = c.Short(nullable: false),
					IntSubCCostoDet = c.Short(nullable: false),
					IntVendedorDet = c.Short(nullable: false),
					IntTerceroDet = c.Short(nullable: false),
					IntVinculadoDet = c.Short(nullable: false),
					IntAlfaRef2 = c.Short(nullable: false),
					IntAlfaRef3 = c.Short(nullable: false),
					IntCuadre = c.Int(nullable: false),
					IntValParametro1 = c.Short(nullable: false),
					IntValParametro2 = c.Short(nullable: false),
					IntValParametro3 = c.Short(nullable: false),
					IntValParametro4 = c.Short(nullable: false),
					StrValParametro1 = c.String(maxLength: 50, unicode: false),
					StrValParametro2 = c.String(maxLength: 50, unicode: false),
					StrValParametro3 = c.String(maxLength: 50, unicode: false),
					StrValParametro4 = c.String(maxLength: 50, unicode: false),
					IntPorValParametro1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorValParametro2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorValParametro3 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorValParametro4 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntAplicaValParametro1 = c.Short(),
					IntAplicaValParametro2 = c.Short(),
					IntAplicaValParametro3 = c.Short(),
					IntAplicaValParametro4 = c.Short(),
					StrDescDianVal1 = c.String(maxLength: 50, unicode: false),
					StrDescDianVal2 = c.String(maxLength: 50, unicode: false),
					StrDescDianVal3 = c.String(maxLength: 50, unicode: false),
					StrDescDianVal4 = c.String(maxLength: 50, unicode: false),
					IntEditableValor1 = c.Short(),
					IntEditableValor2 = c.Short(),
					IntEditableValor3 = c.Short(),
					IntEditableValor4 = c.Short(),
					IntPorOrigen1 = c.Int(nullable: false),
					IntPorMaximo = c.Int(nullable: false),
					IntSumValaTotal = c.Short(nullable: false),
					IntAfectaCosto = c.Short(nullable: false),
					IntControlFechaLote = c.Short(nullable: false),
					IntMensajeMAx = c.Short(nullable: false),
					IntMensajeMin = c.Short(nullable: false),
					IntBloqueoFecha = c.Short(nullable: false),
					IntControlPeriodo = c.Short(nullable: false),
					IntBodegaDet = c.Short(nullable: false),
					IntFormaPagoCap = c.Short(nullable: false),
					IntManReferencia1 = c.Short(nullable: false),
					StrTextoReferencia1 = c.String(maxLength: 50, unicode: false),
					IntAlfaRef1 = c.Short(nullable: false),
					IntCargaDescripcion1 = c.Short(nullable: false),
					IntFormatoFactura = c.Int(nullable: false),
					IntFormato1 = c.Short(nullable: false),
					IntFormato2 = c.Short(nullable: false),
					IntImprimeCant0 = c.Short(nullable: false),
					StrPagoAbr = c.String(maxLength: 1, unicode: false),
					IntTipoPago = c.Int(nullable: false),
					IntNit = c.Short(nullable: false),
					IntTercero2Detalle = c.Short(nullable: false),
					IntDetalle = c.Short(nullable: false),
					IntMuestraCxcYCxp = c.Short(nullable: false),
					IntMonedaPago = c.Short(nullable: false),
					IntManCartera = c.Short(nullable: false),
					IntBase = c.Short(nullable: false),
					IntCuenta = c.Short(nullable: false),
					IntComision = c.Short(nullable: false),
					IntTerceroDefecto = c.Short(nullable: false),
					IntAccion = c.Int(nullable: false),
					IntTipoReciboAux = c.String(maxLength: 50, unicode: false),
					IntCambiar = c.Short(nullable: false),
					IntBeneficiario = c.Short(nullable: false),
					IntOrigenConceptoPago = c.Short(nullable: false),
					IntDocRefF9 = c.Short(nullable: false),
					StrComprobante = c.String(maxLength: 50, unicode: false),
					IntCostoAgregado = c.Short(nullable: false),
					IntValidaCantidad = c.Int(nullable: false),
					IntUndMedida = c.Int(nullable: false),
					IntCambiaVrUnitario = c.Short(),
					IntRegrabaDoc = c.Short(),
					IntValidaCosto = c.Int(nullable: false),
					IntDecimalesDet = c.Short(nullable: false),
					IntDecimalesCartera = c.Short(nullable: false),
					IntDecimalesTotales = c.Short(nullable: false),
					IntActPosVenta = c.Short(nullable: false),
					IntManPresupuesto = c.Int(),
					IntEstado = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
					IntPermitePedidoCero = c.Short(nullable: false),
					IntBtnTerminar = c.Short(nullable: false),
					IntManUbicacion = c.Short(nullable: false),
					IntValorPagoPasarela = c.Short(nullable: false),
					IntAccionGestionPedido = c.Short(nullable: false),
					IntExtensionDIAN = c.Short(nullable: false),
					IntCostoAValidar = c.Short(nullable: false),
					IntCostoXEtapas = c.Short(nullable: false),
					IntOrigenPrecioUnitario = c.Short(nullable: false),
					StrTextoFormatoMovil = c.String(maxLength: 500, unicode: false),
					IntPosicionTextoFormatoMovil = c.Boolean(nullable: false),
					IntFormatoMovil = c.Short(nullable: false),
					IntEnvioGratis = c.Boolean(nullable: false),
					IntPagoContraEntrega = c.Boolean(nullable: false),
					IntRecoleccionTienda = c.Boolean(nullable: false),
					IntPaqueteTienda = c.Boolean(nullable: false),
					IntManejaEnvio = c.Boolean(nullable: false),
					IntPlazoDesFinanciero = c.Short(nullable: false),
					IntFormaPagoDian = c.Short(nullable: false),
					IntSincronizaWS = c.Boolean(nullable: false),
					IntAlertaAnexos = c.Short(nullable: false),
					IntEditAlertaCasos = c.Short(nullable: false),
					IntEdadxFechaPago = c.Short(nullable: false),
					IntActivoFijo = c.Boolean(nullable: false),
					IntControlUVT = c.Int(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntIdTransaccion });

			CreateTable(
				"dbo.TblFormatosTransaccion",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntFormato = c.Int(nullable: false),
					StrLinea = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrTransaccion, t.IntFormato })
				.ForeignKey("dbo.TblTransacciones", t => new { t.IntEmpresa, t.StrTransaccion }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.StrTransaccion });

			CreateTable(
				"dbo.TblParametrosContabilidadAdm",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntCabeza = c.Int(nullable: false),
					IntId = c.Int(nullable: false),
					IntTipo = c.Short(nullable: false),
					IntValor = c.String(maxLength: 50, unicode: false),
					StrFPago = c.String(maxLength: 50, unicode: false),
					IntTipoTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntRegimenTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntResp05 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrParametro1Tercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTarActividad = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCartera = c.String(maxLength: 50, unicode: false),
					StrVendedor = c.String(maxLength: 50, unicode: false),
					StrLinea = c.String(maxLength: 100, unicode: false),
					StrIva = c.String(maxLength: 50, unicode: false),
					StrImpuesto1 = c.String(maxLength: 50, unicode: false),
					StrIRetFte = c.String(maxLength: 50, unicode: false),
					StrSucursalF = c.String(maxLength: 50, unicode: false),
					StrCCostoF = c.String(maxLength: 100, unicode: false),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrNaturaleza = c.Int(),
					StrCuentaPCGA = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCuentaNIIF = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					IntOriCCosto = c.Int(),
					StrCCosto = c.String(nullable: false, maxLength: 100, unicode: false),
					StrSubCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDocumento = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDocRef = c.String(nullable: false, maxLength: 50, unicode: false),
					StrNit = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero2 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrAgrupar = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDetalle = c.String(maxLength: 50, unicode: false),
					IntBase = c.String(maxLength: 50, unicode: false),
					IntBase2 = c.String(maxLength: 50, unicode: false),
					IntVigente = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntCabeza, t.IntId })
				.ForeignKey("dbo.TblTransacciones", t => new { t.IntEmpresa, t.IntTransaccion }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion });

			CreateTable(
				"dbo.TblRecaudos",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntEmpresa = c.Short(),
					DatFecha = c.DateTime(storeType: "date"),
					StrBanco = c.String(maxLength: 50, unicode: false),
					IntTransaccion = c.String(maxLength: 50, unicode: false),
					StrReferencia = c.String(maxLength: 50, unicode: false),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 2, storeType: "numeric"),
					StrProcedencia = c.String(maxLength: 50, unicode: false),
					StrMedios = c.String(maxLength: 50, unicode: false),
					IntNroOperacion = c.Int(nullable: false),
					IntAutorizacion = c.Int(nullable: false),
					IntCodigoEntidad = c.Int(nullable: false),
					IntCodigoSucursal = c.Int(nullable: false),
					IntSecuencia = c.Int(nullable: false),
					StrCausalDev = c.String(maxLength: 50, unicode: false),
					StrReferencia1 = c.String(maxLength: 100, unicode: false),
					StrDetalle = c.String(maxLength: 200, unicode: false),
					StrParametroDoc = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntId)
				.ForeignKey("dbo.TblDocParametro1", t => t.StrParametroDoc)
				.ForeignKey("dbo.TblTransacciones", t => new { t.IntEmpresa, t.IntTransaccion })
				.ForeignKey("dbo.TblBancos", t => t.StrBanco)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion })
				.Index(t => t.StrBanco)
				.Index(t => t.StrParametroDoc);

			CreateTable(
				"dbo.TblDocParametro1",
				c => new
				{
					StrIdCodigo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdCodigo)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblSaldoPedidos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrVinculado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSerie1 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLote = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTalla = c.String(nullable: false, maxLength: 50, unicode: false),
					StrColor = c.String(nullable: false, maxLength: 50, unicode: false),
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumentoRef = c.String(nullable: false, maxLength: 50, unicode: false),
					IntId = c.Int(nullable: false),
					IntValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPedidoInicial = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntSaldoAnterior = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPorDescuento = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorTotal = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntFactor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.IntTransaccion, t.IntDocumento, t.StrTercero, t.StrVinculado, t.StrProducto, t.StrSerie1, t.StrLote, t.StrTalla, t.StrColor, t.IntBodega, t.IntDocumentoRef })
				.ForeignKey("dbo.TblTransacciones", t => new { t.IntEmpresa, t.IntTransaccion })
				.ForeignKey("dbo.TblProductos", t => t.StrProducto, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion })
				.Index(t => t.StrProducto);

			CreateTable(
				"dbo.TblTransaccionesCaja",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntIdTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdCaja = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntIdTransaccion, t.StrIdCaja })
				.ForeignKey("dbo.TblTransacciones", t => new { t.IntEmpresa, t.IntIdTransaccion }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntIdTransaccion });

			CreateTable(
				"dbo.TblTransaccionesRestriccion",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTipo = c.Int(nullable: false),
					StrValor = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValor = c.Int(nullable: false),
					IntAccion = c.Short(nullable: false),
					StrMensaje = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrTransaccion, t.IntTipo, t.StrValor, t.IntValor })
				.ForeignKey("dbo.TblTransacciones", t => new { t.IntEmpresa, t.StrTransaccion }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.StrTransaccion });

			CreateTable(
				"dbo.TblTransaccionUsuario",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTipo = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTipo, t.IntTransaccion, t.StrUsuario })
				.ForeignKey("dbo.TblTransacciones", t => new { t.IntEmpresa, t.IntTransaccion }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion });

			CreateTable(
				"dbo.TblSaldosBancos",
				c => new
				{
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrBanco = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEmpresa = c.Short(nullable: false),
					IntSaldoI = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntSaldoF = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntAno, t.IntPeriodo, t.StrBanco, t.IntEmpresa })
				.ForeignKey("dbo.TblEmpresas", t => t.IntEmpresa)
				.ForeignKey("dbo.TblCalendarioAdm", t => new { t.IntAno, t.IntPeriodo })
				.ForeignKey("dbo.TblBancos", t => t.StrBanco)
				.Index(t => new { t.IntAno, t.IntPeriodo })
				.Index(t => t.StrBanco)
				.Index(t => t.IntEmpresa);

			CreateTable(
				"dbo.TblVendedores",
				c => new
				{
					StrIdVendedor = c.String(nullable: false, maxLength: 50, unicode: false),
					StrNombre = c.String(maxLength: 50, unicode: false),
					StrCargo = c.String(maxLength: 50, unicode: false),
					StrCedula = c.String(maxLength: 50, unicode: false),
					StrSupervisor = c.String(maxLength: 50, unicode: false),
					IntListaPrecios = c.Short(),
					StrReferencia = c.String(maxLength: 50, unicode: false),
					StrPwd = c.String(maxLength: 10, unicode: false),
					IntEstado = c.Short(nullable: false),
					StrVendDato1 = c.String(maxLength: 50, unicode: false),
					StrSucursal = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdVendedor);

			CreateTable(
				"dbo.TblOportunidadesEntradas",
				c => new
				{
					IdEntrada = c.Int(nullable: false, identity: true),
					BolSexo = c.Int(nullable: false),
					StrEdad = c.String(nullable: false, maxLength: 50, unicode: false),
					StrReferenciaLinea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrReferenciaMarca = c.String(nullable: false, maxLength: 50, unicode: false),
					StrPresupuesto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntArticuloPara = c.Int(),
					StrVendedor = c.String(nullable: false, maxLength: 50, unicode: false),
					StrFuente = c.String(maxLength: 50, unicode: false),
					StrOportunidad = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IdEntrada)
				.ForeignKey("dbo.TblFuentes", t => t.StrFuente)
				.ForeignKey("dbo.TblReferenciaLinea", t => t.StrReferenciaLinea)
				.ForeignKey("dbo.TblReferenciaMarca", t => t.StrReferenciaMarca)
				.ForeignKey("dbo.TblOportunidades", t => t.StrOportunidad)
				.ForeignKey("dbo.TblOportunidadesEdades", t => t.StrEdad)
				.ForeignKey("dbo.TblOportunidadesPresupuesto", t => t.StrPresupuesto)
				.ForeignKey("dbo.TblVendedores", t => t.StrVendedor)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => t.StrEdad)
				.Index(t => t.StrReferenciaLinea)
				.Index(t => t.StrReferenciaMarca)
				.Index(t => t.StrPresupuesto)
				.Index(t => t.StrVendedor)
				.Index(t => t.StrFuente)
				.Index(t => t.StrOportunidad)
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblFuentes",
				c => new
				{
					IdFuente = c.String(nullable: false, maxLength: 50, unicode: false),
					Descripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IdFuente);

			CreateTable(
				"dbo.TblOportunidades",
				c => new
				{
					IdOportunidad = c.String(nullable: false, maxLength: 50, unicode: false),
					Empresa = c.Int(),
					Nombre = c.String(maxLength: 50, unicode: false),
					Direccion = c.String(maxLength: 100, unicode: false),
					Telefono = c.String(maxLength: 50, unicode: false),
					StrCelular = c.String(maxLength: 50, unicode: false),
					Email = c.String(maxLength: 50, unicode: false),
					Contacto = c.String(maxLength: 50, unicode: false),
					Cargo = c.String(maxLength: 50, unicode: false),
					Emailcontacto = c.String(maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					Usuario = c.String(maxLength: 50, unicode: false),
					Interes = c.String(maxLength: 50, unicode: false),
					Fecha = c.DateTime(storeType: "smalldatetime"),
					CierreEst = c.DateTime(storeType: "smalldatetime"),
					PrActual = c.String(maxLength: 50, unicode: false),
					Satisfaccion = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					Fuente = c.String(maxLength: 50, unicode: false),
					Vendedor = c.String(maxLength: 50, unicode: false),
					Parametro1 = c.String(maxLength: 50, unicode: false),
					Parametro2 = c.String(maxLength: 50, unicode: false),
					PrCompetidor = c.String(maxLength: 50, unicode: false),
					Presupuesto = c.Int(),
					Estado = c.String(maxLength: 50, unicode: false),
					FechaCierre = c.DateTime(storeType: "smalldatetime"),
					Resultado = c.String(maxLength: 50, unicode: false),
					Causa = c.String(maxLength: 50, unicode: false),
					Observaciones = c.String(maxLength: 2000, unicode: false),
					Contacto2 = c.String(maxLength: 50, unicode: false),
					TelContacto2 = c.String(maxLength: 50, unicode: false),
					StrCrmParametro1 = c.String(maxLength: 50, unicode: false),
					StrCrmParametro2 = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IdOportunidad)
				.ForeignKey("dbo.TblEstado", t => t.Estado)
				.ForeignKey("dbo.TblCausas", t => t.Causa)
				.ForeignKey("dbo.TblCrmParametro1", t => t.StrCrmParametro1)
				.ForeignKey("dbo.TblCrmParametro2", t => t.StrCrmParametro2)
				.ForeignKey("dbo.TblResultados", t => t.Resultado)
				.Index(t => t.Estado)
				.Index(t => t.Resultado)
				.Index(t => t.Causa)
				.Index(t => t.StrCrmParametro1)
				.Index(t => t.StrCrmParametro2);

			CreateTable(
				"dbo.TblCausas",
				c => new
				{
					StrIdCausa = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Int(),
					IntEstado = c.Short(nullable: false),
					IntVisibilidad = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdCausa);

			CreateTable(
				"dbo.TblEventos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntIdEvento = c.Int(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					DatFecha = c.DateTime(),
					StrTercero = c.String(maxLength: 50, unicode: false),
					Oportunidad = c.String(maxLength: 50, unicode: false),
					StrSolicito = c.String(maxLength: 150, unicode: false),
					StrRecibio = c.String(maxLength: 50, unicode: false),
					StrAtendio = c.String(maxLength: 50, unicode: false),
					StrUsuarioAsignado = c.String(maxLength: 50, unicode: false),
					StrUsuarioCerro = c.String(maxLength: 50, unicode: false),
					DatFechaSol = c.DateTime(),
					StrReferencia = c.String(maxLength: 50, unicode: false),
					StrTipoEventoI = c.String(maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 1000, unicode: false),
					StrDiagnostico = c.String(maxLength: 50, unicode: false),
					DatFechaDiagnostico = c.DateTime(),
					DatFechaCerro = c.DateTime(),
					DatFechaUltAct = c.DateTime(),
					DatFechaProy = c.DateTime(),
					DatFecha2 = c.DateTime(),
					DatFecha3 = c.DateTime(),
					DatFecha4 = c.DateTime(),
					StrSolucion = c.String(maxLength: 1000, unicode: false),
					StrCausa = c.String(maxLength: 50, unicode: false),
					StrArea = c.String(maxLength: 50, unicode: false),
					StrTiempo = c.String(maxLength: 50, unicode: false),
					IntValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntActualizado = c.Short(),
					IntPrioridad = c.Short(),
					StrTipoEvento = c.String(maxLength: 50, unicode: false),
					IntNivel = c.Short(),
					IntEstado = c.String(maxLength: 50, unicode: false),
					StrVersion = c.String(maxLength: 50, unicode: false),
					IntReqAccion = c.Short(),
					IntAccion = c.Int(),
					IntSatisfaccion = c.Short(),
					IntEnvioEmail = c.Short(),
					IntEventoOrigen = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
					DatFechaInicio = c.DateTime(),
					StrParametro4 = c.String(maxLength: 50, unicode: false),
					IntPorAvance = c.Int(),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntIdEvento })
				.ForeignKey("dbo.TblTiposEvento", t => t.StrTipoEvento)
				.ForeignKey("dbo.TblEstado", t => t.IntEstado)
				.ForeignKey("dbo.TblNivelEvento", t => t.IntNivel)
				.ForeignKey("dbo.TblPrioridadesEventos", t => t.IntPrioridad)
				.ForeignKey("dbo.TblReferencias", t => t.StrReferencia)
				.ForeignKey("dbo.TblVersiones", t => t.StrVersion)
				.ForeignKey("dbo.TblCausas", t => t.StrCausa)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero, cascadeDelete: true)
				.Index(t => t.StrTercero)
				.Index(t => t.StrReferencia)
				.Index(t => t.StrCausa)
				.Index(t => t.IntPrioridad)
				.Index(t => t.StrTipoEvento)
				.Index(t => t.IntNivel)
				.Index(t => t.IntEstado)
				.Index(t => t.StrVersion);

			CreateTable(
				"dbo.TblDetalleEventos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntEvento = c.Int(nullable: false),
					IntId = c.Int(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					StrActividad = c.String(maxLength: 50, unicode: false),
					IdCita = c.Int(),
					DatFecha = c.DateTime(nullable: false),
					DatFechaF = c.DateTime(),
					StrAtendio = c.String(maxLength: 50, unicode: false),
					StrDetalle = c.String(maxLength: 1000, unicode: false),
					IntEstadoEvento = c.String(maxLength: 50, unicode: false),
					IntNivel = c.Short(),
					StrTipoEvento = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
					StrUsuarioEmail = c.String(maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntEvento, t.IntId })
				.ForeignKey("dbo.TblEventos", t => new { t.IntEmpresa, t.IntEvento }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntEvento });

			CreateTable(
				"dbo.TblEstado",
				c => new
				{
					IntIdEstado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntEstado = c.Short(nullable: false),
					IntVisibilidad = c.Short(nullable: false),
					IntEditar = c.Short(nullable: false),
					IntFecha = c.Short(nullable: false),
					IntColor = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdEstado);

			CreateTable(
				"dbo.TblEstadosXTipoEvento",
				c => new
				{
					StrTipoEvento = c.String(nullable: false, maxLength: 50, unicode: false),
					StrEstado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntOrden = c.Int(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrTipoEvento, t.StrEstado })
				.ForeignKey("dbo.TblTiposEvento", t => t.StrTipoEvento)
				.ForeignKey("dbo.TblEstado", t => t.StrEstado)
				.Index(t => t.StrTipoEvento)
				.Index(t => t.StrEstado);

			CreateTable(
				"dbo.TblTiposEvento",
				c => new
				{
					StrIdTipo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Short(nullable: false),
					IntControl = c.Short(nullable: false),
					IntValor = c.Int(nullable: false),
					IntEstado = c.Short(nullable: false),
					IntVisibilidad = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdTipo);

			CreateTable(
				"dbo.TblNivelEvento",
				c => new
				{
					IntIdNivel = c.Short(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntEstado = c.Short(nullable: false),
					IntVisibilidad = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdNivel);

			CreateTable(
				"dbo.TblPrioridadesEventos",
				c => new
				{
					IntIdCodigo = c.Short(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntColor = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdCodigo);

			CreateTable(
				"dbo.TblReferencias",
				c => new
				{
					StrIdReferencia = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 200, unicode: false),
					StrMarca = c.String(maxLength: 50, unicode: false),
					StrModelo = c.String(maxLength: 50, unicode: false),
					StrSerie = c.String(maxLength: 50, unicode: false),
					StrMotor = c.String(maxLength: 50, unicode: false),
					StrChasis = c.String(maxLength: 50, unicode: false),
					StrCapacidad = c.String(maxLength: 50, unicode: false),
					StrMastil = c.String(maxLength: 50, unicode: false),
					DatFecha = c.DateTime(),
					StrProveedor = c.String(maxLength: 50, unicode: false),
					IntValidacion = c.Short(nullable: false),
					StrTipoCombustible = c.String(maxLength: 50, unicode: false),
					IntControl = c.Int(),
					IntControlActual = c.Int(),
					IntControlMes = c.Int(),
					DatFechaControl = c.DateTime(),
					StrLinea = c.String(maxLength: 50, unicode: false),
					StrAnoFab = c.String(maxLength: 4, unicode: false),
					DatFecha1 = c.DateTime(),
					DatFecha2 = c.DateTime(),
					DatFecha3 = c.DateTime(),
					DatFecha4 = c.DateTime(),
					IntMarcado = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdReferencia)
				.ForeignKey("dbo.TblReferenciaLinea", t => t.StrLinea)
				.ForeignKey("dbo.TblReferenciaMarca", t => t.StrMarca)
				.Index(t => t.StrMarca)
				.Index(t => t.StrLinea);

			CreateTable(
				"dbo.TblEncCabeza",
				c => new
				{
					IntEncuesta = c.Int(nullable: false),
					IntNroEncuesta = c.Int(nullable: false),
					StrTercero = c.String(maxLength: 50, unicode: false),
					StrReferencia = c.String(maxLength: 50, unicode: false),
					StrUsuario = c.String(maxLength: 50, unicode: false),
					DatFecha = c.DateTime(),
					StrRespondio = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEncuesta, t.IntNroEncuesta })
				.ForeignKey("dbo.TblEncuestas", t => t.IntEncuesta)
				.ForeignKey("dbo.TblUsuarios", t => t.StrUsuario, cascadeDelete: true)
				.ForeignKey("dbo.TblReferencias", t => t.StrReferencia, cascadeDelete: true)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => t.IntEncuesta)
				.Index(t => t.StrTercero)
				.Index(t => t.StrReferencia)
				.Index(t => t.StrUsuario);

			CreateTable(
				"dbo.TblEncDetalle",
				c => new
				{
					IntEncuesta = c.Int(nullable: false),
					IntNroEncuesta = c.Int(nullable: false),
					IntTipoPregunta = c.Int(nullable: false),
					IntPregunta = c.Int(nullable: false),
					IntCalificacion = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					StrObservacion = c.String(maxLength: 255, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEncuesta, t.IntNroEncuesta, t.IntTipoPregunta, t.IntPregunta })
				.ForeignKey("dbo.TblEncCabeza", t => new { t.IntEncuesta, t.IntNroEncuesta }, cascadeDelete: true)
				.Index(t => new { t.IntEncuesta, t.IntNroEncuesta });

			CreateTable(
				"dbo.TblEncuestas",
				c => new
				{
					IntEncuesta = c.Int(nullable: false),
					IntTipoEncuesta = c.Int(),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntEncuesta)
				.ForeignKey("dbo.TblEncTipoEncuestas", t => t.IntTipoEncuesta)
				.Index(t => t.IntTipoEncuesta);

			CreateTable(
				"dbo.TblEncTipoEncuestas",
				c => new
				{
					IntIdTipoEncuesta = c.Int(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdTipoEncuesta);

			CreateTable(
				"dbo.TblUsuarios",
				c => new
				{
					StrIdUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					StrNombre = c.String(nullable: false, maxLength: 50, unicode: false),
					StrClave = c.String(maxLength: 256, unicode: false),
					StrMail = c.String(maxLength: 200, unicode: false),
					IntPerfil = c.Short(nullable: false),
					IntMensajeEnNuevo = c.Short(nullable: false),
					IntExportacion = c.Short(nullable: false),
					IntImpresionDos = c.Int(nullable: false),
					StrImpresora = c.String(maxLength: 150, unicode: false),
					IntCargarDatos = c.Short(nullable: false),
					StrMoneda = c.String(maxLength: 50, unicode: false),
					StrArea = c.String(maxLength: 50, unicode: false),
					StrVendedor = c.String(maxLength: 50, unicode: false),
					IntCosto = c.Short(nullable: false),
					IntAnulaDocumentos = c.Short(nullable: false),
					IntEliminaDocumentos = c.Short(nullable: false),
					IntCapturaImpresora = c.Short(nullable: false),
					IntEmpresaAd = c.Short(nullable: false),
					IntAnoAd = c.Short(nullable: false),
					IntPeriodoAd = c.Short(nullable: false),
					IntEstadoAd = c.Short(nullable: false),
					StrEstacionAd = c.String(maxLength: 50, unicode: false),
					DatUaAd = c.DateTime(),
					IntEmpresaCo = c.Short(nullable: false),
					IntAnoCo = c.Short(nullable: false),
					IntPeriodoCo = c.Short(nullable: false),
					IntEstadoCo = c.Short(nullable: false),
					StrEstacionCo = c.String(maxLength: 50, unicode: false),
					DatUaCo = c.DateTime(),
					IntModoCo = c.Short(nullable: false),
					IntEmpresaNo = c.Short(nullable: false),
					IntAnoNo = c.Short(nullable: false),
					IntPeriodoNo = c.Short(nullable: false),
					IntEstadoNo = c.Short(nullable: false),
					StrEstacionNo = c.String(maxLength: 50, unicode: false),
					DatUaNo = c.DateTime(),
					IntEmpresaPo = c.Short(nullable: false),
					IntAnoPo = c.Short(nullable: false),
					IntPeriodoPo = c.Short(nullable: false),
					IntEstadoPo = c.Short(nullable: false),
					StrEstacionPo = c.String(maxLength: 50, unicode: false),
					DatUaPo = c.DateTime(),
					StrTerceroSmart = c.String(maxLength: 50, unicode: false),
					Grafico = c.Short(nullable: false),
					ImgUsuario = c.Binary(),
					ColorUsuario = c.Int(nullable: false),
					IntEstadoUsuario = c.Short(nullable: false),
					ExportarInformes = c.Short(nullable: false),
					OtrosUsuarios = c.Short(nullable: false),
					IntProcesos = c.Short(nullable: false),
					IntTiempo = c.Int(nullable: false),
					IntUsuarioExterno = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
					IdToken = c.Guid(),
					DatFechaToken = c.DateTime(),
					DatFechaSeguridad = c.DateTime(),
					IntClick = c.Short(nullable: false),
					StrCelular = c.String(maxLength: 50, unicode: false),
					StrNombreRemitente = c.String(maxLength: 50, unicode: false),
					StrEmailRemitente = c.String(maxLength: 50, unicode: false),
					IntEnvioEmail = c.Int(nullable: false, defaultValue: 0),
				})
				.PrimaryKey(t => t.StrIdUsuario);

			CreateTable(
				"dbo.TblCitas",
				c => new
				{
					IdCita = c.Int(nullable: false, identity: true),
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(maxLength: 50, unicode: false),
					StrVinculado = c.String(nullable: false, maxLength: 50, unicode: false),
					Oportunidad = c.String(maxLength: 50, unicode: false),
					StrActividad = c.String(maxLength: 50, unicode: false),
					StrParametro1 = c.String(maxLength: 50, unicode: false),
					IntEvento = c.Int(),
					DatInicio = c.DateTime(),
					DatFinal = c.DateTime(),
					IntEstado = c.Short(),
					IntClasificacion = c.Int(),
					BitAgendar = c.Boolean(),
					BitTodoDia = c.Boolean(),
					BitRecordar = c.Boolean(),
					BitVolverRecordar = c.Boolean(),
					StrObservaciones = c.String(maxLength: 1000, unicode: false),
					StrUsuarioCreo = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFechaCreo = c.DateTime(nullable: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IdCita)
				.ForeignKey("dbo.TblUsuarios", t => t.StrUsuario)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero, cascadeDelete: true)
				.Index(t => t.StrUsuario)
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblHistoricoClics",
				c => new
				{
					IntIdConsulta = c.Int(nullable: false, identity: true),
					IntEmpresa = c.Short(nullable: false),
					DatFechaConsulta = c.DateTime(nullable: false),
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					IntUsuarioTipo = c.Short(nullable: false),
					StrTercero = c.String(maxLength: 50, unicode: false),
					StrFiltroBusqueda = c.String(nullable: false, maxLength: 50, unicode: false),
					IntStockActual = c.Decimal(nullable: false, precision: 17, scale: 2, storeType: "numeric"),
					IntVentas = c.Decimal(nullable: false, precision: 17, scale: 2, storeType: "numeric"),
					IntCompras = c.Decimal(nullable: false, precision: 17, scale: 2, storeType: "numeric"),
					DatFechaInforme = c.DateTime(),
					StrUsuarioInforme = c.String(maxLength: 50, unicode: false),
					StrIdentificadorClic = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdConsulta)
				.ForeignKey("dbo.TblUsuarios", t => t.StrUsuario)
				.Index(t => t.StrUsuario);

			CreateTable(
				"dbo.TblOpcXUsuario",
				c => new
				{
					Aplicacion = c.Int(nullable: false),
					Opcion = c.String(nullable: false, maxLength: 50, unicode: false),
					Usuario = c.String(nullable: false, maxLength: 50, unicode: false),
					Activado = c.Boolean(nullable: false),
					Editar = c.Boolean(nullable: false),
					Ingresar = c.Boolean(nullable: false),
					Eliminar = c.Boolean(nullable: false),
					Anular = c.Boolean(nullable: false),
					Imprimir = c.Boolean(nullable: false),
					Gestion = c.Boolean(nullable: false),
					Servicios = c.Boolean(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.Aplicacion, t.Opcion, t.Usuario })
				.ForeignKey("dbo.TblOpciones", t => new { t.Aplicacion, t.Opcion }, cascadeDelete: true)
				.ForeignKey("dbo.TblUsuarios", t => t.Usuario, cascadeDelete: true)
				.Index(t => new { t.Aplicacion, t.Opcion })
				.Index(t => t.Usuario);

			CreateTable(
				"dbo.TblOpciones",
				c => new
				{
					Aplicacion = c.Int(nullable: false),
					IdOpcion = c.String(nullable: false, maxLength: 50, unicode: false),
					Descripcion = c.String(maxLength: 255, unicode: false),
					Menu = c.String(maxLength: 50, unicode: false),
					Edicion = c.Int(nullable: false),
					control = c.String(maxLength: 50, unicode: false),
					OpcionPadre = c.String(maxLength: 50, unicode: false),
					IdImagen = c.Int(nullable: false),
					Auditoria = c.Boolean(nullable: false),
					IntActual = c.Short(nullable: false),
					IntHabAuditoria = c.Short(nullable: false),
					StrUrl = c.String(maxLength: 255, unicode: false),
					StrClaseCss = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.Aplicacion, t.IdOpcion });

			CreateTable(
				"dbo.TblOpcXPerfil",
				c => new
				{
					Aplicacion = c.Int(nullable: false),
					Opcion = c.String(nullable: false, maxLength: 50, unicode: false),
					Perfil = c.String(nullable: false, maxLength: 50, unicode: false),
					Activado = c.Boolean(nullable: false),
					Editar = c.Boolean(nullable: false),
					Ingresar = c.Boolean(nullable: false),
					Eliminar = c.Boolean(nullable: false),
					Anular = c.Boolean(nullable: false),
					Imprimir = c.Boolean(nullable: false),
					Gestion = c.Boolean(nullable: false),
					Servicios = c.Boolean(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.Aplicacion, t.Opcion, t.Perfil })
				.ForeignKey("dbo.TblOpciones", t => new { t.Aplicacion, t.Opcion }, cascadeDelete: true)
				.Index(t => new { t.Aplicacion, t.Opcion });

			CreateTable(
				"dbo.TblUsuariosCaja",
				c => new
				{
					StrIdCaja = c.String(nullable: false, maxLength: 50, unicode: false),
					strIdUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrIdCaja, t.strIdUsuario })
				.ForeignKey("dbo.TblUsuarios", t => t.strIdUsuario, cascadeDelete: true)
				.Index(t => t.strIdUsuario);

			CreateTable(
				"dbo.TblUsuariosMesas",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrMesa = c.String(nullable: false, maxLength: 50, unicode: false),
					StrEstablecimiento = c.String(nullable: false, maxLength: 50, unicode: false),
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrMesa, t.StrEstablecimiento, t.StrUsuario })
				.ForeignKey("dbo.TblUsuarios", t => t.StrUsuario)
				.Index(t => t.StrUsuario);

			CreateTable(
				"dbo.TblUsuariosXPerfil",
				c => new
				{
					Perfil = c.String(nullable: false, maxLength: 50, unicode: false),
					Usuario = c.String(nullable: false, maxLength: 50, unicode: false),
					Activado = c.Short(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.Perfil, t.Usuario })
				.ForeignKey("dbo.TblUsuarios", t => t.Usuario, cascadeDelete: true)
				.Index(t => t.Usuario);

			CreateTable(
				"dbo.TblReferenciaLinea",
				c => new
				{
					StrIdReferenciaLinea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdReferenciaLinea);

			CreateTable(
				"dbo.TblReferenciaMarca",
				c => new
				{
					StrIdReferenciaMarca = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdReferenciaMarca);

			CreateTable(
				"dbo.TblReferenciasTercero",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					StrReferencia = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFechaI = c.DateTime(nullable: false),
					StrCodLic = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFechaF = c.DateTime(),
					IntDocumento = c.Int(),
					StrComentario = c.String(maxLength: 50, unicode: false),
					StrEspecificaciones = c.String(maxLength: 1000, unicode: false),
					IntCantidad = c.Int(nullable: false),
					IntMes = c.Int(nullable: false),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntRenovacion = c.Boolean(),
					IdSeguridad = c.Guid(nullable: false),
					StrVendedor = c.String(nullable: false, maxLength: 50, unicode: false),
					IntVinculado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValorContrato = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrReferencia, t.StrTercero, t.DatFechaI })
				.ForeignKey("dbo.TblReferencias", t => t.StrReferencia, cascadeDelete: true)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero, cascadeDelete: true)
				.Index(t => t.StrReferencia)
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblVersiones",
				c => new
				{
					StrIdVersion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntEstado = c.Short(nullable: false),
					IntVisibilidad = c.Short(nullable: false),
					DatFecha = c.DateTime(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdVersion);

			CreateTable(
				"dbo.TblAplicativosActualizacion",
				c => new
				{
					IntIdAplicativo = c.Int(nullable: false),
					StrVersion = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntIdAplicativo, t.StrVersion })
				.ForeignKey("dbo.TblAplicativos", t => t.IntIdAplicativo)
				.ForeignKey("dbo.TblVersiones", t => t.StrVersion)
				.Index(t => t.IntIdAplicativo)
				.Index(t => t.StrVersion);

			CreateTable(
				"dbo.TblAplicativos",
				c => new
				{
					IntIdAplicativo = c.Int(nullable: false),
					IntEmpresa = c.Int(),
					StrCod = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntAplicativo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrReferencia = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEdicion = c.Int(nullable: false),
					IntNroCompanias = c.Int(nullable: false),
					IntNroEmpresas = c.Int(nullable: false),
					IntNroEstaciones = c.Int(nullable: false),
					IntNroAccesos = c.Int(nullable: false),
					DatFecha = c.DateTime(),
					DatFechaFin = c.DateTime(),
					IntEstacionesComprados = c.Int(nullable: false),
					IntEtapa = c.Int(nullable: false),
					IntTipo = c.Int(nullable: false),
					IntEstado = c.Int(nullable: false),
					DatFechaAct = c.DateTime(),
					StrIp = c.String(maxLength: 200, unicode: false),
					StrSerial = c.String(maxLength: 50, unicode: false),
					StrObservacionVerificacion = c.String(unicode: false),
					Borrar = c.String(maxLength: 1, fixedLength: true),
					StrDP1 = c.String(maxLength: 50, unicode: false),
					StrDPS1 = c.String(maxLength: 50, unicode: false),
					StrTerceroDP1 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTerceroDPS1 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrObservaciones = c.String(maxLength: 255, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
					StrIpWeb = c.String(maxLength: 200, unicode: false),
				})
				.PrimaryKey(t => t.IntIdAplicativo);

			CreateTable(
				"dbo.TblEstacionesLic",
				c => new
				{
					IntIdEstacion = c.Int(nullable: false),
					IntIdAplicativo = c.Int(),
					StrNombre = c.String(maxLength: 50, unicode: false),
					StrPIN = c.String(maxLength: 50, unicode: false),
					DatFecha = c.DateTime(),
					IntEstado = c.Int(),
					IntAccesos = c.Int(),
					StrLog = c.String(unicode: false),
					IntVersionBd = c.String(maxLength: 50, unicode: false),
					DatFechaAct = c.DateTime(),
					StrObservacionVerificacion = c.String(unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdEstacion)
				.ForeignKey("dbo.TblAplicativos", t => t.IntIdAplicativo, cascadeDelete: true)
				.Index(t => t.IntIdAplicativo);

			CreateTable(
				"dbo.TblCrmParametro1",
				c => new
				{
					StrIdParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdParametro);

			CreateTable(
				"dbo.TblCrmParametro2",
				c => new
				{
					StrIdParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdParametro);

			CreateTable(
				"dbo.TblResultados",
				c => new
				{
					IdResultado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IdResultado);

			CreateTable(
				"dbo.TblOportunidadesEdades",
				c => new
				{
					StrIdOportunidadesEdades = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdOportunidadesEdades);

			CreateTable(
				"dbo.TblOportunidadesPresupuesto",
				c => new
				{
					StrIdOportunidadesPresupuesto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdOportunidadesPresupuesto);

			CreateTable(
				"dbo.TblParametrosComisiones",
				c => new
				{
					StrVendedor = c.String(nullable: false, maxLength: 50, unicode: false),
					IntNro = c.Int(nullable: false),
					StrTipo = c.String(maxLength: 50, unicode: false),
					IntValorVenta = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntComVenta = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValorRecaudo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntComRecaudo1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntRango1 = c.Short(nullable: false),
					IntComRecaudo2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntRango2 = c.Short(nullable: false),
					IntComRecaudo3 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntRango3 = c.Short(nullable: false),
					IntComRecaudo4 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntRango4 = c.Short(nullable: false),
					IntComRecaudo5 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntRango5 = c.Short(nullable: false),
					IntComRecaudo6 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntRango6 = c.Short(nullable: false),
					IntComRecaudo7 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntRango7 = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrVendedor, t.IntNro })
				.ForeignKey("dbo.TblVendedores", t => t.StrVendedor, cascadeDelete: true)
				.Index(t => t.StrVendedor);

			CreateTable(
				"dbo.TblVinculados",
				c => new
				{
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntIdVinculado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrNombre = c.String(maxLength: 150, unicode: false),
					StrDireccion = c.String(maxLength: 80, unicode: false),
					StrZona = c.String(maxLength: 50, unicode: false),
					StrSector = c.String(maxLength: 50, unicode: false),
					StrBarrio = c.String(maxLength: 50, unicode: false),
					StrTelefono = c.String(maxLength: 50, unicode: false),
					StrVendedor = c.String(maxLength: 50, unicode: false),
					IntTipoTercero = c.String(maxLength: 50, unicode: false),
					StrContacto = c.String(maxLength: 50, unicode: false),
					StrEan = c.String(maxLength: 50, unicode: false),
					IntCupo = c.Int(),
					StrMail = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
					IntEstado = c.Short(nullable: false),
					StrBodega = c.String(nullable: false, maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => new { t.StrTercero, t.IntIdVinculado })
				.ForeignKey("dbo.TblVendedores", t => t.StrVendedor)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero, cascadeDelete: true)
				.Index(t => t.StrTercero)
				.Index(t => t.StrVendedor);

			CreateTable(
				"dbo.TblNetos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Int(nullable: false),
					IntDocumento = c.Int(nullable: false),
					IntNomina = c.Short(nullable: false),
					intValorPagos = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					intValorDeducciones = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					intValorNetos = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntFormaPago = c.Short(),
					StrEntidadF = c.String(maxLength: 50, unicode: false),
					StrDocumento = c.String(maxLength: 50, unicode: false),
					StrValorLetras = c.String(maxLength: 255, unicode: false),
					IntRiesgoAFP = c.Short(nullable: false),
					StrBancoOr = c.String(maxLength: 50, unicode: false),
					IntSalario = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.IntContrato, t.IntDocumento, t.IntNomina })
				.ForeignKey("dbo.TblCalendarioNom", t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.ForeignKey("dbo.TblBancos", t => t.StrBancoOr)
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.Index(t => t.StrEmpleado)
				.Index(t => t.StrBancoOr);

			CreateTable(
				"dbo.TblCalendarioNom",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					DatFechaInicial = c.DateTime(),
					DatFechaFinal = c.DateTime(),
					IntHoras = c.Short(),
					IntMes = c.Short(),
					IntEvento = c.Short(),
					IntDias = c.Short(),
					IntFestivos = c.Short(),
					IntHorasBaseTL = c.Short(),
					IntFestivosTL = c.Short(),
					StrTexto1 = c.String(maxLength: 100, unicode: false),
					StrTexto2 = c.String(maxLength: 100, unicode: false),
					IntNovedadesP = c.Int(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo });

			CreateTable(
				"dbo.TblDeducciones",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Int(nullable: false),
					IntNomina = c.Short(nullable: false),
					intValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.IntContrato, t.IntNomina })
				.ForeignKey("dbo.TblCalendarioNom", t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.Index(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblLiquidacion",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Int(nullable: false),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					DatFecha = c.DateTime(nullable: false),
					DatFechaInicial = c.DateTime(nullable: false),
					IntNomina = c.Short(nullable: false),
					DatFechaFinal = c.DateTime(nullable: false),
					IntHorasW = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					intHoras = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					intValor = c.Decimal(nullable: false, precision: 17, scale: 0, storeType: "numeric"),
					IntSaldo = c.Decimal(nullable: false, precision: 17, scale: 0, storeType: "numeric"),
					IntCuota = c.Decimal(nullable: false, precision: 17, scale: 0, storeType: "numeric"),
					IntSaldoAnt = c.Decimal(nullable: false, precision: 17, scale: 0, storeType: "numeric"),
					StrSucursal = c.String(maxLength: 50, unicode: false),
					StrCCosto = c.String(maxLength: 50, unicode: false),
					StrSubCCosto = c.String(maxLength: 50, unicode: false),
					IntBase = c.Decimal(nullable: false, precision: 17, scale: 0, storeType: "numeric"),
					intAcu = c.Decimal(nullable: false, precision: 17, scale: 0, storeType: "numeric"),
					IntTasa = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntOrigen = c.Short(nullable: false),
					StrObservaciones = c.String(maxLength: 250),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.IntContrato, t.StrConcepto, t.IntDocumento, t.DatFecha, t.DatFechaInicial, t.IntNomina })
				.ForeignKey("dbo.TblConceptosNom", t => t.StrConcepto)
				.ForeignKey("dbo.TblCalendarioNom", t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.Index(t => t.StrEmpleado)
				.Index(t => t.StrConcepto);

			CreateTable(
				"dbo.TblConceptosNom",
				c => new
				{
					StrIdConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntRecargo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntTipoConcepto = c.Short(nullable: false),
					IntOperacion = c.Int(nullable: false),
					IntFormaLiquida = c.Short(nullable: false),
					IntValorBase = c.Int(nullable: false),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntRecargoFestivo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntBase = c.Int(nullable: false),
					IntCtaCte = c.Short(nullable: false),
					IntControlSaldo = c.Short(nullable: false),
					IntRestaHorasBase = c.Short(nullable: false),
					StrConceptoDed = c.String(maxLength: 50, unicode: false),
					IntPrioridad = c.Short(nullable: false),
					IntPeriodicidad = c.Short(nullable: false),
					StrUnidad = c.String(nullable: false, maxLength: 6, unicode: false),
					StrGrupoUGPP = c.String(nullable: false, maxLength: 50, unicode: false),
					IntLiquidaPorEmpleado = c.Short(nullable: false),
					IntGrupo = c.Short(nullable: false),
					IntTipoAusentismo = c.Short(nullable: false),
					IntOperacionHoras = c.Int(nullable: false),
					IntEstado = c.Short(nullable: false),
					IntHaceBase1 = c.Short(nullable: false),
					IntHaceBase2 = c.Short(nullable: false),
					IntHaceBase3 = c.Short(nullable: false),
					IntHaceBase4 = c.Short(nullable: false),
					IntHaceBase5 = c.Short(nullable: false),
					IntHaceBase6 = c.Short(nullable: false),
					IntHaceBase7 = c.Short(nullable: false),
					IntHaceBase8 = c.Short(nullable: false),
					IntHaceBase9 = c.Short(nullable: false),
					IntHaceBase10 = c.Short(nullable: false),
					IntHaceBase11 = c.Short(nullable: false),
					IntHaceBaseH1 = c.Short(nullable: false),
					IntHaceBaseH2 = c.Short(nullable: false),
					IntHaceBaseH3 = c.Short(nullable: false),
					IntHaceBaseH4 = c.Short(nullable: false),
					IntHaceBaseH5 = c.Short(nullable: false),
					IntHaceBaseH6 = c.Short(nullable: false),
					IntHaceBaseH7 = c.Short(nullable: false),
					IntHaceBaseH8 = c.Short(nullable: false),
					IntHaceBaseH9 = c.Short(nullable: false),
					IntHaceBaseH10 = c.Short(nullable: false),
					IntHaceBaseH11 = c.Short(nullable: false),
					IntHaceBaseFestivos = c.Short(nullable: false),
					IntHaceBaseOtrosIBC = c.Short(nullable: false),
					StrPeriodicidad = c.String(maxLength: 50, unicode: false),
					StrDescripcionPago = c.String(maxLength: 150, unicode: false),
					StrBeneficiarioPago = c.String(maxLength: 150, unicode: false),
					IntPorcentajeBase = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorBaseParaFiscales = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
					StrCodigoDian = c.String(maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => t.StrIdConcepto)
				.ForeignKey("dbo.TblGruposUGPP", t => t.StrGrupoUGPP)
				.ForeignKey("dbo.TblTipoConceptosNom", t => t.IntTipoConcepto)
				.ForeignKey("dbo.TblUnidades", t => t.StrUnidad)
				.Index(t => t.IntTipoConcepto)
				.Index(t => t.StrUnidad)
				.Index(t => t.StrGrupoUGPP);

			CreateTable(
				"dbo.TblConceptoEmpleado",
				c => new
				{
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrConcepto, t.StrEmpleado })
				.ForeignKey("dbo.TblConceptosNom", t => t.StrConcepto)
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => t.StrConcepto)
				.Index(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblGruposUGPP",
				c => new
				{
					StrIdGrupoUGPP = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntAgrupa = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdGrupoUGPP);

			CreateTable(
				"dbo.TblLiqConceptos",
				c => new
				{
					StrConceptoPPal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrConceptoLiq = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrConceptoPPal, t.StrConceptoLiq })
				.ForeignKey("dbo.TblConceptosNom", t => t.StrConceptoPPal)
				.Index(t => t.StrConceptoPPal);

			CreateTable(
				"dbo.TblNoLiquidables",
				c => new
				{
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrRegimen = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCargo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSucursal = c.String(maxLength: 50, unicode: false),
					StrCCosto = c.String(maxLength: 50, unicode: false),
					StrSubCCosto = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrConcepto, t.StrRegimen, t.StrCargo, t.StrEmpleado })
				.ForeignKey("dbo.TblConceptosNom", t => t.StrConcepto)
				.Index(t => t.StrConcepto);

			CreateTable(
				"dbo.TblNovedadesG",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Int(nullable: false),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					DatFecha = c.DateTime(nullable: false),
					DatFechaInicial = c.DateTime(nullable: false),
					DatFechaFinal = c.DateTime(nullable: false),
					StrSucursal = c.String(maxLength: 50, unicode: false),
					StrCCosto = c.String(maxLength: 50, unicode: false),
					StrSubCCosto = c.String(maxLength: 50, unicode: false),
					IntHorasW = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntHoras = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntAcu = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntOrigen = c.Short(nullable: false),
					StrObservaciones = c.String(maxLength: 250, unicode: false),
					IntProceso = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.IntContrato, t.StrConcepto, t.IntDocumento })
				.ForeignKey("dbo.TblConceptosNom", t => t.StrConcepto)
				.ForeignKey("dbo.TblCalendarioNom", t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => t.StrEmpleado)
				.Index(t => t.StrConcepto)
				.Index(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo });

			CreateTable(
				"dbo.TblNovedadesP",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Int(nullable: false),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					DatFecha = c.DateTime(nullable: false),
					IntNomina = c.Short(nullable: false),
					DatFechaInicial = c.DateTime(nullable: false),
					DatFechaFinal = c.DateTime(nullable: false),
					StrSucursal = c.String(maxLength: 50, unicode: false),
					StrCCosto = c.String(maxLength: 50, unicode: false),
					StrSubCCosto = c.String(maxLength: 50, unicode: false),
					IntHorasW = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntHoras = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntAcu = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntOrigen = c.Short(nullable: false),
					StrObservaciones = c.String(maxLength: 250, unicode: false),
					IntProceso = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.IntContrato, t.StrConcepto, t.IntDocumento, t.DatFecha, t.IntNomina })
				.ForeignKey("dbo.TblConceptosNom", t => t.StrConcepto)
				.ForeignKey("dbo.TblCalendarioNom", t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.Index(t => t.StrEmpleado)
				.Index(t => t.StrConcepto);

			CreateTable(
				"dbo.TblNovedadesTurnoG",
				c => new
				{
					IntTurno = c.Int(nullable: false),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					DatFecha = c.DateTime(nullable: false),
					DatFechaInicial = c.DateTime(nullable: false),
					DatFechaFinal = c.DateTime(nullable: false),
					StrSucursal = c.String(maxLength: 50, unicode: false),
					StrCCosto = c.String(maxLength: 50, unicode: false),
					StrSubCCosto = c.String(maxLength: 50, unicode: false),
					IntHorasW = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntHoras = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntAcu = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntOrigen = c.Short(nullable: false),
					StrObservaciones = c.String(maxLength: 250, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntTurno, t.StrConcepto, t.IntDocumento })
				.ForeignKey("dbo.TblTurnos", t => t.IntTurno)
				.ForeignKey("dbo.TblConceptosNom", t => t.StrConcepto)
				.Index(t => t.IntTurno)
				.Index(t => t.StrConcepto);

			CreateTable(
				"dbo.TblTurnos",
				c => new
				{
					IntIdTurno = c.Int(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntHoraI = c.String(maxLength: 50, unicode: false),
					IntHoraF = c.String(maxLength: 50, unicode: false),
					IntHorasBase = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntTrabajaFestivos = c.Short(),
					IntCompensaFestivos = c.Short(),
					IntBaseFactura = c.Short(),
					IntTiempoTurno = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntTiempo = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
					IntDescanso = c.Short(),
				})
				.PrimaryKey(t => t.IntIdTurno);

			CreateTable(
				"dbo.TblNovedadesTurnoP",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					IntTurno = c.Int(nullable: false),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					DatFecha = c.DateTime(nullable: false),
					DatFechaInicial = c.DateTime(nullable: false),
					DatFechaFinal = c.DateTime(nullable: false),
					StrSucursal = c.String(maxLength: 50, unicode: false),
					StrCCosto = c.String(maxLength: 50, unicode: false),
					StrSubCCosto = c.String(maxLength: 50, unicode: false),
					IntHorasW = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntHoras = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntAcu = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntOrigen = c.Short(nullable: false),
					StrObservaciones = c.String(maxLength: 250, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.IntTurno, t.StrConcepto, t.IntDocumento, t.DatFecha })
				.ForeignKey("dbo.TblTurnos", t => t.IntTurno)
				.ForeignKey("dbo.TblConceptosNom", t => t.StrConcepto)
				.Index(t => t.IntTurno)
				.Index(t => t.StrConcepto);

			CreateTable(
				"dbo.TblSaldosNom",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					IntDocumento = c.Int(nullable: false),
					IntSaldoAnterior = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntIngresos = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntSalidas = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntSaldoActual = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntCuota = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntInteres = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.StrConcepto, t.IntEmpresa, t.IntAno, t.IntPeriodo, t.IntDocumento })
				.ForeignKey("dbo.TblPrestamos", t => new { t.StrEmpleado, t.StrConcepto, t.IntDocumento })
				.ForeignKey("dbo.TblConceptosNom", t => t.StrConcepto)
				.ForeignKey("dbo.TblCalendarioNom", t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.Index(t => new { t.StrEmpleado, t.StrConcepto, t.IntDocumento })
				.Index(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo });

			CreateTable(
				"dbo.TblPrestamos",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					IntValor = c.Int(nullable: false),
					IntCuota = c.Int(nullable: false),
					IntTasa = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrObservaciones = c.String(maxLength: 200, unicode: false),
					IntTipo = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.StrConcepto, t.IntDocumento })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblTipoConceptosNom",
				c => new
				{
					IntIdTipoConcepto = c.Short(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdTipoConcepto);

			CreateTable(
				"dbo.TblUnidades",
				c => new
				{
					StrIdUnidad = c.String(nullable: false, maxLength: 6, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrCodigoDIAN = c.String(maxLength: 6, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdUnidad);

			CreateTable(
				"dbo.TblPagosEmpleado",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Int(nullable: false),
					IntNomina = c.Short(nullable: false),
					intValor = c.Int(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.IntContrato, t.IntNomina })
				.ForeignKey("dbo.TblCalendarioNom", t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo })
				.Index(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblEnsamble",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					StrProductoPPal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProductoSecundario = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTipo = c.Short(nullable: false),
					StrUnidad = c.String(nullable: false, maxLength: 6, unicode: false),
					StrBodega = c.String(nullable: false, maxLength: 50, unicode: false),
					IntCantidad = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrDetalle = c.String(maxLength: 255, unicode: false),
					IntId = c.Int(nullable: false, identity: true),
					IdSeguridad = c.Guid(nullable: false),
					IntOrden = c.Int(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrProductoPPal, t.StrProductoSecundario, t.IntTipo })
				.ForeignKey("dbo.TblProductos", t => t.StrProductoPPal)
				.ForeignKey("dbo.TblProductos", t => t.StrProductoSecundario)
				.Index(t => t.StrProductoPPal)
				.Index(t => t.StrProductoSecundario);

			CreateTable(
				"dbo.TblFacturaSerie",
				c => new
				{
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLocal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSerie = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSucursal = c.String(maxLength: 50, unicode: false),
					StrCCosto = c.String(maxLength: 50, unicode: false),
					StrSubCCosto = c.String(maxLength: 50, unicode: false),
					DatFechaInicial = c.DateTime(),
					DatFechaFinal = c.DateTime(),
					IntCantidad = c.Decimal(precision: 17, scale: 8, storeType: "numeric"),
					IntValor = c.Int(),
					IntFactor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					Tipo = c.Short(),
					Grupo = c.Short(),
					IdSeguridad = c.Guid(nullable: false),
					IntDescuento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
				})
				.PrimaryKey(t => new { t.StrTercero, t.StrProducto, t.StrLocal, t.StrSerie })
				.ForeignKey("dbo.TblProductos", t => t.StrProducto, cascadeDelete: true)
				.ForeignKey("dbo.TblLocales", t => t.StrLocal, cascadeDelete: true)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero, cascadeDelete: true)
				.Index(t => t.StrTercero)
				.Index(t => t.StrProducto)
				.Index(t => t.StrLocal);

			CreateTable(
				"dbo.TblGrupos",
				c => new
				{
					StrIdGrupo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrLinea = c.String(nullable: false, maxLength: 50, unicode: false),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntDescuento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntDescuentoMax = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrTexto = c.String(maxLength: 50, unicode: false),
					Producto = c.String(nullable: false, maxLength: 50, unicode: false),
					TipoGrupo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntPrioridad = c.Int(nullable: false),
					Imagen = c.Binary(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdGrupo);

			CreateTable(
				"dbo.TblImpuesto1",
				c => new
				{
					IntIdCodigo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					intValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdCodigo);

			CreateTable(
				"dbo.TblIvas",
				c => new
				{
					IntIdIva = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					intValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					intValor2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdIva);

			CreateTable(
				"dbo.TblLineas",
				c => new
				{
					StrIdLinea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVendedorDetalle = c.Short(),
					IntDescuento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntDescuentoMax = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVerGrupo = c.Short(nullable: false),
					Imagen = c.Binary(),
					IdSeguridad = c.Guid(nullable: false),
					IntUVT = c.Int(nullable: false),
				})
				.PrimaryKey(t => t.StrIdLinea);

			CreateTable(
				"dbo.TblListaChequeo",
				c => new
				{
					StrLinea = c.String(nullable: false, maxLength: 50, unicode: false),
					IntIdItem = c.Int(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrLinea, t.IntIdItem })
				.ForeignKey("dbo.TblLineas", t => t.StrLinea)
				.Index(t => t.StrLinea);

			CreateTable(
				"dbo.TblCaracteristicas",
				c => new
				{
					StrLinea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdCaracteristica = c.String(nullable: false, maxLength: 50, unicode: false),
					IntItem = c.Int(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntCaracteristica = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrLinea, t.StrIdCaracteristica })
				.ForeignKey("dbo.TblListaChequeo", t => new { t.StrLinea, t.IntItem })
				.Index(t => new { t.StrLinea, t.IntItem });

			CreateTable(
				"dbo.TblMonedas",
				c => new
				{
					StrIdMoneda = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrCodigoMonedaIso = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdMoneda);

			CreateTable(
				"dbo.TblCambioMonedas",
				c => new
				{
					StrMoneda = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false),
					IntCambio = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrMoneda, t.DatFecha })
				.ForeignKey("dbo.TblMonedas", t => t.StrMoneda, cascadeDelete: true)
				.Index(t => t.StrMoneda);

			CreateTable(
				"dbo.TblNovedadesDocumentos",
				c => new
				{
					Tipo = c.Int(nullable: false),
					IntEmpresa = c.Short(nullable: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrVinculado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDoc = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLote = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSerie = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSerie1 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDocumentoRef = c.String(nullable: false, maxLength: 50, unicode: false),
					IntCantidad = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntFactor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntCantidadAgrupada = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorUnitario = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntBase = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntEdad = c.Int(),
					DatFecha = c.DateTime(),
					DatFechaI = c.DateTime(),
					DatFechaf = c.DateTime(),
					StrVendedor = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 255, unicode: false),
					IntOrigen = c.Int(nullable: false),
					StrMoneda = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDescuento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrObservaciones = c.String(maxLength: 500, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.Tipo, t.IntEmpresa, t.StrTercero, t.StrVinculado, t.StrDoc, t.StrProducto, t.StrLote, t.StrSerie, t.StrSerie1, t.StrDocumentoRef })
				.ForeignKey("dbo.TblProductos", t => t.StrProducto, cascadeDelete: true)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => t.StrTercero)
				.Index(t => t.StrProducto);

			CreateTable(
				"dbo.TblProdParametro1",
				c => new
				{
					StrIdPParametro1 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdPParametro1);

			CreateTable(
				"dbo.TblProdParametro2",
				c => new
				{
					StrIdPParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdPParametro);

			CreateTable(
				"dbo.TblProdParametro3",
				c => new
				{
					StrIdPParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdPParametro);

			CreateTable(
				"dbo.TblProdParametro4",
				c => new
				{
					StrIdPParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdPParametro);

			CreateTable(
				"dbo.TblProdParametro5",
				c => new
				{
					StrIdPParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdPParametro);

			CreateTable(
				"dbo.TblProdParametro6",
				c => new
				{
					StrIdPParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdPParametro);

			CreateTable(
				"dbo.TblProductosEquivalentes",
				c => new
				{
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrEquivalente = c.String(nullable: false, maxLength: 50, unicode: false),
					IntProceso = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrProducto, t.StrEquivalente })
				.ForeignKey("dbo.TblProductos", t => t.StrProducto, cascadeDelete: true)
				.Index(t => t.StrProducto);

			CreateTable(
				"dbo.TblProductosXCategoria",
				c => new
				{
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCategoria = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValor = c.Boolean(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrProducto, t.StrCategoria })
				.ForeignKey("dbo.TblCategoriasProd", t => t.StrCategoria, cascadeDelete: true)
				.ForeignKey("dbo.TblProductos", t => t.StrProducto, cascadeDelete: true)
				.Index(t => t.StrProducto)
				.Index(t => t.StrCategoria);

			CreateTable(
				"dbo.TblCategoriasProd",
				c => new
				{
					StrIdCategoria = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 256, unicode: false),
					StrIdCategoriaPadre = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEstado = c.Boolean(nullable: false),
					IntMenu = c.Boolean(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdCategoria);

			CreateTable(
				"dbo.TblRangosPrecio",
				c => new
				{
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntListaPrecios = c.Short(nullable: false),
					IntCantidad = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric"),
					IntValorUnitario = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrProducto, t.IntListaPrecios, t.IntCantidad })
				.ForeignKey("dbo.TblProductos", t => t.StrProducto)
				.Index(t => t.StrProducto);

			CreateTable(
				"dbo.TblRetencionFte",
				c => new
				{
					IntIdRetencion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntBase = c.Int(nullable: false),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorcentajePn = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntBaseIca = c.Int(nullable: false),
					IntPorcentajeIca = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdRetencion);

			CreateTable(
				"dbo.TblTipos",
				c => new
				{
					StrIdTipo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrConcepto = c.String(maxLength: 50, unicode: false),
					StrConceptoAux = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdTipo);

			CreateTable(
				"dbo.TblCesantiasAno",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Int(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntDiasLab = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntDiasPag = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntSalario = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					intValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntIntereses = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPago = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					intCesantiasAnt = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntInteresesAnt = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.StrEmpleado })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblEmpleadoEvaluacion",
				c => new
				{
					IntAno = c.Int(nullable: false),
					StrPeriodo = c.String(nullable: false, maxLength: 6, unicode: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEvaluacion = c.Short(nullable: false),
					IntCalificacion = c.Short(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntAno, t.StrPeriodo, t.StrEmpleado, t.IntEvaluacion })
				.ForeignKey("dbo.TblEvaluacion", t => t.IntEvaluacion, cascadeDelete: true)
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => t.StrEmpleado)
				.Index(t => t.IntEvaluacion);

			CreateTable(
				"dbo.TblEvaluacion",
				c => new
				{
					IntIdEvaluacion = c.Short(nullable: false),
					StrEvaluacion = c.String(maxLength: 255, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdEvaluacion);

			CreateTable(
				"dbo.TblEmpleadosContratos",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Short(nullable: false),
					IntTipoContrato = c.Short(nullable: false),
					StrTipoCotizante = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTipoVinculacion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCargo = c.String(nullable: false, maxLength: 50, unicode: false),
					datFecIngreso = c.DateTime(nullable: false, storeType: "date"),
					DatVenceContrato = c.DateTime(storeType: "date"),
					DatInicioAno = c.DateTime(storeType: "date"),
					IntSalarioActual = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntSalarioHora = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					DatFecRetiro = c.DateTime(),
					StrMotivoRetiro = c.String(maxLength: 2000, unicode: false),
					DatLiqUltimaNomina = c.DateTime(),
					IntLiqAuxTransporte = c.Int(nullable: false),
					IntLiqCesantias = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntLiqIntCesantias = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntLiqVacaciones = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntLiqPrima = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntLiqSalariosXPagar = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntLiqIndemnizacion = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntLiqOtrosPagos = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntLiqDeducciones = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntLiqPago = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntdiasLaborados = c.Int(nullable: false),
					IntEstado = c.Short(nullable: false),
					IntBaseLiquidacion = c.Int(nullable: false),
					StrLiqCesantias = c.String(maxLength: 50, unicode: false),
					StrLiqIntCesantias = c.String(maxLength: 50, unicode: false),
					StrLiqVacaciones = c.String(maxLength: 50, unicode: false),
					StrLiqPrima = c.String(maxLength: 50, unicode: false),
					StrLiqIndemnizacion = c.String(maxLength: 50, unicode: false),
					IntLiqCesantiasAnt = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntLiqIntCesantiasAnt = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrLiqCesantiasAnt = c.String(maxLength: 50, unicode: false),
					StrLiqIntCesantiasAnt = c.String(maxLength: 50, unicode: false),
					StrOtrosPagos = c.String(maxLength: 200, unicode: false),
					StrDeducciones = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.IntContrato })
				.ForeignKey("dbo.TblTipoContrato", t => t.IntTipoContrato)
				.ForeignKey("dbo.TblTiposCotizantes", t => t.StrTipoCotizante)
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => t.StrEmpleado)
				.Index(t => t.IntTipoContrato)
				.Index(t => t.StrTipoCotizante);

			CreateTable(
				"dbo.TblTipoContrato",
				c => new
				{
					IntIdTipoContrato = c.Short(nullable: false),
					StrDescripcionTipoContrato = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdTipoContrato);

			CreateTable(
				"dbo.TblTiposCotizantes",
				c => new
				{
					StrIdTipo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 100, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdTipo);

			CreateTable(
				"dbo.TblEntidades",
				c => new
				{
					StrIdEntidad = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrCodigoAch = c.String(maxLength: 50, unicode: false),
					StrCodigoAch1 = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdEntidad);

			CreateTable(
				"dbo.TblFondos",
				c => new
				{
					StrIdFondo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 100, unicode: false),
					StrNit = c.String(maxLength: 50, unicode: false),
					StrDv = c.String(maxLength: 1, unicode: false),
					IntTipo = c.Short(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdFondo);

			CreateTable(
				"dbo.TblGestionDocumentos",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntEmpresa = c.Short(),
					StrDocumento = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(),
					StrClaseDoc = c.String(maxLength: 50, unicode: false),
					StrTipoDoc = c.String(maxLength: 50, unicode: false),
					StrTercero = c.String(maxLength: 50, unicode: false),
					StrProducto = c.String(maxLength: 50, unicode: false),
					StrEmpleado = c.String(maxLength: 50, unicode: false),
					StrArchivo = c.String(nullable: false, maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
					IntEvento = c.Int(nullable: false),
					IntTransaccion = c.String(maxLength: 50, unicode: false),
					IntDocumento = c.Int(),
				})
				.PrimaryKey(t => t.IntId)
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblPrimaSem",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Int(nullable: false),
					IntSemestre = c.Int(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(),
					IntDias = c.Short(),
					IntSalario = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					intValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntSemestre, t.StrEmpleado })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblPuesto",
				c => new
				{
					StrIdPuesto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdPuesto);

			CreateTable(
				"dbo.TblTurnoLaboradoPeriodo",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrPuesto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDia1 = c.Int(),
					IntDia2 = c.Int(),
					IntDia3 = c.Int(),
					IntDia4 = c.Int(),
					IntDia5 = c.Int(),
					IntDia6 = c.Int(),
					IntDia7 = c.Int(),
					IntDia8 = c.Int(),
					IntDia9 = c.Int(),
					IntDia10 = c.Int(),
					IntDia11 = c.Int(),
					IntDia12 = c.Int(),
					IntDia13 = c.Int(),
					IntDia14 = c.Int(),
					IntDia15 = c.Int(),
					IntDia16 = c.Int(),
					IntDia17 = c.Int(),
					IntDia18 = c.Int(),
					IntDia19 = c.Int(),
					IntDia20 = c.Int(),
					IntDia21 = c.Int(),
					IntDia22 = c.Int(),
					IntDia23 = c.Int(),
					IntDia24 = c.Int(),
					IntDia25 = c.Int(),
					IntDia26 = c.Int(),
					IntDia27 = c.Int(),
					IntDia28 = c.Int(),
					IntDia29 = c.Int(),
					IntDia30 = c.Int(),
					IntDia31 = c.Int(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.StrPuesto })
				.ForeignKey("dbo.TblPuesto", t => t.StrPuesto)
				.Index(t => t.StrPuesto);

			CreateTable(
				"dbo.TblRegimenLab",
				c => new
				{
					IntIdRegimen = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntCesantias = c.Short(nullable: false),
					IntDiasCesantias = c.Short(nullable: false),
					IntPrimaServicios = c.Short(nullable: false),
					IntDiasPrimaServicios = c.Short(nullable: false),
					IntVacaciones = c.Short(nullable: false),
					IntDiasVacaciones = c.Short(nullable: false),
					BitSabadosFestivos = c.Boolean(nullable: false),
					IntPrimaVacaciones = c.Short(nullable: false),
					IntDiasPrimaVacaciones = c.Short(nullable: false),
					IntLiquidaSalario = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdRegimen);

			CreateTable(
				"dbo.TblSalarios",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false),
					IntSalario = c.Decimal(precision: 17, scale: 2, storeType: "numeric"),
					IntContrato = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.DatFecha })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblTarifasArp",
				c => new
				{
					StrIdCodigo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntValor = c.Decimal(precision: 17, scale: 10, storeType: "numeric"),
					StrCodTrabajo = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdCodigo);

			CreateTable(
				"dbo.TblTiempoLaborado",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					DatHoraI = c.DateTime(nullable: false),
					DatHoraF = c.DateTime(nullable: false),
					IntId = c.Int(nullable: false, identity: true),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.DatHoraI })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblTurnoLaborado",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false, storeType: "date"),
					IntTurno = c.Int(nullable: false),
					IntId = c.Int(nullable: false, identity: true),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.DatFecha })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado, cascadeDelete: true)
				.Index(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblVacaciones",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					DatFechaInicial = c.DateTime(),
					DatFechaFinal = c.DateTime(),
					IntDiasCausados = c.Short(nullable: false),
					IntDiasLiquidados = c.Short(nullable: false),
					IntDiasPendientes = c.Short(nullable: false),
					Borrar = c.String(maxLength: 1, fixedLength: true),
					IntDiasDisfrutados1 = c.Short(nullable: false),
					IntDiasLaborados1 = c.Short(),
					DatFechaInicialD1 = c.DateTime(),
					DatFechaFinalD1 = c.DateTime(),
					DatFechaRegreso1 = c.DateTime(),
					IntValor1 = c.Decimal(nullable: false, precision: 18, scale: 0, storeType: "numeric"),
					IntValorLab1 = c.Decimal(nullable: false, precision: 18, scale: 0, storeType: "numeric"),
					IntValorP11 = c.Decimal(nullable: false, precision: 18, scale: 0, storeType: "numeric"),
					IntValorP21 = c.Decimal(nullable: false, precision: 18, scale: 0, storeType: "numeric"),
					IntValorP31 = c.Decimal(nullable: false, precision: 18, scale: 0, storeType: "numeric"),
					IntBase1 = c.Decimal(nullable: false, precision: 18, scale: 0, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.IntContrato, t.IntPeriodo })
				.ForeignKey("dbo.TblEmpleados", t => t.StrEmpleado)
				.Index(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblContactosReferencia",
				c => new
				{
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrContacto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrReferencia = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha1 = c.DateTime(),
					DatFecha2 = c.DateTime(),
					IntChequeo1 = c.Int(),
					IntChequeo2 = c.Int(),
					IntValor1 = c.Int(),
					IntValor2 = c.Int(),
					StrObservaciones = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrTercero, t.StrContacto, t.StrReferencia })
				.ForeignKey("dbo.TblContactos", t => new { t.StrTercero, t.StrContacto }, cascadeDelete: true)
				.Index(t => new { t.StrTercero, t.StrContacto });

			CreateTable(
				"dbo.TblParentesco",
				c => new
				{
					StrIdParentesco = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdParentesco);

			CreateTable(
				"dbo.TblFletes",
				c => new
				{
					StrTransportador = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCiudad = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrTransportador, t.StrCiudad })
				.ForeignKey("dbo.TblTransportadores", t => t.StrTransportador)
				.ForeignKey("dbo.TblCiudades", t => t.StrCiudad)
				.Index(t => t.StrTransportador)
				.Index(t => t.StrCiudad);

			CreateTable(
				"dbo.TblTransportadores",
				c => new
				{
					StrIdTransportador = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntVrSeguro = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntMinSeguro = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdTransportador);

			CreateTable(
				"dbo.TblZonas",
				c => new
				{
					StrIdZona = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdZona);

			CreateTable(
				"dbo.TblCartera",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntCuota = c.String(nullable: false, maxLength: 50, unicode: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrGrupo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTipoCartera = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(),
					DatVencimiento = c.DateTime(),
					IntValorDocumento = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorInicial = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntIntereses = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					StrPrefijo = c.String(maxLength: 1, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.IntCuota, t.IntAno, t.IntPeriodo, t.StrGrupo, t.StrTipoCartera })
				.ForeignKey("dbo.TblDocumentos", t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento });

			CreateTable(
				"dbo.TblConceptosDocAdicionalDIAN",
				c => new
				{
					StrIdCodigo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdCodigo);

			CreateTable(
				"dbo.TblDescuentoFin",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					DatFeclDescuentoFin = c.DateTime(nullable: false),
					StrConceptoPago = c.String(nullable: false, maxLength: 50, unicode: false),
					IntPorDescuentoFin = c.Decimal(nullable: false, precision: 17, scale: 10, storeType: "numeric"),
					IntValDescuentoFin = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntBase = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
					IntDias = c.Short(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.DatFeclDescuentoFin, t.StrConceptoPago })
				.ForeignKey("dbo.TblDocumentos", t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento });

			CreateTable(
				"dbo.TblDocumentosAdquiriente",
				c => new
				{
					StrIdRegistro = c.String(nullable: false, maxLength: 50),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntDocAdquiriente = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false),
					IntEmpresa = c.Short(nullable: false),
					IntProcesoDian = c.Int(),
					StrProcesoDes = c.String(maxLength: 500, unicode: false),
					StrMotivoRechazo = c.String(maxLength: 500, unicode: false),
					StrRutaAcuse = c.String(maxLength: 255, unicode: false),
					IntTipo = c.Int(),
					IntEstado = c.Int(),
					IntGestion = c.Boolean(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
					StrRutaXML = c.String(maxLength: 255, unicode: false),
					IntAprobado = c.Boolean(nullable: false),
					IntEstadoEvento = c.Short(),
				})
				.PrimaryKey(t => t.StrIdRegistro)
				.ForeignKey("dbo.TblDocumentos", t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento });

			CreateTable(
				"dbo.TblDocumentosCuotas",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntCuota = c.Short(nullable: false),
					DatVencimiento = c.DateTime(),
					IntPorcentaje = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntInteres = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntCapital = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.IntCuota })
				.ForeignKey("dbo.TblDocumentos", t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento });

			CreateTable(
				"dbo.TblDocumentosPago",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntForPago = c.Short(nullable: false),
					StrDocref = c.String(nullable: false, maxLength: 50, unicode: false),
					IdRegistro = c.Int(nullable: false),
					StrBanco = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTransref = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDenominacion = c.Int(),
					IntCant = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPuntos = c.Int(nullable: false),
					IntValorUni = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
					StrObservaciones = c.String(maxLength: 1000, unicode: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.IntForPago, t.StrDocref })
				.ForeignKey("dbo.TblDocumentos", t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento });

			CreateTable(
				"dbo.TblExtensionesDian",
				c => new
				{
					IntId = c.Int(nullable: false),
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					StrCampo1 = c.String(maxLength: 50, unicode: false),
					StrCampo2 = c.String(maxLength: 50, unicode: false),
					StrCampo3 = c.String(maxLength: 50, unicode: false),
					StrCampo4 = c.String(maxLength: 50, unicode: false),
					StrCampo5 = c.String(maxLength: 50, unicode: false),
					StrCampo6 = c.String(maxLength: 50, unicode: false),
					StrCampo7 = c.String(maxLength: 50, unicode: false),
					StrCampo8 = c.String(maxLength: 50, unicode: false),
					StrCampo9 = c.String(maxLength: 50, unicode: false),
					StrCampo10 = c.String(maxLength: 50, unicode: false),
					StrCampo11 = c.String(maxLength: 50, unicode: false),
					StrCampo12 = c.String(maxLength: 50, unicode: false),
					StrCampo13 = c.String(maxLength: 50, unicode: false),
					StrCampo14 = c.String(maxLength: 50, unicode: false),
					StrCampo15 = c.String(maxLength: 50, unicode: false),
					StrCampo16 = c.String(maxLength: 50, unicode: false),
					StrCampo17 = c.String(maxLength: 50, unicode: false),
					StrCampo18 = c.String(maxLength: 50, unicode: false),
					StrCampo19 = c.String(maxLength: 50, unicode: false),
					StrCampo20 = c.String(maxLength: 50, unicode: false),
					StrCampo21 = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
					StrCampo22 = c.String(maxLength: 50, unicode: false),
					StrCampo23 = c.String(maxLength: 50, unicode: false),
					StrCampo24 = c.String(maxLength: 50, unicode: false),
					StrCampo25 = c.String(maxLength: 50, unicode: false),
					StrCampo26 = c.String(maxLength: 50, unicode: false),
					StrCampo27 = c.String(maxLength: 50, unicode: false),
					StrCampo28 = c.String(maxLength: 50, unicode: false),
					StrCampo29 = c.String(maxLength: 50, unicode: false),
					StrCampo30 = c.String(maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => new { t.IntId, t.IntEmpresa, t.IntTransaccion, t.IntDocumento })
				.ForeignKey("dbo.TblDocumentos", t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento });

			CreateTable(
				"dbo.TblFacturaE",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
					StrFacturaEGuid = c.String(maxLength: 50, unicode: false),
					DatFechaEnvio = c.DateTime(),
					IntProceso = c.Int(),
					StrProcesoDes = c.String(maxLength: 500, unicode: false),
					IntEstado = c.Short(),
					DatFechaProceso = c.DateTime(),
					IntAceptacionAdquiriente = c.Int(),
					StrMotivoRechazo = c.String(maxLength: 500, unicode: false),
					IntProcesoFinalizado = c.Int(),
					StrRutaPDF = c.String(maxLength: 255, unicode: false),
					StrRutaXML = c.String(maxLength: 255, unicode: false),
					StrUrlAnexos = c.String(maxLength: 255, unicode: false),
					StrUrlAuditoria = c.String(maxLength: 255, unicode: false),
					Strmensaje = c.String(unicode: false),
					IntEnviar = c.Boolean(nullable: false),
					IntVersionFe = c.Short(nullable: false),
					IntEstadoFacturaE = c.Short(),
					StrCodigoQR = c.String(unicode: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento })
				.ForeignKey("dbo.TblDocumentos", t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento }, cascadeDelete: true)
				.Index(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento });

			CreateTable(
				"dbo.TblFormasdePagoDIAN",
				c => new
				{
					StrIdCodigo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdCodigo);

			CreateTable(
				"dbo.TblLocalesApertura",
				c => new
				{
					Local = c.String(nullable: false, maxLength: 50, unicode: false),
					Fecha = c.DateTime(nullable: false),
					NoAbrio = c.Boolean(),
					NoCApertura = c.Boolean(),
					NoCCierre = c.Boolean(),
					HoraAp = c.String(maxLength: 50, unicode: false),
					Funcionario = c.String(maxLength: 50, unicode: false),
					Observaciones = c.String(maxLength: 1000, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.Local, t.Fecha })
				.ForeignKey("dbo.TblLocales", t => t.Local, cascadeDelete: true)
				.Index(t => t.Local);

			CreateTable(
				"dbo.TblLocalesPropietarios",
				c => new
				{
					StrLocal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrPropietario = c.String(nullable: false, maxLength: 50, unicode: false),
					IntPorcentaje = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrLocal, t.StrPropietario })
				.ForeignKey("dbo.TblLocales", t => t.StrLocal, cascadeDelete: true)
				.ForeignKey("dbo.TblTerceros", t => t.StrPropietario)
				.Index(t => t.StrLocal)
				.Index(t => t.StrPropietario);

			CreateTable(
				"dbo.TblBarrios",
				c => new
				{
					StrIdBarrio = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdBarrio);

			CreateTable(
				"dbo.TblCorreosEnviados",
				c => new
				{
					Id = c.Int(nullable: false, identity: true),
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false),
					IntEnvio = c.Int(nullable: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrMail = c.String(nullable: false, maxLength: 200, unicode: false),
					StrAsunto = c.String(maxLength: 50, unicode: false),
					StrAdjunto = c.String(maxLength: 2000, unicode: false),
					StrEstacion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntAplicativo = c.Int(nullable: false),
					StrResultado = c.String(nullable: false, maxLength: 200, unicode: false),
					StrIdServidor = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.Id)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblCorreosEnvio",
				c => new
				{
					StrIdMail = c.String(nullable: false, maxLength: 200, unicode: false),
					StrCampania = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrApellido = c.String(maxLength: 200, unicode: false),
					StrNombre = c.String(maxLength: 200, unicode: false),
					StrEmpresa = c.String(maxLength: 200, unicode: false),
					StrResultado = c.String(maxLength: 200, unicode: false),
					IntResultado = c.Short(),
					DatFecha = c.DateTime(),
					StrIdServidor = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrIdMail, t.StrCampania })
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblParDiferidos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSubCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDocumento = c.String(nullable: false, maxLength: 50, unicode: false),
					IntModo = c.Int(nullable: false),
					DatFecha = c.DateTime(),
					IntValor = c.Int(nullable: false),
					IntTiempo = c.Int(nullable: false),
					StrCuentaDep = c.String(maxLength: 50, unicode: false),
					StrCuentaGasto = c.String(maxLength: 50, unicode: false),
					StrCuentaCredito = c.String(maxLength: 50, unicode: false),
					StrDetalle = c.String(maxLength: 50, unicode: false),
					IntVrDiferido = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntAmortizacion = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntAmortizacionMes = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntSaldo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrTercero, t.StrSucursal, t.StrCCosto, t.StrSubCCosto, t.StrDocumento, t.IntModo })
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero)
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblProductosTercero",
				c => new
				{
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLinea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrGrupo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrVinculado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrRefTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntPrecio = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntLista = c.Int(),
					IntDescuento = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					StrMoneda = c.String(nullable: false, maxLength: 50, unicode: false),
					IntOrden = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrTercero, t.StrLinea, t.StrGrupo, t.StrProducto, t.StrVinculado, t.StrRefTercero })
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero, cascadeDelete: true)
				.Index(t => t.StrTercero);

			CreateTable(
				"dbo.TblResponsabilidadesTerceros",
				c => new
				{
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrResponsabilidad = c.String(nullable: false, maxLength: 10, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrTercero, t.StrResponsabilidad })
				.ForeignKey("dbo.TblResponsabilidadesDIAN", t => t.StrResponsabilidad)
				.ForeignKey("dbo.TblTerceros", t => t.StrTercero, cascadeDelete: true)
				.Index(t => t.StrTercero)
				.Index(t => t.StrResponsabilidad);

			CreateTable(
				"dbo.TblResponsabilidadesDIAN",
				c => new
				{
					StrIdCodigo = c.String(nullable: false, maxLength: 10, unicode: false),
					StrDescripcion = c.String(maxLength: 100, unicode: false),
					IntTipo = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdCodigo);

			CreateTable(
				"dbo.TblSectores",
				c => new
				{
					StrIdSector = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdSector);

			CreateTable(
				"dbo.TblTerParametro1",
				c => new
				{
					StrIdParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdParametro);

			CreateTable(
				"dbo.TblTerParametro3",
				c => new
				{
					StrIdParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdParametro);

			CreateTable(
				"dbo.TblTerParametro4",
				c => new
				{
					StrIdParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdParametro);

			CreateTable(
				"dbo.TblTerParametro5",
				c => new
				{
					StrIdParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdParametro);

			CreateTable(
				"dbo.TblTiposTercero",
				c => new
				{
					IntIdTipoTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntPrecio = c.Short(),
					IntDiasBloqueoCartera = c.Int(nullable: false),
					IntListaValor = c.Int(nullable: false),
					IntAgrupa = c.Short(nullable: false),
					IntCantidadMinima = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric"),
					IntValorMinimo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdTipoTercero);

			CreateTable(
				"dbo.TblTarifasCree",
				c => new
				{
					IntIdTarifaCree = c.Int(nullable: false),
					StrDescripcion = c.String(maxLength: 50),
					IntPorTar = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdTarifaCree);

			CreateTable(
				"dbo.TblActividades",
				c => new
				{
					StrIdActividad = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Int(defaultValueSql: "(0)"),
					IntEstado = c.Short(nullable: false, defaultValueSql: "(1)"),
					IntVisibilidad = c.Short(nullable: false, defaultValueSql: "(1)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "(newid())"),
				})
				.PrimaryKey(t => t.StrIdActividad);

			CreateTable(
				"dbo.TblActividadTipoEvento",
				c => new
				{
					StrTipoEvento = c.String(nullable: false, maxLength: 50, unicode: false, defaultValueSql: "('0')"),
					StrActividad = c.String(nullable: false, maxLength: 50, unicode: false),
					IntOrden = c.Int( defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "(newid())"),
				})
				.PrimaryKey(t => new { t.StrTipoEvento, t.StrActividad });

			CreateTable(
				"dbo.TblAcumulado",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Int(nullable: false),
					IntDiasH = c.Int( defaultValueSql: "(0)"),
					IntDiasF = c.Int(defaultValueSql: "(0)"),
					IntDiasLaborados = c.Decimal(precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor2 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor3 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor4 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor5 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor6 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor7 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor8 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor9 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValor10 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					intValorW = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "(newid())"),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.IntContrato });

			CreateTable(
				"dbo.TblAgendaEstados",
				c => new
				{
					StrIdArea = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTipo = c.Short(nullable: false),
					IntCodigo = c.Short(nullable: false),
					StrNombre = c.String(maxLength: 50, unicode: false),
					StrValor = c.Int(nullable: false, defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "(newid())"),
				})
				.PrimaryKey(t => new { t.StrIdArea, t.IntTipo, t.IntCodigo })
				.ForeignKey("dbo.TblAreas", t => t.StrIdArea)
				.Index(t => t.StrIdArea);

			CreateTable(
				"dbo.TblAreas",
				c => new
				{
					StrIdArea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					DatHoraInicio = c.DateTime(),
					DatHoraFinal = c.DateTime(),
					IntDiasLaborales = c.Int(),
					BitRecordarCitas = c.Boolean(),
					IntRecordarCitasAntes = c.Int(),
					BitMostrarFotosAgenda = c.Boolean(),
					BitCargarFestivos = c.Boolean(),
					FotoArea = c.Binary(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdArea);

			CreateTable(
				"dbo.TblAnos",
				c => new
				{
					IntIdAno = c.Int(nullable: false),
					IntDiasCalendario = c.Short(nullable: false, defaultValueSql: "(30)"),
					IntPeriodosAdm = c.Short(nullable: false, defaultValueSql: "(12)"),
					IntPeriodosCon = c.Short(nullable: false, defaultValueSql: "(13)"),
					IntSalarioMinimo = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntSubTransporte = c.Int(nullable: false, defaultValueSql: "(0)"),
					IntUvt = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValPensionE = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValSaludE = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValSalud = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValPension = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValCC = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValICBF = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValSena = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValEsap = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IntValMinE = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					Borrar = c.String(maxLength: 1, unicode: false),
					IntPeriodosNom1 = c.Short(nullable: false, defaultValueSql: "(24)"),
					IntIpc1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric", defaultValueSql: "(0)"),
					IdSeguridad = c.Guid(nullable: false, defaultValueSql: "(newid())"),
				})
				.PrimaryKey(t => t.IntIdAno);

			CreateTable(
				"dbo.TblBalanzaRegistros",
				c => new
				{
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false),
					StrEANDoc = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false, storeType: "date"),
					IntCantidad = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric"),
					IntFacturado = c.Boolean(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntBodega, t.StrEANDoc, t.StrProducto, t.DatFecha });

			CreateTable(
				"dbo.TblCajas",
				c => new
				{
					StrIdCaja = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntActiva = c.Boolean(),
					IntEstado = c.Boolean(),
					IntActivaTope = c.Boolean(),
					IntValorTope = c.Decimal(nullable: false, precision: 18, scale: 0, storeType: "numeric"),
					IntBase = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVentas = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntRecaudos = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntRetiros = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntSaldo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					DatFechaA = c.DateTime(),
					StrIdUsuarioA = c.String(maxLength: 50, unicode: false),
					DatFechaC = c.DateTime(),
					StrIdUsuarioC = c.String(maxLength: 50, unicode: false),
					IntEstado2 = c.Boolean(),
					StrIdUsuarioO = c.String(maxLength: 50, unicode: false),
					Intturno = c.Int(),
					DatFechaO = c.DateTime(),
					IntPermiteCierreSaldo = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdCaja);

			CreateTable(
				"dbo.TblMovimientosCaja",
				c => new
				{
					IntIdRegistroCaja = c.Int(nullable: false),
					StrIdCaja = c.String(maxLength: 50, unicode: false),
					DatFechaA = c.DateTime(),
					StrIdUsuarioA = c.String(maxLength: 15, unicode: false),
					DatFechaC = c.DateTime(),
					StrIdUsuarioC = c.String(maxLength: 15, unicode: false),
					IntBase = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVentas = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntRecaudos = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntRetiros = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntSaldo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntEstado = c.Boolean(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdRegistroCaja)
				.ForeignKey("dbo.TblCajas", t => t.StrIdCaja)
				.Index(t => t.StrIdCaja);

			CreateTable(
				"dbo.TblDetalleMovCaja",
				c => new
				{
					IdDetReg = c.Int(nullable: false),
					IntIdRegCaja = c.Int(),
					StrIdUsuario = c.String(maxLength: 50, unicode: false),
					DatFecha = c.DateTime(),
					IntDocumento = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Int(),
					IntValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					StrObs = c.String(unicode: false),
					IntTurno = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IdDetReg)
				.ForeignKey("dbo.TblMovimientosCaja", t => t.IntIdRegCaja)
				.Index(t => t.IntIdRegCaja);

			CreateTable(
				"dbo.TblDetalleMovCaja1",
				c => new
				{
					IdDetReg1 = c.Int(nullable: false, identity: true),
					IdDetReg = c.Int(),
					IntFormaPago = c.Int(),
					IntDenominacion = c.String(maxLength: 50, unicode: false),
					IntCant = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorUni = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntTurno = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IdDetReg1)
				.ForeignKey("dbo.TblDetalleMovCaja", t => t.IdDetReg)
				.Index(t => t.IdDetReg);

			CreateTable(
				"dbo.TblCalendarioEstado",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					IntAplicativo = c.Short(nullable: false),
					IntCerrado = c.Short(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.IntAplicativo });

			CreateTable(
				"dbo.TblCambioTurno",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					DatFecha = c.DateTime(nullable: false),
					IntTurno = c.Int(nullable: false),
					StrCaja = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDispensador = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrVendedor = c.String(nullable: false, maxLength: 50, unicode: false),
					IntInicial = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntFinal = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntCalibracion = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntCantidad = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVrUnitario = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVrTotal = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdTurno = c.Int(nullable: false),
					IntCargar = c.Short(nullable: false),
					IntCerrado = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.DatFecha, t.IntTurno, t.StrCaja, t.StrDispensador, t.StrProducto });

			CreateTable(
				"dbo.TblCampos",
				c => new
				{
					StrCampo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTabla = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTexto = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrCampo, t.StrTabla });

			CreateTable(
				"dbo.TblCategoriaPuntos",
				c => new
				{
					StrIdCategoriaPuntos = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdCategoriaPuntos);

			CreateTable(
				"dbo.TblCategoriasEmpl",
				c => new
				{
					StrIdCategoria = c.String(nullable: false, maxLength: 50, unicode: false),
					StrNombre = c.String(maxLength: 50, unicode: false),
					IntSalario = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdCategoria);

			CreateTable(
				"dbo.TblCertificadosRet",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCuenta = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValorRet = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValorCer = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrObservaciones = c.String(unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrTercero, t.StrCuenta });

			CreateTable(
				"dbo.TblCertificadosRetW",
				c => new
				{
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCuenta = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValorRet = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrTercero, t.StrCuenta });

			CreateTable(
				"dbo.TblCesantiasAnt",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Int(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false),
					IntContrato = c.Int(nullable: false),
					IntDias = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					intValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntIntereses = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.StrEmpleado, t.DatFecha });

			CreateTable(
				"dbo.TblClasesDoc",
				c => new
				{
					StrIdClaseDoc = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdClaseDoc);

			CreateTable(
				"dbo.TblColores",
				c => new
				{
					StrIdColor = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
					Color = c.Int(nullable: false),
					IntOrden = c.Int(nullable: false),
				})
				.PrimaryKey(t => t.StrIdColor);

			CreateTable(
				"dbo.TblComisiones",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTipoRecibo = c.String(nullable: false, maxLength: 50, unicode: false),
					IntRecibo = c.Int(nullable: false),
					StrVendedor = c.String(nullable: false, maxLength: 50, unicode: false),
					IntConcepto = c.Int(nullable: false),
					StrTipo = c.String(nullable: false, maxLength: 50, unicode: false),
					IntFormaPago = c.Short(nullable: false),
					IntCantRecaudos = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValorRecaudos = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVrDocumento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorComisionRecaudos = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntComisionRecaudos = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVrPago1 = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntCantVentas = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValorVentas = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorComisionVentas = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntComisionVentas = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntEdadDoc = c.Int(nullable: false),
					IntParticipa = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					DatFechaDocumento = c.DateTime(),
					DatFechaPago = c.DateTime(),
					IntDescuentos = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorIva = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.StrTercero, t.IntTipoRecibo, t.IntRecibo, t.StrVendedor, t.IntConcepto, t.StrTipo, t.IntFormaPago });

			CreateTable(
				"dbo.TblComparativo",
				c => new
				{
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValorU1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorU2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorU3 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrProducto);

			CreateTable(
				"dbo.TblCompetidores",
				c => new
				{
					IdCompetidor = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IdCompetidor);

			CreateTable(
				"dbo.TblConActivosSeguros",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrActivo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrPoliza = c.String(nullable: false, maxLength: 50, unicode: false),
					StrAsegurador = c.String(maxLength: 50, unicode: false),
					IntValor = c.Int(),
					DatFechaI = c.DateTime(),
					DatFechaF = c.DateTime(),
					StrObservaciones = c.String(maxLength: 1000, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrActivo, t.StrPoliza });

			CreateTable(
				"dbo.TblConAdm",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrCuenta = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 15, unicode: false),
					StrReferencia = c.String(nullable: false, maxLength: 50, unicode: false),
					IntSaldoC = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntSaldoA = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntDiferencia = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrCuenta, t.StrTercero, t.StrReferencia });

			CreateTable(
				"dbo.TblConceptosNomDIAN",
				c => new
				{
					StrIdCodigoDian = c.String(nullable: false, maxLength: 50, unicode: false),
					IntOperacion = c.Int(nullable: false),
					StrDescripcion = c.String(maxLength: 150, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrIdCodigoDian, t.IntOperacion });

			CreateTable(
				"dbo.TblConceptosNotasDIAN",
				c => new
				{
					IntIdCodigo = c.Short(nullable: false),
					IntTipo = c.Short(nullable: false),
					StrDescripcion = c.String(maxLength: 200),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntIdCodigo, t.IntTipo });

			CreateTable(
				"dbo.TblConGrupos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntIdConGrupo = c.Short(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntIdConGrupo });

			CreateTable(
				"dbo.TblConsignacion",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					StrUsuario = c.String(maxLength: 50, unicode: false),
					StrTercero = c.String(maxLength: 50, unicode: false),
					StrNombre = c.String(maxLength: 150, unicode: false),
					StrEntidad = c.String(maxLength: 50, unicode: false),
					IntTipoCuenta = c.Short(),
					StrCuenta = c.String(maxLength: 50, unicode: false),
					IntValor = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					StrDocumento = c.String(maxLength: 900, unicode: false),
					StrObservaciones = c.String(maxLength: 200, unicode: false),
					StrTransaccion = c.String(maxLength: 50, unicode: false),
					IntDocumento = c.Int(),
					IdSeguridad = c.Guid(nullable: false),
					IntEmpresa = c.Short(nullable: false),
					IntOrigen = c.Short(nullable: false),
					StrArchivo = c.String(maxLength: 300, unicode: false),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblConsultas",
				c => new
				{
					StrIdConsulta = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTipo = c.Short(),
					Strsql = c.String(unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdConsulta);

			CreateTable(
				"dbo.TblCorreosBloqueados",
				c => new
				{
					StrMail = c.String(nullable: false, maxLength: 200, unicode: false),
					StrTercero = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Int(),
					DatFecha = c.DateTime(storeType: "date"),
					StrDescripcion = c.String(maxLength: 100, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrMail);

			CreateTable(
				"dbo.TblCorreosCampanias",
				c => new
				{
					StrIdCampania = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrAsunto = c.String(maxLength: 158, unicode: false),
					StrDetalle = c.String(unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdCampania);

			CreateTable(
				"dbo.TblCorreosPos",
				c => new
				{
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTipoProceso = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrUsuario, t.IntTipoProceso });

			CreateTable(
				"dbo.TblCrmParametro3",
				c => new
				{
					StrIdParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdParametro);

			CreateTable(
				"dbo.TblCrmParametro4",
				c => new
				{
					StrIdParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntOrden = c.Int(),
					DatFechaInicial = c.DateTime(),
					DatFechaFinal = c.DateTime(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrIdParametro, t.StrParametro });

			CreateTable(
				"dbo.TblDenominaciones",
				c => new
				{
					StrIdDenominacion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntValor = c.Double(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdDenominacion);

			CreateTable(
				"dbo.TblDepartamento",
				c => new
				{
					StrIdCodigo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 60, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdCodigo);

			CreateTable(
				"dbo.TblDivipola",
				c => new
				{
					StrIdCodigo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrDepartamento = c.String(maxLength: 50, unicode: false),
					StrCiudad = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdCodigo)
				.ForeignKey("dbo.TblDepartamento", t => t.StrDepartamento)
				.Index(t => t.StrDepartamento);

			CreateTable(
				"dbo.TblDescuentos",
				c => new
				{
					StrIdDescuento = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntPorDescuento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdDescuento);

			CreateTable(
				"dbo.TblDescuentosDian",
				c => new
				{
					StrIdCodigo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdCodigo);

			CreateTable(
				"dbo.TblDespacho",
				c => new
				{
					IntTransaccion = c.Short(nullable: false),
					IntDocumento = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntTransaccion, t.IntDocumento });

			CreateTable(
				"dbo.TblDetalleInformes",
				c => new
				{
					IntInforme = c.Int(nullable: false),
					StrLinea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCInicial = c.String(maxLength: 50, unicode: false),
					StrCFinal = c.String(maxLength: 50, unicode: false),
					StrCInicialNIIF = c.String(maxLength: 50, unicode: false),
					StrCFinalNIIF = c.String(maxLength: 50, unicode: false),
					IntNivel = c.Short(),
					StrDescripcion = c.String(maxLength: 200, unicode: false),
					IntSigno = c.Short(),
					IntVer = c.Short(),
					StrDetalle = c.String(maxLength: 1, unicode: false),
					IntCreDeb = c.Short(),
					BitDetalle = c.Short(),
					StrFormato = c.String(maxLength: 50, unicode: false),
					StrNotas = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntInforme, t.StrLinea })
				.ForeignKey("dbo.TblInformes", t => t.IntInforme, cascadeDelete: true)
				.Index(t => t.IntInforme);

			CreateTable(
				"dbo.TblInformes",
				c => new
				{
					IntIdInforme = c.Int(nullable: false),
					StrDescripcion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLineaPor = c.String(maxLength: 50, unicode: false),
					IntDigitos = c.Short(),
					StrFormato = c.String(maxLength: 50, unicode: false),
					StrLineaAV = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdInforme);

			CreateTable(
				"dbo.TblDetallesPagoE",
				c => new
				{
					StrIdRegistro = c.Guid(nullable: false),
					IntDocumento = c.Int(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEmpresa = c.Int(nullable: false),
					StrIdBanco = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValorPago = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrIdRegistro, t.IntDocumento });

			CreateTable(
				"dbo.TblDetDocumentoValidacion",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntCantidad = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric"),
					IntCantidadDoc = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric"),
					IntDiferencia = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric"),
					IntId = c.Int(nullable: false),
					IntValorUnitario = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorDescuento = c.Decimal(nullable: false, precision: 17, scale: 10, storeType: "numeric"),
					IntValorUnitarioActual = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.StrProducto });

			CreateTable(
				"dbo.TblDeterioroCartera",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Int(nullable: false),
					IntPeriodo = c.Int(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntCuota = c.Int(nullable: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEdad = c.Int(nullable: false),
					IntSaldo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntDeteriorado = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntDeterioroCal = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntDeterioro = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrDetalle = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.IntTransaccion, t.IntDocumento, t.IntCuota });

			CreateTable(
				"dbo.TblDetPedidosDocumento",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntCantidad = c.Decimal(nullable: false, precision: 17, scale: 8, storeType: "numeric"),
					IntId = c.Int(nullable: false, identity: true),
					StrUsuarioGra = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEstado = c.String(maxLength: 50, unicode: false),
					StrDescripcion1 = c.String(maxLength: 500, unicode: false),
					IntValorUnitario = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValorTotal = c.Decimal(nullable: false, precision: 20, scale: 5, storeType: "numeric"),
					IntOrdenCompra = c.Int(),
					DatFechaLlego = c.DateTime(),
					IntEstadoVentas = c.String(maxLength: 50, unicode: false),
					DatFechaInformo = c.DateTime(),
					IntPedido = c.Int(),
					IntFactura = c.Int(),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.StrProducto });

			CreateTable(
				"dbo.TblDiagnosticos",
				c => new
				{
					StrIdDiagnostico = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Int(nullable: false),
					StrObservacion = c.String(maxLength: 1000, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdDiagnostico);

			CreateTable(
				"dbo.TblDiasSinIva",
				c => new
				{
					DatFecha = c.DateTime(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.DatFecha);

			CreateTable(
				"dbo.TblDireccionesComprador",
				c => new
				{
					IdSeguridad = c.Guid(nullable: false),
					IdComprador = c.Guid(nullable: false),
					StrDireccion = c.String(maxLength: 80, unicode: false),
					StrCiudad = c.String(maxLength: 50, unicode: false),
					StrObservaciones = c.String(maxLength: 200, unicode: false),
				})
				.PrimaryKey(t => t.IdSeguridad);

			CreateTable(
				"dbo.TblDispositivos",
				c => new
				{
					StrIdDispositivo = c.String(nullable: false, maxLength: 50),
					StrDescripcion = c.String(nullable: false, maxLength: 50),
					StrIp = c.String(maxLength: 50),
					IntModelo = c.Int(nullable: false),
					IntPuerto = c.Int(nullable: false),
					IntContrasena = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrIdDispositivo, t.StrDescripcion });

			CreateTable(
				"dbo.TblDocumentosAnexos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					StrArchivo = c.String(nullable: false, maxLength: 200, unicode: false),
					StrDescripcion = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.StrArchivo });

			CreateTable(
				"dbo.TblDocumentosGestion",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					DatFecha = c.DateTime(nullable: false),
					StrUsuario = c.String(maxLength: 50, unicode: false),
					StrDetalle = c.String(unicode: false),
					IntCodigoCita = c.Int(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTransaccion, t.IntDocumento, t.DatFecha });

			CreateTable(
				"dbo.TblDotacionEmpleados",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDotacion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTalla = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.StrDotacion });

			CreateTable(
				"dbo.TblDotaciones",
				c => new
				{
					StrIdDotacion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdDotacion);

			CreateTable(
				"dbo.TblEcommerceComprador",
				c => new
				{
					Guid = c.Guid(nullable: false),
					StrTipoId = c.String(nullable: false, maxLength: 2, unicode: false),
					IntIdentificacion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrNombres = c.String(nullable: false, maxLength: 100, unicode: false),
					StrApellidos = c.String(nullable: false, maxLength: 100, unicode: false),
					StrTelefono = c.String(nullable: false, maxLength: 50, unicode: false),
					StrMail = c.String(nullable: false, maxLength: 200, unicode: false),
					StrDireccion = c.String(nullable: false, maxLength: 80, unicode: false),
					StrCodPostal = c.String(nullable: false, maxLength: 80, unicode: false),
					StrCiudad = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false),
					StrClave = c.String(maxLength: 256, unicode: false),
					StrCodClave = c.String(maxLength: 256, unicode: false),
					BitValidadoMail = c.Boolean(nullable: false),
					BitValidadoTercero = c.Boolean(nullable: false),
					IntPerfil = c.Short(nullable: false),
				})
				.PrimaryKey(t => t.Guid);

			CreateTable(
				"dbo.TblEcommerceDoc",
				c => new
				{
					Guid = c.Guid(nullable: false),
					DatFecha = c.DateTime(),
					StrDataComprador = c.String(unicode: false),
					StrDataCarroCompras = c.String(unicode: false),
					StrDataPagoE = c.String(unicode: false),
					IntEstadoPagoE = c.Short(nullable: false),
					StrObservaciones = c.String(maxLength: 1000, unicode: false),
					IntEmpresa = c.Short(),
					IntTransaccion = c.String(maxLength: 50, unicode: false),
					IntDocumento = c.Int(),
					GuidComprador = c.Guid(),
					GuidDocumento = c.Guid(),
					DatFechaDocumento = c.DateTime(),
					IntEstadoPedido = c.Short(nullable: false),
					IntTipoEntrega = c.Short(nullable: false),
				})
				.PrimaryKey(t => t.Guid)
				.ForeignKey("dbo.TblEcommerceComprador", t => t.GuidComprador)
				.Index(t => t.GuidComprador);

			CreateTable(
				"dbo.TblEcommerceEntrega",
				c => new
				{
					Guid = c.Guid(nullable: false),
					StrTelefono = c.String(nullable: false, maxLength: 50, unicode: false),
					IdEcommerceDoc = c.Guid(nullable: false),
					IdComprador = c.Guid(nullable: false),
					IdTransportadora = c.String(nullable: false, maxLength: 50, unicode: false),
					DatEntregaEstimada = c.DateTime(nullable: false),
					DatFechaEntrega = c.DateTime(nullable: false),
					StrNumeroGuia = c.String(nullable: false, maxLength: 100, unicode: false),
					StrGuiaTransportadora = c.String(nullable: false, maxLength: 100, unicode: false),
					StrItemsAsociados = c.String(unicode: false),
					IntTipoDependencia = c.Short(nullable: false),
					StrDireccionComprador = c.String(nullable: false, maxLength: 80, unicode: false),
					IntValorFlete = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrPdfRotulo = c.String(maxLength: 300, unicode: false),
					StrPdfGuia = c.String(maxLength: 300, unicode: false),
					StrUsuarioDespacho = c.Guid(),
					StrEstadoEnvio = c.String(maxLength: 100, unicode: false),
				})
				.PrimaryKey(t => t.Guid);

			CreateTable(
				"dbo.TblEdiOc",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					DatFecha = c.DateTime(),
					DatFechaEntregaMin = c.DateTime(),
					DatFechaEntregaMax = c.DateTime(),
					DatHora = c.String(maxLength: 50, unicode: false),
					StrOrden = c.String(maxLength: 50, unicode: false),
					StrProveedor = c.String(maxLength: 50, unicode: false),
					StrTercero = c.String(maxLength: 50, unicode: false),
					StrDependencia = c.String(maxLength: 50, unicode: false),
					StrSeccion = c.String(maxLength: 50, unicode: false),
					StrEntrega = c.String(maxLength: 50, unicode: false),
					StrFacturaA = c.String(maxLength: 50, unicode: false),
					StrCodigoBarras = c.String(maxLength: 50, unicode: false),
					IntItem = c.Int(),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntPrecio1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPrecio2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPrecio3 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntCantidad1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntEmbalaje = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					StrLocalizacion = c.String(maxLength: 50, unicode: false),
					IntCantidad2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblEmpParametro1",
				c => new
				{
					StrIdTParametro1 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdTParametro1);

			CreateTable(
				"dbo.TblEmpresasXPerfil",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					Perfil = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.Perfil });

			CreateTable(
				"dbo.TblEmpresasXUsuario",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					Usuario = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.Usuario });

			CreateTable(
				"dbo.TblEncabezadoPagosE",
				c => new
				{
					StrIdRegistro = c.Guid(nullable: false),
					IntEmpresa = c.Short(nullable: false),
					StrIdHgi = c.String(maxLength: 50, unicode: false),
					StrIdPlataforma = c.String(maxLength: 50, unicode: false),
					IntEstadoVerificacion = c.Short(),
					DatFecha = c.DateTime(nullable: false),
					StrTicketId = c.String(maxLength: 50, unicode: false),
					StrTransaccionPago = c.String(maxLength: 50, unicode: false),
					IntEstadoPago = c.Int(),
					StrCliente = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCampo1 = c.String(maxLength: 50, unicode: false),
					StrCampo2 = c.String(maxLength: 50, unicode: false),
					StrCampo3 = c.String(maxLength: 50, unicode: false),
					IntCicloTransaccion = c.Int(),
					StrCodigoBanco = c.String(maxLength: 50, unicode: false),
					StrDescripcionBanco = c.String(maxLength: 200, unicode: false),
					IntCodigoServicio = c.Int(),
					IntFormaPago = c.Int(),
					StrCodigoFranquicia = c.String(maxLength: 50, unicode: false),
					IntValorPago = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					DatFechaVerificacion = c.DateTime(),
					StrMensaje = c.String(maxLength: 500, unicode: false),
					StrCodigoBancoPago = c.String(maxLength: 50, unicode: false),
					IntTipoPago = c.Short(),
					StrTransDocPago = c.String(maxLength: 50, unicode: false),
					IntDocPago = c.Int(),
					StrPeticionInicio = c.Binary(),
					IdSeguridad = c.Guid(nullable: false),
					IntProcesar = c.Boolean(nullable: false),
					IntEstado = c.Int(),
				})
				.PrimaryKey(t => t.StrIdRegistro);

			CreateTable(
				"dbo.TblEncPreguntas",
				c => new
				{
					IntTipoEncuesta = c.Int(nullable: false),
					IntTipoPregunta = c.Int(nullable: false),
					IntIdPregunta = c.Int(nullable: false),
					StrDescripcion = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntTipoEncuesta, t.IntTipoPregunta, t.IntIdPregunta })
				.ForeignKey("dbo.TblEncTipoPreguntas", t => new { t.IntTipoEncuesta, t.IntTipoPregunta })
				.Index(t => new { t.IntTipoEncuesta, t.IntTipoPregunta });

			CreateTable(
				"dbo.TblEncTipoPreguntas",
				c => new
				{
					IntTipoEncuesta = c.Int(nullable: false),
					IntIdTipoPregunta = c.Int(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntTipoEncuesta, t.IntIdTipoPregunta });

			CreateTable(
				"dbo.TblEscolaridad",
				c => new
				{
					StrIdEscolaridad = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdEscolaridad);

			CreateTable(
				"dbo.TblEstablecimientos",
				c => new
				{
					StrIdEstablecimiento = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdEstablecimiento);

			CreateTable(
				"dbo.TblEstacionesPos",
				c => new
				{
					StrIdEstacion = c.String(nullable: false, maxLength: 50),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrSerial = c.String(maxLength: 50, unicode: false),
					StrUbicacion = c.String(maxLength: 50, unicode: false),
					StrEstablecimiento = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdEstacion)
				.ForeignKey("dbo.TblEstablecimientos", t => t.StrEstablecimiento)
				.Index(t => t.StrEstablecimiento);

			CreateTable(
				"dbo.TblEstadoCivil",
				c => new
				{
					IntIdEstadoCivil = c.Short(nullable: false),
					Strnombre = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdEstadoCivil);

			CreateTable(
				"dbo.TblEstados",
				c => new
				{
					IntIdEstado = c.Short(nullable: false),
					StrDescripcion = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdEstado);

			CreateTable(
				"dbo.TblEventoParametro4",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntEmpresa = c.Short(nullable: false),
					IntEvento = c.Int(nullable: false),
					StrParametro = c.String(nullable: false, maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblEventosAlerta",
				c => new
				{
					StrTipoEvento = c.String(nullable: false, maxLength: 50, unicode: false),
					IntNivel = c.Int(nullable: false),
					IntEstado = c.Short(nullable: false),
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					BolMail = c.Boolean(),
					BolAlerta = c.Boolean(),
					BolTercero = c.Boolean(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrTipoEvento, t.IntNivel, t.IntEstado, t.StrUsuario });

			CreateTable(
				"dbo.TblEventosLlamada",
				c => new
				{
					StrLlamada = c.String(nullable: false, maxLength: 32, unicode: false),
					IntEvento = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrLlamada, t.IntEvento });

			CreateTable(
				"dbo.TblEventosRelacionados",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntEventoPPal = c.Int(nullable: false),
					IntEventoRalacionado = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntEventoPPal, t.IntEventoRalacionado });

			CreateTable(
				"dbo.TblExportacion",
				c => new
				{
					IntCodigo = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntCodigo);

			CreateTable(
				"dbo.TblExtracto",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrBanco = c.String(nullable: false, maxLength: 50, unicode: false),
					IntId = c.Int(nullable: false),
					StrDocumento = c.String(maxLength: 50, unicode: false),
					StrConcepto = c.String(maxLength: 50, unicode: false),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntConciliado = c.Short(nullable: false),
					DatFecha = c.DateTime(),
					StrDetalle = c.String(maxLength: 100, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrBanco, t.IntId });

			CreateTable(
				"dbo.TblExtractoMov",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					StrBanco = c.String(maxLength: 50, unicode: false),
					IntTransaccion = c.String(maxLength: 50, unicode: false),
					IntDocumento = c.Int(),
					DatFecha = c.DateTime(),
					StrDocumento = c.String(maxLength: 50, unicode: false),
					IntNaturaleza = c.Short(),
					IntValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntConciliado = c.Short(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblFEListaItems",
				c => new
				{
					IntCodLista = c.Short(nullable: false),
					StrCodigo = c.String(nullable: false, maxLength: 50),
					StrNombre = c.String(nullable: false, maxLength: 250),
					StrNombreLista = c.String(nullable: false, maxLength: 250),
					IntEstado = c.Boolean(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntCodLista, t.StrCodigo });

			CreateTable(
				"dbo.TblFestivos",
				c => new
				{
					DatFecha = c.DateTime(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.DatFecha);

			CreateTable(
				"dbo.TblFisicoInf",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLote = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTalla = c.String(nullable: false, maxLength: 50, unicode: false),
					StrColor = c.String(nullable: false, maxLength: 50, unicode: false),
					StrUbicacion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntExistencia = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntKardex = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntDiferencia = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntCosto = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntImprimir = c.Short(nullable: false),
					StrObservaciones = c.String(maxLength: 150, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntBodega, t.StrProducto, t.StrLote, t.StrTalla, t.StrColor, t.StrUbicacion });

			CreateTable(
				"dbo.TblFormasUsuario",
				c => new
				{
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					StrForma = c.String(nullable: false, maxLength: 50, unicode: false),
					StrObjeto = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrUsuario, t.StrForma, t.StrObjeto });

			CreateTable(
				"dbo.TblFormatosNet",
				c => new
				{
					IntIdFormato = c.Int(nullable: false),
					IntTipo = c.Int(),
					StrNombre = c.String(maxLength: 50, unicode: false),
					ByteFormato = c.Binary(),
					ByteFormato1 = c.Binary(),
					ByteFormato2 = c.Binary(),
					IntDestino = c.Short(),
					BitImprimeCartera = c.Boolean(nullable: false),
					BitSeparaDoc = c.Boolean(nullable: false),
					BitDetalleGrupo = c.Boolean(nullable: false),
					IntNroRegistros = c.Int(nullable: false),
					IntTipoCartera = c.Int(nullable: false),
					IntActualizaValores = c.Short(nullable: false),
					IntStickers = c.Short(nullable: false),
					IntImprimeImagenes = c.Short(nullable: false),
					IntAnexoSoloTr = c.Short(nullable: false),
					IntAgrupa = c.Short(nullable: false),
					IntAgrupaDetalle = c.Short(nullable: false),
					StrMarcaAgua = c.String(maxLength: 100, unicode: false),
					IntNrCopias = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
					ByteFormatoWeb = c.Binary(),
					IntTipoDiseno = c.Int(nullable: false),
				})
				.PrimaryKey(t => t.IntIdFormato);

			CreateTable(
				"dbo.TblFrecuencias",
				c => new
				{
					StrIdFrecuencia = c.String(nullable: false, maxLength: 10, unicode: false),
					StrDescripcion = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdFrecuencia);

			CreateTable(
				"dbo.TblGeneracionInforme",
				c => new
				{
					IntInforme = c.Short(nullable: false),
					StrLinea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 200, unicode: false),
					IntVer = c.Short(),
					IntEstadistica = c.Short(),
					IntValor1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor3 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor4 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor5 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor6 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor7 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor8 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor9 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor10 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor11 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor12 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor13 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorAcumulado = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPre1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPre2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPre3 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPre4 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPre5 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPre6 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPre7 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPre8 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPre9 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPre10 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPre11 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPre12 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPre13 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPreAcumulado = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorRep1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorRep2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorRep3 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorRep4 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorRep5 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorRep6 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorRep7 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorRep8 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorRep9 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorRep10 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorRep11 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorRep12 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorRep13 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorRepAcumulado = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntAH1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntAH2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntAV1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntAV2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntAV3 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntAV4 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntInforme, t.StrLinea });

			CreateTable(
				"dbo.TblGruposConcepto",
				c => new
				{
					IntIdGrupo = c.Short(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdGrupo);

			CreateTable(
				"dbo.TblHojas",
				c => new
				{
					StrPagina = c.Int(nullable: false),
					StrTexto = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrPagina);

			CreateTable(
				"dbo.TblImagenes",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrTabla = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdCodigo = c.String(nullable: false, maxLength: 50, unicode: false),
					IntOrden = c.Int(nullable: false),
					StrDescripcion = c.String(maxLength: 200, unicode: false),
					Imagen = c.Binary(),
					StrArchivo = c.String(nullable: false, maxLength: 200, unicode: false),
					DatFechaAct = c.DateTime(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrTabla, t.StrIdCodigo, t.IntOrden });

			CreateTable(
				"dbo.TblImpresoras",
				c => new
				{
					StrIdImpresora = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrRuta = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdImpresora);

			CreateTable(
				"dbo.TblIncapacidades",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDocumento = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTipo = c.Short(nullable: false),
					StrFondo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDiagnostico = c.String(maxLength: 50, unicode: false),
					IntProrroga = c.Short(nullable: false),
					DatFechaInicial = c.DateTime(nullable: false),
					DatFechaFinal = c.DateTime(nullable: false),
					IntDias = c.Int(nullable: false),
					IntDiasCobro = c.Int(nullable: false),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 2, storeType: "numeric"),
					IntBase = c.Decimal(nullable: false, precision: 17, scale: 2, storeType: "numeric"),
					DatFechaPago = c.DateTime(),
					IntPago = c.Decimal(nullable: false, precision: 17, scale: 2, storeType: "numeric"),
					IntSaldo = c.Decimal(nullable: false, precision: 17, scale: 2, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrEmpleado, t.StrDocumento });

			CreateTable(
				"dbo.TblInconsistencias",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					StrUsuario = c.String(maxLength: 50, unicode: false),
					StrMensaje = c.String(unicode: false),
					StrCampo1 = c.String(maxLength: 50, unicode: false),
					StrCampo2 = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblInformesMant",
				c => new
				{
					IntIdInforme = c.Short(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrLineaPor = c.String(maxLength: 255, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdInforme);

			CreateTable(
				"dbo.TblInstituciones",
				c => new
				{
					IntIdInstitucion = c.Short(nullable: false),
					StrNombre = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdInstitucion);

			CreateTable(
				"dbo.TblInteresesRangos",
				c => new
				{
					IntIntervalo = c.Int(nullable: false),
					IntCuota = c.Int(nullable: false),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntIntervalo, t.IntCuota });

			CreateTable(
				"dbo.TblInterfaz",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntOrigen = c.Int(),
					IntSeccion = c.Int(),
					IntEmpresa = c.Int(),
					StrComprobante = c.String(maxLength: 6, unicode: false),
					IntDocumento = c.Int(),
					IntAno = c.Int(),
					IntPeriodo = c.Int(),
					DatFecha = c.DateTime(),
					IntForPago = c.Short(),
					StrBanco = c.String(maxLength: 50, unicode: false),
					StrConcepto = c.String(maxLength: 50, unicode: false),
					StrCuentaNIIF = c.String(maxLength: 50, unicode: false),
					StrCuentaPCGA = c.String(maxLength: 50, unicode: false),
					StrDocRef = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(maxLength: 50, unicode: false),
					StrTercero2 = c.String(maxLength: 50, unicode: false),
					StrSucursal = c.String(maxLength: 50, unicode: false),
					StrCCosto = c.String(maxLength: 50, unicode: false),
					StrSubCCosto = c.String(maxLength: 50, unicode: false),
					StrActivo = c.String(maxLength: 50, unicode: false),
					StrDetalle = c.String(maxLength: 500, unicode: false),
					IntNaturaleza = c.Short(),
					IntValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntBase = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntBase2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					StrUsuario = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
					IntEstado = c.Short(nullable: false),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblInventarioPeriodico",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					IntInicial = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntFinal = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo });

			CreateTable(
				"dbo.TblLineasXTercero",
				c => new
				{
					StrLinea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrLinea, t.StrTercero });

			CreateTable(
				"dbo.TblLiqDef",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Int(nullable: false),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntValor = c.Decimal(precision: 18, scale: 0, storeType: "numeric"),
					StrDetalle = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.IntContrato, t.StrConcepto, t.IntDocumento });

			CreateTable(
				"dbo.TblLogCopias",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntEmpresa = c.Short(nullable: false),
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					StrRutaCopias = c.String(maxLength: 250, unicode: false),
					DatFecha = c.DateTime(),
					StrAplicativo = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblMarcaciones",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50),
					DatFecha = c.DateTime(nullable: false),
					IntDispositivo = c.Int(nullable: false),
					IntOperacion = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrEmpleado, t.DatFecha, t.IntDispositivo });

			CreateTable(
				"dbo.TblMaxMinInf",
				c => new
				{
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false),
					IntSaldo = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntMaximo = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntMinimo = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntMenMin = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntMayMax = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntUnEmp = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPromedio = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntTransito = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					StrProveedor = c.String(maxLength: 50, unicode: false),
					IntPrecioCompra = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntReorden = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					StrMoneda = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrUsuario, t.StrProducto, t.IntBodega });

			CreateTable(
				"dbo.TblMMConceptos",
				c => new
				{
					StrIdConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 500, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdConcepto);

			CreateTable(
				"dbo.TblMMConceptosFormato",
				c => new
				{
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrFormato = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrConcepto, t.StrFormato })
				.ForeignKey("dbo.TblMMFormatos", t => t.StrFormato, cascadeDelete: true)
				.ForeignKey("dbo.TblMMConceptos", t => t.StrConcepto, cascadeDelete: true)
				.Index(t => t.StrConcepto)
				.Index(t => t.StrFormato);

			CreateTable(
				"dbo.TblMMFormatos",
				c => new
				{
					StrIdFormato = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 255, unicode: false),
					IntVersion = c.Int(nullable: false),
					IntEstado = c.Short(nullable: false),
					IntManConcepto = c.Short(nullable: false),
					IntManTercero2 = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdFormato);

			CreateTable(
				"dbo.TblMMParametros",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					StrFormato = c.String(nullable: false, maxLength: 50, unicode: false),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntCol = c.Int(nullable: false),
					StrCuenta = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCuentaF = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Int(nullable: false),
					IntTope = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					BitActiva = c.Boolean(nullable: false),
					BitCambiaSigno = c.Boolean(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrFormato, t.StrConcepto, t.IntCol, t.StrCuenta })
				.ForeignKey("dbo.TblMMFormatos", t => t.StrFormato, cascadeDelete: true)
				.ForeignKey("dbo.TblMMConceptos", t => t.StrConcepto, cascadeDelete: true)
				.Index(t => t.StrFormato)
				.Index(t => t.StrConcepto);

			CreateTable(
				"dbo.TblMMDatos",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntEmpresa = c.Int(nullable: false),
					IntAno = c.Int(nullable: false),
					StrFormato = c.String(maxLength: 50, unicode: false),
					StrConcepto = c.String(maxLength: 50, unicode: false),
					StrTipoDoc = c.String(maxLength: 50, unicode: false),
					StrNit = c.String(maxLength: 50, unicode: false),
					StrDv = c.String(maxLength: 50, unicode: false),
					StrPApellido = c.String(maxLength: 150, unicode: false),
					StrSApellido = c.String(maxLength: 50, unicode: false),
					StrPNombre = c.String(maxLength: 50, unicode: false),
					StrSNombre = c.String(maxLength: 50, unicode: false),
					StrRazSocial = c.String(maxLength: 150, unicode: false),
					StrDireccion = c.String(maxLength: 80, unicode: false),
					StrDpto = c.String(maxLength: 50, unicode: false),
					StrMunicipio = c.String(maxLength: 50, unicode: false),
					StrPais = c.String(maxLength: 50, unicode: false),
					StrEmail = c.String(maxLength: 200, unicode: false),
					IntValor = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor1 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor2 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor3 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor4 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor5 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor6 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor7 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor8 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor9 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor10 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor11 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor12 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor13 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor14 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor15 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor16 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor17 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor18 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					StrTipoDoc2 = c.String(maxLength: 50, unicode: false),
					StrNit2 = c.String(maxLength: 50, unicode: false),
					StrDv2 = c.String(maxLength: 50, unicode: false),
					StrPApellido2 = c.String(maxLength: 150, unicode: false),
					StrSApellido2 = c.String(maxLength: 50, unicode: false),
					StrPNombre2 = c.String(maxLength: 50, unicode: false),
					StrSNombre2 = c.String(maxLength: 50, unicode: false),
					StrRazSocial2 = c.String(maxLength: 150, unicode: false),
					StrDireccion2 = c.String(maxLength: 80, unicode: false),
					StrDpto2 = c.String(maxLength: 50, unicode: false),
					StrMunicipio2 = c.String(maxLength: 50, unicode: false),
					StrPais2 = c.String(maxLength: 50, unicode: false),
					DatFecha1 = c.DateTime(storeType: "date"),
					DatFecha2 = c.DateTime(storeType: "date"),
					DatFecha3 = c.DateTime(storeType: "date"),
					StrDpto3 = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
					IntValor19 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor20 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor21 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor22 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor23 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor24 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor25 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntValor26 = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblMMDatosEnca",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					IntAno = c.Int(nullable: false),
					StrFormato = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEstado = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.StrFormato });

			CreateTable(
				"dbo.TblMMFormatosValor",
				c => new
				{
					StrFormato = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValor = c.Int(nullable: false),
					StrCodigo = c.String(maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrFormato, t.IntValor });

			CreateTable(
				"dbo.TblMMTemporal",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					StrTercero = c.String(maxLength: 50, unicode: false),
					StrConcepto = c.String(maxLength: 50, unicode: false),
					IntValorX = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntBaseX = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntDebitoX = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntCreditoX = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor3 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor4 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor5 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor6 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor7 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor8 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor9 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblModelos",
				c => new
				{
					StrModelo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrNombre = c.String(maxLength: 255, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrModelo);

			CreateTable(
				"dbo.TblMotivosRechCot",
				c => new
				{
					StrCodMotivo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrCodMotivo);

			CreateTable(
				"dbo.TblNominaDian",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntMes = c.Short(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Int(nullable: false),
					StrDocumento = c.String(nullable: false, maxLength: 50, unicode: false),
					intValorPagos = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					intValorDeducciones = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					intValorNetos = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntProceso = c.Int(),
					IntEstado = c.Short(),
					IntEstadoNomniaE = c.Short(),
					StrRutaPDF = c.String(maxLength: 255, unicode: false),
					StrRutaXML = c.String(maxLength: 255, unicode: false),
					StrUrlAuditoria = c.String(maxLength: 255, unicode: false),
					IntEnviar = c.Boolean(nullable: false),
					StrNominaECude = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
					Strmensaje = c.String(maxLength: 500, unicode: false),
					DatFechaEnvio = c.DateTime(),
					DatFechaProceso = c.DateTime(),
					StrNominaDianGuid = c.String(maxLength: 50, unicode: false),
					IntVariacionNomina = c.Boolean(nullable: false),
					IntReenvio = c.Short(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntMes, t.StrEmpleado, t.IntContrato, t.StrDocumento });

			CreateTable(
				"dbo.TblNominaDianAjuste",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntMes = c.Short(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Int(nullable: false),
					StrDocumento = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDocumentoPpal = c.String(nullable: false, maxLength: 50, unicode: false),
					intValorPagos = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					intValorDeducciones = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					intValorNetos = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntProceso = c.Int(),
					IntEstado = c.Short(),
					IntEstadoNomniaE = c.Short(),
					StrRutaPDF = c.String(maxLength: 255, unicode: false),
					StrRutaXML = c.String(maxLength: 255, unicode: false),
					StrUrlAuditoria = c.String(maxLength: 255, unicode: false),
					IntEnviar = c.Boolean(nullable: false),
					StrNominaECude = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
					Strmensaje = c.String(maxLength: 500, unicode: false),
					DatFechaEnvio = c.DateTime(),
					DatFechaProceso = c.DateTime(),
					StrNominaDianGuid = c.String(maxLength: 50, unicode: false),
					IntReenvio = c.Short(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntMes, t.StrEmpleado, t.IntContrato, t.StrDocumento });

			CreateTable(
				"dbo.TblNoServicio",
				c => new
				{
					DatFecha = c.DateTime(nullable: false),
					IntEmpresa = c.Int(nullable: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrReferencia = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTipo = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.DatFecha);

			CreateTable(
				"dbo.TblNotasEF",
				c => new
				{
					IntInforme = c.Int(nullable: false),
					IntAno = c.Int(nullable: false),
					StrNota = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTitulo = c.String(maxLength: 50, unicode: false),
					StrDescripcion = c.String(unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntInforme, t.IntAno, t.StrNota });

			CreateTable(
				"dbo.TblNotasUGPP",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntAno = c.Int(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrDescripcion = c.String(unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.IntAno, t.IntPeriodo });

			CreateTable(
				"dbo.TblOpcExtrasXPerfil",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					IntTipo = c.Int(nullable: false),
					Perfil = c.String(nullable: false, maxLength: 50, unicode: false),
					StrValor = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValor = c.Int(nullable: false),
					IntEstadoDoc = c.Int(nullable: false),
					Activado = c.Boolean(nullable: false),
					Editar = c.Boolean(nullable: false),
					Ingresar = c.Boolean(nullable: false),
					Eliminar = c.Boolean(nullable: false),
					Anular = c.Boolean(nullable: false),
					Imprimir = c.Boolean(nullable: false),
					Gestion = c.Boolean(nullable: false),
					Seguimiento = c.Boolean(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTipo, t.Perfil, t.StrValor, t.IntValor });

			CreateTable(
				"dbo.TblOpcExtrasXUsuario",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					IntTipo = c.Int(nullable: false),
					Usuario = c.String(nullable: false, maxLength: 50, unicode: false),
					StrValor = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValor = c.Int(nullable: false),
					IntEstadoDoc = c.Int(nullable: false),
					Activado = c.Boolean(nullable: false),
					Editar = c.Boolean(nullable: false),
					Ingresar = c.Boolean(nullable: false),
					Eliminar = c.Boolean(nullable: false),
					Anular = c.Boolean(nullable: false),
					Imprimir = c.Boolean(nullable: false),
					Gestion = c.Boolean(nullable: false),
					Seguimiento = c.Boolean(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTipo, t.Usuario, t.StrValor, t.IntValor });

			CreateTable(
				"dbo.TblOpcionesAyuda",
				c => new
				{
					IdOpcion = c.String(nullable: false, maxLength: 50, unicode: false),
					Descripcion = c.String(nullable: false, maxLength: 255, unicode: false),
					StrAyuda = c.String(),
					IntNuevo = c.Boolean(nullable: false),
				})
				.PrimaryKey(t => t.IdOpcion);

			CreateTable(
				"dbo.TblOpcionesAyudaGuiada",
				c => new
				{
					Aplicacion = c.Int(nullable: false),
					IdOpcion = c.String(nullable: false, maxLength: 50, unicode: false),
					Descripcion = c.String(nullable: false, maxLength: 255, unicode: false),
					Edicion = c.Int(nullable: false),
					StrElement = c.String(maxLength: 50, unicode: false),
					StrPath = c.String(maxLength: 255, unicode: false),
					StrPlacement = c.String(maxLength: 255, unicode: false),
					StrContent = c.String(),
				})
				.PrimaryKey(t => new { t.Aplicacion, t.IdOpcion });

			CreateTable(
				"dbo.TblOpcRapXUsuario",
				c => new
				{
					Opcion = c.String(nullable: false, maxLength: 50, unicode: false),
					Usuario = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.Opcion, t.Usuario });

			CreateTable(
				"dbo.TblOperaciones",
				c => new
				{
					IntIdOperacion = c.Int(nullable: false),
					StrOperacion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdOperacion);

			CreateTable(
				"dbo.TblPagoEConfirmacion",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrIdPlataforma = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdHgi = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEstadoVerificacion = c.Short(nullable: false),
					DatFecha = c.DateTime(nullable: false),
					StrTicketID = c.String(maxLength: 50, unicode: false),
					StrTransaccionPago = c.String(maxLength: 50, unicode: false),
					IntEstadoPago = c.Int(),
					StrCliente = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCampo1 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCampo2 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCampo3 = c.String(nullable: false, maxLength: 50, unicode: false),
					IntCicloTransaccion = c.Int(),
					StrCodigoBanco = c.String(maxLength: 50, unicode: false),
					IntCodigoServicio = c.Int(),
					IntFormaPago = c.Int(),
					StrCodigoFranquicia = c.String(maxLength: 50, unicode: false),
					IntValorPago = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					DatFechaVerificacion = c.DateTime(),
					StrMensaje = c.String(maxLength: 500, unicode: false),
					StrCodigoBancoPago = c.String(maxLength: 50, unicode: false),
					IntDocPago = c.Short(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrIdPlataforma, t.StrIdHgi });

			CreateTable(
				"dbo.TblPagoEDocumentos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrIdPlataforma = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdHgi = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdBanco = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValorPago = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrIdPlataforma, t.StrIdHgi, t.IntDocumento, t.IntTransaccion });

			CreateTable(
				"dbo.TblParAjustesInflacion",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntEmpresa = c.Int(),
					StrCAjustar = c.String(maxLength: 50, unicode: false),
					StrCDebito = c.String(maxLength: 50, unicode: false),
					StrCCredito = c.String(maxLength: 50, unicode: false),
					IntVisible = c.Short(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblParametrosCia",
				c => new
				{
					IntCompania = c.Int(nullable: false),
					StrRutaPublica = c.String(maxLength: 50, unicode: false),
					StrUsuario = c.String(maxLength: 50, unicode: false),
					StrClave = c.String(maxLength: 50, unicode: false),
					IntTPProductos = c.Int(nullable: false),
					IntTPImgProductos = c.Int(nullable: false),
					IntTPDocumentos = c.Int(nullable: false),
					IntListaPreciosDef = c.Int(nullable: false),
					IntNivelesRep = c.Int(nullable: false),
					IntValAud = c.Short(nullable: false),
					IntRegistrosMax = c.Int(nullable: false),
					IntRegistrosBloque = c.Int(nullable: false),
					StrUrlPlataformaServicios = c.String(nullable: false, maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
					StrUsuarioHgi = c.String(nullable: false, maxLength: 50, unicode: false),
					StrUsuarioEnvios = c.String(maxLength: 50, unicode: false),
					StrClaveEnvios = c.String(maxLength: 50, unicode: false),
					StrApiKey = c.String(unicode: false),
					StrUrlServiciosWeb = c.String(maxLength: 200, unicode: false),
					IntCiaSyncServicios = c.Int(),
				})
				.PrimaryKey(t => t.IntCompania);

			CreateTable(
				"dbo.TblParametrosComisionFPago",
				c => new
				{
					StrVendedor = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTipo = c.String(nullable: false, maxLength: 50, unicode: false),
					IntFormaPago = c.Short(nullable: false),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntComision = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrVendedor, t.StrTipo, t.IntFormaPago });

			CreateTable(
				"dbo.TblParametrosContabilidadNom",
				c => new
				{
					IntId = c.Int(nullable: false),
					IntEmpresa = c.Int(nullable: false),
					IntTipo = c.Short(nullable: false),
					IntDestino = c.Int(nullable: false),
					IntSeccion = c.Int(nullable: false),
					StrConcepto = c.String(nullable: false, maxLength: 10, unicode: false),
					IntValor = c.String(maxLength: 50, unicode: false),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCcosto = c.String(nullable: false, maxLength: 100, unicode: false),
					StrSubCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrEPPF = c.String(nullable: false, maxLength: 50, unicode: false),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrNaturaleza = c.Int(nullable: false),
					StrCuentaPCGA = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCuentaNIIF = c.String(nullable: false, maxLength: 50, unicode: false),
					StrComprobante = c.String(maxLength: 50, unicode: false),
					StrFecha = c.DateTime(),
					StrDocumento = c.String(maxLength: 50, unicode: false),
					StrDocRef = c.String(maxLength: 50, unicode: false),
					StrNit = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero2 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSucursalCon = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCcostoCon = c.String(nullable: false, maxLength: 100, unicode: false),
					StrSubCCostoCon = c.String(nullable: false, maxLength: 50, unicode: false),
					IntBase = c.String(maxLength: 50, unicode: false),
					IntRegimen = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDetalle = c.String(maxLength: 50, unicode: false),
					IntVigente = c.Short(nullable: false),
					StrAgrupar = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntId, t.IntEmpresa, t.IntTipo });

			CreateTable(
				"dbo.TblParametrosMesas",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrMesa = c.String(nullable: false, maxLength: 50, unicode: false),
					StrEstablecimiento = c.String(nullable: false, maxLength: 50, unicode: false),
					IntPosicionY = c.Int(nullable: false),
					IntPosicionX = c.Int(nullable: false),
					IntAncho = c.Int(nullable: false),
					IntAlto = c.Int(nullable: false),
					Imagen = c.Binary(),
					IntUnido = c.Int(nullable: false),
					StrMesaUnida = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrMesa, t.StrEstablecimiento });

			CreateTable(
				"dbo.TblParametrosSms",
				c => new
				{
					IntIdEmpresa = c.Short(nullable: false),
					StrSerial = c.String(maxLength: 50, unicode: false),
					StrHostEnvio = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdEmpresa);

			CreateTable(
				"dbo.TblParAperturaNIIF",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrCuentaPCGA = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCuentaNIIF = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDetalle = c.String(maxLength: 50, unicode: false),
					BolAplica = c.Boolean(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrCuentaPCGA });

			CreateTable(
				"dbo.TblParCierreAnual",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntModo = c.Int(),
					IntEmpresa = c.Int(),
					StrCInicial = c.String(maxLength: 50, unicode: false),
					StrCFinal = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Short(),
					StrCDestino = c.String(maxLength: 50, unicode: false),
					IntVisible = c.Short(),
					IntGrupo = c.Int(),
					IdSeguridad = c.Guid(nullable: false),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblParDeterioroCartera",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					StrTipoTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrClase = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEdad1 = c.Int(nullable: false),
					IntEdad2 = c.Int(nullable: false),
					IntPorcentaje = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrTipoTercero, t.StrClase, t.IntEdad1 });

			CreateTable(
				"dbo.TblParDisCosto",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntModo = c.Int(),
					IntEmpresa = c.Int(),
					StrCAjustar = c.String(maxLength: 50, unicode: false),
					StrCAjusteC = c.String(maxLength: 50, unicode: false),
					StrCCosto = c.String(maxLength: 50, unicode: false),
					StrCAjInfl = c.String(maxLength: 50, unicode: false),
					IntVisible = c.Short(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblParDisValores",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					IntModo = c.Int(nullable: false),
					StrCAjustar = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCAjusteC = c.String(maxLength: 50, unicode: false),
					IntVariable = c.Int(),
					IntSucursal = c.Boolean(),
					IntCCosto = c.Boolean(),
					IntSubCCosto = c.Boolean(),
					IntVisible = c.Boolean(),
					IdSeguridad = c.Guid(nullable: false),
					IntTipo = c.Int(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntModo, t.StrCAjustar });

			CreateTable(
				"dbo.TblParIndirectos",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntModo = c.Int(),
					IntEmpresa = c.Int(),
					StrSucursal = c.String(maxLength: 50, unicode: false),
					StrCCosto = c.String(maxLength: 50, unicode: false),
					StrSubCCosto = c.String(maxLength: 50, unicode: false),
					StrCBase = c.String(maxLength: 50, unicode: false),
					StrCDebito = c.String(maxLength: 50, unicode: false),
					StrCCredito = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Int(),
					StrSucursalDes = c.String(maxLength: 50, unicode: false),
					StrCCostoDes = c.String(maxLength: 50, unicode: false),
					StrSubCCostoDes = c.String(maxLength: 50, unicode: false),
					IntPorcentaje = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntVisible = c.Boolean(),
					IntGrupo = c.Short(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TblParInstrumentosF",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTipo = c.Int(nullable: false),
					StrCuentaOrigen = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTiempo = c.Int(nullable: false),
					IntTasa = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrCuentaDebito = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCuentaCredito = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDetalle = c.String(maxLength: 50, unicode: false),
					BolAplica = c.Boolean(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTipo, t.StrCuentaOrigen });

			CreateTable(
				"dbo.TblPendientes",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					IntDocumento = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntDocumento });

			CreateTable(
				"dbo.TblPendientesDoc",
				c => new
				{
					Intid = c.Int(nullable: false, identity: true),
					IntEmpresa = c.Short(),
					IntTransaccion = c.Short(),
					IntDocumento = c.Int(),
					StrPendiente = c.String(maxLength: 255, unicode: false),
					BitEstado = c.Boolean(nullable: false),
					DateFechaCierre = c.DateTime(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.Intid);

			CreateTable(
				"dbo.TblPerfiles",
				c => new
				{
					IdPerfil = c.String(nullable: false, maxLength: 50, unicode: false),
					Descripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IdPerfil);

			CreateTable(
				"dbo.TblPlantillaCorreo",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntTipoPlantilla = c.Short(nullable: false),
					StrTitulo = c.String(maxLength: 50, unicode: false),
					StrMensaje = c.String(maxLength: 500, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntTipoPlantilla });

			CreateTable(
				"dbo.TblPlantillas",
				c => new
				{
					Informe = c.String(nullable: false, maxLength: 100, unicode: false),
					Usuario = c.String(nullable: false, maxLength: 50, unicode: false),
					Aplicacion = c.Int(nullable: false),
					Plantilla = c.String(nullable: false, maxLength: 50, unicode: false),
					Titulo = c.String(maxLength: 100, unicode: false),
					StrFuenteNom = c.String(maxLength: 50, unicode: false),
					IntFuenteTam = c.Decimal(precision: 5, scale: 2, storeType: "numeric"),
					AgrupaSeccion = c.Boolean(nullable: false),
					Agrupa11 = c.Boolean(),
					Agrupa21 = c.Boolean(),
					Agrupa31 = c.Boolean(),
					Agrupa41 = c.Boolean(),
					Agrupa51 = c.Boolean(),
					Agrupa61 = c.Boolean(),
					Agrupa71 = c.Boolean(),
					Agrupa81 = c.Boolean(),
					Agrupa91 = c.Boolean(),
					Muestra1 = c.Boolean(),
					Muestra2 = c.Boolean(),
					Muestra3 = c.Boolean(),
					Muestra4 = c.Boolean(),
					Muestra5 = c.Boolean(),
					Muestra6 = c.Boolean(),
					Muestra7 = c.Boolean(),
					Muestra8 = c.Boolean(),
					Muestra9 = c.Boolean(),
					StrCampo1 = c.String(maxLength: 50, unicode: false),
					StrCampo2 = c.String(maxLength: 50, unicode: false),
					StrCampo3 = c.String(maxLength: 50, unicode: false),
					StrCampo4 = c.String(maxLength: 50, unicode: false),
					StrCampo5 = c.String(maxLength: 50, unicode: false),
					StrCampo6 = c.String(maxLength: 50, unicode: false),
					StrCampo7 = c.String(maxLength: 50, unicode: false),
					StrCampo8 = c.String(maxLength: 50, unicode: false),
					StrCampo9 = c.String(maxLength: 50, unicode: false),
					StrOrden1 = c.String(maxLength: 50, unicode: false),
					StrOrden2 = c.String(maxLength: 50, unicode: false),
					StrOrden3 = c.String(maxLength: 50, unicode: false),
					StrOrden4 = c.String(maxLength: 50, unicode: false),
					StrOrden5 = c.String(maxLength: 50, unicode: false),
					StrOrden6 = c.String(maxLength: 50, unicode: false),
					StrOrden7 = c.String(maxLength: 50, unicode: false),
					StrOrden8 = c.String(maxLength: 50, unicode: false),
					StrOrden9 = c.String(maxLength: 50, unicode: false),
					IntOrden1 = c.Short(),
					IntOrden2 = c.Short(),
					IntOrden3 = c.Short(),
					IntOrden4 = c.Short(),
					IntOrden5 = c.Short(),
					IntOrden6 = c.Short(),
					IntOrden7 = c.Short(),
					IntOrden8 = c.Short(),
					IntOrden9 = c.Short(),
					IntAlto1 = c.Int(),
					IntAlto2 = c.Int(),
					IntAlto3 = c.Int(),
					IntAlto4 = c.Int(),
					IntAlto5 = c.Int(),
					IntAlto6 = c.Int(),
					IntAlto7 = c.Int(),
					IntAlto8 = c.Int(),
					IntAlto9 = c.Int(),
					IntSp1 = c.Short(),
					IntSp2 = c.Short(),
					IntSp3 = c.Short(),
					IntSp4 = c.Short(),
					IntSp5 = c.Short(),
					IntSp6 = c.Short(),
					IntSp7 = c.Short(),
					IntSp8 = c.Short(),
					IntSp9 = c.Short(),
					IntBorde1 = c.Int(),
					IntBorde2 = c.Int(),
					IntBorde3 = c.Int(),
					IntBorde4 = c.Int(),
					IntBorde5 = c.Int(),
					IntBorde6 = c.Int(),
					IntBorde7 = c.Int(),
					IntBorde8 = c.Int(),
					IntBorde9 = c.Int(),
					StrTexto1 = c.String(unicode: false),
					StrTexto2 = c.String(unicode: false),
					StrTexto3 = c.String(unicode: false),
					StrTexto4 = c.String(unicode: false),
					StrTexto5 = c.String(unicode: false),
					StrTexto6 = c.String(unicode: false),
					StrTexto7 = c.String(unicode: false),
					StrTexto8 = c.String(unicode: false),
					StrTexto9 = c.String(unicode: false),
					IntRepite1 = c.Short(),
					IntRepite2 = c.Short(),
					IntRepite3 = c.Short(),
					IntRepite4 = c.Short(),
					IntRepite5 = c.Short(),
					IntRepite6 = c.Short(),
					IntRepite7 = c.Short(),
					IntRepite8 = c.Short(),
					IntRepite9 = c.Short(),
					StrCol1 = c.String(maxLength: 50, unicode: false),
					StrCol2 = c.String(maxLength: 50, unicode: false),
					StrCol3 = c.String(maxLength: 50, unicode: false),
					StrCol4 = c.String(maxLength: 50, unicode: false),
					StrCol5 = c.String(maxLength: 50, unicode: false),
					StrCol6 = c.String(maxLength: 50, unicode: false),
					StrCol7 = c.String(maxLength: 50, unicode: false),
					StrCol8 = c.String(maxLength: 50, unicode: false),
					StrCol9 = c.String(maxLength: 50, unicode: false),
					StrCol10 = c.String(maxLength: 50, unicode: false),
					IntAnchoCol1 = c.Int(),
					IntAnchoCol2 = c.Int(),
					IntAnchoCol3 = c.Int(),
					IntAnchoCol4 = c.Int(),
					IntAnchoCol5 = c.Int(),
					IntAnchoCol6 = c.Int(),
					IntAnchoCol7 = c.Int(),
					IntAnchoCol8 = c.Int(),
					IntAnchoCol9 = c.Int(),
					IntAnchoCol10 = c.Int(),
					StrTxt1 = c.String(unicode: false),
					StrTxt2 = c.String(unicode: false),
					StrTxt3 = c.String(unicode: false),
					StrTxt4 = c.String(unicode: false),
					StrTxt5 = c.String(unicode: false),
					StrTxt6 = c.String(unicode: false),
					StrTxt7 = c.String(unicode: false),
					StrTxt8 = c.String(unicode: false),
					StrTxt9 = c.String(unicode: false),
					IntChk1 = c.Int(),
					IntChk2 = c.Int(),
					IntChk3 = c.Int(),
					IntChk4 = c.Int(),
					IntChk5 = c.Int(),
					IntChk6 = c.Int(),
					IntChk7 = c.Int(),
					IntChk8 = c.Int(),
					IntChk9 = c.Int(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.Informe, t.Usuario, t.Aplicacion, t.Plantilla });

			CreateTable(
				"dbo.TblPlantillasGr",
				c => new
				{
					Aplicacion = c.Int(nullable: false),
					Grafico = c.String(nullable: false, maxLength: 50, unicode: false),
					Usuario = c.String(nullable: false, maxLength: 50, unicode: false),
					Plantilla = c.String(nullable: false, maxLength: 50, unicode: false),
					Campo = c.String(nullable: false, maxLength: 50, unicode: false),
					Area = c.Int(),
					Indice = c.Int(),
					Intervalo = c.Int(),
					Ancho = c.Int(),
					ValorCampo = c.String(unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.Aplicacion, t.Grafico, t.Usuario, t.Plantilla, t.Campo });

			CreateTable(
				"dbo.TblPlantillasReportes",
				c => new
				{
					StrIdReporte = c.String(nullable: false, maxLength: 3),
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					Aplicacion = c.Int(nullable: false),
					StrPlantilla = c.String(nullable: false, maxLength: 50, unicode: false),
					StrPlantillaFiltros = c.String(unicode: false),
					StrPlantillaCampos = c.String(unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrIdReporte, t.StrUsuario, t.Aplicacion, t.StrPlantilla });

			CreateTable(
				"dbo.TblPlu2",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntMes = c.Short(nullable: false),
					StrTipoPlanilla = c.String(nullable: false, maxLength: 1, unicode: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Int(nullable: false),
					IntId = c.Int(nullable: false),
					StrNombre = c.String(maxLength: 50, unicode: false),
					DatFecIngreso = c.DateTime(storeType: "date"),
					DatFecRetiro = c.DateTime(storeType: "date"),
					ExoneracionParaf = c.String(nullable: false, maxLength: 1, unicode: false),
					ING = c.String(maxLength: 1, unicode: false),
					RET = c.String(maxLength: 1, unicode: false),
					TDE = c.String(maxLength: 1, unicode: false),
					TAE = c.String(maxLength: 1, unicode: false),
					TDP = c.String(maxLength: 1, unicode: false),
					TAP = c.String(maxLength: 1, unicode: false),
					VSP = c.String(maxLength: 1, unicode: false),
					DatFecIniVSP = c.DateTime(storeType: "date"),
					VTE = c.String(maxLength: 1, unicode: false),
					VST = c.String(maxLength: 1, unicode: false),
					SLN = c.String(maxLength: 1, unicode: false),
					DatFecIniSLN = c.DateTime(storeType: "date"),
					DatFecFinSLN = c.DateTime(storeType: "date"),
					IntDiasSLN = c.String(maxLength: 1, unicode: false),
					IGE = c.String(maxLength: 1, unicode: false),
					DatFecIniIGE = c.DateTime(storeType: "date"),
					DatFecFinIGE = c.DateTime(storeType: "date"),
					IntdiasIGE = c.String(maxLength: 1, unicode: false),
					LMA = c.String(maxLength: 1, unicode: false),
					DatFecIniLMA = c.DateTime(storeType: "date"),
					DatFecFinLMA = c.DateTime(storeType: "date"),
					IntDiasLMA = c.String(maxLength: 1, unicode: false),
					VAC = c.String(maxLength: 1, unicode: false),
					DatFecIniVacLr = c.DateTime(storeType: "date"),
					DatFecFinVacLr = c.DateTime(storeType: "date"),
					IntDiasVAC = c.Int(nullable: false),
					StrLicenciaRemunerada = c.String(maxLength: 1, unicode: false),
					IntDiasLicenciaRemunerada = c.String(maxLength: 1, unicode: false),
					AVP = c.String(maxLength: 1, unicode: false),
					VCP = c.String(maxLength: 1, unicode: false),
					DatFecIniVCT = c.DateTime(storeType: "date"),
					DatFecFinVCT = c.DateTime(storeType: "date"),
					IRP = c.Short(),
					DatFecIniIRL = c.DateTime(storeType: "date"),
					DatFecFinIRL = c.DateTime(storeType: "date"),
					StrCodAfp = c.String(maxLength: 6, unicode: false),
					StrCodAfpT = c.String(maxLength: 6, unicode: false),
					StrCodEps = c.String(maxLength: 6, unicode: false),
					StrCodEpsT = c.String(maxLength: 6, unicode: false),
					StrCodCCf = c.String(maxLength: 6, unicode: false),
					IntDiasLaborales = c.Int(nullable: false),
					IntDiasCotP = c.Short(nullable: false),
					IntDiasCotS = c.Short(nullable: false),
					IntDiasCotRP = c.Short(nullable: false),
					IntDiasCotCCF = c.Short(nullable: false),
					IntDiasCotPF = c.Short(nullable: false),
					IntBasico = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IBCOtros = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntIBCP = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntIBCS = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntIBCRP = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntIBCCCF = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntIBCPF = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntTarP = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntCotP = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntApoVolCotP = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntApoVolEmpP = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntApoFspSSol = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntApoFspSSub = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntApovrNoRet = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntTarS = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntCotS = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntUpcAdic = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					StrAutIncEg = c.String(maxLength: 15, unicode: false),
					IntVrIncEg = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					StrAutIncLm = c.String(maxLength: 15, unicode: false),
					IntVrIncLm = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntTarRp = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntCtRP = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntCotRp = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntTarCC = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntCotCC = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntTarSena = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntCotSena = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntTarIcbf = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntCotIcbf = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntTarEsap = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntCotEsap = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntTarMen = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntCotMen = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntNovedad = c.Int(nullable: false),
					IntValorNoIBC = c.Decimal(nullable: false, precision: 12, scale: 0, storeType: "numeric"),
					IntHorasLr = c.Int(nullable: false),
					IntHorasLaboradas = c.Int(nullable: false),
					IntValorVacionesCom = c.Int(nullable: false),
					IntDiasVacionesCom = c.Int(nullable: false),
					IntDiasIncapacidad = c.Int(nullable: false),
					IntDiasVacaciones = c.Int(nullable: false),
					StrRiesgoAFP = c.String(maxLength: 2, unicode: false),
					StrBeneficiarioPacto = c.String(maxLength: 50, unicode: false),
					IntRegPadre = c.Short(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntMes, t.StrTipoPlanilla, t.StrEmpleado, t.IntContrato, t.IntId });

			CreateTable(
				"dbo.TblPlu4",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntMes = c.Short(nullable: false),
					StrEps = c.String(nullable: false, maxLength: 50, unicode: false),
					StrAutPI = c.String(maxLength: 50, unicode: false),
					IntValPI = c.Int(),
					StrAutDLM = c.String(maxLength: 50, unicode: false),
					IntValDLM = c.Int(),
					StrNroPlanSF = c.Int(),
					IntValSFCo = c.Int(),
					IntValSFUa = c.Int(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntMes, t.StrEps });

			CreateTable(
				"dbo.TblPlu5",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntMes = c.Short(nullable: false),
					StrArp = c.String(nullable: false, maxLength: 50, unicode: false),
					StrAutPI = c.String(maxLength: 50, unicode: false),
					IntValPI = c.Int(),
					IntVrAPoOS = c.Int(),
					StrNroPlanSF = c.Int(),
					IntValSF = c.Int(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntMes, t.StrArp });

			CreateTable(
				"dbo.TblPOSParametro1",
				c => new
				{
					StrIdParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdParametro);

			CreateTable(
				"dbo.TblPOSParametro2",
				c => new
				{
					StrIdParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdParametro);

			CreateTable(
				"dbo.TblPreciosXBodegas",
				c => new
				{
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTipoTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntListaPrecios = c.Short(nullable: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValorUnitario = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntBodega, t.IntTipoTercero, t.IntListaPrecios, t.StrProducto });

			CreateTable(
				"dbo.TblPrecioUnitario",
				c => new
				{
					IntIdPrecioUnitario = c.Short(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdPrecioUnitario);

			CreateTable(
				"dbo.TblPrestaciones",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntCesantiasDiasBase = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntCesantiasDias = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntCesantiasValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntCesantiasIntereses = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVacacionesDiasBase = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVacacionesDias = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntVacacionesValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrEmpleado);

			CreateTable(
				"dbo.TblPresupuestoCon",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Int(nullable: false),
					IntPeriodo = c.Int(nullable: false),
					StrCuenta = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSubCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrCuenta, t.StrSucursal, t.StrCCosto, t.StrSubCCosto });

			CreateTable(
				"dbo.TblPresupuestoVentas",
				c => new
				{
					IntEmpresa = c.Int(nullable: false),
					IntAno = c.Int(nullable: false),
					IntPeriodo = c.Int(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSubCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrVendedor = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntCantidad = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrDato0 = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
					StrLote = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTalla = c.String(nullable: false, maxLength: 50, unicode: false),
					StrColor = c.String(nullable: false, maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.IntTransaccion, t.StrSucursal, t.StrCCosto, t.StrSubCCosto, t.StrVendedor, t.StrTercero, t.StrProducto });

			CreateTable(
				"dbo.TblProdActividad",
				c => new
				{
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDias = c.Int(nullable: false),
					StrActividad = c.String(nullable: false, maxLength: 50, unicode: false),
					StrObservaciones = c.String(maxLength: 1000, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrProducto, t.IntDias, t.StrActividad });

			CreateTable(
				"dbo.TblProductosModelo",
				c => new
				{
					StrModelo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdTipo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntCantidad = c.Int(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrModelo, t.StrIdTipo, t.StrIdProducto });

			CreateTable(
				"dbo.TblProgramacionPagos",
				c => new
				{
					DatFecha = c.DateTime(nullable: false, storeType: "date"),
					IntEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntDocRef = c.String(nullable: false, maxLength: 50, unicode: false),
					StrParametroDoc = c.String(nullable: false, maxLength: 50, unicode: false),
					IntSaldo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntPago = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrDetalle = c.String(maxLength: 200, unicode: false),
					IntPagar = c.Boolean(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.DatFecha, t.IntEmpresa, t.IntTransaccion, t.IntDocumento });

			CreateTable(
				"dbo.TblPromocion",
				c => new
				{
					DatFechaI = c.DateTime(nullable: false),
					DatFechaF = c.DateTime(nullable: false),
					StrLinea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrGrupo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntPrecio = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntLista = c.Int(),
					IntDescuento = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					StrDescuento = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTipoTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
					StrClase = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTipo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrPParametro1 = c.String(nullable: false, maxLength: 50, unicode: false),
					StrBodega = c.String(nullable: false, maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => new { t.DatFechaI, t.DatFechaF, t.StrLinea, t.StrGrupo, t.StrProducto });

			CreateTable(
				"dbo.TblProvTecnologico",
				c => new
				{
					StrNit = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrNit);

			CreateTable(
				"dbo.TblPuntos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					DatFecha = c.DateTime(nullable: false, storeType: "date"),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntsaldoInicial = c.Int(nullable: false),
					IntPuntosPeriodo = c.Int(),
					IntPuntosRedimidos = c.Int(),
					IntPuntosvencidos = c.Int(),
					IntSaldoFinal = c.Int(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.DatFecha, t.StrTercero });

			CreateTable(
				"dbo.TblPuntosColombia",
				c => new
				{
					IntIdEmpresa = c.Short(nullable: false),
					StrUrlPuntosColombia = c.String(maxLength: 200),
					StrPrefijo = c.String(maxLength: 50),
					StrRutaCertificado = c.String(maxLength: 200),
					StrClaveCertificado = c.String(maxLength: 200),
					StrToken = c.String(maxLength: 200),
					DatFechaHora = c.DateTime(),
					StrClientID = c.String(maxLength: 200),
					StrClientSecret = c.String(maxLength: 200),
					StrScope = c.String(maxLength: 200),
					IntConsecutivoRedencion = c.Int(nullable: false),
					IntConsecutivoAcumulacion = c.Int(nullable: false),
					IntConsecutivoAnulacion = c.Int(nullable: false),
					StrUrlFtp = c.String(maxLength: 300, unicode: false),
					StrUsuario = c.String(maxLength: 50, unicode: false),
					StrClave = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdEmpresa);

			CreateTable(
				"dbo.TblPuntosXFPago",
				c => new
				{
					IntFormaPago = c.Short(nullable: false),
					IntTipo = c.Int(nullable: false),
					IntValorTotal = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPuntos = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntFormaPago, t.IntTipo });

			CreateTable(
				"dbo.TblPuntosXProductos",
				c => new
				{
					StrTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLinea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrGrupo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValorTotal = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntCantidad = c.Int(nullable: false),
					IntPuntos = c.Int(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrTransaccion, t.StrLinea, t.StrGrupo, t.StrProducto });

			CreateTable(
				"dbo.TblReferenciaControl",
				c => new
				{
					StrReferencia = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false),
					IntCantidad = c.Int(),
					StrObservaciones = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrReferencia, t.DatFecha });

			CreateTable(
				"dbo.TblReferenciasPendientes",
				c => new
				{
					StrReferencia = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false),
					StrObservaciones = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrReferencia, t.DatFecha });

			CreateTable(
				"dbo.TblReferenciaTipoEvento",
				c => new
				{
					StrReferencia = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTipoEvento = c.String(nullable: false, maxLength: 15, unicode: false),
					IntControl = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					StrObservaciones = c.String(maxLength: 50, unicode: false),
					IntUltimoControl = c.Int(),
					IntUltimoEvento = c.Int(),
					DatUltimoControl = c.DateTime(),
					DatUltimoEvento = c.DateTime(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrReferencia, t.StrTipoEvento });

			CreateTable(
				"dbo.TblRegimenTrib",
				c => new
				{
					IntIdRegimen = c.Short(nullable: false),
					StrDescripcion = c.String(maxLength: 100, unicode: false),
					PorRetIva = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					StrCodigoDian = c.String(maxLength: 5, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdRegimen);

			CreateTable(
				"dbo.TblRegistro",
				c => new
				{
					StrNombre = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEstado = c.Short(),
					StrRutaC = c.String(maxLength: 255, unicode: false),
					IntVersionBd = c.String(maxLength: 50, unicode: false),
					IntValAud = c.Short(nullable: false),
					StrNit = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrNombre);

			CreateTable(
				"dbo.TblReportes",
				c => new
				{
					StrIdReporte = c.String(nullable: false, maxLength: 3),
					StrDescripcion = c.String(nullable: false, maxLength: 50, unicode: false),
					StrReporte = c.String(),
					Activado = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdReporte);

			CreateTable(
				"dbo.TblReportesCampos",
				c => new
				{
					StrIdReporte = c.String(nullable: false, maxLength: 3),
					StrColumna = c.String(nullable: false, maxLength: 100),
					StrTipo = c.String(nullable: false, maxLength: 100),
					IntTotaliza = c.Boolean(nullable: false),
					IntOrden = c.Int(nullable: false),
				})
				.PrimaryKey(t => new { t.StrIdReporte, t.StrColumna });

			CreateTable(
				"dbo.TblRetencionIca",
				c => new
				{
					StrActividadEco = c.String(nullable: false, maxLength: 50, unicode: false),
					StrSucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					IntBaseIca = c.Int(nullable: false),
					IntPorcentajeIca = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrActividadEco, t.StrSucursal });

			CreateTable(
				"dbo.TblRetenedores",
				c => new
				{
					IntIdRetenedor = c.Short(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdRetenedor);

			CreateTable(
				"dbo.TblRetFuente",
				c => new
				{
					StrIdCodigo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntValor1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValor2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntPorcentaje = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntUvtSuma = c.Short(),
					IntUvtResta = c.Short(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdCodigo);

			CreateTable(
				"dbo.TblRetMinFuente",
				c => new
				{
					StrIdCodigo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntBase = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntRetencion = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdCodigo);

			CreateTable(
				"dbo.TblSaldosNomTmp",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					IntSaldoAnterior = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntIngresos = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					InTSalidas = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntSaldoActual = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntCuota = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntCuotaFija = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntTasa = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.StrConcepto, t.IntDocumento });

			CreateTable(
				"dbo.TblSeguimientoGps",
				c => new
				{
					IntIdentificador = c.Int(nullable: false, identity: true),
					IntIdMovil = c.Int(nullable: false),
					DatFechaHora = c.DateTime(nullable: false),
					IntAccion = c.Short(nullable: false),
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTransaccion = c.String(maxLength: 50, unicode: false),
					IntDocumento = c.Int(),
					StrLatitud = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLongitud = c.String(nullable: false, maxLength: 50, unicode: false),
					StrPrecision = c.String(maxLength: 50, unicode: false),
					StrAltura = c.String(maxLength: 50, unicode: false),
					StrVelocidad = c.String(maxLength: 50, unicode: false),
					StrCurso = c.String(maxLength: 50, unicode: false),
					StrObservaciones = c.String(unicode: false),
					StrDeviceId = c.String(maxLength: 50, unicode: false),
					StrImei = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdentificador);

			CreateTable(
				"dbo.TblSexos",
				c => new
				{
					IntIdSExo = c.Short(nullable: false),
					StrSexo = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdSExo);

			CreateTable(
				"dbo.TblSmsCampanias",
				c => new
				{
					StrIdCampania = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					StrDetalle = c.String(maxLength: 160, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdCampania);

			CreateTable(
				"dbo.TblSMSEnviados",
				c => new
				{
					Id = c.Int(nullable: false, identity: true),
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false),
					IntEnvio = c.Int(nullable: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrCelular = c.String(nullable: false, maxLength: 15, unicode: false),
					StrEstacion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntAplicativo = c.Int(nullable: false),
					StrResultado = c.String(nullable: false, maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.Id);

			CreateTable(
				"dbo.TblSmsEnvio",
				c => new
				{
					StrCelular = c.String(nullable: false, maxLength: 15, unicode: false),
					StrCampania = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrApellido = c.String(maxLength: 50, unicode: false),
					StrNombre = c.String(maxLength: 50, unicode: false),
					StrEmpresa = c.String(maxLength: 50, unicode: false),
					StrResultado = c.String(maxLength: 200, unicode: false),
					IntResultado = c.Short(),
					DatFecha = c.DateTime(),
					StrIdServidor = c.String(maxLength: 200, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrCelular, t.StrCampania });

			CreateTable(
				"dbo.TblSocios",
				c => new
				{
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntVal = c.Int(),
					IntVPar = c.Int(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrTercero);

			CreateTable(
				"dbo.TblTallas",
				c => new
				{
					StrIdTalla = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
					IntOrden = c.Int(nullable: false),
				})
				.PrimaryKey(t => t.StrIdTalla);

			CreateTable(
				"dbo.TblTareas",
				c => new
				{
					StrIdTarea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdTipoTarea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdFrecuencia = c.String(nullable: false, maxLength: 10, unicode: false),
					IntEmpresa = c.Int(nullable: false),
					StrDescripcion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEstado = c.Short(nullable: false),
					IntAplicacion = c.Int(nullable: false),
					StrUsuario = c.String(nullable: false, maxLength: 50),
					IntNotificaLog = c.Short(nullable: false),
					IntRegistrosPorUsuario = c.Short(nullable: false),
					IntRegistrosPorTercero = c.Short(nullable: false),
					DatFecha = c.DateTime(nullable: false),
					DatFechaUltEjec = c.DateTime(nullable: false),
					DatFechaProxEjec = c.DateTime(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdTarea);

			CreateTable(
				"dbo.TblTareasParametros",
				c => new
				{
					StrIdTarea = c.String(nullable: false, maxLength: 50, unicode: false),
					IntIdParametro = c.Int(nullable: false),
					StrValor = c.String(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrIdTarea, t.IntIdParametro })
				.ForeignKey("dbo.TblTareas", t => t.StrIdTarea, cascadeDelete: true)
				.Index(t => t.StrIdTarea);

			CreateTable(
				"dbo.TblTareasProgramacion",
				c => new
				{
					StrIdTarea = c.String(nullable: false, maxLength: 50, unicode: false),
					IntPeriodicidad = c.Int(nullable: false),
					DatHoraInicial = c.DateTime(),
					DatHoraFinal = c.DateTime(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrIdTarea, t.IntPeriodicidad })
				.ForeignKey("dbo.TblTareas", t => t.StrIdTarea, cascadeDelete: true)
				.Index(t => t.StrIdTarea);

			CreateTable(
				"dbo.TblTareasEmailTerceros",
				c => new
				{
					StrIdTarea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrIdTarea, t.StrIdTercero });

			CreateTable(
				"dbo.TblTareasEmailUsuarios",
				c => new
				{
					StrIdTarea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrIdTarea, t.StrIdUsuario });

			CreateTable(
				"dbo.TblTareasTipos",
				c => new
				{
					StrIdTipoTarea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntEstado = c.Short(nullable: false),
					IntFormUsuarios = c.Short(nullable: false),
					IntFormTerceros = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdTipoTarea);

			CreateTable(
				"dbo.TblTareasTiposParametros",
				c => new
				{
					IntIdParametro = c.Int(nullable: false, identity: true),
					StrIdTipoTarea = c.String(nullable: false, maxLength: 50, unicode: false),
					StrParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTipoDato = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdParametro);

			CreateTable(
				"dbo.TblTelefonos",
				c => new
				{
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTelefono = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrTercero, t.StrTelefono });

			CreateTable(
				"dbo.TblTercerosXEmpresa",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrTercero });

			CreateTable(
				"dbo.TblTerParametro2",
				c => new
				{
					StrIdParametro = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdParametro);

			CreateTable(
				"dbo.TblTiempoLabBase",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFechaHora = c.DateTime(nullable: false),
					IntTipo = c.Int(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.DatFechaHora });

			CreateTable(
				"dbo.TblTiempoLaboradoD",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false),
					IntSemana = c.Short(nullable: false),
					IntHorasOD = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntHorasON = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntHorasFD = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntHorasFN = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntHorasED = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntHorasEN = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntHorasEFD = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntHorasEFN = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.DatFecha, t.IntSemana });

			CreateTable(
				"dbo.TblTiempoLaboradoP",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntSemana = c.Short(nullable: false),
					IntHorasOD = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntHorasON = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntHorasFD = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntHorasFN = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntHorasED = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntHorasEN = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntHorasEFD = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntHorasEFN = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.IntSemana });

			CreateTable(
				"dbo.TblTiempoLaboradoR",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					DatFecha = c.DateTime(nullable: false),
					IntConsecutivo = c.Int(nullable: false),
					IntPrioridad = c.Short(nullable: false),
					IntHoras = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					StrTipo = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
					IntDescanso = c.Short(),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrEmpleado, t.DatFecha, t.IntConsecutivo, t.IntPrioridad });

			CreateTable(
				"dbo.TblTiempoXPeriodo",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					DatFechaInicial = c.DateTime(nullable: false),
					DatFechaFinal = c.DateTime(nullable: false),
					IntFestivos = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.DatFechaInicial });

			CreateTable(
				"dbo.TblTipoProcesoPuntosColombia",
				c => new
				{
					IntTipoTransaccion = c.Int(nullable: false),
					StrDescripcion = c.String(maxLength: 50),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntTipoTransaccion);

			CreateTable(
				"dbo.TblTiposAnalisis",
				c => new
				{
					IntIdTipoAnalisis = c.Int(nullable: false, identity: true),
					StrDescripcion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntPonderacion = c.Decimal(nullable: false, precision: 17, scale: 2, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdTipoAnalisis);

			CreateTable(
				"dbo.TblTiposCalificacionAnalisis",
				c => new
				{
					IntIdTipoCalificacion = c.Int(nullable: false, identity: true),
					IntTipoAnalisis = c.Int(nullable: false),
					IntValorIgual = c.Decimal(precision: 17, scale: 2, storeType: "numeric"),
					IntValorDesde = c.Decimal(precision: 17, scale: 2, storeType: "numeric"),
					IntValorHasta = c.Decimal(precision: 17, scale: 2, storeType: "numeric"),
					IntCalificacion = c.Decimal(precision: 17, scale: 2, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdTipoCalificacion)
				.ForeignKey("dbo.TblTiposAnalisis", t => t.IntTipoAnalisis)
				.Index(t => t.IntTipoAnalisis);

			CreateTable(
				"dbo.TblTiposCartera",
				c => new
				{
					StrIdTipoCartera = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdTipoCartera);

			CreateTable(
				"dbo.TblTiposDoc",
				c => new
				{
					StrIdTipoDoc = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.StrIdTipoDoc);

			CreateTable(
				"dbo.TblTiposInterfazAdm",
				c => new
				{
					IntIdTipo = c.Short(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdTipo);

			CreateTable(
				"dbo.TblTiposInterfazNom",
				c => new
				{
					IntIdTipo = c.Short(nullable: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IntIdTipo);

			CreateTable(
				"dbo.TblTiposRecibo",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntidTipoRecibo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrDescripcion = c.String(maxLength: 50, unicode: false),
					IntConsecutivo = c.Int(),
					StrAbreviatura = c.String(maxLength: 2, unicode: false),
					IntTipo = c.Short(),
					IntVisible = c.Short(),
					IntFormato = c.Short(),
					IntFormato1 = c.Short(),
					IntContConsecutivo = c.Short(),
					IntNit = c.Short(),
					IntDetalle = c.Short(),
					IntBase = c.Short(),
					IntCuenta = c.Short(),
					IntTerceroDefecto = c.Short(),
					IntOperacion = c.Short(),
					StrPrefijo = c.String(maxLength: 1, unicode: false),
					IntTipoReciboAux = c.String(maxLength: 50, unicode: false),
					IntResta = c.Short(),
					IntInicial = c.Int(),
					IntFinal = c.Int(),
					IntDiferencia = c.Int(),
					IntRegistros = c.String(maxLength: 50, unicode: false),
					IntContFecha = c.Short(),
					IntCambiar = c.Short(),
					IntCuadre = c.Short(),
					IntBeneficiario = c.Short(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntidTipoRecibo });

			CreateTable(
				"dbo.TblTransaccionesPuntosColombia",
				c => new
				{
					IdTransaccion = c.Guid(nullable: false),
					StrCodUnicoTransac = c.String(nullable: false, maxLength: 50),
					IntIdEmpresa = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					DatFechaHora = c.DateTime(nullable: false),
					StrCanal = c.String(nullable: false, maxLength: 50),
					StrPuntoVenta = c.String(nullable: false, maxLength: 50),
					StrCajero = c.String(nullable: false, maxLength: 50),
					IntTipoTransaccion = c.Int(nullable: false),
					IntValorTotal = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrApi = c.String(nullable: false, maxLength: 256),
					IntExitoso = c.Boolean(nullable: false),
					StrIp = c.String(nullable: false, maxLength: 20),
					StrEstacionID = c.String(nullable: false, maxLength: 50),
					StrRecordType = c.String(maxLength: 4),
					IntNumeroRegistro = c.Int(),
					StrlocationCode = c.String(maxLength: 10),
					StrEstacionoriginalTransac = c.String(maxLength: 50),
					IntDocumentoOriginalTransac = c.String(maxLength: 50),
					StrCajeroOriginalTransac = c.String(maxLength: 50),
					StrlocationCodeOriginalTransac = c.String(maxLength: 50),
					DatFechaHoraOriginalTransac = c.DateTime(),
					IntpointsEarned = c.Decimal(precision: 10, scale: 0, storeType: "numeric"),
					StrdocumentNo = c.String(maxLength: 20),
					StrapprobationNumber = c.String(maxLength: 50),
					StrDocumentType = c.String(maxLength: 4),
					IntTotalPrice = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntBonuspointsEarned = c.Decimal(precision: 12, scale: 0, storeType: "numeric"),
					IntPointRedeemed = c.Decimal(precision: 10, scale: 0, storeType: "numeric"),
					InttotalCashRedeemed = c.Decimal(precision: 10, scale: 0, storeType: "numeric"),
					ResultCode = c.String(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => t.IdTransaccion);

			CreateTable(
				"dbo.TblTransportadoras",
				c => new
				{
					StrCodigo = c.String(nullable: false, maxLength: 50, unicode: false),
					StrNombre = c.String(maxLength: 100, unicode: false),
					StrLogo = c.String(maxLength: 100, unicode: false),
				})
				.PrimaryKey(t => t.StrCodigo);

			CreateTable(
				"dbo.TblUGPP",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntAno = c.Short(nullable: false),
					IntMes = c.Short(nullable: false),
					StrTipoCotizante = c.String(maxLength: 2, unicode: false),
					IntSubTipoCotizante = c.Int(),
					StrcondicionespecialEmpresa = c.String(maxLength: 200, unicode: false),
					IntExtranjeroNoCotizaPension = c.String(maxLength: 2, unicode: false),
					IntColombianoExterior = c.String(maxLength: 2, unicode: false),
					IntActividadAltoriesgo = c.String(maxLength: 2, unicode: false),
					StrTipoId = c.String(nullable: false, maxLength: 2, unicode: false),
					IntContrato = c.Short(nullable: false),
					TipoDocumentoPagodeaportes = c.String(nullable: false, maxLength: 2, unicode: false),
					DocumentoPagoDeAportes = c.String(nullable: false, maxLength: 50, unicode: false),
					StrNombre = c.String(maxLength: 50, unicode: false),
					StrCargo = c.String(maxLength: 50, unicode: false),
					IntSalarioIntegral = c.String(nullable: false, maxLength: 1, unicode: false),
					StrNovedadIncapacidad = c.String(maxLength: 1, unicode: false),
					StrNovedadMaternidad = c.String(maxLength: 1, unicode: false),
					StrLicenciaRemunerada = c.String(maxLength: 1, unicode: false),
					StrNovedadSuspencion = c.String(maxLength: 1, unicode: false),
					StrNovedadVacaciones = c.String(maxLength: 1, unicode: false),
					IntDiasLaborados = c.Int(),
					IntDiasIncapacidad = c.Int(),
					IntDiasMaternidad = c.Int(),
					IntDiasLicenciaRemunerada = c.Int(),
					IntLicenciaNoRemunerada = c.Int(),
					IntDiasVacaciones = c.Int(),
					IntDiasHuelga = c.Int(),
					IntTotalDias = c.Int(),
					StrIngreso = c.String(maxLength: 1, unicode: false),
					DatFechaIngreso = c.DateTime(storeType: "date"),
					StrRetiro = c.String(maxLength: 1, unicode: false),
					DatFecRetiro = c.DateTime(storeType: "date"),
					DatInicioVacaciones = c.DateTime(storeType: "date"),
					DatTerminaVacaciones = c.DateTime(storeType: "date"),
					DatInicioLicenciaRemunerada = c.DateTime(storeType: "date"),
					DatInicioLicenciaNoRemunerada = c.DateTime(storeType: "date"),
					DatInicioHuela = c.DateTime(storeType: "date"),
					StrObserevaciones = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrEmpleado, t.IntAno, t.IntMes });

			CreateTable(
				"dbo.TblUsuarioTerceros",
				c => new
				{
					Usuario = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.Usuario, t.StrTercero });

			CreateTable(
				"dbo.TblVacacionesDet",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					IntSecuencia = c.Int(nullable: false),
					DatFechaInicialD = c.DateTime(),
					DatFechaFinalD = c.DateTime(),
					DatFechaRegreso = c.DateTime(),
					IntDiasDisfrutados = c.Short(nullable: false),
					IntDiasCompensados = c.Short(nullable: false),
					IntValor = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntValorAct = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntValorAnt = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntValorDis = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntValorCom = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntValorPV = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntValorP1 = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntValorP2 = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntValorP3 = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntValorPC1 = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntValorPC2 = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntValorPC3 = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntBase = c.Decimal(nullable: false, precision: 18, scale: 0),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.IntContrato, t.IntPeriodo, t.IntSecuencia });

			CreateTable(
				"dbo.TblValores",
				c => new
				{
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntBodega = c.Short(nullable: false),
					IntCantidad = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntFisico = c.Int(),
					IntNuevoFisico = c.Int(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrProducto, t.IntBodega });

			CreateTable(
				"dbo.TblValorNetoR",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					IntBodega = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLote = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValorNeto = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.IntBodega, t.StrProducto, t.StrLote });

			CreateTable(
				"dbo.TblVendedoresTipo",
				c => new
				{
					StrVendedor = c.String(nullable: false, maxLength: 50, unicode: false),
					StrTipo = c.String(nullable: false, maxLength: 50, unicode: false),
					IntTipoCom = c.Int(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrVendedor, t.StrTipo });

			CreateTable(
				"dbo.TblVentasPos",
				c => new
				{
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					intCaja = c.Short(nullable: false),
					DatFecha = c.DateTime(nullable: false),
					IntTurno = c.Short(nullable: false),
					StrObservaciones = c.String(maxLength: 255, unicode: false),
					IntBase = c.Int(),
					IntIngresos = c.Int(),
					IntVentas = c.Int(),
					IntRetiros = c.Int(),
					IntSaldo = c.Int(),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrUsuario, t.intCaja, t.DatFecha, t.IntTurno });

			CreateTable(
				"dbo.TblVentasPosDetalle",
				c => new
				{
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					intCaja = c.Short(nullable: false),
					DatFecha = c.DateTime(nullable: false),
					IntTurno = c.Short(nullable: false),
					IntDocumento = c.Int(nullable: false),
					IntTipo = c.Short(),
					IntValor = c.Int(),
					StrAutorizo = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrUsuario, t.intCaja, t.DatFecha, t.IntTurno, t.IntDocumento });

			CreateTable(
				"dbo.TblVotaciones",
				c => new
				{
					DatFecha = c.DateTime(nullable: false),
					IntIdVotacion = c.Int(nullable: false),
					StrVotacion = c.String(maxLength: 150, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.DatFecha, t.IntIdVotacion });

			CreateTable(
				"dbo.TblVotacionesDetalle",
				c => new
				{
					DatFecha = c.DateTime(nullable: false),
					IntIdVotacion = c.Int(nullable: false),
					StrInmueble = c.String(nullable: false, maxLength: 50, unicode: false),
					StrRespuesta = c.String(maxLength: 50, unicode: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.DatFecha, t.IntIdVotacion, t.StrInmueble });

			CreateTable(
				"dbo.TblWap",
				c => new
				{
					StrDocumento = c.String(nullable: false, maxLength: 12, unicode: false),
					IntId = c.Int(nullable: false),
					StrTercero = c.String(maxLength: 50, unicode: false),
					StrCCosto = c.String(maxLength: 50, unicode: false),
					StrVinculado = c.String(maxLength: 50, unicode: false),
					DatFecha = c.DateTime(),
					StrVendedor = c.String(maxLength: 50, unicode: false),
					IntDescuentoPie = c.Int(nullable: false),
					StrObservaciones = c.String(maxLength: 255, unicode: false),
					StrProducto = c.String(maxLength: 50, unicode: false),
					IntCantidad = c.Int(nullable: false),
					IntPrecio = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntDescuento = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntCambio = c.Short(nullable: false),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrDocumento, t.IntId });

			CreateTable(
				"dbo.TmpAcumulados",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Short(nullable: false),
					IntAno = c.Int(nullable: false),
					IntMes = c.Short(nullable: false),
					intValor1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					intValor2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					intValor3 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					intValor4 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					intValor5 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					intValor6 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					intValor7 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					intValor8 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					intValor9 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					intValor10 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.IntContrato, t.IntAno, t.IntMes });

			CreateTable(
				"dbo.TmpCarteraEnvio",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntEmpresa = c.Short(),
					IntTransaccion = c.String(maxLength: 50, unicode: false),
					IntDocumento = c.Int(),
					IntCuota = c.Short(),
					IntDocRef = c.String(maxLength: 50, unicode: false),
					DatFecha = c.DateTime(),
					DatVencimiento = c.DateTime(),
					StrTDeudor = c.String(maxLength: 1, unicode: false),
					StrTercero = c.String(maxLength: 15, unicode: false),
					StrNombre = c.String(maxLength: 150, unicode: false),
					StrDireccion = c.String(maxLength: 80, unicode: false),
					StrTelefono = c.String(maxLength: 50, unicode: false),
					StrVendedor = c.String(maxLength: 50, unicode: false),
					IntValorDocumento = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorTotalDocumento = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorSaldo = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorMora = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorPago = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntEdadDoc = c.Int(),
					StrNovedad = c.String(maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TmPConActivos",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					StrIdActivo = c.String(nullable: false, maxLength: 50, unicode: false),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.StrIdActivo });

			CreateTable(
				"dbo.TmpConsaldo",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntSaldo = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.StrTercero });

			CreateTable(
				"dbo.TmpExtracto",
				c => new
				{
					IntId = c.Int(nullable: false, identity: true),
					IntTipoRecibo = c.String(maxLength: 50, unicode: false),
					IntRecibo = c.Int(),
					StrBanco = c.String(maxLength: 50, unicode: false),
					StrDocumentoM = c.String(maxLength: 50, unicode: false),
					StrDocumentoE = c.String(maxLength: 50, unicode: false),
					IntExtracto = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntValor = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					IntDiferencia = c.Decimal(nullable: false, precision: 17, scale: 5, storeType: "numeric"),
					StrDetalle = c.String(maxLength: 50, unicode: false),
					DatFecha = c.DateTime(),
				})
				.PrimaryKey(t => t.IntId);

			CreateTable(
				"dbo.TmpInforme",
				c => new
				{
					IdInforme = c.Int(nullable: false),
					Fecha = c.DateTime(nullable: false, storeType: "smalldatetime"),
					Linea = c.String(nullable: false, maxLength: 50, unicode: false),
					usuario = c.String(nullable: false, maxLength: 50, unicode: false),
					Sucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					CCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					SubCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					Ci = c.String(nullable: false, maxLength: 50, unicode: false),
					Descripcion = c.String(maxLength: 200, unicode: false),
					Valor1 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					Valor2 = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					Nivel = c.Short(),
					Visible = c.Short(),
					Formato = c.String(maxLength: 50, unicode: false),
					StrNotas = c.String(maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => new { t.IdInforme, t.Fecha, t.Linea, t.usuario, t.Sucursal, t.CCosto, t.SubCCosto, t.Ci });

			CreateTable(
				"dbo.TmpInforme1",
				c => new
				{
					IdInforme = c.Int(nullable: false),
					Fecha = c.DateTime(nullable: false, storeType: "smalldatetime"),
					Linea = c.String(nullable: false, maxLength: 50, unicode: false),
					usuario = c.String(nullable: false, maxLength: 50, unicode: false),
					Sucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					CCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					SubCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					Tipo = c.Int(nullable: false),
					Descripcion = c.String(maxLength: 200, unicode: false),
					Valor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					Nivel = c.Short(),
					Visible = c.Short(),
					Formato = c.String(maxLength: 50, unicode: false),
					Ci = c.String(maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => new { t.IdInforme, t.Fecha, t.Linea, t.usuario, t.Sucursal, t.CCosto, t.SubCCosto, t.Tipo });

			CreateTable(
				"dbo.TmpInforme2",
				c => new
				{
					IdInforme = c.Int(nullable: false),
					Fecha = c.DateTime(nullable: false, storeType: "smalldatetime"),
					Linea = c.String(nullable: false, maxLength: 50, unicode: false),
					usuario = c.String(nullable: false, maxLength: 50, unicode: false),
					Sucursal = c.String(nullable: false, maxLength: 50, unicode: false),
					CCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					SubCCosto = c.String(nullable: false, maxLength: 50, unicode: false),
					Tipo = c.Int(nullable: false),
					Descripcion = c.String(maxLength: 200, unicode: false),
					Valor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					Nivel = c.Short(),
					Visible = c.Short(),
					Formato = c.String(maxLength: 50, unicode: false),
					Ci = c.String(maxLength: 50, unicode: false),
				})
				.PrimaryKey(t => new { t.IdInforme, t.Fecha, t.Linea, t.usuario, t.Sucursal, t.CCosto, t.SubCCosto, t.Tipo });

			CreateTable(
				"dbo.TMPLiquidacionEmpleados",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Short(nullable: false),
					IntTipoContrato = c.Short(nullable: false),
					datFecIngreso = c.DateTime(nullable: false, storeType: "date"),
					DatVenceContrato = c.DateTime(storeType: "date"),
					DatInicioAno = c.DateTime(storeType: "date"),
					IntSalarioActual = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					DatFecRetiro = c.DateTime(),
					DatLiqUltimaNomina = c.DateTime(),
					StrMotivoRetiro = c.String(maxLength: 2000, unicode: false),
					IntLiqAuxTransporte = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntdiasLaborados = c.Int(),
					IntdiasSemestre = c.Int(),
					IntdiasIndemnizacion = c.Int(),
					IntdiasAno = c.Int(),
					IntdiasUltimoAno = c.Int(),
					IntdiasVacaciones = c.Int(),
					IntBaseCesantias = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntAnticipoCesantias = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntMesesCesantias = c.Int(),
					IntLiqCesantias = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntAnticipoIntCesantias = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntLiqIntCesantias = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntBaseVacaciones = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntMesesVacaciones = c.Int(),
					IntLiqVacaciones = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntBasePrima = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntMesesPrima = c.Int(),
					IntLiqPrima = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntLiqIndemnizacion = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntBaseLiquidacion = c.Int(),
					StrLiqCesantias = c.String(maxLength: 50, unicode: false),
					StrLiqIntCesantias = c.String(maxLength: 50, unicode: false),
					StrLiqVacaciones = c.String(maxLength: 50, unicode: false),
					StrLiqPrima = c.String(maxLength: 50, unicode: false),
					StrLiqIndemnizacion = c.String(maxLength: 50, unicode: false),
					IntBaseCesantiasAnt = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntAnticipoCesantiasAnt = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntLiqCesantiasAnt = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntAnticipoIntCesantiasAnt = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntLiqIntCesantiasAnt = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					StrLiqCesantiasAnt = c.String(maxLength: 50, unicode: false),
					StrLiqIntCesantiasAnt = c.String(maxLength: 50, unicode: false),
					IntLiqPago = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.IntContrato });

			CreateTable(
				"dbo.TmpMovCaja",
				c => new
				{
					IdDetReg = c.Int(nullable: false),
					IntIdRegCaja = c.Int(),
					IntDocumento = c.String(maxLength: 50, unicode: false),
					IntTipo = c.Int(),
					IntValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					Intsaldo = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					StrObs = c.String(unicode: false),
					IntTurno = c.Int(nullable: false),
				})
				.PrimaryKey(t => t.IdDetReg);

			CreateTable(
				"dbo.TmpProductos",
				c => new
				{
					StrUsuario = c.String(nullable: false, maxLength: 50, unicode: false),
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntSaldoI = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntEntradas = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntSalidas = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntCantidadFinal = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorFinal = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorTotalFinal = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
				})
				.PrimaryKey(t => new { t.StrUsuario, t.StrProducto });

			CreateTable(
				"dbo.TmpRotacionInventario",
				c => new
				{
					StrProducto = c.String(nullable: false, maxLength: 50, unicode: false),
					StrUsuarioGra = c.String(nullable: false, maxLength: 50, unicode: false),
					Seleccionar = c.Boolean(),
					IntVentasDia = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntVentasMes = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntVMesAnterior = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntSaldo = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntPromedio = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntReorden = c.Decimal(precision: 17, scale: 0, storeType: "numeric"),
					IntVrUltCompra = c.Decimal(precision: 17, scale: 2, storeType: "numeric"),
					IntId = c.Int(nullable: false, identity: true),
				})
				.PrimaryKey(t => new { t.StrProducto, t.StrUsuarioGra });

			CreateTable(
				"dbo.TmpSp_Cartera",
				c => new
				{
					IntEmpresa = c.Short(nullable: false),
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					IntTransaccion = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocumento = c.Int(nullable: false),
					StrTercero = c.String(nullable: false, maxLength: 50, unicode: false),
					IntDocRef = c.String(nullable: false, maxLength: 50, unicode: false),
					StrClase = c.String(nullable: false, maxLength: 50, unicode: false),
					StrLocal = c.String(nullable: false, maxLength: 50, unicode: false),
					StrIdVendedor = c.String(nullable: false, maxLength: 50, unicode: false),
					IntCuota = c.String(maxLength: 50, unicode: false),
					DatVencimiento = c.DateTime(),
					DatFecha = c.DateTime(),
					IntEdadDoc = c.Int(),
					IntEdadDocDoc = c.Int(),
					StrGrupo = c.String(maxLength: 50, unicode: false),
					IntSaldoI = c.Decimal(precision: 38, scale: 5, storeType: "numeric"),
					IntSaldoF = c.Decimal(precision: 38, scale: 5, storeType: "numeric"),
					StrTipoCartera = c.String(maxLength: 50, unicode: false),
					IntVrDocumento = c.Decimal(precision: 38, scale: 5, storeType: "numeric"),
					IntIngresos = c.Decimal(precision: 38, scale: 5, storeType: "numeric"),
					IntPagos = c.Decimal(precision: 38, scale: 5, storeType: "numeric"),
					StrDescripcionLocal = c.String(maxLength: 150, unicode: false),
					IntIntereses = c.Decimal(precision: 38, scale: 5, storeType: "numeric"),
				})
				.PrimaryKey(t => new { t.IntEmpresa, t.IntAno, t.IntPeriodo, t.IntTransaccion, t.IntDocumento, t.StrTercero, t.IntDocRef, t.StrClase, t.StrLocal, t.StrIdVendedor });

			CreateTable(
				"dbo.TmpTemporal",
				c => new
				{
					IntAno = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					StrConcepto = c.String(nullable: false, maxLength: 50, unicode: false),
					IntNomina = c.Short(nullable: false),
					intValor = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntValorbase = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntHoras = c.Decimal(precision: 17, scale: 5, storeType: "numeric"),
					IntHorasDia = c.Short(),
					IntMarcado = c.Short(),
				})
				.PrimaryKey(t => new { t.IntAno, t.IntPeriodo, t.StrEmpleado, t.StrConcepto, t.IntNomina });

			CreateTable(
				"dbo.TmpVacacionesMasiva",
				c => new
				{
					StrEmpleado = c.String(nullable: false, maxLength: 50, unicode: false),
					IntContrato = c.Short(nullable: false),
					IntPeriodo = c.Short(nullable: false),
					StrNombre = c.String(maxLength: 50, unicode: false),
					IntBasico = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntPromedio = c.Decimal(nullable: false, precision: 18, scale: 0),
					DatFechaInicial = c.DateTime(),
					DatFechaFinal = c.DateTime(),
					IntDiasCausados = c.Short(nullable: false),
					IntDiasLiquidados = c.Short(nullable: false),
					IntDiasPendientes = c.Short(nullable: false),
					IntDiasDisfrutados = c.Short(nullable: false),
					IntDiasLaborados = c.Short(),
					IntDiasCompensados = c.Short(nullable: false),
					DatFechaInicialD = c.DateTime(),
					DatFechaFinalD = c.DateTime(),
					DatFechaRegreso = c.DateTime(),
					IntValor = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntValorAct = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntValorAnt = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntValorDis = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntValorCom = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntValorPV = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntValorP1 = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntValorP2 = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntValorP3 = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntValorPC1 = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntValorPC2 = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntValorPC3 = c.Decimal(nullable: false, precision: 18, scale: 0),
					IntBase = c.Decimal(nullable: false, precision: 18, scale: 0),
					IdSeguridad = c.Guid(nullable: false),
				})
				.PrimaryKey(t => new { t.StrEmpleado, t.IntContrato, t.IntPeriodo });
		}

		public override void Down()
		{
			DropForeignKey("dbo.TblTiposCalificacionAnalisis", "IntTipoAnalisis", "dbo.TblTiposAnalisis");
			DropForeignKey("dbo.TblTareasProgramacion", "StrIdTarea", "dbo.TblTareas");
			DropForeignKey("dbo.TblTareasParametros", "StrIdTarea", "dbo.TblTareas");
			DropForeignKey("dbo.TblMMParametros", "StrConcepto", "dbo.TblMMConceptos");
			DropForeignKey("dbo.TblMMConceptosFormato", "StrConcepto", "dbo.TblMMConceptos");
			DropForeignKey("dbo.TblMMParametros", "StrFormato", "dbo.TblMMFormatos");
			DropForeignKey("dbo.TblMMConceptosFormato", "StrFormato", "dbo.TblMMFormatos");
			DropForeignKey("dbo.TblEstacionesPos", "StrEstablecimiento", "dbo.TblEstablecimientos");
			DropForeignKey("dbo.TblEncPreguntas", new[] { "IntTipoEncuesta", "IntTipoPregunta" }, "dbo.TblEncTipoPreguntas");
			DropForeignKey("dbo.TblEcommerceDoc", "GuidComprador", "dbo.TblEcommerceComprador");
			DropForeignKey("dbo.TblDetalleInformes", "IntInforme", "dbo.TblInformes");
			DropForeignKey("dbo.TblDivipola", "StrDepartamento", "dbo.TblDepartamento");
			DropForeignKey("dbo.TblDetalleMovCaja", "IntIdRegCaja", "dbo.TblMovimientosCaja");
			DropForeignKey("dbo.TblDetalleMovCaja1", "IdDetReg", "dbo.TblDetalleMovCaja");
			DropForeignKey("dbo.TblMovimientosCaja", "StrIdCaja", "dbo.TblCajas");
			DropForeignKey("dbo.TblAgendaEstados", "StrIdArea", "dbo.TblAreas");
			DropForeignKey("dbo.TblTerceros", "StrActividadEco", "dbo.TblActividadEco");
			DropForeignKey("dbo.TblActividadEco", "IntTarifaCree", "dbo.TblTarifasCree");
			DropForeignKey("dbo.TblActividadEcoTercero", "StrActividad", "dbo.TblActividadEco");
			DropForeignKey("dbo.TblVinculados", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblTerceros", "IntTipoTercero", "dbo.TblTiposTercero");
			DropForeignKey("dbo.TblTerceros", "StrParametro5", "dbo.TblTerParametro5");
			DropForeignKey("dbo.TblTerceros", "StrParametro4", "dbo.TblTerParametro4");
			DropForeignKey("dbo.TblTerceros", "StrParametro3", "dbo.TblTerParametro3");
			DropForeignKey("dbo.TblTerceros", "StrParametro1", "dbo.TblTerParametro1");
			DropForeignKey("dbo.TblTerceros", "StrSector", "dbo.TblSectores");
			DropForeignKey("dbo.TblResponsabilidadesTerceros", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblResponsabilidadesTerceros", "StrResponsabilidad", "dbo.TblResponsabilidadesDIAN");
			DropForeignKey("dbo.TblReferenciasTercero", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblProductosTercero", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblParDiferidos", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblOportunidadesEntradas", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblNovedadesDocumentos", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblLocalesPropietarios", "StrPropietario", "dbo.TblTerceros");
			DropForeignKey("dbo.TblFacturaSerie", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblEventos", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblEncCabeza", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblDocumentos", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblDocParametro1", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblDocPagos", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblDetallePagos", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblDetalleDocumentosGastos", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblCorreosEnvio", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblCorreosEnviados", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblContactos", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblConDetalleDocumentos", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblConActivos", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblCitas", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblTerceros", "StrBarrio", "dbo.TblBarrios");
			DropForeignKey("dbo.TblAsambleasDetalle", "StrAsistente", "dbo.TblTerceros");
			DropForeignKey("dbo.TblLocalesPropietarios", "StrLocal", "dbo.TblLocales");
			DropForeignKey("dbo.TblLocalesApertura", "Local", "dbo.TblLocales");
			DropForeignKey("dbo.TblFacturaSerie", "StrLocal", "dbo.TblLocales");
			DropForeignKey("dbo.TblDocumentos", "StrLocal", "dbo.TblLocales");
			DropForeignKey("dbo.TblDocumentos", "StrFormaDePagoDian", "dbo.TblFormasdePagoDIAN");
			DropForeignKey("dbo.TblFacturaE", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" }, "dbo.TblDocumentos");
			DropForeignKey("dbo.TblExtensionesDian", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" }, "dbo.TblDocumentos");
			DropForeignKey("dbo.TblDocumentosPago", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" }, "dbo.TblDocumentos");
			DropForeignKey("dbo.TblDocumentosCuotas", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" }, "dbo.TblDocumentos");
			DropForeignKey("dbo.TblDocumentosAdquiriente", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" }, "dbo.TblDocumentos");
			DropForeignKey("dbo.TblDetallePagos", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" }, "dbo.TblDocumentos");
			DropForeignKey("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" }, "dbo.TblDocumentos");
			DropForeignKey("dbo.TblDetalleDocumentos", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" }, "dbo.TblDocumentos");
			DropForeignKey("dbo.TblDescuentoFin", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" }, "dbo.TblDocumentos");
			DropForeignKey("dbo.TblDocumentos", "StrConceptoDocAdicional", "dbo.TblConceptosDocAdicionalDIAN");
			DropForeignKey("dbo.TblCartera", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" }, "dbo.TblDocumentos");
			DropForeignKey("dbo.TblMaximoMinimo", "IntBodega", "dbo.TblBodegas");
			DropForeignKey("dbo.TblFisico", "IntBodega", "dbo.TblBodegas");
			DropForeignKey("dbo.TblDocumentos", "IntBodegaDes", "dbo.TblBodegas");
			DropForeignKey("dbo.TblDetalleDocumentos", "IntBodega", "dbo.TblBodegas");
			DropForeignKey("dbo.TblCiudades", "StrZona", "dbo.TblZonas");
			DropForeignKey("dbo.TblTerceros", "StrCiudad", "dbo.TblCiudades");
			DropForeignKey("dbo.TblFletes", "StrCiudad", "dbo.TblCiudades");
			DropForeignKey("dbo.TblFletes", "StrTransportador", "dbo.TblTransportadores");
			DropForeignKey("dbo.TblDocumentos", "StrTransportador", "dbo.TblTransportadores");
			DropForeignKey("dbo.TblEmpleados", "StrCiudadDoc", "dbo.TblCiudades");
			DropForeignKey("dbo.TblContactos", "StrCiudad", "dbo.TblCiudades");
			DropForeignKey("dbo.TblContactos", "StrParentesco", "dbo.TblParentesco");
			DropForeignKey("dbo.TblContactosReferencia", new[] { "StrTercero", "StrContacto" }, "dbo.TblContactos");
			DropForeignKey("dbo.TblContactosCargo", new[] { "StrTercero", "StrContacto" }, "dbo.TblContactos");
			DropForeignKey("dbo.TblEmpleados", "StrCargo", "dbo.TblCargos");
			DropForeignKey("dbo.TblContactosCargo", "StrCargo", "dbo.TblCargos");
			DropForeignKey("dbo.TblCargoProfesion", "StrCargo", "dbo.TblCargos");
			DropForeignKey("dbo.TblEmpleadoProfesion", "IntProfesion", "dbo.TblProfesiones");
			DropForeignKey("dbo.TblVacaciones", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblTurnoLaborado", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblTiempoLaborado", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblEmpleados", "StrTarifaArp", "dbo.TblTarifasArp");
			DropForeignKey("dbo.TblSalarios", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblEmpleados", "IntRegimen", "dbo.TblRegimenLab");
			DropForeignKey("dbo.TblTurnoLaboradoPeriodo", "StrPuesto", "dbo.TblPuesto");
			DropForeignKey("dbo.TblEmpleados", "StrPuesto", "dbo.TblPuesto");
			DropForeignKey("dbo.TblPrimaSem", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblPrestamos", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblPagosEmpleado", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblNovedadesP", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblNovedadesG", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblNetos", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblLiquidacion", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblGestionDocumentos", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblEmpleados", "StrFondoPensiones", "dbo.TblFondos");
			DropForeignKey("dbo.TblEmpleados", "StrEntidadF", "dbo.TblEntidades");
			DropForeignKey("dbo.TblEmpleadosContratos", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblEmpleadosContratos", "StrTipoCotizante", "dbo.TblTiposCotizantes");
			DropForeignKey("dbo.TblEmpleadosContratos", "IntTipoContrato", "dbo.TblTipoContrato");
			DropForeignKey("dbo.TblEmpleadoProfesion", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblEmpleadoEvaluacion", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblEmpleadoEvaluacion", "IntEvaluacion", "dbo.TblEvaluacion");
			DropForeignKey("dbo.TblDeducciones", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblConceptoEmpleado", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblCesantiasAno", "StrEmpleado", "dbo.TblEmpleados");
			DropForeignKey("dbo.TblVariablesDetalle", new[] { "IntEmpresa", "StrCcosto" }, "dbo.TblCCosto");
			DropForeignKey("dbo.TblPresupuesto", new[] { "IntEmpresa", "StrCCosto" }, "dbo.TblCCosto");
			DropForeignKey("dbo.TblEmpleados", new[] { "IntEmpresaE", "StrCCosto" }, "dbo.TblCCosto");
			DropForeignKey("dbo.TblDocumentos", new[] { "IntEmpresa", "StrCCosto" }, "dbo.TblCCosto");
			DropForeignKey("dbo.TblDetallePagos", new[] { "IntEmpresa", "StrCCosto" }, "dbo.TblCCosto");
			DropForeignKey("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "StrCcosto" }, "dbo.TblCCosto");
			DropForeignKey("dbo.TblDetalleDocumentos", new[] { "IntEmpresa", "StrCCosto" }, "dbo.TblCCosto");
			DropForeignKey("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrCCosto" }, "dbo.TblCCosto");
			DropForeignKey("dbo.TblMaximoMinimo", "StrUbicacion", "dbo.TblUbicaciones");
			DropForeignKey("dbo.TblProductos", "StrTipo", "dbo.TblTipos");
			DropForeignKey("dbo.TblSaldoPedidos", "StrProducto", "dbo.TblProductos");
			DropForeignKey("dbo.TblProductos", "IntRetencion", "dbo.TblRetencionFte");
			DropForeignKey("dbo.TblRangosPrecio", "StrProducto", "dbo.TblProductos");
			DropForeignKey("dbo.TblProductosXCategoria", "StrProducto", "dbo.TblProductos");
			DropForeignKey("dbo.TblProductosXCategoria", "StrCategoria", "dbo.TblCategoriasProd");
			DropForeignKey("dbo.TblProductosEquivalentes", "StrProducto", "dbo.TblProductos");
			DropForeignKey("dbo.TblProductos", "StrPParametro6", "dbo.TblProdParametro6");
			DropForeignKey("dbo.TblProductos", "StrPParametro5", "dbo.TblProdParametro5");
			DropForeignKey("dbo.TblProductos", "StrPParametro4", "dbo.TblProdParametro4");
			DropForeignKey("dbo.TblProductos", "StrPParametro3", "dbo.TblProdParametro3");
			DropForeignKey("dbo.TblProductos", "StrPParametro2", "dbo.TblProdParametro2");
			DropForeignKey("dbo.TblProductos", "StrPParametro1", "dbo.TblProdParametro1");
			DropForeignKey("dbo.TblPresentacion", "StrProducto", "dbo.TblProductos");
			DropForeignKey("dbo.TblNovedadesDocumentos", "StrProducto", "dbo.TblProductos");
			DropForeignKey("dbo.TblProductos", "StrMoneda", "dbo.TblMonedas");
			DropForeignKey("dbo.TblDocumentos", "StrMoneda", "dbo.TblMonedas");
			DropForeignKey("dbo.TblCambioMonedas", "StrMoneda", "dbo.TblMonedas");
			DropForeignKey("dbo.TblMaximoMinimo", "StrProducto", "dbo.TblProductos");
			DropForeignKey("dbo.TblProductos", "StrLinea", "dbo.TblLineas");
			DropForeignKey("dbo.TblListaChequeo", "StrLinea", "dbo.TblLineas");
			DropForeignKey("dbo.TblCaracteristicas", new[] { "StrLinea", "IntItem" }, "dbo.TblListaChequeo");
			DropForeignKey("dbo.TblProductos", "IntIva", "dbo.TblIvas");
			DropForeignKey("dbo.TblProductos", "IntImpuesto1", "dbo.TblImpuesto1");
			DropForeignKey("dbo.TblProductos", "StrGrupo", "dbo.TblGrupos");
			DropForeignKey("dbo.TblFisico", "StrProducto", "dbo.TblProductos");
			DropForeignKey("dbo.TblFacturaSerie", "StrProducto", "dbo.TblProductos");
			DropForeignKey("dbo.TblEnsamble", "StrProductoSecundario", "dbo.TblProductos");
			DropForeignKey("dbo.TblEnsamble", "StrProductoPPal", "dbo.TblProductos");
			DropForeignKey("dbo.TblDetalleDocumentos", "StrProducto", "dbo.TblProductos");
			DropForeignKey("dbo.TblProductos", "StrClase", "dbo.TblClases");
			DropForeignKey("dbo.TblDocumentos", "StrClase", "dbo.TblClases");
			DropForeignKey("dbo.TblSaldosBancos", "StrBanco", "dbo.TblBancos");
			DropForeignKey("dbo.TblRecaudos", "StrBanco", "dbo.TblBancos");
			DropForeignKey("dbo.TblNetos", "StrBancoOr", "dbo.TblBancos");
			DropForeignKey("dbo.TblSaldosNom", new[] { "IntEmpresa", "IntAno", "IntPeriodo" }, "dbo.TblCalendarioNom");
			DropForeignKey("dbo.TblPagosEmpleado", new[] { "IntEmpresa", "IntAno", "IntPeriodo" }, "dbo.TblCalendarioNom");
			DropForeignKey("dbo.TblNovedadesP", new[] { "IntEmpresa", "IntAno", "IntPeriodo" }, "dbo.TblCalendarioNom");
			DropForeignKey("dbo.TblNovedadesG", new[] { "IntEmpresa", "IntAno", "IntPeriodo" }, "dbo.TblCalendarioNom");
			DropForeignKey("dbo.TblNetos", new[] { "IntEmpresa", "IntAno", "IntPeriodo" }, "dbo.TblCalendarioNom");
			DropForeignKey("dbo.TblLiquidacion", new[] { "IntEmpresa", "IntAno", "IntPeriodo" }, "dbo.TblCalendarioNom");
			DropForeignKey("dbo.TblProductos", "StrUnidad", "dbo.TblUnidades");
			DropForeignKey("dbo.TblConceptosNom", "StrUnidad", "dbo.TblUnidades");
			DropForeignKey("dbo.TblConceptosNom", "IntTipoConcepto", "dbo.TblTipoConceptosNom");
			DropForeignKey("dbo.TblSaldosNom", "StrConcepto", "dbo.TblConceptosNom");
			DropForeignKey("dbo.TblSaldosNom", new[] { "StrEmpleado", "StrConcepto", "IntDocumento" }, "dbo.TblPrestamos");
			DropForeignKey("dbo.TblNovedadesTurnoP", "StrConcepto", "dbo.TblConceptosNom");
			DropForeignKey("dbo.TblNovedadesTurnoG", "StrConcepto", "dbo.TblConceptosNom");
			DropForeignKey("dbo.TblNovedadesTurnoP", "IntTurno", "dbo.TblTurnos");
			DropForeignKey("dbo.TblNovedadesTurnoG", "IntTurno", "dbo.TblTurnos");
			DropForeignKey("dbo.TblEmpleados", "IntTurno", "dbo.TblTurnos");
			DropForeignKey("dbo.TblNovedadesP", "StrConcepto", "dbo.TblConceptosNom");
			DropForeignKey("dbo.TblNovedadesG", "StrConcepto", "dbo.TblConceptosNom");
			DropForeignKey("dbo.TblNoLiquidables", "StrConcepto", "dbo.TblConceptosNom");
			DropForeignKey("dbo.TblLiquidacion", "StrConcepto", "dbo.TblConceptosNom");
			DropForeignKey("dbo.TblLiqConceptos", "StrConceptoPPal", "dbo.TblConceptosNom");
			DropForeignKey("dbo.TblConceptosNom", "StrGrupoUGPP", "dbo.TblGruposUGPP");
			DropForeignKey("dbo.TblConceptoEmpleado", "StrConcepto", "dbo.TblConceptosNom");
			DropForeignKey("dbo.TblDeducciones", new[] { "IntEmpresa", "IntAno", "IntPeriodo" }, "dbo.TblCalendarioNom");
			DropForeignKey("dbo.TblForPagos", "StrBanco", "dbo.TblBancos");
			DropForeignKey("dbo.TblFormasdePago", "StrIdBancoFPago", "dbo.TblBancos");
			DropForeignKey("dbo.TblForPagos", "IntForPago", "dbo.TblFormasdePago");
			DropForeignKey("dbo.TblVinculados", "StrVendedor", "dbo.TblVendedores");
			DropForeignKey("dbo.TblParametrosComisiones", "StrVendedor", "dbo.TblVendedores");
			DropForeignKey("dbo.TblOportunidadesEntradas", "StrVendedor", "dbo.TblVendedores");
			DropForeignKey("dbo.TblOportunidadesEntradas", "StrPresupuesto", "dbo.TblOportunidadesPresupuesto");
			DropForeignKey("dbo.TblOportunidadesEntradas", "StrEdad", "dbo.TblOportunidadesEdades");
			DropForeignKey("dbo.TblOportunidades", "Resultado", "dbo.TblResultados");
			DropForeignKey("dbo.TblOportunidadesEntradas", "StrOportunidad", "dbo.TblOportunidades");
			DropForeignKey("dbo.TblDocumentos", "StrOportunidad", "dbo.TblOportunidades");
			DropForeignKey("dbo.TblOportunidades", "StrCrmParametro2", "dbo.TblCrmParametro2");
			DropForeignKey("dbo.TblOportunidades", "StrCrmParametro1", "dbo.TblCrmParametro1");
			DropForeignKey("dbo.TblOportunidades", "Causa", "dbo.TblCausas");
			DropForeignKey("dbo.TblEventos", "StrCausa", "dbo.TblCausas");
			DropForeignKey("dbo.TblEventos", "StrVersion", "dbo.TblVersiones");
			DropForeignKey("dbo.TblAplicativosActualizacion", "StrVersion", "dbo.TblVersiones");
			DropForeignKey("dbo.TblEstacionesLic", "IntIdAplicativo", "dbo.TblAplicativos");
			DropForeignKey("dbo.TblAplicativosActualizacion", "IntIdAplicativo", "dbo.TblAplicativos");
			DropForeignKey("dbo.TblReferenciasTercero", "StrReferencia", "dbo.TblReferencias");
			DropForeignKey("dbo.TblReferencias", "StrMarca", "dbo.TblReferenciaMarca");
			DropForeignKey("dbo.TblOportunidadesEntradas", "StrReferenciaMarca", "dbo.TblReferenciaMarca");
			DropForeignKey("dbo.TblReferencias", "StrLinea", "dbo.TblReferenciaLinea");
			DropForeignKey("dbo.TblOportunidadesEntradas", "StrReferenciaLinea", "dbo.TblReferenciaLinea");
			DropForeignKey("dbo.TblEventos", "StrReferencia", "dbo.TblReferencias");
			DropForeignKey("dbo.TblEncCabeza", "StrReferencia", "dbo.TblReferencias");
			DropForeignKey("dbo.TblUsuariosXPerfil", "Usuario", "dbo.TblUsuarios");
			DropForeignKey("dbo.TblUsuariosMesas", "StrUsuario", "dbo.TblUsuarios");
			DropForeignKey("dbo.TblUsuariosCaja", "strIdUsuario", "dbo.TblUsuarios");
			DropForeignKey("dbo.TblOpcXUsuario", "Usuario", "dbo.TblUsuarios");
			DropForeignKey("dbo.TblOpcXUsuario", new[] { "Aplicacion", "Opcion" }, "dbo.TblOpciones");
			DropForeignKey("dbo.TblOpcXPerfil", new[] { "Aplicacion", "Opcion" }, "dbo.TblOpciones");
			DropForeignKey("dbo.TblHistoricoClics", "StrUsuario", "dbo.TblUsuarios");
			DropForeignKey("dbo.TblEncCabeza", "StrUsuario", "dbo.TblUsuarios");
			DropForeignKey("dbo.TblCitas", "StrUsuario", "dbo.TblUsuarios");
			DropForeignKey("dbo.TblEncuestas", "IntTipoEncuesta", "dbo.TblEncTipoEncuestas");
			DropForeignKey("dbo.TblEncCabeza", "IntEncuesta", "dbo.TblEncuestas");
			DropForeignKey("dbo.TblEncDetalle", new[] { "IntEncuesta", "IntNroEncuesta" }, "dbo.TblEncCabeza");
			DropForeignKey("dbo.TblDocumentos", "StrReferencia", "dbo.TblReferencias");
			DropForeignKey("dbo.TblEventos", "IntPrioridad", "dbo.TblPrioridadesEventos");
			DropForeignKey("dbo.TblEventos", "IntNivel", "dbo.TblNivelEvento");
			DropForeignKey("dbo.TblOportunidades", "Estado", "dbo.TblEstado");
			DropForeignKey("dbo.TblEventos", "IntEstado", "dbo.TblEstado");
			DropForeignKey("dbo.TblEstadosXTipoEvento", "StrEstado", "dbo.TblEstado");
			DropForeignKey("dbo.TblEventos", "StrTipoEvento", "dbo.TblTiposEvento");
			DropForeignKey("dbo.TblEstadosXTipoEvento", "StrTipoEvento", "dbo.TblTiposEvento");
			DropForeignKey("dbo.TblDocumentos", "StrTipoEvento", "dbo.TblTiposEvento");
			DropForeignKey("dbo.TblDetalleEventos", new[] { "IntEmpresa", "IntEvento" }, "dbo.TblEventos");
			DropForeignKey("dbo.TblOportunidadesEntradas", "StrFuente", "dbo.TblFuentes");
			DropForeignKey("dbo.TblDocumentos", "StrDVendedor", "dbo.TblVendedores");
			DropForeignKey("dbo.TblDocPagos", "StrVendedor", "dbo.TblVendedores");
			DropForeignKey("dbo.TblForPagos", new[] { "IntEmpresa", "IntTipoRecibo", "IntRecibo" }, "dbo.TblDocPagos");
			DropForeignKey("dbo.TblDetallePagos", new[] { "IntEmpresa", "IntTipoRecibo", "IntRecibo" }, "dbo.TblDocPagos");
			DropForeignKey("dbo.TblVariablesDetalle", new[] { "IntAno", "IntPeriodo" }, "dbo.TblCalendarioAdm");
			DropForeignKey("dbo.TblSaldosBancos", new[] { "IntAno", "IntPeriodo" }, "dbo.TblCalendarioAdm");
			DropForeignKey("dbo.TblFisico", new[] { "IntAno", "IntPeriodo" }, "dbo.TblCalendarioAdm");
			DropForeignKey("dbo.TblVariablesDetalle", "IntEmpresa", "dbo.TblEmpresas");
			DropForeignKey("dbo.TblSaldosBancos", "IntEmpresa", "dbo.TblEmpresas");
			DropForeignKey("dbo.TblRetRegimen", "IntEmpresa", "dbo.TblEmpresas");
			DropForeignKey("dbo.TblTransaccionUsuario", new[] { "IntEmpresa", "IntTransaccion" }, "dbo.TblTransacciones");
			DropForeignKey("dbo.TblTransaccionesRestriccion", new[] { "IntEmpresa", "StrTransaccion" }, "dbo.TblTransacciones");
			DropForeignKey("dbo.TblTransaccionesCaja", new[] { "IntEmpresa", "IntIdTransaccion" }, "dbo.TblTransacciones");
			DropForeignKey("dbo.TblSaldoPedidos", new[] { "IntEmpresa", "IntTransaccion" }, "dbo.TblTransacciones");
			DropForeignKey("dbo.TblRetRegimen", new[] { "IntEmpresa", "IntTransaccion" }, "dbo.TblTransacciones");
			DropForeignKey("dbo.TblRecaudos", new[] { "IntEmpresa", "IntTransaccion" }, "dbo.TblTransacciones");
			DropForeignKey("dbo.TblRecaudos", "StrParametroDoc", "dbo.TblDocParametro1");
			DropForeignKey("dbo.TblDocumentos", "StrParametroDoc", "dbo.TblDocParametro1");
			DropForeignKey("dbo.TblDocPagos", "StrParametroDoc", "dbo.TblDocParametro1");
			DropForeignKey("dbo.TblParametrosContabilidadAdm", new[] { "IntEmpresa", "IntTransaccion" }, "dbo.TblTransacciones");
			DropForeignKey("dbo.TblFormatosTransaccion", new[] { "IntEmpresa", "StrTransaccion" }, "dbo.TblTransacciones");
			DropForeignKey("dbo.TblDocumentos", new[] { "IntEmpresa", "IntTransaccion" }, "dbo.TblTransacciones");
			DropForeignKey("dbo.TblDocPagos", new[] { "IntEmpresa", "IntTipoRecibo" }, "dbo.TblTransacciones");
			DropForeignKey("dbo.TblPresupuesto", "IntEmpresa", "dbo.TblEmpresas");
			DropForeignKey("dbo.TblPresupuesto", new[] { "IntEmpresa", "StrCuenta" }, "dbo.TblPlanContablePCGA");
			DropForeignKey("dbo.TblDetallePagos", new[] { "IntEmpresa", "StrCuentaPCGA" }, "dbo.TblPlanContablePCGA");
			DropForeignKey("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "StrCuentaPCGA" }, "dbo.TblPlanContablePCGA");
			DropForeignKey("dbo.TblDetallePagos", new[] { "IntEmpresa", "StrCuentaNIIF" }, "dbo.TblPlanContableNIIF");
			DropForeignKey("dbo.TblVariablesDetalle", new[] { "IntEmpresa", "StrSubCcosto" }, "dbo.TblSubCCosto");
			DropForeignKey("dbo.TblPresupuesto", new[] { "IntEmpresa", "StrSubCCosto" }, "dbo.TblSubCCosto");
			DropForeignKey("dbo.TblEmpleados", new[] { "IntEmpresaE", "StrSubCCosto" }, "dbo.TblSubCCosto");
			DropForeignKey("dbo.TblDocumentos", new[] { "IntEmpresa", "StrSubCCosto" }, "dbo.TblSubCCosto");
			DropForeignKey("dbo.TblDetallePagos", new[] { "IntEmpresa", "StrSubCCosto" }, "dbo.TblSubCCosto");
			DropForeignKey("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "StrSubCcosto" }, "dbo.TblSubCCosto");
			DropForeignKey("dbo.TblDetalleDocumentos", new[] { "IntEmpresa", "StrSubCCosto" }, "dbo.TblSubCCosto");
			DropForeignKey("dbo.TblVariablesDetalle", new[] { "IntEmpresa", "StrSucursal" }, "dbo.TblSucursales");
			DropForeignKey("dbo.TblVariablesDetalle", "IntVariable", "dbo.TblVariables");
			DropForeignKey("dbo.TblPresupuesto", new[] { "IntEmpresa", "StrSucursal" }, "dbo.TblSucursales");
			DropForeignKey("dbo.TblEmpleados", new[] { "IntEmpresaE", "StrSucursal" }, "dbo.TblSucursales");
			DropForeignKey("dbo.TblDocumentos", new[] { "IntEmpresa", "StrSucursal" }, "dbo.TblSucursales");
			DropForeignKey("dbo.TblDetallePagos", new[] { "IntEmpresa", "StrSucursal" }, "dbo.TblSucursales");
			DropForeignKey("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "StrSucursal" }, "dbo.TblSucursales");
			DropForeignKey("dbo.TblDetalleDocumentos", new[] { "IntEmpresa", "StrSucursal" }, "dbo.TblSucursales");
			DropForeignKey("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrSucursal" }, "dbo.TblSucursales");
			DropForeignKey("dbo.TblDetalleDocumentos", new[] { "StrProducto", "StrUnidad" }, "dbo.TblPresentacion");
			DropForeignKey("dbo.TblFisicoTmp", new[] { "StrProducto", "StrLote", "StrTalla", "StrColor" }, "dbo.TblLotes");
			DropForeignKey("dbo.TblFisico", new[] { "StrProducto", "StrLote", "StrTalla", "StrColor" }, "dbo.TblLotes");
			DropForeignKey("dbo.TblDetalleDocumentos", new[] { "StrProducto", "StrLote", "StrTalla", "StrColor" }, "dbo.TblLotes");
			DropForeignKey("dbo.TblDetalleListaChequeo", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento", "StrProducto", "StrLote", "StrTalla", "StrColor", "IntBodega", "StrSerie", "StrSerie1", "StrUbicacion" }, "dbo.TblDetalleDocumentos");
			DropForeignKey("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrSubCCosto" }, "dbo.TblSubCCosto");
			DropForeignKey("dbo.TblDetallePagos", "StrConcepto", "dbo.TblConceptosPago");
			DropForeignKey("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "StrCuentaNIIF" }, "dbo.TblPlanContableNIIF");
			DropForeignKey("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrCuentaNIIF" }, "dbo.TblPlanContableNIIF");
			DropForeignKey("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrCuentaPCGA" }, "dbo.TblPlanContablePCGA");
			DropForeignKey("dbo.TblParametrosCorreo", "IntIdEmpresa", "dbo.TblEmpresas");
			DropForeignKey("dbo.TblParametrosCorreo", "StrtipoCorreo", "dbo.TblTiposCorreo");
			DropForeignKey("dbo.TblFisico", "IntEmpresa", "dbo.TblEmpresas");
			DropForeignKey("dbo.TblEmpresasCamposFormato", "IntEmpresa", "dbo.TblEmpresas");
			DropForeignKey("dbo.TblDocumentos", new[] { "IntAno", "IntPeriodo" }, "dbo.TblCalendarioAdm");
			DropForeignKey("dbo.TblDocPagos", new[] { "IntAno", "IntPeriodo" }, "dbo.TblCalendarioAdm");
			DropForeignKey("dbo.TblConDocumentos", new[] { "IntAno", "IntPeriodo" }, "dbo.TblCalendarioAdm");
			DropForeignKey("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrComprobante", "IntDocumento" }, "dbo.TblConDocumentos");
			DropForeignKey("dbo.TblConDocumentos", new[] { "IntEmpresa", "StrComprobante" }, "dbo.TblComprobantes");
			DropForeignKey("dbo.TblEmpleados", "InTFormaPago", "dbo.TblFormasdePago");
			DropForeignKey("dbo.TblClases", "StrIdBancoTCredito", "dbo.TblBancos");
			DropForeignKey("dbo.TblConActivos", "StrUbicacion", "dbo.TblUbicaciones");
			DropForeignKey("dbo.TblConActivos", new[] { "IntEmpresa", "StrGrupo" }, "dbo.TblGrupoActivos");
			DropForeignKey("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrActivo" }, "dbo.TblConActivos");
			DropForeignKey("dbo.TblConActivos", "StrParametro1", "dbo.TblActParametro1");
			DropForeignKey("dbo.TblProfesiones", "IntEducacion", "dbo.TblEducacion");
			DropForeignKey("dbo.TblContactos", "StrProfesion", "dbo.TblProfesiones");
			DropForeignKey("dbo.TblCargoProfesion", "IntProfesion", "dbo.TblProfesiones");
			DropForeignKey("dbo.TblBodegas", "StrCiudad", "dbo.TblCiudades");
			DropForeignKey("dbo.TblAsambleasDetalle", "StrLocal", "dbo.TblLocales");
			DropForeignKey("dbo.TblAsambleasDetalle", "DatFecha", "dbo.TblAsambleas");
			DropForeignKey("dbo.TblAplicativosServidores", "StrTercero", "dbo.TblTerceros");
			DropForeignKey("dbo.TblActividadEcoTercero", "StrTercero", "dbo.TblTerceros");
			DropIndex("dbo.TblTiposCalificacionAnalisis", new[] { "IntTipoAnalisis" });
			DropIndex("dbo.TblTareasProgramacion", new[] { "StrIdTarea" });
			DropIndex("dbo.TblTareasParametros", new[] { "StrIdTarea" });
			DropIndex("dbo.TblMMParametros", new[] { "StrConcepto" });
			DropIndex("dbo.TblMMParametros", new[] { "StrFormato" });
			DropIndex("dbo.TblMMConceptosFormato", new[] { "StrFormato" });
			DropIndex("dbo.TblMMConceptosFormato", new[] { "StrConcepto" });
			DropIndex("dbo.TblEstacionesPos", new[] { "StrEstablecimiento" });
			DropIndex("dbo.TblEncPreguntas", new[] { "IntTipoEncuesta", "IntTipoPregunta" });
			DropIndex("dbo.TblEcommerceDoc", new[] { "GuidComprador" });
			DropIndex("dbo.TblDetalleInformes", new[] { "IntInforme" });
			DropIndex("dbo.TblDivipola", new[] { "StrDepartamento" });
			DropIndex("dbo.TblDetalleMovCaja1", new[] { "IdDetReg" });
			DropIndex("dbo.TblDetalleMovCaja", new[] { "IntIdRegCaja" });
			DropIndex("dbo.TblMovimientosCaja", new[] { "StrIdCaja" });
			DropIndex("dbo.TblAgendaEstados", new[] { "StrIdArea" });
			DropIndex("dbo.TblResponsabilidadesTerceros", new[] { "StrResponsabilidad" });
			DropIndex("dbo.TblResponsabilidadesTerceros", new[] { "StrTercero" });
			DropIndex("dbo.TblProductosTercero", new[] { "StrTercero" });
			DropIndex("dbo.TblParDiferidos", new[] { "StrTercero" });
			DropIndex("dbo.TblCorreosEnvio", new[] { "StrTercero" });
			DropIndex("dbo.TblCorreosEnviados", new[] { "StrTercero" });
			DropIndex("dbo.TblLocalesPropietarios", new[] { "StrPropietario" });
			DropIndex("dbo.TblLocalesPropietarios", new[] { "StrLocal" });
			DropIndex("dbo.TblLocalesApertura", new[] { "Local" });
			DropIndex("dbo.TblFacturaE", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" });
			DropIndex("dbo.TblExtensionesDian", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" });
			DropIndex("dbo.TblDocumentosPago", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" });
			DropIndex("dbo.TblDocumentosCuotas", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" });
			DropIndex("dbo.TblDocumentosAdquiriente", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" });
			DropIndex("dbo.TblDescuentoFin", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" });
			DropIndex("dbo.TblCartera", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" });
			DropIndex("dbo.TblFletes", new[] { "StrCiudad" });
			DropIndex("dbo.TblFletes", new[] { "StrTransportador" });
			DropIndex("dbo.TblContactosReferencia", new[] { "StrTercero", "StrContacto" });
			DropIndex("dbo.TblVacaciones", new[] { "StrEmpleado" });
			DropIndex("dbo.TblTurnoLaborado", new[] { "StrEmpleado" });
			DropIndex("dbo.TblTiempoLaborado", new[] { "StrEmpleado" });
			DropIndex("dbo.TblSalarios", new[] { "StrEmpleado" });
			DropIndex("dbo.TblTurnoLaboradoPeriodo", new[] { "StrPuesto" });
			DropIndex("dbo.TblPrimaSem", new[] { "StrEmpleado" });
			DropIndex("dbo.TblGestionDocumentos", new[] { "StrEmpleado" });
			DropIndex("dbo.TblEmpleadosContratos", new[] { "StrTipoCotizante" });
			DropIndex("dbo.TblEmpleadosContratos", new[] { "IntTipoContrato" });
			DropIndex("dbo.TblEmpleadosContratos", new[] { "StrEmpleado" });
			DropIndex("dbo.TblEmpleadoEvaluacion", new[] { "IntEvaluacion" });
			DropIndex("dbo.TblEmpleadoEvaluacion", new[] { "StrEmpleado" });
			DropIndex("dbo.TblCesantiasAno", new[] { "StrEmpleado" });
			DropIndex("dbo.TblRangosPrecio", new[] { "StrProducto" });
			DropIndex("dbo.TblProductosXCategoria", new[] { "StrCategoria" });
			DropIndex("dbo.TblProductosXCategoria", new[] { "StrProducto" });
			DropIndex("dbo.TblProductosEquivalentes", new[] { "StrProducto" });
			DropIndex("dbo.TblNovedadesDocumentos", new[] { "StrProducto" });
			DropIndex("dbo.TblNovedadesDocumentos", new[] { "StrTercero" });
			DropIndex("dbo.TblCambioMonedas", new[] { "StrMoneda" });
			DropIndex("dbo.TblCaracteristicas", new[] { "StrLinea", "IntItem" });
			DropIndex("dbo.TblListaChequeo", new[] { "StrLinea" });
			DropIndex("dbo.TblFacturaSerie", new[] { "StrLocal" });
			DropIndex("dbo.TblFacturaSerie", new[] { "StrProducto" });
			DropIndex("dbo.TblFacturaSerie", new[] { "StrTercero" });
			DropIndex("dbo.TblEnsamble", new[] { "StrProductoSecundario" });
			DropIndex("dbo.TblEnsamble", new[] { "StrProductoPPal" });
			DropIndex("dbo.TblPagosEmpleado", new[] { "StrEmpleado" });
			DropIndex("dbo.TblPagosEmpleado", new[] { "IntEmpresa", "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblPrestamos", new[] { "StrEmpleado" });
			DropIndex("dbo.TblSaldosNom", new[] { "IntEmpresa", "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblSaldosNom", new[] { "StrEmpleado", "StrConcepto", "IntDocumento" });
			DropIndex("dbo.TblNovedadesTurnoP", new[] { "StrConcepto" });
			DropIndex("dbo.TblNovedadesTurnoP", new[] { "IntTurno" });
			DropIndex("dbo.TblNovedadesTurnoG", new[] { "StrConcepto" });
			DropIndex("dbo.TblNovedadesTurnoG", new[] { "IntTurno" });
			DropIndex("dbo.TblNovedadesP", new[] { "StrConcepto" });
			DropIndex("dbo.TblNovedadesP", new[] { "StrEmpleado" });
			DropIndex("dbo.TblNovedadesP", new[] { "IntEmpresa", "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblNovedadesG", new[] { "IntEmpresa", "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblNovedadesG", new[] { "StrConcepto" });
			DropIndex("dbo.TblNovedadesG", new[] { "StrEmpleado" });
			DropIndex("dbo.TblNoLiquidables", new[] { "StrConcepto" });
			DropIndex("dbo.TblLiqConceptos", new[] { "StrConceptoPPal" });
			DropIndex("dbo.TblConceptoEmpleado", new[] { "StrEmpleado" });
			DropIndex("dbo.TblConceptoEmpleado", new[] { "StrConcepto" });
			DropIndex("dbo.TblConceptosNom", new[] { "StrGrupoUGPP" });
			DropIndex("dbo.TblConceptosNom", new[] { "StrUnidad" });
			DropIndex("dbo.TblConceptosNom", new[] { "IntTipoConcepto" });
			DropIndex("dbo.TblLiquidacion", new[] { "StrConcepto" });
			DropIndex("dbo.TblLiquidacion", new[] { "StrEmpleado" });
			DropIndex("dbo.TblLiquidacion", new[] { "IntEmpresa", "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblDeducciones", new[] { "StrEmpleado" });
			DropIndex("dbo.TblDeducciones", new[] { "IntEmpresa", "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblNetos", new[] { "StrBancoOr" });
			DropIndex("dbo.TblNetos", new[] { "StrEmpleado" });
			DropIndex("dbo.TblNetos", new[] { "IntEmpresa", "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblVinculados", new[] { "StrVendedor" });
			DropIndex("dbo.TblVinculados", new[] { "StrTercero" });
			DropIndex("dbo.TblParametrosComisiones", new[] { "StrVendedor" });
			DropIndex("dbo.TblEstacionesLic", new[] { "IntIdAplicativo" });
			DropIndex("dbo.TblAplicativosActualizacion", new[] { "StrVersion" });
			DropIndex("dbo.TblAplicativosActualizacion", new[] { "IntIdAplicativo" });
			DropIndex("dbo.TblReferenciasTercero", new[] { "StrTercero" });
			DropIndex("dbo.TblReferenciasTercero", new[] { "StrReferencia" });
			DropIndex("dbo.TblUsuariosXPerfil", new[] { "Usuario" });
			DropIndex("dbo.TblUsuariosMesas", new[] { "StrUsuario" });
			DropIndex("dbo.TblUsuariosCaja", new[] { "strIdUsuario" });
			DropIndex("dbo.TblOpcXPerfil", new[] { "Aplicacion", "Opcion" });
			DropIndex("dbo.TblOpcXUsuario", new[] { "Usuario" });
			DropIndex("dbo.TblOpcXUsuario", new[] { "Aplicacion", "Opcion" });
			DropIndex("dbo.TblHistoricoClics", new[] { "StrUsuario" });
			DropIndex("dbo.TblCitas", new[] { "StrTercero" });
			DropIndex("dbo.TblCitas", new[] { "StrUsuario" });
			DropIndex("dbo.TblEncuestas", new[] { "IntTipoEncuesta" });
			DropIndex("dbo.TblEncDetalle", new[] { "IntEncuesta", "IntNroEncuesta" });
			DropIndex("dbo.TblEncCabeza", new[] { "StrUsuario" });
			DropIndex("dbo.TblEncCabeza", new[] { "StrReferencia" });
			DropIndex("dbo.TblEncCabeza", new[] { "StrTercero" });
			DropIndex("dbo.TblEncCabeza", new[] { "IntEncuesta" });
			DropIndex("dbo.TblReferencias", new[] { "StrLinea" });
			DropIndex("dbo.TblReferencias", new[] { "StrMarca" });
			DropIndex("dbo.TblEstadosXTipoEvento", new[] { "StrEstado" });
			DropIndex("dbo.TblEstadosXTipoEvento", new[] { "StrTipoEvento" });
			DropIndex("dbo.TblDetalleEventos", new[] { "IntEmpresa", "IntEvento" });
			DropIndex("dbo.TblEventos", new[] { "StrVersion" });
			DropIndex("dbo.TblEventos", new[] { "IntEstado" });
			DropIndex("dbo.TblEventos", new[] { "IntNivel" });
			DropIndex("dbo.TblEventos", new[] { "StrTipoEvento" });
			DropIndex("dbo.TblEventos", new[] { "IntPrioridad" });
			DropIndex("dbo.TblEventos", new[] { "StrCausa" });
			DropIndex("dbo.TblEventos", new[] { "StrReferencia" });
			DropIndex("dbo.TblEventos", new[] { "StrTercero" });
			DropIndex("dbo.TblOportunidades", new[] { "StrCrmParametro2" });
			DropIndex("dbo.TblOportunidades", new[] { "StrCrmParametro1" });
			DropIndex("dbo.TblOportunidades", new[] { "Causa" });
			DropIndex("dbo.TblOportunidades", new[] { "Resultado" });
			DropIndex("dbo.TblOportunidades", new[] { "Estado" });
			DropIndex("dbo.TblOportunidadesEntradas", new[] { "StrTercero" });
			DropIndex("dbo.TblOportunidadesEntradas", new[] { "StrOportunidad" });
			DropIndex("dbo.TblOportunidadesEntradas", new[] { "StrFuente" });
			DropIndex("dbo.TblOportunidadesEntradas", new[] { "StrVendedor" });
			DropIndex("dbo.TblOportunidadesEntradas", new[] { "StrPresupuesto" });
			DropIndex("dbo.TblOportunidadesEntradas", new[] { "StrReferenciaMarca" });
			DropIndex("dbo.TblOportunidadesEntradas", new[] { "StrReferenciaLinea" });
			DropIndex("dbo.TblOportunidadesEntradas", new[] { "StrEdad" });
			DropIndex("dbo.TblSaldosBancos", new[] { "IntEmpresa" });
			DropIndex("dbo.TblSaldosBancos", new[] { "StrBanco" });
			DropIndex("dbo.TblSaldosBancos", new[] { "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblTransaccionUsuario", new[] { "IntEmpresa", "IntTransaccion" });
			DropIndex("dbo.TblTransaccionesRestriccion", new[] { "IntEmpresa", "StrTransaccion" });
			DropIndex("dbo.TblTransaccionesCaja", new[] { "IntEmpresa", "IntIdTransaccion" });
			DropIndex("dbo.TblSaldoPedidos", new[] { "StrProducto" });
			DropIndex("dbo.TblSaldoPedidos", new[] { "IntEmpresa", "IntTransaccion" });
			DropIndex("dbo.TblDocParametro1", new[] { "StrTercero" });
			DropIndex("dbo.TblRecaudos", new[] { "StrParametroDoc" });
			DropIndex("dbo.TblRecaudos", new[] { "StrBanco" });
			DropIndex("dbo.TblRecaudos", new[] { "IntEmpresa", "IntTransaccion" });
			DropIndex("dbo.TblParametrosContabilidadAdm", new[] { "IntEmpresa", "IntTransaccion" });
			DropIndex("dbo.TblFormatosTransaccion", new[] { "IntEmpresa", "StrTransaccion" });
			DropIndex("dbo.TblRetRegimen", new[] { "IntEmpresa", "IntTransaccion" });
			DropIndex("dbo.TblVariablesDetalle", new[] { "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblVariablesDetalle", new[] { "IntEmpresa", "StrCcosto" });
			DropIndex("dbo.TblVariablesDetalle", new[] { "IntEmpresa", "StrSubCcosto" });
			DropIndex("dbo.TblVariablesDetalle", new[] { "IntEmpresa", "StrSucursal" });
			DropIndex("dbo.TblVariablesDetalle", new[] { "IntVariable" });
			DropIndex("dbo.TblPresentacion", new[] { "StrProducto" });
			DropIndex("dbo.TblFisicoTmp", new[] { "StrProducto", "StrLote", "StrTalla", "StrColor" });
			DropIndex("dbo.TblDetalleListaChequeo", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento", "StrProducto", "StrLote", "StrTalla", "StrColor", "IntBodega", "StrSerie", "StrSerie1", "StrUbicacion" });
			DropIndex("dbo.TblDetalleDocumentos", new[] { "IntBodega" });
			DropIndex("dbo.TblDetalleDocumentos", new[] { "StrProducto", "StrUnidad" });
			DropIndex("dbo.TblDetalleDocumentos", new[] { "StrProducto", "StrLote", "StrTalla", "StrColor" });
			DropIndex("dbo.TblDetalleDocumentos", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" });
			DropIndex("dbo.TblDetalleDocumentos", new[] { "IntEmpresa", "StrCCosto" });
			DropIndex("dbo.TblDetalleDocumentos", new[] { "IntEmpresa", "StrSubCCosto" });
			DropIndex("dbo.TblDetalleDocumentos", new[] { "IntEmpresa", "StrSucursal" });
			DropIndex("dbo.TblDetallePagos", new[] { "StrTercero" });
			DropIndex("dbo.TblDetallePagos", new[] { "StrConcepto" });
			DropIndex("dbo.TblDetallePagos", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" });
			DropIndex("dbo.TblDetallePagos", new[] { "IntEmpresa", "StrCCosto" });
			DropIndex("dbo.TblDetallePagos", new[] { "IntEmpresa", "IntTipoRecibo", "IntRecibo" });
			DropIndex("dbo.TblDetallePagos", new[] { "IntEmpresa", "StrCuentaPCGA" });
			DropIndex("dbo.TblDetallePagos", new[] { "IntEmpresa", "StrCuentaNIIF" });
			DropIndex("dbo.TblDetallePagos", new[] { "IntEmpresa", "StrSubCCosto" });
			DropIndex("dbo.TblDetallePagos", new[] { "IntEmpresa", "StrSucursal" });
			DropIndex("dbo.TblDetalleDocumentosGastos", new[] { "StrTercero" });
			DropIndex("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "IntTransaccion", "IntDocumento" });
			DropIndex("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "StrCcosto" });
			DropIndex("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "StrCuentaPCGA" });
			DropIndex("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "StrSubCcosto" });
			DropIndex("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "StrSucursal" });
			DropIndex("dbo.TblDetalleDocumentosGastos", new[] { "IntEmpresa", "StrCuentaNIIF" });
			DropIndex("dbo.TblPresupuesto", new[] { "IntEmpresa", "StrCCosto" });
			DropIndex("dbo.TblPresupuesto", new[] { "IntEmpresa", "StrCuenta" });
			DropIndex("dbo.TblPresupuesto", new[] { "IntEmpresa", "StrSubCCosto" });
			DropIndex("dbo.TblPresupuesto", new[] { "IntEmpresa", "StrSucursal" });
			DropIndex("dbo.TblParametrosCorreo", new[] { "StrtipoCorreo" });
			DropIndex("dbo.TblParametrosCorreo", new[] { "IntIdEmpresa" });
			DropIndex("dbo.TblEmpresasCamposFormato", new[] { "IntEmpresa" });
			DropIndex("dbo.TblFisico", new[] { "StrProducto", "StrLote", "StrTalla", "StrColor" });
			DropIndex("dbo.TblFisico", new[] { "IntBodega" });
			DropIndex("dbo.TblFisico", new[] { "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblFisico", new[] { "IntEmpresa" });
			DropIndex("dbo.TblConDocumentos", new[] { "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblConDocumentos", new[] { "IntEmpresa", "StrComprobante" });
			DropIndex("dbo.TblDocPagos", new[] { "StrParametroDoc" });
			DropIndex("dbo.TblDocPagos", new[] { "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblDocPagos", new[] { "StrVendedor" });
			DropIndex("dbo.TblDocPagos", new[] { "StrTercero" });
			DropIndex("dbo.TblDocPagos", new[] { "IntEmpresa", "IntTipoRecibo" });
			DropIndex("dbo.TblForPagos", new[] { "StrBanco" });
			DropIndex("dbo.TblForPagos", new[] { "IntForPago" });
			DropIndex("dbo.TblForPagos", new[] { "IntEmpresa", "IntTipoRecibo", "IntRecibo" });
			DropIndex("dbo.TblFormasdePago", new[] { "StrIdBancoFPago" });
			DropIndex("dbo.TblClases", new[] { "StrIdBancoTCredito" });
			DropIndex("dbo.TblProductos", new[] { "StrPParametro6" });
			DropIndex("dbo.TblProductos", new[] { "StrPParametro5" });
			DropIndex("dbo.TblProductos", new[] { "StrPParametro4" });
			DropIndex("dbo.TblProductos", new[] { "StrPParametro3" });
			DropIndex("dbo.TblProductos", new[] { "StrPParametro2" });
			DropIndex("dbo.TblProductos", new[] { "StrPParametro1" });
			DropIndex("dbo.TblProductos", new[] { "IntImpuesto1" });
			DropIndex("dbo.TblProductos", new[] { "IntRetencion" });
			DropIndex("dbo.TblProductos", new[] { "IntIva" });
			DropIndex("dbo.TblProductos", new[] { "StrMoneda" });
			DropIndex("dbo.TblProductos", new[] { "StrUnidad" });
			DropIndex("dbo.TblProductos", new[] { "StrTipo" });
			DropIndex("dbo.TblProductos", new[] { "StrClase" });
			DropIndex("dbo.TblProductos", new[] { "StrGrupo" });
			DropIndex("dbo.TblProductos", new[] { "StrLinea" });
			DropIndex("dbo.TblMaximoMinimo", new[] { "StrUbicacion" });
			DropIndex("dbo.TblMaximoMinimo", new[] { "IntBodega" });
			DropIndex("dbo.TblMaximoMinimo", new[] { "StrProducto" });
			DropIndex("dbo.TblConActivos", new[] { "StrUbicacion" });
			DropIndex("dbo.TblConActivos", new[] { "StrParametro1" });
			DropIndex("dbo.TblConActivos", new[] { "StrTercero" });
			DropIndex("dbo.TblConActivos", new[] { "IntEmpresa", "StrGrupo" });
			DropIndex("dbo.TblConDetalleDocumentos", new[] { "StrTercero" });
			DropIndex("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrCCosto" });
			DropIndex("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrSucursal" });
			DropIndex("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrSubCCosto" });
			DropIndex("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrCuentaNIIF" });
			DropIndex("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrCuentaPCGA" });
			DropIndex("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrComprobante", "IntDocumento" });
			DropIndex("dbo.TblConDetalleDocumentos", new[] { "IntEmpresa", "StrActivo" });
			DropIndex("dbo.TblEmpleados", new[] { "IntTurno" });
			DropIndex("dbo.TblEmpleados", new[] { "StrEntidadF" });
			DropIndex("dbo.TblEmpleados", new[] { "InTFormaPago" });
			DropIndex("dbo.TblEmpleados", new[] { "StrTarifaArp" });
			DropIndex("dbo.TblEmpleados", new[] { "StrPuesto" });
			DropIndex("dbo.TblEmpleados", new[] { "StrFondoPensiones" });
			DropIndex("dbo.TblEmpleados", new[] { "IntEmpresaE", "StrCCosto" });
			DropIndex("dbo.TblEmpleados", new[] { "IntEmpresaE", "StrSubCCosto" });
			DropIndex("dbo.TblEmpleados", new[] { "IntEmpresaE", "StrSucursal" });
			DropIndex("dbo.TblEmpleados", new[] { "StrCargo" });
			DropIndex("dbo.TblEmpleados", new[] { "IntRegimen" });
			DropIndex("dbo.TblEmpleados", new[] { "StrCiudadDoc" });
			DropIndex("dbo.TblEmpleadoProfesion", new[] { "IntProfesion" });
			DropIndex("dbo.TblEmpleadoProfesion", new[] { "StrEmpleado" });
			DropIndex("dbo.TblProfesiones", new[] { "IntEducacion" });
			DropIndex("dbo.TblCargoProfesion", new[] { "IntProfesion" });
			DropIndex("dbo.TblCargoProfesion", new[] { "StrCargo" });
			DropIndex("dbo.TblContactosCargo", new[] { "StrCargo" });
			DropIndex("dbo.TblContactosCargo", new[] { "StrTercero", "StrContacto" });
			DropIndex("dbo.TblContactos", new[] { "StrCiudad" });
			DropIndex("dbo.TblContactos", new[] { "StrParentesco" });
			DropIndex("dbo.TblContactos", new[] { "StrProfesion" });
			DropIndex("dbo.TblContactos", new[] { "StrTercero" });
			DropIndex("dbo.TblCiudades", new[] { "StrZona" });
			DropIndex("dbo.TblBodegas", new[] { "StrCiudad" });
			DropIndex("dbo.TblDocumentos", new[] { "StrParametroDoc" });
			DropIndex("dbo.TblDocumentos", new[] { "StrFormaDePagoDian" });
			DropIndex("dbo.TblDocumentos", new[] { "StrConceptoDocAdicional" });
			DropIndex("dbo.TblDocumentos", new[] { "StrReferencia" });
			DropIndex("dbo.TblDocumentos", new[] { "StrLocal" });
			DropIndex("dbo.TblDocumentos", new[] { "StrTipoEvento" });
			DropIndex("dbo.TblDocumentos", new[] { "StrMoneda" });
			DropIndex("dbo.TblDocumentos", new[] { "StrClase" });
			DropIndex("dbo.TblDocumentos", new[] { "IntBodegaDes" });
			DropIndex("dbo.TblDocumentos", new[] { "StrTransportador" });
			DropIndex("dbo.TblDocumentos", new[] { "StrDVendedor" });
			DropIndex("dbo.TblDocumentos", new[] { "StrOportunidad" });
			DropIndex("dbo.TblDocumentos", new[] { "StrTercero" });
			DropIndex("dbo.TblDocumentos", new[] { "IntAno", "IntPeriodo" });
			DropIndex("dbo.TblDocumentos", new[] { "IntEmpresa", "StrCCosto" });
			DropIndex("dbo.TblDocumentos", new[] { "IntEmpresa", "IntTransaccion" });
			DropIndex("dbo.TblDocumentos", new[] { "IntEmpresa", "StrSubCCosto" });
			DropIndex("dbo.TblDocumentos", new[] { "IntEmpresa", "StrSucursal" });
			DropIndex("dbo.TblAsambleasDetalle", new[] { "StrAsistente" });
			DropIndex("dbo.TblAsambleasDetalle", new[] { "StrLocal" });
			DropIndex("dbo.TblAsambleasDetalle", new[] { "DatFecha" });
			DropIndex("dbo.TblAplicativosServidores", new[] { "StrTercero" });
			DropIndex("dbo.TblTerceros", new[] { "StrParametro5" });
			DropIndex("dbo.TblTerceros", new[] { "StrParametro4" });
			DropIndex("dbo.TblTerceros", new[] { "StrParametro3" });
			DropIndex("dbo.TblTerceros", new[] { "StrParametro1" });
			DropIndex("dbo.TblTerceros", new[] { "StrActividadEco" });
			DropIndex("dbo.TblTerceros", new[] { "StrBarrio" });
			DropIndex("dbo.TblTerceros", new[] { "StrSector" });
			DropIndex("dbo.TblTerceros", new[] { "StrCiudad" });
			DropIndex("dbo.TblTerceros", new[] { "IntTipoTercero" });
			DropIndex("dbo.TblActividadEcoTercero", new[] { "StrActividad" });
			DropIndex("dbo.TblActividadEcoTercero", new[] { "StrTercero" });
			DropIndex("dbo.TblActividadEco", new[] { "IntTarifaCree" });
			DropTable("dbo.TmpVacacionesMasiva");
			DropTable("dbo.TmpTemporal");
			DropTable("dbo.TmpSp_Cartera");
			DropTable("dbo.TmpRotacionInventario");
			DropTable("dbo.TmpProductos");
			DropTable("dbo.TmpMovCaja");
			DropTable("dbo.TMPLiquidacionEmpleados");
			DropTable("dbo.TmpInforme2");
			DropTable("dbo.TmpInforme1");
			DropTable("dbo.TmpInforme");
			DropTable("dbo.TmpExtracto");
			DropTable("dbo.TmpConsaldo");
			DropTable("dbo.TmPConActivos");
			DropTable("dbo.TmpCarteraEnvio");
			DropTable("dbo.TmpAcumulados");
			DropTable("dbo.TblWap");
			DropTable("dbo.TblVotacionesDetalle");
			DropTable("dbo.TblVotaciones");
			DropTable("dbo.TblVentasPosDetalle");
			DropTable("dbo.TblVentasPos");
			DropTable("dbo.TblVendedoresTipo");
			DropTable("dbo.TblValorNetoR");
			DropTable("dbo.TblValores");
			DropTable("dbo.TblVacacionesDet");
			DropTable("dbo.TblUsuarioTerceros");
			DropTable("dbo.TblUGPP");
			DropTable("dbo.TblTransportadoras");
			DropTable("dbo.TblTransaccionesPuntosColombia");
			DropTable("dbo.TblTiposRecibo");
			DropTable("dbo.TblTiposInterfazNom");
			DropTable("dbo.TblTiposInterfazAdm");
			DropTable("dbo.TblTiposDoc");
			DropTable("dbo.TblTiposCartera");
			DropTable("dbo.TblTiposCalificacionAnalisis");
			DropTable("dbo.TblTiposAnalisis");
			DropTable("dbo.TblTipoProcesoPuntosColombia");
			DropTable("dbo.TblTiempoXPeriodo");
			DropTable("dbo.TblTiempoLaboradoR");
			DropTable("dbo.TblTiempoLaboradoP");
			DropTable("dbo.TblTiempoLaboradoD");
			DropTable("dbo.TblTiempoLabBase");
			DropTable("dbo.TblTerParametro2");
			DropTable("dbo.TblTercerosXEmpresa");
			DropTable("dbo.TblTelefonos");
			DropTable("dbo.TblTareasTiposParametros");
			DropTable("dbo.TblTareasTipos");
			DropTable("dbo.TblTareasEmailUsuarios");
			DropTable("dbo.TblTareasEmailTerceros");
			DropTable("dbo.TblTareasProgramacion");
			DropTable("dbo.TblTareasParametros");
			DropTable("dbo.TblTareas");
			DropTable("dbo.TblTallas");
			DropTable("dbo.TblSocios");
			DropTable("dbo.TblSmsEnvio");
			DropTable("dbo.TblSMSEnviados");
			DropTable("dbo.TblSmsCampanias");
			DropTable("dbo.TblSexos");
			DropTable("dbo.TblSeguimientoGps");
			DropTable("dbo.TblSaldosNomTmp");
			DropTable("dbo.TblRetMinFuente");
			DropTable("dbo.TblRetFuente");
			DropTable("dbo.TblRetenedores");
			DropTable("dbo.TblRetencionIca");
			DropTable("dbo.TblReportesCampos");
			DropTable("dbo.TblReportes");
			DropTable("dbo.TblRegistro");
			DropTable("dbo.TblRegimenTrib");
			DropTable("dbo.TblReferenciaTipoEvento");
			DropTable("dbo.TblReferenciasPendientes");
			DropTable("dbo.TblReferenciaControl");
			DropTable("dbo.TblPuntosXProductos");
			DropTable("dbo.TblPuntosXFPago");
			DropTable("dbo.TblPuntosColombia");
			DropTable("dbo.TblPuntos");
			DropTable("dbo.TblProvTecnologico");
			DropTable("dbo.TblPromocion");
			DropTable("dbo.TblProgramacionPagos");
			DropTable("dbo.TblProductosModelo");
			DropTable("dbo.TblProdActividad");
			DropTable("dbo.TblPresupuestoVentas");
			DropTable("dbo.TblPresupuestoCon");
			DropTable("dbo.TblPrestaciones");
			DropTable("dbo.TblPrecioUnitario");
			DropTable("dbo.TblPreciosXBodegas");
			DropTable("dbo.TblPOSParametro2");
			DropTable("dbo.TblPOSParametro1");
			DropTable("dbo.TblPlu5");
			DropTable("dbo.TblPlu4");
			DropTable("dbo.TblPlu2");
			DropTable("dbo.TblPlantillasReportes");
			DropTable("dbo.TblPlantillasGr");
			DropTable("dbo.TblPlantillas");
			DropTable("dbo.TblPlantillaCorreo");
			DropTable("dbo.TblPerfiles");
			DropTable("dbo.TblPendientesDoc");
			DropTable("dbo.TblPendientes");
			DropTable("dbo.TblParInstrumentosF");
			DropTable("dbo.TblParIndirectos");
			DropTable("dbo.TblParDisValores");
			DropTable("dbo.TblParDisCosto");
			DropTable("dbo.TblParDeterioroCartera");
			DropTable("dbo.TblParCierreAnual");
			DropTable("dbo.TblParAperturaNIIF");
			DropTable("dbo.TblParametrosSms");
			DropTable("dbo.TblParametrosMesas");
			DropTable("dbo.TblParametrosContabilidadNom");
			DropTable("dbo.TblParametrosComisionFPago");
			DropTable("dbo.TblParametrosCia");
			DropTable("dbo.TblParAjustesInflacion");
			DropTable("dbo.TblPagoEDocumentos");
			DropTable("dbo.TblPagoEConfirmacion");
			DropTable("dbo.TblOperaciones");
			DropTable("dbo.TblOpcRapXUsuario");
			DropTable("dbo.TblOpcionesAyudaGuiada");
			DropTable("dbo.TblOpcionesAyuda");
			DropTable("dbo.TblOpcExtrasXUsuario");
			DropTable("dbo.TblOpcExtrasXPerfil");
			DropTable("dbo.TblNotasUGPP");
			DropTable("dbo.TblNotasEF");
			DropTable("dbo.TblNoServicio");
			DropTable("dbo.TblNominaDianAjuste");
			DropTable("dbo.TblNominaDian");
			DropTable("dbo.TblMotivosRechCot");
			DropTable("dbo.TblModelos");
			DropTable("dbo.TblMMTemporal");
			DropTable("dbo.TblMMFormatosValor");
			DropTable("dbo.TblMMDatosEnca");
			DropTable("dbo.TblMMDatos");
			DropTable("dbo.TblMMParametros");
			DropTable("dbo.TblMMFormatos");
			DropTable("dbo.TblMMConceptosFormato");
			DropTable("dbo.TblMMConceptos");
			DropTable("dbo.TblMaxMinInf");
			DropTable("dbo.TblMarcaciones");
			DropTable("dbo.TblLogCopias");
			DropTable("dbo.TblLiqDef");
			DropTable("dbo.TblLineasXTercero");
			DropTable("dbo.TblInventarioPeriodico");
			DropTable("dbo.TblInterfaz");
			DropTable("dbo.TblInteresesRangos");
			DropTable("dbo.TblInstituciones");
			DropTable("dbo.TblInformesMant");
			DropTable("dbo.TblInconsistencias");
			DropTable("dbo.TblIncapacidades");
			DropTable("dbo.TblImpresoras");
			DropTable("dbo.TblImagenes");
			DropTable("dbo.TblHojas");
			DropTable("dbo.TblGruposConcepto");
			DropTable("dbo.TblGeneracionInforme");
			DropTable("dbo.TblFrecuencias");
			DropTable("dbo.TblFormatosNet");
			DropTable("dbo.TblFormasUsuario");
			DropTable("dbo.TblFisicoInf");
			DropTable("dbo.TblFestivos");
			DropTable("dbo.TblFEListaItems");
			DropTable("dbo.TblExtractoMov");
			DropTable("dbo.TblExtracto");
			DropTable("dbo.TblExportacion");
			DropTable("dbo.TblEventosRelacionados");
			DropTable("dbo.TblEventosLlamada");
			DropTable("dbo.TblEventosAlerta");
			DropTable("dbo.TblEventoParametro4");
			DropTable("dbo.TblEstados");
			DropTable("dbo.TblEstadoCivil");
			DropTable("dbo.TblEstacionesPos");
			DropTable("dbo.TblEstablecimientos");
			DropTable("dbo.TblEscolaridad");
			DropTable("dbo.TblEncTipoPreguntas");
			DropTable("dbo.TblEncPreguntas");
			DropTable("dbo.TblEncabezadoPagosE");
			DropTable("dbo.TblEmpresasXUsuario");
			DropTable("dbo.TblEmpresasXPerfil");
			DropTable("dbo.TblEmpParametro1");
			DropTable("dbo.TblEdiOc");
			DropTable("dbo.TblEcommerceEntrega");
			DropTable("dbo.TblEcommerceDoc");
			DropTable("dbo.TblEcommerceComprador");
			DropTable("dbo.TblDotaciones");
			DropTable("dbo.TblDotacionEmpleados");
			DropTable("dbo.TblDocumentosGestion");
			DropTable("dbo.TblDocumentosAnexos");
			DropTable("dbo.TblDispositivos");
			DropTable("dbo.TblDireccionesComprador");
			DropTable("dbo.TblDiasSinIva");
			DropTable("dbo.TblDiagnosticos");
			DropTable("dbo.TblDetPedidosDocumento");
			DropTable("dbo.TblDeterioroCartera");
			DropTable("dbo.TblDetDocumentoValidacion");
			DropTable("dbo.TblDetallesPagoE");
			DropTable("dbo.TblInformes");
			DropTable("dbo.TblDetalleInformes");
			DropTable("dbo.TblDespacho");
			DropTable("dbo.TblDescuentosDian");
			DropTable("dbo.TblDescuentos");
			DropTable("dbo.TblDivipola");
			DropTable("dbo.TblDepartamento");
			DropTable("dbo.TblDenominaciones");
			DropTable("dbo.TblCrmParametro4");
			DropTable("dbo.TblCrmParametro3");
			DropTable("dbo.TblCorreosPos");
			DropTable("dbo.TblCorreosCampanias");
			DropTable("dbo.TblCorreosBloqueados");
			DropTable("dbo.TblConsultas");
			DropTable("dbo.TblConsignacion");
			DropTable("dbo.TblConGrupos");
			DropTable("dbo.TblConceptosNotasDIAN");
			DropTable("dbo.TblConceptosNomDIAN");
			DropTable("dbo.TblConAdm");
			DropTable("dbo.TblConActivosSeguros");
			DropTable("dbo.TblCompetidores");
			DropTable("dbo.TblComparativo");
			DropTable("dbo.TblComisiones");
			DropTable("dbo.TblColores");
			DropTable("dbo.TblClasesDoc");
			DropTable("dbo.TblCesantiasAnt");
			DropTable("dbo.TblCertificadosRetW");
			DropTable("dbo.TblCertificadosRet");
			DropTable("dbo.TblCategoriasEmpl");
			DropTable("dbo.TblCategoriaPuntos");
			DropTable("dbo.TblCampos");
			DropTable("dbo.TblCambioTurno");
			DropTable("dbo.TblCalendarioEstado");
			DropTable("dbo.TblDetalleMovCaja1");
			DropTable("dbo.TblDetalleMovCaja");
			DropTable("dbo.TblMovimientosCaja");
			DropTable("dbo.TblCajas");
			DropTable("dbo.TblBalanzaRegistros");
			DropTable("dbo.TblAnos");
			DropTable("dbo.TblAreas");
			DropTable("dbo.TblAgendaEstados");
			DropTable("dbo.TblAcumulado");
			DropTable("dbo.TblActividadTipoEvento");
			DropTable("dbo.TblActividades");
			DropTable("dbo.TblTarifasCree");
			DropTable("dbo.TblTiposTercero");
			DropTable("dbo.TblTerParametro5");
			DropTable("dbo.TblTerParametro4");
			DropTable("dbo.TblTerParametro3");
			DropTable("dbo.TblTerParametro1");
			DropTable("dbo.TblSectores");
			DropTable("dbo.TblResponsabilidadesDIAN");
			DropTable("dbo.TblResponsabilidadesTerceros");
			DropTable("dbo.TblProductosTercero");
			DropTable("dbo.TblParDiferidos");
			DropTable("dbo.TblCorreosEnvio");
			DropTable("dbo.TblCorreosEnviados");
			DropTable("dbo.TblBarrios");
			DropTable("dbo.TblLocalesPropietarios");
			DropTable("dbo.TblLocalesApertura");
			DropTable("dbo.TblFormasdePagoDIAN");
			DropTable("dbo.TblFacturaE");
			DropTable("dbo.TblExtensionesDian");
			DropTable("dbo.TblDocumentosPago");
			DropTable("dbo.TblDocumentosCuotas");
			DropTable("dbo.TblDocumentosAdquiriente");
			DropTable("dbo.TblDescuentoFin");
			DropTable("dbo.TblConceptosDocAdicionalDIAN");
			DropTable("dbo.TblCartera");
			DropTable("dbo.TblZonas");
			DropTable("dbo.TblTransportadores");
			DropTable("dbo.TblFletes");
			DropTable("dbo.TblParentesco");
			DropTable("dbo.TblContactosReferencia");
			DropTable("dbo.TblVacaciones");
			DropTable("dbo.TblTurnoLaborado");
			DropTable("dbo.TblTiempoLaborado");
			DropTable("dbo.TblTarifasArp");
			DropTable("dbo.TblSalarios");
			DropTable("dbo.TblRegimenLab");
			DropTable("dbo.TblTurnoLaboradoPeriodo");
			DropTable("dbo.TblPuesto");
			DropTable("dbo.TblPrimaSem");
			DropTable("dbo.TblGestionDocumentos");
			DropTable("dbo.TblFondos");
			DropTable("dbo.TblEntidades");
			DropTable("dbo.TblTiposCotizantes");
			DropTable("dbo.TblTipoContrato");
			DropTable("dbo.TblEmpleadosContratos");
			DropTable("dbo.TblEvaluacion");
			DropTable("dbo.TblEmpleadoEvaluacion");
			DropTable("dbo.TblCesantiasAno");
			DropTable("dbo.TblTipos");
			DropTable("dbo.TblRetencionFte");
			DropTable("dbo.TblRangosPrecio");
			DropTable("dbo.TblCategoriasProd");
			DropTable("dbo.TblProductosXCategoria");
			DropTable("dbo.TblProductosEquivalentes");
			DropTable("dbo.TblProdParametro6");
			DropTable("dbo.TblProdParametro5");
			DropTable("dbo.TblProdParametro4");
			DropTable("dbo.TblProdParametro3");
			DropTable("dbo.TblProdParametro2");
			DropTable("dbo.TblProdParametro1");
			DropTable("dbo.TblNovedadesDocumentos");
			DropTable("dbo.TblCambioMonedas");
			DropTable("dbo.TblMonedas");
			DropTable("dbo.TblCaracteristicas");
			DropTable("dbo.TblListaChequeo");
			DropTable("dbo.TblLineas");
			DropTable("dbo.TblIvas");
			DropTable("dbo.TblImpuesto1");
			DropTable("dbo.TblGrupos");
			DropTable("dbo.TblFacturaSerie");
			DropTable("dbo.TblEnsamble");
			DropTable("dbo.TblPagosEmpleado");
			DropTable("dbo.TblUnidades");
			DropTable("dbo.TblTipoConceptosNom");
			DropTable("dbo.TblPrestamos");
			DropTable("dbo.TblSaldosNom");
			DropTable("dbo.TblNovedadesTurnoP");
			DropTable("dbo.TblTurnos");
			DropTable("dbo.TblNovedadesTurnoG");
			DropTable("dbo.TblNovedadesP");
			DropTable("dbo.TblNovedadesG");
			DropTable("dbo.TblNoLiquidables");
			DropTable("dbo.TblLiqConceptos");
			DropTable("dbo.TblGruposUGPP");
			DropTable("dbo.TblConceptoEmpleado");
			DropTable("dbo.TblConceptosNom");
			DropTable("dbo.TblLiquidacion");
			DropTable("dbo.TblDeducciones");
			DropTable("dbo.TblCalendarioNom");
			DropTable("dbo.TblNetos");
			DropTable("dbo.TblVinculados");
			DropTable("dbo.TblParametrosComisiones");
			DropTable("dbo.TblOportunidadesPresupuesto");
			DropTable("dbo.TblOportunidadesEdades");
			DropTable("dbo.TblResultados");
			DropTable("dbo.TblCrmParametro2");
			DropTable("dbo.TblCrmParametro1");
			DropTable("dbo.TblEstacionesLic");
			DropTable("dbo.TblAplicativos");
			DropTable("dbo.TblAplicativosActualizacion");
			DropTable("dbo.TblVersiones");
			DropTable("dbo.TblReferenciasTercero");
			DropTable("dbo.TblReferenciaMarca");
			DropTable("dbo.TblReferenciaLinea");
			DropTable("dbo.TblUsuariosXPerfil");
			DropTable("dbo.TblUsuariosMesas");
			DropTable("dbo.TblUsuariosCaja");
			DropTable("dbo.TblOpcXPerfil");
			DropTable("dbo.TblOpciones");
			DropTable("dbo.TblOpcXUsuario");
			DropTable("dbo.TblHistoricoClics");
			DropTable("dbo.TblCitas");
			DropTable("dbo.TblUsuarios");
			DropTable("dbo.TblEncTipoEncuestas");
			DropTable("dbo.TblEncuestas");
			DropTable("dbo.TblEncDetalle");
			DropTable("dbo.TblEncCabeza");
			DropTable("dbo.TblReferencias");
			DropTable("dbo.TblPrioridadesEventos");
			DropTable("dbo.TblNivelEvento");
			DropTable("dbo.TblTiposEvento");
			DropTable("dbo.TblEstadosXTipoEvento");
			DropTable("dbo.TblEstado");
			DropTable("dbo.TblDetalleEventos");
			DropTable("dbo.TblEventos");
			DropTable("dbo.TblCausas");
			DropTable("dbo.TblOportunidades");
			DropTable("dbo.TblFuentes");
			DropTable("dbo.TblOportunidadesEntradas");
			DropTable("dbo.TblVendedores");
			DropTable("dbo.TblSaldosBancos");
			DropTable("dbo.TblTransaccionUsuario");
			DropTable("dbo.TblTransaccionesRestriccion");
			DropTable("dbo.TblTransaccionesCaja");
			DropTable("dbo.TblSaldoPedidos");
			DropTable("dbo.TblDocParametro1");
			DropTable("dbo.TblRecaudos");
			DropTable("dbo.TblParametrosContabilidadAdm");
			DropTable("dbo.TblFormatosTransaccion");
			DropTable("dbo.TblTransacciones");
			DropTable("dbo.TblRetRegimen");
			DropTable("dbo.TblVariables");
			DropTable("dbo.TblVariablesDetalle");
			DropTable("dbo.TblSucursales");
			DropTable("dbo.TblPresentacion");
			DropTable("dbo.TblFisicoTmp");
			DropTable("dbo.TblLotes");
			DropTable("dbo.TblDetalleListaChequeo");
			DropTable("dbo.TblDetalleDocumentos");
			DropTable("dbo.TblSubCCosto");
			DropTable("dbo.TblConceptosPago");
			DropTable("dbo.TblDetallePagos");
			DropTable("dbo.TblPlanContableNIIF");
			DropTable("dbo.TblDetalleDocumentosGastos");
			DropTable("dbo.TblPlanContablePCGA");
			DropTable("dbo.TblPresupuesto");
			DropTable("dbo.TblTiposCorreo");
			DropTable("dbo.TblParametrosCorreo");
			DropTable("dbo.TblEmpresasCamposFormato");
			DropTable("dbo.TblEmpresas");
			DropTable("dbo.TblFisico");
			DropTable("dbo.TblComprobantes");
			DropTable("dbo.TblConDocumentos");
			DropTable("dbo.TblCalendarioAdm");
			DropTable("dbo.TblDocPagos");
			DropTable("dbo.TblForPagos");
			DropTable("dbo.TblFormasdePago");
			DropTable("dbo.TblBancos");
			DropTable("dbo.TblClases");
			DropTable("dbo.TblProductos");
			DropTable("dbo.TblMaximoMinimo");
			DropTable("dbo.TblUbicaciones");
			DropTable("dbo.TblGrupoActivos");
			DropTable("dbo.TblActParametro1");
			DropTable("dbo.TblConActivos");
			DropTable("dbo.TblConDetalleDocumentos");
			DropTable("dbo.TblCCosto");
			DropTable("dbo.TblEmpleados");
			DropTable("dbo.TblEmpleadoProfesion");
			DropTable("dbo.TblEducacion");
			DropTable("dbo.TblProfesiones");
			DropTable("dbo.TblCargoProfesion");
			DropTable("dbo.TblCargos");
			DropTable("dbo.TblContactosCargo");
			DropTable("dbo.TblContactos");
			DropTable("dbo.TblCiudades");
			DropTable("dbo.TblBodegas");
			DropTable("dbo.TblDocumentos");
			DropTable("dbo.TblLocales");
			DropTable("dbo.TblAsambleas");
			DropTable("dbo.TblAsambleasDetalle");
			DropTable("dbo.TblAplicativosServidores");
			DropTable("dbo.TblTerceros");
			DropTable("dbo.TblActividadEcoTercero");
			DropTable("dbo.TblActividadEco");
			DropTable("dbo.TblAcciones");
			DropTable("dbo.QryFactor");
			DropTable("dbo.dtproperties");
			DropTable("dbo.DTblIntereses");
			DropTable("dbo.DSysAudit");
			DropTable("dbo.DblTransaccionTipoTercero");
			DropTable("dbo.DblTiposLiquidacionNom");
			DropTable("dbo.DblParametrosContabilidad");
			DropTable("dbo.cdr");
		}
	}
}
