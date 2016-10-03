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
        bool CanLogin { get; }
        bool Login(string request, ref string[] errors);
        bool IsLogin { get; }
        bool CanLogout { get; }
        bool Logout();
        bool IsLogout { get; }
        bool CanSignUp { get; }
        bool SignUp(string request, ref string[] messages, ref string[] errors);
        bool CanSignOut { get; }
        bool SignOut(string request, ref string[] messages, ref string[] errors);
        bool CanChangeParameter(string request);
        bool ChangeParameter(string request, ref string[] messages, ref string[] errors);
        bool CanRestoreParameter(string request);
        bool RestoreParameter(string request, ref string[] messages, ref string[] errors);
        void ShowUserInfoForm();
        bool IsPermissionsEnabled { get; }
    }
}
