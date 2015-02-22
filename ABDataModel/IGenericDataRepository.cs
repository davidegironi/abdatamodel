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
        void Add(params T[] items);
        void Update(params T[] items);
        void Remove(params T[] items);
        T Find(params object[] keyValues);
        bool CanAdd(ref string[] errors, params T[] items);
        bool CanAdd(params T[] items);
        bool CanUpdate(ref string[] errors, params T[] items);
        bool CanUpdate(params T[] items);
        bool CanRemove(bool checkForeingKeys, ref string[] errors, params T[] items);
        bool CanRemove(bool checkForeingKeys, params T[] items);
        bool CanRemove(ref string[] errors, params T[] items);
        bool CanRemove(params T[] items);
    }
}
