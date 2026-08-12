using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela.My;

[EditorBrowsable(EditorBrowsableState.Advanced)]
[CompilerGenerated]
[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "12.0.0.0")]
internal sealed class MySettings : ApplicationSettingsBase
{
	private static MySettings defaultInstance = (MySettings)SettingsBase.Synchronized(new MySettings());

	private static bool addedHandler;

	private static object addedHandlerLockObject = RuntimeHelpers.GetObjectValue(new object());

	public static MySettings Default
	{
		get
		{
			if (!addedHandler)
			{
				object obj = addedHandlerLockObject;
				ObjectFlowControl.CheckForSyncLockOnValueType(obj);
				bool lockTaken = false;
				try
				{
					Monitor.Enter(obj, ref lockTaken);
					if (!addedHandler)
					{
						MyProject.Application.Shutdown += AutoSaveSettings;
						addedHandler = true;
					}
				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(obj);
					}
				}
			}
			return defaultInstance;
		}
	}

	[SpecialSetting(SpecialSetting.ConnectionString)]
	[DefaultSettingValue("Data Source=ReleaseServer\\SQLExpress;Initial Catalog=CandelaGeneral;Persist Security Info=True;User ID=sa;Password=lumensoft2003")]
	[DebuggerNonUserCode]
	[ApplicationScopedSetting]
	public string release_10000ConnectionString => Conversions.ToString(this["release_10000ConnectionString"]);

	[DebuggerNonUserCode]
	[DefaultSettingValue("Data Source=ReleaseServer\\SQLExpress;Initial Catalog=CandelaGeneral;Persist Security Info=True;User ID=sa;Password=lumensoft2003")]
	[ApplicationScopedSetting]
	[SpecialSetting(SpecialSetting.ConnectionString)]
	public string LoyaltyClubConnectionString => Conversions.ToString(this["LoyaltyClubConnectionString"]);

	[DebuggerNonUserCode]
	[ApplicationScopedSetting]
	[DefaultSettingValue("Data Source=waqas-vm;Initial Catalog=Latest_Release;Persist Security Info=True;User ID=sa;Password=lumensoft2003")]
	[SpecialSetting(SpecialSetting.ConnectionString)]
	public string Latest_ReleaseConnectionString => Conversions.ToString(this["Latest_ReleaseConnectionString"]);

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("http://api.oneloadpk.com/OneLoadPartners/OneLoadService")]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	public string Candela_OLoad_oneload_partnterService => Conversions.ToString(this["Candela_OLoad_oneload_partnterService"]);

	[UserScopedSetting]
	[DefaultSettingValue("Data Source=FARIHA\\SQLEXPRESS;Initial Catalog=junxion;User ID=sa")]
	[SpecialSetting(SpecialSetting.ConnectionString)]
	[DebuggerNonUserCode]
	public string Candela2009ConnectionString
	{
		get
		{
			return Conversions.ToString(this["Candela2009ConnectionString"]);
		}
		set
		{
			this["Candela2009ConnectionString"] = value;
		}
	}

	[DefaultSettingValue("http://ho:85/Service.asmx")]
	[ApplicationScopedSetting]
	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[DebuggerNonUserCode]
	public string Candela_localhost_Service => Conversions.ToString(this["Candela_localhost_Service"]);

	[SpecialSetting(SpecialSetting.WebServiceUrl)]
	[DebuggerNonUserCode]
	[ApplicationScopedSetting]
	[DefaultSettingValue("http://lumentcl.brillaretechnologies.com:999/Testing_Service.svc")]
	public string Candela_Online_Activation_Testing_Service => Conversions.ToString(this["Candela_Online_Activation_Testing_Service"]);

	[ApplicationScopedSetting]
	[DefaultSettingValue("Data Source=192.168.200.82;Initial Catalog=Release_12175;Persist Security Info=True;User ID=sa;Password=lumensoft2003")]
	[SpecialSetting(SpecialSetting.ConnectionString)]
	[DebuggerNonUserCode]
	public string Release_12030ConnectionString => Conversions.ToString(this["Release_12030ConnectionString"]);

	[DebuggerNonUserCode]
	[ApplicationScopedSetting]
	[DefaultSettingValue("Data Source=192.168.200.82;Initial Catalog=Release_12175;Persist Security Info=True;User ID=sa;Password=lumensoft2003")]
	[SpecialSetting(SpecialSetting.ConnectionString)]
	public string release_12090ConnectionString => Conversions.ToString(this["release_12090ConnectionString"]);

	[DebuggerNonUserCode]
	[ApplicationScopedSetting]
	[DefaultSettingValue("Data Source=DEV1-23A\\SQLEXPRESS;Initial Catalog=Release_12181;Persist Security Info=True;User ID=sa;Password=lumensoft2003")]
	[SpecialSetting(SpecialSetting.ConnectionString)]
	public string Release_12181ConnectionString => Conversions.ToString(this["Release_12181ConnectionString"]);

	[DebuggerNonUserCode]
	public MySettings()
	{
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[DebuggerNonUserCode]
	private static void AutoSaveSettings(object sender, EventArgs e)
	{
		if (MyProject.Application.SaveMySettingsOnExit)
		{
			MySettingsProperty.Settings.Save();
		}
	}

	public string Release_12180ConnectionString()
	{
		throw new NotImplementedException();
	}

	public string Release_12183ConnectionString()
	{
		throw new NotImplementedException();
	}

	public string Release_12185ConnectionString()
	{
		throw new NotImplementedException();
	}
}
