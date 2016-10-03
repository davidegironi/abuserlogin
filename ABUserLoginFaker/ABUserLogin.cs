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

        public bool CanLogin
        {
            get { return false; }
        }

        public bool Login(string request, ref string[] errors)
        {
            errors = new string[] { };
            return true;
        }

        public bool IsLogin
        {
            get { return true; }
        }

        public bool CanLogout
        {
            get { return false; }
        }

        public bool Logout()
        {
            return false;
        }

        public bool IsLogout
        {
            get { return false; }
        }

        public bool CanSignUp
        {
            get { return false; }
        }

        public bool SignUp(string request, ref string[] messages, ref string[] errors)
        {
            messages = new string[] { };
            errors = new string[] { };
            return false;
        }

        public bool CanSignOut
        {
            get { return false; }
        }

        public bool SignOut(string request, ref string[] messages, ref string[] errors)
        {
            messages = new string[] { };
            errors = new string[] { };
            return false;
        }

        public bool CanChangeParameter(string request)
        {
            return false;
        }

        public bool ChangeParameter(string request, ref string[] messages, ref string[] errors)
        {
            messages = new string[] { };
            errors = new string[] { };
            return false;
        }

        public bool CanRestoreParameter(string request)
        {
            return false;
        }

        public bool RestoreParameter(string request, ref string[] messages, ref string[] errors)
        {
            messages = new string[] { };
            errors = new string[] { };
            return false;
        }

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
