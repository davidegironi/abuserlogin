#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

namespace AB.UserLogin
{
    public interface IABUserLogin
    {
        int Id { get; }
        string Username { get; }
        string Displayname { get; }
        string LogUsername { get; }
        bool IsLogin { get; }
        bool CanLogout { get; }
        void Login(ref string[] errors, params object[] values);
        void Logout();
        void ShowUserInfoForm();
        bool IsPermissionsEnabled { get; }
    }
}
