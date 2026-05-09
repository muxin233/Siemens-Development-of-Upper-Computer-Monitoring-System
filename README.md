# PLC 上位机监控程序

西门子 S7-1200 PLC 以太网监控工具，基于 C# .NET 8 + WinForms + S7.Net Plus。

## 如何在 Visual Studio 中打开

1. 用 VS2022 打开 `PLC_Monitor.slnx`（或直接打开 `.csproj`）
2. 双击 `MainForm.cs` 打开**可视化设计器**
3. 从左侧**工具箱**拖拽控件到窗体上
4. 事件（如 Click）绑定到 `MainForm.cs` 中已有的方法

## 拖拽控件步骤

### 1. 连接区（GroupBox + 内部控件）

| 控件 | Name | 说明 |
|------|------|------|
| GroupBox | `grpConnect` | "PLC 连接设置" |
| Label | `lblIP` | "IP 地址：" |
| TextBox | `txtIP` | 默认 192.168.0.1 |
| Label | `lblRack` | "机架号：" |
| NumericUpDown | `numRack` | 范围 0-7，默认 0 |
| Label | `lblSlot` | "槽号：" |
| NumericUpDown | `numSlot` | 范围 0-31，默认 1 |
| Panel | `panelStatus` | 圆形状态灯（灰色） |
| Label | `lblStatusText` | "未连接" |
| Button | `btnConnect` | "连 接" |
| Button | `btnDisconnect` | "断 开"，默认禁用 |

### 2. 读取区（GroupBox）

| 控件 | Name | 说明 |
|------|------|------|
| GroupBox | `grpRead` | "读取数据" |
| Label | `lblReadAddr` | "地址：" |
| TextBox | `txtReadAddr` | Placeholder: DB1.DBW0 / Q0.0 / M0.0 |
| Label | `lblReadType` | "类型：" |
| ComboBox | `cmbReadType` | DropDownList，项：Int16 / Float / Bool / Byte / String |
| Button | `btnRead` | "读 取" |
| Label | `lblReadResult` | "结果：" |
| TextBox | `txtReadResult` | ReadOnly=true |

### 3. 写入区（GroupBox）

| 控件 | Name | 说明 |
|------|------|------|
| GroupBox | `grpWrite` | "写入数据" |
| Label | `lblWriteAddr` | "地址：" |
| TextBox | `txtWriteAddr` | Placeholder: DB1.DBW0 / Q0.0 |
| Label | `lblWriteType` | "类型：" |
| ComboBox | `cmbWriteType` | DropDownList，项：Int16 / Float / Bool / Byte |
| Label | `lblWriteValue` | "数值：" |
| TextBox | `txtWriteValue` | |
| Button | `btnWrite` | "写 入" |

### 4. 监控区（GroupBox + DataGridView）

| 控件 | Name | 说明 |
|------|------|------|
| GroupBox | `grpMonitor` | "周期监控" |
| DataGridView | `dgvMonitor` | 不可增删行，手动选行删除 |
| Button | `btnAddMonitor` | "+ 添加行" |
| Button | `btnRemoveMonitor` | "- 删除行" |
| Label | `lblInterval` | "刷新间隔(ms)：" |
| NumericUpDown | `numInterval` | 范围 200-60000，默认 1000 |
| Button | `btnStartMonitor` | "▶ 开始监控" |
| Button | `btnStopMonitor` | "■ 停止监控"，默认禁用 |

**dgvMonitor 列（顺序）：**
1. `colName` — 变量名称（TextBox）
2. `colAddr` — PLC地址（TextBox），示例：DB1.DBW0
3. `colType` — 数据类型（ComboBox），项：Int16 / Float / Bool / Byte
4. `colValue` — 当前值（ReadOnly TextBox）
5. `colUnit` — 单位（TextBox）
6. `colDesc` — 描述（TextBox）

### 5. 日志区（GroupBox）

| 控件 | Name | 说明 |
|------|------|------|
| GroupBox | `grpLog` | "运行日志"，Anchor = Bottom|Left|Right|Top |
| RichTextBox | `rtbLog` | ReadOnly，黑色背景绿色字体，Consolas 9pt |
| Button | `btnClearLog` | "清空日志" |

### 6. 状态栏（StatusStrip）

| 控件 | Name | 说明 |
|------|------|------|
| StatusStrip | `statusStrip` | |
| ToolStripStatusLabel | `tsslConnection` | "● 未连接"，灰色 |
| ToolStripStatusLabel | `tsslTime` | 右对齐时钟 |

## 事件绑定（完成后取消 MainForm_Load 中的注释）

拖拽完控件后，在设计器中为每个 Button 的 `Click` 事件绑定到 `MainForm.cs` 中已存在的方法：

| Button | 事件 → 方法 |
|--------|------------|
| btnConnect | Click → `BtnConnect_Click` |
| btnDisconnect | Click → `BtnDisconnect_Click` |
| btnRead | Click → `BtnRead_Click` |
| btnWrite | Click → `BtnWrite_Click` |
| btnAddMonitor | Click → `BtnAddMonitor_Click` |
| btnRemoveMonitor | Click → `BtnRemoveMonitor_Click` |
| btnStartMonitor | Click → `BtnStartMonitor_Click` |
| btnStopMonitor | Click → `BtnStopMonitor_Click` |
| btnClearLog | Click → 自动清空（已有代码） |
| MainForm | Load → `MainForm_Load` |
| MainForm | FormClosing → `MainForm_FormClosing` |

绑定后，取消 `MainForm_Load` 中的注释即可。

## 支持的 PLC 地址格式

| 区域 | 示例 | 说明 |
|------|------|------|
| I（Input） | `I0.0`、`IW0`、`ID0` | 输入继电器 |
| Q（Output） | `Q0.0`、`QW0`、`QD0` | 输出线圈 |
| M（Memory） | `M0.0`、`MW0`、`MD0` | 中间继电器 |
| DB（DataBlock） | `DB1.DBW0`、`DB1.DBD4`、`DB1.DBX0.0` | 数据块 |

## 注意事项

- PLC 端需在 TIA Portal 开启 PUT/GET 访问权限，并关闭 DB 块的"优化访问"
- 连接前确保 PC 与 PLC 在同一网段，且防火墙允许 102 端口通信
