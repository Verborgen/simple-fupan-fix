using System.Collections.Generic;

namespace 简单复盘;

internal class YouZiClass
{
	public class ListItem
	{
		private static object object_0;

		public int Money { get; set; }

		public string ID { get; set; }

		public string Name { get; set; }

		public int D3 { get; set; }

		public string IncreaseAmount { get; set; }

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

	public class DongXiangItem
	{
		internal static object object_0;

		public string Sort { get; set; }

		public string ID { get; set; }

		public string ShortName { get; set; }

		public string Time { get; set; }

		public List<ListItem> List { get; set; }

		public int IsReview { get; set; }

		public DongXiangItem()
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

		public List<DongXiangItem> DongXiang { get; set; }

		public string Time { get; set; }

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
	}

	private static object object_0;

	public YouZiClass()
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

