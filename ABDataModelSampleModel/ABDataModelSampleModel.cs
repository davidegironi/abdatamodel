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
    public class ABDataModelSampleModel : GenericDataModel
    {
        // Repositories
        public FooterTextRepository FooterText { get; protected set; }
        public FooterTextDescRepository FooterTextDesc { get; protected set; }

        /// <summary>
        /// Initialize the model
        /// </summary>
        /// <param name="loadExtCalls"></param>
        public ABDataModelSampleModel(bool loadExtCalls)
        {
            Type contextType = typeof(abdatamodelsamplemodelContext);
            object[] contextParameters = null;

            Initialize(loadExtCalls, contextType, contextParameters);
        }
    }
}
