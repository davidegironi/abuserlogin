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
            get { return "FUser"; }
        }

        public string Displayname
        {
            get { return "F User"; }
        }

        public string LogUsername
        {
            get { return "FUser"; }
        }

        public bool IsLogin
        {
            get { return true; }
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
            get { return false; }
        }

        #endregion

        public ABUserLogin()
        { }

    }
}
