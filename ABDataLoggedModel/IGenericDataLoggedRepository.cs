#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

namespace AB.Data.Model
{
    public interface IGenericDataLoggedRepository<T, M> : IGenericDataRepository<T, M>
        where T : class
        where M : class
    {
        void Add(bool logEnabled, params T[] items);
        void Update(bool logEnabled, params T[] items);
        void Remove(bool logEnabled, params T[] items);
    }
}
