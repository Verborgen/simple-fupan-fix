using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Aspose.Cells;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using DevComponents.DotNetBar.Metro.ColorTables;
using DevComponents.DotNetBar.SuperGrid;
using DevComponents.DotNetBar.SuperGrid.Primitives;
using DevComponents.DotNetBar.SuperGrid.Style;
using DevComponents.Editors;
using DevComponents.Editors.DateTimeAdv;
using Microsoft.International.Converters.PinYinConverter;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ns0;
using Button = System.Windows.Forms.Button;
using CheckBox = System.Windows.Forms.CheckBox;
using ComboBox = System.Windows.Forms.ComboBox;
using Label = System.Windows.Forms.Label;
using RadioButton = System.Windows.Forms.RadioButton;
using TabControl = System.Windows.Forms.TabControl;
using TextBox = System.Windows.Forms.TextBox;
using ToolTip = System.Windows.Forms.ToolTip;
using Chart = System.Windows.Forms.DataVisualization.Charting.Chart;
using Font = System.Drawing.Font;
using Padding = System.Windows.Forms.Padding;
using License = Aspose.Cells.License;
using ChartArea = System.Windows.Forms.DataVisualization.Charting.ChartArea;
using Legend = System.Windows.Forms.DataVisualization.Charting.Legend;
using Series = System.Windows.Forms.DataVisualization.Charting.Series;
using DataPoint = System.Windows.Forms.DataVisualization.Charting.DataPoint;
using Axis = System.Windows.Forms.DataVisualization.Charting.Axis;
using Title = System.Windows.Forms.DataVisualization.Charting.Title;
using ElementPosition = System.Windows.Forms.DataVisualization.Charting.ElementPosition;

namespace 简单复盘;

public class Form1 : Office2007Form
{
	public struct COPYDATASTRUCT
	{
		public IntPtr dwData;

		public int cbData;

		[MarshalAs(UnmanagedType.LPStr)]
		public string lpData;
	}

	private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass119_0
	{
		public Form1 _003C_003E4__this;

		public int j;

		public Action _003C_003E9__0;

		private static _003C_003Ec__DisplayClass119_0 _003C_003Ec__DisplayClass119_0_0;

		public _003C_003Ec__DisplayClass119_0()
		{
		}

		internal void _003CExportDgvToCSV_003Eb__0()
		{
			_003C_003E4__this.tsPrg1.Value = j;
		}

		internal static void smethod_0()
		{
		}

		internal static bool smethod_1()
		{
			return _003C_003Ec__DisplayClass119_0_0 == null;
		}

		internal static void smethod_2()
		{
		}
	}

	private iniFiles ini;

	public string LocalUg;

	public const int WM_COPYDATA = 74;

	private IntPtr hWnd;

	private IntPtr HWND_BROADCAST;

	private IntPtr HWND_BROADCASTdzh;

	private IntPtr HWND_BROADCASTths;

	private IntPtr jpJlhWnd;

	public string pgName;

	private static Stopwatch watch;

	public DataTable QDt;

	public const string PATTERN = "([^A-Fa-f0-9]|\\s+?)+";

	public int idx;

	public bool tp2;

	public bool tp3;

	public bool tp4;

	public bool tp5;

	public bool tp6;

	public bool tp7;

	public bool tp8;

	public bool tp9;

	public bool tp15;

	private int zOne;

	private int zTwo;

	private int zThree;

	private int zFour;

	private int zFive;

	private int zSix;

	private int zSeven;

	private int zEight;

	private int zNine;

	private int jOne;

	private int jTwo;

	private int jThree;

	private int jFour;

	private int jFive;

	private int jSix;

	private int jSeven;

	private int jEight;

	private int jNine;

	private int zbTwo;

	private int zbThree;

	private int zbFour;

	private int zbFive;

	private int zbSix;

	private int zbSeven;

	private int zbEight;

	private int zbNine;

	private string NameTwo;

	private string NameThree;

	private string NameFour;

	private string NameFive;

	private string NameSix;

	private string NameSeven;

	private string NameEight;

	private string NameNine;

	private frmWeb frmw;

	public string BkName;

	private bool tms;

	private IContainer components;

	private Label lbl1;

	private StatusStrip statusStrip1;

	private ToolStripStatusLabel tsslbl1;

	private Button btn3;

	private Button btn4;

	private ToolStripStatusLabel tsslbl2;

	private ToolStripStatusLabel tsslbl4;

	private ToolStripStatusLabel tsslbl5;

	private ToolStripStatusLabel tsslbl6;

	private ToolStripProgressBar tsPrg1;

	private Label lbl2;

	private Label lbl3;

	private Label lbl4;

	private Button btn5;

	private ToolStripStatusLabel tsslbl7;

	private ContextMenuStrip contextMenuStrip1;

	private ToolStripMenuItem 进股吧ToolStripMenuItem;

	private ToolStripMenuItem 同花顺F10ToolStripMenuItem;

	private ToolStripMenuItem 龙虎榜ToolStripMenuItem;

	private DateTimeInput dti1;

	private StyleManager styleManager1;

	private CheckBox checkBox4;

	private System.Windows.Forms.Timer timer1;

	private ToolTip toolTip1;

	private LabelX labelX1;

	private ContextMenuStrip contextMenuStrip2;

	private ToolStripMenuItem 设置字体红色ToolStripMenuItem;

	private ToolStripMenuItem 设置字体ToolStripMenuItem;

	private TabPage tabPage9;

	private Panel panel11;

	private WebBrowser webBrowser8;

	private ButtonX buttonX6;

	private TabPage tabPage8;

	private CheckBox checkBox7;

	private Panel panel9;

	private WebBrowser webBrowser7;

	private Chart chart1;

	private DataGridViewX dGVX2;

	private ButtonX buttonX4;

	private ButtonX buttonX2;

	private DataGridViewX dGVX1;

	private TabPage tabPage7;

	private ButtonX buttonX5;

	private ButtonX buttonX3;

	private RichTextBoxEx richTextBoxEx2;

	private PanelEx panelEx1;

	private WebBrowser webBrowser6;

	private ButtonX buttonX1;

	private RichTextBoxEx richTextBoxEx1;

	private SuperGridControl sGC1;

	private GridColumn gridColumn1;

	private GridColumn gridColumn2;

	private GridColumn gridColumn3;

	private GridColumn gridColumn4;

	private GridColumn gridColumn5;

	private GridColumn gridColumn6;

	private GridColumn gridColumn7;

	private GridColumn gridColumn8;

	private GridColumn gridColumn9;

	private GridColumn gridColumn10;

	private TabPage tabPage6;

	private SplitContainer splitContainer6;

	private Button button19;

	private RadioButton radioButton5;

	private Button button7;

	private Panel panel7;

	private WebBrowser webBrowser4;

	private DataGridView dgv8;

	private DataGridViewTextBoxColumn Column49;

	private DataGridViewTextBoxColumn Column50;

	private DataGridViewTextBoxColumn Column51;

	private DataGridViewTextBoxColumn Column52;

	private DataGridViewTextBoxColumn Column53;

	private DataGridViewTextBoxColumn Column54;

	private DataGridViewTextBoxColumn Column55;

	private DataGridViewTextBoxColumn Column56;

	private DataGridViewTextBoxColumn Column57;

	private TabPage tabPage5;

	private SplitContainer splitContainer5;

	private Button button18;

	private RadioButton radioButton3;

	private Button button6;

	private Panel panel6;

	private WebBrowser webBrowser3;

	private DataGridView dgv7;

	private DataGridViewTextBoxColumn Column37;

	private DataGridViewTextBoxColumn Column38;

	private DataGridViewTextBoxColumn Column39;

	private DataGridViewTextBoxColumn Column40;

	private DataGridViewTextBoxColumn Column41;

	private DataGridViewTextBoxColumn Column42;

	private DataGridViewTextBoxColumn Column43;

	private DataGridViewTextBoxColumn Column44;

	private DataGridViewTextBoxColumn Column45;

	private DataGridViewTextBoxColumn Column46;

	private DataGridViewTextBoxColumn Column47;

	private DataGridViewTextBoxColumn Column48;

	private TabPage tabPage4;

	private SplitContainer splitContainer4;

	private Button button9;

	private Label label3;

	private Button button5;

	private Panel panel8;

	private WebBrowser webBrowser5;

	private DataGridView dgv6;

	private DataGridViewTextBoxColumn Column30;

	private DataGridViewTextBoxColumn Column31;

	private DataGridViewTextBoxColumn Column32;

	private DataGridViewTextBoxColumn Column33;

	private DataGridViewTextBoxColumn Column34;

	private DataGridViewTextBoxColumn Column35;

	private DataGridViewTextBoxColumn Column36;

	private TabPage tabPage3;

	private Panel panel3;

	private Label label2;

	private Label label1;

	private DataGridView dgv5;

	private DataGridViewTextBoxColumn Column24;

	private DataGridViewTextBoxColumn Column25;

	private DataGridViewTextBoxColumn Column26;

	private DataGridViewTextBoxColumn Column27;

	private DataGridViewTextBoxColumn Column28;

	private DataGridView dgv4;

	private DataGridViewTextBoxColumn Column19;

	private DataGridViewTextBoxColumn Column20;

	private DataGridViewTextBoxColumn Column21;

	private DataGridViewTextBoxColumn Column22;

	private DataGridViewTextBoxColumn Column23;

	private Button button2;

	private TabPage tabPage2;

	private Panel panel2;

	private Button button20;

	private Button button13;

	private RadioButton radioButton2;

	private Button button1;

	private SplitContainer splitContainer3;

	private Panel panel5;

	private WebBrowser webBrowser2;

	private DataGridView dgv3;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn15;

	private RichTextBox richTextBox2;

	private TabPage tabPage1;

	private Panel panel1;

	private TextBox textBox2;

	private Button button23;

	private Button button17;

	private Button button16;

	private TextBox textBox1;

	private CheckBox checkBox6;

	private Panel panel10;

	private RadioButton radioButton4;

	private RadioButton radioButton1;

	private Label label5;

	private ComboBox comboBox1;

	private CheckBox checkBox5;

	private CheckBox checkBox3;

	private Button button12;

	private Button button15;

	private CheckBox checkBox2;

	private CheckBox checkBox1;

	private Button button8;

	private Button button3;

	private Button btn1;

	private Button btn2;

	private SplitContainer splitContainer1;

	private SplitContainer splitContainer2;

	private Panel panel4;

	private WebBrowser webBrowser1;

	private DataGridView dgv1;

	private DataGridView dgv2;

	private DataGridViewTextBoxColumn Column16;

	private DataGridViewTextBoxColumn Column17;

	private DataGridViewTextBoxColumn Column18;

	private RichTextBox rtxt1;

	private TextBoxX textBoxX_0;

	private PictureBox pictureBox1;

	private Button button4;

	private TabControl tabControl1;

	private ButtonX buttonX7;

	private DataGridView dgv9;

	private DataGridViewTextBoxColumn Column58;

	private DataGridViewTextBoxColumn Column59;

	private DataGridViewTextBoxColumn Column60;

	private DataGridViewTextBoxColumn Column61;

	private DataGridViewTextBoxColumn Column62;

	private RichTextBoxEx richTextBoxEx3;

	private DataGridViewTextBoxColumn Column1;

	private DataGridViewTextBoxColumn Column2;

	private DataGridViewTextBoxColumn Column3;

	private DataGridViewTextBoxColumn Column4;

	private DataGridViewTextBoxColumn Column6;

	private DataGridViewTextBoxColumn Column29;

	private DataGridViewTextBoxColumn Column7;

	private DataGridViewTextBoxColumn Column8;

	private DataGridViewTextBoxColumn Column9;

	private DataGridViewTextBoxColumn Column10;

	private DataGridViewTextBoxColumn Column11;

	private DataGridViewTextBoxColumn Column12;

	private DataGridViewTextBoxColumn Column13;

	private DataGridViewTextBoxColumn Column14;

	private DataGridViewTextBoxColumn Column5;

	private DataGridViewTextBoxColumn Column15;

	private ContextMenuStrip contextMenuStrip3;

	private TabPage tabPage_0;

	private PanelEx panelEx2;

	private DataGridView dataGridView1;

	private PanelEx panelEx3;

	private DateTimeInput dateTimeInput2;

	private DateTimeInput dateTimeInput1;

	private ButtonX buttonX9;

	private ButtonX buttonX8;

	private LabelX labelX3;

	private LabelX labelX2;

	private ToolStripMenuItem 东财股吧ToolStripMenuItem;

	private ToolStripMenuItem 同花顺F10ToolStripMenuItem1;

	private TabPage tabPage_1;

	private WebBrowser webBrowser9;

	private Button button25;

	private TabPage tabPage_2;

	private SplitContainer splitContainer7;

	private ButtonX buttonX_0;

	private ToolStrip toolStrip1;

	private ToolStripButton toolStripButton1;

	private ToolStripButton toolStripButton2;

	private ToolStripButton toolStripButton3;

	private ToolStripButton toolStripButton4;

	private ToolStripTextBox toolStripTextBox1;

	private ToolStripButton toolStripButton15;

	private ToolStripButton toolStripButton5;

	private ToolStripButton toolStripButton6;

	private ToolStripButton toolStripButton7;

	private ToolStripButton toolStripButton11;

	private ToolStripButton toolStripButton12;

	private ToolStripButton toolStripButton13;

	private ToolStripButton toolStripButton14;

	private ToolStripSeparator toolStripSeparator1;

	private TabPage tabPage_3;

	private SplitContainer splitContainer8;

	private SplitContainer splitContainer9;

	private RichTextBoxEx ritBox1;

	private ButtonX buttonX_1;

	private ButtonX buttonX_2;

	private DataGridView dgv11;

	private DataGridView dgv12;

	private DataGridViewTextBoxColumn Column73;

	private DataGridViewTextBoxColumn Column74;

	private Label label4;

	private DataGridView dataGridView2;

	private DataGridViewTextBoxColumn Column75;

	private DataGridViewTextBoxColumn Column76;

	private DataGridViewTextBoxColumn Column77;

	private DataGridViewTextBoxColumn Column78;

	private DataGridViewTextBoxColumn Column79;

	private DataGridViewTextBoxColumn Column80;

	private DataGridViewTextBoxColumn Column81;

	private DataGridViewTextBoxColumn Column82;

	private CheckBoxX checkBoxX_0;

	private DataGridViewTextBoxColumn Column63;

	private DataGridViewTextBoxColumn Column64;

	private DataGridViewTextBoxColumn Column65;

	private DataGridViewTextBoxColumn Column66;

	private DataGridViewTextBoxColumn Column67;

	private DataGridViewTextBoxColumn Column68;

	private DataGridViewTextBoxColumn Column69;

	private DataGridViewTextBoxColumn Column70;

	private DataGridViewTextBoxColumn Column71;

	private DataGridViewTextBoxColumn Column72;

	private WebBrowser webBrowser10;

	private ToolStripStatusLabel toolStripStatusLabel1;

	private ToolStripButton toolStripButton16;

	private ToolStripButton toolStripButton17;

	private ToolStripSeparator toolStripSeparator2;

	private GroupPanel groupPanel1;

	private ButtonX buttonX_3;

	private LabelX labelX12;

	private LabelX labelX11;

	private TextBoxX textBoxX_1;

	private TextBoxX textBoxX_2;

	private TextBoxX textBoxX_3;

	private TextBoxX textBoxX_4;

	private LabelX labelX10;

	private LabelX labelX9;

	private LabelX labelX8;

	private LabelX labelX7;

	private LabelX labelX6;

	private LabelX labelX5;

	private RadioButton radioButton7;

	private RadioButton radioButton6;

	private LabelX labelX13;

	private ContextMenuStrip contextMenuStrip4;

	private ToolStripMenuItem 东财股吧ToolStripMenuItem1;

	private ToolStripMenuItem 龙虎榜ToolStripMenuItem1;

	private ContextMenuStrip contextMenuStrip5;

	private ToolStripMenuItem 东财股吧ToolStripMenuItem2;

	private ToolStripMenuItem 龙虎榜ToolStripMenuItem2;

	private ContextMenuStrip contextMenuStrip6;

	private ToolStripMenuItem 东财股吧ToolStripMenuItem3;

	private TabPage tabPage_4;

	private DataGridView Hdgv1;

	private Label label10;

	private Label label9;

	private Label label8;

	private Label label7;

	private Label label6;

	private DateTimePicker dateTimePicker1;

	private Button button24;

	private Button button27;

	private Button button26;

	private DataGridView Hdgv6;

	private DataGridView Hdgv5;

	private DataGridView Hdgv4;

	private DataGridView Hdgv3;

	private DataGridView Hdgv2;

	private Label label11;

	private Label label12;

	private ContextMenuStrip contextMenuStrip7;

	private ToolStripMenuItem 东财股吧ToolStripMenuItem4;

	private ToolStripMenuItem 龙虎榜ToolStripMenuItem3;

	private DataGridViewTextBoxColumn Column83;

	private DataGridViewTextBoxColumn Column84;

	private DataGridViewTextBoxColumn Column85;

	private DataGridViewTextBoxColumn Column86;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn30;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn31;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn32;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn33;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn26;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn27;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn28;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn29;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn22;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn23;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn24;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn25;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn18;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn19;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn20;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn21;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn16;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn17;

	private Label label13;

	private ContextMenuStrip contextMenuStrip8;

	private ToolStripMenuItem 龙虎榜ToolStripMenuItem4;

	private Button button28;

	private Button button29;

	private ButtonX buttonX_4;

	private ButtonX buttonX_5;

	private Button button30;

	private TextBox textBox3;

	private Button button31;

	private TextBox textBox4;

	private Button button34;

	private System.Windows.Forms.Timer timer2;

	private ButtonX buttonX_6;

	private Label lbl5;

	private System.Windows.Forms.Timer timer3;

	private Button button36;

	private ToolStripStatusLabel toolStripStatusLabel2;

	private static Form1 form1_0;

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public Form1()
	{
		
		ini = new iniFiles(AppDomain.CurrentDomain.BaseDirectory + "\\jdfpConfig.ini");
		hWnd = IntPtr.Zero;
		HWND_BROADCAST = IntPtr.Zero;
		HWND_BROADCASTdzh = IntPtr.Zero;
		HWND_BROADCASTths = IntPtr.Zero;
		jpJlhWnd = IntPtr.Zero;
		pgName = "通达信";
		QDt = new DataTable();
		NameTwo = "";
		NameThree = "";
		NameFour = "";
		NameFive = "";
		NameSix = "";
		NameSeven = "";
		NameEight = "";
		NameNine = "";
		BkName = "";
		((RibbonForm)this).EnableGlass = false;
		InitializeComponent();
	}

	[DllImport("holiday.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern IntPtr ExStr(string s);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string lpszWindow);

	[DllImport("user32.dll")]
	public static extern int SendMessage(IntPtr hwnd, int msg, int wParam, ref COPYDATASTRUCT lParam);

	[DllImport("user32.dll")]
	private static extern int SendMessageA(IntPtr hwnd, int wMsg, int wParam, string lParam);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern uint RegisterWindowMessage(string lpString);

	[DllImport("user32.dll")]
	public static extern int PostMessage(IntPtr hWnd, uint Msg, int wParam, int lParam);

	[DllImport("user32.dll")]
	private static extern int EnumWindows(EnumWindowsProc hWnd, IntPtr lParam);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int nMaxCount);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

	[DllImport("user32.dll")]
	private static extern bool SetForegroundWindow(IntPtr hWnd);

	public bool jlwindow(IntPtr hWnd, IntPtr lParam)
	{
		StringBuilder stringBuilder = new StringBuilder(100);
		StringBuilder stringBuilder2 = new StringBuilder(100);
		GetWindowText(hWnd, stringBuilder, stringBuilder.Capacity);
		GetClassName(hWnd, stringBuilder2, stringBuilder2.Capacity);
		if ((stringBuilder2.ToString().Contains("Afx:0033") || stringBuilder2.ToString().Contains("Afx:00400000:0")) && stringBuilder.ToString() == "")
		{
			IntPtr intPtr = FindWindowEx(hWnd, IntPtr.Zero, "Edit", null);
			if (intPtr != IntPtr.Zero)
			{
				jpJlhWnd = intPtr;
			}
		}
		return true;
	}

	public bool PrintWinThs(IntPtr hWnd, IntPtr lParam)
	{
		StringBuilder stringBuilder = new StringBuilder(100);
		GetWindowText(hWnd, stringBuilder, stringBuilder.Capacity);
		if (stringBuilder.ToString().Contains("同花顺("))
		{
			HWND_BROADCASTths = hWnd;
			ToolStripStatusLabel toolStripStatusLabel = tsslbl7;
			toolStripStatusLabel.Text = toolStripStatusLabel.Text + " THS:" + hWnd.ToString("X");
			tsslbl2.Text += " 同花顺 ";
		}
		return true;
	}

	public bool method_0(IntPtr hWnd, IntPtr lParam)
	{
		StringBuilder stringBuilder = new StringBuilder(100);
		StringBuilder stringBuilder2 = new StringBuilder(100);
		GetWindowText(hWnd, stringBuilder, stringBuilder.Capacity);
		GetClassName(hWnd, stringBuilder2, stringBuilder2.Capacity);
		if (stringBuilder.ToString().Contains("大智慧") && stringBuilder2.ToString().Contains("Afx:00"))
		{
			HWND_BROADCASTdzh = hWnd;
			ToolStripStatusLabel toolStripStatusLabel = tsslbl7;
			toolStripStatusLabel.Text = toolStripStatusLabel.Text + " DZH:" + hWnd.ToString("X");
			tsslbl2.Text += " 大智慧 ";
		}
		return true;
	}

	public bool PrintWindow(IntPtr hWnd, IntPtr lParam)
	{
		StringBuilder stringBuilder = new StringBuilder(100);
		StringBuilder stringBuilder2 = new StringBuilder(100);
		GetWindowText(hWnd, stringBuilder, stringBuilder.Capacity);
		GetClassName(hWnd, stringBuilder2, stringBuilder2.Capacity);
		if (stringBuilder.ToString().Contains(pgName) && stringBuilder2.ToString().Contains("TdxW_MainFrame_Class"))
		{
			HWND_BROADCAST = hWnd;
			ToolStripStatusLabel toolStripStatusLabel = tsslbl7;
			toolStripStatusLabel.Text = toolStripStatusLabel.Text + " TDX:" + hWnd.ToString("X") + " ";
			tsslbl2.Text += pgName;
		}
		return true;
	}

	public void method_1()
	{
		tsslbl2.Text = "";
		tsslbl7.Text = "";
		HWND_BROADCAST = IntPtr.Zero;
		HWND_BROADCASTths = IntPtr.Zero;
		HWND_BROADCASTdzh = IntPtr.Zero;
		EnumWindows(PrintWindow, IntPtr.Zero);
		EnumWindows(PrintWinThs, IntPtr.Zero);
		EnumWindows(jlwindow, IntPtr.Zero);
		EnumWindows(method_0, IntPtr.Zero);
	}

	private string GetHttpWebRequest(string url)
	{
		string ztJson = ZtApi.TryResolve(url);
		if (ztJson != null)
		{
			return ztJson;
		}
		try
		{
			HttpWebRequest obj = (HttpWebRequest)WebRequest.Create(new Uri(url));
			obj.UserAgent = "User-Agent:Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.2; .NET CLR 1.0.3705";
			obj.Accept = "*/*";
			obj.KeepAlive = true;
			obj.Headers.Add("Accept-Language", "zh-cn,en-us;q=0.5");
			HttpWebResponse httpWebResponse = (HttpWebResponse)obj.GetResponse();
			if (httpWebResponse.StatusCode != HttpStatusCode.OK)
			{
				return null;
			}
			Stream responseStream = httpWebResponse.GetResponseStream();
			StreamReader streamReader = new StreamReader(responseStream, Encoding.GetEncoding("utf-8"));
			string result = streamReader.ReadToEnd();
			streamReader.Close();
			responseStream.Close();
			httpWebResponse.Close();
			return result;
		}
		catch
		{
			return null;
		}
	}

	public DateTime GetDateTime(string strLongTime)
	{
		long num = Convert.ToInt64(strLongTime) * 10000000L;
		long ticks = new DateTime(1970, 1, 1, 8, 0, 0).Ticks + num;
		return new DateTime(ticks);
	}

	public double zEy(double e)
	{
		return Math.Round(e * 1E-08, 2);
	}

	public string ToEy(string s)
	{
		string result = "";
		if (double.TryParse(s, out var result2))
		{
			result = Math.Round(result2 * 1E-08, 2).ToString("0.00");
		}
		return result;
	}

	public double zWy(double e)
	{
		return Math.Round(e * 0.0001, 0);
	}

	public double GetPercentage(double strlongdou)
	{
		new NumberFormatInfo().PercentDecimalDigits = 2;
		return Math.Round(Convert.ToDouble(strlongdou) * 100.0, 2);
	}

	private void DelSt()
	{
		for (int i = 0; i < dgv1.Rows.Count; i++)
		{
			string text = dgv1.Rows[i].Cells[1].Value.ToString().Substring(0, 1);
			if (text == "S" || text == "*")
			{
				dgv1.Rows.Remove(dgv1.Rows[i]);
				i--;
			}
		}
	}

	private void DelZbSt()
	{
		for (int i = 0; i < dgv3.Rows.Count; i++)
		{
			string text = dgv3.Rows[i].Cells[1].Value.ToString().Substring(0, 1);
			if (text == "S" || text == "*")
			{
				dgv3.Rows.Remove(dgv3.Rows[i]);
				i--;
			}
		}
	}

	private void rdbktj()
	{
		// 原来这里和各处各算一套（按前两个字模糊合并、再 distinct），
		// 会造成右侧「数量」重复计数、和左侧题材对不上。统一走 bkTj 的口径。
		bkTj();
	}

	private void bkTj()
	{
		try
		{
			// 按「涨停原因」第一段（题材）分组：
			//   数量 = 该题材当日涨停家数（严格按题材相同计数，不再按前两个字模糊合并）
			//   热点分析 = 该题材里连板最高的代表股 + 它的完整涨停原因
			List<string> themes = new List<string>();
			Dictionary<string, int> counts = new Dictionary<string, int>();
			Dictionary<string, int> topBoard = new Dictionary<string, int>();
			Dictionary<string, string> topDetail = new Dictionary<string, string>();
			foreach (DataGridViewRow item in (IEnumerable)dgv1.Rows)
			{
				if (item.Cells[3].Value == null)
				{
					continue;
				}
				string full = item.Cells[3].Value.ToString();
				string theme = full.Split('+')[0].Trim();
				if (theme.Length == 0)
				{
					continue;
				}
				if (!counts.ContainsKey(theme))
				{
					counts.Add(theme, 0);
					topBoard.Add(theme, -1);
					topDetail.Add(theme, "");
					themes.Add(theme);
				}
				counts[theme] = counts[theme] + 1;
				int board;
				if (!int.TryParse(Convert.ToString(item.Cells[2].Value), out board))
				{
					board = 0;
				}
				string name = Convert.ToString(item.Cells[1].Value);
				string detail = Convert.ToString(item.Cells[14].Value);
				if (string.IsNullOrEmpty(detail))
				{
					detail = full;
				}
				if (detail.StartsWith(theme))
				{
					detail = detail.Substring(theme.Length).TrimStart('+');
				}
				if (board > topBoard[theme])
				{
					topBoard[theme] = board;
					topDetail[theme] = ((detail.Length == 0) ? (name + " " + board + "板") : (name + " " + board + "板：" + detail));
				}
			}
			List<KeyValuePair<string, int>> sorted = new List<KeyValuePair<string, int>>();
			foreach (string theme in themes)
			{
				sorted.Add(new KeyValuePair<string, int>(theme, counts[theme]));
			}
			sorted.Sort(delegate(KeyValuePair<string, int> a, KeyValuePair<string, int> b)
			{
				if (a.Value != b.Value)
				{
					return b.Value - a.Value;
				}
				return topBoard[b.Key] - topBoard[a.Key];
			});
			dgv2.Rows.Clear();
			foreach (KeyValuePair<string, int> kv in sorted)
			{
				// 热点分析优先用当日题材相关消息（利好驱动），没有消息时退回到代表股+原因
				string news = ZtApi.GetHotNews(kv.Key);
				string hot = string.IsNullOrEmpty(news) ? topDetail[kv.Key] : news;
				int ri = dgv2.Rows.Add(kv.Key, kv.Value, hot);
				// 热点分析列很窄，完整说明放到悬停提示里
				dgv2.Rows[ri].Cells[2].ToolTipText = hot;
				dgv2.Rows[ri].Cells[0].ToolTipText = kv.Key + "：" + kv.Value + " 只涨停";
			}
			tsPrg1.Visible = false;
		}
		catch
		{
		}
	}

	private void jr()
	{
		string strDT = "";
		string url = "http://flash-api.xuangubao.cn/api/pool/detail?pool_name=limit_up";
		// 先把本次复盘要用的接口并发拉一遍（约 1 秒），后面的逐项调用就只解析不再等网络
		ZtApi.PrefetchNews();
		ZtApi.Prewarm(DateTime.Today);
		Run(url);
		ZTXX();
		dpzdb(strDT);
		lgt();
	}

	private void button1_Click(object sender, EventArgs e)
	{
		if (!(((Control)(object)this).Text != "简单复盘"))
		{
			checkBox1.Checked = false;
			checkBox2.Checked = false;
			checkBox3.Checked = false;
			checkBox6.Checked = false;
			DateTime date = dti1.Value.Date;
			DateTime date2 = DateTime.Now.Date;
			if (DateTime.Compare(date, date2) == 0)
			{
				jr();
			}
			else
			{
				string text = "&date=" + dti1.Value.ToString("yyyy-MM-dd");
				string url = "http://flash-api.xuangubao.cn/api/pool/detail?pool_name=limit_up" + text;
				ZtApi.Prewarm(dti1.Value.Date);
				Run(url);
				ZTXX();
				dpzdb(text);
				lgt();
			}
			GC.Collect();
		}
	}

	public void dgvclear()
	{
		int rowCount = dgv1.RowCount;
		if (rowCount > 0)
		{
			for (int i = 0; i < rowCount; i++)
			{
				dgv1.Rows.Clear();
			}
		}
	}

	private DataTable FPTable(string GetJson)
	{
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("股票代码", typeof(string)));
		dataTable.Columns.Add(new DataColumn("股票名称", typeof(string)));
		dataTable.Columns.Add(new DataColumn("连板", typeof(int)));
		dataTable.Columns.Add(new DataColumn("涨停原因", typeof(string)));
		dataTable.Columns.Add(new DataColumn("最新", typeof(double)));
		dataTable.Columns.Add(new DataColumn("涨幅", typeof(double)));
		dataTable.Columns.Add(new DataColumn("封单比%", typeof(double)));
		dataTable.Columns.Add(new DataColumn("换手率", typeof(double)));
		dataTable.Columns.Add(new DataColumn("流通值", typeof(double)));
		dataTable.Columns.Add(new DataColumn("总市值", typeof(double)));
		dataTable.Columns.Add(new DataColumn("首封时间", typeof(DateTime)));
		dataTable.Columns.Add(new DataColumn("最后封板", typeof(DateTime)));
		dataTable.Columns.Add(new DataColumn("开板", typeof(int)));
		dataTable.Columns.Add(new DataColumn("几天几板", typeof(string)));
		dataTable.Columns.Add(new DataColumn("涨停分析", typeof(string)));
		dataTable.Columns.Add(new DataColumn("热点分析", typeof(string)));
		try
		{
			JsClass.Root root = JsonConvert.DeserializeObject<JsClass.Root>(GetJson);
			tsPrg1.Minimum = 0;
			tsPrg1.Maximum = root.data.Count;
			tsPrg1.Value = 1;
			tsPrg1.Step = 1;
			tsPrg1.Visible = true;
			if (checkBox4.Checked)
			{
				for (int i = 0; i < root.data.Count; i++)
				{
					tsPrg1.PerformStep();
					DataRow dataRow = dataTable.NewRow();
					string text = root.data[i].stock_chi_name.Substring(0, 1);
					if (text == "S" || text == "*")
					{
						continue;
					}
					dataRow["股票代码"] = root.data[i].symbol.Substring(0, 6);
					dataRow["股票名称"] = root.data[i].stock_chi_name;
					dataRow["连板"] = root.data[i].limit_up_days;
					if (root.data[i].surge_reason != null)
					{
						if (root.data[i].surge_reason.related_plates == null)
						{
							dataRow["涨停原因"] = "其他";
						}
						else if (root.data[i].surge_reason.related_plates.Count != 0)
						{
							if (root.data[i].surge_reason.related_plates.Count == 1)
							{
								DataRow dataRow2 = dataRow;
								dataRow2["涨停原因"] = dataRow2["涨停原因"]?.ToString() + root.data[i].surge_reason.related_plates[0].plate_name;
							}
							else
							{
								string text2 = "";
								for (int j = 1; j < root.data[i].surge_reason.related_plates.Count; j++)
								{
									text2 = text2 + "+" + root.data[i].surge_reason.related_plates[j].plate_name;
								}
								DataRow dataRow2 = dataRow;
								dataRow2["涨停原因"] = dataRow2["涨停原因"]?.ToString() + root.data[i].surge_reason.related_plates[0].plate_name + text2;
							}
						}
						dataRow["涨停分析"] = root.data[i].surge_reason.stock_reason;
					}
					else
					{
						dataRow["涨停原因"] = "其他";
					}
					dataRow["最新"] = root.data[i].price;
					dataRow["涨幅"] = GetPercentage(root.data[i].change_percent);
					dataRow["封单比%"] = GetPercentage(root.data[i].buy_lock_volume_ratio);
					dataRow["换手率"] = GetPercentage(root.data[i].turnover_ratio);
					dataRow["流通值"] = zEy(root.data[i].non_restricted_capital);
					dataRow["总市值"] = zEy(root.data[i].total_capital);
					dataRow["首封时间"] = GetDateTime(root.data[i].first_limit_up.ToString());
					dataRow["最后封板"] = GetDateTime(root.data[i].last_limit_up.ToString());
					dataRow["开板"] = root.data[i].break_limit_up_times;
					if (root.data[i].m_days_n_boards_boards == 0)
					{
						dataRow["几天几板"] = "";
					}
					else
					{
						dataRow["几天几板"] = root.data[i].m_days_n_boards_days + "天" + root.data[i].m_days_n_boards_boards + "板";
					}
					if (root.data[i].surge_reason != null)
					{
						if (root.data[i].surge_reason.related_plates != null)
						{
							dataRow["热点分析"] = root.data[i].surge_reason.related_plates[0].plate_reason;
						}
						else
						{
							dataRow["热点分析"] = "";
						}
					}
					dataTable.Rows.Add(dataRow);
				}
			}
			else
			{
				for (int k = 0; k < root.data.Count; k++)
				{
					tsPrg1.PerformStep();
					DataRow dataRow3 = dataTable.NewRow();
					dataRow3["股票代码"] = root.data[k].symbol.Substring(0, 6);
					dataRow3["股票名称"] = root.data[k].stock_chi_name;
					dataRow3["连板"] = root.data[k].limit_up_days;
					if (root.data[k].surge_reason != null)
					{
						if (root.data[k].surge_reason.related_plates == null)
						{
							dataRow3["涨停原因"] = "其他";
						}
						else if (root.data[k].surge_reason.related_plates.Count != 0)
						{
							if (root.data[k].surge_reason.related_plates.Count != 1)
							{
								string text3 = "";
								for (int l = 1; l < root.data[k].surge_reason.related_plates.Count; l++)
								{
									text3 = text3 + "+" + root.data[k].surge_reason.related_plates[l].plate_name;
								}
								DataRow dataRow2 = dataRow3;
								dataRow2["涨停原因"] = dataRow2["涨停原因"]?.ToString() + root.data[k].surge_reason.related_plates[0].plate_name + text3;
							}
							else
							{
								DataRow dataRow2 = dataRow3;
								dataRow2["涨停原因"] = dataRow2["涨停原因"]?.ToString() + root.data[k].surge_reason.related_plates[0].plate_name;
							}
						}
						dataRow3["涨停分析"] = root.data[k].surge_reason.stock_reason;
					}
					else
					{
						dataRow3["涨停原因"] = "其他";
					}
					dataRow3["最新"] = root.data[k].price;
					dataRow3["涨幅"] = GetPercentage(root.data[k].change_percent);
					dataRow3["封单比%"] = GetPercentage(root.data[k].buy_lock_volume_ratio);
					dataRow3["换手率"] = GetPercentage(root.data[k].turnover_ratio);
					dataRow3["流通值"] = zEy(root.data[k].non_restricted_capital);
					dataRow3["总市值"] = zEy(root.data[k].total_capital);
					dataRow3["首封时间"] = GetDateTime(root.data[k].first_limit_up.ToString());
					dataRow3["最后封板"] = GetDateTime(root.data[k].last_limit_up.ToString());
					dataRow3["开板"] = root.data[k].break_limit_up_times;
					if (root.data[k].m_days_n_boards_boards == 0)
					{
						dataRow3["几天几板"] = "";
					}
					else
					{
						dataRow3["几天几板"] = root.data[k].m_days_n_boards_days + "天" + root.data[k].m_days_n_boards_boards + "板";
					}
					if (root.data[k].surge_reason != null)
					{
						if (root.data[k].surge_reason.related_plates != null)
						{
							dataRow3["热点分析"] = root.data[k].surge_reason.related_plates[0].plate_reason;
						}
						else
						{
							dataRow3["热点分析"] = "";
						}
					}
					dataTable.Rows.Add(dataRow3);
				}
			}
		}
		catch
		{
		}
		if (radioButton1.Checked)
		{
			dataTable.DefaultView.Sort = "连板 Desc";
		}
		else
		{
			dataTable.DefaultView.Sort = "最后封板 Desc";
		}
		dataTable = dataTable.DefaultView.ToTable();
		tsPrg1.Visible = false;
		return dataTable;
	}

	public void Fupan(string GetJson)
	{
		try
		{
			dgv1.Rows.Clear();
			JsClass.Root root = JsonConvert.DeserializeObject<JsClass.Root>(GetJson);
			tsPrg1.Minimum = 0;
			tsPrg1.Maximum = root.data.Count;
			tsPrg1.Value = 1;
			tsPrg1.Step = 1;
			for (int i = 0; i < root.data.Count; i++)
			{
				tsPrg1.PerformStep();
				dgv1.Rows.Add();
				dgv1.Rows[i].Cells[0].Value = root.data[i].symbol.Substring(0, 6);
				dgv1.Rows[i].Cells[1].Value = root.data[i].stock_chi_name;
				dgv1.Rows[i].Cells[2].Value = root.data[i].limit_up_days;
				if (root.data[i].surge_reason == null)
				{
					dgv1.Rows[i].Cells[3].Value = "";
					dgv1.Rows[i].Cells[14].Value = "";
				}
				else
				{
					if (root.data[i].surge_reason.related_plates == null)
					{
						dgv1.Rows[i].Cells[3].Value = "";
					}
					else if (root.data[i].surge_reason.related_plates.Count != 0)
					{
						if (root.data[i].surge_reason.related_plates.Count != 1)
						{
							string text = "";
							for (int j = 1; j < root.data[i].surge_reason.related_plates.Count; j++)
							{
								text = text + "+" + root.data[i].surge_reason.related_plates[j].plate_name;
							}
							DataGridViewCell dataGridViewCell = dgv1.Rows[i].Cells[3];
							dataGridViewCell.Value = dataGridViewCell.Value?.ToString() + root.data[i].surge_reason.related_plates[0].plate_name + text;
						}
						else
						{
							DataGridViewCell dataGridViewCell2 = dgv1.Rows[i].Cells[3];
							dataGridViewCell2.Value = dataGridViewCell2.Value?.ToString() + root.data[i].surge_reason.related_plates[0].plate_name;
						}
					}
					dgv1.Rows[i].Cells[14].Value = root.data[i].surge_reason.stock_reason;
				}
				dgv1.Rows[i].Cells[4].Value = root.data[i].price;
				dgv1.Rows[i].Cells[5].Value = GetPercentage(root.data[i].change_percent);
				dgv1.Rows[i].Cells[6].Value = GetPercentage(root.data[i].buy_lock_volume_ratio);
				dgv1.Rows[i].Cells[7].Value = GetPercentage(root.data[i].turnover_ratio);
				dgv1.Rows[i].Cells[8].Value = zEy(root.data[i].non_restricted_capital);
				dgv1.Rows[i].Cells[9].Value = zEy(root.data[i].total_capital);
				dgv1.Rows[i].Cells[10].Value = GetDateTime(root.data[i].first_limit_up.ToString());
				dgv1.Rows[i].Cells[11].Value = GetDateTime(root.data[i].last_limit_up.ToString());
				dgv1.Rows[i].Cells[12].Value = root.data[i].break_limit_up_times;
				if (root.data[i].m_days_n_boards_boards == 0)
				{
					dgv1.Rows[i].Cells[13].Value = "";
				}
				else
				{
					dgv1.Rows[i].Cells[13].Value = root.data[i].m_days_n_boards_days + "天" + root.data[i].m_days_n_boards_boards + "板";
				}
				if (root.data[i].surge_reason != null)
				{
					if (root.data[i].surge_reason.related_plates == null)
					{
						dgv1.Rows[i].Cells[15].Value = "";
					}
					else
					{
						dgv1.Rows[i].Cells[15].Value = root.data[i].surge_reason.related_plates[0].plate_reason;
					}
				}
			}
		}
		catch
		{
		}
		Application.DoEvents();
		delToRow();
		Application.DoEvents();
		dgv1.Sort(dgv1.Columns[2], ListSortDirection.Descending);
		dgv1.CurrentCell = dgv1.Rows[0].Cells[2];
		dgv1.Rows[0].Selected = true;
		Application.DoEvents();
		bkTj();
		tsPrg1.Visible = false;
	}

	private void delToRow()
	{
		tsPrg1.Minimum = 0;
		tsPrg1.Maximum = dgv1.Rows.Count;
		tsPrg1.Step = 1;
		try
		{
			for (int i = 0; i < dgv1.Rows.Count; i++)
			{
				tsPrg1.PerformStep();
				if (dgv1.Rows[i].Cells[3].Value.ToString() == string.Empty)
				{
					dgv1.Rows.Remove(dgv1.Rows[i]);
					i--;
				}
			}
		}
		catch
		{
		}
		tsPrg1.Visible = false;
	}

	private void dgv1_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		rtxt1.Text = "";
		dgv1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		if (e.ColumnIndex < 0 || e.RowIndex < 0 || dgv1.Rows.Count <= 0)
		{
			return;
		}
		rtxt1.Text = dgv1.Rows[e.RowIndex].Cells[0].Value.ToString() + "\u3000 " + dgv1.Rows[e.RowIndex].Cells[1].Value?.ToString() + "：\u3000" + dgv1.Rows[e.RowIndex].Cells[14].Value?.ToString() + "\r\n" + dgv1.Rows[e.RowIndex].Cells[3].Value?.ToString() + "：\u3000" + dgv1.Rows[e.RowIndex].Cells[15].Value;
		string obj = dgv1.Rows[e.RowIndex].Cells[3].Value.ToString();
		foreach (DataGridViewRow item in (IEnumerable)dgv2.Rows)
		{
			if (item.Cells[0].Value.Equals(obj))
			{
				dgv2.CurrentCell = item.Cells[0];
			}
		}
	}

	private void dgv2_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		rtxt1.Text = "";
		if (e.ColumnIndex >= 0 && e.RowIndex >= 0 && dgv2.Rows.Count > 0)
		{
			string text = Convert.ToString(dgv2.Rows[e.RowIndex].Cells[0].Value);
			string hot = Convert.ToString(dgv2.Rows[e.RowIndex].Cells[2].Value);
			string cnt = Convert.ToString(dgv2.Rows[e.RowIndex].Cells[1].Value);
			rtxt1.Text = text + ": " + cnt + " 只  " + hot;
			// 联动左侧涨停板：把该题材下的股票全部选中，并滚动到第一只
			dgv1.MultiSelect = true;
			dgv1.ClearSelection();
			int first = -1;
			foreach (DataGridViewRow item in (IEnumerable)dgv1.Rows)
			{
				if (item.Cells[3].Value == null)
				{
					continue;
				}
				if (item.Cells[3].Value.ToString().Split('+')[0].Trim() == text)
				{
					item.Selected = true;
					if (first < 0)
					{
						first = item.Index;
					}
				}
			}
			if (first >= 0)
			{
				dgv1.FirstDisplayedScrollingRowIndex = first;
			}
		}
	}

	private void dgv2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = dgv2.CurrentRow.Index;
		string obj = dgv2.Rows[index].Cells[0].Value.ToString();
		dgv1.Sort(dgv1.Columns[3], ListSortDirection.Ascending);
		foreach (DataGridViewRow item in (IEnumerable)dgv1.Rows)
		{
			if (item.Cells[3].Value.Equals(obj))
			{
				int rowIndex = item.Cells[2].RowIndex;
				dgv1.CurrentCell = dgv1.Rows[rowIndex].Cells[3];
				break;
			}
		}
	}

	private void LD(string code)
	{
		if (HWND_BROADCASTths != IntPtr.Zero)
		{
			SetForegroundWindow(HWND_BROADCASTths);
			Thread.Sleep(100);
			SendMessageA(jpJlhWnd, 12, 0, code);
			Thread.Sleep(100);
			SendKeys.SendWait("{Enter}");
		}
		if (HWND_BROADCAST != IntPtr.Zero)
		{
			string text = code;
			text = ((!(text.Substring(0, 1) == "6")) ? ("6" + text) : ("7" + text));
			uint msg = RegisterWindowMessage("Stock");
			PostMessage(HWND_BROADCAST, msg, Convert.ToInt32(text), 0);
		}
		if (HWND_BROADCASTdzh != IntPtr.Zero)
		{
			string text2 = code;
			text2 = ((!(text2.Substring(0, 1) == "6")) ? ("6" + text2) : ("7" + text2));
			uint msg2 = RegisterWindowMessage("Stock");
			PostMessage(HWND_BROADCASTdzh, msg2, Convert.ToInt32(text2), 0);
		}
	}

	private void dgv1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		tsslbl2.Text.Trim();
		int index = dgv1.CurrentRow.Index;
		string code = dgv1.Rows[index].Cells[0].Value.ToString();
		LD(code);
	}

	public void iniCon()
	{
		try
		{
			if (ini.ExistINIFile())
			{
				if (ini.IniReadValue("SetProgram", "ProgramName").Length > 1)
				{
					pgName = ini.IniReadValue("SetProgram", "ProgramName");
				}
				string text = ini.IniReadValue("BACKCOLORSET", "BackColor");
				if (text.Length > 1)
				{
					((Control)(object)this).BackColor = Color.FromName(text);
				}
				if (ini.IniReadValue("SetProgram", "ST") == "True")
				{
					checkBox4.Checked = true;
				}
				else
				{
					checkBox4.Checked = false;
				}
				if (ini.IniReadValue("SetProgram", "KPLST") == "True")
				{
					checkBoxX_0.Checked = true;
				}
				else
				{
					checkBoxX_0.Checked = false;
				}
				comboBox1.Text = ini.IniReadValue("SetProgram", "AUTOREF");
				textBox1.Text = ini.IniReadValue("MARK", "TDXPATH");
				string familyName = ini.IniReadValue("FONTSET", "FONT");
				string text2 = ini.IniReadValue("FONTSET", "FONTCOLOR");
				if (!IsIllegalHexadecimal(text2))
				{
					rtxt1.ForeColor = ColorTranslator.FromHtml("#" + text2);
				}
				else
				{
					rtxt1.ForeColor = ColorTranslator.FromHtml(text2);
				}
				rtxt1.Font = new Font(familyName, 12f);
				ini.IniReadValue("FONTSET", "FONTDX");
			}
		}
		catch
		{
		}
	}

	public bool IsIllegalHexadecimal(string hex)
	{
		return Regex.IsMatch(hex, "([^A-Fa-f0-9]|\\s+?)+");
	}

	private void Form1_Load(object sender, EventArgs e)
	{
		timer2.Enabled = false;
		panel4.Visible = false;
		panel5.Visible = false;
		panel6.Visible = false;
		panel7.Visible = false;
		panel8.Visible = false;
		((Control)(object)panelEx1).Visible = false;
		panel9.Visible = false;
		tsslbl4.Text = DateTime.Now.ToString();
		iniCon();
		method_1();
		((DataGridView)(object)dGVX2).BackgroundColor = Color.White;
		((DataGridView)(object)dGVX1).BackgroundColor = Color.White;
		dti1.Value = DateTime.Now;
		try
		{
			HoClass.Root root = JsonConvert.DeserializeObject<HoClass.Root>(Hday());
			for (int i = 0; i < root.data.Count; i++)
			{
				for (int j = 0; j < root.data[i].Holiday.Count; j++)
				{
					DateTime dateTime = Convert.ToDateTime(root.data[i].Year + "-" + root.data[i].Holiday[j]);
					if (DateTime.Now.Date == dateTime)
					{
						dti1.Value = dti1.Value.AddDays(-1.0);
					}
				}
			}
			DateTime date = dti1.Value.Date;
			DateTime date2 = DateTime.Now.Date;
			if (DateTime.Compare(date, date2) > 0)
			{
				((Control)(object)dti1).Text = DateTime.Now.ToString("yyyy-MM-dd");
			}
			if (dti1.Value.DayOfWeek.ToString().Contains("Saturday"))
			{
				((Control)(object)dti1).Text = dti1.Value.AddDays(-1.0).ToString();
				dateTimePicker1.Value = dateTimePicker1.Value.AddDays(-1.0);
			}
			if (dti1.Value.DayOfWeek.ToString().Contains("Sunday"))
			{
				((Control)(object)dti1).Text = dti1.Value.AddDays(-2.0).ToString();
				dateTimePicker1.Value = dateTimePicker1.Value.AddDays(-2.0);
			}
			dateTimeInput1.Value = DateTime.Now.Date;
			dateTimeInput2.Value = dateTimeInput1.Value.AddDays(-1.0);
			if (dateTimeInput1.Value.DayOfWeek.ToString().Contains("Saturday"))
			{
				dateTimeInput1.Value = dateTimeInput1.Value.AddDays(-1.0);
				dateTimeInput2.Value = dateTimeInput1.Value.AddDays(-1.0);
			}
			if (dateTimeInput1.Value.DayOfWeek.ToString().Contains("Sunday"))
			{
				dateTimeInput1.Value = dateTimeInput1.Value.AddDays(-2.0);
				dateTimeInput2.Value = dateTimeInput1.Value.AddDays(-2.0);
			}
			if (dateTimeInput2.Value.DayOfWeek.ToString().Contains("Saturday"))
			{
				dateTimeInput2.Value = dateTimeInput1.Value.AddDays(-2.0);
			}
			if (dateTimeInput2.Value.DayOfWeek.ToString().Contains("Sunday"))
			{
				dateTimeInput2.Value = dateTimeInput1.Value.AddDays(-3.0);
			}
		}
		catch
		{
		}
		LocalUg = Autogetug(webBrowser4);
		tabControl1.TabPages.Remove(tabPage_3);
	}

	private string Autogetug(WebBrowser wb)
	{
		wb = new WebBrowser();
		wb.Navigate("about:blank");
		object domWindow = wb.Document.Window.DomWindow;
		object obj = domWindow.GetType().InvokeMember("navigator", BindingFlags.GetProperty, null, domWindow, new object[0]);
		return obj.GetType().InvokeMember("userAgent", BindingFlags.GetProperty, null, obj, new object[0]).ToString();
	}

	private string Hday()
	{
		return Marshal.PtrToStringAnsi(ExStr(((Control)(object)this).Text));
	}

	private void btn2_Click(object sender, EventArgs e)
	{
		try
		{
			if (dgv1.Rows.Count == 0)
			{
				MessageBox.Show("表格为空！", "简单复盘提示");
				return;
			}
			string text = "";
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Title = "导出到Excel";
			saveFileDialog.DefaultExt = "xlsx";
			saveFileDialog.FileName = "zt" + dti1.Value.ToString("yyyyMMdd") + ".xlsx";
			saveFileDialog.Filter = "Excel文件 (*.xlsx)|*.xlsx|Excel2003(*.xls)|*.xls";
			saveFileDialog.RestoreDirectory = true;
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				text = saveFileDialog.FileName;
				DataTable dataTable = new DataTable();
				dataTable = GetDgvToTable(dgv1);
				ExportExcel(dataTable, text);
				DialogResult num = MessageBox.Show("涨停原因导出Excel文件完毕！", " 导出Excel", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk);
				string text2 = text.Substring(0, text.LastIndexOf("\\"));
				text2 = text2 + "\\" + dti1.Value.ToString("yyyyMMdd") + "RD.xlsx";
				DataTable dataTable2 = new DataTable();
				dataTable2 = GetDgvToTable(dgv2);
				ExportExcel(dataTable2, text2);
				MessageBox.Show("热点导出Excel文件完毕！", " 导出Excel", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				if (num == DialogResult.Yes)
				{
					Process.Start(text);
				}
			}
			tsPrg1.Visible = false;
		}
		catch
		{
		}
	}

	private void btn4_Click(object sender, EventArgs e)
	{
		Environment.Exit(0);
	}

	private void zaban(string strDT)
	{
		string url = "http://flash-api.xuangubao.cn/api/market_indicator/line?fields=limit_up_broken_count,limit_up_broken_ratio" + strDT;
		string httpWebRequest = GetHttpWebRequest(url);
		if (httpWebRequest.Length >= 40)
		{
			zbClass.Root root = JsonConvert.DeserializeObject<zbClass.Root>(httpWebRequest);
			int index = root.data.Count - 1;
			lbl4.Text = "炸板：" + root.data[index].limit_up_broken_count;
		}
	}

	private void dpzdb(string strDT)
	{
		string url = "http://flash-api.xuangubao.cn/api/market_indicator/line?fields=rise_count,fall_count" + strDT;
		string httpWebRequest = GetHttpWebRequest(url);
		if (httpWebRequest.Length >= 40)
		{
			dpzdClass.Root root = JsonConvert.DeserializeObject<dpzdClass.Root>(httpWebRequest);
			int index = root.data.Count - 1;
			lbl2.Text = "上涨:" + root.data[index].rise_count + "  下跌:" + root.data[index].fall_count + "\r\n";
		}
	}

	private void ztdt(string strDT)
	{
		string url = "http://flash-api.xuangubao.cn/api/market_indicator/line?fields=limit_up_count,limit_down_count" + strDT;
		string httpWebRequest = GetHttpWebRequest(url);
		if (httpWebRequest.Length >= 45)
		{
			ztdtClass.Root root = JsonConvert.DeserializeObject<ztdtClass.Root>(httpWebRequest);
			int index = root.data.Count - 1;
			lbl3.Text = "涨停：" + root.data[index].limit_up_count + "   跌停：" + root.data[index].limit_down_count + "\r\n";
		}
	}

	public string ToWEy(string s)
	{
		string result = "";
		if (double.TryParse(s, out var result2))
		{
			result = Math.Round(result2 * 1E-12, 2).ToString("0.00");
		}
		return result;
	}

	private void lgt()
	{
		try
		{
			string summary = ZtApi.GetMarketSummary();
			if (summary != null)
			{
				((Control)(object)labelX1).Text = summary;
			}
		}
		catch
		{
		}
	}

	private void dgv1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
	{
		Rectangle bounds = new Rectangle(e.RowBounds.Location.X, e.RowBounds.Location.Y, dgv1.RowHeadersWidth - 4, e.RowBounds.Height);
		TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(), dgv1.RowHeadersDefaultCellStyle.Font, bounds, dgv1.RowHeadersDefaultCellStyle.ForeColor, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
	}

	private void dgv2_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
	{
		Rectangle bounds = new Rectangle(e.RowBounds.Location.X, e.RowBounds.Location.Y, dgv2.RowHeadersWidth - 4, e.RowBounds.Height);
		TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(), dgv2.RowHeadersDefaultCellStyle.Font, bounds, dgv2.RowHeadersDefaultCellStyle.ForeColor, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
	}

	private void dtp1_CloseUp(object sender, EventArgs e)
	{
		DateTime date = dti1.Value.Date;
		DateTime date2 = DateTime.Now.Date;
		if (DateTime.Compare(date, date2) > 0)
		{
			((Control)(object)dti1).Text = DateTime.Now.ToString("yyyy-MM-dd");
		}
		if (dti1.Value.DayOfWeek.ToString().Contains("Saturday"))
		{
			((Control)(object)dti1).Text = dti1.Value.AddDays(-1.0).ToString();
		}
		if (dti1.Value.DayOfWeek.ToString().Contains("Sunday"))
		{
			((Control)(object)dti1).Text = dti1.Value.AddDays(-2.0).ToString();
		}
	}

	private void Run(string url)
	{
		string souyie = GetSouyie(url);
		if (souyie != null && !(souyie.Substring(0, 1) != "{") && souyie.Length >= 120)
		{
			QDt = FPTable(souyie);
			dgv1.Rows.Clear();
			foreach (DataRow row in QDt.Rows)
			{
				dgv1.Rows.Add(row.ItemArray);
			}
			Application.DoEvents();
			rdbktj();
		}
		else
		{
			MessageBox.Show("没有数据，请稍后……。", " 简单复盘提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void jtjb(string dtp)
	{
		string url = "http://flash-api.xuangubao.cn/api/surge_stock/stocks?" + dtp + "normal=true&uplimit=true";
		JObject val = JObject.Parse(GetSouyie(url));
		if (!val["data"][(object)"items"].HasValues)
		{
			return;
		}
		foreach (JToken item in (IEnumerable<JToken>)val["data"][(object)"items"])
		{
			string text = ((object)item[(object)0]).ToString();
			string text2 = ((object)item[(object)11]).ToString();
			if (text2.Length == 2)
			{
				continue;
			}
			foreach (DataGridViewRow item2 in (IEnumerable)dgv1.Rows)
			{
				if (item2.Cells[0].Value.ToString().Equals(text.Substring(1, 6)))
				{
					item2.Cells[13].Value = text2.Replace("\"", "");
				}
			}
		}
	}

	private void btn5_Click(object sender, EventArgs e)
	{
		iniCon();
		method_1();
	}

	private void btn3_Click(object sender, EventArgs e)
	{
		Form3 form = new Form3();
		form.Owner = (Form)(object)this;
		form.ShowDialog();
	}

	private string GetSouyie(string url)
	{
		string ztJson = ZtApi.TryResolve(url);
		if (ztJson != null)
		{
			return ztJson;
		}
		HttpHelper httpHelper = new HttpHelper();
		HttpItem item = new HttpItem
		{
			URL = url,
			Method = "GET",
			Timeout = 100000,
			ReadWriteTimeout = 30000,
			IsToLower = false,
			Cookie = "",
			UserAgent = LocalUg,
			Accept = "text/html, application/xhtml+xml, */*",
			ContentType = "application/x-www-form-urlencoded",
			Referer = "http://xuangubao.cn/dingpan",
			Postdata = "",
			ResultType = ResultType.String
		};
		return httpHelper.GetHtml(item).Html;
	}

	public string GetApi(string StrUlr)
	{
		string lhbJson = LhbApi.TryResolve(StrUlr);
		if (lhbJson != null)
		{
			return lhbJson;
		}
		HttpHelper httpHelper = new HttpHelper();
		HttpItem item = new HttpItem
		{
			URL = StrUlr,
			Method = "GET",
			Timeout = 100000,
			ReadWriteTimeout = 30000,
			IsToLower = false,
			Cookie = "",
			UserAgent = "Opera/9.80 (Android 9.0.3; Linux; Opera Mobi/ADR-1210241554) Presto/2.11.355 Version/12.10",
			Accept = "text/html, application/xhtml+xml, */*",
			ContentType = "application/x-www-form-urlencoded;charset=UTF-8",
			Referer = "",
			Postdata = "",
			ResultType = ResultType.String
		};
		return httpHelper.GetHtml(item).Html;
	}

	private void button1_Click_1(object sender, EventArgs e)
	{
		if (((Control)(object)this).Text != "简单复盘")
		{
			return;
		}
		try
		{
			dgv3.Rows.Clear();
			string text = "&date=" + dti1.Value.ToString("yyyy-MM-dd");
			radioButton2.Checked = false;
			string text2 = "";
			text2 = ((Convert.ToDateTime(dti1.Value.ToString("yyyy-MM-dd")) == DateTime.Now.Date) ? "http://flash-api.xuangubao.cn/api/pool/detail?pool_name=limit_up_broken" : ("http://flash-api.xuangubao.cn/api/pool/detail?pool_name=limit_up_broken" + text));
			string souyie = GetSouyie(text2);
			if (souyie.Substring(0, 1) != "{" || souyie.Length < 120)
			{
				return;
			}
			zaBanClass.Root root = JsonConvert.DeserializeObject<zaBanClass.Root>(souyie);
			for (int i = 0; i < root.data.Count; i++)
			{
				dgv3.Rows.Add();
				dgv3.Rows[i].Cells[0].Value = root.data[i].symbol.ToString().Substring(0, 6);
				dgv3.Rows[i].Cells[1].Value = root.data[i].stock_chi_name;
				dgv3.Rows[i].Cells[2].Value = root.data[i].yesterday_limit_up_days;
				if (root.data[i].surge_reason.stock_reason != null)
				{
					dgv3.Rows[i].Cells[10].Value = root.data[i].surge_reason.related_plates[0].plate_name;
					dgv3.Rows[i].Cells[11].Value = root.data[i].surge_reason.stock_reason;
					dgv3.Rows[i].Cells[12].Value = root.data[i].surge_reason.related_plates[0].plate_reason;
					dgv3.Rows[i].Cells[7].Value = GetDateTime(root.data[i].first_limit_up.ToString());
					dgv3.Rows[i].Cells[8].Value = GetDateTime(root.data[i].last_break_limit_up.ToString());
				}
				dgv3.Rows[i].Cells[3].Value = root.data[i].price;
				dgv3.Rows[i].Cells[4].Value = GetPercentage(root.data[i].change_percent);
				dgv3.Rows[i].Cells[5].Value = GetPercentage(root.data[i].turnover_ratio);
				dgv3.Rows[i].Cells[6].Value = zEy(root.data[i].total_capital);
				dgv3.Rows[i].Cells[9].Value = root.data[i].break_limit_up_times;
			}
			if (checkBox4.Checked)
			{
				DelZbSt();
			}
		}
		catch
		{
			MessageBox.Show("出错了！", " ");
		}
	}

	private void button2_Click(object sender, EventArgs e)
	{
		if (((Control)(object)this).Text != "简单复盘")
		{
			return;
		}
		int rowCount = dgv4.RowCount;
		if (rowCount > 0)
		{
			for (int i = 0; i < rowCount; i++)
			{
				dgv4.Rows.Clear();
			}
		}
		string text = dti1.Value.ToString("yyyy-MM-dd");
		string strUlr = "https://apphis.longhuvip.com/w1/api/index.php?&a=GetYTFP_LHBDX&DeviceID=0000ffff-ffff-ff00ffffffff&VerSion=5.14.0.0&apiv=w31&c=FuPanLa&Date=" + text;
		string text2 = GetApi(strUlr).Trim();
		if (!(text2.Substring(0, 1) != "{") && text2.Length >= 120)
		{
			lhbdxClass.Root root = JsonConvert.DeserializeObject<lhbdxClass.Root>(text2);
			int num = 0;
			for (int j = 0; j < root.List.Count; j++)
			{
				dgv4.Rows.Add();
				dgv4.Rows[num].Cells[0].Value = root.List[j].BName;
				num++;
				dgv4.Rows.Add();
				int num2 = 0;
				num2 = num;
				dgv4.Rows[num].Cells[0].Style.ForeColor = Color.Red;
				int num3 = 0;
				double num4 = 0.0;
				for (int k = 0; k < root.List[j].Buy.Count; k++)
				{
					num3++;
					dgv4.Rows[num].Cells[num3].Value = root.List[j].Buy[k].Sto + root.List[j].Buy[k].StoN + "(" + Math.Round((double)root.List[j].Buy[k].Money * 0.0001, 0) + "万)";
					num4 += Math.Round((double)root.List[j].Buy[k].Money * 0.0001, 0);
					dgv4.Rows[num].Cells[num3].Style.ForeColor = Color.Red;
					if ((k + 1) % 4 == 0)
					{
						dgv4.Rows.Add();
						num++;
						num3 = 0;
					}
				}
				dgv4.Rows[num2].Cells[0].Value = "买入:" + (num4 * 0.0001).ToString("0.00") + "亿";
				dgv4.Rows.Add();
				num++;
				int num5 = 0;
				num5 = num;
				dgv4.Rows[num].Cells[0].Style.ForeColor = Color.Green;
				int num6 = 0;
				double num7 = 0.0;
				for (int l = 0; l < root.List[j].Sell.Count; l++)
				{
					num6++;
					dgv4.Rows[num].Cells[num6].Value = root.List[j].Sell[l].Sto + root.List[j].Sell[l].StoN + "(" + Math.Round(root.List[j].Sell[l].Money * 0.0001, 0) + "万)";
					num7 += Math.Round(root.List[j].Sell[l].Money * 0.0001, 0);
					dgv4.Rows[num].Cells[num6].Style.ForeColor = Color.Green;
					if ((l + 1) % 4 == 0)
					{
						dgv4.Rows.Add();
						num++;
						num6 = 0;
					}
				}
				dgv4.Rows[num5].Cells[0].Value = "卖出:" + (num7 * 0.0001).ToString("0.00") + "亿";
				num++;
			}
			bkhx();
		}
		else
		{
			MessageBox.Show("没有获取到数据！", " 简单复盘提示");
		}
	}

	private void bkhx()
	{
		int rowCount = dgv5.RowCount;
		if (rowCount > 0)
		{
			for (int i = 0; i < rowCount; i++)
			{
				dgv5.Rows.Clear();
			}
		}
		string text = dti1.Value.ToString("yyyy-MM-dd");
		string strUlr = "https://apphis.longhuvip.com/w1/api/index.php?Date=" + text + "&a=GetYTFP_BKHX&apiv=w21&c=FuPanLa&DeviceID=ffffffff-ffff-ffffffffffff&VerSion=5.14.0.0";
		string text2 = GetApi(strUlr).Trim();
		if (text2.Substring(0, 1) != "{" || text2.Length < 120)
		{
			MessageBox.Show("没有获取到数据！", " 简单复盘提示");
			return;
		}
		HxbkClass.Root root = JsonConvert.DeserializeObject<HxbkClass.Root>(text2);
		int num = 0;
		for (int j = 0; j < root.List.Count; j++)
		{
			dgv5.Rows.Add();
			dgv5.Rows[num].Cells[0].Value = root.List[j].ZSName + ":" + root.List[j].Count + "只";
			for (int k = 0; k < root.List[j].TD.Count; k++)
			{
				dgv5.Rows.Add();
				num++;
				dgv5.Rows[num].Cells[1].Value = root.List[j].TD[k].TDType + "板";
				for (int l = 0; l < root.List[j].TD[k].Stock.Count; l++)
				{
					dgv5.Rows[num].Cells[l + 2].Value = root.List[j].TD[k].Stock[l].StockID + "\r\n" + root.List[j].TD[k].Stock[l].StockName;
				}
			}
			num++;
		}
	}

	private void button3_Click(object sender, EventArgs e)
	{
		int rowCount = dgv5.RowCount;
		if (rowCount > 0)
		{
			for (int i = 0; i < rowCount; i++)
			{
				dgv5.Rows.Clear();
			}
		}
		string text = dti1.Value.ToString("yyyy-MM-dd");
		string strUlr = "https://his.kaipanla.com/w1/api/index.php?Date=" + text + "&a=GetYTFP_BKHX&apiv=w21&c=FuPanLa";
		string api = GetApi(strUlr);
		if (api.Length >= 100)
		{
			HxbkClass.Root root = JsonConvert.DeserializeObject<HxbkClass.Root>(api);
			int num = 0;
			for (int j = 0; j < root.List.Count; j++)
			{
				dgv5.Rows.Add();
				dgv5.Rows[num].Cells[0].Value = root.List[j].ZSName + ":" + root.List[j].Count + "只";
				for (int k = 0; k < root.List[j].TD.Count; k++)
				{
					dgv5.Rows.Add();
					num++;
					dgv5.Rows[num].Cells[1].Value = root.List[j].TD[k].TDType + "板";
					for (int l = 0; l < root.List[j].TD[k].Stock.Count; l++)
					{
						dgv5.Rows[num].Cells[l + 2].Value = root.List[j].TD[k].Stock[l].StockID + "\r\n" + root.List[j].TD[k].Stock[l].StockName;
					}
				}
				num++;
			}
		}
		else
		{
			MessageBox.Show("没有获取到数据！", " 简单复盘提示");
		}
	}

	private void dgv5_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = dgv5.CurrentRow.Index;
		int columnIndex = dgv5.CurrentCell.ColumnIndex;
		string text = dgv5.Rows[index].Cells[columnIndex].Value.ToString();
		if (text.Length >= 6)
		{
			string text2 = text.Substring(0, 6);
			switch (text2.Substring(0, 1))
			{
			case "0":
			case "3":
			case "6":
			{
				string code = text2;
				LD(code);
				break;
			}
			}
		}
	}

	private void dgv4_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = dgv4.CurrentRow.Index;
		int columnIndex = dgv4.CurrentCell.ColumnIndex;
		string text = dgv4.Rows[index].Cells[columnIndex].Value.ToString();
		if (text.Length >= 6)
		{
			string text2 = text.Substring(0, 6);
			switch (text2.Substring(0, 1))
			{
			case "0":
			case "3":
			case "6":
			{
				string code = text2;
				LD(code);
				break;
			}
			}
		}
	}

	private void dgv3_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = dgv3.CurrentRow.Index;
		string code = dgv3.Rows[index].Cells[0].Value.ToString();
		LD(code);
	}

	private void dgv3_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
	{
		Rectangle bounds = new Rectangle(e.RowBounds.Location.X, e.RowBounds.Location.Y, dgv3.RowHeadersWidth - 4, e.RowBounds.Height);
		TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(), dgv3.RowHeadersDefaultCellStyle.Font, bounds, dgv3.RowHeadersDefaultCellStyle.ForeColor, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
	}

	private void radioButton2_CheckedChanged(object sender, EventArgs e)
	{
		if (radioButton2.Checked)
		{
			DelZbSt();
		}
	}

	private void button3_Click_1(object sender, EventArgs e)
	{
		Form2 form = new Form2();
		form.Owner = (Form)(object)this;
		form.ShowDialog();
		form.PT();
	}

	private void dgv3_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		richTextBox2.Text = "";
		dgv3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		if (e.ColumnIndex >= 0 && e.RowIndex >= 0 && dgv3.Rows.Count > 0)
		{
			richTextBox2.Text = dgv3.Rows[e.RowIndex].Cells[0].Value.ToString() + "\u3000 " + dgv3.Rows[e.RowIndex].Cells[1].Value?.ToString() + "：\u3000" + dgv3.Rows[e.RowIndex].Cells[11].Value;
		}
	}

	public void THSJK()
	{
	}

	private void button4_Click(object sender, EventArgs e)
	{
		if (dgv1.Rows.Count == 0)
		{
			MessageBox.Show("没有数据，不能导出。", " 简单复盘提示");
			return;
		}
		string text = "";
		for (int i = 0; i < dgv1.Rows.Count; i++)
		{
			text = text + dgv1.Rows[i].Cells[0].Value.ToString() + dgv1.Rows[i].Cells[1].Value?.ToString() + "\r\n";
		}
		if (!(text == ""))
		{
			string text2 = dti1.Value.ToString("yyyyMMdd") + "zt.txt";
			if (File.Exists(AppDomain.CurrentDomain.BaseDirectory + text2))
			{
				ClearTxt(text2);
				SaveFile(text, text2, saOrAp: true);
			}
			else
			{
				SaveFile(text, text2, saOrAp: true);
			}
			MessageBox.Show("数据导出保存在程序目录下,导出完毕。", " 简单复盘提示");
		}
	}

	public void SaveFile(string str, string txtName, bool saOrAp)
	{
		StreamWriter streamWriter = new StreamWriter(AppDomain.CurrentDomain.BaseDirectory + txtName, saOrAp, Encoding.GetEncoding("GB2312"));
		streamWriter.WriteLine(str);
		streamWriter.Close();
	}

	public void ClearTxt(string txtName)
	{
		FileStream fileStream = File.Open(AppDomain.CurrentDomain.BaseDirectory + txtName, FileMode.OpenOrCreate, FileAccess.Write);
		fileStream.Seek(0L, SeekOrigin.Begin);
		fileStream.SetLength(0L);
		fileStream.Close();
	}

	private string GetRQ(string url)
	{
		string ztJson = ZtApi.TryResolve(url);
		if (ztJson != null)
		{
			return ztJson;
		}
		HttpHelper httpHelper = new HttpHelper();
		HttpItem item = new HttpItem
		{
			URL = url,
			Method = "GET",
			Timeout = 100000,
			ReadWriteTimeout = 30000,
			IsToLower = false,
			Cookie = "",
			UserAgent = "Mozilla/5.0 (Windows NT 6.1; WOW64; rv:18.0) Gecko/20100101 Firefox/18.0",
			Accept = "text/html, application/xhtml+xml, */*",
			ContentType = "text/html",
			Referer = "basic.10jqka.com.cn",
			Postdata = "",
			ResultType = ResultType.String
		};
		return httpHelper.GetHtml(item).Html;
	}

	private void button5_Click(object sender, EventArgs e)
	{
		Random random = new Random();
		idx = random.Next(1, 5);
		string url = "https://basic.10jqka.com.cn/api/stockph/popularity.php?code=" + idx switch
		{
			4 => "300750", 
			2 => "300033", 
			3 => "002594", 
			0 => "601728", 
			1 => "601127", 
			_ => "600519", 
		} + "&data_type=rank";
		string rQ = GetRQ(url);
		if (rQ.Substring(0, 1) != "{" || rQ.Length < 120)
		{
			return;
		}
		try
		{
			dgv6.Rows.Clear();
			rqClass.Root root = JsonConvert.DeserializeObject<rqClass.Root>(rQ);
			for (int i = 0; i < root.data.rank_list.Count; i++)
			{
				dgv6.Rows.Add();
				dgv6.Rows[i].Cells[0].Value = root.data.rank_list[i][0];
				dgv6.Rows[i].Cells[1].Value = root.data.rank_list[i][1];
				dgv6.Rows[i].Cells[2].Value = Convert.ToInt16(root.data.rank_list[i][2]);
				dgv6.Rows[i].Cells[3].Value = Convert.ToInt16(root.data.rank_list[i][3]);
				if (root.data.rank_list[i][4] != "-")
				{
					dgv6.Rows[i].Cells[4].Value = Convert.ToDouble(root.data.rank_list[i][4]);
					if (root.data.rank_list[i][4].Substring(0, 1) != "-")
					{
						dgv6.Rows[i].Cells[4].Style.ForeColor = Color.Red;
					}
					else
					{
						dgv6.Rows[i].Cells[4].Style.ForeColor = Color.Green;
					}
				}
				if (root.data.rank_list[i][5] != "-")
				{
					dgv6.Rows[i].Cells[5].Value = Convert.ToDouble(root.data.rank_list[i][5]);
				}
				if (root.data.rank_list[i][6] != "-")
				{
					dgv6.Rows[i].Cells[6].Value = zEy(Convert.ToDouble(root.data.rank_list[i][6]));
				}
			}
		}
		catch
		{
		}
	}

	private void dgv6_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = dgv6.CurrentRow.Index;
		string code = dgv6.Rows[index].Cells[0].Value.ToString();
		LD(code);
	}

	private void button6_Click(object sender, EventArgs e)
	{
		if (((Control)(object)this).Text != "简单复盘")
		{
			return;
		}
		string text = "";
		dgv7.Rows.Clear();
		string text2 = "&date=" + dti1.Value.ToString("yyyy-MM-dd");
		radioButton3.Checked = false;
		text = ((Convert.ToDateTime(dti1.Value.ToString("yyyy-MM-dd")) == DateTime.Now.Date) ? "http://flash-api.xuangubao.cn/api/pool/detail?pool_name=yesterday_limit_up" : ("http://flash-api.xuangubao.cn/api/pool/detail?pool_name=yesterday_limit_up" + text2));
		try
		{
			string souyie = GetSouyie(text);
			if (souyie.Substring(0, 1) != "{" || souyie.Length < 120)
			{
				return;
			}
			zrztcClass.Root root = JsonConvert.DeserializeObject<zrztcClass.Root>(souyie);
			for (int i = 0; i < root.data.Count; i++)
			{
				dgv7.Rows.Add();
				dgv7.Rows[i].Cells[0].Value = root.data[i].symbol.ToString().Substring(0, 6);
				dgv7.Rows[i].Cells[1].Value = root.data[i].stock_chi_name;
				dgv7.Rows[i].Cells[2].Value = root.data[i].yesterday_limit_up_days;
				dgv7.Rows[i].Cells[3].Value = root.data[i].price;
				double percentage = GetPercentage(root.data[i].change_percent);
				dgv7.Rows[i].Cells[4].Value = percentage;
				if (!(percentage < 0.0))
				{
					dgv7.Rows[i].DefaultCellStyle.BackColor = Color.Moccasin;
				}
				dgv7.Rows[i].Cells[5].Value = GetPercentage(root.data[i].turnover_ratio);
				dgv7.Rows[i].Cells[6].Value = zEy(root.data[i].non_restricted_capital);
				dgv7.Rows[i].Cells[7].Value = zEy(root.data[i].total_capital);
				dgv7.Rows[i].Cells[8].Value = GetDateTime(root.data[i].yesterday_first_limit_up.ToString());
				dgv7.Rows[i].Cells[9].Value = GetDateTime(root.data[i].yesterday_last_limit_up.ToString());
				if (root.data[i].surge_reason != null)
				{
					dgv7.Rows[i].Cells[10].Value = root.data[i].surge_reason.related_plates[0].plate_name;
					dgv7.Rows[i].Cells[11].Value = root.data[i].surge_reason.stock_reason;
				}
			}
		}
		catch
		{
		}
		if (!checkBox4.Checked)
		{
			return;
		}
		for (int j = 0; j < dgv7.Rows.Count; j++)
		{
			string text3 = dgv7.Rows[j].Cells[1].Value.ToString().Substring(0, 1);
			if (text3 == "S" || text3 == "*")
			{
				dgv7.Rows.Remove(dgv7.Rows[j]);
				j--;
			}
		}
	}

	private void dgv7_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = dgv7.CurrentRow.Index;
		string code = dgv7.Rows[index].Cells[0].Value.ToString();
		LD(code);
	}

	private void radioButton3_CheckedChanged(object sender, EventArgs e)
	{
		if (!radioButton3.Checked)
		{
			return;
		}
		for (int i = 0; i < dgv7.Rows.Count; i++)
		{
			string text = dgv7.Rows[i].Cells[1].Value.ToString().Substring(0, 1);
			if (text == "S" || text == "*")
			{
				dgv7.Rows.Remove(dgv7.Rows[i]);
				i--;
			}
		}
	}

	private void 进股吧ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			string text = dgv1.Rows[idx].Cells[0].Value.ToString();
			Process.Start("http://guba.eastmoney.com/list," + text + ".html");
		}
		catch
		{
		}
	}

	private void 同花顺F10ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			string text = dgv1.Rows[idx].Cells[0].Value.ToString();
			Process.Start("http://basic.10jqka.com.cn/" + text);
		}
		catch
		{
		}
	}

	private void dgv1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
	{
		if (e.RowIndex >= 0 && e.Button == MouseButtons.Right)
		{
			idx = dgv1.CurrentRow.Index;
		}
	}

	private void dgv1_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex >= 0 && e.ColumnIndex <= 1 && e.RowIndex >= 0 && dgv1.Rows.Count > 0)
		{
			panel4.Visible = true;
			string text = dgv1.Rows[e.RowIndex].Cells[0].Value.ToString();
			string text2 = "";
			text2 = ((text.Substring(0, 1) == "6") ? ("sh" + text) : ("sz" + text));
			if (e.ColumnIndex != 0)
			{
				string urlString = "http://image.sinajs.cn/newchart/min/n/" + text2 + ".gif";
				webBrowser1.Navigate(urlString);
			}
			else
			{
				string urlString2 = "http://image.sinajs.cn/newchart/daily/n/" + text2 + ".gif";
				webBrowser1.Navigate(urlString2);
			}
		}
	}

	private void dgv1_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
		panel4.Visible = false;
	}

	private void dgv3_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex >= 0 && e.ColumnIndex <= 1 && e.RowIndex >= 0 && dgv3.Rows.Count > 0)
		{
			panel5.Visible = true;
			string text = dgv3.Rows[e.RowIndex].Cells[0].Value.ToString();
			string text2 = "";
			text2 = ((!(text.Substring(0, 1) == "6")) ? ("sz" + text) : ("sh" + text));
			if (e.ColumnIndex != 0)
			{
				string urlString = "http://image.sinajs.cn/newchart/min/n/" + text2 + ".gif";
				webBrowser2.Navigate(urlString);
			}
			else
			{
				string urlString2 = "http://image.sinajs.cn/newchart/daily/n/" + text2 + ".gif";
				webBrowser2.Navigate(urlString2);
			}
		}
	}

	private void dgv3_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
		panel5.Visible = false;
	}

	private void dgv7_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex >= 0 && e.ColumnIndex <= 1 && e.RowIndex >= 0 && dgv7.Rows.Count > 0)
		{
			panel6.Visible = true;
			string text = dgv7.Rows[e.RowIndex].Cells[0].Value.ToString();
			string text2 = "";
			text2 = ((text.Substring(0, 1) == "6") ? ("sh" + text) : ("sz" + text));
			if (e.ColumnIndex != 0)
			{
				string urlString = "http://image.sinajs.cn/newchart/min/n/" + text2 + ".gif";
				webBrowser3.Navigate(urlString);
			}
			else
			{
				string urlString2 = "http://image.sinajs.cn/newchart/daily/n/" + text2 + ".gif";
				webBrowser3.Navigate(urlString2);
			}
		}
	}

	private void dgv7_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
		panel6.Visible = false;
	}

	private void button7_Click(object sender, EventArgs e)
	{
		dgv8.Rows.Clear();
		string text = "&date=" + dti1.Value.ToString("yyyy-MM-dd");
		radioButton5.Checked = false;
		string text2 = "";
		text2 = ((!(Convert.ToDateTime(dti1.Value.ToString("yyyy-MM-dd")) == DateTime.Now.Date)) ? ("http://flash-api.xuangubao.cn/api/pool/detail?pool_name=limit_down" + text) : "http://flash-api.xuangubao.cn/api/pool/detail?pool_name=limit_down");
		string souyie = GetSouyie(text2);
		if (souyie.Substring(0, 1) != "{" || souyie.Length < 120)
		{
			return;
		}
		try
		{
			dtClass.Root root = JsonConvert.DeserializeObject<dtClass.Root>(souyie);
			for (int i = 0; i < root.data.Count; i++)
			{
				dgv8.Rows.Add();
				dgv8.Rows[i].Cells[0].Value = root.data[i].symbol.ToString().Substring(0, 6);
				dgv8.Rows[i].Cells[1].Value = root.data[i].stock_chi_name;
				dgv8.Rows[i].Cells[2].Value = root.data[i].price;
				dgv8.Rows[i].Cells[3].Value = GetPercentage(root.data[i].change_percent);
				dgv8.Rows[i].Cells[4].Value = GetPercentage(root.data[i].turnover_ratio);
				dgv8.Rows[i].Cells[5].Value = zEy(root.data[i].non_restricted_capital);
				dgv8.Rows[i].Cells[6].Value = zEy(root.data[i].total_capital);
				dgv8.Rows[i].Cells[7].Value = root.data[i].break_limit_up_times;
				dgv8.Rows[i].Cells[8].Value = root.data[i].limit_down_days;
			}
		}
		catch
		{
		}
		if (!checkBox4.Checked)
		{
			return;
		}
		for (int j = 0; j < dgv8.Rows.Count; j++)
		{
			string text3 = dgv8.Rows[j].Cells[1].Value.ToString().Substring(0, 1);
			if (text3 == "S" || text3 == "*")
			{
				dgv8.Rows.Remove(dgv8.Rows[j]);
				j--;
			}
		}
	}

	private void radioButton5_CheckedChanged(object sender, EventArgs e)
	{
		if (!radioButton5.Checked)
		{
			return;
		}
		for (int i = 0; i < dgv8.Rows.Count; i++)
		{
			string text = dgv8.Rows[i].Cells[1].Value.ToString().Substring(0, 1);
			if (text == "S" || text == "*")
			{
				dgv8.Rows.Remove(dgv8.Rows[i]);
				i--;
			}
		}
	}

	private void dgv8_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = dgv8.CurrentRow.Index;
		string code = dgv8.Rows[index].Cells[0].Value.ToString();
		LD(code);
	}

	private void dgv8_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex >= 0 && e.ColumnIndex <= 1 && e.RowIndex >= 0 && dgv8.Rows.Count > 0)
		{
			panel7.Visible = true;
			string text = dgv8.Rows[e.RowIndex].Cells[0].Value.ToString();
			string text2 = "";
			text2 = ((text.Substring(0, 1) == "6") ? ("sh" + text) : ("sz" + text));
			if (e.ColumnIndex != 0)
			{
				string urlString = "http://image.sinajs.cn/newchart/min/n/" + text2 + ".gif";
				webBrowser4.Navigate(urlString);
			}
			else
			{
				string urlString2 = "http://image.sinajs.cn/newchart/daily/n/" + text2 + ".gif";
				webBrowser4.Navigate(urlString2);
			}
		}
	}

	private void dgv8_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
		panel7.Visible = false;
	}

	private void 龙虎榜ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		zqdmClass.dt = dti1.Value.ToString("yyyy-MM-dd");
		try
		{
			zqdmClass.code = dgv1.Rows[idx].Cells[0].Value.ToString();
			zqdmClass.name = dgv1.Rows[idx].Cells[1].Value.ToString();
			Form4 form = new Form4();
			form.Owner = (Form)(object)this;
			form.ShowDialog();
		}
		catch
		{
		}
	}

	private void button8_Click(object sender, EventArgs e)
	{
		if (dgv1.Rows.Count < 1)
		{
			return;
		}
		try
		{
			string text = reLHB();
			if (text.Length < 70)
			{
				return;
			}
			bjLHBClass.Root root = JsonConvert.DeserializeObject<bjLHBClass.Root>(text);
			if (root.data.all.date != dti1.Value.ToString("yyyy-MM-dd"))
			{
				return;
			}
			tsPrg1.Minimum = 0;
			tsPrg1.Maximum = root.data.all.list.Count;
			for (int i = 0; i < root.data.all.list.Count; i++)
			{
				string stockCode = root.data.all.list[i].stockCode;
				foreach (DataGridViewRow item in (IEnumerable)dgv1.Rows)
				{
					if (stockCode.Equals(item.Cells[0].Value))
					{
						item.Cells[3].Value = item.Cells[3].Value?.ToString() + "(龙)";
					}
				}
				Application.DoEvents();
				tsPrg1.PerformStep();
			}
			MessageBox.Show("标记龙虎榜完成！", " ");
			tsPrg1.Value = 0;
		}
		catch
		{
		}
	}

	private string reLHB()
	{
		string lhbJson = LhbApi.TryResolve("https://eq.10jqka.com.cn/lhbclient/data/method/indexData/?date=" + dti1.Value.ToString("yyyy-MM-dd"));
		if (lhbJson != null)
		{
			return lhbJson;
		}
		HttpHelper httpHelper = new HttpHelper();
		HttpItem item = new HttpItem
		{
			URL = "https://eq.10jqka.com.cn/lhbclient/data/method/indexData/",
			Method = "GET",
			Timeout = 5000,
			ReadWriteTimeout = 5000,
			IsToLower = false,
			Cookie = "",
			UserAgent = " Mozilla/5.0 (Linux; Android 7.0.2; VOG-AL00 Build/N2G48H; wv) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/68.0.3440.70 Mobile Safari/537.36 Hexin_Gphone/10.21.04 (Royal Flush) hxtheme/0 innerversion/G037.08.484.1.32 followPhoneSystemTheme/0 userid/-560051345 hxNewFont/1 isVip/0",
			Accept = "text/html, application/xhtml+xml, */*",
			ContentType = "application/json",
			Referer = " https://eq.10jqka.com.cn/lhbEnhanced/public/indexV2.html?gphonepredraw=true",
			Postdata = "",
			ResultType = ResultType.String
		};
		return httpHelper.GetHtml(item).Html;
	}

	private void dgv4_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void button9_Click(object sender, EventArgs e)
	{
		tsPrg1.Visible = true;
		if (dgv6.Rows.Count == 0)
		{
			MessageBox.Show("没有找到数据！", " 简单复盘提示");
			return;
		}
		string text = "";
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Title = "导出到Excel";
		saveFileDialog.DefaultExt = "xlsx";
		saveFileDialog.FileName = "人气" + dti1.Value.ToString("yyyyMMdd") + ".xlsx";
		saveFileDialog.Filter = "Excel文件 (*.xlsx)|*.xlsx|Excel2003(*.xls)|*.xls";
		if (saveFileDialog.ShowDialog() == DialogResult.OK)
		{
			text = saveFileDialog.FileName;
			DataTable dataTable = new DataTable();
			dataTable = GetDgvToTable(dgv6);
			ExportExcel(dataTable, text);
			if (MessageBox.Show("导出Excel文件完毕！ 是否要打开EXCEL文件？", " 导出Excel", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
			{
				Process.Start(text);
			}
		}
		tsPrg1.Visible = false;
	}

	private void dgv6_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex >= 0 && e.ColumnIndex <= 1 && e.RowIndex >= 0 && dgv6.Rows.Count > 0)
		{
			panel8.Visible = true;
			string text = dgv6.Rows[e.RowIndex].Cells[0].Value.ToString();
			string text2 = "";
			text2 = ((text.Substring(0, 1) == "6") ? ("sh" + text) : ("sz" + text));
			if (e.ColumnIndex != 0)
			{
				string urlString = "http://image.sinajs.cn/newchart/min/n/" + text2 + ".gif";
				webBrowser5.Navigate(urlString);
			}
			else
			{
				string urlString2 = "http://image.sinajs.cn/newchart/daily/n/" + text2 + ".gif";
				webBrowser5.Navigate(urlString2);
			}
		}
	}

	private void dgv6_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
		panel8.Visible = false;
	}

	public DataSet getData()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Excel(*.xlsx)|*.xlsx|Excel(*.xls)|*.xls";
		openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
		openFileDialog.Multiselect = false;
		if (openFileDialog.ShowDialog() != DialogResult.Cancel)
		{
			string fileName = openFileDialog.FileName;
			OleDbConnection oleDbConnection = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Extended Properties=Excel 8.0;data source=" + fileName);
			oleDbConnection.Open();
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(" SELECT * FROM [Sheet1$]", oleDbConnection);
			DataSet dataSet = new DataSet();
			oleDbDataAdapter.Fill(dataSet);
			oleDbConnection.Close();
			return dataSet;
		}
		return null;
	}

	private void button10_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "CSV files (*.csv)|*.csv";
		openFileDialog.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
		openFileDialog.Multiselect = false;
		openFileDialog.Title = "导入复盘";
		if (openFileDialog.ShowDialog() == DialogResult.OK)
		{
			new DataTable();
			DataTable dataTable = readCSV(openFileDialog.FileName);
			dgv1.Rows.Clear();
			foreach (DataRow row in dataTable.Rows)
			{
				dgv1.Rows.Add(row.ItemArray);
			}
		}
		dgv1.RowsDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
	}

	private void button11_Click(object sender, EventArgs e)
	{
		if (dgv1.Rows.Count != 0)
		{
			ExportDgvToCSV();
		}
		else
		{
			MessageBox.Show("没有数据可导出!", " 简单复盘提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void ExportDgvToCSV()
	{
		_003C_003Ec__DisplayClass119_0 CS_0024_003C_003E8__locals0 = new _003C_003Ec__DisplayClass119_0();
		CS_0024_003C_003E8__locals0._003C_003E4__this = this;
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = "CSV files (*.csv)|*.csv";
		saveFileDialog.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
		saveFileDialog.FilterIndex = 0;
		saveFileDialog.RestoreDirectory = true;
		saveFileDialog.CreatePrompt = true;
		saveFileDialog.FileName = "zt" + dti1.Value.ToString("yyyyMMdd") + ".csv";
		saveFileDialog.Title = "导出";
		if (saveFileDialog.ShowDialog() == DialogResult.OK)
		{
			tsPrg1.Visible = true;
			tsPrg1.Minimum = 0;
			tsPrg1.Maximum = dgv1.Rows.Count;
			Stream stream = saveFileDialog.OpenFile();
			StreamWriter streamWriter = new StreamWriter(stream, Encoding.GetEncoding("GB2312"));
			string text = "";
			try
			{
				for (int i = 0; i < dgv1.ColumnCount; i++)
				{
					if (i > 0)
					{
						text += ",";
					}
					text += dgv1.Columns[i].HeaderText;
				}
				text.Remove(text.Length - 1);
				streamWriter.WriteLine(text);
				text = "";
				CS_0024_003C_003E8__locals0.j = 0;
				while (CS_0024_003C_003E8__locals0.j < dgv1.Rows.Count)
				{
					text = "";
					((Control)this).Invoke((Delegate)(Action)delegate
					{
						CS_0024_003C_003E8__locals0._003C_003E4__this.tsPrg1.Value = CS_0024_003C_003E8__locals0.j;
					});
					int count = dgv1.Columns.Count;
					for (int j = 0; j < count; j++)
					{
						if (j > 0 && j < count)
						{
							text += ",";
						}
						if (dgv1.Rows[CS_0024_003C_003E8__locals0.j].Cells[j].Value == null)
						{
							text = text ?? "";
							continue;
						}
						string text2 = dgv1.Rows[CS_0024_003C_003E8__locals0.j].Cells[j].Value.ToString().Trim();
						text += text2;
					}
					streamWriter.WriteLine(text);
					CS_0024_003C_003E8__locals0.j++;
				}
				streamWriter.Flush();
				streamWriter.Close();
				stream.Close();
				MessageBox.Show("数据被导出到：" + saveFileDialog.FileName.ToString(), " 导出完毕", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, " 导出错误", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
		}
		tsPrg1.Visible = false;
	}

	private static DataTable readCSV(string fileName)
	{
		DataTable dataTable = new DataTable();
		try
		{
			FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
			StreamReader streamReader = new StreamReader(fileStream, Encoding.Default);
			string text = "";
			int num = 0;
			bool flag = true;
			while ((text = streamReader.ReadLine()) != null)
			{
				string[] array = text.Split(',');
				if (!flag)
				{
					int num2 = 0;
					DataRow dataRow = dataTable.NewRow();
					for (int i = 0; i < num; i++)
					{
						if (!(array[i] != ""))
						{
							num2++;
						}
						else
						{
							dataRow[i] = array[i];
						}
					}
					if (num2 < 6)
					{
						dataTable.Rows.Add(dataRow);
					}
				}
				else
				{
					flag = false;
					num = array.Length;
					for (int j = 0; j < num; j++)
					{
						DataColumn column = new DataColumn(array[j]);
						dataTable.Columns.Add(column);
					}
				}
			}
			streamReader.Close();
			fileStream.Close();
			return dataTable;
		}
		catch
		{
			return dataTable = null;
		}
	}

	private void button12_Click(object sender, EventArgs e)
	{
		rtxt1.Text = "";
		List<int> list = new List<int>();
		List<string> list2 = new List<string>();
		for (int j = 0; j < dgv1.Rows.Count; j++)
		{
			list2.Add(dgv1.Rows[j].Cells[10].Value.ToString());
		}
		for (int k = 0; k < list2.Count; k++)
		{
			list.Add(Convert.ToDateTime(list2[k]).Hour);
		}
		foreach (IGrouping<int, int> item in from i in list
			group i by i)
		{
			RichTextBox richTextBox = rtxt1;
			richTextBox.Text = richTextBox.Text + item.Key + "点" + item.Count() + "只涨停\n";
		}
	}

	private void button13_Click(object sender, EventArgs e)
	{
		richTextBox2.Text = "";
		List<int> list = new List<int>();
		List<string> list2 = new List<string>();
		for (int j = 0; j < dgv3.Rows.Count; j++)
		{
			if (dgv3.Rows[j].Cells[7].Value != null)
			{
				list2.Add(dgv3.Rows[j].Cells[7].Value.ToString());
			}
		}
		for (int k = 0; k < list2.Count; k++)
		{
			list.Add(Convert.ToDateTime(list2[k]).Hour);
		}
		foreach (IGrouping<int, int> item in from i in list
			group i by i)
		{
			RichTextBox richTextBox = richTextBox2;
			richTextBox.Text = richTextBox.Text + item.Key + "点" + item.Count() + "只涨停后炸板\n";
		}
	}

	private void buttonX1_Click(object sender, EventArgs e)
	{
		DataTable dataSource = BindDataSource();
		sGC1.PrimaryGrid.ClearAll();
		sGC1.PrimaryGrid.DataSource = dataSource;
		sGC1.PrimaryGrid.SetGroup(sGC1.PrimaryGrid.Columns["涨停家数"], (SortDirection)2);
	}

	private DataTable BindDataSource()
	{
		string text = dti1.Value.ToString("yyyyMMdd");
		string webUrl = "https://data.10jqka.com.cn/dataapi/limit_up/block_top?filter=HS,GEM2STAR&date=" + text;
		string reHost = "https://data.10jqka.com.cn/datacenterph/limitup/limtupInfo.html";
		string webData = GetWebData(webUrl, reHost);
		DataTable dataTable = new DataTable();
		if (webData.Substring(0, 1) == "{" || webData.Length > 120)
		{
			fkClass1.Root root = JsonConvert.DeserializeObject<fkClass1.Root>(webData);
			dataTable.Columns.Add(new DataColumn("代码", typeof(string)));
			dataTable.Columns.Add(new DataColumn("股票名称", typeof(string)));
			dataTable.Columns.Add(new DataColumn("涨幅", typeof(string)));
			dataTable.Columns.Add(new DataColumn("最新", typeof(string)));
			dataTable.Columns.Add(new DataColumn("几天几板", typeof(string)));
			dataTable.Columns.Add(new DataColumn("首封时间", typeof(string)));
			dataTable.Columns.Add(new DataColumn("最后封板", typeof(string)));
			dataTable.Columns.Add(new DataColumn("涨停原因", typeof(string)));
			dataTable.Columns.Add(new DataColumn("涨停分析", typeof(string)));
			dataTable.Columns.Add(new DataColumn("涨停家数", typeof(string)));
			for (int i = 0; i < root.data.Count; i++)
			{
				string text2 = root.data[i].name + "， 连板高度：" + root.data[i].high + ", 上榜天数：" + root.data[i].days;
				string text3 = root.data[i].limit_up_num.ToString().PadLeft(2, '0');
				for (int j = 0; j < root.data[i].stock_list.Count; j++)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["代码"] = root.data[i].stock_list[j].code;
					dataRow["股票名称"] = root.data[i].stock_list[j].name;
					dataRow["涨幅"] = root.data[i].stock_list[j].change_rate.ToString("F2") + "%";
					dataRow["最新"] = root.data[i].stock_list[j].latest;
					dataRow["几天几板"] = root.data[i].stock_list[j].high;
					dataRow["首封时间"] = GetDateTime(root.data[i].stock_list[j].first_limit_up_time).ToString("HH:mm:ss");
					dataRow["最后封板"] = GetDateTime(root.data[i].stock_list[j].last_limit_up_time).ToString("HH:mm:ss");
					dataRow["涨停原因"] = root.data[i].stock_list[j].reason_type;
					dataRow["涨停分析"] = root.data[i].stock_list[j].reason_info;
					dataRow["涨停家数"] = text3 + "只" + text2;
					dataTable.Rows.Add(dataRow);
				}
			}
		}
		return dataTable;
	}

	private DataTable InitDt()
	{
		string text = dti1.Value.ToString("yyyyMMdd");
		string webUrl = "https://data.10jqka.com.cn/dataapi/limit_up/block_top?filter=HS,GEM2STAR&date=" + text;
		string reHost = "https://data.10jqka.com.cn/datacenterph/limitup/limtupInfo.html";
		fkClass1.Root root = JsonConvert.DeserializeObject<fkClass1.Root>(GetWebData(webUrl, reHost));
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("代码", typeof(string)));
		dataTable.Columns.Add(new DataColumn("股票名称", typeof(string)));
		dataTable.Columns.Add(new DataColumn("涨幅", typeof(string)));
		dataTable.Columns.Add(new DataColumn("最新", typeof(string)));
		dataTable.Columns.Add(new DataColumn("几天几板", typeof(string)));
		dataTable.Columns.Add(new DataColumn("首封时间", typeof(string)));
		dataTable.Columns.Add(new DataColumn("最后封板", typeof(string)));
		dataTable.Columns.Add(new DataColumn("涨停原因", typeof(string)));
		dataTable.Columns.Add(new DataColumn("涨停分析", typeof(string)));
		dataTable.Columns.Add(new DataColumn("涨停家数", typeof(string)));
		for (int i = 0; i < root.data.Count; i++)
		{
			string text2 = root.data[i].name + "， 连板高度：" + root.data[i].high + ", 上榜天数：" + root.data[i].days;
			string text3 = root.data[i].limit_up_num.ToString().PadLeft(2, '0');
			for (int j = 0; j < root.data[i].stock_list.Count; j++)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["代码"] = root.data[i].stock_list[j].code;
				dataRow["股票名称"] = root.data[i].stock_list[j].name;
				dataRow["涨幅"] = root.data[i].stock_list[j].change_rate.ToString("F2") + "%";
				dataRow["最新"] = root.data[i].stock_list[j].latest;
				dataRow["几天几板"] = root.data[i].stock_list[j].high;
				dataRow["首封时间"] = GetDateTime(root.data[i].stock_list[j].first_limit_up_time).ToString("HH:mm:ss");
				dataRow["最后封板"] = GetDateTime(root.data[i].stock_list[j].last_limit_up_time).ToString("HH:mm:ss");
				dataRow["涨停原因"] = root.data[i].stock_list[j].reason_type;
				dataRow["涨停分析"] = root.data[i].stock_list[j].reason_info;
				dataRow["涨停家数"] = text3 + "只" + text2;
				dataTable.Rows.Add(dataRow);
			}
		}
		return dataTable;
	}

	private string GetWebData(string webUrl, string reHost)
	{
		HttpHelper httpHelper = new HttpHelper();
		HttpItem item = new HttpItem
		{
			URL = webUrl,
			Method = "GET",
			Timeout = 100000,
			ReadWriteTimeout = 30000,
			IsToLower = false,
			Cookie = "",
			UserAgent = "Mozilla/5.0 (Windows NT 6.1; WOW64; rv:18.0) Gecko/20100101 Firefox/18.0",
			Accept = "text/html, application/xhtml+xml, */*",
			ContentType = "text/json",
			Referer = reHost,
			Postdata = "",
			ResultType = ResultType.String,
			ProtocolVersion = HttpVersion.Version11
		};
		return httpHelper.GetHtml(item).Html;
	}

	private void sGC1_CellClick(object sender, GridCellClickEventArgs e)
	{
		SelectedElementCollection selectedRows = sGC1.PrimaryGrid.GetSelectedRows();
		if (((CustomCollection<GridElement>)(object)selectedRows).Count > 0)
		{
			GridElement obj = ((CustomCollection<GridElement>)(object)selectedRows)[0];
			GridRow val = (GridRow)(object)((obj is GridRow) ? obj : null);
			if (((object)val.Cells).GetType() == ((object)val.Cells).GetType())
			{
				((Control)(object)richTextBoxEx1).Text = ((CustomCollection<GridCell>)(object)val.Cells)[0].Value.ToString() + " " + ((CustomCollection<GridCell>)(object)val.Cells)[1].Value.ToString() + " " + ((CustomCollection<GridCell>)(object)val.Cells)[7].Value.ToString() + "\n" + ((CustomCollection<GridCell>)(object)val.Cells)[8].Value.ToString();
			}
		}
	}

	private void LBTT()
	{
		try
		{
			string text = dti1.Value.ToString("yyyyMMdd");
			string webUrl = "https://data.10jqka.com.cn/dataapi/limit_up/continuous_limit_up?filter=HS,GEM2STAR&date=" + text;
			string reHost = "https://data.10jqka.com.cn/datacenterph/limitup/limtupInfo.html";
			TtClass.Root root = JsonConvert.DeserializeObject<TtClass.Root>(GetWebData(webUrl, reHost));
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add(new DataColumn("代码", typeof(string)));
			dataTable.Columns.Add(new DataColumn("股票名称", typeof(string)));
			dataTable.Columns.Add(new DataColumn("连板", typeof(string)));
			for (int i = 0; i < root.data.Count; i++)
			{
				for (int j = 0; j < root.data[i].code_list.Count; j++)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["代码"] = root.data[i].code_list[j].code;
					dataRow["股票名称"] = root.data[i].code_list[j].name;
					dataRow["涨幅"] = root.data[i].code_list[j].continue_num;
				}
			}
		}
		catch
		{
		}
	}

	private void ZTXX()
	{
		try
		{
			// 表头涨跌停家数改为与下方列表同口径（涨停含 ST、跌停当日用跌幅榜核算），避免与表格条数不一致
			lbl5.Text = ZtApi.GetStatText(dti1.Value);
		}
		catch
		{
		}
	}

	private void buttonX2_Click(object sender, EventArgs e)
	{
		try
		{
			string text = dti1.Value.ToString("yyyyMMdd");
			string webUrl = "https://data.10jqka.com.cn/dataapi/limit_up/limit_up_pool?page=1&limit=15&field=199112,10,9001,330323,330324,330325,9002,330329,133971,133970,1968584,3475914,9003,9004&filter=HS,GEM2STAR,ST&order_field=330324&order_type=0&date=" + text;
			string reHost = "https://data.10jqka.com.cn/datacenterph/limitup/limtupInfo.html";
			string text2 = "";
			string webData = GetWebData(webUrl, reHost);
			if (webData.Length >= 450)
			{
				text2 = JsonConvert.DeserializeObject<zzttClass1.Root>(webData).data.page.total.ToString();
				webUrl = "https://data.10jqka.com.cn/dataapi/limit_up/limit_up_pool?page=1&limit=" + text2 + "&field=199112,10,9001,330323,330324,330325,9002,330329,133971,133970,1968584,3475914,9003,9004&filter=HS,GEM2STAR,ST&order_field=330324&order_type=0&date=" + text;
				text2 = GetWebData(webUrl, reHost);
				zzttClass1.Root root = JsonConvert.DeserializeObject<zzttClass1.Root>(text2);
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add(new DataColumn("时间", typeof(string)));
				dataTable.Columns.Add(new DataColumn("涨停板", typeof(string)));
				dataTable.Columns.Add(new DataColumn("封板率", typeof(string)));
				dataTable.Columns.Add(new DataColumn("炸板", typeof(string)));
				dataTable.Columns.Add(new DataColumn("跌停板", typeof(string)));
				dataTable.Columns.Add(new DataColumn("跌封率", typeof(string)));
				dataTable.Columns.Add(new DataColumn("翘板", typeof(string)));
				DataRow dataRow = dataTable.NewRow();
				dataRow["时间"] = "今日";
				dataRow["涨停板"] = root.data.limit_up_count.today.num.ToString();
				dataRow["封板率"] = GetPercentage(root.data.limit_up_count.today.rate).ToString("F0") + "%";
				dataRow["炸板"] = root.data.limit_up_count.today.open_num;
				dataRow["跌停板"] = root.data.limit_down_count.today.num;
				dataRow["跌封率"] = GetPercentage(Convert.ToDouble(root.data.limit_down_count.today.rate)).ToString("F0") + "%";
				dataRow["翘板"] = root.data.limit_down_count.today.open_num;
				dataTable.Rows.Add(dataRow);
				dataRow = dataTable.NewRow();
				dataRow["时间"] = "昨日";
				dataRow["涨停板"] = root.data.limit_up_count.yesterday.num.ToString();
				dataRow["封板率"] = GetPercentage(root.data.limit_up_count.yesterday.rate).ToString("F0") + "%";
				dataRow["炸板"] = root.data.limit_up_count.yesterday.open_num;
				dataRow["跌停板"] = root.data.limit_down_count.yesterday.num;
				dataRow["跌封率"] = GetPercentage(Convert.ToDouble(root.data.limit_down_count.yesterday.rate)).ToString("F0") + "%";
				dataRow["翘板"] = root.data.limit_down_count.yesterday.open_num;
				dataTable.Rows.Add(dataRow);
				((DataGridView)(object)dGVX2).DataSource = dataTable;
				DataTable dataTable2 = new DataTable();
				dataTable2.Columns.Add(new DataColumn("代码", typeof(string)));
				dataTable2.Columns.Add(new DataColumn("股票名称", typeof(string)));
				dataTable2.Columns.Add(new DataColumn("涨幅", typeof(double)));
				dataTable2.Columns.Add(new DataColumn("最新", typeof(double)));
				dataTable2.Columns.Add(new DataColumn("涨停原因", typeof(string)));
				dataTable2.Columns.Add(new DataColumn("首封时间", typeof(string)));
				dataTable2.Columns.Add(new DataColumn("最后封板", typeof(string)));
				dataTable2.Columns.Add(new DataColumn("涨停形态", typeof(string)));
				dataTable2.Columns.Add(new DataColumn("开板", typeof(string)));
				dataTable2.Columns.Add(new DataColumn("几天几板", typeof(string)));
				dataTable2.Columns.Add(new DataColumn("封单额 万", typeof(double)));
				dataTable2.Columns.Add(new DataColumn("换手率", typeof(string)));
				dataTable2.Columns.Add(new DataColumn("流通值 亿", typeof(double)));
				dataTable2.Columns.Add(new DataColumn("连板", typeof(int)));
				for (int i = 0; i < root.data.info.Count; i++)
				{
					DataRow dataRow2 = dataTable2.NewRow();
					dataRow2["代码"] = root.data.info[i].code;
					dataRow2["股票名称"] = root.data.info[i].name;
					dataRow2["涨幅"] = root.data.info[i].change_rate.ToString("F2");
					dataRow2["最新"] = root.data.info[i].latest;
					dataRow2["涨停原因"] = root.data.info[i].reason_type;
					dataRow2["首封时间"] = GetDateTime(root.data.info[i].first_limit_up_time).ToString("HH:mm:ss");
					dataRow2["最后封板"] = GetDateTime(root.data.info[i].last_limit_up_time).ToString("HH:mm:ss");
					dataRow2["涨停形态"] = root.data.info[i].limit_up_type;
					dataRow2["开板"] = root.data.info[i].open_num;
					dataRow2["几天几板"] = root.data.info[i].high_days;
					dataRow2["封单额 万"] = zWy(root.data.info[i].order_amount);
					dataRow2["换手率"] = root.data.info[i].turnover_rate.ToString() + "%";
					dataRow2["流通值 亿"] = zEy(Convert.ToDouble(root.data.info[i].currency_value));
					dataTable2.Rows.Add(dataRow2);
				}
				ztTU();
				Application.DoEvents();
				DataTable dataTable3 = lbtt(text);
				((DataGridView)(object)dGVX1).DataSource = dataTable2;
				{
					foreach (DataRow row in dataTable3.Rows)
					{
						foreach (DataGridViewRow item in (IEnumerable)((DataGridView)(object)dGVX1).Rows)
						{
							if (row.ItemArray[0].Equals(item.Cells[0].Value))
							{
								item.Cells[13].Value = row.ItemArray[1];
							}
						}
					}
					return;
				}
			}
			MessageBox.Show("不是开盘时间，无法获取数据！", " 简单复盘提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		catch
		{
			MessageBox.Show("数据有错误！", " 错误信息", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void ztTU()
	{
		string text = dti1.Value.ToString("yyyyMMdd");
		string webUrl = "http://hqstats.10jqka.com.cn/?market=USHA_USZA&datatype=zhangfustats_detail&date=" + text + "&callback=zhangfustats";
		string reHost = "http://zx.10jqka.com.cn/limithotspot/public/html/";
		string webData = GetWebData(webUrl, reHost);
		List<string> list = zzStr(webData);
		List<string> xValue = new List<string>
		{
			"涨停", "≥7%", "5～7%", "3～5%", "0～3%", "0", "-0～3%", "-3～5%", "-5～7%", "≥-7%",
			"跌停"
		};
		chart1.Series[0].Color = Color.Lime;
		chart1.Series[0].Points.DataBindXY(xValue, list);
		chart1.Series[0].IsVisibleInLegend = false;
		for (int i = 0; i < 6; i++)
		{
			chart1.Series[0].Points[i].Color = Color.Red;
		}
	}

	private List<string> zzStr(string str)
	{
		string[] array = Regex.Replace(str, "[^\\d.\\d]", ",").Split(new string[1] { "," }, StringSplitOptions.None);
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text != "")
			{
				list.Add(text);
			}
		}
		list2.Add(list[0]);
		list2.Add((Convert.ToInt32(list[1]) + Convert.ToInt32(list[1])).ToString());
		list2.Add((Convert.ToInt32(list[3]) + Convert.ToInt32(list[4])).ToString());
		list2.Add((Convert.ToInt32(list[5]) + Convert.ToInt32(list[6])).ToString());
		list2.Add((Convert.ToInt32(list[7]) + Convert.ToInt32(list[8]) + Convert.ToInt32(list[9])).ToString());
		list2.Add(list[10]);
		list2.Add((Convert.ToInt32(list[11]) + Convert.ToInt32(list[12]) + Convert.ToInt32(list[13])).ToString());
		list2.Add((Convert.ToInt32(list[14]) + Convert.ToInt32(list[15])).ToString());
		list2.Add((Convert.ToInt32(list[16]) + Convert.ToInt32(list[17])).ToString());
		list2.Add((Convert.ToInt32(list[18]) + Convert.ToInt32(list[19])).ToString());
		list2.Add(list[20]);
		return list2;
	}

	private DataTable lbtt(string datm)
	{
		string webUrl = "https://data.10jqka.com.cn/dataapi/limit_up/continuous_limit_up?filter=HS,GEM2STAR&date=" + datm;
		string reHost = "http://zx.10jqka.com.cn/limithotspot/public/html/";
		string webData = GetWebData(webUrl, reHost);
		DataTable dataTable = new DataTable
		{
			Columns = 
			{
				new DataColumn("代码", typeof(string)),
				new DataColumn("连板", typeof(int))
			}
		};
		lbClass.Root root = JsonConvert.DeserializeObject<lbClass.Root>(webData);
		for (int i = 0; i < root.data.Count; i++)
		{
			for (int j = 0; j < root.data[i].code_list.Count; j++)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["代码"] = root.data[i].code_list[j].code;
				dataRow["连板"] = root.data[i].code_list[j].continue_num;
				dataTable.Rows.Add(dataRow);
			}
		}
		return dataTable;
	}

	private void dGVX1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
	{
		Rectangle bounds = new Rectangle(e.RowBounds.Location.X, e.RowBounds.Location.Y, ((DataGridView)(object)dGVX1).RowHeadersWidth - 4, e.RowBounds.Height);
		TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(), ((DataGridView)(object)dGVX1).RowHeadersDefaultCellStyle.Font, bounds, ((DataGridView)(object)dGVX1).RowHeadersDefaultCellStyle.ForeColor, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
	}

	private void dgv7_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
	{
		Rectangle bounds = new Rectangle(e.RowBounds.Location.X, e.RowBounds.Location.Y, dgv7.RowHeadersWidth - 4, e.RowBounds.Height);
		TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(), dgv7.RowHeadersDefaultCellStyle.Font, bounds, dgv7.RowHeadersDefaultCellStyle.ForeColor, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
	}

	private void dgv8_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
	{
		Rectangle bounds = new Rectangle(e.RowBounds.Location.X, e.RowBounds.Location.Y, dgv8.RowHeadersWidth - 4, e.RowBounds.Height);
		TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(), dgv8.RowHeadersDefaultCellStyle.Font, bounds, dgv8.RowHeadersDefaultCellStyle.ForeColor, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
	}

	private void sGC1_CellMouseMove(object sender, GridCellMouseEventArgs e)
	{
	}

	private void sGC1_CellMouseEnter(object sender, GridCellEventArgs e)
	{
		if (e.GridCell.ColumnIndex >= 0 && e.GridCell.ColumnIndex <= 1 && e.GridCell.RowIndex >= 0 && ((CustomCollection<GridElement>)(object)((GridContainer)sGC1.PrimaryGrid).Rows).Count > 0)
		{
			string text = ((CustomCollection<GridCell>)(object)e.GridCell.GridRow.Cells)[0].Value.ToString();
			string text2 = "";
			((Control)(object)panelEx1).Visible = true;
			text2 = ((!(text.Substring(0, 1) == "6")) ? ("sz" + text) : ("sh" + text));
			if (e.GridCell.ColumnIndex == 0)
			{
				string urlString = "http://image.sinajs.cn/newchart/daily/n/" + text2 + ".gif";
				webBrowser6.Navigate(urlString);
			}
			else if (e.GridCell.ColumnIndex == 1)
			{
				string urlString2 = "http://image.sinajs.cn/newchart/min/n/" + text2 + ".gif";
				webBrowser6.Navigate(urlString2);
			}
		}
	}

	private void sGC1_CellMouseLeave(object sender, GridCellEventArgs e)
	{
		((Control)(object)panelEx1).Visible = false;
	}

	private void buttonX3_Click(object sender, EventArgs e)
	{
		BindDataSource();
		fkTj(BindDataSource());
	}

	private void fkTj(DataTable data)
	{
		List<string> list = new List<string>();
		foreach (DataRow row in data.Rows)
		{
			list.Add(row.ItemArray[1].ToString());
		}
		List<IGrouping<string, string>> list2 = (from n in list
			group n by n into newlst
			orderby newlst.Count() descending
			select newlst).ToList();
		((Control)(object)richTextBoxEx2).Text = "";
		foreach (IGrouping<string, string> item in list2)
		{
			RichTextBoxEx val = richTextBoxEx2;
			((Control)(object)val).Text = ((Control)(object)val).Text + item.Key.ToString() + " " + item.Count() + "个概念\n";
		}
	}

	private void dGVX1_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex >= 0 && e.ColumnIndex <= 1 && e.RowIndex >= 0 && ((DataGridView)(object)dGVX1).Rows.Count > 0)
		{
			panel9.Visible = true;
			string text = ((DataGridView)(object)dGVX1).Rows[e.RowIndex].Cells[0].Value.ToString();
			string text2 = "";
			text2 = ((!(text.Substring(0, 1) == "6")) ? ("sz" + text) : ("sh" + text));
			if (e.ColumnIndex == 0)
			{
				string urlString = "http://image.sinajs.cn/newchart/daily/n/" + text2 + ".gif";
				webBrowser7.Navigate(urlString);
			}
			else
			{
				string urlString2 = "http://image.sinajs.cn/newchart/min/n/" + text2 + ".gif";
				webBrowser7.Navigate(urlString2);
			}
		}
	}

	private void dGVX1_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
		panel9.Visible = false;
	}

	public DataTable GetDgvToTable(DataGridView dgv)
	{
		DataTable dataTable = new DataTable();
		for (int i = 0; i < dgv.Columns.Count; i++)
		{
			dataTable.Columns.Add(dgv.Columns[i].HeaderText.ToString());
		}
		for (int j = 0; j < dgv.Rows.Count; j++)
		{
			DataRow dataRow = dataTable.NewRow();
			for (int k = 0; k < dgv.Columns.Count; k++)
			{
				dataRow[k] = Convert.ToString(dgv.Rows[j].Cells[k].Value);
			}
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	public void ExportExcel(DataTable dt, string svName)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		try
		{
			Stream license = File.OpenRead(AppDomain.CurrentDomain.BaseDirectory + "License.lic");
			new License().SetLicense(license);
			Workbook val = new Workbook();
			Worksheet val2 = val.Worksheets[0];
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < dt.Columns.Count; i++)
			{
				Cell obj = val2.Cells[num, num2 + i];
				obj.PutValue(dt.Columns[i].ColumnName);
				obj.Style.Font.Name = "宋体";
				obj.Style.Font.IsBold = true;
				obj.Style.Font.Size = 12;
				obj.Style.Font.Color = Color.Black;
				obj.Style.BackgroundColor = Color.LightGreen;
			}
			num++;
			for (int j = 0; j < dt.Rows.Count; j++)
			{
				for (int k = 0; k < dt.Columns.Count; k++)
				{
					val2.Cells[num + j, num2 + k].PutValue(dt.Rows[j][k]);
				}
			}
			val2.AutoFitColumns();
			FileStream fileStream = new FileStream(svName, FileMode.Create);
			fileStream.Close();
			fileStream.Dispose();
			val.Save(svName);
			val2 = null;
			val = null;
		}
		catch
		{
		}
	}

	private void button15_Click(object sender, EventArgs e)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		dgv1.Rows.Clear();
		try
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "Excel文件 (*.xlsx)|*.xlsx|Excel2003(*.xls)|*.xls";
			openFileDialog.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
			openFileDialog.Multiselect = false;
			openFileDialog.Title = "从Excel导入";
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				Workbook val = new Workbook();
				val.Open(openFileDialog.FileName);
				Cells cells = val.Worksheets[0].Cells;
				new DataTable();
				foreach (DataRow row in cells.ExportDataTableAsString(0, 0, cells.MaxDataRow + 1, cells.MaxColumn + 1, true).Rows)
				{
					dgv1.Rows.Add(row.ItemArray);
				}
			}
		}
		catch
		{
		}
		bkTj();
	}

	private static DataTable readExcel(string path)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		Workbook val = new Workbook();
		val.Open(path);
		Cells cells = val.Worksheets[0].Cells;
		return cells.ExportDataTableAsString(0, 0, cells.MaxDataRow + 1, cells.MaxDataColumn + 1, true);
	}

	private void checkBox1_CheckedChanged(object sender, EventArgs e)
	{
		if (checkBox1.Checked)
		{
			DelSt();
			return;
		}
		checkBox2.Checked = false;
		checkBox3.Checked = false;
		dgv1.Rows.Clear();
		foreach (DataRow row in QDt.Rows)
		{
			dgv1.Rows.Add(row.ItemArray);
		}
	}

	private void checkBox2_CheckedChanged(object sender, EventArgs e)
	{
		if (!checkBox2.Checked)
		{
			checkBox3.Checked = false;
			checkBox1.Checked = false;
			checkBox3.Enabled = true;
			dgv1.Rows.Clear();
			{
				foreach (DataRow row in QDt.Rows)
				{
					dgv1.Rows.Add(row.ItemArray);
				}
				return;
			}
		}
		checkBox3.Enabled = false;
		for (int i = 0; i < dgv1.Rows.Count; i++)
		{
			if (dgv1.Rows[i].Cells[2].Value.Equals(1))
			{
				dgv1.Rows.Remove(dgv1.Rows[i]);
				i--;
			}
		}
	}

	private void checkBox3_CheckedChanged(object sender, EventArgs e)
	{
		if (!checkBox3.Checked)
		{
			checkBox2.Checked = false;
			checkBox1.Checked = false;
			checkBox2.Enabled = true;
			dgv1.Rows.Clear();
			{
				foreach (DataRow row in QDt.Rows)
				{
					dgv1.Rows.Add(row.ItemArray);
				}
				return;
			}
		}
		checkBox2.Enabled = false;
		for (int i = 0; i < dgv1.Rows.Count; i++)
		{
			if (dgv1.Rows[i].Cells[2].Value.ToString() != "1")
			{
				dgv1.Rows.Remove(dgv1.Rows[i]);
				i--;
			}
		}
	}

	private void checkBox4_CheckedChanged(object sender, EventArgs e)
	{
		if (!ini.ExistINIFile())
		{
			string path = AppDomain.CurrentDomain.BaseDirectory + "jdfpConfig.ini";
			if (!File.Exists(path))
			{
				File.Create(path).Close();
				ini.IniWriteValue("SetProgram", "ST", checkBox4.Checked.ToString());
			}
		}
		else
		{
			ini.IniWriteValue("SetProgram", "ST", checkBox4.Checked.ToString());
		}
		if (!checkBox4.Checked)
		{
			checkBox1.Enabled = true;
		}
		else
		{
			checkBox1.Enabled = false;
		}
	}

	private void dti1_Click(object sender, EventArgs e)
	{
	}

	private void dti1_ValueChanged(object sender, EventArgs e)
	{
		DateTime date = dti1.Value.Date;
		DateTime date2 = DateTime.Now.Date;
		if (DateTime.Compare(date, date2) > 0)
		{
			((Control)(object)dti1).Text = DateTime.Now.ToString("yyyy-MM-dd");
		}
		if (dti1.Value.DayOfWeek.ToString().Contains("Saturday"))
		{
			((Control)(object)dti1).Text = dti1.Value.AddDays(-1.0).ToString();
		}
		if (dti1.Value.DayOfWeek.ToString().Contains("Sunday"))
		{
			((Control)(object)dti1).Text = dti1.Value.AddDays(-2.0).ToString();
		}
	}

	private void dGVX1_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		((DataGridView)(object)dGVX1).SelectionMode = DataGridViewSelectionMode.FullRowSelect;
	}

	private void dti1_LocalizeString(object sender, LocalizeEventArgs e)
	{
		if (e.Key == LocalizationKeys.MonthCalendarClearButtonText)
		{
			e.LocalizedValue = "清空";
			e.Handled = true;
		}
		if (e.Key == LocalizationKeys.MonthCalendarTodayButtonText)
		{
			e.LocalizedValue = "今日";
			e.Handled = true;
		}
	}

	private void dti1_MonthCalendar_PaintLabel(object sender, DayPaintEventArgs e)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			HoClass.Root root = JsonConvert.DeserializeObject<HoClass.Root>(Hday());
			DayLabel val = (DayLabel)((sender is DayLabel) ? sender : null);
			if (val.Date > DateTime.Now)
			{
				val.Selectable = false;
				val.TrackMouse = false;
				val.TextColor = Color.Gray;
			}
			if (val != null && val.Date <= DateTime.MinValue)
			{
				return;
			}
			if (val.Date.DayOfWeek == DayOfWeek.Sunday || val.Date.DayOfWeek == DayOfWeek.Saturday)
			{
				val.Selectable = false;
				val.TrackMouse = false;
				e.PaintBackground();
				e.PaintText(Color.Gray);
				Rectangle bounds = ((BaseItem)val).Bounds;
				bounds.Inflate(-2, -2);
				SmoothingMode smoothingMode = e.Graphics.SmoothingMode;
				e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
				using (Pen pen = new Pen(Color.FromArgb(128, Color.Red)))
				{
					e.Graphics.DrawLine(pen, bounds.X, bounds.Y, bounds.Right, bounds.Bottom);
					e.Graphics.DrawLine(pen, bounds.Right, bounds.Y, bounds.X, bounds.Bottom);
				}
				e.Graphics.SmoothingMode = smoothingMode;
				e.RenderParts = (eDayPaintParts)0;
			}
			for (int i = 0; i < root.data.Count; i++)
			{
				for (int j = 0; j < root.data[i].Holiday.Count; j++)
				{
					DateTime dateTime = Convert.ToDateTime(root.data[i].Year + "-" + root.data[i].Holiday[j]);
					if (val.Date == dateTime)
					{
						val.Selectable = false;
						val.TrackMouse = false;
						e.PaintBackground();
						e.PaintText(Color.Gray);
						Rectangle bounds2 = ((BaseItem)val).Bounds;
						bounds2.Inflate(-2, -2);
						SmoothingMode smoothingMode2 = e.Graphics.SmoothingMode;
						e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
						using (Pen pen2 = new Pen(Color.FromArgb(128, Color.Red)))
						{
							e.Graphics.DrawLine(pen2, bounds2.X, bounds2.Y, bounds2.Right, bounds2.Bottom);
							e.Graphics.DrawLine(pen2, bounds2.Right, bounds2.Y, bounds2.X, bounds2.Bottom);
						}
						e.Graphics.SmoothingMode = smoothingMode2;
						e.RenderParts = (eDayPaintParts)0;
					}
				}
			}
		}
		catch
		{
		}
	}

	private void textBoxX1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyValue != 13)
		{
			return;
		}
		dgv1.ClearSelection();
		if (int.TryParse(((Control)(object)textBoxX_0).Text, out var _))
		{
			int num = 0;
			while (true)
			{
				if (num < dgv1.Rows.Count)
				{
					if (!(dgv1.Rows[num].Cells[0].Value.ToString() == ((Control)(object)textBoxX_0).Text))
					{
						num++;
						continue;
					}
					break;
				}
				return;
			}
			dgv1.Rows[num].Selected = true;
			dgv1.FirstDisplayedScrollingRowIndex = num;
			((Control)(object)textBoxX_0).Text = "";
		}
		else
		{
			if (((Control)(object)textBoxX_0).Text.Length > 4)
			{
				return;
			}
			string text = ((Control)(object)textBoxX_0).Text.ToUpper();
			int num2 = 0;
			while (true)
			{
				if (num2 >= dgv1.Rows.Count)
				{
					return;
				}
				if (ConvToPinYin(dgv1.Rows[num2].Cells[1].Value.ToString()) == text)
				{
					break;
				}
				num2++;
			}
			dgv1.Rows[num2].Selected = true;
			dgv1.FirstDisplayedScrollingRowIndex = num2;
			((Control)(object)textBoxX_0).Text = "";
		}
	}

	public static string ConvToPinYin(string str)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		if (str == null || str.Length <= 0)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder("");
		ChineseChar val = null;
		for (int i = 0; i < str.Length; i++)
		{
			if (!ChineseChar.IsValidChar(str[i]))
			{
				if (str[i].ToString() != " ")
				{
					stringBuilder.Append(str[i].ToString());
				}
				continue;
			}
			val = new ChineseChar(str[i]);
			if (val.Pinyins[0] != null && val.Pinyins[0].Length > 0)
			{
				stringBuilder.Append(val.Pinyins[0][0]);
			}
		}
		return stringBuilder.ToString();
	}

	private void textBoxX1_Click(object sender, EventArgs e)
	{
		((Control)(object)textBoxX_0).Text = "";
	}

	private void pictureBox1_Click(object sender, EventArgs e)
	{
		dgv1.ClearSelection();
		if (int.TryParse(((Control)(object)textBoxX_0).Text, out var _))
		{
			int num = 0;
			while (true)
			{
				if (num >= dgv1.Rows.Count)
				{
					return;
				}
				if (dgv1.Rows[num].Cells[0].Value.ToString() == ((Control)(object)textBoxX_0).Text)
				{
					break;
				}
				num++;
			}
			dgv1.Rows[num].Selected = true;
			dgv1.FirstDisplayedScrollingRowIndex = num;
			((Control)(object)textBoxX_0).Text = "";
		}
		else
		{
			if (((Control)(object)textBoxX_0).Text.Length > 4)
			{
				return;
			}
			string text = ((Control)(object)textBoxX_0).Text.ToUpper();
			int num2 = 0;
			while (true)
			{
				if (num2 >= dgv1.Rows.Count)
				{
					return;
				}
				if (ConvToPinYin(dgv1.Rows[num2].Cells[1].Value.ToString()) == text)
				{
					break;
				}
				num2++;
			}
			dgv1.Rows[num2].Selected = true;
			dgv1.FirstDisplayedScrollingRowIndex = num2;
			((Control)(object)textBoxX_0).Text = "";
		}
	}

	private void dGVX1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = ((DataGridView)(object)dGVX1).CurrentRow.Index;
		string code = ((DataGridView)(object)dGVX1).Rows[index].Cells[0].Value.ToString();
		LD(code);
	}

	private void checkBox5_CheckedChanged(object sender, EventArgs e)
	{
		if (checkBox5.Checked)
		{
			timer1.Interval = Convert.ToInt16(comboBox1.SelectedItem) * 1000;
			timer1.Enabled = true;
			radioButton4.Checked = true;
			radioButton1.Checked = false;
		}
		else
		{
			timer1.Enabled = false;
			radioButton4.Checked = false;
			radioButton1.Checked = true;
		}
	}

	private void timer1_Tick(object sender, EventArgs e)
	{
		btn1.PerformClick();
	}

	private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
		ini.IniWriteValue("SetProgram", "AUTOREF", comboBox1.Text);
	}

	private void buttonX4_Click(object sender, EventArgs e)
	{
		if (((DataGridView)(object)dGVX1).Rows.Count != 0)
		{
			string text = "";
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Title = "导出到Excel";
			saveFileDialog.DefaultExt = "xlsx";
			saveFileDialog.FileName = "ztTHS" + dti1.Value.ToString("yyyyMMdd") + ".xlsx";
			saveFileDialog.Filter = "Excel文件 (*.xlsx)|*.xlsx|Excel2003(*.xls)|*.xls";
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				text = saveFileDialog.FileName;
				DataTable dataTable = new DataTable();
				dataTable = GetDgvToTable((DataGridView)(object)dGVX1);
				ExportExcel(dataTable, text);
				if (MessageBox.Show("导出Excel文件完毕！ 是否要打开EXCEL文件？", " 导出Excel", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
				{
					Process.Start(text);
				}
			}
			tsPrg1.Visible = false;
		}
		else
		{
			MessageBox.Show("表格为空！", " 简单复盘提示");
		}
	}

	private void sGC1_RowDoubleClick(object sender, GridRowDoubleClickEventArgs e)
	{
		string code = string.Empty;
		SelectedElementCollection selectedRows = sGC1.PrimaryGrid.GetSelectedRows();
		if (((CustomCollection<GridElement>)(object)selectedRows).Count > 0)
		{
			GridElement obj = ((CustomCollection<GridElement>)(object)selectedRows)[0];
			GridRow val = (GridRow)(object)((obj is GridRow) ? obj : null);
			if (((object)val.Cells).GetType() == ((object)val.Cells).GetType())
			{
				code = ((CustomCollection<GridCell>)(object)val.Cells)[0].Value.ToString();
			}
		}
		LD(code);
	}

	private void checkBox6_CheckedChanged(object sender, EventArgs e)
	{
		if (!checkBox6.Checked)
		{
			checkBox6.Checked = false;
			checkBox2.Checked = false;
			checkBox3.Checked = false;
			checkBox6.Enabled = true;
			checkBox2.Enabled = true;
			checkBox3.Enabled = true;
			dgv1.Rows.Clear();
			{
				foreach (DataRow row in QDt.Rows)
				{
					dgv1.Rows.Add(row.ItemArray);
				}
				return;
			}
		}
		checkBox2.Enabled = false;
		checkBox3.Enabled = false;
		checkBox2.Checked = false;
		checkBox3.Checked = false;
		for (int i = 0; i < dgv1.Rows.Count; i++)
		{
			if (Convert.ToInt32(dgv1.Rows[i].Cells[5].Value) < 19)
			{
				dgv1.Rows.Remove(dgv1.Rows[i]);
				i--;
			}
		}
	}

	private void checkBox7_CheckedChanged(object sender, EventArgs e)
	{
		if (!checkBox7.Checked)
		{
			((PopupItemControl)buttonX2).PerformClick();
			return;
		}
		for (int i = 0; i < ((DataGridView)(object)dGVX1).Rows.Count; i++)
		{
			if (Convert.ToDouble(((DataGridView)(object)dGVX1).Rows[i].Cells[2].Value.ToString()) < 19.0)
			{
				((DataGridView)(object)dGVX1).Rows.Remove(((DataGridView)(object)dGVX1).Rows[i]);
				i--;
			}
		}
	}

	private void button14_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "exe文件 (*.exe)|*.exe|快捷方式(*.lnk)|*.lnk";
		if (openFileDialog.ShowDialog() == DialogResult.OK)
		{
			textBox1.Text = openFileDialog.FileName;
			textBox1.Text = Path.GetDirectoryName(openFileDialog.FileName);
		}
		if (textBox1.Text != "")
		{
			ini.IniWriteValue("MARK", "TDXPATH", textBox1.Text);
		}
	}

	private void button16_Click(object sender, EventArgs e)
	{
		if (textBox1.Text == "" || dgv1.Rows.Count < 1)
		{
			return;
		}
		if (!Directory.Exists(textBox1.Text + "\\T0002"))
		{
			MessageBox.Show("错误的通达信目录！请检查后重新设置。", " 错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		string text = textBox1.Text + "\\T0002\\mark.dat";
		string text2 = textBox1.Text + "\\T0002\\mark.ini";
		if (!File.Exists(text))
		{
			MessageBox.Show("没有找到文件，将自动创建新文件。", " 简单复盘提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			File.Create(text).Close();
			File.Copy(text, text2, overwrite: true);
		}
		else
		{
			File.Copy(text, text2, overwrite: true);
		}
		try
		{
			iniFiles iniFiles2 = new iniFiles(text2);
			if (!iniFiles2.ExistINIFile())
			{
				MessageBox.Show("文件不存在！", " 错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else
			{
				string text3 = "";
				for (int i = 0; i < dgv1.Rows.Count; i++)
				{
					if (dgv1.Rows[i].Cells[0].Value != null)
					{
						string text4 = dgv1.Rows[i].Cells[0].Value.ToString();
						text3 = dgv1.Rows[i].Cells[3].Value.ToString();
						string value = dgv1.Rows[i].Cells[14].Value.ToString() + dgv1.Rows[i].Cells[10].Value.ToString() + "  热点分析：" + dgv1.Rows[i].Cells[15].Value.ToString();
						if (!(text4.Substring(0, 1) == "6"))
						{
							iniFiles2.IniWriteValue("MARK", "00" + text4, "7");
							iniFiles2.IniWriteValue("TIP", "00" + text4, value);
							iniFiles2.IniWriteValue("TIPWORD", "00" + text4, text3);
							iniFiles2.IniWriteValue("TIPCOLOR", "00" + text4, "16048642");
							iniFiles2.IniWriteValue("TIME", "00" + text4, dti1.Value.ToString("yyyyMMdd"));
						}
						else
						{
							iniFiles2.IniWriteValue("MARK", "01" + text4, "7");
							iniFiles2.IniWriteValue("TIP", "01" + text4, value);
							iniFiles2.IniWriteValue("TIPWORD", "01" + text4, text3);
							iniFiles2.IniWriteValue("TIPCOLOR", "01" + text4, "16048642");
							iniFiles2.IniWriteValue("TIME", "01" + text4, dti1.Value.ToString("yyyyMMdd"));
						}
					}
				}
			}
			if (File.Exists(text))
			{
				File.Copy(text2, text, overwrite: true);
				File.Delete(text2);
			}
		}
		catch
		{
		}
		MessageBox.Show("操作完成。", " 简单复盘提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private void textBox1_DragDrop(object sender, DragEventArgs e)
	{
		textBox1.Text = "";
		string text = ((Array)e.Data.GetData(DataFormats.FileDrop)).GetValue(0).ToString();
		if (File.Exists(text))
		{
			WshShell wshShell = (WshShell)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("72C24DD5-D70A-438B-8A42-98424B88AFB8")));
			IWshShortcut wshShortcut = (IWshShortcut)(dynamic)wshShell.CreateShortcut(text);
			textBox1.Text = wshShortcut.WorkingDirectory;
		}
		if (textBox1.Text != "")
		{
			ini.IniWriteValue("MARK", "TDXPATH", textBox1.Text);
		}
	}

	private void textBox1_DragEnter(object sender, DragEventArgs e)
	{
		if (!e.Data.GetDataPresent(DataFormats.FileDrop))
		{
			e.Effect = DragDropEffects.None;
		}
		else
		{
			e.Effect = DragDropEffects.Link;
		}
	}

	private void textBox1_Click(object sender, EventArgs e)
	{
	}

	private void textBoxX2_TextChanged(object sender, EventArgs e)
	{
	}

	private void button17_Click(object sender, EventArgs e)
	{
		if (dgv1.Rows.Count != 0)
		{
			string text = "";
			for (int i = 0; i < dgv1.Rows.Count; i++)
			{
				text = ((!(dgv1.Rows[i].Cells[0].Value.ToString().Substring(0, 1) != "6")) ? (text + 1 + "|" + dgv1.Rows[i].Cells[0].Value?.ToString() + "|" + dgv1.Rows[i].Cells[3].Value?.ToString() + "-" + dgv1.Rows[i].Cells[14].Value?.ToString() + "\r\n") : (text + 0 + "|" + dgv1.Rows[i].Cells[0].Value?.ToString() + "|" + dgv1.Rows[i].Cells[3].Value?.ToString() + "-" + dgv1.Rows[i].Cells[14].Value?.ToString() + "\r\n"));
			}
			if (!(text == ""))
			{
				string text2 = dti1.Value.ToString("yyyyMMdd") + "涨停原因.txt";
				if (File.Exists(AppDomain.CurrentDomain.BaseDirectory + text2))
				{
					ClearTxt(text2);
					SaveFile(text, text2, saOrAp: true);
				}
				else
				{
					SaveFile(text, text2, saOrAp: true);
				}
				MessageBox.Show("数据导出保存在程序目录下,导出完毕。", " 简单复盘提示");
			}
		}
		else
		{
			MessageBox.Show("没有数据，不能导出。", " 简单复盘提示");
		}
	}

	private void button18_Click(object sender, EventArgs e)
	{
		tsPrg1.Visible = true;
		if (dgv7.Rows.Count == 0)
		{
			MessageBox.Show("没有找到数据！", " 简单复盘提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		string text = "";
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Title = "导出到Excel";
		saveFileDialog.DefaultExt = "xlsx";
		saveFileDialog.FileName = "昨日表现" + dti1.Value.ToString("yyyyMMdd") + ".xlsx";
		saveFileDialog.Filter = "Excel文件 (*.xlsx)|*.xlsx|Excel2003(*.xls)|*.xls";
		if (saveFileDialog.ShowDialog() == DialogResult.OK)
		{
			text = saveFileDialog.FileName;
			DataTable dataTable = new DataTable();
			dataTable = GetDgvToTable(dgv7);
			ExportExcel(dataTable, text);
			if (MessageBox.Show("导出Excel文件完毕！ 是否要打开EXCEL文件？", " 导出Excel", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
			{
				Process.Start(text);
			}
		}
		tsPrg1.Visible = false;
	}

	private void button19_Click(object sender, EventArgs e)
	{
		tsPrg1.Visible = true;
		if (dgv8.Rows.Count != 0)
		{
			string text = "";
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Title = "导出到Excel";
			saveFileDialog.DefaultExt = "xlsx";
			saveFileDialog.FileName = "跌停板" + dti1.Value.ToString("yyyyMMdd") + ".xlsx";
			saveFileDialog.Filter = "Excel文件 (*.xlsx)|*.xlsx|Excel2003(*.xls)|*.xls";
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				text = saveFileDialog.FileName;
				DataTable dataTable = new DataTable();
				dataTable = GetDgvToTable(dgv8);
				ExportExcel(dataTable, text);
				if (MessageBox.Show("导出Excel文件完毕！ 是否要打开EXCEL文件？", " 导出Excel", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
				{
					Process.Start(text);
				}
			}
			tsPrg1.Visible = false;
		}
		else
		{
			MessageBox.Show("没有找到数据！", " 简单复盘提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void buttonX5_Click(object sender, EventArgs e)
	{
		tsPrg1.Visible = true;
		if (((CustomCollection<GridElement>)(object)((GridContainer)sGC1.PrimaryGrid).Rows).Count != 0)
		{
			string text = "";
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Title = "导出到Excel";
			saveFileDialog.DefaultExt = "xlsx";
			saveFileDialog.FileName = "风口" + dti1.Value.ToString("yyyyMMdd") + ".xlsx";
			saveFileDialog.Filter = "Excel文件 (*.xlsx)|*.xlsx|Excel2003(*.xls)|*.xls";
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				text = saveFileDialog.FileName;
				DataTable dataTable = new DataTable();
				dataTable = BindDataSource();
				ExportExcel(dataTable, text);
				if (MessageBox.Show("导出Excel文件完毕！ 是否要打开EXCEL文件？", " 导出Excel", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
				{
					Process.Start(text);
				}
			}
			tsPrg1.Visible = false;
		}
		else
		{
			MessageBox.Show("没有找到数据！", " 简单复盘提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void button20_Click(object sender, EventArgs e)
	{
		tsPrg1.Visible = true;
		if (dgv3.Rows.Count != 0)
		{
			string text = "";
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Title = "导出到Excel";
			saveFileDialog.DefaultExt = "xlsx";
			saveFileDialog.FileName = "zaban" + dti1.Value.ToString("yyyyMMdd") + ".xlsx";
			saveFileDialog.Filter = "Excel文件 (*.xlsx)|*.xlsx|Excel2003(*.xls)|*.xls";
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				text = saveFileDialog.FileName;
				DataTable dataTable = new DataTable();
				dataTable = GetDgvToTable(dgv3);
				ExportExcel(dataTable, text);
				if (MessageBox.Show("导出Excel文件完毕！是否打开Excel文件", " 导出Excel", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
				{
					Process.Start(text);
				}
			}
			tsPrg1.Visible = false;
		}
		else
		{
			MessageBox.Show("没有找到数据！", " 简单复盘提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void 犀利猫涨停原因ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			zqdmClass.code = dgv1.Rows[idx].Cells[0].Value.ToString();
			Form6 form = new Form6();
			form.Owner = (Form)(object)this;
			form.ShowDialog();
		}
		catch
		{
		}
	}

	private void button23_Click(object sender, EventArgs e)
	{
		try
		{
			string text = textBox2.Text.Trim();
			if (text.Length == 6)
			{
				zqdmClass.code = text;
				LD(text);
				Form6 form = new Form6();
				form.Owner = (Form)(object)this;
				form.ShowDialog();
			}
		}
		catch
		{
		}
	}

	private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar != '\b' && (e.KeyChar < '0' || e.KeyChar > '9'))
		{
			e.Handled = true;
		}
		if (e.KeyChar == '\r')
		{
			button23.PerformClick();
		}
	}

	private void textBox2_Click(object sender, EventArgs e)
	{
		textBox2.Text = "";
	}

	private void 设置字体红色ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		FontDialog fontDialog = new FontDialog();
		fontDialog.ShowDialog();
		rtxt1.Font = fontDialog.Font;
		string name = fontDialog.Font.Name;
		ini.IniWriteValue("FONTSET", "FONT", name);
	}

	private void 设置字体ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		ColorDialog colorDialog = new ColorDialog();
		colorDialog.ShowDialog();
		rtxt1.ForeColor = colorDialog.Color;
		string name = colorDialog.Color.Name;
		ini.IniWriteValue("FONTSET", "FONTCOLOR", name);
	}

	private void buttonX6_Click(object sender, EventArgs e)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		dgv9.Rows.Clear();
		try
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "Excel文件 (*.xlsx)|*.xlsx|Excel2003(*.xls)|*.xls";
			openFileDialog.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
			openFileDialog.Multiselect = false;
			openFileDialog.Title = "从Excel导入";
			if (openFileDialog.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			Workbook val = new Workbook();
			val.Open(openFileDialog.FileName);
			Cells cells = val.Worksheets[0].Cells;
			new DataTable();
			foreach (DataRow row in cells.ExportDataTableAsString(0, 0, cells.MaxDataRow + 1, cells.MaxColumn + 1, true).Rows)
			{
				dgv9.Rows.Add(row.ItemArray);
			}
		}
		catch
		{
		}
	}

	private void dgv9_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			if (e.ColumnIndex < 1 || e.ColumnIndex > 2 || e.RowIndex < 0 || dgv9.Rows.Count <= 0)
			{
				return;
			}
			string text = "";
			text = dgv9.Rows[e.RowIndex].Cells[1].Value.ToString();
			if (text.Length == 6)
			{
				string text2 = "";
				text2 = ((text.Substring(0, 1) == "6") ? ("sh" + text) : ("sz" + text));
				if (e.ColumnIndex == 1)
				{
					string urlString = "http://image.sinajs.cn/newchart/daily/n/" + text2 + ".gif";
					webBrowser8.Navigate(urlString);
				}
				if (e.ColumnIndex == 2)
				{
					string urlString2 = "http://image.sinajs.cn/newchart/min/n/" + text2 + ".gif";
					webBrowser8.Navigate(urlString2);
				}
			}
		}
		catch
		{
		}
	}

	private void buttonX8_Click(object sender, EventArgs e)
	{
	}

	private void buttonX9_Click(object sender, EventArgs e)
	{
	}

	private void buttonX10_Click(object sender, EventArgs e)
	{
	}

	private void dataGridView1_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void dataGridView1_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void dataGridView2_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void dataGridView2_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void dataGridView3_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void dataGridView3_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void dataGridView4_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void dataGridView4_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void tabControl1_DoubleClick(object sender, EventArgs e)
	{
	}

	private void 修改页名称ToolStripMenuItem_Click(object sender, EventArgs e)
	{
	}

	private void buttonX7_Click(object sender, EventArgs e)
	{
		dgv9.Rows.Clear();
		string strTM = dti1.Value.ToString("yyyy-MM-dd");
		string youZi = GetYouZi(strTM);
		if (!(youZi.Substring(0, 1) != "{") && youZi.Length >= 120)
		{
			YouZiClass.Root root = JsonConvert.DeserializeObject<YouZiClass.Root>(youZi);
			int num = 0;
			for (int i = 0; i < root.DongXiang.Count; i++)
			{
				dgv9.Rows.Add();
				dgv9.Rows[num].Cells[0].Value = root.DongXiang[i].ShortName;
				dgv9.Rows[num].Cells[0].Style.ForeColor = Color.Red;
				dgv9.Rows[num].Cells[1].Value = root.DongXiang[i].ID;
				dgv9.Rows[num].Cells[1].Style.ForeColor = Color.Wheat;
				num++;
				for (int j = 0; j < root.DongXiang[i].List.Count; j++)
				{
					dgv9.Rows.Add();
					dgv9.Rows[num].Cells[1].Value = root.DongXiang[i].List[j].ID;
					dgv9.Rows[num].Cells[2].Value = root.DongXiang[i].List[j].Name;
					string increaseAmount = root.DongXiang[i].List[j].IncreaseAmount;
					if (increaseAmount.Substring(0, 1) == "-")
					{
						dgv9.Rows[num].Cells[3].Value = increaseAmount;
						dgv9.Rows[num].Cells[3].Style.ForeColor = Color.Green;
					}
					else
					{
						dgv9.Rows[num].Cells[3].Value = increaseAmount;
						dgv9.Rows[num].Cells[3].Style.ForeColor = Color.Red;
					}
					int money = root.DongXiang[i].List[j].Money;
					if (money >= 0)
					{
						if (Math.Abs(money) >= 100000000)
						{
							dgv9.Rows[num].Cells[4].Value = Math.Round((double)money * 1E-08, 2) + "亿";
						}
						else
						{
							dgv9.Rows[num].Cells[4].Value = Math.Round((double)money * 0.0001, 0) + "万";
						}
						dgv9.Rows[num].Cells[4].Style.ForeColor = Color.Red;
					}
					else
					{
						if (Math.Abs(money) >= 100000000)
						{
							dgv9.Rows[num].Cells[4].Value = Math.Round((double)money * 1E-08, 2) + "亿";
						}
						else
						{
							dgv9.Rows[num].Cells[4].Value = Math.Round((double)money * 0.0001, 0) + "万";
						}
						dgv9.Rows[num].Cells[4].Style.ForeColor = Color.Green;
					}
					num++;
				}
			}
			try
			{
				string youZiName = GetYouZiName(dgv9.Rows[0].Cells[1].Value.ToString());
				if (youZiName != "")
				{
					YZLHClass.Root root2 = JsonConvert.DeserializeObject<YZLHClass.Root>(youZiName);
					string text = "";
					for (int k = 0; k < root2.BusinessList.Count; k++)
					{
						text = text + "    " + root2.BusinessList[k].Name + "\r\n";
					}
					((Control)(object)richTextBoxEx3).Text = root2.ShortName + "  " + root2.Info + "\r\n" + text;
				}
				return;
			}
			catch
			{
				return;
			}
		}
		MessageBox.Show("没有获取到数据！当天龙虎榜数据16：30后出。", " 简单复盘提示");
	}

	public string GetYouZi(string strTM)
	{
		string lhbJson = LhbApi.TryResolve("https://applhb.longhuvip.com/w1/api/index.php?c=Index&a=YouZiDongXiangByList&Time=" + strTM);
		if (lhbJson != null)
		{
			return lhbJson;
		}
		HttpHelper httpHelper = new HttpHelper();
		HttpItem item = new HttpItem
		{
			URL = "https://applhb.longhuvip.com/w1/api/index.php?apiv=w26&PhoneOSNew=1",
			Method = "POST",
			Timeout = 100000,
			ReadWriteTimeout = 30000,
			IsToLower = false,
			Cookie = "",
			UserAgent = "Mozilla/5.0 (Linux; Android 7.1.2; SM-G973N Build/PPR1.190810.011; wv) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/92.0.4515.131 Mobile Safari/537.36;kaipanla 5.0.0.2",
			Accept = "application/json, text/javascript, */*; q=0.01",
			ContentType = "application/x-www-form-urlencoded",
			Referer = "https://apppage.longhuvip.com/",
			Postdata = "c=Index&a=YouZiDongXiangByList&Time=" + strTM,
			ResultType = ResultType.String,
			ProtocolVersion = HttpVersion.Version11
		};
		return httpHelper.GetHtml(item).Html;
	}

	public string GetYouZiName(string ID)
	{
		string lhbJson = LhbApi.TryResolve("https://applhb.longhuvip.com/w1/api/index.php?c=BusinessGroup&a=GroupInfo&GID=" + ID + "&Time=" + dti1.Value.ToString("yyyy-MM-dd"));
		if (lhbJson != null)
		{
			return lhbJson;
		}
		HttpHelper httpHelper = new HttpHelper();
		HttpItem item = new HttpItem
		{
			URL = "https://applhb.longhuvip.com/w1/api/index.php?apiv=w26&PhoneOSNew=1&Version=5.0.0.2",
			Method = "POST",
			Timeout = 100000,
			ReadWriteTimeout = 30000,
			IsToLower = false,
			Cookie = "",
			UserAgent = "Mozilla/5.0 (Linux; Android 7.1.2; SM-G973N Build/PPR1.190810.011; wv) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/92.0.4515.131 Mobile Safari/537.36;kaipanla 5.0.0.2",
			Accept = "application/json, text/javascript, */*; q=0.01",
			ContentType = "application/x-www-form-urlencoded",
			Referer = "https://apppage.longhuvip.com/",
			Postdata = "c=BusinessGroup&a=GroupInfo&GID=" + ID,
			ResultType = ResultType.String,
			ProtocolVersion = HttpVersion.Version11
		};
		return httpHelper.GetHtml(item).Html;
	}

	private void dgv9_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			string text = "";
			label11.Text = "";
			text = dgv9.Rows[e.RowIndex].Cells[1].Value.ToString();
			string youZiName = GetYouZiName(text);
			if (text.Length >= 6)
			{
				dgv9.CurrentRow.Selected = true;
				{
					foreach (DataGridViewRow item in (IEnumerable)dgv9.Rows)
					{
						if (!item.Cells[1].Value.Equals(text))
						{
							continue;
						}
						int rowIndex = item.Cells[1].RowIndex;
						dgv9.Rows[rowIndex].Selected = true;
						for (int i = 0; i < rowIndex; i++)
						{
							int index = rowIndex - i - 1;
							if (dgv9.Rows[index].Cells[2].Value == null)
							{
								Label label = label11;
								label.Text = label.Text + dgv9.Rows[index].Cells[0].Value.ToString() + ",";
								break;
							}
						}
					}
					return;
				}
			}
			if (youZiName != "")
			{
				YZLHClass.Root root = JsonConvert.DeserializeObject<YZLHClass.Root>(youZiName);
				string text2 = "";
				for (int j = 0; j < root.BusinessList.Count; j++)
				{
					text2 = text2 + "    " + root.BusinessList[j].Name + "\r\n";
				}
				((Control)(object)richTextBoxEx3).Text = root.ShortName + "  " + root.Info + "\r\n" + text2;
			}
		}
		catch
		{
		}
	}

	private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!tp2 && tabControl1.SelectedTab == tabPage2)
		{
			tp2 = true;
			button1.PerformClick();
		}
		if (!tp3 && tabControl1.SelectedTab == tabPage3)
		{
			tp3 = true;
			button2.PerformClick();
		}
		if (!tp4 && tabControl1.SelectedTab == tabPage4)
		{
			tp4 = true;
			button5.PerformClick();
		}
		if (!tp5 && tabControl1.SelectedTab == tabPage5)
		{
			tp5 = true;
			button6.PerformClick();
		}
		if (!tp6 && tabControl1.SelectedTab == tabPage6)
		{
			tp6 = true;
			button7.PerformClick();
		}
		if (!tp7 && tabControl1.SelectedTab == tabPage7)
		{
			tp7 = true;
			((PopupItemControl)buttonX1).PerformClick();
		}
		if (!tp8 && tabControl1.SelectedTab == tabPage8)
		{
			tp8 = true;
			((PopupItemControl)buttonX2).PerformClick();
		}
		if (!tp9 && tabControl1.SelectedTab == tabPage9)
		{
			tp9 = true;
			((PopupItemControl)buttonX7).PerformClick();
		}
		if (tabControl1.SelectedTab == tabPage_1)
		{
			webBrowser9.Navigate("http://webclient.vsatauth.com/ycpj/CacheHTML/VsatZC/Vsatgl.html");
		}
		if (tabControl1.SelectedTab == tabPage_2)
		{
			((PopupItemControl)buttonX_0).PerformClick();
		}
	}

	private void buttonX9_Click_1(object sender, EventArgs e)
	{
		try
		{
			zOne = 0;
			zTwo = 0;
			zThree = 0;
			zFour = 0;
			zFive = 0;
			zSix = 0;
			zSeven = 0;
			zEight = 0;
			zNine = 0;
			jOne = 0;
			jTwo = 0;
			jThree = 0;
			jFour = 0;
			jFive = 0;
			jSix = 0;
			jSeven = 0;
			jEight = 0;
			jNine = 0;
			zbTwo = 0;
			zbThree = 0;
			zbFour = 0;
			zbFive = 0;
			zbSix = 0;
			zbSeven = 0;
			zbEight = 0;
			zbNine = 0;
			NameTwo = "";
			NameThree = "";
			NameFour = "";
			NameFive = "";
			NameSix = "";
			NameSeven = "";
			NameEight = "";
			NameNine = "";
			jrData();
			zrData();
			zaBan();
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add(new DataColumn("项目", typeof(string)));
			dataTable.Columns.Add(new DataColumn("昨板数", typeof(int)));
			dataTable.Columns.Add(new DataColumn("封住", typeof(int)));
			dataTable.Columns.Add(new DataColumn("冲板", typeof(int)));
			dataTable.Columns.Add(new DataColumn("炸板", typeof(int)));
			dataTable.Columns.Add(new DataColumn("封板成功率", typeof(string)));
			dataTable.Columns.Add(new DataColumn("炸板率", typeof(string)));
			dataTable.Columns.Add(new DataColumn("进级率", typeof(string)));
			DataRow dataRow = dataTable.NewRow();
			if (zOne != 0)
			{
				dataRow["项目"] = "1进2";
				dataRow["昨板数"] = zOne;
				dataRow["封住"] = jTwo;
				dataRow["冲板"] = jTwo + zbTwo;
				dataRow["炸板"] = zbTwo;
				if (jTwo + zbTwo != 0)
				{
					dataRow["封板成功率"] = ((double)jTwo / (double)(jTwo + zbTwo) * 100.0).ToString("F2") + "%";
					dataRow["炸板率"] = ((double)zbTwo / (double)(jTwo + zbTwo) * 100.0).ToString("F2") + "%";
				}
				dataRow["进级率"] = ((double)jTwo / (double)zOne * 100.0).ToString("F2") + "%";
				dataTable.Rows.Add(dataRow);
			}
			if (zTwo != 0)
			{
				dataRow = dataTable.NewRow();
				dataRow["项目"] = "2进3";
				dataRow["昨板数"] = zTwo;
				dataRow["封住"] = jThree;
				dataRow["冲板"] = jThree + zbThree;
				dataRow["炸板"] = zbThree;
				if (jThree + zbThree != 0)
				{
					dataRow["封板成功率"] = ((double)jThree / (double)(jThree + zbThree) * 100.0).ToString("F2") + "%";
					dataRow["炸板率"] = ((double)zbThree / (double)(jThree + zbThree) * 100.0).ToString("F2") + "%";
				}
				dataRow["进级率"] = ((double)jThree / (double)zTwo * 100.0).ToString("F2") + "%";
				dataTable.Rows.Add(dataRow);
			}
			if (zThree != 0)
			{
				dataRow = dataTable.NewRow();
				dataRow["项目"] = "3进4";
				dataRow["昨板数"] = zThree;
				dataRow["封住"] = jFour;
				dataRow["冲板"] = jFour + zbFour;
				dataRow["炸板"] = zbFour;
				if (jFour + zbFour != 0)
				{
					dataRow["封板成功率"] = ((double)jFour / (double)(jFour + zbFour) * 100.0).ToString("F2") + "%";
					dataRow["炸板率"] = ((double)zbFour / (double)(jFour + zbFour) * 100.0).ToString("F2") + "%";
				}
				dataRow["进级率"] = ((double)jFour / (double)zThree * 100.0).ToString("F2") + "%";
				dataTable.Rows.Add(dataRow);
			}
			if (zFour != 0)
			{
				dataRow = dataTable.NewRow();
				dataRow["项目"] = "4进5";
				dataRow["昨板数"] = zFour;
				dataRow["封住"] = jFive;
				dataRow["冲板"] = jFive + zbFive;
				dataRow["炸板"] = zbFive;
				if (jFive + zbFive != 0)
				{
					dataRow["封板成功率"] = ((double)jFive / (double)(jFive + zbFive) * 100.0).ToString("F2") + "%";
					dataRow["炸板率"] = ((double)zbFive / (double)(jFive + zbFive) * 100.0).ToString("F2") + "%";
				}
				dataRow["进级率"] = ((double)jFive / (double)zFour * 100.0).ToString("F2") + "%";
				dataTable.Rows.Add(dataRow);
			}
			if (zFive != 0)
			{
				dataRow = dataTable.NewRow();
				dataRow["项目"] = "5进6";
				dataRow["昨板数"] = zFive;
				dataRow["封住"] = jSix;
				dataRow["冲板"] = jSix + zbSix;
				dataRow["炸板"] = zbSix;
				if (jSix + zbSix != 0)
				{
					dataRow["封板成功率"] = ((double)jSix / (double)(jSix + zbSix) * 100.0).ToString("F2") + "%";
					dataRow["炸板率"] = ((double)zbSix / (double)(jSix + zbSix) * 100.0).ToString("F2") + "%";
				}
				dataRow["进级率"] = ((double)jSix / (double)zFive * 100.0).ToString("F2") + "%";
				dataTable.Rows.Add(dataRow);
			}
			if (zSix != 0)
			{
				dataRow = dataTable.NewRow();
				dataRow["项目"] = "6进7";
				dataRow["昨板数"] = zSix;
				dataRow["封住"] = jSeven;
				dataRow["冲板"] = jSeven + zbSeven;
				dataRow["炸板"] = zbSeven;
				if (jSeven + zbSeven != 0)
				{
					dataRow["封板成功率"] = ((double)jSeven / (double)(jSeven + zbSeven) * 100.0).ToString("F2") + "%";
					dataRow["炸板率"] = ((double)zbSeven / (double)(jSeven + zbSeven) * 100.0).ToString("F2") + "%";
				}
				dataRow["进级率"] = ((double)jSeven / (double)zSix * 100.0).ToString("F2") + "%";
				dataTable.Rows.Add(dataRow);
			}
			if (zSeven != 0)
			{
				dataRow = dataTable.NewRow();
				dataRow["项目"] = "7进8";
				dataRow["昨板数"] = zSeven;
				dataRow["封住"] = jEight;
				dataRow["冲板"] = jEight + zbEight;
				dataRow["炸板"] = zbEight;
				if (jEight + zbEight != 0)
				{
					dataRow["封板成功率"] = ((double)jEight / (double)(jEight + zbEight) * 100.0).ToString("F2") + "%";
					dataRow["炸板率"] = ((double)zbEight / (double)(jEight + zbEight) * 100.0).ToString("F2") + "%";
				}
				dataRow["进级率"] = ((double)jEight / (double)zSeven * 100.0).ToString("F2") + "%";
				dataTable.Rows.Add(dataRow);
			}
			if (zEight != 0)
			{
				dataRow = dataTable.NewRow();
				dataRow["项目"] = "9板以上";
				dataRow["昨板数"] = zEight + zNine;
				dataRow["封住"] = jNine;
				dataRow["冲板"] = jNine + zbNine;
				dataRow["炸板"] = zbNine;
				if (jNine + zbNine != 0)
				{
					dataRow["封板成功率"] = ((double)jNine / (double)(jNine + zbNine) * 100.0).ToString("F2") + "%";
					dataRow["炸板率"] = ((double)zbNine / (double)(jNine + zbNine) * 100.0).ToString("F2") + "%";
				}
				dataRow["进级率"] = ((double)jNine / ((double)zEight + (double)jNine) * 100.0).ToString("F2") + "%";
				dataTable.Rows.Add(dataRow);
			}
			dataGridView1.DataSource = dataTable;
			dataGridView2.Rows.Clear();
			int num = 0;
			if (NameTwo != "")
			{
				int num2 = 0;
				string[] array = NameTwo.Split(new string[1] { "," }, StringSplitOptions.None);
				dataGridView2.Rows.Add();
				dataGridView2.Rows[num].Cells[0].Value = "2板";
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] != "")
					{
						num2++;
						dataGridView2.Rows[num].Cells[num2].Value = array[i];
						if (num2 % 7 == 0)
						{
							num++;
							num2 = 0;
							dataGridView2.Rows.Add();
						}
					}
				}
				num++;
			}
			if (NameThree != "")
			{
				int num3 = 0;
				string[] array2 = NameThree.Split(new string[1] { "," }, StringSplitOptions.None);
				dataGridView2.Rows.Add();
				dataGridView2.Rows[num].Cells[0].Value = "3板";
				for (int j = 0; j < array2.Length; j++)
				{
					if (array2[j] != "")
					{
						num3++;
						dataGridView2.Rows[num].Cells[num3].Value = array2[j];
						if (num3 % 7 == 0)
						{
							num++;
							num3 = 0;
							dataGridView2.Rows.Add();
						}
					}
				}
				num++;
			}
			if (NameFour != "")
			{
				int num4 = 0;
				string[] array3 = NameFour.Split(new string[1] { "," }, StringSplitOptions.None);
				dataGridView2.Rows.Add();
				dataGridView2.Rows[num].Cells[0].Value = "4板";
				for (int k = 0; k < array3.Length; k++)
				{
					if (array3[k] != "")
					{
						num4++;
						dataGridView2.Rows[num].Cells[num4].Value = array3[k];
						if (num4 % 7 == 0)
						{
							num++;
							num4 = 0;
							dataGridView2.Rows.Add();
						}
					}
				}
				num++;
			}
			if (NameFive != "")
			{
				string[] array4 = NameFive.Split(new string[1] { "," }, StringSplitOptions.None);
				dataGridView2.Rows.Add();
				dataGridView2.Rows[num].Cells[0].Value = "5板";
				for (int l = 0; l < array4.Length; l++)
				{
					dataGridView2.Rows[num].Cells[l + 1].Value = array4[l];
				}
				num++;
			}
			if (NameSix != "")
			{
				((Control)(object)labelX13).Text = NameSix;
				string[] array5 = NameSix.Split(new string[1] { "," }, StringSplitOptions.None);
				dataGridView2.Rows.Add();
				dataGridView2.Rows[num].Cells[0].Value = "6板";
				for (int m = 0; m < array5.Length; m++)
				{
					dataGridView2.Rows[num].Cells[m + 1].Value = array5[m];
				}
				num++;
			}
			if (NameSeven != "")
			{
				string[] array6 = NameSeven.Split(new string[1] { "," }, StringSplitOptions.None);
				dataGridView2.Rows.Add();
				dataGridView2.Rows[num].Cells[0].Value = "7板";
				for (int n = 0; n < array6.Length; n++)
				{
					dataGridView2.Rows[num].Cells[n + 1].Value = array6[n];
				}
				num++;
			}
			if (NameEight != "")
			{
				string[] array7 = NameEight.Split(new string[1] { "," }, StringSplitOptions.None);
				dataGridView2.Rows.Add();
				dataGridView2.Rows[num].Cells[0].Value = "8板";
				for (int num5 = 0; num5 < array7.Length; num5++)
				{
					dataGridView2.Rows[num].Cells[num5 + 1].Value = array7[num5];
				}
				num++;
			}
			if (NameNine != "")
			{
				string[] array8 = NameNine.Split(new string[1] { "," }, StringSplitOptions.None);
				dataGridView2.Rows.Add();
				dataGridView2.Rows[num].Cells[0].Value = "9板以上";
				for (int num6 = 0; num6 < array8.Length; num6++)
				{
					dataGridView2.Rows[num].Cells[num6 + 1].Value = array8[num6];
				}
				num++;
			}
		}
		catch
		{
		}
		GC.Collect();
	}

	private string GetJsData(string StrUlr)
	{
		HttpHelper httpHelper = new HttpHelper();
		HttpItem item = new HttpItem
		{
			URL = StrUlr,
			Method = "GET",
			Timeout = 100000,
			ReadWriteTimeout = 30000,
			IsToLower = false,
			Cookie = "",
			UserAgent = "Mozilla/5.0 (Windows NT 6.1; WOW64; rv:18.0) Gecko/20100101 Firefox/18.0",
			Accept = "text/html, application/xhtml+xml, */*",
			ContentType = "application/json",
			Referer = "http://xuangubao.cn/dingpan",
			Postdata = "",
			ResultType = ResultType.String
		};
		return httpHelper.GetHtml(item).Html;
	}

	private void zrData()
	{
		string text = "&date=" + dateTimeInput2.Value.ToString("yyyy-MM-dd");
		string url = "http://flash-api.xuangubao.cn/api/pool/detail?pool_name=limit_up" + text;
		string souyie = GetSouyie(url);
		if (souyie.Length < 45)
		{
			return;
		}
		zTClass.Root root = JsonConvert.DeserializeObject<zTClass.Root>(souyie);
		for (int i = 0; i < root.data.Count; i++)
		{
			if (!root.data[i].stock_chi_name.Contains("ST"))
			{
				switch (root.data[i].limit_up_days)
				{
				default:
					zNine++;
					break;
				case 5:
					zFive++;
					break;
				case 8:
					zEight++;
					break;
				case 6:
					zSix++;
					break;
				case 1:
					zOne++;
					break;
				case 7:
					zSeven++;
					break;
				case 2:
					zTwo++;
					break;
				case 4:
					zFour++;
					break;
				case 3:
					zThree++;
					break;
				}
			}
		}
	}

	private void jrData()
	{
		string text = "&date=" + dateTimeInput1.Value.ToString("yyyy-MM-dd");
		string text2 = "";
		text2 = ((!(dateTimeInput1.Value.ToString("yyyy-MM-dd") == DateTime.Now.ToString("yyyy-MM-dd"))) ? ("http://flash-api.xuangubao.cn/api/pool/detail?pool_name=limit_up" + text) : "http://flash-api.xuangubao.cn/api/pool/detail?pool_name=limit_up");
		zTClass.Root root = JsonConvert.DeserializeObject<zTClass.Root>(GetSouyie(text2));
		for (int i = 0; i < root.data.Count; i++)
		{
			if (!root.data[i].stock_chi_name.Contains("ST"))
			{
				switch (root.data[i].limit_up_days)
				{
				case 8:
					jEight++;
					NameEight = NameEight + root.data[i].symbol.Substring(0, 6) + root.data[i].stock_chi_name + ",";
					break;
				case 3:
					jThree++;
					NameThree = NameThree + root.data[i].symbol.Substring(0, 6) + root.data[i].stock_chi_name + ",";
					break;
				case 7:
					jSeven++;
					NameSeven = NameSeven + root.data[i].symbol.Substring(0, 6) + root.data[i].stock_chi_name + ",";
					break;
				case 2:
					jTwo++;
					NameTwo = NameTwo + root.data[i].symbol.Substring(0, 6) + root.data[i].stock_chi_name + ",";
					break;
				case 6:
					jSix++;
					NameSix = NameSix + root.data[i].symbol.Substring(0, 6) + root.data[i].stock_chi_name + ",";
					break;
				case 5:
					jFive++;
					NameFive = NameFive + root.data[i].symbol.Substring(0, 6) + root.data[i].stock_chi_name + ",";
					break;
				default:
					jNine++;
					NameNine = NameNine + root.data[i].symbol.Substring(0, 6) + root.data[i].stock_chi_name + ",";
					break;
				case 1:
					jOne++;
					break;
				case 4:
					jFour++;
					NameFour = NameFour + root.data[i].symbol.Substring(0, 6) + root.data[i].stock_chi_name + ",";
					break;
				}
			}
		}
	}

	private void zaBan()
	{
		int num = 0;
		string text = "";
		string text2 = "&date=" + dateTimeInput1.Value.ToString("yyyy-MM-dd");
		text = ((dateTimeInput1.Value.ToString("yyyy-MM-dd") == DateTime.Now.ToString("yyyy-MM-dd")) ? "http://flash-api.xuangubao.cn/api/pool/detail?pool_name=limit_up_broken" : ("http://flash-api.xuangubao.cn/api/pool/detail?pool_name=limit_up_broken" + text2));
		zBClass.Root root = JsonConvert.DeserializeObject<zBClass.Root>(GetSouyie(text));
		for (int i = 0; i < root.data.Count; i++)
		{
			if (!root.data[i].stock_chi_name.Contains("ST"))
			{
				switch (root.data[i].yesterday_limit_up_days)
				{
				case 0:
					num++;
					break;
				default:
					zbNine++;
					break;
				case 5:
					zbSix++;
					break;
				case 3:
					zbFour++;
					break;
				case 2:
					zbThree++;
					break;
				case 7:
					zbEight++;
					break;
				case 6:
					zbSeven++;
					break;
				case 4:
					zbFive++;
					break;
				case 1:
					zbTwo++;
					break;
				}
			}
		}
	}

	private void dateTimeInput1_ValueChanged(object sender, EventArgs e)
	{
		dateTimeInput2.Value = dateTimeInput1.Value.AddDays(-1.0);
		if (dateTimeInput1.Value.DayOfWeek.ToString().Contains("Sunday"))
		{
			dateTimeInput1.Value = dateTimeInput1.Value.AddDays(-2.0);
			dateTimeInput2.Value = dateTimeInput1.Value.AddDays(-1.0);
		}
		if (dateTimeInput2.Value.DayOfWeek.ToString().Contains("Saturday"))
		{
			dateTimeInput2.Value = dateTimeInput1.Value.AddDays(-2.0);
		}
		if (dateTimeInput2.Value.DayOfWeek.ToString().Contains("Sunday"))
		{
			dateTimeInput2.Value = dateTimeInput1.Value.AddDays(-3.0);
		}
	}

	private void buttonX8_Click_1(object sender, EventArgs e)
	{
		if (dataGridView1.Rows.Count != 0)
		{
			string text = "";
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Title = "导出到Excel";
			saveFileDialog.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
			saveFileDialog.DefaultExt = "xlsx";
			saveFileDialog.FileName = "进级统计" + dateTimeInput1.Value.ToString("yyMMdd") + ".xlsx";
			saveFileDialog.Filter = "Excel文件 (*.xlsx)|*.xlsx|Excel2003(*.xls)|*.xls";
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				text = saveFileDialog.FileName;
				DataTable dataTable = new DataTable();
				dataTable = GetDgvToTable(dataGridView1);
				ExportExcel(dataTable, text);
				if (MessageBox.Show("导出Excel文件完毕！ 是否要打开EXCEL文件？", " 导出Excel", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
				{
					Process.Start(text);
				}
			}
		}
		else
		{
			MessageBox.Show("表格为空！", " 简单复盘提示");
		}
	}

	private void contextMenuStrip3_Opening(object sender, CancelEventArgs e)
	{
	}

	private void 东财股吧ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			string text = dgv3.Rows[idx].Cells[0].Value.ToString();
			Process.Start("http://guba.eastmoney.com/list," + text + ".html");
		}
		catch
		{
		}
	}

	private void 同花顺F10ToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		try
		{
			string text = dgv3.Rows[idx].Cells[0].Value.ToString();
			Process.Start("http://basic.10jqka.com.cn/" + text);
		}
		catch
		{
		}
	}

	private void dgv3_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
	{
		if (e.RowIndex >= 0 && e.Button == MouseButtons.Right)
		{
			idx = dgv3.CurrentRow.Index;
		}
	}

	private void 犀利猫涨停原因ToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		try
		{
			zqdmClass.code = dgv3.Rows[idx].Cells[0].Value.ToString();
			Form6 form = new Form6();
			form.Owner = (Form)(object)this;
			form.ShowDialog();
		}
		catch
		{
		}
	}

	private void webBrowser9_NewWindow(object sender, CancelEventArgs e)
	{
		string statusText = webBrowser9.StatusText;
		frmw = new frmWeb();
		frmw.Wurl = statusText;
		frmw.Show();
		e.Cancel = true;
	}

	private void webBrowser9_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
	{
	}

	private void pageNavigator1_NavigateNextPage(object sender, EventArgs e)
	{
		webBrowser9.GoForward();
	}

	private void pageNavigator1_NavigatePreviousPage(object sender, EventArgs e)
	{
		webBrowser9.GoBack();
	}

	private void pageNavigator1_NavigateToday(object sender, EventArgs e)
	{
		webBrowser9.Refresh();
	}

	private void buttonX10_Click_1(object sender, EventArgs e)
	{
		webBrowser9.Navigate("https://www.yicai.com/video/jinrigushi/");
	}

	private void 大单棱镜ToolStripMenuItem_Click(object sender, EventArgs e)
	{
	}

	private void button24_Click(object sender, EventArgs e)
	{
		if (HWND_BROADCASTths != IntPtr.Zero)
		{
			PostMessage(HWND_BROADCASTths, 273u, 63190, 0);
		}
	}

	private void button25_Click(object sender, EventArgs e)
	{
		if (dgv3.Rows.Count == 0)
		{
			MessageBox.Show("没有数据，不能导出。", " 简单复盘提示");
			return;
		}
		string text = "";
		for (int i = 0; i < dgv3.Rows.Count; i++)
		{
			text = text + dgv3.Rows[i].Cells[0].Value.ToString() + dgv3.Rows[i].Cells[1].Value?.ToString() + "\r\n";
		}
		if (!(text == ""))
		{
			string text2 = dti1.Value.ToString("yyyyMMdd") + "ZB.txt";
			if (!File.Exists(AppDomain.CurrentDomain.BaseDirectory + text2))
			{
				SaveFile(text, text2, saOrAp: true);
			}
			else
			{
				ClearTxt(text2);
				SaveFile(text, text2, saOrAp: true);
			}
			MessageBox.Show("数据导出保存在程序目录下,导出完毕。", " 简单复盘提示");
		}
	}

	private void dateTimeInput1_Click(object sender, EventArgs e)
	{
	}

	private void buttonX11_Click(object sender, EventArgs e)
	{
		webBrowser10.Navigate("http://page.tdx.com.cn:7615/site/pcwebcall/html/pc_tcld_bkzqb.html?color=0");
	}

	private void webBrowser10_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
	{
		foreach (HtmlElement link in webBrowser10.Document.Links)
		{
			link.SetAttribute("target", "_self");
		}
		foreach (HtmlElement form in webBrowser10.Document.Forms)
		{
			form.SetAttribute("target", "_self");
		}
	}

	private void buttonX13_Click(object sender, EventArgs e)
	{
		Process.Start("http://webclient.vsatauth.com/ycpj/CacheHTML/VsatZC/VsatZC.html");
	}

	private void buttonX12_Click(object sender, EventArgs e)
	{
		webBrowser9.Navigate("http://stock.jrj.com.cn/jhqb/jhqb.shtml");
	}

	private void buttonX14_Click(object sender, EventArgs e)
	{
		webBrowser9.Navigate("http://webclient.vsatauth.com/ycpj/CacheHTML/VsatZC/Vsatgl.html");
	}

	private void buttonX15_Click(object sender, EventArgs e)
	{
		webBrowser9.Navigate("https://www.cls.cn/");
	}

	private void buttonX16_Click(object sender, EventArgs e)
	{
		Process.Start("http://www.juecan.com");
	}

	private void buttonX17_Click(object sender, EventArgs e)
	{
		webBrowser9.Navigate("https://info.upchina.com/res/res_default.html");
	}

	private void buttonX18_Click(object sender, EventArgs e)
	{
		webBrowser9.Navigate("http://www.zhuoniugu.com/zhibo");
	}

	private void buttonX19_Click(object sender, EventArgs e)
	{
		webBrowser9.Navigate("http://news.10jqka.com.cn/396_list/getsoft/");
	}

	private void buttonX20_Click(object sender, EventArgs e)
	{
		webBrowser9.Navigate("http://stock.10jqka.com.cn/fincalendar.shtml");
	}

	private void toolStripButton1_Click(object sender, EventArgs e)
	{
		webBrowser9.GoBack();
	}

	public void webBrowser9_CanGoBackChanged(object sender, EventArgs e)
	{
	}

	public void webBrowser9_CanGoForwardChanged(object sender, EventArgs e)
	{
	}

	public void webBrowser9_DocumentTitleChanged(object sender, EventArgs e)
	{
		((Control)(object)this).Text = webBrowser9.DocumentTitle;
	}

	public void webBrowser9_StatusTextChanged(object sender, EventArgs e)
	{
	}

	private void toolStripButton3_Click(object sender, EventArgs e)
	{
		webBrowser9.Refresh();
	}

	private void toolStripButton2_Click(object sender, EventArgs e)
	{
		webBrowser9.GoForward();
	}

	private void webBrowser9_Navigated(object sender, WebBrowserNavigatedEventArgs e)
	{
	}

	private void Navigate(string address)
	{
		if (string.IsNullOrEmpty(address) || address.Equals("about:blank"))
		{
			return;
		}
		if (address.IndexOf(".") > 0)
		{
			if (!address.StartsWith("http://") && !address.StartsWith("https://"))
			{
				address = "http://" + address;
			}
			try
			{
				webBrowser9.Navigate(new Uri(address));
				return;
			}
			catch (UriFormatException)
			{
				return;
			}
		}
		string text = "https://www.bing.com/search?q=" + HttpUtility.UrlEncode(toolStripTextBox1.Text, Encoding.UTF8);
		Stream responseStream = ((HttpWebResponse)((HttpWebRequest)WebRequest.Create(text)).GetResponse()).GetResponseStream();
		StreamReader streamReader = new StreamReader(responseStream, Encoding.UTF8);
		webBrowser9.DocumentText = streamReader.ReadToEnd();
		streamReader.Close();
		responseStream.Close();
		toolStripTextBox1.Text = text;
		webBrowser9.Url = new Uri(text);
	}

	private void toolStripButton4_Click(object sender, EventArgs e)
	{
		webBrowser9.GoHome();
	}

	private void toolStripButton15_Click(object sender, EventArgs e)
	{
		Navigate(toolStripTextBox1.Text);
	}

	private void toolStripTextBox1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			Navigate(toolStripTextBox1.Text);
		}
	}

	private void toolStripButton5_Click(object sender, EventArgs e)
	{
		webBrowser9.Navigate("http://stock.jrj.com.cn/jhqb/jhqb.shtml");
	}

	private void toolStripButton6_Click(object sender, EventArgs e)
	{
		webBrowser9.Navigate("http://webclient.vsatauth.com/ycpj/CacheHTML/VsatZC/VsatZC.html");
	}

	private void toolStripButton7_Click(object sender, EventArgs e)
	{
		webBrowser9.Navigate("http://webclient.vsatauth.com/ycpj/CacheHTML/VsatZC/Vsatgl.html");
	}

	private void toolStripButton8_Click(object sender, EventArgs e)
	{
		webBrowser9.Navigate("http://www.zhuoniugu.com/zhibo");
	}

	private void toolStripButton9_Click(object sender, EventArgs e)
	{
		webBrowser9.Navigate("http://www.juecan.com");
	}

	private void toolStripButton10_Click(object sender, EventArgs e)
	{
		webBrowser9.Navigate("https://info.upchina.com/res/res_default.html");
	}

	private void toolStripButton11_Click(object sender, EventArgs e)
	{
		Process.Start("https://www.cls.cn/telegraph");
	}

	private void toolStripButton12_Click(object sender, EventArgs e)
	{
		webBrowser9.Navigate("http://news.10jqka.com.cn/396_list/getsoft/");
	}

	private void toolStripButton13_Click(object sender, EventArgs e)
	{
		webBrowser9.Navigate("http://stock.10jqka.com.cn/fincalendar.shtml");
	}

	private void toolStripButton14_Click(object sender, EventArgs e)
	{
		webBrowser9.Navigate("https://www.yicai.com/video/jinrigushi/");
	}

	public double zyi(double e)
	{
		return Math.Round(e * 1E-08, 2);
	}

	private void buttonX10_Click_2(object sender, EventArgs e)
	{
		try
		{
			((Control)(object)ritBox1).Text = "";
			int rowCount = dgv11.RowCount;
			if (rowCount > 0)
			{
				for (int i = 0; i < rowCount; i++)
				{
					dgv11.Rows.Clear();
				}
			}
			int rowCount2 = dgv12.RowCount;
			if (rowCount2 > 0)
			{
				for (int j = 0; j < rowCount2; j++)
				{
					dgv12.Rows.Clear();
				}
			}
			string text = dti1.Value.ToString("yyyy-MM-dd");
			string strUrl = "https://apphis.longhuvip.com/w1/api/index.php?a=GetPlateInfo&&st=100apiv=w22&c=HisLimitResumption&PhoneOSNew=1&Date=" + text + "&";
			string text2 = PostApp(strUrl);
			if (text2.Length >= 100)
			{
				ztyyClass.Root root = JsonConvert.DeserializeObject<ztyyClass.Root>(text2);
				if (root.list.Count == 0)
				{
					return;
				}
				for (int k = 0; k < root.list.Count; k++)
				{
					dgv12.Rows.Add();
					dgv12.Rows[k].Cells[0].Value = root.list[k].ZSName;
					dgv12.Rows[k].Cells[1].Value = root.list[k].StockList.Count;
				}
				int num = 0;
				if (!checkBoxX_0.Checked)
				{
					for (int l = 0; l < root.list.Count; l++)
					{
						for (int m = 0; m < root.list[l].StockList.Count; m++)
						{
							dgv11.Rows.Add();
							dgv11.Rows[num].Cells[0].Value = root.list[l].StockList[m][0];
							dgv11.Rows[num].Cells[1].Value = root.list[l].StockList[m][1];
							dgv11.Rows[num].Cells[2].Value = GetDateTime(root.list[l].StockList[m][6]);
							dgv11.Rows[num].Cells[3].Value = root.list[l].StockList[m][9];
							dgv11.Rows[num].Cells[4].Value = zyi(Convert.ToDouble(root.list[l].StockList[m][12]));
							dgv11.Rows[num].Cells[5].Value = zyi(Convert.ToDouble(root.list[l].StockList[m][13]));
							dgv11.Rows[num].Cells[6].Value = root.list[l].StockList[m][14];
							dgv11.Rows[num].Cells[7].Value = zyi(Convert.ToDouble(root.list[l].StockList[m][15]));
							dgv11.Rows[num].Cells[8].Value = root.list[l].StockList[m][16];
							dgv11.Rows[num].Cells[9].Value = root.list[l].StockList[m][17];
							num++;
						}
					}
					return;
				}
				for (int n = 0; n < root.list.Count; n++)
				{
					for (int num2 = 0; num2 < root.list[n].StockList.Count; num2++)
					{
						if (root.list[n].StockList[num2][1].Substring(0, 1) != "*" && root.list[n].StockList[num2][1].Substring(0, 1) != "S")
						{
							dgv11.Rows.Add();
							dgv11.Rows[num].Cells[0].Value = root.list[n].StockList[num2][0];
							dgv11.Rows[num].Cells[1].Value = root.list[n].StockList[num2][1];
							dgv11.Rows[num].Cells[2].Value = GetDateTime(root.list[n].StockList[num2][6]);
							dgv11.Rows[num].Cells[3].Value = root.list[n].StockList[num2][9];
							dgv11.Rows[num].Cells[4].Value = zyi(Convert.ToDouble(root.list[n].StockList[num2][12]));
							dgv11.Rows[num].Cells[5].Value = zyi(Convert.ToDouble(root.list[n].StockList[num2][13]));
							dgv11.Rows[num].Cells[6].Value = root.list[n].StockList[num2][14];
							dgv11.Rows[num].Cells[7].Value = zyi(Convert.ToDouble(root.list[n].StockList[num2][15]));
							dgv11.Rows[num].Cells[8].Value = root.list[n].StockList[num2][16];
							dgv11.Rows[num].Cells[9].Value = root.list[n].StockList[num2][17];
							num++;
						}
					}
				}
			}
			else
			{
				MessageBox.Show("没有获取到数据！", " 简单复盘提示");
			}
		}
		catch
		{
		}
	}

	public string PostApp(string strUrl)
	{
		string lhbJson = LhbApi.TryResolve(strUrl);
		if (lhbJson != null)
		{
			return lhbJson;
		}
		HttpHelper httpHelper = new HttpHelper();
		HttpItem item = new HttpItem
		{
			URL = strUrl,
			Method = "POST",
			Timeout = 100000,
			ReadWriteTimeout = 30000,
			IsToLower = false,
			Cookie = "",
			UserAgent = "Dalvik/2.1.0 (Linux; U; Android 5.1.1; MI 9 Build/NMF26X)",
			Accept = "text/html, application/xhtml+xml, */*",
			ContentType = "application/x-www-form-urlencoded",
			Referer = "",
			ResultType = ResultType.String
		};
		HttpResult html = httpHelper.GetHtml(item);
		_ = html.Html;
		return html.Html;
	}

	private void dgv11_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
	{
		Rectangle bounds = new Rectangle(e.RowBounds.Location.X, e.RowBounds.Location.Y, dgv11.RowHeadersWidth - 4, e.RowBounds.Height);
		TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(), dgv11.RowHeadersDefaultCellStyle.Font, bounds, dgv11.RowHeadersDefaultCellStyle.ForeColor, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
		dgv11.AllowUserToAddRows = false;
	}

	private void dgv12_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
	{
		Rectangle bounds = new Rectangle(e.RowBounds.Location.X, e.RowBounds.Location.Y, dgv12.RowHeadersWidth - 4, e.RowBounds.Height);
		TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(), dgv12.RowHeadersDefaultCellStyle.Font, bounds, dgv12.RowHeadersDefaultCellStyle.ForeColor, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
		dgv12.AllowUserToAddRows = false;
	}

	private void dgv11_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		((Control)(object)ritBox1).Text = "";
		dgv11.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		if (e.ColumnIndex >= 0 && e.RowIndex >= 0 && dgv11.Rows.Count > 0)
		{
			string text = dgv11.Rows[e.RowIndex].Cells[0].Value.ToString().Replace("\r\n", " ");
			((Control)(object)ritBox1).Text = text + ": " + dgv11.Rows[e.RowIndex].Cells[9].Value.ToString();
		}
	}

	private void dgv12_CellClick(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void dgv12_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = dgv12.CurrentRow.Index;
		string obj = dgv12.Rows[index].Cells[0].Value.ToString();
		dgv11.Sort(dgv11.Columns[8], ListSortDirection.Ascending);
		foreach (DataGridViewRow item in (IEnumerable)dgv11.Rows)
		{
			if (item.Cells[8].Value.Equals(obj))
			{
				int rowIndex = item.Cells[2].RowIndex;
				dgv11.CurrentCell = dgv11.Rows[rowIndex].Cells[8];
				break;
			}
		}
	}

	private void dgv11_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = dgv11.CurrentRow.Index;
		string text = dgv11.Rows[index].Cells[0].Value.ToString();
		if (text.Length == 6)
		{
			LD(text);
		}
	}

	private void buttonX12_Click_1(object sender, EventArgs e)
	{
		if (dgv11.Rows.Count != 0)
		{
			string text = "";
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Title = "导出到Excel";
			saveFileDialog.DefaultExt = "xlsx";
			saveFileDialog.FileName = dti1.Value.ToString("MMdd") + "KplZt.xlsx";
			saveFileDialog.Filter = "Excel文件 (*.xlsx)|*.xlsx|Excel2003(*.xls)|*.xls";
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				saveFileDialog.RestoreDirectory = true;
				text = saveFileDialog.FileName;
				DataTable dataTable = new DataTable();
				dataTable = GetDgvToTable(dgv11);
				ExportExcel(dataTable, text);
				DialogResult num = MessageBox.Show("导出Excel文件完毕！  是否打开EXCEL文件？", " 导出Excel", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk);
				string text2 = text.Substring(0, text.LastIndexOf("\\"));
				text2 = text2 + "\\" + dti1.Value.ToString("yyyyMMdd") + "KPLTJ.xlsx";
				DataTable dataTable2 = new DataTable();
				dataTable2 = GetDgvToTable(dgv12);
				ExportExcel(dataTable2, text2);
				MessageBox.Show("开盘听统计导出Excel文件完毕！", " 导出Excel", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				if (num == DialogResult.Yes)
				{
					Process.Start(text);
				}
			}
		}
		else
		{
			MessageBox.Show("表格为空！", " 简单复盘提示");
		}
	}

	private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			int index = dataGridView2.CurrentRow.Index;
			int columnIndex = dataGridView2.CurrentCell.ColumnIndex;
			string text = dataGridView2.Rows[index].Cells[columnIndex].Value.ToString();
			if (text != "" && text.Length >= 6)
			{
				string text2 = text.Substring(0, 6);
				switch (text2.Substring(0, 1))
				{
				case "0":
				case "3":
				case "6":
				{
					string code = text2;
					LD(code);
					break;
				}
				}
			}
		}
		catch
		{
		}
	}

	private void dgv9_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = dgv9.CurrentRow.Index;
		string text = dgv9.Rows[index].Cells[1].Value.ToString();
		if (text.Length == 6)
		{
			LD(text);
		}
	}

	private void checkBoxX1_CheckedChanged(object sender, EventArgs e)
	{
		ini.IniWriteValue("SetProgram", "KPLST", checkBoxX_0.Checked.ToString());
	}

	private void toolStripTextBox1_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\r')
		{
			Navigate(toolStripTextBox1.Text);
		}
	}

	private void buttonX13_Click_1(object sender, EventArgs e)
	{
		webBrowser10.Navigate("http://excalc.icfqs.com:7616/site/tdx-zbfx/page-ddlj.html?exp=1");
	}

	private void toolStripStatusLabel1_Click(object sender, EventArgs e)
	{
		Process.Start("https://weibo.com/jdfp2020");
	}

	private void toolStripButton16_Click(object sender, EventArgs e)
	{
		webBrowser9.Navigate("http://irm.cninfo.com.cn/ircs/index");
	}

	private void toolStripButton17_Click(object sender, EventArgs e)
	{
		webBrowser9.Navigate("http://sns.sseinfo.com/");
	}

	private void textBoxX2_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\r')
		{
			((Control)(object)textBoxX_3).Focus();
			((Control)(object)textBoxX_3).Text = "";
		}
	}

	private void textBoxX3_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\r')
		{
			((Control)(object)textBoxX_2).Focus();
			((Control)(object)textBoxX_2).Text = "";
		}
	}

	private void textBoxX4_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\r')
		{
			((Control)(object)textBoxX_1).Focus();
			((Control)(object)textBoxX_1).Text = "";
		}
	}

	private void textBoxX5_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\r')
		{
			((PopupItemControl)buttonX_3).PerformClick();
		}
	}

	private void buttonX13_Click_2(object sender, EventArgs e)
	{
		if (!radioButton6.Checked)
		{
			Jiancang();
		}
		else
		{
			Bucang();
		}
	}

	private void Bucang()
	{
		if (((Control)(object)textBoxX_4).Text != "" && ((Control)(object)textBoxX_1).Text != "" && ((Control)(object)textBoxX_3).Text != "" && ((Control)(object)textBoxX_2).Text != "")
		{
			double num = Convert.ToDouble(((Control)(object)textBoxX_4).Text) + Convert.ToDouble(((Control)(object)textBoxX_2).Text);
			double num2 = Convert.ToDouble(((Control)(object)textBoxX_4).Text) * Convert.ToDouble(((Control)(object)textBoxX_3).Text) + Convert.ToDouble(((Control)(object)textBoxX_2).Text) * Convert.ToDouble(((Control)(object)textBoxX_1).Text);
			((Control)(object)labelX12).Text = (num2 / num).ToString("0.000");
			((Control)(object)labelX11).Text = num.ToString();
		}
	}

	private void Jiancang()
	{
		if (((Control)(object)textBoxX_4).Text != "" && ((Control)(object)textBoxX_1).Text != "" && ((Control)(object)textBoxX_3).Text != "" && ((Control)(object)textBoxX_2).Text != "")
		{
			double num = Convert.ToDouble(((Control)(object)textBoxX_4).Text) - Convert.ToDouble(((Control)(object)textBoxX_2).Text);
			double num2 = (Convert.ToDouble(((Control)(object)textBoxX_4).Text) * Convert.ToDouble(((Control)(object)textBoxX_3).Text) - Convert.ToDouble(((Control)(object)textBoxX_2).Text) * Convert.ToDouble(((Control)(object)textBoxX_1).Text)) / (Convert.ToDouble(((Control)(object)textBoxX_4).Text) - Convert.ToDouble(((Control)(object)textBoxX_2).Text));
			((Control)(object)labelX12).Text = num2.ToString("0.000");
			((Control)(object)labelX11).Text = num.ToString();
		}
	}

	private void 东财股吧ToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		try
		{
			string text = dgv8.Rows[idx].Cells[0].Value.ToString();
			Process.Start("http://guba.eastmoney.com/list," + text + ".html");
		}
		catch
		{
		}
	}

	private void 犀利猫涨停原因ToolStripMenuItem2_Click(object sender, EventArgs e)
	{
		try
		{
			zqdmClass.code = dgv8.Rows[idx].Cells[0].Value.ToString();
			Form6 form = new Form6();
			form.Owner = (Form)(object)this;
			form.ShowDialog();
		}
		catch
		{
		}
	}

	private void 龙虎榜ToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		zqdmClass.dt = dti1.Value.ToString("yyyy-MM-dd");
		try
		{
			zqdmClass.code = dgv8.Rows[idx].Cells[0].Value.ToString();
			zqdmClass.name = dgv8.Rows[idx].Cells[1].Value.ToString();
			Form4 form = new Form4();
			form.Owner = (Form)(object)this;
			form.ShowDialog();
		}
		catch
		{
		}
	}

	private void dgv8_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		dgv8.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
	}

	private void dgv8_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
	{
		if (e.RowIndex >= 0 && e.Button == MouseButtons.Right)
		{
			idx = dgv8.CurrentRow.Index;
		}
	}

	private void dgv6_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
	{
		if (e.RowIndex >= 0 && e.Button == MouseButtons.Right)
		{
			idx = dgv6.CurrentRow.Index;
		}
	}

	private void dgv6_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		dgv6.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
	}

	private void 犀利猫涨停原因ToolStripMenuItem3_Click(object sender, EventArgs e)
	{
		try
		{
			zqdmClass.code = dgv6.Rows[idx].Cells[0].Value.ToString();
			Form6 form = new Form6();
			form.Owner = (Form)(object)this;
			form.ShowDialog();
		}
		catch
		{
		}
	}

	private void 东财股吧ToolStripMenuItem2_Click(object sender, EventArgs e)
	{
		try
		{
			string text = dgv6.Rows[idx].Cells[0].Value.ToString();
			Process.Start("http://guba.eastmoney.com/list," + text + ".html");
		}
		catch
		{
		}
	}

	private void 龙虎榜ToolStripMenuItem2_Click(object sender, EventArgs e)
	{
		zqdmClass.dt = dti1.Value.ToString("yyyy-MM-dd");
		try
		{
			zqdmClass.code = dgv6.Rows[idx].Cells[0].Value.ToString();
			zqdmClass.name = dgv6.Rows[idx].Cells[1].Value.ToString();
			Form4 form = new Form4();
			form.Owner = (Form)(object)this;
			form.ShowDialog();
		}
		catch
		{
		}
	}

	private void dgv7_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
	{
		if (e.RowIndex >= 0 && e.Button == MouseButtons.Right)
		{
			idx = dgv7.CurrentRow.Index;
		}
	}

	private void 东财股吧ToolStripMenuItem3_Click(object sender, EventArgs e)
	{
		try
		{
			string text = dgv7.Rows[idx].Cells[0].Value.ToString();
			Process.Start("http://guba.eastmoney.com/list," + text + ".html");
		}
		catch
		{
		}
	}

	private void 犀利猫涨停原因ToolStripMenuItem4_Click(object sender, EventArgs e)
	{
		try
		{
			zqdmClass.code = dgv7.Rows[idx].Cells[0].Value.ToString();
			Form6 form = new Form6();
			form.Owner = (Form)(object)this;
			form.ShowDialog();
		}
		catch
		{
		}
	}

	private void dgv7_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		dgv7.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
	}

	public string GetLongHuBang(string postDta)
	{
		HttpHelper httpHelper = new HttpHelper();
		HttpItem item = new HttpItem
		{
			URL = "http://page.tdx.com.cn:7615/TQLEX?Entry=CWServ.cfg_fx_yzlhb_lhb ",
			Method = "POST",
			Timeout = 100000,
			ReadWriteTimeout = 30000,
			IsToLower = false,
			Cookie = "",
			UserAgent = "Mozilla/5.0 (Linux; Android 7.1.2; SM-G973N Build/PPR1.190810.011; wv) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/92.0.4515.131 Mobile Safari/537.36;kaipanla 5.0.0.2",
			Accept = "application/json, text/javascript, */*; q=0.01",
			ContentType = "application/x-www-form-urlencoded",
			Referer = "http://page.tdx.com.cn:7615/site/kggx/tk_yzlhb_yz.html",
			Postdata = postDta,
			ResultType = ResultType.String,
			ProtocolVersion = HttpVersion.Version11
		};
		return httpHelper.GetHtml(item).Html;
	}

	private void button24_Click_1(object sender, EventArgs e)
	{
		if (!(((Control)(object)this).Text != "简单复盘"))
		{
			string text = dateTimePicker1.Value.ToString("yyyy-MM-dd");
			string pstD = "{\"Params\":[\"jm\",\"" + text + "\",\"jmr\",1]}";
			DataRun(pstD);
			DateTime dateTime = dateTimePicker1.Value.AddDays(-1.0);
			if (dateTime.DayOfWeek.ToString().Contains("Saturday"))
			{
				dateTime = dateTime.AddDays(-1.0);
			}
			if (dateTime.DayOfWeek.ToString().Contains("Sunday"))
			{
				dateTime = dateTime.AddDays(-2.0);
			}
			pstD = "{\"Params\":[\"jm\",\"" + dateTime.ToString("yyyy-MM-dd") + "\",\"jmr\",1]}";
			label6.Text = dateTime.ToString("yyyy-MM-dd");
			DataRun2(pstD);
			DateTime dateTime2 = dateTime.AddDays(-1.0);
			if (dateTime2.DayOfWeek.ToString().Contains("Saturday"))
			{
				dateTime2 = dateTime2.AddDays(-1.0);
			}
			if (dateTime2.DayOfWeek.ToString().Contains("Sunday"))
			{
				dateTime2 = dateTime2.AddDays(-2.0);
			}
			pstD = "{\"Params\":[\"jm\",\"" + dateTime2.ToString("yyyy-MM-dd") + "\",\"jmr\",1]}";
			label7.Text = dateTime2.ToString("yyyy-MM-dd");
			DataRun3(pstD);
			DateTime dateTime3 = dateTime2.AddDays(-1.0);
			if (dateTime3.DayOfWeek.ToString().Contains("Saturday"))
			{
				dateTime3 = dateTime3.AddDays(-1.0);
			}
			if (dateTime3.DayOfWeek.ToString().Contains("Sunday"))
			{
				dateTime3 = dateTime3.AddDays(-2.0);
			}
			pstD = "{\"Params\":[\"jm\",\"" + dateTime3.ToString("yyyy-MM-dd") + "\",\"jmr\",1]}";
			label8.Text = dateTime3.ToString("yyyy-MM-dd");
			DataRun4(pstD);
			DateTime dateTime4 = dateTime3.AddDays(-1.0);
			if (dateTime4.DayOfWeek.ToString().Contains("Saturday"))
			{
				dateTime4 = dateTime4.AddDays(-1.0);
			}
			if (dateTime4.DayOfWeek.ToString().Contains("Sunday"))
			{
				dateTime4 = dateTime4.AddDays(-2.0);
			}
			pstD = "{\"Params\":[\"jm\",\"" + dateTime4.ToString("yyyy-MM-dd") + "\",\"jmr\",1]}";
			label9.Text = dateTime4.ToString("yyyy-MM-dd");
			DataRun5(pstD);
			DateTime dateTime5 = dateTime4.AddDays(-1.0);
			if (dateTime5.DayOfWeek.ToString().Contains("Saturday"))
			{
				dateTime5 = dateTime5.AddDays(-1.0);
			}
			if (dateTime5.DayOfWeek.ToString().Contains("Sunday"))
			{
				dateTime5 = dateTime5.AddDays(-2.0);
			}
			pstD = "{\"Params\":[\"jm\",\"" + dateTime5.ToString("yyyy-MM-dd") + "\",\"jmr\",1]}";
			label10.Text = dateTime5.ToString("yyyy-MM-dd");
			DataRun6(pstD);
			button26.Enabled = true;
			button27.Enabled = true;
		}
	}

	private void DataRun(string pstD)
	{
		Hdgv1.Rows.Clear();
		string longHuBang = GetLongHuBang(pstD);
		if (longHuBang.Length > 170)
		{
			LHBJM.Root root = JsonConvert.DeserializeObject<LHBJM.Root>(longHuBang);
			int count = root.ResultSets[0].Content.Count;
			tsslbl5.Text = root.gfbb;
			for (int i = 0; i < count - 1; i++)
			{
				Hdgv1.Rows.Add();
				Hdgv1.Rows[i].Cells[0].Value = root.ResultSets[0].Content[i][1].ToString() + Environment.NewLine + root.ResultSets[0].Content[i][2].ToString();
				Hdgv1.Rows[i].Cells[1].Value = root.ResultSets[0].Content[i][5];
				string text = root.ResultSets[0].Content[i][6];
				if (text != null)
				{
					if (!(text.Substring(0, 1) != "-"))
					{
						Hdgv1.Rows[i].Cells[2].Value = text;
						Hdgv1.Rows[i].Cells[2].Style.ForeColor = Color.Green;
					}
					else
					{
						Hdgv1.Rows[i].Cells[2].Value = text;
						Hdgv1.Rows[i].Cells[2].Style.ForeColor = Color.Red;
					}
				}
				double num = Convert.ToDouble(root.ResultSets[0].Content[i][4]);
				if (Math.Abs(num) >= 100000000.0)
				{
					Hdgv1.Rows[i].Cells[3].Value = Math.Round(num * 1E-08, 2) + "亿";
					if (num <= 0.0)
					{
						Hdgv1.Rows[i].Cells[3].Style.ForeColor = Color.Green;
					}
					else
					{
						Hdgv1.Rows[i].Cells[3].Style.ForeColor = Color.Red;
					}
				}
				else
				{
					Hdgv1.Rows[i].Cells[3].Value = Math.Round(num * 0.0001, 0) + "万";
					if (!(num <= 0.0))
					{
						Hdgv1.Rows[i].Cells[3].Style.ForeColor = Color.Red;
					}
					else
					{
						Hdgv1.Rows[i].Cells[3].Style.ForeColor = Color.Green;
					}
				}
			}
		}
		GC.Collect();
	}

	private void DataRun2(string pstD)
	{
		Hdgv2.Rows.Clear();
		string longHuBang = GetLongHuBang(pstD);
		if (longHuBang.Length > 170)
		{
			LHBJM.Root root = JsonConvert.DeserializeObject<LHBJM.Root>(longHuBang);
			int count = root.ResultSets[0].Content.Count;
			for (int i = 0; i < count - 1; i++)
			{
				Hdgv2.Rows.Add();
				Hdgv2.Rows[i].Cells[0].Value = root.ResultSets[0].Content[i][1].ToString() + Environment.NewLine + root.ResultSets[0].Content[i][2].ToString();
				Hdgv2.Rows[i].Cells[1].Value = root.ResultSets[0].Content[i][5];
				string text = root.ResultSets[0].Content[i][6];
				if (text != null)
				{
					if (!(text.Substring(0, 1) != "-"))
					{
						Hdgv2.Rows[i].Cells[2].Value = text;
						Hdgv2.Rows[i].Cells[2].Style.ForeColor = Color.Green;
					}
					else
					{
						Hdgv2.Rows[i].Cells[2].Value = text;
						Hdgv2.Rows[i].Cells[2].Style.ForeColor = Color.Red;
					}
				}
				double num = Convert.ToDouble(root.ResultSets[0].Content[i][4]);
				if (Math.Abs(num) >= 100000000.0)
				{
					Hdgv2.Rows[i].Cells[3].Value = Math.Round(num * 1E-08, 2) + "亿";
					if (num <= 0.0)
					{
						Hdgv2.Rows[i].Cells[3].Style.ForeColor = Color.Green;
					}
					else
					{
						Hdgv2.Rows[i].Cells[3].Style.ForeColor = Color.Red;
					}
				}
				else
				{
					Hdgv2.Rows[i].Cells[3].Value = Math.Round(num * 0.0001, 0) + "万";
					if (num <= 0.0)
					{
						Hdgv2.Rows[i].Cells[3].Style.ForeColor = Color.Green;
					}
					else
					{
						Hdgv2.Rows[i].Cells[3].Style.ForeColor = Color.Red;
					}
				}
			}
		}
		GC.Collect();
	}

	private void DataRun3(string pstD)
	{
		Hdgv3.Rows.Clear();
		string longHuBang = GetLongHuBang(pstD);
		if (longHuBang.Length > 170)
		{
			LHBJM.Root root = JsonConvert.DeserializeObject<LHBJM.Root>(longHuBang);
			int count = root.ResultSets[0].Content.Count;
			for (int i = 0; i < count - 1; i++)
			{
				Hdgv3.Rows.Add();
				Hdgv3.Rows[i].Cells[0].Value = root.ResultSets[0].Content[i][1].ToString() + Environment.NewLine + root.ResultSets[0].Content[i][2].ToString();
				Hdgv3.Rows[i].Cells[1].Value = root.ResultSets[0].Content[i][5];
				string text = root.ResultSets[0].Content[i][6];
				if (text != null)
				{
					if (!(text.Substring(0, 1) != "-"))
					{
						Hdgv3.Rows[i].Cells[2].Value = text;
						Hdgv3.Rows[i].Cells[2].Style.ForeColor = Color.Green;
					}
					else
					{
						Hdgv3.Rows[i].Cells[2].Value = text;
						Hdgv3.Rows[i].Cells[2].Style.ForeColor = Color.Red;
					}
				}
				double num = Convert.ToDouble(root.ResultSets[0].Content[i][4]);
				if (Math.Abs(num) >= 100000000.0)
				{
					Hdgv3.Rows[i].Cells[3].Value = Math.Round(num * 1E-08, 2) + "亿";
					if (num <= 0.0)
					{
						Hdgv3.Rows[i].Cells[3].Style.ForeColor = Color.Green;
					}
					else
					{
						Hdgv3.Rows[i].Cells[3].Style.ForeColor = Color.Red;
					}
				}
				else
				{
					Hdgv3.Rows[i].Cells[3].Value = Math.Round(num * 0.0001, 0) + "万";
					if (!(num > 0.0))
					{
						Hdgv3.Rows[i].Cells[3].Style.ForeColor = Color.Green;
					}
					else
					{
						Hdgv3.Rows[i].Cells[3].Style.ForeColor = Color.Red;
					}
				}
			}
		}
		GC.Collect();
	}

	private void DataRun4(string pstD)
	{
		Hdgv4.Rows.Clear();
		string longHuBang = GetLongHuBang(pstD);
		if (longHuBang.Length > 170)
		{
			LHBJM.Root root = JsonConvert.DeserializeObject<LHBJM.Root>(longHuBang);
			int count = root.ResultSets[0].Content.Count;
			for (int i = 0; i < count - 1; i++)
			{
				Hdgv4.Rows.Add();
				Hdgv4.Rows[i].Cells[0].Value = root.ResultSets[0].Content[i][1].ToString() + Environment.NewLine + root.ResultSets[0].Content[i][2].ToString();
				Hdgv4.Rows[i].Cells[1].Value = root.ResultSets[0].Content[i][5];
				string text = root.ResultSets[0].Content[i][6];
				if (text != null)
				{
					if (text.Substring(0, 1) != "-")
					{
						Hdgv4.Rows[i].Cells[2].Value = text;
						Hdgv4.Rows[i].Cells[2].Style.ForeColor = Color.Red;
					}
					else
					{
						Hdgv4.Rows[i].Cells[2].Value = text;
						Hdgv4.Rows[i].Cells[2].Style.ForeColor = Color.Green;
					}
				}
				double num = Convert.ToDouble(root.ResultSets[0].Content[i][4]);
				if (Math.Abs(num) >= 100000000.0)
				{
					Hdgv4.Rows[i].Cells[3].Value = Math.Round(num * 1E-08, 2) + "亿";
					if (num <= 0.0)
					{
						Hdgv4.Rows[i].Cells[3].Style.ForeColor = Color.Green;
					}
					else
					{
						Hdgv4.Rows[i].Cells[3].Style.ForeColor = Color.Red;
					}
				}
				else
				{
					Hdgv4.Rows[i].Cells[3].Value = Math.Round(num * 0.0001, 0) + "万";
					if (num <= 0.0)
					{
						Hdgv4.Rows[i].Cells[3].Style.ForeColor = Color.Green;
					}
					else
					{
						Hdgv4.Rows[i].Cells[3].Style.ForeColor = Color.Red;
					}
				}
			}
		}
		GC.Collect();
	}

	private void DataRun5(string pstD)
	{
		Hdgv5.Rows.Clear();
		string longHuBang = GetLongHuBang(pstD);
		if (longHuBang.Length > 170)
		{
			LHBJM.Root root = JsonConvert.DeserializeObject<LHBJM.Root>(longHuBang);
			int count = root.ResultSets[0].Content.Count;
			for (int i = 0; i < count - 1; i++)
			{
				Hdgv5.Rows.Add();
				Hdgv5.Rows[i].Cells[0].Value = root.ResultSets[0].Content[i][1].ToString() + Environment.NewLine + root.ResultSets[0].Content[i][2].ToString();
				Hdgv5.Rows[i].Cells[1].Value = root.ResultSets[0].Content[i][5];
				string text = root.ResultSets[0].Content[i][6];
				if (text != null)
				{
					if (!(text.Substring(0, 1) != "-"))
					{
						Hdgv5.Rows[i].Cells[2].Value = text;
						Hdgv5.Rows[i].Cells[2].Style.ForeColor = Color.Green;
					}
					else
					{
						Hdgv5.Rows[i].Cells[2].Value = text;
						Hdgv5.Rows[i].Cells[2].Style.ForeColor = Color.Red;
					}
				}
				double num = Convert.ToDouble(root.ResultSets[0].Content[i][4]);
				if (!(Math.Abs(num) >= 100000000.0))
				{
					Hdgv5.Rows[i].Cells[3].Value = Math.Round(num * 0.0001, 0) + "万";
					if (num <= 0.0)
					{
						Hdgv5.Rows[i].Cells[3].Style.ForeColor = Color.Green;
					}
					else
					{
						Hdgv5.Rows[i].Cells[3].Style.ForeColor = Color.Red;
					}
				}
				else
				{
					Hdgv5.Rows[i].Cells[3].Value = Math.Round(num * 1E-08, 2) + "亿";
					if (num <= 0.0)
					{
						Hdgv5.Rows[i].Cells[3].Style.ForeColor = Color.Green;
					}
					else
					{
						Hdgv5.Rows[i].Cells[3].Style.ForeColor = Color.Red;
					}
				}
			}
		}
		GC.Collect();
	}

	private void DataRun6(string pstD)
	{
		Hdgv6.Rows.Clear();
		string longHuBang = GetLongHuBang(pstD);
		if (longHuBang.Length > 170)
		{
			LHBJM.Root root = JsonConvert.DeserializeObject<LHBJM.Root>(longHuBang);
			int count = root.ResultSets[0].Content.Count;
			for (int i = 0; i < count - 1; i++)
			{
				Hdgv6.Rows.Add();
				Hdgv6.Rows[i].Cells[0].Value = root.ResultSets[0].Content[i][1].ToString() + Environment.NewLine + root.ResultSets[0].Content[i][2].ToString();
				Hdgv6.Rows[i].Cells[1].Value = root.ResultSets[0].Content[i][5];
				string text = root.ResultSets[0].Content[i][6];
				if (text != null)
				{
					if (text.Substring(0, 1) != "-")
					{
						Hdgv6.Rows[i].Cells[2].Value = text;
						Hdgv6.Rows[i].Cells[2].Style.ForeColor = Color.Red;
					}
					else
					{
						Hdgv6.Rows[i].Cells[2].Value = text;
						Hdgv6.Rows[i].Cells[2].Style.ForeColor = Color.Green;
					}
				}
				double num = Convert.ToDouble(root.ResultSets[0].Content[i][4]);
				if (!(Math.Abs(num) >= 100000000.0))
				{
					Hdgv6.Rows[i].Cells[3].Value = Math.Round(num * 0.0001, 0) + "万";
					if (num <= 0.0)
					{
						Hdgv6.Rows[i].Cells[3].Style.ForeColor = Color.Green;
					}
					else
					{
						Hdgv6.Rows[i].Cells[3].Style.ForeColor = Color.Red;
					}
				}
				else
				{
					Hdgv6.Rows[i].Cells[3].Value = Math.Round(num * 1E-08, 2) + "亿";
					if (num <= 0.0)
					{
						Hdgv6.Rows[i].Cells[3].Style.ForeColor = Color.Green;
					}
					else
					{
						Hdgv6.Rows[i].Cells[3].Style.ForeColor = Color.Red;
					}
				}
			}
		}
		GC.Collect();
	}

	private void button26_Click(object sender, EventArgs e)
	{
		button26.Enabled = false;
		dateTimePicker1.Value = dateTimePicker1.Value.AddDays(-1.0);
		if (dateTimePicker1.Value.DayOfWeek.ToString().Contains("Saturday"))
		{
			dateTimePicker1.Value = dateTimePicker1.Value.AddDays(-1.0);
		}
		if (dateTimePicker1.Value.DayOfWeek.ToString().Contains("Sunday"))
		{
			dateTimePicker1.Value = dateTimePicker1.Value.AddDays(-2.0);
		}
		button24.PerformClick();
	}

	private void button27_Click(object sender, EventArgs e)
	{
		button27.Enabled = false;
		dateTimePicker1.Value = dateTimePicker1.Value.AddDays(1.0);
		if (dateTimePicker1.Value.DayOfWeek.ToString().Contains("Saturday"))
		{
			dateTimePicker1.Value = dateTimePicker1.Value.AddDays(2.0);
		}
		if (dateTimePicker1.Value.DayOfWeek.ToString().Contains("Sunday"))
		{
			dateTimePicker1.Value = dateTimePicker1.Value.AddDays(1.0);
		}
		button24.PerformClick();
	}

	private void Hdgv1_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = Hdgv1.CurrentRow.Index;
		string obj = Hdgv1.Rows[index].Cells[0].Value.ToString();
		Hdgv1.Rows[index].Selected = true;
		Hdgv2.ClearSelection();
		Hdgv3.ClearSelection();
		Hdgv4.ClearSelection();
		Hdgv5.ClearSelection();
		Hdgv6.ClearSelection();
		foreach (DataGridViewRow item in (IEnumerable)Hdgv2.Rows)
		{
			if (item.Cells[0].Value.Equals(obj))
			{
				int rowIndex = item.Cells[0].RowIndex;
				Hdgv2.CurrentCell = Hdgv2.Rows[rowIndex].Cells[0];
				Hdgv2.Rows[rowIndex].Selected = true;
			}
		}
		foreach (DataGridViewRow item2 in (IEnumerable)Hdgv3.Rows)
		{
			if (item2.Cells[0].Value.Equals(obj))
			{
				int rowIndex2 = item2.Cells[0].RowIndex;
				Hdgv3.CurrentCell = Hdgv3.Rows[rowIndex2].Cells[0];
				Hdgv3.Rows[rowIndex2].Selected = true;
			}
		}
		foreach (DataGridViewRow item3 in (IEnumerable)Hdgv4.Rows)
		{
			if (item3.Cells[0].Value.Equals(obj))
			{
				int rowIndex3 = item3.Cells[0].RowIndex;
				Hdgv4.Rows[rowIndex3].Selected = true;
				Hdgv4.CurrentCell = Hdgv4.Rows[rowIndex3].Cells[0];
			}
		}
		foreach (DataGridViewRow item4 in (IEnumerable)Hdgv5.Rows)
		{
			if (item4.Cells[0].Value.Equals(obj))
			{
				int rowIndex4 = item4.Cells[0].RowIndex;
				Hdgv5.Rows[rowIndex4].Selected = true;
				Hdgv5.CurrentCell = Hdgv5.Rows[rowIndex4].Cells[0];
			}
		}
		foreach (DataGridViewRow item5 in (IEnumerable)Hdgv6.Rows)
		{
			if (item5.Cells[0].Value.Equals(obj))
			{
				int rowIndex5 = item5.Cells[0].RowIndex;
				Hdgv6.Rows[rowIndex5].Selected = true;
				Hdgv6.CurrentCell = Hdgv6.Rows[rowIndex5].Cells[0];
			}
		}
	}

	private void Hdgv2_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = Hdgv2.CurrentRow.Index;
		string obj = Hdgv2.Rows[index].Cells[0].Value.ToString();
		Hdgv2.Rows[index].Selected = true;
		Hdgv1.ClearSelection();
		Hdgv3.ClearSelection();
		Hdgv4.ClearSelection();
		Hdgv5.ClearSelection();
		Hdgv6.ClearSelection();
		foreach (DataGridViewRow item in (IEnumerable)Hdgv1.Rows)
		{
			if (item.Cells[0].Value.Equals(obj))
			{
				int rowIndex = item.Cells[0].RowIndex;
				Hdgv1.CurrentCell = Hdgv1.Rows[rowIndex].Cells[0];
				Hdgv1.Rows[rowIndex].Selected = true;
			}
		}
		foreach (DataGridViewRow item2 in (IEnumerable)Hdgv3.Rows)
		{
			if (item2.Cells[0].Value.Equals(obj))
			{
				int rowIndex2 = item2.Cells[0].RowIndex;
				Hdgv3.CurrentCell = Hdgv3.Rows[rowIndex2].Cells[0];
				Hdgv3.Rows[rowIndex2].Selected = true;
			}
		}
		foreach (DataGridViewRow item3 in (IEnumerable)Hdgv4.Rows)
		{
			if (item3.Cells[0].Value.Equals(obj))
			{
				int rowIndex3 = item3.Cells[0].RowIndex;
				Hdgv4.Rows[rowIndex3].Selected = true;
				Hdgv4.CurrentCell = Hdgv4.Rows[rowIndex3].Cells[0];
			}
		}
		foreach (DataGridViewRow item4 in (IEnumerable)Hdgv5.Rows)
		{
			if (item4.Cells[0].Value.Equals(obj))
			{
				int rowIndex4 = item4.Cells[0].RowIndex;
				Hdgv5.Rows[rowIndex4].Selected = true;
				Hdgv5.CurrentCell = Hdgv5.Rows[rowIndex4].Cells[0];
			}
		}
		foreach (DataGridViewRow item5 in (IEnumerable)Hdgv6.Rows)
		{
			if (item5.Cells[0].Value.Equals(obj))
			{
				int rowIndex5 = item5.Cells[0].RowIndex;
				Hdgv6.Rows[rowIndex5].Selected = true;
				Hdgv6.CurrentCell = Hdgv6.Rows[rowIndex5].Cells[0];
			}
		}
	}

	private void Hdgv3_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = Hdgv3.CurrentRow.Index;
		string obj = Hdgv3.Rows[index].Cells[0].Value.ToString();
		Hdgv3.Rows[index].Selected = true;
		Hdgv1.ClearSelection();
		Hdgv2.ClearSelection();
		Hdgv4.ClearSelection();
		Hdgv5.ClearSelection();
		Hdgv6.ClearSelection();
		foreach (DataGridViewRow item in (IEnumerable)Hdgv1.Rows)
		{
			if (item.Cells[0].Value.Equals(obj))
			{
				int rowIndex = item.Cells[0].RowIndex;
				Hdgv1.CurrentCell = Hdgv1.Rows[rowIndex].Cells[0];
				Hdgv1.Rows[rowIndex].Selected = true;
			}
		}
		foreach (DataGridViewRow item2 in (IEnumerable)Hdgv2.Rows)
		{
			if (item2.Cells[0].Value.Equals(obj))
			{
				int rowIndex2 = item2.Cells[0].RowIndex;
				Hdgv2.CurrentCell = Hdgv2.Rows[rowIndex2].Cells[0];
				Hdgv2.Rows[rowIndex2].Selected = true;
			}
		}
		foreach (DataGridViewRow item3 in (IEnumerable)Hdgv4.Rows)
		{
			if (item3.Cells[0].Value.Equals(obj))
			{
				int rowIndex3 = item3.Cells[0].RowIndex;
				Hdgv4.Rows[rowIndex3].Selected = true;
				Hdgv4.CurrentCell = Hdgv4.Rows[rowIndex3].Cells[0];
			}
		}
		foreach (DataGridViewRow item4 in (IEnumerable)Hdgv5.Rows)
		{
			if (item4.Cells[0].Value.Equals(obj))
			{
				int rowIndex4 = item4.Cells[0].RowIndex;
				Hdgv5.Rows[rowIndex4].Selected = true;
				Hdgv5.CurrentCell = Hdgv5.Rows[rowIndex4].Cells[0];
			}
		}
		foreach (DataGridViewRow item5 in (IEnumerable)Hdgv6.Rows)
		{
			if (item5.Cells[0].Value.Equals(obj))
			{
				int rowIndex5 = item5.Cells[0].RowIndex;
				Hdgv6.Rows[rowIndex5].Selected = true;
				Hdgv6.CurrentCell = Hdgv6.Rows[rowIndex5].Cells[0];
			}
		}
	}

	private void Hdgv4_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = Hdgv4.CurrentRow.Index;
		string obj = Hdgv4.Rows[index].Cells[0].Value.ToString();
		Hdgv4.Rows[index].Selected = true;
		Hdgv1.ClearSelection();
		Hdgv2.ClearSelection();
		Hdgv3.ClearSelection();
		Hdgv5.ClearSelection();
		Hdgv6.ClearSelection();
		foreach (DataGridViewRow item in (IEnumerable)Hdgv1.Rows)
		{
			if (item.Cells[0].Value.Equals(obj))
			{
				int rowIndex = item.Cells[0].RowIndex;
				Hdgv1.CurrentCell = Hdgv1.Rows[rowIndex].Cells[0];
				Hdgv1.Rows[rowIndex].Selected = true;
			}
		}
		foreach (DataGridViewRow item2 in (IEnumerable)Hdgv2.Rows)
		{
			if (item2.Cells[0].Value.Equals(obj))
			{
				int rowIndex2 = item2.Cells[0].RowIndex;
				Hdgv2.CurrentCell = Hdgv2.Rows[rowIndex2].Cells[0];
				Hdgv2.Rows[rowIndex2].Selected = true;
			}
		}
		foreach (DataGridViewRow item3 in (IEnumerable)Hdgv3.Rows)
		{
			if (item3.Cells[0].Value.Equals(obj))
			{
				int rowIndex3 = item3.Cells[0].RowIndex;
				Hdgv3.Rows[rowIndex3].Selected = true;
				Hdgv3.CurrentCell = Hdgv3.Rows[rowIndex3].Cells[0];
			}
		}
		foreach (DataGridViewRow item4 in (IEnumerable)Hdgv5.Rows)
		{
			if (item4.Cells[0].Value.Equals(obj))
			{
				int rowIndex4 = item4.Cells[0].RowIndex;
				Hdgv5.Rows[rowIndex4].Selected = true;
				Hdgv5.CurrentCell = Hdgv5.Rows[rowIndex4].Cells[0];
			}
		}
		foreach (DataGridViewRow item5 in (IEnumerable)Hdgv6.Rows)
		{
			if (item5.Cells[0].Value.Equals(obj))
			{
				int rowIndex5 = item5.Cells[0].RowIndex;
				Hdgv6.Rows[rowIndex5].Selected = true;
				Hdgv6.CurrentCell = Hdgv6.Rows[rowIndex5].Cells[0];
			}
		}
	}

	private void Hdgv5_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = Hdgv5.CurrentRow.Index;
		string obj = Hdgv5.Rows[index].Cells[0].Value.ToString();
		Hdgv5.Rows[index].Selected = true;
		Hdgv1.ClearSelection();
		Hdgv2.ClearSelection();
		Hdgv4.ClearSelection();
		Hdgv3.ClearSelection();
		Hdgv6.ClearSelection();
		foreach (DataGridViewRow item in (IEnumerable)Hdgv1.Rows)
		{
			if (item.Cells[0].Value.Equals(obj))
			{
				int rowIndex = item.Cells[0].RowIndex;
				Hdgv1.CurrentCell = Hdgv1.Rows[rowIndex].Cells[0];
				Hdgv1.Rows[rowIndex].Selected = true;
			}
		}
		foreach (DataGridViewRow item2 in (IEnumerable)Hdgv2.Rows)
		{
			if (item2.Cells[0].Value.Equals(obj))
			{
				int rowIndex2 = item2.Cells[0].RowIndex;
				Hdgv2.CurrentCell = Hdgv2.Rows[rowIndex2].Cells[0];
				Hdgv2.Rows[rowIndex2].Selected = true;
			}
		}
		foreach (DataGridViewRow item3 in (IEnumerable)Hdgv3.Rows)
		{
			if (item3.Cells[0].Value.Equals(obj))
			{
				int rowIndex3 = item3.Cells[0].RowIndex;
				Hdgv3.Rows[rowIndex3].Selected = true;
				Hdgv3.CurrentCell = Hdgv3.Rows[rowIndex3].Cells[0];
			}
		}
		foreach (DataGridViewRow item4 in (IEnumerable)Hdgv4.Rows)
		{
			if (item4.Cells[0].Value.Equals(obj))
			{
				int rowIndex4 = item4.Cells[0].RowIndex;
				Hdgv4.Rows[rowIndex4].Selected = true;
				Hdgv4.CurrentCell = Hdgv4.Rows[rowIndex4].Cells[0];
			}
		}
		foreach (DataGridViewRow item5 in (IEnumerable)Hdgv6.Rows)
		{
			if (item5.Cells[0].Value.Equals(obj))
			{
				int rowIndex5 = item5.Cells[0].RowIndex;
				Hdgv6.Rows[rowIndex5].Selected = true;
				Hdgv6.CurrentCell = Hdgv6.Rows[rowIndex5].Cells[0];
			}
		}
	}

	private void Hdgv6_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = Hdgv6.CurrentRow.Index;
		string obj = Hdgv6.Rows[index].Cells[0].Value.ToString();
		Hdgv6.Rows[index].Selected = true;
		Hdgv1.ClearSelection();
		Hdgv2.ClearSelection();
		Hdgv3.ClearSelection();
		Hdgv4.ClearSelection();
		Hdgv5.ClearSelection();
		foreach (DataGridViewRow item in (IEnumerable)Hdgv1.Rows)
		{
			if (item.Cells[0].Value.Equals(obj))
			{
				int rowIndex = item.Cells[0].RowIndex;
				Hdgv1.CurrentCell = Hdgv1.Rows[rowIndex].Cells[0];
				Hdgv1.Rows[rowIndex].Selected = true;
			}
		}
		foreach (DataGridViewRow item2 in (IEnumerable)Hdgv2.Rows)
		{
			if (item2.Cells[0].Value.Equals(obj))
			{
				int rowIndex2 = item2.Cells[0].RowIndex;
				Hdgv2.CurrentCell = Hdgv2.Rows[rowIndex2].Cells[0];
				Hdgv2.Rows[rowIndex2].Selected = true;
			}
		}
		foreach (DataGridViewRow item3 in (IEnumerable)Hdgv3.Rows)
		{
			if (item3.Cells[0].Value.Equals(obj))
			{
				int rowIndex3 = item3.Cells[0].RowIndex;
				Hdgv3.Rows[rowIndex3].Selected = true;
				Hdgv3.CurrentCell = Hdgv3.Rows[rowIndex3].Cells[0];
			}
		}
		foreach (DataGridViewRow item4 in (IEnumerable)Hdgv4.Rows)
		{
			if (item4.Cells[0].Value.Equals(obj))
			{
				int rowIndex4 = item4.Cells[0].RowIndex;
				Hdgv4.Rows[rowIndex4].Selected = true;
				Hdgv4.CurrentCell = Hdgv4.Rows[rowIndex4].Cells[0];
			}
		}
		foreach (DataGridViewRow item5 in (IEnumerable)Hdgv5.Rows)
		{
			if (item5.Cells[0].Value.Equals(obj))
			{
				int rowIndex5 = item5.Cells[0].RowIndex;
				Hdgv5.Rows[rowIndex5].Selected = true;
				Hdgv5.CurrentCell = Hdgv5.Rows[rowIndex5].Cells[0];
			}
		}
	}

	private void Hdgv1_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
	{
		e.Row.HeaderCell.Value = $"{e.Row.Index + 1}";
	}

	private void Hdgv2_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
	{
		e.Row.HeaderCell.Value = $"{e.Row.Index + 1}";
	}

	private void Hdgv3_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
	{
		e.Row.HeaderCell.Value = $"{e.Row.Index + 1}";
	}

	private void Hdgv4_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
	{
		e.Row.HeaderCell.Value = $"{e.Row.Index + 1}";
	}

	private void Hdgv5_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
	{
		e.Row.HeaderCell.Value = $"{e.Row.Index + 1}";
	}

	private void Hdgv6_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void Hdgv6_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
	{
		e.Row.HeaderCell.Value = $"{e.Row.Index + 1}";
	}

	private void 东财股吧ToolStripMenuItem4_Click(object sender, EventArgs e)
	{
		try
		{
			string text = dgv9.Rows[idx].Cells[1].Value.ToString();
			Process.Start("http://guba.eastmoney.com/list," + text + ".html");
		}
		catch
		{
		}
	}

	private void 龙虎榜ToolStripMenuItem3_Click(object sender, EventArgs e)
	{
		zqdmClass.dt = dti1.Value.ToString("yyyy-MM-dd");
		try
		{
			zqdmClass.code = dgv9.Rows[idx].Cells[1].Value.ToString();
			zqdmClass.name = dgv9.Rows[idx].Cells[2].Value.ToString();
			Form4 form = new Form4();
			form.Owner = (Form)(object)this;
			form.Show();
		}
		catch
		{
		}
	}

	private void dgv9_MouseDown(object sender, MouseEventArgs e)
	{
	}

	private void dgv9_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
	{
		if (e.RowIndex >= 0 && e.Button == MouseButtons.Right)
		{
			idx = dgv9.CurrentRow.Index;
		}
	}

	private void Hdgv1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = Hdgv1.CurrentRow.Index;
		int length = Hdgv1.Rows[index].Cells[0].Value.ToString().Length;
		string code = Hdgv1.Rows[index].Cells[0].Value.ToString().Substring(length - 6, 6);
		LD(code);
	}

	private void Hdgv2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = Hdgv2.CurrentRow.Index;
		int length = Hdgv2.Rows[index].Cells[0].Value.ToString().Length;
		string code = Hdgv2.Rows[index].Cells[0].Value.ToString().Substring(length - 6, 6);
		LD(code);
	}

	private void Hdgv3_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = Hdgv3.CurrentRow.Index;
		int length = Hdgv3.Rows[index].Cells[0].Value.ToString().Length;
		string code = Hdgv3.Rows[index].Cells[0].Value.ToString().Substring(length - 6, 6);
		LD(code);
	}

	private void Hdgv4_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = Hdgv4.CurrentRow.Index;
		int length = Hdgv4.Rows[index].Cells[0].Value.ToString().Length;
		string code = Hdgv4.Rows[index].Cells[0].Value.ToString().Substring(length - 6, 6);
		LD(code);
	}

	private void Hdgv5_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = Hdgv5.CurrentRow.Index;
		int length = Hdgv5.Rows[index].Cells[0].Value.ToString().Length;
		string code = Hdgv5.Rows[index].Cells[0].Value.ToString().Substring(length - 6, 6);
		LD(code);
	}

	private void Hdgv6_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = Hdgv6.CurrentRow.Index;
		int length = Hdgv6.Rows[index].Cells[0].Value.ToString().Length;
		string code = Hdgv6.Rows[index].Cells[0].Value.ToString().Substring(length - 6, 6);
		LD(code);
	}

	private void 龙虎榜ToolStripMenuItem4_Click(object sender, EventArgs e)
	{
		zqdmClass.dt = dateTimePicker1.Value.ToString("yyyy-MM-dd");
		try
		{
			string text = Hdgv1.Rows[idx].Cells[0].Value.ToString();
			int length = text.Length;
			text.Substring(length - 6, 6);
			zqdmClass.code = text.Substring(length - 6, 6);
			zqdmClass.name = text.Substring(0, length - 6);
			Form4 form = new Form4();
			form.Owner = (Form)(object)this;
			form.ShowDialog();
		}
		catch
		{
		}
	}

	private void Hdgv1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
	{
		if (e.RowIndex >= 0 && e.Button == MouseButtons.Right)
		{
			idx = Hdgv1.CurrentRow.Index;
		}
	}

	private void button28_Click(object sender, EventArgs e)
	{
		dti1.Value = dti1.Value.AddDays(-1.0);
	}

	private void button29_Click(object sender, EventArgs e)
	{
		if (dti1.Value.DayOfWeek.ToString().Contains("Friday"))
		{
			dti1.Value = dti1.Value.AddDays(3.0);
		}
		else
		{
			dti1.Value = dti1.Value.AddDays(1.0);
		}
	}

	private void buttonX14_Click_1(object sender, EventArgs e)
	{
		dateTimeInput1.Value = dateTimeInput1.Value.AddDays(-1.0);
	}

	private void buttonX15_Click_1(object sender, EventArgs e)
	{
		if (dateTimeInput1.Value.DayOfWeek.ToString().Contains("Friday"))
		{
			dateTimeInput1.Value = dateTimeInput1.Value.AddDays(3.0);
		}
		else
		{
			dateTimeInput1.Value = dateTimeInput1.Value.AddDays(1.0);
		}
	}

	private void button30_Click(object sender, EventArgs e)
	{
		yss();
	}

	private void yss()
	{
		dgv9.ClearSelection();
		if (!int.TryParse(textBox3.Text, out var _))
		{
			try
			{
				if (textBox3.Text.Length <= 5)
				{
					string text = textBox3.Text.ToUpper();
					for (int i = 0; i < dgv9.Rows.Count; i++)
					{
						if (dgv9.Rows[i].Cells[2].Value != null && ConvToPinYin(dgv9.Rows[i].Cells[2].Value.ToString()) == text)
						{
							dgv9.Rows[i].Selected = true;
							textBox3.Text = "";
							break;
						}
					}
				}
				return;
			}
			catch
			{
				return;
			}
		}
		int num = 0;
		while (true)
		{
			if (num < dgv9.Rows.Count)
			{
				if (dgv9.Rows[num].Cells[1].Value.ToString() == textBox3.Text)
				{
					break;
				}
				num++;
				continue;
			}
			return;
		}
		dgv9.Rows[num].Selected = true;
		textBox3.Text = "";
	}

	private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\r')
		{
			yss();
		}
	}

	private void textBox3_TextChanged(object sender, EventArgs e)
	{
	}

	private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\r')
		{
			ysss();
		}
	}

	private void ysss()
	{
		Hdgv1.ClearSelection();
		if (int.TryParse(textBox4.Text, out var _))
		{
			int num = 0;
			while (true)
			{
				if (num >= Hdgv1.Rows.Count)
				{
					return;
				}
				string text = Hdgv1.Rows[num].Cells[0].Value.ToString();
				int length = text.Length;
				if (text.Substring(length - 6, 6) == textBox4.Text)
				{
					break;
				}
				num++;
			}
			Hdgv1.Rows[num].Selected = true;
			textBox4.Text = "";
			return;
		}
		try
		{
			if (textBox4.Text.Length > 5)
			{
				return;
			}
			string text2 = textBox4.Text.ToUpper();
			int num2 = 0;
			while (true)
			{
				if (num2 >= Hdgv1.Rows.Count)
				{
					return;
				}
				string text3 = Hdgv1.Rows[num2].Cells[0].Value.ToString();
				int length2 = text3.Length;
				text3 = text3.Substring(0, length2 - 6);
				if (text3 != null && ConvToPinYin(text3) == text2)
				{
					break;
				}
				num2++;
			}
			Hdgv1.Rows[num2].Selected = true;
			textBox4.Text = "";
		}
		catch
		{
		}
	}

	private void textBox4_Click(object sender, EventArgs e)
	{
		textBox4.Text = "";
	}

	private void textBox3_Click(object sender, EventArgs e)
	{
		textBox3.Text = "";
	}

	public string method_2(string postDta)
	{
		HttpHelper httpHelper = new HttpHelper();
		HttpItem item = new HttpItem
		{
			URL = "https://apphq.longhuvip.com/w1/api/index.php",
			Method = "POST",
			Timeout = 100000,
			ReadWriteTimeout = 30000,
			IsToLower = false,
			Cookie = "",
			UserAgent = "Mozilla/5.0 (Windows NT 6.1; WOW64; rv:18.0) Gecko/20100101 Firefox/18.0",
			Accept = "text/html, application/xhtml+xml, */*",
			ContentType = "application/x-www-form-urlencoded",
			Referer = "apphq.longhuvip.com",
			Postdata = postDta,
			ResultType = ResultType.String,
			ProtocolVersion = HttpVersion.Version11
		};
		return httpHelper.GetHtml(item).Html;
	}

	public string method_3(string postDta)
	{
		HttpHelper httpHelper = new HttpHelper();
		HttpItem item = new HttpItem
		{
			URL = "https://apphis.longhuvip.com/w1/api/index.php",
			Method = "POST",
			Timeout = 100000,
			ReadWriteTimeout = 30000,
			IsToLower = false,
			Cookie = "",
			UserAgent = "Mozilla/5.0 (Windows NT 6.1; WOW64; rv:18.0) Gecko/20100101 Firefox/18.0",
			Accept = "text/html, application/xhtml+xml, */*",
			ContentType = "application/x-www-form-urlencoded",
			Referer = "apphis.longhuvip.com",
			Postdata = postDta,
			ResultType = ResultType.String,
			ProtocolVersion = HttpVersion.Version11
		};
		return httpHelper.GetHtml(item).Html;
	}

	private string GetGL(string StrName)
	{
		string text = "";
		string postDta = "a=GetStockIDPlate&apiv=w28&Type=2&c=StockL2Data&StockID=" + StrName + "&PhoneOSNew=1&";
		jxglClass.Root root = JsonConvert.DeserializeObject<jxglClass.Root>(method_2(postDta));
		for (int i = 0; i < root.ListJX.Count; i++)
		{
			text = text + root.ListJX[i][1] + ",";
		}
		return text;
	}

	private void button34_Click(object sender, EventArgs e)
	{
		if (textBox1.Text == "" || dgv11.Rows.Count < 1)
		{
			MessageBox.Show("表格中没有数据或者没有设置通达信路径。", " 简单复盘提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (Directory.Exists(textBox1.Text + "\\T0002"))
		{
			string text = textBox1.Text + "\\T0002\\mark.dat";
			string text2 = textBox1.Text + "\\T0002\\mark.ini";
			if (!File.Exists(text))
			{
				MessageBox.Show("没有找到文件，将自动创建新文件。", "简单复盘提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				File.Create(text).Close();
				File.Copy(text, text2, overwrite: true);
			}
			else
			{
				File.Copy(text, text2, overwrite: true);
			}
			try
			{
				iniFiles iniFiles2 = new iniFiles(text2);
				if (!iniFiles2.ExistINIFile())
				{
					MessageBox.Show("文件不存在！", " 简单复盘提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					string text3 = "";
					for (int i = 0; i < dgv11.Rows.Count; i++)
					{
						if (dgv11.Rows[i].Cells[0].Value != null)
						{
							string text4 = dgv11.Rows[i].Cells[0].Value.ToString();
							text3 = dgv11.Rows[i].Cells[8].Value.ToString();
							string value = dgv11.Rows[i].Cells[9].Value.ToString();
							if (!(text4.Substring(0, 1) == "6"))
							{
								iniFiles2.IniWriteValue("MARK", "00" + text4, "7");
								iniFiles2.IniWriteValue("TIP", "00" + text4, value);
								iniFiles2.IniWriteValue("TIPWORD", "00" + text4, text3);
								iniFiles2.IniWriteValue("TIPCOLOR", "00" + text4, "16048642");
								iniFiles2.IniWriteValue("TIME", "00" + text4, dti1.Value.ToString("yyyyMMdd"));
							}
							else
							{
								iniFiles2.IniWriteValue("MARK", "01" + text4, "7");
								iniFiles2.IniWriteValue("TIP", "01" + text4, value);
								iniFiles2.IniWriteValue("TIPWORD", "01" + text4, text3);
								iniFiles2.IniWriteValue("TIPCOLOR", "01" + text4, "16048642");
								iniFiles2.IniWriteValue("TIME", "01" + text4, dti1.Value.ToString("yyyyMMdd"));
							}
						}
					}
				}
				if (File.Exists(text))
				{
					File.Copy(text2, text, overwrite: true);
					File.Delete(text2);
				}
			}
			catch
			{
			}
			MessageBox.Show("操作完成。", " 简单复盘提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			MessageBox.Show("错误的通达信目录！请检查后重新设置。", "简单复盘提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void buttonX16_Click_1(object sender, EventArgs e)
	{
		if (textBox1.Text == "" || ((DataGridView)(object)dGVX1).Rows.Count < 1)
		{
			MessageBox.Show("表格中没有数据或者没有设置通达信路径。", " 简单复盘提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else if (Directory.Exists(textBox1.Text + "\\T0002"))
		{
			string text = textBox1.Text + "\\T0002\\mark.dat";
			string text2 = textBox1.Text + "\\T0002\\mark.ini";
			if (File.Exists(text))
			{
				File.Copy(text, text2, overwrite: true);
			}
			else
			{
				MessageBox.Show("没有找到文件，将自动创建新文件。", " 简单复盘提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				File.Create(text).Close();
				File.Copy(text, text2, overwrite: true);
			}
			try
			{
				iniFiles iniFiles2 = new iniFiles(text2);
				if (!iniFiles2.ExistINIFile())
				{
					MessageBox.Show("文件不存在！", " 简单复盘提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					string text3 = "";
					for (int i = 0; i < ((DataGridView)(object)dGVX1).Rows.Count; i++)
					{
						if (((DataGridView)(object)dGVX1).Rows[i].Cells[0].Value != null)
						{
							string text4 = ((DataGridView)(object)dGVX1).Rows[i].Cells[0].Value.ToString();
							text3 = ((DataGridView)(object)dGVX1).Rows[i].Cells[4].Value.ToString();
							if (!(text4.Substring(0, 1) == "6"))
							{
								iniFiles2.IniWriteValue("MARK", "00" + text4, "7");
								iniFiles2.IniWriteValue("TIPWORD", "00" + text4, text3);
								iniFiles2.IniWriteValue("TIPCOLOR", "00" + text4, "16048642");
								iniFiles2.IniWriteValue("TIME", "00" + text4, dti1.Value.ToString("yyyyMMdd"));
							}
							else
							{
								iniFiles2.IniWriteValue("MARK", "01" + text4, "7");
								iniFiles2.IniWriteValue("TIPWORD", "01" + text4, text3);
								iniFiles2.IniWriteValue("TIPCOLOR", "01" + text4, "16048642");
								iniFiles2.IniWriteValue("TIME", "01" + text4, dti1.Value.ToString("yyyyMMdd"));
							}
						}
					}
				}
				if (File.Exists(text))
				{
					File.Copy(text2, text, overwrite: true);
					File.Delete(text2);
				}
			}
			catch
			{
			}
			MessageBox.Show("操作完成。", " 简单复盘提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			MessageBox.Show("错误的通达信目录！请检查后重新设置。", " 简单复盘提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void lbl1_Click(object sender, EventArgs e)
	{
	}

	private void lbl5_Click(object sender, EventArgs e)
	{
	}

	private void webBrowser11_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
	{
	}

	private void setTaskAtFixedTime()
	{
		_ = DateTime.Now;
		_ = DateTime.Now;
		new System.Threading.Timer(doat1AM).Change(10000, -1);
	}

	private static void doat1AM(object state)
	{
		Process.Start("cmd.exe", "/cshutdown -s -t 0");
	}

	private void button36_Click(object sender, EventArgs e)
	{
	}

	private void button36_Click_1(object sender, EventArgs e)
	{
		if (tms)
		{
			((Form)this).TopMost = true;
			tms = false;
			button36.Text = "取消置顶";
			button36.BackColor = Color.Cyan;
		}
		else
		{
			((Form)this).TopMost = false;
			tms = true;
			button36.Text = "窗口置顶";
			button36.BackColor = Color.WhiteSmoke;
		}
	}

	private void dataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void ZQxyTU(string tuDate)
	{
		string postDta = "a=GetMoneyDetail&apiv=w28&c=Emotion&PhoneOSNew=1&Day=" + tuDate + "&";
		JsonConvert.DeserializeObject<TuClass1.Root>(method_3(postDta));
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Expected O, but got Unknown
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Expected O, but got Unknown
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Expected O, but got Unknown
		//IL_0629: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Expected O, but got Unknown
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Expected O, but got Unknown
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Expected O, but got Unknown
		//IL_070b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0715: Expected O, but got Unknown
		//IL_0721: Unknown result type (might be due to invalid IL or missing references)
		//IL_072b: Expected O, but got Unknown
		//IL_0758: Unknown result type (might be due to invalid IL or missing references)
		//IL_0762: Expected O, but got Unknown
		//IL_0763: Unknown result type (might be due to invalid IL or missing references)
		//IL_076d: Expected O, but got Unknown
		//IL_076e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0778: Expected O, but got Unknown
		//IL_0779: Unknown result type (might be due to invalid IL or missing references)
		//IL_0783: Expected O, but got Unknown
		//IL_078f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0799: Expected O, but got Unknown
		//IL_079a: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a4: Expected O, but got Unknown
		//IL_07a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07af: Expected O, but got Unknown
		//IL_07b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ba: Expected O, but got Unknown
		//IL_07c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d0: Expected O, but got Unknown
		//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07db: Expected O, but got Unknown
		//IL_07dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e6: Expected O, but got Unknown
		//IL_07e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f1: Expected O, but got Unknown
		//IL_07f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fc: Expected O, but got Unknown
		//IL_07fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0807: Expected O, but got Unknown
		//IL_0808: Unknown result type (might be due to invalid IL or missing references)
		//IL_0812: Expected O, but got Unknown
		//IL_0813: Unknown result type (might be due to invalid IL or missing references)
		//IL_081d: Expected O, but got Unknown
		//IL_081e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0828: Expected O, but got Unknown
		//IL_0829: Unknown result type (might be due to invalid IL or missing references)
		//IL_0833: Expected O, but got Unknown
		//IL_0834: Unknown result type (might be due to invalid IL or missing references)
		//IL_083e: Expected O, but got Unknown
		//IL_083f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0849: Expected O, but got Unknown
		//IL_084a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0854: Expected O, but got Unknown
		//IL_0de2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dec: Expected O, but got Unknown
		//IL_0ded: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df7: Expected O, but got Unknown
		//IL_0e0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e18: Expected O, but got Unknown
		//IL_0e19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e23: Expected O, but got Unknown
		//IL_0e24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2e: Expected O, but got Unknown
		//IL_0e2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e39: Expected O, but got Unknown
		//IL_0e3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e44: Expected O, but got Unknown
		//IL_0e45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4f: Expected O, but got Unknown
		//IL_0e50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5a: Expected O, but got Unknown
		//IL_0e5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e65: Expected O, but got Unknown
		//IL_0e66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e70: Expected O, but got Unknown
		//IL_0e71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7b: Expected O, but got Unknown
		//IL_0e7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e86: Expected O, but got Unknown
		//IL_0e87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e91: Expected O, but got Unknown
		//IL_0e92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9c: Expected O, but got Unknown
		//IL_0e9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea7: Expected O, but got Unknown
		//IL_0f16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f20: Expected O, but got Unknown
		//IL_0f21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2b: Expected O, but got Unknown
		//IL_0f2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f36: Expected O, but got Unknown
		//IL_0f37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f41: Expected O, but got Unknown
		//IL_0f42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4c: Expected O, but got Unknown
		//IL_0f4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f57: Expected O, but got Unknown
		//IL_0f58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f62: Expected O, but got Unknown
		//IL_0f63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6d: Expected O, but got Unknown
		//IL_0f6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f78: Expected O, but got Unknown
		//IL_106b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1075: Expected O, but got Unknown
		//IL_1097: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a1: Expected O, but got Unknown
		//IL_115d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1167: Expected O, but got Unknown
		//IL_1168: Unknown result type (might be due to invalid IL or missing references)
		//IL_1172: Expected O, but got Unknown
		//IL_1173: Unknown result type (might be due to invalid IL or missing references)
		//IL_117d: Expected O, but got Unknown
		//IL_2544: Unknown result type (might be due to invalid IL or missing references)
		//IL_254e: Expected O, but got Unknown
		//IL_25b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_25ba: Expected O, but got Unknown
		//IL_2604: Unknown result type (might be due to invalid IL or missing references)
		components = new Container();
		DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(Form1));
		DataGridViewCellStyle dataGridViewCellStyle16 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle17 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle18 = new DataGridViewCellStyle();
		ChartArea chartArea = new ChartArea();
		Legend legend = new Legend();
		Series series = new Series();
		DataGridViewCellStyle dataGridViewCellStyle19 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle20 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle21 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle22 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle23 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle24 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle25 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle26 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle27 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle28 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle29 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle30 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle31 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle32 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle33 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle34 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle35 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle36 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle37 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle38 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle39 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle40 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle41 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle42 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle43 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle44 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle45 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle46 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle47 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle48 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle49 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle50 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle51 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle52 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle53 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle54 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle55 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle56 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle57 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle58 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle59 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle60 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle61 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle62 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle63 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle64 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle65 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle66 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle67 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle68 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle69 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle70 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle71 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle72 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle73 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle74 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle75 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle76 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle77 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle78 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle79 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle80 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle81 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle82 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle83 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle84 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle85 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle86 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle87 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle88 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle89 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle90 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle91 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle92 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle93 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle94 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle95 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle96 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle97 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle98 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle99 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle100 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle101 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle102 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle103 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle104 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle105 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle106 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle107 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle108 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle109 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle110 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle111 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle112 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle113 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle114 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle115 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle116 = new DataGridViewCellStyle();
		DataGridViewCellStyle dataGridViewCellStyle117 = new DataGridViewCellStyle();
		lbl1 = new Label();
		contextMenuStrip1 = new ContextMenuStrip(components);
		进股吧ToolStripMenuItem = new ToolStripMenuItem();
		同花顺F10ToolStripMenuItem = new ToolStripMenuItem();
		龙虎榜ToolStripMenuItem = new ToolStripMenuItem();
		contextMenuStrip2 = new ContextMenuStrip(components);
		设置字体红色ToolStripMenuItem = new ToolStripMenuItem();
		设置字体ToolStripMenuItem = new ToolStripMenuItem();
		checkBox4 = new CheckBox();
		statusStrip1 = new StatusStrip();
		tsslbl1 = new ToolStripStatusLabel();
		tsslbl2 = new ToolStripStatusLabel();
		tsslbl7 = new ToolStripStatusLabel();
		tsslbl5 = new ToolStripStatusLabel();
		tsslbl4 = new ToolStripStatusLabel();
		tsslbl6 = new ToolStripStatusLabel();
		tsPrg1 = new ToolStripProgressBar();
		toolStripStatusLabel1 = new ToolStripStatusLabel();
		toolStripStatusLabel2 = new ToolStripStatusLabel();
		btn3 = new Button();
		btn4 = new Button();
		lbl2 = new Label();
		lbl3 = new Label();
		lbl4 = new Label();
		btn5 = new Button();
		dti1 = new DateTimeInput();
		styleManager1 = new StyleManager(components);
		timer1 = new System.Windows.Forms.Timer(components);
		toolTip1 = new ToolTip(components);
		button4 = new Button();
		pictureBox1 = new PictureBox();
		textBoxX_0 = new TextBoxX();
		dgv1 = new DataGridView();
		Column1 = new DataGridViewTextBoxColumn();
		Column2 = new DataGridViewTextBoxColumn();
		Column3 = new DataGridViewTextBoxColumn();
		Column4 = new DataGridViewTextBoxColumn();
		Column6 = new DataGridViewTextBoxColumn();
		Column29 = new DataGridViewTextBoxColumn();
		Column7 = new DataGridViewTextBoxColumn();
		Column8 = new DataGridViewTextBoxColumn();
		Column9 = new DataGridViewTextBoxColumn();
		Column10 = new DataGridViewTextBoxColumn();
		Column11 = new DataGridViewTextBoxColumn();
		Column12 = new DataGridViewTextBoxColumn();
		Column13 = new DataGridViewTextBoxColumn();
		Column14 = new DataGridViewTextBoxColumn();
		Column5 = new DataGridViewTextBoxColumn();
		Column15 = new DataGridViewTextBoxColumn();
		btn2 = new Button();
		btn1 = new Button();
		button3 = new Button();
		button8 = new Button();
		checkBox2 = new CheckBox();
		button12 = new Button();
		checkBox3 = new CheckBox();
		checkBox5 = new CheckBox();
		checkBox6 = new CheckBox();
		textBox1 = new TextBox();
		button16 = new Button();
		button17 = new Button();
		button23 = new Button();
		labelX1 = new LabelX();
		tabPage9 = new TabPage();
		button30 = new Button();
		textBox3 = new TextBox();
		label13 = new Label();
		label12 = new Label();
		label11 = new Label();
		richTextBoxEx3 = new RichTextBoxEx();
		dgv9 = new DataGridView();
		Column58 = new DataGridViewTextBoxColumn();
		Column59 = new DataGridViewTextBoxColumn();
		Column60 = new DataGridViewTextBoxColumn();
		Column61 = new DataGridViewTextBoxColumn();
		Column62 = new DataGridViewTextBoxColumn();
		contextMenuStrip7 = new ContextMenuStrip(components);
		东财股吧ToolStripMenuItem4 = new ToolStripMenuItem();
		龙虎榜ToolStripMenuItem3 = new ToolStripMenuItem();
		buttonX7 = new ButtonX();
		panel11 = new Panel();
		webBrowser8 = new WebBrowser();
		buttonX6 = new ButtonX();
		tabPage8 = new TabPage();
		buttonX_6 = new ButtonX();
		checkBox7 = new CheckBox();
		panel9 = new Panel();
		webBrowser7 = new WebBrowser();
		chart1 = new Chart();
		dGVX2 = new DataGridViewX();
		buttonX4 = new ButtonX();
		buttonX2 = new ButtonX();
		dGVX1 = new DataGridViewX();
		tabPage7 = new TabPage();
		buttonX5 = new ButtonX();
		buttonX3 = new ButtonX();
		richTextBoxEx2 = new RichTextBoxEx();
		panelEx1 = new PanelEx();
		webBrowser6 = new WebBrowser();
		buttonX1 = new ButtonX();
		richTextBoxEx1 = new RichTextBoxEx();
		sGC1 = new SuperGridControl();
		gridColumn1 = new GridColumn();
		gridColumn2 = new GridColumn();
		gridColumn3 = new GridColumn();
		gridColumn4 = new GridColumn();
		gridColumn5 = new GridColumn();
		gridColumn6 = new GridColumn();
		gridColumn7 = new GridColumn();
		gridColumn8 = new GridColumn();
		gridColumn9 = new GridColumn();
		gridColumn10 = new GridColumn();
		tabPage6 = new TabPage();
		splitContainer6 = new SplitContainer();
		button19 = new Button();
		radioButton5 = new RadioButton();
		button7 = new Button();
		panel7 = new Panel();
		webBrowser4 = new WebBrowser();
		dgv8 = new DataGridView();
		Column49 = new DataGridViewTextBoxColumn();
		Column50 = new DataGridViewTextBoxColumn();
		Column51 = new DataGridViewTextBoxColumn();
		Column52 = new DataGridViewTextBoxColumn();
		Column53 = new DataGridViewTextBoxColumn();
		Column54 = new DataGridViewTextBoxColumn();
		Column55 = new DataGridViewTextBoxColumn();
		Column56 = new DataGridViewTextBoxColumn();
		Column57 = new DataGridViewTextBoxColumn();
		contextMenuStrip4 = new ContextMenuStrip(components);
		东财股吧ToolStripMenuItem1 = new ToolStripMenuItem();
		龙虎榜ToolStripMenuItem1 = new ToolStripMenuItem();
		tabPage5 = new TabPage();
		splitContainer5 = new SplitContainer();
		button18 = new Button();
		radioButton3 = new RadioButton();
		button6 = new Button();
		panel6 = new Panel();
		webBrowser3 = new WebBrowser();
		dgv7 = new DataGridView();
		Column37 = new DataGridViewTextBoxColumn();
		Column38 = new DataGridViewTextBoxColumn();
		Column39 = new DataGridViewTextBoxColumn();
		Column40 = new DataGridViewTextBoxColumn();
		Column41 = new DataGridViewTextBoxColumn();
		Column42 = new DataGridViewTextBoxColumn();
		Column43 = new DataGridViewTextBoxColumn();
		Column44 = new DataGridViewTextBoxColumn();
		Column45 = new DataGridViewTextBoxColumn();
		Column46 = new DataGridViewTextBoxColumn();
		Column47 = new DataGridViewTextBoxColumn();
		Column48 = new DataGridViewTextBoxColumn();
		contextMenuStrip6 = new ContextMenuStrip(components);
		东财股吧ToolStripMenuItem3 = new ToolStripMenuItem();
		tabPage4 = new TabPage();
		splitContainer4 = new SplitContainer();
		button9 = new Button();
		label3 = new Label();
		button5 = new Button();
		panel8 = new Panel();
		webBrowser5 = new WebBrowser();
		dgv6 = new DataGridView();
		Column30 = new DataGridViewTextBoxColumn();
		Column31 = new DataGridViewTextBoxColumn();
		Column32 = new DataGridViewTextBoxColumn();
		Column33 = new DataGridViewTextBoxColumn();
		Column34 = new DataGridViewTextBoxColumn();
		Column35 = new DataGridViewTextBoxColumn();
		Column36 = new DataGridViewTextBoxColumn();
		contextMenuStrip5 = new ContextMenuStrip(components);
		东财股吧ToolStripMenuItem2 = new ToolStripMenuItem();
		龙虎榜ToolStripMenuItem2 = new ToolStripMenuItem();
		tabPage3 = new TabPage();
		panel3 = new Panel();
		label2 = new Label();
		label1 = new Label();
		dgv5 = new DataGridView();
		Column24 = new DataGridViewTextBoxColumn();
		Column25 = new DataGridViewTextBoxColumn();
		Column26 = new DataGridViewTextBoxColumn();
		Column27 = new DataGridViewTextBoxColumn();
		Column28 = new DataGridViewTextBoxColumn();
		dgv4 = new DataGridView();
		Column19 = new DataGridViewTextBoxColumn();
		Column20 = new DataGridViewTextBoxColumn();
		Column21 = new DataGridViewTextBoxColumn();
		Column22 = new DataGridViewTextBoxColumn();
		Column23 = new DataGridViewTextBoxColumn();
		button2 = new Button();
		tabPage2 = new TabPage();
		panel2 = new Panel();
		button25 = new Button();
		button20 = new Button();
		button13 = new Button();
		radioButton2 = new RadioButton();
		button1 = new Button();
		splitContainer3 = new SplitContainer();
		panel5 = new Panel();
		webBrowser2 = new WebBrowser();
		dgv3 = new DataGridView();
		dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn12 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn13 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn15 = new DataGridViewTextBoxColumn();
		contextMenuStrip3 = new ContextMenuStrip(components);
		东财股吧ToolStripMenuItem = new ToolStripMenuItem();
		同花顺F10ToolStripMenuItem1 = new ToolStripMenuItem();
		richTextBox2 = new RichTextBox();
		tabPage1 = new TabPage();
		panel1 = new Panel();
		button36 = new Button();
		textBox2 = new TextBox();
		panel10 = new Panel();
		radioButton4 = new RadioButton();
		radioButton1 = new RadioButton();
		label5 = new Label();
		comboBox1 = new ComboBox();
		button15 = new Button();
		checkBox1 = new CheckBox();
		splitContainer1 = new SplitContainer();
		splitContainer2 = new SplitContainer();
		panel4 = new Panel();
		webBrowser1 = new WebBrowser();
		dgv2 = new DataGridView();
		Column16 = new DataGridViewTextBoxColumn();
		Column17 = new DataGridViewTextBoxColumn();
		Column18 = new DataGridViewTextBoxColumn();
		rtxt1 = new RichTextBox();
		tabControl1 = new TabControl();
		tabPage_0 = new TabPage();
		groupPanel1 = new GroupPanel();
		labelX13 = new LabelX();
		radioButton7 = new RadioButton();
		radioButton6 = new RadioButton();
		buttonX_3 = new ButtonX();
		labelX12 = new LabelX();
		labelX11 = new LabelX();
		textBoxX_1 = new TextBoxX();
		textBoxX_2 = new TextBoxX();
		textBoxX_3 = new TextBoxX();
		textBoxX_4 = new TextBoxX();
		labelX10 = new LabelX();
		labelX9 = new LabelX();
		labelX8 = new LabelX();
		labelX7 = new LabelX();
		labelX6 = new LabelX();
		labelX5 = new LabelX();
		panelEx2 = new PanelEx();
		dataGridView2 = new DataGridView();
		Column75 = new DataGridViewTextBoxColumn();
		Column76 = new DataGridViewTextBoxColumn();
		Column77 = new DataGridViewTextBoxColumn();
		Column78 = new DataGridViewTextBoxColumn();
		Column79 = new DataGridViewTextBoxColumn();
		Column80 = new DataGridViewTextBoxColumn();
		Column81 = new DataGridViewTextBoxColumn();
		Column82 = new DataGridViewTextBoxColumn();
		dataGridView1 = new DataGridView();
		panelEx3 = new PanelEx();
		buttonX_4 = new ButtonX();
		buttonX_5 = new ButtonX();
		dateTimeInput2 = new DateTimeInput();
		dateTimeInput1 = new DateTimeInput();
		buttonX9 = new ButtonX();
		buttonX8 = new ButtonX();
		labelX3 = new LabelX();
		labelX2 = new LabelX();
		tabPage_1 = new TabPage();
		toolStrip1 = new ToolStrip();
		toolStripTextBox1 = new ToolStripTextBox();
		toolStripButton15 = new ToolStripButton();
		toolStripSeparator2 = new ToolStripSeparator();
		toolStripButton1 = new ToolStripButton();
		toolStripButton2 = new ToolStripButton();
		toolStripButton3 = new ToolStripButton();
		toolStripButton4 = new ToolStripButton();
		toolStripSeparator1 = new ToolStripSeparator();
		toolStripButton5 = new ToolStripButton();
		toolStripButton6 = new ToolStripButton();
		toolStripButton7 = new ToolStripButton();
		toolStripButton11 = new ToolStripButton();
		toolStripButton12 = new ToolStripButton();
		toolStripButton13 = new ToolStripButton();
		toolStripButton14 = new ToolStripButton();
		toolStripButton16 = new ToolStripButton();
		toolStripButton17 = new ToolStripButton();
		webBrowser9 = new WebBrowser();
		tabPage_2 = new TabPage();
		splitContainer7 = new SplitContainer();
		buttonX_0 = new ButtonX();
		webBrowser10 = new WebBrowser();
		tabPage_3 = new TabPage();
		button34 = new Button();
		checkBoxX_0 = new CheckBoxX();
		label4 = new Label();
		splitContainer8 = new SplitContainer();
		splitContainer9 = new SplitContainer();
		dgv11 = new DataGridView();
		Column63 = new DataGridViewTextBoxColumn();
		Column64 = new DataGridViewTextBoxColumn();
		Column65 = new DataGridViewTextBoxColumn();
		Column66 = new DataGridViewTextBoxColumn();
		Column67 = new DataGridViewTextBoxColumn();
		Column68 = new DataGridViewTextBoxColumn();
		Column69 = new DataGridViewTextBoxColumn();
		Column70 = new DataGridViewTextBoxColumn();
		Column71 = new DataGridViewTextBoxColumn();
		Column72 = new DataGridViewTextBoxColumn();
		dgv12 = new DataGridView();
		Column73 = new DataGridViewTextBoxColumn();
		Column74 = new DataGridViewTextBoxColumn();
		ritBox1 = new RichTextBoxEx();
		buttonX_1 = new ButtonX();
		buttonX_2 = new ButtonX();
		tabPage_4 = new TabPage();
		button31 = new Button();
		textBox4 = new TextBox();
		Hdgv6 = new DataGridView();
		dataGridViewTextBoxColumn30 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn31 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn32 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn33 = new DataGridViewTextBoxColumn();
		Hdgv5 = new DataGridView();
		dataGridViewTextBoxColumn26 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn27 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn28 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn29 = new DataGridViewTextBoxColumn();
		Hdgv4 = new DataGridView();
		dataGridViewTextBoxColumn22 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn23 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn24 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn25 = new DataGridViewTextBoxColumn();
		Hdgv3 = new DataGridView();
		dataGridViewTextBoxColumn18 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn19 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn20 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn21 = new DataGridViewTextBoxColumn();
		Hdgv2 = new DataGridView();
		dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn14 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn16 = new DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn17 = new DataGridViewTextBoxColumn();
		button27 = new Button();
		button26 = new Button();
		dateTimePicker1 = new DateTimePicker();
		button24 = new Button();
		Hdgv1 = new DataGridView();
		Column83 = new DataGridViewTextBoxColumn();
		Column84 = new DataGridViewTextBoxColumn();
		Column85 = new DataGridViewTextBoxColumn();
		Column86 = new DataGridViewTextBoxColumn();
		contextMenuStrip8 = new ContextMenuStrip(components);
		龙虎榜ToolStripMenuItem4 = new ToolStripMenuItem();
		label10 = new Label();
		label9 = new Label();
		label8 = new Label();
		label7 = new Label();
		label6 = new Label();
		button28 = new Button();
		button29 = new Button();
		timer2 = new System.Windows.Forms.Timer(components);
		lbl5 = new Label();
		timer3 = new System.Windows.Forms.Timer(components);
		contextMenuStrip1.SuspendLayout();
		contextMenuStrip2.SuspendLayout();
		statusStrip1.SuspendLayout();
		((ISupportInitialize)dti1).BeginInit();
		((ISupportInitialize)pictureBox1).BeginInit();
		((ISupportInitialize)dgv1).BeginInit();
		tabPage9.SuspendLayout();
		((ISupportInitialize)dgv9).BeginInit();
		contextMenuStrip7.SuspendLayout();
		panel11.SuspendLayout();
		tabPage8.SuspendLayout();
		panel9.SuspendLayout();
		((ISupportInitialize)chart1).BeginInit();
		((ISupportInitialize)dGVX2).BeginInit();
		((ISupportInitialize)dGVX1).BeginInit();
		tabPage7.SuspendLayout();
		((Control)(object)panelEx1).SuspendLayout();
		tabPage6.SuspendLayout();
		((ISupportInitialize)splitContainer6).BeginInit();
		splitContainer6.Panel1.SuspendLayout();
		splitContainer6.Panel2.SuspendLayout();
		splitContainer6.SuspendLayout();
		panel7.SuspendLayout();
		((ISupportInitialize)dgv8).BeginInit();
		contextMenuStrip4.SuspendLayout();
		tabPage5.SuspendLayout();
		((ISupportInitialize)splitContainer5).BeginInit();
		splitContainer5.Panel1.SuspendLayout();
		splitContainer5.Panel2.SuspendLayout();
		splitContainer5.SuspendLayout();
		panel6.SuspendLayout();
		((ISupportInitialize)dgv7).BeginInit();
		contextMenuStrip6.SuspendLayout();
		tabPage4.SuspendLayout();
		((ISupportInitialize)splitContainer4).BeginInit();
		splitContainer4.Panel1.SuspendLayout();
		splitContainer4.Panel2.SuspendLayout();
		splitContainer4.SuspendLayout();
		panel8.SuspendLayout();
		((ISupportInitialize)dgv6).BeginInit();
		contextMenuStrip5.SuspendLayout();
		tabPage3.SuspendLayout();
		panel3.SuspendLayout();
		((ISupportInitialize)dgv5).BeginInit();
		((ISupportInitialize)dgv4).BeginInit();
		tabPage2.SuspendLayout();
		panel2.SuspendLayout();
		((ISupportInitialize)splitContainer3).BeginInit();
		splitContainer3.Panel1.SuspendLayout();
		splitContainer3.Panel2.SuspendLayout();
		splitContainer3.SuspendLayout();
		panel5.SuspendLayout();
		((ISupportInitialize)dgv3).BeginInit();
		contextMenuStrip3.SuspendLayout();
		tabPage1.SuspendLayout();
		panel1.SuspendLayout();
		panel10.SuspendLayout();
		((ISupportInitialize)splitContainer1).BeginInit();
		splitContainer1.Panel1.SuspendLayout();
		splitContainer1.Panel2.SuspendLayout();
		splitContainer1.SuspendLayout();
		((ISupportInitialize)splitContainer2).BeginInit();
		splitContainer2.Panel1.SuspendLayout();
		splitContainer2.Panel2.SuspendLayout();
		splitContainer2.SuspendLayout();
		panel4.SuspendLayout();
		((ISupportInitialize)dgv2).BeginInit();
		tabControl1.SuspendLayout();
		tabPage_0.SuspendLayout();
		((Control)(object)groupPanel1).SuspendLayout();
		((Control)(object)panelEx2).SuspendLayout();
		((ISupportInitialize)dataGridView2).BeginInit();
		((ISupportInitialize)dataGridView1).BeginInit();
		((Control)(object)panelEx3).SuspendLayout();
		((ISupportInitialize)dateTimeInput2).BeginInit();
		((ISupportInitialize)dateTimeInput1).BeginInit();
		tabPage_1.SuspendLayout();
		toolStrip1.SuspendLayout();
		tabPage_2.SuspendLayout();
		((ISupportInitialize)splitContainer7).BeginInit();
		splitContainer7.Panel1.SuspendLayout();
		splitContainer7.Panel2.SuspendLayout();
		splitContainer7.SuspendLayout();
		tabPage_3.SuspendLayout();
		((ISupportInitialize)splitContainer8).BeginInit();
		splitContainer8.Panel1.SuspendLayout();
		splitContainer8.Panel2.SuspendLayout();
		splitContainer8.SuspendLayout();
		((ISupportInitialize)splitContainer9).BeginInit();
		splitContainer9.Panel1.SuspendLayout();
		splitContainer9.Panel2.SuspendLayout();
		splitContainer9.SuspendLayout();
		((ISupportInitialize)dgv11).BeginInit();
		((ISupportInitialize)dgv12).BeginInit();
		tabPage_4.SuspendLayout();
		((ISupportInitialize)Hdgv6).BeginInit();
		((ISupportInitialize)Hdgv5).BeginInit();
		((ISupportInitialize)Hdgv4).BeginInit();
		((ISupportInitialize)Hdgv3).BeginInit();
		((ISupportInitialize)Hdgv2).BeginInit();
		((ISupportInitialize)Hdgv1).BeginInit();
		contextMenuStrip8.SuspendLayout();
		((Control)this).SuspendLayout();
		lbl1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		lbl1.BackColor = Color.Transparent;
		lbl1.BorderStyle = BorderStyle.Fixed3D;
		lbl1.FlatStyle = FlatStyle.Flat;
		lbl1.Location = new Point(3, 1);
		lbl1.Margin = new Padding(2, 0, 2, 0);
		lbl1.Name = "lbl1";
		lbl1.Size = new Size(1145, 40);
		lbl1.TabIndex = 2;
		lbl1.Click += lbl1_Click;
		contextMenuStrip1.Items.AddRange(new ToolStripItem[3] { 进股吧ToolStripMenuItem, 同花顺F10ToolStripMenuItem, 龙虎榜ToolStripMenuItem });
		contextMenuStrip1.Name = "contextMenuStrip1";
		contextMenuStrip1.Size = new Size(133, 70);
		进股吧ToolStripMenuItem.Name = "进股吧ToolStripMenuItem";
		进股吧ToolStripMenuItem.Size = new Size(132, 22);
		进股吧ToolStripMenuItem.Text = "东财股吧";
		进股吧ToolStripMenuItem.Click += 进股吧ToolStripMenuItem_Click;
		同花顺F10ToolStripMenuItem.Name = "同花顺F10ToolStripMenuItem";
		同花顺F10ToolStripMenuItem.Size = new Size(132, 22);
		同花顺F10ToolStripMenuItem.Text = "同花顺F10";
		同花顺F10ToolStripMenuItem.Click += 同花顺F10ToolStripMenuItem_Click;
		龙虎榜ToolStripMenuItem.Name = "龙虎榜ToolStripMenuItem";
		龙虎榜ToolStripMenuItem.Size = new Size(132, 22);
		龙虎榜ToolStripMenuItem.Text = "龙虎榜";
		龙虎榜ToolStripMenuItem.Click += 龙虎榜ToolStripMenuItem_Click;
		contextMenuStrip2.Items.AddRange(new ToolStripItem[2] { 设置字体红色ToolStripMenuItem, 设置字体ToolStripMenuItem });
		contextMenuStrip2.Name = "contextMenuStrip2";
		contextMenuStrip2.Size = new Size(149, 48);
		设置字体红色ToolStripMenuItem.Name = "设置字体红色ToolStripMenuItem";
		设置字体红色ToolStripMenuItem.Size = new Size(148, 22);
		设置字体红色ToolStripMenuItem.Text = "设置字体";
		设置字体红色ToolStripMenuItem.Click += 设置字体红色ToolStripMenuItem_Click;
		设置字体ToolStripMenuItem.Name = "设置字体ToolStripMenuItem";
		设置字体ToolStripMenuItem.Size = new Size(148, 22);
		设置字体ToolStripMenuItem.Text = "设置字体颜色";
		设置字体ToolStripMenuItem.Click += 设置字体ToolStripMenuItem_Click;
		checkBox4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		checkBox4.AutoSize = true;
		checkBox4.Location = new Point(653, 14);
		checkBox4.Margin = new Padding(2);
		checkBox4.Name = "checkBox4";
		checkBox4.Size = new Size(72, 16);
		checkBox4.TabIndex = 15;
		checkBox4.Text = "不看ST股";
		toolTip1.SetToolTip(checkBox4, "不想复盘ST股时，可勾选。");
		checkBox4.UseVisualStyleBackColor = true;
		checkBox4.CheckedChanged += checkBox4_CheckedChanged;
		statusStrip1.AutoSize = false;
		statusStrip1.BackColor = Color.Transparent;
		statusStrip1.Items.AddRange(new ToolStripItem[9] { tsslbl1, tsslbl2, tsslbl7, tsslbl5, tsslbl4, tsslbl6, tsPrg1, toolStripStatusLabel1, toolStripStatusLabel2 });
		statusStrip1.Location = new Point(0, 608);
		statusStrip1.Name = "statusStrip1";
		statusStrip1.Padding = new Padding(1, 0, 10, 0);
		statusStrip1.Size = new Size(1151, 28);
		statusStrip1.Stretch = false;
		statusStrip1.TabIndex = 4;
		statusStrip1.Text = "statusStrip1";
		tsslbl1.Name = "tsslbl1";
		tsslbl1.Size = new Size(59, 23);
		tsslbl1.Text = "联动程序:";
		tsslbl2.Name = "tsslbl2";
		tsslbl2.Size = new Size(0, 23);
		tsslbl7.AutoSize = false;
		tsslbl7.Name = "tsslbl7";
		tsslbl7.Size = new Size(150, 23);
		tsslbl7.Text = "H:";
		tsslbl7.TextAlign = ContentAlignment.MiddleLeft;
		tsslbl5.Name = "tsslbl5";
		tsslbl5.Size = new Size(73, 23);
		tsslbl5.Text = "By:小心为炒";
		tsslbl4.AutoSize = false;
		tsslbl4.Name = "tsslbl4";
		tsslbl4.Size = new Size(167, 23);
		tsslbl4.Text = " ";
		tsslbl6.Name = "tsslbl6";
		tsslbl6.Size = new Size(172, 23);
		tsslbl6.Text = "\u3000  股市有风险，投资需谨慎！";
		tsPrg1.Name = "tsPrg1";
		tsPrg1.Size = new Size(120, 22);
		toolStripStatusLabel1.IsLink = true;
		toolStripStatusLabel1.Name = "toolStripStatusLabel1";
		toolStripStatusLabel1.Size = new Size(32, 23);
		toolStripStatusLabel1.Text = "联系";
		toolStripStatusLabel1.Click += toolStripStatusLabel1_Click;
		toolStripStatusLabel2.Name = "toolStripStatusLabel2";
		toolStripStatusLabel2.Size = new Size(118, 23);
		toolStripStatusLabel2.Text = "2026.12修复免费版-飞歌   ";
		btn3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		btn3.BackColor = Color.Transparent;
		btn3.FlatStyle = FlatStyle.Flat;
		btn3.Location = new Point(976, 10);
		btn3.Margin = new Padding(2);
		btn3.Name = "btn3";
		btn3.Size = new Size(79, 22);
		btn3.TabIndex = 6;
		btn3.Text = "关于 设置";
		toolTip1.SetToolTip(btn3, "联动设置。");
		btn3.UseVisualStyleBackColor = false;
		btn3.Click += btn3_Click;
		btn4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		btn4.BackColor = Color.Transparent;
		btn4.FlatStyle = FlatStyle.Flat;
		btn4.Location = new Point(1058, 10);
		btn4.Margin = new Padding(2);
		btn4.Name = "btn4";
		btn4.Size = new Size(79, 22);
		btn4.TabIndex = 7;
		btn4.Text = "退出";
		btn4.UseVisualStyleBackColor = false;
		btn4.Click += btn4_Click;
		lbl2.AutoSize = true;
		lbl2.BackColor = Color.Transparent;
		lbl2.Location = new Point(20, 15);
		lbl2.Margin = new Padding(2, 0, 2, 0);
		lbl2.Name = "lbl2";
		lbl2.Size = new Size(83, 12);
		lbl2.TabIndex = 9;
		lbl2.Text = "上涨 ：下跌：";
		lbl3.AutoSize = true;
		lbl3.BackColor = Color.Transparent;
		lbl3.Location = new Point(154, 15);
		lbl3.Margin = new Padding(2, 0, 2, 0);
		lbl3.Name = "lbl3";
		lbl3.Size = new Size(89, 12);
		lbl3.TabIndex = 10;
		lbl3.Text = "涨停：  跌停：";
		lbl3.Visible = false;
		lbl4.AutoSize = true;
		lbl4.BackColor = Color.Transparent;
		lbl4.Location = new Point(278, 15);
		lbl4.Margin = new Padding(2, 0, 2, 0);
		lbl4.Name = "lbl4";
		lbl4.Size = new Size(41, 12);
		lbl4.TabIndex = 11;
		lbl4.Text = "炸板：";
		lbl4.Visible = false;
		btn5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		btn5.BackColor = Color.Transparent;
		btn5.FlatStyle = FlatStyle.Flat;
		btn5.Location = new Point(894, 10);
		btn5.Margin = new Padding(2);
		btn5.Name = "btn5";
		btn5.Size = new Size(79, 22);
		btn5.TabIndex = 12;
		btn5.Text = "刷新设置";
		toolTip1.SetToolTip(btn5, "刷新设置，使刚设置的参数立即生效。");
		btn5.UseVisualStyleBackColor = false;
		btn5.Click += btn5_Click;
		((Control)(object)dti1).Anchor = AnchorStyles.Top | AnchorStyles.Right;
		((VisualControlBase)dti1).BackgroundStyle.Class = "DateTimeInputBackground";
		((VisualControlBase)dti1).BackgroundStyle.CornerType = (eCornerType)1;
		dti1.ButtonDropDown.Shortcut = (eShortcut)262184;
		dti1.ButtonDropDown.Visible = true;
		dti1.IsPopupCalendarOpen = false;
		((Control)(object)dti1).Location = new Point(757, 11);
		((Control)(object)dti1).Margin = new Padding(2);
		((CalendarBase)dti1.MonthCalendar).BackgroundStyle.CornerType = (eCornerType)1;
		dti1.MonthCalendar.CalendarDimensions = new Size(1, 1);
		dti1.MonthCalendar.Colors.Weekend.BackColor = Color.WhiteSmoke;
		dti1.MonthCalendar.Colors.Weekend.TextColor = SystemColors.ControlDark;
		dti1.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = (eColorSchemePart)1;
		dti1.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90;
		dti1.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = (eColorSchemePart)0;
		dti1.MonthCalendar.CommandsBackgroundStyle.BorderTop = (eStyleBorderType)1;
		dti1.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = (eColorSchemePart)8;
		dti1.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1;
		dti1.MonthCalendar.CommandsBackgroundStyle.CornerType = (eCornerType)1;
		dti1.MonthCalendar.DisplayMonth = new DateTime(2021, 4, 1, 0, 0, 0, 0);
		dti1.MonthCalendar.FirstDayOfWeek = DayOfWeek.Monday;
		dti1.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = (eColorSchemePart)52;
		dti1.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90;
		dti1.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = (eColorSchemePart)51;
		dti1.MonthCalendar.NavigationBackgroundStyle.CornerType = (eCornerType)1;
		dti1.MonthCalendar.TodayButtonVisible = true;
		dti1.MonthCalendar.WeekendDaysSelectable = false;
		dti1.MonthCalendar.PaintLabel += new DayPaintEventHandler(dti1_MonthCalendar_PaintLabel);
		((Control)(object)dti1).Name = "dti1";
		((Control)(object)dti1).Size = new Size(105, 21);
		((PopupItemControl)dti1).Style = (eDotNetBarStyle)9;
		((Control)(object)dti1).TabIndex = 13;
		dti1.ValueChanged += dti1_ValueChanged;
		((PopupItemControl)dti1).LocalizeString += new DotNetBarManager.LocalizeStringEventHandler(dti1_LocalizeString);
		((Control)(object)dti1).Click += dti1_Click;
		styleManager1.ManagerStyle = (eStyle)5;
		styleManager1.MetroColorParameters = new MetroColorGeneratorParameters(Color.FromArgb(255, 255, 255), Color.FromArgb(1, 115, 199));
		timer1.Tick += timer1_Tick;
		button4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		button4.FlatStyle = FlatStyle.Flat;
		button4.Location = new Point(979, 12);
		button4.Margin = new Padding(2);
		button4.Name = "button4";
		button4.Size = new Size(114, 22);
		button4.TabIndex = 18;
		button4.Text = "导出代码";
		toolTip1.SetToolTip(button4, "导出股票代码和名称，方便导入其它股票软件分析。");
		button4.UseVisualStyleBackColor = true;
		button4.Click += button4_Click;
		pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		pictureBox1.Location = new Point(1071, 39);
		pictureBox1.Margin = new Padding(2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new Size(22, 24);
		pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 28;
		pictureBox1.TabStop = false;
		toolTip1.SetToolTip(pictureBox1, "输入代码或者拼音简码，可以查找表格中的股票。");
		pictureBox1.Click += pictureBox1_Click;
		((Control)(object)textBoxX_0).Anchor = AnchorStyles.Top | AnchorStyles.Right;
		textBoxX_0.Border.Class = "TextBoxBorder";
		textBoxX_0.Border.CornerType = (eCornerType)1;
		((Control)(object)textBoxX_0).Location = new Point(979, 40);
		((Control)(object)textBoxX_0).Margin = new Padding(2);
		((Control)(object)textBoxX_0).Name = "textBoxX1";
		textBoxX_0.PreventEnterBeep = true;
		((Control)(object)textBoxX_0).Size = new Size(92, 21);
		((Control)(object)textBoxX_0).TabIndex = 27;
		((Control)(object)textBoxX_0).Text = "查找";
		((TextBox)(object)textBoxX_0).TextAlign = HorizontalAlignment.Center;
		toolTip1.SetToolTip((Control)(object)textBoxX_0, "输入代码或者拼音简码，可以查找表格中的股票。");
		((TextBoxBase)(object)textBoxX_0).Click += textBoxX1_Click;
		((Control)(object)textBoxX_0).KeyDown += textBoxX1_KeyDown;
		dgv1.AllowUserToAddRows = false;
		dataGridViewCellStyle.BackColor = SystemColors.Control;
		dgv1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
		dgv1.BackgroundColor = SystemColors.Control;
		dgv1.BorderStyle = BorderStyle.None;
		dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = SystemColors.GradientInactiveCaption;
		dataGridViewCellStyle2.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
		dgv1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		dgv1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dgv1.Columns.AddRange(Column1, Column2, Column3, Column4, Column6, Column29, Column7, Column8, Column9, Column10, Column11, Column12, Column13, Column14, Column5, Column15);
		dgv1.ContextMenuStrip = contextMenuStrip1;
		dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = SystemColors.Window;
		dataGridViewCellStyle3.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle3.SelectionBackColor = Color.DeepPink;
		dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
		dgv1.DefaultCellStyle = dataGridViewCellStyle3;
		dgv1.Dock = DockStyle.Fill;
		dgv1.EnableHeadersVisualStyles = false;
		dgv1.Location = new Point(0, 0);
		dgv1.Margin = new Padding(2);
		dgv1.Name = "dgv1";
		dgv1.ReadOnly = true;
		dgv1.RowTemplate.Height = 27;
		dgv1.Size = new Size(915, 397);
		dgv1.TabIndex = 0;
		toolTip1.SetToolTip(dgv1, "右键显示弹出菜单。");
		dgv1.CellClick += dgv1_CellClick;
		dgv1.CellDoubleClick += dgv1_CellDoubleClick;
		dgv1.CellMouseDown += dgv1_CellMouseDown;
		dgv1.CellMouseEnter += dgv1_CellMouseEnter;
		dgv1.CellMouseLeave += dgv1_CellMouseLeave;
		dgv1.RowPostPaint += dgv1_RowPostPaint;
		Column1.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
		dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column1.DefaultCellStyle = dataGridViewCellStyle4;
		Column1.HeaderText = "股票代码";
		Column1.Name = "Column1";
		Column1.ReadOnly = true;
		Column1.Width = 78;
		Column2.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
		dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle5.Font = new Font("宋体", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		Column2.DefaultCellStyle = dataGridViewCellStyle5;
		Column2.HeaderText = "股票名称";
		Column2.Name = "Column2";
		Column2.ReadOnly = true;
		Column2.Width = 78;
		Column3.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column3.DefaultCellStyle = dataGridViewCellStyle6;
		Column3.HeaderText = "连板";
		Column3.Name = "Column3";
		Column3.ReadOnly = true;
		Column3.Width = 40;
		Column4.HeaderText = "涨停原因";
		Column4.Name = "Column4";
		Column4.ReadOnly = true;
		Column6.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle7.Format = "N2";
		dataGridViewCellStyle7.NullValue = null;
		Column6.DefaultCellStyle = dataGridViewCellStyle7;
		Column6.HeaderText = "涨停价";
		Column6.Name = "Column6";
		Column6.ReadOnly = true;
		Column6.Width = 60;
		Column29.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle8.Format = "N2";
		dataGridViewCellStyle8.NullValue = null;
		Column29.DefaultCellStyle = dataGridViewCellStyle8;
		Column29.HeaderText = "涨幅%";
		Column29.Name = "Column29";
		Column29.ReadOnly = true;
		Column29.Width = 60;
		Column7.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle9.Format = "N2";
		dataGridViewCellStyle9.NullValue = null;
		Column7.DefaultCellStyle = dataGridViewCellStyle9;
		Column7.HeaderText = "封单比%";
		Column7.Name = "Column7";
		Column7.ReadOnly = true;
		Column7.Width = 60;
		Column8.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle10.Format = "N2";
		dataGridViewCellStyle10.NullValue = null;
		Column8.DefaultCellStyle = dataGridViewCellStyle10;
		Column8.HeaderText = "换手率%";
		Column8.Name = "Column8";
		Column8.ReadOnly = true;
		Column8.Width = 60;
		Column9.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
		dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle11.Format = "N2";
		dataGridViewCellStyle11.NullValue = null;
		Column9.DefaultCellStyle = dataGridViewCellStyle11;
		Column9.HeaderText = "流通值";
		Column9.Name = "Column9";
		Column9.ReadOnly = true;
		Column9.Width = 66;
		Column10.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
		dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle12.Format = "N2";
		dataGridViewCellStyle12.NullValue = null;
		Column10.DefaultCellStyle = dataGridViewCellStyle12;
		Column10.HeaderText = "总市值";
		Column10.Name = "Column10";
		Column10.ReadOnly = true;
		Column10.Width = 66;
		Column11.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
		dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle13.Format = "T";
		dataGridViewCellStyle13.NullValue = null;
		Column11.DefaultCellStyle = dataGridViewCellStyle13;
		Column11.HeaderText = "首封";
		Column11.Name = "Column11";
		Column11.ReadOnly = true;
		Column11.Width = 54;
		Column12.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
		dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle14.Format = "T";
		dataGridViewCellStyle14.NullValue = null;
		Column12.DefaultCellStyle = dataGridViewCellStyle14;
		Column12.HeaderText = "封住";
		Column12.Name = "Column12";
		Column12.ReadOnly = true;
		Column12.Width = 54;
		Column13.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
		dataGridViewCellStyle15.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column13.DefaultCellStyle = dataGridViewCellStyle15;
		Column13.HeaderText = "开板";
		Column13.Name = "Column13";
		Column13.ReadOnly = true;
		Column13.Width = 54;
		Column14.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
		Column14.HeaderText = "几天几板";
		Column14.Name = "Column14";
		Column14.ReadOnly = true;
		Column14.Width = 78;
		Column5.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
		Column5.HeaderText = "涨停分析";
		Column5.Name = "Column5";
		Column5.ReadOnly = true;
		Column5.SortMode = DataGridViewColumnSortMode.NotSortable;
		Column5.Width = 59;
		Column15.HeaderText = "热点分析";
		Column15.Name = "Column15";
		Column15.ReadOnly = true;
		Column15.Width = 5;
		btn2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		btn2.BackColor = Color.LightCyan;
		btn2.FlatStyle = FlatStyle.Flat;
		btn2.Location = new Point(1035, 6);
		btn2.Margin = new Padding(2);
		btn2.Name = "btn2";
		btn2.Size = new Size(79, 22);
		btn2.TabIndex = 5;
		btn2.Text = " 导出Excel";
		toolTip1.SetToolTip(btn2, "导出EXCEL保存到软件目录下。");
		btn2.UseVisualStyleBackColor = false;
		btn2.Click += btn2_Click;
		btn1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		btn1.BackColor = Color.Red;
		btn1.FlatStyle = FlatStyle.Flat;
		btn1.ForeColor = SystemColors.Window;
		btn1.Location = new Point(864, 7);
		btn1.Margin = new Padding(2);
		btn1.Name = "btn1";
		btn1.Size = new Size(81, 24);
		btn1.TabIndex = 1;
		btn1.Text = "复盘";
		toolTip1.SetToolTip(btn1, "获取复盘数据。");
		btn1.UseVisualStyleBackColor = false;
		btn1.Click += button1_Click;
		button3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		button3.FlatStyle = FlatStyle.Flat;
		button3.Location = new Point(952, 34);
		button3.Margin = new Padding(2);
		button3.Name = "button3";
		button3.Size = new Size(79, 22);
		button3.TabIndex = 17;
		button3.Text = "KPL复盘图";
		toolTip1.SetToolTip(button3, "开盘啦复盘统计图");
		button3.UseVisualStyleBackColor = true;
		button3.Click += button3_Click_1;
		button8.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		button8.FlatStyle = FlatStyle.Flat;
		button8.Location = new Point(408, 6);
		button8.Margin = new Padding(2);
		button8.Name = "button8";
		button8.Size = new Size(86, 22);
		button8.TabIndex = 21;
		button8.Text = "标记龙虎榜";
		toolTip1.SetToolTip(button8, "将当天上榜的票在涨停原因后标记一个“龙”");
		button8.UseVisualStyleBackColor = true;
		button8.Click += button8_Click;
		checkBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		checkBox2.AutoSize = true;
		checkBox2.Location = new Point(777, 10);
		checkBox2.Margin = new Padding(2);
		checkBox2.Name = "checkBox2";
		checkBox2.Size = new Size(72, 16);
		checkBox2.TabIndex = 15;
		checkBox2.Text = "过滤首板";
		toolTip1.SetToolTip(checkBox2, "去掉勾数据复原。");
		checkBox2.UseVisualStyleBackColor = true;
		checkBox2.CheckedChanged += checkBox2_CheckedChanged;
		button12.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		button12.FlatStyle = FlatStyle.Flat;
		button12.Location = new Point(409, 33);
		button12.Margin = new Padding(2);
		button12.Name = "button12";
		button12.Size = new Size(86, 22);
		button12.TabIndex = 24;
		button12.Text = "涨停时间段";
		toolTip1.SetToolTip(button12, "涨停时间的统计，可分析哪个时间段上板多少。先点一下“首封”排序好看些。");
		button12.UseVisualStyleBackColor = true;
		button12.Click += button12_Click;
		checkBox3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		checkBox3.AutoSize = true;
		checkBox3.Location = new Point(777, 34);
		checkBox3.Margin = new Padding(2);
		checkBox3.Name = "checkBox3";
		checkBox3.Size = new Size(72, 16);
		checkBox3.TabIndex = 15;
		checkBox3.Text = "只留首板";
		toolTip1.SetToolTip(checkBox3, "去掉勾数据复原。");
		checkBox3.UseVisualStyleBackColor = true;
		checkBox3.CheckedChanged += checkBox3_CheckedChanged;
		checkBox5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		checkBox5.AutoSize = true;
		checkBox5.Location = new Point(518, 11);
		checkBox5.Margin = new Padding(2);
		checkBox5.Name = "checkBox5";
		checkBox5.Size = new Size(72, 16);
		checkBox5.TabIndex = 29;
		checkBox5.Text = "自动刷新";
		toolTip1.SetToolTip(checkBox5, "按设置的时间，自动获取网上数据。可选按连板的高度排序，或者按刚上板的排第一位。");
		checkBox5.UseVisualStyleBackColor = true;
		checkBox5.CheckedChanged += checkBox5_CheckedChanged;
		checkBox6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		checkBox6.AutoSize = true;
		checkBox6.Location = new Point(698, 34);
		checkBox6.Margin = new Padding(2);
		checkBox6.Name = "checkBox6";
		checkBox6.Size = new Size(72, 16);
		checkBox6.TabIndex = 33;
		checkBox6.Text = "只看20CM";
		toolTip1.SetToolTip(checkBox6, "去掉勾数据复原。");
		checkBox6.UseVisualStyleBackColor = true;
		checkBox6.CheckedChanged += checkBox6_CheckedChanged;
		textBox1.AllowDrop = true;
		textBox1.Location = new Point(6, 6);
		textBox1.Margin = new Padding(2);
		textBox1.Name = "textBox1";
		textBox1.Size = new Size(195, 21);
		textBox1.TabIndex = 34;
		toolTip1.SetToolTip(textBox1, "将桌面通达信快捷图标拖入");
		textBox1.Click += textBox1_Click;
		textBox1.DragDrop += textBox1_DragDrop;
		textBox1.DragEnter += textBox1_DragEnter;
		button16.FlatStyle = FlatStyle.Flat;
		button16.Location = new Point(205, 6);
		button16.Margin = new Padding(2);
		button16.Name = "button16";
		button16.Size = new Size(94, 22);
		button16.TabIndex = 36;
		button16.Text = "设置标记";
		toolTip1.SetToolTip(button16, "将涨停原因标记到通达信程序的股票名称后面。");
		button16.UseVisualStyleBackColor = true;
		button16.Click += button16_Click;
		button17.FlatStyle = FlatStyle.Flat;
		button17.Location = new Point(310, 7);
		button17.Margin = new Padding(2);
		button17.Name = "button17";
		button17.Size = new Size(94, 22);
		button17.TabIndex = 38;
		button17.Text = "导出标记";
		toolTip1.SetToolTip(button17, "将涨停原因导出为通达信外部数据格式，方便导入到K线图中。");
		button17.UseVisualStyleBackColor = true;
		button17.Click += button17_Click;
		button23.FlatStyle = FlatStyle.Flat;
		button23.Location = new Point(205, 34);
		button23.Margin = new Padding(2);
		button23.Name = "button23";
		button23.Size = new Size(94, 22);
		button23.TabIndex = 41;
		button23.Text = "查找其它股票";
		toolTip1.SetToolTip(button23, "查看当天没上板的股票。");
		button23.UseVisualStyleBackColor = true;
		button23.Click += button23_Click;
		((BaseItemControl)labelX1).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)labelX1).Location = new Point(359, 2);
		((Control)(object)labelX1).Margin = new Padding(2);
		((Control)(object)labelX1).Name = "labelX1";
		((Control)(object)labelX1).Size = new Size(289, 36);
		((Control)(object)labelX1).TabIndex = 16;
		tabPage9.Controls.Add(button30);
		tabPage9.Controls.Add(textBox3);
		tabPage9.Controls.Add(label13);
		tabPage9.Controls.Add(label12);
		tabPage9.Controls.Add(label11);
		tabPage9.Controls.Add((Control)(object)richTextBoxEx3);
		tabPage9.Controls.Add(dgv9);
		tabPage9.Controls.Add((Control)(object)buttonX7);
		tabPage9.Controls.Add(panel11);
		tabPage9.Controls.Add((Control)(object)buttonX6);
		tabPage9.Location = new Point(4, 32);
		tabPage9.Margin = new Padding(2);
		tabPage9.Name = "tabPage9";
		tabPage9.Padding = new Padding(2);
		tabPage9.Size = new Size(1143, 529);
		tabPage9.TabIndex = 8;
		tabPage9.Text = "游资动向";
		tabPage9.UseVisualStyleBackColor = true;
		button30.FlatStyle = FlatStyle.Flat;
		button30.Location = new Point(1053, 11);
		button30.Name = "button30";
		button30.Size = new Size(75, 23);
		button30.TabIndex = 11;
		button30.Text = "查找";
		button30.UseVisualStyleBackColor = true;
		button30.Click += button30_Click;
		textBox3.Location = new Point(947, 11);
		textBox3.Name = "textBox3";
		textBox3.Size = new Size(100, 21);
		textBox3.TabIndex = 10;
		textBox3.TextAlign = HorizontalAlignment.Center;
		textBox3.Click += textBox3_Click;
		textBox3.TextChanged += textBox3_TextChanged;
		textBox3.KeyPress += textBox3_KeyPress;
		label13.AutoSize = true;
		label13.Font = new Font("新宋体", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 134);
		label13.Location = new Point(9, 11);
		label13.Name = "label13";
		label13.Size = new Size(234, 14);
		label13.TabIndex = 9;
		label13.Text = "当天数据16：30出龙虎榜才有数据";
		label12.AutoSize = true;
		label12.Font = new Font("微软雅黑", 12f, FontStyle.Bold, GraphicsUnit.Point, 134);
		label12.ForeColor = Color.Red;
		label12.Location = new Point(250, 6);
		label12.Name = "label12";
		label12.Size = new Size(90, 22);
		label12.TabIndex = 8;
		label12.Text = "游资合力：";
		label11.Font = new Font("微软雅黑", 12f, FontStyle.Bold, GraphicsUnit.Point, 134);
		label11.ForeColor = Color.Red;
		label11.Location = new Point(346, 7);
		label11.Name = "label11";
		label11.Size = new Size(495, 23);
		label11.TabIndex = 7;
		((ControlWithBackgroundStyle)richTextBoxEx3).BackgroundStyle.Class = "RichTextBoxBorder";
		((ControlWithBackgroundStyle)richTextBoxEx3).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)richTextBoxEx3).Font = new Font("微软雅黑", 10.8f, FontStyle.Regular, GraphicsUnit.Point, 134);
		((Control)(object)richTextBoxEx3).Location = new Point(7, 362);
		((Control)(object)richTextBoxEx3).Margin = new Padding(2);
		((Control)(object)richTextBoxEx3).Name = "richTextBoxEx3";
		richTextBoxEx3.Rtf = componentResourceManager.GetString("richTextBoxEx3.Rtf");
		((Control)(object)richTextBoxEx3).Size = new Size(584, 155);
		((Control)(object)richTextBoxEx3).TabIndex = 6;
		dgv9.AllowUserToAddRows = false;
		dgv9.AllowUserToDeleteRows = false;
		dataGridViewCellStyle16.BackColor = SystemColors.Control;
		dgv9.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle16;
		dgv9.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
		dgv9.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
		dgv9.BackgroundColor = SystemColors.ButtonFace;
		dgv9.BorderStyle = BorderStyle.None;
		dgv9.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dgv9.ColumnHeadersVisible = false;
		dgv9.Columns.AddRange(Column58, Column59, Column60, Column61, Column62);
		dgv9.ContextMenuStrip = contextMenuStrip7;
		dataGridViewCellStyle17.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle17.BackColor = SystemColors.Window;
		dataGridViewCellStyle17.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle17.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle17.SelectionBackColor = Color.DeepPink;
		dataGridViewCellStyle17.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle17.WrapMode = DataGridViewTriState.True;
		dgv9.DefaultCellStyle = dataGridViewCellStyle17;
		dgv9.Location = new Point(596, 39);
		dgv9.Margin = new Padding(2);
		dgv9.Name = "dgv9";
		dgv9.ReadOnly = true;
		dgv9.RowHeadersVisible = false;
		dataGridViewCellStyle18.WrapMode = DataGridViewTriState.True;
		dgv9.RowsDefaultCellStyle = dataGridViewCellStyle18;
		dgv9.RowTemplate.Height = 27;
		dgv9.Size = new Size(532, 478);
		dgv9.TabIndex = 5;
		dgv9.CellClick += dgv9_CellClick;
		dgv9.CellDoubleClick += dgv9_CellDoubleClick;
		dgv9.CellMouseDown += dgv9_CellMouseDown;
		dgv9.CellMouseEnter += dgv9_CellMouseEnter;
		dgv9.MouseDown += dgv9_MouseDown;
		Column58.HeaderText = "Column58";
		Column58.Name = "Column58";
		Column58.ReadOnly = true;
		Column59.HeaderText = "Column59";
		Column59.Name = "Column59";
		Column59.ReadOnly = true;
		Column60.HeaderText = "Column60";
		Column60.Name = "Column60";
		Column60.ReadOnly = true;
		Column61.HeaderText = "Column61";
		Column61.Name = "Column61";
		Column61.ReadOnly = true;
		Column62.HeaderText = "Column62";
		Column62.Name = "Column62";
		Column62.ReadOnly = true;
		contextMenuStrip7.Items.AddRange(new ToolStripItem[2] { 东财股吧ToolStripMenuItem4, 龙虎榜ToolStripMenuItem3 });
		contextMenuStrip7.Name = "contextMenuStrip7";
		contextMenuStrip7.Size = new Size(125, 48);
		东财股吧ToolStripMenuItem4.Name = "东财股吧ToolStripMenuItem4";
		东财股吧ToolStripMenuItem4.Size = new Size(124, 22);
		东财股吧ToolStripMenuItem4.Text = "东财股吧";
		东财股吧ToolStripMenuItem4.Click += 东财股吧ToolStripMenuItem4_Click;
		龙虎榜ToolStripMenuItem3.Name = "龙虎榜ToolStripMenuItem3";
		龙虎榜ToolStripMenuItem3.Size = new Size(124, 22);
		龙虎榜ToolStripMenuItem3.Text = "龙虎榜";
		龙虎榜ToolStripMenuItem3.Click += 龙虎榜ToolStripMenuItem3_Click;
		((Control)(object)buttonX7).AccessibleRole = AccessibleRole.PushButton;
		buttonX7.ColorTable = (eButtonColor)3;
		((Control)(object)buttonX7).Location = new Point(846, 8);
		((Control)(object)buttonX7).Margin = new Padding(2);
		((Control)(object)buttonX7).Name = "buttonX7";
		((Control)(object)buttonX7).Size = new Size(92, 27);
		((PopupItemControl)buttonX7).Style = (eDotNetBarStyle)9;
		((Control)(object)buttonX7).TabIndex = 4;
		((Control)(object)buttonX7).Text = "游资动向";
		((Control)(object)buttonX7).Click += buttonX7_Click;
		panel11.BorderStyle = BorderStyle.FixedSingle;
		panel11.Controls.Add(webBrowser8);
		panel11.Location = new Point(6, 38);
		panel11.Margin = new Padding(2);
		panel11.Name = "panel11";
		panel11.Size = new Size(586, 320);
		panel11.TabIndex = 2;
		webBrowser8.Dock = DockStyle.Fill;
		webBrowser8.Location = new Point(0, 0);
		webBrowser8.Margin = new Padding(2);
		webBrowser8.MinimumSize = new Size(15, 16);
		webBrowser8.Name = "webBrowser8";
		webBrowser8.ScriptErrorsSuppressed = true;
		webBrowser8.ScrollBarsEnabled = false;
		webBrowser8.Size = new Size(584, 318);
		webBrowser8.TabIndex = 0;
		((Control)(object)buttonX6).AccessibleRole = AccessibleRole.PushButton;
		buttonX6.ColorTable = (eButtonColor)3;
		((Control)(object)buttonX6).Location = new Point(19, 5);
		((Control)(object)buttonX6).Margin = new Padding(2);
		((Control)(object)buttonX6).Name = "buttonX6";
		((Control)(object)buttonX6).Size = new Size(97, 27);
		((PopupItemControl)buttonX6).Style = (eDotNetBarStyle)9;
		((Control)(object)buttonX6).TabIndex = 0;
		((Control)(object)buttonX6).Text = "从EXCEL导入";
		((Control)(object)buttonX6).Visible = false;
		((Control)(object)buttonX6).Click += buttonX6_Click;
		tabPage8.Controls.Add((Control)(object)buttonX_6);
		tabPage8.Controls.Add(checkBox7);
		tabPage8.Controls.Add(panel9);
		tabPage8.Controls.Add(chart1);
		tabPage8.Controls.Add((Control)(object)dGVX2);
		tabPage8.Controls.Add((Control)(object)buttonX4);
		tabPage8.Controls.Add((Control)(object)buttonX2);
		tabPage8.Controls.Add((Control)(object)dGVX1);
		tabPage8.Location = new Point(4, 32);
		tabPage8.Margin = new Padding(2);
		tabPage8.Name = "tabPage8";
		tabPage8.Padding = new Padding(2);
		tabPage8.Size = new Size(1143, 529);
		tabPage8.TabIndex = 7;
		tabPage8.Text = "同花情绪";
		tabPage8.UseVisualStyleBackColor = true;
		((Control)(object)buttonX_6).AccessibleRole = AccessibleRole.PushButton;
		buttonX_6.ColorTable = (eButtonColor)3;
		((Control)(object)buttonX_6).Location = new Point(924, 92);
		((Control)(object)buttonX_6).Name = "buttonX16";
		((Control)(object)buttonX_6).Size = new Size(101, 26);
		((PopupItemControl)buttonX_6).Style = (eDotNetBarStyle)9;
		((Control)(object)buttonX_6).TabIndex = 7;
		((Control)(object)buttonX_6).Text = "标记到通达信";
		((Control)(object)buttonX_6).Click += buttonX16_Click_1;
		checkBox7.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		checkBox7.AutoSize = true;
		checkBox7.Location = new Point(1054, 68);
		checkBox7.Margin = new Padding(2);
		checkBox7.Name = "checkBox7";
		checkBox7.Size = new Size(72, 16);
		checkBox7.TabIndex = 6;
		checkBox7.Text = "只看20CM";
		checkBox7.UseVisualStyleBackColor = true;
		checkBox7.CheckedChanged += checkBox7_CheckedChanged;
		panel9.Controls.Add(webBrowser7);
		panel9.Location = new Point(370, 165);
		panel9.Margin = new Padding(2);
		panel9.Name = "panel9";
		panel9.Size = new Size(585, 322);
		panel9.TabIndex = 4;
		webBrowser7.Dock = DockStyle.Fill;
		webBrowser7.Location = new Point(0, 0);
		webBrowser7.Margin = new Padding(2);
		webBrowser7.MinimumSize = new Size(15, 16);
		webBrowser7.Name = "webBrowser7";
		webBrowser7.ScriptErrorsSuppressed = true;
		webBrowser7.ScrollBarsEnabled = false;
		webBrowser7.Size = new Size(585, 322);
		webBrowser7.TabIndex = 0;
		chartArea.AxisX.Interval = 1.0;
		chartArea.AxisX.IsLabelAutoFit = false;
		chartArea.AxisX.LabelStyle.Angle = -30;
		chartArea.AxisX.MajorGrid.Enabled = false;
		chartArea.AxisY.Enabled = AxisEnabled.False;
		chartArea.AxisY.IsLabelAutoFit = false;
		chartArea.AxisY.LabelStyle.Enabled = false;
		chartArea.AxisY.MajorGrid.Enabled = false;
		chartArea.Name = "ChartArea1";
		chart1.ChartAreas.Add(chartArea);
		legend.Enabled = false;
		legend.Name = "Legend1";
		chart1.Legends.Add(legend);
		chart1.Location = new Point(6, 5);
		chart1.Margin = new Padding(2);
		chart1.Name = "chart1";
		series.ChartArea = "ChartArea1";
		series.IsValueShownAsLabel = true;
		series.Legend = "Legend1";
		series.Name = "Series1";
		chart1.Series.Add(series);
		chart1.Size = new Size(514, 114);
		chart1.TabIndex = 3;
		chart1.Text = "chart1";
		((DataGridView)(object)dGVX2).AllowUserToAddRows = false;
		((DataGridView)(object)dGVX2).AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
		((DataGridView)(object)dGVX2).BorderStyle = BorderStyle.None;
		dataGridViewCellStyle19.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle19.BackColor = SystemColors.Control;
		dataGridViewCellStyle19.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle19.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle19.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle19.SelectionForeColor = SystemColors.WindowText;
		dataGridViewCellStyle19.WrapMode = DataGridViewTriState.True;
		((DataGridView)(object)dGVX2).ColumnHeadersDefaultCellStyle = dataGridViewCellStyle19;
		((DataGridView)(object)dGVX2).ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle20.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle20.BackColor = SystemColors.Window;
		dataGridViewCellStyle20.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle20.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle20.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle20.SelectionForeColor = SystemColors.WindowText;
		dataGridViewCellStyle20.WrapMode = DataGridViewTriState.False;
		((DataGridView)(object)dGVX2).DefaultCellStyle = dataGridViewCellStyle20;
		((DataGridView)(object)dGVX2).EnableHeadersVisualStyles = false;
		((DataGridView)(object)dGVX2).GridColor = Color.FromArgb(170, 170, 170);
		((Control)(object)dGVX2).Location = new Point(524, 11);
		((Control)(object)dGVX2).Margin = new Padding(2);
		((Control)(object)dGVX2).Name = "dGVX2";
		((DataGridView)(object)dGVX2).ReadOnly = true;
		dataGridViewCellStyle21.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle21.BackColor = SystemColors.Control;
		dataGridViewCellStyle21.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle21.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle21.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle21.SelectionForeColor = SystemColors.WindowText;
		dataGridViewCellStyle21.WrapMode = DataGridViewTriState.True;
		((DataGridView)(object)dGVX2).RowHeadersDefaultCellStyle = dataGridViewCellStyle21;
		((DataGridView)(object)dGVX2).RowHeadersVisible = false;
		((DataGridView)(object)dGVX2).RowTemplate.Height = 27;
		((DataGridView)(object)dGVX2).ScrollBars = ScrollBars.None;
		((Control)(object)dGVX2).Size = new Size(514, 73);
		((Control)(object)dGVX2).TabIndex = 1;
		((Control)(object)buttonX4).AccessibleRole = AccessibleRole.PushButton;
		((Control)(object)buttonX4).Anchor = AnchorStyles.Top | AnchorStyles.Right;
		buttonX4.ColorTable = (eButtonColor)3;
		((Control)(object)buttonX4).Location = new Point(1042, 92);
		((Control)(object)buttonX4).Margin = new Padding(2);
		((Control)(object)buttonX4).Name = "buttonX4";
		((Control)(object)buttonX4).Size = new Size(87, 26);
		((PopupItemControl)buttonX4).Style = (eDotNetBarStyle)9;
		((Control)(object)buttonX4).TabIndex = 5;
		((Control)(object)buttonX4).Text = "导出EXCEL";
		((Control)(object)buttonX4).Click += buttonX4_Click;
		((Control)(object)buttonX2).AccessibleRole = AccessibleRole.PushButton;
		((Control)(object)buttonX2).Anchor = AnchorStyles.Top | AnchorStyles.Right;
		buttonX2.ColorTable = (eButtonColor)3;
		((Control)(object)buttonX2).Location = new Point(797, 92);
		((Control)(object)buttonX2).Margin = new Padding(2);
		((Control)(object)buttonX2).Name = "buttonX2";
		((Control)(object)buttonX2).Size = new Size(110, 26);
		((PopupItemControl)buttonX2).Style = (eDotNetBarStyle)9;
		((Control)(object)buttonX2).TabIndex = 2;
		((Control)(object)buttonX2).Text = "刷新同花情绪";
		((Control)(object)buttonX2).Click += buttonX2_Click;
		((DataGridView)(object)dGVX1).AllowUserToAddRows = false;
		dataGridViewCellStyle22.BackColor = SystemColors.Control;
		((DataGridView)(object)dGVX1).AlternatingRowsDefaultCellStyle = dataGridViewCellStyle22;
		((Control)(object)dGVX1).Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		((DataGridView)(object)dGVX1).AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
		dataGridViewCellStyle23.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle23.BackColor = Color.MediumVioletRed;
		dataGridViewCellStyle23.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle23.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle23.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle23.SelectionForeColor = SystemColors.WindowText;
		dataGridViewCellStyle23.WrapMode = DataGridViewTriState.True;
		((DataGridView)(object)dGVX1).ColumnHeadersDefaultCellStyle = dataGridViewCellStyle23;
		((DataGridView)(object)dGVX1).ColumnHeadersHeight = 28;
		dataGridViewCellStyle24.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle24.BackColor = SystemColors.Window;
		dataGridViewCellStyle24.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle24.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle24.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle24.SelectionForeColor = Color.FromArgb(30, 57, 91);
		dataGridViewCellStyle24.WrapMode = DataGridViewTriState.False;
		((DataGridView)(object)dGVX1).DefaultCellStyle = dataGridViewCellStyle24;
		((DataGridView)(object)dGVX1).EnableHeadersVisualStyles = false;
		((DataGridView)(object)dGVX1).GridColor = Color.FromArgb(170, 170, 170);
		((Control)(object)dGVX1).Location = new Point(6, 123);
		((Control)(object)dGVX1).Margin = new Padding(2);
		((Control)(object)dGVX1).Name = "dGVX1";
		((DataGridView)(object)dGVX1).ReadOnly = true;
		dataGridViewCellStyle25.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle25.BackColor = SystemColors.Control;
		dataGridViewCellStyle25.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle25.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle25.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle25.SelectionForeColor = SystemColors.WindowText;
		dataGridViewCellStyle25.WrapMode = DataGridViewTriState.True;
		((DataGridView)(object)dGVX1).RowHeadersDefaultCellStyle = dataGridViewCellStyle25;
		((DataGridView)(object)dGVX1).RowTemplate.Height = 27;
		((Control)(object)dGVX1).Size = new Size(1133, 402);
		((Control)(object)dGVX1).TabIndex = 0;
		((DataGridView)(object)dGVX1).CellClick += dGVX1_CellClick;
		((DataGridView)(object)dGVX1).CellDoubleClick += dGVX1_CellDoubleClick;
		((DataGridView)(object)dGVX1).CellMouseEnter += dGVX1_CellMouseEnter;
		((DataGridView)(object)dGVX1).CellMouseLeave += dGVX1_CellMouseLeave;
		((DataGridView)(object)dGVX1).RowPostPaint += dGVX1_RowPostPaint;
		tabPage7.Controls.Add((Control)(object)buttonX5);
		tabPage7.Controls.Add((Control)(object)buttonX3);
		tabPage7.Controls.Add((Control)(object)richTextBoxEx2);
		tabPage7.Controls.Add((Control)(object)panelEx1);
		tabPage7.Controls.Add((Control)(object)buttonX1);
		tabPage7.Controls.Add((Control)(object)richTextBoxEx1);
		tabPage7.Controls.Add((Control)(object)sGC1);
		tabPage7.Location = new Point(4, 32);
		tabPage7.Margin = new Padding(2);
		tabPage7.Name = "tabPage7";
		tabPage7.Padding = new Padding(2);
		tabPage7.Size = new Size(1143, 529);
		tabPage7.TabIndex = 6;
		tabPage7.Text = "热点风口";
		tabPage7.UseVisualStyleBackColor = true;
		((Control)(object)buttonX5).AccessibleRole = AccessibleRole.PushButton;
		((Control)(object)buttonX5).Anchor = AnchorStyles.Top | AnchorStyles.Right;
		buttonX5.ColorTable = (eButtonColor)3;
		((Control)(object)buttonX5).Location = new Point(1016, 49);
		((Control)(object)buttonX5).Margin = new Padding(2);
		((Control)(object)buttonX5).Name = "buttonX5";
		((Control)(object)buttonX5).Size = new Size(79, 26);
		((PopupItemControl)buttonX5).Style = (eDotNetBarStyle)9;
		((Control)(object)buttonX5).TabIndex = 12;
		((Control)(object)buttonX5).Text = "导出EXCEL";
		((Control)(object)buttonX5).Click += buttonX5_Click;
		((Control)(object)buttonX3).AccessibleRole = AccessibleRole.PushButton;
		((Control)(object)buttonX3).Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		buttonX3.ColorTable = (eButtonColor)3;
		((Control)(object)buttonX3).Location = new Point(1030, 472);
		((Control)(object)buttonX3).Margin = new Padding(2);
		((Control)(object)buttonX3).Name = "buttonX3";
		((Control)(object)buttonX3).Size = new Size(83, 24);
		((PopupItemControl)buttonX3).Style = (eDotNetBarStyle)9;
		((Control)(object)buttonX3).TabIndex = 8;
		((Control)(object)buttonX3).Text = "统计";
		((Control)(object)buttonX3).Click += buttonX3_Click;
		((Control)(object)richTextBoxEx2).Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
		((ControlWithBackgroundStyle)richTextBoxEx2).BackgroundStyle.Class = "RichTextBoxBorder";
		((ControlWithBackgroundStyle)richTextBoxEx2).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)richTextBoxEx2).Location = new Point(1012, 80);
		((Control)(object)richTextBoxEx2).Margin = new Padding(2);
		((Control)(object)richTextBoxEx2).Name = "richTextBoxEx2";
		richTextBoxEx2.Rtf = componentResourceManager.GetString("richTextBoxEx2.Rtf");
		((Control)(object)richTextBoxEx2).Size = new Size(122, 373);
		((Control)(object)richTextBoxEx2).TabIndex = 7;
		panelEx1.CanvasColor = SystemColors.Control;
		panelEx1.ColorSchemeStyle = (eDotNetBarStyle)9;
		((Control)(object)panelEx1).Controls.Add(webBrowser6);
		panelEx1.DisabledBackColor = Color.Empty;
		((Control)(object)panelEx1).Location = new Point(327, 90);
		((Control)(object)panelEx1).Margin = new Padding(2);
		((Control)(object)panelEx1).Name = "panelEx1";
		((Control)(object)panelEx1).Size = new Size(585, 322);
		panelEx1.Style.Alignment = StringAlignment.Center;
		panelEx1.Style.BackColor1.ColorSchemePart = (eColorSchemePart)51;
		panelEx1.Style.BackColor2.ColorSchemePart = (eColorSchemePart)52;
		panelEx1.Style.Border = (eBorderType)1;
		panelEx1.Style.BorderColor.ColorSchemePart = (eColorSchemePart)53;
		panelEx1.Style.ForeColor.ColorSchemePart = (eColorSchemePart)54;
		panelEx1.Style.GradientAngle = 90;
		((Control)(object)panelEx1).TabIndex = 3;
		((Control)(object)panelEx1).Text = "panelEx1";
		webBrowser6.Dock = DockStyle.Fill;
		webBrowser6.Location = new Point(0, 0);
		webBrowser6.Margin = new Padding(2);
		webBrowser6.MinimumSize = new Size(15, 16);
		webBrowser6.Name = "webBrowser6";
		webBrowser6.ScriptErrorsSuppressed = true;
		webBrowser6.ScrollBarsEnabled = false;
		webBrowser6.Size = new Size(585, 322);
		webBrowser6.TabIndex = 0;
		((Control)(object)buttonX1).AccessibleRole = AccessibleRole.PushButton;
		((Control)(object)buttonX1).Anchor = AnchorStyles.Top | AnchorStyles.Right;
		buttonX1.ColorTable = (eButtonColor)3;
		((Control)(object)buttonX1).Location = new Point(1016, 18);
		((Control)(object)buttonX1).Margin = new Padding(2);
		((Control)(object)buttonX1).Name = "buttonX1";
		((Control)(object)buttonX1).Size = new Size(79, 26);
		((PopupItemControl)buttonX1).Style = (eDotNetBarStyle)9;
		((Control)(object)buttonX1).TabIndex = 2;
		((Control)(object)buttonX1).Text = "最强风口";
		((Control)(object)buttonX1).Click += buttonX1_Click;
		((Control)(object)richTextBoxEx1).Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		((ControlWithBackgroundStyle)richTextBoxEx1).BackgroundStyle.Class = "RichTextBoxBorder";
		((ControlWithBackgroundStyle)richTextBoxEx1).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)richTextBoxEx1).Font = new Font("微软雅黑", 10.8f, FontStyle.Regular, GraphicsUnit.Point, 134);
		((Control)(object)richTextBoxEx1).ForeColor = Color.Red;
		((Control)(object)richTextBoxEx1).Location = new Point(4, 420);
		((Control)(object)richTextBoxEx1).Margin = new Padding(2);
		((Control)(object)richTextBoxEx1).Name = "richTextBoxEx1";
		richTextBoxEx1.Rtf = componentResourceManager.GetString("richTextBoxEx1.Rtf");
		((Control)(object)richTextBoxEx1).Size = new Size(992, 105);
		((Control)(object)richTextBoxEx1).TabIndex = 1;
		((Control)(object)sGC1).Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		((VisualStyles<CellVisualStyle>)(object)sGC1.DefaultVisualStyles.CellStyles).Default.Alignment = (Alignment)4;
		sGC1.FilterExprColors.SysFunction = Color.DarkRed;
		((Control)(object)sGC1).Location = new Point(6, 32);
		((Control)(object)sGC1).Margin = new Padding(2);
		((Control)(object)sGC1).Name = "sGC1";
		sGC1.PrimaryGrid.AllowEdit = false;
		sGC1.PrimaryGrid.ColumnHeader.SortImageAlignment = (Alignment)4;
		sGC1.PrimaryGrid.Columns.Add(gridColumn1);
		sGC1.PrimaryGrid.Columns.Add(gridColumn2);
		sGC1.PrimaryGrid.Columns.Add(gridColumn3);
		sGC1.PrimaryGrid.Columns.Add(gridColumn4);
		sGC1.PrimaryGrid.Columns.Add(gridColumn5);
		sGC1.PrimaryGrid.Columns.Add(gridColumn6);
		sGC1.PrimaryGrid.Columns.Add(gridColumn7);
		sGC1.PrimaryGrid.Columns.Add(gridColumn8);
		sGC1.PrimaryGrid.Columns.Add(gridColumn9);
		sGC1.PrimaryGrid.Columns.Add(gridColumn10);
		sGC1.PrimaryGrid.GroupHeaderClickBehavior = (GroupHeaderClickBehavior)1;
		sGC1.PrimaryGrid.PrimaryColumnIndex = 1;
		sGC1.PrimaryGrid.RowHeaderIndexOffset = 1;
		sGC1.PrimaryGrid.SelectionGranularity = (SelectionGranularity)1;
		sGC1.PrimaryGrid.ShowRowGridIndex = true;
		sGC1.PrimaryGrid.SortUsingHiddenColumns = true;
		((Control)(object)sGC1).Size = new Size(991, 383);
		((Control)(object)sGC1).TabIndex = 0;
		sGC1.CellClick += sGC1_CellClick;
		sGC1.CellMouseEnter += sGC1_CellMouseEnter;
		sGC1.CellMouseLeave += sGC1_CellMouseLeave;
		sGC1.CellMouseMove += sGC1_CellMouseMove;
		sGC1.RowDoubleClick += sGC1_RowDoubleClick;
		gridColumn1.Name = "代码";
		gridColumn2.Name = "股票名称";
		gridColumn3.Name = "涨幅";
		gridColumn4.Name = "最新";
		gridColumn5.Name = "几天几板";
		gridColumn6.Name = "首封时间";
		gridColumn7.Name = "最后封板";
		gridColumn8.Name = "涨停原因";
		gridColumn9.Name = "涨停分析";
		gridColumn10.ColumnSortMode = (ColumnSortMode)0;
		gridColumn10.Name = "涨停家数";
		tabPage6.Controls.Add(splitContainer6);
		tabPage6.Location = new Point(4, 32);
		tabPage6.Margin = new Padding(2);
		tabPage6.Name = "tabPage6";
		tabPage6.Size = new Size(1143, 529);
		tabPage6.TabIndex = 5;
		tabPage6.Text = "跌停板";
		tabPage6.UseVisualStyleBackColor = true;
		splitContainer6.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		splitContainer6.FixedPanel = FixedPanel.Panel1;
		splitContainer6.Location = new Point(0, 0);
		splitContainer6.Margin = new Padding(2);
		splitContainer6.Name = "splitContainer6";
		splitContainer6.Orientation = Orientation.Horizontal;
		splitContainer6.Panel1.Controls.Add(button19);
		splitContainer6.Panel1.Controls.Add(radioButton5);
		splitContainer6.Panel1.Controls.Add(button7);
		splitContainer6.Panel2.Controls.Add(panel7);
		splitContainer6.Panel2.Controls.Add(dgv8);
		splitContainer6.Size = new Size(1145, 521);
		splitContainer6.SplitterWidth = 3;
		splitContainer6.TabIndex = 0;
		button19.FlatStyle = FlatStyle.Flat;
		button19.Location = new Point(1034, 10);
		button19.Margin = new Padding(2);
		button19.Name = "button19";
		button19.Size = new Size(79, 22);
		button19.TabIndex = 2;
		button19.Text = "导出EXCEL";
		button19.UseVisualStyleBackColor = true;
		button19.Click += button19_Click;
		radioButton5.AutoSize = true;
		radioButton5.Location = new Point(868, 14);
		radioButton5.Margin = new Padding(2);
		radioButton5.Name = "radioButton5";
		radioButton5.Size = new Size(59, 16);
		radioButton5.TabIndex = 1;
		radioButton5.TabStop = true;
		radioButton5.Text = "过滤ST";
		radioButton5.UseVisualStyleBackColor = true;
		radioButton5.CheckedChanged += radioButton5_CheckedChanged;
		button7.BackColor = Color.Transparent;
		button7.FlatStyle = FlatStyle.Flat;
		button7.Location = new Point(952, 11);
		button7.Margin = new Padding(2);
		button7.Name = "button7";
		button7.Size = new Size(79, 22);
		button7.TabIndex = 0;
		button7.Text = "跌停复盘";
		button7.UseVisualStyleBackColor = false;
		button7.Click += button7_Click;
		panel7.Controls.Add(webBrowser4);
		panel7.Location = new Point(242, 68);
		panel7.Margin = new Padding(2);
		panel7.Name = "panel7";
		panel7.Size = new Size(585, 320);
		panel7.TabIndex = 1;
		webBrowser4.Dock = DockStyle.Fill;
		webBrowser4.Location = new Point(0, 0);
		webBrowser4.Margin = new Padding(2);
		webBrowser4.MinimumSize = new Size(15, 16);
		webBrowser4.Name = "webBrowser4";
		webBrowser4.ScriptErrorsSuppressed = true;
		webBrowser4.ScrollBarsEnabled = false;
		webBrowser4.Size = new Size(585, 320);
		webBrowser4.TabIndex = 0;
		dgv8.AllowUserToAddRows = false;
		dataGridViewCellStyle26.BackColor = SystemColors.Control;
		dgv8.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle26;
		dgv8.BackgroundColor = SystemColors.Control;
		dgv8.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dgv8.Columns.AddRange(Column49, Column50, Column51, Column52, Column53, Column54, Column55, Column56, Column57);
		dgv8.ContextMenuStrip = contextMenuStrip4;
		dataGridViewCellStyle27.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle27.BackColor = SystemColors.Window;
		dataGridViewCellStyle27.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle27.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle27.SelectionBackColor = Color.DeepPink;
		dataGridViewCellStyle27.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle27.WrapMode = DataGridViewTriState.False;
		dgv8.DefaultCellStyle = dataGridViewCellStyle27;
		dgv8.Dock = DockStyle.Fill;
		dgv8.Location = new Point(0, 0);
		dgv8.Margin = new Padding(2);
		dgv8.Name = "dgv8";
		dgv8.ReadOnly = true;
		dgv8.RowTemplate.Height = 27;
		dgv8.Size = new Size(1145, 468);
		dgv8.TabIndex = 0;
		dgv8.CellClick += dgv8_CellClick;
		dgv8.CellDoubleClick += dgv8_CellDoubleClick;
		dgv8.CellMouseDown += dgv8_CellMouseDown;
		dgv8.CellMouseEnter += dgv8_CellMouseEnter;
		dgv8.CellMouseLeave += dgv8_CellMouseLeave;
		dgv8.RowPostPaint += dgv8_RowPostPaint;
		dataGridViewCellStyle28.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column49.DefaultCellStyle = dataGridViewCellStyle28;
		Column49.HeaderText = "股票代码";
		Column49.Name = "Column49";
		Column49.ReadOnly = true;
		dataGridViewCellStyle29.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column50.DefaultCellStyle = dataGridViewCellStyle29;
		Column50.HeaderText = "股票名称";
		Column50.Name = "Column50";
		Column50.ReadOnly = true;
		dataGridViewCellStyle30.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column51.DefaultCellStyle = dataGridViewCellStyle30;
		Column51.HeaderText = "最新价";
		Column51.Name = "Column51";
		Column51.ReadOnly = true;
		dataGridViewCellStyle31.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle31.Format = "N2";
		dataGridViewCellStyle31.NullValue = null;
		Column52.DefaultCellStyle = dataGridViewCellStyle31;
		Column52.HeaderText = "涨跌幅%";
		Column52.Name = "Column52";
		Column52.ReadOnly = true;
		dataGridViewCellStyle32.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle32.Format = "N2";
		dataGridViewCellStyle32.NullValue = null;
		Column53.DefaultCellStyle = dataGridViewCellStyle32;
		Column53.HeaderText = "换手率%";
		Column53.Name = "Column53";
		Column53.ReadOnly = true;
		dataGridViewCellStyle33.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column54.DefaultCellStyle = dataGridViewCellStyle33;
		Column54.HeaderText = "流通市值";
		Column54.Name = "Column54";
		Column54.ReadOnly = true;
		dataGridViewCellStyle34.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column55.DefaultCellStyle = dataGridViewCellStyle34;
		Column55.HeaderText = "总市值";
		Column55.Name = "Column55";
		Column55.ReadOnly = true;
		dataGridViewCellStyle35.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column56.DefaultCellStyle = dataGridViewCellStyle35;
		Column56.HeaderText = "开板数";
		Column56.Name = "Column56";
		Column56.ReadOnly = true;
		dataGridViewCellStyle36.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column57.DefaultCellStyle = dataGridViewCellStyle36;
		Column57.HeaderText = "连板数";
		Column57.Name = "Column57";
		Column57.ReadOnly = true;
		contextMenuStrip4.Items.AddRange(new ToolStripItem[2] { 东财股吧ToolStripMenuItem1, 龙虎榜ToolStripMenuItem1 });
		contextMenuStrip4.Name = "contextMenuStrip4";
		contextMenuStrip4.Size = new Size(125, 48);
		东财股吧ToolStripMenuItem1.Name = "东财股吧ToolStripMenuItem1";
		东财股吧ToolStripMenuItem1.Size = new Size(124, 22);
		东财股吧ToolStripMenuItem1.Text = "东财股吧";
		东财股吧ToolStripMenuItem1.Click += 东财股吧ToolStripMenuItem1_Click;
		龙虎榜ToolStripMenuItem1.Name = "龙虎榜ToolStripMenuItem1";
		龙虎榜ToolStripMenuItem1.Size = new Size(124, 22);
		龙虎榜ToolStripMenuItem1.Text = "龙虎榜";
		龙虎榜ToolStripMenuItem1.Click += 龙虎榜ToolStripMenuItem1_Click;
		tabPage5.Controls.Add(splitContainer5);
		tabPage5.Location = new Point(4, 32);
		tabPage5.Margin = new Padding(2);
		tabPage5.Name = "tabPage5";
		tabPage5.Size = new Size(1143, 529);
		tabPage5.TabIndex = 4;
		tabPage5.Text = "昨日涨停表现";
		tabPage5.UseVisualStyleBackColor = true;
		splitContainer5.Dock = DockStyle.Fill;
		splitContainer5.FixedPanel = FixedPanel.Panel1;
		splitContainer5.Location = new Point(0, 0);
		splitContainer5.Margin = new Padding(2);
		splitContainer5.Name = "splitContainer5";
		splitContainer5.Orientation = Orientation.Horizontal;
		splitContainer5.Panel1.Controls.Add(button18);
		splitContainer5.Panel1.Controls.Add(radioButton3);
		splitContainer5.Panel1.Controls.Add(button6);
		splitContainer5.Panel2.Controls.Add(panel6);
		splitContainer5.Panel2.Controls.Add(dgv7);
		splitContainer5.Size = new Size(1143, 529);
		splitContainer5.SplitterWidth = 3;
		splitContainer5.TabIndex = 0;
		button18.FlatStyle = FlatStyle.Flat;
		button18.Location = new Point(993, 9);
		button18.Margin = new Padding(2);
		button18.Name = "button18";
		button18.Size = new Size(79, 22);
		button18.TabIndex = 2;
		button18.Text = "导出EXCEL";
		button18.UseVisualStyleBackColor = true;
		button18.Click += button18_Click;
		radioButton3.AutoSize = true;
		radioButton3.Location = new Point(838, 14);
		radioButton3.Margin = new Padding(2);
		radioButton3.Name = "radioButton3";
		radioButton3.Size = new Size(59, 16);
		radioButton3.TabIndex = 1;
		radioButton3.TabStop = true;
		radioButton3.Text = "过滤ST";
		radioButton3.UseVisualStyleBackColor = true;
		radioButton3.CheckedChanged += radioButton3_CheckedChanged;
		button6.FlatStyle = FlatStyle.Flat;
		button6.Location = new Point(900, 10);
		button6.Margin = new Padding(2);
		button6.Name = "button6";
		button6.Size = new Size(79, 22);
		button6.TabIndex = 0;
		button6.Text = "昨日涨停";
		button6.UseVisualStyleBackColor = true;
		button6.Click += button6_Click;
		panel6.Controls.Add(webBrowser3);
		panel6.Location = new Point(216, 46);
		panel6.Margin = new Padding(2);
		panel6.Name = "panel6";
		panel6.Size = new Size(585, 322);
		panel6.TabIndex = 1;
		webBrowser3.Dock = DockStyle.Fill;
		webBrowser3.Location = new Point(0, 0);
		webBrowser3.Margin = new Padding(2);
		webBrowser3.MinimumSize = new Size(15, 16);
		webBrowser3.Name = "webBrowser3";
		webBrowser3.ScriptErrorsSuppressed = true;
		webBrowser3.ScrollBarsEnabled = false;
		webBrowser3.Size = new Size(585, 322);
		webBrowser3.TabIndex = 0;
		dgv7.AllowUserToAddRows = false;
		dgv7.BackgroundColor = SystemColors.Control;
		dgv7.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dgv7.Columns.AddRange(Column37, Column38, Column39, Column40, Column41, Column42, Column43, Column44, Column45, Column46, Column47, Column48);
		dgv7.ContextMenuStrip = contextMenuStrip6;
		dataGridViewCellStyle37.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle37.BackColor = SystemColors.Window;
		dataGridViewCellStyle37.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle37.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle37.SelectionBackColor = Color.DeepPink;
		dataGridViewCellStyle37.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle37.WrapMode = DataGridViewTriState.False;
		dgv7.DefaultCellStyle = dataGridViewCellStyle37;
		dgv7.Dock = DockStyle.Fill;
		dgv7.Location = new Point(0, 0);
		dgv7.Margin = new Padding(2);
		dgv7.Name = "dgv7";
		dgv7.ReadOnly = true;
		dgv7.RowTemplate.Height = 27;
		dgv7.Size = new Size(1143, 476);
		dgv7.TabIndex = 0;
		dgv7.CellClick += dgv7_CellClick;
		dgv7.CellDoubleClick += dgv7_CellDoubleClick;
		dgv7.CellMouseDown += dgv7_CellMouseDown;
		dgv7.CellMouseEnter += dgv7_CellMouseEnter;
		dgv7.CellMouseLeave += dgv7_CellMouseLeave;
		dgv7.RowPostPaint += dgv7_RowPostPaint;
		Column37.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle38.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column37.DefaultCellStyle = dataGridViewCellStyle38;
		Column37.HeaderText = "股票代码";
		Column37.Name = "Column37";
		Column37.ReadOnly = true;
		Column37.Width = 78;
		Column38.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle39.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column38.DefaultCellStyle = dataGridViewCellStyle39;
		Column38.HeaderText = "股票名称";
		Column38.Name = "Column38";
		Column38.ReadOnly = true;
		Column38.Width = 78;
		Column39.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle40.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column39.DefaultCellStyle = dataGridViewCellStyle40;
		Column39.HeaderText = "连板";
		Column39.Name = "Column39";
		Column39.ReadOnly = true;
		Column39.Width = 54;
		Column40.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle41.Alignment = DataGridViewContentAlignment.MiddleRight;
		Column40.DefaultCellStyle = dataGridViewCellStyle41;
		Column40.HeaderText = "最新价";
		Column40.Name = "Column40";
		Column40.ReadOnly = true;
		Column40.Width = 66;
		Column41.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle42.Alignment = DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle42.Format = "N2";
		dataGridViewCellStyle42.NullValue = null;
		Column41.DefaultCellStyle = dataGridViewCellStyle42;
		Column41.HeaderText = "涨跌幅";
		Column41.Name = "Column41";
		Column41.ReadOnly = true;
		Column41.Width = 66;
		Column42.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle43.Alignment = DataGridViewContentAlignment.TopRight;
		dataGridViewCellStyle43.Format = "N2";
		dataGridViewCellStyle43.NullValue = null;
		Column42.DefaultCellStyle = dataGridViewCellStyle43;
		Column42.HeaderText = "换手率";
		Column42.Name = "Column42";
		Column42.ReadOnly = true;
		Column42.Width = 66;
		Column43.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle44.Alignment = DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle44.Format = "N2";
		dataGridViewCellStyle44.NullValue = null;
		Column43.DefaultCellStyle = dataGridViewCellStyle44;
		Column43.HeaderText = "流通值";
		Column43.Name = "Column43";
		Column43.ReadOnly = true;
		Column43.Width = 66;
		Column44.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle45.Alignment = DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle45.Format = "N2";
		dataGridViewCellStyle45.NullValue = null;
		Column44.DefaultCellStyle = dataGridViewCellStyle45;
		Column44.HeaderText = "总市值";
		Column44.Name = "Column44";
		Column44.ReadOnly = true;
		Column44.Width = 66;
		dataGridViewCellStyle46.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle46.Format = "T";
		dataGridViewCellStyle46.NullValue = null;
		Column45.DefaultCellStyle = dataGridViewCellStyle46;
		Column45.HeaderText = "昨日首封";
		Column45.Name = "Column45";
		Column45.ReadOnly = true;
		dataGridViewCellStyle47.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle47.Format = "T";
		dataGridViewCellStyle47.NullValue = null;
		Column46.DefaultCellStyle = dataGridViewCellStyle47;
		Column46.HeaderText = "最后封板";
		Column46.Name = "Column46";
		Column46.ReadOnly = true;
		Column47.HeaderText = "涨停原因";
		Column47.Name = "Column47";
		Column47.ReadOnly = true;
		Column48.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
		Column48.HeaderText = "涨停分析";
		Column48.Name = "Column48";
		Column48.ReadOnly = true;
		Column48.Width = 78;
		contextMenuStrip6.Items.AddRange(new ToolStripItem[1] { 东财股吧ToolStripMenuItem3 });
		contextMenuStrip6.Name = "contextMenuStrip6";
		contextMenuStrip6.Size = new Size(125, 26);
		东财股吧ToolStripMenuItem3.Name = "东财股吧ToolStripMenuItem3";
		东财股吧ToolStripMenuItem3.Size = new Size(124, 22);
		东财股吧ToolStripMenuItem3.Text = "东财股吧";
		东财股吧ToolStripMenuItem3.Click += 东财股吧ToolStripMenuItem3_Click;
		tabPage4.Controls.Add(splitContainer4);
		tabPage4.Location = new Point(4, 32);
		tabPage4.Margin = new Padding(2);
		tabPage4.Name = "tabPage4";
		tabPage4.Size = new Size(1143, 529);
		tabPage4.TabIndex = 3;
		tabPage4.Text = "同花顺人气";
		tabPage4.UseVisualStyleBackColor = true;
		splitContainer4.Dock = DockStyle.Fill;
		splitContainer4.Location = new Point(0, 0);
		splitContainer4.Margin = new Padding(2);
		splitContainer4.Name = "splitContainer4";
		splitContainer4.Orientation = Orientation.Horizontal;
		splitContainer4.Panel1.Controls.Add(button9);
		splitContainer4.Panel1.Controls.Add(label3);
		splitContainer4.Panel1.Controls.Add(button5);
		splitContainer4.Panel2.Controls.Add(panel8);
		splitContainer4.Panel2.Controls.Add(dgv6);
		splitContainer4.Size = new Size(1143, 529);
		splitContainer4.SplitterDistance = 35;
		splitContainer4.SplitterWidth = 3;
		splitContainer4.TabIndex = 0;
		button9.FlatStyle = FlatStyle.Flat;
		button9.Location = new Point(752, 9);
		button9.Margin = new Padding(2);
		button9.Name = "button9";
		button9.Size = new Size(126, 22);
		button9.TabIndex = 2;
		button9.Text = "导出股票代码";
		button9.UseVisualStyleBackColor = true;
		button9.Click += button9_Click;
		label3.AutoSize = true;
		label3.ForeColor = Color.Red;
		label3.Location = new Point(304, 17);
		label3.Margin = new Padding(2, 0, 2, 0);
		label3.Name = "label3";
		label3.Size = new Size(185, 12);
		label3.TabIndex = 1;
		label3.Text = "确保“复盘”中有数据才能使用！";
		button5.FlatStyle = FlatStyle.Flat;
		button5.Location = new Point(533, 10);
		button5.Margin = new Padding(2);
		button5.Name = "button5";
		button5.Size = new Size(166, 22);
		button5.TabIndex = 0;
		button5.Text = "同花顺人气榜";
		button5.UseVisualStyleBackColor = true;
		button5.Click += button5_Click;
		panel8.Controls.Add(webBrowser5);
		panel8.Location = new Point(358, 56);
		panel8.Margin = new Padding(2);
		panel8.Name = "panel8";
		panel8.Size = new Size(585, 322);
		panel8.TabIndex = 1;
		webBrowser5.Dock = DockStyle.Fill;
		webBrowser5.Location = new Point(0, 0);
		webBrowser5.Margin = new Padding(2);
		webBrowser5.MinimumSize = new Size(15, 16);
		webBrowser5.Name = "webBrowser5";
		webBrowser5.ScriptErrorsSuppressed = true;
		webBrowser5.ScrollBarsEnabled = false;
		webBrowser5.Size = new Size(585, 322);
		webBrowser5.TabIndex = 0;
		dgv6.AllowUserToAddRows = false;
		dataGridViewCellStyle48.BackColor = SystemColors.Control;
		dgv6.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle48;
		dgv6.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		dgv6.BackgroundColor = SystemColors.ButtonHighlight;
		dgv6.BorderStyle = BorderStyle.None;
		dgv6.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dgv6.Columns.AddRange(Column30, Column31, Column32, Column33, Column34, Column35, Column36);
		dgv6.ContextMenuStrip = contextMenuStrip5;
		dataGridViewCellStyle49.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle49.BackColor = SystemColors.Window;
		dataGridViewCellStyle49.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle49.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle49.SelectionBackColor = Color.DeepPink;
		dataGridViewCellStyle49.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle49.WrapMode = DataGridViewTriState.False;
		dgv6.DefaultCellStyle = dataGridViewCellStyle49;
		dgv6.GridColor = SystemColors.ButtonFace;
		dgv6.Location = new Point(203, 2);
		dgv6.Margin = new Padding(2);
		dgv6.Name = "dgv6";
		dgv6.ReadOnly = true;
		dgv6.RowHeadersVisible = false;
		dataGridViewCellStyle50.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dgv6.RowsDefaultCellStyle = dataGridViewCellStyle50;
		dgv6.RowTemplate.Height = 27;
		dgv6.Size = new Size(740, 510);
		dgv6.TabIndex = 0;
		dgv6.CellClick += dgv6_CellClick;
		dgv6.CellDoubleClick += dgv6_CellDoubleClick;
		dgv6.CellMouseDown += dgv6_CellMouseDown;
		dgv6.CellMouseEnter += dgv6_CellMouseEnter;
		dgv6.CellMouseLeave += dgv6_CellMouseLeave;
		Column30.HeaderText = "股票代码";
		Column30.Name = "Column30";
		Column30.ReadOnly = true;
		Column31.HeaderText = "股票名称";
		Column31.Name = "Column31";
		Column31.ReadOnly = true;
		dataGridViewCellStyle51.Format = "N0";
		dataGridViewCellStyle51.NullValue = null;
		Column32.DefaultCellStyle = dataGridViewCellStyle51;
		Column32.HeaderText = "人气排名";
		Column32.Name = "Column32";
		Column32.ReadOnly = true;
		dataGridViewCellStyle52.Format = "N0";
		dataGridViewCellStyle52.NullValue = null;
		Column33.DefaultCellStyle = dataGridViewCellStyle52;
		Column33.HeaderText = "较前日";
		Column33.Name = "Column33";
		Column33.ReadOnly = true;
		dataGridViewCellStyle53.Format = "N2";
		dataGridViewCellStyle53.NullValue = null;
		Column34.DefaultCellStyle = dataGridViewCellStyle53;
		Column34.HeaderText = "涨跌幅%";
		Column34.Name = "Column34";
		Column34.ReadOnly = true;
		dataGridViewCellStyle54.Format = "N2";
		dataGridViewCellStyle54.NullValue = null;
		Column35.DefaultCellStyle = dataGridViewCellStyle54;
		Column35.HeaderText = "现价元";
		Column35.Name = "Column35";
		Column35.ReadOnly = true;
		dataGridViewCellStyle55.Format = "N2";
		dataGridViewCellStyle55.NullValue = null;
		Column36.DefaultCellStyle = dataGridViewCellStyle55;
		Column36.HeaderText = "流通市值亿";
		Column36.Name = "Column36";
		Column36.ReadOnly = true;
		contextMenuStrip5.Items.AddRange(new ToolStripItem[2] { 东财股吧ToolStripMenuItem2, 龙虎榜ToolStripMenuItem2 });
		contextMenuStrip5.Name = "contextMenuStrip5";
		contextMenuStrip5.Size = new Size(125, 48);
		东财股吧ToolStripMenuItem2.Name = "东财股吧ToolStripMenuItem2";
		东财股吧ToolStripMenuItem2.Size = new Size(124, 22);
		东财股吧ToolStripMenuItem2.Text = "东财股吧";
		东财股吧ToolStripMenuItem2.Click += 东财股吧ToolStripMenuItem2_Click;
		龙虎榜ToolStripMenuItem2.Name = "龙虎榜ToolStripMenuItem2";
		龙虎榜ToolStripMenuItem2.Size = new Size(124, 22);
		龙虎榜ToolStripMenuItem2.Text = "龙虎榜";
		龙虎榜ToolStripMenuItem2.Click += 龙虎榜ToolStripMenuItem2_Click;
		tabPage3.Controls.Add(panel3);
		tabPage3.Location = new Point(4, 32);
		tabPage3.Margin = new Padding(2);
		tabPage3.Name = "tabPage3";
		tabPage3.Padding = new Padding(2);
		tabPage3.Size = new Size(1143, 529);
		tabPage3.TabIndex = 2;
		tabPage3.Text = "核心龙虎";
		tabPage3.UseVisualStyleBackColor = true;
		panel3.Controls.Add(label2);
		panel3.Controls.Add(label1);
		panel3.Controls.Add(dgv5);
		panel3.Controls.Add(dgv4);
		panel3.Controls.Add(button2);
		panel3.Dock = DockStyle.Fill;
		panel3.Location = new Point(2, 2);
		panel3.Margin = new Padding(2);
		panel3.Name = "panel3";
		panel3.Size = new Size(1139, 525);
		panel3.TabIndex = 3;
		label2.AutoSize = true;
		label2.Location = new Point(51, 13);
		label2.Margin = new Padding(2, 0, 2, 0);
		label2.Name = "label2";
		label2.Size = new Size(53, 12);
		label2.TabIndex = 7;
		label2.Text = "核心板块";
		label1.AutoSize = true;
		label1.Location = new Point(473, 11);
		label1.Margin = new Padding(2, 0, 2, 0);
		label1.Name = "label1";
		label1.Size = new Size(209, 12);
		label1.TabIndex = 6;
		label1.Text = "当日数据收盘18：00左右出龙虎榜才有";
		dgv5.AllowUserToAddRows = false;
		dgv5.AllowUserToDeleteRows = false;
		dataGridViewCellStyle56.BackColor = SystemColors.Control;
		dgv5.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle56;
		dgv5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
		dgv5.BackgroundColor = SystemColors.Control;
		dgv5.BorderStyle = BorderStyle.None;
		dgv5.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dgv5.ColumnHeadersVisible = false;
		dgv5.Columns.AddRange(Column24, Column25, Column26, Column27, Column28);
		dgv5.Location = new Point(16, 33);
		dgv5.Margin = new Padding(2);
		dgv5.Name = "dgv5";
		dgv5.ReadOnly = true;
		dgv5.RowHeadersVisible = false;
		dgv5.RowTemplate.Height = 27;
		dgv5.Size = new Size(538, 487);
		dgv5.TabIndex = 5;
		dgv5.CellContentDoubleClick += dgv5_CellContentDoubleClick;
		Column24.HeaderText = "Column24";
		Column24.Name = "Column24";
		Column24.ReadOnly = true;
		Column25.HeaderText = "Column25";
		Column25.Name = "Column25";
		Column25.ReadOnly = true;
		Column26.HeaderText = "Column26";
		Column26.Name = "Column26";
		Column26.ReadOnly = true;
		Column27.HeaderText = "Column27";
		Column27.Name = "Column27";
		Column27.ReadOnly = true;
		Column28.HeaderText = "Column28";
		Column28.Name = "Column28";
		Column28.ReadOnly = true;
		dgv4.AllowUserToAddRows = false;
		dgv4.AllowUserToDeleteRows = false;
		dataGridViewCellStyle57.BackColor = SystemColors.Control;
		dgv4.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle57;
		dgv4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
		dgv4.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
		dgv4.BackgroundColor = SystemColors.ButtonFace;
		dgv4.BorderStyle = BorderStyle.None;
		dgv4.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dgv4.ColumnHeadersVisible = false;
		dgv4.Columns.AddRange(Column19, Column20, Column21, Column22, Column23);
		dataGridViewCellStyle58.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle58.BackColor = SystemColors.Window;
		dataGridViewCellStyle58.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle58.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle58.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle58.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle58.WrapMode = DataGridViewTriState.True;
		dgv4.DefaultCellStyle = dataGridViewCellStyle58;
		dgv4.Location = new Point(570, 33);
		dgv4.Margin = new Padding(2);
		dgv4.Name = "dgv4";
		dgv4.ReadOnly = true;
		dgv4.RowHeadersVisible = false;
		dataGridViewCellStyle59.WrapMode = DataGridViewTriState.True;
		dgv4.RowsDefaultCellStyle = dataGridViewCellStyle59;
		dgv4.RowTemplate.Height = 27;
		dgv4.Size = new Size(562, 487);
		dgv4.TabIndex = 4;
		dgv4.CellContentClick += dgv4_CellContentClick;
		dgv4.CellContentDoubleClick += dgv4_CellContentDoubleClick;
		Column19.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
		Column19.HeaderText = "Column19";
		Column19.Name = "Column19";
		Column19.ReadOnly = true;
		Column20.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
		Column20.HeaderText = "Column20";
		Column20.Name = "Column20";
		Column20.ReadOnly = true;
		Column21.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
		Column21.HeaderText = "Column21";
		Column21.Name = "Column21";
		Column21.ReadOnly = true;
		Column22.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
		Column22.HeaderText = "Column22";
		Column22.Name = "Column22";
		Column22.ReadOnly = true;
		Column23.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
		Column23.HeaderText = "Column23";
		Column23.Name = "Column23";
		Column23.ReadOnly = true;
		button2.FlatStyle = FlatStyle.Flat;
		button2.Location = new Point(776, 6);
		button2.Margin = new Padding(2);
		button2.Name = "button2";
		button2.Size = new Size(104, 22);
		button2.TabIndex = 0;
		button2.Text = "核心龙虎榜";
		button2.UseVisualStyleBackColor = true;
		button2.Click += button2_Click;
		tabPage2.Controls.Add(panel2);
		tabPage2.Controls.Add(splitContainer3);
		tabPage2.Location = new Point(4, 32);
		tabPage2.Margin = new Padding(2);
		tabPage2.Name = "tabPage2";
		tabPage2.Padding = new Padding(2);
		tabPage2.Size = new Size(1143, 529);
		tabPage2.TabIndex = 1;
		tabPage2.Text = "\u3000炸\u3000板\u3000";
		tabPage2.UseVisualStyleBackColor = true;
		panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		panel2.Controls.Add(button25);
		panel2.Controls.Add(button20);
		panel2.Controls.Add(button13);
		panel2.Controls.Add(radioButton2);
		panel2.Controls.Add(button1);
		panel2.Location = new Point(0, 2);
		panel2.Margin = new Padding(2);
		panel2.Name = "panel2";
		panel2.Size = new Size(1145, 37);
		panel2.TabIndex = 1;
		button25.FlatStyle = FlatStyle.Popup;
		button25.Location = new Point(784, 6);
		button25.Margin = new Padding(2);
		button25.Name = "button25";
		button25.Size = new Size(79, 22);
		button25.TabIndex = 4;
		button25.Text = "导出TXT";
		button25.UseVisualStyleBackColor = true;
		button25.Click += button25_Click;
		button20.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		button20.FlatStyle = FlatStyle.Flat;
		button20.Location = new Point(1038, 6);
		button20.Margin = new Padding(2);
		button20.Name = "button20";
		button20.Size = new Size(79, 22);
		button20.TabIndex = 3;
		button20.Text = "导出EXCEL";
		button20.UseVisualStyleBackColor = true;
		button20.Click += button20_Click;
		button13.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		button13.FlatStyle = FlatStyle.Flat;
		button13.Location = new Point(674, 6);
		button13.Margin = new Padding(2);
		button13.Name = "button13";
		button13.Size = new Size(106, 22);
		button13.TabIndex = 2;
		button13.Text = "涨停时间段";
		button13.UseVisualStyleBackColor = true;
		button13.Click += button13_Click;
		radioButton2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		radioButton2.AutoSize = true;
		radioButton2.Location = new Point(865, 9);
		radioButton2.Margin = new Padding(2);
		radioButton2.Name = "radioButton2";
		radioButton2.Size = new Size(59, 16);
		radioButton2.TabIndex = 1;
		radioButton2.TabStop = true;
		radioButton2.Text = "过滤ST";
		radioButton2.UseVisualStyleBackColor = true;
		radioButton2.CheckedChanged += radioButton2_CheckedChanged;
		button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		button1.FlatStyle = FlatStyle.Flat;
		button1.Location = new Point(952, 6);
		button1.Margin = new Padding(2);
		button1.Name = "button1";
		button1.Size = new Size(79, 22);
		button1.TabIndex = 0;
		button1.Text = "复盘炸板";
		button1.UseVisualStyleBackColor = true;
		button1.Click += button1_Click_1;
		splitContainer3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		splitContainer3.FixedPanel = FixedPanel.Panel2;
		splitContainer3.Location = new Point(2, 44);
		splitContainer3.Margin = new Padding(2);
		splitContainer3.Name = "splitContainer3";
		splitContainer3.Orientation = Orientation.Horizontal;
		splitContainer3.Panel1.Controls.Add(panel5);
		splitContainer3.Panel1.Controls.Add(dgv3);
		splitContainer3.Panel2.Controls.Add(richTextBox2);
		splitContainer3.Size = new Size(1141, 483);
		splitContainer3.SplitterDistance = 422;
		splitContainer3.SplitterWidth = 3;
		splitContainer3.TabIndex = 0;
		panel5.AutoSize = true;
		panel5.Controls.Add(webBrowser2);
		panel5.Location = new Point(240, 69);
		panel5.Margin = new Padding(2);
		panel5.Name = "panel5";
		panel5.Size = new Size(585, 320);
		panel5.TabIndex = 2;
		webBrowser2.Dock = DockStyle.Fill;
		webBrowser2.Location = new Point(0, 0);
		webBrowser2.Margin = new Padding(2);
		webBrowser2.MinimumSize = new Size(15, 16);
		webBrowser2.Name = "webBrowser2";
		webBrowser2.ScriptErrorsSuppressed = true;
		webBrowser2.ScrollBarsEnabled = false;
		webBrowser2.Size = new Size(585, 320);
		webBrowser2.TabIndex = 0;
		dgv3.AllowUserToAddRows = false;
		dataGridViewCellStyle60.BackColor = SystemColors.Control;
		dgv3.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle60;
		dgv3.BackgroundColor = SystemColors.Control;
		dgv3.BorderStyle = BorderStyle.None;
		dgv3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dgv3.Columns.AddRange(dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8, dataGridViewTextBoxColumn10, dataGridViewTextBoxColumn11, dataGridViewTextBoxColumn12, dataGridViewTextBoxColumn13, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn15);
		dgv3.ContextMenuStrip = contextMenuStrip3;
		dataGridViewCellStyle61.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle61.BackColor = SystemColors.Window;
		dataGridViewCellStyle61.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle61.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle61.SelectionBackColor = Color.DeepPink;
		dataGridViewCellStyle61.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle61.WrapMode = DataGridViewTriState.False;
		dgv3.DefaultCellStyle = dataGridViewCellStyle61;
		dgv3.Dock = DockStyle.Fill;
		dgv3.Location = new Point(0, 0);
		dgv3.Margin = new Padding(2);
		dgv3.Name = "dgv3";
		dgv3.ReadOnly = true;
		dgv3.RowTemplate.Height = 27;
		dgv3.Size = new Size(1141, 422);
		dgv3.TabIndex = 1;
		dgv3.CellClick += dgv3_CellClick;
		dgv3.CellDoubleClick += dgv3_CellDoubleClick;
		dgv3.CellMouseDown += dgv3_CellMouseDown;
		dgv3.CellMouseEnter += dgv3_CellMouseEnter;
		dgv3.CellMouseLeave += dgv3_CellMouseLeave;
		dgv3.RowPostPaint += dgv3_RowPostPaint;
		dataGridViewTextBoxColumn1.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle62.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle62;
		dataGridViewTextBoxColumn1.HeaderText = "股票代码";
		dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
		dataGridViewTextBoxColumn1.ReadOnly = true;
		dataGridViewTextBoxColumn1.Width = 78;
		dataGridViewTextBoxColumn2.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle63.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewTextBoxColumn2.DefaultCellStyle = dataGridViewCellStyle63;
		dataGridViewTextBoxColumn2.HeaderText = "股票名称";
		dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
		dataGridViewTextBoxColumn2.ReadOnly = true;
		dataGridViewTextBoxColumn2.Width = 78;
		dataGridViewTextBoxColumn3.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle64.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewTextBoxColumn3.DefaultCellStyle = dataGridViewCellStyle64;
		dataGridViewTextBoxColumn3.HeaderText = "连板";
		dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
		dataGridViewTextBoxColumn3.ReadOnly = true;
		dataGridViewTextBoxColumn3.Width = 54;
		dataGridViewTextBoxColumn6.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle65.Alignment = DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle65.Format = "N2";
		dataGridViewCellStyle65.NullValue = null;
		dataGridViewTextBoxColumn6.DefaultCellStyle = dataGridViewCellStyle65;
		dataGridViewTextBoxColumn6.HeaderText = "现价";
		dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
		dataGridViewTextBoxColumn6.ReadOnly = true;
		dataGridViewTextBoxColumn6.Width = 54;
		dataGridViewTextBoxColumn7.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle66.Alignment = DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle66.Format = "N2";
		dataGridViewCellStyle66.NullValue = null;
		dataGridViewTextBoxColumn7.DefaultCellStyle = dataGridViewCellStyle66;
		dataGridViewTextBoxColumn7.HeaderText = "涨幅%";
		dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
		dataGridViewTextBoxColumn7.ReadOnly = true;
		dataGridViewTextBoxColumn7.Width = 60;
		dataGridViewTextBoxColumn8.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle67.Alignment = DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle67.Format = "N2";
		dataGridViewCellStyle67.NullValue = null;
		dataGridViewTextBoxColumn8.DefaultCellStyle = dataGridViewCellStyle67;
		dataGridViewTextBoxColumn8.HeaderText = "换手率%";
		dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
		dataGridViewTextBoxColumn8.ReadOnly = true;
		dataGridViewTextBoxColumn8.Width = 72;
		dataGridViewTextBoxColumn10.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle68.Alignment = DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle68.Format = "N2";
		dataGridViewCellStyle68.NullValue = null;
		dataGridViewTextBoxColumn10.DefaultCellStyle = dataGridViewCellStyle68;
		dataGridViewTextBoxColumn10.HeaderText = "总市值";
		dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
		dataGridViewTextBoxColumn10.ReadOnly = true;
		dataGridViewTextBoxColumn10.Width = 66;
		dataGridViewTextBoxColumn11.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle69.Alignment = DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle69.Format = "T";
		dataGridViewCellStyle69.NullValue = null;
		dataGridViewTextBoxColumn11.DefaultCellStyle = dataGridViewCellStyle69;
		dataGridViewTextBoxColumn11.HeaderText = "首封";
		dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
		dataGridViewTextBoxColumn11.ReadOnly = true;
		dataGridViewTextBoxColumn11.Width = 54;
		dataGridViewTextBoxColumn12.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle70.Alignment = DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle70.Format = "T";
		dataGridViewCellStyle70.NullValue = null;
		dataGridViewTextBoxColumn12.DefaultCellStyle = dataGridViewCellStyle70;
		dataGridViewTextBoxColumn12.HeaderText = "最后炸板";
		dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
		dataGridViewTextBoxColumn12.ReadOnly = true;
		dataGridViewTextBoxColumn12.Width = 78;
		dataGridViewTextBoxColumn13.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle71.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewTextBoxColumn13.DefaultCellStyle = dataGridViewCellStyle71;
		dataGridViewTextBoxColumn13.HeaderText = "开板";
		dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
		dataGridViewTextBoxColumn13.ReadOnly = true;
		dataGridViewTextBoxColumn13.Width = 54;
		dataGridViewTextBoxColumn4.HeaderText = "涨停原因";
		dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
		dataGridViewTextBoxColumn4.ReadOnly = true;
		dataGridViewTextBoxColumn5.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
		dataGridViewTextBoxColumn5.HeaderText = "涨停分析";
		dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
		dataGridViewTextBoxColumn5.ReadOnly = true;
		dataGridViewTextBoxColumn5.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn5.Width = 59;
		dataGridViewTextBoxColumn15.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
		dataGridViewTextBoxColumn15.HeaderText = "板块热点";
		dataGridViewTextBoxColumn15.Name = "dataGridViewTextBoxColumn15";
		dataGridViewTextBoxColumn15.ReadOnly = true;
		dataGridViewTextBoxColumn15.Width = 5;
		contextMenuStrip3.Items.AddRange(new ToolStripItem[2] { 东财股吧ToolStripMenuItem, 同花顺F10ToolStripMenuItem1 });
		contextMenuStrip3.Name = "contextMenuStrip3";
		contextMenuStrip3.Size = new Size(133, 48);
		contextMenuStrip3.Opening += contextMenuStrip3_Opening;
		东财股吧ToolStripMenuItem.Name = "东财股吧ToolStripMenuItem";
		东财股吧ToolStripMenuItem.Size = new Size(132, 22);
		东财股吧ToolStripMenuItem.Text = "东财股吧";
		东财股吧ToolStripMenuItem.Click += 东财股吧ToolStripMenuItem_Click;
		同花顺F10ToolStripMenuItem1.Name = "同花顺F10ToolStripMenuItem1";
		同花顺F10ToolStripMenuItem1.Size = new Size(132, 22);
		同花顺F10ToolStripMenuItem1.Text = "同花顺F10";
		同花顺F10ToolStripMenuItem1.Click += 同花顺F10ToolStripMenuItem1_Click;
		richTextBox2.Dock = DockStyle.Fill;
		richTextBox2.Font = new Font("微软雅黑", 10.8f, FontStyle.Regular, GraphicsUnit.Point, 134);
		richTextBox2.ForeColor = Color.Red;
		richTextBox2.Location = new Point(0, 0);
		richTextBox2.Margin = new Padding(2);
		richTextBox2.Name = "richTextBox2";
		richTextBox2.Size = new Size(1141, 58);
		richTextBox2.TabIndex = 0;
		richTextBox2.Text = "";
		tabPage1.Controls.Add(panel1);
		tabPage1.Controls.Add(splitContainer1);
		tabPage1.Location = new Point(4, 32);
		tabPage1.Margin = new Padding(2);
		tabPage1.Name = "tabPage1";
		tabPage1.Padding = new Padding(2);
		tabPage1.Size = new Size(1143, 529);
		tabPage1.TabIndex = 0;
		tabPage1.Text = "\u3000涨停板\u3000";
		tabPage1.UseVisualStyleBackColor = true;
		panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		panel1.Controls.Add(button36);
		panel1.Controls.Add(textBox2);
		panel1.Controls.Add(button23);
		panel1.Controls.Add(button17);
		panel1.Controls.Add(button16);
		panel1.Controls.Add(textBox1);
		panel1.Controls.Add(checkBox6);
		panel1.Controls.Add(panel10);
		panel1.Controls.Add(label5);
		panel1.Controls.Add(comboBox1);
		panel1.Controls.Add(checkBox5);
		panel1.Controls.Add(checkBox3);
		panel1.Controls.Add(button12);
		panel1.Controls.Add(button15);
		panel1.Controls.Add(checkBox2);
		panel1.Controls.Add(checkBox1);
		panel1.Controls.Add(button8);
		panel1.Controls.Add(button3);
		panel1.Controls.Add(btn1);
		panel1.Controls.Add(btn2);
		panel1.Location = new Point(0, -1);
		panel1.Margin = new Padding(2);
		panel1.Name = "panel1";
		panel1.Size = new Size(1148, 57);
		panel1.TabIndex = 1;
		button36.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		button36.FlatStyle = FlatStyle.Flat;
		button36.Location = new Point(952, 6);
		button36.Name = "button36";
		button36.Size = new Size(75, 23);
		button36.TabIndex = 45;
		button36.Text = "窗口置顶";
		button36.UseVisualStyleBackColor = true;
		button36.Click += button36_Click_1;
		textBox2.Location = new Point(106, 35);
		textBox2.Margin = new Padding(2);
		textBox2.Name = "textBox2";
		textBox2.Size = new Size(95, 21);
		textBox2.TabIndex = 42;
		textBox2.TextAlign = HorizontalAlignment.Center;
		textBox2.Click += textBox2_Click;
		textBox2.KeyPress += textBox2_KeyPress;
		panel10.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		panel10.Controls.Add(radioButton4);
		panel10.Controls.Add(radioButton1);
		panel10.Location = new Point(595, 11);
		panel10.Margin = new Padding(2);
		panel10.Name = "panel10";
		panel10.Size = new Size(98, 42);
		panel10.TabIndex = 32;
		radioButton4.AutoSize = true;
		radioButton4.Location = new Point(15, 24);
		radioButton4.Margin = new Padding(2);
		radioButton4.Name = "radioButton4";
		radioButton4.Size = new Size(71, 16);
		radioButton4.TabIndex = 1;
		radioButton4.TabStop = true;
		radioButton4.Text = "封板时间";
		radioButton4.UseVisualStyleBackColor = true;
		radioButton1.AutoSize = true;
		radioButton1.Checked = true;
		radioButton1.Location = new Point(15, 6);
		radioButton1.Margin = new Padding(2);
		radioButton1.Name = "radioButton1";
		radioButton1.Size = new Size(47, 16);
		radioButton1.TabIndex = 0;
		radioButton1.TabStop = true;
		radioButton1.Text = "连板";
		radioButton1.UseVisualStyleBackColor = true;
		label5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		label5.AutoSize = true;
		label5.Location = new Point(577, 34);
		label5.Margin = new Padding(2, 0, 2, 0);
		label5.Name = "label5";
		label5.Size = new Size(17, 12);
		label5.TabIndex = 31;
		label5.Text = "秒";
		comboBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		comboBox1.FormattingEnabled = true;
		comboBox1.Items.AddRange(new object[13]
		{
			"", "5", "10", "15", "20", "30", "60", "120", "180", "240",
			"300", "600", "1200"
		});
		comboBox1.Location = new Point(536, 32);
		comboBox1.Margin = new Padding(2);
		comboBox1.Name = "comboBox1";
		comboBox1.Size = new Size(38, 20);
		comboBox1.TabIndex = 30;
		comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
		button15.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		button15.BackColor = Color.Transparent;
		button15.FlatStyle = FlatStyle.Flat;
		button15.Location = new Point(1035, 34);
		button15.Margin = new Padding(2);
		button15.Name = "button15";
		button15.Size = new Size(79, 22);
		button15.TabIndex = 16;
		button15.Text = "EXCEL导入";
		button15.UseVisualStyleBackColor = false;
		button15.Click += button15_Click;
		checkBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		checkBox1.AutoSize = true;
		checkBox1.Location = new Point(698, 10);
		checkBox1.Margin = new Padding(2);
		checkBox1.Name = "checkBox1";
		checkBox1.Size = new Size(72, 16);
		checkBox1.TabIndex = 26;
		checkBox1.Text = "过滤ST股";
		checkBox1.UseVisualStyleBackColor = true;
		checkBox1.CheckedChanged += checkBox1_CheckedChanged;
		splitContainer1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		splitContainer1.FixedPanel = FixedPanel.Panel2;
		splitContainer1.Location = new Point(2, 61);
		splitContainer1.Margin = new Padding(2);
		splitContainer1.Name = "splitContainer1";
		splitContainer1.Orientation = Orientation.Horizontal;
		splitContainer1.Panel1.Controls.Add(splitContainer2);
		splitContainer1.Panel2.BackColor = SystemColors.Control;
		splitContainer1.Panel2.Controls.Add(rtxt1);
		splitContainer1.Panel2.Controls.Add((Control)(object)textBoxX_0);
		splitContainer1.Panel2.Controls.Add(pictureBox1);
		splitContainer1.Panel2.Controls.Add(button4);
		splitContainer1.Size = new Size(1141, 468);
		splitContainer1.SplitterDistance = 397;
		splitContainer1.SplitterWidth = 3;
		splitContainer1.TabIndex = 0;
		splitContainer2.Dock = DockStyle.Fill;
		splitContainer2.FixedPanel = FixedPanel.Panel2;
		splitContainer2.Location = new Point(0, 0);
		splitContainer2.Margin = new Padding(2);
		splitContainer2.Name = "splitContainer2";
		splitContainer2.Panel1.Controls.Add(panel4);
		splitContainer2.Panel1.Controls.Add(dgv1);
		splitContainer2.Panel2.Controls.Add(dgv2);
		splitContainer2.Size = new Size(1141, 397);
		splitContainer2.SplitterDistance = 915;
		splitContainer2.SplitterWidth = 3;
		splitContainer2.TabIndex = 0;
		panel4.AutoSize = true;
		panel4.Controls.Add(webBrowser1);
		panel4.Location = new Point(217, 49);
		panel4.Margin = new Padding(2);
		panel4.Name = "panel4";
		panel4.Size = new Size(585, 322);
		panel4.TabIndex = 1;
		webBrowser1.Dock = DockStyle.Fill;
		webBrowser1.Location = new Point(0, 0);
		webBrowser1.Margin = new Padding(2);
		webBrowser1.MinimumSize = new Size(15, 16);
		webBrowser1.Name = "webBrowser1";
		webBrowser1.ScriptErrorsSuppressed = true;
		webBrowser1.ScrollBarsEnabled = false;
		webBrowser1.Size = new Size(585, 322);
		webBrowser1.TabIndex = 0;
		dgv2.AllowUserToAddRows = false;
		dataGridViewCellStyle72.BackColor = SystemColors.Control;
		dgv2.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle72;
		dgv2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		dgv2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
		dgv2.BackgroundColor = SystemColors.Control;
		dgv2.BorderStyle = BorderStyle.None;
		dgv2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dgv2.Columns.AddRange(Column16, Column17, Column18);
		dgv2.Location = new Point(2, 0);
		dgv2.Margin = new Padding(2);
		dgv2.Name = "dgv2";
		dgv2.ReadOnly = true;
		dgv2.RowTemplate.Height = 27;
		dgv2.Size = new Size(287, 397);
		dgv2.TabIndex = 0;
		dgv2.CellClick += dgv2_CellClick;
		dgv2.CellDoubleClick += dgv2_CellDoubleClick;
		dgv2.RowPostPaint += dgv2_RowPostPaint;
		Column16.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
		Column16.HeaderText = "涨停原因";
		Column16.Name = "Column16";
		Column16.ReadOnly = true;
		Column16.SortMode = DataGridViewColumnSortMode.NotSortable;
		Column16.Width = 80;
		Column17.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle73.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column17.DefaultCellStyle = dataGridViewCellStyle73;
		Column17.HeaderText = "数量";
		Column17.Name = "Column17";
		Column17.ReadOnly = true;
		Column17.SortMode = DataGridViewColumnSortMode.NotSortable;
		Column17.Width = 40;
		Column18.HeaderText = "热点分析";
		Column18.Name = "Column18";
		Column18.ReadOnly = true;
		Column18.SortMode = DataGridViewColumnSortMode.NotSortable;
		rtxt1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		rtxt1.ContextMenuStrip = contextMenuStrip2;
		rtxt1.Font = new Font("微软雅黑", 10.8f, FontStyle.Regular, GraphicsUnit.Point, 134);
		rtxt1.ForeColor = Color.Red;
		rtxt1.Location = new Point(0, 4);
		rtxt1.Margin = new Padding(2);
		rtxt1.Name = "rtxt1";
		rtxt1.Size = new Size(959, 95);
		rtxt1.TabIndex = 0;
		rtxt1.Text = "1.默认联动通达信,同花顺,大智慧，可同时联动，不用设置；在“设置”里设置调用通达信券商版。\n2.鼠标停留，会显示功能提示。所有表格都单击 双击 右键  ，不同表格会有不同功能。\n";
		tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		tabControl1.Controls.Add(tabPage1);
		tabControl1.Controls.Add(tabPage2);
		tabControl1.Controls.Add(tabPage4);
		tabControl1.Controls.Add(tabPage5);
		tabControl1.Controls.Add(tabPage6);
		tabControl1.Controls.Add(tabPage7);
		tabControl1.Controls.Add(tabPage8);
		tabControl1.Controls.Add(tabPage_0);
		tabControl1.Controls.Add(tabPage_1);
		tabControl1.Controls.Add(tabPage_2);
		tabControl1.Controls.Add(tabPage_3);
		tabControl1.Controls.Add(tabPage_4);
		tabControl1.Controls.Add(tabPage9);
		tabControl1.Controls.Add(tabPage3);
		tabControl1.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		tabControl1.ImeMode = ImeMode.Disable;
		tabControl1.ItemSize = new Size(92, 28);
		tabControl1.Location = new Point(0, 42);
		tabControl1.Margin = new Padding(2);
		tabControl1.Name = "tabControl1";
		tabControl1.SelectedIndex = 0;
		tabControl1.Size = new Size(1151, 565);
		tabControl1.TabIndex = 3;
		tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
		tabControl1.DoubleClick += tabControl1_DoubleClick;
		tabPage_0.Controls.Add((Control)(object)groupPanel1);
		tabPage_0.Controls.Add((Control)(object)panelEx2);
		tabPage_0.Location = new Point(4, 32);
		tabPage_0.Margin = new Padding(2);
		tabPage_0.Name = "tabPage10";
		tabPage_0.Padding = new Padding(2);
		tabPage_0.Size = new Size(1143, 529);
		tabPage_0.TabIndex = 9;
		tabPage_0.Text = "封板进级统计";
		tabPage_0.UseVisualStyleBackColor = true;
		((PanelControl)groupPanel1).CanvasColor = SystemColors.Control;
		((PanelControl)groupPanel1).ColorSchemeStyle = (eDotNetBarStyle)4;
		((Control)(object)groupPanel1).Controls.Add((Control)(object)labelX13);
		((Control)(object)groupPanel1).Controls.Add(radioButton7);
		((Control)(object)groupPanel1).Controls.Add(radioButton6);
		((Control)(object)groupPanel1).Controls.Add((Control)(object)buttonX_3);
		((Control)(object)groupPanel1).Controls.Add((Control)(object)labelX12);
		((Control)(object)groupPanel1).Controls.Add((Control)(object)labelX11);
		((Control)(object)groupPanel1).Controls.Add((Control)(object)textBoxX_1);
		((Control)(object)groupPanel1).Controls.Add((Control)(object)textBoxX_2);
		((Control)(object)groupPanel1).Controls.Add((Control)(object)textBoxX_3);
		((Control)(object)groupPanel1).Controls.Add((Control)(object)textBoxX_4);
		((Control)(object)groupPanel1).Controls.Add((Control)(object)labelX10);
		((Control)(object)groupPanel1).Controls.Add((Control)(object)labelX9);
		((Control)(object)groupPanel1).Controls.Add((Control)(object)labelX8);
		((Control)(object)groupPanel1).Controls.Add((Control)(object)labelX7);
		((Control)(object)groupPanel1).Controls.Add((Control)(object)labelX6);
		((Control)(object)groupPanel1).Controls.Add((Control)(object)labelX5);
		groupPanel1.DisabledBackColor = Color.Empty;
		((Control)(object)groupPanel1).Location = new Point(882, 27);
		((Control)(object)groupPanel1).Name = "groupPanel1";
		((Control)(object)groupPanel1).Size = new Size(253, 485);
		((PanelControl)groupPanel1).Style.BackColor2SchemePart = (eColorSchemePart)52;
		((PanelControl)groupPanel1).Style.BackColorGradientAngle = 90;
		((PanelControl)groupPanel1).Style.BackColorSchemePart = (eColorSchemePart)51;
		((PanelControl)groupPanel1).Style.BorderBottom = (eStyleBorderType)1;
		((PanelControl)groupPanel1).Style.BorderBottomWidth = 1;
		((PanelControl)groupPanel1).Style.BorderColorSchemePart = (eColorSchemePart)53;
		((PanelControl)groupPanel1).Style.BorderLeft = (eStyleBorderType)1;
		((PanelControl)groupPanel1).Style.BorderLeftWidth = 1;
		((PanelControl)groupPanel1).Style.BorderRight = (eStyleBorderType)1;
		((PanelControl)groupPanel1).Style.BorderRightWidth = 1;
		((PanelControl)groupPanel1).Style.BorderTop = (eStyleBorderType)1;
		((PanelControl)groupPanel1).Style.BorderTopWidth = 1;
		((PanelControl)groupPanel1).Style.CornerDiameter = 4;
		((PanelControl)groupPanel1).Style.CornerType = (eCornerType)2;
		((PanelControl)groupPanel1).Style.TextAlignment = (eStyleTextAlignment)1;
		((PanelControl)groupPanel1).Style.TextColorSchemePart = (eColorSchemePart)54;
		((PanelControl)groupPanel1).Style.TextLineAlignment = (eStyleTextAlignment)0;
		((PanelControl)groupPanel1).StyleMouseDown.CornerType = (eCornerType)1;
		((PanelControl)groupPanel1).StyleMouseOver.CornerType = (eCornerType)1;
		((Control)(object)groupPanel1).TabIndex = 4;
		((Control)(object)groupPanel1).Text = "补仓计算器";
		((BaseItemControl)labelX13).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)labelX13).Location = new Point(23, 406);
		((Control)(object)labelX13).Name = "labelX13";
		((Control)(object)labelX13).Size = new Size(183, 23);
		((Control)(object)labelX13).TabIndex = 15;
		((Control)(object)labelX13).Text = "未计算手续费税费等。";
		radioButton7.AutoSize = true;
		radioButton7.Location = new Point(124, 38);
		radioButton7.Name = "radioButton7";
		radioButton7.Size = new Size(47, 16);
		radioButton7.TabIndex = 14;
		radioButton7.Text = "减仓";
		radioButton7.UseVisualStyleBackColor = true;
		radioButton6.AutoSize = true;
		radioButton6.Checked = true;
		radioButton6.Location = new Point(61, 38);
		radioButton6.Name = "radioButton6";
		radioButton6.Size = new Size(47, 16);
		radioButton6.TabIndex = 13;
		radioButton6.TabStop = true;
		radioButton6.Text = "补仓";
		radioButton6.UseVisualStyleBackColor = true;
		((Control)(object)buttonX_3).AccessibleRole = AccessibleRole.PushButton;
		buttonX_3.ColorTable = (eButtonColor)3;
		((Control)(object)buttonX_3).Location = new Point(78, 301);
		((Control)(object)buttonX_3).Name = "buttonX13";
		((Control)(object)buttonX_3).Size = new Size(128, 38);
		((PopupItemControl)buttonX_3).Style = (eDotNetBarStyle)9;
		((Control)(object)buttonX_3).TabIndex = 12;
		((Control)(object)buttonX_3).Text = "计算";
		((Control)(object)buttonX_3).Click += buttonX13_Click_2;
		((BaseItemControl)labelX12).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)labelX12).Font = new Font("微软雅黑", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 134);
		((Control)(object)labelX12).ForeColor = Color.Red;
		((Control)(object)labelX12).Location = new Point(106, 262);
		((Control)(object)labelX12).Name = "labelX12";
		((Control)(object)labelX12).Size = new Size(100, 23);
		((Control)(object)labelX12).TabIndex = 11;
		((Control)(object)labelX12).Text = "0";
		labelX12.TextAlignment = StringAlignment.Center;
		((BaseItemControl)labelX11).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)labelX11).Location = new Point(106, 224);
		((Control)(object)labelX11).Name = "labelX11";
		((Control)(object)labelX11).Size = new Size(100, 23);
		((Control)(object)labelX11).TabIndex = 10;
		((Control)(object)labelX11).Text = "0";
		labelX11.TextAlignment = StringAlignment.Center;
		textBoxX_1.Border.Class = "TextBoxBorder";
		textBoxX_1.Border.CornerType = (eCornerType)1;
		((Control)(object)textBoxX_1).Location = new Point(106, 181);
		((Control)(object)textBoxX_1).Name = "textBoxX5";
		textBoxX_1.PreventEnterBeep = true;
		((Control)(object)textBoxX_1).Size = new Size(100, 21);
		((Control)(object)textBoxX_1).TabIndex = 9;
		((TextBox)(object)textBoxX_1).TextAlign = HorizontalAlignment.Center;
		((Control)(object)textBoxX_1).KeyPress += textBoxX5_KeyPress;
		textBoxX_2.Border.Class = "TextBoxBorder";
		textBoxX_2.Border.CornerType = (eCornerType)1;
		((Control)(object)textBoxX_2).Location = new Point(106, 150);
		((Control)(object)textBoxX_2).Name = "textBoxX4";
		textBoxX_2.PreventEnterBeep = true;
		((Control)(object)textBoxX_2).Size = new Size(100, 21);
		((Control)(object)textBoxX_2).TabIndex = 8;
		((TextBox)(object)textBoxX_2).TextAlign = HorizontalAlignment.Center;
		((Control)(object)textBoxX_2).KeyPress += textBoxX4_KeyPress;
		textBoxX_3.Border.Class = "TextBoxBorder";
		textBoxX_3.Border.CornerType = (eCornerType)1;
		((Control)(object)textBoxX_3).Location = new Point(106, 109);
		((Control)(object)textBoxX_3).Name = "textBoxX3";
		textBoxX_3.PreventEnterBeep = true;
		((Control)(object)textBoxX_3).Size = new Size(100, 21);
		((Control)(object)textBoxX_3).TabIndex = 7;
		((TextBox)(object)textBoxX_3).TextAlign = HorizontalAlignment.Center;
		((Control)(object)textBoxX_3).KeyPress += textBoxX3_KeyPress;
		textBoxX_4.Border.Class = "TextBoxBorder";
		textBoxX_4.Border.CornerType = (eCornerType)1;
		((Control)(object)textBoxX_4).Location = new Point(106, 80);
		((Control)(object)textBoxX_4).Name = "textBoxX2";
		textBoxX_4.PreventEnterBeep = true;
		((Control)(object)textBoxX_4).Size = new Size(100, 21);
		((Control)(object)textBoxX_4).TabIndex = 6;
		((TextBox)(object)textBoxX_4).TextAlign = HorizontalAlignment.Center;
		((Control)(object)textBoxX_4).KeyPress += textBoxX2_KeyPress;
		((BaseItemControl)labelX10).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)labelX10).Location = new Point(36, 262);
		((Control)(object)labelX10).Name = "labelX10";
		((Control)(object)labelX10).Size = new Size(75, 23);
		((Control)(object)labelX10).TabIndex = 5;
		((Control)(object)labelX10).Text = "补仓后成本";
		((BaseItemControl)labelX9).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)labelX9).Location = new Point(36, 224);
		((Control)(object)labelX9).Name = "labelX9";
		((Control)(object)labelX9).Size = new Size(75, 23);
		((Control)(object)labelX9).TabIndex = 4;
		((Control)(object)labelX9).Text = "总股数";
		((BaseItemControl)labelX8).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)labelX8).Location = new Point(36, 183);
		((Control)(object)labelX8).Name = "labelX8";
		((Control)(object)labelX8).Size = new Size(75, 23);
		((Control)(object)labelX8).TabIndex = 3;
		((Control)(object)labelX8).Text = "价格";
		((BaseItemControl)labelX7).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)labelX7).Location = new Point(36, 150);
		((Control)(object)labelX7).Name = "labelX7";
		((Control)(object)labelX7).Size = new Size(75, 23);
		((Control)(object)labelX7).TabIndex = 2;
		((Control)(object)labelX7).Text = "补减股数";
		((BaseItemControl)labelX6).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)labelX6).Location = new Point(36, 111);
		((Control)(object)labelX6).Name = "labelX6";
		((Control)(object)labelX6).Size = new Size(75, 23);
		((Control)(object)labelX6).TabIndex = 1;
		((Control)(object)labelX6).Text = "持仓成本";
		((BaseItemControl)labelX5).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)labelX5).Location = new Point(36, 80);
		((Control)(object)labelX5).Name = "labelX5";
		((Control)(object)labelX5).Size = new Size(75, 23);
		((Control)(object)labelX5).TabIndex = 0;
		((Control)(object)labelX5).Text = "持仓股数";
		panelEx2.CanvasColor = SystemColors.Control;
		panelEx2.ColorSchemeStyle = (eDotNetBarStyle)9;
		((Control)(object)panelEx2).Controls.Add(dataGridView2);
		((Control)(object)panelEx2).Controls.Add(dataGridView1);
		((Control)(object)panelEx2).Controls.Add((Control)(object)panelEx3);
		panelEx2.DisabledBackColor = Color.Empty;
		((Control)(object)panelEx2).Location = new Point(29, 13);
		((Control)(object)panelEx2).Margin = new Padding(2);
		((Control)(object)panelEx2).Name = "panelEx2";
		((Control)(object)panelEx2).Size = new Size(848, 499);
		panelEx2.Style.Alignment = StringAlignment.Center;
		panelEx2.Style.BackColor1.ColorSchemePart = (eColorSchemePart)51;
		panelEx2.Style.BackColor2.ColorSchemePart = (eColorSchemePart)52;
		panelEx2.Style.Border = (eBorderType)1;
		panelEx2.Style.BorderColor.ColorSchemePart = (eColorSchemePart)53;
		panelEx2.Style.ForeColor.ColorSchemePart = (eColorSchemePart)54;
		panelEx2.Style.GradientAngle = 90;
		((Control)(object)panelEx2).TabIndex = 0;
		dataGridView2.AllowUserToAddRows = false;
		dataGridView2.BackgroundColor = SystemColors.ControlLightLight;
		dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridView2.ColumnHeadersVisible = false;
		dataGridView2.Columns.AddRange(Column75, Column76, Column77, Column78, Column79, Column80, Column81, Column82);
		dataGridViewCellStyle74.Alignment = DataGridViewContentAlignment.TopCenter;
		dataGridViewCellStyle74.BackColor = SystemColors.Window;
		dataGridViewCellStyle74.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle74.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle74.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle74.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle74.WrapMode = DataGridViewTriState.False;
		dataGridView2.DefaultCellStyle = dataGridViewCellStyle74;
		dataGridView2.GridColor = SystemColors.Control;
		dataGridView2.Location = new Point(14, 270);
		dataGridView2.Name = "dataGridView2";
		dataGridView2.RowHeadersVisible = false;
		dataGridView2.RowTemplate.Height = 23;
		dataGridView2.Size = new Size(820, 215);
		dataGridView2.TabIndex = 8;
		dataGridView2.CellClick += dataGridView2_CellClick;
		Column75.HeaderText = "Column75";
		Column75.Name = "Column75";
		Column76.HeaderText = "Column76";
		Column76.Name = "Column76";
		Column77.HeaderText = "Column77";
		Column77.Name = "Column77";
		Column78.HeaderText = "Column78";
		Column78.Name = "Column78";
		Column79.HeaderText = "Column79";
		Column79.Name = "Column79";
		Column80.HeaderText = "Column80";
		Column80.Name = "Column80";
		Column81.HeaderText = "Column81";
		Column81.Name = "Column81";
		Column82.HeaderText = "Column82";
		Column82.Name = "Column82";
		dataGridView1.AllowUserToAddRows = false;
		dataGridView1.AllowUserToDeleteRows = false;
		dataGridViewCellStyle75.BackColor = Color.FromArgb(255, 255, 192);
		dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle75;
		dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle76.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle76.BackColor = SystemColors.Control;
		dataGridViewCellStyle76.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle76.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle76.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle76.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle76.WrapMode = DataGridViewTriState.True;
		dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle76;
		dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle77.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle77.BackColor = SystemColors.Window;
		dataGridViewCellStyle77.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle77.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle77.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle77.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle77.WrapMode = DataGridViewTriState.False;
		dataGridView1.DefaultCellStyle = dataGridViewCellStyle77;
		dataGridView1.Location = new Point(14, 51);
		dataGridView1.Margin = new Padding(2);
		dataGridView1.Name = "dataGridView1";
		dataGridViewCellStyle78.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle78.BackColor = SystemColors.Control;
		dataGridViewCellStyle78.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle78.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle78.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle78.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle78.WrapMode = DataGridViewTriState.True;
		dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle78;
		dataGridView1.RowHeadersVisible = false;
		dataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
		dataGridViewCellStyle79.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle79;
		dataGridView1.RowTemplate.Height = 27;
		dataGridView1.Size = new Size(820, 214);
		dataGridView1.TabIndex = 4;
		panelEx3.CanvasColor = SystemColors.Control;
		panelEx3.ColorSchemeStyle = (eDotNetBarStyle)9;
		((Control)(object)panelEx3).Controls.Add((Control)(object)buttonX_4);
		((Control)(object)panelEx3).Controls.Add((Control)(object)buttonX_5);
		((Control)(object)panelEx3).Controls.Add((Control)(object)dateTimeInput2);
		((Control)(object)panelEx3).Controls.Add((Control)(object)dateTimeInput1);
		((Control)(object)panelEx3).Controls.Add((Control)(object)buttonX9);
		((Control)(object)panelEx3).Controls.Add((Control)(object)buttonX8);
		((Control)(object)panelEx3).Controls.Add((Control)(object)labelX3);
		((Control)(object)panelEx3).Controls.Add((Control)(object)labelX2);
		panelEx3.DisabledBackColor = Color.Empty;
		((Control)(object)panelEx3).Location = new Point(14, 14);
		((Control)(object)panelEx3).Margin = new Padding(2);
		((Control)(object)panelEx3).Name = "panelEx3";
		((Control)(object)panelEx3).Size = new Size(820, 37);
		panelEx3.Style.Alignment = StringAlignment.Center;
		panelEx3.Style.BackColor1.ColorSchemePart = (eColorSchemePart)51;
		panelEx3.Style.BackColor2.ColorSchemePart = (eColorSchemePart)52;
		panelEx3.Style.Border = (eBorderType)1;
		panelEx3.Style.BorderColor.ColorSchemePart = (eColorSchemePart)53;
		panelEx3.Style.ForeColor.ColorSchemePart = (eColorSchemePart)54;
		panelEx3.Style.GradientAngle = 90;
		((Control)(object)panelEx3).TabIndex = 0;
		((Control)(object)buttonX_4).AccessibleRole = AccessibleRole.PushButton;
		buttonX_4.ColorTable = (eButtonColor)3;
		((Control)(object)buttonX_4).Location = new Point(490, 7);
		((Control)(object)buttonX_4).Name = "buttonX15";
		((Control)(object)buttonX_4).Size = new Size(30, 23);
		((PopupItemControl)buttonX_4).Style = (eDotNetBarStyle)9;
		((Control)(object)buttonX_4).TabIndex = 7;
		((Control)(object)buttonX_4).Text = ">";
		((Control)(object)buttonX_4).Click += buttonX15_Click_1;
		((Control)(object)buttonX_5).AccessibleRole = AccessibleRole.PushButton;
		buttonX_5.ColorTable = (eButtonColor)3;
		((Control)(object)buttonX_5).Location = new Point(345, 7);
		((Control)(object)buttonX_5).Name = "buttonX14";
		((Control)(object)buttonX_5).Size = new Size(30, 23);
		((PopupItemControl)buttonX_5).Style = (eDotNetBarStyle)9;
		((Control)(object)buttonX_5).TabIndex = 6;
		((Control)(object)buttonX_5).Text = "<";
		((Control)(object)buttonX_5).Click += buttonX14_Click_1;
		((VisualControlBase)dateTimeInput2).BackgroundStyle.Class = "DateTimeInputBackground";
		((VisualControlBase)dateTimeInput2).BackgroundStyle.CornerType = (eCornerType)1;
		dateTimeInput2.ButtonDropDown.Shortcut = (eShortcut)262184;
		dateTimeInput2.ButtonDropDown.Visible = true;
		dateTimeInput2.IsPopupCalendarOpen = false;
		((Control)(object)dateTimeInput2).Location = new Point(165, 8);
		((Control)(object)dateTimeInput2).Margin = new Padding(2);
		((CalendarBase)dateTimeInput2.MonthCalendar).BackgroundStyle.CornerType = (eCornerType)1;
		dateTimeInput2.MonthCalendar.CalendarDimensions = new Size(1, 1);
		dateTimeInput2.MonthCalendar.ClearButtonVisible = true;
		dateTimeInput2.MonthCalendar.Colors.Weekend.BackColor = Color.Gainsboro;
		dateTimeInput2.MonthCalendar.Colors.Weekend.TextColor = Color.Gray;
		dateTimeInput2.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = (eColorSchemePart)1;
		dateTimeInput2.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90;
		dateTimeInput2.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = (eColorSchemePart)0;
		dateTimeInput2.MonthCalendar.CommandsBackgroundStyle.BorderTop = (eStyleBorderType)1;
		dateTimeInput2.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = (eColorSchemePart)8;
		dateTimeInput2.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1;
		dateTimeInput2.MonthCalendar.CommandsBackgroundStyle.CornerType = (eCornerType)1;
		dateTimeInput2.MonthCalendar.DisplayMonth = new DateTime(2021, 11, 1, 0, 0, 0, 0);
		dateTimeInput2.MonthCalendar.FirstDayOfWeek = DayOfWeek.Monday;
		dateTimeInput2.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = (eColorSchemePart)52;
		dateTimeInput2.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90;
		dateTimeInput2.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = (eColorSchemePart)51;
		dateTimeInput2.MonthCalendar.NavigationBackgroundStyle.CornerType = (eCornerType)1;
		dateTimeInput2.MonthCalendar.TodayButtonVisible = true;
		((Control)(object)dateTimeInput2).Name = "dateTimeInput2";
		((Control)(object)dateTimeInput2).Size = new Size(108, 21);
		((PopupItemControl)dateTimeInput2).Style = (eDotNetBarStyle)9;
		((Control)(object)dateTimeInput2).TabIndex = 5;
		((VisualControlBase)dateTimeInput1).BackgroundStyle.Class = "DateTimeInputBackground";
		((VisualControlBase)dateTimeInput1).BackgroundStyle.CornerType = (eCornerType)1;
		dateTimeInput1.ButtonDropDown.Shortcut = (eShortcut)262184;
		dateTimeInput1.ButtonDropDown.Visible = true;
		dateTimeInput1.IsPopupCalendarOpen = false;
		((Control)(object)dateTimeInput1).Location = new Point(379, 8);
		((Control)(object)dateTimeInput1).Margin = new Padding(2);
		((CalendarBase)dateTimeInput1.MonthCalendar).BackgroundStyle.CornerType = (eCornerType)1;
		dateTimeInput1.MonthCalendar.CalendarDimensions = new Size(1, 1);
		dateTimeInput1.MonthCalendar.ClearButtonVisible = true;
		dateTimeInput1.MonthCalendar.Colors.Weekend.BackColor = Color.Gainsboro;
		dateTimeInput1.MonthCalendar.Colors.Weekend.TextColor = Color.Gray;
		dateTimeInput1.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = (eColorSchemePart)1;
		dateTimeInput1.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90;
		dateTimeInput1.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = (eColorSchemePart)0;
		dateTimeInput1.MonthCalendar.CommandsBackgroundStyle.BorderTop = (eStyleBorderType)1;
		dateTimeInput1.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = (eColorSchemePart)8;
		dateTimeInput1.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1;
		dateTimeInput1.MonthCalendar.CommandsBackgroundStyle.CornerType = (eCornerType)1;
		dateTimeInput1.MonthCalendar.DisplayMonth = new DateTime(2021, 11, 1, 0, 0, 0, 0);
		dateTimeInput1.MonthCalendar.FirstDayOfWeek = DayOfWeek.Monday;
		dateTimeInput1.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = (eColorSchemePart)52;
		dateTimeInput1.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90;
		dateTimeInput1.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = (eColorSchemePart)51;
		dateTimeInput1.MonthCalendar.NavigationBackgroundStyle.CornerType = (eCornerType)1;
		dateTimeInput1.MonthCalendar.TodayButtonVisible = true;
		dateTimeInput1.MonthCalendar.WeekOfYearRule = CalendarWeekRule.FirstFullWeek;
		((Control)(object)dateTimeInput1).Name = "dateTimeInput1";
		((Control)(object)dateTimeInput1).Size = new Size(108, 21);
		((PopupItemControl)dateTimeInput1).Style = (eDotNetBarStyle)9;
		((Control)(object)dateTimeInput1).TabIndex = 4;
		dateTimeInput1.ValueChanged += dateTimeInput1_ValueChanged;
		((Control)(object)dateTimeInput1).Click += dateTimeInput1_Click;
		((Control)(object)buttonX9).AccessibleRole = AccessibleRole.PushButton;
		buttonX9.ColorTable = (eButtonColor)3;
		((Control)(object)buttonX9).Location = new Point(650, 3);
		((Control)(object)buttonX9).Margin = new Padding(2);
		((Control)(object)buttonX9).Name = "buttonX9";
		((Control)(object)buttonX9).Size = new Size(70, 29);
		((PopupItemControl)buttonX9).Style = (eDotNetBarStyle)9;
		((Control)(object)buttonX9).TabIndex = 3;
		((Control)(object)buttonX9).Text = "开始统计";
		((Control)(object)buttonX9).Click += buttonX9_Click_1;
		((Control)(object)buttonX8).AccessibleRole = AccessibleRole.PushButton;
		buttonX8.ColorTable = (eButtonColor)3;
		((Control)(object)buttonX8).Location = new Point(562, 3);
		((Control)(object)buttonX8).Margin = new Padding(2);
		((Control)(object)buttonX8).Name = "buttonX8";
		((Control)(object)buttonX8).Size = new Size(70, 29);
		((PopupItemControl)buttonX8).Style = (eDotNetBarStyle)9;
		((Control)(object)buttonX8).TabIndex = 2;
		((Control)(object)buttonX8).Text = "导出EXCEL";
		((Control)(object)buttonX8).Click += buttonX8_Click_1;
		((Control)(object)labelX3).AutoSize = true;
		((BaseItemControl)labelX3).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)labelX3).Location = new Point(315, 10);
		((Control)(object)labelX3).Margin = new Padding(2);
		((Control)(object)labelX3).Name = "labelX3";
		((Control)(object)labelX3).Size = new Size(31, 18);
		((Control)(object)labelX3).TabIndex = 1;
		((Control)(object)labelX3).Text = "今日";
		((Control)(object)labelX2).AutoSize = true;
		((BaseItemControl)labelX2).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)labelX2).Location = new Point(132, 10);
		((Control)(object)labelX2).Margin = new Padding(2);
		((Control)(object)labelX2).Name = "labelX2";
		((Control)(object)labelX2).Size = new Size(31, 18);
		((Control)(object)labelX2).TabIndex = 0;
		((Control)(object)labelX2).Text = "昨日";
		tabPage_1.Controls.Add(toolStrip1);
		tabPage_1.Controls.Add(webBrowser9);
		tabPage_1.Location = new Point(4, 32);
		tabPage_1.Margin = new Padding(2);
		tabPage_1.Name = "tabPage11";
		tabPage_1.Padding = new Padding(2);
		tabPage_1.Size = new Size(1143, 529);
		tabPage_1.TabIndex = 10;
		tabPage_1.Text = "盘前新闻";
		tabPage_1.UseVisualStyleBackColor = true;
		toolStrip1.AutoSize = false;
		toolStrip1.BackColor = Color.Firebrick;
		toolStrip1.Items.AddRange(new ToolStripItem[17]
		{
			toolStripTextBox1, toolStripButton15, toolStripSeparator2, toolStripButton1, toolStripButton2, toolStripButton3, toolStripButton4, toolStripSeparator1, toolStripButton5, toolStripButton6,
			toolStripButton7, toolStripButton11, toolStripButton12, toolStripButton13, toolStripButton14, toolStripButton16, toolStripButton17
		});
		toolStrip1.Location = new Point(2, 2);
		toolStrip1.Name = "toolStrip1";
		toolStrip1.Size = new Size(1139, 36);
		toolStrip1.TabIndex = 17;
		toolStrip1.Text = "toolStrip1";
		toolStripTextBox1.AutoSize = false;
		toolStripTextBox1.Font = new Font("Microsoft YaHei UI", 9f);
		toolStripTextBox1.Name = "toolStripTextBox1";
		toolStripTextBox1.Size = new Size(160, 23);
		toolStripTextBox1.KeyDown += toolStripTextBox1_KeyDown;
		toolStripTextBox1.KeyPress += toolStripTextBox1_KeyPress;
		toolStripButton15.DisplayStyle = ToolStripItemDisplayStyle.Text;
		toolStripButton15.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		toolStripButton15.ForeColor = SystemColors.ButtonHighlight;
		toolStripButton15.Image = (Image)componentResourceManager.GetObject("toolStripButton15.Image");
		toolStripButton15.ImageTransparentColor = Color.Magenta;
		toolStripButton15.Name = "toolStripButton15";
		toolStripButton15.Size = new Size(44, 33);
		toolStripButton15.Text = "前  往";
		toolStripButton15.Click += toolStripButton15_Click;
		toolStripSeparator2.Name = "toolStripSeparator2";
		toolStripSeparator2.Size = new Size(6, 36);
		toolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Text;
		toolStripButton1.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		toolStripButton1.ForeColor = SystemColors.ButtonHighlight;
		toolStripButton1.Image = (Image)componentResourceManager.GetObject("toolStripButton1.Image");
		toolStripButton1.ImageTransparentColor = Color.Magenta;
		toolStripButton1.Name = "toolStripButton1";
		toolStripButton1.Size = new Size(36, 33);
		toolStripButton1.Text = "后退";
		toolStripButton1.Click += toolStripButton1_Click;
		toolStripButton2.DisplayStyle = ToolStripItemDisplayStyle.Text;
		toolStripButton2.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		toolStripButton2.ForeColor = SystemColors.ButtonHighlight;
		toolStripButton2.Image = (Image)componentResourceManager.GetObject("toolStripButton2.Image");
		toolStripButton2.ImageTransparentColor = Color.Magenta;
		toolStripButton2.Name = "toolStripButton2";
		toolStripButton2.Size = new Size(36, 33);
		toolStripButton2.Text = "前进";
		toolStripButton2.Click += toolStripButton2_Click;
		toolStripButton3.DisplayStyle = ToolStripItemDisplayStyle.Text;
		toolStripButton3.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		toolStripButton3.ForeColor = SystemColors.ButtonHighlight;
		toolStripButton3.Image = (Image)componentResourceManager.GetObject("toolStripButton3.Image");
		toolStripButton3.ImageTransparentColor = Color.Magenta;
		toolStripButton3.Name = "toolStripButton3";
		toolStripButton3.Size = new Size(36, 33);
		toolStripButton3.Text = "刷新";
		toolStripButton3.Click += toolStripButton3_Click;
		toolStripButton4.DisplayStyle = ToolStripItemDisplayStyle.Text;
		toolStripButton4.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		toolStripButton4.ForeColor = SystemColors.ButtonHighlight;
		toolStripButton4.Image = (Image)componentResourceManager.GetObject("toolStripButton4.Image");
		toolStripButton4.ImageTransparentColor = Color.Magenta;
		toolStripButton4.Name = "toolStripButton4";
		toolStripButton4.Size = new Size(36, 33);
		toolStripButton4.Text = "主页";
		toolStripButton4.Click += toolStripButton4_Click;
		toolStripSeparator1.Name = "toolStripSeparator1";
		toolStripSeparator1.Size = new Size(6, 36);
		toolStripButton5.DisplayStyle = ToolStripItemDisplayStyle.Text;
		toolStripButton5.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		toolStripButton5.ForeColor = SystemColors.ButtonHighlight;
		toolStripButton5.Image = (Image)componentResourceManager.GetObject("toolStripButton5.Image");
		toolStripButton5.ImageTransparentColor = Color.Magenta;
		toolStripButton5.Name = "toolStripButton5";
		toolStripButton5.Size = new Size(72, 33);
		toolStripButton5.Text = "机会早知道";
		toolStripButton5.Click += toolStripButton5_Click;
		toolStripButton6.DisplayStyle = ToolStripItemDisplayStyle.Text;
		toolStripButton6.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		toolStripButton6.ForeColor = SystemColors.ButtonHighlight;
		toolStripButton6.Image = (Image)componentResourceManager.GetObject("toolStripButton6.Image");
		toolStripButton6.ImageTransparentColor = Color.Magenta;
		toolStripButton6.Name = "toolStripButton6";
		toolStripButton6.Size = new Size(60, 33);
		toolStripButton6.Text = "维赛早餐";
		toolStripButton6.Click += toolStripButton6_Click;
		toolStripButton7.DisplayStyle = ToolStripItemDisplayStyle.Text;
		toolStripButton7.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		toolStripButton7.ForeColor = SystemColors.ButtonHighlight;
		toolStripButton7.Image = (Image)componentResourceManager.GetObject("toolStripButton7.Image");
		toolStripButton7.ImageTransparentColor = Color.Magenta;
		toolStripButton7.Name = "toolStripButton7";
		toolStripButton7.Size = new Size(60, 33);
		toolStripButton7.Text = "今日攻略";
		toolStripButton7.Click += toolStripButton7_Click;
		toolStripButton11.DisplayStyle = ToolStripItemDisplayStyle.Text;
		toolStripButton11.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		toolStripButton11.ForeColor = SystemColors.ButtonHighlight;
		toolStripButton11.Image = (Image)componentResourceManager.GetObject("toolStripButton11.Image");
		toolStripButton11.ImageTransparentColor = Color.Magenta;
		toolStripButton11.Name = "toolStripButton11";
		toolStripButton11.Size = new Size(48, 33);
		toolStripButton11.Text = "财联社";
		toolStripButton11.Click += toolStripButton11_Click;
		toolStripButton12.DisplayStyle = ToolStripItemDisplayStyle.Text;
		toolStripButton12.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		toolStripButton12.ForeColor = SystemColors.ButtonHighlight;
		toolStripButton12.Image = (Image)componentResourceManager.GetObject("toolStripButton12.Image");
		toolStripButton12.ImageTransparentColor = Color.Magenta;
		toolStripButton12.Name = "toolStripButton12";
		toolStripButton12.Size = new Size(60, 33);
		toolStripButton12.Text = "大盘分析";
		toolStripButton12.Click += toolStripButton12_Click;
		toolStripButton13.DisplayStyle = ToolStripItemDisplayStyle.Text;
		toolStripButton13.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		toolStripButton13.ForeColor = SystemColors.ButtonHighlight;
		toolStripButton13.Image = (Image)componentResourceManager.GetObject("toolStripButton13.Image");
		toolStripButton13.ImageTransparentColor = Color.Magenta;
		toolStripButton13.Name = "toolStripButton13";
		toolStripButton13.Size = new Size(60, 33);
		toolStripButton13.Text = "投资日历";
		toolStripButton13.Click += toolStripButton13_Click;
		toolStripButton14.DisplayStyle = ToolStripItemDisplayStyle.Text;
		toolStripButton14.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		toolStripButton14.ForeColor = SystemColors.ButtonHighlight;
		toolStripButton14.Image = (Image)componentResourceManager.GetObject("toolStripButton14.Image");
		toolStripButton14.ImageTransparentColor = Color.Magenta;
		toolStripButton14.Name = "toolStripButton14";
		toolStripButton14.Size = new Size(60, 33);
		toolStripButton14.Text = "今日股市";
		toolStripButton14.Click += toolStripButton14_Click;
		toolStripButton16.DisplayStyle = ToolStripItemDisplayStyle.Text;
		toolStripButton16.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		toolStripButton16.ForeColor = SystemColors.ButtonHighlight;
		toolStripButton16.Image = (Image)componentResourceManager.GetObject("toolStripButton16.Image");
		toolStripButton16.ImageTransparentColor = Color.Magenta;
		toolStripButton16.Name = "toolStripButton16";
		toolStripButton16.Size = new Size(60, 33);
		toolStripButton16.Text = "深证互动";
		toolStripButton16.Click += toolStripButton16_Click;
		toolStripButton17.DisplayStyle = ToolStripItemDisplayStyle.Text;
		toolStripButton17.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 134);
		toolStripButton17.ForeColor = SystemColors.ButtonHighlight;
		toolStripButton17.Image = (Image)componentResourceManager.GetObject("toolStripButton17.Image");
		toolStripButton17.ImageTransparentColor = Color.Magenta;
		toolStripButton17.Name = "toolStripButton17";
		toolStripButton17.Size = new Size(60, 33);
		toolStripButton17.Text = "上证互动";
		toolStripButton17.Click += toolStripButton17_Click;
		webBrowser9.AllowWebBrowserDrop = false;
		webBrowser9.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		webBrowser9.IsWebBrowserContextMenuEnabled = false;
		webBrowser9.Location = new Point(2, 29);
		webBrowser9.Margin = new Padding(2);
		webBrowser9.MinimumSize = new Size(15, 16);
		webBrowser9.Name = "webBrowser9";
		webBrowser9.ScriptErrorsSuppressed = true;
		webBrowser9.Size = new Size(1139, 490);
		webBrowser9.TabIndex = 0;
		webBrowser9.WebBrowserShortcutsEnabled = false;
		webBrowser9.DocumentCompleted += webBrowser9_DocumentCompleted;
		webBrowser9.Navigated += webBrowser9_Navigated;
		webBrowser9.NewWindow += webBrowser9_NewWindow;
		tabPage_2.Controls.Add(splitContainer7);
		tabPage_2.Location = new Point(4, 32);
		tabPage_2.Name = "tabPage12";
		tabPage_2.Padding = new Padding(3);
		tabPage_2.Size = new Size(1143, 529);
		tabPage_2.TabIndex = 11;
		tabPage_2.Text = "TDX板块周期表";
		tabPage_2.UseVisualStyleBackColor = true;
		splitContainer7.Dock = DockStyle.Fill;
		splitContainer7.Location = new Point(3, 3);
		splitContainer7.Name = "splitContainer7";
		splitContainer7.Orientation = Orientation.Horizontal;
		splitContainer7.Panel1.Controls.Add((Control)(object)buttonX_0);
		splitContainer7.Panel2.AutoScroll = true;
		splitContainer7.Panel2.Controls.Add(webBrowser10);
		splitContainer7.Size = new Size(1137, 523);
		splitContainer7.SplitterDistance = 58;
		splitContainer7.TabIndex = 0;
		((Control)(object)buttonX_0).AccessibleRole = AccessibleRole.PushButton;
		buttonX_0.ColorTable = (eButtonColor)3;
		((Control)(object)buttonX_0).Location = new Point(856, 3);
		((Control)(object)buttonX_0).Name = "buttonX11";
		((Control)(object)buttonX_0).Size = new Size(75, 34);
		((PopupItemControl)buttonX_0).Style = (eDotNetBarStyle)9;
		((Control)(object)buttonX_0).TabIndex = 0;
		((Control)(object)buttonX_0).Text = "刷新";
		((Control)(object)buttonX_0).Click += buttonX11_Click;
		webBrowser10.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		webBrowser10.Location = new Point(5, 3);
		webBrowser10.MinimumSize = new Size(20, 20);
		webBrowser10.Name = "webBrowser10";
		webBrowser10.ScriptErrorsSuppressed = true;
		webBrowser10.ScrollBarsEnabled = false;
		webBrowser10.Size = new Size(1127, 455);
		webBrowser10.TabIndex = 0;
		webBrowser10.DocumentCompleted += webBrowser10_DocumentCompleted;
		tabPage_3.Controls.Add(button34);
		tabPage_3.Controls.Add((Control)(object)checkBoxX_0);
		tabPage_3.Controls.Add(label4);
		tabPage_3.Controls.Add(splitContainer8);
		tabPage_3.Controls.Add((Control)(object)buttonX_1);
		tabPage_3.Controls.Add((Control)(object)buttonX_2);
		tabPage_3.Location = new Point(4, 32);
		tabPage_3.Name = "tabPage13";
		tabPage_3.Padding = new Padding(3);
		tabPage_3.Size = new Size(1143, 529);
		tabPage_3.TabIndex = 12;
		tabPage_3.Text = "开盘啦涨停分析";
		tabPage_3.UseVisualStyleBackColor = true;
		button34.FlatStyle = FlatStyle.Flat;
		button34.Location = new Point(591, 8);
		button34.Name = "button34";
		button34.Size = new Size(96, 23);
		button34.TabIndex = 5;
		button34.Text = "标记通达信";
		button34.UseVisualStyleBackColor = true;
		button34.Click += button34_Click;
		((BaseItemControl)checkBoxX_0).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)checkBoxX_0).Location = new Point(704, 8);
		((Control)(object)checkBoxX_0).Name = "checkBoxX1";
		((Control)(object)checkBoxX_0).Size = new Size(100, 23);
		((BaseItemControl)checkBoxX_0).Style = (eDotNetBarStyle)9;
		((Control)(object)checkBoxX_0).TabIndex = 4;
		((Control)(object)checkBoxX_0).Text = "不复盘ST";
		checkBoxX_0.CheckedChanged += checkBoxX1_CheckedChanged;
		label4.AutoSize = true;
		label4.Font = new Font("微软雅黑", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 134);
		label4.ForeColor = Color.Red;
		label4.Location = new Point(37, 11);
		label4.Name = "label4";
		label4.Size = new Size(315, 19);
		label4.TabIndex = 3;
		label4.Text = "注意：数据要到16:30点后龙虎榜更新才有数据。\r\n";
		splitContainer8.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		splitContainer8.FixedPanel = FixedPanel.Panel2;
		splitContainer8.Location = new Point(3, 37);
		splitContainer8.Name = "splitContainer8";
		splitContainer8.Orientation = Orientation.Horizontal;
		splitContainer8.Panel1.Controls.Add(splitContainer9);
		splitContainer8.Panel2.Controls.Add((Control)(object)ritBox1);
		splitContainer8.Size = new Size(1134, 486);
		splitContainer8.SplitterDistance = 381;
		splitContainer8.TabIndex = 2;
		splitContainer9.Dock = DockStyle.Fill;
		splitContainer9.FixedPanel = FixedPanel.Panel2;
		splitContainer9.Location = new Point(0, 0);
		splitContainer9.Name = "splitContainer9";
		splitContainer9.Panel1.Controls.Add(dgv11);
		splitContainer9.Panel2.Controls.Add(dgv12);
		splitContainer9.Size = new Size(1134, 381);
		splitContainer9.SplitterDistance = 908;
		splitContainer9.TabIndex = 0;
		dgv11.AllowUserToAddRows = false;
		dataGridViewCellStyle80.BackColor = SystemColors.Control;
		dgv11.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle80;
		dgv11.BackgroundColor = SystemColors.Control;
		dgv11.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dgv11.Columns.AddRange(Column63, Column64, Column65, Column66, Column67, Column68, Column69, Column70, Column71, Column72);
		dgv11.Dock = DockStyle.Fill;
		dgv11.Location = new Point(0, 0);
		dgv11.Name = "dgv11";
		dgv11.ReadOnly = true;
		dgv11.RowTemplate.Height = 23;
		dgv11.Size = new Size(908, 381);
		dgv11.TabIndex = 0;
		dgv11.CellClick += dgv11_CellClick;
		dgv11.CellDoubleClick += dgv11_CellDoubleClick;
		dgv11.RowPostPaint += dgv11_RowPostPaint;
		Column63.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle81.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column63.DefaultCellStyle = dataGridViewCellStyle81;
		Column63.HeaderText = "代码";
		Column63.Name = "Column63";
		Column63.ReadOnly = true;
		Column63.Width = 54;
		dataGridViewCellStyle82.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column64.DefaultCellStyle = dataGridViewCellStyle82;
		Column64.HeaderText = "名称";
		Column64.Name = "Column64";
		Column64.ReadOnly = true;
		Column65.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle83.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle83.Format = "T";
		dataGridViewCellStyle83.NullValue = null;
		Column65.DefaultCellStyle = dataGridViewCellStyle83;
		Column65.HeaderText = "涨停时间";
		Column65.Name = "Column65";
		Column65.ReadOnly = true;
		Column65.Width = 78;
		Column66.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle84.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column66.DefaultCellStyle = dataGridViewCellStyle84;
		Column66.HeaderText = "几天几板";
		Column66.Name = "Column66";
		Column66.ReadOnly = true;
		Column66.Width = 78;
		Column67.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle85.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column67.DefaultCellStyle = dataGridViewCellStyle85;
		Column67.HeaderText = "主力净额";
		Column67.Name = "Column67";
		Column67.ReadOnly = true;
		Column67.Width = 78;
		Column68.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle86.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column68.DefaultCellStyle = dataGridViewCellStyle86;
		Column68.HeaderText = "成交额";
		Column68.Name = "Column68";
		Column68.ReadOnly = true;
		Column68.Width = 66;
		Column69.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle87.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column69.DefaultCellStyle = dataGridViewCellStyle87;
		Column69.HeaderText = "换手";
		Column69.Name = "Column69";
		Column69.ReadOnly = true;
		Column69.Width = 54;
		Column70.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle88.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column70.DefaultCellStyle = dataGridViewCellStyle88;
		Column70.HeaderText = "实际流通";
		Column70.Name = "Column70";
		Column70.ReadOnly = true;
		Column70.Width = 78;
		Column71.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle89.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column71.DefaultCellStyle = dataGridViewCellStyle89;
		Column71.HeaderText = "涨停原因";
		Column71.Name = "Column71";
		Column71.ReadOnly = true;
		Column71.Width = 78;
		Column72.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
		Column72.HeaderText = "涨停分析";
		Column72.Name = "Column72";
		Column72.ReadOnly = true;
		Column72.Width = 78;
		dgv12.AllowUserToAddRows = false;
		dataGridViewCellStyle90.BackColor = SystemColors.Control;
		dgv12.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle90;
		dgv12.BackgroundColor = SystemColors.Control;
		dgv12.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dgv12.Columns.AddRange(Column73, Column74);
		dgv12.Dock = DockStyle.Fill;
		dgv12.Location = new Point(0, 0);
		dgv12.Name = "dgv12";
		dgv12.ReadOnly = true;
		dgv12.RowTemplate.Height = 23;
		dgv12.Size = new Size(222, 381);
		dgv12.TabIndex = 0;
		dgv12.CellClick += dgv12_CellClick;
		dgv12.CellDoubleClick += dgv12_CellDoubleClick;
		dgv12.RowPostPaint += dgv12_RowPostPaint;
		Column73.HeaderText = "板块";
		Column73.Name = "Column73";
		Column73.ReadOnly = true;
		Column74.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
		Column74.HeaderText = "数量";
		Column74.Name = "Column74";
		Column74.ReadOnly = true;
		Column74.Width = 54;
		((ControlWithBackgroundStyle)ritBox1).BackgroundStyle.Class = "RichTextBoxBorder";
		((ControlWithBackgroundStyle)ritBox1).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ritBox1).Dock = DockStyle.Fill;
		((Control)(object)ritBox1).Font = new Font("微软雅黑", 10.5f, FontStyle.Regular, GraphicsUnit.Point, 134);
		((Control)(object)ritBox1).ForeColor = Color.Red;
		((Control)(object)ritBox1).Location = new Point(0, 0);
		((Control)(object)ritBox1).Name = "ritBox1";
		ritBox1.Rtf = componentResourceManager.GetString("ritBox1.Rtf");
		((Control)(object)ritBox1).Size = new Size(1134, 101);
		((Control)(object)ritBox1).TabIndex = 0;
		((Control)(object)buttonX_1).AccessibleRole = AccessibleRole.PushButton;
		((Control)(object)buttonX_1).Anchor = AnchorStyles.Top | AnchorStyles.Right;
		buttonX_1.ColorTable = (eButtonColor)3;
		((Control)(object)buttonX_1).Location = new Point(931, 8);
		((Control)(object)buttonX_1).Name = "buttonX12";
		((Control)(object)buttonX_1).Size = new Size(75, 23);
		((PopupItemControl)buttonX_1).Style = (eDotNetBarStyle)9;
		((Control)(object)buttonX_1).TabIndex = 1;
		((Control)(object)buttonX_1).Text = "导出EXCEL";
		((Control)(object)buttonX_1).Click += buttonX12_Click_1;
		((Control)(object)buttonX_2).AccessibleRole = AccessibleRole.PushButton;
		((Control)(object)buttonX_2).Anchor = AnchorStyles.Top | AnchorStyles.Right;
		buttonX_2.ColorTable = (eButtonColor)3;
		((Control)(object)buttonX_2).Location = new Point(831, 8);
		((Control)(object)buttonX_2).Name = "buttonX10";
		((Control)(object)buttonX_2).Size = new Size(75, 23);
		((PopupItemControl)buttonX_2).Style = (eDotNetBarStyle)9;
		((Control)(object)buttonX_2).TabIndex = 0;
		((Control)(object)buttonX_2).Text = "开盘啦复盘";
		((Control)(object)buttonX_2).Click += buttonX10_Click_2;
		tabPage_4.Controls.Add(button31);
		tabPage_4.Controls.Add(textBox4);
		tabPage_4.Controls.Add(Hdgv6);
		tabPage_4.Controls.Add(Hdgv5);
		tabPage_4.Controls.Add(Hdgv4);
		tabPage_4.Controls.Add(Hdgv3);
		tabPage_4.Controls.Add(Hdgv2);
		tabPage_4.Controls.Add(button27);
		tabPage_4.Controls.Add(button26);
		tabPage_4.Controls.Add(dateTimePicker1);
		tabPage_4.Controls.Add(button24);
		tabPage_4.Controls.Add(Hdgv1);
		tabPage_4.Controls.Add(label10);
		tabPage_4.Controls.Add(label9);
		tabPage_4.Controls.Add(label8);
		tabPage_4.Controls.Add(label7);
		tabPage_4.Controls.Add(label6);
		tabPage_4.Location = new Point(4, 32);
		tabPage_4.Name = "tabPage14";
		tabPage_4.Padding = new Padding(3);
		tabPage_4.Size = new Size(1143, 529);
		tabPage_4.TabIndex = 13;
		tabPage_4.Text = "游资龙虎榜";
		tabPage_4.UseVisualStyleBackColor = true;
		button31.FlatStyle = FlatStyle.Flat;
		button31.Location = new Point(427, 10);
		button31.Name = "button31";
		button31.Size = new Size(75, 23);
		button31.TabIndex = 17;
		button31.Text = "查找";
		button31.UseVisualStyleBackColor = true;
		textBox4.Location = new Point(324, 11);
		textBox4.Name = "textBox4";
		textBox4.Size = new Size(100, 21);
		textBox4.TabIndex = 16;
		textBox4.TextAlign = HorizontalAlignment.Center;
		textBox4.Click += textBox4_Click;
		textBox4.KeyPress += textBox4_KeyPress;
		Hdgv6.AllowUserToAddRows = false;
		Hdgv6.AllowUserToDeleteRows = false;
		Hdgv6.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle91.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle91.BackColor = SystemColors.Control;
		dataGridViewCellStyle91.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle91.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle91.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle91.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle91.WrapMode = DataGridViewTriState.True;
		Hdgv6.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle91;
		Hdgv6.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		Hdgv6.Columns.AddRange(dataGridViewTextBoxColumn30, dataGridViewTextBoxColumn31, dataGridViewTextBoxColumn32, dataGridViewTextBoxColumn33);
		dataGridViewCellStyle92.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle92.BackColor = SystemColors.Window;
		dataGridViewCellStyle92.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle92.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle92.SelectionBackColor = Color.DeepPink;
		dataGridViewCellStyle92.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle92.WrapMode = DataGridViewTriState.False;
		Hdgv6.DefaultCellStyle = dataGridViewCellStyle92;
		Hdgv6.Location = new Point(761, 294);
		Hdgv6.Name = "Hdgv6";
		Hdgv6.ReadOnly = true;
		dataGridViewCellStyle93.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle93.BackColor = SystemColors.Control;
		dataGridViewCellStyle93.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle93.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle93.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle93.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle93.WrapMode = DataGridViewTriState.True;
		Hdgv6.RowHeadersDefaultCellStyle = dataGridViewCellStyle93;
		Hdgv6.RowHeadersWidth = 50;
		dataGridViewCellStyle94.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle94.WrapMode = DataGridViewTriState.True;
		Hdgv6.RowsDefaultCellStyle = dataGridViewCellStyle94;
		Hdgv6.RowTemplate.Height = 36;
		Hdgv6.Size = new Size(370, 230);
		Hdgv6.TabIndex = 15;
		Hdgv6.CellClick += Hdgv6_CellClick;
		Hdgv6.CellContentClick += Hdgv6_CellContentClick;
		Hdgv6.CellDoubleClick += Hdgv6_CellDoubleClick;
		Hdgv6.RowStateChanged += Hdgv6_RowStateChanged;
		dataGridViewTextBoxColumn30.HeaderText = "股票名称";
		dataGridViewTextBoxColumn30.Name = "dataGridViewTextBoxColumn30";
		dataGridViewTextBoxColumn30.ReadOnly = true;
		dataGridViewTextBoxColumn30.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn30.Width = 70;
		dataGridViewTextBoxColumn31.HeaderText = "游资";
		dataGridViewTextBoxColumn31.Name = "dataGridViewTextBoxColumn31";
		dataGridViewTextBoxColumn31.ReadOnly = true;
		dataGridViewTextBoxColumn31.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn31.Width = 120;
		dataGridViewTextBoxColumn32.HeaderText = "涨幅";
		dataGridViewTextBoxColumn32.Name = "dataGridViewTextBoxColumn32";
		dataGridViewTextBoxColumn32.ReadOnly = true;
		dataGridViewTextBoxColumn32.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn32.Width = 50;
		dataGridViewTextBoxColumn33.HeaderText = "净买";
		dataGridViewTextBoxColumn33.Name = "dataGridViewTextBoxColumn33";
		dataGridViewTextBoxColumn33.ReadOnly = true;
		dataGridViewTextBoxColumn33.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn33.Width = 60;
		Hdgv5.AllowUserToAddRows = false;
		Hdgv5.AllowUserToDeleteRows = false;
		Hdgv5.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle95.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle95.BackColor = SystemColors.Control;
		dataGridViewCellStyle95.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle95.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle95.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle95.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle95.WrapMode = DataGridViewTriState.True;
		Hdgv5.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle95;
		Hdgv5.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		Hdgv5.Columns.AddRange(dataGridViewTextBoxColumn26, dataGridViewTextBoxColumn27, dataGridViewTextBoxColumn28, dataGridViewTextBoxColumn29);
		dataGridViewCellStyle96.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle96.BackColor = SystemColors.Window;
		dataGridViewCellStyle96.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle96.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle96.SelectionBackColor = Color.DeepPink;
		dataGridViewCellStyle96.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle96.WrapMode = DataGridViewTriState.False;
		Hdgv5.DefaultCellStyle = dataGridViewCellStyle96;
		Hdgv5.Location = new Point(385, 294);
		Hdgv5.Name = "Hdgv5";
		Hdgv5.ReadOnly = true;
		dataGridViewCellStyle97.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle97.BackColor = SystemColors.Control;
		dataGridViewCellStyle97.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle97.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle97.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle97.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle97.WrapMode = DataGridViewTriState.True;
		Hdgv5.RowHeadersDefaultCellStyle = dataGridViewCellStyle97;
		Hdgv5.RowHeadersWidth = 50;
		dataGridViewCellStyle98.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle98.WrapMode = DataGridViewTriState.True;
		Hdgv5.RowsDefaultCellStyle = dataGridViewCellStyle98;
		Hdgv5.RowTemplate.Height = 36;
		Hdgv5.Size = new Size(370, 230);
		Hdgv5.TabIndex = 14;
		Hdgv5.CellClick += Hdgv5_CellClick;
		Hdgv5.CellDoubleClick += Hdgv5_CellDoubleClick;
		Hdgv5.RowStateChanged += Hdgv5_RowStateChanged;
		dataGridViewTextBoxColumn26.HeaderText = "股票名称";
		dataGridViewTextBoxColumn26.Name = "dataGridViewTextBoxColumn26";
		dataGridViewTextBoxColumn26.ReadOnly = true;
		dataGridViewTextBoxColumn26.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn26.Width = 70;
		dataGridViewTextBoxColumn27.HeaderText = "游资";
		dataGridViewTextBoxColumn27.Name = "dataGridViewTextBoxColumn27";
		dataGridViewTextBoxColumn27.ReadOnly = true;
		dataGridViewTextBoxColumn27.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn27.Width = 120;
		dataGridViewTextBoxColumn28.HeaderText = "涨幅";
		dataGridViewTextBoxColumn28.Name = "dataGridViewTextBoxColumn28";
		dataGridViewTextBoxColumn28.ReadOnly = true;
		dataGridViewTextBoxColumn28.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn28.Width = 50;
		dataGridViewTextBoxColumn29.HeaderText = "净买";
		dataGridViewTextBoxColumn29.Name = "dataGridViewTextBoxColumn29";
		dataGridViewTextBoxColumn29.ReadOnly = true;
		dataGridViewTextBoxColumn29.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn29.Width = 60;
		Hdgv4.AllowUserToAddRows = false;
		Hdgv4.AllowUserToDeleteRows = false;
		Hdgv4.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle99.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle99.BackColor = SystemColors.Control;
		dataGridViewCellStyle99.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle99.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle99.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle99.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle99.WrapMode = DataGridViewTriState.True;
		Hdgv4.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle99;
		Hdgv4.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		Hdgv4.Columns.AddRange(dataGridViewTextBoxColumn22, dataGridViewTextBoxColumn23, dataGridViewTextBoxColumn24, dataGridViewTextBoxColumn25);
		dataGridViewCellStyle100.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle100.BackColor = SystemColors.Window;
		dataGridViewCellStyle100.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle100.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle100.SelectionBackColor = Color.DeepPink;
		dataGridViewCellStyle100.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle100.WrapMode = DataGridViewTriState.False;
		Hdgv4.DefaultCellStyle = dataGridViewCellStyle100;
		Hdgv4.Location = new Point(9, 294);
		Hdgv4.Name = "Hdgv4";
		Hdgv4.ReadOnly = true;
		dataGridViewCellStyle101.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle101.BackColor = SystemColors.Control;
		dataGridViewCellStyle101.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle101.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle101.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle101.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle101.WrapMode = DataGridViewTriState.True;
		Hdgv4.RowHeadersDefaultCellStyle = dataGridViewCellStyle101;
		Hdgv4.RowHeadersWidth = 50;
		dataGridViewCellStyle102.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle102.WrapMode = DataGridViewTriState.True;
		Hdgv4.RowsDefaultCellStyle = dataGridViewCellStyle102;
		Hdgv4.RowTemplate.Height = 36;
		Hdgv4.Size = new Size(370, 230);
		Hdgv4.TabIndex = 13;
		Hdgv4.CellClick += Hdgv4_CellClick;
		Hdgv4.CellDoubleClick += Hdgv4_CellDoubleClick;
		Hdgv4.RowStateChanged += Hdgv4_RowStateChanged;
		dataGridViewTextBoxColumn22.HeaderText = "股票名称";
		dataGridViewTextBoxColumn22.Name = "dataGridViewTextBoxColumn22";
		dataGridViewTextBoxColumn22.ReadOnly = true;
		dataGridViewTextBoxColumn22.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn22.Width = 70;
		dataGridViewTextBoxColumn23.HeaderText = "游资";
		dataGridViewTextBoxColumn23.Name = "dataGridViewTextBoxColumn23";
		dataGridViewTextBoxColumn23.ReadOnly = true;
		dataGridViewTextBoxColumn23.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn23.Width = 120;
		dataGridViewTextBoxColumn24.HeaderText = "涨幅";
		dataGridViewTextBoxColumn24.Name = "dataGridViewTextBoxColumn24";
		dataGridViewTextBoxColumn24.ReadOnly = true;
		dataGridViewTextBoxColumn24.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn24.Width = 50;
		dataGridViewTextBoxColumn25.HeaderText = "净买";
		dataGridViewTextBoxColumn25.Name = "dataGridViewTextBoxColumn25";
		dataGridViewTextBoxColumn25.ReadOnly = true;
		dataGridViewTextBoxColumn25.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn25.Width = 60;
		Hdgv3.AllowUserToAddRows = false;
		Hdgv3.AllowUserToDeleteRows = false;
		Hdgv3.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle103.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle103.BackColor = SystemColors.Control;
		dataGridViewCellStyle103.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle103.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle103.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle103.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle103.WrapMode = DataGridViewTriState.True;
		Hdgv3.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle103;
		Hdgv3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		Hdgv3.Columns.AddRange(dataGridViewTextBoxColumn18, dataGridViewTextBoxColumn19, dataGridViewTextBoxColumn20, dataGridViewTextBoxColumn21);
		dataGridViewCellStyle104.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle104.BackColor = SystemColors.Window;
		dataGridViewCellStyle104.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle104.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle104.SelectionBackColor = Color.DeepPink;
		dataGridViewCellStyle104.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle104.WrapMode = DataGridViewTriState.False;
		Hdgv3.DefaultCellStyle = dataGridViewCellStyle104;
		Hdgv3.Location = new Point(761, 37);
		Hdgv3.Name = "Hdgv3";
		Hdgv3.ReadOnly = true;
		dataGridViewCellStyle105.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle105.BackColor = SystemColors.Control;
		dataGridViewCellStyle105.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle105.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle105.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle105.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle105.WrapMode = DataGridViewTriState.True;
		Hdgv3.RowHeadersDefaultCellStyle = dataGridViewCellStyle105;
		Hdgv3.RowHeadersWidth = 50;
		dataGridViewCellStyle106.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle106.WrapMode = DataGridViewTriState.True;
		Hdgv3.RowsDefaultCellStyle = dataGridViewCellStyle106;
		Hdgv3.RowTemplate.Height = 36;
		Hdgv3.Size = new Size(370, 230);
		Hdgv3.TabIndex = 12;
		Hdgv3.CellClick += Hdgv3_CellClick;
		Hdgv3.CellDoubleClick += Hdgv3_CellDoubleClick;
		Hdgv3.RowStateChanged += Hdgv3_RowStateChanged;
		dataGridViewTextBoxColumn18.HeaderText = "股票名称";
		dataGridViewTextBoxColumn18.Name = "dataGridViewTextBoxColumn18";
		dataGridViewTextBoxColumn18.ReadOnly = true;
		dataGridViewTextBoxColumn18.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn18.Width = 70;
		dataGridViewTextBoxColumn19.HeaderText = "游资";
		dataGridViewTextBoxColumn19.Name = "dataGridViewTextBoxColumn19";
		dataGridViewTextBoxColumn19.ReadOnly = true;
		dataGridViewTextBoxColumn19.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn19.Width = 120;
		dataGridViewTextBoxColumn20.HeaderText = "涨幅";
		dataGridViewTextBoxColumn20.Name = "dataGridViewTextBoxColumn20";
		dataGridViewTextBoxColumn20.ReadOnly = true;
		dataGridViewTextBoxColumn20.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn20.Width = 50;
		dataGridViewTextBoxColumn21.HeaderText = "净买";
		dataGridViewTextBoxColumn21.Name = "dataGridViewTextBoxColumn21";
		dataGridViewTextBoxColumn21.ReadOnly = true;
		dataGridViewTextBoxColumn21.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn21.Width = 60;
		Hdgv2.AllowUserToAddRows = false;
		Hdgv2.AllowUserToDeleteRows = false;
		Hdgv2.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle107.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle107.BackColor = SystemColors.Control;
		dataGridViewCellStyle107.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle107.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle107.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle107.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle107.WrapMode = DataGridViewTriState.True;
		Hdgv2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle107;
		Hdgv2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		Hdgv2.Columns.AddRange(dataGridViewTextBoxColumn9, dataGridViewTextBoxColumn14, dataGridViewTextBoxColumn16, dataGridViewTextBoxColumn17);
		dataGridViewCellStyle108.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle108.BackColor = SystemColors.Window;
		dataGridViewCellStyle108.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle108.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle108.SelectionBackColor = Color.DeepPink;
		dataGridViewCellStyle108.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle108.WrapMode = DataGridViewTriState.False;
		Hdgv2.DefaultCellStyle = dataGridViewCellStyle108;
		Hdgv2.Location = new Point(385, 37);
		Hdgv2.Name = "Hdgv2";
		Hdgv2.ReadOnly = true;
		dataGridViewCellStyle109.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle109.BackColor = SystemColors.Control;
		dataGridViewCellStyle109.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle109.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle109.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle109.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle109.WrapMode = DataGridViewTriState.True;
		Hdgv2.RowHeadersDefaultCellStyle = dataGridViewCellStyle109;
		Hdgv2.RowHeadersWidth = 50;
		dataGridViewCellStyle110.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle110.WrapMode = DataGridViewTriState.True;
		Hdgv2.RowsDefaultCellStyle = dataGridViewCellStyle110;
		Hdgv2.RowTemplate.Height = 36;
		Hdgv2.Size = new Size(370, 230);
		Hdgv2.TabIndex = 11;
		Hdgv2.CellClick += Hdgv2_CellClick;
		Hdgv2.CellDoubleClick += Hdgv2_CellDoubleClick;
		Hdgv2.RowStateChanged += Hdgv2_RowStateChanged;
		dataGridViewTextBoxColumn9.HeaderText = "股票名称";
		dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
		dataGridViewTextBoxColumn9.ReadOnly = true;
		dataGridViewTextBoxColumn9.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn9.Width = 70;
		dataGridViewTextBoxColumn14.HeaderText = "游资";
		dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
		dataGridViewTextBoxColumn14.ReadOnly = true;
		dataGridViewTextBoxColumn14.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn14.Width = 120;
		dataGridViewTextBoxColumn16.HeaderText = "涨幅";
		dataGridViewTextBoxColumn16.Name = "dataGridViewTextBoxColumn16";
		dataGridViewTextBoxColumn16.ReadOnly = true;
		dataGridViewTextBoxColumn16.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn16.Width = 50;
		dataGridViewTextBoxColumn17.HeaderText = "净买";
		dataGridViewTextBoxColumn17.Name = "dataGridViewTextBoxColumn17";
		dataGridViewTextBoxColumn17.ReadOnly = true;
		dataGridViewTextBoxColumn17.SortMode = DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn17.Width = 60;
		button27.Font = new Font("宋体", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 134);
		button27.Location = new Point(167, 10);
		button27.Name = "button27";
		button27.Size = new Size(36, 23);
		button27.TabIndex = 10;
		button27.Text = ">";
		button27.UseVisualStyleBackColor = true;
		button27.Click += button27_Click;
		button26.Font = new Font("宋体", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 134);
		button26.Location = new Point(20, 10);
		button26.Name = "button26";
		button26.Size = new Size(35, 23);
		button26.TabIndex = 9;
		button26.Text = "<";
		button26.UseVisualStyleBackColor = true;
		button26.Click += button26_Click;
		dateTimePicker1.Location = new Point(58, 10);
		dateTimePicker1.Name = "dateTimePicker1";
		dateTimePicker1.Size = new Size(106, 21);
		dateTimePicker1.TabIndex = 8;
		button24.FlatStyle = FlatStyle.Flat;
		button24.Location = new Point(209, 10);
		button24.Name = "button24";
		button24.Size = new Size(90, 23);
		button24.TabIndex = 7;
		button24.Text = "查看";
		button24.UseVisualStyleBackColor = true;
		button24.Click += button24_Click_1;
		Hdgv1.AllowUserToAddRows = false;
		Hdgv1.AllowUserToDeleteRows = false;
		Hdgv1.BackgroundColor = SystemColors.ButtonHighlight;
		dataGridViewCellStyle111.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle111.BackColor = SystemColors.Control;
		dataGridViewCellStyle111.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle111.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle111.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle111.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle111.WrapMode = DataGridViewTriState.True;
		Hdgv1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle111;
		Hdgv1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		Hdgv1.Columns.AddRange(Column83, Column84, Column85, Column86);
		Hdgv1.ContextMenuStrip = contextMenuStrip8;
		dataGridViewCellStyle112.Alignment = DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle112.BackColor = SystemColors.Window;
		dataGridViewCellStyle112.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle112.ForeColor = SystemColors.ControlText;
		dataGridViewCellStyle112.SelectionBackColor = Color.DeepPink;
		dataGridViewCellStyle112.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle112.WrapMode = DataGridViewTriState.False;
		Hdgv1.DefaultCellStyle = dataGridViewCellStyle112;
		Hdgv1.Location = new Point(11, 37);
		Hdgv1.Name = "Hdgv1";
		Hdgv1.ReadOnly = true;
		dataGridViewCellStyle113.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle113.BackColor = SystemColors.Control;
		dataGridViewCellStyle113.Font = new Font("新宋体", 9f, FontStyle.Regular, GraphicsUnit.Point, 134);
		dataGridViewCellStyle113.ForeColor = SystemColors.WindowText;
		dataGridViewCellStyle113.SelectionBackColor = SystemColors.Highlight;
		dataGridViewCellStyle113.SelectionForeColor = SystemColors.HighlightText;
		dataGridViewCellStyle113.WrapMode = DataGridViewTriState.True;
		Hdgv1.RowHeadersDefaultCellStyle = dataGridViewCellStyle113;
		Hdgv1.RowHeadersWidth = 50;
		dataGridViewCellStyle114.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle114.WrapMode = DataGridViewTriState.True;
		Hdgv1.RowsDefaultCellStyle = dataGridViewCellStyle114;
		Hdgv1.RowTemplate.Height = 36;
		Hdgv1.Size = new Size(370, 230);
		Hdgv1.TabIndex = 6;
		Hdgv1.CellClick += Hdgv1_CellClick;
		Hdgv1.CellDoubleClick += Hdgv1_CellDoubleClick;
		Hdgv1.CellMouseDown += Hdgv1_CellMouseDown;
		Hdgv1.RowStateChanged += Hdgv1_RowStateChanged;
		dataGridViewCellStyle115.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column83.DefaultCellStyle = dataGridViewCellStyle115;
		Column83.HeaderText = "股票名称";
		Column83.Name = "Column83";
		Column83.ReadOnly = true;
		Column83.SortMode = DataGridViewColumnSortMode.NotSortable;
		Column83.Width = 70;
		dataGridViewCellStyle116.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column84.DefaultCellStyle = dataGridViewCellStyle116;
		Column84.HeaderText = "游资";
		Column84.Name = "Column84";
		Column84.ReadOnly = true;
		Column84.SortMode = DataGridViewColumnSortMode.NotSortable;
		Column84.Width = 120;
		Column85.HeaderText = "涨幅";
		Column85.Name = "Column85";
		Column85.ReadOnly = true;
		Column85.SortMode = DataGridViewColumnSortMode.NotSortable;
		Column85.Width = 50;
		dataGridViewCellStyle117.Alignment = DataGridViewContentAlignment.MiddleCenter;
		Column86.DefaultCellStyle = dataGridViewCellStyle117;
		Column86.HeaderText = "净买";
		Column86.Name = "Column86";
		Column86.ReadOnly = true;
		Column86.SortMode = DataGridViewColumnSortMode.NotSortable;
		Column86.Width = 60;
		contextMenuStrip8.Items.AddRange(new ToolStripItem[1] { 龙虎榜ToolStripMenuItem4 });
		contextMenuStrip8.Name = "contextMenuStrip8";
		contextMenuStrip8.Size = new Size(113, 26);
		龙虎榜ToolStripMenuItem4.Name = "龙虎榜ToolStripMenuItem4";
		龙虎榜ToolStripMenuItem4.Size = new Size(112, 22);
		龙虎榜ToolStripMenuItem4.Text = "龙虎榜";
		龙虎榜ToolStripMenuItem4.Click += 龙虎榜ToolStripMenuItem4_Click;
		label10.Location = new Point(1007, 276);
		label10.Name = "label10";
		label10.Size = new Size(100, 12);
		label10.TabIndex = 4;
		label9.Location = new Point(628, 276);
		label9.Name = "label9";
		label9.Size = new Size(100, 12);
		label9.TabIndex = 3;
		label8.Location = new Point(252, 276);
		label8.Name = "label8";
		label8.Size = new Size(100, 12);
		label8.TabIndex = 2;
		label7.Location = new Point(1007, 20);
		label7.Name = "label7";
		label7.Size = new Size(100, 12);
		label7.TabIndex = 1;
		label6.Location = new Point(628, 17);
		label6.Name = "label6";
		label6.Size = new Size(100, 12);
		label6.TabIndex = 0;
		button28.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		button28.BackColor = Color.Transparent;
		button28.Font = new Font("宋体", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 134);
		button28.Location = new Point(727, 10);
		button28.Name = "button28";
		button28.Size = new Size(28, 23);
		button28.TabIndex = 17;
		button28.Text = "<";
		button28.UseVisualStyleBackColor = false;
		button28.Click += button28_Click;
		button29.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		button29.BackColor = Color.Transparent;
		button29.Font = new Font("宋体", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 134);
		button29.Location = new Point(862, 10);
		button29.Name = "button29";
		button29.Size = new Size(28, 23);
		button29.TabIndex = 18;
		button29.Text = ">";
		button29.UseVisualStyleBackColor = false;
		button29.Click += button29_Click;
		lbl5.Location = new Point(154, 15);
		lbl5.Name = "lbl5";
		lbl5.Size = new Size(191, 12);
		lbl5.TabIndex = 19;
		lbl5.Click += lbl5_Click;
		((ContainerControl)this).AutoScaleMode = AutoScaleMode.None;
		((Form)this).ClientSize = new Size(1151, 636);
		((Control)this).Controls.Add(lbl5);
		((Control)this).Controls.Add(button29);
		((Control)this).Controls.Add(button28);
		((Control)this).Controls.Add((Control)(object)labelX1);
		((Control)this).Controls.Add(checkBox4);
		((Control)this).Controls.Add((Control)(object)dti1);
		((Control)this).Controls.Add(btn5);
		((Control)this).Controls.Add(lbl4);
		((Control)this).Controls.Add(lbl3);
		((Control)this).Controls.Add(lbl2);
		((Control)this).Controls.Add(btn4);
		((Control)this).Controls.Add(btn3);
		((Control)this).Controls.Add(lbl1);
		((Control)this).Controls.Add(statusStrip1);
		((Control)this).Controls.Add(tabControl1);
		DoubleBuffered = true;
		((OfficeForm)this).Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		((Form)this).Margin = new Padding(2);
		((Control)this).Name = "Form1";
		((Form)this).StartPosition = FormStartPosition.CenterScreen;
		((Control)(object)this).Text = "简单复盘";
		((Form)this).Load += Form1_Load;
		contextMenuStrip1.ResumeLayout(performLayout: false);
		contextMenuStrip2.ResumeLayout(performLayout: false);
		statusStrip1.ResumeLayout(performLayout: false);
		statusStrip1.PerformLayout();
		((ISupportInitialize)dti1).EndInit();
		((ISupportInitialize)pictureBox1).EndInit();
		((ISupportInitialize)dgv1).EndInit();
		tabPage9.ResumeLayout(performLayout: false);
		tabPage9.PerformLayout();
		((ISupportInitialize)dgv9).EndInit();
		contextMenuStrip7.ResumeLayout(performLayout: false);
		panel11.ResumeLayout(performLayout: false);
		tabPage8.ResumeLayout(performLayout: false);
		tabPage8.PerformLayout();
		panel9.ResumeLayout(performLayout: false);
		((ISupportInitialize)chart1).EndInit();
		((ISupportInitialize)dGVX2).EndInit();
		((ISupportInitialize)dGVX1).EndInit();
		tabPage7.ResumeLayout(performLayout: false);
		((Control)(object)panelEx1).ResumeLayout(performLayout: false);
		tabPage6.ResumeLayout(performLayout: false);
		splitContainer6.Panel1.ResumeLayout(performLayout: false);
		splitContainer6.Panel1.PerformLayout();
		splitContainer6.Panel2.ResumeLayout(performLayout: false);
		((ISupportInitialize)splitContainer6).EndInit();
		splitContainer6.ResumeLayout(performLayout: false);
		panel7.ResumeLayout(performLayout: false);
		((ISupportInitialize)dgv8).EndInit();
		contextMenuStrip4.ResumeLayout(performLayout: false);
		tabPage5.ResumeLayout(performLayout: false);
		splitContainer5.Panel1.ResumeLayout(performLayout: false);
		splitContainer5.Panel1.PerformLayout();
		splitContainer5.Panel2.ResumeLayout(performLayout: false);
		((ISupportInitialize)splitContainer5).EndInit();
		splitContainer5.ResumeLayout(performLayout: false);
		panel6.ResumeLayout(performLayout: false);
		((ISupportInitialize)dgv7).EndInit();
		contextMenuStrip6.ResumeLayout(performLayout: false);
		tabPage4.ResumeLayout(performLayout: false);
		splitContainer4.Panel1.ResumeLayout(performLayout: false);
		splitContainer4.Panel1.PerformLayout();
		splitContainer4.Panel2.ResumeLayout(performLayout: false);
		((ISupportInitialize)splitContainer4).EndInit();
		splitContainer4.ResumeLayout(performLayout: false);
		panel8.ResumeLayout(performLayout: false);
		((ISupportInitialize)dgv6).EndInit();
		contextMenuStrip5.ResumeLayout(performLayout: false);
		tabPage3.ResumeLayout(performLayout: false);
		panel3.ResumeLayout(performLayout: false);
		panel3.PerformLayout();
		((ISupportInitialize)dgv5).EndInit();
		((ISupportInitialize)dgv4).EndInit();
		tabPage2.ResumeLayout(performLayout: false);
		panel2.ResumeLayout(performLayout: false);
		panel2.PerformLayout();
		splitContainer3.Panel1.ResumeLayout(performLayout: false);
		splitContainer3.Panel1.PerformLayout();
		splitContainer3.Panel2.ResumeLayout(performLayout: false);
		((ISupportInitialize)splitContainer3).EndInit();
		splitContainer3.ResumeLayout(performLayout: false);
		panel5.ResumeLayout(performLayout: false);
		((ISupportInitialize)dgv3).EndInit();
		contextMenuStrip3.ResumeLayout(performLayout: false);
		tabPage1.ResumeLayout(performLayout: false);
		panel1.ResumeLayout(performLayout: false);
		panel1.PerformLayout();
		panel10.ResumeLayout(performLayout: false);
		panel10.PerformLayout();
		splitContainer1.Panel1.ResumeLayout(performLayout: false);
		splitContainer1.Panel2.ResumeLayout(performLayout: false);
		((ISupportInitialize)splitContainer1).EndInit();
		splitContainer1.ResumeLayout(performLayout: false);
		splitContainer2.Panel1.ResumeLayout(performLayout: false);
		splitContainer2.Panel1.PerformLayout();
		splitContainer2.Panel2.ResumeLayout(performLayout: false);
		((ISupportInitialize)splitContainer2).EndInit();
		splitContainer2.ResumeLayout(performLayout: false);
		panel4.ResumeLayout(performLayout: false);
		((ISupportInitialize)dgv2).EndInit();
		tabControl1.ResumeLayout(performLayout: false);
		tabPage_0.ResumeLayout(performLayout: false);
		((Control)(object)groupPanel1).ResumeLayout(performLayout: false);
		((Control)(object)groupPanel1).PerformLayout();
		((Control)(object)panelEx2).ResumeLayout(performLayout: false);
		((ISupportInitialize)dataGridView2).EndInit();
		((ISupportInitialize)dataGridView1).EndInit();
		((Control)(object)panelEx3).ResumeLayout(performLayout: false);
		((Control)(object)panelEx3).PerformLayout();
		((ISupportInitialize)dateTimeInput2).EndInit();
		((ISupportInitialize)dateTimeInput1).EndInit();
		tabPage_1.ResumeLayout(performLayout: false);
		toolStrip1.ResumeLayout(performLayout: false);
		toolStrip1.PerformLayout();
		tabPage_2.ResumeLayout(performLayout: false);
		splitContainer7.Panel1.ResumeLayout(performLayout: false);
		splitContainer7.Panel2.ResumeLayout(performLayout: false);
		((ISupportInitialize)splitContainer7).EndInit();
		splitContainer7.ResumeLayout(performLayout: false);
		tabPage_3.ResumeLayout(performLayout: false);
		tabPage_3.PerformLayout();
		splitContainer8.Panel1.ResumeLayout(performLayout: false);
		splitContainer8.Panel2.ResumeLayout(performLayout: false);
		((ISupportInitialize)splitContainer8).EndInit();
		splitContainer8.ResumeLayout(performLayout: false);
		splitContainer9.Panel1.ResumeLayout(performLayout: false);
		splitContainer9.Panel2.ResumeLayout(performLayout: false);
		((ISupportInitialize)splitContainer9).EndInit();
		splitContainer9.ResumeLayout(performLayout: false);
		((ISupportInitialize)dgv11).EndInit();
		((ISupportInitialize)dgv12).EndInit();
		tabPage_4.ResumeLayout(performLayout: false);
		tabPage_4.PerformLayout();
		((ISupportInitialize)Hdgv6).EndInit();
		((ISupportInitialize)Hdgv5).EndInit();
		((ISupportInitialize)Hdgv4).EndInit();
		((ISupportInitialize)Hdgv3).EndInit();
		((ISupportInitialize)Hdgv2).EndInit();
		((ISupportInitialize)Hdgv1).EndInit();
		contextMenuStrip8.ResumeLayout(performLayout: false);
		((Control)this).ResumeLayout(performLayout: false);
		((Control)this).PerformLayout();
	}

	static Form1()
	{
		
		watch = new Stopwatch();
	}

	internal static bool smethod_0()
	{
		return form1_0 == null;
	}

	internal static void smethod_1()
	{
	}
}

