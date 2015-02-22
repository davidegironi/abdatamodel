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
        /// Instantiate the data repository, you must call the Initialize method
        /// </summary>
        public GenericDataLoggedRepository()
            : base()
        {
            LoggerEnabled = false;
            LoggerSQLEntity = null;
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
        public GenericDataLoggedRepository(bool loadExtCalls, Type contextType, object[] contextParameters, object baseModel, bool loggerEnabled, ABLoggerSQLEntity loggerSQLEntity)
            : base(loadExtCalls, contextType, contextParameters, baseModel)
        {
            LoggerEnabled = loggerEnabled;
            LoggerSQLEntity = loggerSQLEntity;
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
        public void Initialize(bool loadExtCalls, Type contextType, object[] contextParameters, object baseModel, bool loggerEnabled, ABLoggerSQLEntity loggerSQLEntity)
        {
            base.Initialize(loadExtCalls, contextType, contextParameters, baseModel);

            LoggerEnabled = loggerEnabled;
            LoggerSQLEntity = loggerSQLEntity;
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
                    LoggerSQLEntity.LogEntities(context, entitesToLog.ToArray());
                    foreach (T item in items)
                    {
                        //detach the item to context
                        context.Set<T>().Remove(item);
                    }
                }
            }
        }

        /// <summary>
        /// Add items, log if default loggerEnabled is true
        /// </summary>
        /// <param name="items"></param>
        public override void Add(params T[] items)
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
                    LoggerSQLEntity.LogEntities(context, entitesToLog.ToArray());
                    foreach (T item in items)
                    {
                        //detach the item to context
                        context.Set<T>().Remove(item);
                    }
                }
            }
        }

        /// <summary>
        /// Update items, log if default loggerEnabled is true
        /// </summary>
        /// <param name="items"></param>
        public override void Update(params T[] items)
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
            }
        }

        /// <summary>
        /// Remove items, log if default loggerEnabled is true
        /// </summary>
        /// <param name="items"></param>
        public override void Remove(params T[] items)
        {
            this.Remove(LoggerEnabled, items);
        }

        /// <summary>
        /// Get Logs from an item entry
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public virtual IEnumerable<LoggerSQL> GetLogs(T item)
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