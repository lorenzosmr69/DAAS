using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Win32;

namespace DAAS.Strategies.HybridHedgeCL;

[Serializable]
[XmlRoot("HedgePairList")]
public class HedgePairList : List<HedgePair>
{
	public void SaveToFile(string fileName)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(HedgePairList));
		string empty = string.Empty;
		StringWriter stringWriter = new StringWriter();
		try
		{
			using XmlWriter xmlWriter = XmlWriter.Create(stringWriter);
			xmlSerializer.Serialize(xmlWriter, this);
			empty = stringWriter.ToString();
			File.WriteAllText(fileName, empty, Encoding.Unicode);
		}
		finally
		{
			((IDisposable)stringWriter).Dispose();
		}
	}

	public void LoadFromFile(string fileName)
	{
		if (!File.Exists(fileName))
		{
			return;
		}
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(HedgePairList));
		HedgePairList hedgePairList = new HedgePairList();
		FileStream fileStream = new FileStream(fileName, FileMode.Open);
		try
		{
			hedgePairList = (HedgePairList)xmlSerializer.Deserialize(fileStream);
			Clear();
			AddRange(hedgePairList);
		}
		finally
		{
			((IDisposable)fileStream).Dispose();
		}
	}

	public void SaveToRegistry(string AppKey)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		try
		{
			currentUser.DeleteSubKeyTree(AppKey + Class439.smethod_0(-435326912), throwOnMissingSubKey: false);
		}
		catch (Exception)
		{
		}
		try
		{
			for (int i = 0; i < base.Count; i++)
			{
				base[i].SaveToRegistry(AppKey + Class439.smethod_0(-435326883) + i);
			}
		}
		catch (Exception)
		{
		}
	}

	public void LoadFromRegistry(string AppKey)
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(AppKey + Class439.smethod_0(-435326912));
		if (registryKey != null)
		{
			string[] subKeyNames = registryKey.GetSubKeyNames();
			for (int i = 0; i < subKeyNames.Length; i++)
			{
				HedgePair hedgePair = new HedgePair();
				hedgePair.LoadFromRegistry(AppKey + Class439.smethod_0(-435326941) + subKeyNames[i]);
				Add(hedgePair);
			}
		}
	}
}
