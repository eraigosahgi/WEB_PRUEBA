using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.ControllerSql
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
				{   // En el insertar y editar se agrega validación para asignar Guid al campo IdSeguridad
					if (((dynamic)entity).IdSeguridad == Guid.Empty)
						((dynamic)entity).IdSeguridad = Guid.NewGuid();
				}
				catch (Exception) { }

				this.Validate(entity, Accion.creacion);
				this.OnAdding(entity);

				this.context.Set<T>().Add(entity);

				this.context.SaveChanges();
				this.OnAdded(entity);

				return entity;
			}
			catch (DbEntityValidationException e)
			{
				string Mensaje = "";
				foreach (var eve in e.EntityValidationErrors)
				{
					foreach (var ve in eve.ValidationErrors)
					{
						Mensaje += string.Format("- El campo: {0}, Tiene el siguiente error: {1}", ve.PropertyName, ve.ErrorMessage);
					}
				}
				throw new Exception(Mensaje);
			}
            catch (DbUpdateConcurrencyException exec)
            {
                Utilitario.Almacenar("ConcurrencyException" + exec.Message, "Insertar");
                throw new ApplicationException(exec.Message, exec.InnerException);
            }
            catch (Exception exec)
			{
				Cl_RegistroLog.EscribirLog(exec, MensajeCategoria.BaseDatos, MensajeTipo.Error, MensajeAccion.creacion);
				throw new ApplicationException(exec.Message, exec.InnerException);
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
