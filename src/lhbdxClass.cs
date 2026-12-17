using System.Collections.Generic;

namespace 简单复盘;

internal class lhbdxClass
{
	public class BuyItem
	{
		internal static object object_0;

		public string Sto { get; set; }

		public string StoN { get; set; }

		public int Money { get; set; }

		public int Three { get; set; }

		public BuyItem()
		{
		}

		internal static bool smethod_0()
		{
			return object_0 == null;
		}
	}

	public class SellItem
	{
		internal static object object_0;

		public string Sto { get; set; }

		public string StoN { get; set; }

		public double Money { get; set; }

		public int Three { get; set; }

		public SellItem()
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
		private static object object_0;

		public string BName { get; set; }

		public int BID { get; set; }

		public List<BuyItem> Buy { get; set; }

		public List<SellItem> Sell { get; set; }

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

	public lhbdxClass()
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

