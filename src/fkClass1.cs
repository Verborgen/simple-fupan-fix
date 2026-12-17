using System.Collections.Generic;

namespace 简单复盘;

internal class fkClass1
{
	public class StockList
	{
		internal static object object_0;

		public string first_limit_up_time { get; set; }

		public string code { get; set; }

		public string last_limit_up_time { get; set; }

		public int is_new { get; set; }

		public string concept { get; set; }

		public double change_rate { get; set; }

		public string reason_info { get; set; }

		public string high { get; set; }

		public string reason_type { get; set; }

		public string name { get; set; }

		public string change_tag { get; set; }

		public string market_type { get; set; }

		public double latest { get; set; }

		public StockList()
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

	public class Datum
	{
		internal static object object_0;

		public string code { get; set; }

		public string name { get; set; }

		public int limit_up_num { get; set; }

		public int continuous_plate_num { get; set; }

		public string high { get; set; }

		public int high_num { get; set; }

		public int days { get; set; }

		public IList<StockList> stock_list { get; set; }

		public Datum()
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
		private static object object_0;

		public int status_code { get; set; }

		public IList<Datum> data { get; set; }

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
	}

	internal static object object_0;

	public fkClass1()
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

