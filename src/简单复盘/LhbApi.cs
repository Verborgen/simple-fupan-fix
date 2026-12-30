using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace 简单复盘;

internal static class LhbApi
{
	private class Leg
	{
		public string Code = "";

		public string Name = "";

		public double Amt;

		public double Chg;
	}

	private class Dept
	{
		public string Code = "";

		public string Full = "";

		public string Short = "";

		public List<Leg> Buy = new List<Leg>();

		public List<Leg> Sell = new List<Leg>();

		public Dictionary<string, Leg> BuyMap = new Dictionary<string, Leg>();

		public Dictionary<string, Leg> SellMap = new Dictionary<string, Leg>();

		public bool Skip;

		public double BuySum;

		public double SellSum;
	}

	private const string UA = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";

	private static readonly object _sync = new object();

	private static readonly Dictionary<string, List<Dept>> _cache = new Dictionary<string, List<Dept>>();

	public static string TryResolve(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return null;
		}
		string text = url.ToLower();
		if (text.IndexOf("longhuvip") < 0 && text.IndexOf("kaipanla") < 0 && text.IndexOf("eq.10jqka.com.cn/lhbclient") < 0 && text.IndexOf("page.tdx.com.cn") < 0)
		{
			return null;
		}
		try
		{
			if (text.IndexOf("getytfp_lhbdx") >= 0)
			{
				return BuildCoreLhb(ParseDate(url));
			}
			if (text.IndexOf("getytfp_bkhx") >= 0)
			{
				return BuildBkhx(ParseDate(url));
			}
			if (text.IndexOf("youzidongxiangbylist") >= 0)
			{
				return BuildYouZi(ParseDate(url));
			}
			if (text.IndexOf("groupinfo") >= 0)
			{
				return BuildDeptInfo(GrabParam(url, "GID"), ParseDate(url));
			}
			if (text.IndexOf("lhbclient/data/method/indexdata") >= 0)
			{
				return BuildLhbMark(ParseDate(url));
			}
			return "{}";
		}
		catch
		{
			return "{}";
		}
	}

	private static DateTime ParseDate(string url)
	{
		try
		{
			Match match = Regex.Match(url, "(?:date|time)=([0-9]{4}-[0-9]{2}-[0-9]{2})", RegexOptions.IgnoreCase);
			if (match.Success && DateTime.TryParse(match.Groups[1].Value, out var result))
			{
				return result.Date;
			}
		}
		catch
		{
		}
		return DateTime.Today;
	}

	private static string GrabParam(string url, string key)
	{
		try
		{
			Match match = Regex.Match(url, key + "=([^&\\s]+)", RegexOptions.IgnoreCase);
			if (match.Success)
			{
				return match.Groups[1].Value.Trim();
			}
		}
		catch
		{
		}
		return "";
	}

	private static string BuildCoreLhb(DateTime date)
	{
		List<Dept> depts = GetDepts(date);
		JArray jArray = new JArray();
		int num = 0;
		foreach (Dept item in depts)
		{
			if (!item.Skip)
			{
				if (num >= 25)
				{
					break;
				}
				JArray jArray2 = new JArray();
				for (int i = 0; i < item.Buy.Count && i < 8; i++)
				{
					JObject jObject = new JObject();
					jObject["Sto"] = item.Buy[i].Code;
					jObject["StoN"] = item.Buy[i].Name;
					jObject["Money"] = ToIntMoney(item.Buy[i].Amt);
					jObject["Three"] = 0;
					jArray2.Add(jObject);
				}
				JArray jArray3 = new JArray();
				for (int j = 0; j < item.Sell.Count && j < 8; j++)
				{
					JObject jObject2 = new JObject();
					jObject2["Sto"] = item.Sell[j].Code;
					jObject2["StoN"] = item.Sell[j].Name;
					jObject2["Money"] = item.Sell[j].Amt;
					jObject2["Three"] = 0;
					jArray3.Add(jObject2);
				}
				if (jArray2.Count != 0 || jArray3.Count != 0)
				{
					JObject jObject3 = new JObject();
					jObject3["BName"] = item.Short;
					jObject3["BID"] = 0;
					jObject3["Buy"] = jArray2;
					jObject3["Sell"] = jArray3;
					jArray.Add(jObject3);
					num++;
				}
			}
		}
		JObject jObject4 = new JObject();
		jObject4["List"] = jArray;
		jObject4["Date"] = date.ToString("yyyy-MM-dd");
		jObject4["Time"] = 0;
		jObject4["ttag"] = 1;
		jObject4["errcode"] = "";
		return jObject4.ToString(Formatting.None);
	}

	private static string BuildBkhx(DateTime date)
	{
		JArray blockTop = GetBlockTop(date);
		JArray jArray = new JArray();
		int num = 0;
		foreach (JToken item in (IEnumerable<JToken>)blockTop)
		{
			if (num >= 30)
			{
				break;
			}
			if (!(item["stock_list"] is JArray { Count: not 0 } jArray2))
			{
				continue;
			}
			List<int> list = new List<int>();
			Dictionary<int, JArray> dictionary = new Dictionary<int, JArray>();
			foreach (JToken item2 in (IEnumerable<JToken>)jArray2)
			{
				string text = Str(item2["high"]);
				if (text.Length == 0)
				{
					text = Str(item2["high_days"]);
				}
				int num2 = ParseBoards(text);
				if (!dictionary.ContainsKey(num2))
				{
					dictionary[num2] = new JArray();
					list.Add(num2);
				}
				JArray jArray3 = dictionary[num2];
				if (jArray3.Count < 3)
				{
					JObject jObject = new JObject();
					jObject["StockID"] = Str(item2["code"]);
					jObject["StockName"] = Str(item2["name"]);
					jObject["Tips"] = "";
					jArray3.Add(jObject);
				}
			}
			list.Sort();
			list.Reverse();
			JArray jArray4 = new JArray();
			foreach (int item3 in list)
			{
				JObject jObject2 = new JObject();
				jObject2["TDType"] = item3.ToString();
				jObject2["Stock"] = dictionary[item3];
				jArray4.Add(jObject2);
			}
			JObject jObject3 = new JObject();
			jObject3["Count"] = Str(item["limit_up_num"]);
			jObject3["TD"] = jArray4;
			jObject3["Reason"] = "";
			jObject3["ZSCode"] = Str(item["code"]);
			jObject3["ZSName"] = Str(item["name"]);
			jArray.Add(jObject3);
			num++;
		}
		JObject jObject4 = new JObject();
		jObject4["List"] = jArray;
		jObject4["Date"] = date.ToString("yyyy-MM-dd");
		jObject4["Time"] = 0;
		jObject4["ttag"] = 1;
		jObject4["errcode"] = "";
		return jObject4.ToString(Formatting.None);
	}

	private static JArray GetBlockTop(DateTime date)
	{
		string url = "https://data.10jqka.com.cn/dataapi/limit_up/block_top?filter=HS,GEM2STAR&date=" + date.ToString("yyyyMMdd");
		string text = HttpGet(url, "https://data.10jqka.com.cn/datacenterph/limitup/limtupInfo.html");
		if (string.IsNullOrEmpty(text))
		{
			return new JArray();
		}
		try
		{
			JObject jObject = JObject.Parse(text);
			if (Str(jObject["status_code"]) != "0" && jObject["data"] == null)
			{
				return new JArray();
			}
			if (!(jObject["data"] is JArray collection))
			{
				return new JArray();
			}
			List<JToken> list = new List<JToken>(collection);
			list.Sort(delegate(JToken a, JToken b)
			{
				double value = Num(a["limit_up_num"]);
				return Num(b["limit_up_num"]).CompareTo(value);
			});
			JArray jArray = new JArray();
			foreach (JToken item in list)
			{
				jArray.Add(item);
			}
			return jArray;
		}
		catch
		{
			return new JArray();
		}
	}

	private static int ParseBoards(string high)
	{
		if (string.IsNullOrEmpty(high))
		{
			return 1;
		}
		if (high.IndexOf("首板") >= 0)
		{
			return 1;
		}
		MatchCollection matchCollection = Regex.Matches(high, "([0-9]+)");
		if (matchCollection.Count >= 2 && int.TryParse(matchCollection[1].Value, out var result))
		{
			return (result < 1) ? 1 : result;
		}
		if (matchCollection.Count == 1 && int.TryParse(matchCollection[0].Value, out var result2))
		{
			return (result2 < 1) ? 1 : result2;
		}
		return 1;
	}

	private static string BuildYouZi(DateTime date)
	{
		List<Dept> depts = GetDepts(date);
		JArray jArray = new JArray();
		int num = 0;
		foreach (Dept item in depts)
		{
			if (item.Skip)
			{
				continue;
			}
			if (num >= 30)
			{
				break;
			}
			Dictionary<string, Leg> dictionary = new Dictionary<string, Leg>();
			List<Leg> list = new List<Leg>();
			for (int i = 0; i < item.Buy.Count; i++)
			{
				Leg leg = item.Buy[i];
				if (!dictionary.ContainsKey(leg.Code))
				{
					Leg leg2 = new Leg();
					leg2.Code = leg.Code;
					leg2.Name = leg.Name;
					leg2.Chg = leg.Chg;
					dictionary[leg.Code] = leg2;
					list.Add(leg2);
				}
				dictionary[leg.Code].Amt += leg.Amt;
			}
			for (int j = 0; j < item.Sell.Count; j++)
			{
				Leg leg3 = item.Sell[j];
				if (!dictionary.ContainsKey(leg3.Code))
				{
					Leg leg4 = new Leg();
					leg4.Code = leg3.Code;
					leg4.Name = leg3.Name;
					leg4.Chg = leg3.Chg;
					dictionary[leg3.Code] = leg4;
					list.Add(leg4);
				}
				dictionary[leg3.Code].Amt -= leg3.Amt;
				if (dictionary[leg3.Code].Name.Length == 0)
				{
					dictionary[leg3.Code].Name = leg3.Name;
				}
			}
			list.Sort((Leg a, Leg b) => Math.Abs(b.Amt).CompareTo(Math.Abs(a.Amt)));
			JArray jArray2 = new JArray();
			for (int num2 = 0; num2 < list.Count && num2 < 12; num2++)
			{
				JObject jObject = new JObject();
				jObject["Money"] = ToIntMoney(list[num2].Amt);
				jObject["ID"] = list[num2].Code;
				jObject["Name"] = list[num2].Name;
				jObject["D3"] = 0;
				jObject["IncreaseAmount"] = list[num2].Chg.ToString("0.00");
				jArray2.Add(jObject);
			}
			if (jArray2.Count != 0)
			{
				JObject jObject2 = new JObject();
				jObject2["Sort"] = (num + 1).ToString();
				jObject2["ID"] = item.Code;
				jObject2["ShortName"] = item.Short;
				jObject2["Time"] = "";
				jObject2["List"] = jArray2;
				jObject2["IsReview"] = 0;
				jArray.Add(jObject2);
				num++;
			}
		}
		JObject jObject3 = new JObject();
		jObject3["DongXiang"] = jArray;
		jObject3["Time"] = date.ToString("yyyy-MM-dd");
		jObject3["errcode"] = "";
		jObject3["t"] = 1;
		return jObject3.ToString(Formatting.None);
	}

	private static string BuildDeptInfo(string code, DateTime date)
	{
		List<Dept> depts = GetDepts(date);
		Dept dept = null;
		foreach (Dept item in depts)
		{
			if (item.Code == code)
			{
				dept = item;
				break;
			}
		}
		JObject jObject = new JObject();
		if (dept == null)
		{
			return "{}";
		}
		JArray jArray = new JArray();
		for (int i = 0; i < dept.Buy.Count && i < 10; i++)
		{
			JObject jObject2 = new JObject();
			jObject2["ID"] = dept.Buy[i].Code;
			jObject2["Name"] = dept.Buy[i].Code + " " + dept.Buy[i].Name + " 买" + Amount(dept.Buy[i].Amt);
			jArray.Add(jObject2);
		}
		for (int j = 0; j < dept.Sell.Count && j < 10; j++)
		{
			JObject jObject3 = new JObject();
			jObject3["ID"] = dept.Sell[j].Code;
			jObject3["Name"] = dept.Sell[j].Code + " " + dept.Sell[j].Name + " 卖" + Amount(dept.Sell[j].Amt);
			jArray.Add(jObject3);
		}
		jObject["GID"] = 0;
		jObject["Info"] = "营业部龙虎榜（数据来源：东方财富）";
		jObject["ShortName"] = dept.Full;
		jObject["Total"] = jArray.Count;
		jObject["BusinessList"] = jArray;
		jObject["MsgList"] = "";
		jObject["Time"] = 0;
		jObject["errcode"] = "";
		jObject["t"] = 1;
		return jObject.ToString(Formatting.None);
	}

	private static string BuildLhbMark(DateTime date)
	{
		List<Dept> depts = GetDepts(date);
		List<string> list = new List<string>();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (Dept item in depts)
		{
			for (int i = 0; i < item.Buy.Count; i++)
			{
				if (hashSet.Add(item.Buy[i].Code))
				{
					list.Add(item.Buy[i].Code);
				}
			}
			for (int j = 0; j < item.Sell.Count; j++)
			{
				if (hashSet.Add(item.Sell[j].Code))
				{
					list.Add(item.Sell[j].Code);
				}
			}
		}
		JArray jArray = new JArray();
		for (int k = 0; k < list.Count; k++)
		{
			JObject jObject = new JObject();
			jObject["stockCode"] = list[k];
			jObject["stockName"] = "";
			jObject["rise"] = "";
			jObject["marketId"] = (list[k].StartsWith("6") ? "1" : "0");
			jObject["inflow"] = "";
			jObject["reasonList"] = "";
			jObject["isThree"] = 0;
			jObject["capitalIcon"] = new JArray();
			jObject["departmentIcon"] = new JArray();
			jObject["count"] = 1;
			jArray.Add(jObject);
		}
		JObject jObject2 = new JObject();
		jObject2["list"] = jArray;
		jObject2["date"] = date.ToString("yyyy-MM-dd");
		JObject jObject3 = new JObject();
		jObject3["all"] = jObject2;
		jObject3["org"] = null;
		jObject3["capital"] = null;
		JObject jObject4 = new JObject();
		jObject4["data"] = jObject3;
		jObject4["status_code"] = "0";
		jObject4["status_msg"] = "ok";
		return jObject4.ToString(Formatting.None);
	}

	private static List<Dept> GetDepts(DateTime date)
	{
		string key = date.ToString("yyyy-MM-dd");
		lock (_sync)
		{
			if (_cache.TryGetValue(key, out var value))
			{
				return value;
			}
		}
		List<Dept> list = BuildDepts(date);
		lock (_sync)
		{
			_cache[key] = list;
			if (_cache.Count > 3)
			{
				List<string> list2 = new List<string>(_cache.Keys);
				for (int i = 0; i < list2.Count - 3; i++)
				{
					_cache.Remove(list2[i]);
				}
			}
		}
		return list;
	}

	private static List<Dept> BuildDepts(DateTime date)
	{
		Dictionary<string, Dept> dictionary = new Dictionary<string, Dept>();
		List<string> list = new List<string>();
		FillDetail(dictionary, list, "RPT_BILLBOARD_DAILYDETAILSBUY", date, isBuy: true);
		FillDetail(dictionary, list, "RPT_BILLBOARD_DAILYDETAILSSELL", date, isBuy: false);
		List<string> list2 = new List<string>();
		foreach (Dept value4 in dictionary.Values)
		{
			for (int i = 0; i < value4.Buy.Count; i++)
			{
				list2.Add(value4.Buy[i].Code);
			}
			for (int j = 0; j < value4.Sell.Count; j++)
			{
				list2.Add(value4.Sell[j].Code);
			}
		}
		Dictionary<string, string> stockNames = GetStockNames(list2);
		foreach (Dept value5 in dictionary.Values)
		{
			for (int k = 0; k < value5.Buy.Count; k++)
			{
				if (value5.Buy[k].Name.Length == 0 && stockNames.TryGetValue(value5.Buy[k].Code, out var value))
				{
					value5.Buy[k].Name = value;
				}
			}
			for (int l = 0; l < value5.Sell.Count; l++)
			{
				if (value5.Sell[l].Name.Length == 0 && stockNames.TryGetValue(value5.Sell[l].Code, out var value2))
				{
					value5.Sell[l].Name = value2;
				}
			}
			value5.Buy.Sort((Leg a, Leg b) => b.Amt.CompareTo(a.Amt));
			value5.Sell.Sort((Leg a, Leg b) => b.Amt.CompareTo(a.Amt));
			double num = 0.0;
			for (int num2 = 0; num2 < value5.Buy.Count; num2++)
			{
				num += value5.Buy[num2].Amt;
			}
			double num3 = 0.0;
			for (int num4 = 0; num4 < value5.Sell.Count; num4++)
			{
				num3 += value5.Sell[num4].Amt;
			}
			value5.BuySum = num;
			value5.SellSum = num3;
		}
		List<Dept> list3 = new List<Dept>();
		foreach (string item in list)
		{
			if (dictionary.TryGetValue(item, out var value3))
			{
				list3.Add(value3);
			}
		}
		list3.Sort((Dept a, Dept b) => (b.BuySum + b.SellSum).CompareTo(a.BuySum + a.SellSum));
		return list3;
	}

	private static void FillDetail(Dictionary<string, Dept> map, List<string> order, string report, DateTime date, bool isBuy)
	{
		string text = "(TRADE_DATE%3D%27" + date.ToString("yyyy-MM-dd") + "%27)";
		for (int i = 1; i <= 20; i++)
		{
			string url = "https://datacenter-web.eastmoney.com/api/data/v1/get?reportName=" + report + "&columns=ALL&filter=" + text + "&pageNumber=" + i + "&pageSize=500&source=WEB&client=WEB";
			string text2 = HttpGet(url, "https://data.eastmoney.com/");
			if (string.IsNullOrEmpty(text2))
			{
				break;
			}
			JObject jObject;
			try
			{
				jObject = JObject.Parse(text2);
			}
			catch
			{
				break;
			}
			JToken jToken = jObject["result"];
			if (jToken == null || !(jToken["data"] is JArray { Count: not 0 } jArray))
			{
				break;
			}
			for (int j = 0; j < jArray.Count; j++)
			{
				JToken jToken2 = jArray[j];
				string text3 = Str(jToken2["OPERATEDEPT_CODE"]);
				string text4 = Str(jToken2["OPERATEDEPT_NAME"]);
				string text5 = Str(jToken2["SECURITY_CODE"]);
				if (text5.Length == 0)
				{
					continue;
				}
				string text6 = ((text3.Length > 0) ? text3 : text4);
				if (text6.Length == 0)
				{
					continue;
				}
				if (!map.TryGetValue(text6, out var value))
				{
					value = new Dept();
					value.Code = text6;
					value.Full = text4;
					value.Short = ShortDept(text4);
					if (text4 == "自然人" || text4.IndexOf("中小投资者") >= 0)
					{
						value.Skip = true;
					}
					map[text6] = value;
					order.Add(text6);
				}
				Leg value2 = null;
				Dictionary<string, Leg> dictionary = (isBuy ? value.BuyMap : value.SellMap);
				if (dictionary.TryGetValue(text5, out value2))
				{
					double num = (isBuy ? Num(jToken2["BUY"]) : Num(jToken2["SELL"]));
					if (num > value2.Amt)
					{
						value2.Amt = num;
					}
					continue;
				}
				Leg leg = new Leg();
				leg.Code = text5;
				leg.Chg = Num(jToken2["CHANGE_RATE"]);
				leg.Amt = (isBuy ? Num(jToken2["BUY"]) : Num(jToken2["SELL"]));
				if (!(leg.Amt <= 0.0))
				{
					dictionary[text5] = leg;
					if (isBuy)
					{
						value.Buy.Add(leg);
					}
					else
					{
						value.Sell.Add(leg);
					}
				}
			}
			int num2 = (int)Num(jToken["pages"]);
			if (i >= num2 || num2 <= 0)
			{
				break;
			}
		}
	}

	private static Dictionary<string, string> GetStockNames(List<string> codes)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<string> list = new List<string>();
		foreach (string code in codes)
		{
			if (code.Length == 6 && !dictionary.ContainsKey(code))
			{
				dictionary[code] = "";
				list.Add(code);
			}
		}
		if (list.Count == 0)
		{
			return dictionary;
		}
		for (int i = 0; i < list.Count; i += 50)
		{
			List<string> range = list.GetRange(i, Math.Min(50, list.Count - i));
			List<string> list2 = new List<string>();
			for (int j = 0; j < range.Count; j++)
			{
				list2.Add(range[j].StartsWith("6") ? ("1." + range[j]) : ("0." + range[j]));
			}
			string url = "https://push2.eastmoney.com/api/qt/ulist.np/get?fltt=2&fields=f12,f14&secids=" + string.Join(",", list2.ToArray());
			string text = HttpGet(url, "https://quote.eastmoney.com/");
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			try
			{
				JObject jObject = JObject.Parse(text);
				JToken jToken = jObject["data"];
				if (jToken == null || !(jToken["diff"] is JArray jArray))
				{
					continue;
				}
				for (int k = 0; k < jArray.Count; k++)
				{
					string text2 = Str(jArray[k]["f12"]);
					string text3 = Str(jArray[k]["f14"]);
					if (text2.Length > 0 && text3.Length > 0)
					{
						dictionary[text2] = text3;
					}
				}
			}
			catch
			{
			}
		}
		return dictionary;
	}

	private static string HttpGet(string url, string referer)
	{
		HttpHelper httpHelper = new HttpHelper();
		HttpItem item = new HttpItem
		{
			URL = url,
			Method = "GET",
			Timeout = 20000,
			ReadWriteTimeout = 15000,
			IsToLower = false,
			Cookie = "",
			UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36",
			Accept = "*/*",
			ContentType = "application/json",
			Referer = referer,
			Postdata = "",
			ResultType = ResultType.String
		};
		return httpHelper.GetHtml(item).Html;
	}

	private static string Str(JToken t)
	{
		if (t == null)
		{
			return "";
		}
		if (t is JValue jValue)
		{
			if (jValue.Value == null)
			{
				return "";
			}
			return Convert.ToString(jValue.Value).Trim().Trim('"');
		}
		if (t.Type == JTokenType.Null)
		{
			return "";
		}
		return t.ToString().Trim().Trim('"');
	}

	private static double Num(JToken t)
	{
		if (t == null)
		{
			return 0.0;
		}
		string text = ((!(t is JValue jValue)) ? t.ToString() : ((jValue.Value == null) ? "" : Convert.ToString(jValue.Value)));
		if (string.IsNullOrEmpty(text) || text == "null" || text == "-")
		{
			return 0.0;
		}
		if (double.TryParse(text.Trim().Trim('"'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		return 0.0;
	}

	private static int ToIntMoney(double amt)
	{
		if (amt > 2000000000.0)
		{
			return 2000000000;
		}
		if (amt < -2000000000.0)
		{
			return -2000000000;
		}
		return (int)Math.Round(amt);
	}

	private static string Amount(double amt)
	{
		double num = Math.Abs(amt);
		if (num >= 100000000.0)
		{
			return Math.Round(amt * 1E-08, 2).ToString("0.00") + "亿";
		}
		return Math.Round(amt * 0.0001, 0).ToString("0") + "万";
	}

	private static string ShortDept(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return "未知营业部";
		}
		string text = name;
		text = text.Replace("股份有限公司", "");
		text = text.Replace("有限责任公司", "");
		text = text.Replace("有限公司", "");
		return text.Replace("证券营业部", "营业部");
	}
}
