#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.IO;
using System.Linq;
using System.Linq.Expressions;

namespace AB.Data.Model
{
    public class GenericDataRepository<T, M> : IGenericDataRepository<T, M>
        where T : class
        where M : class
    {
        /// <summary>
        /// Data repository helper
        /// </summary>
        public IGenericDataRepositoryHelper<T> Helper { get; private set; }
        
        /// <summary>
        /// Get or Set context Type
        /// </summary>
        protected internal Type ContextType { get; private set; }

        /// <summary>
        /// Get or Set context creation parameters
        /// </summary>
        protected internal object[] ContextParameters { get; private set; }
        
        /// <summary>
        /// Get or Set caller of this class
        /// </summary>
        protected internal M BaseModel { get; private set; }

        /// <summary>
        /// Repository language
        /// </summary>
        public GenericDataRepositoryLanguageBase languageBase = new GenericDataRepositoryLanguageBase();

        /// <summary>
        /// ExtCalls container, list external methods to be called
        /// </summary>
        private IGenericDataRepositoryExtCall[] extCalls = new IGenericDataRepositoryExtCall[] { };

        /// <summary>
        /// Exception String Builder max depth
        /// </summary>
        private const int ExceptionStringBuilderMaxDepth = 10;

        /// <summary>
        /// Instantiate the data repository, you must call the Initialize method
        /// </summary>
        public GenericDataRepository()
        { }

        /// <summary>
        /// Instantiate the data repository
        /// </summary>
        /// <param name="loadExtCalls"></param>
        /// <param name="contextType"></param>
        /// <param name="contextParameters"></param>
        /// <param name="baseModel"></param>
        public GenericDataRepository(bool loadExtCalls, Type contextType, object[] contextParameters, object baseModel)
            : this()
        {
            Initialize(loadExtCalls, contextType, contextParameters, baseModel);
        }

        /// <summary>
        /// Instantiate the data repository, by default enable the load ExtCall functionality
        /// </summary>
        /// <param name="contextType"></param>
        /// <param name="contextParameters"></param>
        /// <param name="baseModel"></param>
        public GenericDataRepository(Type contextType, object[] contextParameters, object baseModel)
            : this(true, contextType, contextParameters, baseModel)
        { }

        /// <summary>
        /// Initialize the repository
        /// </summary>
        /// <param name="loadExtCalls"></param>
        /// <param name="contextType"></param>
        /// <param name="contextParameters"></param>
        /// <param name="baseModel"></param>
        public void Initialize(bool loadExtCalls, Type contextType, object[] contextParameters, object baseModel)
        {
            ContextType = contextType;
            ContextParameters = contextParameters;
            BaseModel = baseModel as M;
            Helper = new GenericDataRepositoryHelper<T>(contextType, contextParameters);

            //load extCalls 
            if (loadExtCalls)
            {
                try
                {
                    //Ext call search pattern 
                    string extCallsPattern = baseModel.GetType().Assembly.GetName().Name + "ExtCall_*.dll";

                    //search for extCall
                    foreach (string file in Directory.GetFiles(".", extCallsPattern))
                    {
                        //search for an extcall config file
                        object[] assemblyArgs = new object[] { this as object };
                        if(File.Exists(file + ".config"))
                        {
                            assemblyArgs = File.ReadLines(file + ".config").ToArray();
                        }
                        //load the extcall
                        IGenericDataRepositoryExtCall extCall = GenericDataRepositoryExtCallInstantiator.CreateGenericDataRepositoryExtCallInstance(file, assemblyArgs);
                        if(extCall != null)
                        {
                            //load extcalls only for this model
                            if (extCall.DataModelNameAttached == baseModel.GetType().Assembly.GetName().Name)
                            {
                                extCalls = extCalls.Concat(new IGenericDataRepositoryExtCall[] { extCall }).ToArray();
                            }
                        }
                    }
                }
                catch { }
            }
        }
                
        /// <summary>
        /// Get Entites from the context, using a predicate, eventually load related object using navigationProperties
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="navigationProperties"></param>
        /// <returns></returns>
        public virtual IList<T> List(Func<T, bool> predicate, params Expression<Func<T, object>>[] navigationProperties)
        {
            List<T> list = new List<T>();
            using (var context = (DbContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
                IQueryable<T> dbQuery = context.Set<T>();

                //apply eager loading
                foreach (Expression<Func<T, object>> navigationProperty in navigationProperties)
                    dbQuery = dbQuery.Include<T, object>(navigationProperty);

                //get items
                if (predicate == null)
                    list = dbQuery
                        .AsNoTracking() //don't track any changes
                        .ToList<T>();
                else
                    list = dbQuery
                        .AsNoTracking() //don't track any changes
                        .Where(predicate) //and apply where clause
                        .ToList<T>();
            }
            return list;
        }

        /// <summary>
        /// Get All Entites from the context, using a predicate, eventually load related object using navigationProperties
        /// </summary>
        /// <param name="navigationProperties"></param>
        /// <returns></returns>
        public IList<T> List(params Expression<Func<T, object>>[] navigationProperties)
        {
            return List(null, navigationProperties);
        }

        /// <summary>
        /// Search an item by keys
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public virtual T Find(params object[] keyValues)
        {
            T itemfound = null;

            using (var context = (DbContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
                //search for keyvalues
                itemfound = context.Set<T>().Find(keyValues);
            }

            return itemfound;
        }       

        /// <summary>
        /// Add entities to context
        /// </summary>
        /// <param name="items"></param>
        public virtual void Add(params T[] items)
        {
            //execute BeforeAdd from external assembly
            foreach (IGenericDataRepositoryExtCall extCall in extCalls.Where(r => r.EnabledAttachPoints.Contains(GenericDataModel.ExtCallAttachPoint.BeforeAdd)))
            {
                try
                {
                    extCall.BeforeAdd(items);
                }
                catch { }
            }

            //add items
            using (var context = (DbContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
                foreach (T item in items)
                {
                    //set entity state
                    context.Entry(item).State = EntityState.Added;
                }
                context.SaveChanges();
            }

            //execute AfterAdd from external assembly
            foreach (IGenericDataRepositoryExtCall extCall in extCalls.Where(r => r.EnabledAttachPoints.Contains(GenericDataModel.ExtCallAttachPoint.AfterAdd)))
            {
                try
                {
                    extCall.AfterAdd(items);
                }
                catch { }
            }
        }

        /// <summary>
        /// Add entities to context, do check actions, never throw exceptions, if any raised build the exception string
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool Add(ref string[] errors, ref string exceptionTrace, params T[] items)
        {
            bool ret = false;
            exceptionTrace = "";

            try
            {
                //check if item can be added
                if (CanAdd(ref errors, items))
                {
                    try
                    {
                        //try to add item
                        Add(items);
                        ret = true;
                    }
                    catch (Exception ex)
                    {
                        //build string for exception raised during context commit
                        try
                        {
                            GetExceptionString(ref exceptionTrace, 0, ex);
                        }
                        catch
                        {
                            exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //build string for exception raised during check actions
                try
                {
                    GetExceptionString(ref exceptionTrace, 0, ex);
                }
                catch
                {
                    exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                }
            }
            
            return ret;
        }

        /// <summary>
        /// Updates context entities
        /// </summary>
        /// <param name="items"></param>
        public virtual void Update(params T[] items)
        {
            //execute BeforeUpdate from external assembly
            foreach (IGenericDataRepositoryExtCall extCall in extCalls.Where(r => r.EnabledAttachPoints.Contains(GenericDataModel.ExtCallAttachPoint.BeforeUpdate)))
            {
                try
                {
                    extCall.BeforeUpdate(items);
                }
                catch { }
            }

            //udpate items
            using (var context = (DbContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
                foreach (T item in items)
                {
                    //set entity state
                    context.Entry(item).State = EntityState.Modified;
                }
                context.SaveChanges();
            }

            //execute AfterUpdate from external assembly
            foreach (IGenericDataRepositoryExtCall extCall in extCalls.Where(r => r.EnabledAttachPoints.Contains(GenericDataModel.ExtCallAttachPoint.AfterUpdate)))
            {
                try
                {
                    extCall.AfterUpdate(items);
                }
                catch { }
            }
        }

        /// <summary>
        /// Updates context entities, do check actions, never throw exceptions, if any raised build the exception string
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool Update(ref string[] errors, ref string exceptionTrace, params T[] items)
        {
            bool ret = false;
            exceptionTrace = "";

            try
            {
                //check if item can be updated
                if (CanUpdate(ref errors, items))
                {
                    try
                    {
                        //try to update item
                        Update(items);
                        ret = true;
                    }
                    catch (Exception ex)
                    {
                        //build string for exception raised during context commit
                        try
                        {
                            GetExceptionString(ref exceptionTrace, 0, ex);
                        }
                        catch
                        {
                            exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //build string for exception raised during check actions
                try
                {
                    GetExceptionString(ref exceptionTrace, 0, ex);
                }
                catch
                {
                    exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                }
            }

            return ret;
        }

        /// <summary>
        /// Remove entities from context
        /// </summary>
        /// <param name="items"></param>
        public virtual void Remove(params T[] items)
        {
            //execute BeforeRemove from external assembly
            foreach (IGenericDataRepositoryExtCall extCall in extCalls.Where(r => r.EnabledAttachPoints.Contains(GenericDataModel.ExtCallAttachPoint.BeforeRemove)))
            {
                try
                {
                    extCall.BeforeRemove(items);
                }
                catch { }
            }

            //remove items
            using (var context = (DbContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
                foreach (T item in items)
                {
                    //set entity state
                    context.Entry(item).State = EntityState.Deleted;
                }
                context.SaveChanges();
            }

            //execute AfterRemove from external assembly
            foreach (IGenericDataRepositoryExtCall extCall in extCalls.Where(r => r.EnabledAttachPoints.Contains(GenericDataModel.ExtCallAttachPoint.AfterRemove)))
            {
                try
                {
                    extCall.AfterRemove(items);
                }
                catch { }
            }
        }

        /// <summary>
        /// Remove entities from context, do check actions, never throw exceptions, if any raised build the exception string
        /// </summary>
        /// <param name="checkForeingKeys"></param>
        /// <param name="excludedForeingKeys"></param>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool Remove(bool checkForeingKeys, string[] excludedForeingKeys, ref string[] errors, ref string exceptionTrace, params T[] items)
        {
            bool ret = false;
            exceptionTrace = "";

            try
            {
                //check if item can be removed
                bool canRemove = false;
                if(excludedForeingKeys == null)
                    canRemove = CanRemove(checkForeingKeys, ref errors, items);
                else
                    canRemove = CanRemove(checkForeingKeys, excludedForeingKeys, ref errors, items);
                if (canRemove)
                {
                    try
                    {
                        //try to remove item
                        Remove(items);
                        ret = true;
                    }
                    catch (Exception ex)
                    {
                        //build string for exception raised during context commit
                        try
                        {
                            GetExceptionString(ref exceptionTrace, 0, ex);
                        }
                        catch
                        {
                            exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //build string for exception raised during check actions
                try
                {
                    GetExceptionString(ref exceptionTrace, 0, ex);
                }
                catch
                {
                    exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                }
            }

            return ret;
        }

        /// <summary>
        /// Remove entities from context, do check actions, never throw exceptions, if any raised build the exception string
        /// </summary>
        /// <param name="checkForeingKeys"></param>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool Remove(bool checkForeingKeys, ref string[] errors, ref string exceptionTrace, params T[] items)
        {
            return Remove(checkForeingKeys, null, ref errors, ref exceptionTrace, items);
        }

        /// <summary>
        /// Remove entities from context, do check actions, never throw exceptions, if any raised build the exception string
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool Remove(ref string[] errors, ref string exceptionTrace, params T[] items)
        {
            return Remove(true, null, ref errors, ref exceptionTrace, items);
        }

        /// <summary>
        /// Check if entities can be Added, return error messages
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public virtual bool CanAdd(ref string[] errors, params T[] items)
        {
            bool ret = false;
            errors = new string[] { };

            ret = CheckEntiryEntriesAreValid(ref errors, items);

            if (ret)
            {
                //execute AfterCanAdd from external assembly
                foreach (IGenericDataRepositoryExtCall extCall in extCalls.Where(r => r.EnabledAttachPoints.Contains(GenericDataModel.ExtCallAttachPoint.AfterCanAdd)))
                {
                    try
                    {
                        if (!extCall.AfterCanAdd(items, ref errors))
                        {
                            ret = false;
                            break;
                        }
                    }
                    catch { }
                }
            }

            return ret;
        }

        /// <summary>
        /// Check if entities can be Added
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool CanAdd(params T[] items)
        {
            string[] errors = new string[] { };
            return CanAdd(ref errors, items);
        }

        /// <summary>
        /// Check if entities can be Updated, return error messages
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public virtual bool CanUpdate(ref string[] errors, params T[] items)
        {
            bool ret = false;
            errors = new string[] { };

            ret = CheckEntiryEntriesAreValid(ref errors, items);

            if (ret)
            {
                //execute AfterCanUpdate from external assembly
                foreach (IGenericDataRepositoryExtCall extCall in extCalls.Where(r => r.EnabledAttachPoints.Contains(GenericDataModel.ExtCallAttachPoint.AfterCanUpdate)))
                {
                    try
                    {
                        if (!extCall.AfterCanUpdate(items, ref errors))
                        {
                            ret = false;
                            break;
                        }
                    }
                    catch { }
                }
            }

            return ret;
        }

        /// <summary>
        /// Check if entities can be Updated
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool CanUpdate(params T[] items)
        {
            string[] errors = new string[] { };
            return CanUpdate(ref errors, items);
        }

        /// <summary>
        /// Check if entites can be Removed, return error messages
        /// </summary>
        /// <param name="checkForeingKeys"></param>
        /// <param name="excludedForeingKeys"></param>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public virtual bool CanRemove(bool checkForeingKeys, string[] excludedForeingKeys, ref string[] errors, params T[] items)
        {
            bool ret = false;
            errors = new string[] { };

            ret = CheckEntiryEntriesAreValid(ref errors, items);
            if (ret && checkForeingKeys)
                ret = CheckEntiryEntriesHasForeingKeysDependency(excludedForeingKeys, ref errors, items);

            if (ret)
            {
                //execute AfterCanRemove from external assembly
                foreach (IGenericDataRepositoryExtCall extCall in extCalls.Where(r => r.EnabledAttachPoints.Contains(GenericDataModel.ExtCallAttachPoint.AfterCanRemove)))
                {
                    try
                    {
                        if (!extCall.AfterCanRemove(items, ref errors))
                        {
                            ret = false;
                            break;
                        }
                    }
                    catch { }
                }
            }

            return ret;
        }

        /// <summary>
        /// Check if entites can be Removed, return error messages
        /// </summary>
        /// <param name="checkForeingKeys"></param>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool CanRemove(bool checkForeingKeys, ref string[] errors, params T[] items)
        {
            return CanRemove(checkForeingKeys, null, ref errors, items);
        }

        /// <summary>
        /// Check if entites can be Removed
        /// </summary>
        /// <param name="checkForeingKeys"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool CanRemove(bool checkForeingKeys, params T[] items)
        {
            string[] errors = new string[] { };
            return CanRemove(checkForeingKeys, ref errors, items);
        }

        /// <summary>
        /// Check if entites can be Removed, check ForeingKeys constraints, return error messages
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool CanRemove(ref string[] errors, params T[] items)
        {
            return CanRemove(true, ref errors, items);
        }

        /// <summary>
        /// Check if entites can be Removed
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool CanRemove(params T[] items)
        {
            string[] errors = new string[] { };
            return CanRemove(true, ref errors, items);
        }

        /// <summary>
        /// Check if EntryEntities are valid
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        private bool CheckEntiryEntriesAreValid(ref string[] errors, params T[] items)
        {
            bool ret = false;

            using (var context = (DbContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
                foreach (T item in items)
                {
                    //check validation status
                    if (!context.Entry(item).GetValidationResult().IsValid)
                    {
                        foreach (DbValidationError validationError in context.Entry(item).GetValidationResult().ValidationErrors)
                        {
                            //add errors string
                            errors = errors.Concat(new string[] { validationError.ErrorMessage }).ToArray();
                        }
                        break;
                    }
                }
                if (errors.Length == 0)
                    ret = true;
            }

            return ret;
        }
        
        /// <summary>
        /// Check if items has foreing keys dependencies
        /// </summary>
        /// <param name="excludedForeingKeys"></param>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        private bool CheckEntiryEntriesHasForeingKeysDependency(string[] excludedForeingKeys, ref string[] errors, params T[] items)
        {
            bool ret = false;

            using (var context = (DbContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
                foreach (T item in items)
                {
                    //attach the item to context
                    context.Set<T>().Attach(item);
                    //loop navigation properties
                    EntityType entityType = ((IObjectContextAdapter)context).ObjectContext.CreateObjectSet<T>().EntitySet.ElementType;
                    foreach (NavigationProperty navigationProperty in entityType.NavigationProperties)
                    {
                        //navigate only foreing keys
                        if (navigationProperty.GetDependentProperties().Count() == 0)
                        {
                            if (excludedForeingKeys != null)
                            {
                                if (excludedForeingKeys.Contains(navigationProperty.Name))
                                {
                                    continue;
                                }
                            }

                            RelationshipType t = navigationProperty.RelationshipType;
                            var member = context.Entry(item).Member(navigationProperty.Name);

                            if (member is DbCollectionEntry)
                            {
                                if (context.Entry(item).Collection(navigationProperty.Name).Query().GetEnumerator().MoveNext())
                                {
                                    //add errors string
                                    errors = errors.Concat(new string[] { String.Format(languageBase.foreingKeyErrorRaised, navigationProperty.Name) }).ToArray();
                                }
                            }
                            else if (member is DbReferenceEntry)
                            {
                                if (context.Entry(item).Reference(navigationProperty.Name).Query().GetEnumerator().MoveNext())
                                {
                                    //add errors string
                                    errors = errors.Concat(new string[] { String.Format(languageBase.foreingKeyErrorRaised, navigationProperty.Name) }).ToArray();
                                }
                            }

                        }
                    }
                    //detach the item to context
                    context.Set<T>().Remove(item);
                    if (errors.Length == 0)
                        ret = true;
                }
            }

            return ret;
        }

        /// <summary>
        /// Build the Exception string
        /// </summary>
        /// <param name="s"></param>
        /// <param name="depth"></param>
        /// <param name="ex"></param>
        protected void GetExceptionString(ref string s, int depth, Exception ex)
        {
            if (ex == null)
            {
                s += "EXCEPTIONERR   : No Exception found." + Environment.NewLine;
            }
            else
            {
                if (depth < ExceptionStringBuilderMaxDepth)
                {
                    if (depth > 0)
                    {
                        s += "INNEREXCEPTION   " + depth + Environment.NewLine;
                    }
                    s += "MESSAGE        : " + ex.Message + Environment.NewLine;
                    s += "SOURCE         : " + ex.Source + Environment.NewLine;
                    s += "TARGETSITE     : " + ex.TargetSite + Environment.NewLine;
                    s += "STACKTRACE     : " + Environment.NewLine + ex.StackTrace.ToString() + Environment.NewLine;
                    if (ex.InnerException != null)
                    {
                        s += "-------------------------------------------------------" + Environment.NewLine;
                        s += Environment.NewLine;
                        depth++;
                        try
                        {
                            GetExceptionString(ref s, depth, ex.InnerException);
                        }
                        catch
                        {
                            s += "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                        }
                    }
                }
            }
        }

    }

}