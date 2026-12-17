using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Net;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace 简单复盘;

public class Form2 : Form
{
	private IContainer components;

	private Panel panel1;

	private Panel panel2;

	private Label label1;

	private DateTimePicker dtp2;

	public PictureBox pictureBox1;

	private ContextMenuStrip contextMenuStrip1;

	private ToolStripMenuItem 保存图片ToolStripMenuItem;

	private SaveFileDialog saveFileDialog1;

	internal static Form2 form2_0;

	public Form2()
	{
		InitializeComponent();
	}

	private void Form2_Load(object sender, EventArgs e)
	{
	}

	private void dtp2_CloseUp(object sender, EventArgs e)
	{
		PT();
	}

	public void PT()
	{
		try
		{
			DateTime t = Convert.ToDateTime(dtp2.Text);
			DateTime now = DateTime.Now;
			if (DateTime.Compare(t, now) > 0)
			{
				dtp2.Text = DateTime.Now.ToString("yyyy-MM-dd");
			}
			if (dtp2.Value.DayOfWeek.ToString().Contains("Saturday"))
			{
				dtp2.Text = dtp2.Value.AddDays(-1.0).ToString();
			}
			if (dtp2.Value.DayOfWeek.ToString().Contains("Sunday"))
			{
				dtp2.Text = dtp2.Value.AddDays(-2.0).ToString();
			}
			kplImgClass.Root root = JsonConvert.DeserializeObject<kplImgClass.Root>(GetKPLTP());
			if (root.List.Count != 0)
			{
				string imageLocation = root.List[0].ImgUrl.ToString();
				pictureBox1.ImageLocation = imageLocation;
			}
		}
		catch
		{
		}
	}

	private string GetKPLTP()
	{
		HttpHelper httpHelper = new HttpHelper();
		HttpItem item = new HttpItem
		{
			URL = "https://apparticle.longhuvip.com/w1/api/index.php?apiv=w28&PhoneOSNew=1",
			Method = "POST",
			Timeout = 100000,
			ReadWriteTimeout = 30000,
			IsToLower = false,
			Cookie = "",
			UserAgent = "Mozilla/5.0 (Windows NT 6.1; WOW64; rv:18.0) Gecko/20100101 Firefox/18.0",
			Accept = "text/html, application/xhtml+xml, ",
			ContentType = "application/x-www-form-urlencoded",
			Referer = "https://apppage.longhuvip.com/w28/community/plateReplay.html?type=0&channel=1&",
			Postdata = "c=ForumsMsgJX&a=GetBkFuPan&Date=&UserID=&Token=&Date=" + dtp2.Value.ToString("yyyy-MM-dd"),
			ResultType = ResultType.String
		};
		return httpHelper.GetHtml(item).Html;
	}

	public string GetDATA(string strPOST)
	{
		HttpHelper httpHelper = new HttpHelper();
		HttpItem item = new HttpItem
		{
			URL = "https://article.kaipanla.com/w1/api/index.php?apiv=w27&PhoneOSNew=1&VerSion=5.0.0.1 ",
			Method = "POST",
			Timeout = 100000,
			ReadWriteTimeout = 30000,
			IsToLower = false,
			Cookie = "",
			UserAgent = "Mozilla/5.0 (Linux; Android 7.1.2; SM-G973N Build/PPR1.190810.011; wv) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/92.0.4515.131 Mobile Safari/537.36;kaipanla 4.14.0.4",
			Accept = "text/html, application/xhtml+xml, */*",
			ContentType = "application/x-www-form-urlencoded",
			Referer = "https://page.kaipanla.com/",
			Postdata = strPOST,
			ResultType = ResultType.String,
			ProtocolVersion = HttpVersion.Version11
		};
		return httpHelper.GetHtml(item).Html;
	}

	private void 保存图片ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			string text = AppDomain.CurrentDomain.BaseDirectory + "\\img\\";
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.InitialDirectory = text + "\\img\\";
			saveFileDialog.Filter = "PNG文件(*.png)|*.png";
			saveFileDialog.FileName = "kpl" + dtp2.Value.ToString("yyyyMMdd") + ".png";
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				pictureBox1.Image.Save(saveFileDialog.FileName);
				MessageBox.Show("保存成功！", "提示");
				saveFileDialog.Dispose();
			}
		}
		catch
		{
		}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(简单复盘.Form2));
		this.panel1 = new System.Windows.Forms.Panel();
		this.label1 = new System.Windows.Forms.Label();
		this.dtp2 = new System.Windows.Forms.DateTimePicker();
		this.panel2 = new System.Windows.Forms.Panel();
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.保存图片ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
		this.panel1.SuspendLayout();
		this.panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		this.contextMenuStrip1.SuspendLayout();
		base.SuspendLayout();
		this.panel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.panel1.Controls.Add(this.label1);
		this.panel1.Controls.Add(this.dtp2);
		this.panel1.Location = new System.Drawing.Point(0, 3);
		this.panel1.Margin = new System.Windows.Forms.Padding(2);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(968, 28);
		this.panel1.TabIndex = 0;
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("微软雅黑", 10.8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
		this.label1.ForeColor = System.Drawing.Color.Red;
		this.label1.Location = new System.Drawing.Point(9, 5);
		this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(349, 19);
		this.label1.TabIndex = 2;
		this.label1.Text = "请右键保存图片记录。官方提示龙虎榜18:00更新。";
		this.dtp2.Location = new System.Drawing.Point(771, 5);
		this.dtp2.Margin = new System.Windows.Forms.Padding(2);
		this.dtp2.Name = "dtp2";
		this.dtp2.Size = new System.Drawing.Size(113, 21);
		this.dtp2.TabIndex = 0;
		this.dtp2.CloseUp += new System.EventHandler(dtp2_CloseUp);
		this.panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.panel2.AutoScroll = true;
		this.panel2.Controls.Add(this.pictureBox1);
		this.panel2.Location = new System.Drawing.Point(0, 36);
		this.panel2.Margin = new System.Windows.Forms.Padding(2);
		this.panel2.Name = "panel2";
		this.panel2.Size = new System.Drawing.Size(968, 645);
		this.panel2.TabIndex = 1;
		this.pictureBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.pictureBox1.ContextMenuStrip = this.contextMenuStrip1;
		this.pictureBox1.Location = new System.Drawing.Point(2, 2);
		this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
		this.pictureBox1.Name = "pictureBox1";
		this.pictureBox1.Size = new System.Drawing.Size(1277, 800);
		this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.pictureBox1.TabIndex = 0;
		this.pictureBox1.TabStop = false;
		this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.保存图片ToolStripMenuItem });
		this.contextMenuStrip1.Name = "contextMenuStrip1";
		this.contextMenuStrip1.Size = new System.Drawing.Size(125, 26);
		this.保存图片ToolStripMenuItem.Name = "保存图片ToolStripMenuItem";
		this.保存图片ToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
		this.保存图片ToolStripMenuItem.Text = "保存图片";
		this.保存图片ToolStripMenuItem.Click += new System.EventHandler(保存图片ToolStripMenuItem_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(969, 682);
		base.Controls.Add(this.panel2);
		base.Controls.Add(this.panel1);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Margin = new System.Windows.Forms.Padding(2);
		base.MinimizeBox = false;
		base.Name = "Form2";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		base.Load += new System.EventHandler(Form2_Load);
		this.panel1.ResumeLayout(false);
		this.panel1.PerformLayout();
		this.panel2.ResumeLayout(false);
		this.panel2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		this.contextMenuStrip1.ResumeLayout(false);
		base.ResumeLayout(false);
	}

	internal static void smethod_0()
	{
	}

	internal static bool smethod_1()
	{
		return form2_0 == null;
	}

	internal static void smethod_2()
	{
	}
}

