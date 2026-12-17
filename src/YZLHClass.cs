using System.Collections.Generic;

namespace 简单复盘;

internal class YZLHClass
{
	public class BusinessListItem
	{
		private static object object_0;

		public string ID { get; set; }

		public string Name { get; set; }

		public BusinessListItem()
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

		public int GID { get; set; }

		public string Info { get; set; }

		public string ShortName { get; set; }

		public int Total { get; set; }

		public List<BusinessListItem> BusinessList { get; set; }

		public string MsgList { get; set; }

		public int Time { get; set; }

		public string errcode { get; set; }

		public double t { get; set; }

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

	internal static object object_0;

	public YZLHClass()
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

