using System.Collections.Generic;

namespace 简单复盘;

internal class YwClass
{
	public class ListItem
	{
		internal static object object_0;

		public int ID { get; set; }

		public string Title { get; set; }

		public string BoomReason { get; set; }

		public int IsBoom { get; set; }

		public string Date { get; set; }

		public int ZTNum { get; set; }

		public int Index { get; set; }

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
		private static object object_0;

		public string StockID { get; set; }

		public List<ListItem> List { get; set; }

		public int Time { get; set; }

		public int Count { get; set; }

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

	internal static object object_0;

	public YwClass()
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

