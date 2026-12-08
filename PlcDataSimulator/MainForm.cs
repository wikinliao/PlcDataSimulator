using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HslCommunication;
using HslCommunication.Core.Device;
using HslCommunication.Profinet.Melsec;

namespace PlcDataSimulator
{
    /// <summary>
    /// 主界面：启动虚拟PLC服务器 → 选择XML(可新增/编辑点位) → 写入全部并回读。
    /// 也支持连接外部服务器(另一台机器的模拟器/真实PLC)写入。支持拖拽XML加载。
    /// </summary>
    internal partial class MainForm : Form
    {
        private TextBox _txtXml;
        private Button _btnLoad;
        private Button _btnBrowse;
        private Button _btnSave;
        private DataGridView _grid;
        private ComboBox _cmbType;
        private ComboBox _cmbCpu;
        private Label _lblCpu;
        private TextBox _txtIp;
        private TextBox _txtCliPort;
        private TextBox _txtSvrPort;
        private Button _btnServerStart;
        private Button _btnServerStop;
        private Label _lblServerStatus;
        private Button _btnTest;
        private Button _btnWrite;
        private TextBox _log;

        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colAddress;
        private DataGridViewTextBoxColumn colType;
        private DataGridViewTextBoxColumn colLength;
        private DataGridViewTextBoxColumn colEncoding;
        private DataGridViewTextBoxColumn colValue;
        private DataGridViewTextBoxColumn colReadBack;
        private DataGridViewTextBoxColumn colStatus;

        private List<PointItem> _items = new List<PointItem>();
        private DeviceTcpNet _device;
        private string _deviceKey = "";
        private DeviceServer _server;
        private string _serverKey = "";
        private bool _busy;

        // ---- --uitest 界面自测：UI线程Timer按拍真实触发按钮点击，结果落盘供回归验证 ----
        private System.Windows.Forms.Timer _uiTestTimer;
        private int _uiTestStep;
        private string _uiTestLogPath;

        public MainForm()
        {
            InitializeComponent();
            _grid.ContextMenuStrip = BuildGridMenu();
            UpdateCpuVisibility();
            LoadDefaultXml();
            Log("提示：点\"启动服务器\"在本机起虚拟PLC → 点\"写入全部\"灌模拟数据；客户端程序连 127.0.0.1:端口 即可联调。右键表格可新增/删除点位，改完可\"保存XML\"。");
        }

        /// <summary>--uitest 界面自测：启动后由消息循环驱动，按拍真实点击 连接测试(无服务器)→启动服务器→写入全部，最后把日志落盘并关窗。
        /// testPort 用独立空闲端口，避免被用户开着的 Demo 服务器(6000)等外部占用干扰。</summary>
        public void StartUiSmokeTest(string logPath, int testPort)
        {
            _uiTestLogPath = logPath;
            _txtSvrPort.Text = testPort.ToString();
            _txtCliPort.Text = testPort.ToString();
            _uiTestTimer = new System.Windows.Forms.Timer { Interval = 3000 };
            _uiTestTimer.Tick += OnUiTestTick;
            _uiTestTimer.Start();
        }

        private void OnUiTestTick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer t = (System.Windows.Forms.Timer)sender;
            t.Stop();
            bool finish = false;
            try
            {
                switch (_uiTestStep++)
                {
                    case 0:
                        Log("[UITEST] step0: 连接测试（自测端口无服务器，应优雅失败而非跨线程异常）");
                        _btnTest.PerformClick();
                        break;
                    case 1:
                        Log("[UITEST] step1: 启动服务器");
                        _btnServerStart.PerformClick();
                        break;
                    case 2:
                        Log("[UITEST] step2: 写入全部（写进本工具自己起的虚拟服务器）");
                        _btnWrite.PerformClick();
                        break;
                    case 3:
                        Log("[UITEST] step3: 等待写入收尾");
                        break;
                    case 4:
                        Log("[UITEST] step4: 窗口最大化");
                        WindowState = FormWindowState.Maximized;
                        break;
                    case 5:
                        Log("[UITEST] step5: 窗口还原（验证最大化后缩回布局不乱）");
                        WindowState = FormWindowState.Normal;
                        break;
                    case 6:
                        {
                            int[] hs = layout.GetRowHeights();
                            StringBuilder sb = new StringBuilder("[UITEST] 行高快照 ClientSize=" + ClientSize.Width + "x" + ClientSize.Height + " 行高=[");
                            for (int i = 0; i < hs.Length; i++) sb.Append(hs[i]).Append(i < hs.Length - 1 ? "," : "]");
                            sb.Append(" 表格高度=").Append(_grid.Height).Append(" 日志高度=").Append(_log.Height);
                            Log(sb.ToString());
                            Log("[UITEST] 总高核对: 34+grid+34+34+160+8padding 应≈" + ClientSize.Height + "，若表格行远大于 ClientSize-270 则布局异常");
                            finish = true;
                        }
                        break;
                    default:
                        finish = true;
                        break;
                }
            }
            catch (Exception ex)
            {
                Log("[UITEST][异常] " + ex);
                finish = true;
            }
            if (finish)
            {
                DumpUiTestResult();
                return;
            }
            t.Start();
        }

        private void DumpUiTestResult()
        {
            try
            {
                File.WriteAllText(_uiTestLogPath, "[UITEST RESULT]" + Environment.NewLine + _log.Text, Encoding.UTF8);
            }
            catch { }
            Close();
        }

        // ---- 事件处理器（Designer.cs 里通过 new EventHandler(...) 挂接，命名方法可被设计器序列化） ----

        private void OnTxtXmlKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) LoadXml(_txtXml.Text);
        }

        private void OnBtnLoadClick(object sender, EventArgs e)
        {
            LoadXml(_txtXml.Text);
        }

        private void OnBtnBrowseClick(object sender, EventArgs e)
        {
            BrowseXml();
        }

        private void OnBtnSaveClick(object sender, EventArgs e)
        {
            SaveXml();
        }

        private void OnBtnServerStartClick(object sender, EventArgs e)
        {
            StartServer();
        }

        private void OnBtnServerStopClick(object sender, EventArgs e)
        {
            StopServer();
        }

        private void OnBtnTestClick(object sender, EventArgs e)
        {
            TestConnect();
        }

        private void OnBtnWriteClick(object sender, EventArgs e)
        {
            WriteAll();
        }

        private void OnFormDragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy;
        }

        private void OnFormDragDrop(object sender, DragEventArgs e)
        {
            string[] files = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (files != null && files.Length > 0) LoadXml(files[0]);
        }

        private void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            StopServer();
            if (_device != null) _device.ConnectClose();
        }

        private void BrowseXml()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "XML文件|*.xml|所有文件|*.*";
                ofd.InitialDirectory = @"D:\8.辅助\HslCommunicationDemo";
                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    _txtXml.Text = ofd.FileName;
                    LoadXml(ofd.FileName);
                }
            }
        }

        private void LoadDefaultXml()
        {
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            string demoDir = @"D:\8.辅助\HslCommunicationDemo";
            string[] candidates =
            {
                Path.Combine(exeDir, "锐湃模拟数据_带值.xml"),
                Path.Combine(demoDir, "锐湃模拟数据_带值.xml"),
                Path.Combine(demoDir, "锐湃模拟数据.xml"),
            };
            foreach (string path in candidates)
            {
                if (File.Exists(path))
                {
                    _txtXml.Text = path;
                    LoadXml(path);
                    return;
                }
            }
            Log("未找到默认XML，请点击\"浏览\"选择文件（也可直接把XML拖进窗口）。");
        }

        private void LoadXml(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                Log("[错误] XML文件不存在: " + path);
                return;
            }
            try
            {
                _items = SimulatorCore.ParseXml(path);
            }
            catch (Exception ex)
            {
                Log("[错误] 解析XML失败: " + ex.Message);
                return;
            }

            _grid.Rows.Clear();
            foreach (PointItem it in _items)
            {
                it.ReadBack = "";
                it.Status = "";
                _grid.Rows.Add(it.Name, it.Address, it.DataTypeCode,
                    it.Length < 0 ? "" : it.Length.ToString(),
                    it.DataTypeCode == "string" ? it.StringEncoding : "",
                    it.Value, "", "");
            }
            Log("已加载 " + _items.Count + " 个点位: " + path);

            // XML 根节点 DeviceType 属性 → 自动选择设备类型
            string xmlType = SimulatorCore.GetXmlDeviceType(path);
            if (!string.IsNullOrEmpty(xmlType))
            {
                for (int i = 0; i < _cmbType.Items.Count; i++)
                {
                    if (SimulatorCore.DeviceTypeKey(_cmbType.Items[i].ToString()) == SimulatorCore.DeviceTypeKey(xmlType))
                    {
                        if (_cmbType.SelectedIndex != i) _cmbType.SelectedIndex = i;
                        Log("XML指定设备类型: " + xmlType);
                        break;
                    }
                }
            }
        }

        /// <summary>单元格编辑结束 → 把整行内容同步回 _items</summary>
        private void OnGridCellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            SyncRowFromGrid(e.RowIndex);
        }

        /// <summary>右键点到的行设为当前行，供右键菜单按行操作</summary>
        private void OnGridCellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                _grid.CurrentCell = _grid.Rows[e.RowIndex].Cells[e.ColumnIndex >= 0 ? e.ColumnIndex : 0];
        }

        private ContextMenuStrip BuildGridMenu()
        {
            ContextMenuStrip cms = new ContextMenuStrip();
            ToolStripMenuItem miAdd = new ToolStripMenuItem("新增点位");
            miAdd.Font = new Font(Font, FontStyle.Bold);
            miAdd.Click += (s, e) => AddRow();
            ToolStripMenuItem miDel = new ToolStripMenuItem("删除当前行");
            miDel.Click += (s, e) => DeleteCurrentRow();
            cms.Items.Add(miAdd);
            cms.Items.Add(new ToolStripSeparator());
            cms.Items.Add(miDel);
            cms.Opening += (s, e) => miDel.Enabled = _grid.CurrentCell != null && _grid.CurrentCell.RowIndex >= 0;
            return cms;
        }

        /// <summary>新增一个空点位行（默认 short 类型），用户直接在单元格里填名称/地址/类型/值</summary>
        private void AddRow()
        {
            PointItem it = new PointItem
            {
                Name = "新点位" + (_items.Count + 1),
                Address = "",
                DataTypeCode = "short",
                StringEncoding = "ASCII",
                Length = -1,
                Value = "",
                ReadBack = "",
                Status = "",
            };
            _items.Add(it);
            _grid.Rows.Add(it.Name, it.Address, it.DataTypeCode, "", "", it.Value, "", "");
            _grid.CurrentCell = _grid.Rows[_grid.Rows.Count - 1].Cells["colAddress"];
            Log("已新增点位行（默认 short），支持类型: bool/short/ushort/int/uint/long/ulong/float/double/string；string 需填长度和编码(ASCII/GB2312/UTF8)。");
        }

        private void DeleteCurrentRow()
        {
            if (_grid.CurrentCell == null) return;
            int idx = _grid.CurrentCell.RowIndex;
            if (idx < 0 || idx >= _items.Count) return;
            PointItem it = _items[idx];
            DialogResult dr = MessageBox.Show(this,
                "确定删除点位 [" + it.Name + " " + it.Address + "] ?",
                "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (dr != DialogResult.Yes) return;
            _items.RemoveAt(idx);
            _grid.Rows.RemoveAt(idx);
            Log("已删除点位: " + it.Name + " " + it.Address);
        }

        private static string CellStr(DataGridViewRow row, string colName)
        {
            object v = row.Cells[colName].Value;
            return v == null ? "" : v.ToString();
        }

        /// <summary>把表格第 r 行内容同步回 _items[r]</summary>
        private void SyncRowFromGrid(int r)
        {
            if (r < 0 || r >= _items.Count || r >= _grid.Rows.Count) return;
            DataGridViewRow row = _grid.Rows[r];
            PointItem it = _items[r];
            it.Name = CellStr(row, "colName");
            it.Address = CellStr(row, "colAddress").Trim();
            it.DataTypeCode = CellStr(row, "colType").Trim().ToLower();
            int len;
            it.Length = int.TryParse(CellStr(row, "colLength").Trim(), out len) ? len : -1;
            string enc = CellStr(row, "colEncoding").Trim();
            it.StringEncoding = string.IsNullOrEmpty(enc) ? "ASCII" : enc;
            it.Value = CellStr(row, "colValue");
        }

        /// <summary>提交表格当前编辑并把所有行同步回 _items（保存/写入前调用）</summary>
        private void SyncGridToItems()
        {
            _grid.EndEdit();
            for (int i = 0; i < _grid.Rows.Count && i < _items.Count; i++)
                SyncRowFromGrid(i);
        }

        /// <summary>把当前表格点位保存为 XML（Demo 数据表兼容格式）</summary>
        private void SaveXml()
        {
            if (_grid.Rows.Count == 0)
            {
                Log("[提示] 表格没有点位可保存。");
                return;
            }
            SyncGridToItems();

            for (int i = 0; i < _items.Count; i++)
            {
                if (string.IsNullOrEmpty(_items[i].Address) || string.IsNullOrEmpty(_items[i].DataTypeCode))
                {
                    Log("[错误] 第 " + (i + 1) + " 行的地址或类型为空，无法保存。");
                    return;
                }
            }

            string initialDir = @"D:\8.辅助\HslCommunicationDemo";
            string initialFile = "锐湃模拟数据_带值.xml";
            if (!string.IsNullOrEmpty(_txtXml.Text) && File.Exists(_txtXml.Text))
            {
                initialDir = Path.GetDirectoryName(_txtXml.Text);
                initialFile = Path.GetFileName(_txtXml.Text);
            }
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "XML文件|*.xml|所有文件|*.*";
                sfd.InitialDirectory = initialDir;
                sfd.FileName = initialFile;
                if (sfd.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    int interval = string.IsNullOrEmpty(_txtXml.Text) ? 1000 : SimulatorCore.GetXmlInterval(_txtXml.Text);
                    SimulatorCore.SaveItemsToXml(sfd.FileName, _items, SelectedType(), interval);
                    _txtXml.Text = sfd.FileName;
                    Log("已保存 " + _items.Count + " 个点位到: " + sfd.FileName + "（设备类型: " + SelectedType() + "）");
                }
                catch (Exception ex)
                {
                    Log("[错误] 保存XML失败: " + ex.Message);
                }
            }
        }

        private int GetPort()
        {
            int port;
            int.TryParse(_txtCliPort.Text, out port);
            if (port <= 0) port = SimulatorCore.DefaultPort(SelectedType());
            return port;
        }

        private int GetServerPort()
        {
            int port;
            int.TryParse(_txtSvrPort.Text, out port);
            if (port <= 0) port = SimulatorCore.DefaultPort(SelectedType());
            return port;
        }

        private string SelectedType()
        {
            return _cmbType.SelectedItem == null ? "三菱MC(Qna-3E)" : _cmbType.SelectedItem.ToString();
        }

        /// <summary>按当前类型+CPU+IP+端口取已连接设备；任一设置变化或未创建时重建。
        /// 注意：内部读取控件，只能在UI线程调用，网络操作在Task.Run里只对返回的设备ConnectServer。</summary>
        private DeviceTcpNet EnsureDevice()
        {
            string cpu = _cmbCpu.SelectedItem == null ? "S1200" : _cmbCpu.SelectedItem.ToString();
            string type = SelectedType();
            string ip = _txtIp.Text.Trim();
            int port = GetPort();
            // 缓存键含IP:端口，改端口后自动重建设备（否则还连旧端口）
            string key = SimulatorCore.DeviceTypeKey(type) + "|" + cpu + "|" + ip + ":" + port;
            if (_device != null && _deviceKey == key) return _device;
            if (_device != null) _device.ConnectClose();
            _device = SimulatorCore.CreateDevice(type, ip, port, cpu);
            _deviceKey = key;
            return _device;
        }

        private void OnTypeChanged(object sender, EventArgs e)
        {
            int defPort = SimulatorCore.DefaultPort(SelectedType());
            _txtSvrPort.Text = defPort.ToString();
            _txtCliPort.Text = defPort.ToString();
            UpdateCpuVisibility();
            // 设备类型变了，旧连接作废，恢复连接按钮状态
            if (_btnTest.Text == "已连接")
            {
                _btnTest.Text = "连接测试";
                _btnTest.BackColor = SystemColors.Control;
            }
            // 类型变了虚拟服务器也要重起
            if (_server != null)
            {
                StopServer();
                Log("设备类型已变更，虚拟服务器已停止，请重新启动。");
            }
        }

        /// <summary>CPU下拉只对西门子S7有意义：非S7时隐藏控件并折叠所在列宽，界面不留空洞</summary>
        private void UpdateCpuVisibility()
        {
            bool s7 = SimulatorCore.DeviceTypeKey(SelectedType()) == "s7";
            _lblCpu.Visible = s7;
            _cmbCpu.Visible = s7;
            if (conn != null && conn.ColumnStyles.Count > 5)
            {
                conn.ColumnStyles[4].Width = s7 ? 42F : 0F;   // "CPU:"标签列
                conn.ColumnStyles[5].Width = s7 ? 78F : 0F;   // CPU下拉列
            }
        }

        /// <summary>启动内嵌虚拟PLC服务器（协议=协议下拉，端口=服务器行端口框）</summary>
        private async void StartServer()
        {
            if (_busy || _server != null) return;
            string type = SelectedType();
            int port = GetServerPort();
            _btnServerStart.Enabled = false;
            _btnServerStop.Enabled = false;
            try
            {
                DeviceServer server = SimulatorCore.CreateServer(type);
                await Task.Run(() => server.ServerStart(port));
                _server = server;
                _serverKey = SimulatorCore.DeviceTypeKey(type) + "@" + port;
                _lblServerStatus.Text = "已启动: 127.0.0.1:" + port;
                _btnServerStop.Enabled = true;
                // 客户端连接自动指向刚启动的服务器，"启动→写入"一步到位（可手动改）
                _txtIp.Text = "127.0.0.1";
                _txtCliPort.Text = port.ToString();
                Log("[OK] 虚拟服务器[" + type + "]已启动 127.0.0.1:" + port + " —— 客户端程序(如锐湃MES)可连接此端口读写；下方客户端连接已自动填好，点\"写入全部\"灌模拟数据。");
            }
            catch (Exception ex)
            {
                _btnServerStart.Enabled = true;
                Log("[失败] 启动虚拟服务器[" + type + "] 端口 " + port + ": " + ex.Message);
                Log("常见原因: 端口被占用(换一个端口或先停止占用程序)。");
            }
        }

        private void StopServer()
        {
            if (_server == null) return;
            try { _server.ServerClose(); } catch { }
            _server = null;
            _lblServerStatus.Text = "未启动";
            _btnServerStart.Enabled = true;
            _btnServerStop.Enabled = false;
            Log("虚拟服务器已停止（缓冲区数据已清零，重启后需重新写入）。");
        }

        private async void TestConnect()
        {
            if (_busy) return;
            SetBusy(true, _btnTest);
            string ip = _txtIp.Text.Trim();
            int port = GetPort();
            Log("正在连接 [" + SelectedType() + "] " + ip + ":" + port + " ...");
            try
            {
                // 设备创建/复用必须在UI线程（读控件），Task.Run里只做网络连接
                DeviceTcpNet dev = EnsureDevice();
                OperateResult result = await Task.Run(() => dev.ConnectServer());
                if (result.IsSuccess)
                {
                    Log("[OK] 已连接 [" + SelectedType() + "] 虚拟服务器 " + ip + ":" + port);
                    _btnTest.Text = "已连接";
                    _btnTest.BackColor = Color.FromArgb(0xD4, 0xED, 0xDA);
                }
                else
                {
                    Log("[失败] 连接失败: " + result.Message);
                    _btnTest.Text = "连接测试";
                    _btnTest.BackColor = SystemColors.Control;
                }
            }
            catch (Exception ex)
            {
                Log("[异常] " + ex.Message);
            }
            SetBusy(false, _btnTest);
        }

        private async void WriteAll()
        {
            if (_busy) return;
            SyncGridToItems();
            if (_items.Count == 0)
            {
                Log("[提示] 请先加载XML文件或右键表格新增点位。");
                return;
            }
            SetBusy(true, _btnWrite);
            string ip = _txtIp.Text.Trim();
            int port = GetPort();
            try
            {
                // 设备创建/复用必须在UI线程（读控件），Task.Run里只做网络连接和写入
                DeviceTcpNet dev = EnsureDevice();
                OperateResult connect = await Task.Run(() => dev.ConnectServer());
                if (!connect.IsSuccess)
                {
                    Log("[失败] 连接 [" + SelectedType() + "] 虚拟服务器 " + ip + ":" + port + " 失败: " + connect.Message);
                    Log("请确认对应虚拟服务器已启动且端口一致（本工具的\"启动服务器\"或 Demo 服务器页面）。");
                    SetBusy(false, _btnWrite);
                    return;
                }
                Log("已连接 [" + SelectedType() + "] " + ip + ":" + port + "，开始写入 " + _items.Count + " 个点位...");

                int[] stat = await Task.Run(() => SimulatorCore.WriteAll(dev, _items, s => AppendLogSafe(s)));

                BeginInvoke((MethodInvoker)(() =>
                {
                    for (int i = 0; i < _items.Count && i < _grid.Rows.Count; i++)
                    {
                        _grid.Rows[i].Cells["colReadBack"].Value = _items[i].ReadBack;
                        _grid.Rows[i].Cells["colStatus"].Value = _items[i].Status;
                    }
                }));
                Log("完成: 写入成功 " + stat[0] + " / 失败 " + stat[1] + " / 跳过 " + stat[2] + "。回 Demo 点\"开始刷新\"即可看到数据。");
            }
            catch (Exception ex)
            {
                Log("[异常] " + ex.Message);
            }
            SetBusy(false, _btnWrite);
        }

        private void AppendLogSafe(string msg)
        {
            try
            {
                if (IsHandleCreated)
                    BeginInvoke((MethodInvoker)(() => Log(msg)));
            }
            catch { }
        }

        private void SetBusy(bool busy, Button btn)
        {
            _busy = busy;
            btn.Enabled = !busy;
            _btnWrite.Enabled = !busy;
            _btnTest.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }

        private void Log(string msg)
        {
            _log.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + msg + Environment.NewLine);
        }
    }
}
