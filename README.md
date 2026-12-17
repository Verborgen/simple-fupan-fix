# simple-fupan-fix

「简单复盘 3.18（免费版）」的失效接口修复工程。

原程序依赖的几个第三方行情接口已经停服，导致涨跌停板、龙虎榜等多个页签空白。
本项目在程序内部把这些请求改接为**东方财富 / 同花顺 / 通达信**仍在服务的公开接口，
界面、列、排序、按钮、导出 Excel 的操作方式全部保持原样。

## 最新版本：v9（2026-12-17）

下载运行包 👉 [**simple-fupan-fix_v9_20261217.zip**](https://github.com/Verborgen/simple-fupan-fix/releases/tag/v9)（5,132,690 字节）

```
sha256  dd11104ee8be7dc5d7b6ae1c6173da6d5de9b7c297174bd05dd859125d605597
```

本版改动：

- **修 exe 文件图标丢失**：之前重建工程时只迁移了窗口图标，漏了项目级 `ApplicationIcon`，
  资源管理器里显示的是 .NET 默认空白窗体图标。现已从原版资源提取 64×64 图标（`src/app.ico`）并编入 exe。
- 依赖 DLL 引用从写死的 `D:\Program Files\简单复盘免费版\` 改为工程内相对路径 `lib\xxx.dll`。
- 功能、数据口径与 v8 完全一致（涨跌停板、四个龙虎榜页签、表头家数对齐、复盘提速均未改动）。

替换后若桌面 / 任务栏仍显示旧图标，是 Windows 图标缓存，执行 `ie4uinit.exe -show` 或重启「Windows 资源管理器」。

## 目录结构

```
src/      可编译源码工程（.NET SDK 风格，net48，x86）
dist/     编译好的运行包（exe + 依赖 dll + 使用说明）
```

`dist/` 解压覆盖到软件安装目录即可使用，注意保留原有的 `jdfpConfig.ini` 与 `License.lic`。

## 修复内容

| 页签 / 功能 | 原接口（已停服） | 现数据源 |
|---|---|---|
| 涨停板 | 选股宝 `flash-api.xuangubao.cn` | 东财涨停池 + 同花顺涨停池（补 ST 与涨停原因） |
| 跌停板 | 同上 | 东财跌停池 + 全市场跌幅榜按跌停价逐只核算 |
| 炸板 | 同上 | 东财炸板池 |
| 昨日涨停表现 | 同上 | 前一交易日同花顺涨停池 + 东财批量行情 |
| 顶部统计 | 同上 | 东财涨跌家数 / 成交额 / 打板资金 |
| 核心龙虎（营业部） | 复盘啦 `longhuvip` | 东财「龙虎榜每日买卖营业部明细」 |
| 板块回响 | 复盘啦 | 同花顺涨停板块榜 |
| 游资动向 | 复盘啦 | 东财营业部龙虎榜聚合 |
| 标记龙虎榜 | 同花顺 `eq.10jqka` | 东财当日龙虎榜个股清单 |

几个口径细节：

- 东财涨停池不返回 ST，用同花顺池（`filter=HS,GEM2STAR,ST`）补齐，表头与列表条数保持一致。
- 东财跌停池当日只给 8 只，另用跌幅榜按各板块跌停价核算（主板 10%、ST 5%、创业板/科创板 20%、北交所 30%），
  「开板」列区分收盘封住与盘中打开。
- 涨跌停与炸板池支持历史日期；顶部「上涨/下跌」家数只有当日数据，无公开历史源。

## 编译

需要 Windows + .NET SDK（6.0 及以上，目标框架 net48，需 .NET Framework 4.8 开发包）。

```bash
cd src
dotnet build
```

`src/简单复盘.csproj` 里 6 个第三方 DLL 通过 `HintPath` 以相对路径引用，放在工程下的 `lib\` 目录：

```
src\lib\Aspose.Cells.dll
src\lib\ChnCharInfo.dll
src\lib\DevComponents.DotNetBar.Schedule.dll
src\lib\DevComponents.DotNetBar.SuperGrid.dll
src\lib\DevComponents.DotNetBar2.dll
src\lib\Newtonsoft.Json.dll
```

这些 DLL 可从 `dist/` 复制过来。exe 文件图标来自 `src/app.ico`（csproj 中 `<ApplicationIcon>app.ico</ApplicationIcon>`）。
产物在 `src/bin/Debug/net48/简单复盘.exe`，
运行需要把安装目录的依赖 dll 与 `简单复盘.exe.config`、`jdfpConfig.ini`、`License.lic` 放在同一目录。

详细说明见 `src/编译说明.txt`。

## 已知限制

- 游资动向的颗粒度是**营业部（席位）**，原版的知名游资档案库本身停服，没有替代数据源。
- 板块回响的板块划分来自同花顺，与原复盘啦口径不会 100% 一致。
- 「开盘啦涨停分析」页依赖 `longhuvip` 的 `GetPlateInfo`，仍为空表（已做兜底不再卡住）。
- 首次点「复盘」约 2～3 秒（并发预热，同步取数），15 秒内再次点击走缓存，几乎瞬时。

## 免责声明

本项目仅用于**接口失效后的个人学习与技术研究**，不提供任何投资建议。

「简单复盘」软件本体及其界面代码的著作权归原作者所有。本仓库中的 `Form1.cs` 等文件
系为修复失效接口而做的反编译重构，**不得用于任何商业用途**。
如原作者认为存在侵权，请联系删除，我会立即处理。

## 变更记录

- v9：修 exe 文件图标丢失（补回 `ApplicationIcon` + 64×64 `app.ico`）；依赖 DLL 改工程内 `lib\` 相对路径
- v8：修复点「复盘」按钮卡 5 秒（并发预热、每域名并发连接 2→32、15 秒请求缓存、超时 15s→7s）
- v7：顶部涨跌停/炸板家数改为与列表同口径，解决条数对不上
- v6：跌停板、炸板支持历史日期
- v5：底部版本号改为「2026.12修复免费版-飞歌」
- v4：跌停板 8 只 → 25 只（跌幅榜补齐 ST 与漏项）
- v2 / v3：四个龙虎榜页签改接东财/同花顺/通达信；涨停板补 ST
- v1：涨跌停板、昨日涨停表现、顶部统计改接东财与同花顺
