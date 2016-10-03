using System;
using System.Configuration;
using System.Linq;

namespace AB.UserLogin.Test
{
    class Program
    {
        static void Main(string[] args)
        {
            //Load UserLogin
            string assemblyPath = ConfigurationManager.AppSettings["userLoginPath"];
            object[] assemblyArgs = ConfigurationManager.AppSettings.AllKeys.Where(key => key.StartsWith("userLoginArgs")).Select(key => ConfigurationManager.AppSettings[key]).ToArray();
            IABUserLogin userLogin = ABUserLoginInstantiator.CreateUserLoginInstance(assemblyPath, assemblyArgs);

            string[] errors = new string[] { };
            userLogin.Login(null, ref errors);

            Console.WriteLine("CanLogin:              " + userLogin.CanLogin);
            Console.WriteLine("IsLogin:               " + userLogin.IsLogin);
            Console.WriteLine("CanLogout:             " + userLogin.CanLogout);
            Console.WriteLine("IsLogout:              " + userLogin.IsLogout);

            Console.WriteLine("CanSignUp:             " + userLogin.CanSignUp);
            Console.WriteLine("CanSignOut:            " + userLogin.CanSignOut);
            Console.WriteLine("CanChangeParameter:    " + userLogin.CanChangeParameter("parameter"));
            Console.WriteLine("CanRestoreParameter:   " + userLogin.CanRestoreParameter("parameter"));

            Console.WriteLine("Id:                    " + userLogin.Id);
            Console.WriteLine("Username:              " + userLogin.Username);
            Console.WriteLine("Displayname:           " + userLogin.Displayname);
            Console.WriteLine("LogUsername:           " + userLogin.LogUsername);

            Console.WriteLine("IsPermissionsEnabled : " + userLogin.IsPermissionsEnabled);

            userLogin.ShowUserInfoForm();

            Console.ReadKey();
        }
    }
}
