using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace 简单复盘
{
	/// <summary>
	/// 龙虎榜类数据适配层（第二轮）。
	/// 拦截原本指向 longhuvip / kaipanla / eq.10jqka 的请求，改用东方财富营业部龙虎榜明细
	/// 与同花顺板块涨停数据重建，输出结构保持与原接口一致，界面渲染代码无需改动。
	/// </summary>
	internal static class LhbApi
	{
		private const string UA = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";

		#region 内部数据结构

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
			public bool Skip; // 自然人/中小投资者等散户聚合账户，不当作游资展示
			public double BuySum;
			public double SellSum;
		}

		#endregion

		private static readonly object _sync = new object();
		private static readonly Dictionary<string, List<Dept>> _cache = new Dictionary<string, List<Dept>>();

		#region 入口

		/// <summary>命中已停服接口时返回替代 JSON，否则返回 null 走原逻辑。</summary>
		public static string TryResolve(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				return null;
			}
			string u = url.ToLower();
			bool hit = u.IndexOf("longhuvip") >= 0
				|| u.IndexOf("kaipanla") >= 0
				|| u.IndexOf("eq.10jqka.com.cn/lhbclient") >= 0
				|| u.IndexOf("page.tdx.com.cn") >= 0;
			if (!hit)
			{
				return null;
			}
			try
			{
				if (u.IndexOf("getytfp_lhbdx") >= 0)
				{
					return BuildCoreLhb(ParseDate(url));
				}
				if (u.IndexOf("getytfp_bkhx") >= 0)
				{
					return BuildBkhx(ParseDate(url));
				}
				if (u.IndexOf("youzidongxiangbylist") >= 0)
				{
					return BuildYouZi(ParseDate(url));
				}
				if (u.IndexOf("groupinfo") >= 0)
				{
					return BuildDeptInfo(GrabParam(url, "GID"), ParseDate(url));
				}
				if (u.IndexOf("lhbclient/data/method/indexdata") >= 0)
				{
					return BuildLhbMark(ParseDate(url));
				}
				// 其余已停服接口（GetPlateInfo 等）直接返回空对象，避免界面按原超时时间卡死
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
				Match m = Regex.Match(url, "(?:date|time)=([0-9]{4}-[0-9]{2}-[0-9]{2})", RegexOptions.IgnoreCase);
				if (m.Success)
				{
					DateTime d;
					if (DateTime.TryParse(m.Groups[1].Value, out d))
					{
						return d.Date;
					}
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
				Match m = Regex.Match(url, key + "=([^&\\s]+)", RegexOptions.IgnoreCase);
				if (m.Success)
				{
					return m.Groups[1].Value.Trim();
				}
			}
			catch
			{
			}
			return "";
		}

		#endregion

		#region 核心龙虎（原 GetYTFP_LHBDX）：营业部买入/卖出明细

		private static string BuildCoreLhb(DateTime date)
		{
			List<Dept> depts = GetDepts(date);
			JArray list = new JArray();
			int take = 0;
			foreach (Dept d in depts)
			{
				if (d.Skip)
				{
					continue;
				}
				if (take >= 25)
				{
					break;
				}
				JArray buy = new JArray();
				for (int i = 0; i < d.Buy.Count && i < 8; i++)
				{
					JObject o = new JObject();
					o["Sto"] = d.Buy[i].Code;
					o["StoN"] = d.Buy[i].Name;
					o["Money"] = ToIntMoney(d.Buy[i].Amt);
					o["Three"] = 0;
					buy.Add(o);
				}
				JArray sell = new JArray();
				for (int j = 0; j < d.Sell.Count && j < 8; j++)
				{
					JObject o2 = new JObject();
					o2["Sto"] = d.Sell[j].Code;
					o2["StoN"] = d.Sell[j].Name;
					o2["Money"] = d.Sell[j].Amt;
					o2["Three"] = 0;
					sell.Add(o2);
				}
				if (buy.Count == 0 && sell.Count == 0)
				{
					continue;
				}
				JObject item = new JObject();
				item["BName"] = d.Short;
				item["BID"] = 0;
				item["Buy"] = buy;
				item["Sell"] = sell;
				list.Add(item);
				take++;
			}
			JObject root = new JObject();
			root["List"] = list;
			root["Date"] = date.ToString("yyyy-MM-dd");
			root["Time"] = 0;
			root["ttag"] = 1;
			root["errcode"] = "";
			return root.ToString(Formatting.None);
		}

		#endregion

		#region 板块回响（原 GetYTFP_BKHX）：同花顺板块涨停榜

		private static string BuildBkhx(DateTime date)
		{
			JArray blocks = GetBlockTop(date);
			JArray list = new JArray();
			int take = 0;
			foreach (JToken b in blocks)
			{
				if (take >= 30)
				{
					break;
				}
				JArray stocks = b["stock_list"] as JArray;
				if (stocks == null || stocks.Count == 0)
				{
					continue;
				}
				// 按连板数分组：连板数越高排越前
				List<int> heights = new List<int>();
				Dictionary<int, JArray> group = new Dictionary<int, JArray>();
				foreach (JToken s in stocks)
				{
					string high = Str(s["high"]);
					if (high.Length == 0)
					{
						high = Str(s["high_days"]);
					}
					int n = ParseBoards(high);
					if (!group.ContainsKey(n))
					{
						group[n] = new JArray();
						heights.Add(n);
					}
					JArray arr = (JArray)group[n];
					if (arr.Count >= 3)
					{
						continue; // 界面每板一行只放 3 只
					}
					JObject so = new JObject();
					so["StockID"] = Str(s["code"]);
					so["StockName"] = Str(s["name"]);
					so["Tips"] = "";
					arr.Add(so);
				}
				heights.Sort();
				heights.Reverse();
				JArray td = new JArray();
				foreach (int h in heights)
				{
					JObject t = new JObject();
					t["TDType"] = h.ToString();
					t["Stock"] = group[h];
					td.Add(t);
				}
				JObject item = new JObject();
				item["Count"] = Str(b["limit_up_num"]);
				item["TD"] = td;
				item["Reason"] = "";
				item["ZSCode"] = Str(b["code"]);
				item["ZSName"] = Str(b["name"]);
				list.Add(item);
				take++;
			}
			JObject root = new JObject();
			root["List"] = list;
			root["Date"] = date.ToString("yyyy-MM-dd");
			root["Time"] = 0;
			root["ttag"] = 1;
			root["errcode"] = "";
			return root.ToString(Formatting.None);
		}

		private static JArray GetBlockTop(DateTime date)
		{
			string url = "https://data.10jqka.com.cn/dataapi/limit_up/block_top?filter=HS,GEM2STAR&date=" + date.ToString("yyyyMMdd");
			string body = HttpGet(url, "https://data.10jqka.com.cn/datacenterph/limitup/limtupInfo.html");
			if (string.IsNullOrEmpty(body))
			{
				return new JArray();
			}
			try
			{
				JObject o = JObject.Parse(body);
				if (Str(o["status_code"]) != "0" && o["data"] == null)
				{
					return new JArray();
				}
				JArray data = o["data"] as JArray;
				if (data == null)
				{
					return new JArray();
				}
				// 板块按涨停家数降序
				List<JToken> sorted = new List<JToken>(data);
				sorted.Sort(delegate (JToken a, JToken b)
				{
					double x = Num(a["limit_up_num"]);
					double y = Num(b["limit_up_num"]);
					return y.CompareTo(x);
				});
				JArray result = new JArray();
				foreach (JToken t in sorted)
				{
					result.Add(t);
				}
				return result;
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
			MatchCollection ms = Regex.Matches(high, "([0-9]+)");
			if (ms.Count >= 2)
			{
				int n;
				if (int.TryParse(ms[1].Value, out n))
				{
					return n < 1 ? 1 : n;
				}
			}
			if (ms.Count == 1)
			{
				int n2;
				if (int.TryParse(ms[0].Value, out n2))
				{
					return n2 < 1 ? 1 : n2;
				}
			}
			return 1;
		}

		#endregion

		#region 游资动向（原 YouZiDongXiangByList）：营业部维度个股净买卖

		private static string BuildYouZi(DateTime date)
		{
			List<Dept> depts = GetDepts(date);
			JArray arr = new JArray();
			int take = 0;
			foreach (Dept d in depts)
			{
				if (d.Skip)
				{
					continue;
				}
				if (take >= 30)
				{
					break;
				}
				// 合并买卖同一只股票，按净额排序
				Dictionary<string, Leg> merged = new Dictionary<string, Leg>();
				List<Leg> order = new List<Leg>();
				for (int i = 0; i < d.Buy.Count; i++)
				{
					Leg b = d.Buy[i];
					if (!merged.ContainsKey(b.Code))
					{
						Leg m = new Leg();
						m.Code = b.Code;
						m.Name = b.Name;
						m.Chg = b.Chg;
						merged[b.Code] = m;
						order.Add(m);
					}
					merged[b.Code].Amt += b.Amt;
				}
				for (int j = 0; j < d.Sell.Count; j++)
				{
					Leg s = d.Sell[j];
					if (!merged.ContainsKey(s.Code))
					{
						Leg m2 = new Leg();
						m2.Code = s.Code;
						m2.Name = s.Name;
						m2.Chg = s.Chg;
						merged[s.Code] = m2;
						order.Add(m2);
					}
					merged[s.Code].Amt -= s.Amt;
					if (merged[s.Code].Name.Length == 0)
					{
						merged[s.Code].Name = s.Name;
					}
				}
				order.Sort(delegate (Leg a, Leg b)
				{
					return Math.Abs(b.Amt).CompareTo(Math.Abs(a.Amt));
				});
				JArray sub = new JArray();
				for (int k = 0; k < order.Count && k < 12; k++)
				{
					JObject o = new JObject();
					o["Money"] = ToIntMoney(order[k].Amt);
					o["ID"] = order[k].Code;
					o["Name"] = order[k].Name;
					o["D3"] = 0;
					o["IncreaseAmount"] = order[k].Chg.ToString("0.00");
					sub.Add(o);
				}
				if (sub.Count == 0)
				{
					continue;
				}
				JObject item = new JObject();
				item["Sort"] = (take + 1).ToString();
				item["ID"] = d.Code;
				item["ShortName"] = d.Short;
				item["Time"] = "";
				item["List"] = sub;
				item["IsReview"] = 0;
				arr.Add(item);
				take++;
			}
			JObject root = new JObject();
			root["DongXiang"] = arr;
			root["Time"] = date.ToString("yyyy-MM-dd");
			root["errcode"] = "";
			root["t"] = 1;
			return root.ToString(Formatting.None);
		}

		#endregion

		#region 营业部资料（原 GroupInfo）：点击游资行的右侧说明

		private static string BuildDeptInfo(string code, DateTime date)
		{
			List<Dept> depts = GetDepts(date);
			Dept hit = null;
			foreach (Dept d in depts)
			{
				if (d.Code == code)
				{
					hit = d;
					break;
				}
			}
			JObject root = new JObject();
			if (hit == null)
			{
				return "{}";
			}
			JArray bl = new JArray();
			for (int i = 0; i < hit.Buy.Count && i < 10; i++)
			{
				JObject o = new JObject();
				o["ID"] = hit.Buy[i].Code;
				o["Name"] = hit.Buy[i].Code + " " + hit.Buy[i].Name + " 买" + Amount(hit.Buy[i].Amt);
				bl.Add(o);
			}
			for (int j = 0; j < hit.Sell.Count && j < 10; j++)
			{
				JObject o2 = new JObject();
				o2["ID"] = hit.Sell[j].Code;
				o2["Name"] = hit.Sell[j].Code + " " + hit.Sell[j].Name + " 卖" + Amount(hit.Sell[j].Amt);
				bl.Add(o2);
			}
			root["GID"] = 0;
			root["Info"] = "营业部龙虎榜（数据来源：东方财富）";
			root["ShortName"] = hit.Full;
			root["Total"] = bl.Count;
			root["BusinessList"] = bl;
			root["MsgList"] = "";
			root["Time"] = 0;
			root["errcode"] = "";
			root["t"] = 1;
			return root.ToString(Formatting.None);
		}

		#endregion

		#region 标记龙虎榜（原 eq.10jqka indexData）：只用当日上榜股票代码

		private static string BuildLhbMark(DateTime date)
		{
			List<Dept> depts = GetDepts(date);
			List<string> codes = new List<string>();
			HashSet<string> seen = new HashSet<string>();
			foreach (Dept d in depts)
			{
				for (int i = 0; i < d.Buy.Count; i++)
				{
					if (seen.Add(d.Buy[i].Code))
					{
						codes.Add(d.Buy[i].Code);
					}
				}
				for (int j = 0; j < d.Sell.Count; j++)
				{
					if (seen.Add(d.Sell[j].Code))
					{
						codes.Add(d.Sell[j].Code);
					}
				}
			}
			JArray list = new JArray();
			for (int k = 0; k < codes.Count; k++)
			{
				JObject o = new JObject();
				o["stockCode"] = codes[k];
				o["stockName"] = "";
				o["rise"] = "";
				o["marketId"] = codes[k].StartsWith("6") ? "1" : "0";
				o["inflow"] = "";
				o["reasonList"] = "";
				o["isThree"] = 0;
				o["capitalIcon"] = new JArray();
				o["departmentIcon"] = new JArray();
				o["count"] = 1;
				list.Add(o);
			}
			JObject all = new JObject();
			all["list"] = list;
			all["date"] = date.ToString("yyyy-MM-dd");
			JObject data = new JObject();
			data["all"] = all;
			data["org"] = null;
			data["capital"] = null;
			JObject root = new JObject();
			root["data"] = data;
			root["status_code"] = "0";
			root["status_msg"] = "ok";
			return root.ToString(Formatting.None);
		}

		#endregion

		#region 东财营业部龙虎榜聚合

		private static List<Dept> GetDepts(DateTime date)
		{
			string key = date.ToString("yyyy-MM-dd");
			lock (_sync)
			{
				List<Dept> cached;
				if (_cache.TryGetValue(key, out cached))
				{
					return cached;
				}
			}
			List<Dept> built = BuildDepts(date);
			lock (_sync)
			{
				_cache[key] = built;
				// 只保留最近 3 天，避免内存膨胀
				if (_cache.Count > 3)
				{
					List<string> keys = new List<string>(_cache.Keys);
					for (int i = 0; i < keys.Count - 3; i++)
					{
						_cache.Remove(keys[i]);
					}
				}
			}
			return built;
		}

		private static List<Dept> BuildDepts(DateTime date)
		{
			Dictionary<string, Dept> map = new Dictionary<string, Dept>();
			List<string> order = new List<string>();
			FillDetail(map, order, "RPT_BILLBOARD_DAILYDETAILSBUY", date, true);
			FillDetail(map, order, "RPT_BILLBOARD_DAILYDETAILSSELL", date, false);

			// 股票名称批量补齐
			List<string> codes = new List<string>();
			foreach (Dept d in map.Values)
			{
				for (int i = 0; i < d.Buy.Count; i++)
				{
					codes.Add(d.Buy[i].Code);
				}
				for (int j = 0; j < d.Sell.Count; j++)
				{
					codes.Add(d.Sell[j].Code);
				}
			}
			Dictionary<string, string> names = GetStockNames(codes);
			foreach (Dept d in map.Values)
			{
				for (int i = 0; i < d.Buy.Count; i++)
				{
					string nm;
					if (d.Buy[i].Name.Length == 0 && names.TryGetValue(d.Buy[i].Code, out nm))
					{
						d.Buy[i].Name = nm;
					}
				}
				for (int j = 0; j < d.Sell.Count; j++)
				{
					string nm2;
					if (d.Sell[j].Name.Length == 0 && names.TryGetValue(d.Sell[j].Code, out nm2))
					{
						d.Sell[j].Name = nm2;
					}
				}
				d.Buy.Sort(delegate (Leg a, Leg b) { return b.Amt.CompareTo(a.Amt); });
				d.Sell.Sort(delegate (Leg a, Leg b) { return b.Amt.CompareTo(a.Amt); });
				double bs = 0;
				for (int k = 0; k < d.Buy.Count; k++)
				{
					bs += d.Buy[k].Amt;
				}
				double ss = 0;
				for (int m = 0; m < d.Sell.Count; m++)
				{
					ss += d.Sell[m].Amt;
				}
				d.BuySum = bs;
				d.SellSum = ss;
			}

			List<Dept> result = new List<Dept>();
			foreach (string code in order)
			{
				Dept d2;
				if (map.TryGetValue(code, out d2))
				{
					result.Add(d2);
				}
			}
			// 按买入总额 + 卖出总额排序，活跃营业部在前
			result.Sort(delegate (Dept a, Dept b)
			{
				return (b.BuySum + b.SellSum).CompareTo(a.BuySum + a.SellSum);
			});
			return result;
		}

		private static void FillDetail(Dictionary<string, Dept> map, List<string> order, string report, DateTime date, bool isBuy)
		{
			string filter = "(TRADE_DATE%3D%27" + date.ToString("yyyy-MM-dd") + "%27)";
			int page = 1;
			while (page <= 20)
			{
				string url = "https://datacenter-web.eastmoney.com/api/data/v1/get?reportName=" + report
					+ "&columns=ALL&filter=" + filter + "&pageNumber=" + page + "&pageSize=500&source=WEB&client=WEB";
				string body = HttpGet(url, "https://data.eastmoney.com/");
				if (string.IsNullOrEmpty(body))
				{
					break;
				}
				JObject o;
				try
				{
					o = JObject.Parse(body);
				}
				catch
				{
					break;
				}
				JToken res = o["result"];
				if (res == null)
				{
					break;
				}
				JArray data = res["data"] as JArray;
				if (data == null || data.Count == 0)
				{
					break;
				}
				for (int i = 0; i < data.Count; i++)
				{
					JToken row = data[i];
					string deptCode = Str(row["OPERATEDEPT_CODE"]);
					string deptName = Str(row["OPERATEDEPT_NAME"]);
					string stockCode = Str(row["SECURITY_CODE"]);
					if (stockCode.Length == 0)
					{
						continue;
					}
					string key = deptCode.Length > 0 ? deptCode : deptName;
					if (key.Length == 0)
					{
						continue;
					}
					Dept d;
					if (!map.TryGetValue(key, out d))
					{
						d = new Dept();
						d.Code = key;
						d.Full = deptName;
						d.Short = ShortDept(deptName);
						if (deptName == "自然人" || deptName.IndexOf("中小投资者") >= 0)
						{
							d.Skip = true;
						}
						map[key] = d;
						order.Add(key);
					}
					Leg exist = null;
					Dictionary<string, Leg> bag = isBuy ? d.BuyMap : d.SellMap;
					if (bag.TryGetValue(stockCode, out exist))
					{
						// 东财同一营业部同一股票会按不同上榜原因拆成多行，金额是同一笔的重复统计，取最大值
						double amt = isBuy ? Num(row["BUY"]) : Num(row["SELL"]);
						if (amt > exist.Amt)
						{
							exist.Amt = amt;
						}
						continue;
					}
					Leg leg = new Leg();
					leg.Code = stockCode;
					leg.Chg = Num(row["CHANGE_RATE"]);
					leg.Amt = isBuy ? Num(row["BUY"]) : Num(row["SELL"]);
					if (leg.Amt <= 0)
					{
						continue;
					}
					bag[stockCode] = leg;
					if (isBuy)
					{
						d.Buy.Add(leg);
					}
					else
					{
						d.Sell.Add(leg);
					}
				}
				int pages = (int)Num(res["pages"]);
				if (page >= pages || pages <= 0)
				{
					break;
				}
				page++;
			}
		}

		private static Dictionary<string, string> GetStockNames(List<string> codes)
		{
			Dictionary<string, string> map = new Dictionary<string, string>();
			List<string> uniq = new List<string>();
			foreach (string c in codes)
			{
				if (c.Length == 6 && !map.ContainsKey(c))
				{
					map[c] = "";
					uniq.Add(c);
				}
			}
			if (uniq.Count == 0)
			{
				return map;
			}
			for (int start = 0; start < uniq.Count; start += 50)
			{
				List<string> part = uniq.GetRange(start, Math.Min(50, uniq.Count - start));
				List<string> secids = new List<string>();
				for (int i = 0; i < part.Count; i++)
				{
					secids.Add(part[i].StartsWith("6") ? ("1." + part[i]) : ("0." + part[i]));
				}
				string url = "https://push2.eastmoney.com/api/qt/ulist.np/get?fltt=2&fields=f12,f14&secids=" + string.Join(",", secids.ToArray());
				string body = HttpGet(url, "https://quote.eastmoney.com/");
				if (string.IsNullOrEmpty(body))
				{
					continue;
				}
				try
				{
					JObject o = JObject.Parse(body);
					JToken data = o["data"];
					if (data == null)
					{
						continue;
					}
					JArray diff = data["diff"] as JArray;
					if (diff == null)
					{
						continue;
					}
					for (int k = 0; k < diff.Count; k++)
					{
						string cd = Str(diff[k]["f12"]);
						string nm = Str(diff[k]["f14"]);
						if (cd.Length > 0 && nm.Length > 0)
						{
							map[cd] = nm;
						}
					}
				}
				catch
				{
				}
			}
			return map;
		}

		#endregion

		#region 工具

		private static string HttpGet(string url, string referer)
		{
			HttpHelper helper = new HttpHelper();
			HttpItem item = new HttpItem
			{
				URL = url,
				Method = "GET",
				Timeout = 20000,
				ReadWriteTimeout = 15000,
				IsToLower = false,
				Cookie = "",
				UserAgent = UA,
				Accept = "*/*",
				ContentType = "application/json",
				Referer = referer,
				Postdata = "",
				ResultType = ResultType.String
			};
			return helper.GetHtml(item).Html;
		}

		private static string Str(JToken t)
		{
			if (t == null)
			{
				return "";
			}
			JValue v = t as JValue;
			if (v != null)
			{
				if (v.Value == null)
				{
					return "";
				}
				return Convert.ToString(v.Value).Trim().Trim('"');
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
				return 0;
			}
			JValue v = t as JValue;
			string s = v != null ? (v.Value == null ? "" : Convert.ToString(v.Value)) : t.ToString();
			if (string.IsNullOrEmpty(s) || s == "null" || s == "-")
			{
				return 0;
			}
			double d;
			if (double.TryParse(s.Trim().Trim('"'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out d))
			{
				return d;
			}
			return 0;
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
			double a = Math.Abs(amt);
			if (a >= 100000000.0)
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
			string s = name;
			s = s.Replace("股份有限公司", "");
			s = s.Replace("有限责任公司", "");
			s = s.Replace("有限公司", "");
			s = s.Replace("证券营业部", "营业部");
			return s;
		}

		#endregion
	}
}
