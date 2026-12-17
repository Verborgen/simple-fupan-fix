using System.Collections.Generic;

namespace 简单复盘;

internal class HxbkClass
{
	public class StockItem
	{
		internal static object object_0;

		public string StockID { get; set; }

		public string StockName { get; set; }

		public string Tips { get; set; }

		public StockItem()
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

	public class TDItem
	{
		internal static object object_0;

		public List<StockItem> Stock { get; set; }

		public string TDType { get; set; }

		public TDItem()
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

	public class ListItem
	{
		internal static object object_0;

		public string Count { get; set; }

		public List<TDItem> TD { get; set; }

		public string Reason { get; set; }

		public string ZSCode { get; set; }

		public string ZSName { get; set; }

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

		internal static void smethod_2()
		{
		}
	}

	public class Root
	{
		internal static object object_0;

		public List<ListItem> List { get; set; }

		public string Date { get; set; }

		public int Time { get; set; }

		public double ttag { get; set; }

		public string errcode { get; set; }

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
	}

	private static object object_0;

	public HxbkClass()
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

