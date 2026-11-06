using AB.Data.Model;
using System;
#if NETFRAMEWORK
using AB.DataModelSample.Model.Entity;
#else
using AB.DataModelSample.Model.Entity.Context;
#endif

namespace AB.DataModelSample.ModelExtra
{
    public class ABDataModelSampleModelExtra : GenericDataModel
    {
        // Repositories
        public TagsExtraRepository TagsExtra { get; private set; }
        public TagsExtraDetachedRepository TagsExtraDetached { get; private set; }

        /// <summary>
        /// Initialize the model
        /// </summary>
        /// <param name="loadExtCalls"></param>
        public ABDataModelSampleModelExtra(bool loadExtCalls)
        {
            Type contextType = typeof(abdatamodelsamplemodelContext);
            object[] contextParameters = null;

            Initialize(loadExtCalls, contextType, contextParameters);
        }
    }
}
