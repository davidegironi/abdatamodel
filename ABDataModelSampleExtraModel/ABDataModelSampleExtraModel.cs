#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using AB.Data.Model;
using AB.DataModelSampleExtra.Model.Entity;

namespace AB.DataModelSampleExtra.Model
{
    public class ABDataModelSampleExtraModel : GenericDataModel
    {
        // Repositories
        public TagsExtraRepository TagsExtra { get; private set; }
        public TagsExtraDetachedRepository TagsExtraDetached { get; private set; }

        /// <summary>
        /// Initialize the model
        /// </summary>
        /// <param name="loadExtCalls"></param>
        public ABDataModelSampleExtraModel(bool loadExtCalls)
        {
            Type contextType = typeof(abdatamodelsampleextraEntities);
            object[] contextParameters = null;

            Initialize(loadExtCalls, contextType, contextParameters);
        }
    }
}
