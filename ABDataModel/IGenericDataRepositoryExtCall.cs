#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Reflection;

namespace AB.Data.Model
{
    public interface IGenericDataRepositoryExtCall
    {
        /// <summary>
        /// DataModel assembly name attached to this ext call
        /// </summary>
        string DataModelNameAttached { get; }

        /// <summary>
        /// The caller repository, passed as the first constructor parameter
        /// </summary>
        object CallerRepository { get; set; }

        /// <summary>
        /// Enabled attach points for the external methods
        /// </summary>
        GenericDataModel.ExtCallAttachPoint[] EnabledAttachPoints { get; }

        /// <summary>
        /// Attach point for method executed after CanAdd
        /// </summary>
        /// <param name="items"></param>
        /// <param name="errors"></param>
        bool AfterCanAdd(object[] items, ref string[] errors);

        /// <summary>
        /// Attach point for method executed after CanUpdate
        /// </summary>
        /// <param name="items"></param>
        /// <param name="errors"></param>
        bool AfterCanUpdate(object[] items, ref string[] errors);

        /// <summary>
        /// Attach point for method executed after CanRemove
        /// </summary>
        /// <param name="items"></param>
        /// <param name="errors"></param>
        bool AfterCanRemove(object[] items, ref string[] errors);

        /// <summary>
        /// Attach point for method executed before Add
        /// </summary>
        /// <param name="items"></param>
        void BeforeAdd(object[] items);

        /// <summary>
        /// Attach point for method executed after Add
        /// </summary>
        /// <param name="items"></param>
        void AfterAdd(object[] items);

        /// <summary>
        /// Attach point for method executed bedore Update
        /// </summary>
        /// <param name="items"></param>
        void BeforeUpdate(object[] items);

        /// <summary>
        /// Attach point for method executed after Update
        /// </summary>
        /// <param name="items"></param>
        void AfterUpdate(object[] items);

        /// <summary>
        /// Attach point for method executed before Remove
        /// </summary>
        /// <param name="items"></param>
        void BeforeRemove(object[] items);

        /// <summary>
        /// Attach point for method executed after Remove
        /// </summary>
        /// <param name="items"></param>
        void AfterRemove(object[] items);
    }
}
