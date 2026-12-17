using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace 简单复盘;

public class Form4 : Form
{
	private IContainer components;

	private Label label1;

	private Button button1;

	public DataGridView dataGridView1;

	private DataGridViewTextBoxColumn Column58;

	private DataGridViewTextBoxColumn Column59;

	private DataGridViewTextBoxColumn Column60;

	private DataGridViewTextBoxColumn Column61;

	private static Form4 form4_0;

	public Form4()
	{
		InitializeComponent();
	}

	private void Form4_Load(object sender, EventArgs e)
	{
		try
		{
			string text = "";
			string code = zqdmClass.code;
			string name = zqdmClass.name;
			text = lhb(code, zqdmClass.dt);
			if (text.Length > 170)
			{
				lhbClass.Root root = JsonConvert.DeserializeObject<lhbClass.Root>(text);
				label1.Text = "日期：" + root.data.dateList[0].buyData.date + "    " + code + " " + name + "    买卖净差：" + ZWY(root.data.inflow);
				Text = root.jlh;
				for (int i = 0; i < 5; i++)
				{
					dataGridView1.Rows.Add();
					string text2 = "";
					text2 = root.data.dateList[0].buyData.list[i].name;
					if (root.data.dateList[0].buyData.list[i].capitalIcon.Count != 1)
					{
						dataGridView1.Rows[i].Cells[0].Value = text2;
					}
					else
					{
						text2 = text2 + " (" + root.data.dateList[0].buyData.list[i].capitalIcon[0] + ")";
						dataGridView1.Rows[i].Cells[0].Value = text2;
					}
					if (root.data.dateList[0].buyData.list[i].departmentIcon.Count != 1)
					{
						dataGridView1.Rows[i].Cells[0].Value = text2;
					}
					else
					{
						text2 = text2 + " (" + root.data.dateList[0].buyData.list[i].departmentIcon[0] + ")";
						dataGridView1.Rows[i].Cells[0].Value = text2;
					}
					dataGridView1.Rows[i].Cells[1].Value = ZWY(root.data.dateList[0].buyData.list[i].buy);
					dataGridView1.Rows[i].Cells[2].Value = ZWY(root.data.dateList[0].buyData.list[i].sale);
					dataGridView1.Rows[i].Cells[3].Value = root.data.dateList[0].buyData.list[i].succ + "%";
				}
				dataGridView1.Rows.Add();
				dataGridView1.Rows[5].Cells[2].Value = "买入总计：";
				dataGridView1.Rows[5].Cells[3].Value = ZWY(root.data.dateList[0].buyData.total);
				for (int j = 0; j < 5; j++)
				{
					dataGridView1.Rows.Add();
					string text3 = "";
					text3 = root.data.dateList[0].saleData.list[j].name;
					if (root.data.dateList[0].saleData.list[j].capitalIcon.Count != 1)
					{
						dataGridView1.Rows[j + 6].Cells[0].Value = text3;
					}
					else
					{
						text3 = text3 + " (" + root.data.dateList[0].saleData.list[j].capitalIcon[0] + ")";
						dataGridView1.Rows[j + 6].Cells[0].Value = text3;
					}
					if (root.data.dateList[0].saleData.list[j].departmentIcon.Count != 1)
					{
						dataGridView1.Rows[j + 6].Cells[0].Value = text3;
					}
					else
					{
						text3 = text3 + " (" + root.data.dateList[0].saleData.list[j].departmentIcon[0] + ")";
						dataGridView1.Rows[j + 6].Cells[0].Value = text3;
					}
					dataGridView1.Rows[j + 6].Cells[1].Value = ZWY(root.data.dateList[0].saleData.list[j].buy);
					dataGridView1.Rows[j + 6].Cells[2].Value = ZWY(root.data.dateList[0].saleData.list[j].sale);
					dataGridView1.Rows[j + 6].Cells[3].Value = root.data.dateList[0].saleData.list[j].succ + "%";
				}
				dataGridView1.Rows.Add();
				dataGridView1.Rows[11].Cells[2].Value = "卖出总计：";
				dataGridView1.Rows[11].Cells[3].Value = ZWY(root.data.dateList[0].saleData.total);
			}
			else
			{
				MessageBox.Show("没有获取到数据！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				Close();
			}
		}
		catch
		{
		}
		dataGridView1.ClearSelection();
		button1.Focus();
	}

	private string lhb(string code, string dt)
	{
		HttpHelper httpHelper = new HttpHelper();
		HttpItem httpItem = new HttpItem();
		httpItem.URL = "https://eq.10jqka.com.cn/lhbclient/data/method/stockDateData/stockCode/" + code + "/date/" + dt + "/";
		httpItem.Method = "GET";
		httpItem.Timeout = 10000;
		httpItem.ReadWriteTimeout = 10000;
		httpItem.IsToLower = false;
		httpItem.Cookie = "";
		httpItem.UserAgent = " Mozilla/5.0 (Linux; Android 7.1.2; VOG-AL00 Build/N2G48H; wv) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/68.0.3440.70 Mobile Safari/537.36 Hexin_Gphone/10.21.04 (Royal Flush) hxtheme/0 innerversion/G037.08.484.1.32 followPhoneSystemTheme/0 userid/-560051345 hxNewFont/1 isVip/0";
		httpItem.Accept = "text/html, application/xhtml+xml, */*";
		httpItem.ContentType = "application/json";
		httpItem.Referer = "https://eq.10jqka.com.cn/lhbEnhanced/public/stockV2.html?stockCode=" + code;
		httpItem.Postdata = "";
		httpItem.ResultType = ResultType.String;
		HttpItem item = httpItem;
		return httpHelper.GetHtml(item).Html;
	}

	private void button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	public string ZWY(string x)
	{
		x = Math.Round(Convert.ToDouble(x) * 0.0001, 2).ToString("0.00");
		return x + "万";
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(简单复盘.Form4));
		this.dataGridView1 = new System.Windows.Forms.DataGridView();
		this.Column58 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column59 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column60 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column61 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.label1 = new System.Windows.Forms.Label();
		this.button1 = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
		base.SuspendLayout();
		this.dataGridView1.AllowUserToAddRows = false;
		this.dataGridView1.AllowUserToDeleteRows = false;
		this.dataGridView1.AllowUserToResizeColumns = false;
		this.dataGridView1.AllowUserToResizeRows = false;
		this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(64, 64, 64);
		this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.dataGridView1.CausesValidation = false;
		this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.Black;
		dataGridViewCellStyle.Font = new System.Drawing.Font("宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.Gold;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dataGridView1.Columns.AddRange(this.Column58, this.Column59, this.Column60, this.Column61);
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.Black;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Yellow;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
		this.dataGridView1.EnableHeadersVisualStyles = false;
		this.dataGridView1.GridColor = System.Drawing.Color.LightSlateGray;
		this.dataGridView1.Location = new System.Drawing.Point(9, 42);
		this.dataGridView1.Margin = new System.Windows.Forms.Padding(2);
		this.dataGridView1.MultiSelect = false;
		this.dataGridView1.Name = "dataGridView1";
		this.dataGridView1.ReadOnly = true;
		this.dataGridView1.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Yellow;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
		this.dataGridView1.RowHeadersVisible = false;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Desktop;
		dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Gold;
		this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle4;
		this.dataGridView1.RowTemplate.Height = 27;
		this.dataGridView1.ScrollBars = System.Windows.Forms.ScrollBars.None;
		this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		this.dataGridView1.ShowCellErrors = false;
		this.dataGridView1.ShowCellToolTips = false;
		this.dataGridView1.ShowRowErrors = false;
		this.dataGridView1.Size = new System.Drawing.Size(593, 345);
		this.dataGridView1.TabIndex = 3;
		this.Column58.HeaderText = "营业部名称";
		this.Column58.Name = "Column58";
		this.Column58.ReadOnly = true;
		this.Column58.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column58.Width = 350;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		this.Column59.DefaultCellStyle = dataGridViewCellStyle5;
		this.Column59.HeaderText = "买入金额";
		this.Column59.Name = "Column59";
		this.Column59.ReadOnly = true;
		this.Column59.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column59.Width = 80;
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		this.Column60.DefaultCellStyle = dataGridViewCellStyle6;
		this.Column60.HeaderText = "卖出金额";
		this.Column60.Name = "Column60";
		this.Column60.ReadOnly = true;
		this.Column60.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column60.Width = 80;
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
		this.Column61.DefaultCellStyle = dataGridViewCellStyle7;
		this.Column61.HeaderText = "成功率";
		this.Column61.Name = "Column61";
		this.Column61.ReadOnly = true;
		this.Column61.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column61.Width = 80;
		this.label1.BackColor = System.Drawing.Color.Transparent;
		this.label1.Font = new System.Drawing.Font("宋体", 10.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.label1.ForeColor = System.Drawing.Color.Yellow;
		this.label1.Location = new System.Drawing.Point(9, 7);
		this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(584, 32);
		this.label1.TabIndex = 4;
		this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.button1.BackColor = System.Drawing.Color.Red;
		this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button1.ForeColor = System.Drawing.Color.Yellow;
		this.button1.Location = new System.Drawing.Point(526, 12);
		this.button1.Margin = new System.Windows.Forms.Padding(2);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(66, 22);
		this.button1.TabIndex = 6;
		this.button1.Text = "关闭";
		this.button1.UseVisualStyleBackColor = false;
		this.button1.Click += new System.EventHandler(button1_Click);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		this.BackColor = System.Drawing.Color.FromArgb(64, 64, 64);
		base.ClientSize = new System.Drawing.Size(612, 396);
		base.Controls.Add(this.button1);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.dataGridView1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Margin = new System.Windows.Forms.Padding(2);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "Form4";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "龙虎榜";
		base.Load += new System.EventHandler(Form4_Load);
		((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
		base.ResumeLayout(false);
	}

	internal static void smethod_0()
	{
	}

	internal static bool smethod_1()
	{
		return form4_0 == null;
	}

	internal static void smethod_2()
	{
	}
}

