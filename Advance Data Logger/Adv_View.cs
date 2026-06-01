using ScottPlot;
using ScottPlot.WinForms;
using System.IO.Compression;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Color = System.Drawing.Color;
using ScottPlot.Plottables;
using Label = System.Windows.Forms.Label;
using AdvanceCalcSBPidx;

namespace Advance_Data_Logger
{
    public partial class Adv_View : Form
    {
        private List<(dynamic?, Type, int)> Plot_List_Separate = new();
        private readonly List<(dynamic?, Type, int)> Plot_List_Combine = new();
        private Data_Logger_Output Bin_Data = new();
        private VerticalSpan? Vs7_Property_Separate;
        private VerticalSpan? Vs7_Property_Combine;

        private readonly Vertical_Span_Property Vs7_Property = new();
        private readonly FileInfo? Imported_File;
        private readonly Data_Logger_Config Config;
        private readonly List<FormsPlot> Chart_List_Separate = new();
        private readonly List<IYAxis> Axis_List_Combine = new();
        private readonly List<Panel> Panel_List_Combine = new();
        private readonly List<Panel> Panel_List_Separate = new();
        private readonly List<Label> Label_Color_Separate = new();
        private readonly List<Label> Label_Color_Combine = new();
        private readonly List<Label> Label_Channel_Name_Separate = new();
        private readonly List<RadioButton> Radio_Channels = new();
        private readonly List<Button> Buttons = new();
        private readonly UI_Property UI_Settings = new();

        private static int Selected_Channel = 0;
        private static RadioButton? Selected_Radio;

        private List<Text> Channel1_Text = new();
        private List<Text> Channel2_Prev_Text = new();
        private List<Text> Channel2_Low_Text = new();
        private List<Text> Channel2_Peak_Text = new();
        private List<Text> Channel7_Text = new();

        private Scatter? Channel1_Peak;
        private Scatter? Channel2_Prev;
        private Scatter? Channel2_Low;
        private Scatter? Channel2_Peak;

        private Scatter? Channel1_Peak_Combine;
        private List<Text> Channel1_Text_Combine = new();

        private Scatter? Channel2_Prev_Combine;
        private List<Text> Channel2_Prev_Text_Combine = new();

        private Scatter? Channel2_Peak_Combine;
        private List<Text> Channel2_Peak_Text_Combine = new();

        private Scatter? Channel2_Low_Combine;
        private List<Text> Channel2_Low_Text_Combine = new();

        private List<Text> Channel7_Text_Combine = new();

        public Adv_View(FileInfo? file = null, Data_Logger_Config? config = null)
        {
            InitializeComponent();

            if (file is not null)
            {
                Imported_File = file;
            }

            if (config is not null)
            {
                Config = config;
            }
            else
            {
                string config_filename = Path.Combine(Environment.CurrentDirectory, Global_Variables.Config_Folder, Global_Variables.Default_Profile);

                if (File.Exists(config_filename))
                {
                    try
                    {
                        using (Stream stream = File.Open(path: config_filename, FileMode.Open))
                        {
                            using GZipStream zs = new(stream, CompressionMode.Decompress, true);
                            BinaryFormatter bf = new();
                            Config = (Data_Logger_Config)bf.Deserialize(zs);
                        };
                    }
                    catch (Exception)
                    {
                        Config = new();
                    }
                }
                else
                {
                    Config = new();
                }
            }

            Selected_Radio = Rad_channel1;
            Selected_Radio.Checked = true;

            Chart_List_Separate.Add(formsPlot1);
            Chart_List_Separate.Add(formsPlot2);
            Chart_List_Separate.Add(formsPlot3);
            Chart_List_Separate.Add(formsPlot4);
            Chart_List_Separate.Add(formsPlot5);
            Chart_List_Separate.Add(formsPlot6);
            Chart_List_Separate.Add(formsPlot7);

            Panel_List_Separate.Add(Pnl_channel1_separate);
            Panel_List_Separate.Add(Pnl_channel2_separate);
            Panel_List_Separate.Add(Pnl_channel3_separate);
            Panel_List_Separate.Add(Pnl_channel4_separate);
            Panel_List_Separate.Add(Pnl_channel5_separate);
            Panel_List_Separate.Add(Pnl_channel6_separate);
            Panel_List_Separate.Add(Pnl_channel7_separate);

            Label_Color_Separate.Add(Lbl_color1_separate);
            Label_Color_Separate.Add(Lbl_color2_separate);
            Label_Color_Separate.Add(Lbl_color3_separate);
            Label_Color_Separate.Add(Lbl_color4_separate);
            Label_Color_Separate.Add(Lbl_color5_separate);
            Label_Color_Separate.Add(Lbl_color6_separate);
            Label_Color_Separate.Add(Lbl_color7_separate);

            Label_Channel_Name_Separate.Add(Lbl_channel1);
            Label_Channel_Name_Separate.Add(Lbl_channel2);
            Label_Channel_Name_Separate.Add(Lbl_channel3);
            Label_Channel_Name_Separate.Add(Lbl_channel4);
            Label_Channel_Name_Separate.Add(Lbl_channel5);
            Label_Channel_Name_Separate.Add(Lbl_channel6);
            Label_Channel_Name_Separate.Add(Lbl_channel7);

            Panel_List_Combine.Add(Pnl_control1);
            Panel_List_Combine.Add(Pnl_control2);
            Panel_List_Combine.Add(Pnl_control3);
            Panel_List_Combine.Add(Pnl_control4);
            Panel_List_Combine.Add(Pnl_control5);
            Panel_List_Combine.Add(Pnl_control6);
            Panel_List_Combine.Add(Pnl_control7);

            Radio_Channels.Add(Rad_channel1);
            Radio_Channels.Add(Rad_channel2);
            Radio_Channels.Add(Rad_channel3);
            Radio_Channels.Add(Rad_channel4);
            Radio_Channels.Add(Rad_channel5);
            Radio_Channels.Add(Rad_channel6);
            Radio_Channels.Add(Rad_channel7);

            Label_Color_Combine.Add(Lbl_color_combine1);
            Label_Color_Combine.Add(Lbl_color_combine2);
            Label_Color_Combine.Add(Lbl_color_combine3);
            Label_Color_Combine.Add(Lbl_color_combine4);
            Label_Color_Combine.Add(Lbl_color_combine5);
            Label_Color_Combine.Add(Lbl_color_combine6);
            Label_Color_Combine.Add(Lbl_color_combine7);

            foreach (FormsPlot chart in Chart_List_Separate)
            {
                chart.Plot.RenderManager.AxisLimitsChanged += (s, e) =>
                {
                    foreach (FormsPlot subchart in Chart_List_Separate)
                    {
                        Synch_Chart(chart, subchart);
                    }
                };
            }

            Get_All_Buttons(Controls, Buttons);
            Buttons = Buttons.OrderBy(btn => btn.TabIndex).ToList();

            foreach (Button button in Buttons)
            {
                Set_Long_Press_Event(button);
            }

            foreach (var item in Radio_Channels.Select((radio, index) => (radio, index)))
            {
                item.radio.CheckedChanged += (s, e) => { Select_Channel(item.radio, item.index); };
                Axis_List_Combine.Add(formsPlot8.Plot.Axes.AddLeftAxis());
            }

            FileToolStripMenuItem.DropDownItems[0].Visible = true;
        }

        private void Adv_View_Load(object sender, EventArgs e)
        {
            foreach (FormsPlot chart in Chart_List_Separate)
            {
                Init_Chart(chart, 1000, 10, chart.Plot.Axes.Left, Scrollbar_separate);
            }

            Init_Chart(formsPlot8, 1000, 10, formsPlot8.Plot.Axes.Left, Scrollbar_combine, "", true, false, 30, 0);

            if (Imported_File is not null)
            {
                Data_Logger_Output? bin = Open_Bin(Imported_File);

                if (bin is not null)
                    Bin_Data = bin;
            }
            else
            {
                Vs7_Property_Separate = formsPlot7.Plot.Add.VerticalSpan(Vs7_Property.Y1, Vs7_Property.Y2, System_Color_To_Scottplot_Color(Vs7_Property.Color));
                Vs7_Property_Combine = formsPlot8.Plot.Add.VerticalSpan(Vs7_Property.Y1, Vs7_Property.Y2, System_Color_To_Scottplot_Color(Vs7_Property.Color));
                Update_UI();
            }

            WindowState = FormWindowState.Maximized;
        }

        private static void Get_All_Buttons(Control.ControlCollection controls, List<Button> buttons)
        {
            foreach (Control control in controls)
            {
                if (control is Button button)
                {
                    buttons.Add(button);
                }
                else if (control.HasChildren)
                {
                    Get_All_Buttons(control.Controls, buttons);
                }
            }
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

        private static void Set_Scrollbar(HScrollBar scrollbar, int max)
        {
            scrollbar.Maximum = max;
            scrollbar.SmallChange = 1000;
        }

        private static void Update_Scrollbar(IPlotControl chart, HScrollBar scrollbar)
        {
            AxisLimits axis_limit = chart.Plot.Axes.GetLimits();
            scrollbar.LargeChange = (int)Math.Round(axis_limit.XRange.Span * 24 * 60 * 60 * 1000, 0);

            int scroll_value = (int)Math.Round(axis_limit.XRange.Min * 24 * 60 * 60 * 1000, 0);

            scrollbar.Value = scrollbar.Maximum >= scroll_value ? scroll_value : scrollbar.Value;
        }

        private static void Init_Chart(FormsPlot chart, double sampling_rate, int viewport_seconds, IYAxis y_axis, HScrollBar scrollbar, string x_label_text = "", bool show_timeline = false, bool show_left_axis = true, int axis_height = 0, int axis_width = 85)
        {
            IAxisRule axis_rule = Create_Axis_Rule(chart, chart.Plot.Axes.Left, Convert_To_OAdate(86400, "s"));
            chart.Plot.Layout.Frameless();
            chart.Plot.Axes.Rules.Add(axis_rule);
            chart.Plot.Axes.Left.IsVisible = show_left_axis;
            chart.Plot.Axes.Left.MinimumSize = axis_width;
            chart.Plot.Axes.Left.MaximumSize = axis_width;
            chart.Plot.Axes.Bottom.MinimumSize = axis_height;
            chart.Plot.Axes.Bottom.MaximumSize = axis_height;
            chart.Plot.Axes.Bottom.IsVisible = show_timeline;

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

            chart.Plot.RenderManager.AxisLimitsChanged += (s, e) =>
            {
                Update_Scrollbar(chart, scrollbar);
            };

            chart.Plot.Axes.Bottom.Label.Text = x_label_text;
            chart.Plot.Axes.SetLimits(left: Convert_To_OAdate(0 * sampling_rate, "ms"), right: Convert_To_OAdate(viewport_seconds * sampling_rate, "ms"), bottom: double.NegativeInfinity, top: double.PositiveInfinity, yAxis: y_axis, xAxis: chart.Plot.Axes.Bottom);
            chart.Refresh();
        }

        private static dynamic? Create_Plot(FormsPlot chart, double[] timeline, double[] channel, ScottPlot.Color color, string channel_name, Type type, bool clear = true)
        {
            if (clear)
            {
                chart.Plot.Clear();
            }

            chart.Plot.YLabel(channel_name);
            chart.Plot.Axes.Left.Label.ForeColor = color;
            chart.Plot.Axes.Left.TickLabelStyle.ForeColor = color;
            chart.Plot.Axes.Left.MajorTickStyle.Color = color;
            chart.Plot.Axes.Left.MinorTickStyle.Color = color;
            chart.Plot.Style.SetBestFonts();

            if (type == typeof(SignalXY))
            {
                return chart.Plot.Add.SignalXY(timeline, channel, color);
            }
            else if (type == typeof(Scatter))
            {
                return chart.Plot.Add.Scatter(timeline, channel, color);
            }
            else
            {
                return null;
            }
        }

        private static List<Text> Create_Text(IPlotControl plot, List<double> time, List<double> channel, string label, string unit, IYAxis? y_axis = null)
        {
            List<Text> txts = new();

            if (time.Count > 0 && time.Count == channel.Count)
            {
                for (int i = 0; i < time.Count; i++)
                {
                    double time_value = time[i];
                    double channel_value = channel[i];

                    Text txt = plot.Plot.Add.Text($"{Math.Round(channel_value, 3)}{unit}\n{DateTime.FromOADate(Convert_To_OAdate(time_value, "s")):HH:mm:ss.fff}\n{label}", Convert_To_OAdate(time_value, "s"), channel_value);
                    txt.Label.Alignment = Alignment.MiddleCenter;
                    txt.Label.SetBestFont();
                    txt.IsVisible = false;

                    if (y_axis is not null)
                    {
                        txt.Axes.YAxis = y_axis;
                    }

                    txts.Add(txt);
                }
            }

            plot.Refresh();

            return txts;
        }

        private static (Scatter?, List<Text>) Create_Text(IPlotControl plot, List<double> time, List<double> channel, List<double> time_ref, Color color, string label, string unit, IYAxis? y_axis = null)
        {
            Scatter? scatter = null;
            List<Text> txts = new();

            if (time_ref.Count > 0 && time.Count > 0 && time.Count == channel.Count)
            {
                for (int i = 0; i < time_ref.Count; i++)
                {
                    int time_index = time.BinarySearch(time_ref[i]);

                    if (time_index != -1)
                    {
                        double time_value = time[time_index];
                        double channel_value = channel[time_index];

                        Text txt = plot.Plot.Add.Text($"{Math.Round(channel_value, 3)}{unit}\n{DateTime.FromOADate(Convert_To_OAdate(time_value, "s")):HH:mm:ss.fff}\n{label}", Convert_To_OAdate(time_value, "s"), channel_value);
                        txt.Label.Alignment = Alignment.MiddleCenter;
                        txt.Label.SetBestFont();
                        txt.IsVisible = false;

                        if (y_axis is not null)
                        {
                            txt.Axes.YAxis = y_axis;
                        }

                        txts.Add(txt);
                    }
                }
            }

            if (txts.Count > 0)
            {
                List<double> x = txts.Select(x => x.Location.X).ToList();
                List<double> y = txts.Select(x => x.Location.Y).ToList();

                scatter = plot.Plot.Add.Scatter(x, y);
                scatter.LineWidth = 0;
                scatter.Color = System_Color_To_Scottplot_Color(color);
                scatter.IsVisible = false;

                if (y_axis is not null)
                {
                    scatter.Axes.YAxis = y_axis;
                }
            }

            plot.Refresh();

            return (scatter, txts);
        }

        private static (Scatter?, List<Text>) Create_Text(IPlotControl plot, List<double> time, List<double> channel, List<double?> time_ref, Color color, string label, string unit, bool override_values = false, IYAxis? y_axis = null)
        {
            Scatter? scatter = null;
            List<Text> txts = new();

            if (time_ref.Count > 0 && time.Count > 0 && time.Count == channel.Count)
            {
                for (int i = 0; i < time_ref.Count; i++)
                {
                    if (time_ref[i].HasValue)
                    {
                        int time_index = time.BinarySearch(time_ref[i]!.Value);

                        if (time_index != -1)
                        {
                            double time_value = time[time_index];
                            double channel_value = override_values ? -0.15 : channel[time_index];

                            Text txt = plot.Plot.Add.Text($"{Math.Round(channel_value, 3)}{unit}\n{DateTime.FromOADate(Convert_To_OAdate(time_value, "s")):HH:mm:ss.fff}\n{label}", Convert_To_OAdate(time_value, "s"), channel_value);
                            txt.Label.Alignment = Alignment.MiddleCenter;
                            txt.Label.SetBestFont();
                            txt.IsVisible = false;

                            if (y_axis is not null)
                            {
                                txt.Axes.YAxis = y_axis;
                            }

                            txts.Add(txt);
                        }
                    }
                }
            }

            if (txts.Count > 0)
            {
                List<double> x = txts.Select(x => x.Location.X).ToList();
                List<double> y = txts.Select(x => x.Location.Y).ToList();

                scatter = plot.Plot.Add.Scatter(x, y);
                scatter.LineWidth = 0;
                scatter.Color = System_Color_To_Scottplot_Color(color);
                scatter.IsVisible = false;

                if (y_axis is not null)
                {
                    scatter.Axes.YAxis = y_axis;
                }
            }

            plot.Refresh();

            return (scatter, txts);
        }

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

        public static void Set_Long_Press_Event(Button btn)
        {
            var new_timer = new System.Windows.Forms.Timer { Interval = 100 };
            new_timer.Tick += (sender, e) => btn.PerformClick();
            btn.MouseDown += (sender, e) => new_timer.Start();
            btn.MouseUp += (sender, e) => new_timer.Stop();
            btn.Disposed += (sender, e) =>
            {
                new_timer.Stop();
                new_timer.Dispose();
            };
        }

        private static void Zoom_Chart(bool magnify, FormsPlot chart, IXAxis x_axis, IYAxis y_axis)
        {
            AxisLimits axis_limit = chart.Plot.Axes.GetLimits(x_axis, y_axis);
            double y_ticks = axis_limit.YRange.Span / 6;
            double y_min_final = magnify ? axis_limit.YRange.Min + y_ticks : axis_limit.YRange.Min - y_ticks;
            double y_max_final = magnify ? axis_limit.YRange.Max - y_ticks : axis_limit.YRange.Max + y_ticks;

            chart.Plot.Axes.SetLimitsY(bottom: y_min_final, top: y_max_final, y_axis);
            chart.Refresh();
        }

        private static void Move_Chart(bool ascend, FormsPlot chart, IXAxis x_axis, IYAxis y_axis)
        {
            AxisLimits axis_limit = chart.Plot.Axes.GetLimits(x_axis, y_axis);
            double y_ticks = axis_limit.YRange.Span / 6;
            double y_min_final = ascend ? axis_limit.YRange.Min - y_ticks : axis_limit.YRange.Min + y_ticks;
            double y_max_final = ascend ? axis_limit.YRange.Max - y_ticks : axis_limit.YRange.Max + y_ticks;

            chart.Plot.Axes.SetLimitsY(bottom: y_min_final, top: y_max_final, y_axis);
            chart.Refresh();
        }

        private static void Scale_Chart(IPlotControl chart, double sampling_rate, List<double> channel, IYAxis y_axis, int minor_tick = 5, VerticalSpan? vertical_span = null)
        {
            int count = channel.Count;
            
            if (count > 0)
            {
                AxisLimits axis_limit = chart.Plot.Axes.GetLimits();
                double x_min = DateTime.FromOADate(axis_limit.XRange.Min).TimeOfDay.TotalSeconds * sampling_rate;
                double x_max = DateTime.FromOADate(axis_limit.XRange.Max).TimeOfDay.TotalSeconds * sampling_rate;
                double x_span = x_max < count ? x_max : count;
                double[] viewport = channel.Take((int)x_span).Skip((int)x_min).ToArray();

                if (vertical_span is not null)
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

                    if (vertical_span is not null)
                    {
                        y_min = vertical_span.Y1;
                    }

                    chart.Plot.Axes.SetLimitsY(bottom: y_min, top: y_max, y_axis);

                    AxisLimits new_axis_limit = chart.Plot.Axes.GetLimits(chart.Plot.Axes.Bottom, y_axis);
                    double y_minor_tick = Math.Abs((new_axis_limit.YRange.Max - new_axis_limit.YRange.Min) / minor_tick);

                    if (vertical_span is not null)
                    {
                        y_minor_tick = 0.3;

                        if (y_max < vertical_span.Y2)
                        {
                            y_max = vertical_span.Y2;
                        }
                    }

                    chart.Plot.Axes.SetLimitsY(bottom: y_min - y_minor_tick, top: y_max + y_minor_tick, y_axis);
                }
                else
                {
                    if (vertical_span is not null)
                    {
                        chart.Plot.Axes.SetLimitsY(bottom: vertical_span.Y1 - 0.3, top: vertical_span.Y2 + 0.3);
                    }
                    else
                    {
                        chart.Plot.Axes.SetLimitsY(bottom: 0, top: 1);
                    }
                }

                chart.Plot.Axes.SetLimitsX(left: axis_limit.XRange.Min, right: axis_limit.XRange.Max);

                chart.Refresh();
                return;
            }
        }

        private static ScottPlot.AxisRules.MaximumBoundary Create_Axis_Rule(FormsPlot chart, IYAxis y_axis, double edge, double y_min = double.NegativeInfinity, double y_max = double.PositiveInfinity)
        {
            ScottPlot.AxisRules.MaximumBoundary set_boundary = new(xAxis: chart.Plot.Axes.Bottom, yAxis: y_axis, limits: new AxisLimits(left: Convert_To_OAdate(0), right: edge, bottom: y_min, top: y_max));
            return set_boundary;
        }

        public static ScottPlot.Color System_Color_To_Scottplot_Color(Color system_color)
        {
            return ScottPlot.Color.FromSKColor(new SkiaSharp.SKColor(system_color.R, system_color.G, system_color.B, system_color.A));
        }

        public Data_Logger_Output? Open_Bin(FileInfo file)
        {
            string? output_data_name = null;
            Data_Logger_Output? output_data = null;
            Data_Logger_Output tmp = new();
            List<(dynamic?, Type, int)> tmp_plot_list = Plot_List_Separate;

            try
            {
                output_data_name = file.Name;

                using (Stream stream = File.Open(path: file.FullName, FileMode.Open))
                {
                    using GZipStream zs = new(stream, CompressionMode.Decompress, true);
                    BinaryFormatter bf = new();
                    output_data = (Data_Logger_Output)bf.Deserialize(zs);
                    output_data.Timestamp = tmp.Timestamp;
                    output_data.Sampling = tmp.Sampling;
                    output_data.Channel_Names ??= tmp.Channel_Names;
                    output_data.Channel_Colors ??= tmp.Channel_Colors;
                    output_data.Sbp_Index_Masking_Property ??= tmp.Sbp_Index_Masking_Property;
                    double[] timeline = output_data.Timeline.Select(x => Convert_To_OAdate(x, "s")).ToArray();
                    double[] time_sbp = output_data.Sbp_Index_Timeline.Select(x => Convert_To_OAdate(x, "s")).ToArray();
                    List<List<double>> channels = new()
                        {
                            output_data.Channel1,
                            output_data.Channel2,
                            output_data.Channel3,
                            output_data.Channel4,
                            output_data.Channel5,
                            output_data.Channel6,
                            output_data.Sbp_Index_Value
                        };

                    UI_Settings.Set_Timeline(output_data.Timeline);
                    Set_Scrollbar(Scrollbar_separate, UI_Settings.Get_Timeline_Data().Count);
                    Set_Scrollbar(Scrollbar_combine, UI_Settings.Get_Timeline_Data().Count);
                    Plot_List_Separate.Clear();
                    Plot_List_Combine.Clear();
                    formsPlot8.Plot.Clear();

                    for (int i = 0; i < Chart_List_Separate.Count; i++)
                    {
                        FormsPlot chart = Chart_List_Separate[i];
                        double[] channel = channels[i].ToArray();
                        Color color = output_data.Channel_Colors[i];
                        ScottPlot.Color scottplot_color = System_Color_To_Scottplot_Color(color);
                        string channel_name = output_data.Channel_Names[i];
                        UI_Settings.Set_Data_Channels(channels[i], i);

                        if (channel.Length > 0)
                        {
                            ChannelToolStripMenuItem.DropDownItems[i].Text = channel_name;
                            UI_Settings.Set_Color_Channels(color, i);
                            UI_Settings.Set_Channel_Names(channel_name, i);

                            if (chart == formsPlot7)
                            {
                                Scatter? plot = Create_Plot(chart, time_sbp, channel, scottplot_color, channel_name, typeof(Scatter));
                                Scatter? plot2 = Create_Plot(formsPlot8, time_sbp, channel, scottplot_color, channel_name, typeof(Scatter), false);

                                if (plot2 is not null)
                                {
                                    plot2.Axes.YAxis = Axis_List_Combine[i];
                                }

                                Plot_List_Separate.Add((plot, typeof(Scatter), i));
                                Plot_List_Combine.Add((plot2, typeof(Scatter), i));

                                if (plot is not null)
                                {
                                    plot.MarkerSize = 5;
                                    plot.LineWidth = 0;
                                }

                                chart.Refresh();
                            }
                            else
                            {
                                SignalXY? plot = Create_Plot(chart, timeline, channel, scottplot_color, channel_name, typeof(SignalXY));
                                SignalXY? plot2 = Create_Plot(formsPlot8, timeline, channel, scottplot_color, channel_name, typeof(SignalXY), false);

                                if (plot2 is not null)
                                {
                                    plot2.Axes.YAxis = Axis_List_Combine[i];
                                }

                                Plot_List_Separate.Add((plot, typeof(SignalXY), i));
                                Plot_List_Combine.Add((plot2, typeof(SignalXY), i));

                                if (plot is not null)
                                {
                                }
                            }

                            chart.Refresh();
                            formsPlot8.Refresh();
                            HideAllMarkerToolStripMenuItem.PerformClick();
                            HideAllLabelToolStripMenuItem.PerformClick();
                        }
                    }

                    (Channel1_Peak, Channel1_Text) = Create_Text(formsPlot1, output_data.Timeline, output_data.Channel1, output_data.Sbp_Index_Timeline, UI_Settings.Get_Visible_Channels_Color()[6], "最上点", Config.Unit);
                    (Channel1_Peak_Combine, Channel1_Text_Combine) = Create_Text(formsPlot8, output_data.Timeline, output_data.Channel1, output_data.Sbp_Index_Timeline, UI_Settings.Get_Visible_Channels_Color()[6], "最上点", Config.Unit, Axis_List_Combine[0]);

                    if (output_data.R_Prev_Time is not null)
                    {
                        (Channel2_Prev, Channel2_Prev_Text) = Create_Text(formsPlot2, output_data.Timeline, output_data.Channel2, output_data.R_Prev_Time, UI_Settings.Get_Visible_Channels_Color()[6], "R前点", Config.Unit);
                        (Channel2_Prev_Combine, Channel2_Prev_Text_Combine) = Create_Text(formsPlot8, output_data.Timeline, output_data.Channel2, output_data.R_Prev_Time, UI_Settings.Get_Visible_Channels_Color()[6], "R前点", Config.Unit, false, Axis_List_Combine[1]);
                    }

                    if (output_data.Flow_Down_Time is not null)
                    {
                        (Channel2_Low, Channel2_Low_Text) = Create_Text(formsPlot2, output_data.Timeline, output_data.Channel2, output_data.Flow_Down_Time, UI_Settings.Get_Visible_Channels_Color()[6], "最下点", Config.Unit);
                        (Channel2_Low_Combine, Channel2_Low_Text_Combine) = Create_Text(formsPlot8, output_data.Timeline, output_data.Channel2, output_data.Flow_Down_Time, UI_Settings.Get_Visible_Channels_Color()[6], "最下点", Config.Unit, false, Axis_List_Combine[1]);
                    }

                    if (output_data.Flow_Up_Time is not null)
                    {
                        (Channel2_Peak, Channel2_Peak_Text) = Create_Text(formsPlot2, output_data.Timeline, output_data.Channel2, output_data.Flow_Up_Time, UI_Settings.Get_Visible_Channels_Color()[6], "最上点", Config.Unit);
                        (Channel2_Peak_Combine, Channel2_Peak_Text_Combine) = Create_Text(formsPlot8, output_data.Timeline, output_data.Channel2, output_data.Flow_Up_Time, UI_Settings.Get_Visible_Channels_Color()[6], "最上点", Config.Unit, false, Axis_List_Combine[1]);
                    }

                    Channel7_Text = Create_Text(formsPlot7, output_data.Sbp_Index_Timeline, output_data.Sbp_Index_Value, string.Empty, Config.Unit);
                    Channel7_Text_Combine = Create_Text(formsPlot8, output_data.Sbp_Index_Timeline, output_data.Sbp_Index_Value, string.Empty, Config.Unit, Axis_List_Combine[6]);

                    Text = $"Advance Data Logger - View Mode : {file.FullName}";
                };

                if (output_data.Sbp_Index_Masking_Property is not null)
                {
                    Vs7_Property_Separate = formsPlot7.Plot.Add.VerticalSpan(output_data.Sbp_Index_Masking_Property.Y1, output_data.Sbp_Index_Masking_Property.Y2, System_Color_To_Scottplot_Color(output_data.Sbp_Index_Masking_Property.Color));
                    Vs7_Property_Combine = formsPlot8.Plot.Add.VerticalSpan(output_data.Sbp_Index_Masking_Property.Y1, output_data.Sbp_Index_Masking_Property.Y2, System_Color_To_Scottplot_Color(output_data.Sbp_Index_Masking_Property.Color));

                    if (Vs7_Property_Combine is not null)
                    {
                        Vs7_Property_Combine.Axes.YAxis = Axis_List_Combine[6];
                    }
                }

                foreach (var obj in Plot_List_Combine)
                {
                    Axis_List_Combine[obj.Item3].Label.Text = Radio_Channels[obj.Item3].Text;
                    Axis_List_Combine[obj.Item3].Label.SetBestFont();
                }

                Update_UI();

                foreach (Button button in Buttons.Where(btn => btn.Name.Contains("scale")))
                {
                    button.PerformClick();
                }

                return output_data;
            }
            catch (Exception ex)
            {
                Adv_Main.Write_Logs($"Failed to load {output_data_name}. File is either invalid or corrupted or tampered", Global_Variables.Log_Form);
                Adv_Main.Write_Logs($"Exception: {ex.Message}.", Global_Variables.Log_Form);
                MessageBox.Show($"Failed to load {output_data_name} profile. File is either invalid or corrupted or tampered");

                output_data = null;
                Plot_List_Separate = tmp_plot_list;
                return output_data;
            }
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
                Data_Logger_Output? bin = Open_Bin(file);

                if (bin is not null)
                {
                    Bin_Data = bin;
                }
            }
        }

        private void Update_UI()
        {
            List<bool> visible_channels = UI_Settings.Get_Visible_Channels();
            List<string> channel_names = UI_Settings.Get_Channel_Names();
            List<Color> channel_colors = UI_Settings.Get_Visible_Channels_Color();

            if (visible_channels[6])
            {
                if (Vs7_Property_Combine is not null)
                {
                    if (Selected_Channel == 6)
                    {
                        Vs7_Property_Combine.IsVisible = true;
                    }
                    else
                    {
                        Vs7_Property_Combine.IsVisible = false;
                    }
                }
            }

            foreach (var obj in Plot_List_Combine)
            {
                Axis_List_Combine[obj.Item3].Label.Text = Radio_Channels[obj.Item3].Text;
                Axis_List_Combine[obj.Item3].Label.SetBestFont();

                Type plot_type = obj.Item2;

                if (plot_type == typeof(SignalXY))
                {
                    SignalXY? plot = (SignalXY?)obj.Item1;

                    if (plot is not null)
                    {
                        if (obj.Item3 == Selected_Channel)
                        {
                            if (visible_channels[obj.Item3])
                            {
                                plot.Axes.YAxis.IsVisible = true;
                            }
                            else
                            {
                                plot.Axes.YAxis.IsVisible = false;
                            }
                        }
                        else
                        {
                            plot.Axes.YAxis.IsVisible = false;
                        }
                    }
                }
                else if (plot_type == typeof(Scatter))
                {
                    Scatter? plot = (Scatter?)obj.Item1;

                    if (plot is not null)
                    {
                        if (obj.Item3 == Selected_Channel)
                        {
                            if (visible_channels[obj.Item3])
                            {
                                plot.Axes.YAxis.IsVisible = true;
                            }
                            else
                            {
                                plot.Axes.YAxis.IsVisible = false;
                            }
                        }
                        else
                        {
                            plot.Axes.YAxis.IsVisible = false;
                        }
                    }
                }
            }

            for (int i = 0; i < visible_channels.Count; i++)
            {
                bool visible = visible_channels[i];
                FormsPlot chart = Chart_List_Separate[i];
                Panel panel_separate = Panel_List_Separate[i];
                Panel panel_combine = Panel_List_Combine[i];
                ScottPlot.Color color = System_Color_To_Scottplot_Color(channel_colors[i]);

                if (Label_Channel_Name_Separate.Count > 0)
                {
                    Label_Channel_Name_Separate[i].Text = channel_names[i];
                }

                if (Label_Color_Separate.Count > 0)
                {
                    Label_Color_Separate[i].BackColor = channel_colors[i];
                }

                if (Radio_Channels.Count > 0)
                {
                    Radio_Channels[i].Text = channel_names[i];
                }

                if (Label_Color_Combine.Count > 0)
                {
                    Label_Color_Combine[i].BackColor = channel_colors[i];
                }

                if (Plot_List_Separate.Count > 0)
                {
                    var query = Plot_List_Separate.FindAll(x => x.Item3 == i);

                    if (query.Count > 0)
                    {
                        var obj = query.First();
                        Type plot_type = obj.Item2;

                        if (plot_type == typeof(SignalXY))
                        {
                            SignalXY? plot = (SignalXY?)obj.Item1;

                            if (plot is not null)
                            {
                                plot.Color = color;
                            }
                        }
                        else if (plot_type == typeof(Scatter))
                        {
                            Scatter? plot = (Scatter?)obj.Item1;

                            if (plot is not null)
                            {
                                plot.Color = color;
                            }
                        }
                    }
                }

                if (Plot_List_Combine.Count > 0)
                {
                    var query = Plot_List_Combine.FindAll(x => x.Item3 == i);

                    if (query.Count > 0)
                    {
                        var obj = query.First();
                        Type plot_type = obj.Item2;

                        if (plot_type == typeof(SignalXY))
                        {
                            SignalXY? plot = (SignalXY?)obj.Item1;

                            if (plot is not null)
                            {
                                plot.Color = color;
                                plot.IsVisible = visible;
                            }
                        }
                        else if (plot_type == typeof(Scatter))
                        {
                            Scatter? plot = (Scatter?)obj.Item1;

                            if (plot is not null)
                            {
                                plot.Color = color;
                                plot.IsVisible = visible;
                            }
                        }
                    }
                }

                ChannelToolStripMenuItem.DropDownItems[i].Text = channel_names[i];

                if (MarkerToolStripMenuItem.DropDownItems.Count - 2 > i)
                {
                    MarkerToolStripMenuItem.DropDownItems[i + 2].Text = channel_names[i];
                }

                if (LabelToolStripMenuItem.DropDownItems.Count - 2 > i)
                {
                    LabelToolStripMenuItem.DropDownItems[i + 2].Text = channel_names[i];
                }

                chart.Plot.Axes.Bottom.IsVisible = false;
                chart.Plot.Axes.Bottom.MinimumSize = 0;
                chart.Plot.Axes.Bottom.MaximumSize = 0;
                chart.Plot.Axes.Left.Label.ForeColor = color;
                chart.Plot.Axes.Left.TickLabelStyle.ForeColor = color;
                chart.Plot.Axes.Left.MajorTickStyle.Color = color;
                chart.Plot.Axes.Left.MinorTickStyle.Color = color;
                chart.Plot.YLabel(channel_names[i]);
                chart.Plot.Style.SetBestFonts();

                if (visible)
                {
                    panel_separate.Visible = true;
                    panel_combine.Visible = true;
                    chart.Visible = true;
                    Layout_chart_separate.RowStyles[i].Height = 100;
                    Layout_chart_separate.RowStyles[i].SizeType = SizeType.Percent;
                    Layout_controls_separate.RowStyles[i].Height = 100;
                    Layout_controls_separate.RowStyles[i].SizeType = SizeType.Percent;
                    Layout_controls_combine.RowStyles[i].Height = 1;
                    Layout_controls_combine.RowStyles[i].SizeType = SizeType.AutoSize;

                }
                else
                {
                    panel_separate.Visible = false;
                    panel_combine.Visible = false;
                    chart.Visible = false;
                    Layout_chart_separate.RowStyles[i].Height = 0;
                    Layout_chart_separate.RowStyles[i].SizeType = SizeType.AutoSize;
                    Layout_controls_separate.RowStyles[i].Height = 0;
                    Layout_controls_separate.RowStyles[i].SizeType = SizeType.AutoSize;
                    Layout_controls_combine.RowStyles[i].Height = 0;
                    Layout_controls_combine.RowStyles[i].SizeType = SizeType.Percent;
                }

                chart.Refresh();
            }

            RadioButton? tmp_selected_radio = null;
            int tmp_selected_channel = 0;

            for (int i = visible_channels.Count - 1; i >= 0; i--)
            {
                bool tmp_visible = visible_channels[i];
                FormsPlot tmp_chart = Chart_List_Separate[i];

                if (tmp_visible)
                {
                    tmp_chart.Plot.Axes.Bottom.MinimumSize = 30;
                    tmp_chart.Plot.Axes.Bottom.MaximumSize = 30;
                    tmp_chart.Plot.Axes.Bottom.IsVisible = true;
                    tmp_chart.Refresh();
                    break;
                }
            }

            for (int i = 0; i < visible_channels.Count; i++)
            {
                bool tmp_visible = visible_channels[i];

                Radio_Channels[i].Checked = false;

                if (tmp_visible)
                {
                    if (tmp_selected_radio is null)
                    {
                        tmp_selected_radio = Radio_Channels[i];
                        tmp_selected_channel = i;
                    }
                }
            }

            if (Selected_Radio is not null)
            {
                if (visible_channels[Selected_Channel] == false)
                {
                    Selected_Radio.Checked = false;

                    if (tmp_selected_radio is not null)
                    {
                        tmp_selected_radio.Checked = true;
                        Selected_Radio = tmp_selected_radio;
                        Selected_Channel = tmp_selected_channel;
                    }
                }
                else
                {
                    Selected_Radio.Checked = true;
                }
            }

            if (Plot_List_Combine.Count > 0)
            {
                var query = Plot_List_Combine.FindAll(x => x.Item3 == Selected_Channel);

                if (query.Count > 0)
                {
                    var obj = query.First();
                    Type plot_type = obj.Item2;

                    if (plot_type == typeof(Scatter))
                    {
                        Scatter? plot = (Scatter?)obj.Item1;

                        if (plot is not null)
                        {
                            if (Vs7_Property_Combine is not null)
                            {
                                if (visible_channels[Selected_Channel])
                                {
                                    Vs7_Property_Combine.IsVisible = true;
                                }
                                else
                                {
                                    Vs7_Property_Combine.IsVisible = false;
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (Vs7_Property_Combine is not null)
                    {
                        Vs7_Property_Combine.IsVisible = false;
                    }
                }
            }

            foreach (var obj in Plot_List_Combine)
            {
                Axis_List_Combine[obj.Item3].Label.FontSize = 18;
                Axis_List_Combine[obj.Item3].Label.ForeColor = System_Color_To_Scottplot_Color(UI_Settings.Get_Visible_Channels_Color()[obj.Item3]);
                Axis_List_Combine[obj.Item3].TickLabelStyle.ForeColor = System_Color_To_Scottplot_Color(UI_Settings.Get_Visible_Channels_Color()[obj.Item3]);
                Axis_List_Combine[obj.Item3].MajorTickStyle.Color = System_Color_To_Scottplot_Color(UI_Settings.Get_Visible_Channels_Color()[obj.Item3]);
                Axis_List_Combine[obj.Item3].MinorTickStyle.Color = System_Color_To_Scottplot_Color(UI_Settings.Get_Visible_Channels_Color()[obj.Item3]);
                Axis_List_Combine[obj.Item3].FrameLineStyle.Color = System_Color_To_Scottplot_Color(UI_Settings.Get_Visible_Channels_Color()[obj.Item3]);
            }

            if (UI_Settings.Get_Visible_Channels()[0])
            {
                Set_Marker_Visibility(MarkerPeak1ToolStripMenuItem.Checked, Channel1_Peak_Combine, formsPlot8);
                Set_Label_Visibility(LabelPeak1ToolStripMenuItem.Checked, Channel1_Text_Combine, formsPlot8);
            }
            else
            {
                Set_Marker_Visibility(false, Channel1_Peak_Combine, formsPlot8);
                Set_Label_Visibility(false, Channel1_Text_Combine, formsPlot8);
            }

            if (UI_Settings.Get_Visible_Channels()[1])
            {
                Set_Marker_Visibility(MarkerPeak2ToolStripMenuItem.Checked, Channel2_Peak_Combine, formsPlot8);
                Set_Label_Visibility(LabelPeak2ToolStripMenuItem.Checked, Channel2_Peak_Text_Combine, formsPlot8);
                Set_Marker_Visibility(MarkerLow2ToolStripMenuItem.Checked, Channel2_Low_Combine, formsPlot8);
                Set_Label_Visibility(LabelLow2ToolStripMenuItem.Checked, Channel2_Low_Text_Combine, formsPlot8);
                Set_Marker_Visibility(MarkerPrev2ToolStripMenuItem.Checked, Channel2_Prev_Combine, formsPlot8);
                Set_Label_Visibility(LabelPrev2ToolStripMenuItem.Checked, Channel2_Prev_Text_Combine, formsPlot8);
            }
            else
            {
                Set_Marker_Visibility(false, Channel2_Peak_Combine, formsPlot8);
                Set_Label_Visibility(false, Channel2_Peak_Text_Combine, formsPlot8);
                Set_Marker_Visibility(false, Channel2_Low_Combine, formsPlot8);
                Set_Label_Visibility(false, Channel2_Low_Text_Combine, formsPlot8);
                Set_Marker_Visibility(false, Channel2_Prev_Combine, formsPlot8);
                Set_Label_Visibility(false, Channel2_Prev_Text_Combine, formsPlot8);
            }

            if (UI_Settings.Get_Visible_Channels()[6])
            {
                Set_Label_Visibility(LabelPoint7ToolStripMenuItem.Checked, Channel7_Text_Combine, formsPlot8);
            }
            else
            {
                Set_Label_Visibility(false, Channel7_Text_Combine, formsPlot8);
            }

            formsPlot8.Refresh();
        }

        private void Channel1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem toolstrip_menu = (ToolStripMenuItem)sender;
            UI_Settings.Set_Visible_Channels(toolstrip_menu.Checked, 0);
            Update_UI();
        }

        private void Channel2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem toolstrip_menu = (ToolStripMenuItem)sender;
            UI_Settings.Set_Visible_Channels(toolstrip_menu.Checked, 1);
            Update_UI();
        }

        private void Channel3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem toolstrip_menu = (ToolStripMenuItem)sender;
            UI_Settings.Set_Visible_Channels(toolstrip_menu.Checked, 2);
            Update_UI();
        }

        private void Channel4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem toolstrip_menu = (ToolStripMenuItem)sender;
            UI_Settings.Set_Visible_Channels(toolstrip_menu.Checked, 3);
            Update_UI();
        }

        private void Channel5ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem toolstrip_menu = (ToolStripMenuItem)sender;
            UI_Settings.Set_Visible_Channels(toolstrip_menu.Checked, 4);
            Update_UI();
        }

        private void Channel6ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem toolstrip_menu = (ToolStripMenuItem)sender;
            UI_Settings.Set_Visible_Channels(toolstrip_menu.Checked, 5);
            Update_UI();
        }

        private void Channel7ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem toolstrip_menu = (ToolStripMenuItem)sender;
            UI_Settings.Set_Visible_Channels(toolstrip_menu.Checked, 6);
            Update_UI();
        }

        private void CloseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Set_Chart_Color(Label label, int index)
        {
            Color color = label.BackColor;
            ColorDialog color_dialog = new();
            DialogResult result = color_dialog.ShowDialog();

            if (result == DialogResult.OK)
            {
                color = color_dialog.Color;
            }

            UI_Settings.Set_Color_Channels(color, index);
            Update_UI();
        }

        private void Lbl_color1_separate_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            Set_Chart_Color(label, 0);
        }

        private void Lbl_color2_separate_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            Set_Chart_Color(label, 1);
        }

        private void Lbl_color3_separate_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            Set_Chart_Color(label, 2);
        }

        private void Lbl_color4_separate_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            Set_Chart_Color(label, 3);
        }

        private void Lbl_color5_separate_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            Set_Chart_Color(label, 4);
        }

        private void Lbl_color6_separate_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            Set_Chart_Color(label, 5);
        }

        private void Lbl_color7_separate_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            Set_Chart_Color(label, 6);
        }

        private void Btn_zoom_in1_Click(object sender, EventArgs e)
        {
            Zoom_Chart(true, formsPlot1, formsPlot1.Plot.Axes.Bottom, formsPlot1.Plot.Axes.Left);
        }

        private void Btn_zoom_out1_Click(object sender, EventArgs e)
        {
            Zoom_Chart(false, formsPlot1, formsPlot1.Plot.Axes.Bottom, formsPlot1.Plot.Axes.Left);
        }

        private void Btn_move_up1_Click(object sender, EventArgs e)
        {
            Move_Chart(true, formsPlot1, formsPlot1.Plot.Axes.Bottom, formsPlot1.Plot.Axes.Left);
        }

        private void Btn_move_down1_Click(object sender, EventArgs e)
        {
            Move_Chart(false, formsPlot1, formsPlot1.Plot.Axes.Bottom, formsPlot1.Plot.Axes.Left);
        }

        private void Btn_scale1_Click(object sender, EventArgs e)
        {
            List<double> data = UI_Settings.Get_Data_Channels()[0];

            if (data.Count > 0)
            {
                Scale_Chart(formsPlot1, 1000, data, formsPlot1.Plot.Axes.Left);
            }
        }

        private void Btn_zoom_in2_Click(object sender, EventArgs e)
        {
            Zoom_Chart(true, formsPlot2, formsPlot2.Plot.Axes.Bottom, formsPlot2.Plot.Axes.Left);
        }

        private void Btn_zoom_out2_Click(object sender, EventArgs e)
        {
            Zoom_Chart(false, formsPlot2, formsPlot2.Plot.Axes.Bottom, formsPlot2.Plot.Axes.Left);
        }

        private void Btn_move_up2_Click(object sender, EventArgs e)
        {
            Move_Chart(true, formsPlot2, formsPlot2.Plot.Axes.Bottom, formsPlot2.Plot.Axes.Left);
        }

        private void Btn_move_down2_Click(object sender, EventArgs e)
        {
            Move_Chart(false, formsPlot2, formsPlot2.Plot.Axes.Bottom, formsPlot2.Plot.Axes.Left);
        }

        private void Btn_scale2_Click(object sender, EventArgs e)
        {
            List<double> data = UI_Settings.Get_Data_Channels()[1];

            if (data.Count > 0)
            {
                Scale_Chart(formsPlot2, 1000, data, formsPlot2.Plot.Axes.Left);
            }
        }

        private void Btn_zoom_in3_Click(object sender, EventArgs e)
        {
            Zoom_Chart(true, formsPlot3, formsPlot3.Plot.Axes.Bottom, formsPlot3.Plot.Axes.Left);
        }

        private void Btn_zoom_out3_Click(object sender, EventArgs e)
        {
            Zoom_Chart(false, formsPlot3, formsPlot3.Plot.Axes.Bottom, formsPlot3.Plot.Axes.Left);
        }

        private void Btn_move_up3_Click(object sender, EventArgs e)
        {
            Move_Chart(true, formsPlot3, formsPlot3.Plot.Axes.Bottom, formsPlot3.Plot.Axes.Left);
        }

        private void Btn_move_down3_Click(object sender, EventArgs e)
        {
            Move_Chart(false, formsPlot3, formsPlot3.Plot.Axes.Bottom, formsPlot3.Plot.Axes.Left);
        }

        private void Btn_scale3_Click(object sender, EventArgs e)
        {
            List<double> data = UI_Settings.Get_Data_Channels()[2];

            if (data.Count > 0)
            {
                Scale_Chart(formsPlot3, 1000, data, formsPlot3.Plot.Axes.Left);
            }
        }

        private void Btn_zoom_in4_Click(object sender, EventArgs e)
        {
            Zoom_Chart(true, formsPlot4, formsPlot4.Plot.Axes.Bottom, formsPlot4.Plot.Axes.Left);
        }

        private void Btn_zoom_out4_Click(object sender, EventArgs e)
        {
            Zoom_Chart(false, formsPlot4, formsPlot4.Plot.Axes.Bottom, formsPlot4.Plot.Axes.Left);
        }

        private void Btn_move_up4_Click(object sender, EventArgs e)
        {
            Move_Chart(true, formsPlot4, formsPlot4.Plot.Axes.Bottom, formsPlot4.Plot.Axes.Left);
        }

        private void Btn_move_down4_Click(object sender, EventArgs e)
        {
            Move_Chart(false, formsPlot4, formsPlot4.Plot.Axes.Bottom, formsPlot4.Plot.Axes.Left);
        }

        private void Btn_scale4_Click(object sender, EventArgs e)
        {
            List<double> data = UI_Settings.Get_Data_Channels()[3];

            if (data.Count > 0)
            {
                Scale_Chart(formsPlot4, 1000, data, formsPlot4.Plot.Axes.Left);
            }
        }

        private void Btn_zoom_in5_Click(object sender, EventArgs e)
        {
            Zoom_Chart(true, formsPlot5, formsPlot5.Plot.Axes.Bottom, formsPlot5.Plot.Axes.Left);
        }

        private void Btn_zoom_out5_Click(object sender, EventArgs e)
        {
            Zoom_Chart(false, formsPlot5, formsPlot5.Plot.Axes.Bottom, formsPlot5.Plot.Axes.Left);
        }

        private void Btn_move_up5_Click(object sender, EventArgs e)
        {
            Move_Chart(true, formsPlot5, formsPlot5.Plot.Axes.Bottom, formsPlot5.Plot.Axes.Left);
        }

        private void Btn_move_down5_Click(object sender, EventArgs e)
        {
            Move_Chart(false, formsPlot5, formsPlot5.Plot.Axes.Bottom, formsPlot5.Plot.Axes.Left);
        }

        private void Btn_scale5_Click(object sender, EventArgs e)
        {
            List<double> data = UI_Settings.Get_Data_Channels()[4];

            if (data.Count > 0)
            {
                Scale_Chart(formsPlot5, 1000, data, formsPlot5.Plot.Axes.Left);
            }
        }

        private void Btn_zoom_in6_Click(object sender, EventArgs e)
        {
            Zoom_Chart(true, formsPlot6, formsPlot6.Plot.Axes.Bottom, formsPlot6.Plot.Axes.Left);
        }

        private void Btn_zoom_out6_Click(object sender, EventArgs e)
        {
            Zoom_Chart(false, formsPlot6, formsPlot6.Plot.Axes.Bottom, formsPlot6.Plot.Axes.Left);
        }

        private void Btn_move_up6_Click(object sender, EventArgs e)
        {
            Move_Chart(true, formsPlot6, formsPlot6.Plot.Axes.Bottom, formsPlot6.Plot.Axes.Left);
        }

        private void Btn_move_down6_Click(object sender, EventArgs e)
        {
            Move_Chart(false, formsPlot6, formsPlot6.Plot.Axes.Bottom, formsPlot6.Plot.Axes.Left);
        }

        private void Btn_scale6_Click(object sender, EventArgs e)
        {
            List<double> data = UI_Settings.Get_Data_Channels()[5];

            if (data.Count > 0)
            {
                Scale_Chart(formsPlot6, 1000, data, formsPlot6.Plot.Axes.Left);
            }
        }

        private void Btn_zoom_in7_Click(object sender, EventArgs e)
        {
            Zoom_Chart(true, formsPlot7, formsPlot7.Plot.Axes.Bottom, formsPlot7.Plot.Axes.Left);
        }

        private void Btn_zoom_out7_Click(object sender, EventArgs e)
        {
            Zoom_Chart(false, formsPlot7, formsPlot7.Plot.Axes.Bottom, formsPlot7.Plot.Axes.Left);
        }

        private void Btn_move_up7_Click(object sender, EventArgs e)
        {
            Move_Chart(true, formsPlot7, formsPlot7.Plot.Axes.Bottom, formsPlot7.Plot.Axes.Left);
        }

        private void Btn_move_down7_Click(object sender, EventArgs e)
        {
            Move_Chart(false, formsPlot7, formsPlot7.Plot.Axes.Bottom, formsPlot7.Plot.Axes.Left);
        }

        private void Btn_scale7_Click(object sender, EventArgs e)
        {
            List<double> data = UI_Settings.Get_Data_Channels()[6];

            if (data.Count > 0)
            {
                Scale_Chart(formsPlot7, 1, data, formsPlot7.Plot.Axes.Left, 1, Vs7_Property_Separate);
            }
        }

        private void Scrollbar_Scroll(object sender, ScrollEventArgs e)
        {
            IPlotControl? chart = null;

            foreach (var item in UI_Settings.Get_Visible_Channels().Select((enable, index) => (enable, index)))
            {
                if (item.enable)
                {
                    chart = Chart_List_Separate[item.index];
                    break;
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

        private void Btn_compress_Click(object sender, EventArgs e)
        {
            IPlotControl? chart = null;

            foreach (var item in UI_Settings.Get_Visible_Channels().Select((enable, index) => (enable, index)))
            {
                if (item.enable)
                {
                    chart = Chart_List_Separate[item.index];
                    break;
                }
            }

            if (chart is null)
                return;

            AxisLimits axis_limit = chart.Plot.Axes.GetLimits();
            int count = UI_Settings.Get_Timeline_Data().Count;
            double x_ticks = axis_limit.XRange.Span / 8;
            double x_final_min = axis_limit.XRange.Min - x_ticks;
            double x_final_max = axis_limit.XRange.Max + x_ticks;
            double x_edge = Convert_To_OAdate(count);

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

        private void Btn_expand_Click(object sender, EventArgs e)
        {
            IPlotControl? chart = null;

            foreach (var item in UI_Settings.Get_Visible_Channels().Select((enable, index) => (enable, index)))
            {
                if (item.enable)
                {
                    chart = Chart_List_Separate[item.index];
                    break;
                }
            }

            if (chart is null)
                return;

            AxisLimits axis_limit = chart.Plot.Axes.GetLimits();
            int count = UI_Settings.Get_Timeline_Data().Count;
            double x_ticks = axis_limit.XRange.Span / 8;
            double x_final_min = axis_limit.XRange.Min + x_ticks;
            double x_final_max = axis_limit.XRange.Max - x_ticks;
            double x_edge = Convert_To_OAdate(count);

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

        private void ResetScaleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Tab_container.SelectedTab == Tab_separate)
            {
                foreach (Button button in Buttons.Where(btn => btn.Name.Contains("scale")))
                {
                    button.PerformClick();
                }
            }
            else
            {
                foreach (var channel in UI_Settings.Get_Data_Channels().Select((data, index) => (data, index)))
                {
                    if (channel.data.Count > 0)
                    {
                        if (channel.index == 6)
                        {
                            Scale_Chart(formsPlot8, 1, channel.data, Axis_List_Combine[channel.index], 1, Vs7_Property_Combine);
                        }
                        else
                        {
                            Scale_Chart(formsPlot8, 1000, channel.data, Axis_List_Combine[channel.index]);
                        }
                    }
                }
            }
        }

        private void SBPIndexMaskingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using Adv_View_Masking mask = new(Bin_Data.Sbp_Index_Masking_Property);
            DialogResult result = mask.ShowDialog();

            if (result == DialogResult.OK)
            {
                if (Vs7_Property_Separate is not null)
                {
                    formsPlot7.Plot.Remove(Vs7_Property_Separate);
                    Vs7_Property_Separate = formsPlot7.Plot.Add.VerticalSpan(mask.Masking_Property.Y1, mask.Masking_Property.Y2, System_Color_To_Scottplot_Color(mask.Masking_Property.Color));
                    Vs7_Property_Separate.IsVisible = mask.Masking_Property.IsVisible;
                    formsPlot7.Refresh();
                }

                if (Vs7_Property_Combine is not null)
                {
                    formsPlot8.Plot.Remove(Vs7_Property_Combine);
                    Vs7_Property_Combine = formsPlot8.Plot.Add.VerticalSpan(mask.Masking_Property.Y1, mask.Masking_Property.Y2, System_Color_To_Scottplot_Color(mask.Masking_Property.Color));
                    Vs7_Property_Combine.IsVisible = mask.Masking_Property.IsVisible;
                    Vs7_Property_Combine.Axes.YAxis = Axis_List_Combine[6];
                    formsPlot8.Refresh();
                }
            }
        }

        private void BINToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Bin_Data.Timeline.Count <= 0)
            {
                MessageBox.Show("No data to export.");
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
                using Adv_Export export = new(Bin_Data, save_file, Export_File_Type.bin);
                var result = export.ShowDialog();
            }
        }

        private void Btn_expand_combine_Click(object sender, EventArgs e)
        {
            IPlotControl? chart = formsPlot8;

            AxisLimits axis_limit = chart.Plot.Axes.GetLimits();
            int count = UI_Settings.Get_Timeline_Data().Count;
            double x_ticks = axis_limit.XRange.Span / 8;
            double x_final_min = axis_limit.XRange.Min + x_ticks;
            double x_final_max = axis_limit.XRange.Max - x_ticks;
            double x_edge = Convert_To_OAdate(count);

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

        private void Btn_compress_combine_Click(object sender, EventArgs e)
        {
            IPlotControl? chart = formsPlot8;

            AxisLimits axis_limit = chart.Plot.Axes.GetLimits();
            int count = UI_Settings.Get_Timeline_Data().Count;
            double x_ticks = axis_limit.XRange.Span / 8;
            double x_final_min = axis_limit.XRange.Min - x_ticks;
            double x_final_max = axis_limit.XRange.Max + x_ticks;
            double x_edge = Convert_To_OAdate(count);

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

        private void Select_Channel(RadioButton radio, int index, bool force_update = false)
        {
            if (Selected_Radio is not null && (Selected_Radio != radio || force_update))
            {
                radio.Checked = true;

                if (!force_update)
                    Selected_Radio.Checked = false;

                foreach (var obj in Plot_List_Combine)
                {
                    Type plot_type = obj.Item2;

                    if (plot_type == typeof(SignalXY))
                    {
                        SignalXY? plot = (SignalXY?)obj.Item1;

                        if (plot is not null)
                        {
                            plot.Axes.YAxis.IsVisible = false;
                        }
                    }
                    else if (plot_type == typeof(Scatter))
                    {
                        Scatter? plot = (Scatter?)obj.Item1;

                        if (plot is not null)
                        {
                            plot.Axes.YAxis.IsVisible = false;
                        }
                    }
                }

                var query = Plot_List_Combine.FindAll(x => x.Item3 == index);

                if (query.Count > 0)
                {
                    var obj = query.First();
                    Type plot_type = obj.Item2;

                    if (plot_type == typeof(SignalXY))
                    {
                        SignalXY? plot = (SignalXY?)obj.Item1;

                        if (plot is not null)
                        {
                            plot.Axes.YAxis.IsVisible = true;
                        }
                    }
                    else if (plot_type == typeof(Scatter))
                    {
                        Scatter? plot = (Scatter?)obj.Item1;

                        if (plot is not null)
                        {
                            plot.Axes.YAxis.IsVisible = true;
                        }
                    }
                }

                Selected_Channel = index;
                Selected_Radio = radio;
                Update_UI();
            }
        }

        private bool Channel_Has_Data()
        {
            if (Plot_List_Combine.Count > 0)
            {
                var query = Plot_List_Combine.Where(x => x.Item3 == Selected_Channel);

                return query.Any();
            }

            return false;
        }

        private void Btn_move_up_Click(object sender, EventArgs e)
        {
            Move_Chart(true, formsPlot8, formsPlot8.Plot.Axes.Bottom, Channel_Has_Data() ? Axis_List_Combine[Selected_Channel] : formsPlot8.Plot.Axes.Left);
        }

        private void Btn_move_down_Click(object sender, EventArgs e)
        {
            Move_Chart(false, formsPlot8, formsPlot8.Plot.Axes.Bottom, Channel_Has_Data() ? Axis_List_Combine[Selected_Channel] : formsPlot8.Plot.Axes.Left);
        }

        private void Btn_zoom_in_Click(object sender, EventArgs e)
        {
            Zoom_Chart(true, formsPlot8, formsPlot8.Plot.Axes.Bottom, Channel_Has_Data() ? Axis_List_Combine[Selected_Channel] : formsPlot8.Plot.Axes.Left);
        }

        private void Btn_zoom_out_Click(object sender, EventArgs e)
        {
            Zoom_Chart(false, formsPlot8, formsPlot8.Plot.Axes.Bottom, Channel_Has_Data() ? Axis_List_Combine[Selected_Channel] : formsPlot8.Plot.Axes.Left);
        }

        private void Btn_scale_Click(object sender, EventArgs e)
        {
            List<double> data = UI_Settings.Get_Data_Channels()[Selected_Channel];

            if (data.Count > 0)
            {
                int sample_rate = Selected_Channel == 6 ? 1 : 1000;
                int minor_tick = Selected_Channel == 6 ? 1 : 5;
                VerticalSpan? vertical_span = Selected_Channel == 6 ? Vs7_Property_Combine : null;

                Scale_Chart(formsPlot8, sample_rate, data, Axis_List_Combine[Selected_Channel], minor_tick, vertical_span);
            }
        }

        private void Lbl_color_combine1_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            Set_Chart_Color(label, 0);
        }

        private void Lbl_color_combine2_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            Set_Chart_Color(label, 1);
        }

        private void Lbl_color_combine3_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            Set_Chart_Color(label, 2);
        }

        private void Lbl_color_combine4_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            Set_Chart_Color(label, 3);
        }

        private void Lbl_color_combine5_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            Set_Chart_Color(label, 4);
        }

        private void Lbl_color_combine6_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            Set_Chart_Color(label, 5);
        }

        private void Lbl_color_combine7_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            Set_Chart_Color(label, 6);
        }

        private void Scrollbar_combine_Scroll(object sender, ScrollEventArgs e)
        {
            IPlotControl? chart = formsPlot8;

            AxisLimits axis_limit = chart.Plot.Axes.GetLimits();
            double min = Convert_To_OAdate(Scrollbar_combine.Value);
            double max = min + axis_limit.XRange.Span;

            chart.Plot.Axes.SetLimitsX(left: min, right: max);
            chart.Refresh();
        }

        private void Tab_container_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Selected_Radio is not null)
            {
                Select_Channel(Selected_Radio, Selected_Channel, true);
            }
        }

        private void CSVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Bin_Data.Timeline.Count <= 0)
            {
                MessageBox.Show("No data to export.");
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
                using Adv_Export export = new(Bin_Data, save_file, Export_File_Type.csv);
                var result = export.ShowDialog();
            }
        }

        private void LabChartTextToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Bin_Data.Timeline.Count <= 0)
            {
                MessageBox.Show("No data to export.");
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
                using Adv_Export export = new(Bin_Data, save_file, Export_File_Type.txt);
                var result = export.ShowDialog();
            }
        }

        private static void Set_Label_Visibility(bool visible, List<Text> txts, IPlotControl plot)
        {
            if (txts is not null && txts.Count > 0)
            {
                foreach (Text txt in txts)
                {
                    txt.IsVisible = visible;
                }

                plot.Refresh();
            }
        }

        private static void Set_Marker_Visibility(bool visible, Scatter? scatter, IPlotControl plot)
        {
            if (scatter is not null)
            {
                scatter.IsVisible = visible;
            }

            plot.Refresh();
        }



        private void MarkerPeak1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;

            if (Bin_Data is not null && Bin_Data.Timeline.Count > 2)
            {
                Set_Marker_Visibility(menu.Checked, Channel1_Peak, formsPlot1);

                if (UI_Settings.Get_Visible_Channels()[0])
                    Set_Marker_Visibility(menu.Checked, Channel1_Peak_Combine, formsPlot8);
            }
            else
            {
                menu.Checked = false;
            }
        }

        private void LabelPeak1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;

            if (Bin_Data is not null && Bin_Data.Timeline.Count > 2)
            {
                Set_Label_Visibility(menu.Checked, Channel1_Text, formsPlot1);

                if (UI_Settings.Get_Visible_Channels()[0])
                    Set_Label_Visibility(menu.Checked, Channel1_Text_Combine, formsPlot8);

            }
            else
            {
                menu.Checked = false;
            }
        }



        private void MarkerPeak2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;

            if (Bin_Data is not null && Bin_Data.Timeline.Count > 2)
            {
                Set_Marker_Visibility(menu.Checked, Channel2_Peak, formsPlot2);

                if (UI_Settings.Get_Visible_Channels()[1])
                    Set_Marker_Visibility(menu.Checked, Channel2_Peak_Combine, formsPlot8);
            }
            else
            {
                menu.Checked = false;
            }
        }

        private void MarkerLow2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;

            if (Bin_Data is not null && Bin_Data.Timeline.Count > 2)
            {
                Set_Marker_Visibility(menu.Checked, Channel2_Low, formsPlot2);

                if (UI_Settings.Get_Visible_Channels()[1])
                    Set_Marker_Visibility(menu.Checked, Channel2_Low_Combine, formsPlot8);
            }
            else
            {
                menu.Checked = false;
            }
        }

        private void MarkerPrev2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;

            if (Bin_Data is not null && Bin_Data.Timeline.Count > 2)
            {
                Set_Marker_Visibility(menu.Checked, Channel2_Prev, formsPlot2);

                if (UI_Settings.Get_Visible_Channels()[1])
                    Set_Marker_Visibility(menu.Checked, Channel2_Prev_Combine, formsPlot8);
            }
            else
            {
                menu.Checked = false;
            }
        }



        private void LabelPeak2ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;

            if (Bin_Data is not null && Bin_Data.Timeline.Count > 2)
            {
                Set_Label_Visibility(menu.Checked, Channel2_Peak_Text, formsPlot2);

                if (UI_Settings.Get_Visible_Channels()[1])
                    Set_Label_Visibility(menu.Checked, Channel2_Peak_Text_Combine, formsPlot8);
            }
            else
            {
                menu.Checked = false;
            }
        }

        private void LabelLow2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;

            if (Bin_Data is not null && Bin_Data.Timeline.Count > 2)
            {
                Set_Label_Visibility(menu.Checked, Channel2_Low_Text, formsPlot2);

                if (UI_Settings.Get_Visible_Channels()[1])
                    Set_Label_Visibility(menu.Checked, Channel2_Low_Text_Combine, formsPlot8);
            }
            else
            {
                menu.Checked = false;
            }
        }

        private void LabelPrev2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;

            if (Bin_Data is not null && Bin_Data.Timeline.Count > 2)
            {
                Set_Label_Visibility(menu.Checked, Channel2_Prev_Text, formsPlot2);

                if (UI_Settings.Get_Visible_Channels()[1])
                    Set_Label_Visibility(menu.Checked, Channel2_Prev_Text_Combine, formsPlot8);
            }
            else
            {
                menu.Checked = false;
            }
        }



        private void LabelPoint7ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;

            if (Bin_Data is not null && Bin_Data.Timeline.Count > 2)
            {
                Set_Label_Visibility(menu.Checked, Channel7_Text, formsPlot7);

                if (UI_Settings.Get_Visible_Channels()[6])
                    Set_Label_Visibility(menu.Checked, Channel7_Text_Combine, formsPlot8);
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
                foreach (ToolStripDropDownItem menu in MarkerToolStripMenuItem.DropDownItems)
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
                main_menu.Checked = false;
            }
        }

        private void HideAllMarkerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAllMarkerToolStripMenuItem.Checked = false;

            foreach (ToolStripDropDownItem menu in MarkerToolStripMenuItem.DropDownItems)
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
                foreach (ToolStripDropDownItem menu in LabelToolStripMenuItem.DropDownItems)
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
                main_menu.Checked = false;
            }
        }

        private void HideAllLabelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAllLabelToolStripMenuItem.Checked = false;

            foreach (ToolStripDropDownItem menu in LabelToolStripMenuItem.DropDownItems)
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

    [Serializable]
    public class UI_Property
    {
        private List<double> Timeline = new();
        private readonly List<string> Channel_Names = new() { "心電", "脈波", "FLOW", "WAVE FLOW", "Option-1", "Option-2", "SBP Index" };
        private readonly List<List<double>> Data_Channels = new() { Array.Empty<double>().ToList(), Array.Empty<double>().ToList(), Array.Empty<double>().ToList(), Array.Empty<double>().ToList(), Array.Empty<double>().ToList(), Array.Empty<double>().ToList(), Array.Empty<double>().ToList() };
        private readonly List<bool> Visible_Channels = new() { true, true, true, true, true, true, true };
        private readonly List<Color> Color_Channels = new() { Color.Green, Color.DarkOliveGreen, Color.Red, Color.Purple, Color.Orange, Color.Brown, Color.Blue };
        private Vertical_Span_Property Masking_Property = new();

        public int Get_Visible_Channels_Count() { return Visible_Channels.Count; }
        public int Get_Timeline_Seconds() { return Timeline.Count / 1000; }
        public List<double> Get_Timeline_Data() { return Timeline; }
        public List<List<double>> Get_Data_Channels() { return Data_Channels; }
        public List<string> Get_Channel_Names() { return Channel_Names; }
        public List<bool> Get_Visible_Channels() { return Visible_Channels; }
        public List<Color> Get_Visible_Channels_Color() {  return Color_Channels; }
        public Vertical_Span_Property Get_Masking_Property() { return Masking_Property; }

        public void Set_Channel_Names(string name, int index)
        {
            Channel_Names[index] = name;
        }

        public void Set_Timeline(List<double> data)
        {
            Timeline = data;
        }

        public void Set_Data_Channels(List<double> data, int index)
        {
            Data_Channels[index] = data;
        }

        public void Set_Visible_Channels(bool state, int index)
        {
            Visible_Channels[index] = state;
        }

        public void Set_Color_Channels(Color color, int index)
        {
            Color_Channels[index] = color;
        }

        public void Set_Masking_Property(Vertical_Span_Property masking_property)
        {
            Masking_Property = masking_property;
        }
    }
}