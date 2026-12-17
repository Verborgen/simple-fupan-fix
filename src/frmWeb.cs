using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace 简单复盘;

public class frmWeb : Form
{
	public Form1 pParent;

	public string Wurl;

	private IContainer components;

	private WebBrowser webBrowser1;

	internal static frmWeb frmWeb_0;

	public frmWeb()
	{
		
		Wurl = "";
		InitializeComponent();
	}

	private void frmWeb_Load(object sender, EventArgs e)
	{
		webBrowser1.Navigate(Wurl);
	}

	private void webBrowser1_NewWindow(object sender, CancelEventArgs e)
	{
		e.Cancel = true;
	}

	private void frmWeb_FormClosed(object sender, FormClosedEventArgs e)
	{
		webBrowser1.Dispose();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(简单复盘.frmWeb));
		this.webBrowser1 = new System.Windows.Forms.WebBrowser();
		base.SuspendLayout();
		this.webBrowser1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.webBrowser1.Location = new System.Drawing.Point(0, 0);
		this.webBrowser1.MinimumSize = new System.Drawing.Size(20, 20);
		this.webBrowser1.Name = "webBrowser1";
		this.webBrowser1.ScriptErrorsSuppressed = true;
		this.webBrowser1.Size = new System.Drawing.Size(873, 567);
		this.webBrowser1.TabIndex = 0;
		this.webBrowser1.NewWindow += new System.ComponentModel.CancelEventHandler(webBrowser1_NewWindow);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(873, 567);
		base.Controls.Add(this.webBrowser1);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "frmWeb";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(frmWeb_FormClosed);
		base.Load += new System.EventHandler(frmWeb_Load);
		base.ResumeLayout(false);
	}

	internal static void smethod_0()
	{
	}

	internal static bool smethod_1()
	{
		return frmWeb_0 == null;
	}
}

