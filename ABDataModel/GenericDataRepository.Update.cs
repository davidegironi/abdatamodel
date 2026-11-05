#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
#if NETFRAMEWORK
using System.Data.Entity;
#else
using Microsoft.EntityFrameworkCore;
#endif
using System.Linq;

namespace AB.Data.Model
{
    public partial class GenericDataRepository<T, M> : IGenericDataRepository<T, M>
        where T : class
        where M : class
    {
        /// <summary>
        /// Update items
        /// </summary>
        /// <param name="items"></param>
        public virtual void Update(params T[] items)
        {
            //execute BeforeUpdate from external assembly
            foreach (IGenericDataRepositoryExtCall extCall in extCalls.Where(r => r.EnabledAttachPoints.Contains(GenericDataModel.ExtCallAttachPoint.BeforeUpdate)))
            {
                try
                {
                    extCall.BeforeUpdate(items);
                }
                catch { }
            }

            //udpate items
            using (var context = (DbContext)Activator.CreateInstance(ContextType, ContextParameters))
            {
                foreach (T item in items)
                {
                    //set entity state
                    context.Entry(item).State = EntityState.Modified;
                }
                context.SaveChanges();
            }

            //execute AfterUpdate from external assembly
            foreach (IGenericDataRepositoryExtCall extCall in extCalls.Where(r => r.EnabledAttachPoints.Contains(GenericDataModel.ExtCallAttachPoint.AfterUpdate)))
            {
                try
                {
                    extCall.AfterUpdate(items);
                }
                catch { }
            }
        }

        /// <summary>
        /// Update items, do check actions, return error messages, if any exception raised build the exception string
        /// </summary>
        /// <param name="errors"></param>
        /// <param name="exceptionTrace"></param>
        /// <param name="items"></param>
        /// <returns></returns>
        public bool Update(ref string[] errors, ref string exceptionTrace, params T[] items)
        {
            bool ret = false;
            exceptionTrace = "";

            try
            {
                //check if item can be updated
                if (CanUpdate(ref errors, items))
                {
                    try
                    {
                        //try to update item
                        Update(items);
                        ret = true;
                    }
                    catch (Exception ex)
                    {
                        //build string for exception raised during context commit
                        try
                        {
                            GetExceptionString(ref exceptionTrace, 0, ex);
                        }
                        catch
                        {
                            exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //build string for exception raised during check actions
                try
                {
                    GetExceptionString(ref exceptionTrace, 0, ex);
                }
                catch
                {
                    exceptionTrace = "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                }
            }

            return ret;
        }
    }
}