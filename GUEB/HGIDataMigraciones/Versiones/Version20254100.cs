using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGIDataMigraciones.Migracion;

namespace HGIDataMigraciones
{
    public class Version20254100
    {

        /// <summary>
        /// Script versión 2025.4
        /// Código Versión: 20254100
        /// </summary>
        /// <returns></returns>
        public static string GetScript_20254100(ObjAutenticacion auth)
        {
            string sql = @"
				/**************************************** VERSIÓN 2025.4 ****************************************/

                /*Se Inahiblitan todos los trigger de la tabla*/
                ALTER TABLE TblEmpresas DISABLE TRIGGER ALL;"

               + GestionPermisos.PermisosHappgiPos(auth)

               + @"/*Se Habilitan todos los trigger de la tabla*/
                ALTER TABLE TblEmpresas ENABLE TRIGGER ALL;


                /**************************************** TABLA PARA GESTIÓN OUTBOX ****************************************/
                IF not exists
                (SELECT * FROM INFORMATION_SCHEMA.TABLES
                WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'TblOutBox')
                    BEGIN
		                CREATE TABLE TblOutBox(
		                IdSeguridad Uniqueidentifier NOT NULL,
		                DatFechaRegistro DateTime NOT NULL,
		                StrOrigen Varchar(50) NOT NULL,	
		                IntTipoEvento smallint NOT NULL,
		                StrTabla Varchar(100) NOT NULL,
		                IntNivelTabla smallint NOT NULL,
		                IdSeguridadRegistro Uniqueidentifier NOT NULL,
		                StrDatosTabla varchar(max) NULL,	
		                DatFechaSync datetime NULL,
		                StrLog Varchar(max) NULL,
		                IntEstadoRegistro smallint NOT NULL,
		                CONSTRAINT [PK_TblOutBox] PRIMARY KEY CLUSTERED 
		                ([IdSeguridad] ASC	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
                END";


            /********** CASO 809215 - Nueva Tabla TblBalanzaCOM  **********/




            return sql;
        }

    }
}
