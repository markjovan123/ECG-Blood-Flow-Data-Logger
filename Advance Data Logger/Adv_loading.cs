namespace Advance_Data_Logger
{
    public partial class Adv_loading : Form
    {
        private readonly Func<bool>? Func;
        private readonly int Delay_Timeout;
        public bool Result { get; set; } = false;
        public Adv_loading(Func<bool>? fn, int delay_timeout = 5000)
        {
            InitializeComponent();

            Func = fn;
            Delay_Timeout = delay_timeout;
        }

        private async void Adv_loading_Load(object sender, EventArgs e)
        {
            CenterToScreen();

            if (Func is not null)
            {
                try
                {
                    await Task.Run(() =>
                    {
                        Result = Func();
                    });

                    await Task.Delay(Delay_Timeout);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    Close();
                }
            }
        }
    }
}
