using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace 简单复盘;

public class Form6 : Form
{
	private IContainer components;

	private WebBrowser webBrowser1;

	private static Form6 form6_0;

	public Form6()
	{
		InitializeComponent();
	}

	private void Form6_Load(object sender, EventArgs e)
	{
		try
		{
			base.TopMost = true;
			string code = zqdmClass.code;
			webBrowser1.Navigate("https://www.xilimao.com/tdx/" + code);
			base.TopMost = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(简单复盘.Form6));
		this.webBrowser1 = new System.Windows.Forms.WebBrowser();
		base.SuspendLayout();
		this.webBrowser1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.webBrowser1.Location = new System.Drawing.Point(0, 0);
		this.webBrowser1.Margin = new System.Windows.Forms.Padding(2);
		this.webBrowser1.MinimumSize = new System.Drawing.Size(15, 16);
		this.webBrowser1.Name = "webBrowser1";
		this.webBrowser1.ScriptErrorsSuppressed = true;
		this.webBrowser1.Size = new System.Drawing.Size(892, 542);
		this.webBrowser1.TabIndex = 0;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(892, 542);
		base.Controls.Add(this.webBrowser1);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Margin = new System.Windows.Forms.Padding(2);
		base.Name = "Form6";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "涨停原因";
		base.Load += new System.EventHandler(Form6_Load);
		base.ResumeLayout(false);
	}

	internal static bool smethod_0()
	{
		return form6_0 == null;
	}

	internal static void smethod_1()
	{
	}
}

