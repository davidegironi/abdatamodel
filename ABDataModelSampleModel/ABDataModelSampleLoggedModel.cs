using AB.Data.Model;
using System;
#if NETFRAMEWORK
using AB.DataModelSample.Model.Entity;
#else
using AB.DataModelSample.Model.Entity.Context;
#endif
#if !NETFRAMEWORK
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
#endif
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
            Type contextType = typeof(abdatamodelsamplemodelContext);
            object[] contextParameters = null;

            Initialize(loadExtCalls, contextType, contextParameters, loggerEnabled, loggerSQLConnectionString, username, application, module, exprirationdays, loggedrecordsexpiresonremove);
        }

    }
}
