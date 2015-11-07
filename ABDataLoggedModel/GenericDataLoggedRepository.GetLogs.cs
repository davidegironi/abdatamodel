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