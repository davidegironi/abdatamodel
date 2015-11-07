#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Logger;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace AB.Data.Model
{
    public partial class GenericDataLoggedRepository<T, M> : GenericDataRepository<T, M>, IGenericDataLoggedRepository<T, M>
        where T : class
        where M : class
    {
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
    }
}