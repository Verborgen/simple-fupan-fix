using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace 简单复盘;

public class Form3 : Form
{
	private iniFiles ini;

	private IContainer components;

	private TextBox textBox1;

	private Label label6;

	private Label label12;

	private GroupBox groupBox3;

	private Button btn1;

	private Button button1;

	private Label label1;

	private TextBox textBox2;

	internal static Form3 form3_0;

	public Form3()
	{
		
		ini = new iniFiles(AppDomain.CurrentDomain.BaseDirectory + "\\jdfpConfig.ini");
		InitializeComponent();
	}

	private void btn1_Click(object sender, EventArgs e)
	{
		if (!(textBox1.Text == ""))
		{
			if (ini.ExistINIFile())
			{
				ini.IniWriteValue("SetProgram", "ProgramName", textBox1.Text.Trim());
				MessageBox.Show("设置调用“" + textBox1.Text + "” 完成！\r\n请在主窗口点刷新设置生效。", "提示");
				return;
			}
			string path = AppDomain.CurrentDomain.BaseDirectory + "jdfpConfig.ini";
			if (!File.Exists(path))
			{
				File.Create(path).Close();
				ini.IniWriteValue("SetProgram", "ProgramName", textBox1.Text.Trim());
				MessageBox.Show("设置调用“" + textBox1.Text + "” 完成！\r\n请在主窗口点刷新设置生效。", "提示");
			}
		}
		else
		{
			MessageBox.Show("名称不能为空！");
		}
	}

	private void Form3_Load(object sender, EventArgs e)
	{
	}

	private void button1_Click(object sender, EventArgs e)
	{
		Process.Start("https://weibo.com/jdfp2020");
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(简单复盘.Form3));
		this.textBox1 = new System.Windows.Forms.TextBox();
		this.label6 = new System.Windows.Forms.Label();
		this.label12 = new System.Windows.Forms.Label();
		this.groupBox3 = new System.Windows.Forms.GroupBox();
		this.button1 = new System.Windows.Forms.Button();
		this.label1 = new System.Windows.Forms.Label();
		this.btn1 = new System.Windows.Forms.Button();
		this.textBox2 = new System.Windows.Forms.TextBox();
		this.groupBox3.SuspendLayout();
		base.SuspendLayout();
		this.textBox1.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.textBox1.Location = new System.Drawing.Point(141, 42);
		this.textBox1.Name = "textBox1";
		this.textBox1.Size = new System.Drawing.Size(188, 26);
		this.textBox1.TabIndex = 6;
		this.label6.AutoSize = true;
		this.label6.BackColor = System.Drawing.Color.Transparent;
		this.label6.Font = new System.Drawing.Font("微软雅黑", 10.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.label6.Location = new System.Drawing.Point(137, 19);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(174, 20);
		this.label6.TabIndex = 5;
		this.label6.Text = "输入要调用的程序名称：";
		this.label12.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.label12.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.label12.Location = new System.Drawing.Point(130, 90);
		this.label12.Name = "label12";
		this.label12.Size = new System.Drawing.Size(406, 100);
		this.label12.TabIndex = 4;
		this.label12.Text = "默认通达信，不用设置；可设置 通达信券商版。通达信券商版名称查找方法：打开券商版，鼠标在任务栏券商版上停留，将显示的标题，取前面3-５个字填入。比如显示“东莞证券财富通v6.79”,填入“东莞证券”即可。";
		this.groupBox3.Controls.Add(this.textBox2);
		this.groupBox3.Controls.Add(this.button1);
		this.groupBox3.Controls.Add(this.label1);
		this.groupBox3.Controls.Add(this.btn1);
		this.groupBox3.Controls.Add(this.textBox1);
		this.groupBox3.Controls.Add(this.label6);
		this.groupBox3.Controls.Add(this.label12);
		this.groupBox3.Location = new System.Drawing.Point(12, 16);
		this.groupBox3.Name = "groupBox3";
		this.groupBox3.Size = new System.Drawing.Size(667, 342);
		this.groupBox3.TabIndex = 3;
		this.groupBox3.TabStop = false;
		this.button1.Location = new System.Drawing.Point(181, 204);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(75, 23);
		this.button1.TabIndex = 14;
		this.button1.Text = "进入微博";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Click += new System.EventHandler(button1_Click);
		this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.label1.Font = new System.Drawing.Font("微软雅黑", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.label1.ForeColor = System.Drawing.Color.Red;
		this.label1.Location = new System.Drawing.Point(134, 241);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(399, 59);
		this.label1.TabIndex = 16;
		this.label1.Text = "简单复盘收费版100一台电脑，无时间限制，免费更新，如需要可扫码联系我。要进一步了解软件，可进入微博。";
		this.btn1.BackColor = System.Drawing.Color.Transparent;
		this.btn1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btn1.Font = new System.Drawing.Font("微软雅黑", 10.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.btn1.Location = new System.Drawing.Point(339, 41);
		this.btn1.Name = "btn1";
		this.btn1.Size = new System.Drawing.Size(118, 30);
		this.btn1.TabIndex = 7;
		this.btn1.Text = "设置";
		this.btn1.UseVisualStyleBackColor = false;
		this.btn1.Click += new System.EventHandler(btn1_Click);
		this.textBox2.Location = new System.Drawing.Point(357, 204);
		this.textBox2.Name = "textBox2";
		this.textBox2.Size = new System.Drawing.Size(150, 21);
		this.textBox2.TabIndex = 17;
		this.textBox2.Text = "微信号：wxtechiepc";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		this.BackColor = System.Drawing.SystemColors.Control;
		base.ClientSize = new System.Drawing.Size(697, 378);
		base.Controls.Add(this.groupBox3);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "Form3";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "设置";
		base.Load += new System.EventHandler(Form3_Load);
		this.groupBox3.ResumeLayout(false);
		this.groupBox3.PerformLayout();
		base.ResumeLayout(false);
	}

	internal static void smethod_0()
	{
	}

	internal static bool smethod_1()
	{
		return form3_0 == null;
	}
}

