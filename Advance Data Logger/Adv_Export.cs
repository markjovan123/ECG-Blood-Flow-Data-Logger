using System.IO.Compression;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Diagnostics;
using SkiaSharp;
using System.Runtime.InteropServices;

namespace Advance_Data_Logger
{
    public partial class Adv_Export : Form
    {
        public bool Result { get; set; } = false;
        private static SaveFileDialog? Save_File { get; set; }
        private static Data_Logger_Output? Data_Output { get; set; } = new();
        private static Export_File_Type Export_Type { get; set; } = Export_File_Type.bin;

        public Adv_Export(Data_Logger_Output? output = null, SaveFileDialog? save_file = null, Export_File_Type? export_type = null)
        {
            InitializeComponent();
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            Data_Output = output;
            Save_File = save_file;

            if (export_type is not null)
            {
                Export_Type = (Export_File_Type)export_type;
            }
        }

        private async void Adv_Export_Load(object sender, EventArgs e)
        {
            Text += " " + Export_Type;
            CenterToParent();
            await Task.Delay(500);
            Begin_Export();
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

        public async Task<bool> Export_Data(Export_File_Type file_type, Data_Logger_Output output, SaveFileDialog save_file)
        {
            bool successful = false;
            int buffer_size = 1024 * 1024 * 32;

            switch (file_type)
            {
                case Export_File_Type.bin:
                    try
                    {
                        await Task.Run(() =>
                        {
                            using MemoryStream ms = new();
                            BinaryFormatter bf = new();
                            bf.Serialize(ms, output);
                            ms.Seek(0, SeekOrigin.Begin);

                            using Stream stream = File.Open(save_file.FileName, FileMode.Create, FileAccess.ReadWrite, FileShare.None);
                            using GZipStream zs = new(stream, CompressionMode.Compress);

                            int size = 4096;
                            byte[] buffer = new byte[size];
                            int bytesRead;

                            while ((bytesRead = ms.Read(buffer, 0, buffer.Length)) > 0)
                            {
                                if (Cancel_Flag)
                                {
                                    break;
                                }

                                zs.Write(buffer, 0, bytesRead);

                                Invoke(() =>
                                {
                                    Progress_bar.Value = (int)(ms.Position / size * 100 / (ms.Length / size));
                                });
                            }
                        });

                        Adv_Main.Write_Logs($"{save_file.FileName} successfully exported", Global_Variables.Log_Form);
                        successful = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Exception: {ex.Message}");
                        Adv_Main.Write_Logs($"Exception: {ex.Message}", Global_Variables.Log_Form);
                    }
                    break;
                case Export_File_Type.csv:
                    try
                    {
                        using FileStream fs = new(save_file.FileName, FileMode.Create, FileAccess.Write, FileShare.None, buffer_size, true);
                        List<string> csv_header = output.Channel_Names;
                        StringBuilder csv = new();
                        string delimeter = ",";
                        int current_time = (int)output.Timestamp.TimeOfDay.TotalSeconds;

                        List<List<double>> channel_list = new()
                        {
                            output.Channel1,
                            output.Channel2,
                            output.Channel3,
                            output.Channel4,
                            output.Channel5,
                            output.Channel6
                        };

                        csv.Append("Real Time,Time,");
                        csv.AppendJoin(delimeter, csv_header);
                        csv.Append(",SBP Index Time,前R time,FLOW 最下点 time,FLOW 最上点 time,RR,C,TU");

                        using StreamWriter sw = new(fs, Encoding.GetEncoding(932));
                        await sw.WriteLineAsync(csv.ToString());

                        for (int i = 0; i < output.Timeline.Count; i++)
                        {
                            if (Cancel_Flag)
                            {
                                break;
                            }

                            StringBuilder str_body = new();
                            str_body.Append($"{output.Timeline[i] + current_time},{output.Timeline[i]}");

                            foreach (List<double> channel in channel_list)
                            {
                                if (channel.Count > 0)
                                {
                                    str_body.Append($",{channel[i]}");
                                }
                                else
                                {
                                    str_body.Append(',');
                                }
                            }

                            if (output.Sbp_Index_Value.Count > i)
                            {
                                str_body.Append($",{output.Sbp_Index_Value[i]}");
                            }
                            else
                            {
                                str_body.Append(',');
                            }

                            if (output.Sbp_Index_Timeline.Count > i)
                            {
                                str_body.Append($",{output.Sbp_Index_Timeline[i]}");
                            }
                            else
                            {
                                str_body.Append(',');
                            }

                            if (output.GetType().GetProperty("R_Prev_Time") is not null)
                            {
                                if (output.R_Prev_Time.Count > i)
                                {
                                    str_body.Append($",{output.R_Prev_Time[i]}");
                                }
                                else
                                {
                                    str_body.Append($",");
                                }
                            }

                            if (output.GetType().GetProperty("Flow_Down_Time") is not null)
                            {
                                if (output.R_Prev_Time.Count > i)
                                {
                                    str_body.Append($",{output.Flow_Down_Time[i]}");
                                }
                                else
                                {
                                    str_body.Append($",");
                                }
                            }

                            if (output.GetType().GetProperty("Flow_Up_Time") is not null)
                            {
                                if (output.R_Prev_Time.Count > i)
                                {
                                    str_body.Append($",{output.Flow_Up_Time[i]}");
                                }
                                else
                                {
                                    str_body.Append($",");
                                }
                            }

                            if (output.GetType().GetProperty("RR") is not null)
                            {
                                if (output.R_Prev_Time.Count > i)
                                {
                                    str_body.Append($",{output.RR[i]}");
                                }
                                else
                                {
                                    str_body.Append($",");
                                }
                            }

                            if (output.GetType().GetProperty("C") is not null)
                            {
                                if (output.R_Prev_Time.Count > i)
                                {
                                    str_body.Append($",{output.C[i]}");
                                }
                                else
                                {
                                    str_body.Append($",");
                                }
                            }

                            if (output.GetType().GetProperty("Tu") is not null)
                            {
                                if (output.R_Prev_Time.Count > i)
                                {
                                    str_body.Append($",{output.Tu[i]}");
                                }
                            }

                            await sw.WriteLineAsync(str_body.ToString());

                            Invoke(() =>
                            {
                                Progress_bar.Value = i * 100 / output.Timeline.Count;
                            });

                            if (i % 10000 == 0) // Adjust the frequency as needed
                            {
                                Application.DoEvents(); // Process pending messages to keep UI responsive
                            }
                        }

                        successful = true;
                    }
                    catch (Exception ex)
                    {
                        Adv_Main.Write_Logs($"Exception: {ex.Message}", Global_Variables.Log_Form);
                    }

                    break;
                case Export_File_Type.txt:
                    try
                    {
                        using FileStream fs = new(save_file.FileName, FileMode.Create, FileAccess.Write, FileShare.None, buffer_size, true);
                        List<string> csv_header = output.Channel_Names;
                        List<string> range = new();
                        StringBuilder str_header = new();
                        string delimeter = "\t";
                        int sbp_index_counter = 0;
                        int current_time = (int)output.Timestamp.TimeOfDay.TotalSeconds;

                        List<List<double>> channel_list = new()
                        {
                            output.Channel1,
                            output.Channel2,
                            output.Channel3,
                            output.Channel4,
                            output.Channel5,
                            output.Channel6
                        };

                        //LabChart Meta header
                        str_header.Append($"Interval=\t{output.Timeline[1]} s");
                        str_header.AppendLine();
                        str_header.Append($"ExcelDateTime=\t{Convert_To_OAdate(output.Timeline.Count)}\t{DateTime.FromOADate(Convert_To_OAdate(output.Timeline.Count)):MM/dd/yyyy HH:mm:ss.ffffff}");
                        str_header.AppendLine();
                        str_header.Append("TimeFormat=\tTimeofDay");
                        str_header.AppendLine();
                        str_header.Append("DateFormat=\t");
                        str_header.AppendLine();
                        str_header.Append("ChannelTitle=\t");
                        str_header.AppendJoin(delimeter, csv_header);
                        str_header.AppendLine();
                        str_header.Append("Range=\t");

                        for (int i = 0; i < csv_header.Count; i++)
                        {
                            range.Add("5.000 V");
                        }

                        str_header.AppendJoin(delimeter, range);

                        using StreamWriter sw = new(fs, Encoding.GetEncoding(932));
                        await sw.WriteLineAsync(str_header);

                        for (int i = 0; i < output.Timeline.Count; i++)
                        {
                            if (Cancel_Flag)
                            {
                                break;
                            }

                            StringBuilder str_body = new();

                            str_body.Append($"{output.Timeline[i] + current_time}");

                            foreach (List<double> channel in channel_list)
                            {
                                if (channel.Count > 0)
                                {
                                    str_body.Append($"\t{channel[i]}");
                                }
                                else
                                {
                                    str_body.Append("\tNaN");
                                }
                            }

                            if (output.Sbp_Index_Timeline.Count > sbp_index_counter)
                            {
                                if (output.Timeline[i] == output.Sbp_Index_Timeline[sbp_index_counter])
                                {
                                    str_body.Append($"\t{output.Sbp_Index_Value[sbp_index_counter]}");
                                    sbp_index_counter++;
                                }
                                else
                                {
                                    str_body.Append("\tNaN");
                                }
                            }
                            else
                            {
                                str_body.Append("\tNaN");
                            }

                            await sw.WriteLineAsync(str_body);

                            Invoke(() =>
                            {
                                Progress_bar.Value = i * 100 / output.Timeline.Count;
                            });

                            if (i % 10000 == 0) // Adjust the frequency as needed
                            {
                                Application.DoEvents(); // Process pending messages to keep UI responsive
                            }
                        }

                        successful = true;

                    }
                    catch (Exception ex)
                    {
                        Adv_Main.Write_Logs($"Exception: {ex.Message}", Global_Variables.Log_Form);
                    }
                    break;
            }

            return successful;
        }

        bool Cancel_Flag = false;

        private void Btn_cancel_Click(object sender, EventArgs e)
        {
            Cancel_Flag = true;
        }

        private async void Begin_Export()
        {
            if (Save_File is not null)
            {
                if (Data_Output is not null)
                {
                    bool success = await Export_Data(Export_Type, Data_Output, Save_File);
                    Result = success;

                    if (success)
                    {
                        if (!Cancel_Flag)
                        {
                            MessageBox.Show($"File successfully exported in : {Save_File.FileName}");
                            Adv_Main.Open_File_Location(Path.GetDirectoryName(Save_File.FileName));
                        }
                    }
                }
            }
            Close();
        }
    }
}
