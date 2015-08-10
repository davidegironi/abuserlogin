#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Windows.Forms;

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
        
        public bool IsLogin
        {
            get
            {
                return false;
            }
        }

        public void Login()
        {
            new FormLogin(this).ShowDialog();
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
