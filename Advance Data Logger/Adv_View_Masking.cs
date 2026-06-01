namespace Advance_Data_Logger
{
    public partial class Adv_View_Masking : Form
    {
        public Vertical_Span_Property Masking_Property { get; } = new();

        public Adv_View_Masking(Vertical_Span_Property? masking_porperty = null)
        {
            InitializeComponent();

            if (masking_porperty is not null)
            {
                Masking_Property = masking_porperty;
            }
        }
        private void Adv_View_Masking_Load(object sender, EventArgs e)
        {
            Load_Default();
        }

        private void Btn_default_Click(object sender, EventArgs e)
        {
            Load_Default();
        }

        private void Load_Default()
        {
            Chk_span.Checked = Masking_Property.IsVisible;
            Txt_max.Value = (decimal)Masking_Property.Y2;
            Txt_min.Value = (decimal)Masking_Property.Y1;
            Trackbar_alpha.Value = Masking_Property.Color.A;
            Color_preview.BackColor = Masking_Property.Color;
        }

        private void Btn_apply_Click(object sender, EventArgs e)
        {
            Masking_Property.IsVisible = Chk_span.Checked;
            Masking_Property.Y1 = (double)Txt_min.Value;
            Masking_Property.Y2 = (double)Txt_max.Value;
            Masking_Property.Color = Color_preview.BackColor;
            Close();
        }

        private void Txt_min_ValueChanged(object sender, EventArgs e)
        {
            NumericUpDown txt = (NumericUpDown)sender;

            if (txt.Value > Txt_max.Value)
            {
                txt.Value = (decimal)Masking_Property.Y1;
                MessageBox.Show("Min value cannot be greater than max value.");
                Adv_Main.Write_Logs("Min value cannot be greater than max value", Global_Variables.Log_Form);
                txt.Select();
                return;
            }
        }

        private void Txt_max_ValueChanged(object sender, EventArgs e)
        {
            NumericUpDown txt = (NumericUpDown)sender;

            if (txt.Value < Txt_min.Value)
            {
                txt.Value = (decimal)Masking_Property.Y2;
                MessageBox.Show("Min value cannot be greater than max value.");
                Adv_Main.Write_Logs("Min value cannot be greater than max value", Global_Variables.Log_Form);
                txt.Select();
                return;
            }
        }

        private void Color_preview_Click(object sender, EventArgs e)
        {
            TrackBar trackbar = Trackbar_alpha;
            Label label = (Label)sender;

            label.BackColor = Adv_Main.Show_Color_Dialog(label);

            int a = trackbar.Value;
            int r = label.BackColor.R;
            int g = label.BackColor.G;
            int b = label.BackColor.B;

            Color_preview.BackColor = Color.FromArgb(alpha: a, red: r, green: g, blue: b);
        }

        private void Trackbar_alpha_Scroll(object sender, EventArgs e)
        {
            TrackBar trackbar = (TrackBar)sender;
            Label label = Color_preview;

            int a = trackbar.Value;
            int r = label.BackColor.R;
            int g = label.BackColor.G;
            int b = label.BackColor.B;

            Color_preview.BackColor = Color.FromArgb(alpha: a, red: r, green: g, blue: b);
        }
    }
}
