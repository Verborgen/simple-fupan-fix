using System.Collections.Generic;

namespace 简单复盘;

internal class TuiJianClass
{
	public class Column
	{
		private static object object_0;

		public string ID { get; set; }

		public string Name { get; set; }

		public string Headic { get; set; }

		public Column()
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

	public class ImgList
	{
		private static object object_0;

		public List<string> List { get; set; }

		public int Type { get; set; }

		public ImgList()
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

	public class ListItem
	{
		internal static object object_0;

		public string ID { get; set; }

		public string Title { get; set; }

		public string ZhaiYao { get; set; }

		public string Type { get; set; }

		public int MsgType { get; set; }

		public int TuiJian { get; set; }

		public int IsJX { get; set; }

		public string CreateTime { get; set; }

		public Column Column { get; set; }

		public string img { get; set; }

		public ImgList imgList { get; set; }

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

	public class MsgTop
	{
		private static object object_0;

		public List<ListItem> List { get; set; }

		public MsgTop()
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

	public class StocksItem
	{
		internal static object object_0;

		public string Code { get; set; }

		public string Name { get; set; }

		public double Rate { get; set; }

		public int SetTop { get; set; }

		public StocksItem()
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

	public class TCop
	{
		internal static object object_0;

		public List<ListItem> List { get; set; }

		public int Time { get; set; }

		public TCop()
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

		public MsgTop MsgTop { get; set; }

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

	public TuiJianClass()
	{
	}

	internal static void smethod_0()
	{
	}

	internal static bool smethod_1()
	{
		return object_0 == null;
	}
}

