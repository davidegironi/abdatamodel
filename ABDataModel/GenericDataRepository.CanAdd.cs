#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.IO;
using System.Linq;
using System.Linq.Expressions;

namespace AB.Data.Model
{
    public partial class GenericDataRepository<T, M> : IGenericDataRepository<T, M>
        where T : class
        where M : class
    {
        /// <summary>
        /// Check if items can be added, return error messages
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public virtual bool CanAdd(ref string[] errors, params T[] items)
        {
            bool ret = false;
            errors = new string[] { };

            ret = CheckEntiryEntriesAreValid(ref errors, items);

            if (ret)
            {
                //execute AfterCanAdd from external assembly
                foreach (IGenericDataRepositoryExtCall extCall in extCalls.Where(r => r.EnabledAttachPoints.Contains(GenericDataModel.ExtCallAttachPoint.AfterCanAdd)))
                {
                    try
                    {
                        if (!extCall.AfterCanAdd(items, ref errors))
                        {
                            ret = false;
                            break;
                        }
                    }
                    catch { }
                }
            }

            return ret;
        }

        /// <summary>
        /// Check if items can be added
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool CanAdd(params T[] items)
        {
            string[] errors = new string[] { };
            return CanAdd(ref errors, items);
        }
    }
}