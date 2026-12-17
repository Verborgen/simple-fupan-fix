using System.Collections.Generic;

namespace 简单复盘;

internal class JsClass
{
	public class ItemsItem
	{
		private static object object_0;

		public int timestamp { get; set; }

		public int status { get; set; }

		public ItemsItem()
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

	public class Limit_timeline
	{
		internal static object object_0;

		public List<ItemsItem> items { get; set; }

		public Limit_timeline()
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

	public class Related_platesItem
	{
		internal static object object_0;

		public int plate_id { get; set; }

		public string plate_name { get; set; }

		public string plate_reason { get; set; }

		public Related_platesItem()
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

	public class Surge_reason
	{
		internal static object object_0;

		public string symbol { get; set; }

		public string stock_reason { get; set; }

		public List<Related_platesItem> related_plates { get; set; }

		public Surge_reason()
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

	public class DataItem
	{
		private static object object_0;

		public int break_limit_down_times { get; set; }

		public int break_limit_up_times { get; set; }

		public double buy_lock_volume_ratio { get; set; }

		public double change_percent { get; set; }

		public int first_break_limit_down { get; set; }

		public int first_break_limit_up { get; set; }

		public int first_limit_down { get; set; }

		public int first_limit_up { get; set; }

		public string is_new_stock { get; set; }

		public double issue_price { get; set; }

		public int last_break_limit_down { get; set; }

		public int last_break_limit_up { get; set; }

		public int last_limit_down { get; set; }

		public int last_limit_up { get; set; }

		public int limit_down_days { get; set; }

		public Limit_timeline limit_timeline { get; set; }

		public int limit_up_days { get; set; }

		public int listed_date { get; set; }

		public int m_days_n_boards_boards { get; set; }

		public int m_days_n_boards_days { get; set; }

		public int mtm { get; set; }

		public int nearly_new_acc_pcp { get; set; }

		public int nearly_new_break_days { get; set; }

		public double new_stock_acc_pcp { get; set; }

		public int new_stock_break_limit_up { get; set; }

		public int new_stock_limit_up_days { get; set; }

		public int new_stock_limit_up_price_before_broken { get; set; }

		public double non_restricted_capital { get; set; }

		public double price { get; set; }

		public int sell_lock_volume_ratio { get; set; }

		public string stock_chi_name { get; set; }

		public Surge_reason surge_reason { get; set; }

		public string symbol { get; set; }

		public double total_capital { get; set; }

		public double turnover_ratio { get; set; }

		public double volume_bias_ratio { get; set; }

		public int yesterday_break_limit_up_times { get; set; }

		public int yesterday_first_limit_up { get; set; }

		public int yesterday_last_limit_up { get; set; }

		public int yesterday_limit_down_days { get; set; }

		public int yesterday_limit_up_days { get; set; }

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
		public string tt;

		public string bb;

		private static object object_0;

		public int code { get; set; }

		public string message { get; set; }

		public List<DataItem> data { get; set; }

		public Root()
		{
			
			tt = "简单复盘";
			bb = "By 小心为炒\u30002020.9";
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

	public JsClass()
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

