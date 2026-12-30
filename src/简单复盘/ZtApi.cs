using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace 简单复盘;

internal static class ZtApi
{
	public class VipPlate
	{
		public string Name = "";

		public string Reason = "";

		public string Day = "";

		public int Rank = 99;

		public int TopNum = 0;

		public string LongName = "";

		public string LongBan = "";

		public List<string> StockNames = new List<string>();
	}

	public class ThsBlock
	{
		public string Name = "";

		public List<string> Codes = new List<string>();

		public Dictionary<string, string> Industry = new Dictionary<string, string>();

		public Dictionary<string, string> Company = new Dictionary<string, string>();
	}

	public class KplPlate
	{
		public string Name = "";

		public Dictionary<string, string[]> Stocks = new Dictionary<string, string[]>();
	}

	private const string UA = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";

	private const string EmUt = "7eea3edcaed734bea9cbfc24409ed989";

	private const string ThsField = "199112,10,9001,330323,330324,330325,9002,330329,133971,133970,1968584,3475914,9003,9004";

	private static List<JObject> _dtCache;

	private static DateTime _dtCacheTime;

	private static readonly Dictionary<string, string> _httpCache;

	private static readonly Dictionary<string, DateTime> _httpCacheTime;

	private static readonly string[][] ThemeRules;

	private static readonly string[] ThemeNames;

	private static readonly object VipLock;

	private static List<VipPlate> VipCache;

	private static string VipCacheDay;

	private static string VipTokenValue;

	private static DateTime VipTokenTime;

	private static readonly object ThsBlockLock;

	private static List<ThsBlock> ThsBlockCache;

	private static DateTime ThsBlockDay;

	private const string KPL_UA = "Mozilla/5.0 (Linux; Android 7.1.2; SM-G973N Build/PPR1.190810.011; wv) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/92.0.4515.131 Mobile Safari/537.36;kaipanla 5.0.0.2";

	private static readonly object KplLock;

	private static List<KplPlate> KplCache;

	private static DateTime KplCacheDay;

	private static int KplLoading;

	private static readonly object NewsLock;

	private static List<string[]> NewsItems;

	private static DateTime NewsStamp;

	private static int NewsLoading;

	private static readonly string[] NewsGoodWords;

	private static readonly string[] NewsBadWords;

	private static readonly string[] NewsPanelWords;

	static ZtApi()
	{
		_dtCacheTime = DateTime.MinValue;
		_httpCache = new Dictionary<string, string>();
		_httpCacheTime = new Dictionary<string, DateTime>();
		ThemeRules = new string[19][]
		{
			new string[6] { "丝杠", "减速器", "灵巧手", "关节模组", "机器人", "电子皮肤" },
			new string[3] { "存储", "内存", "颗粒" },
			new string[7] { "模拟芯片", "芯片", "半导体", "光刻", "晶圆", "封测", "射频" },
			new string[6] { "算力", "IDC", "数据中心", "液冷", "服务器", "昇腾" },
			new string[4] { "网络安全", "数据安全", "信创", "智慧政务" },
			new string[1] { "量子" },
			new string[4] { "核聚变", "核电", "核能", "同位素" },
			new string[11]
			{
				"并购", "收购", "重组", "参股", "实控人", "重整", "易主", "借壳", "协议转让", "资产注入",
				"投资"
			},
			new string[7] { "固态电池", "锂电", "电解液", "正极", "负极", "隔膜", "钠电" },
			new string[4] { "光伏", "硅料", "钙钛矿", "组件" },
			new string[6] { "卫星", "航天", "火箭", "低空", "eVTOL", "无人机" },
			new string[4] { "军工", "导弹", "雷达", "军贸" },
			new string[5] { "白酒", "食品", "饮料", "餐饮", "零食" },
			new string[4] { "零售", "百货", "商超", "免税" },
			new string[6] { "疫苗", "创新药", "医药", "CXO", "器械", "中药" },
			new string[4] { "光通信", "光模块", "CPO", "光纤" },
			new string[3] { "稀土", "永磁", "钕铁硼" },
			new string[4] { "电网", "特高压", "变压器", "储能" },
			new string[4] { "汽车", "整车", "智驾", "智能驾驶" }
		};
		ThemeNames = new string[19]
		{
			"人形机器人", "存储芯片", "芯片", "算力", "信创", "量子科技", "核聚变/核电", "并购重组", "锂电池", "光伏",
			"商业航天", "军工", "大消费", "零售", "医药", "光通信", "稀土永磁", "电力设备", "汽车产业链"
		};
		VipLock = new object();
		VipCacheDay = "";
		VipTokenValue = "";
		VipTokenTime = DateTime.MinValue;
		ThsBlockLock = new object();
		ThsBlockDay = DateTime.MinValue;
		KplLock = new object();
		KplCacheDay = DateTime.MinValue;
		NewsLock = new object();
		NewsItems = null;
		NewsStamp = DateTime.MinValue;
		NewsLoading = 0;
		NewsGoodWords = new string[30]
		{
			"政策", "发布", "印发", "签约", "中标", "获批", "涨价", "提价", "突破", "合作",
			"订单", "投资", "投产", "并购", "重组", "试点", "规划", "支持", "鼓励", "补贴",
			"扩容", "量产", "落地", "增持", "扩产", "开工", "开工", "立项", "首发", "量产"
		};
		NewsBadWords = new string[25]
		{
			"走低", "下跌", "跌停", "收评", "收盘", "下滑", "亏损", "减持", "调查", "处罚",
			"风险提示", "异常波动", "股价异动", "澄清", "问询", "关注函", "监管", "立案", "退市", "普涨",
			"跌回", "降价", "下调价格", "遇冷", "承压"
		};
		NewsPanelWords = new string[7] { "短线拉升", "直线拉升", "盘中", "涨停", "封板", "走强", "板块异动" };
		try
		{
			ServicePointManager.DefaultConnectionLimit = 32;
			ServicePointManager.Expect100Continue = false;
			ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
		}
		catch
		{
		}
	}

	public static string TryResolve(string url)
	{
		string text = Resolve(url);
		if (Environment.GetEnvironmentVariable("ZTAPI_LOG") == "1" && text != null)
		{
			try
			{
				File.AppendAllText("ztapi.log", DateTime.Now.ToString("HH:mm:ss") + " " + url + "\r\n" + text + "\r\n\r\n", Encoding.UTF8);
			}
			catch
			{
			}
		}
		return text;
	}

	private static string Resolve(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return null;
		}
		if (url.IndexOf("xuangubao", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return null;
		}
		try
		{
			if (url.IndexOf("/api/pool/detail", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				Match match = Regex.Match(url, "pool_name=([a-z_]+)");
				string pool = (match.Success ? match.Groups[1].Value : "");
				return BuildPool(pool, ParseDate(url));
			}
			if (url.IndexOf("/api/market_indicator/line", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				Match match2 = Regex.Match(url, "fields=([a-z_,]+)");
				return BuildIndicator(match2.Success ? match2.Groups[1].Value : "", ParseDate(url));
			}
			if (url.IndexOf("/api/surge_stock/", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return "{\"code\":200,\"message\":\"\",\"data\":{\"items\":[]}}";
			}
		}
		catch
		{
		}
		return "{}";
	}

	private static DateTime ParseDate(string url)
	{
		Match match = Regex.Match(url, "date=(\\d{4})-(\\d{2})-(\\d{2})");
		if (match.Success)
		{
			try
			{
				return new DateTime(int.Parse(match.Groups[1].Value), int.Parse(match.Groups[2].Value), int.Parse(match.Groups[3].Value));
			}
			catch
			{
			}
		}
		return DateTime.Today;
	}

	private static string BuildPool(string pool, DateTime date)
	{
		return pool switch
		{
			"limit_up" => BuildLimitUp(date), 
			"limit_down" => BuildLimitDown(date), 
			"limit_up_broken" => BuildBroken(date), 
			"yesterday_limit_up" => BuildYesterday(date), 
			_ => "{}", 
		};
	}

	private static string BuildLimitUp(DateTime date)
	{
		string day = date.ToString("yyyyMMdd");
		List<JObject> emPool = GetEmPool("getTopicZTPool", day, "fbt:asc");
		JObject thsPool = GetThsPool(date);
		List<JObject> list = ((thsPool == null) ? null : ((thsPool["data"] == null) ? null : ((!(thsPool["data"]["info"] is JArray)) ? null : ToList(thsPool["data"]["info"] as JArray))));
		Dictionary<string, JObject> dictionary = new Dictionary<string, JObject>();
		if (list != null)
		{
			foreach (JObject item in list)
			{
				string text = Str(item["code"]);
				if (text.Length > 0 && !dictionary.ContainsKey(text))
				{
					dictionary.Add(text, item);
				}
			}
		}
		Dictionary<string, JObject> dictionary2 = null;
		if (emPool != null && emPool.Count > 0)
		{
			List<string> list2 = new List<string>();
			foreach (JObject item2 in emPool)
			{
				string text2 = Str(item2["c"]);
				if (text2.Length > 0)
				{
					list2.Add(text2);
				}
			}
			dictionary2 = GetQuotes(list2);
		}
		Dictionary<string, string[]> thsBlockTop = GetThsBlockTop(date);
		List<JObject> list3 = new List<JObject>();
		HashSet<string> hashSet = new HashSet<string>();
		if (emPool != null)
		{
			foreach (JObject item3 in emPool)
			{
				string text3 = Str(item3["c"]);
				if (text3.Length == 0 || hashSet.Contains(text3))
				{
					continue;
				}
				hashSet.Add(text3);
				dictionary.TryGetValue(text3, out var value);
				JObject jObject = NewItem(text3, Str(item3["n"]));
				double num = Num(item3["p"]) / 1000.0;
				double num2 = Num(item3["ltsz"]);
				double num3 = Num(item3["fund"]);
				jObject["price"] = num;
				jObject["change_percent"] = Num(item3["zdp"]) / 100.0;
				jObject["turnover_ratio"] = Num(item3["hs"]) / 100.0;
				jObject["buy_lock_volume_ratio"] = ((num2 > 0.0) ? (num3 / num2) : 0.0);
				jObject["non_restricted_capital"] = num2;
				jObject["total_capital"] = Num(item3["tshare"]);
				jObject["limit_up_days"] = (int)Num(item3["lbc"]);
				jObject["break_limit_up_times"] = (int)Num(item3["zbc"]);
				jObject["first_limit_up"] = ToEpoch(date, Num(item3["fbt"]));
				jObject["last_limit_up"] = ToEpoch(date, Num(item3["lbt"]));
				JToken jToken = item3["zttj"];
				if (jToken != null)
				{
					jObject["m_days_n_boards_days"] = (int)Num(jToken["days"]);
					jObject["m_days_n_boards_boards"] = (int)Num(jToken["ct"]);
				}
				string reason = ((value == null) ? "" : Str(value["reason_type"]));
				string industry = Str(item3["hybk"]);
				if (dictionary2 != null && dictionary2.TryGetValue(text3, out var value2))
				{
					string text4 = Str(value2["f100"]);
					if (text4.Length > 0)
					{
						industry = text4;
					}
				}
				jObject["surge_reason"] = BuildReason(text3, reason, industry, Lookup(thsBlockTop, text3));
				list3.Add(jObject);
			}
		}
		if (list != null)
		{
			foreach (JObject item4 in list)
			{
				string text5 = Str(item4["code"]);
				if (text5.Length != 0 && !hashSet.Contains(text5))
				{
					hashSet.Add(text5);
					JObject jObject2 = NewItem(text5, Str(item4["name"]));
					ParseHighDays((long)Num(item4["high_days_value"]), Str(item4["high_days"]), out var days, out var boards);
					double num4 = Num(item4["currency_value"]);
					jObject2["price"] = Num(item4["latest"]);
					jObject2["change_percent"] = Num(item4["change_rate"]) / 100.0;
					jObject2["turnover_ratio"] = Num(item4["turnover_rate"]) / 100.0;
					jObject2["buy_lock_volume_ratio"] = ((num4 > 0.0) ? (Num(item4["order_amount"]) / num4) : 0.0);
					jObject2["non_restricted_capital"] = num4;
					jObject2["total_capital"] = num4;
					jObject2["limit_up_days"] = boards;
					jObject2["break_limit_up_times"] = (int)Num(item4["open_num"]);
					jObject2["first_limit_up"] = (long)Num(item4["first_limit_up_time"]);
					jObject2["last_limit_up"] = (long)Num(item4["last_limit_up_time"]);
					jObject2["m_days_n_boards_days"] = days;
					jObject2["m_days_n_boards_boards"] = boards;
					jObject2["surge_reason"] = BuildReason(text5, Str(item4["reason_type"]), "", Lookup(thsBlockTop, text5));
					list3.Add(jObject2);
				}
			}
		}
		list3.Sort(delegate(JObject a, JObject b)
		{
			int num5 = (int)Num(a["limit_up_days"]);
			int num6 = (int)Num(b["limit_up_days"]);
			return (num5 != num6) ? num6.CompareTo(num5) : Num(a["first_limit_up"]).CompareTo(Num(b["first_limit_up"]));
		});
		return Wrap(list3);
	}

	private static string BuildLimitDown(DateTime date)
	{
		List<JObject> emPool = GetEmPool("getTopicDTPool", date.ToString("yyyyMMdd"), "fund:asc");
		List<JObject> list = new List<JObject>();
		HashSet<string> hashSet = new HashSet<string>();
		if (emPool != null)
		{
			foreach (JObject item in emPool)
			{
				string text = Str(item["c"]);
				if (text.Length != 0 && !hashSet.Contains(text))
				{
					hashSet.Add(text);
					JObject jObject = NewItem(text, Str(item["n"]));
					double num = Num(item["ltsz"]);
					long num2 = ToEpoch(date, Num(item["lbt"]));
					jObject["price"] = Num(item["p"]) / 1000.0;
					jObject["change_percent"] = Num(item["zdp"]) / 100.0;
					jObject["turnover_ratio"] = Num(item["hs"]) / 100.0;
					jObject["non_restricted_capital"] = num;
					jObject["total_capital"] = Num(item["tshare"]);
					jObject["break_limit_up_times"] = (int)Num(item["oc"]);
					jObject["limit_down_days"] = (int)Num(item["days"]);
					jObject["buy_lock_volume_ratio"] = 0;
					jObject["first_limit_down"] = num2;
					jObject["last_limit_down"] = num2;
					jObject["sell_lock_volume_ratio"] = ((num > 0.0) ? (Num(item["fund"]) / num) : 0.0);
					list.Add(jObject);
				}
			}
		}
		foreach (JObject item2 in (date.Date == DateTime.Today) ? GetEmDownList() : new List<JObject>())
		{
			string text2 = Str(item2["c"]);
			if (text2.Length != 0 && !hashSet.Contains(text2))
			{
				hashSet.Add(text2);
				bool flag = item2["closed"] != null && item2["closed"].Type == JTokenType.Boolean && item2["closed"].Value<bool>();
				JObject jObject2 = NewItem(text2, Str(item2["n"]));
				jObject2["price"] = Num(item2["p"]);
				jObject2["change_percent"] = Num(item2["chg"]) / 100.0;
				jObject2["turnover_ratio"] = Num(item2["turn"]) / 100.0;
				jObject2["non_restricted_capital"] = Num(item2["ltsz"]);
				jObject2["total_capital"] = Num(item2["tsz"]);
				jObject2["break_limit_up_times"] = ((!flag) ? 1 : 0);
				jObject2["limit_down_days"] = 1;
				jObject2["buy_lock_volume_ratio"] = 0;
				jObject2["first_limit_down"] = ToEpoch(date, flag ? 150000.0 : 93500.0);
				jObject2["last_limit_down"] = ToEpoch(date, flag ? 150000.0 : 93500.0);
				jObject2["sell_lock_volume_ratio"] = 0;
				list.Add(jObject2);
			}
		}
		list.Sort(delegate(JObject a, JObject b)
		{
			int num3 = (int)Num(a["break_limit_up_times"]);
			int num4 = (int)Num(b["break_limit_up_times"]);
			return (num3 != num4) ? num3.CompareTo(num4) : Num(a["change_percent"]).CompareTo(Num(b["change_percent"]));
		});
		return Wrap(list);
	}

	private static List<JObject> GetEmDownList()
	{
		if (_dtCache != null && (DateTime.Now - _dtCacheTime).TotalSeconds < 120.0)
		{
			return _dtCache;
		}
		List<JObject> list = new List<JObject>();
		try
		{
			string url = "https://push2.eastmoney.com/api/qt/clist/get?pn=1&pz=400&po=0&np=1&fltt=2&invt=2&fid=f3&fs=m:0+t:6,m:0+t:80,m:1+t:2,m:1+t:23,m:0+t:81+s:2048&fields=f2,f3,f8,f12,f14,f15,f18,f20,f21";
			JObject jObject = JObject.Parse(HttpGet(url, "https://quote.eastmoney.com/"));
			JArray jArray = ((jObject["data"] == null) ? null : (jObject["data"]["diff"] as JArray));
			if (jArray != null)
			{
				foreach (JToken item in (IEnumerable<JToken>)jArray)
				{
					string text = Str(item["f12"]);
					string text2 = Str(item["f14"]);
					double num = Num(item["f2"]);
					double num2 = Num(item["f18"]);
					if (text.Length == 0 || num2 <= 0.0 || num <= 0.0)
					{
						continue;
					}
					double num3 = 0.1;
					if (text.StartsWith("30") || text.StartsWith("68"))
					{
						num3 = 0.2;
					}
					else if (text.StartsWith("8") || text.StartsWith("4") || text.StartsWith("9"))
					{
						num3 = 0.3;
					}
					List<double> list2 = new List<double>();
					list2.Add(num3);
					if (text2.IndexOf("ST", StringComparison.Ordinal) >= 0 && num3 == 0.1)
					{
						list2.Add(0.05);
					}
					double num4 = Num(item["f15"]);
					bool flag = false;
					bool flag2 = false;
					foreach (double item2 in list2)
					{
						double num5 = Math.Round(num2 * (1.0 - item2), 2, MidpointRounding.AwayFromZero);
						if (Math.Abs(num - num5) <= 0.006)
						{
							flag = true;
						}
						if (num4 > 0.0 && Math.Abs(num4 - num5) <= 0.006)
						{
							flag2 = true;
						}
					}
					if (flag || flag2)
					{
						JObject jObject2 = new JObject();
						jObject2["c"] = text;
						jObject2["n"] = text2;
						jObject2["p"] = num;
						jObject2["chg"] = Num(item["f3"]);
						jObject2["turn"] = Num(item["f8"]);
						jObject2["ltsz"] = Num(item["f21"]);
						jObject2["tsz"] = Num(item["f20"]);
						jObject2["closed"] = flag;
						list.Add(jObject2);
					}
				}
			}
		}
		catch
		{
		}
		_dtCache = list;
		_dtCacheTime = DateTime.Now;
		return list;
	}

	private static string BuildBroken(DateTime date)
	{
		List<JObject> emPool = GetEmPool("getTopicZBPool", date.ToString("yyyyMMdd"), "fbt:asc");
		List<JObject> list = new List<JObject>();
		if (emPool != null)
		{
			foreach (JObject item in emPool)
			{
				string text = Str(item["c"]);
				if (text.Length != 0)
				{
					JObject jObject = NewItem(text, Str(item["n"]));
					long num = ToEpoch(date, Num(item["fbt"]));
					jObject["price"] = Num(item["p"]) / 1000.0;
					jObject["change_percent"] = Num(item["zdp"]) / 100.0;
					jObject["turnover_ratio"] = Num(item["hs"]) / 100.0;
					jObject["non_restricted_capital"] = Num(item["ltsz"]);
					jObject["total_capital"] = Num(item["tshare"]);
					jObject["break_limit_up_times"] = (int)Num(item["zbc"]);
					jObject["first_limit_up"] = num;
					jObject["last_break_limit_up"] = num;
					JToken jToken = item["zttj"];
					if (jToken != null && (int)Num(jToken["days"]) > 1)
					{
						jObject["yesterday_limit_up_days"] = (int)Num(jToken["ct"]);
					}
					jObject["surge_reason"] = BuildReason(text, "", Str(item["hybk"]), null);
					list.Add(jObject);
				}
			}
		}
		return Wrap(list);
	}

	private static string BuildYesterday(DateTime date)
	{
		bool flag = date.Date == DateTime.Today;
		DateTime date2 = PreviousTradeDay(date);
		JObject jObject = null;
		JArray jArray = null;
		for (int i = 0; i < 8; i++)
		{
			jObject = GetThsPool(date2);
			jArray = ((jObject == null) ? null : ((jObject["data"] == null) ? null : (jObject["data"]["info"] as JArray)));
			if (jArray != null && jArray.Count > 0)
			{
				break;
			}
			date2 = PreviousTradeDay(date2);
		}
		if (jArray == null || jArray.Count == 0)
		{
			return "{}";
		}
		if (Environment.GetEnvironmentVariable("ZTAPI_LOG") == "1")
		{
			try
			{
				string text = jArray[0].ToString(Formatting.None);
				File.AppendAllText("ztapi.log", "PREV=" + date2.ToString("yyyy-MM-dd") + " n=" + jArray.Count + " first=" + ((text.Length > 1500) ? text.Substring(0, 1500) : text) + "\r\n\r\n", Encoding.UTF8);
			}
			catch
			{
			}
		}
		List<string> list = new List<string>();
		Dictionary<string, JObject> dictionary = new Dictionary<string, JObject>();
		if (flag)
		{
			foreach (JToken item in (IEnumerable<JToken>)jArray)
			{
				string text2 = Str(item["code"]);
				if (text2.Length > 0)
				{
					list.Add(text2);
				}
			}
			dictionary = GetQuotes(list);
		}
		List<JObject> list2 = new List<JObject>();
		foreach (JToken item2 in (IEnumerable<JToken>)jArray)
		{
			string text3 = Str(item2["code"]);
			if (text3.Length == 0)
			{
				continue;
			}
			JObject jObject2 = NewItem(text3, Str(item2["name"]));
			ParseHighDays((long)Num(item2["high_days_value"]), Str(item2["high_days"]), out var _, out var boards);
			double num = Num(item2["currency_value"]);
			double num2 = Num(item2["latest"]);
			double num3 = Num(item2["change_rate"]) / 100.0;
			double num4 = Num(item2["turnover_rate"]) / 100.0;
			double num5 = num;
			if (dictionary.TryGetValue(text3, out var value))
			{
				if (value["f2"] != null)
				{
					num2 = Num(value["f2"]);
				}
				if (value["f3"] != null)
				{
					num3 = Num(value["f3"]) / 100.0;
				}
				if (value["f8"] != null)
				{
					num4 = Num(value["f8"]) / 100.0;
				}
				if (value["f21"] != null)
				{
					num = Num(value["f21"]);
				}
				if (value["f20"] != null)
				{
					num5 = Num(value["f20"]);
				}
			}
			jObject2["price"] = num2;
			jObject2["change_percent"] = num3;
			jObject2["turnover_ratio"] = num4;
			jObject2["non_restricted_capital"] = num;
			jObject2["total_capital"] = num5;
			jObject2["yesterday_limit_up_days"] = boards;
			jObject2["yesterday_first_limit_up"] = (long)Num(item2["first_limit_up_time"]);
			jObject2["yesterday_last_limit_up"] = (long)Num(item2["last_limit_up_time"]);
			jObject2["surge_reason"] = BuildReason(text3, Str(item2["reason_type"]), "", null);
			list2.Add(jObject2);
		}
		return Wrap(list2);
	}

	private static string BuildIndicator(string fields, DateTime date)
	{
		JObject jObject = new JObject();
		if (fields.IndexOf("rise_count") >= 0)
		{
			GetBreadth(out var up, out var down);
			jObject["rise_count"] = up;
			jObject["fall_count"] = down;
		}
		else if (fields.IndexOf("limit_up_broken") >= 0)
		{
			int broken = 0;
			int zt = 0;
			int dn = 0;
			GetBrokenStat(date, out broken);
			GetLimitCount(date, out zt, out dn);
			jObject["limit_up_broken_count"] = broken;
			jObject["limit_up_broken_ratio"] = ((broken + zt > 0) ? ((double)broken / (double)(broken + zt)) : 0.0);
		}
		else
		{
			int up2 = 0;
			int down2 = 0;
			GetLimitCount(date, out up2, out down2);
			jObject["limit_up_count"] = up2;
			jObject["limit_down_count"] = down2;
		}
		JArray jArray = new JArray();
		jArray.Add(jObject);
		JObject jObject2 = new JObject();
		jObject2["code"] = 200;
		jObject2["message"] = "";
		jObject2["data"] = jArray;
		return jObject2.ToString(Formatting.None);
	}

	public static string GetMarketSummary()
	{
		try
		{
			double num = 0.0;
			try
			{
				string url = "https://push2.eastmoney.com/api/qt/ulist.np/get?fltt=2&secids=1.000001,0.399001&fields=f6,f12";
				JObject jObject = JObject.Parse(HttpGet(url, "https://quote.eastmoney.com/"));
				JArray jArray = ((jObject["data"] == null) ? null : (jObject["data"]["diff"] as JArray));
				if (jArray != null)
				{
					foreach (JToken item in (IEnumerable<JToken>)jArray)
					{
						num += Num(item["f6"]);
					}
				}
			}
			catch
			{
			}
			double num2 = 0.0;
			List<JObject> emPool = GetEmPool("getTopicZTPool", DateTime.Today.ToString("yyyyMMdd"), "fbt:asc");
			foreach (JObject item2 in emPool)
			{
				num2 += Num(item2["fund"]);
			}
			if (num <= 0.0)
			{
				return null;
			}
			return "两市成交额：" + (num / 100000000.0).ToString("F0") + "亿  打板资金：" + (num2 / 100000000.0).ToString("F2") + "亿";
		}
		catch
		{
			return null;
		}
	}

	private static string HttpGet(string url, string referer)
	{
		lock (_httpCache)
		{
			if (_httpCache.TryGetValue(url, out var value) && _httpCacheTime.TryGetValue(url, out var value2) && (DateTime.Now - value2).TotalSeconds < 15.0)
			{
				return value;
			}
		}
		HttpHelper httpHelper = new HttpHelper();
		HttpItem item = new HttpItem
		{
			URL = url,
			Method = "GET",
			Timeout = 7000,
			ReadWriteTimeout = 7000,
			IsToLower = false,
			Cookie = "",
			UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36",
			Accept = "*/*",
			ContentType = "application/x-www-form-urlencoded",
			Referer = referer,
			Postdata = "",
			ResultType = ResultType.String
		};
		string html = httpHelper.GetHtml(item).Html;
		if (!string.IsNullOrEmpty(html) && html.Length > 30)
		{
			lock (_httpCache)
			{
				_httpCache[url] = html;
				_httpCacheTime[url] = DateTime.Now;
			}
		}
		return html;
	}

	public static void Prewarm(DateTime date)
	{
		string day = date.ToString("yyyyMMdd");
		bool flag = date.Date == DateTime.Today;
		List<Task> list = new List<Task>();
		list.Add(Task.Run(delegate
		{
			try
			{
				GetEmPool("getTopicZTPool", day, "fbt:asc");
			}
			catch
			{
			}
		}));
		list.Add(Task.Run(delegate
		{
			try
			{
				GetThsPool(date);
			}
			catch
			{
			}
		}));
		list.Add(Task.Run(delegate
		{
			try
			{
				GetEmPool("getTopicDTPool", day, "fund:asc");
			}
			catch
			{
			}
		}));
		list.Add(Task.Run(delegate
		{
			try
			{
				GetEmPool("getTopicZBPool", day, "fbt:asc");
			}
			catch
			{
			}
		}));
		list.Add(Task.Run(delegate
		{
			try
			{
				GetBreadth(out var _, out var _);
			}
			catch
			{
			}
		}));
		list.Add(Task.Run(delegate
		{
			try
			{
				HttpGet("https://push2ex.eastmoney.com/getTopicZTPool?ut=7eea3edcaed734bea9cbfc24409ed989&dpt=wz.ztzt&Pageindex=0&pagesize=1&sort=fbt%3Aasc&date=" + day, "https://quote.eastmoney.com/");
			}
			catch
			{
			}
		}));
		list.Add(Task.Run(delegate
		{
			try
			{
				HttpGet("https://push2ex.eastmoney.com/getTopicDTPool?ut=7eea3edcaed734bea9cbfc24409ed989&dpt=wz.ztzt&Pageindex=0&pagesize=1&sort=fund%3Aasc&date=" + day, "https://quote.eastmoney.com/");
			}
			catch
			{
			}
		}));
		list.Add(Task.Run(delegate
		{
			try
			{
				HttpGet("https://push2ex.eastmoney.com/getTopicZBPool?ut=7eea3edcaed734bea9cbfc24409ed989&dpt=wz.ztzt&Pageindex=0&pagesize=1&sort=fbt%3Aasc&date=" + day, "https://quote.eastmoney.com/");
			}
			catch
			{
			}
		}));
		if (flag)
		{
			list.Add(Task.Run(delegate
			{
				try
				{
					GetEmDownList();
				}
				catch
				{
				}
			}));
		}
		list.Add(Task.Run(delegate
		{
			try
			{
				HttpGet("https://push2.eastmoney.com/api/qt/ulist.np/get?fltt=2&secids=1.000001,0.399001&fields=f6,f12", "https://quote.eastmoney.com/");
			}
			catch
			{
			}
		}));
		try
		{
			Task.WaitAll(list.ToArray(), 9000);
		}
		catch
		{
		}
	}

	private static List<JObject> GetEmPool(string api, string day, string sort)
	{
		List<JObject> list = FetchEmPool(api, day, sort, 200);
		if (list.Count == 0)
		{
			Thread.Sleep(400);
			list = FetchEmPool(api, day, sort, 50);
		}
		return list;
	}

	private static List<JObject> FetchEmPool(string api, string day, string sort, int pageSize)
	{
		List<JObject> list = new List<JObject>();
		try
		{
			for (int i = 0; i < 6; i++)
			{
				string url = "https://push2ex.eastmoney.com/" + api + "?ut=7eea3edcaed734bea9cbfc24409ed989&dpt=wz.ztzt&Pageindex=" + i + "&pagesize=" + pageSize + "&sort=" + Uri.EscapeDataString(sort) + "&date=" + day;
				string text = HttpGet(url, "https://quote.eastmoney.com/");
				if (string.IsNullOrEmpty(text) || text.Length < 20)
				{
					break;
				}
				JObject jObject = JObject.Parse(text);
				if (jObject["data"] == null || jObject["data"]["pool"] == null || !(jObject["data"]["pool"] is JArray { Count: not 0 } jArray))
				{
					break;
				}
				foreach (JToken item2 in (IEnumerable<JToken>)jArray)
				{
					if (item2 is JObject item)
					{
						list.Add(item);
					}
				}
				if (jArray.Count < pageSize)
				{
					break;
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private static JObject GetThsPool(DateTime date)
	{
		try
		{
			string url = "https://data.10jqka.com.cn/dataapi/limit_up/limit_up_pool?page=1&limit=100&field=199112,10,9001,330323,330324,330325,9002,330329,133971,133970,1968584,3475914,9003,9004&filter=HS,GEM2STAR,ST&order_field=330324&order_type=0&date=" + date.ToString("yyyyMMdd");
			string text = HttpGet(url, "https://data.10jqka.com.cn/datacenterph/limitup/limtupInfo.html");
			if (string.IsNullOrEmpty(text) || text.Length < 30)
			{
				return null;
			}
			JObject jObject = JObject.Parse(text);
			if (jObject["status_code"] == null || Str(jObject["status_code"]) != "0")
			{
				return null;
			}
			return jObject;
		}
		catch
		{
			return null;
		}
	}

	private static Dictionary<string, string[]> GetThsBlockTop(DateTime date)
	{
		Dictionary<string, string[]> dictionary = new Dictionary<string, string[]>();
		try
		{
			string url = "https://data.10jqka.com.cn/dataapi/limit_up/block_top?filter=HS,GEM2STAR,ST&filter_type=1&date=" + date.ToString("yyyyMMdd");
			string text = HttpGet(url, "https://data.10jqka.com.cn/datacenterph/limitup/limtupInfo.html");
			if (string.IsNullOrEmpty(text) || text.Length < 30)
			{
				return dictionary;
			}
			JObject jObject = JObject.Parse(text);
			if (!(jObject["data"] is JArray jArray))
			{
				return dictionary;
			}
			foreach (JToken item in (IEnumerable<JToken>)jArray)
			{
				if (!(item["stock_list"] is JArray jArray2))
				{
					continue;
				}
				foreach (JToken item2 in (IEnumerable<JToken>)jArray2)
				{
					string text2 = Str(item2["code"]);
					string text3 = Str(item2["reason_info"]);
					if (text2.Length != 0 && text3.Length != 0 && !dictionary.ContainsKey(text2))
					{
						dictionary[text2] = SplitReason(text3);
					}
				}
			}
		}
		catch
		{
		}
		return dictionary;
	}

	private static string[] SplitReason(string info)
	{
		string text = info.Replace("\r", "");
		int num = text.IndexOf("行业原因");
		int num2 = text.IndexOf("公司原因");
		string s = "";
		string s2 = "";
		if (num >= 0)
		{
			int num3 = text.IndexOf('\n', num);
			int num4 = ((num2 > num) ? num2 : text.Length);
			if (num3 < 0 || num3 > num4)
			{
				num3 = num + 4;
				s = text.Substring(num3, num4 - num3);
			}
			else
			{
				s = text.Substring(num3 + 1, num4 - num3 - 1);
			}
		}
		if (num2 >= 0)
		{
			int num5 = text.IndexOf('\n', num2);
			s2 = ((num5 < 0) ? text.Substring(num2 + 4) : text.Substring(num5 + 1));
		}
		else if (num < 0)
		{
			s2 = text;
		}
		return new string[3]
		{
			Squash(s),
			Squash(s2),
			Squash(text)
		};
	}

	private static string Squash(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		int num = s.IndexOf("免责声明");
		if (num > 0)
		{
			s = s.Substring(0, num);
		}
		string[] array = s.Split('\n');
		StringBuilder stringBuilder = new StringBuilder();
		string[] array2 = array;
		foreach (string text in array2)
		{
			string text2 = Regex.Replace(text.Trim(), "^\\d+[、.．]\\s*", "").Trim();
			if (text2.Length != 0)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append(text2);
			}
		}
		string text3 = stringBuilder.ToString().Trim();
		while (text3.Length > 0 && "，；、,; ".IndexOf(text3[text3.Length - 1]) >= 0)
		{
			text3 = text3.Substring(0, text3.Length - 1);
		}
		return text3;
	}

	public static string NormalizeTheme(string theme)
	{
		if (string.IsNullOrEmpty(theme))
		{
			return theme;
		}
		for (int i = 0; i < ThemeRules.Length; i++)
		{
			string[] array = ThemeRules[i];
			foreach (string value in array)
			{
				if (theme.IndexOf(value, StringComparison.Ordinal) >= 0)
				{
					return ThemeNames[i];
				}
			}
		}
		return theme;
	}

	private static Dictionary<string, JObject> GetQuotes(List<string> codes)
	{
		Dictionary<string, JObject> dictionary = new Dictionary<string, JObject>();
		if (codes == null || codes.Count == 0)
		{
			return dictionary;
		}
		for (int i = 0; i < codes.Count; i += 50)
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				int num = Math.Min(i + 50, codes.Count);
				for (int j = i; j < num; j++)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append(codes[j].StartsWith("6") ? "1." : "0.").Append(codes[j]);
				}
				string url = "https://push2.eastmoney.com/api/qt/ulist.np/get?fltt=2&secids=" + stringBuilder?.ToString() + "&fields=f2,f3,f8,f12,f20,f21,f100";
				JArray jArray = null;
				for (int k = 0; k < 2; k++)
				{
					if (jArray != null)
					{
						break;
					}
					if (k > 0)
					{
						Thread.Sleep(350);
					}
					try
					{
						string text = HttpGet(url, "https://quote.eastmoney.com/");
						if (!string.IsNullOrEmpty(text) && text.Length >= 20)
						{
							JObject jObject = JObject.Parse(text);
							jArray = ((jObject["data"] == null) ? null : (jObject["data"]["diff"] as JArray));
						}
					}
					catch
					{
					}
				}
				if (jArray == null)
				{
					continue;
				}
				foreach (JToken item in (IEnumerable<JToken>)jArray)
				{
					if (item is JObject jObject2)
					{
						string text2 = Str(jObject2["f12"]);
						if (text2.Length > 0 && !dictionary.ContainsKey(text2))
						{
							dictionary.Add(text2, jObject2);
						}
					}
				}
			}
			catch
			{
			}
		}
		return dictionary;
	}

	private static void GetBreadth(out int up, out int down)
	{
		up = 0;
		down = 0;
		try
		{
			string url = "https://push2.eastmoney.com/api/qt/ulist.np/get?fltt=2&secids=1.000001,0.399106&fields=f12,f14,f104,f105";
			string json = HttpGet(url, "https://quote.eastmoney.com/");
			JObject jObject = JObject.Parse(json);
			JArray jArray = ((jObject["data"] == null) ? null : (jObject["data"]["diff"] as JArray));
			if (jArray == null)
			{
				return;
			}
			foreach (JToken item in (IEnumerable<JToken>)jArray)
			{
				up += (int)Num(item["f104"]);
				down += (int)Num(item["f105"]);
			}
		}
		catch
		{
		}
	}

	public static string GetStatText(DateTime date)
	{
		int up = 0;
		int down = 0;
		int broken = 0;
		try
		{
			GetLimitCount(date, out up, out down);
			GetBrokenStat(date, out broken);
		}
		catch
		{
		}
		return "涨停：" + up + "   跌停：" + down + "   炸板：" + broken;
	}

	private static void GetLimitCount(DateTime date, out int up, out int down)
	{
		up = 0;
		down = 0;
		bool flag = date.Date == DateTime.Today;
		try
		{
			string text = date.ToString("yyyyMMdd");
			string url = "https://push2ex.eastmoney.com/getTopicZTPool?ut=7eea3edcaed734bea9cbfc24409ed989&dpt=wz.ztzt&Pageindex=0&pagesize=1&sort=fbt%3Aasc&date=" + text;
			JObject jObject = JObject.Parse(HttpGet(url, "https://quote.eastmoney.com/"));
			if (jObject["data"] != null)
			{
				up = (int)Num(jObject["data"]["tc"]);
			}
			string url2 = "https://push2ex.eastmoney.com/getTopicDTPool?ut=7eea3edcaed734bea9cbfc24409ed989&dpt=wz.ztzt&Pageindex=0&pagesize=1&sort=fund%3Aasc&date=" + text;
			JObject jObject2 = JObject.Parse(HttpGet(url2, "https://quote.eastmoney.com/"));
			if (jObject2["data"] != null)
			{
				down = (int)Num(jObject2["data"]["tc"]);
			}
		}
		catch
		{
		}
		if (up > 0 || down > 0)
		{
			if (up > 0)
			{
				try
				{
					JObject thsPool = GetThsPool(date);
					JArray jArray = ((thsPool == null || thsPool["data"] == null) ? null : (thsPool["data"]["info"] as JArray));
					if (jArray != null)
					{
						int num = 0;
						foreach (JObject item in ToList(jArray))
						{
							if (Str(item["name"]).IndexOf("ST", StringComparison.Ordinal) >= 0)
							{
								num++;
							}
						}
						up += num;
					}
				}
				catch
				{
				}
			}
			if (!(down > 0 && flag))
			{
				return;
			}
			try
			{
				int count = GetEmDownList().Count;
				if (count > 0)
				{
					down = count;
				}
				return;
			}
			catch
			{
				return;
			}
		}
		JObject thsPool2 = GetThsPool(date);
		if (thsPool2 != null && thsPool2["data"] != null)
		{
			JToken jToken = thsPool2["data"];
			if (jToken["limit_up_count"] != null && jToken["limit_up_count"]["today"] != null)
			{
				up = (int)Num(jToken["limit_up_count"]["today"]["num"]);
			}
			if (jToken["limit_down_count"] != null && jToken["limit_down_count"]["today"] != null)
			{
				down = (int)Num(jToken["limit_down_count"]["today"]["num"]);
			}
		}
	}

	private static void GetBrokenStat(DateTime date, out int broken)
	{
		broken = 0;
		try
		{
			string url = "https://push2ex.eastmoney.com/getTopicZBPool?ut=7eea3edcaed734bea9cbfc24409ed989&dpt=wz.ztzt&Pageindex=0&pagesize=1&sort=fbt%3Aasc&date=" + date.ToString("yyyyMMdd");
			JObject jObject = JObject.Parse(HttpGet(url, "https://quote.eastmoney.com/"));
			if (jObject["data"] != null)
			{
				broken = (int)Num(jObject["data"]["tc"]);
			}
		}
		catch
		{
		}
	}

	private static List<JObject> ToList(JArray arr)
	{
		List<JObject> list = new List<JObject>();
		foreach (JToken item2 in (IEnumerable<JToken>)arr)
		{
			if (item2 is JObject item)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static JObject NewItem(string code, string name)
	{
		JObject jObject = new JObject();
		jObject["symbol"] = code;
		jObject["stock_chi_name"] = name;
		jObject["price"] = 0.0;
		jObject["change_percent"] = 0.0;
		jObject["turnover_ratio"] = 0.0;
		jObject["buy_lock_volume_ratio"] = 0.0;
		jObject["non_restricted_capital"] = 0.0;
		jObject["total_capital"] = 0.0;
		jObject["limit_up_days"] = 0;
		jObject["limit_down_days"] = 0;
		jObject["break_limit_up_times"] = 0;
		jObject["first_limit_up"] = 0;
		jObject["last_limit_up"] = 0;
		jObject["yesterday_limit_up_days"] = 0;
		jObject["yesterday_first_limit_up"] = 0;
		jObject["yesterday_last_limit_up"] = 0;
		jObject["last_break_limit_up"] = 0;
		jObject["m_days_n_boards_days"] = 0;
		jObject["m_days_n_boards_boards"] = 0;
		jObject["first_limit_down"] = 0;
		jObject["last_limit_down"] = 0;
		jObject["sell_lock_volume_ratio"] = 0.0;
		jObject["surge_reason"] = null;
		return jObject;
	}

	private static string[] Lookup(Dictionary<string, string[]> map, string code)
	{
		if (map == null || code == null)
		{
			return null;
		}
		string[] value;
		return map.TryGetValue(code, out value) ? value : null;
	}

	private static string Clip(string text, int max)
	{
		if (string.IsNullOrEmpty(text) || text.Length <= max)
		{
			return text;
		}
		return text.Substring(0, max) + "…";
	}

	private static JObject BuildReason(string code, string reason, string industry, string[] detail)
	{
		string text = (string.IsNullOrEmpty(reason) ? industry : reason);
		if (string.IsNullOrEmpty(text))
		{
			text = "其他";
		}
		string text2 = text;
		int num = text.IndexOf('+');
		if (num > 0)
		{
			text2 = text.Substring(0, num);
		}
		if (string.IsNullOrEmpty(text2))
		{
			text2 = "其他";
		}
		text2 = NormalizeTheme(text2);
		string text3 = ((detail != null && detail.Length != 0) ? detail[0] : "");
		string text4 = ((detail != null && detail.Length > 1) ? detail[1] : "");
		string text5 = ((detail != null && detail.Length > 2) ? detail[2] : "");
		string text6 = text3;
		if (string.IsNullOrEmpty(text6))
		{
			text6 = (string.IsNullOrEmpty(industry) ? "" : industry);
		}
		text6 = Clip(text6, 180);
		string text7 = text;
		if (!string.IsNullOrEmpty(text5))
		{
			text7 = Clip(text5, 320);
		}
		else if (!string.IsNullOrEmpty(text4))
		{
			text7 = Clip(text4, 320);
		}
		JObject jObject = new JObject();
		jObject["plate_id"] = 0;
		jObject["plate_name"] = text2;
		jObject["plate_reason"] = text6;
		JArray jArray = new JArray();
		jArray.Add(jObject);
		JObject jObject2 = new JObject();
		jObject2["symbol"] = code;
		jObject2["stock_reason"] = text7;
		jObject2["related_plates"] = jArray;
		return jObject2;
	}

	private static string VipMd5(string s)
	{
		byte[] array = MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(s));
		StringBuilder stringBuilder = new StringBuilder();
		byte[] array2 = array;
		foreach (byte b in array2)
		{
			stringBuilder.Append(b.ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	private static string VipGetToken()
	{
		lock (VipLock)
		{
			if (VipTokenValue.Length > 0 && (DateTime.Now - VipTokenTime).TotalMinutes < 30.0)
			{
				return VipTokenValue;
			}
		}
		string text = HttpGet("https://api3.fupanwang.com/api/grace/makeToken?appKey=fupanwang", "https://vip.fupanwang.com/");
		if (string.IsNullOrEmpty(text))
		{
			return "";
		}
		try
		{
			JObject jObject = JObject.Parse(text);
			string text2 = Str(jObject["data"]);
			if (text2.Length > 0)
			{
				lock (VipLock)
				{
					VipTokenValue = text2;
					VipTokenTime = DateTime.Now;
				}
			}
			return text2;
		}
		catch
		{
			return "";
		}
	}

	private static string VipPost(string path, string postdata)
	{
		string text = VipGetToken();
		if (text.Length == 0)
		{
			return "";
		}
		string text2 = Guid.NewGuid().ToString();
		string value = VipMd5(VipMd5(VipMd5(text2 + "fupanwang")));
		string value2 = ((long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds).ToString();
		HttpHelper httpHelper = new HttpHelper();
		HttpItem httpItem = new HttpItem
		{
			URL = "https://api3.fupanwang.com/" + path,
			Method = "POST",
			Timeout = 8000,
			ReadWriteTimeout = 8000,
			IsToLower = false,
			UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36",
			Accept = "*/*",
			ContentType = "application/x-www-form-urlencoded",
			Referer = "https://vip.fupanwang.com/",
			Postdata = postdata,
			ResultType = ResultType.String
		};
		httpItem.Header["token"] = text;
		httpItem.Header["uuid"] = text2;
		httpItem.Header["sign"] = value;
		httpItem.Header["time"] = value2;
		httpItem.Header["plat"] = "vip";
		httpItem.Header["version"] = "3.0.0";
		httpItem.Header["accept-server"] = "nginx";
		return httpHelper.GetHtml(httpItem).Html;
	}

	public static List<VipPlate> GetVipPlates()
	{
		string text = DateTime.Today.ToString("yyyy-MM-dd");
		lock (VipLock)
		{
			if (VipCache != null && VipCacheDay == text)
			{
				return VipCache;
			}
		}
		List<VipPlate> list = null;
		try
		{
			string text2 = VipPost("api/stock/tdx_fupan", "");
			if (!string.IsNullOrEmpty(text2) && text2.Length > 100)
			{
				JObject jObject = JObject.Parse(text2);
				if (jObject["data"] != null && jObject["data"]["plts"] is JArray { Count: >0 } jArray)
				{
					list = new List<VipPlate>();
					foreach (JObject item in (IEnumerable<JToken>)jArray)
					{
						VipPlate vipPlate = new VipPlate();
						vipPlate.Name = Str(item["plate_name"]).Trim();
						vipPlate.Reason = Str(item["reason"]).Trim();
						vipPlate.Day = Str(item["date"]).Trim();
						if (vipPlate.Name.Length == 0)
						{
							continue;
						}
						if (int.TryParse(Str(item["rank"]), out var result))
						{
							vipPlate.Rank = result;
						}
						if (int.TryParse(Str(item["top_num"]), out result))
						{
							vipPlate.TopNum = result;
						}
						vipPlate.LongName = Str(item["long_name"]).Trim();
						vipPlate.LongBan = Str(item["long_ban"]).Trim();
						if (item["stks"] is JArray jArray2)
						{
							foreach (JToken item2 in (IEnumerable<JToken>)jArray2)
							{
								string text3 = Str(item2).Trim();
								if (text3.Length > 0)
								{
									vipPlate.StockNames.Add(text3);
								}
							}
						}
						list.Add(vipPlate);
					}
				}
			}
		}
		catch
		{
			list = null;
		}
		lock (VipLock)
		{
			if (list != null && list.Count > 0)
			{
				VipCache = list;
				VipCacheDay = text;
			}
		}
		return list;
	}

	public static void PrefetchVip()
	{
		string text = DateTime.Today.ToString("yyyy-MM-dd");
		lock (VipLock)
		{
			if (VipCache != null && VipCacheDay == text)
			{
				return;
			}
		}
		ThreadPool.QueueUserWorkItem(delegate
		{
			try
			{
				GetVipPlates();
			}
			catch
			{
			}
		});
	}

	public static List<ThsBlock> GetThsBlocks(DateTime date)
	{
		lock (ThsBlockLock)
		{
			if (ThsBlockCache != null && ThsBlockDay == date.Date)
			{
				return ThsBlockCache;
			}
		}
		List<ThsBlock> list = null;
		for (int i = 0; i < 8; i++)
		{
			list = LoadThsBlocksOne(date.Date.AddDays(-i));
			if (list != null && list.Count > 0)
			{
				break;
			}
		}
		lock (ThsBlockLock)
		{
			if (list != null && list.Count > 0)
			{
				ThsBlockCache = list;
				ThsBlockDay = date.Date;
			}
		}
		return list;
	}

	public static void PrefetchThsBlocks(DateTime date)
	{
		lock (ThsBlockLock)
		{
			if (ThsBlockCache != null && ThsBlockDay == date.Date)
			{
				return;
			}
		}
		DateTime day = date.Date;
		ThreadPool.QueueUserWorkItem(delegate
		{
			try
			{
				GetThsBlocks(day);
			}
			catch
			{
			}
		});
	}

	private static List<ThsBlock> LoadThsBlocksOne(DateTime date)
	{
		try
		{
			string url = "https://data.10jqka.com.cn/dataapi/limit_up/block_top?filter=HS,GEM2STAR,ST&filter_type=1&date=" + date.ToString("yyyyMMdd");
			string text = HttpGet(url, "https://data.10jqka.com.cn/datacenterph/limitup/limtupInfo.html");
			if (string.IsNullOrEmpty(text) || text.Length < 30)
			{
				return null;
			}
			JObject jObject = JObject.Parse(text);
			if (!(jObject["data"] is JArray { Count: not 0 } jArray))
			{
				return null;
			}
			List<ThsBlock> list = new List<ThsBlock>();
			foreach (JObject item in (IEnumerable<JToken>)jArray)
			{
				string text2 = Str(item["name"]);
				JArray jArray2 = item["stock_list"] as JArray;
				if (text2.Length == 0 || jArray2 == null)
				{
					continue;
				}
				ThsBlock thsBlock = new ThsBlock();
				thsBlock.Name = text2;
				foreach (JObject item2 in (IEnumerable<JToken>)jArray2)
				{
					string text3 = Str(item2["code"]);
					if (text3.Length != 0)
					{
						if (!thsBlock.Codes.Contains(text3))
						{
							thsBlock.Codes.Add(text3);
						}
						string[] array = SplitReason(Str(item2["reason_info"]));
						string text4 = array[0];
						if (text4.Length > 0 && !thsBlock.Industry.ContainsKey(text3))
						{
							thsBlock.Industry[text3] = text4;
						}
						string text5 = array[1];
						if (text5.Length > 0 && !thsBlock.Company.ContainsKey(text3))
						{
							thsBlock.Company[text3] = text5;
						}
					}
				}
				if (thsBlock.Codes.Count > 0)
				{
					list.Add(thsBlock);
				}
			}
			return list;
		}
		catch
		{
			return null;
		}
	}

	public static List<KplPlate> GetKplPlates(DateTime date)
	{
		lock (KplLock)
		{
			if (KplCache != null && KplCacheDay == date.Date)
			{
				return KplCache;
			}
		}
		List<KplPlate> list = LoadKplPlates(date);
		lock (KplLock)
		{
			if (list != null && list.Count > 0)
			{
				KplCache = list;
				KplCacheDay = date.Date;
			}
		}
		return list;
	}

	public static void PrefetchKpl(DateTime date)
	{
		lock (KplLock)
		{
			if (KplCache != null && KplCacheDay == date.Date)
			{
				return;
			}
		}
		if (Interlocked.CompareExchange(ref KplLoading, 1, 0) != 0)
		{
			return;
		}
		DateTime day = date.Date;
		ThreadPool.QueueUserWorkItem(delegate
		{
			try
			{
				GetKplPlates(day);
			}
			catch
			{
			}
			finally
			{
				Interlocked.Exchange(ref KplLoading, 0);
			}
		});
	}

	private static List<KplPlate> LoadKplPlates(DateTime date)
	{
		for (int i = 0; i < 8; i++)
		{
			DateTime date2 = date.Date.AddDays(-i);
			List<KplPlate> list = LoadKplPlatesOne(date2);
			if (list != null && list.Count > 0)
			{
				if (i > 0)
				{
					KplLog("fallback " + date.ToString("yyyy-MM-dd") + " -> " + date2.ToString("yyyy-MM-dd"));
				}
				return list;
			}
		}
		return null;
	}

	private static List<KplPlate> LoadKplPlatesOne(DateTime date)
	{
		try
		{
			string url = "https://apphis.longhuvip.com/w1/api/index.php?a=GetPlateInfo&st=100&apiv=w22&c=HisLimitResumption&PhoneOSNew=1&Date=" + date.ToString("yyyy-MM-dd");
			string text = KplGet(url);
			KplLog("date=" + date.ToString("yyyy-MM-dd") + " len=" + (text?.Length ?? (-1)) + " head=" + (string.IsNullOrEmpty(text) ? "" : text.Substring(0, Math.Min(120, text.Length))));
			if (string.IsNullOrEmpty(text) || text.Length < 100)
			{
				return null;
			}
			JObject jObject = JObject.Parse(text);
			JArray jArray = jObject["list"] as JArray;
			if (jArray == null)
			{
				jArray = jObject["List"] as JArray;
			}
			if (jArray == null || jArray.Count == 0)
			{
				return null;
			}
			List<KplPlate> list = new List<KplPlate>();
			foreach (JObject item in (IEnumerable<JToken>)jArray)
			{
				string text2 = Convert.ToString(item["ZSName"]);
				if (text2.Length == 0)
				{
					continue;
				}
				KplPlate kplPlate = new KplPlate();
				kplPlate.Name = text2;
				if (item["StockList"] is JArray jArray2)
				{
					foreach (JArray item2 in (IEnumerable<JToken>)jArray2)
					{
						if (item2.Count >= 10)
						{
							string text3 = Convert.ToString(item2[0]);
							if (text3.Length != 0 && !kplPlate.Stocks.ContainsKey(text3))
							{
								string text4 = Convert.ToString(item2[1]);
								string text5 = ((item2.Count > 9) ? Convert.ToString(item2[9]) : "");
								string text6 = ((item2.Count > 16) ? Convert.ToString(item2[16]) : "");
								string text7 = ((item2.Count > 17) ? Convert.ToString(item2[17]) : "");
								text7 = text7.Replace("\r", " ").Replace("\n", " ").Replace("  ", " ")
									.Trim();
								kplPlate.Stocks[text3] = new string[4] { text4, text5, text6, text7 };
							}
						}
					}
				}
				if (kplPlate.Stocks.Count > 0)
				{
					list.Add(kplPlate);
				}
			}
			return list;
		}
		catch (Exception ex)
		{
			KplLog("EX " + ex.Message);
			return null;
		}
	}

	private static void KplLog(string msg)
	{
	}

	private static string KplGet(string url)
	{
		HttpHelper httpHelper = new HttpHelper();
		HttpItem item = new HttpItem
		{
			URL = url,
			Method = "GET",
			Timeout = 7000,
			ReadWriteTimeout = 7000,
			IsToLower = false,
			Cookie = "",
			UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36",
			Accept = "*/*",
			ContentType = "application/x-www-form-urlencoded",
			Referer = "https://apppage.longhuvip.com/",
			Postdata = "",
			ResultType = ResultType.String
		};
		return httpHelper.GetHtml(item).Html;
	}

	public static void PrefetchNews()
	{
		if ((NewsItems != null && (DateTime.Now - NewsStamp).TotalMinutes < 5.0) || Interlocked.CompareExchange(ref NewsLoading, 1, 0) != 0)
		{
			return;
		}
		ThreadPool.QueueUserWorkItem(delegate
		{
			try
			{
				LoadNews();
			}
			catch
			{
			}
			finally
			{
				Interlocked.Exchange(ref NewsLoading, 0);
			}
		});
	}

	private static void LoadNews()
	{
		List<string[]> list = new List<string[]>();
		for (int i = 1; i <= 5; i++)
		{
			try
			{
				string url = "https://news.10jqka.com.cn/tapp/news/push/stock/?page=" + i + "&tag=&track=website&pagesize=100";
				string text = HttpGet(url, "https://news.10jqka.com.cn/");
				if (string.IsNullOrEmpty(text) || text.Length < 40)
				{
					break;
				}
				JObject jObject = JObject.Parse(text);
				JArray jArray = ((jObject["data"] == null) ? null : (jObject["data"]["list"] as JArray));
				if (jArray == null || jArray.Count == 0)
				{
					break;
				}
				foreach (JToken item in (IEnumerable<JToken>)jArray)
				{
					if (!(item is JObject jObject2))
					{
						continue;
					}
					string text2 = Str(jObject2["title"]);
					if (text2.Length < 6)
					{
						continue;
					}
					long num = (long)Num(jObject2["ctime"]);
					string text3 = "";
					if (num > 0)
					{
						try
						{
							text3 = new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(num).ToString("HH:mm");
						}
						catch
						{
						}
					}
					list.Add(new string[2] { text2, text3 });
				}
				continue;
			}
			catch
			{
			}
			break;
		}
		lock (NewsLock)
		{
			NewsItems = list;
			NewsStamp = DateTime.Now;
		}
	}

	public static string GetHotNews(string theme)
	{
		List<string[]> newsItems;
		lock (NewsLock)
		{
			newsItems = NewsItems;
		}
		if (newsItems == null || newsItems.Count == 0 || string.IsNullOrEmpty(theme) || theme == "其他")
		{
			return null;
		}
		string text = null;
		foreach (string[] item in newsItems)
		{
			string text2 = item[0];
			if (text2.IndexOf(theme) < 0)
			{
				continue;
			}
			bool flag = false;
			string[] newsBadWords = NewsBadWords;
			foreach (string value in newsBadWords)
			{
				if (text2.IndexOf(value) >= 0)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			string text3 = ((item[1].Length > 0) ? (item[1] + " ") : "") + text2;
			bool flag2 = false;
			string[] newsPanelWords = NewsPanelWords;
			foreach (string value2 in newsPanelWords)
			{
				if (text2.IndexOf(value2) >= 0)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				string[] newsGoodWords = NewsGoodWords;
				foreach (string value3 in newsGoodWords)
				{
					if (text2.IndexOf(value3) >= 0)
					{
						return text3;
					}
				}
			}
			if (text == null)
			{
				text = text3;
			}
		}
		return text;
	}

	private static string Wrap(List<JObject> rows)
	{
		JArray jArray = new JArray();
		foreach (JObject row in rows)
		{
			jArray.Add(row);
		}
		JObject jObject = new JObject();
		jObject["code"] = 200;
		jObject["message"] = "";
		jObject["data"] = jArray;
		return jObject.ToString(Formatting.None);
	}

	private static long ToEpoch(DateTime date, double hhmmss)
	{
		int num = (int)hhmmss;
		int num2 = num / 10000;
		int minute = num / 100 % 100;
		int second = num % 100;
		if (num2 > 23)
		{
			num2 = 0;
		}
		DateTime dateTime = new DateTime(date.Year, date.Month, date.Day, num2, minute, second);
		return (long)(dateTime - new DateTime(1970, 1, 1, 8, 0, 0)).TotalSeconds;
	}

	private static void ParseHighDays(long value, string highDays, out int days, out int boards)
	{
		days = 1;
		boards = 1;
		if (value > 0)
		{
			days = (int)(value & 0xFFFF);
			boards = (int)((value >> 16) & 0xFFFF);
			if (days <= 0)
			{
				days = 1;
			}
			if (boards <= 0)
			{
				boards = 1;
			}
		}
		else if (!string.IsNullOrEmpty(highDays))
		{
			Match match = Regex.Match(highDays, "(\\d+)天(\\d+)板");
			if (match.Success)
			{
				days = int.Parse(match.Groups[1].Value);
				boards = int.Parse(match.Groups[2].Value);
			}
		}
	}

	private static DateTime PreviousTradeDay(DateTime date)
	{
		DateTime result = date.AddDays(-1.0);
		while (result.DayOfWeek == DayOfWeek.Saturday || result.DayOfWeek == DayOfWeek.Sunday)
		{
			result = result.AddDays(-1.0);
		}
		return result;
	}

	private static string Str(JToken t)
	{
		if (t == null || t.Type == JTokenType.Null)
		{
			return "";
		}
		string text = ((!(t is JValue jValue)) ? t.ToString() : ((jValue.Value == null) ? "" : jValue.Value.ToString()));
		text = text.Trim().Trim('"');
		return (text == "-") ? "" : text;
	}

	private static double Num(JToken t)
	{
		if (t == null || t.Type == JTokenType.Null)
		{
			return 0.0;
		}
		string text = ((!(t is JValue jValue)) ? t.ToString() : ((jValue.Value == null) ? "" : jValue.Value.ToString()));
		if (double.TryParse(text.Trim().Trim('"'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		return 0.0;
	}

	public class HotNews
	{
		public string Time = "";

		public string Title = "";

		public string Summary = "";

		public string Day = "";
	}

	private static readonly object HotNewsLock = new object();

	private static List<HotNews> HotNewsCache;

	private static DateTime HotNewsCacheDay = DateTime.MinValue;

	private static int HotNewsLoading;

	public static event Action<DateTime> HotNewsLoaded;

	private static readonly string[][] HotAliasTable = new string[][]
	{
		new string[7] { "人工智能", "人工智能", "大模型", "智能体", "算力", "AI", "AIGC" },
		new string[7] { "机器人", "机器人", "人形机器人", "具身智能", "减速器", "灵巧手", "谐波" },
		new string[7] { "信创", "信创", "信息技术应用创新", "国产替代", "国产CPU", "操作系统", "网络安全" },
		new string[6] { "数字经济", "数字经济", "数字化", "数据要素", "数据交易", "数据资产" },
		new string[8] { "新能源汽车", "新能源汽车", "新能源车", "自动驾驶", "智能驾驶", "汽车", "锂电", "整车" },
		new string[3] { "DeepSeek", "DeepSeek", "深度求索" },
		new string[3] { "专精特新", "专精特新", "小巨人" },
		new string[6] { "网络安全", "网络安全", "信息安全", "网安", "数据安全", "AI安全" },
		new string[7] { "数据要素", "数据要素", "数据资产", "数据交易", "数据工作会议", "数据局", "数据要素×" },
		new string[6] { "AI应用", "AI应用", "人工智能", "智能体", "大模型", "AIGC" },
		new string[8] { "华为概念", "华为", "鸿蒙", "昇腾", "麒麟", "海思", "欧拉", "盘古" },
		new string[9] { "芯片", "芯片", "半导体", "GPU", "集成电路", "晶圆", "光刻", "存储", "先进封装" },
		new string[6] { "智慧城市", "智慧城市", "城市大脑", "数字城市", "城市", "城市更新" },
		new string[5] { "商业航天", "商业航天", "航天", "卫星", "火箭" },
		new string[7] { "低空经济", "低空经济", "eVTOL", "无人机", "通用航空", "飞行汽车", "低空" },
		new string[7] { "数据中心", "数据中心", "AIDC", "算力", "IDC", "液冷", "服务器" },
		new string[3] { "比亚迪", "比亚迪", "腾势" },
		new string[6] { "数据安全", "数据安全", "网络安全", "信息安全", "网安", "AI安全" },
		new string[8] { "华为鲲鹏", "华为", "鲲鹏", "昇腾", "麒麟", "欧拉", "海思", "鸿蒙" },
		new string[5] { "智慧政务", "智慧政务", "数字政府", "政务服务", "政务" },
		new string[8] { "消费电子", "消费电子", "手机", "折叠屏", "AI手机", "苹果", "华为", "可穿戴" },
		new string[6] { "光伏", "光伏", "硅料", "钙钛矿", "组件", "逆变器" },
		new string[8] { "锂电池", "锂电", "固态电池", "电解液", "正极", "负极", "隔膜", "钠电" },
		new string[8] { "军工", "军工", "导弹", "雷达", "军贸", "航空", "国防", "兵器" },
		new string[7] { "医药", "医药", "创新药", "疫苗", "CXO", "中药", "医疗器械" },
		new string[4] { "稀土", "稀土", "永磁", "钕铁硼" },
		new string[5] { "光通信", "光通信", "光模块", "CPO", "光纤" },
		new string[5] { "核电", "核电", "核聚变", "核能", "可控核聚变" },
		new string[5] { "量子", "量子", "量子计算", "量子科技", "量子通信" },
		new string[7] { "存储", "存储", "内存", "HBM", "DRAM", "闪存", "存储芯片" },
		new string[5] { "并购重组", "并购", "重组", "收购", "资产注入" },
		new string[7] { "算力", "算力", "数据中心", "IDC", "液冷", "服务器", "智算" },
		new string[4] { "储能", "储能", "固态电池", "钠电" },
		new string[8] { "智能驾驶", "智能驾驶", "自动驾驶", "无人驾驶", "Robotaxi", "L3", "L4", "智驾" },
		new string[5] { "房地产", "房地产", "楼市", "地产", "住房" },
		new string[7] { "大消费", "消费", "零售", "白酒", "食品", "旅游", "免税" },
		new string[5] { "国企改革", "国企改革", "央企", "国资", "重组" },
		new string[5] { "一带一路", "一带一路", "基建", "海外订单", "工程" },
		new string[6] { "跨境电商", "跨境电商", "跨境支付", "电商", "出口", "外贸" },
		new string[5] { "游戏", "游戏", "版号", "电竞", "手游" },
		new string[5] { "传媒", "传媒", "影视", "短剧", "出版" }
	};

	private static readonly string[] HotBadWords = new string[]
	{
		"指数", "午评", "早评", "盘面", "涨幅", "涨超", "涨逾", "领涨", "领跌", "中概股", "被强制", "崩了", "被执行",
		"不涉及", "传闻", "个股", "异动", "震荡", "涨停", "封板", "走强", "拉升", "反弹", "性能下降", "故障", "宕机", "崩溃",
		"诉讼", "指控", "前员工", "法庭", "销售价格", "调整价格", "运行正常", "一切正常", "澄清", "辟谣", "风险提示", "减持",
		"亏损", "预亏", "终止上市", "退市", "解禁", "拍卖", "流拍", "召回", "投诉", "维权", "索赔", "获刑", "被捕", "落马",
		"被查", "约谈", "罚款", "下跌", "跌停", "收评", "收盘", "下滑", "承压", "遇冷", "降价", "促销", "领跌", "走弱"
	};

	private static readonly string[] HotGoodWords = new string[]
	{
		"政策", "发布", "印发", "签约", "中标", "获批", "涨价", "提价", "突破", "合作", "订单", "投资", "投产", "并购", "重组",
		"试点", "规划", "支持", "鼓励", "补贴", "扩容", "量产", "落地", "增持", "扩产", "开工", "立项", "首发", "下线", "交付",
		"揭牌", "宣布", "启动", "成立", "成功", "完成", "组网", "在轨", "试验", "标准", "部署", "推动", "加快",
		"增长", "融资", "出口", "应用", "方案", "会议", "打造", "提升", "推进", "深化", "融合", "构建", "攻关", "投产",
		"获批", "增资", "扩建", "突破", "量产", "研制", "研发", "量产", "首次", "首个", "首款", "首台", "量产", "投产", "发布会"
	};

	private static bool HasAny(string text, string[] words)
	{
		if (string.IsNullOrEmpty(text) || words == null)
		{
			return false;
		}
		foreach (string word in words)
		{
			if (!string.IsNullOrEmpty(word) && text.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	public static void PrefetchHotNews(DateTime date)
	{
		lock (HotNewsLock)
		{
			if (HotNewsCache != null && HotNewsCacheDay == date.Date)
			{
				return;
			}
		}
		if (Interlocked.CompareExchange(ref HotNewsLoading, 1, 0) != 0)
		{
			return;
		}
		DateTime day = date.Date;
		ThreadPool.QueueUserWorkItem(delegate
		{
			try
			{
				GetHotNewsList(day);
			}
			catch
			{
			}
			finally
			{
				Interlocked.Exchange(ref HotNewsLoading, 0);
			}
		});
	}

	public static List<HotNews> GetHotNewsList(DateTime date)
	{
		lock (HotNewsLock)
		{
			if (HotNewsCache != null && HotNewsCacheDay == date.Date)
			{
				return HotNewsCache;
			}
		}
		List<HotNews> list = LoadHotNews(date);
		if (list == null || list.Count == 0)
		{
			return list ?? new List<HotNews>();
		}
		lock (HotNewsLock)
		{
			HotNewsCache = list;
			HotNewsCacheDay = date.Date;
		}
		try
		{
			Action<DateTime> handler = HotNewsLoaded;
			if (handler != null)
			{
				handler(date.Date);
			}
		}
		catch
		{
		}
		return list;
	}

	public static bool IsHotNewsReady(DateTime date)
	{
		lock (HotNewsLock)
		{
			return HotNewsCache != null && HotNewsCacheDay == date.Date;
		}
	}

	public static List<HotNews> TryGetHotNewsList(DateTime date)
	{
		lock (HotNewsLock)
		{
			if (HotNewsCache != null && HotNewsCacheDay == date.Date)
			{
				return HotNewsCache;
			}
		}
		PrefetchHotNews(date);
		return null;
	}

	private static List<HotNews> LoadHotNews(DateTime date)
	{
		List<HotNews> list = new List<HotNews>();
		HashSet<string> seen = new HashSet<string>();
		DateTime day = date.Date;
		DateTime today = DateTime.Today;
		if (day > today || (today - day).TotalDays > 2.0)
		{
			return list;
		}
		try
		{
			string cursor = "";
			string minDay = day.ToString("yyyy-MM-dd HH:mm:ss");
			for (int p = 0; p < 40; p++)
			{
				string url = "https://np-listapi.eastmoney.com/comm/web/getFastNewsList?client=web&biz=web_724&fastColumn=102&sortEnd=" + cursor + "&pageSize=50&req_trace=" + DateTime.Now.Ticks;
				string text;
				try
				{
					text = HttpGet(url, "https://kuaixun.eastmoney.com/");
				}
				catch
				{
					break;
				}
				if (string.IsNullOrEmpty(text) || text.Length < 40)
				{
					break;
				}
				JObject jObject;
				try
				{
					jObject = JObject.Parse(text);
				}
				catch
				{
					break;
				}
				JArray jArray = jObject["data"]?["fastNewsList"] as JArray;
				if (jArray == null || jArray.Count == 0)
				{
					break;
				}
				string last = "";
				foreach (JToken item in (IEnumerable<JToken>)jArray)
				{
					if (!(item is JObject jo))
					{
						continue;
					}
					string title = Str(jo["title"]);
					string summary = Str(jo["summary"]);
					string show = Str(jo["showTime"]);
					DateTime dt;
					if (!DateTime.TryParseExact(show, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
					{
						continue;
					}
					last = show;
					if (dt.Date == day)
					{
						AddHotNews(list, seen, dt, title, summary);
					}
				}
				string sortEnd = Str(jObject["data"]["sortEnd"]);
				if (sortEnd.Length == 0)
				{
					sortEnd = Str(jArray[jArray.Count - 1]["realSort"]);
				}
				if (sortEnd.Length == 0 || sortEnd == cursor || last.Length == 0)
				{
					break;
				}
				cursor = sortEnd;
				if (string.CompareOrdinal(last, minDay) < 0)
				{
					break;
				}
			}
		}
		catch
		{
		}
		try
		{
			for (int i = 1; i <= 6; i++)
			{
				string url = "https://news.10jqka.com.cn/tapp/news/push/stock/?page=" + i + "&tag=&track=website&pagesize=100";
				string text = HttpGet(url, "https://news.10jqka.com.cn/");
				if (string.IsNullOrEmpty(text) || text.Length < 40)
				{
					break;
				}
				JObject jObject = JObject.Parse(text);
				JArray jArray = jObject["data"]?["list"] as JArray;
				if (jArray == null || jArray.Count == 0)
				{
					break;
				}
				bool anyOld = false;
				foreach (JToken item in (IEnumerable<JToken>)jArray)
				{
					if (!(item is JObject jo))
					{
						continue;
					}
					long num = (long)Num(jo["ctime"]);
					if (num <= 0)
					{
						continue;
					}
					DateTime dt = new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(num);
					if (dt.Date < day)
					{
						anyOld = true;
						continue;
					}
					if (dt.Date == day)
					{
						AddHotNews(list, seen, dt, Str(jo["title"]), Str(jo["summary"]));
					}
				}
				if (anyOld)
				{
					break;
				}
			}
		}
		catch
		{
		}
		list.Sort(delegate(HotNews a, HotNews b)
		{
			return b.Day.CompareTo(a.Day);
		});
		return list;
	}

	private static string CleanNewsTitle(string title)
	{
		title = (title ?? "").Trim();
		string[] array = new string[3] { "ETF", "指数基金", "联接基金" };
		int num = -1;
		foreach (string text in array)
		{
			int num2 = title.IndexOf(text, StringComparison.OrdinalIgnoreCase);
			if (num2 >= 0 && (num < 0 || num2 < num))
			{
				num = num2;
			}
		}
		if (num >= 0)
		{
			int num3 = -1;
			for (int num4 = num - 1; num4 >= 0; num4--)
			{
				char c = title[num4];
				if (c == '，' || c == ',' || c == ' ' || c == '：' || c == ':' || c == '|' || c == '；' || c == ';' || c == '。' || c == '　')
				{
					num3 = num4;
					break;
				}
			}
			if (num3 >= 0)
			{
				title = title.Substring(0, num3);
			}
		}
		return title.Trim().TrimEnd('，', ',', ' ', '：', ':', '；', ';', '、');
	}

	private static void AddHotNews(List<HotNews> list, HashSet<string> seen, DateTime dt, string title, string summary)
	{
		title = CleanNewsTitle(title);
		if (title.Length < 6)
		{
			return;
		}
		string text = Regex.Replace(title, "[\\s\\p{P}]", "");
		if (!seen.Add(text))
		{
			return;
		}
		list.Add(new HotNews
		{
			Time = dt.ToString("HH:mm"),
			Title = title,
			Summary = (summary ?? "").Trim(),
			Day = dt.ToString("yyyy-MM-dd HH:mm")
		});
	}

	private static string[] HotKeys(string blockName)
	{
		List<string> list = new List<string>();
		AddHotKey(list, blockName);
		string text = Regex.Replace(blockName, "[（(].*?[）)]", "");
		text = Regex.Replace(text, "(概念|板块|指数|行业)$", "");
		AddHotKey(list, text);
		foreach (string[] row in HotAliasTable)
		{
			if (blockName.IndexOf(row[0], StringComparison.OrdinalIgnoreCase) >= 0)
			{
				for (int i = 1; i < row.Length; i++)
				{
					AddHotKey(list, row[i]);
				}
				break;
			}
		}
		return list.ToArray();
	}

	private static void AddHotKey(List<string> keys, string key)
	{
		if (!string.IsNullOrEmpty(key) && key.Length >= 2 && !keys.Contains(key))
		{
			keys.Add(key);
		}
	}

	public static HotNews PickBlockHotNews(string blockName, DateTime date, HashSet<string> usedTitles, out int score)
	{
		score = 0;
		if (string.IsNullOrEmpty(blockName))
		{
			return null;
		}
		List<HotNews> hotNewsList = TryGetHotNewsList(date);
		if (hotNewsList == null || hotNewsList.Count == 0)
		{
			return null;
		}
		string[] keys = HotKeys(blockName);
		string[] array = null;
		if (blockName.IndexOf("华为", StringComparison.Ordinal) >= 0 || blockName.IndexOf("鸿蒙", StringComparison.Ordinal) >= 0)
		{
			array = new string[6] { "昇腾", "鲲鹏", "麒麟", "鸿蒙", "欧拉", "海思" };
		}
		HotNews hotNews = null;
		int num = 0;
		foreach (HotNews item in hotNewsList)
		{
			string title = item.Title;
			if (HasAny(title, HotBadWords))
			{
				continue;
			}
			if (title.IndexOf("ETF", StringComparison.OrdinalIgnoreCase) >= 0 || title.IndexOf("指数基金", StringComparison.Ordinal) >= 0 || title.IndexOf("联接基金", StringComparison.Ordinal) >= 0)
			{
				continue;
			}
			int num2 = 0;
			foreach (string text in keys)
			{
				if (title.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					int num3 = 8 + Math.Min(6, text.Length);
					if (num3 > num2)
					{
						num2 = num3;
					}
				}
			}
			if (num2 == 0)
			{
				continue;
			}
			int num4 = num2;
			int num5 = 0;
			foreach (string text2 in HotGoodWords)
			{
				if (title.IndexOf(text2, StringComparison.Ordinal) >= 0)
				{
					num5 += 2;
					if (num5 >= 10)
					{
						num5 = 10;
						break;
					}
				}
			}
			num4 += num5;
			int result;
			if (item.Time.Length >= 2 && int.TryParse(item.Time.Substring(0, 2), out result) && result >= 9 && result < 15)
			{
				num4++;
			}
			if (num4 < 12)
			{
				continue;
			}
			if (usedTitles != null && usedTitles.Contains(title))
			{
				if (array == null || !HasAny(title, array))
				{
					continue;
				}
			}
			if (num4 > num || (num4 == num && hotNews != null && string.CompareOrdinal(item.Day, hotNews.Day) > 0))
			{
				hotNews = item;
				num = num4;
			}
		}
		score = num;
		return hotNews;
	}
}
