using System.Collections.Generic;

namespace 简单复盘;

internal class TtClass
{
	public class Code_listItem
	{
		private static object object_0;

		public string code { get; set; }

		public string name { get; set; }

		public int market_id { get; set; }

		public int continue_num { get; set; }

		public Code_listItem()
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

	public class DataItem
	{
		internal static object object_0;

		public int height { get; set; }

		public List<Code_listItem> code_list { get; set; }

		public int number { get; set; }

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
		internal static object object_0;

		public int status_code { get; set; }

		public List<DataItem> data { get; set; }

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

	public TtClass()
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

