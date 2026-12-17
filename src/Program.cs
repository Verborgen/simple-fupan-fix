using System;
using System.Windows.Forms;

namespace 简单复盘;

internal static class Program
{
	internal static object object_0;

	[STAThread]
	private static void Main()
	{
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		
		Application.Run((Form)(object)new Form1());
	}

	internal static bool smethod_0()
	{
		return object_0 == null;
	}

	internal static void smethod_1()
	{
	}
}

