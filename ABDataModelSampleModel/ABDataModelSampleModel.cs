using AB.Data.Model;
using AB.DataModelSample.Model.Entity;
using System;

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
            Type contextType = typeof(abdatamodelsampleEntities);
            object[] contextParameters = null;

            Initialize(loadExtCalls, contextType, contextParameters);
        }
    }
}
