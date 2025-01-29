using HGICtrlUtilidades;
using HGICtrlUtilidades.Funciones;
using HGICtrlUtilidades.ManejoDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HGIDataMigraciones.Migracion;

namespace HGIDataMigraciones
{
    public class ProcesosGenerales
    {
        #region Permisos Por Perfil


        /// <summary>
        /// INSERTA TODOS LOS PERMISOS A UN PERFIL ESPECIFICO PARA UNA APLICACIÓN
        /// </summary>
        /// <param name="auth"></param>
        /// <param name="usuario_filtro"></param>
        public static void PermisosXPerfilAdmin(ObjAutenticacion auth, int codigo_aplicacion, string perfil_filtro, bool activar_opciones = false)
        {
            try
            {
                string script = @"
					/********** INSERTA TODOS LOS PERMISOS A LOS USUARIOS EXISTENTES **********/
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpcXPerfil DISABLE TRIGGER ALL;

					INSERT INTO TblOpcXPerfil(Aplicacion, Opcion, Perfil)
					SELECT TblOpciones.Aplicacion, TblOpciones.IdOpcion, TblPerfiles.IdPerfil
					FROM TblOpciones, TblPerfiles
					WHERE(CAST(TblOpciones.Aplicacion as nvarchar) + '-' + CAST(TblOpciones.IdOpcion as nvarchar) + '-' + '" + perfil_filtro + "')" +
                    @"NOT IN(Select CAST(Aplicacion as nvarchar) + '-' + CAST(Opcion as nvarchar) + '-' + Perfil From TblOpcXPerfil) AND TblOpciones.Aplicacion =" + codigo_aplicacion
                    + Environment.NewLine;

                if (activar_opciones)
                    script = script + @"UPDATE TblOpcXPerfil SET activado = 1, ingresar = 1, editar = 1, eliminar = 1, anular = 1, imprimir = 1, gestion = 1 WHERE perfil = '" + perfil_filtro + "' AND Aplicacion = " + codigo_aplicacion;


                script = script + Environment.NewLine + @"/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpcXPerfil ENABLE TRIGGER ALL";


                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
                Cl_Funciones.EjecutaInstruccion(script, 1, conexion_sql);
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// ASIGNA UN PERMISO AL PERFIL 01 (ADMINISTRADOR)
        /// </summary>
        /// <param name="codigo_aplicacion">Código de la aplicación a la que corresponde la opción de permiso (autenticada)</param>
        /// <param name="codigo_permiso">Código de la opción de permiso a asignar</param>
        /// <returns></returns>
        public static string PermisoPerfilAdmin(int codigo_aplicacion, string codigo_permiso)
        {
            try
            {
                string script = @"
					/********** ASIGNA UN PERMISO AL PERFIL 01 (ADMINISTRADOR) **********/
					/*Valida la existencia del perfil 01 - Administrador*/
					IF  exists (Select * from TblPerfiles where IdPerfil = '01')
					BEGIN
						/*Valida la existencia del permiso en el perfil 01*/
						IF  not exists (Select * from TblOpcXPerfil where Opcion = '" + codigo_permiso + @"' and Perfil = '01')
						BEGIN
							/*Se Inahiblitan todos los trigger de la tabla*/
							ALTER TABLE TblOpcXPerfil DISABLE TRIGGER ALL;

							/*PERMISOS POR PERFIL*/
							INSERT INTO TblOpcXPerfil (Aplicacion,Opcion,Perfil,Activado,Editar,Ingresar,Eliminar,Anular,Imprimir,Gestion,Servicios,IdSeguridad)
							VALUES (" + codigo_aplicacion + @",'" + codigo_permiso + @"','01',1,1,1,1,1,1,1,0,NEWID())
						
							/*Se habilitan todos los trigger de la tabla*/
							ALTER TABLE TblOpcXPerfil ENABLE TRIGGER ALL;	
						END									
					END
				";
                return Environment.NewLine + script + Environment.NewLine;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// ASIGNA UN PERMISO ESPECÍFICO A TODOS LOS PERFILES
        /// </summary>
        /// <param name="codigo_aplicacion">Código de la aplicación a la que corresponde la opción de permiso (autenticada)</param>
        /// <param name="codigo_permiso">Código de la opción de permiso a asignar</param>
        /// <param name="activa_todo">true: se activan los permisos para todos los perfiles - false: se activan los permisos solo para el perfil 01 (administrador)</param>
        /// <returns></returns>
        public static string PermisosXPerfil(int codigo_aplicacion, string codigo_permiso, bool activar_opciones = false)
        {
            try
            {
                string script = @"	
					/********** ASIGNA UN PERMISO ESPECÍFICO A TODOS LOS PERFILES **********/				
					IF  exists (Select * from TblOpciones where IdOpcion = '" + codigo_permiso + @"')
					BEGIN
						/*Se Inahiblitan todos los trigger de la tabla*/
						ALTER TABLE TblOpcXPerfil DISABLE TRIGGER ALL;

						INSERT INTO TblOpcXPerfil ( Aplicacion,Opcion, Perfil)
						SELECT TblOpciones.Aplicacion, TblOpciones.IdOpcion as Opcion, TblPerfiles.IdPerfil as Perfil
						FROM TblOpciones, TblPerfiles
						WHERE TblOpciones.IdOpcion = '" + codigo_permiso + @"' AND TblOpciones.Aplicacion =" + codigo_aplicacion + @"
						AND (CAST(TblOpciones.Aplicacion as nvarchar) + '-' + CAST(TblOpciones.IdOpcion as nvarchar) + '-' + TblPerfiles.IdPerfil)
						NOT IN(Select CAST(TblOpcXPerfil.Aplicacion as nvarchar) + '-'+ CAST(Opcion as nvarchar)  + '-' + Perfil From TblOpcXPerfil)"
                    + Environment.NewLine + Environment.NewLine;

                if (activar_opciones)
                    script = script + @"					UPDATE TblOpcXPerfil SET activado = 1, ingresar = 1, editar = 1, eliminar = 1, anular = 1, imprimir = 1, gestion = 1 WHERE Opcion='" + codigo_permiso + "'";
                else
                    script = script + @"					UPDATE TblOpcXPerfil SET activado = 1, ingresar = 1, editar = 1, eliminar = 1, anular = 1, imprimir = 1, gestion = 1 WHERE perfil = '01' And Opcion='" + codigo_permiso + "'";

                script = script + Environment.NewLine + Environment.NewLine + @"					/*Se habilitan todos los trigger de la tabla*/
						ALTER TABLE TblOpcXPerfil ENABLE TRIGGER ALL;
					END";

                return Environment.NewLine + script + Environment.NewLine;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// INSERTA TODOS LOS PERMISOS A LOS PERFILES EXISTENTES
        /// Los Activa para el perfil 01 (admin)
        /// </summary>
        /// <param name="auth"></param>
        public static void PermisosXPerfilMasivo(ObjAutenticacion auth)
        {
            try
            {
                string script = @"
					/********** INSERTA TODOS LOS PERMISOS A LOS PERFILES EXISTENTES **********/
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpcXPerfil DISABLE TRIGGER ALL;

					INSERT INTO TblOpcXPerfil (Aplicacion, Opcion, Perfil)
					SELECT TblOpciones.Aplicacion, TblOpciones.IdOpcion, TblPerfiles.IdPerfil
					FROM TblOpciones, TblPerfiles
					WHERE(CAST(TblOpciones.Aplicacion as nvarchar) + '-'+CAST(TblOpciones.IdOpcion as nvarchar) + '-'+  TblPerfiles.IdPerfil)
					NOT IN(Select CAST(Aplicacion as nvarchar) +'-' +CAST(Opcion as nvarchar) +'-' +Perfil From TblOpcXPerfil)"
                    + Environment.NewLine
                    + @"UPDATE TblOpcXPerfil SET activado =1, ingresar = 1, editar=1, eliminar=1, anular=1, imprimir=1, gestion=1 WHERE perfil ='01'"
                    + Environment.NewLine

                    + @"/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpcXPerfil ENABLE TRIGGER ALL;
				";

                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
                Cl_Funciones.EjecutaInstruccion(script, 1, conexion_sql);
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        #endregion

        #region Permisos Por Usuario

        /// <summary>
        /// ASIGNA UN PERMISO ESPECÍFICO A TODOS LOS USUARIOS
        /// </summary>
        /// <param name="codigo_aplicacion">Código de la aplicación a la que corresponde la opción de permiso (autenticada)</param>
        /// <param name="codigo_permiso">Código de la opción de permiso a asignar</param>
        /// <returns></returns>
        public static string PermisosXUsuario(int codigo_aplicacion, string codigo_permiso)
        {
            try
            {
                string script = @"
					/********** ASIGNA UN PERMISO ESPECÍFICO A TODOS LOS USUARIOS **********/					
					IF  exists (Select * from TblOpciones where IdOpcion = '" + codigo_permiso + @"')
					BEGIN
						/*Se Inahiblitan todos los trigger de la tabla*/
						ALTER TABLE TblOpcXUsuario DISABLE TRIGGER ALL;

						INSERT INTO TblOpcXUsuario ( Aplicacion,Opcion, Usuario)
						SELECT TblOpciones.Aplicacion, TblOpciones.IdOpcion as Opcion, TblUsuarios.StrIdUsuario as Usuario
						FROM TblOpciones, TblUsuarios
						WHERE TblOpciones.IdOpcion = '" + codigo_permiso + @"' AND TblOpciones.Aplicacion = " + codigo_aplicacion + @"
						AND TblUsuarios.IntEstadoUsuario=1
						AND (CAST(TblOpciones.Aplicacion as nvarchar) + '-' + CAST(TblOpciones.IdOpcion as nvarchar) + '-' + TblUsuarios.StrIdUsuario)
						NOT IN(Select CAST(TblOpcXUsuario.Aplicacion as nvarchar) + '-'+ CAST(Opcion as nvarchar)  + '-' + Usuario From TblOpcXUsuario)

						/*Se habilitan todos los trigger de la tabla*/
						ALTER TABLE TblOpcXUsuario ENABLE TRIGGER ALL;
					END
				";

                return Environment.NewLine + script + Environment.NewLine;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// INSERTA TODOS LOS PERMISOS A LOS USUARIOS EXISTENTES
        /// </summary>
        /// <param name="auth"></param>
        /// <param name="usuario_filtro"></param>
        public static void PermisosXUsuarioMasivo(ObjAutenticacion auth, string usuario_filtro = "")
        {
            try
            {
                string script = @"
					/********** INSERTA TODOS LOS PERMISOS A LOS USUARIOS EXISTENTES **********/
					/*Se Inahiblitan todos los trigger de la tabla*/
					ALTER TABLE TblOpcXUsuario DISABLE TRIGGER ALL;

					INSERT INTO TblOpcXUsuario (Aplicacion,Opcion, Usuario)
					SELECT TblOpciones.Aplicacion,TblOpciones.IdOpcion as Opcion ,  TblUsuarios.StrIdUsuario as Usuario
					FROM TblOpciones, TblUsuarios
					WHERE(CAST(TblOpciones.Aplicacion as nvarchar) + '-'+CAST(TblOpciones.IdOpcion as nvarchar) + '-'+ TblUsuarios.StrIdUsuario)
					NOT IN(Select CAST(TblOpcXUsuario.Aplicacion as nvarchar) + '-'+ CAST(Opcion as nvarchar)  + '-'+ Usuario From TblOpcXUsuario)
				";

                if (!string.IsNullOrWhiteSpace(usuario_filtro))
                    script += "And TblUsuarios.StrIdUsuario='" + usuario_filtro + "'";

                script += @"/*Se habilitan todos los trigger de la tabla*/
					ALTER TABLE TblOpcXUsuario ENABLE TRIGGER ALL;";

                string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
                Cl_Funciones.EjecutaInstruccion(script, 1, conexion_sql);
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        #endregion

        /// <summary>
        /// VALIDA SI LA APLICACIÓN AUTENTICADA TIENE OPCIONES REGISTRADAS EN TBLOPCIONES Y LAS INSERTA
        /// </summary>
        /// <param name="auth"></param>
        public static void ValidarPermisos(ObjAutenticacion auth)
        {
            try
            {
                List<int> permisos_erp = new List<int> { CodigosAplicativo.HGInetAdministrativ.GetHashCode(),
                    CodigosAplicativo.HGInetContable.GetHashCode(),
                    CodigosAplicativo.HGInetNomina.GetHashCode(),
                    CodigosAplicativo.HGInetPOS.GetHashCode(),
                };

                string script_opciones = "SELECT * FROM TblOpciones WHERE Aplicacion=" + auth.app_codigo;

                Cl_EjecutarSQL Cmd = new Cl_EjecutarSQL(1, auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, auth.app_codigo, auth.app_usuario);
                DataTable dt_opciones = new DataTable();
                dt_opciones = Cmd.SelectSqlDataSet(script_opciones, "TB1").Tables[0];

                if (dt_opciones.Rows.Count == 0)
                {
                    string script = string.Empty;

                    if (auth.app_codigo == CodigosAplicativo.HGInetAdministrativ.GetHashCode())
                        script = GestionPermisos.PermisosAdministrativo(auth);
                    else if (auth.app_codigo == CodigosAplicativo.HGInetContable.GetHashCode())
                        script = GestionPermisos.PermisosContable(auth);
                    else if (auth.app_codigo == CodigosAplicativo.HGInetNomina.GetHashCode())
                        script = GestionPermisos.PermisosNomina(auth);
                    else if (auth.app_codigo == CodigosAplicativo.HGInetPOS.GetHashCode())
                        script = GestionPermisos.PermisosPos(auth);

                    //PERMISOS HAPPGI
                    else if (auth.app_codigo == CodigosAplicativo.Happgi.GetHashCode())
                        script = GestionPermisos.PermisosHappgiAdministrativo(auth);
                    else if (auth.app_codigo == CodigosAplicativo.HappgiContable.GetHashCode())
                        script = GestionPermisos.PermisosHappgiContable(auth);
                    else if (auth.app_codigo == CodigosAplicativo.HappgiNomina.GetHashCode())
                        script = GestionPermisos.PermisosHappgiNomina(auth);
                    else if (auth.app_codigo == CodigosAplicativo.HappgiPos.GetHashCode())
                        script = GestionPermisos.PermisosHappgiPos(auth);
                    else if (auth.app_codigo == CodigosAplicativo.HappgiCRM.GetHashCode())
                        script = GestionPermisos.PermisosHappgiCRM(auth);
                    else if (auth.app_codigo == CodigosAplicativo.HappgiWMS.GetHashCode())
                        script = GestionPermisos.PermisosHappgiWMS(auth);

                    if (!string.IsNullOrWhiteSpace(script))
                    {
                        string script_completo = @"
						/*Se Inahiblitan todos los trigger de la tabla*/
						ALTER TABLE TblOpciones DISABLE TRIGGER ALL;"
                        + Environment.NewLine + Environment.NewLine + script
                        + Environment.NewLine + Environment.NewLine +
                        @"/*Se habilitan todos los trigger de la tabla*/
						ALTER TABLE TblOpciones ENABLE TRIGGER ALL";

                        string conexion_sql = Cl_EjecutarSQL.StringConeccionSQL(auth.bd_servidor, auth.bd_nombre, 1, auth.bd_usuario, auth.bd_clave, 1, auth.app_usuario);
                        Cl_Funciones.EjecutaInstruccion(script_completo, 1, conexion_sql);

                        //Insertar todas las opciones por perfil (activa las del perfil administrador)
                        PermisosXPerfilMasivo(auth);
                        //Insertar todas las opciones por usuario
                        PermisosXUsuarioMasivo(auth);
                    }
                }

            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

    }
}
