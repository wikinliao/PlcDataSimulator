namespace PlcDataSimulator
{
    /// <summary>
    /// 主窗体设计器文件：控件创建与布局全部在 InitializeComponent 中定义，VS 设计器可直接预览与编辑。
    /// 运行逻辑（XML加载/读写/服务器控制/界面自测）在 MainForm.cs。
    /// </summary>
    partial class MainForm
    {
        /// <summary>必需的设计器变量。</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>清理所有正在使用的资源。</summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.top = new System.Windows.Forms.TableLayoutPanel();
            this.srv = new System.Windows.Forms.TableLayoutPanel();
            this.conn = new System.Windows.Forms.TableLayoutPanel();
            this._lblXmlCaption = new System.Windows.Forms.Label();
            this._lblSrvCaption = new System.Windows.Forms.Label();
            this._lblSvrPortCaption = new System.Windows.Forms.Label();
            this._lblIpCaption = new System.Windows.Forms.Label();
            this._lblCliPortCaption = new System.Windows.Forms.Label();
            this._lblConnHint = new System.Windows.Forms.Label();
            this._txtXml = new System.Windows.Forms.TextBox();
            this._btnLoad = new System.Windows.Forms.Button();
            this._btnBrowse = new System.Windows.Forms.Button();
            this._btnSave = new System.Windows.Forms.Button();
            this._grid = new System.Windows.Forms.DataGridView();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLength = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEncoding = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReadBack = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._cmbType = new System.Windows.Forms.ComboBox();
            this._txtSvrPort = new System.Windows.Forms.TextBox();
            this._btnServerStart = new System.Windows.Forms.Button();
            this._btnServerStop = new System.Windows.Forms.Button();
            this._lblServerStatus = new System.Windows.Forms.Label();
            this._txtIp = new System.Windows.Forms.TextBox();
            this._txtCliPort = new System.Windows.Forms.TextBox();
            this._lblCpu = new System.Windows.Forms.Label();
            this._cmbCpu = new System.Windows.Forms.ComboBox();
            this._btnTest = new System.Windows.Forms.Button();
            this._btnWrite = new System.Windows.Forms.Button();
            this._log = new System.Windows.Forms.TextBox();
            this.layout.SuspendLayout();
            this.top.SuspendLayout();
            this.srv.SuspendLayout();
            this.conn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.SuspendLayout();
            //
            // layout（整体5行：XML/表格/虚拟服务器/客户端连接/日志）
            //
            this.layout.ColumnCount = 1;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowCount = 5;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.layout.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.layout.Controls.Add(this.top, 0, 0);
            this.layout.Controls.Add(this._grid, 0, 1);
            this.layout.Controls.Add(this.srv, 0, 2);
            this.layout.Controls.Add(this.conn, 0, 3);
            this.layout.Controls.Add(this._log, 0, 4);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Name = "layout";
            this.layout.Padding = new System.Windows.Forms.Padding(4);
            //
            // top（第1行：XML文件选择）
            //
            this.top.ColumnCount = 5;
            this.top.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.top.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.top.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 66F));
            this.top.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.top.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.top.Controls.Add(this._lblXmlCaption, 0, 0);
            this.top.Controls.Add(this._txtXml, 1, 0);
            this.top.Controls.Add(this._btnLoad, 2, 0);
            this.top.Controls.Add(this._btnBrowse, 3, 0);
            this.top.Controls.Add(this._btnSave, 4, 0);
            this.top.Dock = System.Windows.Forms.DockStyle.Fill;
            this.top.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.top.Name = "top";
            //
            // _lblXmlCaption
            //
            this._lblXmlCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblXmlCaption.Name = "_lblXmlCaption";
            this._lblXmlCaption.Text = "XML文件:";
            this._lblXmlCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // _txtXml（XML路径，回车=加载）
            //
            this._txtXml.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtXml.Margin = new System.Windows.Forms.Padding(2);
            this._txtXml.Name = "_txtXml";
            this._txtXml.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OnTxtXmlKeyDown);
            //
            // _btnLoad
            //
            this._btnLoad.Dock = System.Windows.Forms.DockStyle.Fill;
            this._btnLoad.Name = "_btnLoad";
            this._btnLoad.Text = "加载";
            this._btnLoad.UseVisualStyleBackColor = true;
            this._btnLoad.Click += new System.EventHandler(this.OnBtnLoadClick);
            //
            // _btnBrowse
            //
            this._btnBrowse.Dock = System.Windows.Forms.DockStyle.Fill;
            this._btnBrowse.Name = "_btnBrowse";
            this._btnBrowse.Text = "浏览...";
            this._btnBrowse.UseVisualStyleBackColor = true;
            this._btnBrowse.Click += new System.EventHandler(this.OnBtnBrowseClick);
            //
            // _btnSave
            //
            this._btnSave.BackColor = System.Drawing.Color.FromArgb(0xDE, 0xEB, 0xF7);
            this._btnSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this._btnSave.Name = "_btnSave";
            this._btnSave.Text = "保存XML";
            this._btnSave.UseVisualStyleBackColor = false;
            this._btnSave.Click += new System.EventHandler(this.OnBtnSaveClick);
            //
            // _grid（点位表格：前6列可编辑，回读/状态只读）
            //
            this._grid.AllowUserToAddRows = false;
            this._grid.AllowUserToDeleteRows = false;
            this._grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._grid.BackgroundColor = System.Drawing.Color.White;
            this._grid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._grid.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.OnGridCellEndEdit);
            this._grid.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.OnGridCellMouseDown);
            this._grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colName, this.colAddress, this.colType, this.colLength,
                this.colEncoding, this.colValue, this.colReadBack, this.colStatus });
            this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grid.Name = "_grid";
            this._grid.ReadOnly = false;
            this._grid.RowHeadersVisible = false;
            this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._grid.MultiSelect = false;
            this._grid.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0xDE, 0xEB, 0xF7);
            this._grid.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            //
            // 各列（FillWeight 即设计器里的相对列宽）
            //
            this.colName.HeaderText = "名称";
            this.colName.Name = "colName";
            this.colName.FillWeight = 130F;
            this.colName.ReadOnly = false;
            this.colName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colAddress.HeaderText = "地址";
            this.colAddress.Name = "colAddress";
            this.colAddress.FillWeight = 90F;
            this.colAddress.ReadOnly = false;
            this.colAddress.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colType.HeaderText = "类型";
            this.colType.Name = "colType";
            this.colType.FillWeight = 70F;
            this.colType.ReadOnly = false;
            this.colType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colLength.HeaderText = "长度";
            this.colLength.Name = "colLength";
            this.colLength.FillWeight = 50F;
            this.colLength.ReadOnly = false;
            this.colLength.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colEncoding.HeaderText = "编码";
            this.colEncoding.Name = "colEncoding";
            this.colEncoding.FillWeight = 60F;
            this.colEncoding.ReadOnly = false;
            this.colEncoding.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colValue.HeaderText = "写入值(可编辑)";
            this.colValue.Name = "colValue";
            this.colValue.FillWeight = 150F;
            this.colValue.ReadOnly = false;
            this.colValue.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colReadBack.HeaderText = "回读";
            this.colReadBack.Name = "colReadBack";
            this.colReadBack.FillWeight = 190F;
            this.colReadBack.ReadOnly = true;
            this.colReadBack.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colStatus.HeaderText = "状态";
            this.colStatus.Name = "colStatus";
            this.colStatus.FillWeight = 110F;
            this.colStatus.ReadOnly = true;
            this.colStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // srv（第3行：虚拟服务器，协议+端口+启动/停止独立按钮）
            //
            this.srv.ColumnCount = 7;
            this.srv.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.srv.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.srv.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.srv.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.srv.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.srv.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.srv.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.srv.Controls.Add(this._lblSrvCaption, 0, 0);
            this.srv.Controls.Add(this._cmbType, 1, 0);
            this.srv.Controls.Add(this._lblSvrPortCaption, 2, 0);
            this.srv.Controls.Add(this._txtSvrPort, 3, 0);
            this.srv.Controls.Add(this._btnServerStart, 4, 0);
            this.srv.Controls.Add(this._btnServerStop, 5, 0);
            this.srv.Controls.Add(this._lblServerStatus, 6, 0);
            this.srv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.srv.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.srv.Name = "srv";
            //
            // _lblSrvCaption
            //
            this._lblSrvCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblSrvCaption.Name = "_lblSrvCaption";
            this._lblSrvCaption.Text = "协议:";
            this._lblSrvCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // _cmbType（协议：服务器与客户端共用同一协议族）
            //
            this._cmbType.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbType.FormattingEnabled = true;
            this._cmbType.Items.AddRange(new object[] { "三菱MC(Qna-3E)", "西门子S7", "欧姆龙FINS", "ModbusTCP" });
            this._cmbType.Name = "_cmbType";
            this._cmbType.SelectedIndex = 0;
            this._cmbType.SelectedIndexChanged += new System.EventHandler(this.OnTypeChanged);
            //
            // _lblSvrPortCaption
            //
            this._lblSvrPortCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblSvrPortCaption.Name = "_lblSvrPortCaption";
            this._lblSvrPortCaption.Text = "端口:";
            this._lblSvrPortCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // _txtSvrPort（虚拟服务器监听端口）
            //
            this._txtSvrPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtSvrPort.Name = "_txtSvrPort";
            this._txtSvrPort.Text = "6000";
            //
            // _btnServerStart
            //
            this._btnServerStart.BackColor = System.Drawing.Color.FromArgb(0xFC, 0xE8, 0xCF);
            this._btnServerStart.Dock = System.Windows.Forms.DockStyle.Fill;
            this._btnServerStart.Name = "_btnServerStart";
            this._btnServerStart.Text = "启动服务器";
            this._btnServerStart.UseVisualStyleBackColor = false;
            this._btnServerStart.Click += new System.EventHandler(this.OnBtnServerStartClick);
            //
            // _btnServerStop
            //
            this._btnServerStop.Dock = System.Windows.Forms.DockStyle.Fill;
            this._btnServerStop.Enabled = false;
            this._btnServerStop.Name = "_btnServerStop";
            this._btnServerStop.Text = "停止服务器";
            this._btnServerStop.UseVisualStyleBackColor = true;
            this._btnServerStop.Click += new System.EventHandler(this.OnBtnServerStopClick);
            //
            // _lblServerStatus（未启动/已启动: 127.0.0.1:端口）
            //
            this._lblServerStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblServerStatus.ForeColor = System.Drawing.Color.Gray;
            this._lblServerStatus.Name = "_lblServerStatus";
            this._lblServerStatus.Text = "未启动";
            this._lblServerStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // conn（第4行：客户端连接，IP+端口+CPU+连接测试/写入全部）
            //
            this.conn.ColumnCount = 9;
            this.conn.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.conn.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 106F));
            this.conn.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.conn.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.conn.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.conn.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.conn.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.conn.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.conn.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.conn.Controls.Add(this._lblIpCaption, 0, 0);
            this.conn.Controls.Add(this._txtIp, 1, 0);
            this.conn.Controls.Add(this._lblCliPortCaption, 2, 0);
            this.conn.Controls.Add(this._txtCliPort, 3, 0);
            this.conn.Controls.Add(this._lblCpu, 4, 0);
            this.conn.Controls.Add(this._cmbCpu, 5, 0);
            this.conn.Controls.Add(this._btnTest, 6, 0);
            this.conn.Controls.Add(this._btnWrite, 7, 0);
            this.conn.Controls.Add(this._lblConnHint, 8, 0);
            this.conn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.conn.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.conn.Name = "conn";
            //
            // _lblIpCaption
            //
            this._lblIpCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblIpCaption.Name = "_lblIpCaption";
            this._lblIpCaption.Text = "IP:";
            this._lblIpCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // _txtIp（客户端要连接的服务器地址）
            //
            this._txtIp.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtIp.Name = "_txtIp";
            this._txtIp.Text = "127.0.0.1";
            //
            // _lblCliPortCaption
            //
            this._lblCliPortCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblCliPortCaption.Name = "_lblCliPortCaption";
            this._lblCliPortCaption.Text = "端口:";
            this._lblCliPortCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // _txtCliPort（客户端要连接的服务器端口）
            //
            this._txtCliPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtCliPort.Name = "_txtCliPort";
            this._txtCliPort.Text = "6000";
            //
            // _lblCpu（仅西门子S7时显示，见 MainForm.UpdateCpuVisibility）
            //
            this._lblCpu.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblCpu.Name = "_lblCpu";
            this._lblCpu.Text = "CPU:";
            this._lblCpu.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this._lblCpu.Visible = false;
            //
            // _cmbCpu（西门子S7专用CPU型号）
            //
            this._cmbCpu.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cmbCpu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbCpu.FormattingEnabled = true;
            this._cmbCpu.Items.AddRange(new object[] { "S1200", "S1500", "S300", "S400", "S200Smart", "S200" });
            this._cmbCpu.Name = "_cmbCpu";
            this._cmbCpu.SelectedIndex = 0;
            this._cmbCpu.Visible = false;
            //
            // _btnTest
            //
            this._btnTest.Dock = System.Windows.Forms.DockStyle.Fill;
            this._btnTest.Name = "_btnTest";
            this._btnTest.Text = "连接测试";
            this._btnTest.UseVisualStyleBackColor = true;
            this._btnTest.Click += new System.EventHandler(this.OnBtnTestClick);
            //
            // _btnWrite
            //
            this._btnWrite.BackColor = System.Drawing.Color.FromArgb(0xE2, 0xEF, 0xDA);
            this._btnWrite.Dock = System.Windows.Forms.DockStyle.Fill;
            this._btnWrite.Name = "_btnWrite";
            this._btnWrite.Text = "写入全部";
            this._btnWrite.UseVisualStyleBackColor = false;
            this._btnWrite.Click += new System.EventHandler(this.OnBtnWriteClick);
            //
            // _lblConnHint
            //
            this._lblConnHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblConnHint.ForeColor = System.Drawing.Color.Gray;
            this._lblConnHint.Name = "_lblConnHint";
            this._lblConnHint.Text = "客户端连服务器：本机虚拟服务器填 127.0.0.1+服务器端口；也可连其他机器的模拟器/真实PLC";
            this._lblConnHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // _log（运行日志）
            //
            this._log.BackColor = System.Drawing.Color.White;
            this._log.Dock = System.Windows.Forms.DockStyle.Fill;
            this._log.Font = new System.Drawing.Font("Consolas", 9F);
            this._log.Multiline = true;
            this._log.Name = "_log";
            this._log.ReadOnly = true;
            this._log.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // MainForm
            //
            this.AllowDrop = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(864, 651);
            this.Controls.Add(this.layout);
            this.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.MinimumSize = new System.Drawing.Size(760, 570);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PLC 数据模拟器 - 虚拟PLC服务器 + 模拟数据写入";
            this.DragDrop += new System.Windows.Forms.DragEventHandler(this.OnFormDragDrop);
            this.DragEnter += new System.Windows.Forms.DragEventHandler(this.OnFormDragEnter);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OnFormClosing);
            this.layout.ResumeLayout(false);
            this.top.ResumeLayout(false);
            this.srv.ResumeLayout(false);
            this.conn.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.TableLayoutPanel top;
        private System.Windows.Forms.TableLayoutPanel srv;
        private System.Windows.Forms.TableLayoutPanel conn;
        private System.Windows.Forms.Label _lblXmlCaption;
        private System.Windows.Forms.Label _lblSrvCaption;
        private System.Windows.Forms.Label _lblSvrPortCaption;
        private System.Windows.Forms.Label _lblIpCaption;
        private System.Windows.Forms.Label _lblCliPortCaption;
        private System.Windows.Forms.Label _lblConnHint;
    }
}
