#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Logger.Objects;
using System.Collections.Generic;

namespace AB.Data.Model
{
    public interface IGenericDataLoggedRepository<T, M> : IGenericDataRepository<T, M>
        where T : class
        where M : class
    {
        void Add(bool loggerEnabled, params T[] items);
        bool Add(bool loggerEnabled, ref string[] errors, ref string exceptionTrace, params T[] items);
        void Update(bool loggerEnabled, params T[] items);
        bool Update(bool loggerEnabled, ref string[] errors, ref string exceptionTrace, params T[] items);
        void Remove(bool loggerEnabled, params T[] items);
        bool Remove(bool loggerEnabled, bool checkForeingKeys, string[] excludedForeingKeys, ref string[] errors, ref string exceptionTrace, params T[] items);
        IEnumerable<LoggerSQL> GetLogs(T item);
    }
}
