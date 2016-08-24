#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

namespace AB.UserLogin
{
    public class ABUserLogin : IABUserLogin
    {
        #region IABUserLogin Members

        public int Id
        {
            get { return 1; }
        }

        public string Username
        {
            get { return "Test"; }
        }

        public string Displayname
        {
            get { return "User Test"; }
        }

        public string LogUsername
        {
            get { return "UserTest"; }
        }

        public bool IsLogin
        {
            get { return false; }
        }

        public bool CanLogout
        {
            get { return false; }
        }

        public void Login(ref string[] errors, params object[] values)
        {
            errors = new string[] { };
        }

        public void Logout()
        { }

        public void ShowUserInfoForm()
        { }

        public bool IsPermissionsEnabled
        {
            get { return true; }
        }

        #endregion
    }
}
