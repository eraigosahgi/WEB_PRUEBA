using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data.Entity.Validation;
using System.Configuration;
using System.IO;
using System.Data.Entity.Infrastructure;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;
using System.Data;
using HGIDataMigraciones.Modelo;
using System.Reflection;
using HGICtrlUtilidades.Recursos;
using HGICtrlUtilidades;

namespace HGIDataMigraciones.Modelo
{
    /// <summary>
    /// Repositorio.Insertar
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract partial class BaseObject<T> : IBaseObject<T> where T : class
    {
        /// <summary>
        /// Inserta un registro en la base de datos
        /// </summary>
        [DataObjectMethod(DataObjectMethodType.Insert)]
        public virtual T Add(T entity)
        {
            try
            {
                this.context.Configuration.LazyLoadingEnabled = false;
                if (entity == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "entity", typeof(T)));

                try
                {   // Se agrega StrIdSeguridad por defecto
                    if (((dynamic)entity).StrIdSeguridad == Guid.Empty)
                        ((dynamic)entity).StrIdSeguridad = Guid.NewGuid();
                }
                catch (Exception) { }

                //try
                //{   // Se agrega Fecha de creacion por defecto en todos los maestros.                    
                //    ((dynamic)entity).FechaCreacion = Fecha.GetFecha();
                //}
                //catch (Exception) { }
                //try
                //{   // Se agrega Fecha de creacion por defecto en todos los maestros.                    
                //    ((dynamic)entity).ModificadoEl = Fecha.GetFecha();
                //}
                //catch (Exception) { }
                //try
                //{   // Se agrega Fecha de creacion por defecto en todos los maestros.                    
                //    ((dynamic)entity).CreadoEl = Fecha.GetFecha();
                //}
                //catch (Exception) { }
                //try
                //{   // Se agrega Usuario creacion
                //    ((dynamic)entity).StrUsuarioCreacion = autenticacion.App_Usuario;
                //}
                //catch (Exception) { }

                //Esto es para crear un campo autoincrementable de manera manual, ya que al hacer los campos autoincrementable, es un problema migrar los datos de una tabla a otra, o clonar un formulario por las relaciones que este puede tener
                //try
                //{
                //    PropertyInfo[] lst = typeof(T).GetProperties();
                //    foreach (var item in lst)
                //    {

                //        foreach (var item2 in item.CustomAttributes)
                //        {
                //            if (item2.AttributeType.Name == "AtributoAutoNumerico")
                //            {
                //                DataTable dt = new DataTable();
                //                string conec = context.Database.Connection.ConnectionString;

                //                string nombre = entity.GetType().Name;
                //                SqlDataAdapter da = new SqlDataAdapter(string.Format("select max({0})+1 from {1}", item.Name, entity.GetType().Name), conec);
                //                da.Fill(dt);

                //                int maximo = Convert.ToInt32(dt.Rows[0][0].ToString());
                //                //((dynamic)entity)[item.Name] = maximo;
                //                item.SetValue(entity, maximo, null);
                //                throw new ApplicationException("Termino");
                //            }
                //            //var i = item.Name;
                //        }
                //    }
                //}
                //catch (Exception e)
                //{
                //    var aa = e.Message;
                //}

                //try
                //{
                //    // Si existe algún archivo se debe guardar en fisico
                //    if (!string.IsNullOrEmpty(((dynamic)entity).StrArchivo))
                //    {
                //        string valor_campo = ((dynamic)entity).StrArchivo;
                //        if (!valor_campo.Contains("http"))
                //        {
                //            string RutaFisicaConfig = ConfigurationManager.AppSettings["RutaFisica"].ToString();
                //            string nombre_tabla = ObtenerNombreTabla(entity.ToString());
                //            string ruta_fisica = string.Format(@"{0}\Files\{1}\", RutaFisicaConfig, nombre_tabla);
                //            var ruta = string.Format(@"{0}/Files/{1}/Archivo{2}", autenticacion.App_Parametros.RutaPlataformaServicios, nombre_tabla, ((dynamic)entity).StrIdSeguridad);
                //            ArchivoExt archivo = ObtenerRuta(((dynamic)entity).StrArchivo);
                //            Byte[] bytes = Convert.FromBase64String(archivo.archivo);
                //            General_JheinyERP.General.Directorio.CrearDirectorio(ruta_fisica);
                //            File.WriteAllBytes(string.Format(@"{0}\Archivo{1}.{2}", ruta_fisica, ((dynamic)entity).StrIdSeguridad, archivo.ext), bytes);
                //            ((dynamic)entity).StrArchivo = string.Format("{0}.{1}", ruta, archivo.ext);
                //        }
                //    }
                //}
                //catch (Exception) { }
                //try
                //{
                //    // Si existe alguna Imagen se debe guardar en fisico
                //    if (!string.IsNullOrEmpty(((dynamic)entity).imagen))
                //    {
                //        string valor_campo = ((dynamic)entity).imagen;
                //        if (!valor_campo.Contains("http"))
                //        {
                //            string RutaFisicaConfig = ConfigurationManager.AppSettings["RutaFisica"].ToString();
                //            string nombre_tabla = ObtenerNombreTabla(entity.ToString());
                //            string ruta_fisica = string.Format(@"{0}\Imagenes\{1}\", RutaFisicaConfig, nombre_tabla);
                //            var ruta = string.Format(@"{0}/Imagenes/{1}/Imagen{2}", autenticacion.App_Parametros.RutaPlataformaServicios, nombre_tabla, ((dynamic)entity).StrIdSeguridad);
                //            ArchivoExt archivo = ObtenerRuta(((dynamic)entity).imagen);
                //            Byte[] bytes = Convert.FromBase64String(archivo.archivo);
                //            General_JheinyERP.General.Directorio.CrearDirectorio(ruta_fisica);
                //            File.WriteAllBytes(string.Format(@"{0}\Imagen{1}.{2}", ruta_fisica, ((dynamic)entity).StrIdSeguridad, archivo.ext), bytes);
                //            ((dynamic)entity).imagen = string.Format("{0}.{1}", ruta, archivo.ext);
                //        }
                //    }
                //}
                //catch (Exception) { }
                //try
                //{   // Se agrega Fecha de actualización por defecto en todos los maestros.                      
                //    ((dynamic)entity).FechaActualizacion = Fecha.GetFecha();
                //}
                //catch (Exception) { }
                //try
                //{   //Usuario
                //    ((dynamic)entity).StrUsuario = autenticacion.App_Usuario;
                //}
                //catch (Exception) { }
                //try
                //{   //Usuario
                //    ((dynamic)entity).CreadoPor = autenticacion.App_Usuario;
                //}
                //catch (Exception) { }
                //try
                //{   //Usuario
                //    ((dynamic)entity).ModificadoPor = autenticacion.App_Usuario;
                //}
                //catch (Exception) { }
                //try
                //{   //Periodo
                //    ((dynamic)entity).IntPeriodo = autenticacion.App_Parametros.UsuarioPeriodo;
                //}
                //catch (Exception) { }
                //try
                //{   //Empresa
                //    ((dynamic)entity).IntEmpresa = autenticacion.App_Parametros.UsuarioCodigoEmpresa;
                //}
                //catch (Exception) { }



                this.Validate(entity, Accion.creacion);
                this.OnAdding(entity);

                this.context.Set<T>().Add(entity);

                try
                {
                    this.context.SaveChanges();
                    this.OnAdded(entity);
                }
                catch (DbUpdateException exception)
                {

                    foreach (var entry in exception.Entries)
                    {
                        var errorres = String.Format("Error at: Type {0}", entry.Entity.GetType().Name);

                        if ((exception.InnerException is System.Data.Entity.Core.UpdateException) &&
                            (exception.InnerException.InnerException is System.Data.SqlClient.SqlException))
                        {
                            var updateException = (System.Data.Entity.Core.UpdateException)exception.InnerException;

                            var sqlException = (System.Data.SqlClient.SqlException)exception.InnerException.InnerException;
                            var result = new List<ValidationResult>();

                            for (int i = 0; i < sqlException.Errors.Count; i++)
                            {
                                errorres += String.Format("Error code: {0} ", sqlException.Errors[i].Number);
                                errorres += String.Format("Source: {0} ", sqlException.Errors[i].Source);
                                errorres += String.Format("Message: {0} ", sqlException.Errors[i].Message);
                                errorres += String.Format("State: {0} ", sqlException.Errors[i].State);
                                errorres += String.Format("Procedure: {0} ", sqlException.Errors[i].Procedure);

                                //retornar mensaje de error, se deben ir agregando todas las posibles causas de error, para no mostrarle al usuario el error de EF
                                if (sqlException.Errors[i].Message.Contains("duplicate"))
                                {
                                    throw new Exception("Registro ya existe");
                                }
                                else
                                {
                                    throw new Exception(sqlException.Errors[i].Message);
                                }
                            }
                        }
                    }
                }

                return entity;
            }
            catch (DbEntityValidationException e)
            {

                string Mensaje = "";
                foreach (var eve in e.EntityValidationErrors)
                {
                    // Mensaje += string.Format("Entity of type \"{0}\" in the state \"{1}\" has the following validation errors:", eve.Entry.Entity.GetType().Name, eve.Entry.State);
                    foreach (var ve in eve.ValidationErrors)
                    {
                        Mensaje += string.Format("- El campo: {0}, Tiene el siguiente error: {1}", ve.PropertyName, ve.ErrorMessage);
                    }

                    //foreach (var ve in eve.ValidationErrors)
                    //{
                    //    Mensaje += System.Environment.NewLine + string.Format("- Property: \"{0}\", Value: \"{1}\", Error: \"{2}\"", ve.PropertyName, eve.Entry.CurrentValues.GetValue<object>(ve.PropertyName), ve.ErrorMessage);
                    //}
                }
                throw new Exception(Mensaje);
            }
        }

        /// <summary>
        /// evento despues de editar el objeto
        /// </summary>
        public virtual void OnEdited(T entity)
        {
        }

        /// <summary>
        /// evento antes de editar el objeto
        /// </summary>
        public virtual void OnEditing(T entity)
        {

        }

        /// <summary>
        /// evento antes de agregar el objeto
        /// </summary>
        public virtual void OnAdding(T entity)
        {
        }

        /// <summary>
        /// evento despues de agregar el objeto
        /// </summary>
        public virtual void OnAdded(T entity)
        {
        }

    }
}
