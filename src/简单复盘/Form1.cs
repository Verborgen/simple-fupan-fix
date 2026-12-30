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
using System.Threading.Tasks;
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
using DevComponents.Editors.DateTimeAdv;
using Microsoft.International.Converters.PinYinConverter;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ns0;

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

	private System.Windows.Forms.Label lbl1;

	private StatusStrip statusStrip1;

	private ToolStripStatusLabel tsslbl1;

	private System.Windows.Forms.Button btn3;

	private System.Windows.Forms.Button btn4;

	private ToolStripStatusLabel tsslbl2;

	private ToolStripStatusLabel tsslbl4;

	private ToolStripStatusLabel tsslbl5;

	private ToolStripStatusLabel tsslbl6;

	private ToolStripProgressBar tsPrg1;

	private System.Windows.Forms.Label lbl2;

	private System.Windows.Forms.Label lbl3;

	private System.Windows.Forms.Label lbl4;

	private System.Windows.Forms.Button btn5;

	private ToolStripStatusLabel tsslbl7;

	private ContextMenuStrip contextMenuStrip1;

	private ToolStripMenuItem 进股吧ToolStripMenuItem;

	private ToolStripMenuItem 同花顺F10ToolStripMenuItem;

	private ToolStripMenuItem 龙虎榜ToolStripMenuItem;

	private DateTimeInput dti1;

	private StyleManager styleManager1;

	private System.Windows.Forms.CheckBox checkBox4;

	private System.Windows.Forms.Timer timer1;

	private System.Windows.Forms.ToolTip toolTip1;

	private LabelX labelX1;

	private ContextMenuStrip contextMenuStrip2;

	private ToolStripMenuItem 设置字体红色ToolStripMenuItem;

	private ToolStripMenuItem 设置字体ToolStripMenuItem;

	private TabPage tabPage9;

	private Panel panel11;

	private WebBrowser webBrowser8;

	private ButtonX buttonX6;

	private TabPage tabPage8;

	private System.Windows.Forms.CheckBox checkBox7;

	private Panel panel9;

	private WebBrowser webBrowser7;

	private System.Windows.Forms.DataVisualization.Charting.Chart chart1;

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

	private System.Windows.Forms.Button button19;

	private System.Windows.Forms.RadioButton radioButton5;

	private System.Windows.Forms.Button button7;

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

	private System.Windows.Forms.Button button18;

	private System.Windows.Forms.RadioButton radioButton3;

	private System.Windows.Forms.Button button6;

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

	private System.Windows.Forms.Button button9;

	private System.Windows.Forms.Label label3;

	private System.Windows.Forms.Button button5;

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

	private System.Windows.Forms.Label label2;

	private System.Windows.Forms.Label label1;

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

	private System.Windows.Forms.Button button2;

	private TabPage tabPage2;

	private Panel panel2;

	private System.Windows.Forms.Button button20;

	private System.Windows.Forms.Button button13;

	private System.Windows.Forms.RadioButton radioButton2;

	private System.Windows.Forms.Button button1;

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

	private System.Windows.Forms.TextBox textBox2;

	private System.Windows.Forms.Button button23;

	private System.Windows.Forms.Button button17;

	private System.Windows.Forms.Button button16;

	private System.Windows.Forms.TextBox textBox1;

	private System.Windows.Forms.CheckBox checkBox6;

	private Panel panel10;

	private System.Windows.Forms.RadioButton radioButton4;

	private System.Windows.Forms.RadioButton radioButton1;

	private System.Windows.Forms.Label label5;

	private System.Windows.Forms.ComboBox comboBox1;

	private System.Windows.Forms.CheckBox checkBox5;

	private System.Windows.Forms.CheckBox checkBox3;

	private System.Windows.Forms.Button button12;

	private System.Windows.Forms.Button button15;

	private System.Windows.Forms.CheckBox checkBox2;

	private System.Windows.Forms.CheckBox checkBox1;

	private System.Windows.Forms.Button button8;

	private System.Windows.Forms.Button button3;

	private System.Windows.Forms.Button btn1;

	private System.Windows.Forms.Button btn2;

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

	private System.Windows.Forms.Button button4;

	private System.Windows.Forms.TabControl tabControl1;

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

	private System.Windows.Forms.Button button25;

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

	private System.Windows.Forms.Label label4;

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

	private System.Windows.Forms.RadioButton radioButton7;

	private System.Windows.Forms.RadioButton radioButton6;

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

	private System.Windows.Forms.Label label10;

	private System.Windows.Forms.Label label9;

	private System.Windows.Forms.Label label8;

	private System.Windows.Forms.Label label7;

	private System.Windows.Forms.Label label6;

	private DateTimePicker dateTimePicker1;

	private System.Windows.Forms.Button button24;

	private System.Windows.Forms.Button button27;

	private System.Windows.Forms.Button button26;

	private DataGridView Hdgv6;

	private DataGridView Hdgv5;

	private DataGridView Hdgv4;

	private DataGridView Hdgv3;

	private DataGridView Hdgv2;

	private System.Windows.Forms.Label label11;

	private System.Windows.Forms.Label label12;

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

	private System.Windows.Forms.Label label13;

	private ContextMenuStrip contextMenuStrip8;

	private ToolStripMenuItem 龙虎榜ToolStripMenuItem4;

	private System.Windows.Forms.Button button28;

	private System.Windows.Forms.Button button29;

	private ButtonX buttonX_4;

	private ButtonX buttonX_5;

	private System.Windows.Forms.Button button30;

	private System.Windows.Forms.TextBox textBox3;

	private System.Windows.Forms.Button button31;

	private System.Windows.Forms.TextBox textBox4;

	private System.Windows.Forms.Button button34;

	private System.Windows.Forms.Timer timer2;

	private ButtonX buttonX_6;

	private System.Windows.Forms.Label lbl5;

	private System.Windows.Forms.Timer timer3;

	private System.Windows.Forms.Button button36;

	private ToolStripStatusLabel toolStripStatusLabel2;

	private static Form1 form1_0;

	private static readonly string[][] BlockAliases;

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
		EnableGlass = false;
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
		string text = ZtApi.TryResolve(url);
		if (text != null)
		{
			return text;
		}
		try
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(url));
			httpWebRequest.UserAgent = "User-Agent:Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.2; .NET CLR 1.0.3705";
			httpWebRequest.Accept = "*/*";
			httpWebRequest.KeepAlive = true;
			httpWebRequest.Headers.Add("Accept-Language", "zh-cn,en-us;q=0.5");
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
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
		long num = Convert.ToInt64(strLongTime) * 10000000;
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

	private bool refreshBusy;

	private bool bkTjRunning;

	private bool bkTjPending;

	private class HoverNav
	{
		public WebBrowser Browser;

		public string Current = "";

		public string Pending = "";

		public System.Windows.Forms.Timer Timer;
	}

	private readonly Dictionary<WebBrowser, HoverNav> _hoverNavs = new Dictionary<WebBrowser, HoverNav>();

	private void HoverShow(WebBrowser browser, string url)
	{
		if (browser == null || string.IsNullOrEmpty(url))
		{
			return;
		}
		if (!_hoverNavs.TryGetValue(browser, out HoverNav value))
		{
			value = new HoverNav();
			value.Browser = browser;
			value.Timer = new System.Windows.Forms.Timer();
			value.Timer.Interval = 350;
			HoverNav nav = value;
			value.Timer.Tick += delegate
			{
				nav.Timer.Stop();
				if (!string.IsNullOrEmpty(nav.Pending) && nav.Pending != nav.Current)
				{
					nav.Current = nav.Pending;
					try
					{
						nav.Browser.Navigate(nav.Pending);
					}
					catch
					{
					}
				}
			};
			_hoverNavs[browser] = value;
		}
		if (url == value.Current)
		{
			value.Pending = "";
			value.Timer.Stop();
			return;
		}
		value.Pending = url;
		value.Timer.Stop();
		value.Timer.Start();
	}

	private void HoverCancel(WebBrowser browser)
	{
		if (browser != null && _hoverNavs.TryGetValue(browser, out HoverNav value))
		{
			value.Pending = "";
			value.Timer.Stop();
		}
	}

	private void OnHotNewsLoaded(DateTime day)
	{
		try
		{
			if (IsDisposed || !IsHandleCreated)
			{
				return;
			}
			BeginInvoke(new Action(delegate
			{
				try
				{
					if (dgv1.Rows.Count > 0 && dti1.Value.Date == day.Date)
					{
						bkTj();
					}
				}
				catch
				{
				}
			}));
		}
		catch
		{
		}
	}

	private void rdbktj()
	{
		bkTj();
	}

	private async void bkTj()
	{
		if (bkTjRunning)
		{
			bkTjPending = true;
			return;
		}
		bkTjRunning = true;
		try
		{
			DateTime date = dti1.Value.Date;
			List<ZtApi.ThsBlock> thsBlocks = await Task.Run(() => ZtApi.GetThsBlocks(date));
			if (thsBlocks != null && thsBlocks.Count > 0)
			{
				FillBkTjByThs(thsBlocks);
				tsPrg1.Visible = false;
				return;
			}
			List<ZtApi.KplPlate> kplPlates = await Task.Run(() => ZtApi.GetKplPlates(date));
			if (kplPlates != null && kplPlates.Count > 0)
			{
				FillBkTjByKpl(kplPlates);
				tsPrg1.Visible = false;
				return;
			}
			List<string> list = new List<string>();
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			Dictionary<string, int> topBoard = new Dictionary<string, int>();
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
			foreach (DataGridViewRow item in (IEnumerable)dgv1.Rows)
			{
				if (item.Cells[3].Value == null)
				{
					continue;
				}
				string text = item.Cells[3].Value.ToString();
				string text2 = text.Split('+')[0].Trim();
				if (text2.Length != 0)
				{
					if (!dictionary.ContainsKey(text2))
					{
						dictionary.Add(text2, 0);
						topBoard.Add(text2, -1);
						dictionary2.Add(text2, "");
						dictionary3.Add(text2, "");
						list.Add(text2);
					}
					dictionary[text2]++;
					string text3 = Convert.ToString(item.Cells[15].Value);
					if (!string.IsNullOrEmpty(text3) && text3.Length > dictionary3[text2].Length)
					{
						dictionary3[text2] = text3;
					}
					if (!int.TryParse(Convert.ToString(item.Cells[2].Value), out var result))
					{
						result = 0;
					}
					string text4 = Convert.ToString(item.Cells[1].Value);
					string text5 = Convert.ToString(item.Cells[14].Value);
					if (string.IsNullOrEmpty(text5))
					{
						text5 = text;
					}
					if (text5.StartsWith(text2))
					{
						text5 = text5.Substring(text2.Length).TrimStart('+');
					}
					if (result > topBoard[text2])
					{
						topBoard[text2] = result;
						dictionary2[text2] = ((text5.Length == 0) ? (text4 + " " + result + "板") : (text4 + " " + result + "板：" + text5));
					}
				}
			}
			List<KeyValuePair<string, int>> list2 = new List<KeyValuePair<string, int>>();
			foreach (string item2 in list)
			{
				list2.Add(new KeyValuePair<string, int>(item2, dictionary[item2]));
			}
			list2.Sort((KeyValuePair<string, int> a, KeyValuePair<string, int> b) => (a.Value != b.Value) ? (b.Value - a.Value) : (topBoard[b.Key] - topBoard[a.Key]));
			dgv2.Rows.Clear();
			foreach (KeyValuePair<string, int> item3 in list2)
			{
				string text6 = dictionary3[item3.Key];
				if (string.IsNullOrEmpty(text6))
				{
					text6 = ZtApi.GetHotNews(item3.Key);
				}
				if (string.IsNullOrEmpty(text6))
				{
					text6 = dictionary2[item3.Key];
				}
				else if (text6.Length > 150)
				{
					text6 = text6.Substring(0, 150) + "…";
				}
				int index = dgv2.Rows.Add(item3.Key, item3.Value, text6);
				dgv2.Rows[index].Cells[2].ToolTipText = text6 + "\r\n龙头：" + dictionary2[item3.Key];
				dgv2.Rows[index].Cells[0].ToolTipText = item3.Key + "：" + item3.Value + " 只涨停";
			}
			tsPrg1.Visible = false;
		}
		catch
		{
		}
		finally
		{
			bkTjRunning = false;
			if (bkTjPending)
			{
				bkTjPending = false;
				bkTj();
			}
		}
	}

	private static string BriefText(string s, int maxHalf)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		string text = s.Trim().Replace("\r", " ").Replace("\n", " ");
		if (text.StartsWith("据"))
		{
			int num = text.IndexOf('，');
			if (num > 0 && num < 40)
			{
				text = text.Substring(num + 1).Trim();
			}
		}
		string[] array = new string[5] { "，其中提出", "，其中", "，加快培育", "，打造一批", "，强化企业" };
		string[] array2 = array;
		foreach (string value in array2)
		{
			int num2 = text.IndexOf(value);
			if (num2 > 0)
			{
				text = text.Substring(0, num2);
			}
		}
		string[,] array3 = new string[34, 2]
		{
			{ "天风国际证券分析师", "" },
			{ "国家原子能机构等", "" },
			{ "股份有限公司", "" },
			{ "有限责任公司", "" },
			{ "有限公司", "" },
			{ "消费级人工智能硬件设备", "AI硬件" },
			{ "消费级AI硬件设备", "AI硬件" },
			{ "消费级硬件设备", "硬件" },
			{ "量产时间将调整至", "量产推迟至" },
			{ "量产时间推迟至", "量产推迟至" },
			{ "合作开发一项", "合作开发" },
			{ "宣布，已共同开发", "共同开发" },
			{ "发布信息称，", "：" },
			{ "发布信息称", "称" },
			{ "正与", "×" },
			{ "人工智能", "AI" },
			{ "第二季度", "Q2" },
			{ "第三季度", "Q3" },
			{ "第四季度", "Q4" },
			{ " Holdings", "" },
			{ " Holding", "" },
			{ " PBC", "" },
			{ " PLC", "" },
			{ " Plc", "" },
			{ " Inc.", "" },
			{ " Inc", "" },
			{ " Corp", "" },
			{ "当地时间", "" },
			{ "芯片架构巨头", "" },
			{ "称这是", "：" },
			{ "，称，", "：" },
			{ "，称", "：" },
			{ "《", "" },
			{ "》", "" }
		};
		for (int j = 0; j < array3.GetLength(0); j++)
		{
			text = text.Replace(array3[j, 0], array3[j, 1]);
		}
		text = Regex.Replace(text, "\\s{1,}", " ").Trim();
		int num3 = 0;
		int k;
		for (k = 0; k < text.Length; k++)
		{
			num3 += ((text[k] < '\u0080') ? 1 : 2);
			if (num3 > maxHalf)
			{
				break;
			}
		}
		if (k < text.Length)
		{
			text = text.Substring(0, k).TrimEnd('，', '、', '；', ' ', '：', '×', '与') + "…";
		}
		return text;
	}

	private bool FillBkTjByVip(List<ZtApi.VipPlate> plates)
	{
		dgv2.Rows.Clear();
		if (dgv1.Rows.Count == 0)
		{
			return false;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
		foreach (DataGridViewRow item in (IEnumerable)dgv1.Rows)
		{
			string text = Convert.ToString(item.Cells[0].Value);
			if (!string.IsNullOrEmpty(text))
			{
				dictionary[text] = Convert.ToString(item.Cells[3].Value) + " " + Convert.ToString(item.Cells[14].Value);
				dictionary2[text] = NormName(Convert.ToString(item.Cells[1].Value));
			}
		}
		List<string[]> list = new List<string[]>();
		foreach (ZtApi.VipPlate plate in plates)
		{
			HashSet<string> hashSet = new HashSet<string>();
			foreach (string stockName in plate.StockNames)
			{
				hashSet.Add(NormName(stockName));
			}
			if (plate.LongName.Length > 0)
			{
				hashSet.Add(NormName(plate.LongName));
			}
			List<string> list2 = new List<string>();
			foreach (KeyValuePair<string, string> item2 in dictionary)
			{
				if ((dictionary2.TryGetValue(item2.Key, out var value) && hashSet.Contains(value)) || PlateHit(plate.Name, item2.Value))
				{
					list2.Add(item2.Key);
				}
			}
			if (list2.Count != 0)
			{
				string reason = plate.Reason;
				string text2 = BriefText(reason, 52);
				string text3 = plate.Name + "：" + list2.Count + " 只涨停";
				if (plate.LongName.Length > 0)
				{
					text3 = text3 + "，龙头 " + plate.LongName + ((plate.LongBan.Length > 0) ? ("（" + plate.LongBan + "）") : "");
				}
				if (plate.TopNum > 0 && plate.TopNum != list2.Count)
				{
					text3 = text3 + "；VIP复盘网口径 " + plate.TopNum + " 只";
				}
				text3 = text3 + "\r\n" + ((reason.Length > 0) ? reason : "（该板块今日无独立消息）");
				list.Add(new string[7]
				{
					plate.Name,
					list2.Count.ToString(),
					text2,
					string.Join(",", list2.ToArray()),
					(plate.Reason.Length > 0) ? "0" : "1",
					plate.Rank.ToString(),
					text3
				});
			}
		}
		if (list.Count == 0)
		{
			return false;
		}
		list.Sort(delegate(string[] a, string[] b)
		{
			int num2 = int.Parse(a[4]);
			int num3 = int.Parse(b[4]);
			if (num2 != num3)
			{
				return num2 - num3;
			}
			int num4 = int.Parse(a[5]);
			int num5 = int.Parse(b[5]);
			return (num4 != num5) ? (num4 - num5) : (int.Parse(b[1]) - int.Parse(a[1]));
		});
		if (list.Count > 10)
		{
			list = list.GetRange(0, 10);
		}
		dgv2.Rows.Clear();
		for (int num = 0; num < list.Count; num++)
		{
			dgv2.Rows.Add(list[num][0], list[num][1], list[num][2]);
			dgv2.Rows[num].Tag = list[num][3];
			dgv2.Rows[num].Cells[2].ToolTipText = list[num][6];
		}
		return true;
	}

	private static string NormName(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		char[] array = s.Trim().ToCharArray();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] >= 'Ａ' && array[i] <= 'Ｚ')
			{
				array[i] = (char)(array[i] - 65313 + 65);
			}
			else if (array[i] >= 'ａ' && array[i] <= 'ｚ')
			{
				array[i] = (char)(array[i] - 65345 + 97);
			}
		}
		return new string(array).Replace(" ", "").Replace("\u3000", "").Replace("*", "");
	}

	private static bool PlateHit(string plate, string text)
	{
		if (plate.Length < 2 || string.IsNullOrEmpty(text))
		{
			return false;
		}
		if (text.IndexOf(plate, StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		string[][] blockAliases = BlockAliases;
		foreach (string[] array in blockAliases)
		{
			bool flag = false;
			string[] array2 = array;
			foreach (string value in array2)
			{
				if (plate.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			string[] array3 = array;
			foreach (string text2 in array3)
			{
				if (text2.Length >= 2 && text.IndexOf(text2, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void FillBkTjByThs(List<ZtApi.ThsBlock> blocks)
	{
		Dictionary<string, DataGridViewRow> dictionary = new Dictionary<string, DataGridViewRow>();
		foreach (DataGridViewRow item in (IEnumerable)dgv1.Rows)
		{
			string text = Convert.ToString(item.Cells[0].Value);
			if (!string.IsNullOrEmpty(text) && !dictionary.ContainsKey(text))
			{
				dictionary.Add(text, item);
			}
		}
		DateTime date = dti1.Value.Date;
		List<string> names = new List<string>();
		List<List<string>> codesList = new List<List<string>>();
		List<string> tops = new List<string>();
		List<string> topBoards = new List<string>();
		List<int> totals = new List<int>();
		List<string> reasons = new List<string>();
		List<int> reasonCounts = new List<int>();
		List<int> reasonScores = new List<int>();
		foreach (ZtApi.ThsBlock block in blocks)
		{
			List<string> list2 = new List<string>();
			foreach (string code in block.Codes)
			{
				if (dictionary.ContainsKey(code))
				{
					list2.Add(code);
				}
			}
			if (list2.Count == 0)
			{
				continue;
			}
			int num = -1;
			string key = list2[0];
			foreach (string item2 in list2)
			{
				if (!int.TryParse(Convert.ToString(dictionary[item2].Cells[2].Value), out var result))
				{
					result = 1;
				}
				if (result > num)
				{
					num = result;
					key = item2;
				}
			}
			DataGridViewRow dataGridViewRow2 = dictionary[key];
			string text2 = Convert.ToString(dataGridViewRow2.Cells[1].Value);
			string text3 = Convert.ToString(dataGridViewRow2.Cells[14].Value);
			if (string.IsNullOrEmpty(text3))
			{
				text3 = Convert.ToString(dataGridViewRow2.Cells[3].Value);
			}
			string text4 = ((num > 0) ? (num + "板") : "");
			string text5 = text2 + ((text4.Length > 0) ? (" " + text4) : "") + ((text3.Length > 0) ? ("：" + text3) : "");
			Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
			foreach (string item3 in list2)
			{
				if (block.Industry.TryGetValue(item3, out var value) && !string.IsNullOrEmpty(value))
				{
					if (dictionary2.ContainsKey(value))
					{
						dictionary2[value]++;
					}
					else
					{
						dictionary2.Add(value, 1);
					}
				}
			}
			string text6 = null;
			int num2 = 0;
			int num3 = 0;
			foreach (KeyValuePair<string, int> item4 in dictionary2)
			{
				int num4 = NameScore(block.Name, item4.Key);
				if (item4.Value > num3 || (item4.Value == num3 && num4 > num2))
				{
					text6 = item4.Key;
					num2 = num4;
					num3 = item4.Value;
				}
			}
			int num11 = block.Codes.Count;
			if (num11 <= 0)
			{
				num11 = list2.Count;
			}
			names.Add(block.Name);
			codesList.Add(list2);
			tops.Add(text5);
			topBoards.Add(num.ToString());
			totals.Add(num11);
			reasons.Add((text6 != null) ? text6 : "");
			reasonCounts.Add(num3);
			reasonScores.Add(num2);
		}
		int count = names.Count;
		string[] kinds = new string[count];
		string[] newsTimes = new string[count];
		string[] newsTitles = new string[count];
		string[] newsSummaries = new string[count];
		HashSet<string> usedReasons = new HashSet<string>();
		HashSet<string> usedNews = new HashSet<string>();
		for (int i = 0; i < count; i++)
		{
			if (reasons[i].Length > 0 && reasonScores[i] >= 3 && reasonCounts[i] >= 2 && !usedReasons.Contains(reasons[i]))
			{
				kinds[i] = "reason";
				usedReasons.Add(reasons[i]);
			}
		}
		for (int j = 0; j < count; j++)
		{
			if (kinds[j] != null)
			{
				continue;
			}
			int score;
			ZtApi.HotNews hotNews = ZtApi.PickBlockHotNews(names[j], date, usedNews, out score);
			if (hotNews != null)
			{
				kinds[j] = "news";
				newsTimes[j] = hotNews.Time;
				newsTitles[j] = hotNews.Title;
				newsSummaries[j] = hotNews.Summary;
				usedNews.Add(hotNews.Title);
			}
		}
		List<string[]> list = new List<string[]>();
		for (int k = 0; k < count; k++)
		{
			string text8 = reasons[k];
			string text7 = "暂无板块级原因";
			string text10 = "同花顺未给出该板块的行业原因";
			if (text8.Length > 0)
			{
				string text9 = Regex.Replace(text8, "^\\s*(?:\\d+\\s*[、.．)）]|[（(]\\s*\\d+\\s*[）)]|[①-⑩])\\s*", "");
				int num10 = text9.IndexOf('。');
				if (num10 > 0)
				{
					text9 = text9.Substring(0, num10);
				}
				text7 = BriefText(text9, 26);
				if (text7.Length == 0)
				{
					text7 = BriefText(text8, 26);
				}
				text10 = text8;
			}
			string text11 = names[k] + "：" + totals[k] + " 只涨停\r\n";
			if (kinds[k] == "news")
			{
				string head = newsTimes[k] + " " + newsTitles[k];
				text7 = BriefText(head, 30);
				text11 = text11 + "[热点] " + newsTimes[k] + " " + newsTitles[k] + "\r\n";
				if (newsSummaries[k].Length > 0)
				{
					text11 = text11 + "[摘要] " + newsSummaries[k] + "\r\n";
				}
				text11 = text11 + "[行业原因] " + text10 + "\r\n代表股：" + tops[k];
			}
			else
			{
				text11 = text11 + "[行业原因] " + text10 + "\r\n代表股：" + tops[k];
			}
			list.Add(new string[6]
			{
				names[k],
				totals[k].ToString(),
				text7,
				string.Join(",", codesList[k].ToArray()),
				topBoards[k],
				text11
			});
		}
		list.Sort(delegate(string[] a, string[] b)
		{
			bool flag = a[0] == "其他";
			bool flag2 = b[0] == "其他";
			if (flag != flag2)
			{
				return flag ? 1 : (-1);
			}
			bool flag3 = a[2].Length > 0;
			bool flag4 = b[2].Length > 0;
			if (flag3 != flag4)
			{
				return (!flag3) ? 1 : (-1);
			}
			int num5 = int.Parse(a[1]);
			int num6 = int.Parse(b[1]);
			if (num5 != num6)
			{
				return num6 - num5;
			}
			int num7 = int.Parse(a[4]);
			int num8 = int.Parse(b[4]);
			return (num7 != num8) ? (num8 - num7) : string.Compare(a[0], b[0]);
		});
		if (list.Count > 20)
		{
			list = list.GetRange(0, 20);
		}
		dgv2.Rows.Clear();
		foreach (string[] item5 in list)
		{
			int index = dgv2.Rows.Add(item5[0], item5[1], item5[2]);
			dgv2.Rows[index].Tag = item5[3];
			dgv2.Rows[index].Cells[2].ToolTipText = item5[5];
			dgv2.Rows[index].Cells[0].ToolTipText = item5[5];
			dgv2.Rows[index].Cells[1].ToolTipText = item5[0] + "：共 " + item5[1] + " 只涨停，点击可选中左侧对应个股";
		}
	}
	private static int NameScore(string blockName, string text)
	{
		if (string.IsNullOrEmpty(blockName) || string.IsNullOrEmpty(text))
		{
			return 0;
		}
		string[] array = new string[7] { "概念", "板块", "指数", "行业", "服务", "设备", "其他" };
		for (int num = Math.Min(5, blockName.Length); num >= 2; num--)
		{
			for (int i = 0; i + num <= blockName.Length; i++)
			{
				string text2 = blockName.Substring(i, num);
				bool flag = false;
				string[] array2 = array;
				foreach (string text3 in array2)
				{
					if (text2 == text3)
					{
						flag = true;
						break;
					}
				}
				if (!flag && text.IndexOf(text2) >= 0)
				{
					return num;
				}
			}
		}
		string[][] blockAliases = BlockAliases;
		foreach (string[] array3 in blockAliases)
		{
			bool flag2 = false;
			string[] array4 = array3;
			foreach (string value in array4)
			{
				if (blockName.IndexOf(value) >= 0)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				continue;
			}
			string[] array5 = array3;
			foreach (string value2 in array5)
			{
				if (text.IndexOf(value2) >= 0)
				{
					return 2;
				}
			}
		}
		return 0;
	}

	private void FillBkTjByKpl(List<ZtApi.KplPlate> plates)
	{
		Dictionary<string, DataGridViewRow> dictionary = new Dictionary<string, DataGridViewRow>();
		foreach (DataGridViewRow item in (IEnumerable)dgv1.Rows)
		{
			string text = Convert.ToString(item.Cells[0].Value);
			if (!string.IsNullOrEmpty(text) && !dictionary.ContainsKey(text))
			{
				dictionary.Add(text, item);
			}
		}
		List<string[]> list = new List<string[]>();
		foreach (ZtApi.KplPlate plate in plates)
		{
			List<string> list2 = new List<string>();
			foreach (string key2 in plate.Stocks.Keys)
			{
				if (dictionary.ContainsKey(key2))
				{
					list2.Add(key2);
				}
			}
			if (list2.Count == 0)
			{
				continue;
			}
			int num = -1;
			string key = list2[0];
			foreach (string item2 in list2)
			{
				if (!int.TryParse(Convert.ToString(dictionary[item2].Cells[2].Value), out var result))
				{
					result = 1;
				}
				if (result > num)
				{
					num = result;
					key = item2;
				}
			}
			string[] array = plate.Stocks[key];
			string text2 = array[0];
			string text3 = array[3];
			if (string.IsNullOrEmpty(text3))
			{
				text3 = array[2];
			}
			else
			{
				int num2 = text3.IndexOf('；');
				if (num2 < 0)
				{
					num2 = text3.IndexOf(';');
				}
				if (num2 > 0 && num2 < 40)
				{
					text3 = text3.Substring(num2 + 1).Trim();
				}
			}
			string text4 = ((num > 0) ? (num + "板") : array[1]);
			string text5 = text2 + " " + text4 + ((text3.Length > 0) ? ("：" + text3) : "");
			string text6 = text5;
			if (text6.Length > 150)
			{
				text6 = text6.Substring(0, 150) + "…";
			}
			list.Add(new string[6]
			{
				plate.Name,
				list2.Count.ToString(),
				text6,
				string.Join(",", list2.ToArray()),
				num.ToString(),
				plate.Name + "：" + list2.Count + " 只涨停\r\n" + text5
			});
		}
		list.Sort(delegate(string[] a, string[] b)
		{
			bool flag = a[0] == "其他";
			bool flag2 = b[0] == "其他";
			if (flag != flag2)
			{
				return flag ? 1 : (-1);
			}
			int num3 = int.Parse(a[1]);
			int num4 = int.Parse(b[1]);
			if (num3 != num4)
			{
				return num4 - num3;
			}
			int num5 = int.Parse(a[4]);
			int num6 = int.Parse(b[4]);
			return (num5 != num6) ? (num6 - num5) : string.Compare(a[0], b[0]);
		});
		dgv2.Rows.Clear();
		foreach (string[] item3 in list)
		{
			int index = dgv2.Rows.Add(item3[0], item3[1], item3[2]);
			dgv2.Rows[index].Tag = item3[3];
			dgv2.Rows[index].Cells[2].ToolTipText = item3[5];
			dgv2.Rows[index].Cells[0].ToolTipText = item3[5];
			dgv2.Rows[index].Cells[1].ToolTipText = item3[0] + "：左侧共 " + item3[1] + " 只，点击可全部选中";
		}
	}

	private async void jr()
	{
		await jrAsync();
	}

	private async Task jrAsync()
	{
		ZtApi.PrefetchNews();
		ZtApi.PrefetchHotNews(DateTime.Today);
		await RunAsync("http://flash-api.xuangubao.cn/api/pool/detail?pool_name=limit_up");
		ZTXX();
		dpzdb("");
		lgt();
	}

	private async void button1_Click(object sender, EventArgs e)
	{
		if (((Control)this).Text != "简单复盘" || refreshBusy)
		{
			return;
		}
		refreshBusy = true;
		try
		{
			checkBox1.Checked = false;
			checkBox2.Checked = false;
			checkBox3.Checked = false;
			checkBox6.Checked = false;
			DateTime date = dti1.Value.Date;
			if (date == DateTime.Now.Date)
			{
				await jrAsync();
			}
			else
			{
				string text = "&date=" + dti1.Value.ToString("yyyy-MM-dd");
				string url = "http://flash-api.xuangubao.cn/api/pool/detail?pool_name=limit_up" + text;
				ZtApi.PrefetchHotNews(date);
				await RunAsync(url);
				ZTXX();
				dpzdb(text);
				lgt();
			}
		}
		catch
		{
		}
		finally
		{
			refreshBusy = false;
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
								DataRow dataRow3 = dataRow;
								dataRow3["涨停原因"] = dataRow3["涨停原因"]?.ToString() + root.data[i].surge_reason.related_plates[0].plate_name + text2;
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
					DataRow dataRow4 = dataTable.NewRow();
					dataRow4["股票代码"] = root.data[k].symbol.Substring(0, 6);
					dataRow4["股票名称"] = root.data[k].stock_chi_name;
					dataRow4["连板"] = root.data[k].limit_up_days;
					if (root.data[k].surge_reason != null)
					{
						if (root.data[k].surge_reason.related_plates == null)
						{
							dataRow4["涨停原因"] = "其他";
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
								DataRow dataRow5 = dataRow4;
								dataRow5["涨停原因"] = dataRow5["涨停原因"]?.ToString() + root.data[k].surge_reason.related_plates[0].plate_name + text3;
							}
							else
							{
								DataRow dataRow6 = dataRow4;
								dataRow6["涨停原因"] = dataRow6["涨停原因"]?.ToString() + root.data[k].surge_reason.related_plates[0].plate_name;
							}
						}
						dataRow4["涨停分析"] = root.data[k].surge_reason.stock_reason;
					}
					else
					{
						dataRow4["涨停原因"] = "其他";
					}
					dataRow4["最新"] = root.data[k].price;
					dataRow4["涨幅"] = GetPercentage(root.data[k].change_percent);
					dataRow4["封单比%"] = GetPercentage(root.data[k].buy_lock_volume_ratio);
					dataRow4["换手率"] = GetPercentage(root.data[k].turnover_ratio);
					dataRow4["流通值"] = zEy(root.data[k].non_restricted_capital);
					dataRow4["总市值"] = zEy(root.data[k].total_capital);
					dataRow4["首封时间"] = GetDateTime(root.data[k].first_limit_up.ToString());
					dataRow4["最后封板"] = GetDateTime(root.data[k].last_limit_up.ToString());
					dataRow4["开板"] = root.data[k].break_limit_up_times;
					if (root.data[k].m_days_n_boards_boards == 0)
					{
						dataRow4["几天几板"] = "";
					}
					else
					{
						dataRow4["几天几板"] = root.data[k].m_days_n_boards_days + "天" + root.data[k].m_days_n_boards_boards + "板";
					}
					if (root.data[k].surge_reason != null)
					{
						if (root.data[k].surge_reason.related_plates != null)
						{
							dataRow4["热点分析"] = root.data[k].surge_reason.related_plates[0].plate_reason;
						}
						else
						{
							dataRow4["热点分析"] = "";
						}
					}
					dataTable.Rows.Add(dataRow4);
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
		if (e.ColumnIndex < 0 || e.RowIndex < 0 || dgv2.Rows.Count <= 0)
		{
			return;
		}
		string text = Convert.ToString(dgv2.Rows[e.RowIndex].Cells[0].Value);
		string text2 = Convert.ToString(dgv2.Rows[e.RowIndex].Cells[2].Value);
		string text3 = Convert.ToString(dgv2.Rows[e.RowIndex].Cells[2].ToolTipText);
		if (!string.IsNullOrEmpty(text3))
		{
			int num = text3.IndexOf("\r\n");
			if (num > 0)
			{
				text2 = text3.Substring(num + 2);
			}
		}
		string text4 = Convert.ToString(dgv2.Rows[e.RowIndex].Cells[1].Value);
		rtxt1.Text = text + ": " + text4 + " 只  " + text2;
		dgv1.MultiSelect = true;
		dgv1.ClearSelection();
		int num2 = -1;
		string text5 = Convert.ToString(dgv2.Rows[e.RowIndex].Tag);
		if (!string.IsNullOrEmpty(text5))
		{
			HashSet<string> hashSet = new HashSet<string>(text5.Split(','));
			foreach (DataGridViewRow item in (IEnumerable)dgv1.Rows)
			{
				if (hashSet.Contains(Convert.ToString(item.Cells[0].Value)))
				{
					item.Selected = true;
					if (num2 < 0)
					{
						num2 = item.Index;
					}
				}
			}
		}
		else
		{
			foreach (DataGridViewRow item2 in (IEnumerable)dgv1.Rows)
			{
				if (item2.Cells[3].Value != null && item2.Cells[3].Value.ToString().Split('+')[0].Trim() == text)
				{
					item2.Selected = true;
					if (num2 < 0)
					{
						num2 = item2.Index;
					}
				}
			}
		}
		if (num2 >= 0)
		{
			dgv1.FirstDisplayedScrollingRowIndex = num2;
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
					((Control)this).BackColor = Color.FromName(text);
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
				rtxt1.Font = new System.Drawing.Font(familyName, 12f);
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
		ZtApi.HotNewsLoaded += OnHotNewsLoaded;
		timer2.Enabled = false;
		panel4.Visible = false;
		panel5.Visible = false;
		panel6.Visible = false;
		panel7.Visible = false;
		panel8.Visible = false;
		((Control)panelEx1).Visible = false;
		panel9.Visible = false;
		tsslbl4.Text = DateTime.Now.ToString();
		iniCon();
		method_1();
		((DataGridView)dGVX2).BackgroundColor = Color.White;
		((DataGridView)dGVX1).BackgroundColor = Color.White;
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
				((Control)dti1).Text = DateTime.Now.ToString("yyyy-MM-dd");
			}
			if (dti1.Value.DayOfWeek.ToString().Contains("Saturday"))
			{
				((Control)dti1).Text = dti1.Value.AddDays(-1.0).ToString();
				dateTimePicker1.Value = dateTimePicker1.Value.AddDays(-1.0);
			}
			if (dti1.Value.DayOfWeek.ToString().Contains("Sunday"))
			{
				((Control)dti1).Text = dti1.Value.AddDays(-2.0).ToString();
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
		return Marshal.PtrToStringAnsi(ExStr(((Control)this).Text));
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
				DialogResult dialogResult = MessageBox.Show("涨停原因导出Excel文件完毕！", " 导出Excel", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk);
				string text2 = text.Substring(0, text.LastIndexOf("\\"));
				text2 = text2 + "\\" + dti1.Value.ToString("yyyyMMdd") + "RD.xlsx";
				DataTable dataTable2 = new DataTable();
				dataTable2 = GetDgvToTable(dgv2);
				ExportExcel(dataTable2, text2);
				MessageBox.Show("热点导出Excel文件完毕！", " 导出Excel", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				if (dialogResult == DialogResult.Yes)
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

	private async void dpzdb(string strDT)
	{
		string url = "http://flash-api.xuangubao.cn/api/market_indicator/line?fields=rise_count,fall_count" + strDT;
		try
		{
			string httpWebRequest = await Task.Run(() => GetHttpWebRequest(url));
			if (httpWebRequest != null && httpWebRequest.Length >= 40)
			{
				dpzdClass.Root root = JsonConvert.DeserializeObject<dpzdClass.Root>(httpWebRequest);
				int index = root.data.Count - 1;
				lbl2.Text = "上涨:" + root.data[index].rise_count + "  下跌:" + root.data[index].fall_count + "\r\n";
			}
		}
		catch
		{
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

	private async void lgt()
	{
		try
		{
			string marketSummary = await Task.Run(() => ZtApi.GetMarketSummary());
			if (marketSummary != null)
			{
				((Control)labelX1).Text = marketSummary;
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
			((Control)dti1).Text = DateTime.Now.ToString("yyyy-MM-dd");
		}
		if (dti1.Value.DayOfWeek.ToString().Contains("Saturday"))
		{
			((Control)dti1).Text = dti1.Value.AddDays(-1.0).ToString();
		}
		if (dti1.Value.DayOfWeek.ToString().Contains("Sunday"))
		{
			((Control)dti1).Text = dti1.Value.AddDays(-2.0).ToString();
		}
	}

	private async void Run(string url)
	{
		await RunAsync(url);
	}

	private async Task RunAsync(string url)
	{
		string souyie = await Task.Run(() => GetSouyie(url));
		if (souyie != null && souyie.Length > 0 && !(souyie.Substring(0, 1) != "{") && souyie.Length >= 120)
		{
			QDt = FPTable(souyie);
			dgv1.SuspendLayout();
			try
			{
				dgv1.Rows.Clear();
				foreach (DataRow row in QDt.Rows)
				{
					dgv1.Rows.Add(row.ItemArray);
				}
			}
			finally
			{
				dgv1.ResumeLayout();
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
		JObject jObject = JObject.Parse(GetSouyie(url));
		if (!jObject["data"]["items"].HasValues)
		{
			return;
		}
		foreach (JToken item in (IEnumerable<JToken>)jObject["data"]["items"])
		{
			string text = item[0].ToString();
			string text2 = item[11].ToString();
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
		form.Owner = this;
		form.ShowDialog();
	}

	private string GetSouyie(string url)
	{
		string text = ZtApi.TryResolve(url);
		if (text != null)
		{
			return text;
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
		string text = LhbApi.TryResolve(StrUlr);
		if (text != null)
		{
			return text;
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
		if (((Control)this).Text != "简单复盘")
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
		if (((Control)this).Text != "简单复盘")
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
		form.Owner = this;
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
		string text = ZtApi.TryResolve(url);
		if (text != null)
		{
			return text;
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
		int num = idx;
		if (1 == 0)
		{
		}
		string text = num switch
		{
			4 => "300750", 
			2 => "300033", 
			3 => "002594", 
			0 => "601728", 
			1 => "601127", 
			_ => "600519", 
		};
		if (1 == 0)
		{
		}
		string url = "https://basic.10jqka.com.cn/api/stockph/popularity.php?code=" + text + "&data_type=rank";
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
		if (((Control)this).Text != "简单复盘")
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
				HoverShow(webBrowser1, urlString);
			}
			else
			{
				string urlString2 = "http://image.sinajs.cn/newchart/daily/n/" + text2 + ".gif";
				HoverShow(webBrowser1, urlString2);
			}
		}
	}

	private void dgv1_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
		HoverCancel(webBrowser1);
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
				HoverShow(webBrowser2, urlString);
			}
			else
			{
				string urlString2 = "http://image.sinajs.cn/newchart/daily/n/" + text2 + ".gif";
				HoverShow(webBrowser2, urlString2);
			}
		}
	}

	private void dgv3_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
		HoverCancel(webBrowser2);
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
				HoverShow(webBrowser3, urlString);
			}
			else
			{
				string urlString2 = "http://image.sinajs.cn/newchart/daily/n/" + text2 + ".gif";
				HoverShow(webBrowser3, urlString2);
			}
		}
	}

	private void dgv7_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
		HoverCancel(webBrowser3);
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
				HoverShow(webBrowser4, urlString);
			}
			else
			{
				string urlString2 = "http://image.sinajs.cn/newchart/daily/n/" + text2 + ".gif";
				HoverShow(webBrowser4, urlString2);
			}
		}
	}

	private void dgv8_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
		HoverCancel(webBrowser4);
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
			form.Owner = this;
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
		string text = LhbApi.TryResolve("https://eq.10jqka.com.cn/lhbclient/data/method/indexData/?date=" + dti1.Value.ToString("yyyy-MM-dd"));
		if (text != null)
		{
			return text;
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
				HoverShow(webBrowser5, urlString);
			}
			else
			{
				string urlString2 = "http://image.sinajs.cn/newchart/daily/n/" + text2 + ".gif";
				HoverShow(webBrowser5, urlString2);
			}
		}
	}

	private void dgv6_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
		HoverCancel(webBrowser5);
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
					Invoke((Action)delegate
					{
						CS_0024_003C_003E8__locals0._003C_003E4__this.tsPrg1.Value = CS_0024_003C_003E8__locals0.j;
					});
					int count = dgv1.Columns.Count;
					for (int num = 0; num < count; num++)
					{
						if (num > 0 && num < count)
						{
							text += ",";
						}
						if (dgv1.Rows[CS_0024_003C_003E8__locals0.j].Cells[num].Value == null)
						{
							text = text ?? "";
							continue;
						}
						string text2 = dgv1.Rows[CS_0024_003C_003E8__locals0.j].Cells[num].Value.ToString().Trim();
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
		for (int i = 0; i < dgv1.Rows.Count; i++)
		{
			list2.Add(dgv1.Rows[i].Cells[10].Value.ToString());
		}
		for (int j = 0; j < list2.Count; j++)
		{
			list.Add(Convert.ToDateTime(list2[j]).Hour);
		}
		foreach (IGrouping<int, int> item in from result in list
			group result by result)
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
		for (int i = 0; i < dgv3.Rows.Count; i++)
		{
			if (dgv3.Rows[i].Cells[7].Value != null)
			{
				list2.Add(dgv3.Rows[i].Cells[7].Value.ToString());
			}
		}
		for (int j = 0; j < list2.Count; j++)
		{
			list.Add(Convert.ToDateTime(list2[j]).Hour);
		}
		foreach (IGrouping<int, int> item in from result in list
			group result by result)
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
		sGC1.PrimaryGrid.SetGroup(sGC1.PrimaryGrid.Columns["涨停家数"], SortDirection.Descending);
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
		if (((CustomCollection<GridElement>)selectedRows).Count > 0)
		{
			GridElement gridElement = ((CustomCollection<GridElement>)selectedRows)[0];
			GridRow gridRow = (GridRow)((gridElement is GridRow) ? gridElement : null);
			if (gridRow.Cells.GetType() == gridRow.Cells.GetType())
			{
				((Control)richTextBoxEx1).Text = ((CustomCollection<GridCell>)gridRow.Cells)[0].Value.ToString() + " " + ((CustomCollection<GridCell>)gridRow.Cells)[1].Value.ToString() + " " + ((CustomCollection<GridCell>)gridRow.Cells)[7].Value.ToString() + "\n" + ((CustomCollection<GridCell>)gridRow.Cells)[8].Value.ToString();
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

	private async void ZTXX()
	{
		DateTime date = dti1.Value;
		try
		{
			string text = await Task.Run(() => ZtApi.GetStatText(date));
			if (text != null)
			{
				lbl5.Text = text;
			}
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
				((DataGridView)dGVX2).DataSource = dataTable;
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
				((DataGridView)dGVX1).DataSource = dataTable2;
				{
					foreach (DataRow row in dataTable3.Rows)
					{
						foreach (DataGridViewRow item in (IEnumerable)((DataGridView)dGVX1).Rows)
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
		string[] array3 = array2;
		foreach (string text in array3)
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
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("代码", typeof(string)));
		dataTable.Columns.Add(new DataColumn("连板", typeof(int)));
		DataTable dataTable2 = dataTable;
		lbClass.Root root = JsonConvert.DeserializeObject<lbClass.Root>(webData);
		for (int i = 0; i < root.data.Count; i++)
		{
			for (int j = 0; j < root.data[i].code_list.Count; j++)
			{
				DataRow dataRow = dataTable2.NewRow();
				dataRow["代码"] = root.data[i].code_list[j].code;
				dataRow["连板"] = root.data[i].code_list[j].continue_num;
				dataTable2.Rows.Add(dataRow);
			}
		}
		return dataTable2;
	}

	private void dGVX1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
	{
		Rectangle bounds = new Rectangle(e.RowBounds.Location.X, e.RowBounds.Location.Y, ((DataGridView)dGVX1).RowHeadersWidth - 4, e.RowBounds.Height);
		TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(), ((DataGridView)dGVX1).RowHeadersDefaultCellStyle.Font, bounds, ((DataGridView)dGVX1).RowHeadersDefaultCellStyle.ForeColor, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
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
		if (e.GridCell.ColumnIndex >= 0 && e.GridCell.ColumnIndex <= 1 && e.GridCell.RowIndex >= 0 && ((CustomCollection<GridElement>)sGC1.PrimaryGrid.Rows).Count > 0)
		{
			string text = ((CustomCollection<GridCell>)e.GridCell.GridRow.Cells)[0].Value.ToString();
			string text2 = "";
			((Control)panelEx1).Visible = true;
			text2 = ((!(text.Substring(0, 1) == "6")) ? ("sz" + text) : ("sh" + text));
			if (e.GridCell.ColumnIndex == 0)
			{
				string urlString = "http://image.sinajs.cn/newchart/daily/n/" + text2 + ".gif";
				HoverShow(webBrowser6, urlString);
			}
			else if (e.GridCell.ColumnIndex == 1)
			{
				string urlString2 = "http://image.sinajs.cn/newchart/min/n/" + text2 + ".gif";
				HoverShow(webBrowser6, urlString2);
			}
		}
	}

	private void sGC1_CellMouseLeave(object sender, GridCellEventArgs e)
	{
		HoverCancel(webBrowser6);
		((Control)panelEx1).Visible = false;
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
		((Control)richTextBoxEx2).Text = "";
		foreach (IGrouping<string, string> item in list2)
		{
			RichTextBoxEx richTextBoxEx = richTextBoxEx2;
			((Control)richTextBoxEx).Text = ((Control)richTextBoxEx).Text + item.Key.ToString() + " " + item.Count() + "个概念\n";
		}
	}

	private void dGVX1_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex >= 0 && e.ColumnIndex <= 1 && e.RowIndex >= 0 && ((DataGridView)dGVX1).Rows.Count > 0)
		{
			panel9.Visible = true;
			string text = ((DataGridView)dGVX1).Rows[e.RowIndex].Cells[0].Value.ToString();
			string text2 = "";
			text2 = ((!(text.Substring(0, 1) == "6")) ? ("sz" + text) : ("sh" + text));
			if (e.ColumnIndex == 0)
			{
				string urlString = "http://image.sinajs.cn/newchart/daily/n/" + text2 + ".gif";
				HoverShow(webBrowser7, urlString);
			}
			else
			{
				string urlString2 = "http://image.sinajs.cn/newchart/min/n/" + text2 + ".gif";
				HoverShow(webBrowser7, urlString2);
			}
		}
	}

	private void dGVX1_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
		HoverCancel(webBrowser7);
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
		try
		{
			Stream license = File.OpenRead(AppDomain.CurrentDomain.BaseDirectory + "License.lic");
			new Aspose.Cells.License().SetLicense(license);
			Workbook workbook = new Workbook();
			Worksheet worksheet = workbook.Worksheets[0];
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < dt.Columns.Count; i++)
			{
				Cell cell = worksheet.Cells[num, num2 + i];
				cell.PutValue(dt.Columns[i].ColumnName);
				cell.Style.Font.Name = "宋体";
				cell.Style.Font.IsBold = true;
				cell.Style.Font.Size = 12;
				cell.Style.Font.Color = Color.Black;
				cell.Style.BackgroundColor = Color.LightGreen;
			}
			num++;
			for (int j = 0; j < dt.Rows.Count; j++)
			{
				for (int k = 0; k < dt.Columns.Count; k++)
				{
					worksheet.Cells[num + j, num2 + k].PutValue(dt.Rows[j][k]);
				}
			}
			worksheet.AutoFitColumns();
			FileStream fileStream = new FileStream(svName, FileMode.Create);
			fileStream.Close();
			fileStream.Dispose();
			workbook.Save(svName);
			worksheet = null;
			workbook = null;
		}
		catch
		{
		}
	}

	private void button15_Click(object sender, EventArgs e)
	{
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
				Workbook workbook = new Workbook();
				workbook.Open(openFileDialog.FileName);
				Cells cells = workbook.Worksheets[0].Cells;
				new DataTable();
				foreach (DataRow row in cells.ExportDataTableAsString(0, 0, cells.MaxDataRow + 1, cells.MaxColumn + 1, exportColumnName: true).Rows)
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
		Workbook workbook = new Workbook();
		workbook.Open(path);
		Cells cells = workbook.Worksheets[0].Cells;
		return cells.ExportDataTableAsString(0, 0, cells.MaxDataRow + 1, cells.MaxDataColumn + 1, exportColumnName: true);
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
			((Control)dti1).Text = DateTime.Now.ToString("yyyy-MM-dd");
		}
		if (dti1.Value.DayOfWeek.ToString().Contains("Saturday"))
		{
			((Control)dti1).Text = dti1.Value.AddDays(-1.0).ToString();
		}
		if (dti1.Value.DayOfWeek.ToString().Contains("Sunday"))
		{
			((Control)dti1).Text = dti1.Value.AddDays(-2.0).ToString();
		}
	}

	private void dGVX1_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		((DataGridView)dGVX1).SelectionMode = DataGridViewSelectionMode.FullRowSelect;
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
		try
		{
			HoClass.Root root = JsonConvert.DeserializeObject<HoClass.Root>(Hday());
			DayLabel dayLabel = (DayLabel)((sender is DayLabel) ? sender : null);
			if (dayLabel.Date > DateTime.Now)
			{
				dayLabel.Selectable = false;
				dayLabel.TrackMouse = false;
				dayLabel.TextColor = Color.Gray;
			}
			if (dayLabel != null && dayLabel.Date <= DateTime.MinValue)
			{
				return;
			}
			if (dayLabel.Date.DayOfWeek == DayOfWeek.Sunday || dayLabel.Date.DayOfWeek == DayOfWeek.Saturday)
			{
				dayLabel.Selectable = false;
				dayLabel.TrackMouse = false;
				e.PaintBackground();
				e.PaintText(Color.Gray);
				Rectangle bounds = dayLabel.Bounds;
				bounds.Inflate(-2, -2);
				SmoothingMode smoothingMode = e.Graphics.SmoothingMode;
				e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
				using (Pen pen = new Pen(Color.FromArgb(128, Color.Red)))
				{
					e.Graphics.DrawLine(pen, bounds.X, bounds.Y, bounds.Right, bounds.Bottom);
					e.Graphics.DrawLine(pen, bounds.Right, bounds.Y, bounds.X, bounds.Bottom);
				}
				e.Graphics.SmoothingMode = smoothingMode;
				e.RenderParts = eDayPaintParts.None;
			}
			for (int i = 0; i < root.data.Count; i++)
			{
				for (int j = 0; j < root.data[i].Holiday.Count; j++)
				{
					DateTime dateTime = Convert.ToDateTime(root.data[i].Year + "-" + root.data[i].Holiday[j]);
					if (dayLabel.Date == dateTime)
					{
						dayLabel.Selectable = false;
						dayLabel.TrackMouse = false;
						e.PaintBackground();
						e.PaintText(Color.Gray);
						Rectangle bounds2 = dayLabel.Bounds;
						bounds2.Inflate(-2, -2);
						SmoothingMode smoothingMode2 = e.Graphics.SmoothingMode;
						e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
						using (Pen pen2 = new Pen(Color.FromArgb(128, Color.Red)))
						{
							e.Graphics.DrawLine(pen2, bounds2.X, bounds2.Y, bounds2.Right, bounds2.Bottom);
							e.Graphics.DrawLine(pen2, bounds2.Right, bounds2.Y, bounds2.X, bounds2.Bottom);
						}
						e.Graphics.SmoothingMode = smoothingMode2;
						e.RenderParts = eDayPaintParts.None;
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
		if (int.TryParse(((Control)textBoxX_0).Text, out var _))
		{
			int num = 0;
			while (true)
			{
				if (num < dgv1.Rows.Count)
				{
					if (!(dgv1.Rows[num].Cells[0].Value.ToString() == ((Control)textBoxX_0).Text))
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
			((Control)textBoxX_0).Text = "";
		}
		else
		{
			if (((Control)textBoxX_0).Text.Length > 4)
			{
				return;
			}
			string text = ((Control)textBoxX_0).Text.ToUpper();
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
			((Control)textBoxX_0).Text = "";
		}
	}

	public static string ConvToPinYin(string str)
	{
		if (str == null || str.Length <= 0)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder("");
		ChineseChar chineseChar = null;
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
			chineseChar = new ChineseChar(str[i]);
			if (chineseChar.Pinyins[0] != null && chineseChar.Pinyins[0].Length > 0)
			{
				stringBuilder.Append(chineseChar.Pinyins[0][0]);
			}
		}
		return stringBuilder.ToString();
	}

	private void textBoxX1_Click(object sender, EventArgs e)
	{
		((Control)textBoxX_0).Text = "";
	}

	private void pictureBox1_Click(object sender, EventArgs e)
	{
		dgv1.ClearSelection();
		if (int.TryParse(((Control)textBoxX_0).Text, out var _))
		{
			int num = 0;
			while (true)
			{
				if (num >= dgv1.Rows.Count)
				{
					return;
				}
				if (dgv1.Rows[num].Cells[0].Value.ToString() == ((Control)textBoxX_0).Text)
				{
					break;
				}
				num++;
			}
			dgv1.Rows[num].Selected = true;
			dgv1.FirstDisplayedScrollingRowIndex = num;
			((Control)textBoxX_0).Text = "";
		}
		else
		{
			if (((Control)textBoxX_0).Text.Length > 4)
			{
				return;
			}
			string text = ((Control)textBoxX_0).Text.ToUpper();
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
			((Control)textBoxX_0).Text = "";
		}
	}

	private void dGVX1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int index = ((DataGridView)dGVX1).CurrentRow.Index;
		string code = ((DataGridView)dGVX1).Rows[index].Cells[0].Value.ToString();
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
		if (((DataGridView)dGVX1).Rows.Count != 0)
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
				dataTable = GetDgvToTable(dGVX1);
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
		if (((CustomCollection<GridElement>)selectedRows).Count > 0)
		{
			GridElement gridElement = ((CustomCollection<GridElement>)selectedRows)[0];
			GridRow gridRow = (GridRow)((gridElement is GridRow) ? gridElement : null);
			if (gridRow.Cells.GetType() == gridRow.Cells.GetType())
			{
				code = ((CustomCollection<GridCell>)gridRow.Cells)[0].Value.ToString();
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
			buttonX2.PerformClick();
			return;
		}
		for (int i = 0; i < ((DataGridView)dGVX1).Rows.Count; i++)
		{
			if (Convert.ToDouble(((DataGridView)dGVX1).Rows[i].Cells[2].Value.ToString()) < 19.0)
			{
				((DataGridView)dGVX1).Rows.Remove(((DataGridView)dGVX1).Rows[i]);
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
		if (((CustomCollection<GridElement>)sGC1.PrimaryGrid.Rows).Count != 0)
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
			form.Owner = this;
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
				form.Owner = this;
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
			Workbook workbook = new Workbook();
			workbook.Open(openFileDialog.FileName);
			Cells cells = workbook.Worksheets[0].Cells;
			new DataTable();
			foreach (DataRow row in cells.ExportDataTableAsString(0, 0, cells.MaxDataRow + 1, cells.MaxColumn + 1, exportColumnName: true).Rows)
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
					HoverShow(webBrowser8, urlString);
				}
				if (e.ColumnIndex == 2)
				{
					string urlString2 = "http://image.sinajs.cn/newchart/min/n/" + text2 + ".gif";
					HoverShow(webBrowser8, urlString2);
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
					((Control)richTextBoxEx3).Text = root2.ShortName + "  " + root2.Info + "\r\n" + text;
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
		string text = LhbApi.TryResolve("https://applhb.longhuvip.com/w1/api/index.php?c=Index&a=YouZiDongXiangByList&Time=" + strTM);
		if (text != null)
		{
			return text;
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
		string text = LhbApi.TryResolve("https://applhb.longhuvip.com/w1/api/index.php?c=BusinessGroup&a=GroupInfo&GID=" + ID + "&Time=" + dti1.Value.ToString("yyyy-MM-dd"));
		if (text != null)
		{
			return text;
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
								System.Windows.Forms.Label label = label11;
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
				((Control)richTextBoxEx3).Text = root.ShortName + "  " + root.Info + "\r\n" + text2;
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
			buttonX1.PerformClick();
		}
		if (!tp8 && tabControl1.SelectedTab == tabPage8)
		{
			tp8 = true;
			buttonX2.PerformClick();
		}
		if (!tp9 && tabControl1.SelectedTab == tabPage9)
		{
			tp9 = true;
			buttonX7.PerformClick();
		}
		if (tabControl1.SelectedTab == tabPage_1)
		{
			webBrowser9.Navigate("http://webclient.vsatauth.com/ycpj/CacheHTML/VsatZC/Vsatgl.html");
		}
		if (tabControl1.SelectedTab == tabPage_2)
		{
			buttonX_0.PerformClick();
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
				((Control)labelX13).Text = NameSix;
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
			form.Owner = this;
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
		((Control)this).Text = webBrowser9.DocumentTitle;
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
			((Control)ritBox1).Text = "";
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
		string text = LhbApi.TryResolve(strUrl);
		if (text != null)
		{
			return text;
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
		((Control)ritBox1).Text = "";
		dgv11.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		if (e.ColumnIndex >= 0 && e.RowIndex >= 0 && dgv11.Rows.Count > 0)
		{
			string text = dgv11.Rows[e.RowIndex].Cells[0].Value.ToString().Replace("\r\n", " ");
			((Control)ritBox1).Text = text + ": " + dgv11.Rows[e.RowIndex].Cells[9].Value.ToString();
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
				DialogResult dialogResult = MessageBox.Show("导出Excel文件完毕！  是否打开EXCEL文件？", " 导出Excel", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk);
				string text2 = text.Substring(0, text.LastIndexOf("\\"));
				text2 = text2 + "\\" + dti1.Value.ToString("yyyyMMdd") + "KPLTJ.xlsx";
				DataTable dataTable2 = new DataTable();
				dataTable2 = GetDgvToTable(dgv12);
				ExportExcel(dataTable2, text2);
				MessageBox.Show("开盘听统计导出Excel文件完毕！", " 导出Excel", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				if (dialogResult == DialogResult.Yes)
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
			((Control)textBoxX_3).Focus();
			((Control)textBoxX_3).Text = "";
		}
	}

	private void textBoxX3_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\r')
		{
			((Control)textBoxX_2).Focus();
			((Control)textBoxX_2).Text = "";
		}
	}

	private void textBoxX4_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\r')
		{
			((Control)textBoxX_1).Focus();
			((Control)textBoxX_1).Text = "";
		}
	}

	private void textBoxX5_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\r')
		{
			buttonX_3.PerformClick();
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
		if (((Control)textBoxX_4).Text != "" && ((Control)textBoxX_1).Text != "" && ((Control)textBoxX_3).Text != "" && ((Control)textBoxX_2).Text != "")
		{
			double num = Convert.ToDouble(((Control)textBoxX_4).Text) + Convert.ToDouble(((Control)textBoxX_2).Text);
			double num2 = Convert.ToDouble(((Control)textBoxX_4).Text) * Convert.ToDouble(((Control)textBoxX_3).Text) + Convert.ToDouble(((Control)textBoxX_2).Text) * Convert.ToDouble(((Control)textBoxX_1).Text);
			((Control)labelX12).Text = (num2 / num).ToString("0.000");
			((Control)labelX11).Text = num.ToString();
		}
	}

	private void Jiancang()
	{
		if (((Control)textBoxX_4).Text != "" && ((Control)textBoxX_1).Text != "" && ((Control)textBoxX_3).Text != "" && ((Control)textBoxX_2).Text != "")
		{
			double num = Convert.ToDouble(((Control)textBoxX_4).Text) - Convert.ToDouble(((Control)textBoxX_2).Text);
			double num2 = (Convert.ToDouble(((Control)textBoxX_4).Text) * Convert.ToDouble(((Control)textBoxX_3).Text) - Convert.ToDouble(((Control)textBoxX_2).Text) * Convert.ToDouble(((Control)textBoxX_1).Text)) / (Convert.ToDouble(((Control)textBoxX_4).Text) - Convert.ToDouble(((Control)textBoxX_2).Text));
			((Control)labelX12).Text = num2.ToString("0.000");
			((Control)labelX11).Text = num.ToString();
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
			form.Owner = this;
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
			form.Owner = this;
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
			form.Owner = this;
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
			form.Owner = this;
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
			form.Owner = this;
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
		if (!(((Control)this).Text != "简单复盘"))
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
			form.Owner = this;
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
			form.Owner = this;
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
		if (textBox1.Text == "" || ((DataGridView)dGVX1).Rows.Count < 1)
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
					for (int i = 0; i < ((DataGridView)dGVX1).Rows.Count; i++)
					{
						if (((DataGridView)dGVX1).Rows[i].Cells[0].Value != null)
						{
							string text4 = ((DataGridView)dGVX1).Rows[i].Cells[0].Value.ToString();
							text3 = ((DataGridView)dGVX1).Rows[i].Cells[4].Value.ToString();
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
			base.TopMost = true;
			tms = false;
			button36.Text = "取消置顶";
			button36.BackColor = Color.Cyan;
		}
		else
		{
			base.TopMost = false;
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
		this.components = new System.ComponentModel.Container();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(简单复盘.Form1));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
		System.Windows.Forms.DataVisualization.Charting.Legend legend = new System.Windows.Forms.DataVisualization.Charting.Legend();
		System.Windows.Forms.DataVisualization.Charting.Series series = new System.Windows.Forms.DataVisualization.Charting.Series();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle21 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle22 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle23 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle24 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle25 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle26 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle27 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle28 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle29 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle30 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle31 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle32 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle33 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle34 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle35 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle36 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle37 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle38 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle39 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle40 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle41 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle42 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle43 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle44 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle45 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle46 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle47 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle48 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle49 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle50 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle51 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle52 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle53 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle54 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle55 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle56 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle57 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle58 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle59 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle60 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle61 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle62 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle63 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle64 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle65 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle66 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle67 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle68 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle69 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle70 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle71 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle72 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle73 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle74 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle75 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle76 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle77 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle78 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle79 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle80 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle81 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle82 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle83 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle84 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle85 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle86 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle87 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle88 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle89 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle90 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle91 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle92 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle93 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle94 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle95 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle96 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle97 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle98 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle99 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle100 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle101 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle102 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle103 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle104 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle105 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle106 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle107 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle108 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle109 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle110 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle111 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle112 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle113 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle114 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle115 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle116 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle117 = new System.Windows.Forms.DataGridViewCellStyle();
		this.lbl1 = new System.Windows.Forms.Label();
		this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.进股吧ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.同花顺F10ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.龙虎榜ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.设置字体红色ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.设置字体ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.checkBox4 = new System.Windows.Forms.CheckBox();
		this.statusStrip1 = new System.Windows.Forms.StatusStrip();
		this.tsslbl1 = new System.Windows.Forms.ToolStripStatusLabel();
		this.tsslbl2 = new System.Windows.Forms.ToolStripStatusLabel();
		this.tsslbl7 = new System.Windows.Forms.ToolStripStatusLabel();
		this.tsslbl5 = new System.Windows.Forms.ToolStripStatusLabel();
		this.tsslbl4 = new System.Windows.Forms.ToolStripStatusLabel();
		this.tsslbl6 = new System.Windows.Forms.ToolStripStatusLabel();
		this.tsPrg1 = new System.Windows.Forms.ToolStripProgressBar();
		this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
		this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
		this.btn3 = new System.Windows.Forms.Button();
		this.btn4 = new System.Windows.Forms.Button();
		this.lbl2 = new System.Windows.Forms.Label();
		this.lbl3 = new System.Windows.Forms.Label();
		this.lbl4 = new System.Windows.Forms.Label();
		this.btn5 = new System.Windows.Forms.Button();
		this.dti1 = new DevComponents.Editors.DateTimeAdv.DateTimeInput();
		this.styleManager1 = new DevComponents.DotNetBar.StyleManager(this.components);
		this.timer1 = new System.Windows.Forms.Timer(this.components);
		this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.button4 = new System.Windows.Forms.Button();
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		this.textBoxX_0 = new DevComponents.DotNetBar.Controls.TextBoxX();
		this.dgv1 = new System.Windows.Forms.DataGridView();
		this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column29 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.btn2 = new System.Windows.Forms.Button();
		this.btn1 = new System.Windows.Forms.Button();
		this.button3 = new System.Windows.Forms.Button();
		this.button8 = new System.Windows.Forms.Button();
		this.checkBox2 = new System.Windows.Forms.CheckBox();
		this.button12 = new System.Windows.Forms.Button();
		this.checkBox3 = new System.Windows.Forms.CheckBox();
		this.checkBox5 = new System.Windows.Forms.CheckBox();
		this.checkBox6 = new System.Windows.Forms.CheckBox();
		this.textBox1 = new System.Windows.Forms.TextBox();
		this.button16 = new System.Windows.Forms.Button();
		this.button17 = new System.Windows.Forms.Button();
		this.button23 = new System.Windows.Forms.Button();
		this.labelX1 = new DevComponents.DotNetBar.LabelX();
		this.tabPage9 = new System.Windows.Forms.TabPage();
		this.button30 = new System.Windows.Forms.Button();
		this.textBox3 = new System.Windows.Forms.TextBox();
		this.label13 = new System.Windows.Forms.Label();
		this.label12 = new System.Windows.Forms.Label();
		this.label11 = new System.Windows.Forms.Label();
		this.richTextBoxEx3 = new DevComponents.DotNetBar.Controls.RichTextBoxEx();
		this.dgv9 = new System.Windows.Forms.DataGridView();
		this.Column58 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column59 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column60 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column61 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column62 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.contextMenuStrip7 = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.东财股吧ToolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
		this.龙虎榜ToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
		this.buttonX7 = new DevComponents.DotNetBar.ButtonX();
		this.panel11 = new System.Windows.Forms.Panel();
		this.webBrowser8 = new System.Windows.Forms.WebBrowser();
		this.buttonX6 = new DevComponents.DotNetBar.ButtonX();
		this.tabPage8 = new System.Windows.Forms.TabPage();
		this.buttonX_6 = new DevComponents.DotNetBar.ButtonX();
		this.checkBox7 = new System.Windows.Forms.CheckBox();
		this.panel9 = new System.Windows.Forms.Panel();
		this.webBrowser7 = new System.Windows.Forms.WebBrowser();
		this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
		this.dGVX2 = new DevComponents.DotNetBar.Controls.DataGridViewX();
		this.buttonX4 = new DevComponents.DotNetBar.ButtonX();
		this.buttonX2 = new DevComponents.DotNetBar.ButtonX();
		this.dGVX1 = new DevComponents.DotNetBar.Controls.DataGridViewX();
		this.tabPage7 = new System.Windows.Forms.TabPage();
		this.buttonX5 = new DevComponents.DotNetBar.ButtonX();
		this.buttonX3 = new DevComponents.DotNetBar.ButtonX();
		this.richTextBoxEx2 = new DevComponents.DotNetBar.Controls.RichTextBoxEx();
		this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
		this.webBrowser6 = new System.Windows.Forms.WebBrowser();
		this.buttonX1 = new DevComponents.DotNetBar.ButtonX();
		this.richTextBoxEx1 = new DevComponents.DotNetBar.Controls.RichTextBoxEx();
		this.sGC1 = new DevComponents.DotNetBar.SuperGrid.SuperGridControl();
		this.gridColumn1 = new DevComponents.DotNetBar.SuperGrid.GridColumn();
		this.gridColumn2 = new DevComponents.DotNetBar.SuperGrid.GridColumn();
		this.gridColumn3 = new DevComponents.DotNetBar.SuperGrid.GridColumn();
		this.gridColumn4 = new DevComponents.DotNetBar.SuperGrid.GridColumn();
		this.gridColumn5 = new DevComponents.DotNetBar.SuperGrid.GridColumn();
		this.gridColumn6 = new DevComponents.DotNetBar.SuperGrid.GridColumn();
		this.gridColumn7 = new DevComponents.DotNetBar.SuperGrid.GridColumn();
		this.gridColumn8 = new DevComponents.DotNetBar.SuperGrid.GridColumn();
		this.gridColumn9 = new DevComponents.DotNetBar.SuperGrid.GridColumn();
		this.gridColumn10 = new DevComponents.DotNetBar.SuperGrid.GridColumn();
		this.tabPage6 = new System.Windows.Forms.TabPage();
		this.splitContainer6 = new System.Windows.Forms.SplitContainer();
		this.button19 = new System.Windows.Forms.Button();
		this.radioButton5 = new System.Windows.Forms.RadioButton();
		this.button7 = new System.Windows.Forms.Button();
		this.panel7 = new System.Windows.Forms.Panel();
		this.webBrowser4 = new System.Windows.Forms.WebBrowser();
		this.dgv8 = new System.Windows.Forms.DataGridView();
		this.Column49 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column50 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column51 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column52 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column53 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column54 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column55 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column56 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column57 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.contextMenuStrip4 = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.东财股吧ToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.龙虎榜ToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.tabPage5 = new System.Windows.Forms.TabPage();
		this.splitContainer5 = new System.Windows.Forms.SplitContainer();
		this.button18 = new System.Windows.Forms.Button();
		this.radioButton3 = new System.Windows.Forms.RadioButton();
		this.button6 = new System.Windows.Forms.Button();
		this.panel6 = new System.Windows.Forms.Panel();
		this.webBrowser3 = new System.Windows.Forms.WebBrowser();
		this.dgv7 = new System.Windows.Forms.DataGridView();
		this.Column37 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column38 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column39 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column40 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column41 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column42 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column43 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column44 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column45 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column46 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column47 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column48 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.contextMenuStrip6 = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.东财股吧ToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
		this.tabPage4 = new System.Windows.Forms.TabPage();
		this.splitContainer4 = new System.Windows.Forms.SplitContainer();
		this.button9 = new System.Windows.Forms.Button();
		this.label3 = new System.Windows.Forms.Label();
		this.button5 = new System.Windows.Forms.Button();
		this.panel8 = new System.Windows.Forms.Panel();
		this.webBrowser5 = new System.Windows.Forms.WebBrowser();
		this.dgv6 = new System.Windows.Forms.DataGridView();
		this.Column30 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column31 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column32 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column33 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column34 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column35 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column36 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.contextMenuStrip5 = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.东财股吧ToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
		this.龙虎榜ToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
		this.tabPage3 = new System.Windows.Forms.TabPage();
		this.panel3 = new System.Windows.Forms.Panel();
		this.label2 = new System.Windows.Forms.Label();
		this.label1 = new System.Windows.Forms.Label();
		this.dgv5 = new System.Windows.Forms.DataGridView();
		this.Column24 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column25 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column26 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column27 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column28 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dgv4 = new System.Windows.Forms.DataGridView();
		this.Column19 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column20 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column21 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column22 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column23 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.button2 = new System.Windows.Forms.Button();
		this.tabPage2 = new System.Windows.Forms.TabPage();
		this.panel2 = new System.Windows.Forms.Panel();
		this.button25 = new System.Windows.Forms.Button();
		this.button20 = new System.Windows.Forms.Button();
		this.button13 = new System.Windows.Forms.Button();
		this.radioButton2 = new System.Windows.Forms.RadioButton();
		this.button1 = new System.Windows.Forms.Button();
		this.splitContainer3 = new System.Windows.Forms.SplitContainer();
		this.panel5 = new System.Windows.Forms.Panel();
		this.webBrowser2 = new System.Windows.Forms.WebBrowser();
		this.dgv3 = new System.Windows.Forms.DataGridView();
		this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.contextMenuStrip3 = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.东财股吧ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.同花顺F10ToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.richTextBox2 = new System.Windows.Forms.RichTextBox();
		this.tabPage1 = new System.Windows.Forms.TabPage();
		this.panel1 = new System.Windows.Forms.Panel();
		this.button36 = new System.Windows.Forms.Button();
		this.textBox2 = new System.Windows.Forms.TextBox();
		this.panel10 = new System.Windows.Forms.Panel();
		this.radioButton4 = new System.Windows.Forms.RadioButton();
		this.radioButton1 = new System.Windows.Forms.RadioButton();
		this.label5 = new System.Windows.Forms.Label();
		this.comboBox1 = new System.Windows.Forms.ComboBox();
		this.button15 = new System.Windows.Forms.Button();
		this.checkBox1 = new System.Windows.Forms.CheckBox();
		this.splitContainer1 = new System.Windows.Forms.SplitContainer();
		this.splitContainer2 = new System.Windows.Forms.SplitContainer();
		this.panel4 = new System.Windows.Forms.Panel();
		this.webBrowser1 = new System.Windows.Forms.WebBrowser();
		this.dgv2 = new System.Windows.Forms.DataGridView();
		this.Column16 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column17 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column18 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.rtxt1 = new System.Windows.Forms.RichTextBox();
		this.tabControl1 = new System.Windows.Forms.TabControl();
		this.tabPage_0 = new System.Windows.Forms.TabPage();
		this.groupPanel1 = new DevComponents.DotNetBar.Controls.GroupPanel();
		this.labelX13 = new DevComponents.DotNetBar.LabelX();
		this.radioButton7 = new System.Windows.Forms.RadioButton();
		this.radioButton6 = new System.Windows.Forms.RadioButton();
		this.buttonX_3 = new DevComponents.DotNetBar.ButtonX();
		this.labelX12 = new DevComponents.DotNetBar.LabelX();
		this.labelX11 = new DevComponents.DotNetBar.LabelX();
		this.textBoxX_1 = new DevComponents.DotNetBar.Controls.TextBoxX();
		this.textBoxX_2 = new DevComponents.DotNetBar.Controls.TextBoxX();
		this.textBoxX_3 = new DevComponents.DotNetBar.Controls.TextBoxX();
		this.textBoxX_4 = new DevComponents.DotNetBar.Controls.TextBoxX();
		this.labelX10 = new DevComponents.DotNetBar.LabelX();
		this.labelX9 = new DevComponents.DotNetBar.LabelX();
		this.labelX8 = new DevComponents.DotNetBar.LabelX();
		this.labelX7 = new DevComponents.DotNetBar.LabelX();
		this.labelX6 = new DevComponents.DotNetBar.LabelX();
		this.labelX5 = new DevComponents.DotNetBar.LabelX();
		this.panelEx2 = new DevComponents.DotNetBar.PanelEx();
		this.dataGridView2 = new System.Windows.Forms.DataGridView();
		this.Column75 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column76 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column77 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column78 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column79 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column80 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column81 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column82 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridView1 = new System.Windows.Forms.DataGridView();
		this.panelEx3 = new DevComponents.DotNetBar.PanelEx();
		this.buttonX_4 = new DevComponents.DotNetBar.ButtonX();
		this.buttonX_5 = new DevComponents.DotNetBar.ButtonX();
		this.dateTimeInput2 = new DevComponents.Editors.DateTimeAdv.DateTimeInput();
		this.dateTimeInput1 = new DevComponents.Editors.DateTimeAdv.DateTimeInput();
		this.buttonX9 = new DevComponents.DotNetBar.ButtonX();
		this.buttonX8 = new DevComponents.DotNetBar.ButtonX();
		this.labelX3 = new DevComponents.DotNetBar.LabelX();
		this.labelX2 = new DevComponents.DotNetBar.LabelX();
		this.tabPage_1 = new System.Windows.Forms.TabPage();
		this.toolStrip1 = new System.Windows.Forms.ToolStrip();
		this.toolStripTextBox1 = new System.Windows.Forms.ToolStripTextBox();
		this.toolStripButton15 = new System.Windows.Forms.ToolStripButton();
		this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
		this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
		this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
		this.toolStripButton5 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton6 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton7 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton11 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton12 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton13 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton14 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton16 = new System.Windows.Forms.ToolStripButton();
		this.toolStripButton17 = new System.Windows.Forms.ToolStripButton();
		this.webBrowser9 = new System.Windows.Forms.WebBrowser();
		this.tabPage_2 = new System.Windows.Forms.TabPage();
		this.splitContainer7 = new System.Windows.Forms.SplitContainer();
		this.buttonX_0 = new DevComponents.DotNetBar.ButtonX();
		this.webBrowser10 = new System.Windows.Forms.WebBrowser();
		this.tabPage_3 = new System.Windows.Forms.TabPage();
		this.button34 = new System.Windows.Forms.Button();
		this.checkBoxX_0 = new DevComponents.DotNetBar.Controls.CheckBoxX();
		this.label4 = new System.Windows.Forms.Label();
		this.splitContainer8 = new System.Windows.Forms.SplitContainer();
		this.splitContainer9 = new System.Windows.Forms.SplitContainer();
		this.dgv11 = new System.Windows.Forms.DataGridView();
		this.Column63 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column64 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column65 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column66 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column67 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column68 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column69 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column70 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column71 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column72 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dgv12 = new System.Windows.Forms.DataGridView();
		this.Column73 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column74 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.ritBox1 = new DevComponents.DotNetBar.Controls.RichTextBoxEx();
		this.buttonX_1 = new DevComponents.DotNetBar.ButtonX();
		this.buttonX_2 = new DevComponents.DotNetBar.ButtonX();
		this.tabPage_4 = new System.Windows.Forms.TabPage();
		this.button31 = new System.Windows.Forms.Button();
		this.textBox4 = new System.Windows.Forms.TextBox();
		this.Hdgv6 = new System.Windows.Forms.DataGridView();
		this.dataGridViewTextBoxColumn30 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn31 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn32 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn33 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Hdgv5 = new System.Windows.Forms.DataGridView();
		this.dataGridViewTextBoxColumn26 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn27 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn28 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn29 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Hdgv4 = new System.Windows.Forms.DataGridView();
		this.dataGridViewTextBoxColumn22 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn23 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn24 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn25 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Hdgv3 = new System.Windows.Forms.DataGridView();
		this.dataGridViewTextBoxColumn18 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn19 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn20 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn21 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Hdgv2 = new System.Windows.Forms.DataGridView();
		this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn16 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn17 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.button27 = new System.Windows.Forms.Button();
		this.button26 = new System.Windows.Forms.Button();
		this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
		this.button24 = new System.Windows.Forms.Button();
		this.Hdgv1 = new System.Windows.Forms.DataGridView();
		this.Column83 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column84 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column85 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column86 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.contextMenuStrip8 = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.龙虎榜ToolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
		this.label10 = new System.Windows.Forms.Label();
		this.label9 = new System.Windows.Forms.Label();
		this.label8 = new System.Windows.Forms.Label();
		this.label7 = new System.Windows.Forms.Label();
		this.label6 = new System.Windows.Forms.Label();
		this.button28 = new System.Windows.Forms.Button();
		this.button29 = new System.Windows.Forms.Button();
		this.timer2 = new System.Windows.Forms.Timer(this.components);
		this.lbl5 = new System.Windows.Forms.Label();
		this.timer3 = new System.Windows.Forms.Timer(this.components);
		this.contextMenuStrip1.SuspendLayout();
		this.contextMenuStrip2.SuspendLayout();
		this.statusStrip1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dti1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.dgv1).BeginInit();
		this.tabPage9.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgv9).BeginInit();
		this.contextMenuStrip7.SuspendLayout();
		this.panel11.SuspendLayout();
		this.tabPage8.SuspendLayout();
		this.panel9.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.chart1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.dGVX2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.dGVX1).BeginInit();
		this.tabPage7.SuspendLayout();
		((System.Windows.Forms.Control)this.panelEx1).SuspendLayout();
		this.tabPage6.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.splitContainer6).BeginInit();
		this.splitContainer6.Panel1.SuspendLayout();
		this.splitContainer6.Panel2.SuspendLayout();
		this.splitContainer6.SuspendLayout();
		this.panel7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgv8).BeginInit();
		this.contextMenuStrip4.SuspendLayout();
		this.tabPage5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.splitContainer5).BeginInit();
		this.splitContainer5.Panel1.SuspendLayout();
		this.splitContainer5.Panel2.SuspendLayout();
		this.splitContainer5.SuspendLayout();
		this.panel6.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgv7).BeginInit();
		this.contextMenuStrip6.SuspendLayout();
		this.tabPage4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.splitContainer4).BeginInit();
		this.splitContainer4.Panel1.SuspendLayout();
		this.splitContainer4.Panel2.SuspendLayout();
		this.splitContainer4.SuspendLayout();
		this.panel8.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgv6).BeginInit();
		this.contextMenuStrip5.SuspendLayout();
		this.tabPage3.SuspendLayout();
		this.panel3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgv5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.dgv4).BeginInit();
		this.tabPage2.SuspendLayout();
		this.panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.splitContainer3).BeginInit();
		this.splitContainer3.Panel1.SuspendLayout();
		this.splitContainer3.Panel2.SuspendLayout();
		this.splitContainer3.SuspendLayout();
		this.panel5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgv3).BeginInit();
		this.contextMenuStrip3.SuspendLayout();
		this.tabPage1.SuspendLayout();
		this.panel1.SuspendLayout();
		this.panel10.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
		this.splitContainer1.Panel1.SuspendLayout();
		this.splitContainer1.Panel2.SuspendLayout();
		this.splitContainer1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.splitContainer2).BeginInit();
		this.splitContainer2.Panel1.SuspendLayout();
		this.splitContainer2.Panel2.SuspendLayout();
		this.splitContainer2.SuspendLayout();
		this.panel4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgv2).BeginInit();
		this.tabControl1.SuspendLayout();
		this.tabPage_0.SuspendLayout();
		((System.Windows.Forms.Control)this.groupPanel1).SuspendLayout();
		((System.Windows.Forms.Control)this.panelEx2).SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dataGridView2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
		((System.Windows.Forms.Control)this.panelEx3).SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dateTimeInput2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.dateTimeInput1).BeginInit();
		this.tabPage_1.SuspendLayout();
		this.toolStrip1.SuspendLayout();
		this.tabPage_2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.splitContainer7).BeginInit();
		this.splitContainer7.Panel1.SuspendLayout();
		this.splitContainer7.Panel2.SuspendLayout();
		this.splitContainer7.SuspendLayout();
		this.tabPage_3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.splitContainer8).BeginInit();
		this.splitContainer8.Panel1.SuspendLayout();
		this.splitContainer8.Panel2.SuspendLayout();
		this.splitContainer8.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.splitContainer9).BeginInit();
		this.splitContainer9.Panel1.SuspendLayout();
		this.splitContainer9.Panel2.SuspendLayout();
		this.splitContainer9.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgv11).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.dgv12).BeginInit();
		this.tabPage_4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.Hdgv6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Hdgv5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Hdgv4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Hdgv3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Hdgv2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Hdgv1).BeginInit();
		this.contextMenuStrip8.SuspendLayout();
		base.SuspendLayout();
		this.lbl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lbl1.BackColor = System.Drawing.Color.Transparent;
		this.lbl1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.lbl1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.lbl1.Location = new System.Drawing.Point(3, 1);
		this.lbl1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.lbl1.Name = "lbl1";
		this.lbl1.Size = new System.Drawing.Size(1145, 40);
		this.lbl1.TabIndex = 2;
		this.lbl1.Click += new System.EventHandler(lbl1_Click);
		this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.进股吧ToolStripMenuItem, this.同花顺F10ToolStripMenuItem, this.龙虎榜ToolStripMenuItem });
		this.contextMenuStrip1.Name = "contextMenuStrip1";
		this.contextMenuStrip1.Size = new System.Drawing.Size(133, 70);
		this.进股吧ToolStripMenuItem.Name = "进股吧ToolStripMenuItem";
		this.进股吧ToolStripMenuItem.Size = new System.Drawing.Size(132, 22);
		this.进股吧ToolStripMenuItem.Text = "东财股吧";
		this.进股吧ToolStripMenuItem.Click += new System.EventHandler(进股吧ToolStripMenuItem_Click);
		this.同花顺F10ToolStripMenuItem.Name = "同花顺F10ToolStripMenuItem";
		this.同花顺F10ToolStripMenuItem.Size = new System.Drawing.Size(132, 22);
		this.同花顺F10ToolStripMenuItem.Text = "同花顺F10";
		this.同花顺F10ToolStripMenuItem.Click += new System.EventHandler(同花顺F10ToolStripMenuItem_Click);
		this.龙虎榜ToolStripMenuItem.Name = "龙虎榜ToolStripMenuItem";
		this.龙虎榜ToolStripMenuItem.Size = new System.Drawing.Size(132, 22);
		this.龙虎榜ToolStripMenuItem.Text = "龙虎榜";
		this.龙虎榜ToolStripMenuItem.Click += new System.EventHandler(龙虎榜ToolStripMenuItem_Click);
		this.contextMenuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.设置字体红色ToolStripMenuItem, this.设置字体ToolStripMenuItem });
		this.contextMenuStrip2.Name = "contextMenuStrip2";
		this.contextMenuStrip2.Size = new System.Drawing.Size(149, 48);
		this.设置字体红色ToolStripMenuItem.Name = "设置字体红色ToolStripMenuItem";
		this.设置字体红色ToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
		this.设置字体红色ToolStripMenuItem.Text = "设置字体";
		this.设置字体红色ToolStripMenuItem.Click += new System.EventHandler(设置字体红色ToolStripMenuItem_Click);
		this.设置字体ToolStripMenuItem.Name = "设置字体ToolStripMenuItem";
		this.设置字体ToolStripMenuItem.Size = new System.Drawing.Size(148, 22);
		this.设置字体ToolStripMenuItem.Text = "设置字体颜色";
		this.设置字体ToolStripMenuItem.Click += new System.EventHandler(设置字体ToolStripMenuItem_Click);
		this.checkBox4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.checkBox4.AutoSize = true;
		this.checkBox4.Location = new System.Drawing.Point(653, 14);
		this.checkBox4.Margin = new System.Windows.Forms.Padding(2);
		this.checkBox4.Name = "checkBox4";
		this.checkBox4.Size = new System.Drawing.Size(72, 16);
		this.checkBox4.TabIndex = 15;
		this.checkBox4.Text = "不看ST股";
		this.toolTip1.SetToolTip(this.checkBox4, "不想复盘ST股时，可勾选。");
		this.checkBox4.UseVisualStyleBackColor = true;
		this.checkBox4.CheckedChanged += new System.EventHandler(checkBox4_CheckedChanged);
		this.statusStrip1.AutoSize = false;
		this.statusStrip1.BackColor = System.Drawing.Color.Transparent;
		this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[9] { this.tsslbl1, this.tsslbl2, this.tsslbl7, this.tsslbl5, this.tsslbl4, this.tsslbl6, this.tsPrg1, this.toolStripStatusLabel1, this.toolStripStatusLabel2 });
		this.statusStrip1.Location = new System.Drawing.Point(0, 608);
		this.statusStrip1.Name = "statusStrip1";
		this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 10, 0);
		this.statusStrip1.Size = new System.Drawing.Size(1151, 28);
		this.statusStrip1.Stretch = false;
		this.statusStrip1.TabIndex = 4;
		this.statusStrip1.Text = "statusStrip1";
		this.tsslbl1.Name = "tsslbl1";
		this.tsslbl1.Size = new System.Drawing.Size(59, 23);
		this.tsslbl1.Text = "联动程序:";
		this.tsslbl2.Name = "tsslbl2";
		this.tsslbl2.Size = new System.Drawing.Size(0, 23);
		this.tsslbl7.AutoSize = false;
		this.tsslbl7.Name = "tsslbl7";
		this.tsslbl7.Size = new System.Drawing.Size(150, 23);
		this.tsslbl7.Text = "H:";
		this.tsslbl7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.tsslbl5.Name = "tsslbl5";
		this.tsslbl5.Size = new System.Drawing.Size(73, 23);
		this.tsslbl5.Text = "By:小心为炒";
		this.tsslbl4.AutoSize = false;
		this.tsslbl4.Name = "tsslbl4";
		this.tsslbl4.Size = new System.Drawing.Size(167, 23);
		this.tsslbl4.Text = " ";
		this.tsslbl6.Name = "tsslbl6";
		this.tsslbl6.Size = new System.Drawing.Size(172, 23);
		this.tsslbl6.Text = "\u3000  股市有风险，投资需谨慎！";
		this.tsPrg1.Name = "tsPrg1";
		this.tsPrg1.Size = new System.Drawing.Size(120, 22);
		this.toolStripStatusLabel1.IsLink = true;
		this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
		this.toolStripStatusLabel1.Size = new System.Drawing.Size(32, 23);
		this.toolStripStatusLabel1.Text = "联系";
		this.toolStripStatusLabel1.Click += new System.EventHandler(toolStripStatusLabel1_Click);
		this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
		this.toolStripStatusLabel2.Size = new System.Drawing.Size(118, 23);
		this.toolStripStatusLabel2.Text = "2026.12修复免费版-飞歌   ";
		this.btn3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btn3.BackColor = System.Drawing.Color.Transparent;
		this.btn3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btn3.Location = new System.Drawing.Point(976, 10);
		this.btn3.Margin = new System.Windows.Forms.Padding(2);
		this.btn3.Name = "btn3";
		this.btn3.Size = new System.Drawing.Size(79, 22);
		this.btn3.TabIndex = 6;
		this.btn3.Text = "关于 设置";
		this.toolTip1.SetToolTip(this.btn3, "联动设置。");
		this.btn3.UseVisualStyleBackColor = false;
		this.btn3.Click += new System.EventHandler(btn3_Click);
		this.btn4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btn4.BackColor = System.Drawing.Color.Transparent;
		this.btn4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btn4.Location = new System.Drawing.Point(1058, 10);
		this.btn4.Margin = new System.Windows.Forms.Padding(2);
		this.btn4.Name = "btn4";
		this.btn4.Size = new System.Drawing.Size(79, 22);
		this.btn4.TabIndex = 7;
		this.btn4.Text = "退出";
		this.btn4.UseVisualStyleBackColor = false;
		this.btn4.Click += new System.EventHandler(btn4_Click);
		this.lbl2.AutoSize = true;
		this.lbl2.BackColor = System.Drawing.Color.Transparent;
		this.lbl2.Location = new System.Drawing.Point(20, 15);
		this.lbl2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.lbl2.Name = "lbl2";
		this.lbl2.Size = new System.Drawing.Size(83, 12);
		this.lbl2.TabIndex = 9;
		this.lbl2.Text = "上涨 ：下跌：";
		this.lbl3.AutoSize = true;
		this.lbl3.BackColor = System.Drawing.Color.Transparent;
		this.lbl3.Location = new System.Drawing.Point(154, 15);
		this.lbl3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.lbl3.Name = "lbl3";
		this.lbl3.Size = new System.Drawing.Size(89, 12);
		this.lbl3.TabIndex = 10;
		this.lbl3.Text = "涨停：  跌停：";
		this.lbl3.Visible = false;
		this.lbl4.AutoSize = true;
		this.lbl4.BackColor = System.Drawing.Color.Transparent;
		this.lbl4.Location = new System.Drawing.Point(278, 15);
		this.lbl4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.lbl4.Name = "lbl4";
		this.lbl4.Size = new System.Drawing.Size(41, 12);
		this.lbl4.TabIndex = 11;
		this.lbl4.Text = "炸板：";
		this.lbl4.Visible = false;
		this.btn5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btn5.BackColor = System.Drawing.Color.Transparent;
		this.btn5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btn5.Location = new System.Drawing.Point(894, 10);
		this.btn5.Margin = new System.Windows.Forms.Padding(2);
		this.btn5.Name = "btn5";
		this.btn5.Size = new System.Drawing.Size(79, 22);
		this.btn5.TabIndex = 12;
		this.btn5.Text = "刷新设置";
		this.toolTip1.SetToolTip(this.btn5, "刷新设置，使刚设置的参数立即生效。");
		this.btn5.UseVisualStyleBackColor = false;
		this.btn5.Click += new System.EventHandler(btn5_Click);
		((System.Windows.Forms.Control)this.dti1).Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.dti1.BackgroundStyle.Class = "DateTimeInputBackground";
		this.dti1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		this.dti1.ButtonDropDown.Shortcut = DevComponents.DotNetBar.eShortcut.AltDown;
		this.dti1.ButtonDropDown.Visible = true;
		this.dti1.IsPopupCalendarOpen = false;
		((System.Windows.Forms.Control)this.dti1).Location = new System.Drawing.Point(757, 11);
		((System.Windows.Forms.Control)this.dti1).Margin = new System.Windows.Forms.Padding(2);
		this.dti1.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		this.dti1.MonthCalendar.CalendarDimensions = new System.Drawing.Size(1, 1);
		this.dti1.MonthCalendar.Colors.Weekend.BackColor = System.Drawing.Color.WhiteSmoke;
		this.dti1.MonthCalendar.Colors.Weekend.TextColor = System.Drawing.SystemColors.ControlDark;
		this.dti1.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2;
		this.dti1.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90;
		this.dti1.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground;
		this.dti1.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
		this.dti1.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder;
		this.dti1.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1;
		this.dti1.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		this.dti1.MonthCalendar.DisplayMonth = new System.DateTime(2021, 4, 1, 0, 0, 0, 0);
		this.dti1.MonthCalendar.FirstDayOfWeek = System.DayOfWeek.Monday;
		this.dti1.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
		this.dti1.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90;
		this.dti1.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
		this.dti1.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		this.dti1.MonthCalendar.TodayButtonVisible = true;
		this.dti1.MonthCalendar.WeekendDaysSelectable = false;
		this.dti1.MonthCalendar.PaintLabel += new DevComponents.Editors.DateTimeAdv.DayPaintEventHandler(dti1_MonthCalendar_PaintLabel);
		((System.Windows.Forms.Control)this.dti1).Name = "dti1";
		((System.Windows.Forms.Control)this.dti1).Size = new System.Drawing.Size(105, 21);
		this.dti1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.dti1).TabIndex = 13;
		this.dti1.ValueChanged += new System.EventHandler(dti1_ValueChanged);
		this.dti1.LocalizeString += new DevComponents.DotNetBar.DotNetBarManager.LocalizeStringEventHandler(dti1_LocalizeString);
		((System.Windows.Forms.Control)this.dti1).Click += new System.EventHandler(dti1_Click);
		this.styleManager1.ManagerStyle = DevComponents.DotNetBar.eStyle.Office2010Blue;
		this.styleManager1.MetroColorParameters = new DevComponents.DotNetBar.Metro.ColorTables.MetroColorGeneratorParameters(System.Drawing.Color.FromArgb(255, 255, 255), System.Drawing.Color.FromArgb(1, 115, 199));
		this.timer1.Tick += new System.EventHandler(timer1_Tick);
		this.button4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button4.Location = new System.Drawing.Point(979, 12);
		this.button4.Margin = new System.Windows.Forms.Padding(2);
		this.button4.Name = "button4";
		this.button4.Size = new System.Drawing.Size(114, 22);
		this.button4.TabIndex = 18;
		this.button4.Text = "导出代码";
		this.toolTip1.SetToolTip(this.button4, "导出股票代码和名称，方便导入其它股票软件分析。");
		this.button4.UseVisualStyleBackColor = true;
		this.button4.Click += new System.EventHandler(button4_Click);
		this.pictureBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.pictureBox1.Location = new System.Drawing.Point(1071, 39);
		this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
		this.pictureBox1.Name = "pictureBox1";
		this.pictureBox1.Size = new System.Drawing.Size(22, 24);
		this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.pictureBox1.TabIndex = 28;
		this.pictureBox1.TabStop = false;
		this.toolTip1.SetToolTip(this.pictureBox1, "输入代码或者拼音简码，可以查找表格中的股票。");
		this.pictureBox1.Click += new System.EventHandler(pictureBox1_Click);
		((System.Windows.Forms.Control)this.textBoxX_0).Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.textBoxX_0.Border.Class = "TextBoxBorder";
		this.textBoxX_0.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.textBoxX_0).Location = new System.Drawing.Point(979, 40);
		((System.Windows.Forms.Control)this.textBoxX_0).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)this.textBoxX_0).Name = "textBoxX1";
		this.textBoxX_0.PreventEnterBeep = true;
		((System.Windows.Forms.Control)this.textBoxX_0).Size = new System.Drawing.Size(92, 21);
		((System.Windows.Forms.Control)this.textBoxX_0).TabIndex = 27;
		((System.Windows.Forms.Control)this.textBoxX_0).Text = "查找";
		((System.Windows.Forms.TextBox)this.textBoxX_0).TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.toolTip1.SetToolTip(this.textBoxX_0, "输入代码或者拼音简码，可以查找表格中的股票。");
		((System.Windows.Forms.TextBoxBase)this.textBoxX_0).Click += new System.EventHandler(textBoxX1_Click);
		((System.Windows.Forms.Control)this.textBoxX_0).KeyDown += new System.Windows.Forms.KeyEventHandler(textBoxX1_KeyDown);
		this.dgv1.AllowUserToAddRows = false;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		this.dgv1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
		this.dgv1.BackgroundColor = System.Drawing.SystemColors.Control;
		this.dgv1.BorderStyle = System.Windows.Forms.BorderStyle.None;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.dgv1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this.dgv1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgv1.Columns.AddRange(this.Column1, this.Column2, this.Column3, this.Column4, this.Column6, this.Column29, this.Column7, this.Column8, this.Column9, this.Column10, this.Column11, this.Column12, this.Column13, this.Column14, this.Column5, this.Column15);
		this.dgv1.ContextMenuStrip = this.contextMenuStrip1;
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.DeepPink;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgv1.DefaultCellStyle = dataGridViewCellStyle3;
		this.dgv1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.dgv1.EnableHeadersVisualStyles = false;
		this.dgv1.Location = new System.Drawing.Point(0, 0);
		this.dgv1.Margin = new System.Windows.Forms.Padding(2);
		this.dgv1.Name = "dgv1";
		this.dgv1.ReadOnly = true;
		this.dgv1.RowTemplate.Height = 27;
		this.dgv1.Size = new System.Drawing.Size(915, 397);
		this.dgv1.TabIndex = 0;
		this.toolTip1.SetToolTip(this.dgv1, "右键显示弹出菜单。");
		this.dgv1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv1_CellClick);
		this.dgv1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv1_CellDoubleClick);
		this.dgv1.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(dgv1_CellMouseDown);
		this.dgv1.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dgv1_CellMouseEnter);
		this.dgv1.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dgv1_CellMouseLeave);
		this.dgv1.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(dgv1_RowPostPaint);
		this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column1.DefaultCellStyle = dataGridViewCellStyle4;
		this.Column1.HeaderText = "股票代码";
		this.Column1.Name = "Column1";
		this.Column1.ReadOnly = true;
		this.Column1.Width = 78;
		this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("宋体", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.Column2.DefaultCellStyle = dataGridViewCellStyle5;
		this.Column2.HeaderText = "股票名称";
		this.Column2.Name = "Column2";
		this.Column2.ReadOnly = true;
		this.Column2.Width = 78;
		this.Column3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column3.DefaultCellStyle = dataGridViewCellStyle6;
		this.Column3.HeaderText = "连板";
		this.Column3.Name = "Column3";
		this.Column3.ReadOnly = true;
		this.Column3.Width = 40;
		this.Column4.HeaderText = "涨停原因";
		this.Column4.Name = "Column4";
		this.Column4.ReadOnly = true;
		this.Column6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle7.Format = "N2";
		dataGridViewCellStyle7.NullValue = null;
		this.Column6.DefaultCellStyle = dataGridViewCellStyle7;
		this.Column6.HeaderText = "涨停价";
		this.Column6.Name = "Column6";
		this.Column6.ReadOnly = true;
		this.Column6.Width = 60;
		this.Column29.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle8.Format = "N2";
		dataGridViewCellStyle8.NullValue = null;
		this.Column29.DefaultCellStyle = dataGridViewCellStyle8;
		this.Column29.HeaderText = "涨幅%";
		this.Column29.Name = "Column29";
		this.Column29.ReadOnly = true;
		this.Column29.Width = 60;
		this.Column7.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle9.Format = "N2";
		dataGridViewCellStyle9.NullValue = null;
		this.Column7.DefaultCellStyle = dataGridViewCellStyle9;
		this.Column7.HeaderText = "封单比%";
		this.Column7.Name = "Column7";
		this.Column7.ReadOnly = true;
		this.Column7.Width = 60;
		this.Column8.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle10.Format = "N2";
		dataGridViewCellStyle10.NullValue = null;
		this.Column8.DefaultCellStyle = dataGridViewCellStyle10;
		this.Column8.HeaderText = "换手率%";
		this.Column8.Name = "Column8";
		this.Column8.ReadOnly = true;
		this.Column8.Width = 60;
		this.Column9.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle11.Format = "N2";
		dataGridViewCellStyle11.NullValue = null;
		this.Column9.DefaultCellStyle = dataGridViewCellStyle11;
		this.Column9.HeaderText = "流通值";
		this.Column9.Name = "Column9";
		this.Column9.ReadOnly = true;
		this.Column9.Width = 66;
		this.Column10.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle12.Format = "N2";
		dataGridViewCellStyle12.NullValue = null;
		this.Column10.DefaultCellStyle = dataGridViewCellStyle12;
		this.Column10.HeaderText = "总市值";
		this.Column10.Name = "Column10";
		this.Column10.ReadOnly = true;
		this.Column10.Width = 66;
		this.Column11.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle13.Format = "T";
		dataGridViewCellStyle13.NullValue = null;
		this.Column11.DefaultCellStyle = dataGridViewCellStyle13;
		this.Column11.HeaderText = "首封";
		this.Column11.Name = "Column11";
		this.Column11.ReadOnly = true;
		this.Column11.Width = 54;
		this.Column12.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle14.Format = "T";
		dataGridViewCellStyle14.NullValue = null;
		this.Column12.DefaultCellStyle = dataGridViewCellStyle14;
		this.Column12.HeaderText = "封住";
		this.Column12.Name = "Column12";
		this.Column12.ReadOnly = true;
		this.Column12.Width = 54;
		this.Column13.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column13.DefaultCellStyle = dataGridViewCellStyle15;
		this.Column13.HeaderText = "开板";
		this.Column13.Name = "Column13";
		this.Column13.ReadOnly = true;
		this.Column13.Width = 54;
		this.Column14.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		this.Column14.HeaderText = "几天几板";
		this.Column14.Name = "Column14";
		this.Column14.ReadOnly = true;
		this.Column14.Width = 78;
		this.Column5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		this.Column5.HeaderText = "涨停分析";
		this.Column5.Name = "Column5";
		this.Column5.ReadOnly = true;
		this.Column5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column5.Width = 59;
		this.Column15.HeaderText = "热点分析";
		this.Column15.Name = "Column15";
		this.Column15.ReadOnly = true;
		this.Column15.Width = 5;
		this.btn2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btn2.BackColor = System.Drawing.Color.LightCyan;
		this.btn2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btn2.Location = new System.Drawing.Point(1035, 6);
		this.btn2.Margin = new System.Windows.Forms.Padding(2);
		this.btn2.Name = "btn2";
		this.btn2.Size = new System.Drawing.Size(79, 22);
		this.btn2.TabIndex = 5;
		this.btn2.Text = " 导出Excel";
		this.toolTip1.SetToolTip(this.btn2, "导出EXCEL保存到软件目录下。");
		this.btn2.UseVisualStyleBackColor = false;
		this.btn2.Click += new System.EventHandler(btn2_Click);
		this.btn1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btn1.BackColor = System.Drawing.Color.Red;
		this.btn1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btn1.ForeColor = System.Drawing.SystemColors.Window;
		this.btn1.Location = new System.Drawing.Point(864, 7);
		this.btn1.Margin = new System.Windows.Forms.Padding(2);
		this.btn1.Name = "btn1";
		this.btn1.Size = new System.Drawing.Size(81, 24);
		this.btn1.TabIndex = 1;
		this.btn1.Text = "复盘";
		this.toolTip1.SetToolTip(this.btn1, "获取复盘数据。");
		this.btn1.UseVisualStyleBackColor = false;
		this.btn1.Click += new System.EventHandler(button1_Click);
		this.button3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button3.Location = new System.Drawing.Point(952, 34);
		this.button3.Margin = new System.Windows.Forms.Padding(2);
		this.button3.Name = "button3";
		this.button3.Size = new System.Drawing.Size(79, 22);
		this.button3.TabIndex = 17;
		this.button3.Text = "KPL复盘图";
		this.toolTip1.SetToolTip(this.button3, "开盘啦复盘统计图");
		this.button3.UseVisualStyleBackColor = true;
		this.button3.Click += new System.EventHandler(button3_Click_1);
		this.button8.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button8.Location = new System.Drawing.Point(408, 6);
		this.button8.Margin = new System.Windows.Forms.Padding(2);
		this.button8.Name = "button8";
		this.button8.Size = new System.Drawing.Size(86, 22);
		this.button8.TabIndex = 21;
		this.button8.Text = "标记龙虎榜";
		this.toolTip1.SetToolTip(this.button8, "将当天上榜的票在涨停原因后标记一个“龙”");
		this.button8.UseVisualStyleBackColor = true;
		this.button8.Click += new System.EventHandler(button8_Click);
		this.checkBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.checkBox2.AutoSize = true;
		this.checkBox2.Location = new System.Drawing.Point(777, 10);
		this.checkBox2.Margin = new System.Windows.Forms.Padding(2);
		this.checkBox2.Name = "checkBox2";
		this.checkBox2.Size = new System.Drawing.Size(72, 16);
		this.checkBox2.TabIndex = 15;
		this.checkBox2.Text = "过滤首板";
		this.toolTip1.SetToolTip(this.checkBox2, "去掉勾数据复原。");
		this.checkBox2.UseVisualStyleBackColor = true;
		this.checkBox2.CheckedChanged += new System.EventHandler(checkBox2_CheckedChanged);
		this.button12.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.button12.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button12.Location = new System.Drawing.Point(409, 33);
		this.button12.Margin = new System.Windows.Forms.Padding(2);
		this.button12.Name = "button12";
		this.button12.Size = new System.Drawing.Size(86, 22);
		this.button12.TabIndex = 24;
		this.button12.Text = "涨停时间段";
		this.toolTip1.SetToolTip(this.button12, "涨停时间的统计，可分析哪个时间段上板多少。先点一下“首封”排序好看些。");
		this.button12.UseVisualStyleBackColor = true;
		this.button12.Click += new System.EventHandler(button12_Click);
		this.checkBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.checkBox3.AutoSize = true;
		this.checkBox3.Location = new System.Drawing.Point(777, 34);
		this.checkBox3.Margin = new System.Windows.Forms.Padding(2);
		this.checkBox3.Name = "checkBox3";
		this.checkBox3.Size = new System.Drawing.Size(72, 16);
		this.checkBox3.TabIndex = 15;
		this.checkBox3.Text = "只留首板";
		this.toolTip1.SetToolTip(this.checkBox3, "去掉勾数据复原。");
		this.checkBox3.UseVisualStyleBackColor = true;
		this.checkBox3.CheckedChanged += new System.EventHandler(checkBox3_CheckedChanged);
		this.checkBox5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.checkBox5.AutoSize = true;
		this.checkBox5.Location = new System.Drawing.Point(518, 11);
		this.checkBox5.Margin = new System.Windows.Forms.Padding(2);
		this.checkBox5.Name = "checkBox5";
		this.checkBox5.Size = new System.Drawing.Size(72, 16);
		this.checkBox5.TabIndex = 29;
		this.checkBox5.Text = "自动刷新";
		this.toolTip1.SetToolTip(this.checkBox5, "按设置的时间，自动获取网上数据。可选按连板的高度排序，或者按刚上板的排第一位。");
		this.checkBox5.UseVisualStyleBackColor = true;
		this.checkBox5.CheckedChanged += new System.EventHandler(checkBox5_CheckedChanged);
		this.checkBox6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.checkBox6.AutoSize = true;
		this.checkBox6.Location = new System.Drawing.Point(698, 34);
		this.checkBox6.Margin = new System.Windows.Forms.Padding(2);
		this.checkBox6.Name = "checkBox6";
		this.checkBox6.Size = new System.Drawing.Size(72, 16);
		this.checkBox6.TabIndex = 33;
		this.checkBox6.Text = "只看20CM";
		this.toolTip1.SetToolTip(this.checkBox6, "去掉勾数据复原。");
		this.checkBox6.UseVisualStyleBackColor = true;
		this.checkBox6.CheckedChanged += new System.EventHandler(checkBox6_CheckedChanged);
		this.textBox1.AllowDrop = true;
		this.textBox1.Location = new System.Drawing.Point(6, 6);
		this.textBox1.Margin = new System.Windows.Forms.Padding(2);
		this.textBox1.Name = "textBox1";
		this.textBox1.Size = new System.Drawing.Size(195, 21);
		this.textBox1.TabIndex = 34;
		this.toolTip1.SetToolTip(this.textBox1, "将桌面通达信快捷图标拖入");
		this.textBox1.Click += new System.EventHandler(textBox1_Click);
		this.textBox1.DragDrop += new System.Windows.Forms.DragEventHandler(textBox1_DragDrop);
		this.textBox1.DragEnter += new System.Windows.Forms.DragEventHandler(textBox1_DragEnter);
		this.button16.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button16.Location = new System.Drawing.Point(205, 6);
		this.button16.Margin = new System.Windows.Forms.Padding(2);
		this.button16.Name = "button16";
		this.button16.Size = new System.Drawing.Size(94, 22);
		this.button16.TabIndex = 36;
		this.button16.Text = "设置标记";
		this.toolTip1.SetToolTip(this.button16, "将涨停原因标记到通达信程序的股票名称后面。");
		this.button16.UseVisualStyleBackColor = true;
		this.button16.Click += new System.EventHandler(button16_Click);
		this.button17.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button17.Location = new System.Drawing.Point(310, 7);
		this.button17.Margin = new System.Windows.Forms.Padding(2);
		this.button17.Name = "button17";
		this.button17.Size = new System.Drawing.Size(94, 22);
		this.button17.TabIndex = 38;
		this.button17.Text = "导出标记";
		this.toolTip1.SetToolTip(this.button17, "将涨停原因导出为通达信外部数据格式，方便导入到K线图中。");
		this.button17.UseVisualStyleBackColor = true;
		this.button17.Click += new System.EventHandler(button17_Click);
		this.button23.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button23.Location = new System.Drawing.Point(205, 34);
		this.button23.Margin = new System.Windows.Forms.Padding(2);
		this.button23.Name = "button23";
		this.button23.Size = new System.Drawing.Size(94, 22);
		this.button23.TabIndex = 41;
		this.button23.Text = "查找其它股票";
		this.toolTip1.SetToolTip(this.button23, "查看当天没上板的股票。");
		this.button23.UseVisualStyleBackColor = true;
		this.button23.Click += new System.EventHandler(button23_Click);
		this.labelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.labelX1).Location = new System.Drawing.Point(359, 2);
		((System.Windows.Forms.Control)this.labelX1).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)this.labelX1).Name = "labelX1";
		((System.Windows.Forms.Control)this.labelX1).Size = new System.Drawing.Size(289, 36);
		((System.Windows.Forms.Control)this.labelX1).TabIndex = 16;
		this.tabPage9.Controls.Add(this.button30);
		this.tabPage9.Controls.Add(this.textBox3);
		this.tabPage9.Controls.Add(this.label13);
		this.tabPage9.Controls.Add(this.label12);
		this.tabPage9.Controls.Add(this.label11);
		this.tabPage9.Controls.Add(this.richTextBoxEx3);
		this.tabPage9.Controls.Add(this.dgv9);
		this.tabPage9.Controls.Add(this.buttonX7);
		this.tabPage9.Controls.Add(this.panel11);
		this.tabPage9.Controls.Add(this.buttonX6);
		this.tabPage9.Location = new System.Drawing.Point(4, 32);
		this.tabPage9.Margin = new System.Windows.Forms.Padding(2);
		this.tabPage9.Name = "tabPage9";
		this.tabPage9.Padding = new System.Windows.Forms.Padding(2);
		this.tabPage9.Size = new System.Drawing.Size(1143, 529);
		this.tabPage9.TabIndex = 8;
		this.tabPage9.Text = "游资动向";
		this.tabPage9.UseVisualStyleBackColor = true;
		this.button30.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button30.Location = new System.Drawing.Point(1053, 11);
		this.button30.Name = "button30";
		this.button30.Size = new System.Drawing.Size(75, 23);
		this.button30.TabIndex = 11;
		this.button30.Text = "查找";
		this.button30.UseVisualStyleBackColor = true;
		this.button30.Click += new System.EventHandler(button30_Click);
		this.textBox3.Location = new System.Drawing.Point(947, 11);
		this.textBox3.Name = "textBox3";
		this.textBox3.Size = new System.Drawing.Size(100, 21);
		this.textBox3.TabIndex = 10;
		this.textBox3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.textBox3.Click += new System.EventHandler(textBox3_Click);
		this.textBox3.TextChanged += new System.EventHandler(textBox3_TextChanged);
		this.textBox3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(textBox3_KeyPress);
		this.label13.AutoSize = true;
		this.label13.Font = new System.Drawing.Font("新宋体", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.label13.Location = new System.Drawing.Point(9, 11);
		this.label13.Name = "label13";
		this.label13.Size = new System.Drawing.Size(234, 14);
		this.label13.TabIndex = 9;
		this.label13.Text = "当天数据16：30出龙虎榜才有数据";
		this.label12.AutoSize = true;
		this.label12.Font = new System.Drawing.Font("微软雅黑", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.label12.ForeColor = System.Drawing.Color.Red;
		this.label12.Location = new System.Drawing.Point(250, 6);
		this.label12.Name = "label12";
		this.label12.Size = new System.Drawing.Size(90, 22);
		this.label12.TabIndex = 8;
		this.label12.Text = "游资合力：";
		this.label11.Font = new System.Drawing.Font("微软雅黑", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.label11.ForeColor = System.Drawing.Color.Red;
		this.label11.Location = new System.Drawing.Point(346, 7);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(495, 23);
		this.label11.TabIndex = 7;
		this.richTextBoxEx3.BackgroundStyle.Class = "RichTextBoxBorder";
		this.richTextBoxEx3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.richTextBoxEx3).Font = new System.Drawing.Font("微软雅黑", 10.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		((System.Windows.Forms.Control)this.richTextBoxEx3).Location = new System.Drawing.Point(7, 362);
		((System.Windows.Forms.Control)this.richTextBoxEx3).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)this.richTextBoxEx3).Name = "richTextBoxEx3";
		this.richTextBoxEx3.Rtf = resources.GetString("richTextBoxEx3.Rtf");
		((System.Windows.Forms.Control)this.richTextBoxEx3).Size = new System.Drawing.Size(584, 155);
		((System.Windows.Forms.Control)this.richTextBoxEx3).TabIndex = 6;
		this.dgv9.AllowUserToAddRows = false;
		this.dgv9.AllowUserToDeleteRows = false;
		dataGridViewCellStyle16.BackColor = System.Drawing.SystemColors.Control;
		this.dgv9.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle16;
		this.dgv9.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.dgv9.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
		this.dgv9.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
		this.dgv9.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.dgv9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgv9.ColumnHeadersVisible = false;
		this.dgv9.Columns.AddRange(this.Column58, this.Column59, this.Column60, this.Column61, this.Column62);
		this.dgv9.ContextMenuStrip = this.contextMenuStrip7;
		dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle17.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle17.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle17.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle17.SelectionBackColor = System.Drawing.Color.DeepPink;
		dataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.dgv9.DefaultCellStyle = dataGridViewCellStyle17;
		this.dgv9.Location = new System.Drawing.Point(596, 39);
		this.dgv9.Margin = new System.Windows.Forms.Padding(2);
		this.dgv9.Name = "dgv9";
		this.dgv9.ReadOnly = true;
		this.dgv9.RowHeadersVisible = false;
		dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.dgv9.RowsDefaultCellStyle = dataGridViewCellStyle18;
		this.dgv9.RowTemplate.Height = 27;
		this.dgv9.Size = new System.Drawing.Size(532, 478);
		this.dgv9.TabIndex = 5;
		this.dgv9.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv9_CellClick);
		this.dgv9.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv9_CellDoubleClick);
		this.dgv9.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(dgv9_CellMouseDown);
		this.dgv9.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dgv9_CellMouseEnter);
		this.dgv9.MouseDown += new System.Windows.Forms.MouseEventHandler(dgv9_MouseDown);
		this.Column58.HeaderText = "Column58";
		this.Column58.Name = "Column58";
		this.Column58.ReadOnly = true;
		this.Column59.HeaderText = "Column59";
		this.Column59.Name = "Column59";
		this.Column59.ReadOnly = true;
		this.Column60.HeaderText = "Column60";
		this.Column60.Name = "Column60";
		this.Column60.ReadOnly = true;
		this.Column61.HeaderText = "Column61";
		this.Column61.Name = "Column61";
		this.Column61.ReadOnly = true;
		this.Column62.HeaderText = "Column62";
		this.Column62.Name = "Column62";
		this.Column62.ReadOnly = true;
		this.contextMenuStrip7.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.东财股吧ToolStripMenuItem4, this.龙虎榜ToolStripMenuItem3 });
		this.contextMenuStrip7.Name = "contextMenuStrip7";
		this.contextMenuStrip7.Size = new System.Drawing.Size(125, 48);
		this.东财股吧ToolStripMenuItem4.Name = "东财股吧ToolStripMenuItem4";
		this.东财股吧ToolStripMenuItem4.Size = new System.Drawing.Size(124, 22);
		this.东财股吧ToolStripMenuItem4.Text = "东财股吧";
		this.东财股吧ToolStripMenuItem4.Click += new System.EventHandler(东财股吧ToolStripMenuItem4_Click);
		this.龙虎榜ToolStripMenuItem3.Name = "龙虎榜ToolStripMenuItem3";
		this.龙虎榜ToolStripMenuItem3.Size = new System.Drawing.Size(124, 22);
		this.龙虎榜ToolStripMenuItem3.Text = "龙虎榜";
		this.龙虎榜ToolStripMenuItem3.Click += new System.EventHandler(龙虎榜ToolStripMenuItem3_Click);
		((System.Windows.Forms.Control)this.buttonX7).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.buttonX7.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
		((System.Windows.Forms.Control)this.buttonX7).Location = new System.Drawing.Point(846, 8);
		((System.Windows.Forms.Control)this.buttonX7).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)this.buttonX7).Name = "buttonX7";
		((System.Windows.Forms.Control)this.buttonX7).Size = new System.Drawing.Size(92, 27);
		this.buttonX7.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.buttonX7).TabIndex = 4;
		((System.Windows.Forms.Control)this.buttonX7).Text = "游资动向";
		((System.Windows.Forms.Control)this.buttonX7).Click += new System.EventHandler(buttonX7_Click);
		this.panel11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.panel11.Controls.Add(this.webBrowser8);
		this.panel11.Location = new System.Drawing.Point(6, 38);
		this.panel11.Margin = new System.Windows.Forms.Padding(2);
		this.panel11.Name = "panel11";
		this.panel11.Size = new System.Drawing.Size(586, 320);
		this.panel11.TabIndex = 2;
		this.webBrowser8.Dock = System.Windows.Forms.DockStyle.Fill;
		this.webBrowser8.Location = new System.Drawing.Point(0, 0);
		this.webBrowser8.Margin = new System.Windows.Forms.Padding(2);
		this.webBrowser8.MinimumSize = new System.Drawing.Size(15, 16);
		this.webBrowser8.Name = "webBrowser8";
		this.webBrowser8.ScriptErrorsSuppressed = true;
		this.webBrowser8.ScrollBarsEnabled = false;
		this.webBrowser8.Size = new System.Drawing.Size(584, 318);
		this.webBrowser8.TabIndex = 0;
		((System.Windows.Forms.Control)this.buttonX6).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.buttonX6.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
		((System.Windows.Forms.Control)this.buttonX6).Location = new System.Drawing.Point(19, 5);
		((System.Windows.Forms.Control)this.buttonX6).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)this.buttonX6).Name = "buttonX6";
		((System.Windows.Forms.Control)this.buttonX6).Size = new System.Drawing.Size(97, 27);
		this.buttonX6.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.buttonX6).TabIndex = 0;
		((System.Windows.Forms.Control)this.buttonX6).Text = "从EXCEL导入";
		((System.Windows.Forms.Control)this.buttonX6).Visible = false;
		((System.Windows.Forms.Control)this.buttonX6).Click += new System.EventHandler(buttonX6_Click);
		this.tabPage8.Controls.Add(this.buttonX_6);
		this.tabPage8.Controls.Add(this.checkBox7);
		this.tabPage8.Controls.Add(this.panel9);
		this.tabPage8.Controls.Add(this.chart1);
		this.tabPage8.Controls.Add(this.dGVX2);
		this.tabPage8.Controls.Add(this.buttonX4);
		this.tabPage8.Controls.Add(this.buttonX2);
		this.tabPage8.Controls.Add(this.dGVX1);
		this.tabPage8.Location = new System.Drawing.Point(4, 32);
		this.tabPage8.Margin = new System.Windows.Forms.Padding(2);
		this.tabPage8.Name = "tabPage8";
		this.tabPage8.Padding = new System.Windows.Forms.Padding(2);
		this.tabPage8.Size = new System.Drawing.Size(1143, 529);
		this.tabPage8.TabIndex = 7;
		this.tabPage8.Text = "同花情绪";
		this.tabPage8.UseVisualStyleBackColor = true;
		((System.Windows.Forms.Control)this.buttonX_6).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.buttonX_6.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
		((System.Windows.Forms.Control)this.buttonX_6).Location = new System.Drawing.Point(924, 92);
		((System.Windows.Forms.Control)this.buttonX_6).Name = "buttonX16";
		((System.Windows.Forms.Control)this.buttonX_6).Size = new System.Drawing.Size(101, 26);
		this.buttonX_6.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.buttonX_6).TabIndex = 7;
		((System.Windows.Forms.Control)this.buttonX_6).Text = "标记到通达信";
		((System.Windows.Forms.Control)this.buttonX_6).Click += new System.EventHandler(buttonX16_Click_1);
		this.checkBox7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.checkBox7.AutoSize = true;
		this.checkBox7.Location = new System.Drawing.Point(1054, 68);
		this.checkBox7.Margin = new System.Windows.Forms.Padding(2);
		this.checkBox7.Name = "checkBox7";
		this.checkBox7.Size = new System.Drawing.Size(72, 16);
		this.checkBox7.TabIndex = 6;
		this.checkBox7.Text = "只看20CM";
		this.checkBox7.UseVisualStyleBackColor = true;
		this.checkBox7.CheckedChanged += new System.EventHandler(checkBox7_CheckedChanged);
		this.panel9.Controls.Add(this.webBrowser7);
		this.panel9.Location = new System.Drawing.Point(370, 165);
		this.panel9.Margin = new System.Windows.Forms.Padding(2);
		this.panel9.Name = "panel9";
		this.panel9.Size = new System.Drawing.Size(585, 322);
		this.panel9.TabIndex = 4;
		this.webBrowser7.Dock = System.Windows.Forms.DockStyle.Fill;
		this.webBrowser7.Location = new System.Drawing.Point(0, 0);
		this.webBrowser7.Margin = new System.Windows.Forms.Padding(2);
		this.webBrowser7.MinimumSize = new System.Drawing.Size(15, 16);
		this.webBrowser7.Name = "webBrowser7";
		this.webBrowser7.ScriptErrorsSuppressed = true;
		this.webBrowser7.ScrollBarsEnabled = false;
		this.webBrowser7.Size = new System.Drawing.Size(585, 322);
		this.webBrowser7.TabIndex = 0;
		chartArea.AxisX.Interval = 1.0;
		chartArea.AxisX.IsLabelAutoFit = false;
		chartArea.AxisX.LabelStyle.Angle = -30;
		chartArea.AxisX.MajorGrid.Enabled = false;
		chartArea.AxisY.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.False;
		chartArea.AxisY.IsLabelAutoFit = false;
		chartArea.AxisY.LabelStyle.Enabled = false;
		chartArea.AxisY.MajorGrid.Enabled = false;
		chartArea.Name = "ChartArea1";
		this.chart1.ChartAreas.Add(chartArea);
		legend.Enabled = false;
		legend.Name = "Legend1";
		this.chart1.Legends.Add(legend);
		this.chart1.Location = new System.Drawing.Point(6, 5);
		this.chart1.Margin = new System.Windows.Forms.Padding(2);
		this.chart1.Name = "chart1";
		series.ChartArea = "ChartArea1";
		series.IsValueShownAsLabel = true;
		series.Legend = "Legend1";
		series.Name = "Series1";
		this.chart1.Series.Add(series);
		this.chart1.Size = new System.Drawing.Size(514, 114);
		this.chart1.TabIndex = 3;
		this.chart1.Text = "chart1";
		((System.Windows.Forms.DataGridView)this.dGVX2).AllowUserToAddRows = false;
		((System.Windows.Forms.DataGridView)this.dGVX2).AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
		((System.Windows.Forms.DataGridView)this.dGVX2).BorderStyle = System.Windows.Forms.BorderStyle.None;
		dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle19.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle19.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle19.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle19.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle19.SelectionForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle19.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		((System.Windows.Forms.DataGridView)this.dGVX2).ColumnHeadersDefaultCellStyle = dataGridViewCellStyle19;
		((System.Windows.Forms.DataGridView)this.dGVX2).ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle20.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle20.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle20.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle20.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle20.SelectionForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle20.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		((System.Windows.Forms.DataGridView)this.dGVX2).DefaultCellStyle = dataGridViewCellStyle20;
		((System.Windows.Forms.DataGridView)this.dGVX2).EnableHeadersVisualStyles = false;
		((System.Windows.Forms.DataGridView)this.dGVX2).GridColor = System.Drawing.Color.FromArgb(170, 170, 170);
		((System.Windows.Forms.Control)this.dGVX2).Location = new System.Drawing.Point(524, 11);
		((System.Windows.Forms.Control)this.dGVX2).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)this.dGVX2).Name = "dGVX2";
		((System.Windows.Forms.DataGridView)this.dGVX2).ReadOnly = true;
		dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle21.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle21.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle21.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle21.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle21.SelectionForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle21.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		((System.Windows.Forms.DataGridView)this.dGVX2).RowHeadersDefaultCellStyle = dataGridViewCellStyle21;
		((System.Windows.Forms.DataGridView)this.dGVX2).RowHeadersVisible = false;
		((System.Windows.Forms.DataGridView)this.dGVX2).RowTemplate.Height = 27;
		((System.Windows.Forms.DataGridView)this.dGVX2).ScrollBars = System.Windows.Forms.ScrollBars.None;
		((System.Windows.Forms.Control)this.dGVX2).Size = new System.Drawing.Size(514, 73);
		((System.Windows.Forms.Control)this.dGVX2).TabIndex = 1;
		((System.Windows.Forms.Control)this.buttonX4).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		((System.Windows.Forms.Control)this.buttonX4).Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.buttonX4.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
		((System.Windows.Forms.Control)this.buttonX4).Location = new System.Drawing.Point(1042, 92);
		((System.Windows.Forms.Control)this.buttonX4).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)this.buttonX4).Name = "buttonX4";
		((System.Windows.Forms.Control)this.buttonX4).Size = new System.Drawing.Size(87, 26);
		this.buttonX4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.buttonX4).TabIndex = 5;
		((System.Windows.Forms.Control)this.buttonX4).Text = "导出EXCEL";
		((System.Windows.Forms.Control)this.buttonX4).Click += new System.EventHandler(buttonX4_Click);
		((System.Windows.Forms.Control)this.buttonX2).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		((System.Windows.Forms.Control)this.buttonX2).Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.buttonX2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
		((System.Windows.Forms.Control)this.buttonX2).Location = new System.Drawing.Point(797, 92);
		((System.Windows.Forms.Control)this.buttonX2).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)this.buttonX2).Name = "buttonX2";
		((System.Windows.Forms.Control)this.buttonX2).Size = new System.Drawing.Size(110, 26);
		this.buttonX2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.buttonX2).TabIndex = 2;
		((System.Windows.Forms.Control)this.buttonX2).Text = "刷新同花情绪";
		((System.Windows.Forms.Control)this.buttonX2).Click += new System.EventHandler(buttonX2_Click);
		((System.Windows.Forms.DataGridView)this.dGVX1).AllowUserToAddRows = false;
		dataGridViewCellStyle22.BackColor = System.Drawing.SystemColors.Control;
		((System.Windows.Forms.DataGridView)this.dGVX1).AlternatingRowsDefaultCellStyle = dataGridViewCellStyle22;
		((System.Windows.Forms.Control)this.dGVX1).Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		((System.Windows.Forms.DataGridView)this.dGVX1).AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
		dataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle23.BackColor = System.Drawing.Color.MediumVioletRed;
		dataGridViewCellStyle23.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle23.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle23.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle23.SelectionForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle23.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		((System.Windows.Forms.DataGridView)this.dGVX1).ColumnHeadersDefaultCellStyle = dataGridViewCellStyle23;
		((System.Windows.Forms.DataGridView)this.dGVX1).ColumnHeadersHeight = 28;
		dataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle24.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle24.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle24.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle24.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle24.SelectionForeColor = System.Drawing.Color.FromArgb(30, 57, 91);
		dataGridViewCellStyle24.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		((System.Windows.Forms.DataGridView)this.dGVX1).DefaultCellStyle = dataGridViewCellStyle24;
		((System.Windows.Forms.DataGridView)this.dGVX1).EnableHeadersVisualStyles = false;
		((System.Windows.Forms.DataGridView)this.dGVX1).GridColor = System.Drawing.Color.FromArgb(170, 170, 170);
		((System.Windows.Forms.Control)this.dGVX1).Location = new System.Drawing.Point(6, 123);
		((System.Windows.Forms.Control)this.dGVX1).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)this.dGVX1).Name = "dGVX1";
		((System.Windows.Forms.DataGridView)this.dGVX1).ReadOnly = true;
		dataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle25.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle25.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle25.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle25.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle25.SelectionForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle25.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		((System.Windows.Forms.DataGridView)this.dGVX1).RowHeadersDefaultCellStyle = dataGridViewCellStyle25;
		((System.Windows.Forms.DataGridView)this.dGVX1).RowTemplate.Height = 27;
		((System.Windows.Forms.Control)this.dGVX1).Size = new System.Drawing.Size(1133, 402);
		((System.Windows.Forms.Control)this.dGVX1).TabIndex = 0;
		((System.Windows.Forms.DataGridView)this.dGVX1).CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dGVX1_CellClick);
		((System.Windows.Forms.DataGridView)this.dGVX1).CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dGVX1_CellDoubleClick);
		((System.Windows.Forms.DataGridView)this.dGVX1).CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dGVX1_CellMouseEnter);
		((System.Windows.Forms.DataGridView)this.dGVX1).CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dGVX1_CellMouseLeave);
		((System.Windows.Forms.DataGridView)this.dGVX1).RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(dGVX1_RowPostPaint);
		this.tabPage7.Controls.Add(this.buttonX5);
		this.tabPage7.Controls.Add(this.buttonX3);
		this.tabPage7.Controls.Add(this.richTextBoxEx2);
		this.tabPage7.Controls.Add(this.panelEx1);
		this.tabPage7.Controls.Add(this.buttonX1);
		this.tabPage7.Controls.Add(this.richTextBoxEx1);
		this.tabPage7.Controls.Add(this.sGC1);
		this.tabPage7.Location = new System.Drawing.Point(4, 32);
		this.tabPage7.Margin = new System.Windows.Forms.Padding(2);
		this.tabPage7.Name = "tabPage7";
		this.tabPage7.Padding = new System.Windows.Forms.Padding(2);
		this.tabPage7.Size = new System.Drawing.Size(1143, 529);
		this.tabPage7.TabIndex = 6;
		this.tabPage7.Text = "热点风口";
		this.tabPage7.UseVisualStyleBackColor = true;
		((System.Windows.Forms.Control)this.buttonX5).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		((System.Windows.Forms.Control)this.buttonX5).Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.buttonX5.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
		((System.Windows.Forms.Control)this.buttonX5).Location = new System.Drawing.Point(1016, 49);
		((System.Windows.Forms.Control)this.buttonX5).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)this.buttonX5).Name = "buttonX5";
		((System.Windows.Forms.Control)this.buttonX5).Size = new System.Drawing.Size(79, 26);
		this.buttonX5.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.buttonX5).TabIndex = 12;
		((System.Windows.Forms.Control)this.buttonX5).Text = "导出EXCEL";
		((System.Windows.Forms.Control)this.buttonX5).Click += new System.EventHandler(buttonX5_Click);
		((System.Windows.Forms.Control)this.buttonX3).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		((System.Windows.Forms.Control)this.buttonX3).Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.buttonX3.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
		((System.Windows.Forms.Control)this.buttonX3).Location = new System.Drawing.Point(1030, 472);
		((System.Windows.Forms.Control)this.buttonX3).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)this.buttonX3).Name = "buttonX3";
		((System.Windows.Forms.Control)this.buttonX3).Size = new System.Drawing.Size(83, 24);
		this.buttonX3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.buttonX3).TabIndex = 8;
		((System.Windows.Forms.Control)this.buttonX3).Text = "统计";
		((System.Windows.Forms.Control)this.buttonX3).Click += new System.EventHandler(buttonX3_Click);
		((System.Windows.Forms.Control)this.richTextBoxEx2).Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.richTextBoxEx2.BackgroundStyle.Class = "RichTextBoxBorder";
		this.richTextBoxEx2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.richTextBoxEx2).Location = new System.Drawing.Point(1012, 80);
		((System.Windows.Forms.Control)this.richTextBoxEx2).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)this.richTextBoxEx2).Name = "richTextBoxEx2";
		this.richTextBoxEx2.Rtf = resources.GetString("richTextBoxEx2.Rtf");
		((System.Windows.Forms.Control)this.richTextBoxEx2).Size = new System.Drawing.Size(122, 373);
		((System.Windows.Forms.Control)this.richTextBoxEx2).TabIndex = 7;
		this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
		this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.panelEx1).Controls.Add(this.webBrowser6);
		this.panelEx1.DisabledBackColor = System.Drawing.Color.Empty;
		((System.Windows.Forms.Control)this.panelEx1).Location = new System.Drawing.Point(327, 90);
		((System.Windows.Forms.Control)this.panelEx1).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)this.panelEx1).Name = "panelEx1";
		((System.Windows.Forms.Control)this.panelEx1).Size = new System.Drawing.Size(585, 322);
		this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
		this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
		this.panelEx1.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
		this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
		this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
		this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
		this.panelEx1.Style.GradientAngle = 90;
		((System.Windows.Forms.Control)this.panelEx1).TabIndex = 3;
		((System.Windows.Forms.Control)this.panelEx1).Text = "panelEx1";
		this.webBrowser6.Dock = System.Windows.Forms.DockStyle.Fill;
		this.webBrowser6.Location = new System.Drawing.Point(0, 0);
		this.webBrowser6.Margin = new System.Windows.Forms.Padding(2);
		this.webBrowser6.MinimumSize = new System.Drawing.Size(15, 16);
		this.webBrowser6.Name = "webBrowser6";
		this.webBrowser6.ScriptErrorsSuppressed = true;
		this.webBrowser6.ScrollBarsEnabled = false;
		this.webBrowser6.Size = new System.Drawing.Size(585, 322);
		this.webBrowser6.TabIndex = 0;
		((System.Windows.Forms.Control)this.buttonX1).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		((System.Windows.Forms.Control)this.buttonX1).Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.buttonX1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
		((System.Windows.Forms.Control)this.buttonX1).Location = new System.Drawing.Point(1016, 18);
		((System.Windows.Forms.Control)this.buttonX1).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)this.buttonX1).Name = "buttonX1";
		((System.Windows.Forms.Control)this.buttonX1).Size = new System.Drawing.Size(79, 26);
		this.buttonX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.buttonX1).TabIndex = 2;
		((System.Windows.Forms.Control)this.buttonX1).Text = "最强风口";
		((System.Windows.Forms.Control)this.buttonX1).Click += new System.EventHandler(buttonX1_Click);
		((System.Windows.Forms.Control)this.richTextBoxEx1).Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.richTextBoxEx1.BackgroundStyle.Class = "RichTextBoxBorder";
		this.richTextBoxEx1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.richTextBoxEx1).Font = new System.Drawing.Font("微软雅黑", 10.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		((System.Windows.Forms.Control)this.richTextBoxEx1).ForeColor = System.Drawing.Color.Red;
		((System.Windows.Forms.Control)this.richTextBoxEx1).Location = new System.Drawing.Point(4, 420);
		((System.Windows.Forms.Control)this.richTextBoxEx1).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)this.richTextBoxEx1).Name = "richTextBoxEx1";
		this.richTextBoxEx1.Rtf = resources.GetString("richTextBoxEx1.Rtf");
		((System.Windows.Forms.Control)this.richTextBoxEx1).Size = new System.Drawing.Size(992, 105);
		((System.Windows.Forms.Control)this.richTextBoxEx1).TabIndex = 1;
		((System.Windows.Forms.Control)this.sGC1).Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		((DevComponents.DotNetBar.SuperGrid.Style.VisualStyles<DevComponents.DotNetBar.SuperGrid.Style.CellVisualStyle>)this.sGC1.DefaultVisualStyles.CellStyles).Default.Alignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter;
		this.sGC1.FilterExprColors.SysFunction = System.Drawing.Color.DarkRed;
		((System.Windows.Forms.Control)this.sGC1).Location = new System.Drawing.Point(6, 32);
		((System.Windows.Forms.Control)this.sGC1).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)this.sGC1).Name = "sGC1";
		this.sGC1.PrimaryGrid.AllowEdit = false;
		this.sGC1.PrimaryGrid.ColumnHeader.SortImageAlignment = DevComponents.DotNetBar.SuperGrid.Style.Alignment.MiddleCenter;
		this.sGC1.PrimaryGrid.Columns.Add(this.gridColumn1);
		this.sGC1.PrimaryGrid.Columns.Add(this.gridColumn2);
		this.sGC1.PrimaryGrid.Columns.Add(this.gridColumn3);
		this.sGC1.PrimaryGrid.Columns.Add(this.gridColumn4);
		this.sGC1.PrimaryGrid.Columns.Add(this.gridColumn5);
		this.sGC1.PrimaryGrid.Columns.Add(this.gridColumn6);
		this.sGC1.PrimaryGrid.Columns.Add(this.gridColumn7);
		this.sGC1.PrimaryGrid.Columns.Add(this.gridColumn8);
		this.sGC1.PrimaryGrid.Columns.Add(this.gridColumn9);
		this.sGC1.PrimaryGrid.Columns.Add(this.gridColumn10);
		this.sGC1.PrimaryGrid.GroupHeaderClickBehavior = DevComponents.DotNetBar.SuperGrid.GroupHeaderClickBehavior.ExpandCollapse;
		this.sGC1.PrimaryGrid.PrimaryColumnIndex = 1;
		this.sGC1.PrimaryGrid.RowHeaderIndexOffset = 1;
		this.sGC1.PrimaryGrid.SelectionGranularity = DevComponents.DotNetBar.SuperGrid.SelectionGranularity.Row;
		this.sGC1.PrimaryGrid.ShowRowGridIndex = true;
		this.sGC1.PrimaryGrid.SortUsingHiddenColumns = true;
		((System.Windows.Forms.Control)this.sGC1).Size = new System.Drawing.Size(991, 383);
		((System.Windows.Forms.Control)this.sGC1).TabIndex = 0;
		this.sGC1.CellClick += new System.EventHandler<DevComponents.DotNetBar.SuperGrid.GridCellClickEventArgs>(sGC1_CellClick);
		this.sGC1.CellMouseEnter += new System.EventHandler<DevComponents.DotNetBar.SuperGrid.GridCellEventArgs>(sGC1_CellMouseEnter);
		this.sGC1.CellMouseLeave += new System.EventHandler<DevComponents.DotNetBar.SuperGrid.GridCellEventArgs>(sGC1_CellMouseLeave);
		this.sGC1.CellMouseMove += new System.EventHandler<DevComponents.DotNetBar.SuperGrid.GridCellMouseEventArgs>(sGC1_CellMouseMove);
		this.sGC1.RowDoubleClick += new System.EventHandler<DevComponents.DotNetBar.SuperGrid.GridRowDoubleClickEventArgs>(sGC1_RowDoubleClick);
		this.gridColumn1.Name = "代码";
		this.gridColumn2.Name = "股票名称";
		this.gridColumn3.Name = "涨幅";
		this.gridColumn4.Name = "最新";
		this.gridColumn5.Name = "几天几板";
		this.gridColumn6.Name = "首封时间";
		this.gridColumn7.Name = "最后封板";
		this.gridColumn8.Name = "涨停原因";
		this.gridColumn9.Name = "涨停分析";
		this.gridColumn10.ColumnSortMode = DevComponents.DotNetBar.SuperGrid.ColumnSortMode.None;
		this.gridColumn10.Name = "涨停家数";
		this.tabPage6.Controls.Add(this.splitContainer6);
		this.tabPage6.Location = new System.Drawing.Point(4, 32);
		this.tabPage6.Margin = new System.Windows.Forms.Padding(2);
		this.tabPage6.Name = "tabPage6";
		this.tabPage6.Size = new System.Drawing.Size(1143, 529);
		this.tabPage6.TabIndex = 5;
		this.tabPage6.Text = "跌停板";
		this.tabPage6.UseVisualStyleBackColor = true;
		this.splitContainer6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.splitContainer6.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
		this.splitContainer6.Location = new System.Drawing.Point(0, 0);
		this.splitContainer6.Margin = new System.Windows.Forms.Padding(2);
		this.splitContainer6.Name = "splitContainer6";
		this.splitContainer6.Orientation = System.Windows.Forms.Orientation.Horizontal;
		this.splitContainer6.Panel1.Controls.Add(this.button19);
		this.splitContainer6.Panel1.Controls.Add(this.radioButton5);
		this.splitContainer6.Panel1.Controls.Add(this.button7);
		this.splitContainer6.Panel2.Controls.Add(this.panel7);
		this.splitContainer6.Panel2.Controls.Add(this.dgv8);
		this.splitContainer6.Size = new System.Drawing.Size(1145, 521);
		this.splitContainer6.SplitterWidth = 3;
		this.splitContainer6.TabIndex = 0;
		this.button19.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button19.Location = new System.Drawing.Point(1034, 10);
		this.button19.Margin = new System.Windows.Forms.Padding(2);
		this.button19.Name = "button19";
		this.button19.Size = new System.Drawing.Size(79, 22);
		this.button19.TabIndex = 2;
		this.button19.Text = "导出EXCEL";
		this.button19.UseVisualStyleBackColor = true;
		this.button19.Click += new System.EventHandler(button19_Click);
		this.radioButton5.AutoSize = true;
		this.radioButton5.Location = new System.Drawing.Point(868, 14);
		this.radioButton5.Margin = new System.Windows.Forms.Padding(2);
		this.radioButton5.Name = "radioButton5";
		this.radioButton5.Size = new System.Drawing.Size(59, 16);
		this.radioButton5.TabIndex = 1;
		this.radioButton5.TabStop = true;
		this.radioButton5.Text = "过滤ST";
		this.radioButton5.UseVisualStyleBackColor = true;
		this.radioButton5.CheckedChanged += new System.EventHandler(radioButton5_CheckedChanged);
		this.button7.BackColor = System.Drawing.Color.Transparent;
		this.button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button7.Location = new System.Drawing.Point(952, 11);
		this.button7.Margin = new System.Windows.Forms.Padding(2);
		this.button7.Name = "button7";
		this.button7.Size = new System.Drawing.Size(79, 22);
		this.button7.TabIndex = 0;
		this.button7.Text = "跌停复盘";
		this.button7.UseVisualStyleBackColor = false;
		this.button7.Click += new System.EventHandler(button7_Click);
		this.panel7.Controls.Add(this.webBrowser4);
		this.panel7.Location = new System.Drawing.Point(242, 68);
		this.panel7.Margin = new System.Windows.Forms.Padding(2);
		this.panel7.Name = "panel7";
		this.panel7.Size = new System.Drawing.Size(585, 320);
		this.panel7.TabIndex = 1;
		this.webBrowser4.Dock = System.Windows.Forms.DockStyle.Fill;
		this.webBrowser4.Location = new System.Drawing.Point(0, 0);
		this.webBrowser4.Margin = new System.Windows.Forms.Padding(2);
		this.webBrowser4.MinimumSize = new System.Drawing.Size(15, 16);
		this.webBrowser4.Name = "webBrowser4";
		this.webBrowser4.ScriptErrorsSuppressed = true;
		this.webBrowser4.ScrollBarsEnabled = false;
		this.webBrowser4.Size = new System.Drawing.Size(585, 320);
		this.webBrowser4.TabIndex = 0;
		this.dgv8.AllowUserToAddRows = false;
		dataGridViewCellStyle26.BackColor = System.Drawing.SystemColors.Control;
		this.dgv8.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle26;
		this.dgv8.BackgroundColor = System.Drawing.SystemColors.Control;
		this.dgv8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgv8.Columns.AddRange(this.Column49, this.Column50, this.Column51, this.Column52, this.Column53, this.Column54, this.Column55, this.Column56, this.Column57);
		this.dgv8.ContextMenuStrip = this.contextMenuStrip4;
		dataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle27.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle27.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle27.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle27.SelectionBackColor = System.Drawing.Color.DeepPink;
		dataGridViewCellStyle27.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle27.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgv8.DefaultCellStyle = dataGridViewCellStyle27;
		this.dgv8.Dock = System.Windows.Forms.DockStyle.Fill;
		this.dgv8.Location = new System.Drawing.Point(0, 0);
		this.dgv8.Margin = new System.Windows.Forms.Padding(2);
		this.dgv8.Name = "dgv8";
		this.dgv8.ReadOnly = true;
		this.dgv8.RowTemplate.Height = 27;
		this.dgv8.Size = new System.Drawing.Size(1145, 468);
		this.dgv8.TabIndex = 0;
		this.dgv8.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv8_CellClick);
		this.dgv8.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv8_CellDoubleClick);
		this.dgv8.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(dgv8_CellMouseDown);
		this.dgv8.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dgv8_CellMouseEnter);
		this.dgv8.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dgv8_CellMouseLeave);
		this.dgv8.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(dgv8_RowPostPaint);
		dataGridViewCellStyle28.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column49.DefaultCellStyle = dataGridViewCellStyle28;
		this.Column49.HeaderText = "股票代码";
		this.Column49.Name = "Column49";
		this.Column49.ReadOnly = true;
		dataGridViewCellStyle29.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column50.DefaultCellStyle = dataGridViewCellStyle29;
		this.Column50.HeaderText = "股票名称";
		this.Column50.Name = "Column50";
		this.Column50.ReadOnly = true;
		dataGridViewCellStyle30.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column51.DefaultCellStyle = dataGridViewCellStyle30;
		this.Column51.HeaderText = "最新价";
		this.Column51.Name = "Column51";
		this.Column51.ReadOnly = true;
		dataGridViewCellStyle31.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle31.Format = "N2";
		dataGridViewCellStyle31.NullValue = null;
		this.Column52.DefaultCellStyle = dataGridViewCellStyle31;
		this.Column52.HeaderText = "涨跌幅%";
		this.Column52.Name = "Column52";
		this.Column52.ReadOnly = true;
		dataGridViewCellStyle32.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle32.Format = "N2";
		dataGridViewCellStyle32.NullValue = null;
		this.Column53.DefaultCellStyle = dataGridViewCellStyle32;
		this.Column53.HeaderText = "换手率%";
		this.Column53.Name = "Column53";
		this.Column53.ReadOnly = true;
		dataGridViewCellStyle33.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column54.DefaultCellStyle = dataGridViewCellStyle33;
		this.Column54.HeaderText = "流通市值";
		this.Column54.Name = "Column54";
		this.Column54.ReadOnly = true;
		dataGridViewCellStyle34.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column55.DefaultCellStyle = dataGridViewCellStyle34;
		this.Column55.HeaderText = "总市值";
		this.Column55.Name = "Column55";
		this.Column55.ReadOnly = true;
		dataGridViewCellStyle35.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column56.DefaultCellStyle = dataGridViewCellStyle35;
		this.Column56.HeaderText = "开板数";
		this.Column56.Name = "Column56";
		this.Column56.ReadOnly = true;
		dataGridViewCellStyle36.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column57.DefaultCellStyle = dataGridViewCellStyle36;
		this.Column57.HeaderText = "连板数";
		this.Column57.Name = "Column57";
		this.Column57.ReadOnly = true;
		this.contextMenuStrip4.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.东财股吧ToolStripMenuItem1, this.龙虎榜ToolStripMenuItem1 });
		this.contextMenuStrip4.Name = "contextMenuStrip4";
		this.contextMenuStrip4.Size = new System.Drawing.Size(125, 48);
		this.东财股吧ToolStripMenuItem1.Name = "东财股吧ToolStripMenuItem1";
		this.东财股吧ToolStripMenuItem1.Size = new System.Drawing.Size(124, 22);
		this.东财股吧ToolStripMenuItem1.Text = "东财股吧";
		this.东财股吧ToolStripMenuItem1.Click += new System.EventHandler(东财股吧ToolStripMenuItem1_Click);
		this.龙虎榜ToolStripMenuItem1.Name = "龙虎榜ToolStripMenuItem1";
		this.龙虎榜ToolStripMenuItem1.Size = new System.Drawing.Size(124, 22);
		this.龙虎榜ToolStripMenuItem1.Text = "龙虎榜";
		this.龙虎榜ToolStripMenuItem1.Click += new System.EventHandler(龙虎榜ToolStripMenuItem1_Click);
		this.tabPage5.Controls.Add(this.splitContainer5);
		this.tabPage5.Location = new System.Drawing.Point(4, 32);
		this.tabPage5.Margin = new System.Windows.Forms.Padding(2);
		this.tabPage5.Name = "tabPage5";
		this.tabPage5.Size = new System.Drawing.Size(1143, 529);
		this.tabPage5.TabIndex = 4;
		this.tabPage5.Text = "昨日涨停表现";
		this.tabPage5.UseVisualStyleBackColor = true;
		this.splitContainer5.Dock = System.Windows.Forms.DockStyle.Fill;
		this.splitContainer5.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
		this.splitContainer5.Location = new System.Drawing.Point(0, 0);
		this.splitContainer5.Margin = new System.Windows.Forms.Padding(2);
		this.splitContainer5.Name = "splitContainer5";
		this.splitContainer5.Orientation = System.Windows.Forms.Orientation.Horizontal;
		this.splitContainer5.Panel1.Controls.Add(this.button18);
		this.splitContainer5.Panel1.Controls.Add(this.radioButton3);
		this.splitContainer5.Panel1.Controls.Add(this.button6);
		this.splitContainer5.Panel2.Controls.Add(this.panel6);
		this.splitContainer5.Panel2.Controls.Add(this.dgv7);
		this.splitContainer5.Size = new System.Drawing.Size(1143, 529);
		this.splitContainer5.SplitterWidth = 3;
		this.splitContainer5.TabIndex = 0;
		this.button18.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button18.Location = new System.Drawing.Point(993, 9);
		this.button18.Margin = new System.Windows.Forms.Padding(2);
		this.button18.Name = "button18";
		this.button18.Size = new System.Drawing.Size(79, 22);
		this.button18.TabIndex = 2;
		this.button18.Text = "导出EXCEL";
		this.button18.UseVisualStyleBackColor = true;
		this.button18.Click += new System.EventHandler(button18_Click);
		this.radioButton3.AutoSize = true;
		this.radioButton3.Location = new System.Drawing.Point(838, 14);
		this.radioButton3.Margin = new System.Windows.Forms.Padding(2);
		this.radioButton3.Name = "radioButton3";
		this.radioButton3.Size = new System.Drawing.Size(59, 16);
		this.radioButton3.TabIndex = 1;
		this.radioButton3.TabStop = true;
		this.radioButton3.Text = "过滤ST";
		this.radioButton3.UseVisualStyleBackColor = true;
		this.radioButton3.CheckedChanged += new System.EventHandler(radioButton3_CheckedChanged);
		this.button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button6.Location = new System.Drawing.Point(900, 10);
		this.button6.Margin = new System.Windows.Forms.Padding(2);
		this.button6.Name = "button6";
		this.button6.Size = new System.Drawing.Size(79, 22);
		this.button6.TabIndex = 0;
		this.button6.Text = "昨日涨停";
		this.button6.UseVisualStyleBackColor = true;
		this.button6.Click += new System.EventHandler(button6_Click);
		this.panel6.Controls.Add(this.webBrowser3);
		this.panel6.Location = new System.Drawing.Point(216, 46);
		this.panel6.Margin = new System.Windows.Forms.Padding(2);
		this.panel6.Name = "panel6";
		this.panel6.Size = new System.Drawing.Size(585, 322);
		this.panel6.TabIndex = 1;
		this.webBrowser3.Dock = System.Windows.Forms.DockStyle.Fill;
		this.webBrowser3.Location = new System.Drawing.Point(0, 0);
		this.webBrowser3.Margin = new System.Windows.Forms.Padding(2);
		this.webBrowser3.MinimumSize = new System.Drawing.Size(15, 16);
		this.webBrowser3.Name = "webBrowser3";
		this.webBrowser3.ScriptErrorsSuppressed = true;
		this.webBrowser3.ScrollBarsEnabled = false;
		this.webBrowser3.Size = new System.Drawing.Size(585, 322);
		this.webBrowser3.TabIndex = 0;
		this.dgv7.AllowUserToAddRows = false;
		this.dgv7.BackgroundColor = System.Drawing.SystemColors.Control;
		this.dgv7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgv7.Columns.AddRange(this.Column37, this.Column38, this.Column39, this.Column40, this.Column41, this.Column42, this.Column43, this.Column44, this.Column45, this.Column46, this.Column47, this.Column48);
		this.dgv7.ContextMenuStrip = this.contextMenuStrip6;
		dataGridViewCellStyle37.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle37.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle37.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle37.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle37.SelectionBackColor = System.Drawing.Color.DeepPink;
		dataGridViewCellStyle37.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle37.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgv7.DefaultCellStyle = dataGridViewCellStyle37;
		this.dgv7.Dock = System.Windows.Forms.DockStyle.Fill;
		this.dgv7.Location = new System.Drawing.Point(0, 0);
		this.dgv7.Margin = new System.Windows.Forms.Padding(2);
		this.dgv7.Name = "dgv7";
		this.dgv7.ReadOnly = true;
		this.dgv7.RowTemplate.Height = 27;
		this.dgv7.Size = new System.Drawing.Size(1143, 476);
		this.dgv7.TabIndex = 0;
		this.dgv7.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv7_CellClick);
		this.dgv7.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv7_CellDoubleClick);
		this.dgv7.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(dgv7_CellMouseDown);
		this.dgv7.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dgv7_CellMouseEnter);
		this.dgv7.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dgv7_CellMouseLeave);
		this.dgv7.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(dgv7_RowPostPaint);
		this.Column37.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle38.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column37.DefaultCellStyle = dataGridViewCellStyle38;
		this.Column37.HeaderText = "股票代码";
		this.Column37.Name = "Column37";
		this.Column37.ReadOnly = true;
		this.Column37.Width = 78;
		this.Column38.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle39.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column38.DefaultCellStyle = dataGridViewCellStyle39;
		this.Column38.HeaderText = "股票名称";
		this.Column38.Name = "Column38";
		this.Column38.ReadOnly = true;
		this.Column38.Width = 78;
		this.Column39.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle40.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column39.DefaultCellStyle = dataGridViewCellStyle40;
		this.Column39.HeaderText = "连板";
		this.Column39.Name = "Column39";
		this.Column39.ReadOnly = true;
		this.Column39.Width = 54;
		this.Column40.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle41.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		this.Column40.DefaultCellStyle = dataGridViewCellStyle41;
		this.Column40.HeaderText = "最新价";
		this.Column40.Name = "Column40";
		this.Column40.ReadOnly = true;
		this.Column40.Width = 66;
		this.Column41.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle42.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle42.Format = "N2";
		dataGridViewCellStyle42.NullValue = null;
		this.Column41.DefaultCellStyle = dataGridViewCellStyle42;
		this.Column41.HeaderText = "涨跌幅";
		this.Column41.Name = "Column41";
		this.Column41.ReadOnly = true;
		this.Column41.Width = 66;
		this.Column42.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle43.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopRight;
		dataGridViewCellStyle43.Format = "N2";
		dataGridViewCellStyle43.NullValue = null;
		this.Column42.DefaultCellStyle = dataGridViewCellStyle43;
		this.Column42.HeaderText = "换手率";
		this.Column42.Name = "Column42";
		this.Column42.ReadOnly = true;
		this.Column42.Width = 66;
		this.Column43.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle44.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle44.Format = "N2";
		dataGridViewCellStyle44.NullValue = null;
		this.Column43.DefaultCellStyle = dataGridViewCellStyle44;
		this.Column43.HeaderText = "流通值";
		this.Column43.Name = "Column43";
		this.Column43.ReadOnly = true;
		this.Column43.Width = 66;
		this.Column44.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle45.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle45.Format = "N2";
		dataGridViewCellStyle45.NullValue = null;
		this.Column44.DefaultCellStyle = dataGridViewCellStyle45;
		this.Column44.HeaderText = "总市值";
		this.Column44.Name = "Column44";
		this.Column44.ReadOnly = true;
		this.Column44.Width = 66;
		dataGridViewCellStyle46.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle46.Format = "T";
		dataGridViewCellStyle46.NullValue = null;
		this.Column45.DefaultCellStyle = dataGridViewCellStyle46;
		this.Column45.HeaderText = "昨日首封";
		this.Column45.Name = "Column45";
		this.Column45.ReadOnly = true;
		dataGridViewCellStyle47.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle47.Format = "T";
		dataGridViewCellStyle47.NullValue = null;
		this.Column46.DefaultCellStyle = dataGridViewCellStyle47;
		this.Column46.HeaderText = "最后封板";
		this.Column46.Name = "Column46";
		this.Column46.ReadOnly = true;
		this.Column47.HeaderText = "涨停原因";
		this.Column47.Name = "Column47";
		this.Column47.ReadOnly = true;
		this.Column48.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		this.Column48.HeaderText = "涨停分析";
		this.Column48.Name = "Column48";
		this.Column48.ReadOnly = true;
		this.Column48.Width = 78;
		this.contextMenuStrip6.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.东财股吧ToolStripMenuItem3 });
		this.contextMenuStrip6.Name = "contextMenuStrip6";
		this.contextMenuStrip6.Size = new System.Drawing.Size(125, 26);
		this.东财股吧ToolStripMenuItem3.Name = "东财股吧ToolStripMenuItem3";
		this.东财股吧ToolStripMenuItem3.Size = new System.Drawing.Size(124, 22);
		this.东财股吧ToolStripMenuItem3.Text = "东财股吧";
		this.东财股吧ToolStripMenuItem3.Click += new System.EventHandler(东财股吧ToolStripMenuItem3_Click);
		this.tabPage4.Controls.Add(this.splitContainer4);
		this.tabPage4.Location = new System.Drawing.Point(4, 32);
		this.tabPage4.Margin = new System.Windows.Forms.Padding(2);
		this.tabPage4.Name = "tabPage4";
		this.tabPage4.Size = new System.Drawing.Size(1143, 529);
		this.tabPage4.TabIndex = 3;
		this.tabPage4.Text = "同花顺人气";
		this.tabPage4.UseVisualStyleBackColor = true;
		this.splitContainer4.Dock = System.Windows.Forms.DockStyle.Fill;
		this.splitContainer4.Location = new System.Drawing.Point(0, 0);
		this.splitContainer4.Margin = new System.Windows.Forms.Padding(2);
		this.splitContainer4.Name = "splitContainer4";
		this.splitContainer4.Orientation = System.Windows.Forms.Orientation.Horizontal;
		this.splitContainer4.Panel1.Controls.Add(this.button9);
		this.splitContainer4.Panel1.Controls.Add(this.label3);
		this.splitContainer4.Panel1.Controls.Add(this.button5);
		this.splitContainer4.Panel2.Controls.Add(this.panel8);
		this.splitContainer4.Panel2.Controls.Add(this.dgv6);
		this.splitContainer4.Size = new System.Drawing.Size(1143, 529);
		this.splitContainer4.SplitterDistance = 35;
		this.splitContainer4.SplitterWidth = 3;
		this.splitContainer4.TabIndex = 0;
		this.button9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button9.Location = new System.Drawing.Point(752, 9);
		this.button9.Margin = new System.Windows.Forms.Padding(2);
		this.button9.Name = "button9";
		this.button9.Size = new System.Drawing.Size(126, 22);
		this.button9.TabIndex = 2;
		this.button9.Text = "导出股票代码";
		this.button9.UseVisualStyleBackColor = true;
		this.button9.Click += new System.EventHandler(button9_Click);
		this.label3.AutoSize = true;
		this.label3.ForeColor = System.Drawing.Color.Red;
		this.label3.Location = new System.Drawing.Point(304, 17);
		this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(185, 12);
		this.label3.TabIndex = 1;
		this.label3.Text = "确保“复盘”中有数据才能使用！";
		this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button5.Location = new System.Drawing.Point(533, 10);
		this.button5.Margin = new System.Windows.Forms.Padding(2);
		this.button5.Name = "button5";
		this.button5.Size = new System.Drawing.Size(166, 22);
		this.button5.TabIndex = 0;
		this.button5.Text = "同花顺人气榜";
		this.button5.UseVisualStyleBackColor = true;
		this.button5.Click += new System.EventHandler(button5_Click);
		this.panel8.Controls.Add(this.webBrowser5);
		this.panel8.Location = new System.Drawing.Point(358, 56);
		this.panel8.Margin = new System.Windows.Forms.Padding(2);
		this.panel8.Name = "panel8";
		this.panel8.Size = new System.Drawing.Size(585, 322);
		this.panel8.TabIndex = 1;
		this.webBrowser5.Dock = System.Windows.Forms.DockStyle.Fill;
		this.webBrowser5.Location = new System.Drawing.Point(0, 0);
		this.webBrowser5.Margin = new System.Windows.Forms.Padding(2);
		this.webBrowser5.MinimumSize = new System.Drawing.Size(15, 16);
		this.webBrowser5.Name = "webBrowser5";
		this.webBrowser5.ScriptErrorsSuppressed = true;
		this.webBrowser5.ScrollBarsEnabled = false;
		this.webBrowser5.Size = new System.Drawing.Size(585, 322);
		this.webBrowser5.TabIndex = 0;
		this.dgv6.AllowUserToAddRows = false;
		dataGridViewCellStyle48.BackColor = System.Drawing.SystemColors.Control;
		this.dgv6.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle48;
		this.dgv6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.dgv6.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
		this.dgv6.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.dgv6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgv6.Columns.AddRange(this.Column30, this.Column31, this.Column32, this.Column33, this.Column34, this.Column35, this.Column36);
		this.dgv6.ContextMenuStrip = this.contextMenuStrip5;
		dataGridViewCellStyle49.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle49.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle49.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle49.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle49.SelectionBackColor = System.Drawing.Color.DeepPink;
		dataGridViewCellStyle49.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle49.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgv6.DefaultCellStyle = dataGridViewCellStyle49;
		this.dgv6.GridColor = System.Drawing.SystemColors.ButtonFace;
		this.dgv6.Location = new System.Drawing.Point(203, 2);
		this.dgv6.Margin = new System.Windows.Forms.Padding(2);
		this.dgv6.Name = "dgv6";
		this.dgv6.ReadOnly = true;
		this.dgv6.RowHeadersVisible = false;
		dataGridViewCellStyle50.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.dgv6.RowsDefaultCellStyle = dataGridViewCellStyle50;
		this.dgv6.RowTemplate.Height = 27;
		this.dgv6.Size = new System.Drawing.Size(740, 510);
		this.dgv6.TabIndex = 0;
		this.dgv6.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv6_CellClick);
		this.dgv6.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv6_CellDoubleClick);
		this.dgv6.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(dgv6_CellMouseDown);
		this.dgv6.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dgv6_CellMouseEnter);
		this.dgv6.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dgv6_CellMouseLeave);
		this.Column30.HeaderText = "股票代码";
		this.Column30.Name = "Column30";
		this.Column30.ReadOnly = true;
		this.Column31.HeaderText = "股票名称";
		this.Column31.Name = "Column31";
		this.Column31.ReadOnly = true;
		dataGridViewCellStyle51.Format = "N0";
		dataGridViewCellStyle51.NullValue = null;
		this.Column32.DefaultCellStyle = dataGridViewCellStyle51;
		this.Column32.HeaderText = "人气排名";
		this.Column32.Name = "Column32";
		this.Column32.ReadOnly = true;
		dataGridViewCellStyle52.Format = "N0";
		dataGridViewCellStyle52.NullValue = null;
		this.Column33.DefaultCellStyle = dataGridViewCellStyle52;
		this.Column33.HeaderText = "较前日";
		this.Column33.Name = "Column33";
		this.Column33.ReadOnly = true;
		dataGridViewCellStyle53.Format = "N2";
		dataGridViewCellStyle53.NullValue = null;
		this.Column34.DefaultCellStyle = dataGridViewCellStyle53;
		this.Column34.HeaderText = "涨跌幅%";
		this.Column34.Name = "Column34";
		this.Column34.ReadOnly = true;
		dataGridViewCellStyle54.Format = "N2";
		dataGridViewCellStyle54.NullValue = null;
		this.Column35.DefaultCellStyle = dataGridViewCellStyle54;
		this.Column35.HeaderText = "现价元";
		this.Column35.Name = "Column35";
		this.Column35.ReadOnly = true;
		dataGridViewCellStyle55.Format = "N2";
		dataGridViewCellStyle55.NullValue = null;
		this.Column36.DefaultCellStyle = dataGridViewCellStyle55;
		this.Column36.HeaderText = "流通市值亿";
		this.Column36.Name = "Column36";
		this.Column36.ReadOnly = true;
		this.contextMenuStrip5.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.东财股吧ToolStripMenuItem2, this.龙虎榜ToolStripMenuItem2 });
		this.contextMenuStrip5.Name = "contextMenuStrip5";
		this.contextMenuStrip5.Size = new System.Drawing.Size(125, 48);
		this.东财股吧ToolStripMenuItem2.Name = "东财股吧ToolStripMenuItem2";
		this.东财股吧ToolStripMenuItem2.Size = new System.Drawing.Size(124, 22);
		this.东财股吧ToolStripMenuItem2.Text = "东财股吧";
		this.东财股吧ToolStripMenuItem2.Click += new System.EventHandler(东财股吧ToolStripMenuItem2_Click);
		this.龙虎榜ToolStripMenuItem2.Name = "龙虎榜ToolStripMenuItem2";
		this.龙虎榜ToolStripMenuItem2.Size = new System.Drawing.Size(124, 22);
		this.龙虎榜ToolStripMenuItem2.Text = "龙虎榜";
		this.龙虎榜ToolStripMenuItem2.Click += new System.EventHandler(龙虎榜ToolStripMenuItem2_Click);
		this.tabPage3.Controls.Add(this.panel3);
		this.tabPage3.Location = new System.Drawing.Point(4, 32);
		this.tabPage3.Margin = new System.Windows.Forms.Padding(2);
		this.tabPage3.Name = "tabPage3";
		this.tabPage3.Padding = new System.Windows.Forms.Padding(2);
		this.tabPage3.Size = new System.Drawing.Size(1143, 529);
		this.tabPage3.TabIndex = 2;
		this.tabPage3.Text = "核心龙虎";
		this.tabPage3.UseVisualStyleBackColor = true;
		this.panel3.Controls.Add(this.label2);
		this.panel3.Controls.Add(this.label1);
		this.panel3.Controls.Add(this.dgv5);
		this.panel3.Controls.Add(this.dgv4);
		this.panel3.Controls.Add(this.button2);
		this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panel3.Location = new System.Drawing.Point(2, 2);
		this.panel3.Margin = new System.Windows.Forms.Padding(2);
		this.panel3.Name = "panel3";
		this.panel3.Size = new System.Drawing.Size(1139, 525);
		this.panel3.TabIndex = 3;
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(51, 13);
		this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(53, 12);
		this.label2.TabIndex = 7;
		this.label2.Text = "核心板块";
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(473, 11);
		this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(209, 12);
		this.label1.TabIndex = 6;
		this.label1.Text = "当日数据收盘18：00左右出龙虎榜才有";
		this.dgv5.AllowUserToAddRows = false;
		this.dgv5.AllowUserToDeleteRows = false;
		dataGridViewCellStyle56.BackColor = System.Drawing.SystemColors.Control;
		this.dgv5.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle56;
		this.dgv5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.dgv5.BackgroundColor = System.Drawing.SystemColors.Control;
		this.dgv5.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.dgv5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgv5.ColumnHeadersVisible = false;
		this.dgv5.Columns.AddRange(this.Column24, this.Column25, this.Column26, this.Column27, this.Column28);
		this.dgv5.Location = new System.Drawing.Point(16, 33);
		this.dgv5.Margin = new System.Windows.Forms.Padding(2);
		this.dgv5.Name = "dgv5";
		this.dgv5.ReadOnly = true;
		this.dgv5.RowHeadersVisible = false;
		this.dgv5.RowTemplate.Height = 27;
		this.dgv5.Size = new System.Drawing.Size(538, 487);
		this.dgv5.TabIndex = 5;
		this.dgv5.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv5_CellContentDoubleClick);
		this.Column24.HeaderText = "Column24";
		this.Column24.Name = "Column24";
		this.Column24.ReadOnly = true;
		this.Column25.HeaderText = "Column25";
		this.Column25.Name = "Column25";
		this.Column25.ReadOnly = true;
		this.Column26.HeaderText = "Column26";
		this.Column26.Name = "Column26";
		this.Column26.ReadOnly = true;
		this.Column27.HeaderText = "Column27";
		this.Column27.Name = "Column27";
		this.Column27.ReadOnly = true;
		this.Column28.HeaderText = "Column28";
		this.Column28.Name = "Column28";
		this.Column28.ReadOnly = true;
		this.dgv4.AllowUserToAddRows = false;
		this.dgv4.AllowUserToDeleteRows = false;
		dataGridViewCellStyle57.BackColor = System.Drawing.SystemColors.Control;
		this.dgv4.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle57;
		this.dgv4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.dgv4.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
		this.dgv4.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
		this.dgv4.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.dgv4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgv4.ColumnHeadersVisible = false;
		this.dgv4.Columns.AddRange(this.Column19, this.Column20, this.Column21, this.Column22, this.Column23);
		dataGridViewCellStyle58.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle58.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle58.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle58.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle58.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle58.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle58.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.dgv4.DefaultCellStyle = dataGridViewCellStyle58;
		this.dgv4.Location = new System.Drawing.Point(570, 33);
		this.dgv4.Margin = new System.Windows.Forms.Padding(2);
		this.dgv4.Name = "dgv4";
		this.dgv4.ReadOnly = true;
		this.dgv4.RowHeadersVisible = false;
		dataGridViewCellStyle59.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.dgv4.RowsDefaultCellStyle = dataGridViewCellStyle59;
		this.dgv4.RowTemplate.Height = 27;
		this.dgv4.Size = new System.Drawing.Size(562, 487);
		this.dgv4.TabIndex = 4;
		this.dgv4.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv4_CellContentClick);
		this.dgv4.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv4_CellContentDoubleClick);
		this.Column19.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.Column19.HeaderText = "Column19";
		this.Column19.Name = "Column19";
		this.Column19.ReadOnly = true;
		this.Column20.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.Column20.HeaderText = "Column20";
		this.Column20.Name = "Column20";
		this.Column20.ReadOnly = true;
		this.Column21.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.Column21.HeaderText = "Column21";
		this.Column21.Name = "Column21";
		this.Column21.ReadOnly = true;
		this.Column22.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.Column22.HeaderText = "Column22";
		this.Column22.Name = "Column22";
		this.Column22.ReadOnly = true;
		this.Column23.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.Column23.HeaderText = "Column23";
		this.Column23.Name = "Column23";
		this.Column23.ReadOnly = true;
		this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button2.Location = new System.Drawing.Point(776, 6);
		this.button2.Margin = new System.Windows.Forms.Padding(2);
		this.button2.Name = "button2";
		this.button2.Size = new System.Drawing.Size(104, 22);
		this.button2.TabIndex = 0;
		this.button2.Text = "核心龙虎榜";
		this.button2.UseVisualStyleBackColor = true;
		this.button2.Click += new System.EventHandler(button2_Click);
		this.tabPage2.Controls.Add(this.panel2);
		this.tabPage2.Controls.Add(this.splitContainer3);
		this.tabPage2.Location = new System.Drawing.Point(4, 32);
		this.tabPage2.Margin = new System.Windows.Forms.Padding(2);
		this.tabPage2.Name = "tabPage2";
		this.tabPage2.Padding = new System.Windows.Forms.Padding(2);
		this.tabPage2.Size = new System.Drawing.Size(1143, 529);
		this.tabPage2.TabIndex = 1;
		this.tabPage2.Text = "\u3000炸\u3000板\u3000";
		this.tabPage2.UseVisualStyleBackColor = true;
		this.panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.panel2.Controls.Add(this.button25);
		this.panel2.Controls.Add(this.button20);
		this.panel2.Controls.Add(this.button13);
		this.panel2.Controls.Add(this.radioButton2);
		this.panel2.Controls.Add(this.button1);
		this.panel2.Location = new System.Drawing.Point(0, 2);
		this.panel2.Margin = new System.Windows.Forms.Padding(2);
		this.panel2.Name = "panel2";
		this.panel2.Size = new System.Drawing.Size(1145, 37);
		this.panel2.TabIndex = 1;
		this.button25.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.button25.Location = new System.Drawing.Point(784, 6);
		this.button25.Margin = new System.Windows.Forms.Padding(2);
		this.button25.Name = "button25";
		this.button25.Size = new System.Drawing.Size(79, 22);
		this.button25.TabIndex = 4;
		this.button25.Text = "导出TXT";
		this.button25.UseVisualStyleBackColor = true;
		this.button25.Click += new System.EventHandler(button25_Click);
		this.button20.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.button20.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button20.Location = new System.Drawing.Point(1038, 6);
		this.button20.Margin = new System.Windows.Forms.Padding(2);
		this.button20.Name = "button20";
		this.button20.Size = new System.Drawing.Size(79, 22);
		this.button20.TabIndex = 3;
		this.button20.Text = "导出EXCEL";
		this.button20.UseVisualStyleBackColor = true;
		this.button20.Click += new System.EventHandler(button20_Click);
		this.button13.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.button13.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button13.Location = new System.Drawing.Point(674, 6);
		this.button13.Margin = new System.Windows.Forms.Padding(2);
		this.button13.Name = "button13";
		this.button13.Size = new System.Drawing.Size(106, 22);
		this.button13.TabIndex = 2;
		this.button13.Text = "涨停时间段";
		this.button13.UseVisualStyleBackColor = true;
		this.button13.Click += new System.EventHandler(button13_Click);
		this.radioButton2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.radioButton2.AutoSize = true;
		this.radioButton2.Location = new System.Drawing.Point(865, 9);
		this.radioButton2.Margin = new System.Windows.Forms.Padding(2);
		this.radioButton2.Name = "radioButton2";
		this.radioButton2.Size = new System.Drawing.Size(59, 16);
		this.radioButton2.TabIndex = 1;
		this.radioButton2.TabStop = true;
		this.radioButton2.Text = "过滤ST";
		this.radioButton2.UseVisualStyleBackColor = true;
		this.radioButton2.CheckedChanged += new System.EventHandler(radioButton2_CheckedChanged);
		this.button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button1.Location = new System.Drawing.Point(952, 6);
		this.button1.Margin = new System.Windows.Forms.Padding(2);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(79, 22);
		this.button1.TabIndex = 0;
		this.button1.Text = "复盘炸板";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Click += new System.EventHandler(button1_Click_1);
		this.splitContainer3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.splitContainer3.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
		this.splitContainer3.Location = new System.Drawing.Point(2, 44);
		this.splitContainer3.Margin = new System.Windows.Forms.Padding(2);
		this.splitContainer3.Name = "splitContainer3";
		this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
		this.splitContainer3.Panel1.Controls.Add(this.panel5);
		this.splitContainer3.Panel1.Controls.Add(this.dgv3);
		this.splitContainer3.Panel2.Controls.Add(this.richTextBox2);
		this.splitContainer3.Size = new System.Drawing.Size(1141, 483);
		this.splitContainer3.SplitterDistance = 422;
		this.splitContainer3.SplitterWidth = 3;
		this.splitContainer3.TabIndex = 0;
		this.panel5.AutoSize = true;
		this.panel5.Controls.Add(this.webBrowser2);
		this.panel5.Location = new System.Drawing.Point(240, 69);
		this.panel5.Margin = new System.Windows.Forms.Padding(2);
		this.panel5.Name = "panel5";
		this.panel5.Size = new System.Drawing.Size(585, 320);
		this.panel5.TabIndex = 2;
		this.webBrowser2.Dock = System.Windows.Forms.DockStyle.Fill;
		this.webBrowser2.Location = new System.Drawing.Point(0, 0);
		this.webBrowser2.Margin = new System.Windows.Forms.Padding(2);
		this.webBrowser2.MinimumSize = new System.Drawing.Size(15, 16);
		this.webBrowser2.Name = "webBrowser2";
		this.webBrowser2.ScriptErrorsSuppressed = true;
		this.webBrowser2.ScrollBarsEnabled = false;
		this.webBrowser2.Size = new System.Drawing.Size(585, 320);
		this.webBrowser2.TabIndex = 0;
		this.dgv3.AllowUserToAddRows = false;
		dataGridViewCellStyle60.BackColor = System.Drawing.SystemColors.Control;
		this.dgv3.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle60;
		this.dgv3.BackgroundColor = System.Drawing.SystemColors.Control;
		this.dgv3.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.dgv3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgv3.Columns.AddRange(this.dataGridViewTextBoxColumn1, this.dataGridViewTextBoxColumn2, this.dataGridViewTextBoxColumn3, this.dataGridViewTextBoxColumn6, this.dataGridViewTextBoxColumn7, this.dataGridViewTextBoxColumn8, this.dataGridViewTextBoxColumn10, this.dataGridViewTextBoxColumn11, this.dataGridViewTextBoxColumn12, this.dataGridViewTextBoxColumn13, this.dataGridViewTextBoxColumn4, this.dataGridViewTextBoxColumn5, this.dataGridViewTextBoxColumn15);
		this.dgv3.ContextMenuStrip = this.contextMenuStrip3;
		dataGridViewCellStyle61.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle61.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle61.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle61.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle61.SelectionBackColor = System.Drawing.Color.DeepPink;
		dataGridViewCellStyle61.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle61.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgv3.DefaultCellStyle = dataGridViewCellStyle61;
		this.dgv3.Dock = System.Windows.Forms.DockStyle.Fill;
		this.dgv3.Location = new System.Drawing.Point(0, 0);
		this.dgv3.Margin = new System.Windows.Forms.Padding(2);
		this.dgv3.Name = "dgv3";
		this.dgv3.ReadOnly = true;
		this.dgv3.RowTemplate.Height = 27;
		this.dgv3.Size = new System.Drawing.Size(1141, 422);
		this.dgv3.TabIndex = 1;
		this.dgv3.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv3_CellClick);
		this.dgv3.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv3_CellDoubleClick);
		this.dgv3.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(dgv3_CellMouseDown);
		this.dgv3.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dgv3_CellMouseEnter);
		this.dgv3.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dgv3_CellMouseLeave);
		this.dgv3.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(dgv3_RowPostPaint);
		this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle62.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.dataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle62;
		this.dataGridViewTextBoxColumn1.HeaderText = "股票代码";
		this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
		this.dataGridViewTextBoxColumn1.ReadOnly = true;
		this.dataGridViewTextBoxColumn1.Width = 78;
		this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle63.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.dataGridViewTextBoxColumn2.DefaultCellStyle = dataGridViewCellStyle63;
		this.dataGridViewTextBoxColumn2.HeaderText = "股票名称";
		this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
		this.dataGridViewTextBoxColumn2.ReadOnly = true;
		this.dataGridViewTextBoxColumn2.Width = 78;
		this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle64.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.dataGridViewTextBoxColumn3.DefaultCellStyle = dataGridViewCellStyle64;
		this.dataGridViewTextBoxColumn3.HeaderText = "连板";
		this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
		this.dataGridViewTextBoxColumn3.ReadOnly = true;
		this.dataGridViewTextBoxColumn3.Width = 54;
		this.dataGridViewTextBoxColumn6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle65.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle65.Format = "N2";
		dataGridViewCellStyle65.NullValue = null;
		this.dataGridViewTextBoxColumn6.DefaultCellStyle = dataGridViewCellStyle65;
		this.dataGridViewTextBoxColumn6.HeaderText = "现价";
		this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
		this.dataGridViewTextBoxColumn6.ReadOnly = true;
		this.dataGridViewTextBoxColumn6.Width = 54;
		this.dataGridViewTextBoxColumn7.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle66.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle66.Format = "N2";
		dataGridViewCellStyle66.NullValue = null;
		this.dataGridViewTextBoxColumn7.DefaultCellStyle = dataGridViewCellStyle66;
		this.dataGridViewTextBoxColumn7.HeaderText = "涨幅%";
		this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
		this.dataGridViewTextBoxColumn7.ReadOnly = true;
		this.dataGridViewTextBoxColumn7.Width = 60;
		this.dataGridViewTextBoxColumn8.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle67.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle67.Format = "N2";
		dataGridViewCellStyle67.NullValue = null;
		this.dataGridViewTextBoxColumn8.DefaultCellStyle = dataGridViewCellStyle67;
		this.dataGridViewTextBoxColumn8.HeaderText = "换手率%";
		this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
		this.dataGridViewTextBoxColumn8.ReadOnly = true;
		this.dataGridViewTextBoxColumn8.Width = 72;
		this.dataGridViewTextBoxColumn10.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle68.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle68.Format = "N2";
		dataGridViewCellStyle68.NullValue = null;
		this.dataGridViewTextBoxColumn10.DefaultCellStyle = dataGridViewCellStyle68;
		this.dataGridViewTextBoxColumn10.HeaderText = "总市值";
		this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
		this.dataGridViewTextBoxColumn10.ReadOnly = true;
		this.dataGridViewTextBoxColumn10.Width = 66;
		this.dataGridViewTextBoxColumn11.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle69.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle69.Format = "T";
		dataGridViewCellStyle69.NullValue = null;
		this.dataGridViewTextBoxColumn11.DefaultCellStyle = dataGridViewCellStyle69;
		this.dataGridViewTextBoxColumn11.HeaderText = "首封";
		this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
		this.dataGridViewTextBoxColumn11.ReadOnly = true;
		this.dataGridViewTextBoxColumn11.Width = 54;
		this.dataGridViewTextBoxColumn12.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle70.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		dataGridViewCellStyle70.Format = "T";
		dataGridViewCellStyle70.NullValue = null;
		this.dataGridViewTextBoxColumn12.DefaultCellStyle = dataGridViewCellStyle70;
		this.dataGridViewTextBoxColumn12.HeaderText = "最后炸板";
		this.dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
		this.dataGridViewTextBoxColumn12.ReadOnly = true;
		this.dataGridViewTextBoxColumn12.Width = 78;
		this.dataGridViewTextBoxColumn13.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle71.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.dataGridViewTextBoxColumn13.DefaultCellStyle = dataGridViewCellStyle71;
		this.dataGridViewTextBoxColumn13.HeaderText = "开板";
		this.dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
		this.dataGridViewTextBoxColumn13.ReadOnly = true;
		this.dataGridViewTextBoxColumn13.Width = 54;
		this.dataGridViewTextBoxColumn4.HeaderText = "涨停原因";
		this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
		this.dataGridViewTextBoxColumn4.ReadOnly = true;
		this.dataGridViewTextBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		this.dataGridViewTextBoxColumn5.HeaderText = "涨停分析";
		this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
		this.dataGridViewTextBoxColumn5.ReadOnly = true;
		this.dataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn5.Width = 59;
		this.dataGridViewTextBoxColumn15.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this.dataGridViewTextBoxColumn15.HeaderText = "板块热点";
		this.dataGridViewTextBoxColumn15.Name = "dataGridViewTextBoxColumn15";
		this.dataGridViewTextBoxColumn15.ReadOnly = true;
		this.dataGridViewTextBoxColumn15.Width = 5;
		this.contextMenuStrip3.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.东财股吧ToolStripMenuItem, this.同花顺F10ToolStripMenuItem1 });
		this.contextMenuStrip3.Name = "contextMenuStrip3";
		this.contextMenuStrip3.Size = new System.Drawing.Size(133, 48);
		this.contextMenuStrip3.Opening += new System.ComponentModel.CancelEventHandler(contextMenuStrip3_Opening);
		this.东财股吧ToolStripMenuItem.Name = "东财股吧ToolStripMenuItem";
		this.东财股吧ToolStripMenuItem.Size = new System.Drawing.Size(132, 22);
		this.东财股吧ToolStripMenuItem.Text = "东财股吧";
		this.东财股吧ToolStripMenuItem.Click += new System.EventHandler(东财股吧ToolStripMenuItem_Click);
		this.同花顺F10ToolStripMenuItem1.Name = "同花顺F10ToolStripMenuItem1";
		this.同花顺F10ToolStripMenuItem1.Size = new System.Drawing.Size(132, 22);
		this.同花顺F10ToolStripMenuItem1.Text = "同花顺F10";
		this.同花顺F10ToolStripMenuItem1.Click += new System.EventHandler(同花顺F10ToolStripMenuItem1_Click);
		this.richTextBox2.Dock = System.Windows.Forms.DockStyle.Fill;
		this.richTextBox2.Font = new System.Drawing.Font("微软雅黑", 10.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.richTextBox2.ForeColor = System.Drawing.Color.Red;
		this.richTextBox2.Location = new System.Drawing.Point(0, 0);
		this.richTextBox2.Margin = new System.Windows.Forms.Padding(2);
		this.richTextBox2.Name = "richTextBox2";
		this.richTextBox2.Size = new System.Drawing.Size(1141, 58);
		this.richTextBox2.TabIndex = 0;
		this.richTextBox2.Text = "";
		this.tabPage1.Controls.Add(this.panel1);
		this.tabPage1.Controls.Add(this.splitContainer1);
		this.tabPage1.Location = new System.Drawing.Point(4, 32);
		this.tabPage1.Margin = new System.Windows.Forms.Padding(2);
		this.tabPage1.Name = "tabPage1";
		this.tabPage1.Padding = new System.Windows.Forms.Padding(2);
		this.tabPage1.Size = new System.Drawing.Size(1143, 529);
		this.tabPage1.TabIndex = 0;
		this.tabPage1.Text = "\u3000涨停板\u3000";
		this.tabPage1.UseVisualStyleBackColor = true;
		this.panel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.panel1.Controls.Add(this.button36);
		this.panel1.Controls.Add(this.textBox2);
		this.panel1.Controls.Add(this.button23);
		this.panel1.Controls.Add(this.button17);
		this.panel1.Controls.Add(this.button16);
		this.panel1.Controls.Add(this.textBox1);
		this.panel1.Controls.Add(this.checkBox6);
		this.panel1.Controls.Add(this.panel10);
		this.panel1.Controls.Add(this.label5);
		this.panel1.Controls.Add(this.comboBox1);
		this.panel1.Controls.Add(this.checkBox5);
		this.panel1.Controls.Add(this.checkBox3);
		this.panel1.Controls.Add(this.button12);
		this.panel1.Controls.Add(this.button15);
		this.panel1.Controls.Add(this.checkBox2);
		this.panel1.Controls.Add(this.checkBox1);
		this.panel1.Controls.Add(this.button8);
		this.panel1.Controls.Add(this.button3);
		this.panel1.Controls.Add(this.btn1);
		this.panel1.Controls.Add(this.btn2);
		this.panel1.Location = new System.Drawing.Point(0, -1);
		this.panel1.Margin = new System.Windows.Forms.Padding(2);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(1148, 57);
		this.panel1.TabIndex = 1;
		this.button36.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.button36.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button36.Location = new System.Drawing.Point(952, 6);
		this.button36.Name = "button36";
		this.button36.Size = new System.Drawing.Size(75, 23);
		this.button36.TabIndex = 45;
		this.button36.Text = "窗口置顶";
		this.button36.UseVisualStyleBackColor = true;
		this.button36.Click += new System.EventHandler(button36_Click_1);
		this.textBox2.Location = new System.Drawing.Point(106, 35);
		this.textBox2.Margin = new System.Windows.Forms.Padding(2);
		this.textBox2.Name = "textBox2";
		this.textBox2.Size = new System.Drawing.Size(95, 21);
		this.textBox2.TabIndex = 42;
		this.textBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.textBox2.Click += new System.EventHandler(textBox2_Click);
		this.textBox2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(textBox2_KeyPress);
		this.panel10.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.panel10.Controls.Add(this.radioButton4);
		this.panel10.Controls.Add(this.radioButton1);
		this.panel10.Location = new System.Drawing.Point(595, 11);
		this.panel10.Margin = new System.Windows.Forms.Padding(2);
		this.panel10.Name = "panel10";
		this.panel10.Size = new System.Drawing.Size(98, 42);
		this.panel10.TabIndex = 32;
		this.radioButton4.AutoSize = true;
		this.radioButton4.Location = new System.Drawing.Point(15, 24);
		this.radioButton4.Margin = new System.Windows.Forms.Padding(2);
		this.radioButton4.Name = "radioButton4";
		this.radioButton4.Size = new System.Drawing.Size(71, 16);
		this.radioButton4.TabIndex = 1;
		this.radioButton4.TabStop = true;
		this.radioButton4.Text = "封板时间";
		this.radioButton4.UseVisualStyleBackColor = true;
		this.radioButton1.AutoSize = true;
		this.radioButton1.Checked = true;
		this.radioButton1.Location = new System.Drawing.Point(15, 6);
		this.radioButton1.Margin = new System.Windows.Forms.Padding(2);
		this.radioButton1.Name = "radioButton1";
		this.radioButton1.Size = new System.Drawing.Size(47, 16);
		this.radioButton1.TabIndex = 0;
		this.radioButton1.TabStop = true;
		this.radioButton1.Text = "连板";
		this.radioButton1.UseVisualStyleBackColor = true;
		this.label5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.label5.AutoSize = true;
		this.label5.Location = new System.Drawing.Point(577, 34);
		this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(17, 12);
		this.label5.TabIndex = 31;
		this.label5.Text = "秒";
		this.comboBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.comboBox1.FormattingEnabled = true;
		this.comboBox1.Items.AddRange(new object[13]
		{
			"", "5", "10", "15", "20", "30", "60", "120", "180", "240",
			"300", "600", "1200"
		});
		this.comboBox1.Location = new System.Drawing.Point(536, 32);
		this.comboBox1.Margin = new System.Windows.Forms.Padding(2);
		this.comboBox1.Name = "comboBox1";
		this.comboBox1.Size = new System.Drawing.Size(38, 20);
		this.comboBox1.TabIndex = 30;
		this.comboBox1.SelectedIndexChanged += new System.EventHandler(comboBox1_SelectedIndexChanged);
		this.button15.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.button15.BackColor = System.Drawing.Color.Transparent;
		this.button15.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button15.Location = new System.Drawing.Point(1035, 34);
		this.button15.Margin = new System.Windows.Forms.Padding(2);
		this.button15.Name = "button15";
		this.button15.Size = new System.Drawing.Size(79, 22);
		this.button15.TabIndex = 16;
		this.button15.Text = "EXCEL导入";
		this.button15.UseVisualStyleBackColor = false;
		this.button15.Click += new System.EventHandler(button15_Click);
		this.checkBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.checkBox1.AutoSize = true;
		this.checkBox1.Location = new System.Drawing.Point(698, 10);
		this.checkBox1.Margin = new System.Windows.Forms.Padding(2);
		this.checkBox1.Name = "checkBox1";
		this.checkBox1.Size = new System.Drawing.Size(72, 16);
		this.checkBox1.TabIndex = 26;
		this.checkBox1.Text = "过滤ST股";
		this.checkBox1.UseVisualStyleBackColor = true;
		this.checkBox1.CheckedChanged += new System.EventHandler(checkBox1_CheckedChanged);
		this.splitContainer1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
		this.splitContainer1.Location = new System.Drawing.Point(2, 61);
		this.splitContainer1.Margin = new System.Windows.Forms.Padding(2);
		this.splitContainer1.Name = "splitContainer1";
		this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
		this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
		this.splitContainer1.Panel2.BackColor = System.Drawing.SystemColors.Control;
		this.splitContainer1.Panel2.Controls.Add(this.rtxt1);
		this.splitContainer1.Panel2.Controls.Add(this.textBoxX_0);
		this.splitContainer1.Panel2.Controls.Add(this.pictureBox1);
		this.splitContainer1.Panel2.Controls.Add(this.button4);
		this.splitContainer1.Size = new System.Drawing.Size(1141, 468);
		this.splitContainer1.SplitterDistance = 397;
		this.splitContainer1.SplitterWidth = 3;
		this.splitContainer1.TabIndex = 0;
		this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
		this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
		this.splitContainer2.Location = new System.Drawing.Point(0, 0);
		this.splitContainer2.Margin = new System.Windows.Forms.Padding(2);
		this.splitContainer2.Name = "splitContainer2";
		this.splitContainer2.Panel1.Controls.Add(this.panel4);
		this.splitContainer2.Panel1.Controls.Add(this.dgv1);
		this.splitContainer2.Panel2.Controls.Add(this.dgv2);
		this.splitContainer2.Size = new System.Drawing.Size(1141, 397);
		this.splitContainer2.SplitterDistance = 802;
		this.splitContainer2.SplitterWidth = 3;
		this.splitContainer2.TabIndex = 0;
		this.panel4.AutoSize = true;
		this.panel4.Controls.Add(this.webBrowser1);
		this.panel4.Location = new System.Drawing.Point(217, 49);
		this.panel4.Margin = new System.Windows.Forms.Padding(2);
		this.panel4.Name = "panel4";
		this.panel4.Size = new System.Drawing.Size(585, 322);
		this.panel4.TabIndex = 1;
		this.webBrowser1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.webBrowser1.Location = new System.Drawing.Point(0, 0);
		this.webBrowser1.Margin = new System.Windows.Forms.Padding(2);
		this.webBrowser1.MinimumSize = new System.Drawing.Size(15, 16);
		this.webBrowser1.Name = "webBrowser1";
		this.webBrowser1.ScriptErrorsSuppressed = true;
		this.webBrowser1.ScrollBarsEnabled = false;
		this.webBrowser1.Size = new System.Drawing.Size(585, 322);
		this.webBrowser1.TabIndex = 0;
		this.dgv2.AllowUserToAddRows = false;
		dataGridViewCellStyle72.BackColor = System.Drawing.SystemColors.Control;
		this.dgv2.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle72;
		this.dgv2.Dock = System.Windows.Forms.DockStyle.Fill;
		this.dgv2.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
		this.dgv2.BackgroundColor = System.Drawing.SystemColors.Control;
		this.dgv2.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.dgv2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgv2.Columns.AddRange(this.Column16, this.Column17, this.Column18);
		this.dgv2.Location = new System.Drawing.Point(2, 0);
		this.dgv2.Margin = new System.Windows.Forms.Padding(2);
		this.dgv2.Name = "dgv2";
		this.dgv2.ReadOnly = true;
		this.dgv2.RowTemplate.Height = 27;
		this.dgv2.Size = new System.Drawing.Size(287, 397);
		this.dgv2.TabIndex = 0;
		this.dgv2.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv2_CellClick);
		this.dgv2.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv2_CellDoubleClick);
		this.dgv2.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(dgv2_RowPostPaint);
		this.Column16.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this.Column16.HeaderText = "涨停原因";
		this.Column16.Name = "Column16";
		this.Column16.ReadOnly = true;
		this.Column16.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column16.Width = 60;
		this.Column17.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle73.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column17.DefaultCellStyle = dataGridViewCellStyle73;
		this.Column17.HeaderText = "数量";
		this.Column17.Name = "Column17";
		this.Column17.ReadOnly = true;
		this.Column17.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column17.Width = 35;
		this.Column18.HeaderText = "热点分析";
		this.Column18.Name = "Column18";
		this.Column18.ReadOnly = true;
		this.Column18.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.rtxt1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.rtxt1.ContextMenuStrip = this.contextMenuStrip2;
		this.rtxt1.Font = new System.Drawing.Font("微软雅黑", 10.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.rtxt1.ForeColor = System.Drawing.Color.Red;
		this.rtxt1.Location = new System.Drawing.Point(0, 4);
		this.rtxt1.Margin = new System.Windows.Forms.Padding(2);
		this.rtxt1.Name = "rtxt1";
		this.rtxt1.Size = new System.Drawing.Size(959, 95);
		this.rtxt1.TabIndex = 0;
		this.rtxt1.Text = "1.默认联动通达信,同花顺,大智慧，可同时联动，不用设置；在“设置”里设置调用通达信券商版。\n2.鼠标停留，会显示功能提示。所有表格都单击 双击 右键  ，不同表格会有不同功能。\n";
		this.tabControl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.tabControl1.Controls.Add(this.tabPage1);
		this.tabControl1.Controls.Add(this.tabPage2);
		this.tabControl1.Controls.Add(this.tabPage4);
		this.tabControl1.Controls.Add(this.tabPage5);
		this.tabControl1.Controls.Add(this.tabPage6);
		this.tabControl1.Controls.Add(this.tabPage7);
		this.tabControl1.Controls.Add(this.tabPage8);
		this.tabControl1.Controls.Add(this.tabPage_0);
		this.tabControl1.Controls.Add(this.tabPage_1);
		this.tabControl1.Controls.Add(this.tabPage_2);
		this.tabControl1.Controls.Add(this.tabPage_3);
		this.tabControl1.Controls.Add(this.tabPage_4);
		this.tabControl1.Controls.Add(this.tabPage9);
		this.tabControl1.Controls.Add(this.tabPage3);
		this.tabControl1.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.tabControl1.ImeMode = System.Windows.Forms.ImeMode.Disable;
		this.tabControl1.ItemSize = new System.Drawing.Size(92, 28);
		this.tabControl1.Location = new System.Drawing.Point(0, 42);
		this.tabControl1.Margin = new System.Windows.Forms.Padding(2);
		this.tabControl1.Name = "tabControl1";
		this.tabControl1.SelectedIndex = 0;
		this.tabControl1.Size = new System.Drawing.Size(1151, 565);
		this.tabControl1.TabIndex = 3;
		this.tabControl1.SelectedIndexChanged += new System.EventHandler(tabControl1_SelectedIndexChanged);
		this.tabControl1.DoubleClick += new System.EventHandler(tabControl1_DoubleClick);
		this.tabPage_0.Controls.Add(this.groupPanel1);
		this.tabPage_0.Controls.Add(this.panelEx2);
		this.tabPage_0.Location = new System.Drawing.Point(4, 32);
		this.tabPage_0.Margin = new System.Windows.Forms.Padding(2);
		this.tabPage_0.Name = "tabPage10";
		this.tabPage_0.Padding = new System.Windows.Forms.Padding(2);
		this.tabPage_0.Size = new System.Drawing.Size(1143, 529);
		this.tabPage_0.TabIndex = 9;
		this.tabPage_0.Text = "封板进级统计";
		this.tabPage_0.UseVisualStyleBackColor = true;
		this.groupPanel1.CanvasColor = System.Drawing.SystemColors.Control;
		this.groupPanel1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
		((System.Windows.Forms.Control)this.groupPanel1).Controls.Add(this.labelX13);
		((System.Windows.Forms.Control)this.groupPanel1).Controls.Add(this.radioButton7);
		((System.Windows.Forms.Control)this.groupPanel1).Controls.Add(this.radioButton6);
		((System.Windows.Forms.Control)this.groupPanel1).Controls.Add(this.buttonX_3);
		((System.Windows.Forms.Control)this.groupPanel1).Controls.Add(this.labelX12);
		((System.Windows.Forms.Control)this.groupPanel1).Controls.Add(this.labelX11);
		((System.Windows.Forms.Control)this.groupPanel1).Controls.Add(this.textBoxX_1);
		((System.Windows.Forms.Control)this.groupPanel1).Controls.Add(this.textBoxX_2);
		((System.Windows.Forms.Control)this.groupPanel1).Controls.Add(this.textBoxX_3);
		((System.Windows.Forms.Control)this.groupPanel1).Controls.Add(this.textBoxX_4);
		((System.Windows.Forms.Control)this.groupPanel1).Controls.Add(this.labelX10);
		((System.Windows.Forms.Control)this.groupPanel1).Controls.Add(this.labelX9);
		((System.Windows.Forms.Control)this.groupPanel1).Controls.Add(this.labelX8);
		((System.Windows.Forms.Control)this.groupPanel1).Controls.Add(this.labelX7);
		((System.Windows.Forms.Control)this.groupPanel1).Controls.Add(this.labelX6);
		((System.Windows.Forms.Control)this.groupPanel1).Controls.Add(this.labelX5);
		this.groupPanel1.DisabledBackColor = System.Drawing.Color.Empty;
		((System.Windows.Forms.Control)this.groupPanel1).Location = new System.Drawing.Point(882, 27);
		((System.Windows.Forms.Control)this.groupPanel1).Name = "groupPanel1";
		((System.Windows.Forms.Control)this.groupPanel1).Size = new System.Drawing.Size(253, 485);
		this.groupPanel1.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
		this.groupPanel1.Style.BackColorGradientAngle = 90;
		this.groupPanel1.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
		this.groupPanel1.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
		this.groupPanel1.Style.BorderBottomWidth = 1;
		this.groupPanel1.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
		this.groupPanel1.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
		this.groupPanel1.Style.BorderLeftWidth = 1;
		this.groupPanel1.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
		this.groupPanel1.Style.BorderRightWidth = 1;
		this.groupPanel1.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
		this.groupPanel1.Style.BorderTopWidth = 1;
		this.groupPanel1.Style.CornerDiameter = 4;
		this.groupPanel1.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
		this.groupPanel1.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
		this.groupPanel1.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
		this.groupPanel1.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
		this.groupPanel1.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		this.groupPanel1.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.groupPanel1).TabIndex = 4;
		((System.Windows.Forms.Control)this.groupPanel1).Text = "补仓计算器";
		this.labelX13.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.labelX13).Location = new System.Drawing.Point(23, 406);
		((System.Windows.Forms.Control)this.labelX13).Name = "labelX13";
		((System.Windows.Forms.Control)this.labelX13).Size = new System.Drawing.Size(183, 23);
		((System.Windows.Forms.Control)this.labelX13).TabIndex = 15;
		((System.Windows.Forms.Control)this.labelX13).Text = "未计算手续费税费等。";
		this.radioButton7.AutoSize = true;
		this.radioButton7.Location = new System.Drawing.Point(124, 38);
		this.radioButton7.Name = "radioButton7";
		this.radioButton7.Size = new System.Drawing.Size(47, 16);
		this.radioButton7.TabIndex = 14;
		this.radioButton7.Text = "减仓";
		this.radioButton7.UseVisualStyleBackColor = true;
		this.radioButton6.AutoSize = true;
		this.radioButton6.Checked = true;
		this.radioButton6.Location = new System.Drawing.Point(61, 38);
		this.radioButton6.Name = "radioButton6";
		this.radioButton6.Size = new System.Drawing.Size(47, 16);
		this.radioButton6.TabIndex = 13;
		this.radioButton6.TabStop = true;
		this.radioButton6.Text = "补仓";
		this.radioButton6.UseVisualStyleBackColor = true;
		((System.Windows.Forms.Control)this.buttonX_3).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.buttonX_3.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
		((System.Windows.Forms.Control)this.buttonX_3).Location = new System.Drawing.Point(78, 301);
		((System.Windows.Forms.Control)this.buttonX_3).Name = "buttonX13";
		((System.Windows.Forms.Control)this.buttonX_3).Size = new System.Drawing.Size(128, 38);
		this.buttonX_3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.buttonX_3).TabIndex = 12;
		((System.Windows.Forms.Control)this.buttonX_3).Text = "计算";
		((System.Windows.Forms.Control)this.buttonX_3).Click += new System.EventHandler(buttonX13_Click_2);
		this.labelX12.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.labelX12).Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		((System.Windows.Forms.Control)this.labelX12).ForeColor = System.Drawing.Color.Red;
		((System.Windows.Forms.Control)this.labelX12).Location = new System.Drawing.Point(106, 262);
		((System.Windows.Forms.Control)this.labelX12).Name = "labelX12";
		((System.Windows.Forms.Control)this.labelX12).Size = new System.Drawing.Size(100, 23);
		((System.Windows.Forms.Control)this.labelX12).TabIndex = 11;
		((System.Windows.Forms.Control)this.labelX12).Text = "0";
		this.labelX12.TextAlignment = System.Drawing.StringAlignment.Center;
		this.labelX11.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.labelX11).Location = new System.Drawing.Point(106, 224);
		((System.Windows.Forms.Control)this.labelX11).Name = "labelX11";
		((System.Windows.Forms.Control)this.labelX11).Size = new System.Drawing.Size(100, 23);
		((System.Windows.Forms.Control)this.labelX11).TabIndex = 10;
		((System.Windows.Forms.Control)this.labelX11).Text = "0";
		this.labelX11.TextAlignment = System.Drawing.StringAlignment.Center;
		this.textBoxX_1.Border.Class = "TextBoxBorder";
		this.textBoxX_1.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.textBoxX_1).Location = new System.Drawing.Point(106, 181);
		((System.Windows.Forms.Control)this.textBoxX_1).Name = "textBoxX5";
		this.textBoxX_1.PreventEnterBeep = true;
		((System.Windows.Forms.Control)this.textBoxX_1).Size = new System.Drawing.Size(100, 21);
		((System.Windows.Forms.Control)this.textBoxX_1).TabIndex = 9;
		((System.Windows.Forms.TextBox)this.textBoxX_1).TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		((System.Windows.Forms.Control)this.textBoxX_1).KeyPress += new System.Windows.Forms.KeyPressEventHandler(textBoxX5_KeyPress);
		this.textBoxX_2.Border.Class = "TextBoxBorder";
		this.textBoxX_2.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.textBoxX_2).Location = new System.Drawing.Point(106, 150);
		((System.Windows.Forms.Control)this.textBoxX_2).Name = "textBoxX4";
		this.textBoxX_2.PreventEnterBeep = true;
		((System.Windows.Forms.Control)this.textBoxX_2).Size = new System.Drawing.Size(100, 21);
		((System.Windows.Forms.Control)this.textBoxX_2).TabIndex = 8;
		((System.Windows.Forms.TextBox)this.textBoxX_2).TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		((System.Windows.Forms.Control)this.textBoxX_2).KeyPress += new System.Windows.Forms.KeyPressEventHandler(textBoxX4_KeyPress);
		this.textBoxX_3.Border.Class = "TextBoxBorder";
		this.textBoxX_3.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.textBoxX_3).Location = new System.Drawing.Point(106, 109);
		((System.Windows.Forms.Control)this.textBoxX_3).Name = "textBoxX3";
		this.textBoxX_3.PreventEnterBeep = true;
		((System.Windows.Forms.Control)this.textBoxX_3).Size = new System.Drawing.Size(100, 21);
		((System.Windows.Forms.Control)this.textBoxX_3).TabIndex = 7;
		((System.Windows.Forms.TextBox)this.textBoxX_3).TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		((System.Windows.Forms.Control)this.textBoxX_3).KeyPress += new System.Windows.Forms.KeyPressEventHandler(textBoxX3_KeyPress);
		this.textBoxX_4.Border.Class = "TextBoxBorder";
		this.textBoxX_4.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.textBoxX_4).Location = new System.Drawing.Point(106, 80);
		((System.Windows.Forms.Control)this.textBoxX_4).Name = "textBoxX2";
		this.textBoxX_4.PreventEnterBeep = true;
		((System.Windows.Forms.Control)this.textBoxX_4).Size = new System.Drawing.Size(100, 21);
		((System.Windows.Forms.Control)this.textBoxX_4).TabIndex = 6;
		((System.Windows.Forms.TextBox)this.textBoxX_4).TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		((System.Windows.Forms.Control)this.textBoxX_4).KeyPress += new System.Windows.Forms.KeyPressEventHandler(textBoxX2_KeyPress);
		this.labelX10.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.labelX10).Location = new System.Drawing.Point(36, 262);
		((System.Windows.Forms.Control)this.labelX10).Name = "labelX10";
		((System.Windows.Forms.Control)this.labelX10).Size = new System.Drawing.Size(75, 23);
		((System.Windows.Forms.Control)this.labelX10).TabIndex = 5;
		((System.Windows.Forms.Control)this.labelX10).Text = "补仓后成本";
		this.labelX9.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.labelX9).Location = new System.Drawing.Point(36, 224);
		((System.Windows.Forms.Control)this.labelX9).Name = "labelX9";
		((System.Windows.Forms.Control)this.labelX9).Size = new System.Drawing.Size(75, 23);
		((System.Windows.Forms.Control)this.labelX9).TabIndex = 4;
		((System.Windows.Forms.Control)this.labelX9).Text = "总股数";
		this.labelX8.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.labelX8).Location = new System.Drawing.Point(36, 183);
		((System.Windows.Forms.Control)this.labelX8).Name = "labelX8";
		((System.Windows.Forms.Control)this.labelX8).Size = new System.Drawing.Size(75, 23);
		((System.Windows.Forms.Control)this.labelX8).TabIndex = 3;
		((System.Windows.Forms.Control)this.labelX8).Text = "价格";
		this.labelX7.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.labelX7).Location = new System.Drawing.Point(36, 150);
		((System.Windows.Forms.Control)this.labelX7).Name = "labelX7";
		((System.Windows.Forms.Control)this.labelX7).Size = new System.Drawing.Size(75, 23);
		((System.Windows.Forms.Control)this.labelX7).TabIndex = 2;
		((System.Windows.Forms.Control)this.labelX7).Text = "补减股数";
		this.labelX6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.labelX6).Location = new System.Drawing.Point(36, 111);
		((System.Windows.Forms.Control)this.labelX6).Name = "labelX6";
		((System.Windows.Forms.Control)this.labelX6).Size = new System.Drawing.Size(75, 23);
		((System.Windows.Forms.Control)this.labelX6).TabIndex = 1;
		((System.Windows.Forms.Control)this.labelX6).Text = "持仓成本";
		this.labelX5.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.labelX5).Location = new System.Drawing.Point(36, 80);
		((System.Windows.Forms.Control)this.labelX5).Name = "labelX5";
		((System.Windows.Forms.Control)this.labelX5).Size = new System.Drawing.Size(75, 23);
		((System.Windows.Forms.Control)this.labelX5).TabIndex = 0;
		((System.Windows.Forms.Control)this.labelX5).Text = "持仓股数";
		this.panelEx2.CanvasColor = System.Drawing.SystemColors.Control;
		this.panelEx2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.panelEx2).Controls.Add(this.dataGridView2);
		((System.Windows.Forms.Control)this.panelEx2).Controls.Add(this.dataGridView1);
		((System.Windows.Forms.Control)this.panelEx2).Controls.Add(this.panelEx3);
		this.panelEx2.DisabledBackColor = System.Drawing.Color.Empty;
		((System.Windows.Forms.Control)this.panelEx2).Location = new System.Drawing.Point(29, 13);
		((System.Windows.Forms.Control)this.panelEx2).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)this.panelEx2).Name = "panelEx2";
		((System.Windows.Forms.Control)this.panelEx2).Size = new System.Drawing.Size(848, 499);
		this.panelEx2.Style.Alignment = System.Drawing.StringAlignment.Center;
		this.panelEx2.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
		this.panelEx2.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
		this.panelEx2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
		this.panelEx2.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
		this.panelEx2.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
		this.panelEx2.Style.GradientAngle = 90;
		((System.Windows.Forms.Control)this.panelEx2).TabIndex = 0;
		this.dataGridView2.AllowUserToAddRows = false;
		this.dataGridView2.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
		this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dataGridView2.ColumnHeadersVisible = false;
		this.dataGridView2.Columns.AddRange(this.Column75, this.Column76, this.Column77, this.Column78, this.Column79, this.Column80, this.Column81, this.Column82);
		dataGridViewCellStyle74.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		dataGridViewCellStyle74.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle74.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle74.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle74.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle74.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle74.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dataGridView2.DefaultCellStyle = dataGridViewCellStyle74;
		this.dataGridView2.GridColor = System.Drawing.SystemColors.Control;
		this.dataGridView2.Location = new System.Drawing.Point(14, 270);
		this.dataGridView2.Name = "dataGridView2";
		this.dataGridView2.RowHeadersVisible = false;
		this.dataGridView2.RowTemplate.Height = 23;
		this.dataGridView2.Size = new System.Drawing.Size(820, 215);
		this.dataGridView2.TabIndex = 8;
		this.dataGridView2.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dataGridView2_CellClick);
		this.Column75.HeaderText = "Column75";
		this.Column75.Name = "Column75";
		this.Column76.HeaderText = "Column76";
		this.Column76.Name = "Column76";
		this.Column77.HeaderText = "Column77";
		this.Column77.Name = "Column77";
		this.Column78.HeaderText = "Column78";
		this.Column78.Name = "Column78";
		this.Column79.HeaderText = "Column79";
		this.Column79.Name = "Column79";
		this.Column80.HeaderText = "Column80";
		this.Column80.Name = "Column80";
		this.Column81.HeaderText = "Column81";
		this.Column81.Name = "Column81";
		this.Column82.HeaderText = "Column82";
		this.Column82.Name = "Column82";
		this.dataGridView1.AllowUserToAddRows = false;
		this.dataGridView1.AllowUserToDeleteRows = false;
		dataGridViewCellStyle75.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
		this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle75;
		this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
		dataGridViewCellStyle76.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle76.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle76.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle76.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle76.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle76.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle76.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle76;
		this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle77.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle77.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle77.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle77.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle77.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle77.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle77.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle77;
		this.dataGridView1.Location = new System.Drawing.Point(14, 51);
		this.dataGridView1.Margin = new System.Windows.Forms.Padding(2);
		this.dataGridView1.Name = "dataGridView1";
		dataGridViewCellStyle78.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle78.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle78.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle78.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle78.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle78.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle78.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle78;
		this.dataGridView1.RowHeadersVisible = false;
		this.dataGridView1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
		dataGridViewCellStyle79.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle79;
		this.dataGridView1.RowTemplate.Height = 27;
		this.dataGridView1.Size = new System.Drawing.Size(820, 214);
		this.dataGridView1.TabIndex = 4;
		this.panelEx3.CanvasColor = System.Drawing.SystemColors.Control;
		this.panelEx3.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.panelEx3).Controls.Add(this.buttonX_4);
		((System.Windows.Forms.Control)this.panelEx3).Controls.Add(this.buttonX_5);
		((System.Windows.Forms.Control)this.panelEx3).Controls.Add(this.dateTimeInput2);
		((System.Windows.Forms.Control)this.panelEx3).Controls.Add(this.dateTimeInput1);
		((System.Windows.Forms.Control)this.panelEx3).Controls.Add(this.buttonX9);
		((System.Windows.Forms.Control)this.panelEx3).Controls.Add(this.buttonX8);
		((System.Windows.Forms.Control)this.panelEx3).Controls.Add(this.labelX3);
		((System.Windows.Forms.Control)this.panelEx3).Controls.Add(this.labelX2);
		this.panelEx3.DisabledBackColor = System.Drawing.Color.Empty;
		((System.Windows.Forms.Control)this.panelEx3).Location = new System.Drawing.Point(14, 14);
		((System.Windows.Forms.Control)this.panelEx3).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)this.panelEx3).Name = "panelEx3";
		((System.Windows.Forms.Control)this.panelEx3).Size = new System.Drawing.Size(820, 37);
		this.panelEx3.Style.Alignment = System.Drawing.StringAlignment.Center;
		this.panelEx3.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
		this.panelEx3.Style.BackColor2.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
		this.panelEx3.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
		this.panelEx3.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
		this.panelEx3.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
		this.panelEx3.Style.GradientAngle = 90;
		((System.Windows.Forms.Control)this.panelEx3).TabIndex = 0;
		((System.Windows.Forms.Control)this.buttonX_4).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.buttonX_4.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
		((System.Windows.Forms.Control)this.buttonX_4).Location = new System.Drawing.Point(490, 7);
		((System.Windows.Forms.Control)this.buttonX_4).Name = "buttonX15";
		((System.Windows.Forms.Control)this.buttonX_4).Size = new System.Drawing.Size(30, 23);
		this.buttonX_4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.buttonX_4).TabIndex = 7;
		((System.Windows.Forms.Control)this.buttonX_4).Text = ">";
		((System.Windows.Forms.Control)this.buttonX_4).Click += new System.EventHandler(buttonX15_Click_1);
		((System.Windows.Forms.Control)this.buttonX_5).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.buttonX_5.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
		((System.Windows.Forms.Control)this.buttonX_5).Location = new System.Drawing.Point(345, 7);
		((System.Windows.Forms.Control)this.buttonX_5).Name = "buttonX14";
		((System.Windows.Forms.Control)this.buttonX_5).Size = new System.Drawing.Size(30, 23);
		this.buttonX_5.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.buttonX_5).TabIndex = 6;
		((System.Windows.Forms.Control)this.buttonX_5).Text = "<";
		((System.Windows.Forms.Control)this.buttonX_5).Click += new System.EventHandler(buttonX14_Click_1);
		this.dateTimeInput2.BackgroundStyle.Class = "DateTimeInputBackground";
		this.dateTimeInput2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		this.dateTimeInput2.ButtonDropDown.Shortcut = DevComponents.DotNetBar.eShortcut.AltDown;
		this.dateTimeInput2.ButtonDropDown.Visible = true;
		this.dateTimeInput2.IsPopupCalendarOpen = false;
		((System.Windows.Forms.Control)this.dateTimeInput2).Location = new System.Drawing.Point(165, 8);
		((System.Windows.Forms.Control)this.dateTimeInput2).Margin = new System.Windows.Forms.Padding(2);
		this.dateTimeInput2.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		this.dateTimeInput2.MonthCalendar.CalendarDimensions = new System.Drawing.Size(1, 1);
		this.dateTimeInput2.MonthCalendar.ClearButtonVisible = true;
		this.dateTimeInput2.MonthCalendar.Colors.Weekend.BackColor = System.Drawing.Color.Gainsboro;
		this.dateTimeInput2.MonthCalendar.Colors.Weekend.TextColor = System.Drawing.Color.Gray;
		this.dateTimeInput2.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2;
		this.dateTimeInput2.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90;
		this.dateTimeInput2.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground;
		this.dateTimeInput2.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
		this.dateTimeInput2.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder;
		this.dateTimeInput2.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1;
		this.dateTimeInput2.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		this.dateTimeInput2.MonthCalendar.DisplayMonth = new System.DateTime(2021, 11, 1, 0, 0, 0, 0);
		this.dateTimeInput2.MonthCalendar.FirstDayOfWeek = System.DayOfWeek.Monday;
		this.dateTimeInput2.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
		this.dateTimeInput2.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90;
		this.dateTimeInput2.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
		this.dateTimeInput2.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		this.dateTimeInput2.MonthCalendar.TodayButtonVisible = true;
		((System.Windows.Forms.Control)this.dateTimeInput2).Name = "dateTimeInput2";
		((System.Windows.Forms.Control)this.dateTimeInput2).Size = new System.Drawing.Size(108, 21);
		this.dateTimeInput2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.dateTimeInput2).TabIndex = 5;
		this.dateTimeInput1.BackgroundStyle.Class = "DateTimeInputBackground";
		this.dateTimeInput1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		this.dateTimeInput1.ButtonDropDown.Shortcut = DevComponents.DotNetBar.eShortcut.AltDown;
		this.dateTimeInput1.ButtonDropDown.Visible = true;
		this.dateTimeInput1.IsPopupCalendarOpen = false;
		((System.Windows.Forms.Control)this.dateTimeInput1).Location = new System.Drawing.Point(379, 8);
		((System.Windows.Forms.Control)this.dateTimeInput1).Margin = new System.Windows.Forms.Padding(2);
		this.dateTimeInput1.MonthCalendar.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		this.dateTimeInput1.MonthCalendar.CalendarDimensions = new System.Drawing.Size(1, 1);
		this.dateTimeInput1.MonthCalendar.ClearButtonVisible = true;
		this.dateTimeInput1.MonthCalendar.Colors.Weekend.BackColor = System.Drawing.Color.Gainsboro;
		this.dateTimeInput1.MonthCalendar.Colors.Weekend.TextColor = System.Drawing.Color.Gray;
		this.dateTimeInput1.MonthCalendar.CommandsBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground2;
		this.dateTimeInput1.MonthCalendar.CommandsBackgroundStyle.BackColorGradientAngle = 90;
		this.dateTimeInput1.MonthCalendar.CommandsBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarBackground;
		this.dateTimeInput1.MonthCalendar.CommandsBackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
		this.dateTimeInput1.MonthCalendar.CommandsBackgroundStyle.BorderTopColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.BarDockedBorder;
		this.dateTimeInput1.MonthCalendar.CommandsBackgroundStyle.BorderTopWidth = 1;
		this.dateTimeInput1.MonthCalendar.CommandsBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		this.dateTimeInput1.MonthCalendar.DisplayMonth = new System.DateTime(2021, 11, 1, 0, 0, 0, 0);
		this.dateTimeInput1.MonthCalendar.FirstDayOfWeek = System.DayOfWeek.Monday;
		this.dateTimeInput1.MonthCalendar.NavigationBackgroundStyle.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
		this.dateTimeInput1.MonthCalendar.NavigationBackgroundStyle.BackColorGradientAngle = 90;
		this.dateTimeInput1.MonthCalendar.NavigationBackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
		this.dateTimeInput1.MonthCalendar.NavigationBackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		this.dateTimeInput1.MonthCalendar.TodayButtonVisible = true;
		this.dateTimeInput1.MonthCalendar.WeekOfYearRule = System.Globalization.CalendarWeekRule.FirstFullWeek;
		((System.Windows.Forms.Control)this.dateTimeInput1).Name = "dateTimeInput1";
		((System.Windows.Forms.Control)this.dateTimeInput1).Size = new System.Drawing.Size(108, 21);
		this.dateTimeInput1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.dateTimeInput1).TabIndex = 4;
		this.dateTimeInput1.ValueChanged += new System.EventHandler(dateTimeInput1_ValueChanged);
		((System.Windows.Forms.Control)this.dateTimeInput1).Click += new System.EventHandler(dateTimeInput1_Click);
		((System.Windows.Forms.Control)this.buttonX9).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.buttonX9.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
		((System.Windows.Forms.Control)this.buttonX9).Location = new System.Drawing.Point(650, 3);
		((System.Windows.Forms.Control)this.buttonX9).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)this.buttonX9).Name = "buttonX9";
		((System.Windows.Forms.Control)this.buttonX9).Size = new System.Drawing.Size(70, 29);
		this.buttonX9.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.buttonX9).TabIndex = 3;
		((System.Windows.Forms.Control)this.buttonX9).Text = "开始统计";
		((System.Windows.Forms.Control)this.buttonX9).Click += new System.EventHandler(buttonX9_Click_1);
		((System.Windows.Forms.Control)this.buttonX8).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.buttonX8.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
		((System.Windows.Forms.Control)this.buttonX8).Location = new System.Drawing.Point(562, 3);
		((System.Windows.Forms.Control)this.buttonX8).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)this.buttonX8).Name = "buttonX8";
		((System.Windows.Forms.Control)this.buttonX8).Size = new System.Drawing.Size(70, 29);
		this.buttonX8.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.buttonX8).TabIndex = 2;
		((System.Windows.Forms.Control)this.buttonX8).Text = "导出EXCEL";
		((System.Windows.Forms.Control)this.buttonX8).Click += new System.EventHandler(buttonX8_Click_1);
		((System.Windows.Forms.Control)this.labelX3).AutoSize = true;
		this.labelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.labelX3).Location = new System.Drawing.Point(315, 10);
		((System.Windows.Forms.Control)this.labelX3).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)this.labelX3).Name = "labelX3";
		((System.Windows.Forms.Control)this.labelX3).Size = new System.Drawing.Size(31, 18);
		((System.Windows.Forms.Control)this.labelX3).TabIndex = 1;
		((System.Windows.Forms.Control)this.labelX3).Text = "今日";
		((System.Windows.Forms.Control)this.labelX2).AutoSize = true;
		this.labelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.labelX2).Location = new System.Drawing.Point(132, 10);
		((System.Windows.Forms.Control)this.labelX2).Margin = new System.Windows.Forms.Padding(2);
		((System.Windows.Forms.Control)this.labelX2).Name = "labelX2";
		((System.Windows.Forms.Control)this.labelX2).Size = new System.Drawing.Size(31, 18);
		((System.Windows.Forms.Control)this.labelX2).TabIndex = 0;
		((System.Windows.Forms.Control)this.labelX2).Text = "昨日";
		this.tabPage_1.Controls.Add(this.toolStrip1);
		this.tabPage_1.Controls.Add(this.webBrowser9);
		this.tabPage_1.Location = new System.Drawing.Point(4, 32);
		this.tabPage_1.Margin = new System.Windows.Forms.Padding(2);
		this.tabPage_1.Name = "tabPage11";
		this.tabPage_1.Padding = new System.Windows.Forms.Padding(2);
		this.tabPage_1.Size = new System.Drawing.Size(1143, 529);
		this.tabPage_1.TabIndex = 10;
		this.tabPage_1.Text = "盘前新闻";
		this.tabPage_1.UseVisualStyleBackColor = true;
		this.toolStrip1.AutoSize = false;
		this.toolStrip1.BackColor = System.Drawing.Color.Firebrick;
		this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[17]
		{
			this.toolStripTextBox1, this.toolStripButton15, this.toolStripSeparator2, this.toolStripButton1, this.toolStripButton2, this.toolStripButton3, this.toolStripButton4, this.toolStripSeparator1, this.toolStripButton5, this.toolStripButton6,
			this.toolStripButton7, this.toolStripButton11, this.toolStripButton12, this.toolStripButton13, this.toolStripButton14, this.toolStripButton16, this.toolStripButton17
		});
		this.toolStrip1.Location = new System.Drawing.Point(2, 2);
		this.toolStrip1.Name = "toolStrip1";
		this.toolStrip1.Size = new System.Drawing.Size(1139, 36);
		this.toolStrip1.TabIndex = 17;
		this.toolStrip1.Text = "toolStrip1";
		this.toolStripTextBox1.AutoSize = false;
		this.toolStripTextBox1.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f);
		this.toolStripTextBox1.Name = "toolStripTextBox1";
		this.toolStripTextBox1.Size = new System.Drawing.Size(160, 23);
		this.toolStripTextBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(toolStripTextBox1_KeyDown);
		this.toolStripTextBox1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(toolStripTextBox1_KeyPress);
		this.toolStripButton15.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.toolStripButton15.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.toolStripButton15.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
		this.toolStripButton15.Image = (System.Drawing.Image)resources.GetObject("toolStripButton15.Image");
		this.toolStripButton15.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.toolStripButton15.Name = "toolStripButton15";
		this.toolStripButton15.Size = new System.Drawing.Size(44, 33);
		this.toolStripButton15.Text = "前  往";
		this.toolStripButton15.Click += new System.EventHandler(toolStripButton15_Click);
		this.toolStripSeparator2.Name = "toolStripSeparator2";
		this.toolStripSeparator2.Size = new System.Drawing.Size(6, 36);
		this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.toolStripButton1.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.toolStripButton1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
		this.toolStripButton1.Image = (System.Drawing.Image)resources.GetObject("toolStripButton1.Image");
		this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.toolStripButton1.Name = "toolStripButton1";
		this.toolStripButton1.Size = new System.Drawing.Size(36, 33);
		this.toolStripButton1.Text = "后退";
		this.toolStripButton1.Click += new System.EventHandler(toolStripButton1_Click);
		this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.toolStripButton2.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.toolStripButton2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
		this.toolStripButton2.Image = (System.Drawing.Image)resources.GetObject("toolStripButton2.Image");
		this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.toolStripButton2.Name = "toolStripButton2";
		this.toolStripButton2.Size = new System.Drawing.Size(36, 33);
		this.toolStripButton2.Text = "前进";
		this.toolStripButton2.Click += new System.EventHandler(toolStripButton2_Click);
		this.toolStripButton3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.toolStripButton3.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.toolStripButton3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
		this.toolStripButton3.Image = (System.Drawing.Image)resources.GetObject("toolStripButton3.Image");
		this.toolStripButton3.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.toolStripButton3.Name = "toolStripButton3";
		this.toolStripButton3.Size = new System.Drawing.Size(36, 33);
		this.toolStripButton3.Text = "刷新";
		this.toolStripButton3.Click += new System.EventHandler(toolStripButton3_Click);
		this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.toolStripButton4.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.toolStripButton4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
		this.toolStripButton4.Image = (System.Drawing.Image)resources.GetObject("toolStripButton4.Image");
		this.toolStripButton4.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.toolStripButton4.Name = "toolStripButton4";
		this.toolStripButton4.Size = new System.Drawing.Size(36, 33);
		this.toolStripButton4.Text = "主页";
		this.toolStripButton4.Click += new System.EventHandler(toolStripButton4_Click);
		this.toolStripSeparator1.Name = "toolStripSeparator1";
		this.toolStripSeparator1.Size = new System.Drawing.Size(6, 36);
		this.toolStripButton5.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.toolStripButton5.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.toolStripButton5.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
		this.toolStripButton5.Image = (System.Drawing.Image)resources.GetObject("toolStripButton5.Image");
		this.toolStripButton5.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.toolStripButton5.Name = "toolStripButton5";
		this.toolStripButton5.Size = new System.Drawing.Size(72, 33);
		this.toolStripButton5.Text = "机会早知道";
		this.toolStripButton5.Click += new System.EventHandler(toolStripButton5_Click);
		this.toolStripButton6.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.toolStripButton6.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.toolStripButton6.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
		this.toolStripButton6.Image = (System.Drawing.Image)resources.GetObject("toolStripButton6.Image");
		this.toolStripButton6.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.toolStripButton6.Name = "toolStripButton6";
		this.toolStripButton6.Size = new System.Drawing.Size(60, 33);
		this.toolStripButton6.Text = "维赛早餐";
		this.toolStripButton6.Click += new System.EventHandler(toolStripButton6_Click);
		this.toolStripButton7.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.toolStripButton7.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.toolStripButton7.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
		this.toolStripButton7.Image = (System.Drawing.Image)resources.GetObject("toolStripButton7.Image");
		this.toolStripButton7.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.toolStripButton7.Name = "toolStripButton7";
		this.toolStripButton7.Size = new System.Drawing.Size(60, 33);
		this.toolStripButton7.Text = "今日攻略";
		this.toolStripButton7.Click += new System.EventHandler(toolStripButton7_Click);
		this.toolStripButton11.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.toolStripButton11.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.toolStripButton11.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
		this.toolStripButton11.Image = (System.Drawing.Image)resources.GetObject("toolStripButton11.Image");
		this.toolStripButton11.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.toolStripButton11.Name = "toolStripButton11";
		this.toolStripButton11.Size = new System.Drawing.Size(48, 33);
		this.toolStripButton11.Text = "财联社";
		this.toolStripButton11.Click += new System.EventHandler(toolStripButton11_Click);
		this.toolStripButton12.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.toolStripButton12.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.toolStripButton12.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
		this.toolStripButton12.Image = (System.Drawing.Image)resources.GetObject("toolStripButton12.Image");
		this.toolStripButton12.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.toolStripButton12.Name = "toolStripButton12";
		this.toolStripButton12.Size = new System.Drawing.Size(60, 33);
		this.toolStripButton12.Text = "大盘分析";
		this.toolStripButton12.Click += new System.EventHandler(toolStripButton12_Click);
		this.toolStripButton13.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.toolStripButton13.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.toolStripButton13.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
		this.toolStripButton13.Image = (System.Drawing.Image)resources.GetObject("toolStripButton13.Image");
		this.toolStripButton13.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.toolStripButton13.Name = "toolStripButton13";
		this.toolStripButton13.Size = new System.Drawing.Size(60, 33);
		this.toolStripButton13.Text = "投资日历";
		this.toolStripButton13.Click += new System.EventHandler(toolStripButton13_Click);
		this.toolStripButton14.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.toolStripButton14.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.toolStripButton14.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
		this.toolStripButton14.Image = (System.Drawing.Image)resources.GetObject("toolStripButton14.Image");
		this.toolStripButton14.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.toolStripButton14.Name = "toolStripButton14";
		this.toolStripButton14.Size = new System.Drawing.Size(60, 33);
		this.toolStripButton14.Text = "今日股市";
		this.toolStripButton14.Click += new System.EventHandler(toolStripButton14_Click);
		this.toolStripButton16.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.toolStripButton16.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.toolStripButton16.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
		this.toolStripButton16.Image = (System.Drawing.Image)resources.GetObject("toolStripButton16.Image");
		this.toolStripButton16.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.toolStripButton16.Name = "toolStripButton16";
		this.toolStripButton16.Size = new System.Drawing.Size(60, 33);
		this.toolStripButton16.Text = "深证互动";
		this.toolStripButton16.Click += new System.EventHandler(toolStripButton16_Click);
		this.toolStripButton17.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.toolStripButton17.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.toolStripButton17.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
		this.toolStripButton17.Image = (System.Drawing.Image)resources.GetObject("toolStripButton17.Image");
		this.toolStripButton17.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.toolStripButton17.Name = "toolStripButton17";
		this.toolStripButton17.Size = new System.Drawing.Size(60, 33);
		this.toolStripButton17.Text = "上证互动";
		this.toolStripButton17.Click += new System.EventHandler(toolStripButton17_Click);
		this.webBrowser9.AllowWebBrowserDrop = false;
		this.webBrowser9.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.webBrowser9.IsWebBrowserContextMenuEnabled = false;
		this.webBrowser9.Location = new System.Drawing.Point(2, 29);
		this.webBrowser9.Margin = new System.Windows.Forms.Padding(2);
		this.webBrowser9.MinimumSize = new System.Drawing.Size(15, 16);
		this.webBrowser9.Name = "webBrowser9";
		this.webBrowser9.ScriptErrorsSuppressed = true;
		this.webBrowser9.Size = new System.Drawing.Size(1139, 490);
		this.webBrowser9.TabIndex = 0;
		this.webBrowser9.WebBrowserShortcutsEnabled = false;
		this.webBrowser9.DocumentCompleted += new System.Windows.Forms.WebBrowserDocumentCompletedEventHandler(webBrowser9_DocumentCompleted);
		this.webBrowser9.Navigated += new System.Windows.Forms.WebBrowserNavigatedEventHandler(webBrowser9_Navigated);
		this.webBrowser9.NewWindow += new System.ComponentModel.CancelEventHandler(webBrowser9_NewWindow);
		this.tabPage_2.Controls.Add(this.splitContainer7);
		this.tabPage_2.Location = new System.Drawing.Point(4, 32);
		this.tabPage_2.Name = "tabPage12";
		this.tabPage_2.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage_2.Size = new System.Drawing.Size(1143, 529);
		this.tabPage_2.TabIndex = 11;
		this.tabPage_2.Text = "TDX板块周期表";
		this.tabPage_2.UseVisualStyleBackColor = true;
		this.splitContainer7.Dock = System.Windows.Forms.DockStyle.Fill;
		this.splitContainer7.Location = new System.Drawing.Point(3, 3);
		this.splitContainer7.Name = "splitContainer7";
		this.splitContainer7.Orientation = System.Windows.Forms.Orientation.Horizontal;
		this.splitContainer7.Panel1.Controls.Add(this.buttonX_0);
		this.splitContainer7.Panel2.AutoScroll = true;
		this.splitContainer7.Panel2.Controls.Add(this.webBrowser10);
		this.splitContainer7.Size = new System.Drawing.Size(1137, 523);
		this.splitContainer7.SplitterDistance = 58;
		this.splitContainer7.TabIndex = 0;
		((System.Windows.Forms.Control)this.buttonX_0).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		this.buttonX_0.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
		((System.Windows.Forms.Control)this.buttonX_0).Location = new System.Drawing.Point(856, 3);
		((System.Windows.Forms.Control)this.buttonX_0).Name = "buttonX11";
		((System.Windows.Forms.Control)this.buttonX_0).Size = new System.Drawing.Size(75, 34);
		this.buttonX_0.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.buttonX_0).TabIndex = 0;
		((System.Windows.Forms.Control)this.buttonX_0).Text = "刷新";
		((System.Windows.Forms.Control)this.buttonX_0).Click += new System.EventHandler(buttonX11_Click);
		this.webBrowser10.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.webBrowser10.Location = new System.Drawing.Point(5, 3);
		this.webBrowser10.MinimumSize = new System.Drawing.Size(20, 20);
		this.webBrowser10.Name = "webBrowser10";
		this.webBrowser10.ScriptErrorsSuppressed = true;
		this.webBrowser10.ScrollBarsEnabled = false;
		this.webBrowser10.Size = new System.Drawing.Size(1127, 455);
		this.webBrowser10.TabIndex = 0;
		this.webBrowser10.DocumentCompleted += new System.Windows.Forms.WebBrowserDocumentCompletedEventHandler(webBrowser10_DocumentCompleted);
		this.tabPage_3.Controls.Add(this.button34);
		this.tabPage_3.Controls.Add(this.checkBoxX_0);
		this.tabPage_3.Controls.Add(this.label4);
		this.tabPage_3.Controls.Add(this.splitContainer8);
		this.tabPage_3.Controls.Add(this.buttonX_1);
		this.tabPage_3.Controls.Add(this.buttonX_2);
		this.tabPage_3.Location = new System.Drawing.Point(4, 32);
		this.tabPage_3.Name = "tabPage13";
		this.tabPage_3.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage_3.Size = new System.Drawing.Size(1143, 529);
		this.tabPage_3.TabIndex = 12;
		this.tabPage_3.Text = "开盘啦涨停分析";
		this.tabPage_3.UseVisualStyleBackColor = true;
		this.button34.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button34.Location = new System.Drawing.Point(591, 8);
		this.button34.Name = "button34";
		this.button34.Size = new System.Drawing.Size(96, 23);
		this.button34.TabIndex = 5;
		this.button34.Text = "标记通达信";
		this.button34.UseVisualStyleBackColor = true;
		this.button34.Click += new System.EventHandler(button34_Click);
		this.checkBoxX_0.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.checkBoxX_0).Location = new System.Drawing.Point(704, 8);
		((System.Windows.Forms.Control)this.checkBoxX_0).Name = "checkBoxX1";
		((System.Windows.Forms.Control)this.checkBoxX_0).Size = new System.Drawing.Size(100, 23);
		this.checkBoxX_0.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.checkBoxX_0).TabIndex = 4;
		((System.Windows.Forms.Control)this.checkBoxX_0).Text = "不复盘ST";
		this.checkBoxX_0.CheckedChanged += new System.EventHandler(checkBoxX1_CheckedChanged);
		this.label4.AutoSize = true;
		this.label4.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.label4.ForeColor = System.Drawing.Color.Red;
		this.label4.Location = new System.Drawing.Point(37, 11);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(315, 19);
		this.label4.TabIndex = 3;
		this.label4.Text = "注意：数据要到16:30点后龙虎榜更新才有数据。\r\n";
		this.splitContainer8.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.splitContainer8.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
		this.splitContainer8.Location = new System.Drawing.Point(3, 37);
		this.splitContainer8.Name = "splitContainer8";
		this.splitContainer8.Orientation = System.Windows.Forms.Orientation.Horizontal;
		this.splitContainer8.Panel1.Controls.Add(this.splitContainer9);
		this.splitContainer8.Panel2.Controls.Add(this.ritBox1);
		this.splitContainer8.Size = new System.Drawing.Size(1134, 486);
		this.splitContainer8.SplitterDistance = 381;
		this.splitContainer8.TabIndex = 2;
		this.splitContainer9.Dock = System.Windows.Forms.DockStyle.Fill;
		this.splitContainer9.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
		this.splitContainer9.Location = new System.Drawing.Point(0, 0);
		this.splitContainer9.Name = "splitContainer9";
		this.splitContainer9.Panel1.Controls.Add(this.dgv11);
		this.splitContainer9.Panel2.Controls.Add(this.dgv12);
		this.splitContainer9.Size = new System.Drawing.Size(1134, 381);
		this.splitContainer9.SplitterDistance = 908;
		this.splitContainer9.TabIndex = 0;
		this.dgv11.AllowUserToAddRows = false;
		dataGridViewCellStyle80.BackColor = System.Drawing.SystemColors.Control;
		this.dgv11.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle80;
		this.dgv11.BackgroundColor = System.Drawing.SystemColors.Control;
		this.dgv11.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgv11.Columns.AddRange(this.Column63, this.Column64, this.Column65, this.Column66, this.Column67, this.Column68, this.Column69, this.Column70, this.Column71, this.Column72);
		this.dgv11.Dock = System.Windows.Forms.DockStyle.Fill;
		this.dgv11.Location = new System.Drawing.Point(0, 0);
		this.dgv11.Name = "dgv11";
		this.dgv11.ReadOnly = true;
		this.dgv11.RowTemplate.Height = 23;
		this.dgv11.Size = new System.Drawing.Size(908, 381);
		this.dgv11.TabIndex = 0;
		this.dgv11.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv11_CellClick);
		this.dgv11.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv11_CellDoubleClick);
		this.dgv11.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(dgv11_RowPostPaint);
		this.Column63.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle81.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column63.DefaultCellStyle = dataGridViewCellStyle81;
		this.Column63.HeaderText = "代码";
		this.Column63.Name = "Column63";
		this.Column63.ReadOnly = true;
		this.Column63.Width = 54;
		dataGridViewCellStyle82.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column64.DefaultCellStyle = dataGridViewCellStyle82;
		this.Column64.HeaderText = "名称";
		this.Column64.Name = "Column64";
		this.Column64.ReadOnly = true;
		this.Column65.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle83.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle83.Format = "T";
		dataGridViewCellStyle83.NullValue = null;
		this.Column65.DefaultCellStyle = dataGridViewCellStyle83;
		this.Column65.HeaderText = "涨停时间";
		this.Column65.Name = "Column65";
		this.Column65.ReadOnly = true;
		this.Column65.Width = 78;
		this.Column66.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle84.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column66.DefaultCellStyle = dataGridViewCellStyle84;
		this.Column66.HeaderText = "几天几板";
		this.Column66.Name = "Column66";
		this.Column66.ReadOnly = true;
		this.Column66.Width = 78;
		this.Column67.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle85.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column67.DefaultCellStyle = dataGridViewCellStyle85;
		this.Column67.HeaderText = "主力净额";
		this.Column67.Name = "Column67";
		this.Column67.ReadOnly = true;
		this.Column67.Width = 78;
		this.Column68.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle86.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column68.DefaultCellStyle = dataGridViewCellStyle86;
		this.Column68.HeaderText = "成交额";
		this.Column68.Name = "Column68";
		this.Column68.ReadOnly = true;
		this.Column68.Width = 66;
		this.Column69.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle87.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column69.DefaultCellStyle = dataGridViewCellStyle87;
		this.Column69.HeaderText = "换手";
		this.Column69.Name = "Column69";
		this.Column69.ReadOnly = true;
		this.Column69.Width = 54;
		this.Column70.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle88.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column70.DefaultCellStyle = dataGridViewCellStyle88;
		this.Column70.HeaderText = "实际流通";
		this.Column70.Name = "Column70";
		this.Column70.ReadOnly = true;
		this.Column70.Width = 78;
		this.Column71.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle89.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column71.DefaultCellStyle = dataGridViewCellStyle89;
		this.Column71.HeaderText = "涨停原因";
		this.Column71.Name = "Column71";
		this.Column71.ReadOnly = true;
		this.Column71.Width = 78;
		this.Column72.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		this.Column72.HeaderText = "涨停分析";
		this.Column72.Name = "Column72";
		this.Column72.ReadOnly = true;
		this.Column72.Width = 78;
		this.dgv12.AllowUserToAddRows = false;
		dataGridViewCellStyle90.BackColor = System.Drawing.SystemColors.Control;
		this.dgv12.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle90;
		this.dgv12.BackgroundColor = System.Drawing.SystemColors.Control;
		this.dgv12.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgv12.Columns.AddRange(this.Column73, this.Column74);
		this.dgv12.Dock = System.Windows.Forms.DockStyle.Fill;
		this.dgv12.Location = new System.Drawing.Point(0, 0);
		this.dgv12.Name = "dgv12";
		this.dgv12.ReadOnly = true;
		this.dgv12.RowTemplate.Height = 23;
		this.dgv12.Size = new System.Drawing.Size(222, 381);
		this.dgv12.TabIndex = 0;
		this.dgv12.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv12_CellClick);
		this.dgv12.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgv12_CellDoubleClick);
		this.dgv12.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(dgv12_RowPostPaint);
		this.Column73.HeaderText = "板块";
		this.Column73.Name = "Column73";
		this.Column73.ReadOnly = true;
		this.Column74.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		this.Column74.HeaderText = "数量";
		this.Column74.Name = "Column74";
		this.Column74.ReadOnly = true;
		this.Column74.Width = 54;
		this.ritBox1.BackgroundStyle.Class = "RichTextBoxBorder";
		this.ritBox1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
		((System.Windows.Forms.Control)this.ritBox1).Dock = System.Windows.Forms.DockStyle.Fill;
		((System.Windows.Forms.Control)this.ritBox1).Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		((System.Windows.Forms.Control)this.ritBox1).ForeColor = System.Drawing.Color.Red;
		((System.Windows.Forms.Control)this.ritBox1).Location = new System.Drawing.Point(0, 0);
		((System.Windows.Forms.Control)this.ritBox1).Name = "ritBox1";
		this.ritBox1.Rtf = resources.GetString("ritBox1.Rtf");
		((System.Windows.Forms.Control)this.ritBox1).Size = new System.Drawing.Size(1134, 101);
		((System.Windows.Forms.Control)this.ritBox1).TabIndex = 0;
		((System.Windows.Forms.Control)this.buttonX_1).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		((System.Windows.Forms.Control)this.buttonX_1).Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.buttonX_1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
		((System.Windows.Forms.Control)this.buttonX_1).Location = new System.Drawing.Point(931, 8);
		((System.Windows.Forms.Control)this.buttonX_1).Name = "buttonX12";
		((System.Windows.Forms.Control)this.buttonX_1).Size = new System.Drawing.Size(75, 23);
		this.buttonX_1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.buttonX_1).TabIndex = 1;
		((System.Windows.Forms.Control)this.buttonX_1).Text = "导出EXCEL";
		((System.Windows.Forms.Control)this.buttonX_1).Click += new System.EventHandler(buttonX12_Click_1);
		((System.Windows.Forms.Control)this.buttonX_2).AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
		((System.Windows.Forms.Control)this.buttonX_2).Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.buttonX_2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
		((System.Windows.Forms.Control)this.buttonX_2).Location = new System.Drawing.Point(831, 8);
		((System.Windows.Forms.Control)this.buttonX_2).Name = "buttonX10";
		((System.Windows.Forms.Control)this.buttonX_2).Size = new System.Drawing.Size(75, 23);
		this.buttonX_2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
		((System.Windows.Forms.Control)this.buttonX_2).TabIndex = 0;
		((System.Windows.Forms.Control)this.buttonX_2).Text = "开盘啦复盘";
		((System.Windows.Forms.Control)this.buttonX_2).Click += new System.EventHandler(buttonX10_Click_2);
		this.tabPage_4.Controls.Add(this.button31);
		this.tabPage_4.Controls.Add(this.textBox4);
		this.tabPage_4.Controls.Add(this.Hdgv6);
		this.tabPage_4.Controls.Add(this.Hdgv5);
		this.tabPage_4.Controls.Add(this.Hdgv4);
		this.tabPage_4.Controls.Add(this.Hdgv3);
		this.tabPage_4.Controls.Add(this.Hdgv2);
		this.tabPage_4.Controls.Add(this.button27);
		this.tabPage_4.Controls.Add(this.button26);
		this.tabPage_4.Controls.Add(this.dateTimePicker1);
		this.tabPage_4.Controls.Add(this.button24);
		this.tabPage_4.Controls.Add(this.Hdgv1);
		this.tabPage_4.Controls.Add(this.label10);
		this.tabPage_4.Controls.Add(this.label9);
		this.tabPage_4.Controls.Add(this.label8);
		this.tabPage_4.Controls.Add(this.label7);
		this.tabPage_4.Controls.Add(this.label6);
		this.tabPage_4.Location = new System.Drawing.Point(4, 32);
		this.tabPage_4.Name = "tabPage14";
		this.tabPage_4.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage_4.Size = new System.Drawing.Size(1143, 529);
		this.tabPage_4.TabIndex = 13;
		this.tabPage_4.Text = "游资龙虎榜";
		this.tabPage_4.UseVisualStyleBackColor = true;
		this.button31.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button31.Location = new System.Drawing.Point(427, 10);
		this.button31.Name = "button31";
		this.button31.Size = new System.Drawing.Size(75, 23);
		this.button31.TabIndex = 17;
		this.button31.Text = "查找";
		this.button31.UseVisualStyleBackColor = true;
		this.textBox4.Location = new System.Drawing.Point(324, 11);
		this.textBox4.Name = "textBox4";
		this.textBox4.Size = new System.Drawing.Size(100, 21);
		this.textBox4.TabIndex = 16;
		this.textBox4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.textBox4.Click += new System.EventHandler(textBox4_Click);
		this.textBox4.KeyPress += new System.Windows.Forms.KeyPressEventHandler(textBox4_KeyPress);
		this.Hdgv6.AllowUserToAddRows = false;
		this.Hdgv6.AllowUserToDeleteRows = false;
		this.Hdgv6.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
		dataGridViewCellStyle91.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle91.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle91.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle91.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle91.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle91.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle91.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.Hdgv6.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle91;
		this.Hdgv6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.Hdgv6.Columns.AddRange(this.dataGridViewTextBoxColumn30, this.dataGridViewTextBoxColumn31, this.dataGridViewTextBoxColumn32, this.dataGridViewTextBoxColumn33);
		dataGridViewCellStyle92.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle92.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle92.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle92.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle92.SelectionBackColor = System.Drawing.Color.DeepPink;
		dataGridViewCellStyle92.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle92.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.Hdgv6.DefaultCellStyle = dataGridViewCellStyle92;
		this.Hdgv6.Location = new System.Drawing.Point(761, 294);
		this.Hdgv6.Name = "Hdgv6";
		this.Hdgv6.ReadOnly = true;
		dataGridViewCellStyle93.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle93.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle93.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle93.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle93.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle93.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle93.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.Hdgv6.RowHeadersDefaultCellStyle = dataGridViewCellStyle93;
		this.Hdgv6.RowHeadersWidth = 50;
		dataGridViewCellStyle94.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle94.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.Hdgv6.RowsDefaultCellStyle = dataGridViewCellStyle94;
		this.Hdgv6.RowTemplate.Height = 36;
		this.Hdgv6.Size = new System.Drawing.Size(370, 230);
		this.Hdgv6.TabIndex = 15;
		this.Hdgv6.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(Hdgv6_CellClick);
		this.Hdgv6.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(Hdgv6_CellContentClick);
		this.Hdgv6.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(Hdgv6_CellDoubleClick);
		this.Hdgv6.RowStateChanged += new System.Windows.Forms.DataGridViewRowStateChangedEventHandler(Hdgv6_RowStateChanged);
		this.dataGridViewTextBoxColumn30.HeaderText = "股票名称";
		this.dataGridViewTextBoxColumn30.Name = "dataGridViewTextBoxColumn30";
		this.dataGridViewTextBoxColumn30.ReadOnly = true;
		this.dataGridViewTextBoxColumn30.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn30.Width = 70;
		this.dataGridViewTextBoxColumn31.HeaderText = "游资";
		this.dataGridViewTextBoxColumn31.Name = "dataGridViewTextBoxColumn31";
		this.dataGridViewTextBoxColumn31.ReadOnly = true;
		this.dataGridViewTextBoxColumn31.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn31.Width = 120;
		this.dataGridViewTextBoxColumn32.HeaderText = "涨幅";
		this.dataGridViewTextBoxColumn32.Name = "dataGridViewTextBoxColumn32";
		this.dataGridViewTextBoxColumn32.ReadOnly = true;
		this.dataGridViewTextBoxColumn32.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn32.Width = 50;
		this.dataGridViewTextBoxColumn33.HeaderText = "净买";
		this.dataGridViewTextBoxColumn33.Name = "dataGridViewTextBoxColumn33";
		this.dataGridViewTextBoxColumn33.ReadOnly = true;
		this.dataGridViewTextBoxColumn33.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn33.Width = 60;
		this.Hdgv5.AllowUserToAddRows = false;
		this.Hdgv5.AllowUserToDeleteRows = false;
		this.Hdgv5.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
		dataGridViewCellStyle95.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle95.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle95.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle95.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle95.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle95.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle95.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.Hdgv5.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle95;
		this.Hdgv5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.Hdgv5.Columns.AddRange(this.dataGridViewTextBoxColumn26, this.dataGridViewTextBoxColumn27, this.dataGridViewTextBoxColumn28, this.dataGridViewTextBoxColumn29);
		dataGridViewCellStyle96.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle96.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle96.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle96.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle96.SelectionBackColor = System.Drawing.Color.DeepPink;
		dataGridViewCellStyle96.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle96.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.Hdgv5.DefaultCellStyle = dataGridViewCellStyle96;
		this.Hdgv5.Location = new System.Drawing.Point(385, 294);
		this.Hdgv5.Name = "Hdgv5";
		this.Hdgv5.ReadOnly = true;
		dataGridViewCellStyle97.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle97.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle97.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle97.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle97.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle97.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle97.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.Hdgv5.RowHeadersDefaultCellStyle = dataGridViewCellStyle97;
		this.Hdgv5.RowHeadersWidth = 50;
		dataGridViewCellStyle98.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle98.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.Hdgv5.RowsDefaultCellStyle = dataGridViewCellStyle98;
		this.Hdgv5.RowTemplate.Height = 36;
		this.Hdgv5.Size = new System.Drawing.Size(370, 230);
		this.Hdgv5.TabIndex = 14;
		this.Hdgv5.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(Hdgv5_CellClick);
		this.Hdgv5.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(Hdgv5_CellDoubleClick);
		this.Hdgv5.RowStateChanged += new System.Windows.Forms.DataGridViewRowStateChangedEventHandler(Hdgv5_RowStateChanged);
		this.dataGridViewTextBoxColumn26.HeaderText = "股票名称";
		this.dataGridViewTextBoxColumn26.Name = "dataGridViewTextBoxColumn26";
		this.dataGridViewTextBoxColumn26.ReadOnly = true;
		this.dataGridViewTextBoxColumn26.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn26.Width = 70;
		this.dataGridViewTextBoxColumn27.HeaderText = "游资";
		this.dataGridViewTextBoxColumn27.Name = "dataGridViewTextBoxColumn27";
		this.dataGridViewTextBoxColumn27.ReadOnly = true;
		this.dataGridViewTextBoxColumn27.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn27.Width = 120;
		this.dataGridViewTextBoxColumn28.HeaderText = "涨幅";
		this.dataGridViewTextBoxColumn28.Name = "dataGridViewTextBoxColumn28";
		this.dataGridViewTextBoxColumn28.ReadOnly = true;
		this.dataGridViewTextBoxColumn28.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn28.Width = 50;
		this.dataGridViewTextBoxColumn29.HeaderText = "净买";
		this.dataGridViewTextBoxColumn29.Name = "dataGridViewTextBoxColumn29";
		this.dataGridViewTextBoxColumn29.ReadOnly = true;
		this.dataGridViewTextBoxColumn29.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn29.Width = 60;
		this.Hdgv4.AllowUserToAddRows = false;
		this.Hdgv4.AllowUserToDeleteRows = false;
		this.Hdgv4.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
		dataGridViewCellStyle99.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle99.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle99.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle99.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle99.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle99.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle99.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.Hdgv4.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle99;
		this.Hdgv4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.Hdgv4.Columns.AddRange(this.dataGridViewTextBoxColumn22, this.dataGridViewTextBoxColumn23, this.dataGridViewTextBoxColumn24, this.dataGridViewTextBoxColumn25);
		dataGridViewCellStyle100.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle100.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle100.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle100.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle100.SelectionBackColor = System.Drawing.Color.DeepPink;
		dataGridViewCellStyle100.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle100.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.Hdgv4.DefaultCellStyle = dataGridViewCellStyle100;
		this.Hdgv4.Location = new System.Drawing.Point(9, 294);
		this.Hdgv4.Name = "Hdgv4";
		this.Hdgv4.ReadOnly = true;
		dataGridViewCellStyle101.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle101.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle101.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle101.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle101.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle101.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle101.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.Hdgv4.RowHeadersDefaultCellStyle = dataGridViewCellStyle101;
		this.Hdgv4.RowHeadersWidth = 50;
		dataGridViewCellStyle102.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle102.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.Hdgv4.RowsDefaultCellStyle = dataGridViewCellStyle102;
		this.Hdgv4.RowTemplate.Height = 36;
		this.Hdgv4.Size = new System.Drawing.Size(370, 230);
		this.Hdgv4.TabIndex = 13;
		this.Hdgv4.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(Hdgv4_CellClick);
		this.Hdgv4.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(Hdgv4_CellDoubleClick);
		this.Hdgv4.RowStateChanged += new System.Windows.Forms.DataGridViewRowStateChangedEventHandler(Hdgv4_RowStateChanged);
		this.dataGridViewTextBoxColumn22.HeaderText = "股票名称";
		this.dataGridViewTextBoxColumn22.Name = "dataGridViewTextBoxColumn22";
		this.dataGridViewTextBoxColumn22.ReadOnly = true;
		this.dataGridViewTextBoxColumn22.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn22.Width = 70;
		this.dataGridViewTextBoxColumn23.HeaderText = "游资";
		this.dataGridViewTextBoxColumn23.Name = "dataGridViewTextBoxColumn23";
		this.dataGridViewTextBoxColumn23.ReadOnly = true;
		this.dataGridViewTextBoxColumn23.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn23.Width = 120;
		this.dataGridViewTextBoxColumn24.HeaderText = "涨幅";
		this.dataGridViewTextBoxColumn24.Name = "dataGridViewTextBoxColumn24";
		this.dataGridViewTextBoxColumn24.ReadOnly = true;
		this.dataGridViewTextBoxColumn24.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn24.Width = 50;
		this.dataGridViewTextBoxColumn25.HeaderText = "净买";
		this.dataGridViewTextBoxColumn25.Name = "dataGridViewTextBoxColumn25";
		this.dataGridViewTextBoxColumn25.ReadOnly = true;
		this.dataGridViewTextBoxColumn25.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn25.Width = 60;
		this.Hdgv3.AllowUserToAddRows = false;
		this.Hdgv3.AllowUserToDeleteRows = false;
		this.Hdgv3.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
		dataGridViewCellStyle103.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle103.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle103.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle103.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle103.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle103.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle103.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.Hdgv3.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle103;
		this.Hdgv3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.Hdgv3.Columns.AddRange(this.dataGridViewTextBoxColumn18, this.dataGridViewTextBoxColumn19, this.dataGridViewTextBoxColumn20, this.dataGridViewTextBoxColumn21);
		dataGridViewCellStyle104.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle104.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle104.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle104.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle104.SelectionBackColor = System.Drawing.Color.DeepPink;
		dataGridViewCellStyle104.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle104.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.Hdgv3.DefaultCellStyle = dataGridViewCellStyle104;
		this.Hdgv3.Location = new System.Drawing.Point(761, 37);
		this.Hdgv3.Name = "Hdgv3";
		this.Hdgv3.ReadOnly = true;
		dataGridViewCellStyle105.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle105.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle105.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle105.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle105.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle105.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle105.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.Hdgv3.RowHeadersDefaultCellStyle = dataGridViewCellStyle105;
		this.Hdgv3.RowHeadersWidth = 50;
		dataGridViewCellStyle106.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle106.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.Hdgv3.RowsDefaultCellStyle = dataGridViewCellStyle106;
		this.Hdgv3.RowTemplate.Height = 36;
		this.Hdgv3.Size = new System.Drawing.Size(370, 230);
		this.Hdgv3.TabIndex = 12;
		this.Hdgv3.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(Hdgv3_CellClick);
		this.Hdgv3.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(Hdgv3_CellDoubleClick);
		this.Hdgv3.RowStateChanged += new System.Windows.Forms.DataGridViewRowStateChangedEventHandler(Hdgv3_RowStateChanged);
		this.dataGridViewTextBoxColumn18.HeaderText = "股票名称";
		this.dataGridViewTextBoxColumn18.Name = "dataGridViewTextBoxColumn18";
		this.dataGridViewTextBoxColumn18.ReadOnly = true;
		this.dataGridViewTextBoxColumn18.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn18.Width = 70;
		this.dataGridViewTextBoxColumn19.HeaderText = "游资";
		this.dataGridViewTextBoxColumn19.Name = "dataGridViewTextBoxColumn19";
		this.dataGridViewTextBoxColumn19.ReadOnly = true;
		this.dataGridViewTextBoxColumn19.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn19.Width = 120;
		this.dataGridViewTextBoxColumn20.HeaderText = "涨幅";
		this.dataGridViewTextBoxColumn20.Name = "dataGridViewTextBoxColumn20";
		this.dataGridViewTextBoxColumn20.ReadOnly = true;
		this.dataGridViewTextBoxColumn20.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn20.Width = 50;
		this.dataGridViewTextBoxColumn21.HeaderText = "净买";
		this.dataGridViewTextBoxColumn21.Name = "dataGridViewTextBoxColumn21";
		this.dataGridViewTextBoxColumn21.ReadOnly = true;
		this.dataGridViewTextBoxColumn21.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn21.Width = 60;
		this.Hdgv2.AllowUserToAddRows = false;
		this.Hdgv2.AllowUserToDeleteRows = false;
		this.Hdgv2.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
		dataGridViewCellStyle107.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle107.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle107.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle107.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle107.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle107.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle107.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.Hdgv2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle107;
		this.Hdgv2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.Hdgv2.Columns.AddRange(this.dataGridViewTextBoxColumn9, this.dataGridViewTextBoxColumn14, this.dataGridViewTextBoxColumn16, this.dataGridViewTextBoxColumn17);
		dataGridViewCellStyle108.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle108.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle108.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle108.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle108.SelectionBackColor = System.Drawing.Color.DeepPink;
		dataGridViewCellStyle108.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle108.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.Hdgv2.DefaultCellStyle = dataGridViewCellStyle108;
		this.Hdgv2.Location = new System.Drawing.Point(385, 37);
		this.Hdgv2.Name = "Hdgv2";
		this.Hdgv2.ReadOnly = true;
		dataGridViewCellStyle109.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle109.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle109.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle109.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle109.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle109.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle109.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.Hdgv2.RowHeadersDefaultCellStyle = dataGridViewCellStyle109;
		this.Hdgv2.RowHeadersWidth = 50;
		dataGridViewCellStyle110.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle110.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.Hdgv2.RowsDefaultCellStyle = dataGridViewCellStyle110;
		this.Hdgv2.RowTemplate.Height = 36;
		this.Hdgv2.Size = new System.Drawing.Size(370, 230);
		this.Hdgv2.TabIndex = 11;
		this.Hdgv2.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(Hdgv2_CellClick);
		this.Hdgv2.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(Hdgv2_CellDoubleClick);
		this.Hdgv2.RowStateChanged += new System.Windows.Forms.DataGridViewRowStateChangedEventHandler(Hdgv2_RowStateChanged);
		this.dataGridViewTextBoxColumn9.HeaderText = "股票名称";
		this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
		this.dataGridViewTextBoxColumn9.ReadOnly = true;
		this.dataGridViewTextBoxColumn9.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn9.Width = 70;
		this.dataGridViewTextBoxColumn14.HeaderText = "游资";
		this.dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
		this.dataGridViewTextBoxColumn14.ReadOnly = true;
		this.dataGridViewTextBoxColumn14.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn14.Width = 120;
		this.dataGridViewTextBoxColumn16.HeaderText = "涨幅";
		this.dataGridViewTextBoxColumn16.Name = "dataGridViewTextBoxColumn16";
		this.dataGridViewTextBoxColumn16.ReadOnly = true;
		this.dataGridViewTextBoxColumn16.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn16.Width = 50;
		this.dataGridViewTextBoxColumn17.HeaderText = "净买";
		this.dataGridViewTextBoxColumn17.Name = "dataGridViewTextBoxColumn17";
		this.dataGridViewTextBoxColumn17.ReadOnly = true;
		this.dataGridViewTextBoxColumn17.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn17.Width = 60;
		this.button27.Font = new System.Drawing.Font("宋体", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.button27.Location = new System.Drawing.Point(167, 10);
		this.button27.Name = "button27";
		this.button27.Size = new System.Drawing.Size(36, 23);
		this.button27.TabIndex = 10;
		this.button27.Text = ">";
		this.button27.UseVisualStyleBackColor = true;
		this.button27.Click += new System.EventHandler(button27_Click);
		this.button26.Font = new System.Drawing.Font("宋体", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.button26.Location = new System.Drawing.Point(20, 10);
		this.button26.Name = "button26";
		this.button26.Size = new System.Drawing.Size(35, 23);
		this.button26.TabIndex = 9;
		this.button26.Text = "<";
		this.button26.UseVisualStyleBackColor = true;
		this.button26.Click += new System.EventHandler(button26_Click);
		this.dateTimePicker1.Location = new System.Drawing.Point(58, 10);
		this.dateTimePicker1.Name = "dateTimePicker1";
		this.dateTimePicker1.Size = new System.Drawing.Size(106, 21);
		this.dateTimePicker1.TabIndex = 8;
		this.button24.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button24.Location = new System.Drawing.Point(209, 10);
		this.button24.Name = "button24";
		this.button24.Size = new System.Drawing.Size(90, 23);
		this.button24.TabIndex = 7;
		this.button24.Text = "查看";
		this.button24.UseVisualStyleBackColor = true;
		this.button24.Click += new System.EventHandler(button24_Click_1);
		this.Hdgv1.AllowUserToAddRows = false;
		this.Hdgv1.AllowUserToDeleteRows = false;
		this.Hdgv1.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
		dataGridViewCellStyle111.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle111.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle111.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle111.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle111.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle111.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle111.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.Hdgv1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle111;
		this.Hdgv1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.Hdgv1.Columns.AddRange(this.Column83, this.Column84, this.Column85, this.Column86);
		this.Hdgv1.ContextMenuStrip = this.contextMenuStrip8;
		dataGridViewCellStyle112.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle112.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle112.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle112.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle112.SelectionBackColor = System.Drawing.Color.DeepPink;
		dataGridViewCellStyle112.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle112.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.Hdgv1.DefaultCellStyle = dataGridViewCellStyle112;
		this.Hdgv1.Location = new System.Drawing.Point(11, 37);
		this.Hdgv1.Name = "Hdgv1";
		this.Hdgv1.ReadOnly = true;
		dataGridViewCellStyle113.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle113.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle113.Font = new System.Drawing.Font("新宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle113.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle113.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle113.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle113.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.Hdgv1.RowHeadersDefaultCellStyle = dataGridViewCellStyle113;
		this.Hdgv1.RowHeadersWidth = 50;
		dataGridViewCellStyle114.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle114.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.Hdgv1.RowsDefaultCellStyle = dataGridViewCellStyle114;
		this.Hdgv1.RowTemplate.Height = 36;
		this.Hdgv1.Size = new System.Drawing.Size(370, 230);
		this.Hdgv1.TabIndex = 6;
		this.Hdgv1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(Hdgv1_CellClick);
		this.Hdgv1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(Hdgv1_CellDoubleClick);
		this.Hdgv1.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(Hdgv1_CellMouseDown);
		this.Hdgv1.RowStateChanged += new System.Windows.Forms.DataGridViewRowStateChangedEventHandler(Hdgv1_RowStateChanged);
		dataGridViewCellStyle115.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column83.DefaultCellStyle = dataGridViewCellStyle115;
		this.Column83.HeaderText = "股票名称";
		this.Column83.Name = "Column83";
		this.Column83.ReadOnly = true;
		this.Column83.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column83.Width = 70;
		dataGridViewCellStyle116.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column84.DefaultCellStyle = dataGridViewCellStyle116;
		this.Column84.HeaderText = "游资";
		this.Column84.Name = "Column84";
		this.Column84.ReadOnly = true;
		this.Column84.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column84.Width = 120;
		this.Column85.HeaderText = "涨幅";
		this.Column85.Name = "Column85";
		this.Column85.ReadOnly = true;
		this.Column85.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column85.Width = 50;
		dataGridViewCellStyle117.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column86.DefaultCellStyle = dataGridViewCellStyle117;
		this.Column86.HeaderText = "净买";
		this.Column86.Name = "Column86";
		this.Column86.ReadOnly = true;
		this.Column86.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column86.Width = 60;
		this.contextMenuStrip8.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.龙虎榜ToolStripMenuItem4 });
		this.contextMenuStrip8.Name = "contextMenuStrip8";
		this.contextMenuStrip8.Size = new System.Drawing.Size(113, 26);
		this.龙虎榜ToolStripMenuItem4.Name = "龙虎榜ToolStripMenuItem4";
		this.龙虎榜ToolStripMenuItem4.Size = new System.Drawing.Size(112, 22);
		this.龙虎榜ToolStripMenuItem4.Text = "龙虎榜";
		this.龙虎榜ToolStripMenuItem4.Click += new System.EventHandler(龙虎榜ToolStripMenuItem4_Click);
		this.label10.Location = new System.Drawing.Point(1007, 276);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(100, 12);
		this.label10.TabIndex = 4;
		this.label9.Location = new System.Drawing.Point(628, 276);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(100, 12);
		this.label9.TabIndex = 3;
		this.label8.Location = new System.Drawing.Point(252, 276);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(100, 12);
		this.label8.TabIndex = 2;
		this.label7.Location = new System.Drawing.Point(1007, 20);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(100, 12);
		this.label7.TabIndex = 1;
		this.label6.Location = new System.Drawing.Point(628, 17);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(100, 12);
		this.label6.TabIndex = 0;
		this.button28.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.button28.BackColor = System.Drawing.Color.Transparent;
		this.button28.Font = new System.Drawing.Font("宋体", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.button28.Location = new System.Drawing.Point(727, 10);
		this.button28.Name = "button28";
		this.button28.Size = new System.Drawing.Size(28, 23);
		this.button28.TabIndex = 17;
		this.button28.Text = "<";
		this.button28.UseVisualStyleBackColor = false;
		this.button28.Click += new System.EventHandler(button28_Click);
		this.button29.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.button29.BackColor = System.Drawing.Color.Transparent;
		this.button29.Font = new System.Drawing.Font("宋体", 10.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.button29.Location = new System.Drawing.Point(862, 10);
		this.button29.Name = "button29";
		this.button29.Size = new System.Drawing.Size(28, 23);
		this.button29.TabIndex = 18;
		this.button29.Text = ">";
		this.button29.UseVisualStyleBackColor = false;
		this.button29.Click += new System.EventHandler(button29_Click);
		this.lbl5.Location = new System.Drawing.Point(154, 15);
		this.lbl5.Name = "lbl5";
		this.lbl5.Size = new System.Drawing.Size(191, 12);
		this.lbl5.TabIndex = 19;
		this.lbl5.Click += new System.EventHandler(lbl5_Click);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(1151, 636);
		base.Controls.Add(this.lbl5);
		base.Controls.Add(this.button29);
		base.Controls.Add(this.button28);
		base.Controls.Add(this.labelX1);
		base.Controls.Add(this.checkBox4);
		base.Controls.Add(this.dti1);
		base.Controls.Add(this.btn5);
		base.Controls.Add(this.lbl4);
		base.Controls.Add(this.lbl3);
		base.Controls.Add(this.lbl2);
		base.Controls.Add(this.btn4);
		base.Controls.Add(this.btn3);
		base.Controls.Add(this.lbl1);
		base.Controls.Add(this.statusStrip1);
		base.Controls.Add(this.tabControl1);
		this.DoubleBuffered = true;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Margin = new System.Windows.Forms.Padding(2);
		base.Name = "Form1";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		((System.Windows.Forms.Control)this).Text = "简单复盘";
		base.Load += new System.EventHandler(Form1_Load);
		this.contextMenuStrip1.ResumeLayout(false);
		this.contextMenuStrip2.ResumeLayout(false);
		this.statusStrip1.ResumeLayout(false);
		this.statusStrip1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dti1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.dgv1).EndInit();
		this.tabPage9.ResumeLayout(false);
		this.tabPage9.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dgv9).EndInit();
		this.contextMenuStrip7.ResumeLayout(false);
		this.panel11.ResumeLayout(false);
		this.tabPage8.ResumeLayout(false);
		this.tabPage8.PerformLayout();
		this.panel9.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.chart1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.dGVX2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.dGVX1).EndInit();
		this.tabPage7.ResumeLayout(false);
		((System.Windows.Forms.Control)this.panelEx1).ResumeLayout(false);
		this.tabPage6.ResumeLayout(false);
		this.splitContainer6.Panel1.ResumeLayout(false);
		this.splitContainer6.Panel1.PerformLayout();
		this.splitContainer6.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.splitContainer6).EndInit();
		this.splitContainer6.ResumeLayout(false);
		this.panel7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.dgv8).EndInit();
		this.contextMenuStrip4.ResumeLayout(false);
		this.tabPage5.ResumeLayout(false);
		this.splitContainer5.Panel1.ResumeLayout(false);
		this.splitContainer5.Panel1.PerformLayout();
		this.splitContainer5.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.splitContainer5).EndInit();
		this.splitContainer5.ResumeLayout(false);
		this.panel6.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.dgv7).EndInit();
		this.contextMenuStrip6.ResumeLayout(false);
		this.tabPage4.ResumeLayout(false);
		this.splitContainer4.Panel1.ResumeLayout(false);
		this.splitContainer4.Panel1.PerformLayout();
		this.splitContainer4.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.splitContainer4).EndInit();
		this.splitContainer4.ResumeLayout(false);
		this.panel8.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.dgv6).EndInit();
		this.contextMenuStrip5.ResumeLayout(false);
		this.tabPage3.ResumeLayout(false);
		this.panel3.ResumeLayout(false);
		this.panel3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dgv5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.dgv4).EndInit();
		this.tabPage2.ResumeLayout(false);
		this.panel2.ResumeLayout(false);
		this.panel2.PerformLayout();
		this.splitContainer3.Panel1.ResumeLayout(false);
		this.splitContainer3.Panel1.PerformLayout();
		this.splitContainer3.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.splitContainer3).EndInit();
		this.splitContainer3.ResumeLayout(false);
		this.panel5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.dgv3).EndInit();
		this.contextMenuStrip3.ResumeLayout(false);
		this.tabPage1.ResumeLayout(false);
		this.panel1.ResumeLayout(false);
		this.panel1.PerformLayout();
		this.panel10.ResumeLayout(false);
		this.panel10.PerformLayout();
		this.splitContainer1.Panel1.ResumeLayout(false);
		this.splitContainer1.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
		this.splitContainer1.ResumeLayout(false);
		this.splitContainer2.Panel1.ResumeLayout(false);
		this.splitContainer2.Panel1.PerformLayout();
		this.splitContainer2.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.splitContainer2).EndInit();
		this.splitContainer2.ResumeLayout(false);
		this.panel4.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.dgv2).EndInit();
		this.tabControl1.ResumeLayout(false);
		this.tabPage_0.ResumeLayout(false);
		((System.Windows.Forms.Control)this.groupPanel1).ResumeLayout(false);
		((System.Windows.Forms.Control)this.groupPanel1).PerformLayout();
		((System.Windows.Forms.Control)this.panelEx2).ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.dataGridView2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
		((System.Windows.Forms.Control)this.panelEx3).ResumeLayout(false);
		((System.Windows.Forms.Control)this.panelEx3).PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dateTimeInput2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.dateTimeInput1).EndInit();
		this.tabPage_1.ResumeLayout(false);
		this.toolStrip1.ResumeLayout(false);
		this.toolStrip1.PerformLayout();
		this.tabPage_2.ResumeLayout(false);
		this.splitContainer7.Panel1.ResumeLayout(false);
		this.splitContainer7.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.splitContainer7).EndInit();
		this.splitContainer7.ResumeLayout(false);
		this.tabPage_3.ResumeLayout(false);
		this.tabPage_3.PerformLayout();
		this.splitContainer8.Panel1.ResumeLayout(false);
		this.splitContainer8.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.splitContainer8).EndInit();
		this.splitContainer8.ResumeLayout(false);
		this.splitContainer9.Panel1.ResumeLayout(false);
		this.splitContainer9.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.splitContainer9).EndInit();
		this.splitContainer9.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.dgv11).EndInit();
		((System.ComponentModel.ISupportInitialize)this.dgv12).EndInit();
		this.tabPage_4.ResumeLayout(false);
		this.tabPage_4.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.Hdgv6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Hdgv5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Hdgv4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Hdgv3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Hdgv2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Hdgv1).EndInit();
		this.contextMenuStrip8.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	static Form1()
	{
		BlockAliases = new string[15][]
		{
			new string[5] { "人工智能", "AI", "AI应用", "智能体", "大模型" },
			new string[3] { "芯片", "半导体", "存储" },
			new string[4] { "新能源汽车", "新能源车", "汽车", "锂电" },
			new string[3] { "5G", "通信", "光模块" },
			new string[4] { "网络安全", "信创", "密码", "数据安全" },
			new string[4] { "消费电子", "终端", "手机", "智能硬件" },
			new string[3] { "机器人", "人形", "具身智能" },
			new string[4] { "光伏", "新能源", "风电", "储能" },
			new string[4] { "核电", "核聚变", "核技术", "可控核聚变" },
			new string[3] { "华为", "鸿蒙", "昇腾" },
			new string[4] { "低空经济", "无人机", "eVTOL", "通用航空" },
			new string[3] { "商业航天", "卫星", "火箭" },
			new string[3] { "卫星导航", "北斗", "导航" },
			new string[3] { "工业互联网", "工业软件", "工业母机" },
			new string[3] { "物联网", "传感", "连接" }
		};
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
