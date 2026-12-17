using System.Management;

namespace 简单复盘;

internal class pcinfo
{
	internal static object object_0;

	public string GetComputerInfo()
	{
		string text = method_0();
		string baseBoardInfo = GetBaseBoardInfo();
		return text + baseBoardInfo;
	}

	private string method_0()
	{
		return GetHardWareInfo("Win32_Processor", "ProcessorId");
	}

	private string method_1()
	{
		return GetHardWareInfo("Win32_BIOS", "SerialNumber");
	}

	private string GetBaseBoardInfo()
	{
		return GetHardWareInfo("Win32_BaseBoard", "SerialNumber");
	}

	private string GetHardWareInfo(string typePath, string key)
	{
		try
		{
			ManagementClass managementClass = new ManagementClass(typePath);
			ManagementObjectCollection instances = managementClass.GetInstances();
			foreach (PropertyData property in managementClass.Properties)
			{
				if (!(property.Name == key))
				{
					continue;
				}
				using ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = instances.GetEnumerator();
				if (managementObjectEnumerator.MoveNext())
				{
					return ((ManagementObject)managementObjectEnumerator.Current).Properties[property.Name].Value.ToString();
				}
			}
		}
		catch
		{
		}
		return string.Empty;
	}

	public pcinfo()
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

