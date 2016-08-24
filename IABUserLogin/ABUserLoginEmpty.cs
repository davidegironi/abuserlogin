#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

namespace AB.UserLogin
{
    public class ABUserLoginEmpty : IABUserLogin
    {
        public int Id
        {
            get { return -1; }
        }

        public string Username
        {
            get { return ""; }
        }

        public string Displayname
        {
            get { return ""; }
        }

        public string LogUsername
        {
            get { return ""; }
        }

        public bool IsLogin
        {
            get { return false; }
        }

        public void Login(ref string[] errors, params object[] values)
        {
            errors = new string[] { };
        }

        public void Logout()
        { }

        public bool CanLogout
        {
            get { return false; }
        }

        public void ShowUserInfoForm()
        { }

        public bool IsPermissionsEnabled
        {
            get { return true; }
        }

    }
}
