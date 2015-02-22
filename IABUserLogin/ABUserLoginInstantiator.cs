#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.IO;
using System.Reflection;

namespace AB.UserLogin
{
    public class ABUserLoginInstantiator
    {
        /// <summary>
        /// Create a UserLogin instance
        /// </summary>
        /// <param name="assemblyPath"></param>
        /// <param name="assemblyArgs"></param>
        /// <returns></returns>
        public static IABUserLogin CreateUserLoginInstance(string assemblyPath, object[] assemblyArgs)
        {
            IABUserLogin ret = new ABUserLoginEmpty();

            string assemblyType = "AB.UserLogin.ABUserLogin";

            try
            {
                Assembly a = Assembly.LoadFile(Path.GetFullPath(assemblyPath));
                Type t = a.GetType(assemblyType);
                ret = (IABUserLogin)Activator.CreateInstance(t, assemblyArgs);
            }
            catch { }

            return ret;
        }
    }
}
