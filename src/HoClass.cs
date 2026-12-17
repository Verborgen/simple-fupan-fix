using System.Collections.Generic;

namespace 简单复盘;

internal class HoClass
{
	public class DataItem
	{
		private static object object_0;

		public string Year { get; set; }

		public List<string> Holiday { get; set; }

		public DataItem()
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

	public class Root
	{
		public string nm;

		internal static object object_0;

		public List<DataItem> data { get; set; }

		public Root()
		{
			
			nm = "简单复盘";
		}

		internal static void smethod_0()
		{
		}

		internal static bool smethod_1()
		{
			return object_0 == null;
		}
	}

	private static object object_0;

	public HoClass()
	{
	}

	internal static void smethod_0()
	{
	}

	internal static bool smethod_1()
	{
		return object_0 == null;
	}

	internal static void smethod_2()
	{
	}
}

