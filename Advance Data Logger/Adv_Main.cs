using AdvanceCalcSBPidx;
using ScottPlot;
using ScottPlot.Plottables;
using ScottPlot.WinForms;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Management;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using Color = System.Drawing.Color;
using Label = System.Windows.Forms.Label;

namespace Advance_Data_Logger
{
    public partial class Adv_Main : Form
    {
        #region Declaration
        //Constant
        public const int Ms_In_Sec = 1000;

        //Data Logger Object Instance
        public Class1 Data_Logger;
        public Data_Logger_Config Config;
        public DllStatus Last_Data_Logger_Status;
        public ushort Last_Battery_Power_Code;

        //Variables Instance
        public double Dump_Interval;

        //API
        private double Sbp_Avg = 0;
        private int Sbp_Calc_Start_Index = 0;
        private int Calc_Index = 0;

        //Flags
        private static int Buffer_Index = 0;
        private static int Sbpi_Buffer_Index = 0;
        private static bool Data_Error_Detected = false;
        private static readonly object API_Start_Lock = new();
        private static readonly object API_Stop_Lock = new();
        private static bool Chart_Is_Busy = false;
        private static bool Start_Sbp_Index_Calc = false;
        private RadioButton Last_Selected_Channel { get; set; }
        private IYAxis Last_Selected_Axis { get; set; }

        //Object Instance
        private List<double> Timeline;
        private List<double> Sbp_Index_Timeline;
        private List<double> Channel1;
        private List<double> Channel2;
        private List<double> Channel3;
        private List<double> Channel4;
        private List<double> Channel5;
        private List<double> Channel6;
        private List<double> Sbp_Index_Value;

        private List<double> Flow_Prev_Time;
        private List<double> Flow_Low_Time;
        private List<double> Flow_Peak_Time;
        private List<double> Flow_Prev_Location;
        private List<double> Flow_Low_Location;
        private List<double> Flow_Peak_Location;

        private List<double> RR;
        private List<double> C;
        private List<double> Tu;

        private Signal Channel1_Plot;
        private Signal Channel2_Plot;
        private Signal Channel3_Plot;
        private Signal Channel4_Plot;
        private Signal Channel5_Plot;
        private Signal Channel6_Plot;
        private Scatter Channel7_Plot;

        private VerticalSpan Channel7_Vs;
        private VerticalSpan Channel7_Vs_Combine;

        private Signal SignalY_Channel1_Separate;
        private Signal SignalY_Channel2_Separate;
        private Signal SignalY_Channel3_Separate;
        private Signal SignalY_Channel4_Separate;
        private Signal SignalY_Channel5_Separate;
        private Signal SignalY_Channel6_Separate;
        private Scatter Scatter_Plot_Channel7_Separate;

        private IYAxis YAxis2;
        private IYAxis YAxis3;
        private IYAxis YAxis4;
        private IYAxis YAxis5;
        private IYAxis YAxis6;
        private IYAxis YAxis7;

        private ScottPlot.AxisRules.MaximumBoundary YAxis_Combine_Rule1;
        private ScottPlot.AxisRules.MaximumBoundary YAxis_Combine_Rule2;
        private ScottPlot.AxisRules.MaximumBoundary YAxis_Combine_Rule3;
        private ScottPlot.AxisRules.MaximumBoundary YAxis_Combine_Rule4;
        private ScottPlot.AxisRules.MaximumBoundary YAxis_Combine_Rule5;
        private ScottPlot.AxisRules.MaximumBoundary YAxis_Combine_Rule6;
        private ScottPlot.AxisRules.MaximumBoundary YAxis_Combine_Rule7;

        private ScottPlot.AxisRules.MaximumBoundary YAxis_Rule1;
        private ScottPlot.AxisRules.MaximumBoundary YAxis_Rule2;
        private ScottPlot.AxisRules.MaximumBoundary YAxis_Rule3;
        private ScottPlot.AxisRules.MaximumBoundary YAxis_Rule4;
        private ScottPlot.AxisRules.MaximumBoundary YAxis_Rule5;
        private ScottPlot.AxisRules.MaximumBoundary YAxis_Rule6;
        private ScottPlot.AxisRules.MaximumBoundary YAxis_Rule7;

        public Data_Logger_Output Logger;
        public Data_Logger_Output? View_Data;
        public System.Windows.Forms.Timer Chart_Refresher;
        public System.Windows.Forms.Timer Buffer_Pool;
        public System.Windows.Forms.Timer Data_Dumper;
        public Adv_Log Log_Form;
        public Adv_Annotation? Annotation_Form;

        //Dummy
        private readonly System.Windows.Forms.Timer Emulation;
        #endregion

        #region Prevent Sleep
        // Import SetThreadExecutionState function from kernel32.dll
        [LibraryImport("kernel32.dll", SetLastError = true)]
        private static partial EXECUTION_STATE SetThreadExecutionState(EXECUTION_STATE esFlags);

        // Execution state flags
        [FlagsAttribute]
        public enum EXECUTION_STATE : uint
        {
            ES_CONTINUOUS = 0x80000000,
            ES_SYSTEM_REQUIRED = 0x00000001,
            ES_DISPLAY_REQUIRED = 0x00000002,
            ES_USER_PRESENT = 0x00000004,
            ES_AWAYMODE_REQUIRED = 0x00000040,
            ES_POWER_REQUIRED = 0x00000020
        }
        #endregion

        /*private readonly Crosshair Crosshair1;
        private readonly Crosshair Crosshair2;
        private readonly Crosshair Crosshair3;
        private readonly Crosshair Crosshair4;
        private readonly Crosshair Crosshair5;
        private readonly Crosshair Crosshair6;*/

        private readonly Crosshair Crosshair7;

        private Scatter? Ecg_Peak;
        private Scatter? Flow_Prev;
        private Scatter? Flow_Low;
        private Scatter? Flow_Peak;
        private List<double> Channel1_Peak;

        private List<Text> Channel1_Peak_Text = new();
        private List<Text> Channel2_Prev_Text = new();
        private List<Text> Channel2_Low_Text = new();
        private List<Text> Channel2_Peak_Text = new();
        private List<Text> Channel7_Text = new();

        public Adv_Main()
        {
            #region //<Do not re-order or edit these lines execution code>
            InitializeComponent();
            Create_Sys_Dir();
            Log_Form = new();
            Config = Init_Sys_Config();
            Data_Logger = new();
            Logger = new()
            {
                Sbp_Index_Masking_Property = Config.Vs7_Property
            };
            Log_Form.API = Data_Logger;
            #endregion
            //<Do not re-order the line execution code/>.

            /*Crosshair1 = Chrt_channel1.Plot.Add.Crosshair(0, 0);
            Crosshair2 = Chrt_channel2.Plot.Add.Crosshair(0, 0);
            Crosshair3 = Chrt_channel3.Plot.Add.Crosshair(0, 0);
            Crosshair4 = Chrt_channel4.Plot.Add.Crosshair(0, 0);
            Crosshair5 = Chrt_channel5.Plot.Add.Crosshair(0, 0);
            Crosshair6 = Chrt_channel6.Plot.Add.Crosshair(0, 0);*/

            Crosshair7 = Chrt_channel7.Plot.Add.Crosshair(0, 0);
            Crosshair7.IsVisible = false;

            #region Local Settings
            Dump_Interval = 60 * Ms_In_Sec;
            #endregion

            #region Chart Variables
            Timeline = new();
            Channel1 = new();
            Channel2 = new();
            Channel3 = new();
            Channel4 = new();
            Channel5 = new();
            Channel6 = new();
            Sbp_Index_Timeline = new();
            Sbp_Index_Value = new();

            Channel1_Peak = new();
            Flow_Prev_Time = new();
            Flow_Low_Time = new();
            Flow_Peak_Time = new();

            Flow_Prev_Location = new();
            Flow_Low_Location = new();
            Flow_Peak_Location = new();

            YAxis2 = Create_Axis(Chrt_data_logger_combine, Config.Channel2_Name, System_Color_To_Scottplot_Color(Config.Channel2_Color), false, 20);
            YAxis3 = Create_Axis(Chrt_data_logger_combine, Config.Channel3_Name, System_Color_To_Scottplot_Color(Config.Channel3_Color), false, 20);
            YAxis4 = Create_Axis(Chrt_data_logger_combine, Config.Channel4_Name, System_Color_To_Scottplot_Color(Config.Channel4_Color), false, 20);
            YAxis5 = Create_Axis(Chrt_data_logger_combine, Config.Channel5_Name, System_Color_To_Scottplot_Color(Config.Channel5_Color), false, 20);
            YAxis6 = Create_Axis(Chrt_data_logger_combine, Config.Channel6_Name, System_Color_To_Scottplot_Color(Config.Channel6_Color), false, 20);
            YAxis7 = Create_Axis(Chrt_data_logger_combine, Config.Channel_SBP_Index_Name, System_Color_To_Scottplot_Color(Config.Channel_SBP_Index_Color), false, 20);

            Channel1_Plot = Chrt_data_logger_combine.Plot.Add.Signal(Channel1, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel1_Color));
            Channel1_Plot.Label = Config.Channel1_Name;
            Channel1_Plot.Axes.YAxis = Chrt_data_logger_combine.Plot.Axes.Left;

            Channel2_Plot = Chrt_data_logger_combine.Plot.Add.Signal(Channel2, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel2_Color));
            Channel2_Plot.Label = Config.Channel2_Name;
            Channel2_Plot.Axes.YAxis = YAxis2;

            Channel3_Plot = Chrt_data_logger_combine.Plot.Add.Signal(Channel3, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel3_Color));
            Channel3_Plot.Label = Config.Channel3_Name;
            Channel3_Plot.Axes.YAxis = YAxis3;

            Channel4_Plot = Chrt_data_logger_combine.Plot.Add.Signal(Channel4, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel4_Color));
            Channel4_Plot.Label = Config.Channel4_Name;
            Channel4_Plot.Axes.YAxis = YAxis4;

            Channel5_Plot = Chrt_data_logger_combine.Plot.Add.Signal(Channel5, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel5_Color));
            Channel5_Plot.Label = Config.Channel5_Name;
            Channel5_Plot.Axes.YAxis = YAxis5;

            Channel6_Plot = Chrt_data_logger_combine.Plot.Add.Signal(Channel6, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel6_Color));
            Channel6_Plot.Label = Config.Channel6_Name;
            Channel6_Plot.Axes.YAxis = YAxis6;

            Channel7_Plot = Chrt_data_logger_combine.Plot.Add.Scatter(Sbp_Index_Timeline, Sbp_Index_Value, System_Color_To_Scottplot_Color(Config.Channel_SBP_Index_Color));
            Channel7_Plot.Label = Config.Channel_SBP_Index_Name;
            Channel7_Plot.Axes.YAxis = YAxis7;
            Channel7_Plot.MarkerSize = 10;
            Channel7_Plot.LineWidth = 0;

            //separate chart
            SignalY_Channel1_Separate = Chrt_channel1.Plot.Add.Signal(Channel1, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel1_Color));
            SignalY_Channel1_Separate.Axes.YAxis = Chrt_channel1.Plot.Axes.Left;
            SignalY_Channel1_Separate.Label = Config.Channel1_Name;

            SignalY_Channel2_Separate = Chrt_channel2.Plot.Add.Signal(Channel2, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel2_Color));
            SignalY_Channel2_Separate.Axes.YAxis = Chrt_channel2.Plot.Axes.Left;
            SignalY_Channel2_Separate.Label = Config.Channel2_Name;

            SignalY_Channel3_Separate = Chrt_channel3.Plot.Add.Signal(Channel3, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel3_Color));
            SignalY_Channel3_Separate.Axes.YAxis = Chrt_channel3.Plot.Axes.Left;
            SignalY_Channel3_Separate.Label = Config.Channel3_Name;

            SignalY_Channel4_Separate = Chrt_channel4.Plot.Add.Signal(Channel4, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel4_Color));
            SignalY_Channel4_Separate.Axes.YAxis = Chrt_channel4.Plot.Axes.Left;
            SignalY_Channel4_Separate.Label = Config.Channel4_Name;

            SignalY_Channel5_Separate = Chrt_channel5.Plot.Add.Signal(Channel5, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel5_Color));
            SignalY_Channel5_Separate.Axes.YAxis = Chrt_channel5.Plot.Axes.Left;
            SignalY_Channel5_Separate.Label = Config.Channel5_Name;

            SignalY_Channel6_Separate = Chrt_channel6.Plot.Add.Signal(Channel6, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel6_Color));
            SignalY_Channel6_Separate.Axes.YAxis = Chrt_channel6.Plot.Axes.Left;
            SignalY_Channel6_Separate.Label = Config.Channel6_Name;

            Scatter_Plot_Channel7_Separate = Chrt_channel7.Plot.Add.Scatter(Sbp_Index_Timeline, Sbp_Index_Value, System_Color_To_Scottplot_Color(Config.Channel_SBP_Index_Color));
            Scatter_Plot_Channel7_Separate.Axes.YAxis = Chrt_channel7.Plot.Axes.Left;
            Scatter_Plot_Channel7_Separate.Label = Config.Channel_SBP_Index_Name;

            Channel7_Vs_Combine = Chrt_data_logger_combine.Plot.Add.VerticalSpan(y1: Config.Vs7_Property.Y1, y2: Config.Vs7_Property.Y2, color: System_Color_To_Scottplot_Color(Config.Vs7_Property.Color));
            Channel7_Vs_Combine.IsDraggable = Config.Vs7_Property.IsDraggable;
            Channel7_Vs_Combine.IsResizable = Config.Vs7_Property.IsResizable;
            Channel7_Vs_Combine.IsVisible = Config.Vs7_Property.IsVisible;
            Channel7_Vs_Combine.Axes.YAxis = YAxis7;

            Channel7_Vs = Chrt_channel7.Plot.Add.VerticalSpan(y1: Config.Vs7_Property.Y1, y2: Config.Vs7_Property.Y2, color: System_Color_To_Scottplot_Color(Config.Vs7_Property.Color));
            Channel7_Vs.IsDraggable = Config.Vs7_Property.IsDraggable;
            Channel7_Vs.IsResizable = Config.Vs7_Property.IsResizable;
            Channel7_Vs.IsVisible = Config.Vs7_Property.IsVisible;

            if (Channel1_Plot.Axes.YAxis is not null)
            {
                Channel1_Plot.Axes.YAxis.TickLabelStyle.ForeColor = System_Color_To_Scottplot_Color(Config.Channel1_Color);
                Channel1_Plot.Axes.YAxis.Label.ForeColor = System_Color_To_Scottplot_Color(Config.Channel1_Color);
                Channel1_Plot.Axes.YAxis.Label.Text = Config.Channel1_Name;
                Channel1_Plot.Axes.YAxis.Label.Bold = true;
                Channel1_Plot.Axes.YAxis.FrameLineStyle.Color = System_Color_To_Scottplot_Color(Config.Channel1_Color);
                Channel1_Plot.Axes.YAxis.FrameLineStyle.Width = 3;
                Channel1_Plot.Axes.YAxis.Label.FontSize = 20;
                Channel1_Plot.Axes.YAxis.Label.SetBestFont();
            }

            YAxis_Combine_Rule1 = Create_Axis_Rule(Chrt_data_logger_combine, Chrt_data_logger_combine.Plot.Axes.Left, Convert_To_OAdate(86400, "s"));
            YAxis_Combine_Rule2 = Create_Axis_Rule(Chrt_data_logger_combine, Channel2_Plot.Axes.YAxis, Convert_To_OAdate(86400, "s"));
            YAxis_Combine_Rule3 = Create_Axis_Rule(Chrt_data_logger_combine, Channel3_Plot.Axes.YAxis, Convert_To_OAdate(86400, "s"));
            YAxis_Combine_Rule4 = Create_Axis_Rule(Chrt_data_logger_combine, Channel4_Plot.Axes.YAxis, Convert_To_OAdate(86400, "s"));
            YAxis_Combine_Rule5 = Create_Axis_Rule(Chrt_data_logger_combine, Channel5_Plot.Axes.YAxis, Convert_To_OAdate(86400, "s"));
            YAxis_Combine_Rule6 = Create_Axis_Rule(Chrt_data_logger_combine, Channel6_Plot.Axes.YAxis, Convert_To_OAdate(86400, "s"));
            YAxis_Combine_Rule7 = Create_Axis_Rule(Chrt_data_logger_combine, Chrt_data_logger_combine.Plot.Axes.Right, Convert_To_OAdate(86400, "s"));

            Chrt_data_logger_combine.Plot.Axes.Rules.Add(YAxis_Combine_Rule1);
            Chrt_data_logger_combine.Plot.Axes.Rules.Add(YAxis_Combine_Rule2);
            Chrt_data_logger_combine.Plot.Axes.Rules.Add(YAxis_Combine_Rule3);
            Chrt_data_logger_combine.Plot.Axes.Rules.Add(YAxis_Combine_Rule4);
            Chrt_data_logger_combine.Plot.Axes.Rules.Add(YAxis_Combine_Rule5);
            Chrt_data_logger_combine.Plot.Axes.Rules.Add(YAxis_Combine_Rule6);
            Chrt_data_logger_combine.Plot.Axes.Rules.Add(YAxis_Combine_Rule7);

            YAxis_Rule1 = Create_Axis_Rule(Chrt_channel1, Chrt_channel1.Plot.Axes.Left, Convert_To_OAdate(86400, "s"));
            YAxis_Rule2 = Create_Axis_Rule(Chrt_channel2, Chrt_channel2.Plot.Axes.Left, Convert_To_OAdate(86400, "s"));
            YAxis_Rule3 = Create_Axis_Rule(Chrt_channel3, Chrt_channel3.Plot.Axes.Left, Convert_To_OAdate(86400, "s"));
            YAxis_Rule4 = Create_Axis_Rule(Chrt_channel4, Chrt_channel4.Plot.Axes.Left, Convert_To_OAdate(86400, "s"));
            YAxis_Rule5 = Create_Axis_Rule(Chrt_channel5, Chrt_channel5.Plot.Axes.Left, Convert_To_OAdate(86400, "s"));
            YAxis_Rule6 = Create_Axis_Rule(Chrt_channel6, Chrt_channel6.Plot.Axes.Left, Convert_To_OAdate(86400, "s"));
            YAxis_Rule7 = Create_Axis_Rule(Chrt_channel7, Chrt_channel7.Plot.Axes.Left, Convert_To_OAdate(86400, "s"));

            Chrt_channel1.Plot.Axes.Rules.Add(YAxis_Rule1);
            Chrt_channel2.Plot.Axes.Rules.Add(YAxis_Rule2);
            Chrt_channel3.Plot.Axes.Rules.Add(YAxis_Rule3);
            Chrt_channel4.Plot.Axes.Rules.Add(YAxis_Rule4);
            Chrt_channel5.Plot.Axes.Rules.Add(YAxis_Rule5);
            Chrt_channel6.Plot.Axes.Rules.Add(YAxis_Rule6);
            Chrt_channel7.Plot.Axes.Rules.Add(YAxis_Rule7);
            #endregion

            #region Object Instance
            Emulation = new() { Interval = 1000, Enabled = false };
            Chart_Refresher = new() { Interval = Config.Refresh_Rate, Enabled = false };
            Data_Dumper = new() { Interval = (int)Dump_Interval, Enabled = false };
            Buffer_Pool = new() { Interval = Config.Buffer_Rate, Enabled = false };
            #endregion

            #region Events
            Emulation.Tick += Emulation_Tick;
            Data_Logger.GetWaveDataEventHandler += Data_Logger_GetWaveDataEventHandler;
            Data_Logger.GetSbpDataEventHandler += Data_Logger_GetSbpDataEventHandler;
            Data_Logger.GetBatteryRemainEventHandler += Data_Logger_GetBatteryRemainEventHandler;
            Chart_Refresher.Tick += Chart_Refresher_Tick;
            Buffer_Pool.Tick += Buffer_Pool_Tick;
            Data_Dumper.Tick += Data_Dumper_Tick;

            ManagementEventWatcher usb_inserted_evt_mngr = new();
            WqlEventQuery wql_insert_evt_query = new("SELECT * FROM Win32_DeviceChangeEvent WHERE EventType = 2");
            usb_inserted_evt_mngr.EventArrived += new EventArrivedEventHandler(USB_Device_Inserted_Removed);
            usb_inserted_evt_mngr.Query = wql_insert_evt_query;
            usb_inserted_evt_mngr.Start();

            ManagementEventWatcher usb_removed_evt_mngr = new();
            WqlEventQuery wql_remove_query = new("SELECT * FROM Win32_DeviceChangeEvent WHERE EventType = 3");
            usb_removed_evt_mngr.EventArrived += new EventArrivedEventHandler(USB_Device_Inserted_Removed);
            usb_removed_evt_mngr.Query = wql_remove_query;
            usb_removed_evt_mngr.Start();

            Chrt_data_logger_combine.Plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.DateTimeAutomatic();

            Chrt_data_logger_combine.Plot.RenderManager.RenderStarting += (s, e) =>
            {
                Tick[] ticks = Chrt_data_logger_combine.Plot.Axes.Bottom.TickGenerator.Ticks;
                for (int i = 0; i < ticks.Length; i++)
                {
                    DateTime dt = DateTime.FromOADate(ticks[i].Position);
                    string label = $"{dt:HH:mm:ss.f}";
                    ticks[i] = new Tick(ticks[i].Position, label);
                }
            };

            Chrt_data_logger_combine.Plot.RenderManager.AxisLimitsChanged += (s, e) =>
            {
                Update_Scrollbar(Chrt_data_logger_combine, Scrollbar_combine);
            };

            List<FormsPlot> charts = new()
            {
                Chrt_channel1,
                Chrt_channel2,
                Chrt_channel3,
                Chrt_channel4,
                Chrt_channel5,
                Chrt_channel6
            };

            /*List<Crosshair> crosshairs = new()
            {
                Crosshair1,
                Crosshair2,
                Crosshair3,
                Crosshair4,
                Crosshair5,
                Crosshair6
            };*/

            List<Label> labels = new()
            {
                Lbl_value1_separate,
                Lbl_value2_separate,
                Lbl_value3_separate,
                Lbl_value4_separate,
                Lbl_value5_separate,
                Lbl_value6_separate
            };

            List<List<double>> channels = new()
            {
                Channel1,
                Channel2,
                Channel3,
                Channel4,
                Channel5,
                Channel6
            };

            foreach (FormsPlot chart in charts)
            {
                /*chart.MouseMove += (s, e) =>
                {
                    if (!StartRecordingToolStripMenuItem.Checked && !RunEmulationToolStripMenuItem.Checked)
                    {
                        Snap_To_Plot(e: e, source: chart, destinations: charts, crosshairs: crosshairs, labels: labels, timestamp: Lbl_time1, timeline: Logger.Timeline.ToArray(), channels: channels, samples: Config.API_Config.freq, unit: Config.Unit);
                    }
                };*/

                chart.Plot.RenderManager.AxisLimitsChanged += (s, e) =>
                {
                    foreach (FormsPlot subchart in charts)
                    {
                        Synch_Chart(chart, subchart);
                    }

                    Synch_Chart(chart, Chrt_channel7);
                    Update_Scrollbar(chart, Scrollbar_separate);
                };
            }

            Chrt_channel1.MouseLeave += (s, e) =>
            {
                /*MessageBox.Show("leave!");
                Crosshair1.Position = new DataPoint().Coordinates;
                Crosshair1.HorizontalLineIsVisible = false;
                Crosshair1.VerticalLineIsVisible = false;
                Crosshair1.IsVisible = false;
                Chrt_channel1.Refresh();
                Text = $"No point selected";*/
            };

            Chrt_channel7.MouseMove += (s, e) =>
            {
                FormsPlot chart = Chrt_channel7;
                Scatter scatter_plot = Scatter_Plot_Channel7_Separate;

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
                    Text = $"Advance Data Logger | Time : {DateTime.FromOADate(nearest.X):HH:mm:ss.fff}";
                    Lbl_value7_separate.Text = $"{nearest.Y:0.##}";
                }

                // hide the crosshair when no point is selected
                if (!nearest.IsReal && Crosshair7.IsVisible)
                {
                    Crosshair7.IsVisible = false;
                    chart.Refresh();
                    Text = $"Advance Data Logger";
                }
            };

            Chrt_channel7.MouseLeave += (s, e) =>
            {
                FormsPlot chart = Chrt_channel7;
                Scatter scatter_plot = Scatter_Plot_Channel7_Separate;

                Crosshair7.IsVisible = false;
                chart.Refresh();
                Text = $"Advance Data Logger";
                Lbl_value7_separate.Text = $"0.000";
            };

            Chrt_channel7.Plot.RenderManager.AxisLimitsChanged += (s, e) =>
            {
                Synch_Chart(Chrt_channel7, Chrt_channel1);
                Synch_Chart(Chrt_channel7, Chrt_channel2);
                Synch_Chart(Chrt_channel7, Chrt_channel3);
                Synch_Chart(Chrt_channel7, Chrt_channel4);
                Synch_Chart(Chrt_channel7, Chrt_channel5);
                Synch_Chart(Chrt_channel7, Chrt_channel6);
            };

            Set_Long_Press_Event(Btn_stretch_separate);
            Set_Long_Press_Event(Btn_compress_separate);

            Set_Long_Press_Event(Btn_move_up1);
            Set_Long_Press_Event(Btn_move_down1);
            Set_Long_Press_Event(Btn_zoom_in1);
            Set_Long_Press_Event(Btn_zoom_out1);

            Set_Long_Press_Event(Btn_move_up2);
            Set_Long_Press_Event(Btn_move_down2);
            Set_Long_Press_Event(Btn_zoom_in2);
            Set_Long_Press_Event(Btn_zoom_out2);

            Set_Long_Press_Event(Btn_move_up3);
            Set_Long_Press_Event(Btn_move_down3);
            Set_Long_Press_Event(Btn_zoom_in3);
            Set_Long_Press_Event(Btn_zoom_out3);

            Set_Long_Press_Event(Btn_move_up4);
            Set_Long_Press_Event(Btn_move_down4);
            Set_Long_Press_Event(Btn_zoom_in4);
            Set_Long_Press_Event(Btn_zoom_out4);

            Set_Long_Press_Event(Btn_move_up5);
            Set_Long_Press_Event(Btn_move_down5);
            Set_Long_Press_Event(Btn_zoom_in5);
            Set_Long_Press_Event(Btn_zoom_out5);

            Set_Long_Press_Event(Btn_move_up6);
            Set_Long_Press_Event(Btn_move_down6);
            Set_Long_Press_Event(Btn_zoom_in6);
            Set_Long_Press_Event(Btn_zoom_out6);

            Set_Long_Press_Event(Btn_move_up7);
            Set_Long_Press_Event(Btn_move_down7);
            Set_Long_Press_Event(Btn_zoom_in7);
            Set_Long_Press_Event(Btn_zoom_out7);

            Set_Long_Press_Event(Btn_stretch_combine);
            Set_Long_Press_Event(Btn_compress_combine);
            Set_Long_Press_Event(Btn_move_down_combine);
            Set_Long_Press_Event(Btn_move_up_combine);
            Set_Long_Press_Event(Btn_zoom_in_combine);
            Set_Long_Press_Event(Btn_zoom_out_combine);
            #endregion

            #region Show Configuration
            foreach (PropertyInfo property in typeof(Data_Logger_Config).GetProperties())
            {
                Write_Logs($"{property.Name}: {property.GetValue(Config)}", Log_Form);
            }
            #endregion

            #region Global Objects
            Global_Variables.LogToolStripMenuItem = LogToolStripMenuItem;
            Global_Variables.Log_Form = Log_Form;
            Global_Variables.Logger_Output = Logger;
            Global_Variables.Stream_Buffer_Timeline = Timeline;
            Global_Variables.Stream_Buffer_Channel1 = Channel1;
            #endregion

            #region Flags
            Data_Logger.DebugMode(true);
            Last_Selected_Channel = Rad_channel1_combine;
            Last_Selected_Axis = YAxis2;
            #endregion
        }

        private void Adv_Main_Load(object sender, EventArgs e)
        {
            SetThreadExecutionState(EXECUTION_STATE.ES_CONTINUOUS | EXECUTION_STATE.ES_SYSTEM_REQUIRED | EXECUTION_STATE.ES_DISPLAY_REQUIRED);

            if (Config.Default_Tab == "Separate")
            {
                Tab_container.SelectedTab = Tab_separate;
            }
            else
            {
                Tab_container.SelectedTab = Tab_combine;
            }

            Last_Data_Logger_Status = Data_Logger.GetDllStatus();
            Last_Battery_Power_Code = Data_Logger.GetBatteryRemain();

            bool usb_err = Data_Logger.GetDllStatus() != DllStatus.StatusNoInput && Data_Logger.GetDllStatus() != DllStatus.StatusDataInput && Data_Logger.GetDllStatus() != DllStatus.StatusDataStop;

            if (!usb_err)
            {
                StatusToolStripMenuItem.Text = "Status: Online";
                StatusToolStripMenuItem.BackColor = Color.LimeGreen;
            }
            else
            {
                StatusToolStripMenuItem.Text = "Status: Offline";
                StatusToolStripMenuItem.BackColor = Color.Red;

                PowerToolStripMenuItem.Text = $"Power: Offline";
                PowerToolStripMenuItem.BackColor = Color.Orange;
                Write_Logs($"Battery Info: Offline", Log_Form);
            }

            Log_Form.Show();
            Log_Form.Activate();
            Log_Form.Focus();
            if (!LogToolStripMenuItem.Checked)
            {
                Log_Form.Hide();
            }

            Clear_Data();
            Init_Chart(Chrt_data_logger_combine, Config.Sampling_Rate, 10);
            Update_UI();
            Chrt_data_logger_combine.Focus();

            #region Flags
            //Data_Logger.DebugMode(true);
            Last_Selected_Channel = Rad_channel1_combine;
            Last_Selected_Axis = Channel1_Plot.Axes.YAxis;
            #endregion

            WindowState = FormWindowState.Maximized;
        }

        #region API

        private void Data_Logger_GetWaveDataEventHandler(WaveDataEventArgs e)
        {
            WaveData wave_value = e.GetData;

            if (Last_Data_Logger_Status != Data_Logger.GetDllStatus())
            {
                Write_Logs($"{Data_Logger.GetDllStatus()}", Log_Form);
                Last_Data_Logger_Status = Data_Logger.GetDllStatus();
            }

            Logger.Timeline.Add(wave_value.time);

            if (Config.Channel1_Enable)
            {
                Logger.Channel1.Add(wave_value.wavData[0]);
            }

            if (Config.Channel2_Enable)
            {
                Logger.Channel2.Add(wave_value.wavData[1]);
            }

            if (Config.Channel3_Enable)
            {
                Logger.Channel3.Add(wave_value.wavData[2]);
            }

            if (Config.Channel4_Enable)
            {
                Logger.Channel4.Add(wave_value.wavData[3]);
            }

            if (Config.Channel5_Enable)
            {
                Logger.Channel5.Add(wave_value.wavData[4]);
            }

            if (Config.Channel6_Enable)
            {
                Logger.Channel6.Add(wave_value.wavData[5]);
            }
        }

        private void Data_Logger_GetSbpDataEventHandler(SBPDataEventArgs e)
        {
            SbpData data = e.GetData;
            //Write_Logs($"Time: {data.time}, SBP Index : {data.Sbp}", Log_Form);
            if (Config.Channel_SBP_Index_Enable)
            {
                if (Start_Sbp_Index_Calc)
                {
                    if (Sbp_Calc_Start_Index <= 0)
                    {
                        Sbp_Calc_Start_Index = Calc_Index;

                        BeginInvoke(() =>
                        {
                            Lbl_start_time.Text = $"Start Time : {TimeSpan.FromMilliseconds(data.time * 1000):hh\\:mm\\:ss\\.fff}";
                        });
                    }

                    double[] sbp_index_calc = Logger.Sbp_Index_Value.Skip(Sbp_Calc_Start_Index).ToArray();

                    if (sbp_index_calc.Length == Config.Sbp_Index_Init_Data_Count)
                    {
                        Sbp_Avg = sbp_index_calc.Average();

                        BeginInvoke(() =>
                        {
                            Lbl_end_time.Text = $"End Time : {TimeSpan.FromMilliseconds(data.time * 1000):hh\\:mm\\:ss\\.fff}";
                            Lbl_sample_count.Text = $"Sample Count : {sbp_index_calc.Length}";
                            Lbl_avg.Text = $"Avg : {Sbp_Avg}";

                            Btn_sbp_calc_start.BackColor = Color.Green;
                            Btn_sbp_calc_start.ForeColor = Color.White;
                        });
                    }
                    else
                    {
                        if (sbp_index_calc.Length <= Config.Sbp_Index_Init_Data_Count)
                        {
                            BeginInvoke(() =>
                            {
                                Lbl_sample_count.Text = $"Sample Count : {sbp_index_calc.Length}";
                            });
                        }
                    }
                }

                Logger.Sbp_Index_Timeline.Add(data.time);

                if (Start_Sbp_Index_Calc)
                {
                    if (Calc_Index > (Sbp_Calc_Start_Index + Config.Sbp_Index_Init_Data_Count - 1))
                    {
                        Logger.Sbp_Index_Value.Add(data.Sbp / Sbp_Avg);
                    }
                    else
                    {
                        Logger.Sbp_Index_Value.Add(data.Sbp);
                    }
                }
                else
                {
                    Logger.Sbp_Index_Value.Add(data.Sbp);
                }

                Calc_Index++;

                Logger.R_Prev_Time.Add(data.PrevRTime);
                Logger.Flow_Down_Time.Add(data.FlowBtmTime);
                Logger.Flow_Up_Time.Add(data.FLowTopTime);
                Logger.RR.Add(data.RR);
                Logger.C.Add(data.C);
                Logger.Tu.Add(data.Tu);
            }
        }

        private void Data_Logger_GetBatteryRemainEventHandler(BatteryRemainArgs e)
        {
            ushort battery_remain = e.GetData; //Battery Percentage.

            if (Last_Battery_Power_Code != battery_remain)
            {
                Last_Battery_Power_Code = battery_remain;
                PowerToolStripMenuItem.Text = $"Power: Code {battery_remain}";

                if (battery_remain == 12)
                {
                    PowerToolStripMenuItem.BackColor = Color.LimeGreen;
                }
                else if (battery_remain == 5)
                {
                    PowerToolStripMenuItem.BackColor = Color.Yellow;
                }
                else
                {
                    PowerToolStripMenuItem.BackColor = Color.Orange;
                }

                Write_Logs($"Battery Power: Code {battery_remain}", Log_Form);
            }
        }
        #endregion

        #region System
        public static ScottPlot.Color System_Color_To_Scottplot_Color(Color system_color)
        {
            return ScottPlot.Color.FromSKColor(new SkiaSharp.SKColor(system_color.R, system_color.G, system_color.B, system_color.A));
        }

        public static void Open_File_Location(string? location)
        {
            if (string.IsNullOrEmpty(location))
                return;

            if (Directory.Exists(location))
            {
                Process.Start("explorer.exe", location);
            }
        }

        public static void Create_Sys_Dir()
        {
            string root = Environment.CurrentDirectory;
            string data_dir = root + $@"\{Global_Variables.Data_Folder}\";
            string config_dir = root + $@"\{Global_Variables.Config_Folder}\";
            string log_dir = root + $@"\{Global_Variables.Log_Folder}\";
            string license_dir = root + $@"\{Global_Variables.License_Folder}\";

            List<string> locations = new()
            {
                data_dir,
                config_dir,
                log_dir,
                license_dir
            };

            foreach (string location in locations)
            {
                if (!Directory.Exists(location))
                {
                    Directory.CreateDirectory(location);
                }
            }
        }

        private Data_Logger_Config Init_Sys_Config()
        {
            Data_Logger_Config config = new();
            string profile_dir = $@"{Environment.CurrentDirectory}\{Global_Variables.Config_Folder}\";
            string mounted_profile_fullpath = $@"{profile_dir}{Global_Variables.Mounted_Profile}";
            bool profile_found = false;

            if (File.Exists(mounted_profile_fullpath))
            {
                DirectoryInfo directory_info = new(profile_dir);

                foreach (FileInfo file in directory_info.EnumerateFiles())
                {
                    if (File.ReadAllText(mounted_profile_fullpath).Trim() == file.Name)
                    {
                        profile_found = true;
                        break;
                    }
                }
            }

            if (profile_found)
            {
                string current_profile = File.ReadAllText(mounted_profile_fullpath).Trim();

                try
                {
                    using (Stream stream = File.Open(path: Path.Combine(profile_dir, current_profile), FileMode.Open))
                    {
                        using GZipStream zs = new(stream, CompressionMode.Decompress, true);
                        BinaryFormatter bf = new();
                        config = (Data_Logger_Config)bf.Deserialize(zs);
                    };

                    using (Stream stream = File.Open(path: Path.Combine(profile_dir, Global_Variables.Default_Profile), FileMode.Create, FileAccess.ReadWrite))
                    {
                        using GZipStream zs = new(stream, CompressionMode.Compress);
                        BinaryFormatter bf = new();
                        bf.Serialize(zs, config);
                    };

                    Write_Logs($"{current_profile} profile is mounted", Log_Form);
                }
                catch (Exception e)
                {
                    using (StreamWriter sw = new(path: mounted_profile_fullpath, append: false, encoding: Encoding.UTF8))
                    {
                        sw.WriteLine(Global_Variables.Default_Profile);
                    };

                    using (Stream stream = File.Open(path: Path.Combine(profile_dir, Global_Variables.Default_Profile), FileMode.Create, FileAccess.ReadWrite))
                    {
                        using GZipStream zs = new(stream, CompressionMode.Compress);
                        BinaryFormatter bf = new();
                        bf.Serialize(zs, config);
                    };

                    Write_Logs($"Failed to mount {current_profile}. File is either invalid or corrupted or tampered", Log_Form);
                    Write_Logs($"Exception: {e.Message}.", Log_Form);
                    Write_Logs("Default profile is mounted", Log_Form);
                }
            }
            else
            {
                using (StreamWriter sw = new(path: mounted_profile_fullpath, append: false, encoding: Encoding.UTF8))
                {
                    sw.WriteLine(Global_Variables.Default_Profile);
                };

                using (Stream stream = File.Open(path: Path.Combine(profile_dir, Global_Variables.Default_Profile), FileMode.Create, FileAccess.ReadWrite))
                {
                    using GZipStream zs = new(stream, CompressionMode.Compress);
                    BinaryFormatter bf = new();
                    bf.Serialize(zs, config);
                };

                Write_Logs("Default profile is mounted", Log_Form);
            }

            return config;
        }

        private static bool Update_Config(Data_Logger_Config config)
        {
            bool result = false;
            string profile_dir = $@"{Environment.CurrentDirectory}\{Global_Variables.Config_Folder}\";
            string mounted_profile_fullpath = $@"{profile_dir}{Global_Variables.Mounted_Profile}";

            //update UI changes && profile bin
            try
            {
                using (StreamWriter sw = new(path: mounted_profile_fullpath, append: false, encoding: Encoding.UTF8))
                {
                    sw.WriteLine(Global_Variables.Default_Profile);
                };

                using (Stream stream = File.Open(path: Path.Combine(profile_dir, Global_Variables.Default_Profile), FileMode.Create, FileAccess.ReadWrite))
                {
                    using GZipStream zs = new(stream, CompressionMode.Compress);
                    BinaryFormatter bf = new();
                    bf.Serialize(zs, config);
                };

                result = true;
            }
            catch (Exception e)
            {
                Write_Logs($"Exception: {e.Message}", Global_Variables.Log_Form);
            }

            return result;
        }

        public static List<double> Get_Logger_Data(Data_Logger_Output? output_data, int index)
        {
            List<double> data = new();

            if (output_data is not null)
            {
                while (Chart_Is_Busy)
                {
                    Thread.Sleep(1);
                }

                List<List<double>> data_list = new()
                {
                    output_data.Timeline,
                    output_data.Channel1,
                    output_data.Channel2,
                    output_data.Channel3,
                    output_data.Channel4,
                    output_data.Channel5,
                    output_data.Channel6,
                    output_data.Sbp_Index_Timeline,
                    output_data.Sbp_Index_Value
                };

                data = data_list[index];
            }

            return data;
        }

        private static bool Find_Data_Logger_Hardware()
        {
            bool result = false;

            using ManagementObjectSearcher searcher = new(@"SELECT * FROM Win32_PnPEntity WHERE DeviceID LIKE 'USB%'");
            ManagementObjectCollection collection = searcher.Get();

            foreach (ManagementBaseObject device in collection)
            {
                string hardware_guid = "{88bae032-5a81-49f0-bc3d-a4ff138216d6}";
                string guid = (string)device.GetPropertyValue("ClassGuid");

                if (guid == hardware_guid)
                {
                    result = true;
                    break;
                }
            }

            return result;
        }

        private void USB_Device_Inserted_Removed(object sender, EventArrivedEventArgs e)
        {
            Thread.Sleep(1000);

            bool usb_found = Find_Data_Logger_Hardware();
            bool usb_err = Data_Logger.GetDllStatus() != DllStatus.StatusNoInput && Data_Logger.GetDllStatus() != DllStatus.StatusDataInput && Data_Logger.GetDllStatus() != DllStatus.StatusDataStop;

            if (usb_found)
            {
                if (!usb_err)
                {
                    StatusToolStripMenuItem.Text = "Status: Online";
                    StatusToolStripMenuItem.BackColor = Color.LimeGreen;

                    if (Data_Logger.GetDllStatus() == DllStatus.StatusNoInput || Data_Logger.GetDllStatus() == DllStatus.StatusDataStop)
                    {
                        Data_Logger_Config load_api_config = Init_Sys_Config();
                        Config.API_Config = load_api_config.API_Config;
                        Data_Logger.SetConfiguration(Config.API_Config);
                    }
                }
                else
                {
                    StatusToolStripMenuItem.Text = "Status: Offline";
                    StatusToolStripMenuItem.BackColor = Color.Red;
                    StartRecordingToolStripMenuItem.Checked = false;
                    BeginInvoke(() =>
                    {
                        StartRecordingToolStripMenuItem.Checked = false;
                    });
                    Chart_Refresher.Enabled = false;
                }
            }
            else
            {
                StatusToolStripMenuItem.Text = "Status: Offline";
                StatusToolStripMenuItem.BackColor = Color.Red;

                PowerToolStripMenuItem.Text = $"Power: Offline";
                PowerToolStripMenuItem.BackColor = Color.Orange;
                BeginInvoke(() =>
                {
                    StartRecordingToolStripMenuItem.Checked = false;
                });
                Chart_Refresher.Enabled = false;
            }

            Write_Logs($"USB Device Found: {usb_found}", Log_Form);
            Write_Logs($"USB Error Status: {usb_err}", Log_Form);
            Write_Logs($"Device Status: {Data_Logger.GetDllStatus()}", Log_Form);
            Write_Logs($"Battery Power: Code {Data_Logger.GetBatteryRemain()}", Log_Form);
        }

        public static void Write_Logs(string? message, Adv_Log log_form)
        {
            DateTime today = DateTime.Now;
            string log_date = today.ToString("MM-dd-yyyy");
            string log_date_stamp = string.Format("****{0}****\n", today.ToString("MM-dd-yyyy"));
            string log = $"[ {today:hh:mm:ss tt} ] : {message}.\n";
            log_form.Log += log;
            log_form.NotifyPropertyChanged();

            Task.Run(() =>
            {
                string log_fullpath = $@"{Environment.CurrentDirectory}\{Global_Variables.Log_Folder}\{log_date}.log";

                if (File.Exists(log_fullpath))
                {
                    if (File_Is_Empty(log_fullpath))
                    {
                        using StreamWriter sw = new(path: log_fullpath, append: true, encoding: Encoding.UTF8);
                        sw.WriteLine(log_date_stamp);
                        sw.WriteLine(log);
                    }
                    else
                    {
                        using StreamWriter sw = new(path: log_fullpath, append: true, encoding: Encoding.UTF8);
                        sw.WriteLine(log);
                    }
                }
                else
                {
                    using StreamWriter sw = new(path: log_fullpath, append: false, encoding: Encoding.UTF8);
                    sw.WriteLine(log_date_stamp);
                    sw.WriteLine(log);
                }
            });
        }

        public static bool File_Is_Empty(string file_fullpath)
        {
            var info = new FileInfo(file_fullpath);
            if (info.Length == 0)
                return true;

            // only if your use case can involve files with 1 or config_data few bytes of content.
            if (info.Length < 6)
            {
                var content = File.ReadAllText(file_fullpath);
                return content.Length == 0;
            }

            return false;
        }

        private void Buffer_Pool_Tick(object? sender, EventArgs e)
        {
            if (Chart_Is_Busy)
                return;

            while (Logger.Timeline.Count - 1 > Buffer_Index)
            {
                double timeline_value = Logger.Timeline[Buffer_Index];
                Timeline.Add(Convert_To_OAdate(timeline_value, "s"));

                if (Config.Channel1_Enable)
                {
                    double channel1_value = Logger.Channel1[Buffer_Index];
                    Channel1.Add(channel1_value);
                }

                if (Config.Channel2_Enable)
                {
                    double channel2_value = Logger.Channel2[Buffer_Index];
                    Channel2.Add(channel2_value);
                }

                if (Config.Channel3_Enable)
                {
                    double channel3_value = Logger.Channel3[Buffer_Index];
                    Channel3.Add(channel3_value);
                }

                if (Config.Channel4_Enable)
                {
                    double channel4_value = Logger.Channel4[Buffer_Index];
                    Channel4.Add(channel4_value);

                }

                if (Config.Channel5_Enable)
                {
                    double channel5_value = Logger.Channel5[Buffer_Index];
                    Channel5.Add(channel5_value);
                }

                if (Config.Channel6_Enable)
                {
                    double channel6_value = Logger.Channel6[Buffer_Index];
                    Channel6.Add(channel6_value);
                }

                if (Config.Channel_SBP_Index_Enable && Logger.Sbp_Index_Timeline.Count - 1 > Sbpi_Buffer_Index)
                {
                    double sbpi_index_time = Logger.Sbp_Index_Timeline[Sbpi_Buffer_Index];
                    double sbpi_index_value = Logger.Sbp_Index_Value[Sbpi_Buffer_Index];
                    double sbpi_rounded_time = Convert_To_OAdate(Math.Floor(sbpi_index_time * Math.Pow(10, 1)) / Math.Pow(10, 1), "s");

                    List<IPlottable> plots = Chrt_channel1.Plot.PlottableList;
                    foreach (var plot in plots)
                    {
                        Type type = plot.GetType();

                        if (type == typeof(Signal))
                        {
                            Signal signal = (Signal)plot;

                            sbpi_rounded_time = signal.Data.GetX(Convert.ToInt32(sbpi_index_time * Config.Sampling_Rate));
                            break;
                        }
                    }

                    Sbp_Index_Timeline.Add(sbpi_rounded_time);
                    Sbp_Index_Value.Add(sbpi_index_value);

                    Text? txt = Chrt_channel7.Plot.Add.Text($"{Math.Round(sbpi_index_value, 3)}\n{DateTime.FromOADate(Convert_To_OAdate(sbpi_index_time, "s")):HH:mm:ss.fff}", sbpi_rounded_time, sbpi_index_value);
                    txt.Label.Alignment = Alignment.MiddleCenter;
                    txt.Label.SetBestFont();
                    txt.IsVisible = LabelPoint7ToolStripMenuItem.Checked;
                    Channel7_Text.Add(txt);

                    int channel1_peak_index = Logger.Timeline.BinarySearch(sbpi_index_time);

                    if (channel1_peak_index != -1)
                    {
                        Channel1_Peak.Add(Logger.Channel1[channel1_peak_index]);
                        txt = Chrt_channel1.Plot.Add.Text($"{Math.Round(Logger.Channel1[channel1_peak_index], 3)}\n{DateTime.FromOADate(Convert_To_OAdate(sbpi_index_time, "s")):HH:mm:ss.fff}\n最上点", sbpi_rounded_time, Logger.Channel1[channel1_peak_index]);
                        txt.Label.Alignment = Alignment.MiddleCenter;
                        txt.Label.SetBestFont();
                        txt.IsVisible = LabelPeak1ToolStripMenuItem.Checked;
                        Channel1_Peak_Text.Add(txt);
                    }
                }

                if (Logger.R_Prev_Time.Count - 1 > Sbpi_Buffer_Index)
                {
                    if (Logger.R_Prev_Time[Sbpi_Buffer_Index].HasValue)
                    {
                        double r_prev_time = Logger.R_Prev_Time[Sbpi_Buffer_Index]!.Value;
                        int channel2_prev_index = Logger.Timeline.BinarySearch(r_prev_time);

                        Flow_Prev_Time.Add(Convert_To_OAdate(r_prev_time, "s"));

                        if (channel2_prev_index != -1)
                        {
                            double prev_time = Convert_To_OAdate(r_prev_time, "s");
                            double prev_value = Logger.Channel2[channel2_prev_index];
                            Flow_Prev_Location.Add(prev_value);

                            Text? txt = Chrt_channel2.Plot.Add.Text($"{Math.Round(prev_value, 3)}\n{DateTime.FromOADate(prev_time):HH:mm:ss.fff}\nR前点", prev_time, prev_value);
                            txt.Label.Alignment = Alignment.MiddleCenter;
                            txt.Label.SetBestFont();
                            txt.IsVisible = LabelPrev2ToolStripMenuItem.Checked;
                            Channel2_Prev_Text.Add(txt);
                        }
                    }
                }

                if (Logger.Flow_Down_Time.Count - 1 > Sbpi_Buffer_Index)
                {
                    if (Logger.Flow_Down_Time[Sbpi_Buffer_Index].HasValue)
                    {
                        double low_time = Logger.Flow_Down_Time[Sbpi_Buffer_Index]!.Value;
                        int channel2_low_index = Logger.Timeline.BinarySearch(low_time);

                        Flow_Low_Time.Add(Convert_To_OAdate(low_time, "s"));

                        if (channel2_low_index != -1)
                        {
                            double low_time_oa = Convert_To_OAdate(low_time, "s");
                            double low_value = Logger.Channel2[channel2_low_index];
                            Flow_Low_Location.Add(low_value);

                            Text? txt = Chrt_channel2.Plot.Add.Text($"{Math.Round(low_value, 3)}\n{DateTime.FromOADate(low_time_oa):HH:mm:ss.fff}\n最下点", low_time_oa, low_value);
                            txt.Label.Alignment = Alignment.MiddleCenter;
                            txt.Label.SetBestFont();
                            txt.IsVisible = LabelLow2ToolStripMenuItem.Checked;
                            Channel2_Low_Text.Add(txt);
                        }
                    }
                }

                if (Logger.Flow_Up_Time.Count - 1 > Sbpi_Buffer_Index)
                {
                    if (Logger.Flow_Up_Time[Sbpi_Buffer_Index].HasValue)
                    {
                        double up_time = Logger.Flow_Up_Time[Sbpi_Buffer_Index]!.Value;
                        int channel2_up_index = Logger.Timeline.BinarySearch(up_time);

                        Flow_Peak_Time.Add(Convert_To_OAdate(up_time, "s"));

                        if (channel2_up_index != -1)
                        {
                            double up_time_oa = Convert_To_OAdate(up_time, "s");
                            double up_value = Logger.Channel2[channel2_up_index];
                            Flow_Peak_Location.Add(up_value);

                            Text? txt = Chrt_channel2.Plot.Add.Text($"{Math.Round(up_value, 3)}\n{DateTime.FromOADate(up_time_oa):HH:mm:ss.fff}\n最上点", up_time_oa, up_value);
                            txt.Label.Alignment = Alignment.MiddleCenter;
                            txt.Label.SetBestFont();
                            txt.IsVisible = LabelPeak2ToolStripMenuItem.Checked;
                            Channel2_Peak_Text.Add(txt);
                        }
                    }
                }

                if (Config.Channel_SBP_Index_Enable && Logger.Sbp_Index_Timeline.Count - 1 > Sbpi_Buffer_Index)
                {
                    Sbpi_Buffer_Index++;
                }

                Buffer_Index++;
            }
        }

        private void Chart_Refresher_Tick(object? sender, EventArgs e)
        {
            try
            {
                if (Tab_container.SelectedTab == Tab_combine)
                {
                    Set_Scrollbar(Logger.Timeline.Count, Scrollbar_combine);
                    //This logic will always move the viewport to the right edge of the chart when running.
                    var xy_axis_limits = Chrt_data_logger_combine.Plot.Axes.GetLimits();
                    var x_edge = Convert_To_OAdate(Buffer_Index);

                    if (x_edge > xy_axis_limits.XRange.Max)
                    {
                        Chrt_data_logger_combine.Plot.Axes.SetLimitsX(left: x_edge - xy_axis_limits.XRange.Span, right: x_edge);
                    }

                    Chart_Is_Busy = true;

                    Chrt_data_logger_combine.Invoke(() =>
                    {
                        Chrt_data_logger_combine.Refresh();
                    });

                    Chart_Is_Busy = false;

                    return;
                }
                else
                {
                    Set_Scrollbar(Logger.Timeline.Count, Scrollbar_separate);
                    //This logic will always move the viewport to the right edge of the chart when running.
                    if (Config is not null)
                    {
                        Chart_Is_Busy = true;
                        double x_edge = Convert_To_OAdate(Buffer_Index);

                        if (Config.Channel1_Enable)
                        {
                            if (Config.Channel1_Visible)
                            {
                                var chart = Chrt_channel1;
                                var xy_axis_limits = chart.Plot.Axes.GetLimits();

                                if (x_edge > xy_axis_limits.XRange.Max)
                                {
                                    chart.Plot.Axes.SetLimitsX(left: x_edge - xy_axis_limits.XRange.Span, right: x_edge);
                                    chart.Invoke(() => chart.Refresh());
                                    Chart_Is_Busy = false;
                                    return;
                                }
                                else
                                {
                                    chart.Invoke(() => chart.Refresh());
                                }
                            }
                        }

                        if (Config.Channel2_Enable)
                        {
                            if (Config.Channel2_Visible)
                            {
                                var chart = Chrt_channel2;
                                var xy_axis_limits = chart.Plot.Axes.GetLimits();

                                if (x_edge > xy_axis_limits.XRange.Max)
                                {
                                    chart.Plot.Axes.SetLimitsX(left: x_edge - xy_axis_limits.XRange.Span, right: x_edge);
                                    chart.Invoke(() => chart.Refresh());
                                    Chart_Is_Busy = false;
                                    return;
                                }
                                else
                                {
                                    chart.Invoke(() => chart.Refresh());
                                }
                            }
                        }

                        if (Config.Channel3_Enable)
                        {
                            if (Config.Channel3_Visible)
                            {
                                var chart = Chrt_channel3;
                                var xy_axis_limits = chart.Plot.Axes.GetLimits();

                                if (x_edge > xy_axis_limits.XRange.Max)
                                {
                                    chart.Plot.Axes.SetLimitsX(left: x_edge - xy_axis_limits.XRange.Span, right: x_edge);
                                    chart.Invoke(() => chart.Refresh());
                                    Chart_Is_Busy = false;
                                    return;
                                }
                                else
                                {
                                    chart.Invoke(() => chart.Refresh());
                                }
                            }
                        }

                        if (Config.Channel4_Enable)
                        {
                            if (Config.Channel4_Visible)
                            {
                                var chart = Chrt_channel4;
                                var xy_axis_limits = chart.Plot.Axes.GetLimits();

                                if (x_edge > xy_axis_limits.XRange.Max)
                                {
                                    chart.Plot.Axes.SetLimitsX(left: x_edge - xy_axis_limits.XRange.Span, right: x_edge);
                                    chart.Invoke(() => chart.Refresh());
                                    Chart_Is_Busy = false;
                                    return;
                                }
                                else
                                {
                                    chart.Invoke(() => chart.Refresh());
                                }
                            }
                        }

                        if (Config.Channel5_Enable)
                        {
                            if (Config.Channel5_Visible)
                            {
                                var chart = Chrt_channel5;
                                var xy_axis_limits = chart.Plot.Axes.GetLimits();

                                if (x_edge > xy_axis_limits.XRange.Max)
                                {
                                    chart.Plot.Axes.SetLimitsX(left: x_edge - xy_axis_limits.XRange.Span, right: x_edge);
                                    chart.Invoke(() => chart.Refresh());
                                    Chart_Is_Busy = false;
                                    return;
                                }
                                else
                                {
                                    chart.Invoke(() => chart.Refresh());
                                }
                            }
                        }

                        if (Config.Channel6_Enable)
                        {
                            if (Config.Channel6_Visible)
                            {
                                var chart = Chrt_channel6;
                                var xy_axis_limits = chart.Plot.Axes.GetLimits();

                                if (x_edge > xy_axis_limits.XRange.Max)
                                {
                                    chart.Plot.Axes.SetLimitsX(left: x_edge - xy_axis_limits.XRange.Span, right: x_edge);
                                    chart.Invoke(() => chart.Refresh());
                                    Chart_Is_Busy = false;
                                    return;
                                }
                                else
                                {
                                    chart.Invoke(() => chart.Refresh());
                                }
                            }
                        }

                        if (Config.Channel_SBP_Index_Enable)
                        {
                            if (Config.Channel_SBP_Index_Visible)
                            {
                                var chart = Chrt_channel7;
                                var xy_axis_limits = chart.Plot.Axes.GetLimits();

                                if (x_edge > xy_axis_limits.XRange.Max)
                                {
                                    chart.Plot.Axes.SetLimitsX(left: x_edge - xy_axis_limits.XRange.Span, right: x_edge);
                                    chart.Invoke(() => chart.Refresh());
                                    Chart_Is_Busy = false;
                                    return;
                                }
                                else
                                {
                                    chart.Invoke(() => chart.Refresh());
                                }
                            }
                        }

                        Chart_Is_Busy = false;
                    }

                }
            }
            catch (Exception ex)
            {
                Data_Error_Detected = true;
                MessageBox.Show("Data error found.");
                Write_Logs($"Exception: {ex.Message}", Log_Form);
                Chart_Is_Busy = false;
                return;
            }

            Chart_Is_Busy = false;
        }

        private void Emulation_Tick(object? sender, EventArgs e)
        {
            if (Chart_Is_Busy)
                return;

            for (int i = 0; i < 1000; i++)
            {
                // Simulate ECG signal using a combination of sine and square waves
                double pWave = Math.Sin(2 * Math.PI * 1 * Buffer_Index * 0.01); // P-wave
                double qrsComplex = Math.Sin(2 * Math.PI * 5 * Buffer_Index * 0.01) + 0.5 * Math.Sign(Math.Sin(2 * Math.PI * 1 * Buffer_Index * 0.01)); // QRS complex
                double tWave = Math.Sin(2 * Math.PI * 0.5 * Buffer_Index * 0.01); // T-wave

                // Combine the waves to form the ECG signal
                double fake_ecg_data_sample = pWave + qrsComplex + tWave;

                //Data Logger
                Timeline.Add(Buffer_Index);
                Channel1.Add(fake_ecg_data_sample);
                Channel2.Add(fake_ecg_data_sample + 2);
                Channel3.Add(fake_ecg_data_sample + 4);
                Channel4.Add(fake_ecg_data_sample + 6);
                Channel5.Add(fake_ecg_data_sample + 8);
                Channel6.Add(fake_ecg_data_sample + 10);

                //Emulated Timeline
                Buffer_Index += 1;
            }
        }

        private async void Data_Dumper_Tick(object? sender, EventArgs e)
        {
            await Task.Run(() =>
            {
                using Stream stream = File.Open($"{Global_Variables.Data_Folder}/tmp.bin", FileMode.Create, FileAccess.ReadWrite, FileShare.None);
                using GZipStream zs = new(stream, CompressionMode.Compress);
                BinaryFormatter bf = new();
                bf.Serialize(zs, Logger);
            });
        }
        #endregion

        #region Application6
        //Callback
        public static (Data_Logger_Config, bool) Show_Configuration(Class1 data_logger, Data_Logger_Config current_config, int tab = 0)
        {
            //MessageBox.Show($"{current_config.API_Config.settingData[5].wavForm}");
            using Adv_Settings config = new(data_logger, current_config, tab);
            var config_result = config.ShowDialog();
            bool updated = false;

            if (config_result == DialogResult.OK)
            {
                if (config.New_Config is not null)
                {
                    if (updated = Update_Config(config.New_Config))
                    {
                        current_config = config.New_Config;
                        Write_Logs($"Profile has been updated", Global_Variables.Log_Form);
                    }
                    else
                    {
                        Write_Logs($"Failed to apply new profile setting", Global_Variables.Log_Form);
                    }
                }
                else
                {
                    Write_Logs($"Failed to save new settings. New configuration profile is null", Global_Variables.Log_Form);
                }
            }
            else
            {
                if (config.New_Config is not null)
                {
                    current_config.API_Config = config.New_Config.API_Config;
                    current_config.API_Vendor_Config = config.New_Config.API_Vendor_Config;
                    updated = Update_Config(current_config);
                }

                Write_Logs($"No changes were made", Global_Variables.Log_Form);
            }

            return (current_config, updated);
        }

        public static double Convert_To_OAdate(double value = 0, string unit = "ms", double trim = 0)
        {
            DateTime datetime = new(1899, 12, 30, 0, 0, 0, 0);

            return Math.Abs(unit switch
            {
                "ms" => datetime.AddMilliseconds(value).ToOADate(),
                "s" => datetime.AddSeconds(value).ToOADate(),
                "m" => datetime.AddMinutes(value).ToOADate(),
                "h" => datetime.AddHours(value).ToOADate(),
                "d" => datetime.AddDays(value).ToOADate(),
                "mm" => datetime.AddMonths(Convert.ToInt32(value)).ToOADate(),
                "y" => datetime.AddYears(Convert.ToInt32(value)).ToOADate(),
                "t" => datetime.AddTicks(Convert.ToInt32(value)).ToOADate(),
                _ => datetime.AddMilliseconds(value).ToOADate(),
            } - trim);
        }

        public static Color Show_Color_Dialog(Label color_box_label)
        {
            using ColorDialog color_dialog = new();
            DialogResult result = color_dialog.ShowDialog();
            return result == DialogResult.OK ? color_dialog.Color : color_box_label.BackColor;
        }

        public static IYAxis Create_Axis(FormsPlotGL chart, string axis_name, ScottPlot.Color axis_color, bool bold, int axis_font_size, string position = "left", double axis_min = double.NegativeInfinity, double axis_max = double.PositiveInfinity)
        {
            IYAxis y_axis;

            if (position == "right")
            {
                y_axis = chart.Plot.Axes.AddRightAxis();
            }
            else
            {
                y_axis = chart.Plot.Axes.AddLeftAxis();
            }

            y_axis.TickLabelStyle.ForeColor = axis_color;
            y_axis.Label.ForeColor = axis_color;
            y_axis.Label.Text = axis_name;
            y_axis.Label.Bold = bold;
            y_axis.FrameLineStyle.Color = axis_color;
            y_axis.FrameLineStyle.Width = y_axis.Label.Bold ? 3 : 1;
            y_axis.Label.FontSize = axis_font_size;
            y_axis.Label.SetBestFont();
            y_axis.Min = axis_min;
            y_axis.Max = axis_max;

            return y_axis;
        }

        public static Data_Logger_Output Get_Bin(FileInfo file)
        {
            using FileStream stream = new(file.FullName, FileMode.Open);
            using GZipStream zs = new(stream, CompressionMode.Decompress, true);
            BinaryFormatter bf = new();
            Data_Logger_Output output_data = (Data_Logger_Output)bf.Deserialize(zs);
            Data_Logger_Output tmp = new();
            output_data.Timestamp = tmp.Timestamp;
            output_data.Sampling = tmp.Sampling;
            output_data.Channel_Names ??= tmp.Channel_Names;
            output_data.Channel_Colors ??= tmp.Channel_Colors;
            output_data.Sbp_Index_Masking_Property ??= tmp.Sbp_Index_Masking_Property;
            return output_data;
        }

        public static bool File_Is_Busy(string filename)
        {
            try
            {
                Stream stream = File.Open(filename, FileMode.Open, FileAccess.Read, FileShare.None);
            }
            catch (IOException)
            {
                //the file is unavailable because it is:
                //still being written to
                //or being processed by another thread
                //or does not exist (has already been processed)
                return true;
            }

            //File is not locked.
            return false;
        }

        //Scottplot 5
        private static void Synch_Chart(IPlotControl source, FormsPlot dest)
        {
            AxisLimits axesBefore = dest.Plot.Axes.GetLimits();
            dest.Plot.Axes.SetLimitsX(source.Plot.Axes.GetLimits());
            AxisLimits axesAfter = dest.Plot.Axes.GetLimits();
            if (axesBefore != axesAfter)
            {
                dest.Refresh();
            }
        }

        private static ScottPlot.AxisRules.MaximumBoundary Create_Axis_Rule(FormsPlot chart, IYAxis y_axis, double edge, double y_min = double.NegativeInfinity, double y_max = double.PositiveInfinity)
        {
            ScottPlot.AxisRules.MaximumBoundary set_boundary = new(xAxis: chart.Plot.Axes.Bottom, yAxis: y_axis, limits: new AxisLimits(left: Convert_To_OAdate(0), right: edge, bottom: y_min, top: y_max));
            return set_boundary;
        }

        private static ScottPlot.AxisRules.MaximumBoundary Create_Axis_Rule(FormsPlotGL chart, IYAxis y_axis, double edge, double y_min = double.NegativeInfinity, double y_max = double.PositiveInfinity)
        {
            ScottPlot.AxisRules.MaximumBoundary set_boundary = new(xAxis: chart.Plot.Axes.Bottom, yAxis: y_axis, limits: new AxisLimits(left: Convert_To_OAdate(0), right: edge, bottom: y_min, top: y_max));
            return set_boundary;
        }

        private static void Snap_To_Plot(MouseEventArgs e, FormsPlot source, List<FormsPlot> destinations, List<Crosshair> crosshairs, List<Label> labels, Label timestamp, double[] timeline, List<List<double>> channels, double samples, string unit)
        {

            // determine where the mouse is and get the nearest point
            Pixel mousePixel = new(e.Location.X, e.Location.Y);
            Coordinates mouseLocation = source.Plot.GetCoordinates(mousePixel, source.Plot.Axes.Bottom);
            int x_filter = (int)(DateTime.FromOADate(mouseLocation.X).TimeOfDay.TotalMilliseconds / samples);

            if (timeline.Length > x_filter)
            {
                double x_coordinate = Convert_To_OAdate(timeline[x_filter], "ms");
                timestamp.Text = $"{DateTime.FromOADate(mouseLocation.X):HH:mm:ss.f}";

                for (int i = 0; i < destinations.Count; i++)
                {
                    FormsPlot destination = destinations[i];
                    Crosshair crosshair = crosshairs[i];
                    Label label = labels[i];
                    double[] channel = channels[i].ToArray();

                    if (channel.Length > x_filter)
                    {
                        Coordinates coordinates = new()
                        {
                            X = x_coordinate,
                            Y = channel[x_filter]
                        };

                        DataPoint nearest = new(coordinates, x_filter);

                        // place the crosshair over the highlighted point
                        if (nearest.IsReal)
                        {
                            crosshair.HorizontalLineIsVisible = false;
                            crosshair.VerticalLineIsVisible = true;
                            crosshair.Position = nearest.Coordinates;
                            crosshair.IsVisible = true;
                            destination.Refresh();
                            label.Text = $"{Math.Round(nearest.Y, 3)} ({unit})";
                        }

                        // hide the crosshair when no point is selected
                        if (!nearest.IsReal && crosshair.IsVisible)
                        {
                            crosshair.IsVisible = false;
                            destination.Refresh();
                            label.Text = $"0.000 ({unit})";
                        }
                    }
                    else
                    {
                        crosshair.IsVisible = false;
                        destination.Refresh();
                        label.Text = $"0.000 ({unit})";
                    }
                }
            }
            else
            {
                timestamp.Text = "00:00:00.0";
                for (int i = 0; i < destinations.Count; i++)
                {
                    FormsPlot destination = destinations[i];
                    Crosshair crosshair = crosshairs[i];
                    Label label = labels[i];

                    crosshair.IsVisible = false;
                    destination.Refresh();
                    label.Text = $"0.000 ({unit})";
                }
            }
        }

        //Function
        private void Adv_Main_KeyDown(object sender, KeyEventArgs e)
        {
            if (Tab_container.SelectedTab == Tab_combine)
            {
                if (e.KeyCode == Keys.Add)
                {
                    Btn_zoom_in_combine.PerformClick();
                    return;
                }

                if (e.KeyCode == Keys.Subtract)
                {
                    Btn_zoom_out_combine.PerformClick();
                    return;
                }

                if (e.KeyCode == Keys.Up)
                {
                    Btn_move_up_combine.PerformClick();
                    return;
                }

                if (e.KeyCode == Keys.Down)
                {
                    Btn_move_down_combine.PerformClick();
                    return;
                }

                if (e.KeyCode == Keys.NumPad1 || e.KeyCode == Keys.D1)
                {
                    Rad_channel1_combine.PerformClick();
                    return;
                }

                if (e.KeyCode == Keys.NumPad2 || e.KeyCode == Keys.D2)
                {
                    Rad_channel2_combine.PerformClick();
                    return;
                }

                if (e.KeyCode == Keys.NumPad3 || e.KeyCode == Keys.D3)
                {
                    Rad_channel3_combine.PerformClick();
                    return;
                }

                if (e.KeyCode == Keys.NumPad4 || e.KeyCode == Keys.D4)
                {
                    Rad_channel4_combine.PerformClick();
                    return;
                }

                if (e.KeyCode == Keys.NumPad5 || e.KeyCode == Keys.D5)
                {
                    Rad_channel5_combine.PerformClick();
                    return;
                }

                if (e.KeyCode == Keys.NumPad6 || e.KeyCode == Keys.D6)
                {
                    Rad_channel6_combine.PerformClick();
                    return;
                }

                if (e.KeyCode == Keys.NumPad7 || e.KeyCode == Keys.D7)
                {
                    Rad_SBP_Index_combine.PerformClick();
                    return;
                }

                if (e.Control && e.Shift && e.KeyCode == Keys.Left)
                {
                    Btn_compress_combine.PerformClick();
                    return;
                }

                if (e.Control && e.Shift && e.KeyCode == Keys.Right)
                {
                    Btn_stretch_combine.PerformClick();
                    return;
                }

                if (e.KeyCode == Keys.Left)
                {
                    AxisLimits axis_limit = Chrt_data_logger_combine.Plot.Axes.GetLimits();
                    double ticks = axis_limit.XRange.Span / Chrt_data_logger_combine.Plot.Axes.Bottom.TickGenerator.Ticks.Length;
                    Chrt_data_logger_combine.Plot.Axes.SetLimitsX(left: axis_limit.XRange.Min - ticks, right: axis_limit.XRange.Max - ticks);
                    Chrt_data_logger_combine.Refresh();
                    return;
                }

                if (e.KeyCode == Keys.Right)
                {
                    AxisLimits axis_limit = Chrt_data_logger_combine.Plot.Axes.GetLimits();
                    double ticks = axis_limit.XRange.Span / Chrt_data_logger_combine.Plot.Axes.Bottom.TickGenerator.Ticks.Length;
                    Chrt_data_logger_combine.Plot.Axes.SetLimitsX(left: axis_limit.XRange.Min + ticks, right: axis_limit.XRange.Max + ticks);
                    Chrt_data_logger_combine.Refresh();
                    return;
                }
            }
            else
            {
                if (e.KeyCode == Keys.Left)
                {
                    AxisLimits axis_limit = Chrt_data_logger_combine.Plot.Axes.GetLimits();
                    double ticks = axis_limit.XRange.Span / Chrt_data_logger_combine.Plot.Axes.Bottom.TickGenerator.Ticks.Length;
                    Chrt_data_logger_combine.Plot.Axes.SetLimitsX(left: axis_limit.XRange.Min - ticks, right: axis_limit.XRange.Max - ticks);
                    Chrt_data_logger_combine.Refresh();
                    return;
                }

                if (e.KeyCode == Keys.Right)
                {
                    AxisLimits axis_limit = Chrt_data_logger_combine.Plot.Axes.GetLimits();
                    double ticks = axis_limit.XRange.Span / Chrt_data_logger_combine.Plot.Axes.Bottom.TickGenerator.Ticks.Length;
                    Chrt_data_logger_combine.Plot.Axes.SetLimitsX(left: axis_limit.XRange.Min + ticks, right: axis_limit.XRange.Max + ticks);
                    Chrt_data_logger_combine.Refresh();
                    return;
                }
            }
        }

        private void Adv_Main_FormClosing(object sender, FormClosingEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to exit application?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Data_Logger.ResetDll();
            }
            else
            {
                e.Cancel = true;
            }
        }

        private void Adv_Main_FormClosed(object sender, FormClosedEventArgs e)
        {
            SetThreadExecutionState(EXECUTION_STATE.ES_CONTINUOUS);
        }

        private void Scrollbar_Scroll(object sender, ScrollEventArgs e)
        {
            FormsPlot chart = Chrt_channel1;

            if (Config.Channel1_Enable)
            {
                if (Config.Channel1_Visible)
                {
                    chart = Chrt_channel1;
                }
            }

            if (Config.Channel2_Enable)
            {
                if (Config.Channel2_Visible)
                {
                    chart = Chrt_channel2;
                }
            }

            if (Config.Channel3_Enable)
            {
                if (Config.Channel3_Visible)
                {
                    chart = Chrt_channel3;
                }
            }

            if (Config.Channel4_Enable)
            {
                if (Config.Channel4_Visible)
                {
                    chart = Chrt_channel4;
                }
            }

            if (Config.Channel5_Enable)
            {
                if (Config.Channel5_Visible)
                {
                    chart = Chrt_channel5;
                }
            }

            if (Config.Channel6_Enable)
            {
                if (Config.Channel6_Visible)
                {
                    chart = Chrt_channel6;
                }
            }

            if (Config.Channel_SBP_Index_Enable)
            {
                if (Config.Channel_SBP_Index_Visible)
                {
                    chart = Chrt_channel7;
                }
            }

            if (chart is null)
                return;

            AxisLimits axis_limit = chart.Plot.Axes.GetLimits();
            double min = Convert_To_OAdate(Scrollbar_separate.Value);
            double max = min + axis_limit.XRange.Span;

            chart.Plot.Axes.SetLimitsX(left: min, right: max);
            chart.Refresh();
        }

        private void Scrollbar_combine_Scroll(object sender, ScrollEventArgs e)
        {
            FormsPlotGL chart = Chrt_data_logger_combine;
            AxisLimits axis_limit = chart.Plot.Axes.GetLimits();
            double min = Convert_To_OAdate(Scrollbar_combine.Value);
            double max = min + axis_limit.XRange.Span;

            chart.Plot.Axes.SetLimitsX(left: min, right: max);
            chart.Refresh();
        }

        private static void Init_Chart(FormsPlotGL chart, double sampling_rate, int viewport_seconds, string x_label_text = "")
        {
            int x_axis_height = 30;

            chart.Plot.Axes.Top.IsVisible = false;
            chart.Plot.Axes.Bottom.MinimumSize = x_axis_height;
            chart.Plot.Axes.Bottom.MaximumSize = x_axis_height;
            chart.Plot.Axes.Bottom.Label.Text = x_label_text;
            chart.Plot.Axes.Right.IsVisible = false;
            chart.Plot.Axes.SetLimits(left: Convert_To_OAdate(0 * sampling_rate, "ms"), right: Convert_To_OAdate(viewport_seconds * sampling_rate, "ms"), bottom: double.NegativeInfinity, top: double.PositiveInfinity);
            chart.Refresh();
        }

        private static void Init_Chart(FormsPlot chart, double sampling_rate, int viewport_seconds, IYAxis y_axis, string x_label_text = "")
        {
            chart.Plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.DateTimeAutomatic();
            chart.Plot.RenderManager.RenderStarting += (s, e) =>
            {
                Tick[] ticks = chart.Plot.Axes.Bottom.TickGenerator.Ticks;
                for (int i = 0; i < ticks.Length; i++)
                {
                    DateTime dt = DateTime.FromOADate(ticks[i].Position);
                    string label = $"{dt:HH:mm:ss.f}";
                    ticks[i] = new Tick(ticks[i].Position, label);
                }
            };

            chart.Plot.Axes.Bottom.Label.Text = x_label_text;
            chart.Plot.Axes.SetLimits(left: Convert_To_OAdate(0 * sampling_rate, "ms"), right: Convert_To_OAdate(viewport_seconds * sampling_rate, "ms"), bottom: double.NegativeInfinity, top: double.PositiveInfinity, yAxis: y_axis, xAxis: chart.Plot.Axes.Bottom);
            chart.Refresh();
        }

        private static void Update_Scrollbar(FormsPlot chart, ScrollBar scrollbar)
        {
            AxisLimits axis_limit = chart.Plot.Axes.GetLimits();
            scrollbar.LargeChange = (int)Math.Round(axis_limit.XRange.Span * 24 * 60 * 60 * 1000, 0);

            int scroll_value = (int)Math.Round(axis_limit.XRange.Min * 24 * 60 * 60 * 1000, 0);

            scrollbar.Value = scrollbar.Maximum >= scroll_value ? scroll_value : scrollbar.Value;
        }

        private static void Update_Scrollbar(FormsPlotGL chart, ScrollBar scrollbar)
        {
            AxisLimits axis_limit = chart.Plot.Axes.GetLimits();
            scrollbar.LargeChange = (int)Math.Round(axis_limit.XRange.Span * 24 * 60 * 60 * 1000, 0);

            int scroll_value = (int)Math.Round(axis_limit.XRange.Min * 24 * 60 * 60 * 1000, 0);

            scrollbar.Value = scrollbar.Maximum >= scroll_value ? scroll_value : scrollbar.Value;
        }

        private static void Show_Channel(ToolStripMenuItem menu, Data_Logger_Config config, string channel_enable_property, string channel_visible_property)
        {
            Type type = config.GetType();
            PropertyInfo? channel_enable = type.GetProperty(channel_enable_property);
            PropertyInfo? channel_visible = type.GetProperty(channel_visible_property);

            if (channel_enable is not null && channel_visible is not null)
            {
                bool? enable = (bool?)channel_enable.GetValue(config);
                bool channel_is_enabled = enable ?? false;

                if (channel_is_enabled)
                {
                    channel_visible.SetValue(config, menu.Checked);
                }
            }
        }

        private static void Set_Scrollbar(int max, ScrollBar scrollbar)
        {
            scrollbar.Maximum = max;
            scrollbar.SmallChange = 1000;
        }

        private void Select_Channel(RadioButton selected_radio, IYAxis axis)
        {
            if (selected_radio != Last_Selected_Channel)
            {
                Last_Selected_Axis.TickLabelStyle.Bold = false;
                Last_Selected_Axis.FrameLineStyle.Width = 1;
                Last_Selected_Axis.Label.Bold = false;
                axis.TickLabelStyle.Bold = true;
                axis.FrameLineStyle.Width = 3;
                axis.Label.Bold = true;
                Last_Selected_Channel.Checked = false;
                Last_Selected_Channel = selected_radio;
                Last_Selected_Axis = axis;
                Chrt_data_logger_combine.Refresh();
            }
        }

        private static void Zoom_Chart(bool magnify, FormsPlot chart)
        {
            AxisLimits axis_limit = chart.Plot.Axes.GetLimits(chart.Plot.Axes.Bottom, chart.Plot.Axes.Left);
            double y_ticks = axis_limit.YRange.Span / 6;
            double y_min_final = magnify ? axis_limit.YRange.Min + y_ticks : axis_limit.YRange.Min - y_ticks;
            double y_max_final = magnify ? axis_limit.YRange.Max - y_ticks : axis_limit.YRange.Max + y_ticks;

            chart.Plot.Axes.SetLimitsY(bottom: y_min_final, top: y_max_final, chart.Plot.Axes.Left);
            chart.Refresh();
        }

        private static void Move_Chart(bool ascend, FormsPlot chart)
        {
            AxisLimits axis_limit = chart.Plot.Axes.GetLimits(chart.Plot.Axes.Bottom, chart.Plot.Axes.Left);
            double y_ticks = axis_limit.YRange.Span / 6;
            double y_min_final = ascend ? axis_limit.YRange.Min - y_ticks : axis_limit.YRange.Min + y_ticks;
            double y_max_final = ascend ? axis_limit.YRange.Max - y_ticks : axis_limit.YRange.Max + y_ticks;

            chart.Plot.Axes.SetLimitsY(bottom: y_min_final, top: y_max_final, chart.Plot.Axes.Left);
            chart.Refresh();
        }

        private static void Scale_Chart(FormsPlot chart, ToolStripMenuItem start_record, ToolStripMenuItem start_emulation, double sampling_rate, List<double> channel, int minor_tick = 5, Data_Logger_Config? config = null)
        {
            if (Buffer_Index > 0)
            {
                AxisLimits axis_limit = chart.Plot.Axes.GetLimits();

                double x_edge = Convert_To_OAdate(Buffer_Index);
                double x_min = DateTime.FromOADate(axis_limit.XRange.Min).TimeOfDay.TotalSeconds * sampling_rate;
                double x_max = DateTime.FromOADate(axis_limit.XRange.Max).TimeOfDay.TotalSeconds * sampling_rate;
                double x_span = x_max < Buffer_Index ? x_max : Buffer_Index;
                double[] viewport = channel.Take((int)x_span).Skip((int)x_min).ToArray();

                if (config is not null)
                {
                    List<double> new_viewport = new();
                    List<IPlottable> plots = chart.Plot.PlottableList;

                    foreach (var plot in plots)
                    {
                        Type type = plot.GetType();

                        if (type == typeof(Scatter))
                        {
                            Scatter scatter = (Scatter)plot;

                            var coordinates = scatter.Data.GetScatterPoints();

                            foreach (Coordinates coordinate in coordinates)
                            {
                                if (coordinate.X >= axis_limit.XRange.Min && coordinate.X <= axis_limit.XRange.Max)
                                {
                                    new_viewport.Add(coordinate.Y);
                                }
                            }
                        }
                    }
                    viewport = new_viewport.ToArray();
                }

                if (viewport.Length > 0)
                {
                    double y_min = viewport.Min();
                    double y_max = viewport.Max();

                    if (config is not null)
                    {
                        y_min = config.Vs7_Property.Y1;
                    }

                    chart.Plot.Axes.SetLimitsY(bottom: y_min, top: y_max);

                    AxisLimits new_axis_limit = chart.Plot.Axes.GetLimits();
                    double y_minor_tick = Math.Abs((new_axis_limit.YRange.Max - new_axis_limit.YRange.Min) / minor_tick);

                    if (config is not null)
                    {
                        y_minor_tick = 0.3;

                        if (y_max < config.Vs7_Property.Y2)
                        {
                            y_max = config.Vs7_Property.Y2;
                        }
                    }

                    chart.Plot.Axes.SetLimitsY(bottom: y_min - y_minor_tick, top: y_max + y_minor_tick);
                }
                else
                {
                    if (config is not null)
                    {
                        chart.Plot.Axes.SetLimitsY(bottom: config.Vs7_Property.Y1 - 0.3, top: config.Vs7_Property.Y2 + 0.3);
                    }
                    else
                    {
                        chart.Plot.Axes.SetLimitsY(bottom: 0, top: 1);
                    }
                }

                if (start_record.Checked || start_emulation.Checked)
                {
                    chart.Plot.Axes.SetLimitsX(left: x_edge - axis_limit.XRange.Span, right: x_edge);
                }
                else
                {
                    chart.Plot.Axes.SetLimitsX(left: axis_limit.XRange.Min, right: axis_limit.XRange.Max);
                }

                chart.Refresh();
                return;
            }
        }

        private void Disable_Emulation()
        {
            if (!RunEmulationToolStripMenuItem.Checked)
            {
                Emulation.Stop();
                Emulation.Enabled = false;
                Chart_Refresher.Enabled = false;
                RunEmulationToolStripMenuItem.Checked = false;
                Buffer_Index = 0;
            }
        }

        public void Set_Long_Press_Event(Button btn)
        {
            var new_timer = new System.Windows.Forms.Timer { Interval = Config.Long_Press_Delay };
            new_timer.Tick += (sender, e) => btn.PerformClick();
            btn.MouseDown += (sender, e) => new_timer.Start();
            btn.MouseUp += (sender, e) => new_timer.Stop();
            btn.Disposed += (sender, e) =>
            {
                new_timer.Stop();
                new_timer.Dispose();
            };
        }

        private void Update_UI()
        {
            //API
            Data_Logger.SetConfiguration(Config.API_Config);
            Config.Sampling_Rate = (int)(1 / (Config.API_Config.freq / (double)Ms_In_Sec)); // Sampling Rate: fs = 1 / T(s)
            Config.Channel1_Enable = Config.API_Config.settingData[0].wavForm != WaveForm.NotUse;
            Config.Channel2_Enable = Config.API_Config.settingData[1].wavForm != WaveForm.NotUse;
            Config.Channel3_Enable = Config.API_Config.settingData[2].wavForm != WaveForm.NotUse;
            Config.Channel4_Enable = Config.API_Config.settingData[3].wavForm != WaveForm.NotUse;
            Config.Channel5_Enable = Config.API_Config.settingData[4].wavForm != WaveForm.NotUse;
            Config.Channel6_Enable = Config.API_Config.settingData[5].wavForm != WaveForm.NotUse;
            //Enable SPB Index here:: ->

            //UI
            Lbl_color1_combine.BackColor = Config.Channel1_Color;
            Lbl_color2_combine.BackColor = Config.Channel2_Color;
            Lbl_color3_combine.BackColor = Config.Channel3_Color;
            Lbl_color4_combine.BackColor = Config.Channel4_Color;
            Lbl_color5_combine.BackColor = Config.Channel5_Color;
            Lbl_color6_combine.BackColor = Config.Channel6_Color;
            Lbl_color_SBP_Index_combine.BackColor = Config.Channel_SBP_Index_Color;

            Lbl_color1_separate.BackColor = Config.Channel1_Color;
            Lbl_color2_separate.BackColor = Config.Channel2_Color;
            Lbl_color3_separate.BackColor = Config.Channel3_Color;
            Lbl_color4_separate.BackColor = Config.Channel4_Color;
            Lbl_color5_separate.BackColor = Config.Channel5_Color;
            Lbl_color6_separate.BackColor = Config.Channel6_Color;
            Lbl_color7_separate.BackColor = Config.Channel_SBP_Index_Color;

            Rad_channel1_combine.Text = Config.Channel1_Name;
            Rad_channel2_combine.Text = Config.Channel2_Name;
            Rad_channel3_combine.Text = Config.Channel3_Name;
            Rad_channel4_combine.Text = Config.Channel4_Name;
            Rad_channel5_combine.Text = Config.Channel5_Name;
            Rad_channel6_combine.Text = Config.Channel6_Name;
            Rad_SBP_Index_combine.Text = Config.Channel_SBP_Index_Name;

            Lbl_channel1.Text = Config.Channel1_Name;
            Lbl_channel2.Text = Config.Channel2_Name;
            Lbl_channel3.Text = Config.Channel3_Name;
            Lbl_channel4.Text = Config.Channel4_Name;
            Lbl_channel5.Text = Config.Channel5_Name;
            Lbl_channel6.Text = Config.Channel6_Name;
            Lbl_channel7.Text = Config.Channel_SBP_Index_Name;

            ShowCh1ToolStripMenuItem.Text = Config.Channel1_Name;
            ShowCh2ToolStripMenuItem.Text = Config.Channel2_Name;
            ShowCh3ToolStripMenuItem.Text = Config.Channel3_Name;
            ShowCh4ToolStripMenuItem.Text = Config.Channel4_Name;
            ShowCh5ToolStripMenuItem.Text = Config.Channel5_Name;
            ShowCh6ToolStripMenuItem.Text = Config.Channel6_Name;
            ShowCh7ToolStripMenuItem.Text = Config.Channel_SBP_Index_Name;

            Marker1ToolStripMenuItem.Text = Config.Channel1_Name;
            Marker2ToolStripMenuItem.Text = Config.Channel2_Name;
            Marker3ToolStripMenuItem.Text = Config.Channel3_Name;
            Marker4ToolStripMenuItem.Text = Config.Channel4_Name;
            Marker5ToolStripMenuItem.Text = Config.Channel5_Name;
            Marker6ToolStripMenuItem.Text = Config.Channel6_Name;

            Label1ToolStripMenuItem.Text = Config.Channel1_Name;
            Label2ToolStripMenuItem.Text = Config.Channel2_Name;
            Label3ToolStripMenuItem.Text = Config.Channel3_Name;
            Label4ToolStripMenuItem.Text = Config.Channel4_Name;
            Label5ToolStripMenuItem.Text = Config.Channel5_Name;
            Label6ToolStripMenuItem.Text = Config.Channel6_Name;
            Label7ToolStripMenuItem.Text = Config.Channel_SBP_Index_Name;

            Channel1_Plot.Label = Config.Channel1_Name;
            Channel2_Plot.Label = Config.Channel2_Name;
            Channel3_Plot.Label = Config.Channel3_Name;
            Channel4_Plot.Label = Config.Channel4_Name;
            Channel5_Plot.Label = Config.Channel5_Name;
            Channel6_Plot.Label = Config.Channel6_Name;
            Channel7_Plot.Label = Config.Channel_SBP_Index_Name;

            Channel1_Plot.Axes.YAxis.Label.Text = Config.Channel1_Name;
            YAxis2.Label.Text = Config.Channel2_Name;
            YAxis3.Label.Text = Config.Channel3_Name;
            YAxis4.Label.Text = Config.Channel4_Name;
            YAxis5.Label.Text = Config.Channel5_Name;
            YAxis6.Label.Text = Config.Channel6_Name;
            YAxis7.Label.Text = Config.Channel_SBP_Index_Name;

            if (Config.Channel1_Enable)
            {
                Pnl_combine1.Visible = Config.Channel1_Visible;
                Channel1_Plot.Axes.YAxis.IsVisible = Rad_channel1_combine.Checked;
                Channel1_Plot.IsVisible = Config.Channel1_Visible;
                ShowCh1ToolStripMenuItem.Checked = Config.Channel1_Visible;
                Marker1ToolStripMenuItem.Visible = Config.Channel1_Visible;
                Label1ToolStripMenuItem.Visible = Config.Channel1_Visible;
            }
            else
            {
                Pnl_combine1.Visible = false;
                Channel1_Plot.Axes.YAxis.IsVisible = false;
                Channel1_Plot.IsVisible = false;
                ShowCh1ToolStripMenuItem.Checked = false;
                Marker1ToolStripMenuItem.Visible = false;
                Label1ToolStripMenuItem.Visible = false;
            }

            if (Config.Channel2_Enable)
            {
                Pnl_combine2.Visible = Config.Channel2_Visible;
                YAxis2.IsVisible = Rad_channel2_combine.Checked;
                Channel2_Plot.IsVisible = Config.Channel2_Visible;
                ShowCh2ToolStripMenuItem.Checked = Config.Channel2_Visible;
                Marker2ToolStripMenuItem.Visible = Config.Channel2_Visible;
                Label2ToolStripMenuItem.Visible = Config.Channel2_Visible;
            }
            else
            {
                Pnl_combine2.Visible = false;
                YAxis2.IsVisible = false;
                Channel2_Plot.IsVisible = false;
                ShowCh2ToolStripMenuItem.Checked = false;
                Marker2ToolStripMenuItem.Visible = false;
                Label2ToolStripMenuItem.Visible = false;
            }

            if (Config.Channel3_Enable)
            {
                Pnl_combine3.Visible = Config.Channel3_Visible;
                YAxis3.IsVisible = Rad_channel3_combine.Checked;
                Channel3_Plot.IsVisible = Config.Channel3_Visible;
                ShowCh3ToolStripMenuItem.Checked = Config.Channel3_Visible;
                Marker3ToolStripMenuItem.Visible = Config.Channel3_Visible;
                Label3ToolStripMenuItem.Visible = Config.Channel3_Visible;
            }
            else
            {
                Pnl_combine3.Visible = false;
                YAxis3.IsVisible = false;
                Channel3_Plot.IsVisible = false;
                ShowCh3ToolStripMenuItem.Checked = false;
                Marker3ToolStripMenuItem.Visible = false;
                Label3ToolStripMenuItem.Visible = false;
            }

            if (Config.Channel4_Enable)
            {
                Pnl_combine4.Visible = Config.Channel4_Visible;
                YAxis4.IsVisible = Rad_channel4_combine.Checked;
                Channel4_Plot.IsVisible = Config.Channel4_Visible;
                ShowCh4ToolStripMenuItem.Checked = Config.Channel4_Visible;
                Marker4ToolStripMenuItem.Visible = Config.Channel4_Visible;
                Label4ToolStripMenuItem.Visible = Config.Channel4_Visible;
            }
            else
            {
                Pnl_combine4.Visible = false;
                YAxis4.IsVisible = false;
                Channel4_Plot.IsVisible = false;
                ShowCh4ToolStripMenuItem.Checked = false;
                Marker4ToolStripMenuItem.Visible = false;
                Label4ToolStripMenuItem.Visible = false;
            }

            if (Config.Channel5_Enable)
            {
                Pnl_combine5.Visible = Config.Channel5_Visible;
                YAxis5.IsVisible = Rad_channel5_combine.Checked;
                Channel5_Plot.IsVisible = Config.Channel5_Visible;
                ShowCh5ToolStripMenuItem.Checked = Config.Channel5_Visible;
                Marker5ToolStripMenuItem.Visible = Config.Channel5_Visible;
                Label5ToolStripMenuItem.Visible = Config.Channel5_Visible;
            }
            else
            {
                Pnl_combine5.Visible = false;
                YAxis5.IsVisible = false;
                Channel5_Plot.IsVisible = false;
                ShowCh5ToolStripMenuItem.Checked = false;
                Marker5ToolStripMenuItem.Visible = false;
                Label5ToolStripMenuItem.Visible = false;
            }

            if (Config.Channel6_Enable)
            {
                Pnl_combine6.Visible = Config.Channel6_Visible;
                YAxis6.IsVisible = Rad_channel6_combine.Checked;
                Channel6_Plot.IsVisible = Config.Channel6_Visible;
                ShowCh6ToolStripMenuItem.Checked = Config.Channel6_Visible;
                Marker6ToolStripMenuItem.Visible = Config.Channel6_Visible;
                Label6ToolStripMenuItem.Visible = Config.Channel6_Visible;
            }
            else
            {
                Pnl_combine6.Visible = false;
                YAxis6.IsVisible = false;
                Channel6_Plot.IsVisible = false;
                ShowCh6ToolStripMenuItem.Checked = false;
                Marker6ToolStripMenuItem.Visible = false;
                Label6ToolStripMenuItem.Visible = false;
            }

            if (Config.Channel_SBP_Index_Enable)
            {
                Pnl_combine7.Visible = Config.Channel_SBP_Index_Visible;
                YAxis7.IsVisible = Rad_SBP_Index_combine.Checked;
                Channel7_Plot.IsVisible = Config.Channel_SBP_Index_Visible;
                ShowCh7ToolStripMenuItem.Checked = Config.Channel_SBP_Index_Visible;
                Label7ToolStripMenuItem.Visible = Config.Channel_SBP_Index_Visible;
            }
            else
            {
                Pnl_combine7.Visible = false;
                YAxis7.IsVisible = false;
                Channel7_Plot.IsVisible = false;
                ShowCh7ToolStripMenuItem.Checked = false;
                Label7ToolStripMenuItem.Visible = false;
            }

            Lbl_value1_combine.Text = $"0.000 ({Config.Unit})";
            Lbl_value2_combine.Text = $"0.000 ({Config.Unit})";
            Lbl_value3_combine.Text = $"0.000 ({Config.Unit})";
            Lbl_value4_combine.Text = $"0.000 ({Config.Unit})";
            Lbl_value5_combine.Text = $"0.000 ({Config.Unit})";
            Lbl_value6_combine.Text = $"0.000 ({Config.Unit})";
            Lbl_value_SBP_Index_combine.Text = "0.000";

            Lbl_value1_separate.Text = $"0.000 ({Config.Unit})";
            Lbl_value2_separate.Text = $"0.000 ({Config.Unit})";
            Lbl_value3_separate.Text = $"0.000 ({Config.Unit})";
            Lbl_value4_separate.Text = $"0.000 ({Config.Unit})";
            Lbl_value5_separate.Text = $"0.000 ({Config.Unit})";
            Lbl_value6_separate.Text = $"0.000 ({Config.Unit})";
            Lbl_value7_separate.Text = "0.000";

            Channel1_Plot.Color = System_Color_To_Scottplot_Color(Config.Channel1_Color);
            Channel2_Plot.Color = System_Color_To_Scottplot_Color(Config.Channel2_Color);
            Channel3_Plot.Color = System_Color_To_Scottplot_Color(Config.Channel3_Color);
            Channel4_Plot.Color = System_Color_To_Scottplot_Color(Config.Channel4_Color);
            Channel5_Plot.Color = System_Color_To_Scottplot_Color(Config.Channel5_Color);
            Channel6_Plot.Color = System_Color_To_Scottplot_Color(Config.Channel6_Color);
            Channel7_Plot.Color = System_Color_To_Scottplot_Color(Config.Channel_SBP_Index_Color);

            SignalY_Channel1_Separate.Color = System_Color_To_Scottplot_Color(Config.Channel1_Color);
            SignalY_Channel2_Separate.Color = System_Color_To_Scottplot_Color(Config.Channel2_Color);
            SignalY_Channel3_Separate.Color = System_Color_To_Scottplot_Color(Config.Channel3_Color);
            SignalY_Channel4_Separate.Color = System_Color_To_Scottplot_Color(Config.Channel4_Color);
            SignalY_Channel5_Separate.Color = System_Color_To_Scottplot_Color(Config.Channel5_Color);
            SignalY_Channel6_Separate.Color = System_Color_To_Scottplot_Color(Config.Channel6_Color);
            Scatter_Plot_Channel7_Separate.Color = System_Color_To_Scottplot_Color(Config.Channel_SBP_Index_Color);

            if (Ecg_Peak is not null)
            {
                Ecg_Peak.Color = System_Color_To_Scottplot_Color(Config.Channel_SBP_Index_Color);
            }

            if (Flow_Prev is not null)
            {
                Flow_Prev.Color = System_Color_To_Scottplot_Color(Config.Channel_SBP_Index_Color);
            }

            if (Flow_Low is not null)
            {
                Flow_Low.Color = System_Color_To_Scottplot_Color(Config.Channel_SBP_Index_Color);
            }

            if (Flow_Peak is not null)
            {
                Flow_Peak.Color = System_Color_To_Scottplot_Color(Config.Channel_SBP_Index_Color);
            }

            Channel7_Vs.Y1 = Config.Vs7_Property.Y1;
            Channel7_Vs.Y2 = Config.Vs7_Property.Y2;
            Channel7_Vs.IsVisible = Config.Vs7_Property.IsVisible;
            Channel7_Vs.FillStyle.Color = System_Color_To_Scottplot_Color(Config.Vs7_Property.Color);
            Channel7_Vs.LineStyle.Color = System_Color_To_Scottplot_Color(Config.Vs7_Property.Color).WithAlpha(0.5);

            Channel1_Plot.Axes.YAxis.MajorTickStyle.Color = System_Color_To_Scottplot_Color(Config.Channel1_Color);
            YAxis2.MajorTickStyle.Color = System_Color_To_Scottplot_Color(Config.Channel2_Color);
            YAxis3.MajorTickStyle.Color = System_Color_To_Scottplot_Color(Config.Channel3_Color);
            YAxis4.MajorTickStyle.Color = System_Color_To_Scottplot_Color(Config.Channel4_Color);
            YAxis5.MajorTickStyle.Color = System_Color_To_Scottplot_Color(Config.Channel5_Color);
            YAxis6.MajorTickStyle.Color = System_Color_To_Scottplot_Color(Config.Channel6_Color);
            YAxis7.MajorTickStyle.Color = System_Color_To_Scottplot_Color(Config.Channel_SBP_Index_Color);

            Channel1_Plot.Axes.YAxis.MinorTickStyle.Color = System_Color_To_Scottplot_Color(Config.Channel1_Color);
            YAxis2.MinorTickStyle.Color = System_Color_To_Scottplot_Color(Config.Channel2_Color);
            YAxis3.MinorTickStyle.Color = System_Color_To_Scottplot_Color(Config.Channel3_Color);
            YAxis4.MinorTickStyle.Color = System_Color_To_Scottplot_Color(Config.Channel4_Color);
            YAxis5.MinorTickStyle.Color = System_Color_To_Scottplot_Color(Config.Channel5_Color);
            YAxis6.MinorTickStyle.Color = System_Color_To_Scottplot_Color(Config.Channel6_Color);
            YAxis7.MinorTickStyle.Color = System_Color_To_Scottplot_Color(Config.Channel_SBP_Index_Color);

            Channel1_Plot.Axes.YAxis.FrameLineStyle.Color = System_Color_To_Scottplot_Color(Config.Channel1_Color);
            YAxis2.FrameLineStyle.Color = System_Color_To_Scottplot_Color(Config.Channel2_Color);
            YAxis3.FrameLineStyle.Color = System_Color_To_Scottplot_Color(Config.Channel3_Color);
            YAxis4.FrameLineStyle.Color = System_Color_To_Scottplot_Color(Config.Channel4_Color);
            YAxis5.FrameLineStyle.Color = System_Color_To_Scottplot_Color(Config.Channel5_Color);
            YAxis6.FrameLineStyle.Color = System_Color_To_Scottplot_Color(Config.Channel6_Color);
            YAxis7.FrameLineStyle.Color = System_Color_To_Scottplot_Color(Config.Channel_SBP_Index_Color);

            Channel1_Plot.Axes.YAxis.TickLabelStyle.ForeColor = System_Color_To_Scottplot_Color(Config.Channel1_Color);
            YAxis2.TickLabelStyle.ForeColor = System_Color_To_Scottplot_Color(Config.Channel2_Color);
            YAxis3.TickLabelStyle.ForeColor = System_Color_To_Scottplot_Color(Config.Channel3_Color);
            YAxis4.TickLabelStyle.ForeColor = System_Color_To_Scottplot_Color(Config.Channel4_Color);
            YAxis5.TickLabelStyle.ForeColor = System_Color_To_Scottplot_Color(Config.Channel5_Color);
            YAxis6.TickLabelStyle.ForeColor = System_Color_To_Scottplot_Color(Config.Channel6_Color);
            YAxis7.TickLabelStyle.ForeColor = System_Color_To_Scottplot_Color(Config.Channel_SBP_Index_Color);

            Channel1_Plot.Axes.YAxis.Label.ForeColor = System_Color_To_Scottplot_Color(Config.Channel1_Color);
            YAxis2.Label.ForeColor = System_Color_To_Scottplot_Color(Config.Channel2_Color);
            YAxis3.Label.ForeColor = System_Color_To_Scottplot_Color(Config.Channel3_Color);
            YAxis4.Label.ForeColor = System_Color_To_Scottplot_Color(Config.Channel4_Color);
            YAxis5.Label.ForeColor = System_Color_To_Scottplot_Color(Config.Channel5_Color);
            YAxis6.Label.ForeColor = System_Color_To_Scottplot_Color(Config.Channel6_Color);
            YAxis7.Label.ForeColor = System_Color_To_Scottplot_Color(Config.Channel_SBP_Index_Color);

            Chrt_data_logger_combine.Plot.Style.Background(System_Color_To_Scottplot_Color(Color.White), System_Color_To_Scottplot_Color(Color.White));
            Chrt_data_logger_combine.Refresh();

            List<Panel> combine_panels = new()
            {
                Pnl_combine1,
                Pnl_combine2,
                Pnl_combine3,
                Pnl_combine4,
                Pnl_combine5,
                Pnl_combine6,
                Pnl_combine7
            };

            RadioButton? first_radio_visible = null;

            if (!Last_Selected_Channel.Visible)
            {
                foreach (Panel panel in combine_panels)
                {
                    foreach (Control control in panel.Controls)
                    {
                        if (control is RadioButton radio && radio is not null)
                        {
                            radio.Checked = false;

                            if (radio.Visible)
                            {
                                first_radio_visible ??= radio;
                            }
                        }
                    }
                }
            }

            if (first_radio_visible is not null)
            {
                first_radio_visible.Checked = true;
                Last_Selected_Channel = first_radio_visible;
            }

            //Separate tab
            List<FormsPlot> separate_charts = new()
            {
                Chrt_channel7,
                Chrt_channel6,
                Chrt_channel5,
                Chrt_channel4,
                Chrt_channel3,
                Chrt_channel2,
                Chrt_channel1
            };

            List<Panel> separate_panels = new()
            {
                Pnl_separate7,
                Pnl_separate6,
                Pnl_separate5,
                Pnl_separate4,
                Pnl_separate3,
                Pnl_separate2,
                Pnl_separate1

            };

            List<string> channel_names = new()
            {
                Config.Channel_SBP_Index_Name,
                Config.Channel6_Name,
                Config.Channel5_Name,
                Config.Channel4_Name,
                Config.Channel3_Name,
                Config.Channel2_Name,
                Config.Channel1_Name
            };

            List<Color> channel_colors = new()
            {
                Config.Channel_SBP_Index_Color,
                Config.Channel6_Color,
                Config.Channel5_Color,
                Config.Channel4_Color,
                Config.Channel3_Color,
                Config.Channel2_Color,
                Config.Channel1_Color,
            };

            List<bool> availabilities = new()
            {
                Config.Channel_SBP_Index_Enable,
                Config.Channel6_Enable,
                Config.Channel5_Enable,
                Config.Channel4_Enable,
                Config.Channel3_Enable,
                Config.Channel2_Enable,
                Config.Channel1_Enable
            };

            List<bool> visibilities = new()
            {
                Config.Channel_SBP_Index_Visible,
                Config.Channel6_Visible,
                Config.Channel5_Visible,
                Config.Channel4_Visible,
                Config.Channel3_Visible,
                Config.Channel2_Visible,
                Config.Channel1_Visible
            };

            int reverse_count = separate_charts.Count - 1;
            int axis_width = 85;
            int axis_height = 30;

            for (int i = 0; i < separate_charts.Count; i++)
            {
                FormsPlot chart = separate_charts[i];
                Panel panel = separate_panels[i];
                TableLayoutPanel? layout = chart.Parent as TableLayoutPanel;
                TableLayoutPanel? layout2 = panel.Parent as TableLayoutPanel;

                chart.Plot.Layout.Frameless();
                chart.Plot.Axes.Left.IsVisible = true;

                chart.Plot.Axes.Left.MinimumSize = axis_width;
                chart.Plot.Axes.Left.MaximumSize = axis_width;
                chart.Plot.Axes.Bottom.MinimumSize = 0;
                chart.Plot.Axes.Bottom.MaximumSize = 0;
                chart.Plot.Axes.Left.TickLabelStyle.ForeColor = System_Color_To_Scottplot_Color(channel_colors[i]);
                chart.Plot.Axes.Left.Label.Text = channel_names[i];
                chart.Plot.Axes.Left.Label.SetBestFont();
                chart.Plot.Axes.Left.Label.ForeColor = System_Color_To_Scottplot_Color(channel_colors[i]);
                chart.Plot.Axes.Left.Label.FontSize = 16;
                chart.Plot.Axes.Left.Label.Alignment = Alignment.UpperLeft;

                if (!availabilities[i])
                {
                    chart.Visible = false;
                    separate_panels[i].Visible = false;

                    if (layout is not null && layout2 is not null)
                    {
                        if (reverse_count >= 0)
                        {
                            layout.RowStyles[reverse_count].SizeType = SizeType.Absolute;
                            layout.RowStyles[reverse_count].Height = 0;
                            layout2.RowStyles[reverse_count].SizeType = SizeType.Absolute;
                            layout2.RowStyles[reverse_count].Height = 0;
                        }
                    }
                }
                else
                {
                    chart.Visible = visibilities[i];
                    separate_panels[i].Visible = visibilities[i];

                    if (layout is not null && visibilities[i] && layout2 is not null)
                    {
                        if (reverse_count >= 0)
                        {
                            layout.RowStyles[reverse_count].SizeType = SizeType.Percent;
                            layout.RowStyles[reverse_count].Height = 100;
                            layout2.RowStyles[reverse_count].SizeType = SizeType.Percent;
                            layout2.RowStyles[reverse_count].Height = 100;
                        }
                    }
                    else
                    {
                        if (layout is not null && layout2 is not null)
                        {
                            layout.RowStyles[reverse_count].SizeType = SizeType.Absolute;
                            layout.RowStyles[reverse_count].Height = 0;
                            layout2.RowStyles[reverse_count].SizeType = SizeType.Absolute;
                            layout2.RowStyles[reverse_count].Height = 0;
                        }
                    }
                }

                chart.Refresh();
                reverse_count--;
            }

            Channel7_Vs_Combine.Y1 = Config.Vs7_Property.Y1;
            Channel7_Vs_Combine.Y2 = Config.Vs7_Property.Y2;
            Channel7_Vs_Combine.IsVisible = Rad_SBP_Index_combine.Checked;
            Channel7_Vs_Combine.FillStyle.Color = System_Color_To_Scottplot_Color(Config.Vs7_Property.Color);
            Channel7_Vs_Combine.LineStyle.Color = System_Color_To_Scottplot_Color(Config.Vs7_Property.Color).WithAlpha(0.5);

            for (int i = 0; i < separate_charts.Count; i++)
            {
                FormsPlot chart = separate_charts[i];

                if (visibilities[i])
                {
                    chart.Plot.Axes.Bottom.IsVisible = true;
                    chart.Plot.Axes.Bottom.MinimumSize = axis_height;
                    chart.Plot.Axes.Bottom.MaximumSize = axis_height;
                    chart.Refresh();
                    break;
                }
            }

            Chrt_data_logger_combine.Refresh();

            Set_Scrollbar(Logger.Timeline.Count, Scrollbar_combine);
            Set_Scrollbar(Logger.Timeline.Count, Scrollbar_separate);
        }

        private void Clear_Data()
        {
            //Data Logger
            Chrt_data_logger_combine.Plot.Clear();

            Chrt_data_logger_combine.Plot.Axes.Remove(YAxis2);
            Chrt_data_logger_combine.Plot.Axes.Remove(YAxis3);
            Chrt_data_logger_combine.Plot.Axes.Remove(YAxis4);
            Chrt_data_logger_combine.Plot.Axes.Remove(YAxis5);
            Chrt_data_logger_combine.Plot.Axes.Remove(YAxis6);
            Chrt_data_logger_combine.Plot.Axes.Remove(YAxis7);

            Chrt_data_logger_combine.Plot.Remove(Channel1_Plot);
            Chrt_data_logger_combine.Plot.Remove(Channel2_Plot);
            Chrt_data_logger_combine.Plot.Remove(Channel3_Plot);
            Chrt_data_logger_combine.Plot.Remove(Channel4_Plot);
            Chrt_data_logger_combine.Plot.Remove(Channel5_Plot);
            Chrt_data_logger_combine.Plot.Remove(Channel6_Plot);
            Chrt_data_logger_combine.Plot.Remove(Channel7_Plot);
            Chrt_data_logger_combine.Plot.Remove(Channel7_Vs_Combine);

            Chrt_channel1.Plot.Remove(SignalY_Channel1_Separate);
            Chrt_channel2.Plot.Remove(SignalY_Channel2_Separate);
            Chrt_channel3.Plot.Remove(SignalY_Channel3_Separate);
            Chrt_channel4.Plot.Remove(SignalY_Channel4_Separate);
            Chrt_channel5.Plot.Remove(SignalY_Channel5_Separate);
            Chrt_channel6.Plot.Remove(SignalY_Channel6_Separate);
            Chrt_channel7.Plot.Remove(Scatter_Plot_Channel7_Separate);
            Chrt_channel7.Plot.Remove(Channel7_Vs);

            if (Ecg_Peak is not null)
            {
                Chrt_channel1.Plot.Remove(Ecg_Peak);

                foreach (Text? txt in Channel1_Peak_Text)
                {
                    if (txt is not null)
                    {
                        Chrt_channel1.Plot.Remove(txt);
                    }
                }
            }

            if (Flow_Prev is not null)
            {
                Chrt_channel2.Plot.Remove(Flow_Prev);

                foreach (Text? txt in Channel2_Prev_Text)
                {
                    if (txt is not null)
                    {
                        Chrt_channel2.Plot.Remove(txt);
                    }
                }
            }

            if (Flow_Low is not null)
            {
                Chrt_channel2.Plot.Remove(Flow_Low);

                foreach (Text? txt in Channel2_Low_Text)
                {
                    if (txt is not null)
                    {
                        Chrt_channel2.Plot.Remove(txt);
                    }
                }
            }

            if (Flow_Peak is not null)
            {
                Chrt_channel2.Plot.Remove(Flow_Peak);

                foreach (Text? txt in Channel2_Peak_Text)
                {
                    if (txt is not null)
                    {
                        Chrt_channel2.Plot.Remove(txt);
                    }
                }
            }

            if (Channel7_Text is not null)
            {
                foreach (Text? txt in Channel7_Text)
                {
                    if (txt is not null)
                    {
                        Chrt_channel7.Plot.Remove(txt);
                    }
                }
            }

            Logger.Timeline.Clear();
            Logger.Channel1.Clear();
            Logger.Channel2.Clear();
            Logger.Channel3.Clear();
            Logger.Channel4.Clear();
            Logger.Channel5.Clear();
            Logger.Channel6.Clear();
            Logger.Sbp_Index_Timeline.Clear();
            Logger.Sbp_Index_Value.Clear();
            Logger.R_Prev_Time.Clear();
            Logger.Flow_Down_Time.Clear();
            Logger.Flow_Up_Time.Clear();
            Logger.RR.Clear();
            Logger.C.Clear();
            Logger.Tu.Clear();

            Logger.Timeline.TrimExcess();
            Logger.Channel1.TrimExcess();
            Logger.Channel2.TrimExcess();
            Logger.Channel3.TrimExcess();
            Logger.Channel4.TrimExcess();
            Logger.Channel5.TrimExcess();
            Logger.Channel6.TrimExcess();
            Logger.Sbp_Index_Timeline.TrimExcess();
            Logger.Sbp_Index_Value.TrimExcess();
            Logger.R_Prev_Time.TrimExcess();
            Logger.Flow_Down_Time.TrimExcess();
            Logger.Flow_Up_Time.TrimExcess();
            Logger.RR.TrimExcess();
            Logger.C.TrimExcess();
            Logger.Tu.TrimExcess();

            Timeline = new() { 0 };
            Channel1 = new() { 0 };
            Channel2 = new() { 0 };
            Channel3 = new() { 0 };
            Channel4 = new() { 0 };
            Channel5 = new() { 0 };
            Channel6 = new() { 0 };
            Sbp_Index_Timeline = new() { 0 };
            Sbp_Index_Value = new() { 0 };

            Channel1_Peak_Text = new();
            Channel2_Prev_Text = new();
            Channel2_Low_Text = new();
            Channel2_Peak_Text = new();
            Channel7_Text = new();

            Channel1_Peak = new() { 0 };
            Flow_Prev_Time = new() { 0 };
            Flow_Low_Time = new() { 0 };
            Flow_Peak_Time = new() { 0 };
            Flow_Prev_Location = new() { 0 };
            Flow_Low_Location = new() { 0 };
            Flow_Peak_Location = new() { 0 };

            Ecg_Peak = Chrt_channel1.Plot.Add.Scatter(Sbp_Index_Timeline, Channel1_Peak, System_Color_To_Scottplot_Color(Config.Channel_SBP_Index_Color));
            Ecg_Peak.Axes.YAxis = Chrt_channel1.Plot.Axes.Left;
            Ecg_Peak.Label = "ECG Peak";
            Ecg_Peak.LineWidth = 0;
            Ecg_Peak.IsVisible = false;

            Flow_Prev = Chrt_channel2.Plot.Add.Scatter(Flow_Prev_Time, Flow_Prev_Location, System_Color_To_Scottplot_Color(Config.Channel_SBP_Index_Color));
            Flow_Prev.Axes.YAxis = Chrt_channel2.Plot.Axes.Left;
            Flow_Prev.Label = "R前点";
            Flow_Prev.LineWidth = 0;
            Flow_Prev.IsVisible = false;

            Flow_Low = Chrt_channel2.Plot.Add.Scatter(Flow_Low_Time, Flow_Low_Location, System_Color_To_Scottplot_Color(Config.Channel_SBP_Index_Color));
            Flow_Low.Axes.YAxis = Chrt_channel2.Plot.Axes.Left;
            Flow_Low.Label = "最下点";
            Flow_Low.LineWidth = 0;
            Flow_Low.IsVisible = false;

            Flow_Peak = Chrt_channel2.Plot.Add.Scatter(Flow_Peak_Time, Flow_Peak_Location, System_Color_To_Scottplot_Color(Config.Channel_SBP_Index_Color));
            Flow_Peak.Axes.YAxis = Chrt_channel2.Plot.Axes.Left;
            Flow_Peak.Label = "最上点";
            Flow_Peak.LineWidth = 0;
            Flow_Peak.IsVisible = false;

            YAxis2 = Create_Axis(Chrt_data_logger_combine, Config.Channel2_Name, System_Color_To_Scottplot_Color(Config.Channel2_Color), false, 20);
            YAxis3 = Create_Axis(Chrt_data_logger_combine, Config.Channel3_Name, System_Color_To_Scottplot_Color(Config.Channel3_Color), false, 20);
            YAxis4 = Create_Axis(Chrt_data_logger_combine, Config.Channel4_Name, System_Color_To_Scottplot_Color(Config.Channel4_Color), false, 20);
            YAxis5 = Create_Axis(Chrt_data_logger_combine, Config.Channel5_Name, System_Color_To_Scottplot_Color(Config.Channel5_Color), false, 20);
            YAxis6 = Create_Axis(Chrt_data_logger_combine, Config.Channel6_Name, System_Color_To_Scottplot_Color(Config.Channel6_Color), false, 20);
            YAxis7 = Create_Axis(Chrt_data_logger_combine, Config.Channel_SBP_Index_Name, System_Color_To_Scottplot_Color(Config.Channel_SBP_Index_Color), false, 20);

            Channel1_Plot = Chrt_data_logger_combine.Plot.Add.Signal(Channel1, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel1_Color));
            Channel1_Plot.Label = Config.Channel1_Name;
            Channel1_Plot.Axes.YAxis = Chrt_data_logger_combine.Plot.Axes.Left;

            Channel2_Plot = Chrt_data_logger_combine.Plot.Add.Signal(Channel2, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel2_Color));
            Channel2_Plot.Label = Config.Channel2_Name;
            Channel2_Plot.Axes.YAxis = YAxis2;

            Channel3_Plot = Chrt_data_logger_combine.Plot.Add.Signal(Channel3, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel3_Color));
            Channel3_Plot.Label = Config.Channel3_Name;
            Channel3_Plot.Axes.YAxis = YAxis3;

            Channel4_Plot = Chrt_data_logger_combine.Plot.Add.Signal(Channel4, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel4_Color));
            Channel4_Plot.Label = Config.Channel4_Name;
            Channel4_Plot.Axes.YAxis = YAxis4;

            Channel5_Plot = Chrt_data_logger_combine.Plot.Add.Signal(Channel5, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel5_Color));
            Channel5_Plot.Label = Config.Channel5_Name;
            Channel5_Plot.Axes.YAxis = YAxis5;

            Channel6_Plot = Chrt_data_logger_combine.Plot.Add.Signal(Channel6, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel6_Color));
            Channel6_Plot.Label = Config.Channel6_Name;
            Channel6_Plot.Axes.YAxis = YAxis6;

            Channel7_Plot = Chrt_data_logger_combine.Plot.Add.Scatter(Sbp_Index_Timeline, Sbp_Index_Value, System_Color_To_Scottplot_Color(Config.Channel_SBP_Index_Color));
            Channel7_Plot.Label = Config.Channel_SBP_Index_Name;
            Channel7_Plot.Axes.YAxis = YAxis7;
            Channel7_Plot.MarkerSize = 10;
            Channel7_Plot.LineWidth = 0;

            //separate chart
            SignalY_Channel1_Separate = Chrt_channel1.Plot.Add.Signal(Channel1, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel1_Color));
            SignalY_Channel1_Separate.Axes.YAxis = Chrt_channel1.Plot.Axes.Left;
            SignalY_Channel1_Separate.Label = Config.Channel1_Name;

            SignalY_Channel2_Separate = Chrt_channel2.Plot.Add.Signal(Channel2, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel2_Color));
            SignalY_Channel2_Separate.Axes.YAxis = Chrt_channel2.Plot.Axes.Left;
            SignalY_Channel2_Separate.Label = Config.Channel2_Name;

            SignalY_Channel3_Separate = Chrt_channel3.Plot.Add.Signal(Channel3, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel3_Color));
            SignalY_Channel3_Separate.Axes.YAxis = Chrt_channel3.Plot.Axes.Left;
            SignalY_Channel3_Separate.Label = Config.Channel3_Name;

            SignalY_Channel4_Separate = Chrt_channel4.Plot.Add.Signal(Channel4, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel4_Color));
            SignalY_Channel4_Separate.Axes.YAxis = Chrt_channel4.Plot.Axes.Left;
            SignalY_Channel4_Separate.Label = Config.Channel4_Name;

            SignalY_Channel5_Separate = Chrt_channel5.Plot.Add.Signal(Channel5, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel5_Color));
            SignalY_Channel5_Separate.Axes.YAxis = Chrt_channel5.Plot.Axes.Left;
            SignalY_Channel5_Separate.Label = Config.Channel5_Name;

            SignalY_Channel6_Separate = Chrt_channel6.Plot.Add.Signal(Channel6, Convert_To_OAdate(1), System_Color_To_Scottplot_Color(Config.Channel6_Color));
            SignalY_Channel6_Separate.Axes.YAxis = Chrt_channel6.Plot.Axes.Left;
            SignalY_Channel6_Separate.Label = Config.Channel6_Name;

            Scatter_Plot_Channel7_Separate = Chrt_channel7.Plot.Add.Scatter(Sbp_Index_Timeline, Sbp_Index_Value, System_Color_To_Scottplot_Color(Config.Channel_SBP_Index_Color));
            Scatter_Plot_Channel7_Separate.Axes.YAxis = Chrt_channel7.Plot.Axes.Left;
            Scatter_Plot_Channel7_Separate.Label = Config.Channel_SBP_Index_Name;

            Channel7_Vs_Combine = Chrt_data_logger_combine.Plot.Add.VerticalSpan(y1: Config.Vs7_Property.Y1, y2: Config.Vs7_Property.Y2, color: System_Color_To_Scottplot_Color(Config.Vs7_Property.Color));
            Channel7_Vs_Combine.IsDraggable = Config.Vs7_Property.IsDraggable;
            Channel7_Vs_Combine.IsResizable = Config.Vs7_Property.IsResizable;
            Channel7_Vs_Combine.IsVisible = Config.Vs7_Property.IsVisible;
            Channel7_Vs_Combine.Axes.YAxis = YAxis7;

            Channel7_Vs = Chrt_channel7.Plot.Add.VerticalSpan(y1: Config.Vs7_Property.Y1, y2: Config.Vs7_Property.Y2, color: System_Color_To_Scottplot_Color(Config.Vs7_Property.Color));
            Channel7_Vs.IsDraggable = Config.Vs7_Property.IsDraggable;
            Channel7_Vs.IsResizable = Config.Vs7_Property.IsResizable;
            Channel7_Vs.IsVisible = Config.Vs7_Property.IsVisible;

            if (Channel1_Plot.Axes.YAxis is not null)
            {
                Channel1_Plot.Axes.YAxis.TickLabelStyle.ForeColor = System_Color_To_Scottplot_Color(Config.Channel1_Color);
                Channel1_Plot.Axes.YAxis.Label.ForeColor = System_Color_To_Scottplot_Color(Config.Channel1_Color);
                Channel1_Plot.Axes.YAxis.Label.Text = Config.Channel1_Name;
                Channel1_Plot.Axes.YAxis.FrameLineStyle.Color = System_Color_To_Scottplot_Color(Config.Channel1_Color);
                Channel1_Plot.Axes.YAxis.FrameLineStyle.Width = Channel1_Plot.Axes.YAxis.Label.Bold ? 3 : 1;
                Channel1_Plot.Axes.YAxis.Label.FontSize = 20;
                Channel1_Plot.Axes.YAxis.Label.SetBestFont();
                Channel1_Plot.Axes.YAxis.Min = -1.5;
                Channel1_Plot.Axes.YAxis.Max = 2.5;
            }

            Chrt_data_logger_combine.Plot.Axes.Rules.Remove(YAxis_Combine_Rule1);
            Chrt_data_logger_combine.Plot.Axes.Rules.Remove(YAxis_Combine_Rule2);
            Chrt_data_logger_combine.Plot.Axes.Rules.Remove(YAxis_Combine_Rule3);
            Chrt_data_logger_combine.Plot.Axes.Rules.Remove(YAxis_Combine_Rule4);
            Chrt_data_logger_combine.Plot.Axes.Rules.Remove(YAxis_Combine_Rule5);
            Chrt_data_logger_combine.Plot.Axes.Rules.Remove(YAxis_Combine_Rule6);
            Chrt_data_logger_combine.Plot.Axes.Rules.Remove(YAxis_Combine_Rule7);

            Chrt_channel1.Plot.Axes.Rules.Remove(YAxis_Rule1);
            Chrt_channel2.Plot.Axes.Rules.Remove(YAxis_Rule2);
            Chrt_channel3.Plot.Axes.Rules.Remove(YAxis_Rule3);
            Chrt_channel4.Plot.Axes.Rules.Remove(YAxis_Rule4);
            Chrt_channel5.Plot.Axes.Rules.Remove(YAxis_Rule5);
            Chrt_channel6.Plot.Axes.Rules.Remove(YAxis_Rule6);
            Chrt_channel7.Plot.Axes.Rules.Remove(YAxis_Rule7);

            YAxis_Combine_Rule1 = Create_Axis_Rule(Chrt_data_logger_combine, Chrt_data_logger_combine.Plot.Axes.Left, Convert_To_OAdate(86400, "s"));
            YAxis_Combine_Rule2 = Create_Axis_Rule(Chrt_data_logger_combine, Channel2_Plot.Axes.YAxis, Convert_To_OAdate(86400, "s"));
            YAxis_Combine_Rule3 = Create_Axis_Rule(Chrt_data_logger_combine, Channel3_Plot.Axes.YAxis, Convert_To_OAdate(86400, "s"));
            YAxis_Combine_Rule4 = Create_Axis_Rule(Chrt_data_logger_combine, Channel4_Plot.Axes.YAxis, Convert_To_OAdate(86400, "s"));
            YAxis_Combine_Rule5 = Create_Axis_Rule(Chrt_data_logger_combine, Channel5_Plot.Axes.YAxis, Convert_To_OAdate(86400, "s"));
            YAxis_Combine_Rule6 = Create_Axis_Rule(Chrt_data_logger_combine, Channel6_Plot.Axes.YAxis, Convert_To_OAdate(86400, "s"));
            YAxis_Combine_Rule7 = Create_Axis_Rule(Chrt_data_logger_combine, Chrt_data_logger_combine.Plot.Axes.Right, Convert_To_OAdate(86400, "s"));

            Chrt_data_logger_combine.Plot.Axes.Rules.Add(YAxis_Combine_Rule1);
            Chrt_data_logger_combine.Plot.Axes.Rules.Add(YAxis_Combine_Rule2);
            Chrt_data_logger_combine.Plot.Axes.Rules.Add(YAxis_Combine_Rule3);
            Chrt_data_logger_combine.Plot.Axes.Rules.Add(YAxis_Combine_Rule4);
            Chrt_data_logger_combine.Plot.Axes.Rules.Add(YAxis_Combine_Rule5);
            Chrt_data_logger_combine.Plot.Axes.Rules.Add(YAxis_Combine_Rule6);
            Chrt_data_logger_combine.Plot.Axes.Rules.Add(YAxis_Combine_Rule7);

            YAxis_Rule1 = Create_Axis_Rule(Chrt_channel1, Chrt_channel1.Plot.Axes.Left, Convert_To_OAdate(86400, "s"));
            YAxis_Rule2 = Create_Axis_Rule(Chrt_channel2, Chrt_channel2.Plot.Axes.Left, Convert_To_OAdate(86400, "s"));
            YAxis_Rule3 = Create_Axis_Rule(Chrt_channel3, Chrt_channel3.Plot.Axes.Left, Convert_To_OAdate(86400, "s"));
            YAxis_Rule4 = Create_Axis_Rule(Chrt_channel4, Chrt_channel4.Plot.Axes.Left, Convert_To_OAdate(86400, "s"));
            YAxis_Rule5 = Create_Axis_Rule(Chrt_channel5, Chrt_channel5.Plot.Axes.Left, Convert_To_OAdate(86400, "s"));
            YAxis_Rule6 = Create_Axis_Rule(Chrt_channel6, Chrt_channel6.Plot.Axes.Left, Convert_To_OAdate(86400, "s"));
            YAxis_Rule7 = Create_Axis_Rule(Chrt_channel7, Chrt_channel7.Plot.Axes.Left, Convert_To_OAdate(86400, "s"));

            Chrt_channel1.Plot.Axes.Rules.Add(YAxis_Rule1);
            Chrt_channel2.Plot.Axes.Rules.Add(YAxis_Rule2);
            Chrt_channel3.Plot.Axes.Rules.Add(YAxis_Rule3);
            Chrt_channel4.Plot.Axes.Rules.Add(YAxis_Rule4);
            Chrt_channel5.Plot.Axes.Rules.Add(YAxis_Rule5);
            Chrt_channel6.Plot.Axes.Rules.Add(YAxis_Rule6);
            Chrt_channel7.Plot.Axes.Rules.Add(YAxis_Rule7);

            Init_Chart(Chrt_channel1, Config.Sampling_Rate, 10, Chrt_channel1.Plot.Axes.Left);
            Init_Chart(Chrt_channel2, Config.Sampling_Rate, 10, Chrt_channel1.Plot.Axes.Left);
            Init_Chart(Chrt_channel3, Config.Sampling_Rate, 10, Chrt_channel1.Plot.Axes.Left);
            Init_Chart(Chrt_channel4, Config.Sampling_Rate, 10, Chrt_channel1.Plot.Axes.Left);
            Init_Chart(Chrt_channel5, Config.Sampling_Rate, 10, Chrt_channel1.Plot.Axes.Left);
            Init_Chart(Chrt_channel6, Config.Sampling_Rate, 10, Chrt_channel1.Plot.Axes.Left);
            Init_Chart(Chrt_channel7, Config.Sampling_Rate, 10, Chrt_channel1.Plot.Axes.Left);
        }

        #region Control
        private void Btn_Start_Click(object sender, EventArgs e)
        {
            if (!StartRecordingToolStripMenuItem.Checked)
                StartRecordingToolStripMenuItem.PerformClick();
        }

        private void Btn_stop_Click(object sender, EventArgs e)
        {
            if (StartRecordingToolStripMenuItem.Checked)
                StopToolStripMenuItem.PerformClick();
        }

        private void OpenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog open_file = new()
            {
                AddExtension = true,
                DefaultExt = ".bin",
                Filter = "BIN File (*.bin)|*.bin",
                FilterIndex = 0
            };

            var save_result = open_file.ShowDialog();

            if (save_result == DialogResult.OK)
            {
                FileInfo file = new(open_file.FileName);

                Adv_View View_Dialog = new(file);

                View_Dialog.Show();
            }
        }

        private void SaveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Logger.Timeline.Count <= 0)
            {
                MessageBox.Show("No data to save.");
                return;
            }

            SaveFileDialog save_file = new()
            {
                AddExtension = true,
                DefaultExt = $".{Export_File_Type.bin}",
                Filter = $"BIN File (*.{Export_File_Type.bin})|*.{Export_File_Type.bin}",
                FilterIndex = 0
            };

            var save_result = save_file.ShowDialog();

            if (save_result == DialogResult.OK)
            {
                using Adv_Export export = new(Logger, save_file, Export_File_Type.bin);
                var result = export.ShowDialog();
            }
        }

        private void RestartToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!LogToolStripMenuItem.Checked)
            {
                Log_Form.Hide();
            }
            else
            {
                Log_Form.Show();
            }
        }

        private void StartRecordingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Data_Error_Detected)
            {
                MessageBox.Show("Data error found. Please reset the device.");
                return;
            }

            if (Data_Logger is not null && (Data_Logger.GetDllStatus() == DllStatus.StatusNoInput || Data_Logger.GetDllStatus() == DllStatus.StatusDataStop))
            {
                Disable_Emulation();
                Write_Logs("Initiate Data Logger", Log_Form);
                Clear_Data();
                //ResetScaleToolStripMenuItem.PerformClick();
                Update_UI();
                Init_Chart(Chrt_data_logger_combine, Config.Sampling_Rate, 10);
                Chart_Refresher.Interval = Config.Refresh_Rate;
                Buffer_Pool.Interval = Config.Buffer_Rate;
                Buffer_Index = 0;
                Buffer_Index = 0;
                Sbpi_Buffer_Index = 0;
                Calc_Index = 0;
                Sbp_Avg = 0;
                Sbp_Calc_Start_Index = 0;
                Start_Sbp_Index_Calc = false;
                //Sbpi_Index = 0;

                Btn_sbp_calc_start.BackColor = Color.Transparent;
                Btn_sbp_calc_start.ForeColor = Color.Black;
                Lbl_start_time.Text = "Start Time : 00:00:00.000";
                Lbl_end_time.Text = "End Time : 00:00:00.000";
                Lbl_sample_count.Text = "Sample Count : 0";
                Lbl_avg.Text = "Avg : 0";

                lock (API_Start_Lock)
                {
                    using Adv_loading loading = new(Data_Logger.StartToInputWaveData);
                    var result = loading.ShowDialog();
                    Chart_Refresher.Enabled = loading.Result;
                }

                HideAllMarkerToolStripMenuItem.PerformClick();
                HideAllLabelToolStripMenuItem.PerformClick();

                if (Chart_Refresher.Enabled)
                {
                    Buffer_Pool.Enabled = true;
                    Data_Dumper.Enabled = true;
                    Write_Logs("Data Logger is recording", Log_Form);
                    Write_Logs($"Device Status: {Data_Logger.GetDllStatus()}", Log_Form);
                }
                else
                {
                    Write_Logs("Device not found or has error", Log_Form);
                    Write_Logs($"Device Status: {Data_Logger.GetDllStatus()}", Log_Form);
                    MessageBox.Show("Data Logger did not respond.");
                }
            }
            else if ((Data_Logger is not null && Data_Logger.GetDllStatus() == DllStatus.StatusDataInput) || Chart_Refresher.Enabled)
            {
                StartRecordingToolStripMenuItem.Checked = true;
                Write_Logs("Data Logger is already recording", Log_Form);
            }
            else
            {
                Chart_Refresher.Enabled = false;
                Buffer_Pool.Enabled = false;
                StartRecordingToolStripMenuItem.Checked = false;
                Write_Logs("Failed to initialize Data Logger", Log_Form);
                Write_Logs($"Device Status: {Data_Logger?.GetDllStatus()}", Log_Form);
                MessageBox.Show("Data Logger did not respond.");
            }
        }

        private async void StopToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Data_Logger.GetDllStatus() != DllStatus.StatusDataInput)
            {
                Write_Logs("Data Logger has not yet started", Log_Form);
                MessageBox.Show("Data Logger has not yet started.");
                return;
            }

            var confirmation = MessageBox.Show("Are you sure you want to stop?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmation == DialogResult.Yes)
            {
                bool success = false;

                if (Data_Error_Detected)
                {
                    Chart_Refresher.Enabled = false;
                    Buffer_Pool.Enabled = false;
                    Data_Dumper.Enabled = false;
                    StartRecordingToolStripMenuItem.Checked = false;
                    MessageBox.Show("Data error found. Please reset the device.");
                    return;
                }

                Write_Logs("Requesting stop recording", Log_Form);

                lock (API_Stop_Lock)
                {
                    Start_Sbp_Index_Calc = false;

                    using Adv_loading loading = new(Data_Logger.StopToInputWaveData, 0);
                    var result = loading.ShowDialog();
                    success = loading.Result;
                }

                if (success)
                {
                    await Task.Run(() =>
                    {
                        Data_Dumper_Tick(null, EventArgs.Empty);
                    });

                    if (Config.Auto_Backup)
                    {
                        string tmp_bin = $@"{Global_Variables.Data_Folder}\tmp.bin";

                        if (File.Exists(tmp_bin))
                        {
                            string name = $@"{DateTime.Now:MM-dd-yyyy-HH-mm-ss}.bin";
                            string filename = Path.Combine(Config.Backup_Location, name);

                            bool busy = true;

                            await Task.Run(() =>
                            {
                                while (busy)
                                {
                                    try
                                    {
                                        File.Copy(tmp_bin, filename, true);
                                        busy = false;
                                    }
                                    catch (IOException)
                                    {
                                        busy = true;
                                    }
                                }
                            });
                        }
                    }

                    MessageBox.Show("Data Logger has stopped recording.");
                }
                else
                {
                    MessageBox.Show("Data Logger did not respond.");
                }

                Write_Logs($"Device Status: {Data_Logger.GetDllStatus()}", Log_Form);

                Chart_Refresher.Enabled = false;
                Buffer_Pool.Enabled = false;
                Data_Dumper.Enabled = false;
                StartRecordingToolStripMenuItem.Checked = false;

                Thread.Sleep(100);
            }
        }

        private void RunEmulationToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            ToolStripMenuItem? menu = sender as ToolStripMenuItem;

            if (menu is not null)
            {
                if (StartRecordingToolStripMenuItem.Checked)
                {
                    MessageBox.Show("Data Logger is recording.");
                    Write_Logs("Cannot start emulation. Data Logger is recording", Log_Form);
                    menu.Checked = false;
                    return;
                }

                if (menu.Checked)
                {
                    var confirmation = MessageBox.Show("Current data will be erased. Continue?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (confirmation == DialogResult.Yes)
                    {
                        Clear_Data(); //Emulation has 50ms interval therefore fs = 1 / (50 / 1000) : 20 samples per second.
                        Update_UI();
                        Emulation.Enabled = true;
                        Chart_Refresher.Enabled = true;
                        Write_Logs("Emulation stared", Log_Form);
                    }
                    else
                    {
                        menu.Checked = false;
                    }
                }
                else
                {
                    Disable_Emulation();
                    Update_UI();
                }
            }
        }

        private void AutoScaleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AxisLimits axis_limit = Chrt_data_logger_combine.Plot.Axes.GetLimits();

            if (Tab_container.SelectedTab == Tab_combine)
            {
                double x_edge = Convert_To_OAdate(Buffer_Index);
                double x_min = DateTime.FromOADate(axis_limit.XRange.Min).TimeOfDay.TotalSeconds * Config.Sampling_Rate;
                double x_max = DateTime.FromOADate(axis_limit.XRange.Max).TimeOfDay.TotalSeconds * Config.Sampling_Rate;
                double x_span = x_max < Buffer_Index ? x_max : Buffer_Index;
                double y_minor_tick = 0;
                double[] viewport1 = Channel1.Take((int)x_span).Skip((int)x_min).ToArray();
                double[] viewport2 = Channel2.Take((int)x_span).Skip((int)x_min).ToArray();
                double[] viewport3 = Channel3.Take((int)x_span).Skip((int)x_min).ToArray();
                double[] viewport4 = Channel4.Take((int)x_span).Skip((int)x_min).ToArray();
                double[] viewport5 = Channel5.Take((int)x_span).Skip((int)x_min).ToArray();
                double[] viewport6 = Channel6.Take((int)x_span).Skip((int)x_min).ToArray();

                List<double> tmp_viewport = new();
                List<IPlottable> plots = Chrt_data_logger_combine.Plot.PlottableList;

                foreach (var plot in plots)
                {
                    Type type = plot.GetType();

                    if (type == typeof(Scatter))
                    {
                        Scatter scatter = (Scatter)plot;

                        var coordinates = scatter.Data.GetScatterPoints();

                        foreach (Coordinates coordinate in coordinates)
                        {
                            if (coordinate.X >= axis_limit.XRange.Min && coordinate.X <= axis_limit.XRange.Max)
                            {
                                tmp_viewport.Add(coordinate.Y);
                            }
                        }
                    }
                }

                double[] viewport7 = tmp_viewport.ToArray();

                if (viewport1.Length > 1)
                {
                    y_minor_tick = Math.Abs((viewport1.Max() - viewport1.Min()) / 5);
                    Chrt_data_logger_combine.Plot.Axes.SetLimitsY(bottom: viewport1.Min() - y_minor_tick, top: viewport1.Max() + y_minor_tick, yAxis: Channel1_Plot.Axes.YAxis);
                }

                if (viewport2.Length > 1)
                {
                    y_minor_tick = Math.Abs((viewport2.Max() - viewport2.Min()) / 5);
                    Chrt_data_logger_combine.Plot.Axes.SetLimitsY(bottom: viewport2.Min() - y_minor_tick, top: viewport2.Max() + y_minor_tick, yAxis: Channel2_Plot.Axes.YAxis);
                }

                if (viewport3.Length > 1)
                {
                    y_minor_tick = Math.Abs((viewport3.Max() - viewport3.Min()) / 5);
                    Chrt_data_logger_combine.Plot.Axes.SetLimitsY(bottom: viewport3.Min() - y_minor_tick, top: viewport3.Max() + y_minor_tick, yAxis: Channel3_Plot.Axes.YAxis);
                }

                if (viewport4.Length > 1)
                {
                    y_minor_tick = Math.Abs((viewport4.Max() - viewport4.Min()) / 5);
                    Chrt_data_logger_combine.Plot.Axes.SetLimitsY(bottom: viewport4.Min() - y_minor_tick, top: viewport4.Max() + y_minor_tick, yAxis: Channel4_Plot.Axes.YAxis);
                }

                if (viewport5.Length > 1)
                {
                    y_minor_tick = Math.Abs((viewport5.Max() - viewport5.Min()) / 5);
                    Chrt_data_logger_combine.Plot.Axes.SetLimitsY(bottom: viewport5.Min() - y_minor_tick, top: viewport5.Max() + y_minor_tick, yAxis: Channel5_Plot.Axes.YAxis);
                }

                if (viewport6.Length > 1)
                {
                    y_minor_tick = Math.Abs((viewport6.Max() - viewport6.Min()) / 5);
                    Chrt_data_logger_combine.Plot.Axes.SetLimitsY(bottom: viewport6.Min() - y_minor_tick, top: viewport6.Max() + y_minor_tick, yAxis: Channel6_Plot.Axes.YAxis);
                }

                if (viewport7.Length > 1)
                {
                    Chrt_data_logger_combine.Plot.Axes.SetLimitsY(bottom: Config.Vs7_Property.Y1 - 0.3, top: viewport7.Max() + 0.3, yAxis: Channel7_Plot.Axes.YAxis);
                }
                else
                {
                    Chrt_data_logger_combine.Plot.Axes.SetLimitsY(bottom: Config.Vs7_Property.Y1 - 0.3, top: Config.Vs7_Property.Y2 + 0.3, yAxis: Channel7_Plot.Axes.YAxis);
                }

                if (!StartRecordingToolStripMenuItem.Checked)
                {
                    if (Buffer_Index > 0)
                    {
                        if (axis_limit.XRange.Max > x_edge && axis_limit.XRange.Min > x_edge)
                        {
                            Chrt_data_logger_combine.Plot.Axes.SetLimitsX(left: Convert_To_OAdate(0), right: Convert_To_OAdate(Buffer_Index));
                        }
                    }
                }

                Chrt_data_logger_combine.Refresh();
            }
            else
            {
                if (!StartRecordingToolStripMenuItem.Checked)
                {
                    if (Buffer_Index > 0)
                    {
                        double x_edge = Convert_To_OAdate(Buffer_Index);

                        if (Config.Channel1_Enable)
                        {
                            if (Config.Channel1_Visible)
                            {
                                var chart = Chrt_channel1;
                                var xy_axis_limits = chart.Plot.Axes.GetLimits();

                                if (xy_axis_limits.XRange.Max > x_edge && xy_axis_limits.XRange.Min > x_edge)
                                {
                                    chart.Plot.Axes.SetLimitsX(left: Convert_To_OAdate(0), right: x_edge);
                                    chart.Refresh();
                                    return;
                                }
                            }
                        }

                        if (Config.Channel2_Enable)
                        {
                            if (Config.Channel2_Visible)
                            {
                                var chart = Chrt_channel2;
                                var xy_axis_limits = chart.Plot.Axes.GetLimits();

                                if (xy_axis_limits.XRange.Max > x_edge && xy_axis_limits.XRange.Min > x_edge)
                                {
                                    chart.Plot.Axes.SetLimitsX(left: Convert_To_OAdate(0), right: x_edge);
                                    chart.Refresh();
                                    return;
                                }
                            }
                        }

                        if (Config.Channel3_Enable)
                        {
                            if (Config.Channel3_Visible)
                            {
                                var chart = Chrt_channel3;
                                var xy_axis_limits = chart.Plot.Axes.GetLimits();

                                if (xy_axis_limits.XRange.Max > x_edge && xy_axis_limits.XRange.Min > x_edge)
                                {
                                    chart.Plot.Axes.SetLimitsX(left: Convert_To_OAdate(0), right: x_edge);
                                    chart.Refresh();
                                    return;
                                }
                            }
                        }

                        if (Config.Channel4_Enable)
                        {
                            if (Config.Channel4_Visible)
                            {
                                var chart = Chrt_channel4;
                                var xy_axis_limits = chart.Plot.Axes.GetLimits();

                                if (xy_axis_limits.XRange.Max > x_edge && xy_axis_limits.XRange.Min > x_edge)
                                {
                                    chart.Plot.Axes.SetLimitsX(left: Convert_To_OAdate(0), right: x_edge);
                                    chart.Refresh();
                                    return;
                                }
                            }
                        }

                        if (Config.Channel5_Enable)
                        {
                            if (Config.Channel5_Visible)
                            {
                                var chart = Chrt_channel5;
                                var xy_axis_limits = chart.Plot.Axes.GetLimits();

                                if (xy_axis_limits.XRange.Max > x_edge && xy_axis_limits.XRange.Min > x_edge)
                                {
                                    chart.Plot.Axes.SetLimitsX(left: Convert_To_OAdate(0), right: x_edge);
                                    chart.Refresh();
                                    return;
                                }
                            }
                        }

                        if (Config.Channel6_Enable)
                        {
                            if (Config.Channel6_Visible)
                            {
                                var chart = Chrt_channel6;
                                var xy_axis_limits = chart.Plot.Axes.GetLimits();

                                if (xy_axis_limits.XRange.Max > x_edge && xy_axis_limits.XRange.Min > x_edge)
                                {
                                    chart.Plot.Axes.SetLimitsX(left: Convert_To_OAdate(0), right: x_edge);
                                    chart.Refresh();
                                    return;
                                }
                            }
                        }

                        if (Config.Channel_SBP_Index_Enable)
                        {
                            if (Config.Channel_SBP_Index_Visible)
                            {
                                var chart = Chrt_channel7;
                                var xy_axis_limits = chart.Plot.Axes.GetLimits();

                                if (xy_axis_limits.XRange.Max > x_edge && xy_axis_limits.XRange.Min > x_edge)
                                {
                                    chart.Plot.Axes.SetLimitsX(left: Convert_To_OAdate(0), right: x_edge);
                                    chart.Refresh();
                                    return;
                                }
                            }
                        }
                    }
                }

                Btn_scale1.PerformClick();
                Btn_scale2.PerformClick();
                Btn_scale3.PerformClick();
                Btn_scale4.PerformClick();
                Btn_scale5.PerformClick();
                Btn_scale6.PerformClick();
                Btn_scale7.PerformClick();
            }
        }

        private void ResetScaleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Tab_container.SelectedTab == Tab_combine)
            {
                Chrt_data_logger_combine.Plot.Axes.AutoScaleY();
                Chrt_data_logger_combine.Refresh();
            }
            else
            {
                Chrt_channel1.Plot.Axes.AutoScaleY();
                Chrt_channel2.Plot.Axes.AutoScaleY();
                Chrt_channel3.Plot.Axes.AutoScaleY();
                Chrt_channel4.Plot.Axes.AutoScaleY();
                Chrt_channel5.Plot.Axes.AutoScaleY();
                Chrt_channel6.Plot.Axes.AutoScaleY();
                Chrt_channel7.Plot.Axes.AutoScaleY();

                Chrt_channel1.Refresh();
                Chrt_channel2.Refresh();
                Chrt_channel3.Refresh();
                Chrt_channel4.Refresh();
                Chrt_channel5.Refresh();
                Chrt_channel6.Refresh();
                Chrt_channel7.Refresh();
            }
        }

        private void StreamBufferToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!StartRecordingToolStripMenuItem.Checked)
            {
                var result = Show_Configuration(Data_Logger, Config);

                if (result.Item2)
                {
                    Config = result.Item1;
                    Logger.Sbp_Index_Masking_Property = result.Item1.Vs7_Property;
                }

                Update_UI();
            }
            else
            {
                MessageBox.Show("Data Logger is recording.");
                Write_Logs($"Cannot open configuration because Data Logger is recording", Log_Form);
            }
        }

        private void DataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!StartRecordingToolStripMenuItem.Checked)
            {
                var result = Show_Configuration(Data_Logger, Config, 1);

                if (result.Item2)
                {
                    Config = result.Item1;
                    Logger.Sbp_Index_Masking_Property = result.Item1.Vs7_Property;
                }

                Update_UI();
            }
            else
            {
                MessageBox.Show("Data Logger is recording.");
                Write_Logs($"Cannot open configuration because Data Logger is recording", Log_Form);
            }
        }

        private void CalculationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!StartRecordingToolStripMenuItem.Checked)
            {
                var result = Show_Configuration(Data_Logger, Config, 3);

                if (result.Item2)
                {
                    Config = result.Item1;
                    Logger.Sbp_Index_Masking_Property = result.Item1.Vs7_Property;
                }

                Update_UI();
            }
            else
            {
                MessageBox.Show("Data Logger is recording.");
                Write_Logs($"Cannot open configuration because Data Logger is recording", Log_Form);
            }
        }

        private void ToCSVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Logger.Timeline.Count <= 0)
            {
                MessageBox.Show("No data to save.");
                return;
            }

            SaveFileDialog save_file = new()
            {
                AddExtension = true,
                DefaultExt = $".{Export_File_Type.csv}",
                Filter = $"CSV (Comma Separated Values) File (*.{Export_File_Type.csv})|*.{Export_File_Type.csv}",
                FilterIndex = 0
            };

            var save_result = save_file.ShowDialog();

            if (save_result == DialogResult.OK)
            {
                using Adv_Export export = new(Logger, save_file, Export_File_Type.csv);
                var result = export.ShowDialog();
            }
        }

        private void ToLabChartTextToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Logger.Timeline.Count <= 0)
            {
                MessageBox.Show("No data to save.");
                return;
            }

            SaveFileDialog save_file = new()
            {
                AddExtension = true,
                DefaultExt = $".{Export_File_Type.txt}",
                Filter = $"LabChart Text File (*.{Export_File_Type.txt})|*.{Export_File_Type.txt}",
                FilterIndex = 0
            };

            var save_result = save_file.ShowDialog();

            if (save_result == DialogResult.OK)
            {
                using Adv_Export export = new(Logger, save_file, Export_File_Type.txt);
                var result = export.ShowDialog();
            }
        }

        private void BINToCSVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog open_file = new()
            {
                AddExtension = true,
                DefaultExt = ".bin",
                Filter = "BIN File (*.bin)|*.bin",
                FilterIndex = 0
            };

            var open_result = open_file.ShowDialog();

            if (open_result == DialogResult.OK)
            {
                FileInfo file = new(open_file.FileName);

                Data_Logger_Output output_data = Get_Bin(file);

                SaveFileDialog save_file = new()
                {
                    AddExtension = true,
                    DefaultExt = $".{Export_File_Type.csv}",
                    Filter = $"CSV (Comma Separated Values) File (*.{Export_File_Type.csv})|*.{Export_File_Type.csv}",
                    FilterIndex = 0
                };

                var save_result = save_file.ShowDialog();

                if (save_result == DialogResult.OK)
                {
                    using Adv_Export export = new(output_data, save_file, Export_File_Type.csv);
                    var result = export.ShowDialog();
                }
            }
        }

        private void BINToLabChartTextToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog open_file = new()
            {
                AddExtension = true,
                DefaultExt = ".bin",
                Filter = "BIN File (*.bin)|*.bin",
                FilterIndex = 0
            };

            var open_result = open_file.ShowDialog();

            if (open_result == DialogResult.OK)
            {
                FileInfo file = new(open_file.FileName);

                Data_Logger_Output output_data = Get_Bin(file);

                SaveFileDialog save_file = new()
                {
                    AddExtension = true,
                    DefaultExt = $".{Export_File_Type.txt}",
                    Filter = $"LabChart Text File (*.{Export_File_Type.txt})|*.{Export_File_Type.txt}",
                    FilterIndex = 0
                };

                var save_result = save_file.ShowDialog();

                if (save_result == DialogResult.OK)
                {
                    using Adv_Export export = new(output_data, save_file, Export_File_Type.txt);
                    var result = export.ShowDialog();
                }
            }
        }

        private void ClearDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var confirmation = MessageBox.Show("Are you sure you want to clear the data?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmation == DialogResult.Yes)
            {
                Clear_Data();
                Update_UI();
            }
        }

        private void ChannelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!StartRecordingToolStripMenuItem.Checked)
            {
                var result = Show_Configuration(Data_Logger, Config, 2);

                if (result.Item2)
                {
                    Config = result.Item1;
                    Logger.Sbp_Index_Masking_Property = result.Item1.Vs7_Property;
                }

                Update_UI();
            }
            else
            {
                MessageBox.Show("Data Logger is recording.");
                Write_Logs($"Cannot open configuration because Data Logger is recording", Log_Form);
            }
        }

        private void ShowCh1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;
            Show_Channel(menu, Config, "Channel1_Enable", "Channel1_Visible");
            Update_Config(Config);
            Update_UI();
        }

        private void ShowCh2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;
            Show_Channel(menu, Config, "Channel2_Enable", "Channel2_Visible");
            Update_Config(Config);
            Update_UI();
        }

        private void ShowCh3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;
            Show_Channel(menu, Config, "Channel3_Enable", "Channel3_Visible");
            Update_Config(Config);
            Update_UI();
        }

        private void ShowCh4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;
            Show_Channel(menu, Config, "Channel4_Enable", "Channel4_Visible");
            Update_Config(Config);
            Update_UI();
        }

        private void ShowCh5ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;
            Show_Channel(menu, Config, "Channel5_Enable", "Channel5_Visible");
            Update_Config(Config);
            Update_UI();
        }

        private void ShowCh6ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;
            Show_Channel(menu, Config, "Channel6_Enable", "Channel6_Visible");
            Update_Config(Config);
            Update_UI();
        }

        private void ShowCh7ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;
            Show_Channel(menu, Config, "Channel_SBP_Index_Enable", "Channel_SBP_Index_Visible");
            Update_Config(Config);
            Update_UI();
        }

        private void ResetDeviceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Data_Logger.ResetDll();
        }

        private void Tab_container_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Tab_container.SelectedTab == Tab_combine)
            {
                if (Last_Selected_Channel is not null)
                {
                    Last_Selected_Channel.Checked = true;
                }
            }

            Update_UI();
        }

        private void Rad_channel1_combine_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            Select_Channel(radio, Channel1_Plot.Axes.YAxis);
            Update_UI();
        }

        private void Rad_channel2_combine_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            Select_Channel(radio, Channel2_Plot.Axes.YAxis);
            Update_UI();
        }

        private void Rad_channel3_combine_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            Select_Channel(radio, Channel3_Plot.Axes.YAxis);
            Update_UI();
        }

        private void Rad_channel4_combine_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            Select_Channel(radio, Channel4_Plot.Axes.YAxis);
            Update_UI();
        }

        private void Rad_channel5_combine_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            Select_Channel(radio, Channel5_Plot.Axes.YAxis);
            Update_UI();
        }

        private void Rad_channel6_combine_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            Select_Channel(radio, Channel6_Plot.Axes.YAxis);
            Update_UI();
        }

        private void Rad_SBP_Index_combine_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            Select_Channel(radio, Channel7_Plot.Axes.YAxis);
            Update_UI();
        }

        private void Lbl_color1_combine_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Show_Color_Dialog(label);
            Config.Channel1_Color = label.BackColor;
            Update_Config(Config);
            Update_UI();
        }

        private void Lbl_color2_combine_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Show_Color_Dialog(label);
            Config.Channel2_Color = label.BackColor;
            Update_Config(Config);
            Update_UI();
        }

        private void Lbl_color3_combine_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Show_Color_Dialog(label);
            Config.Channel3_Color = label.BackColor;
            Update_Config(Config);
            Update_UI();
        }

        private void Lbl_color4_combine_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Show_Color_Dialog(label);
            Config.Channel4_Color = label.BackColor;
            Update_Config(Config);
            Update_UI();
        }

        private void Lbl_color5_combine_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Show_Color_Dialog(label);
            Config.Channel5_Color = label.BackColor;
            Update_Config(Config);
            Update_UI();
        }

        private void Lbl_color6_combine_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Show_Color_Dialog(label);
            Config.Channel6_Color = label.BackColor;
            Update_Config(Config);
            Update_UI();
        }

        private void Lbl_color_SBP_Index_combine_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Show_Color_Dialog(label);
            Config.Channel_SBP_Index_Color = label.BackColor;
            Update_Config(Config);
            Update_UI();
        }

        private void Btn_stretch_combine_Click(object sender, EventArgs e)
        {
            AxisLimits axis_limit = Chrt_data_logger_combine.Plot.Axes.GetLimits();
            double x_ticks = axis_limit.XRange.Span / 8;
            double x_final_min = axis_limit.XRange.Min + x_ticks;
            double x_final_max = axis_limit.XRange.Max - x_ticks;
            double x_edge = Convert_To_OAdate(Buffer_Index);

            if (x_final_max > x_final_min)
            {
                Chrt_data_logger_combine.Plot.Axes.SetLimitsX(left: x_final_min, right: x_final_max);
            }

            if (x_final_min > x_edge)
            {
                axis_limit = Chrt_data_logger_combine.Plot.Axes.GetLimits();
                Chrt_data_logger_combine.Plot.Axes.SetLimitsX(left: x_edge - axis_limit.XRange.Span, right: x_edge);
            }

            Chrt_data_logger_combine.Refresh();
        }

        private void Btn_compress_combine_Click(object sender, EventArgs e)
        {
            AxisLimits axis_limit = Chrt_data_logger_combine.Plot.Axes.GetLimits();
            double x_ticks = axis_limit.XRange.Span / 8;
            double x_final_min = axis_limit.XRange.Min - x_ticks;
            double x_final_max = axis_limit.XRange.Max + x_ticks;
            double x_edge = Convert_To_OAdate(Buffer_Index);

            if (x_final_max > x_final_min)
            {
                Chrt_data_logger_combine.Plot.Axes.SetLimitsX(left: x_final_min, right: x_final_max);
            }

            if (x_final_min > x_edge)
            {
                axis_limit = Chrt_data_logger_combine.Plot.Axes.GetLimits();
                Chrt_data_logger_combine.Plot.Axes.SetLimitsX(left: x_edge - axis_limit.XRange.Span, right: x_edge);
            }

            Chrt_data_logger_combine.Refresh();
        }

        private void Btn_zoom_in_combine_Click(object? sender, EventArgs e)
        {
            AxisLimits axis_limit = Chrt_data_logger_combine.Plot.Axes.GetLimits(Chrt_data_logger_combine.Plot.Axes.Bottom, Last_Selected_Axis);
            double y_ticks = axis_limit.YRange.Span / 6;

            Chrt_data_logger_combine.Plot.Axes.SetLimitsY(bottom: axis_limit.YRange.Min + y_ticks, top: axis_limit.YRange.Max - y_ticks, Last_Selected_Axis);
            Chrt_data_logger_combine.Refresh();
        }

        private void Btn_zoom_out_combine_Click(object sender, EventArgs e)
        {
            AxisLimits axis_limit = Chrt_data_logger_combine.Plot.Axes.GetLimits(Chrt_data_logger_combine.Plot.Axes.Bottom, Last_Selected_Axis);
            double y_ticks = axis_limit.YRange.Span / 6;

            Chrt_data_logger_combine.Plot.Axes.SetLimitsY(bottom: axis_limit.YRange.Min - y_ticks, top: axis_limit.YRange.Max + y_ticks, Last_Selected_Axis);
            Chrt_data_logger_combine.Refresh();
        }

        private void Btn_move_up_combine_Click(object sender, EventArgs e)
        {
            AxisLimits axis_limit = Chrt_data_logger_combine.Plot.Axes.GetLimits(Chrt_data_logger_combine.Plot.Axes.Bottom, Last_Selected_Axis);
            double y_ticks = axis_limit.YRange.Span / Last_Selected_Axis.TickGenerator.Ticks.Length;

            Chrt_data_logger_combine.Plot.Axes.SetLimitsY(bottom: axis_limit.YRange.Min - y_ticks, top: axis_limit.YRange.Max - y_ticks, Last_Selected_Axis);
            Chrt_data_logger_combine.Refresh();
        }

        private void Btn_move_down_combine_Click(object sender, EventArgs e)
        {
            AxisLimits axis_limit = Chrt_data_logger_combine.Plot.Axes.GetLimits(Chrt_data_logger_combine.Plot.Axes.Bottom, Last_Selected_Axis);
            double y_ticks = axis_limit.YRange.Span / Last_Selected_Axis.TickGenerator.Ticks.Length;

            Chrt_data_logger_combine.Plot.Axes.SetLimitsY(bottom: axis_limit.YRange.Min + y_ticks, top: axis_limit.YRange.Max + y_ticks, Last_Selected_Axis);
            Chrt_data_logger_combine.Refresh();
        }

        private void Btn_combine_scale_combine_Click(object sender, EventArgs e)
        {
            if (Buffer_Index > 0)
            {
                AxisLimits axis_limit = Chrt_data_logger_combine.Plot.Axes.GetLimits();
                int sampling_rate = Rad_SBP_Index_combine.Checked ? 1 : Config.Sampling_Rate;
                int minor_tick = Rad_SBP_Index_combine.Checked ? 1 : 5;
                double x_edge = Convert_To_OAdate(Buffer_Index);
                double x_min = DateTime.FromOADate(axis_limit.XRange.Min).TimeOfDay.TotalSeconds * sampling_rate;
                double x_max = DateTime.FromOADate(axis_limit.XRange.Max).TimeOfDay.TotalSeconds * sampling_rate;
                double x_span = x_max < Buffer_Index ? x_max : Buffer_Index;
                double y_min = 0;
                double y_max = 0;
                double[] viewport = Array.Empty<double>();

                if (StartRecordingToolStripMenuItem.Checked || RunEmulationToolStripMenuItem.Checked)
                {
                    Chrt_data_logger_combine.Plot.Axes.SetLimitsX(left: x_edge - axis_limit.XRange.Span, right: x_edge);
                }
                else
                {
                    Chrt_data_logger_combine.Plot.Axes.SetLimitsX(left: axis_limit.XRange.Min, right: axis_limit.XRange.Max);
                }

                if (Rad_channel1_combine.Checked)
                {
                    viewport = Channel1.Take((int)x_span).Skip((int)x_min).ToArray();

                    y_min = viewport.Min();
                    y_max = viewport.Max();
                }
                else if (Rad_channel2_combine.Checked)
                {
                    viewport = Channel2.Take((int)x_span).Skip((int)x_min).ToArray();

                    y_min = viewport.Min();
                    y_max = viewport.Max();
                }
                else if (Rad_channel3_combine.Checked)
                {
                    viewport = Channel3.Take((int)x_span).Skip((int)x_min).ToArray();

                    y_min = viewport.Min();
                    y_max = viewport.Max();
                }
                else if (Rad_channel4_combine.Checked)
                {
                    viewport = Channel4.Take((int)x_span).Skip((int)x_min).ToArray();

                    y_min = viewport.Min();
                    y_max = viewport.Max();
                }
                else if (Rad_channel5_combine.Checked)
                {
                    viewport = Channel5.Take((int)x_span).Skip((int)x_min).ToArray();

                    y_min = viewport.Min();
                    y_max = viewport.Max();
                }
                else if (Rad_channel6_combine.Checked)
                {
                    viewport = Channel6.Take((int)x_span).Skip((int)x_min).ToArray();

                    y_min = viewport.Min();
                    y_max = viewport.Max();
                }
                else if (Rad_SBP_Index_combine.Checked)
                {
                    List<double> tmp_viewport = new();
                    y_min = Config.Vs7_Property.Y1;

                    List<IPlottable> plots = Chrt_data_logger_combine.Plot.PlottableList;

                    foreach (var plot in plots)
                    {
                        Type type = plot.GetType();

                        if (type == typeof(Scatter))
                        {
                            Scatter scatter = (Scatter)plot;

                            var coordinates = scatter.Data.GetScatterPoints();

                            foreach (Coordinates coordinate in coordinates)
                            {
                                if (coordinate.X >= axis_limit.XRange.Min && coordinate.X <= axis_limit.XRange.Max)
                                {
                                    tmp_viewport.Add(coordinate.Y);
                                }
                            }
                        }
                    }

                    viewport = tmp_viewport.ToArray();

                    if (viewport.Length > 0)
                    {
                        y_max = viewport.Max();
                    }
                }

                if (viewport.Length > 0)
                {
                    Chrt_data_logger_combine.Plot.Axes.SetLimitsY(bottom: y_min, top: y_max, yAxis: Last_Selected_Axis);

                    AxisLimits new_axis_limit = Chrt_data_logger_combine.Plot.Axes.GetLimits(Chrt_data_logger_combine.Plot.Axes.Bottom, Last_Selected_Axis);
                    double y_minor_tick = Math.Abs((new_axis_limit.YRange.Max - new_axis_limit.YRange.Min) / minor_tick);

                    if (Rad_SBP_Index_combine.Checked)
                    {
                        y_minor_tick = 0.3;

                        if (y_max < Config.Vs7_Property.Y2)
                        {
                            y_max = Config.Vs7_Property.Y1;
                        }
                    }

                    Chrt_data_logger_combine.Plot.Axes.SetLimitsY(bottom: y_min - y_minor_tick, top: y_max + y_minor_tick, Last_Selected_Axis);
                }

                Chrt_data_logger_combine.Refresh();

                return;
            }
        }

        private void Lbl_color1_separate_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Show_Color_Dialog(label);
            Config.Channel1_Color = label.BackColor;
            Update_Config(Config);
            Update_UI();
        }

        private void Lbl_color2_separate_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Show_Color_Dialog(label);
            Config.Channel2_Color = label.BackColor;
            Update_Config(Config);
            Update_UI();
        }

        private void Lbl_color3_separate_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Show_Color_Dialog(label);
            Config.Channel3_Color = label.BackColor;
            Update_Config(Config);
            Update_UI();
        }

        private void Lbl_color4_separate_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Show_Color_Dialog(label);
            Config.Channel4_Color = label.BackColor;
            Update_Config(Config);
            Update_UI();
        }

        private void Lbl_color5_separate_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Show_Color_Dialog(label);
            Config.Channel5_Color = label.BackColor;
            Update_Config(Config);
            Update_UI();
        }

        private void Lbl_color6_separate_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Show_Color_Dialog(label);
            Config.Channel6_Color = label.BackColor;
            Update_Config(Config);
            Update_UI();
        }

        private void Lbl_color7_separate_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Show_Color_Dialog(label);
            Config.Channel_SBP_Index_Color = label.BackColor;
            Update_Config(Config);
            Update_UI();
        }

        private void Btn_zoom_in1_Click(object? sender, EventArgs e)
        {
            Zoom_Chart(true, Chrt_channel1);
        }

        private void Btn_zoom_out1_Click(object sender, EventArgs e)
        {
            Zoom_Chart(false, Chrt_channel1);
        }

        private void Btn_move_up1_Click(object sender, EventArgs e)
        {
            Move_Chart(true, Chrt_channel1);
        }

        private void Btn_move_down1_Click(object sender, EventArgs e)
        {
            Move_Chart(false, Chrt_channel1);
        }

        private void Btn_scale1_Click(object sender, EventArgs e)
        {
            if (StartRecordingToolStripMenuItem.Checked)
            {
                Scale_Chart(Chrt_channel1, StartRecordingToolStripMenuItem, RunEmulationToolStripMenuItem, Config.Sampling_Rate, Channel1);
            }
            else
            {
                Scale_Chart(Chrt_channel1, StartRecordingToolStripMenuItem, RunEmulationToolStripMenuItem, Config.Sampling_Rate, Channel1);
            }
        }

        private void Btn_zoom_in2_Click(object sender, EventArgs e)
        {
            Zoom_Chart(true, Chrt_channel2);
        }

        private void Btn_zoom_out2_Click(object sender, EventArgs e)
        {
            Zoom_Chart(false, Chrt_channel2);
        }

        private void Btn_move_up2_Click(object sender, EventArgs e)
        {
            Move_Chart(true, Chrt_channel2);
        }

        private void Btn_move_down2_Click(object sender, EventArgs e)
        {
            Move_Chart(false, Chrt_channel2);
        }

        private void Btn_scale2_Click(object sender, EventArgs e)
        {
            if (StartRecordingToolStripMenuItem.Checked)
            {
                Scale_Chart(Chrt_channel2, StartRecordingToolStripMenuItem, RunEmulationToolStripMenuItem, Config.Sampling_Rate, Channel2);
            }
            else
            {
                Scale_Chart(Chrt_channel2, StartRecordingToolStripMenuItem, RunEmulationToolStripMenuItem, Config.Sampling_Rate, Channel2);
            }
        }

        private void Btn_zoom_in3_Click(object sender, EventArgs e)
        {
            Zoom_Chart(true, Chrt_channel3);
        }

        private void Btn_zoom_out3_Click(object sender, EventArgs e)
        {
            Zoom_Chart(false, Chrt_channel3);
        }

        private void Btn_move_up3_Click(object sender, EventArgs e)
        {
            Move_Chart(true, Chrt_channel3);
        }

        private void Btn_move_down3_Click(object sender, EventArgs e)
        {
            Move_Chart(false, Chrt_channel3);
        }

        private void Btn_scale3_Click(object sender, EventArgs e)
        {
            if (StartRecordingToolStripMenuItem.Checked)
            {
                Scale_Chart(Chrt_channel3, StartRecordingToolStripMenuItem, RunEmulationToolStripMenuItem, Config.Sampling_Rate, Channel3);
            }
            else
            {
                Scale_Chart(Chrt_channel3, StartRecordingToolStripMenuItem, RunEmulationToolStripMenuItem, Config.Sampling_Rate, Channel3);
            }
        }

        private void Btn_zoom_in4_Click(object sender, EventArgs e)
        {
            Zoom_Chart(true, Chrt_channel4);
        }

        private void Btn_zoom_out4_Click(object sender, EventArgs e)
        {
            Zoom_Chart(false, Chrt_channel4);
        }

        private void Btn_move_up4_Click(object sender, EventArgs e)
        {
            Move_Chart(true, Chrt_channel4);
        }

        private void Btn_move_down4_Click(object sender, EventArgs e)
        {
            Move_Chart(false, Chrt_channel4);
        }

        private void Btn_scale4_Click(object sender, EventArgs e)
        {
            if (StartRecordingToolStripMenuItem.Checked)
            {
                Scale_Chart(Chrt_channel4, StartRecordingToolStripMenuItem, RunEmulationToolStripMenuItem, Config.Sampling_Rate, Channel4);
            }
            else
            {
                Scale_Chart(Chrt_channel4, StartRecordingToolStripMenuItem, RunEmulationToolStripMenuItem, Config.Sampling_Rate, Channel4);
            }
        }

        private void Btn_zoom_in5_Click(object sender, EventArgs e)
        {
            Zoom_Chart(true, Chrt_channel5);
        }

        private void Btn_zoom_out5_Click(object sender, EventArgs e)
        {
            Zoom_Chart(false, Chrt_channel5);
        }

        private void Btn_move_up5_Click(object sender, EventArgs e)
        {
            Move_Chart(true, Chrt_channel5);
        }

        private void Btn_move_down5_Click(object sender, EventArgs e)
        {
            Move_Chart(false, Chrt_channel5);
        }

        private void Btn_scale5_Click(object sender, EventArgs e)
        {
            if (StartRecordingToolStripMenuItem.Checked)
            {
                Scale_Chart(Chrt_channel5, StartRecordingToolStripMenuItem, RunEmulationToolStripMenuItem, Config.Sampling_Rate, Channel5);
            }
            else
            {
                Scale_Chart(Chrt_channel5, StartRecordingToolStripMenuItem, RunEmulationToolStripMenuItem, Config.Sampling_Rate, Channel5);
            }
        }

        private void Btn_zoom_in6_Click(object sender, EventArgs e)
        {
            Zoom_Chart(true, Chrt_channel6);
        }

        private void Btn_zoom_out6_Click(object sender, EventArgs e)
        {
            Zoom_Chart(false, Chrt_channel6);
        }

        private void Btn_move_up6_Click(object sender, EventArgs e)
        {
            Move_Chart(true, Chrt_channel6);
        }

        private void Btn_move_down6_Click(object sender, EventArgs e)
        {
            Move_Chart(false, Chrt_channel6);
        }

        private void Btn_scale6_Click(object sender, EventArgs e)
        {
            if (StartRecordingToolStripMenuItem.Checked)
            {
                Scale_Chart(Chrt_channel6, StartRecordingToolStripMenuItem, RunEmulationToolStripMenuItem, Config.Sampling_Rate, Channel6);
            }
            else
            {
                Scale_Chart(Chrt_channel6, StartRecordingToolStripMenuItem, RunEmulationToolStripMenuItem, Config.Sampling_Rate, Channel6);
            }
        }

        private void Btn_zoom_in7_Click(object sender, EventArgs e)
        {
            Zoom_Chart(true, Chrt_channel7);
        }

        private void Btn_zoom_out7_Click(object sender, EventArgs e)
        {
            Zoom_Chart(false, Chrt_channel7);
        }

        private void Btn_move_up7_Click(object sender, EventArgs e)
        {
            Move_Chart(true, Chrt_channel7);
        }

        private void Btn_move_down7_Click(object sender, EventArgs e)
        {
            Move_Chart(false, Chrt_channel7);
        }

        private void Btn_scale7_Click(object sender, EventArgs e)
        {
            if (StartRecordingToolStripMenuItem.Checked)
            {
                Scale_Chart(Chrt_channel7, StartRecordingToolStripMenuItem, RunEmulationToolStripMenuItem, 1, Sbp_Index_Value, 1, Config);
            }
            else
            {
                Scale_Chart(Chrt_channel7, StartRecordingToolStripMenuItem, RunEmulationToolStripMenuItem, 1, Sbp_Index_Value, 1, Config);
            }
        }

        private void Btn_stretch_separate_Click(object sender, EventArgs e)
        {
            FormsPlot chart = Chrt_channel1;

            if (Config.Channel1_Enable)
            {
                if (Config.Channel1_Visible)
                {
                    chart = Chrt_channel1;
                }
            }

            if (Config.Channel2_Enable)
            {
                if (Config.Channel2_Visible)
                {
                    chart = Chrt_channel2;
                }
            }

            if (Config.Channel3_Enable)
            {
                if (Config.Channel3_Visible)
                {
                    chart = Chrt_channel3;
                }
            }

            if (Config.Channel4_Enable)
            {
                if (Config.Channel4_Visible)
                {
                    chart = Chrt_channel4;
                }
            }

            if (Config.Channel5_Enable)
            {
                if (Config.Channel5_Visible)
                {
                    chart = Chrt_channel5;
                }
            }

            if (Config.Channel6_Enable)
            {
                if (Config.Channel6_Visible)
                {
                    chart = Chrt_channel6;
                }
            }

            if (Config.Channel_SBP_Index_Enable)
            {
                if (Config.Channel_SBP_Index_Visible)
                {
                    chart = Chrt_channel7;
                }
            }

            AxisLimits axis_limit = chart.Plot.Axes.GetLimits();
            double x_ticks = axis_limit.XRange.Span / 8;
            double x_final_min = axis_limit.XRange.Min + x_ticks;
            double x_final_max = axis_limit.XRange.Max - x_ticks;
            double x_edge = Convert_To_OAdate(Buffer_Index);

            if (x_final_max > x_final_min)
            {
                chart.Plot.Axes.SetLimitsX(left: x_final_min, right: x_final_max);
            }

            if (x_final_min > x_edge)
            {
                axis_limit = chart.Plot.Axes.GetLimits();
                chart.Plot.Axes.SetLimitsX(left: x_edge - axis_limit.XRange.Span, right: x_edge);
            }

            chart.Refresh();
        }

        private void Btn_compress_separate_Click(object sender, EventArgs e)
        {
            FormsPlot chart = Chrt_channel1;

            if (Config.Channel1_Enable)
            {
                if (Config.Channel1_Visible)
                {
                    chart = Chrt_channel1;
                }
            }

            if (Config.Channel2_Enable)
            {
                if (Config.Channel2_Visible)
                {
                    chart = Chrt_channel2;
                }
            }

            if (Config.Channel3_Enable)
            {
                if (Config.Channel3_Visible)
                {
                    chart = Chrt_channel3;
                }
            }

            if (Config.Channel4_Enable)
            {
                if (Config.Channel4_Visible)
                {
                    chart = Chrt_channel4;
                }
            }

            if (Config.Channel5_Enable)
            {
                if (Config.Channel5_Visible)
                {
                    chart = Chrt_channel5;
                }
            }

            if (Config.Channel6_Enable)
            {
                if (Config.Channel6_Visible)
                {
                    chart = Chrt_channel6;
                }
            }

            if (Config.Channel_SBP_Index_Enable)
            {
                if (Config.Channel_SBP_Index_Visible)
                {
                    chart = Chrt_channel7;
                }
            }

            AxisLimits axis_limit = chart.Plot.Axes.GetLimits();
            double x_ticks = axis_limit.XRange.Span / 8;
            double x_final_min = axis_limit.XRange.Min - x_ticks;
            double x_final_max = axis_limit.XRange.Max + x_ticks;
            double x_edge = Convert_To_OAdate(Buffer_Index);

            if (x_final_max > x_final_min)
            {
                chart.Plot.Axes.SetLimitsX(left: x_final_min, right: x_final_max);
            }

            if (x_final_min > x_edge)
            {
                axis_limit = chart.Plot.Axes.GetLimits();
                chart.Plot.Axes.SetLimitsX(left: x_edge - axis_limit.XRange.Span, right: x_edge);
            }

            chart.Refresh();
        }

        private void Btn_sbp_calc_start_Click(object sender, EventArgs e)
        {
            if (!Start_Sbp_Index_Calc)
            {
                if (Btn_sbp_calc_start.BackColor != Color.Green)
                {
                    Start_Sbp_Index_Calc = true;
                    Btn_sbp_calc_start.BackColor = Color.Blue;
                    Btn_sbp_calc_start.ForeColor = Color.White;

                    Lbl_sample_count.Text = "Sample Count : 0";
                    Lbl_avg.Text = "Avg : 0";
                }
            }
            else
            {
                var confirmation = MessageBox.Show("Are you sure you want to reset?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmation == DialogResult.Yes)
                {
                    Btn_sbp_calc_start.BackColor = Color.Blue;
                    Btn_sbp_calc_start.ForeColor = Color.White;

                    Sbp_Calc_Start_Index = 0;
                    Lbl_sample_count.Text = "Sample Count : 0";
                    Lbl_avg.Text = "Avg : 0";
                    Lbl_end_time.Text = $"End Time : {TimeSpan.FromMilliseconds(0):hh\\:mm\\:ss\\.fff}";
                }
            }
        }

        private void Btn_Debug_Click(object sender, EventArgs e)
        {
            if (Btn_Debug.BackColor == SystemColors.Control)
            {
                int ctr = 0;

                while (ctr != 100)
                {
                    var confirmation = MessageBox.Show("Enter debug mode?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (confirmation == DialogResult.Yes)
                    {
                        ctr++;

                        if (ctr == 100)
                        {
                            foreach (ToolStripMenuItem main_menu in MenuStrip1.Items)
                            {
                                if (main_menu.GetType() == typeof(ToolStripMenuItem))
                                {
                                    foreach (var menu in main_menu.DropDownItems)
                                    {
                                        if (menu.GetType() == typeof(ToolStripMenuItem))
                                        {
                                            ToolStripMenuItem tmp_menu = (ToolStripMenuItem)menu;
                                            tmp_menu.Visible = true;
                                            foreach (ToolStripMenuItem sub_menu in tmp_menu.DropDownItems)
                                            {
                                                sub_menu.Visible = true;
                                            }
                                        }
                                    }
                                }

                            }

                            Btn_Debug.BackColor = Color.Black;
                            break;
                        }
                    }
                    else
                    {
                        break;
                    }
                }
            }
        }
        #endregion

        #endregion

        private void Btn_annotation_Click(object sender, EventArgs e)
        {
            Annotation_Form ??= new(Logger);
            Annotation_Form.Show();
            Annotation_Form.Activate();
        }

        private void MarkerPeak1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;

            if (Ecg_Peak is not null)
            {
                Ecg_Peak.IsVisible = menu.Checked;
                Chrt_channel1.Refresh();
                Chrt_data_logger_combine.Refresh();
            }
            else
            {
                menu.Checked = false;
            }
        }

        private void LabelPeak1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;

            if (Channel1_Peak_Text.Count > 0)
            {
                foreach (Text txt in Channel1_Peak_Text)
                {
                    txt.IsVisible = menu.Checked;
                }

                Chrt_channel1.Refresh();
                Chrt_data_logger_combine.Refresh();
            }
            else
            {
                menu.Checked = false;
            }
        }

        private void MarkerPeak2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;

            if (Flow_Peak is not null)
            {
                Flow_Peak.IsVisible = menu.Checked;
                Chrt_channel2.Refresh();
                Chrt_data_logger_combine.Refresh();
            }
            else
            {
                menu.Checked = false;
            }
        }

        private void MarkerLow2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;

            if (Flow_Low is not null)
            {
                Flow_Low.IsVisible = menu.Checked;
                Chrt_channel2.Refresh();
                Chrt_data_logger_combine.Refresh();
            }
            else
            {
                menu.Checked = false;
            }
        }

        private void MarkerPrev2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;

            if (Flow_Prev is not null)
            {
                Flow_Prev.IsVisible = menu.Checked;
                Chrt_channel2.Refresh();
                Chrt_data_logger_combine.Refresh();
            }
            else
            {
                menu.Checked = false;
            }
        }

        private void LabelPeak2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;

            if (Channel2_Peak_Text.Count > 0)
            {
                foreach (Text txt in Channel2_Peak_Text)
                {
                    txt.IsVisible = menu.Checked;
                }

                Chrt_channel2.Refresh();
                Chrt_data_logger_combine.Refresh();
            }
            else
            {
                menu.Checked = false;
            }
        }

        private void LabelLow2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;

            if (Channel2_Low_Text.Count > 0)
            {
                foreach (Text txt in Channel2_Low_Text)
                {
                    txt.IsVisible = menu.Checked;
                }

                Chrt_channel2.Refresh();
                Chrt_data_logger_combine.Refresh();
            }
            else
            {
                menu.Checked = false;
            }
        }

        private void LabelPrev2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;

            if (Channel2_Prev_Text.Count > 0)
            {
                foreach (Text txt in Channel2_Prev_Text)
                {
                    txt.IsVisible = menu.Checked;
                }

                Chrt_channel2.Refresh();
                Chrt_data_logger_combine.Refresh();
            }
            else
            {
                menu.Checked = false;
            }
        }

        private void LabelPoint7ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;

            if (Channel7_Text.Count > 0)
            {
                foreach (Text txt in Channel7_Text)
                {
                    txt.IsVisible = menu.Checked;
                }

                Chrt_channel7.Refresh();
                Chrt_data_logger_combine.Refresh();
            }
            else
            {
                menu.Checked = false;
            }
        }

        private void ShowAllMarkerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem main_menu = (ToolStripMenuItem)sender;

            if (main_menu.Checked)
            {
                foreach (ToolStripDropDownItem menu in ShowMarkerToolStripMenuItem.DropDownItems)
                {
                    foreach (ToolStripMenuItem item in menu.DropDownItems)
                    {
                        item.Checked = false;
                        item.PerformClick();
                    }
                }
            }
            else
            {
                HideAllMarkerToolStripMenuItem.PerformClick();
            }
        }

        private void HideAllMarkerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAllMarkerToolStripMenuItem.Checked = false;

            foreach (ToolStripDropDownItem menu in ShowMarkerToolStripMenuItem.DropDownItems)
            {
                foreach (ToolStripMenuItem item in menu.DropDownItems)
                {
                    item.Checked = true;
                    item.PerformClick();
                }
            }
        }

        private void ShowAllLabelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem main_menu = (ToolStripMenuItem)sender;

            if (main_menu.Checked)
            {
                foreach (ToolStripDropDownItem menu in ShowLabelToolStripMenuItem.DropDownItems)
                {
                    foreach (ToolStripMenuItem item in menu.DropDownItems)
                    {
                        item.Checked = false;
                        item.PerformClick();
                    }
                }
            }
            else
            {
                HideAllLabelToolStripMenuItem.PerformClick();
            }
        }

        private void HideAllLabelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAllLabelToolStripMenuItem.Checked = false;

            foreach (ToolStripDropDownItem menu in ShowLabelToolStripMenuItem.DropDownItems)
            {
                foreach (ToolStripMenuItem item in menu.DropDownItems)
                {
                    item.Checked = true;
                    item.PerformClick();
                }
            }
        }

        private void ShowMarkerAndLabelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAllMarkerToolStripMenuItem.PerformClick();
            ShowAllLabelToolStripMenuItem.PerformClick();
        }
    }

    public enum Export_File_Type
    {
        bin,
        csv,
        txt
    }

    public static class Global_Variables
    {
        public static ToolStripMenuItem? LogToolStripMenuItem { get; set; }
        public static string Data_Folder { get; } = "data";
        public static string Config_Folder { get; } = "config";
        public static string Log_Folder { get; } = "log";
        public static string License_Folder { get; } = "license";
        public static string Mounted_Profile { get; set; } = "mount.profile";
        public static string Default_Profile { get; set; } = "default.bin";
        public static Adv_Log Log_Form { get; set; } = new();
        public static Data_Logger_Output Logger_Output { get; set; } = new();
        public static List<double> Stream_Buffer_Timeline { get; set; } = new() { 0 };
        public static List<double> Stream_Buffer_Channel1 { get; set; } = new() { 0 };
    }

    [Serializable]
    public class Data_Logger_Config
    {
        private static ChConfig[] Default_Chconfig()
        {
            ChConfig[] chconfigs = new ChConfig[6]
            {
                new()
                {
                    wavForm = WaveForm.ElectrocardiogramWave
                },
                new()
                {
                    wavForm = WaveForm.PulseWave
                },
                new()
                {
                    wavForm = WaveForm.Flow
                },
                new()
                {
                    wavForm = WaveForm.WaveFlow
                },
                new()
                {
                    wavForm = WaveForm.NotUse
                },
                new()
                {
                    wavForm = WaveForm.NotUse
                },
            };

            return chconfigs;
        }
        public string Backup_Location { get; set; } = $@"{Environment.CurrentDirectory}\{Global_Variables.Data_Folder}\";
        public bool Auto_Backup { get; set; } = true;
        public int Sampling_Rate { get; set; } = 1000;
        public int Buffer_Rate { get; set; } = 30;
        public int Refresh_Rate { get; set; } = 17;
        public string Default_Tab { get; set; } = "Separate";
        public string Unit { get; set; } = "V";
        public int Long_Press_Delay { get; set; } = 75;
        public string Channel1_Name { get; set; } = "心電";
        public string Channel2_Name { get; set; } = "脈波";
        public string Channel3_Name { get; set; } = "FLOW 1";
        public string Channel4_Name { get; set; } = "FLOW 2";
        public string Channel5_Name { get; set; } = "Option-1";
        public string Channel6_Name { get; set; } = "Option-2";
        public string Channel_SBP_Index_Name { get; set; } = "SBP Index";
        public bool Channel1_Visible { get; set; } = true;
        public bool Channel2_Visible { get; set; } = true;
        public bool Channel3_Visible { get; set; } = true;
        public bool Channel4_Visible { get; set; } = true;
        public bool Channel5_Visible { get; set; } = false;
        public bool Channel6_Visible { get; set; } = false;
        public bool Channel_SBP_Index_Visible { get; set; } = true;
        public bool Channel1_Enable { get; set; } = true;
        public bool Channel2_Enable { get; set; } = true;
        public bool Channel3_Enable { get; set; } = true;
        public bool Channel4_Enable { get; set; } = true;
        public bool Channel5_Enable { get; set; } = false;
        public bool Channel6_Enable { get; set; } = false;
        public bool Channel_SBP_Index_Enable { get; set; } = true;
        public Color Channel1_Color { get; set; } = Color.Green;
        public Color Channel2_Color { get; set; } = Color.DarkOliveGreen;
        public Color Channel3_Color { get; set; } = Color.Red;
        public Color Channel4_Color { get; set; } = Color.Purple;
        public Color Channel5_Color { get; set; } = Color.Orange;
        public Color Channel6_Color { get; set; } = Color.Brown;
        public Color Channel_SBP_Index_Color { get; set; } = Color.Blue;
        public Vertical_Span_Property Vs7_Property { get; set; } = new();
        public ConfigData API_Config { get; set; } = new() { settingData = Default_Chconfig(), freq = 1 };
        public VendorsConfigData API_Vendor_Config { get; set; } = new();

        public int Sbp_Index_Init_Data_Count { get; set; } = 60;
    }

    [Serializable]
    public class Data_Logger_Output
    {
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public double Sampling { get; set; } = 1000;
        public List<string> Channel_Names { get; set; } = new() { "心電","脈波","FLOW","WAVE FLOW","Option-1","Option-2","SBP Index" };
        public List<Color> Channel_Colors { get; set; } = new() { Color.Green, Color.DarkOliveGreen, Color.Red, Color.Purple, Color.Orange, Color.Brown, Color.Blue };
        public Vertical_Span_Property Sbp_Index_Masking_Property { get; set; } = new();
        public List<double> Timeline { get; } = new();
        public List<double> Channel1 { get; } = new();
        public List<double> Channel2 { get; } = new();
        public List<double> Channel3 { get; } = new();
        public List<double> Channel4 { get; } = new();
        public List<double> Channel5 { get; } = new();
        public List<double> Channel6 { get; } = new();
        public List<double> Sbp_Index_Timeline { get; } = new();
        public List<double> Sbp_Index_Value { get; } = new();
        public List<double?> R_Prev_Time { get; } = new();
        public List<double?> Flow_Down_Time { get; } = new();
        public List<double?> Flow_Up_Time { get; } = new();
        public List<double?> RR { get; } = new();
        public List<double?> C { get; } = new();
        public List<double?> Tu { get; } = new();
    }
    
    [Serializable]
    public class Vertical_Span_Property
    {
        public bool IsDraggable = false;
        public bool IsResizable = true;

        public bool IsVisible { get; set; } = true;
        public double Y1 { get; set; } = 0.5;
        public double Y2 { get; set; } = 1.2;
        public Color Color { get; set; } = Color.FromArgb(51, 255, 127, 14);
    }
}