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
            userLogin.Login(ref errors, null);

            Console.WriteLine("IsLogin:               " + userLogin.IsLogin);
            Console.WriteLine("CanLogout:             " + userLogin.CanLogout);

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
