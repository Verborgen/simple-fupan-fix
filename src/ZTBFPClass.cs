using System.Collections.Generic;

namespace 简单复盘;

internal class ZTBFPClass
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

		internal static void smethod_2()
		{
		}
	}

	public class Author
	{
		private static object object_0;

		public string ID { get; set; }

		public string Name { get; set; }

		public string HeadPic { get; set; }

		public string Desc { get; set; }

		public Author()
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

	public class AdvertItem
	{
		internal static object object_0;

		public string ID { get; set; }

		public string Position { get; set; }

		public string Dev { get; set; }

		public string ImageUrl { get; set; }

		public string Sort { get; set; }

		public string Vid { get; set; }

		public string WebUrl { get; set; }

		public string WebTitle { get; set; }

		public string RunTime { get; set; }

		public string isCutTime { get; set; }

		public string endTime { get; set; }

		public AdvertItem()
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

	public class BtnStr
	{
		private static object object_0;

		public string Pay { get; set; }

		public string Len { get; set; }

		public string Certifi { get; set; }

		public int Num { get; set; }

		public string OverTime { get; set; }

		public string Open { get; set; }

		public BtnStr()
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

	public class Msg
	{
		private static object object_0;

		public int ID { get; set; }

		public string Title { get; set; }

		public int MsgType { get; set; }

		public int CreateTime { get; set; }

		public int VoteCount { get; set; }

		public int ShareCount { get; set; }

		public string ZhaiYao { get; set; }

		public int GoodID { get; set; }

		public int GoodType { get; set; }

		public int TuiJian { get; set; }

		public int IsJX { get; set; }

		public int IsShare { get; set; }

		public int IsOpen { get; set; }

		public PubMess PubMess { get; set; }

		public Column Column { get; set; }

		public int CSub { get; set; }

		public List<string> Stock { get; set; }

		public string Content { get; set; }

		public Author Author { get; set; }

		public List<string> imgList { get; set; }

		public int Like { get; set; }

		public int Share { get; set; }

		public int Login { get; set; }

		public List<AdvertItem> Advert { get; set; }

		public BtnStr BtnStr { get; set; }

		public Msg()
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

		internal static void smethod_2()
		{
		}
	}

	public class LikeMsgItem
	{
		internal static object object_0;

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
		private static object object_0;

		public int CurTime { get; set; }

		public List<LikeMsgItem> LikeMsg { get; set; }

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

	public ZTBFPClass()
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

