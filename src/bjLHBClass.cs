using System.Collections.Generic;

namespace 简单复盘;

internal class bjLHBClass
{
	public class All
	{
		private static object object_0;

		public List<ListItem> list { get; set; }

		public string date { get; set; }

		public All()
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

	public class Org
	{
		internal static object object_0;

		public List<ListItem> list { get; set; }

		public string date { get; set; }

		public Org()
		{
		}

		internal static bool smethod_0()
		{
			return object_0 == null;
		}

		internal static void smethod_1()
		{
		}
	}

	public class ListItem
	{
		private static object object_0;

		public string stockCode { get; set; }

		public string stockName { get; set; }

		public string rise { get; set; }

		public string marketId { get; set; }

		public string inflow { get; set; }

		public string reasonList { get; set; }

		public int isThree { get; set; }

		public List<string> capitalIcon { get; set; }

		public List<string> departmentIcon { get; set; }

		public int count { get; set; }

		public ListItem()
		{
		}

		internal static bool smethod_0()
		{
			return object_0 == null;
		}

		internal static void smethod_1()
		{
		}
	}

	public class Capital
	{
		private static object object_0;

		public List<ListItem> list { get; set; }

		public string date { get; set; }

		public Capital()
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

	public class Data
	{
		private static object object_0;

		public All all { get; set; }

		public Org org { get; set; }

		public Capital capital { get; set; }

		public Data()
		{
		}

		internal static bool smethod_0()
		{
			return object_0 == null;
		}

		internal static void smethod_1()
		{
		}
	}

	public class Root
	{
		internal static object object_0;

		public Data data { get; set; }

		public string status_code { get; set; }

		public string status_msg { get; set; }

		public Root()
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

	private static object object_0;

	public bjLHBClass()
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

