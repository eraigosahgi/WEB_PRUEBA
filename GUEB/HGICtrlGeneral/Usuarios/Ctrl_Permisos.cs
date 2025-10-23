using HGICtrlUtilidades;
using HGICtrlUtilidades.Objetos;
using HGIData.ControllerSql;
using HGIData.Modelo;
using HGIData.Objetos;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HGICtrlGeneral.Usuarios
{
    public class Ctrl_Permisos : BaseObject<TblOpcXUsuario>
    {
        public Ctrl_Permisos(ModeloAutenticacion autenticacion) : base(autenticacion) { }

        /// <summary>
        /// Obtiene la lista de permisos por usuario.(Menu)
        /// CONSULTA PARA OBTENER LOS PERMISOS DEL USUARIO
        /// </summary>
        /// <param name="StrIdUsuario"></param>
        /// <returns></returns>
        public List<PermisoUsuario> ConsultarPorUsuario(string StrIdUsuario, string opcion_usuario = "*", bool periodo_de_gracia = false)
        {
            try
            {
                List<PermisoUsuario> lista_permisos = (from OpcUsuario in context.TblOpcXUsuario
                                                       join Opcion in context.TblOpciones on OpcUsuario.Opcion equals Opcion.IdOpcion
                                                       where OpcUsuario.Usuario.Equals(StrIdUsuario)
                                                       //&& OpcUsuario.Activado == true
                                                       && OpcUsuario.TblOpciones.Menu.Equals("Ppal")
                                                       && (OpcUsuario.Opcion.Equals(opcion_usuario) || opcion_usuario.Equals("*"))
                                                       && Opcion.Aplicacion == this.autenticacion.App_Codigo //código de la aplicación en ejecución
                                                       && Opcion.Edicion <= this.autenticacion.App_Edicion_Codigo // edición de la aplicación en ejecución
                                                                                                                  //&& !string.IsNullOrEmpty(Opcion.StrClaseCss)
                                                       && (codigos_excluidos.Contains(opcion_usuario) || !string.IsNullOrEmpty(Opcion.StrClaseCss))

                                                       select new PermisoUsuario
                                                       {
                                                           Activado = OpcUsuario.Activado,
                                                           Anular = (periodo_de_gracia) ? false : OpcUsuario.Anular,
                                                           Editar = (periodo_de_gracia) ? false : OpcUsuario.Editar,
                                                           Eliminar = (periodo_de_gracia) ? false : OpcUsuario.Eliminar,
                                                           Gestion = (periodo_de_gracia) ? false : OpcUsuario.Gestion,
                                                           Imprimir = (periodo_de_gracia) ? false : OpcUsuario.Imprimir,
                                                           Ingresar = (periodo_de_gracia) ? false : OpcUsuario.Ingresar,
                                                           Opcion = OpcUsuario.Opcion,
                                                           Aplicacion = Opcion.Aplicacion.ToString(),
                                                           Usuario = OpcUsuario.Usuario,
                                                           Descripcion = Opcion.Descripcion,
                                                           StrClaseCss = Opcion.StrClaseCss,
                                                           StrUrl = Opcion.StrUrl,
                                                           OpcionPadre = Opcion.OpcionPadre
                                                       }).ToList();

                List<PermisoPerfil> listadoPerfil = new List<PermisoPerfil>();

                // obtiene los perfiles del usuario 
                List<string> perfiles = (from OpcXprofile in context.TblOpcXPerfil
                                         join usuarioXPerfil in context.TblUsuariosXPerfil on OpcXprofile.Perfil equals usuarioXPerfil.Perfil
                                         where (usuarioXPerfil.Usuario.Equals(StrIdUsuario))
                                         && OpcXprofile.Aplicacion == this.autenticacion.App_Codigo
                                         select usuarioXPerfil.Perfil).Distinct().ToList();


                // recorre los perfiles del usuario para obtener permisos por perfil
                foreach (var item in perfiles)
                {
                    listadoPerfil.AddRange(ObtenerPorPerfil(item, false, opcion_usuario, periodo_de_gracia));// obtiene los permisos por perfil
                                                                                                             //listadoPerfil.Clear();
                }


                List<PermisoPerfil> listadoPermisoPerfil = new List<PermisoPerfil>();

                // se unen los permisos por usuario y por perfil
                foreach (var permisoUsuario in lista_permisos)
                {
                    //listadoPermisoPerfil = listadoPerfil.Where(_opcion => _opcion.Opcion.Equals(permisoUsuario.Opcion) && _opcion.Aplicacion.Equals(permisoUsuario.Aplicacion)).ToList();
                    listadoPermisoPerfil = listadoPerfil.Where(_opcion => _opcion.Opcion.Equals(permisoUsuario.Opcion)).ToList();

                    foreach (var permisoPerfil in listadoPermisoPerfil)
                    {
                        if (!permisoUsuario.Activado && permisoPerfil.Activado)
                            permisoUsuario.Activado = true;

                        if (!permisoUsuario.Anular && permisoPerfil.Anular)
                            permisoUsuario.Anular = true;

                        if (!permisoUsuario.Editar && permisoPerfil.Editar)
                            permisoUsuario.Editar = true;

                        if (!permisoUsuario.Eliminar && permisoPerfil.Eliminar)
                            permisoUsuario.Eliminar = true;

                        if (!permisoUsuario.Gestion && permisoPerfil.Gestion)
                            permisoUsuario.Gestion = true;

                        if (!permisoUsuario.Imprimir && permisoPerfil.Imprimir)
                            permisoUsuario.Imprimir = true;

                        if (!permisoUsuario.Ingresar && permisoPerfil.Ingresar)
                            permisoUsuario.Ingresar = true;

                        listadoPerfil.Remove(permisoPerfil);
                    }
                }


                //Se unen los permisos por perfil en uno solo/////*******************************
                string permiso_anterior = string.Empty;
                List<PermisoPerfil> listado_permiso_por_perfil_unificado = new List<PermisoPerfil>();
                foreach (var permisoUsuario in listadoPerfil.OrderBy(x => x.Opcion))
                {
                    if (!permisoUsuario.Opcion.Equals(permiso_anterior))
                    {
                        listadoPermisoPerfil = listadoPerfil.Where(_opcion => _opcion.Opcion.Equals(permisoUsuario.Opcion)).ToList();

                        foreach (var permisoPerfil in listadoPermisoPerfil)
                        {
                            if (!permisoUsuario.Activado && permisoPerfil.Activado)
                                permisoUsuario.Activado = true;

                            if (!permisoUsuario.Anular && permisoPerfil.Anular)
                                permisoUsuario.Anular = true;

                            if (!permisoUsuario.Editar && permisoPerfil.Editar)
                                permisoUsuario.Editar = true;

                            if (!permisoUsuario.Eliminar && permisoPerfil.Eliminar)
                                permisoUsuario.Eliminar = true;

                            if (!permisoUsuario.Gestion && permisoPerfil.Gestion)
                                permisoUsuario.Gestion = true;

                            if (!permisoUsuario.Imprimir && permisoPerfil.Imprimir)
                                permisoUsuario.Imprimir = true;

                            if (!permisoUsuario.Ingresar && permisoPerfil.Ingresar)
                                permisoUsuario.Ingresar = true;

                            listadoPerfil.Remove(permisoPerfil);
                        }

                        listado_permiso_por_perfil_unificado.Add(new PermisoPerfil
                        {
                            Activado = permisoUsuario.Activado,
                            Anular = permisoUsuario.Anular,
                            Editar = permisoUsuario.Editar,
                            Eliminar = permisoUsuario.Eliminar,
                            Gestion = permisoUsuario.Gestion,
                            Imprimir = permisoUsuario.Imprimir,
                            Ingresar = permisoUsuario.Ingresar,
                            Aplicacion = permisoUsuario.Aplicacion,
                            Opcion = permisoUsuario.Opcion,
                            Descripcion = permisoUsuario.Descripcion,
                            StrClaseCss = permisoUsuario.StrClaseCss,
                            StrUrl = permisoUsuario.StrUrl,
                            OpcionPadre = permisoUsuario.OpcionPadre
                        });

                        permiso_anterior = permisoUsuario.Opcion;
                    }

                }
                //Se unen los permisos por perfil en uno solo/////***********************************






                if (listado_permiso_por_perfil_unificado.Count() > 0)
                {
                    foreach (var permisoPerfil in listado_permiso_por_perfil_unificado)
                    {
                        if (permisoPerfil.Activado || permisoPerfil.Anular || permisoPerfil.Editar || permisoPerfil.Eliminar || permisoPerfil.Gestion || permisoPerfil.Imprimir || permisoPerfil.Ingresar)
                        {
                            // agrega la opción en la lista de permisos del usuario
                            lista_permisos.Add(new PermisoUsuario
                            {
                                Activado = permisoPerfil.Activado,
                                Anular = permisoPerfil.Anular,
                                Editar = permisoPerfil.Editar,
                                Eliminar = permisoPerfil.Eliminar,
                                Gestion = permisoPerfil.Gestion,
                                Imprimir = permisoPerfil.Imprimir,
                                Ingresar = permisoPerfil.Ingresar,
                                Aplicacion = permisoPerfil.Aplicacion,
                                Opcion = permisoPerfil.Opcion,
                                Descripcion = permisoPerfil.Descripcion,
                                StrClaseCss = permisoPerfil.StrClaseCss,
                                StrUrl = permisoPerfil.StrUrl,
                                OpcionPadre = permisoPerfil.OpcionPadre
                            });
                        }
                    }
                }

                return lista_permisos.Where(p => p.Activado).OrderBy(x => x.Opcion).ToList();
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="StrIdUsuario"></param>
        /// <param name="opcion_usuario"></param>
        /// <param name="periodo_de_gracia"></param>
        /// <returns></returns>
        public List<PermisoUsuario> ConsultarPorUsuario(string StrIdUsuario, List<string> opcion_usuario, bool periodo_de_gracia = false)
        {
            try
            {
                List<PermisoUsuario> lista_permisos = (from OpcUsuario in context.TblOpcXUsuario
                                                       join Opcion in context.TblOpciones on OpcUsuario.Opcion equals Opcion.IdOpcion
                                                       where OpcUsuario.Usuario.Equals(StrIdUsuario)
                                                       && OpcUsuario.Activado == true
                                                       && opcion_usuario.Contains(OpcUsuario.Opcion)
                                                       select new PermisoUsuario
                                                       {
                                                           Activado = OpcUsuario.Activado,
                                                           Anular = OpcUsuario.Anular,
                                                           Editar = OpcUsuario.Editar,
                                                           Eliminar = OpcUsuario.Eliminar,
                                                           Gestion = OpcUsuario.Gestion,
                                                           Imprimir = OpcUsuario.Imprimir,
                                                           Ingresar = OpcUsuario.Ingresar,
                                                           Opcion = OpcUsuario.Opcion,
                                                           Aplicacion = Opcion.Aplicacion.ToString(),
                                                           Usuario = OpcUsuario.Usuario,
                                                           Descripcion = Opcion.Descripcion,
                                                           StrClaseCss = Opcion.StrClaseCss,
                                                           StrUrl = Opcion.StrUrl,
                                                           OpcionPadre = Opcion.OpcionPadre,
                                                           Edicion = Opcion.Edicion
                                                       }).ToList();

                List<PermisoPerfil> listadoPerfil = new List<PermisoPerfil>();

                // obtiene los perfiles del usuario 
                List<string> perfiles = (from OpcXprofile in context.TblOpcXPerfil
                                         join usuarioXPerfil in context.TblUsuariosXPerfil on OpcXprofile.Perfil equals usuarioXPerfil.Perfil
                                         where (usuarioXPerfil.Usuario.Equals(StrIdUsuario))
                                         && OpcXprofile.Aplicacion == this.autenticacion.App_Codigo
                                         select usuarioXPerfil.Perfil).Distinct().ToList();


                // recorre los perfiles del usuario para obtener permisos por perfil
                foreach (var item in perfiles)
                {

                    List<PermisoPerfil> lista_permisos_perfil = (from OpcPerfil in context.TblOpcXPerfil
                                                                 join Opcion in context.TblOpciones on OpcPerfil.Opcion equals Opcion.IdOpcion
                                                                 where (OpcPerfil.Perfil.Equals(item) || item.Equals("*"))
                                                                 && (opcion_usuario.Contains(OpcPerfil.Opcion))
                                                                 select new PermisoPerfil
                                                                 {
                                                                     Aplicacion = Opcion.Aplicacion.ToString(),
                                                                     Opcion = OpcPerfil.Opcion,
                                                                     Activado = OpcPerfil.Activado,
                                                                     Editar = OpcPerfil.Editar,
                                                                     Ingresar = OpcPerfil.Ingresar,
                                                                     Eliminar = OpcPerfil.Eliminar,
                                                                     Anular = OpcPerfil.Anular,
                                                                     Imprimir = OpcPerfil.Imprimir,
                                                                     Gestion = OpcPerfil.Gestion,
                                                                     Perfil = OpcPerfil.Perfil,
                                                                     Descripcion = Opcion.Descripcion,
                                                                     StrClaseCss = Opcion.StrClaseCss,
                                                                     StrUrl = Opcion.StrUrl,
                                                                     OpcionPadre = Opcion.OpcionPadre
                                                                 }).Distinct().ToList();

                    listadoPerfil.AddRange(lista_permisos_perfil);
                }

                List<PermisoPerfil> listadoPermisoPerfil = new List<PermisoPerfil>();

                // se unen los permisos por usuario y por perfil
                foreach (var permisoUsuario in lista_permisos)
                {
                    listadoPermisoPerfil = listadoPerfil.Where(_opcion => _opcion.Opcion.Equals(permisoUsuario.Opcion)).ToList();

                    foreach (var permisoPerfil in listadoPermisoPerfil)
                    {
                        if (!permisoUsuario.Activado && permisoPerfil.Activado)
                            permisoUsuario.Activado = true;

                        if (!permisoUsuario.Anular && permisoPerfil.Anular)
                            permisoUsuario.Anular = true;

                        if (!permisoUsuario.Editar && permisoPerfil.Editar)
                            permisoUsuario.Editar = true;

                        if (!permisoUsuario.Eliminar && permisoPerfil.Eliminar)
                            permisoUsuario.Eliminar = true;

                        if (!permisoUsuario.Gestion && permisoPerfil.Gestion)
                            permisoUsuario.Gestion = true;

                        if (!permisoUsuario.Imprimir && permisoPerfil.Imprimir)
                            permisoUsuario.Imprimir = true;

                        if (!permisoUsuario.Ingresar && permisoPerfil.Ingresar)
                            permisoUsuario.Ingresar = true;

                        listadoPerfil.Remove(permisoPerfil);
                    }
                }

                //Se unen los permisos por perfil en uno solo
                string permiso_anterior = string.Empty;
                List<PermisoPerfil> listado_permiso_por_perfil_unificado = new List<PermisoPerfil>();
                foreach (var permisoUsuario in listadoPerfil.OrderBy(x => x.Opcion))
                {
                    if (!permisoUsuario.Opcion.Equals(permiso_anterior))
                    {
                        listadoPermisoPerfil = listadoPerfil.Where(_opcion => _opcion.Opcion.Equals(permisoUsuario.Opcion)).ToList();

                        foreach (var permisoPerfil in listadoPermisoPerfil)
                        {
                            if (!permisoUsuario.Activado && permisoPerfil.Activado)
                                permisoUsuario.Activado = true;

                            if (!permisoUsuario.Anular && permisoPerfil.Anular)
                                permisoUsuario.Anular = true;

                            if (!permisoUsuario.Editar && permisoPerfil.Editar)
                                permisoUsuario.Editar = true;

                            if (!permisoUsuario.Eliminar && permisoPerfil.Eliminar)
                                permisoUsuario.Eliminar = true;

                            if (!permisoUsuario.Gestion && permisoPerfil.Gestion)
                                permisoUsuario.Gestion = true;

                            if (!permisoUsuario.Imprimir && permisoPerfil.Imprimir)
                                permisoUsuario.Imprimir = true;

                            if (!permisoUsuario.Ingresar && permisoPerfil.Ingresar)
                                permisoUsuario.Ingresar = true;

                            listadoPerfil.Remove(permisoPerfil);
                        }

                        listado_permiso_por_perfil_unificado.Add(new PermisoPerfil
                        {
                            Activado = permisoUsuario.Activado,
                            Anular = permisoUsuario.Anular,
                            Editar = permisoUsuario.Editar,
                            Eliminar = permisoUsuario.Eliminar,
                            Gestion = permisoUsuario.Gestion,
                            Imprimir = permisoUsuario.Imprimir,
                            Ingresar = permisoUsuario.Ingresar,
                            Aplicacion = permisoUsuario.Aplicacion,
                            Opcion = permisoUsuario.Opcion,
                            Descripcion = permisoUsuario.Descripcion,
                            StrClaseCss = permisoUsuario.StrClaseCss,
                            StrUrl = permisoUsuario.StrUrl,
                            OpcionPadre = permisoUsuario.OpcionPadre
                        });

                        permiso_anterior = permisoUsuario.Opcion;
                    }
                }

                //Se unen los permisos por perfil en uno solo
                if (listado_permiso_por_perfil_unificado.Count() > 0)
                {
                    foreach (var permisoPerfil in listado_permiso_por_perfil_unificado)
                    {
                        if (permisoPerfil.Activado || permisoPerfil.Anular || permisoPerfil.Editar || permisoPerfil.Eliminar ||
                            permisoPerfil.Gestion || permisoPerfil.Imprimir || permisoPerfil.Ingresar)
                        {
                            // agrega la opción en la lista de permisos del usuario
                            lista_permisos.Add(new PermisoUsuario
                            {
                                Activado = permisoPerfil.Activado,
                                Anular = permisoPerfil.Anular,
                                Editar = permisoPerfil.Editar,
                                Eliminar = permisoPerfil.Eliminar,
                                Gestion = permisoPerfil.Gestion,
                                Imprimir = permisoPerfil.Imprimir,
                                Ingresar = permisoPerfil.Ingresar,
                                Aplicacion = permisoPerfil.Aplicacion,
                                Opcion = permisoPerfil.Opcion,
                                Descripcion = permisoPerfil.Descripcion,
                                StrClaseCss = permisoPerfil.StrClaseCss,
                                StrUrl = permisoPerfil.StrUrl,
                                OpcionPadre = permisoPerfil.OpcionPadre
                            });
                        }
                    }
                }

                return lista_permisos.OrderBy(x => x.Opcion).ToList();
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public List<PermisoUsuario> ConsultarPorDependencia(string StrIdUsuario, string codigo_dependencia)
        {
            try
            {

                List<PermisoUsuario> lista_permisos = (from OpcUsuario in context.TblOpcXUsuario
                                                       join Opcion in context.TblOpciones on OpcUsuario.Opcion equals Opcion.IdOpcion
                                                       where OpcUsuario.Usuario.Equals(StrIdUsuario)
                                                       //&& OpcUsuario.Activado == true
                                                       && OpcUsuario.TblOpciones.Menu.Equals("Ppal")
                                                       && Opcion.OpcionPadre.Equals(codigo_dependencia)
                                                       && Opcion.Aplicacion == this.autenticacion.App_Codigo
                                                       && Opcion.Edicion <= this.autenticacion.App_Edicion_Codigo
                                                       && !string.IsNullOrEmpty(Opcion.StrClaseCss)
                                                       select new PermisoUsuario
                                                       {
                                                           Activado = OpcUsuario.Activado,
                                                           Anular = OpcUsuario.Anular,
                                                           Editar = OpcUsuario.Editar,
                                                           Eliminar = OpcUsuario.Eliminar,
                                                           Gestion = OpcUsuario.Gestion,
                                                           Imprimir = OpcUsuario.Imprimir,
                                                           Ingresar = OpcUsuario.Ingresar,
                                                           Opcion = OpcUsuario.Opcion,
                                                           Aplicacion = Opcion.Aplicacion.ToString(),
                                                           Usuario = OpcUsuario.Usuario,
                                                           Descripcion = Opcion.Descripcion,
                                                           StrClaseCss = Opcion.StrClaseCss,
                                                           StrUrl = Opcion.StrUrl,
                                                           OpcionPadre = Opcion.OpcionPadre
                                                       }).ToList();

                List<PermisoPerfil> listadoPerfil = new List<PermisoPerfil>();

                // obtiene los perfiles del usuario 
                List<string> perfiles = (from OpcXprofile in context.TblOpcXPerfil
                                         join usuarioXPerfil in context.TblUsuariosXPerfil on OpcXprofile.Perfil equals usuarioXPerfil.Perfil
                                         where (usuarioXPerfil.Usuario.Equals(StrIdUsuario))
                                         && OpcXprofile.Aplicacion == this.autenticacion.App_Codigo
                                         select usuarioXPerfil.Perfil).Distinct().ToList();


                // recorre los perfiles del usuario para obtener permisos por perfil
                foreach (var item in perfiles)
                {

                    var permisos_perfil = (from OpcPerfil in context.TblOpcXPerfil
                                           join Opcion in context.TblOpciones on OpcPerfil.Opcion equals Opcion.IdOpcion
                                           where (OpcPerfil.Perfil.Equals(item) || item.Equals("*"))
                                           && Opcion.OpcionPadre.Equals(codigo_dependencia)
                                           && OpcPerfil.Aplicacion == this.autenticacion.App_Codigo
                                           && Opcion.Menu.Equals("Ppal")
                                           && Opcion.Edicion <= this.autenticacion.App_Edicion_Codigo // edición de la aplicación en ejecución
                                           && !string.IsNullOrEmpty(Opcion.StrClaseCss)
                                           select new PermisoPerfil
                                           {
                                               Aplicacion = Opcion.Aplicacion.ToString(),
                                               Opcion = OpcPerfil.Opcion,
                                               Activado = OpcPerfil.Activado,
                                               Editar = OpcPerfil.Editar,
                                               Ingresar = OpcPerfil.Ingresar,
                                               Eliminar = OpcPerfil.Eliminar,
                                               Anular = OpcPerfil.Anular,
                                               Imprimir = OpcPerfil.Imprimir,
                                               Gestion = OpcPerfil.Gestion,
                                               Perfil = OpcPerfil.Perfil,
                                               Descripcion = Opcion.Descripcion,
                                               StrClaseCss = Opcion.StrClaseCss,
                                               StrUrl = Opcion.StrUrl,
                                               OpcionPadre = Opcion.OpcionPadre
                                           }).Distinct().ToList();

                    if (permisos_perfil != null && permisos_perfil.Count > 0)
                        listadoPerfil.AddRange(permisos_perfil);
                }


                List<PermisoPerfil> listadoPermisoPerfil = new List<PermisoPerfil>();

                // se unen los permisos por usuario y por perfil
                foreach (var permisoUsuario in lista_permisos)
                {
                    //listadoPermisoPerfil = listadoPerfil.Where(_opcion => _opcion.Opcion.Equals(permisoUsuario.Opcion) && _opcion.Aplicacion.Equals(permisoUsuario.Aplicacion)).ToList();
                    listadoPermisoPerfil = listadoPerfil.Where(_opcion => _opcion.Opcion.Equals(permisoUsuario.Opcion)).ToList();

                    foreach (var permisoPerfil in listadoPermisoPerfil)
                    {
                        if (!permisoUsuario.Activado && permisoPerfil.Activado)
                            permisoUsuario.Activado = true;

                        if (!permisoUsuario.Anular && permisoPerfil.Anular)
                            permisoUsuario.Anular = true;

                        if (!permisoUsuario.Editar && permisoPerfil.Editar)
                            permisoUsuario.Editar = true;

                        if (!permisoUsuario.Eliminar && permisoPerfil.Eliminar)
                            permisoUsuario.Eliminar = true;

                        if (!permisoUsuario.Gestion && permisoPerfil.Gestion)
                            permisoUsuario.Gestion = true;

                        if (!permisoUsuario.Imprimir && permisoPerfil.Imprimir)
                            permisoUsuario.Imprimir = true;

                        if (!permisoUsuario.Ingresar && permisoPerfil.Ingresar)
                            permisoUsuario.Ingresar = true;

                        listadoPerfil.Remove(permisoPerfil);
                    }
                }


                //Se unen los permisos por perfil en uno solo/////*******************************
                string permiso_anterior = string.Empty;
                List<PermisoPerfil> listado_permiso_por_perfil_unificado = new List<PermisoPerfil>();
                foreach (var permisoUsuario in listadoPerfil.OrderBy(x => x.Opcion))
                {
                    if (!permisoUsuario.Opcion.Equals(permiso_anterior))
                    {
                        listadoPermisoPerfil = listadoPerfil.Where(_opcion => _opcion.Opcion.Equals(permisoUsuario.Opcion)).ToList();

                        foreach (var permisoPerfil in listadoPermisoPerfil)
                        {
                            if (!permisoUsuario.Activado && permisoPerfil.Activado)
                                permisoUsuario.Activado = true;

                            if (!permisoUsuario.Anular && permisoPerfil.Anular)
                                permisoUsuario.Anular = true;

                            if (!permisoUsuario.Editar && permisoPerfil.Editar)
                                permisoUsuario.Editar = true;

                            if (!permisoUsuario.Eliminar && permisoPerfil.Eliminar)
                                permisoUsuario.Eliminar = true;

                            if (!permisoUsuario.Gestion && permisoPerfil.Gestion)
                                permisoUsuario.Gestion = true;

                            if (!permisoUsuario.Imprimir && permisoPerfil.Imprimir)
                                permisoUsuario.Imprimir = true;

                            if (!permisoUsuario.Ingresar && permisoPerfil.Ingresar)
                                permisoUsuario.Ingresar = true;

                            listadoPerfil.Remove(permisoPerfil);
                        }

                        listado_permiso_por_perfil_unificado.Add(new PermisoPerfil
                        {
                            Activado = permisoUsuario.Activado,
                            Anular = permisoUsuario.Anular,
                            Editar = permisoUsuario.Editar,
                            Eliminar = permisoUsuario.Eliminar,
                            Gestion = permisoUsuario.Gestion,
                            Imprimir = permisoUsuario.Imprimir,
                            Ingresar = permisoUsuario.Ingresar,
                            Aplicacion = permisoUsuario.Aplicacion,
                            Opcion = permisoUsuario.Opcion,
                            Descripcion = permisoUsuario.Descripcion,
                            StrClaseCss = permisoUsuario.StrClaseCss,
                            StrUrl = permisoUsuario.StrUrl,
                            OpcionPadre = permisoUsuario.OpcionPadre
                        });

                        permiso_anterior = permisoUsuario.Opcion;
                    }

                }
                //Se unen los permisos por perfil en uno solo/////***********************************






                if (listado_permiso_por_perfil_unificado.Count() > 0)
                {
                    foreach (var permisoPerfil in listado_permiso_por_perfil_unificado)
                    {
                        if (permisoPerfil.Activado || permisoPerfil.Anular || permisoPerfil.Editar || permisoPerfil.Eliminar ||
                            permisoPerfil.Gestion || permisoPerfil.Imprimir || permisoPerfil.Ingresar)
                        {
                            // agrega la opción en la lista de permisos del usuario
                            lista_permisos.Add(new PermisoUsuario
                            {
                                Activado = permisoPerfil.Activado,
                                Anular = permisoPerfil.Anular,
                                Editar = permisoPerfil.Editar,
                                Eliminar = permisoPerfil.Eliminar,
                                Gestion = permisoPerfil.Gestion,
                                Imprimir = permisoPerfil.Imprimir,
                                Ingresar = permisoPerfil.Ingresar,
                                Aplicacion = permisoPerfil.Aplicacion,
                                Opcion = permisoPerfil.Opcion,
                                Descripcion = permisoPerfil.Descripcion,
                                StrClaseCss = permisoPerfil.StrClaseCss,
                                StrUrl = permisoPerfil.StrUrl,
                                OpcionPadre = permisoPerfil.OpcionPadre
                            });
                        }
                    }
                }

                return lista_permisos.Where(p => p.Activado).OrderBy(x => x.Opcion).ToList();
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public List<PermisoUsuario> ConsultarPorCodigo(string StrIdUsuario, string codigo)
        {
            try
            {

                List<PermisoUsuario> lista_permisos = (from OpcUsuario in context.TblOpcXUsuario
                                                       join Opcion in context.TblOpciones on OpcUsuario.Opcion equals Opcion.IdOpcion
                                                       where OpcUsuario.Usuario.Equals(StrIdUsuario)
                                                       //&& OpcUsuario.Activado == true
                                                       && OpcUsuario.Opcion.Equals(codigo)
                                                       && Opcion.Aplicacion == this.autenticacion.App_Codigo
                                                       && Opcion.Edicion <= this.autenticacion.App_Edicion_Codigo
                                                       select new PermisoUsuario
                                                       {
                                                           Activado = OpcUsuario.Activado,
                                                           Anular = OpcUsuario.Anular,
                                                           Editar = OpcUsuario.Editar,
                                                           Eliminar = OpcUsuario.Eliminar,
                                                           Gestion = OpcUsuario.Gestion,
                                                           Imprimir = OpcUsuario.Imprimir,
                                                           Ingresar = OpcUsuario.Ingresar,
                                                           Opcion = OpcUsuario.Opcion,
                                                           Aplicacion = Opcion.Aplicacion.ToString(),
                                                           Usuario = OpcUsuario.Usuario,
                                                       }).ToList();

                List<PermisoPerfil> listadoPerfil = new List<PermisoPerfil>();

                // obtiene los perfiles del usuario 
                List<string> perfiles = (from OpcXprofile in context.TblOpcXPerfil
                                         join usuarioXPerfil in context.TblUsuariosXPerfil on OpcXprofile.Perfil equals usuarioXPerfil.Perfil
                                         where (usuarioXPerfil.Usuario.Equals(StrIdUsuario))
                                         && OpcXprofile.Aplicacion == this.autenticacion.App_Codigo
                                         select usuarioXPerfil.Perfil).Distinct().ToList();


                // recorre los perfiles del usuario para obtener permisos por perfil
                foreach (var item in perfiles)
                {

                    var permisos_perfil = (from OpcPerfil in context.TblOpcXPerfil
                                           join Opcion in context.TblOpciones on OpcPerfil.Opcion equals Opcion.IdOpcion
                                           where (OpcPerfil.Perfil.Equals(item) || item.Equals("*"))
                                           && OpcPerfil.Opcion.Equals(codigo)
                                           && Opcion.Aplicacion == this.autenticacion.App_Codigo
                                           && Opcion.Edicion <= this.autenticacion.App_Edicion_Codigo // edición de la aplicación en ejecución

                                           select new PermisoPerfil
                                           {
                                               Aplicacion = Opcion.Aplicacion.ToString(),
                                               Opcion = OpcPerfil.Opcion,
                                               Activado = OpcPerfil.Activado,
                                               Editar = OpcPerfil.Editar,
                                               Ingresar = OpcPerfil.Ingresar,
                                               Eliminar = OpcPerfil.Eliminar,
                                               Anular = OpcPerfil.Anular,
                                               Imprimir = OpcPerfil.Imprimir,
                                               Gestion = OpcPerfil.Gestion,
                                               Perfil = OpcPerfil.Perfil,
                                           }).Distinct().ToList();

                    if (permisos_perfil != null && permisos_perfil.Count > 0)
                        listadoPerfil.AddRange(permisos_perfil);
                }


                List<PermisoPerfil> listadoPermisoPerfil = new List<PermisoPerfil>();

                // se unen los permisos por usuario y por perfil
                foreach (var permisoUsuario in lista_permisos)
                {
                    //listadoPermisoPerfil = listadoPerfil.Where(_opcion => _opcion.Opcion.Equals(permisoUsuario.Opcion) && _opcion.Aplicacion.Equals(permisoUsuario.Aplicacion)).ToList();
                    listadoPermisoPerfil = listadoPerfil.Where(_opcion => _opcion.Opcion.Equals(permisoUsuario.Opcion)).ToList();

                    foreach (var permisoPerfil in listadoPermisoPerfil)
                    {
                        if (!permisoUsuario.Activado && permisoPerfil.Activado)
                            permisoUsuario.Activado = true;

                        if (!permisoUsuario.Anular && permisoPerfil.Anular)
                            permisoUsuario.Anular = true;

                        if (!permisoUsuario.Editar && permisoPerfil.Editar)
                            permisoUsuario.Editar = true;

                        if (!permisoUsuario.Eliminar && permisoPerfil.Eliminar)
                            permisoUsuario.Eliminar = true;

                        if (!permisoUsuario.Gestion && permisoPerfil.Gestion)
                            permisoUsuario.Gestion = true;

                        if (!permisoUsuario.Imprimir && permisoPerfil.Imprimir)
                            permisoUsuario.Imprimir = true;

                        if (!permisoUsuario.Ingresar && permisoPerfil.Ingresar)
                            permisoUsuario.Ingresar = true;

                        listadoPerfil.Remove(permisoPerfil);
                    }
                }


                //Se unen los permisos por perfil en uno solo/////*******************************
                string permiso_anterior = string.Empty;
                List<PermisoPerfil> listado_permiso_por_perfil_unificado = new List<PermisoPerfil>();
                foreach (var permisoUsuario in listadoPerfil.OrderBy(x => x.Opcion))
                {
                    if (!permisoUsuario.Opcion.Equals(permiso_anterior))
                    {
                        listadoPermisoPerfil = listadoPerfil.Where(_opcion => _opcion.Opcion.Equals(permisoUsuario.Opcion)).ToList();

                        foreach (var permisoPerfil in listadoPermisoPerfil)
                        {
                            if (!permisoUsuario.Activado && permisoPerfil.Activado)
                                permisoUsuario.Activado = true;

                            if (!permisoUsuario.Anular && permisoPerfil.Anular)
                                permisoUsuario.Anular = true;

                            if (!permisoUsuario.Editar && permisoPerfil.Editar)
                                permisoUsuario.Editar = true;

                            if (!permisoUsuario.Eliminar && permisoPerfil.Eliminar)
                                permisoUsuario.Eliminar = true;

                            if (!permisoUsuario.Gestion && permisoPerfil.Gestion)
                                permisoUsuario.Gestion = true;

                            if (!permisoUsuario.Imprimir && permisoPerfil.Imprimir)
                                permisoUsuario.Imprimir = true;

                            if (!permisoUsuario.Ingresar && permisoPerfil.Ingresar)
                                permisoUsuario.Ingresar = true;

                            listadoPerfil.Remove(permisoPerfil);
                        }

                        listado_permiso_por_perfil_unificado.Add(new PermisoPerfil
                        {
                            Activado = permisoUsuario.Activado,
                            Anular = permisoUsuario.Anular,
                            Editar = permisoUsuario.Editar,
                            Eliminar = permisoUsuario.Eliminar,
                            Gestion = permisoUsuario.Gestion,
                            Imprimir = permisoUsuario.Imprimir,
                            Ingresar = permisoUsuario.Ingresar,
                            Aplicacion = permisoUsuario.Aplicacion,
                            Opcion = permisoUsuario.Opcion,
                            Descripcion = permisoUsuario.Descripcion,
                            StrClaseCss = permisoUsuario.StrClaseCss,
                            StrUrl = permisoUsuario.StrUrl,
                            OpcionPadre = permisoUsuario.OpcionPadre
                        });

                        permiso_anterior = permisoUsuario.Opcion;
                    }

                }
                //Se unen los permisos por perfil en uno solo/////***********************************

                if (listado_permiso_por_perfil_unificado.Count() > 0)
                {
                    foreach (var permisoPerfil in listado_permiso_por_perfil_unificado)
                    {
                        if (permisoPerfil.Activado || permisoPerfil.Anular || permisoPerfil.Editar || permisoPerfil.Eliminar ||
                            permisoPerfil.Gestion || permisoPerfil.Imprimir || permisoPerfil.Ingresar)
                        {
                            // agrega la opción en la lista de permisos del usuario
                            lista_permisos.Add(new PermisoUsuario
                            {
                                Activado = permisoPerfil.Activado,
                                Anular = permisoPerfil.Anular,
                                Editar = permisoPerfil.Editar,
                                Eliminar = permisoPerfil.Eliminar,
                                Gestion = permisoPerfil.Gestion,
                                Imprimir = permisoPerfil.Imprimir,
                                Ingresar = permisoPerfil.Ingresar,
                                Aplicacion = permisoPerfil.Aplicacion,
                                Opcion = permisoPerfil.Opcion,
                                Descripcion = permisoPerfil.Descripcion,
                                StrClaseCss = permisoPerfil.StrClaseCss,
                                StrUrl = permisoPerfil.StrUrl,
                                OpcionPadre = permisoPerfil.OpcionPadre
                            });
                        }
                    }
                }

                return lista_permisos.Where(p => p.Activado).OrderBy(x => x.Opcion).ToList();
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        public List<string> codigos_excluidos = new List<string>
        {
            "23102114",
            "2310531",
            "2420531",
            "2530531",
            "2640531",
            "26402130",
            "26402131",
            "26402132",
            "26402133",
            "26402134",
            "26402135",
            "26402136",
            "26402111",
            "2810531"
        };

        public List<PermisoPerfil> ObtenerPorPerfil(string perfil, bool es_servicio = false, string opcion_usuario = "*", bool periodo_de_gracia = false)
        {
            try
            {

                // obtiene aplicaciones relacionadas
                //List<int> ids_apps = ObtenerAplicacionesRelacionadas(this.autenticacion.App_Codigo);

                List<PermisoPerfil> listadoPerfil =
                        (from OpcPerfil in context.TblOpcXPerfil
                         join Opcion in context.TblOpciones on OpcPerfil.Opcion equals Opcion.IdOpcion
                         where (OpcPerfil.Perfil.Equals(perfil) || perfil.Equals("*"))
                         && (Opcion.IdOpcion.Equals(opcion_usuario) || opcion_usuario.Equals("*"))
                         //&& ids_apps.Contains(Opcion.Aplicacion) // opción de aplicación relacionada
                         && OpcPerfil.Aplicacion == this.autenticacion.App_Codigo
                         && Opcion.Menu.Equals("Ppal")
                         && Opcion.Edicion <= this.autenticacion.App_Edicion_Codigo // edición de la aplicación en ejecución
                                                                                    //&& !string.IsNullOrEmpty(Opcion.StrClaseCss)
                         && (codigos_excluidos.Contains(opcion_usuario) || !string.IsNullOrEmpty(Opcion.StrClaseCss))
                         select new PermisoPerfil
                         {
                             Aplicacion = Opcion.Aplicacion.ToString(),
                             Opcion = OpcPerfil.Opcion,
                             Activado = OpcPerfil.Activado,
                             Editar = (periodo_de_gracia) ? false : OpcPerfil.Editar,
                             Ingresar = (periodo_de_gracia) ? false : OpcPerfil.Ingresar,
                             Eliminar = (periodo_de_gracia) ? false : OpcPerfil.Eliminar,
                             Anular = (periodo_de_gracia) ? false : OpcPerfil.Anular,
                             Imprimir = (periodo_de_gracia) ? false : OpcPerfil.Imprimir,
                             Gestion = (periodo_de_gracia) ? false : OpcPerfil.Gestion,
                             Perfil = OpcPerfil.Perfil,
                             Descripcion = Opcion.Descripcion,
                             StrClaseCss = Opcion.StrClaseCss,
                             StrUrl = Opcion.StrUrl,
                             OpcionPadre = Opcion.OpcionPadre
                         }).Distinct().ToList();


                return listadoPerfil;
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }
        }

        /// <summary>
        /// Obtiene una opción de permiso por usuario
        /// </summary>
        /// <param name="StrIdUsuario"></param>
        /// <param name="Opcion"></param>
        /// <returns></returns>
        public TblOpcXUsuario Consultar(string StrIdUsuario, string Opcion)
        {
            try
            {
                // obtiene aplicaciones relacionadas
                //List<int> ids_apps = ObtenerAplicacionesRelacionadas(this.autenticacion.App_Codigo);

                var datos = (from opciones_por_usuario in context.TblOpcXUsuario.AsNoTracking()
                             join opciones in context.TblOpciones.AsNoTracking() on opciones_por_usuario.Opcion equals opciones.IdOpcion
                             where opciones_por_usuario.Usuario.Equals(StrIdUsuario)
                             && opciones_por_usuario.Opcion.Equals(Opcion)
                             //&& ids_apps.Contains(opciones.Aplicacion) // opción de aplicación relacionada
                             && opciones_por_usuario.Aplicacion == this.autenticacion.App_Codigo
                              && opciones.Edicion <= this.autenticacion.App_Edicion_Codigo // edición de la aplicación en ejecución
                             select opciones_por_usuario).FirstOrDefault();

                return datos;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }



        /// <summary>
        /// Retorna la lista de opciones y permisos de un usuario especifico para crear el Treeview
        /// CONSULTA PARA ASIGNAR PERMISOS AL USUARIO
        /// </summary>
        /// <param name="usuario">usuario</param>
        /// <returns></returns>
        public object Consultar(string usuario)
        {
            try
            {
                var datos = (from opciones_por_usuario in context.TblOpcXUsuario
                             join opciones in context.TblOpciones on opciones_por_usuario.Opcion equals opciones.IdOpcion
                             where opciones_por_usuario.Usuario.Equals(usuario)
                             && opciones.Aplicacion == this.autenticacion.App_Codigo // opción de aplicación relacionada
                             && opciones.Edicion <= this.autenticacion.App_Edicion_Codigo // edición de la aplicación en ejecución
                             && !string.IsNullOrEmpty(opciones.StrClaseCss)
                             select new
                             {
                                 Codigo = opciones.IdOpcion,
                                 Dependencia = opciones.OpcionPadre,
                                 opciones.Descripcion,
                                 opciones_por_usuario.Aplicacion,
                                 opciones_por_usuario.Activado,
                                 opciones_por_usuario.Editar,
                                 opciones_por_usuario.Ingresar,
                                 opciones_por_usuario.Anular,
                                 opciones_por_usuario.Imprimir,
                                 opciones_por_usuario.Gestion,
                                 opciones_por_usuario.Servicios,
                                 opciones_por_usuario.Eliminar,

                             }).ToList();

                return (datos.Count() == 0) ? null : datos;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }


        /// <summary>
        /// Retorna la lista de opciones y permisos de un usuario especifico
        /// </summary>
        /// <returns></returns>
        public object ConsultarOpcionesPorDefecto(string usuario)
        {
            try
            {
                var todas_opciones = (from opciones in context.TblOpciones
                                      where opciones.Aplicacion == this.autenticacion.App_Codigo // opción de aplicación relacionada
                                      && opciones.Edicion <= this.autenticacion.App_Edicion_Codigo // edición de la aplicación en ejecución
                                      select new PermisoUsuario
                                      {
                                          Aplicacion = opciones.Aplicacion.ToString(),
                                          Opcion = opciones.IdOpcion,
                                          OpcionPadre = opciones.OpcionPadre,
                                          Descripcion = opciones.Descripcion,
                                          Activado = false,
                                          Editar = false,
                                          Ingresar = false,
                                          Anular = false,
                                          Imprimir = false,
                                          Gestion = false,
                                          Servicios = false,
                                          Eliminar = false,
                                      }).ToList();

                var usuario_opciones = (from opciones_por_usuario in context.TblOpcXUsuario
                                        join opciones in context.TblOpciones on opciones_por_usuario.Opcion equals opciones.IdOpcion
                                        where opciones_por_usuario.Usuario.Equals(usuario)
                                        && opciones.Aplicacion == this.autenticacion.App_Codigo
                                        && opciones.Edicion <= this.autenticacion.App_Edicion_Codigo
                                        select new PermisoUsuario
                                        {
                                            Aplicacion = opciones_por_usuario.Aplicacion.ToString(),
                                            Opcion = opciones.IdOpcion,
                                            OpcionPadre = opciones.OpcionPadre,
                                            Descripcion = opciones.Descripcion,
                                            Activado = opciones_por_usuario.Activado,
                                            Editar = opciones_por_usuario.Editar,
                                            Ingresar = opciones_por_usuario.Ingresar,
                                            Anular = opciones_por_usuario.Anular,
                                            Imprimir = opciones_por_usuario.Imprimir,
                                            Gestion = opciones_por_usuario.Gestion,
                                            Servicios = opciones_por_usuario.Servicios,
                                            Eliminar = opciones_por_usuario.Eliminar,
                                        }).ToList();

                PermisoUsuario Permiso_Usuario = new PermisoUsuario();

                List<PermisoUsuario> Lista_Permiso_Usuario = new List<PermisoUsuario>();

                List<objetoPermisosUsuario> Lista_retorno = new List<objetoPermisosUsuario>();
                objetoPermisosUsuario retorno = new objetoPermisosUsuario();

                foreach (var opcion_Usuario in todas_opciones)
                {
                    retorno = new objetoPermisosUsuario();
                    retorno.Codigo = opcion_Usuario.Opcion;
                    retorno.Dependencia = opcion_Usuario.OpcionPadre;
                    retorno.Descripcion = opcion_Usuario.Descripcion;
                    retorno.Aplicacion = opcion_Usuario.Aplicacion;
                    retorno.Activado = opcion_Usuario.Activado;
                    retorno.Editar = opcion_Usuario.Editar;
                    retorno.Ingresar = opcion_Usuario.Ingresar;
                    retorno.Anular = opcion_Usuario.Anular;
                    retorno.Imprimir = opcion_Usuario.Imprimir;
                    retorno.Gestion = opcion_Usuario.Gestion;
                    retorno.Servicios = opcion_Usuario.Servicios;
                    retorno.Eliminar = opcion_Usuario.Eliminar;

                    Permiso_Usuario = usuario_opciones.Where(x => x.Opcion == opcion_Usuario.Opcion).FirstOrDefault();

                    if (Permiso_Usuario != null)
                    {
                        if (Permiso_Usuario.Activado)
                            retorno.Activado = true;

                        if (Permiso_Usuario.Anular)
                            retorno.Anular = true;

                        if (Permiso_Usuario.Editar)
                            retorno.Editar = true;

                        if (Permiso_Usuario.Eliminar)
                            retorno.Eliminar = true;

                        if (Permiso_Usuario.Gestion)
                            retorno.Gestion = true;

                        if (Permiso_Usuario.Imprimir)
                            retorno.Imprimir = true;

                        if (Permiso_Usuario.Ingresar)
                            retorno.Ingresar = true;

                        if (Permiso_Usuario.Servicios)
                            retorno.Servicios = true;
                    }

                    Lista_retorno.Add(retorno);
                }

                return Lista_retorno;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// Consulta por codigo sin validar aplicativo, se usa para el visor gerencial
        /// </summary>
        /// <param name="StrIdUsuario"></param>
        /// <param name="codigo"></param>
        /// <returns></returns>
        public List<PermisoUsuario> ConsultarPorCodigoReportes(string StrIdUsuario, string codigo)
        {
            try
            {

                List<PermisoUsuario> lista_permisos = (from OpcUsuario in context.TblOpcXUsuario
                                                       join Opcion in context.TblOpciones on OpcUsuario.Opcion equals Opcion.IdOpcion
                                                       where OpcUsuario.Usuario.Equals(StrIdUsuario)
                                                       && OpcUsuario.Activado == true
                                                       && OpcUsuario.Opcion.Equals(codigo)
                                                       && Opcion.Edicion <= this.autenticacion.App_Edicion_Codigo
                                                       select new PermisoUsuario
                                                       {
                                                           Activado = OpcUsuario.Activado,
                                                           Anular = OpcUsuario.Anular,
                                                           Editar = OpcUsuario.Editar,
                                                           Eliminar = OpcUsuario.Eliminar,
                                                           Gestion = OpcUsuario.Gestion,
                                                           Imprimir = OpcUsuario.Imprimir,
                                                           Ingresar = OpcUsuario.Ingresar,
                                                           Opcion = OpcUsuario.Opcion,
                                                           Aplicacion = Opcion.Aplicacion.ToString(),
                                                           Usuario = OpcUsuario.Usuario,
                                                       }).ToList();

                List<PermisoPerfil> listadoPerfil = new List<PermisoPerfil>();

                // obtiene los perfiles del usuario 
                List<string> perfiles = (from OpcXprofile in context.TblOpcXPerfil
                                         join usuarioXPerfil in context.TblUsuariosXPerfil on OpcXprofile.Perfil equals usuarioXPerfil.Perfil
                                         where (usuarioXPerfil.Usuario.Equals(StrIdUsuario))
                                         && OpcXprofile.Aplicacion == this.autenticacion.App_Codigo
                                         select usuarioXPerfil.Perfil).Distinct().ToList();


                // recorre los perfiles del usuario para obtener permisos por perfil
                foreach (var item in perfiles)
                {

                    var permisos_perfil = (from OpcPerfil in context.TblOpcXPerfil
                                           join Opcion in context.TblOpciones on OpcPerfil.Opcion equals Opcion.IdOpcion
                                           where (OpcPerfil.Perfil.Equals(item) || item.Equals("*"))
                                           && OpcPerfil.Opcion.Equals(codigo)
                                           && Opcion.Edicion <= this.autenticacion.App_Edicion_Codigo // edición de la aplicación en ejecución

                                           select new PermisoPerfil
                                           {
                                               Aplicacion = Opcion.Aplicacion.ToString(),
                                               Opcion = OpcPerfil.Opcion,
                                               Activado = OpcPerfil.Activado,
                                               Editar = OpcPerfil.Editar,
                                               Ingresar = OpcPerfil.Ingresar,
                                               Eliminar = OpcPerfil.Eliminar,
                                               Anular = OpcPerfil.Anular,
                                               Imprimir = OpcPerfil.Imprimir,
                                               Gestion = OpcPerfil.Gestion,
                                               Perfil = OpcPerfil.Perfil,
                                           }).Distinct().ToList();

                    if (permisos_perfil != null && permisos_perfil.Count > 0)
                        listadoPerfil.AddRange(permisos_perfil);
                }


                List<PermisoPerfil> listadoPermisoPerfil = new List<PermisoPerfil>();

                // se unen los permisos por usuario y por perfil
                foreach (var permisoUsuario in lista_permisos)
                {
                    //listadoPermisoPerfil = listadoPerfil.Where(_opcion => _opcion.Opcion.Equals(permisoUsuario.Opcion) && _opcion.Aplicacion.Equals(permisoUsuario.Aplicacion)).ToList();
                    listadoPermisoPerfil = listadoPerfil.Where(_opcion => _opcion.Opcion.Equals(permisoUsuario.Opcion)).ToList();

                    foreach (var permisoPerfil in listadoPermisoPerfil)
                    {
                        if (!permisoUsuario.Activado && permisoPerfil.Activado)
                            permisoUsuario.Activado = true;

                        if (!permisoUsuario.Anular && permisoPerfil.Anular)
                            permisoUsuario.Anular = true;

                        if (!permisoUsuario.Editar && permisoPerfil.Editar)
                            permisoUsuario.Editar = true;

                        if (!permisoUsuario.Eliminar && permisoPerfil.Eliminar)
                            permisoUsuario.Eliminar = true;

                        if (!permisoUsuario.Gestion && permisoPerfil.Gestion)
                            permisoUsuario.Gestion = true;

                        if (!permisoUsuario.Imprimir && permisoPerfil.Imprimir)
                            permisoUsuario.Imprimir = true;

                        if (!permisoUsuario.Ingresar && permisoPerfil.Ingresar)
                            permisoUsuario.Ingresar = true;

                        listadoPerfil.Remove(permisoPerfil);
                    }
                }


                //Se unen los permisos por perfil en uno solo/////*******************************
                string permiso_anterior = string.Empty;
                List<PermisoPerfil> listado_permiso_por_perfil_unificado = new List<PermisoPerfil>();
                foreach (var permisoUsuario in listadoPerfil.OrderBy(x => x.Opcion))
                {
                    if (!permisoUsuario.Opcion.Equals(permiso_anterior))
                    {
                        listadoPermisoPerfil = listadoPerfil.Where(_opcion => _opcion.Opcion.Equals(permisoUsuario.Opcion)).ToList();

                        foreach (var permisoPerfil in listadoPermisoPerfil)
                        {
                            if (!permisoUsuario.Activado && permisoPerfil.Activado)
                                permisoUsuario.Activado = true;

                            if (!permisoUsuario.Anular && permisoPerfil.Anular)
                                permisoUsuario.Anular = true;

                            if (!permisoUsuario.Editar && permisoPerfil.Editar)
                                permisoUsuario.Editar = true;

                            if (!permisoUsuario.Eliminar && permisoPerfil.Eliminar)
                                permisoUsuario.Eliminar = true;

                            if (!permisoUsuario.Gestion && permisoPerfil.Gestion)
                                permisoUsuario.Gestion = true;

                            if (!permisoUsuario.Imprimir && permisoPerfil.Imprimir)
                                permisoUsuario.Imprimir = true;

                            if (!permisoUsuario.Ingresar && permisoPerfil.Ingresar)
                                permisoUsuario.Ingresar = true;

                            listadoPerfil.Remove(permisoPerfil);
                        }

                        listado_permiso_por_perfil_unificado.Add(new PermisoPerfil
                        {
                            Activado = permisoUsuario.Activado,
                            Anular = permisoUsuario.Anular,
                            Editar = permisoUsuario.Editar,
                            Eliminar = permisoUsuario.Eliminar,
                            Gestion = permisoUsuario.Gestion,
                            Imprimir = permisoUsuario.Imprimir,
                            Ingresar = permisoUsuario.Ingresar,
                            Aplicacion = permisoUsuario.Aplicacion,
                            Opcion = permisoUsuario.Opcion,
                            Descripcion = permisoUsuario.Descripcion,
                            StrClaseCss = permisoUsuario.StrClaseCss,
                            StrUrl = permisoUsuario.StrUrl,
                            OpcionPadre = permisoUsuario.OpcionPadre
                        });

                        permiso_anterior = permisoUsuario.Opcion;
                    }

                }
                //Se unen los permisos por perfil en uno solo/////***********************************

                if (listado_permiso_por_perfil_unificado.Count() > 0)
                {
                    foreach (var permisoPerfil in listado_permiso_por_perfil_unificado)
                    {
                        if (permisoPerfil.Activado || permisoPerfil.Anular || permisoPerfil.Editar || permisoPerfil.Eliminar ||
                            permisoPerfil.Gestion || permisoPerfil.Imprimir || permisoPerfil.Ingresar)
                        {
                            // agrega la opción en la lista de permisos del usuario
                            lista_permisos.Add(new PermisoUsuario
                            {
                                Activado = permisoPerfil.Activado,
                                Anular = permisoPerfil.Anular,
                                Editar = permisoPerfil.Editar,
                                Eliminar = permisoPerfil.Eliminar,
                                Gestion = permisoPerfil.Gestion,
                                Imprimir = permisoPerfil.Imprimir,
                                Ingresar = permisoPerfil.Ingresar,
                                Aplicacion = permisoPerfil.Aplicacion,
                                Opcion = permisoPerfil.Opcion,
                                Descripcion = permisoPerfil.Descripcion,
                                StrClaseCss = permisoPerfil.StrClaseCss,
                                StrUrl = permisoPerfil.StrUrl,
                                OpcionPadre = permisoPerfil.OpcionPadre
                            });
                        }
                    }
                }

                return lista_permisos.OrderBy(x => x.Opcion).ToList();
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }




        /// <summary>
        /// Obtiene la lista de informes disponibles por usuario
        /// </summary>
        /// <param name="usuario"></param>
        /// <returns></returns>
        public List<PermisoUsuario> ConsultarListaInformes(string usuario, string informes)
        {
            try
            {
                // obtiene aplicaciones relacionadas
                List<PermisoUsuario> datos = ConsultarPorUsuario(usuario, "*");

                List<PermisoUsuario> resultado = new List<PermisoUsuario>();
                foreach (var item in datos)
                {
                    if (item.OpcionPadre == informes)
                    {
                        resultado.Add(item);
                    }
                }

                return resultado;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(exception.Message, exception.InnerException);
            }
        }

        /// <summary>
        /// Obtiene las aplicaciones relacionadas para la consulta de permisos
        /// </summary>
        /// <param name="id_aplicacion">id de la aplicación de licencia</param>
        /// <returns>ids de aplicaciones</returns>
        //private List<int> ObtenerAplicacionesRelacionadas(int id_aplicacion)
        //{
        //	List<int> ids_apps = new List<int>();

        //	switch (id_aplicacion)
        //	{
        //		case 23:
        //			//ids_apps.Add(1);
        //			//ids_apps.Add(2);
        //			//ids_apps.Add(3);
        //			ids_apps.Add(23);
        //			break;

        //		default:
        //			ids_apps.Add(id_aplicacion);
        //			break;
        //	}

        //	return ids_apps;
        //}

        /// <summary>
        /// Actualiza los cambios que el usuario gestiono en el Treeview de permisos
        /// </summary>
        /// <param name="opciones_usuario">TblOpcXUsuario</param>
        /// <param name="codigo_usuario">usuario</param>
        /// <returns>TblOpcXUsuario</returns>
        public List<TblOpcXUsuario> GestionarOpciones(List<TblOpcXUsuario> opciones_usuario, string codigo_usuario)
        {
            try
            {

                List<TblOpcXUsuario> opciones_grabar = new List<TblOpcXUsuario>();

                foreach (TblOpcXUsuario item in opciones_usuario)
                {
                    try
                    {
                        Actualizar(item);
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            if (ex.Message.Contains("no existe"))
                            {
                                item.IdSeguridad = Guid.NewGuid();
                                this.Insertar(item);
                            }
                        }
                        catch (Exception)
                        {

                        }

                    }
                }

                return opciones_usuario;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Agrega las opciones de permiso del usuario.
        /// </summary>
        /// <param name="opciones_usuario"></param>
        /// <returns></returns>
        public List<TblOpcXUsuario> CrearOpciones(List<TblOpcXUsuario> opciones_usuario)
        {
            try
            {
                foreach (TblOpcXUsuario item in opciones_usuario)
                {
                    Insertar(item);
                }

                return opciones_usuario;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Actualiza el registro en la base de datos
        /// </summary>
        /// <param name="opcion_usuario"></param>
        /// <returns></returns>
        public TblOpcXUsuario Actualizar(TblOpcXUsuario opcion_usuario)
        {
            try
            {
                opcion_usuario = this.Edit(opcion_usuario);

                return opcion_usuario;
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        /// <summary>
        /// Inserta un nuevo registro en TblOpcXUsuario
        /// </summary>
        /// <param name="opcion_usuario">TblOpcXUsuario</param>
        /// <returns>TblOpcXUsuario</returns>
        public TblOpcXUsuario Insertar(TblOpcXUsuario opcion_usuario)
        {
            try
            {
                opcion_usuario = this.Add(opcion_usuario);

                return opcion_usuario;
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (opcion_usuario != null)
                    mensaje_adicional = string.Format("Código '{0}'", opcion_usuario.Usuario);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }
            return opcion_usuario;
        }

        /// <summary>
        /// Elimina el registro de la base de datos.
        /// </summary>
        /// <param name="opcion_usuario"></param>
        /// <returns></returns>
        public bool Eliminar(TblOpcXUsuario opcion_usuario)
        {
            try
            {
                this.Delete(opcion_usuario);

                return true;
            }
            catch (Exception e)
            {
                string mensaje_adicional = string.Empty;

                if (opcion_usuario != null)
                    mensaje_adicional = string.Format("Código '{0}'", opcion_usuario.Usuario);

                throw new ApplicationException(string.Format("{0} {1}", mensaje_adicional, e.Message), e.InnerException);
            }
            return true;
        }

        #region Servicios Web
        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene permisos por usuario y perfil y se unen en una sola lista 
        /// </summary>
        /// <param name="usuario">usuario</param>
        /// <param name="opcion">opcion</param>
        /// <param name="es_servicio">es_servicio</param>
        /// <param name="codigo_aplicativo">codigo_aplicativo</param>
        /// <returns>Lista de permiso de Usuarios</returns>
        public List<PermisoUsuario> ObtenerPorUsuario(string usuario, List<string> opcion, bool es_servicio = false, string codigo_aplicativo = "*")
        {
            try
            {
                if (usuario.Equals("*"))
                    throw new Exception("El método no permite obtener los permisos de todos los usuarios.");


                bool opciones = false;

                if (opcion == null || !opcion.Any() || opcion.Contains("*"))
                {
                    opcion = new List<string>();
                    opciones = true;
                }

                int aplicativo = -1;
                int.TryParse(codigo_aplicativo, out aplicativo);

                List<PermisoPerfil> listadoPerfil = new List<PermisoPerfil>();

                // obtiene los permisos por usuario
                List<PermisoUsuario> listadoUsuario = (from OpcUsuario in context.TblOpcXUsuario
                                                       join Opcion in context.TblOpciones on OpcUsuario.Opcion equals Opcion.IdOpcion
                                                       where OpcUsuario.Usuario.Equals(usuario)
                                                       && (Opcion.Aplicacion == aplicativo || codigo_aplicativo.Equals("*") || codigo_aplicativo.Equals("10") || codigo_aplicativo.Equals("11") || codigo_aplicativo.Equals("12"))
                                                       && (opciones
                                                        // valida permiso anterior
                                                        || (opcion.Contains(OpcUsuario.Opcion) && (!OpcUsuario.Opcion.StartsWith("11-") && (OpcUsuario.Servicios == es_servicio) && (OpcUsuario.Activado || OpcUsuario.Ingresar || OpcUsuario.Editar || OpcUsuario.Eliminar || OpcUsuario.Anular || OpcUsuario.Imprimir || OpcUsuario.Gestion)))

                                                        // valida estructura de permisos actual
                                                        || (opcion.Contains(OpcUsuario.Opcion) && (OpcUsuario.Opcion.Equals("11") || OpcUsuario.Opcion.StartsWith("11-")) && (OpcUsuario.Activado || OpcUsuario.Ingresar || OpcUsuario.Editar || OpcUsuario.Eliminar || OpcUsuario.Anular || OpcUsuario.Imprimir || OpcUsuario.Gestion))

                                                        // valida permiso para el Smart
                                                        || (opcion.Contains(OpcUsuario.Opcion) && (OpcUsuario.Opcion.Equals("12") || OpcUsuario.Opcion.StartsWith("12-")) && (OpcUsuario.Activado || OpcUsuario.Ingresar || OpcUsuario.Editar || OpcUsuario.Eliminar || OpcUsuario.Anular || OpcUsuario.Imprimir || OpcUsuario.Gestion)))

                                                       select new PermisoUsuario
                                                       {
                                                           Activado = OpcUsuario.Activado,
                                                           Anular = OpcUsuario.Anular,
                                                           Editar = OpcUsuario.Editar,
                                                           Eliminar = OpcUsuario.Eliminar,
                                                           Gestion = OpcUsuario.Gestion,
                                                           Imprimir = OpcUsuario.Imprimir,
                                                           Ingresar = OpcUsuario.Ingresar,
                                                           Opcion = OpcUsuario.Opcion,
                                                           Aplicacion = Opcion.Aplicacion.ToString(),
                                                           Usuario = OpcUsuario.Usuario
                                                       }).ToList();

                if (codigo_aplicativo.Equals("10"))
                    listadoUsuario = listadoUsuario.Where(_opcion => _opcion.Opcion.Equals("10") || _opcion.Opcion.StartsWith("10-") && (_opcion.Activado || _opcion.Ingresar || _opcion.Editar || _opcion.Eliminar || _opcion.Anular || _opcion.Imprimir || _opcion.Gestion)).ToList();

                else if (codigo_aplicativo.Equals("11"))
                    listadoUsuario = listadoUsuario.Where(_opcion => _opcion.Opcion.Equals("11") || _opcion.Opcion.StartsWith("11-") && (_opcion.Activado || _opcion.Ingresar || _opcion.Editar || _opcion.Eliminar || _opcion.Anular || _opcion.Imprimir || _opcion.Gestion)).ToList();

                else if (codigo_aplicativo.Equals("12"))
                    listadoUsuario = listadoUsuario.Where(_opcion => _opcion.Opcion.StartsWith("12") && (_opcion.Activado || _opcion.Ingresar || _opcion.Editar || _opcion.Eliminar || _opcion.Anular || _opcion.Imprimir || _opcion.Gestion)).ToList();


                // obtiene los perfiles del usuario 
                List<string> perfiles = (from OpcXprofile in context.TblOpcXPerfil
                                         join usuarioXPerfil in context.TblUsuariosXPerfil on OpcXprofile.Perfil equals usuarioXPerfil.Perfil
                                         where (usuarioXPerfil.Usuario.Equals(usuario))
                                         select usuarioXPerfil.Perfil).Distinct().ToList();

                // recorre los perfiles del usuario para obtener permisos por perfil
                foreach (var item in perfiles)
                {
                    listadoPerfil.AddRange(ObtenerPorPerfil(item, opcion, codigo_aplicativo, es_servicio));// obtiene los permisos por perfil
                }


                List<PermisoPerfil> listadoPermisoPerfil = new List<PermisoPerfil>();

                // se unen los permisos por usuario y por perfil
                foreach (var permisoUsuario in listadoUsuario)
                {
                    listadoPermisoPerfil = listadoPerfil.Where(_opcion => _opcion.Opcion.Equals(permisoUsuario.Opcion) && _opcion.Aplicacion.Equals(permisoUsuario.Aplicacion)).ToList();

                    foreach (var permisoPerfil in listadoPermisoPerfil)
                    {
                        if (!permisoUsuario.Activado && permisoPerfil.Activado)
                            permisoUsuario.Activado = true;

                        if (!permisoUsuario.Anular && permisoPerfil.Anular)
                            permisoUsuario.Anular = true;

                        if (!permisoUsuario.Editar && permisoPerfil.Editar)
                            permisoUsuario.Editar = true;

                        if (!permisoUsuario.Eliminar && permisoPerfil.Eliminar)
                            permisoUsuario.Eliminar = true;

                        if (!permisoUsuario.Gestion && permisoPerfil.Gestion)
                            permisoUsuario.Gestion = true;

                        if (!permisoUsuario.Imprimir && permisoPerfil.Imprimir)
                            permisoUsuario.Imprimir = true;

                        if (!permisoUsuario.Ingresar && permisoPerfil.Ingresar)
                            permisoUsuario.Ingresar = true;

                        listadoPerfil.Remove(permisoPerfil);
                    }
                }

                if (listadoPerfil.Count() > 0)
                {
                    foreach (var permisoPerfil in listadoPerfil)
                    {
                        if (permisoPerfil.Activado || permisoPerfil.Anular || permisoPerfil.Editar || permisoPerfil.Eliminar ||
                            permisoPerfil.Gestion || permisoPerfil.Imprimir || permisoPerfil.Ingresar)
                        {
                            // agrega la opción en la lista de permisos del usuario
                            listadoUsuario.Add(new PermisoUsuario
                            {
                                Activado = permisoPerfil.Activado,
                                Anular = permisoPerfil.Anular,
                                Editar = permisoPerfil.Editar,
                                Eliminar = permisoPerfil.Eliminar,
                                Gestion = permisoPerfil.Gestion,
                                Imprimir = permisoPerfil.Imprimir,
                                Ingresar = permisoPerfil.Ingresar,
                                Aplicacion = permisoPerfil.Aplicacion,
                                Opcion = permisoPerfil.Opcion
                            });
                        }
                    }
                }

                return listadoUsuario.OrderBy(p => p.Aplicacion).ThenBy(p => p.Opcion).ToList();
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);

            }
        }

        /// <summary>
        /// ******* MÉTODO SERVICIOS WEB *******
        /// Obtiene la lista de permisos por perfil 
        /// </summary>
        /// <param name="perfil">perfil</param>
        /// <param name="opcion">opcion</param>
        /// <param name="codigo_aplicativo">codigo_aplicativo</param>
        /// <param name="es_servicio">es_servicio</param>
        /// <returns>Permisos por perfil</returns>
        public List<PermisoPerfil> ObtenerPorPerfil(string perfil, List<string> opcion, string codigo_aplicativo, bool es_servicio = false)
        {
            try
            {
                int aplicativo = -1;
                int.TryParse(codigo_aplicativo, out aplicativo);

                bool opciones = false;
                if (opcion == null || !opcion.Any() || opcion.Contains("*"))
                {
                    opcion = new List<string>();
                    opciones = true;
                }

                List<PermisoPerfil> listadoPerfil =
                        (from OpcPerfil in context.TblOpcXPerfil
                         join Opcion in context.TblOpciones on OpcPerfil.Opcion equals Opcion.IdOpcion
                         where (OpcPerfil.Perfil.Equals(perfil) || perfil.Equals("*"))
                         && (Opcion.Aplicacion == aplicativo || codigo_aplicativo.Equals("*") || codigo_aplicativo.Equals("10") || codigo_aplicativo.Equals("11") || codigo_aplicativo.Equals("12"))
                         && (opciones
                          // valida permiso anterior
                          || (opcion.Contains(OpcPerfil.Opcion) && (!OpcPerfil.Opcion.StartsWith("11-") && (OpcPerfil.Servicios == es_servicio) && (OpcPerfil.Activado || OpcPerfil.Ingresar || OpcPerfil.Editar || OpcPerfil.Eliminar || OpcPerfil.Anular || OpcPerfil.Imprimir || OpcPerfil.Gestion)))

                          // valida estructura de permisos actual
                          || (opcion.Contains(OpcPerfil.Opcion) && (OpcPerfil.Opcion.Equals("11") || OpcPerfil.Opcion.StartsWith("11-")) && (OpcPerfil.Activado || OpcPerfil.Ingresar || OpcPerfil.Editar || OpcPerfil.Eliminar || OpcPerfil.Anular || OpcPerfil.Imprimir || OpcPerfil.Gestion))

                          // valida permiso para el Smart
                          || (opcion.Contains(OpcPerfil.Opcion) && (OpcPerfil.Opcion.Equals("12") || OpcPerfil.Opcion.StartsWith("12-")) && (OpcPerfil.Activado || OpcPerfil.Ingresar || OpcPerfil.Editar || OpcPerfil.Eliminar || OpcPerfil.Anular || OpcPerfil.Imprimir || OpcPerfil.Gestion)))

                         select new PermisoPerfil
                         {
                             Aplicacion = Opcion.Aplicacion.ToString(),
                             Opcion = OpcPerfil.Opcion,
                             Activado = OpcPerfil.Activado,
                             Editar = OpcPerfil.Editar,
                             Ingresar = OpcPerfil.Ingresar,
                             Eliminar = OpcPerfil.Eliminar,
                             Anular = OpcPerfil.Anular,
                             Imprimir = OpcPerfil.Imprimir,
                             Gestion = OpcPerfil.Gestion,
                             Perfil = OpcPerfil.Perfil
                         }).Distinct().ToList();

                if (codigo_aplicativo.Equals("10"))
                    listadoPerfil = listadoPerfil.Where(_opcion => _opcion.Opcion.Equals("10") || _opcion.Opcion.StartsWith("10-")).ToList();

                else if (codigo_aplicativo.Equals("11"))
                    listadoPerfil = listadoPerfil.Where(_opcion => _opcion.Opcion.Equals("11") || _opcion.Opcion.StartsWith("11-")).ToList();

                else if (codigo_aplicativo.Equals("12"))
                    listadoPerfil = listadoPerfil.Where(_opcion => _opcion.Opcion.Equals("12") || _opcion.Opcion.StartsWith("12-")).ToList();

                return listadoPerfil;
            }
            catch (Exception e)
            {
                throw new ApplicationException(e.Message, e.InnerException);
            }
        }

        #endregion

    }
}

