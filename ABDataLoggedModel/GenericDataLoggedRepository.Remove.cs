#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Logger;
using AB.Logger.Objects;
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
                if (LoggerRecordsExpiresOnRemove)
                {
                    foreach (T item in items)
                    {
                        //attach the item to context
                        IEnumerable<LoggerSQL> logs = GetLogs(item);
                        foreach (LoggerSQL log in logs)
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
    }
}