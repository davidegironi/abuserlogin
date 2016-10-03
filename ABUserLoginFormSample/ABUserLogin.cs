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
            get;
            protected set;
        }

        public string Username
        {
            get;
            protected set;
        }

        public string Displayname
        {
            get;
            protected set;
        }

        public string LogUsername
        {
            get;
            protected set;
        }

        public bool CanLogin
        {
            get
            {
                return true;
            }
        }

        public bool Login(string request, ref string[] errors)
        {
            errors = new string[] { };
            new FormLogin(this).ShowDialog();
            return true;
        }

        public bool IsLogin
        {
            get
            {
                return true;
            }
        }

        public bool CanLogout
        {
            get
            {
                return false;
            }
        }

        public bool Logout()
        {
            return false;
        }

        public bool IsLogout
        {
            get
            {
                return !IsLogin;
            }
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
            get { return true; }
        }

        #endregion

        public ABUserLogin(params object[] args)
        {
            Id = -1;
            Username = null;
            Displayname = null;
            LogUsername = null;
        }

        internal void SetId(int id)
        {
            Id = id;
        }

        internal void SetUsername(string username)
        {
            Username = username;
        }

        internal void SetDisplayname(string displayname)
        {
            Displayname = displayname;
        }

        internal void SetLogUsername(string logUsername)
        {
            LogUsername = (logUsername.Length > 256 ? logUsername.Substring(0, 256 - 3) + "..." : logUsername);
        }

    }
}
