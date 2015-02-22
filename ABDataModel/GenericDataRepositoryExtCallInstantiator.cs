#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.IO;
using System.Reflection;

namespace AB.Data.Model
{
    internal class GenericDataRepositoryExtCallInstantiator
    {
        /// <summary>
        /// Create a GenericDataRepositoryExtCall instance
        /// </summary>
        /// <param name="assemblyPath"></param>
        /// <param name="assemblyArgs"></param>
        /// <returns></returns>
        public static IGenericDataRepositoryExtCall CreateGenericDataRepositoryExtCallInstance(string assemblyPath, object[] assemblyArgs)
        {
            IGenericDataRepositoryExtCall ret = null;

            string assemblyType = "AB.Data.Model.ExtCall.GenericDataRepositoryExtCall";

            try
            {
                Assembly a = Assembly.LoadFile(Path.GetFullPath(assemblyPath));
                Type t = a.GetType(assemblyType);
                ret = (IGenericDataRepositoryExtCall)Activator.CreateInstance(t, assemblyArgs);
            }
            catch { }

            return ret;
        }
    }
}
