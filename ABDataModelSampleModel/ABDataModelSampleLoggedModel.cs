#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using AB.Data.Model;
using AB.DataModelSample.Model.Entity;

namespace AB.DataModelSample.Model
{
    public class ABDataModelSampleLoggedModel : GenericDataLoggedModel
    {
        // Logged Repositories
        public PostsRepository Posts { get; private set; }
        public BlogsRepository Blogs { get; protected set; }
        public CommentsRepository Comments { get; protected set; }
        public PostsToTagsRepository PostsToTags { get; protected set; }
        public TagsRepository Tags { get; protected set; }

        // Repositories
        public FooterTextRepository FooterText { get; protected set; }
        public FooterTextDescRepository FooterTextDesc { get; protected set; }

        /// <summary>
        /// Initialize the model
        /// </summary>
        /// <param name="loadExtCalls"></param>
        /// <param name="loggerEnabled"></param>
        /// <param name="loggerSQLConnectionString"></param>
        /// <param name="username"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="exprirationdays"></param>
        /// <param name="loggedrecordsexpiresonremove"></param>
        public ABDataModelSampleLoggedModel(bool loadExtCalls, bool loggerEnabled, string loggerSQLConnectionString, string username, string application, string module, Nullable<int> exprirationdays, bool loggedrecordsexpiresonremove)
            : base()
        {
            Type contextType = typeof(abdatamodelsampleEntities);
            object[] contextParameters = null;

            Initialize(loadExtCalls, contextType, contextParameters, loggerEnabled, loggerSQLConnectionString, username, application, module, exprirationdays, loggedrecordsexpiresonremove);
        }

    }
}
