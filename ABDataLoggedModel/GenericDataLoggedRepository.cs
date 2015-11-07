#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Logger;
using System;

namespace AB.Data.Model
{
    public partial class GenericDataLoggedRepository<T, M> : GenericDataRepository<T, M>, IGenericDataLoggedRepository<T, M>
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
    }
}