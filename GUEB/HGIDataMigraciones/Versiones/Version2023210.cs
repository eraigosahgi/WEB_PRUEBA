using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIDataMigraciones
{
	public class Version2023210
	{
		/// <summary>
		/// Script versión 2023.2
		/// /// Código Versión: 2023210
		/// </summary>
		/// <returns></returns>
		public static string GetScript_2023210()
		{
			string sql = @"
				/**************************************** VERSIÓN 2023.2 ****************************************/

				/********** CASO 694408 - Nuevos Campos **********/				
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntCreaMaestroPV' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntCreaMaestroPV bit NOT NULL DEFAULT(0);
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntCreaMaestroDoc' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntCreaMaestroDoc bit NOT NULL DEFAULT(0);
				END
				

				/********** CASO 680084 - Nuevos Campos **********/				
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntAlertaDiferenciaPrecio' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntAlertaDiferenciaPrecio smallint NOT NULL DEFAULT(0);	
				END

				/********** CASO 685990 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntDependenciaTerceroAux' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntDependenciaTerceroAux smallint NOT NULL DEFAULT(0);
				END	
				
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntDependenciaAux' AND TABLE_NAME = 'TblDocumentos')
				BEGIN
					ALTER TABLE TblDocumentos
					ADD IntDependenciaAux varchar(50) NOT NULL DEFAULT('0');
				END
				

				/********** CASO 689851 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntVendedorPorCaja' AND TABLE_NAME = 'TblTransacciones')
				BEGIN
					ALTER TABLE TblTransacciones
					ADD IntVendedorPorCaja bit NOT NULL DEFAULT(0);
				END				


				/********** CASO 686555 - Nuevos Campos **********/
				/*Se eliminan claves primarias y relaciones en ambas tablas*/

				ALTER TABLE TblDetalleInformes
				DROP CONSTRAINT FK_TblDetalleInformes_TblInformes, PK_TblDetalleInformes;

				ALTER TABLE TblInformes
				DROP CONSTRAINT PK_TblInformes;

				/*Se crea campo IntEmpresa en ambas tablas*/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntEmpresa' AND TABLE_NAME = 'TblInformes')
				BEGIN
					ALTER TABLE TblInformes
					ADD IntEmpresa smallint NOT NULL DEFAULT(1);
				END	
				
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntEmpresa' AND TABLE_NAME = 'TblDetalleInformes')
				BEGIN
					ALTER TABLE TblDetalleInformes
					ADD IntEmpresa smallint NOT NULL DEFAULT(1);
				END				

				/*Se añaden claves primarias en ambas tablas*/
				ALTER TABLE TblInformes
				ADD CONSTRAINT PK_TblInformes PRIMARY KEY (IntEmpresa, IntIdInforme);

				ALTER TABLE TblDetalleInformes
				ADD CONSTRAINT PK_TblDetalleInformes PRIMARY KEY (IntEmpresa, IntInforme, StrLinea);

				/*Se crea relación en TblDetalleInformes*/
				ALTER TABLE TblDetalleInformes  WITH CHECK ADD  CONSTRAINT FK_TblDetalleInformes_TblInformes FOREIGN KEY(IntEmpresa, IntInforme)
				REFERENCES TblInformes (IntEmpresa, IntIdInforme)
				ON UPDATE CASCADE
				ON DELETE CASCADE


				/********** CASO 691434 - Nueva Tabla **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.TABLES
				WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'TblFisicoFecha')
				BEGIN
					CREATE TABLE TblFisicoFecha(
						IntEmpresa smallint NOT NULL,
						IntAno smallint NOT NULL,
						IntPeriodo smallint NOT NULL,
						IntBodega varchar(50) NOT NULL,
						StrProducto varchar(50) NOT NULL,
						StrLote varchar(50) NOT NULL,
						StrTalla varchar(50) NOT NULL,
						StrColor varchar(50) NOT NULL,
						StrUbicacion varchar(50) NOT NULL,
						DatFecha date NOT NULL,
						IntFisico numeric(17, 5) NOT NULL,
						IntEntradas numeric(17, 5) NOT NULL,
						IntSalidas numeric(17, 5) NOT NULL,
						IntCantidad numeric(17, 5) NOT NULL,
						IntInicial numeric(17, 5) NOT NULL,
						IntImprimir bit NOT NULL,
						StrObservaciones varchar(150) NULL,
						IdSeguridad uniqueidentifier NOT NULL,
					 CONSTRAINT PK_TblFisicoFecha PRIMARY KEY CLUSTERED (
						IntEmpresa ASC,
						IntAno ASC,
						IntPeriodo ASC,
						IntBodega ASC,
						StrProducto ASC,
						StrLote ASC,
						StrTalla ASC,
						StrColor ASC,
						StrUbicacion ASC,
						DatFecha ASC
					)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
					) ON [PRIMARY]

					ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_IntEmpresa  DEFAULT ((0)) FOR IntEmpresa
					ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_IntAno  DEFAULT ((0)) FOR IntAno
					ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_IntPeriodo  DEFAULT ((0)) FOR IntPeriodo
					ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_IntBodega  DEFAULT ('0') FOR IntBodega
					ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_StrLote  DEFAULT ('0') FOR StrLote
					ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_StrTalla  DEFAULT ('0') FOR StrTalla
					ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_StrColor  DEFAULT ('0') FOR StrColor
					ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_StrUbicacion  DEFAULT ((0)) FOR StrUbicacion
					ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_DatFecha  DEFAULT (getdate()) FOR DatFecha
					ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_IntFisico  DEFAULT ((0)) FOR IntFisico
					ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_IntEntradas  DEFAULT ((0)) FOR IntEntradas
					ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_IntSalidas  DEFAULT ((0)) FOR IntSalidas
					ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_IntCantidad  DEFAULT ((0)) FOR IntCantidad
					ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_IntInicial  DEFAULT ((0)) FOR IntInicial
					ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_IntImprimir  DEFAULT ((0)) FOR IntImprimir
					ALTER TABLE TblFisicoFecha ADD  CONSTRAINT DF_TblFisicoFecha_IdSeguridad  DEFAULT (newid()) FOR IdSeguridad
					ALTER TABLE TblFisicoFecha  WITH CHECK ADD  CONSTRAINT FK_TblFisicoFecha_TblBodegas FOREIGN KEY(IntBodega)

					REFERENCES TblBodegas (IntIdBodega)
					ON UPDATE CASCADE
					ON DELETE CASCADE

					ALTER TABLE TblFisicoFecha CHECK CONSTRAINT FK_TblFisicoFecha_TblBodegas

					ALTER TABLE TblFisicoFecha  WITH CHECK ADD  CONSTRAINT FK_TblFisicoFecha_TblCalendarioAdm FOREIGN KEY(IntAno, IntPeriodo)
					REFERENCES TblCalendarioAdm (IntAno, IntPeriodo)
					ON UPDATE CASCADE
					ON DELETE CASCADE

					ALTER TABLE TblFisicoFecha CHECK CONSTRAINT FK_TblFisicoFecha_TblCalendarioAdm

					ALTER TABLE TblFisicoFecha  WITH CHECK ADD  CONSTRAINT FK_TblFisicoFecha_TblEmpresas FOREIGN KEY(IntEmpresa)
					REFERENCES TblEmpresas (IntIdEmpresa)
					ON UPDATE CASCADE
					ON DELETE CASCADE

					ALTER TABLE TblFisicoFecha CHECK CONSTRAINT FK_TblFisicoFecha_TblEmpresas

					ALTER TABLE TblFisicoFecha  WITH CHECK ADD  CONSTRAINT FK_TblFisicoFecha_TblLotes FOREIGN KEY(StrProducto, StrLote, StrTalla, StrColor)
					REFERENCES TblLotes (StrProducto, StrLote, StrTalla, StrColor)
					ON UPDATE CASCADE
					ON DELETE CASCADE

					ALTER TABLE TblFisicoFecha CHECK CONSTRAINT FK_TblFisicoFecha_TblLotes

					ALTER TABLE TblFisicoFecha  WITH CHECK ADD  CONSTRAINT FK_TblFisicoFecha_TblProductos FOREIGN KEY(StrProducto)
					REFERENCES TblProductos (StrIdProducto)
					ON UPDATE CASCADE
					ON DELETE CASCADE

					ALTER TABLE TblFisicoFecha CHECK CONSTRAINT FK_TblFisicoFecha_TblProductos
				END

				/********** CASO 689851 - Nueva Tabla **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.TABLES
				WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'TblVendedoresCaja')
				BEGIN
					CREATE TABLE TblVendedoresCaja(
						StrIdCaja varchar(50) NOT NULL,
						StrIdVendedor varchar(50) NOT NULL,
						IdSeguridad uniqueidentifier NOT NULL,
					 CONSTRAINT PK_TblVendedoresCaja PRIMARY KEY CLUSTERED 
					(
						StrIdCaja ASC,
						StrIdVendedor ASC
					)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
					) ON [PRIMARY]

					ALTER TABLE TblVendedoresCaja ADD  DEFAULT ('') FOR StrIdCaja
					ALTER TABLE TblVendedoresCaja ADD  DEFAULT ('') FOR StrIdVendedor
					ALTER TABLE TblVendedoresCaja ADD  DEFAULT (newid()) FOR IdSeguridad
					ALTER TABLE TblVendedoresCaja  WITH CHECK ADD  CONSTRAINT FK_TblVendedoresCaja_TblVendedores FOREIGN KEY(StrIdVendedor)
					REFERENCES TblVendedores (StrIdVendedor)
					ALTER TABLE TblVendedoresCaja CHECK CONSTRAINT FK_TblVendedoresCaja_TblVendedores
				END

				/********** CASO 693477 - Nuevos Campos **********/				
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrDetalle' AND TABLE_NAME = 'TblFacturaSerie')
				BEGIN
					ALTER TABLE TblFacturaSerie
					ADD StrDetalle varchar(500) NULL;
				END

				/********** CASO 699756 - Nuevos Campos **********/				
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrVendedorExterno' AND TABLE_NAME = 'TblReferenciasTercero')
				BEGIN
					ALTER TABLE TblReferenciasTercero
					ADD StrVendedorExterno varchar(50) NOT NULL DEFAULT('0');
				END

				/********** CASO 706178 - Nuevos Campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntValor27' AND TABLE_NAME = 'TblMMDatos')
				BEGIN
					ALTER TABLE TblMMDatos
					ADD IntValor27 numeric(17, 0) NULL DEFAULT(0);
				END	
				
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntValor28' AND TABLE_NAME = 'TblMMDatos')
				BEGIN
					ALTER TABLE TblMMDatos
					ADD IntValor28 numeric(17, 0) NULL DEFAULT(0);
				END				
								
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntValor29' AND TABLE_NAME = 'TblMMDatos')
				BEGIN
					ALTER TABLE TblMMDatos
					ADD IntValor29 numeric(17, 0) NULL DEFAULT(0);
				END
				
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntValor30' AND TABLE_NAME = 'TblMMDatos')
				BEGIN
					ALTER TABLE TblMMDatos
					ADD IntValor30 numeric(17, 0) NULL DEFAULT(0);
				END
				
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntValor31' AND TABLE_NAME = 'TblMMDatos')
				BEGIN
					ALTER TABLE TblMMDatos
					ADD IntValor31 numeric(17, 0) NULL DEFAULT(0);
				END
				
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntValor32' AND TABLE_NAME = 'TblMMDatos')
				BEGIN
					ALTER TABLE TblMMDatos
					ADD IntValor32 numeric(17, 0) NULL DEFAULT(0);
				END
				
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntValor33' AND TABLE_NAME = 'TblMMDatos')
				BEGIN
					ALTER TABLE TblMMDatos
					ADD IntValor33 numeric(17, 0) NULL DEFAULT(0);
				END
				
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntValor33' AND TABLE_NAME = 'TblMMDatos')
				BEGIN
					ALTER TABLE TblMMDatos
					ADD IntValor34 numeric(17, 0) NULL DEFAULT(0);
				END
				

				/********** CASO 699756 - Nuevos Campos **********/		
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrVendedorExterno' AND TABLE_NAME = 'TblNovedadesDocumentos')
				BEGIN
					ALTER TABLE TblNovedadesDocumentos
					ADD StrVendedorExterno varchar(50) NOT NULL DEFAULT('0');
				END

				/********** CASO 682910 - Nuevo Campo **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntSeguridadContraseñas' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntSeguridadContraseñas bit NOT NULL DEFAULT(0);
				END

				/********** CASO 699756 - Valor Defecto 0 - NOT NULL **********/
				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblReferenciasTercero DISABLE TRIGGER ALL;

				/*Se actualiza valor de columna*/
				UPDATE TblReferenciasTercero
				SET IntDocumento = 0
				WHERE IntDocumento = NULL;

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblReferenciasTercero ENABLE TRIGGER ALL;

				IF EXISTS(SELECT sys.objects.name,*
				FROM sys.stats inner join sys.objects on sys.stats.object_id = sys.objects.object_id
				WHERE sys.stats.name = ('IntDocumento') and sys.objects.name='TblReferenciasTercero')
				BEGIN
					Drop statistics TblReferenciasTercero.IntDocumento
				END;

				/*Se modifica columna - restricción NOT NULL*/
				ALTER TABLE TblReferenciasTercero
				ALTER COLUMN IntDocumento int NOT NULL;


				/********** CASO 682910 - Nueva Tabla **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.TABLES
				WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'TblParametrosContraseña')
				BEGIN
					CREATE TABLE TblParametrosContraseña(
						IntIdEmpresa smallint NOT NULL,
						IntRequisitoComplejidad bit NOT NULL,
						IntMayuscula bit NOT NULL,
						IntNumero bit NOT NULL,
						IntCaracterEspecial bit NOT NULL,
						IntVigencia bit NOT NULL,
						IntDiasVigencia smallint NOT NULL,
						IntAlertaVigencia bit NOT NULL,
						IntDiasAlerta smallint NOT NULL,
						IntHistorial bit NOT NULL,
						IntNumeroContraseñas smallint NOT NULL,
						IntLongitud bit NOT NULL,
						IntCantidadLogitud smallint NOT NULL,
						IdSeguridad uniqueidentifier NOT NULL,
					 CONSTRAINT PK_TblParametrosContraseña PRIMARY KEY CLUSTERED 
					(
						[IntIdEmpresa] ASC
					)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
					) ON [PRIMARY]

					ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntIdEmpresa  DEFAULT ((1)) FOR IntIdEmpresa
					ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntRequisitoComplejidad  DEFAULT ((0)) FOR IntRequisitoComplejidad
					ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntMayuscula  DEFAULT ((0)) FOR IntMayuscula
					ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntNumero  DEFAULT ((0)) FOR IntNumero
					ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntCaracterEspecial  DEFAULT ((0)) FOR IntCaracterEspecial
					ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntVigencia  DEFAULT ((0)) FOR IntVigencia
					ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntDiasVigencia  DEFAULT ((1)) FOR IntDiasVigencia
					ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntAlertaVigencia  DEFAULT ((0)) FOR IntAlertaVigencia
					ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntDiasAlerta  DEFAULT ((1)) FOR IntDiasAlerta
					ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntHistorial  DEFAULT ((0)) FOR IntHistorial
					ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntNumeroContraseñas  DEFAULT ((1)) FOR IntNumeroContraseñas
					ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntLongitud  DEFAULT ((0)) FOR IntLongitud
					ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IntCantidadLogitud  DEFAULT ((3)) FOR IntCantidadLogitud
					ALTER TABLE TblParametrosContraseña ADD  CONSTRAINT DF_TblParametrosContraseña_IdSeguridad  DEFAULT (newid()) FOR IdSeguridad

					ALTER TABLE TblParametrosContraseña WITH CHECK ADD  CONSTRAINT FK_TblParametrosContraseña_TblEmpresas FOREIGN KEY(IntIdEmpresa)
					REFERENCES TblEmpresas (IntIdEmpresa)

					ALTER TABLE TblParametrosContraseña CHECK CONSTRAINT FK_TblParametrosContraseña_TblEmpresas
				END

				/********** CASO 682910 - Nueva Tabla **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.TABLES
				WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'TblUsuariosContraseñas')
				BEGIN
					CREATE TABLE TblUsuariosContraseñas(
						StrUsuario varchar(50) NOT NULL,
						StrClave varchar(50) NOT NULL,
						DatFechaCreacion datetime NOT NULL,
						IdSeguridad uniqueidentifier NOT NULL,
					 CONSTRAINT PK_TblUsuariosContraseñas PRIMARY KEY CLUSTERED 
					(
						StrUsuario ASC,
						StrClave ASC,
						DatFechaCreacion ASC
					)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
					) ON [PRIMARY]

					ALTER TABLE TblUsuariosContraseñas ADD  DEFAULT (getdate()) FOR DatFechaCreacion
					ALTER TABLE TblUsuariosContraseñas ADD  DEFAULT (newid()) FOR IdSeguridad

					ALTER TABLE TblUsuariosContraseñas  WITH CHECK ADD  CONSTRAINT FK_TblUsuariosContraseñas_TblUsuarios FOREIGN KEY(StrUsuario)
					REFERENCES TblUsuarios (StrIdUsuario)

					ALTER TABLE TblUsuariosContraseñas CHECK CONSTRAINT FK_TblUsuariosContraseñas_TblUsuarios
				END

				/********** CASO 705127 - Nuevos campos **********/
				/*Se eliminan claves primarias y relaciones en ambas tablas*/
				ALTER TABLE TblPresupuesto
				DROP CONSTRAINT FK_TblPresupuesto_TblEmpresas, PK_TblPresupuesto;

				/*Se crea campo IntEmpresa en ambas tablas*/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrCuentaNiif' AND TABLE_NAME = 'TblPresupuesto')
				BEGIN
					ALTER TABLE TblPresupuesto
					ADD StrCuentaNiif varchar(50) NOT NULL DEFAULT('0');
				END

				/*Se añaden claves primarias en ambas tablas*/
				ALTER TABLE TblPresupuesto
				ADD CONSTRAINT PK_TblPresupuesto PRIMARY KEY (IntEmpresa, IntAno, StrCuenta, StrSucursal, StrCCosto, StrSubCCosto, StrCuentaNiif);

				/*Se crean relaciones en TblPresupuesto*/
				ALTER TABLE TblPresupuesto  WITH CHECK ADD CONSTRAINT FK_TblPresupuesto_TblEmpresas FOREIGN KEY(IntEmpresa)
				REFERENCES TblEmpresas (IntIdEmpresa)
				ON UPDATE CASCADE
				ON DELETE CASCADE

				IF OBJECT_ID('FK_TblPresupuesto_TblPlanContableNiif', 'C') IS NOT NULL
					ALTER TABLE TblPresupuesto WITH CHECK ADD CONSTRAINT FK_TblPresupuesto_TblPlanContableNiif FOREIGN KEY(IntEmpresa, StrCuentaNiif)
					REFERENCES TblPlanContableNIIF (IntEmpresa, StrIdCuenta)
					ON UPDATE CASCADE
					ON DELETE CASCADE

				/*Se eliminan claves primarias y relaciones en ambas tablas*/
				IF OBJECT_ID('PK_TblPresupuestoCon', 'C') IS NOT NULL
					ALTER TABLE TblPresupuestoCon DROP CONSTRAINT PK_TblPresupuestoCon;

				/*Se crea campo IntEmpresa en ambas tablas*/				
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrCuentaNiif' AND TABLE_NAME = 'TblPresupuestoCon')
				BEGIN
					ALTER TABLE TblPresupuestoCon
					ADD StrCuentaNiif varchar(50) NOT NULL DEFAULT('0');
				END

				/*Se añaden claves primarias en ambas tablas*/
				IF OBJECT_ID('PK_TblPresupuestoCon', 'C') IS NOT NULL
					ALTER TABLE TblPresupuestoCon
					ADD CONSTRAINT PK_TblPresupuestoCon PRIMARY KEY (IntEmpresa, IntAno, IntPeriodo, StrCuenta, StrSucursal, StrCCosto, StrSubCCosto, StrCuentaNiif);


				/********** CASO 711730 - Nuevos campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrTerTipoIdDef' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD StrTerTipoIdDef varchar(2) NOT NULL DEFAULT('NI');
				END
				
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrTerDireccionDef' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD StrTerDireccionDef varchar(80) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrTerTelefonoDef' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD StrTerTelefonoDef varchar(50) NULL;
				END

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrTerCodPostalDef' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD StrTerCodPostalDef varchar(80) NULL;
				END				


				/********** CASO 706178 - Actualización campo **********/

				/*Se inhabilitan todos los trigger de la tabla*/
				ALTER TABLE TblMMFormatosValor DISABLE TRIGGER ALL;

				UPDATE TblMMFormatosValor
				SET StrCodigo = 'pabop'
				WHERE IntValor = 20

				UPDATE TblMMFormatosValor
				SET StrCodigo = 'vapo'
				WHERE IntValor = 21

				UPDATE TblMMFormatosValor
				SET StrCodigo = 'vaex'
				WHERE IntValor = 22

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblMMFormatosValor ENABLE TRIGGER ALL;

				/*Se inhabilitan todos los trigger de la tabla*/
				ALTER TABLE TblMMFormatos DISABLE TRIGGER ALL;

				UPDATE TblMMFormatos
				SET IntVersion = 4
				WHERE StrIdFormato = 2276

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblMMFormatos ENABLE TRIGGER ALL;


				/********** CASO 713213 - Ajuste Permiso **********/

				ALTER TABLE Tblopciones DISABLE TRIGGER ALL;

				UPDATE Tblopciones
				SET OpcionPadre = '23101'
				WHERE IdOpcion = '23199'

				UPDATE Tblopciones
				SET StrClaseCss = null
				WHERE IdOpcion = '231991'

				UPDATE Tblopciones
				SET OpcionPadre = '23199'
				WHERE IdOpcion = '23199101'


				/********** CASO 712269 - Permiso Reportes **********/
				ALTER TABLE Tblopciones DISABLE TRIGGER ALL;

				UPDATE Tblopciones
				SET OpcionPadre = '23101'
				WHERE IdOpcion = '23199'


				UPDATE Tblopciones
				SET StrClaseCss = null
				WHERE IdOpcion = '231991'


				UPDATE Tblopciones
				SET OpcionPadre = '23199'
				WHERE IdOpcion = '23199101'


				IF  not exists (Select * from TblOpciones where IdOpcion = '23500')
				BEGIN
					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (23,	'23500',	'Reportes',	'Ppal',	1,	'Reportes',	'23',	0,	0,	1,	0,	NULL,	'icon-primitive-dot',	0,	NEWID())

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (23,	'235001',	'Reportes',	'Ppal',	1,	'Reportes',	'23500',	0,	0,	1,	0,	NULL,	'icon-primitive-dot',	0,	NEWID())

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (23,	'2350011',	'Consulta Reportes',	'Ppal',	1,	'Reportes',	'235001',	0,	0,	1,	0,	'Reportes',	'icon-file-spreadsheet',	0,	NEWID() )

					
					IF  exists (Select * from TblPerfiles where IdPerfil = '01')
					BEGIN
						/*PERMISOS POR PERFIL*/
						INSERT INTO TblOpcXPerfil (Aplicacion,Opcion,Perfil,Activado,Editar,Ingresar,Eliminar,Anular,Imprimir,Gestion,Servicios,IdSeguridad)
						VALUES (23,'23500','01',1,1,1,1,1,1,1,0,NEWID())

						INSERT INTO TblOpcXPerfil (Aplicacion,Opcion,Perfil,Activado,Editar,Ingresar,Eliminar,Anular,Imprimir,Gestion,Servicios,IdSeguridad)
						VALUES (23,'235001','01',1,1,1,1,1,1,1,0,NEWID())

						INSERT INTO TblOpcXPerfil (Aplicacion,Opcion,Perfil,Activado,Editar,Ingresar,Eliminar,Anular,Imprimir,Gestion,Servicios,IdSeguridad)
						VALUES (23,'2350011','01',1,1,1,1,1,1,1,0,NEWID())						
					END
	
				END
				ELSE 
				BEGIN
					UPDATE TblOpciones
					SET StrClaseCss = 'icon-primitive-dot'
					WHERE IdOpcion = '23500' or IdOpcion = '235001'


					UPDATE TblOpciones
					SET StrClaseCss = 'icon-file-spreadsheet', StrUrl = 'Reportes'
					WHERE IdOpcion = '2350011'
					
				END
				
				/********** CASO 686555 - Campo Nuevo y cambio primaria **********/
				/*TmpInforme*/
				/*Se elimina clave primaria*/
				ALTER TABLE TmpInforme
				DROP CONSTRAINT PK_TmpInforme;

				/*Se crea campo IntEmpresa*/				
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntEmpresa' AND TABLE_NAME = 'TmpInforme')
				BEGIN
					ALTER TABLE TmpInforme
					ADD IntEmpresa smallint NOT NULL DEFAULT(1);
				END	

				/*Se añade clave primaria en tabla*/
				ALTER TABLE TmpInforme
				ADD CONSTRAINT PK_TmpInforme PRIMARY KEY (IdInforme,Fecha,Linea,usuario,Sucursal,CCosto,SubCCosto,Ci,IntEmpresa);

				/*TmpInforme1*/
				/*Se elimina clave primaria*/
				ALTER TABLE TmpInforme1
				DROP CONSTRAINT PK_TmpInforme1;

				/*Se crea campo IntEmpresa*/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntEmpresa' AND TABLE_NAME = 'TmpInforme1')
				BEGIN
					ALTER TABLE TmpInforme1
					ADD IntEmpresa smallint NOT NULL DEFAULT(1);
				END	

				/*Se añade clave primaria en tabla*/
				ALTER TABLE TmpInforme1
				ADD CONSTRAINT PK_TmpInforme1 PRIMARY KEY (IdInforme,Fecha,Linea,usuario,Sucursal,CCosto,SubCCosto,Tipo,IntEmpresa);

				/*TmpInforme2*/
				/*Se elimina clave primaria*/
				ALTER TABLE TmpInforme2
				DROP CONSTRAINT PK_TmpInforme2;

				/*Se crea campo IntEmpresa*/				
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntEmpresa' AND TABLE_NAME = 'TmpInforme2')
				BEGIN
					ALTER TABLE TmpInforme2
					ADD IntEmpresa smallint NOT NULL DEFAULT(1);
				END	

				/*Se añade clave primaria en tabla*/
				ALTER TABLE TmpInforme2
				ADD CONSTRAINT PK_TmpInforme2 PRIMARY KEY (IdInforme,Fecha,Linea,usuario,Sucursal,CCosto,SubCCosto,Tipo,IntEmpresa);

				UPDATE TblRegistro SET IntVersionBd = '2023210'				
				";

			return sql;
		}

		/// <summary>
		/// Script versión 2023.2 Rev1
		/// Código Versión: 2023211
		/// </summary>
		/// <returns></returns>
		public static string GetScript_2023211()
		{
			string sql = @"
			  BEGIN TRY
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					DELETE FROM TblOpciones where IdOpcion = '2350012'						

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;
				END TRY
				BEGIN CATCH
				END CATCH


				/********** CASO 686555 - Campo Nuevo y cambio primaria **********/
				ALTER TABLE TblReferenciasTercero
				DROP CONSTRAINT PK_TblReferenciasTercero;

				ALTER TABLE TblReferenciasTercero
				ADD CONSTRAINT PK_TblReferenciasTercero PRIMARY KEY (IntEmpresa, StrReferencia, StrTercero, DatFechaI, StrVendedor, StrProducto);				

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblReferenciasTercero DISABLE TRIGGER ALL;

				/*Se actualiza valor de columna*/
				UPDATE TblReferenciasTercero
				SET IntDocumento = 0
				WHERE IntDocumento = NULL;

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblReferenciasTercero ENABLE TRIGGER ALL;


				/********** CASO 714167 - Cambio tipo dato **********/
				IF EXISTS ( SELECT sys.objects.name,*
					FROM sys.stats inner join sys.objects on sys.stats.object_id = sys.objects.object_id
					WHERE sys.stats.name = ('IntPorcentajeProduccion') and sys.objects.name='TblProductos')
					BEGIN
						Drop statistics TblProductos.IntPorcentajeProduccion
				END;

				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntPorcentajeProduccion' AND TABLE_NAME = 'TblProductos')
				BEGIN
					ALTER TABLE TblProductos
				ALTER COLUMN IntPorcentajeProduccion numeric(17,5) NOT NULL;
				END

				UPDATE TblRegistro SET IntVersionBd = '2023211'				
				";

			return sql;
		}


		/// <summary>
		/// Script versión 2023.2 Rev3
		/// Código Versión: 2023213
		/// </summary>
		/// <returns></returns>
		public static string GetScript_2023213()
		{
			string sql = @"
				/********** Nuevos campos **********/
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'StrTerMailDef' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD StrTerMailDef varchar(200) NULL;
				END
				
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntTerDireccionDef' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntTerDireccionDef bit NOT NULL default(0);
				END
				
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntTerTelefonoDef' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntTerTelefonoDef bit NOT NULL default(0);
				END
				
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntTerCodPostalDef' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntTerCodPostalDef bit NOT NULL default(0);
				END
				
				IF not exists
				(SELECT * FROM INFORMATION_SCHEMA.COLUMNS
				WHERE COLUMN_NAME = 'IntTerMailDef' AND TABLE_NAME = 'TblEmpresas')
				BEGIN
					ALTER TABLE TblEmpresas
					ADD IntTerMailDef bit NOT NULL default(0);
				END

				UPDATE TblRegistro SET IntVersionBd = '2023213'				
				";

			return sql;
		}


		/// <summary>
		/// Script versión 2023.2 Rev4
		/// Código Versión: 2023213
		/// </summary>
		/// <returns></returns>
		public static string GetScript_2023214()
		{
			string sql = @"
				UPDATE TblRegistro SET IntVersionBd = '2023214'				
				";

			return sql;
		}

		/// <summary>
		/// Script versión 2023.2 Rev5
		/// Código Versión: 2023215
		/// </summary>
		/// <returns></returns>
		public static string GetScript_2023215()
		{
			string sql = @"
				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

				/********** CASO 720528 - Auditoria Opciones **********/
				UPDATE Tblopciones
				SET IntHabAuditoria = 1
				WHERE IdOpcion IN ('10531', '20531', '30531', '40531', '106317', '106318')


				/********** CASO 720526 - Actualiza edición de permiso **********/
				UPDATE TblOpciones
				SET Edicion = -1
				WHERE Idopcion = '23101493'

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblOpciones ENABLE TRIGGER ALL;		
				";

			return sql;
		}

		/// <summary>
		/// Script versión 2023.2 Rev7
		/// Código Versión: 2023217
		/// </summary>
		/// <returns></returns>
		public static string GetScript_2023217()
		{
			string sql = @"
				/********** CASO 722761 - Actualización Campo **********/

				/*Se eliminan restricciones asociadas al campo*/
				BEGIN TRY  
					ALTER TABLE TblEmpleados DROP CONSTRAINT DF_TblEmpleados_IntHorasDia;
				END TRY  
				BEGIN CATCH  
				END CATCH	
				
				/*Se eliminan restricciones asociadas al campo*/
				BEGIN TRY  
					ALTER TABLE TblEmpleados DROP CONSTRAINT CK_HorasDia;
				END TRY  
				BEGIN CATCH  
				END CATCH				

				IF EXISTS(SELECT sys.objects.name,*
				FROM sys.stats inner join sys.objects on sys.stats.object_id = sys.objects.object_id
				WHERE sys.stats.name = ('IntHorasDia') and sys.objects.name='TblEmpleados')
				BEGIN
					Drop statistics TblEmpleados.IntHorasDia
				END;

				ALTER TABLE TblEmpleados
				ALTER COLUMN IntHorasDia numeric(17,5) NOT NULL;

				/*Se añaden restricciones asociadas al campo*/
				ALTER TABLE TblEmpleados
				ADD CONSTRAINT DF_TblEmpleados_IntHorasDia  DEFAULT (8) FOR IntHorasDia

				ALTER TABLE TblEmpleados  WITH CHECK
				ADD CONSTRAINT CK_HorasDia CHECK ((IntHorasDia>(0)))

				ALTER TABLE TblEmpleados
				CHECK CONSTRAINT CK_HorasDia


				/********** CASO 722761 - Nuevo Permiso HAPPGI**********/				
				IF  not exists (Select * from TblOpciones where IdOpcion = '2530117')
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					INSERT INTO TblOpciones (Aplicacion,IdOpcion,Descripcion,Menu,Edicion,control,OpcionPadre,IdImagen,Auditoria,IntActual,IntHabAuditoria,StrUrl,StrClaseCss,IntTipo,IdSeguridad)
					VALUES (25,	'2530117', 'Turnos', 'Ppal', -1, 'UAdmonTurno', '253011', 1, 0,	1, 0, 'Turnos',	'icon-calendar', 0, NEWID())

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;	
				END
				ELSE 
				BEGIN
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;

					UPDATE TblOpciones
					SET StrClaseCss = 'icon-calendar', StrUrl = 'Turnos'
					WHERE IdOpcion = '2530117'					
					
					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;			
				END

				/*Valida la existencia del perfil 01 - Administrador*/
				IF  exists (Select * from TblPerfiles where IdPerfil = '01')
				BEGIN
					/*Valida la existencia del permiso 2530117 en el perfil 01*/
					IF  not exists (Select * from TblOpcXPerfil where Opcion = '2530117' and Perfil = '01')
					BEGIN
						/*Se Inahiblitan todos los trigger de la tabla*/
						ALTER TABLE TblOpcXPerfil DISABLE TRIGGER ALL;

						/*PERMISOS POR PERFIL*/
						INSERT INTO TblOpcXPerfil (Aplicacion,Opcion,Perfil,Activado,Editar,Ingresar,Eliminar,Anular,Imprimir,Gestion,Servicios,IdSeguridad)
						VALUES (25,'2530117','01',1,1,1,1,1,1,1,0,NEWID())
						
						/*Se habilitan todos los trigger de la tabla*/
						ALTER TABLE TblOpcXPerfil ENABLE TRIGGER ALL;	
					END									
				END


				/********** CASO 722761 - Actualización Campo **********/
				/*Se eliminan restricciones asociadas al campo*/
				BEGIN TRY  
					ALTER TABLE TblCalendarioNom DROP CONSTRAINT DF_TblCalendarioNom_IntHoras;
				END TRY  
				BEGIN CATCH  
				END CATCH					
				
				IF EXISTS(SELECT sys.objects.name,*
				FROM sys.stats inner join sys.objects on sys.stats.object_id = sys.objects.object_id
				WHERE sys.stats.name = ('IntHoras') and sys.objects.name='TblCalendarioNom')
				BEGIN
					Drop statistics TblCalendarioNom.IntHoras
				END;

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblCalendarioNom DISABLE TRIGGER ALL;

				/*Se actualiza valor de columna*/
				UPDATE TblCalendarioNom
				SET IntHoras = 0
				WHERE IntHoras Is NULL;

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblCalendarioNom ENABLE TRIGGER ALL;

				ALTER TABLE TblCalendarioNom
				ALTER COLUMN IntHoras numeric(17,5) NOT NULL;

				/*Se añaden restricciones asociadas al campo*/
				IF OBJECT_ID('DF_TblCalendarioNom_IntHoras', 'C') IS NULL
					BEGIN
						ALTER TABLE TblCalendarioNom ADD  CONSTRAINT DF_TblCalendarioNom_IntHoras  DEFAULT ((0)) FOR IntHoras
					END				

				/********** CASO 722761 - Actualización Campo **********/
				/*Se eliminan restricciones asociadas al campo*/
				BEGIN TRY  
					ALTER TABLE TmpTemporal DROP CONSTRAINT DF_TmpTemporal_IntHorasDia;
				END TRY  
				BEGIN CATCH  
				END CATCH

				IF EXISTS(SELECT sys.objects.name,*
				FROM sys.stats inner join sys.objects on sys.stats.object_id = sys.objects.object_id
				WHERE sys.stats.name = ('IntHorasDia') and sys.objects.name='TmpTemporal')
				BEGIN
					Drop statistics TmpTemporal.IntHorasDia
				END;

				ALTER TABLE TmpTemporal
				ALTER COLUMN IntHorasDia numeric(17,5) NULL;

				/*Se añaden restricciones asociadas al campo*/
				IF OBJECT_ID('DF_TmpTemporal_IntHorasDia', 'C') IS NULL
					ALTER TABLE TmpTemporal ADD  CONSTRAINT DF_TmpTemporal_IntHorasDia  DEFAULT ((0)) FOR IntHorasDia

				";

			return sql;
		}

		/// <summary>
		/// Script versión 2023.2 Rev10
		/// Código Versión: 20232110
		/// </summary>
		/// <returns></returns>
		public static string GetScript_20232110()
		{
			string sql = @"
				/********** CASO 722761 - Actualización Campo **********/
				/*Se eliminan restricciones asociadas al campo*/
				BEGIN TRY  
					ALTER TABLE TmpTemporal DROP CONSTRAINT DF_TmpTemporal_IntHorasDia;
				END TRY  
				BEGIN CATCH  
				END CATCH

				IF EXISTS(SELECT sys.objects.name,*
				FROM sys.stats inner join sys.objects on sys.stats.object_id = sys.objects.object_id
				WHERE sys.stats.name = ('IntHorasDia') and sys.objects.name='TmpTemporal')
				BEGIN
					Drop statistics TmpTemporal.IntHorasDia
				END;

				ALTER TABLE TmpTemporal
				ALTER COLUMN IntHorasDia numeric(17,5) NULL;

				/*Se añaden restricciones asociadas al campo*/
				IF OBJECT_ID('DF_TmpTemporal_IntHorasDia', 'C') IS NULL
					ALTER TABLE TmpTemporal ADD  CONSTRAINT DF_TmpTemporal_IntHorasDia  DEFAULT ((0)) FOR IntHorasDia
				";

			return sql;
		}

	}
}
