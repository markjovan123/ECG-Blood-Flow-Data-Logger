using System.Data;
using ScottPlot;
using ScottPlot.Plottables;
using ScottPlot.WinForms;
using Timer = System.Windows.Forms.Timer;

namespace Advance_Data_Logger
{
    public partial class Adv_Annotation : Form
    {
        public DataTable Sbp_Annotation_Table;
        public Data_Logger_Output? Output_Data;
        private readonly Timer Get_Latest_Update;
        private readonly Crosshair Crosshair7;
        private readonly Scatter? Scatter_Plot;

        public Adv_Annotation(Data_Logger_Output? output_data = null)
        {
            InitializeComponent();
            Sbp_Annotation_Table = Create_Table(new string[] { "Time", "SBP Index", "Remarks", "Count", "Index" }, new Type[] { typeof(string), typeof(double), typeof(string), typeof(int), typeof(int) });
            Crosshair7 = Chrt_annotation.Plot.Add.Crosshair(0, 0);
            Output_Data = output_data;

            /*Output_Data = new();
            Output_Data.Sbp_Index_Timeline.Add(Adv_Main.Convert_To_OAdate(0));
            Output_Data.Sbp_Index_Value.Add(0);
            Output_Data.Sbp_Index_Timeline.Add(Adv_Main.Convert_To_OAdate(1686));
            Output_Data.Sbp_Index_Value.Add(0.71);*/

            if (Output_Data is not null)
            {
                if (Output_Data.Sbp_Index_Timeline.Count > 0)
                {
                    Scatter_Plot = Chrt_annotation.Plot.Add.Scatter(Output_Data.Sbp_Index_Timeline, Output_Data.Sbp_Index_Value);
                }
            }
            Crosshair7.IsVisible = false;

            Chrt_annotation.MouseMove += (s, e) =>
            {
                FormsPlot chart = Chrt_annotation;
                Scatter? scatter_plot = Scatter_Plot;

                if (scatter_plot is not null)
                {
                    // determine where the mouse is and get the nearest point
                    Pixel mousePixel = new(e.Location.X, e.Location.Y);
                    Coordinates mouseLocation = chart.Plot.GetCoordinates(mousePixel);
                    DataPoint nearest = scatter_plot.Data.GetNearest(mouseLocation, chart.Plot.LastRender, 75);

                    // place the crosshair over the highlighted point
                    if (nearest.IsReal)
                    {
                        Crosshair7.LineStyle.Pattern = LinePattern.DenselyDashed;
                        Crosshair7.IsVisible = true;
                        Crosshair7.Position = nearest.Coordinates;
                        chart.Refresh();
                        Text = $"Selected Index={nearest.Index}, X={nearest.X:0.##}, Y={nearest.Y:0.##}";
                    }

                    // hide the crosshair when no point is selected
                    if (!nearest.IsReal && Crosshair7.IsVisible)
                    {
                        Crosshair7.IsVisible = false;
                        chart.Refresh();
                        Text = $"Add Notes: SBP Index";
                    }
                }            
            };

            Get_Latest_Update = new() { Enabled = false, Interval = 1000 };
            Get_Latest_Update.Tick += Get_Latest_Update_Tick;
        }

        private void Get_Latest_Update_Tick(object? sender, EventArgs e)
        {
            Invoke(() =>
            {
                if (Output_Data is not null)
                {
                    Output_Data.Sbp_Index_Timeline.Add(Adv_Main.Convert_To_OAdate(ms));
                    Output_Data.Sbp_Index_Value.Add(0.71);
                    ms += 990;
                }

                Chrt_annotation.Plot.Axes.AutoScale();
                Chrt_annotation.Refresh();
            });
        }

        private void Adv_Annotation_Load(object sender, EventArgs e)
        {
            Dgv_annotation.DataSource = Sbp_Annotation_Table;

            foreach (DataGridViewColumn column in Dgv_annotation.Columns)
            {
                if (column.Name != "Remarks")
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                }
                else
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }

                if (column.Name == "Index")
                {
                    //column.Visible = false;
                }
            }
           
            if (Screen.PrimaryScreen is not null)
            {
                Width = Screen.PrimaryScreen.WorkingArea.Width;
            }

            CenterToParent();
        }

        public static DataTable Create_Table(string[] column_names, Type[] datatypes)
        {
            DataTable dt = new();

            for (int i = 0; column_names is not null && datatypes is not null && i < column_names.Length; i++)
                dt.Columns.Add(new DataColumn(column_names[i], datatypes[i]));


            return dt;
        }

        int count = 1;
        int index = 0;
        int ms = 1686;

        private void Btn_save_Click(object sender, EventArgs e)
        {
            if (Sbp_Annotation_Table is not null)
            {
                Chrt_annotation.Refresh();

                DataRow row = Sbp_Annotation_Table.NewRow();

                row[0] = new DateTime(1899, 12, 30, 0, 0, 0).AddMilliseconds(ms).ToString("HH:mm:ss.fff");
                row[1] = 0.71;
                row[2] = "This is a sample remarks";
                row[3] = count;
                row[4] = index;

                count++;
                index++;
                ms += 990;

                Sbp_Annotation_Table.Rows.Add(row);
            }
        }

        private void Adv_Annotation_FormClosing(object sender, FormClosingEventArgs e)
        {
            Hide();
            e.Cancel = true;
        }

        private void Chk_get_latest_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox checkbox = (CheckBox)sender;
            Get_Latest_Update.Enabled = checkbox.Checked;
        }
    }
}
