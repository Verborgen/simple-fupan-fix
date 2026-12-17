using System.Collections.Generic;

namespace 简单复盘;

internal class imgClass
{
	public class PubMess
	{
		private static object object_0;

		public PubMess()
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

	public class Msg
	{
		internal static object object_0;

		public string Title { get; set; }

		public string Content { get; set; }

		public Msg()
		{
		}

		internal static bool smethod_0()
		{
			return object_0 == null;
		}
	}

	public class Column
	{
		internal static object object_0;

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

	public class LikeMsgItem
	{
		private static object object_0;

		public string ID { get; set; }

		public string Title { get; set; }

		public string Type { get; set; }

		public string CreateTime { get; set; }

		public Column Column { get; set; }

		public string TuiJian { get; set; }

		public string IsJX { get; set; }

		public string AuthorID { get; set; }

		public List<string> imgList { get; set; }

		public LikeMsgItem()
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

		public Msg Msg { get; set; }

		public int CurTime { get; set; }

		public double t { get; set; }

		public Root()
		{
		}

		internal static bool smethod_0()
		{
			return object_0 == null;
		}
	}

	internal static object object_0;

	public imgClass()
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

