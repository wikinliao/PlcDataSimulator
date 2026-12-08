using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using HslCommunication;
using HslCommunication.Core;
using HslCommunication.Core.Device;
using HslCommunication.ModBus;
using HslCommunication.Profinet.Melsec;
using HslCommunication.Profinet.Omron;
using HslCommunication.Profinet.Siemens;

namespace PlcDataSimulator
{
    /// <summary>数据表里的一个点位</summary>
    internal class PointItem
    {
        public string Name;
        public string Address;
        public string DataTypeCode;
        public string StringEncoding;
        public int Length;
        public string Value;
        public string ReadBack;
        public string Status;
    }

    /// <summary>解析 XML 与读写逻辑（界面版和 --auto 静默模式共用）</summary>
    internal static class SimulatorCore
    {
        /// <summary>解析"数据表"格式 XML（DataTable/DataTableItem），收集所有带 Address 的点位</summary>
        public static List<PointItem> ParseXml(string path)
        {
            List<PointItem> list = new List<PointItem>();
            XElement root = XElement.Parse(System.IO.File.ReadAllText(path, Encoding.UTF8));
            foreach (XElement e in root.Elements("DataTableItem"))
            {
                PointItem it = new PointItem();
                it.Name = (string)e.Attribute("Name") ?? "";
                it.Address = (string)e.Attribute("Address") ?? "";
                it.DataTypeCode = ((string)e.Attribute("DataTypeCode") ?? "").ToLower();
                it.StringEncoding = (string)e.Attribute("StringEncoding") ?? "ASCII";
                it.Length = (int?)e.Attribute("Length") ?? -1;
                it.Value = (string)e.Attribute("Value") ?? "";

                if (string.IsNullOrEmpty(it.Address)) continue;
                if (string.IsNullOrEmpty(it.DataTypeCode)) continue;
                list.Add(it);
            }
            return list;
        }

        /// <summary>
        /// 设备工厂：mc=三菱MC(Qna-3E)，s7=西门子S7(cpu: S1200/S1500/S300/S400/S200Smart/S200)，
        /// fins=欧姆龙FINS(D区)，modbus=ModbusTCP(站号1)。统一返回 DeviceTcpNet，读写走 IReadWriteNet。
        /// </summary>
        public static DeviceTcpNet CreateDevice(string type, string ip, int port, string cpu)
        {
            switch (DeviceTypeKey(type))
            {
                case "s7":
                    SiemensS7Net s7 = new SiemensS7Net(ParseS7Cpu(cpu), ip);
                    s7.Port = port;
                    s7.ConnectTimeOut = 5000;
                    s7.ReceiveTimeOut = 3000;
                    s7.SetPersistentConnection();
                    return s7;
                case "fins":
                    OmronFinsNet fins = new OmronFinsNet(ip, port);
                    fins.ConnectTimeOut = 5000;
                    fins.ReceiveTimeOut = 3000;
                    fins.SetPersistentConnection();
                    return fins;
                case "modbus":
                    ModbusTcpNet mb = new ModbusTcpNet(ip, port, 0x01);
                    mb.ConnectTimeOut = 5000;
                    mb.ReceiveTimeOut = 3000;
                    mb.SetPersistentConnection();
                    return mb;
                case "mc":
                default:
                    MelsecMcNet mc = new MelsecMcNet(ip, port);
                    mc.ConnectTimeOut = 5000;
                    mc.ReceiveTimeOut = 3000;
                    mc.SetPersistentConnection();
                    return mc;
            }
        }

        /// <summary>设备类型关键字归一化：mc/s7/fins/modbus（兼容中文名）</summary>
        public static string DeviceTypeKey(string type)
        {
            string t = (type ?? "mc").Trim().ToLower();
            if (t.Contains("西门子") || t == "s7") return "s7";
            if (t.Contains("欧姆龙") || t == "fins") return "fins";
            if (t.Contains("modbus")) return "modbus";
            if (t.Contains("三菱") || t == "mc") return "mc";
            return t;
        }

        /// <summary>各协议默认端口</summary>
        public static int DefaultPort(string type)
        {
            switch (DeviceTypeKey(type))
            {
                case "s7": return 102;
                case "fins": return 9600;
                case "modbus": return 502;
                default: return 6000;
            }
        }

        /// <summary>
        /// 虚拟服务器工厂：与客户端设备一一对应（起什么服务器就连什么客户端）。
        /// mc=三菱MC(Qna-3E)，s7=西门子S7，fins=欧姆龙FINS，modbus=ModbusTCP。
        /// </summary>
        public static DeviceServer CreateServer(string type)
        {
            switch (DeviceTypeKey(type))
            {
                case "s7": return new SiemensS7Server();
                case "fins": return new OmronFinsServer();
                case "modbus": return new ModbusTcpServer();
                default: return new MelsecMcServer();
            }
        }

        /// <summary>在 fromPort 起始的 20 个端口里找一个空闲端口（内嵌服务器自测用）</summary>
        public static int FindFreePort(int fromPort)
        {
            for (int p = fromPort; p < fromPort + 20; p++)
            {
                try
                {
                    var probe = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, p);
                    probe.Start();
                    probe.Stop();
                    return p;
                }
                catch { }
            }
            return fromPort;
        }

        private static SiemensPLCS ParseS7Cpu(string cpu)
        {
            switch ((cpu ?? "S1200").Trim().ToUpper())
            {
                case "S1500": return SiemensPLCS.S1500;
                case "S300": return SiemensPLCS.S300;
                case "S400": return SiemensPLCS.S400;
                case "S200SMART": return SiemensPLCS.S200Smart;
                case "S200": return SiemensPLCS.S200;
                default: return SiemensPLCS.S1200;
            }
        }

        /// <summary>读取XML根节点 DeviceType 属性（如 DeviceType="西门子S7"），无则返回 null</summary>
        public static string GetXmlDeviceType(string path)
        {
            try
            {
                XElement root = XElement.Parse(System.IO.File.ReadAllText(path, Encoding.UTF8));
                string v = (string)root.Attribute("DeviceType");
                return string.IsNullOrEmpty(v) ? null : v;
            }
            catch { return null; }
        }

        /// <summary>读取XML根节点 Interval 属性（刷新间隔毫秒），无或非法返回 1000</summary>
        public static int GetXmlInterval(string path)
        {
            try
            {
                XElement root = XElement.Parse(System.IO.File.ReadAllText(path, Encoding.UTF8));
                int v = (int?)root.Attribute("Interval") ?? 1000;
                return v > 0 ? v : 1000;
            }
            catch { return 1000; }
        }

        /// <summary>
        /// 把点位列表保存为 Demo"数据表"兼容格式（UTF-8 带 BOM）。
        /// deviceType 写入根节点 DeviceType 属性；字符串点位写 Length/StringEncoding。
        /// </summary>
        public static void SaveItemsToXml(string path, List<PointItem> items, string deviceType, int interval)
        {
            XElement root = new XElement("DataTable", new XAttribute("Interval", interval > 0 ? interval : 1000));
            if (!string.IsNullOrEmpty(deviceType)) root.SetAttributeValue("DeviceType", deviceType);

            foreach (PointItem it in items)
            {
                XElement e = new XElement("DataTableItem",
                    new XAttribute("Name", it.Name ?? ""),
                    new XAttribute("Address", it.Address ?? ""),
                    new XAttribute("DataTypeCode", it.DataTypeCode ?? ""));
                if (it.Length > 0) e.SetAttributeValue("Length", it.Length);
                if ((it.DataTypeCode ?? "") == "string")
                    e.SetAttributeValue("StringEncoding", string.IsNullOrEmpty(it.StringEncoding) ? "ASCII" : it.StringEncoding);
                e.SetAttributeValue("Value", it.Value ?? "");
                root.Add(e);
            }

            XDocument doc = new XDocument(new XDeclaration("1.0", "utf-8", null), root);
            System.IO.File.WriteAllText(path, doc.Declaration + Environment.NewLine + root, new UTF8Encoding(true));
        }

        /// <summary>按数据类型把 Value 写入地址。字符串按 Length 补齐/截断后写入，避免读回时带尾巴。</summary>
        public static OperateResult WriteItem(IReadWriteNet device, PointItem it)
        {
            string v = it.Value;
            if (string.IsNullOrEmpty(v)) return OperateResult.CreateSuccessResult();

            try
            {
                if (it.Length > 0 && it.DataTypeCode != "string")
                    return WriteArray(device, it);

                switch (it.DataTypeCode)
                {
                    case "bool": return device.Write(it.Address, ParseBool(v));
                    case "short": return device.Write(it.Address, short.Parse(v));
                    case "ushort": return device.Write(it.Address, ushort.Parse(v));
                    case "int": return device.Write(it.Address, int.Parse(v));
                    case "uint": return device.Write(it.Address, uint.Parse(v));
                    case "long": return device.Write(it.Address, long.Parse(v));
                    case "ulong": return device.Write(it.Address, ulong.Parse(v));
                    case "float": return device.Write(it.Address, float.Parse(v));
                    case "double": return device.Write(it.Address, double.Parse(v));
                    case "string":
                        {
                            string s = v;
                            if (it.Length > 0)
                            {
                                if (s.Length > it.Length) s = s.Substring(0, it.Length);
                                else s = s.PadRight(it.Length, '\0');
                            }
                            return device.Write(it.Address, s, GetEncoding(it.StringEncoding));
                        }
                    default:
                        return new OperateResult("不支持的数据类型: " + it.DataTypeCode);
                }
            }
            catch (Exception ex)
            {
                return new OperateResult("值[" + v + "]转换为 " + it.DataTypeCode + " 失败: " + ex.Message);
            }
        }

        /// <summary>数值数组写入：Value 用英文逗号分隔，如 "1,2,3"</summary>
        private static OperateResult WriteArray(IReadWriteNet device, PointItem it)
        {
            string[] parts = it.Value.Split(',');
            try
            {
                switch (it.DataTypeCode)
                {
                    case "short": { short[] a = parts.Select(s => short.Parse(s.Trim())).ToArray(); return device.Write(it.Address, a); }
                    case "ushort": { ushort[] a = parts.Select(s => ushort.Parse(s.Trim())).ToArray(); return device.Write(it.Address, a); }
                    case "int": { int[] a = parts.Select(s => int.Parse(s.Trim())).ToArray(); return device.Write(it.Address, a); }
                    case "uint": { uint[] a = parts.Select(s => uint.Parse(s.Trim())).ToArray(); return device.Write(it.Address, a); }
                    case "long": { long[] a = parts.Select(s => long.Parse(s.Trim())).ToArray(); return device.Write(it.Address, a); }
                    case "ulong": { ulong[] a = parts.Select(s => ulong.Parse(s.Trim())).ToArray(); return device.Write(it.Address, a); }
                    case "float": { float[] a = parts.Select(s => float.Parse(s.Trim())).ToArray(); return device.Write(it.Address, a); }
                    case "double": { double[] a = parts.Select(s => double.Parse(s.Trim())).ToArray(); return device.Write(it.Address, a); }
                    default: return new OperateResult("不支持的数组类型: " + it.DataTypeCode);
                }
            }
            catch (Exception ex)
            {
                return new OperateResult("数组值转换失败: " + ex.Message);
            }
        }

        /// <summary>回读单个点位当前值（字符串截掉尾部\0后显示纯文本），结果同时写入 it.ReadBack</summary>
        public static string ReadBack(IReadWriteNet device, PointItem it)
        {
            string result;
            try
            {
                switch (it.DataTypeCode)
                {
                    case "bool": { OperateResult<bool> r = device.ReadBool(it.Address); result = r.IsSuccess ? r.Content.ToString() : "读取失败: " + r.Message; break; }
                    case "short": { OperateResult<short> r = device.ReadInt16(it.Address); result = r.IsSuccess ? r.Content.ToString() : "读取失败: " + r.Message; break; }
                    case "ushort": { OperateResult<ushort> r = device.ReadUInt16(it.Address); result = r.IsSuccess ? r.Content.ToString() : "读取失败: " + r.Message; break; }
                    case "int": { OperateResult<int> r = device.ReadInt32(it.Address); result = r.IsSuccess ? r.Content.ToString() : "读取失败: " + r.Message; break; }
                    case "uint": { OperateResult<uint> r = device.ReadUInt32(it.Address); result = r.IsSuccess ? r.Content.ToString() : "读取失败: " + r.Message; break; }
                    case "long": { OperateResult<long> r = device.ReadInt64(it.Address); result = r.IsSuccess ? r.Content.ToString() : "读取失败: " + r.Message; break; }
                    case "ulong": { OperateResult<ulong> r = device.ReadUInt64(it.Address); result = r.IsSuccess ? r.Content.ToString() : "读取失败: " + r.Message; break; }
                    case "float": { OperateResult<float> r = device.ReadFloat(it.Address); result = r.IsSuccess ? r.Content.ToString() : "读取失败: " + r.Message; break; }
                    case "double": { OperateResult<double> r = device.ReadDouble(it.Address); result = r.IsSuccess ? r.Content.ToString() : "读取失败: " + r.Message; break; }
                    case "string":
                        {
                            if (it.Length <= 0) { result = "(无Length,跳过回读)"; break; }
                            if (device is MelsecMcNet)
                            {
                                // 三菱的 Read(address, length) 中 length 按"字(2字节)"计数，字符串按 Length 字节取原始数据再解码
                                ushort words = (ushort)((it.Length + 1) / 2);
                                OperateResult<byte[]> rb = device.Read(it.Address, words);
                                if (!rb.IsSuccess) { result = "读取失败: " + rb.Message; break; }
                                byte[] raw = rb.Content;
                                if (raw != null && raw.Length > it.Length) Array.Resize(ref raw, it.Length);
                                result = raw == null ? "" : GetEncoding(it.StringEncoding).GetString(raw).TrimEnd('\0');
                            }
                            else
                            {
                                // 其他协议(S7/FINS/Modbus)交给 HSL 各自的字符串语义处理
                                OperateResult<string> rs = device.ReadString(it.Address, (ushort)it.Length, GetEncoding(it.StringEncoding));
                                result = rs.IsSuccess ? rs.Content.TrimEnd('\0') : "读取失败: " + rs.Message;
                            }
                            break;
                        }
                    default: result = "未知类型"; break;
                }
            }
            catch (Exception ex)
            {
                result = "回读异常: " + ex.Message;
            }
            it.ReadBack = result;
            return result;
        }

        /// <summary>批量写入+回读。返回 {成功数, 失败数, 跳过数}</summary>
        public static int[] WriteAll(IReadWriteNet device, IEnumerable<PointItem> items, Action<string> log)
        {
            int ok = 0, fail = 0, skip = 0;
            foreach (PointItem it in items)
            {
                if (string.IsNullOrEmpty(it.Value))
                {
                    skip++;
                    it.Status = "跳过(无Value)";
                    string rb = ReadBack(device, it);
                    log("[跳过] " + it.Address + " " + it.Name + (string.IsNullOrEmpty(rb) ? "" : "  (当前值: " + rb + ")"));
                    continue;
                }

                OperateResult result = WriteItem(device, it);
                if (result.IsSuccess)
                {
                    ok++;
                    it.Status = "成功";
                    log("[成功] " + it.Address + " = " + it.Value + "   (" + it.Name + ")");
                }
                else
                {
                    fail++;
                    it.Status = "失败: " + result.Message;
                    log("[失败] " + it.Address + " = " + it.Value + "   (" + it.Name + ") 原因: " + result.Message);
                }
                ReadBack(device, it);
            }
            return new[] { ok, fail, skip };
        }

        public static bool ParseBool(string v)
        {
            v = v.Trim();
            if (v == "1" || v.Equals("true", StringComparison.OrdinalIgnoreCase)) return true;
            if (v == "0" || v.Equals("false", StringComparison.OrdinalIgnoreCase)) return false;
            throw new FormatException("bool值只能为 0/1/True/False");
        }

        /// <summary>编码映射与 Demo 数据表逻辑保持一致</summary>
        public static Encoding GetEncoding(string name)
        {
            switch ((name ?? "ASCII").ToUpper())
            {
                case "ANSI": return Encoding.Default;
                case "UTF8": return Encoding.UTF8;
                case "UTF16": return Encoding.Unicode;
                case "UTF16BIG": return Encoding.BigEndianUnicode;
                case "GB2312": return Encoding.GetEncoding("gb2312");
                default: return Encoding.ASCII;
            }
        }
    }
}
