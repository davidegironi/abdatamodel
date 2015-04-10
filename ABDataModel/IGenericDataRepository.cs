#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace AB.Data.Model
{
    public interface IGenericDataRepository<T, M>
        where T : class
        where M : class
    {
        IList<T> List(Func<T, bool> predicate, params Expression<Func<T, object>>[] navigationProperties);
        IList<T> List(params Expression<Func<T, object>>[] navigationProperties);
        T Find(params object[] keyValues);
        void Add(params T[] items);
        bool Add(ref string[] errors, ref string exceptionTrace, params T[] items);
        void Update(params T[] items);
        bool Update(ref string[] errors, ref string exceptionTrace, params T[] items);
        void Remove(params T[] items);
        bool Remove(bool checkForeingKeys, string[] excludedForeingKeys, ref string[] errors, ref string exceptionTrace, params T[] items);
        bool Remove(bool checkForeingKeys, ref string[] errors, ref string exceptionTrace, params T[] items);
        bool Remove(ref string[] errors, ref string exceptionTrace, params T[] items);        
        bool CanAdd(ref string[] errors, params T[] items);
        bool CanAdd(params T[] items);
        bool CanUpdate(ref string[] errors, params T[] items);
        bool CanUpdate(params T[] items);
        bool CanRemove(bool checkForeingKeys, string[] excludedForeingKeys, ref string[] errors, params T[] items);
        bool CanRemove(bool checkForeingKeys, ref string[] errors, params T[] items);
        bool CanRemove(bool checkForeingKeys, params T[] items);
        bool CanRemove(ref string[] errors, params T[] items);
        bool CanRemove(params T[] items);
    }
}
