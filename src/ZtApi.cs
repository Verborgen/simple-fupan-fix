using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace 简单复盘
{
	/// <summary>
	/// 涨跌停板数据适配层。
	/// 原版数据来自选股宝 flash-api.xuangubao.cn，该接口已停止服务。
	/// 这里改用「同花顺数据中心」涨停池 + 「东方财富」涨停/跌停/炸板池，
	/// 并转换成原程序使用的选股宝 JSON 结构，界面代码无需改动。
	/// </summary>
	internal static class ZtApi
	{
		private const string UA = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";
		private const string EmUt = "7eea3edcaed734bea9cbfc24409ed989";
		private const string ThsField = "199112,10,9001,330323,330324,330325,9002,330329,133971,133970,1968584,3475914,9003,9004";

		/// <summary>跌幅榜缓存（用于补齐跌停池口径，含 ST）。</summary>
		private static List<JObject> _dtCache;
		private static DateTime _dtCacheTime = DateTime.MinValue;

		/// <summary>15 秒内的重复请求直接返回上一次结果，避免同一次复盘里反复拉同一个接口。</summary>
		private static readonly Dictionary<string, string> _httpCache = new Dictionary<string, string>();
		private static readonly Dictionary<string, DateTime> _httpCacheTime = new Dictionary<string, DateTime>();

		static ZtApi()
		{
			// 默认每域名只允许 2 个并发连接，改成 32，让预热时的并发请求真的并发
			try
			{
				System.Net.ServicePointManager.DefaultConnectionLimit = 32;
				System.Net.ServicePointManager.Expect100Continue = false;
				System.Net.ServicePointManager.SecurityProtocol |= System.Net.SecurityProtocolType.Tls12;
			}
			catch
			{
			}
		}

		#region 入口：拦截原来的选股宝地址

		/// <summary>如果 url 是失效的选股宝接口，返回等价数据；否则返回 null 交由原逻辑处理。</summary>
		public static string TryResolve(string url)
		{
			string result = Resolve(url);
			if (Environment.GetEnvironmentVariable("ZTAPI_LOG") == "1" && result != null)
			{
				try
				{
					System.IO.File.AppendAllText("ztapi.log", DateTime.Now.ToString("HH:mm:ss") + " " + url + "\r\n" + result + "\r\n\r\n", Encoding.UTF8);
				}
				catch
				{
				}
			}
			return result;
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
					Match m = Regex.Match(url, @"pool_name=([a-z_]+)");
					string pool = m.Success ? m.Groups[1].Value : "";
					return BuildPool(pool, ParseDate(url));
				}
				if (url.IndexOf("/api/market_indicator/line", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					Match m2 = Regex.Match(url, @"fields=([a-z_,]+)");
					return BuildIndicator(m2.Success ? m2.Groups[1].Value : "", ParseDate(url));
				}
				if (url.IndexOf("/api/surge_stock/", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return "{\"code\":200,\"message\":\"\",\"data\":{\"items\":[]}}";
				}
			}
			catch
			{
			}
			// 兜底：返回空结构，避免再去连已停服的域名而卡住界面
			return "{}";
		}

		private static DateTime ParseDate(string url)
		{
			Match m = Regex.Match(url, @"date=(\d{4})-(\d{2})-(\d{2})");
			if (m.Success)
			{
				try
				{
					return new DateTime(int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value), int.Parse(m.Groups[3].Value));
				}
				catch
				{
				}
			}
			return DateTime.Today;
		}

		#endregion

		#region 各个池子的组装

		private static string BuildPool(string pool, DateTime date)
		{
			if (pool == "limit_up")
			{
				return BuildLimitUp(date);
			}
			if (pool == "limit_down")
			{
				return BuildLimitDown(date);
			}
			if (pool == "limit_up_broken")
			{
				return BuildBroken(date);
			}
			if (pool == "yesterday_limit_up")
			{
				return BuildYesterday(date);
			}
			return "{}";
		}

		/// <summary>涨停板：东财结构与同花顺涨停原因合并。</summary>
		private static string BuildLimitUp(DateTime date)
		{
			string day = date.ToString("yyyyMMdd");
			List<JObject> emRows = GetEmPool("getTopicZTPool", day, "fbt:asc");
			JObject thsRoot = GetThsPool(date);
			List<JObject> thsRows = thsRoot == null ? null : (thsRoot["data"] == null ? null : thsRoot["data"]["info"] as JArray == null ? null : ToList(thsRoot["data"]["info"] as JArray));

			Dictionary<string, JObject> thsMap = new Dictionary<string, JObject>();
			if (thsRows != null)
			{
				foreach (JObject row in thsRows)
				{
					string code = Str(row["code"]);
					if (code.Length > 0 && !thsMap.ContainsKey(code))
					{
						thsMap.Add(code, row);
					}
				}
			}

			// 涨停池里的 hybk 是东财的缩写行业名（如「房地产开」），
			// 另外取一次批量行情里的 f100 拿到完整行业名（如「房地产开发」）。
			Dictionary<string, JObject> quoteMap = null;
			if (emRows != null && emRows.Count > 0)
			{
				List<string> codes = new List<string>();
				foreach (JObject em in emRows)
				{
					string c = Str(em["c"]);
					if (c.Length > 0)
					{
						codes.Add(c);
					}
				}
				quoteMap = GetQuotes(codes);
			}

			List<JObject> result = new List<JObject>();
			HashSet<string> used = new HashSet<string>();

			if (emRows != null)
			{
				foreach (JObject em in emRows)
				{
					string code = Str(em["c"]);
					if (code.Length == 0 || used.Contains(code))
					{
						continue;
					}
					used.Add(code);
					JObject ths;
					thsMap.TryGetValue(code, out ths);

					JObject item = NewItem(code, Str(em["n"]));
					double price = Num(em["p"]) / 1000.0;
					double ltsz = Num(em["ltsz"]);
					double fund = Num(em["fund"]);
					item["price"] = price;
					item["change_percent"] = Num(em["zdp"]) / 100.0;
					item["turnover_ratio"] = Num(em["hs"]) / 100.0;
					item["buy_lock_volume_ratio"] = ltsz > 0.0 ? fund / ltsz : 0.0;
					item["non_restricted_capital"] = ltsz;
					item["total_capital"] = Num(em["tshare"]);
					item["limit_up_days"] = (int)Num(em["lbc"]);
					item["break_limit_up_times"] = (int)Num(em["zbc"]);
					item["first_limit_up"] = ToEpoch(date, Num(em["fbt"]));
					item["last_limit_up"] = ToEpoch(date, Num(em["lbt"]));
					JToken zttj = em["zttj"];
					if (zttj != null)
					{
						item["m_days_n_boards_days"] = (int)Num(zttj["days"]);
						item["m_days_n_boards_boards"] = (int)Num(zttj["ct"]);
					}
					string reason = ths == null ? "" : Str(ths["reason_type"]);
					string industry = Str(em["hybk"]);
					JObject quote;
					if (quoteMap != null && quoteMap.TryGetValue(code, out quote))
					{
						string fullIndustry = Str(quote["f100"]);
						if (fullIndustry.Length > 0)
						{
							industry = fullIndustry;
						}
					}
					item["surge_reason"] = BuildReason(code, reason, industry);
					result.Add(item);
				}
			}

			if (thsRows != null)
			{
				foreach (JObject ths in thsRows)
				{
					string code = Str(ths["code"]);
					if (code.Length == 0 || used.Contains(code))
					{
						continue;
					}
					used.Add(code);
					JObject item = NewItem(code, Str(ths["name"]));
					int days;
					int boards;
					ParseHighDays((long)Num(ths["high_days_value"]), Str(ths["high_days"]), out days, out boards);
					double cv = Num(ths["currency_value"]);
					item["price"] = Num(ths["latest"]);
					item["change_percent"] = Num(ths["change_rate"]) / 100.0;
					item["turnover_ratio"] = Num(ths["turnover_rate"]) / 100.0;
					item["buy_lock_volume_ratio"] = cv > 0.0 ? Num(ths["order_amount"]) / cv : 0.0;
					item["non_restricted_capital"] = cv;
					item["total_capital"] = cv;
					item["limit_up_days"] = boards;
					item["break_limit_up_times"] = (int)Num(ths["open_num"]);
					item["first_limit_up"] = (long)Num(ths["first_limit_up_time"]);
					item["last_limit_up"] = (long)Num(ths["last_limit_up_time"]);
					item["m_days_n_boards_days"] = days;
					item["m_days_n_boards_boards"] = boards;
					item["surge_reason"] = BuildReason(code, Str(ths["reason_type"]), "");
					result.Add(item);
				}
			}

			// 按连板高度从高到低，同高度按首封时间从早到晚
			result.Sort(delegate(JObject a, JObject b)
			{
				int ba = (int)Num(a["limit_up_days"]);
				int bb = (int)Num(b["limit_up_days"]);
				if (ba != bb)
				{
					return bb.CompareTo(ba);
				}
				return Num(a["first_limit_up"]).CompareTo(Num(b["first_limit_up"]));
			});

			return Wrap(result);
		}

		/// <summary>跌停板：东方财富跌停池（支持历史日期）；当日再用全市场跌幅榜补齐 ST 与漏项。</summary>
		private static string BuildLimitDown(DateTime date)
		{
			List<JObject> emRows = GetEmPool("getTopicDTPool", date.ToString("yyyyMMdd"), "fund:asc");
			List<JObject> result = new List<JObject>();
			HashSet<string> used = new HashSet<string>();
			if (emRows != null)
			{
				foreach (JObject em in emRows)
				{
					string code = Str(em["c"]);
					if (code.Length == 0 || used.Contains(code))
					{
						continue;
					}
					used.Add(code);
					JObject item = NewItem(code, Str(em["n"]));
					double ltsz2 = Num(em["ltsz"]);
					long lbt = ToEpoch(date, Num(em["lbt"]));
					item["price"] = Num(em["p"]) / 1000.0;
					item["change_percent"] = Num(em["zdp"]) / 100.0;
					item["turnover_ratio"] = Num(em["hs"]) / 100.0;
					item["non_restricted_capital"] = ltsz2;
					item["total_capital"] = Num(em["tshare"]);
					item["break_limit_up_times"] = (int)Num(em["oc"]);
					item["limit_down_days"] = (int)Num(em["days"]);
					item["buy_lock_volume_ratio"] = 0;
					item["first_limit_down"] = lbt;
					item["last_limit_down"] = lbt;
					item["sell_lock_volume_ratio"] = ltsz2 > 0.0 ? Num(em["fund"]) / ltsz2 : 0.0;
					result.Add(item);
				}
			}
			bool today = date.Date == DateTime.Today;
			foreach (JObject o in (today ? GetEmDownList() : new List<JObject>()))
			{
				string code2 = Str(o["c"]);
				if (code2.Length == 0 || used.Contains(code2))
				{
					continue;
				}
				used.Add(code2);
				bool closed2 = o["closed"] != null && o["closed"].Type == JTokenType.Boolean && o["closed"].Value<bool>();
				JObject item2 = NewItem(code2, Str(o["n"]));
				item2["price"] = Num(o["p"]);
				item2["change_percent"] = Num(o["chg"]) / 100.0;
				item2["turnover_ratio"] = Num(o["turn"]) / 100.0;
				item2["non_restricted_capital"] = Num(o["ltsz"]);
				item2["total_capital"] = Num(o["tsz"]);
				item2["break_limit_up_times"] = closed2 ? 0 : 1;
				item2["limit_down_days"] = 1;
				item2["buy_lock_volume_ratio"] = 0;
				item2["first_limit_down"] = ToEpoch(date, closed2 ? 150000.0 : 93500.0);
				item2["last_limit_down"] = ToEpoch(date, closed2 ? 150000.0 : 93500.0);
				item2["sell_lock_volume_ratio"] = 0;
				result.Add(item2);
			}
			result.Sort(delegate(JObject a, JObject b)
			{
				int oa = (int)Num(a["break_limit_up_times"]);
				int ob = (int)Num(b["break_limit_up_times"]);
				if (oa != ob)
				{
					return oa.CompareTo(ob);
				}
				return Num(a["change_percent"]).CompareTo(Num(b["change_percent"]));
			});
			return Wrap(result);
		}

		/// <summary>全市场跌幅榜，按跌停价判定出当日收盘跌停股（补 ST、补东财池漏项）。</summary>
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
				JObject root = JObject.Parse(HttpGet(url, "https://quote.eastmoney.com/"));
				JArray diff = root["data"] == null ? null : root["data"]["diff"] as JArray;
				if (diff != null)
				{
					foreach (JToken t in diff)
					{
						string code = Str(t["f12"]);
						string name = Str(t["f14"]);
						double cur = Num(t["f2"]);
						double prev = Num(t["f18"]);
						if (code.Length == 0 || prev <= 0.0 || cur <= 0.0)
						{
							continue;
						}
						double lim = 0.1;
						if (code.StartsWith("30") || code.StartsWith("68"))
						{
							lim = 0.2;
						}
						else if (code.StartsWith("8") || code.StartsWith("4") || code.StartsWith("9"))
						{
							lim = 0.3;
						}
						List<double> cand = new List<double>();
						cand.Add(lim);
						if (name.IndexOf("ST", StringComparison.Ordinal) >= 0 && lim == 0.1)
						{
							cand.Add(0.05);
						}
						double low = Num(t["f15"]);
						bool closeHit = false;
						bool touchHit = false;
						foreach (double l2 in cand)
						{
							double d2 = Math.Round(prev * (1.0 - l2), 2, MidpointRounding.AwayFromZero);
							if (Math.Abs(cur - d2) <= 0.006)
							{
								closeHit = true;
							}
							if (low > 0.0 && Math.Abs(low - d2) <= 0.006)
							{
								touchHit = true;
							}
						}
						if (!closeHit && !touchHit)
						{
							continue;
						}
						JObject item = new JObject();
						item["c"] = code;
						item["n"] = name;
						item["p"] = cur;
						item["chg"] = Num(t["f3"]);
						item["turn"] = Num(t["f8"]);
						item["ltsz"] = Num(t["f21"]);
						item["tsz"] = Num(t["f20"]);
						item["closed"] = closeHit;
						list.Add(item);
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

		/// <summary>炸板：东方财富炸板池（支持历史日期）。</summary>
		private static string BuildBroken(DateTime date)
		{
			List<JObject> emRows = GetEmPool("getTopicZBPool", date.ToString("yyyyMMdd"), "fbt:asc");
			List<JObject> result = new List<JObject>();
			if (emRows != null)
			{
				foreach (JObject em in emRows)
				{
					string code = Str(em["c"]);
					if (code.Length == 0)
					{
						continue;
					}
					JObject item = NewItem(code, Str(em["n"]));
					long fbt = ToEpoch(date, Num(em["fbt"]));
					item["price"] = Num(em["p"]) / 1000.0;
					item["change_percent"] = Num(em["zdp"]) / 100.0;
					item["turnover_ratio"] = Num(em["hs"]) / 100.0;
					item["non_restricted_capital"] = Num(em["ltsz"]);
					item["total_capital"] = Num(em["tshare"]);
					item["break_limit_up_times"] = (int)Num(em["zbc"]);
					item["first_limit_up"] = fbt;
					item["last_break_limit_up"] = fbt;
					JToken zttj = em["zttj"];
					if (zttj != null && (int)Num(zttj["days"]) > 1)
					{
						item["yesterday_limit_up_days"] = (int)Num(zttj["ct"]);
					}
					item["surge_reason"] = BuildReason(code, "", Str(em["hybk"]));
					result.Add(item);
				}
			}
			return Wrap(result);
		}

		/// <summary>昨日涨停表现：前一交易日的同花顺涨停池 + 东方财富当日行情。</summary>
		private static string BuildYesterday(DateTime date)
		{
			bool isToday = date.Date == DateTime.Today;
			DateTime prev = PreviousTradeDay(date);
			JObject thsRoot = null;
			JArray info = null;
			for (int i = 0; i < 8; i++)
			{
				thsRoot = GetThsPool(prev);
				info = thsRoot == null ? null : thsRoot["data"] == null ? null : thsRoot["data"]["info"] as JArray;
				if (info != null && info.Count > 0)
				{
					break;
				}
				prev = PreviousTradeDay(prev);
			}
			if (info == null || info.Count == 0)
			{
				return "{}";
			}

			if (Environment.GetEnvironmentVariable("ZTAPI_LOG") == "1")
			{
				try
				{
					string s = info[0].ToString(Formatting.None);
					System.IO.File.AppendAllText("ztapi.log", "PREV=" + prev.ToString("yyyy-MM-dd") + " n=" + info.Count + " first=" + (s.Length > 1500 ? s.Substring(0, 1500) : s) + "\r\n\r\n", Encoding.UTF8);
				}
				catch
				{
				}
			}

			List<string> codes = new List<string>();
			Dictionary<string, JObject> quotes = new Dictionary<string, JObject>();
			if (isToday)
			{
				foreach (JToken t in info)
				{
					string c = Str(t["code"]);
					if (c.Length > 0)
					{
						codes.Add(c);
					}
				}
				quotes = GetQuotes(codes);
			}

			List<JObject> result = new List<JObject>();
			foreach (JToken t in info)
			{
				string code = Str(t["code"]);
				if (code.Length == 0)
				{
					continue;
				}
				JObject item = NewItem(code, Str(t["name"]));
				int days;
				int boards;
				ParseHighDays((long)Num(t["high_days_value"]), Str(t["high_days"]), out days, out boards);
				double cv = Num(t["currency_value"]);
				double price = Num(t["latest"]);
				double ratio = Num(t["change_rate"]) / 100.0;
				double turnover = Num(t["turnover_rate"]) / 100.0;
				double total = cv;
				JObject q;
				if (quotes.TryGetValue(code, out q))
				{
					if (q["f2"] != null)
					{
						price = Num(q["f2"]);
					}
					if (q["f3"] != null)
					{
						ratio = Num(q["f3"]) / 100.0;
					}
					if (q["f8"] != null)
					{
						turnover = Num(q["f8"]) / 100.0;
					}
					if (q["f21"] != null)
					{
						cv = Num(q["f21"]);
					}
					if (q["f20"] != null)
					{
						total = Num(q["f20"]);
					}
				}
				item["price"] = price;
				item["change_percent"] = ratio;
				item["turnover_ratio"] = turnover;
				item["non_restricted_capital"] = cv;
				item["total_capital"] = total;
				item["yesterday_limit_up_days"] = boards;
				item["yesterday_first_limit_up"] = (long)Num(t["first_limit_up_time"]);
				item["yesterday_last_limit_up"] = (long)Num(t["last_limit_up_time"]);
				item["surge_reason"] = BuildReason(code, Str(t["reason_type"]), "");
				result.Add(item);
			}
			return Wrap(result);
		}

		/// <summary>市场统计：涨跌家数、涨跌停家数、炸板数。</summary>
		private static string BuildIndicator(string fields, DateTime date)
		{
			JObject row = new JObject();
			if (fields.IndexOf("rise_count") >= 0)
			{
				int up;
				int down;
				GetBreadth(out up, out down);
				row["rise_count"] = up;
				row["fall_count"] = down;
			}
			else if (fields.IndexOf("limit_up_broken") >= 0)
			{
				int broken = 0;
				int zt = 0;
				GetBrokenStat(date, out broken, out zt);
				row["limit_up_broken_count"] = broken;
				row["limit_up_broken_ratio"] = (broken + zt) > 0 ? (double)broken / (double)(broken + zt) : 0.0;
			}
			else
			{
				int up = 0;
				int down = 0;
				GetLimitCount(date, out up, out down);
				row["limit_up_count"] = up;
				row["limit_down_count"] = down;
			}
			JArray arr = new JArray();
			arr.Add(row);
			JObject root = new JObject();
			root["code"] = 200;
			root["message"] = "";
			root["data"] = arr;
			return root.ToString(Formatting.None);
		}

		#endregion

		#region 顶部统计文字（原同花顺 fundholo 已失效）

		/// <summary>两市成交额 + 涨停封单总额，供顶部标签显示。</summary>
		public static string GetMarketSummary()
		{
			try
			{
				double amount = 0.0;
				try
				{
					string url = "https://push2.eastmoney.com/api/qt/ulist.np/get?fltt=2&secids=1.000001,0.399001&fields=f6,f12";
					JObject root = JObject.Parse(HttpGet(url, "https://quote.eastmoney.com/"));
					JArray diff = root["data"] == null ? null : root["data"]["diff"] as JArray;
					if (diff != null)
					{
						foreach (JToken t in diff)
						{
							amount += Num(t["f6"]);
						}
					}
				}
				catch
				{
				}
				double fund = 0.0;
				List<JObject> zt = GetEmPool("getTopicZTPool", DateTime.Today.ToString("yyyyMMdd"), "fbt:asc");
				foreach (JObject o in zt)
				{
					fund += Num(o["fund"]);
				}
				if (amount <= 0.0)
				{
					return null;
				}
				return "两市成交额：" + (amount / 100000000.0).ToString("F0") + "亿  打板资金：" + (fund / 100000000.0).ToString("F2") + "亿";
			}
			catch
			{
				return null;
			}
		}

		#endregion

		#region 数据源

		private static string HttpGet(string url, string referer)
		{
			string cached;
			lock (_httpCache)
			{
				DateTime ct;
				if (_httpCache.TryGetValue(url, out cached) && _httpCacheTime.TryGetValue(url, out ct) && (DateTime.Now - ct).TotalSeconds < 15.0)
				{
					return cached;
				}
			}
			HttpHelper helper = new HttpHelper();
			HttpItem item = new HttpItem
			{
				URL = url,
				Method = "GET",
				Timeout = 7000,
				ReadWriteTimeout = 7000,
				IsToLower = false,
				Cookie = "",
				UserAgent = UA,
				Accept = "*/*",
				ContentType = "application/x-www-form-urlencoded",
				Referer = referer,
				Postdata = "",
				ResultType = ResultType.String
			};
			string html = helper.GetHtml(item).Html;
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

		/// <summary>并发预热：把一次复盘要用到的接口同时拉一遍，后续串行调用直接命中缓存，避免逐条等待。</summary>
		public static void Prewarm(DateTime date)
		{
			string day = date.ToString("yyyyMMdd");
			bool isToday = date.Date == DateTime.Today;
			List<System.Threading.Tasks.Task> tasks = new List<System.Threading.Tasks.Task>();
			tasks.Add(System.Threading.Tasks.Task.Run(delegate { try { GetEmPool("getTopicZTPool", day, "fbt:asc"); } catch { } }));
			tasks.Add(System.Threading.Tasks.Task.Run(delegate { try { GetThsPool(date); } catch { } }));
			tasks.Add(System.Threading.Tasks.Task.Run(delegate { try { GetEmPool("getTopicDTPool", day, "fund:asc"); } catch { } }));
			tasks.Add(System.Threading.Tasks.Task.Run(delegate { try { GetEmPool("getTopicZBPool", day, "fbt:asc"); } catch { } }));
			tasks.Add(System.Threading.Tasks.Task.Run(delegate { try { int a; int b; GetBreadth(out a, out b); } catch { } }));
			tasks.Add(System.Threading.Tasks.Task.Run(delegate
			{
				try
				{
					HttpGet("https://push2ex.eastmoney.com/getTopicZTPool?ut=" + EmUt + "&dpt=wz.ztzt&Pageindex=0&pagesize=1&sort=fbt%3Aasc&date=" + day, "https://quote.eastmoney.com/");
				}
				catch
				{
				}
			}));
			tasks.Add(System.Threading.Tasks.Task.Run(delegate
			{
				try
				{
					HttpGet("https://push2ex.eastmoney.com/getTopicDTPool?ut=" + EmUt + "&dpt=wz.ztzt&Pageindex=0&pagesize=1&sort=fund%3Aasc&date=" + day, "https://quote.eastmoney.com/");
				}
				catch
				{
				}
			}));
			tasks.Add(System.Threading.Tasks.Task.Run(delegate
			{
				try
				{
					HttpGet("https://push2ex.eastmoney.com/getTopicZBPool?ut=" + EmUt + "&dpt=wz.ztzt&Pageindex=0&pagesize=1&sort=fbt%3Aasc&date=" + day, "https://quote.eastmoney.com/");
				}
				catch
				{
				}
			}));
			if (isToday)
			{
				tasks.Add(System.Threading.Tasks.Task.Run(delegate { try { GetEmDownList(); } catch { } }));
			}
			tasks.Add(System.Threading.Tasks.Task.Run(delegate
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
				System.Threading.Tasks.Task.WaitAll(tasks.ToArray(), 9000);
			}
			catch
			{
			}
		}

		/// <summary>东方财富涨停/跌停/炸板池。</summary>
		private static List<JObject> GetEmPool(string api, string day, string sort)
		{
			List<JObject> list = FetchEmPool(api, day, sort, 200);
			if (list.Count == 0)
			{
				System.Threading.Thread.Sleep(400);
				list = FetchEmPool(api, day, sort, 50);
			}
			return list;
		}

		private static List<JObject> FetchEmPool(string api, string day, string sort, int pageSize)
		{
			List<JObject> list = new List<JObject>();
			try
			{
				for (int page = 0; page < 6; page++)
				{
					string url = "https://push2ex.eastmoney.com/" + api + "?ut=" + EmUt + "&dpt=wz.ztzt&Pageindex=" + page + "&pagesize=" + pageSize + "&sort=" + Uri.EscapeDataString(sort) + "&date=" + day;
					string html = HttpGet(url, "https://quote.eastmoney.com/");
					if (string.IsNullOrEmpty(html) || html.Length < 20)
					{
						break;
					}
					JObject root = JObject.Parse(html);
					if (root["data"] == null || root["data"]["pool"] == null)
					{
						break;
					}
					JArray pool = root["data"]["pool"] as JArray;
					if (pool == null || pool.Count == 0)
					{
						break;
					}
					foreach (JToken t in pool)
					{
						JObject o = t as JObject;
						if (o != null)
						{
							list.Add(o);
						}
					}
					if (pool.Count < pageSize)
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

		/// <summary>同花顺数据中心涨停池（含涨停原因、连板高度）。</summary>
		private static JObject GetThsPool(DateTime date)
		{
			try
			{
				string url = "https://data.10jqka.com.cn/dataapi/limit_up/limit_up_pool?page=1&limit=100&field=" + ThsField + "&filter=HS,GEM2STAR,ST&order_field=330324&order_type=0&date=" + date.ToString("yyyyMMdd");
				string html = HttpGet(url, "https://data.10jqka.com.cn/datacenterph/limitup/limtupInfo.html");
				if (string.IsNullOrEmpty(html) || html.Length < 30)
				{
					return null;
				}
				JObject root = JObject.Parse(html);
				if (root["status_code"] == null || Str(root["status_code"]) != "0")
				{
					return null;
				}
				return root;
			}
			catch
			{
				return null;
			}
		}

		/// <summary>东方财富批量行情（用于昨日涨停股当日表现）。</summary>
		private static Dictionary<string, JObject> GetQuotes(List<string> codes)
		{
			Dictionary<string, JObject> map = new Dictionary<string, JObject>();
			if (codes == null || codes.Count == 0)
			{
				return map;
			}
			for (int i = 0; i < codes.Count; i += 50)
			{
				try
				{
					StringBuilder sb = new StringBuilder();
					int end = Math.Min(i + 50, codes.Count);
					for (int j = i; j < end; j++)
					{
						if (sb.Length > 0)
						{
							sb.Append(",");
						}
						sb.Append(codes[j].StartsWith("6") ? "1." : "0.").Append(codes[j]);
					}
					string url = "https://push2.eastmoney.com/api/qt/ulist.np/get?fltt=2&secids=" + sb + "&fields=f2,f3,f8,f12,f20,f21,f100";
					JArray diff = null;
					for (int attempt = 0; attempt < 2 && diff == null; attempt++)
					{
						if (attempt > 0)
						{
							System.Threading.Thread.Sleep(350);
						}
						try
						{
							string html = HttpGet(url, "https://quote.eastmoney.com/");
							if (string.IsNullOrEmpty(html) || html.Length < 20)
							{
								continue;
							}
							JObject root = JObject.Parse(html);
							diff = root["data"] == null ? null : root["data"]["diff"] as JArray;
						}
						catch
						{
						}
					}
					if (diff == null)
					{
						continue;
					}
					foreach (JToken t in diff)
					{
						JObject o = t as JObject;
						if (o == null)
						{
							continue;
						}
						string c = Str(o["f12"]);
						if (c.Length > 0 && !map.ContainsKey(c))
						{
							map.Add(c, o);
						}
					}
				}
				catch
				{
				}
			}
			return map;
		}

		private static void GetBreadth(out int up, out int down)
		{
			up = 0;
			down = 0;
			try
			{
				string url = "https://push2.eastmoney.com/api/qt/ulist.np/get?fltt=2&secids=1.000001,0.399106&fields=f12,f14,f104,f105";
				string html = HttpGet(url, "https://quote.eastmoney.com/");
				JObject root = JObject.Parse(html);
				JArray diff = root["data"] == null ? null : root["data"]["diff"] as JArray;
				if (diff != null)
				{
					foreach (JToken t in diff)
					{
						up += (int)Num(t["f104"]);
						down += (int)Num(t["f105"]);
					}
				}
			}
			catch
			{
			}
		}

		/// <summary>顶部统计文字：与列表同口径（涨停含 ST、跌停当日用跌幅榜核算）。</summary>
		public static string GetStatText(DateTime date)
		{
			int up = 0;
			int down = 0;
			int broken = 0;
			int zt = 0;
			try
			{
				GetLimitCount(date, out up, out down);
				GetBrokenStat(date, out broken, out zt);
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
			bool isToday = date.Date == DateTime.Today;
			// 优先用东财池子的总条数，与列表条数一致
			try
			{
				string day = date.ToString("yyyyMMdd");
				string u1 = "https://push2ex.eastmoney.com/getTopicZTPool?ut=" + EmUt + "&dpt=wz.ztzt&Pageindex=0&pagesize=1&sort=fbt%3Aasc&date=" + day;
				JObject r1 = JObject.Parse(HttpGet(u1, "https://quote.eastmoney.com/"));
				if (r1["data"] != null)
				{
					up = (int)Num(r1["data"]["tc"]);
				}
				string u2 = "https://push2ex.eastmoney.com/getTopicDTPool?ut=" + EmUt + "&dpt=wz.ztzt&Pageindex=0&pagesize=1&sort=fund%3Aasc&date=" + day;
				JObject r2 = JObject.Parse(HttpGet(u2, "https://quote.eastmoney.com/"));
				if (r2["data"] != null)
				{
					down = (int)Num(r2["data"]["tc"]);
				}
			}
			catch
			{
			}
			if (up > 0 || down > 0)
			{
				// 东财涨停/跌停池不含 ST 股，用同花顺池把 ST 涨停家数补上，保证顶部计数与列表条数一致
				if (up > 0)
				{
					try
					{
						JObject thsRoot0 = GetThsPool(date);
						JArray info0 = thsRoot0 == null || thsRoot0["data"] == null ? null : thsRoot0["data"]["info"] as JArray;
						if (info0 != null)
						{
							int stAdd = 0;
							foreach (JObject r0 in ToList(info0))
							{
								if (Str(r0["name"]).IndexOf("ST", StringComparison.Ordinal) >= 0)
								{
									stAdd++;
								}
							}
							up += stAdd;
						}
					}
					catch
					{
					}
				}
				if (down > 0 && isToday)
				{
					// 东财跌停池口径偏少（不含 ST、漏收盘跌停股），当日用跌幅榜判定结果对齐列表条数
					try
					{
						int dtCount = GetEmDownList().Count;
						if (dtCount > 0)
						{
							down = dtCount;
						}
					}
					catch
					{
					}
				}
				return;
			}
			JObject root = GetThsPool(date);
			if (root == null || root["data"] == null)
			{
				return;
			}
			JToken d = root["data"];
			if (d["limit_up_count"] != null && d["limit_up_count"]["today"] != null)
			{
				up = (int)Num(d["limit_up_count"]["today"]["num"]);
			}
			if (d["limit_down_count"] != null && d["limit_down_count"]["today"] != null)
			{
				down = (int)Num(d["limit_down_count"]["today"]["num"]);
			}
		}

		private static void GetBrokenStat(DateTime date, out int broken, out int zt)
		{
			broken = 0;
			zt = 0;
			try
			{
				string url = "https://push2ex.eastmoney.com/getTopicZBPool?ut=" + EmUt + "&dpt=wz.ztzt&Pageindex=0&pagesize=1&sort=fbt%3Aasc&date=" + date.ToString("yyyyMMdd");
				JObject root = JObject.Parse(HttpGet(url, "https://quote.eastmoney.com/"));
				if (root["data"] != null)
				{
					broken = (int)Num(root["data"]["tc"]);
				}
				GetLimitCount(date, out zt, out int _);
			}
			catch
			{
			}
		}

		#endregion

		#region 工具方法

		private static List<JObject> ToList(JArray arr)
		{
			List<JObject> list = new List<JObject>();
			foreach (JToken t in arr)
			{
				JObject o = t as JObject;
				if (o != null)
				{
					list.Add(o);
				}
			}
			return list;
		}

		private static JObject NewItem(string code, string name)
		{
			JObject item = new JObject();
			item["symbol"] = code;
			item["stock_chi_name"] = name;
			item["price"] = 0.0;
			item["change_percent"] = 0.0;
			item["turnover_ratio"] = 0.0;
			item["buy_lock_volume_ratio"] = 0.0;
			item["non_restricted_capital"] = 0.0;
			item["total_capital"] = 0.0;
			item["limit_up_days"] = 0;
			item["limit_down_days"] = 0;
			item["break_limit_up_times"] = 0;
			item["first_limit_up"] = 0;
			item["last_limit_up"] = 0;
			item["yesterday_limit_up_days"] = 0;
			item["yesterday_first_limit_up"] = 0;
			item["yesterday_last_limit_up"] = 0;
			item["last_break_limit_up"] = 0;
			item["m_days_n_boards_days"] = 0;
			item["m_days_n_boards_boards"] = 0;
			item["first_limit_down"] = 0;
			item["last_limit_down"] = 0;
			item["sell_lock_volume_ratio"] = 0.0;
			item["surge_reason"] = null;
			return item;
		}

		private static JObject BuildReason(string code, string reason, string industry)
		{
			string main = string.IsNullOrEmpty(reason) ? industry : reason;
			if (string.IsNullOrEmpty(main))
			{
				main = "其他";
			}
			// 板块名只取涨停原因的第一段（原版这里就是板块/题材名，不是整串原因），
			// 完整原因放在 stock_reason 里给「涨停分析」列。
			string theme = main;
			int cut = main.IndexOf('+');
			if (cut > 0)
			{
				theme = main.Substring(0, cut);
			}
			if (string.IsNullOrEmpty(theme))
			{
				theme = "其他";
			}
			JObject plate = new JObject();
			plate["plate_id"] = 0;
			plate["plate_name"] = theme;
			plate["plate_reason"] = string.IsNullOrEmpty(industry) ? "" : industry;
			JArray plates = new JArray();
			plates.Add(plate);
			JObject reasonObj = new JObject();
			reasonObj["symbol"] = code;
			reasonObj["stock_reason"] = main;
			reasonObj["related_plates"] = plates;
			return reasonObj;
		}

		#region 题材消息（7×24 快讯）

		private static readonly object NewsLock = new object();
		private static List<string[]> NewsItems = null;
		private static DateTime NewsStamp = DateTime.MinValue;
		private static int NewsLoading = 0;

		private static readonly string[] NewsGoodWords = new string[]
		{
			"政策", "发布", "印发", "签约", "中标", "获批", "涨价", "提价", "突破", "合作",
			"订单", "投资", "投产", "并购", "重组", "试点", "规划", "支持", "鼓励", "补贴",
			"扩容", "量产", "落地", "增持", "扩产", "开工", "开工", "立项", "首发", "量产"
		};

		private static readonly string[] NewsBadWords = new string[]
		{
			"走低", "下跌", "跌停", "收评", "收盘", "下滑", "亏损", "减持", "调查", "处罚", "风险提示",
			"异常波动", "股价异动", "澄清", "问询", "关注函", "监管", "立案", "退市",
			"普涨", "跌回", "降价", "下调价格", "遇冷", "承压"
		};

		// 纯盘面描述（板块拉升、某股涨停）只作为兜底，优先级低于政策/订单类消息
		private static readonly string[] NewsPanelWords = new string[]
		{
			"短线拉升", "直线拉升", "盘中", "涨停", "封板", "走强", "板块异动"
		};

		/// <summary>后台预取当日 7×24 快讯（同花顺），供「热点分析」列匹配题材消息。</summary>
		public static void PrefetchNews()
		{
			if (NewsItems != null && (DateTime.Now - NewsStamp).TotalMinutes < 5.0)
			{
				return;
			}
			if (System.Threading.Interlocked.CompareExchange(ref NewsLoading, 1, 0) != 0)
			{
				return;
			}
			System.Threading.ThreadPool.QueueUserWorkItem(delegate(object state)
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
					System.Threading.Interlocked.Exchange(ref NewsLoading, 0);
				}
			});
		}

		private static void LoadNews()
		{
			List<string[]> list = new List<string[]>();
			for (int page = 1; page <= 5; page++)
			{
				try
				{
					string url = "https://news.10jqka.com.cn/tapp/news/push/stock/?page=" + page + "&tag=&track=website&pagesize=100";
					string html = HttpGet(url, "https://news.10jqka.com.cn/");
					if (string.IsNullOrEmpty(html) || html.Length < 40)
					{
						break;
					}
					JObject root = JObject.Parse(html);
					JArray arr = root["data"] == null ? null : root["data"]["list"] as JArray;
					if (arr == null || arr.Count == 0)
					{
						break;
					}
					foreach (JToken t in arr)
					{
						JObject o = t as JObject;
						if (o == null)
						{
							continue;
						}
						string title = Str(o["title"]);
						if (title.Length < 6)
						{
							continue;
						}
						long ct = (long)Num(o["ctime"]);
						string tm = "";
						if (ct > 0)
						{
							try
							{
								tm = new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(ct).ToString("HH:mm");
							}
							catch
							{
							}
						}
						list.Add(new string[] { title, tm });
					}
				}
				catch
				{
					break;
				}
			}
			lock (NewsLock)
			{
				NewsItems = list;
				NewsStamp = DateTime.Now;
			}
		}

		/// <summary>按题材关键词在快讯里找一条最像「利好驱动」的消息，找不到返回 null。</summary>
		public static string GetHotNews(string theme)
		{
			List<string[]> items;
			lock (NewsLock)
			{
				items = NewsItems;
			}
			if (items == null || items.Count == 0 || string.IsNullOrEmpty(theme) || theme == "其他")
			{
				return null;
			}
			string fallback = null;
			foreach (string[] it in items)
			{
				string title = it[0];
				if (title.IndexOf(theme) < 0)
				{
					continue;
				}
				bool bad = false;
				foreach (string w in NewsBadWords)
				{
					if (title.IndexOf(w) >= 0)
					{
						bad = true;
						break;
					}
				}
				if (bad)
				{
					continue;
				}
				string text = (it[1].Length > 0 ? (it[1] + " ") : "") + title;
				bool panel = false;
				foreach (string w in NewsPanelWords)
				{
					if (title.IndexOf(w) >= 0)
					{
						panel = true;
						break;
					}
				}
				if (!panel)
				{
					foreach (string w in NewsGoodWords)
					{
						if (title.IndexOf(w) >= 0)
						{
							return text;
						}
					}
				}
				if (fallback == null)
				{
					fallback = text;
				}
			}
			return fallback;
		}

		#endregion

		private static string Wrap(List<JObject> rows)		{
			JArray arr = new JArray();
			foreach (JObject o in rows)
			{
				arr.Add(o);
			}
			JObject root = new JObject();
			root["code"] = 200;
			root["message"] = "";
			root["data"] = arr;
			return root.ToString(Formatting.None);
		}

		/// <summary>把 92500 这种 HHMMSS 转成当天的时间戳（秒）。</summary>
		private static long ToEpoch(DateTime date, double hhmmss)
		{
			int v = (int)hhmmss;
			int h = v / 10000;
			int mi = v / 100 % 100;
			int s = v % 100;
			if (h > 23)
			{
				h = 0;
			}
			DateTime t = new DateTime(date.Year, date.Month, date.Day, h, mi, s);
			return (long)(t - new DateTime(1970, 1, 1, 8, 0, 0)).TotalSeconds;
		}

		/// <summary>解析同花顺 high_days_value：低16位为天数，高16位为板数。</summary>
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
				return;
			}
			if (!string.IsNullOrEmpty(highDays))
			{
				Match m = Regex.Match(highDays, @"(\d+)天(\d+)板");
				if (m.Success)
				{
					days = int.Parse(m.Groups[1].Value);
					boards = int.Parse(m.Groups[2].Value);
				}
			}
		}

		private static DateTime PreviousTradeDay(DateTime date)
		{
			DateTime d = date.AddDays(-1.0);
			while (d.DayOfWeek == DayOfWeek.Saturday || d.DayOfWeek == DayOfWeek.Sunday)
			{
				d = d.AddDays(-1.0);
			}
			return d;
		}

		private static string Str(JToken t)
		{
			if (t == null || t.Type == JTokenType.Null)
			{
				return "";
			}
			string s;
			JValue v = t as JValue;
			if (v != null)
			{
				s = v.Value == null ? "" : v.Value.ToString();
			}
			else
			{
				s = t.ToString();
			}
			s = s.Trim().Trim('"');
			return s == "-" ? "" : s;
		}

		private static double Num(JToken t)
		{
			if (t == null || t.Type == JTokenType.Null)
			{
				return 0.0;
			}
			double d;
			JValue v = t as JValue;
			string s = v != null ? (v.Value == null ? "" : v.Value.ToString()) : t.ToString();
			if (double.TryParse(s.Trim().Trim('"'), NumberStyles.Any, CultureInfo.InvariantCulture, out d))
			{
				return d;
			}
			return 0.0;
		}

		#endregion
	}
}
