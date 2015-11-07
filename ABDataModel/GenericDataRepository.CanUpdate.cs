#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Linq;

namespace AB.Data.Model
{
    public partial class GenericDataRepository<T, M> : IGenericDataRepository<T, M>
        where T : class
        where M : class
    {
        /// <summary>
        /// Check if items can be update, return error messages
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public virtual bool CanUpdate(ref string[] errors, params T[] items)
        {
            bool ret = false;
            errors = new string[] { };

            ret = CheckEntiryEntriesAreValid(ref errors, items);

            if (ret)
            {
                //execute AfterCanUpdate from external assembly
                foreach (IGenericDataRepositoryExtCall extCall in extCalls.Where(r => r.EnabledAttachPoints.Contains(GenericDataModel.ExtCallAttachPoint.AfterCanUpdate)))
                {
                    try
                    {
                        if (!extCall.AfterCanUpdate(items, ref errors))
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
        /// Check if items can be updated
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool CanUpdate(params T[] items)
        {
            string[] errors = new string[] { };
            return CanUpdate(ref errors, items);
        }
    }
}