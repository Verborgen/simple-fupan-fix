using System.Collections.Generic;

namespace 简单复盘;

internal class lhbClass
{
	public class ListItem
	{
		internal static object object_0;

		public string id { get; set; }

		public string name { get; set; }

		public string buy { get; set; }

		public string succ { get; set; }

		public string sale { get; set; }

		public List<string> departmentIcon { get; set; }

		public List<string> capitalIcon { get; set; }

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

	public class BuyData
	{
		internal static object object_0;

		public string total { get; set; }

		public List<ListItem> list { get; set; }

		public string date { get; set; }

		public BuyData()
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

	public class SaleData
	{
		private static object object_0;

		public string total { get; set; }

		public List<ListItem> list { get; set; }

		public string date { get; set; }

		public SaleData()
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

	public class DateListItem
	{
		private static object object_0;

		public List<string> reason { get; set; }

		public BuyData buyData { get; set; }

		public SaleData saleData { get; set; }

		public int isThree { get; set; }

		public DateListItem()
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

	public class Index
	{
		private static object object_0;

		public string price { get; set; }

		public string turnRate { get; set; }

		public string rise { get; set; }

		public string famc { get; set; }

		public Index()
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

	public class Data
	{
		internal static object object_0;

		public List<DateListItem> dateList { get; set; }

		public Index index { get; set; }

		public string inflow { get; set; }

		public int isThree { get; set; }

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

		internal static void smethod_2()
		{
		}
	}

	public class Root
	{
		public string jlh;

		internal static object object_0;

		public Data data { get; set; }

		public string status_code { get; set; }

		public string status_msg { get; set; }

		public Root()
		{
			
			jlh = "简单复盘";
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

	public lhbClass()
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

