using System.Collections.Generic;

namespace 简单复盘;

internal class zzttClass1
{
	public class Page
	{
		private static object object_0;

		public int limit { get; set; }

		public int total { get; set; }

		public int count { get; set; }

		public int page { get; set; }

		public Page()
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

	public class Info
	{
		internal static object object_0;

		public int? open_num { get; set; }

		public string first_limit_up_time { get; set; }

		public string last_limit_up_time { get; set; }

		public string code { get; set; }

		public string limit_up_type { get; set; }

		public double order_volume { get; set; }

		public double? limit_up_suc_rate { get; set; }

		public string currency_value { get; set; }

		public double change_rate { get; set; }

		public string turnover_rate { get; set; }

		public string reason_type { get; set; }

		public double order_amount { get; set; }

		public string high_days { get; set; }

		public string name { get; set; }

		public string change_tag { get; set; }

		public string market_type { get; set; }

		public double latest { get; set; }

		public Info()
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

	public class Today
	{
		private static object object_0;

		public int num { get; set; }

		public int history_num { get; set; }

		public double rate { get; set; }

		public int open_num { get; set; }

		public Today()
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

	public class Yesterday
	{
		internal static object object_0;

		public int num { get; set; }

		public int history_num { get; set; }

		public double rate { get; set; }

		public int open_num { get; set; }

		public Yesterday()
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

	public class LimitUpCount
	{
		internal static object object_0;

		public Today today { get; set; }

		public Yesterday yesterday { get; set; }

		public LimitUpCount()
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

	public class Today2
	{
		internal static object object_0;

		public int num { get; set; }

		public int history_num { get; set; }

		public string rate { get; set; }

		public int open_num { get; set; }

		public Today2()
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

	public class Yesterday2
	{
		private static object object_0;

		public int num { get; set; }

		public int history_num { get; set; }

		public string rate { get; set; }

		public int open_num { get; set; }

		public Yesterday2()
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

	public class LimitDownCount
	{
		internal static object object_0;

		public Today2 today { get; set; }

		public Yesterday2 yesterday { get; set; }

		public LimitDownCount()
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
		private static object object_0;

		public Page page { get; set; }

		public IList<Info> info { get; set; }

		public LimitUpCount limit_up_count { get; set; }

		public LimitDownCount limit_down_count { get; set; }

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
		private static object object_0;

		public int status_code { get; set; }

		public Data data { get; set; }

		public string status_msg { get; set; }

		public Root()
		{
		}

		internal static bool smethod_0()
		{
			return object_0 == null;
		}
	}

	private static object object_0;

	public zzttClass1()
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

