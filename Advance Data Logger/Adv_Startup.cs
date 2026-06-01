using Microsoft.Win32;
using System.Reflection;

namespace Advance_Data_Logger
{
    public partial class Adv_Startup : Form
    {
        public Adv_Startup()
        {
            InitializeComponent();
            Adv_Main.Create_Sys_Dir();
        }

        private void Adv_Startup_Load(object sender, EventArgs e)
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            AssemblyCompanyAttribute? attribute = assembly.GetCustomAttribute<AssemblyCompanyAttribute>();

            string? manufacturer = attribute?.Company;
            string app = "Data Logger";
            string app_name = manufacturer + " " + app;

            if (IsSoftwareInstalled(app_name, null))
            {
                object? reg = Get_App_Install_Path(manufacturer);

                if (reg != null)
                {
                    string? install_path = reg.ToString();

                    if (!string.IsNullOrEmpty(install_path))
                    {
                        if (install_path[..^1] == Environment.CurrentDirectory)
                        {
                            Adv_Main main = new();
                            main.ShowDialog();
                            Close();
                            Application.Exit();
                            return;
                        }
                    }
                }
            }

            MessageBox.Show("Cannot start application. Please contact support.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Application.Exit();
            return;
        }

        public static object? Get_App_Install_Path(string? company)
        {
            using RegistryKey? rk = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\");
            if (rk != null)
            {
                foreach (string key_name in rk.GetSubKeyNames())
                {
                    if (key_name == company)
                    {
                        using RegistryKey? srk = rk.OpenSubKey(key_name);

                        if (srk is not null)
                        {
                            return srk.GetValue("InstallPath");
                        }
                    }
                }
            }
            return null;
        }

        public enum ProgramVersion { x86, x64 }

        private static IEnumerable<string> GetRegisterSubkeys(RegistryKey registryKey)
        {
            return registryKey.GetSubKeyNames().Select(registryKey.OpenSubKey).Select(subkey => subkey.GetValue("DisplayName") as string);
        }

        private static bool CheckNode(RegistryKey registryKey, string applicationName, ProgramVersion? programVersion)
        {
            return GetRegisterSubkeys(registryKey).Any(displayName => displayName != null && displayName.Contains(applicationName) && displayName.Contains(programVersion.ToString()));
        }

        private static bool CheckApplication(string registryKey, string applicationName, ProgramVersion? programVersion)
        {
            RegistryKey key = Registry.LocalMachine.OpenSubKey(registryKey);

            if (key != null)
            {
                if (CheckNode(key, applicationName, programVersion))
                    return true;

                key.Close();
            }

            return false;
        }

        public static bool IsSoftwareInstalled(string applicationName, ProgramVersion? programVersion)
        {
            string[] registryKey = new[] { @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall", @"SOFTWARE\Wow6432Node\Microsoft\Windows\CurrentVersion\Uninstall" };
            return registryKey.Any(key => CheckApplication(key, applicationName, programVersion));
        }
    }
}