using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIDataMigraciones
{
    public static class Migracion
    {
        /// <summary>
        /// Valida la version actual del cliente y hace las validaciones de los script para dejar al cliente en la ultima version
        /// </summary>
        /// <param name="authentication">ModeloAutenticacion</param>
        public static void ValidarCambios(string empresa_identificacion, string bd_servidor, string bd_nombre, string bd_usuario, string bd_clave, int app_codigo, int app_edicion_codigo, string app_usuario, int modo_control_serial = 0)
        {
            string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(bd_servidor, bd_nombre, 1, bd_usuario, bd_clave, 1, app_usuario);
            string codigo_version = Cl_FuncionesBD.GetCampoTablaString("TblRegistro", "IntVersionBd", string.Empty, conexion_sql);

            //Se asignan en true cuando dentro de una versión se requiera ejecutar algún qry o sp; se debe validar la lista de cada método (EjecutarQry - EjecutarSp) para saber si ya existe o no.
            bool ejecuta_vistas = false, ejecuta_procedimientos = false;

            if (string.IsNullOrWhiteSpace(codigo_version))
                throw new ApplicationException("No se pudo obtener la versión de la base de datos, por favor valide los datos de conexión.");

            int Version = Convert.ToInt32(codigo_version);

            //PROCESO VALIDACIÓN PARA CREACIÓN DE PERMISOS
            ObjAutenticacion auth = new ObjAutenticacion();
            auth.empresa_identificacion = empresa_identificacion;
            auth.bd_servidor = bd_servidor;
            auth.bd_nombre = bd_nombre;
            auth.bd_usuario = bd_usuario;
            auth.bd_clave = bd_clave;
            auth.app_codigo = app_codigo;
            auth.app_edicion_codigo = app_edicion_codigo;
            auth.app_usuario = app_usuario;
            auth.modo_control_serial = modo_control_serial;

            ProcesosGenerales.ValidarPermisos(auth);


            //Versión 2023.1 Rev1 (2023111)
            if (Version < 2023111)
            {
                string sql = Version2023110.GetScript_2023111();
                if (!string.IsNullOrEmpty(sql))
                {
                    EjcutarMigracion(empresa_identificacion, sql, "2023111", conexion_sql, Version);
                }
            }

            //Versión 2023.1 Rev2 (2023112)
            if (Version < 2023112)
            {
                string sql = Version2023110.GetScript_2023112();
                if (!string.IsNullOrEmpty(sql))
                {
                    EjcutarMigracion(empresa_identificacion, sql, "2023112", conexion_sql, Version);
                }
            }

            //Versión 2023.1 Rev6 (2023116)
            if (Version < 2023116)
            {
                string sql = Version2023110.GetScript_2023116();
                if (!string.IsNullOrEmpty(sql))
                {
                    EjcutarMigracion(empresa_identificacion, sql, "2023116", conexion_sql, Version);
                }
            }

            //Versión 2023.1 Rev7 (2023117)
            if (Version < 2023117)
            {
                string sql = Version2023110.GetScript_2023117();
                if (!string.IsNullOrEmpty(sql))
                {
                    EjcutarMigracion(empresa_identificacion, sql, "2023117", conexion_sql, Version);
                }
            }

            //Versión 2023.2 (2023210)
            if (Version < 2023210)
            {
                string sql = Version2023210.GetScript_2023210();
                if (!string.IsNullOrEmpty(sql))
                {
                    EjcutarMigracion(empresa_identificacion, sql, "2023210", conexion_sql, Version);
                }
            }

            //Versión 2023.2 Rev1(2023211)
            if (Version <= 2023211)
            {
                string sql = Version2023210.GetScript_2023211();
                if (!string.IsNullOrEmpty(sql))
                {
                    EjcutarMigracion(empresa_identificacion, sql, "2023211", conexion_sql, Version);
                }
            }

            //Versión 2023.2 Rev3(2023213)
            if (Version < 2023213)
            {
                string sql = Version2023210.GetScript_2023213();
                if (!string.IsNullOrEmpty(sql))
                {
                    EjcutarMigracion(empresa_identificacion, sql, "2023213", conexion_sql, Version);
                }
            }

            //Versión 2023.2 Rev4(2023214)
            if (Version < 2023214)
            {
                string sql = Version2023210.GetScript_2023214();
                if (!string.IsNullOrEmpty(sql))
                {
                    EjcutarMigracion(empresa_identificacion, sql, "2023214", conexion_sql, Version);
                }
            }

            //Versión 2023.2 Rev5(2023215)
            if (Version < 2023215)
            {
                string sql = Version2023210.GetScript_2023215();
                if (!string.IsNullOrEmpty(sql))
                {
                    EjcutarMigracion(empresa_identificacion, sql, "2023215", conexion_sql, Version);
                }
            }

            //Versión 2023.2 Rev6(2023216)
            if (Version < 2023216)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "2023216", conexion_sql, Version, false);
            }

            //Versión 2023.2 Rev7(2023217)
            if (Version < 2023217)
            {
                string sql = Version2023210.GetScript_2023217();
                if (!string.IsNullOrEmpty(sql))
                {
                    EjcutarMigracion(empresa_identificacion, sql, "2023217", conexion_sql, Version);
                }
            }

            //Versión 2023.2 Rev8(2023218)
            if (Version < 2023218)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "2023218", conexion_sql, Version, false);
            }

            //Versión 2023.2 Rev9(2023219)
            if (Version < 2023219)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "2023219", conexion_sql, Version, false);
            }

            //Versión 2023.2 Rev10(20232110)
            if (Version < 20232110)
            {
                string sql = Version2023210.GetScript_20232110();
                if (!string.IsNullOrEmpty(sql))
                {
                    EjcutarMigracion(empresa_identificacion, sql, "20232110", conexion_sql, Version);
                }
            }

            //Versión 2023.2 RTM(20232200)
            if (Version < 20232200)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20232200", conexion_sql, Version, false);
            }

            //Versión 2023.3 (2023310)
            if (Version < 20233100)
            {
                string sql = Version2023310.GetScript_20233100();
                if (!string.IsNullOrEmpty(sql))
                {
                    EjcutarMigracion(empresa_identificacion, sql, "20233100", conexion_sql, Version);
                }
            }

            //Versión 2023.3 Rev1 (20233101)
            if (Version < 20233101)
            {
                string sql = Version2023310.GetScript_20233101();
                if (!string.IsNullOrEmpty(sql))
                {
                    EjcutarMigracion(empresa_identificacion, sql, "20233101", conexion_sql, Version);
                }
            }

            //Versión 2023.3 Rev2 (20233102)
            if (Version < 20233102)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20233102", conexion_sql, Version, false);
            }

            //Versión 2023.3 Rev3 (20233103)
            if (Version < 20233103)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20233103", conexion_sql, Version, false);
            }

            //Versión 2023.3 RTM (20233200)
            if (Version < 20233200)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20233200", conexion_sql, Version, false);
            }

            //Versión 2023.4 (20234100)
            if (Version < 20234100)
            {
                string sql = Version20234100.GetScript_20234100();
                if (!string.IsNullOrEmpty(sql))
                {
                    EjcutarMigracion(empresa_identificacion, sql, "20234100", conexion_sql, Version);
                    ejecuta_vistas = true;
                }
            }

            //Versión 2023.4 Rev1 (20234101)
            if (Version < 20234101)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20234101", conexion_sql, Version, false);
            }

            //Versión 2023.4 Rev2 (20234102)
            if (Version < 20234102)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20234102", conexion_sql, Version, false);
            }

            //Versión 2023.4 Rev3 (20234103)
            if (Version < 20234103)
            {
                string sql = Version20234100.GetScript_20234103();
                if (!string.IsNullOrEmpty(sql))
                {
                    EjcutarMigracion(empresa_identificacion, sql, "20234103", conexion_sql, Version);
                    ejecuta_vistas = true;
                }
            }

            //Versión 2023.4 Rev4 (20234104)
            if (Version < 20234104)
            {
                string sql = Version20234100.GetScript_20234104();
                if (!string.IsNullOrEmpty(sql))
                {
                    EjcutarMigracion(empresa_identificacion, sql, "20234104", conexion_sql, Version);
                }
            }

            //Versión 2023.4 Rev5 (20234105)
            if (Version < 20234105)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20234105", conexion_sql, Version, false);
            }

            //Versión 2023.4 Rev6 (20234106)
            if (Version < 20234106)
            {
                string sql = Version20234100.GetScript_20234106();
                if (!string.IsNullOrEmpty(sql))
                {
                    EjcutarMigracion(empresa_identificacion, sql, "20234106", conexion_sql, Version);
                }
            }

            //Versión 2023.4 Rev7 (20234107)
            if (Version < 20234107)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20234107", conexion_sql, Version, false);
            }

            //Versión 2023.4 Rev8 (20234108)
            if (Version < 20234108)
            {
                string sql = Version20234100.GetScript_20234108(app_codigo);
                if (!string.IsNullOrEmpty(sql))
                {
                    EjcutarMigracion(empresa_identificacion, sql, "20234108", conexion_sql, Version);
                }
            }


            //Versión 2023.4 Rev9 (20234109)
            if (Version < 20234109)
            {
                string sql = Version20234100.GetScript_20234109(app_codigo);
                if (!string.IsNullOrEmpty(sql))
                {
                    EjcutarMigracion(empresa_identificacion, sql, "20234109", conexion_sql, Version);
                }
            }

            //Version 2023.4 Rev10 (20234110)
            if (Version < 20234110)
            {
                string sql = Version20234100.GetScript_20234110(app_codigo);
                if (!string.IsNullOrEmpty(sql))
                {
                    EjcutarMigracion(empresa_identificacion, sql, "20234110", conexion_sql, Version);
                }
            }

            //Versión 2023.4 Rev11 (20234111)
            if (Version < 20234111)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20234111", conexion_sql, Version, false);
            }

            //Version 2024.1 (20241100)
            if (Version < 20241100)
            {
                string sql = Version20241100.GetScript_20241100(auth);
                if (!string.IsNullOrEmpty(sql))
                {
                    EjcutarMigracion(empresa_identificacion, sql, "20241100", conexion_sql, Version);

                    if (auth.app_codigo >= 23)
                    {
                        auth.app_codigo = CodigosAplicativo.HappgiPos.GetHashCode();
                        ProcesosGenerales.PermisosXPerfilMasivo(auth);
                    }
                }
            }


            //Version 2024.1 Rev1 (20241101)
            if (Version < 20241101)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20241101", conexion_sql, Version, false);
            }

            //Version 2024.1 Rev2 (20241102)
            if (Version < 20241102)
            {
                string sql = Version20241100.GetScript_20241102(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20241102", conexion_sql, Version);
                ejecuta_vistas = true;
            }

            //Version 2024.1 Rev3 (20241103)
            if (Version < 20241103)
            {
                string sql = Version20241100.GetScript_20241103(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20241103", conexion_sql, Version);
            }

            //Version 2024.1 Rev4 (20241104)
            if (Version < 20241104)
            {
                string sql = Version20241100.GetScript_20241104(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20241104", conexion_sql, Version);
            }

            //Version 2024.1 Rev5 (20241105)
            if (Version < 20241105)
            {
                string sql = Version20241100.GetScript_20241105(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20241105", conexion_sql, Version);
            }

            //Version 2024.1 Rev6 (20241106)
            if (Version < 20241106)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20241106", conexion_sql, Version, false);
            }

            //Version 2024.1 Rev7 (20241107)
            if (Version < 20241107)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20241107", conexion_sql, Version, false);
            }

            //Version 2024.2 (20242100)
            if (Version < 20242100)
            {
                string sql = Version20242100.GetScript_20242100(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20242100", conexion_sql, Version);
                ejecuta_procedimientos = true;


                sql = @"/********** CASO 749956 - Nuevos Campos **********/
				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblParametrosMesas DISABLE TRIGGER ALL;

				UPDATE TblParametrosMesas
				SET StrNombreMesa = StrMesa
				WHERE StrNombreMesa IS NULL;

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblParametrosMesas ENABLE TRIGGER ALL;";
                EjcutarMigracion(empresa_identificacion, sql, "20242100", conexion_sql, Version);
            }

            //Version 2024.2 Rev1 (20242101)
            if (Version < 20242101)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20242101", conexion_sql, Version, false);
            }

            //Version 2024.2 Rev2 (20242102)
            if (Version < 20242102)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20242102", conexion_sql, Version, false);
            }

            //Version 2024.2 Rev3 (20242103)
            if (Version < 20242103)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20242103", conexion_sql, Version, false);
            }

            //Version 2024.2 Rev4 (20242104)
            if (Version < 20242104)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20242104", conexion_sql, Version, false);
            }

            //Version 2024.2 Rev5(20242105)
            if (Version < 20242105)
            {
                string sql = Version20242100.GetScript_20242105();
                EjcutarMigracion(empresa_identificacion, sql, "20242105", conexion_sql, Version);

                sql = @"/********** CASO 758386 - Update Nuevos Campos **********/
				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblDocumentos DISABLE TRIGGER ALL;

				UPDATE TblDocumentos
				SET StrTranCostos = Doc.IntTranAux, StrDocCostos = Doc.IntDocRef
				FROM TblDocumentos Doc
				JOIN TblTransacciones Tr ON Doc.IntTransaccion = Tr.IntIdTransaccion
				WHERE Tr.IntCostoXEtapas = 2;

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblDocumentos ENABLE TRIGGER ALL;";
                EjcutarMigracion(empresa_identificacion, sql, "20242105", conexion_sql, Version);
            }

            //Version 2024.2 Rev6 (20242106)
            if (Version < 20242106)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20242106", conexion_sql, Version, false);
            }

            //Version 2024.2 Rev7 (20242107)
            if (Version < 20242107)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20242107", conexion_sql, Version, false);
            }

            //Version 2024.2 Rev8 (20242108)
            if (Version < 20242108)
            {
                string sql = Version20242100.GetScript_20242108();
                EjcutarMigracion(empresa_identificacion, sql, "20242108", conexion_sql, Version);
            }

            //Version 2024.2 RTM (20242200)
            if (Version < 20242200)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20242200", conexion_sql, Version, false);
            }

            //Version 2024.3 (20243100)
            if (Version < 20243100)
            {
                string sql = Version20243100.GetScript_20243100(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20243100", conexion_sql, Version);

                //INSERTA LOS PERMISOS DE HAPPGI / ERP WEB AL PERFIL 01 (ADMIN)
                ProcesosGenerales.PermisosXPerfilAdmin(auth, 23, "01", true);
                ProcesosGenerales.PermisosXPerfilAdmin(auth, 24, "01", true);
                ProcesosGenerales.PermisosXPerfilAdmin(auth, 25, "01", true);
                ProcesosGenerales.PermisosXPerfilAdmin(auth, 26, "01", true);
                ProcesosGenerales.PermisosXPerfilAdmin(auth, 27, "01", true);
                ProcesosGenerales.PermisosXPerfilAdmin(auth, 28, "01", true);
            }

            //Version 2024.3 Rev1 (20243101)
            if (Version < 20243101)
            {
                string sql = Version20243100.GetScript_20243101(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20243101", conexion_sql, Version);

                //INSERTA LOS PERMISOS DE HAPPGI / ERP WEB AL PERFIL 01 (ADMIN)
                ProcesosGenerales.PermisosXPerfilAdmin(auth, 28, "01", true);
            }

            //Version 2024.3 Rev2 (20243102)
            if (Version < 20243102)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20243102", conexion_sql, Version, false);
            }

            //Version 2024.3 Rev3 (20243103)
            if (Version < 20243103)
            {
                string sql = Version20243100.GetScript_20243103(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20243103", conexion_sql, Version);

                ejecuta_procedimientos = true;

                //Insertar todas las opciones por perfil (activa las del perfil administrador)
                ProcesosGenerales.PermisosXPerfilMasivo(auth);
                //Insertar todas las opciones por usuario
                ProcesosGenerales.PermisosXUsuarioMasivo(auth);
            }

            //Version 2024.3 Rev4 (20243104) 
            if (Version < 20243104)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20243104", conexion_sql, Version, false);
            }

            //Version 2024.3 Rev5 (20243105)
            //SE RETIRÓ DE PRODUCCIÓN A UN DÍA DE SU LANZAMIENTO POR INCONVENIENTE CON CASO #780802
            //EN VERSIÓN REV6 SE REVIERTE EL CAMBIO Y SE APLICA NUEVAMENTE EL SCRIPT DEL CASO #781322
            /*if (Version < 20243105)
			{
				string sql = Version20243100.GetScript_20243105();
				EjcutarMigracion(empresa_identificacion, sql, "20243105", conexion_sql, Version);
			}*/

            //Version 2024.3 Rev6 (20243106)
            if (Version < 20243106)
            {
                string sql = Version20243100.GetScript_20243106(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20243106", conexion_sql, Version);

                //Insertar todas las opciones por perfil (activa las del perfil administrador)
                ProcesosGenerales.PermisosXPerfilMasivo(auth);

                //Insertar todas las opciones por usuario
                ProcesosGenerales.PermisosXUsuarioMasivo(auth);
            }

            //Version 2024.4 (20244100)
            if (Version < 20244100)
            {
                string sql = Version20244100.GetScript_20244100(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20244100", conexion_sql, Version);

                //Insertar todas las opciones por perfil (activa las del perfil administrador)
                ProcesosGenerales.PermisosXPerfilMasivo(auth);

                //Insertar todas las opciones por usuario
                ProcesosGenerales.PermisosXUsuarioMasivo(auth);
            }

            //Version 2024.4 Rev1 (20244101)
            if (Version < 20244101)
            {
                string sql = Version20244100.GetScript_20244101(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20244101", conexion_sql, Version);

                //Insertar todas las opciones por perfil (activa las del perfil administrador)
                ProcesosGenerales.PermisosXPerfilMasivo(auth);

                //Insertar todas las opciones por usuario
                ProcesosGenerales.PermisosXUsuarioMasivo(auth);
            }

            //Version 2024.4 Rev2 (20244102)
            if (Version < 20244102)
            {
                string sql = Version20244100.GetScript_20244102(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20244102", conexion_sql, Version);
                ejecuta_vistas = true;
            }

            //Version 2024.4 Rev3 (20244103)
            if (Version < 20244103)
            {
                string sql = Version20244100.GetScript_20244103(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20244103", conexion_sql, Version);
                ejecuta_vistas = true;
            }

            //Version 2024.4 Rev4 (20244104)
            if (Version < 20244104)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20244104", conexion_sql, Version, false);
            }


            //Version 2025.1 (20251100)
            if (Version < 20251100)
            {
                string sql = Version20251100.GetScript_20251100(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20251100", conexion_sql, Version);

                sql = @"/********** CASO 782171 - Update Nuevo Campo **********/
				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblTransacciones DISABLE TRIGGER ALL;

				/*Se Inahiblitan todos los trigger de la tabla*/
				UPDATE TblTransacciones
				SET IntImpuesto1Costo = 1
				WHERE IntIvaenCosto = 1

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblTransacciones ENABLE TRIGGER ALL;";
                EjcutarMigracion(empresa_identificacion, sql, "20251100", conexion_sql, Version);

                //Insertar todas las opciones por perfil (activa las del perfil administrador)
                ProcesosGenerales.PermisosXPerfilMasivo(auth);
                //Insertar todas las opciones por usuario
                ProcesosGenerales.PermisosXUsuarioMasivo(auth);
            }

            //Version 2025.1 Rev1(20251101)
            if (Version < 20251101)
            {
                string sql = Version20251100.GetScript_20251101(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20251101", conexion_sql, Version);
            }

            //Version 2025.1 Rev2(20251102)
            if (Version < 20251102)
            {
                string sql = Version20251100.GetScript_20251102(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20251102", conexion_sql, Version);

                //Insertar todas las opciones por perfil (activa las del perfil administrador)
                ProcesosGenerales.PermisosXPerfilMasivo(auth);

                //Insertar todas las opciones por usuario
                ProcesosGenerales.PermisosXUsuarioMasivo(auth);
            }

            //Version 2025.1 Rev3 (20251103)
            if (Version < 20251103)
            {
                string sql = Version20251100.GetScript_20251103(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20251103", conexion_sql, Version);


                sql = @"/********** Update Nuevos Campos **********/

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblUsuarios DISABLE TRIGGER ALL;

				UPDATE TblUsuarios
				SET IntEmpresaCrm = IntEmpresaAd, IntAnoCrm = IntAnoAd, IntPeriodoCrm = IntPeriodoAd, IntEmpresaWms = IntEmpresaAd, IntAnoWms = IntAnoAd, IntPeriodoWms = IntPeriodoAd, IntEmpresaPh = IntEmpresaAd, IntAnoPh = IntAnoAd, IntPeriodoPh = IntPeriodoAd

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblUsuarios ENABLE TRIGGER ALL;";
                EjcutarMigracion(empresa_identificacion, sql, "20251103", conexion_sql, Version);
            }

            //Version 2025.1 Rev4 (20251104)
            if (Version < 20251104)
            {
                string sql = Version20251100.GetScript_20251104(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20251104", conexion_sql, Version);
            }

            //Version 2025.2(20252100)
            if (Version < 20252100)
            {
                string sql = Version20252100.GetScript_20252101(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20252100", conexion_sql, Version);

                sql = Version20252100.GetScript_20252100(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20252100", conexion_sql, Version);

                //Insertar todas las opciones por perfil (activa las del perfil administrador)
                ProcesosGenerales.PermisosXPerfilMasivo(auth);

                //Insertar todas las opciones por usuario
                ProcesosGenerales.PermisosXUsuarioMasivo(auth);

                sql = @"/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblProductos DISABLE TRIGGER ALL;
				
				UPDATE TblProductos
				SET IntImpSaludable = IntImpConsumo, IntImpConsumo = 0, IntAIU = 0
				WHERE IntAIU = 5

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblProductos ENABLE TRIGGER ALL;


				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblParametrosContabilidadAdm DISABLE TRIGGER ALL;

				UPDATE TblParametrosContabilidadAdm
				SET StrFPagoDian = '*'
				WHERE StrFPagoDian IS NULL

				/*Se Deshabilitan todos los trigger de la tabla*/
				ALTER TABLE TblParametrosContabilidadAdm ENABLE TRIGGER ALL;


				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblTransacciones DISABLE TRIGGER ALL;

				UPDATE TblTransacciones
				SET IntFormatoPlataformaFE = IntFormatoFactura

				/*Se habilitan todos los trigger de la tabla*/
				ALTER TABLE TblTransacciones ENABLE TRIGGER ALL;";

                EjcutarMigracion(empresa_identificacion, sql, "20252100", conexion_sql, Version);
            }

            string fecha_c = Cl_FuncionesBD.GetCampoTablaString("TblRegistro", "StrFechaC", string.Empty, conexion_sql);
            DateTime dat_fecha;
            bool fecha_valida = DateTime.TryParse(fecha_c, out dat_fecha);

            if (Version == 20252100 && !fecha_valida)
            {
                string sql = @"/*Se Deshabilitan todos los trigger de la tabla*/
				ALTER TABLE TblEmpleados DISABLE TRIGGER ALL;

				UPDATE TblEmpleados
				SET IntTipoCuenta = '2'
				WHERE (StrEntidadF <> '0')

				UPDATE TblEmpleados
				SET IntTipoCuenta = '3'
				WHERE LEFT(StrCuentaBancaria, 1) = '3' AND LEN(StrCuentaBancaria) = 10;

				/*Se Inahiblitan todos los trigger de la tabla*/
				ALTER TABLE TblEmpleados ENABLE TRIGGER ALL;";

                EjcutarMigracion(empresa_identificacion, sql, "20252100", conexion_sql, Version, false);
            }

            //Version 2025.2 Rev1(20252101)
            if (Version < 20252101)
            {
                string sql = Version20252100.GetScript_20252101(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20252101", conexion_sql, Version, false);

                if (auth.app_codigo >= 23 && auth.app_codigo < 30)
                {
                    sql = @"/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblProductos DISABLE TRIGGER ALL;
				
					UPDATE TblProductos
					SET IntImpSaludable = IntImpConsumo, IntImpConsumo = 0, IntAIU = 0
					WHERE IntAIU = 5

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblProductos ENABLE TRIGGER ALL;


					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblParametrosContabilidadAdm DISABLE TRIGGER ALL;

					UPDATE TblParametrosContabilidadAdm
					SET StrFPagoDian = '*'
					WHERE StrFPagoDian IS NULL

					/*Se Deshabilitan todos los trigger de la tabla*/
					ALTER TABLE TblParametrosContabilidadAdm ENABLE TRIGGER ALL;


					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblTransacciones DISABLE TRIGGER ALL;

					UPDATE TblTransacciones
					SET IntFormatoPlataformaFE = IntFormatoFactura

					/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblTransacciones ENABLE TRIGGER ALL;

					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones DISABLE TRIGGER ALL;"

                    + GestionPermisos.PermisosAdministrativo(auth)
                    + GestionPermisos.PermisosHappgiAdministrativo(auth)
                    + GestionPermisos.PermisosHappgiPos(auth)

                    + @"/*Se Deshabilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpciones ENABLE TRIGGER ALL;";

                    EjcutarMigracion(empresa_identificacion, sql, "20252101", conexion_sql, Version, false);

                    //Insertar todas las opciones por perfil (activa las del perfil administrador)
                    ProcesosGenerales.PermisosXPerfilMasivo(auth);

                    //Insertar todas las opciones por usuario
                    ProcesosGenerales.PermisosXUsuarioMasivo(auth);
                }
            }

            //Version 2025.2 Rev2(20252102)
            if (Version < 20252102)
            {
                string sql = Version20252100.GetScript_20252102(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20252102", conexion_sql, Version);
            }

            //Version 2025.2 Rev3(20252103)
            if (Version < 20252103)
            {
                string sql = Version20252100.GetScript_20252103(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20252103", conexion_sql, Version);
            }

            //Version 2025.2 Rev4(20252104)
            if (Version < 20252104)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20252104", conexion_sql, Version, false);
            }

            //Version 2025.2 Rev5(20252105)
            if (Version < 20252105)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20252105", conexion_sql, Version, false);
            }

            //Version 2025.3 (20253100)
            if (Version < 20253100)
            {
                string sql = Version20253100.GetScript_20253100(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20253100", conexion_sql, Version);

                //Insertar todas las opciones por perfil (activa las del perfil administrador)
                ProcesosGenerales.PermisosXPerfilMasivo(auth);

                //Insertar todas las opciones por usuario
                ProcesosGenerales.PermisosXUsuarioMasivo(auth);

                ejecuta_procedimientos = true;
            }

            //Version 2025.3 Rev1 (20253101)
            if (Version < 20253101)
            {
                string sql = Version20253100.GetScript_20253101(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20253101", conexion_sql, Version);
            }

            //Version 2025.3 Rev2 (20253102)
            if (Version < 20253102)
            {
                EjcutarMigracion(empresa_identificacion, string.Empty, "20253102", conexion_sql, Version, false);

                ejecuta_procedimientos = true;
            }

            //Version 2025.3 Rev3 (20253103)
            if (Version < 20253103)
            {
                string sql = Version20253100.GetScript_20253103(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20253103", conexion_sql, Version, false);

                //Insertar todas las opciones por perfil (activa las del perfil administrador)
                ProcesosGenerales.PermisosXPerfilMasivo(auth);

                //Insertar todas las opciones por usuario
                ProcesosGenerales.PermisosXUsuarioMasivo(auth);

                ejecuta_vistas = true;
                ejecuta_procedimientos = true;
            }

            //Version 2025.3 Rev4 (20253104)
            if (Version < 20253104)
            {
                string sql = Version20253100.GetScript_20253104(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20253104", conexion_sql, Version, false);

                //Insertar todas las opciones por perfil (activa las del perfil administrador)
                ProcesosGenerales.PermisosXPerfilMasivo(auth);

                //Insertar todas las opciones por usuario
                ProcesosGenerales.PermisosXUsuarioMasivo(auth);

                ejecuta_vistas = true;
                ejecuta_procedimientos = true;
            }

            //Version 2025.3 Rev5 (20253105)
            if (Version < 20253105)
            {
                string sql = Version20253100.GetScript_20253105(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20253105", conexion_sql, Version, false);

                //Insertar todas las opciones por perfil (activa las del perfil administrador)
                ProcesosGenerales.PermisosXPerfilMasivo(auth);

                //Insertar todas las opciones por usuario
                ProcesosGenerales.PermisosXUsuarioMasivo(auth);

                ejecuta_vistas = true;
                ejecuta_procedimientos = true;
            }


            //Version 2025.3 Rev6 (20253106)
            if (Version < 20253106)
            {
                string sql = Version20253100.GetScript_20253106(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20253106", conexion_sql, Version, false);

                //Insertar todas las opciones por perfil (activa las del perfil administrador)
                ProcesosGenerales.PermisosXPerfilMasivo(auth);

                //Insertar todas las opciones por usuario
                ProcesosGenerales.PermisosXUsuarioMasivo(auth);

                ejecuta_vistas = true;
                ejecuta_procedimientos = true;
            }

            //Version 2025.4 (20254100)
            if (Version < 20254100)
            {
                string sql = Version20254100.GetScript_20254100(auth);
                EjcutarMigracion(empresa_identificacion, sql, "20254100", conexion_sql, Version, false);

                //Insertar todas las opciones por perfil (activa las del perfil administrador)
                ProcesosGenerales.PermisosXPerfilMasivo(auth);

                //Insertar todas las opciones por usuario
                ProcesosGenerales.PermisosXUsuarioMasivo(auth);

                ejecuta_vistas = true;
                ejecuta_procedimientos = true;
            }



            if (ejecuta_vistas)
                EjecutarQry(auth);

            if (ejecuta_procedimientos)
                EjecutarSp(auth);
        }

        private static void EjecutarQry(ObjAutenticacion auth)
        {
            try
            {
                GestionVistas.QryAcumulados(auth);
                GestionVistas.QryCarteraWeb(auth);
                GestionVistas.QrySaldoPedidos(auth);
                GestionVistas.QrySaldosInvCosto(auth);
                GestionVistas.QryDocumentosDetalle(auth);
                GestionVistas.QryDetalleDocumentosCosto(auth);
                GestionVistas.QryMovimientosCaja(auth);
                GestionVistas.QryCuadreCaja(auth);
                GestionVistas.QrySaldoPedidosIng(auth);
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        private static void EjecutarSp(ObjAutenticacion auth)
        {
            try
            {
                GestionProcedimientosA.Sp_Cartera(auth);
                GestionProcedimientosA.Sp_Inventario(auth);
                GestionProcedimientosA.Sp_ProcesarDatosOutbox(auth);
                GestionProcedimientosA.sp_TemporalADocumentoReal(auth);
                GestionProcedimientosA.Sp_ObtenerDetalleCertRetencion(auth);
                GestionProcedimientosA.sp_AgregarSecundariosDeEnsambleADetalle(auth);           
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// Ejecuta los script de migraciones segun la version
        /// </summary>
        /// <param name="empresa_identificacion">Identificación de la empresa a Actualizar</param>
        /// <param name="sql">script de versión</param>
        /// <param name="version">Versión a actualizar</param>
        /// <param name="conexion_sql">Cadena de conexión para ejecución de script</param>
        /// <param name="version_actual">Versión inicial de la base de datos (actual antes de ejecutar actualizaciones)</param>
        /// <param name="resetea_accesos">Indica si se debe sacar a los usuarios del programa; False: Cambio de Modelo - True: Solo Cambio de versión</param>
        /// <returns></returns>
        public static bool EjcutarMigracion(string empresa_identificacion, string sql, string version, string conexion_sql, int version_actual, bool resetea_accesos = true)
        {
            try
            {
                int estado_bd = 3;
                int Version = Convert.ToInt32(version);

                if (version_actual <= 2023117)
                    estado_bd = 1;

                string script_triggers = Environment.NewLine + @"DECLARE @nombre_trigger NVARCHAR(255)
                            DECLARE @nombre_tabla NVARCHAR(255)
                            DECLARE @script NVARCHAR(MAX)

                            DECLARE cursor_trigger CURSOR FOR
                            SELECT t.name, OBJECT_NAME(t.parent_id)
                            FROM sys.triggers t
                            WHERE t.name LIKE 'TgHgiNet_%'

                            OPEN cursor_trigger

                            FETCH NEXT FROM cursor_trigger INTO @nombre_trigger, @nombre_tabla

                            WHILE @@FETCH_STATUS = 0
                            BEGIN
                                SET @script = 'DISABLE TRIGGER ' + QUOTENAME(@nombre_trigger) + ' ON ' + QUOTENAME(@nombre_tabla)    
                                EXEC sp_executesql @script    
                                FETCH NEXT FROM cursor_trigger INTO @nombre_trigger, @nombre_tabla
                            END

                            CLOSE cursor_trigger
                            DEALLOCATE cursor_trigger";

                string update_version = "UPDATE TblRegistro SET IntEstado = " + estado_bd + ", IntVersionBd = '" + version + "', StrNit = '" + empresa_identificacion + @"'";

                if (Version > 20233100)
                    update_version += @", StrFechaC ='" + DateTime.Now.ToString(Cl_Fecha.formato_fecha_hora) + @"' ";

                sql = script_triggers + Environment.NewLine + Environment.NewLine + sql + Environment.NewLine + Environment.NewLine + update_version;
                Cl_Funciones.EjecutaInstruccion(sql, 1, conexion_sql);

                //Script para sacar a los usuarios del sistema luego de una actualización.
                if (Version >= 20251105 && resetea_accesos)
                {
                    string script_usuarios = @"
					UPDATE TblUsuarios SET IntEstadoAd = 0, IntEstadoAdmWeb = 0, IntEstadoCo = 0, IntEstadoCoWeb = 0, IntEstadoNo = 0, IntEstadoNoWeb = 0, IntEstadoPo = 0, IntEstadoPosWeb = 0, IntEstadoCrm = 0, IntEstadoWms = 0, IntEstadoPh = 0,
					DatUaAd = GETDATE(), DatUaCo = GETDATE(), DatUaNo = GETDATE(), DatUaPo = GETDATE(), StrUsuarioDesconecta = '';";

                    Cl_Funciones.EjecutaInstruccion(script_usuarios, 1, conexion_sql);
                }

            }
            catch (Exception e)
            {
                string datos_validacion = string.Format("Mensaje: {0} - ConexionBD: {1} - Versión: {2}", e.Message, conexion_sql, version);

                Almacenar(datos_validacion, empresa_identificacion);

                throw new ApplicationException(string.Format("Error en el proceso de actualización - Version {0} - Error {1}", version, e.Message));
            }

            return true;
        }

        /// <summary>
        /// Almacenar errores de la migracion 
        /// </summary>
        /// <param name="mensaje"></param>
        public static void Almacenar(string mensaje, string nit)
        {
            StreamWriter sw = null;

            try
            {
                // obtiene la ruta del archivo de auditoria
                string ruta_log = string.Format(@"{0}\logs\Migracion\", Cl_Directorio.ObtenerDirectorioRaiz());

                // asegura la existencia del archivo
                Cl_Directorio.CrearDirectorio(ruta_log);

                // ruta completa del archivo de auditoria
                ruta_log = string.Format("{0}{1}_{2}.txt", ruta_log, nit, Cl_Fecha.GetFecha().ToString(Cl_Fecha.formato_fecha_hginet));

                // asegura la creación del archivo de auditoría
                Cl_Archivo.Crear(ruta_log);

                // valida la existencia del archivo
                if (!Cl_Archivo.ValidarExistencia(ruta_log))
                    throw new ApplicationException("Error al obtener la ruta del archivo de auditoria.");

                sw = new StreamWriter(ruta_log, true);

                sw.WriteLine(string.Format("{0}", mensaje));
                // sw.Flush(); para borrar lo que ya esta escrito
                sw.Close();

            }
            catch (Exception excepcion)
            {
            }
        }

        public class ObjAutenticacion
        {
            public string empresa_identificacion { get; set; }
            public string bd_servidor { get; set; }
            public string bd_nombre { get; set; }
            public string bd_usuario { get; set; }
            public string bd_clave { get; set; }
            public int app_codigo { get; set; }
            public int app_edicion_codigo { get; set; }
            public string app_usuario { get; set; }
            public int modo_control_serial { get; set; }
        }
    }
}
