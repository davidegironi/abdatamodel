#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Linq;
using System.Collections.Generic;
using System.Data.Entity;
using AB.Logger;
using AB.Logger.Objects;

namespace AB.Data.Model
{
    public class GenericDataLoggedRepository<T, M> : GenericDataRepository<T, M>, IGenericDataLoggedRepository<T, M>
        where T : class
        where M : class
    {
        /// <summary>
        /// Get or Set if the logger is enabled by default
        /// </summary>
        public bool LoggerEnabled { get; set; }

        /// <summary>
        /// Get or Set the ABLoggerSQLEntity instance
        /// </summary>
        public ABLoggerSQLEntity LoggerSQLEntity { get; set; }

        /// <summary>
        /// Get or Set the logger expiration mode
        /// </summary>
        public bool LoggerRecordsExpiresOnRemove { get; set; }

        /// <summary>
        /// Instantiate the data repository, you must call the Initialize method
        /// </summary>
        public GenericDataLoggedRepository()
            : base()
        {
            LoggerEnabled = false;
            LoggerSQLEntity = null;
            LoggerRecordsExpiresOnRemove = false;
        }

        /// <summary>
        /// Instantiate the data repository, logger is disabled
        /// </summary>
        /// <param name="loadExtCalls"></param>
        /// <param name="contextType"></param>
        /// <param name="contextParameters"></param>
        /// <param name="baseModel"></param>
        public GenericDataLoggedRepository(bool loadExtCalls, Type contextType, object[] contextParameters, object baseModel)
            : base(loadExtCalls, contextType, contextParameters, baseModel)
        {
            LoggerEnabled = false;
            LoggerSQLEntity = null;
            LoggerRecordsExpiresOnRemove = false;
        }

        /// <summary>
        /// Instantiate the data repository, eventually enable logger
        /// </summary>
        /// <param name="loadExtCalls"></param>
        /// <param name="contextType"></param>
        /// <param name="contextParameters"></param>
        /// <param name="baseModel"></param>
        /// <param name="loggerEnabled"></param>
        /// <param name="loggerSQLEntity"></param>
        /// <param name="loggerRecordsExpiresOnRemove"></param>
        public GenericDataLoggedRepository(bool loadExtCalls, Type contextType, object[] contextParameters, object baseModel, bool loggerEnabled, ABLoggerSQLEntity loggerSQLEntity, bool loggerRecordsExpiresOnRemove)
            : base(loadExtCalls, contextType, contextParameters, baseModel)
        {
            LoggerEnabled = loggerEnabled;
            LoggerSQLEntity = loggerSQLEntity;
            LoggerRecordsExpiresOnRemove = loggerRecordsExpiresOnRemove;
        }

        /// <summary>
        /// Initialize the repository
        /// </summary>
        /// <param name="loadExtCalls"></param>
        /// <param name="contextType"></param>
        /// <param name="contextParameters"></param>
        /// <param name="baseModel"></param>
        /// <param name="loggerEnabled"></param>
        /// <param name="loggerSQLEntity"></param>
        /// <param name="loggerRecordsExpiresOnRemove"></param>
        public void Initialize(bool loadExtCalls, Type contextType, object[] contextParameters, object baseModel, bool loggerEnabled, ABLoggerSQLEntity loggerSQLEntity, bool loggerRecordsExpiresOnRemove)
        {
            base.Initialize(loadExtCalls, contextType, contextParameters, baseModel);

            LoggerEnabled = loggerEnabled;
            LoggerSQLEntity = loggerSQLEntity;
            LoggerRecordsExpiresOnRemove = loggerRecordsExpiresOnRemove;
        }

        /// <summary>
        /// Add items and eventually log changes
        /// </summary>
        /// <param name="loggerEnabled"></param>
        /// <param name="items"></param>
        public virtual void Add(bool loggerEnabled, params T[] items)
        {
            List<ABLoggerSQLEntity.EntitiesToLogCollection> entitesToLog = new List<ABLoggerSQLEntity.EntitiesToLogCollection>();

            if (loggerEnabled && LoggerSQLEntity != null)
            {
                //get entites to log
                using (var context = (DbContext)Activator.CreateInstance(ContextType, ContextParameters))
                {
                    foreach (T item in items)
                    {
                        context.Entry(item).State = EntityState.Added;
                    }
                    entitesToLog = LoggerSQLEntity.GetEntitiesToLog(context).ToList();
                }
            }

            //add items
            base.Add(items);

            if (loggerEnabled && LoggerSQLEntity != null)
            {
                //log entites
                using (var context = (DbContext)Activator.CreateInstance(ContextType, ContextParameters))
                {
                    foreach (T item in items)
                    {
                        //attach the item to context
                        context.Set<T>().Attach(item);
                    }
                    //do log
                    LoggerSQLEntity.LogEntities(context, entitesToLog.ToArray(), (LoggerRecordsExpiresOnRemove ? (Nullable<DateTime>)null : (LoggerSQLEntity.ExpirationDays != null ? DateTime.Now.AddDays((int)LoggerSQLEntity.ExpirationDays) : DateTime.Now.AddDays(ABLoggerSQL.DefaultExpirationDays))));
                    foreach (T item in items)
                    {
                        //detach the item to context
                        context.Set<T>().Remove(item);
                    }
                }
            }
        }

        /// <summary>
        /// Add items and eventually log changes, do check actions, never throw exceptions, if any raised build the exception string
        /// </summary>
        /// <param name="loggerEnabled"></param>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool Add(bool loggerEnabled, ref string[] errors, ref string exceptionTrace, params T[] items)
        {
            bool ret = false;
            exceptionTrace = "";

            try
            {
                //check if items can be added
                if (CanAdd(ref errors, items))
                {
                    try
                    {
                        //try to add items
                        Add(loggerEnabled, items);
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
        /// Add entities to context, do check actions, never throw exceptions, if any raised build the exception string
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public new bool Add(ref string[] errors, ref string exceptionTrace, params T[] items)
        {
            return this.Add(LoggerEnabled, ref errors, ref exceptionTrace, items);
        }

        /// <summary>
        /// Add items, log if default loggerEnabled is true
        /// </summary>
        /// <param name="items"></param>
        public new void Add(params T[] items)
        {
            this.Add(LoggerEnabled, items);
        }
        
        /// <summary>
        /// Update items and eventually log changes
        /// </summary>
        /// <param name="loggerEnabled"></param>
        /// <param name="items"></param>
        public virtual void Update(bool loggerEnabled, params T[] items)
        {
            List<ABLoggerSQLEntity.EntitiesToLogCollection> entitesToLog = new List<ABLoggerSQLEntity.EntitiesToLogCollection>();

            if (loggerEnabled && LoggerSQLEntity != null)
            {
                //get entites to log
                using (var context = (DbContext)Activator.CreateInstance(ContextType, ContextParameters))
                {
                    context.Configuration.ProxyCreationEnabled = false;
                    foreach (T item in items)
                    {
                        context.Entry(item).State = EntityState.Modified;
                    }
                    entitesToLog = LoggerSQLEntity.GetEntitiesToLog(context).ToList();
                }
            }

            //update items
            base.Update(items);

            if (loggerEnabled && LoggerSQLEntity != null)
            {
                //log entites
                using (var context = (DbContext)Activator.CreateInstance(ContextType, ContextParameters))
                {
                    foreach (T item in items)
                    {
                        //attach the item to context
                        context.Set<T>().Attach(item);
                    }
                    //do log
                    LoggerSQLEntity.LogEntities(context, entitesToLog.ToArray(), (LoggerRecordsExpiresOnRemove ? (Nullable<DateTime>)null : (LoggerSQLEntity.ExpirationDays != null ? DateTime.Now.AddDays((int)LoggerSQLEntity.ExpirationDays) : DateTime.Now.AddDays(ABLoggerSQL.DefaultExpirationDays))));
                    foreach (T item in items)
                    {
                        //detach the item to context
                        context.Set<T>().Remove(item);
                    }
                }
            }
        }

        /// <summary>
        /// Update items and eventually log changes, do check actions, never throw exceptions, if any raised build the exception string
        /// </summary>
        /// <param name="loggerEnabled"></param>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool Update(bool loggerEnabled, ref string[] errors, ref string exceptionTrace, params T[] items)
        {
            bool ret = false;
            exceptionTrace = "";

            try
            {
                //check if items can be updated
                if (CanUpdate(ref errors, items))
                {
                    try
                    {
                        //try to update items
                        Update(loggerEnabled, items);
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
        /// Updates context entities, do check actions, never throw exceptions, if any raised build the exception string
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public new bool Update(ref string[] errors, ref string exceptionTrace, params T[] items)
        {
            return this.Update(LoggerEnabled, ref errors, ref exceptionTrace, items);
        }

        /// <summary>
        /// Update items, log if default loggerEnabled is true
        /// </summary>
        /// <param name="items"></param>
        public new void Update(params T[] items)
        {
            this.Update(LoggerEnabled, items);
        }

        /// <summary>
        /// Remove items and eventually log changes
        /// </summary>
        /// <param name="loggerEnabled"></param>
        /// <param name="items"></param>
        public virtual void Remove(bool loggerEnabled, params T[] items)
        {
            List<ABLoggerSQLEntity.EntitiesToLogCollection> entitesToLog = new List<ABLoggerSQLEntity.EntitiesToLogCollection>();

            if (loggerEnabled && LoggerSQLEntity != null)
            {
                //get entites to log
                using (var context = (DbContext)Activator.CreateInstance(ContextType, ContextParameters))
                {
                    foreach (T item in items)
                    {
                        context.Entry(item).State = EntityState.Deleted;
                    }
                    entitesToLog = LoggerSQLEntity.GetEntitiesToLog(context).ToList();
                }
            }

            //update items
            base.Remove(items);

            if (loggerEnabled && LoggerSQLEntity != null)
            {
                //log entites
                using (var context = (DbContext)Activator.CreateInstance(ContextType, ContextParameters))
                {
                    foreach (T item in items)
                    {
                        //attach the item to context
                        context.Set<T>().Attach(item);
                    }
                    //do log
                    LoggerSQLEntity.LogEntities(context, entitesToLog.ToArray());
                    foreach (T item in items)
                    {
                        //detach the item to context
                        context.Set<T>().Remove(item);
                    }
                }

                //eventually make expire all records
                if(LoggerRecordsExpiresOnRemove)
                {
                    foreach (T item in items)
                    {
                        //attach the item to context
                        IEnumerable<LoggerSQL> logs = GetLogs(item);
                        foreach(LoggerSQL log in logs)
                        {
                            LoggerSQLEntity.UpdateExpirationDate(log._idstring, (LoggerSQLEntity.ExpirationDays != null ? DateTime.Now.AddDays((int)LoggerSQLEntity.ExpirationDays) : DateTime.Now.AddDays(ABLoggerSQL.DefaultExpirationDays)));
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Remove items and eventually log changes, do check actions, never throw exceptions, if any raised build the exception string
        /// </summary>
        /// <param name="loggerEnabled"></param>
        /// <param name="checkForeingKeys"></param>
        /// <param name="excludedForeingKeys"></param>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool Remove(bool loggerEnabled, bool checkForeingKeys, string[] excludedForeingKeys, ref string[] errors, ref string exceptionTrace, params T[] items)
        {
            bool ret = false;
            exceptionTrace = "";

            try
            {
                //check if items can be removed
                bool canRemove = false;
                if (excludedForeingKeys == null)
                    canRemove = CanRemove(checkForeingKeys, ref errors, items);
                else
                    canRemove = CanRemove(checkForeingKeys, excludedForeingKeys, ref errors, items);
                if (canRemove)
                {
                    try
                    {
                        //try to remove items
                        Remove(loggerEnabled, items);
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
        /// <param name="excludedForeingKeys"></param>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public new bool Remove(bool checkForeingKeys, string[] excludedForeingKeys, ref string[] errors, ref string exceptionTrace, params T[] items)
        {
            return Remove(LoggerEnabled, checkForeingKeys, excludedForeingKeys, ref errors, ref exceptionTrace, items);
        }

        /// <summary>
        /// Remove entities from context, do check actions, never throw exceptions, if any raised build the exception string
        /// </summary>
        /// <param name="checkForeingKeys"></param>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public new bool Remove(bool checkForeingKeys, ref string[] errors, ref string exceptionTrace, params T[] items)
        {
            return Remove(LoggerEnabled, checkForeingKeys, null, ref errors, ref exceptionTrace, items);
        }

        /// <summary>
        /// Remove entities from context, do check actions, never throw exceptions, if any raised build the exception string
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public new bool Remove(ref string[] errors, ref string exceptionTrace, params T[] items)
        {
            return Remove(LoggerEnabled, true, null, ref errors, ref exceptionTrace, items);
        }

        /// <summary>
        /// Remove items, log if default loggerEnabled is true
        /// </summary>
        /// <param name="items"></param>
        public new void Remove(params T[] items)
        {
            this.Remove(LoggerEnabled, items);
        }
        
        /// <summary>
        /// Get Logs from an item entry
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public IEnumerable<LoggerSQL> GetLogs(T item)
        {
            IEnumerable<LoggerSQL> ret = Enumerable.Empty<LoggerSQL>();

            if (LoggerSQLEntity != null && item != null)
            {
                using (var context = (DbContext)Activator.CreateInstance(ContextType, ContextParameters))
                {
                    //attach the item to context
                    context.Set<T>().Attach(item);

                    string database = ABLoggerSQLEntityFrameworkHelper.GetDatabase(context);
                    string table = ABLoggerSQLEntityFrameworkHelper.GetEntityEntryTableName<T>(context, item);
                    string whereid = ABLoggerSQLEntity.SerializeWhereId(ABLoggerSQLEntityFrameworkHelper.GetEntityEntryKeyPairs<T>(context, item));

                    ret = LoggerSQLEntity.GetLogs(database, table, whereid);

                    //detach the item to context
                    context.Set<T>().Remove(item);
                }
            }

            return ret;
        }

    }
    
}