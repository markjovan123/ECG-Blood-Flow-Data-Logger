using Microsoft.Win32;

namespace Uninstall
{
    public partial class Actions : Form
    {
        public Actions()
        {
            InitializeComponent();
        }

        public static object? Get_App_Install_Path(string company)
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

        private void Action_Load(object sender, EventArgs e)
        {
            Hide();
            string manufacturer = "Advance";
            string? install = Get_App_Install_Path(manufacturer)?.ToString();

            if (!string.IsNullOrEmpty(install))
            {
                string config = $@"{install}config\";
                string license = $@"{install}license\";

                try
                {
                    if (Directory.Exists(config))
                    {
                        Directory.Delete(config, true );
                    }

                    if (Directory.Exists(license))
                    {
                        Directory.Delete(license, true);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"{ex.Message}");
                }
            }

            Application.Exit();
        }
    }
}
