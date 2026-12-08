using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using HslCommunication;
using HslCommunication.Core.Device;
using HslCommunication.Profinet.Melsec;

namespace PlcDataSimulator
{
    /// <summary>
    /// PLC 数据模拟器：内嵌虚拟PLC服务器(三菱MC/西门子S7/欧姆龙FINS/ModbusTCP)，
    /// 加载"数据表"XML点位，一键把模拟数据写入服务器缓冲区，
    /// 客户端程序(产线MES/上位机)连接本工具端口即可联调读取。
    ///
    /// 双击运行 → 打开界面操作（启动服务器 → 写入全部）。
    /// 静默模式（供脚本/回归测试）：PlcDataSimulator.exe --auto <xml路径> [--ip 127.0.0.1] [--port 6000]
    ///   连接外部虚拟服务器写入，结果写入 exe 目录下 PlcDataSimulator_auto.log，退出码 0=全部成功。
    /// 自包含回归：--auto <xml> --selftest（自动起内嵌服务器→写入→停止，不依赖外部服务器）。
    /// </summary>
    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            if (args.Length >= 1 && args[0] == "--auto")
                return RunAuto(args);

            // --uitest <日志路径>: 界面自测——真实UI线程触发 连接测试/启动服务器/写入全部 按钮事件，结果落盘后自动退出
            if (args.Length >= 1 && args[0] == "--uitest")
            {
                string uiTestLog = args.Length >= 2
                    ? args[1]
                    : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PlcDataSimulator_uitest.log");
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                MainForm form = new MainForm();
                form.StartUiSmokeTest(uiTestLog, SimulatorCore.FindFreePort(16200));
                Application.Run(form);
                return 0;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
            return 0;
        }

        /// <summary>静默模式：连接 → 写入 → 回读 → 结果落盘 → 退出</summary>
        private static int RunAuto(string[] args)
        {
            string xmlPath = null;
            string ip = "127.0.0.1";
            string type = null;   // --type mc|s7|fins|modbus，缺省取XML DeviceType，再缺省 mc
            string cpu = "S1200"; // --cpu 仅S7有效
            int port = 0;
            bool portGiven = false;
            bool saveCheck = false; // --savecheck: 写入后做"保存XML→重新解析→逐字段对比"往返自检
            bool selfTest = false;  // --selftest: 起内嵌虚拟服务器→写入→停止，自包含回归不依赖外部服务器
            for (int i = 1; i < args.Length; i++)
            {
                string a = args[i];
                if (a == "--ip" && i + 1 < args.Length) ip = args[++i];
                else if (a == "--port" && i + 1 < args.Length) { int.TryParse(args[++i], out port); portGiven = true; }
                else if (a == "--type" && i + 1 < args.Length) type = args[++i];
                else if (a == "--cpu" && i + 1 < args.Length) cpu = args[++i];
                else if (a == "--savecheck") saveCheck = true;
                else if (a == "--selftest") selfTest = true;
                else xmlPath = a;
            }

            StringBuilder log = new StringBuilder();
            int exitCode;
            DeviceTcpNet device = null;
            DeviceServer selfServer = null;
            try
            {
                if (string.IsNullOrEmpty(xmlPath))
                {
                    log.AppendLine("[错误] --auto 模式必须给出XML路径");
                    exitCode = 1;
                }
                else if (!File.Exists(xmlPath))
                {
                    log.AppendLine("[错误] 找不到XML文件: " + xmlPath);
                    exitCode = 1;
                }
                else
                {
                    if (string.IsNullOrEmpty(type)) type = SimulatorCore.GetXmlDeviceType(xmlPath);
                    if (string.IsNullOrEmpty(type)) type = "mc";
                    type = SimulatorCore.DeviceTypeKey(type);
                    if (!portGiven) port = SimulatorCore.DefaultPort(type);
                    log.AppendLine("设备类型: " + type + (type == "s7" ? " (CPU:" + cpu + ")" : "") + "  端口: " + port);

                    List<PointItem> items = SimulatorCore.ParseXml(xmlPath);
                    log.AppendLine("解析到 " + items.Count + " 个点位: " + xmlPath);

                    if (selfTest)
                    {
                        // 自包含回归：起内嵌虚拟服务器 → 客户端连本机 → 写入 → 停止
                        int sport = SimulatorCore.FindFreePort(16100);
                        selfServer = SimulatorCore.CreateServer(type);
                        selfServer.ServerStart(sport);
                        log.AppendLine("[自测] 内嵌虚拟服务器[" + type + "]已启动 127.0.0.1:" + sport);
                        ip = "127.0.0.1";
                        port = sport;
                    }

                    device = SimulatorCore.CreateDevice(type, ip, port, cpu);
                    OperateResult connect = device.ConnectServer();
                    if (!connect.IsSuccess)
                    {
                        log.AppendLine("[错误] 连接虚拟服务器 " + ip + ":" + port + " 失败: " + connect.Message);
                        exitCode = 2;
                    }
                    else
                    {
                        log.AppendLine("已连接 " + ip + ":" + port);
                        int[] stat = SimulatorCore.WriteAll(device, items, s => log.AppendLine(s));
                        log.AppendLine("完成: 写入成功 " + stat[0] + " / 失败 " + stat[1] + " / 跳过 " + stat[2]);
                        exitCode = stat[1] == 0 ? 0 : 3;

                        if (saveCheck)
                        {
                            string tmp = xmlPath + ".roundtrip.tmp";
                            try
                            {
                                SimulatorCore.SaveItemsToXml(tmp, items, type, SimulatorCore.GetXmlInterval(xmlPath));
                                List<PointItem> re = SimulatorCore.ParseXml(tmp);
                                bool same = re.Count == items.Count;
                                if (same)
                                {
                                    for (int i = 0; i < items.Count; i++)
                                    {
                                        PointItem a = items[i], b = re[i];
                                        if (a.Name != b.Name || a.Address != b.Address || a.DataTypeCode != b.DataTypeCode ||
                                            a.Length != b.Length || a.StringEncoding != b.StringEncoding || a.Value != b.Value)
                                        {
                                            log.AppendLine("[往返差异] #" + (i + 1) + " " + a.Name + " -> " + b.Name + "/" + b.Address + "/" + b.DataTypeCode + "/L" + b.Length + "/" + b.StringEncoding + "/" + b.Value);
                                            same = false;
                                        }
                                    }
                                }
                                log.AppendLine(same
                                    ? "[往返自检通过] 保存XML→重新解析 " + re.Count + " 个点位，逐字段一致"
                                    : "[往返自检失败] 保存与解析不一致");
                                if (!same && exitCode == 0) exitCode = 5;
                            }
                            catch (Exception exs)
                            {
                                log.AppendLine("[往返自检异常] " + exs.Message);
                                if (exitCode == 0) exitCode = 5;
                            }
                            finally
                            {
                                try { File.Delete(tmp); } catch { }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.AppendLine("[异常] " + ex);
                exitCode = 4;
            }
            finally
            {
                if (device != null) device.ConnectClose();
                if (selfServer != null) { try { selfServer.ServerClose(); } catch { } }
                try
                {
                    string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PlcDataSimulator_auto.log");
                    File.WriteAllText(logPath, log.ToString(), Encoding.UTF8);
                }
                catch { }
            }
            return exitCode;
        }
    }
}
