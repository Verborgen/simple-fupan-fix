using System.Collections.Generic;

namespace 简单复盘;

internal class rqClass
{
	public class Data
	{
		internal static object object_0;

		public string stockcode { get; set; }

		public string stockname { get; set; }

		public List<string> rank_field { get; set; }

		public List<List<string>> rank_list { get; set; }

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

		public int status_code { get; set; }

		public string status_msg { get; set; }

		public Data data { get; set; }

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

	public rqClass()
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

