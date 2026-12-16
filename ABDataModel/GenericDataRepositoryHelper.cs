#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
#if NETFRAMEWORK
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
#else
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Data.SqlClient;
#endif
using System.Linq;

namespace AB.Data.Model
{
    internal class GenericDataRepositoryHelper<T> : IGenericDataRepositoryHelper<T>
        where T : class
    {
        /// <summary>
        /// Get or Set context Type
        /// </summary>
        protected internal Type ContextType { get; private set; }

        /// <summary>
        /// Get or Set context creation parameters
        /// </summary>
        protected internal object[] ContextParameters { get; private set; }

        /// <summary>
        /// Instantiate a data repository helper
        /// </summary>
        /// <param name="contextType"></param>
        /// <param name="contextParameters"></param>
        public GenericDataRepositoryHelper(Type contextType, object[] contextParameters)
        {
            this.ContextType = contextType;
            this.ContextParameters = ContextParameters;
        }

        /// <summary>
        /// Get the context database name
        /// </summary>
        /// <returns></returns>
        public string GetDatabaseName()
        {
            string database = null;
            using (var context = (DbContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
#if NETFRAMEWORK
                string connectString = context.Database.Connection.ConnectionString.ToString();
#else
                string connectString = context.Database.GetDbConnection().ConnectionString;
#endif
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connectString);
                database = builder.InitialCatalog;
            }
            return database;
        }

        /// <summary>
        /// Get the database table mapped by an entity entry
        /// </summary>
        /// <returns></returns>
        public string GetTableName()
        {
            string ret = null;
            using (var context = (DbContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
#if NETFRAMEWORK
                string sql = (((IObjectContextAdapter)context).ObjectContext).CreateObjectSet<T>().ToTraceString();
                Regex regex = new Regex("FROM (?<table>.*) AS");
                Match match = regex.Match(sql);
                ret = match.Groups["table"].Value;
                //exclude bracket
                MatchCollection matches = new Regex("\\[(?<table>.*?)\\]").Matches(ret);
                Match matchb = matches[matches.Count - 1];
                ret = matchb.Groups["table"].Value;
#else
                ret = context.Model.FindEntityType(typeof(T)).GetTableName();
#endif
            }
            return ret;
        }

        /// <summary>
        /// Get primary keys of an entity
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public IDictionary<string, object> GetKeyPairs(T item)
        {
            IDictionary<string, object> ret = null;
            using (var context = (DbContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
                //attach the item to context
                context.Set<T>().Attach(item);
#if NETFRAMEWORK
                DbEntityEntry entityEntry = context.Entry(item);
                //get key pairs
                ret = (((IObjectContextAdapter)context).ObjectContext).ObjectStateManager.GetObjectStateEntry(entityEntry.Entity).EntityKey.EntityKeyValues.ToDictionary(kv => kv.Key, kv => kv.Value);
#else
                EntityEntry entityEntry = context.Entry(item);
                ret = entityEntry.Metadata.FindPrimaryKey().Properties
                    .Select(p => new { Key = p.Name, Value = entityEntry.Property(p.Name).CurrentValue })
                    .ToDictionary(kv => kv.Key, kv => kv.Value);
#endif
            }
            return ret;
        }

        /// <summary>
        /// Check if underlying/database values of an entity are changed before the entitly load
        /// </summary>
        /// <param name="item"></param>
        /// <param name="originalDbPropertyValues"></param>
        /// <returns></returns>
        public bool ArePropertyValuesChanged(T item, IDictionary<string, object> originalDbPropertyValues)
        {
            bool ret = true;
            using (var context = (DbContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
                //attach the item to context
                context.Set<T>().Attach(item);
                IDictionary<string, object> databaseProperties = DbPropertyValuesToDictionary(context.Entry(item).GetDatabaseValues());
                if (DictionaryEqual<string, object>(originalDbPropertyValues, databaseProperties))
                    ret = false;
            }
            return ret;
        }

        /// <summary>
        /// Get current DbPropertyValues for and entity and convert it to object
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public IDictionary<string, object> GetPropertyValues(T item)
        {
            IDictionary<string, object> ret = null;
            using (var context = (DbContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
                //attach the item to context
                context.Set<T>().Attach(item);
                //get original values and convert to dictionary
#if NETFRAMEWORK
                DbPropertyValues propertyValues = context.Entry(item).CurrentValues.Clone();
#else
                PropertyValues propertyValues = context.Entry(item).CurrentValues.Clone();
#endif
                ret = DbPropertyValuesToDictionary(propertyValues);
            }
            return ret;
        }

        /// <summary>
        /// Compare two Dictionary
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="first"></param>
        /// <param name="second"></param>
        /// <returns></returns>
        private static bool DictionaryEqual<TKey, TValue>(IDictionary<TKey, TValue> first, IDictionary<TKey, TValue> second)
        {
            if (first == second) return true;
            if ((first == null) || (second == null)) return false;
            if (first.Count != second.Count) return false;

            var comparer = EqualityComparer<TValue>.Default;

            foreach (KeyValuePair<TKey, TValue> kvp in first)
            {
                TValue secondValue;
                if (!second.TryGetValue(kvp.Key, out secondValue)) return false;
                if (!comparer.Equals(kvp.Value, secondValue)) return false;
            }
            return true;
        }

        /// <summary>
        /// Convert DbProperyValues to Dictionary
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
#if NETFRAMEWORK
        private static IDictionary<string, object> DbPropertyValuesToDictionary(DbPropertyValues values)
#else
        private static IDictionary<string, object> DbPropertyValuesToDictionary(PropertyValues values)
#endif
        {
            Dictionary<string, object> ret = new Dictionary<string, object>();
#if NETFRAMEWORK
            foreach (var propertyName in values.PropertyNames)
            {
                ret.Add(propertyName, values[propertyName]);
            }
#else
            foreach (var property in values.Properties)
            {
                ret.Add(property.Name, values[property]);
            }
#endif
            return ret;
        }

    }
}
