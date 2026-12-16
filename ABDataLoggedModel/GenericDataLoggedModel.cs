#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Logger;
using System;
#if NETFRAMEWORK
using System.Data.Entity;
using System.Data.SqlClient;
#else
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
#endif
using System.Reflection;

namespace AB.Data.Model
{
    public class GenericDataLoggedModel : GenericDataModel
    {
        /// <summary>
        /// Get or Set logger properties
        /// </summary>
        public ABLoggerSQLMiniSetter Logger { get; private set; }

        /// <summary>
        /// LoggerSQLEntity instance
        /// </summary>
        protected ABLoggerSQLEntity LoggerSQLEntity { get; private set; }

        /// <summary>
        /// private LoggerEnabled
        /// </summary>
        private bool _loggerEnabled = false;

        /// <summary>
        /// Enable or disable logging function for all Repositories
        /// </summary>
        public bool LoggerEnabled
        {
            get
            {
                return _loggerEnabled;
            }
            set
            {
                // set LoggerEnabled Repositories Properties
                foreach (PropertyInfo prop in this.GetType().GetProperties())
                {
                    if (prop.PropertyType.BaseType.Name.ToString().StartsWith("GenericDataLoggedRepository"))
                    {
                        var instance = prop.GetValue(this, null);
                        PropertyInfo propset = instance.GetType().GetProperty("LoggerEnabled", BindingFlags.Public | BindingFlags.Instance);
                        if (null != propset && propset.CanWrite)
                        {
                            propset.SetValue(instance, _loggerEnabled, null);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Initialize the model
        /// </summary>
        /// <param name="loadExtCalls"></param>
        /// <param name="contextType"></param>
        /// <param name="contextParameters"></param>
        /// <param name="loggerEnabled"></param>
        /// <param name="loggerSQLConnectionString"></param>
        /// <param name="username"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="exprirationdays"></param>
        /// <param name="loggedrecordsexpiresonremove"></param>
        /// <param name="exprirationdaysisnotset"></param>
        private void Initialize(bool loadExtCalls, Type contextType, object[] contextParameters, bool loggerEnabled, string loggerSQLConnectionString, string username, string application, string module, Nullable<int> exprirationdays, bool loggedrecordsexpiresonremove, bool exprirationdaysisnotset)
        {
            // run the GenericDataModel initizer
            base.Initialize(loadExtCalls, contextType, contextParameters);

            if (loggerEnabled)
            {
                try
                {
                    // get the database name from connection String
                    string database = "";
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

                    // initialize the Logger
                    if (module == null)
                    {
                        LoggerSQLEntity = new ABLoggerSQLEntity(loggerSQLConnectionString, username, application);
                        LoggerSQLEntity.Database = database;
                    }
                    else if (exprirationdaysisnotset)
                    {
                        LoggerSQLEntity = new ABLoggerSQLEntity(loggerSQLConnectionString, username, application, module);
                        LoggerSQLEntity.Database = database;
                    }
                    else
                    {
                        LoggerSQLEntity = new ABLoggerSQLEntity(loggerSQLConnectionString, username, application, module, database, exprirationdays);
                    }

                    // instantiate the miniSetter for the logger
                    Logger = new ABLoggerSQLMiniSetter(LoggerSQLEntity);
                }
                catch
                {
                    loggerEnabled = false;
                    LoggerSQLEntity = null;
                    Logger = null;
                }
            }
            else
            {
                LoggerSQLEntity = null;
                Logger = null;
            }


            // instantiate Repositories
            foreach (PropertyInfo prop in this.GetType().GetProperties())
            {
                if (prop.PropertyType.BaseType.Name.ToString().StartsWith("GenericDataLoggedRepository"))
                {
                    var instance = Activator.CreateInstance(prop.PropertyType);
                    prop.SetValue(this, instance, null);

                    object[] initializeParameters = new object[] { loadExtCalls, ContextType, ContextParameters, _baseModel, loggerEnabled, LoggerSQLEntity, loggedrecordsexpiresonremove };
                    MethodInfo initialize = prop.PropertyType.GetMethod("Initialize", new Type[] { typeof(bool), typeof(Type), typeof(object[]), typeof(object), typeof(bool), typeof(ABLoggerSQLEntity), typeof(bool) });
                    initialize.Invoke(prop.GetValue(this, null), initializeParameters);
                }
            }
        }

        /// <summary>
        /// Initialize the Model
        /// </summary>
        /// <param name="loadExtCalls"></param>
        /// <param name="contextType"></param>
        /// <param name="contextParameters"></param>
        /// <param name="loggerEnabled"></param>
        /// <param name="loggerSQLConnectionString"></param>
        /// <param name="username"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="exprirationdays"></param>
        public void Initialize(bool loadExtCalls, Type contextType, object[] contextParameters, bool loggerEnabled, string loggerSQLConnectionString, string username, string application, string module, Nullable<int> exprirationdays, bool loggedrecordsexpiresonremove)
        {
            Initialize(loadExtCalls, contextType, contextParameters, loggerEnabled, loggerSQLConnectionString, username, application, module, exprirationdays, loggedrecordsexpiresonremove, false);
        }

        /// <summary>
        /// Initialize the Model, use the default expriration date
        /// </summary>
        /// <param name="loadExtCalls"></param>
        /// <param name="contextType"></param>
        /// <param name="contextParameters"></param>
        /// <param name="loggerEnabled"></param>
        /// <param name="loggerSQLConnectionString"></param>
        /// <param name="username"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        public void Initialize(bool loadExtCalls, Type contextType, object[] contextParameters, bool loggerEnabled, string loggerSQLConnectionString, string username, string application, string module)
        {
            Initialize(loadExtCalls, contextType, contextParameters, loggerEnabled, loggerSQLConnectionString, username, application, module, null, true);
        }

        /// <summary>
        /// Initialize the Model, use the default expriration date, set a Module before logging
        /// </summary>
        /// <param name="loadExtCalls"></param>
        /// <param name="contextType"></param>
        /// <param name="contextParameters"></param>
        /// <param name="loggerEnabled"></param>
        /// <param name="loggerSQLConnectionString"></param>
        /// <param name="username"></param>
        /// <param name="application"></param>
        public void Initialize(bool loadExtCalls, Type contextType, object[] contextParameters, bool loggerEnabled, string loggerSQLConnectionString, string username, string application)
        {
            Initialize(loadExtCalls, contextType, contextParameters, loggerEnabled, loggerSQLConnectionString, username, application, null, null, true);
        }

    }
}
